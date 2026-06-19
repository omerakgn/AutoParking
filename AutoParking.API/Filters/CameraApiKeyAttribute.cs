using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using AutoParking.Core.Interfaces;
using AutoParking.Core.Entities;
using AutoParking.Application.DTOs;

namespace AutoParking.API.Filters
{
    [AttributeUsage(AttributeTargets.Method)]
    public class CameraApiKeyAttribute : Attribute, IAsyncActionFilter
    {
        private const string ApiKeyHeaderName = "X-Api-Key";

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeaderName, out var providedKey))
            {
                context.Result = new ObjectResult(new { Success = false, Message = "API key eksik" })
                { StatusCode = 401 };
                return;
            }

            var dto = context.ActionArguments.Values
                .FirstOrDefault(v => v is SessionEntryDto || v is SessionExitDto);

            string? autoParkId = dto switch
            {
                SessionEntryDto e => e.AutoParkId,
                SessionExitDto ex => ex.AutoParkId,
                _ => null
            };

            if (string.IsNullOrEmpty(autoParkId))
            {
                context.Result = new ObjectResult(new { Success = false, Message = "AutoParkId eksik" })
                { StatusCode = 400 };
                return;
            }

            var firebaseService = context.HttpContext.RequestServices.GetRequiredService<IFirebaseService>();
            var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            var autoparkCollection = configuration["FbCollectionNames:AutoParkCollection"] ?? "";

            var autoPark = await firebaseService.GetDocument<AutoPark>(autoparkCollection, autoParkId);

            if (autoPark == null || string.IsNullOrEmpty(autoPark.ApiKey) || autoPark.ApiKey != providedKey)
            {
                context.Result = new ObjectResult(new { Success = false, Message = "Geçersiz API key" })
                { StatusCode = 401 };
                return;
            }

            await next();
        }
    }
}
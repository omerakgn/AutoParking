using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Google.Cloud.Firestore;
using AutoParking.Core.Interfaces;
using AutoParking.Infrastructure.Services;
using AutoParking.Application.Interfaces;
using AutoParking.Application.Services;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using FirebaseAdmin;


var builder = WebApplication.CreateBuilder(args);

var BaseUrl = builder.Configuration["Urls:BaseUrl"];



builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
       
        policy.WithOrigins("https://beforepark.com", "https://www.beforepark.com", "http://76.13.5.86/")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
           
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();


// string projectId = builder.Configuration["Firebase:ProjectId"];
// string credentialsPath = @"C:\Users\Sistem\AutoParking\AutoParking.API\firebase-credentials.json";

// if (!Path.IsPathRooted(credentialsPath))
// {
//     credentialsPath = Path.Combine(Directory.GetCurrentDirectory(), credentialsPath);
// }

// Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", credentialsPath);
// var db = FirestoreDb.Create(projectId);
// builder.Services.AddSingleton(db);

string projectId = builder.Configuration["Firebase:ProjectId"];

// Local'de kimlik dosyasını tanıt; production'da ortam (ADC) hallediyor.
var credentialsPath = builder.Configuration["Firebase:CredentialsPath"];
if (!string.IsNullOrEmpty(credentialsPath))
{
    if (!Path.IsPathRooted(credentialsPath))
        credentialsPath = Path.Combine(Directory.GetCurrentDirectory(), credentialsPath);

    Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", credentialsPath);
}

builder.Services.AddSingleton(provider =>
{
    return FirestoreDb.Create(projectId);
});

FirebaseApp.Create();


builder.Services.AddScoped<IFirebaseService, FirebaseService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAutoParkService, AutoParkService>();
builder.Services.AddScoped<IAuthService, FirebaseAuthService>();
builder.Services.AddScoped<AutoParking.Application.Interfaces.ITokenHandler, AutoParking.Application.Services.TokenHandler>();
builder.Services.AddScoped<IHashService, HashService>();
builder.Services.AddScoped<IFileStorageService, FirebaseStorageService>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IParkSpotService, ParkSpotService>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddScoped<IWorkerService, WorkerService>();
builder.Services.AddScoped<IPricingService, PricingService>();
builder.Services.AddScoped<IAuthUserService, AuthUserService>();
builder.Services.AddScoped<ICompleteAutoParkService, CompleteAutoParkService>();
builder.Services.AddScoped<IEmailService,EmailService>();
builder.Services.AddSingleton<IAuditLogService, SimpleAuditLogService>();
builder.Services.AddScoped<IParkingSessionService, ParkingSessionService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IEarningsService, EarningsService>();

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// FirebaseApp.Create(new AppOptions()
// {
//     Credential = GoogleCredential.FromFile("C:\\Users\\Sistem\\AutoParking\\AutoParking.API\\firebase-credentials.json"),
   
// });

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = $"https://securetoken.google.com/{projectId}";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = $"https://securetoken.google.com/{projectId}",
            ValidateAudience = true,
            ValidAudience = projectId,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };
        
        // Hata ayıklama için:
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine("Authentication failed: " + context.Exception.Message);
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Console.WriteLine("Token successfully validated");
                return Task.CompletedTask;
            }
        };
    });
var app = builder.Build();



if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors();
app.UseAuthentication();

app.UseAuthorization();
app.MapControllers();

app.Run();


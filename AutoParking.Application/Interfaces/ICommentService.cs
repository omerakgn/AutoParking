using AutoParking.Core.Entities;

namespace AutoParking.Application.Interfaces
{

    public interface ICommentService
    {
        public Task<string> CreateCommentAsync(string autoParkId, AutoParkComment comment);

        public Task<List<AutoParkComment>> GetAllCommentsAsync(string autoParkId);


    }



}
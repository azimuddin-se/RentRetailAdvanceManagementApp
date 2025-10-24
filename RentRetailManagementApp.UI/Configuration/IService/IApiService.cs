namespace RentRetailManagement.API.IService
{
    public interface IApiService
    {
        Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest data);
        Task<TResponse> GetAsync<TResponse>(string url);
        public Task<bool> ValidateAdminLoginAsync(string StaffId, string password);
    }
}

using CabloBackEnd.DTO;

namespace CabloBackEnd.Services
{
    public interface IOperationService
    {
        Task<HttpResponseMessage> ExecuteOperation(OperationDTO operation);
        Task<string> GetInfoAsync(string address);

    }
}

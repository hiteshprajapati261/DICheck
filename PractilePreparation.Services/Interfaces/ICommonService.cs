using PractilePreparation.Domain.Models;

namespace PractilePreparation.Services.Interfaces
{
    public interface ICommonService
    {
        Task<List<DropDownModel>> GetDepartments();
    }
}
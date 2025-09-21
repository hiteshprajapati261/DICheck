using PractilePreparation.Domain;
using PractilePreparation.Domain.Models;

namespace PractilePreparation.Repositoy.Interfaces
{
    public interface ICommonRepository
    {
        Task<List<DropDownModel>> GetDepartments();
    }
}
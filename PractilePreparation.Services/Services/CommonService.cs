using PractilePreparation.Domain.Models;
using PractilePreparation.Repositoy.Interfaces;
using PractilePreparation.Services.Interfaces;

namespace PractilePreparation.Services.Services
{
    public class CommonService : ICommonService
    {
        private readonly ICommonRepository _commonRepository;

        public CommonService(ICommonRepository commonRepository)
        {
            _commonRepository = commonRepository;
        }

        public async Task<List<DropDownModel>> GetDepartments()
        {
            var list =  await _commonRepository.GetDepartments();
            return list;
        }
    }
}
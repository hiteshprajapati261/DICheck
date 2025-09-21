using Microsoft.EntityFrameworkCore;
using PractilePreparation.Domain.Models;
using PractilePreparation.Repositoy.Interfaces;

namespace PractilePreparation.Repositoy.Repositories
{
    public class CommonRepository : ICommonRepository
    {
        private readonly PractilePreparationDbContext _context;

        public CommonRepository(PractilePreparationDbContext context)
        {
            _context = context;
        }
        public async Task<List<DropDownModel>> GetDepartments()
        {
            var list = await (from u in _context.Departments
                              select new DropDownModel
                              {
                                  Id = u.Id,
                                  Text = u.Name,
                              }).ToListAsync();

            return list;
        }
    }
}

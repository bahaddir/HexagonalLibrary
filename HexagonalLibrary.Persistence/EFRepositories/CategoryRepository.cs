using HesagonalLibrary.Domain.Entities;
using HexagonalLibrary.Domain.SecondaryPorts;
using HexagonalLibrary.Persistence.EFData;

namespace HexagonalLibrary.Persistence.EFRepositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(MyContext context) : base(context)
        {
        }

    }

}

using HesagonalLibrary.Domain.Entities;
using HexagonalLibrary.Domain.SecondaryPorts;
using HexagonalLibrary.Persistence.EFData;

namespace HexagonalLibrary.Persistence.EFRepositories
{

    public class AuthorRepository : BaseRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(MyContext context) : base(context)
        {
        }

    }

}

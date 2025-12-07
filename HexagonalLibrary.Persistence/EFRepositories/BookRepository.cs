using HesagonalLibrary.Domain.Entities;
using HexagonalLibrary.Domain.SecondaryPorts;
using HexagonalLibrary.Persistence.EFData;

namespace HexagonalLibrary.Persistence.EFRepositories
{
    public class BookRepository : BaseRepository<Book>, IBookRepository
    {
        public BookRepository(MyContext context) : base(context)
        {
        }

    }

}

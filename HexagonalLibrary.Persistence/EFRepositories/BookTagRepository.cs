using HesagonalLibrary.Domain.Entities;
using HexagonalLibrary.Domain.SecondaryPorts;
using HexagonalLibrary.Persistence.EFData;

namespace HexagonalLibrary.Persistence.EFRepositories
{
    public class BookTagRepository : BaseRepository<BookTag>, IBookTagRepository
    {
        public BookTagRepository(MyContext context) : base(context)
        {
        }

    }

}

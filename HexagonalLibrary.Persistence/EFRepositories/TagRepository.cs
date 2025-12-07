using HesagonalLibrary.Domain.Entities;
using HexagonalLibrary.Domain.SecondaryPorts;
using HexagonalLibrary.Persistence.EFData;

namespace HexagonalLibrary.Persistence.EFRepositories
{
    public class TagRepository : BaseRepository<Tag>, ITagRepository
    {
        public TagRepository(MyContext context) : base(context)
        {
        }

    }

}

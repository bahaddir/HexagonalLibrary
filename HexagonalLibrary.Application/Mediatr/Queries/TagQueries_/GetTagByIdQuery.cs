using HexagonalLibrary.Application.Mediatr.Results.TagResults;
using HexagonalLibrary.Application.Mediatr.Results.TagResults;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Queries.TagQueries
{
    public class GetTagByIdQuery : IRequest<GetTagByIdQueryResult>
    {
        public int Id { get; set; }

        public GetTagByIdQuery(int id)
        {
            Id = id;
        }


    }

}

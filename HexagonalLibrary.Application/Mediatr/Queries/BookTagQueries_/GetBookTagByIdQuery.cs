using HexagonalLibrary.Application.Mediatr.Results.BookTagResults;
using HexagonalLibrary.Application.Mediatr.Results.BookTagResults;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Queries.BookTagQueries
{
    public class GetBookTagByIdQuery : IRequest<GetBookTagByIdQueryResult>
    {
        public int Id { get; set; }

        public GetBookTagByIdQuery(int id)
        {
            Id = id;
        }


    }

}

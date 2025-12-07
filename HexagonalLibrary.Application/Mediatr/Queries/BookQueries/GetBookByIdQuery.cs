using HexagonalLibrary.Application.Mediatr.Results.BookResults;
using HexagonalLibrary.Application.Mediatr.Results.BookResults;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Queries.BookQueries
{
    public class GetBookByIdQuery : IRequest<GetBookByIdQueryResult>
    {
        public int Id { get; set; }

        public GetBookByIdQuery(int id)
        {
            Id = id;
        }


    }
}

using HexagonalLibrary.Application.Mediatr.Results.AuthorResults;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Queries.AuthorQueries
{
    public class GetAuthorByIdQuery : IRequest<GetAuthorByIdQueryResult>
    {
        public int Id { get; set; }

        public GetAuthorByIdQuery(int id)
        {
            Id = id;
        }


    }

}

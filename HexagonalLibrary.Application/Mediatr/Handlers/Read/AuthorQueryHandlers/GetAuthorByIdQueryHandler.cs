using AutoMapper;
using HexagonalLibrary.Application.Mediatr.Queries.AuthorQueries;
using HexagonalLibrary.Application.Mediatr.Results.AuthorResults;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Read.AuthorQueryHandlers
{
    public class GetAuthorByIdQueryHandler : IRequestHandler<GetAuthorByIdQuery, GetAuthorByIdQueryResult>
    {
        private readonly IAuthorRepository _repository;
        private readonly IMapper _mapper;

        public GetAuthorByIdQueryHandler(IAuthorRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetAuthorByIdQueryResult> Handle(GetAuthorByIdQuery request, CancellationToken cancellationToken)
        {
            var author = await _repository.GetByIdAsync(request.Id);

            return _mapper.Map<GetAuthorByIdQueryResult>(author);
        }
    }
}

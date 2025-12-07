using AutoMapper;
using HexagonalLibrary.Application.Mediatr.Queries.BookTagQueries;
using HexagonalLibrary.Application.Mediatr.Results.BookTagResults;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Read.BookTagQueryHandlers
{
    public class GetBookTagByIdQueryHandler : IRequestHandler<GetBookTagByIdQuery, GetBookTagByIdQueryResult>
    {
        private readonly IBookTagRepository _repository;
        private readonly IMapper _mapper;

        public GetBookTagByIdQueryHandler(IBookTagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<GetBookTagByIdQueryResult> Handle(GetBookTagByIdQuery request, CancellationToken cancellationToken)
        {
            var bookTag = await _repository.GetByIdAsync(request.Id);

            return _mapper.Map<GetBookTagByIdQueryResult>(bookTag);
        }
    }
}

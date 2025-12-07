using AutoMapper;
using HexagonalLibrary.Application.Mediatr.Queries.BookTagQueries;
using HexagonalLibrary.Application.Mediatr.Results.BookTagResults;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Read.BookTagQueryHandlers
{
    public class GetBookTagsQueryHandler : IRequestHandler<GetBookTagQuery, List<GetBookTagQueryResult>>
    {
        private readonly IBookTagRepository _repository;
        private readonly IMapper _mapper;

        public GetBookTagsQueryHandler(IBookTagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetBookTagQueryResult>> Handle(GetBookTagQuery request, CancellationToken cancellationToken)
        {
            var bookTag = await _repository.GetAllAsync();
            return _mapper.Map<List<GetBookTagQueryResult>>(bookTag);
        }
    }
}

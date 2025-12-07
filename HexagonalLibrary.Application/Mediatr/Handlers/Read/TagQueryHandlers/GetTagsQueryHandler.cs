using AutoMapper;
using HexagonalLibrary.Application.Mediatr.Queries.TagQueries;
using HexagonalLibrary.Application.Mediatr.Results.TagResults;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Read.TagQueryHandlers
{
    public class GetTagsQueryHandler : IRequestHandler<GetTagQuery, List<GetTagQueryResult>>
    {
        private readonly ITagRepository _repository;
        private readonly IMapper _mapper;

        public GetTagsQueryHandler(ITagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetTagQueryResult>> Handle(GetTagQuery request, CancellationToken cancellationToken)
        {
            var tag = await _repository.GetAllAsync();
            return _mapper.Map<List<GetTagQueryResult>>(tag);
        }
    }
}

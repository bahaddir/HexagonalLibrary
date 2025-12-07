using AutoMapper;
using HexagonalLibrary.Application.Mediatr.Queries.CategoryQueries;
using HexagonalLibrary.Application.Mediatr.Results.CategoryResults;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Read.CategoryQueryHandlers
{
    public class GetCategorysQueryHandler : IRequestHandler<GetCategoryQuery, List<GetCategoryQueryResult>>
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;

        public GetCategorysQueryHandler(ICategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetCategoryQueryResult>> Handle(GetCategoryQuery request, CancellationToken cancellationToken)
        {
            var book = await _repository.GetAllAsync();
            return _mapper.Map<List<GetCategoryQueryResult>>(book);
        }
    }
}

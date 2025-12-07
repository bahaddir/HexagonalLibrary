using AutoMapper;
using HexagonalLibrary.Application.Mediatr.Queries.AuthorQueries;
using HexagonalLibrary.Application.Mediatr.Results.AuthorResults;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Read.AuthorQueryHandlers
{
    public class GetAuthorsQueryHandler : IRequestHandler<GetAuthorQuery, List<GetAuthorQueryResult>>
    {
        private readonly IAuthorRepository _repository;
        private readonly IMapper _mapper;

        public GetAuthorsQueryHandler(IAuthorRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetAuthorQueryResult>> Handle(GetAuthorQuery request, CancellationToken cancellationToken)
        {
            var author = await _repository.GetAllAsync();
            return _mapper.Map<List<GetAuthorQueryResult>>(author);
        }
    }
}

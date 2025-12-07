using AutoMapper;
using HexagonalLibrary.Application.Mediatr.Queries.BookQueries;
using HexagonalLibrary.Application.Mediatr.Results.BookResults;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Read.BookQueryHandlers
{
    public class GetBooksQueryHandler : IRequestHandler<GetBookQuery, List<GetBookQueryResult>>
    {
        private readonly IBookRepository _repository;
        private readonly IMapper _mapper;

        public GetBooksQueryHandler(IBookRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetBookQueryResult>> Handle(GetBookQuery request, CancellationToken cancellationToken)
        {
            var book = await _repository.GetAllAsync();
            return _mapper.Map<List<GetBookQueryResult>>(book);
        }
    }
}

using AutoMapper;
using HesagonalLibrary.Domain.Entities;
using HexagonalLibrary.Application.Mediatr.Commands.AuthorCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.AuthorCommandHandlers
{
    public class CreateAuthorCommandHandler : IRequestHandler<CreateAuthorCommand, string>
    {
        private readonly IAuthorRepository _repository;
        private readonly IMapper _mapper;

        public CreateAuthorCommandHandler(IAuthorRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<string> Handle(CreateAuthorCommand request, CancellationToken cancellationToken)
        {
            
            var author = new Author
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(author);
            return "eklendi";
        }
    }
}

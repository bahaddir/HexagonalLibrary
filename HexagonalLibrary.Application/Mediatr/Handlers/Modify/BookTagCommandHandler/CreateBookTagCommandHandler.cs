using AutoMapper;
using HesagonalLibrary.Domain.Entities;
using HexagonalLibrary.Application.Mediatr.Commands.BookTagCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.BookTagCommandHandlers
{
    public class CreateBookTagCommandHandler : IRequestHandler<CreateBookTagCommand, string>
    {
        private readonly IBookTagRepository _repository;
        private readonly IMapper _mapper;

        public CreateBookTagCommandHandler(IBookTagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<string> Handle(CreateBookTagCommand request, CancellationToken cancellationToken)
        {

            var bookTag = new BookTag
            {
                BookId = request.BookId,
                TagId = request.TagId,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(bookTag);
            return "eklendi";
        }
    }
}

using AutoMapper;
using HesagonalLibrary.Domain.Entities;
using HexagonalLibrary.Application.Mediatr.Commands.BookCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.BookCommandHandlers
{
    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, string>
    {
        private readonly IBookRepository _repository;
        private readonly IMapper _mapper;

        public CreateBookCommandHandler(IBookRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<string> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {

            var book = new Book
            {
                Title = request.Title,
                Price = request.Price,
                CategoryId = request.CategoryId,
                AuthorId = request.AuthorId,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(book);
            return "eklendi";
        }
    }
}

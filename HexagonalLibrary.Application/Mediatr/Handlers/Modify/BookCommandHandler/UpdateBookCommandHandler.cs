using HexagonalLibrary.Application.Mediatr.Commands.BookCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.BookCommandHandlers
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, string>
    {
        private readonly IBookRepository _repository;

        public UpdateBookCommandHandler(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _repository.GetByIdAsync(request.Id);
            if (book == null) return " bulunamadı";

            book.Title = request.Title;
            book.Price = request.Price;
            book.CategoryId = request.CategoryId;
            book.AuthorId = request.AuthorId;
            book.UpdatedDate = DateTime.Now;

            _repository.Update(book);

            return "güncellendi";
        }
    }
}

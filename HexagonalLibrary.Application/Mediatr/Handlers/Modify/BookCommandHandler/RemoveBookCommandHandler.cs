using HexagonalLibrary.Application.Mediatr.Commands.BookCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.BookCommandHandlers
{
    public class RemoveBookCommandHandler : IRequestHandler<RemoveBookCommand, string>
    {
        private readonly IBookRepository _repository;

        public RemoveBookCommandHandler(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> Handle(RemoveBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _repository.GetByIdAsync(request.Id);
            if (book == null) return "bulunamadı";

            _repository.Delete(book);
            return "silindi";
        }
    }
}

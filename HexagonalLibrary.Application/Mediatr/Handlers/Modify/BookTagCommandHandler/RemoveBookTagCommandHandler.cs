using HexagonalLibrary.Application.Mediatr.Commands.BookTagCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.BookTagCommandHandlers
{
    public class RemoveBookTagCommandHandler : IRequestHandler<RemoveBookTagCommand, string>
    {
        private readonly IBookTagRepository _repository;

        public RemoveBookTagCommandHandler(IBookTagRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> Handle(RemoveBookTagCommand request, CancellationToken cancellationToken)
        {
            var bookTag = await _repository.GetByIdAsync(request.Id);
            if (bookTag == null) return "bulunamadı";

            _repository.Delete(bookTag);
            return "silindi";
        }
    }
}

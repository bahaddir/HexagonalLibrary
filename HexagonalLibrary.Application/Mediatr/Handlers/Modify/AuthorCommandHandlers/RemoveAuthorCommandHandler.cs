using HexagonalLibrary.Application.Mediatr.Commands.AuthorCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.AuthorCommandHandlers
{
    public class RemoveAuthorCommandHandler : IRequestHandler<RemoveAuthorCommand, string>
    {
        private readonly IAuthorRepository _repository;

        public RemoveAuthorCommandHandler(IAuthorRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> Handle(RemoveAuthorCommand request, CancellationToken cancellationToken)
        {
            var author = await _repository.GetByIdAsync(request.Id);
            if (author == null) return "bulunamadı";

            _repository.Delete(author);
            return "silindi";
        }
    }
}

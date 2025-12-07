using HexagonalLibrary.Application.Mediatr.Commands.TagCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.TagCommandHandlers
{
    public class RemoveTagCommandHandler : IRequestHandler<RemoveTagCommand, string>
    {
        private readonly ITagRepository _repository;

        public RemoveTagCommandHandler(ITagRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> Handle(RemoveTagCommand request, CancellationToken cancellationToken)
        {
            var tag = await _repository.GetByIdAsync(request.Id);
            if (tag == null) return "bulunamadı";

            _repository.Delete(tag);
            return "silindi";
        }
    }
}

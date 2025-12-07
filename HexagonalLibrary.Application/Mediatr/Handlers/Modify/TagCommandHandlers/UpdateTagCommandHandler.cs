using HexagonalLibrary.Application.Mediatr.Commands.TagCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.TagCommandHandlers
{
    public class UpdateTagCommandHandler : IRequestHandler<UpdateTagCommand, string>
    {
        private readonly ITagRepository _repository;

        public UpdateTagCommandHandler(ITagRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> Handle(UpdateTagCommand request, CancellationToken cancellationToken)
        {
            var tag = await _repository.GetByIdAsync(request.Id);
            if (tag == null) return " bulunamadı";

            tag.TagName = request.TagName;
            tag.UpdatedDate = DateTime.Now;

            _repository.Update(tag);

            return "güncellendi";
        }
    }
}

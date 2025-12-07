using HexagonalLibrary.Application.Mediatr.Commands.BookTagCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.BookTagCommandHandlers
{
    public class UpdateBookTagCommandHandler : IRequestHandler<UpdateBookTagCommand, string>
    {
        private readonly IBookTagRepository _repository;

        public UpdateBookTagCommandHandler(IBookTagRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> Handle(UpdateBookTagCommand request, CancellationToken cancellationToken)
        {
            var bookTag = await _repository.GetByIdAsync(request.Id);
            if (bookTag == null) return " bulunamadı";

            bookTag.BookId = request.BookId;
            bookTag.TagId = request.TagId;
            bookTag.UpdatedDate = DateTime.Now;

            _repository.Update(bookTag);

            return "güncellendi";
        }
    }
}

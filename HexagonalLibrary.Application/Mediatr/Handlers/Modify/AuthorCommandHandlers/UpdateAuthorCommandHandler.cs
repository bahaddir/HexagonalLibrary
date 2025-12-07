using HexagonalLibrary.Application.Mediatr.Commands.AuthorCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.AuthorCommandHandlers
{
    public class UpdateAuthorCommandHandler : IRequestHandler<UpdateAuthorCommand, string>
    {
        private readonly IAuthorRepository _repository;

        public UpdateAuthorCommandHandler(IAuthorRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> Handle(UpdateAuthorCommand request, CancellationToken cancellationToken)
        {
            var author = await _repository.GetByIdAsync(request.Id);
            if (author == null) return " bulunamadı";

            author.FirstName = request.FirstName;
            author.LastName = request.LastName;
            author.UpdatedDate = DateTime.Now;

            _repository.Update(author); 

            return "güncellendi";
        }
    }
}

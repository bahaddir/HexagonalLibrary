using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Commands.AuthorCommands
{
    public class RemoveAuthorCommand : IRequest<string>
    {
        public int Id { get; set; }
        public RemoveAuthorCommand(int id) { Id = id; }
    }
}

using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Commands.BookCommands
{
    public class RemoveBookCommand : IRequest<string>
    {
        public int Id { get; set; }
        public RemoveBookCommand(int id) { Id = id; }
    }
}

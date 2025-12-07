using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Commands.BookTagCommands
{
    public class RemoveBookTagCommand : IRequest<string>
    {
        public int Id { get; set; }
        public RemoveBookTagCommand(int id) { Id = id; }
    }
}

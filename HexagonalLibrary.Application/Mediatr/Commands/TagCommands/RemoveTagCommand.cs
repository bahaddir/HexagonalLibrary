using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Commands.TagCommands
{
    public class RemoveTagCommand : IRequest<string>
    {
        public int Id { get; set; }
        public RemoveTagCommand(int id) { Id = id; }
    }
}

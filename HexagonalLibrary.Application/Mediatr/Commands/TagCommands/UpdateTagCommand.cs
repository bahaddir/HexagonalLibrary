using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Commands.TagCommands
{
    public class UpdateTagCommand : IRequest<string>
    {
        public int Id { get; set; }
        public string TagName { get; set; }

    }
}

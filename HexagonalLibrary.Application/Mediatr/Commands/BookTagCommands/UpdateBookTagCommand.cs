using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Commands.BookTagCommands
{
    public class UpdateBookTagCommand : IRequest<string>
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int TagId { get; set; }

    }
}

using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Commands.BookCommands
{
    public class UpdateBookCommand : IRequest<string>
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }

    }
}

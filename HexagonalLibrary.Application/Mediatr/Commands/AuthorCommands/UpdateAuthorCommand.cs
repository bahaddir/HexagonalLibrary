using MediatR;

namespace HexagonalLibrary.Application.Mediatr.Commands.AuthorCommands
{
    public class UpdateAuthorCommand : IRequest<string>
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}

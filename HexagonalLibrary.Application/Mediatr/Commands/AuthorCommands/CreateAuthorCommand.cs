using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Commands.AuthorCommands
{
    public class CreateAuthorCommand : IRequest<string>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}

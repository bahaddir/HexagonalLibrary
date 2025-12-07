using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Commands.BookTagCommands
{
    public class CreateBookTagCommand : IRequest<string>
    {
        public int BookId { get; set; }
        public int TagId { get; set; }

    }
}

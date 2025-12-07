using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Commands.TagCommands
{
    public class CreateTagCommand : IRequest<string>
    {
        public string TagName { get; set; }

    }
}

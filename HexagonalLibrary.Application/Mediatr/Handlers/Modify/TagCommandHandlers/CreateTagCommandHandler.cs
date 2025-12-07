using AutoMapper;
using HesagonalLibrary.Domain.Entities;
using HexagonalLibrary.Application.Mediatr.Commands.TagCommands;
using HexagonalLibrary.Domain.SecondaryPorts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Handlers.Modify.TagCommandHandlers
{
    public class CreateTagCommandHandler : IRequestHandler<CreateTagCommand, string>
    {
        private readonly ITagRepository _repository;
        private readonly IMapper _mapper;

        public CreateTagCommandHandler(ITagRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<string> Handle(CreateTagCommand request, CancellationToken cancellationToken)
        {

            var tag = new Tag
            {
                TagName = request.TagName,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(tag);
            return "eklendi";
        }
    }
}

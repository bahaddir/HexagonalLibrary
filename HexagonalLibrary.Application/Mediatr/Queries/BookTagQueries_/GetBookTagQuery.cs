using HexagonalLibrary.Application.Mediatr.Results.BookTagResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mediatr.Queries.BookTagQueries
{
    public class GetBookTagQuery : IRequest<List<GetBookTagQueryResult>>
    {
    }

}

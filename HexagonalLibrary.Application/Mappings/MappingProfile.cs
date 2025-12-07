using AutoMapper;
using HesagonalLibrary.Domain.Entities;
using HexagonalLibrary.Application.Mediatr.Commands.AuthorCommands;
using HexagonalLibrary.Application.Mediatr.Commands.BookCommands;
using HexagonalLibrary.Application.Mediatr.Commands.BookTagCommands;
using HexagonalLibrary.Application.Mediatr.Commands.CategoryCommands;
using HexagonalLibrary.Application.Mediatr.Commands.TagCommands;
using HexagonalLibrary.Application.Mediatr.Results.AuthorResults;
using HexagonalLibrary.Application.Mediatr.Results.BookResults;
using HexagonalLibrary.Application.Mediatr.Results.BookTagResults;
using HexagonalLibrary.Application.Mediatr.Results.CategoryResults;
using HexagonalLibrary.Application.Mediatr.Results.TagResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalLibrary.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            


            CreateMap<Author, GetAuthorQueryResult>(); 
            CreateMap<Author, GetAuthorByIdQueryResult>(); 
            CreateMap<Author, GetAuthorQueryResult>();
            CreateMap<CreateAuthorCommand, Author>();
            CreateMap<UpdateAuthorCommand, Author>();



            CreateMap<Book, GetBookQueryResult>();
            CreateMap<Book, GetBookByIdQueryResult>();
            CreateMap<CreateBookCommand, Book>();
            CreateMap<UpdateBookCommand, Book>();


            CreateMap<Category, GetCategoryQueryResult>();
            CreateMap<Category, GetCategoryByIdQueryResult>();
            CreateMap<CreateCategoryCommand, Category>();
            CreateMap<UpdateCategoryCommand, Category>();


            CreateMap<Tag, GetTagQueryResult>();
            CreateMap<Tag, GetTagByIdQueryResult>();
            CreateMap<CreateTagCommand, Tag>();
            CreateMap<UpdateTagCommand, Tag>();


            CreateMap<BookTag, GetBookTagQueryResult>();
            CreateMap<BookTag, GetBookTagByIdQueryResult>();
            CreateMap<CreateBookTagCommand, BookTag>();
            CreateMap<UpdateBookTagCommand, BookTag>();
        }
    }
}

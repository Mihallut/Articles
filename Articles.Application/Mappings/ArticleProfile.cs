using Articles.Application.Contracts.Articles;
using Articles.Application.Contracts.Tags;
using Articles.Domain.Entities;
using AutoMapper;

namespace Articles.Application.Mappings;

public class ArticleProfile : Profile
{
    public ArticleProfile()
    {
        CreateMap<Article, ArticleDto>()
            .ForMember(d => d.Tags, o => o.MapFrom(s => s.Tags));
    }
}

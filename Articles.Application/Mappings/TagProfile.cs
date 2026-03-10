using Articles.Application.Contracts.Tags;
using Articles.Domain.Entities;
using AutoMapper;

namespace Articles.Application.Mappings;

public class TagProfile : Profile
{
    public TagProfile()
    {
        CreateMap<Tag, TagDto>();
    }
}

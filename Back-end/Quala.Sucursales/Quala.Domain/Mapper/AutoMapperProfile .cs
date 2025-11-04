using AutoMapper;
using Quala.Domain.Dto;
using Quala.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Domain.Mapper
{
    public class AutoMapperProfile : Profile
    {
            
        public AutoMapperProfile()
        {
            CreateMap<UserModel, UserInformationDto>()
                .ForMember(
                dest => dest.RoutePhoto, 
                opt => opt.MapFrom(src => src.RoutePhoto) 
            )
            .ReverseMap()
            .ForMember(
                dest => dest.RoutePhoto, 
                opt => opt.MapFrom(src => src.RoutePhoto) 
            );
        }
    }
}

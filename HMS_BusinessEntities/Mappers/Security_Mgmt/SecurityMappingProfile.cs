using AutoMapper;
using HMS_BusinessEntities.Entities.Security_Mgmt;
using HMS_BusinessEntities.Models.Security_Mgmt;
using System;
using System.Collections.Generic;
using System.Text;

namespace HMS_BusinessEntities.Mappers.Security_Mgmt
{
    public class SecurityMappingProfile : Profile
    {
        public SecurityMappingProfile() {
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ReverseMap()
                .ForMember(dest => dest.UserId, opt => opt.Ignore());
        }
    }
}

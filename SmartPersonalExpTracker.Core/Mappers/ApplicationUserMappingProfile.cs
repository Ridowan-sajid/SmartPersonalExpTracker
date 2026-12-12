using AutoMapper;
using SmartPersonalExpTracker.Core.DTOs;
using SmartPersonalExpTracker.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPersonalExpTracker.Core.Mappers
{
    public class ApplicationUserMappingProfile:Profile
    {
        public ApplicationUserMappingProfile() {  
            CreateMap<ApplicationUser, AuthResponseDto>()
                .ForMember(dest => dest.Token, opt => opt.Ignore())
                .ReverseMap();
        }
       
    }
}

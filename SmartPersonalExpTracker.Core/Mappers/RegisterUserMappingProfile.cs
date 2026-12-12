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
    public class RegisterUserMappingProfile : Profile
    {
        public RegisterUserMappingProfile()
        {
            CreateMap<ApplicationUser, RegisterDto>()
                .ReverseMap();
        }

    }
}

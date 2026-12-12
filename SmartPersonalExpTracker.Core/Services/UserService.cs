using AutoMapper;
using SmartPersonalExpTracker.Core.DTOs;
using SmartPersonalExpTracker.Core.Entities;
using SmartPersonalExpTracker.Core.RepositoryContracts;
using SmartPersonalExpTracker.Core.ServiceContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPersonalExpTracker.Core.Services
{
    public class UserService : IUserService
    {
        public readonly IUserRepository _userRepository;
        public readonly IMapper _mapper;
        public UserService(IUserRepository userRepository,IMapper mapper) { 
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<AuthResponseDto?> Login(LoginDto loginDto)
        {
            ApplicationUser? response = await _userRepository.GetUserByEmailAndPassword(loginDto.Email,loginDto.Password);

            if (response == null)
            {
                return null;
            }

            return _mapper.Map<AuthResponseDto?>(response);

        }

        public async Task<AuthResponseDto?> Register(RegisterDto registerDto)
        {
            ApplicationUser applicationUser = _mapper.Map<ApplicationUser>(registerDto);
            
            ApplicationUser? response = await _userRepository.AddUser(applicationUser);

            if (response == null)
            {
                return null;
            }

            return _mapper.Map<AuthResponseDto?>(response);
        }
    }
}

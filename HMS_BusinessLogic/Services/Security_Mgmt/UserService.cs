using AutoMapper;
using HMS_BusinessEntities.Entities.Security_Mgmt;
using HMS_BusinessEntities.Models.Security_Mgmt;
using HMS_BusinessLogic.Interfaces.Security_Mgmt;
using HMS_DataAccess.UOW;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HMS_BusinessLogic.Services.Security_Mgmt
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public UserService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _uow.Users.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var u = await _uow.Users.GetByIdAsync(id);
            return u == null ? null : _mapper.Map<UserDto>(u);
        }

        public async Task<UserDto> CreateAsync(UserDto dto)
        {
            var existing = await _uow.Users.GetByUserNameAsync(dto.UserName);
            if(existing != null)
            {
                return null!;
            }
            var entity = _mapper.Map<User>(dto);
            entity.Created_Date = DateTime.UtcNow;
            entity.Password = new PasswordHasher<User>().HashPassword(entity, dto.Password);
            entity.IsActive = true;

            await _uow.Users.AddAsync(entity);
            await _uow.CompleteAsync();

            return _mapper.Map<UserDto>(entity);
        }

        public async Task<bool> UpdateAsync(int id, UserDto dto)
        {
            var existing = await _uow.Users.GetByIdAsync(id);
            if (existing == null) return false;

            // apply allowed updates
            existing.UserName = dto.UserName;
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                existing.Password = new PasswordHasher<User>().HashPassword(existing, dto.Password);
            }
            existing.IsActive = dto.IsActive;
            existing.Updated_Date = DateTime.UtcNow;
            existing.Updated_By = dto.Updated_By;

            _uow.Users.Update(existing);
            await _uow.CompleteAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _uow.Users.GetByIdAsync(id);
            if (existing == null) return false;

            _uow.Users.Remove(existing);
            await _uow.CompleteAsync();
            return true;
        }

        public async Task<UserDto?> GetByUsernameAsync(string username)
        {
            var u = await _uow.Users.GetByUserNameAsync(username);
            return u == null ? null : _mapper.Map<UserDto>(u);
        }
    }
}

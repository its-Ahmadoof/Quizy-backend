//using Quizzy.Backend.Core.Constant;
//using Quizzy.Backend.Core.Entities;
//using Quizzy.Backend.Core.Interfaces;
//using Quizzy.Backend.Infrastructure.Specifications;
//using Quizzy.Backend.Service.IServices;
//using StackExchange.Redis;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Quizzy.Backend.Service.Services
//{
//    public class UserRoleService(IUnitOfWork uow) : IUserRoleService
//    {
//        public async Task<IEnumerable<UserRole>> GetAllAsync(CancellationToken ct = default)
//        {
//            var spec = new BaseSpecification<UserRole>().UseCache(CacheKeys<UserRole>.All);
//            var roles = await uow.UserRoleRepository.GetAllAsync();
//            return await uow.UserRoleRepository.ListAsync(spec, ct);
//        }
//        public async Task<UserRole> GetByIdAsync(Guid id)
//        {
//            var role = await uow.UserRoleRepository.GetByIdAsync(id);
//            if (role == null)
//            {
//                throw new ValidationException("This Role is not exist");
//            }
//            return role;
//        }
//        public async Task<UserRole> GetByNameAsync(string rolename)
//        {
//            var role = await uow.UserRoleRepository.GetByItemAsync(r => r.UserRoleName == rolename);
//            if (role == null)
//            {
//                throw new ValidationException("Role not found");
//            }
//            return role;
//        }
//        public async Task<Guid> AddAsync(string rolename, List<Guid> userId)
//        {
//            var user = await uow.UserRepository.GetByIdsAsync(userId);
//            var role = new UserRole
//            {
//                Id = Guid.NewGuid(),
//                UserRoleName = rolename,
//                Users = user.ToList()
//            };

//            await uow.UserRoleRepository.AddAsync(role);
//            await uow.CompleteAsync();

//            return role.Id;
//        }
//        public async Task<Guid> UpdateAsync(Guid roleId, string rolename, List<Guid> users)
//        {
//            var role = await uow.UserRoleRepository.GetByIdAsync(roleId);
//            var user = await uow.UserRepository.GetByIdsAsync(users);
//            if (role == null)
//            {
//                throw new ValidationException("Role not found");
//            }
//            role.UserRoleName = rolename;
//            role.Users = user.ToList();

//            await uow.UserRoleRepository.UpdateAsync(role);
//            await uow.CompleteAsync();

//            return role.Id;

//        }
//        public async Task<Guid> DeleteAsync(Guid Id)
//        {
//            var role = await uow.UserRoleRepository.GetByIdAsync(Id);
//            if (role == null)
//            {
//                throw new ValidationException("Role not found");
//            }
//            await uow.UserRoleRepository.DeleteAsync(role);
//            await uow.CompleteAsync();
//            return role.Id;

//        }

//    }

//}

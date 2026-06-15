using AegisPlatform.DAL;
using AegisPlatform.Domain.Authorization;

namespace AegisPlatform.Service
{
    public class RoleService: IRoleService
    {
        private readonly IRoleRepository _roleRepo;

        public RoleService(IRoleRepository roleRepo)
        {
            _roleRepo = roleRepo;
        }
       /// <summary>
       /// 获取角色
       /// </summary>
       /// <returns></returns>
        public async Task<List<SysRole>> GetRoles()
        {
            return await _roleRepo.GetListAsync();
        }
        /// <summary>
        /// 创建新的角色
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task CreateRole(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                throw new Exception("角色名不能为空");

            await _roleRepo.InsertAsync(new SysRole
            {

                name = roleName
            });
        }
    }
}

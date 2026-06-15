using System;
using System.Collections.Generic;
using System.Text;
using AegisPlatform.Domain.Authorization;

namespace AegisPlatform.Service
{
    public interface IRoleService
    {
        /// <summary>
        /// 获取角色
        /// </summary>
        /// <returns></returns>
        public Task<List<SysRole>> GetRoles();

        /// <summary>
        /// 创建新的角色
        /// </summary>
        /// <param name="roleName"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public Task CreateRole(string roleName);
    }
}

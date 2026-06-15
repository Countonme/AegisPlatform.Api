using System.Collections.Generic;
using System.Threading.Tasks;
using AegisPlatform.Domain.Authorization; // 根据实际命名空间替换

namespace AegisPlatform.DAL
{
    public interface IRoleRepository
    {
        Task<List<SysRole>> GetListAsync();
        Task InsertAsync(SysRole role);
    }
}

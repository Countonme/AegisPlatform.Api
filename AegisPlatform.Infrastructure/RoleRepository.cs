using System;
using System.Collections.Generic;
using System.Text;
using AegisPlatform.Domain.Authorization;
using Microsoft.EntityFrameworkCore;
using AegisPlatform.DAL;

namespace AegisPlatform.Infrastructure
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _db;

        public RoleRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<SysRole>> GetListAsync()
        {
            return await _db.SysRoles.ToListAsync();
        }

        public async Task InsertAsync(SysRole role)
        {
            _db.SysRoles.Add(role);
            await _db.SaveChangesAsync();
        }
    }
}

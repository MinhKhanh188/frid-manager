using System.Collections.Generic;
using System.Linq;
using Abp.Localization;
using Microsoft.EntityFrameworkCore;
using MEFOBASE.EntityFrameworkCore;
using System.IO;
using System;

namespace MEFOBASE.Migrations.Seed.Host
{
    public class DefaultAdministrativeCategoryCreator
    {
        // private readonly MEFOBASEDbContext _context;



        // public DefaultAdministrativeCategoryCreator(MEFOBASEDbContext context)
        // {
        //     _context = context;
        // }

        // public void Create()
        // {
        //     if (!_context.AdministrativeCategories.Any())
        //     {
        //         var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        //         var filePath = Path.Combine(baseDir, @"../../../../MEFOBASE.EntityFrameworkCore/Migrations/Seed/SeedFiles/adiministrativeCategory.sql");
        //         var fullPath = Path.GetFullPath(filePath);
        //         var sql = File.ReadAllText(fullPath);
        //         _context.Database.ExecuteSqlRaw(sql);
        //     }
        // }
    }
}

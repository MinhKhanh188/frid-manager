using MEFOBASE.EntityFrameworkCore;

namespace MEFOBASE.Migrations.Seed.Host
{
    public class InitialHostDbBuilder
    {
        private readonly MEFOBASEDbContext _context;

        public InitialHostDbBuilder(MEFOBASEDbContext context)
        {
            _context = context;
        }

        public void Create()
        {
            new DefaultEditionCreator(_context).Create();
            new DefaultLanguagesCreator(_context).Create();
            new HostRoleAndUserCreator(_context).Create();
            new DefaultSettingsCreator(_context).Create();
            //new DefaultAdministrativeCategoryCreator(_context).Create();

            _context.SaveChanges();
        }
    }
}


using ProgressHub.Models;
using ProgressHub.Repositories;
using ProgressHub.Data;



namespace ProgressHub.Factories
{

    public class UnitOfWork : IUnitOfWork
    {
        public IRepository<Achiever> achievers { get; private set; }

        public IRepository<Goal> goals { get; private set; }

        public IRepository<Visitor> visitors { get; private set; }

        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            achievers = new Repository<Achiever>(_context);

            goals = new Repository<Goal>(_context);

            visitors = new Repository<Visitor>(_context);

            // etc

        }

        public int CommitChanges()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public IRepository<T> Repository<T>() where T : class
        {
            return new Repository<T>(_context);
        }

    }

}


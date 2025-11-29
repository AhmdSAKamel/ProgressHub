using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProgressHub.Models;
using ProgressHub.Repositories;



namespace ProgressHub.Factories
{

    public interface IUnitOfWork : IDisposable // It's used to ensure that all the resources are disposed of after use.
    {
        IRepository<Achiever> achievers { get; }

        IRepository<Goal> goals { get; }

        IRepository<Visitor> visitors { get; }

        int CommitChanges();    // It's gonna be used to save all the changes that happened in the database.

    }

}

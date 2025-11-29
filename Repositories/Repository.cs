using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Expressions;
using ProgressHub.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;



namespace ProgressHub.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {

        protected AppDbContext context;

        public Repository(AppDbContext outContext)      // Here we're gonna initialize our DBContext
        {
            this.context = outContext;          // We got the context to implement the code accordingly.
        }

        public T FindById(int id)
        {

            /*
              Set<T>() = gets the DbSet<T> for the given entity type T.
              A DbSet<T> represents the collection/table of entities of type T in the database.
            */

            return context.Set<T>().Find(id);
        }

        public T FindById(int? id)
        {
            if (id != null)
            {
                return context.Set<T>().Find(id);
            }
            else
            {
                return null;
            }

        }

        public T FindById(string id)
        {
            return context.Set<T>().Find(id);
        }

        public IEnumerable<T> FindAll()
        {
            return context.Set<T>().ToList();

            /*
            context.Set<T>() returns a DbSet<T>, which implements IQueryable<T> (not just IEnumerable<T>).
            That means the query is not executed yet — it’s deferred.
            Only when you actually iterate (e.g., with foreach, ToList(), Count(), etc.) EF Core will send the query to the database.
             Differences:
            With .ToList() → query executes immediately, data loaded into memory.
            Without .ToList() → query stays as an expression, can be further filtered (Where, OrderBy, etc.) before execution.
            This makes the second option more flexible, but the first ensures you’ve already pulled everything into memory.          
            */

        }

        public async Task<T> FindByIdAsync(int id)
        {
            return await context.Set<T>().FindAsync(id);   // Set is a generic method.
        }

        public async Task<IEnumerable<T>> FindAllAsync()
        {
            return await context.Set<T>().ToListAsync();
        }

        public async Task<IEnumerable<T>> FindAllAsync(params string[] agers)
        {
            /*
                Start with the table (DbSet<T>) for the entity.
                Keep it as IQueryable<T> so more query parts can be added.

            - If T = Customer, and you call FindAllAsync("Orders"),
              EF Core will return all customers and eagerly load their orders.
            - That means: Customer X (Id=1) will come with Order Y (CustomerId=1).
            - SQL generated is like: SELECT * FROM Customers
                          LEFT JOIN Orders ON Customers.Id = Orders.CustomerId
            */

            IQueryable<T> query = context.Set<T>();

            if (agers.Length > 0)
            {
                foreach (var ager in agers)
                {
                    query = query.Include(ager);
                }

            }

            return await query.ToListAsync();
        }

        /*
        Expression<Func<T, bool>> = not just a function, but an expression tree describing the function.
        EF Core needs an expression tree so it can analyze the lambda and translate it into SQL.
        Example:
        repo.SelectOne(c => c.Id == 5)
        With Expression<Func<T,bool>>
        EF Core reads c.Id == 5, converts it into SQL →
        SELECT TOP(2) * FROM Customers WHERE Id = 5
        With just Func<T,bool>:
        EF Core can’t translate it to SQL. It would first pull all rows from the database, 
        then filter them in memory (.Where() in LINQ-to-Objects). That’s inefficient and can be huge performance hit.     
        */

        public T SelectOne(Expression<Func<T, bool>> match)
        {
            return context.Set<T>().SingleOrDefault(match);
        }

        public IEnumerable<T> SelectAll(Expression<Func<T, bool>> match)
        {
            return context.Set<T>().Where(match).ToList();
        }

        public async Task<IEnumerable<T>> SelectAllAsync(Expression<Func<T, bool>> match)
        {
            return await context.Set<T>().Where(match).ToListAsync();
        }

        public IEnumerable<T> FindAll(params string[] agers)
        {
            IQueryable<T> query = context.Set<T>();

            if (agers.Length > 0)
            {
                foreach (var ager in agers)
                {
                    query = query.Include(ager);
                }
            }

            return query.ToList();
        }

        public void AddOne(T myItem)
        {
            context.Set<T>().Add(myItem);

            context.SaveChanges();
        }

        public void AddList(IEnumerable<T> myItem)
        {
            context.Set<T>().AddRange(myItem);

            context.SaveChanges();
        }

        public void UpdateOne(T myItem)
        {
            context.Set<T>().Update(myItem);

            context.SaveChanges();
        }

        public void UpdateList(IEnumerable<T> myItem)
        {
            context.Set<T>().UpdateRange(myItem);

            context.SaveChanges();
        }

        public void DeleteOne(T myItem)
        {
            context.Set<T>().Remove(myItem);

            context.SaveChanges();
        }

        public void DeleteList(IEnumerable<T> myItem)
        {
            context.Set<T>().RemoveRange(myItem);

            context.SaveChanges();
        }

    }

}


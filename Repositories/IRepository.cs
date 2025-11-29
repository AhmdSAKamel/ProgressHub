
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Expressions;


namespace ProgressHub.Repositories
{
    public interface IRepository<T> where T : class
    {

        T FindById(int id);

        T FindById(int? id);

        T FindById(string id);

        IEnumerable<T> FindAll();

        IEnumerable<T> FindAll(params string[] agers);

        T SelectOne(Expression<Func<T, bool>> match);

        public IEnumerable<T> SelectAll(Expression<Func<T, bool>> match);
        public Task<IEnumerable<T>> SelectAllAsync(Expression<Func<T, bool>> match);

        Task<T> FindByIdAsync(int id);

        Task<IEnumerable<T>> FindAllAsync();

        Task<IEnumerable<T>> FindAllAsync(params string[] agers);

        void AddOne(T myItem);
        void AddList(IEnumerable<T> myItem);

        void UpdateOne(T myItem);
        void UpdateList(IEnumerable<T> myItem);

        void DeleteOne(T myItem);
        void DeleteList(IEnumerable<T> myItem);

    }

}

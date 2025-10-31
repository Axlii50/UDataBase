using System.Collections.Generic;
using System.Threading.Tasks;


namespace UDataBase
{
    public interface IDataService
    {
        IEnumerable<T> Execute<T>(QueryDefinition<T> query);
        Task<IEnumerable<T>> ExecuteAsync<T>(QueryDefinition<T> query);
    }
}

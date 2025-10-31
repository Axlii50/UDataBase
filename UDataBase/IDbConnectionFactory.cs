using System.Data;


namespace UDataBase
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}

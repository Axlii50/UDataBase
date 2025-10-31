using System;

namespace UDataBase
{

    public readonly struct QueryDefinition<T>
    {
        public string Sql { get; }
        public object Parameters { get; }

        public QueryDefinition(string sql, object parameters = null)
        {
            if (string.IsNullOrWhiteSpace(sql))
                throw new ArgumentException("SQL must not be null or empty", nameof(sql));

            Sql = sql;
            Parameters = parameters;
        }
    }
}

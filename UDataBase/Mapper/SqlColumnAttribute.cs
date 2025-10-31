using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace UDataBase.Mapper
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class SqlColumnAttribute : Attribute
    {
        public string Name { get; }
        public SqlColumnAttribute(string name) => Name = name;
    }

    public static class SqlParameterHelper
    {
        public static object MapToSqlParameters<T>(T obj)
        {
            if (obj == null)
                return null;

            var type = obj.GetType();
            var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            var dict = new Dictionary<string, object>();

            foreach (var prop in props)
            {
                // Pomijamy właściwości oznaczone [IgnoreSql]
                if (prop.GetCustomAttribute<IgnoreSqlAttribute>() != null)
                    continue;

                var attr = prop.GetCustomAttribute<SqlColumnAttribute>();
                var paramName = attr?.Name ?? prop.Name;
                var value = prop.GetValue(obj);
                dict[paramName] = value;
            }

            return dict;
        }
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class IgnoreSqlAttribute : Attribute { }
}

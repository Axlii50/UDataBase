using Dapper;
using System;
using System.Linq;
using System.Reflection;

namespace UDataBase.Mapper
{
    public static class SqlColumnMapperRegistration
    {
        public static void RegisterAllWithSqlColumnAttribute(params Assembly[] assemblies)
        {
            var types = assemblies
                .SelectMany(a =>
                {
                    try
                    {
                        return a.GetTypes();
                    }
                    catch (ReflectionTypeLoadException ex)
                    {
                        return ex.Types.Where(t => t != null);
                    }
                    catch
                    {
                        return Array.Empty<Type>();
                    }
                })
                .Where(t => t.IsClass && !t.IsAbstract && t.GetProperties()
                    .Any(p => p.GetCustomAttribute<SqlColumnAttribute>() != null));

            if (types.Count() == 0) return;

            foreach (var type in types)
            {
                Console.WriteLine($"Registering SQL column mapping for type: {type.FullName}");
                SqlMapper.SetTypeMap(type, new SqlColumnTypeMap(type));
            }
        }
    }
}

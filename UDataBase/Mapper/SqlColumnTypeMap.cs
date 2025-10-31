using Dapper;
using System;
using System.Linq;
using System.Reflection;

namespace UDataBase.Mapper
{
    public class SqlColumnTypeMap : SqlMapper.ITypeMap
    {
        private readonly Type _type;
        private readonly DefaultTypeMap _default;

        public SqlColumnTypeMap(Type type)
        {
            _type = type;
            _default = new DefaultTypeMap(type);
        }

        public ConstructorInfo FindConstructor(string[] names, Type[] types) =>
            _default.FindConstructor(names, types);

        public SqlMapper.IMemberMap GetMember(string columnName)
        {
            var property = _type
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p =>
                    p.GetCustomAttribute<SqlColumnAttribute>()?.Name.Equals(columnName, StringComparison.OrdinalIgnoreCase) == true);

            if (property != null)
                return new CustomMemberMap(columnName, property);

            return _default.GetMember(columnName);
        }

        public ConstructorInfo FindExplicitConstructor() =>
            _default.FindExplicitConstructor();

        public SqlMapper.IMemberMap GetConstructorParameter(ConstructorInfo constructor, string columnNames) =>
            _default.GetConstructorParameter(constructor, columnNames);
    }
}

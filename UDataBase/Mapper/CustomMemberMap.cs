using Dapper;
using System;
using System.Reflection;

namespace UDataBase.Mapper
{
    public class CustomMemberMap : SqlMapper.IMemberMap
    {
        public CustomMemberMap(string columnName, PropertyInfo property)
        {
            ColumnName = columnName;
            Property = property;
        }

        public string ColumnName { get; }

        public FieldInfo Field => null;

        public Type MemberType => Property.PropertyType;

        public ParameterInfo Parameter => null;

        public PropertyInfo Property { get; }

        public string MemberName => Property.Name;
    }
}

namespace SqlQueryBuilder.Query;

public class TableSource
{
    public string TableName { get; }
    public string? Alias { get; }

    public TableSource(string tableName, string? alias = null)
    {
        TableName = tableName;
        Alias = alias;
    }

    public string ToSql() => Alias is not null ? $"[{TableName}] AS [{Alias}]" : $"[{TableName}]";
    public string Reference() => Alias ?? TableName;
}

namespace SqlQueryBuilder.Query;

public class Column
{
    public string TableReference { get; }
    public string ColumnName { get; }
    public string? Alias { get; }

    public Column(string tableReference, string columnName, string? alias = null)
    {
        TableReference = tableReference;
        ColumnName = columnName;
        Alias = alias;
    }

    public string ToSql()
    {
        var col = $"[{TableReference}].[{ColumnName}]";
        return Alias is not null ? $"{col} AS [{Alias}]" : col;
    }
}

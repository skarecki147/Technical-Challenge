using System.Text;

namespace SqlQueryBuilder.Query;

public class QueryBuilder
{
    private TableSource? _from;
    private readonly List<Column> _columns = [];
    private readonly List<JoinClause> _joins = [];
    private WhereCondition? _where;

    public QueryBuilder From(string tableName, string? alias = null)
    {
        _from = new TableSource(tableName, alias);
        return this;
    }

    public QueryBuilder Select(string tableRef, string column, string? alias = null)
    {
        _columns.Add(new Column(tableRef, column, alias));
        return this;
    }

    public QueryBuilder SelectAll()
    {
        _columns.Clear();
        return this;
    }

    public QueryBuilder InnerJoin(string tableName, string? tableAlias,
        string leftTableRef, string leftColumn,
        string rightTableRef, string rightColumn)
    {
        _joins.Add(new JoinClause(JoinType.Inner,
            new TableSource(tableName, tableAlias),
            leftTableRef, leftColumn,
            rightTableRef, rightColumn));
        return this;
    }

    public QueryBuilder LeftJoin(string tableName, string? tableAlias,
        string leftTableRef, string leftColumn,
        string rightTableRef, string rightColumn)
    {
        _joins.Add(new JoinClause(JoinType.Left,
            new TableSource(tableName, tableAlias),
            leftTableRef, leftColumn,
            rightTableRef, rightColumn));
        return this;
    }

    public QueryBuilder RightJoin(string tableName, string? tableAlias,
        string leftTableRef, string leftColumn,
        string rightTableRef, string rightColumn)
    {
        _joins.Add(new JoinClause(JoinType.Right,
            new TableSource(tableName, tableAlias),
            leftTableRef, leftColumn,
            rightTableRef, rightColumn));
        return this;
    }

    public QueryBuilder Where(WhereCondition condition)
    {
        _where = condition;
        return this;
    }

    public string Build()
    {
        if (_from is null)
            throw new InvalidOperationException("FROM clause is required.");

        var sb = new StringBuilder();

        var selectPart = _columns.Count > 0
            ? string.Join(",\n       ", _columns.Select(c => c.ToSql()))
            : "*";

        sb.AppendLine($"SELECT {selectPart}");
        sb.AppendLine($"FROM   {_from.ToSql()}");

        foreach (var join in _joins)
            sb.AppendLine(join.ToSql());

        if (_where is not null)
            sb.AppendLine($"WHERE  {_where.ToSql()}");

        return sb.ToString().TrimEnd();
    }
}

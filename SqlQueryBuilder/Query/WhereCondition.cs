namespace SqlQueryBuilder.Query;

public abstract class WhereCondition
{
    public abstract string ToSql();

    public static WhereCondition And(WhereCondition left, WhereCondition right) => new AndCondition(left, right);
    public static WhereCondition Or(WhereCondition left, WhereCondition right) => new OrCondition(left, right);
    public static WhereCondition Equals(string tableRef, string column, object value) => new SimpleCondition(tableRef, column, "=", value);
    public static WhereCondition NotEquals(string tableRef, string column, object value) => new SimpleCondition(tableRef, column, "<>", value);
    public static WhereCondition GreaterThan(string tableRef, string column, object value) => new SimpleCondition(tableRef, column, ">", value);
    public static WhereCondition LessThan(string tableRef, string column, object value) => new SimpleCondition(tableRef, column, "<", value);
}

public class SimpleCondition : WhereCondition
{
    private readonly string _tableRef;
    private readonly string _column;
    private readonly string _op;
    private readonly object _value;

    public SimpleCondition(string tableRef, string column, string op, object value)
    {
        _tableRef = tableRef;
        _column = column;
        _op = op;
        _value = value;
    }

    public override string ToSql()
    {
        var val = _value is string s ? $"'{s}'" : _value.ToString();
        return $"[{_tableRef}].[{_column}] {_op} {val}";
    }
}

public class AndCondition : WhereCondition
{
    private readonly WhereCondition _left;
    private readonly WhereCondition _right;

    public AndCondition(WhereCondition left, WhereCondition right)
    {
        _left = left;
        _right = right;
    }

    public override string ToSql() => $"({_left.ToSql()} AND {_right.ToSql()})";
}

public class OrCondition : WhereCondition
{
    private readonly WhereCondition _left;
    private readonly WhereCondition _right;

    public OrCondition(WhereCondition left, WhereCondition right)
    {
        _left = left;
        _right = right;
    }

    public override string ToSql() => $"({_left.ToSql()} OR {_right.ToSql()})";
}

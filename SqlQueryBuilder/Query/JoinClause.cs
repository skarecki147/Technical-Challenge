namespace SqlQueryBuilder.Query;

public class JoinClause
{
    public JoinType JoinType { get; }
    public TableSource Table { get; }
    public string LeftTableRef { get; }
    public string LeftColumn { get; }
    public string RightTableRef { get; }
    public string RightColumn { get; }

    public JoinClause(JoinType joinType, TableSource table,
        string leftTableRef, string leftColumn,
        string rightTableRef, string rightColumn)
    {
        JoinType = joinType;
        Table = table;
        LeftTableRef = leftTableRef;
        LeftColumn = leftColumn;
        RightTableRef = rightTableRef;
        RightColumn = rightColumn;
    }

    public string ToSql()
    {
        var keyword = JoinType switch
        {
            JoinType.Inner => "INNER JOIN",
            JoinType.Left => "LEFT OUTER JOIN",
            JoinType.Right => "RIGHT OUTER JOIN",
            JoinType.FullOuter => "FULL OUTER JOIN",
            _ => "INNER JOIN"
        };

        return $"{keyword} {Table.ToSql()} ON [{LeftTableRef}].[{LeftColumn}] = [{RightTableRef}].[{RightColumn}]";
    }
}

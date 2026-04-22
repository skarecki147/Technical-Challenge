using SqlQueryBuilder.Query;

Console.WriteLine("SQL Query Builder Demo\n");

var q1 = new QueryBuilder()
    .From("Users")
    .Select("Users", "Id")
    .Select("Users", "Name")
    .Select("Users", "Email")
    .Build();

Console.WriteLine("Example 1: Simple SELECT");
Console.WriteLine(q1);
Console.WriteLine();

var q2 = new QueryBuilder()
    .From("Users", "u")
    .Select("u", "Id", "UserId")
    .Select("u", "Name", "FullName")
    .Build();

Console.WriteLine("Example 2: Table and column aliases");
Console.WriteLine(q2);
Console.WriteLine();

var q3 = new QueryBuilder()
    .From("Events")
    .Select("Events", "Id")
    .Select("Events", "Title")
    .Select("EventAttendee", "AttendeeId")
    .InnerJoin("EventAttendee", null, "Events", "Id", "EventAttendee", "EventId")
    .InnerJoin("Attendee", null, "EventAttendee", "AttendeeId", "Attendee", "Id")
    .Build();

Console.WriteLine("Example 3: Multiple INNER JOINs");
Console.WriteLine(q3);
Console.WriteLine();

var q4 = new QueryBuilder()
    .From("Events")
    .SelectAll()
    .InnerJoin("EventAttendee", null, "Events", "Id", "EventAttendee", "EventId")
    .InnerJoin("Attendee", null, "EventAttendee", "AttendeeId", "Attendee", "Id")
    .Where(
        WhereCondition.Or(
            WhereCondition.Equals("Attendee", "Name", "bob"),
            WhereCondition.Equals("Events", "Important", 1)
        )
    )
    .Build();

Console.WriteLine("Example 4: WHERE with OR (from requirements spec)");
Console.WriteLine(q4);
Console.WriteLine();

var q5 = new QueryBuilder()
    .From("Orders", "o")
    .Select("o", "Id", "OrderId")
    .Select("o", "Total")
    .Select("c", "Name", "CustomerName")
    .LeftJoin("Customers", "c", "o", "CustomerId", "c", "Id")
    .Where(
        WhereCondition.And(
            WhereCondition.GreaterThan("o", "Total", 100),
            WhereCondition.Or(
                WhereCondition.Equals("c", "Country", "Poland"),
                WhereCondition.Equals("c", "Country", "Germany")
            )
        )
    )
    .Build();

Console.WriteLine("Example 5: LEFT JOIN with complex WHERE (AND + OR)");
Console.WriteLine(q5);

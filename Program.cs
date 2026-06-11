Console.Write("Name:    ");
var userName = Console.ReadLine()!;
// Console.Write("Age:     ");
// int userAge = int.Parse(Console.ReadLine()!);

string Time()
{
    if (DateTime.Now.Hour >= 22 && DateTime.Now.Hour <= 6)
        return "night";
    else if (DateTime.Now.Hour >= 18)
        return "evening";
    else if (DateTime.Now.Hour >= 12)
        return "afternoon";
    else if (DateTime.Now.Hour <= 12)
        return "morning";
    else
        return "unknown time";

}
string Message()
{
    switch (Time())
    {
        case "night":
            return $"It's the middle of the night, {userName}! Better get to bed!";
        case "evening":
            return $"Good evening, {userName}! Time for a cup of tea perhaps?";
        case "afternoon":
            return $"Good afternoon, {userName}! I hope your day is going well so far";
        case "morning":
            return $"Good morning, {userName}! I hope you will have a wonderful day!";
        default:
            return $"{userName}, what time is it?? I am confused";
    }
}

Console.WriteLine(Message());
using System;

int points = 75;
string rate;

if (points >= 90)
{
    rate = "A";
}
else if (points >= 75)
{
    rate = "B";
}
else if (points >= 60)
{
    rate = "C";
}
else if (points >= 50)
{
    rate = "D";
}
else
{
    rate = "F";
}

Console.WriteLine($"Your rate: {rate}");

// switch method
/* switch (points)
{
    case >= 90:
        rate = "A";
        break;
    case >= 75:
        rate = "B";
        break;
    case >= 60:
        rate = "C";
        break;
    case >= 50:
        rate = "D";
        break;
    default:
        rate = "F";
        break;
}

Console.WriteLine($"Your rate: {rate}");
*/
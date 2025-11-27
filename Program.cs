Console.ForegroundColor = ConsoleColor.Green;

double Total_scores = 0;
int Total_vahed = 0;
bool tf = true;

while (tf = true)
{
    Console.Write("Enter a Scores: ");
    double input_scores = double.Parse(Console.ReadLine());

    if (input_scores >= 0 && input_scores <= 20)
    {
        Console.Write("Enter a vahed: ");
        int input_vahrd  = int.Parse(Console.ReadLine());
        Total_scores += (input_scores * input_vahrd);
        Total_vahed += input_vahrd;
    }
    else
    {
        break;
    }
}
Console.WriteLine("--------------------------");
Console.WriteLine("Total Scores: {0}", Total_scores);
Console.WriteLine("Total vahed: {0}", Total_vahed);
Console.WriteLine("Final Score: {0}", Total_scores / Total_vahed);
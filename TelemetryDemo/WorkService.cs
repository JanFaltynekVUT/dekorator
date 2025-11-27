using System;

public class WorkService : IWorkService
{
    public int Compute(int iterations)
    {
        Console.WriteLine($"[WorkService] Spouštím výpočty pro {iterations} iterací…");

        var sum = 0;
        for (int i = 0; i < iterations; i++)
        {
            sum += (i * 1234567) % 97;
        }

        return sum;
    }
}

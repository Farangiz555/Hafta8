using System;

public class Program
{
    public static void Main(string[] args)
    {
        int[] sonlar = { 10, 20, 30 };
        int yigindi = 0;

        for (int i = 0; i < sonlar.Length; i++)
        {
            yigindi += sonlar[i];
        }

        double ortacha = (double)yigindi / sonlar.Length;
       Console.Write("Taom narxini kiriting: ");
double narx = double.Parse(Console.ReadLine());
Console.Write("Nechta taom: ");
int miqdor = int.Parse(Console.ReadLine());
double taomlarNarxi = narx * miqdor;
double xizmatHaqi = taomlarNarxi * 0.10;
double jami = taomlarNarxi + xizmatHaqi;
Console.WriteLine($"Taomlar narxi: {Math.Round(taomlarNarxi)} so'm");
Console.WriteLine($"Xizmat haqi (10%): {Math.Round(xizmatHaqi)} so'm");
Console.WriteLine($"JAMI TO'LOV: {Math.Round(jami)} so'm");
    }
}

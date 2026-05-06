using System;
using System.Globalization;
public class Program
{
    public static void Main()
    {
        Console.WriteLine("qual o valor da compra?");
        double valor = double.Parse(Console.ReadLine());
        double desconto = valor * 0.1;
        if (valor >= 100)
        {
            Console.WriteLine("Sua compra excedeu R$100 e ganhou um desconto de 10%");
            Console.WriteLine($"Voce iria R${valor}");
            Console.WriteLine($"Teve R${desconto} de desconto");
            Console.WriteLine($"Agora pagara R${valor - desconto}");
        }
        else
        {
            Console.WriteLine($"Sua compra ficou R${valor}");
        }
    }
}

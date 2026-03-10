using System;


Console.WriteLine("--- Detalhar Data ---");
Console.Write("Digite uma data (dd/mm/aaaa): ");
string entrada = Console.ReadLine();
DateTime data = DateTime.Parse(entrada);

string diaSemana = data.ToString("dddd");
string mes = data.ToString("MMMM");

Console.WriteLine($"Dia da semana: {diaSemana}");
Console.WriteLine($"Mês: {mes}");

if (data.DayOfWeek == DayOfWeek.Sunday)
{
    Console.WriteLine($"Hoje é domingo! Hora atual: {DateTime.Now:HH:mm}");
}


Console.WriteLine("\n---Cálculo de Desconto INSS ---");
Console.Write("Digite o valor do seu salário bruto: ");

double salario = double.Parse(Console.ReadLine());
double aliquota = 0;

if (salario <= 1621.00)
    aliquota = 0.075;
else if (salario <= 2902.84)
    aliquota = 0.09;
else if (salario <= 4354.27)
    aliquota = 0.12;
else
    aliquota = 0.14;

double valorDesconto = salario * aliquota;
double salarioFinal = salario - valorDesconto;

Console.WriteLine($"Alíquota aplicada: {aliquota * 100}%");
Console.WriteLine($"Valor do desconto: R$ {valorDesconto:F2}");
Console.WriteLine($"Salário final: R$ {salarioFinal:F2}");


/*Console.WriteLine("\nPressione qualquer tecla para sair...");
Console.ReadKey();*/
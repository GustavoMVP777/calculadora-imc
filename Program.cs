double peso;
double altura;
double imc;

string diagnostico;
Console.Clear();
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("          -- Calculadora de IMC --\n");
Console.ResetColor();
Console.Write("digite seu peso em Kg...:");
peso = Convert.ToDouble(Console.ReadLine());

Console.Write("digite sua altura em m..:");
altura = Convert.ToDouble(Console.ReadLine());

imc = peso / Math.Pow(altura, 2);

if (imc < 17)
{
    Console.ForegroundColor = ConsoleColor.Blue ;
    diagnostico = "muito abaixo do peso";

}


else if (imc < 18.5)
{
    Console.ForegroundColor = ConsoleColor.Blue ;
    diagnostico = "abaixo do peso";
    
}

else if (imc < 25)
{
    Console.ForegroundColor = ConsoleColor.Blue ;
    diagnostico = "peso normal";
    
}

else if (imc < 30)
{
    Console.ForegroundColor = ConsoleColor.Blue ;
    diagnostico = "acima do peso";
    
}

else if (imc < 35)
{
    Console.ForegroundColor = ConsoleColor.Blue ;
    diagnostico = "obesidade 1";
    
}

else if (imc < 40)
{
    Console.ForegroundColor = ConsoleColor.Blue ;
    diagnostico = "obesidade 2 (severa) )";
    
}

else 
{
    Console.ForegroundColor = ConsoleColor.Blue ;
    diagnostico = "obesidade 3 (mórbida) )";
    
}

Console.WriteLine($"\nseu IMC é {imc:n2} kg/m².");
Console.Write($"diagnóstico: {diagnostico}");
Console.ResetColor();
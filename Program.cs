using System;
class Program
{
    static void Main()
    {
        double lado_mayor = 8;
        double lado_menor = 6;
        double altura = 10;
        double perimetro = Figura.Perimetro(lado_mayor,lado_menor);
        double area = Figura.Area(lado_mayor,lado_menor);
        double volumen = Figura.Volumen(area,altura);

        Console.WriteLine($"El perimetro de un rombo de {lado_mayor}cm de lado mayor y {lado_menor}cm de lado menor es {perimetro}cm");
        Console.WriteLine($"El area de un rombo de {lado_mayor}cm de lado mayor y {lado_menor}cm de lado menor es {area}cm2");
        Console.WriteLine($"El volumen de un rombo de {area}cm2 de area y {altura}cm de altura es {volumen}cm3");
    }
}



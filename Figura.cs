public class Figura{
    public static double Perimetro(double lado_mayor,double lado_menor){
        return 2*Math.Sqrt(lado_mayor*lado_mayor+lado_menor*lado_menor);
    }
    public static double Area(double lado_mayor, double lado_menor){
        return lado_mayor*lado_menor/2;
    }
    public static double Volumen(double area, double altura){
        return area*altura;
    }
}
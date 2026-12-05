public class Figura271E01P06
{
    public static double Perimetro(double lado_a, double lado_b, double lado_c)
    {
        return lado_a + lado_b + lado_c;
    }

    public static double Area(double lado_a, double lado_b)
    {
        return lado_a * lado_b / 2;
    }

    public static double Volumen(double area, double lado_d)
    {
        return area * lado_d;
    }
}
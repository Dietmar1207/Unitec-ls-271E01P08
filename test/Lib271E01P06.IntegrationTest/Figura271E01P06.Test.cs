
using Xunit;

public class IntegrationTestApplication
{
    [Theory]
    [InlineData(10, 5, 10, 250)]
    [InlineData(8, 4, 6, 96)]
    [InlineData(6, 3, 5, 45)]
    public void CalcularVolumen_IntegrandoAreaTriangulo_Correcto(
        double base_triangulo,
        double altura_triangulo,
        double altura_prisma,
        double expected)
    {
        // Arrange
        // Calculamos el área del triángulo.
        double area = Figura271E01P06.Area(
            base_triangulo,
            altura_triangulo
        );

        // Act
        // Utilizamos el área para calcular el volumen.
        double actual = Figura271E01P06.Volumen(
            area,
            altura_prisma
        );

        // Assert
        // Comprobamos que el resultado sea correcto.
        Assert.Equal(expected, actual);
    }
}

namespace TrpoLab3.Lib;

public static class SphericalSegment
{
    public static double SurfaceArea(double radius, double height)
    {
        if (!double.IsFinite(radius) || radius <= 0)
            throw new ArgumentOutOfRangeException(nameof(radius), "Радиус должен быть положительным конечным числом.");

        if (!double.IsFinite(height) || height <= 0 || height / 2 >= radius)
            throw new ArgumentOutOfRangeException(nameof(height), "Высота должна быть больше нуля и меньше диаметра шара.");

        double area = Math.Tau * (radius * height);
        if (!double.IsFinite(area) || area == 0)
            throw new ArithmeticException("Площадь выходит за диапазон представимых положительных чисел.");

        return area;
    }
}

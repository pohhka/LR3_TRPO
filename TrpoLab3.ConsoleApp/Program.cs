using System.Globalization;
using System.Text;
using TrpoLab3.Lib;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Площадь поверхности шарового сегмента");

if (!ReadPositiveNumber("Радиус шара R: ", out double radius))
    return 1;

while (ReadPositiveNumber("Высота сегмента h: ", out double height))
{
    try
    {
        double area = SphericalSegment.SurfaceArea(radius, height);
        Console.WriteLine($"Площадь поверхности: {area.ToString("G10", CultureInfo.GetCultureInfo("ru-RU"))} кв. ед.");
        Console.WriteLine("Нажмите Enter для завершения.");
        Console.ReadLine();
        return 0;
    }
    catch (ArgumentOutOfRangeException error) when (error.ParamName == nameof(height))
    {
        Console.WriteLine("Высота должна быть меньше диаметра шара. Повторите ввод.");
    }
    catch (ArithmeticException error)
    {
        Console.Error.WriteLine(error.Message);
        return 1;
    }
}

return 1;

static bool ReadPositiveNumber(string prompt, out double value)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input is null)
        {
            value = default;
            return false;
        }

        if (double.TryParse(input.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            && double.IsFinite(value) && value > 0)
        {
            return true;
        }

        Console.WriteLine("Введите положительное конечное число.");
    }
}

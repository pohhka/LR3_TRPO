using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using TrpoLab3.Lib;

namespace TrpoLab4.WpfApp;

public sealed class SphericalSegmentViewModel : INotifyPropertyChanged
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");
    private string radius = "3";
    private string height = "2";

    public SphericalSegmentViewModel()
    {
        Recalculate();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Radius
    {
        get => radius;
        set => UpdateInput(ref radius, value);
    }

    public string Height
    {
        get => height;
        set => UpdateInput(ref height, value);
    }

    public string RadiusError { get; private set; } = "";
    public string HeightError { get; private set; } = "";
    public string CalculationError { get; private set; } = "";
    public string Result { get; private set; } = "—";

    private void UpdateInput(ref string field, string value, [CallerMemberName] string? propertyName = null)
    {
        if (field == value)
            return;

        field = value;
        Recalculate();
        Notify(propertyName);
    }

    private void Recalculate()
    {
        RadiusError = Validate(Radius, out double parsedRadius);
        HeightError = Validate(Height, out double parsedHeight);
        CalculationError = "";
        Result = "—";

        if (RadiusError.Length == 0 && HeightError.Length == 0)
        {
            try
            {
                double area = SphericalSegment.SurfaceArea(parsedRadius, parsedHeight);
                Result = area.ToString("G10", Russian);
            }
            catch (ArgumentOutOfRangeException error) when (error.ParamName == "height")
            {
                HeightError = "Высота должна быть меньше диаметра 2R.";
            }
            catch (ArithmeticException)
            {
                CalculationError = "Площадь выходит за диапазон вычислений.";
            }
        }

        Notify(nameof(RadiusError));
        Notify(nameof(HeightError));
        Notify(nameof(CalculationError));
        Notify(nameof(Result));
    }

    private static string Validate(string text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text))
            return "Введите значение.";

        if (!double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            || !double.IsFinite(value))
        {
            return "Введите конечное число.";
        }

        return value > 0 ? "" : "Значение должно быть больше нуля.";
    }

    private void Notify(string? propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

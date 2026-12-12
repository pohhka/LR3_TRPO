using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using TrpoLab3.Lib;
using TrpoLab5.WebApp.Models;

namespace TrpoLab5.WebApp.Controllers;

public sealed class SphericalSegmentController : Controller
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    [HttpGet]
    public IActionResult Index()
    {
        return View(new SphericalSegmentForm { Radius = "3", Height = "2" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index([Bind("Radius,Height")] SphericalSegmentForm form)
    {
        double radius = ReadDimension(form.Radius, nameof(form.Radius));
        double height = ReadDimension(form.Height, nameof(form.Height));

        if (!ModelState.IsValid)
            return View(form);

        try
        {
            double area = SphericalSegment.SurfaceArea(radius, height);
            form.Result = area.ToString("G10", Russian);
        }
        catch (ArgumentOutOfRangeException error) when (error.ParamName == "height")
        {
            ModelState.AddModelError(nameof(form.Height), "Высота должна быть меньше диаметра 2R.");
        }
        catch (ArithmeticException)
        {
            ModelState.AddModelError(string.Empty, "Площадь выходит за диапазон вычислений.");
        }

        return View(form);
    }

    private double ReadDimension(string? input, string field)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            ModelState.AddModelError(field, "Введите значение.");
            return 0;
        }

        if (!double.TryParse(input.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            || !double.IsFinite(value) || value <= 0)
        {
            ModelState.AddModelError(field, "Введите положительное конечное число.");
            return 0;
        }

        return value;
    }
}

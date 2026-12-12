using TrpoLab3.Lib;

namespace TrpoLab3.Tests;

public class SphericalSegmentTests
{
    [TestCase(3, 2, 12)]
    [TestCase(5, 5, 50)]
    [TestCase(2.5, 0.5, 2.5)]
    [TestCase(2, 3, 12)]
    public void SurfaceAreaReturnsExpectedValue(double radius, double height, double piFactor)
    {
        double area = SphericalSegment.SurfaceArea(radius, height);

        Assert.That(area, Is.EqualTo(piFactor * Math.PI).Within(1e-10));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void SurfaceAreaRejectsInvalidRadius(double radius)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => SphericalSegment.SurfaceArea(radius, 1));
        Assert.That(error!.ParamName, Is.EqualTo("radius"));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(6)]
    [TestCase(7)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void SurfaceAreaRejectsInvalidHeight(double height)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(() => SphericalSegment.SurfaceArea(3, height));
        Assert.That(error!.ParamName, Is.EqualTo("height"));
    }

    [TestCase(1e200, 1e200)]
    [TestCase(1e-200, 1e-200)]
    public void SurfaceAreaRejectsUnrepresentableResult(double radius, double height)
    {
        Assert.Throws<ArithmeticException>(() => SphericalSegment.SurfaceArea(radius, height));
    }
}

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
}

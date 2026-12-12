namespace TrpoLab3.Lib;

public static class SphericalSegment
{
    public static double SurfaceArea(double radius, double height)
    {
        return Math.Tau * (radius * height);
    }
}

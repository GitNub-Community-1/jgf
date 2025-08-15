public class Circle
{
    private double radius;
    private double PI = 3.14159;
    public Circle()
    {
        radius = 0.0;
    }
    public void SetRadius(double radius)
    {
        this.radius = radius;
    }
    public void GetRadius()
    {
        System.Console.WriteLine($"Радиус: {radius}");
    }
    public double GetArea()
    {
        return + PI * radius * radius;
    }
    public double GetDiametr()
    {
        return radius * 2;
    }
    public double GetCircumference()
    {
        return 2 * PI * radius;
    }
}
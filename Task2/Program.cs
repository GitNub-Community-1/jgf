System.Console.Write("Введите радиус: ");
double a = Convert.ToDouble(Console.ReadLine());
Circle circle = new Circle();
circle.SetRadius(a);
circle.GetRadius();
System.Console.WriteLine("Площадь окржуности: " +circle.GetArea());
System.Console.WriteLine("Диаметр окружности: "+circle.GetDiametr());
System.Console.WriteLine("Длина окружности: "+circle.GetCircumference());
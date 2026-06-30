using System.Drawing;

namespace HLJacobG;


// https://travis.media/blog/how-to-run-csharp-in-vscode/

// I'll create a simple test plan as proof


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Test cases");

        var test1 = new Test1();
        test1.Run();

        var test2 = new Test2();
        test2.Run();

        // https://learn.microsoft.com/en-us/dotnet/api/system.console.readkey?view=net-10.0

        Console.WriteLine("Tests finished");
        Console.ReadLine();
    }
}


public class Test1
{
    public void Run()
    {
        var pass = true;
        Console.WriteLine("=====================");
        Console.WriteLine("Test 1");
        Console.WriteLine("=====================");

        var point = new Point(1, 1, 1);
        var center = new Point(0, 0, 0);
        var radius = 2;
        var sphere = new Sphere(center, radius);

        // is point 1,1,1 inside sphere at 0,0,0 with radius 2
        var pointInside = sphere.IsPointInside(point);
        
        // is point 1,1,1 colliding sphere at 0,0,0 with radius 2
        var pointColliding = sphere.IsPointColliding(point);

        pass = pass && pointInside;
        Console.WriteLine(string.Format("Pass: {0}", pass));

        pass = pass && pointColliding;

        Console.WriteLine(string.Format("Pass: {0}", pass));

        var point2 = new Point(1, 2, 1);

        // is point 1,2,1 not inside
        var pointNotInside = sphere.IsPointInside(point2) == false;

        // is point 1,2,1 not colliding
        var pointNotColliding = sphere.IsPointColliding(point2) == false;

        pass = pass && pointNotInside;

        Console.WriteLine(string.Format("Pass: {0}", pass));

        pass = pass && pointNotColliding;

        Console.WriteLine(string.Format("Pass: {0}", pass));


        Console.WriteLine("=====================");
        Console.WriteLine("Test Pass");
        if (pass)
        {
            Console.WriteLine("True");
        }
        else
        {
            Console.WriteLine("False");
        }
        Console.WriteLine("=====================");
    }
}

public class Test2
{
    public void Run()
    {
        var pass = true;
        Console.WriteLine("=====================");
        Console.WriteLine("Test 2");
        Console.WriteLine("=====================");

        try
        {
            var square0 = new SquareArea(0);
        }
        catch(Exception e)
        {
            Console.WriteLine(string.Format("Pass: {0}", pass));
        }
        var square1 = new SquareArea(1);
        pass = pass && square1.CountTotalUniqueSquaresInArea() == 1;
        Console.WriteLine(string.Format("Pass: {0}", pass));
        var square2 = new SquareArea(2);
        pass = pass && square2.CountTotalUniqueSquaresInArea() == 5;
        Console.WriteLine(string.Format("Pass: {0}", pass));
        var square3 = new SquareArea(3);
        pass = pass && square3.CountTotalUniqueSquaresInArea() == 14;
        Console.WriteLine(string.Format("Pass: {0}", pass));
        var square4 = new SquareArea(4);
        pass = pass && square4.CountTotalUniqueSquaresInArea() == 30;
        Console.WriteLine(string.Format("Pass: {0}", pass));
        var square5 = new SquareArea(5);
        pass = pass && square5.CountTotalUniqueSquaresInArea() == 55;
        Console.WriteLine(string.Format("Pass: {0}", pass));
        var square6 = new SquareArea(6);
        pass = pass && square6.CountTotalUniqueSquaresInArea() == 91;
        Console.WriteLine(string.Format("Pass: {0}", pass));
        
        Console.WriteLine("=====================");
        Console.WriteLine("Test Pass");
        if (pass)
        {
            Console.WriteLine("True");
        }
        else
        {
            Console.WriteLine("False");
        }
        Console.WriteLine("=====================");
    }
}

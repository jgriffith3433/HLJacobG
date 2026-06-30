// to approach this problem I would have to use a reference material to determine the math for point collision with a sphere.
// off the top of my head it seems like a distance problem using vector math and the radius of the sphere

// https://developer.mozilla.org/en-US/docs/Games/Techniques/3D_collision_detection#bounding_spheres

// To create this function I would normally understand "who" needs it and then create a class/use a pre-existing class or just use parameters

// for simplicity I'll just create classes


using System;


public class Sphere
{
    public float Radius;
    public Point Center;

    // I'll choose not to use a math library and do the math using System;

    public Sphere(Point center, float radius)
    {
        Center = center;
        Radius = radius;
    }

    public bool IsPointInside(Point point)
    {
        // The material says we need to calculate the distance from the center of the sphere and if the distance is smaller than the raius than it's inside
        var x = (point.x - Center.x) * (point.x - Center.x);
        var y = (point.y - Center.y) * (point.y - Center.y);
        var z = (point.z - Center.z) * (point.z - Center.z);
        
        var distance = Math.Sqrt(x + y + z);

        return distance < Radius;
    }

    public bool IsPointColliding(Point point)
    {
        // We could also have a function that is for collision that would be used for simulations
        // we would account for radius being equal too as well
        var x = (point.x - Center.x) * (point.x - Center.x);
        var y = (point.y - Center.y) * (point.y - Center.y);
        var z = (point.z - Center.z) * (point.z - Center.z);
        
        var distance = Math.Sqrt(x + y + z);

        return distance <= Radius;
    }
}
// we could create extension methods, for instance if it were a math library. I'll have to look up how to create extension methods

// https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/extension-methods

public static class SphereSolution
{
    public static bool IsPointInSphere(this Sphere s, Point p)
    {
        // solution here would be okay
        return false;
    }
}

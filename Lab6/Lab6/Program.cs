using System;
using System.Security.AccessControl;
class Vector3D
{
    private float x;
    private float y;
    private float z;
    public Vector3D(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }
    public void Display()
    {
        Console.WriteLine($"Vector3D: ({x}, {y}, {z})");
    }
    public static Vector3D operator +(Vector3D v1, Vector3D v2)
    {
        return new Vector3D(v1.x + v2.x, v1.y + v2.y, v1.z + v2.z);
    }
    public static Vector3D operator -(Vector3D v1, Vector3D v2)
    {
        return new Vector3D(v1.x - v2.x, v1.y - v2.y, v1.z - v2.z);
    }
    public static Vector3D operator -(Vector3D v)
    {
        return new Vector3D(-v.x,-v.y,-v.z );
    }
    public static float operator !(Vector3D v)
    {
        return (float)Math.Sqrt(v.x * v.x + v.y * v.y + v.z * v.z);
    }
}
class Program
{
    static void Main()
    {
        // Tạo List các Vector3D
        List<Vector3D> list = new List<Vector3D>();

        list.Add(new Vector3D(1, 2, 3));
        list.Add(new Vector3D(4, 5, 6));

        Vector3D a = list[0];
        Vector3D b = list[1];

        Console.Write("Vector a = ");
        a.Display();

        Console.Write("Vector b = ");
        b.Display();

        // Test toán tử - 1 ngôi
        Vector3D negA = -a;
        Console.Write(" -a = ");
        negA.Display();

        // Test +
        Vector3D sum = a + b;
        Console.Write(" a + b = ");
        sum.Display();

        // Test -
        Vector3D diff = a - b;
        Console.Write(" a - b = ");
        diff.Display();

        // Test module
        Console.WriteLine($"|a| = {!a}");
        Console.WriteLine($"|b| = {!b}");
    }
}
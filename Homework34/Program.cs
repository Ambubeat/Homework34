using System;

struct Vector3D
{
    public double X, Y, Z;
    public Vector3D(double x, double y, double z) { X = x; Y = y; Z = z; }

    public static Vector3D operator *(Vector3D a, double k) => new Vector3D(a.X * k, a.Y * k, a.Z * k);
    public static Vector3D operator +(Vector3D a, Vector3D b) => new Vector3D(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Vector3D operator -(Vector3D a, Vector3D b) => new Vector3D(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    public void Print() => Console.WriteLine($"Vector({X}, {Y}, {Z})");
}

struct DecimalNumber
{
    private int value;
    public DecimalNumber(int val) { value = val; }

    public string ToBinary() => Convert.ToString(value, 2);
    public string ToOctal() => Convert.ToString(value, 8);
    public string ToHex() => Convert.ToString(value, 16).ToUpper();
}

struct RGBColor
{
    public byte R, G, B;
    public RGBColor(byte r, byte g, byte b) { R = r; G = g; B = b; }

    public string ToHex() => $"#{R:X2}{G:X2}{B:X2}";

    public void ToCMYK()
    {
        double rf = R / 255.0, gf = G / 255.0, bf = B / 255.0;
        double k = 1 - Math.Max(rf, Math.Max(gf, bf));
        double c = (k == 1) ? 0 : (1 - rf - k) / (1 - k);
        double m = (k == 1) ? 0 : (1 - gf - k) / (1 - k);
        double y = (k == 1) ? 0 : (1 - bf - k) / (1 - k);
        Console.WriteLine($"CMYK: {c * 100:0}%, {m * 100:0}%, {y * 100:0}%, {k * 100:0}%");
    }
}

class Program
{
    static void Main()
    {
        Vector3D v1 = new Vector3D(1, 2, 3);
        Vector3D v2 = v1 * 2;
        Console.WriteLine("Task 1 (Vector):");
        v2.Print();

        DecimalNumber num = new DecimalNumber(255);
        Console.WriteLine($"\nTask 2 (Number 255):\nBin: {num.ToBinary()}\nOct: {num.ToOctal()}\nHex: {num.ToHex()}");

        RGBColor color = new RGBColor(255, 100, 0);
        Console.WriteLine($"\nTask 3 (Color):\nHEX: {color.ToHex()}");
        color.ToCMYK();
    }
}

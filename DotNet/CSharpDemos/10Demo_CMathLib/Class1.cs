namespace _10Demo_CMathLib;

public class CMath
{
    //Mathematical methods

    public void add (int  x, int y)
    {
        Console.WriteLine($"Public  :Add :{x + y}");
    }

    private void sub(int x, int y)
    {
        Console.WriteLine($"Private  :Sub :{x - y}");
    }
    protected void Mul(int x, int y)
    {
        Console.WriteLine($"Protected : Mul :{x * y}");
    }

    internal void div(int x, int y)
    {
        Console.WriteLine($"Protected   :div :{x / y}");
    }

    protected internal void Square(int x)
    {
        Console.WriteLine($"Protected Internal  :Add :{x * x}");
    }
}

public class Demo
{
    public void WrapperDemo()
    {
        CMath cmath = new CMath();
        cmath.add(2, 3);
        cmath.div(2, 3);
        cmath.Square(2);
    }
}

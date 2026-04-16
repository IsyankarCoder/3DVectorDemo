using System;

readonly struct Vector3
{
    public double X { get;  }
    public double Y { get;  }
    public double Z { get;  }

    public Vector3(double x,double y, double z)
    {
        X=x;
        Y=y;
        Z=z;
    }

    //Toplama
    public static Vector3 operator +(Vector3 v1,Vector3 v2)
    {
       return new Vector3(v1.X+v2.X,v1.Y+v2.Y,v1.Z+v2.Z);
    }

    //Çıkarna
    public static Vector3 operator -(Vector3 v1,Vector3 v2)
    {
       return new Vector3(v1.X-v2.X,v1.Y-v2.Y,v1.Z-v2.Z);
    }

    //skalar çarpma (vektör * sayı)
    public static Vector3 operator *(Vector3 v,double sayi)
    {
        return new Vector3(v.X*sayi, v.Y*sayi,v.Z*sayi);
    }
   
     //skalar çarpma (sayi * vektör)
    public static Vector3 operator *(double sayi, Vector3 v)
    {
        return v*sayi;
    }

    //Dot Product içi çarpım
    public double Dot(Vector3 other)
    {
        return X*other.X+Y*other.Y+Z*other.Z;
    }

  // Cross Product (vektörel çarpım)
    public Vector3 Cross(Vector3 other)
    {
        return new Vector3(
            Y * other.Z - Z * other.Y,
            Z * other.X - X * other.Z,
            X * other.Y - Y * other.X
        );
    }


    /*
            z
        ↑
        |      • (x,y,z)
        |     /|
        |    / |
        |   /  |
        |  /   |
        | /    |
        |/_____|
       /      /
      /      /
     •------→
    (x,y,0)
    */

    //Uzunluk Magnitude
    public double Magnitude()
    {
        return Math.Sqrt(X*X+Y*Y+Z*Z);
    }

    // Normalize (birim vektör)
    public Vector3 Normalize()
    {
        double mag = Magnitude();
        return new Vector3(X / mag, Y / mag, Z / mag);
    }

 // Distance
    public static double Distance(Vector3 a, Vector3 b)
        => (a - b).Magnitude(); //length

    // Lerp (Linear Interpolation)
    public static Vector3 Lerp(Vector3 a, Vector3 b, double t)
        => a + (b - a) * t;
   
    public static bool operator ==(Vector3 v1, Vector3 v2)
    {
        return v1.X == v2.X && v1.Y == v2.Y && v1.Z == v2.Z;
    }

    public static bool operator !=(Vector3 v1, Vector3 v2)
    {
        return !(v1 == v2);
    }

    public override bool Equals(object obj)
    {
        if (obj is Vector3 v)
            return this == v;
        return false;
    }
           public override int GetHashCode()
        => HashCode.Combine(X, Y, Z);
    public override string ToString()
    {
        return $"({X}, {Y}, {Z})";
    }

    
    
}

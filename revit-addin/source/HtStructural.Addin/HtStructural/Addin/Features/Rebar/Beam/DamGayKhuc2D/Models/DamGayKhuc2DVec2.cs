using System;
using System.Globalization;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public struct DamGayKhuc2DVec2(double double_0, double double_1)
{
	public double X = double_0;

	public double Y = double_1;

	internal static object yvD9cFQm7uMlaMCLL5Zv;

	public double Length => Math.Sqrt(X * X + Y * Y);

	public DamGayKhuc2DVec2 V10eJTTfZ6g()
	{
		double length = Length;
		if (!(length <= 1E-09))
		{
			return new DamGayKhuc2DVec2(X / length, Y / length);
		}
		return new DamGayKhuc2DVec2(1.0, 0.0);
	}

	public double QXyeJ3dOjwH(DamGayKhuc2DVec2 damGayKhuc2DVec2_0)
	{
		double num = X - damGayKhuc2DVec2_0.X;
		double num2 = Y - damGayKhuc2DVec2_0.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	public static DamGayKhuc2DVec2 operator +(DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1)
	{
		return new DamGayKhuc2DVec2(damGayKhuc2DVec2_0.X + damGayKhuc2DVec2_1.X, damGayKhuc2DVec2_0.Y + damGayKhuc2DVec2_1.Y);
	}

	public static DamGayKhuc2DVec2 operator -(DamGayKhuc2DVec2 damGayKhuc2DVec2_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_1)
	{
		return new DamGayKhuc2DVec2(damGayKhuc2DVec2_0.X - damGayKhuc2DVec2_1.X, damGayKhuc2DVec2_0.Y - damGayKhuc2DVec2_1.Y);
	}

	public static DamGayKhuc2DVec2 operator *(DamGayKhuc2DVec2 damGayKhuc2DVec2_0, double double_0)
	{
		return new DamGayKhuc2DVec2(damGayKhuc2DVec2_0.X * double_0, damGayKhuc2DVec2_0.Y * double_0);
	}

	public static DamGayKhuc2DVec2 operator *(double double_0, DamGayKhuc2DVec2 damGayKhuc2DVec2_0)
	{
		return new DamGayKhuc2DVec2(damGayKhuc2DVec2_0.X * double_0, damGayKhuc2DVec2_0.Y * double_0);
	}

	public static double Dot(DamGayKhuc2DVec2 a, DamGayKhuc2DVec2 b)
	{
		return a.X * b.X + a.Y * b.Y;
	}

	public static double Cross(DamGayKhuc2DVec2 a, DamGayKhuc2DVec2 b)
	{
		return a.X * b.Y - a.Y * b.X;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "({0:0.0}, {1:0.0})", X, Y);
	}

	internal static bool lZcdwcQmOYi0cWnH9F2h()
	{
		return yvD9cFQm7uMlaMCLL5Zv == null;
	}
}

using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public struct Vec2(double double_0, double double_1)
{
	public double X = double_0;

	public double Y = double_1;

	internal static object MC3FNx6qQBgBAJ1I0IWw;

	public double Length => Math.Sqrt(X * X + Y * Y);

	public static Vec2 operator +(Vec2 vec2_0, Vec2 vec2_1)
	{
		return new Vec2(vec2_0.X + vec2_1.X, vec2_0.Y + vec2_1.Y);
	}

	public static Vec2 operator -(Vec2 vec2_0, Vec2 vec2_1)
	{
		return new Vec2(vec2_0.X - vec2_1.X, vec2_0.Y - vec2_1.Y);
	}

	public static Vec2 operator *(Vec2 vec2_0, double double_0)
	{
		return new Vec2(vec2_0.X * double_0, vec2_0.Y * double_0);
	}

	internal static bool c1tlJY6q6ursePNs0TDF()
	{
		return MC3FNx6qQBgBAJ1I0IWw == null;
	}
}

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class CustomStirrupLink
{
	internal static object Yc0T9PworGdXGXfJQGCk;

	public string LinkType { get; set; } = "BOX";

	public int StartBarIndex { get; set; } = -1;

	public int EndBarIndex { get; set; } = -1;

	public double X0 { get; set; }

	public double Y0 { get; set; }

	public double X1 { get; set; }

	public double Y1 { get; set; }

	public double R0 { get; set; }

	public double R1 { get; set; }

	public CustomStirrupLink Clone()
	{
		return new CustomStirrupLink
		{
			LinkType = LinkType,
			StartBarIndex = StartBarIndex,
			EndBarIndex = EndBarIndex,
			X0 = X0,
			Y0 = Y0,
			X1 = X1,
			Y1 = Y1,
			R0 = R0,
			R1 = R1
		};
	}

	internal static bool QkZJPMwoXBMjJxI2DXhC()
	{
		return Yc0T9PworGdXGXfJQGCk == null;
	}
}

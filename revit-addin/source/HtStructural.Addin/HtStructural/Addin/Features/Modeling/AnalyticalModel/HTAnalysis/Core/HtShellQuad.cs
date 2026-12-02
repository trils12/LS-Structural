using System;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtShellQuad
{
	private static object nxNqEy6oYkJ2nHeu1IL0;

	public HtVec[] Vertices { get; set; } = Array.Empty<HtVec>();

	public double Cz { get; set; } = 30000.0;

	public int Story { get; set; }

	public int CapId { get; set; }

	public double Z { get; set; }

	public (double X, double Y) P1 { get; set; }

	public (double X, double Y) P2 { get; set; }

	public (double X, double Y) P3 { get; set; }

	public (double X, double Y) P4 { get; set; }

	public double Cx { get; set; }

	public double Cy { get; set; }

	public int Bay { get; set; }

	public double Uz { get; set; }

	public double Mxx { get; set; }

	public double Myy { get; set; }

	public double Mxy { get; set; }

	public double Vxz { get; set; }

	public double Vyz { get; set; }

	public double F11 { get; set; }

	public double F22 { get; set; }

	public double F12 { get; set; }

	public bool IsWall { get; set; }

	public int WallId { get; set; }

	public string PierLabel { get; set; } = string.Empty;

	public HtVec LocalEx { get; set; }

	public HtVec LocalEy { get; set; }

	public HtVec LocalEz { get; set; }

	public double[] MxxNodes { get; set; } = new double[4];

	public double[] MyyNodes { get; set; } = new double[4];

	public double[] MxyNodes { get; set; } = new double[4];

	public double[] UzNodes { get; set; } = new double[4];

	public double[] UxNodes { get; set; } = new double[4];

	public double[] UyNodes { get; set; } = new double[4];

	public double GetValue(string mode)
	{
		switch (mode)
		{
		case "SoilPressure":
		case "shellSoil":
		case "Soil":
			return ((Cz <= 0.0) ? 30000.0 : Cz) * (Math.Abs(Uz) / 1000.0);
		default:
			return Mxx;
		case "shellUz":
			return Uz;
		case "shellMxy":
			return Mxy;
		case "shellMyy":
			return Myy;
		case "shellMxx":
			return Mxx;
		}
	}

	public double GetCornerValue(string mode, int cornerIdx)
	{
		if (cornerIdx < 0 || cornerIdx >= 4)
		{
			return GetValue(mode);
		}
		if (mode != null)
		{
			double num;
			switch (mode.Length)
			{
			case 12:
				if (!(mode == "SoilPressure"))
				{
					break;
				}
				goto IL_005d;
			case 7:
				if (mode == "shellUz")
				{
					return UzNodes[cornerIdx];
				}
				break;
			case 4:
				if (!(mode == "Soil"))
				{
					break;
				}
				goto IL_005d;
			case 8:
			{
				char c = mode[6];
				if (c == 'x')
				{
					if (mode == "shellMxx")
					{
						return MxxNodes[cornerIdx];
					}
					if (mode == "shellMxy")
					{
						return MxyNodes[cornerIdx];
					}
				}
				else if (c == 'y' && mode == "shellMyy")
				{
					return MyyNodes[cornerIdx];
				}
				break;
			}
			case 9:
				{
					if (!(mode == "shellSoil"))
					{
						break;
					}
					goto IL_005d;
				}
				IL_005d:
				num = ((UzNodes == null || UzNodes.Length <= cornerIdx) ? Math.Abs(Uz) : Math.Abs(UzNodes[cornerIdx]));
				return ((Cz <= 0.0) ? 30000.0 : Cz) * (num / 1000.0);
			}
		}
		return GetValue(mode);
	}

	internal static bool uNXaMQ6odsWxUCFPmeag()
	{
		return nxNqEy6oYkJ2nHeu1IL0 == null;
	}
}

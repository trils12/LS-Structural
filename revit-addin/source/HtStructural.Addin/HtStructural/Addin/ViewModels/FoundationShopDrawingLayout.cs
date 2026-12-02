using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.ViewModels;

public class FoundationShopDrawingLayout
{
	[CompilerGenerated]
	private bool CW6s5T5psEd;

	[CompilerGenerated]
	private readonly List<FoundationShopPrimitive> hcBs53nVdFh = new List<FoundationShopPrimitive>();

	[CompilerGenerated]
	private double dBIs5ZEi6Jk;

	[CompilerGenerated]
	private double uw2s5PAjNCJ;

	[CompilerGenerated]
	private double qXms5RkbQbb;

	[CompilerGenerated]
	private double w9Ks5Jsmwwg;

	[CompilerGenerated]
	private double oIjs5Dx4Hn9;

	[CompilerGenerated]
	private double G5cs5bSnwox;

	private static object eRbe14w91vHmbpM2sWEx;

	public bool LockBounds
	{
		[CompilerGenerated]
		get
		{
			return CW6s5T5psEd;
		}
		[CompilerGenerated]
		set
		{
			CW6s5T5psEd = value;
		}
	}

	public List<FoundationShopPrimitive> Primitives
	{
		[CompilerGenerated]
		get
		{
			return hcBs53nVdFh;
		}
	}

	public double ScheduleTableOriginX
	{
		[CompilerGenerated]
		get
		{
			return dBIs5ZEi6Jk;
		}
		[CompilerGenerated]
		set
		{
			dBIs5ZEi6Jk = value;
		}
	}

	public double ScheduleTableOriginY
	{
		[CompilerGenerated]
		get
		{
			return uw2s5PAjNCJ;
		}
		[CompilerGenerated]
		set
		{
			uw2s5PAjNCJ = value;
		}
	}

	public double MinX
	{
		[CompilerGenerated]
		get
		{
			return qXms5RkbQbb;
		}
		[CompilerGenerated]
		set
		{
			qXms5RkbQbb = value;
		}
	}

	public double MinY
	{
		[CompilerGenerated]
		get
		{
			return w9Ks5Jsmwwg;
		}
		[CompilerGenerated]
		set
		{
			w9Ks5Jsmwwg = value;
		}
	}

	public double MaxX
	{
		[CompilerGenerated]
		get
		{
			return oIjs5Dx4Hn9;
		}
		[CompilerGenerated]
		set
		{
			oIjs5Dx4Hn9 = value;
		}
	}

	public double MaxY
	{
		[CompilerGenerated]
		get
		{
			return G5cs5bSnwox;
		}
		[CompilerGenerated]
		set
		{
			G5cs5bSnwox = value;
		}
	}

	public double Width => Math.Max(100.0, MaxX - MinX);

	public double Height => Math.Max(100.0, MaxY - MinY);

	public void RDDs5NDbnYB()
	{
		if (LockBounds)
		{
			return;
		}
		double Vmp3rl65Lrd = double.MaxValue;
		double kvC3rMsVkS4 = double.MaxValue;
		double l6v3r9Ely1H = double.MinValue;
		double Ynf3rxRykuD = double.MinValue;
		foreach (FoundationShopPrimitive primitive in Primitives)
		{
			switch (primitive.Kind)
			{
			case FoundationShopPrimKind.Polyline:
			case FoundationShopPrimKind.Hatch:
			case FoundationShopPrimKind.Leader:
				foreach (var point in primitive.Points)
				{
					EVbs5cUWmvy(point.X, point.Y);
				}
				break;
			case FoundationShopPrimKind.DimLinear:
				EVbs5cUWmvy(primitive.X1, primitive.Y1);
				EVbs5cUWmvy(primitive.X2, primitive.Y2);
				EVbs5cUWmvy(primitive.X3, primitive.Y3);
				break;
			case FoundationShopPrimKind.Text:
			{
				double num2 = Math.Max(1.0, primitive.TextHeight);
				double num3 = (double)(primitive.Text ?? "").Length * num2 * 0.78;
				double num4;
				if (primitive.Justify == 1)
				{
					num4 = (0.0 - num3) * 0.5;
				}
				else
				{
					num4 = ((primitive.Justify != 2) ? 0.0 : (0.0 - num3));
				}
				double num5 = primitive.RotationDeg * Math.PI / 180.0;
				double num6 = Math.Cos(num5);
				double num7 = Math.Sin(num5);
				double num8 = 0.0 - num7;
				double num9 = num6;
				double[] array = new double[2]
				{
					num4,
					num4 + num3
				};
				foreach (double num10 in array)
				{
					double[] array2 = new double[2]
					{
						-0.6 * num2,
						0.6 * num2
					};
					foreach (double num11 in array2)
					{
						EVbs5cUWmvy(primitive.X1 + num6 * num10 + num8 * num11, primitive.Y1 + num7 * num10 + num9 * num11);
					}
				}
				break;
			}
			case FoundationShopPrimKind.Circle:
				EVbs5cUWmvy(primitive.X1 - primitive.Radius, primitive.Y1 - primitive.Radius);
				EVbs5cUWmvy(primitive.X1 + primitive.Radius, primitive.Y1 + primitive.Radius);
				break;
			case FoundationShopPrimKind.Block:
			{
				double num = Math.Max(Math.Max(1.0, primitive.BlockScale) * 6.0, primitive.TextHeight);
				if (!string.Equals(primitive.BlockName, "HT_block_THEP", StringComparison.OrdinalIgnoreCase))
				{
					if ((primitive.BlockName ?? "").StartsWith("HT_T", StringComparison.OrdinalIgnoreCase))
					{
						num = Math.Max(1.0, primitive.BlockScale) * 14.0;
					}
				}
				else
				{
					num = Math.Max(1.0, primitive.BlockScale);
				}
				EVbs5cUWmvy(primitive.X1 - num, primitive.Y1 - num);
				EVbs5cUWmvy(primitive.X1 + num, primitive.Y1 + num);
				break;
			}
			case FoundationShopPrimKind.Line:
				EVbs5cUWmvy(primitive.X1, primitive.Y1);
				EVbs5cUWmvy(primitive.X2, primitive.Y2);
				break;
			}
		}
		if (Vmp3rl65Lrd <= l6v3r9Ely1H)
		{
			MinX = Vmp3rl65Lrd - 150.0;
			MinY = kvC3rMsVkS4 - 150.0;
			MaxX = l6v3r9Ely1H + 150.0;
			MaxY = Ynf3rxRykuD + 150.0;
		}
		else
		{
			MinX = 0.0;
			MinY = 0.0;
			MaxX = 3000.0;
			MaxY = 2000.0;
		}
		void EVbs5cUWmvy(double double_6, double double_7)
		{
			if (!double.IsNaN(double_6) && !double.IsInfinity(double_6) && !double.IsNaN(double_7) && !double.IsInfinity(double_7))
			{
				if (!(double_6 >= Vmp3rl65Lrd))
				{
					Vmp3rl65Lrd = double_6;
				}
				if (double_7 < kvC3rMsVkS4)
				{
					kvC3rMsVkS4 = double_7;
				}
				if (!(double_6 <= l6v3r9Ely1H))
				{
					l6v3r9Ely1H = double_6;
				}
				if (double_7 > Ynf3rxRykuD)
				{
					Ynf3rxRykuD = double_7;
				}
			}
		}
	}

	internal static bool tYqgXsw9755q0PiIfQSX()
	{
		return eRbe14w91vHmbpM2sWEx == null;
	}
}

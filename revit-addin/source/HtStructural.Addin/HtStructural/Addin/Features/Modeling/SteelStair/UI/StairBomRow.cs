using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairBomRow
{
	[CompilerGenerated]
	private int fU9e12eEwDq;

	[CompilerGenerated]
	private string j7re1f4RIO2 = string.Empty;

	[CompilerGenerated]
	private string fc9e1IuqWpu = string.Empty;

	[CompilerGenerated]
	private string XWee1yhld9r = string.Empty;

	[CompilerGenerated]
	private double fXue1S0KCR7;

	[CompilerGenerated]
	private int vcse1W0LBwt;

	[CompilerGenerated]
	private double nhCe18LUflH;

	[CompilerGenerated]
	private StairPartRole yQme15HMe7D;

	private static object YNhZX9QZNpisn8Ggo1bk;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return fU9e12eEwDq;
		}
		[CompilerGenerated]
		set
		{
			fU9e12eEwDq = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return j7re1f4RIO2;
		}
		[CompilerGenerated]
		set
		{
			j7re1f4RIO2 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return fc9e1IuqWpu;
		}
		[CompilerGenerated]
		set
		{
			fc9e1IuqWpu = value;
		}
	}

	public string Spec
	{
		[CompilerGenerated]
		get
		{
			return XWee1yhld9r;
		}
		[CompilerGenerated]
		set
		{
			XWee1yhld9r = value;
		}
	}

	public double LengthMm
	{
		[CompilerGenerated]
		get
		{
			return fXue1S0KCR7;
		}
		[CompilerGenerated]
		set
		{
			fXue1S0KCR7 = value;
		}
	}

	public int Quantity
	{
		[CompilerGenerated]
		get
		{
			return vcse1W0LBwt;
		}
		[CompilerGenerated]
		set
		{
			vcse1W0LBwt = value;
		}
	}

	public double UnitMassKg
	{
		[CompilerGenerated]
		get
		{
			return nhCe18LUflH;
		}
		[CompilerGenerated]
		set
		{
			nhCe18LUflH = value;
		}
	}

	public double TotalMassKg => UnitMassKg * (double)Quantity;

	public StairPartRole Role
	{
		[CompilerGenerated]
		get
		{
			return yQme15HMe7D;
		}
		[CompilerGenerated]
		set
		{
			yQme15HMe7D = value;
		}
	}

	internal static bool M9CYvlQZcRYOODRnNi8k()
	{
		return YNhZX9QZNpisn8Ggo1bk == null;
	}
}

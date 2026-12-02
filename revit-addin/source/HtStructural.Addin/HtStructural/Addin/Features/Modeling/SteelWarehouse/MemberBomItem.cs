using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class MemberBomItem
{
	[CompilerGenerated]
	private readonly string B0GMfcK0qvR;

	[CompilerGenerated]
	private readonly string t3eMfT6tQCU;

	[CompilerGenerated]
	private readonly string IE7Mf3y8E7n;

	[CompilerGenerated]
	private readonly double l8DMfZwOPAi;

	[CompilerGenerated]
	private readonly int mugMfPc4u0m;

	[CompilerGenerated]
	private readonly double IWcMfR09e1v;

	[CompilerGenerated]
	private readonly double hCDMfJvvjY6;

	[CompilerGenerated]
	private readonly double V8aMfDJNFHQ;

	internal static object pxd1jDQutyheQq9dIdC8;

	public string System
	{
		[CompilerGenerated]
		get
		{
			return B0GMfcK0qvR;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return t3eMfT6tQCU;
		}
	}

	public string Profile
	{
		[CompilerGenerated]
		get
		{
			return IE7Mf3y8E7n;
		}
	}

	public double CutLengthMm
	{
		[CompilerGenerated]
		get
		{
			return l8DMfZwOPAi;
		}
	}

	public int Quantity
	{
		[CompilerGenerated]
		get
		{
			return mugMfPc4u0m;
		}
	}

	public double NetWeightKg
	{
		[CompilerGenerated]
		get
		{
			return IWcMfR09e1v;
		}
	}

	public double WasteWeightKg
	{
		[CompilerGenerated]
		get
		{
			return hCDMfJvvjY6;
		}
	}

	public double GrossWeightKg => NetWeightKg + WasteWeightKg;

	public double PaintAreaM2
	{
		[CompilerGenerated]
		get
		{
			return V8aMfDJNFHQ;
		}
	}

	public MemberBomItem(string string_3, string string_4, string string_5, double double_4, int int_1, double double_5, double double_6, double double_7)
	{
		B0GMfcK0qvR = string_3;
		t3eMfT6tQCU = string_4;
		IE7Mf3y8E7n = string_5;
		l8DMfZwOPAi = double_4;
		mugMfPc4u0m = int_1;
		IWcMfR09e1v = double_5;
		hCDMfJvvjY6 = double_6;
		V8aMfDJNFHQ = double_7;
	}

	internal static bool BQKAhoQuzVwdnTBqJ6vg()
	{
		return pxd1jDQutyheQq9dIdC8 == null;
	}
}

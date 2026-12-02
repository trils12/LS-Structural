using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

[AttributeUsage(AttributeTargets.Property)]
public sealed class FinPlateInputFieldAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string Sbbxbc8mjpV;

	[CompilerGenerated]
	private readonly string S6axbTmBs85;

	internal static object WuA9UP6MDwZfKjmY4hPg;

	public string Group
	{
		[CompilerGenerated]
		get
		{
			return Sbbxbc8mjpV;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return S6axbTmBs85;
		}
	}

	public FinPlateInputFieldAttribute(string string_2, string string_3)
	{
		Sbbxbc8mjpV = string_2;
		S6axbTmBs85 = string_3;
	}

	internal static bool MqTQmd6MbjkQM3Z2ZVyK()
	{
		return WuA9UP6MDwZfKjmY4hPg == null;
	}
}

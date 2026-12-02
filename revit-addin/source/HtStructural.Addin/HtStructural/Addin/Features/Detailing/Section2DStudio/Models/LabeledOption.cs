using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class LabeledOption<T>
{
	[CompilerGenerated]
	private T fy4CP90ojaZ;

	[CompilerGenerated]
	private string iiKCPxN56eB = "";

	private static object YlJ8rZwEgn8MRUm5dHo5;

	public T Value
	{
		[CompilerGenerated]
		get
		{
			return fy4CP90ojaZ;
		}
		[CompilerGenerated]
		set
		{
			fy4CP90ojaZ = value;
		}
	}

	public string Label
	{
		[CompilerGenerated]
		get
		{
			return iiKCPxN56eB;
		}
		[CompilerGenerated]
		set
		{
			iiKCPxN56eB = value;
		}
	}

	public override string ToString()
	{
		return Label;
	}

	internal static bool KPrSmpwEaZRvrQMrRuej()
	{
		return YlJ8rZwEgn8MRUm5dHo5 == null;
	}
}

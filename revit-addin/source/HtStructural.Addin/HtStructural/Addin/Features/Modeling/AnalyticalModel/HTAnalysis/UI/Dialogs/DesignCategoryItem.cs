using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Dialogs;

public sealed class DesignCategoryItem
{
	[CompilerGenerated]
	private readonly string xQPcGj6CSdY;

	[CompilerGenerated]
	private readonly string Nb7cGNaeOoU;

	[CompilerGenerated]
	private readonly string vrBcGcGuNZt;

	[CompilerGenerated]
	private readonly string R9ccGTkMVd3;

	[CompilerGenerated]
	private readonly int L21cG3GH3Vy;

	internal static object gdiUeR6zogbtgN6u3jr1;

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return xQPcGj6CSdY;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return Nb7cGNaeOoU;
		}
	}

	public string Group
	{
		[CompilerGenerated]
		get
		{
			return vrBcGcGuNZt;
		}
	}

	public string DesignVerb
	{
		[CompilerGenerated]
		get
		{
			return R9ccGTkMVd3;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return L21cG3GH3Vy;
		}
	}

	public string CountText
	{
		get
		{
			if (Count > 0)
			{
				return Count.ToString();
			}
			return "—";
		}
	}

	public DesignCategoryItem(string string_4, string string_5, string string_6, string string_7, int int_1)
	{
		xQPcGj6CSdY = string_4;
		Nb7cGNaeOoU = string_5;
		vrBcGcGuNZt = string_6;
		R9ccGTkMVd3 = string_7;
		L21cG3GH3Vy = int_1;
	}

	public override string ToString()
	{
		return Title;
	}

	internal static bool QjI2Ej6zkJg6bwS797nw()
	{
		return gdiUeR6zogbtgN6u3jr1 == null;
	}
}

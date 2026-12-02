using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public class MongDonViewFamilyTypeOption
{
	[CompilerGenerated]
	private ElementId CEHiJR0mKiu = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string bpiiJJZu7q4 = "";

	[CompilerGenerated]
	private ViewFamily FOniJDXPkOO = ViewFamily.Invalid;

	private static object Fxp2MeQVpfFgDSQ88QOK;

	public ElementId TypeId
	{
		[CompilerGenerated]
		get
		{
			return CEHiJR0mKiu;
		}
		[CompilerGenerated]
		set
		{
			CEHiJR0mKiu = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return bpiiJJZu7q4;
		}
		[CompilerGenerated]
		set
		{
			bpiiJJZu7q4 = value;
		}
	}

	public ViewFamily ViewFamily
	{
		[CompilerGenerated]
		get
		{
			return FOniJDXPkOO;
		}
		[CompilerGenerated]
		set
		{
			FOniJDXPkOO = value;
		}
	}

	public ViewFamily Family
	{
		get
		{
			return ViewFamily;
		}
		set
		{
			ViewFamily = value;
		}
	}

	public string DisplayName
	{
		get
		{
			if (ViewFamily == ViewFamily.Detail)
			{
				return "[Detail] " + Name;
			}
			if (ViewFamily == ViewFamily.Section)
			{
				return "[Section] " + Name;
			}
			return Name;
		}
	}

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool MbPKPlQVtWbiu7QLU0Ru()
	{
		return Fxp2MeQVpfFgDSQ88QOK == null;
	}
}

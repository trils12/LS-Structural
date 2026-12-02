using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public sealed class NativeStairRevitOptions
{
	[CompilerGenerated]
	private string p3KTn6R7gPN = string.Empty;

	[CompilerGenerated]
	private ElementId lNkTnr4Xtiq = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId XfBTnXbhpae = ElementId.InvalidElementId;

	[CompilerGenerated]
	private readonly List<NativeStairElementOption> zedTn0gSlbS = new List<NativeStairElementOption>();

	[CompilerGenerated]
	private readonly List<NativeStairElementOption> Fy9Tn2hY5o7 = new List<NativeStairElementOption>();

	[CompilerGenerated]
	private readonly List<NativeStairElementOption> OAWTnfXBIAX = new List<NativeStairElementOption>();

	[CompilerGenerated]
	private readonly List<NativeStairElementOption> PlkTnIVVRyo = new List<NativeStairElementOption>();

	[CompilerGenerated]
	private readonly List<StairRailingOption> XS4TnyQQ9K7 = new List<StairRailingOption>();

	private static object tl0MeFriMuCucDbN0TNg;

	public string DocumentTitle
	{
		[CompilerGenerated]
		get
		{
			return p3KTn6R7gPN;
		}
		[CompilerGenerated]
		set
		{
			p3KTn6R7gPN = value;
		}
	}

	public ElementId SuggestedBaseLevelId
	{
		[CompilerGenerated]
		get
		{
			return lNkTnr4Xtiq;
		}
		[CompilerGenerated]
		set
		{
			lNkTnr4Xtiq = value;
		}
	}

	public ElementId SuggestedTopLevelId
	{
		[CompilerGenerated]
		get
		{
			return XfBTnXbhpae;
		}
		[CompilerGenerated]
		set
		{
			XfBTnXbhpae = value;
		}
	}

	public List<NativeStairElementOption> Levels
	{
		[CompilerGenerated]
		get
		{
			return zedTn0gSlbS;
		}
	}

	public List<NativeStairElementOption> StairTypes
	{
		[CompilerGenerated]
		get
		{
			return Fy9Tn2hY5o7;
		}
	}

	public List<NativeStairElementOption> RunTypes
	{
		[CompilerGenerated]
		get
		{
			return OAWTnfXBIAX;
		}
	}

	public List<NativeStairElementOption> LandingTypes
	{
		[CompilerGenerated]
		get
		{
			return PlkTnIVVRyo;
		}
	}

	public List<StairRailingOption> RailingChoices
	{
		[CompilerGenerated]
		get
		{
			return XS4TnyQQ9K7;
		}
	}

	internal static bool oLuuh1ri9adnpgB1854H()
	{
		return tl0MeFriMuCucDbN0TNg == null;
	}
}

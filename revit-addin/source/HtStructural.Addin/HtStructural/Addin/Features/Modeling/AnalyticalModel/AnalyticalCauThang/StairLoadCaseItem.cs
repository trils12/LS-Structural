using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalCauThang;

public class StairLoadCaseItem
{
	[CompilerGenerated]
	private ElementId Edkj3uTPkjh;

	[CompilerGenerated]
	private string CUUj31pV5Mi;

	private static object VPP5jH6fMVQq0VUXFlpi;

	public ElementId LoadCaseId
	{
		[CompilerGenerated]
		get
		{
			return Edkj3uTPkjh;
		}
		[CompilerGenerated]
		set
		{
			Edkj3uTPkjh = value;
		}
	}

	public string LoadCaseName
	{
		[CompilerGenerated]
		get
		{
			return CUUj31pV5Mi;
		}
		[CompilerGenerated]
		set
		{
			CUUj31pV5Mi = value;
		}
	}

	public override string ToString()
	{
		return LoadCaseName;
	}

	internal static bool K4CBqw6f9eNX4xe0dUZL()
	{
		return VPP5jH6fMVQq0VUXFlpi == null;
	}
}

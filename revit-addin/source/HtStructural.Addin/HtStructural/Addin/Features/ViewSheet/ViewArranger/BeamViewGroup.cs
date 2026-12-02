using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.ViewSheet.ViewArranger;

public class BeamViewGroup
{
	[CompilerGenerated]
	private string UISLs8f6TRD;

	[CompilerGenerated]
	private List<BeamViewSizeInfo> MmHLs5aYjxE = new List<BeamViewSizeInfo>();

	[CompilerGenerated]
	private List<BeamViewSizeInfo> z10Lsurtd1u = new List<BeamViewSizeInfo>();

	private static object e8dTBIwXRxr6jI9EuWSI;

	public string CoreName
	{
		[CompilerGenerated]
		get
		{
			return UISLs8f6TRD;
		}
		[CompilerGenerated]
		set
		{
			UISLs8f6TRD = value;
		}
	}

	public List<BeamViewSizeInfo> McdViews
	{
		[CompilerGenerated]
		get
		{
			return MmHLs5aYjxE;
		}
		[CompilerGenerated]
		set
		{
			MmHLs5aYjxE = value;
		}
	}

	public List<BeamViewSizeInfo> McnViews
	{
		[CompilerGenerated]
		get
		{
			return z10Lsurtd1u;
		}
		[CompilerGenerated]
		set
		{
			z10Lsurtd1u = value;
		}
	}

	public bool HasMcn => McnViews.Count > 0;

	internal static bool gaE564wXJ9iNvLto9orr()
	{
		return e8dTBIwXRxr6jI9EuWSI == null;
	}
}

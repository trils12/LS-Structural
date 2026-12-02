using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class RevitBeamGroupInfo
{
	[CompilerGenerated]
	private string n6mj6ysF1nY = "Dầm Revit";

	[CompilerGenerated]
	private string QCTj6Sjb6lk = "";

	[CompilerGenerated]
	private double fZ8j6WjrvfZ = 220.0;

	[CompilerGenerated]
	private double Nigj68Ne0Py = 400.0;

	[CompilerGenerated]
	private Element V4Ij6598Bpr;

	[CompilerGenerated]
	private List<RevitSpanSegment> HF0j6ulHuC1 = new List<RevitSpanSegment>();

	private static object xkaXp56WDvdb8CFIb35o;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return n6mj6ysF1nY;
		}
		[CompilerGenerated]
		set
		{
			n6mj6ysF1nY = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return QCTj6Sjb6lk;
		}
		[CompilerGenerated]
		set
		{
			QCTj6Sjb6lk = value;
		}
	}

	public double BeamWidth
	{
		[CompilerGenerated]
		get
		{
			return fZ8j6WjrvfZ;
		}
		[CompilerGenerated]
		set
		{
			fZ8j6WjrvfZ = value;
		}
	}

	public double BeamHeight
	{
		[CompilerGenerated]
		get
		{
			return Nigj68Ne0Py;
		}
		[CompilerGenerated]
		set
		{
			Nigj68Ne0Py = value;
		}
	}

	public Element HostElement
	{
		[CompilerGenerated]
		get
		{
			return V4Ij6598Bpr;
		}
		[CompilerGenerated]
		set
		{
			V4Ij6598Bpr = value;
		}
	}

	public List<RevitSpanSegment> Spans
	{
		[CompilerGenerated]
		get
		{
			return HF0j6ulHuC1;
		}
		[CompilerGenerated]
		set
		{
			HF0j6ulHuC1 = value;
		}
	}

	internal static bool qttPT56WbXgHXkF42DwS()
	{
		return xkaXp56WDvdb8CFIb35o == null;
	}
}

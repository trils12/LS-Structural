using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

internal sealed class StairRebarPathInfo
{
	[CompilerGenerated]
	private StairRebarLine p6piFs8OFdV;

	[CompilerGenerated]
	private Curve ELWiFHm6Bce;

	[CompilerGenerated]
	private string Wf3iFUYmRDL;

	[CompilerGenerated]
	private bool gqgiFLjVKZr;

	[CompilerGenerated]
	private XYZ fQwiFCf3kca;

	[CompilerGenerated]
	private XYZ B04iFi5wu2B;

	[CompilerGenerated]
	private XYZ zQliFe1Gbpk;

	[CompilerGenerated]
	private double mCjiFl8PJSD;

	[CompilerGenerated]
	private XYZ jA4iFMIoOYL;

	[CompilerGenerated]
	private bool E1ViF9XmYJV;

	[CompilerGenerated]
	private StairRebarSegment ymMiFxMHy7m;

	internal static object KUb7kGQCqXvVcRuxERCI;

	public StairRebarLine Source
	{
		[CompilerGenerated]
		get
		{
			return p6piFs8OFdV;
		}
		[CompilerGenerated]
		set
		{
			p6piFs8OFdV = value;
		}
	}

	public Curve MainCurve
	{
		[CompilerGenerated]
		get
		{
			return ELWiFHm6Bce;
		}
		[CompilerGenerated]
		set
		{
			ELWiFHm6Bce = value;
		}
	}

	public string SegType
	{
		[CompilerGenerated]
		get
		{
			return Wf3iFUYmRDL;
		}
		[CompilerGenerated]
		set
		{
			Wf3iFUYmRDL = value;
		}
	}

	public bool IsVertical
	{
		[CompilerGenerated]
		get
		{
			return gqgiFLjVKZr;
		}
		[CompilerGenerated]
		set
		{
			gqgiFLjVKZr = value;
		}
	}

	public XYZ P1
	{
		[CompilerGenerated]
		get
		{
			return fQwiFCf3kca;
		}
		[CompilerGenerated]
		set
		{
			fQwiFCf3kca = value;
		}
	}

	public XYZ P2
	{
		[CompilerGenerated]
		get
		{
			return B04iFi5wu2B;
		}
		[CompilerGenerated]
		set
		{
			B04iFi5wu2B = value;
		}
	}

	public XYZ PathDir
	{
		[CompilerGenerated]
		get
		{
			return zQliFe1Gbpk;
		}
		[CompilerGenerated]
		set
		{
			zQliFe1Gbpk = value;
		}
	}

	public double PathLength
	{
		[CompilerGenerated]
		get
		{
			return mCjiFl8PJSD;
		}
		[CompilerGenerated]
		set
		{
			mCjiFl8PJSD = value;
		}
	}

	public XYZ RebarNormal
	{
		[CompilerGenerated]
		get
		{
			return jA4iFMIoOYL;
		}
		[CompilerGenerated]
		set
		{
			jA4iFMIoOYL = value;
		}
	}

	public bool IsMerged
	{
		[CompilerGenerated]
		get
		{
			return E1ViF9XmYJV;
		}
		[CompilerGenerated]
		set
		{
			E1ViF9XmYJV = value;
		}
	}

	public StairRebarSegment Segment
	{
		[CompilerGenerated]
		get
		{
			return ymMiFxMHy7m;
		}
		[CompilerGenerated]
		set
		{
			ymMiFxMHy7m = value;
		}
	}

	public string Comment => $"HT_Stair_Dist_{Source.SectionIndex}_{SegType}_{((!Source.IsTop) ? "Bot" : "Top")}" + (IsMerged ? "_Noi" : "");

	internal static bool vk1gIbQCgVChNhp51Z1o()
	{
		return KUb7kGQCqXvVcRuxERCI == null;
	}
}

using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.ViewSectionMong;

public class FoundationEdgeItem : ObservableObject
{
	[CompilerGenerated]
	private readonly XYZ VVqiNpylnJ0;

	[CompilerGenerated]
	private readonly XYZ K7wiNtA1GkV;

	[CompilerGenerated]
	private readonly double J4YiNzdCqct;

	[CompilerGenerated]
	private readonly double LLkicV8Gudw;

	[CompilerGenerated]
	private readonly double G5TicnTqTCf;

	[CompilerGenerated]
	private readonly double XE5icsCGvBV;

	private bool p95icHCeZL6;

	private static object IelFpRQVPoafmf2UcNbi;

	public XYZ StartPoint
	{
		[CompilerGenerated]
		get
		{
			return VVqiNpylnJ0;
		}
	}

	public XYZ EndPoint
	{
		[CompilerGenerated]
		get
		{
			return K7wiNtA1GkV;
		}
	}

	public double X1
	{
		[CompilerGenerated]
		get
		{
			return J4YiNzdCqct;
		}
	}

	public double Y1
	{
		[CompilerGenerated]
		get
		{
			return LLkicV8Gudw;
		}
	}

	public double X2
	{
		[CompilerGenerated]
		get
		{
			return G5TicnTqTCf;
		}
	}

	public double Y2
	{
		[CompilerGenerated]
		get
		{
			return XE5icsCGvBV;
		}
	}

	public bool IsSelected
	{
		get
		{
			return p95icHCeZL6;
		}
		set
		{
			p95icHCeZL6 = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public FoundationEdgeItem(XYZ xyz_2, XYZ xyz_3)
	{
		VVqiNpylnJ0 = xyz_2;
		K7wiNtA1GkV = xyz_3;
		J4YiNzdCqct = xyz_2.X;
		LLkicV8Gudw = xyz_2.Y;
		G5TicnTqTCf = xyz_3.X;
		XE5icsCGvBV = xyz_3.Y;
	}

	internal static bool aDkncnQVRjZwKFVxnPD8()
	{
		return IelFpRQVPoafmf2UcNbi == null;
	}
}

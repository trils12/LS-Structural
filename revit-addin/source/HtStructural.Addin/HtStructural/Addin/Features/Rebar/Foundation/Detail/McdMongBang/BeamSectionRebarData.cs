using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang.Strategies;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

public class BeamSectionRebarData
{
	[CompilerGenerated]
	private double Gpji8pJMnWJ;

	[CompilerGenerated]
	private double HyCi8tsMavo;

	[CompilerGenerated]
	private List<RebarInfo> V33i8zaOU9f = new List<RebarInfo>();

	[CompilerGenerated]
	private List<RebarInfo> u29i5VdlexE = new List<RebarInfo>();

	[CompilerGenerated]
	private List<StirrupInfo> YWoi5nAeFGL = new List<StirrupInfo>();

	[CompilerGenerated]
	private ElementId uofi5scTUB3;

	internal static object oIQBv9QH1ILgLGQjd7WA;

	public double B
	{
		[CompilerGenerated]
		get
		{
			return Gpji8pJMnWJ;
		}
		[CompilerGenerated]
		set
		{
			Gpji8pJMnWJ = value;
		}
	}

	public double H
	{
		[CompilerGenerated]
		get
		{
			return HyCi8tsMavo;
		}
		[CompilerGenerated]
		set
		{
			HyCi8tsMavo = value;
		}
	}

	public List<RebarInfo> MainBars
	{
		[CompilerGenerated]
		get
		{
			return V33i8zaOU9f;
		}
		[CompilerGenerated]
		set
		{
			V33i8zaOU9f = value;
		}
	}

	public List<RebarInfo> ExtraBars
	{
		[CompilerGenerated]
		get
		{
			return u29i5VdlexE;
		}
		[CompilerGenerated]
		set
		{
			u29i5VdlexE = value;
		}
	}

	public List<StirrupInfo> Stirrups
	{
		[CompilerGenerated]
		get
		{
			return YWoi5nAeFGL;
		}
		[CompilerGenerated]
		set
		{
			YWoi5nAeFGL = value;
		}
	}

	public ElementId ViewId
	{
		[CompilerGenerated]
		get
		{
			return uofi5scTUB3;
		}
		[CompilerGenerated]
		set
		{
			uofi5scTUB3 = value;
		}
	}

	internal static bool GOqYKXQH7pqwBEouLc42()
	{
		return oIQBv9QH1ILgLGQjd7WA == null;
	}
}

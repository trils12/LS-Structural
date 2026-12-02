using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public class TitleBlockOption
{
	[CompilerGenerated]
	private ElementId mcHHJSSSJBe = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId qhwHJWGc9lQ = ElementId.InvalidElementId;

	[CompilerGenerated]
	private bool hK1HJ8Xl0rE;

	[CompilerGenerated]
	private ElementId yX3HJ5lmRnO = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string n8MHJuTmpGA = "";

	[CompilerGenerated]
	private string bTcHJ1uFBgE = "";

	[CompilerGenerated]
	private string IO3HJ7bN9H4 = "";

	[CompilerGenerated]
	private string pfGHJOIXi3E = "";

	[CompilerGenerated]
	private string qKQHJqStXVU = "";

	[CompilerGenerated]
	private double hXwHJgjMCXq = 420.0;

	[CompilerGenerated]
	private double FMTHJaGJn0H = 297.0;

	[CompilerGenerated]
	private double YPPHJKL07mS = 22.0;

	[CompilerGenerated]
	private double SWSHJEsX1mj = 10.0;

	[CompilerGenerated]
	private double lNZHJ4buDhU = 58.0;

	[CompilerGenerated]
	private double l6oHJoed97S = 10.0;

	[CompilerGenerated]
	private double jmDHJk9MoYu = 22.0;

	[CompilerGenerated]
	private double a0iHJAcl56v = 10.0;

	[CompilerGenerated]
	private double U8HHJF3VR9H = 58.0;

	[CompilerGenerated]
	private double A4mHJYqj0Ci = 10.0;

	[CompilerGenerated]
	private bool RkHHJdM1qQk;

	[CompilerGenerated]
	private List<Tuple<double, double, double, double>> lAHHJpQFXwF = new List<Tuple<double, double, double, double>>();

	private static object wN0vWxwjTc1SoYlsMEOJ;

	public ElementId TitleBlockSymbolId
	{
		[CompilerGenerated]
		get
		{
			return mcHHJSSSJBe;
		}
		[CompilerGenerated]
		set
		{
			mcHHJSSSJBe = value;
		}
	}

	public ElementId SampleSheetId
	{
		[CompilerGenerated]
		get
		{
			return qhwHJWGc9lQ;
		}
		[CompilerGenerated]
		set
		{
			qhwHJWGc9lQ = value;
		}
	}

	public bool IsExistingSheet
	{
		[CompilerGenerated]
		get
		{
			return hK1HJ8Xl0rE;
		}
		[CompilerGenerated]
		set
		{
			hK1HJ8Xl0rE = value;
		}
	}

	public ElementId TargetSheetId
	{
		[CompilerGenerated]
		get
		{
			return yX3HJ5lmRnO;
		}
		[CompilerGenerated]
		set
		{
			yX3HJ5lmRnO = value;
		}
	}

	public string ExistingSheetNumber
	{
		[CompilerGenerated]
		get
		{
			return n8MHJuTmpGA;
		}
		[CompilerGenerated]
		set
		{
			n8MHJuTmpGA = value;
		}
	}

	public string ExistingSheetName
	{
		[CompilerGenerated]
		get
		{
			return bTcHJ1uFBgE;
		}
		[CompilerGenerated]
		set
		{
			bTcHJ1uFBgE = value;
		}
	}

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return IO3HJ7bN9H4;
		}
		[CompilerGenerated]
		set
		{
			IO3HJ7bN9H4 = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return pfGHJOIXi3E;
		}
		[CompilerGenerated]
		set
		{
			pfGHJOIXi3E = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return qKQHJqStXVU;
		}
		[CompilerGenerated]
		set
		{
			qKQHJqStXVU = value;
		}
	}

	public double OuterWidthMm
	{
		[CompilerGenerated]
		get
		{
			return hXwHJgjMCXq;
		}
		[CompilerGenerated]
		set
		{
			hXwHJgjMCXq = value;
		}
	}

	public double OuterHeightMm
	{
		[CompilerGenerated]
		get
		{
			return FMTHJaGJn0H;
		}
		[CompilerGenerated]
		set
		{
			FMTHJaGJn0H = value;
		}
	}

	public double PadLeftMm
	{
		[CompilerGenerated]
		get
		{
			return YPPHJKL07mS;
		}
		[CompilerGenerated]
		set
		{
			YPPHJKL07mS = value;
		}
	}

	public double PadBottomMm
	{
		[CompilerGenerated]
		get
		{
			return SWSHJEsX1mj;
		}
		[CompilerGenerated]
		set
		{
			SWSHJEsX1mj = value;
		}
	}

	public double PadRightMm
	{
		[CompilerGenerated]
		get
		{
			return lNZHJ4buDhU;
		}
		[CompilerGenerated]
		set
		{
			lNZHJ4buDhU = value;
		}
	}

	public double PadTopMm
	{
		[CompilerGenerated]
		get
		{
			return l6oHJoed97S;
		}
		[CompilerGenerated]
		set
		{
			l6oHJoed97S = value;
		}
	}

	public double DefaultPadLeftMm
	{
		[CompilerGenerated]
		get
		{
			return jmDHJk9MoYu;
		}
		[CompilerGenerated]
		set
		{
			jmDHJk9MoYu = value;
		}
	}

	public double DefaultPadBottomMm
	{
		[CompilerGenerated]
		get
		{
			return a0iHJAcl56v;
		}
		[CompilerGenerated]
		set
		{
			a0iHJAcl56v = value;
		}
	}

	public double DefaultPadRightMm
	{
		[CompilerGenerated]
		get
		{
			return U8HHJF3VR9H;
		}
		[CompilerGenerated]
		set
		{
			U8HHJF3VR9H = value;
		}
	}

	public double DefaultPadTopMm
	{
		[CompilerGenerated]
		get
		{
			return A4mHJYqj0Ci;
		}
		[CompilerGenerated]
		set
		{
			A4mHJYqj0Ci = value;
		}
	}

	public bool HasCustomPickedRegion
	{
		[CompilerGenerated]
		get
		{
			return RkHHJdM1qQk;
		}
		[CompilerGenerated]
		set
		{
			RkHHJdM1qQk = value;
		}
	}

	public List<Tuple<double, double, double, double>> PreviewLinesMm
	{
		[CompilerGenerated]
		get
		{
			return lAHHJpQFXwF;
		}
		[CompilerGenerated]
		set
		{
			lAHHJpQFXwF = value;
		}
	}

	public double InnerWidthMm => Math.Max(100.0, OuterWidthMm - PadLeftMm - PadRightMm);

	public double InnerHeightMm => Math.Max(80.0, OuterHeightMm - PadBottomMm - PadTopMm);

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool PqfyUvwj3YfoffFbjWJn()
	{
		return wN0vWxwjTc1SoYlsMEOJ == null;
	}
}

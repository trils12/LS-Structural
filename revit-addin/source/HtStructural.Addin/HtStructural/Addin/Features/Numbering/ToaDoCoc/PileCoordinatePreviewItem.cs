using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.ToaDoCoc;

public class PileCoordinatePreviewItem : ObservableObject
{
	[CompilerGenerated]
	private ElementId vm4Uhf3DpfD;

	[CompilerGenerated]
	private string dIOUhI8jwHk = "";

	[CompilerGenerated]
	private string e8CUhyMUCGx = "";

	private string seWUhS07Aci = "";

	private string MKPUhWDFMtV = "";

	private string HL8Uh8LIyHw = "";

	private string fgGUh5rkBsJ = "";

	private string yyuUhuvguc5 = "";

	[CompilerGenerated]
	private double z3dUh1kAElx;

	[CompilerGenerated]
	private double rrAUh7GuvjT;

	[CompilerGenerated]
	private double QhXUhOW3DnS;

	[CompilerGenerated]
	private double eJPUhq89ivB;

	[CompilerGenerated]
	private double PTgUhgWbWal;

	internal static object WECklIwvJoAeKlpjBmX3;

	public ElementId PileId
	{
		[CompilerGenerated]
		get
		{
			return vm4Uhf3DpfD;
		}
		[CompilerGenerated]
		set
		{
			vm4Uhf3DpfD = value;
		}
	}

	public string PileName
	{
		[CompilerGenerated]
		get
		{
			return dIOUhI8jwHk;
		}
		[CompilerGenerated]
		set
		{
			dIOUhI8jwHk = value;
		}
	}

	public string PileMark
	{
		[CompilerGenerated]
		get
		{
			return e8CUhyMUCGx;
		}
		[CompilerGenerated]
		set
		{
			e8CUhyMUCGx = value;
		}
	}

	public string ValX
	{
		get
		{
			return seWUhS07Aci;
		}
		set
		{
			if (seWUhS07Aci != value)
			{
				seWUhS07Aci = value;
				OnPropertyChanged("ValX");
			}
		}
	}

	public string ValY
	{
		get
		{
			return MKPUhWDFMtV;
		}
		set
		{
			if (MKPUhWDFMtV != value)
			{
				MKPUhWDFMtV = value;
				OnPropertyChanged("ValY");
			}
		}
	}

	public string ValZ
	{
		get
		{
			return HL8Uh8LIyHw;
		}
		set
		{
			if (HL8Uh8LIyHw != value)
			{
				HL8Uh8LIyHw = value;
				OnPropertyChanged("ValZ");
			}
		}
	}

	public string ValTopZ
	{
		get
		{
			return fgGUh5rkBsJ;
		}
		set
		{
			if (fgGUh5rkBsJ != value)
			{
				fgGUh5rkBsJ = value;
				OnPropertyChanged("ValTopZ");
			}
		}
	}

	public string ValBottomZ
	{
		get
		{
			return yyuUhuvguc5;
		}
		set
		{
			if (yyuUhuvguc5 != value)
			{
				yyuUhuvguc5 = value;
				OnPropertyChanged("ValBottomZ");
			}
		}
	}

	public double RelativeX
	{
		[CompilerGenerated]
		get
		{
			return z3dUh1kAElx;
		}
		[CompilerGenerated]
		set
		{
			z3dUh1kAElx = value;
		}
	}

	public double RelativeY
	{
		[CompilerGenerated]
		get
		{
			return rrAUh7GuvjT;
		}
		[CompilerGenerated]
		set
		{
			rrAUh7GuvjT = value;
		}
	}

	public double RelativeZ
	{
		[CompilerGenerated]
		get
		{
			return QhXUhOW3DnS;
		}
		[CompilerGenerated]
		set
		{
			QhXUhOW3DnS = value;
		}
	}

	public double RelativeTopZ
	{
		[CompilerGenerated]
		get
		{
			return eJPUhq89ivB;
		}
		[CompilerGenerated]
		set
		{
			eJPUhq89ivB = value;
		}
	}

	public double RelativeBottomZ
	{
		[CompilerGenerated]
		get
		{
			return PTgUhgWbWal;
		}
		[CompilerGenerated]
		set
		{
			PTgUhgWbWal = value;
		}
	}

	internal static bool p4xZNlwvDs2RnbrBo3wD()
	{
		return WECklIwvJoAeKlpjBmX3 == null;
	}
}

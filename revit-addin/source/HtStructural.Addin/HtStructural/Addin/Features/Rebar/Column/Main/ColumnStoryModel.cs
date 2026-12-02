using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnStoryModel : ObservableObject
{
	[CompilerGenerated]
	private int UbPnQqYu1bH;

	[CompilerGenerated]
	private string YV0nQg8OjeZ;

	[CompilerGenerated]
	private string dhvnQaxTDGX;

	[CompilerGenerated]
	private Element aL4nQKrP3M4;

	[CompilerGenerated]
	private XYZ kqGnQEcY1PK;

	[CompilerGenerated]
	private XYZ ShFnQ4hqNPn;

	[CompilerGenerated]
	private double aM0nQoi37Ld;

	[CompilerGenerated]
	private double KlHnQktEMFm;

	[CompilerGenerated]
	private double MkLnQABvWNY;

	[CompilerGenerated]
	private double oRqnQFtHm2B;

	[CompilerGenerated]
	private double jm6nQYl3cqf;

	[CompilerGenerated]
	private double xDjnQdmWf2l;

	[CompilerGenerated]
	private double QqOnQpfuYJR;

	[CompilerGenerated]
	private double IOpnQtrhp0t;

	[CompilerGenerated]
	private bool ntMnQzlK7ax;

	[CompilerGenerated]
	private int M95n6VnJwQf = -1;

	[CompilerGenerated]
	private int LDEn6nHW7uy = -1;

	private bool adsn6spiIwl = true;

	[CompilerGenerated]
	private Action cPJn6HcacXi;

	[CompilerGenerated]
	private double RIOn6UgyfNw;

	[CompilerGenerated]
	private double UgQn6LDCDsh;

	private double uJnn6CAv0dn;

	private double AAIn6iMKnay;

	internal static object i1fTIVhAo9JLZlZ88X1P;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return UbPnQqYu1bH;
		}
		[CompilerGenerated]
		set
		{
			UbPnQqYu1bH = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return YV0nQg8OjeZ;
		}
		[CompilerGenerated]
		set
		{
			YV0nQg8OjeZ = value;
		}
	}

	public string TopLevelName
	{
		[CompilerGenerated]
		get
		{
			return dhvnQaxTDGX;
		}
		[CompilerGenerated]
		set
		{
			dhvnQaxTDGX = value;
		}
	}

	public Element ColumnElement
	{
		[CompilerGenerated]
		get
		{
			return aL4nQKrP3M4;
		}
		[CompilerGenerated]
		set
		{
			aL4nQKrP3M4 = value;
		}
	}

	public XYZ BasePoint
	{
		[CompilerGenerated]
		get
		{
			return kqGnQEcY1PK;
		}
		[CompilerGenerated]
		set
		{
			kqGnQEcY1PK = value;
		}
	}

	public XYZ TopPoint
	{
		[CompilerGenerated]
		get
		{
			return ShFnQ4hqNPn;
		}
		[CompilerGenerated]
		set
		{
			ShFnQ4hqNPn = value;
		}
	}

	public double SectionB
	{
		[CompilerGenerated]
		get
		{
			return aM0nQoi37Ld;
		}
		[CompilerGenerated]
		set
		{
			aM0nQoi37Ld = value;
		}
	}

	public double SectionH
	{
		[CompilerGenerated]
		get
		{
			return KlHnQktEMFm;
		}
		[CompilerGenerated]
		set
		{
			KlHnQktEMFm = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return MkLnQABvWNY;
		}
		[CompilerGenerated]
		set
		{
			MkLnQABvWNY = value;
		}
	}

	public double BeamDepthTop
	{
		[CompilerGenerated]
		get
		{
			return oRqnQFtHm2B;
		}
		[CompilerGenerated]
		set
		{
			oRqnQFtHm2B = value;
		}
	}

	public double BeamDepthBottom
	{
		[CompilerGenerated]
		get
		{
			return jm6nQYl3cqf;
		}
		[CompilerGenerated]
		set
		{
			jm6nQYl3cqf = value;
		}
	}

	public double ClearHeight => Height - BeamDepthTop;

	public double DrawY
	{
		[CompilerGenerated]
		get
		{
			return xDjnQdmWf2l;
		}
		[CompilerGenerated]
		set
		{
			xDjnQdmWf2l = value;
		}
	}

	public double DrawHeight
	{
		[CompilerGenerated]
		get
		{
			return QqOnQpfuYJR;
		}
		[CompilerGenerated]
		set
		{
			QqOnQpfuYJR = value;
		}
	}

	public double DrawSectionY
	{
		[CompilerGenerated]
		get
		{
			return IOpnQtrhp0t;
		}
		[CompilerGenerated]
		set
		{
			IOpnQtrhp0t = value;
		}
	}

	public bool IsRotatedRelative
	{
		[CompilerGenerated]
		get
		{
			return ntMnQzlK7ax;
		}
		[CompilerGenerated]
		set
		{
			ntMnQzlK7ax = value;
		}
	}

	public int BottomBoundaryIndex
	{
		[CompilerGenerated]
		get
		{
			return M95n6VnJwQf;
		}
		[CompilerGenerated]
		set
		{
			M95n6VnJwQf = value;
		}
	}

	public int TopBoundaryIndex
	{
		[CompilerGenerated]
		get
		{
			return LDEn6nHW7uy;
		}
		[CompilerGenerated]
		set
		{
			LDEn6nHW7uy = value;
		}
	}

	public bool IsCreateRebar
	{
		get
		{
			return adsn6spiIwl;
		}
		set
		{
			if (adsn6spiIwl != value)
			{
				adsn6spiIwl = value;
				OnPropertyChanged("IsCreateRebar");
				OnCreateRebarChanged?.Invoke();
			}
		}
	}

	public Action OnCreateRebarChanged
	{
		[CompilerGenerated]
		get
		{
			return cPJn6HcacXi;
		}
		[CompilerGenerated]
		set
		{
			cPJn6HcacXi = value;
		}
	}

	public double CheckCanvasX
	{
		[CompilerGenerated]
		get
		{
			return RIOn6UgyfNw;
		}
		[CompilerGenerated]
		set
		{
			RIOn6UgyfNw = value;
		}
	}

	public double CheckCanvasY
	{
		[CompilerGenerated]
		get
		{
			return UgQn6LDCDsh;
		}
		[CompilerGenerated]
		set
		{
			UgQn6LDCDsh = value;
		}
	}

	public double CheckScreenX
	{
		get
		{
			return uJnn6CAv0dn;
		}
		set
		{
			uJnn6CAv0dn = value;
			OnPropertyChanged("CheckScreenX");
		}
	}

	public double CheckScreenY
	{
		get
		{
			return AAIn6iMKnay;
		}
		set
		{
			AAIn6iMKnay = value;
			OnPropertyChanged("CheckScreenY");
		}
	}

	internal static bool TF44vGhAko8NRW8PbHKb()
	{
		return i1fTIVhAo9JLZlZ88X1P == null;
	}
}

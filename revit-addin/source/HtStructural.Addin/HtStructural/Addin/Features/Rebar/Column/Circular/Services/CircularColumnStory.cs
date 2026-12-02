using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Circular.Services;

public class CircularColumnStory : ObservableObject
{
	[CompilerGenerated]
	private int BQhnGdl3fsA;

	[CompilerGenerated]
	private string z8GnGpXwU8U;

	[CompilerGenerated]
	private string muhnGtpnReC = "";

	[CompilerGenerated]
	private double h3GnGzrYDPh;

	[CompilerGenerated]
	private double lQEnhVNhlTw;

	[CompilerGenerated]
	private Element SqDnhn9KhIa;

	[CompilerGenerated]
	private XYZ lnqnhsFSQod;

	[CompilerGenerated]
	private XYZ MVenhHRH5va;

	[CompilerGenerated]
	private double O2AnhUvSkJK;

	[CompilerGenerated]
	private double vkDnhLolPiR;

	private double mMlnhCRTf8M;

	[CompilerGenerated]
	private double Ry2nhiewJMV;

	[CompilerGenerated]
	private double EmRnheMG1s0;

	[CompilerGenerated]
	private double CdHnhl1PVdh;

	[CompilerGenerated]
	private double OaNnhMHK5GC;

	private static object N0khlMhAP689iU6a1sVg;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return BQhnGdl3fsA;
		}
		[CompilerGenerated]
		set
		{
			BQhnGdl3fsA = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return z8GnGpXwU8U;
		}
		[CompilerGenerated]
		set
		{
			z8GnGpXwU8U = value;
		}
	}

	public string TopLevelName
	{
		[CompilerGenerated]
		get
		{
			return muhnGtpnReC;
		}
		[CompilerGenerated]
		set
		{
			muhnGtpnReC = value;
		}
	}

	public double BaseElevationMm
	{
		[CompilerGenerated]
		get
		{
			return h3GnGzrYDPh;
		}
		[CompilerGenerated]
		set
		{
			h3GnGzrYDPh = value;
		}
	}

	public double TopElevationMm
	{
		[CompilerGenerated]
		get
		{
			return lQEnhVNhlTw;
		}
		[CompilerGenerated]
		set
		{
			lQEnhVNhlTw = value;
		}
	}

	public Element ColumnElement
	{
		[CompilerGenerated]
		get
		{
			return SqDnhn9KhIa;
		}
		[CompilerGenerated]
		set
		{
			SqDnhn9KhIa = value;
		}
	}

	public XYZ BasePoint
	{
		[CompilerGenerated]
		get
		{
			return lnqnhsFSQod;
		}
		[CompilerGenerated]
		set
		{
			lnqnhsFSQod = value;
		}
	}

	public XYZ TopPoint
	{
		[CompilerGenerated]
		get
		{
			return MVenhHRH5va;
		}
		[CompilerGenerated]
		set
		{
			MVenhHRH5va = value;
		}
	}

	public double Diameter
	{
		[CompilerGenerated]
		get
		{
			return O2AnhUvSkJK;
		}
		[CompilerGenerated]
		set
		{
			O2AnhUvSkJK = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return vkDnhLolPiR;
		}
		[CompilerGenerated]
		set
		{
			vkDnhLolPiR = value;
		}
	}

	public double BeamDepthTop
	{
		get
		{
			return mMlnhCRTf8M;
		}
		set
		{
			mMlnhCRTf8M = value;
			OnPropertyChanged("BeamDepthTop");
			OnPropertyChanged("ClearHeight");
		}
	}

	public double BeamDepthBottom
	{
		[CompilerGenerated]
		get
		{
			return Ry2nhiewJMV;
		}
		[CompilerGenerated]
		set
		{
			Ry2nhiewJMV = value;
		}
	}

	public double ClearHeight => Height - BeamDepthTop;

	public double DrawY
	{
		[CompilerGenerated]
		get
		{
			return EmRnheMG1s0;
		}
		[CompilerGenerated]
		set
		{
			EmRnheMG1s0 = value;
		}
	}

	public double DrawHeight
	{
		[CompilerGenerated]
		get
		{
			return CdHnhl1PVdh;
		}
		[CompilerGenerated]
		set
		{
			CdHnhl1PVdh = value;
		}
	}

	public double DrawSectionY
	{
		[CompilerGenerated]
		get
		{
			return OaNnhMHK5GC;
		}
		[CompilerGenerated]
		set
		{
			OaNnhMHK5GC = value;
		}
	}

	internal static bool rTplD3hAR5YG4j7qr3HO()
	{
		return N0khlMhAP689iU6a1sVg == null;
	}
}

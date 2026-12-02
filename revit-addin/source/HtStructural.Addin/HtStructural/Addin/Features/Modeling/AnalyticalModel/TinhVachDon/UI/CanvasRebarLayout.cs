using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public sealed class CanvasRebarLayout
{
	[CompilerGenerated]
	private string EW4NiMIEBOQ = "";

	[CompilerGenerated]
	private double fuVNi9xDReX = 30.0;

	[CompilerGenerated]
	private double AHWNix9OnCW = 12.0;

	[CompilerGenerated]
	private double rAaNimUCOgU = 200.0;

	[CompilerGenerated]
	private List<EdgeRebarZone> LD1NijH7xtx = new List<EdgeRebarZone>();

	[CompilerGenerated]
	private bool aRwNiNnjAOL;

	[CompilerGenerated]
	private List<RectRebarZone> h9WNiccNVrq = new List<RectRebarZone>();

	internal static object ciKPbb6q5qm2J5SaLZHy;

	public string GeometryKey
	{
		[CompilerGenerated]
		get
		{
			return EW4NiMIEBOQ;
		}
		[CompilerGenerated]
		set
		{
			EW4NiMIEBOQ = value;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return fuVNi9xDReX;
		}
		[CompilerGenerated]
		set
		{
			fuVNi9xDReX = value;
		}
	}

	public double BaseDiameter
	{
		[CompilerGenerated]
		get
		{
			return AHWNix9OnCW;
		}
		[CompilerGenerated]
		set
		{
			AHWNix9OnCW = value;
		}
	}

	public double BaseSpacing
	{
		[CompilerGenerated]
		get
		{
			return rAaNimUCOgU;
		}
		[CompilerGenerated]
		set
		{
			rAaNimUCOgU = value;
		}
	}

	public List<EdgeRebarZone> Groups
	{
		[CompilerGenerated]
		get
		{
			return LD1NijH7xtx;
		}
		[CompilerGenerated]
		set
		{
			LD1NijH7xtx = value;
		}
	}

	public bool RectangleMode
	{
		[CompilerGenerated]
		get
		{
			return aRwNiNnjAOL;
		}
		[CompilerGenerated]
		set
		{
			aRwNiNnjAOL = value;
		}
	}

	public List<RectRebarZone> Rectangles
	{
		[CompilerGenerated]
		get
		{
			return h9WNiccNVrq;
		}
		[CompilerGenerated]
		set
		{
			h9WNiccNVrq = value;
		}
	}

	public string CacheKey => string.Join("|", new string[4]
	{
		GeometryKey,
		F(Cover),
		F(BaseDiameter),
		F(BaseSpacing)
	}.Concat(Groups.Select((EdgeRebarZone g) => F(g.Diameter) + ":" + F(g.Spacing) + ":" + string.Join(";", g.Ranges.Select((EdgeRange r) => r.Edge + "," + F(r.Start) + "," + F(r.End)))))) + "|rect=" + RectangleMode + "|" + string.Join(";", Rectangles.Select((RectRebarZone r) => r.CacheKey));

	public CanvasRebarLayout FN5NilwLvVQ()
	{
		return new CanvasRebarLayout
		{
			GeometryKey = GeometryKey,
			Cover = Cover,
			BaseDiameter = BaseDiameter,
			BaseSpacing = BaseSpacing,
			Groups = Groups.Select((EdgeRebarZone g) => g.HgGNin72gHQ()).ToList(),
			RectangleMode = RectangleMode,
			Rectangles = Rectangles.Select((RectRebarZone r) => r.UcVNi63ZdaZ()).ToList()
		};
	}

	internal static string F(double v)
	{
		return v.ToString("R", CultureInfo.InvariantCulture);
	}

	internal static bool fCVVAv6quobOpYr7GjCC()
	{
		return ciKPbb6q5qm2J5SaLZHy == null;
	}
}

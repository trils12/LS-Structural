using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Estimation.VanKhuOn;

public class FormworkResult
{
	[CompilerGenerated]
	private ElementId s6nsnY8c422;

	[CompilerGenerated]
	private string TEGsnduu4ha;

	[CompilerGenerated]
	private string cnesnpa2aJx;

	[CompilerGenerated]
	private string qyasntpr6Gx;

	[CompilerGenerated]
	private string PxBsnz7y1nM;

	[CompilerGenerated]
	private string wcRssV4MBhw;

	[CompilerGenerated]
	private double tlhssnnaRlF;

	[CompilerGenerated]
	private double s8xsssscqSW;

	[CompilerGenerated]
	private string LuBssHg4NDn;

	[CompilerGenerated]
	private List<GeometryObject> yGUssUrWmUS = new List<GeometryObject>();

	[CompilerGenerated]
	private List<GeometryObject> aS9ssL9l33U = new List<GeometryObject>();

	internal static object skFM0qwspvB111jf6RBG;

	public ElementId ElementId
	{
		[CompilerGenerated]
		get
		{
			return s6nsnY8c422;
		}
		[CompilerGenerated]
		set
		{
			s6nsnY8c422 = value;
		}
	}

	public string ElementIdString
	{
		[CompilerGenerated]
		get
		{
			return TEGsnduu4ha;
		}
		[CompilerGenerated]
		set
		{
			TEGsnduu4ha = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return cnesnpa2aJx;
		}
		[CompilerGenerated]
		set
		{
			cnesnpa2aJx = value;
		}
	}

	public string HostMark
	{
		[CompilerGenerated]
		get
		{
			return qyasntpr6Gx;
		}
		[CompilerGenerated]
		set
		{
			qyasntpr6Gx = value;
		}
	}

	public string CategoryName
	{
		[CompilerGenerated]
		get
		{
			return PxBsnz7y1nM;
		}
		[CompilerGenerated]
		set
		{
			PxBsnz7y1nM = value;
		}
	}

	public string CategoryNameVi
	{
		[CompilerGenerated]
		get
		{
			return wcRssV4MBhw;
		}
		[CompilerGenerated]
		set
		{
			wcRssV4MBhw = value;
		}
	}

	public double BottomArea
	{
		[CompilerGenerated]
		get
		{
			return tlhssnnaRlF;
		}
		[CompilerGenerated]
		set
		{
			tlhssnnaRlF = value;
		}
	}

	public double SideArea
	{
		[CompilerGenerated]
		get
		{
			return s8xsssscqSW;
		}
		[CompilerGenerated]
		set
		{
			s8xsssscqSW = value;
		}
	}

	public double TotalArea => BottomArea + SideArea;

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return LuBssHg4NDn;
		}
		[CompilerGenerated]
		set
		{
			LuBssHg4NDn = value;
		}
	}

	public List<GeometryObject> BottomGeometries
	{
		[CompilerGenerated]
		get
		{
			return yGUssUrWmUS;
		}
		[CompilerGenerated]
		set
		{
			yGUssUrWmUS = value;
		}
	}

	public List<GeometryObject> SideGeometries
	{
		[CompilerGenerated]
		get
		{
			return aS9ssL9l33U;
		}
		[CompilerGenerated]
		set
		{
			aS9ssL9l33U = value;
		}
	}

	internal static bool iVQYAkwstlVjVMuD2jOo()
	{
		return skFM0qwspvB111jf6RBG == null;
	}
}

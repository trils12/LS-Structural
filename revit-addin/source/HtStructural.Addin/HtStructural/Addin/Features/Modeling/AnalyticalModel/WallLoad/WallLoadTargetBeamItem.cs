using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public class WallLoadTargetBeamItem : ObservableObject
{
	private double Qxf9DgVcwgO;

	private double pDh9DaGVypv;

	private double KPc9DKkRftQ;

	[CompilerGenerated]
	private ElementId c6A9DE5DFxt;

	[CompilerGenerated]
	private string OmZ9D4jQ7dk;

	[CompilerGenerated]
	private string IYo9DoGnkyh;

	[CompilerGenerated]
	private double xAU9DkhDJqf;

	[CompilerGenerated]
	private double kT89DAn2FPw;

	[CompilerGenerated]
	private double tC39DFwgRww;

	[CompilerGenerated]
	private double G1J9DYcJSNp;

	[CompilerGenerated]
	private string PH49Dd47BEc;

	[CompilerGenerated]
	private ElementId gQR9Dpp19Hj;

	internal static object RuYhrtQdHQGHMNC8KkNu;

	public ElementId BeamId
	{
		[CompilerGenerated]
		get
		{
			return c6A9DE5DFxt;
		}
		[CompilerGenerated]
		set
		{
			c6A9DE5DFxt = value;
		}
	}

	public string SystemName
	{
		[CompilerGenerated]
		get
		{
			return OmZ9D4jQ7dk;
		}
		[CompilerGenerated]
		set
		{
			OmZ9D4jQ7dk = value;
		}
	}

	public string TenTang
	{
		[CompilerGenerated]
		get
		{
			return IYo9DoGnkyh;
		}
		[CompilerGenerated]
		set
		{
			IYo9DoGnkyh = value;
		}
	}

	public double CaoDo
	{
		[CompilerGenerated]
		get
		{
			return xAU9DkhDJqf;
		}
		[CompilerGenerated]
		set
		{
			xAU9DkhDJqf = value;
		}
	}

	public double ChieuCaoTang
	{
		[CompilerGenerated]
		get
		{
			return kT89DAn2FPw;
		}
		[CompilerGenerated]
		set
		{
			kT89DAn2FPw = value;
		}
	}

	public double WallHeight
	{
		[CompilerGenerated]
		get
		{
			return tC39DFwgRww;
		}
		[CompilerGenerated]
		set
		{
			tC39DFwgRww = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return G1J9DYcJSNp;
		}
		[CompilerGenerated]
		set
		{
			G1J9DYcJSNp = value;
		}
	}

	public string AreaLoadStr
	{
		[CompilerGenerated]
		get
		{
			return PH49Dd47BEc;
		}
		[CompilerGenerated]
		set
		{
			PH49Dd47BEc = value;
		}
	}

	public double ChieuCaoDam
	{
		get
		{
			return KPc9DKkRftQ;
		}
		set
		{
			KPc9DKkRftQ = value;
			OnPropertyChanged("ChieuCaoDam");
		}
	}

	public double ChieuCaoTuong
	{
		get
		{
			return pDh9DaGVypv;
		}
		set
		{
			pDh9DaGVypv = value;
			OnPropertyChanged("ChieuCaoTuong");
		}
	}

	public double TieuChuanLoad
	{
		get
		{
			return Qxf9DgVcwgO;
		}
		set
		{
			Qxf9DgVcwgO = value;
			OnPropertyChanged("TieuChuanLoad");
		}
	}

	public ElementId ExistingLineLoadId
	{
		[CompilerGenerated]
		get
		{
			return gQR9Dpp19Hj;
		}
		[CompilerGenerated]
		set
		{
			gQR9Dpp19Hj = value;
		}
	}

	internal static bool mGWM9mQdUq0bYw6YGTMU()
	{
		return RuYhrtQdHQGHMNC8KkNu == null;
	}
}

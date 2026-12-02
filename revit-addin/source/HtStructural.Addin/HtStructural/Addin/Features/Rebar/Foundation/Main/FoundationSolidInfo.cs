using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Main;

public class FoundationSolidInfo
{
	[CompilerGenerated]
	private int WC9iNL0tXwb;

	[CompilerGenerated]
	private string cC8iNCrgWdm = "";

	[CompilerGenerated]
	private string mbjiNixrfdx = "";

	[CompilerGenerated]
	private FoundationSolidRole MgbiNey0KPe = FoundationSolidRole.Other;

	[CompilerGenerated]
	private double QY9iNlHkmW0;

	[CompilerGenerated]
	private double Mx1iNMeig8E;

	[CompilerGenerated]
	private double NGYiN981x9x;

	[CompilerGenerated]
	private double MW3iNxMIDDF;

	[CompilerGenerated]
	private double XgtiNmSdoSL;

	[CompilerGenerated]
	private double CY8iNjHcJr7;

	[CompilerGenerated]
	private double oSdiNNpWVpD;

	[CompilerGenerated]
	private bool QL0iNciZSXN;

	[CompilerGenerated]
	private List<(double, double)> AQ6iNT2bgkh = new List<(double, double)>();

	internal static object F0X6FGQVePiIOWVHTRYJ;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return WC9iNL0tXwb;
		}
		[CompilerGenerated]
		set
		{
			WC9iNL0tXwb = value;
		}
	}

	public string SubcategoryName
	{
		[CompilerGenerated]
		get
		{
			return cC8iNCrgWdm;
		}
		[CompilerGenerated]
		set
		{
			cC8iNCrgWdm = value;
		}
	}

	public string MaterialName
	{
		[CompilerGenerated]
		get
		{
			return mbjiNixrfdx;
		}
		[CompilerGenerated]
		set
		{
			mbjiNixrfdx = value;
		}
	}

	public FoundationSolidRole Role
	{
		[CompilerGenerated]
		get
		{
			return MgbiNey0KPe;
		}
		[CompilerGenerated]
		set
		{
			MgbiNey0KPe = value;
		}
	}

	public double MinX
	{
		[CompilerGenerated]
		get
		{
			return QY9iNlHkmW0;
		}
		[CompilerGenerated]
		set
		{
			QY9iNlHkmW0 = value;
		}
	}

	public double MinY
	{
		[CompilerGenerated]
		get
		{
			return Mx1iNMeig8E;
		}
		[CompilerGenerated]
		set
		{
			Mx1iNMeig8E = value;
		}
	}

	public double MinZ
	{
		[CompilerGenerated]
		get
		{
			return NGYiN981x9x;
		}
		[CompilerGenerated]
		set
		{
			NGYiN981x9x = value;
		}
	}

	public double MaxX
	{
		[CompilerGenerated]
		get
		{
			return MW3iNxMIDDF;
		}
		[CompilerGenerated]
		set
		{
			MW3iNxMIDDF = value;
		}
	}

	public double MaxY
	{
		[CompilerGenerated]
		get
		{
			return XgtiNmSdoSL;
		}
		[CompilerGenerated]
		set
		{
			XgtiNmSdoSL = value;
		}
	}

	public double MaxZ
	{
		[CompilerGenerated]
		get
		{
			return CY8iNjHcJr7;
		}
		[CompilerGenerated]
		set
		{
			CY8iNjHcJr7 = value;
		}
	}

	public double VolumeFt3
	{
		[CompilerGenerated]
		get
		{
			return oSdiNNpWVpD;
		}
		[CompilerGenerated]
		set
		{
			oSdiNNpWVpD = value;
		}
	}

	public double VolumeM3 => VolumeFt3 * 0.0283168466;

	public bool IsCircular
	{
		[CompilerGenerated]
		get
		{
			return QL0iNciZSXN;
		}
		[CompilerGenerated]
		set
		{
			QL0iNciZSXN = value;
		}
	}

	public List<(double X, double Y)> Outline
	{
		[CompilerGenerated]
		get
		{
			return AQ6iNT2bgkh;
		}
		[CompilerGenerated]
		set
		{
			AQ6iNT2bgkh = value;
		}
	}

	public double LengthMm => (MaxX - MinX).swCnd3aqcXu();

	public double WidthMm => (MaxY - MinY).swCnd3aqcXu();

	public double ThicknessMm => (MaxZ - MinZ).swCnd3aqcXu();

	public string RoleText => Role switch
	{
		FoundationSolidRole.LeanConcrete => "Bê tông lót", 
		FoundationSolidRole.PileCap => "Đài móng", 
		FoundationSolidRole.Pile => "Cọc / cột", 
		_ => "Khối khác", 
	};

	public string Display
	{
		get
		{
			string text = "";
			if (!string.IsNullOrWhiteSpace(SubcategoryName))
			{
				text = " | " + SubcategoryName;
			}
			else if (!string.IsNullOrWhiteSpace(MaterialName))
			{
				text = " | " + MaterialName;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}. {1} - {2:F0}x{3:F0}x{4:F0}{5}", Index + 1, RoleText, LengthMm, WidthMm, ThicknessMm, text);
		}
	}

	internal static bool yZcxLxQVli0KB0qlEY7P()
	{
		return F0X6FGQVePiIOWVHTRYJ == null;
	}
}

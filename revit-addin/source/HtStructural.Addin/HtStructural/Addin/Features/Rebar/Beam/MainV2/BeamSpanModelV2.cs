using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public class BeamSpanModelV2 : ObservableObject
{
	[CompilerGenerated]
	private int ENFnosyxmWS;

	[CompilerGenerated]
	private Element YQSnoHY5ha9;

	[CompilerGenerated]
	private XYZ hcunoUlx4Nh;

	[CompilerGenerated]
	private XYZ om6noLuj6HS;

	[CompilerGenerated]
	private string gxtnoCHpvyy = "";

	[CompilerGenerated]
	private double vq2noiFvRTk;

	[CompilerGenerated]
	private double IbjnoeOJBsJ;

	[CompilerGenerated]
	private double QJXnolTu86L;

	[CompilerGenerated]
	private double gqYnoM3mD0c;

	[CompilerGenerated]
	private double v6Ono9dtU6C;

	[CompilerGenerated]
	private double SD5noxRiCV9;

	[CompilerGenerated]
	private double pg8nomZaI34;

	[CompilerGenerated]
	private double z33nojHIWyC;

	[CompilerGenerated]
	private double CXcnoNFyKII;

	[CompilerGenerated]
	private double VA6noccfoAm;

	[CompilerGenerated]
	private double SFdnoT8D0qP;

	[CompilerGenerated]
	private double MRQno3A0a6h;

	[CompilerGenerated]
	private double A1bnoZY15sd;

	[CompilerGenerated]
	private List<Element> tKunoPr40fL = new List<Element>();

	[CompilerGenerated]
	private List<BeamSectionChangePointV2> H5RnoRY67Zy = new List<BeamSectionChangePointV2>();

	private static object fZK9P0hzP6uTGJnd9LZT;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return ENFnosyxmWS;
		}
		[CompilerGenerated]
		set
		{
			ENFnosyxmWS = value;
		}
	}

	public Element BeamElement
	{
		[CompilerGenerated]
		get
		{
			return YQSnoHY5ha9;
		}
		[CompilerGenerated]
		set
		{
			YQSnoHY5ha9 = value;
		}
	}

	public XYZ StartPoint
	{
		[CompilerGenerated]
		get
		{
			return hcunoUlx4Nh;
		}
		[CompilerGenerated]
		set
		{
			hcunoUlx4Nh = value;
		}
	}

	public XYZ EndPoint
	{
		[CompilerGenerated]
		get
		{
			return om6noLuj6HS;
		}
		[CompilerGenerated]
		set
		{
			om6noLuj6HS = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return gxtnoCHpvyy;
		}
		[CompilerGenerated]
		set
		{
			gxtnoCHpvyy = value;
		}
	}

	public double LeftSupportWidth
	{
		[CompilerGenerated]
		get
		{
			return vq2noiFvRTk;
		}
		[CompilerGenerated]
		set
		{
			vq2noiFvRTk = value;
		}
	}

	public double RightSupportWidth
	{
		[CompilerGenerated]
		get
		{
			return IbjnoeOJBsJ;
		}
		[CompilerGenerated]
		set
		{
			IbjnoeOJBsJ = value;
		}
	}

	public double LeftSupportHeight
	{
		[CompilerGenerated]
		get
		{
			return QJXnolTu86L;
		}
		[CompilerGenerated]
		set
		{
			QJXnolTu86L = value;
		}
	}

	public double RightSupportHeight
	{
		[CompilerGenerated]
		get
		{
			return gqYnoM3mD0c;
		}
		[CompilerGenerated]
		set
		{
			gqYnoM3mD0c = value;
		}
	}

	public double LeftSupportSectionWidth
	{
		[CompilerGenerated]
		get
		{
			return v6Ono9dtU6C;
		}
		[CompilerGenerated]
		set
		{
			v6Ono9dtU6C = value;
		}
	}

	public double RightSupportSectionWidth
	{
		[CompilerGenerated]
		get
		{
			return SD5noxRiCV9;
		}
		[CompilerGenerated]
		set
		{
			SD5noxRiCV9 = value;
		}
	}

	public double LeftSupportSectionHeight
	{
		[CompilerGenerated]
		get
		{
			return pg8nomZaI34;
		}
		[CompilerGenerated]
		set
		{
			pg8nomZaI34 = value;
		}
	}

	public double RightSupportSectionHeight
	{
		[CompilerGenerated]
		get
		{
			return z33nojHIWyC;
		}
		[CompilerGenerated]
		set
		{
			z33nojHIWyC = value;
		}
	}

	public double Width
	{
		[CompilerGenerated]
		get
		{
			return CXcnoNFyKII;
		}
		[CompilerGenerated]
		set
		{
			CXcnoNFyKII = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return VA6noccfoAm;
		}
		[CompilerGenerated]
		set
		{
			VA6noccfoAm = value;
		}
	}

	public double Length
	{
		[CompilerGenerated]
		get
		{
			return SFdnoT8D0qP;
		}
		[CompilerGenerated]
		set
		{
			SFdnoT8D0qP = value;
		}
	}

	public double DrawX
	{
		[CompilerGenerated]
		get
		{
			return MRQno3A0a6h;
		}
		[CompilerGenerated]
		set
		{
			MRQno3A0a6h = value;
		}
	}

	public double DrawWidth
	{
		[CompilerGenerated]
		get
		{
			return A1bnoZY15sd;
		}
		[CompilerGenerated]
		set
		{
			A1bnoZY15sd = value;
		}
	}

	public List<Element> AdditionalBeamElements
	{
		[CompilerGenerated]
		get
		{
			return tKunoPr40fL;
		}
		[CompilerGenerated]
		set
		{
			tKunoPr40fL = value;
		}
	}

	public List<BeamSectionChangePointV2> VirtualSupports
	{
		[CompilerGenerated]
		get
		{
			return H5RnoRY67Zy;
		}
		[CompilerGenerated]
		set
		{
			H5RnoRY67Zy = value;
		}
	}

	internal static bool NGRWhshzRJUSwTxoq0LL()
	{
		return fZK9P0hzP6uTGJnd9LZT == null;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public class WallOnBeamItem : ObservableObject
{
	private double vbM9vL6UUQX;

	private bool XSg9vCUa05S;

	private double BoW9vi9I5tp;

	private string l3X9veWlrGp;

	[CompilerGenerated]
	private string aIJ9vla46dP = Guid.NewGuid().ToString();

	[CompilerGenerated]
	private ElementId p1J9vMBSMmW;

	[CompilerGenerated]
	private string CiO9v9D6sfi;

	[CompilerGenerated]
	private double gCw9vxqg5Hy;

	[CompilerGenerated]
	private double PLW9vma7cnb;

	[CompilerGenerated]
	private double gRE9vjCy8LH;

	[CompilerGenerated]
	private string zf99vN4r7xB;

	[CompilerGenerated]
	private double SKK9vcOm0RU;

	[CompilerGenerated]
	private XYZ f6v9vTrih4d;

	[CompilerGenerated]
	private XYZ Xti9v34R3KF;

	[CompilerGenerated]
	private double wFS9vZ7nMaf;

	private double mOg9vPcgndR = 1.0;

	[CompilerGenerated]
	private double VKH9vR1QxCc;

	[CompilerGenerated]
	private List<Tuple<XYZ, XYZ>> JZW9vJlj571 = new List<Tuple<XYZ, XYZ>>();

	[CompilerGenerated]
	private ElementId lb49vDvCxVR = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId iZ89vbiEKa3 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId qiU9vvq64TC = ElementId.InvalidElementId;

	private static object f88ZQSQdbCpMs9LyI2YP;

	public string UniqueId
	{
		[CompilerGenerated]
		get
		{
			return aIJ9vla46dP;
		}
		[CompilerGenerated]
		set
		{
			aIJ9vla46dP = value;
		}
	}

	public ElementId WallIdInLink
	{
		[CompilerGenerated]
		get
		{
			return p1J9vMBSMmW;
		}
		[CompilerGenerated]
		set
		{
			p1J9vMBSMmW = value;
		}
	}

	public string WallTypeName
	{
		[CompilerGenerated]
		get
		{
			return CiO9v9D6sfi;
		}
		[CompilerGenerated]
		set
		{
			CiO9v9D6sfi = value;
		}
	}

	public double WallLength
	{
		[CompilerGenerated]
		get
		{
			return gCw9vxqg5Hy;
		}
		[CompilerGenerated]
		set
		{
			gCw9vxqg5Hy = value;
		}
	}

	public double WallHeight
	{
		[CompilerGenerated]
		get
		{
			return PLW9vma7cnb;
		}
		[CompilerGenerated]
		set
		{
			PLW9vma7cnb = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return gRE9vjCy8LH;
		}
		[CompilerGenerated]
		set
		{
			gRE9vjCy8LH = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return zf99vN4r7xB;
		}
		[CompilerGenerated]
		set
		{
			zf99vN4r7xB = value;
		}
	}

	public double LevelElevationFeet
	{
		[CompilerGenerated]
		get
		{
			return SKK9vcOm0RU;
		}
		[CompilerGenerated]
		set
		{
			SKK9vcOm0RU = value;
		}
	}

	public XYZ StartPoint
	{
		[CompilerGenerated]
		get
		{
			return f6v9vTrih4d;
		}
		[CompilerGenerated]
		set
		{
			f6v9vTrih4d = value;
		}
	}

	public XYZ EndPoint
	{
		[CompilerGenerated]
		get
		{
			return Xti9v34R3KF;
		}
		[CompilerGenerated]
		set
		{
			Xti9v34R3KF = value;
		}
	}

	public double AreaLoad
	{
		[CompilerGenerated]
		get
		{
			return wFS9vZ7nMaf;
		}
		[CompilerGenerated]
		set
		{
			wFS9vZ7nMaf = value;
		}
	}

	public double LineLoad
	{
		get
		{
			return vbM9vL6UUQX;
		}
		set
		{
			vbM9vL6UUQX = value;
			OnPropertyChanged("LineLoad");
		}
	}

	public double BaseLineLoad
	{
		[CompilerGenerated]
		get
		{
			return VKH9vR1QxCc;
		}
		[CompilerGenerated]
		set
		{
			VKH9vR1QxCc = value;
		}
	}

	public double DoorCoefficient
	{
		get
		{
			return mOg9vPcgndR;
		}
		set
		{
			mOg9vPcgndR = value;
			OnPropertyChanged("DoorCoefficient");
		}
	}

	public List<Tuple<XYZ, XYZ>> OpeningsBBox
	{
		[CompilerGenerated]
		get
		{
			return JZW9vJlj571;
		}
		[CompilerGenerated]
		set
		{
			JZW9vJlj571 = value;
		}
	}

	public ElementId NoneBeamAnalyticalId
	{
		[CompilerGenerated]
		get
		{
			return lb49vDvCxVR;
		}
		[CompilerGenerated]
		set
		{
			lb49vDvCxVR = value;
		}
	}

	public ElementId RealBeamAnalyticalId
	{
		[CompilerGenerated]
		get
		{
			return iZ89vbiEKa3;
		}
		[CompilerGenerated]
		set
		{
			iZ89vbiEKa3 = value;
		}
	}

	public ElementId HostBeamId
	{
		[CompilerGenerated]
		get
		{
			return qiU9vvq64TC;
		}
		[CompilerGenerated]
		set
		{
			qiU9vvq64TC = value;
		}
	}

	public string RealBeamName
	{
		get
		{
			return l3X9veWlrGp;
		}
		set
		{
			l3X9veWlrGp = value;
			OnPropertyChanged("RealBeamName");
		}
	}

	public double DistanceToRealBeam
	{
		get
		{
			return BoW9vi9I5tp;
		}
		set
		{
			BoW9vi9I5tp = value;
			OnPropertyChanged("DistanceToRealBeam");
		}
	}

	public bool IsRemapped
	{
		get
		{
			return XSg9vCUa05S;
		}
		set
		{
			XSg9vCUa05S = value;
			OnPropertyChanged("IsRemapped");
		}
	}

	internal static bool SB2KeAQdvDpEfPOUUjni()
	{
		return f88ZQSQdbCpMs9LyI2YP == null;
	}
}

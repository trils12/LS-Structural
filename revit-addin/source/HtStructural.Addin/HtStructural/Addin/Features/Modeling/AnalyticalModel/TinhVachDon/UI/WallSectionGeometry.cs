using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine.Ktv;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class WallSectionGeometry
{
	[CompilerGenerated]
	private WallSectionShapeType EceNxEJ5IU3;

	[CompilerGenerated]
	private double nFXNx4Ndkmk = 2800.0;

	[CompilerGenerated]
	private double kcNNxorJor3 = 2400.0;

	[CompilerGenerated]
	private double sVTNxkst0d1 = 300.0;

	[CompilerGenerated]
	private double fydNxA9W35K = 300.0;

	[CompilerGenerated]
	private double U4VNxFRZpsW = 300.0;

	[CompilerGenerated]
	private double V4mNxY2AhP2 = 300.0;

	[CompilerGenerated]
	private double PpHNxdlgtdg = 600.0;

	[CompilerGenerated]
	private double UChNxpYU21l = 600.0;

	[CompilerGenerated]
	private double r0WNxt0sar0 = 2000.0;

	[CompilerGenerated]
	private double ddXNxzcmVvV = 300.0;

	[CompilerGenerated]
	private double y67NmVlrXAk = 30.0;

	[CompilerGenerated]
	private double UknNmnoXSCv = 600.0;

	[CompilerGenerated]
	private double hbKNmsQJeaF = 25.0;

	[CompilerGenerated]
	private int AkVNmHtDJfW = 8;

	[CompilerGenerated]
	private double GeHNmUerI3T = 16.0;

	[CompilerGenerated]
	private double Q6XNmLH0YsU = 200.0;

	internal static object E7q2Ke6a2eiRZbTZcVkE;

	public WallSectionShapeType ShapeType
	{
		[CompilerGenerated]
		get
		{
			return EceNxEJ5IU3;
		}
		[CompilerGenerated]
		set
		{
			EceNxEJ5IU3 = value;
		}
	}

	public double Lx
	{
		[CompilerGenerated]
		get
		{
			return nFXNx4Ndkmk;
		}
		[CompilerGenerated]
		set
		{
			nFXNx4Ndkmk = value;
		}
	}

	public double Ly
	{
		[CompilerGenerated]
		get
		{
			return kcNNxorJor3;
		}
		[CompilerGenerated]
		set
		{
			kcNNxorJor3 = value;
		}
	}

	public double T1
	{
		[CompilerGenerated]
		get
		{
			return sVTNxkst0d1;
		}
		[CompilerGenerated]
		set
		{
			sVTNxkst0d1 = value;
		}
	}

	public double T2
	{
		[CompilerGenerated]
		get
		{
			return fydNxA9W35K;
		}
		[CompilerGenerated]
		set
		{
			fydNxA9W35K = value;
		}
	}

	public double T3
	{
		[CompilerGenerated]
		get
		{
			return U4VNxFRZpsW;
		}
		[CompilerGenerated]
		set
		{
			U4VNxFRZpsW = value;
		}
	}

	public double T4
	{
		[CompilerGenerated]
		get
		{
			return V4mNxY2AhP2;
		}
		[CompilerGenerated]
		set
		{
			V4mNxY2AhP2 = value;
		}
	}

	public double L1
	{
		[CompilerGenerated]
		get
		{
			return PpHNxdlgtdg;
		}
		[CompilerGenerated]
		set
		{
			PpHNxdlgtdg = value;
		}
	}

	public double L2
	{
		[CompilerGenerated]
		get
		{
			return UChNxpYU21l;
		}
		[CompilerGenerated]
		set
		{
			UChNxpYU21l = value;
		}
	}

	public double RectL
	{
		[CompilerGenerated]
		get
		{
			return r0WNxt0sar0;
		}
		[CompilerGenerated]
		set
		{
			r0WNxt0sar0 = value;
		}
	}

	public double RectT
	{
		[CompilerGenerated]
		get
		{
			return ddXNxzcmVvV;
		}
		[CompilerGenerated]
		set
		{
			ddXNxzcmVvV = value;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return y67NmVlrXAk;
		}
		[CompilerGenerated]
		set
		{
			y67NmVlrXAk = value;
		}
	}

	public double BoundaryLengthLb
	{
		[CompilerGenerated]
		get
		{
			return UknNmnoXSCv;
		}
		[CompilerGenerated]
		set
		{
			UknNmnoXSCv = value;
		}
	}

	public double DiameterGroupA
	{
		[CompilerGenerated]
		get
		{
			return hbKNmsQJeaF;
		}
		[CompilerGenerated]
		set
		{
			hbKNmsQJeaF = value;
		}
	}

	public int BarsPerBoundaryCorner
	{
		[CompilerGenerated]
		get
		{
			return AkVNmHtDJfW;
		}
		[CompilerGenerated]
		set
		{
			AkVNmHtDJfW = value;
		}
	}

	public double DiameterGroupB
	{
		[CompilerGenerated]
		get
		{
			return GeHNmUerI3T;
		}
		[CompilerGenerated]
		set
		{
			GeHNmUerI3T = value;
		}
	}

	public double SpacingGroupB
	{
		[CompilerGenerated]
		get
		{
			return Q6XNmLH0YsU;
		}
		[CompilerGenerated]
		set
		{
			Q6XNmLH0YsU = value;
		}
	}

	public double ClearDoorOpening => Lx - T1 - T2 - L1 - L2;

	internal static bool iOHWEZ6afPRwvyesho94()
	{
		return E7q2Ke6a2eiRZbTZcVkE == null;
	}
}

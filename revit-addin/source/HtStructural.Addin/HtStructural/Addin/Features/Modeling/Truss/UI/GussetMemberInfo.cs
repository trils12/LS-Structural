using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class GussetMemberInfo
{
	[CompilerGenerated]
	private int yRol3JbZGlq;

	[CompilerGenerated]
	private TrussMemberType yHhl3D0te1V;

	[CompilerGenerated]
	private string mirl3bGfNtW = string.Empty;

	[CompilerGenerated]
	private string hwhl3vr2kQa = string.Empty;

	[CompilerGenerated]
	private double Le8l3BLfaWt;

	[CompilerGenerated]
	private double LBnl3GJ7iwM;

	[CompilerGenerated]
	private double d11l3hu2HyU;

	[CompilerGenerated]
	private double O9fl3w2y2uV = 150.0;

	[CompilerGenerated]
	private double D5fl3QHbvbE;

	[CompilerGenerated]
	private double gD1l36OxCLJ;

	[CompilerGenerated]
	private GussetChordAttachment jLPl3ro1ZyC = GussetChordAttachment.FaceWeld;

	[CompilerGenerated]
	private Point aFMl3XIFZoI;

	[CompilerGenerated]
	private Point cNLl30fEMwy;

	[CompilerGenerated]
	private List<Point> r7Al32kbc7K = new List<Point>();

	private static object gAVM9TQBdcC1EYbZqkZl;

	public int MemberId
	{
		[CompilerGenerated]
		get
		{
			return yRol3JbZGlq;
		}
		[CompilerGenerated]
		set
		{
			yRol3JbZGlq = value;
		}
	}

	public TrussMemberType MemberType
	{
		[CompilerGenerated]
		get
		{
			return yHhl3D0te1V;
		}
		[CompilerGenerated]
		set
		{
			yHhl3D0te1V = value;
		}
	}

	public string ProfileName
	{
		[CompilerGenerated]
		get
		{
			return mirl3bGfNtW;
		}
		[CompilerGenerated]
		set
		{
			mirl3bGfNtW = value;
		}
	}

	public string ProfileCategory
	{
		[CompilerGenerated]
		get
		{
			return hwhl3vr2kQa;
		}
		[CompilerGenerated]
		set
		{
			hwhl3vr2kQa = value;
		}
	}

	public double ProfileHeight
	{
		[CompilerGenerated]
		get
		{
			return Le8l3BLfaWt;
		}
		[CompilerGenerated]
		set
		{
			Le8l3BLfaWt = value;
		}
	}

	public double ProfileWidth
	{
		[CompilerGenerated]
		get
		{
			return LBnl3GJ7iwM;
		}
		[CompilerGenerated]
		set
		{
			LBnl3GJ7iwM = value;
		}
	}

	public double AngleDeg
	{
		[CompilerGenerated]
		get
		{
			return d11l3hu2HyU;
		}
		[CompilerGenerated]
		set
		{
			d11l3hu2HyU = value;
		}
	}

	public double LapLengthMm
	{
		[CompilerGenerated]
		get
		{
			return O9fl3w2y2uV;
		}
		[CompilerGenerated]
		set
		{
			O9fl3w2y2uV = value;
		}
	}

	public double SetbackMm
	{
		[CompilerGenerated]
		get
		{
			return D5fl3QHbvbE;
		}
		[CompilerGenerated]
		set
		{
			D5fl3QHbvbE = value;
		}
	}

	public double WeldContactLengthMm
	{
		[CompilerGenerated]
		get
		{
			return gD1l36OxCLJ;
		}
		[CompilerGenerated]
		set
		{
			gD1l36OxCLJ = value;
		}
	}

	public GussetChordAttachment ResolvedAttachment
	{
		[CompilerGenerated]
		get
		{
			return jLPl3ro1ZyC;
		}
		[CompilerGenerated]
		set
		{
			jLPl3ro1ZyC = value;
		}
	}

	public Point StartPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return aFMl3XIFZoI;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			aFMl3XIFZoI = value;
		}
	}

	public Point EndPoint
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return cNLl30fEMwy;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			cNLl30fEMwy = value;
		}
	}

	public List<Point> CornerPoints
	{
		[CompilerGenerated]
		get
		{
			return r7Al32kbc7K;
		}
		[CompilerGenerated]
		set
		{
			r7Al32kbc7K = value;
		}
	}

	internal static bool hLkrOLQBpYM9Z7yT1pT0()
	{
		return gAVM9TQBdcC1EYbZqkZl == null;
	}
}

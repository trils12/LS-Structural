using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal sealed class PartEditRequest
{
	[CompilerGenerated]
	private string? IqMMGq2ZBi9;

	[CompilerGenerated]
	private string? F0JMGgfEQsD;

	[CompilerGenerated]
	private string? XGXMGa23OI8;

	[CompilerGenerated]
	private string? pGHMGKiLxJc;

	[CompilerGenerated]
	private double? UcmMGE5AI7y;

	[CompilerGenerated]
	private double? MmLMG4HG6Qu;

	[CompilerGenerated]
	private double? Qp5MGoIYGDJ;

	[CompilerGenerated]
	private double? RRFMGkUnNCT;

	[CompilerGenerated]
	private double? J04MGA0W7kV;

	[CompilerGenerated]
	private double? FKxMGFIC11w;

	[CompilerGenerated]
	private HtSectionAnchor? tJAMGYjBTjq;

	[CompilerGenerated]
	private double? Ng0MGd1uDPK;

	[CompilerGenerated]
	private double? GVEMGpUAGI3;

	[CompilerGenerated]
	private double? S6JMGtKPF5Z;

	[CompilerGenerated]
	private double? lxeMGzGaKtS;

	[CompilerGenerated]
	private double? LPmMhVVdyCb;

	[CompilerGenerated]
	private double? kamMhn3WCHB;

	private static object? mK72igQ5yxZDes7TUgO6;

	public string? Role
	{
		[CompilerGenerated]
		get
		{
			return IqMMGq2ZBi9;
		}
		[CompilerGenerated]
		set
		{
			IqMMGq2ZBi9 = value;
		}
	}

	public string? Mark
	{
		[CompilerGenerated]
		get
		{
			return F0JMGgfEQsD;
		}
		[CompilerGenerated]
		set
		{
			F0JMGgfEQsD = value;
		}
	}

	public string? Material
	{
		[CompilerGenerated]
		get
		{
			return XGXMGa23OI8;
		}
		[CompilerGenerated]
		set
		{
			XGXMGa23OI8 = value;
		}
	}

	public string? ProfileName
	{
		[CompilerGenerated]
		get
		{
			return pGHMGKiLxJc;
		}
		[CompilerGenerated]
		set
		{
			pGHMGKiLxJc = value;
		}
	}

	public double? DepthStart
	{
		[CompilerGenerated]
		get
		{
			return UcmMGE5AI7y;
		}
		[CompilerGenerated]
		set
		{
			UcmMGE5AI7y = value;
		}
	}

	public double? DepthEnd
	{
		[CompilerGenerated]
		get
		{
			return MmLMG4HG6Qu;
		}
		[CompilerGenerated]
		set
		{
			MmLMG4HG6Qu = value;
		}
	}

	public double? FlangeWidth
	{
		[CompilerGenerated]
		get
		{
			return Qp5MGoIYGDJ;
		}
		[CompilerGenerated]
		set
		{
			Qp5MGoIYGDJ = value;
		}
	}

	public double? WebThickness
	{
		[CompilerGenerated]
		get
		{
			return RRFMGkUnNCT;
		}
		[CompilerGenerated]
		set
		{
			RRFMGkUnNCT = value;
		}
	}

	public double? FlangeThickness
	{
		[CompilerGenerated]
		get
		{
			return J04MGA0W7kV;
		}
		[CompilerGenerated]
		set
		{
			J04MGA0W7kV = value;
		}
	}

	public double? RotationDegrees
	{
		[CompilerGenerated]
		get
		{
			return FKxMGFIC11w;
		}
		[CompilerGenerated]
		set
		{
			FKxMGFIC11w = value;
		}
	}

	public HtSectionAnchor? Anchor
	{
		[CompilerGenerated]
		get
		{
			return tJAMGYjBTjq;
		}
		[CompilerGenerated]
		set
		{
			tJAMGYjBTjq = value;
		}
	}

	public double? StartX
	{
		[CompilerGenerated]
		get
		{
			return Ng0MGd1uDPK;
		}
		[CompilerGenerated]
		set
		{
			Ng0MGd1uDPK = value;
		}
	}

	public double? StartY
	{
		[CompilerGenerated]
		get
		{
			return GVEMGpUAGI3;
		}
		[CompilerGenerated]
		set
		{
			GVEMGpUAGI3 = value;
		}
	}

	public double? StartZ
	{
		[CompilerGenerated]
		get
		{
			return S6JMGtKPF5Z;
		}
		[CompilerGenerated]
		set
		{
			S6JMGtKPF5Z = value;
		}
	}

	public double? EndX
	{
		[CompilerGenerated]
		get
		{
			return lxeMGzGaKtS;
		}
		[CompilerGenerated]
		set
		{
			lxeMGzGaKtS = value;
		}
	}

	public double? EndY
	{
		[CompilerGenerated]
		get
		{
			return LPmMhVVdyCb;
		}
		[CompilerGenerated]
		set
		{
			LPmMhVVdyCb = value;
		}
	}

	public double? EndZ
	{
		[CompilerGenerated]
		get
		{
			return kamMhn3WCHB;
		}
		[CompilerGenerated]
		set
		{
			kamMhn3WCHB = value;
		}
	}

	public bool IsEmpty
	{
		get
		{
			if (Role != null || Mark != null || Material != null || ProfileName != null || DepthStart.HasValue || DepthEnd.HasValue || FlangeWidth.HasValue || WebThickness.HasValue || FlangeThickness.HasValue || RotationDegrees.HasValue || Anchor.HasValue || StartX.HasValue || StartY.HasValue || StartZ.HasValue || EndX.HasValue || EndY.HasValue)
			{
				return false;
			}
			return !EndZ.HasValue;
		}
	}

	internal static bool DbBtCCQ5SOFrGm7oxN0q()
	{
		return mK72igQ5yxZDes7TUgO6 == null;
	}
}

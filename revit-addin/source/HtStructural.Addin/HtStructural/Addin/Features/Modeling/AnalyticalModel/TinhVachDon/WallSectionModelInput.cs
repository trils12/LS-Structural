using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon;

public class WallSectionModelInput
{
	[CompilerGenerated]
	private List<ISectionRegion> TSRNU2b2hox = new List<ISectionRegion>();

	[CompilerGenerated]
	private List<SectionBar> D9SNUfnkXPt = new List<SectionBar>();

	[CompilerGenerated]
	private double? lTCNUIU0jgs;

	[CompilerGenerated]
	private double? iMeNUysh4e8;

	[CompilerGenerated]
	private bool PBGNUS6B7C8 = true;

	[CompilerGenerated]
	private bool QuYNUWytCTY;

	[CompilerGenerated]
	private ConcreteMaterial MinNU849wo4;

	[CompilerGenerated]
	private WallSteelMaterial zAINU5cmGIN;

	private static object cEoRg36OKBgmYN9og79G;

	public List<ISectionRegion> Regions
	{
		[CompilerGenerated]
		get
		{
			return TSRNU2b2hox;
		}
		[CompilerGenerated]
		set
		{
			TSRNU2b2hox = value;
		}
	}

	public List<SectionBar> Bars
	{
		[CompilerGenerated]
		get
		{
			return D9SNUfnkXPt;
		}
		[CompilerGenerated]
		set
		{
			D9SNUfnkXPt = value;
		}
	}

	public double? MeshDx
	{
		[CompilerGenerated]
		get
		{
			return lTCNUIU0jgs;
		}
		[CompilerGenerated]
		set
		{
			lTCNUIU0jgs = value;
		}
	}

	public double? MeshDy
	{
		[CompilerGenerated]
		get
		{
			return iMeNUysh4e8;
		}
		[CompilerGenerated]
		set
		{
			iMeNUysh4e8 = value;
		}
	}

	public bool DedupeOverlap
	{
		[CompilerGenerated]
		get
		{
			return PBGNUS6B7C8;
		}
		[CompilerGenerated]
		set
		{
			PBGNUS6B7C8 = value;
		}
	}

	public bool UseGauss2x2
	{
		[CompilerGenerated]
		get
		{
			return QuYNUWytCTY;
		}
		[CompilerGenerated]
		set
		{
			QuYNUWytCTY = value;
		}
	}

	public ConcreteMaterial Concrete
	{
		[CompilerGenerated]
		get
		{
			return MinNU849wo4;
		}
		[CompilerGenerated]
		set
		{
			MinNU849wo4 = value;
		}
	}

	public WallSteelMaterial Steel
	{
		[CompilerGenerated]
		get
		{
			return zAINU5cmGIN;
		}
		[CompilerGenerated]
		set
		{
			zAINU5cmGIN = value;
		}
	}

	internal static bool gjTDKq6OEIZeppvDPU8P()
	{
		return cEoRg36OKBgmYN9og79G == null;
	}
}

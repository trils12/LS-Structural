using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Dimension;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class BeamDimInfo
{
	[CompilerGenerated]
	private readonly BeamElement qBjlaqSqFxn;

	[CompilerGenerated]
	private readonly DimMeasureMode RJulagiwyPH;

	[CompilerGenerated]
	private readonly string? PZwlaa25kld;

	[CompilerGenerated]
	private readonly double R59laKGXb3i;

	[CompilerGenerated]
	private readonly DraftPoint sPtlaEV2Ify;

	[CompilerGenerated]
	private readonly DraftPoint H7ula4FHXc9;

	[CompilerGenerated]
	private readonly DraftSegment Lc2laoCL7S2;

	[CompilerGenerated]
	private readonly string? Innlakvmgbm;

	[CompilerGenerated]
	private readonly double U0glaAADNLK;

	[CompilerGenerated]
	private readonly DraftPoint wfZlaFNArdG;

	[CompilerGenerated]
	private readonly DraftPoint xOHlaYQDP0a;

	[CompilerGenerated]
	private readonly DraftSegment aWZladFCu9Q;

	[CompilerGenerated]
	private readonly DraftVector2 pr3lapH3Wqs;

	[CompilerGenerated]
	private readonly DraftPoint haIlatn6J02;

	internal static object? roSaxRQ0GMpQoV1da9Dh;

	public BeamElement TargetBeam
	{
		[CompilerGenerated]
		get
		{
			return qBjlaqSqFxn;
		}
	}

	public DimMeasureMode MeasureMode
	{
		[CompilerGenerated]
		get
		{
			return RJulagiwyPH;
		}
	}

	public string? Ref1Name
	{
		[CompilerGenerated]
		get
		{
			return PZwlaa25kld;
		}
	}

	public double Ref1DistanceMm
	{
		[CompilerGenerated]
		get
		{
			return R59laKGXb3i;
		}
	}

	public DraftPoint Ref1Start
	{
		[CompilerGenerated]
		get
		{
			return sPtlaEV2Ify;
		}
	}

	public DraftPoint Ref1End
	{
		[CompilerGenerated]
		get
		{
			return H7ula4FHXc9;
		}
	}

	public DraftSegment Witness1
	{
		[CompilerGenerated]
		get
		{
			return Lc2laoCL7S2;
		}
	}

	public string? Ref2Name
	{
		[CompilerGenerated]
		get
		{
			return Innlakvmgbm;
		}
	}

	public double Ref2DistanceMm
	{
		[CompilerGenerated]
		get
		{
			return U0glaAADNLK;
		}
	}

	public DraftPoint Ref2Start
	{
		[CompilerGenerated]
		get
		{
			return wfZlaFNArdG;
		}
	}

	public DraftPoint Ref2End
	{
		[CompilerGenerated]
		get
		{
			return xOHlaYQDP0a;
		}
	}

	public DraftSegment Witness2
	{
		[CompilerGenerated]
		get
		{
			return aWZladFCu9Q;
		}
	}

	public DraftVector2 Normal
	{
		[CompilerGenerated]
		get
		{
			return pr3lapH3Wqs;
		}
	}

	public DraftPoint BeamMid
	{
		[CompilerGenerated]
		get
		{
			return haIlatn6J02;
		}
	}

	public bool HasRef1
	{
		get
		{
			if (!string.IsNullOrEmpty(Ref1Name))
			{
				return Ref1DistanceMm > 0.0;
			}
			return false;
		}
	}

	public bool HasRef2
	{
		get
		{
			if (!string.IsNullOrEmpty(Ref2Name))
			{
				return Ref2DistanceMm > 0.0;
			}
			return false;
		}
	}

	public BeamDimInfo(BeamElement targetBeam, DimMeasureMode dimMeasureMode_1, string? string_1, double double_2, DraftPoint draftPoint_5, DraftPoint draftPoint_6, string? string_2, double double_3, DraftPoint draftPoint_7, DraftPoint draftPoint_8, DraftVector2 draftVector2_1, DraftPoint draftPoint_9)
	{
		qBjlaqSqFxn = targetBeam;
		RJulagiwyPH = dimMeasureMode_1;
		PZwlaa25kld = string_1;
		R59laKGXb3i = double_2;
		sPtlaEV2Ify = draftPoint_5;
		H7ula4FHXc9 = draftPoint_6;
		Lc2laoCL7S2 = new DraftSegment(draftPoint_5, draftPoint_6);
		Innlakvmgbm = string_2;
		U0glaAADNLK = double_3;
		wfZlaFNArdG = draftPoint_7;
		xOHlaYQDP0a = draftPoint_8;
		aWZladFCu9Q = new DraftSegment(draftPoint_7, draftPoint_8);
		pr3lapH3Wqs = draftVector2_1;
		haIlatn6J02 = draftPoint_9;
	}

	internal static bool hcqfyPQ0hbfAKDSWtHIp()
	{
		return roSaxRQ0GMpQoV1da9Dh == null;
	}
}

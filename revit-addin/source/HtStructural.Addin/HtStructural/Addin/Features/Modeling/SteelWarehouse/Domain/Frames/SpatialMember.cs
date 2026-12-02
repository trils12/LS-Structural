using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Systems;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class SpatialMember
{
	[CompilerGenerated]
	private readonly string hlnMWiiWoRs;

	[CompilerGenerated]
	private readonly string xTPMWeMhpSJ;

	[CompilerGenerated]
	private readonly WarehouseSystemKind fshMWlT9usn;

	[CompilerGenerated]
	private readonly FrameMemberRole MKgMWMsOaO4;

	[CompilerGenerated]
	private readonly FramePoint3 jRqMW9Bp60s;

	[CompilerGenerated]
	private readonly FramePoint3 icMMWxey1vS;

	[CompilerGenerated]
	private readonly SectionDefinition L54MWm5JrYI;

	[CompilerGenerated]
	private readonly double O22MWjtdG7d;

	[CompilerGenerated]
	private readonly bool FCFMWNFfItb;

	internal static object eITZDRQ7y5JWv884nwbA;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return hlnMWiiWoRs;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return xTPMWeMhpSJ;
		}
	}

	public WarehouseSystemKind System
	{
		[CompilerGenerated]
		get
		{
			return fshMWlT9usn;
		}
	}

	public FrameMemberRole Role
	{
		[CompilerGenerated]
		get
		{
			return MKgMWMsOaO4;
		}
	}

	public FramePoint3 Start
	{
		[CompilerGenerated]
		get
		{
			return jRqMW9Bp60s;
		}
	}

	public FramePoint3 End
	{
		[CompilerGenerated]
		get
		{
			return icMMWxey1vS;
		}
	}

	public SectionDefinition Section
	{
		[CompilerGenerated]
		get
		{
			return L54MWm5JrYI;
		}
	}

	public double RotationDegrees
	{
		[CompilerGenerated]
		get
		{
			return O22MWjtdG7d;
		}
	}

	public bool MirrorSection
	{
		[CompilerGenerated]
		get
		{
			return FCFMWNFfItb;
		}
	}

	public double LengthMm => Start.NFBMucYA1gb(End);

	public SpatialMember(string string_2, string string_3, WarehouseSystemKind warehouseSystemKind_1, FrameMemberRole frameMemberRole_1, FramePoint3 framePoint3_2, FramePoint3 framePoint3_3, SectionDefinition sectionDefinition_1, double double_1 = 0.0, bool bool_1 = false)
	{
		hlnMWiiWoRs = dutMWCFSsLB(string_2, "id");
		xTPMWeMhpSJ = dutMWCFSsLB(string_3, "mark");
		fshMWlT9usn = warehouseSystemKind_1;
		MKgMWMsOaO4 = frameMemberRole_1;
		jRqMW9Bp60s = framePoint3_2;
		icMMWxey1vS = framePoint3_3;
		L54MWm5JrYI = sectionDefinition_1 ?? throw new ArgumentNullException("section");
		O22MWjtdG7d = double_1;
		FCFMWNFfItb = bool_1;
		if (!(framePoint3_2.NFBMucYA1gb(framePoint3_3) > 0.001))
		{
			throw new ArgumentException("Spatial member phai co chieu dai lon hon khong.", "end");
		}
	}

	private static string dutMWCFSsLB(string string_2, string string_3)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			throw new ArgumentException("Gia tri khong duoc rong.", string_3);
		}
		return string_2.Trim();
	}

	internal static bool NBKLa8Q7SNyivByUoYEk()
	{
		return eITZDRQ7y5JWv884nwbA == null;
	}
}

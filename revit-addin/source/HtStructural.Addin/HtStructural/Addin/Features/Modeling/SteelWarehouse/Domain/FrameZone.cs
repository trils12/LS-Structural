using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal sealed class FrameZone
{
	[CompilerGenerated]
	private readonly FrameZoneId uhbM519s1tv;

	[CompilerGenerated]
	private readonly string PtxM57Eytc1;

	[CompilerGenerated]
	private readonly FrameTypeId dJSM5OU3rXE;

	[CompilerGenerated]
	private readonly double F7aM5q7gpu9;

	[CompilerGenerated]
	private readonly double PnUM5g64pgB;

	[CompilerGenerated]
	private readonly double kjnM5aKskk5;

	internal static object nG8289QqmqWXFZjE3RFe;

	public FrameZoneId Id
	{
		[CompilerGenerated]
		get
		{
			return uhbM519s1tv;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return PtxM57Eytc1;
		}
	}

	public FrameTypeId FrameTypeId
	{
		[CompilerGenerated]
		get
		{
			return dJSM5OU3rXE;
		}
	}

	public double StartStationMm
	{
		[CompilerGenerated]
		get
		{
			return F7aM5q7gpu9;
		}
	}

	public double EndStationMm
	{
		[CompilerGenerated]
		get
		{
			return PnUM5g64pgB;
		}
	}

	public double FrameSpacingMm
	{
		[CompilerGenerated]
		get
		{
			return kjnM5aKskk5;
		}
	}

	public FrameZone(FrameZoneId frameZoneId_1, string string_1, FrameTypeId frameTypeId_1, double double_3, double double_4, double double_5)
	{
		GeometryTolerance.eLxM5zHxem3(double_3, "startStationMm");
		GeometryTolerance.eLxM5zHxem3(double_4, "endStationMm");
		GeometryTolerance.eLxM5zHxem3(double_5, "frameSpacingMm");
		uhbM519s1tv = frameZoneId_1;
		if (string.IsNullOrWhiteSpace(string_1))
		{
			throw new ArgumentException("Ten vung khung khong duoc rong.", "name");
		}
		PtxM57Eytc1 = string_1.Trim();
		dJSM5OU3rXE = frameTypeId_1;
		F7aM5q7gpu9 = double_3;
		PnUM5g64pgB = double_4;
		kjnM5aKskk5 = double_5;
	}

	internal static bool pTLWMtQqjKRdTC2utLJS()
	{
		return nG8289QqmqWXFZjE3RFe == null;
	}
}

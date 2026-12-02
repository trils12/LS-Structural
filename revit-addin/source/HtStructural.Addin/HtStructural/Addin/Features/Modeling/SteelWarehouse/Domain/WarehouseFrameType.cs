using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal sealed class WarehouseFrameType
{
	[CompilerGenerated]
	private readonly FrameTypeId oN5M5Xu5oqH;

	[CompilerGenerated]
	private readonly string cm6M50RJwwt;

	[CompilerGenerated]
	private readonly FramePresetType HviM52J74gh;

	[CompilerGenerated]
	private readonly FrameTopology ePrM5fGeZyt;

	private static object HBaiqHQqifK7oQvSIU9L;

	public FrameTypeId Id
	{
		[CompilerGenerated]
		get
		{
			return oN5M5Xu5oqH;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return cm6M50RJwwt;
		}
	}

	public FramePresetType Preset
	{
		[CompilerGenerated]
		get
		{
			return HviM52J74gh;
		}
	}

	public FrameTopology Topology
	{
		[CompilerGenerated]
		get
		{
			return ePrM5fGeZyt;
		}
	}

	public WarehouseFrameType(FrameTypeId frameTypeId_1, string string_1, FramePresetType framePresetType_1, FrameTopology frameTopology_1)
	{
		oN5M5Xu5oqH = frameTypeId_1;
		if (string.IsNullOrWhiteSpace(string_1))
		{
			throw new ArgumentException("Ten loai khung khong duoc rong.", "name");
		}
		cm6M50RJwwt = string_1.Trim();
		HviM52J74gh = framePresetType_1;
		ePrM5fGeZyt = frameTopology_1 ?? throw new ArgumentNullException("topology");
	}

	internal static bool kmmeGYQqejQF26hVT8Gk()
	{
		return HBaiqHQqifK7oQvSIU9L == null;
	}
}

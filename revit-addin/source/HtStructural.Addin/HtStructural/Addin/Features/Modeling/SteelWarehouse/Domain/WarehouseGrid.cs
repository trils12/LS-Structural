using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal sealed class WarehouseGrid
{
	[CompilerGenerated]
	private readonly WarehouseGridId mKvM5GNdLGw;

	[CompilerGenerated]
	private readonly string RC3M5h5mW7a;

	[CompilerGenerated]
	private readonly WarehouseGridDirection tCMM5wa5K3g;

	[CompilerGenerated]
	private readonly double bQ9M5Qkhy0a;

	internal static object WYVhdCQqU4hocN4ewDYA;

	public WarehouseGridId Id
	{
		[CompilerGenerated]
		get
		{
			return mKvM5GNdLGw;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return RC3M5h5mW7a;
		}
	}

	public WarehouseGridDirection Direction
	{
		[CompilerGenerated]
		get
		{
			return tCMM5wa5K3g;
		}
	}

	public double OffsetMm
	{
		[CompilerGenerated]
		get
		{
			return bQ9M5Qkhy0a;
		}
	}

	public WarehouseGrid(WarehouseGridId c5UF2AM5jZ4P2PFZqss6_1, string string_1, WarehouseGridDirection warehouseGridDirection_1, double double_1)
	{
		mKvM5GNdLGw = c5UF2AM5jZ4P2PFZqss6_1;
		if (string.IsNullOrWhiteSpace(string_1))
		{
			throw new ArgumentException("Ten truc khong duoc rong.", "name");
		}
		RC3M5h5mW7a = string_1.Trim();
		GeometryTolerance.eLxM5zHxem3(double_1, "offsetMm");
		tCMM5wa5K3g = warehouseGridDirection_1;
		bQ9M5Qkhy0a = double_1;
	}

	internal static bool JNuyfgQqLFHT1eghTST9()
	{
		return WYVhdCQqU4hocN4ewDYA == null;
	}
}

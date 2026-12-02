using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal sealed class WarehouseLevel
{
	[CompilerGenerated]
	private readonly WarehouseLevelId QntM5Jjetoj;

	[CompilerGenerated]
	private readonly string eXEM5Da6Igr;

	[CompilerGenerated]
	private readonly double rCgM5bP0uC9;

	private static object vJN9mKQqnnwn4660FQTN;

	public WarehouseLevelId Id
	{
		[CompilerGenerated]
		get
		{
			return QntM5Jjetoj;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return eXEM5Da6Igr;
		}
	}

	public double ElevationMm
	{
		[CompilerGenerated]
		get
		{
			return rCgM5bP0uC9;
		}
	}

	public WarehouseLevel(WarehouseLevelId warehouseLevelId_1, string string_1, double double_1)
	{
		QntM5Jjetoj = warehouseLevelId_1;
		eXEM5Da6Igr = I0SM5RJ8NWt(string_1, "name");
		GeometryTolerance.eLxM5zHxem3(double_1, "elevationMm");
		rCgM5bP0uC9 = double_1;
	}

	private static string I0SM5RJ8NWt(string string_1, string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_1))
		{
			throw new ArgumentException("Ten khong duoc rong.", string_2);
		}
		return string_1.Trim();
	}

	internal static bool A0AnJcQqsA9hQxM9ZZt3()
	{
		return vJN9mKQqnnwn4660FQTN == null;
	}
}

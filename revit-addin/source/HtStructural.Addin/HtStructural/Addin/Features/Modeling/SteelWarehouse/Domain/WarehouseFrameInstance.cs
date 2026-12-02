using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal sealed class WarehouseFrameInstance
{
	[CompilerGenerated]
	private readonly FrameInstanceId zkTM5SmjTYh;

	[CompilerGenerated]
	private readonly FrameTypeId IMqM5W6Mmff;

	[CompilerGenerated]
	private readonly double RxXM58uRE5w;

	internal static object s5cBdyQqMBZ8LAfLpGA0;

	public FrameInstanceId Id
	{
		[CompilerGenerated]
		get
		{
			return zkTM5SmjTYh;
		}
	}

	public FrameTypeId FrameTypeId
	{
		[CompilerGenerated]
		get
		{
			return IMqM5W6Mmff;
		}
	}

	public double StationMm
	{
		[CompilerGenerated]
		get
		{
			return RxXM58uRE5w;
		}
	}

	public WarehouseFrameInstance(FrameInstanceId frameInstanceId_1, FrameTypeId frameTypeId_1, double double_1)
	{
		zkTM5SmjTYh = frameInstanceId_1;
		IMqM5W6Mmff = frameTypeId_1;
		GeometryTolerance.eLxM5zHxem3(double_1, "stationMm");
		RxXM58uRE5w = double_1;
	}

	internal static bool rW5BG0Qq9nTtKk71AIZ1()
	{
		return s5cBdyQqMBZ8LAfLpGA0 == null;
	}
}

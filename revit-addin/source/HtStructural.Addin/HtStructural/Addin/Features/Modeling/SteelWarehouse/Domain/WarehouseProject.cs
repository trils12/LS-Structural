using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal sealed class WarehouseProject
{
	[CompilerGenerated]
	private readonly WarehouseProjectId FhbM54kIaff;

	[CompilerGenerated]
	private readonly string s9BM5o80Fgr;

	[CompilerGenerated]
	private readonly IReadOnlyList<WarehouseLevel> uA0M5k7LdfT;

	[CompilerGenerated]
	private readonly IReadOnlyList<WarehouseGrid> l9NM5AbwvCp;

	[CompilerGenerated]
	private readonly IReadOnlyList<SectionDefinition> cK6M5F9Fm32;

	[CompilerGenerated]
	private readonly IReadOnlyList<WarehouseFrameType> umHM5YU3dv2;

	[CompilerGenerated]
	private readonly IReadOnlyList<WarehouseFrameInstance> m90M5dtLihB;

	[CompilerGenerated]
	private readonly IReadOnlyList<FrameZone> mNAM5pNHgMw;

	public WarehouseProjectId Id
	{
		[CompilerGenerated]
		get
		{
			return FhbM54kIaff;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return s9BM5o80Fgr;
		}
	}

	public IReadOnlyList<WarehouseLevel> Levels
	{
		[CompilerGenerated]
		get
		{
			return uA0M5k7LdfT;
		}
	}

	public IReadOnlyList<WarehouseGrid> Grids
	{
		[CompilerGenerated]
		get
		{
			return l9NM5AbwvCp;
		}
	}

	public IReadOnlyList<SectionDefinition> Sections
	{
		[CompilerGenerated]
		get
		{
			return cK6M5F9Fm32;
		}
	}

	public IReadOnlyList<WarehouseFrameType> FrameTypes
	{
		[CompilerGenerated]
		get
		{
			return umHM5YU3dv2;
		}
	}

	public IReadOnlyList<WarehouseFrameInstance> FrameInstances
	{
		[CompilerGenerated]
		get
		{
			return m90M5dtLihB;
		}
	}

	public IReadOnlyList<FrameZone> Zones
	{
		[CompilerGenerated]
		get
		{
			return mNAM5pNHgMw;
		}
	}

	public WarehouseProject(WarehouseProjectId warehouseProjectId_1, string string_1, IEnumerable<WarehouseLevel> ienumerable_0, IEnumerable<WarehouseGrid> ienumerable_1, IEnumerable<SectionDefinition> ienumerable_2, IEnumerable<WarehouseFrameType> ienumerable_3, IEnumerable<WarehouseFrameInstance> ienumerable_4, IEnumerable<FrameZone> ienumerable_5)
	{
		FhbM54kIaff = warehouseProjectId_1;
		if (string.IsNullOrWhiteSpace(string_1))
		{
			throw new ArgumentException("Ten du an khong duoc rong.", "name");
		}
		s9BM5o80Fgr = string_1.Trim();
		uA0M5k7LdfT = Copy(ienumerable_0, "levels");
		l9NM5AbwvCp = Copy(ienumerable_1, "grids");
		cK6M5F9Fm32 = Copy(ienumerable_2, "sections");
		umHM5YU3dv2 = Copy(ienumerable_3, "frameTypes");
		m90M5dtLihB = Copy(ienumerable_4, "frameInstances");
		mNAM5pNHgMw = Copy(ienumerable_5, "zones");
	}

	private static IReadOnlyList<T> Copy<T>(IEnumerable<T> values, string parameterName)
	{
		if (values == null)
		{
			throw new ArgumentNullException(parameterName);
		}
		return new ReadOnlyCollection<T>(values.ToList());
	}
}

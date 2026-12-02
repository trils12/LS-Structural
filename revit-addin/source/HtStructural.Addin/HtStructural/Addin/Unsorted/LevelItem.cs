using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Unsorted;

public sealed class LevelItem
{
	[CompilerGenerated]
	private readonly Level hE2n3HOQnjt;

	[CompilerGenerated]
	private readonly ElementId aA3n3UuY0f8;

	[CompilerGenerated]
	private readonly string MEfn3LGYyMl;

	[CompilerGenerated]
	private readonly double IxDn3Cv6jvT;

	internal static object j66398hEn29v7AyXZS57;

	public Level Level
	{
		[CompilerGenerated]
		get
		{
			return hE2n3HOQnjt;
		}
	}

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return aA3n3UuY0f8;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return MEfn3LGYyMl;
		}
	}

	public double Elevation
	{
		[CompilerGenerated]
		get
		{
			return IxDn3Cv6jvT;
		}
	}

	public LevelItem(Level level_1)
	{
		if (level_1 == null)
		{
			throw new ArgumentNullException("level");
		}
		hE2n3HOQnjt = level_1;
		aA3n3UuY0f8 = level_1.Id;
		MEfn3LGYyMl = level_1.Name ?? "Unnamed Level";
		IxDn3Cv6jvT = level_1.Elevation;
	}

	public override string ToString()
	{
		return Name;
	}

	internal static bool OlEEVShEs9xyLD9WI2Vc()
	{
		return j66398hEn29v7AyXZS57 == null;
	}
}

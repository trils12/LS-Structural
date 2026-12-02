using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairSolidModel
{
	[CompilerGenerated]
	private readonly List<StairPart> iVWe4ORra33 = new List<StairPart>();

	[CompilerGenerated]
	private readonly List<StairJoint> JS7e4qTDeHY = new List<StairJoint>();

	[CompilerGenerated]
	private readonly List<string> Duqe4gW1f0x = new List<string>();

	[CompilerGenerated]
	private readonly List<double> Pble4aiIEA2 = new List<double>();

	[CompilerGenerated]
	private readonly List<double> rqme4KdwHUH = new List<double>();

	[CompilerGenerated]
	private readonly List<double[]> Tere4EPpTZ7 = new List<double[]>();

	[CompilerGenerated]
	private readonly List<double[]> Lt5e44VhCxv = new List<double[]>();

	private static object h7I54nQPJ2c1paRbX9A9;

	public List<StairPart> Parts
	{
		[CompilerGenerated]
		get
		{
			return iVWe4ORra33;
		}
	}

	public List<StairJoint> Joints
	{
		[CompilerGenerated]
		get
		{
			return JS7e4qTDeHY;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return Duqe4gW1f0x;
		}
	}

	public List<double> GridX
	{
		[CompilerGenerated]
		get
		{
			return Pble4aiIEA2;
		}
	}

	public List<double> GridY
	{
		[CompilerGenerated]
		get
		{
			return rqme4KdwHUH;
		}
	}

	public List<double[]> WallRects
	{
		[CompilerGenerated]
		get
		{
			return Tere4EPpTZ7;
		}
	}

	public List<double[]> SlabBoxes
	{
		[CompilerGenerated]
		get
		{
			return Lt5e44VhCxv;
		}
	}

	public double TotalMassKg => Parts.Sum((StairPart p) => p.MassKg);

	public StairPart Find(string id)
	{
		return Parts.FirstOrDefault((StairPart p) => string.Equals(p.Id, id, StringComparison.Ordinal));
	}

	public IEnumerable<StairPart> LBZe41vRoBQ(StairPartRole stairPartRole_0)
	{
		return Parts.Where((StairPart p) => p.Role == stairPartRole_0);
	}

	public List<PartSolid> CyQe475PJKO(Func<StairPart, bool> func_0 = null)
	{
		List<PartSolid> list = new List<PartSolid>();
		foreach (StairPart part in Parts)
		{
			if (func_0 != null && !func_0(part))
			{
				continue;
			}
			foreach (PartSolid solid in part.Solids)
			{
				if (solid.Faces.Count != 0)
				{
					solid.PartId = part.Id;
					solid.Kind = part.Kind;
					solid.Tag = part.Mark;
					list.Add(solid);
				}
			}
		}
		return list;
	}

	internal static bool ALfZSCQPD6Fl8ZJ5WQoi()
	{
		return h7I54nQPJ2c1paRbX9A9 == null;
	}
}

using System;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class WeldPart : PartBase
{
	private double _size = 6.0;

	internal static object OPSobarxVw1rbLYrqns3;

	public override PartKind Kind => PartKind.Weld;

	public override string KindLabel => "Đường hàn";

	public override string DisplayText => $"{KindLabel}  {Name}  [hf={Size:0.#}]";

	public double Size
	{
		get
		{
			return _size;
		}
		set
		{
			Set(ref _size, value, "Size");
		}
	}

	public V3 Start { get; set; }

	public V3 End { get; set; }

	public V3 Leg1Dir { get; set; } = V3.UnitY;

	public V3 Leg2Dir { get; set; } = V3.UnitZ;

	[JsonIgnore]
	public double StartX
	{
		get
		{
			return Math.Round(Start.X, 1);
		}
		set
		{
			Start = new V3(value, Start.Y, Start.Z);
			NotifyGeometryChanged();
		}
	}

	[JsonIgnore]
	public double StartY
	{
		get
		{
			return Math.Round(Start.Y, 1);
		}
		set
		{
			Start = new V3(Start.X, value, Start.Z);
			NotifyGeometryChanged();
		}
	}

	[JsonIgnore]
	public double StartZ
	{
		get
		{
			return Math.Round(Start.Z, 1);
		}
		set
		{
			Start = new V3(Start.X, Start.Y, value);
			NotifyGeometryChanged();
		}
	}

	[JsonIgnore]
	public double EndX
	{
		get
		{
			return Math.Round(End.X, 1);
		}
		set
		{
			End = new V3(value, End.Y, End.Z);
			NotifyGeometryChanged();
		}
	}

	[JsonIgnore]
	public double EndY
	{
		get
		{
			return Math.Round(End.Y, 1);
		}
		set
		{
			End = new V3(End.X, value, End.Z);
			NotifyGeometryChanged();
		}
	}

	[JsonIgnore]
	public double EndZ
	{
		get
		{
			return Math.Round(End.Z, 1);
		}
		set
		{
			End = new V3(End.X, End.Y, value);
			NotifyGeometryChanged();
		}
	}

	[JsonIgnore]
	public double Length => V3.Distance(Start, End);

	public void FlipLeg1()
	{
		Leg1Dir = -Leg1Dir;
		NotifyGeometryChanged();
	}

	public void FlipLeg2()
	{
		Leg2Dir = -Leg2Dir;
		NotifyGeometryChanged();
	}

	public override PartBase CloneWithNewName(string newName)
	{
		return new WeldPart
		{
			Name = newName,
			Size = Size,
			Start = Start,
			End = End,
			Leg1Dir = Leg1Dir,
			Leg2Dir = Leg2Dir
		};
	}

	public override void Translate(V3 deltaMm)
	{
		Start = new V3(Math.Round(Start.X + deltaMm.X, 2), Math.Round(Start.Y + deltaMm.Y, 2), Math.Round(Start.Z + deltaMm.Z, 2));
		End = new V3(Math.Round(End.X + deltaMm.X, 2), Math.Round(End.Y + deltaMm.Y, 2), Math.Round(End.Z + deltaMm.Z, 2));
		NotifyGeometryChanged();
	}

	public override void Mirror(int axis)
	{
		Start = PartBase.MirrorV3(Start, axis);
		End = PartBase.MirrorV3(End, axis);
		Leg1Dir = PartBase.MirrorV3(Leg1Dir, axis);
		Leg2Dir = PartBase.MirrorV3(Leg2Dir, axis);
		NotifyGeometryChanged();
	}

	internal static bool Foe6E8rxnpfYAd7ufGiT()
	{
		return OPSobarxVw1rbLYrqns3 == null;
	}
}

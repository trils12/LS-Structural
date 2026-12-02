using System;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class MemberPart : PartBase
{
	private ProfileKind _profile;

	private double _h = 300.0;

	private double _b = 150.0;

	private double _tw = 6.5;

	private double _tf = 9.0;

	private double _sx;

	private double _sy;

	private double _sz;

	private double _ex = 1000.0;

	private double _ey;

	private double _ez;

	private double _roll;

	private MemberEndCut _startCut;

	private MemberEndCut _endCut;

	private static object xn6gn2r9oUhP5ccqtPTx;

	public override PartKind Kind => PartKind.Member;

	public override string KindLabel => "Cấu kiện";

	public override string DisplayText => $"{KindLabel}  {Name}  [{ProfileText}]";

	[JsonIgnore]
	public string ProfileText => Profile switch
	{
		ProfileKind.Angle => $"L{H:0}x{B:0}x{Tw:0.#}", 
		ProfileKind.I => $"I{H:0}x{B:0}x{Tw:0.#}x{Tf:0.#}", 
		ProfileKind.Channel => $"C{H:0}x{B:0}x{Tw:0.#}x{Tf:0.#}", 
		ProfileKind.Box => $"□{H:0}x{B:0}x{Tw:0.#}", 
		ProfileKind.Pipe => $"Ø{H:0}x{Tw:0.#}", 
		_ => $"FB{H:0}x{B:0}", 
	};

	public ProfileKind Profile
	{
		get
		{
			return _profile;
		}
		set
		{
			Set(ref _profile, value, "Profile");
		}
	}

	public double H
	{
		get
		{
			return _h;
		}
		set
		{
			Set(ref _h, value, "H");
		}
	}

	public double B
	{
		get
		{
			return _b;
		}
		set
		{
			Set(ref _b, value, "B");
		}
	}

	public double Tw
	{
		get
		{
			return _tw;
		}
		set
		{
			Set(ref _tw, value, "Tw");
		}
	}

	public double Tf
	{
		get
		{
			return _tf;
		}
		set
		{
			Set(ref _tf, value, "Tf");
		}
	}

	[JsonIgnore]
	public ProfileKind SyncedProfile { get; set; }

	[JsonIgnore]
	public double SyncedH { get; set; }

	[JsonIgnore]
	public double SyncedB { get; set; }

	[JsonIgnore]
	public double SyncedTw { get; set; }

	[JsonIgnore]
	public double SyncedTf { get; set; }

	public double StartX
	{
		get
		{
			return _sx;
		}
		set
		{
			Set(ref _sx, value, "StartX");
		}
	}

	public double StartY
	{
		get
		{
			return _sy;
		}
		set
		{
			Set(ref _sy, value, "StartY");
		}
	}

	public double StartZ
	{
		get
		{
			return _sz;
		}
		set
		{
			Set(ref _sz, value, "StartZ");
		}
	}

	public double EndX
	{
		get
		{
			return _ex;
		}
		set
		{
			Set(ref _ex, value, "EndX");
		}
	}

	public double EndY
	{
		get
		{
			return _ey;
		}
		set
		{
			Set(ref _ey, value, "EndY");
		}
	}

	public double EndZ
	{
		get
		{
			return _ez;
		}
		set
		{
			Set(ref _ez, value, "EndZ");
		}
	}

	public double Roll
	{
		get
		{
			return _roll;
		}
		set
		{
			Set(ref _roll, value, "Roll");
		}
	}

	public MemberEndCut StartCut
	{
		get
		{
			return _startCut;
		}
		set
		{
			Set(ref _startCut, value, "StartCut");
		}
	}

	public MemberEndCut EndCut
	{
		get
		{
			return _endCut;
		}
		set
		{
			Set(ref _endCut, value, "EndCut");
		}
	}

	[JsonIgnore]
	public V3 Start
	{
		get
		{
			return new V3(StartX, StartY, StartZ);
		}
		set
		{
			_sx = value.X;
			_sy = value.Y;
			_sz = value.Z;
			OnPropertyChanged("StartX");
			OnPropertyChanged("StartY");
			OnPropertyChanged("StartZ");
			NotifyGeometryChanged();
		}
	}

	[JsonIgnore]
	public V3 End
	{
		get
		{
			return new V3(EndX, EndY, EndZ);
		}
		set
		{
			_ex = value.X;
			_ey = value.Y;
			_ez = value.Z;
			OnPropertyChanged("EndX");
			OnPropertyChanged("EndY");
			OnPropertyChanged("EndZ");
			NotifyGeometryChanged();
		}
	}

	[JsonIgnore]
	public double Length => V3.Distance(Start, End);

	public void SyncSectionSnapshot()
	{
		SyncedProfile = _profile;
		SyncedH = _h;
		SyncedB = _b;
		SyncedTw = _tw;
		SyncedTf = _tf;
	}

	public override PartBase CloneWithNewName(string newName)
	{
		return new MemberPart
		{
			Name = newName,
			Profile = Profile,
			H = H,
			B = B,
			Tw = Tw,
			Tf = Tf,
			StartX = StartX,
			StartY = StartY,
			StartZ = StartZ,
			EndX = EndX,
			EndY = EndY,
			EndZ = EndZ,
			Roll = Roll,
			StartCut = StartCut,
			EndCut = EndCut
		};
	}

	public override void Translate(V3 deltaMm)
	{
		Start = new V3(Math.Round(StartX + deltaMm.X, 2), Math.Round(StartY + deltaMm.Y, 2), Math.Round(StartZ + deltaMm.Z, 2));
		End = new V3(Math.Round(EndX + deltaMm.X, 2), Math.Round(EndY + deltaMm.Y, 2), Math.Round(EndZ + deltaMm.Z, 2));
	}

	public override void Mirror(int axis)
	{
		Start = PartBase.MirrorV3(Start, axis);
		End = PartBase.MirrorV3(End, axis);
	}

	internal static bool q2tLmsr9k19kWvTCLWpr()
	{
		return xn6gn2r9oUhP5ccqtPTx == null;
	}
}

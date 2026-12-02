using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.Truss.Models;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class TrussMemberData
{
	[CompilerGenerated]
	private int b69lZ9c1h5R;

	[CompilerGenerated]
	private int x8qlZxLA8O2;

	[CompilerGenerated]
	private int MtilZmu9KJP;

	[CompilerGenerated]
	private TrussMemberType qcGlZjUksdc;

	[CompilerGenerated]
	private SteelProfile TKYlZNVjI42;

	[CompilerGenerated]
	private double MhclZcdKJTT;

	private static object tKkuM1QGLZ7qptTewCNZ;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return b69lZ9c1h5R;
		}
		[CompilerGenerated]
		set
		{
			b69lZ9c1h5R = value;
		}
	}

	public int StartNodeId
	{
		[CompilerGenerated]
		get
		{
			return x8qlZxLA8O2;
		}
		[CompilerGenerated]
		set
		{
			x8qlZxLA8O2 = value;
		}
	}

	public int EndNodeId
	{
		[CompilerGenerated]
		get
		{
			return MtilZmu9KJP;
		}
		[CompilerGenerated]
		set
		{
			MtilZmu9KJP = value;
		}
	}

	public TrussMemberType Type
	{
		[CompilerGenerated]
		get
		{
			return qcGlZjUksdc;
		}
		[CompilerGenerated]
		set
		{
			qcGlZjUksdc = value;
		}
	}

	public SteelProfile Profile
	{
		[CompilerGenerated]
		get
		{
			return TKYlZNVjI42;
		}
		[CompilerGenerated]
		set
		{
			TKYlZNVjI42 = value;
		}
	}

	public double LengthMm
	{
		[CompilerGenerated]
		get
		{
			return MhclZcdKJTT;
		}
		[CompilerGenerated]
		set
		{
			MhclZcdKJTT = value;
		}
	}

	public double LengthM => LengthMm / 1000.0;

	public double WeightKg => LengthM * (Profile?.WeightKgM ?? 0.0);

	public TrussMemberData()
	{
	}

	public TrussMemberData(int int_3, int int_4, int int_5, TrussMemberType trussMemberType_1, SteelProfile steelProfile_1)
	{
		Id = int_3;
		StartNodeId = int_4;
		EndNodeId = int_5;
		Type = trussMemberType_1;
		Profile = steelProfile_1;
	}

	public override string ToString()
	{
		return $"M{Id} [J{StartNodeId}-J{EndNodeId}] ({Type}) - {Profile?.Name}";
	}

	internal static bool awYPXaQGCnQ7cKJBW5xR()
	{
		return tKkuM1QGLZ7qptTewCNZ == null;
	}
}

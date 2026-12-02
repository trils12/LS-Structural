using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftLevel
{
	[CompilerGenerated]
	private readonly DraftLevelId JI6lqIvow9H;

	[CompilerGenerated]
	private readonly string kRIlqyWDyvb;

	[CompilerGenerated]
	private readonly double yq9lqS0UGm3;

	internal static object dvWswaQXrBEoHyJn5Zsc;

	public DraftLevelId Id
	{
		[CompilerGenerated]
		get
		{
			return JI6lqIvow9H;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return kRIlqyWDyvb;
		}
	}

	public double ElevationMm
	{
		[CompilerGenerated]
		get
		{
			return yq9lqS0UGm3;
		}
	}

	public DraftLevel(DraftLevelId cg7MEClqRoP1PRRXRqF0_1, string string_1, double double_1)
	{
		if (cg7MEClqRoP1PRRXRqF0_1.IsEmpty)
		{
			throw new ArgumentException("Level ID khong duoc rong.", "id");
		}
		if (string.IsNullOrWhiteSpace(string_1))
		{
			throw new ArgumentException("Ten level khong duoc rong.", "name");
		}
		if (!GeometryTolerance.G2algX6kZqh(double_1))
		{
			throw new ArgumentOutOfRangeException("elevationMm");
		}
		JI6lqIvow9H = cg7MEClqRoP1PRRXRqF0_1;
		kRIlqyWDyvb = string_1.Trim();
		yq9lqS0UGm3 = double_1;
	}

	internal static bool CxCfwgQXXCreRnIVff6y()
	{
		return dvWswaQXrBEoHyJn5Zsc == null;
	}
}

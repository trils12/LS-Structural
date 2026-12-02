using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct DraftBounds
{
	[CompilerGenerated]
	private readonly double BF1lAIk9G7v;

	[CompilerGenerated]
	private readonly double nvNlAy7WSw7;

	[CompilerGenerated]
	private readonly double UHclASbXxCE;

	[CompilerGenerated]
	private readonly double AchlAWFOkpj;

	private static object wmogGqQ2Am9iZGUa5J1G;

	public double MinX
	{
		[CompilerGenerated]
		get
		{
			return BF1lAIk9G7v;
		}
	}

	public double MinY
	{
		[CompilerGenerated]
		get
		{
			return nvNlAy7WSw7;
		}
	}

	public double MaxX
	{
		[CompilerGenerated]
		get
		{
			return UHclASbXxCE;
		}
	}

	public double MaxY
	{
		[CompilerGenerated]
		get
		{
			return AchlAWFOkpj;
		}
	}

	public double Width => MaxX - MinX;

	public double Height => MaxY - MinY;

	public DraftPoint Center => new DraftPoint((MinX + MaxX) * 0.5, (MinY + MaxY) * 0.5);

	public DraftBounds(double double_4, double double_5, double double_6, double double_7)
	{
		if (!GeometryTolerance.G2algX6kZqh(double_4) || !GeometryTolerance.G2algX6kZqh(double_5) || !GeometryTolerance.G2algX6kZqh(double_6) || !GeometryTolerance.G2algX6kZqh(double_7))
		{
			throw new ArgumentOutOfRangeException("minX");
		}
		if (double_6 < double_4 || double_7 < double_5)
		{
			throw new ArgumentException("World bounds khong hop le.");
		}
		BF1lAIk9G7v = double_4;
		nvNlAy7WSw7 = double_5;
		UHclASbXxCE = double_6;
		AchlAWFOkpj = double_7;
	}

	public DraftBounds c1ulA0NWyau(double double_4)
	{
		if (!GeometryTolerance.G2algX6kZqh(double_4) || !(double_4 >= 0.0))
		{
			throw new ArgumentOutOfRangeException("distance");
		}
		return new DraftBounds(MinX - double_4, MinY - double_4, MaxX + double_4, MaxY + double_4);
	}

	public bool xXhlA2yNUp5(DraftBounds draftBounds_0)
	{
		if (MinX > draftBounds_0.MaxX || !(MaxX >= draftBounds_0.MinX) || !(MinY <= draftBounds_0.MaxY))
		{
			return false;
		}
		return MaxY >= draftBounds_0.MinY;
	}

	public bool Contains(DraftPoint point)
	{
		if (point.X < MinX || !(point.X <= MaxX) || !(point.Y >= MinY))
		{
			return false;
		}
		return point.Y <= MaxY;
	}

	public static DraftBounds YdjlAfD0uBM(IEnumerable<DraftPoint> ienumerable_0)
	{
		if (ienumerable_0 != null)
		{
			List<DraftPoint> list = ienumerable_0.ToList();
			if (list.Count == 0)
			{
				throw new ArgumentException("Can it nhat mot diem.", "points");
			}
			return new DraftBounds(list.Min((DraftPoint point) => point.X), list.Min((DraftPoint point) => point.Y), list.Max((DraftPoint point) => point.X), list.Max((DraftPoint point) => point.Y));
		}
		throw new ArgumentNullException("points");
	}

	internal static bool hZyuDrQ2Fgu6jDsNZVdU()
	{
		return wmogGqQ2Am9iZGUa5J1G == null;
	}
}

using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Geometry;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftGrid
{
	[CompilerGenerated]
	private readonly DraftEntityId H6Klq5itpO8;

	[CompilerGenerated]
	private readonly string b8jlquiZmnL;

	[CompilerGenerated]
	private readonly GridAxis drFlq1ZjxVt;

	[CompilerGenerated]
	private readonly double hEAlq7Upmxk;

	internal static object ITIBQOQX2aFBQnEIja6N;

	public DraftEntityId Id
	{
		[CompilerGenerated]
		get
		{
			return H6Klq5itpO8;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return b8jlquiZmnL;
		}
	}

	public GridAxis Axis
	{
		[CompilerGenerated]
		get
		{
			return drFlq1ZjxVt;
		}
	}

	public double PositionMm
	{
		[CompilerGenerated]
		get
		{
			return hEAlq7Upmxk;
		}
	}

	public DraftGrid(DraftEntityId draftEntityId_1, string string_1, GridAxis gridAxis_1, double double_1)
	{
		if (!draftEntityId_1.IsEmpty)
		{
			if (string.IsNullOrWhiteSpace(string_1))
			{
				throw new ArgumentException("Ten grid khong duoc rong.", "name");
			}
			if (!GeometryTolerance.G2algX6kZqh(double_1))
			{
				throw new ArgumentOutOfRangeException("positionMm");
			}
			H6Klq5itpO8 = draftEntityId_1;
			b8jlquiZmnL = string_1.Trim();
			drFlq1ZjxVt = gridAxis_1;
			hEAlq7Upmxk = double_1;
			return;
		}
		throw new ArgumentException("Grid ID khong duoc rong.", "id");
	}

	internal static bool Syuw7kQXf9JerRfu58sa()
	{
		return ITIBQOQX2aFBQnEIja6N == null;
	}
}

using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine.Ktv;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class SectionRebarPoint
{
	[CompilerGenerated]
	private int SFFNxcLjk1b;

	[CompilerGenerated]
	private SectionPoint2D mahNxT62OuC;

	[CompilerGenerated]
	private double EZQNx3I4Ham;

	[CompilerGenerated]
	private RebarGroupType VaINxZK9IvT = RebarGroupType.GroupB;

	internal static object WUNUyf6aPiD2HxKZyue5;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return SFFNxcLjk1b;
		}
		[CompilerGenerated]
		set
		{
			SFFNxcLjk1b = value;
		}
	}

	public SectionPoint2D Coordinate
	{
		[CompilerGenerated]
		get
		{
			return mahNxT62OuC;
		}
		[CompilerGenerated]
		set
		{
			mahNxT62OuC = value;
		}
	}

	public double Diameter
	{
		[CompilerGenerated]
		get
		{
			return EZQNx3I4Ham;
		}
		[CompilerGenerated]
		set
		{
			EZQNx3I4Ham = value;
		}
	}

	public RebarGroupType Group
	{
		[CompilerGenerated]
		get
		{
			return VaINxZK9IvT;
		}
		[CompilerGenerated]
		set
		{
			VaINxZK9IvT = value;
		}
	}

	public double Area => Math.PI * Diameter * Diameter / 4.0;

	public SectionRebarPoint()
	{
	}

	public SectionRebarPoint(int int_1, double double_1, double double_2, double double_3, RebarGroupType rebarGroupType_1)
	{
		Id = int_1;
		Coordinate = new SectionPoint2D(double_1, double_2);
		Diameter = double_3;
		Group = rebarGroupType_1;
	}

	internal static bool qvqTNl6aRdfIW6QgHbAd()
	{
		return WUNUyf6aPiD2HxKZyue5 == null;
	}
}

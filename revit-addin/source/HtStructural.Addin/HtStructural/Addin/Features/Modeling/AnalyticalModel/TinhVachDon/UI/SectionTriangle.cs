using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class SectionTriangle
{
	[CompilerGenerated]
	private SectionPoint2D fh7Nx9BqRp2;

	[CompilerGenerated]
	private SectionPoint2D kbXNxxcIuPm;

	[CompilerGenerated]
	private SectionPoint2D V6ONxmXAKSH;

	private static object jf3vnL6ajh7LSvsGjHHm;

	public SectionPoint2D P1
	{
		[CompilerGenerated]
		get
		{
			return fh7Nx9BqRp2;
		}
		[CompilerGenerated]
		set
		{
			fh7Nx9BqRp2 = value;
		}
	}

	public SectionPoint2D P2
	{
		[CompilerGenerated]
		get
		{
			return kbXNxxcIuPm;
		}
		[CompilerGenerated]
		set
		{
			kbXNxxcIuPm = value;
		}
	}

	public SectionPoint2D P3
	{
		[CompilerGenerated]
		get
		{
			return V6ONxmXAKSH;
		}
		[CompilerGenerated]
		set
		{
			V6ONxmXAKSH = value;
		}
	}

	public double Area => Math.Abs((P1.X * (P2.Y - P3.Y) + P2.X * (P3.Y - P1.Y) + P3.X * (P1.Y - P2.Y)) / 2.0);

	public SectionPoint2D Centroid => new SectionPoint2D((P1.X + P2.X + P3.X) / 3.0, (P1.Y + P2.Y + P3.Y) / 3.0);

	public SectionTriangle()
	{
	}

	public SectionTriangle(SectionPoint2D sectionPoint2D_3, SectionPoint2D sectionPoint2D_4, SectionPoint2D sectionPoint2D_5)
	{
		P1 = sectionPoint2D_3;
		P2 = sectionPoint2D_4;
		P3 = sectionPoint2D_5;
	}

	internal static bool UsEcLF6aN9sEw4l4weAT()
	{
		return jf3vnL6ajh7LSvsGjHHm == null;
	}
}

using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnMainRebarItem : ObservableObject
{
	private string bBYn6bxytNX;

	private int xU3n6vHJyhb;

	private string J80n6Bwt3c2 = "D20";

	private string Codn6GrLf4M;

	private string wIMn6h55VX5;

	private int U62n6weeWE9 = 2;

	private int NwJn6QQy5l4 = 2;

	[CompilerGenerated]
	private double LSsn66hnL1Z;

	[CompilerGenerated]
	private double ncyn6rnZxB9;

	private bool u4en6XbZ6T5;

	private bool tBQn60CHpk9;

	private double pJxn62hWVZH = 25.0;

	internal static object CR3x86hApb5Ee2WiPsV6;

	public string StoryName
	{
		get
		{
			return bBYn6bxytNX;
		}
		set
		{
			bBYn6bxytNX = value;
			OnPropertyChanged("StoryName");
		}
	}

	public int StoryIndex
	{
		get
		{
			return xU3n6vHJyhb;
		}
		set
		{
			xU3n6vHJyhb = value;
			OnPropertyChanged("StoryIndex");
		}
	}

	public string Diameter
	{
		get
		{
			return J80n6Bwt3c2;
		}
		set
		{
			string j80n6Bwt3c = J80n6Bwt3c2;
			J80n6Bwt3c2 = value;
			OnPropertyChanged("Diameter");
			OnPropertyChanged("EffectiveCornerDia");
			OnPropertyChanged("EffectiveSideBDia");
			OnPropertyChanged("EffectiveSideHDia");
			OnPropertyChanged("SideBDiameter");
			OnPropertyChanged("SideHDiameter");
			if (string.IsNullOrEmpty(Codn6GrLf4M) || Codn6GrLf4M == j80n6Bwt3c)
			{
				SideBDiameter = value;
			}
			if (string.IsNullOrEmpty(wIMn6h55VX5) || wIMn6h55VX5 == j80n6Bwt3c)
			{
				SideHDiameter = value;
			}
		}
	}

	public string SideBDiameter
	{
		get
		{
			if (!string.IsNullOrEmpty(Codn6GrLf4M))
			{
				return Codn6GrLf4M;
			}
			return Diameter;
		}
		set
		{
			Codn6GrLf4M = ((value == Diameter) ? null : value);
			OnPropertyChanged("SideBDiameter");
			OnPropertyChanged("EffectiveSideBDia");
		}
	}

	public string SideHDiameter
	{
		get
		{
			if (string.IsNullOrEmpty(wIMn6h55VX5))
			{
				return Diameter;
			}
			return wIMn6h55VX5;
		}
		set
		{
			wIMn6h55VX5 = ((!(value == Diameter)) ? value : null);
			OnPropertyChanged("SideHDiameter");
			OnPropertyChanged("EffectiveSideHDia");
		}
	}

	public string RawSideBDiameter => Codn6GrLf4M;

	public string RawSideHDiameter => wIMn6h55VX5;

	public string EffectiveCornerDia => Diameter;

	public string EffectiveSideBDia
	{
		get
		{
			if (!string.IsNullOrEmpty(SideBDiameter))
			{
				return SideBDiameter;
			}
			return Diameter;
		}
	}

	public string EffectiveSideHDia
	{
		get
		{
			if (!string.IsNullOrEmpty(SideHDiameter))
			{
				return SideHDiameter;
			}
			return Diameter;
		}
	}

	public int QuantityB
	{
		get
		{
			return U62n6weeWE9;
		}
		set
		{
			U62n6weeWE9 = value;
			OnPropertyChanged("QuantityB");
		}
	}

	public int QuantityH
	{
		get
		{
			return NwJn6QQy5l4;
		}
		set
		{
			NwJn6QQy5l4 = value;
			OnPropertyChanged("QuantityH");
		}
	}

	public double SectionB
	{
		[CompilerGenerated]
		get
		{
			return LSsn66hnL1Z;
		}
		[CompilerGenerated]
		set
		{
			LSsn66hnL1Z = value;
		}
	}

	public double SectionH
	{
		[CompilerGenerated]
		get
		{
			return ncyn6rnZxB9;
		}
		[CompilerGenerated]
		set
		{
			ncyn6rnZxB9 = value;
		}
	}

	public bool HasTopAnchor
	{
		get
		{
			return u4en6XbZ6T5;
		}
		set
		{
			u4en6XbZ6T5 = value;
			OnPropertyChanged("HasTopAnchor");
		}
	}

	public bool IsDowel
	{
		get
		{
			return tBQn60CHpk9;
		}
		set
		{
			tBQn60CHpk9 = value;
			OnPropertyChanged("IsDowel");
		}
	}

	public double Cover
	{
		get
		{
			return pJxn62hWVZH;
		}
		set
		{
			pJxn62hWVZH = value;
			OnPropertyChanged("Cover");
		}
	}

	public int TotalBars
	{
		get
		{
			if (!(SectionB >= 150.0))
			{
				return QuantityH;
			}
			return QuantityB * 2 + Math.Max(0, (QuantityH - 2) * 2);
		}
	}

	public void Ukqn6Dyvbwm()
	{
		Codn6GrLf4M = null;
		wIMn6h55VX5 = null;
		OnPropertyChanged("SideBDiameter");
		OnPropertyChanged("SideHDiameter");
		OnPropertyChanged("EffectiveSideBDia");
		OnPropertyChanged("EffectiveSideHDia");
	}

	internal static bool Cq77t7hAt7mmfJUe5tJE()
	{
		return CR3x86hApb5Ee2WiPsV6 == null;
	}
}

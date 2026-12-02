using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public class PlateMarkGroup
{
	[CompilerGenerated]
	private string A3wTcp2ahVd = string.Empty;

	[CompilerGenerated]
	private PlatePart e9sTctfhvmx;

	[CompilerGenerated]
	private readonly List<PlatePart> sTfTcz7hPhA = new List<PlatePart>();

	[CompilerGenerated]
	private readonly List<PlateHole> JB7TTV2oplk = new List<PlateHole>();

	[CompilerGenerated]
	private double aZfTTnRRpAj;

	[CompilerGenerated]
	private double J1KTTsN3B70;

	[CompilerGenerated]
	private double lN5TTH3OmB3;

	[CompilerGenerated]
	private double rWxTTU4fwum;

	[CompilerGenerated]
	private double SJOTTL2qeOv;

	[CompilerGenerated]
	private double eIJTTCWqWKi;

	internal static object knyPX6rM0VDoElvypcyR;

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return A3wTcp2ahVd;
		}
		[CompilerGenerated]
		set
		{
			A3wTcp2ahVd = value;
		}
	}

	public PlatePart Representative
	{
		[CompilerGenerated]
		get
		{
			return e9sTctfhvmx;
		}
		[CompilerGenerated]
		set
		{
			e9sTctfhvmx = value;
		}
	}

	public List<PlatePart> Members
	{
		[CompilerGenerated]
		get
		{
			return sTfTcz7hPhA;
		}
	}

	public List<PlateHole> Holes
	{
		[CompilerGenerated]
		get
		{
			return JB7TTV2oplk;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return aZfTTnRRpAj;
		}
		[CompilerGenerated]
		set
		{
			aZfTTnRRpAj = value;
		}
	}

	public double WidthB
	{
		[CompilerGenerated]
		get
		{
			return J1KTTsN3B70;
		}
		[CompilerGenerated]
		set
		{
			J1KTTsN3B70 = value;
		}
	}

	public double LengthL
	{
		[CompilerGenerated]
		get
		{
			return lN5TTH3OmB3;
		}
		[CompilerGenerated]
		set
		{
			lN5TTH3OmB3 = value;
		}
	}

	public double NetAreaMm2
	{
		[CompilerGenerated]
		get
		{
			return rWxTTU4fwum;
		}
		[CompilerGenerated]
		set
		{
			rWxTTU4fwum = value;
		}
	}

	public double UnitWeightKg
	{
		[CompilerGenerated]
		get
		{
			return SJOTTL2qeOv;
		}
		[CompilerGenerated]
		set
		{
			SJOTTL2qeOv = value;
		}
	}

	public double UnitPaintAreaM2
	{
		[CompilerGenerated]
		get
		{
			return eIJTTCWqWKi;
		}
		[CompilerGenerated]
		set
		{
			eIJTTCWqWKi = value;
		}
	}

	public int Quantity => Members.Count;

	public double TotalWeightKg => UnitWeightKg * (double)Quantity;

	public double TotalPaintAreaM2 => UnitPaintAreaM2 * (double)Quantity;

	public string Material
	{
		get
		{
			PlatePart representative = Representative;
			object obj;
			if (representative != null)
			{
				obj = representative.Material;
				if (obj != null)
				{
					goto IL_001e;
				}
			}
			else
			{
				obj = null;
			}
			obj = "CCT38";
			goto IL_001e;
			IL_001e:
			return (string)obj;
		}
	}

	internal static bool Sw6B4ArM2hUuv18TrWNo()
	{
		return knyPX6rM0VDoElvypcyR == null;
	}
}

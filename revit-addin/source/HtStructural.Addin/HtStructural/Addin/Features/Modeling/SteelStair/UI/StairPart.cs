using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairPart
{
	[CompilerGenerated]
	private string YgYe4ix2jJg = string.Empty;

	[CompilerGenerated]
	private StairPartRole KHFe4e4NdFu;

	[CompilerGenerated]
	private PartKind jHfe4lIugt7;

	[CompilerGenerated]
	private string Cnbe4MqKOFI = string.Empty;

	[CompilerGenerated]
	private string ClKe49QcJ60 = string.Empty;

	[CompilerGenerated]
	private string v5ve4xu1edA = string.Empty;

	[CompilerGenerated]
	private double Nxge4mZdI2Y;

	[CompilerGenerated]
	private double itse4jZNsDC;

	[CompilerGenerated]
	private double lVle4NqW6b2;

	[CompilerGenerated]
	private double cIYe4cJbuBV;

	[CompilerGenerated]
	private int Fqde4TfQlMy = -1;

	[CompilerGenerated]
	private int TLZe43taJwf = -1;

	[CompilerGenerated]
	private int ECfe4ZjxWfY = -1;

	[CompilerGenerated]
	private string sU6e4PQcb83 = string.Empty;

	[CompilerGenerated]
	private V3 sl4e4RPa4NT;

	[CompilerGenerated]
	private V3 DAme4JqUF55;

	[CompilerGenerated]
	private string mg3e4DNRFBd = string.Empty;

	[CompilerGenerated]
	private readonly List<PartSolid> JxRe4bCjmZ5 = new List<PartSolid>();

	private static object dN0EHkQPc4xFBU7Mx89K;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return YgYe4ix2jJg;
		}
		[CompilerGenerated]
		set
		{
			YgYe4ix2jJg = value;
		}
	}

	public StairPartRole Role
	{
		[CompilerGenerated]
		get
		{
			return KHFe4e4NdFu;
		}
		[CompilerGenerated]
		set
		{
			KHFe4e4NdFu = value;
		}
	}

	public PartKind Kind
	{
		[CompilerGenerated]
		get
		{
			return jHfe4lIugt7;
		}
		[CompilerGenerated]
		set
		{
			jHfe4lIugt7 = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return Cnbe4MqKOFI;
		}
		[CompilerGenerated]
		set
		{
			Cnbe4MqKOFI = value;
		}
	}

	public string Spec
	{
		[CompilerGenerated]
		get
		{
			return ClKe49QcJ60;
		}
		[CompilerGenerated]
		set
		{
			ClKe49QcJ60 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return v5ve4xu1edA;
		}
		[CompilerGenerated]
		set
		{
			v5ve4xu1edA = value;
		}
	}

	public double LengthMm
	{
		[CompilerGenerated]
		get
		{
			return Nxge4mZdI2Y;
		}
		[CompilerGenerated]
		set
		{
			Nxge4mZdI2Y = value;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return itse4jZNsDC;
		}
		[CompilerGenerated]
		set
		{
			itse4jZNsDC = value;
		}
	}

	public double ThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return lVle4NqW6b2;
		}
		[CompilerGenerated]
		set
		{
			lVle4NqW6b2 = value;
		}
	}

	public double MassKg
	{
		[CompilerGenerated]
		get
		{
			return cIYe4cJbuBV;
		}
		[CompilerGenerated]
		set
		{
			cIYe4cJbuBV = value;
		}
	}

	public int StoryIndex
	{
		[CompilerGenerated]
		get
		{
			return Fqde4TfQlMy;
		}
		[CompilerGenerated]
		set
		{
			Fqde4TfQlMy = value;
		}
	}

	public int FlightIndex
	{
		[CompilerGenerated]
		get
		{
			return TLZe43taJwf;
		}
		[CompilerGenerated]
		set
		{
			TLZe43taJwf = value;
		}
	}

	public int LandingIndex
	{
		[CompilerGenerated]
		get
		{
			return ECfe4ZjxWfY;
		}
		[CompilerGenerated]
		set
		{
			ECfe4ZjxWfY = value;
		}
	}

	public string JointId
	{
		[CompilerGenerated]
		get
		{
			return sU6e4PQcb83;
		}
		[CompilerGenerated]
		set
		{
			sU6e4PQcb83 = value;
		}
	}

	public V3 AxisStart
	{
		[CompilerGenerated]
		get
		{
			return sl4e4RPa4NT;
		}
		[CompilerGenerated]
		set
		{
			sl4e4RPa4NT = value;
		}
	}

	public V3 AxisEnd
	{
		[CompilerGenerated]
		get
		{
			return DAme4JqUF55;
		}
		[CompilerGenerated]
		set
		{
			DAme4JqUF55 = value;
		}
	}

	public string Signature
	{
		[CompilerGenerated]
		get
		{
			return mg3e4DNRFBd;
		}
		[CompilerGenerated]
		set
		{
			mg3e4DNRFBd = value;
		}
	}

	public List<PartSolid> Solids
	{
		[CompilerGenerated]
		get
		{
			return JxRe4bCjmZ5;
		}
	}

	public void DOre4CeuLsG(out V3 v3_2, out V3 v3_3)
	{
		v3_2 = new V3(double.MaxValue, double.MaxValue, double.MaxValue);
		v3_3 = new V3(double.MinValue, double.MinValue, double.MinValue);
		foreach (PartSolid solid in Solids)
		{
			if (solid.Faces.Count != 0)
			{
				solid.viQTJIvH7Jj(out var v3_4, out var v3_5);
				v3_2 = new V3(Math.Min(v3_2.X, v3_4.X), Math.Min(v3_2.Y, v3_4.Y), Math.Min(v3_2.Z, v3_4.Z));
				v3_3 = new V3(Math.Max(v3_3.X, v3_5.X), Math.Max(v3_3.Y, v3_5.Y), Math.Max(v3_3.Z, v3_5.Z));
			}
		}
	}

	public override string ToString()
	{
		return $"{Mark} {Spec} L={LengthMm:0}";
	}

	internal static bool vMnjp3QPTlxCSlZXdGTe()
	{
		return dN0EHkQPc4xFBU7Mx89K == null;
	}
}

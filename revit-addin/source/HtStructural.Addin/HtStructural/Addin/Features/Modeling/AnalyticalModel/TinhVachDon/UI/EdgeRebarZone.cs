using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public sealed class EdgeRebarZone
{
	[CompilerGenerated]
	private string h2cNisaLcFx = "Vùng tăng cường";

	[CompilerGenerated]
	private double Aw5NiHxsuQV = 20.0;

	[CompilerGenerated]
	private double q4HNiUD5POn = 100.0;

	[CompilerGenerated]
	private int qncNiL1E2Rj;

	[CompilerGenerated]
	private List<EdgeRange> dGENiCjLmCo = new List<EdgeRange>();

	internal static object nQue4V6qSKx96nVSZHZC;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return h2cNisaLcFx;
		}
		[CompilerGenerated]
		set
		{
			h2cNisaLcFx = value;
		}
	}

	public double Diameter
	{
		[CompilerGenerated]
		get
		{
			return Aw5NiHxsuQV;
		}
		[CompilerGenerated]
		set
		{
			Aw5NiHxsuQV = value;
		}
	}

	public double Spacing
	{
		[CompilerGenerated]
		get
		{
			return q4HNiUD5POn;
		}
		[CompilerGenerated]
		set
		{
			q4HNiUD5POn = value;
		}
	}

	public int PickMode
	{
		[CompilerGenerated]
		get
		{
			return qncNiL1E2Rj;
		}
		[CompilerGenerated]
		set
		{
			qncNiL1E2Rj = value;
		}
	}

	public List<EdgeRange> Ranges
	{
		[CompilerGenerated]
		get
		{
			return dGENiCjLmCo;
		}
		[CompilerGenerated]
		set
		{
			dGENiCjLmCo = value;
		}
	}

	public EdgeRebarZone HgGNin72gHQ()
	{
		return new EdgeRebarZone
		{
			Name = Name,
			Diameter = Diameter,
			Spacing = Spacing,
			PickMode = PickMode,
			Ranges = Ranges.Select((EdgeRange r) => r.N2KNCFVHUrf()).ToList()
		};
	}

	public override string ToString()
	{
		return $"{Name}: Ø{Diameter:g}a{Spacing:g}";
	}

	internal static bool X4RCde6qWuhVAj2aR8Ll()
	{
		return nQue4V6qSKx96nVSZHZC == null;
	}
}

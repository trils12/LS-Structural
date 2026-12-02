using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public sealed class FixedBaseBoltSizePreset
{
	[CompilerGenerated]
	private string rTOx0gkQJUf;

	[CompilerGenerated]
	private double bn3x0amKqR9;

	[CompilerGenerated]
	private double Ijex0KnXOde;

	internal static object okXvYF6m2CXJxNSpb3eD;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return rTOx0gkQJUf;
		}
		[CompilerGenerated]
		set
		{
			rTOx0gkQJUf = value;
		}
	}

	public double DiameterMm
	{
		[CompilerGenerated]
		get
		{
			return bn3x0amKqR9;
		}
		[CompilerGenerated]
		set
		{
			bn3x0amKqR9 = value;
		}
	}

	public double AsaMm2
	{
		[CompilerGenerated]
		get
		{
			return Ijex0KnXOde;
		}
		[CompilerGenerated]
		set
		{
			Ijex0KnXOde = value;
		}
	}

	public string DisplayText => $"{Name} (Asa = {AsaMm2:0} mm²)";

	internal static bool GHse5Q6mfxEsohbacqJs()
	{
		return okXvYF6m2CXJxNSpb3eD == null;
	}
}

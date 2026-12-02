using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public class SteelBeamSectionPreset
{
	[CompilerGenerated]
	private string o5QxYfRUJMK = string.Empty;

	[CompilerGenerated]
	private string EYbxYILNETm = string.Empty;

	[CompilerGenerated]
	private SteelBeamSectionKind R7MxYyqTvpo;

	[CompilerGenerated]
	private double IqYxYSAh86M;

	[CompilerGenerated]
	private double ocGxYWjytTS;

	[CompilerGenerated]
	private double FU5xY8kr14h;

	[CompilerGenerated]
	private double O4NxY5ZPZ4P;

	internal static object uWBh2v6ZKVi8DpNsKSVV;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return o5QxYfRUJMK;
		}
		[CompilerGenerated]
		set
		{
			o5QxYfRUJMK = value;
		}
	}

	public string Group
	{
		[CompilerGenerated]
		get
		{
			return EYbxYILNETm;
		}
		[CompilerGenerated]
		set
		{
			EYbxYILNETm = value;
		}
	}

	public SteelBeamSectionKind SectionKind
	{
		[CompilerGenerated]
		get
		{
			return R7MxYyqTvpo;
		}
		[CompilerGenerated]
		set
		{
			R7MxYyqTvpo = value;
		}
	}

	public double HeightMm
	{
		[CompilerGenerated]
		get
		{
			return IqYxYSAh86M;
		}
		[CompilerGenerated]
		set
		{
			IqYxYSAh86M = value;
		}
	}

	public double FlangeWidthMm
	{
		[CompilerGenerated]
		get
		{
			return ocGxYWjytTS;
		}
		[CompilerGenerated]
		set
		{
			ocGxYWjytTS = value;
		}
	}

	public double WebThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return FU5xY8kr14h;
		}
		[CompilerGenerated]
		set
		{
			FU5xY8kr14h = value;
		}
	}

	public double FlangeThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return O4NxY5ZPZ4P;
		}
		[CompilerGenerated]
		set
		{
			O4NxY5ZPZ4P = value;
		}
	}

	public string DisplayText => $"{Name} ({HeightMm:0}x{FlangeWidthMm:0}x{WebThicknessMm:0.#}x{FlangeThicknessMm:0.#})";

	public override string ToString()
	{
		return DisplayText;
	}

	internal static bool SeUvX86ZEwvudNKqKZEL()
	{
		return uWBh2v6ZKVi8DpNsKSVV == null;
	}
}

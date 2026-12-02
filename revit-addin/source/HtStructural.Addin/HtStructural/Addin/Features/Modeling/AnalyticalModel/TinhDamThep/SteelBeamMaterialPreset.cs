using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public class SteelBeamMaterialPreset
{
	[CompilerGenerated]
	private string qIVxYGjcJ6T = string.Empty;

	[CompilerGenerated]
	private string nLKxYhRm5Mw = string.Empty;

	[CompilerGenerated]
	private double ov7xYwPKLcK;

	[CompilerGenerated]
	private double G94xYQss1nU;

	[CompilerGenerated]
	private double r2XxY6Xs44L;

	[CompilerGenerated]
	private double ifHxYrTPH2x;

	[CompilerGenerated]
	private double KpqxYXwyrkn;

	internal static object BRecRX6ZqewtqbKtRhEi;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return qIVxYGjcJ6T;
		}
		[CompilerGenerated]
		set
		{
			qIVxYGjcJ6T = value;
		}
	}

	public string Standard
	{
		[CompilerGenerated]
		get
		{
			return nLKxYhRm5Mw;
		}
		[CompilerGenerated]
		set
		{
			nLKxYhRm5Mw = value;
		}
	}

	public double FyMpa
	{
		[CompilerGenerated]
		get
		{
			return ov7xYwPKLcK;
		}
		[CompilerGenerated]
		set
		{
			ov7xYwPKLcK = value;
		}
	}

	public double FuMpa
	{
		[CompilerGenerated]
		get
		{
			return G94xYQss1nU;
		}
		[CompilerGenerated]
		set
		{
			G94xYQss1nU = value;
		}
	}

	public double ElasticModulusMpa
	{
		[CompilerGenerated]
		get
		{
			return r2XxY6Xs44L;
		}
		[CompilerGenerated]
		set
		{
			r2XxY6Xs44L = value;
		}
	}

	public double GammaM
	{
		[CompilerGenerated]
		get
		{
			return ifHxYrTPH2x;
		}
		[CompilerGenerated]
		set
		{
			ifHxYrTPH2x = value;
		}
	}

	public double GammaC
	{
		[CompilerGenerated]
		get
		{
			return KpqxYXwyrkn;
		}
		[CompilerGenerated]
		set
		{
			KpqxYXwyrkn = value;
		}
	}

	public string DisplayText
	{
		get
		{
			if (string.IsNullOrEmpty(Standard))
			{
				return Name;
			}
			return $"{Name} ({Standard} - fy={FyMpa:0} MPa)";
		}
	}

	public override string ToString()
	{
		return DisplayText;
	}

	internal static bool HPnQuq6ZgfVpP4wP8USr()
	{
		return BRecRX6ZqewtqbKtRhEi == null;
	}
}

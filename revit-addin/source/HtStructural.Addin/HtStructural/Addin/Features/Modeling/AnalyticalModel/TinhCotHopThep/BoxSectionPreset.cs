using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public sealed class BoxSectionPreset
{
	[CompilerGenerated]
	private string G2n9erGQTF6 = string.Empty;

	[CompilerGenerated]
	private string XUR9eXCfBeQ = string.Empty;

	[CompilerGenerated]
	private double G379e0IKYCm;

	[CompilerGenerated]
	private double RHJ9e2XxJZu;

	[CompilerGenerated]
	private double lmK9efpdhrm;

	[CompilerGenerated]
	private double Kf59eIdHm7t;

	private static object G0IGq7QAtR0U6RYDrlYQ;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return G2n9erGQTF6;
		}
		[CompilerGenerated]
		set
		{
			G2n9erGQTF6 = value;
		}
	}

	public string Group
	{
		[CompilerGenerated]
		get
		{
			return XUR9eXCfBeQ;
		}
		[CompilerGenerated]
		set
		{
			XUR9eXCfBeQ = value;
		}
	}

	public double HeightMm
	{
		[CompilerGenerated]
		get
		{
			return G379e0IKYCm;
		}
		[CompilerGenerated]
		set
		{
			G379e0IKYCm = value;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return RHJ9e2XxJZu;
		}
		[CompilerGenerated]
		set
		{
			RHJ9e2XxJZu = value;
		}
	}

	public double WebThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return lmK9efpdhrm;
		}
		[CompilerGenerated]
		set
		{
			lmK9efpdhrm = value;
		}
	}

	public double FlangeThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return Kf59eIdHm7t;
		}
		[CompilerGenerated]
		set
		{
			Kf59eIdHm7t = value;
		}
	}

	public string DisplayText => $"{Name} ({HeightMm}x{WidthMm}x{WebThicknessMm}x{FlangeThicknessMm})";

	internal static bool U7bBb6QAzHVxfdRDtVAT()
	{
		return G0IGq7QAtR0U6RYDrlYQ == null;
	}
}

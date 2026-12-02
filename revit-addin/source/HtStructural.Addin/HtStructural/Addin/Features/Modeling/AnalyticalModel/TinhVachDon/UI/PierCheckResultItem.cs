using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class PierCheckResultItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string RvMjz9LZNvH = string.Empty;

	[CompilerGenerated]
	private string cS6jzxffpu5 = string.Empty;

	[CompilerGenerated]
	private string tfajzmBdCCU = string.Empty;

	[CompilerGenerated]
	private string HiQjzjHah7D = string.Empty;

	[CompilerGenerated]
	private string BnvjzNfgAjT = string.Empty;

	[CompilerGenerated]
	private double YaBjzcjelXm;

	[CompilerGenerated]
	private double DOSjzTnyveo;

	[CompilerGenerated]
	private double Hl5jz3lNrhE;

	[CompilerGenerated]
	private double nvDjzZhu802;

	[CompilerGenerated]
	private double W9qjzPciFFN;

	[CompilerGenerated]
	private double IKBjzRfA1xa;

	[CompilerGenerated]
	private double RZHjzJJN4o5;

	[CompilerGenerated]
	private bool BLbjzDjjM2v;

	[CompilerGenerated]
	private bool KUUjzbyeKqi;

	[CompilerGenerated]
	private bool Drdjzv1Rntt;

	internal static object q0ftdT67AQ7AFAtxKIFK;

	public string PierName
	{
		[CompilerGenerated]
		get
		{
			return RvMjz9LZNvH;
		}
		[CompilerGenerated]
		set
		{
			RvMjz9LZNvH = value;
		}
	}

	public string Story
	{
		[CompilerGenerated]
		get
		{
			return cS6jzxffpu5;
		}
		[CompilerGenerated]
		set
		{
			cS6jzxffpu5 = value;
		}
	}

	public string ShapeName
	{
		[CompilerGenerated]
		get
		{
			return tfajzmBdCCU;
		}
		[CompilerGenerated]
		set
		{
			tfajzmBdCCU = value;
		}
	}

	public string RebarInfo
	{
		[CompilerGenerated]
		get
		{
			return HiQjzjHah7D;
		}
		[CompilerGenerated]
		set
		{
			HiQjzjHah7D = value;
		}
	}

	public string GoverningCombo
	{
		[CompilerGenerated]
		get
		{
			return BnvjzNfgAjT;
		}
		[CompilerGenerated]
		set
		{
			BnvjzNfgAjT = value;
		}
	}

	public double DemandN
	{
		[CompilerGenerated]
		get
		{
			return YaBjzcjelXm;
		}
		[CompilerGenerated]
		set
		{
			YaBjzcjelXm = value;
		}
	}

	public double DemandMx
	{
		[CompilerGenerated]
		get
		{
			return DOSjzTnyveo;
		}
		[CompilerGenerated]
		set
		{
			DOSjzTnyveo = value;
		}
	}

	public double DemandMy
	{
		[CompilerGenerated]
		get
		{
			return Hl5jz3lNrhE;
		}
		[CompilerGenerated]
		set
		{
			Hl5jz3lNrhE = value;
		}
	}

	public double CapacityN
	{
		[CompilerGenerated]
		get
		{
			return nvDjzZhu802;
		}
		[CompilerGenerated]
		set
		{
			nvDjzZhu802 = value;
		}
	}

	public double CapacityMt
	{
		[CompilerGenerated]
		get
		{
			return W9qjzPciFFN;
		}
		[CompilerGenerated]
		set
		{
			W9qjzPciFFN = value;
		}
	}

	public double MaxCapacityFactor
	{
		[CompilerGenerated]
		get
		{
			return IKBjzRfA1xa;
		}
		[CompilerGenerated]
		set
		{
			IKBjzRfA1xa = value;
		}
	}

	public double MaxSeismicNu
	{
		[CompilerGenerated]
		get
		{
			return RZHjzJJN4o5;
		}
		[CompilerGenerated]
		set
		{
			RZHjzJJN4o5 = value;
		}
	}

	public bool IsOverallPassed
	{
		[CompilerGenerated]
		get
		{
			return BLbjzDjjM2v;
		}
		[CompilerGenerated]
		set
		{
			BLbjzDjjM2v = value;
		}
	}

	public bool IsCfPassed
	{
		[CompilerGenerated]
		get
		{
			return KUUjzbyeKqi;
		}
		[CompilerGenerated]
		set
		{
			KUUjzbyeKqi = value;
		}
	}

	public bool IsNuPassed
	{
		[CompilerGenerated]
		get
		{
			return Drdjzv1Rntt;
		}
		[CompilerGenerated]
		set
		{
			Drdjzv1Rntt = value;
		}
	}

	public string StatusDetail
	{
		get
		{
			if (!IsCfPassed || !IsNuPassed)
			{
				if (IsCfPassed || IsNuPassed)
				{
					if (IsNuPassed)
					{
						return "VƯỢT CF (Uốn)";
					}
					return "VƯỢT ν (Nén)";
				}
				return "VƯỢT CẢ 2";
			}
			return "ĐẠT";
		}
	}

	public string StatusText => StatusDetail;

	public event PropertyChangedEventHandler? PropertyChanged;

	internal static bool zlctCd67Flq41uFOxtyC()
	{
		return q0ftdT67AQ7AFAtxKIFK == null;
	}
}

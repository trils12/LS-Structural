using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class LinkTypeSummaryItem : INotifyPropertyChanged
{
	private bool FEtMVTxBiHc = true;

	[CompilerGenerated]
	private string CwsMV3LW9oO = string.Empty;

	[CompilerGenerated]
	private string WuQMVZkM9jQ = string.Empty;

	[CompilerGenerated]
	private string YErMVPXLwFe = string.Empty;

	[CompilerGenerated]
	private string MayMVRC7lCP = string.Empty;

	[CompilerGenerated]
	private int i33MVJYsdjU;

	[CompilerGenerated]
	private double K6BMVDrJLy7;

	[CompilerGenerated]
	private double JSXMVbjjinP;

	[CompilerGenerated]
	private double jxvMVvH9KrZ;

	private static object BHFIE7QyZ4SaoYpLHhPK;

	public string Category
	{
		[CompilerGenerated]
		get
		{
			return CwsMV3LW9oO;
		}
		[CompilerGenerated]
		set
		{
			CwsMV3LW9oO = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return WuQMVZkM9jQ;
		}
		[CompilerGenerated]
		set
		{
			WuQMVZkM9jQ = value;
		}
	}

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return YErMVPXLwFe;
		}
		[CompilerGenerated]
		set
		{
			YErMVPXLwFe = value;
		}
	}

	public string DimensionsText
	{
		[CompilerGenerated]
		get
		{
			return MayMVRC7lCP;
		}
		[CompilerGenerated]
		set
		{
			MayMVRC7lCP = value;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return i33MVJYsdjU;
		}
		[CompilerGenerated]
		set
		{
			i33MVJYsdjU = value;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return K6BMVDrJLy7;
		}
		[CompilerGenerated]
		set
		{
			K6BMVDrJLy7 = value;
		}
	}

	public double DepthMm
	{
		[CompilerGenerated]
		get
		{
			return JSXMVbjjinP;
		}
		[CompilerGenerated]
		set
		{
			JSXMVbjjinP = value;
		}
	}

	public double ThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return jxvMVvH9KrZ;
		}
		[CompilerGenerated]
		set
		{
			jxvMVvH9KrZ = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return FEtMVTxBiHc;
		}
		set
		{
			if (FEtMVTxBiHc != value)
			{
				FEtMVTxBiHc = value;
				P0VMVct21Ul("IsSelected");
			}
		}
	}

	public string DisplayText
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(DimensionsText))
			{
				return $"{TypeName} [{DimensionsText}] ({Count})";
			}
			return $"{TypeName} ({Count})";
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void P0VMVct21Ul([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool R2WR6nQyPSRrGGil7hGl()
	{
		return BHFIE7QyZ4SaoYpLHhPK == null;
	}
}

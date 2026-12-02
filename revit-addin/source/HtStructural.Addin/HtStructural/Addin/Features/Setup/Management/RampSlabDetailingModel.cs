using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.Management;

public class RampSlabDetailingModel : ObservableObject
{
	private string QOunutmSwLK = "Default";

	[CompilerGenerated]
	private ObservableCollection<RampSlabInfo> GsCnuzSl1rf = new ObservableCollection<RampSlabInfo>();

	private RampSlabInfo tu0n1VqY7k9;

	private double hCrn1n8ZkEb = 25.0;

	private double jbtn1seWAAV = 25.0;

	private double oDdn1HGfTnR = 50.0;

	private double SqYn1UhOaks = 40.0;

	private double Hd7n1LgE1vr = 50.0;

	private bool Nibn1CLxSei = true;

	private string m4Cn1i1iAlG = "Đai chữ C";

	[CompilerGenerated]
	private readonly string[] rlAn1eSAaVS = new string[2] { "Đai chữ C", "Thép chân chó" };

	private string cwSn1l9Hhrm = "D10";

	private double YU7n1MiN8Ii = 600.0;

	private double aHNn19WvXSx = 600.0;

	private double hgqn1xCYJ0X = 200.0;

	private double CfPn1mAectR = 150.0;

	private bool A1dn1jKNXfD = true;

	private double bqNn1NQNkdf = 150.0;

	private string AjMn1cTSuwr = "Thép Sàn Ram Dốc";

	internal static object yV5OVjhdP3AYuTslamIk;

	public string ConfigName
	{
		get
		{
			return QOunutmSwLK;
		}
		set
		{
			QOunutmSwLK = value;
			OnPropertyChanged("ConfigName");
		}
	}

	[JsonIgnore]
	public ObservableCollection<RampSlabInfo> SelectedSlabs
	{
		[CompilerGenerated]
		get
		{
			return GsCnuzSl1rf;
		}
		[CompilerGenerated]
		set
		{
			GsCnuzSl1rf = value;
		}
	}

	[JsonIgnore]
	public RampSlabInfo CurrentSlab
	{
		get
		{
			return tu0n1VqY7k9;
		}
		set
		{
			tu0n1VqY7k9 = value;
			OnPropertyChanged("CurrentSlab");
		}
	}

	public double TopCover
	{
		get
		{
			return hCrn1n8ZkEb;
		}
		set
		{
			hCrn1n8ZkEb = value;
			OnPropertyChanged("TopCover");
		}
	}

	public double BottomCover
	{
		get
		{
			return jbtn1seWAAV;
		}
		set
		{
			jbtn1seWAAV = value;
			OnPropertyChanged("BottomCover");
		}
	}

	public double SideCover
	{
		get
		{
			return oDdn1HGfTnR;
		}
		set
		{
			oDdn1HGfTnR = value;
			OnPropertyChanged("SideCover");
		}
	}

	public double AnchorageMultiplier
	{
		get
		{
			return SqYn1UhOaks;
		}
		set
		{
			SqYn1UhOaks = value;
			OnPropertyChanged("AnchorageMultiplier");
		}
	}

	public double StartEndOffset
	{
		get
		{
			return Hd7n1LgE1vr;
		}
		set
		{
			Hd7n1LgE1vr = value;
			OnPropertyChanged("StartEndOffset");
		}
	}

	public bool IsCreateUBar
	{
		get
		{
			return Nibn1CLxSei;
		}
		set
		{
			Nibn1CLxSei = value;
			OnPropertyChanged("IsCreateUBar");
		}
	}

	public string SpacerType
	{
		get
		{
			return m4Cn1i1iAlG;
		}
		set
		{
			m4Cn1i1iAlG = value;
			OnPropertyChanged("SpacerType");
		}
	}

	public string[] SpacerTypes
	{
		[CompilerGenerated]
		get
		{
			return rlAn1eSAaVS;
		}
	}

	public string UBarDiameter
	{
		get
		{
			return cwSn1l9Hhrm;
		}
		set
		{
			cwSn1l9Hhrm = value;
			OnPropertyChanged("UBarDiameter");
		}
	}

	public double UBarSpacingL
	{
		get
		{
			return YU7n1MiN8Ii;
		}
		set
		{
			YU7n1MiN8Ii = value;
			OnPropertyChanged("UBarSpacingL");
		}
	}

	public double UBarSpacingW
	{
		get
		{
			return aHNn19WvXSx;
		}
		set
		{
			aHNn19WvXSx = value;
			OnPropertyChanged("UBarSpacingW");
		}
	}

	public double UBarLegLength
	{
		get
		{
			return hgqn1xCYJ0X;
		}
		set
		{
			hgqn1xCYJ0X = value;
			OnPropertyChanged("UBarLegLength");
		}
	}

	public double HatTopWidth
	{
		get
		{
			return CfPn1mAectR;
		}
		set
		{
			CfPn1mAectR = value;
			OnPropertyChanged("HatTopWidth");
		}
	}

	public bool AutoCalcChairHeight
	{
		get
		{
			return A1dn1jKNXfD;
		}
		set
		{
			A1dn1jKNXfD = value;
			OnPropertyChanged("AutoCalcChairHeight");
			if (value)
			{
				E46nuYYgcmN();
			}
		}
	}

	public double ChairHeight
	{
		get
		{
			return bqNn1NQNkdf;
		}
		set
		{
			bqNn1NQNkdf = value;
			OnPropertyChanged("ChairHeight");
		}
	}

	public string Comments
	{
		get
		{
			return AjMn1cTSuwr;
		}
		set
		{
			AjMn1cTSuwr = value;
			OnPropertyChanged("Comments");
		}
	}

	public void E46nuYYgcmN()
	{
		if (A1dn1jKNXfD && CurrentSlab != null)
		{
			double num = ((CurrentSlab.Thickness <= 0.0) ? 200.0 : CurrentSlab.Thickness);
			double num2 = OGhnud6hJv7(CurrentSlab.TopMainBarDiameter, 14.0);
			double num3 = OGhnud6hJv7(CurrentSlab.BotMainBarDiameter, 14.0);
			double num4 = OGhnud6hJv7(CurrentSlab.DistBarDiameter, 10.0);
			double num5 = num2 + num4;
			double num6 = num3 + num4;
			ChairHeight = Math.Max(40.0, num - TopCover - BottomCover - num5 - num6);
		}
	}

	private double OGhnud6hJv7(string string_5, double double_10)
	{
		if (!string.IsNullOrEmpty(string_5))
		{
			if (double.TryParse(new string(string_5.Where((char c) => char.IsDigit(c) || c == '.').ToArray()), out var result))
			{
				return result;
			}
			return double_10;
		}
		return double_10;
	}

	public double q6nnupoHabh(string string_5)
	{
		if (!string.IsNullOrEmpty(string_5))
		{
			if (!double.TryParse(new string(string_5.Where((char c) => char.IsDigit(c) || c == '.').ToArray()), out var result))
			{
				return 0.0;
			}
			return AnchorageMultiplier * result;
		}
		return 0.0;
	}

	internal static bool gqdE7khdRYdwZrQNswuf()
	{
		return yV5OVjhdP3AYuTslamIk == null;
	}
}

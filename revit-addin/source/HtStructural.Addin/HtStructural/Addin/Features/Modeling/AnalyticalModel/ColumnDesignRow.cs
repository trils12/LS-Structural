using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ColumnDesignRow : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string brBNQffBkVw = string.Empty;

	[CompilerGenerated]
	private string HIhNQI67D5h = string.Empty;

	[CompilerGenerated]
	private int gXpNQym5VjK = 1;

	[CompilerGenerated]
	private string DYENQSXlMBw = string.Empty;

	[CompilerGenerated]
	private double p00NQWx4Hcg;

	[CompilerGenerated]
	private int xnFNQ8hd58x;

	[CompilerGenerated]
	private int IBMNQ5j3R0h;

	private double HxUNQuj5kEk;

	private double rcYNQ1YnuUv;

	[CompilerGenerated]
	private string ckZNQ7NdrtX = "Bot";

	[CompilerGenerated]
	private string grYNQOnwamI = string.Empty;

	[CompilerGenerated]
	private double UVyNQqTA6T4;

	[CompilerGenerated]
	private double RjmNQgWWghL;

	[CompilerGenerated]
	private double PkqNQaH5c9l;

	[CompilerGenerated]
	private double O18NQKt2MW8;

	[CompilerGenerated]
	private double CgFNQEfnCuD;

	[CompilerGenerated]
	private double hpvNQ4pd7ye;

	private string amANQolcOHo = string.Empty;

	private string fcWNQkxkr38 = "2x2";

	private double zS7NQAJbGQi = 18.0;

	private double aNwNQFSVylE;

	private string nhcNQYt7eee = "1.50%";

	private double OtiNQd2axrW = 1.0;

	[CompilerGenerated]
	private string w19NQp7oKyM = "Cột giữa";

	private bool RnENQtYhEyd;

	[CompilerGenerated]
	private List<string> jlTNQzaBlYg = new List<string>();

	[CompilerGenerated]
	private Action<ColumnDesignRow, string>? GkQN6Vdj51i;

	private string aUYN6nMpCMR = string.Empty;

	private string CR5N6sNcncX = "d8a100/200";

	[CompilerGenerated]
	private int l20N6HDRXqy = 2;

	[CompilerGenerated]
	private int JwtN6UxyCvI = 100;

	[CompilerGenerated]
	private int nuMN6LDAIaD = 200;

	[CompilerGenerated]
	private double lE2N6CJtIhJ = 8.0;

	[CompilerGenerated]
	private string uDUN6iqIRNZ = string.Empty;

	[CompilerGenerated]
	private readonly ObservableCollection<CheckResult> fyLN6ehCKZU = new ObservableCollection<CheckResult>();

	private string jW7N6llfKrf = "PASS";

	private string UVwN6MHchdU = string.Empty;

	private static object IVTHuf6ku3gxokhWTLxQ;

	public string GroupName
	{
		[CompilerGenerated]
		get
		{
			return brBNQffBkVw;
		}
		[CompilerGenerated]
		set
		{
			brBNQffBkVw = value;
		}
	}

	public string ElementName
	{
		[CompilerGenerated]
		get
		{
			return HIhNQI67D5h;
		}
		[CompilerGenerated]
		set
		{
			HIhNQI67D5h = value;
		}
	}

	public int Story
	{
		[CompilerGenerated]
		get
		{
			return gXpNQym5VjK;
		}
		[CompilerGenerated]
		set
		{
			gXpNQym5VjK = value;
		}
	}

	public string Section
	{
		[CompilerGenerated]
		get
		{
			return DYENQSXlMBw;
		}
		[CompilerGenerated]
		set
		{
			DYENQSXlMBw = value;
		}
	}

	public double Height
	{
		[CompilerGenerated]
		get
		{
			return p00NQWx4Hcg;
		}
		[CompilerGenerated]
		set
		{
			p00NQWx4Hcg = value;
		}
	}

	public int RevitId
	{
		[CompilerGenerated]
		get
		{
			return xnFNQ8hd58x;
		}
		[CompilerGenerated]
		set
		{
			xnFNQ8hd58x = value;
		}
	}

	public int ColumnId
	{
		[CompilerGenerated]
		get
		{
			return IBMNQ5j3R0h;
		}
		[CompilerGenerated]
		set
		{
			IBMNQ5j3R0h = value;
		}
	}

	public double WidthMm
	{
		get
		{
			if (HxUNQuj5kEk <= 0.0)
			{
				NNJNQ01S8V5();
				if (!(HxUNQuj5kEk <= 0.0))
				{
					return HxUNQuj5kEk;
				}
				return 300.0;
			}
			return HxUNQuj5kEk;
		}
		set
		{
			HxUNQuj5kEk = value;
		}
	}

	public double DepthMm
	{
		get
		{
			if (rcYNQ1YnuUv <= 0.0)
			{
				NNJNQ01S8V5();
				if (!(rcYNQ1YnuUv <= 0.0))
				{
					return rcYNQ1YnuUv;
				}
				return 300.0;
			}
			return rcYNQ1YnuUv;
		}
		set
		{
			rcYNQ1YnuUv = value;
		}
	}

	public string StationName
	{
		[CompilerGenerated]
		get
		{
			return ckZNQ7NdrtX;
		}
		[CompilerGenerated]
		set
		{
			ckZNQ7NdrtX = value;
		}
	}

	public string GoverningCombo
	{
		[CompilerGenerated]
		get
		{
			return grYNQOnwamI;
		}
		[CompilerGenerated]
		set
		{
			grYNQOnwamI = value;
		}
	}

	public double AxialN
	{
		[CompilerGenerated]
		get
		{
			return UVyNQqTA6T4;
		}
		[CompilerGenerated]
		set
		{
			UVyNQqTA6T4 = value;
		}
	}

	public double MomentMx
	{
		[CompilerGenerated]
		get
		{
			return RjmNQgWWghL;
		}
		[CompilerGenerated]
		set
		{
			RjmNQgWWghL = value;
		}
	}

	public double MomentMy
	{
		[CompilerGenerated]
		get
		{
			return PkqNQaH5c9l;
		}
		[CompilerGenerated]
		set
		{
			PkqNQaH5c9l = value;
		}
	}

	public double ShearVx
	{
		[CompilerGenerated]
		get
		{
			return O18NQKt2MW8;
		}
		[CompilerGenerated]
		set
		{
			O18NQKt2MW8 = value;
		}
	}

	public double ShearVy
	{
		[CompilerGenerated]
		get
		{
			return CgFNQEfnCuD;
		}
		[CompilerGenerated]
		set
		{
			CgFNQEfnCuD = value;
		}
	}

	public double Vmax
	{
		[CompilerGenerated]
		get
		{
			return hpvNQ4pd7ye;
		}
		[CompilerGenerated]
		set
		{
			hpvNQ4pd7ye = value;
		}
	}

	public string RebarChosenCol
	{
		get
		{
			return amANQolcOHo;
		}
		set
		{
			if (amANQolcOHo != value)
			{
				amANQolcOHo = value;
				TBeNQXiji64("RebarChosenCol");
				TBeNQXiji64("SelectedRebarOption");
			}
		}
	}

	public string PatternNxNy
	{
		get
		{
			return fcWNQkxkr38;
		}
		set
		{
			if (fcWNQkxkr38 != value)
			{
				fcWNQkxkr38 = value;
				TBeNQXiji64("PatternNxNy");
				TBeNQXiji64("SelectedRebarOption");
			}
		}
	}

	public double BarDiameter
	{
		get
		{
			return zS7NQAJbGQi;
		}
		set
		{
			if (Math.Abs(zS7NQAJbGQi - value) > 1E-09)
			{
				zS7NQAJbGQi = value;
				TBeNQXiji64("BarDiameter");
			}
		}
	}

	public double TotalSteelArea
	{
		get
		{
			return aNwNQFSVylE;
		}
		set
		{
			if (Math.Abs(aNwNQFSVylE - value) > 1E-09)
			{
				aNwNQFSVylE = value;
				TBeNQXiji64("TotalSteelArea");
			}
		}
	}

	public string RatioMu
	{
		get
		{
			return nhcNQYt7eee;
		}
		set
		{
			if (nhcNQYt7eee != value)
			{
				nhcNQYt7eee = value;
				TBeNQXiji64("RatioMu");
			}
		}
	}

	public double SafetyFactorFS
	{
		get
		{
			return OtiNQd2axrW;
		}
		set
		{
			if (Math.Abs(OtiNQd2axrW - value) > 1E-09)
			{
				OtiNQd2axrW = value;
				TBeNQXiji64("SafetyFactorFS");
			}
		}
	}

	public string ColumnRole
	{
		[CompilerGenerated]
		get
		{
			return w19NQp7oKyM;
		}
		[CompilerGenerated]
		set
		{
			w19NQp7oKyM = value;
		}
	}

	public bool IsManualOverride
	{
		get
		{
			return RnENQtYhEyd;
		}
		set
		{
			if (RnENQtYhEyd != value)
			{
				RnENQtYhEyd = value;
				TBeNQXiji64("IsManualOverride");
			}
		}
	}

	public List<string> AvailableRebarOptions
	{
		[CompilerGenerated]
		get
		{
			return jlTNQzaBlYg;
		}
		[CompilerGenerated]
		set
		{
			jlTNQzaBlYg = value;
		}
	}

	public Action<ColumnDesignRow, string>? OnManualRebarSelected
	{
		[CompilerGenerated]
		get
		{
			return GkQN6Vdj51i;
		}
		[CompilerGenerated]
		set
		{
			GkQN6Vdj51i = value;
		}
	}

	public string SelectedRebarOption
	{
		get
		{
			if (string.IsNullOrEmpty(aUYN6nMpCMR))
			{
				if (string.IsNullOrEmpty(RebarChosenCol))
				{
					return string.Empty;
				}
				return RebarChosenCol + " (" + PatternNxNy + ")";
			}
			return aUYN6nMpCMR;
		}
		set
		{
			string selectedRebarOption = SelectedRebarOption;
			string text = value ?? string.Empty;
			if (string.Equals(selectedRebarOption, text, StringComparison.Ordinal))
			{
				if (!string.Equals(aUYN6nMpCMR, text, StringComparison.Ordinal))
				{
					aUYN6nMpCMR = text;
					TBeNQXiji64("SelectedRebarOption");
				}
				return;
			}
			aUYN6nMpCMR = text;
			TBeNQXiji64("SelectedRebarOption");
			if (!string.IsNullOrEmpty(text))
			{
				OnManualRebarSelected?.Invoke(this, text);
			}
		}
	}

	public string StirrupAsw
	{
		get
		{
			return CR5N6sNcncX;
		}
		set
		{
			if (CR5N6sNcncX != value)
			{
				CR5N6sNcncX = value;
				TBeNQXiji64("StirrupAsw");
			}
		}
	}

	public int StirrupBranches
	{
		[CompilerGenerated]
		get
		{
			return l20N6HDRXqy;
		}
		[CompilerGenerated]
		set
		{
			l20N6HDRXqy = value;
		}
	}

	public int StirrupSpacingSupport
	{
		[CompilerGenerated]
		get
		{
			return JwtN6UxyCvI;
		}
		[CompilerGenerated]
		set
		{
			JwtN6UxyCvI = value;
		}
	}

	public int StirrupSpacingSpan
	{
		[CompilerGenerated]
		get
		{
			return nuMN6LDAIaD;
		}
		[CompilerGenerated]
		set
		{
			nuMN6LDAIaD = value;
		}
	}

	public double StirrupDiameter
	{
		[CompilerGenerated]
		get
		{
			return lE2N6CJtIhJ;
		}
		[CompilerGenerated]
		set
		{
			lE2N6CJtIhJ = value;
		}
	}

	public string StirrupRecommendation
	{
		[CompilerGenerated]
		get
		{
			return uDUN6iqIRNZ;
		}
		[CompilerGenerated]
		set
		{
			uDUN6iqIRNZ = value;
		}
	}

	public ObservableCollection<CheckResult> Checklist
	{
		[CompilerGenerated]
		get
		{
			return fyLN6ehCKZU;
		}
	}

	public string Status
	{
		get
		{
			return jW7N6llfKrf;
		}
		set
		{
			if (jW7N6llfKrf != value)
			{
				jW7N6llfKrf = value;
				TBeNQXiji64("Status");
			}
		}
	}

	public string Note
	{
		get
		{
			return UVwN6MHchdU;
		}
		set
		{
			if (UVwN6MHchdU != value)
			{
				UVwN6MHchdU = value;
				TBeNQXiji64("Note");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void TBeNQXiji64([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	private void NNJNQ01S8V5()
	{
		if (string.IsNullOrEmpty(Section))
		{
			return;
		}
		try
		{
			string[] array = Section.ToLower().Replace("c", "").Replace("cot", "")
				.Trim()
				.Split(new char[3] { 'x', '*', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 2 && double.TryParse(array[0], out var result) && double.TryParse(array[1], out var result2))
			{
				HxUNQuj5kEk = result;
				rcYNQ1YnuUv = result2;
			}
		}
		catch
		{
		}
	}

	public void LO3NQ2KfCZS(string string_14)
	{
		aUYN6nMpCMR = string_14 ?? string.Empty;
		TBeNQXiji64("SelectedRebarOption");
	}

	internal static bool tAqc0h6k1utH3OClIwj8()
	{
		return IVTHuf6ku3gxokhWTLxQ == null;
	}
}

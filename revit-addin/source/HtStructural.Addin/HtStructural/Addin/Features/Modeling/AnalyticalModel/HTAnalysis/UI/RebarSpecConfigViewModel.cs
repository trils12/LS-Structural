using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public class RebarSpecConfigViewModel : INotifyPropertyChanged
{
	private readonly RebarSpecConfig C2qNobDBK6I;

	private string JcUNovZG6HZ = "COLUMN_WALL";

	[CompilerGenerated]
	private readonly List<SelectableIntOption> Of0NoBYOqyj = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> a5pNoG7Z8fI = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> H1oNohfd3hu = new List<SelectableIntOption>();

	private double bqeNowZlo3Q = 0.4;

	private double NbmNoQhhlyk = 3.0;

	[CompilerGenerated]
	private readonly List<SelectableIntOption> i7BNo6mYrtO = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> huYNorTFe4X = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> E8ONoXBdJQC = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> E1uNo0kwdar = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> iTsNo2sU83f = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> lJmNof0aP47 = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> buFNoIn2ncN = new List<SelectableIntOption>();

	private bool mxxNoyRmaHA = true;

	private bool rpWNoScHIRA = true;

	private double f0DNoWm2jjZ = 1.05;

	[CompilerGenerated]
	private readonly List<SelectableIntOption> wC7No8MoyQ8 = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> TwCNo58Qj6O = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> mJ7Nou7jFMk = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> Qi7No1beJf3 = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> tEUNo75F2uB = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> OyFNoOMhbaM = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> DCFNoq0YXnR = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> B4XNogQem6E = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> C7HNoaN9S0A = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> k1jNoK2uVwE = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> OhtNoEr0718 = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly ICommand P5gNo42LIIo;

	internal static object TLmvyZ6pRFnJuRjbAS4w;

	public string SelectedElement
	{
		get
		{
			return JcUNovZG6HZ;
		}
		set
		{
			if (JcUNovZG6HZ != value)
			{
				JcUNovZG6HZ = value;
				OnPropertyChanged("SelectedElement");
				OnPropertyChanged("IsColumnWallVisible");
				OnPropertyChanged("IsBeamVisible");
				OnPropertyChanged("IsSlabVisible");
				OnPropertyChanged("IsFoundationBeamVisible");
				OnPropertyChanged("IsStripSlabVisible");
				OnPropertyChanged("IsPileCapVisible");
			}
		}
	}

	public bool IsColumnWallVisible => SelectedElement == "COLUMN_WALL";

	public bool IsBeamVisible => SelectedElement == "BEAM";

	public bool IsSlabVisible => SelectedElement == "SLAB";

	public bool IsFoundationBeamVisible => SelectedElement == "FOUNDATION_BEAM";

	public bool IsStripSlabVisible => SelectedElement == "STRIP_SLAB";

	public bool IsPileCapVisible => SelectedElement == "PILE_CAP";

	public List<SelectableIntOption> ColumnLongitudinalDiameters
	{
		[CompilerGenerated]
		get
		{
			return Of0NoBYOqyj;
		}
	}

	public List<SelectableIntOption> ColumnStirrupDiameters
	{
		[CompilerGenerated]
		get
		{
			return a5pNoG7Z8fI;
		}
	}

	public List<SelectableIntOption> ColumnStirrupSpacings
	{
		[CompilerGenerated]
		get
		{
			return H1oNohfd3hu;
		}
	}

	public double ColumnMinMu
	{
		get
		{
			return bqeNowZlo3Q;
		}
		set
		{
			if (Math.Abs(bqeNowZlo3Q - value) > 0.001)
			{
				bqeNowZlo3Q = value;
				OnPropertyChanged("ColumnMinMu");
			}
		}
	}

	public double ColumnMaxMu
	{
		get
		{
			return NbmNoQhhlyk;
		}
		set
		{
			if (Math.Abs(NbmNoQhhlyk - value) > 0.001)
			{
				NbmNoQhhlyk = value;
				OnPropertyChanged("ColumnMaxMu");
			}
		}
	}

	public List<SelectableIntOption> BeamLongitudinalDiameters
	{
		[CompilerGenerated]
		get
		{
			return i7BNo6mYrtO;
		}
	}

	public List<SelectableIntOption> BeamStirrupDiameters
	{
		[CompilerGenerated]
		get
		{
			return huYNorTFe4X;
		}
	}

	public List<SelectableIntOption> BeamStirrupSpacings
	{
		[CompilerGenerated]
		get
		{
			return E8ONoXBdJQC;
		}
	}

	public List<SelectableIntOption> SlabBotDiameters
	{
		[CompilerGenerated]
		get
		{
			return E1uNo0kwdar;
		}
	}

	public List<SelectableIntOption> SlabBotSpacings
	{
		[CompilerGenerated]
		get
		{
			return iTsNo2sU83f;
		}
	}

	public List<SelectableIntOption> SlabTopDiameters
	{
		[CompilerGenerated]
		get
		{
			return lJmNof0aP47;
		}
	}

	public List<SelectableIntOption> SlabTopSpacings
	{
		[CompilerGenerated]
		get
		{
			return buFNoIn2ncN;
		}
	}

	public bool SlabAutoBotRebar
	{
		get
		{
			return mxxNoyRmaHA;
		}
		set
		{
			if (mxxNoyRmaHA != value)
			{
				mxxNoyRmaHA = value;
				OnPropertyChanged("SlabAutoBotRebar");
			}
		}
	}

	public bool SlabAutoTopRebar
	{
		get
		{
			return rpWNoScHIRA;
		}
		set
		{
			if (rpWNoScHIRA != value)
			{
				rpWNoScHIRA = value;
				OnPropertyChanged("SlabAutoTopRebar");
			}
		}
	}

	public double SlabMinFs
	{
		get
		{
			return f0DNoWm2jjZ;
		}
		set
		{
			if (Math.Abs(f0DNoWm2jjZ - value) > 0.001)
			{
				f0DNoWm2jjZ = value;
				OnPropertyChanged("SlabMinFs");
			}
		}
	}

	public List<SelectableIntOption> FoundationBeamLongitudinalDiameters
	{
		[CompilerGenerated]
		get
		{
			return wC7No8MoyQ8;
		}
	}

	public List<SelectableIntOption> FoundationBeamStirrupDiameters
	{
		[CompilerGenerated]
		get
		{
			return TwCNo58Qj6O;
		}
	}

	public List<SelectableIntOption> FoundationBeamStirrupSpacings
	{
		[CompilerGenerated]
		get
		{
			return mJ7Nou7jFMk;
		}
	}

	public List<SelectableIntOption> StripSlabShortDiameters
	{
		[CompilerGenerated]
		get
		{
			return Qi7No1beJf3;
		}
	}

	public List<SelectableIntOption> StripSlabShortSpacings
	{
		[CompilerGenerated]
		get
		{
			return tEUNo75F2uB;
		}
	}

	public List<SelectableIntOption> StripSlabLongDiameters
	{
		[CompilerGenerated]
		get
		{
			return OyFNoOMhbaM;
		}
	}

	public List<SelectableIntOption> StripSlabLongSpacings
	{
		[CompilerGenerated]
		get
		{
			return DCFNoq0YXnR;
		}
	}

	public List<SelectableIntOption> PileCapBottomDiameters
	{
		[CompilerGenerated]
		get
		{
			return B4XNogQem6E;
		}
	}

	public List<SelectableIntOption> PileCapBottomSpacings
	{
		[CompilerGenerated]
		get
		{
			return C7HNoaN9S0A;
		}
	}

	public List<SelectableIntOption> PileCapTopDiameters
	{
		[CompilerGenerated]
		get
		{
			return k1jNoK2uVwE;
		}
	}

	public List<SelectableIntOption> PileCapTopSpacings
	{
		[CompilerGenerated]
		get
		{
			return OhtNoEr0718;
		}
	}

	public ICommand SelectElementCommand
	{
		[CompilerGenerated]
		get
		{
			return P5gNo42LIIo;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public RebarSpecConfigViewModel(RebarSpecConfig rebarSpecConfig_1, string string_1 = "COLUMN_WALL")
	{
		C2qNobDBK6I = rebarSpecConfig_1 ?? new RebarSpecConfig();
		JcUNovZG6HZ = ((!string.IsNullOrEmpty(string_1)) ? string_1 : "COLUMN_WALL");
		HZUNoPsnp6h(C2qNobDBK6I);
		P5gNo42LIIo = new RelayCommand((object object_1) =>
		{
			if (object_1 is string text && !string.IsNullOrEmpty(text))
			{
				SelectedElement = text;
			}
		});
	}

	private static void vV8NoZPWElH(List<SelectableIntOption> list_21, int[] int_0, List<int>? selectedVals, string string_1 = "φ")
	{
		list_21.Clear();
		HashSet<int> hashSet = ((selectedVals != null && selectedVals.Count > 0) ? new HashSet<int>(selectedVals) : new HashSet<int>());
		foreach (int num in int_0)
		{
			list_21.Add(new SelectableIntOption
			{
				Value = num,
				Label = $"{string_1}{num}",
				IsSelected = hashSet.Contains(num)
			});
		}
	}

	public void HZUNoPsnp6h(RebarSpecConfig rebarSpecConfig_1)
	{
		vV8NoZPWElH(ColumnLongitudinalDiameters, new int[8] { 14, 16, 18, 20, 22, 25, 28, 32 }, rebarSpecConfig_1.ColumnLongitudinalDiameters);
		vV8NoZPWElH(ColumnStirrupDiameters, new int[4] { 6, 8, 10, 12 }, rebarSpecConfig_1.ColumnStirrupDiameters);
		vV8NoZPWElH(ColumnStirrupSpacings, new int[4] { 100, 150, 200, 250 }, rebarSpecConfig_1.ColumnStirrupSpacings, "a");
		ColumnMinMu = ((rebarSpecConfig_1.ColumnMinMu <= 0.0) ? 0.4 : rebarSpecConfig_1.ColumnMinMu);
		ColumnMaxMu = ((rebarSpecConfig_1.ColumnMaxMu <= 0.0) ? 3.0 : rebarSpecConfig_1.ColumnMaxMu);
		vV8NoZPWElH(BeamLongitudinalDiameters, new int[8] { 14, 16, 18, 20, 22, 25, 28, 32 }, rebarSpecConfig_1.BeamLongitudinalDiameters);
		vV8NoZPWElH(BeamStirrupDiameters, new int[4] { 6, 8, 10, 12 }, rebarSpecConfig_1.BeamStirrupDiameters);
		vV8NoZPWElH(BeamStirrupSpacings, new int[5] { 100, 120, 150, 200, 250 }, rebarSpecConfig_1.BeamStirrupSpacings, "a");
		vV8NoZPWElH(SlabBotDiameters, new int[5] { 6, 8, 10, 12, 14 }, rebarSpecConfig_1.SlabBotDiameters);
		vV8NoZPWElH(SlabBotSpacings, new int[6] { 100, 120, 150, 180, 200, 250 }, rebarSpecConfig_1.SlabBotSpacings, "a");
		vV8NoZPWElH(SlabTopDiameters, new int[5] { 8, 10, 12, 14, 16 }, rebarSpecConfig_1.SlabTopDiameters);
		vV8NoZPWElH(SlabTopSpacings, new int[6] { 100, 120, 150, 180, 200, 250 }, rebarSpecConfig_1.SlabTopSpacings, "a");
		SlabAutoBotRebar = rebarSpecConfig_1.SlabAutoBotRebar;
		SlabAutoTopRebar = rebarSpecConfig_1.SlabAutoTopRebar;
		SlabMinFs = ((rebarSpecConfig_1.SlabMinFs <= 0.0) ? 1.05 : rebarSpecConfig_1.SlabMinFs);
		vV8NoZPWElH(FoundationBeamLongitudinalDiameters, new int[7] { 16, 18, 20, 22, 25, 28, 32 }, rebarSpecConfig_1.FoundationBeamLongitudinalDiameters);
		vV8NoZPWElH(FoundationBeamStirrupDiameters, new int[3] { 8, 10, 12 }, rebarSpecConfig_1.FoundationBeamStirrupDiameters);
		vV8NoZPWElH(FoundationBeamStirrupSpacings, new int[4] { 100, 150, 200, 250 }, rebarSpecConfig_1.FoundationBeamStirrupSpacings, "a");
		vV8NoZPWElH(StripSlabShortDiameters, new int[4] { 12, 14, 16, 18 }, rebarSpecConfig_1.StripSlabShortDiameters);
		vV8NoZPWElH(StripSlabShortSpacings, new int[4] { 100, 120, 150, 200 }, rebarSpecConfig_1.StripSlabShortSpacings, "a");
		vV8NoZPWElH(StripSlabLongDiameters, new int[3] { 10, 12, 14 }, rebarSpecConfig_1.StripSlabLongDiameters);
		vV8NoZPWElH(StripSlabLongSpacings, new int[3] { 150, 200, 250 }, rebarSpecConfig_1.StripSlabLongSpacings, "a");
		vV8NoZPWElH(PileCapBottomDiameters, new int[6] { 14, 16, 18, 20, 22, 25 }, rebarSpecConfig_1.PileCapBottomDiameters);
		vV8NoZPWElH(PileCapBottomSpacings, new int[4] { 100, 120, 150, 200 }, rebarSpecConfig_1.PileCapBottomSpacings, "a");
		vV8NoZPWElH(PileCapTopDiameters, new int[3] { 12, 14, 16 }, rebarSpecConfig_1.PileCapTopDiameters);
		vV8NoZPWElH(PileCapTopSpacings, new int[3] { 150, 200, 250 }, rebarSpecConfig_1.PileCapTopSpacings, "a");
	}

	public void z6kNoR730VP()
	{
		RebarSpecConfig x0kyUUN2abB1fSVcJKAa_ = new RebarSpecConfig();
		HZUNoPsnp6h(x0kyUUN2abB1fSVcJKAa_);
	}

	public void gkPNoJUSKCH()
	{
		C2qNobDBK6I.ColumnLongitudinalDiameters = (from x in ColumnLongitudinalDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.ColumnLongitudinalDiameters.Count == 0)
		{
			C2qNobDBK6I.ColumnLongitudinalDiameters = new List<int> { 18, 20 };
		}
		C2qNobDBK6I.ColumnStirrupDiameters = (from x in ColumnStirrupDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.ColumnStirrupDiameters.Count == 0)
		{
			C2qNobDBK6I.ColumnStirrupDiameters = new List<int> { 8 };
		}
		C2qNobDBK6I.ColumnStirrupSpacings = (from x in ColumnStirrupSpacings
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.ColumnStirrupSpacings.Count == 0)
		{
			C2qNobDBK6I.ColumnStirrupSpacings = new List<int> { 150 };
		}
		C2qNobDBK6I.ColumnMinMu = ColumnMinMu;
		C2qNobDBK6I.ColumnMaxMu = ColumnMaxMu;
		C2qNobDBK6I.BeamLongitudinalDiameters = (from x in BeamLongitudinalDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.BeamLongitudinalDiameters.Count == 0)
		{
			C2qNobDBK6I.BeamLongitudinalDiameters = new List<int> { 18, 20 };
		}
		C2qNobDBK6I.BeamStirrupDiameters = (from x in BeamStirrupDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.BeamStirrupDiameters.Count == 0)
		{
			C2qNobDBK6I.BeamStirrupDiameters = new List<int> { 8 };
		}
		C2qNobDBK6I.BeamStirrupSpacings = (from x in BeamStirrupSpacings
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.BeamStirrupSpacings.Count == 0)
		{
			C2qNobDBK6I.BeamStirrupSpacings = new List<int> { 150 };
		}
		C2qNobDBK6I.SlabBotDiameters = (from x in SlabBotDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.SlabBotDiameters.Count == 0)
		{
			C2qNobDBK6I.SlabBotDiameters = new List<int> { 8, 10 };
		}
		C2qNobDBK6I.SlabBotSpacings = (from x in SlabBotSpacings
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.SlabBotSpacings.Count == 0)
		{
			C2qNobDBK6I.SlabBotSpacings = new List<int> { 150 };
		}
		C2qNobDBK6I.SlabTopDiameters = (from x in SlabTopDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.SlabTopDiameters.Count == 0)
		{
			C2qNobDBK6I.SlabTopDiameters = new List<int> { 10, 12 };
		}
		C2qNobDBK6I.SlabTopSpacings = (from x in SlabTopSpacings
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.SlabTopSpacings.Count == 0)
		{
			C2qNobDBK6I.SlabTopSpacings = new List<int> { 150 };
		}
		C2qNobDBK6I.SlabAutoBotRebar = SlabAutoBotRebar;
		C2qNobDBK6I.SlabAutoTopRebar = SlabAutoTopRebar;
		C2qNobDBK6I.SlabMinFs = SlabMinFs;
		C2qNobDBK6I.FoundationBeamLongitudinalDiameters = (from x in FoundationBeamLongitudinalDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.FoundationBeamLongitudinalDiameters.Count == 0)
		{
			C2qNobDBK6I.FoundationBeamLongitudinalDiameters = new List<int> { 20, 22 };
		}
		C2qNobDBK6I.FoundationBeamStirrupDiameters = (from x in FoundationBeamStirrupDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.FoundationBeamStirrupDiameters.Count == 0)
		{
			C2qNobDBK6I.FoundationBeamStirrupDiameters = new List<int> { 8, 10 };
		}
		C2qNobDBK6I.FoundationBeamStirrupSpacings = (from x in FoundationBeamStirrupSpacings
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.FoundationBeamStirrupSpacings.Count == 0)
		{
			C2qNobDBK6I.FoundationBeamStirrupSpacings = new List<int> { 150 };
		}
		C2qNobDBK6I.StripSlabShortDiameters = (from x in StripSlabShortDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.StripSlabShortDiameters.Count == 0)
		{
			C2qNobDBK6I.StripSlabShortDiameters = new List<int> { 12, 14 };
		}
		C2qNobDBK6I.StripSlabShortSpacings = (from x in StripSlabShortSpacings
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.StripSlabShortSpacings.Count == 0)
		{
			C2qNobDBK6I.StripSlabShortSpacings = new List<int> { 150 };
		}
		C2qNobDBK6I.StripSlabLongDiameters = (from x in StripSlabLongDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.StripSlabLongDiameters.Count == 0)
		{
			C2qNobDBK6I.StripSlabLongDiameters = new List<int> { 10, 12 };
		}
		C2qNobDBK6I.StripSlabLongSpacings = (from x in StripSlabLongSpacings
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.StripSlabLongSpacings.Count == 0)
		{
			C2qNobDBK6I.StripSlabLongSpacings = new List<int> { 200 };
		}
		C2qNobDBK6I.PileCapBottomDiameters = (from x in PileCapBottomDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.PileCapBottomDiameters.Count == 0)
		{
			C2qNobDBK6I.PileCapBottomDiameters = new List<int> { 16, 18 };
		}
		C2qNobDBK6I.PileCapBottomSpacings = (from x in PileCapBottomSpacings
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.PileCapBottomSpacings.Count == 0)
		{
			C2qNobDBK6I.PileCapBottomSpacings = new List<int> { 150 };
		}
		C2qNobDBK6I.PileCapTopDiameters = (from x in PileCapTopDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.PileCapTopDiameters.Count == 0)
		{
			C2qNobDBK6I.PileCapTopDiameters = new List<int> { 12, 14 };
		}
		C2qNobDBK6I.PileCapTopSpacings = (from x in PileCapTopSpacings
			where x.IsSelected
			select x.Value).ToList();
		if (C2qNobDBK6I.PileCapTopSpacings.Count == 0)
		{
			C2qNobDBK6I.PileCapTopSpacings = new List<int> { 200 };
		}
	}

	protected virtual void OnPropertyChanged(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	[CompilerGenerated]
	private void BabNoDZJwVf(object object_1)
	{
		if (object_1 is string text && !string.IsNullOrEmpty(text))
		{
			SelectedElement = text;
		}
	}

	internal static bool i7YVPe6pJflKmDpFQiHQ()
	{
		return TLmvyZ6pRFnJuRjbAS4w == null;
	}
}

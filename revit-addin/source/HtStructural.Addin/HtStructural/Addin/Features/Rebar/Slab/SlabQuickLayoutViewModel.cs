using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HtStructural.Addin.Features.Rebar.Slab.Main;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Slab;

public class SlabQuickLayoutViewModel : ObservableObject
{
	[CompilerGenerated]
	private readonly ObservableCollection<string> wbaH4ctHpnF = new ObservableCollection<string> { "D6", "D8", "D10", "D12", "D14", "D16", "D18", "D20", "D22", "D25" };

	[CompilerGenerated]
	private ObservableCollection<string> kvOH4TKdjnl = new ObservableCollection<string>();

	private bool VFXH43drmIT;

	private string SDbH4ZUkulv = "D10";

	private double IyLH4Pg9S7L = 150.0;

	private string xegH4RO4re0 = "D10";

	private double KiAH4JdO0BI = 150.0;

	private bool RMrH4D7HIJK;

	private string TCLH4bC6mRc = "D10";

	private double e6bH4vNOMAA = 150.0;

	private string aThH4BrZAA1 = "D10";

	private double rrdH4G70Gwo = 150.0;

	private bool EWiH4hWFl78;

	private string WokH4wqY2hT;

	private bool Kq8H4QjwSij;

	private double H3EH46ZdLcu = 150.0;

	private double EftH4rxxHCr = 100.0;

	private bool vBVH4XuXqL9;

	private string t3mH408ks5q = "D10";

	private double w3TH42h92Lo = 150.0;

	private string fexH4fl5bfB = "D10";

	private double PxsH4Im1qel = 150.0;

	private string CodH4y0A7em = "L/4";

	private bool aiOH4S0rkjD;

	private double G4hH4WeunPd = 20.0;

	private bool csfH483NyEY;

	private string SmCH45g8Sj8 = "D6";

	private double yPYH4uDeiyt = 300.0;

	private bool NN1H41uaHJJ;

	private string t6OH47BtfQ6 = "D10";

	private double WIRH4O1RepN = 1000.0;

	private double yfqH4qADR5p = 1000.0;

	private double aL7H4gTqWEc = 200.0;

	[CompilerGenerated]
	private ICommand xZlH4arRbPu;

	[CompilerGenerated]
	private ICommand WFCH4K4nwY5;

	public Action sqKH4EXrMw8;

	private List<SlabDetailingSlab> J0OH44RuwaR;

	private static object pOtQvPwNk2wiqujNSgf4;

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return wbaH4ctHpnF;
		}
	}

	public ObservableCollection<string> HookTypes
	{
		[CompilerGenerated]
		get
		{
			return kvOH4TKdjnl;
		}
		[CompilerGenerated]
		set
		{
			kvOH4TKdjnl = value;
		}
	}

	public bool ApplyTop
	{
		get
		{
			return VFXH43drmIT;
		}
		set
		{
			VFXH43drmIT = value;
			OnPropertyChanged("ApplyTop");
		}
	}

	public string TopDiameterX
	{
		get
		{
			return SDbH4ZUkulv;
		}
		set
		{
			SDbH4ZUkulv = value;
			OnPropertyChanged("TopDiameterX");
			TopDiameterY = value;
		}
	}

	public double TopSpacingX
	{
		get
		{
			return IyLH4Pg9S7L;
		}
		set
		{
			IyLH4Pg9S7L = value;
			OnPropertyChanged("TopSpacingX");
			TopSpacingY = value;
		}
	}

	public string TopDiameterY
	{
		get
		{
			return xegH4RO4re0;
		}
		set
		{
			xegH4RO4re0 = value;
			OnPropertyChanged("TopDiameterY");
		}
	}

	public double TopSpacingY
	{
		get
		{
			return KiAH4JdO0BI;
		}
		set
		{
			KiAH4JdO0BI = value;
			OnPropertyChanged("TopSpacingY");
		}
	}

	public bool ApplyBottom
	{
		get
		{
			return RMrH4D7HIJK;
		}
		set
		{
			RMrH4D7HIJK = value;
			OnPropertyChanged("ApplyBottom");
		}
	}

	public string BottomDiameterX
	{
		get
		{
			return TCLH4bC6mRc;
		}
		set
		{
			TCLH4bC6mRc = value;
			OnPropertyChanged("BottomDiameterX");
			BottomDiameterY = value;
		}
	}

	public double BottomSpacingX
	{
		get
		{
			return e6bH4vNOMAA;
		}
		set
		{
			e6bH4vNOMAA = value;
			OnPropertyChanged("BottomSpacingX");
			BottomSpacingY = value;
		}
	}

	public string BottomDiameterY
	{
		get
		{
			return aThH4BrZAA1;
		}
		set
		{
			aThH4BrZAA1 = value;
			OnPropertyChanged("BottomDiameterY");
		}
	}

	public double BottomSpacingY
	{
		get
		{
			return rrdH4G70Gwo;
		}
		set
		{
			rrdH4G70Gwo = value;
			OnPropertyChanged("BottomSpacingY");
		}
	}

	public bool ApplyBottomHook
	{
		get
		{
			return EWiH4hWFl78;
		}
		set
		{
			EWiH4hWFl78 = value;
			OnPropertyChanged("ApplyBottomHook");
		}
	}

	public string BottomHookType
	{
		get
		{
			return WokH4wqY2hT;
		}
		set
		{
			WokH4wqY2hT = value;
			OnPropertyChanged("BottomHookType");
		}
	}

	public bool ApplyAnchors
	{
		get
		{
			return Kq8H4QjwSij;
		}
		set
		{
			Kq8H4QjwSij = value;
			OnPropertyChanged("ApplyAnchors");
		}
	}

	public double AnchorA
	{
		get
		{
			return H3EH46ZdLcu;
		}
		set
		{
			H3EH46ZdLcu = value;
			OnPropertyChanged("AnchorA");
		}
	}

	public double AnchorB
	{
		get
		{
			return EftH4rxxHCr;
		}
		set
		{
			EftH4rxxHCr = value;
			OnPropertyChanged("AnchorB");
		}
	}

	public bool ApplyTopAdd
	{
		get
		{
			return vBVH4XuXqL9;
		}
		set
		{
			vBVH4XuXqL9 = value;
			OnPropertyChanged("ApplyTopAdd");
		}
	}

	public string TopAddDiameterX
	{
		get
		{
			return t3mH408ks5q;
		}
		set
		{
			t3mH408ks5q = value;
			OnPropertyChanged("TopAddDiameterX");
			TopAddDiameterY = value;
		}
	}

	public double TopAddSpacingX
	{
		get
		{
			return w3TH42h92Lo;
		}
		set
		{
			w3TH42h92Lo = value;
			OnPropertyChanged("TopAddSpacingX");
			TopAddSpacingY = value;
		}
	}

	public string TopAddDiameterY
	{
		get
		{
			return fexH4fl5bfB;
		}
		set
		{
			fexH4fl5bfB = value;
			OnPropertyChanged("TopAddDiameterY");
		}
	}

	public double TopAddSpacingY
	{
		get
		{
			return PxsH4Im1qel;
		}
		set
		{
			PxsH4Im1qel = value;
			OnPropertyChanged("TopAddSpacingY");
		}
	}

	public string HatFactor
	{
		get
		{
			return CodH4y0A7em;
		}
		set
		{
			CodH4y0A7em = value;
			OnPropertyChanged("HatFactor");
		}
	}

	public bool ApplyCover
	{
		get
		{
			return aiOH4S0rkjD;
		}
		set
		{
			aiOH4S0rkjD = value;
			OnPropertyChanged("ApplyCover");
		}
	}

	public double Cover
	{
		get
		{
			return G4hH4WeunPd;
		}
		set
		{
			G4hH4WeunPd = value;
			OnPropertyChanged("Cover");
		}
	}

	public bool ApplyDistribution
	{
		get
		{
			return csfH483NyEY;
		}
		set
		{
			csfH483NyEY = value;
			OnPropertyChanged("ApplyDistribution");
		}
	}

	public string DistDiameter
	{
		get
		{
			return SmCH45g8Sj8;
		}
		set
		{
			SmCH45g8Sj8 = value;
			OnPropertyChanged("DistDiameter");
		}
	}

	public double DistSpacing
	{
		get
		{
			return yPYH4uDeiyt;
		}
		set
		{
			yPYH4uDeiyt = value;
			OnPropertyChanged("DistSpacing");
		}
	}

	public bool ApplySpacer
	{
		get
		{
			return NN1H41uaHJJ;
		}
		set
		{
			NN1H41uaHJJ = value;
			OnPropertyChanged("ApplySpacer");
		}
	}

	public string SpacerDiameter
	{
		get
		{
			return t6OH47BtfQ6;
		}
		set
		{
			t6OH47BtfQ6 = value;
			OnPropertyChanged("SpacerDiameter");
		}
	}

	public double SpacerSpacingX
	{
		get
		{
			return WIRH4O1RepN;
		}
		set
		{
			WIRH4O1RepN = value;
			OnPropertyChanged("SpacerSpacingX");
		}
	}

	public double SpacerSpacingY
	{
		get
		{
			return yfqH4qADR5p;
		}
		set
		{
			yfqH4qADR5p = value;
			OnPropertyChanged("SpacerSpacingY");
		}
	}

	public double SpacerHookLength
	{
		get
		{
			return aL7H4gTqWEc;
		}
		set
		{
			aL7H4gTqWEc = value;
			OnPropertyChanged("SpacerHookLength");
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return xZlH4arRbPu;
		}
		[CompilerGenerated]
		set
		{
			xZlH4arRbPu = value;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return WFCH4K4nwY5;
		}
		[CompilerGenerated]
		set
		{
			WFCH4K4nwY5 = value;
		}
	}

	public SlabQuickLayoutViewModel()
	{
		ApplyCommand = new BeamRelayCommand(Apply);
		CancelCommand = new BeamRelayCommand(Cancel);
	}

	public void AJaH4jfxmx4(List<SlabDetailingSlab> list_1)
	{
		J0OH44RuwaR = list_1;
	}

	private void Apply(object obj)
	{
		if (J0OH44RuwaR == null)
		{
			return;
		}
		foreach (SlabDetailingSlab item in J0OH44RuwaR)
		{
			if (ApplyTop)
			{
				item.IsCreateTop = true;
				Y8OH4Nud2bT(item, SlabRebarLayer.Top, "X", TopDiameterX, TopSpacingX);
				Y8OH4Nud2bT(item, SlabRebarLayer.Top, "Y", TopDiameterY, TopSpacingY);
			}
			if (ApplyBottom)
			{
				item.IsCreateBottom = true;
				Y8OH4Nud2bT(item, SlabRebarLayer.Bottom, "X", BottomDiameterX, BottomSpacingX);
				Y8OH4Nud2bT(item, SlabRebarLayer.Bottom, "Y", BottomDiameterY, BottomSpacingY);
				if (ApplyBottomHook)
				{
					item.IsCreateBottomHook = true;
					item.BottomHookType = BottomHookType;
				}
			}
			if (ApplyTopAdd)
			{
				item.IsCreateTopAdd = true;
				item.HatLengthFactor = HatFactor;
				Y8OH4Nud2bT(item, SlabRebarLayer.TopAdd, "X", TopAddDiameterX, TopAddSpacingX);
				Y8OH4Nud2bT(item, SlabRebarLayer.TopAdd, "Y", TopAddDiameterY, TopAddSpacingY);
			}
			if (ApplyCover)
			{
				item.Cover = Cover;
				item.CoverTop = Cover;
				item.CoverBottom = Cover;
				item.CoverAnchor = Cover;
			}
			if (ApplyAnchors)
			{
				item.BendLengthA = AnchorA;
				item.BendLengthB = AnchorB;
			}
			if (ApplyDistribution)
			{
				item.IsCreateTopAddDistribution = true;
				item.TopAddDistributionDiameter = DistDiameter;
				item.TopAddDistributionSpacing = DistSpacing;
			}
			if (ApplySpacer)
			{
				item.IsCreateSpacer = true;
				item.SpacerDiameter = SpacerDiameter;
				item.SpacerSpacingX = SpacerSpacingX;
				item.SpacerSpacingY = SpacerSpacingY;
				item.SpacerHookLength = SpacerHookLength;
			}
		}
		sqKH4EXrMw8?.Invoke();
	}

	private void Y8OH4Nud2bT(SlabDetailingSlab slabDetailingSlab_0, SlabRebarLayer slabRebarLayer_0, string string_10, string string_11, double double_13)
	{
		foreach (SlabRebarSetItem rebarSet in slabDetailingSlab_0.RebarSets)
		{
			if (rebarSet.Layer == slabRebarLayer_0 && rebarSet.Direction == string_10)
			{
				rebarSet.Diameter = string_11;
				rebarSet.Spacing = double_13;
			}
		}
	}

	private void Cancel(object obj)
	{
		sqKH4EXrMw8?.Invoke();
	}

	internal static bool ehNjVGwNAZ6MPXUOaVe5()
	{
		return pOtQvPwNk2wiqujNSgf4 == null;
	}
}

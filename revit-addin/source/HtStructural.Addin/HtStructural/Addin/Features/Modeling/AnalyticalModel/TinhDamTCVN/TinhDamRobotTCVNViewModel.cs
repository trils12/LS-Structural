using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Xml.Serialization;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using Microsoft.Win32;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamRobotTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class TinhDamRobotTCVNViewModel : INotifyPropertyChanged
{
	[CompilerGenerated]
	private BeamDesignInput GNVmspDfTjG = new BeamDesignInput();

	[CompilerGenerated]
	private ObservableCollection<string> jR8mstI0nsh = new ObservableCollection<string> { "B15", "B20", "B25", "B30", "B35", "B40", "B45", "B50" };

	[CompilerGenerated]
	private ObservableCollection<string> WO6mszLqMEb = new ObservableCollection<string> { "CB240-T", "CB300-V", "CB400-V", "CB500-V" };

	private string rD4mHVUG5v8 = "1.1";

	private bool y52mHnG28dX = true;

	private double GEAmHsmnCjo = 0.4;

	private bool MlcmHHcibKQ = true;

	private double LuRmHUKFFLV = 30.0;

	private double JghmHLfB7hM = 25.0;

	private int l4cmHCCDDjR;

	private double eiXmHidot4X = 40.0;

	private readonly RobotApplicationConnector hElmHeFX3em;

	private readonly RobotBeamConnector tCkmHlbv14U;

	private string JydmHMJYMmS = "Chưa kết nối Robot";

	[CompilerGenerated]
	private ObservableCollection<string> PpLmH9ngIQ1 = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<RobotFilterItem> VdRmHxwbNAE = new ObservableCollection<RobotFilterItem>();

	private string FXxmHmHDD9Z;

	private string cBomHjgZQl1;

	[CompilerGenerated]
	private ObservableCollection<BeamBatchItem> DrHmHNIFreJ = new ObservableCollection<BeamBatchItem>();

	private BeamBatchItem ihJmHcd3cgs;

	[CompilerGenerated]
	private CrackDeflectionViewModel AYCmHTurEMK = new CrackDeflectionViewModel();

	private bool HRSmH3qJM7B = true;

	private ICollectionView aZqmHZw92AA;

	private string iiFmHPTqRWS = "Tất cả";

	private string mDsmHRHU7gn = "Tất cả";

	private string cYFmHJcaELH = "";

	[CompilerGenerated]
	private ObservableCollection<string> KeFmHDM1NnS = new ObservableCollection<string>();

	private bool uVWmHbXWKha;

	private bool deCmHvUR5Sq;

	private bool O6LmHBwmdt0;

	private bool wUMmHGmYpHm = true;

	private bool vqOmHh2DLGC = true;

	private bool DE1mHw1HFRU;

	private bool mgcmHQd21PU;

	private bool LYKmH6wOHww;

	private bool xIhmHrovZ5l;

	private bool CEpmHXsbEUj;

	private string hg0mH0NP1Aq = "5";

	private string yoxmH2YhXUK = "5";

	private string FXlmHfpyLBW = "10";

	private string iJXmHIeeKNY = "2.0";

	[CompilerGenerated]
	private ObservableCollection<PlanColumnItem> oXjmHyEg3XT = new ObservableCollection<PlanColumnItem>();

	[CompilerGenerated]
	private ObservableCollection<PlanSlabItem> kGZmHSI7TYo = new ObservableCollection<PlanSlabItem>();

	[CompilerGenerated]
	private List<double> u1TmHWptd7l = new List<double>();

	[CompilerGenerated]
	private List<string> N1DmH8goNUr = new List<string>();

	[CompilerGenerated]
	private List<double> GgrmH5LIN63 = new List<double>();

	[CompilerGenerated]
	private List<string> pyQmHuCTnqT = new List<string>();

	private int PwWmH17eCxW;

	[CompilerGenerated]
	private ObservableCollection<string> yIvmH7ZxB2I = new ObservableCollection<string>();

	private string p7ZmHOpbvhO;

	[CompilerGenerated]
	private readonly ICommand XYamHqWdQSB;

	[CompilerGenerated]
	private readonly ICommand CHhmHghNYOl;

	[CompilerGenerated]
	private readonly ICommand Hd4mHaC0Cfu;

	[CompilerGenerated]
	private readonly ICommand uVNmHKNx4ZR;

	[CompilerGenerated]
	private readonly ICommand GLemHEBH2kB;

	[CompilerGenerated]
	private readonly ICommand soQmH4vFlGh;

	[CompilerGenerated]
	private readonly ICommand EVymHoEfiJE;

	[CompilerGenerated]
	private readonly ICommand dO5mHkPvqrM;

	[CompilerGenerated]
	private readonly ICommand g52mHAenYYC;

	private readonly UIDocument U6FmHF74qfW;

	private bool oR4mHY5dAjm;

	internal static object l1CGeh6PtRfedwJVVQ4I;

	public BeamDesignInput Input
	{
		[CompilerGenerated]
		get
		{
			return GNVmspDfTjG;
		}
		[CompilerGenerated]
		set
		{
			GNVmspDfTjG = value;
		}
	}

	public ObservableCollection<string> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return jR8mstI0nsh;
		}
		[CompilerGenerated]
		set
		{
			jR8mstI0nsh = value;
		}
	}

	public ObservableCollection<string> RebarGrades
	{
		[CompilerGenerated]
		get
		{
			return WO6mszLqMEb;
		}
		[CompilerGenerated]
		set
		{
			WO6mszLqMEb = value;
		}
	}

	public string RebarSafetyFactor
	{
		get
		{
			return rD4mHVUG5v8;
		}
		set
		{
			rD4mHVUG5v8 = value;
			cKOmsQDerAS("RebarSafetyFactor");
		}
	}

	public bool UseAhLimit
	{
		get
		{
			return y52mHnG28dX;
		}
		set
		{
			y52mHnG28dX = value;
			cKOmsQDerAS("UseAhLimit");
		}
	}

	public double AhLimitValue
	{
		get
		{
			return GEAmHsmnCjo;
		}
		set
		{
			double num = Math.Max(0.2, Math.Min(0.45, value));
			if (Math.Abs(GEAmHsmnCjo - num) > 0.001)
			{
				GEAmHsmnCjo = num;
				cKOmsQDerAS("AhLimitValue");
			}
		}
	}

	public bool AutoCheckCrack
	{
		get
		{
			return MlcmHHcibKQ;
		}
		set
		{
			MlcmHHcibKQ = value;
			cKOmsQDerAS("AutoCheckCrack");
		}
	}

	public double ClearSpacingTop
	{
		get
		{
			return LuRmHUKFFLV;
		}
		set
		{
			if (Math.Abs(LuRmHUKFFLV - value) > 0.01)
			{
				LuRmHUKFFLV = value;
				cKOmsQDerAS("ClearSpacingTop");
				FYwmsw6uemp();
			}
		}
	}

	public double ClearSpacingBot
	{
		get
		{
			return JghmHLfB7hM;
		}
		set
		{
			if (Math.Abs(JghmHLfB7hM - value) > 0.01)
			{
				JghmHLfB7hM = value;
				cKOmsQDerAS("ClearSpacingBot");
				FYwmsw6uemp();
			}
		}
	}

	public int EffectiveDepthMethodIndex
	{
		get
		{
			return l4cmHCCDDjR;
		}
		set
		{
			if (l4cmHCCDDjR == value)
			{
				return;
			}
			l4cmHCCDDjR = value;
			cKOmsQDerAS("EffectiveDepthMethodIndex");
			cKOmsQDerAS("IsFixedAMethod");
			if (BatchItems == null)
			{
				return;
			}
			foreach (BeamBatchItem batchItem in BatchItems)
			{
				batchItem.DepthMethod = (EffectiveDepthMethod)value;
				batchItem.FixedAValue = FixedAValue;
				batchItem.ACalcTop = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedTop, isTop: true, ClearSpacingTop);
				batchItem.ACalcBot = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedBot, isTop: false, ClearSpacingBot);
			}
		}
	}

	public bool IsFixedAMethod => l4cmHCCDDjR == 3;

	public double FixedAValue
	{
		get
		{
			return eiXmHidot4X;
		}
		set
		{
			if (!(Math.Abs(eiXmHidot4X - value) > 0.01))
			{
				return;
			}
			eiXmHidot4X = value;
			cKOmsQDerAS("FixedAValue");
			if (BatchItems == null)
			{
				return;
			}
			foreach (BeamBatchItem batchItem in BatchItems)
			{
				batchItem.FixedAValue = value;
				batchItem.ACalcTop = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedTop, isTop: true, ClearSpacingTop);
				batchItem.ACalcBot = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedBot, isTop: false, ClearSpacingBot);
			}
		}
	}

	public double GlobalCover
	{
		get
		{
			return Input.Cover;
		}
		set
		{
			if (!(Math.Abs(Input.Cover - value) > 0.01))
			{
				return;
			}
			Input.Cover = value;
			cKOmsQDerAS("GlobalCover");
			if (BatchItems == null)
			{
				return;
			}
			foreach (BeamBatchItem batchItem in BatchItems)
			{
				batchItem.Cover = value;
			}
		}
	}

	public string ConnectionStatus
	{
		get
		{
			return JydmHMJYMmS;
		}
		set
		{
			JydmHMJYMmS = value;
			cKOmsQDerAS("ConnectionStatus");
		}
	}

	public ObservableCollection<string> RobotLoadCombos
	{
		[CompilerGenerated]
		get
		{
			return PpLmH9ngIQ1;
		}
		[CompilerGenerated]
		set
		{
			PpLmH9ngIQ1 = value;
		}
	}

	public ObservableCollection<RobotFilterItem> UlsComboItems
	{
		[CompilerGenerated]
		get
		{
			return VdRmHxwbNAE;
		}
		[CompilerGenerated]
		set
		{
			VdRmHxwbNAE = value;
		}
	}

	public string SelectedSlsCombo
	{
		get
		{
			return FXxmHmHDD9Z;
		}
		set
		{
			FXxmHmHDD9Z = value;
			cKOmsQDerAS("SelectedSlsCombo");
		}
	}

	public string SelectedSlsLongCombo
	{
		get
		{
			return cBomHjgZQl1;
		}
		set
		{
			cBomHjgZQl1 = value;
			cKOmsQDerAS("SelectedSlsLongCombo");
		}
	}

	public ObservableCollection<BeamBatchItem> BatchItems
	{
		[CompilerGenerated]
		get
		{
			return DrHmHNIFreJ;
		}
		[CompilerGenerated]
		set
		{
			DrHmHNIFreJ = value;
		}
	}

	public BeamBatchItem SelectedBatchItem
	{
		get
		{
			return ihJmHcd3cgs;
		}
		set
		{
			ihJmHcd3cgs = value;
			cKOmsQDerAS("SelectedBatchItem");
			tSTms66fBd8();
		}
	}

	public CrackDeflectionViewModel DeflectionVM
	{
		[CompilerGenerated]
		get
		{
			return AYCmHTurEMK;
		}
		[CompilerGenerated]
		set
		{
			AYCmHTurEMK = value;
		}
	}

	public bool ShowBeamName
	{
		get
		{
			return HRSmH3qJM7B;
		}
		set
		{
			HRSmH3qJM7B = value;
			cKOmsQDerAS("ShowBeamName");
		}
	}

	public ICollectionView BatchItemsView
	{
		get
		{
			if (aZqmHZw92AA == null)
			{
				aZqmHZw92AA = CollectionViewSource.GetDefaultView(BatchItems);
				aZqmHZw92AA.Filter = se3msrZJ9EB;
			}
			return aZqmHZw92AA;
		}
	}

	public string FilterStory
	{
		get
		{
			return iiFmHPTqRWS;
		}
		set
		{
			iiFmHPTqRWS = value;
			cKOmsQDerAS("FilterStory");
			ehZmsX9Fgid();
		}
	}

	public string FilterGroupName
	{
		get
		{
			return mDsmHRHU7gn;
		}
		set
		{
			mDsmHRHU7gn = value;
			cKOmsQDerAS("FilterGroupName");
			ehZmsX9Fgid();
		}
	}

	public string FilterEtabsName
	{
		get
		{
			return cYFmHJcaELH;
		}
		set
		{
			cYFmHJcaELH = value;
			cKOmsQDerAS("FilterEtabsName");
			ehZmsX9Fgid();
		}
	}

	public ObservableCollection<string> GroupNameList
	{
		[CompilerGenerated]
		get
		{
			return KeFmHDM1NnS;
		}
		[CompilerGenerated]
		set
		{
			KeFmHDM1NnS = value;
		}
	}

	public bool ShowSection
	{
		get
		{
			return uVWmHbXWKha;
		}
		set
		{
			uVWmHbXWKha = value;
			cKOmsQDerAS("ShowSection");
		}
	}

	public bool ShowGroupName
	{
		get
		{
			return deCmHvUR5Sq;
		}
		set
		{
			deCmHvUR5Sq = value;
			cKOmsQDerAS("ShowGroupName");
		}
	}

	public bool ShowDetailName
	{
		get
		{
			return O6LmHBwmdt0;
		}
		set
		{
			O6LmHBwmdt0 = value;
			cKOmsQDerAS("ShowDetailName");
		}
	}

	public bool ShowTopRebar
	{
		get
		{
			return wUMmHGmYpHm;
		}
		set
		{
			wUMmHGmYpHm = value;
			cKOmsQDerAS("ShowTopRebar");
		}
	}

	public bool ShowBotRebar
	{
		get
		{
			return vqOmHh2DLGC;
		}
		set
		{
			vqOmHh2DLGC = value;
			cKOmsQDerAS("ShowBotRebar");
		}
	}

	public bool ShowStirrup
	{
		get
		{
			return DE1mHw1HFRU;
		}
		set
		{
			DE1mHw1HFRU = value;
			cKOmsQDerAS("ShowStirrup");
		}
	}

	public bool ShowCrackCheck
	{
		get
		{
			return mgcmHQd21PU;
		}
		set
		{
			mgcmHQd21PU = value;
			cKOmsQDerAS("ShowCrackCheck");
		}
	}

	public bool ShowStirrupCheck
	{
		get
		{
			return LYKmH6wOHww;
		}
		set
		{
			LYKmH6wOHww = value;
			cKOmsQDerAS("ShowStirrupCheck");
		}
	}

	public bool ShowSlab
	{
		get
		{
			return xIhmHrovZ5l;
		}
		set
		{
			xIhmHrovZ5l = value;
			cKOmsQDerAS("ShowSlab");
		}
	}

	public bool ShowRebarArea
	{
		get
		{
			return CEpmHXsbEUj;
		}
		set
		{
			CEpmHXsbEUj = value;
			cKOmsQDerAS("ShowRebarArea");
		}
	}

	public string TextOffsetTop
	{
		get
		{
			return hg0mH0NP1Aq;
		}
		set
		{
			hg0mH0NP1Aq = value;
			cKOmsQDerAS("TextOffsetTop");
		}
	}

	public string TextOffsetBot
	{
		get
		{
			return yoxmH2YhXUK;
		}
		set
		{
			yoxmH2YhXUK = value;
			cKOmsQDerAS("TextOffsetBot");
		}
	}

	public string PlanFontSize
	{
		get
		{
			return FXlmHfpyLBW;
		}
		set
		{
			FXlmHfpyLBW = value;
			cKOmsQDerAS("PlanFontSize");
		}
	}

	public string MinBeamLength
	{
		get
		{
			return iJXmHIeeKNY;
		}
		set
		{
			iJXmHIeeKNY = value;
			cKOmsQDerAS("MinBeamLength");
		}
	}

	public ObservableCollection<PlanColumnItem> ColumnPlanItems
	{
		[CompilerGenerated]
		get
		{
			return oXjmHyEg3XT;
		}
		[CompilerGenerated]
		set
		{
			oXjmHyEg3XT = value;
		}
	}

	public ObservableCollection<PlanSlabItem> PlanSlabs
	{
		[CompilerGenerated]
		get
		{
			return kGZmHSI7TYo;
		}
		[CompilerGenerated]
		set
		{
			kGZmHSI7TYo = value;
		}
	}

	public List<double> GridXs
	{
		[CompilerGenerated]
		get
		{
			return u1TmHWptd7l;
		}
		[CompilerGenerated]
		set
		{
			u1TmHWptd7l = value;
		}
	}

	public List<string> GridXNames
	{
		[CompilerGenerated]
		get
		{
			return N1DmH8goNUr;
		}
		[CompilerGenerated]
		set
		{
			N1DmH8goNUr = value;
		}
	}

	public List<double> GridYs
	{
		[CompilerGenerated]
		get
		{
			return GgrmH5LIN63;
		}
		[CompilerGenerated]
		set
		{
			GgrmH5LIN63 = value;
		}
	}

	public List<string> GridYNames
	{
		[CompilerGenerated]
		get
		{
			return pyQmHuCTnqT;
		}
		[CompilerGenerated]
		set
		{
			pyQmHuCTnqT = value;
		}
	}

	public int GroupNameSourceIndex
	{
		get
		{
			return PwWmH17eCxW;
		}
		set
		{
			PwWmH17eCxW = value;
			cKOmsQDerAS("GroupNameSourceIndex");
		}
	}

	public ObservableCollection<string> StoryList
	{
		[CompilerGenerated]
		get
		{
			return yIvmH7ZxB2I;
		}
		[CompilerGenerated]
		set
		{
			yIvmH7ZxB2I = value;
		}
	}

	public string SelectedStory
	{
		get
		{
			return p7ZmHOpbvhO;
		}
		set
		{
			p7ZmHOpbvhO = value;
			cKOmsQDerAS("SelectedStory");
		}
	}

	public ICommand RefreshRobotDataCommand
	{
		[CompilerGenerated]
		get
		{
			return XYamHqWdQSB;
		}
	}

	public ICommand FetchForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return CHhmHghNYOl;
		}
	}

	public ICommand CalculateBatchCommand
	{
		[CompilerGenerated]
		get
		{
			return Hd4mHaC0Cfu;
		}
	}

	public ICommand GroupBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return uVNmHKNx4ZR;
		}
	}

	public ICommand OpenGroupConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return GLemHEBH2kB;
		}
	}

	public ICommand OpenRebarConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return soQmH4vFlGh;
		}
	}

	public ICommand ExportRebarConfigExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return EVymHoEfiJE;
		}
	}

	public ICommand SaveSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return dO5mHkPvqrM;
		}
	}

	public ICommand LoadSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return g52mHAenYYC;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void FYwmsw6uemp()
	{
		if (BatchItems == null)
		{
			return;
		}
		foreach (BeamBatchItem batchItem in BatchItems)
		{
			batchItem.ACalcTop = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedTop, isTop: true, ClearSpacingTop);
			batchItem.ACalcBot = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedBot, isTop: false, ClearSpacingBot);
		}
	}

	protected void cKOmsQDerAS([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private void tSTms66fBd8()
	{
		if (ihJmHcd3cgs == null)
		{
			return;
		}
		List<BeamBatchItem> list = BatchItems.Where((BeamBatchItem beamBatchItem_1) => beamBatchItem_1.EtabsName == ihJmHcd3cgs.EtabsName && beamBatchItem_1.StoryName == ihJmHcd3cgs.StoryName).ToList();
		if (list.Count < 3)
		{
			return;
		}
		BeamBatchItem beamBatchItem = list.FirstOrDefault((BeamBatchItem x) => x.Location == "Start");
		BeamBatchItem beamBatchItem2 = list.FirstOrDefault((BeamBatchItem x) => x.Location == "Mid");
		BeamBatchItem beamBatchItem3 = list.FirstOrDefault((BeamBatchItem x) => x.Location == "End");
		if (beamBatchItem == null || beamBatchItem2 == null || beamBatchItem3 == null)
		{
			return;
		}
		DeflectionVM.BeamName = ihJmHcd3cgs.RevitBeamName;
		DeflectionVM.b = ihJmHcd3cgs.b;
		DeflectionVM.h = ihJmHcd3cgs.h;
		DeflectionVM.L = ihJmHcd3cgs.SpanLength / 1000.0;
		DeflectionVM.abv = ihJmHcd3cgs.Cover;
		DeflectionVM.a_prime_bv = ihJmHcd3cgs.Cover;
		DeflectionVM.ConcreteGrade = Input.ConcreteGrade.ToString();
		DeflectionVM.RebarGrade = Input.LongitudinalRebarGrade.ToString();
		double l = DeflectionVM.L;
		double num = l / 6.0;
		double double_ = zpwmsYq5E1h(beamBatchItem, bool_14: false);
		double double_2 = zpwmsYq5E1h(beamBatchItem2, bool_14: false);
		double double_3 = zpwmsYq5E1h(beamBatchItem3, bool_14: false);
		double double_4 = zpwmsYq5E1h(beamBatchItem, bool_14: true);
		double double_5 = zpwmsYq5E1h(beamBatchItem2, bool_14: true);
		double double_6 = zpwmsYq5E1h(beamBatchItem3, bool_14: true);
		double[] m3_7Points_Sls = beamBatchItem.M3_7Points_Sls;
		double[] m3_7Points_Long = beamBatchItem.M3_7Points_Long;
		for (int num2 = 0; num2 < 7; num2++)
		{
			double num3 = 0.0;
			double num4 = 0.0;
			num3 = ((m3_7Points_Sls != null && m3_7Points_Sls.Length == 7) ? Math.Round(m3_7Points_Sls[num2], 2) : Math.Round(khkmsF88n2M((double)num2 * num, l, double_, double_2, double_3), 2));
			num4 = ((m3_7Points_Long != null && m3_7Points_Long.Length == 7) ? Math.Round(m3_7Points_Long[num2], 2) : Math.Round(khkmsF88n2M((double)num2 * num, l, double_4, double_5, double_6), 2));
			DeflectionVM.Points[num2].M1 = num3;
			DeflectionVM.Points[num2].M2 = num4;
			BeamBatchItem beamBatchItem4 = beamBatchItem2;
			if (num2 > 1)
			{
				if (num2 >= 5)
				{
					beamBatchItem4 = beamBatchItem3;
				}
			}
			else
			{
				beamBatchItem4 = beamBatchItem;
			}
			DeflectionVM.Points[num2].TopRebar = beamBatchItem4.RebarProvidedTop ?? "";
			DeflectionVM.Points[num2].BotRebar = beamBatchItem4.RebarProvidedBot ?? "";
		}
	}

	private bool se3msrZJ9EB(object object_1)
	{
		if (object_1 is BeamBatchItem beamBatchItem)
		{
			if (string.IsNullOrEmpty(FilterStory) || !(FilterStory != "Tất cả") || !(beamBatchItem.StoryName != FilterStory))
			{
				if (string.IsNullOrEmpty(FilterGroupName) || !(FilterGroupName != "Tất cả") || !(beamBatchItem.GroupName != FilterGroupName))
				{
					if (string.IsNullOrEmpty(FilterEtabsName) || (!string.IsNullOrEmpty(beamBatchItem.EtabsName) && (beamBatchItem.EtabsName.IndexOf(FilterEtabsName, StringComparison.OrdinalIgnoreCase).Equals(0) || beamBatchItem.EtabsName.Contains(FilterEtabsName))))
					{
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private void ehZmsX9Fgid()
	{
		ICollectionView batchItemsView = BatchItemsView;
		if (batchItemsView != null)
		{
			batchItemsView.Refresh();
		}
	}

	public void Nw7ms001hEP()
	{
		string filterGroupName = FilterGroupName;
		GroupNameList.Clear();
		GroupNameList.Add("Tất cả");
		foreach (string item in (from n in (from b in BatchItems
				where !string.IsNullOrEmpty(b.GroupName)
				select b.GroupName).Distinct()
			orderby n
			select n).ToList())
		{
			GroupNameList.Add(item);
		}
		FilterGroupName = ((!GroupNameList.Contains(filterGroupName)) ? "Tất cả" : filterGroupName);
	}

	public TinhDamRobotTCVNViewModel(UIDocument uidocument_1)
	{
		U6FmHF74qfW = uidocument_1;
		hElmHeFX3em = new RobotApplicationConnector();
		tCkmHlbv14U = new RobotBeamConnector(hElmHeFX3em);
		XYamHqWdQSB = new RobotBeamRelayCommand(IP5msW4XaST);
		CHhmHghNYOl = new RobotBeamRelayCommand(X8gms8lPo1f);
		Hd4mHaC0Cfu = new RobotBeamRelayCommand(B5HmsuYfvOW);
		uVNmHKNx4ZR = new RobotBeamRelayCommand(Vp7msEc8k69);
		GLemHEBH2kB = new RobotBeamRelayCommand(u29msaS1Lui);
		soQmH4vFlGh = new RobotBeamRelayCommand(dEimsqXoB8X);
		EVymHoEfiJE = new RobotBeamRelayCommand(qQZmsg74NAx);
		dO5mHkPvqrM = new RobotBeamRelayCommand(mTDmsoUAmNJ);
		g52mHAenYYC = new RobotBeamRelayCommand(UrxmskoGGbV);
	}

	private void q4Qms2vaHA8(BeamBatchItem beamBatchItem_1)
	{
		if (beamBatchItem_1 != null)
		{
			beamBatchItem_1.DepthMethod = (EffectiveDepthMethod)EffectiveDepthMethodIndex;
			beamBatchItem_1.FixedAValue = FixedAValue;
			beamBatchItem_1.CoverChanged -= vqMmsyN2cBB;
			beamBatchItem_1.CoverChanged += vqMmsyN2cBB;
			beamBatchItem_1.PropertyChanged -= EITmsSqHpnK;
			beamBatchItem_1.PropertyChanged += EITmsSqHpnK;
			beamBatchItem_1.ShearCheckRequested -= T2cmsfoKUC7;
			beamBatchItem_1.ShearCheckRequested += T2cmsfoKUC7;
		}
	}

	private void T2cmsfoKUC7(object sender, EventArgs e)
	{
		if (sender is BeamBatchItem beamBatchItem_)
		{
			otCmsIAPHES(beamBatchItem_);
		}
	}

	private void otCmsIAPHES(BeamBatchItem beamBatchItem_1)
	{
		if (beamBatchItem_1 == null)
		{
			return;
		}
		try
		{
			double num = Math.Max(beamBatchItem_1.ACalcTop, beamBatchItem_1.ACalcBot);
			if (num <= 0.0)
			{
				num = beamBatchItem_1.Cover;
			}
			BeamDesignInput beamDesignInput = cj3msOxV7mP(beamBatchItem_1, 0.0, num);
			beamDesignInput.ShearQ = Math.Abs(beamBatchItem_1.ShearQ);
			BeamShearResult beamShearResult = BeamShearCalculator.Calculate(beamDesignInput);
			beamBatchItem_1.QuProvided = Math.Round(beamShearResult.Qb + beamShearResult.QswProvided, 2);
			beamBatchItem_1.QswRequired = beamShearResult.QswRequired;
			beamBatchItem_1.IsPassShear = beamShearResult.IsPass;
		}
		catch
		{
			beamBatchItem_1.IsPassShear = false;
		}
	}

	private void vqMmsyN2cBB(object object_1, double double_4)
	{
		BeamBatchItem beamBatchItem = object_1 as BeamBatchItem;
		if (oR4mHY5dAjm || beamBatchItem == null)
		{
			return;
		}
		try
		{
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(Input.ConcreteGrade);
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(Input.StirrupRebarGrade);
			beamBatchItem.Rbt = concrete.Rbt;
			beamBatchItem.Rsw = b05F6bjIu0jYBC0XB7u3.Rsw;
			if (!(Math.Abs(beamBatchItem.MomentTop) <= 0.0))
			{
				BeamFlexureResult beamFlexureResult2 = BeamFlexureCalculator.Calculate(cj3msOxV7mP(beamBatchItem, Math.Abs(beamBatchItem.MomentTop), beamBatchItem.ACalcTop));
				beamBatchItem.AsRequiredTop = Math.Round(beamFlexureResult2.AsRequired, 2);
			}
			if (Math.Abs(beamBatchItem.MomentBot) > 0.0)
			{
				BeamFlexureResult beamFlexureResult3 = BeamFlexureCalculator.Calculate(cj3msOxV7mP(beamBatchItem, Math.Abs(beamBatchItem.MomentBot), beamBatchItem.ACalcBot));
				beamBatchItem.AsRequiredBot = Math.Round(beamFlexureResult3.AsRequired, 2);
			}
			otCmsIAPHES(beamBatchItem);
			beamBatchItem.EvaluatePassFail();
		}
		catch
		{
		}
	}

	private void EITmsSqHpnK(object sender, PropertyChangedEventArgs e)
	{
		if (oR4mHY5dAjm || (e.PropertyName != "RebarProvidedTop" && e.PropertyName != "RebarProvidedBot") || !(sender is BeamBatchItem beamBatchItem))
		{
			return;
		}
		try
		{
			if (e.PropertyName == "RebarProvidedTop" && Math.Abs(beamBatchItem.MomentTop) > 0.0)
			{
				BeamFlexureResult beamFlexureResult2 = BeamFlexureCalculator.Calculate(cj3msOxV7mP(beamBatchItem, Math.Abs(beamBatchItem.MomentTop), beamBatchItem.ACalcTop));
				beamBatchItem.AsRequiredTop = Math.Round(beamFlexureResult2.AsRequired, 2);
			}
			if (e.PropertyName == "RebarProvidedBot" && Math.Abs(beamBatchItem.MomentBot) > 0.0)
			{
				BeamFlexureResult beamFlexureResult3 = BeamFlexureCalculator.Calculate(cj3msOxV7mP(beamBatchItem, Math.Abs(beamBatchItem.MomentBot), beamBatchItem.ACalcBot));
				beamBatchItem.AsRequiredBot = Math.Round(beamFlexureResult3.AsRequired, 2);
			}
			if (!(Math.Abs(beamBatchItem.MomentServiceLTop) <= 0.0) || Math.Abs(beamBatchItem.MomentServiceSTop) > 0.0)
			{
				BeamDesignInput beamDesignInput = cj3msOxV7mP(beamBatchItem, Math.Abs(beamBatchItem.MomentTop), beamBatchItem.ACalcTop, Math.Abs(beamBatchItem.MomentServiceSTop), Math.Abs(beamBatchItem.MomentServiceLTop));
				beamDesignInput.LongitudinalBarDiameter = VhFms7L50DN(beamBatchItem.RebarProvidedTop);
				CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(beamDesignInput, beamBatchItem.AsProvidedTopArea, beamBatchItem.AsProvidedBotArea, beamBatchItem.ACalcTop, beamBatchItem.ACalcBot);
				beamBatchItem.CrackWidthTop = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
				beamBatchItem.IsPassCrackTop = crackCheckResult.IsPass;
			}
			if (!(Math.Abs(beamBatchItem.MomentServiceLBot) <= 0.0) || Math.Abs(beamBatchItem.MomentServiceSBot) > 0.0)
			{
				BeamDesignInput beamDesignInput2 = cj3msOxV7mP(beamBatchItem, Math.Abs(beamBatchItem.MomentBot), beamBatchItem.ACalcBot, Math.Abs(beamBatchItem.MomentServiceSBot), Math.Abs(beamBatchItem.MomentServiceLBot));
				beamDesignInput2.LongitudinalBarDiameter = VhFms7L50DN(beamBatchItem.RebarProvidedBot);
				CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(beamDesignInput2, beamBatchItem.AsProvidedBotArea, beamBatchItem.AsProvidedTopArea, beamBatchItem.ACalcBot, beamBatchItem.ACalcTop);
				beamBatchItem.CrackWidthBot = Math.Round(Math.Max(crackCheckResult2.AcrcLong, crackCheckResult2.AcrcShort), 3);
				beamBatchItem.IsPassCrackBot = crackCheckResult2.IsPass;
			}
			otCmsIAPHES(beamBatchItem);
			beamBatchItem.EvaluatePassFail();
			tSTms66fBd8();
		}
		catch
		{
		}
	}

	private void IP5msW4XaST(object object_1)
	{
		if (hElmHeFX3em.Connect())
		{
			string text = tCkmHlbv14U.TZnms9RwnfF();
			if (!string.IsNullOrWhiteSpace(text))
			{
				ConnectionStatus = "Đã kết nối Robot: " + text;
				List<string> list = tCkmHlbv14U.VQwmsxAxuJd();
				RobotLoadCombos.Clear();
				UlsComboItems.Clear();
				foreach (string item in list)
				{
					RobotLoadCombos.Add(item);
					bool isSelected = item.Contains("ULS") || item.Contains("TTGH1");
					UlsComboItems.Add(new RobotFilterItem
					{
						Name = item,
						IsSelected = isSelected
					});
				}
				if (RobotLoadCombos.Any())
				{
					SelectedSlsCombo = RobotLoadCombos.FirstOrDefault((string c) => c.Contains("SLS1") || c.Contains("SLS") || c.Contains("TTGH2"));
					SelectedSlsLongCombo = RobotLoadCombos.FirstOrDefault((string c) => c.Contains("SLS2") || (c.Contains("SLS") && !c.Contains("1")) || c.Contains("TTGH2"));
				}
				List<string> list2 = tCkmHlbv14U.QtKmsmBW449();
				StoryList.Clear();
				StoryList.Add("Tất cả");
				StoryList.Add("Cấu kiện đang chọn");
				foreach (string item2 in list2)
				{
					StoryList.Add(item2);
				}
				if (StoryList.Any())
				{
					SelectedStory = StoryList[0];
				}
				tCkmHlbv14U.nLpmscZn8GG(out var list_, out var list_2, out var list_3, out var list_4);
				GridXs = list_;
				GridXNames = list_2;
				GridYs = list_3;
				GridYNames = list_4;
				cKOmsQDerAS("GridXs");
			}
			else
			{
				ConnectionStatus = "LỖI: Bị kẹt bởi tiến trình Robot chạy ngầm (Zombie Process)!";
				MessageBox.Show("Robot Structural Analysis trả về một dự án trống rỗng!\n\nĐiều này là do COM bị móc vào một tiến trình 'Robot.exe' đang chạy ngầm trong máy tính (Zombie Process).\n\nCÁCH XỬ LÝ:\n1. Mở Task Manager (Ctrl + Shift + Esc).\n2. Tìm các tiến trình 'Robot Structural Analysis' nào không có giao diện hiển thị, nhấp chuột phải và chọn End Task (Dừng).\n3. Bấm lại nút Kết nối ở đây.", "Bẫy Zombie Process", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			ConnectionStatus = "Mở khóa thất bại: " + (hElmHeFX3em.LastError ?? "Không tìm thấy Robot đang mở");
		}
	}

	private void X8gms8lPo1f(object object_1)
	{
		if (!hElmHeFX3em.IsConnected)
		{
			return;
		}
		List<string> list_ = (from c in UlsComboItems
			where c.IsSelected
			select c.Name).ToList();
		List<BeamBatchItem> list = tCkmHlbv14U.gHWmsjRunu7(SelectedStory, list_, SelectedSlsCombo, SelectedSlsLongCombo, out var list_2, out var _);
		BatchItems.Clear();
		foreach (BeamBatchItem item in list)
		{
			item.Cover = GlobalCover;
			q4Qms2vaHA8(item);
			BatchItems.Add(item);
		}
		ColumnPlanItems.Clear();
		foreach (PlanColumnItem item2 in list_2)
		{
			ColumnPlanItems.Add(item2);
		}
		hbLms4XMeD5();
		ConnectionStatus = $"Đã lấy xong nội lực cho {list.Count} mặt cắt!";
	}

	private double oKqms5JbIew()
	{
		if (!double.TryParse(rD4mHVUG5v8, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || result < 1.0 || !(result <= 2.0))
		{
			return 1.1;
		}
		return result;
	}

	private void B5HmsuYfvOW(object object_1)
	{
		if (BatchItems.Count == 0)
		{
			return;
		}
		ConnectionStatus = "Đang tính toán As và bề rộng vết nứt...";
		oR4mHY5dAjm = true;
		try
		{
			BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
			config.AutoCheckCrack = AutoCheckCrack;
			double num = oKqms5JbIew();
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(Input.ConcreteGrade);
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(Input.StirrupRebarGrade);
			double rbt = concrete.Rbt;
			double rsw = (config.StirrupRsw = b05F6bjIu0jYBC0XB7u3.Rsw);
			List<BeamBatchItem> list = ((!string.IsNullOrEmpty(SelectedStory) && SelectedStory != "Tất cả" && SelectedStory != "Cấu kiện đang chọn") ? BatchItems.Where((BeamBatchItem beamBatchItem_1) => beamBatchItem_1.StoryName == SelectedStory).ToList() : BatchItems.ToList());
			foreach (BeamBatchItem item in list)
			{
				item.Rbt = rbt;
				item.Rsw = rsw;
				BeamDesignInput input = cj3msOxV7mP(item, Math.Abs(item.MomentTop), item.Cover);
				if (Math.Abs(item.MomentTop) <= 0.0)
				{
					item.AsRequiredTop = 0.0;
					item.RebarProvidedTop = BeamRebarArranger.TKhjwy4WyQH(item.b, 0.0, config);
				}
				else
				{
					BeamFlexureResult beamFlexureResult2 = BeamFlexureCalculator.Calculate(input);
					item.AsRequiredTop = Math.Round(beamFlexureResult2.AsRequired, 2);
					item.RebarProvidedTop = BeamRebarArranger.TKhjwy4WyQH(item.b, item.AsRequiredTop * num, config);
				}
				if (!(Math.Abs(item.MomentTop) <= 0.0))
				{
					BeamFlexureResult beamFlexureResult3 = BeamFlexureCalculator.Calculate(cj3msOxV7mP(item, Math.Abs(item.MomentTop), item.ACalcTop));
					item.AsRequiredTop = Math.Round(beamFlexureResult3.AsRequired, 2);
					item.EvaluatePassFail();
				}
				BeamDesignInput input2 = cj3msOxV7mP(item, Math.Abs(item.MomentBot), item.Cover);
				if (Math.Abs(item.MomentBot) <= 0.0)
				{
					item.AsRequiredBot = 0.0;
					item.RebarProvidedBot = BeamRebarArranger.TKhjwy4WyQH(item.b, 0.0, config);
				}
				else
				{
					BeamFlexureResult beamFlexureResult4 = BeamFlexureCalculator.Calculate(input2);
					item.AsRequiredBot = Math.Round(beamFlexureResult4.AsRequired, 2);
					item.RebarProvidedBot = BeamRebarArranger.TKhjwy4WyQH(item.b, item.AsRequiredBot * num, config);
				}
				if (!(Math.Abs(item.MomentBot) <= 0.0))
				{
					BeamFlexureResult beamFlexureResult5 = BeamFlexureCalculator.Calculate(cj3msOxV7mP(item, Math.Abs(item.MomentBot), item.ACalcBot));
					item.AsRequiredBot = Math.Round(beamFlexureResult5.AsRequired, 2);
					item.EvaluatePassFail();
				}
				if (!(Math.Abs(item.MomentServiceLTop) <= 0.0) || Math.Abs(item.MomentServiceSTop) > 0.0)
				{
					BeamDesignInput beamDesignInput = cj3msOxV7mP(item, Math.Abs(item.MomentTop), item.ACalcTop, Math.Abs(item.MomentServiceSTop), Math.Abs(item.MomentServiceLTop));
					beamDesignInput.LongitudinalBarDiameter = VhFms7L50DN(item.RebarProvidedTop);
					CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(beamDesignInput, item.AsProvidedTopArea, item.AsProvidedBotArea, item.ACalcTop, item.ACalcBot);
					item.CrackWidthTop = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
					item.IsPassCrackTop = crackCheckResult.IsPass;
				}
				else
				{
					item.CrackWidthTop = 0.0;
					item.IsPassCrackTop = true;
				}
				if (!(Math.Abs(item.MomentServiceLBot) <= 0.0) || Math.Abs(item.MomentServiceSBot) > 0.0)
				{
					BeamDesignInput beamDesignInput2 = cj3msOxV7mP(item, Math.Abs(item.MomentBot), item.ACalcBot, Math.Abs(item.MomentServiceSBot), Math.Abs(item.MomentServiceLBot));
					beamDesignInput2.LongitudinalBarDiameter = VhFms7L50DN(item.RebarProvidedBot);
					CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(beamDesignInput2, item.AsProvidedBotArea, item.AsProvidedTopArea, item.ACalcBot, item.ACalcTop);
					item.CrackWidthBot = Math.Round(Math.Max(crackCheckResult2.AcrcLong, crackCheckResult2.AcrcShort), 3);
					item.IsPassCrackBot = crackCheckResult2.IsPass;
				}
				else
				{
					item.CrackWidthBot = 0.0;
					item.IsPassCrackBot = true;
				}
				BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH = BeamRebarArranger.u5bjwWiO0qa(item.b, item.h, Math.Abs(item.ShearQ), config, item.Location);
				item.StirrupLegs = ihEFFOBcapKuAA1X8AH.wIcBcKCwBUx;
				item.StirrupDiam = ihEFFOBcapKuAA1X8AH.Diameter;
				item.StirrupSpacing = ihEFFOBcapKuAA1X8AH.Spacing;
				item.StirrupProvided = ihEFFOBcapKuAA1X8AH.ToString();
				otCmsIAPHES(item);
				item.EvaluatePassFail();
			}
			List<IGrouping<string, BeamBatchItem>> list2 = (from i in list
				where !string.IsNullOrEmpty(i.GroupName)
				group i by i.GroupName).ToList();
			foreach (IGrouping<string, BeamBatchItem> item2 in list2)
			{
				List<BeamBatchItem> list3 = item2.ToList();
				if (list3.Count <= 1)
				{
					continue;
				}
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = double.MaxValue;
				foreach (BeamBatchItem item3 in list3)
				{
					if (!(item3.AsRequiredTop <= num2))
					{
						num2 = item3.AsRequiredTop;
					}
					if (!(item3.AsRequiredBot <= num3))
					{
						num3 = item3.AsRequiredBot;
					}
					if (item3.b < num4)
					{
						num4 = item3.b;
					}
				}
				string text = RQfms1gsqGT(BeamRebarArranger.TKhjwy4WyQH(num4, num2 * num, config));
				double num5 = BeamBatchItem.ParseRebarArea(text);
				int value = VhFms7L50DN(text);
				string text2 = RQfms1gsqGT(BeamRebarArranger.TKhjwy4WyQH(num4, num3 * num, config));
				double num6 = BeamBatchItem.ParseRebarArea(text2);
				int value2 = VhFms7L50DN(text2);
				List<List<string>> list4 = BeamDesignToRevitMapper.hC5j24mFAQZ(list3);
				Dictionary<string, int> SWWb1vjvv4g = new Dictionary<string, int>();
				foreach (List<string> item4 in list4)
				{
					for (int num7 = 0; num7 < item4.Count; num7++)
					{
						SWWb1vjvv4g[item4[num7]] = num7;
					}
				}
				foreach (var item5 in from it in list3
					group it by new
					{
						SpanIdx = (SWWb1vjvv4g.ContainsKey(it.EtabsName ?? "") ? SWWb1vjvv4g[it.EtabsName ?? ""] : 0),
						Loc = it.Location
					})
				{
					List<BeamBatchItem> list5 = item5.ToList();
					double num8 = list5.Max((BeamBatchItem x) => x.AsRequiredTop);
					double num9 = list5.Max((BeamBatchItem x) => x.AsRequiredBot);
					double double_ = list5.Max((BeamBatchItem x) => Math.Abs(x.ShearQ));
					double double_2 = list5.Min((BeamBatchItem x) => x.b);
					double double_3 = list5.Min((BeamBatchItem x) => x.h);
					double num10 = num8 * num;
					string rebarProvidedTop = ((num10 > 0.0 && !(num10 <= num5)) ? BeamRebarArranger.TKhjwy4WyQH(double_2, num10, config, value) : text);
					double num11 = num9 * num;
					string rebarProvidedBot = ((num11 > 0.0 && !(num11 <= num6)) ? BeamRebarArranger.TKhjwy4WyQH(double_2, num11, config, value2) : text2);
					BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH2 = BeamRebarArranger.u5bjwWiO0qa(double_2, double_3, double_, config, item5.Key.Loc);
					foreach (BeamBatchItem item6 in list5)
					{
						item6.RebarProvidedTop = rebarProvidedTop;
						item6.RebarProvidedBot = rebarProvidedBot;
						item6.StirrupLegs = ihEFFOBcapKuAA1X8AH2.wIcBcKCwBUx;
						item6.StirrupDiam = ihEFFOBcapKuAA1X8AH2.Diameter;
						item6.StirrupSpacing = ihEFFOBcapKuAA1X8AH2.Spacing;
						item6.StirrupProvided = ihEFFOBcapKuAA1X8AH2.ToString();
						otCmsIAPHES(item6);
						item6.EvaluatePassFail();
					}
				}
				foreach (BeamBatchItem item7 in list3)
				{
					if (!(Math.Abs(item7.MomentServiceLTop) <= 0.0) || Math.Abs(item7.MomentServiceSTop) > 0.0)
					{
						BeamDesignInput beamDesignInput3 = cj3msOxV7mP(item7, Math.Abs(item7.MomentTop), item7.ACalcTop, Math.Abs(item7.MomentServiceSTop), Math.Abs(item7.MomentServiceLTop));
						beamDesignInput3.LongitudinalBarDiameter = VhFms7L50DN(item7.RebarProvidedTop);
						CrackCheckResult crackCheckResult3 = BeamCrackCalculator.Calculate(beamDesignInput3, item7.AsProvidedTopArea, item7.AsProvidedBotArea, item7.ACalcTop, item7.ACalcBot);
						item7.CrackWidthTop = Math.Round(Math.Max(crackCheckResult3.AcrcLong, crackCheckResult3.AcrcShort), 3);
						item7.IsPassCrackTop = crackCheckResult3.IsPass;
					}
					if (!(Math.Abs(item7.MomentServiceLBot) <= 0.0) || Math.Abs(item7.MomentServiceSBot) > 0.0)
					{
						BeamDesignInput beamDesignInput4 = cj3msOxV7mP(item7, Math.Abs(item7.MomentBot), item7.ACalcBot, Math.Abs(item7.MomentServiceSBot), Math.Abs(item7.MomentServiceLBot));
						beamDesignInput4.LongitudinalBarDiameter = VhFms7L50DN(item7.RebarProvidedBot);
						CrackCheckResult crackCheckResult4 = BeamCrackCalculator.Calculate(beamDesignInput4, item7.AsProvidedBotArea, item7.AsProvidedTopArea, item7.ACalcBot, item7.ACalcTop);
						item7.CrackWidthBot = Math.Round(Math.Max(crackCheckResult4.AcrcLong, crackCheckResult4.AcrcShort), 3);
						item7.IsPassCrackBot = crackCheckResult4.IsPass;
					}
					item7.EvaluatePassFail();
				}
			}
			if (config.AutoCheckCrack)
			{
				bool flag = false;
				foreach (BeamBatchItem item8 in list)
				{
					if (!item8.IsPassCrackTop && (!(Math.Abs(item8.MomentServiceLTop) <= 0.0) || Math.Abs(item8.MomentServiceSTop) > 0.0))
					{
						BeamDesignInput beamDesignInput5 = cj3msOxV7mP(item8, Math.Abs(item8.MomentTop), item8.ACalcTop, Math.Abs(item8.MomentServiceSTop), Math.Abs(item8.MomentServiceLTop));
						beamDesignInput5.LongitudinalBarDiameter = VhFms7L50DN(item8.RebarProvidedTop);
						double num12 = BeamCrackCalculator.tjNjXSBWgV1(beamDesignInput5, item8.AsRequiredTop, item8.ACalcTop, item8.ACalcBot);
						if (!(num12 <= item8.AsRequiredTop + 0.01))
						{
							item8.AsRequiredTop = Math.Round(num12, 2);
							item8.RebarProvidedTop = BeamRebarArranger.TKhjwy4WyQH(item8.b, num12 * num, config);
							beamDesignInput5.LongitudinalBarDiameter = VhFms7L50DN(item8.RebarProvidedTop);
							CrackCheckResult crackCheckResult5 = BeamCrackCalculator.Calculate(beamDesignInput5, item8.AsProvidedTopArea, item8.AsProvidedBotArea, item8.ACalcTop, item8.ACalcBot);
							item8.CrackWidthTop = Math.Round(Math.Max(crackCheckResult5.AcrcLong, crackCheckResult5.AcrcShort), 3);
							item8.IsPassCrackTop = crackCheckResult5.IsPass;
							item8.EvaluatePassFail();
							flag = true;
						}
					}
					if (!item8.IsPassCrackBot && (!(Math.Abs(item8.MomentServiceLBot) <= 0.0) || Math.Abs(item8.MomentServiceSBot) > 0.0))
					{
						BeamDesignInput beamDesignInput6 = cj3msOxV7mP(item8, Math.Abs(item8.MomentBot), item8.ACalcBot, Math.Abs(item8.MomentServiceSBot), Math.Abs(item8.MomentServiceLBot));
						beamDesignInput6.LongitudinalBarDiameter = VhFms7L50DN(item8.RebarProvidedBot);
						double num13 = BeamCrackCalculator.tjNjXSBWgV1(beamDesignInput6, item8.AsRequiredBot, item8.ACalcBot, item8.ACalcTop);
						if (num13 > item8.AsRequiredBot + 0.01)
						{
							item8.AsRequiredBot = Math.Round(num13, 2);
							item8.RebarProvidedBot = BeamRebarArranger.TKhjwy4WyQH(item8.b, num13 * num, config);
							beamDesignInput6.LongitudinalBarDiameter = VhFms7L50DN(item8.RebarProvidedBot);
							CrackCheckResult crackCheckResult6 = BeamCrackCalculator.Calculate(beamDesignInput6, item8.AsProvidedBotArea, item8.AsProvidedTopArea, item8.ACalcBot, item8.ACalcTop);
							item8.CrackWidthBot = Math.Round(Math.Max(crackCheckResult6.AcrcLong, crackCheckResult6.AcrcShort), 3);
							item8.IsPassCrackBot = crackCheckResult6.IsPass;
							item8.EvaluatePassFail();
							flag = true;
						}
					}
				}
				if (flag)
				{
					foreach (IGrouping<string, BeamBatchItem> item9 in list2)
					{
						List<BeamBatchItem> list6 = item9.ToList();
						if (list6.Count <= 1)
						{
							continue;
						}
						double num14 = list6.Max((BeamBatchItem x) => x.AsRequiredTop);
						double num15 = list6.Max((BeamBatchItem x) => x.AsRequiredBot);
						double double_4 = list6.Min((BeamBatchItem x) => x.b);
						string text3 = RQfms1gsqGT(BeamRebarArranger.TKhjwy4WyQH(double_4, num14 * num, config));
						double num16 = BeamBatchItem.ParseRebarArea(text3);
						int value3 = VhFms7L50DN(text3);
						string text4 = RQfms1gsqGT(BeamRebarArranger.TKhjwy4WyQH(double_4, num15 * num, config));
						double num17 = BeamBatchItem.ParseRebarArea(text4);
						int value4 = VhFms7L50DN(text4);
						List<List<string>> list7 = BeamDesignToRevitMapper.hC5j24mFAQZ(list6);
						Dictionary<string, int> G4Db1GO6Ix6 = new Dictionary<string, int>();
						foreach (List<string> item10 in list7)
						{
							for (int num18 = 0; num18 < item10.Count; num18++)
							{
								G4Db1GO6Ix6[item10[num18]] = num18;
							}
						}
						foreach (var item11 in from it in list6
							group it by new
							{
								SpanIdx = (G4Db1GO6Ix6.ContainsKey(it.EtabsName ?? "") ? G4Db1GO6Ix6[it.EtabsName ?? ""] : 0),
								Loc = it.Location
							})
						{
							List<BeamBatchItem> list8 = item11.ToList();
							double num19 = list8.Max((BeamBatchItem x) => x.AsRequiredTop);
							double num20 = list8.Max((BeamBatchItem x) => x.AsRequiredBot);
							double double_5 = list8.Min((BeamBatchItem x) => x.b);
							double num21 = num19 * num;
							string rebarProvidedTop2 = ((num21 > 0.0 && !(num21 <= num16)) ? BeamRebarArranger.TKhjwy4WyQH(double_5, num21, config, value3) : text3);
							double num22 = num20 * num;
							string rebarProvidedBot2 = ((num22 > 0.0 && !(num22 <= num17)) ? BeamRebarArranger.TKhjwy4WyQH(double_5, num22, config, value4) : text4);
							foreach (BeamBatchItem item12 in list8)
							{
								item12.RebarProvidedTop = rebarProvidedTop2;
								item12.RebarProvidedBot = rebarProvidedBot2;
							}
						}
						foreach (BeamBatchItem item13 in list6)
						{
							if (!(Math.Abs(item13.MomentServiceLTop) <= 0.0) || Math.Abs(item13.MomentServiceSTop) > 0.0)
							{
								BeamDesignInput beamDesignInput7 = cj3msOxV7mP(item13, Math.Abs(item13.MomentTop), item13.ACalcTop, Math.Abs(item13.MomentServiceSTop), Math.Abs(item13.MomentServiceLTop));
								beamDesignInput7.LongitudinalBarDiameter = VhFms7L50DN(item13.RebarProvidedTop);
								CrackCheckResult crackCheckResult7 = BeamCrackCalculator.Calculate(beamDesignInput7, item13.AsProvidedTopArea, item13.AsProvidedBotArea, item13.ACalcTop, item13.ACalcBot);
								item13.CrackWidthTop = Math.Round(Math.Max(crackCheckResult7.AcrcLong, crackCheckResult7.AcrcShort), 3);
								item13.IsPassCrackTop = crackCheckResult7.IsPass;
							}
							if (!(Math.Abs(item13.MomentServiceLBot) <= 0.0) || Math.Abs(item13.MomentServiceSBot) > 0.0)
							{
								BeamDesignInput beamDesignInput8 = cj3msOxV7mP(item13, Math.Abs(item13.MomentBot), item13.ACalcBot, Math.Abs(item13.MomentServiceSBot), Math.Abs(item13.MomentServiceLBot));
								beamDesignInput8.LongitudinalBarDiameter = VhFms7L50DN(item13.RebarProvidedBot);
								CrackCheckResult crackCheckResult8 = BeamCrackCalculator.Calculate(beamDesignInput8, item13.AsProvidedBotArea, item13.AsProvidedTopArea, item13.ACalcBot, item13.ACalcTop);
								item13.CrackWidthBot = Math.Round(Math.Max(crackCheckResult8.AcrcLong, crackCheckResult8.AcrcShort), 3);
								item13.IsPassCrackBot = crackCheckResult8.IsPass;
							}
							otCmsIAPHES(item13);
							item13.EvaluatePassFail();
						}
					}
				}
			}
			tSTms66fBd8();
			ICollectionView defaultView = CollectionViewSource.GetDefaultView(BatchItems);
			if (defaultView != null)
			{
				defaultView.Refresh();
			}
			ConnectionStatus = $"Đã thiết kế xong cốt thép cho {list.Count} mặt cắt dầm!";
		}
		catch (Exception ex)
		{
			ConnectionStatus = "Lỗi tính toán: " + ex.Message;
		}
		finally
		{
			oR4mHY5dAjm = false;
		}
	}

	private static string RQfms1gsqGT(string string_12)
	{
		if (!string.IsNullOrWhiteSpace(string_12))
		{
			return string_12.Split('+')[0].Trim();
		}
		return string_12;
	}

	private static int VhFms7L50DN(string string_12)
	{
		if (!string.IsNullOrWhiteSpace(string_12))
		{
			try
			{
				string[] array = string_12.ToLower().Split('+')[0].Trim().Split('d');
				if (array.Length == 2 && int.TryParse(array[1], out var result))
				{
					return result;
				}
			}
			catch
			{
			}
			return 0;
		}
		return 0;
	}

	private BeamDesignInput cj3msOxV7mP(BeamBatchItem beamBatchItem_1, double double_4, double double_5, double double_6 = 0.0, double double_7 = 0.0)
	{
		return new BeamDesignInput
		{
			ConcreteGrade = Input.ConcreteGrade,
			LongitudinalRebarGrade = Input.LongitudinalRebarGrade,
			StirrupRebarGrade = Input.StirrupRebarGrade,
			Width = beamBatchItem_1.b,
			Height = beamBatchItem_1.h,
			Cover = double_5,
			MomentM = double_4,
			ShearQ = Math.Abs(beamBatchItem_1.ShearQ),
			MomentServiceS = double_6,
			MomentServiceL = double_7,
			SpanLength = beamBatchItem_1.SpanLength,
			BoundaryCondition = Input.BoundaryCondition,
			CrackLimitShort = Input.CrackLimitShort,
			CrackLimitLong = Input.CrackLimitLong,
			StirrupDiameter = beamBatchItem_1.StirrupDiam,
			StirrupSpacing = beamBatchItem_1.StirrupSpacing,
			StirrupLegs = beamBatchItem_1.StirrupLegs,
			Location = beamBatchItem_1.Location,
			UseAhLimit = UseAhLimit,
			AhLimit = AhLimitValue
		};
	}

	private void dEimsqXoB8X(object object_1)
	{
		new RebarConfigWindow((BatchItems != null) ? (from b in (from x in BatchItems
				select x.b into b
				where b > 50.0
				select b).Distinct()
			orderby b
			select b).ToList() : null).ShowDialog();
		if (BatchItems != null && BatchItems.Count > 0)
		{
			B5HmsuYfvOW(null);
		}
	}

	private void qQZmsg74NAx(object object_1)
	{
		if (BatchItems == null || BatchItems.Count == 0)
		{
			MessageBox.Show("Chưa có dữ liệu dầm để xuất file Excel cấu hình thép!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Excel Workbook (*.xlsx)|*.xlsx",
				Title = "Xuất File Excel Cấu Hình Vẽ Thép Dầm",
				FileName = $"CauHinhThepDam_Robot_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
				config.AutoCheckCrack = AutoCheckCrack;
				config.StirrupRsw = MaterialPropertyTables.yBfjIkkTI0I(Input.StirrupRebarGrade).Rsw;
				List<BeamRebarTableRow> list = new BeamDesignToRevitMapper().g8Xj2a14lGY(BatchItems, config, Input);
				BeamConfigExcelExporter.IeNsezpqibx(saveFileDialog.FileName, list);
				ConnectionStatus = $"Đã xuất {list.Count} dòng cấu hình thép dầm ra Excel!";
				MessageBox.Show($"Đã xuất thành công {list.Count} dòng cấu hình vẽ thép dầm ra file Excel:\n{saveFileDialog.FileName}", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi xuất Excel cấu hình thép dầm:\n" + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void u29msaS1Lui(object object_1)
	{
		BeamGroupConfigViewModel Qleb16nBdS4 = new BeamGroupConfigViewModel();
		IEnumerable<string> ienumerable_ = (from b in BatchItems
			where !string.IsNullOrEmpty(b.StoryName)
			select b.StoryName).Distinct();
		Qleb16nBdS4.vddjQ6DiDNo(ienumerable_);
		Qleb16nBdS4.AqFjQ1CWTOy = () =>
		{
			TNGmsKPLrmr(Qleb16nBdS4.Config, Qleb16nBdS4);
		};
		Qleb16nBdS4.pXSjQ7NaH0c = () =>
		{
			foreach (BeamBatchItem batchItem in BatchItems)
			{
				batchItem.GroupName = "";
				batchItem.GroupDetailName = "";
			}
			ICollectionView batchItemsView = BatchItemsView;
			if (batchItemsView != null)
			{
				batchItemsView.Refresh();
			}
			Nw7ms001hEP();
			ConnectionStatus = "Đã bỏ nhóm tất cả dầm.";
		};
		new BeamGroupConfigWindow(Qleb16nBdS4).Show();
	}

	private void TNGmsKPLrmr(BeamGroupConfig beamGroupConfig_0, BeamGroupConfigViewModel beamGroupConfigViewModel_0 = null)
	{
		if (BatchItems.Count == 0)
		{
			return;
		}
		try
		{
			ConnectionStatus = "Đang chạy thuật toán gom nhóm dầm tắt...";
			List<BeamBatchItem> list = (from b in BatchItems
				group b by b.EtabsName into g
				select g.First()).ToList();
			List<BeamGroupingSegment> list2 = new List<BeamGroupingSegment>();
			foreach (BeamBatchItem item in list)
			{
				double[] double_ = new double[2] { item.X1, item.Y1 };
				double[] double_2 = new double[2] { item.X2, item.Y2 };
				list2.Add(new BeamGroupingSegment(item, double_, double_2));
			}
			BeamGroupingEngine beamGroupingEngine = new BeamGroupingEngine();
			if (!beamGroupConfig_0.MultiStoryGrouping)
			{
				foreach (IGrouping<string, BeamGroupingSegment> item2 in from g in list2
					group g by g.Item.StoryName)
				{
					List<BeamGroupingSegment> list_ = item2.ToList();
					string string_ = ((beamGroupConfigViewModel_0 == null) ? (item2.Key ?? "") : beamGroupConfigViewModel_0.hJpjQrKBScT(item2.Key ?? ""));
					beamGroupingEngine.fv2jQsxoq2f(list_, beamGroupConfig_0, string_);
				}
			}
			else
			{
				beamGroupingEngine.fv2jQsxoq2f(list2, beamGroupConfig_0);
			}
			foreach (BeamBatchItem conb12phcAo in BatchItems)
			{
				BeamBatchItem beamBatchItem = list.FirstOrDefault((BeamBatchItem b) => b.EtabsName == conb12phcAo.EtabsName);
				if (beamBatchItem != null)
				{
					conb12phcAo.GroupName = beamBatchItem.GroupName;
					conb12phcAo.GroupDetailName = beamBatchItem.GroupDetailName;
				}
			}
			Dictionary<string, int> EBkb1XlDbip = new Dictionary<string, int>
			{
				{ "Left", 0 },
				{ "Start", 0 },
				{ "Mid", 1 },
				{ "Right", 2 },
				{ "End", 2 }
			};
			List<BeamBatchItem> list3 = (from i in BatchItems
				orderby i.GroupName ?? "", i.EtabsName, (!EBkb1XlDbip.ContainsKey(i.Location)) ? 9 : EBkb1XlDbip[i.Location]
				select i).ToList();
			BatchItems.Clear();
			foreach (BeamBatchItem item3 in list3)
			{
				BatchItems.Add(item3);
			}
			hbLms4XMeD5();
			ICollectionView batchItemsView = BatchItemsView;
			if (batchItemsView != null)
			{
				batchItemsView.Refresh();
			}
			Nw7ms001hEP();
			ConnectionStatus = "Đã nhóm xong dầm đồng trục!";
		}
		catch (Exception ex)
		{
			ConnectionStatus = "Lỗi gom nhóm: " + ex.Message;
		}
	}

	private void Vp7msEc8k69(object object_1)
	{
		BeamGroupConfig pg32jZjQiqZXiL5SyNWk_ = BeamGroupConfig.qqMjQlPm8UK();
		TNGmsKPLrmr(pg32jZjQiqZXiL5SyNWk_);
	}

	private void hbLms4XMeD5()
	{
		string text = null;
		foreach (BeamBatchItem batchItem in BatchItems)
		{
			if (batchItem.GroupName != text)
			{
				batchItem.IsFirstInGroup = true;
				text = batchItem.GroupName;
			}
			else
			{
				batchItem.IsFirstInGroup = false;
			}
		}
	}

	private void mTDmsoUAmNJ(object object_1)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Robot Beam Session (*.robotbeam)|*.robotbeam",
			Title = "Lưu Phiên Tính Toán Dầm",
			FileName = "PhienDamRobot_" + DateTime.Now.ToString("yyyyMMdd")
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			TinhDamRobotProjectData o = new TinhDamRobotProjectData
			{
				ConcreteGrade = Input.ConcreteGrade.ToString(),
				LongitudinalRebarGrade = Input.LongitudinalRebarGrade.ToString(),
				StirrupRebarGrade = Input.StirrupRebarGrade.ToString(),
				CrackLimitShort = Input.CrackLimitShort,
				CrackLimitLong = Input.CrackLimitLong,
				GlobalCover = Input.Cover,
				RebarSafetyFactor = RebarSafetyFactor,
				Items = BatchItems.ToList(),
				Columns = ColumnPlanItems.ToList(),
				Slabs = PlanSlabs.ToList(),
				GridXs = GridXs?.ToList(),
				GridXNames = GridXNames?.ToList(),
				GridYs = GridYs?.ToList(),
				GridYNames = GridYNames?.ToList()
			};
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(TinhDamRobotProjectData));
			using (FileStream stream = new FileStream(saveFileDialog.FileName, FileMode.Create))
			{
				xmlSerializer.Serialize(stream, o);
			}
			MessageBox.Show("Đã lưu phiên làm việc thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi lưu file: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void UrxmskoGGbV(object object_1)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Robot Beam Session (*.robotbeam)|*.robotbeam",
			Title = "Nạp Phiên Tính Toán Dầm"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			TinhDamRobotProjectData tinhDamRobotProjectData = null;
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(TinhDamRobotProjectData));
			using (FileStream stream = new FileStream(openFileDialog.FileName, FileMode.Open))
			{
				tinhDamRobotProjectData = (TinhDamRobotProjectData)xmlSerializer.Deserialize(stream);
			}
			if (tinhDamRobotProjectData == null)
			{
				return;
			}
			if (Enum.TryParse<ConcreteGrade>(tinhDamRobotProjectData.ConcreteGrade, out var result))
			{
				Input.ConcreteGrade = result;
			}
			if (Enum.TryParse<RebarGrade>(tinhDamRobotProjectData.LongitudinalRebarGrade, out var result2))
			{
				Input.LongitudinalRebarGrade = result2;
			}
			if (Enum.TryParse<RebarGrade>(tinhDamRobotProjectData.StirrupRebarGrade, out var result3))
			{
				Input.StirrupRebarGrade = result3;
			}
			Input.CrackLimitShort = tinhDamRobotProjectData.CrackLimitShort;
			Input.CrackLimitLong = tinhDamRobotProjectData.CrackLimitLong;
			Input.Cover = tinhDamRobotProjectData.GlobalCover;
			RebarSafetyFactor = tinhDamRobotProjectData.RebarSafetyFactor ?? "1.1";
			cKOmsQDerAS("GlobalCover");
			BatchItems.Clear();
			HashSet<string> hashSet = new HashSet<string>();
			if (tinhDamRobotProjectData.Items != null)
			{
				foreach (BeamBatchItem item in tinhDamRobotProjectData.Items)
				{
					q4Qms2vaHA8(item);
					BatchItems.Add(item);
					if (!string.IsNullOrEmpty(item.StoryName))
					{
						hashSet.Add(item.StoryName);
					}
				}
			}
			StoryList.Clear();
			StoryList.Add("Tất cả");
			StoryList.Add("Cấu kiện đang chọn");
			foreach (string item2 in hashSet.OrderBy((string s) => s))
			{
				StoryList.Add(item2);
			}
			if (StoryList.Any())
			{
				SelectedStory = StoryList[0];
			}
			ColumnPlanItems.Clear();
			if (tinhDamRobotProjectData.Columns != null)
			{
				foreach (PlanColumnItem column in tinhDamRobotProjectData.Columns)
				{
					ColumnPlanItems.Add(column);
				}
			}
			PlanSlabs.Clear();
			if (tinhDamRobotProjectData.Slabs != null)
			{
				foreach (PlanSlabItem slab in tinhDamRobotProjectData.Slabs)
				{
					PlanSlabs.Add(slab);
				}
			}
			GridXs = tinhDamRobotProjectData.GridXs ?? new List<double>();
			GridXNames = tinhDamRobotProjectData.GridXNames ?? new List<string>();
			GridYs = tinhDamRobotProjectData.GridYs ?? new List<double>();
			GridYNames = tinhDamRobotProjectData.GridYNames ?? new List<string>();
			cKOmsQDerAS("GridXs");
			ehZmsX9Fgid();
			hbLms4XMeD5();
			MessageBox.Show("Đã nạp phiên làm việc thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi đọc file phiên bản: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	[CompilerGenerated]
	private bool hqjmsA21nr6(BeamBatchItem beamBatchItem_1)
	{
		if (!(beamBatchItem_1.EtabsName == ihJmHcd3cgs.EtabsName))
		{
			return false;
		}
		return beamBatchItem_1.StoryName == ihJmHcd3cgs.StoryName;
	}

	[CompilerGenerated]
	internal static double khkmsF88n2M(double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		if (double_5 > 0.0)
		{
			double num = 2.0 * (double_8 - 2.0 * double_7 + double_6) / (double_5 * double_5);
			double num2 = (double_8 - double_6 - num * double_5 * double_5) / double_5;
			return num * double_4 * double_4 + num2 * double_4 + double_6;
		}
		return 0.0;
	}

	[CompilerGenerated]
	internal static double zpwmsYq5E1h(BeamBatchItem beamBatchItem_1, bool bool_14)
	{
		double value = (bool_14 ? beamBatchItem_1.MomentServiceLTop : beamBatchItem_1.MomentServiceSTop);
		double value2 = (bool_14 ? beamBatchItem_1.MomentServiceLBot : beamBatchItem_1.MomentServiceSBot);
		value = 0.0 - Math.Abs(value);
		value2 = Math.Abs(value2);
		if (!(Math.Abs(value) <= Math.Abs(value2)))
		{
			return value;
		}
		return value2;
	}

	[CompilerGenerated]
	private bool PhnmsdV2xJJ(BeamBatchItem beamBatchItem_1)
	{
		return beamBatchItem_1.StoryName == SelectedStory;
	}

	internal static bool c65Qhh6PzP3Uw3mVAXP7()
	{
		return l1CGeh6PtRfedwJVVQ4I == null;
	}
}

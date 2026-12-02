using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public class SlabRebarConfigViewModel : INotifyPropertyChanged
{
	private readonly HtSlabRebarDesignConfig RYGNA4RX9FE;

	[CompilerGenerated]
	private readonly List<SelectableIntOption> HnlNAoBygOJ = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> e6PNAk4axgd = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> ckxNAANQAg3 = new List<SelectableIntOption>();

	[CompilerGenerated]
	private readonly List<SelectableIntOption> hmtNAFfADgc = new List<SelectableIntOption>();

	private bool YR8NAY5ftN9 = true;

	private bool NNMNAd77p1G = true;

	private double JvMNAplpoM2 = 20.0;

	private double EKiNAtsCCl2 = 20.0;

	internal static object tZ5py96pgyAghKlvOTQC;

	public List<SelectableIntOption> BotDiameters
	{
		[CompilerGenerated]
		get
		{
			return HnlNAoBygOJ;
		}
	}

	public List<SelectableIntOption> BotSpacings
	{
		[CompilerGenerated]
		get
		{
			return e6PNAk4axgd;
		}
	}

	public List<SelectableIntOption> TopDiameters
	{
		[CompilerGenerated]
		get
		{
			return ckxNAANQAg3;
		}
	}

	public List<SelectableIntOption> TopSpacings
	{
		[CompilerGenerated]
		get
		{
			return hmtNAFfADgc;
		}
	}

	public bool AutoBotRebar
	{
		get
		{
			return YR8NAY5ftN9;
		}
		set
		{
			if (YR8NAY5ftN9 != value)
			{
				YR8NAY5ftN9 = value;
				YjmNAEQ32wA("AutoBotRebar");
			}
		}
	}

	public bool AutoTopRebar
	{
		get
		{
			return NNMNAd77p1G;
		}
		set
		{
			if (NNMNAd77p1G != value)
			{
				NNMNAd77p1G = value;
				YjmNAEQ32wA("AutoTopRebar");
			}
		}
	}

	public double CoverBot
	{
		get
		{
			return JvMNAplpoM2;
		}
		set
		{
			if (Math.Abs(JvMNAplpoM2 - value) > 0.001)
			{
				JvMNAplpoM2 = value;
				YjmNAEQ32wA("CoverBot");
			}
		}
	}

	public double CoverTop
	{
		get
		{
			return EKiNAtsCCl2;
		}
		set
		{
			if (Math.Abs(EKiNAtsCCl2 - value) > 0.001)
			{
				EKiNAtsCCl2 = value;
				YjmNAEQ32wA("CoverTop");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public SlabRebarConfigViewModel(HtSlabRebarDesignConfig htSlabRebarDesignConfig_1)
	{
		RYGNA4RX9FE = htSlabRebarDesignConfig_1;
		int[] array = new int[6] { 6, 8, 10, 12, 14, 16 };
		foreach (int num in array)
		{
			bool isSelected = RYGNA4RX9FE.SelectedBotDiameters != null && RYGNA4RX9FE.SelectedBotDiameters.Contains(num);
			if (RYGNA4RX9FE.SelectedBotDiameters == null || RYGNA4RX9FE.SelectedBotDiameters.Count == 0)
			{
				isSelected = num == 8 || num == 10;
			}
			BotDiameters.Add(new SelectableIntOption
			{
				Value = num,
				Label = $"φ{num}",
				IsSelected = isSelected
			});
		}
		array = new int[6] { 100, 120, 150, 180, 200, 250 };
		foreach (int num2 in array)
		{
			bool isSelected2 = RYGNA4RX9FE.SelectedBotSpacings != null && RYGNA4RX9FE.SelectedBotSpacings.Contains(num2);
			if (RYGNA4RX9FE.SelectedBotSpacings == null || RYGNA4RX9FE.SelectedBotSpacings.Count == 0)
			{
				isSelected2 = num2 == 120 || num2 == 150 || num2 == 200;
			}
			BotSpacings.Add(new SelectableIntOption
			{
				Value = num2,
				Label = $"a{num2}",
				IsSelected = isSelected2
			});
		}
		array = new int[6] { 8, 10, 12, 14, 16, 18 };
		foreach (int num3 in array)
		{
			bool isSelected3 = RYGNA4RX9FE.SelectedTopDiameters != null && RYGNA4RX9FE.SelectedTopDiameters.Contains(num3);
			if (RYGNA4RX9FE.SelectedTopDiameters == null || RYGNA4RX9FE.SelectedTopDiameters.Count == 0)
			{
				isSelected3 = num3 == 10 || num3 == 12;
			}
			TopDiameters.Add(new SelectableIntOption
			{
				Value = num3,
				Label = $"φ{num3}",
				IsSelected = isSelected3
			});
		}
		array = new int[6] { 100, 120, 150, 180, 200, 250 };
		foreach (int num4 in array)
		{
			bool isSelected4 = RYGNA4RX9FE.SelectedTopSpacings != null && RYGNA4RX9FE.SelectedTopSpacings.Contains(num4);
			if (RYGNA4RX9FE.SelectedTopSpacings == null || RYGNA4RX9FE.SelectedTopSpacings.Count == 0)
			{
				isSelected4 = num4 == 100 || num4 == 120 || num4 == 150;
			}
			TopSpacings.Add(new SelectableIntOption
			{
				Value = num4,
				Label = $"a{num4}",
				IsSelected = isSelected4
			});
		}
		AutoBotRebar = RYGNA4RX9FE.AutoBotRebar;
		AutoTopRebar = RYGNA4RX9FE.AutoTopRebar;
		CoverBot = ((RYGNA4RX9FE.CoverBot <= 0.0) ? 20.0 : RYGNA4RX9FE.CoverBot);
		CoverTop = ((RYGNA4RX9FE.CoverTop <= 0.0) ? 20.0 : RYGNA4RX9FE.CoverTop);
	}

	public void D76NAKmnn3p()
	{
		List<int> list = (from x in BotDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (list.Count == 0)
		{
			list = new List<int> { 10 };
		}
		RYGNA4RX9FE.SelectedBotDiameters = list;
		List<int> list2 = (from x in BotSpacings
			where x.IsSelected
			select x.Value).ToList();
		if (list2.Count == 0)
		{
			list2 = new List<int> { 150 };
		}
		RYGNA4RX9FE.SelectedBotSpacings = list2;
		List<int> list3 = (from x in TopDiameters
			where x.IsSelected
			select x.Value).ToList();
		if (list3.Count == 0)
		{
			list3 = new List<int> { 10 };
		}
		RYGNA4RX9FE.SelectedTopDiameters = list3;
		List<int> list4 = (from x in TopSpacings
			where x.IsSelected
			select x.Value).ToList();
		if (list4.Count == 0)
		{
			list4 = new List<int> { 150 };
		}
		RYGNA4RX9FE.SelectedTopSpacings = list4;
		RYGNA4RX9FE.AutoBotRebar = AutoBotRebar;
		RYGNA4RX9FE.AutoTopRebar = AutoTopRebar;
		RYGNA4RX9FE.CoverBot = CoverBot;
		RYGNA4RX9FE.CoverTop = CoverTop;
	}

	protected void YjmNAEQ32wA(string string_0)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_0));
	}

	internal static bool UQg9Wi6pauMtxTdMsHnr()
	{
		return tZ5py96pgyAghKlvOTQC == null;
	}
}

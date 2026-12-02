using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamQuickLayoutLevelItem : ObservableObject
{
	[CompilerGenerated]
	private string jKWnvz8remw;

	[CompilerGenerated]
	private ObservableCollection<BeamQuickLayoutGroupItem> d5WnBV6saQj = new ObservableCollection<BeamQuickLayoutGroupItem>();

	[CompilerGenerated]
	private int Mm2nBnIsuNR;

	[CompilerGenerated]
	private bool RO6nBsoBVG3 = true;

	[CompilerGenerated]
	private Action QabnBHNBeii;

	[CompilerGenerated]
	private Action<BeamQuickLayoutGroupItem, BeamShopDetailMode> NTYnBUibo1B;

	private bool CEnnBL11fAD;

	private bool lEPnBCKwJkh = true;

	private static object KcZfD2hk45sbWFh7XJwe;

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return jKWnvz8remw;
		}
		[CompilerGenerated]
		set
		{
			jKWnvz8remw = value;
		}
	}

	public ObservableCollection<BeamQuickLayoutGroupItem> Groups
	{
		[CompilerGenerated]
		get
		{
			return d5WnBV6saQj;
		}
		[CompilerGenerated]
		set
		{
			d5WnBV6saQj = value;
		}
	}

	public int TotalRawCount
	{
		[CompilerGenerated]
		get
		{
			return Mm2nBnIsuNR;
		}
		[CompilerGenerated]
		set
		{
			Mm2nBnIsuNR = value;
		}
	}

	public bool IsRepresentativeMode
	{
		[CompilerGenerated]
		get
		{
			return RO6nBsoBVG3;
		}
		[CompilerGenerated]
		set
		{
			RO6nBsoBVG3 = value;
		}
	}

	public string HeaderSummaryText
	{
		get
		{
			int value = Enumerable.Count(Groups, (BeamQuickLayoutGroupItem g) => g.ShopDetailMode == BeamShopDetailMode.McdAndMcn);
			int value2 = Enumerable.Count(Groups, (BeamQuickLayoutGroupItem g) => g.ShopDetailMode == BeamShopDetailMode.McnOnly);
			string value3 = ((!IsRepresentativeMode) ? $"{Groups.Count} dầm" : $"{Groups.Count} dầm đại diện / tổng {Math.Max(Groups.Count, TotalRawCount)} CK");
			return $"Tầng: {LevelName} ({value3} — MCD+MCN: {value} | Chỉ MCN: {value2})";
		}
	}

	internal Action SelectionChangedCallback
	{
		[CompilerGenerated]
		get
		{
			return QabnBHNBeii;
		}
		[CompilerGenerated]
		set
		{
			QabnBHNBeii = value;
		}
	}

	internal Action<BeamQuickLayoutGroupItem, BeamShopDetailMode> DetailModeChangedCallback
	{
		[CompilerGenerated]
		get
		{
			return NTYnBUibo1B;
		}
		[CompilerGenerated]
		set
		{
			NTYnBUibo1B = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return CEnnBL11fAD;
		}
		set
		{
			if (CEnnBL11fAD == value)
			{
				return;
			}
			CEnnBL11fAD = value;
			foreach (BeamQuickLayoutGroupItem group in Groups)
			{
				group.IsSelected = value;
			}
			OnPropertyChanged("IsSelected");
			SelectionChangedCallback?.Invoke();
		}
	}

	public bool IsExpanded
	{
		get
		{
			return lEPnBCKwJkh;
		}
		set
		{
			lEPnBCKwJkh = value;
			OnPropertyChanged("IsExpanded");
		}
	}

	public void ukxnvpRQGAs()
	{
		OnPropertyChanged("HeaderSummaryText");
	}

	internal void aeInvtJN2Q0(bool bool_3)
	{
		if (CEnnBL11fAD != bool_3)
		{
			CEnnBL11fAD = bool_3;
			OnPropertyChanged("IsSelected");
		}
	}

	internal static bool Pg1fAxhkoWrLBs1wTi0H()
	{
		return KcZfD2hk45sbWFh7XJwe == null;
	}
}

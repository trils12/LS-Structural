using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Dialogs;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public sealed class HtDesignSettingsViewModel : INotifyPropertyChanged
{
	private sealed class QiXFwkG4kWLFKOwMW2Ra
	{
		[CompilerGenerated]
		private readonly Dictionary<LoadComboItem, bool> xceG4AhVg7Z = new Dictionary<LoadComboItem, bool>();

		[CompilerGenerated]
		private readonly Dictionary<string, string> qHnG4FWZXAe = new Dictionary<string, string>();

		[CompilerGenerated]
		private readonly Dictionary<string, string> rdIG4YDM3Gp = new Dictionary<string, string>();

		[CompilerGenerated]
		private string cxhG4dLwCsL = "AUTO";

		internal static object vLs9keyjebu10uJhEd2K;

		public Dictionary<LoadComboItem, bool> Selected
		{
			[CompilerGenerated]
			get
			{
				return xceG4AhVg7Z;
			}
		}

		public Dictionary<string, string> ShortTerm
		{
			[CompilerGenerated]
			get
			{
				return qHnG4FWZXAe;
			}
		}

		public Dictionary<string, string> LongTerm
		{
			[CompilerGenerated]
			get
			{
				return rdIG4YDM3Gp;
			}
		}

		public string ColumnLongTermMode
		{
			[CompilerGenerated]
			get
			{
				return cxhG4dLwCsL;
			}
			[CompilerGenerated]
			set
			{
				cxhG4dLwCsL = value;
			}
		}

		internal static bool DGWBr2yjlGrBBjpNXAsi()
		{
			return vLs9keyjebu10uJhEd2K == null;
		}
	}

	private static readonly string[] Qm9cGh9bOw0;

	private readonly string BsUcGwin8Ui;

	private DesignCategoryItem CF2cGQq2JOq;

	private int QsdcG6kDFry;

	private QiXFwkG4kWLFKOwMW2Ra taWcGrlrUWF;

	[CompilerGenerated]
	private readonly HTAnalysisViewModel miKcGX5o9mY;

	[CompilerGenerated]
	private readonly CoverConfigViewModel xGCcG0iI7js;

	[CompilerGenerated]
	private readonly RebarSpecConfigViewModel efhcG2wO06U;

	[CompilerGenerated]
	private readonly ObservableCollection<DesignCategoryItem> ErFcGfmmdPK;

	private bool r7CcGIllek1;

	[CompilerGenerated]
	private readonly ICommand jpncGyDcBL1;

	[CompilerGenerated]
	private readonly ICommand MpIcGSDXrLS;

	[CompilerGenerated]
	private readonly ICommand Qh9cGWgi5Fh;

	[CompilerGenerated]
	private readonly ICommand wRQcG8xAkGW;

	[CompilerGenerated]
	private readonly ICommand CefcG5K7vpP;

	[CompilerGenerated]
	private readonly ICommand ExHcGuJfA7w;

	private static object QFsrpj6zFA1lsC1e7xdx;

	public HTAnalysisViewModel Main
	{
		[CompilerGenerated]
		get
		{
			return miKcGX5o9mY;
		}
	}

	public CoverConfigViewModel Cover
	{
		[CompilerGenerated]
		get
		{
			return xGCcG0iI7js;
		}
	}

	public RebarSpecConfigViewModel Rebar
	{
		[CompilerGenerated]
		get
		{
			return efhcG2wO06U;
		}
	}

	public ObservableCollection<DesignCategoryItem> Elements
	{
		[CompilerGenerated]
		get
		{
			return ErFcGfmmdPK;
		}
	}

	public DesignCategoryItem Selected
	{
		get
		{
			return CF2cGQq2JOq;
		}
		set
		{
			if (value != null && value != CF2cGQq2JOq)
			{
				CF2cGQq2JOq = value;
				IRIcGDiD5OD();
				WoFcGGyLIn5("Selected", "UlsCombos", "SlsCombos", "UlsCountText", "SlsCountText", "DesignButtonText", "HeaderSubtitle", "IsColumn", "IsBeam", "IsSlab", "IsFoundation", "SlsTitle");
			}
		}
	}

	public bool ShowSlsList
	{
		get
		{
			return r7CcGIllek1;
		}
		set
		{
			if (r7CcGIllek1 != value)
			{
				r7CcGIllek1 = value;
				WoFcGGyLIn5("ShowSlsList");
			}
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return QsdcG6kDFry;
		}
		set
		{
			if (QsdcG6kDFry != value)
			{
				QsdcG6kDFry = value;
				WoFcGGyLIn5("SelectedTabIndex");
			}
		}
	}

	public ObservableCollection<LoadComboItem> UlsCombos => Main.fLtNtT44vQT(CF2cGQq2JOq.Key, bool_110: false);

	public ObservableCollection<LoadComboItem> SlsCombos => Main.fLtNtT44vQT(CF2cGQq2JOq.Key, bool_110: true);

	public string UlsCountText => $"{Enumerable.Count(UlsCombos, (LoadComboItem c) => c.IsSelected)} / {UlsCombos.Count} tổ hợp";

	public string SlsCountText => $"{Enumerable.Count(SlsCombos, (LoadComboItem c) => c.IsSelected)} / {SlsCombos.Count} tổ hợp";

	public string SlsTitle
	{
		get
		{
			if (IsColumn)
			{
				return "SỬ DỤNG (SLS) — chuyển vị, lực dọc dài hạn";
			}
			if (!IsFoundation)
			{
				return "SỬ DỤNG (SLS) — nứt, võng";
			}
			return "SỬ DỤNG (SLS) — nứt, lún, tải cọc";
		}
	}

	public string DesignButtonText => "Lưu & thiết kế " + CF2cGQq2JOq.DesignVerb;

	public string HeaderSubtitle => ((CF2cGQq2JOq.Count <= 0) ? "Chưa có cấu kiện loại này trong mô hình" : $"{CF2cGQq2JOq.Count} cấu kiện trong mô hình") + "  ·  TCVN 5574:2018";

	public bool IsColumn => CF2cGQq2JOq.Key == "COLUMN_WALL";

	public bool IsBeam => CF2cGQq2JOq.Key == "BEAM";

	public bool IsSlab => CF2cGQq2JOq.Key == "SLAB";

	public bool IsFoundation
	{
		get
		{
			if (CF2cGQq2JOq.Key == "FOUNDATION_BEAM" || CF2cGQq2JOq.Key == "STRIP_SLAB")
			{
				return true;
			}
			return CF2cGQq2JOq.Key == "PILE_CAP";
		}
	}

	public ICommand SelectAllUlsCommand
	{
		[CompilerGenerated]
		get
		{
			return jpncGyDcBL1;
		}
	}

	public ICommand ClearUlsCommand
	{
		[CompilerGenerated]
		get
		{
			return MpIcGSDXrLS;
		}
	}

	public ICommand SelectAllSlsCommand
	{
		[CompilerGenerated]
		get
		{
			return Qh9cGWgi5Fh;
		}
	}

	public ICommand ClearSlsCommand
	{
		[CompilerGenerated]
		get
		{
			return wRQcG8xAkGW;
		}
	}

	public ICommand ResetCoverCommand
	{
		[CompilerGenerated]
		get
		{
			return CefcG5K7vpP;
		}
	}

	public ICommand ResetRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return ExHcGuJfA7w;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public HtDesignSettingsViewModel(HTAnalysisViewModel hTAnalysisViewModel_1, string string_2, int int_1)
	{
		HtDesignSettingsViewModel TmgGoL48eyI = this;
		miKcGX5o9mY = hTAnalysisViewModel_1 ?? throw new ArgumentNullException("main");
		BsUcGwin8Ui = hTAnalysisViewModel_1.CurrentDesignElement;
		ErFcGfmmdPK = new ObservableCollection<DesignCategoryItem>
		{
			new DesignCategoryItem("COLUMN_WALL", "Cột & vách", "KẾT CẤU BÊN TRÊN", "cột & vách", hTAnalysisViewModel_1.xN0NtPcBot7("COLUMN_WALL")),
			new DesignCategoryItem("BEAM", "Dầm khung", "KẾT CẤU BÊN TRÊN", "dầm", hTAnalysisViewModel_1.xN0NtPcBot7("BEAM")),
			new DesignCategoryItem("SLAB", "Bản sàn", "KẾT CẤU BÊN TRÊN", "sàn", hTAnalysisViewModel_1.xN0NtPcBot7("SLAB")),
			new DesignCategoryItem("FOUNDATION_BEAM", "Dầm móng / giằng", "MÓNG", "móng", hTAnalysisViewModel_1.xN0NtPcBot7("FOUNDATION_BEAM")),
			new DesignCategoryItem("STRIP_SLAB", "Bản móng băng", "MÓNG", "móng", hTAnalysisViewModel_1.xN0NtPcBot7("STRIP_SLAB")),
			new DesignCategoryItem("PILE_CAP", "Đài móng", "MÓNG", "móng", hTAnalysisViewModel_1.xN0NtPcBot7("PILE_CAP"))
		};
		xGCcG0iI7js = new CoverConfigViewModel(hTAnalysisViewModel_1.UnifiedCoverConfig, string_2);
		efhcG2wO06U = new RebarSpecConfigViewModel(hTAnalysisViewModel_1.UnifiedRebarSpecConfig, string_2);
		string[] qm9cGh9bOw = Qm9cGh9bOw0;
		foreach (string string_3 in qm9cGh9bOw)
		{
			foreach (LoadComboItem item in hTAnalysisViewModel_1.fLtNtT44vQT(string_3, bool_110: false).Concat(hTAnalysisViewModel_1.fLtNtT44vQT(string_3, bool_110: true)))
			{
				item.PropertyChanged += BSacGBWbFEm;
			}
		}
		CF2cGQq2JOq = Elements.FirstOrDefault((DesignCategoryItem e) => e.Key == string_2) ?? Elements[0];
		QsdcG6kDFry = Math.Max(0, Math.Min(3, int_1));
		IRIcGDiD5OD();
		FEKcGbDoyAH();
		r7CcGIllek1 = hTAnalysisViewModel_1.fLtNtT44vQT("SLAB", bool_110: true).Any((LoadComboItem c) => !c.IsSelected);
		jpncGyDcBL1 = new RelayCommand((object _) =>
		{
			TmgGoL48eyI.KJFcGvXv5LL(TmgGoL48eyI.UlsCombos, bool_1: true);
		});
		MpIcGSDXrLS = new RelayCommand((object _) =>
		{
			TmgGoL48eyI.KJFcGvXv5LL(TmgGoL48eyI.UlsCombos, bool_1: false);
		});
		Qh9cGWgi5Fh = new RelayCommand((object _) =>
		{
			TmgGoL48eyI.KJFcGvXv5LL(TmgGoL48eyI.SlsCombos, bool_1: true);
		});
		wRQcG8xAkGW = new RelayCommand((object _) =>
		{
			TmgGoL48eyI.KJFcGvXv5LL(TmgGoL48eyI.SlsCombos, bool_1: false);
		});
		CefcG5K7vpP = new RelayCommand((object _) =>
		{
			TmgGoL48eyI.Cover.j9wN4KMh2v3();
		});
		ExHcGuJfA7w = new RelayCommand((object _) =>
		{
			TmgGoL48eyI.Rebar.z6kNoR730VP();
		});
	}

	public bool Validate(out string error)
	{
		error = string.Empty;
		string[] qm9cGh9bOw = Qm9cGh9bOw0;
		foreach (string k in qm9cGh9bOw)
		{
			ObservableCollection<LoadComboItem> observableCollection = Main.fLtNtT44vQT(k, bool_110: false);
			if (observableCollection.Count > 0 && !observableCollection.Any((LoadComboItem c) => c.IsSelected))
			{
				DesignCategoryItem designCategoryItem = (Selected = Elements.First((DesignCategoryItem e) => e.Key == k));
				SelectedTabIndex = 0;
				error = designCategoryItem.Title + ": cần chọn ít nhất 1 tổ hợp cường độ (ULS) để tính cốt thép.";
				return false;
			}
		}
		if (!(Rebar.ColumnMinMu <= 0.0) && Rebar.ColumnMaxMu > Rebar.ColumnMinMu)
		{
			return true;
		}
		Selected = Elements[0];
		SelectedTabIndex = 2;
		error = "Cột & vách: hàm lượng thép μmax phải lớn hơn μmin (> 0).";
		return false;
	}

	public void Apply()
	{
		Cover.PhZN4EK7xhX();
		Rebar.gkPNoJUSKCH();
		Main.iGQNt3Aba1i();
		Main.s0jNtZ7Uc7R();
		FEKcGbDoyAH();
	}

	public void tDQcGRVsTF3()
	{
		foreach (KeyValuePair<LoadComboItem, bool> item in taWcGrlrUWF.Selected)
		{
			item.Key.IsSelected = item.Value;
		}
		foreach (KeyValuePair<string, string> item2 in taWcGrlrUWF.ShortTerm)
		{
			Main.CurrentDesignElement = item2.Key;
			if (!string.IsNullOrEmpty(item2.Value))
			{
				Main.CurrentSlsShortTermCombo = item2.Value;
			}
			if (taWcGrlrUWF.LongTerm.TryGetValue(item2.Key, out var value) && !string.IsNullOrEmpty(value))
			{
				Main.CurrentSlsLongTermCombo = value;
			}
		}
		Main.ColumnLongTermMode = taWcGrlrUWF.ColumnLongTermMode;
	}

	public void OiecGJYPvZy()
	{
		string[] qm9cGh9bOw = Qm9cGh9bOw0;
		foreach (string string_ in qm9cGh9bOw)
		{
			foreach (LoadComboItem item in Main.fLtNtT44vQT(string_, bool_110: false).Concat(Main.fLtNtT44vQT(string_, bool_110: true)))
			{
				item.PropertyChanged -= BSacGBWbFEm;
			}
		}
		HTAnalysisViewModel main = Main;
		DesignCategoryItem cF2cGQq2JOq = CF2cGQq2JOq;
		object obj;
		if (cF2cGQq2JOq != null)
		{
			obj = cF2cGQq2JOq.Key;
			if (obj != null)
			{
				goto IL_008f;
			}
		}
		else
		{
			obj = null;
		}
		obj = BsUcGwin8Ui;
		goto IL_008f;
		IL_008f:
		main.CurrentDesignElement = (string)obj;
	}

	private void IRIcGDiD5OD()
	{
		Main.CurrentDesignElement = CF2cGQq2JOq.Key;
		Cover.SelectedElement = CF2cGQq2JOq.Key;
		Rebar.SelectedElement = CF2cGQq2JOq.Key;
	}

	private void FEKcGbDoyAH()
	{
		QiXFwkG4kWLFKOwMW2Ra qiXFwkG4kWLFKOwMW2Ra = new QiXFwkG4kWLFKOwMW2Ra
		{
			ColumnLongTermMode = Main.ColumnLongTermMode
		};
		string currentDesignElement = Main.CurrentDesignElement;
		string[] qm9cGh9bOw = Qm9cGh9bOw0;
		foreach (string text in qm9cGh9bOw)
		{
			foreach (LoadComboItem item in Main.fLtNtT44vQT(text, bool_110: false).Concat(Main.fLtNtT44vQT(text, bool_110: true)))
			{
				qiXFwkG4kWLFKOwMW2Ra.Selected[item] = item.IsSelected;
			}
			Main.CurrentDesignElement = text;
			qiXFwkG4kWLFKOwMW2Ra.ShortTerm[text] = Main.CurrentSlsShortTermCombo;
			qiXFwkG4kWLFKOwMW2Ra.LongTerm[text] = Main.CurrentSlsLongTermCombo;
		}
		Main.CurrentDesignElement = currentDesignElement;
		taWcGrlrUWF = qiXFwkG4kWLFKOwMW2Ra;
	}

	private void KJFcGvXv5LL(IEnumerable<LoadComboItem> ienumerable_0, bool bool_1)
	{
		foreach (LoadComboItem item in ienumerable_0)
		{
			item.IsSelected = bool_1;
		}
	}

	private void BSacGBWbFEm(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			WoFcGGyLIn5("UlsCountText", "SlsCountText");
		}
	}

	private void WoFcGGyLIn5(params string[] names)
	{
		foreach (string propertyName in names)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	static HtDesignSettingsViewModel()
	{
		Qm9cGh9bOw0 = new string[6] { "COLUMN_WALL", "BEAM", "SLAB", "FOUNDATION_BEAM", "STRIP_SLAB", "PILE_CAP" };
	}

	internal static bool zAyEEe6zYfjlg2m0v1CW()
	{
		return QFsrpj6zFA1lsC1e7xdx == null;
	}
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.PierNumber;

public class PierNumberViewModel : INotifyPropertyChanged
{
	private readonly PierNumberService Jl9m7pnYqQm;

	private List<EtabsWallAreaInfo> Uflm7tRNNgb = new List<EtabsWallAreaInfo>();

	private HashSet<string> mChm7zEp8yI = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private List<EtabsWallAreaInfo> gSwmOVJxBTh = new List<EtabsWallAreaInfo>();

	private string MTmmOnhFR68;

	private int bDsmOsMXEoJ;

	private double h9VmOHmVxQY;

	private PierSortOrder EPhmOU60k31;

	private bool dbFmOLGQfYP;

	private string BNOmOC15Cyt;

	private int yZ5mOikySXD;

	private int St3mOetjaTN;

	private int TmymOlMBaUX;

	[CompilerGenerated]
	private readonly ObservableCollection<PierGroupItem> z9UmOMuRCmC;

	[CompilerGenerated]
	private readonly ObservableCollection<PierAssignment> oUimO9p5LTi;

	private int siUmOxaUiXE;

	private string j0BmOmtZFVv;

	[CompilerGenerated]
	private readonly List<PierSortOrderOption> LtomOjILwr3 = new List<PierSortOrderOption>
	{
		new PierSortOrderOption
		{
			Value = PierSortOrder.LeftToRight_TopToBottom,
			Display = "Trai -> Phai, Tren -> Duoi"
		},
		new PierSortOrderOption
		{
			Value = PierSortOrder.TopToBottom_LeftToRight,
			Display = "Tren -> Duoi, Trai -> Phai"
		},
		new PierSortOrderOption
		{
			Value = PierSortOrder.BottomToTop_LeftToRight,
			Display = "Duoi -> Tren, Trai -> Phai"
		}
	};

	[CompilerGenerated]
	private readonly PierNumberRelayCommand jGimONROCMV;

	[CompilerGenerated]
	private readonly PierNumberRelayCommand Wh4mOcLVTEP;

	[CompilerGenerated]
	private readonly PierNumberRelayCommand CEgmOTHZqHJ;

	[CompilerGenerated]
	private readonly PierNumberRelayCommand z8kmO3B76Mb;

	[CompilerGenerated]
	private readonly PierNumberRelayCommand hh7mOZP1yIj;

	[CompilerGenerated]
	private readonly PierNumberRelayCommand vbamOP41US7;

	[CompilerGenerated]
	private readonly PierNumberRelayCommand cgWmORNC4lC;

	private bool OnKmOJSWPhN = true;

	private static object BpJ4IS6h9eOMwO71En5B;

	public string Prefix
	{
		get
		{
			return MTmmOnhFR68;
		}
		set
		{
			MTmmOnhFR68 = value;
			RAem74keKx6("Prefix");
		}
	}

	public int StartNumber
	{
		get
		{
			return bDsmOsMXEoJ;
		}
		set
		{
			bDsmOsMXEoJ = value;
			RAem74keKx6("StartNumber");
		}
	}

	public double Tolerance
	{
		get
		{
			return h9VmOHmVxQY;
		}
		set
		{
			h9VmOHmVxQY = value;
			RAem74keKx6("Tolerance");
		}
	}

	public PierSortOrder SelectedSortOrder
	{
		get
		{
			return EPhmOU60k31;
		}
		set
		{
			EPhmOU60k31 = value;
			RAem74keKx6("SelectedSortOrder");
		}
	}

	public bool IsConnected
	{
		get
		{
			return dbFmOLGQfYP;
		}
		set
		{
			dbFmOLGQfYP = value;
			RAem74keKx6("IsConnected");
			RAem74keKx6("ConnectionStatusText");
		}
	}

	public string ConnectionStatusText
	{
		get
		{
			if (!IsConnected)
			{
				return "Chua ket noi";
			}
			return "Da ket noi ETABS";
		}
	}

	public string StatusText
	{
		get
		{
			return BNOmOC15Cyt;
		}
		set
		{
			BNOmOC15Cyt = value;
			RAem74keKx6("StatusText");
		}
	}

	public int TotalWalls
	{
		get
		{
			return yZ5mOikySXD;
		}
		set
		{
			yZ5mOikySXD = value;
			RAem74keKx6("TotalWalls");
		}
	}

	public int TotalPiers
	{
		get
		{
			return St3mOetjaTN;
		}
		set
		{
			St3mOetjaTN = value;
			RAem74keKx6("TotalPiers");
		}
	}

	public int TotalAllWalls
	{
		get
		{
			return TmymOlMBaUX;
		}
		set
		{
			TmymOlMBaUX = value;
			RAem74keKx6("TotalAllWalls");
		}
	}

	public ObservableCollection<PierGroupItem> PierGroups
	{
		[CompilerGenerated]
		get
		{
			return z9UmOMuRCmC;
		}
	}

	public ObservableCollection<PierAssignment> Assignments
	{
		[CompilerGenerated]
		get
		{
			return oUimO9p5LTi;
		}
	}

	public int ExcludedCount
	{
		get
		{
			return siUmOxaUiXE;
		}
		set
		{
			siUmOxaUiXE = value;
			RAem74keKx6("ExcludedCount");
		}
	}

	public string ExcludedInfo
	{
		get
		{
			return j0BmOmtZFVv;
		}
		set
		{
			j0BmOmtZFVv = value;
			RAem74keKx6("ExcludedInfo");
		}
	}

	public List<PierSortOrderOption> SortOrders
	{
		[CompilerGenerated]
		get
		{
			return LtomOjILwr3;
		}
	}

	public PierNumberRelayCommand ConnectCommand
	{
		[CompilerGenerated]
		get
		{
			return jGimONROCMV;
		}
	}

	public PierNumberRelayCommand PreviewCommand
	{
		[CompilerGenerated]
		get
		{
			return Wh4mOcLVTEP;
		}
	}

	public PierNumberRelayCommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return CEgmOTHZqHJ;
		}
	}

	public PierNumberRelayCommand RefreshCommand
	{
		[CompilerGenerated]
		get
		{
			return z8kmO3B76Mb;
		}
	}

	public PierNumberRelayCommand LoadSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return hh7mOZP1yIj;
		}
	}

	public PierNumberRelayCommand LoadExclusionCommand
	{
		[CompilerGenerated]
		get
		{
			return vbamOP41US7;
		}
	}

	public PierNumberRelayCommand ClearExclusionCommand
	{
		[CompilerGenerated]
		get
		{
			return cgWmORNC4lC;
		}
	}

	public bool SelectAll
	{
		get
		{
			return OnKmOJSWPhN;
		}
		set
		{
			OnKmOJSWPhN = value;
			foreach (PierGroupItem pierGroup in PierGroups)
			{
				pierGroup.IsSelected = value;
			}
			List<PierGroupItem> list = PierGroups.ToList();
			PierGroups.Clear();
			foreach (PierGroupItem item in list)
			{
				PierGroups.Add(item);
			}
			RAem74keKx6("SelectAll");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public PierNumberViewModel()
	{
		Jl9m7pnYqQm = new PierNumberService();
		z9UmOMuRCmC = new ObservableCollection<PierGroupItem>();
		oUimO9p5LTi = new ObservableCollection<PierAssignment>();
		Prefix = "P";
		StartNumber = 1;
		Tolerance = 0.5;
		SelectedSortOrder = PierSortOrder.LeftToRight_TopToBottom;
		StatusText = "San sang. Hay bam 'Ket noi ETABS' de bat dau.";
		jGimONROCMV = new PierNumberRelayCommand(JcLm71iv8d6);
		Wh4mOcLVTEP = new PierNumberRelayCommand(Chqm7KwLpha, () => IsConnected && gSwmOVJxBTh.Count > 0);
		CEgmOTHZqHJ = new PierNumberRelayCommand(ExecuteApply, () => IsConnected && PierGroups.Count > 0 && PierGroups.Any((PierGroupItem g) => g.IsSelected));
		z8kmO3B76Mb = new PierNumberRelayCommand(pmGm7anqVn8, () => IsConnected);
		hh7mOZP1yIj = new PierNumberRelayCommand(nLwm7Ouhw5G, () => IsConnected);
		vbamOP41US7 = new PierNumberRelayCommand(RHTm7q02B0G, () => IsConnected);
		cgWmORNC4lC = new PierNumberRelayCommand(giCm7gqIlcr);
	}

	private void JcLm71iv8d6()
	{
		try
		{
			CsiApiAssemblyResolver.Dq7MaVQPbYH();
			if (!(IsConnected = Jl9m7pnYqQm.Phim1trIeHH()))
			{
				StatusText = "Khong tim thay ETABS dang chay. Hay mo ETABS truoc.";
			}
			else
			{
				StatusText = "Ket noi ETABS thanh cong! Dang doc danh sach Wall...";
				iZLm776rbq9();
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi ket noi: " + ex.Message;
			IsConnected = false;
		}
		k4im7EPo2y5();
	}

	private void iZLm776rbq9()
	{
		Uflm7tRNNgb = Jl9m7pnYqQm.kb4m1zqrGdt();
		TotalAllWalls = Uflm7tRNNgb.Count;
		gSwmOVJxBTh.Clear();
		PierGroups.Clear();
		TotalWalls = 0;
		StatusText = $"Tim thay {Uflm7tRNNgb.Count} vach tong cong. Hay chon vach trong ETABS roi bam 'Load vach duoc chon'.";
		k4im7EPo2y5();
	}

	private void nLwm7Ouhw5G()
	{
		try
		{
			List<string> list = Jl9m7pnYqQm.CkHm7CDsX7I();
			if (list.Count == 0)
			{
				StatusText = "Khong co Area nao duoc chon trong ETABS. Hay chon vach trong ETABS truoc roi bam lai.";
				return;
			}
			HashSet<string> qrOvEZSaWOb = new HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
			gSwmOVJxBTh = Uflm7tRNNgb.Where((EtabsWallAreaInfo w) => qrOvEZSaWOb.Contains(w.Name) && !mChm7zEp8yI.Contains(w.Name)).ToList();
			if (gSwmOVJxBTh.Count == 0)
			{
				StatusText = $"Tim thay {list.Count} Area duoc chon, nhung khong co vach nao.";
				return;
			}
			TotalWalls = gSwmOVJxBTh.Count;
			Chqm7KwLpha();
			StatusText = $"Da load {gSwmOVJxBTh.Count} vach -> {PierGroups.Count} vi tri Pier (loai tru {mChm7zEp8yI.Count}).";
		}
		catch (Exception ex)
		{
			StatusText = "Loi load selected: " + ex.Message;
		}
		k4im7EPo2y5();
	}

	private void RHTm7q02B0G()
	{
		try
		{
			List<string> list = Jl9m7pnYqQm.CkHm7CDsX7I();
			if (list.Count == 0)
			{
				StatusText = "Khong co Area nao duoc chon trong ETABS. Hay chon vach can loai tru truoc.";
				return;
			}
			int num = 0;
			foreach (string item in list)
			{
				if (mChm7zEp8yI.Add(item))
				{
					num++;
				}
			}
			ExcludedCount = mChm7zEp8yI.Count;
			ExcludedInfo = $"{mChm7zEp8yI.Count} vach bi loai tru";
			gSwmOVJxBTh.RemoveAll((EtabsWallAreaInfo etabsWallAreaInfo_0) => mChm7zEp8yI.Contains(etabsWallAreaInfo_0.Name));
			TotalWalls = gSwmOVJxBTh.Count;
			if (gSwmOVJxBTh.Count <= 0)
			{
				PierGroups.Clear();
			}
			else
			{
				Chqm7KwLpha();
			}
			StatusText = $"Da them {num} vach loai tru (tong: {mChm7zEp8yI.Count}).";
		}
		catch (Exception ex)
		{
			StatusText = "Loi load exclusion: " + ex.Message;
		}
		k4im7EPo2y5();
	}

	private void giCm7gqIlcr()
	{
		mChm7zEp8yI.Clear();
		ExcludedCount = 0;
		ExcludedInfo = "";
		StatusText = "Da xoa danh sach loai tru.";
	}

	private void pmGm7anqVn8()
	{
		iZLm776rbq9();
		gSwmOVJxBTh.Clear();
		PierGroups.Clear();
		Assignments.Clear();
		TotalPiers = 0;
		mChm7zEp8yI.Clear();
		ExcludedCount = 0;
		ExcludedInfo = "";
	}

	private void Chqm7KwLpha()
	{
		try
		{
			if (gSwmOVJxBTh.Count == 0)
			{
				StatusText = "Chua co vach nao. Hay loc hoac load vach truoc.";
				return;
			}
			List<PierGroupItem> list = Jl9m7pnYqQm.sERm7UalIiP(gSwmOVJxBTh, Prefix, StartNumber, Tolerance, SelectedSortOrder);
			PierGroups.Clear();
			foreach (PierGroupItem item in list)
			{
				PierGroups.Add(item);
			}
			TotalPiers = list.Count;
			TotalWalls = gSwmOVJxBTh.Count;
			StatusText = $"{gSwmOVJxBTh.Count} vach -> {list.Count} vi tri Pier. Bam 'Ap dung' de ghi vao ETABS.";
		}
		catch (Exception ex)
		{
			StatusText = "Loi preview: " + ex.Message;
		}
		k4im7EPo2y5();
	}

	private void ExecuteApply()
	{
		try
		{
			List<PierAssignment> list = new List<PierAssignment>();
			foreach (PierGroupItem item in PierGroups.Where((PierGroupItem g) => g.IsSelected))
			{
				foreach (string areaName in item.AreaNames)
				{
					list.Add(new PierAssignment
					{
						AreaName = areaName,
						PierName = item.PierName
					});
				}
			}
			if (list.Count != 0)
			{
				PierAssignResult pierAssignResult2 = Jl9m7pnYqQm.mUpm7nkkSWG(list);
				if (pierAssignResult2.Success)
				{
					StatusText = $"Da gan {pierAssignResult2.SuccessCount} Pier thanh cong ({Enumerable.Count(PierGroups, (PierGroupItem g) => g.IsSelected)} vi tri)!";
					if (pierAssignResult2.Warnings.Count > 0)
					{
						StatusText += $" ({pierAssignResult2.Warnings.Count} canh bao)";
					}
					iZLm776rbq9();
					PierGroups.Clear();
				}
				else
				{
					StatusText = "Loi khi gan Pier: " + string.Join("; ", pierAssignResult2.Warnings.Take(3));
				}
			}
			else
			{
				StatusText = "Khong co vi tri nao duoc chon de ap dung.";
			}
		}
		catch (Exception ex)
		{
			StatusText = "Loi: " + ex.Message;
		}
	}

	private void k4im7EPo2y5()
	{
		PreviewCommand?.CSrmOw0vZVM();
		ApplyCommand?.CSrmOw0vZVM();
		RefreshCommand?.CSrmOw0vZVM();
		LoadSelectedCommand?.CSrmOw0vZVM();
		LoadExclusionCommand?.CSrmOw0vZVM();
	}

	protected void RAem74keKx6(string string_3)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_3));
	}

	[CompilerGenerated]
	private bool YBim7oDMK1M()
	{
		if (IsConnected)
		{
			return gSwmOVJxBTh.Count > 0;
		}
		return false;
	}

	[CompilerGenerated]
	private bool bKWm7k5eoOW()
	{
		if (!IsConnected || PierGroups.Count <= 0)
		{
			return false;
		}
		return PierGroups.Any((PierGroupItem g) => g.IsSelected);
	}

	[CompilerGenerated]
	private bool t4Em7AxciYD()
	{
		return IsConnected;
	}

	[CompilerGenerated]
	private bool hTem7FfCsnO()
	{
		return IsConnected;
	}

	[CompilerGenerated]
	private bool T0rm7YgiBvU()
	{
		return IsConnected;
	}

	[CompilerGenerated]
	private bool DQ9m7dTAkjZ(EtabsWallAreaInfo etabsWallAreaInfo_0)
	{
		return mChm7zEp8yI.Contains(etabsWallAreaInfo_0.Name);
	}

	internal static bool P7mEBu6hxRqj3ZprRv40()
	{
		return BpJ4IS6h9eOMwO71En5B == null;
	}
}

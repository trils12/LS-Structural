using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamRebarSpreadsheetViewModel : ObservableObject
{
	private readonly BeamDetailingViewModel jIFsWrfwq72;

	private string BMvsWXllbp2;

	private int rb6sW0Arh95;

	private static readonly HashSet<string> aGFsW2TVMCC;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamRebarSpreadsheetRow> VRnsWf2K8UC = new ObservableCollection<BeamRebarSpreadsheetRow>();

	[CompilerGenerated]
	private readonly ICollectionView YNhsWIEEZLF;

	[CompilerGenerated]
	private readonly ObservableCollection<string> JgNsWyTGCru = new ObservableCollection<string>();

	private BeamRebarSpreadsheetRow BYWsWSsheBf;

	private string Q30sWWg961G = "AddL1LeftTop";

	private bool f4ksW8uP2iv = true;

	private bool a6DsW5SV1mD = true;

	[CompilerGenerated]
	private Action<bool> MxBsWuKKepv;

	private string HqAsW1RYOUb = "Tất cả tầng";

	private string B8ZsW7U38oQ = "";

	private bool qh0sWOXkZZT = true;

	private bool HapsWqTsHvw;

	private string FyVsWg3AJk7 = "25";

	private string NDUsWaTyy1f = "40d / 25d";

	private string sxwsWKcrRXi = "L / 4";

	private string VwEsWEKjFs9 = "L / 6";

	private string cdLsW4GkuGx = "L / 4";

	private string a1AsWoW8pwc = "40 / 50";

	private string ceKsWkcS2Qs = "Đang dùng dữ liệu mô hình hiện hành";

	private string El6sWARNFGV = "0 Nhóm dầm | 0 Nhịp";

	private string FBJsWFQIWNl = "Đã sửa: 0 ô";

	private string yPXsWYQlWRK = "Sẵn sàng — Nhấp đúp vào ô bất kỳ để chỉnh sửa trực tiếp như Excel.";

	[CompilerGenerated]
	private readonly ICommand BO3sWdMEJHn;

	[CompilerGenerated]
	private readonly ICommand q4OsWpaIN18;

	[CompilerGenerated]
	private readonly ICommand opBsWtfY3pm;

	[CompilerGenerated]
	private readonly ICommand WBUsWzVSHqV;

	[CompilerGenerated]
	private readonly ICommand U2ls8VT9ppH;

	[CompilerGenerated]
	private readonly ICommand u6Gs8n9i6uU;

	[CompilerGenerated]
	private readonly ICommand WO2s8snL6CM;

	[CompilerGenerated]
	private readonly ICommand avLs8H7WSuQ;

	[CompilerGenerated]
	private readonly ICommand vQxs8U1fReV;

	[CompilerGenerated]
	private Action Tqxs8L40v0p;

	private static object NobLZ9w9wt7YyHMAPsFM;

	public ObservableCollection<BeamRebarSpreadsheetRow> AllRows
	{
		[CompilerGenerated]
		get
		{
			return VRnsWf2K8UC;
		}
	}

	public ICollectionView RowsView
	{
		[CompilerGenerated]
		get
		{
			return YNhsWIEEZLF;
		}
	}

	public ObservableCollection<string> LevelOptions
	{
		[CompilerGenerated]
		get
		{
			return JgNsWyTGCru;
		}
	}

	public BeamRebarSpreadsheetRow SelectedRow
	{
		get
		{
			return BYWsWSsheBf;
		}
		set
		{
			if (BYWsWSsheBf != value)
			{
				BYWsWSsheBf = value;
				OnPropertyChanged("SelectedRow");
			}
		}
	}

	public string ActiveColumnPropertyName
	{
		get
		{
			return Q30sWWg961G;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && Q30sWWg961G != value)
			{
				Q30sWWg961G = value;
				OnPropertyChanged("ActiveColumnPropertyName");
			}
		}
	}

	public bool IsDetailingLayer
	{
		get
		{
			return f4ksW8uP2iv;
		}
		set
		{
			if (f4ksW8uP2iv != value)
			{
				f4ksW8uP2iv = value;
				OnPropertyChanged("IsDetailingLayer");
				OnPropertyChanged("IsDesignLayer");
				mBFsS4SkXS1();
			}
		}
	}

	public bool IsDesignLayer
	{
		get
		{
			return !f4ksW8uP2iv;
		}
		set
		{
			if (value)
			{
				IsDetailingLayer = false;
			}
		}
	}

	public bool IsFullColumnsMode
	{
		get
		{
			return a6DsW5SV1mD;
		}
		set
		{
			if (a6DsW5SV1mD != value)
			{
				a6DsW5SV1mD = value;
				OnPropertyChanged("IsFullColumnsMode");
				OnPropertyChanged("IsCompactColumnsMode");
				ColumnModeChangedCallback?.Invoke(a6DsW5SV1mD);
				StatusMessage = ((!a6DsW5SV1mD) ? "Che do Rut gon: Thu gon cac cot Lop 3, Dam phu va Vai bo de nhin nhanh." : "Che do Day du (29 cot): Hien thi tron bo Hinh hoc, Goi do, Dam phu, Thep chu/GC 3 lop, Neo 2 dau, Dai CT va Vai bo.");
			}
		}
	}

	public bool IsCompactColumnsMode
	{
		get
		{
			return !a6DsW5SV1mD;
		}
		set
		{
			if (value)
			{
				IsFullColumnsMode = false;
			}
		}
	}

	public Action<bool> ColumnModeChangedCallback
	{
		[CompilerGenerated]
		get
		{
			return MxBsWuKKepv;
		}
		[CompilerGenerated]
		set
		{
			MxBsWuKKepv = value;
		}
	}

	public string SelectedLevelFilter
	{
		get
		{
			return HqAsW1RYOUb;
		}
		set
		{
			if (HqAsW1RYOUb != value)
			{
				HqAsW1RYOUb = value;
				OnPropertyChanged("SelectedLevelFilter");
				ICollectionView rowsView = RowsView;
				if (rowsView != null)
				{
					rowsView.Refresh();
				}
				TiwsW3SVf6C();
			}
		}
	}

	public string SearchText
	{
		get
		{
			return B8ZsW7U38oQ;
		}
		set
		{
			if (B8ZsW7U38oQ != value)
			{
				B8ZsW7U38oQ = value ?? "";
				OnPropertyChanged("SearchText");
				ICollectionView rowsView = RowsView;
				if (rowsView != null)
				{
					rowsView.Refresh();
				}
				TiwsW3SVf6C();
			}
		}
	}

	public bool IsAllChecked
	{
		get
		{
			return qh0sWOXkZZT;
		}
		set
		{
			if (qh0sWOXkZZT == value)
			{
				return;
			}
			qh0sWOXkZZT = value;
			OnPropertyChanged("IsAllChecked");
			foreach (BeamRebarSpreadsheetRow allRow in AllRows)
			{
				allRow.IsChecked = value;
			}
		}
	}

	public string GeneralCoverText
	{
		get
		{
			return FyVsWg3AJk7;
		}
		set
		{
			FyVsWg3AJk7 = value;
			OnPropertyChanged("GeneralCoverText");
		}
	}

	public string AnchorMultiplierText
	{
		get
		{
			return NDUsWaTyy1f;
		}
		set
		{
			NDUsWaTyy1f = value;
			OnPropertyChanged("AnchorMultiplierText");
		}
	}

	public string SupportCutDivisorText
	{
		get
		{
			return sxwsWKcrRXi;
		}
		set
		{
			sxwsWKcrRXi = value;
			OnPropertyChanged("SupportCutDivisorText");
		}
	}

	public string MidspanCutDivisorText
	{
		get
		{
			return VwEsWEKjFs9;
		}
		set
		{
			VwEsWEKjFs9 = value;
			OnPropertyChanged("MidspanCutDivisorText");
		}
	}

	public string StirrupZoneDivisorText
	{
		get
		{
			return cdLsW4GkuGx;
		}
		set
		{
			cdLsW4GkuGx = value;
			OnPropertyChanged("StirrupZoneDivisorText");
		}
	}

	public string LayerAndStirrupOffsetText
	{
		get
		{
			return a1AsWoW8pwc;
		}
		set
		{
			a1AsWoW8pwc = value;
			OnPropertyChanged("LayerAndStirrupOffsetText");
		}
	}

	public string DbPathDisplay
	{
		get
		{
			return ceKsWkcS2Qs;
		}
		set
		{
			ceKsWkcS2Qs = value;
			OnPropertyChanged("DbPathDisplay");
		}
	}

	public string KpiSummaryText
	{
		get
		{
			return El6sWARNFGV;
		}
		set
		{
			El6sWARNFGV = value;
			OnPropertyChanged("KpiSummaryText");
		}
	}

	public string ModifiedBadgeText
	{
		get
		{
			return FBJsWFQIWNl;
		}
		set
		{
			FBJsWFQIWNl = value;
			OnPropertyChanged("ModifiedBadgeText");
		}
	}

	public string StatusMessage
	{
		get
		{
			return yPXsWYQlWRK;
		}
		set
		{
			yPXsWYQlWRK = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public ICommand OpenHtrebarFileCommand
	{
		[CompilerGenerated]
		get
		{
			return BO3sWdMEJHn;
		}
	}

	public ICommand ReloadDataCommand
	{
		[CompilerGenerated]
		get
		{
			return q4OsWpaIN18;
		}
	}

	public ICommand FillDownCommand
	{
		[CompilerGenerated]
		get
		{
			return opBsWtfY3pm;
		}
	}

	public ICommand CopySpan1Command
	{
		[CompilerGenerated]
		get
		{
			return WBUsWzVSHqV;
		}
	}

	public ICommand ImportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return U2ls8VT9ppH;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return u6Gs8n9i6uU;
		}
	}

	public ICommand ResetCommand
	{
		[CompilerGenerated]
		get
		{
			return WO2s8snL6CM;
		}
	}

	public ICommand SaveToDbCommand
	{
		[CompilerGenerated]
		get
		{
			return avLs8H7WSuQ;
		}
	}

	public ICommand ApplyToModelCommand
	{
		[CompilerGenerated]
		get
		{
			return vQxs8U1fReV;
		}
	}

	public Action CloseWindowCallback
	{
		[CompilerGenerated]
		get
		{
			return Tqxs8L40v0p;
		}
		[CompilerGenerated]
		set
		{
			Tqxs8L40v0p = value;
		}
	}

	public BeamRebarSpreadsheetViewModel(BeamDetailingViewModel beamDetailingViewModel_1, string string_14 = null)
	{
		jIFsWrfwq72 = beamDetailingViewModel_1;
		BMvsWXllbp2 = ((!string.IsNullOrWhiteSpace(string_14)) ? string_14 : BeamConfigRepository.qsFnzsnElEu(jIFsWrfwq72?.ConfigFolderPath));
		YNhsWIEEZLF = CollectionViewSource.GetDefaultView(AllRows);
		RowsView.Filter = fVqsSahB6Zq;
		BO3sWdMEJHn = new BeamRelayCommand((object object_2) =>
		{
			DgVsSFR08Ew();
		});
		q4OsWpaIN18 = new BeamRelayCommand((object object_2) =>
		{
			mBFsS4SkXS1();
		});
		opBsWtfY3pm = new BeamRelayCommand((object object_2) =>
		{
			irDsSYa12SH();
		});
		WBUsWzVSHqV = new BeamRelayCommand((object object_2) =>
		{
			ubEsSd3lCoy();
		});
		U2ls8VT9ppH = new BeamRelayCommand((object object_2) =>
		{
			qbQsStu3Jwc();
		});
		u6Gs8n9i6uU = new BeamRelayCommand((object object_2) =>
		{
			FGRsSpgG1ga();
		});
		WO2s8snL6CM = new BeamRelayCommand((object object_2) =>
		{
			mBFsS4SkXS1();
		});
		avLs8H7WSuQ = new BeamRelayCommand((object object_2) =>
		{
			ExecuteSaveToDbOnly();
		});
		vQxs8U1fReV = new BeamRelayCommand((object object_2) =>
		{
			LWZsSzgjW42();
		});
		ounsSKy9WWH();
		mBFsS4SkXS1();
	}

	private bool fVqsSahB6Zq(object object_2)
	{
		if (!(object_2 is BeamRebarSpreadsheetRow beamRebarSpreadsheetRow2))
		{
			return false;
		}
		if (string.IsNullOrEmpty(HqAsW1RYOUb) || HqAsW1RYOUb.StartsWith("Tất cả", StringComparison.OrdinalIgnoreCase) || string.Equals(beamRebarSpreadsheetRow2.LevelName, HqAsW1RYOUb, StringComparison.OrdinalIgnoreCase))
		{
			if (!string.IsNullOrWhiteSpace(B8ZsW7U38oQ))
			{
				string value = B8ZsW7U38oQ.Trim();
				bool num = !string.IsNullOrEmpty(beamRebarSpreadsheetRow2.BeamMark) && beamRebarSpreadsheetRow2.BeamMark.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
				bool flag = !string.IsNullOrEmpty(beamRebarSpreadsheetRow2.Dimension) && beamRebarSpreadsheetRow2.Dimension.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
				bool flag2 = !string.IsNullOrEmpty(beamRebarSpreadsheetRow2.SupportLeftRightDisplay) && beamRebarSpreadsheetRow2.SupportLeftRightDisplay.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
				bool flag3 = !string.IsNullOrEmpty(beamRebarSpreadsheetRow2.SpanName) && beamRebarSpreadsheetRow2.SpanName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
				if (!num && !flag && !flag2 && !flag3)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private void ounsSKy9WWH()
	{
		if (jIFsWrfwq72 != null)
		{
			GeneralCoverText = $"{Math.Round(jIFsWrfwq72.ConcreteCover):0}";
			AnchorMultiplierText = $"{Math.Round(jIFsWrfwq72.TopAnchorMultiplier):0}d / {Math.Round(jIFsWrfwq72.BottomAnchorMultiplier):0}d";
			SupportCutDivisorText = $"L / {jIFsWrfwq72.SupportReinforcementDivisor:0.#}";
			MidspanCutDivisorText = $"L / {jIFsWrfwq72.MidspanReinforcementDivisor:0.#}";
			StirrupZoneDivisorText = $"{Math.Round(jIFsWrfwq72.MinBendLength):0} mm";
			LayerAndStirrupOffsetText = $"{Math.Round(jIFsWrfwq72.LayerSpacing):0} / {Math.Round(jIFsWrfwq72.TopAddEdgeOffset):0}";
		}
	}

	private void IyysSE5CyMI()
	{
		if (jIFsWrfwq72 == null)
		{
			return;
		}
		try
		{
			if (YAHsWm1BLk2(FyVsWg3AJk7, out var double_) && double_ > 0.0)
			{
				jIFsWrfwq72.ConcreteCover = double_;
			}
			List<double> list = OLPsWjTukYu(NDUsWaTyy1f);
			if (list.Count >= 1 && list[0] > 0.0)
			{
				jIFsWrfwq72.TopAnchorMultiplier = list[0];
			}
			if (list.Count >= 2 && list[1] > 0.0)
			{
				jIFsWrfwq72.BottomAnchorMultiplier = list[1];
			}
			List<double> list2 = OLPsWjTukYu(sxwsWKcrRXi);
			if (list2.Count >= 1 && list2[list2.Count - 1] > 0.0)
			{
				jIFsWrfwq72.SupportReinforcementDivisor = list2[list2.Count - 1];
			}
			List<double> list3 = OLPsWjTukYu(VwEsWEKjFs9);
			if (list3.Count >= 1 && list3[list3.Count - 1] > 0.0)
			{
				jIFsWrfwq72.MidspanReinforcementDivisor = list3[list3.Count - 1];
			}
			List<double> list4 = OLPsWjTukYu(cdLsW4GkuGx);
			if (list4.Count >= 1 && list4[0] > 0.0)
			{
				jIFsWrfwq72.MinBendLength = list4[0];
			}
			List<double> list5 = OLPsWjTukYu(a1AsWoW8pwc);
			if (list5.Count >= 1 && list5[0] > 0.0)
			{
				jIFsWrfwq72.LayerSpacing = list5[0];
			}
			if (list5.Count >= 2 && list5[1] > 0.0)
			{
				jIFsWrfwq72.TopAddEdgeOffset = list5[1];
			}
		}
		catch
		{
		}
	}

	public void mBFsS4SkXS1()
	{
		AllRows.Clear();
		rb6sW0Arh95 = 0;
		owgsWZFFfvK();
		string object_ = (f4ksW8uP2iv ? "DETAILING" : "DESIGN");
		if (string.IsNullOrEmpty(BMvsWXllbp2) || !File.Exists(BMvsWXllbp2))
		{
			DbPathDisplay = "Nguồn: Mô hình Revit đang mở (Chưa chọn tệp HtBeamRebar.htrebar)";
		}
		else
		{
			FileInfo fileInfo = new FileInfo(BMvsWXllbp2);
			DbPathDisplay = $"Tệp: {BMvsWXllbp2} ({Math.Max(1L, fileInfo.Length / 1024L)} KB)";
		}
		Dictionary<string, BeamConfigRepository.BeamConfigData> dictionary = new Dictionary<string, BeamConfigRepository.BeamConfigData>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, BeamConfigRepository.BeamConfigData> dictionary2 = new Dictionary<string, BeamConfigRepository.BeamConfigData>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, BeamConfigRepository.BeamConfigData> dictionary3 = new Dictionary<string, BeamConfigRepository.BeamConfigData>(StringComparer.OrdinalIgnoreCase);
		List<(string, string, string, BeamConfigRepository.BeamConfigData)> list = new List<(string, string, string, BeamConfigRepository.BeamConfigData)>();
		if (!string.IsNullOrEmpty(BMvsWXllbp2) && File.Exists(BMvsWXllbp2))
		{
			try
			{
				using IDbConnection dbConnection = SqliteConnectionHelper.Open(BMvsWXllbp2);
				List<(string, string, string)> list2 = new List<(string, string, string)>();
				using (IDbCommand dbCommand = SqliteConnectionHelper.CreateCommand(dbConnection, null, "SELECT group_guid, mark, level_name FROM beam_group ORDER BY mark;"))
				{
					using IDataReader dataReader = dbCommand.ExecuteReader();
					while (dataReader.Read())
					{
						string text = SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 0);
						string item = SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 1);
						string item2 = SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 2);
						if (!string.IsNullOrEmpty(text))
						{
							list2.Add((text, item, item2));
						}
					}
				}
				foreach (var item3 in list2)
				{
					BeamConfigRepository.BeamConfigData beamConfigData = null;
					if (f4ksW8uP2iv)
					{
						BeamLayerState beamLayerState = BeamLayerDatabase.LB3sJolaQ7F(BMvsWXllbp2, item3.Item1);
						if (beamLayerState != null && beamLayerState.IsDesignStale)
						{
							BeamConfigRepository.BeamConfigData beamConfigData2 = BeamConfigSqlMapper.jVxntYhukod(dbConnection, null, item3.Item1, "DESIGN");
							BeamConfigRepository.BeamConfigData beamConfigData_ = BeamConfigSqlMapper.jVxntYhukod(dbConnection, null, item3.Item1, "DETAILING");
							if (beamConfigData2 != null)
							{
								beamConfigData = BeamConfigRepository.yvynzxDnGMg(beamConfigData_, beamConfigData2);
							}
						}
					}
					if (beamConfigData == null)
					{
						beamConfigData = BeamConfigSqlMapper.jVxntYhukod(dbConnection, null, item3.Item1, object_);
					}
					if (beamConfigData == null && f4ksW8uP2iv)
					{
						beamConfigData = BeamConfigSqlMapper.jVxntYhukod(dbConnection, null, item3.Item1, "DESIGN");
					}
					if (beamConfigData == null)
					{
						continue;
					}
					if (string.IsNullOrEmpty(beamConfigData.BeamMark))
					{
						beamConfigData.BeamMark = item3.Item2;
					}
					if (string.IsNullOrEmpty(beamConfigData.LevelName))
					{
						beamConfigData.LevelName = item3.Item3;
					}
					list.Add((item3.Item1, beamConfigData.BeamMark, beamConfigData.LevelName, beamConfigData));
					if (!string.IsNullOrEmpty(beamConfigData.BeamMark))
					{
						string key = beamConfigData.LevelName + "|" + beamConfigData.BeamMark;
						if (!dictionary2.ContainsKey(key))
						{
							dictionary2[key] = beamConfigData;
						}
						if (!dictionary3.ContainsKey(beamConfigData.BeamMark))
						{
							dictionary3[beamConfigData.BeamMark] = beamConfigData;
						}
					}
					foreach (string item4 in BeamLayerDatabase.pxDsJFORVaX(BMvsWXllbp2, item3.Item1))
					{
						if (!string.IsNullOrEmpty(item4))
						{
							dictionary[item4] = beamConfigData;
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}
		ObservableCollection<BeamGroupModel> observableCollection = jIFsWrfwq72?.Model?.BeamGroups;
		HashSet<BeamConfigRepository.BeamConfigData> hashSet = new HashSet<BeamConfigRepository.BeamConfigData>();
		int num = 0;
		if (observableCollection != null && observableCollection.Count > 0)
		{
			foreach (BeamGroupModel item5 in observableCollection)
			{
				if (item5 == null || item5.Spans == null || item5.Spans.Count == 0)
				{
					continue;
				}
				num++;
				BeamConfigRepository.BeamConfigData value = null;
				string text2 = item5.HostElement?.UniqueId;
				if (string.IsNullOrEmpty(text2) || !dictionary.TryGetValue(text2, out var value2))
				{
					if (item5.Spans != null)
					{
						foreach (BeamSpanModel span in item5.Spans)
						{
							string text3 = span?.BeamElement?.UniqueId;
							if (!string.IsNullOrEmpty(text3) && dictionary.TryGetValue(text3, out var value3))
							{
								value = value3;
								break;
							}
						}
					}
				}
				else
				{
					value = value2;
				}
				if (value == null && !string.IsNullOrEmpty(item5.Name))
				{
					string key2 = item5.LevelName + "|" + item5.Name;
					if (!dictionary2.TryGetValue(key2, out value))
					{
						dictionary3.TryGetValue(item5.Name, out value);
					}
				}
				if (value != null)
				{
					hashSet.Add(value);
					if (f4ksW8uP2iv && (HapsWqTsHvw || item5.RebarSets == null || item5.RebarSets.Count == 0) && value.RebarSets != null && value.RebarSets.Count > 0)
					{
						jIFsWrfwq72?.AFnskp4asMZ(item5);
						if ((item5.RebarSets == null || item5.RebarSets.Count == 0) && value.RebarSets.Count > 0)
						{
							item5.RebarSets = new ObservableCollection<RebarSetModel>(value.RebarSets);
							if (value.StructuralStirrups != null && value.StructuralStirrups.Count > 0)
							{
								item5.StructuralStirrupList = new ObservableCollection<BeamStructuralStirrupModel>(value.StructuralStirrups);
							}
						}
					}
				}
				object obj;
				if (f4ksW8uP2iv || value?.RebarSets == null)
				{
					if (!HapsWqTsHvw || value?.RebarSets == null || value.RebarSets.Count <= 0)
					{
						if (item5.RebarSets == null || item5.RebarSets.Count <= 0)
						{
							IList<RebarSetModel> list3 = value?.RebarSets;
							obj = list3 ?? new List<RebarSetModel>();
						}
						else
						{
							IList<RebarSetModel> list3 = item5.RebarSets;
							obj = list3;
						}
					}
					else
					{
						IList<RebarSetModel> list3 = value.RebarSets;
						obj = list3;
					}
				}
				else
				{
					IList<RebarSetModel> list3 = value.RebarSets;
					obj = list3;
				}
				IList<RebarSetModel> ilist_ = (IList<RebarSetModel>)obj;
				object obj2;
				if (!f4ksW8uP2iv && value?.StructuralStirrups != null)
				{
					IList<BeamStructuralStirrupModel> structuralStirrups = value.StructuralStirrups;
					obj2 = structuralStirrups;
				}
				else if (!HapsWqTsHvw || value?.StructuralStirrups == null || value.StructuralStirrups.Count <= 0)
				{
					if (item5.StructuralStirrupList != null && item5.StructuralStirrupList.Count > 0)
					{
						IList<BeamStructuralStirrupModel> structuralStirrups = item5.StructuralStirrupList;
						obj2 = structuralStirrups;
					}
					else
					{
						IList<BeamStructuralStirrupModel> structuralStirrups = value?.StructuralStirrups;
						obj2 = structuralStirrups ?? new List<BeamStructuralStirrupModel>();
					}
				}
				else
				{
					IList<BeamStructuralStirrupModel> structuralStirrups = value.StructuralStirrups;
					obj2 = structuralStirrups;
				}
				IList<BeamStructuralStirrupModel> ilist_2 = (IList<BeamStructuralStirrupModel>)obj2;
				mD0sSomae0K(item5, value, ilist_, ilist_2, num);
			}
		}
		if (list.Count > 0)
		{
			foreach (var aJ0365NXr3p in list)
			{
				if (aJ0365NXr3p.Item4 != null && !hashSet.Contains(aJ0365NXr3p.Item4) && (observableCollection == null || !observableCollection.Any((BeamGroupModel g) =>
				{
					if (g == null || !string.Equals(g.Name, aJ0365NXr3p.Item2, StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					return string.IsNullOrEmpty(aJ0365NXr3p.Item3) || string.IsNullOrEmpty(g.LevelName) || string.Equals(g.LevelName, aJ0365NXr3p.Item3, StringComparison.OrdinalIgnoreCase);
				})))
				{
					num++;
					S95sSk2ZDyu(aJ0365NXr3p.Item1, aJ0365NXr3p.Item4, num);
				}
			}
		}
		HapsWqTsHvw = false;
		xLssWTwPLWo();
		SelectedRow = AllRows.FirstOrDefault();
		TiwsW3SVf6C();
		StatusMessage = $"Đã nạp {AllRows.Count} nhịp dầm (Lớp: {((!f4ksW8uP2iv) ? "Thiết kế" : "Triển khai")}). Nhấp đúp vào ô để sửa trực tiếp.";
	}

	private void mD0sSomae0K(BeamGroupModel beamGroupModel_0, BeamConfigRepository.BeamConfigData beamConfigData_0, IList<RebarSetModel> ilist_0, IList<BeamStructuralStirrupModel> ilist_1, int int_1)
	{
		int count = beamGroupModel_0.Spans.Count;
		double a;
		if (beamConfigData_0 != null && !(beamConfigData_0.Cover <= 0.0))
		{
			a = beamConfigData_0.Cover;
		}
		else
		{
			a = ((!(beamGroupModel_0.Cover <= 0.0)) ? beamGroupModel_0.Cover : (jIFsWrfwq72?.ConcreteCover ?? 25.0));
		}
		RebarSetModel rebarSetModel = ilist_0.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 1);
		RebarSetModel rebarSetModel_ = ilist_0.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 2);
		RebarSetModel rebarSetModel_2 = ilist_0.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 3);
		RebarSetModel rebarSetModel2 = ilist_0.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 1);
		RebarSetModel rebarSetModel_3 = ilist_0.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 2);
		RebarSetModel? rebarSetModel_4 = ilist_0.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 3);
		string main1Top = NlPsWL9HsR1(rebarSetModel);
		string main2Top = NlPsWL9HsR1(rebarSetModel_);
		string main3Top = NlPsWL9HsR1(rebarSetModel_2);
		string main1Bot = NlPsWL9HsR1(rebarSetModel2);
		string main2Bot = NlPsWL9HsR1(rebarSetModel_3);
		string main3Bot = NlPsWL9HsR1(rebarSetModel_4);
		double a2 = rebarSetModel?.AnchorLeft ?? rebarSetModel2?.AnchorLeft ?? 250.0;
		double a3 = rebarSetModel?.AnchorRight ?? rebarSetModel2?.AnchorRight ?? 250.0;
		string anchorLeftRight = $"{Math.Round(a2):0} / {Math.Round(a3):0}";
		string sideBarDisplay = ivGsWls2C6R(beamGroupModel_0, beamConfigData_0, ilist_0);
		object obj;
		if (beamConfigData_0 != null)
		{
			obj = beamConfigData_0.GeneralSettings;
			if (obj != null)
			{
				goto IL_014c;
			}
		}
		else
		{
			obj = null;
		}
		obj = jIFsWrfwq72?.xjfsA9yThQs();
		goto IL_014c;
		IL_014c:
		BeamDetailingSettings beamDetailingSettings = (BeamDetailingSettings)obj;
		string text = ((beamDetailingSettings != null && beamDetailingSettings.EnableHangerStirrups && beamDetailingSettings.HangerStirrupCount > 0) ? $"{beamDetailingSettings.HangerStirrupCount}d8a{Math.Round(beamDetailingSettings.HangerStirrupSpacing):0}" : "-");
		string text2 = ((beamDetailingSettings != null && beamDetailingSettings.EnableDiagonalBars) ? $"2D16 ({Math.Round(beamDetailingSettings.DiagonalBarAngle):0}°)" : "-");
		double num = 0.0;
		int EmU3674I4di;
		BeamRebarSpreadsheetRow beamRebarSpreadsheetRow2;
		object obj4;
		BeamSpanModel beamSpanModel;
		string text3;
		string addL1LeftTop;
		string addL1MidBot;
		string addL1RightTop;
		string addL2LeftTop;
		string addL2MidBot;
		string addL2RightTop;
		string addL3LeftTop;
		string addL3MidBot;
		string addL3RightTop;
		string text4;
		string stirrupMiddle;
		string stirrupRight;
		string structuralStirrupDisplay;
		bool flag;
		BeamRebarSpreadsheetRow beamRebarSpreadsheetRow3;
		double num2;
		for (EmU3674I4di = 0; EmU3674I4di < count; beamRebarSpreadsheetRow2.BeamMark = (string)obj4, beamRebarSpreadsheetRow2.SpanName = $"Nhịp {EmU3674I4di + 1}", beamRebarSpreadsheetRow2.SpanMark = (string.IsNullOrEmpty(beamSpanModel.Mark) ? $"{beamGroupModel_0.Name}-{EmU3674I4di + 1}" : beamSpanModel.Mark), beamRebarSpreadsheetRow2.Dimension = $"{Math.Round(beamSpanModel.Width):0}x{Math.Round(beamSpanModel.Height):0}", beamRebarSpreadsheetRow2.SpanLengthDisplay = $"{Math.Round(beamSpanModel.Length):0}", beamRebarSpreadsheetRow2.SupportLeftRightDisplay = YC0sWCs4r45(beamSpanModel.LeftSupportType, beamSpanModel.LeftSupportWidth) + " / " + YC0sWCs4r45(beamSpanModel.RightSupportType, beamSpanModel.RightSupportWidth), beamRebarSpreadsheetRow2.Cover = $"{Math.Round(a):0}", beamRebarSpreadsheetRow2.SecondaryBeamDisplay = text3, beamRebarSpreadsheetRow2.Main1Top = main1Top, beamRebarSpreadsheetRow2.Main1Bot = main1Bot, beamRebarSpreadsheetRow2.Main2Top = main2Top, beamRebarSpreadsheetRow2.Main2Bot = main2Bot, beamRebarSpreadsheetRow2.Main3Top = main3Top, beamRebarSpreadsheetRow2.Main3Bot = main3Bot, beamRebarSpreadsheetRow2.AnchorLeftRight = anchorLeftRight, beamRebarSpreadsheetRow2.AddL1LeftTop = addL1LeftTop, beamRebarSpreadsheetRow2.AddL1MidBot = addL1MidBot, beamRebarSpreadsheetRow2.AddL1RightTop = addL1RightTop, beamRebarSpreadsheetRow2.AddL2LeftTop = addL2LeftTop, beamRebarSpreadsheetRow2.AddL2MidBot = addL2MidBot, beamRebarSpreadsheetRow2.AddL2RightTop = addL2RightTop, beamRebarSpreadsheetRow2.AddL3LeftTop = addL3LeftTop, beamRebarSpreadsheetRow2.AddL3MidBot = addL3MidBot, beamRebarSpreadsheetRow2.AddL3RightTop = addL3RightTop, beamRebarSpreadsheetRow2.StirrupLeft = text4, beamRebarSpreadsheetRow2.StirrupMiddle = stirrupMiddle, beamRebarSpreadsheetRow2.StirrupRight = stirrupRight, beamRebarSpreadsheetRow2.StructuralStirrupDisplay = structuralStirrupDisplay, beamRebarSpreadsheetRow2.SideBarDisplay = sideBarDisplay, beamRebarSpreadsheetRow2.SuspensionStirrup = ((!flag) ? "-" : text), beamRebarSpreadsheetRow2.DiagonalBarDisplay = ((!flag) ? "-" : text2), beamRebarSpreadsheetRow3 = beamRebarSpreadsheetRow2, beamRebarSpreadsheetRow3.SuppressCallback = false, beamRebarSpreadsheetRow3.OnCellEditedCallback = D4VsSA7XaLO, AllRows.Add(beamRebarSpreadsheetRow3), num = num2, EmU3674I4di++)
		{
			beamSpanModel = beamGroupModel_0.Spans[EmU3674I4di];
			double length = beamSpanModel.Length;
			num2 = num + length;
			text3 = rFrsWiEZ7hF(beamGroupModel_0.SecondaryBeams, beamSpanModel.VirtualSupports, num, num2);
			flag = text3 != "-";
			RebarSetModel rebarSetModel3 = ilist_0.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == EmU3674I4di) ?? ilist_0.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
			text4 = "-";
			stirrupMiddle = "-";
			stirrupRight = "-";
			if (rebarSetModel3 != null)
			{
				int value = ((rebarSetModel3.Quantity <= 0) ? 2 : rebarSetModel3.Quantity);
				string value2 = $"({value}s)";
				string value3 = (rebarSetModel3.Diameter ?? "d8").ToLowerInvariant();
				text4 = $"{value3}a{Math.Round(rebarSetModel3.SpacingSupport):0}{value2}";
				stirrupMiddle = $"{value3}a{Math.Round(rebarSetModel3.SpacingCenter):0}{value2}";
				stirrupRight = text4;
			}
			structuralStirrupDisplay = V76sWeWuuiL(ilist_1?.FirstOrDefault((BeamStructuralStirrupModel x) => x.SpanIndex == EmU3674I4di));
			addL1LeftTop = NlPsWL9HsR1(yHdsWHLQhUi(ilist_0, 1, EmU3674I4di, bool_4: true));
			addL1RightTop = NlPsWL9HsR1(yHdsWHLQhUi(ilist_0, 1, EmU3674I4di, bool_4: false));
			addL1MidBot = NlPsWL9HsR1(gZWsWU5EsKN(ilist_0, 1, EmU3674I4di));
			addL2LeftTop = NlPsWL9HsR1(yHdsWHLQhUi(ilist_0, 2, EmU3674I4di, bool_4: true));
			addL2RightTop = NlPsWL9HsR1(yHdsWHLQhUi(ilist_0, 2, EmU3674I4di, bool_4: false));
			addL2MidBot = NlPsWL9HsR1(gZWsWU5EsKN(ilist_0, 2, EmU3674I4di));
			addL3LeftTop = NlPsWL9HsR1(yHdsWHLQhUi(ilist_0, 3, EmU3674I4di, bool_4: true));
			addL3RightTop = NlPsWL9HsR1(yHdsWHLQhUi(ilist_0, 3, EmU3674I4di, bool_4: false));
			addL3MidBot = NlPsWL9HsR1(gZWsWU5EsKN(ilist_0, 3, EmU3674I4di));
			beamRebarSpreadsheetRow2 = new BeamRebarSpreadsheetRow
			{
				SuppressCallback = true,
				SourceGroup = beamGroupModel_0,
				SourceConfig = beamConfigData_0
			};
			Element hostElement = beamGroupModel_0.HostElement;
			object obj2;
			if (hostElement != null)
			{
				obj2 = hostElement.UniqueId;
				if (obj2 != null)
				{
					goto IL_032f;
				}
			}
			else
			{
				obj2 = null;
			}
			Element beamElement = beamSpanModel.BeamElement;
			if (beamElement != null)
			{
				obj2 = beamElement.UniqueId;
				if (obj2 != null)
				{
					goto IL_032f;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_032f;
			IL_0356:
			object obj3;
			beamRebarSpreadsheetRow2.LevelName = (string)obj3;
			obj4 = beamGroupModel_0.Name;
			if (obj4 != null)
			{
				continue;
			}
			if (beamConfigData_0 != null)
			{
				obj4 = beamConfigData_0.BeamMark;
				if (obj4 != null)
				{
					continue;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = $"Beam-{int_1}";
			continue;
			IL_032f:
			beamRebarSpreadsheetRow2.UniqueId = (string)obj2;
			beamRebarSpreadsheetRow2.GroupOrderIndex = int_1;
			beamRebarSpreadsheetRow2.SpanIndex = EmU3674I4di;
			obj3 = beamGroupModel_0.LevelName;
			if (obj3 == null)
			{
				if (beamConfigData_0 != null)
				{
					obj3 = beamConfigData_0.LevelName;
					if (obj3 != null)
					{
						goto IL_0356;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "";
			}
			goto IL_0356;
		}
	}

	private void S95sSk2ZDyu(string string_14, BeamConfigRepository.BeamConfigData beamConfigData_0, int int_1)
	{
		if (beamConfigData_0 == null)
		{
			return;
		}
		List<RebarSetModel> list = beamConfigData_0.RebarSets ?? new List<RebarSetModel>();
		List<BeamStructuralStirrupModel> source = beamConfigData_0.StructuralStirrups ?? new List<BeamStructuralStirrupModel>();
		List<BeamConfigRepository.SpanConfigData> list2 = beamConfigData_0.Spans ?? new List<BeamConfigRepository.SpanConfigData>();
		int num = Math.Max(1, (list2.Count <= 0) ? beamConfigData_0.SpanCount : list2.Count);
		RebarSetModel rebarSetModel = list.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 1);
		RebarSetModel rebarSetModel_ = list.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 2);
		RebarSetModel rebarSetModel_2 = list.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 3);
		RebarSetModel rebarSetModel2 = list.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 1);
		RebarSetModel rebarSetModel_3 = list.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 2);
		RebarSetModel rebarSetModel_4 = list.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 3);
		double a = rebarSetModel?.AnchorLeft ?? rebarSetModel2?.AnchorLeft ?? 250.0;
		double a2 = rebarSetModel?.AnchorRight ?? rebarSetModel2?.AnchorRight ?? 250.0;
		string sideBarDisplay = ivGsWls2C6R(null, beamConfigData_0, list);
		int NTK36g8o235;
		for (NTK36g8o235 = 0; NTK36g8o235 < num; NTK36g8o235++)
		{
			BeamConfigRepository.SpanConfigData spanConfigData = ((NTK36g8o235 >= list2.Count) ? null : list2[NTK36g8o235]);
			double a3;
			if (spanConfigData != null && !(spanConfigData.Width <= 0.0))
			{
				a3 = spanConfigData.Width;
			}
			else
			{
				a3 = ((beamConfigData_0.BeamWidth <= 0.0) ? 300.0 : beamConfigData_0.BeamWidth);
			}
			double a4;
			if (spanConfigData != null && !(spanConfigData.Height <= 0.0))
			{
				a4 = spanConfigData.Height;
			}
			else
			{
				a4 = ((beamConfigData_0.BeamHeight <= 0.0) ? 600.0 : beamConfigData_0.BeamHeight);
			}
			double a5 = spanConfigData?.Length ?? 0.0;
			RebarSetModel rebarSetModel3 = list.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == NTK36g8o235) ?? list.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
			string text = "-";
			string stirrupMiddle = "-";
			if (rebarSetModel3 != null)
			{
				int value = ((rebarSetModel3.Quantity <= 0) ? 2 : rebarSetModel3.Quantity);
				string value2 = (rebarSetModel3.Diameter ?? "d8").ToLowerInvariant();
				text = $"{value2}a{Math.Round(rebarSetModel3.SpacingSupport):0}({value}s)";
				stirrupMiddle = $"{value2}a{Math.Round(rebarSetModel3.SpacingCenter):0}({value}s)";
			}
			BeamStructuralStirrupModel beamStructuralStirrupModel_ = source.FirstOrDefault((BeamStructuralStirrupModel x) => x.SpanIndex == NTK36g8o235);
			BeamRebarSpreadsheetRow beamRebarSpreadsheetRow2 = new BeamRebarSpreadsheetRow
			{
				SuppressCallback = true,
				SourceConfig = beamConfigData_0,
				GroupGuid = string_14,
				UniqueId = (beamConfigData_0.UniqueId ?? ""),
				GroupOrderIndex = int_1,
				SpanIndex = NTK36g8o235,
				LevelName = (beamConfigData_0.LevelName ?? ""),
				BeamMark = (beamConfigData_0.BeamMark ?? $"Beam-{int_1}"),
				SpanName = $"Nhịp {NTK36g8o235 + 1}",
				SpanMark = $"{beamConfigData_0.BeamMark}-{NTK36g8o235 + 1}",
				Dimension = $"{Math.Round(a3):0}x{Math.Round(a4):0}",
				SpanLengthDisplay = $"{Math.Round(a5):0}",
				SupportLeftRightDisplay = ((spanConfigData == null) ? "-" : $"G{Math.Round(spanConfigData.LeftSupportWidth):0} / G{Math.Round(spanConfigData.RightSupportWidth):0}"),
				Cover = $"{Math.Round((beamConfigData_0.Cover <= 0.0) ? 25.0 : beamConfigData_0.Cover):0}",
				SecondaryBeamDisplay = ((beamConfigData_0.SecondaryBeams == null || beamConfigData_0.SecondaryBeams.Count <= 0) ? "-" : $"{beamConfigData_0.SecondaryBeams.Count}DP"),
				Main1Top = NlPsWL9HsR1(rebarSetModel),
				Main1Bot = NlPsWL9HsR1(rebarSetModel2),
				Main2Top = NlPsWL9HsR1(rebarSetModel_),
				Main2Bot = NlPsWL9HsR1(rebarSetModel_3),
				Main3Top = NlPsWL9HsR1(rebarSetModel_2),
				Main3Bot = NlPsWL9HsR1(rebarSetModel_4),
				AnchorLeftRight = $"{Math.Round(a):0} / {Math.Round(a2):0}",
				AddL1LeftTop = NlPsWL9HsR1(yHdsWHLQhUi(list, 1, NTK36g8o235, bool_4: true)),
				AddL1MidBot = NlPsWL9HsR1(gZWsWU5EsKN(list, 1, NTK36g8o235)),
				AddL1RightTop = NlPsWL9HsR1(yHdsWHLQhUi(list, 1, NTK36g8o235, bool_4: false)),
				AddL2LeftTop = NlPsWL9HsR1(yHdsWHLQhUi(list, 2, NTK36g8o235, bool_4: true)),
				AddL2MidBot = NlPsWL9HsR1(gZWsWU5EsKN(list, 2, NTK36g8o235)),
				AddL2RightTop = NlPsWL9HsR1(yHdsWHLQhUi(list, 2, NTK36g8o235, bool_4: false)),
				AddL3LeftTop = NlPsWL9HsR1(yHdsWHLQhUi(list, 3, NTK36g8o235, bool_4: true)),
				AddL3MidBot = NlPsWL9HsR1(gZWsWU5EsKN(list, 3, NTK36g8o235)),
				AddL3RightTop = NlPsWL9HsR1(yHdsWHLQhUi(list, 3, NTK36g8o235, bool_4: false)),
				StirrupLeft = text,
				StirrupMiddle = stirrupMiddle,
				StirrupRight = text,
				StructuralStirrupDisplay = V76sWeWuuiL(beamStructuralStirrupModel_),
				SideBarDisplay = sideBarDisplay,
				SuspensionStirrup = "-",
				DiagonalBarDisplay = "-"
			};
			beamRebarSpreadsheetRow2.SuppressCallback = false;
			beamRebarSpreadsheetRow2.OnCellEditedCallback = D4VsSA7XaLO;
			AllRows.Add(beamRebarSpreadsheetRow2);
		}
	}

	private void D4VsSA7XaLO(BeamRebarSpreadsheetRow beamRebarSpreadsheetRow_1, string string_14)
	{
		rb6sW0Arh95++;
		owgsWZFFfvK();
		if (aGFsW2TVMCC.Contains(string_14))
		{
			string string_15 = beamRebarSpreadsheetRow_1.FdnsSHiRWUs(string_14);
			foreach (BeamRebarSpreadsheetRow item in AllRows.Where((BeamRebarSpreadsheetRow r) => r != beamRebarSpreadsheetRow_1 && r.GroupOrderIndex == beamRebarSpreadsheetRow_1.GroupOrderIndex))
			{
				item.SuppressCallback = true;
				item.cQAsSUAshxF(string_14, string_15);
				item.IsModified = true;
				item.SuppressCallback = false;
			}
		}
		StatusMessage = $"Đã cập nhật {beamRebarSpreadsheetRow_1.BeamMark} ({beamRebarSpreadsheetRow_1.SpanName}) — [{string_14} = {beamRebarSpreadsheetRow_1.FdnsSHiRWUs(string_14)}].";
	}

	private void DgVsSFR08Ew()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "Chọn tệp cơ sở dữ liệu cấu hình thép dầm (HtBeamRebar.htrebar)",
			Filter = "HT Beam Rebar Database (*.htrebar)|*.htrebar|Tất cả tệp (*.*)|*.*",
			FileName = "HtBeamRebar.htrebar"
		};
		if (!string.IsNullOrEmpty(BMvsWXllbp2) && Directory.Exists(Path.GetDirectoryName(BMvsWXllbp2)))
		{
			openFileDialog.InitialDirectory = Path.GetDirectoryName(BMvsWXllbp2);
		}
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		BMvsWXllbp2 = openFileDialog.FileName;
		HapsWqTsHvw = true;
		if (jIFsWrfwq72 != null)
		{
			string directoryName = Path.GetDirectoryName(BMvsWXllbp2);
			if (!string.IsNullOrEmpty(directoryName) && Directory.Exists(directoryName))
			{
				jIFsWrfwq72.ConfigFolderPath = directoryName;
				jIFsWrfwq72.bSKs4DhfYD2();
			}
		}
		mBFsS4SkXS1();
	}

	private void irDsSYa12SH()
	{
		BeamRebarSpreadsheetRow beamRebarSpreadsheetRow2 = SelectedRow ?? AllRows.FirstOrDefault();
		if (beamRebarSpreadsheetRow2 == null || string.IsNullOrEmpty(ActiveColumnPropertyName))
		{
			return;
		}
		string text = beamRebarSpreadsheetRow2.FdnsSHiRWUs(ActiveColumnPropertyName);
		if (text != null)
		{
			int num = 0;
			foreach (object item in (IEnumerable)RowsView)
			{
				if (item is BeamRebarSpreadsheetRow { IsChecked: not false } beamRebarSpreadsheetRow3)
				{
					beamRebarSpreadsheetRow3.cQAsSUAshxF(ActiveColumnPropertyName, text);
					num++;
				}
			}
			StatusMessage = $"Đã điền xuống giá trị \"{text}\" (Cột {ActiveColumnPropertyName}) cho {num} nhịp đang chọn.";
		}
		else
		{
			StatusMessage = "Cột đang chọn là cột thông tin chỉ đọc (Read-only), không thể điền xuống.";
		}
	}

	private void ubEsSd3lCoy()
	{
		BeamRebarSpreadsheetRow nds36kt2EPK = SelectedRow ?? AllRows.FirstOrDefault();
		if (nds36kt2EPK == null)
		{
			return;
		}
		BeamRebarSpreadsheetRow beamRebarSpreadsheetRow2 = AllRows.FirstOrDefault((BeamRebarSpreadsheetRow r) => r.GroupOrderIndex == nds36kt2EPK.GroupOrderIndex && r.SpanIndex == 0);
		if (beamRebarSpreadsheetRow2 == null)
		{
			return;
		}
		string[] array = new string[16]
		{
			"Dimension", "AddL1LeftTop", "AddL1MidBot", "AddL1RightTop", "AddL2LeftTop", "AddL2MidBot", "AddL2RightTop", "AddL3LeftTop", "AddL3MidBot", "AddL3RightTop",
			"StirrupLeft", "StirrupMiddle", "StirrupRight", "StructuralStirrupDisplay", "SuspensionStirrup", "DiagonalBarDisplay"
		};
		List<BeamRebarSpreadsheetRow> list = AllRows.Where((BeamRebarSpreadsheetRow r) => r.GroupOrderIndex == nds36kt2EPK.GroupOrderIndex && r.SpanIndex > 0).ToList();
		foreach (BeamRebarSpreadsheetRow item in list)
		{
			string[] array2 = array;
			foreach (string string_ in array2)
			{
				item.cQAsSUAshxF(string_, beamRebarSpreadsheetRow2.FdnsSHiRWUs(string_));
			}
		}
		StatusMessage = $"Đã sao chép cấu hình Nhịp 1 sang {list.Count} nhịp còn lại của dầm {nds36kt2EPK.BeamMark}.";
	}

	private void FGRsSpgG1ga()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "Xuất bảng cấu hình Thép Dầm ra Excel",
			Filter = "Excel file (*.xlsx;*.xls)|*.xlsx;*.xls",
			FileName = $"BeamRebarSpreadsheet_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			List<BeamRebarTableRow> list = AllRows.Select((BeamRebarSpreadsheetRow r) => new BeamRebarTableRow
			{
				UniqueId = r.UniqueId,
				BeamMark = r.BeamMark,
				STT = r.SpanMark,
				SpanName = r.SpanName,
				Dimension = r.Dimension,
				Main1Top = ((!r.IsFirstSpan) ? "" : gyQsWcJWdD2(r.Main1Top)),
				Main1Bot = (r.IsFirstSpan ? gyQsWcJWdD2(r.Main1Bot) : ""),
				Main2Top = (r.IsFirstSpan ? gyQsWcJWdD2(r.Main2Top) : ""),
				Main2Bot = (r.IsFirstSpan ? gyQsWcJWdD2(r.Main2Bot) : ""),
				Main3Top = (r.IsFirstSpan ? gyQsWcJWdD2(r.Main3Top) : ""),
				Main3Bot = ((!r.IsFirstSpan) ? "" : gyQsWcJWdD2(r.Main3Bot)),
				StirrupLeft = gyQsWcJWdD2(r.StirrupLeft),
				StirrupMiddle = gyQsWcJWdD2(r.StirrupMiddle),
				StirrupRight = gyQsWcJWdD2(r.StirrupRight),
				AddL1LeftTop = gyQsWcJWdD2(r.AddL1LeftTop),
				AddL1MidBot = gyQsWcJWdD2(r.AddL1MidBot),
				AddL1RightTop = gyQsWcJWdD2(r.AddL1RightTop),
				AddL2LeftTop = gyQsWcJWdD2(r.AddL2LeftTop),
				AddL2MidBot = gyQsWcJWdD2(r.AddL2MidBot),
				AddL2RightTop = gyQsWcJWdD2(r.AddL2RightTop),
				AddL3LeftTop = gyQsWcJWdD2(r.AddL3LeftTop),
				AddL3MidBot = gyQsWcJWdD2(r.AddL3MidBot),
				AddL3RightTop = gyQsWcJWdD2(r.AddL3RightTop),
				SuspensionStirrup = gyQsWcJWdD2(r.SuspensionStirrup),
				SuspensionVShape = gyQsWcJWdD2(r.DiagonalBarDisplay)
			}).ToList();
			BeamConfigExcelExporter.IeNsezpqibx(saveFileDialog.FileName, list);
			StatusMessage = $"Đã xuất {list.Count} dòng ra tệp Excel: {Path.GetFileName(saveFileDialog.FileName)}";
			Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void qbQsStu3Jwc()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "Nhập cấu hình Thép Dầm từ Excel vào bảng",
			Filter = "Excel file (*.xlsx;*.xls)|*.xlsx;*.xls"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			List<BeamRebarTableRow> list = BeamConfigExcelExporter.nYKslnkrM46(openFileDialog.FileName);
			if (list != null && list.Count != 0)
			{
				List<List<BeamRebarTableRow>> list2 = new List<List<BeamRebarTableRow>>();
				List<BeamRebarTableRow> list3 = null;
				string b = null;
				string b2 = null;
				foreach (BeamRebarTableRow item in list)
				{
					bool flag = string.Equals(item.SpanName?.Trim(), "Nhịp 1", StringComparison.OrdinalIgnoreCase) || string.Equals(item.SpanName?.Trim(), "Span 1", StringComparison.OrdinalIgnoreCase);
					if (((list3 == null) | flag) || (!string.IsNullOrEmpty(item.UniqueId) && !string.Equals(item.UniqueId, b, StringComparison.OrdinalIgnoreCase)) || !string.Equals(item.BeamMark, b2, StringComparison.OrdinalIgnoreCase))
					{
						list3 = new List<BeamRebarTableRow>();
						list2.Add(list3);
					}
					list3.Add(item);
					b = item.UniqueId;
					b2 = item.BeamMark;
				}
				HashSet<int> hashSet = new HashSet<int>();
				int num = 0;
				foreach (IGrouping<int, BeamRebarSpreadsheetRow> item2 in from r in AllRows
					group r by r.GroupOrderIndex)
				{
					BeamRebarSpreadsheetRow beamRebarSpreadsheetRow2 = item2.First();
					string text = ayfsWwCtQpr(beamRebarSpreadsheetRow2.BeamMark);
					int num2 = -1;
					if (!string.IsNullOrEmpty(beamRebarSpreadsheetRow2.UniqueId))
					{
						for (int num3 = 0; num3 < list2.Count; num3++)
						{
							if (!hashSet.Contains(num3))
							{
								BeamRebarTableRow beamRebarTableRow = list2[num3][0];
								if (!string.IsNullOrEmpty(beamRebarTableRow.UniqueId) && string.Equals(beamRebarTableRow.UniqueId, beamRebarSpreadsheetRow2.UniqueId, StringComparison.OrdinalIgnoreCase))
								{
									num2 = num3;
									break;
								}
							}
						}
					}
					int num4 = item2.Count();
					if (num2 < 0)
					{
						for (int num5 = 0; num5 < list2.Count; num5++)
						{
							if (!hashSet.Contains(num5) && string.Equals(list2[num5][0].BeamMark?.Trim(), beamRebarSpreadsheetRow2.BeamMark?.Trim(), StringComparison.OrdinalIgnoreCase) && list2[num5].Count == num4)
							{
								num2 = num5;
								break;
							}
						}
					}
					if (num2 < 0)
					{
						for (int num6 = 0; num6 < list2.Count; num6++)
						{
							if (!hashSet.Contains(num6))
							{
								BeamRebarTableRow beamRebarTableRow2 = list2[num6][0];
								if (string.Equals(beamRebarTableRow2.BeamMark?.Trim(), beamRebarSpreadsheetRow2.BeamMark?.Trim(), StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrEmpty(text) && string.Equals(ayfsWwCtQpr(beamRebarTableRow2.BeamMark), text, StringComparison.OrdinalIgnoreCase)))
								{
									num2 = num6;
									break;
								}
							}
						}
					}
					if (num2 < 0)
					{
						continue;
					}
					hashSet.Add(num2);
					List<BeamRebarTableRow> list4 = list2[num2];
					List<BeamRebarSpreadsheetRow> list5 = item2.OrderBy((BeamRebarSpreadsheetRow r) => r.SpanIndex).ToList();
					for (int num7 = 0; num7 < Math.Min(list5.Count, list4.Count); num7++)
					{
						BeamRebarSpreadsheetRow beamRebarSpreadsheetRow3 = list5[num7];
						BeamRebarTableRow beamRebarTableRow3 = list4[num7];
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.Dimension))
						{
							beamRebarSpreadsheetRow3.Dimension = beamRebarTableRow3.Dimension;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.Main1Top))
						{
							beamRebarSpreadsheetRow3.Main1Top = beamRebarTableRow3.Main1Top;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.Main1Bot))
						{
							beamRebarSpreadsheetRow3.Main1Bot = beamRebarTableRow3.Main1Bot;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.Main2Top))
						{
							beamRebarSpreadsheetRow3.Main2Top = beamRebarTableRow3.Main2Top;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.Main2Bot))
						{
							beamRebarSpreadsheetRow3.Main2Bot = beamRebarTableRow3.Main2Bot;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.Main3Top))
						{
							beamRebarSpreadsheetRow3.Main3Top = beamRebarTableRow3.Main3Top;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.Main3Bot))
						{
							beamRebarSpreadsheetRow3.Main3Bot = beamRebarTableRow3.Main3Bot;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.StirrupLeft))
						{
							beamRebarSpreadsheetRow3.StirrupLeft = beamRebarTableRow3.StirrupLeft;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.StirrupMiddle))
						{
							beamRebarSpreadsheetRow3.StirrupMiddle = beamRebarTableRow3.StirrupMiddle;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.StirrupRight))
						{
							beamRebarSpreadsheetRow3.StirrupRight = beamRebarTableRow3.StirrupRight;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.AddL1LeftTop))
						{
							beamRebarSpreadsheetRow3.AddL1LeftTop = beamRebarTableRow3.AddL1LeftTop;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.AddL1MidBot))
						{
							beamRebarSpreadsheetRow3.AddL1MidBot = beamRebarTableRow3.AddL1MidBot;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.AddL1RightTop))
						{
							beamRebarSpreadsheetRow3.AddL1RightTop = beamRebarTableRow3.AddL1RightTop;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.AddL2LeftTop))
						{
							beamRebarSpreadsheetRow3.AddL2LeftTop = beamRebarTableRow3.AddL2LeftTop;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.AddL2MidBot))
						{
							beamRebarSpreadsheetRow3.AddL2MidBot = beamRebarTableRow3.AddL2MidBot;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.AddL2RightTop))
						{
							beamRebarSpreadsheetRow3.AddL2RightTop = beamRebarTableRow3.AddL2RightTop;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.AddL3LeftTop))
						{
							beamRebarSpreadsheetRow3.AddL3LeftTop = beamRebarTableRow3.AddL3LeftTop;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.AddL3MidBot))
						{
							beamRebarSpreadsheetRow3.AddL3MidBot = beamRebarTableRow3.AddL3MidBot;
						}
						if (!string.IsNullOrWhiteSpace(beamRebarTableRow3.AddL3RightTop))
						{
							beamRebarSpreadsheetRow3.AddL3RightTop = beamRebarTableRow3.AddL3RightTop;
						}
						beamRebarSpreadsheetRow3.IsModified = true;
						num++;
					}
				}
				StatusMessage = $"Đã nhập dữ liệu từ Excel cho {num} nhịp dầm.";
			}
			else
			{
				StatusMessage = "Tệp Excel trống hoặc không đúng định dạng.";
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi nhập Excel: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ExecuteSaveToDbOnly()
	{
		int value = RtgsWVuiSUc(bool_4: true);
		rb6sW0Arh95 = 0;
		foreach (BeamRebarSpreadsheetRow allRow in AllRows)
		{
			allRow.IsModified = false;
		}
		owgsWZFFfvK();
		StatusMessage = $"Đã lưu cấu hình của {value} nhóm dầm vào tệp HtBeamRebar.htrebar và cập nhật mô hình.";
	}

	private void LWZsSzgjW42()
	{
		RtgsWVuiSUc(bool_4: true);
		CloseWindowCallback?.Invoke();
	}

	private int RtgsWVuiSUc(bool bool_4)
	{
		IyysSE5CyMI();
		int num = 0;
		foreach (IGrouping<int, BeamRebarSpreadsheetRow> item in from r in AllRows
			group r by r.GroupOrderIndex)
		{
			List<BeamRebarSpreadsheetRow> list = item.OrderBy((BeamRebarSpreadsheetRow r) => r.SpanIndex).ToList();
			BeamRebarSpreadsheetRow beamRebarSpreadsheetRow2 = list.First();
			BeamGroupModel sourceGroup = beamRebarSpreadsheetRow2.SourceGroup;
			bool flag = list.Any((BeamRebarSpreadsheetRow r) => r.IsModified);
			if (sourceGroup != null)
			{
				if (flag)
				{
					UrssWn8KQUf(sourceGroup, list);
					jIFsWrfwq72?.vWdskdhc9mp(sourceGroup);
					num++;
				}
				else if (sourceGroup.RebarSets != null && sourceGroup.RebarSets.Count > 0 && beamRebarSpreadsheetRow2.SourceConfig == null)
				{
					jIFsWrfwq72?.vWdskdhc9mp(sourceGroup);
					num++;
				}
			}
			else if (flag && beamRebarSpreadsheetRow2.SourceConfig != null && !string.IsNullOrEmpty(BMvsWXllbp2) && File.Exists(BMvsWXllbp2) && !string.IsNullOrEmpty(beamRebarSpreadsheetRow2.GroupGuid))
			{
				ncYsWsP0rKV(beamRebarSpreadsheetRow2.SourceConfig, list);
				List<string> list2 = BeamLayerDatabase.pxDsJFORVaX(BMvsWXllbp2, beamRebarSpreadsheetRow2.GroupGuid);
				if (list2.Count == 0 && !string.IsNullOrEmpty(beamRebarSpreadsheetRow2.UniqueId))
				{
					list2.Add(beamRebarSpreadsheetRow2.UniqueId);
				}
				if (list2.Count > 0)
				{
					BeamLayerDatabase.P3bsJd82drB(BMvsWXllbp2, list2, beamRebarSpreadsheetRow2.BeamMark, beamRebarSpreadsheetRow2.LevelName, null, BeamConfigSqlMapper.EWhntAy9vGD(beamRebarSpreadsheetRow2.SourceConfig), null, null, bool_0: true);
					num++;
				}
			}
		}
		if (bool_4 && jIFsWrfwq72 != null)
		{
			jIFsWrfwq72.EZOs4J9i3X8();
		}
		return num;
	}

	private void UrssWn8KQUf(BeamGroupModel beamGroupModel_0, List<BeamRebarSpreadsheetRow> list_0)
	{
		if (beamGroupModel_0 == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		int l1d36FcAZHT = beamGroupModel_0.Spans?.Count ?? list_0.Count;
		BeamRebarSpreadsheetRow beamRebarSpreadsheetRow2 = list_0[0];
		if (YAHsWm1BLk2(beamRebarSpreadsheetRow2.Cover, out var double_) && double_ > 0.0)
		{
			beamGroupModel_0.Cover = double_;
		}
		for (int i = 0; i < Math.Min(l1d36FcAZHT, list_0.Count); i++)
		{
			BeamRebarSpreadsheetRow beamRebarSpreadsheetRow3 = list_0[i];
			BeamSpanModel beamSpanModel = beamGroupModel_0.Spans[i];
			if (A7gsWxIOZnZ(beamRebarSpreadsheetRow3.Dimension, out var double_2, out var double_3) && double_2 > 0.0 && double_3 > 0.0)
			{
				beamSpanModel.Width = double_2;
				beamSpanModel.Height = double_3;
				if (i == 0)
				{
					beamGroupModel_0.BeamWidth = double_2;
					beamGroupModel_0.BeamHeight = double_3;
				}
			}
		}
		double gjx36YiGbCv = 250.0;
		double OVv36dWGGmQ = 250.0;
		List<double> list = OLPsWjTukYu(beamRebarSpreadsheetRow2.AnchorLeftRight);
		if (list.Count >= 1)
		{
			gjx36YiGbCv = list[0];
		}
		if (list.Count < 2)
		{
			if (list.Count == 1)
			{
				OVv36dWGGmQ = gjx36YiGbCv;
			}
		}
		else
		{
			OVv36dWGGmQ = list[1];
		}
		List<RebarSetModel> jwm36Afv7t4 = new List<RebarSetModel>();
		aVisWQn78bs(beamRebarSpreadsheetRow2.Main1Top, BeamRebarType.TopMain, 1);
		aVisWQn78bs(beamRebarSpreadsheetRow2.Main2Top, BeamRebarType.TopMain, 2);
		aVisWQn78bs(beamRebarSpreadsheetRow2.Main3Top, BeamRebarType.TopMain, 3);
		aVisWQn78bs(beamRebarSpreadsheetRow2.Main1Bot, BeamRebarType.BottomMain, 1);
		aVisWQn78bs(beamRebarSpreadsheetRow2.Main2Bot, BeamRebarType.BottomMain, 2);
		aVisWQn78bs(beamRebarSpreadsheetRow2.Main3Bot, BeamRebarType.BottomMain, 3);
		int Kgv36p32oNV;
		for (Kgv36p32oNV = 0; Kgv36p32oNV < Math.Min(l1d36FcAZHT, list_0.Count); Kgv36p32oNV++)
		{
			BeamRebarSpreadsheetRow beamRebarSpreadsheetRow4 = list_0[Kgv36p32oNV];
			FNpsW6xUP0o(beamRebarSpreadsheetRow4.AddL1LeftTop, BeamRebarType.TopAdd, 1, bool_4: true);
			FNpsW6xUP0o(beamRebarSpreadsheetRow4.AddL1RightTop, BeamRebarType.TopAdd, 1, bool_4: false);
			FNpsW6xUP0o(beamRebarSpreadsheetRow4.AddL2LeftTop, BeamRebarType.TopAdd, 2, bool_4: true);
			FNpsW6xUP0o(beamRebarSpreadsheetRow4.AddL2RightTop, BeamRebarType.TopAdd, 2, bool_4: false);
			FNpsW6xUP0o(beamRebarSpreadsheetRow4.AddL3LeftTop, BeamRebarType.TopAdd, 3, bool_4: true);
			FNpsW6xUP0o(beamRebarSpreadsheetRow4.AddL3RightTop, BeamRebarType.TopAdd, 3, bool_4: false);
			FNpsW6xUP0o(beamRebarSpreadsheetRow4.AddL1MidBot, BeamRebarType.BottomAdd, 1, bool_4: false);
			FNpsW6xUP0o(beamRebarSpreadsheetRow4.AddL2MidBot, BeamRebarType.BottomAdd, 2, bool_4: false);
			FNpsW6xUP0o(beamRebarSpreadsheetRow4.AddL3MidBot, BeamRebarType.BottomAdd, 3, bool_4: false);
			if (NfEsW9yDORH(beamRebarSpreadsheetRow4.StirrupLeft, beamRebarSpreadsheetRow4.StirrupMiddle, out var string_, out var double_4, out var double_5, out var int_))
			{
				jwm36Afv7t4.Add(new RebarSetModel
				{
					Type = BeamRebarType.Stirrup,
					StartSupportIndex = Kgv36p32oNV,
					EndSupportIndex = Kgv36p32oNV + 1,
					Diameter = string_,
					SpacingSupport = double_4,
					SpacingCenter = double_5,
					Quantity = int_,
					StirrupDist = StirrupDistributionType.Files3Zone
				});
			}
		}
		List<RebarSetModel> list2 = new List<RebarSetModel>();
		foreach (RebarSetModel Ldu36zeb5QN in jwm36Afv7t4)
		{
			if (Ldu36zeb5QN.Type == BeamRebarType.TopAdd)
			{
				RebarSetModel rebarSetModel = list2.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.StartSupportIndex == Ldu36zeb5QN.StartSupportIndex && x.LayerIndex == Ldu36zeb5QN.LayerIndex);
				if (rebarSetModel != null)
				{
					if (Ldu36zeb5QN.Quantity > rebarSetModel.Quantity)
					{
						rebarSetModel.Quantity = Ldu36zeb5QN.Quantity;
					}
					continue;
				}
			}
			list2.Add(Ldu36zeb5QN);
		}
		ObservableCollection<RebarSetModel> observableCollection = new ObservableCollection<RebarSetModel>();
		foreach (RebarSetModel mch3rsxWSHs in list2)
		{
			RebarSetModel rebarSetModel2 = beamGroupModel_0.RebarSets?.FirstOrDefault((RebarSetModel x) => x.Type == mch3rsxWSHs.Type && x.StartSupportIndex == mch3rsxWSHs.StartSupportIndex && x.EndSupportIndex == mch3rsxWSHs.EndSupportIndex && x.LayerIndex == mch3rsxWSHs.LayerIndex);
			if (rebarSetModel2 == null)
			{
				RebarSetModel rebarSetModel3 = beamGroupModel_0.RebarSets?.FirstOrDefault((RebarSetModel x) => x.Type == mch3rsxWSHs.Type);
				if (rebarSetModel3 != null)
				{
					if (mch3rsxWSHs.Type != BeamRebarType.TopMain && mch3rsxWSHs.Type != BeamRebarType.BottomMain)
					{
						mch3rsxWSHs.AnchorLeft = rebarSetModel3.AnchorLeft;
						mch3rsxWSHs.AnchorRight = rebarSetModel3.AnchorRight;
					}
					mch3rsxWSHs.SelectedHookStart = rebarSetModel3.SelectedHookStart;
					mch3rsxWSHs.SelectedHookEnd = rebarSetModel3.SelectedHookEnd;
					mch3rsxWSHs.SelectedShape = rebarSetModel3.SelectedShape;
				}
				observableCollection.Add(mch3rsxWSHs);
			}
			else
			{
				rebarSetModel2.Quantity = mch3rsxWSHs.Quantity;
				rebarSetModel2.Diameter = mch3rsxWSHs.Diameter;
				if (mch3rsxWSHs.Type == BeamRebarType.TopMain || mch3rsxWSHs.Type == BeamRebarType.BottomMain)
				{
					rebarSetModel2.AnchorLeft = mch3rsxWSHs.AnchorLeft;
					rebarSetModel2.AnchorRight = mch3rsxWSHs.AnchorRight;
				}
				else if (mch3rsxWSHs.Type == BeamRebarType.Stirrup)
				{
					rebarSetModel2.SpacingSupport = mch3rsxWSHs.SpacingSupport;
					rebarSetModel2.SpacingCenter = mch3rsxWSHs.SpacingCenter;
				}
				observableCollection.Add(rebarSetModel2);
			}
		}
		if (!kx1sWMFSZNn(beamRebarSpreadsheetRow2.SideBarDisplay, out var int_2, out var string_2))
		{
			if (beamGroupModel_0.RebarSets != null)
			{
				foreach (RebarSetModel item in beamGroupModel_0.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar))
				{
					observableCollection.Add(item);
				}
			}
		}
		else
		{
			RebarSetModel rebarSetModel4 = beamGroupModel_0.RebarSets?.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.SideBar);
			if (rebarSetModel4 == null)
			{
				observableCollection.Add(new RebarSetModel
				{
					Type = BeamRebarType.SideBar,
					StartSupportIndex = 0,
					EndSupportIndex = l1d36FcAZHT,
					LayerIndex = 1,
					Quantity = int_2,
					Diameter = string_2
				});
			}
			else
			{
				rebarSetModel4.Quantity = int_2;
				rebarSetModel4.Diameter = string_2;
				observableCollection.Add(rebarSetModel4);
			}
			if (jIFsWrfwq72 != null && beamGroupModel_0 == jIFsWrfwq72.SelectedGroup)
			{
				jIFsWrfwq72.SideBarLayers = Math.Max(1, int_2 / 2);
				int sideBarDiameter = GAJsWN1s2M2(string_2, 12);
				jIFsWrfwq72.SideBarDiameter = sideBarDiameter;
			}
		}
		beamGroupModel_0.RebarSets = observableCollection;
		void FNpsW6xUP0o(string string_3, BeamRebarType beamRebarType_0, int layerIndex, bool bool_4)
		{
			if (kx1sWMFSZNn(string_3, out var int_3, out var string_4))
			{
				int num;
				if (beamRebarType_0 != BeamRebarType.TopAdd)
				{
					num = Kgv36p32oNV;
				}
				else
				{
					num = (bool_4 ? Kgv36p32oNV : (Kgv36p32oNV + 1));
				}
				jwm36Afv7t4.Add(new RebarSetModel
				{
					Type = beamRebarType_0,
					StartSupportIndex = num,
					EndSupportIndex = num,
					LayerIndex = layerIndex,
					Quantity = int_3,
					Diameter = string_4
				});
			}
		}
		void aVisWQn78bs(string string_3, BeamRebarType beamRebarType_0, int layerIndex)
		{
			if (kx1sWMFSZNn(string_3, out var int_3, out var string_4))
			{
				jwm36Afv7t4.Add(new RebarSetModel
				{
					Type = beamRebarType_0,
					StartSupportIndex = 0,
					EndSupportIndex = l1d36FcAZHT,
					LayerIndex = layerIndex,
					Quantity = int_3,
					Diameter = string_4,
					AnchorLeft = gjx36YiGbCv,
					AnchorRight = OVv36dWGGmQ
				});
			}
		}
	}

	private void ncYsWsP0rKV(BeamConfigRepository.BeamConfigData beamConfigData_0, List<BeamRebarSpreadsheetRow> list_0)
	{
		if (beamConfigData_0 == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		BeamGroupModel beamGroupModel = new BeamGroupModel
		{
			Name = beamConfigData_0.BeamMark,
			LevelName = beamConfigData_0.LevelName,
			BeamWidth = beamConfigData_0.BeamWidth,
			BeamHeight = beamConfigData_0.BeamHeight,
			Cover = beamConfigData_0.Cover,
			RebarSets = new ObservableCollection<RebarSetModel>(beamConfigData_0.RebarSets ?? new List<RebarSetModel>()),
			StructuralStirrupList = new ObservableCollection<BeamStructuralStirrupModel>(beamConfigData_0.StructuralStirrups ?? new List<BeamStructuralStirrupModel>())
		};
		if (beamConfigData_0.Spans != null)
		{
			foreach (BeamConfigRepository.SpanConfigData span in beamConfigData_0.Spans)
			{
				beamGroupModel.Spans.Add(new BeamSpanModel
				{
					Index = span.Index,
					Width = span.Width,
					Height = span.Height,
					Length = span.Length
				});
			}
		}
		UrssWn8KQUf(beamGroupModel, list_0);
		beamConfigData_0.Cover = beamGroupModel.Cover;
		beamConfigData_0.BeamWidth = beamGroupModel.BeamWidth;
		beamConfigData_0.BeamHeight = beamGroupModel.BeamHeight;
		beamConfigData_0.RebarSets = beamGroupModel.RebarSets.ToList();
		if (beamConfigData_0.Spans != null)
		{
			for (int i = 0; i < Math.Min(beamConfigData_0.Spans.Count, beamGroupModel.Spans.Count); i++)
			{
				beamConfigData_0.Spans[i].Width = beamGroupModel.Spans[i].Width;
				beamConfigData_0.Spans[i].Height = beamGroupModel.Spans[i].Height;
			}
		}
	}

	private static RebarSetModel yHdsWHLQhUi(IList<RebarSetModel> ilist_0, int int_1, int int_2, bool bool_4)
	{
		if (ilist_0 != null)
		{
			int F2k3rLJ1Ef2 = ((!bool_4) ? (int_2 + 1) : int_2);
			return ilist_0.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == int_1 && x.StartSupportIndex == F2k3rLJ1Ef2);
		}
		return null;
	}

	private static RebarSetModel gZWsWU5EsKN(IList<RebarSetModel> ilist_0, int int_1, int int_2)
	{
		return ilist_0?.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomAdd && x.LayerIndex == int_1 && x.StartSupportIndex == int_2);
	}

	private static string NlPsWL9HsR1(RebarSetModel rebarSetModel_0)
	{
		if (rebarSetModel_0 == null || rebarSetModel_0.Quantity <= 0 || string.IsNullOrWhiteSpace(rebarSetModel_0.Diameter))
		{
			return "-";
		}
		string text = rebarSetModel_0.Diameter.Trim();
		if (!text.StartsWith("D", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("d", StringComparison.OrdinalIgnoreCase))
		{
			text = "D" + text;
		}
		return $"{rebarSetModel_0.Quantity}{text.ToUpperInvariant()}";
	}

	private static string YC0sWCs4r45(BeamDetailSupportType beamDetailSupportType_0, double double_0)
	{
		string text = "C";
		switch (beamDetailSupportType_0)
		{
		case BeamDetailSupportType.Foundation:
			text = "M";
			goto default;
		default:
			if (!(double_0 <= 1.0))
			{
				return $"{text}{Math.Round(double_0):0}";
			}
			return text;
		case BeamDetailSupportType.Cantilever:
			return "Console";
		case BeamDetailSupportType.Beam:
			text = "D";
			goto default;
		case BeamDetailSupportType.Wall:
			text = "V";
			goto default;
		}
	}

	private static string rFrsWiEZ7hF(List<SecondaryBeamInfo> list_0, List<BeamSectionChangePoint> list_1, double double_0, double double_1)
	{
		List<string> list = new List<string>();
		if (list_0 != null && list_0.Count > 0)
		{
			foreach (SecondaryBeamInfo item in list_0)
			{
				if (item != null)
				{
					double num = ((item.CenterParam >= 500.0) ? item.CenterParam : (item.CenterParam * 304.8));
					if (num >= double_0 - 100.0 && num <= double_1 + 100.0)
					{
						list.Add($"{Math.Round(item.Width):0}x{Math.Round(item.Height):0}");
					}
				}
			}
		}
		if (list.Count == 0 && list_1 != null && list_1.Count > 0)
		{
			foreach (BeamSectionChangePoint item2 in list_1)
			{
				if (item2 != null && item2.SupportWidth > 1.0)
				{
					list.Add($"Gối ảo {Math.Round(item2.SupportWidth):0}");
				}
			}
		}
		if (list.Count != 0)
		{
			return $"{list.Count}DP ({list[0]})";
		}
		return "-";
	}

	private static string V76sWeWuuiL(BeamStructuralStirrupModel beamStructuralStirrupModel_0)
	{
		if (beamStructuralStirrupModel_0 != null)
		{
			List<string> list = new List<string>();
			if (beamStructuralStirrupModel_0.VerticalClosedRanges != null && beamStructuralStirrupModel_0.VerticalClosedRanges.Count > 0)
			{
				list.Add("Kín [" + string.Join(",", beamStructuralStirrupModel_0.VerticalClosedRanges.Select((Tuple<int, int> r) => $"{r.Item1 + 1}-{r.Item2 + 1}")) + "]");
			}
			if (beamStructuralStirrupModel_0.VerticalIndicesList != null && beamStructuralStirrupModel_0.VerticalIndicesList.Count > 0)
			{
				list.Add("Đai C [" + string.Join(",", beamStructuralStirrupModel_0.VerticalIndicesList.Select((int i) => (i + 1).ToString())) + "]");
			}
			if (beamStructuralStirrupModel_0.DefinedPairs != null && beamStructuralStirrupModel_0.DefinedPairs.Count > 0)
			{
				list.Add("Kẹp [" + string.Join(",", beamStructuralStirrupModel_0.DefinedPairs.Select((Tuple<int, int> p) => $"{p.Item1}-{p.Item2}")) + "]");
			}
			if (list.Count > 0)
			{
				return string.Join("; ", list);
			}
			return "-";
		}
		return "-";
	}

	private static string ivGsWls2C6R(object object_2, BeamConfigRepository.BeamConfigData beamConfigData_0, IList<RebarSetModel> ilist_0)
	{
		RebarSetModel rebarSetModel = ilist_0?.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.SideBar);
		if (rebarSetModel == null || rebarSetModel.Quantity <= 0)
		{
			if (beamConfigData_0 != null && beamConfigData_0.SideBarLayers > 0 && beamConfigData_0.SideBarDiameter > 0)
			{
				return $"{beamConfigData_0.SideBarLayers * 2}D{beamConfigData_0.SideBarDiameter} (C:{(beamConfigData_0.SideBarTieDiameter ?? "d8").ToLowerInvariant()}a{Math.Round((beamConfigData_0.SideBarTieSpacing <= 0.0) ? 300.0 : beamConfigData_0.SideBarTieSpacing):0})";
			}
			return "-";
		}
		string value = ((beamConfigData_0 != null && !(beamConfigData_0.SideBarTieSpacing <= 0.0)) ? $" (C:{(beamConfigData_0.SideBarTieDiameter ?? "d8").ToLowerInvariant()}a{Math.Round(beamConfigData_0.SideBarTieSpacing):0})" : "");
		return $"{rebarSetModel.Quantity}{rebarSetModel.Diameter}{value}";
	}

	private static bool kx1sWMFSZNn(string string_14, out int int_1, out string string_15)
	{
		int_1 = 0;
		string_15 = "";
		if (!string.IsNullOrWhiteSpace(string_14) && !(string_14.Trim() == "-"))
		{
			Match match = Regex.Match(string_14, "(?i)(\\d+)\\s*([dDøØ]\\d+)");
			if (!match.Success)
			{
				return false;
			}
			int_1 = int.Parse(match.Groups[1].Value);
			string_15 = "D" + Regex.Replace(match.Groups[2].Value, "[^\\d]", "");
			return int_1 > 0;
		}
		return false;
	}

	private static bool NfEsW9yDORH(object object_2, object object_3, out string string_14, out double double_0, out double double_1, out int int_1)
	{
		string_14 = "D8";
		double_0 = 100.0;
		double_1 = 200.0;
		int_1 = 2;
		Match match = Regex.Match((string)(object_2 ?? ""), "(?i)([dD]\\d+)\\s*a\\s*(\\d+)(?:\\((\\d+)s\\))?");
		Match match2 = Regex.Match((string)(object_3 ?? ""), "(?i)([dD]\\d+)\\s*a\\s*(\\d+)(?:\\((\\d+)s\\))?");
		if (match.Success || match2.Success)
		{
			Match match3 = (match.Success ? match : match2);
			string_14 = match3.Groups[1].Value.ToUpperInvariant();
			double_0 = ((!match.Success) ? double.Parse(match2.Groups[2].Value) : double.Parse(match.Groups[2].Value));
			double_1 = (match2.Success ? double.Parse(match2.Groups[2].Value) : double_0);
			if (match3.Groups[3].Success)
			{
				int.TryParse(match3.Groups[3].Value, out int_1);
				if (int_1 <= 0)
				{
					int_1 = 2;
				}
			}
			return true;
		}
		return false;
	}

	private static bool A7gsWxIOZnZ(string string_14, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = 0.0;
		if (string.IsNullOrWhiteSpace(string_14))
		{
			return false;
		}
		Match match = Regex.Match(string_14, "(\\d+(?:\\.\\d+)?)\\s*[xX×*]\\s*(\\d+(?:\\.\\d+)?)");
		if (!match.Success)
		{
			return false;
		}
		if (!double.TryParse(match.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_0))
		{
			return false;
		}
		return double.TryParse(match.Groups[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double_1);
	}

	private static bool YAHsWm1BLk2(string string_14, out double double_0)
	{
		double_0 = 0.0;
		List<double> list = OLPsWjTukYu(string_14);
		if (list.Count != 0)
		{
			double_0 = list[0];
			return true;
		}
		return false;
	}

	private static List<double> OLPsWjTukYu(string string_14)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(string_14))
		{
			foreach (Match item in Regex.Matches(string_14, "\\d+(?:\\.\\d+)?"))
			{
				if (double.TryParse(item.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
				{
					list.Add(result);
				}
			}
			return list;
		}
		return list;
	}

	private static int GAJsWN1s2M2(string string_14, int int_1)
	{
		if (string.IsNullOrWhiteSpace(string_14))
		{
			return int_1;
		}
		Match match = Regex.Match(string_14, "\\d+");
		if (match.Success && int.TryParse(match.Value, out var result))
		{
			return result;
		}
		return int_1;
	}

	private static string gyQsWcJWdD2(string string_14)
	{
		if (string.IsNullOrWhiteSpace(string_14) || string_14.Trim() == "-")
		{
			return "";
		}
		return string_14.Trim();
	}

	private void xLssWTwPLWo()
	{
		string hqAsW1RYOUb = HqAsW1RYOUb;
		LevelOptions.Clear();
		LevelOptions.Add("Tất cả tầng");
		foreach (string item in (from l in (from r in AllRows
				select r.LevelName into l
				where !string.IsNullOrWhiteSpace(l)
				select l).Distinct(StringComparer.OrdinalIgnoreCase)
			orderby l
			select l).ToList())
		{
			LevelOptions.Add(item);
		}
		HqAsW1RYOUb = (LevelOptions.Contains(hqAsW1RYOUb) ? hqAsW1RYOUb : "Tất cả tầng");
		OnPropertyChanged("SelectedLevelFilter");
	}

	private void TiwsW3SVf6C()
	{
		List<BeamRebarSpreadsheetRow> list = ((RowsView != null) ? ((IEnumerable)RowsView).Cast<BeamRebarSpreadsheetRow>().ToList() : AllRows.ToList());
		int value = list.Select((BeamRebarSpreadsheetRow r) => r.GroupOrderIndex).Distinct().Count();
		KpiSummaryText = $"{value} Nhóm dầm | {list.Count} Nhịp";
	}

	private void owgsWZFFfvK()
	{
		ModifiedBadgeText = $"Đã sửa: {rb6sW0Arh95} ô";
	}

	static BeamRebarSpreadsheetViewModel()
	{
		aGFsW2TVMCC = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Cover", "Main1Top", "Main1Bot", "Main2Top", "Main2Bot", "Main3Top", "Main3Bot", "AnchorLeftRight", "SideBarDisplay" };
	}

	[CompilerGenerated]
	private void piosWP3kVtl(object object_2)
	{
		DgVsSFR08Ew();
	}

	[CompilerGenerated]
	private void cAgsWRyxKYr(object object_2)
	{
		mBFsS4SkXS1();
	}

	[CompilerGenerated]
	private void kS1sWJnKVlJ(object object_2)
	{
		irDsSYa12SH();
	}

	[CompilerGenerated]
	private void P7JsWDKRqwC(object object_2)
	{
		ubEsSd3lCoy();
	}

	[CompilerGenerated]
	private void IV3sWbZIHZF(object object_2)
	{
		qbQsStu3Jwc();
	}

	[CompilerGenerated]
	private void SUxsWvJrT2H(object object_2)
	{
		FGRsSpgG1ga();
	}

	[CompilerGenerated]
	private void N7jsWBhXDVO(object object_2)
	{
		mBFsS4SkXS1();
	}

	[CompilerGenerated]
	private void tvFsWGEughW(object object_2)
	{
		ExecuteSaveToDbOnly();
	}

	[CompilerGenerated]
	private void IInsWh9KrnL(object object_2)
	{
		LWZsSzgjW42();
	}

	[CompilerGenerated]
	internal static string ayfsWwCtQpr(string string_14)
	{
		if (string.IsNullOrWhiteSpace(string_14))
		{
			return "";
		}
		string text = string_14.Trim();
		int num = text.LastIndexOf('.');
		if (num > 0 && int.TryParse(text.Substring(num + 1), out var _))
		{
			text = text.Substring(0, num);
		}
		return text.Replace(" ", "");
	}

	internal static bool oLXLbOw9QrESsAtyOp3B()
	{
		return NobLZ9w9wt7YyHMAPsFM == null;
	}
}

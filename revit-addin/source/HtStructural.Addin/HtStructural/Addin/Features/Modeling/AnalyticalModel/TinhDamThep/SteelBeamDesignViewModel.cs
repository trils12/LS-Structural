using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public sealed class SteelBeamDesignViewModel : INotifyPropertyChanged
{
	private readonly ExternalEvent dHgxdb3a9ZA;

	private SteelBeamItem SdWxdvqCZyH;

	private string hsMxdBoxymt = "Chọn dầm Structural Framing trong Revit rồi bấm Lấy lựa chọn Revit.";

	private bool Rr3xdG2GQxj;

	[CompilerGenerated]
	private readonly ObservableCollection<SteelBeamComboItem> y0Qxdh9GoeN = new ObservableCollection<SteelBeamComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<SteelBeamItem> bj7xdwnEyBg;

	[CompilerGenerated]
	private readonly ICommand sFTxdQtZtAx;

	[CompilerGenerated]
	private readonly ICommand Hnsxd6b9MYc;

	[CompilerGenerated]
	private readonly ICommand XWoxdrnyMD5;

	[CompilerGenerated]
	private readonly ICommand nRBxdXfc45g;

	[CompilerGenerated]
	private readonly ICommand iimxd08yVAE;

	[CompilerGenerated]
	private readonly ICommand Y1Pxd2MP65c;

	[CompilerGenerated]
	private readonly ICommand jg4xdfcvkUf;

	[CompilerGenerated]
	private readonly ICommand anPxdIoQT4o;

	[CompilerGenerated]
	private readonly ICommand vEtxdy0wW1u;

	[CompilerGenerated]
	private readonly ICommand OJ8xdSD8Hvh;

	[CompilerGenerated]
	private readonly ICommand iaCxdWnNH2h;

	private static object FyosfA6ZpfvZQI8EtWp3;

	public ObservableCollection<SteelBeamComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return y0Qxdh9GoeN;
		}
	}

	public string SelectedCombosSummary => $"Đã chọn: {Enumerable.Count(AvailableCombosList, (SteelBeamComboItem c) => c.IsSelected)}/{AvailableCombosList.Count} tổ hợp";

	public ObservableCollection<SteelBeamItem> Items
	{
		[CompilerGenerated]
		get
		{
			return bj7xdwnEyBg;
		}
	}

	public List<SteelBeamMaterialPreset> MaterialPresets => SteelBeamPresetCatalog.Materials;

	public List<SteelBeamSectionPreset> SectionPresets => SteelBeamPresetCatalog.Sections;

	public SteelBeamMaterialPreset SelectedMaterialPreset
	{
		get
		{
			if (SelectedItem?.Input != null)
			{
				return SteelBeamPresetCatalog.Materials.Find((SteelBeamMaterialPreset steelBeamMaterialPreset_0) => steelBeamMaterialPreset_0.Name == SelectedItem.Input.MaterialPresetName) ?? SteelBeamPresetCatalog.Materials[0];
			}
			return null;
		}
		set
		{
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.MaterialPresetName = value.Name;
				if (!value.Name.StartsWith("--"))
				{
					SelectedItem.Input.FyMpa = value.FyMpa;
					SelectedItem.Input.ElasticModulusMpa = value.ElasticModulusMpa;
					SelectedItem.Input.GammaM = value.GammaM;
					SelectedItem.Input.GammaC = value.GammaC;
				}
				WEtxdUdVsGT("SelectedMaterialPreset");
			}
		}
	}

	public SteelBeamSectionPreset SelectedSectionPreset
	{
		get
		{
			if (SelectedItem?.Input != null)
			{
				return SteelBeamPresetCatalog.Sections.Find((SteelBeamSectionPreset steelBeamSectionPreset_0) => steelBeamSectionPreset_0.Name == SelectedItem.Input.SectionPresetName) ?? SteelBeamPresetCatalog.Sections[0];
			}
			return null;
		}
		set
		{
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.SectionPresetName = value.Name;
				if (!value.Name.StartsWith("--"))
				{
					SelectedItem.Input.HeightMm = value.HeightMm;
					SelectedItem.Input.FlangeWidthMm = value.FlangeWidthMm;
					SelectedItem.Input.WebThicknessMm = value.WebThicknessMm;
					SelectedItem.Input.FlangeThicknessMm = value.FlangeThicknessMm;
					SelectedItem.Input.SectionKind = value.SectionKind;
				}
				WEtxdUdVsGT("SelectedSectionPreset");
			}
		}
	}

	public SteelBeamItem SelectedItem
	{
		get
		{
			return SdWxdvqCZyH;
		}
		set
		{
			if (SdWxdvqCZyH == value)
			{
				return;
			}
			if (SdWxdvqCZyH?.Input != null)
			{
				SdWxdvqCZyH.Input.PropertyChanged -= dtvxdn6rg7Y;
			}
			SdWxdvqCZyH = value;
			if (SdWxdvqCZyH?.Input != null)
			{
				SdWxdvqCZyH.Input.PropertyChanged += dtvxdn6rg7Y;
				if (SdWxdvqCZyH.Result == null)
				{
					kwyxYtq3KsL();
				}
			}
			WEtxdUdVsGT("SelectedItem");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public string StatusText
	{
		get
		{
			return hsMxdBoxymt;
		}
		private set
		{
			hsMxdBoxymt = value;
			WEtxdUdVsGT("StatusText");
		}
	}

	public bool HasError
	{
		get
		{
			return Rr3xdG2GQxj;
		}
		private set
		{
			Rr3xdG2GQxj = value;
			WEtxdUdVsGT("HasError");
		}
	}

	public ICommand RefreshSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return sFTxdQtZtAx;
		}
	}

	public ICommand ImportFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return Hnsxd6b9MYc;
		}
	}

	public ICommand CalculateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return XWoxdrnyMD5;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return nRBxdXfc45g;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return iimxd08yVAE;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return Y1Pxd2MP65c;
		}
	}

	public ICommand AddManualCommand
	{
		[CompilerGenerated]
		get
		{
			return jg4xdfcvkUf;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return anPxdIoQT4o;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return vEtxdy0wW1u;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return OJ8xdSD8Hvh;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return iaCxdWnNH2h;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelBeamDesignViewModel(UIDocument uidocument_0)
	{
		bj7xdwnEyBg = new ObservableCollection<SteelBeamItem>();
		SteelBeamDesignExternalEventHandler handler = new SteelBeamDesignExternalEventHandler(this);
		dHgxdb3a9ZA = ExternalEvent.Create(handler);
		sFTxdQtZtAx = new RelayCommand((object object_1) =>
		{
			BQixYdq0mwN();
		});
		Hnsxd6b9MYc = new RelayCommand((object object_1) =>
		{
			Ux2xYFIDUOq();
		});
		XWoxdrnyMD5 = new RelayCommand((object object_1) =>
		{
			kwyxYtq3KsL();
		}, (object object_1) => SelectedItem != null);
		nRBxdXfc45g = new RelayCommand((object object_1) =>
		{
			MDSxYzn8HTo();
		}, (object object_1) => Items.Count > 0);
		iimxd08yVAE = new RelayCommand((object object_1) =>
		{
			TvLxdVAuh51();
		}, (object object_1) => SelectedItem?.Result != null);
		Y1Pxd2MP65c = new RelayCommand((object object_1) =>
		{
			l4Yxds8IDjp();
		}, (object object_1) => SelectedItem?.Result != null);
		jg4xdfcvkUf = new RelayCommand((object object_1) =>
		{
			eBTxYppZ3Vr();
		});
		anPxdIoQT4o = new RelayCommand((object object_1) =>
		{
			pVoxYkRqt3w();
		});
		vEtxdy0wW1u = new RelayCommand((object object_1) =>
		{
			foreach (SteelBeamComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
			WEtxdUdVsGT("SelectedCombosSummary");
		});
		OJ8xdSD8Hvh = new RelayCommand((object object_1) =>
		{
			foreach (SteelBeamComboItem availableCombos2 in AvailableCombosList)
			{
				availableCombos2.IsSelected = false;
			}
			WEtxdUdVsGT("SelectedCombosSummary");
		});
		iaCxdWnNH2h = new RelayCommand((object object_1) =>
		{
			foreach (SteelBeamComboItem availableCombos3 in AvailableCombosList)
			{
				availableCombos3.IsSelected = availableCombos3.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			WEtxdUdVsGT("SelectedCombosSummary");
		});
		string[] array = new string[4] { "ULS_01", "ULS_02", "ULS_03", "SLS_01" };
		foreach (string text in array)
		{
			SteelBeamComboItem steelBeamComboItem = new SteelBeamComboItem
			{
				Name = text,
				IsSelected = text.StartsWith("ULS")
			};
			steelBeamComboItem.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				WEtxdUdVsGT("SelectedCombosSummary");
			};
			AvailableCombosList.Add(steelBeamComboItem);
		}
		WEtxdUdVsGT("SelectedCombosSummary");
		zH4xYAC2njT(uidocument_0);
		if (Items.Count == 0)
		{
			eBTxYppZ3Vr();
		}
		kwyxYtq3KsL();
		try
		{
			pVoxYkRqt3w();
		}
		catch
		{
		}
	}

	public void pVoxYkRqt3w()
	{
		List<string> list = SteelBeamEtabsReader.l9yxdY6yKuV(out var string_);
		if (list.Count <= 0)
		{
			aHoxYYiJ13D(string_, bool_1: true);
			return;
		}
		AvailableCombosList.Clear();
		foreach (string item in list)
		{
			bool isSelected = item.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
			SteelBeamComboItem steelBeamComboItem = new SteelBeamComboItem
			{
				Name = item,
				IsSelected = isSelected
			};
			steelBeamComboItem.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				WEtxdUdVsGT("SelectedCombosSummary");
			};
			AvailableCombosList.Add(steelBeamComboItem);
		}
		if (!AvailableCombosList.Any((SteelBeamComboItem c) => c.IsSelected))
		{
			foreach (SteelBeamComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
		}
		WEtxdUdVsGT("SelectedCombosSummary");
		aHoxYYiJ13D(string_, bool_1: false);
	}

	public void zH4xYAC2njT(UIDocument uidocument_0)
	{
		List<SteelBeamInput> list = SteelBeamRevitReader.BT0xdaKyhKx(uidocument_0);
		if (list.Count == 0)
		{
			aHoxYYiJ13D("Lựa chọn hiện tại không có dầm I/H đọc được đủ h, bf, tw, tf.", bool_1: true);
			return;
		}
		Items.Clear();
		foreach (SteelBeamInput item in list)
		{
			Items.Add(new SteelBeamItem(item));
		}
		SelectedItem = Items[0];
		aHoxYYiJ13D($"Đã đọc {Items.Count} dầm từ lựa chọn Revit.", bool_1: false);
	}

	public void Ux2xYFIDUOq()
	{
		try
		{
			List<SteelBeamItem> list = SteelBeamEtabsReader.SXLxdpqFags((from c in AvailableCombosList
				where c.IsSelected
				select c.Name).ToList(), out var string_);
			if (list.Count > 0)
			{
				Items.Clear();
				foreach (SteelBeamItem item in list)
				{
					Items.Add(item);
				}
				SelectedItem = Items[0];
				MDSxYzn8HTo();
				aHoxYYiJ13D(string_, bool_1: false);
			}
			else
			{
				aHoxYYiJ13D(string_, bool_1: true);
			}
		}
		catch (Exception ex)
		{
			aHoxYYiJ13D("Lỗi kết nối ETABS: " + ex.Message, bool_1: true);
		}
	}

	public void aHoxYYiJ13D(string string_0, bool bool_1)
	{
		StatusText = string_0;
		HasError = bool_1;
	}

	private void BQixYdq0mwN()
	{
		if (dHgxdb3a9ZA.Raise() == ExternalEventRequest.Denied)
		{
			aHoxYYiJ13D("Revit đang bận; hãy thử lại sau khi hoàn tất lệnh hiện tại.", bool_1: true);
		}
	}

	private void eBTxYppZ3Vr()
	{
		SteelBeamItem steelBeamItem = new SteelBeamItem(new SteelBeamInput
		{
			BeamName = "Dầm I hàn 500x200x8x12 (nhập tay)",
			AvailableCombos = { "ULS_01", "ULS_02", "ULS_03" },
			ComboName = "ULS_01"
		});
		Items.Add(steelBeamItem);
		SelectedItem = steelBeamItem;
		aHoxYYiJ13D("Đã tạo một dầm nhập tay.", bool_1: false);
	}

	private void kwyxYtq3KsL()
	{
		if (SelectedItem != null)
		{
			try
			{
				SelectedItem.Result = SteelBeamCalculator.Calculate(SelectedItem.Input);
				aHoxYYiJ13D($"Đã kiểm toán {SelectedItem.Input.BeamName}: {SelectedItem.Result.OverallText}.", !SelectedItem.Result.IsComplete);
			}
			catch (Exception ex)
			{
				SelectedItem.Result = null;
				aHoxYYiJ13D("Dữ liệu không hợp lệ: " + ex.Message, bool_1: true);
			}
			CommandManager.InvalidateRequerySuggested();
		}
	}

	private void MDSxYzn8HTo()
	{
		int num = 0;
		int num2 = 0;
		foreach (SteelBeamItem item in Items)
		{
			try
			{
				item.Result = SteelBeamCalculator.Calculate(item.Input);
				num++;
			}
			catch
			{
				item.Result = null;
				num2++;
			}
		}
		aHoxYYiJ13D($"Đã kiểm toán {num}/{Items.Count} dầm" + ((num2 > 0) ? $"; {num2} dầm có dữ liệu không hợp lệ." : "."), num2 > 0);
		CommandManager.InvalidateRequerySuggested();
	}

	private void TvLxdVAuh51()
	{
		if (SelectedItem?.Result != null)
		{
			try
			{
				SteelBeamReportExporter.IWRxduBRMkS(SelectedItem);
				aHoxYYiJ13D("Đã xuất và mở thuyết minh HTML thành công!", bool_1: false);
			}
			catch (Exception ex)
			{
				aHoxYYiJ13D("Lỗi khi xuất báo cáo: " + ex.Message, bool_1: true);
			}
		}
	}

	private void dtvxdn6rg7Y(object sender, PropertyChangedEventArgs e)
	{
		kwyxYtq3KsL();
	}

	private void l4Yxds8IDjp()
	{
		if (SelectedItem?.Result != null)
		{
			try
			{
				Clipboard.SetText(SelectedItem.Result.FullExplanationText ?? string.Empty);
				aHoxYYiJ13D("Đã sao chép nội dung thuyết minh vào Clipboard.", bool_1: false);
			}
			catch (Exception ex)
			{
				aHoxYYiJ13D("Không thể sao chép vào Clipboard: " + ex.Message, bool_1: true);
			}
		}
	}

	private static string f3XxdHDvfml(string string_0)
	{
		string text = string_0 ?? "DamThep";
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		if (text.Length > 80)
		{
			return text.Substring(0, 80);
		}
		return text;
	}

	private void WEtxdUdVsGT([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void KtixdLuowMl(object object_1)
	{
		BQixYdq0mwN();
	}

	[CompilerGenerated]
	private void OY1xdC54RXx(object object_1)
	{
		Ux2xYFIDUOq();
	}

	[CompilerGenerated]
	private void t6rxdi0XZZT(object object_1)
	{
		kwyxYtq3KsL();
	}

	[CompilerGenerated]
	private bool QymxdeU04o6(object object_1)
	{
		return SelectedItem != null;
	}

	[CompilerGenerated]
	private void CKhxdl7WKgX(object object_1)
	{
		MDSxYzn8HTo();
	}

	[CompilerGenerated]
	private bool WigxdMbmrLa(object object_1)
	{
		return Items.Count > 0;
	}

	[CompilerGenerated]
	private void KHDxd9J7p3y(object object_1)
	{
		TvLxdVAuh51();
	}

	[CompilerGenerated]
	private bool xB1xdxqMmXo(object object_1)
	{
		return SelectedItem?.Result != null;
	}

	[CompilerGenerated]
	private void R8ixdmJRYOO(object object_1)
	{
		l4Yxds8IDjp();
	}

	[CompilerGenerated]
	private bool tvExdj24juM(object object_1)
	{
		return SelectedItem?.Result != null;
	}

	[CompilerGenerated]
	private void LmxxdNfKpfT(object object_1)
	{
		eBTxYppZ3Vr();
	}

	[CompilerGenerated]
	private void YUNxdcKeGmM(object object_1)
	{
		pVoxYkRqt3w();
	}

	[CompilerGenerated]
	private void HG5xdTi766N(object object_1)
	{
		foreach (SteelBeamComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = true;
		}
		WEtxdUdVsGT("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void XF6xd3WqqrY(object object_1)
	{
		foreach (SteelBeamComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = false;
		}
		WEtxdUdVsGT("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void bvjxdZAd7Ff(object object_1)
	{
		foreach (SteelBeamComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = availableCombos.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		WEtxdUdVsGT("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void pMfxdPD8vXK(object? sender, PropertyChangedEventArgs e)
	{
		WEtxdUdVsGT("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private bool fgUxdR6LYYK(SteelBeamMaterialPreset steelBeamMaterialPreset_0)
	{
		return steelBeamMaterialPreset_0.Name == SelectedItem.Input.MaterialPresetName;
	}

	[CompilerGenerated]
	private bool sr1xdJZSFtR(SteelBeamSectionPreset steelBeamSectionPreset_0)
	{
		return steelBeamSectionPreset_0.Name == SelectedItem.Input.SectionPresetName;
	}

	[CompilerGenerated]
	private void ek3xdDshohp(object? sender, PropertyChangedEventArgs e)
	{
		WEtxdUdVsGT("SelectedCombosSummary");
	}

	internal static bool ll7Ydk6ZtEgIgnWagxNd()
	{
		return FyosfA6ZpfvZQI8EtWp3 == null;
	}
}

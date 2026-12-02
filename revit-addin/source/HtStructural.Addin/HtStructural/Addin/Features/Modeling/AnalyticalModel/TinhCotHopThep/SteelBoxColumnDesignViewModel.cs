using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;

public sealed class SteelBoxColumnDesignViewModel : INotifyPropertyChanged
{
	private readonly ExternalEvent xOc99maUsQl;

	private SteelBoxColumnItem zG199jgGeFA;

	private string aFv99Nb1Gbi = "Chọn cột hộp Structural Columns trong Revit rồi bấm Lấy lựa chọn Revit, hoặc bấm Lấy từ ETABS.";

	private bool REh99cw68Au;

	[CompilerGenerated]
	private readonly ObservableCollection<SteelBoxComboItem> ghm99TZcr6S = new ObservableCollection<SteelBoxComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<SteelBoxColumnItem> jwV993ESR3e;

	[CompilerGenerated]
	private readonly ICommand m0o99ZGw5if;

	[CompilerGenerated]
	private readonly ICommand G6Q99PeTe2B;

	[CompilerGenerated]
	private readonly ICommand NFx99Rt3nMu;

	[CompilerGenerated]
	private readonly ICommand FFd99JyFaPR;

	[CompilerGenerated]
	private readonly ICommand oDs99Dx5VRC;

	[CompilerGenerated]
	private readonly ICommand gIC99b1yKba;

	[CompilerGenerated]
	private readonly ICommand Mxh99vsWCVX;

	[CompilerGenerated]
	private readonly ICommand qXR99B4kJag;

	[CompilerGenerated]
	private readonly ICommand jlv99G1kNsE;

	[CompilerGenerated]
	private readonly ICommand M0T99htyHdD;

	[CompilerGenerated]
	private readonly ICommand LqN99wTDMAU;

	internal static object ejVZifQFhsZe0TKY11N7;

	public ObservableCollection<SteelBoxComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return ghm99TZcr6S;
		}
	}

	public string SelectedCombosSummary => $"Đã chọn: {Enumerable.Count(AvailableCombosList, (SteelBoxComboItem c) => c.IsSelected)}/{AvailableCombosList.Count} tổ hợp";

	public ObservableCollection<SteelBoxColumnItem> Items
	{
		[CompilerGenerated]
		get
		{
			return jwV993ESR3e;
		}
	}

	public List<SteelMaterialPreset> MaterialPresets => SteelBoxPresetCatalog.MaterialPresets;

	public List<BoxSectionPreset> SectionPresets => SteelBoxPresetCatalog.SectionPresets;

	public SteelMaterialPreset SelectedMaterialPreset
	{
		get
		{
			if (SelectedItem?.Input == null)
			{
				return null;
			}
			return SteelBoxPresetCatalog.MaterialPresets.Find((SteelMaterialPreset steelMaterialPreset_0) => steelMaterialPreset_0.Name == SelectedItem.Input.MaterialPresetName) ?? SteelBoxPresetCatalog.MaterialPresets[0];
		}
		set
		{
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.MaterialPresetName = value.Name;
				SelectedItem.Input.FyMpa = value.FyMpa;
				SelectedItem.Input.ElasticModulusMpa = value.ElasticModulusMpa;
				SelectedItem.Input.ShearModulusMpa = value.ShearModulusMpa;
				SelectedItem.Input.GammaM = value.GammaM;
				SelectedItem.Input.GammaC = value.GammaC;
				KxO9MAA3s0W("SelectedMaterialPreset");
			}
		}
	}

	public BoxSectionPreset SelectedSectionPreset
	{
		get
		{
			if (SelectedItem?.Input == null)
			{
				return null;
			}
			return SteelBoxPresetCatalog.SectionPresets.Find((BoxSectionPreset boxSectionPreset_0) => boxSectionPreset_0.Name == SelectedItem.Input.SectionPresetName) ?? SteelBoxPresetCatalog.SectionPresets[0];
		}
		set
		{
			if (value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.SectionPresetName = value.Name;
				SelectedItem.Input.HeightMm = value.HeightMm;
				SelectedItem.Input.WidthMm = value.WidthMm;
				SelectedItem.Input.WebThicknessMm = value.WebThicknessMm;
				SelectedItem.Input.FlangeThicknessMm = value.FlangeThicknessMm;
				KxO9MAA3s0W("SelectedSectionPreset");
			}
		}
	}

	public SteelBoxColumnItem SelectedItem
	{
		get
		{
			return zG199jgGeFA;
		}
		set
		{
			if (zG199jgGeFA == value)
			{
				return;
			}
			if (zG199jgGeFA?.Input != null)
			{
				zG199jgGeFA.Input.PropertyChanged -= no49MkVJvBw;
			}
			zG199jgGeFA = value;
			if (zG199jgGeFA?.Input != null)
			{
				zG199jgGeFA.Input.PropertyChanged += no49MkVJvBw;
				if (zG199jgGeFA.Result == null)
				{
					tkN9MaYwp22();
				}
			}
			KxO9MAA3s0W("SelectedItem");
			KxO9MAA3s0W("SelectedMaterialPreset");
			KxO9MAA3s0W("SelectedSectionPreset");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public string StatusText
	{
		get
		{
			return aFv99Nb1Gbi;
		}
		private set
		{
			if (!(aFv99Nb1Gbi == value))
			{
				aFv99Nb1Gbi = value;
				KxO9MAA3s0W("StatusText");
			}
		}
	}

	public bool HasError
	{
		get
		{
			return REh99cw68Au;
		}
		private set
		{
			if (REh99cw68Au != value)
			{
				REh99cw68Au = value;
				KxO9MAA3s0W("HasError");
			}
		}
	}

	public ICommand RefreshSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return m0o99ZGw5if;
		}
	}

	public ICommand ImportFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return G6Q99PeTe2B;
		}
	}

	public ICommand CalculateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return NFx99Rt3nMu;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return FFd99JyFaPR;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return oDs99Dx5VRC;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return gIC99b1yKba;
		}
	}

	public ICommand AddManualCommand
	{
		[CompilerGenerated]
		get
		{
			return Mxh99vsWCVX;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return qXR99B4kJag;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return jlv99G1kNsE;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return M0T99htyHdD;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return LqN99wTDMAU;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelBoxColumnDesignViewModel(UIDocument uidocument_0)
	{
		jwV993ESR3e = new ObservableCollection<SteelBoxColumnItem>();
		SteelBoxColumnDesignExternalEventHandler handler = new SteelBoxColumnDesignExternalEventHandler(this);
		xOc99maUsQl = ExternalEvent.Create(handler);
		m0o99ZGw5if = new RelayCommand((object object_1) =>
		{
			U419MOejKbj();
		});
		G6Q99PeTe2B = new RelayCommand((object object_1) =>
		{
			yFg9Mg6PCbA();
		});
		NFx99Rt3nMu = new RelayCommand((object object_1) =>
		{
			tkN9MaYwp22();
		}, (object object_1) => SelectedItem != null);
		FFd99JyFaPR = new RelayCommand((object object_1) =>
		{
			Tqt9MK40Mce();
		}, (object object_1) => Items.Count > 0);
		oDs99Dx5VRC = new RelayCommand((object object_1) =>
		{
			VXr9M4KRhjb();
		}, (object object_1) => SelectedItem?.Result != null);
		gIC99b1yKba = new RelayCommand((object object_1) =>
		{
			em79MowTM8v();
		}, (object object_1) => SelectedItem?.Result != null);
		Mxh99vsWCVX = new RelayCommand((object object_1) =>
		{
			yKD9MEsFFtO();
		});
		qXR99B4kJag = new RelayCommand((object object_1) =>
		{
			IEC9MqImDTO();
		});
		jlv99G1kNsE = new RelayCommand((object object_1) =>
		{
			foreach (SteelBoxComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
			KxO9MAA3s0W("SelectedCombosSummary");
		});
		M0T99htyHdD = new RelayCommand((object object_1) =>
		{
			foreach (SteelBoxComboItem availableCombos2 in AvailableCombosList)
			{
				availableCombos2.IsSelected = false;
			}
			KxO9MAA3s0W("SelectedCombosSummary");
		});
		LqN99wTDMAU = new RelayCommand((object object_1) =>
		{
			foreach (SteelBoxComboItem availableCombos3 in AvailableCombosList)
			{
				availableCombos3.IsSelected = availableCombos3.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			KxO9MAA3s0W("SelectedCombosSummary");
		});
		string[] array = new string[4] { "ULS_MAX", "ULS_MIN", "ULS_01", "ULS_02" };
		foreach (string text in array)
		{
			SteelBoxComboItem steelBoxComboItem2 = new SteelBoxComboItem
			{
				Name = text,
				IsSelected = text.StartsWith("ULS")
			};
			steelBoxComboItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				KxO9MAA3s0W("SelectedCombosSummary");
			};
			AvailableCombosList.Add(steelBoxComboItem2);
		}
		KxO9MAA3s0W("SelectedCombosSummary");
		omc9M7DTPvH(uidocument_0);
		if (Items.Count == 0)
		{
			yKD9MEsFFtO();
		}
		tkN9MaYwp22();
		try
		{
			IEC9MqImDTO();
		}
		catch
		{
		}
	}

	public void gwK9M1dXRiS(string string_1, bool bool_1 = false)
	{
		StatusText = string_1;
		HasError = bool_1;
	}

	public void omc9M7DTPvH(UIDocument uidocument_0)
	{
		List<SteelBoxColumnInput> list = SteelBoxColumnRevitReader.HNj997UbymB(uidocument_0);
		if (list == null || list.Count == 0)
		{
			return;
		}
		Items.Clear();
		foreach (SteelBoxColumnInput item2 in list)
		{
			SteelBoxColumnItem item = new SteelBoxColumnItem(item2);
			Items.Add(item);
		}
		SelectedItem = Items.FirstOrDefault();
		gwK9M1dXRiS($"Đã tải {Items.Count} cột thép hộp từ mô hình Revit.");
	}

	private void U419MOejKbj()
	{
		xOc99maUsQl.Raise();
	}

	private void IEC9MqImDTO()
	{
		List<string> list = SteelBoxColumnEtabsReader.ema99rEB3s8(out var string_);
		if (list != null && list.Count > 0)
		{
			AvailableCombosList.Clear();
			foreach (string item in list)
			{
				bool isSelected = item.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0 || item.IndexOf("TTGH1", StringComparison.OrdinalIgnoreCase) >= 0;
				SteelBoxComboItem steelBoxComboItem2 = new SteelBoxComboItem
				{
					Name = item,
					IsSelected = isSelected
				};
				steelBoxComboItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					KxO9MAA3s0W("SelectedCombosSummary");
				};
				AvailableCombosList.Add(steelBoxComboItem2);
			}
			if (!AvailableCombosList.Any((SteelBoxComboItem x) => x.IsSelected))
			{
				foreach (SteelBoxComboItem availableCombos in AvailableCombosList)
				{
					availableCombos.IsSelected = true;
				}
			}
			KxO9MAA3s0W("SelectedCombosSummary");
			gwK9M1dXRiS(string_);
		}
		else
		{
			gwK9M1dXRiS(string_, bool_1: true);
		}
	}

	private void yFg9Mg6PCbA()
	{
		if (AvailableCombosList.Count == 0)
		{
			IEC9MqImDTO();
		}
		List<string> list = (from c in AvailableCombosList
			where c.IsSelected
			select c.Name).ToList();
		if (list.Count == 0 && AvailableCombosList.Count > 0)
		{
			foreach (SteelBoxComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
			list = AvailableCombosList.Select((SteelBoxComboItem c) => c.Name).ToList();
			KxO9MAA3s0W("SelectedCombosSummary");
		}
		List<SteelBoxColumnItem> list2 = SteelBoxColumnEtabsReader.auX990sKYEP(list, out var string_);
		if (list2 == null || list2.Count == 0)
		{
			gwK9M1dXRiS(string_, bool_1: true);
			return;
		}
		Items.Clear();
		foreach (SteelBoxColumnItem item in list2)
		{
			Items.Add(item);
		}
		SelectedItem = Items.FirstOrDefault();
		Tqt9MK40Mce();
		gwK9M1dXRiS(string_);
	}

	public void tkN9MaYwp22()
	{
		if (SelectedItem?.Input == null)
		{
			return;
		}
		try
		{
			SelectedItem.Result = SteelBoxColumnCalculator.Calculate(SelectedItem.Input);
			gwK9M1dXRiS($"Kiểm toán hoàn tất cho cột {SelectedItem.Input.ColumnName}: {SelectedItem.Result.OverallText}.");
		}
		catch (Exception ex)
		{
			gwK9M1dXRiS("Lỗi khi kiểm toán: " + ex.Message, bool_1: true);
		}
	}

	public void Tqt9MK40Mce()
	{
		if (Items.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (SteelBoxColumnItem item in Items)
		{
			try
			{
				item.Result = SteelBoxColumnCalculator.Calculate(item.Input);
				if (!item.Result.IsPassed)
				{
					num2++;
				}
				else
				{
					num++;
				}
			}
			catch
			{
				num2++;
			}
		}
		gwK9M1dXRiS($"Đã kiểm toán {Items.Count} cột thép hộp: {num} ĐẠT, {num2} KHÔNG ĐẠT.");
	}

	public void yKD9MEsFFtO()
	{
		BoxSectionPreset boxSectionPreset = SteelBoxPresetCatalog.SectionPresets[0];
		SteelBoxColumnItem steelBoxColumnItem = new SteelBoxColumnItem(new SteelBoxColumnInput
		{
			ColumnName = $"Cột C{Items.Count + 1}",
			Story = "Base to Level 1",
			ComboName = "ULS_MAX",
			StationM = 1.0,
			ColumnHeightM = 3.0,
			MuX = 1.0,
			MuY = 2.0,
			EffectiveLengthX_M = 3.0,
			EffectiveLengthY_M = 6.0,
			SectionPresetName = boxSectionPreset.Name,
			HeightMm = boxSectionPreset.HeightMm,
			WidthMm = boxSectionPreset.WidthMm,
			WebThicknessMm = boxSectionPreset.WebThicknessMm,
			FlangeThicknessMm = boxSectionPreset.FlangeThicknessMm,
			AxialForceKn = -219.0,
			ShearForceXKn = 0.0,
			ShearForceYKn = 0.0,
			MajorMomentKnm = 11.25,
			MinorMomentKnm = 5.0,
			MaterialPresetName = "CCT38",
			FyMpa = 240.0,
			ElasticModulusMpa = 206000.0,
			ShearModulusMpa = 79000.0,
			GammaM = 1.05,
			GammaC = 0.9
		});
		Items.Add(steelBoxColumnItem);
		SelectedItem = steelBoxColumnItem;
		tkN9MaYwp22();
		gwK9M1dXRiS("Đã thêm một cột thép hộp mới.");
	}

	private void VXr9M4KRhjb()
	{
		if (SelectedItem?.Result != null)
		{
			try
			{
				SteelBoxColumnReportExporter.jAV998XF2OR(SelectedItem);
				gwK9M1dXRiS("Đã xuất báo cáo HTML thành công cho cột " + SelectedItem.Input.ColumnName + ".");
			}
			catch (Exception ex)
			{
				gwK9M1dXRiS("Lỗi khi xuất báo cáo: " + ex.Message, bool_1: true);
			}
		}
	}

	private void em79MowTM8v()
	{
		if (!string.IsNullOrWhiteSpace(SelectedItem?.Result?.FullExplanationText))
		{
			try
			{
				Clipboard.SetText(SelectedItem.Result.FullExplanationText);
				gwK9M1dXRiS("Đã sao chép toàn bộ thuyết minh cột thép hộp vào Clipboard!");
			}
			catch (Exception ex)
			{
				gwK9M1dXRiS("Không thể sao chép: " + ex.Message, bool_1: true);
			}
		}
	}

	private void no49MkVJvBw(object sender, PropertyChangedEventArgs e)
	{
		tkN9MaYwp22();
	}

	private void KxO9MAA3s0W([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	[CompilerGenerated]
	private void kWb9MFi4A4E(object object_1)
	{
		U419MOejKbj();
	}

	[CompilerGenerated]
	private void P2g9MYxQrUy(object object_1)
	{
		yFg9Mg6PCbA();
	}

	[CompilerGenerated]
	private void bVy9MdhD6L1(object object_1)
	{
		tkN9MaYwp22();
	}

	[CompilerGenerated]
	private bool SGq9MpDoKL8(object object_1)
	{
		return SelectedItem != null;
	}

	[CompilerGenerated]
	private void wrx9MtVAvA7(object object_1)
	{
		Tqt9MK40Mce();
	}

	[CompilerGenerated]
	private bool bS29Mz9fpjD(object object_1)
	{
		return Items.Count > 0;
	}

	[CompilerGenerated]
	private void tF799VBA1Nk(object object_1)
	{
		VXr9M4KRhjb();
	}

	[CompilerGenerated]
	private bool dA099nPr7u2(object object_1)
	{
		return SelectedItem?.Result != null;
	}

	[CompilerGenerated]
	private void xNF99sFUmKL(object object_1)
	{
		em79MowTM8v();
	}

	[CompilerGenerated]
	private bool BXN99HhtFkt(object object_1)
	{
		return SelectedItem?.Result != null;
	}

	[CompilerGenerated]
	private void rSp99Uh6MOA(object object_1)
	{
		yKD9MEsFFtO();
	}

	[CompilerGenerated]
	private void oBu99LFwA3h(object object_1)
	{
		IEC9MqImDTO();
	}

	[CompilerGenerated]
	private void akW99CWGGrd(object object_1)
	{
		foreach (SteelBoxComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = true;
		}
		KxO9MAA3s0W("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void NkD99i5WhcQ(object object_1)
	{
		foreach (SteelBoxComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = false;
		}
		KxO9MAA3s0W("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void gkh99euOngJ(object object_1)
	{
		foreach (SteelBoxComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = availableCombos.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		KxO9MAA3s0W("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void PPZ99lZ2CLC(object? sender, PropertyChangedEventArgs e)
	{
		KxO9MAA3s0W("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private bool guO99MBSg0I(SteelMaterialPreset steelMaterialPreset_0)
	{
		return steelMaterialPreset_0.Name == SelectedItem.Input.MaterialPresetName;
	}

	[CompilerGenerated]
	private bool AZv9993Qkn0(BoxSectionPreset boxSectionPreset_0)
	{
		return boxSectionPreset_0.Name == SelectedItem.Input.SectionPresetName;
	}

	[CompilerGenerated]
	private void vl699xXdfLi(object? sender, PropertyChangedEventArgs e)
	{
		KxO9MAA3s0W("SelectedCombosSummary");
	}

	internal static bool aoSH1pQFwZrcH6EpnmlI()
	{
		return ejVZifQFhsZe0TKY11N7 == null;
	}
}

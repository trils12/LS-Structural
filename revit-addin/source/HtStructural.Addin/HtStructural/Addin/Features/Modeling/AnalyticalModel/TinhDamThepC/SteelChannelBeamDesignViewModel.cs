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

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public sealed class SteelChannelBeamDesignViewModel : INotifyPropertyChanged
{
	private readonly ExternalEvent QQDxqOFXaxW;

	private SteelChannelBeamItem ELCxqqjJ6Ic;

	private string oNUxqg7NB4C = "Chọn dầm Structural Framing trong Revit rồi bấm Lấy lựa chọn Revit, hoặc bấm Lấy từ ETABS.";

	private bool N3OxqaAqu5X;

	[CompilerGenerated]
	private readonly ObservableCollection<SteelChannelBeamComboItem> zEexqKXC6GT = new ObservableCollection<SteelChannelBeamComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<SteelChannelBeamItem> yqNxqEne2vO;

	[CompilerGenerated]
	private readonly ICommand HjOxq4cJJ0I;

	[CompilerGenerated]
	private readonly ICommand dxRxqoIs3Xs;

	[CompilerGenerated]
	private readonly ICommand sZdxqkD4Sx7;

	[CompilerGenerated]
	private readonly ICommand VuXxqAXnvMF;

	[CompilerGenerated]
	private readonly ICommand JnSxqFMl8aC;

	[CompilerGenerated]
	private readonly ICommand dCLxqYy1W2v;

	[CompilerGenerated]
	private readonly ICommand bt6xqdsJUge;

	[CompilerGenerated]
	private readonly ICommand PQ5xqp1b8Rr;

	[CompilerGenerated]
	private readonly ICommand IuAxqtNWfye;

	[CompilerGenerated]
	private readonly ICommand xgbxqzXoafO;

	[CompilerGenerated]
	private readonly ICommand VZSxgV3hYfp;

	internal static object PmdOg56TCguDW53S1nB0;

	public ObservableCollection<SteelChannelBeamComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return zEexqKXC6GT;
		}
	}

	public string SelectedCombosSummary => $"Đã chọn: {Enumerable.Count(AvailableCombosList, (SteelChannelBeamComboItem c) => c.IsSelected)}/{AvailableCombosList.Count} tổ hợp";

	public ObservableCollection<SteelChannelBeamItem> Items
	{
		[CompilerGenerated]
		get
		{
			return yqNxqEne2vO;
		}
	}

	public List<SteelChannelMaterialPreset> MaterialPresets => SteelChannelPresetCatalog.Materials;

	public List<ChannelSectionPreset> SectionPresets => SteelChannelPresetCatalog.Sections;

	public SteelChannelMaterialPreset SelectedMaterialPreset
	{
		get
		{
			if (SelectedItem?.Input == null)
			{
				return null;
			}
			return SteelChannelPresetCatalog.Materials.Find((SteelChannelMaterialPreset steelChannelMaterialPreset_0) => steelChannelMaterialPreset_0.Name == SelectedItem.Input.MaterialPresetName) ?? SteelChannelPresetCatalog.Materials[0];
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
				HGQxqBCgd4J("SelectedMaterialPreset");
			}
		}
	}

	public ChannelSectionPreset SelectedSectionPreset
	{
		get
		{
			if (SelectedItem?.Input == null)
			{
				return null;
			}
			return SteelChannelPresetCatalog.Sections.Find((ChannelSectionPreset channelSectionPreset_0) => channelSectionPreset_0.Name == SelectedItem.Input.SectionPresetName) ?? SteelChannelPresetCatalog.Sections[0];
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
				HGQxqBCgd4J("SelectedSectionPreset");
			}
		}
	}

	public SteelChannelBeamItem SelectedItem
	{
		get
		{
			return ELCxqqjJ6Ic;
		}
		set
		{
			if (ELCxqqjJ6Ic == value)
			{
				return;
			}
			if (ELCxqqjJ6Ic?.Input != null)
			{
				ELCxqqjJ6Ic.Input.PropertyChanged -= zisxqv3yMC6;
			}
			ELCxqqjJ6Ic = value;
			if (ELCxqqjJ6Ic?.Input != null)
			{
				ELCxqqjJ6Ic.Input.PropertyChanged += zisxqv3yMC6;
				if (ELCxqqjJ6Ic.Result == null)
				{
					HfnxqP4tLsO();
				}
			}
			HGQxqBCgd4J("SelectedItem");
			HGQxqBCgd4J("SelectedMaterialPreset");
			HGQxqBCgd4J("SelectedSectionPreset");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public string StatusText
	{
		get
		{
			return oNUxqg7NB4C;
		}
		private set
		{
			if (!(oNUxqg7NB4C == value))
			{
				oNUxqg7NB4C = value;
				HGQxqBCgd4J("StatusText");
			}
		}
	}

	public bool HasError
	{
		get
		{
			return N3OxqaAqu5X;
		}
		private set
		{
			if (N3OxqaAqu5X != value)
			{
				N3OxqaAqu5X = value;
				HGQxqBCgd4J("HasError");
			}
		}
	}

	public ICommand RefreshSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return HjOxq4cJJ0I;
		}
	}

	public ICommand ImportFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return dxRxqoIs3Xs;
		}
	}

	public ICommand CalculateSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return sZdxqkD4Sx7;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return VuXxqAXnvMF;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return JnSxqFMl8aC;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return dCLxqYy1W2v;
		}
	}

	public ICommand AddManualCommand
	{
		[CompilerGenerated]
		get
		{
			return bt6xqdsJUge;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return PQ5xqp1b8Rr;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return IuAxqtNWfye;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return xgbxqzXoafO;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return VZSxgV3hYfp;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelChannelBeamDesignViewModel(UIDocument uidocument_0)
	{
		yqNxqEne2vO = new ObservableCollection<SteelChannelBeamItem>();
		SteelChannelBeamDesignExternalEventHandler handler = new SteelChannelBeamDesignExternalEventHandler(this);
		QQDxqOFXaxW = ExternalEvent.Create(handler);
		HjOxq4cJJ0I = new RelayCommand((object object_1) =>
		{
			hVGxqTmGo21();
		});
		dxRxqoIs3Xs = new RelayCommand((object object_1) =>
		{
			HmtxqZIpAjI();
		});
		sZdxqkD4Sx7 = new RelayCommand((object object_1) =>
		{
			HfnxqP4tLsO();
		}, (object object_1) => SelectedItem != null);
		VuXxqAXnvMF = new RelayCommand((object object_1) =>
		{
			sNCxqRWNCqF();
		}, (object object_1) => Items.Count > 0);
		JnSxqFMl8aC = new RelayCommand((object object_1) =>
		{
			nCFxqDjpHpB();
		}, (object object_1) => SelectedItem?.Result != null);
		dCLxqYy1W2v = new RelayCommand((object object_1) =>
		{
			q10xqbx7Pay();
		}, (object object_1) => SelectedItem?.Result != null);
		bt6xqdsJUge = new RelayCommand((object object_1) =>
		{
			hFExqJa8ssp();
		});
		PQ5xqp1b8Rr = new RelayCommand((object object_1) =>
		{
			sFtxq3Xp2MT();
		});
		IuAxqtNWfye = new RelayCommand((object object_1) =>
		{
			foreach (SteelChannelBeamComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
			HGQxqBCgd4J("SelectedCombosSummary");
		});
		xgbxqzXoafO = new RelayCommand((object object_1) =>
		{
			foreach (SteelChannelBeamComboItem availableCombos2 in AvailableCombosList)
			{
				availableCombos2.IsSelected = false;
			}
			HGQxqBCgd4J("SelectedCombosSummary");
		});
		VZSxgV3hYfp = new RelayCommand((object object_1) =>
		{
			foreach (SteelChannelBeamComboItem availableCombos3 in AvailableCombosList)
			{
				availableCombos3.IsSelected = availableCombos3.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			HGQxqBCgd4J("SelectedCombosSummary");
		});
		string[] array = new string[4] { "ULS_01", "ULS_02", "ULS_03", "SLS_01" };
		foreach (string text in array)
		{
			SteelChannelBeamComboItem steelChannelBeamComboItem2 = new SteelChannelBeamComboItem
			{
				Name = text,
				IsSelected = text.StartsWith("ULS")
			};
			steelChannelBeamComboItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				HGQxqBCgd4J("SelectedCombosSummary");
			};
			AvailableCombosList.Add(steelChannelBeamComboItem2);
		}
		HGQxqBCgd4J("SelectedCombosSummary");
		XnixqcAnJhn(uidocument_0);
		if (Items.Count == 0)
		{
			hFExqJa8ssp();
		}
		HfnxqP4tLsO();
		try
		{
			sFtxq3Xp2MT();
		}
		catch
		{
		}
	}

	public void X0axqNkr7ur(string string_1, bool bool_1 = false)
	{
		StatusText = string_1;
		HasError = bool_1;
	}

	public void XnixqcAnJhn(UIDocument uidocument_0)
	{
		List<SteelChannelBeamInput> list = SteelChannelBeamRevitReader.ab5xgmWpGpV(uidocument_0);
		if (list == null || list.Count == 0)
		{
			return;
		}
		Items.Clear();
		foreach (SteelChannelBeamInput item2 in list)
		{
			SteelChannelBeamItem item = new SteelChannelBeamItem(item2);
			Items.Add(item);
		}
		SelectedItem = Items.FirstOrDefault();
		X0axqNkr7ur($"Đã tải {Items.Count} dầm thép chữ C từ mô hình Revit.");
	}

	private void hVGxqTmGo21()
	{
		QQDxqOFXaxW.Raise();
	}

	private void sFtxq3Xp2MT()
	{
		List<string> list = SteelChannelBeamEtabsReader.ejQxgHY7n2k(out var string_);
		if (list != null && list.Count > 0)
		{
			AvailableCombosList.Clear();
			foreach (string item in list)
			{
				bool isSelected = item.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0 || item.IndexOf("TTGH1", StringComparison.OrdinalIgnoreCase) >= 0;
				SteelChannelBeamComboItem steelChannelBeamComboItem2 = new SteelChannelBeamComboItem
				{
					Name = item,
					IsSelected = isSelected
				};
				steelChannelBeamComboItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					HGQxqBCgd4J("SelectedCombosSummary");
				};
				AvailableCombosList.Add(steelChannelBeamComboItem2);
			}
			HGQxqBCgd4J("SelectedCombosSummary");
			X0axqNkr7ur(string_);
		}
		else
		{
			X0axqNkr7ur(string_, bool_1: true);
		}
	}

	private void HmtxqZIpAjI()
	{
		List<SteelChannelBeamItem> list = SteelChannelBeamEtabsReader.hiVxgU5DOD5((from c in AvailableCombosList
			where c.IsSelected
			select c.Name).ToList(), out var string_);
		if (list == null || list.Count == 0)
		{
			X0axqNkr7ur(string_, bool_1: true);
			return;
		}
		Items.Clear();
		foreach (SteelChannelBeamItem item in list)
		{
			Items.Add(item);
		}
		SelectedItem = Items.FirstOrDefault();
		sNCxqRWNCqF();
		X0axqNkr7ur(string_);
	}

	public void HfnxqP4tLsO()
	{
		if (SelectedItem?.Input != null)
		{
			try
			{
				SelectedItem.Result = SteelChannelBeamCalculator.Calculate(SelectedItem.Input);
				X0axqNkr7ur($"Kiểm toán hoàn tất cho {SelectedItem.Input.BeamName}: {SelectedItem.Result.OverallText}.");
			}
			catch (Exception ex)
			{
				X0axqNkr7ur("Lỗi khi kiểm toán: " + ex.Message, bool_1: true);
			}
		}
	}

	public void sNCxqRWNCqF()
	{
		if (Items.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (SteelChannelBeamItem item in Items)
		{
			try
			{
				item.Result = SteelChannelBeamCalculator.Calculate(item.Input);
				if (item.Result.IsPass)
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
			catch
			{
				num2++;
			}
		}
		X0axqNkr7ur($"Đã kiểm toán {Items.Count} dầm: {num} ĐẠT, {num2} KHÔNG ĐẠT.");
	}

	public void hFExqJa8ssp()
	{
		ChannelSectionPreset channelSectionPreset = SteelChannelPresetCatalog.Sections.Find((ChannelSectionPreset s) => s.Name == "C200x80x7.5x11") ?? SteelChannelPresetCatalog.Sections[1];
		SteelChannelBeamItem steelChannelBeamItem = new SteelChannelBeamItem(new SteelChannelBeamInput
		{
			BeamName = $"Dầm C {Items.Count + 1}",
			SectionPresetName = channelSectionPreset.Name,
			HeightMm = channelSectionPreset.HeightMm,
			FlangeWidthMm = channelSectionPreset.FlangeWidthMm,
			WebThicknessMm = channelSectionPreset.WebThicknessMm,
			FlangeThicknessMm = channelSectionPreset.FlangeThicknessMm,
			SpanM = 4.0,
			EffectiveLengthM = 1.0,
			MajorMomentKnm = 20.0,
			ShearForceKn = 15.0,
			AxialForceKn = 0.0,
			MaterialPresetName = "CCT38",
			FyMpa = 240.0,
			ElasticModulusMpa = 206000.0,
			GammaM = 1.05,
			GammaC = 0.9
		});
		Items.Add(steelChannelBeamItem);
		SelectedItem = steelChannelBeamItem;
		HfnxqP4tLsO();
		X0axqNkr7ur("Đã thêm một dầm C mới.");
	}

	private void nCFxqDjpHpB()
	{
		if (SelectedItem?.Result == null)
		{
			return;
		}
		try
		{
			SteelChannelBeamReportExporter.uTKxglwhSFm(SelectedItem);
			X0axqNkr7ur("Đã xuất báo cáo HTML cho " + SelectedItem.Input.BeamName + ".");
		}
		catch (Exception ex)
		{
			X0axqNkr7ur("Lỗi khi xuất báo cáo: " + ex.Message, bool_1: true);
		}
	}

	private void q10xqbx7Pay()
	{
		if (string.IsNullOrWhiteSpace(SelectedItem?.Result?.FullExplanationText))
		{
			return;
		}
		try
		{
			Clipboard.SetText(SelectedItem.Result.FullExplanationText);
			X0axqNkr7ur("Đã sao chép toàn bộ thuyết minh dầm vào Clipboard!");
		}
		catch (Exception ex)
		{
			X0axqNkr7ur("Không thể sao chép: " + ex.Message, bool_1: true);
		}
	}

	private void zisxqv3yMC6(object sender, PropertyChangedEventArgs e)
	{
		HfnxqP4tLsO();
	}

	private void HGQxqBCgd4J([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	[CompilerGenerated]
	private void kstxqGpHvD0(object object_1)
	{
		hVGxqTmGo21();
	}

	[CompilerGenerated]
	private void JLSxqh1evXf(object object_1)
	{
		HmtxqZIpAjI();
	}

	[CompilerGenerated]
	private void u3cxqwKEUsr(object object_1)
	{
		HfnxqP4tLsO();
	}

	[CompilerGenerated]
	private bool OBOxqQH2esD(object object_1)
	{
		return SelectedItem != null;
	}

	[CompilerGenerated]
	private void CZ1xq69eV3E(object object_1)
	{
		sNCxqRWNCqF();
	}

	[CompilerGenerated]
	private bool qAuxqrKrKPv(object object_1)
	{
		return Items.Count > 0;
	}

	[CompilerGenerated]
	private void RqxxqX0fCqj(object object_1)
	{
		nCFxqDjpHpB();
	}

	[CompilerGenerated]
	private bool G09xq0vUpXP(object object_1)
	{
		return SelectedItem?.Result != null;
	}

	[CompilerGenerated]
	private void FIOxq24Wr1k(object object_1)
	{
		q10xqbx7Pay();
	}

	[CompilerGenerated]
	private bool dTOxqfUuW3i(object object_1)
	{
		return SelectedItem?.Result != null;
	}

	[CompilerGenerated]
	private void cR8xqIgwOG7(object object_1)
	{
		hFExqJa8ssp();
	}

	[CompilerGenerated]
	private void q6PxqyxRxnW(object object_1)
	{
		sFtxq3Xp2MT();
	}

	[CompilerGenerated]
	private void gDoxqSjNKgm(object object_1)
	{
		foreach (SteelChannelBeamComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = true;
		}
		HGQxqBCgd4J("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void HxQxqWlQrk2(object object_1)
	{
		foreach (SteelChannelBeamComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = false;
		}
		HGQxqBCgd4J("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void qSgxq8jfHJg(object object_1)
	{
		foreach (SteelChannelBeamComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = availableCombos.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		HGQxqBCgd4J("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void UoFxq5lhZTK(object? sender, PropertyChangedEventArgs e)
	{
		HGQxqBCgd4J("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private bool yQnxquR9aEL(SteelChannelMaterialPreset steelChannelMaterialPreset_0)
	{
		return steelChannelMaterialPreset_0.Name == SelectedItem.Input.MaterialPresetName;
	}

	[CompilerGenerated]
	private bool Seyxq1CXhUG(ChannelSectionPreset channelSectionPreset_0)
	{
		return channelSectionPreset_0.Name == SelectedItem.Input.SectionPresetName;
	}

	[CompilerGenerated]
	private void fDkxq78rjGs(object? sender, PropertyChangedEventArgs e)
	{
		HGQxqBCgd4J("SelectedCombosSummary");
	}

	internal static bool HHFx6v6TiVcwj588dN0O()
	{
		return PmdOg56TCguDW53S1nB0 == null;
	}
}

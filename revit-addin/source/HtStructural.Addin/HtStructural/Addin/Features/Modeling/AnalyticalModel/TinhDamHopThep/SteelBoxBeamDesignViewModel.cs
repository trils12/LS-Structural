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

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

public sealed class SteelBoxBeamDesignViewModel : INotifyPropertyChanged
{
	private readonly UIDocument NA5xK7q34Oe;

	private readonly SteelBoxBeamDesignExternalEventHandler c2XxKOdQQ1u;

	private readonly ExternalEvent HT6xKqqsxsB;

	private ObservableCollection<SteelBoxBeamItem> ECuxKgiegbZ = new ObservableCollection<SteelBoxBeamItem>();

	private SteelBoxBeamItem YIuxKa4Q9oT;

	private string T0yxKKaveOC = "Sẵn sàng kiểm toán dầm thép hộp Cấp 2 theo TCVN 5575:2024.";

	private bool EnHxKEYJfiw;

	private object TVCxK4f6Uyu;

	[CompilerGenerated]
	private readonly ObservableCollection<SteelBoxBeamComboItem> JF2xKo9v00c = new ObservableCollection<SteelBoxBeamComboItem>();

	[CompilerGenerated]
	private readonly List<string> peUxKkSMEpg = new List<string> { "CCT38", "CCT34", "SS400", "Q235B", "Q345B", "Q355B", "SM490", "A36", "A572-Gr50" };

	[CompilerGenerated]
	private ICommand P2RxKAZBsyv;

	[CompilerGenerated]
	private ICommand loIxKFwfHqU;

	[CompilerGenerated]
	private ICommand jRlxKYvZubO;

	[CompilerGenerated]
	private ICommand AUkxKdFjWPF;

	[CompilerGenerated]
	private ICommand Wk3xKpN3qCE;

	[CompilerGenerated]
	private ICommand zLHxKtYJqhL;

	[CompilerGenerated]
	private ICommand OTwxKzMVW4P;

	[CompilerGenerated]
	private ICommand LCkxEVESUbF;

	[CompilerGenerated]
	private ICommand LwTxEnnxJka;

	[CompilerGenerated]
	private ICommand Ox2xEsfnx71;

	[CompilerGenerated]
	private ICommand KsNxEHT7WTp;

	internal static object S4as0l6TYEQY02CaPvHM;

	public ObservableCollection<SteelBoxBeamComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return JF2xKo9v00c;
		}
	}

	public string SelectedCombosSummary => $"Đã chọn: {Enumerable.Count(AvailableCombosList, (SteelBoxBeamComboItem c) => c.IsSelected)}/{AvailableCombosList.Count} tổ hợp";

	public ObservableCollection<SteelBoxBeamItem> Items
	{
		get
		{
			return ECuxKgiegbZ;
		}
		set
		{
			Set(ref ECuxKgiegbZ, value, "Items");
		}
	}

	public SteelBoxBeamItem SelectedItem
	{
		get
		{
			return YIuxKa4Q9oT;
		}
		set
		{
			if (YIuxKa4Q9oT?.Input != null)
			{
				YIuxKa4Q9oT.Input.PropertyChanged -= cp1xKm6l4q0;
			}
			if (Set(ref YIuxKa4Q9oT, value, "SelectedItem"))
			{
				io9xKvuek8L("HasSelectedItem");
				if (YIuxKa4Q9oT?.Input != null)
				{
					YIuxKa4Q9oT.Input.PropertyChanged += cp1xKm6l4q0;
				}
				if (YIuxKa4Q9oT != null && YIuxKa4Q9oT.Result == null)
				{
					YiDxKcGgX4v();
				}
			}
		}
	}

	public List<BoxBeamSectionPreset> SectionPresets => BoxBeamPresetCatalog.SectionPresets;

	public List<string> MaterialPresets
	{
		[CompilerGenerated]
		get
		{
			return peUxKkSMEpg;
		}
	}

	public BoxBeamSectionPreset SelectedSectionPreset
	{
		get
		{
			return (BoxBeamSectionPreset)TVCxK4f6Uyu;
		}
		set
		{
			if (Set(ref Unsafe.As<object, BoxBeamSectionPreset>(ref TVCxK4f6Uyu), value, "SelectedSectionPreset") && value != null && SelectedItem?.Input != null)
			{
				SelectedItem.Input.HeightMm = value.HeightMm;
				SelectedItem.Input.WidthMm = value.WidthMm;
				SelectedItem.Input.WebThicknessMm = value.WebThicknessMm;
				SelectedItem.Input.FlangeThicknessMm = value.FlangeThicknessMm;
				YiDxKcGgX4v();
			}
		}
	}

	public string StatusMessage
	{
		get
		{
			return T0yxKKaveOC;
		}
		set
		{
			Set(ref T0yxKKaveOC, value, "StatusMessage");
		}
	}

	public bool IsBusy
	{
		get
		{
			return EnHxKEYJfiw;
		}
		set
		{
			Set(ref EnHxKEYJfiw, value, "IsBusy");
		}
	}

	public bool HasSelectedItem => SelectedItem != null;

	public ICommand CalculateCurrentCommand
	{
		[CompilerGenerated]
		get
		{
			return P2RxKAZBsyv;
		}
		[CompilerGenerated]
		private set
		{
			P2RxKAZBsyv = value;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return loIxKFwfHqU;
		}
		[CompilerGenerated]
		private set
		{
			loIxKFwfHqU = value;
		}
	}

	public ICommand ImportFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return jRlxKYvZubO;
		}
		[CompilerGenerated]
		private set
		{
			jRlxKYvZubO = value;
		}
	}

	public ICommand ExportHtmlReportCommand
	{
		[CompilerGenerated]
		get
		{
			return AUkxKdFjWPF;
		}
		[CompilerGenerated]
		private set
		{
			AUkxKdFjWPF = value;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return Wk3xKpN3qCE;
		}
		[CompilerGenerated]
		private set
		{
			Wk3xKpN3qCE = value;
		}
	}

	public ICommand AddNewBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return zLHxKtYJqhL;
		}
		[CompilerGenerated]
		private set
		{
			zLHxKtYJqhL = value;
		}
	}

	public ICommand DeleteBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return OTwxKzMVW4P;
		}
		[CompilerGenerated]
		private set
		{
			OTwxKzMVW4P = value;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return LCkxEVESUbF;
		}
		[CompilerGenerated]
		private set
		{
			LCkxEVESUbF = value;
		}
	}

	public ICommand LoadCombosFromEtabsCommand => LoadEtabsCombosCommand;

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return LwTxEnnxJka;
		}
		[CompilerGenerated]
		private set
		{
			LwTxEnnxJka = value;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return Ox2xEsfnx71;
		}
		[CompilerGenerated]
		private set
		{
			Ox2xEsfnx71 = value;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return KsNxEHT7WTp;
		}
		[CompilerGenerated]
		private set
		{
			KsNxEHT7WTp = value;
		}
	}

	public ICommand SelectUlsOnlyCommand => SelectOnlyUlsCombosCommand;

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelBoxBeamDesignViewModel(UIDocument uidocument_1)
	{
		NA5xK7q34Oe = uidocument_1;
		c2XxKOdQQ1u = new SteelBoxBeamDesignExternalEventHandler(this);
		HT6xKqqsxsB = ExternalEvent.Create(c2XxKOdQQ1u);
		u8DxKj1ayYH();
		SteelBoxBeamInput steelBoxBeamInput = new SteelBoxBeamInput
		{
			BeamName = "Dầm thép hộp (Box 100x100x6)",
			Story = "Tầng 1",
			ComboName = "ULS_01",
			HeightMm = 100.0,
			WidthMm = 100.0,
			WebThicknessMm = 6.0,
			FlangeThicknessMm = 6.0,
			SpanM = 3.0,
			EffectiveLengthM = 1.2,
			AxialForceKn = 5.0,
			ShearForceKn = 7.0,
			MajorMomentKnm = 20.0,
			MinorMomentKnm = 3.0,
			MaterialPresetName = "CCT38",
			FyMpa = 240.0,
			GammaM = 1.05,
			GammaC = 0.95
		};
		SteelBoxBeamItem steelBoxBeamItem = new SteelBoxBeamItem(steelBoxBeamInput)
		{
			Result = SteelBoxBeamCalculator.Calculate(steelBoxBeamInput)
		};
		Items.Add(steelBoxBeamItem);
		SelectedItem = steelBoxBeamItem;
		string[] array = new string[4] { "ULS_01", "ULS_02", "ULS_03", "SLS_01" };
		foreach (string text in array)
		{
			SteelBoxBeamComboItem steelBoxBeamComboItem2 = new SteelBoxBeamComboItem
			{
				Name = text,
				IsSelected = text.StartsWith("ULS")
			};
			steelBoxBeamComboItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				io9xKvuek8L("SelectedCombosSummary");
			};
			AvailableCombosList.Add(steelBoxBeamComboItem2);
		}
		io9xKvuek8L("SelectedCombosSummary");
		try
		{
			EMqxKNZ00mN();
		}
		catch
		{
		}
	}

	public void db5xKxqlTAp(string string_1)
	{
		if (SelectedItem == null || string.IsNullOrWhiteSpace(string_1))
		{
			return;
		}
		SteelBoxBeamInput input = SelectedItem.Input;
		input.MaterialPresetName = string_1;
		if (string_1 != null)
		{
			int length = string_1.Length;
			if (length == 3)
			{
				if (string_1 == "A36")
				{
					goto IL_00c2;
				}
			}
			else if (length == 5)
			{
				char c = string_1[1];
				if ((uint)c <= 51u)
				{
					if (c != '2')
					{
						if (c == '3' && (string_1 == "Q345B" || string_1 == "Q355B"))
						{
							goto IL_002f;
						}
					}
					else if (string_1 == "Q235B")
					{
						goto IL_00c2;
					}
				}
				else if (c == 'C')
				{
					if (string_1 == "CCT38")
					{
						goto IL_00c2;
					}
					if (string_1 == "CCT34")
					{
						input.FyMpa = 210.0;
						input.GammaM = 1.05;
					}
				}
				else if (c == 'M')
				{
					if (string_1 == "SM490")
					{
						goto IL_002f;
					}
				}
				else if (c == 'S' && string_1 == "SS400")
				{
					goto IL_00c2;
				}
			}
			else if (length == 9 && string_1 == "A572-Gr50")
			{
				goto IL_002f;
			}
		}
		goto IL_018a;
		IL_018a:
		YiDxKcGgX4v();
		return;
		IL_00c2:
		input.FyMpa = 240.0;
		input.GammaM = 1.05;
		goto IL_018a;
		IL_002f:
		input.FyMpa = 345.0;
		input.GammaM = 1.05;
		goto IL_018a;
	}

	private void cp1xKm6l4q0(object sender, PropertyChangedEventArgs e)
	{
		YiDxKcGgX4v();
	}

	private void u8DxKj1ayYH()
	{
		CalculateCurrentCommand = new RelayCommand((object object_2) =>
		{
			YiDxKcGgX4v();
		}, (object object_2) => HasSelectedItem && !IsBusy);
		CalculateAllCommand = new RelayCommand((object object_2) =>
		{
			VUsxKTbN72o();
		}, (object object_2) => Items.Count > 0 && !IsBusy);
		ImportFromEtabsCommand = new RelayCommand((object object_2) =>
		{
			r32xK35wlDJ();
		}, (object object_2) => !IsBusy);
		ExportHtmlReportCommand = new RelayCommand((object object_2) =>
		{
			LxNxKJvw3Wc();
		}, (object object_2) => HasSelectedItem && SelectedItem.Result != null);
		CopyExplanationCommand = new RelayCommand((object object_2) =>
		{
			XQnxKbbFX63();
		}, (object object_2) => HasSelectedItem && SelectedItem.Result != null);
		AddNewBeamCommand = new RelayCommand((object object_2) =>
		{
			NldxKPXEfrO();
		});
		DeleteBeamCommand = new RelayCommand((object object_2) =>
		{
			FfBxKR82S1B();
		}, (object object_2) => HasSelectedItem && Items.Count > 1);
		LoadEtabsCombosCommand = new RelayCommand((object object_2) =>
		{
			EMqxKNZ00mN();
		});
		SelectAllCombosCommand = new RelayCommand((object object_2) =>
		{
			foreach (SteelBoxBeamComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
			io9xKvuek8L("SelectedCombosSummary");
		});
		DeselectAllCombosCommand = new RelayCommand((object object_2) =>
		{
			foreach (SteelBoxBeamComboItem availableCombos2 in AvailableCombosList)
			{
				availableCombos2.IsSelected = false;
			}
			io9xKvuek8L("SelectedCombosSummary");
		});
		SelectOnlyUlsCombosCommand = new RelayCommand((object object_2) =>
		{
			foreach (SteelBoxBeamComboItem availableCombos3 in AvailableCombosList)
			{
				availableCombos3.IsSelected = availableCombos3.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			io9xKvuek8L("SelectedCombosSummary");
		});
	}

	public void EMqxKNZ00mN()
	{
		List<string> list = SteelBoxBeamEtabsReader.wWbxEC9cOVv(out var string_);
		if (list.Count <= 0)
		{
			StatusMessage = string_;
			return;
		}
		AvailableCombosList.Clear();
		foreach (string item in list)
		{
			bool isSelected = item.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
			SteelBoxBeamComboItem steelBoxBeamComboItem2 = new SteelBoxBeamComboItem
			{
				Name = item,
				IsSelected = isSelected
			};
			steelBoxBeamComboItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				io9xKvuek8L("SelectedCombosSummary");
			};
			AvailableCombosList.Add(steelBoxBeamComboItem2);
		}
		if (!AvailableCombosList.Any((SteelBoxBeamComboItem c) => c.IsSelected))
		{
			foreach (SteelBoxBeamComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
		}
		io9xKvuek8L("SelectedCombosSummary");
		StatusMessage = string_;
	}

	public void YiDxKcGgX4v()
	{
		if (SelectedItem != null)
		{
			try
			{
				SelectedItem.Result = SteelBoxBeamCalculator.Calculate(SelectedItem.Input);
				StatusMessage = $"Đã kiểm toán xong dầm hộp '{SelectedItem.Input.BeamName}' ({SelectedItem.Result.OverallText} - Max Ratio: {SelectedItem.Result.MaxRatio * 100.0:F1}%).";
			}
			catch (Exception ex)
			{
				StatusMessage = "Lỗi tính toán: " + ex.Message;
			}
		}
	}

	public void VUsxKTbN72o()
	{
		if (Items.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (SteelBoxBeamItem item in Items)
		{
			item.Result = SteelBoxBeamCalculator.Calculate(item.Input);
			if (item.Result.OverallState == SteelBoxCheckState.Pass)
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		StatusMessage = $"Đã tính xong {Items.Count} cấu kiện (Đạt: {num}, Không đạt: {num2}).";
	}

	private void r32xK35wlDJ()
	{
		IsBusy = true;
		StatusMessage = "Đang kết nối ETABS OAPI để lấy dữ liệu...";
		try
		{
			List<SteelBoxBeamInput> list = SteelBoxBeamEtabsReader.kqixEeWvNm1((from c in AvailableCombosList
				where c.IsSelected
				select c.Name).ToList(), out var string_);
			if (list.Count > 0)
			{
				Items.Clear();
				foreach (SteelBoxBeamInput item2 in list)
				{
					SteelBoxBeamItem item = new SteelBoxBeamItem(item2);
					Items.Add(item);
				}
				SelectedItem = Items.FirstOrDefault();
				VUsxKTbN72o();
				StatusMessage = string_;
			}
			else
			{
				StatusMessage = string_;
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi đọc ETABS: " + ex.Message;
		}
		finally
		{
			IsBusy = false;
		}
	}

	public void mXUxKZw7gty()
	{
		if (NA5xK7q34Oe != null)
		{
			try
			{
				List<SteelBoxBeamInput> list = SteelBoxBeamRevitReader.cq8xEDB5gUf(NA5xK7q34Oe);
				if (list.Count > 0)
				{
					Items.Clear();
					foreach (SteelBoxBeamInput item2 in list)
					{
						SteelBoxBeamItem item = new SteelBoxBeamItem(item2);
						Items.Add(item);
					}
					SelectedItem = Items.FirstOrDefault();
					VUsxKTbN72o();
					StatusMessage = $"Đã đọc thành công {list.Count} dầm thép hộp từ Revit.";
				}
				else
				{
					StatusMessage = "Vui lòng chọn ít nhất một dầm thép hộp (Structural Framing) trong Revit.";
				}
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Lỗi đọc từ Revit: " + ex.Message;
				return;
			}
		}
		StatusMessage = "Không có tài liệu Revit nào đang hoạt động.";
	}

	private void NldxKPXEfrO()
	{
		SteelBoxBeamInput steelBoxBeamInput = new SteelBoxBeamInput
		{
			BeamName = $"BoxBeam_{Items.Count + 1}"
		};
		SteelBoxBeamItem selectedItem = SelectedItem;
		object obj;
		if (selectedItem != null)
		{
			SteelBoxBeamInput input = selectedItem.Input;
			if (input == null)
			{
				obj = null;
			}
			else
			{
				obj = input.Story;
				if (obj != null)
				{
					goto IL_005d;
				}
			}
		}
		else
		{
			obj = null;
		}
		obj = "---";
		goto IL_005d;
		IL_0083:
		object obj2;
		steelBoxBeamInput.ComboName = (string)obj2;
		steelBoxBeamInput.HeightMm = SelectedItem?.Input?.HeightMm ?? 100.0;
		steelBoxBeamInput.WidthMm = SelectedItem?.Input?.WidthMm ?? 100.0;
		steelBoxBeamInput.WebThicknessMm = SelectedItem?.Input?.WebThicknessMm ?? 6.0;
		steelBoxBeamInput.FlangeThicknessMm = SelectedItem?.Input?.FlangeThicknessMm ?? 6.0;
		steelBoxBeamInput.SpanM = SelectedItem?.Input?.SpanM ?? 3.0;
		steelBoxBeamInput.EffectiveLengthM = SelectedItem?.Input?.EffectiveLengthM ?? 1.2;
		steelBoxBeamInput.AxialForceKn = 5.0;
		steelBoxBeamInput.ShearForceKn = 7.0;
		steelBoxBeamInput.MajorMomentKnm = 20.0;
		steelBoxBeamInput.MinorMomentKnm = 3.0;
		steelBoxBeamInput.MaterialPresetName = "CCT38";
		steelBoxBeamInput.FyMpa = 240.0;
		steelBoxBeamInput.GammaM = 1.05;
		steelBoxBeamInput.GammaC = 0.95;
		SteelBoxBeamInput steelBoxBeamInput2 = steelBoxBeamInput;
		SteelBoxBeamItem steelBoxBeamItem = new SteelBoxBeamItem(steelBoxBeamInput2);
		steelBoxBeamItem.Result = SteelBoxBeamCalculator.Calculate(steelBoxBeamInput2);
		Items.Add(steelBoxBeamItem);
		SelectedItem = steelBoxBeamItem;
		StatusMessage = "Đã thêm cấu kiện mới '" + steelBoxBeamInput2.BeamName + "'.";
		return;
		IL_005d:
		steelBoxBeamInput.Story = (string)obj;
		SteelBoxBeamItem selectedItem2 = SelectedItem;
		if (selectedItem2 != null)
		{
			SteelBoxBeamInput input2 = selectedItem2.Input;
			if (input2 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = input2.ComboName;
				if (obj2 != null)
				{
					goto IL_0083;
				}
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "ULS_01";
		goto IL_0083;
	}

	private void FfBxKR82S1B()
	{
		if (SelectedItem != null && Items.Count > 1)
		{
			string beamName = SelectedItem.Input.BeamName;
			int num = Items.IndexOf(SelectedItem);
			Items.Remove(SelectedItem);
			SelectedItem = ((num < Items.Count) ? Items[num] : Items.LastOrDefault());
			StatusMessage = "Đã xóa cấu kiện '" + beamName + "'.";
		}
	}

	private void LxNxKJvw3Wc()
	{
		if (SelectedItem == null || SelectedItem.Result == null)
		{
			return;
		}
		try
		{
			SteelBoxBeamReportExporter.cPpxEZuKDts(SelectedItem);
			StatusMessage = "Đã xuất báo cáo HTML thành công cho '" + SelectedItem.Input.BeamName + "'.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi xuất báo cáo HTML: " + ex.Message;
		}
	}

	private void VOxxKDljIR9()
	{
		XQnxKbbFX63();
	}

	private void XQnxKbbFX63()
	{
		if (SelectedItem?.Result?.FullExplanationMarkdown != null)
		{
			try
			{
				Clipboard.SetText(SelectedItem.Result.FullExplanationMarkdown);
				StatusMessage = "Đã sao chép toàn bộ thuyết minh Markdown vào Clipboard.";
			}
			catch (Exception ex)
			{
				StatusMessage = "Lỗi sao chép: " + ex.Message;
			}
		}
	}

	private bool Set<T>(ref T field, T value, [CallerMemberName] string propName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			io9xKvuek8L(propName);
			return true;
		}
		return false;
	}

	private void io9xKvuek8L([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	[CompilerGenerated]
	private void RJXxKBOeg36(object? sender, PropertyChangedEventArgs e)
	{
		io9xKvuek8L("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void I9mxKGeYWnK(object object_2)
	{
		YiDxKcGgX4v();
	}

	[CompilerGenerated]
	private bool MnoxKhXmu6F(object object_2)
	{
		if (!HasSelectedItem)
		{
			return false;
		}
		return !IsBusy;
	}

	[CompilerGenerated]
	private void HIlxKwbyvKS(object object_2)
	{
		VUsxKTbN72o();
	}

	[CompilerGenerated]
	private bool j3jxKQtn1cb(object object_2)
	{
		if (Items.Count <= 0)
		{
			return false;
		}
		return !IsBusy;
	}

	[CompilerGenerated]
	private void tGoxK6sGhQj(object object_2)
	{
		r32xK35wlDJ();
	}

	[CompilerGenerated]
	private bool UXtxKrEHmap(object object_2)
	{
		return !IsBusy;
	}

	[CompilerGenerated]
	private void sYGxKXe3CDZ(object object_2)
	{
		LxNxKJvw3Wc();
	}

	[CompilerGenerated]
	private bool u3ExK08egAJ(object object_2)
	{
		if (!HasSelectedItem)
		{
			return false;
		}
		return SelectedItem.Result != null;
	}

	[CompilerGenerated]
	private void nY5xK2Wt26v(object object_2)
	{
		XQnxKbbFX63();
	}

	[CompilerGenerated]
	private bool G10xKfLUqqP(object object_2)
	{
		if (!HasSelectedItem)
		{
			return false;
		}
		return SelectedItem.Result != null;
	}

	[CompilerGenerated]
	private void rqXxKI39cCB(object object_2)
	{
		NldxKPXEfrO();
	}

	[CompilerGenerated]
	private void aFhxKyRTSZk(object object_2)
	{
		FfBxKR82S1B();
	}

	[CompilerGenerated]
	private bool KBfxKSASpVc(object object_2)
	{
		if (HasSelectedItem)
		{
			return Items.Count > 1;
		}
		return false;
	}

	[CompilerGenerated]
	private void qKyxKWCao6K(object object_2)
	{
		EMqxKNZ00mN();
	}

	[CompilerGenerated]
	private void t1txK8aw1WF(object object_2)
	{
		foreach (SteelBoxBeamComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = true;
		}
		io9xKvuek8L("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void NgExK5O8YNn(object object_2)
	{
		foreach (SteelBoxBeamComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = false;
		}
		io9xKvuek8L("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void aXUxKuJ7Tn3(object object_2)
	{
		foreach (SteelBoxBeamComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = availableCombos.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		io9xKvuek8L("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void fAtxK1yJssj(object? sender, PropertyChangedEventArgs e)
	{
		io9xKvuek8L("SelectedCombosSummary");
	}

	internal static bool I8tTPG6TdSr8LQq4QLOD()
	{
		return S4as0l6TYEQY02CaPvHM == null;
	}
}

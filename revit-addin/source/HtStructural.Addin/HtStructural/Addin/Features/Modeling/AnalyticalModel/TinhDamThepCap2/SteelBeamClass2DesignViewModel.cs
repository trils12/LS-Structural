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

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public sealed class SteelBeamClass2DesignViewModel : INotifyPropertyChanged
{
	private readonly UIDocument sB4xkhCmmjX;

	private readonly SteelBeamClass2DesignExternalEventHandler wp0xkw0Fk1J;

	private readonly ExternalEvent UEpxkQ9w4yw;

	private ObservableCollection<SteelBeamClass2Item> GJkxk6pUwE5 = new ObservableCollection<SteelBeamClass2Item>();

	private SteelBeamClass2Item x4bxkr38kpt;

	private string N1lxkX3JG2b = "Sẵn sàng tính toán kiểm toán dầm thép Cấp 2 theo TCVN 5575:2024.";

	private bool LyKxk0TYr74;

	[CompilerGenerated]
	private readonly ObservableCollection<SteelBeamClass2ComboItem> tfVxk2KZ1hL = new ObservableCollection<SteelBeamClass2ComboItem>();

	[CompilerGenerated]
	private readonly List<string> nQYxkfITg7u = new List<string> { "CCT38", "CCT34", "SS400", "Q235B", "Q345B", "Q355B", "SM490", "A36", "A572-Gr50" };

	[CompilerGenerated]
	private readonly List<string> KlAxkIHBxYS = new List<string> { "-- Tùy chỉnh (nhập tay) --", "I 300x150x6x9", "I 350x175x6x10", "I 400x200x8x13", "I 450x185x6x10", "I 450x200x8x12", "I 500x200x10x16", "I 600x200x11x17", "I 700x300x13x24" };

	[CompilerGenerated]
	private readonly List<string> QR2xkydImKy = new List<string> { "Cánh nén (trên)", "Cánh kéo (dưới)", "Tại trục trung hòa" };

	[CompilerGenerated]
	private ICommand A0xxkSyZl8V;

	[CompilerGenerated]
	private ICommand Kg7xkWjsBX7;

	[CompilerGenerated]
	private ICommand ynQxk857Ptr;

	[CompilerGenerated]
	private ICommand O3qxk5pBrIq;

	[CompilerGenerated]
	private ICommand u1txkuJwvGM;

	[CompilerGenerated]
	private ICommand jNAxk1doA7u;

	[CompilerGenerated]
	private ICommand orRxk7EMdbu;

	[CompilerGenerated]
	private ICommand yqexkOHirAi;

	[CompilerGenerated]
	private ICommand HlTxkqXxRfR;

	[CompilerGenerated]
	private ICommand iuPxkgtx4m0;

	[CompilerGenerated]
	private ICommand WdJxkaSTSMW;

	private static object JAFJua6343kKNndGQ6Ck;

	public ObservableCollection<SteelBeamClass2ComboItem> AvailableCombosList
	{
		[CompilerGenerated]
		get
		{
			return tfVxk2KZ1hL;
		}
	}

	public string SelectedCombosSummary => $"Đã chọn: {Enumerable.Count(AvailableCombosList, (SteelBeamClass2ComboItem c) => c.IsSelected)}/{AvailableCombosList.Count} tổ hợp";

	public ObservableCollection<SteelBeamClass2Item> Items
	{
		get
		{
			return GJkxk6pUwE5;
		}
		set
		{
			Set(ref GJkxk6pUwE5, value, "Items");
		}
	}

	public SteelBeamClass2Item SelectedItem
	{
		get
		{
			return x4bxkr38kpt;
		}
		set
		{
			if (x4bxkr38kpt?.Input != null)
			{
				x4bxkr38kpt.Input.PropertyChanged -= k6WxoYeXIUx;
			}
			if (Set(ref x4bxkr38kpt, value, "SelectedItem"))
			{
				pJJxke8FnN3("HasSelectedItem");
				if (x4bxkr38kpt?.Input != null)
				{
					x4bxkr38kpt.Input.PropertyChanged += k6WxoYeXIUx;
				}
				if (x4bxkr38kpt != null && x4bxkr38kpt.Result == null)
				{
					i2bxozApDFv();
				}
			}
		}
	}

	public bool HasSelectedItem => SelectedItem != null;

	public string StatusMessage
	{
		get
		{
			return N1lxkX3JG2b;
		}
		set
		{
			Set(ref N1lxkX3JG2b, value, "StatusMessage");
		}
	}

	public bool IsBusy
	{
		get
		{
			return LyKxk0TYr74;
		}
		set
		{
			Set(ref LyKxk0TYr74, value, "IsBusy");
		}
	}

	public List<string> MaterialPresets
	{
		[CompilerGenerated]
		get
		{
			return nQYxkfITg7u;
		}
	}

	public List<string> SectionPresets
	{
		[CompilerGenerated]
		get
		{
			return KlAxkIHBxYS;
		}
	}

	public List<string> LoadPositionPresets
	{
		[CompilerGenerated]
		get
		{
			return QR2xkydImKy;
		}
	}

	public ICommand CalculateCurrentCommand
	{
		[CompilerGenerated]
		get
		{
			return A0xxkSyZl8V;
		}
		[CompilerGenerated]
		private set
		{
			A0xxkSyZl8V = value;
		}
	}

	public ICommand CalculateAllCommand
	{
		[CompilerGenerated]
		get
		{
			return Kg7xkWjsBX7;
		}
		[CompilerGenerated]
		private set
		{
			Kg7xkWjsBX7 = value;
		}
	}

	public ICommand ImportFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return ynQxk857Ptr;
		}
		[CompilerGenerated]
		private set
		{
			ynQxk857Ptr = value;
		}
	}

	public ICommand ExportHtmlReportCommand
	{
		[CompilerGenerated]
		get
		{
			return O3qxk5pBrIq;
		}
		[CompilerGenerated]
		private set
		{
			O3qxk5pBrIq = value;
		}
	}

	public ICommand CopyExplanationCommand
	{
		[CompilerGenerated]
		get
		{
			return u1txkuJwvGM;
		}
		[CompilerGenerated]
		private set
		{
			u1txkuJwvGM = value;
		}
	}

	public ICommand AddNewBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return jNAxk1doA7u;
		}
		[CompilerGenerated]
		private set
		{
			jNAxk1doA7u = value;
		}
	}

	public ICommand DeleteBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return orRxk7EMdbu;
		}
		[CompilerGenerated]
		private set
		{
			orRxk7EMdbu = value;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return yqexkOHirAi;
		}
		[CompilerGenerated]
		private set
		{
			yqexkOHirAi = value;
		}
	}

	public ICommand SelectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return HlTxkqXxRfR;
		}
		[CompilerGenerated]
		private set
		{
			HlTxkqXxRfR = value;
		}
	}

	public ICommand DeselectAllCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return iuPxkgtx4m0;
		}
		[CompilerGenerated]
		private set
		{
			iuPxkgtx4m0 = value;
		}
	}

	public ICommand SelectOnlyUlsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return WdJxkaSTSMW;
		}
		[CompilerGenerated]
		private set
		{
			WdJxkaSTSMW = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SteelBeamClass2DesignViewModel(UIDocument uidocument_1)
	{
		sB4xkhCmmjX = uidocument_1;
		wp0xkw0Fk1J = new SteelBeamClass2DesignExternalEventHandler(this);
		UEpxkQ9w4yw = ExternalEvent.Create(wp0xkw0Fk1J);
		LA9xotdJ3bU();
		n6Gxodd3Ga3();
		SteelBeamClass2Input steelBeamClass2Input = new SteelBeamClass2Input
		{
			BeamName = "Dầm thép I450 (Cấp 2)",
			HeightMm = 450.0,
			FlangeWidthMm = 185.0,
			WebThicknessMm = 6.0,
			FlangeThicknessMm = 10.0,
			SpanM = 5.67,
			EffectiveLengthM = 5.67,
			AxialForceKn = -11.56,
			ShearForceKn = 12.78,
			MajorMomentKnm = 11.56,
			MinorMomentKnm = 1.2,
			BimomentKnm2 = 0.55,
			MaterialPresetName = "CCT38",
			FyMpa = 240.0,
			GammaM = 1.05,
			GammaC = 0.95
		};
		steelBeamClass2Input.AvailableCombos.Add("ULS_01");
		steelBeamClass2Input.AvailableCombos.Add("ULS_02");
		steelBeamClass2Input.AvailableCombos.Add("ULS_03");
		steelBeamClass2Input.ComboName = "ULS_01";
		SteelBeamClass2Item steelBeamClass2Item = new SteelBeamClass2Item(steelBeamClass2Input)
		{
			Result = SteelBeamClass2Calculator.Calculate(steelBeamClass2Input)
		};
		Items.Add(steelBeamClass2Item);
		SelectedItem = steelBeamClass2Item;
		string[] array = new string[4] { "ULS_01", "ULS_02", "ULS_03", "SLS_01" };
		foreach (string text in array)
		{
			SteelBeamClass2ComboItem steelBeamClass2ComboItem2 = new SteelBeamClass2ComboItem
			{
				Name = text,
				IsSelected = text.StartsWith("ULS")
			};
			steelBeamClass2ComboItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				pJJxke8FnN3("SelectedCombosSummary");
			};
			AvailableCombosList.Add(steelBeamClass2ComboItem2);
		}
		pJJxke8FnN3("SelectedCombosSummary");
		try
		{
			Jqmxopr5Rtn();
		}
		catch
		{
		}
	}

	private void k6WxoYeXIUx(object sender, PropertyChangedEventArgs e)
	{
		i2bxozApDFv();
	}

	private void n6Gxodd3Ga3()
	{
		CalculateCurrentCommand = new RelayCommand((object object_1) =>
		{
			i2bxozApDFv();
		}, (object object_1) => HasSelectedItem && !IsBusy);
		CalculateAllCommand = new RelayCommand((object object_1) =>
		{
			o6GxkVkUDB8();
		}, (object object_1) => Items.Count > 0 && !IsBusy);
		ImportFromEtabsCommand = new RelayCommand((object object_1) =>
		{
			thnxkniSkkS();
		}, (object object_1) => !IsBusy);
		ExportHtmlReportCommand = new RelayCommand((object object_1) =>
		{
			a1Hxks01TTI();
		}, (object object_1) => HasSelectedItem && SelectedItem.Result != null);
		CopyExplanationCommand = new RelayCommand((object object_1) =>
		{
			nTNxkHfoAbP();
		}, (object object_1) => HasSelectedItem && SelectedItem.Result != null);
		AddNewBeamCommand = new RelayCommand((object object_1) =>
		{
			ySPxkUtyOgk();
		});
		DeleteBeamCommand = new RelayCommand((object object_1) =>
		{
			tsxxkL8xJLi();
		}, (object object_1) => HasSelectedItem && Items.Count > 1);
		LoadEtabsCombosCommand = new RelayCommand((object object_1) =>
		{
			Jqmxopr5Rtn();
		});
		SelectAllCombosCommand = new RelayCommand((object object_1) =>
		{
			foreach (SteelBeamClass2ComboItem availableCombos in AvailableCombosList)
			{
				availableCombos.IsSelected = true;
			}
			pJJxke8FnN3("SelectedCombosSummary");
		});
		DeselectAllCombosCommand = new RelayCommand((object object_1) =>
		{
			foreach (SteelBeamClass2ComboItem availableCombos2 in AvailableCombosList)
			{
				availableCombos2.IsSelected = false;
			}
			pJJxke8FnN3("SelectedCombosSummary");
		});
		SelectOnlyUlsCombosCommand = new RelayCommand((object object_1) =>
		{
			foreach (SteelBeamClass2ComboItem availableCombos3 in AvailableCombosList)
			{
				availableCombos3.IsSelected = availableCombos3.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			pJJxke8FnN3("SelectedCombosSummary");
		});
	}

	public void Jqmxopr5Rtn()
	{
		List<string> list = SteelBeamClass2EtabsReader.B9Axk414liT(out var string_);
		if (list.Count > 0)
		{
			AvailableCombosList.Clear();
			foreach (string item in list)
			{
				bool isSelected = item.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
				SteelBeamClass2ComboItem steelBeamClass2ComboItem2 = new SteelBeamClass2ComboItem
				{
					Name = item,
					IsSelected = isSelected
				};
				steelBeamClass2ComboItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
				{
					pJJxke8FnN3("SelectedCombosSummary");
				};
				AvailableCombosList.Add(steelBeamClass2ComboItem2);
			}
			if (!AvailableCombosList.Any((SteelBeamClass2ComboItem c) => c.IsSelected))
			{
				foreach (SteelBeamClass2ComboItem availableCombos in AvailableCombosList)
				{
					availableCombos.IsSelected = true;
				}
			}
			pJJxke8FnN3("SelectedCombosSummary");
			StatusMessage = string_;
		}
		else
		{
			StatusMessage = string_;
		}
	}

	private void LA9xotdJ3bU()
	{
	}

	public void i2bxozApDFv()
	{
		if (SelectedItem != null)
		{
			try
			{
				SelectedItem.Result = SteelBeamClass2Calculator.Calculate(SelectedItem.Input);
				StatusMessage = $"Đã kiểm toán xong dầm '{SelectedItem.Input.BeamName}' ({SelectedItem.Result.OverallText}).";
			}
			catch (Exception ex)
			{
				StatusMessage = "Lỗi tính toán: " + ex.Message;
				SelectedItem.Result = null;
			}
		}
	}

	public void o6GxkVkUDB8()
	{
		if (Items.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		List<string> list = new List<string>();
		foreach (SteelBeamClass2Item item in Items)
		{
			try
			{
				item.Result = SteelBeamClass2Calculator.Calculate(item.Input);
				if (item.Result.OverallText == "ĐẠT")
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
			catch (Exception ex)
			{
				item.Result = null;
				list.Add(item.Input.BeamName + ": " + ex.Message);
			}
		}
		StatusMessage = $"Đã tính {Items.Count} dòng (Đạt: {num}, Không đạt/Xem xét: {num2}, Lỗi: {list.Count})." + string.Join("\n", list);
	}

	private void thnxkniSkkS()
	{
		IsBusy = true;
		StatusMessage = "Đang kết nối ETABS OAPI để lấy dữ liệu...";
		try
		{
			List<SteelBeamClass2Input> list = SteelBeamClass2EtabsReader.I6Dxkk4XJto((from c in AvailableCombosList
				where c.IsSelected
				select c.Name).ToList(), out var string_);
			if (list.Count <= 0)
			{
				StatusMessage = string_;
				return;
			}
			Items.Clear();
			foreach (SteelBeamClass2Input item2 in list)
			{
				SteelBeamClass2Item item = new SteelBeamClass2Item(item2);
				Items.Add(item);
			}
			SelectedItem = Items.FirstOrDefault();
			o6GxkVkUDB8();
			StatusMessage = string_;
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

	private void a1Hxks01TTI()
	{
		if (SelectedItem == null)
		{
			return;
		}
		try
		{
			SteelBeamClass2ReportExporter.zboxAVxQAB9(SelectedItem);
			StatusMessage = "Đã xuất thuyết minh dầm '" + SelectedItem.Input.BeamName + "'.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi xuất thuyết minh: " + ex.Message;
		}
	}

	private void nTNxkHfoAbP()
	{
		if (SelectedItem?.Result == null)
		{
			return;
		}
		try
		{
			Clipboard.SetText(SelectedItem.Result.FullExplanationText);
			StatusMessage = "Đã sao chép toàn bộ thuyết minh dầm Cấp 2 vào Clipboard!";
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi sao chép: " + ex.Message;
		}
	}

	private void ySPxkUtyOgk()
	{
		SteelBeamClass2Input steelBeamClass2Input = new SteelBeamClass2Input
		{
			BeamName = $"Dầm thép #{Items.Count + 1}",
			HeightMm = 450.0,
			FlangeWidthMm = 185.0,
			WebThicknessMm = 6.0,
			FlangeThicknessMm = 10.0,
			SpanM = 5.67,
			EffectiveLengthM = 5.67,
			AxialForceKn = 0.0,
			ShearForceKn = 20.0,
			MajorMomentKnm = 45.0
		};
		SteelBeamClass2Item steelBeamClass2Item = new SteelBeamClass2Item(steelBeamClass2Input);
		steelBeamClass2Item.Result = SteelBeamClass2Calculator.Calculate(steelBeamClass2Input);
		Items.Add(steelBeamClass2Item);
		SelectedItem = steelBeamClass2Item;
		StatusMessage = "Đã thêm " + steelBeamClass2Input.BeamName + ".";
	}

	private void tsxxkL8xJLi()
	{
		if (SelectedItem != null && Items.Count > 1)
		{
			SteelBeamClass2Item selectedItem = SelectedItem;
			int num = Items.IndexOf(selectedItem);
			Items.Remove(selectedItem);
			SelectedItem = Items[Math.Max(0, num - 1)];
			StatusMessage = "Đã xóa dầm được chọn.";
		}
	}

	public void jrLxkCLVIK2(string string_1)
	{
		if (SelectedItem == null)
		{
			return;
		}
		SteelBeamClass2Input input = SelectedItem.Input;
		input.MaterialPresetName = string_1;
		if (string_1 != null)
		{
			int length = string_1.Length;
			if (length == 3)
			{
				if (string_1 == "A36")
				{
					goto IL_0062;
				}
			}
			else if (length != 5)
			{
				if (length == 9 && string_1 == "A572-Gr50")
				{
					goto IL_0027;
				}
			}
			else
			{
				char c = string_1[1];
				if ((uint)c <= 51u)
				{
					if (c != '2')
					{
						if (c == '3' && (string_1 == "Q345B" || string_1 == "Q355B"))
						{
							goto IL_0027;
						}
					}
					else if (string_1 == "Q235B")
					{
						goto IL_0062;
					}
				}
				else if (c == 'C')
				{
					if (string_1 == "CCT38")
					{
						goto IL_0062;
					}
					if (string_1 == "CCT34")
					{
						input.FyMpa = 210.0;
						input.GammaM = 1.05;
					}
				}
				else if (c != 'M')
				{
					if (c == 'S' && string_1 == "SS400")
					{
						goto IL_0062;
					}
				}
				else if (string_1 == "SM490")
				{
					goto IL_0027;
				}
			}
		}
		goto IL_0186;
		IL_0062:
		input.FyMpa = 240.0;
		input.GammaM = 1.05;
		goto IL_0186;
		IL_0186:
		i2bxozApDFv();
		return;
		IL_0027:
		input.FyMpa = 345.0;
		input.GammaM = 1.05;
		goto IL_0186;
	}

	public void R4XxkiAbVtM(string string_1)
	{
		if (SelectedItem == null || string_1.StartsWith("--"))
		{
			return;
		}
		SteelBeamClass2Input input = SelectedItem.Input;
		input.SectionPresetName = string_1;
		string[] array = string_1.Replace("I", "").Trim().Split('x');
		if (array.Length == 4)
		{
			if (double.TryParse(array[0], out var result))
			{
				input.HeightMm = result;
			}
			if (double.TryParse(array[1], out var result2))
			{
				input.FlangeWidthMm = result2;
			}
			if (double.TryParse(array[2], out var result3))
			{
				input.WebThicknessMm = result3;
			}
			if (double.TryParse(array[3], out var result4))
			{
				input.FlangeThicknessMm = result4;
			}
		}
		i2bxozApDFv();
	}

	private bool Set<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			pJJxke8FnN3(propertyName);
			return true;
		}
		return false;
	}

	private void pJJxke8FnN3([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void gCExklCTLc7(object? sender, PropertyChangedEventArgs e)
	{
		pJJxke8FnN3("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void eRxxkMQTRXZ(object object_1)
	{
		i2bxozApDFv();
	}

	[CompilerGenerated]
	private bool BFexk9HYfC8(object object_1)
	{
		if (HasSelectedItem)
		{
			return !IsBusy;
		}
		return false;
	}

	[CompilerGenerated]
	private void j3Nxkx9nkTL(object object_1)
	{
		o6GxkVkUDB8();
	}

	[CompilerGenerated]
	private bool mQUxkmOSbf2(object object_1)
	{
		if (Items.Count <= 0)
		{
			return false;
		}
		return !IsBusy;
	}

	[CompilerGenerated]
	private void RaCxkj34Hdn(object object_1)
	{
		thnxkniSkkS();
	}

	[CompilerGenerated]
	private bool GAaxkNfNMrs(object object_1)
	{
		return !IsBusy;
	}

	[CompilerGenerated]
	private void QwDxkcBj8bf(object object_1)
	{
		a1Hxks01TTI();
	}

	[CompilerGenerated]
	private bool BNuxkTeUu0g(object object_1)
	{
		if (!HasSelectedItem)
		{
			return false;
		}
		return SelectedItem.Result != null;
	}

	[CompilerGenerated]
	private void U0Zxk3hUaC2(object object_1)
	{
		nTNxkHfoAbP();
	}

	[CompilerGenerated]
	private bool Gi5xkZgCBFB(object object_1)
	{
		if (!HasSelectedItem)
		{
			return false;
		}
		return SelectedItem.Result != null;
	}

	[CompilerGenerated]
	private void BBdxkP7TnqN(object object_1)
	{
		ySPxkUtyOgk();
	}

	[CompilerGenerated]
	private void PjtxkRRrw3k(object object_1)
	{
		tsxxkL8xJLi();
	}

	[CompilerGenerated]
	private bool OwaxkJcMMbS(object object_1)
	{
		if (!HasSelectedItem)
		{
			return false;
		}
		return Items.Count > 1;
	}

	[CompilerGenerated]
	private void HAnxkDBhWDn(object object_1)
	{
		Jqmxopr5Rtn();
	}

	[CompilerGenerated]
	private void IdCxkbmiLPm(object object_1)
	{
		foreach (SteelBeamClass2ComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = true;
		}
		pJJxke8FnN3("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void v9xxkv9tFYq(object object_1)
	{
		foreach (SteelBeamClass2ComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = false;
		}
		pJJxke8FnN3("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void uWlxkB0u9Ym(object object_1)
	{
		foreach (SteelBeamClass2ComboItem availableCombos in AvailableCombosList)
		{
			availableCombos.IsSelected = availableCombos.Name.IndexOf("ULS", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		pJJxke8FnN3("SelectedCombosSummary");
	}

	[CompilerGenerated]
	private void Fb1xkGPO3ti(object? sender, PropertyChangedEventArgs e)
	{
		pJJxke8FnN3("SelectedCombosSummary");
	}

	internal static bool ki0ViK63owE8oG79FseI()
	{
		return JAFJua6343kKNndGQ6Ck == null;
	}
}

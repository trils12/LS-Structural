using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public partial class PinnedBaseDesignWindow : BaseWindow, IComponentConnector
{
	private readonly PinnedBaseDesignViewModel b9Xx1v6Res7;

	private readonly DispatcherTimer WoTx1BZsC14 = new DispatcherTimer
	{
		Interval = TimeSpan.FromMilliseconds(150.0)
	};

	private readonly Action<PinnedBaseConnectionItem> Egax1GPAECX;

	private Point Mtvx1hdidvX;

	private double JXtx1wp9iXu = 40.0;

	private double htOx1QVcCa8 = 28.0;

	private double LEfx167GOcP = 1.0;

	private Vector3D f7Ux1rL5FbB;

	private object aGIx1XpmyWe;

	private object A6wx103Wojr;

	private object AxPx12cbRVw;

	private object R4gx1fSkS1s;

	private object EMux1IvTRA8;

	private object Halx1y9oRXf;

	private bool bA8x1S1ligN;

	private bool D8hx1W4CaZ8;

	private static object ulSgCy6cjabuZ1FfQ8VI;

	public PinnedBaseDesignWindow(PinnedBaseDesignViewModel pinnedBaseDesignViewModel_1, Action<PinnedBaseConnectionItem> action_2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		PinnedBaseDesignWindow BLDbBsjhgBV = this;
		InitializeComponent();
		b9Xx1v6Res7 = pinnedBaseDesignViewModel_1;
		Egax1GPAECX = action_2;
		DataContext = pinnedBaseDesignViewModel_1;
		s26xu0c51ns();
		WoTx1BZsC14.Tick += (object? sender, EventArgs e) =>
		{
			BLDbBsjhgBV.WoTx1BZsC14.Stop();
			BLDbBsjhgBV.I7BxuAYeARE();
		};
		pinnedBaseDesignViewModel_1.PreviewChanged += NnTxuXpfZvm;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			BLDbBsjhgBV.I7BxuAYeARE();
			BLDbBsjhgBV.iAFxufTR7vc();
		};
		((FrameworkElement)PreviewHost).SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			BLDbBsjhgBV.nTGxuklKd6U();
		};
		Closed += (object? sender, EventArgs e) =>
		{
			BLDbBsjhgBV.WoTx1BZsC14.Stop();
			pinnedBaseDesignViewModel_1.PreviewChanged -= BLDbBsjhgBV.NnTxuXpfZvm;
			pinnedBaseDesignViewModel_1.Dispose();
		};
	}

	private void NnTxuXpfZvm()
	{
		nTGxuklKd6U();
		iAFxufTR7vc();
	}

	private void s26xu0c51ns()
	{
		Group("Cột I/H (mm)", "ColumnName|Tên cột;Story|Tầng;HeightMm|H;FlangeWidthMm|B;WebThicknessMm|tw;FlangeThicknessMm|tf;IsTapered|Tiết diện đầu I cột vát", (StackPanel stackPanel_1) =>
		{
			aGIx1XpmyWe = sA6xu27LAeR(stackPanel_1, "Tiết diện mẫu", PinnedBasePresetCatalog.Sections);
			((Selector)aGIx1XpmyWe).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)aGIx1XpmyWe).SelectedItem != null)
				{
					PinnedBaseSectionPreset pinnedBaseSectionPreset = (PinnedBaseSectionPreset)((Selector)aGIx1XpmyWe).SelectedItem;
					if (pinnedBaseSectionPreset.Name != "-- Custom --")
					{
						PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
						input.SectionPresetName = pinnedBaseSectionPreset.Name;
						input.HeightMm = pinnedBaseSectionPreset.HeightMm;
						input.FlangeWidthMm = pinnedBaseSectionPreset.FlangeWidthMm;
						input.WebThicknessMm = pinnedBaseSectionPreset.WebThicknessMm;
						input.FlangeThicknessMm = pinnedBaseSectionPreset.FlangeThicknessMm;
					}
				}
			};
		});
		Group("Bản đế và vữa (mm)", "PlateLengthMm|Lp (phương H);PlateWidthMm|Bp (phương B);PlateThicknessMm|tp;IsEndMilled|Đầu cột phay tì;GroutThicknessMm|Lớp vữa;ForceOffsetZMm|Cao độ nút so với bản đế;MinPlateThicknessMm|tp tối thiểu cấu tạo");
		Group("Sườn bụng (mm)", "HasWebStiffener|Có sườn bụng;WebStiffenerCount|Số vị trí (mỗi vị trí 2 sườn);WebStiffenerSpacingMm|Bước vị trí dọc H;WebStiffenerThicknessMm|Dày sườn;WebStiffenerHeightMm|Cao sườn;WebStiffenerWidthMm|Vươn sườn");
		Group("Sườn cánh (mm)", "HasFlangeStiffener|Có sườn cánh;FlangeStiffenerCount|Số vị trí;FlangeStiffenerSpacingMm|Bước vị trí dọc B;FlangeStiffenerThicknessMm|Dày sườn;FlangeStiffenerHeightMm|Cao sườn;FlangeStiffenerWidthMm|Vươn sườn");
		Group("Bu lông neo (mm, MPa)", "AnchorType|Loại neo;BoltDiameterMm|Đường kính d;BoltAsaMm2|Diện tích ren Asa (mm²);AnchorFyMpa|fy neo;BoltCountX|Số neo X;BoltCountY|Số neo Y;BoltSpacingXMm|Bước neo X;BoltSpacingYMm|Bước neo Y;BoltHoleDiameterMm|Đường kính lỗ;EmbedmentDepthMm|Chiều sâu neo;FoundationEdgeDistanceMm|Trục neo tới mép móng;HasWasherPlate|Có bản đệm;WasherPlateThicknessMm|Dày bản đệm;BoltsCompressionSideCount|Số neo phía nén;LoadNature|Tính chất tải;LoadCyclesMillions|Số triệu chu kỳ;UseSp43ShearCheck|Cho phép cắt SP43 (bổ sung)", (StackPanel stackPanel_1) =>
		{
			R4gx1fSkS1s = sA6xu27LAeR(stackPanel_1, "Cỡ neo mẫu", PinnedBasePresetCatalog.BoltSizes);
			((Selector)R4gx1fSkS1s).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)R4gx1fSkS1s).SelectedItem != null)
				{
					PinnedBaseBoltSizePreset pinnedBaseBoltSizePreset2 = (PinnedBaseBoltSizePreset)((Selector)R4gx1fSkS1s).SelectedItem;
					PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
					input.BoltSizeName = pinnedBaseBoltSizePreset2.Name;
					input.BoltDiameterMm = pinnedBaseBoltSizePreset2.DiameterMm;
					input.BoltAsaMm2 = pinnedBaseBoltSizePreset2.AsaMm2;
					input.BoltHoleDiameterMm = pinnedBaseBoltSizePreset2.DiameterMm + 6.0;
				}
			};
			EMux1IvTRA8 = sA6xu27LAeR(stackPanel_1, "Thép neo mẫu", PinnedBasePresetCatalog.AnchorSteels);
			((Selector)EMux1IvTRA8).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)EMux1IvTRA8).SelectedItem != null)
				{
					PinnedBaseAnchorSteelPreset lSPQJvxSgVv1VMZ6OA93 = (PinnedBaseAnchorSteelPreset)((Selector)EMux1IvTRA8).SelectedItem;
					if (lSPQJvxSgVv1VMZ6OA93.Name != "-- Custom --")
					{
						PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
						input.AnchorSteelName = lSPQJvxSgVv1VMZ6OA93.Name;
						input.AnchorFyMpa = lSPQJvxSgVv1VMZ6OA93.FyMpa;
					}
				}
			};
		});
		Group("Then chống cắt (mm)", "HasShearKey|Có then;ShearKeyDirection|Hướng chống cắt;ShearKeyWidthMm|Bề rộng then;ShearKeyThicknessMm|Dày then;ShearKeyDepthMm|Sâu then từ dưới bản;ShearKeyWeldSizeMm|Hàn then;ShearKeyIgnoreFriction|Then chịu toàn bộ lực cắt");
		Group("Hàn", "WeldMethod|Công nghệ hàn;FwunMpa|fwun que hàn (MPa);WeldSizeFlangeMm|hf cánh (mm);WeldSizeWebMm|hf bụng (mm);WeldSizeStiffenerMm|hf sườn (mm)", (StackPanel stackPanel_1) =>
		{
			Halx1y9oRXf = sA6xu27LAeR(stackPanel_1, "Que hàn mẫu", PinnedBasePresetCatalog.WeldRods);
			((Selector)Halx1y9oRXf).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)Halx1y9oRXf).SelectedItem != null)
				{
					PinnedBaseWeldRodPreset pinnedBaseWeldRodPreset = (PinnedBaseWeldRodPreset)((Selector)Halx1y9oRXf).SelectedItem;
					if (pinnedBaseWeldRodPreset.Name != "-- Custom --")
					{
						PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
						input.WeldRodName = pinnedBaseWeldRodPreset.Name;
						input.FwunMpa = pinnedBaseWeldRodPreset.FwunMpa;
					}
				}
			};
		});
		Group("Vật liệu và hệ số", "FyMpa|fy thép (MPa);FuMpa|fu thép (MPa);GammaM|γm;GammaCColumn|γc cột;RbMpa|Rb bê tông (MPa);RbtMpa|Rbt bê tông (MPa);PsiBearing|ψ ép mặt;FoundationWidthMm|Bệ móng B (mm);FoundationLengthMm|Bệ móng L (mm);FrictionCoefficient|μ ma sát;GammaB|γb neo", (StackPanel stackPanel_1) =>
		{
			A6wx103Wojr = sA6xu27LAeR(stackPanel_1, "Thép mẫu", PinnedBasePresetCatalog.Materials);
			((Selector)A6wx103Wojr).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)A6wx103Wojr).SelectedItem != null)
				{
					PinnedBaseSteelPreset pinnedBaseSteelPreset2 = (PinnedBaseSteelPreset)((Selector)A6wx103Wojr).SelectedItem;
					if (pinnedBaseSteelPreset2.Name != "-- Custom --")
					{
						PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
						input.MaterialPresetName = pinnedBaseSteelPreset2.Name;
						input.FyMpa = pinnedBaseSteelPreset2.FyMpa;
						input.FuMpa = pinnedBaseSteelPreset2.FuMpa;
						input.GammaM = pinnedBaseSteelPreset2.GammaM;
					}
				}
			};
			AxPx12cbRVw = sA6xu27LAeR(stackPanel_1, "Bê tông mẫu", PinnedBasePresetCatalog.Concretes);
			((Selector)AxPx12cbRVw).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)AxPx12cbRVw).SelectedItem != null)
				{
					PinnedBaseConcretePreset pinnedBaseConcretePreset2 = (PinnedBaseConcretePreset)((Selector)AxPx12cbRVw).SelectedItem;
					if (pinnedBaseConcretePreset2.Name != "-- Custom --")
					{
						PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
						input.ConcreteName = pinnedBaseConcretePreset2.Name;
						input.RbMpa = pinnedBaseConcretePreset2.RbMpa;
						input.RbtMpa = pinnedBaseConcretePreset2.RbtMpa;
					}
				}
			};
		});
	}

	private ComboBox sA6xu27LAeR(Panel panel_0, string string_0, IEnumerable ienumerable_0)
	{
		Grid grid = new Grid
		{
			Margin = new Thickness(2.0, 3.0, 2.0, 3.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(190.0)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		TextBlock element = new TextBlock
		{
			Text = string_0,
			VerticalAlignment = VerticalAlignment.Center,
			TextWrapping = TextWrapping.Wrap,
			FontWeight = FontWeights.SemiBold,
			Foreground = (Brush)FindResource("TextSecondaryBrush")
		};
		Grid.SetColumn(element, 0);
		grid.Children.Add(element);
		ComboBox comboBox = new ComboBox
		{
			ItemsSource = ienumerable_0,
			DisplayMemberPath = "DisplayText",
			Height = 26.0,
			FontSize = 11.5,
			ToolTip = "Chọn mẫu để áp dụng nhanh; các thông số chi tiết bên dưới vẫn có thể chỉnh sửa."
		};
		Grid.SetColumn(comboBox, 1);
		grid.Children.Add(comboBox);
		panel_0.Children.Add(grid);
		return comboBox;
	}

	private void iAFxufTR7vc()
	{
		if (bA8x1S1ligN || b9Xx1v6Res7.Input == null)
		{
			return;
		}
		bA8x1S1ligN = true;
		try
		{
			PinnedBaseDesignInput BidbBNaAkia = b9Xx1v6Res7.Input;
			if (aGIx1XpmyWe != null)
			{
				PinnedBaseSectionPreset selectedItem = PinnedBasePresetCatalog.Sections.FirstOrDefault((PinnedBaseSectionPreset s) => s.Name == BidbBNaAkia.SectionPresetName) ?? PinnedBasePresetCatalog.Sections.FirstOrDefault((PinnedBaseSectionPreset s) => !(Math.Abs(s.HeightMm - BidbBNaAkia.HeightMm) >= 1.0) && Math.Abs(s.FlangeWidthMm - BidbBNaAkia.FlangeWidthMm) < 1.0 && Math.Abs(s.WebThicknessMm - BidbBNaAkia.WebThicknessMm) < 0.5 && Math.Abs(s.FlangeThicknessMm - BidbBNaAkia.FlangeThicknessMm) < 0.5) ?? PinnedBasePresetCatalog.Sections.FirstOrDefault((PinnedBaseSectionPreset s) => s.Name == "-- Custom --");
				((Selector)aGIx1XpmyWe).SelectedItem = selectedItem;
			}
			if (A6wx103Wojr != null)
			{
				PinnedBaseSteelPreset selectedItem2 = PinnedBasePresetCatalog.Materials.FirstOrDefault((PinnedBaseSteelPreset m) => m.Name == BidbBNaAkia.MaterialPresetName) ?? PinnedBasePresetCatalog.Materials.FirstOrDefault((PinnedBaseSteelPreset m) => Math.Abs(m.FyMpa - BidbBNaAkia.FyMpa) < 1.0) ?? PinnedBasePresetCatalog.Materials.FirstOrDefault((PinnedBaseSteelPreset m) => m.Name == "-- Custom --");
				((Selector)A6wx103Wojr).SelectedItem = selectedItem2;
			}
			if (AxPx12cbRVw != null)
			{
				PinnedBaseConcretePreset selectedItem3 = PinnedBasePresetCatalog.Concretes.FirstOrDefault((PinnedBaseConcretePreset c) => c.Name == BidbBNaAkia.ConcreteName) ?? PinnedBasePresetCatalog.Concretes.FirstOrDefault((PinnedBaseConcretePreset c) => Math.Abs(c.RbMpa - BidbBNaAkia.RbMpa) < 0.2) ?? PinnedBasePresetCatalog.Concretes.FirstOrDefault((PinnedBaseConcretePreset c) => c.Name == "-- Custom --");
				((Selector)AxPx12cbRVw).SelectedItem = selectedItem3;
			}
			if (R4gx1fSkS1s != null)
			{
				PinnedBaseBoltSizePreset selectedItem4 = PinnedBasePresetCatalog.BoltSizes.FirstOrDefault((PinnedBaseBoltSizePreset b) => b.Name == BidbBNaAkia.BoltSizeName || Math.Abs(b.DiameterMm - BidbBNaAkia.BoltDiameterMm) < 0.5) ?? PinnedBasePresetCatalog.BoltSizes.FirstOrDefault((PinnedBaseBoltSizePreset b) => b.DiameterMm == 20.0);
				((Selector)R4gx1fSkS1s).SelectedItem = selectedItem4;
			}
			if (EMux1IvTRA8 != null)
			{
				PinnedBaseAnchorSteelPreset selectedItem5 = PinnedBasePresetCatalog.AnchorSteels.FirstOrDefault((PinnedBaseAnchorSteelPreset a) => a.Name == BidbBNaAkia.AnchorSteelName) ?? PinnedBasePresetCatalog.AnchorSteels.FirstOrDefault((PinnedBaseAnchorSteelPreset a) => Math.Abs(a.FyMpa - BidbBNaAkia.AnchorFyMpa) < 1.0) ?? PinnedBasePresetCatalog.AnchorSteels.FirstOrDefault((PinnedBaseAnchorSteelPreset a) => a.Name == "-- Custom --");
				((Selector)EMux1IvTRA8).SelectedItem = selectedItem5;
			}
			if (Halx1y9oRXf != null)
			{
				PinnedBaseWeldRodPreset selectedItem6 = PinnedBasePresetCatalog.WeldRods.FirstOrDefault((PinnedBaseWeldRodPreset r) => r.Name == BidbBNaAkia.WeldRodName) ?? PinnedBasePresetCatalog.WeldRods.FirstOrDefault((PinnedBaseWeldRodPreset r) => Math.Abs(r.FwunMpa - BidbBNaAkia.FwunMpa) < 1.0) ?? PinnedBasePresetCatalog.WeldRods.FirstOrDefault((PinnedBaseWeldRodPreset r) => r.Name == "-- Custom --");
				((Selector)Halx1y9oRXf).SelectedItem = selectedItem6;
			}
		}
		finally
		{
			bA8x1S1ligN = false;
		}
	}

	private void Group(string title, string fields, Action<StackPanel> prependRows = null)
	{
		StackPanel stackPanel = new StackPanel();
		prependRows?.Invoke(stackPanel);
		string[] array = fields.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			PropertyInfo property = typeof(PinnedBaseDesignInput).GetProperty(array2[0]);
			Grid grid = new Grid
			{
				Margin = new Thickness(2.0, 3.0, 2.0, 3.0)
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(190.0)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition());
			grid.Children.Add(new TextBlock
			{
				Text = array2[1],
				TextWrapping = TextWrapping.Wrap,
				VerticalAlignment = VerticalAlignment.Center
			});
			Binding binding = new Binding(array2[0])
			{
				Mode = BindingMode.TwoWay,
				UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
				ValidatesOnExceptions = true
			};
			FrameworkElement frameworkElement;
			if (!(property.PropertyType == typeof(bool)))
			{
				if (!property.PropertyType.IsEnum)
				{
					frameworkElement = new TextBox
					{
						MinWidth = 70.0
					};
					frameworkElement.SetBinding(TextBox.TextProperty, binding);
				}
				else
				{
					ComboBox comboBox = new ComboBox
					{
						DisplayMemberPath = "DisplayName",
						SelectedValuePath = "Value"
					};
					if (array2[0] == "AnchorType")
					{
						comboBox.ItemsSource = PinnedBasePresetCatalog.AnchorTypes;
					}
					if (array2[0] == "LoadNature")
					{
						comboBox.ItemsSource = PinnedBasePresetCatalog.LoadNatures;
					}
					if (array2[0] == "WeldMethod")
					{
						comboBox.ItemsSource = PinnedBasePresetCatalog.WeldMethods;
					}
					if (array2[0] == "ShearKeyDirection")
					{
						comboBox.ItemsSource = PinnedBasePresetCatalog.ShearKeyDirections;
					}
					comboBox.SetBinding(Selector.SelectedValueProperty, binding);
					frameworkElement = comboBox;
				}
			}
			else
			{
				frameworkElement = new CheckBox();
				frameworkElement.SetBinding(ToggleButton.IsCheckedProperty, binding);
			}
			Grid.SetColumn(frameworkElement, 1);
			grid.Children.Add(frameworkElement);
			stackPanel.Children.Add(grid);
		}
		((Panel)InputFields).Children.Add(new Expander
		{
			Header = title,
			Content = stackPanel,
			IsExpanded = (((Panel)InputFields).Children.Count < 8),
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
		});
	}

	private void x5FxuInK3ay(Action action_2)
	{
		try
		{
			action_2();
		}
		catch (Exception ex)
		{
			b9Xx1v6Res7.Status = ex.Message;
		}
	}

	private bool J1TxuyIbhTg()
	{
		Keyboard.ClearFocus();
		if (!Forces.CommitEdit(DataGridEditingUnit.Cell, exitEditingMode: true) || !Forces.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true) || FMFxuSqN0P0((DependencyObject)(object)this))
		{
			b9Xx1v6Res7.Status = "Có ô nhập sai định dạng. Hãy sửa các ô viền đỏ trước khi tính hoặc lưu.";
			return false;
		}
		return true;
	}

	private static bool FMFxuSqN0P0(DependencyObject dependencyObject_0)
	{
		if (!Validation.GetHasError(dependencyObject_0))
		{
			for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject_0); i++)
			{
				if (FMFxuSqN0P0(VisualTreeHelper.GetChild(dependencyObject_0, i)))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private void IdCxuWkdxu9(object sender, RoutedEventArgs e)
	{
		PinnedBaseDesignInput input = new PinnedBaseDesignInput
		{
			ColumnName = "C" + (b9Xx1v6Res7.Items.Count + 1)
		};
		b9Xx1v6Res7.Add(input);
	}

	private void laZxu8CDOMT(object sender, RoutedEventArgs e)
	{
		b9Xx1v6Res7.xFhx57I3g1u();
	}

	private void qNwxu5mhdXB(object sender, RoutedEventArgs e)
	{
		if (b9Xx1v6Res7.Input != null)
		{
			int n = 1;
			while (b9Xx1v6Res7.Input.Combos.Any((PinnedBaseComboForce f) => f.ComboName == "TH" + n))
			{
				n++;
			}
			b9Xx1v6Res7.Input.Combos.Add(new PinnedBaseComboForce
			{
				ComboName = "TH" + n
			});
		}
	}

	private void LoadCombos(object sender, RoutedEventArgs e)
	{
		x5FxuInK3ay(() =>
		{
			List<string> list = PinnedBaseEtabsReader.cM2xunM2PEf();
			b9Xx1v6Res7.EtabsCombos.Clear();
			foreach (string item in list)
			{
				b9Xx1v6Res7.EtabsCombos.Add(new PinnedBaseEtabsComboItem
				{
					Name = item
				});
			}
			b9Xx1v6Res7.Status = "Tick các tổ hợp thành phần rồi chọn cột trong ETABS và bấm Lấy cột.";
		});
	}

	private void bErxuuL6jS4(object sender, RoutedEventArgs e)
	{
		x5FxuInK3ay(() =>
		{
			foreach (PinnedBaseDesignInput item in PinnedBaseEtabsReader.Y80xusvSw7a((from c in b9Xx1v6Res7.EtabsCombos
				where c.IsSelected
				select c.Name).ToList()))
			{
				b9Xx1v6Res7.Add(item);
			}
			b9Xx1v6Res7.Status = "Đã nạp đầu I. Kiểm tra trục local 2→X, 3→Y, mác thép và hình học liên kết trước khi tính.";
		});
	}

	private void z3exu1Mik3Q(object sender, RoutedEventArgs e)
	{
		x5FxuInK3ay(() =>
		{
			if (b9Xx1v6Res7.SelectedItem != null)
			{
				Egax1GPAECX(b9Xx1v6Res7.SelectedItem);
			}
		});
	}

	private void S7Fxu72dCUg(object sender, RoutedEventArgs e)
	{
		if (J1TxuyIbhTg())
		{
			b9Xx1v6Res7.AsEx5O2V68G();
		}
	}

	private void RCrxuOG8Fex(object sender, RoutedEventArgs e)
	{
		if (J1TxuyIbhTg())
		{
			b9Xx1v6Res7.Calculate(all: false);
		}
	}

	private void KPbxuqLUhGs(object sender, RoutedEventArgs e)
	{
		if (J1TxuyIbhTg())
		{
			b9Xx1v6Res7.Calculate(all: true);
		}
	}

	private void tvpxugF9Npv(object sender, RoutedEventArgs e)
	{
		x5FxuInK3ay(() =>
		{
			if (b9Xx1v6Res7.Input != null && J1TxuyIbhTg())
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Preset JSON|*.json",
					FileName = "ChanCotKhop.json"
				};
				if (saveFileDialog.ShowDialog(this) == true)
				{
					PinnedBaseDesignInput pinnedBaseDesignInput = b9Xx1v6Res7.Input.Clone();
					pinnedBaseDesignInput.Combos.Clear();
					File.WriteAllText(saveFileDialog.FileName, JsonConvert.SerializeObject(pinnedBaseDesignInput, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				}
			}
		});
	}

	private void cRoxua9kU9p(object sender, RoutedEventArgs e)
	{
		x5FxuInK3ay(() =>
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "Preset JSON|*.json"
			};
			if (openFileDialog.ShowDialog(this) == true)
			{
				PinnedBaseDesignInput pinnedBaseDesignInput = JsonConvert.DeserializeObject<PinnedBaseDesignInput>(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
				if (pinnedBaseDesignInput == null)
				{
					throw new InvalidOperationException("Preset rỗng.");
				}
				PinnedBaseCalculator.Id0x56wUO3l(pinnedBaseDesignInput);
				b9Xx1v6Res7.Add(pinnedBaseDesignInput);
			}
		});
	}

	private void et7xuKWOCPA(object sender, RoutedEventArgs e)
	{
		x5FxuInK3ay(() =>
		{
			if (!J1TxuyIbhTg() || b9Xx1v6Res7.Result == null)
			{
				b9Xx1v6Res7.Status = "Hãy kiểm toán lại trước khi xuất.";
			}
			else
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Thuyết minh HTML|*.html",
					FileName = "ChanCotKhop.html"
				};
				if (saveFileDialog.ShowDialog(this) == true)
				{
					I7BxuAYeARE();
					PinnedBaseHtmlReportExporter.Export(saveFileDialog.FileName, b9Xx1v6Res7.Input, b9Xx1v6Res7.Result, pFOx1Uw7HLP());
					Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
					{
						UseShellExecute = true
					});
				}
			}
		});
	}

	private void dg6xuEVrImO(object sender, RoutedEventArgs e)
	{
		x5FxuInK3ay(() =>
		{
			if (J1TxuyIbhTg() && b9Xx1v6Res7.Result != null)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "CSV Excel|*.csv",
					FileName = "ChanCotKhop.csv"
				};
				if (saveFileDialog.ShowDialog(this) == true)
				{
					PinnedBaseHtmlReportExporter.hblxuQRN3P1(saveFileDialog.FileName, b9Xx1v6Res7.Result);
				}
			}
		});
	}

	private void RCGxu4tsQ1j(object sender, RoutedEventArgs e)
	{
		x5FxuInK3ay(() =>
		{
			if (b9Xx1v6Res7.Result != null)
			{
				Clipboard.SetText(b9Xx1v6Res7.Result.FullExplanationText ?? "");
			}
		});
	}

	private void cjOxuoZJImD(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void nTGxuklKd6U()
	{
		WoTx1BZsC14.Stop();
		WoTx1BZsC14.Start();
	}

	private void I7BxuAYeARE()
	{
		Preview.Children.Clear();
		((Panel)DimensionOverlay).Children.Clear();
		if (b9Xx1v6Res7.Input == null)
		{
			return;
		}
		try
		{
			Model3DGroup content = PinnedBase3DPreviewBuilder.eX0xuP5xVvc(b9Xx1v6Res7.Input, (((ToggleButton)ShowPanels).IsChecked != true) ? null : b9Xx1v6Res7.Result, AwwxuFJc3BX("AccentBrush"), AwwxuFJc3BX("GoldBrush"), AwwxuFJc3BX("TextSecondaryBrush"));
			Preview.Children.Add(new ModelVisual3D
			{
				Content = content
			});
			double num = Math.Max(Math.Max(b9Xx1v6Res7.Input.PlateLengthMm, b9Xx1v6Res7.Input.PlateWidthMm), Math.Max(b9Xx1v6Res7.Input.HeightMm * 1.5, b9Xx1v6Res7.Input.EmbedmentDepthMm));
			double num2 = Math.Max(100.0, num) * 3.0 / LEfx167GOcP;
			double num3 = JXtx1wp9iXu * Math.PI / 180.0;
			double num4 = htOx1QVcCa8 * Math.PI / 180.0;
			Point3D point3D = new Point3D(f7Ux1rL5FbB.X, f7Ux1rL5FbB.Y, f7Ux1rL5FbB.Z);
			Point3D point3D2 = point3D + new Vector3D(num2 * Math.Cos(num4) * Math.Cos(num3), num2 * Math.Cos(num4) * Math.Sin(num3), num2 * Math.Sin(num4));
			Preview.Camera = new PerspectiveCamera(point3D2, point3D - point3D2, new Vector3D(0.0, 0.0, 1.0), 40.0)
			{
				NearPlaneDistance = 1.0,
				FarPlaneDistance = num2 + num * 10.0
			};
			if (((ToggleButton)ShowDimensions).IsChecked == true)
			{
				PinnedBase3DPreviewBuilder.eAhxuD4lcKI((Canvas)DimensionOverlay, (PerspectiveCamera)Preview.Camera, b9Xx1v6Res7.Input, AwwxuFJc3BX("TextPrimaryBrush"), ((FrameworkElement)PreviewHost).ActualWidth, ((FrameworkElement)PreviewHost).ActualHeight);
			}
			r3YxuYNZg1K();
		}
		catch (Exception ex)
		{
			b9Xx1v6Res7.Status = "Preview: " + ex.Message;
		}
	}

	private Color AwwxuFJc3BX(string string_0)
	{
		return ((SolidColorBrush)FindResource(string_0)).Color;
	}

	private void r3YxuYNZg1K()
	{
		PinnedBase3DPreviewBuilder.Ftyxuvg5Duj((Canvas)PanelCanvas, b9Xx1v6Res7.Input, b9Xx1v6Res7.Result, AwwxuFJc3BX("AccentBrush"), AwwxuFJc3BX("GoldBrush"));
	}

	private void PBfxudXWLUY(object sender, SizeChangedEventArgs e)
	{
		if (b9Xx1v6Res7 != null)
		{
			r3YxuYNZg1K();
		}
	}

	private void xuVxupj5ckg(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl { SelectedIndex: 2 })
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(r3YxuYNZg1K), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private void UFSxuttX2A6(object sender, RoutedEventArgs e)
	{
		nTGxuklKd6U();
	}

	private void wQCxuzlNBnS(object sender, RoutedEventArgs e)
	{
		LEfx167GOcP = 1.0;
		f7Ux1rL5FbB = default;
		JXtx1wp9iXu = 40.0;
		htOx1QVcCa8 = 28.0;
		I7BxuAYeARE();
	}

	private void Jm3x1Vdirer(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Mtvx1hdidvX = e.GetPosition((IInputElement)PreviewHost);
		((UIElement)PreviewHost).CaptureMouse();
	}

	private void qubx1nO0AQN(object sender, MouseButtonEventArgs e)
	{
		((UIElement)PreviewHost).ReleaseMouseCapture();
	}

	private void gFUx1shKMKA(object sender, MouseEventArgs e)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!((UIElement)PreviewHost).IsMouseCaptured)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)PreviewHost);
		Vector val = position - Mtvx1hdidvX;
		Mtvx1hdidvX = position;
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			if (Preview.Camera is PerspectiveCamera perspectiveCamera)
			{
				Vector3D vector3D = Vector3D.CrossProduct(perspectiveCamera.LookDirection, perspectiveCamera.UpDirection);
				vector3D.Normalize();
				Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, perspectiveCamera.LookDirection);
				vector3D2.Normalize();
				f7Ux1rL5FbB += (-vector3D * val.X + vector3D2 * val.Y) * perspectiveCamera.LookDirection.Length / Math.Max(200.0, ((FrameworkElement)PreviewHost).ActualHeight);
			}
		}
		else
		{
			JXtx1wp9iXu -= val.X * 0.5;
			htOx1QVcCa8 = Math.Max(-80.0, Math.Min(80.0, htOx1QVcCa8 + val.Y * 0.5));
		}
		I7BxuAYeARE();
	}

	private void dFUx1H1s2t4(object sender, MouseWheelEventArgs e)
	{
		LEfx167GOcP = Math.Max(0.2, Math.Min(6.0, LEfx167GOcP * ((e.Delta <= 0) ? (930.0 / 1023.0) : 1.1)));
		I7BxuAYeARE();
		e.Handled = true;
	}

	private byte[] pFOx1Uw7HLP()
	{
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(Math.Max(1, (int)((FrameworkElement)PreviewHost).ActualWidth * 2), Math.Max(1, (int)((FrameworkElement)PreviewHost).ActualHeight * 2), 192.0, 192.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render((Visual)PreviewHost);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using MemoryStream memoryStream = new MemoryStream();
		pngBitmapEncoder.Save(memoryStream);
		return memoryStream.ToArray();
	}

	private void Yi8x1LnfNLn(object sender, RoutedEventArgs e)
	{
		x5FxuInK3ay(() =>
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "PNG|*.png",
				FileName = "ChanCotKhop.png"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				File.WriteAllBytes(saveFileDialog.FileName, pFOx1Uw7HLP());
			}
		});
	}


	[CompilerGenerated]
	private void TwGx1CCE9MU(StackPanel stackPanel_1)
	{
		aGIx1XpmyWe = sA6xu27LAeR(stackPanel_1, "Tiết diện mẫu", PinnedBasePresetCatalog.Sections);
		((Selector)aGIx1XpmyWe).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)aGIx1XpmyWe).SelectedItem != null)
			{
				PinnedBaseSectionPreset pinnedBaseSectionPreset = (PinnedBaseSectionPreset)((Selector)aGIx1XpmyWe).SelectedItem;
				if (pinnedBaseSectionPreset.Name != "-- Custom --")
				{
					PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
					input.SectionPresetName = pinnedBaseSectionPreset.Name;
					input.HeightMm = pinnedBaseSectionPreset.HeightMm;
					input.FlangeWidthMm = pinnedBaseSectionPreset.FlangeWidthMm;
					input.WebThicknessMm = pinnedBaseSectionPreset.WebThicknessMm;
					input.FlangeThicknessMm = pinnedBaseSectionPreset.FlangeThicknessMm;
				}
			}
		};
	}

	[CompilerGenerated]
	private void wtDx1isjVBU(object sender, SelectionChangedEventArgs e)
	{
		if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)aGIx1XpmyWe).SelectedItem != null)
		{
			PinnedBaseSectionPreset pinnedBaseSectionPreset = (PinnedBaseSectionPreset)((Selector)aGIx1XpmyWe).SelectedItem;
			if (pinnedBaseSectionPreset.Name != "-- Custom --")
			{
				PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
				input.SectionPresetName = pinnedBaseSectionPreset.Name;
				input.HeightMm = pinnedBaseSectionPreset.HeightMm;
				input.FlangeWidthMm = pinnedBaseSectionPreset.FlangeWidthMm;
				input.WebThicknessMm = pinnedBaseSectionPreset.WebThicknessMm;
				input.FlangeThicknessMm = pinnedBaseSectionPreset.FlangeThicknessMm;
			}
		}
	}

	[CompilerGenerated]
	private void Q8Gx1eRXDjU(StackPanel stackPanel_1)
	{
		R4gx1fSkS1s = sA6xu27LAeR(stackPanel_1, "Cỡ neo mẫu", PinnedBasePresetCatalog.BoltSizes);
		((Selector)R4gx1fSkS1s).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)R4gx1fSkS1s).SelectedItem != null)
			{
				PinnedBaseBoltSizePreset pinnedBaseBoltSizePreset2 = (PinnedBaseBoltSizePreset)((Selector)R4gx1fSkS1s).SelectedItem;
				PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
				input.BoltSizeName = pinnedBaseBoltSizePreset2.Name;
				input.BoltDiameterMm = pinnedBaseBoltSizePreset2.DiameterMm;
				input.BoltAsaMm2 = pinnedBaseBoltSizePreset2.AsaMm2;
				input.BoltHoleDiameterMm = pinnedBaseBoltSizePreset2.DiameterMm + 6.0;
			}
		};
		EMux1IvTRA8 = sA6xu27LAeR(stackPanel_1, "Thép neo mẫu", PinnedBasePresetCatalog.AnchorSteels);
		((Selector)EMux1IvTRA8).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)EMux1IvTRA8).SelectedItem != null)
			{
				PinnedBaseAnchorSteelPreset lSPQJvxSgVv1VMZ6OA93 = (PinnedBaseAnchorSteelPreset)((Selector)EMux1IvTRA8).SelectedItem;
				if (lSPQJvxSgVv1VMZ6OA93.Name != "-- Custom --")
				{
					PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
					input.AnchorSteelName = lSPQJvxSgVv1VMZ6OA93.Name;
					input.AnchorFyMpa = lSPQJvxSgVv1VMZ6OA93.FyMpa;
				}
			}
		};
	}

	[CompilerGenerated]
	private void CTTx1l6wBTh(object sender, SelectionChangedEventArgs e)
	{
		if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)R4gx1fSkS1s).SelectedItem != null)
		{
			PinnedBaseBoltSizePreset pinnedBaseBoltSizePreset2 = (PinnedBaseBoltSizePreset)((Selector)R4gx1fSkS1s).SelectedItem;
			PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
			input.BoltSizeName = pinnedBaseBoltSizePreset2.Name;
			input.BoltDiameterMm = pinnedBaseBoltSizePreset2.DiameterMm;
			input.BoltAsaMm2 = pinnedBaseBoltSizePreset2.AsaMm2;
			input.BoltHoleDiameterMm = pinnedBaseBoltSizePreset2.DiameterMm + 6.0;
		}
	}

	[CompilerGenerated]
	private void TGpx1MJegqF(object sender, SelectionChangedEventArgs e)
	{
		if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)EMux1IvTRA8).SelectedItem != null)
		{
			PinnedBaseAnchorSteelPreset lSPQJvxSgVv1VMZ6OA93 = (PinnedBaseAnchorSteelPreset)((Selector)EMux1IvTRA8).SelectedItem;
			if (lSPQJvxSgVv1VMZ6OA93.Name != "-- Custom --")
			{
				PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
				input.AnchorSteelName = lSPQJvxSgVv1VMZ6OA93.Name;
				input.AnchorFyMpa = lSPQJvxSgVv1VMZ6OA93.FyMpa;
			}
		}
	}

	[CompilerGenerated]
	private void SxQx19BHEVi(StackPanel stackPanel_1)
	{
		Halx1y9oRXf = sA6xu27LAeR(stackPanel_1, "Que hàn mẫu", PinnedBasePresetCatalog.WeldRods);
		((Selector)Halx1y9oRXf).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)Halx1y9oRXf).SelectedItem != null)
			{
				PinnedBaseWeldRodPreset pinnedBaseWeldRodPreset = (PinnedBaseWeldRodPreset)((Selector)Halx1y9oRXf).SelectedItem;
				if (pinnedBaseWeldRodPreset.Name != "-- Custom --")
				{
					PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
					input.WeldRodName = pinnedBaseWeldRodPreset.Name;
					input.FwunMpa = pinnedBaseWeldRodPreset.FwunMpa;
				}
			}
		};
	}

	[CompilerGenerated]
	private void TLWx1xVTG8t(object sender, SelectionChangedEventArgs e)
	{
		if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)Halx1y9oRXf).SelectedItem != null)
		{
			PinnedBaseWeldRodPreset pinnedBaseWeldRodPreset = (PinnedBaseWeldRodPreset)((Selector)Halx1y9oRXf).SelectedItem;
			if (pinnedBaseWeldRodPreset.Name != "-- Custom --")
			{
				PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
				input.WeldRodName = pinnedBaseWeldRodPreset.Name;
				input.FwunMpa = pinnedBaseWeldRodPreset.FwunMpa;
			}
		}
	}

	[CompilerGenerated]
	private void df9x1mv5jnu(StackPanel stackPanel_1)
	{
		A6wx103Wojr = sA6xu27LAeR(stackPanel_1, "Thép mẫu", PinnedBasePresetCatalog.Materials);
		((Selector)A6wx103Wojr).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)A6wx103Wojr).SelectedItem != null)
			{
				PinnedBaseSteelPreset pinnedBaseSteelPreset2 = (PinnedBaseSteelPreset)((Selector)A6wx103Wojr).SelectedItem;
				if (pinnedBaseSteelPreset2.Name != "-- Custom --")
				{
					PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
					input.MaterialPresetName = pinnedBaseSteelPreset2.Name;
					input.FyMpa = pinnedBaseSteelPreset2.FyMpa;
					input.FuMpa = pinnedBaseSteelPreset2.FuMpa;
					input.GammaM = pinnedBaseSteelPreset2.GammaM;
				}
			}
		};
		AxPx12cbRVw = sA6xu27LAeR(stackPanel_1, "Bê tông mẫu", PinnedBasePresetCatalog.Concretes);
		((Selector)AxPx12cbRVw).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)AxPx12cbRVw).SelectedItem != null)
			{
				PinnedBaseConcretePreset pinnedBaseConcretePreset2 = (PinnedBaseConcretePreset)((Selector)AxPx12cbRVw).SelectedItem;
				if (pinnedBaseConcretePreset2.Name != "-- Custom --")
				{
					PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
					input.ConcreteName = pinnedBaseConcretePreset2.Name;
					input.RbMpa = pinnedBaseConcretePreset2.RbMpa;
					input.RbtMpa = pinnedBaseConcretePreset2.RbtMpa;
				}
			}
		};
	}

	[CompilerGenerated]
	private void CQ9x1jZoEgp(object sender, SelectionChangedEventArgs e)
	{
		if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)A6wx103Wojr).SelectedItem != null)
		{
			PinnedBaseSteelPreset pinnedBaseSteelPreset2 = (PinnedBaseSteelPreset)((Selector)A6wx103Wojr).SelectedItem;
			if (pinnedBaseSteelPreset2.Name != "-- Custom --")
			{
				PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
				input.MaterialPresetName = pinnedBaseSteelPreset2.Name;
				input.FyMpa = pinnedBaseSteelPreset2.FyMpa;
				input.FuMpa = pinnedBaseSteelPreset2.FuMpa;
				input.GammaM = pinnedBaseSteelPreset2.GammaM;
			}
		}
	}

	[CompilerGenerated]
	private void yDPx1NsbQ7U(object sender, SelectionChangedEventArgs e)
	{
		if (!bA8x1S1ligN && b9Xx1v6Res7.Input != null && ((Selector)AxPx12cbRVw).SelectedItem != null)
		{
			PinnedBaseConcretePreset pinnedBaseConcretePreset2 = (PinnedBaseConcretePreset)((Selector)AxPx12cbRVw).SelectedItem;
			if (pinnedBaseConcretePreset2.Name != "-- Custom --")
			{
				PinnedBaseDesignInput input = b9Xx1v6Res7.Input;
				input.ConcreteName = pinnedBaseConcretePreset2.Name;
				input.RbMpa = pinnedBaseConcretePreset2.RbMpa;
				input.RbtMpa = pinnedBaseConcretePreset2.RbtMpa;
			}
		}
	}

	[CompilerGenerated]
	private void FKGx1c7t0Fa()
	{
		List<string> list = PinnedBaseEtabsReader.cM2xunM2PEf();
		b9Xx1v6Res7.EtabsCombos.Clear();
		foreach (string item in list)
		{
			b9Xx1v6Res7.EtabsCombos.Add(new PinnedBaseEtabsComboItem
			{
				Name = item
			});
		}
		b9Xx1v6Res7.Status = "Tick các tổ hợp thành phần rồi chọn cột trong ETABS và bấm Lấy cột.";
	}

	[CompilerGenerated]
	private void nEpx1TbkQ6r()
	{
		foreach (PinnedBaseDesignInput item in PinnedBaseEtabsReader.Y80xusvSw7a((from c in b9Xx1v6Res7.EtabsCombos
			where c.IsSelected
			select c.Name).ToList()))
		{
			b9Xx1v6Res7.Add(item);
		}
		b9Xx1v6Res7.Status = "Đã nạp đầu I. Kiểm tra trục local 2→X, 3→Y, mác thép và hình học liên kết trước khi tính.";
	}

	[CompilerGenerated]
	private void r0Fx13QiUDU()
	{
		if (b9Xx1v6Res7.SelectedItem != null)
		{
			Egax1GPAECX(b9Xx1v6Res7.SelectedItem);
		}
	}

	[CompilerGenerated]
	private void GLAx1Z7YgPx()
	{
		if (b9Xx1v6Res7.Input != null && J1TxuyIbhTg())
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Preset JSON|*.json",
				FileName = "ChanCotKhop.json"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				PinnedBaseDesignInput pinnedBaseDesignInput = b9Xx1v6Res7.Input.Clone();
				pinnedBaseDesignInput.Combos.Clear();
				File.WriteAllText(saveFileDialog.FileName, JsonConvert.SerializeObject(pinnedBaseDesignInput, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
		}
	}

	[CompilerGenerated]
	private void Y17x1PcWMRp()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Preset JSON|*.json"
		};
		if (openFileDialog.ShowDialog(this) == true)
		{
			PinnedBaseDesignInput pinnedBaseDesignInput = JsonConvert.DeserializeObject<PinnedBaseDesignInput>(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
			if (pinnedBaseDesignInput == null)
			{
				throw new InvalidOperationException("Preset rỗng.");
			}
			PinnedBaseCalculator.Id0x56wUO3l(pinnedBaseDesignInput);
			b9Xx1v6Res7.Add(pinnedBaseDesignInput);
		}
	}

	[CompilerGenerated]
	private void Wafx1R1duK5()
	{
		if (!J1TxuyIbhTg() || b9Xx1v6Res7.Result == null)
		{
			b9Xx1v6Res7.Status = "Hãy kiểm toán lại trước khi xuất.";
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Thuyết minh HTML|*.html",
			FileName = "ChanCotKhop.html"
		};
		if (saveFileDialog.ShowDialog(this) == true)
		{
			I7BxuAYeARE();
			PinnedBaseHtmlReportExporter.Export(saveFileDialog.FileName, b9Xx1v6Res7.Input, b9Xx1v6Res7.Result, pFOx1Uw7HLP());
			Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
			{
				UseShellExecute = true
			});
		}
	}

	[CompilerGenerated]
	private void XUIx1JtxN5q()
	{
		if (J1TxuyIbhTg() && b9Xx1v6Res7.Result != null)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "CSV Excel|*.csv",
				FileName = "ChanCotKhop.csv"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				PinnedBaseHtmlReportExporter.hblxuQRN3P1(saveFileDialog.FileName, b9Xx1v6Res7.Result);
			}
		}
	}

	[CompilerGenerated]
	private void CBZx1DNyeMe()
	{
		if (b9Xx1v6Res7.Result != null)
		{
			Clipboard.SetText(b9Xx1v6Res7.Result.FullExplanationText ?? "");
		}
	}

	[CompilerGenerated]
	private void i5Yx1by9ARL()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "PNG|*.png",
			FileName = "ChanCotKhop.png"
		};
		if (saveFileDialog.ShowDialog(this) == true)
		{
			File.WriteAllBytes(saveFileDialog.FileName, pFOx1Uw7HLP());
		}
	}

	internal static bool skEcLR6cNpf4bhnIXulb()
	{
		return ulSgCy6cjabuZ1FfQ8VI == null;
	}
}

using System;
using System.CodeDom.Compiler;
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

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public partial class FixedBaseDesignWindow : BaseWindow, IComponentConnector
{
	private readonly FixedBaseDesignViewModel b25xSni21eX;

	private readonly DispatcherTimer RRZxSsbZ3O9 = new DispatcherTimer
	{
		Interval = TimeSpan.FromMilliseconds(150.0)
	};

	private Point n6JxSHvW0mD;

	private double DGZxSUNUWuF = 40.0;

	private double HUsxSLbvQNF = 28.0;

	private double qj3xSCSICey = 1.0;

	private Vector3D jwGxSiDApMD;

	private object t2qxSeWMmcE;

	private object T92xSlx8XWh;

	private object qxuxSMdW9nF;

	private object TDHxS9jhlNx;

	private object KioxSxOKevt;

	private object HLtxSmphIyb;

	private bool TRMxSjkSusk;

	private bool dM4xSN3SGik;

	private static object ILRFL16jf2jNfYlIb7hC;

	public FixedBaseDesignWindow(FixedBaseDesignViewModel fixedBaseDesignViewModel_1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		FixedBaseDesignWindow n4kbbsbiikW = this;
		InitializeComponent();
		b25xSni21eX = fixedBaseDesignViewModel_1;
		DataContext = fixedBaseDesignViewModel_1;
		vgsxymeXZxH();
		RRZxSsbZ3O9.Tick += (object? sender, EventArgs e) =>
		{
			n4kbbsbiikW.RRZxSsbZ3O9.Stop();
			n4kbbsbiikW.fXUxyrGXxh3();
		};
		fixedBaseDesignViewModel_1.PreviewChanged += zQ6xyxUAp5s;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			n4kbbsbiikW.fXUxyrGXxh3();
			n4kbbsbiikW.apIxycGAGRH();
		};
		((FrameworkElement)PreviewHost).SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			n4kbbsbiikW.mKlxy60ZBG1();
		};
		Closed += (object? sender, EventArgs e) =>
		{
			n4kbbsbiikW.RRZxSsbZ3O9.Stop();
			fixedBaseDesignViewModel_1.PreviewChanged -= n4kbbsbiikW.zQ6xyxUAp5s;
			fixedBaseDesignViewModel_1.Dispose();
		};
	}

	private void zQ6xyxUAp5s()
	{
		mKlxy60ZBG1();
		apIxycGAGRH();
	}

	private void vgsxymeXZxH()
	{
		((Panel)InputFields).Children.Clear();
		Group("1. Cột I/H (mm)", "ColumnName|Tên cột;Story|Tầng;HeightMm|H;FlangeWidthMm|B;WebThicknessMm|tw;FlangeThicknessMm|tf;IsTapered|Tiết diện vát", (StackPanel stackPanel_1) =>
		{
			t2qxSeWMmcE = RdDxyjFI7oP(stackPanel_1, "Tiết diện mẫu", b25xSni21eX.SectionPresets);
			((Selector)t2qxSeWMmcE).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)t2qxSeWMmcE).SelectedItem != null)
				{
					FixedBaseSectionPreset fixedBaseSectionPreset2 = (FixedBaseSectionPreset)((Selector)t2qxSeWMmcE).SelectedItem;
					FixedBaseDesignInput input = b25xSni21eX.Input;
					input.SectionPresetName = fixedBaseSectionPreset2.Name;
					input.HeightMm = fixedBaseSectionPreset2.HeightMm;
					input.FlangeWidthMm = fixedBaseSectionPreset2.FlangeWidthMm;
					input.WebThicknessMm = fixedBaseSectionPreset2.WebThicknessMm;
					input.FlangeThicknessMm = fixedBaseSectionPreset2.FlangeThicknessMm;
				}
			};
		});
		Group("2. Bản đế và vữa (mm)", "PlateLengthMm|Lp (phương uốn M);PlateWidthMm|Bp (phương B cột);PlateThicknessMm|tp;IsEndMilled|Đầu cột phay tì;GroutThicknessMm|Lớp vữa đệm;ForceOffsetZMm|Cao độ nút Z offset");
		Group("3. Sườn cánh (Dầm đế) (mm)", "HasFlangeStiffener|Có sườn cánh;FlangeStiffenerCount|Số sườn mỗi cánh;FlangeStiffenerSpacingMm|Bước sườn;FlangeStiffenerThicknessMm|Dày sườn;FlangeStiffenerHeightMm|Cao sườn;FlangeStiffenerWidthMm|Vươn sườn;FlangeStiffenerWeldSizeMm|hf hàn sườn");
		Group("4. Sườn bụng (mm)", "HasWebStiffener|Có sườn bụng;WebStiffenerCount|Số vị trí;WebStiffenerSpacingMm|Bước sườn;WebStiffenerThicknessMm|Dày sườn;WebStiffenerHeightMm|Cao sườn;WebStiffenerWidthMm|Vươn sườn");
		Group("5. Bu lông neo (mm, MPa)", "AnchorType|Loại neo;BoltCountPerSide|Số neo mỗi bên;BoltRowCountPerSide|Số hàng neo mỗi bên;BoltRow1OffsetMm|Vị trí hàng 1 (từ tim);BoltRow2OffsetMm|Vị trí hàng 2 (từ tim);BoltSpacingTransverseMm|Bước neo ngang;BoltDiameterMm|Đường kính d;BoltAsaMm2|Diện tích ren Asa;AnchorFyMpa|fy neo;BoltHoleDiameterMm|Đường kính lỗ;EmbedmentDepthMm|Chiều sâu neo;FoundationEdgeDistanceMm|Neo tới mép móng;HasWasherPlate|Có bản đệm;WasherPlateThicknessMm|Dày bản đệm;LoadNature|Tính chất tải", (StackPanel stackPanel_1) =>
		{
			TDHxS9jhlNx = RdDxyjFI7oP(stackPanel_1, "Cỡ neo mẫu", b25xSni21eX.BoltSizePresets);
			((Selector)TDHxS9jhlNx).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)TDHxS9jhlNx).SelectedItem != null)
				{
					FixedBaseBoltSizePreset fixedBaseBoltSizePreset = (FixedBaseBoltSizePreset)((Selector)TDHxS9jhlNx).SelectedItem;
					FixedBaseDesignInput input = b25xSni21eX.Input;
					input.BoltSizeName = fixedBaseBoltSizePreset.Name;
					input.BoltDiameterMm = fixedBaseBoltSizePreset.DiameterMm;
					input.BoltAsaMm2 = fixedBaseBoltSizePreset.AsaMm2;
					input.BoltHoleDiameterMm = fixedBaseBoltSizePreset.DiameterMm + 6.0;
				}
			};
			KioxSxOKevt = RdDxyjFI7oP(stackPanel_1, "Thép neo mẫu", b25xSni21eX.AnchorSteelPresets);
			((Selector)KioxSxOKevt).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)KioxSxOKevt).SelectedItem != null)
				{
					FixedBaseAnchorSteelPreset fixedBaseAnchorSteelPreset = (FixedBaseAnchorSteelPreset)((Selector)KioxSxOKevt).SelectedItem;
					FixedBaseDesignInput input = b25xSni21eX.Input;
					input.AnchorSteelName = fixedBaseAnchorSteelPreset.Name;
					input.AnchorFyMpa = fixedBaseAnchorSteelPreset.FyMpa;
				}
			};
		});
		Group("6. Then chống cắt (mm)", "HasShearKey|Có then cắt;ShearKeyDirection|Hướng chống cắt;ShearKeyWidthMm|Bề rộng then;ShearKeyThicknessMm|Dày then;ShearKeyDepthMm|Sâu then từ dưới bản;ShearKeyWeldSizeMm|Hàn then;ShearKeyIgnoreFriction|Then chịu toàn bộ lực cắt");
		Group("7. Hàn cột - bản đế", "WeldMethod|Công nghệ hàn;FwunMpa|fwun que hàn (MPa);WeldSizeFlangeMm|hf cánh (mm);WeldSizeWebMm|hf bụng (mm);WeldSizeStiffenerMm|hf sườn (mm)", (StackPanel stackPanel_1) =>
		{
			HLtxSmphIyb = RdDxyjFI7oP(stackPanel_1, "Que hàn mẫu", b25xSni21eX.WeldRodPresets);
			((Selector)HLtxSmphIyb).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)HLtxSmphIyb).SelectedItem != null)
				{
					FixedBaseWeldRodPreset fixedBaseWeldRodPreset = (FixedBaseWeldRodPreset)((Selector)HLtxSmphIyb).SelectedItem;
					FixedBaseDesignInput input = b25xSni21eX.Input;
					input.WeldRodName = fixedBaseWeldRodPreset.Name;
					input.FwunMpa = fixedBaseWeldRodPreset.FwunMpa;
				}
			};
		});
		Group("8. Vật liệu & Bê tông móng", "FyMpa|fy thép (MPa);FuMpa|fu thép (MPa);GammaM|γm;GammaCColumn|γc cột;RbMpa|Rb bê tông (MPa);RbtMpa|Rbt bê tông (MPa);PsiBearing|ψ ép mặt móng;RBlocMpa|R_b,loc ép mặt;FoundationWidthMm|Bệ móng B (mm);FoundationLengthMm|Bệ móng L (mm)", (StackPanel stackPanel_1) =>
		{
			T92xSlx8XWh = RdDxyjFI7oP(stackPanel_1, "Thép mẫu", b25xSni21eX.MaterialPresets);
			((Selector)T92xSlx8XWh).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)T92xSlx8XWh).SelectedItem != null)
				{
					FixedBaseSteelPreset fixedBaseSteelPreset2 = (FixedBaseSteelPreset)((Selector)T92xSlx8XWh).SelectedItem;
					FixedBaseDesignInput input = b25xSni21eX.Input;
					input.MaterialPresetName = fixedBaseSteelPreset2.Name;
					input.FyMpa = fixedBaseSteelPreset2.FyMpa;
					input.FuMpa = fixedBaseSteelPreset2.FuMpa;
					input.GammaM = fixedBaseSteelPreset2.GammaM;
				}
			};
			qxuxSMdW9nF = RdDxyjFI7oP(stackPanel_1, "Bê tông mẫu", b25xSni21eX.ConcretePresets);
			((Selector)qxuxSMdW9nF).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)qxuxSMdW9nF).SelectedItem != null)
				{
					FixedBaseConcretePreset fixedBaseConcretePreset2 = (FixedBaseConcretePreset)((Selector)qxuxSMdW9nF).SelectedItem;
					FixedBaseDesignInput input = b25xSni21eX.Input;
					input.ConcreteName = fixedBaseConcretePreset2.Name;
					input.RbMpa = fixedBaseConcretePreset2.RbMpa;
					input.RbtMpa = fixedBaseConcretePreset2.RbtMpa;
				}
			};
		});
	}

	private void Group(string title, string fields, Action<StackPanel> prependRows = null)
	{
		StackPanel stackPanel = new StackPanel();
		prependRows?.Invoke(stackPanel);
		string[] array = fields.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			PropertyInfo property = typeof(FixedBaseDesignInput).GetProperty(array2[0]);
			if (property == null)
			{
				continue;
			}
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
				VerticalAlignment = VerticalAlignment.Center,
				FontSize = 11.0
			});
			Binding binding = new Binding(array2[0])
			{
				Mode = BindingMode.TwoWay,
				UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
			};
			FrameworkElement frameworkElement;
			if (!(property.PropertyType == typeof(bool)))
			{
				if (!property.PropertyType.IsEnum)
				{
					frameworkElement = new TextBox
					{
						MinWidth = 70.0,
						Height = 22.0,
						FontSize = 11.0,
						VerticalContentAlignment = VerticalAlignment.Center
					};
					frameworkElement.SetBinding(TextBox.TextProperty, binding);
				}
				else
				{
					ComboBox comboBox = new ComboBox();
					comboBox.ItemsSource = Enum.GetValues(property.PropertyType);
					comboBox.SetBinding(Selector.SelectedItemProperty, binding);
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
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
			FontWeight = FontWeights.SemiBold
		});
	}

	private ComboBox RdDxyjFI7oP<T>(StackPanel stackPanel_1, string string_0, IEnumerable<T> ienumerable_0)
	{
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
			Text = string_0,
			Foreground = (Brush)FindResource("AccentBrush"),
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center,
			FontSize = 11.0
		});
		ComboBox comboBox = new ComboBox
		{
			DisplayMemberPath = "DisplayText",
			ItemsSource = ienumerable_0,
			Height = 24.0
		};
		Grid.SetColumn(comboBox, 1);
		grid.Children.Add(comboBox);
		stackPanel_1.Children.Add(grid);
		return comboBox;
	}

	private void apIxycGAGRH()
	{
		FixedBaseDesignInput xcEbbMUbG18 = b25xSni21eX.Input;
		if (xcEbbMUbG18 == null || TRMxSjkSusk)
		{
			return;
		}
		TRMxSjkSusk = true;
		try
		{
			if (t2qxSeWMmcE != null)
			{
				((Selector)t2qxSeWMmcE).SelectedItem = b25xSni21eX.SectionPresets.FirstOrDefault((FixedBaseSectionPreset s) => s.Name == xcEbbMUbG18.SectionPresetName);
			}
			if (T92xSlx8XWh != null)
			{
				((Selector)T92xSlx8XWh).SelectedItem = b25xSni21eX.MaterialPresets.FirstOrDefault((FixedBaseSteelPreset m) => m.Name == xcEbbMUbG18.MaterialPresetName);
			}
			if (qxuxSMdW9nF != null)
			{
				((Selector)qxuxSMdW9nF).SelectedItem = b25xSni21eX.ConcretePresets.FirstOrDefault((FixedBaseConcretePreset c) => c.Name == xcEbbMUbG18.ConcreteName);
			}
			if (TDHxS9jhlNx != null)
			{
				((Selector)TDHxS9jhlNx).SelectedItem = b25xSni21eX.BoltSizePresets.FirstOrDefault((FixedBaseBoltSizePreset b) => b.Name == xcEbbMUbG18.BoltSizeName);
			}
			if (KioxSxOKevt != null)
			{
				((Selector)KioxSxOKevt).SelectedItem = b25xSni21eX.AnchorSteelPresets.FirstOrDefault((FixedBaseAnchorSteelPreset a) => a.Name == xcEbbMUbG18.AnchorSteelName);
			}
			if (HLtxSmphIyb != null)
			{
				((Selector)HLtxSmphIyb).SelectedItem = b25xSni21eX.WeldRodPresets.FirstOrDefault((FixedBaseWeldRodPreset w) => w.Name == xcEbbMUbG18.WeldRodName);
			}
		}
		finally
		{
			TRMxSjkSusk = false;
		}
	}

	private void nP0xyTCQU8D(Action action_1)
	{
		try
		{
			action_1();
		}
		catch (Exception ex)
		{
			b25xSni21eX.Status = "Lỗi: " + ex.Message;
		}
	}

	private void ml2xy376yFq(object sender, RoutedEventArgs e)
	{
		FixedBaseDesignInput input = new FixedBaseDesignInput
		{
			ColumnName = "C" + (b25xSni21eX.Items.Count + 1)
		};
		b25xSni21eX.Add(input);
	}

	private void iZVxyZ7DoH1(object sender, RoutedEventArgs e)
	{
		b25xSni21eX.uorxIZQAoIy();
	}

	private void TiQxyPYJJml(object sender, RoutedEventArgs e)
	{
		b25xSni21eX.FqBxIPLShDd();
	}

	private void GZWxyR544vW(object sender, RoutedEventArgs e)
	{
		b25xSni21eX.Calculate(all: false);
	}

	private void CRCxyJlV6vj(object sender, RoutedEventArgs e)
	{
		b25xSni21eX.Calculate(all: true);
	}

	private void QWwxyDSUdSA(object sender, RoutedEventArgs e)
	{
		if (b25xSni21eX.Input != null)
		{
			int n = 1;
			while (b25xSni21eX.Input.Combos.Any((FixedBaseComboForce f) => f.ComboName == "TH" + n))
			{
				n++;
			}
			FixedBaseComboForce item = new FixedBaseComboForce
			{
				ComboName = "TH" + n,
				AxialKn = 100.0,
				ShearXKn = 20.0,
				MomentXKnm = 30.0
			};
			b25xSni21eX.Input.Combos.Add(item);
			b25xSni21eX.zSrxIRyDBgm();
		}
	}

	private void LoadCombos(object sender, RoutedEventArgs e)
	{
		nP0xyTCQU8D(() =>
		{
			List<string> list = FixedBaseEtabsReader.Ap7xIOqHef1();
			b25xSni21eX.EtabsCombos.Clear();
			foreach (string item in list)
			{
				b25xSni21eX.EtabsCombos.Add(new FixedBaseEtabsComboItem
				{
					Name = item,
					IsSelected = true
				});
			}
			b25xSni21eX.Status = $"Đã tải {list.Count} tổ hợp từ ETABS. Tick các tổ hợp cần kiểm toán và bấm Lấy từ ETABS.";
		});
	}

	private void rOoxyb8lbGh(object sender, RoutedEventArgs e)
	{
		nP0xyTCQU8D(() =>
		{
			List<FixedBaseConnectionItem> list = FixedBaseEtabsReader.xUBxIq4HpVV((from c in b25xSni21eX.EtabsCombos
				where c.IsSelected
				select c.Name).ToList());
			if (list.Count <= 0)
			{
				b25xSni21eX.Status = "Không tìm thấy chân cột I/H nào được chọn trong ETABS.";
			}
			else
			{
				b25xSni21eX.Items.Clear();
				foreach (FixedBaseConnectionItem item in list)
				{
					b25xSni21eX.ewyxI3QlnoV(item.Input, item.CurrentForce);
				}
				b25xSni21eX.Status = $"Đã nạp {list.Count} chân cột từ ETABS thành công.";
			}
		});
	}

	private void DFxxyvfdJ7X(object sender, RoutedEventArgs e)
	{
		nP0xyTCQU8D(() =>
		{
			if (b25xSni21eX.Output != null)
			{
				Clipboard.SetText(b25xSni21eX.Output.FullExplanationText ?? "");
				b25xSni21eX.Status = "Đã sao chép thuyết minh vào Clipboard.";
			}
		});
	}

	private void uACxyBE4cUq(object sender, RoutedEventArgs e)
	{
		nP0xyTCQU8D(() =>
		{
			if (b25xSni21eX.Input != null && b25xSni21eX.Output != null)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Thuyết minh HTML|*.html",
					FileName = "ThuyetMinh_ChanCotNgam_" + b25xSni21eX.Input.ColumnName + ".html"
				};
				if (saveFileDialog.ShowDialog(this) == true)
				{
					byte[] byte_ = COgxyuW1ko8();
					FixedBaseHtmlReportExporter.GCwxyiBVAur(saveFileDialog.FileName, b25xSni21eX.Input, b25xSni21eX.Output, b25xSni21eX.CurrentForce, byte_);
					b25xSni21eX.Status = "Đã xuất thuyết minh HTML thành công: " + saveFileDialog.FileName;
					Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
					{
						UseShellExecute = true
					});
				}
			}
		});
	}

	private void U4uxyGIhPPO(object sender, RoutedEventArgs e)
	{
		nP0xyTCQU8D(() =>
		{
			if (b25xSni21eX.Output != null)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Bảng kiểm toán CSV (Excel)|*.csv",
					FileName = "BangKiemToan_ChanCotNgam_" + b25xSni21eX.Input?.ColumnName + ".csv"
				};
				if (saveFileDialog.ShowDialog(this) == true)
				{
					FixedBaseHtmlReportExporter.cE1xyeCybFA(saveFileDialog.FileName, b25xSni21eX.Input, b25xSni21eX.Output);
					b25xSni21eX.Status = "Đã xuất bảng kiểm toán CSV thành công: " + saveFileDialog.FileName;
				}
			}
		});
	}

	private void EyuxyhJbULQ(object sender, RoutedEventArgs e)
	{
		nP0xyTCQU8D(() =>
		{
			if (b25xSni21eX.Input != null)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Preset JSON|*.json",
					FileName = "ChanCotNgam_" + b25xSni21eX.Input.ColumnName + ".json"
				};
				if (saveFileDialog.ShowDialog(this) == true)
				{
					FixedBaseDesignInput value = b25xSni21eX.Input.Clone();
					File.WriteAllText(saveFileDialog.FileName, JsonConvert.SerializeObject(value, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					b25xSni21eX.Status = "Đã lưu preset: " + saveFileDialog.FileName;
				}
			}
		});
	}

	private void M1fxywqrVlq(object sender, RoutedEventArgs e)
	{
		nP0xyTCQU8D(() =>
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "Preset JSON|*.json"
			};
			if (openFileDialog.ShowDialog(this) == true)
			{
				FixedBaseDesignInput fixedBaseDesignInput = JsonConvert.DeserializeObject<FixedBaseDesignInput>(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
				if (fixedBaseDesignInput == null)
				{
					throw new InvalidOperationException("Preset rỗng.");
				}
				b25xSni21eX.Add(fixedBaseDesignInput);
				b25xSni21eX.Status = "Đã nạp preset từ " + openFileDialog.FileName;
			}
		});
	}

	private void zkJxyQWP7Uk(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void mKlxy60ZBG1()
	{
		RRZxSsbZ3O9.Stop();
		RRZxSsbZ3O9.Start();
	}

	private void fXUxyrGXxh3()
	{
		Preview.Children.Clear();
		((Panel)DimensionOverlay).Children.Clear();
		if (b25xSni21eX.Input == null)
		{
			return;
		}
		try
		{
			Color color_ = PDYxyXHL40S("AccentBrush");
			Color color_2 = PDYxyXHL40S("GoldBrush");
			Color color_3 = Color.FromRgb(120, 130, 140);
			Model3DGroup content = FixedBase3DPreviewBuilder.oO8xIz7KbOT(b25xSni21eX.Input, b25xSni21eX.Output, color_, color_2, color_3);
			Preview.Children.Add(new ModelVisual3D
			{
				Content = content
			});
			double num = Math.Max(Math.Max(b25xSni21eX.Input.PlateLengthMm, b25xSni21eX.Input.PlateWidthMm), Math.Max(b25xSni21eX.Input.HeightMm * 1.5, b25xSni21eX.Input.EmbedmentDepthMm));
			double num2 = Math.Max(120.0, num) * 3.2 / qj3xSCSICey;
			double num3 = DGZxSUNUWuF * Math.PI / 180.0;
			double num4 = HUsxSLbvQNF * Math.PI / 180.0;
			Point3D point3D = new Point3D(jwGxSiDApMD.X, jwGxSiDApMD.Y, jwGxSiDApMD.Z);
			Point3D point3D2 = point3D + new Vector3D(num2 * Math.Cos(num4) * Math.Cos(num3), num2 * Math.Cos(num4) * Math.Sin(num3), num2 * Math.Sin(num4));
			Preview.Camera = new PerspectiveCamera(point3D2, point3D - point3D2, new Vector3D(0.0, 0.0, 1.0), 40.0)
			{
				NearPlaneDistance = 1.0,
				FarPlaneDistance = num2 + num * 12.0
			};
			object showDimensions = ShowDimensions;
			if (showDimensions != null && ((ToggleButton)showDimensions).IsChecked == true)
			{
				FixedBase3DPreviewBuilder.EgAxyHr5FKH((Canvas)DimensionOverlay, (PerspectiveCamera)Preview.Camera, b25xSni21eX.Input, PDYxyXHL40S("TextPrimaryBrush"), ((FrameworkElement)PreviewHost).ActualWidth, ((FrameworkElement)PreviewHost).ActualHeight);
			}
			g2Cxy0vOgXm();
		}
		catch (Exception ex)
		{
			b25xSni21eX.Status = "Preview lỗi: " + ex.Message;
		}
	}

	private Color PDYxyXHL40S(string string_0)
	{
		if (!(FindResource(string_0) is SolidColorBrush solidColorBrush))
		{
			return Colors.DodgerBlue;
		}
		return solidColorBrush.Color;
	}

	private void g2Cxy0vOgXm()
	{
		if (PanelCanvas != null && b25xSni21eX.Input != null)
		{
			FixedBase3DPreviewBuilder.tWExyUqtmpe(PanelCanvas, b25xSni21eX.Input, b25xSni21eX.Output, PDYxyXHL40S("AccentBrush"), PDYxyXHL40S("GoldBrush"));
		}
	}

	private void Hx7xy2bdMBF(object sender, SizeChangedEventArgs e)
	{
		g2Cxy0vOgXm();
	}

	private void rTwxyfTXvRi(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl { SelectedIndex: 2 })
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(g2Cxy0vOgXm), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private void uBIxyIejxyT(object sender, RoutedEventArgs e)
	{
		mKlxy60ZBG1();
	}

	private void adwxyyw1UwF(object sender, RoutedEventArgs e)
	{
		qj3xSCSICey = 1.0;
		jwGxSiDApMD = default;
		DGZxSUNUWuF = 40.0;
		HUsxSLbvQNF = 28.0;
		fXUxyrGXxh3();
	}

	private void PpBxySIyO03(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		n6JxSHvW0mD = e.GetPosition((IInputElement)PreviewHost);
		((UIElement)PreviewHost).CaptureMouse();
	}

	private void WuSxyWmvVY7(object sender, MouseButtonEventArgs e)
	{
		((UIElement)PreviewHost).ReleaseMouseCapture();
	}

	private void aWLxy8R4Wbp(object sender, MouseEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!((UIElement)PreviewHost).IsMouseCaptured)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)PreviewHost);
		Vector val = position - n6JxSHvW0mD;
		n6JxSHvW0mD = position;
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			if (Preview.Camera is PerspectiveCamera perspectiveCamera)
			{
				Vector3D vector3D = Vector3D.CrossProduct(perspectiveCamera.LookDirection, perspectiveCamera.UpDirection);
				vector3D.Normalize();
				Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, perspectiveCamera.LookDirection);
				vector3D2.Normalize();
				jwGxSiDApMD += (-vector3D * val.X + vector3D2 * val.Y) * perspectiveCamera.LookDirection.Length / Math.Max(200.0, ((FrameworkElement)PreviewHost).ActualHeight);
			}
		}
		else
		{
			DGZxSUNUWuF -= val.X * 0.5;
			HUsxSLbvQNF = Math.Max(-80.0, Math.Min(80.0, HUsxSLbvQNF + val.Y * 0.5));
		}
		fXUxyrGXxh3();
	}

	private void jwjxy5maibS(object sender, MouseWheelEventArgs e)
	{
		qj3xSCSICey = Math.Max(0.2, Math.Min(6.0, qj3xSCSICey * ((e.Delta <= 0) ? (930.0 / 1023.0) : 1.1)));
		fXUxyrGXxh3();
		e.Handled = true;
	}

	private byte[] COgxyuW1ko8()
	{
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(Math.Max(1, (int)((FrameworkElement)PreviewHost).ActualWidth * 2), Math.Max(1, (int)((FrameworkElement)PreviewHost).ActualHeight * 2), 192.0, 192.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render((Visual)PreviewHost);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using MemoryStream memoryStream = new MemoryStream();
		pngBitmapEncoder.Save(memoryStream);
		return memoryStream.ToArray();
	}

	private void hK9xy1U0TB8(object sender, RoutedEventArgs e)
	{
		nP0xyTCQU8D(() =>
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "PNG Image|*.png",
				FileName = "ChanCotNgam_" + b25xSni21eX.Input?.ColumnName + ".png"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				File.WriteAllBytes(saveFileDialog.FileName, COgxyuW1ko8());
				b25xSni21eX.Status = "Đã lưu ảnh 3D thành công: " + saveFileDialog.FileName;
			}
		});
	}


	[CompilerGenerated]
	private void dndxy7Xpe6D(StackPanel stackPanel_1)
	{
		t2qxSeWMmcE = RdDxyjFI7oP(stackPanel_1, "Tiết diện mẫu", b25xSni21eX.SectionPresets);
		((Selector)t2qxSeWMmcE).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)t2qxSeWMmcE).SelectedItem != null)
			{
				FixedBaseSectionPreset fixedBaseSectionPreset2 = (FixedBaseSectionPreset)((Selector)t2qxSeWMmcE).SelectedItem;
				FixedBaseDesignInput input = b25xSni21eX.Input;
				input.SectionPresetName = fixedBaseSectionPreset2.Name;
				input.HeightMm = fixedBaseSectionPreset2.HeightMm;
				input.FlangeWidthMm = fixedBaseSectionPreset2.FlangeWidthMm;
				input.WebThicknessMm = fixedBaseSectionPreset2.WebThicknessMm;
				input.FlangeThicknessMm = fixedBaseSectionPreset2.FlangeThicknessMm;
			}
		};
	}

	[CompilerGenerated]
	private void BmJxyOX14cO(object sender, SelectionChangedEventArgs e)
	{
		if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)t2qxSeWMmcE).SelectedItem != null)
		{
			FixedBaseSectionPreset fixedBaseSectionPreset2 = (FixedBaseSectionPreset)((Selector)t2qxSeWMmcE).SelectedItem;
			FixedBaseDesignInput input = b25xSni21eX.Input;
			input.SectionPresetName = fixedBaseSectionPreset2.Name;
			input.HeightMm = fixedBaseSectionPreset2.HeightMm;
			input.FlangeWidthMm = fixedBaseSectionPreset2.FlangeWidthMm;
			input.WebThicknessMm = fixedBaseSectionPreset2.WebThicknessMm;
			input.FlangeThicknessMm = fixedBaseSectionPreset2.FlangeThicknessMm;
		}
	}

	[CompilerGenerated]
	private void y8UxyqD5NxH(StackPanel stackPanel_1)
	{
		TDHxS9jhlNx = RdDxyjFI7oP(stackPanel_1, "Cỡ neo mẫu", b25xSni21eX.BoltSizePresets);
		((Selector)TDHxS9jhlNx).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)TDHxS9jhlNx).SelectedItem != null)
			{
				FixedBaseBoltSizePreset fixedBaseBoltSizePreset = (FixedBaseBoltSizePreset)((Selector)TDHxS9jhlNx).SelectedItem;
				FixedBaseDesignInput input = b25xSni21eX.Input;
				input.BoltSizeName = fixedBaseBoltSizePreset.Name;
				input.BoltDiameterMm = fixedBaseBoltSizePreset.DiameterMm;
				input.BoltAsaMm2 = fixedBaseBoltSizePreset.AsaMm2;
				input.BoltHoleDiameterMm = fixedBaseBoltSizePreset.DiameterMm + 6.0;
			}
		};
		KioxSxOKevt = RdDxyjFI7oP(stackPanel_1, "Thép neo mẫu", b25xSni21eX.AnchorSteelPresets);
		((Selector)KioxSxOKevt).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)KioxSxOKevt).SelectedItem != null)
			{
				FixedBaseAnchorSteelPreset fixedBaseAnchorSteelPreset = (FixedBaseAnchorSteelPreset)((Selector)KioxSxOKevt).SelectedItem;
				FixedBaseDesignInput input = b25xSni21eX.Input;
				input.AnchorSteelName = fixedBaseAnchorSteelPreset.Name;
				input.AnchorFyMpa = fixedBaseAnchorSteelPreset.FyMpa;
			}
		};
	}

	[CompilerGenerated]
	private void SyqxygET3Jv(object sender, SelectionChangedEventArgs e)
	{
		if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)TDHxS9jhlNx).SelectedItem != null)
		{
			FixedBaseBoltSizePreset fixedBaseBoltSizePreset = (FixedBaseBoltSizePreset)((Selector)TDHxS9jhlNx).SelectedItem;
			FixedBaseDesignInput input = b25xSni21eX.Input;
			input.BoltSizeName = fixedBaseBoltSizePreset.Name;
			input.BoltDiameterMm = fixedBaseBoltSizePreset.DiameterMm;
			input.BoltAsaMm2 = fixedBaseBoltSizePreset.AsaMm2;
			input.BoltHoleDiameterMm = fixedBaseBoltSizePreset.DiameterMm + 6.0;
		}
	}

	[CompilerGenerated]
	private void sCWxyakFoFL(object sender, SelectionChangedEventArgs e)
	{
		if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)KioxSxOKevt).SelectedItem != null)
		{
			FixedBaseAnchorSteelPreset fixedBaseAnchorSteelPreset = (FixedBaseAnchorSteelPreset)((Selector)KioxSxOKevt).SelectedItem;
			FixedBaseDesignInput input = b25xSni21eX.Input;
			input.AnchorSteelName = fixedBaseAnchorSteelPreset.Name;
			input.AnchorFyMpa = fixedBaseAnchorSteelPreset.FyMpa;
		}
	}

	[CompilerGenerated]
	private void QWXxyK7L2h6(StackPanel stackPanel_1)
	{
		HLtxSmphIyb = RdDxyjFI7oP(stackPanel_1, "Que hàn mẫu", b25xSni21eX.WeldRodPresets);
		((Selector)HLtxSmphIyb).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)HLtxSmphIyb).SelectedItem != null)
			{
				FixedBaseWeldRodPreset fixedBaseWeldRodPreset = (FixedBaseWeldRodPreset)((Selector)HLtxSmphIyb).SelectedItem;
				FixedBaseDesignInput input = b25xSni21eX.Input;
				input.WeldRodName = fixedBaseWeldRodPreset.Name;
				input.FwunMpa = fixedBaseWeldRodPreset.FwunMpa;
			}
		};
	}

	[CompilerGenerated]
	private void ShQxyEKuncO(object sender, SelectionChangedEventArgs e)
	{
		if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)HLtxSmphIyb).SelectedItem != null)
		{
			FixedBaseWeldRodPreset fixedBaseWeldRodPreset = (FixedBaseWeldRodPreset)((Selector)HLtxSmphIyb).SelectedItem;
			FixedBaseDesignInput input = b25xSni21eX.Input;
			input.WeldRodName = fixedBaseWeldRodPreset.Name;
			input.FwunMpa = fixedBaseWeldRodPreset.FwunMpa;
		}
	}

	[CompilerGenerated]
	private void TwQxy4EbB0t(StackPanel stackPanel_1)
	{
		T92xSlx8XWh = RdDxyjFI7oP(stackPanel_1, "Thép mẫu", b25xSni21eX.MaterialPresets);
		((Selector)T92xSlx8XWh).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)T92xSlx8XWh).SelectedItem != null)
			{
				FixedBaseSteelPreset fixedBaseSteelPreset2 = (FixedBaseSteelPreset)((Selector)T92xSlx8XWh).SelectedItem;
				FixedBaseDesignInput input = b25xSni21eX.Input;
				input.MaterialPresetName = fixedBaseSteelPreset2.Name;
				input.FyMpa = fixedBaseSteelPreset2.FyMpa;
				input.FuMpa = fixedBaseSteelPreset2.FuMpa;
				input.GammaM = fixedBaseSteelPreset2.GammaM;
			}
		};
		qxuxSMdW9nF = RdDxyjFI7oP(stackPanel_1, "Bê tông mẫu", b25xSni21eX.ConcretePresets);
		((Selector)qxuxSMdW9nF).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)qxuxSMdW9nF).SelectedItem != null)
			{
				FixedBaseConcretePreset fixedBaseConcretePreset2 = (FixedBaseConcretePreset)((Selector)qxuxSMdW9nF).SelectedItem;
				FixedBaseDesignInput input = b25xSni21eX.Input;
				input.ConcreteName = fixedBaseConcretePreset2.Name;
				input.RbMpa = fixedBaseConcretePreset2.RbMpa;
				input.RbtMpa = fixedBaseConcretePreset2.RbtMpa;
			}
		};
	}

	[CompilerGenerated]
	private void rtHxyoW67yO(object sender, SelectionChangedEventArgs e)
	{
		if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)T92xSlx8XWh).SelectedItem != null)
		{
			FixedBaseSteelPreset fixedBaseSteelPreset2 = (FixedBaseSteelPreset)((Selector)T92xSlx8XWh).SelectedItem;
			FixedBaseDesignInput input = b25xSni21eX.Input;
			input.MaterialPresetName = fixedBaseSteelPreset2.Name;
			input.FyMpa = fixedBaseSteelPreset2.FyMpa;
			input.FuMpa = fixedBaseSteelPreset2.FuMpa;
			input.GammaM = fixedBaseSteelPreset2.GammaM;
		}
	}

	[CompilerGenerated]
	private void ltyxykJibSw(object sender, SelectionChangedEventArgs e)
	{
		if (!TRMxSjkSusk && b25xSni21eX.Input != null && ((Selector)qxuxSMdW9nF).SelectedItem != null)
		{
			FixedBaseConcretePreset fixedBaseConcretePreset2 = (FixedBaseConcretePreset)((Selector)qxuxSMdW9nF).SelectedItem;
			FixedBaseDesignInput input = b25xSni21eX.Input;
			input.ConcreteName = fixedBaseConcretePreset2.Name;
			input.RbMpa = fixedBaseConcretePreset2.RbMpa;
			input.RbtMpa = fixedBaseConcretePreset2.RbtMpa;
		}
	}

	[CompilerGenerated]
	private void FsDxyAjm9Zw()
	{
		List<string> list = FixedBaseEtabsReader.Ap7xIOqHef1();
		b25xSni21eX.EtabsCombos.Clear();
		foreach (string item in list)
		{
			b25xSni21eX.EtabsCombos.Add(new FixedBaseEtabsComboItem
			{
				Name = item,
				IsSelected = true
			});
		}
		b25xSni21eX.Status = $"Đã tải {list.Count} tổ hợp từ ETABS. Tick các tổ hợp cần kiểm toán và bấm Lấy từ ETABS.";
	}

	[CompilerGenerated]
	private void heNxyF9IsAb()
	{
		List<FixedBaseConnectionItem> list = FixedBaseEtabsReader.xUBxIq4HpVV((from c in b25xSni21eX.EtabsCombos
			where c.IsSelected
			select c.Name).ToList());
		if (list.Count <= 0)
		{
			b25xSni21eX.Status = "Không tìm thấy chân cột I/H nào được chọn trong ETABS.";
			return;
		}
		b25xSni21eX.Items.Clear();
		foreach (FixedBaseConnectionItem item in list)
		{
			b25xSni21eX.ewyxI3QlnoV(item.Input, item.CurrentForce);
		}
		b25xSni21eX.Status = $"Đã nạp {list.Count} chân cột từ ETABS thành công.";
	}

	[CompilerGenerated]
	private void lSKxyYDotnY()
	{
		if (b25xSni21eX.Output != null)
		{
			Clipboard.SetText(b25xSni21eX.Output.FullExplanationText ?? "");
			b25xSni21eX.Status = "Đã sao chép thuyết minh vào Clipboard.";
		}
	}

	[CompilerGenerated]
	private void HMSxydk763w()
	{
		if (b25xSni21eX.Input != null && b25xSni21eX.Output != null)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Thuyết minh HTML|*.html",
				FileName = "ThuyetMinh_ChanCotNgam_" + b25xSni21eX.Input.ColumnName + ".html"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				byte[] byte_ = COgxyuW1ko8();
				FixedBaseHtmlReportExporter.GCwxyiBVAur(saveFileDialog.FileName, b25xSni21eX.Input, b25xSni21eX.Output, b25xSni21eX.CurrentForce, byte_);
				b25xSni21eX.Status = "Đã xuất thuyết minh HTML thành công: " + saveFileDialog.FileName;
				Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
				{
					UseShellExecute = true
				});
			}
		}
	}

	[CompilerGenerated]
	private void o6lxypP72KA()
	{
		if (b25xSni21eX.Output != null)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Bảng kiểm toán CSV (Excel)|*.csv",
				FileName = "BangKiemToan_ChanCotNgam_" + b25xSni21eX.Input?.ColumnName + ".csv"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				FixedBaseHtmlReportExporter.cE1xyeCybFA(saveFileDialog.FileName, b25xSni21eX.Input, b25xSni21eX.Output);
				b25xSni21eX.Status = "Đã xuất bảng kiểm toán CSV thành công: " + saveFileDialog.FileName;
			}
		}
	}

	[CompilerGenerated]
	private void AnAxytwm2km()
	{
		if (b25xSni21eX.Input != null)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Preset JSON|*.json",
				FileName = "ChanCotNgam_" + b25xSni21eX.Input.ColumnName + ".json"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				FixedBaseDesignInput value = b25xSni21eX.Input.Clone();
				File.WriteAllText(saveFileDialog.FileName, JsonConvert.SerializeObject(value, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				b25xSni21eX.Status = "Đã lưu preset: " + saveFileDialog.FileName;
			}
		}
	}

	[CompilerGenerated]
	private void a1CxyzvBp1K()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Preset JSON|*.json"
		};
		if (openFileDialog.ShowDialog(this) == true)
		{
			FixedBaseDesignInput fixedBaseDesignInput = JsonConvert.DeserializeObject<FixedBaseDesignInput>(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
			if (fixedBaseDesignInput == null)
			{
				throw new InvalidOperationException("Preset rỗng.");
			}
			b25xSni21eX.Add(fixedBaseDesignInput);
			b25xSni21eX.Status = "Đã nạp preset từ " + openFileDialog.FileName;
		}
	}

	[CompilerGenerated]
	private void GN8xSV4x3Mk()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "PNG Image|*.png",
			FileName = "ChanCotNgam_" + b25xSni21eX.Input?.ColumnName + ".png"
		};
		if (saveFileDialog.ShowDialog(this) == true)
		{
			File.WriteAllBytes(saveFileDialog.FileName, COgxyuW1ko8());
			b25xSni21eX.Status = "Đã lưu ảnh 3D thành công: " + saveFileDialog.FileName;
		}
	}

	internal static bool ejwO4T6jIapucn1HoxSx()
	{
		return ILRFL16jf2jNfYlIb7hC == null;
	}
}

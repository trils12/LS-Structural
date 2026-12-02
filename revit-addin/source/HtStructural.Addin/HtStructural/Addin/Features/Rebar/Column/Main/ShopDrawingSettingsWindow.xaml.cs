using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public partial class ShopDrawingSettingsWindow : BaseWindow, IComponentConnector
{
	private class umWbSd3QAWUNpdmbt51M
	{
		public string Rtv3QFRtLj5;

		public string fKW3QYlHNDl;

		public ComboBox fsN3Qd6XF3o;

		public Border t0L3QpPN5R4;

		public TextBlock OKv3QtrcZL0;

		public Border Gc23QzpkUtJ;

		public TextBox eKC36Vpsvok;

		public ComboBox bFW36ntBtir;

		private static object jaWykqr4OOrGOWXcZ6mU;

		internal static bool GXuy1Pr4qsU6qv6TmK7C()
		{
			return jaWykqr4OOrGOWXcZ6mU == null;
		}
	}

	private DrawingStyleSettings P5VswtIgpXw;

	private readonly Dictionary<string, TextBox> EUUswzU7yQu = new Dictionary<string, TextBox>();

	private readonly Dictionary<string, bool> x2KsQV4T1gJ = new Dictionary<string, bool>();

	private readonly List<umWbSd3QAWUNpdmbt51M> iAjsQnQ2SG7 = new List<umWbSd3QAWUNpdmbt51M>();

	private bool Rr3sQssewBH = true;

	private static readonly string[] EGBsQHutmWf;

	private bool rrYsQU6pl4J;

	private static object PmbgxrwMnNww961PdVx1;

	public ShopDrawingSettingsWindow()
	{
		InitializeComponent();
		skPswWBcLVT();
		Rr3sQssewBH = false;
	}

	private void skPswWBcLVT()
	{
		Rr3sQssewBH = true;
		DrawingStyleSettings current = DrawingStyleStorage.Current;
		P5VswtIgpXw = new DrawingStyleSettings
		{
			TextMm = current.TextMm,
			OneLayoutPerFrame = current.OneLayoutPerFrame,
			SeparateScheduleFrame = current.SeparateScheduleFrame,
			Scales = current.Scales.ToDictionary((KeyValuePair<string, double[]> k) => k.Key, (KeyValuePair<string, double[]> v) => (double[])v.Value.Clone()),
			BlockOver = new Dictionary<string, double>(current.BlockOver),
			Layers = current.Layers.ToDictionary((KeyValuePair<string, List<object>> k) => k.Key, (KeyValuePair<string, List<object>> v) => new List<object>(v.Value))
		};
		((TextBox)TxtPaperTextMm).Text = P5VswtIgpXw.TextMm.ToString("0.00", CultureInfo.InvariantCulture);
		((Selector)CboScheduleMode).SelectedIndex = (P5VswtIgpXw.SeparateScheduleFrame ? 1 : 0);
		Q8rsw5tqQ94();
		IpYswun2seY();
		V8QswgHoDOH();
		Rr3sQssewBH = false;
	}

	private double oq0sw8BjK7C()
	{
		if (TxtPaperTextMm == null || !double.TryParse(((TextBox)TxtPaperTextMm).Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return P5VswtIgpXw?.TextMm ?? 2.0;
		}
		return Math.Max(0.8, Math.Min(6.0, result));
	}

	private void Q8rsw5tqQ94()
	{
		if (TxtScaleSummary != null)
		{
			double num = oq0sw8BjK7C();
			TxtScaleSummary.Text = string.Format(CultureInfo.InvariantCulture, "• Bản vẽ Cột / Dầm trong Add-in được dàn trực tiếp trên Model Space theo đúng tỉ lệ thực (1:1 theo hình học Mặt cắt dọc, zoom hình học Mặt cắt ngang theo TL MCN).\n• Chiều cao chữ trên Model = Cỡ chữ giấy ({0:0.00} mm) × Tỉ lệ khung (ví dụ khung TL 1:25 -> cao chữ = {1:0.0} mm).\n• Các Block ký hiệu ISO (HT_T1..T8, HT_MC_*, HT_block_GRID1, HT_block_CT) tự động nhân hệ số theo bảng '2. Scale Block ISO'.", num, num * 25.0);
		}
	}

	private void IpYswun2seY()
	{
		((Panel)MatrixGrid).Children.Clear();
		((Grid)MatrixGrid).RowDefinitions.Clear();
		((Grid)MatrixGrid).ColumnDefinitions.Clear();
		EUUswzU7yQu.Clear();
		x2KsQV4T1gJ.Clear();
		ShopTextScaleGroup[] ylgnQ85BKeB = DrawingStyleStorage.YlgnQ85BKeB;
		double[] wEAnQ5KEK = DrawingStyleStorage.wEAnQ5KEK78;
		((Grid)MatrixGrid).ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(86.0)
		});
		for (int i = 0; i < ylgnQ85BKeB.Length; i++)
		{
			((Grid)MatrixGrid).ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star),
				MinWidth = 115.0
			});
		}
		((Grid)MatrixGrid).RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		enYsw1LnoB3(0, 0, "Tỉ lệ \\ Block");
		for (int j = 0; j < ylgnQ85BKeB.Length; j++)
		{
			enYsw1LnoB3(0, j + 1, ylgnQ85BKeB[j].Label);
		}
		double double_ = oq0sw8BjK7C();
		for (int k = 0; k < wEAnQ5KEK.Length; k++)
		{
			double num = wEAnQ5KEK[k];
			((Grid)MatrixGrid).RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(30.0)
			});
			Border border = new Border
			{
				Background = new SolidColorBrush(Color.FromRgb(32, 34, 42)),
				BorderBrush = new SolidColorBrush(Color.FromRgb(44, 47, 59)),
				BorderThickness = new Thickness(0.0, 0.0, 1.0, 1.0),
				Padding = new Thickness(6.0, 2.0, 6.0, 2.0)
			};
			TextBlock child = new TextBlock
			{
				Text = string.Format(CultureInfo.InvariantCulture, "1:{0:G}", num),
				FontWeight = FontWeights.SemiBold,
				Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
				VerticalAlignment = VerticalAlignment.Center,
				HorizontalAlignment = HorizontalAlignment.Center
			};
			border.Child = child;
			Grid.SetRow(border, k + 1);
			Grid.SetColumn(border, 0);
			((Panel)MatrixGrid).Children.Add(border);
			for (int l = 0; l < ylgnQ85BKeB.Length; l++)
			{
				ShopTextScaleGroup shopTextScaleGroup = ylgnQ85BKeB[l];
				string text = string.Format(CultureInfo.InvariantCulture, "{0:G}|{1}", num, shopTextScaleGroup.GroupKey);
				bool flag;
				double double_2 = ((!(flag = P5VswtIgpXw.BlockOver != null && P5VswtIgpXw.BlockOver.ContainsKey(text))) ? DrawingStyleStorage.lfnnQhBtEDi(shopTextScaleGroup.GroupKey, num, double_) : P5VswtIgpXw.BlockOver[text]);
				TextBox textBox = new TextBox
				{
					Text = Q67sw7IV3RE(double_2),
					Height = 24.0,
					Margin = new Thickness(3.0, 2.0, 3.0, 2.0),
					HorizontalContentAlignment = HorizontalAlignment.Right,
					VerticalContentAlignment = VerticalAlignment.Center,
					Tag = new Tuple<double, string, string>(num, shopTextScaleGroup.GroupKey, text)
				};
				EUUswzU7yQu[text] = textBox;
				x2KsQV4T1gJ[text] = flag;
				ktiswO3dYug(textBox, flag);
				textBox.TextChanged += uthswqHP4o3;
				Grid.SetRow(textBox, k + 1);
				Grid.SetColumn(textBox, l + 1);
				((Panel)MatrixGrid).Children.Add(textBox);
			}
		}
	}

	private void enYsw1LnoB3(int int_0, int int_1, string string_1)
	{
		Border border = new Border
		{
			Background = new SolidColorBrush(Color.FromRgb(40, 42, 52)),
			BorderBrush = new SolidColorBrush(Color.FromRgb(50, 53, 68)),
			BorderThickness = new Thickness(0.0, 0.0, 1.0, 1.0),
			Padding = new Thickness(6.0, 6.0, 6.0, 6.0)
		};
		TextBlock child = new TextBlock
		{
			Text = string_1,
			FontWeight = FontWeights.SemiBold,
			FontSize = 11.5,
			Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
			TextWrapping = TextWrapping.Wrap,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			TextAlignment = TextAlignment.Center
		};
		border.Child = child;
		Grid.SetRow(border, int_0);
		Grid.SetColumn(border, int_1);
		((Panel)MatrixGrid).Children.Add(border);
	}

	private static string Q67sw7IV3RE(double double_0)
	{
		if (Math.Abs(double_0 - Math.Round(double_0)) >= 1E-06)
		{
			return double_0.ToString("0.###", CultureInfo.InvariantCulture);
		}
		return Math.Round(double_0).ToString("0.00", CultureInfo.InvariantCulture);
	}

	private void ktiswO3dYug(TextBox textBox_0, bool bool_3)
	{
		if (!bool_3)
		{
			textBox_0.Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240));
			textBox_0.FontWeight = FontWeights.Normal;
		}
		else
		{
			textBox_0.Foreground = new SolidColorBrush(Color.FromRgb(100, 181, 246));
			textBox_0.FontWeight = FontWeights.SemiBold;
		}
	}

	private void uthswqHP4o3(object sender, TextChangedEventArgs e)
	{
		if (!Rr3sQssewBH && sender is TextBox { Tag: Tuple<double, string, string> { Item1: var item, Item2: var item2, Item3: var item3 } } textBox && double.TryParse(textBox.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && result > 0.0)
		{
			double num = DrawingStyleStorage.lfnnQhBtEDi(item2, item, oq0sw8BjK7C());
			bool flag = Math.Abs(result - num) > 0.0001;
			x2KsQV4T1gJ[item3] = flag;
			ktiswO3dYug(textBox, flag);
		}
	}

	private void V8QswgHoDOH()
	{
		((Panel)LayersGrid).Children.Clear();
		((Grid)LayersGrid).RowDefinitions.Clear();
		((Grid)LayersGrid).ColumnDefinitions.Clear();
		iAjsQnQ2SG7.Clear();
		((Grid)LayersGrid).ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(195.0)
		});
		((Grid)LayersGrid).ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star),
			MinWidth = 175.0
		});
		((Grid)LayersGrid).ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(105.0)
		});
		((Grid)LayersGrid).ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(125.0)
		});
		((Grid)LayersGrid).ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(135.0)
		});
		((Grid)LayersGrid).RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(28.0)
		});
		pEUswanFvWl(0, "Hạng mục");
		pEUswanFvWl(1, "Layer (chọn hoặc gõ)");
		pEUswanFvWl(2, "Màu ISO");
		pEUswanFvWl(3, "Màu dùng (ACI)");
		pEUswanFvWl(4, "Dạng nét");
		List<string> list = DrawingStyleStorage.DvCnQWRyGrH.Keys.OrderBy((string x) => x).ToList();
		for (int num = 0; num < DrawingStyleStorage.mcRnQf7mvVm.Length; num++)
		{
			Tuple<string, string, string> obj = DrawingStyleStorage.mcRnQf7mvVm[num];
			string item = obj.Item1;
			string item2 = obj.Item2;
			string item3 = obj.Item3;
			string text = item3;
			int num2 = 0;
			string text2 = "";
			if (P5VswtIgpXw.Layers != null && P5VswtIgpXw.Layers.TryGetValue(item, out var value) && value != null && value.Count >= 1)
			{
				text = Convert.ToString(value[0]) ?? item3;
				if (value.Count > 1 && int.TryParse(Convert.ToString(value[1]), out var result))
				{
					num2 = result;
				}
				if (value.Count > 2)
				{
					text2 = Convert.ToString(value[2]) ?? "";
				}
			}
			int value2 = num + 1;
			((Grid)LayersGrid).RowDefinitions.Add(new RowDefinition
			{
				Height = new GridLength(32.0)
			});
			TextBlock element = new TextBlock
			{
				Text = item2,
				Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(4.0, 0.0, 6.0, 0.0)
			};
			Grid.SetRow(element, value2);
			Grid.SetColumn(element, 0);
			((Panel)LayersGrid).Children.Add(element);
			ComboBox comboBox = new ComboBox
			{
				IsEditable = true,
				Height = 25.0,
				Margin = new Thickness(2.0, 2.0, 6.0, 2.0),
				VerticalContentAlignment = VerticalAlignment.Center
			};
			List<string> list2 = new List<string> { item3 };
			foreach (string item4 in list)
			{
				if (!list2.Contains(item4, StringComparer.OrdinalIgnoreCase))
				{
					list2.Add(item4);
				}
			}
			if (!list2.Contains(text, StringComparer.OrdinalIgnoreCase))
			{
				list2.Insert(0, text);
			}
			foreach (string item5 in list2)
			{
				comboBox.Items.Add(item5);
			}
			comboBox.Text = text;
			Grid.SetRow(comboBox, value2);
			Grid.SetColumn(comboBox, 1);
			((Panel)LayersGrid).Children.Add(comboBox);
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(6.0, 0.0, 6.0, 0.0)
			};
			Border border = new Border
			{
				Width = 20.0,
				Height = 18.0,
				CornerRadius = new CornerRadius(3.0),
				BorderBrush = new SolidColorBrush(Color.FromRgb(85, 90, 110)),
				BorderThickness = new Thickness(1.0),
				Margin = new Thickness(0.0, 0.0, 6.0, 0.0)
			};
			TextBlock textBlock = new TextBlock
			{
				VerticalAlignment = VerticalAlignment.Center,
				Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184))
			};
			stackPanel.Children.Add(border);
			stackPanel.Children.Add(textBlock);
			Grid.SetRow(stackPanel, value2);
			Grid.SetColumn(stackPanel, 2);
			((Panel)LayersGrid).Children.Add(stackPanel);
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(4.0, 0.0, 6.0, 0.0)
			};
			Border border2 = new Border
			{
				Width = 22.0,
				Height = 20.0,
				CornerRadius = new CornerRadius(3.0),
				BorderBrush = new SolidColorBrush(Color.FromRgb(100, 110, 133)),
				BorderThickness = new Thickness(1.0),
				Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
				Cursor = Cursors.Hand,
				ToolTip = "Bấm để chuyển nhanh mã màu ACI phổ biến (0=ISO, 1=Đỏ, 2=Vàng, 3=Xanh lá, 4=Cyan, 6=Tím, 7=Trắng, 8=Xám)"
			};
			TextBox textBox = new TextBox
			{
				Width = 64.0,
				Height = 25.0,
				Text = num2.ToString(CultureInfo.InvariantCulture),
				VerticalContentAlignment = VerticalAlignment.Center,
				HorizontalContentAlignment = HorizontalAlignment.Center,
				ToolTip = "0 = dùng màu gốc của layer trong Iso_HT.dwg; 1..255 = mã màu ACI AutoCAD"
			};
			stackPanel2.Children.Add(border2);
			stackPanel2.Children.Add(textBox);
			Grid.SetRow(stackPanel2, value2);
			Grid.SetColumn(stackPanel2, 3);
			((Panel)LayersGrid).Children.Add(stackPanel2);
			ComboBox comboBox2 = new ComboBox
			{
				IsEditable = true,
				Height = 25.0,
				Margin = new Thickness(2.0, 2.0, 2.0, 2.0),
				VerticalContentAlignment = VerticalAlignment.Center
			};
			string[] eGBsQHutmWf = EGBsQHutmWf;
			foreach (string newItem in eGBsQHutmWf)
			{
				comboBox2.Items.Add(newItem);
			}
			comboBox2.Text = text2;
			Grid.SetRow(comboBox2, value2);
			Grid.SetColumn(comboBox2, 4);
			((Panel)LayersGrid).Children.Add(comboBox2);
			umWbSd3QAWUNpdmbt51M Ta136Lqap6W = new umWbSd3QAWUNpdmbt51M
			{
				Rtv3QFRtLj5 = item,
				fKW3QYlHNDl = item3,
				fsN3Qd6XF3o = comboBox,
				t0L3QpPN5R4 = border,
				OKv3QtrcZL0 = textBlock,
				Gc23QzpkUtJ = border2,
				eKC36Vpsvok = textBox,
				bFW36ntBtir = comboBox2
			};
			iAjsQnQ2SG7.Add(Ta136Lqap6W);
			comboBox.AddHandler(TextBoxBase.TextChangedEvent, (TextChangedEventHandler)((object sender, TextChangedEventArgs e) =>
			{
				kGBswEyCpIK(Ta136Lqap6W);
			}));
			textBox.TextChanged += (object sender, TextChangedEventArgs e) =>
			{
				kGBswEyCpIK(Ta136Lqap6W);
			};
			border2.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
			{
				qTfsw4NSJAK(Ta136Lqap6W);
			};
			kGBswEyCpIK(Ta136Lqap6W);
		}
	}

	private void pEUswanFvWl(int int_0, string string_1)
	{
		TextBlock element = new TextBlock
		{
			Text = string_1,
			FontWeight = FontWeights.SemiBold,
			Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(4.0, 0.0, 4.0, 0.0)
		};
		Grid.SetRow(element, 0);
		Grid.SetColumn(element, int_0);
		((Panel)LayersGrid).Children.Add(element);
	}

	private int j3CswKZUsPt(string string_1, string string_2)
	{
		if (!string.IsNullOrWhiteSpace(string_1) && DrawingStyleStorage.DvCnQWRyGrH.TryGetValue(string_1.Trim(), out var value))
		{
			return value.Item1;
		}
		if (string.IsNullOrWhiteSpace(string_2) || !DrawingStyleStorage.DvCnQWRyGrH.TryGetValue(string_2.Trim(), out var value2))
		{
			return 7;
		}
		return value2.Item1;
	}

	private void kGBswEyCpIK(umWbSd3QAWUNpdmbt51M umWbSd3QAWUNpdmbt51M_0)
	{
		int num = j3CswKZUsPt(umWbSd3QAWUNpdmbt51M_0.fsN3Qd6XF3o.Text, umWbSd3QAWUNpdmbt51M_0.fKW3QYlHNDl);
		umWbSd3QAWUNpdmbt51M_0.t0L3QpPN5R4.Background = new SolidColorBrush(DrawingStyleStorage.xOsnQ0mL9DK(num));
		umWbSd3QAWUNpdmbt51M_0.OKv3QtrcZL0.Text = num.ToString(CultureInfo.InvariantCulture);
		int num2 = 0;
		if (int.TryParse(umWbSd3QAWUNpdmbt51M_0.eKC36Vpsvok.Text.Trim(), out var result) && result >= 0 && result <= 255)
		{
			num2 = result;
		}
		int int_ = ((num2 <= 0) ? num : num2);
		umWbSd3QAWUNpdmbt51M_0.Gc23QzpkUtJ.Background = new SolidColorBrush(DrawingStyleStorage.xOsnQ0mL9DK(int_));
	}

	private void qTfsw4NSJAK(umWbSd3QAWUNpdmbt51M umWbSd3QAWUNpdmbt51M_0)
	{
		int[] array = new int[14]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
			30, 50, 94, 220
		};
		int result = 0;
		int.TryParse(umWbSd3QAWUNpdmbt51M_0.eKC36Vpsvok.Text.Trim(), out result);
		int num = Array.IndexOf(array, result);
		int num2 = array[(num + 1) % array.Length];
		umWbSd3QAWUNpdmbt51M_0.eKC36Vpsvok.Text = num2.ToString(CultureInfo.InvariantCulture);
	}

	private void gyZswoFUqCQ(object sender, RoutedEventArgs e)
	{
		if (PanelTab1 != null && PanelTab2 != null && PanelTab3 != null)
		{
			((UIElement)PanelTab1).Visibility = ((((ToggleButton)TabBtn1).IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			((UIElement)PanelTab2).Visibility = ((((ToggleButton)TabBtn2).IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			((UIElement)PanelTab3).Visibility = ((((ToggleButton)TabBtn3).IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void m2NswkMWFs4(object sender, TextChangedEventArgs e)
	{
		if (Rr3sQssewBH)
		{
			return;
		}
		Q8rsw5tqQ94();
		double double_ = oq0sw8BjK7C();
		Rr3sQssewBH = true;
		foreach (KeyValuePair<string, TextBox> item in EUUswzU7yQu)
		{
			if (x2KsQV4T1gJ.TryGetValue(item.Key, out var value) && !value && item.Value.Tag is Tuple<double, string, string> tuple)
			{
				double double_2 = DrawingStyleStorage.lfnnQhBtEDi(tuple.Item2, tuple.Item1, double_);
				item.Value.Text = Q67sw7IV3RE(double_2);
			}
		}
		Rr3sQssewBH = false;
	}

	private void I33swAG9sCq(object sender, RoutedEventArgs e)
	{
		foreach (umWbSd3QAWUNpdmbt51M item in iAjsQnQ2SG7)
		{
			item.fsN3Qd6XF3o.Text = item.fKW3QYlHNDl;
			item.eKC36Vpsvok.Text = "0";
			if (!DrawingStyleStorage.DvCnQWRyGrH.TryGetValue(item.fKW3QYlHNDl, out var value))
			{
				item.bFW36ntBtir.Text = "";
			}
			else
			{
				item.bFW36ntBtir.Text = ((!(value.Item2 == "Continuous")) ? value.Item2 : "");
			}
			kGBswEyCpIK(item);
		}
		if (TxtLayerStatus != null)
		{
			TxtLayerStatus.Text = "Đã nạp chuẩn 12 Layer mặc định từ Template\\Iso_HT.dwg (Màu dùng = 0 để giữ nguyên màu gốc ISO).";
		}
	}

	private void AlMswFVveL6(object sender, RoutedEventArgs e)
	{
		foreach (umWbSd3QAWUNpdmbt51M item in iAjsQnQ2SG7)
		{
			if (DrawingStyleStorage.jZjnQSaGkKU.TryGetValue(item.Rtv3QFRtLj5, out var value))
			{
				item.eKC36Vpsvok.Text = value.Item1.ToString(CultureInfo.InvariantCulture);
				item.bFW36ntBtir.Text = value.Item2;
				kGBswEyCpIK(item);
			}
		}
		if (TxtLayerStatus != null)
		{
			TxtLayerStatus.Text = "Đã điền bộ màu nét gợi ý chuẩn TCVN (Đỏ=Thép chủ, Xanh lá=Đai/Dim, Cyan=Cột, Vàng=Nét thấy).";
		}
	}

	private void oRqswYat5jK(object sender, RoutedEventArgs e)
	{
		Rr3sQssewBH = true;
		P5VswtIgpXw = DrawingStyleStorage.By2nQGh7r88();
		((TextBox)TxtPaperTextMm).Text = P5VswtIgpXw.TextMm.ToString("0.00", CultureInfo.InvariantCulture);
		((Selector)CboScheduleMode).SelectedIndex = (P5VswtIgpXw.SeparateScheduleFrame ? 1 : 0);
		Q8rsw5tqQ94();
		IpYswun2seY();
		V8QswgHoDOH();
		Rr3sQssewBH = false;
	}

	private void XwXswdVyFQt(object sender, RoutedEventArgs e)
	{
		double num = oq0sw8BjK7C();
		P5VswtIgpXw.TextMm = num;
		P5VswtIgpXw.SeparateScheduleFrame = ((Selector)CboScheduleMode).SelectedIndex == 1;
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		foreach (KeyValuePair<string, TextBox> item2 in EUUswzU7yQu)
		{
			if (item2.Value.Tag is Tuple<double, string, string> tuple && double.TryParse(item2.Value.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && result > 0.0)
			{
				double num2 = DrawingStyleStorage.lfnnQhBtEDi(tuple.Item2, tuple.Item1, num);
				if (Math.Abs(result - num2) > 0.0001)
				{
					dictionary[item2.Key] = Math.Round(result, 4);
				}
			}
		}
		P5VswtIgpXw.BlockOver = dictionary;
		foreach (umWbSd3QAWUNpdmbt51M item3 in iAjsQnQ2SG7)
		{
			string text = (item3.fsN3Qd6XF3o.Text ?? "").Trim();
			if (string.IsNullOrEmpty(text))
			{
				text = item3.fKW3QYlHNDl;
			}
			int num3 = 0;
			if (int.TryParse(item3.eKC36Vpsvok.Text.Trim(), out var result2) && result2 >= 0 && result2 <= 255)
			{
				num3 = result2;
			}
			string item = (item3.bFW36ntBtir.Text ?? "").Trim();
			P5VswtIgpXw.Layers[item3.Rtv3QFRtLj5] = new List<object> { text, num3, item };
		}
		DrawingStyleStorage.Save(P5VswtIgpXw);
		DialogResult = true;
		Close();
	}

	private void VThswpCWf8M(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	static ShopDrawingSettingsWindow()
	{
		EGBsQHutmWf = new string[8] { "", "Continuous", "DASHED", "HIDDEN", "CENTER", "DASHDOT", "PHANTOM", "DOT" };
	}

	internal static bool H4yMgwwMs25jrZvYnFcW()
	{
		return PmbgxrwMnNww961PdVx1 == null;
	}
}

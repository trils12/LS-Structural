using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class FemReportOptionsWindow : BaseWindow
{
	private class IgG8v8GIvSJDLx7CMIEI
	{
		[CompilerGenerated]
		private string O24GIBve72g = string.Empty;

		[CompilerGenerated]
		private string hFRGIGUKRY8 = string.Empty;

		[CompilerGenerated]
		private CheckBox duoGIhrxmdX;

		internal static object vQo87WyVxX5rodNjTi8U;

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return O24GIBve72g;
			}
			[CompilerGenerated]
			set
			{
				O24GIBve72g = value;
			}
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return hFRGIGUKRY8;
			}
			[CompilerGenerated]
			set
			{
				hFRGIGUKRY8 = value;
			}
		}

		public CheckBox CheckBoxControl
		{
			[CompilerGenerated]
			get
			{
				return duoGIhrxmdX;
			}
			[CompilerGenerated]
			set
			{
				duoGIhrxmdX = value;
			}
		}

		internal static bool a6P72GyVmlCGvITLOSQl()
		{
			return vQo87WyVxX5rodNjTi8U == null;
		}
	}

	private class OoqJ1eGIwAFMAtvYSS1t
	{
		[CompilerGenerated]
		private int bgGGIQNJmdX;

		[CompilerGenerated]
		private string ClQGI6F1oeQ = string.Empty;

		[CompilerGenerated]
		private CheckBox a1rGIrAX9xb;

		internal static object qM3poiyVN2qheqnkNCkA;

		public int StoryIndex
		{
			[CompilerGenerated]
			get
			{
				return bgGGIQNJmdX;
			}
			[CompilerGenerated]
			set
			{
				bgGGIQNJmdX = value;
			}
		}

		public string StoryName
		{
			[CompilerGenerated]
			get
			{
				return ClQGI6F1oeQ;
			}
			[CompilerGenerated]
			set
			{
				ClQGI6F1oeQ = value;
			}
		}

		public CheckBox CheckBoxControl
		{
			[CompilerGenerated]
			get
			{
				return a1rGIrAX9xb;
			}
			[CompilerGenerated]
			set
			{
				a1rGIrAX9xb = value;
			}
		}

		internal static bool K05yjVyVcZjr2mhuwd1Y()
		{
			return qM3poiyVN2qheqnkNCkA == null;
		}
	}

	private readonly HTAnalysisViewModel RGrNkc8m7fV;

	private readonly string MdSNkTLaKn9;

	private CheckBox OdqNk3BCMeP;

	private CheckBox utsNkZyZN3r;

	private CheckBox W21NkPNQTcZ;

	private CheckBox tPbNkRW59hc;

	private CheckBox IQgNkJsvjjs;

	private CheckBox ysMNkD4qfw3;

	private CheckBox UUgNkbfueCO;

	private TextBox VdUNkv9455O;

	private readonly List<IgG8v8GIvSJDLx7CMIEI> OqXNkBK8YFO = new List<IgG8v8GIvSJDLx7CMIEI>();

	private readonly List<OoqJ1eGIwAFMAtvYSS1t> iIoNkGI8dYC = new List<OoqJ1eGIwAFMAtvYSS1t>();

	[CompilerGenerated]
	private FemReportOptions wJeNkh2oQnn = new FemReportOptions();

	private static object n6Y1vC6pGrswquDYHawY;

	public FemReportOptions Options
	{
		[CompilerGenerated]
		get
		{
			return wJeNkh2oQnn;
		}
		[CompilerGenerated]
		private set
		{
			wJeNkh2oQnn = value;
		}
	}

	public FemReportOptionsWindow(HTAnalysisViewModel hTAnalysisViewModel_1, string string_1 = "ALL")
	{
		RGrNkc8m7fV = hTAnalysisViewModel_1 ?? throw new ArgumentNullException("vm");
		MdSNkTLaKn9 = string_1 ?? "ALL";
		Title = "Tùy Chọn Xuất Thuyết Minh Kết Cấu (TCVN 5574:2018)";
		Width = 680.0;
		Height = 650.0;
		MinWidth = 600.0;
		MinHeight = 550.0;
		WindowStartupLocation = WindowStartupLocation.CenterScreen;
		Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));
		d7PNknO0DPb();
	}

	private void d7PNknO0DPb()
	{
		Grid grid = new Grid
		{
			Margin = new Thickness(18.0)
		};
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 15.0)
		};
		TextBlock element = new TextBlock
		{
			Text = "CẤU HÌNH XUẤT THUYẾT MINH TÍNH TOÁN KẾT CẤU",
			FontSize = 14.0,
			FontWeight = FontWeights.Bold,
			Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
			Margin = new Thickness(0.0, 0.0, 0.0, 4.0)
		};
		TextBlock element2 = new TextBlock
		{
			Text = "Chọn danh sách các Cột và Tầng Dầm cần đưa vào phụ lục thuyết minh (TCVN 5574:2018).",
			FontSize = 11.0,
			Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
		};
		stackPanel.Children.Add(element);
		stackPanel.Children.Add(element2);
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		RadioButton radioButton = new RadioButton
		{
			Content = "Chỉ Xuất Cột",
			GroupName = "ReportScopeGroup",
			Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
			FontWeight = FontWeights.SemiBold,
			FontSize = 11.0,
			Margin = new Thickness(0.0, 0.0, 16.0, 0.0),
			IsChecked = (MdSNkTLaKn9 == "COLUMN")
		};
		RadioButton radioButton2 = new RadioButton
		{
			Content = "Chỉ Xuất Dầm",
			GroupName = "ReportScopeGroup",
			Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
			FontWeight = FontWeights.SemiBold,
			FontSize = 11.0,
			Margin = new Thickness(0.0, 0.0, 16.0, 0.0),
			IsChecked = (MdSNkTLaKn9 == "BEAM")
		};
		RadioButton radioButton3 = new RadioButton
		{
			Content = "Chỉ Xuất Sàn",
			GroupName = "ReportScopeGroup",
			Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
			FontWeight = FontWeights.SemiBold,
			FontSize = 11.0,
			Margin = new Thickness(0.0, 0.0, 16.0, 0.0),
			IsChecked = (MdSNkTLaKn9 == "SLAB")
		};
		RadioButton radioButton4 = new RadioButton
		{
			Content = "Xuất Toàn Bộ (Cột + Dầm + Sàn)",
			GroupName = "ReportScopeGroup",
			Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
			FontWeight = FontWeights.SemiBold,
			FontSize = 11.0,
			IsChecked = (MdSNkTLaKn9 != "COLUMN" && MdSNkTLaKn9 != "BEAM" && MdSNkTLaKn9 != "SLAB")
		};
		radioButton.Checked += (object sender, RoutedEventArgs e) =>
		{
			if (OdqNk3BCMeP != null)
			{
				OdqNk3BCMeP.IsChecked = true;
			}
			if (utsNkZyZN3r != null)
			{
				utsNkZyZN3r.IsChecked = false;
			}
			if (W21NkPNQTcZ != null)
			{
				W21NkPNQTcZ.IsChecked = false;
			}
		};
		radioButton2.Checked += (object sender, RoutedEventArgs e) =>
		{
			if (OdqNk3BCMeP != null)
			{
				OdqNk3BCMeP.IsChecked = false;
			}
			if (utsNkZyZN3r != null)
			{
				utsNkZyZN3r.IsChecked = true;
			}
			if (W21NkPNQTcZ != null)
			{
				W21NkPNQTcZ.IsChecked = false;
			}
		};
		radioButton3.Checked += (object sender, RoutedEventArgs e) =>
		{
			if (OdqNk3BCMeP != null)
			{
				OdqNk3BCMeP.IsChecked = false;
			}
			if (utsNkZyZN3r != null)
			{
				utsNkZyZN3r.IsChecked = false;
			}
			if (W21NkPNQTcZ != null)
			{
				W21NkPNQTcZ.IsChecked = true;
			}
		};
		radioButton4.Checked += (object sender, RoutedEventArgs e) =>
		{
			if (OdqNk3BCMeP != null)
			{
				OdqNk3BCMeP.IsChecked = true;
			}
			if (utsNkZyZN3r != null)
			{
				utsNkZyZN3r.IsChecked = true;
			}
			if (W21NkPNQTcZ != null)
			{
				W21NkPNQTcZ.IsChecked = RGrNkc8m7fV.SlabRebarResults.Count > 0;
			}
		};
		stackPanel2.Children.Add(radioButton);
		stackPanel2.Children.Add(radioButton2);
		stackPanel2.Children.Add(radioButton3);
		stackPanel2.Children.Add(radioButton4);
		stackPanel.Children.Add(stackPanel2);
		Grid.SetRow(stackPanel, 0);
		grid.Children.Add(stackPanel);
		Grid grid2 = new Grid();
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.15, GridUnitType.Star)
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(15.0)
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		Border border = jLPNkHPUCPt();
		Grid grid3 = new Grid();
		grid3.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid3.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid3.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		grid3.Margin = new Thickness(10.0);
		OdqNk3BCMeP = new CheckBox
		{
			Content = "Xuất Thuyết Minh Cột",
			IsChecked = (MdSNkTLaKn9 == "COLUMN" || (MdSNkTLaKn9 != "BEAM" && MdSNkTLaKn9 != "SLAB")),
			FontSize = 12.0,
			FontWeight = FontWeights.Bold,
			Foreground = Brushes.White,
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
		};
		Grid.SetRow(OdqNk3BCMeP, 0);
		grid3.Children.Add(OdqNk3BCMeP);
		Grid grid4 = new Grid
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
		};
		grid4.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid4.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid4.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		VdUNkv9455O = new TextBox
		{
			Height = 25.0,
			VerticalContentAlignment = VerticalAlignment.Center,
			Background = new SolidColorBrush(Color.FromRgb(30, 41, 59)),
			Foreground = Brushes.White,
			BorderBrush = new SolidColorBrush(Color.FromRgb(51, 65, 85)),
			Padding = new Thickness(4.0, 0.0, 4.0, 0.0),
			Margin = new Thickness(0.0, 0.0, 6.0, 0.0)
		};
		VdUNkv9455O.TextChanged += (object sender, TextChangedEventArgs e) =>
		{
			string value3 = VdUNkv9455O.Text.Trim().ToLower();
			foreach (IgG8v8GIvSJDLx7CMIEI item in OqXNkBK8YFO)
			{
				bool flag = string.IsNullOrEmpty(value3) || item.Label.ToLower().Contains(value3);
				item.CheckBoxControl.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			}
		};
		Grid.SetColumn(VdUNkv9455O, 0);
		grid4.Children.Add(VdUNkv9455O);
		Button button = RAANkU9qJNf("Tất cả", (object sender, RoutedEventArgs e) =>
		{
			foreach (IgG8v8GIvSJDLx7CMIEI item2 in OqXNkBK8YFO)
			{
				if (item2.CheckBoxControl.Visibility == Visibility.Visible)
				{
					item2.CheckBoxControl.IsChecked = true;
				}
			}
		});
		button.Margin = new Thickness(0.0, 0.0, 4.0, 0.0);
		Grid.SetColumn(button, 1);
		grid4.Children.Add(button);
		Button element3 = RAANkU9qJNf("Bỏ chọn", (object sender, RoutedEventArgs e) =>
		{
			foreach (IgG8v8GIvSJDLx7CMIEI item3 in OqXNkBK8YFO)
			{
				if (item3.CheckBoxControl.Visibility == Visibility.Visible)
				{
					item3.CheckBoxControl.IsChecked = false;
				}
			}
		});
		Grid.SetColumn(element3, 2);
		grid4.Children.Add(element3);
		Grid.SetRow(grid4, 1);
		grid3.Children.Add(grid4);
		ScrollViewer scrollViewer = new ScrollViewer
		{
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			Background = new SolidColorBrush(Color.FromRgb(10, 15, 29))
		};
		StackPanel stackPanel3 = new StackPanel
		{
			Margin = new Thickness(8.0)
		};
		List<string> list = (from n in (from c in RGrNkc8m7fV.ColumnRebarResults
				select c.ElementName into n
				where !string.IsNullOrEmpty(n)
				select n).Distinct()
			orderby n
			select n).ToList();
		if (list.Count == 0)
		{
			stackPanel3.Children.Add(new TextBlock
			{
				Text = "(Chưa có kết quả tính thép Cột)",
				Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139)),
				Margin = new Thickness(4.0)
			});
		}
		else
		{
			using List<string>.Enumerator enumerator = list.GetEnumerator();
			string text;
			object obj;
			int value;
			List<ColumnDesignRow> source;
			CheckBox checkBox;
			string VoqGI0ACcVP;
			for (; enumerator.MoveNext(); text = (string)obj, value = source.Select((ColumnDesignRow c) => c.Story).Distinct().Count(), checkBox = new CheckBox
			{
				Content = $"{VoqGI0ACcVP} ({text} - {value} tầng)",
				IsChecked = true,
				Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
				FontSize = 11.0,
				Margin = new Thickness(0.0, 3.0, 0.0, 3.0)
			}, stackPanel3.Children.Add(checkBox), OqXNkBK8YFO.Add(new IgG8v8GIvSJDLx7CMIEI
			{
				Label = VoqGI0ACcVP,
				Description = text,
				CheckBoxControl = checkBox
			}))
			{
				VoqGI0ACcVP = enumerator.Current;
				source = RGrNkc8m7fV.ColumnRebarResults.Where((ColumnDesignRow c) => c.ElementName == VoqGI0ACcVP).ToList();
				ColumnDesignRow? columnDesignRow2 = source.FirstOrDefault();
				if (columnDesignRow2 != null)
				{
					obj = columnDesignRow2.Section;
					if (obj != null)
					{
						continue;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
			}
		}
		scrollViewer.Content = stackPanel3;
		Grid.SetRow(scrollViewer, 2);
		grid3.Children.Add(scrollViewer);
		border.Child = grid3;
		Grid.SetColumn(border, 0);
		grid2.Children.Add(border);
		Border border2 = jLPNkHPUCPt();
		Grid grid5 = new Grid();
		grid5.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid5.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid5.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		grid5.Margin = new Thickness(10.0);
		utsNkZyZN3r = new CheckBox
		{
			Content = "Xuất Thuyết Minh Dầm (Chia Theo Tầng)",
			IsChecked = (MdSNkTLaKn9 == "BEAM" || (MdSNkTLaKn9 != "COLUMN" && MdSNkTLaKn9 != "SLAB")),
			FontSize = 12.0,
			FontWeight = FontWeights.Bold,
			Foreground = Brushes.White,
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
		};
		Grid.SetRow(utsNkZyZN3r, 0);
		grid5.Children.Add(utsNkZyZN3r);
		Grid grid6 = new Grid
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
		};
		grid6.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid6.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid6.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock element4 = new TextBlock
		{
			Text = "Chọn các tầng cần xuất:",
			FontSize = 11.0,
			Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(element4, 0);
		grid6.Children.Add(element4);
		Button button2 = RAANkU9qJNf("Tất cả", (object sender, RoutedEventArgs e) =>
		{
			foreach (OoqJ1eGIwAFMAtvYSS1t item4 in iIoNkGI8dYC)
			{
				item4.CheckBoxControl.IsChecked = true;
			}
		});
		button2.Margin = new Thickness(0.0, 0.0, 4.0, 0.0);
		Grid.SetColumn(button2, 1);
		grid6.Children.Add(button2);
		Button element5 = RAANkU9qJNf("Bỏ chọn", (object sender, RoutedEventArgs e) =>
		{
			foreach (OoqJ1eGIwAFMAtvYSS1t item5 in iIoNkGI8dYC)
			{
				item5.CheckBoxControl.IsChecked = false;
			}
		});
		Grid.SetColumn(element5, 2);
		grid6.Children.Add(element5);
		Grid.SetRow(grid6, 1);
		grid5.Children.Add(grid6);
		ScrollViewer scrollViewer2 = new ScrollViewer
		{
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			Background = new SolidColorBrush(Color.FromRgb(10, 15, 29))
		};
		StackPanel stackPanel4 = new StackPanel
		{
			Margin = new Thickness(8.0)
		};
		List<int> list2 = (from s in RGrNkc8m7fV.BeamRebarResults.Select((BeamDesignRow b) => b.Story).Distinct()
			orderby s
			select s).ToList();
		if (list2.Count == 0)
		{
			stackPanel4.Children.Add(new TextBlock
			{
				Text = "(Chưa có kết quả tính thép Dầm)",
				Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139)),
				Margin = new Thickness(4.0)
			});
		}
		else
		{
			foreach (int BfsGIIRgpDM in list2)
			{
				HtLevel htLevel = RGrNkc8m7fV.Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == BfsGIIRgpDM);
				int value2 = Enumerable.Count(RGrNkc8m7fV.BeamRebarResults, (BeamDesignRow b) => b.Story == BfsGIIRgpDM);
				string text2 = ((htLevel == null) ? $"TẦNG {BfsGIIRgpDM}" : $"{htLevel.Name} (+{htLevel.Elevation:F2}m)");
				CheckBox checkBox2 = new CheckBox
				{
					Content = $"{text2} — ({value2} dầm)",
					IsChecked = true,
					Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
					FontSize = 11.0,
					Margin = new Thickness(0.0, 4.0, 0.0, 4.0)
				};
				stackPanel4.Children.Add(checkBox2);
				iIoNkGI8dYC.Add(new OoqJ1eGIwAFMAtvYSS1t
				{
					StoryIndex = BfsGIIRgpDM,
					StoryName = text2,
					CheckBoxControl = checkBox2
				});
			}
		}
		scrollViewer2.Content = stackPanel4;
		Grid.SetRow(scrollViewer2, 2);
		grid5.Children.Add(scrollViewer2);
		border2.Child = grid5;
		Grid.SetColumn(border2, 2);
		grid2.Children.Add(border2);
		Grid.SetRow(grid2, 1);
		grid.Children.Add(grid2);
		Border border3 = jLPNkHPUCPt();
		border3.Margin = new Thickness(0.0, 10.0, 0.0, 10.0);
		StackPanel stackPanel5 = new StackPanel
		{
			Margin = new Thickness(10.0, 8.0, 10.0, 8.0)
		};
		StackPanel stackPanel6 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0)
		};
		TextBlock element6 = new TextBlock
		{
			Text = "Định dạng:",
			Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248)),
			FontWeight = FontWeights.Bold,
			FontSize = 11.0,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 12.0, 0.0)
		};
		stackPanel6.Children.Add(element6);
		UUgNkbfueCO = new CheckBox
		{
			Content = "Báo Cáo HTML A4 Chuẩn In Ấn / Xuất PDF (Print-Ready)",
			IsChecked = true,
			IsEnabled = false,
			Foreground = Brushes.White,
			FontWeight = FontWeights.SemiBold,
			FontSize = 11.0
		};
		stackPanel6.Children.Add(UUgNkbfueCO);
		stackPanel5.Children.Add(stackPanel6);
		StackPanel stackPanel7 = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		TextBlock element7 = new TextBlock
		{
			Text = "Nội dung:",
			Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
			FontWeight = FontWeights.Bold,
			FontSize = 11.0,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 20.0, 0.0)
		};
		stackPanel7.Children.Add(element7);
		W21NkPNQTcZ = new CheckBox
		{
			Content = "Sàn (Strips)",
			IsChecked = ((MdSNkTLaKn9 == "ALL" || MdSNkTLaKn9 == "SLAB") && (RGrNkc8m7fV.SlabRebarResults.Count > 0 || (RGrNkc8m7fV.Engine?.DesignStrips != null && RGrNkc8m7fV.Engine.DesignStrips.Count > 0))),
			Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
			FontSize = 11.0,
			Margin = new Thickness(0.0, 0.0, 14.0, 0.0)
		};
		stackPanel7.Children.Add(W21NkPNQTcZ);
		tPbNkRW59hc = new CheckBox
		{
			Content = "Móng (Đơn, Băng, Cọc)",
			IsChecked = true,
			Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
			FontSize = 11.0,
			Margin = new Thickness(0.0, 0.0, 14.0, 0.0)
		};
		stackPanel7.Children.Add(tPbNkRW59hc);
		IQgNkJsvjjs = new CheckBox
		{
			Content = "Sơ Đồ Kỹ Thuật (7-8 Views)",
			IsChecked = true,
			Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
			FontSize = 11.0,
			Margin = new Thickness(0.0, 0.0, 14.0, 0.0)
		};
		stackPanel7.Children.Add(IQgNkJsvjjs);
		ysMNkD4qfw3 = new CheckBox
		{
			Content = "Bảng Khối Lượng",
			IsChecked = true,
			Foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240)),
			FontSize = 11.0
		};
		stackPanel7.Children.Add(ysMNkD4qfw3);
		stackPanel5.Children.Add(stackPanel7);
		border3.Child = stackPanel5;
		Grid.SetRow(border3, 2);
		grid.Children.Add(border3);
		StackPanel stackPanel8 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
		};
		Button button3 = new Button
		{
			Content = "Xuất Thuyết Minh",
			Width = 145.0,
			Height = 32.0,
			Background = new SolidColorBrush(Color.FromRgb(2, 132, 199)),
			Foreground = Brushes.White,
			FontWeight = FontWeights.Bold,
			FontSize = 11.0,
			BorderThickness = new Thickness(0.0),
			Cursor = Cursors.Hand,
			Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
		};
		button3.Click += (object sender, RoutedEventArgs e) =>
		{
			uY9NksEwQBI();
		};
		stackPanel8.Children.Add(button3);
		Button button4 = new Button
		{
			Content = "Hủy bỏ",
			Width = 85.0,
			Height = 32.0,
			Background = new SolidColorBrush(Color.FromRgb(51, 65, 85)),
			Foreground = Brushes.White,
			FontSize = 11.0,
			BorderThickness = new Thickness(0.0),
			Cursor = Cursors.Hand
		};
		button4.Click += (object sender, RoutedEventArgs e) =>
		{
			DialogResult = false;
			Close();
		};
		stackPanel8.Children.Add(button4);
		Grid.SetRow(stackPanel8, 3);
		grid.Children.Add(stackPanel8);
		Content = grid;
	}

	private void uY9NksEwQBI()
	{
		if (UUgNkbfueCO.IsChecked == true)
		{
			bool valueOrDefault = OdqNk3BCMeP.IsChecked == true;
			bool valueOrDefault2 = utsNkZyZN3r.IsChecked == true;
			HashSet<string> hashSet = (from i in OqXNkBK8YFO
				where i.CheckBoxControl.IsChecked == true
				select i.Label).ToHashSet(StringComparer.OrdinalIgnoreCase);
			HashSet<int> hashSet2 = (from i in iIoNkGI8dYC
				where i.CheckBoxControl.IsChecked == true
				select i.StoryIndex).ToHashSet();
			if (!valueOrDefault || hashSet.Count != 0)
			{
				if (!valueOrDefault2 || hashSet2.Count != 0)
				{
					if (valueOrDefault || valueOrDefault2 || W21NkPNQTcZ.IsChecked == true || tPbNkRW59hc.IsChecked == true || ysMNkD4qfw3.IsChecked == true)
					{
						Options.ExportWordMaster = false;
						Options.ExportHtmlInteractive = true;
						Options.ExportColumns = valueOrDefault;
						Options.ExportBeams = valueOrDefault2;
						Options.ExportSlabs = W21NkPNQTcZ.IsChecked == true;
						Options.ExportFoundations = tPbNkRW59hc.IsChecked == true;
						Options.ExportFigures = IQgNkJsvjjs.IsChecked == true;
						Options.ExportQuantities = ysMNkD4qfw3.IsChecked == true;
						Options.SelectedColumnLabels = hashSet;
						Options.SelectedStoryIndices = hashSet2;
						DialogResult = true;
						Close();
					}
					else
					{
						MessageBox.Show("Vui lòng chọn ít nhất một nội dung cần xuất (Cột, Dầm, Sàn, Móng hoặc Khối lượng)!", "Chưa Chọn Nội Dung", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}
				}
				else
				{
					MessageBox.Show("Bạn đang chọn 'Xuất Thuyết Minh Dầm' nhưng chưa chọn tầng nào.\nVui lòng tick chọn ít nhất một tầng hoặc bỏ chọn mục Dầm!", "Chưa Chọn Tầng Dầm", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}
			else
			{
				MessageBox.Show("Bạn đang chọn 'Xuất Thuyết Minh Cột' nhưng chưa chọn cột nào.\nVui lòng tick chọn ít nhất một cột hoặc bỏ chọn mục Cột!", "Chưa Chọn Cột", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show("Vui lòng tick chọn định dạng kết xuất Báo Cáo HTML!", "Chưa Chọn Định Dạng", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private static Border jLPNkHPUCPt()
	{
		return new Border
		{
			Background = new SolidColorBrush(Color.FromRgb(19, 29, 49)),
			BorderBrush = new SolidColorBrush(Color.FromRgb(30, 41, 59)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(6.0)
		};
	}

	private static Button RAANkU9qJNf(object object_2, RoutedEventHandler routedEventHandler_0)
	{
		Button button = new Button();
		button.Content = object_2;
		button.Width = 65.0;
		button.Height = 23.0;
		button.Background = new SolidColorBrush(Color.FromRgb(30, 41, 59));
		button.Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248));
		button.FontSize = 10.0;
		button.BorderBrush = new SolidColorBrush(Color.FromRgb(51, 65, 85));
		button.BorderThickness = new Thickness(1.0);
		button.Cursor = Cursors.Hand;
		button.Click += routedEventHandler_0;
		return button;
	}

	[CompilerGenerated]
	private void MqANkLtqxFe(object sender, RoutedEventArgs e)
	{
		if (OdqNk3BCMeP != null)
		{
			OdqNk3BCMeP.IsChecked = true;
		}
		if (utsNkZyZN3r != null)
		{
			utsNkZyZN3r.IsChecked = false;
		}
		if (W21NkPNQTcZ != null)
		{
			W21NkPNQTcZ.IsChecked = false;
		}
	}

	[CompilerGenerated]
	private void cP0NkCKID6b(object sender, RoutedEventArgs e)
	{
		if (OdqNk3BCMeP != null)
		{
			OdqNk3BCMeP.IsChecked = false;
		}
		if (utsNkZyZN3r != null)
		{
			utsNkZyZN3r.IsChecked = true;
		}
		if (W21NkPNQTcZ != null)
		{
			W21NkPNQTcZ.IsChecked = false;
		}
	}

	[CompilerGenerated]
	private void mDrNkijiB3E(object sender, RoutedEventArgs e)
	{
		if (OdqNk3BCMeP != null)
		{
			OdqNk3BCMeP.IsChecked = false;
		}
		if (utsNkZyZN3r != null)
		{
			utsNkZyZN3r.IsChecked = false;
		}
		if (W21NkPNQTcZ != null)
		{
			W21NkPNQTcZ.IsChecked = true;
		}
	}

	[CompilerGenerated]
	private void l46NkegQZZe(object sender, RoutedEventArgs e)
	{
		if (OdqNk3BCMeP != null)
		{
			OdqNk3BCMeP.IsChecked = true;
		}
		if (utsNkZyZN3r != null)
		{
			utsNkZyZN3r.IsChecked = true;
		}
		if (W21NkPNQTcZ != null)
		{
			W21NkPNQTcZ.IsChecked = RGrNkc8m7fV.SlabRebarResults.Count > 0;
		}
	}

	[CompilerGenerated]
	private void fOfNklRR7iw(object sender, TextChangedEventArgs e)
	{
		string value = VdUNkv9455O.Text.Trim().ToLower();
		foreach (IgG8v8GIvSJDLx7CMIEI item in OqXNkBK8YFO)
		{
			bool flag = string.IsNullOrEmpty(value) || item.Label.ToLower().Contains(value);
			item.CheckBoxControl.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	[CompilerGenerated]
	private void QepNkMMosJU(object sender, RoutedEventArgs e)
	{
		foreach (IgG8v8GIvSJDLx7CMIEI item in OqXNkBK8YFO)
		{
			if (item.CheckBoxControl.Visibility == Visibility.Visible)
			{
				item.CheckBoxControl.IsChecked = true;
			}
		}
	}

	[CompilerGenerated]
	private void aNBNk9TvyjE(object sender, RoutedEventArgs e)
	{
		foreach (IgG8v8GIvSJDLx7CMIEI item in OqXNkBK8YFO)
		{
			if (item.CheckBoxControl.Visibility == Visibility.Visible)
			{
				item.CheckBoxControl.IsChecked = false;
			}
		}
	}

	[CompilerGenerated]
	private void sfpNkxcFvxh(object sender, RoutedEventArgs e)
	{
		foreach (OoqJ1eGIwAFMAtvYSS1t item in iIoNkGI8dYC)
		{
			item.CheckBoxControl.IsChecked = true;
		}
	}

	[CompilerGenerated]
	private void eCWNkmCVxrq(object sender, RoutedEventArgs e)
	{
		foreach (OoqJ1eGIwAFMAtvYSS1t item in iIoNkGI8dYC)
		{
			item.CheckBoxControl.IsChecked = false;
		}
	}

	[CompilerGenerated]
	private void oHnNkjV4Vmx(object sender, RoutedEventArgs e)
	{
		uY9NksEwQBI();
	}

	[CompilerGenerated]
	private void qrJNkNnAFKU(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	internal static bool vWfTKa6phjCJjHAQZ3rC()
	{
		return n6Y1vC6pGrswquDYHawY == null;
	}
}

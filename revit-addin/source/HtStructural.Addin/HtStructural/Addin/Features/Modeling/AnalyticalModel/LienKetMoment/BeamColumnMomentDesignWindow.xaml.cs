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
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public partial class BeamColumnMomentDesignWindow : BaseWindow, IComponentConnector
{
	private readonly BeamColumnMomentDesignViewModel mRlxXkJpI5h;

	private readonly ExternalEvent IKQxXAEpfHU;

	private readonly BeamColumnMomentDesignExternalEventHandler sF2xXF1dpI6;

	private readonly DispatcherTimer T4GxXYXcqg4 = new DispatcherTimer
	{
		Interval = TimeSpan.FromMilliseconds(150.0)
	};

	private Point ALBxXdC3gI6;

	private double BGIxXpypivm = 40.0;

	private double TT1xXtFNXRS = 28.0;

	private double N42xXzLGfY1 = 1.0;

	private Vector3D rgtx0VhpNpc;

	private object aHGx0nI4W3g;

	private object pd3x0sMEkGb;

	private object G3bx0HoqIyr;

	private object zTlx0U8Tiwp;

	private object ctBx0LZcV4M;

	private object Itxx0C4JIVp;

	private bool tocx0itvD7b;

	private bool uXjx0eMmrnM;

	private Point mh1x0lLG0iV;

	private Point bO2x0MadlJf;

	private bool Pmex09V7DyK;

	private Point pSJx0xqM3nD;

	private Point ewMx0mLMXod;

	private bool upJx03hqbfa;

	private static object bjar3c6xzdKDIZa1PMtW;

	public BeamColumnMomentDesignWindow(BeamColumnMomentDesignViewModel beamColumnMomentDesignViewModel_1, ExternalEvent externalEvent_1 = null, BeamColumnMomentDesignExternalEventHandler beamColumnMomentDesignExternalEventHandler_1 = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		BeamColumnMomentDesignWindow JWDbDQ32tog = this;
		InitializeComponent();
		mRlxXkJpI5h = beamColumnMomentDesignViewModel_1;
		IKQxXAEpfHU = externalEvent_1;
		sF2xXF1dpI6 = beamColumnMomentDesignExternalEventHandler_1;
		DataContext = beamColumnMomentDesignViewModel_1;
		SGUxrWwghXA();
		T4GxXYXcqg4.Tick += (object? sender, EventArgs e) =>
		{
			JWDbDQ32tog.T4GxXYXcqg4.Stop();
			JWDbDQ32tog.tO8xrtCmh9X();
		};
		BeamColumnMomentDesignViewModel beamColumnMomentDesignViewModel2 = beamColumnMomentDesignViewModel_1;
		beamColumnMomentDesignViewModel2.PreviewChanged = (Action)Delegate.Combine(beamColumnMomentDesignViewModel2.PreviewChanged, new Action(fsIxrSNlbAX));
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			JWDbDQ32tog.tO8xrtCmh9X();
			JWDbDQ32tog.cXKxr1ThrL7();
		};
		((FrameworkElement)PreviewHost).SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			JWDbDQ32tog.HeTxrpYWXsN();
		};
		Closed += (object? sender, EventArgs e) =>
		{
			JWDbDQ32tog.T4GxXYXcqg4.Stop();
			BeamColumnMomentDesignViewModel beamColumnMomentDesignViewModel3 = beamColumnMomentDesignViewModel_1;
			beamColumnMomentDesignViewModel3.PreviewChanged = (Action)Delegate.Remove(beamColumnMomentDesignViewModel3.PreviewChanged, new Action(JWDbDQ32tog.fsIxrSNlbAX));
			beamColumnMomentDesignViewModel_1.Dispose();
		};
	}

	private void fsIxrSNlbAX()
	{
		HeTxrpYWXsN();
		cXKxr1ThrL7();
	}

	private void SGUxrWwghXA()
	{
		((Panel)InputFields).Children.Clear();
		Group("1. Tiết diện Dầm I (mm)", "BeamName|Tên dầm;Story|Tầng;Location|Vị trí;BeamHeightMm|H dầm;BeamFlangeWidthMm|B dầm;BeamWebThicknessMm|tw dầm;BeamFlangeThicknessMm|tf dầm;BeamRootRadiusMm|r lượn dầm", (StackPanel stackPanel_1) =>
		{
			aHGx0nI4W3g = WjYxr5UvnMc(stackPanel_1, "Dầm mẫu", mRlxXkJpI5h.BeamPresets);
			((Selector)aHGx0nI4W3g).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)aHGx0nI4W3g).SelectedItem != null)
				{
					BeamColumnMomentSectionPreset beamColumnMomentSectionPreset2 = (BeamColumnMomentSectionPreset)((Selector)aHGx0nI4W3g).SelectedItem;
					BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
					input.BeamName = beamColumnMomentSectionPreset2.Name;
					input.BeamHeightMm = beamColumnMomentSectionPreset2.HeightMm;
					input.BeamFlangeWidthMm = beamColumnMomentSectionPreset2.FlangeWidthMm;
					input.BeamWebThicknessMm = beamColumnMomentSectionPreset2.WebThicknessMm;
					input.BeamFlangeThicknessMm = beamColumnMomentSectionPreset2.FlangeThicknessMm;
					if (mRlxXkJpI5h.AutoSyncSettings)
					{
						mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
					}
					mRlxXkJpI5h.nqLx6IdkKpE();
				}
			};
		});
		Group("2. Tiết diện Cột H/I (mm)", "ColumnName|Tên cột;ColHeightMm|H cột;ColFlangeWidthMm|B cột;ColWebThicknessMm|tw cột;ColFlangeThicknessMm|tf cột;ColRootRadiusMm|r lượn cột", (StackPanel stackPanel_1) =>
		{
			pd3x0sMEkGb = WjYxr5UvnMc(stackPanel_1, "Cột mẫu", mRlxXkJpI5h.ColumnPresets);
			((Selector)pd3x0sMEkGb).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)pd3x0sMEkGb).SelectedItem != null)
				{
					BeamColumnMomentSectionPreset beamColumnMomentSectionPreset2 = (BeamColumnMomentSectionPreset)((Selector)pd3x0sMEkGb).SelectedItem;
					BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
					input.ColumnName = beamColumnMomentSectionPreset2.Name;
					input.ColHeightMm = beamColumnMomentSectionPreset2.HeightMm;
					input.ColFlangeWidthMm = beamColumnMomentSectionPreset2.FlangeWidthMm;
					input.ColWebThicknessMm = beamColumnMomentSectionPreset2.WebThicknessMm;
					input.ColFlangeThicknessMm = beamColumnMomentSectionPreset2.FlangeThicknessMm;
					if (beamColumnMomentSectionPreset2.RootRadiusMm > 0.0)
					{
						input.ColRootRadiusMm = beamColumnMomentSectionPreset2.RootRadiusMm;
					}
					if (mRlxXkJpI5h.AutoSyncSettings)
					{
						mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
					}
					mRlxXkJpI5h.nqLx6IdkKpE();
				}
			};
		});
		Group("3. Bản mặt bích (mm)", "EndPlatePattern|Kiểu mặt bích;PlateHeightMm|H bản bích;PlateWidthMm|B bản bích;PlateThicknessMm|t bản bích;SteelGrade|Mác thép;SteelFyMpa|fy thép (MPa);SteelFuMpa|fu thép (MPa);GammaM|Hệ số γm;GammaC|Hệ số γc;GammaB|Hệ số γb", (StackPanel stackPanel_1) =>
		{
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Margin = new Thickness(2.0, 2.0, 2.0, 4.0)
			};
			Button button = new Button
			{
				Content = "⚡ Vừa khít Hmb",
				Style = (Style)FindResource("DefaultButtonStyle"),
				Height = 22.0,
				Padding = new Thickness(6.0, 0.0, 6.0, 0.0),
				Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
				ToolTip = "Tự động tính chiều cao bản bích Hmb vừa khít theo bu lông và mép F"
			};
			button.Click += (object sender, RoutedEventArgs e) =>
			{
				mRlxXkJpI5h.aaGx6wlMAsY();
				mRlxXkJpI5h.nqLx6IdkKpE();
			};
			Button button2 = new Button
			{
				Content = "⚡ Khớp cánh Bmb",
				Style = (Style)FindResource("DefaultButtonStyle"),
				Height = 22.0,
				Padding = new Thickness(6.0, 0.0, 6.0, 0.0),
				ToolTip = "Tự động đặt bề rộng bản bích Bmb bằng bề rộng cánh dầm (hoặc cột)"
			};
			button2.Click += (object sender, RoutedEventArgs e) =>
			{
				mRlxXkJpI5h.q89x6QrMWg7();
				mRlxXkJpI5h.nqLx6IdkKpE();
			};
			stackPanel.Children.Add(button);
			stackPanel.Children.Add(button2);
			stackPanel_1.Children.Add(stackPanel);
			G3bx0HoqIyr = WjYxr5UvnMc(stackPanel_1, "Thép mẫu", mRlxXkJpI5h.SteelPresets);
			((Selector)G3bx0HoqIyr).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)G3bx0HoqIyr).SelectedItem != null)
				{
					BeamColumnMomentSteelPreset beamColumnMomentSteelPreset = (BeamColumnMomentSteelPreset)((Selector)G3bx0HoqIyr).SelectedItem;
					BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
					input.SteelGrade = beamColumnMomentSteelPreset.Name;
					input.SteelFyMpa = beamColumnMomentSteelPreset.FyMpa;
					input.SteelFuMpa = beamColumnMomentSteelPreset.FuMpa;
					input.GammaM = beamColumnMomentSteelPreset.GammaM;
					if (mRlxXkJpI5h.AutoSyncSettings)
					{
						mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
					}
					mRlxXkJpI5h.nqLx6IdkKpE();
				}
			};
		});
		Group("4. Bu lông liên kết (mm, MPa)", "BoltGrade|Cấp bền bu lông;BoltDiameterMm|Đường kính d (mm);BoltGrossAreaMm2|Diện tích thô Ab;BoltNetAreaMm2|Diện tích thực Abn;BoltFvbMpa|Cường độ cắt fvb;BoltFtbMpa|Cường độ kéo ftb;BoltFcbMpa|Cường độ ép mặt fcb", (StackPanel stackPanel_1) =>
		{
			zTlx0U8Tiwp = WjYxr5UvnMc(stackPanel_1, "Cỡ bu lông mẫu", mRlxXkJpI5h.BoltSizePresets);
			((Selector)zTlx0U8Tiwp).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)zTlx0U8Tiwp).SelectedItem != null)
				{
					BeamColumnMomentBoltSizePreset beamColumnMomentBoltSizePreset2 = (BeamColumnMomentBoltSizePreset)((Selector)zTlx0U8Tiwp).SelectedItem;
					BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
					input.BoltDiameterMm = beamColumnMomentBoltSizePreset2.DiameterMm;
					input.BoltGrossAreaMm2 = beamColumnMomentBoltSizePreset2.GrossAreaMm2;
					input.BoltNetAreaMm2 = beamColumnMomentBoltSizePreset2.NetAreaMm2;
					if (!(beamColumnMomentBoltSizePreset2.DefaultFMm <= 0.0))
					{
						input.DistFMm = beamColumnMomentBoltSizePreset2.DefaultFMm;
					}
					if (!(beamColumnMomentBoltSizePreset2.DefaultBMm <= 0.0))
					{
						input.DistBMm = beamColumnMomentBoltSizePreset2.DefaultBMm;
					}
					if (!(beamColumnMomentBoltSizePreset2.DefaultCMm <= 0.0))
					{
						input.DistCMm = beamColumnMomentBoltSizePreset2.DefaultCMm;
					}
					if (!(beamColumnMomentBoltSizePreset2.DefaultPMm <= 0.0))
					{
						input.DistPMm = beamColumnMomentBoltSizePreset2.DefaultPMm;
					}
					if (mRlxXkJpI5h.AutoSyncSettings)
					{
						mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
					}
					mRlxXkJpI5h.nqLx6IdkKpE();
				}
			};
			ctBx0LZcV4M = WjYxr5UvnMc(stackPanel_1, "Cấp bền mẫu", mRlxXkJpI5h.BoltGradePresets);
			((Selector)ctBx0LZcV4M).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)ctBx0LZcV4M).SelectedItem != null)
				{
					BeamColumnMomentBoltGradePreset beamColumnMomentBoltGradePreset2 = (BeamColumnMomentBoltGradePreset)((Selector)ctBx0LZcV4M).SelectedItem;
					BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
					input.BoltGrade = beamColumnMomentBoltGradePreset2.GradeName;
					input.BoltFvbMpa = beamColumnMomentBoltGradePreset2.FvbMpa;
					input.BoltFtbMpa = beamColumnMomentBoltGradePreset2.FtbMpa;
					if (mRlxXkJpI5h.AutoSyncSettings)
					{
						mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
					}
					mRlxXkJpI5h.nqLx6IdkKpE();
				}
			};
		});
		Group("5. Bố trí bu lông (mm)", "BoltRowCount|Số hàng bu lông;BoltGaugeGMm|Khoảng cách 2 cột bu lông G (mm);DistFMm|Cữ mép bản bích F (mm);DistBMm|Hàng ngoài đến cánh B (mm);DistCMm|Cánh đến hàng trong C (mm);DistPMm|Bước bu lông trong bụng P (mm);TopLayers|Chuỗi TopLayers (IDEA);BottomLayers|Chuỗi BottomLayers (IDEA)", (StackPanel stackPanel_1) =>
		{
			Itxx0C4JIVp = WjYxr5UvnMc(stackPanel_1, "Cấu hình bu lông mẫu", mRlxXkJpI5h.BoltLayoutPresets);
			((Selector)Itxx0C4JIVp).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)Itxx0C4JIVp).SelectedItem != null)
				{
					BeamColumnMomentBoltLayoutPreset beamColumnMomentBoltLayoutPreset = (BeamColumnMomentBoltLayoutPreset)((Selector)Itxx0C4JIVp).SelectedItem;
					mRlxXkJpI5h.kNpx6heRAR8(beamColumnMomentBoltLayoutPreset.Key);
					mRlxXkJpI5h.nqLx6IdkKpE();
				}
			};
		});
		Group("6. Sườn gia cường mặt bích (mm)", "StiffenerPattern|Kiểu sườn;StiffenerThicknessMm|Dày sườn ts;StiffenerLengthMm|Chiều dài sườn Ls;StiffenerHeightMm|Chiều cao sườn hs");
		Group("7. Đường hàn dầm - mặt bích (mm, MPa)", "WeldMethod|Công nghệ hàn;WeldElectrode|Que hàn;WeldFwunMpa|fwun que hàn (MPa);WeldFlangeLegHwfMm|hf hàn cánh;WeldWebLegHwwMm|hf hàn bụng;WeldBetaF|Hệ số βf;WeldBetaS|Hệ số βs");
		Group("8. Sườn ngang cột (Continuity Plates)", "HasColumnStiffeners|Bố trí sườn ngang cột;ColumnStiffenerThicknessMm|Dày sườn tcs;ColumnStiffenerWidthMm|Vươn sườn bcs;ColumnStiffenerWeldMm|hf hàn sườn cột");
	}

	private void Group(string title, string fields, Action<StackPanel> prependRows = null)
	{
		StackPanel stackPanel = new StackPanel();
		prependRows?.Invoke(stackPanel);
		string[] array = fields.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('|');
			PropertyInfo property = typeof(BeamColumnMomentDesignInput).GetProperty(array2[0]);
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
				Width = new GridLength(180.0)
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
			FrameworkElement element;
			if (!(property.PropertyType == typeof(bool)))
			{
				if (!property.PropertyType.IsEnum)
				{
					System.Windows.Controls.TextBox textBox = new System.Windows.Controls.TextBox();
					textBox.MinWidth = 70.0;
					textBox.Height = 22.0;
					textBox.FontSize = 11.0;
					textBox.VerticalContentAlignment = VerticalAlignment.Center;
					textBox.SetBinding(System.Windows.Controls.TextBox.TextProperty, binding);
					textBox.TextChanged += (object sender, TextChangedEventArgs e) =>
					{
						aJUxr8JcJUN();
					};
					element = textBox;
				}
				else
				{
					System.Windows.Controls.ComboBox comboBox = new System.Windows.Controls.ComboBox();
					comboBox.ItemsSource = Enum.GetValues(property.PropertyType);
					comboBox.SetBinding(Selector.SelectedItemProperty, binding);
					comboBox.SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
					{
						aJUxr8JcJUN();
					};
					element = comboBox;
				}
			}
			else
			{
				CheckBox checkBox = new CheckBox();
				checkBox.SetBinding(System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty, binding);
				checkBox.Click += (object sender, RoutedEventArgs e) =>
				{
					aJUxr8JcJUN();
				};
				element = checkBox;
			}
			Grid.SetColumn(element, 1);
			grid.Children.Add(element);
			stackPanel.Children.Add(grid);
		}
		((Panel)InputFields).Children.Add(new Expander
		{
			Header = title,
			Content = stackPanel,
			IsExpanded = (((Panel)InputFields).Children.Count < 6),
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
			FontWeight = FontWeights.SemiBold
		});
	}

	private void aJUxr8JcJUN()
	{
		if (!tocx0itvD7b && mRlxXkJpI5h?.Input != null)
		{
			if (mRlxXkJpI5h.AutoSyncSettings)
			{
				mRlxXkJpI5h.DKyx6fRlJu3(mRlxXkJpI5h.Input, bool_2: false);
			}
			mRlxXkJpI5h.nqLx6IdkKpE();
		}
	}

	private System.Windows.Controls.ComboBox WjYxr5UvnMc<T>(StackPanel stackPanel_1, string string_0, IEnumerable<T> ienumerable_0)
	{
		Grid grid = new Grid
		{
			Margin = new Thickness(2.0, 3.0, 2.0, 3.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(180.0)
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
		System.Windows.Controls.ComboBox comboBox = new System.Windows.Controls.ComboBox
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

	private void cXKxr1ThrL7()
	{
		BeamColumnMomentDesignInput otUbDyAvR1N = mRlxXkJpI5h.Input;
		if (otUbDyAvR1N == null || tocx0itvD7b)
		{
			return;
		}
		tocx0itvD7b = true;
		try
		{
			if (aHGx0nI4W3g != null)
			{
				((Selector)aHGx0nI4W3g).SelectedItem = mRlxXkJpI5h.BeamPresets.FirstOrDefault((BeamColumnMomentSectionPreset b) => b.Name == otUbDyAvR1N.BeamName);
			}
			if (pd3x0sMEkGb != null)
			{
				((Selector)pd3x0sMEkGb).SelectedItem = mRlxXkJpI5h.ColumnPresets.FirstOrDefault((BeamColumnMomentSectionPreset c) => c.Name == otUbDyAvR1N.ColumnName);
			}
			if (G3bx0HoqIyr != null)
			{
				((Selector)G3bx0HoqIyr).SelectedItem = mRlxXkJpI5h.SteelPresets.FirstOrDefault((BeamColumnMomentSteelPreset s) => s.Name == otUbDyAvR1N.SteelGrade);
			}
			if (ctBx0LZcV4M != null)
			{
				((Selector)ctBx0LZcV4M).SelectedItem = mRlxXkJpI5h.BoltGradePresets.FirstOrDefault((BeamColumnMomentBoltGradePreset b) => b.GradeName == otUbDyAvR1N.BoltGrade);
			}
			if (zTlx0U8Tiwp != null)
			{
				((Selector)zTlx0U8Tiwp).SelectedItem = mRlxXkJpI5h.BoltSizePresets.FirstOrDefault((BeamColumnMomentBoltSizePreset b) => Math.Abs(b.DiameterMm - otUbDyAvR1N.BoltDiameterMm) < 0.1);
			}
			if (Itxx0C4JIVp != null)
			{
				((Selector)Itxx0C4JIVp).SelectedItem = mRlxXkJpI5h.BoltLayoutPresets.FirstOrDefault((BeamColumnMomentBoltLayoutPreset p) => p.Key == otUbDyAvR1N.BoltLayoutPresetKey);
			}
		}
		finally
		{
			tocx0itvD7b = false;
		}
	}

	private void yQwxr7seSb4(Action action_1)
	{
		try
		{
			action_1();
		}
		catch (Exception ex)
		{
			mRlxXkJpI5h.Status = "Lỗi: " + ex.Message;
		}
	}

	private void WxlxrOZ9Vl8(object sender, RoutedEventArgs e)
	{
		mRlxXkJpI5h.Qagx6WcS99K();
	}

	private void VwAxrqemyoP(object sender, RoutedEventArgs e)
	{
		mRlxXkJpI5h.BQIx68BOZu0();
	}

	private void LEpxrg5vlGc(object sender, RoutedEventArgs e)
	{
		mRlxXkJpI5h.Kp6x6SKKA0x();
	}

	private void cVHxraVIiAO(object sender, RoutedEventArgs e)
	{
		mRlxXkJpI5h.nqLx6IdkKpE();
	}

	private void E6KxrKeAapl(object sender, RoutedEventArgs e)
	{
		mRlxXkJpI5h.p9Ax6ydJNpg();
	}

	private void LoadCombos(object sender, RoutedEventArgs e)
	{
		yQwxr7seSb4(() =>
		{
			List<string> list = BeamColumnMomentEtabsReader.cYlxrvnNM7r();
			mRlxXkJpI5h.EtabsCombos.Clear();
			foreach (string item in list)
			{
				mRlxXkJpI5h.EtabsCombos.Add(new BeamColumnMomentEtabsComboItem
				{
					Name = item,
					IsSelected = true
				});
			}
			mRlxXkJpI5h.Status = $"Đã tải {list.Count} tổ hợp từ ETABS. Tick các tổ hợp cần kiểm toán và bấm Lấy từ ETABS.";
		});
	}

	private void eOExrEDJMRg(object sender, RoutedEventArgs e)
	{
		yQwxr7seSb4(() =>
		{
			List<string> list = (from c in mRlxXkJpI5h.EtabsCombos
				where c.IsSelected
				select c.Name).ToList();
			if (list.Count == 0)
			{
				List<string> list2 = BeamColumnMomentEtabsReader.cYlxrvnNM7r();
				if (list2 == null || list2.Count == 0)
				{
					mRlxXkJpI5h.Status = "Không tìm thấy tổ hợp nào trong ETABS.";
					return;
				}
				mRlxXkJpI5h.EtabsCombos.Clear();
				foreach (string item in list2)
				{
					mRlxXkJpI5h.EtabsCombos.Add(new BeamColumnMomentEtabsComboItem
					{
						Name = item,
						IsSelected = true
					});
				}
				list = list2;
			}
			List<MomentForceCombo> list3 = BeamColumnMomentEtabsReader.NTmxrBkarlj(list, out var string_, out var double_, out var double_2, out var double_3, out var double_4, out var string_2, out var double_5, out var double_6, out var double_7, out var double_8);
			if (list3.Count <= 0 || mRlxXkJpI5h.Input == null)
			{
				mRlxXkJpI5h.Status = "Không tìm thấy nội lực dầm được chọn trong ETABS.";
			}
			else
			{
				mRlxXkJpI5h.Input.Combos.Clear();
				foreach (MomentForceCombo item2 in list3)
				{
					mRlxXkJpI5h.Input.Combos.Add(item2);
				}
				if (!string.IsNullOrEmpty(string_))
				{
					mRlxXkJpI5h.Input.BeamName = string_;
				}
				if (!(double_ <= 0.0))
				{
					mRlxXkJpI5h.Input.BeamHeightMm = double_;
				}
				if (!(double_2 <= 0.0))
				{
					mRlxXkJpI5h.Input.BeamFlangeWidthMm = double_2;
				}
				if (!(double_3 <= 0.0))
				{
					mRlxXkJpI5h.Input.BeamWebThicknessMm = double_3;
				}
				if (!(double_4 <= 0.0))
				{
					mRlxXkJpI5h.Input.BeamFlangeThicknessMm = double_4;
				}
				if (!string.IsNullOrEmpty(string_2))
				{
					mRlxXkJpI5h.Input.ColumnName = string_2;
				}
				if (!(double_5 <= 0.0))
				{
					mRlxXkJpI5h.Input.ColHeightMm = double_5;
				}
				if (!(double_6 <= 0.0))
				{
					mRlxXkJpI5h.Input.ColFlangeWidthMm = double_6;
				}
				if (!(double_7 <= 0.0))
				{
					mRlxXkJpI5h.Input.ColWebThicknessMm = double_7;
				}
				if (!(double_8 <= 0.0))
				{
					mRlxXkJpI5h.Input.ColFlangeThicknessMm = double_8;
				}
				mRlxXkJpI5h.nqLx6IdkKpE();
				mRlxXkJpI5h.Status = $"Đã nạp {list3.Count} tổ hợp nội lực từ dầm {string_} trong ETABS.";
			}
		});
	}

	private void rbExr435aYO(object sender, RoutedEventArgs e)
	{
		mRlxXkJpI5h.GBex65qGYTS();
	}

	private void iRqxrorRcYP(object sender, RoutedEventArgs e)
	{
		yQwxr7seSb4(() =>
		{
			if (mRlxXkJpI5h.Output != null)
			{
				Clipboard.SetText(mRlxXkJpI5h.Output.FullExplanationText ?? "");
				mRlxXkJpI5h.Status = "Đã sao chép thuyết minh vào Clipboard.";
			}
		});
	}

	private void sCIxrkTxY7A(object sender, RoutedEventArgs e)
	{
		yQwxr7seSb4(() =>
		{
			if (mRlxXkJpI5h.SelectedItem != null)
			{
				string path = BeamColumnMomentReportBuilder.cWPxrmakfKM(mRlxXkJpI5h.SelectedItem, (FrameworkElement)PreviewHost);
				mRlxXkJpI5h.Status = "Đã xuất thuyết minh HTML thành công: " + Path.GetFileName(path);
			}
		});
	}

	private void EPyxrADKlv5(object sender, RoutedEventArgs e)
	{
		yQwxr7seSb4(() =>
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Bảng kiểm toán CSV (Excel)|*.csv",
				FileName = $"BangKiemToan_LienKetMoment_{DateTime.Now:yyyyMMdd_HHmm}.csv"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				BeamColumnMomentReportBuilder.naXxrNK7fhj(mRlxXkJpI5h.Items, saveFileDialog.FileName);
				mRlxXkJpI5h.Status = "Đã xuất bảng kiểm toán CSV thành công: " + Path.GetFileName(saveFileDialog.FileName);
			}
		});
	}

	private void lrCxrFntalS(object sender, RoutedEventArgs e)
	{
		yQwxr7seSb4(() =>
		{
			if (mRlxXkJpI5h.Input != null)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Preset JSON|*.json",
					FileName = "LienKetMoment_" + mRlxXkJpI5h.Input.ConnectionId + ".json"
				};
				if (saveFileDialog.ShowDialog(this) == true)
				{
					BeamColumnMomentDesignInput value = mRlxXkJpI5h.Input.Clone();
					File.WriteAllText(saveFileDialog.FileName, JsonConvert.SerializeObject(value, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					mRlxXkJpI5h.Status = "Đã lưu preset: " + saveFileDialog.FileName;
				}
			}
		});
	}

	private void of7xrYNFKOm(object sender, RoutedEventArgs e)
	{
		yQwxr7seSb4(() =>
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "Preset JSON|*.json"
			};
			if (openFileDialog.ShowDialog(this) == true)
			{
				BeamColumnMomentDesignInput beamColumnMomentDesignInput = JsonConvert.DeserializeObject<BeamColumnMomentDesignInput>(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
				if (beamColumnMomentDesignInput == null)
				{
					throw new InvalidOperationException("Preset rỗng.");
				}
				BeamColumnMomentConnectionItem beamColumnMomentConnectionItem = new BeamColumnMomentConnectionItem
				{
					Input = beamColumnMomentDesignInput
				};
				mRlxXkJpI5h.Items.Add(beamColumnMomentConnectionItem);
				mRlxXkJpI5h.SelectedItem = beamColumnMomentConnectionItem;
				mRlxXkJpI5h.nqLx6IdkKpE();
				mRlxXkJpI5h.Status = "Đã nạp preset từ " + openFileDialog.FileName;
			}
		});
	}

	private void IgOxrd3PkJu(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void HeTxrpYWXsN()
	{
		T4GxXYXcqg4.Stop();
		T4GxXYXcqg4.Start();
	}

	private void tO8xrtCmh9X()
	{
		Preview.Children.Clear();
		((Panel)DimensionOverlay).Children.Clear();
		if (mRlxXkJpI5h.Input == null)
		{
			return;
		}
		try
		{
			Color color_ = UQixrzV498W("AccentBrush");
			Color color_2 = UQixrzV498W("GoldBrush");
			Color color_3 = Color.FromRgb(38, 50, 56);
			Model3DGroup content = BeamColumnMoment3DPreviewBuilder.YExxrHNmE63(mRlxXkJpI5h.Input, mRlxXkJpI5h.Output, color_, color_2, color_3);
			Preview.Children.Add(new ModelVisual3D
			{
				Content = content
			});
			double num = Math.Max(Math.Max(mRlxXkJpI5h.Input.PlateHeightMm, mRlxXkJpI5h.Input.BeamHeightMm), Math.Max(mRlxXkJpI5h.Input.ColHeightMm, mRlxXkJpI5h.Input.ColFlangeWidthMm));
			double num2 = Math.Max(150.0, num) * 3.5 / N42xXzLGfY1;
			double num3 = BGIxXpypivm * Math.PI / 180.0;
			double num4 = TT1xXtFNXRS * Math.PI / 180.0;
			Point3D point3D = new Point3D(rgtx0VhpNpc.X, rgtx0VhpNpc.Y, rgtx0VhpNpc.Z);
			Point3D point3D2 = point3D + new Vector3D(num2 * Math.Cos(num4) * Math.Cos(num3), num2 * Math.Cos(num4) * Math.Sin(num3), num2 * Math.Sin(num4));
			Preview.Camera = new PerspectiveCamera(point3D2, point3D - point3D2, new Vector3D(0.0, 0.0, 1.0), 40.0)
			{
				NearPlaneDistance = 1.0,
				FarPlaneDistance = num2 + num * 12.0
			};
			object showDimensions = ShowDimensions;
			if (showDimensions != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensions).IsChecked == true)
			{
				BeamColumnMoment3DPreviewBuilder.ejSxrexW22V((Canvas)DimensionOverlay, (PerspectiveCamera)Preview.Camera, mRlxXkJpI5h.Input, UQixrzV498W("TextPrimaryBrush"), ((FrameworkElement)PreviewHost).ActualWidth, ((FrameworkElement)PreviewHost).ActualHeight);
			}
			otUxXVKO57s();
			kvVxXMIZg9E();
		}
		catch (Exception ex)
		{
			mRlxXkJpI5h.Status = "Preview lỗi: " + ex.Message;
		}
	}

	private Color UQixrzV498W(string string_0)
	{
		if (!(FindResource(string_0) is SolidColorBrush solidColorBrush))
		{
			return Colors.DodgerBlue;
		}
		return solidColorBrush.Color;
	}

	private void otUxXVKO57s()
	{
		if (PanelCanvas != null && mRlxXkJpI5h.Input != null)
		{
			BeamColumnMoment3DPreviewBuilder.NRYxrlChFsS((Canvas)PanelCanvas, mRlxXkJpI5h.Input, mRlxXkJpI5h.Output, UQixrzV498W("AccentBrush"), UQixrzV498W("GoldBrush"));
		}
	}

	private void lN4xXnQBdCF(object sender, SizeChangedEventArgs e)
	{
		otUxXVKO57s();
	}

	private void QsuxXsV2Ptd(object sender, MouseWheelEventArgs e)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (qlsx0cCAAKW != null && Qpjx0TNZVV6 != null)
		{
			double scaleX = qlsx0cCAAKW.ScaleX;
			double num = ((e.Delta > 0) ? 1.15 : 0.8695652173913044);
			double num2 = Math.Max(0.2, Math.Min(10.0, scaleX * num));
			Point position = e.GetPosition((IInputElement)PanelCanvasHost);
			double num3 = (position.X - Qpjx0TNZVV6.X) / scaleX;
			double num4 = (position.Y - Qpjx0TNZVV6.Y) / scaleX;
			qlsx0cCAAKW.ScaleX = num2;
			qlsx0cCAAKW.ScaleY = num2;
			Qpjx0TNZVV6.X = position.X - num3 * num2;
			Qpjx0TNZVV6.Y = position.Y - num4 * num2;
			e.Handled = true;
		}
	}

	private void NMYxXHAb2NH(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (e.LeftButton == MouseButtonState.Pressed || e.MiddleButton == MouseButtonState.Pressed)
		{
			uXjx0eMmrnM = true;
			mh1x0lLG0iV = e.GetPosition((IInputElement)PanelCanvasHost);
			bO2x0MadlJf = new Point(Qpjx0TNZVV6.X, Qpjx0TNZVV6.Y);
			((UIElement)PanelCanvasHost).CaptureMouse();
			((FrameworkElement)PanelCanvasHost).Cursor = Cursors.Hand;
			e.Handled = true;
		}
	}

	private void RcoxXUSRhr4(object sender, MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (uXjx0eMmrnM)
		{
			Vector val = e.GetPosition((IInputElement)PanelCanvasHost) - mh1x0lLG0iV;
			Qpjx0TNZVV6.X = bO2x0MadlJf.X + val.X;
			Qpjx0TNZVV6.Y = bO2x0MadlJf.Y + val.Y;
		}
	}

	private void IPGxXL4aTYu(object sender, MouseButtonEventArgs e)
	{
		if (uXjx0eMmrnM)
		{
			uXjx0eMmrnM = false;
			((UIElement)PanelCanvasHost).ReleaseMouseCapture();
			((FrameworkElement)PanelCanvasHost).Cursor = Cursors.Arrow;
			e.Handled = true;
		}
	}

	private void CdAxXCPpSkD(object sender, MouseEventArgs e)
	{
		uXjx0eMmrnM = false;
		((FrameworkElement)PanelCanvasHost).Cursor = Cursors.Arrow;
	}

	private void s5SxXiA8OYg(object sender, RoutedEventArgs e)
	{
		if (qlsx0cCAAKW != null && Qpjx0TNZVV6 != null)
		{
			double scaleX = qlsx0cCAAKW.ScaleX;
			double num = Math.Min(10.0, scaleX * 1.2);
			double num2 = ((FrameworkElement)PanelCanvasHost).ActualWidth / 2.0;
			double num3 = ((FrameworkElement)PanelCanvasHost).ActualHeight / 2.0;
			double num4 = (num2 - Qpjx0TNZVV6.X) / scaleX;
			double num5 = (num3 - Qpjx0TNZVV6.Y) / scaleX;
			qlsx0cCAAKW.ScaleX = num;
			qlsx0cCAAKW.ScaleY = num;
			Qpjx0TNZVV6.X = num2 - num4 * num;
			Qpjx0TNZVV6.Y = num3 - num5 * num;
		}
	}

	private void OEpxXe6bWeM(object sender, RoutedEventArgs e)
	{
		if (qlsx0cCAAKW != null && Qpjx0TNZVV6 != null)
		{
			double scaleX = qlsx0cCAAKW.ScaleX;
			double num = Math.Max(0.2, scaleX / 1.2);
			double num2 = ((FrameworkElement)PanelCanvasHost).ActualWidth / 2.0;
			double num3 = ((FrameworkElement)PanelCanvasHost).ActualHeight / 2.0;
			double num4 = (num2 - Qpjx0TNZVV6.X) / scaleX;
			double num5 = (num3 - Qpjx0TNZVV6.Y) / scaleX;
			qlsx0cCAAKW.ScaleX = num;
			qlsx0cCAAKW.ScaleY = num;
			Qpjx0TNZVV6.X = num2 - num4 * num;
			Qpjx0TNZVV6.Y = num3 - num5 * num;
		}
	}

	private void jx2xXlrb5Sl(object sender, RoutedEventArgs e)
	{
		if (qlsx0cCAAKW != null && Qpjx0TNZVV6 != null)
		{
			qlsx0cCAAKW.ScaleX = 1.0;
			qlsx0cCAAKW.ScaleY = 1.0;
			Qpjx0TNZVV6.X = 0.0;
			Qpjx0TNZVV6.Y = 0.0;
		}
		otUxXVKO57s();
	}

	private void kvVxXMIZg9E()
	{
		if (SideElevationCanvas != null && mRlxXkJpI5h.Input != null)
		{
			BeamColumnMoment3DPreviewBuilder.ucFxrMTGg61((Canvas)SideElevationCanvas, mRlxXkJpI5h.Input, mRlxXkJpI5h.Output, UQixrzV498W("AccentBrush"), UQixrzV498W("GoldBrush"));
		}
	}

	private void BfkxX9JWmIS(object sender, SizeChangedEventArgs e)
	{
		kvVxXMIZg9E();
	}

	private void w4axXxloUCG(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl { SelectedIndex: 1 })
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(kvVxXMIZg9E), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private void EaUxXm9bCpa(object sender, MouseWheelEventArgs e)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (d4vx0jbdIoy != null && sAKx0NDj3oW != null)
		{
			double scaleX = d4vx0jbdIoy.ScaleX;
			double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
			double num2 = Math.Max(0.2, Math.Min(10.0, scaleX * num));
			Point position = e.GetPosition((IInputElement)SideElevationHost);
			double num3 = (position.X - sAKx0NDj3oW.X) / scaleX;
			double num4 = (position.Y - sAKx0NDj3oW.Y) / scaleX;
			d4vx0jbdIoy.ScaleX = num2;
			d4vx0jbdIoy.ScaleY = num2;
			sAKx0NDj3oW.X = position.X - num3 * num2;
			sAKx0NDj3oW.Y = position.Y - num4 * num2;
			e.Handled = true;
		}
	}

	private void VJxxXj4dHGE(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (e.LeftButton == MouseButtonState.Pressed || e.MiddleButton == MouseButtonState.Pressed)
		{
			Pmex09V7DyK = true;
			pSJx0xqM3nD = e.GetPosition((IInputElement)SideElevationHost);
			ewMx0mLMXod = new Point(sAKx0NDj3oW.X, sAKx0NDj3oW.Y);
			((UIElement)SideElevationHost).CaptureMouse();
			((FrameworkElement)SideElevationHost).Cursor = Cursors.Hand;
			e.Handled = true;
		}
	}

	private void Dt9xXNrZHdL(object sender, MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (Pmex09V7DyK)
		{
			Vector val = e.GetPosition((IInputElement)SideElevationHost) - pSJx0xqM3nD;
			sAKx0NDj3oW.X = ewMx0mLMXod.X + val.X;
			sAKx0NDj3oW.Y = ewMx0mLMXod.Y + val.Y;
		}
	}

	private void v56xXcpn9jX(object sender, MouseButtonEventArgs e)
	{
		if (Pmex09V7DyK)
		{
			Pmex09V7DyK = false;
			((UIElement)SideElevationHost).ReleaseMouseCapture();
			((FrameworkElement)SideElevationHost).Cursor = Cursors.Arrow;
			e.Handled = true;
		}
	}

	private void UMFxXTD64Pr(object sender, MouseEventArgs e)
	{
		Pmex09V7DyK = false;
		((FrameworkElement)SideElevationHost).Cursor = Cursors.Arrow;
	}

	private void QJvxX3tjvoF(object sender, RoutedEventArgs e)
	{
		if (d4vx0jbdIoy != null && sAKx0NDj3oW != null)
		{
			double scaleX = d4vx0jbdIoy.ScaleX;
			double num = Math.Min(10.0, scaleX * 1.2);
			double num2 = ((FrameworkElement)SideElevationHost).ActualWidth / 2.0;
			double num3 = ((FrameworkElement)SideElevationHost).ActualHeight / 2.0;
			double num4 = (num2 - sAKx0NDj3oW.X) / scaleX;
			double num5 = (num3 - sAKx0NDj3oW.Y) / scaleX;
			d4vx0jbdIoy.ScaleX = num;
			d4vx0jbdIoy.ScaleY = num;
			sAKx0NDj3oW.X = num2 - num4 * num;
			sAKx0NDj3oW.Y = num3 - num5 * num;
		}
	}

	private void blTxXZJy72u(object sender, RoutedEventArgs e)
	{
		if (d4vx0jbdIoy != null && sAKx0NDj3oW != null)
		{
			double scaleX = d4vx0jbdIoy.ScaleX;
			double num = Math.Max(0.2, scaleX / 1.2);
			double num2 = ((FrameworkElement)SideElevationHost).ActualWidth / 2.0;
			double num3 = ((FrameworkElement)SideElevationHost).ActualHeight / 2.0;
			double num4 = (num2 - sAKx0NDj3oW.X) / scaleX;
			double num5 = (num3 - sAKx0NDj3oW.Y) / scaleX;
			d4vx0jbdIoy.ScaleX = num;
			d4vx0jbdIoy.ScaleY = num;
			sAKx0NDj3oW.X = num2 - num4 * num;
			sAKx0NDj3oW.Y = num3 - num5 * num;
		}
	}

	private void bhUxXPUlW2i(object sender, RoutedEventArgs e)
	{
		if (d4vx0jbdIoy != null && sAKx0NDj3oW != null)
		{
			d4vx0jbdIoy.ScaleX = 1.0;
			d4vx0jbdIoy.ScaleY = 1.0;
			sAKx0NDj3oW.X = 0.0;
			sAKx0NDj3oW.Y = 0.0;
		}
		kvVxXMIZg9E();
	}

	private void i2bxXRDjmL4(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl { SelectedIndex: 2 })
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(otUxXVKO57s), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private void DB2xXJJrpq8(object sender, RoutedEventArgs e)
	{
		HeTxrpYWXsN();
	}

	private void GqwxXDvlBHr(object sender, RoutedEventArgs e)
	{
		N42xXzLGfY1 = 1.0;
		rgtx0VhpNpc = default;
		BGIxXpypivm = 40.0;
		TT1xXtFNXRS = 28.0;
		tO8xrtCmh9X();
	}

	private void vf0xXb0Gvwi(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ALBxXdC3gI6 = e.GetPosition((IInputElement)PreviewHost);
		((UIElement)PreviewHost).CaptureMouse();
	}

	private void IetxXvUOqHl(object sender, MouseButtonEventArgs e)
	{
		((UIElement)PreviewHost).ReleaseMouseCapture();
	}

	private void lwixXBmcce3(object sender, MouseEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!((UIElement)PreviewHost).IsMouseCaptured)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)PreviewHost);
		Vector val = position - ALBxXdC3gI6;
		ALBxXdC3gI6 = position;
		if (e.LeftButton != MouseButtonState.Pressed)
		{
			if (Preview.Camera is PerspectiveCamera perspectiveCamera)
			{
				Vector3D vector3D = Vector3D.CrossProduct(perspectiveCamera.LookDirection, perspectiveCamera.UpDirection);
				vector3D.Normalize();
				Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, perspectiveCamera.LookDirection);
				vector3D2.Normalize();
				rgtx0VhpNpc += (-vector3D * val.X + vector3D2 * val.Y) * perspectiveCamera.LookDirection.Length / Math.Max(200.0, ((FrameworkElement)PreviewHost).ActualHeight);
			}
		}
		else
		{
			BGIxXpypivm -= val.X * 0.5;
			TT1xXtFNXRS = Math.Max(-80.0, Math.Min(80.0, TT1xXtFNXRS + val.Y * 0.5));
		}
		tO8xrtCmh9X();
	}

	private void B5wxXGM5VOh(object sender, MouseWheelEventArgs e)
	{
		N42xXzLGfY1 = Math.Max(0.2, Math.Min(6.0, N42xXzLGfY1 * ((e.Delta <= 0) ? (930.0 / 1023.0) : 1.1)));
		tO8xrtCmh9X();
		e.Handled = true;
	}

	private byte[] kKqxXhs8OX3()
	{
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(Math.Max(1, (int)((FrameworkElement)PreviewHost).ActualWidth * 2), Math.Max(1, (int)((FrameworkElement)PreviewHost).ActualHeight * 2), 192.0, 192.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render((Visual)PreviewHost);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using MemoryStream memoryStream = new MemoryStream();
		pngBitmapEncoder.Save(memoryStream);
		return memoryStream.ToArray();
	}

	private void C0YxXw6Wvv5(object sender, RoutedEventArgs e)
	{
		yQwxr7seSb4(() =>
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "PNG Image|*.png",
				FileName = "LienKetMoment_" + mRlxXkJpI5h.Input?.ConnectionId + ".png"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				File.WriteAllBytes(saveFileDialog.FileName, kKqxXhs8OX3());
				mRlxXkJpI5h.Status = "Đã lưu ảnh 3D thành công: " + saveFileDialog.FileName;
			}
		});
	}


	[CompilerGenerated]
	private void n6SxXQ7Mmkh(StackPanel stackPanel_1)
	{
		aHGx0nI4W3g = WjYxr5UvnMc(stackPanel_1, "Dầm mẫu", mRlxXkJpI5h.BeamPresets);
		((Selector)aHGx0nI4W3g).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)aHGx0nI4W3g).SelectedItem != null)
			{
				BeamColumnMomentSectionPreset beamColumnMomentSectionPreset2 = (BeamColumnMomentSectionPreset)((Selector)aHGx0nI4W3g).SelectedItem;
				BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
				input.BeamName = beamColumnMomentSectionPreset2.Name;
				input.BeamHeightMm = beamColumnMomentSectionPreset2.HeightMm;
				input.BeamFlangeWidthMm = beamColumnMomentSectionPreset2.FlangeWidthMm;
				input.BeamWebThicknessMm = beamColumnMomentSectionPreset2.WebThicknessMm;
				input.BeamFlangeThicknessMm = beamColumnMomentSectionPreset2.FlangeThicknessMm;
				if (mRlxXkJpI5h.AutoSyncSettings)
				{
					mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
				}
				mRlxXkJpI5h.nqLx6IdkKpE();
			}
		};
	}

	[CompilerGenerated]
	private void mZPxX6VGKZg(object sender, SelectionChangedEventArgs e)
	{
		if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)aHGx0nI4W3g).SelectedItem != null)
		{
			BeamColumnMomentSectionPreset beamColumnMomentSectionPreset2 = (BeamColumnMomentSectionPreset)((Selector)aHGx0nI4W3g).SelectedItem;
			BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
			input.BeamName = beamColumnMomentSectionPreset2.Name;
			input.BeamHeightMm = beamColumnMomentSectionPreset2.HeightMm;
			input.BeamFlangeWidthMm = beamColumnMomentSectionPreset2.FlangeWidthMm;
			input.BeamWebThicknessMm = beamColumnMomentSectionPreset2.WebThicknessMm;
			input.BeamFlangeThicknessMm = beamColumnMomentSectionPreset2.FlangeThicknessMm;
			if (mRlxXkJpI5h.AutoSyncSettings)
			{
				mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
			}
			mRlxXkJpI5h.nqLx6IdkKpE();
		}
	}

	[CompilerGenerated]
	private void eCPxXrAhb6A(StackPanel stackPanel_1)
	{
		pd3x0sMEkGb = WjYxr5UvnMc(stackPanel_1, "Cột mẫu", mRlxXkJpI5h.ColumnPresets);
		((Selector)pd3x0sMEkGb).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)pd3x0sMEkGb).SelectedItem != null)
			{
				BeamColumnMomentSectionPreset beamColumnMomentSectionPreset2 = (BeamColumnMomentSectionPreset)((Selector)pd3x0sMEkGb).SelectedItem;
				BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
				input.ColumnName = beamColumnMomentSectionPreset2.Name;
				input.ColHeightMm = beamColumnMomentSectionPreset2.HeightMm;
				input.ColFlangeWidthMm = beamColumnMomentSectionPreset2.FlangeWidthMm;
				input.ColWebThicknessMm = beamColumnMomentSectionPreset2.WebThicknessMm;
				input.ColFlangeThicknessMm = beamColumnMomentSectionPreset2.FlangeThicknessMm;
				if (beamColumnMomentSectionPreset2.RootRadiusMm > 0.0)
				{
					input.ColRootRadiusMm = beamColumnMomentSectionPreset2.RootRadiusMm;
				}
				if (mRlxXkJpI5h.AutoSyncSettings)
				{
					mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
				}
				mRlxXkJpI5h.nqLx6IdkKpE();
			}
		};
	}

	[CompilerGenerated]
	private void wLgxXXbjoWG(object sender, SelectionChangedEventArgs e)
	{
		if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)pd3x0sMEkGb).SelectedItem != null)
		{
			BeamColumnMomentSectionPreset beamColumnMomentSectionPreset2 = (BeamColumnMomentSectionPreset)((Selector)pd3x0sMEkGb).SelectedItem;
			BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
			input.ColumnName = beamColumnMomentSectionPreset2.Name;
			input.ColHeightMm = beamColumnMomentSectionPreset2.HeightMm;
			input.ColFlangeWidthMm = beamColumnMomentSectionPreset2.FlangeWidthMm;
			input.ColWebThicknessMm = beamColumnMomentSectionPreset2.WebThicknessMm;
			input.ColFlangeThicknessMm = beamColumnMomentSectionPreset2.FlangeThicknessMm;
			if (beamColumnMomentSectionPreset2.RootRadiusMm > 0.0)
			{
				input.ColRootRadiusMm = beamColumnMomentSectionPreset2.RootRadiusMm;
			}
			if (mRlxXkJpI5h.AutoSyncSettings)
			{
				mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
			}
			mRlxXkJpI5h.nqLx6IdkKpE();
		}
	}

	[CompilerGenerated]
	private void ToFxX0wfKCg(StackPanel stackPanel_1)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(2.0, 2.0, 2.0, 4.0)
		};
		Button button = new Button
		{
			Content = "⚡ Vừa khít Hmb",
			Style = (Style)FindResource("DefaultButtonStyle"),
			Height = 22.0,
			Padding = new Thickness(6.0, 0.0, 6.0, 0.0),
			Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
			ToolTip = "Tự động tính chiều cao bản bích Hmb vừa khít theo bu lông và mép F"
		};
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			mRlxXkJpI5h.aaGx6wlMAsY();
			mRlxXkJpI5h.nqLx6IdkKpE();
		};
		Button button2 = new Button
		{
			Content = "⚡ Khớp cánh Bmb",
			Style = (Style)FindResource("DefaultButtonStyle"),
			Height = 22.0,
			Padding = new Thickness(6.0, 0.0, 6.0, 0.0),
			ToolTip = "Tự động đặt bề rộng bản bích Bmb bằng bề rộng cánh dầm (hoặc cột)"
		};
		button2.Click += (object sender, RoutedEventArgs e) =>
		{
			mRlxXkJpI5h.q89x6QrMWg7();
			mRlxXkJpI5h.nqLx6IdkKpE();
		};
		stackPanel.Children.Add(button);
		stackPanel.Children.Add(button2);
		stackPanel_1.Children.Add(stackPanel);
		G3bx0HoqIyr = WjYxr5UvnMc(stackPanel_1, "Thép mẫu", mRlxXkJpI5h.SteelPresets);
		((Selector)G3bx0HoqIyr).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)G3bx0HoqIyr).SelectedItem != null)
			{
				BeamColumnMomentSteelPreset beamColumnMomentSteelPreset = (BeamColumnMomentSteelPreset)((Selector)G3bx0HoqIyr).SelectedItem;
				BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
				input.SteelGrade = beamColumnMomentSteelPreset.Name;
				input.SteelFyMpa = beamColumnMomentSteelPreset.FyMpa;
				input.SteelFuMpa = beamColumnMomentSteelPreset.FuMpa;
				input.GammaM = beamColumnMomentSteelPreset.GammaM;
				if (mRlxXkJpI5h.AutoSyncSettings)
				{
					mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
				}
				mRlxXkJpI5h.nqLx6IdkKpE();
			}
		};
	}

	[CompilerGenerated]
	private void Iu4xX2c86iK(object sender, RoutedEventArgs e)
	{
		mRlxXkJpI5h.aaGx6wlMAsY();
		mRlxXkJpI5h.nqLx6IdkKpE();
	}

	[CompilerGenerated]
	private void VUGxXfuYjhk(object sender, RoutedEventArgs e)
	{
		mRlxXkJpI5h.q89x6QrMWg7();
		mRlxXkJpI5h.nqLx6IdkKpE();
	}

	[CompilerGenerated]
	private void eNcxXIZM8VS(object sender, SelectionChangedEventArgs e)
	{
		if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)G3bx0HoqIyr).SelectedItem != null)
		{
			BeamColumnMomentSteelPreset beamColumnMomentSteelPreset = (BeamColumnMomentSteelPreset)((Selector)G3bx0HoqIyr).SelectedItem;
			BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
			input.SteelGrade = beamColumnMomentSteelPreset.Name;
			input.SteelFyMpa = beamColumnMomentSteelPreset.FyMpa;
			input.SteelFuMpa = beamColumnMomentSteelPreset.FuMpa;
			input.GammaM = beamColumnMomentSteelPreset.GammaM;
			if (mRlxXkJpI5h.AutoSyncSettings)
			{
				mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
			}
			mRlxXkJpI5h.nqLx6IdkKpE();
		}
	}

	[CompilerGenerated]
	private void wZrxXySwpKo(StackPanel stackPanel_1)
	{
		zTlx0U8Tiwp = WjYxr5UvnMc(stackPanel_1, "Cỡ bu lông mẫu", mRlxXkJpI5h.BoltSizePresets);
		((Selector)zTlx0U8Tiwp).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)zTlx0U8Tiwp).SelectedItem != null)
			{
				BeamColumnMomentBoltSizePreset beamColumnMomentBoltSizePreset2 = (BeamColumnMomentBoltSizePreset)((Selector)zTlx0U8Tiwp).SelectedItem;
				BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
				input.BoltDiameterMm = beamColumnMomentBoltSizePreset2.DiameterMm;
				input.BoltGrossAreaMm2 = beamColumnMomentBoltSizePreset2.GrossAreaMm2;
				input.BoltNetAreaMm2 = beamColumnMomentBoltSizePreset2.NetAreaMm2;
				if (!(beamColumnMomentBoltSizePreset2.DefaultFMm <= 0.0))
				{
					input.DistFMm = beamColumnMomentBoltSizePreset2.DefaultFMm;
				}
				if (!(beamColumnMomentBoltSizePreset2.DefaultBMm <= 0.0))
				{
					input.DistBMm = beamColumnMomentBoltSizePreset2.DefaultBMm;
				}
				if (!(beamColumnMomentBoltSizePreset2.DefaultCMm <= 0.0))
				{
					input.DistCMm = beamColumnMomentBoltSizePreset2.DefaultCMm;
				}
				if (!(beamColumnMomentBoltSizePreset2.DefaultPMm <= 0.0))
				{
					input.DistPMm = beamColumnMomentBoltSizePreset2.DefaultPMm;
				}
				if (mRlxXkJpI5h.AutoSyncSettings)
				{
					mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
				}
				mRlxXkJpI5h.nqLx6IdkKpE();
			}
		};
		ctBx0LZcV4M = WjYxr5UvnMc(stackPanel_1, "Cấp bền mẫu", mRlxXkJpI5h.BoltGradePresets);
		((Selector)ctBx0LZcV4M).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)ctBx0LZcV4M).SelectedItem != null)
			{
				BeamColumnMomentBoltGradePreset beamColumnMomentBoltGradePreset2 = (BeamColumnMomentBoltGradePreset)((Selector)ctBx0LZcV4M).SelectedItem;
				BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
				input.BoltGrade = beamColumnMomentBoltGradePreset2.GradeName;
				input.BoltFvbMpa = beamColumnMomentBoltGradePreset2.FvbMpa;
				input.BoltFtbMpa = beamColumnMomentBoltGradePreset2.FtbMpa;
				if (mRlxXkJpI5h.AutoSyncSettings)
				{
					mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
				}
				mRlxXkJpI5h.nqLx6IdkKpE();
			}
		};
	}

	[CompilerGenerated]
	private void GeIxXS5cn8v(object sender, SelectionChangedEventArgs e)
	{
		if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)zTlx0U8Tiwp).SelectedItem != null)
		{
			BeamColumnMomentBoltSizePreset beamColumnMomentBoltSizePreset2 = (BeamColumnMomentBoltSizePreset)((Selector)zTlx0U8Tiwp).SelectedItem;
			BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
			input.BoltDiameterMm = beamColumnMomentBoltSizePreset2.DiameterMm;
			input.BoltGrossAreaMm2 = beamColumnMomentBoltSizePreset2.GrossAreaMm2;
			input.BoltNetAreaMm2 = beamColumnMomentBoltSizePreset2.NetAreaMm2;
			if (!(beamColumnMomentBoltSizePreset2.DefaultFMm <= 0.0))
			{
				input.DistFMm = beamColumnMomentBoltSizePreset2.DefaultFMm;
			}
			if (!(beamColumnMomentBoltSizePreset2.DefaultBMm <= 0.0))
			{
				input.DistBMm = beamColumnMomentBoltSizePreset2.DefaultBMm;
			}
			if (!(beamColumnMomentBoltSizePreset2.DefaultCMm <= 0.0))
			{
				input.DistCMm = beamColumnMomentBoltSizePreset2.DefaultCMm;
			}
			if (!(beamColumnMomentBoltSizePreset2.DefaultPMm <= 0.0))
			{
				input.DistPMm = beamColumnMomentBoltSizePreset2.DefaultPMm;
			}
			if (mRlxXkJpI5h.AutoSyncSettings)
			{
				mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
			}
			mRlxXkJpI5h.nqLx6IdkKpE();
		}
	}

	[CompilerGenerated]
	private void MLNxXW4pIMy(object sender, SelectionChangedEventArgs e)
	{
		if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)ctBx0LZcV4M).SelectedItem != null)
		{
			BeamColumnMomentBoltGradePreset beamColumnMomentBoltGradePreset2 = (BeamColumnMomentBoltGradePreset)((Selector)ctBx0LZcV4M).SelectedItem;
			BeamColumnMomentDesignInput input = mRlxXkJpI5h.Input;
			input.BoltGrade = beamColumnMomentBoltGradePreset2.GradeName;
			input.BoltFvbMpa = beamColumnMomentBoltGradePreset2.FvbMpa;
			input.BoltFtbMpa = beamColumnMomentBoltGradePreset2.FtbMpa;
			if (mRlxXkJpI5h.AutoSyncSettings)
			{
				mRlxXkJpI5h.DKyx6fRlJu3(input, bool_2: false);
			}
			mRlxXkJpI5h.nqLx6IdkKpE();
		}
	}

	[CompilerGenerated]
	private void TYOxX8igJdg(StackPanel stackPanel_1)
	{
		Itxx0C4JIVp = WjYxr5UvnMc(stackPanel_1, "Cấu hình bu lông mẫu", mRlxXkJpI5h.BoltLayoutPresets);
		((Selector)Itxx0C4JIVp).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)Itxx0C4JIVp).SelectedItem != null)
			{
				BeamColumnMomentBoltLayoutPreset beamColumnMomentBoltLayoutPreset = (BeamColumnMomentBoltLayoutPreset)((Selector)Itxx0C4JIVp).SelectedItem;
				mRlxXkJpI5h.kNpx6heRAR8(beamColumnMomentBoltLayoutPreset.Key);
				mRlxXkJpI5h.nqLx6IdkKpE();
			}
		};
	}

	[CompilerGenerated]
	private void PNGxX52RipL(object sender, SelectionChangedEventArgs e)
	{
		if (!tocx0itvD7b && mRlxXkJpI5h.Input != null && ((Selector)Itxx0C4JIVp).SelectedItem != null)
		{
			BeamColumnMomentBoltLayoutPreset beamColumnMomentBoltLayoutPreset = (BeamColumnMomentBoltLayoutPreset)((Selector)Itxx0C4JIVp).SelectedItem;
			mRlxXkJpI5h.kNpx6heRAR8(beamColumnMomentBoltLayoutPreset.Key);
			mRlxXkJpI5h.nqLx6IdkKpE();
		}
	}

	[CompilerGenerated]
	private void LHCxXuRxDj4(object sender, RoutedEventArgs e)
	{
		aJUxr8JcJUN();
	}

	[CompilerGenerated]
	private void DJTxX155ykn(object sender, SelectionChangedEventArgs e)
	{
		aJUxr8JcJUN();
	}

	[CompilerGenerated]
	private void xHZxX7rT645(object sender, TextChangedEventArgs e)
	{
		aJUxr8JcJUN();
	}

	[CompilerGenerated]
	private void aOVxXOIRSvX()
	{
		List<string> list = BeamColumnMomentEtabsReader.cYlxrvnNM7r();
		mRlxXkJpI5h.EtabsCombos.Clear();
		foreach (string item in list)
		{
			mRlxXkJpI5h.EtabsCombos.Add(new BeamColumnMomentEtabsComboItem
			{
				Name = item,
				IsSelected = true
			});
		}
		mRlxXkJpI5h.Status = $"Đã tải {list.Count} tổ hợp từ ETABS. Tick các tổ hợp cần kiểm toán và bấm Lấy từ ETABS.";
	}

	[CompilerGenerated]
	private void F7KxXq4qd95()
	{
		List<string> list = (from c in mRlxXkJpI5h.EtabsCombos
			where c.IsSelected
			select c.Name).ToList();
		if (list.Count == 0)
		{
			List<string> list2 = BeamColumnMomentEtabsReader.cYlxrvnNM7r();
			if (list2 == null || list2.Count == 0)
			{
				mRlxXkJpI5h.Status = "Không tìm thấy tổ hợp nào trong ETABS.";
				return;
			}
			mRlxXkJpI5h.EtabsCombos.Clear();
			foreach (string item in list2)
			{
				mRlxXkJpI5h.EtabsCombos.Add(new BeamColumnMomentEtabsComboItem
				{
					Name = item,
					IsSelected = true
				});
			}
			list = list2;
		}
		List<MomentForceCombo> list3 = BeamColumnMomentEtabsReader.NTmxrBkarlj(list, out var string_, out var double_, out var double_2, out var double_3, out var double_4, out var string_2, out var double_5, out var double_6, out var double_7, out var double_8);
		if (list3.Count <= 0 || mRlxXkJpI5h.Input == null)
		{
			mRlxXkJpI5h.Status = "Không tìm thấy nội lực dầm được chọn trong ETABS.";
			return;
		}
		mRlxXkJpI5h.Input.Combos.Clear();
		foreach (MomentForceCombo item2 in list3)
		{
			mRlxXkJpI5h.Input.Combos.Add(item2);
		}
		if (!string.IsNullOrEmpty(string_))
		{
			mRlxXkJpI5h.Input.BeamName = string_;
		}
		if (!(double_ <= 0.0))
		{
			mRlxXkJpI5h.Input.BeamHeightMm = double_;
		}
		if (!(double_2 <= 0.0))
		{
			mRlxXkJpI5h.Input.BeamFlangeWidthMm = double_2;
		}
		if (!(double_3 <= 0.0))
		{
			mRlxXkJpI5h.Input.BeamWebThicknessMm = double_3;
		}
		if (!(double_4 <= 0.0))
		{
			mRlxXkJpI5h.Input.BeamFlangeThicknessMm = double_4;
		}
		if (!string.IsNullOrEmpty(string_2))
		{
			mRlxXkJpI5h.Input.ColumnName = string_2;
		}
		if (!(double_5 <= 0.0))
		{
			mRlxXkJpI5h.Input.ColHeightMm = double_5;
		}
		if (!(double_6 <= 0.0))
		{
			mRlxXkJpI5h.Input.ColFlangeWidthMm = double_6;
		}
		if (!(double_7 <= 0.0))
		{
			mRlxXkJpI5h.Input.ColWebThicknessMm = double_7;
		}
		if (!(double_8 <= 0.0))
		{
			mRlxXkJpI5h.Input.ColFlangeThicknessMm = double_8;
		}
		mRlxXkJpI5h.nqLx6IdkKpE();
		mRlxXkJpI5h.Status = $"Đã nạp {list3.Count} tổ hợp nội lực từ dầm {string_} trong ETABS.";
	}

	[CompilerGenerated]
	private void ypmxXgjSCVc()
	{
		if (mRlxXkJpI5h.Output != null)
		{
			Clipboard.SetText(mRlxXkJpI5h.Output.FullExplanationText ?? "");
			mRlxXkJpI5h.Status = "Đã sao chép thuyết minh vào Clipboard.";
		}
	}

	[CompilerGenerated]
	private void gfexXaxtN1Q()
	{
		if (mRlxXkJpI5h.SelectedItem != null)
		{
			string path = BeamColumnMomentReportBuilder.cWPxrmakfKM(mRlxXkJpI5h.SelectedItem, (FrameworkElement)PreviewHost);
			mRlxXkJpI5h.Status = "Đã xuất thuyết minh HTML thành công: " + Path.GetFileName(path);
		}
	}

	[CompilerGenerated]
	private void ficxXKDE6Cu()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Bảng kiểm toán CSV (Excel)|*.csv",
			FileName = $"BangKiemToan_LienKetMoment_{DateTime.Now:yyyyMMdd_HHmm}.csv"
		};
		if (saveFileDialog.ShowDialog(this) == true)
		{
			BeamColumnMomentReportBuilder.naXxrNK7fhj(mRlxXkJpI5h.Items, saveFileDialog.FileName);
			mRlxXkJpI5h.Status = "Đã xuất bảng kiểm toán CSV thành công: " + Path.GetFileName(saveFileDialog.FileName);
		}
	}

	[CompilerGenerated]
	private void ME5xXEHZlNx()
	{
		if (mRlxXkJpI5h.Input != null)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Preset JSON|*.json",
				FileName = "LienKetMoment_" + mRlxXkJpI5h.Input.ConnectionId + ".json"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				BeamColumnMomentDesignInput value = mRlxXkJpI5h.Input.Clone();
				File.WriteAllText(saveFileDialog.FileName, JsonConvert.SerializeObject(value, Formatting.Indented), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				mRlxXkJpI5h.Status = "Đã lưu preset: " + saveFileDialog.FileName;
			}
		}
	}

	[CompilerGenerated]
	private void Em9xX4xcM73()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Preset JSON|*.json"
		};
		if (openFileDialog.ShowDialog(this) == true)
		{
			BeamColumnMomentDesignInput beamColumnMomentDesignInput = JsonConvert.DeserializeObject<BeamColumnMomentDesignInput>(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
			if (beamColumnMomentDesignInput == null)
			{
				throw new InvalidOperationException("Preset rỗng.");
			}
			BeamColumnMomentConnectionItem beamColumnMomentConnectionItem = new BeamColumnMomentConnectionItem
			{
				Input = beamColumnMomentDesignInput
			};
			mRlxXkJpI5h.Items.Add(beamColumnMomentConnectionItem);
			mRlxXkJpI5h.SelectedItem = beamColumnMomentConnectionItem;
			mRlxXkJpI5h.nqLx6IdkKpE();
			mRlxXkJpI5h.Status = "Đã nạp preset từ " + openFileDialog.FileName;
		}
	}

	[CompilerGenerated]
	private void StwxXoivklm()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "PNG Image|*.png",
			FileName = "LienKetMoment_" + mRlxXkJpI5h.Input?.ConnectionId + ".png"
		};
		if (saveFileDialog.ShowDialog(this) == true)
		{
			File.WriteAllBytes(saveFileDialog.FileName, kKqxXhs8OX3());
			mRlxXkJpI5h.Status = "Đã lưu ảnh 3D thành công: " + saveFileDialog.FileName;
		}
	}

	internal static bool MDmBJx6mVrbIKlHrNOB7()
	{
		return bjar3c6xzdKDIZa1PMtW == null;
	}
}

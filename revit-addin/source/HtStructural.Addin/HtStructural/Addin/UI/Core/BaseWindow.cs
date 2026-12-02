using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.Features.Setup.About;

namespace HtStructural.Addin.UI.Core;

public class BaseWindow : Window
{
	private struct kZokwcTbCrRS6MtL6B8P
	{
		public int x;

		public int xGITbirgHnk;
	}

	private struct lWyVw9TbeMYJVIACyXMd
	{
		public kZokwcTbCrRS6MtL6B8P CR4Tbldq8V1;

		public kZokwcTbCrRS6MtL6B8P ARGTbMOPkk8;

		public kZokwcTbCrRS6MtL6B8P oKxTb9w6QbJ;

		public kZokwcTbCrRS6MtL6B8P UhHTbxeCbrj;

		public kZokwcTbCrRS6MtL6B8P Ie3TbmNOd5m;
	}

	private struct V3gYWZTbjkxQhIjTSB41
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	private struct AEcX2GTbN2E69isvhbi5
	{
		public int ATiTbc2KxZt;

		public V3gYWZTbjkxQhIjTSB41 fWCTbT1VioQ;

		public V3gYWZTbjkxQhIjTSB41 TylTb3gWyUo;

		public uint N0TTbZKj3UH;
	}

	private bool QyflqliyOx;

	private Border uHblg4Obn1;

	private Border D4AlaaI1QC;

	private Popup eyflKGuw8r;

	private StackPanel nQ6lEw2ypT;

	private bool SFFl4sJEcN = true;

	public static Action<string> Tn1lopAXmh;

	internal static object xKIgmvhIK4Sgfl3QI7ui;

	protected virtual bool UseLayeredCustomChrome => true;

	protected virtual bool UseNonLayeredCustomChrome => false;

	[DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
	private static extern nint s4olQtmJEA();

	public BaseWindow()
	{
		LanguageManager.Initialize();
		UiThemeManager.DPGMDc5tn9(this);
		bool useLayeredCustomChrome = UseLayeredCustomChrome;
		SFFl4sJEcN = useLayeredCustomChrome && !UseNonLayeredCustomChrome;
		WindowStyle = ((!useLayeredCustomChrome) ? WindowStyle.SingleBorderWindow : WindowStyle.None);
		AllowsTransparency = SFFl4sJEcN;
		Background = (SFFl4sJEcN ? Brushes.Transparent : (UiThemeManager.Kk5MBJhYXl<Brush>("WindowBgBrush") ?? Brushes.White));
		WindowStartupLocation = WindowStartupLocation.CenterScreen;
		ShowInTaskbar = false;
		ResizeMode = ResizeMode.CanResizeWithGrip;
		MinWidth = 640.0;
		MinHeight = 420.0;
		if (UseLayeredCustomChrome)
		{
			WindowChrome chrome = new WindowChrome
			{
				CaptionHeight = 0.0,
				ResizeBorderThickness = new Thickness(6.0),
				GlassFrameThickness = new Thickness(0.0),
				CornerRadius = new CornerRadius(SFFl4sJEcN ? 8 : 0),
				UseAeroCaptionButtons = false
			};
			WindowChrome.SetWindowChrome(this, chrome);
		}
		Loaded += s5Tl2sdmhg;
		SourceInitialized += HLelXmls6w;
	}

	[DllImport("user32.dll", EntryPoint = "MonitorFromWindow")]
	private static extern nint ffEl6px1EI(nint intptr_0, uint uint_0);

	[DllImport("user32.dll", EntryPoint = "GetMonitorInfo")]
	private static extern bool PWolrUZTBK(nint intptr_0, ref AEcX2GTbN2E69isvhbi5 aecX2GTbN2E69isvhbi5_0);

	private void HLelXmls6w(object sender, EventArgs e)
	{
		nint handle = new WindowInteropHelper(this).Handle;
		if (handle != IntPtr.Zero)
		{
			HwndSource.FromHwnd(handle)?.AddHook(I9jl0PhICX);
		}
	}

	private nint I9jl0PhICX(nint intptr_0, int int_0, nint intptr_1, nint intptr_2, ref bool bool_1)
	{
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		if (int_0 == 36)
		{
			nint num = ffEl6px1EI(intptr_0, 2u);
			if (num != IntPtr.Zero)
			{
				AEcX2GTbN2E69isvhbi5 aecX2GTbN2E69isvhbi5_ = new AEcX2GTbN2E69isvhbi5
				{
					ATiTbc2KxZt = Marshal.SizeOf(typeof(AEcX2GTbN2E69isvhbi5))
				};
				if (PWolrUZTBK(num, ref aecX2GTbN2E69isvhbi5_))
				{
					V3gYWZTbjkxQhIjTSB41 tylTb3gWyUo = aecX2GTbN2E69isvhbi5_.TylTb3gWyUo;
					V3gYWZTbjkxQhIjTSB41 fWCTbT1VioQ = aecX2GTbN2E69isvhbi5_.fWCTbT1VioQ;
					lWyVw9TbeMYJVIACyXMd structure = (lWyVw9TbeMYJVIACyXMd)Marshal.PtrToStructure(intptr_2, typeof(lWyVw9TbeMYJVIACyXMd));
					structure.ARGTbMOPkk8.x = tylTb3gWyUo.Right - tylTb3gWyUo.Left;
					structure.ARGTbMOPkk8.xGITbirgHnk = tylTb3gWyUo.Bottom - tylTb3gWyUo.Top;
					structure.oKxTb9w6QbJ.x = tylTb3gWyUo.Left - fWCTbT1VioQ.Left;
					structure.oKxTb9w6QbJ.xGITbirgHnk = tylTb3gWyUo.Top - fWCTbT1VioQ.Top;
					structure.Ie3TbmNOd5m.x = structure.ARGTbMOPkk8.x;
					structure.Ie3TbmNOd5m.xGITbirgHnk = structure.ARGTbMOPkk8.xGITbirgHnk;
					HwndSource hwndSource = HwndSource.FromHwnd(intptr_0);
					double? num2;
					Matrix transformToDevice;
					if (hwndSource != null)
					{
						HwndTarget compositionTarget = hwndSource.CompositionTarget;
						if (compositionTarget == null)
						{
							num2 = null;
						}
						else
						{
							transformToDevice = compositionTarget.TransformToDevice;
							num2 = transformToDevice.M11;
						}
					}
					else
					{
						num2 = null;
					}
					double num3 = num2 ?? 1.0;
					double? num4;
					if (hwndSource == null)
					{
						num4 = null;
					}
					else
					{
						HwndTarget compositionTarget2 = hwndSource.CompositionTarget;
						if (compositionTarget2 != null)
						{
							transformToDevice = compositionTarget2.TransformToDevice;
							num4 = transformToDevice.M22;
						}
						else
						{
							num4 = null;
						}
					}
					double num5 = num4 ?? 1.0;
					double num6 = ((MinWidth <= 0.0) ? 640.0 : MinWidth);
					double num7 = ((MinHeight <= 0.0) ? 420.0 : MinHeight);
					structure.UhHTbxeCbrj.x = Math.Max(structure.UhHTbxeCbrj.x, (int)Math.Ceiling(num6 * num3));
					structure.UhHTbxeCbrj.xGITbirgHnk = Math.Max(structure.UhHTbxeCbrj.xGITbirgHnk, (int)Math.Ceiling(num7 * num5));
					Marshal.StructureToPtr(structure, intptr_2, fDeleteOld: true);
					bool_1 = true;
				}
			}
		}
		return IntPtr.Zero;
	}

	private void s5Tl2sdmhg(object sender, RoutedEventArgs e)
	{
		Tn1lopAXmh?.Invoke("BaseWindow.Loaded bat dau");
		TrySetRevitOwner();
		UiThemeManager.wgOMTbu0EK(this);
		UiThemeManager.PaletteChanged -= iBQl1KAAQh;
		UiThemeManager.PaletteChanged += iBQl1KAAQh;
		Tn1lopAXmh?.Invoke("BaseWindow: ApplyPalette xong");
		if (UseLayeredCustomChrome)
		{
			WfglSa3USI();
			Tn1lopAXmh?.Invoke("BaseWindow: AddCustomTitleBar xong");
			F9PlfOvVK0();
			Tn1lopAXmh?.Invoke("BaseWindow: AutoHideHeaderPanels xong");
		}
	}

	private void F9PlfOvVK0()
	{
		try
		{
			if (Content is DockPanel dockPanel && dockPanel.Children.Count >= 2)
			{
				UIElement dependencyObject_ = dockPanel.Children[dockPanel.Children.Count - 1];
				jjclIiE8pw((DependencyObject)(object)this);
				sEKlyHkftx((DependencyObject)(object)dependencyObject_);
			}
		}
		catch (Exception)
		{
		}
	}

	private void jjclIiE8pw(DependencyObject dependencyObject_0)
	{
		int childrenCount = VisualTreeHelper.GetChildrenCount(dependencyObject_0);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(dependencyObject_0, i);
			if (child is UserControl userControl && ((object)userControl).GetType().Name == "HeaderPanel")
			{
				userControl.Visibility = Visibility.Collapsed;
			}
			else
			{
				jjclIiE8pw(child);
			}
		}
	}

	private void sEKlyHkftx(DependencyObject dependencyObject_0)
	{
		if (!(dependencyObject_0 is Grid grid))
		{
			return;
		}
		foreach (UIElement child in grid.Children)
		{
			if (child is Border border && Grid.GetRow(border) == 0)
			{
				SolidColorBrush solidColorBrush = border.Background as SolidColorBrush;
				SolidColorBrush solidColorBrush2 = UiThemeManager.Kk5MBJhYXl<SolidColorBrush>("PrimaryBrush");
				if (solidColorBrush != null && solidColorBrush2 != null && solidColorBrush.Color == solidColorBrush2.Color)
				{
					border.Visibility = Visibility.Collapsed;
					break;
				}
				if (border.Background != null && border.Background == solidColorBrush2)
				{
					border.Visibility = Visibility.Collapsed;
					break;
				}
			}
		}
	}

	private void WfglSa3USI()
	{
		try
		{
			if (Content is UIElement uIElement)
			{
				Border element = ok8l8o6ds1();
				bool flag = tYmlWUM0cY((DependencyObject)(object)uIElement);
				DockPanel dockPanel = new DockPanel
				{
					LastChildFill = true
				};
				DockPanel.SetDock(element, Dock.Top);
				dockPanel.Children.Add(element);
				if (!flag)
				{
					StatusFooter element2 = new StatusFooter();
					DockPanel.SetDock(element2, Dock.Bottom);
					dockPanel.Children.Add(element2);
				}
				Content = null;
				dockPanel.Children.Add(uIElement);
				Brush background = UiThemeManager.Kk5MBJhYXl<Brush>("WindowBgBrush") ?? new SolidColorBrush(Color.FromRgb(45, 45, 68));
				Brush borderBrush = UiThemeManager.Kk5MBJhYXl<Brush>("SidebarBgBrush") ?? new SolidColorBrush(Color.FromRgb(61, 61, 92));
				Border content = new Border
				{
					Background = background,
					BorderBrush = borderBrush,
					BorderThickness = new Thickness(1.0),
					CornerRadius = new CornerRadius(SFFl4sJEcN ? 8 : 0),
					ClipToBounds = true,
					Child = dockPanel
				};
				Content = content;
			}
		}
		catch (Exception)
		{
		}
	}

	private bool tYmlWUM0cY(DependencyObject dependencyObject_0)
	{
		try
		{
			if (dependencyObject_0 is StatusFooter)
			{
				return true;
			}
			if (dependencyObject_0 is Panel panel)
			{
				foreach (UIElement child in panel.Children)
				{
					if (child is StatusFooter)
					{
						return true;
					}
					if ((child is Panel || child is ContentControl) && tYmlWUM0cY((DependencyObject)(object)child))
					{
						return true;
					}
				}
			}
			if (dependencyObject_0 is ContentControl { Content: var content })
			{
				DependencyObject val = (DependencyObject)((content is DependencyObject) ? content : null);
				if (val != null && tYmlWUM0cY(val))
				{
					return true;
				}
			}
			if (dependencyObject_0 is Grid grid)
			{
				foreach (UIElement child2 in grid.Children)
				{
					if (!(child2 is StatusFooter))
					{
						if ((child2 is Panel || child2 is ContentControl) && tYmlWUM0cY((DependencyObject)(object)child2))
						{
							return true;
						}
						continue;
					}
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private Border ok8l8o6ds1()
	{
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		UiThemePalette uiThemePalette2 = UiThemeManager.BlMMxDg1rl();
		if (!(TryFindResource("PrimaryBrush") is Brush) && UiThemeManager.Kk5MBJhYXl<Brush>("PrimaryBrush") == null)
		{
			new SolidColorBrush(uiThemePalette2.PrimaryColor);
		}
		if (!(TryFindResource("PrimaryDarkBrush") is Brush) && UiThemeManager.Kk5MBJhYXl<Brush>("PrimaryDarkBrush") == null)
		{
			new SolidColorBrush(uiThemePalette2.PrimaryDarkColor);
		}
		Brush brush = (TryFindResource("TextOnPrimaryBrush") as Brush) ?? UiThemeManager.Kk5MBJhYXl<Brush>("TextOnPrimaryBrush") ?? new SolidColorBrush(Colors.White);
		TextBlock element = new TextBlock
		{
			Text = (Title ?? "HT Structural"),
			FontSize = 14.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = brush,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis,
			Margin = new Thickness(12.0, 0.0, 0.0, 0.0)
		};
		SetBinding(Window.TitleProperty, new Binding());
		D4AlaaI1QC = new Border
		{
			Width = 10.0,
			Height = 10.0,
			CornerRadius = new CornerRadius(5.0),
			Background = new SolidColorBrush(uiThemePalette2.DotColor),
			BorderBrush = new SolidColorBrush(Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 4.0, 0.0)
		};
		TextBlock element2 = new TextBlock
		{
			Text = "▾",
			FontSize = 9.0,
			Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)),
			VerticalAlignment = VerticalAlignment.Center
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(D4AlaaI1QC);
		stackPanel.Children.Add(element2);
		Button bvCTbGYrjT8 = new Button
		{
			Content = stackPanel,
			ToolTip = "Đổi màu giao diện (Chuột phải: xoay vòng nhanh)",
			MinWidth = 28.0,
			Height = 20.0,
			Foreground = brush,
			Background = new SolidColorBrush(Color.FromArgb(60, 0, 0, 0)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(72, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(5.0, 0.0, 5.0, 0.0),
			Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
			Cursor = Cursors.Hand,
			VerticalAlignment = VerticalAlignment.Center
		};
		bvCTbGYrjT8.Click += (object sender, RoutedEventArgs e) =>
		{
			if (eyflKGuw8r == null)
			{
				eyflKGuw8r = bL3l5kXrM8(bvCTbGYrjT8);
			}
			vCBluwe1SP();
			eyflKGuw8r.IsOpen = !eyflKGuw8r.IsOpen;
		};
		bvCTbGYrjT8.MouseRightButtonUp += (object sender, MouseButtonEventArgs e) =>
		{
			e.Handled = true;
			if (eyflKGuw8r != null)
			{
				eyflKGuw8r.IsOpen = false;
			}
			UiThemeManager.FfeMcem0uS(this);
		};
		Button button = new Button
		{
			Content = LanguageManager.sXQNjCaj66(),
			ToolTip = "Switch Language / Chuyển ngôn ngữ",
			MinWidth = 28.0,
			Height = 20.0,
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			Foreground = brush,
			Background = new SolidColorBrush(Color.FromArgb(60, 0, 0, 0)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(72, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(5.0, 0.0, 5.0, 0.0),
			Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
			Cursor = Cursors.Hand,
			VerticalAlignment = VerticalAlignment.Center
		};
		button.Click += m2llOHyihZ;
		Button button2 = X7Ll7ylQ7W("─", brush);
		button2.Click += (object sender, RoutedEventArgs e) =>
		{
			WindowState = WindowState.Minimized;
		};
		Button BjJTbhJvoeT = X7Ll7ylQ7W("□", brush);
		if (ResizeMode == ResizeMode.CanMinimize || ResizeMode == ResizeMode.NoResize)
		{
			BjJTbhJvoeT.IsEnabled = false;
			BjJTbhJvoeT.Opacity = 0.3;
		}
		else
		{
			BjJTbhJvoeT.Click += (object sender, RoutedEventArgs e) =>
			{
				WindowState = ((WindowState != WindowState.Maximized) ? WindowState.Maximized : WindowState.Normal);
				BjJTbhJvoeT.Content = ((WindowState != WindowState.Maximized) ? "□" : "❐");
			};
		}
		Button button3 = X7Ll7ylQ7W("✕", brush);
		button3.Click += (object sender, RoutedEventArgs e) =>
		{
			Close();
		};
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 2.0, 0.0)
		};
		stackPanel2.Children.Add(bvCTbGYrjT8);
		stackPanel2.Children.Add(button);
		stackPanel2.Children.Add(button2);
		stackPanel2.Children.Add(BjJTbhJvoeT);
		stackPanel2.Children.Add(button3);
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetColumn(element, 0);
		Grid.SetColumn(stackPanel2, 1);
		grid.Children.Add(element);
		grid.Children.Add(stackPanel2);
		LinearGradientBrush linearGradientBrush = new LinearGradientBrush
		{
			StartPoint = new Point(0.0, 0.0),
			EndPoint = new Point(1.0, 1.0)
		};
		linearGradientBrush.GradientStops.Add(new GradientStop(uiThemePalette2.TitleTopColor, 0.0));
		linearGradientBrush.GradientStops.Add(new GradientStop(uiThemePalette2.TitleBottomColor, 1.0));
		Border border = (uHblg4Obn1 = new Border
		{
			Background = linearGradientBrush,
			BorderBrush = new SolidColorBrush(Color.FromRgb(40, 42, 52)),
			BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0),
			Padding = new Thickness(0.0, 5.0, 0.0, 5.0),
			Child = grid
		});
		border.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
		{
			if (e.ChangedButton == MouseButton.Left)
			{
				if (e.ClickCount != 2)
				{
					try
					{
						DragMove();
						return;
					}
					catch
					{
						return;
					}
				}
				if (ResizeMode != ResizeMode.CanMinimize && ResizeMode != ResizeMode.NoResize)
				{
					WindowState = ((WindowState != WindowState.Maximized) ? WindowState.Maximized : WindowState.Normal);
					BjJTbhJvoeT.Content = ((WindowState != WindowState.Maximized) ? "□" : "❐");
				}
			}
		};
		return border;
	}

	private Popup bL3l5kXrM8(UIElement uielement_0)
	{
		nQ6lEw2ypT = new StackPanel();
		TextBlock element = new TextBlock
		{
			Text = "TÔNG MÀU GIAO DIỆN",
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			Foreground = new SolidColorBrush(Color.FromRgb(100, 116, 139)),
			Margin = new Thickness(8.0, 4.0, 8.0, 4.0)
		};
		nQ6lEw2ypT.Children.Add(element);
		Border element2 = new Border
		{
			Height = 1.0,
			Background = new SolidColorBrush(Color.FromRgb(44, 47, 59)),
			Margin = new Thickness(4.0, 0.0, 4.0, 4.0)
		};
		nQ6lEw2ypT.Children.Add(element2);
		foreach (UiThemePalette item in UiThemeManager.DQkMXSB5UZ)
		{
			UiThemePalette p = item;
			Grid grid = new Grid();
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			Border element3 = new Border
			{
				Width = 12.0,
				Height = 12.0,
				CornerRadius = new CornerRadius(6.0),
				Background = new SolidColorBrush(p.DotColor),
				BorderBrush = new SolidColorBrush(Color.FromArgb(70, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
				BorderThickness = new Thickness(1.0),
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
			};
			TextBlock element4 = new TextBlock
			{
				Text = p.DisplayName,
				FontSize = 11.5,
				Foreground = new SolidColorBrush(Color.FromRgb(203, 213, 225)),
				VerticalAlignment = VerticalAlignment.Center,
				Margin = new Thickness(0.0, 0.0, 12.0, 0.0)
			};
			TextBlock element5 = new TextBlock
			{
				Text = "✓",
				FontSize = 11.0,
				FontWeight = FontWeights.Bold,
				Foreground = new SolidColorBrush(Color.FromRgb(74, 222, 128)),
				VerticalAlignment = VerticalAlignment.Center,
				Visibility = Visibility.Hidden
			};
			Grid.SetColumn(element3, 0);
			Grid.SetColumn(element4, 1);
			Grid.SetColumn(element5, 2);
			grid.Children.Add(element3);
			grid.Children.Add(element4);
			grid.Children.Add(element5);
			Border itemBorder = new Border
			{
				Tag = p.Key,
				CornerRadius = new CornerRadius(4.0),
				Padding = new Thickness(8.0, 5.0, 8.0, 5.0),
				Background = Brushes.Transparent,
				Cursor = Cursors.Hand,
				Child = grid
			};
			itemBorder.MouseEnter += (object sender, MouseEventArgs e) =>
			{
				itemBorder.Background = new SolidColorBrush(Color.FromRgb(42, 46, 59));
			};
			itemBorder.MouseLeave += (object sender, MouseEventArgs e) =>
			{
				bool flag = string.Equals(p.Key, UiThemeManager.CurrentPaletteKey, StringComparison.OrdinalIgnoreCase);
				itemBorder.Background = ((!flag) ? Brushes.Transparent : new SolidColorBrush(Color.FromRgb(40, 44, 56)));
			};
			itemBorder.MouseLeftButtonUp += (object sender, MouseButtonEventArgs e) =>
			{
				e.Handled = true;
				if (eyflKGuw8r != null)
				{
					eyflKGuw8r.IsOpen = false;
				}
				UiThemeManager.dLVMNolAL9(p.Key, this);
			};
			nQ6lEw2ypT.Children.Add(itemBorder);
		}
		Border child = new Border
		{
			Background = new SolidColorBrush(Color.FromRgb(30, 32, 40)),
			BorderBrush = new SolidColorBrush(Color.FromRgb(56, 60, 74)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(4.0),
			MinWidth = 195.0,
			Child = nQ6lEw2ypT
		};
		return new Popup
		{
			AllowsTransparency = true,
			PlacementTarget = uielement_0,
			Placement = PlacementMode.Bottom,
			VerticalOffset = 4.0,
			StaysOpen = false,
			Child = child
		};
	}

	private void vCBluwe1SP()
	{
		if (nQ6lEw2ypT == null)
		{
			return;
		}
		string currentPaletteKey = UiThemeManager.CurrentPaletteKey;
		foreach (UIElement child2 in nQ6lEw2ypT.Children)
		{
			if (child2 is Border { Tag: string tag, Child: Grid child } border)
			{
				bool flag = string.Equals(tag, currentPaletteKey, StringComparison.OrdinalIgnoreCase);
				border.Background = (flag ? new SolidColorBrush(Color.FromRgb(40, 44, 56)) : Brushes.Transparent);
				if (child.Children.Count >= 3 && child.Children[1] is TextBlock textBlock && child.Children[2] is TextBlock textBlock2)
				{
					textBlock.FontWeight = (flag ? FontWeights.SemiBold : FontWeights.Normal);
					textBlock.Foreground = ((!flag) ? new SolidColorBrush(Color.FromRgb(203, 213, 225)) : new SolidColorBrush(Color.FromRgb(248, 250, 252)));
					textBlock2.Visibility = ((!flag) ? Visibility.Hidden : Visibility.Visible);
				}
			}
		}
	}

	private void iBQl1KAAQh(UiThemePalette uiThemePalette_0)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (uiThemePalette_0 == null)
		{
			return;
		}
		try
		{
			UiThemeManager.wgOMTbu0EK(this, uiThemePalette_0);
			if (D4AlaaI1QC != null)
			{
				D4AlaaI1QC.Background = new SolidColorBrush(uiThemePalette_0.DotColor);
			}
			if (uHblg4Obn1 != null)
			{
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush
				{
					StartPoint = new Point(0.0, 0.0),
					EndPoint = new Point(1.0, 1.0)
				};
				linearGradientBrush.GradientStops.Add(new GradientStop(uiThemePalette_0.TitleTopColor, 0.0));
				linearGradientBrush.GradientStops.Add(new GradientStop(uiThemePalette_0.TitleBottomColor, 1.0));
				uHblg4Obn1.Background = linearGradientBrush;
			}
			vCBluwe1SP();
		}
		catch (Exception)
		{
		}
	}

	private Button X7Ll7ylQ7W(string string_0, Brush brush_0)
	{
		Button NqpTb2Lxcvm = new Button
		{
			Content = string_0,
			Width = 36.0,
			Height = 28.0,
			FontSize = 12.0,
			Foreground = brush_0,
			Background = Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			Cursor = Cursors.Hand,
			VerticalContentAlignment = VerticalAlignment.Center,
			HorizontalContentAlignment = HorizontalAlignment.Center,
			Padding = new Thickness(0.0)
		};
		NqpTb2Lxcvm.MouseEnter += (object sender, MouseEventArgs e) =>
		{
			NqpTb2Lxcvm.Background = new SolidColorBrush(Color.FromArgb(50, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		};
		NqpTb2Lxcvm.MouseLeave += (object sender, MouseEventArgs e) =>
		{
			NqpTb2Lxcvm.Background = Brushes.Transparent;
		};
		return NqpTb2Lxcvm;
	}

	private void m2llOHyihZ(object sender, RoutedEventArgs e)
	{
		try
		{
			string text = LanguageManager.YXUNm7ITOF();
			LanguageManager.bSXNNLTpPV(text);
			if (sender is Button button)
			{
				button.Content = "\ud83c\udf10 " + LanguageManager.sXQNjCaj66();
			}
			MessageBox.Show((text == "en") ? "Language changed to English.\nNew language will apply when you reopen this tool." : "Ngon ngu da doi thanh Tieng Viet.\nNgon ngu moi se ap dung khi ban mo lai tool nay.", "Language / Ngon ngu", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception)
		{
		}
	}

	protected virtual void TrySetRevitOwner()
	{
		try
		{
			if (Owner == null)
			{
				nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
				if (mainWindowHandle != IntPtr.Zero)
				{
					new WindowInteropHelper(this).Owner = mainWindowHandle;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	protected virtual void zwAhB97Xjli()
	{
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		zwAhB97Xjli();
		base.OnClosing(e);
	}

	protected override void OnClosed(EventArgs e)
	{
		UiThemeManager.PaletteChanged -= iBQl1KAAQh;
		try
		{
			nint handle = new WindowInteropHelper(this).Handle;
			if (handle != IntPtr.Zero)
			{
				HwndSource.FromHwnd(handle)?.RemoveHook(I9jl0PhICX);
			}
		}
		catch
		{
		}
		base.OnClosed(e);
	}

	internal static bool yCO6PXhIE1tvwjrLmxje()
	{
		return xKIgmvhIK4Sgfl3QI7ui == null;
	}
}

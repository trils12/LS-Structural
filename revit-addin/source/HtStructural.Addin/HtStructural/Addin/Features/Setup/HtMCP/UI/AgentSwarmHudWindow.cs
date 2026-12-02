using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

using Geometry = System.Windows.Media.Geometry;

public class AgentSwarmHudWindow : Window
{
	public sealed class FSK3ABPGdtMMU0baHGgv
	{
		[CompilerGenerated]
		private string dylPGpB3MRY;

		[CompilerGenerated]
		private string I2kPGtoPg4X;

		[CompilerGenerated]
		private string xTvPGzxtVk8;

		[CompilerGenerated]
		private string nQ9PhVOWUuo;

		[CompilerGenerated]
		private int IKYPhnpvAvu;

		[CompilerGenerated]
		private SolidColorBrush j9HPhsLrPVF;

		[CompilerGenerated]
		private Border Aj8PhHM3V7A;

		[CompilerGenerated]
		private Ellipse rDiPhUpRX9T;

		[CompilerGenerated]
		private TextBlock mo7PhLyi9AI;

		[CompilerGenerated]
		private TextBlock DHWPhCT5RXP;

		[CompilerGenerated]
		private Border JZvPhik1UYT;

		[CompilerGenerated]
		private TextBlock DOfPheTV7ee;

		[CompilerGenerated]
		private TextBlock Tp0PhlMdFKS;

		internal static object dSpkJJ0veCiCQrB8LDmw;

		public string AgentId
		{
			[CompilerGenerated]
			get
			{
				return dylPGpB3MRY;
			}
			[CompilerGenerated]
			set
			{
				dylPGpB3MRY = value;
			}
		}

		public string AgentLabel
		{
			[CompilerGenerated]
			get
			{
				return I2kPGtoPg4X;
			}
			[CompilerGenerated]
			set
			{
				I2kPGtoPg4X = value;
			}
		}

		public string ActionName
		{
			[CompilerGenerated]
			get
			{
				return xTvPGzxtVk8;
			}
			[CompilerGenerated]
			set
			{
				xTvPGzxtVk8 = value;
			}
		}

		public string Status
		{
			[CompilerGenerated]
			get
			{
				return nQ9PhVOWUuo;
			}
			[CompilerGenerated]
			set
			{
				nQ9PhVOWUuo = value;
			}
		}

		public int CommandCount
		{
			[CompilerGenerated]
			get
			{
				return IKYPhnpvAvu;
			}
			[CompilerGenerated]
			set
			{
				IKYPhnpvAvu = value;
			}
		}

		public SolidColorBrush AccentBrush
		{
			[CompilerGenerated]
			get
			{
				return j9HPhsLrPVF;
			}
			[CompilerGenerated]
			set
			{
				j9HPhsLrPVF = value;
			}
		}

		public Border RowBorder
		{
			[CompilerGenerated]
			get
			{
				return Aj8PhHM3V7A;
			}
			[CompilerGenerated]
			set
			{
				Aj8PhHM3V7A = value;
			}
		}

		public Ellipse DotEllipse
		{
			[CompilerGenerated]
			get
			{
				return rDiPhUpRX9T;
			}
			[CompilerGenerated]
			set
			{
				rDiPhUpRX9T = value;
			}
		}

		public TextBlock LabelText
		{
			[CompilerGenerated]
			get
			{
				return mo7PhLyi9AI;
			}
			[CompilerGenerated]
			set
			{
				mo7PhLyi9AI = value;
			}
		}

		public TextBlock ActionText
		{
			[CompilerGenerated]
			get
			{
				return DHWPhCT5RXP;
			}
			[CompilerGenerated]
			set
			{
				DHWPhCT5RXP = value;
			}
		}

		public Border StatusBadge
		{
			[CompilerGenerated]
			get
			{
				return JZvPhik1UYT;
			}
			[CompilerGenerated]
			set
			{
				JZvPhik1UYT = value;
			}
		}

		public TextBlock StatusText
		{
			[CompilerGenerated]
			get
			{
				return DOfPheTV7ee;
			}
			[CompilerGenerated]
			set
			{
				DOfPheTV7ee = value;
			}
		}

		public TextBlock CountText
		{
			[CompilerGenerated]
			get
			{
				return Tp0PhlMdFKS;
			}
			[CompilerGenerated]
			set
			{
				Tp0PhlMdFKS = value;
			}
		}

		internal static bool tbETXd0vlJB724GgBmOV()
		{
			return dSpkJJ0veCiCQrB8LDmw == null;
		}
	}

	private static readonly string[] DWPLoRq8XGo;

	private static AgentSwarmHudWindow KSmLoJSQZm7;

	private static Dispatcher MW1LoDnkBMt;

	[CompilerGenerated]
	private static bool xd1Lob2eL6L;

	private readonly Dictionary<string, FSK3ABPGdtMMU0baHGgv> LT6Lovq3mng = new Dictionary<string, FSK3ABPGdtMMU0baHGgv>(StringComparer.OrdinalIgnoreCase);

	private StackPanel l2jLoBI93sX;

	private TextBlock q2GLoG2Hgln;

	private TextBlock WUsLohlHihg;

	private DispatcherTimer DuULowApJro;

	private int MJ7LoQAoVlV;

	internal static object AeBpGHwOvj0PBAeDXIeO;

	public static bool IsOverlayEnabled
	{
		[CompilerGenerated]
		get
		{
			return xd1Lob2eL6L;
		}
		[CompilerGenerated]
		set
		{
			xd1Lob2eL6L = value;
		}
	}

	[DllImport("user32.dll", EntryPoint = "GetWindowLong")]
	private static extern int H60LoLwClnt(nint intptr_0, int int_1);

	[DllImport("user32.dll", EntryPoint = "SetWindowLong")]
	private static extern int nqWLoCTqTCb(nint intptr_0, int int_1, int int_2);

	public AgentSwarmHudWindow()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		WindowStyle = WindowStyle.None;
		AllowsTransparency = true;
		Background = Brushes.Transparent;
		Topmost = true;
		ShowInTaskbar = false;
		ShowActivated = false;
		IsHitTestVisible = true;
		SizeToContent = SizeToContent.WidthAndHeight;
		ResizeMode = ResizeMode.NoResize;
		Rect workArea = SystemParameters.WorkArea;
		Left = Math.Max(20.0, workArea.Right - 340.0);
		workArea = SystemParameters.WorkArea;
		Top = Math.Max(20.0, workArea.Top + 90.0);
		DuULowApJro = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(8.0)
		};
		DuULowApJro.Tick += (object? sender, EventArgs e) =>
		{
			DuULowApJro.Stop();
			if (IsVisible)
			{
				Hide();
			}
		};
		try
		{
			nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
			if (mainWindowHandle != IntPtr.Zero)
			{
				new WindowInteropHelper(this).Owner = mainWindowHandle;
			}
		}
		catch
		{
		}
		IeoLoiSI8V8();
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		try
		{
			nint handle = new WindowInteropHelper(this).Handle;
			if (handle != IntPtr.Zero)
			{
				int num = H60LoLwClnt(handle, -20);
				nqWLoCTqTCb(handle, -20, num | 0x80 | 0x80000);
			}
		}
		catch
		{
		}
	}

	private void IeoLoiSI8V8()
	{
		Border border = new Border
		{
			Background = StNLomx8W6B("#F0181920"),
			BorderBrush = StNLomx8W6B("#323544"),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(10.0, 8.0, 10.0, 8.0),
			MinWidth = 305.0,
			MaxWidth = 340.0,
			IsHitTestVisible = true
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Vertical,
			IsHitTestVisible = true
		};
		Grid grid = new Grid
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0),
			Background = Brushes.Transparent,
			Cursor = Cursors.SizeAll
		};
		grid.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
		{
			if (e.ButtonState == MouseButtonState.Pressed)
			{
				try
				{
					DragMove();
				}
				catch
				{
				}
			}
		};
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
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Border element = new Border
		{
			Width = 3.5,
			Height = 14.0,
			CornerRadius = new CornerRadius(1.5),
			Background = StNLomx8W6B("#646E85"),
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 7.0, 0.0)
		};
		Grid.SetColumn(element, 0);
		grid.Children.Add(element);
		TextBlock element2 = new TextBlock
		{
			Text = "AI AGENT SWARM HUD",
			Foreground = StNLomx8W6B("#E2E4EC"),
			FontSize = 11.5,
			FontWeight = FontWeights.Bold,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(element2, 1);
		grid.Children.Add(element2);
		Border border2 = new Border
		{
			Background = StNLomx8W6B("#282C37"),
			BorderBrush = StNLomx8W6B("#646E85"),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(6.0, 1.0, 6.0, 1.0),
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 6.0, 0.0)
		};
		q2GLoG2Hgln = new TextBlock
		{
			Text = "0 AGENTS",
			Foreground = StNLomx8W6B("#E2E4EC"),
			FontSize = 9.5,
			FontWeight = FontWeights.SemiBold
		};
		border2.Child = q2GLoG2Hgln;
		Grid.SetColumn(border2, 2);
		grid.Children.Add(border2);
		Border LmvPhNWTmjv = new Border
		{
			Width = 20.0,
			Height = 20.0,
			CornerRadius = new CornerRadius(3.0),
			Background = StNLomx8W6B("#282A34"),
			BorderBrush = StNLomx8W6B("#323544"),
			BorderThickness = new Thickness(1.0),
			VerticalAlignment = VerticalAlignment.Center,
			Cursor = Cursors.Hand,
			ToolTip = "Dong bang AI Agent Swarm HUD"
		};
		Path DoDPhcE594T = new Path
		{
			Data = Geometry.Parse("M 0,0 L 8,8 M 8,0 L 0,8"),
			Width = 8.0,
			Height = 8.0,
			Stretch = Stretch.Uniform,
			Stroke = StNLomx8W6B("#C8CDD8"),
			StrokeThickness = 1.6,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		LmvPhNWTmjv.Child = DoDPhcE594T;
		LmvPhNWTmjv.MouseEnter += (object sender, MouseEventArgs e) =>
		{
			LmvPhNWTmjv.Background = StNLomx8W6B("#FB7185");
			LmvPhNWTmjv.BorderBrush = StNLomx8W6B("#FB7185");
			DoDPhcE594T.Stroke = StNLomx8W6B("#181920");
		};
		LmvPhNWTmjv.MouseLeave += (object sender, MouseEventArgs e) =>
		{
			LmvPhNWTmjv.Background = StNLomx8W6B("#282A34");
			LmvPhNWTmjv.BorderBrush = StNLomx8W6B("#323544");
			DoDPhcE594T.Stroke = StNLomx8W6B("#C8CDD8");
		};
		LmvPhNWTmjv.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
		{
			e.Handled = true;
			DispatcherTimer duULowApJro = DuULowApJro;
			if (duULowApJro != null)
			{
				duULowApJro.Stop();
			}
			Hide();
		};
		Grid.SetColumn(LmvPhNWTmjv, 3);
		grid.Children.Add(LmvPhNWTmjv);
		stackPanel.Children.Add(grid);
		Border element3 = new Border
		{
			Height = 1.0,
			Background = StNLomx8W6B("#2C2F3B"),
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0)
		};
		stackPanel.Children.Add(element3);
		WUsLohlHihg = new TextBlock
		{
			Text = "Waiting for AI Agent activity...",
			Foreground = StNLomx8W6B("#8B93A7"),
			FontSize = 10.5,
			Margin = new Thickness(2.0, 2.0, 2.0, 2.0)
		};
		stackPanel.Children.Add(WUsLohlHihg);
		l2jLoBI93sX = new StackPanel
		{
			Orientation = Orientation.Vertical
		};
		stackPanel.Children.Add(l2jLoBI93sX);
		border.Child = stackPanel;
		Content = border;
	}

	private void oV9LoeKGq9A(string string_1, string string_2, string string_3, string string_4)
	{
		string text = (string.IsNullOrWhiteSpace(string_1) ? "default" : string_1.Trim());
		string text2 = (string.IsNullOrWhiteSpace(string_2) ? text : string_2.Trim());
		string text3 = ((!string.IsNullOrWhiteSpace(string_3)) ? string_3.Trim() : "idle");
		string text4 = ((!string.IsNullOrWhiteSpace(string_4)) ? string_4.Trim().ToUpperInvariant() : "WORKING");
		if (!LT6Lovq3mng.TryGetValue(text, out var value))
		{
			string string_5 = DWPLoRq8XGo[MJ7LoQAoVlV % DWPLoRq8XGo.Length];
			MJ7LoQAoVlV++;
			value = qLELolgGMgH(text, text2, StNLomx8W6B(string_5));
			LT6Lovq3mng[text] = value;
			l2jLoBI93sX.Children.Add(value.RowBorder);
			WUsLohlHihg.Visibility = Visibility.Collapsed;
		}
		string text5 = value.Status ?? string.Empty;
		if (text4 == "WORKING" || value.CommandCount == 0 || (text4 == "DONE" && text5 != "WORKING"))
		{
			if (text4 == "WORKING" && text5 != "WORKING")
			{
				value.CommandCount++;
			}
			else if (value.CommandCount == 0)
			{
				value.CommandCount = 1;
			}
		}
		value.AgentLabel = text2;
		value.ActionName = text3;
		value.Status = text4;
		value.LabelText.Text = (string.Equals(text2, text, StringComparison.OrdinalIgnoreCase) ? text2 : $"{text2} ({text})");
		value.ActionText.Text = text3;
		value.StatusText.Text = text4;
		value.CountText.Text = $"#{value.CommandCount}";
		UWjLoMVxdq3(value, text4);
		OvpLo9QbOiq();
	}

	private FSK3ABPGdtMMU0baHGgv qLELolgGMgH(string string_1, string string_2, SolidColorBrush solidColorBrush_0)
	{
		Border border = new Border
		{
			Background = StNLomx8W6B("#20222A"),
			BorderBrush = StNLomx8W6B("#323544"),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(7.0, 5.0, 7.0, 5.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 4.0)
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Vertical
		};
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
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Ellipse ellipse = new Ellipse
		{
			Width = 8.0,
			Height = 8.0,
			Fill = solidColorBrush_0,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 6.0, 0.0)
		};
		Grid.SetColumn(ellipse, 0);
		grid.Children.Add(ellipse);
		TextBlock textBlock = new TextBlock
		{
			Text = string_2,
			Foreground = solidColorBrush_0,
			FontSize = 11.0,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		Grid.SetColumn(textBlock, 1);
		grid.Children.Add(textBlock);
		TextBlock textBlock2 = new TextBlock
		{
			Text = "#1",
			Foreground = StNLomx8W6B("#8B93A7"),
			FontSize = 9.5,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(6.0, 0.0, 6.0, 0.0)
		};
		Grid.SetColumn(textBlock2, 2);
		grid.Children.Add(textBlock2);
		Border border2 = new Border
		{
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(5.0, 1.0, 5.0, 1.0),
			BorderThickness = new Thickness(1.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock statusText = (TextBlock)(border2.Child = new TextBlock
		{
			Text = "QUEUED",
			FontSize = 9.0,
			FontWeight = FontWeights.Bold
		});
		Grid.SetColumn(border2, 3);
		grid.Children.Add(border2);
		stackPanel.Children.Add(grid);
		TextBlock textBlock3 = new TextBlock
		{
			Text = "idle",
			Foreground = StNLomx8W6B("#C8CDD8"),
			FontSize = 10.0,
			Margin = new Thickness(14.0, 2.0, 0.0, 0.0),
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		stackPanel.Children.Add(textBlock3);
		border.Child = stackPanel;
		return new FSK3ABPGdtMMU0baHGgv
		{
			AgentId = string_1,
			AgentLabel = string_2,
			ActionName = "idle",
			Status = "QUEUED",
			CommandCount = 0,
			AccentBrush = solidColorBrush_0,
			RowBorder = border,
			DotEllipse = ellipse,
			LabelText = textBlock,
			ActionText = textBlock3,
			StatusBadge = border2,
			StatusText = statusText,
			CountText = textBlock2
		};
	}

	private static void UWjLoMVxdq3(FSK3ABPGdtMMU0baHGgv fsk3ABPGdtMMU0baHGgv_0, string string_1)
	{
		switch (string_1)
		{
		case "QUEUED":
			fsk3ABPGdtMMU0baHGgv_0.StatusBadge.Background = StNLomx8W6B("#33FBBF24");
			fsk3ABPGdtMMU0baHGgv_0.StatusBadge.BorderBrush = StNLomx8W6B("#FBBF24");
			fsk3ABPGdtMMU0baHGgv_0.StatusText.Foreground = StNLomx8W6B("#FBBF24");
			fsk3ABPGdtMMU0baHGgv_0.RowBorder.BorderBrush = StNLomx8W6B("#323544");
			break;
		case "WORKING":
			fsk3ABPGdtMMU0baHGgv_0.StatusBadge.Background = StNLomx8W6B("#3338BDF8");
			fsk3ABPGdtMMU0baHGgv_0.StatusBadge.BorderBrush = StNLomx8W6B("#38BDF8");
			fsk3ABPGdtMMU0baHGgv_0.StatusText.Foreground = StNLomx8W6B("#38BDF8");
			fsk3ABPGdtMMU0baHGgv_0.RowBorder.BorderBrush = fsk3ABPGdtMMU0baHGgv_0.AccentBrush;
			break;
		default:
			fsk3ABPGdtMMU0baHGgv_0.StatusBadge.Background = StNLomx8W6B("#3334D399");
			fsk3ABPGdtMMU0baHGgv_0.StatusBadge.BorderBrush = StNLomx8W6B("#34D399");
			fsk3ABPGdtMMU0baHGgv_0.StatusText.Foreground = StNLomx8W6B("#34D399");
			fsk3ABPGdtMMU0baHGgv_0.RowBorder.BorderBrush = StNLomx8W6B("#323544");
			break;
		case "ERROR":
			fsk3ABPGdtMMU0baHGgv_0.StatusBadge.Background = StNLomx8W6B("#33FB7185");
			fsk3ABPGdtMMU0baHGgv_0.StatusBadge.BorderBrush = StNLomx8W6B("#FB7185");
			fsk3ABPGdtMMU0baHGgv_0.StatusText.Foreground = StNLomx8W6B("#FB7185");
			fsk3ABPGdtMMU0baHGgv_0.RowBorder.BorderBrush = StNLomx8W6B("#FB7185");
			break;
		}
	}

	private void OvpLo9QbOiq()
	{
		int count = LT6Lovq3mng.Count;
		int num = 0;
		foreach (KeyValuePair<string, FSK3ABPGdtMMU0baHGgv> item in LT6Lovq3mng)
		{
			if (item.Value.Status == "WORKING" || item.Value.Status == "QUEUED")
			{
				num++;
			}
		}
		if (num > 0)
		{
			q2GLoG2Hgln.Text = $"{num}/{count} ACTIVE";
			DispatcherTimer duULowApJro = DuULowApJro;
			if (duULowApJro != null)
			{
				duULowApJro.Stop();
			}
		}
		else
		{
			q2GLoG2Hgln.Text = $"{count} AGENTS";
			if (count > 0 && DuULowApJro != null)
			{
				DuULowApJro.Stop();
				DuULowApJro.Start();
			}
		}
	}

	private void e00LoxCLTiY()
	{
		DispatcherTimer duULowApJro = DuULowApJro;
		if (duULowApJro != null)
		{
			duULowApJro.Stop();
		}
		LT6Lovq3mng.Clear();
		l2jLoBI93sX.Children.Clear();
		WUsLohlHihg.Visibility = Visibility.Visible;
		q2GLoG2Hgln.Text = "0 AGENTS";
	}

	private static SolidColorBrush StNLomx8W6B(string string_1)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(string_1));
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	private static Dispatcher zJqLojWf6us()
	{
		if (KSmLoJSQZm7 != null && ((DispatcherObject)KSmLoJSQZm7).Dispatcher != null)
		{
			return ((DispatcherObject)KSmLoJSQZm7).Dispatcher;
		}
		if (Application.Current != null && ((DispatcherObject)Application.Current).Dispatcher != null)
		{
			MW1LoDnkBMt = ((DispatcherObject)Application.Current).Dispatcher;
			return MW1LoDnkBMt;
		}
		if (MW1LoDnkBMt != null)
		{
			return MW1LoDnkBMt;
		}
		if (Thread.CurrentThread.GetApartmentState() == ApartmentState.STA)
		{
			MW1LoDnkBMt = Dispatcher.CurrentDispatcher;
			return MW1LoDnkBMt;
		}
		return null;
	}

	private static void yATLoNbycL9(object object_1)
	{
		if (object_1 == null)
		{
			return;
		}
		try
		{
			Dispatcher val = zJqLojWf6us();
			if (val != null)
			{
				if (!val.CheckAccess())
				{
					val.BeginInvoke((DispatcherPriority)9, (Delegate)object_1);
				}
				else
				{
					((Action)object_1)();
				}
			}
		}
		catch
		{
		}
	}

	private static AgentSwarmHudWindow DqELocUBlsY()
	{
		if (KSmLoJSQZm7 == null)
		{
			KSmLoJSQZm7 = new AgentSwarmHudWindow();
			KSmLoJSQZm7.Closed += (object? sender, EventArgs e) =>
			{
				KSmLoJSQZm7 = null;
			};
		}
		return KSmLoJSQZm7;
	}

	public static void jbQLoTyT5RJ(string string_1, string string_2, string string_3, string string_4)
	{
		if (!xd1Lob2eL6L)
		{
			return;
		}
		yATLoNbycL9((Action)(() =>
		{
			try
			{
				if (IsOverlayEnabled)
				{
					AgentSwarmHudWindow agentSwarmHudWindow = DqELocUBlsY();
					if (!agentSwarmHudWindow.IsVisible)
					{
						agentSwarmHudWindow.Show();
					}
					agentSwarmHudWindow.oV9LoeKGq9A(string_1, string_2, string_3, string_4);
				}
			}
			catch
			{
			}
		}));
	}

	public static void R93Lo3WGZ5s(bool bool_1)
	{
		IsOverlayEnabled = bool_1;
		yATLoNbycL9((Action)(() =>
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (!bool_1)
				{
					if (KSmLoJSQZm7 != null && KSmLoJSQZm7.IsVisible)
					{
						KSmLoJSQZm7.Hide();
					}
				}
				else
				{
					AgentSwarmHudWindow agentSwarmHudWindow = DqELocUBlsY();
					Rect workArea = SystemParameters.WorkArea;
					agentSwarmHudWindow.Left = Math.Max(20.0, workArea.Right - 340.0);
					workArea = SystemParameters.WorkArea;
					agentSwarmHudWindow.Top = Math.Max(20.0, workArea.Top + 90.0);
					if (!agentSwarmHudWindow.IsVisible)
					{
						agentSwarmHudWindow.Show();
					}
				}
			}
			catch
			{
			}
		}));
	}

	public static void eQrLoZetMPQ()
	{
		yATLoNbycL9((Action)(() =>
		{
			try
			{
				if (KSmLoJSQZm7 != null)
				{
					KSmLoJSQZm7.e00LoxCLTiY();
				}
			}
			catch
			{
			}
		}));
	}

	static AgentSwarmHudWindow()
	{
		DWPLoRq8XGo = new string[6] { "#38BDF8", "#FB7185", "#34D399", "#FBBF24", "#A78BFA", "#F472B6" };
		xd1Lob2eL6L = true;
	}

	[CompilerGenerated]
	private void rNLLoP8mrOs(object? sender, EventArgs e)
	{
		DuULowApJro.Stop();
		if (IsVisible)
		{
			Hide();
		}
	}

	internal static bool RBLnaWwOBKUjO3IyIlRP()
	{
		return AeBpGHwOvj0PBAeDXIeO == null;
	}
}

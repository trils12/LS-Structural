using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairDrawingToolbarPanel : DockPanel
{
	private readonly Dictionary<StairCanvasTool, ToggleButton> wkLeEE1KLrX = new Dictionary<StairCanvasTool, ToggleButton>();

	private bool ErgeE4aCwpA;

	private object SiCeEoAInwr;

	[CompilerGenerated]
	private readonly StairDrawingCanvas AHheEkBXM1a;

	internal static object z0gwSlQPUYgn5VV64vgM;

	public StairDrawingCanvas Preview
	{
		[CompilerGenerated]
		get
		{
			return AHheEkBXM1a;
		}
	}

	public StairDrawingToolbarPanel(StairDrawingCanvas stairDrawingCanvas_1, bool bool_1)
	{
		AHheEkBXM1a = stairDrawingCanvas_1 ?? throw new ArgumentNullException("preview");
		LastChildFill = true;
		stairDrawingCanvas_1.EditingEnabled = bool_1;
		if (bool_1)
		{
			FrameworkElement element = sk3eEOW2Dfv();
			DockPanel.SetDock(element, Dock.Top);
			Children.Add(element);
			stairDrawingCanvas_1.ToolChanged += (object? sender, EventArgs e) =>
			{
				YcVeEahAjkq();
			};
		}
		Children.Add(stairDrawingCanvas_1);
	}

	private static Brush eLFeE7x4RaJ(Color color_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	private FrameworkElement sk3eEOW2Dfv()
	{
		WrapPanel wrapPanel = new WrapPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(2.0, 1.0, 2.0, 1.0)
		};
		cvweEqDoErl(wrapPanel, StairCanvasTool.Select, "Chọn", "Rê chuột lên dim, chữ, tag, bóng bóng LK, cao độ rồi kéo để di chuyển.\nNhấp đúp / F2: sửa chữ · Delete: ẩn hoặc xóa · Chuột phải: menu.");
		XpjeEgtmjPl(wrapPanel);
		cvweEqDoErl(wrapPanel, StairCanvasTool.DimHorizontal, "Dim ngang", "Chọn 2 điểm đo (bắt điểm) rồi chọn vị trí đường dim.");
		cvweEqDoErl(wrapPanel, StairCanvasTool.DimVertical, "Dim dọc", "Chọn 2 điểm đo (bắt điểm) rồi chọn vị trí đường dim.");
		cvweEqDoErl(wrapPanel, StairCanvasTool.DimAligned, "Dim xiên", "Đo theo 2 điểm bất kỳ, chọn khoảng lệch đường dim.");
		cvweEqDoErl(wrapPanel, StairCanvasTool.PartTag, "Tag CK", "Tag cấu kiện: rê chuột chọn chi tiết trên hình, đặt vị trí chữ.\nNội dung lấy từ mô hình 3D theo mẫu {Mark} - {Spec}... và tự cập nhật khi đổi thiết kế.");
		cvweEqDoErl(wrapPanel, StairCanvasTool.Note, "Ghi chú ↗", "Chọn điểm mũi tên chỉ vào, chọn vị trí chữ, nhập nội dung.");
		cvweEqDoErl(wrapPanel, StairCanvasTool.Text, "Chữ", "Chọn vị trí rồi nhập nội dung.");
		cvweEqDoErl(wrapPanel, StairCanvasTool.Level, "Cao độ", "Chọn điểm cao độ; mặt cắt tự gợi ý cao độ theo vị trí.");
		XpjeEgtmjPl(wrapPanel);
		Button aTNJjzS54lJ = AddButton(wrapPanel, "Hiển thị ▾", "Bật / tắt nhóm cấu kiện và chú thích trên hình này", null);
		aTNJjzS54lJ.Click += (object sender, RoutedEventArgs e) =>
		{
			Preview.trseKTPLqvG(aTNJjzS54lJ);
		};
		SiCeEoAInwr = AddButton(wrapPanel, "Vùng nhìn ▾", "Dời mặt cắt, chiều sâu nhìn, khung cắt vùng nhìn", null);
		((ButtonBase)SiCeEoAInwr).Click += (object sender, RoutedEventArgs e) =>
		{
			Preview.C2xeK3R7Ctm((UIElement)SiCeEoAInwr);
		};
		((UIElement)SiCeEoAInwr).Visibility = Visibility.Collapsed;
		Preview.ViewChanged += (object? sender, EventArgs e) =>
		{
			((UIElement)SiCeEoAInwr).Visibility = ((!Preview.IsSectionView) ? Visibility.Collapsed : Visibility.Visible);
		};
		XpjeEgtmjPl(wrapPanel);
		Button[] array = new Button[2]
		{
			AddButton(wrapPanel, "↶", "Hoàn tác (Ctrl+Z)", () =>
			{
				Preview.ejreKnVl72B();
			}),
			AddButton(wrapPanel, "↷", "Làm lại (Ctrl+Y)", () =>
			{
				Preview.DqgeKsLLvIn();
			})
		};
		foreach (Button obj in array)
		{
			obj.MinWidth = 0.0;
			obj.Width = 28.0;
			obj.Padding = new Thickness(0.0, 2.0, 0.0, 2.0);
		}
		XpjeEgtmjPl(wrapPanel);
		CheckBox checkBox = new CheckBox
		{
			Content = "Bắt điểm",
			IsChecked = Preview.SnapEnabled,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(4.0, 0.0, 4.0, 0.0),
			Foreground = Brushes.Gainsboro,
			ToolTip = "Bắt đầu nét, trung điểm, đỉnh đa giác, tâm tròn. Giữ Ctrl để tạm tắt."
		};
		checkBox.Checked += (object sender, RoutedEventArgs e) =>
		{
			Preview.SnapEnabled = true;
		};
		checkBox.Unchecked += (object sender, RoutedEventArgs e) =>
		{
			Preview.SnapEnabled = false;
		};
		wrapPanel.Children.Add(checkBox);
		YcVeEahAjkq();
		return new Border
		{
			Background = eLFeE7x4RaJ(Color.FromRgb(35, 38, 45)),
			BorderBrush = eLFeE7x4RaJ(Color.FromRgb(58, 62, 72)),
			BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0),
			Child = wrapPanel
		};
	}

	private void cvweEqDoErl(Panel panel_0, StairCanvasTool stairCanvasTool_0, string string_0, string string_1)
	{
		ToggleButton toggleButton = new ToggleButton
		{
			Content = string_0,
			ToolTip = string_1,
			Margin = new Thickness(1.0, 1.0, 1.0, 1.0),
			Padding = new Thickness(7.0, 2.0, 7.0, 2.0),
			FontSize = 11.0,
			MinHeight = 22.0
		};
		toggleButton.Click += (object sender, RoutedEventArgs e) =>
		{
			if (!ErgeE4aCwpA)
			{
				Preview.Tool = ((stairCanvasTool_0 != Preview.Tool || stairCanvasTool_0 == StairCanvasTool.Select) ? stairCanvasTool_0 : StairCanvasTool.Select);
				YcVeEahAjkq();
				Preview.Focus();
			}
		};
		wkLeEE1KLrX[stairCanvasTool_0] = toggleButton;
		panel_0.Children.Add(toggleButton);
	}

	private static Button AddButton(Panel panel, object text, object tip, Action action)
	{
		Button button = new Button
		{
			Content = text,
			ToolTip = tip,
			Margin = new Thickness(1.0, 1.0, 1.0, 1.0),
			Padding = new Thickness(7.0, 2.0, 7.0, 2.0),
			FontSize = 11.0,
			MinHeight = 22.0
		};
		if (action != null)
		{
			button.Click += (object sender, RoutedEventArgs e) =>
			{
				action();
			};
		}
		panel.Children.Add(button);
		return button;
	}

	private static void XpjeEgtmjPl(Panel panel_0)
	{
		panel_0.Children.Add(new Border
		{
			Width = 1.0,
			Margin = new Thickness(4.0, 3.0, 4.0, 3.0),
			Background = eLFeE7x4RaJ(Color.FromRgb(80, 85, 96))
		});
	}

	private void YcVeEahAjkq()
	{
		ErgeE4aCwpA = true;
		try
		{
			foreach (KeyValuePair<StairCanvasTool, ToggleButton> item in wkLeEE1KLrX)
			{
				item.Value.IsChecked = item.Key == Preview.Tool;
			}
		}
		finally
		{
			ErgeE4aCwpA = false;
		}
	}

	[CompilerGenerated]
	private void rrFeEKn2FoK(object? sender, EventArgs e)
	{
		YcVeEahAjkq();
	}

	internal static bool zSlkasQPLH342KwnJYiy()
	{
		return z0gwSlQPUYgn5VV64vgM == null;
	}
}

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Setup.CommandPalette;

[RibbonCommandAttribute(Name = "SyncTutorialDatabase", Text = "Đồng Bộ Tool", Tooltip = "Đồng bộ danh sách lệnh lên Server Hướng Dẫn Công Cụ (Chỉ dành cho Admin)")]
[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class SyncTutorialDatabaseCommand : IExternalCommand
{
	private static readonly HttpClient aNcLyMDVsrf;

	internal static object bjxQ2WwunJnN8XWUwngM;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		if (JnZLylxXOdp())
		{
			try
			{
				List<CommandPaletteItem> list = CommandPaletteRegistry.jwRLym2Pqkg();
				List<object> list2 = new List<object>();
				foreach (CommandPaletteItem item in list)
				{
					list2.Add(new
					{
						part = item.Group,
						title = item.DisplayName,
						internalName = item.CommandName,
						url = ""
					});
				}
				StringContent content = new StringContent(JsonSerializerHelper.McUnYeWLV6q(new
				{
					action = "syncCommands",
					commands = list2
				}), Encoding.UTF8, "application/json");
				Task<HttpResponseMessage> task = aNcLyMDVsrf.PostAsync("https://api.revitaddin.com/api/Tutorials/sync-commands", content);
				task.Wait();
				if (!task.Result.IsSuccessStatusCode)
				{
					TaskDialog.Show("Lỗi", $"Lỗi từ server: {task.Result.StatusCode}");
				}
				else
				{
					TaskDialog.Show("Đồng Bộ Thành Công", "Đã gửi toàn bộ danh sách lệnh lên Server thành công.");
				}
				return Result.Succeeded;
			}
			catch (Exception ex)
			{
				string_0 = ex.Message;
				TaskDialog.Show("Lỗi Đồng Bộ", "Có lỗi khi đồng bộ lên Server: " + ex.Message);
				return Result.Failed;
			}
		}
		return Result.Cancelled;
	}

	private bool JnZLylxXOdp()
	{
		Window NuiPvujR91V = new Window
		{
			Title = "Xác Thực Quyền Admin - HT-Structural",
			Width = 450.0,
			Height = 310.0,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			ResizeMode = ResizeMode.NoResize,
			Topmost = true,
			Background = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#1E1E1E")),
			Foreground = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#D4D4D4")),
			FontFamily = new FontFamily("Segoe UI")
		};
		System.Windows.Controls.Grid grid = new System.Windows.Controls.Grid
		{
			Margin = new Thickness(20.0, 16.0, 20.0, 16.0)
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
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
		};
		TextBlock element = new TextBlock
		{
			Text = "\ud83d\udd12  XÁC THỰC QUYỀN HỆ THỐNG (ADMIN)",
			FontSize = 14.0,
			FontWeight = FontWeights.Bold,
			Foreground = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#FFFFFF")),
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		stackPanel.Children.Add(element);
		Border border = new Border
		{
			Background = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#2A2415")),
			BorderBrush = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#855A1A")),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(10.0, 8.0, 10.0, 8.0)
		};
		TextBlock child = new TextBlock
		{
			Text = "⚠\ufe0f Lưu ý: Tính năng này chỉ dành riêng cho Admin quản trị để đồng bộ cấu hình lên Server. Người dùng thông thường vui lòng không tự ý thao tác.",
			FontSize = 11.0,
			Foreground = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#FBBF24")),
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 16.0
		};
		border.Child = child;
		stackPanel.Children.Add(border);
		System.Windows.Controls.Grid.SetRow(stackPanel, 0);
		grid.Children.Add(stackPanel);
		Border border2 = new Border
		{
			Background = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#252526")),
			BorderBrush = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#333333")),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(14.0, 10.0, 14.0, 10.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
		};
		StackPanel stackPanel2 = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock element2 = new TextBlock
		{
			Text = "Mật khẩu Quản trị Admin:",
			FontSize = 11.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#A0A0A0")),
			Margin = new Thickness(0.0, 0.0, 0.0, 4.0)
		};
		PasswordBox uEkPv5nXfnS = new PasswordBox
		{
			Background = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#1E1E1E")),
			Foreground = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#FFFFFF")),
			BorderBrush = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#3E3E42")),
			BorderThickness = new Thickness(1.0),
			Height = 32.0,
			Padding = new Thickness(6.0, 4.0, 6.0, 4.0),
			FontSize = 13.0
		};
		stackPanel2.Children.Add(element2);
		stackPanel2.Children.Add(uEkPv5nXfnS);
		border2.Child = stackPanel2;
		System.Windows.Controls.Grid.SetRow(border2, 1);
		grid.Children.Add(border2);
		StackPanel stackPanel3 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right
		};
		Button element3 = new Button
		{
			Content = "Hủy",
			Width = 80.0,
			Height = 30.0,
			Background = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#2D2D30")),
			Foreground = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#A0A0A0")),
			BorderBrush = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#3E3E42")),
			BorderThickness = new Thickness(1.0),
			IsCancel = true,
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
		};
		Button button = new Button
		{
			Content = "Xác nhận",
			Width = 100.0,
			Height = 30.0,
			Background = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#0E639C")),
			Foreground = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#FFFFFF")),
			BorderThickness = new Thickness(0.0),
			FontWeight = FontWeights.Bold,
			IsDefault = true
		};
		string KGdPv8dlCq3 = "";
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			KGdPv8dlCq3 = uEkPv5nXfnS.Password;
			NuiPvujR91V.DialogResult = true;
		};
		stackPanel3.Children.Add(element3);
		stackPanel3.Children.Add(button);
		System.Windows.Controls.Grid.SetRow(stackPanel3, 2);
		grid.Children.Add(stackPanel3);
		NuiPvujR91V.Content = grid;
		NuiPvujR91V.Loaded += (object sender, RoutedEventArgs e) =>
		{
			uEkPv5nXfnS.Focus();
		};
		if (NuiPvujR91V.ShowDialog() != true || (!(KGdPv8dlCq3 == "htadmin2026") && !(KGdPv8dlCq3 == "HT_0914922502")))
		{
			return false;
		}
		return true;
	}

	static SyncTutorialDatabaseCommand()
	{
		aNcLyMDVsrf = new HttpClient(new HttpClientHandler
		{
			AllowAutoRedirect = true
		});
	}

	internal static bool PcTvRawusvR1GvYfm8cy()
	{
		return bjxQ2WwunJnN8XWUwngM == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public partial class SeismicCheckWindow : BaseWindow, IComponentConnector
{
	private readonly SeismicCheckViewModel PRGNZM9XaPD;

	private bool j8rNZ9GJhfD;

	private static object pya2vf6Eix1tYetidCwc;

	public SeismicCheckWindow(SeismicCheckViewModel seismicCheckViewModel_1)
	{
		InitializeComponent();
		PRGNZM9XaPD = seismicCheckViewModel_1;
		DataContext = seismicCheckViewModel_1;
		Closed += (object? sender, EventArgs e) =>
		{
			PRGNZM9XaPD.Dispose();
		};
	}

	private static bool fenN3EJlTPy(DependencyObject dependencyObject_0)
	{
		if (!Validation.GetHasError(dependencyObject_0))
		{
			if (dependencyObject_0 is DataGrid dataGrid && (!dataGrid.CommitEdit(DataGridEditingUnit.Cell, exitEditingMode: true) || !dataGrid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true)))
			{
				return false;
			}
			int num = 0;
			while (true)
			{
				if (num < VisualTreeHelper.GetChildrenCount(dependencyObject_0))
				{
					if (!fenN3EJlTPy(VisualTreeHelper.GetChild(dependencyObject_0, num)))
					{
						break;
					}
					num++;
					continue;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private void E0FN344RorA(Action action_1)
	{
		try
		{
			if (!fenN3EJlTPy((DependencyObject)(object)this))
			{
				throw new InvalidOperationException("Có ô nhập không hợp lệ. Hãy sửa số liệu trước khi tính/xuất.");
			}
			Mouse.OverrideCursor = Cursors.Wait;
			action_1();
		}
		catch (Exception ex)
		{
			PRGNZM9XaPD.Status = ex.Message;
			MessageBox.Show(this, ex.Message, "Kiểm tra kháng chấn", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		finally
		{
			Mouse.OverrideCursor = null;
		}
	}

	private void Connect(object sender, RoutedEventArgs e)
	{
		E0FN344RorA(PRGNZM9XaPD.Connect);
	}

	private void fMQN3oUqvMH(object sender, RoutedEventArgs e)
	{
		E0FN344RorA(() =>
		{
			PRGNZM9XaPD.Calculate((SeismicMemberGroup)((FrameworkElement)sender).DataContext);
		});
	}

	private void U8MN3k8oey2(object sender, RoutedEventArgs e)
	{
		foreach (SeismicMemberItem visibleMember in ((SeismicMemberGroup)((FrameworkElement)sender).DataContext).VisibleMembers)
		{
			visibleMember.Selected = true;
		}
	}

	private void cnnN3A6QJaI(object sender, RoutedEventArgs e)
	{
		foreach (SeismicMemberItem member in ((SeismicMemberGroup)((FrameworkElement)sender).DataContext).Members)
		{
			member.Selected = false;
		}
	}

	private void AqDN3FjXbeA(object sender, RoutedEventArgs e)
	{
		foreach (SeismicMemberItem member in PRGNZM9XaPD.Columns.Members)
		{
			member.Selected = member.SourceSelected;
		}
		PRGNZM9XaPD.Status = "Đã chọn theo tập lựa chọn tại lần kết nối gần nhất. Kết nối lại để cập nhật lựa chọn nguồn.";
	}

	private void iv6N3Y4Pde5(object sender, RoutedEventArgs e)
	{
		if (((FrameworkElement)sender).DataContext is SeismicMemberGroup seismicMemberGroup)
		{
			seismicMemberGroup.K4YNTSCS9SL(bool_1: true);
		}
	}

	private void xWQN3dCmDB3(object sender, RoutedEventArgs e)
	{
		if (((FrameworkElement)sender).DataContext is SeismicMemberGroup seismicMemberGroup)
		{
			seismicMemberGroup.K4YNTSCS9SL(bool_1: false);
		}
	}

	private void wkWN3p0Dn62(object sender, RoutedEventArgs e)
	{
		if (((FrameworkElement)sender).DataContext is SeismicMemberGroup seismicMemberGroup)
		{
			seismicMemberGroup.qFfNTWTE18R();
		}
	}

	private void bbmN3tICpZX(object sender, RoutedEventArgs e)
	{
		DependencyObject val = (DependencyObject)(object)(FrameworkElement)sender;
		while (val != null)
		{
			if (val is Popup popup)
			{
				popup.IsOpen = false;
				break;
			}
			DependencyObject parent = VisualTreeHelper.GetParent(val);
			if (parent == null)
			{
				parent = LogicalTreeHelper.GetParent(val);
			}
			val = parent;
		}
	}

	private void kGLN3zb25QU(object sender, RoutedEventArgs e)
	{
		E0FN344RorA(PRGNZM9XaPD.W8XN3CphSYf);
	}

	private void hFwNZVIgddU(object sender, RoutedEventArgs e)
	{
		E0FN344RorA(PRGNZM9XaPD.Y8qN3itv7OJ);
	}

	private void XiQNZnG0h3G(object sender, RoutedEventArgs e)
	{
		E0FN344RorA(PRGNZM9XaPD.ajPN3nT91pJ);
	}

	private void VYANZsO2oM6(object sender, RoutedEventArgs e)
	{
		E0FN344RorA(PRGNZM9XaPD.sUjN3sTRFG3);
	}

	private void ixMNZHuRGvQ(object sender, RoutedEventArgs e)
	{
		E0FN344RorA(PRGNZM9XaPD.V6lN3HQKPGP);
	}

	private void lr6NZUy9GNd(object sender, RoutedEventArgs e)
	{
		E0FN344RorA(PRGNZM9XaPD.baDN3U9iS6g);
	}

	private void xp1NZLm8jG8(object sender, RoutedEventArgs e)
	{
		E0FN344RorA(() =>
		{
			int selectedIndex = ((Selector)Tabs).SelectedIndex;
			if (selectedIndex < 2)
			{
				throw new InvalidOperationException("Chọn tab Cột, Vách hoặc P-Delta để xuất kết quả.");
			}
			int num = selectedIndex - 1;
			string contents = SeismicCheckHtmlReportBuilder.PSCN3utulls(PRGNZM9XaPD, num);
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				FileName = ((num == 1) ? "KiemTraCot" : ((num != 2) ? "KiemTraPDelta" : "KiemTraVach")),
				Filter = "Báo cáo HTML (*.html)|*.html",
				DefaultExt = ".html"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				File.WriteAllText(saveFileDialog.FileName, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				PRGNZM9XaPD.Status = "Đã xuất: " + saveFileDialog.FileName + ". Đang mở báo cáo...";
				try
				{
					Process.Start(new ProcessStartInfo
					{
						FileName = saveFileDialog.FileName,
						UseShellExecute = true
					});
				}
				catch
				{
				}
			}
		});
	}

	private void FGuNZC4Q4Yl(object sender, RoutedEventArgs e)
	{
		E0FN344RorA(() =>
		{
			int selectedIndex = ((Selector)Tabs).SelectedIndex;
			if (selectedIndex < 2)
			{
				throw new InvalidOperationException("Chọn tab Cột, Vách hoặc P-Delta để xuất kết quả.");
			}
			int num = selectedIndex - 1;
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				FileName = ((num == 1) ? "KiemTraCot" : ((num != 2) ? "KiemTraPDelta" : "KiemTraVach")),
				Filter = "Excel Workbook (*.xlsx)|*.xlsx",
				DefaultExt = ".xlsx"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				SeismicCheckHtmlReportBuilder.MKiN37LpMdk(PRGNZM9XaPD, num, saveFileDialog.FileName);
				PRGNZM9XaPD.Status = "Đã xuất Excel: " + saveFileDialog.FileName + ". Đang mở bảng tính...";
				try
				{
					Process.Start(new ProcessStartInfo
					{
						FileName = saveFileDialog.FileName,
						UseShellExecute = true
					});
				}
				catch
				{
				}
			}
		});
	}


	[CompilerGenerated]
	private void wSGNZi9NdZQ(object? sender, EventArgs e)
	{
		PRGNZM9XaPD.Dispose();
	}

	[CompilerGenerated]
	private void MSMNZeDpJHQ()
	{
		int selectedIndex = ((Selector)Tabs).SelectedIndex;
		if (selectedIndex < 2)
		{
			throw new InvalidOperationException("Chọn tab Cột, Vách hoặc P-Delta để xuất kết quả.");
		}
		int num = selectedIndex - 1;
		string contents = SeismicCheckHtmlReportBuilder.PSCN3utulls(PRGNZM9XaPD, num);
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			FileName = ((num == 1) ? "KiemTraCot" : ((num != 2) ? "KiemTraPDelta" : "KiemTraVach")),
			Filter = "Báo cáo HTML (*.html)|*.html",
			DefaultExt = ".html"
		};
		if (saveFileDialog.ShowDialog(this) == true)
		{
			File.WriteAllText(saveFileDialog.FileName, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			PRGNZM9XaPD.Status = "Đã xuất: " + saveFileDialog.FileName + ". Đang mở báo cáo...";
			try
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = saveFileDialog.FileName,
					UseShellExecute = true
				});
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private void qvANZlayyDe()
	{
		int selectedIndex = ((Selector)Tabs).SelectedIndex;
		if (selectedIndex < 2)
		{
			throw new InvalidOperationException("Chọn tab Cột, Vách hoặc P-Delta để xuất kết quả.");
		}
		int num = selectedIndex - 1;
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			FileName = ((num == 1) ? "KiemTraCot" : ((num != 2) ? "KiemTraPDelta" : "KiemTraVach")),
			Filter = "Excel Workbook (*.xlsx)|*.xlsx",
			DefaultExt = ".xlsx"
		};
		if (saveFileDialog.ShowDialog(this) == true)
		{
			SeismicCheckHtmlReportBuilder.MKiN37LpMdk(PRGNZM9XaPD, num, saveFileDialog.FileName);
			PRGNZM9XaPD.Status = "Đã xuất Excel: " + saveFileDialog.FileName + ". Đang mở bảng tính...";
			try
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = saveFileDialog.FileName,
					UseShellExecute = true
				});
			}
			catch
			{
			}
		}
	}

	internal static bool hqG45a6EeLxiQ0SgTr7f()
	{
		return pya2vf6Eix1tYetidCwc == null;
	}
}

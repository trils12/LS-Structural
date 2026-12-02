using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Management.AutoBackup;

public partial class BackupWarningWindow : BaseWindow, IComponentConnector
{
	private readonly Document Ss2Lxau7rbP;

	private readonly DocumentBackupState KisLxKrYuHu;

	private bool tcJLxE3HdB5;

	internal static object wTjvPYwfQLqLxjehACyn;

	public BackupWarningWindow(Document document_1, DocumentBackupState documentBackupState_0)
	{
		InitializeComponent();
		Ss2Lxau7rbP = document_1;
		KisLxKrYuHu = documentBackupState_0 ?? AutoBackupService.xThL9XVDlrc(document_1);
		RJpLx7sfVhB();
	}

	private void RJpLx7sfVhB()
	{
		object obj;
		if (Ss2Lxau7rbP == null || string.IsNullOrWhiteSpace(Ss2Lxau7rbP.PathName))
		{
			Document ss2Lxau7rbP = Ss2Lxau7rbP;
			if (ss2Lxau7rbP == null)
			{
				obj = null;
			}
			else
			{
				obj = ss2Lxau7rbP.Title;
				if (obj != null)
				{
					goto IL_0048;
				}
			}
			obj = "Project.rvt";
		}
		else
		{
			obj = Path.GetFileName(Ss2Lxau7rbP.PathName);
		}
		goto IL_0048;
		IL_0048:
		string header = (string)obj;
		((HeaderedContentControl)DocGroupBox).Header = header;
		int value = Math.Max(1, (int)Math.Round(KisLxKrYuHu.xpUL9H43p1m().TotalMinutes));
		TxtElapsed.Text = $"{value} phút";
		TxtChanges.Text = KisLxKrYuHu.UnsavedChangesCount.ToString();
		FooterBar.StatusText = "Thư mục: " + AutoBackupService.NdEL91fpNxC(Ss2Lxau7rbP);
	}

	private void fE7LxO03789(object sender, RoutedEventArgs e)
	{
		AutoBackupService.ybaL97iuIsd(Ss2Lxau7rbP, bool_2: true, out var _);
		DialogResult = true;
		Close();
	}

	private void FNyLxqhJwpb(object sender, RoutedEventArgs e)
	{
		AutoBackupService.ybaL97iuIsd(Ss2Lxau7rbP, bool_2: false, out var _);
		DialogResult = true;
		Close();
	}

	private void IkHLxgdHGla(object sender, RoutedEventArgs e)
	{
		if (KisLxKrYuHu != null)
		{
			KisLxKrYuHu.SnoozeUntilUtc = DateTime.UtcNow.AddMinutes(10.0);
		}
		DialogResult = false;
		Close();
	}


	internal static bool irwbfbwf6v1e3qTClE9l()
	{
		return wTjvPYwfQLqLxjehACyn == null;
	}
}

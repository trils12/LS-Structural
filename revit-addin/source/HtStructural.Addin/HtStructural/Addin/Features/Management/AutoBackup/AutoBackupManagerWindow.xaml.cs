using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Management.AutoBackup;

public partial class AutoBackupManagerWindow : BaseWindow, IComponentConnector
{
	private readonly AutoBackupManagerViewModel X1QLx8cAXDl;

	private bool fbwLx5pI8yH;

	private static object AdJToNwfGTTIJHYjbnuW;

	public AutoBackupManagerWindow(Document document_0)
	{
		InitializeComponent();
		X1QLx8cAXDl = new AutoBackupManagerViewModel(document_0);
		DataContext = X1QLx8cAXDl;
		Closed += HNeLxrI57Xx;
	}

	private void HNeLxrI57Xx(object sender, EventArgs e)
	{
		X1QLx8cAXDl?.Dispose();
	}

	private void PLALxXB9gRB(object sender, TextCompositionEventArgs e)
	{
		if (string.IsNullOrEmpty(e.Text))
		{
			return;
		}
		string text = e.Text;
		for (int i = 0; i < text.Length; i++)
		{
			if (!char.IsDigit(text[i]))
			{
				e.Handled = true;
				break;
			}
		}
	}

	private void TLILx0VscQA(object sender, RoutedEventArgs e)
	{
		X1QLx8cAXDl?.X10LxsRED3i();
	}

	private void jWRLx2y8F1q(object sender, RoutedEventArgs e)
	{
		X1QLx8cAXDl?.Dv7LxHlH7I8();
	}

	private void JihLxfaaHbn(object sender, RoutedEventArgs e)
	{
		X1QLx8cAXDl?.DfhLxUbTVcl();
	}

	private void nR7LxIMcGK8(object sender, RoutedEventArgs e)
	{
		X1QLx8cAXDl?.zKxLxLUeCvB();
	}

	private void CSgLxypkayQ(object sender, RoutedEventArgs e)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chọn thư mục lưu các bản sao lưu dự án";
		folderBrowserDialog.ShowNewFolderButton = true;
		if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog.SelectedPath))
		{
			X1QLx8cAXDl?.n8uLxCv5jVP(folderBrowserDialog.SelectedPath);
		}
	}

	private void c79LxSpM45q(object sender, RoutedEventArgs e)
	{
		X1QLx8cAXDl?.NBwLxnwjaW1();
		Close();
	}

	private void BmHLxWLldRw(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool mvmwxGwfhC57eaxGJuNd()
	{
		return AdJToNwfGTTIJHYjbnuW == null;
	}
}

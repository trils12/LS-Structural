using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public partial class EditDinhMucDialog : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private string m6unTMdoALr = string.Empty;

	[CompilerGenerated]
	private string HvLnT936iLj = string.Empty;

	[CompilerGenerated]
	private string Qp6nTx4eR7o = string.Empty;

	private bool zVDnTm7fYAk;

	internal static object H2NhPchKSTDkMAqRPFHb;

	public string MaHieu
	{
		[CompilerGenerated]
		get
		{
			return m6unTMdoALr;
		}
		[CompilerGenerated]
		private set
		{
			m6unTMdoALr = value;
		}
	}

	public string TenCongTac
	{
		[CompilerGenerated]
		get
		{
			return HvLnT936iLj;
		}
		[CompilerGenerated]
		private set
		{
			HvLnT936iLj = value;
		}
	}

	public string DonVi
	{
		[CompilerGenerated]
		get
		{
			return Qp6nTx4eR7o;
		}
		[CompilerGenerated]
		private set
		{
			Qp6nTx4eR7o = value;
		}
	}

	public EditDinhMucDialog(string? string_3 = null, string? string_4 = null, string? string_5 = null)
	{
		InitializeComponent();
		((TextBox)MaHieuTextBox).Text = string_3 ?? string.Empty;
		TenCongTacTextBox.Text = string_4 ?? string.Empty;
		DonViTextBox.Text = string_5 ?? string.Empty;
		((UIElement)MaHieuTextBox).Focus();
		if (!string.IsNullOrEmpty(((TextBox)MaHieuTextBox).Text))
		{
			((TextBoxBase)MaHieuTextBox).SelectAll();
		}
	}

	private void EdwnTe9gXAX(object sender, RoutedEventArgs e)
	{
		string text = ((TextBox)MaHieuTextBox).Text;
		object obj;
		if (text == null)
		{
			obj = null;
		}
		else
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_0017;
			}
		}
		obj = string.Empty;
		goto IL_0017;
		IL_0039:
		object obj2;
		TenCongTac = (string)obj2;
		string text2 = DonViTextBox.Text;
		object obj3;
		if (text2 != null)
		{
			obj3 = text2.Trim();
			if (obj3 != null)
			{
				goto IL_0055;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = string.Empty;
		goto IL_0055;
		IL_0055:
		DonVi = (string)obj3;
		if (!string.IsNullOrWhiteSpace(MaHieu))
		{
			DialogResult = true;
			Close();
		}
		else
		{
			MessageBox.Show(Strings.Common_Msg_CodeMustNotEmpty, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			((UIElement)MaHieuTextBox).Focus();
		}
		return;
		IL_0017:
		MaHieu = (string)obj;
		string text3 = TenCongTacTextBox.Text;
		if (text3 != null)
		{
			obj2 = text3.Trim();
			if (obj2 != null)
			{
				goto IL_0039;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = string.Empty;
		goto IL_0039;
	}

	private void cYqnTl13yaM(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool iH2Bk2hKWMIOsqSwFxQq()
	{
		return H2NhPchKSTDkMAqRPFHb == null;
	}
}

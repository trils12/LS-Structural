using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public partial class PasswordDialog : BaseWindow, IComponentConnector
{
	private static string? sbRnTPSOktT;

	[CompilerGenerated]
	private string kMLnTRgLhoD = string.Empty;

	private bool KwwnTJpjcV0;

	internal static object dVo0KShK5ZyUhxBT0kWm;

	public string Password
	{
		[CompilerGenerated]
		get
		{
			return kMLnTRgLhoD;
		}
		[CompilerGenerated]
		private set
		{
			kMLnTRgLhoD = value;
		}
	}

	public static bool iBinTcHu26a()
	{
		return sbRnTPSOktT == "HT-Structural@2025";
	}

	public PasswordDialog()
	{
		InitializeComponent();
		if (!string.IsNullOrEmpty(sbRnTPSOktT))
		{
			((PasswordBox)PasswordBox).Password = sbRnTPSOktT;
		}
		((UIElement)PasswordBox).Focus();
	}

	private void CmjnTTFEx3x(object sender, RoutedEventArgs e)
	{
		Password = ((PasswordBox)PasswordBox).Password;
		if (!(Password == "HT-Structural@2025"))
		{
			sbRnTPSOktT = null;
		}
		else
		{
			sbRnTPSOktT = "HT-Structural@2025";
		}
		DialogResult = true;
		Close();
	}

	private void S0LnT3JPChn(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void L4DnTZbTpMX(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6)
		{
			CmjnTTFEx3x(sender, e);
		}
	}


	internal static bool YRCX3LhKuiJ86V3HS7r9()
	{
		return dVo0KShK5ZyUhxBT0kWm == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public partial class FoundationDrawingSettingsWindow : BaseWindow, IComponentConnector
{
	private bool LdQsX4PhUb6;

	private static object ry4hyhwMh3qAyyqlFIjf;

	public FoundationDrawingSettingsWindow()
	{
		InitializeComponent();
	}

	private void s5WsXEaEJtW(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (!e.Handled && (int)e.Key == 13)
		{
			e.Handled = true;
			Close();
		}
	}


	internal static bool Wa1YAjwMwGwmDKitJRG0()
	{
		return ry4hyhwMh3qAyyqlFIjf == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AutoOrthogonalMembers.UI;

public partial class AutoOrthogonalWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private readonly AutoOrthogonalViewModel kyRjpeSQJrg;

	private bool v6PjplnQWKY;

	private static object tMuN3y67ImU3k2GDpnHU;

	public AutoOrthogonalViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return kyRjpeSQJrg;
		}
	}

	public AutoOrthogonalWindow(AutoOrthogonalViewModel autoOrthogonalViewModel_1)
	{
		InitializeComponent();
		kyRjpeSQJrg = autoOrthogonalViewModel_1;
		DataContext = ViewModel;
	}

	private void GAHjpCR4P0J(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void vT8jpimjv6r(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool IOZjca67yj0AtlqiwinI()
	{
		return tMuN3y67ImU3k2GDpnHU == null;
	}
}

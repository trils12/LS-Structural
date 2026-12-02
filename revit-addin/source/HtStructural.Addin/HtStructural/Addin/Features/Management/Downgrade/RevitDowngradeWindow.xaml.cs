using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Management.Downgrade;

public partial class RevitDowngradeWindow : BaseWindow, IComponentConnector
{
	private bool eHcLTGQ3f3F;

	private static object qluTIrwI6wIgKLO5vIlL;

	public RevitDowngradeWindow(RevitDowngradeViewModel revitDowngradeViewModel_0)
	{
		InitializeComponent();
		DataContext = revitDowngradeViewModel_0;
	}


	internal static bool EcBd2iwIrTje403mr59l()
	{
		return qluTIrwI6wIgKLO5vIlL == null;
	}
}

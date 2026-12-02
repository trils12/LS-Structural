using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Annotation.Dimension.Foundation;

public partial class FoundationGridDimWindow : BaseWindow, IComponentConnector
{
	private bool tIGPb13hnY;

	private static object zJ69pkh8YcA7rLH5Vbdu;

	public FoundationGridDimWindow()
	{
		InitializeComponent();
	}

	private void qedPDrAki3(object sender, TextCompositionEventArgs e)
	{
		Regex regex = new Regex("[^0-9.]+");
		e.Handled = regex.IsMatch(e.Text);
	}


	internal static bool nm258hh8dXm3hrqs6N3Y()
	{
		return zJ69pkh8YcA7rLH5Vbdu == null;
	}
}

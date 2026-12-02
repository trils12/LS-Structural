using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam;

public partial class DimBeamWindow : BaseWindow, IComponentConnector
{
	private bool ypyZBFxmic;

	private static object DB0xnTh8fp165d0EGTPm;

	public DimBeamWindow()
	{
		InitializeComponent();
	}

	private void JWQZDRq5ff(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void pqJZbfvvBe(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void mtaZvjpUMO(object sender, RoutedEventArgs e)
	{
		if (!(sender is TextBox textBox) || !(DataContext is DimBeamViewModel dimBeamViewModel))
		{
			return;
		}
		string text = textBox.Text?.Trim();
		double result;
		if (string.IsNullOrEmpty(text))
		{
			dimBeamViewModel.TextMoveThreshold = 1.0;
			textBox.Text = "1.00";
		}
		else if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			if (result >= 0.1)
			{
				if (!(result <= 10.0))
				{
					result = 10.0;
					textBox.Text = result.ToString("N2", CultureInfo.InvariantCulture);
				}
			}
			else
			{
				result = 0.1;
				textBox.Text = result.ToString("N2", CultureInfo.InvariantCulture);
			}
			dimBeamViewModel.TextMoveThreshold = result;
		}
		else
		{
			textBox.Text = dimBeamViewModel.TextMoveThreshold.ToString("N2", CultureInfo.InvariantCulture);
		}
	}


	internal static bool wjWOW2h8IYvDnRgyRNGf()
	{
		return DB0xnTh8fp165d0EGTPm == null;
	}
}

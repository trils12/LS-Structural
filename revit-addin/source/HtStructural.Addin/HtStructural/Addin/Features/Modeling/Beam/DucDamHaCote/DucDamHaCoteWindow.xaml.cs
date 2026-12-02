using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.Beam.DucDamHaCote;

public partial class DucDamHaCoteWindow : BaseWindow, IComponentConnector
{
	private readonly DucDamHaCoteViewModel wQWlQnIGB81;

	private bool kI8lQsrLBEO;

	private static object eAab5BQQpo5QTJUZRcUD;

	public DucDamHaCoteWindow(DucDamHaCoteViewModel ducDamHaCoteViewModel_1)
	{
		InitializeComponent();
		wQWlQnIGB81 = ducDamHaCoteViewModel_1;
		DataContext = wQWlQnIGB81;
	}

	private void Ee1lwFjsUPM(object sender, RoutedEventArgs e)
	{
		wQWlQnIGB81.I6ClwWqraXq(50.0);
	}

	private void gRnlwYST7Hd(object sender, RoutedEventArgs e)
	{
		wQWlQnIGB81.I6ClwWqraXq(70.0);
	}

	private void OJqlwdkQUVH(object sender, RoutedEventArgs e)
	{
		wQWlQnIGB81.I6ClwWqraXq(100.0);
	}

	private void A9HlwpVimCZ(object sender, RoutedEventArgs e)
	{
		wQWlQnIGB81.I6ClwWqraXq(150.0);
	}

	private void mZ2lwtdY8XF(object sender, RoutedEventArgs e)
	{
		if (wQWlQnIGB81.ChieuSauMm > 0.0)
		{
			wQWlQnIGB81.SelectedAction = DucDamAction.ExecuteCut;
			DialogResult = true;
			Close();
		}
		else
		{
			wQWlQnIGB81.StatusMessage = "Vui long nhap chieu sau ha cot hop le (> 0 mm)!";
		}
	}

	private void LQklwzeuXP4(object sender, RoutedEventArgs e)
	{
		wQWlQnIGB81.SelectedAction = DucDamAction.RestoreBeams;
		DialogResult = true;
		Close();
	}

	private void sMZlQVJdVao(object sender, RoutedEventArgs e)
	{
		wQWlQnIGB81.SelectedAction = DucDamAction.None;
		DialogResult = false;
		Close();
	}


	internal static bool ILm8HdQQtet5esNFMjbI()
	{
		return eAab5BQQpo5QTJUZRcUD == null;
	}
}

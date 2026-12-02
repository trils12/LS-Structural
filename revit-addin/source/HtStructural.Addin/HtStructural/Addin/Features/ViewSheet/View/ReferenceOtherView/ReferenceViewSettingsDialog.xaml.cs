using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.ViewSheet.View.ReferenceOtherView;

public partial class ReferenceViewSettingsDialog : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private double Yx545JAAto = 100.0;

	[CompilerGenerated]
	private bool RZp4uG26oi;

	private bool oaN41stZIX;

	private static object AyjPFfhqXncIIviCSQRv;

	public double OffsetMm
	{
		[CompilerGenerated]
		get
		{
			return Yx545JAAto;
		}
		[CompilerGenerated]
		private set
		{
			Yx545JAAto = value;
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return RZp4uG26oi;
		}
		[CompilerGenerated]
		private set
		{
			RZp4uG26oi = value;
		}
	}

	public ReferenceViewSettingsDialog()
	{
		InitializeComponent();
	}

	private void GXF4W2KUnK(object sender, RoutedEventArgs e)
	{
		if (!double.TryParse(TxtOffset.Text.Trim(), out var result) || result < 0.0)
		{
			MessageBox.Show(this, "Vui long nhap so >= 0", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		OffsetMm = result;
		IsConfirmed = true;
		DialogResult = true;
		Close();
	}

	private void wnL4886bUa(object sender, RoutedEventArgs e)
	{
		IsConfirmed = false;
		DialogResult = false;
		Close();
	}


	internal static bool CXe0P2hq0APyyFxLPSSX()
	{
		return AyjPFfhqXncIIviCSQRv == null;
	}
}

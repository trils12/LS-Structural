using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.ViewSheet.View.SelectCropView;

public partial class SelectCropViewWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private double S3Vo3w0F1B;

	[CompilerGenerated]
	private bool JbVoZepdRK = true;

	private bool ntroPqwFsM;

	private static object w6gb4LhqS5ILND1Kj233;

	public double OffsetMillimeters
	{
		[CompilerGenerated]
		get
		{
			return S3Vo3w0F1B;
		}
		[CompilerGenerated]
		private set
		{
			S3Vo3w0F1B = value;
		}
	}

	public bool ShowCropBorder
	{
		[CompilerGenerated]
		get
		{
			return JbVoZepdRK;
		}
		[CompilerGenerated]
		private set
		{
			JbVoZepdRK = value;
		}
	}

	public SelectCropViewWindow()
	{
		InitializeComponent();
	}

	private void Fhdoc0TSiA(object sender, RoutedEventArgs e)
	{
		if (DqsoTHujlf(((TextBox)offsetTextBox).Text, out var double_))
		{
			OffsetMillimeters = double_;
			ShowCropBorder = ((ToggleButton)cropboxCheckBox).IsChecked ?? true;
			DialogResult = true;
		}
		else
		{
			MessageBox.Show(this, "Vui long nhap mot gia tri so hop le cho Offset.", "Gia tri khong hop le", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			((UIElement)offsetTextBox).Focus();
			((TextBoxBase)offsetTextBox).SelectAll();
		}
	}

	private static bool DqsoTHujlf(string string_0, out double double_1)
	{
		return double.TryParse(string_0, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.CurrentCulture, out double_1);
	}


	internal static bool AgJ1VLhqWeY1tQvASTra()
	{
		return w6gb4LhqS5ILND1Kj233 == null;
	}
}

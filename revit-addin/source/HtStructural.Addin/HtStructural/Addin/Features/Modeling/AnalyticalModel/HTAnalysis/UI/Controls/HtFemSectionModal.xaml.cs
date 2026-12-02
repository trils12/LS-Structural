using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Controls;

public partial class HtFemSectionModal : UserControl, IComponentConnector
{
	public static readonly DependencyProperty CI1cb5frJFS;

	private bool A15cbuC4LKW;

	private static object hR3Aox6tdJxVht4b9tsA;

	public bool IsDialogHosted
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(CI1cb5frJFS);
		}
		set
		{
			((DependencyObject)this).SetValue(CI1cb5frJFS, (object)value);
		}
	}

	public HtFemSectionModal()
	{
		InitializeComponent();
	}

	private void m9Bcb8qY0ZA()
	{
		if (IsDialogHosted)
		{
			((UIElement)OverlayRoot).Visibility = Visibility.Visible;
			((Panel)OverlayRoot).Background = Brushes.Transparent;
			((FrameworkElement)ModalBox).HorizontalAlignment = HorizontalAlignment.Stretch;
			((FrameworkElement)ModalBox).VerticalAlignment = VerticalAlignment.Stretch;
			((FrameworkElement)ModalBox).Width = double.NaN;
			((FrameworkElement)ModalBox).MaxHeight = double.PositiveInfinity;
			((UIElement)ModalBox).Effect = null;
			((Border)ModalBox).BorderThickness = new Thickness(0.0);
			((Border)ModalBox).CornerRadius = new CornerRadius(0.0);
			((Border)ModalBox).Background = Brushes.Transparent;
			((Border)ModalBox).Padding = new Thickness(16.0, 12.0, 16.0, 6.0);
			((UIElement)BtnModalClose).Visibility = Visibility.Collapsed;
			((UIElement)ModalTitlePanel).Visibility = Visibility.Hidden;
			((UIElement)ModalFooterButtons).Visibility = Visibility.Collapsed;
		}
	}


	static HtFemSectionModal()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		CI1cb5frJFS = DependencyProperty.Register("IsDialogHosted", typeof(bool), typeof(HtFemSectionModal), new PropertyMetadata((object)false, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((HtFemSectionModal)(object)d).m9Bcb8qY0ZA();
		})));
	}

	internal static bool ktpV0d6tpnaBXGYO6Fgo()
	{
		return hR3Aox6tdJxVht4b9tsA == null;
	}
}

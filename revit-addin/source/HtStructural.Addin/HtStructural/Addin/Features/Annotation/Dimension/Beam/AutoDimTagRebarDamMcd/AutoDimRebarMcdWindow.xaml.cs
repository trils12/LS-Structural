using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

public partial class AutoDimRebarMcdWindow : BaseWindow, IComponentConnector
{

	private bool dVHUqelWSCE;

	internal static object SZRkRiwhdMqBbY3yS64D;

	public AutoDimRebarMcdWindow(AutoDimRebarMcdViewModel autoDimRebarMcdViewModel_0)
	{
		InitializeComponent();
		DataContext = autoDimRebarMcdViewModel_0;
		autoDimRebarMcdViewModel_0.CloseAction = () =>
		{
			Close();
		};
		autoDimRebarMcdViewModel_0.HideAction = () =>
		{
			Hide();
		};
		autoDimRebarMcdViewModel_0.ShowAction = () =>
		{
			Show();
			Activate();
		};
	}

	private void c8ZUqHpVpdf(object sender, RoutedEventArgs e)
	{
		MinWidth = 1180.0;
		Width = 1180.0;
		if (DetailToggle != null)
		{
			((ContentControl)DetailToggle).Content = "◀ Thu gọn cài đặt";
		}
	}

	private void j5CUqUY743R(object sender, RoutedEventArgs e)
	{
		MinWidth = 240.0;
		Width = 240.0;
		if (DetailToggle != null)
		{
			((ContentControl)DetailToggle).Content = "▶ Mở rộng cài đặt";
		}
	}


	[CompilerGenerated]
	private void z1wUqLCZPo3()
	{
		Close();
	}

	[CompilerGenerated]
	private void kCWUqCEMrBM()
	{
		Hide();
	}

	[CompilerGenerated]
	private void uqXUqiQJnPQ()
	{
		Show();
		Activate();
	}

	internal static bool AwdGZWwhp5m3wVg7VJ9k()
	{
		return SZRkRiwhdMqBbY3yS64D == null;
	}
}

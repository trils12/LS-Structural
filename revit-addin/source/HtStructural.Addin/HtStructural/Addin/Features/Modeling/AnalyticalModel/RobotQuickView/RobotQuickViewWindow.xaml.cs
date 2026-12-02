using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RobotQuickView;

public partial class RobotQuickViewWindow : BaseWindow, IComponentConnector
{
	private readonly RobotQuickViewViewModel mD0jdlMxa7B;

	private bool EpNjdMAXnHf;

	internal static object haPvUV61k8uoo0X0hD4F;

	public RobotQuickViewWindow(RobotQuickViewViewModel robotQuickViewViewModel_1)
	{
		InitializeComponent();
		mD0jdlMxa7B = robotQuickViewViewModel_1;
		DataContext = robotQuickViewViewModel_1;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			mD0jdlMxa7B.gFrjFh1I3Gr();
		};
	}

	protected override void OnClosed(EventArgs e)
	{
		RobotViewDisplayService.wWNjFlk0CuU();
		RobotComSession.coJjdnlWIZ7();
		base.OnClosed(e);
	}


	[CompilerGenerated]
	private void m5OjdeyQy81(object sender, RoutedEventArgs e)
	{
		mD0jdlMxa7B.gFrjFh1I3Gr();
	}

	internal static bool IhOwya61A3QVNfvJUoax()
	{
		return haPvUV61k8uoo0X0hD4F == null;
	}
}

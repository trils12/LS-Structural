using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Column.McdCot;

public partial class AutoDimRebarMcdColumnWindow : BaseWindow, IComponentConnector
{
	private bool aFnCrG9S4Im;

	private static object ihvVTNwkE7ZFGVKROnIZ;

	public AutoDimRebarMcdColumnWindow(AutoDimRebarMcdColumnViewModel autoDimRebarMcdColumnViewModel_0)
	{
		InitializeComponent();
		DataContext = autoDimRebarMcdColumnViewModel_0;
		autoDimRebarMcdColumnViewModel_0.CloseAction = () =>
		{
			Close();
		};
	}


	[CompilerGenerated]
	private void w1yCrBlIZQ3()
	{
		Close();
	}

	internal static bool J8c5QGwk4mBNEsI3yabq()
	{
		return ihvVTNwkE7ZFGVKROnIZ == null;
	}
}

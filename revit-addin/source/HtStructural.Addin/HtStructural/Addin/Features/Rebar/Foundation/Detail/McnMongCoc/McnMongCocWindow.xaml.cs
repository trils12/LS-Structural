using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongCoc;

public partial class McnMongCocWindow : BaseWindow, IComponentConnector
{
	private bool ocZiwtBWD5O;

	private static object bK9CtkQnYQ5T2X6QvGQF;

	public McnMongCocWindow(McnMongCocViewModel mcnMongCocViewModel_0)
	{
		InitializeComponent();
		DataContext = mcnMongCocViewModel_0;
		mcnMongCocViewModel_0.CloseAction = Close;
	}


	internal static bool M0EMCeQndEZk4UKPcAZf()
	{
		return bK9CtkQnYQ5T2X6QvGQF == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.Common;

public partial class DimSectionWindow : BaseWindow, IComponentConnector
{
	private bool vM0PebpZTw;

	private static object QQ95lRh8giL2DhoQ3VTX;

	public DimSectionWindow(DimSectionViewModel dimSectionViewModel_0)
	{
		InitializeComponent();
		DataContext = dimSectionViewModel_0;
		dimSectionViewModel_0.CloseAction = Close;
	}


	internal static bool DvTkZZh8aUfwRA68ttS2()
	{
		return QQ95lRh8giL2DhoQ3VTX == null;
	}
}

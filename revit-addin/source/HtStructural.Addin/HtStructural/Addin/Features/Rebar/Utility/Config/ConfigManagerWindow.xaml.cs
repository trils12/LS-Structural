using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Utility.Config;

public partial class ConfigManagerWindow : BaseWindow, IComponentConnector
{
	private readonly UIApplication tJKei67gMMA;

	private readonly ConfigManagerHandler oAIeirmDGm2;

	private readonly ExternalEvent sVWeiXmm4EZ;

	private ConfigManagerViewModel pAGei0U8Dgh;

	private bool Qvnei25drGA;

	internal static object tssNEsQMgveA9HB9dmHK;

	public ConfigManagerWindow(UIApplication uiapplication_1, ConfigManagerHandler configManagerHandler_1, ExternalEvent externalEvent_1)
	{
		InitializeComponent();
		tJKei67gMMA = uiapplication_1;
		oAIeirmDGm2 = configManagerHandler_1;
		sVWeiXmm4EZ = externalEvent_1;
		pAGei0U8Dgh = new ConfigManagerViewModel(uiapplication_1, configManagerHandler_1, externalEvent_1);
		DataContext = pAGei0U8Dgh;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			pAGei0U8Dgh.VtJeCdCMNls();
		};
	}


	[CompilerGenerated]
	private void lTUeiQJ8EJk(object sender, RoutedEventArgs e)
	{
		pAGei0U8Dgh.VtJeCdCMNls();
	}

	internal static bool Ng0WnEQMavyO8vvYqp5N()
	{
		return tssNEsQMgveA9HB9dmHK == null;
	}
}

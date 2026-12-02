using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportRobot;

public partial class ExportRobotWindow : BaseWindow, IComponentConnector
{
	private bool OGGm8ZtgHy0;

	internal static object q2wmL36Gm020S8MUCXF7;

	public ExportRobotWindow(UIDocument uidocument_0)
	{
		InitializeComponent();
		DataContext = new ExportRobotViewModel(uidocument_0)
		{
			CloseAction = () =>
			{
				Close();
			},
			HideAction = () =>
			{
				Hide();
			},
			ShowWindowAction = () =>
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					Show();
				}));
			}
		};
	}


	[CompilerGenerated]
	private void nytm8Nyn0xx()
	{
		Close();
	}

	[CompilerGenerated]
	private void m1Zm8cVXBbD()
	{
		Hide();
	}

	[CompilerGenerated]
	private void yHdm8TH6p4q()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			Show();
		}));
	}

	[CompilerGenerated]
	private void CN8m83NN6h7()
	{
		Show();
	}

	internal static bool KFWq6u6GjOkMhQEEplsw()
	{
		return q2wmL36Gm020S8MUCXF7 == null;
	}
}

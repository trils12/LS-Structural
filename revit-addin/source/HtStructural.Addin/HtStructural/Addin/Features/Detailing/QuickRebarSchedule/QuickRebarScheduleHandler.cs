using System;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

public class QuickRebarScheduleHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private QuickRebarScheduleWindow i44CctJ1CWD;

	private static object dsmgcOwKpfcfanACEjH6;

	public QuickRebarScheduleWindow Window
	{
		[CompilerGenerated]
		get
		{
			return i44CctJ1CWD;
		}
		[CompilerGenerated]
		set
		{
			i44CctJ1CWD = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (!(Window?.DataContext is QuickRebarScheduleViewModel quickRebarScheduleViewModel))
		{
			return;
		}
		try
		{
			if (quickRebarScheduleViewModel.CurrentAction != QuickRebarActionType.UpdateScheduleSize)
			{
				new RebarParameterSyncService(uiapplication_0, quickRebarScheduleViewModel).n2FCTp5XRw2();
				return;
			}
			new RebarParameterSyncService(uiapplication_0, quickRebarScheduleViewModel).qnUCTdsT7yj(bool_0: false);
			if (quickRebarScheduleViewModel.SelectedSchedule != null)
			{
				new RebarDetailScheduleCreator(uiapplication_0.ActiveUIDocument.Document, quickRebarScheduleViewModel).mPTC33TqdYk(quickRebarScheduleViewModel.SelectedSchedule.Schedule);
			}
		}
		finally
		{
			QuickRebarScheduleWindow window = Window;
			if (window != null)
			{
				((DispatcherObject)window).Dispatcher.Invoke((Action)(() =>
				{
					Window.Close();
				}));
			}
		}
	}

	public string GetName()
	{
		return "Quick Rebar Schedule Handler";
	}

	[CompilerGenerated]
	private void Ub1Ccpgimt3()
	{
		Window.Close();
	}

	internal static bool yicqMiwKt0k7Ve06AVkG()
	{
		return dsmgcOwKpfcfanACEjH6 == null;
	}
}

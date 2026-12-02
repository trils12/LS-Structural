using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;

public partial class ExportEtabsWindow : BaseWindow, IComponentConnector
{
	private bool teLjvRuViiT;

	internal static object C0kAIq6Iwaa4THqUqVFb;

	public ExportEtabsWindow(UIDocument uidocument_0)
	{
		InitializeComponent();
		ExportEtabsViewModel bA8mgxjDyegwqCDfV7eQ_ = new ExportEtabsViewModel(uidocument_0);
		vDwjvc9h1T8(bA8mgxjDyegwqCDfV7eQ_);
	}

	private void vDwjvc9h1T8(ExportEtabsViewModel exportEtabsViewModel_0)
	{
		exportEtabsViewModel_0.CloseAction = () =>
		{
			Close();
		};
		exportEtabsViewModel_0.HideAction = () =>
		{
			Hide();
		};
		exportEtabsViewModel_0.ShowWindowAction = () =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				Show();
			}));
		};
		DataContext = exportEtabsViewModel_0;
	}


	[CompilerGenerated]
	private void oakjvT7YaY8()
	{
		Close();
	}

	[CompilerGenerated]
	private void zhSjv3ZyniK()
	{
		Hide();
	}

	[CompilerGenerated]
	private void AsIjvZ95YXu()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			Show();
		}));
	}

	[CompilerGenerated]
	private void EaNjvPqXCjQ()
	{
		Show();
	}

	internal static bool mEv4Hh6IQaBOcSOkbBfO()
	{
		return C0kAIq6Iwaa4THqUqVFb == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public partial class Cad2dManager : BaseWindow, IComponentConnector
{
	private readonly Cad2dViewModel model;

	private readonly CadRevitBridge uELcfN6Xyfh;

	private bool Lo8cfcmrtl4;

	internal static object kpvfkCrsLdNmJKrMPIhy;

	public bool IsBusy => model.Busy;

	public Cad2dManager(Cad2dViewModel cad2dViewModel_0, CadRevitBridge cadRevitBridge_1)
	{
		InitializeComponent();
		model = cad2dViewModel_0;
		uELcfN6Xyfh = cadRevitBridge_1;
		DataContext = model;
		AddHandler(Validation.ErrorEvent, (EventHandler<ValidationErrorEventArgs>)((object? sender, ValidationErrorEventArgs e) =>
		{
			model.InputErrorCount = Math.Max(0, model.InputErrorCount + ((e.Action == ValidationErrorEventAction.Added) ? 1 : (-1)));
		}));
		uELcfN6Xyfh.SetWindowVisible = (bool bool_2) =>
		{
			if (bool_2)
			{
				Show();
			}
			else
			{
				Hide();
			}
		};
		Closing += C5scf9Si8bQ;
		Closed += (object? sender, EventArgs e) =>
		{
			uELcfN6Xyfh.Dispose();
		};
	}

	private void C5scf9Si8bQ(object sender, CancelEventArgs e)
	{
		if (model.Busy)
		{
			model.Cancel();
			e.Cancel = true;
		}
	}


	[CompilerGenerated]
	private void S8scfx8Yxxm(object? sender, ValidationErrorEventArgs e)
	{
		model.InputErrorCount = Math.Max(0, model.InputErrorCount + ((e.Action == ValidationErrorEventAction.Added) ? 1 : (-1)));
	}

	[CompilerGenerated]
	private void d0PcfmAk0Xq(bool bool_2)
	{
		if (bool_2)
		{
			Show();
		}
		else
		{
			Hide();
		}
	}

	[CompilerGenerated]
	private void WsicfjiP1wW(object? sender, EventArgs e)
	{
		uELcfN6Xyfh.Dispose();
	}

	internal static bool eODXFrrsCt8sivOeVDKR()
	{
		return kpvfkCrsLdNmJKrMPIhy == null;
	}
}

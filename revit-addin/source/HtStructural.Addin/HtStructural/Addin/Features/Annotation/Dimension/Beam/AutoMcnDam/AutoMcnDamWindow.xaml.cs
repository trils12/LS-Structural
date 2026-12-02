using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Annotation.Dimension.Beam;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoMcnDam;

public partial class AutoMcnDamWindow : BaseWindow, IComponentConnector
{
	private bool TFwU47U34I0;

	private static object J6jKZawQ32Pck8etm6OS;

	public AutoMcnDamWindow(AutoMcnDamViewModel autoMcnDamViewModel_0)
	{
		InitializeComponent();
		DataContext = autoMcnDamViewModel_0;
		autoMcnDamViewModel_0.CloseAction = Close;
	}

	private void YXNU41ceRAN(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			if (DataContext is AutoMcnDamViewModel autoMcnDamViewModel2 && sender is ComboBox { SelectedItem: string selectedItem })
			{
				autoMcnDamViewModel2.SelectedConfigName = selectedItem;
				if (autoMcnDamViewModel2.LoadSettingsCommand.CanExecute(null))
				{
					autoMcnDamViewModel2.LoadSettingsCommand.Execute(null);
				}
			}
		}
		catch
		{
		}
	}


	internal static bool CRdRwwwQZSJfKOn3CDZx()
	{
		return J6jKZawQ32Pck8etm6OS == null;
	}
}

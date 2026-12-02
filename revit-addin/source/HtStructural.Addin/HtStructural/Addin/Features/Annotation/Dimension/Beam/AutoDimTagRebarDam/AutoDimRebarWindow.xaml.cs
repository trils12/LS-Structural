using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDam;

public partial class AutoDimRebarWindow : BaseWindow, IComponentConnector
{
	private bool jp5Ukqtxkeo;

	private static object s9rjfFwQfJ8Pw38JhP1E;

	public AutoDimRebarWindow(AutoDimRebarViewModel autoDimRebarViewModel_0)
	{
		InitializeComponent();
		DataContext = autoDimRebarViewModel_0;
		autoDimRebarViewModel_0.CloseAction = Close;
	}

	private void uY2UkOmxFA9(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			if (DataContext is AutoDimRebarViewModel autoDimRebarViewModel && sender is ComboBox { SelectedItem: string selectedItem })
			{
				autoDimRebarViewModel.SelectedConfigName = selectedItem;
				if (autoDimRebarViewModel.LoadSettingsCommand.CanExecute(null))
				{
					autoDimRebarViewModel.LoadSettingsCommand.Execute(null);
				}
			}
		}
		catch
		{
		}
	}


	internal static bool l0PqT5wQIRf0MwwKihUy()
	{
		return s9rjfFwQfJ8Pw38JhP1E == null;
	}
}

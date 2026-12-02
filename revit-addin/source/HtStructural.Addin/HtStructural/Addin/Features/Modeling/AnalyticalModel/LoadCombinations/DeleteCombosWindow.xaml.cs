using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public partial class DeleteCombosWindow : BaseWindow, IDisposable, IComponentConnector, IStyleConnector
{
	private DeleteCombosViewModel uq2mF8S3qJ5;

	private bool l05mF5SaEYi;

	internal static object b9lhdd6QaghZ5ZSZeLQ4;

	public DeleteCombosWindow(Document document_0, DataSource dataSource_0 = DataSource.Revit)
	{
		InitializeComponent();
		uq2mF8S3qJ5 = new DeleteCombosViewModel(document_0, this, dataSource_0);
		DataContext = uq2mF8S3qJ5;
	}

	public void Dispose()
	{
		if (uq2mF8S3qJ5 != null)
		{
			uq2mF8S3qJ5 = null;
		}
		DataContext = null;
	}

	private void q9ymFWTxjyF(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: ExistingComboItem dataContext } checkBox) || !((MultiSelector)ComboDataGrid).SelectedItems.Contains(dataContext))
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		foreach (object selectedItem in ((MultiSelector)ComboDataGrid).SelectedItems)
		{
			if (selectedItem is ExistingComboItem existingComboItem2)
			{
				existingComboItem2.IsSelected = valueOrDefault;
			}
		}
	}


	internal static bool O9tUvd6QKHXULjBfiYZp()
	{
		return b9lhdd6QaghZ5ZSZeLQ4 == null;
	}
}

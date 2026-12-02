using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace HtStructural.Addin.Features.ViewSheet.DraftingExport;

public partial class ShopRebarScheduleManagerView : UserControl, IComponentConnector
{
	private bool wCvsPx7WCr3;

	private static object OTwF5MwiaTybWgbWh4H4;

	public ShopRebarScheduleManagerView()
	{
		InitializeComponent();
	}

	private void zrisPCe6FeM(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6 && sender is TextBox textBox)
		{
			textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			e.Handled = true;
		}
	}

	private void pRxsPiMujtr(object sender, MouseButtonEventArgs e)
	{
		He0sPlLlfms();
	}

	private void unlsPetl98Z(object sender, MouseButtonEventArgs e)
	{
		if (ScheduleDataGrid == null)
		{
			return;
		}
		object originalSource = e.OriginalSource;
		DependencyObject val = (DependencyObject)((originalSource is DependencyObject) ? originalSource : null);
		while (val != null && !(val is DataGridCell) && !(val is DataGridRow))
		{
			val = VisualTreeHelper.GetParent(val);
		}
		if (val is DataGridCell dataGridCell && dataGridCell.Column is DataGridCheckBoxColumn && !dataGridCell.IsReadOnly)
		{
			DataGridRow dataGridRow = oeQsPMrPb2l<DataGridRow>((DependencyObject)(object)dataGridCell);
			if (dataGridRow != null)
			{
				((Selector)ScheduleDataGrid).SelectedItem = dataGridRow.Item;
			}
			if (!dataGridCell.IsFocused)
			{
				dataGridCell.Focus();
			}
			if (!dataGridCell.IsEditing)
			{
				((DataGrid)ScheduleDataGrid).BeginEdit((RoutedEventArgs)e);
			}
			if (dataGridCell.IsEditing && dataGridCell.Content is CheckBox checkBox)
			{
				checkBox.IsChecked = checkBox.IsChecked != true;
				((DataGrid)ScheduleDataGrid).CommitEdit(DataGridEditingUnit.Cell, true);
				((DataGrid)ScheduleDataGrid).CommitEdit(DataGridEditingUnit.Row, true);
				e.Handled = true;
			}
		}
	}

	private void He0sPlLlfms()
	{
		try
		{
			if (Keyboard.FocusedElement is TextBox textBox)
			{
				textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			}
			if (ScheduleDataGrid != null)
			{
				((DataGrid)ScheduleDataGrid).CommitEdit(DataGridEditingUnit.Cell, true);
				((DataGrid)ScheduleDataGrid).CommitEdit(DataGridEditingUnit.Row, true);
			}
		}
		catch
		{
		}
	}

	private static T oeQsPMrPb2l<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		DependencyObject val = dependencyObject_0;
		while (val != null)
		{
			T val2 = (T)(object)((val is T) ? val : null);
			if (val2 == null)
			{
				val = VisualTreeHelper.GetParent(val);
				continue;
			}
			return val2;
		}
		return default;
	}

	internal static bool O40khgwiKm9ZFMKRF58n()
	{
		return OTwF5MwiaTybWgbWh4H4 == null;
	}
}

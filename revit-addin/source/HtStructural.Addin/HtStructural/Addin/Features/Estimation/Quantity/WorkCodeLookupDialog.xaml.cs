using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public partial class WorkCodeLookupDialog : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private DinhMucItem xalnNQWXENX;

	private readonly ObservableCollection<DinhMucItem> vKPnN66ZiQC = new ObservableCollection<DinhMucItem>();

	private readonly ObservableCollection<DinhMucItem> pRjnNrFCKnl = new ObservableCollection<DinhMucItem>();

	private bool vA6nNX2DQc3;

	private static object xNeVAXhKRelg1Ia2em2n;

	public DinhMucItem SelectedItem
	{
		[CompilerGenerated]
		get
		{
			return xalnNQWXENX;
		}
		[CompilerGenerated]
		private set
		{
			xalnNQWXENX = value;
		}
	}

	public WorkCodeLookupDialog()
	{
		InitializeComponent();
		foreach (DinhMucItem allItem in DinhMucDataService.Instance.AllItems)
		{
			vKPnN66ZiQC.Add(allItem);
			pRjnNrFCKnl.Add(allItem);
		}
		((ItemsControl)workCodeDataGrid).ItemsSource = pRjnNrFCKnl;
		((UIElement)searchTextBox).Focus();
	}

	private void mAqnNDR590x(object sender, TextChangedEventArgs e)
	{
		wVCnNv9QOeo();
	}

	private void Tv0nNb1rfnM(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if ((int)e.Key != 26 || pRjnNrFCKnl.Count <= 0)
		{
			if ((int)e.Key == 6 && pRjnNrFCKnl.Count > 0 && ((Selector)workCodeDataGrid).SelectedItem is DinhMucItem selectedItem)
			{
				SelectedItem = selectedItem;
				DialogResult = true;
			}
			return;
		}
		((UIElement)workCodeDataGrid).Focus();
		if (((Selector)workCodeDataGrid).SelectedIndex < 0)
		{
			((Selector)workCodeDataGrid).SelectedIndex = 0;
		}
		e.Handled = true;
	}

	private void wVCnNv9QOeo()
	{
		string text = ((TextBox)searchTextBox).Text;
		object obj;
		if (text == null)
		{
			obj = null;
		}
		else
		{
			obj = text.Trim().ToLower();
			if (obj != null)
			{
				goto IL_0020;
			}
		}
		obj = string.Empty;
		goto IL_0020;
		IL_0020:
		string URcTp85slR8 = (string)obj;
		pRjnNrFCKnl.Clear();
		if (!string.IsNullOrEmpty(URcTp85slR8))
		{
			foreach (DinhMucItem item in vKPnN66ZiQC.Where((DinhMucItem item) =>
			{
				string maHieu = item.MaHieu;
				return (maHieu != null && maHieu.ToLower().Contains(URcTp85slR8)) || (item.TenCongTac?.ToLower().Contains(URcTp85slR8) ?? false);
			}))
			{
				pRjnNrFCKnl.Add(item);
			}
		}
		else
		{
			foreach (DinhMucItem item2 in vKPnN66ZiQC)
			{
				pRjnNrFCKnl.Add(item2);
			}
		}
		if (pRjnNrFCKnl.Count > 0 && ((Selector)workCodeDataGrid).SelectedIndex < 0)
		{
			((Selector)workCodeDataGrid).SelectedIndex = 0;
		}
	}

	private void KZ8nNBajMO0(object sender, SelectionChangedEventArgs e)
	{
		((UIElement)okButton).IsEnabled = ((Selector)workCodeDataGrid).SelectedItem != null;
	}

	private void aQqnNGm7YAg(object sender, MouseButtonEventArgs e)
	{
		if (((Selector)workCodeDataGrid).SelectedItem is DinhMucItem selectedItem)
		{
			SelectedItem = selectedItem;
			DialogResult = true;
		}
	}

	private void SNXnNhudVar(object sender, RoutedEventArgs e)
	{
		if (((Selector)workCodeDataGrid).SelectedItem is DinhMucItem selectedItem)
		{
			SelectedItem = selectedItem;
			DialogResult = true;
		}
		else
		{
			MessageBox.Show(Strings.Common_Msg_PleaseSelectWorkCode, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void yKMnNwmSlTD(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}


	internal static bool Yb3FVUhKJJ42BZQWJVQV()
	{
		return xNeVAXhKRelg1Ia2em2n == null;
	}
}

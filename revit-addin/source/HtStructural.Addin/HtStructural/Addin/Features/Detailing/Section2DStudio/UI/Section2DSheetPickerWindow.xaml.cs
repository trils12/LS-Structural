using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.UI;

public partial class Section2DSheetPickerWindow : BaseWindow, IComponentConnector
{
	private readonly ObservableCollection<Section2DSheetItem> LhSC3EhFmMx;

	private readonly object i6bC34GHvBV;

	private int crlC3om46sA;

	[CompilerGenerated]
	private List<long> U8FC3kmy4DV = new List<long>();

	private bool ksHC3A91ZIf;

	internal static object G6GnV7wEX83MNyCflVVG;

	public List<long> SelectedSheetIdsInOrder
	{
		[CompilerGenerated]
		get
		{
			return U8FC3kmy4DV;
		}
		[CompilerGenerated]
		private set
		{
			U8FC3kmy4DV = value;
		}
	}

	public Section2DSheetPickerWindow(IEnumerable<Section2DSheetItem> ienumerable_0, IList<long> ilist_0, string string_0)
	{
		InitializeComponent();
		Title = "Chọn Sheet để chèn bản vẽ " + string_0;
		LhSC3EhFmMx = new ObservableCollection<Section2DSheetItem>(ienumerable_0 ?? Enumerable.Empty<Section2DSheetItem>());
		if (ilist_0 != null)
		{
			foreach (long V7fRHzFJ3rv in ilist_0)
			{
				Section2DSheetItem section2DSheetItem = LhSC3EhFmMx.FirstOrDefault((Section2DSheetItem x) => x.IdValue == V7fRHzFJ3rv);
				if (section2DSheetItem != null)
				{
					section2DSheetItem.IsChecked = true;
					section2DSheetItem.Order = ++crlC3om46sA;
				}
			}
		}
		foreach (Section2DSheetItem item in LhSC3EhFmMx)
		{
			item.PropertyChanged += SH7C3WjVohd;
		}
		i6bC34GHvBV = CollectionViewSource.GetDefaultView(LhSC3EhFmMx);
		((ICollectionView)i6bC34GHvBV).Filter = E8NC38sZ5Qd;
		((ItemsControl)SheetGrid).ItemsSource = (IEnumerable)i6bC34GHvBV;
		i7CC35j1CKr();
	}

	private void SH7C3WjVohd(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName != "IsChecked" || !(sender is Section2DSheetItem section2DSheetItem))
		{
			return;
		}
		if (section2DSheetItem.IsChecked && section2DSheetItem.Order == 0)
		{
			section2DSheetItem.Order = ++crlC3om46sA;
		}
		else if (!section2DSheetItem.IsChecked && section2DSheetItem.Order > 0)
		{
			int n3NRUnn8Nn3 = section2DSheetItem.Order;
			section2DSheetItem.Order = 0;
			foreach (Section2DSheetItem item in LhSC3EhFmMx.Where((Section2DSheetItem x) => x.Order > n3NRUnn8Nn3))
			{
				item.Order--;
			}
			crlC3om46sA = Enumerable.Count(LhSC3EhFmMx, (Section2DSheetItem x) => x.Order > 0);
		}
		i7CC35j1CKr();
	}

	private bool E8NC38sZ5Qd(object object_3)
	{
		if (object_3 is Section2DSheetItem section2DSheetItem)
		{
			string value = ((TextBox)SearchBox)?.Text?.Trim();
			if (string.IsNullOrEmpty(value))
			{
				return true;
			}
			if ((section2DSheetItem.SheetNumber ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) < 0)
			{
				return (section2DSheetItem.SheetName ?? "").IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}
		return false;
	}

	private void i7CC35j1CKr()
	{
		int num = Enumerable.Count(LhSC3EhFmMx, (Section2DSheetItem x) => x.IsChecked);
		CountText.Text = ((num > 0) ? $"Đã chọn {num} sheet" : "Chưa chọn sheet nào");
	}

	private void B9CC3uv9GvH(object sender, TextChangedEventArgs e)
	{
		object obj = i6bC34GHvBV;
		if (obj != null)
		{
			((ICollectionView)obj).Refresh();
		}
	}

	private void dddC31T196j(object sender, RoutedEventArgs e)
	{
		foreach (Section2DSheetItem item in ((IEnumerable)i6bC34GHvBV).Cast<Section2DSheetItem>().ToList())
		{
			item.IsChecked = true;
		}
	}

	private void KeLC37KyORQ(object sender, RoutedEventArgs e)
	{
		foreach (Section2DSheetItem item in LhSC3EhFmMx.ToList())
		{
			item.IsChecked = false;
		}
	}

	private void ierC3OC8b2M(object sender, RoutedEventArgs e)
	{
		cWfC3gRWS1v(-1);
	}

	private void hpUC3qCtCcV(object sender, RoutedEventArgs e)
	{
		cWfC3gRWS1v(1);
	}

	private void cWfC3gRWS1v(int int_1)
	{
		if (((Selector)SheetGrid).SelectedItem is Section2DSheetItem { Order: not 0 } section2DSheetItem)
		{
			int b12RHpSMwiP = section2DSheetItem.Order + int_1;
			Section2DSheetItem section2DSheetItem2 = LhSC3EhFmMx.FirstOrDefault((Section2DSheetItem x) => x.Order == b12RHpSMwiP);
			if (section2DSheetItem2 != null)
			{
				section2DSheetItem2.Order = section2DSheetItem.Order;
				section2DSheetItem.Order = b12RHpSMwiP;
			}
		}
	}

	private void uS1C3aUTHyd(object sender, RoutedEventArgs e)
	{
		SelectedSheetIdsInOrder = (from x in LhSC3EhFmMx
			where x.IsChecked && x.Order > 0
			orderby x.Order
			select x.IdValue).ToList();
		DialogResult = true;
		Close();
	}

	private void zBSC3KWkHJN(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool UEmmauwE0W9SeNmT3MSo()
	{
		return G6GnV7wEX83MNyCflVVG == null;
	}
}

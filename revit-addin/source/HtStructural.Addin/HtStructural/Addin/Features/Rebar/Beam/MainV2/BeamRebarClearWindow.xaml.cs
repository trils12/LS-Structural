using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public partial class BeamRebarClearWindow : BaseWindow, INotifyPropertyChanged, IComponentConnector
{
	private readonly Action<List<BeamGroupModelV2>> rBdsyg6OD2L;

	private string Yl2syayL7dm = "";

	private ICollectionView F0GsyKRiYgc;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamRebarClearGroupItem> FaKsyEaRZ8l = new ObservableCollection<BeamRebarClearGroupItem>();

	private bool Cgtsy4jGDlR;

	private static object CijxMcw9TbSJePWIkge9;

	public string SearchText
	{
		get
		{
			return Yl2syayL7dm;
		}
		set
		{
			Yl2syayL7dm = value;
			OnPropertyChanged("SearchText");
			F0GsyKRiYgc.Refresh();
		}
	}

	public ObservableCollection<BeamRebarClearGroupItem> Items
	{
		[CompilerGenerated]
		get
		{
			return FaKsyEaRZ8l;
		}
	}

	public ICollectionView BeamItemsView => F0GsyKRiYgc;

	public event PropertyChangedEventHandler PropertyChanged;

	public BeamRebarClearWindow(List<BeamGroupModelV2> list_0, Action<List<BeamGroupModelV2>> action_2)
	{
		InitializeComponent();
		rBdsyg6OD2L = action_2;
		foreach (BeamGroupModelV2 item in list_0)
		{
			Items.Add(new BeamRebarClearGroupItem(item));
		}
		F0GsyKRiYgc = CollectionViewSource.GetDefaultView(Items);
		F0GsyKRiYgc.Filter = rjNsyucBi7U;
		DataContext = this;
	}

	private bool rjNsyucBi7U(object object_2)
	{
		if (string.IsNullOrWhiteSpace(SearchText))
		{
			return true;
		}
		if (object_2 is BeamRebarClearGroupItem beamRebarClearGroupItem2)
		{
			return beamRebarClearGroupItem2.Name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	private void VC5sy1OcUEw(object sender, RoutedEventArgs e)
	{
		foreach (BeamRebarClearGroupItem item in Items)
		{
			if (rjNsyucBi7U(item))
			{
				item.IsSelected = true;
			}
		}
	}

	private void mdjsy7lIN54(object sender, RoutedEventArgs e)
	{
		foreach (BeamRebarClearGroupItem item in Items)
		{
			if (rjNsyucBi7U(item))
			{
				item.IsSelected = false;
			}
		}
	}

	private void PDYsyO4IKLw(object sender, RoutedEventArgs e)
	{
		List<BeamGroupModelV2> list = (from x in Items
			where x.IsSelected
			select x.Group).ToList();
		if (list.Count == 0)
		{
			MessageBox.Show("Vui long chon it nhat mot dam de xoa.", "Thong bao");
		}
		else if (MessageBox.Show($"Ban co chac chan muon xoa thong tin thep bo tri cua {list.Count} dam da chon?\n(Luu y: Chi giu lai cau hinh goi, nhip va dam phu, khong the hoan tac)", "Xac nhan xoa", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
		{
			rBdsyg6OD2L?.Invoke(list);
			DialogResult = true;
			Close();
		}
	}

	private void WbQsyqFMbjl(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	protected virtual void OnPropertyChanged(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}


	internal static bool BJ2AHww93ZVi3CsqpIWY()
	{
		return CijxMcw9TbSJePWIkge9 == null;
	}
}

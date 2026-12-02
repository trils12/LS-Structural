using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public partial class LiveLoadLookupWindow : BaseWindow, IComponentConnector
{
	private List<LiveLoadConfig> aeijT8lggMn;

	[CompilerGenerated]
	private LiveLoadConfig Bd3jT5xJofa;

	private bool qNbjTuKyRIv;

	internal static object hl4EUe62f7rDlUHFreck;

	public LiveLoadConfig SelectedLiveLoad
	{
		[CompilerGenerated]
		get
		{
			return Bd3jT5xJofa;
		}
		[CompilerGenerated]
		private set
		{
			Bd3jT5xJofa = value;
		}
	}

	public LiveLoadLookupWindow()
	{
		InitializeComponent();
		DataContext = this;
		aeijT8lggMn = LiveLoadConfig.AJvjNrVfdBw();
		((ItemsControl)GridLiveLoads).ItemsSource = aeijT8lggMn;
		lC8jT2DIFn0();
	}

	private void lC8jT2DIFn0()
	{
		try
		{
			List<string> collection = (from x in aeijT8lggMn
				select x.KhuVuc into x
				where !string.IsNullOrEmpty(x)
				select x).Distinct().ToList();
			List<string> list = new List<string> { "Tất cả" };
			list.AddRange(collection);
			((ItemsControl)CboKhuVucFilter).ItemsSource = list;
			((Selector)CboKhuVucFilter).SelectedIndex = 0;
		}
		catch
		{
			((ItemsControl)CboKhuVucFilter).ItemsSource = new List<string> { "Tất cả" };
			((Selector)CboKhuVucFilter).SelectedIndex = 0;
		}
	}

	private void pvrjTfdB3rf(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			string yHdBjdmM7Xt = ((Selector)CboKhuVucFilter).SelectedItem as string;
			if (string.IsNullOrEmpty(yHdBjdmM7Xt) || yHdBjdmM7Xt == "Tất cả")
			{
				((ItemsControl)GridLiveLoads).ItemsSource = aeijT8lggMn;
				return;
			}
			List<LiveLoadConfig> itemsSource = aeijT8lggMn.Where((LiveLoadConfig x) => x.KhuVuc == yHdBjdmM7Xt).ToList();
			((ItemsControl)GridLiveLoads).ItemsSource = itemsSource;
		}
		catch
		{
			((ItemsControl)GridLiveLoads).ItemsSource = aeijT8lggMn;
		}
	}

	private void QJUjTIQxSkH(object sender, RoutedEventArgs e)
	{
		LyEjTSTdVQW();
	}

	private void RfOjTyRe6F6(object sender, MouseButtonEventArgs e)
	{
		LyEjTSTdVQW();
	}

	private void LyEjTSTdVQW()
	{
		if (((Selector)GridLiveLoads).SelectedItem is LiveLoadConfig selectedLiveLoad)
		{
			SelectedLiveLoad = selectedLiveLoad;
			DialogResult = true;
			Close();
		}
		else
		{
			MessageBox.Show("Vui long chon mot loai hoat tai trong bang truoc.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void YFkjTWTPhUC(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool FakmG162Irh8FtM5k4au()
	{
		return hl4EUe62f7rDlUHFreck == null;
	}
}

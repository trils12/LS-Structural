using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.DesignPropertyChanger;

public partial class DesignPropertyChangerWindow : BaseWindow, IComponentConnector
{
	private bool K04mx6uGLF0;

	private static object gr5Vhm6JeFSNnsbrk7K5;

	public DesignPropertyChangerWindow(DesignPropertyChangerViewModel e2SRCKmMt832n1R20Bw4_0)
	{
		InitializeComponent();
		DataContext = e2SRCKmMt832n1R20Bw4_0;
		e2SRCKmMt832n1R20Bw4_0.CloseAction = () =>
		{
			Close();
		};
	}

	private void ePjmxBhkQcD(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void qItmxG4hmt0(object sender, RoutedEventArgs e)
	{
		if (DataContext is DesignPropertyChangerViewModel designPropertyChangerViewModel)
		{
			try
			{
				designPropertyChangerViewModel.inym9VOWHQ4();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Co loi khi lay danh sach: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void ebvmxhwCjgL(object sender, RoutedEventArgs e)
	{
		if (DataContext is DesignPropertyChangerViewModel designPropertyChangerViewModel)
		{
			try
			{
				designPropertyChangerViewModel.Xk6m9s9pgvV();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Co loi khi lay thong tin tu ETABS: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void QC1mxwyaluL(object sender, RoutedEventArgs e)
	{
		if (!(DataContext is DesignPropertyChangerViewModel designPropertyChangerViewModel))
		{
			return;
		}
		DataGrid dataGrid = null;
		switch (((Selector)MyTabControl).SelectedIndex)
		{
		case 1:
			dataGrid = BeamsGrid;
			break;
		case 3:
			dataGrid = SlabsGrid;
			break;
		case 0:
			dataGrid = ColumnsGrid;
			break;
		case 2:
			dataGrid = WallsGrid;
			break;
		}
		if (dataGrid != null)
		{
			List<DesignPropertyElementItem> list = new List<DesignPropertyElementItem>();
			if (dataGrid.SelectedItems == null || dataGrid.SelectedItems.Count <= 0)
			{
				if (dataGrid.ItemsSource is IEnumerable<DesignPropertyElementItem> collection)
				{
					list.AddRange(collection);
				}
			}
			else
			{
				foreach (object selectedItem in dataGrid.SelectedItems)
				{
					if (selectedItem is DesignPropertyElementItem item)
					{
						list.Add(item);
					}
				}
			}
			if (list.Count != 0)
			{
				List<string> list2 = new List<string>();
				foreach (DesignPropertyElementItem item2 in list)
				{
					list2.Add(item2.Id);
				}
				designPropertyChangerViewModel.cJgm9MC767u(list2);
			}
			else
			{
				MessageBox.Show("Khong co cau kien nao de ap dung.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show("Vui long chon tab cau kien (Cot/Dam/Vach/San) de thuc hien gan thuoc tinh.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}


	[CompilerGenerated]
	private void NENmxQn0nla()
	{
		Close();
	}

	internal static bool E6ahtS6JlpGvJZZdLPAD()
	{
		return gr5Vhm6JeFSNnsbrk7K5 == null;
	}
}

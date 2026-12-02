using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Parameter.ParameterManager;

public partial class ProjectParameterManagerWindow : BaseWindow, IComponentConnector
{
	private readonly ProjectParameterManagerViewModel R2MUBXw7sFT;

	private bool k3oUB044o1T;

	internal static object xfsHQ6wb5nSH7WrkTysq;

	public ProjectParameterManagerWindow(UIApplication uiapplication_0)
	{
		InitializeComponent();
		R2MUBXw7sFT = new ProjectParameterManagerViewModel(uiapplication_0);
		DataContext = R2MUBXw7sFT;
	}

	private void UIhUBcV74u4(object sender, RoutedEventArgs e)
	{
		MessageBoxResult messageBoxResult = MessageBox.Show("Ban co muon tu dong sao chep du lieu sang bien HT_ moi va xoa bien cu khong?\n\n• NO (Khuyen dung): Tao bien HT_ moi, chep 100% du lieu va GIU NGUYEN bien cu song song -> Bao ton 100% cac cong thuc Calculated Value trong Bang Thong Ke.\n• YES: Tao bien HT_ moi, chep du lieu va XOA bien cu.\n• CANCEL: Huy thao tac.", "Xac nhan Chuyen doi Tham so", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
		if (messageBoxResult != MessageBoxResult.Cancel)
		{
			bool bool_ = messageBoxResult == MessageBoxResult.Yes || messageBoxResult == MessageBoxResult.No;
			bool bool_2 = messageBoxResult == MessageBoxResult.Yes;
			R2MUBXw7sFT.eTBUvEIblly(bool_, bool_2);
		}
	}

	private void IsSUBTQ6F0r(object sender, RoutedEventArgs e)
	{
		SelectGroupWindow selectGroupWindow2 = new SelectGroupWindow();
		selectGroupWindow2.Owner = this;
		if (selectGroupWindow2.ShowDialog() == true)
		{
			R2MUBXw7sFT.QquUvgArow5(selectGroupWindow2.SelectedGroupTypeId);
		}
	}

	private void RuwUB3xJQQl(object sender, RoutedEventArgs e)
	{
		SelectCategoriesWindow ikZ006UB2cSaxahup6T1 = new SelectCategoriesWindow();
		ikZ006UB2cSaxahup6T1.Owner = this;
		if (ikZ006UB2cSaxahup6T1.ShowDialog() == true)
		{
			R2MUBXw7sFT.K3HUvqq39ka(ikZ006UB2cSaxahup6T1.SelectedCategories);
		}
	}

	private void LYoUBZWs11M(object sender, RoutedEventArgs e)
	{
		R2MUBXw7sFT.Ew9UvawjXXU();
	}

	private void U2eUBPtFXD8(object sender, RoutedEventArgs e)
	{
		if (((MultiSelector)dg_project_params).SelectedItems == null)
		{
			return;
		}
		foreach (object selectedItem in ((MultiSelector)dg_project_params).SelectedItems)
		{
			if (selectedItem is ProjectParameterItem projectParameterItem)
			{
				projectParameterItem.IsSelected = true;
			}
		}
	}

	private void ogDUBRpWh0R(object sender, RoutedEventArgs e)
	{
		foreach (ProjectParameterItem filteredProjectParameter in R2MUBXw7sFT.FilteredProjectParameters)
		{
			filteredProjectParameter.IsSelected = true;
		}
	}

	private void mEbUBJrjVFb(object sender, RoutedEventArgs e)
	{
		foreach (ProjectParameterItem filteredProjectParameter in R2MUBXw7sFT.FilteredProjectParameters)
		{
			filteredProjectParameter.IsSelected = false;
		}
	}

	private void H6UUBDWeyEY(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 18 || ((MultiSelector)dg_project_params).SelectedItems == null || ((MultiSelector)dg_project_params).SelectedItems.Count <= 0)
		{
			return;
		}
		List<ProjectParameterItem> list = ((MultiSelector)dg_project_params).SelectedItems.OfType<ProjectParameterItem>().ToList();
		bool isSelected = !list[0].IsSelected;
		foreach (ProjectParameterItem item in list)
		{
			item.IsSelected = isSelected;
		}
		e.Handled = true;
	}

	private void DmwUBbgZm63(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show("Hanh dong nay se xoa tat ca cac Project Parameters khong chua du lieu (0% su dung) khoi file Revit.\n\nBan co chac chan muon tiep tuc khong?", "Xac nhan Purge Unused Parameters", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
		{
			R2MUBXw7sFT.kVIUvFlfr0u();
		}
	}

	private void a7yUBvHu1Gl(object sender, RoutedEventArgs e)
	{
		R2MUBXw7sFT.XH9UvOh0uQv();
	}

	private void BNDUBB8FdvK(object sender, RoutedEventArgs e)
	{
		if (R2MUBXw7sFT.SelectedGroup == null)
		{
			return;
		}
		foreach (ProjectParameterItem definition in R2MUBXw7sFT.SelectedGroup.Definitions)
		{
			definition.IsSelected = true;
		}
	}

	private void LTgUBG4tIGi(object sender, RoutedEventArgs e)
	{
		if (R2MUBXw7sFT.SelectedGroup == null)
		{
			return;
		}
		foreach (ProjectParameterItem definition in R2MUBXw7sFT.SelectedGroup.Definitions)
		{
			definition.IsSelected = false;
		}
	}

	private void l7PUBhBG4Be(object sender, RoutedEventArgs e)
	{
		SelectCategoriesWindow ikZ006UB2cSaxahup6T1 = new SelectCategoriesWindow();
		ikZ006UB2cSaxahup6T1.Owner = this;
		if (ikZ006UB2cSaxahup6T1.ShowDialog() == true)
		{
			R2MUBXw7sFT.KGYUvuZVrTw(ikZ006UB2cSaxahup6T1.SelectedCategories);
		}
	}

	private void gYPUBwbHZrw(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Shared Parameter Files (*.txt)|*.txt|All Files (*.*)|*.*",
			Title = "Chon File Shared Parameter (.txt)"
		};
		if (openFileDialog.ShowDialog() == true)
		{
			R2MUBXw7sFT.SharedParamFilePath = openFileDialog.FileName;
			R2MUBXw7sFT.XSRUv81TeqQ();
		}
	}

	private void KGJUBQZEVUo(object sender, RoutedEventArgs e)
	{
		R2MUBXw7sFT.Xr8UvYLySqw();
	}

	private void jt6UB6OdxJl(object sender, RoutedEventArgs e)
	{
		if (MessageBox.Show("Hanh dong nay se tu dong tao va bind tat ca 19 tham so chuan HT_ con thieu vao du an.\n\nBan co muon tiep tuc khong?", "Xac nhan Auto-Fix", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			R2MUBXw7sFT.PwqUvdaYJdW();
		}
	}

	private void MSyUBr67gyr(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool AEvMuIwbuR95Nb5F1D0x()
	{
		return xfsHQ6wb5nSH7WrkTysq == null;
	}
}

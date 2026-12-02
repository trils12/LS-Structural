using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Management.FolderManager;

public partial class FolderManagerWindow : BaseWindow, IComponentConnector
{
	private bool CvHLNPD5SY6;

	private static object eZUYLpwInqCNdPsGLGHh;

	public FolderManagerWindow(UIApplication uiapplication_0)
	{
		InitializeComponent();
		FolderManagerViewModel q4tPRIPF8mE = new FolderManagerViewModel(uiapplication_0);
		DataContext = q4tPRIPF8mE;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			q4tPRIPF8mE.LMWLmBQRiDs();
		};
	}

	private void ttrLN3rxdkx(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (DataContext is FolderManagerViewModel folderManagerViewModel)
		{
			folderManagerViewModel.SelectedNode = e.NewValue as FolderTreeNode;
		}
	}

	private void h6OLNZPkBEp(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (DataContext is FolderManagerViewModel folderManagerViewModel)
		{
			folderManagerViewModel.SelectedRealNode = e.NewValue as RealFolderNode;
		}
	}


	internal static bool mOFsoDwIsDYUl8AmSO9C()
	{
		return eZUYLpwInqCNdPsGLGHh == null;
	}
}

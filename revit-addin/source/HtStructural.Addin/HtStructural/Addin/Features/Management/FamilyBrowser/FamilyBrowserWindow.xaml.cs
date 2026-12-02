using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Management.FamilyBrowser;

public partial class FamilyBrowserWindow : BaseWindow, IComponentConnector
{
	private readonly LoadFamilyHandler Qq1LBj7J3NM;

	private readonly ExternalEvent bCQLBNerpmX;

	private readonly GenerateThumbnailsHandler ii8LBcmK26k;

	private readonly ExternalEvent iNILBT6GURv;

	private bool DmcLB3ipoY9;

	internal static object kB8057wSX6dIdN8AcVC8;

	public FamilyBrowserWindow()
	{
		InitializeComponent();
		Qq1LBj7J3NM = new LoadFamilyHandler();
		bCQLBNerpmX = ExternalEvent.Create(Qq1LBj7J3NM);
		ii8LBcmK26k = new GenerateThumbnailsHandler();
		iNILBT6GURv = ExternalEvent.Create(ii8LBcmK26k);
		FamilyBrowserViewModel familyBrowserViewModel2 = new FamilyBrowserViewModel();
		familyBrowserViewModel2.RequestLoadFamily += xYcLBlKdPZM;
		DataContext = familyBrowserViewModel2;
	}

	private void xYcLBlKdPZM(object object_2, FamilyFileItem familyFileItem_0)
	{
		if (familyFileItem_0 != null && !string.IsNullOrEmpty(familyFileItem_0.FilePath))
		{
			Qq1LBj7J3NM.EC1LB2IHj0f(familyFileItem_0.FilePath);
			bCQLBNerpmX.Raise();
		}
	}

	private void BsSLBMFfDCs(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (DataContext is FamilyBrowserViewModel familyBrowserViewModel2 && e.NewValue is FamilyCategoryNode selectedCategory)
		{
			familyBrowserViewModel2.SelectedCategory = selectedCategory;
		}
	}

	private void Wr0LB9PKGhR(object sender, RoutedEventArgs e)
	{
		ii8LBcmK26k.wiGLBGd1SVo(() =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				if (DataContext is FamilyBrowserViewModel familyBrowserViewModel2)
				{
					familyBrowserViewModel2.RefreshCommand.Execute(null);
				}
				MessageBox.Show("Tạo thumbnail hoàn tất!\nBấm Refresh để xem kết quả.", "Generate Thumbnails", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}));
		});
		iNILBT6GURv.Raise();
	}


	[CompilerGenerated]
	private void n3fLBxUr74r()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			if (DataContext is FamilyBrowserViewModel familyBrowserViewModel2)
			{
				familyBrowserViewModel2.RefreshCommand.Execute(null);
			}
			MessageBox.Show("Tạo thumbnail hoàn tất!\nBấm Refresh để xem kết quả.", "Generate Thumbnails", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}));
	}

	[CompilerGenerated]
	private void s85LBmHLlN7()
	{
		if (DataContext is FamilyBrowserViewModel familyBrowserViewModel2)
		{
			familyBrowserViewModel2.RefreshCommand.Execute(null);
		}
		MessageBox.Show("Tạo thumbnail hoàn tất!\nBấm Refresh để xem kết quả.", "Generate Thumbnails", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	internal static bool erhqKLwS0NMvYSOFDMQm()
	{
		return kB8057wSX6dIdN8AcVC8 == null;
	}
}

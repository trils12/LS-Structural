using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.HtTank.Core;
using HtStructural.Addin.Features.Modeling.HtTank;
using HtStructural.Addin.Features.Modeling.HtTank.Services;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.HtTank.UI;

public partial class HtTankWorkspaceWindow : BaseWindow, IComponentConnector
{
	private readonly HtTankWorkspaceViewModel buFe2KpmwPR;

	private readonly HtTankHandler GPwe2ETrc0T;

	private readonly ExternalEvent yuHe24QU07d;

	private bool ague2o8nnWE;

	internal static object eDn9VCQcVLluZNddEvXJ;

	public HtTankWorkspaceWindow(UIApplication uiapplication_0)
	{
		InitializeComponent();
		buFe2KpmwPR = new HtTankWorkspaceViewModel();
		DataContext = buFe2KpmwPR;
		GPwe2ETrc0T = new HtTankHandler
		{
			OnDone = GPKe2OEh4d1
		};
		yuHe24QU07d = ExternalEvent.Create(GPwe2ETrc0T);
		buFe2KpmwPR.PropertyChanged += Owde22h7qxR;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			H9Re2fMspk7();
		};
	}

	private void Owde22h7qxR(object sender, PropertyChangedEventArgs e)
	{
		H9Re2fMspk7();
	}

	private void H9Re2fMspk7()
	{
		PlanViewport.Scene = buFe2KpmwPR.PlanScene;
		SectionViewport.Scene = buFe2KpmwPR.SectionScene;
		RebarPlanViewport.Scene = buFe2KpmwPR.RebarPlanScene;
		RebarSectionViewport.Scene = buFe2KpmwPR.RebarSectionScene;
		RoofPlanViewport.Scene = buFe2KpmwPR.RoofPlanScene;
		DetailViewport.Scene = buFe2KpmwPR.DetailScene;
		Preview3D.qOJe2FdFMLc(TankPartBuilder.BWaefYgqlen(buFe2KpmwPR.Context));
		StatusText.Text = "Ty le xem truoc 1:" + buFe2KpmwPR.PreviewScale.ToString("0") + " | " + buFe2KpmwPR.Model.Code;
	}

	private DrawingScenePreviewCanvas vOWe2Icpllp()
	{
		return (((Selector)MainTabs).SelectedItem as TabItem)?.Content as DrawingScenePreviewCanvas;
	}

	private void xJ8e2yF6xVF(object sender, SelectionChangedEventArgs e)
	{
		if (e.OriginalSource == MainTabs)
		{
			vOWe2Icpllp()?.X3CefcZ7cUc();
		}
	}

	private void nQwe2S66KaL(object sender, RoutedEventArgs e)
	{
		vOWe2Icpllp()?.X3CefcZ7cUc();
	}

	private void erQe2W6EsPS(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "HtTank (*.httank)|*.httank",
			Title = "Mo file be"
		};
		if (openFileDialog.ShowDialog(this) == true)
		{
			try
			{
				TankFileData tankFileData = TankFileStorage.Load(openFileDialog.FileName);
				buFe2KpmwPR.Wy8e2j374gg(tankFileData.Model, tankFileData.Rebar);
				StatusText.Text = "Da mo: " + openFileDialog.FileName;
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "Khong mo duoc file: " + ex.Message, "HtTank", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
	}

	private void ASXe28jAwWF(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "HtTank (*.httank)|*.httank",
			FileName = buFe2KpmwPR.Model.Code + ".httank",
			Title = "Luu file be"
		};
		if (saveFileDialog.ShowDialog(this) != true)
		{
			return;
		}
		try
		{
			TankFileStorage.Save(saveFileDialog.FileName, buFe2KpmwPR.Model, buFe2KpmwPR.Config);
			StatusText.Text = "Da luu: " + saveFileDialog.FileName;
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, "Khong luu duoc file: " + ex.Message, "HtTank", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void Gtie25OQQON(object sender, RoutedEventArgs e)
	{
		CI8e21lojgc(bool_2: false);
	}

	private void whBe2ufvw4V(object sender, RoutedEventArgs e)
	{
		CI8e21lojgc(bool_2: true);
	}

	private void CI8e21lojgc(bool bool_2)
	{
		try
		{
			GPwe2ETrc0T.Mode = HtTankAction.ExportDrafting;
			GPwe2ETrc0T.Code = buFe2KpmwPR.Model.Code;
			GPwe2ETrc0T.Name = buFe2KpmwPR.Model.Name;
			GPwe2ETrc0T.Pages = buFe2KpmwPR.IFce23kZQZ0();
			GPwe2ETrc0T.ViewsOnly = bool_2;
			StatusText.Text = "Dang xuat ban ve sang Revit...";
			yuHe24QU07d.Raise();
		}
		catch (Exception ex)
		{
			StatusText.Text = "Loi: " + ex.Message;
		}
	}

	private void ebMe27tyf0h(object sender, RoutedEventArgs e)
	{
		try
		{
			GPwe2ETrc0T.Mode = HtTankAction.BuildModel3D;
			GPwe2ETrc0T.ModelContext = buFe2KpmwPR.Context;
			StatusText.Text = "Chon diem dat be tren man hinh Revit...";
			yuHe24QU07d.Raise();
		}
		catch (Exception ex)
		{
			StatusText.Text = "Loi: " + ex.Message;
		}
	}

	private void GPKe2OEh4d1(string string_0)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			StatusText.Text = string_0;
		}), Array.Empty<object>());
	}

	private void B2Qe2qPchCe(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "AutoCAD DXF (*.dxf)|*.dxf",
			FileName = "HtTank_" + buFe2KpmwPR.Model.Code + ".dxf",
			Title = "Xuat ban ve DXF"
		};
		if (saveFileDialog.ShowDialog(this) != true)
		{
			return;
		}
		try
		{
			StatusText.Text = SceneDxfExporter.Export(saveFileDialog.FileName, buFe2KpmwPR.Model.Code, buFe2KpmwPR.Model.Name, buFe2KpmwPR.IFce23kZQZ0());
		}
		catch (Exception ex)
		{
			StatusText.Text = "Loi xuat DXF: " + ex.Message;
		}
	}

	private void N17e2gw5LSZ(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "CSV Excel (*.csv)|*.csv",
			FileName = "HtTank_" + buFe2KpmwPR.Model.Code + "_BangThep.csv",
			Title = "Xuat bang thep va khoi luong"
		};
		if (saveFileDialog.ShowDialog(this) != true)
		{
			return;
		}
		try
		{
			StatusText.Text = TankCsvExporter.Export(saveFileDialog.FileName, buFe2KpmwPR.Context);
		}
		catch (Exception ex)
		{
			StatusText.Text = "Loi xuat CSV: " + ex.Message;
		}
	}


	[CompilerGenerated]
	private void hLJe2aO3pmj(object sender, RoutedEventArgs e)
	{
		H9Re2fMspk7();
	}

	internal static bool Hp80sOQcnSR5IWuFbAub()
	{
		return eDn9VCQcVLluZNddEvXJ == null;
	}
}

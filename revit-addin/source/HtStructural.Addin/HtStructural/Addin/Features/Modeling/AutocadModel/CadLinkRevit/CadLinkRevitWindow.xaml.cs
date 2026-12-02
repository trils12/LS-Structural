using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;

public partial class CadLinkRevitWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private readonly CadLinkRevitViewModel SRhc0rfXepa;

	private readonly CadLinkRevitHandler s8lc0XwDCHO;

	private readonly ExternalEvent JrPc00GuuKd;

	private bool ojbc02rTZZq;

	private bool kXtc0fmBJg6;

	private static object kRhTMFrnuAkUbFZUevgY;

	public CadLinkRevitWindow(CadLinkRevitViewModel cadLinkRevitViewModel_1)
	{
		InitializeComponent();
		SRhc0rfXepa = cadLinkRevitViewModel_1;
		DataContext = SRhc0rfXepa;
		s8lc0XwDCHO = new CadLinkRevitHandler(this, SRhc0rfXepa);
		JrPc00GuuKd = ExternalEvent.Create(s8lc0XwDCHO);
	}

	public void iKRc094fM5L(Document document_0)
	{
		SRhc0rfXepa.Initialize(document_0);
		xeGc0QGfhiS("Da cap nhat danh sach tang tu du an Revit.");
	}

	private void iEfc0xQYT1U(object sender, RoutedEventArgs e)
	{
		try
		{
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.Description = "Chon thu muc luu tru file CAD";
			if (!string.IsNullOrWhiteSpace(SRhc0rfXepa.ExportDirectory) && Directory.Exists(SRhc0rfXepa.ExportDirectory))
			{
				folderBrowserDialog.SelectedPath = SRhc0rfXepa.ExportDirectory;
			}
			if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
			{
				SRhc0rfXepa.ExportDirectory = folderBrowserDialog.SelectedPath;
				SRhc0rfXepa.NCZcXYqSl0k();
				xeGc0QGfhiS("Da chon thu muc: " + SRhc0rfXepa.ExportDirectory);
			}
		}
		catch
		{
			System.Windows.MessageBox.Show("Vui long cau hinh duong dan bang tay vao o ben trai.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void ziPc0mtVoeJ(object sender, RoutedEventArgs e)
	{
		if (!ojbc02rTZZq)
		{
			xeGc0QGfhiS("Vui long pick mot diem moc (Giao truc) tren man hinh Revit...");
			s8lc0XwDCHO.Action = CadLinkRevitAction.PickRevitPoint;
			JrPc00GuuKd.Raise();
		}
	}

	private async void rcyc0jTqcmb(object sender, RoutedEventArgs e)
	{
		if (!ojbc02rTZZq)
		{
			CadLinkLevelItem selectedLevelItem = SRhc0rfXepa.SelectedLevelItem;
			if (selectedLevelItem == null)
			{
				xeGc0QGfhiS("Vui long chon mot dong tang tren bang truoc khi quet!");
			}
			else if (!string.IsNullOrWhiteSpace(SRhc0rfXepa.ExportDirectory))
			{
				await jCSc0NjkKU3(selectedLevelItem);
			}
			else
			{
				xeGc0QGfhiS("Loi: Vui long chon Thu Muc Luu truoc khi quet!");
			}
		}
	}

	private async Task jCSc0NjkKU3(CadLinkLevelItem cadLinkLevelItem_0)
	{
		ojbc02rTZZq = true;
		xeGc0QGfhiS("Dang dong sang AutoCAD de quet [" + cadLinkLevelItem_0.LevelName + "]...");
		await Task.Run(() =>
		{
			using AutoCadLinkConnector autoCadLinkConnector = new AutoCadLinkConnector();
			if (!autoCadLinkConnector.A0tcXQ19xSQ())
			{
				xeGc0QGfhiS("Loi: Khong the ket noi den AutoCAD. Vui long mo ban ve CAD truoc.");
				ojbc02rTZZq = false;
			}
			else
			{
				double[] w1sGzflmCgH = autoCadLinkConnector.tOBcX6tRlY2(SRhc0rfXepa.ExportDirectory, cadLinkLevelItem_0.CadFileName, cadLinkLevelItem_0.LevelName, SRhc0rfXepa.IsFlattenBlocksEnabled, SRhc0rfXepa.IsCleanGarbageEnabled);
				if (w1sGzflmCgH != null)
				{
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						cadLinkLevelItem_0.CadBasePoint = w1sGzflmCgH;
						cadLinkLevelItem_0.Status = ((!cadLinkLevelItem_0.IsLinked) ? CadLinkStatus.ReadyToLink : CadLinkStatus.Modified);
						cadLinkLevelItem_0.IsSelected = true;
						SRhc0rfXepa.IsCadReady = true;
						SRhc0rfXepa.cVicXdtM7nM();
						int num = SRhc0rfXepa.Levels.IndexOf(cadLinkLevelItem_0);
						if (num >= 0 && num < SRhc0rfXepa.Levels.Count - 1)
						{
							SRhc0rfXepa.SelectedLevelItem = SRhc0rfXepa.Levels[num + 1];
						}
						xeGc0QGfhiS("Hoan tat quet CAD cho [" + cadLinkLevelItem_0.LevelName + "]. San sang Link!");
					}));
				}
				else
				{
					xeGc0QGfhiS("Da huy quet CAD cho [" + cadLinkLevelItem_0.LevelName + "].");
				}
			}
		});
		ojbc02rTZZq = false;
	}

	private async void Tefc0cUEKiA(object sender, RoutedEventArgs e)
	{
		if (ojbc02rTZZq)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(SRhc0rfXepa.ExportDirectory))
		{
			ojbc02rTZZq = true;
			xeGc0QGfhiS("Che do quet lien tuc: Dang ket noi AutoCAD (Nhan ESC tren CAD de dung)...");
			await Task.Run(() =>
			{
				using AutoCadLinkConnector autoCadLinkConnector = new AutoCadLinkConnector();
				if (!autoCadLinkConnector.A0tcXQ19xSQ())
				{
					xeGc0QGfhiS("Loi: Khong the ket noi AutoCAD.");
					ojbc02rTZZq = false;
				}
				else
				{
					int num = 0;
					if (SRhc0rfXepa.SelectedLevelItem != null)
					{
						num = SRhc0rfXepa.Levels.IndexOf(SRhc0rfXepa.SelectedLevelItem);
						if (num < 0)
						{
							num = 0;
						}
					}
					int num2 = 0;
					for (int i = num; i < SRhc0rfXepa.Levels.Count; i++)
					{
						CadLinkLevelItem lhhGzBfn6M9 = SRhc0rfXepa.Levels[i];
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							SRhc0rfXepa.SelectedLevelItem = lhhGzBfn6M9;
							xeGc0QGfhiS("AutoCAD: Dang quet [" + lhhGzBfn6M9.LevelName + "]... (ESC de dung)");
						}));
						double[] eUGGzGgKP0K = autoCadLinkConnector.tOBcX6tRlY2(SRhc0rfXepa.ExportDirectory, lhhGzBfn6M9.CadFileName, lhhGzBfn6M9.LevelName, SRhc0rfXepa.IsFlattenBlocksEnabled, SRhc0rfXepa.IsCleanGarbageEnabled);
						if (eUGGzGgKP0K == null)
						{
							break;
						}
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							lhhGzBfn6M9.CadBasePoint = eUGGzGgKP0K;
							lhhGzBfn6M9.Status = ((!lhhGzBfn6M9.IsLinked) ? CadLinkStatus.ReadyToLink : CadLinkStatus.Modified);
							lhhGzBfn6M9.IsSelected = true;
							SRhc0rfXepa.IsCadReady = true;
							SRhc0rfXepa.cVicXdtM7nM();
						}));
						num2++;
					}
					xeGc0QGfhiS($"Hoan tat chuoi quet. Da quet {num2} ban ve CAD.");
				}
			});
			ojbc02rTZZq = false;
		}
		else
		{
			xeGc0QGfhiS("Loi: Vui long chon Thu Muc Luu truoc khi quet!");
		}
	}

	private void puPc0T7jxSm(object sender, RoutedEventArgs e)
	{
		if (!ojbc02rTZZq)
		{
			xeGc0QGfhiS("Dang thuc hien Reload cac ban ve CAD da chon...");
			s8lc0XwDCHO.Action = CadLinkRevitAction.ReloadLinks;
			JrPc00GuuKd.Raise();
		}
	}

	private void PSIc039MRmM(object sender, RoutedEventArgs e)
	{
		if (ojbc02rTZZq)
		{
			return;
		}
		CadLinkLevelItem selectedLevelItem = SRhc0rfXepa.SelectedLevelItem;
		if (selectedLevelItem == null)
		{
			xeGc0QGfhiS("Vui long chon tang can doi file CAD.");
			return;
		}
		using OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = "Chon file DWG moi cho [" + selectedLevelItem.LevelName + "]";
		openFileDialog.Filter = "AutoCAD Drawing (*.dwg)|*.dwg|All files (*.*)|*.*";
		if (!string.IsNullOrWhiteSpace(SRhc0rfXepa.ExportDirectory) && Directory.Exists(SRhc0rfXepa.ExportDirectory))
		{
			openFileDialog.InitialDirectory = SRhc0rfXepa.ExportDirectory;
		}
		if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			selectedLevelItem.CadFilePath = openFileDialog.FileName;
			selectedLevelItem.CadFileName = Path.GetFileName(openFileDialog.FileName);
			if (!selectedLevelItem.IsLinked)
			{
				selectedLevelItem.Status = CadLinkStatus.ReadyToLink;
				SRhc0rfXepa.cVicXdtM7nM();
				xeGc0QGfhiS("Da gan file moi cho [" + selectedLevelItem.LevelName + "]: " + selectedLevelItem.CadFileName);
			}
			else
			{
				s8lc0XwDCHO.TargetItem = selectedLevelItem;
				s8lc0XwDCHO.Action = CadLinkRevitAction.ChangeLinkPath;
				JrPc00GuuKd.Raise();
			}
		}
	}

	private void CPtc0ZiDob7(object sender, RoutedEventArgs e)
	{
		if (ojbc02rTZZq)
		{
			return;
		}
		List<CadLinkLevelItem> list = SRhc0rfXepa.Levels.Where((CadLinkLevelItem l) => l.IsSelected && l.IsLinked).ToList();
		if (list.Count != 0)
		{
			if (System.Windows.MessageBox.Show($"Ban co chac chan muon go lien ket CAD cua {list.Count} tang da chon khoi Revit khong?", "Xac nhan go link", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				s8lc0XwDCHO.Action = CadLinkRevitAction.Unlink;
				JrPc00GuuKd.Raise();
			}
		}
		else
		{
			xeGc0QGfhiS("Khong co tang nao da Link duoc chon de go.");
		}
	}

	private void LNwc0P3E9bi(object sender, RoutedEventArgs e)
	{
		if (!ojbc02rTZZq)
		{
			CadLinkLevelItem selectedLevelItem = SRhc0rfXepa.SelectedLevelItem;
			if (selectedLevelItem != null)
			{
				s8lc0XwDCHO.TargetItem = selectedLevelItem;
				s8lc0XwDCHO.Action = CadLinkRevitAction.OpenTargetView;
				JrPc00GuuKd.Raise();
			}
		}
	}

	private void ty9c0Rl5Mw1(object sender, RoutedEventArgs e)
	{
		if (!ojbc02rTZZq)
		{
			s8lc0XwDCHO.Action = CadLinkRevitAction.RefreshDocumentData;
			JrPc00GuuKd.Raise();
		}
	}

	private void C07c0JqoVEe(object sender, MouseButtonEventArgs e)
	{
		LNwc0P3E9bi(sender, e);
	}

	private async void BYuc0DlDXH6(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: CadLinkLevelItem dataContext })
		{
			SRhc0rfXepa.SelectedLevelItem = dataContext;
			if (!string.IsNullOrWhiteSpace(SRhc0rfXepa.ExportDirectory))
			{
				await jCSc0NjkKU3(dataContext);
			}
			else
			{
				xeGc0QGfhiS("Loi: Vui long chon Thu Muc Luu truoc khi quet!");
			}
		}
	}

	private void He6c0b7DEgL(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: CadLinkLevelItem dataContext })
		{
			SRhc0rfXepa.SelectedLevelItem = dataContext;
			dataContext.IsSelected = true;
			s8lc0XwDCHO.Action = CadLinkRevitAction.ReloadLinks;
			JrPc00GuuKd.Raise();
		}
	}

	private void gK5c0vUHdOl(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: CadLinkLevelItem dataContext })
		{
			SRhc0rfXepa.SelectedLevelItem = dataContext;
			s8lc0XwDCHO.TargetItem = dataContext;
			s8lc0XwDCHO.Action = CadLinkRevitAction.OpenTargetView;
			JrPc00GuuKd.Raise();
		}
	}

	private void BLGc0BRK2In(object sender, RoutedEventArgs e)
	{
		foreach (CadLinkLevelItem level in SRhc0rfXepa.Levels)
		{
			level.IsSelected = true;
		}
		SRhc0rfXepa.cVicXdtM7nM();
	}

	private void g1Gc0GVU8UH(object sender, RoutedEventArgs e)
	{
		foreach (CadLinkLevelItem level in SRhc0rfXepa.Levels)
		{
			level.IsSelected = false;
		}
		SRhc0rfXepa.cVicXdtM7nM();
	}

	private void Hoac0h7GXNS(object sender, RoutedEventArgs e)
	{
		if (!ojbc02rTZZq)
		{
			xeGc0QGfhiS("Dang thuc hien chèn file CAD vao cac Mat bang tuong ung...");
			s8lc0XwDCHO.Action = CadLinkRevitAction.ApplyLink;
			JrPc00GuuKd.Raise();
		}
	}

	private void pMbc0wdhbxL(object sender, RoutedEventArgs e)
	{
		SRhc0rfXepa.NCZcXYqSl0k();
		Close();
	}

	public void xeGc0QGfhiS(string string_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke<string>((Func<string>)(() => StatusText.Text = string_0));
	}


	[CompilerGenerated]
	private void GUic06Ax2mw()
	{
		using AutoCadLinkConnector autoCadLinkConnector = new AutoCadLinkConnector();
		if (!autoCadLinkConnector.A0tcXQ19xSQ())
		{
			xeGc0QGfhiS("Loi: Khong the ket noi AutoCAD.");
			ojbc02rTZZq = false;
			return;
		}
		int num = 0;
		if (SRhc0rfXepa.SelectedLevelItem != null)
		{
			num = SRhc0rfXepa.Levels.IndexOf(SRhc0rfXepa.SelectedLevelItem);
			if (num < 0)
			{
				num = 0;
			}
		}
		int num2 = 0;
		for (int i = num; i < SRhc0rfXepa.Levels.Count; i++)
		{
			CadLinkLevelItem lhhGzBfn6M9 = SRhc0rfXepa.Levels[i];
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				SRhc0rfXepa.SelectedLevelItem = lhhGzBfn6M9;
				xeGc0QGfhiS("AutoCAD: Dang quet [" + lhhGzBfn6M9.LevelName + "]... (ESC de dung)");
			}));
			double[] eUGGzGgKP0K = autoCadLinkConnector.tOBcX6tRlY2(SRhc0rfXepa.ExportDirectory, lhhGzBfn6M9.CadFileName, lhhGzBfn6M9.LevelName, SRhc0rfXepa.IsFlattenBlocksEnabled, SRhc0rfXepa.IsCleanGarbageEnabled);
			if (eUGGzGgKP0K == null)
			{
				break;
			}
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				lhhGzBfn6M9.CadBasePoint = eUGGzGgKP0K;
				lhhGzBfn6M9.Status = ((!lhhGzBfn6M9.IsLinked) ? CadLinkStatus.ReadyToLink : CadLinkStatus.Modified);
				lhhGzBfn6M9.IsSelected = true;
				SRhc0rfXepa.IsCadReady = true;
				SRhc0rfXepa.cVicXdtM7nM();
			}));
			num2++;
		}
		xeGc0QGfhiS($"Hoan tat chuoi quet. Da quet {num2} ban ve CAD.");
	}

	internal static bool esqa4Urn10arFbxAnNtn()
	{
		return kRhTMFrnuAkUbFZUevgY == null;
	}
}

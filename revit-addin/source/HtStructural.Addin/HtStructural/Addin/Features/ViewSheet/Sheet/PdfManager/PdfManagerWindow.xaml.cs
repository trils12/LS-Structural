using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.PdfManager;

using Parameter = Autodesk.Revit.DB.Parameter;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public partial class PdfManagerWindow : BaseWindow, IComponentConnector
{
	private readonly UIApplication YPJLiMQCYqK;

	private readonly Document itfLi9YDXkC;

	private readonly List<ViewSheet> r5tLix4htvs;

	private readonly ObservableCollection<PdfSheetTreeNode> i6XLimwkgfG = new ObservableCollection<PdfSheetTreeNode>();

	private readonly ObservableCollection<PdfSheetEntry> gyKLijYWmIe = new ObservableCollection<PdfSheetEntry>();

	private bool Mu3LiN8I33W;

	private readonly List<string> KeLLickGv8Q = new List<string>();

	private readonly Dictionary<ElementId, string> Fa7LiTMYBwK = new Dictionary<ElementId, string>();

	private bool cvGLi3oGiob;

	private static object UPmruyw0cEunTXSNUCnp;

	public PdfManagerWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		YPJLiMQCYqK = uiapplication_1;
		itfLi9YDXkC = uiapplication_1.ActiveUIDocument.Document;
		r5tLix4htvs = (from ViewSheet s in new FilteredElementCollector(itfLi9YDXkC).OfClass(typeof(ViewSheet))
			where !s.IsPlaceholder
			select s).OrderBy((ViewSheet s) => s.SheetNumber, StringComparer.OrdinalIgnoreCase).ToList();
		((System.Windows.Controls.TextBox)SearchBox).Text = "Tìm kiếm bản vẽ...";
		((System.Windows.Controls.Control)SearchBox).Foreground = Brushes.Gray;
		p8mLC8du28E();
		AkfLC21iGSk(r5tLix4htvs);
		((ItemsControl)SheetsTreeView).ItemsSource = i6XLimwkgfG;
		((ItemsControl)PdfMergeListView).ItemsSource = gyKLijYWmIe;
		PdfSheetTreeNode.BatchUpdateCompleted += new EventHandler(clRLCIHRwZ7);
		bTALC0bIjwi();
		X93LiL90lTa();
	}

	private void bTALC0bIjwi()
	{
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
			OutputFolderTextBox.Text = folderPath;
			string text = "HoSoBanVe";
			if (!string.IsNullOrEmpty(itfLi9YDXkC.Title))
			{
				text = itfLi9YDXkC.Title.Replace(".rvt", "");
			}
			OutputFileNameTextBox.Text = text + "_Gop.pdf";
		}
		catch
		{
			OutputFolderTextBox.Text = "C:\\";
			OutputFileNameTextBox.Text = "HoSoBanVe_Gop.pdf";
		}
	}

	private void AkfLC21iGSk(List<ViewSheet> list_2)
	{
		i6XLimwkgfG.Clear();
		Dictionary<string, List<ViewSheet>> dictionary = new Dictionary<string, List<ViewSheet>>();
		string key = "BẢN VẼ KIẾN TRÚC (A / KT)";
		string key2 = "BẢN VẼ KẾT CẤU (S / KC)";
		string key3 = "BẢN VẼ CƠ ĐIỆN (M / E / P)";
		string key4 = "BẢN VẼ KHÁC";
		dictionary.Add(key, new List<ViewSheet>());
		dictionary.Add(key2, new List<ViewSheet>());
		dictionary.Add(key3, new List<ViewSheet>());
		dictionary.Add(key4, new List<ViewSheet>());
		foreach (ViewSheet item in list_2)
		{
			string text = item.SheetNumber.ToUpper();
			if (text.StartsWith("A") || text.StartsWith("KT"))
			{
				dictionary[key].Add(item);
			}
			else if (text.StartsWith("S") || text.StartsWith("KC") || text.StartsWith("K"))
			{
				dictionary[key2].Add(item);
			}
			else if (text.StartsWith("M") || text.StartsWith("E") || text.StartsWith("P") || text.StartsWith("ME"))
			{
				dictionary[key3].Add(item);
			}
			else
			{
				dictionary[key4].Add(item);
			}
		}
		foreach (KeyValuePair<string, List<ViewSheet>> item2 in dictionary)
		{
			if (item2.Value.Count == 0)
			{
				continue;
			}
			PdfSheetTreeNode pdfSheetTreeNode = new PdfSheetTreeNode
			{
				Name = item2.Key,
				IsSheet = false
			};
			pdfSheetTreeNode.CheckedChanged += HIgLCfcsQX3;
			foreach (ViewSheet item3 in item2.Value)
			{
				PdfSheetTreeNode pdfSheetTreeNode2 = new PdfSheetTreeNode
				{
					Name = item3.Name,
					Number = item3.SheetNumber,
					SheetId = item3.Id,
					IsSheet = true,
					Parent = pdfSheetTreeNode
				};
				pdfSheetTreeNode2.CheckedChanged += HIgLCfcsQX3;
				pdfSheetTreeNode.Children.Add(pdfSheetTreeNode2);
			}
			i6XLimwkgfG.Add(pdfSheetTreeNode);
		}
	}

	private void HIgLCfcsQX3(object sender, EventArgs e)
	{
		if (Mu3LiN8I33W || PdfSheetTreeNode.IsBatchUpdating)
		{
			return;
		}
		PdfSheetTreeNode ly3PZEsIf7B = sender as PdfSheetTreeNode;
		if (ly3PZEsIf7B == null || !ly3PZEsIf7B.IsSheet)
		{
			return;
		}
		if (ly3PZEsIf7B.IsChecked == true)
		{
			if (!gyKLijYWmIe.Any((PdfSheetEntry x) => x.IsFromRevit && x.RevitSheetId == ly3PZEsIf7B.SheetId))
			{
				gyKLijYWmIe.Add(new PdfSheetEntry
				{
					SheetNumber = ly3PZEsIf7B.Number,
					SheetName = ly3PZEsIf7B.Name,
					BookmarkName = ly3PZEsIf7B.Number + " - " + ly3PZEsIf7B.Name,
					IsFromRevit = true,
					PageCount = 1,
					PaperSize = uibLC5dn9W9(ly3PZEsIf7B.SheetId),
					RevitSheetId = ly3PZEsIf7B.SheetId
				});
			}
		}
		else
		{
			PdfSheetEntry pdfSheetEntry = gyKLijYWmIe.FirstOrDefault((PdfSheetEntry x) => x.IsFromRevit && x.RevitSheetId == ly3PZEsIf7B.SheetId);
			if (pdfSheetEntry != null)
			{
				gyKLijYWmIe.Remove(pdfSheetEntry);
			}
		}
	}

	private void clRLCIHRwZ7(object sender, EventArgs e)
	{
		MpULCyJLlOL(() =>
		{
			XYSLCSkbGww();
		});
	}

	private void MpULCyJLlOL(Action action_1)
	{
		if (PdfMergeListView != null)
		{
			int selectedIndex = ((Selector)PdfMergeListView).SelectedIndex;
			((ItemsControl)PdfMergeListView).ItemsSource = null;
			try
			{
				action_1();
				return;
			}
			finally
			{
				((ItemsControl)PdfMergeListView).ItemsSource = gyKLijYWmIe;
				if (selectedIndex >= 0 && selectedIndex < gyKLijYWmIe.Count)
				{
					((Selector)PdfMergeListView).SelectedIndex = selectedIndex;
				}
			}
		}
		action_1();
	}

	private void XYSLCSkbGww()
	{
		List<PdfSheetTreeNode> list = (from c in i6XLimwkgfG.SelectMany((PdfSheetTreeNode r) => r.Children)
			where c.IsSheet && c.IsChecked == true
			select c).ToList();
		HashSet<ElementId> S7hPZomrokU = new HashSet<ElementId>(list.Select((PdfSheetTreeNode c) => c.SheetId));
		foreach (PdfSheetEntry item in gyKLijYWmIe.Where((PdfSheetEntry x) => x.IsFromRevit && x.RevitSheetId != null && !S7hPZomrokU.Contains(x.RevitSheetId)).ToList())
		{
			gyKLijYWmIe.Remove(item);
		}
		foreach (PdfSheetTreeNode RtiPZAvOEBt in list)
		{
			if (!gyKLijYWmIe.Any((PdfSheetEntry x) => x.IsFromRevit && x.RevitSheetId == RtiPZAvOEBt.SheetId))
			{
				gyKLijYWmIe.Add(new PdfSheetEntry
				{
					SheetNumber = RtiPZAvOEBt.Number,
					SheetName = RtiPZAvOEBt.Name,
					BookmarkName = RtiPZAvOEBt.Number + " - " + RtiPZAvOEBt.Name,
					IsFromRevit = true,
					PageCount = 1,
					PaperSize = uibLC5dn9W9(RtiPZAvOEBt.SheetId),
					RevitSheetId = RtiPZAvOEBt.SheetId
				});
			}
		}
	}

	private void gmtLCWhVZwd(ElementId elementId_0, bool bool_3)
	{
		Mu3LiN8I33W = true;
		try
		{
			foreach (PdfSheetTreeNode item in i6XLimwkgfG)
			{
				foreach (PdfSheetTreeNode child in item.Children)
				{
					if (child.SheetId == elementId_0)
					{
						child.TMMLiJL7BwG(bool_3);
						item.NDwLibTyE6a();
						return;
					}
				}
			}
		}
		finally
		{
			Mu3LiN8I33W = false;
		}
	}

	private void p8mLC8du28E()
	{
		try
		{
			foreach (FamilyInstance item in new FilteredElementCollector(itfLi9YDXkC).OfCategory(BuiltInCategory.OST_TitleBlocks).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>())
			{
				ElementId ownerViewId = item.OwnerViewId;
				if (!(ownerViewId == null) && !(ownerViewId == ElementId.InvalidElementId) && !Fa7LiTMYBwK.ContainsKey(ownerViewId))
				{
					Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.SHEET_WIDTH);
					Parameter parameter2 = ((Element)item).get_Parameter(BuiltInParameter.SHEET_HEIGHT);
					if (parameter == null || parameter2 == null || !parameter.HasValue || !parameter2.HasValue)
					{
						Fa7LiTMYBwK[ownerViewId] = item.Name;
						continue;
					}
					double num = parameter.AsDouble();
					double num2 = parameter2.AsDouble();
					double val = num * 304.8;
					double val2 = num2 * 304.8;
					double num3 = Math.Min(val, val2);
					double num4 = Math.Max(val, val2);
					string text = "Khong ro";
					if (!(Math.Abs(num3 - 841.0) >= 15.0) && Math.Abs(num4 - 1189.0) < 15.0)
					{
						text = "A0";
					}
					else if (!(Math.Abs(num3 - 594.0) >= 15.0) && Math.Abs(num4 - 841.0) < 15.0)
					{
						text = "A1";
					}
					else if (!(Math.Abs(num3 - 420.0) >= 15.0) && Math.Abs(num4 - 594.0) < 15.0)
					{
						text = "A2";
					}
					else if (!(Math.Abs(num3 - 297.0) >= 15.0) && Math.Abs(num4 - 420.0) < 15.0)
					{
						text = "A3";
					}
					else
					{
						text = ((!(Math.Abs(num3 - 210.0) >= 15.0) && Math.Abs(num4 - 297.0) < 15.0) ? "A4" : $"{Math.Round(num4)}x{Math.Round(num3)}");
					}
					Fa7LiTMYBwK[ownerViewId] = text;
				}
			}
		}
		catch
		{
		}
	}

	private string uibLC5dn9W9(ElementId elementId_0)
	{
		if (elementId_0 == null)
		{
			return "--";
		}
		if (!Fa7LiTMYBwK.TryGetValue(elementId_0, out var value))
		{
			return "--";
		}
		return value;
	}

	private void SmvLCugubw6(string string_0)
	{
		if (string.IsNullOrEmpty(string_0) || string_0 == "Tìm kiếm bản vẽ...")
		{
			AkfLC21iGSk(r5tLix4htvs);
		}
		else
		{
			List<ViewSheet> list_ = r5tLix4htvs.Where((ViewSheet s) => s.Name.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0 || s.SheetNumber.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
			AkfLC21iGSk(list_);
		}
		Mu3LiN8I33W = true;
		try
		{
			foreach (PdfSheetTreeNode item in i6XLimwkgfG)
			{
				foreach (PdfSheetTreeNode lD7PZpBECtf in item.Children)
				{
					bool value = gyKLijYWmIe.Any((PdfSheetEntry x) => x.IsFromRevit && x.RevitSheetId == lD7PZpBECtf.SheetId);
					lD7PZpBECtf.TMMLiJL7BwG(value);
				}
				item.NDwLibTyE6a();
			}
		}
		finally
		{
			Mu3LiN8I33W = false;
		}
	}

	private void PbyLC1jKCkP(object sender, TextChangedEventArgs e)
	{
		if (((System.Windows.Controls.TextBox)SearchBox).Text != "Tìm kiếm bản vẽ..." && ((System.Windows.Controls.Control)SearchBox).Foreground == Brushes.Black)
		{
			SmvLCugubw6(((System.Windows.Controls.TextBox)SearchBox).Text);
		}
	}

	private void fiBLC78JZOK(object sender, RoutedEventArgs e)
	{
		string string_ = ((((System.Windows.Controls.TextBox)SearchBox).Text == "Tìm kiếm bản vẽ...") ? "" : ((System.Windows.Controls.TextBox)SearchBox).Text);
		SmvLCugubw6(string_);
	}

	private void umULCOvjDdP(object sender, RoutedEventArgs e)
	{
		if (((System.Windows.Controls.TextBox)SearchBox).Text == "Tìm kiếm bản vẽ...")
		{
			((System.Windows.Controls.TextBox)SearchBox).Text = string.Empty;
			((System.Windows.Controls.Control)SearchBox).Foreground = Brushes.Black;
		}
	}

	private void b7CLCqB7DvV(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(((System.Windows.Controls.TextBox)SearchBox).Text))
		{
			((System.Windows.Controls.TextBox)SearchBox).Text = "Tìm kiếm bản vẽ...";
			((System.Windows.Controls.Control)SearchBox).Foreground = Brushes.Gray;
		}
	}

	private void ImXLCgHy5oV(object sender, RoutedEventArgs e)
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
		{
			Filter = "Tệp PDF (*.pdf)|*.pdf",
			Multiselect = true,
			Title = "Chọn tệp PDF bên ngoài"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		string[] fileNames = openFileDialog.FileNames;
		foreach (string text in fileNames)
		{
			int num = PdfMergeHelper.hylLCJs4LGV(text);
			if (num == 0)
			{
				System.Windows.MessageBox.Show("Tệp PDF không hợp lệ hoặc không đọc được số trang: " + Path.GetFileName(text), "Lỗi đọc file", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				continue;
			}
			gyKLijYWmIe.Add(new PdfSheetEntry
			{
				SheetNumber = string.Empty,
				SheetName = string.Empty,
				BookmarkName = Path.GetFileNameWithoutExtension(text),
				FilePath = text,
				IsFromRevit = false,
				PageCount = num,
				PaperSize = "Ngoai",
				RevitSheetId = null
			});
		}
	}

	private void WC0LCas9jSo(object sender, RoutedEventArgs e)
	{
		if (((Selector)PdfMergeListView).SelectedItem is PdfSheetEntry pdfSheetEntry)
		{
			gyKLijYWmIe.Remove(pdfSheetEntry);
			if (pdfSheetEntry.IsFromRevit && pdfSheetEntry.RevitSheetId != null)
			{
				gmtLCWhVZwd(pdfSheetEntry.RevitSheetId, bool_3: false);
			}
		}
	}

	private void Lr6LCKp1ERX(object sender, RoutedEventArgs e)
	{
		int selectedIndex = ((Selector)PdfMergeListView).SelectedIndex;
		if (selectedIndex > 0 && ((Selector)PdfMergeListView).SelectedItem is PdfSheetEntry)
		{
			gyKLijYWmIe.Move(selectedIndex, selectedIndex - 1);
			((Selector)PdfMergeListView).SelectedIndex = selectedIndex - 1;
		}
	}

	private void hBXLCEIwWQn(object sender, RoutedEventArgs e)
	{
		int selectedIndex = ((Selector)PdfMergeListView).SelectedIndex;
		if (selectedIndex >= 0 && selectedIndex < gyKLijYWmIe.Count - 1 && ((Selector)PdfMergeListView).SelectedItem is PdfSheetEntry)
		{
			gyKLijYWmIe.Move(selectedIndex, selectedIndex + 1);
			((Selector)PdfMergeListView).SelectedIndex = selectedIndex + 1;
		}
	}

	private void YweLC4LKGBt(object sender, RoutedEventArgs e)
	{
		MpULCyJLlOL(() =>
		{
			Mu3LiN8I33W = true;
			try
			{
				foreach (PdfSheetTreeNode item in i6XLimwkgfG)
				{
					item.IsChecked = true;
					foreach (PdfSheetTreeNode kAcPZzs3agW in item.Children)
					{
						kAcPZzs3agW.IsChecked = true;
						if (!gyKLijYWmIe.Any((PdfSheetEntry x) => x.IsFromRevit && x.RevitSheetId == kAcPZzs3agW.SheetId))
						{
							gyKLijYWmIe.Add(new PdfSheetEntry
							{
								SheetNumber = kAcPZzs3agW.Number,
								SheetName = kAcPZzs3agW.Name,
								BookmarkName = kAcPZzs3agW.Number + " - " + kAcPZzs3agW.Name,
								IsFromRevit = true,
								PageCount = 1,
								PaperSize = uibLC5dn9W9(kAcPZzs3agW.SheetId),
								RevitSheetId = kAcPZzs3agW.SheetId
							});
						}
					}
				}
			}
			finally
			{
				Mu3LiN8I33W = false;
			}
		});
	}

	private void nyTLCoiWUQS(object sender, RoutedEventArgs e)
	{
		MpULCyJLlOL(() =>
		{
			Mu3LiN8I33W = true;
			try
			{
				foreach (PdfSheetTreeNode item in i6XLimwkgfG)
				{
					item.IsChecked = false;
					foreach (PdfSheetTreeNode child in item.Children)
					{
						child.IsChecked = false;
					}
				}
				foreach (PdfSheetEntry item2 in gyKLijYWmIe.Where((PdfSheetEntry x) => x.IsFromRevit).ToList())
				{
					gyKLijYWmIe.Remove(item2);
				}
			}
			finally
			{
				Mu3LiN8I33W = false;
			}
		});
	}

	private void xL5LCkvf5I4(object sender, RoutedEventArgs e)
	{
		HashSet<ElementId> jGkPPsehTWT = new HashSet<ElementId>();
		foreach (UIView openUIView in YPJLiMQCYqK.ActiveUIDocument.GetOpenUIViews())
		{
			if (itfLi9YDXkC.GetElement(openUIView.ViewId) as Autodesk.Revit.DB.View is ViewSheet viewSheet)
			{
				jGkPPsehTWT.Add(viewSheet.Id);
			}
		}
		if (jGkPPsehTWT.Count != 0)
		{
			MpULCyJLlOL(() =>
			{
				Mu3LiN8I33W = true;
				try
				{
					foreach (PdfSheetTreeNode item in i6XLimwkgfG)
					{
						foreach (PdfSheetTreeNode I5jPPUqE8Dn in item.Children)
						{
							if (jGkPPsehTWT.Contains(I5jPPUqE8Dn.SheetId))
							{
								I5jPPUqE8Dn.IsChecked = true;
								if (!gyKLijYWmIe.Any((PdfSheetEntry x) => x.IsFromRevit && x.RevitSheetId == I5jPPUqE8Dn.SheetId))
								{
									gyKLijYWmIe.Add(new PdfSheetEntry
									{
										SheetNumber = I5jPPUqE8Dn.Number,
										SheetName = I5jPPUqE8Dn.Name,
										BookmarkName = I5jPPUqE8Dn.Number + " - " + I5jPPUqE8Dn.Name,
										IsFromRevit = true,
										PageCount = 1,
										PaperSize = uibLC5dn9W9(I5jPPUqE8Dn.SheetId),
										RevitSheetId = I5jPPUqE8Dn.SheetId
									});
								}
							}
						}
						item.NDwLibTyE6a();
					}
				}
				finally
				{
					Mu3LiN8I33W = false;
				}
			});
		}
		else
		{
			System.Windows.MessageBox.Show("Không tìm thấy bản vẽ (Sheet) nào đang mở trực tiếp trên màn hình Revit.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void N8GLCA4eOyT(object sender, SelectionChangedEventArgs e)
	{
	}

	private void H3oLCFUNwjM(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
	}

	private void jogLCYJKYBb(object sender, RoutedEventArgs e)
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
		{
			Description = "Chọn thư mục lưu file PDF kết quả",
			SelectedPath = OutputFolderTextBox.Text
		};
		if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			OutputFolderTextBox.Text = folderBrowserDialog.SelectedPath;
		}
	}

	private void D59LCdHc1N7(object sender, RoutedEventArgs e)
	{
		List<PdfSheetEntry> list = gyKLijYWmIe.Where((PdfSheetEntry x) => x.IsFromRevit).ToList();
		if (list.Count != 0)
		{
			string text = OutputFolderTextBox.Text;
			if (string.IsNullOrEmpty(text) || !Directory.Exists(text))
			{
				System.Windows.MessageBox.Show("Thư mục lưu không tồn tại hoặc không hợp lệ. Vui lòng kiểm tra lại.", "Lỗi thư mục", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			List<ViewSheet> list2 = new List<ViewSheet>();
			foreach (PdfSheetEntry item2 in list)
			{
				if (!(item2.RevitSheetId == null) && itfLi9YDXkC.GetElement(item2.RevitSheetId) is ViewSheet item)
				{
					list2.Add(item);
				}
			}
			if (list2.Count == 0)
			{
				return;
			}
			SelectionPromptBanner.Show("XUAT PDF", "Dang xuat ban ve tu Revit. Vui long cho...", "Vui long cho...");
			try
			{
				PDFExportQualityType pdfexportQualityType_ = P4LLCtIRqop();
				ExportPaperFormat exportPaperFormat_ = UyxLCzBCkls();
				PageOrientationType pageOrientationType_ = a8xLiVOfpEu();
				ColorDepthType colorDepthType_ = h9MLinZufSY();
				Dictionary<ElementId, string> dictionary = PdfExportSupport.yg7LCvDhLsG(itfLi9YDXkC, list2, text, pdfexportQualityType_, exportPaperFormat_, pageOrientationType_, colorDepthType_, out var string_);
				if (dictionary.Count < list2.Count)
				{
					string text2 = ((!string.IsNullOrEmpty(string_)) ? string_ : "Không thể xuất hoặc ánh xạ đầy đủ các bản vẽ Revit.");
					System.Windows.MessageBox.Show("Lỗi trong quá trình xuất bản vẽ Revit sang PDF:\n" + text2, "Lỗi Revit API", MessageBoxButton.OK, MessageBoxImage.Hand);
					if (dictionary.Count == 0)
					{
						return;
					}
				}
				foreach (PdfSheetEntry item3 in list)
				{
					if (item3.RevitSheetId != null && dictionary.TryGetValue(item3.RevitSheetId, out var value))
					{
						item3.FilePath = value;
						int num = PdfMergeHelper.hylLCJs4LGV(value);
						if (num > 0)
						{
							item3.PageCount = num;
						}
					}
				}
				((ItemsControl)PdfMergeListView).Items.Refresh();
				System.Windows.MessageBox.Show($"Đã xuất {dictionary.Count} bản vẽ Revit sang tệp PDF riêng lẻ thành công!", "Xuất PDF Hoàn Tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Có lỗi xảy ra khi xuất PDF: " + ex.Message, "Lỗi hệ thống", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}
		System.Windows.MessageBox.Show("Không có bản vẽ Revit nào trong danh sách gộp để xuất.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void wK2LCp7NDmn(object sender, RoutedEventArgs e)
	{
		if (gyKLijYWmIe.Count == 0)
		{
			System.Windows.MessageBox.Show("Danh sách gộp đang trống. Vui lòng chọn bản vẽ trong Revit hoặc thêm file PDF ngoài.", "Lỗi dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		if (gyKLijYWmIe.Where((PdfSheetEntry x) =>
		{
			if (!x.IsFromRevit)
			{
				return false;
			}
			return string.IsNullOrEmpty(x.FilePath) || !File.Exists(x.FilePath);
		}).ToList().Count > 0)
		{
			MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Có một số bản vẽ Revit chưa được xuất sang PDF. Bạn có muốn tự động xuất chúng ngay bây giờ trước khi gộp không?", "Cảnh báo", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
			if (messageBoxResult != MessageBoxResult.Yes)
			{
				if (messageBoxResult != MessageBoxResult.No)
				{
					return;
				}
			}
			else
			{
				D59LCdHc1N7(sender, e);
				if (gyKLijYWmIe.Where((PdfSheetEntry x) =>
				{
					if (!x.IsFromRevit)
					{
						return false;
					}
					return string.IsNullOrEmpty(x.FilePath) || !File.Exists(x.FilePath);
				}).ToList().Count > 0)
				{
					System.Windows.MessageBox.Show("Quá trình tự động xuất PDF gặp lỗi hoặc bị hủy bỏ. Không thể gộp file.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
			}
		}
		string text = OutputFolderTextBox.Text;
		if (string.IsNullOrEmpty(text) || !Directory.Exists(text))
		{
			System.Windows.MessageBox.Show("Thư mục lưu không tồn tại hoặc không hợp lệ. Vui lòng kiểm tra lại.", "Lỗi thư mục", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		string text2 = OutputFileNameTextBox.Text;
		if (!string.IsNullOrEmpty(text2) && text2.IndexOfAny(Path.GetInvalidFileNameChars()) < 0)
		{
			if (!text2.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
			{
				text2 += ".pdf";
			}
			string text3 = Path.Combine(text, text2);
			SelectionPromptBanner.Show("GOP PDF", "Dang gop file PDF. Vui long cho...", "Vui long cho...");
			try
			{
				if (PdfMergeHelper.N15LCR3t2dP(gyKLijYWmIe.ToList(), text3, ((System.Windows.Controls.Primitives.ToggleButton)CreateBookmarksCheckBox).IsChecked == true, out var string_))
				{
					SelectionPromptBanner.kgo9bEPQU1();
					System.Windows.MessageBox.Show("Đã hoàn thành gộp tài liệu PDF thành công!\nTệp đã lưu tại: " + text3, "Hoàn tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					if (((System.Windows.Controls.Primitives.ToggleButton)OpenPdfAfterCheckBox).IsChecked == true && File.Exists(text3))
					{
						try
						{
							Process.Start(text3);
						}
						catch (Exception)
						{
						}
					}
					DialogResult = true;
					Close();
				}
				else
				{
					SelectionPromptBanner.kgo9bEPQU1();
					System.Windows.MessageBox.Show("Lỗi trong quá trình gộp tệp PDF:\n" + string_, "Lỗi xử lý PDF", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				return;
			}
			catch (Exception ex2)
			{
				SelectionPromptBanner.kgo9bEPQU1();
				System.Windows.MessageBox.Show("Có lỗi đột ngột xảy ra: " + ex2.Message, "Lỗi hệ thống", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}
		System.Windows.MessageBox.Show("Tên tệp lưu chứa ký tự không hợp lệ hoặc trống.", "Lỗi tên file", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private PDFExportQualityType P4LLCtIRqop()
	{
		if (QualityComboBox != null)
		{
			return ((Selector)QualityComboBox).SelectedIndex switch
			{
				4 => PDFExportQualityType.DPI1200, 
				0 => PDFExportQualityType.DPI72, 
				1 => PDFExportQualityType.DPI144, 
				2 => PDFExportQualityType.DPI300, 
				3 => PDFExportQualityType.DPI600, 
				_ => PDFExportQualityType.DPI300, 
			};
		}
		return PDFExportQualityType.DPI300;
	}

	private ExportPaperFormat UyxLCzBCkls()
	{
		if (PaperFormatComboBox == null)
		{
			return ExportPaperFormat.Default;
		}
		return ((Selector)PaperFormatComboBox).SelectedIndex switch
		{
			0 => ExportPaperFormat.Default, 
			1 => ExportPaperFormat.ISO_A0, 
			2 => ExportPaperFormat.ISO_A1, 
			3 => ExportPaperFormat.ISO_A2, 
			4 => ExportPaperFormat.ISO_A3, 
			5 => ExportPaperFormat.ISO_A4, 
			_ => ExportPaperFormat.Default, 
		};
	}

	private PageOrientationType a8xLiVOfpEu()
	{
		if (OrientationComboBox != null)
		{
			return ((Selector)OrientationComboBox).SelectedIndex switch
			{
				0 => PageOrientationType.Landscape, 
				1 => PageOrientationType.Portrait, 
				_ => PageOrientationType.Landscape, 
			};
		}
		return PageOrientationType.Landscape;
	}

	private ColorDepthType h9MLinZufSY()
	{
		if (ColorDepthComboBox != null)
		{
			return ((Selector)ColorDepthComboBox).SelectedIndex switch
			{
				2 => ColorDepthType.GrayScale, 
				0 => ColorDepthType.Color, 
				1 => ColorDepthType.BlackLine, 
				_ => ColorDepthType.Color, 
			};
		}
		return ColorDepthType.Color;
	}

	private void ac2LisyBY64(object sender, SelectionChangedEventArgs e)
	{
		if (OrientationComboBox != null)
		{
			((UIElement)OrientationComboBox).IsEnabled = ((Selector)PaperFormatComboBox).SelectedIndex != 0;
		}
	}

	private void pJHLiHTTTVe(object sender, SelectionChangedEventArgs e)
	{
	}

	protected override void OnClosed(EventArgs e)
	{
		PdfSheetTreeNode.BatchUpdateCompleted -= new EventHandler(clRLCIHRwZ7);
		BvsLiCw0tC0();
		base.OnClosed(e);
		foreach (string item in KeLLickGv8Q)
		{
			try
			{
				if (Directory.Exists(item))
				{
					Directory.Delete(item, recursive: true);
				}
			}
			catch
			{
			}
		}
	}

	private string UnGLiUE7uxQ()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "PdfManagerSettings.json");
	}

	private void X93LiL90lTa()
	{
		try
		{
			string path = UnGLiUE7uxQ();
			if (!File.Exists(path))
			{
				return;
			}
			PdfManagerSettings pdfManagerSettings = JsonConvert.DeserializeObject<PdfManagerSettings>(File.ReadAllText(path));
			if (pdfManagerSettings != null)
			{
				if (!string.IsNullOrEmpty(pdfManagerSettings.OutputFolder) && Directory.Exists(pdfManagerSettings.OutputFolder))
				{
					OutputFolderTextBox.Text = pdfManagerSettings.OutputFolder;
				}
				if (!string.IsNullOrEmpty(pdfManagerSettings.OutputFileName))
				{
					OutputFileNameTextBox.Text = pdfManagerSettings.OutputFileName;
				}
				if (QualityComboBox != null && pdfManagerSettings.QualityIndex >= 0 && pdfManagerSettings.QualityIndex < ((ItemsControl)QualityComboBox).Items.Count)
				{
					((Selector)QualityComboBox).SelectedIndex = pdfManagerSettings.QualityIndex;
				}
				if (PaperFormatComboBox != null && pdfManagerSettings.PaperFormatIndex >= 0 && pdfManagerSettings.PaperFormatIndex < ((ItemsControl)PaperFormatComboBox).Items.Count)
				{
					((Selector)PaperFormatComboBox).SelectedIndex = pdfManagerSettings.PaperFormatIndex;
				}
				if (OrientationComboBox != null && pdfManagerSettings.OrientationIndex >= 0 && pdfManagerSettings.OrientationIndex < ((ItemsControl)OrientationComboBox).Items.Count)
				{
					((Selector)OrientationComboBox).SelectedIndex = pdfManagerSettings.OrientationIndex;
				}
				if (ColorDepthComboBox != null && pdfManagerSettings.ColorDepthIndex >= 0 && pdfManagerSettings.ColorDepthIndex < ((ItemsControl)ColorDepthComboBox).Items.Count)
				{
					((Selector)ColorDepthComboBox).SelectedIndex = pdfManagerSettings.ColorDepthIndex;
				}
				if (CreateBookmarksCheckBox != null)
				{
					((System.Windows.Controls.Primitives.ToggleButton)CreateBookmarksCheckBox).IsChecked = pdfManagerSettings.CreateBookmarks;
				}
				if (OpenPdfAfterCheckBox != null)
				{
					((System.Windows.Controls.Primitives.ToggleButton)OpenPdfAfterCheckBox).IsChecked = pdfManagerSettings.OpenPdfAfter;
				}
			}
		}
		catch
		{
		}
	}

	private void BvsLiCw0tC0()
	{
		try
		{
			string contents = JsonConvert.SerializeObject(new PdfManagerSettings
			{
				OutputFolder = OutputFolderTextBox.Text,
				OutputFileName = OutputFileNameTextBox.Text,
				QualityIndex = ((QualityComboBox == null) ? 2 : ((Selector)QualityComboBox).SelectedIndex),
				PaperFormatIndex = ((PaperFormatComboBox != null) ? ((Selector)PaperFormatComboBox).SelectedIndex : 0),
				OrientationIndex = ((OrientationComboBox != null) ? ((Selector)OrientationComboBox).SelectedIndex : 0),
				ColorDepthIndex = ((ColorDepthComboBox != null) ? ((Selector)ColorDepthComboBox).SelectedIndex : 0),
				CreateBookmarks = (CreateBookmarksCheckBox != null && ((System.Windows.Controls.Primitives.ToggleButton)CreateBookmarksCheckBox).IsChecked == true),
				OpenPdfAfter = (OpenPdfAfterCheckBox != null && ((System.Windows.Controls.Primitives.ToggleButton)OpenPdfAfterCheckBox).IsChecked == true)
			}, Formatting.Indented);
			File.WriteAllText(UnGLiUE7uxQ(), contents);
		}
		catch
		{
		}
	}


	[CompilerGenerated]
	private void mWdLiiR42sJ()
	{
		XYSLCSkbGww();
	}

	[CompilerGenerated]
	private void e8gLieEAaZ6()
	{
		Mu3LiN8I33W = true;
		try
		{
			foreach (PdfSheetTreeNode item in i6XLimwkgfG)
			{
				item.IsChecked = true;
				foreach (PdfSheetTreeNode kAcPZzs3agW in item.Children)
				{
					kAcPZzs3agW.IsChecked = true;
					if (!gyKLijYWmIe.Any((PdfSheetEntry x) => x.IsFromRevit && x.RevitSheetId == kAcPZzs3agW.SheetId))
					{
						gyKLijYWmIe.Add(new PdfSheetEntry
						{
							SheetNumber = kAcPZzs3agW.Number,
							SheetName = kAcPZzs3agW.Name,
							BookmarkName = kAcPZzs3agW.Number + " - " + kAcPZzs3agW.Name,
							IsFromRevit = true,
							PageCount = 1,
							PaperSize = uibLC5dn9W9(kAcPZzs3agW.SheetId),
							RevitSheetId = kAcPZzs3agW.SheetId
						});
					}
				}
			}
		}
		finally
		{
			Mu3LiN8I33W = false;
		}
	}

	[CompilerGenerated]
	private void f5DLilh3Adv()
	{
		Mu3LiN8I33W = true;
		try
		{
			foreach (PdfSheetTreeNode item in i6XLimwkgfG)
			{
				item.IsChecked = false;
				foreach (PdfSheetTreeNode child in item.Children)
				{
					child.IsChecked = false;
				}
			}
			foreach (PdfSheetEntry item2 in gyKLijYWmIe.Where((PdfSheetEntry x) => x.IsFromRevit).ToList())
			{
				gyKLijYWmIe.Remove(item2);
			}
		}
		finally
		{
			Mu3LiN8I33W = false;
		}
	}

	internal static bool C4j4g7w0T6qf9Bx1byoH()
	{
		return UPmruyw0cEunTXSNUCnp == null;
	}
}

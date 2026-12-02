using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.ExportSheetsToCad;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public partial class ExportSheetsToCadWindow : BaseWindow, IComponentConnector
{
	public class I0vL4oTaQolUWjpwGkYb : INotifyPropertyChanged
	{
		private bool tQDTa6Hryai;

		[CompilerGenerated]
		private string XcVTar1tiY8 = string.Empty;

		[CompilerGenerated]
		private string gRPTaXOf9nc = string.Empty;

		[CompilerGenerated]
		private string ydmTa0el7ko = string.Empty;

		[CompilerGenerated]
		private ViewSheet rCeTa2CcPJH;

		private static object UwTpSHrBFU5URcZgsj1x;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return XcVTar1tiY8;
			}
			[CompilerGenerated]
			set
			{
				XcVTar1tiY8 = value;
			}
		}

		public string SheetNumber
		{
			[CompilerGenerated]
			get
			{
				return gRPTaXOf9nc;
			}
			[CompilerGenerated]
			set
			{
				gRPTaXOf9nc = value;
			}
		}

		public string SheetName
		{
			[CompilerGenerated]
			get
			{
				return ydmTa0el7ko;
			}
			[CompilerGenerated]
			set
			{
				ydmTa0el7ko = value;
			}
		}

		public ViewSheet Sheet
		{
			[CompilerGenerated]
			get
			{
				return rCeTa2CcPJH;
			}
			[CompilerGenerated]
			set
			{
				rCeTa2CcPJH = value;
			}
		}

		public bool IsSelected
		{
			get
			{
				return tQDTa6Hryai;
			}
			set
			{
				if (tQDTa6Hryai != value)
				{
					tQDTa6Hryai = value;
					OnPropertyChanged("IsSelected");
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		internal static bool WteoXBrBYexPmnZZtqGb()
		{
			return UwTpSHrBFU5URcZgsj1x == null;
		}
	}

	private readonly Document eOCqMqiieZ;

	private List<ExportDWGSettings> VxVq9ClnCj;

	[CompilerGenerated]
	private readonly ObservableCollection<I0vL4oTaQolUWjpwGkYb> yDDqxXDrMd = new ObservableCollection<I0vL4oTaQolUWjpwGkYb>();

	[CompilerGenerated]
	private List<string> tnOqmEQZAe = new List<string>();

	[CompilerGenerated]
	private string cstqjLraEj;

	[CompilerGenerated]
	private List<string> ks6qNQAvfy = new List<string> { "AutoCAD 2018", "AutoCAD 2013", "AutoCAD 2010", "AutoCAD 2007" };

	[CompilerGenerated]
	private string jnXqcgOp19;

	private bool Lc7qTv334H;

	internal static object DUPZv5hOrollNVILyOts;

	public ObservableCollection<I0vL4oTaQolUWjpwGkYb> Items
	{
		[CompilerGenerated]
		get
		{
			return yDDqxXDrMd;
		}
	}

	public List<string> ExportSetupNames
	{
		[CompilerGenerated]
		get
		{
			return tnOqmEQZAe;
		}
		[CompilerGenerated]
		set
		{
			tnOqmEQZAe = value;
		}
	}

	public string SelectedExportSetup
	{
		[CompilerGenerated]
		get
		{
			return cstqjLraEj;
		}
		[CompilerGenerated]
		set
		{
			cstqjLraEj = value;
		}
	}

	public List<string> AcadVersions
	{
		[CompilerGenerated]
		get
		{
			return ks6qNQAvfy;
		}
		[CompilerGenerated]
		set
		{
			ks6qNQAvfy = value;
		}
	}

	public string SelectedAcadVersion
	{
		[CompilerGenerated]
		get
		{
			return jnXqcgOp19;
		}
		[CompilerGenerated]
		set
		{
			jnXqcgOp19 = value;
		}
	}

	public ExportSheetsToCadWindow(Document document_1)
	{
		InitializeComponent();
		eOCqMqiieZ = document_1;
		DataContext = this;
		foreach (ViewSheet item in (from ViewSheet vs in new FilteredElementCollector(eOCqMqiieZ).OfClass(typeof(ViewSheet))
			orderby vs.SheetNumber
			select vs).ToList())
		{
			I0vL4oTaQolUWjpwGkYb i0vL4oTaQolUWjpwGkYb = new I0vL4oTaQolUWjpwGkYb
			{
				Name = item.Name + " (" + item.SheetNumber + ")",
				SheetNumber = item.SheetNumber,
				SheetName = item.Name,
				Sheet = item,
				IsSelected = true
			};
			i0vL4oTaQolUWjpwGkYb.PropertyChanged += fDSqVggypA;
			Items.Add(i0vL4oTaQolUWjpwGkYb);
		}
		((ItemsControl)LstSheets).ItemsSource = Items;
		VxVq9ClnCj = (from ExportDWGSettings x in new FilteredElementCollector(eOCqMqiieZ).OfClass(typeof(ExportDWGSettings))
			orderby x.Name
			select x).ToList();
		ExportSetupNames = VxVq9ClnCj.Select((ExportDWGSettings x) => x.Name).ToList();
		ExportSetupNames.Insert(0, "<in-session export setup>");
		SelectedExportSetup = ExportSetupNames[0];
		SelectedAcadVersion = "AutoCAD 2010";
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
		TxtOutPath.Text = Path.Combine(folderPath, "HT-Structural", "Exports");
		((System.Windows.Controls.Primitives.ButtonBase)BtnSelectAll).Click += ElBqsVe05s;
		((System.Windows.Controls.Primitives.ButtonBase)BtnSelectNone).Click += afLqHLRV0v;
		((System.Windows.Controls.Primitives.ButtonBase)BtnBrowse).Click += RlxqUsF0Qv;
		((System.Windows.Controls.Primitives.ButtonBase)BtnExport).Click += b0QqLx4xhx;
		((System.Windows.Controls.Primitives.ButtonBase)BtnCancel).Click += (object sender, RoutedEventArgs e) =>
		{
			Close();
		};
		((System.Windows.Controls.Primitives.ButtonBase)BtnSaveSelection).Click += MMIqiQiewr;
		nb6qngEvbr();
	}

	private void fDSqVggypA(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			nb6qngEvbr();
		}
	}

	private void nb6qngEvbr()
	{
		int value = Enumerable.Count(Items, (I0vL4oTaQolUWjpwGkYb x) => x.IsSelected);
		TxtSelectedCount.Text = $"Đã chọn {value}/{Items.Count} sheets";
	}

	private void ElBqsVe05s(object sender, RoutedEventArgs e)
	{
		foreach (I0vL4oTaQolUWjpwGkYb item in Items)
		{
			item.IsSelected = true;
		}
		((ItemsControl)LstSheets).Items.Refresh();
		nb6qngEvbr();
	}

	private void afLqHLRV0v(object sender, RoutedEventArgs e)
	{
		foreach (I0vL4oTaQolUWjpwGkYb item in Items)
		{
			item.IsSelected = false;
		}
		((ItemsControl)LstSheets).Items.Refresh();
		nb6qngEvbr();
	}

	private void RlxqUsF0Qv(object sender, RoutedEventArgs e)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chọn thư mục để lưu file DWG";
		folderBrowserDialog.SelectedPath = TxtOutPath.Text;
		folderBrowserDialog.ShowNewFolderButton = true;
		if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			TxtOutPath.Text = folderBrowserDialog.SelectedPath;
		}
	}

	private void b0QqLx4xhx(object sender, RoutedEventArgs e)
	{
		try
		{
			List<I0vL4oTaQolUWjpwGkYb> list = Items.Where((I0vL4oTaQolUWjpwGkYb x) => x.IsSelected).ToList();
			if (list.Count != 0)
			{
				string text = TxtOutPath.Text?.Trim();
				if (!string.IsNullOrWhiteSpace(text))
				{
					if (!Directory.Exists(text))
					{
						Directory.CreateDirectory(text);
					}
					DWGExportOptions dWGExportOptions = null;
					if (SelectedExportSetup != "<in-session export setup>")
					{
						ExportDWGSettings exportDWGSettings = VxVq9ClnCj.FirstOrDefault((ExportDWGSettings exportDWGSettings_0) => exportDWGSettings_0.Name == SelectedExportSetup);
						if (exportDWGSettings != null)
						{
							dWGExportOptions = exportDWGSettings.GetDWGExportOptions();
						}
					}
					if (dWGExportOptions == null)
					{
						dWGExportOptions = new DWGExportOptions();
					}
					if (!(SelectedAcadVersion == "AutoCAD 2007"))
					{
						if (!(SelectedAcadVersion == "AutoCAD 2010"))
						{
							if (SelectedAcadVersion == "AutoCAD 2013")
							{
								dWGExportOptions.FileVersion = ACADVersion.R2013;
							}
							else
							{
								dWGExportOptions.FileVersion = ACADVersion.Default;
							}
						}
						else
						{
							dWGExportOptions.FileVersion = ACADVersion.R2010;
						}
					}
					else
					{
						dWGExportOptions.FileVersion = ACADVersion.R2007;
					}
					dWGExportOptions.MergedViews = true;
					dWGExportOptions.ExportingAreas = false;
					int num = 0;
					List<string> list2 = new List<string>();
					foreach (I0vL4oTaQolUWjpwGkYb item in list)
					{
						string text2 = item.Sheet.SheetNumber ?? "Sheet";
						string text3 = item.Sheet.Name ?? "";
						string text4 = hEHqCIGIVi((!string.IsNullOrWhiteSpace(text3)) ? (text2 + " - " + text3) : text2);
						List<ElementId> views = new List<ElementId> { item.Sheet.Id };
						try
						{
							if (!eOCqMqiieZ.Export(text, text4, views, dWGExportOptions))
							{
								list2.Add(item.Sheet.SheetNumber);
								continue;
							}
							num++;
							string path = Path.Combine(text, text4 + ".pcp");
							if (File.Exists(path))
							{
								try
								{
									File.Delete(path);
								}
								catch
								{
								}
							}
						}
						catch
						{
							list2.Add(item.Sheet.SheetNumber);
						}
					}
					if (Directory.Exists(text))
					{
						Process.Start("explorer.exe", text);
					}
					if (list2.Count == 0)
					{
						System.Windows.MessageBox.Show(this, $"✓ Đã xuất thành công {num} sheet!\n\nThư mục: {text}", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
						Close();
					}
					else
					{
						System.Windows.MessageBox.Show(this, $"Xuất hoàn tất với một số lỗi:\n• Thành công: {num} sheets\n• Thất bại: {list2.Count} sheets\n\nCác sheet lỗi: {string.Join(", ", list2)}", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}
				}
				else
				{
					System.Windows.MessageBox.Show(this, "Đường dẫn thư mục không hợp lệ.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}
			else
			{
				System.Windows.MessageBox.Show(this, "Bạn cần chọn ít nhất 1 sheet.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(this, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private static string hEHqCIGIVi(string string_1)
	{
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			string_1 = string_1.Replace(oldChar, '_');
		}
		return string_1.Trim();
	}

	private void MMIqiQiewr(object sender, RoutedEventArgs e)
	{
		try
		{
			List<I0vL4oTaQolUWjpwGkYb> list = Items.Where((I0vL4oTaQolUWjpwGkYb x) => x.IsSelected).ToList();
			if (list.Count == 0)
			{
				System.Windows.MessageBox.Show(this, "Chua co sheet nao duoc chon.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
			{
				Title = "Luu danh sach sheet da chon",
				Filter = "CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt",
				FileName = "SelectedSheets",
				DefaultExt = ".csv"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			UTF8Encoding encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
			using (StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName, append: false, encoding))
			{
				streamWriter.WriteLine("Sheet Number,Sheet Name");
				foreach (I0vL4oTaQolUWjpwGkYb item in list)
				{
					string text = (item.SheetName.Contains(",") ? ("\"" + item.SheetName + "\"") : item.SheetName);
					streamWriter.WriteLine(item.SheetNumber + "," + text);
				}
			}
			System.Windows.MessageBox.Show(this, $"Da luu {list.Count} sheets!\n{saveFileDialog.FileName}", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(this, "Loi khi luu: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}


	[CompilerGenerated]
	private void ROKqee009Y(object sender, RoutedEventArgs e)
	{
		Close();
	}

	[CompilerGenerated]
	private bool SfKqlh4kNJ(ExportDWGSettings exportDWGSettings_0)
	{
		return exportDWGSettings_0.Name == SelectedExportSetup;
	}

	internal static bool X9aFNKhOXfVkIetQBmcR()
	{
		return DUPZv5hOrollNVILyOts == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Estimation.Excel;

public partial class ScheduleExporterWindow : BaseWindow, IComponentConnector
{
	private class GaT0nTTQxqHixmLw40d3 : INotifyPropertyChanged
	{
		[CompilerGenerated]
		private readonly ViewSchedule hsGTQmYd8XR;

		[CompilerGenerated]
		private readonly string yXXTQj3mLyQ;

		private bool yGwTQNeLgxu;

		private static object RFTa0brZnyjnaaQbBlSG;

		public ViewSchedule Element
		{
			[CompilerGenerated]
			get
			{
				return hsGTQmYd8XR;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return yXXTQj3mLyQ;
			}
		}

		public bool IsSelected
		{
			get
			{
				return yGwTQNeLgxu;
			}
			set
			{
				if (yGwTQNeLgxu != value)
				{
					yGwTQNeLgxu = value;
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
				}
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public GaT0nTTQxqHixmLw40d3(ViewSchedule viewSchedule_1)
		{
			hsGTQmYd8XR = viewSchedule_1;
			yXXTQj3mLyQ = viewSchedule_1.Name;
		}

		internal static bool Lm2f42rZsjw2eYGhkYF0()
		{
			return RFTa0brZnyjnaaQbBlSG == null;
		}
	}

	private struct CWqrXnTQc5ncGG4cOpjB
	{
		public bool OFfTQTfnm0i;

		public bool T4GTQ3i2Xtg;

		public bool RsITQZLW3X8;

		public bool qNgTQPLRj77;
	}

	private readonly UIApplication CBZGRS4Byn;

	private readonly UIDocument bB6GJX07Fg;

	private readonly Document foWGDIHtIt;

	private readonly List<GaT0nTTQxqHixmLw40d3> vsxGbYnx7r = new List<GaT0nTTQxqHixmLw40d3>();

	private readonly string wDlGv84h7p;

	private bool T2SGBaiga3;

	private static object EaZPAih5zRDIwERyx0UC;

	public ScheduleExporterWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		CBZGRS4Byn = uiapplication_1;
		UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
		if (activeUIDocument != null)
		{
			bB6GJX07Fg = activeUIDocument;
			foWGDIHtIt = bB6GJX07Fg.Document;
			wDlGv84h7p = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "ScheduleExporter.log");
			Directory.CreateDirectory(Path.GetDirectoryName(wDlGv84h7p));
			try
			{
				vsxGbYnx7r = F00GMRI8Yi();
				((ItemsControl)schedules_lb).ItemsSource = vsxGbYnx7r;
				Log("Window initialised with {0} schedules.", vsxGbYnx7r.Count);
				return;
			}
			catch (Exception ex)
			{
				Log("Failed to load schedules: {0}", ex);
				Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_CannotLoadSchedule);
				Close();
				return;
			}
		}
		throw new InvalidOperationException("No active Revit document.");
	}

	private List<GaT0nTTQxqHixmLw40d3> F00GMRI8Yi()
	{
		return (from vs in (from ViewSchedule vs in new FilteredElementCollector(foWGDIHtIt).OfClass(typeof(ViewSchedule))
				where !vs.IsTemplate
				select vs).OrderBy((ViewSchedule vs) => vs.Name, StringComparer.OrdinalIgnoreCase)
			select new GaT0nTTQxqHixmLw40d3(vs)).ToList();
	}

	private void qGQG9Geick(object sender, RoutedEventArgs e)
	{
		foreach (GaT0nTTQxqHixmLw40d3 item in vsxGbYnx7r)
		{
			item.IsSelected = true;
		}
		((ItemsControl)schedules_lb).Items.Refresh();
	}

	private void WlAGx8J1Aa(object sender, RoutedEventArgs e)
	{
		foreach (GaT0nTTQxqHixmLw40d3 item in vsxGbYnx7r)
		{
			item.IsSelected = false;
		}
		((ItemsControl)schedules_lb).Items.Refresh();
	}

	private void K8OGmdZiQI(object sender, System.Windows.Input.KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key != 18)
		{
			return;
		}
		List<GaT0nTTQxqHixmLw40d3> list = ((System.Windows.Controls.ListBox)schedules_lb).SelectedItems.Cast<GaT0nTTQxqHixmLw40d3>().ToList();
		if (list.Count == 0)
		{
			return;
		}
		bool isSelected = !list[0].IsSelected;
		foreach (GaT0nTTQxqHixmLw40d3 item in list)
		{
			item.IsSelected = isSelected;
		}
		((ItemsControl)schedules_lb).Items.Refresh();
		e.Handled = true;
	}

	private void yK6GjvEtrQ(object sender, RoutedEventArgs e)
	{
		List<ViewSchedule> list = (from s in vsxGbYnx7r
			where s.IsSelected
			select s.Element).ToList();
		if (list.Count == 0)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectSchedule);
			return;
		}
		CWqrXnTQc5ncGG4cOpjB cwqrXnTQc5ncGG4cOpjB_ = new CWqrXnTQc5ncGG4cOpjB
		{
			OFfTQTfnm0i = (((System.Windows.Controls.Primitives.ToggleButton)format_border_cb).IsChecked == true),
			T4GTQ3i2Xtg = (((System.Windows.Controls.Primitives.ToggleButton)format_header_cb).IsChecked == true),
			RsITQZLW3X8 = (((System.Windows.Controls.Primitives.ToggleButton)format_autofit_cb).IsChecked == true),
			qNgTQPLRj77 = (((System.Windows.Controls.Primitives.ToggleButton)combine_cb).IsChecked == true)
		};
		try
		{
			if (!cwqrXnTQc5ncGG4cOpjB_.qNgTQPLRj77)
			{
				jbuGcnjhS2(list, cwqrXnTQc5ncGG4cOpjB_);
			}
			else
			{
				RIWGNcpC7Y(list, cwqrXnTQc5ncGG4cOpjB_);
			}
		}
		catch (Exception ex)
		{
			Log("Export failed: {0}", ex);
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void RIWGNcpC7Y(List<ViewSchedule> list_1, CWqrXnTQc5ncGG4cOpjB cwqrXnTQc5ncGG4cOpjB_0)
	{
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
		{
			Title = "Lưu file Excel",
			Filter = "Excel Workbook (*.xlsx)|*.xlsx",
			FileName = "TongHopThongKe.xlsx"
		};
		if (saveFileDialog.ShowDialog(this) == true)
		{
			dynamic val = null;
			dynamic val2 = null;
			try
			{
				val = lO3GZ7sX7v();
				val2 = val.Workbooks.Add();
				while ((int)val2.Worksheets.Count > 1)
				{
					val2.Worksheets[1].Delete();
				}
				for (int i = 0; i < list_1.Count; i++)
				{
					dynamic val3 = ((i != 0) ? val2.Worksheets.Add() : val2.Worksheets[1]);
					ExportScheduleToWorksheet(list_1[i], val3, cwqrXnTQc5ncGG4cOpjB_0);
				}
				val2.SaveAs(saveFileDialog.FileName);
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Completed, Strings.Common_Msg_ExportedExcel);
				Log("Exported {0} schedule(s) to {1}.", list_1.Count, saveFileDialog.FileName);
				return;
			}
			finally
			{
				ReleaseExcel(val2, val);
			}
		}
		Log("User cancelled combined export.");
	}

	private void jbuGcnjhS2(List<ViewSchedule> list_1, CWqrXnTQc5ncGG4cOpjB cwqrXnTQc5ncGG4cOpjB_0)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
		{
			Description = "Chọn thư mục lưu các file Excel"
		};
		if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			dynamic val = null;
			try
			{
				val = lO3GZ7sX7v();
				foreach (ViewSchedule item in list_1)
				{
					dynamic val2 = val.Workbooks.Add();
					dynamic val3 = val2.Worksheets[1];
					ExportScheduleToWorksheet(item, val3, cwqrXnTQc5ncGG4cOpjB_0);
					string path = nRaG3qVFuW(item.Name) + ".xlsx";
					string text = Path.Combine(folderBrowserDialog.SelectedPath, path);
					val2.SaveAs(text);
					val2.Close(false);
					Marshal.FinalReleaseComObject(val2);
					Log("Exported schedule {0} to {1}.", item.Name, text);
				}
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Completed, Strings.Common_Msg_ExportedSchedules);
				return;
			}
			finally
			{
				ReleaseExcel(null, val);
			}
		}
		Log("User cancelled folder selection.");
	}

	private void ExportScheduleToWorksheet(ViewSchedule schedule, dynamic worksheet, CWqrXnTQc5ncGG4cOpjB options)
	{
		TableSectionData sectionData = schedule.GetTableData().GetSectionData(SectionType.Body);
		int numberOfColumns = sectionData.NumberOfColumns;
		int numberOfRows = sectionData.NumberOfRows;
		ScheduleDefinition definition = schedule.Definition;
		for (int i = 0; i < numberOfColumns; i++)
		{
			ScheduleField field = definition.GetField(i);
			worksheet.Cells[1, i + 1].Value2 = field.GetName();
		}
		for (int j = 0; j < numberOfRows; j++)
		{
			for (int k = 0; k < numberOfColumns; k++)
			{
				string cellText = schedule.GetCellText(SectionType.Body, j, k);
				worksheet.Cells[j + 2, k + 1].Value2 = cellText;
			}
		}
		worksheet.Name = DJ5GTD5m1i(schedule.Name);
		if (numberOfRows > 0 && numberOfColumns > 0)
		{
			dynamic val = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[numberOfRows + 1, numberOfColumns]];
			if (options.T4GTQ3i2Xtg)
			{
				dynamic val2 = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, numberOfColumns]];
				val2.Font.Bold = true;
				val2.Interior.Color = 13882323;
			}
			if (options.OFfTQTfnm0i)
			{
				val.Borders.LineStyle = 1;
				val.Borders.Weight = 2;
			}
			if (options.RsITQZLW3X8)
			{
				val.Columns.AutoFit();
			}
		}
	}

	private static string DJ5GTD5m1i(string string_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in string_1)
		{
			stringBuilder.Append((!char.IsLetterOrDigit(c) && c != ' ' && c != '_') ? '_' : c);
		}
		string text = stringBuilder.ToString().Trim();
		if (text.Length > 31)
		{
			return text.Substring(0, 31);
		}
		if (text.Length != 0)
		{
			return text;
		}
		return "Sheet";
	}

	private static string nRaG3qVFuW(object object_2)
	{
		char[] wjxTQJDTkU1 = Path.GetInvalidFileNameChars();
		string text = new string(((IEnumerable<char>)object_2).Select((char ch) => Enumerable.Contains(wjxTQJDTkU1, ch) ? '_' : ch).ToArray()).Trim();
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return "Schedule";
	}

	private static dynamic lO3GZ7sX7v()
	{
		Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
		if (typeFromProgID == null)
		{
			throw new InvalidOperationException("Microsoft Excel chưa được cài đặt trên máy.");
		}
		dynamic val = Activator.CreateInstance(typeFromProgID);
		val.Visible = false;
		val.DisplayAlerts = false;
		return val;
	}

	private static void ReleaseExcel(dynamic? workbook, dynamic? excelApp)
	{
		try
		{
			if (workbook != null)
			{
				workbook.Close(false);
				Marshal.FinalReleaseComObject((object)workbook);
			}
		}
		catch
		{
		}
		try
		{
			if (excelApp != null)
			{
				excelApp.Quit();
				Marshal.FinalReleaseComObject((object)excelApp);
			}
		}
		catch
		{
		}
		GC.Collect();
		GC.WaitForPendingFinalizers();
	}

	private void VYeGPc2jFu(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void Log(string message, params object[] args)
	{
		try
		{
			string value = string.Format(CultureInfo.InvariantCulture, message, args);
			File.AppendAllText(wDlGv84h7p, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {value}{Environment.NewLine}");
		}
		catch
		{
		}
	}


	internal static bool yU48rJhuVCKrkHpPhDrA()
	{
		return EaZPAih5zRDIwERyx0UC == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Estimation.Quantity;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class ScanColumnsWindow : BaseWindow, IComponentConnector
{
	private class G38nL9TuHPvHNPasCqEM
	{
		[CompilerGenerated]
		private string J4GTuUqpNuy = string.Empty;

		[CompilerGenerated]
		private string gvQTuLkNMog = string.Empty;

		[CompilerGenerated]
		private string cvWTuCPhnmP = string.Empty;

		[CompilerGenerated]
		private string bKCTuigHm3G = string.Empty;

		[CompilerGenerated]
		private int GTwTueyBq8I;

		[CompilerGenerated]
		private double C8nTulJS60g;

		private static object EABsaErPwAKKuC4oq4wB;

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return J4GTuUqpNuy;
			}
			[CompilerGenerated]
			set
			{
				J4GTuUqpNuy = value;
			}
		}

		public string Level
		{
			[CompilerGenerated]
			get
			{
				return gvQTuLkNMog;
			}
			[CompilerGenerated]
			set
			{
				gvQTuLkNMog = value;
			}
		}

		public string B
		{
			[CompilerGenerated]
			get
			{
				return cvWTuCPhnmP;
			}
			[CompilerGenerated]
			set
			{
				cvWTuCPhnmP = value;
			}
		}

		public string H
		{
			[CompilerGenerated]
			get
			{
				return bKCTuigHm3G;
			}
			[CompilerGenerated]
			set
			{
				bKCTuigHm3G = value;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return GTwTueyBq8I;
			}
			[CompilerGenerated]
			set
			{
				GTwTueyBq8I = value;
			}
		}

		public double RawVolume
		{
			[CompilerGenerated]
			get
			{
				return C8nTulJS60g;
			}
			[CompilerGenerated]
			set
			{
				C8nTulJS60g = value;
			}
		}

		internal static bool iL4N1VrPQO2mK3hgb8e7()
		{
			return EABsaErPwAKKuC4oq4wB == null;
		}
	}

	private readonly UIApplication q3Z6Xy79Pu;

	private readonly UIDocument K946021ZvX;

	private readonly Document Edb62v7y8b;

	private readonly IReadOnlyList<ElementId> Pc26foWRJB;

	private readonly ObservableCollection<ColumnScanRow> FSw6IFGDos = new ObservableCollection<ColumnScanRow>();

	private bool B8O6y8eGpe;

	internal static object eDqMRyhu8Z4i0MlXoSXl;

	public ScanColumnsWindow(UIApplication uiapplication_1, IReadOnlyList<ElementId> ireadOnlyList_1)
	{
		InitializeComponent();
		q3Z6Xy79Pu = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		K946021ZvX = uiapplication_1.ActiveUIDocument ?? throw new InvalidOperationException("No active document.");
		Edb62v7y8b = K946021ZvX.Document;
		Pc26foWRJB = ireadOnlyList_1 ?? Array.Empty<ElementId>();
		((ItemsControl)elementListView).ItemsSource = FSw6IFGDos;
		Loaded += XgE6wfJmwq;
	}

	private void XgE6wfJmwq(object sender, RoutedEventArgs e)
	{
		try
		{
			List<Element> list = Pc26foWRJB.Select((ElementId elementId_0) => Edb62v7y8b.GetElement(elementId_0)).OfType<Element>().Where((Element elem) =>
			{
				Category category = elem.Category;
				return category != null && category.Id.bqynAg4Pog4() == -2001330;
			})
				.ToList();
			if (list.Count == 0)
			{
				MessageBox.Show("Khong co cot nao duoc chon.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				Close();
				return;
			}
			List<ColumnScanRow> list2 = mrW6QlqF8j(list);
			if (list2.Count == 0)
			{
				MessageBox.Show("Khong the doc du lieu cot da chon.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				Close();
				return;
			}
			foreach (ColumnScanRow item in from x in list2
				orderby x.Level, x.Mark
				select x)
			{
				FSw6IFGDos.Add(item);
			}
			int value = FSw6IFGDos.Sum((ColumnScanRow x) => x.Count);
			double value2 = FSw6IFGDos.Sum((ColumnScanRow x) => x.RawVolume);
			totalCountTextBlock.Text = $"Tong so luong: {value}";
			totalVolumeTextBlock.Text = $"Tong khoi luong: {value2:F3} m3";
		}
		catch (Exception ex)
		{
			MessageBox.Show("Da xay ra loi:" + Environment.NewLine + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
			Close();
		}
	}

	private List<ColumnScanRow> mrW6QlqF8j(IReadOnlyList<Element> ireadOnlyList_1)
	{
		Dictionary<(string, string, string, string), G38nL9TuHPvHNPasCqEM> dictionary = new Dictionary<(string, string, string, string), G38nL9TuHPvHNPasCqEM>();
		foreach (Element item in ireadOnlyList_1)
		{
			Parameter parameter = item.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			string text = ((parameter != null && parameter.HasValue) ? parameter.AsString() : "N/A");
			string text2 = "N/A";
			ElementId elementId = item.get_Parameter(BuiltInParameter.SCHEDULE_BASE_LEVEL_PARAM)?.AsElementId();
			if ((object)elementId != null && elementId.bqynAg4Pog4() != -1)
			{
				Element element = Edb62v7y8b.GetElement(elementId);
				if (element != null)
				{
					text2 = element.Name;
				}
			}
			Element element2 = Edb62v7y8b.GetElement(item.GetTypeId());
			double valueOrDefault = (element2?.LookupParameter("b")?.AsDouble()).GetValueOrDefault();
			double valueOrDefault2 = (element2?.LookupParameter("h")?.AsDouble()).GetValueOrDefault();
			string text3 = UnitUtils.ConvertFromInternalUnits(valueOrDefault, UnitTypeId.Millimeters).ToString("F0", CultureInfo.InvariantCulture);
			string text4 = UnitUtils.ConvertFromInternalUnits(valueOrDefault2, UnitTypeId.Millimeters).ToString("F0", CultureInfo.InvariantCulture);
			double num = UnitUtils.ConvertFromInternalUnits(item.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED)?.AsDouble() ?? 0.0, UnitTypeId.CubicMeters);
			(string, string, string, string) key = (text, text2, text3, text4);
			if (!dictionary.TryGetValue(key, out var value))
			{
				dictionary[key] = new G38nL9TuHPvHNPasCqEM
				{
					Mark = text,
					Level = text2,
					B = text3,
					H = text4,
					Count = 1,
					RawVolume = num
				};
			}
			else
			{
				value.Count++;
				value.RawVolume += num;
			}
		}
		return dictionary.Values.Select((G38nL9TuHPvHNPasCqEM g) => new ColumnScanRow
		{
			Mark = g.Mark,
			Level = g.Level,
			B = g.B,
			H = g.H,
			Count = g.Count,
			Volume = g.RawVolume.ToString("F3", CultureInfo.InvariantCulture),
			RawVolume = g.RawVolume
		}).ToList();
	}

	private void qvm661QBgS(object sender, RoutedEventArgs e)
	{
		if (!FSw6IFGDos.Any())
		{
			MessageBox.Show("Khong co du lieu de xuat.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
			FileName = "Thong_ke_cot.csv",
			Title = "Luu file Excel (CSV)"
		};
		if (saveFileDialog.ShowDialog(this) != true)
		{
			return;
		}
		try
		{
			using StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true))
			{
				NewLine = "\n"
			};
			streamWriter.Write('\ufeff');
			streamWriter.WriteLine("Mark,Level,b (mm),h (mm),Count,Volume (m3)");
			foreach (ColumnScanRow fSw6IFGDo in FSw6IFGDos)
			{
				streamWriter.WriteLine($"\"{fSw6IFGDo.Mark}\",\"{fSw6IFGDo.Level}\",\"{fSw6IFGDo.B}\",\"{fSw6IFGDo.H}\",\"{fSw6IFGDo.Count}\",\"{fSw6IFGDo.Volume}\"");
			}
			int value = FSw6IFGDos.Sum((ColumnScanRow x) => x.Count);
			double value2 = FSw6IFGDos.Sum((ColumnScanRow x) => x.RawVolume);
			streamWriter.WriteLine();
			streamWriter.WriteLine($",,,Tong so luong,{value}");
			streamWriter.WriteLine($",,,Tong khoi luong (m3),{value2:F3}");
			MessageBox.Show("Xuat file thanh cong!" + Environment.NewLine + saveFileDialog.FileName, "Hoan tat", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Xuat file that bai:" + Environment.NewLine + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}


	[CompilerGenerated]
	private Element V1e6rPAQtQ(ElementId elementId_0)
	{
		return Edb62v7y8b.GetElement(elementId_0);
	}

	internal static bool FpGnx9hu53y1e4DbhVW7()
	{
		return eDqMRyhu8Z4i0MlXoSXl == null;
	}
}

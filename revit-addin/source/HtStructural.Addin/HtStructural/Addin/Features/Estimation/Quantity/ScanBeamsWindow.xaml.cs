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

public partial class ScanBeamsWindow : BaseWindow, IComponentConnector
{
	private readonly UIApplication tny6MZNMjg;

	private readonly UIDocument XH269UPolw;

	private readonly Document haU6xLPPqn;

	private readonly IReadOnlyList<ElementId> uEO6mKYuRH;

	private readonly ObservableCollection<BeamScanRow> KYy6jK1oob = new ObservableCollection<BeamScanRow>();

	private bool hgV6NDCvAO;

	internal static object VM55syhu2jdMT7msIbRa;

	public ScanBeamsWindow(UIApplication uiapplication_1, IReadOnlyList<ElementId> ireadOnlyList_1)
	{
		InitializeComponent();
		tny6MZNMjg = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		XH269UPolw = uiapplication_1.ActiveUIDocument ?? throw new InvalidOperationException("No active document.");
		haU6xLPPqn = XH269UPolw.Document;
		uEO6mKYuRH = ireadOnlyList_1 ?? Array.Empty<ElementId>();
		((ItemsControl)beamListView).ItemsSource = KYy6jK1oob;
		Loaded += PkI6CQeExX;
	}

	private void PkI6CQeExX(object sender, RoutedEventArgs e)
	{
		try
		{
			List<Element> list = uEO6mKYuRH.Select((ElementId elementId_0) => haU6xLPPqn.GetElement(elementId_0)).OfType<Element>().Where((Element elem) =>
			{
				Category category = elem.Category;
				return category != null && category.Id.bqynAg4Pog4() == -2001320;
			})
				.ToList();
			if (list.Count == 0)
			{
				MessageBox.Show("Khong co dam nao duoc chon.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				Close();
				return;
			}
			List<BeamScanRow> list2 = pou6i13F88(list);
			if (list2.Count != 0)
			{
				foreach (BeamScanRow item in from x in list2
					orderby x.Level, x.Mark
					select x)
				{
					KYy6jK1oob.Add(item);
				}
				int count = KYy6jK1oob.Count;
				double value = KYy6jK1oob.Sum((BeamScanRow x) => x.RawVolume);
				totalCountTextBlock.Text = $"Tong so luong: {count}";
				totalVolumeTextBlock.Text = $"Tong khoi luong: {value:F3} m3";
			}
			else
			{
				MessageBox.Show("Khong the doc du lieu dam da chon.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				Close();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Da xay ra loi:" + Environment.NewLine + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
			Close();
		}
	}

	private List<BeamScanRow> pou6i13F88(IReadOnlyList<Element> ireadOnlyList_1)
	{
		List<BeamScanRow> list = new List<BeamScanRow>();
		foreach (Element item in ireadOnlyList_1)
		{
			Parameter parameter = item.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			string mark = ((parameter != null && parameter.HasValue) ? parameter.AsString() : "N/A");
			string level = "N/A";
			ElementId elementId = item.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId();
			if ((object)elementId != null && elementId.bqynAg4Pog4() != -1)
			{
				Element element = haU6xLPPqn.GetElement(elementId);
				if (element != null)
				{
					level = element.Name;
				}
			}
			Element element2 = haU6xLPPqn.GetElement(item.GetTypeId());
			double valueOrDefault = (element2?.LookupParameter("b")?.AsDouble()).GetValueOrDefault();
			double valueOrDefault2 = (element2?.LookupParameter("h")?.AsDouble()).GetValueOrDefault();
			double value = item.get_Parameter(BuiltInParameter.STRUCTURAL_FRAME_CUT_LENGTH)?.AsDouble() ?? 0.0;
			double value2 = item.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH)?.AsDouble() ?? 0.0;
			double value3 = item.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED)?.AsDouble() ?? 0.0;
			double num = UnitUtils.ConvertFromInternalUnits(valueOrDefault, UnitTypeId.Millimeters);
			double num2 = UnitUtils.ConvertFromInternalUnits(valueOrDefault2, UnitTypeId.Millimeters);
			double num3 = UnitUtils.ConvertFromInternalUnits(value, UnitTypeId.Meters);
			double num4 = UnitUtils.ConvertFromInternalUnits(value2, UnitTypeId.Meters);
			double rawVolume = UnitUtils.ConvertFromInternalUnits(value3, UnitTypeId.CubicMeters);
			list.Add(new BeamScanRow
			{
				Mark = mark,
				Level = level,
				B = num.ToString("F0", CultureInfo.InvariantCulture),
				H = num2.ToString("F0", CultureInfo.InvariantCulture),
				CutLength = num3.ToString("F3", CultureInfo.InvariantCulture),
				Length = num4.ToString("F3", CultureInfo.InvariantCulture),
				Count = 1,
				Volume = rawVolume.ToString("F3", CultureInfo.InvariantCulture),
				RawVolume = rawVolume
			});
		}
		return list;
	}

	private void lJu6eeyWtB(object sender, RoutedEventArgs e)
	{
		if (KYy6jK1oob.Any())
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
				FileName = "Thong_so_dam.csv",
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
				streamWriter.WriteLine("Mark,Level,b (mm),h (mm),Cut Length (m),Length (m),Count,Volume (m3)");
				foreach (BeamScanRow item in KYy6jK1oob)
				{
					streamWriter.WriteLine($"\"{item.Mark}\",\"{item.Level}\",\"{item.B}\",\"{item.H}\",\"{item.CutLength}\",\"{item.Length}\",\"{item.Count}\",\"{item.Volume}\"");
				}
				int count = KYy6jK1oob.Count;
				double value = KYy6jK1oob.Sum((BeamScanRow x) => x.RawVolume);
				streamWriter.WriteLine();
				streamWriter.WriteLine($",,,,,Tong so luong,{count}");
				streamWriter.WriteLine($",,,,,Tong khoi luong (m3),{value:F3}");
				MessageBox.Show("Xuat file thanh cong!" + Environment.NewLine + saveFileDialog.FileName, "Hoan tat", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xuat file that bai:" + Environment.NewLine + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Khong co du lieu de xuat.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}


	[CompilerGenerated]
	private Element fkd6ludkFe(ElementId elementId_0)
	{
		return haU6xLPPqn.GetElement(elementId_0);
	}

	internal static bool A2qarnhufl0l6FFMcY7l()
	{
		return VM55syhu2jdMT7msIbRa == null;
	}
}

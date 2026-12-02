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

public partial class ScanFoundationsWindow : BaseWindow, IComponentConnector
{
	private class SJiiHOTuMLXEcGAfTpXJ
	{
		[CompilerGenerated]
		private string YW3Tu94h7N4 = string.Empty;

		[CompilerGenerated]
		private string w94TuxEcHiZ = string.Empty;

		[CompilerGenerated]
		private string S2VTum1Muq0 = string.Empty;

		[CompilerGenerated]
		private string WZxTujQAN3K = string.Empty;

		[CompilerGenerated]
		private string Ba3TuN3CKoK = string.Empty;

		[CompilerGenerated]
		private string Ho3TucrYAEr = string.Empty;

		[CompilerGenerated]
		private int B2QTuTk89au;

		[CompilerGenerated]
		private double o8VTu3Q7pd9;

		private static object LuackXrP29HREHN5ShSa;

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return YW3Tu94h7N4;
			}
			[CompilerGenerated]
			set
			{
				YW3Tu94h7N4 = value;
			}
		}

		public string TypeName
		{
			[CompilerGenerated]
			get
			{
				return w94TuxEcHiZ;
			}
			[CompilerGenerated]
			set
			{
				w94TuxEcHiZ = value;
			}
		}

		public string Width
		{
			[CompilerGenerated]
			get
			{
				return S2VTum1Muq0;
			}
			[CompilerGenerated]
			set
			{
				S2VTum1Muq0 = value;
			}
		}

		public string Length
		{
			[CompilerGenerated]
			get
			{
				return WZxTujQAN3K;
			}
			[CompilerGenerated]
			set
			{
				WZxTujQAN3K = value;
			}
		}

		public string Thickness
		{
			[CompilerGenerated]
			get
			{
				return Ba3TuN3CKoK;
			}
			[CompilerGenerated]
			set
			{
				Ba3TuN3CKoK = value;
			}
		}

		public string Level
		{
			[CompilerGenerated]
			get
			{
				return Ho3TucrYAEr;
			}
			[CompilerGenerated]
			set
			{
				Ho3TucrYAEr = value;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return B2QTuTk89au;
			}
			[CompilerGenerated]
			set
			{
				B2QTuTk89au = value;
			}
		}

		public double RawVolume
		{
			[CompilerGenerated]
			get
			{
				return o8VTu3Q7pd9;
			}
			[CompilerGenerated]
			set
			{
				o8VTu3Q7pd9 = value;
			}
		}

		internal static bool Q9NngArPfecmJOv7icql()
		{
			return LuackXrP29HREHN5ShSa == null;
		}
	}

	private readonly UIApplication pib6ka1O23;

	private readonly UIDocument IxX6AW6cdi;

	private readonly Document pFo6FTpqQI;

	private readonly IReadOnlyList<ElementId> SMw6YGkaNK;

	private readonly ObservableCollection<FoundationScanRow> FNY6dqr3br = new ObservableCollection<FoundationScanRow>();

	private bool e4q6pxG7Qu;

	private static object tR4yY1huq39yVm1xEZPu;

	public ScanFoundationsWindow(UIApplication uiapplication_1, IReadOnlyList<ElementId> ireadOnlyList_1)
	{
		InitializeComponent();
		pib6ka1O23 = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		IxX6AW6cdi = uiapplication_1.ActiveUIDocument ?? throw new InvalidOperationException("No active document.");
		pFo6FTpqQI = IxX6AW6cdi.Document;
		SMw6YGkaNK = ireadOnlyList_1 ?? Array.Empty<ElementId>();
		((ItemsControl)elementListView).ItemsSource = FNY6dqr3br;
		Loaded += Fm46KQFypM;
	}

	private void Fm46KQFypM(object sender, RoutedEventArgs e)
	{
		try
		{
			List<Element> list = SMw6YGkaNK.Select((ElementId elementId_0) => pFo6FTpqQI.GetElement(elementId_0)).OfType<Element>().Where((Element elem) =>
			{
				Category category = elem.Category;
				return category != null && category.Id.bqynAg4Pog4() == -2001300;
			})
				.ToList();
			if (list.Count == 0)
			{
				MessageBox.Show("Khong co mong nao duoc chon.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				Close();
				return;
			}
			List<FoundationScanRow> list2 = fBk6EeKZCy(list);
			if (list2.Count == 0)
			{
				MessageBox.Show("Khong the doc du lieu mong da chon.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				Close();
				return;
			}
			foreach (FoundationScanRow item in from x in list2
				orderby x.Level, x.Mark
				select x)
			{
				FNY6dqr3br.Add(item);
			}
			int value = FNY6dqr3br.Sum((FoundationScanRow x) => x.Count);
			double value2 = FNY6dqr3br.Sum((FoundationScanRow x) => x.RawVolume);
			totalCountTextBlock.Text = $"Tong so luong: {value}";
			totalVolumeTextBlock.Text = $"Tong khoi luong: {value2:F3} m3";
		}
		catch (Exception ex)
		{
			MessageBox.Show("Da xay ra loi:" + Environment.NewLine + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
			Close();
		}
	}

	private List<FoundationScanRow> fBk6EeKZCy(IReadOnlyList<Element> ireadOnlyList_1)
	{
		Dictionary<(string, string, string, string, string, string), SJiiHOTuMLXEcGAfTpXJ> dictionary = new Dictionary<(string, string, string, string, string, string), SJiiHOTuMLXEcGAfTpXJ>();
		foreach (Element item in ireadOnlyList_1)
		{
			Parameter parameter = item.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			string text = ((parameter != null && parameter.HasValue) ? parameter.AsString() : "N/A");
			string text2 = "N/A";
			ElementId elementId = item.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM)?.AsElementId();
			if ((object)elementId != null && elementId.bqynAg4Pog4() != -1)
			{
				Element element = pFo6FTpqQI.GetElement(elementId);
				if (element != null)
				{
					text2 = element.Name;
				}
			}
			Element element2 = pFo6FTpqQI.GetElement(item.GetTypeId());
			string text3 = "N/A";
			if (element2 != null)
			{
				Parameter parameter2 = element2.get_Parameter(BuiltInParameter.SYMBOL_NAME_PARAM);
				text3 = ((parameter2 != null && parameter2.HasValue) ? parameter2.AsString() : element2.Name);
			}
			Parameter parameter3 = item.LookupParameter("Width") ?? element2?.LookupParameter("Width");
			Parameter parameter4 = item.LookupParameter("Length") ?? element2?.LookupParameter("Length");
			object obj = item.LookupParameter("Thickness");
			if (obj == null)
			{
				obj = item.LookupParameter("Foundation Thickness");
				if (obj == null)
				{
					if (element2 != null)
					{
						obj = element2.LookupParameter("Thickness");
						if (obj != null)
						{
							goto IL_00c5;
						}
					}
					else
					{
						obj = null;
					}
					obj = element2?.LookupParameter("Foundation Thickness");
				}
			}
			goto IL_00c5;
			IL_00c5:
			double value = parameter3?.AsDouble() ?? 0.0;
			double value2 = parameter4?.AsDouble() ?? 0.0;
			double value3 = ((Parameter)obj)?.AsDouble() ?? 0.0;
			string text4 = UnitUtils.ConvertFromInternalUnits(value, UnitTypeId.Millimeters).ToString("F0", CultureInfo.InvariantCulture);
			string text5 = UnitUtils.ConvertFromInternalUnits(value2, UnitTypeId.Millimeters).ToString("F0", CultureInfo.InvariantCulture);
			string text6 = UnitUtils.ConvertFromInternalUnits(value3, UnitTypeId.Millimeters).ToString("F0", CultureInfo.InvariantCulture);
			double num = UnitUtils.ConvertFromInternalUnits(item.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED)?.AsDouble() ?? 0.0, UnitTypeId.CubicMeters);
			(string, string, string, string, string, string) key = (text, text3, text4, text5, text6, text2);
			if (!dictionary.TryGetValue(key, out var value4))
			{
				dictionary[key] = new SJiiHOTuMLXEcGAfTpXJ
				{
					Mark = text,
					TypeName = text3,
					Width = text4,
					Length = text5,
					Thickness = text6,
					Level = text2,
					Count = 1,
					RawVolume = num
				};
			}
			else
			{
				value4.Count++;
				value4.RawVolume += num;
			}
		}
		return dictionary.Values.Select((SJiiHOTuMLXEcGAfTpXJ g) => new FoundationScanRow
		{
			Mark = g.Mark,
			TypeName = g.TypeName,
			Width = g.Width,
			Length = g.Length,
			Thickness = g.Thickness,
			Level = g.Level,
			Count = g.Count,
			Volume = g.RawVolume.ToString("F3", CultureInfo.InvariantCulture),
			RawVolume = g.RawVolume
		}).ToList();
	}

	private void RRM64ZIssu(object sender, RoutedEventArgs e)
	{
		if (!FNY6dqr3br.Any())
		{
			MessageBox.Show("Khong co du lieu de xuat.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
			FileName = "Thong_ke_mong.csv",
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
			streamWriter.WriteLine("Mark,Type Name,Width (mm),Length (mm),Thickness (mm),Level,Count,Volume (m3)");
			foreach (FoundationScanRow item in FNY6dqr3br)
			{
				streamWriter.WriteLine($"\"{item.Mark}\",\"{item.TypeName}\",\"{item.Width}\",\"{item.Length}\",\"{item.Thickness}\",\"{item.Level}\",\"{item.Count}\",\"{item.Volume}\"");
			}
			int value = FNY6dqr3br.Sum((FoundationScanRow x) => x.Count);
			double value2 = FNY6dqr3br.Sum((FoundationScanRow x) => x.RawVolume);
			streamWriter.WriteLine();
			streamWriter.WriteLine($",,,,,,Tong so luong,{value}");
			streamWriter.WriteLine($",,,,,,Tong khoi luong (m3),{value2:F3}");
			MessageBox.Show("Xuat file thanh cong!" + Environment.NewLine + saveFileDialog.FileName, "Hoan tat", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Xuat file that bai:" + Environment.NewLine + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}


	[CompilerGenerated]
	private Element HyK6ow9fLN(ElementId elementId_0)
	{
		return pFo6FTpqQI.GetElement(elementId_0);
	}

	internal static bool JAHBH1hugCP8vhWdEpEa()
	{
		return tR4yY1huq39yVm1xEZPu == null;
	}
}

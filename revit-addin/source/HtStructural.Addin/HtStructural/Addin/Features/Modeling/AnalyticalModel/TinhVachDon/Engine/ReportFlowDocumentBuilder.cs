using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

internal static class ReportFlowDocumentBuilder
{
	private static readonly SolidColorBrush JwVNn1jWbeY;

	private static readonly SolidColorBrush Muted;

	private static readonly SolidColorBrush Accent;

	private static readonly SolidColorBrush xxfNn78HNNl;

	private static readonly SolidColorBrush RnRNnOSVokg;

	private static readonly SolidColorBrush xKONnq6hCWS;

	private static readonly SolidColorBrush IWgNngEMgip;

	internal static object wkcE276O96f3mM3AptXV;

	public static FlowDocument WUdNn2wEsPy(List<ReportBlock> list_0)
	{
		FlowDocument flowDocument = new FlowDocument
		{
			FontFamily = new FontFamily("Segoe UI"),
			FontSize = 13.0,
			Foreground = JwVNn1jWbeY,
			Background = Brushes.White,
			PagePadding = new Thickness(40.0, 32.0, 40.0, 32.0),
			ColumnWidth = double.PositiveInfinity,
			TextAlignment = TextAlignment.Left
		};
		if (list_0 != null)
		{
			foreach (ReportBlock item in list_0)
			{
				Block block = SMbNnfkyaMH(item);
				if (block != null)
				{
					flowDocument.Blocks.Add(block);
				}
			}
			return flowDocument;
		}
		return flowDocument;
	}

	private static Block SMbNnfkyaMH(ReportBlock reportBlock_0)
	{
		string kind = reportBlock_0.Kind;
		if (kind != null)
		{
			switch (kind.Length)
			{
			case 4:
				if (kind == "note")
				{
					Paragraph paragraph2 = WMANnyhJkN1("⚠ " + reportBlock_0.ContentStr, new Thickness(10.0, 6.0, 10.0, 6.0));
					paragraph2.Background = xKONnq6hCWS;
					paragraph2.FontSize = 12.0;
					return paragraph2;
				}
				break;
			case 2:
				switch (kind[1])
				{
				case '3':
					if (kind == "h3")
					{
						return o4KNnIUJ9q8(reportBlock_0.ContentStr, 14.0, JwVNn1jWbeY, new Thickness(0.0, 12.0, 0.0, 6.0), bool_0: false);
					}
					break;
				case '2':
					if (kind == "h2")
					{
						return o4KNnIUJ9q8(reportBlock_0.ContentStr, 16.0, Accent, new Thickness(0.0, 18.0, 0.0, 8.0), bool_0: true);
					}
					break;
				case '1':
					if (kind == "h1")
					{
						return o4KNnIUJ9q8(reportBlock_0.ContentStr, 20.0, Accent, new Thickness(0.0, 0.0, 0.0, 14.0), bool_0: true);
					}
					break;
				}
				break;
			case 7:
			{
				char c = kind[0];
				if (c != 'b')
				{
					if (c == 'f' && kind == "formula")
					{
						return new Paragraph(new Run(reportBlock_0.ContentStr ?? ""))
						{
							FontFamily = new FontFamily("Consolas"),
							FontSize = 11.5,
							Background = IWgNngEMgip,
							Padding = new Thickness(10.0, 8.0, 10.0, 8.0),
							Margin = new Thickness(0.0, 6.0, 0.0, 8.0),
							BorderBrush = xxfNn78HNNl,
							BorderThickness = new Thickness(1.0)
						};
					}
				}
				else if (kind == "bullets")
				{
					return X20NnWyLpyA(reportBlock_0.ContentList);
				}
				break;
			}
			case 1:
				if (kind == "p")
				{
					return WMANnyhJkN1(reportBlock_0.ContentStr, new Thickness(0.0, 0.0, 0.0, 6.0));
				}
				break;
			case 5:
				if (kind == "table")
				{
					return iYMNn8WYeUY(reportBlock_0.ContentTable);
				}
				break;
			case 3:
			{
				char c = kind[0];
				if (c != 'f')
				{
					if (c == 'r' && kind == "ref")
					{
						Paragraph paragraph = WMANnyhJkN1(reportBlock_0.ContentStr, new Thickness(0.0, 0.0, 0.0, 6.0));
						paragraph.FontSize = 11.0;
						paragraph.Foreground = Muted;
						paragraph.FontStyle = FontStyles.Italic;
						return paragraph;
					}
				}
				else if (kind == "fig")
				{
					return zcnNn5bw9DQ(reportBlock_0.Base64Image);
				}
				break;
			}
			}
		}
		return null;
	}

	private static Paragraph o4KNnIUJ9q8(string string_0, double double_0, Brush brush_0, Thickness thickness_0, bool bool_0)
	{
		Paragraph paragraph = new Paragraph(new Run(string_0 ?? ""))
		{
			FontSize = double_0,
			FontWeight = FontWeights.Bold,
			Foreground = brush_0,
			Margin = thickness_0
		};
		if (bool_0)
		{
			paragraph.BorderBrush = xxfNn78HNNl;
			paragraph.BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0);
			paragraph.Padding = new Thickness(0.0, 0.0, 0.0, 4.0);
		}
		return paragraph;
	}

	private static Paragraph WMANnyhJkN1(string string_0, Thickness thickness_0)
	{
		Paragraph paragraph = new Paragraph
		{
			Margin = thickness_0
		};
		foreach (Inline item in eZTNnSulKaU(string_0))
		{
			paragraph.Inlines.Add(item);
		}
		return paragraph;
	}

	private static IEnumerable<Inline> eZTNnSulKaU(string string_0)
	{
		string[] parts = (string_0 ?? "").Split(new string[1] { "**" }, StringSplitOptions.None);
		for (int i = 0; i < parts.Length; i++)
		{
			if (parts[i].Length != 0)
			{
				yield return (i % 2 != 0) ? new Run(parts[i])
				{
					FontWeight = FontWeights.Bold
				} : new Run(parts[i]);
			}
		}
	}

	private static Block X20NnWyLpyA(List<string> list_0)
	{
		List list = new List
		{
			MarkerStyle = TextMarkerStyle.Decimal,
			Margin = new Thickness(20.0, 4.0, 0.0, 8.0),
			Padding = new Thickness(0.0)
		};
		if (list_0 != null)
		{
			foreach (string item in list_0)
			{
				list.ListItems.Add(new ListItem(WMANnyhJkN1(item, new Thickness(0.0, 0.0, 0.0, 3.0))));
			}
		}
		return list;
	}

	private static Block iYMNn8WYeUY(ReportTable reportTable_0)
	{
		string QjnBKXQlOde = default(string);
		if (reportTable_0 != null)
		{
			Table table = new Table
			{
				CellSpacing = 0.0,
				Margin = new Thickness(0.0, 6.0, 0.0, 10.0),
				FontSize = 12.0
			};
			int num = reportTable_0.Head?.Count ?? 0;
			for (int i = 0; i < num; i++)
			{
				table.Columns.Add(new TableColumn());
			}
			QjnBKXQlOde = reportTable_0.Align ?? new string('l', num);
			TableRowGroup tableRowGroup = new TableRowGroup();
			TableRow tableRow = new TableRow();
			for (int j = 0; j < num; j++)
			{
				tableRow.Cells.Add(Cell(reportTable_0.Head[j], TVjNnuWGYx7(j), header: true));

			}
			tableRowGroup.Rows.Add(tableRow);
			table.RowGroups.Add(tableRowGroup);
			TableRowGroup tableRowGroup2 = new TableRowGroup();
			if (reportTable_0.Rows != null)
			{
				foreach (List<string> row in reportTable_0.Rows)
				{
					TableRow tableRow2 = new TableRow();
					for (int k = 0; k < num; k++)
					{
						tableRow2.Cells.Add(Cell((k >= row.Count) ? "" : row[k], TVjNnuWGYx7(k), header: false));
					}
					tableRowGroup2.Rows.Add(tableRow2);
				}
			}
			table.RowGroups.Add(tableRowGroup2);
			return table;
		}
		return null;
	
		TextAlignment TVjNnuWGYx7(int int_0)
				{
					return ((int_0 >= QjnBKXQlOde.Length) ? 'l' : QjnBKXQlOde[int_0]) switch
					{
						'r' => TextAlignment.Right, 
						'c' => TextAlignment.Center, 
						_ => TextAlignment.Left, 
					};
				}
	}

	private static TableCell Cell(string text, TextAlignment align, bool header)
	{
		Paragraph paragraph = new Paragraph(new Run(text ?? ""))
		{
			TextAlignment = align,
			Margin = new Thickness(0.0)
		};
		if (header)
		{
			paragraph.FontWeight = FontWeights.Bold;
		}
		return new TableCell(paragraph)
		{
			Padding = new Thickness(7.0, 4.0, 7.0, 4.0),
			BorderBrush = xxfNn78HNNl,
			BorderThickness = new Thickness(0.0, 0.0, 1.0, 1.0),
			Background = ((!header) ? Brushes.Transparent : RnRNnOSVokg)
		};
	}

	private static Block zcnNn5bw9DQ(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			try
			{
				byte[] buffer = Convert.FromBase64String(string_0);
				BitmapImage bitmapImage = new BitmapImage();
				using (MemoryStream streamSource = new MemoryStream(buffer))
				{
					bitmapImage.BeginInit();
					bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
					bitmapImage.StreamSource = streamSource;
					bitmapImage.EndInit();
				}
				((Freezable)bitmapImage).Freeze();
				return new BlockUIContainer(new Image
				{
					Source = bitmapImage,
					Stretch = Stretch.Uniform,
					MaxWidth = bitmapImage.PixelWidth,
					HorizontalAlignment = HorizontalAlignment.Left
				})
				{
					Margin = new Thickness(0.0, 8.0, 0.0, 12.0)
				};
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	static ReportFlowDocumentBuilder()
	{
		JwVNn1jWbeY = new SolidColorBrush(Color.FromRgb(26, 28, 36));
		Muted = new SolidColorBrush(Color.FromRgb(102, 110, 122));
		Accent = new SolidColorBrush(Color.FromRgb(15, 98, 142));
		xxfNn78HNNl = new SolidColorBrush(Color.FromRgb(208, 215, 221));
		RnRNnOSVokg = new SolidColorBrush(Color.FromRgb(238, 243, 247));
		xKONnq6hCWS = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 246, 221));
		IWgNngEMgip = new SolidColorBrush(Color.FromRgb(246, 248, 250));
	}

	internal static bool Qd9s606Oxihj3iLb2Euj()
	{
		return wkcE276O96f3mM3AptXV == null;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

using Geometry = System.Windows.Media.Geometry;

internal static class HtmlFlowDocumentBuilder
{
	private static readonly object NbhxmDJ8raK;

	private static readonly Brush PQFxmb3rqyk;

	private static readonly Brush PMHxmv1nrqn;

	private static readonly Brush pT0xmBBP2M8;

	private static readonly Brush gIJxmGFObHu;

	private static readonly Brush GfWxmhGQYsC;

	private static readonly Brush wOAxmwrXfXg;

	private static readonly Brush rG6xmQ03Jc5;

	private static readonly Brush Blue;

	private static readonly Brush Red;

	private static readonly Brush TEuxm63ERf8;

	private static readonly Brush OeHxmrt72TK;

	private static readonly Brush WMMxmX301dM;

	private static readonly Brush zcGxm0m2aVo;

	private static readonly Brush ybixm2vt9Ld;

	private static object e5ZOj46irsbrJvCQsfZV;

	public static FlowDocument cdUxmll6w4m(string? html)
	{
		FlowDocument flowDocument = new FlowDocument
		{
			FontFamily = new FontFamily("Segoe UI, Arial"),
			FontSize = 13.0,
			Foreground = PMHxmv1nrqn,
			Background = Hex("#E2E8F0"),
			PagePadding = new Thickness(24.0, 20.0, 24.0, 24.0),
			ColumnWidth = double.PositiveInfinity,
			LineHeight = double.NaN,
			TextAlignment = TextAlignment.Left
		};
		if (string.IsNullOrWhiteSpace(html))
		{
			flowDocument.Blocks.Add(new Paragraph(new Run("Chưa có nội dung thuyết minh. Nhấn 'Tính toán' rồi 'Làm mới'."))
			{
				Foreground = pT0xmBBP2M8
			});
			return flowDocument;
		}
		try
		{
			foreach (XNode item in XElement.Parse("<root>" + BbDxmMlwbsV(html) + "</root>").Nodes())
			{
				IXoxmmXGCnY(flowDocument.Blocks, item);
			}
		}
		catch (Exception ex)
		{
			flowDocument.Blocks.Add(new Paragraph(new Run("Không dựng được bố cục thuyết minh: " + ex.Message))
			{
				Foreground = Red
			});
			flowDocument.Blocks.Add(new Paragraph(new Run(s1axm9Q8KX3(html))));
		}
		return flowDocument;
	}

	private static string BbDxmMlwbsV(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "";
		}
		string text = string_0;
		int num = text.IndexOf("<body", StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			int num2 = text.IndexOf('>', num);
			int num3 = text.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
			if (num2 > 0 && num3 > num2)
			{
				text = text.Substring(num2 + 1, num3 - num2 - 1);
			}
		}
		text = Regex.Replace(text, "<style[^>]*>[\\s\\S]*?</style>", "", RegexOptions.IgnoreCase);
		text = Regex.Replace(text, "<script[^>]*>[\\s\\S]*?</script>", "", RegexOptions.IgnoreCase);
		text = text.Replace("&nbsp;", " ");
		text = Regex.Replace(text, "&(?!amp;|lt;|gt;|quot;|apos;)([a-zA-Z0-9]+);", (Match m) => WebUtility.HtmlDecode(m.Value));
		text = Regex.Replace(text, "<(br|hr|col)(\\s*[^/>]*)>", "<$1$2/>", RegexOptions.IgnoreCase);
		text = Regex.Replace(text, "<img(\\s*[^/>]*)(?<!/)>", "<img$1/>", RegexOptions.IgnoreCase);
		text = Regex.Replace(text, "&(?!#(?:[0-9]+|[xX][0-9a-fA-F]+);|amp;|lt;|gt;|quot;|apos;)", "&amp;");
		return Regex.Replace(text, "<(?![a-zA-Z/!?])", "&lt;");
	}

	private static string s1axm9Q8KX3(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "";
		}
		string text = Regex.Replace(Regex.Replace(string_0, "<style[^>]*>[\\s\\S]*?</style>", "", RegexOptions.IgnoreCase), "<script[^>]*>[\\s\\S]*?</script>", "", RegexOptions.IgnoreCase);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		string text2 = text;
		foreach (char c in text2)
		{
			switch (c)
			{
			case '>':
				flag = false;
				continue;
			case '<':
				flag = true;
				continue;
			}
			if (!flag)
			{
				stringBuilder.Append(c);
			}
		}
		return WebUtility.HtmlDecode(stringBuilder.ToString());
	}

	private static bool Aijxmx1WRQd(XContainer xcontainer_0)
	{
		foreach (XElement item in xcontainer_0.Elements())
		{
			string text = item.Name.LocalName.ToLowerInvariant();
			if (!(((string?)item.Attribute("class")) ?? "").Contains("val-box"))
			{
				switch (text)
				{
				case "table":
				case "p":
				case "h1":
				case "h2":
				case "h3":
				case "h4":
				case "svg":
				case "section":
				case "div":
					return true;
				}
			}
		}
		return false;
	}

	private static void IXoxmmXGCnY(TextElementCollection<Block> textElementCollection_0, object object_2)
	{
		if (object_2 is XText xText)
		{
			if (!string.IsNullOrWhiteSpace(xText.Value))
			{
				textElementCollection_0.Add(new Paragraph(new Run(o0Dxm3DCH1v(xText.Value))));
			}
		}
		else
		{
			if (!(object_2 is XElement xElement))
			{
				return;
			}
			string text = xElement.Name.LocalName.ToLowerInvariant();
			string text2 = ((string?)xElement.Attribute("class")) ?? "";
			string text3 = ((string?)xElement.Attribute("style")) ?? "";
			if (text != null)
			{
				switch (text.Length)
				{
				case 1:
					if (text == "p")
					{
						Paragraph paragraph4 = new Paragraph
						{
							Margin = new Thickness(0.0, 3.0, 0.0, 3.0)
						};
						if (text2.Contains("center") || text3.Contains("text-align: center"))
						{
							paragraph4.TextAlignment = TextAlignment.Center;
						}
						if (text2.Contains("small") || text3.Contains("font-size: 11px"))
						{
							paragraph4.FontSize = 11.0;
							paragraph4.Foreground = pT0xmBBP2M8;
						}
						pSgxmc1p0mt(paragraph4.Inlines, xElement.Nodes());
						textElementCollection_0.Add(paragraph4);
						return;
					}
					break;
				case 5:
					if (text == "table")
					{
						textElementCollection_0.Add(zScxmN4W9ws(xElement, text2.Contains("c")));
						return;
					}
					break;
				case 2:
					switch (text[1])
					{
					case '3':
						if (text == "h3")
						{
							textElementCollection_0.Add(M3hxmjkHyTl(xElement, 13.0, FontWeights.Bold, PQFxmb3rqyk, TextAlignment.Left, new Thickness(0.0, 6.0, 0.0, 4.0)));
							return;
						}
						break;
					case '4':
						if (text == "h4")
						{
							textElementCollection_0.Add(M3hxmjkHyTl(xElement, 12.5, FontWeights.Bold, Brushes.Black, TextAlignment.Left, new Thickness(0.0, 4.0, 0.0, 3.0)));
							return;
						}
						break;
					case '1':
						if (text == "h1")
						{
							textElementCollection_0.Add(M3hxmjkHyTl(xElement, 17.0, FontWeights.Bold, Brushes.Black, TextAlignment.Center, new Thickness(0.0, 4.0, 0.0, 2.0)));
							return;
						}
						break;
					case '2':
						if (text == "h2")
						{
							textElementCollection_0.Add(M3hxmjkHyTl(xElement, 13.5, FontWeights.Bold, Brushes.Black, TextAlignment.Left, new Thickness(0.0, 6.0, 0.0, 4.0)));
							return;
						}
						break;
					}
					break;
				case 3:
				{
					char c = text[0];
					if (c == 'd')
					{
						if (!(text == "div"))
						{
							break;
						}
						if (!text2.Contains("outer-border") && !text2.Contains("rsa-sheet"))
						{
							if (text2.Contains("pdf-page"))
							{
								foreach (XNode item in xElement.Nodes())
								{
									IXoxmmXGCnY(textElementCollection_0, item);
								}
								return;
							}
							if (!text2.Contains("math-expr") && (!text3.Contains("background: #f8fafc") || !text3.Contains("border: 1px solid")))
							{
								if (!text2.Contains("banner-box") && (!text3.Contains("border: 1px solid #000") || (!xElement.Value.Contains("BẢNG TÍNH TOÁN") && !text2.Contains("banner"))))
								{
									if (text2.Contains("mode-card"))
									{
										Section section = new Section
										{
											Margin = new Thickness(0.0, 4.0, 0.0, 10.0)
										};
										foreach (XNode item2 in xElement.Nodes())
										{
											IXoxmmXGCnY(section.Blocks, item2);
										}
										textElementCollection_0.Add(section);
										return;
									}
									if (text3.Contains("border: 1px solid #000") && xElement.Descendants().Any((XElement x) => x.Name.LocalName.Equals("svg", StringComparison.OrdinalIgnoreCase)))
									{
										Section section2 = new Section
										{
											Background = Brushes.White,
											BorderBrush = Brushes.Black,
											BorderThickness = new Thickness(1.0),
											Padding = new Thickness(8.0),
											Margin = new Thickness(0.0, 6.0, 0.0, 6.0)
										};
										foreach (XNode item3 in xElement.Nodes())
										{
											IXoxmmXGCnY(section2.Blocks, item3);
										}
										textElementCollection_0.Add(section2);
										return;
									}
									if (Aijxmx1WRQd(xElement))
									{
										if (text3.Contains("border:") || text3.Contains("background:"))
										{
											Section section3 = new Section
											{
												Padding = new Thickness(8.0),
												Margin = new Thickness(0.0, 4.0, 0.0, 6.0)
											};
											if (text3.Contains("border:"))
											{
												section3.BorderBrush = Brushes.Black;
												section3.BorderThickness = new Thickness(1.0);
											}
											if (text3.Contains("#f8fafc"))
											{
												section3.Background = Hex("#F8FAFC");
											}
											foreach (XNode item4 in xElement.Nodes())
											{
												IXoxmmXGCnY(section3.Blocks, item4);
											}
											textElementCollection_0.Add(section3);
											return;
										}
										{
											foreach (XNode item5 in xElement.Nodes())
											{
												IXoxmmXGCnY(textElementCollection_0, item5);
											}
											return;
										}
									}
									Paragraph paragraph = new Paragraph
									{
										Margin = new Thickness(0.0, 2.0, 0.0, 2.0)
									};
									if (text3.Contains("text-align: center") || text2.Contains("text-center"))
									{
										paragraph.TextAlignment = TextAlignment.Center;
									}
									else if (text3.Contains("text-align: right") || text2.Contains("text-right"))
									{
										paragraph.TextAlignment = TextAlignment.Right;
									}
									if (text3.Contains("font-weight: bold") || text2.Contains("font-bold") || text2.Contains("section-title") || xElement.Value.TrimStart().StartsWith("*"))
									{
										paragraph.FontWeight = FontWeights.Bold;
									}
									if (text3.Contains("font-style: italic") || text2.Contains("italic"))
									{
										paragraph.FontStyle = FontStyles.Italic;
									}
									if (text3.Contains("#b91c1c") || text3.Contains("color: red"))
									{
										paragraph.Foreground = Hex("#B91C1C");
									}
									else if (text3.Contains("#166534") || text3.Contains("#15803d"))
									{
										paragraph.Foreground = Hex("#15803D");
									}
									else if (text3.Contains("#64748b") || text3.Contains("#475569"))
									{
										paragraph.Foreground = Hex("#64748B");
									}
									if (text2.Contains("cell-green") || text3.Contains("#E2EFDA"))
									{
										paragraph.Background = Hex("#E2EFDA");
									}
									else if (text3.Contains("#f8fafc"))
									{
										paragraph.Background = Hex("#F8FAFC");
									}
									if (text3.Contains("border-bottom:"))
									{
										paragraph.BorderBrush = Brushes.Black;
										paragraph.BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0);
										paragraph.Padding = new Thickness(0.0, 0.0, 0.0, 2.0);
									}
									if (text3.Contains("border-top:"))
									{
										paragraph.BorderBrush = Brushes.Black;
										paragraph.BorderThickness = new Thickness(0.0, 1.0, 0.0, 0.0);
										paragraph.Padding = new Thickness(0.0, 2.0, 0.0, 0.0);
									}
									if (text3.Contains("16.5px") || text3.Contains("16px") || text3.Contains("18px"))
									{
										paragraph.FontSize = 15.5;
									}
									else if (!text3.Contains("14px") && !text3.Contains("15px"))
									{
										if (text3.Contains("11px") || text3.Contains("11.5px") || text3.Contains("10px"))
										{
											paragraph.FontSize = 11.5;
										}
										else if (text3.Contains("13px"))
										{
											paragraph.FontSize = 12.5;
										}
									}
									else
									{
										paragraph.FontSize = 13.5;
									}
									pSgxmc1p0mt(paragraph.Inlines, xElement.Nodes());
									textElementCollection_0.Add(paragraph);
									return;
								}
								if (!Aijxmx1WRQd(xElement))
								{
									Paragraph paragraph2 = new Paragraph
									{
										Background = Brushes.White,
										BorderBrush = Brushes.Black,
										BorderThickness = new Thickness(1.0),
										Padding = new Thickness(12.0, 8.0, 12.0, 8.0),
										Margin = new Thickness(0.0, 0.0, 0.0, 10.0),
										TextAlignment = TextAlignment.Center,
										FontWeight = FontWeights.Bold
									};
									pSgxmc1p0mt(paragraph2.Inlines, xElement.Nodes());
									textElementCollection_0.Add(paragraph2);
									return;
								}
								Section section4 = new Section
								{
									Background = Brushes.White,
									BorderBrush = Brushes.Black,
									BorderThickness = new Thickness(1.0),
									Padding = new Thickness(12.0, 8.0, 12.0, 8.0),
									Margin = new Thickness(0.0, 0.0, 0.0, 10.0),
									TextAlignment = TextAlignment.Center
								};
								foreach (XNode item6 in xElement.Nodes())
								{
									IXoxmmXGCnY(section4.Blocks, item6);
								}
								textElementCollection_0.Add(section4);
								return;
							}
							if (!Aijxmx1WRQd(xElement))
							{
								Paragraph paragraph3 = new Paragraph
								{
									Background = Hex("#F8FAFC"),
									BorderBrush = Hex("#CBD5E1"),
									BorderThickness = new Thickness(1.0),
									Padding = new Thickness(10.0, 6.0, 10.0, 6.0),
									Margin = new Thickness(0.0, 4.0, 0.0, 8.0),
									TextAlignment = (text3.Contains("text-align: center") ? TextAlignment.Center : TextAlignment.Left),
									FontWeight = ((!text3.Contains("font-weight: bold")) ? FontWeights.Normal : FontWeights.Bold)
								};
								if (!text3.Contains("font-size: 11px"))
								{
									if (text3.Contains("font-size: 12px"))
									{
										paragraph3.FontSize = 12.5;
									}
								}
								else
								{
									paragraph3.FontSize = 11.5;
								}
								pSgxmc1p0mt(paragraph3.Inlines, xElement.Nodes());
								textElementCollection_0.Add(paragraph3);
								return;
							}
							Section section5 = new Section
							{
								Background = Hex("#F8FAFC"),
								BorderBrush = Hex("#CBD5E1"),
								BorderThickness = new Thickness(1.0),
								Padding = new Thickness(10.0, 6.0, 10.0, 6.0),
								Margin = new Thickness(0.0, 4.0, 0.0, 8.0)
							};
							foreach (XNode item7 in xElement.Nodes())
							{
								IXoxmmXGCnY(section5.Blocks, item7);
							}
							textElementCollection_0.Add(section5);
							return;
						}
						Section section6 = new Section
						{
							Background = Brushes.White,
							BorderBrush = (text2.Contains("rsa-sheet") ? Hex("#CBD5E1") : Brushes.Black),
							BorderThickness = (text2.Contains("rsa-sheet") ? new Thickness(1.0) : new Thickness(1.5)),
							Padding = new Thickness(24.0, 20.0, 24.0, 20.0),
							Margin = new Thickness(12.0, 6.0, 12.0, 24.0)
						};
						foreach (XNode item8 in xElement.Nodes())
						{
							IXoxmmXGCnY(section6.Blocks, item8);
						}
						textElementCollection_0.Add(section6);
						return;
					}
					if (c == 's' && text == "svg")
					{
						Canvas canvas = j3XxmT7FZIU(xElement);
						if (canvas != null)
						{
							textElementCollection_0.Add(new BlockUIContainer(canvas)
							{
								Margin = new Thickness(0.0, 4.0, 0.0, 4.0)
							});
						}
						return;
					}
					break;
				}
				}
			}
			Paragraph paragraph5 = new Paragraph
			{
				Margin = new Thickness(0.0, 2.0, 0.0, 2.0)
			};
			pSgxmc1p0mt(paragraph5.Inlines, new XNode[1] { (XNode)object_2 });
			textElementCollection_0.Add(paragraph5);
		}
	}

	private static Paragraph M3hxmjkHyTl(XContainer xcontainer_0, double double_0, FontWeight fontWeight_0, Brush brush_12, TextAlignment textAlignment_0, Thickness thickness_0)
	{
		Paragraph paragraph = new Paragraph
		{
			FontSize = double_0,
			FontWeight = fontWeight_0,
			Foreground = brush_12,
			TextAlignment = textAlignment_0,
			Margin = thickness_0,
			KeepWithNext = true
		};
		pSgxmc1p0mt(paragraph.Inlines, xcontainer_0.Nodes());
		return paragraph;
	}

	private static Table zScxmN4W9ws(object object_2, bool bool_0)
	{
		string? obj = ((string?)((XElement)object_2).Attribute((XName?)"class")) ?? "";
		_ = (string?)((XElement)object_2).Attribute((XName?)"style");
		bool flag = obj.Contains("tbl-grid");
		Table table = new Table
		{
			CellSpacing = 0.0,
			Margin = new Thickness(0.0, 4.0, 0.0, 8.0),
			FontSize = 12.0
		};
		if (flag)
		{
			table.BorderBrush = Brushes.Black;
			table.BorderThickness = new Thickness(1.0, 1.0, 0.0, 0.0);
		}
		else
		{
			table.BorderThickness = new Thickness(0.0);
		}
		List<XElement> list = new List<XElement>();
		foreach (XElement item in ((XContainer)object_2).Elements())
		{
			switch (item.Name.LocalName.ToLowerInvariant())
			{
			case "tr":
				list.Add(item);
				break;
			case "tbody":
			case "thead":
			case "tfoot":
				foreach (XElement item2 in item.Elements())
				{
					if (item2.Name.LocalName.Equals("tr", StringComparison.OrdinalIgnoreCase))
					{
						list.Add(item2);
					}
				}
				break;
			}
		}
		TableRowGroup tableRowGroup = new TableRowGroup();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, GridLength> Sw6bPIsLcEk = new Dictionary<int, GridLength>();
		int num = 0;
		XElement xElement = ((XContainer)object_2).Elements().FirstOrDefault((XElement x) => x.Name.LocalName.Equals("colgroup", StringComparison.OrdinalIgnoreCase));
		if (xElement != null)
		{
			int num2 = 0;
			foreach (XElement item3 in from x in xElement.Elements()
				where x.Name.LocalName.Equals("col", StringComparison.OrdinalIgnoreCase)
				select x)
			{
				GridLength? gridLength = S0FxmRwx9Jx((string?)item3.Attribute("style"), (string?)item3.Attribute("width"));
				if (gridLength.HasValue)
				{
					Sw6bPIsLcEk[num2] = gridLength.Value;
				}
				num2++;
			}
		}
		foreach (XElement item4 in list)
		{
			string text = ((string?)item4.Attribute("class")) ?? "";
			string text2 = ((string?)item4.Attribute("style")) ?? "";
			bool flag2 = text.Contains("sum") || text2.Contains("background: #f8fafc") || item4.Value.Contains("TỔNG");
			TableRow tableRow = new TableRow();
			if (flag2)
			{
				tableRow.FontWeight = FontWeights.Bold;
				tableRow.Background = Hex("#F8FAFC");
			}
			int qnebPW3kppL = 0;
			foreach (XElement item5 in item4.Elements())
			{
				string text3 = item5.Name.LocalName.ToLowerInvariant();
				if (text3 != "td" && text3 != "th")
				{
					continue;
				}
				int value;
				for (; dictionary.TryGetValue(qnebPW3kppL, out value); qnebPW3kppL++)
				{
					if (value <= 0)
					{
						break;
					}
				}
				int num3 = LbGxmZ5BKjD((string?)item5.Attribute("colspan"), 1);
				int num4 = LbGxmZ5BKjD((string?)item5.Attribute("rowspan"), 1);
				string text4 = ((string?)item5.Attribute("class")) ?? "";
				string text5 = ((string?)item5.Attribute("style")) ?? "";
				bool flag3 = text3 == "th";
				if (num3 == 1 && !Sw6bPIsLcEk.ContainsKey(qnebPW3kppL))
				{
					GridLength? gridLength2 = S0FxmRwx9Jx(text5, (string?)item5.Attribute("width"));
					if (gridLength2.HasValue)
					{
						Sw6bPIsLcEk[qnebPW3kppL] = gridLength2.Value;
					}
				}
				TableCell tableCell;
				if (Aijxmx1WRQd(item5))
				{
					tableCell = new TableCell();
					foreach (XNode item6 in item5.Nodes())
					{
						IXoxmmXGCnY(tableCell.Blocks, item6);
					}
					if (tableCell.Blocks.Count == 0)
					{
						tableCell.Blocks.Add(new Paragraph());
					}
				}
				else
				{
					Paragraph paragraph = new Paragraph
					{
						Margin = new Thickness(0.0)
					};
					pSgxmc1p0mt(paragraph.Inlines, item5.Nodes());
					if ((flag3 | bool_0) || text4.Contains("text-center") || text5.Contains("text-align: center") || Enumerable.Contains(text4.Split(' '), "c"))
					{
						paragraph.TextAlignment = TextAlignment.Center;
					}
					else if (text4.Contains("text-right") || text5.Contains("text-align: right"))
					{
						paragraph.TextAlignment = TextAlignment.Right;
					}
					if ((flag3 || text4.Contains("font-bold") || text5.Contains("font-weight: bold") || Enumerable.Contains(text4.Split(' '), "b")) | flag2)
					{
						paragraph.FontWeight = FontWeights.Bold;
					}
					if (text4.Contains("text-red") || text5.Contains("#b91c1c") || text5.Contains("color: red") || Enumerable.Contains(text4.Split(' '), "r"))
					{
						paragraph.Foreground = Hex("#B91C1C");
					}
					else if (text5.Contains("#166534") || text5.Contains("#15803d"))
					{
						paragraph.Foreground = Hex("#15803D");
					}
					tableCell = new TableCell(paragraph);
				}
				tableCell.ColumnSpan = num3;
				tableCell.RowSpan = num4;
				if (text5.Contains("padding: 0") || text5.Contains("padding:0"))
				{
					double left = (text5.Contains("padding-left") ? 6 : 0);
					double right = (text5.Contains("padding-right") ? 6 : 0);
					tableCell.Padding = new Thickness(left, 0.0, right, 0.0);
				}
				else
				{
					tableCell.Padding = ((!flag) ? new Thickness(3.0, 2.0, 3.0, 2.0) : new Thickness(5.0, 3.5, 5.0, 3.5));
				}
				if (flag)
				{
					tableCell.BorderBrush = Brushes.Black;
					tableCell.BorderThickness = new Thickness(0.0, 0.0, 1.0, 1.0);
				}
				else
				{
					tableCell.BorderThickness = new Thickness(0.0);
				}
				if (!flag3)
				{
					if (!text4.Contains("cell-green") && !text5.Contains("#E2EFDA"))
					{
						if (text5.Contains("#f8fafc"))
						{
							tableCell.Background = Hex("#F8FAFC");
						}
					}
					else
					{
						tableCell.Background = Hex("#E2EFDA");
					}
				}
				else
				{
					tableCell.Background = Hex("#DCE6F1");
					tableCell.FontWeight = FontWeights.Bold;
				}
				tableRow.Cells.Add(tableCell);
				if (num4 > 1)
				{
					for (int num5 = 0; num5 < num3; num5++)
					{
						dictionary[qnebPW3kppL + num5] = num4 - 1;
					}
				}
				qnebPW3kppL += num3;
			}
			num = Math.Max(num, qnebPW3kppL + Enumerable.Count(dictionary, (KeyValuePair<int, int> kv) => kv.Key >= qnebPW3kppL && kv.Value > 0));
			foreach (int item7 in dictionary.Keys.ToList())
			{
				if (dictionary[item7] > 0)
				{
					dictionary[item7]--;
				}
			}
			tableRowGroup.Rows.Add(tableRow);
		}
		int num6 = Math.Max(1, num);
		bool flag4 = Sw6bPIsLcEk.Values.Any((GridLength v) => v.GridUnitType == GridUnitType.Star);
		for (int num7 = 0; num7 < num6; num7++)
		{
			if (Sw6bPIsLcEk.TryGetValue(num7, out var value2))
			{
				table.Columns.Add(new TableColumn
				{
					Width = value2
				});
			}
			else if (flag4)
			{
				double num8 = Sw6bPIsLcEk.Values.Where((GridLength v) => v.GridUnitType == GridUnitType.Star).Sum((GridLength v) => v.Value);
				int val = Enumerable.Range(0, num6).Count((int c) => !Sw6bPIsLcEk.ContainsKey(c));
				double value3 = Math.Max(1.0, (100.0 - num8) / (double)Math.Max(1, val));
				table.Columns.Add(new TableColumn
				{
					Width = new GridLength(value3, GridUnitType.Star)
				});
			}
			else
			{
				table.Columns.Add(new TableColumn());
			}
		}
		table.RowGroups.Add(tableRowGroup);
		return table;
	}

	private static void pSgxmc1p0mt(TextElementCollection<Inline> textElementCollection_0, IEnumerable<XNode> ienumerable_0)
	{
		foreach (XNode item in ienumerable_0)
		{
			if (!(item is XText xText))
			{
				if (!(item is XElement xElement))
				{
					continue;
				}
				string text = xElement.Name.LocalName.ToLowerInvariant();
				string text2 = ((string?)xElement.Attribute("class")) ?? "";
				string text3 = ((string?)xElement.Attribute("style")) ?? "";
				if (text2.Contains("val-box") || (text2.Contains("cell-green") && text3.Contains("border")))
				{
					Border border = new Border
					{
						BorderBrush = Brushes.Black,
						BorderThickness = new Thickness(1.0),
						Background = Hex("#E2EFDA"),
						Padding = new Thickness(5.0, 1.0, 5.0, 1.0),
						Margin = new Thickness(2.0, 0.0, 4.0, 0.0),
						CornerRadius = new CornerRadius(1.0)
					};
					TextBlock textBlock = new TextBlock
					{
						FontFamily = new FontFamily("Segoe UI, Arial"),
						FontSize = 11.5,
						FontWeight = FontWeights.Medium,
						Foreground = Brushes.Black,
						VerticalAlignment = VerticalAlignment.Center
					};
					pSgxmc1p0mt(textBlock.Inlines, xElement.Nodes());
					border.Child = textBlock;
					textElementCollection_0.Add(new InlineUIContainer(border)
					{
						BaselineAlignment = BaselineAlignment.Center
					});
					continue;
				}
				if (text != null)
				{
					Bold bold;
					Italic italic;
					switch (text.Length)
					{
					case 6:
						if (!(text == "strong"))
						{
							break;
						}
						goto IL_0258;
					case 1:
					{
						char c = text[0];
						if (c == 'b')
						{
							goto IL_0258;
						}
						if (c != 'i')
						{
							break;
						}
						goto IL_02f6;
					}
					case 2:
					{
						char c = text[0];
						if (c == 'b')
						{
							if (text == "br")
							{
								textElementCollection_0.Add(new LineBreak());
								continue;
							}
							break;
						}
						if (c != 'e' || !(text == "em"))
						{
							break;
						}
						goto IL_02f6;
					}
					case 3:
					{
						char c = text[2];
						if (c == 'b')
						{
							if (text == "sub")
							{
								Span span2 = new Span
								{
									BaselineAlignment = BaselineAlignment.Subscript,
									FontSize = 9.5
								};
								pSgxmc1p0mt(span2.Inlines, xElement.Nodes());
								textElementCollection_0.Add(span2);
								continue;
							}
						}
						else if (c == 'g')
						{
							if (text == "svg")
							{
								Canvas canvas = j3XxmT7FZIU(xElement);
								if (canvas != null)
								{
									textElementCollection_0.Add(new InlineUIContainer(canvas));
								}
								continue;
							}
						}
						else if (c == 'p' && text == "sup")
						{
							Span span3 = new Span
							{
								BaselineAlignment = BaselineAlignment.Superscript,
								FontSize = 9.5
							};
							pSgxmc1p0mt(span3.Inlines, xElement.Nodes());
							textElementCollection_0.Add(span3);
							continue;
						}
						break;
					}
					case 4:
						{
							if (text == "span")
							{
								Span span = new Span();
								string[] source = text2.Split(' ');
								if (Enumerable.Contains(source, "b") || text3.Contains("font-weight: bold"))
								{
									span.FontWeight = FontWeights.Bold;
								}
								if (Enumerable.Contains(source, "r") || text3.Contains("#b91c1c") || text3.Contains("color: red"))
								{
									span.FontWeight = FontWeights.Bold;
									span.Foreground = Hex("#B91C1C");
								}
								if (text3.Contains("#15803d") || text3.Contains("#166534") || text2.Contains("text-emerald"))
								{
									span.FontWeight = FontWeights.Bold;
									span.Foreground = Hex("#15803D");
								}
								if (text3.Contains("#64748b"))
								{
									span.Foreground = Hex("#64748B");
								}
								if (Enumerable.Contains(source, "ref"))
								{
									span.FontStyle = FontStyles.Italic;
									span.Foreground = ybixm2vt9Ld;
									span.FontSize = 11.5;
								}
								pSgxmc1p0mt(span.Inlines, xElement.Nodes());
								textElementCollection_0.Add(span);
								continue;
							}
							break;
						}
						IL_0258:
						bold = new Bold();
						if (text2.Contains("t"))
						{
							bold.Foreground = zcGxm0m2aVo;
						}
						if (text3.Contains("#15803d") || text3.Contains("#166534"))
						{
							bold.Foreground = Hex("#15803D");
						}
						if (text3.Contains("#b91c1c") || text3.Contains("color: red"))
						{
							bold.Foreground = Hex("#B91C1C");
						}
						pSgxmc1p0mt(bold.Inlines, xElement.Nodes());
						textElementCollection_0.Add(bold);
						continue;
						IL_02f6:
						italic = new Italic();
						if (text3.Contains("#64748b"))
						{
							italic.Foreground = Hex("#64748B");
						}
						pSgxmc1p0mt(italic.Inlines, xElement.Nodes());
						textElementCollection_0.Add(italic);
						continue;
					}
				}
				pSgxmc1p0mt(textElementCollection_0, xElement.Nodes());
			}
			else
			{
				textElementCollection_0.Add(new Run(o0Dxm3DCH1v(xText.Value)));
			}
		}
	}

	private static Canvas? j3XxmT7FZIU(object object_2)
	{
		//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		double num = bJ4xmPyTIMT((string?)((XElement)object_2).Attribute((XName?)"width"), 680.0);
		double num2 = bJ4xmPyTIMT((string?)((XElement)object_2).Attribute((XName?)"height"), 260.0);
		string text = (string?)((XElement)object_2).Attribute((XName?)"viewBox");
		if (!string.IsNullOrWhiteSpace(text))
		{
			string[] array = text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 4)
			{
				num = bJ4xmPyTIMT(array[2], num);
				num2 = bJ4xmPyTIMT(array[3], num2);
			}
		}
		Canvas canvas = new Canvas
		{
			Width = num,
			Height = num2,
			Background = Brushes.White,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		FontFamily fontFamily = new FontFamily("Arial");
		foreach (XElement item in ((XContainer)object_2).Elements())
		{
			string text2 = item.Name.LocalName.ToLowerInvariant();
			if (text2 == "defs")
			{
				continue;
			}
			Brush brush = Hex(((string?)item.Attribute("stroke")) ?? "#000000");
			double num3 = bJ4xmPyTIMT((string?)item.Attribute("stroke-width"), 1.0);
			DoubleCollection strokeDashArray = AWvxmJTwQIC((string?)item.Attribute("stroke-dasharray"), num3);
			switch (text2)
			{
			case "polyline":
			{
				PointCollection pointCollection = new PointCollection();
				string[] array2 = (((string?)item.Attribute("points")) ?? "").Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array2.Length; i++)
				{
					string[] array3 = array2[i].Split(',');
					if (array3.Length == 2)
					{
						pointCollection.Add(new Point(bJ4xmPyTIMT(array3[0], 0.0), bJ4xmPyTIMT(array3[1], 0.0)));
					}
				}
				canvas.Children.Add(new Polyline
				{
					Points = pointCollection,
					Stroke = brush,
					StrokeThickness = num3,
					StrokeDashArray = strokeDashArray,
					Fill = null
				});
				break;
			}
			case "path":
			{
				string text5 = (string?)item.Attribute("d");
				if (!string.IsNullOrWhiteSpace(text5))
				{
					try
					{
						Geometry data = Geometry.Parse(text5);
						string text6 = (string?)item.Attribute("fill");
						Brush fill4 = ((string.IsNullOrEmpty(text6) || text6 == "none") ? Brushes.Transparent : Hex(text6));
						Path element3 = new Path
						{
							Data = data,
							Stroke = brush,
							StrokeThickness = num3,
							StrokeDashArray = strokeDashArray,
							Fill = fill4
						};
						canvas.Children.Add(element3);
					}
					catch
					{
					}
				}
				break;
			}
			case "line":
				canvas.Children.Add(new Line
				{
					X1 = bJ4xmPyTIMT((string?)item.Attribute("x1"), 0.0),
					Y1 = bJ4xmPyTIMT((string?)item.Attribute("y1"), 0.0),
					X2 = bJ4xmPyTIMT((string?)item.Attribute("x2"), 0.0),
					Y2 = bJ4xmPyTIMT((string?)item.Attribute("y2"), 0.0),
					Stroke = brush,
					StrokeThickness = num3,
					StrokeDashArray = strokeDashArray
				});
				break;
			case "rect":
			{
				double length = bJ4xmPyTIMT((string?)item.Attribute("x"), 0.0);
				double length2 = bJ4xmPyTIMT((string?)item.Attribute("y"), 0.0);
				double width = bJ4xmPyTIMT((string?)item.Attribute("width"), 0.0);
				double height = bJ4xmPyTIMT((string?)item.Attribute("height"), 0.0);
				string text3 = (string?)item.Attribute("fill");
				Brush fill2 = ((string.IsNullOrEmpty(text3) || text3 == "none") ? Brushes.Transparent : Hex(text3));
				Rectangle element2 = new Rectangle
				{
					Width = width,
					Height = height,
					Stroke = (((string?)item.Attribute("stroke") == null) ? null : brush),
					StrokeThickness = num3,
					StrokeDashArray = strokeDashArray,
					Fill = fill2
				};
				Canvas.SetLeft(element2, length);
				Canvas.SetTop(element2, length2);
				canvas.Children.Add(element2);
				break;
			}
			case "text":
			{
				TextBlock textBlock = new TextBlock
				{
					Text = item.Value,
					FontFamily = fontFamily,
					FontSize = 11.0,
					Foreground = Hex(((string?)item.Attribute("fill")) ?? "#000000")
				};
				double num5 = bJ4xmPyTIMT((string?)item.Attribute("x"), 0.0) + bJ4xmPyTIMT((string?)item.Attribute("dx"), 0.0);
				double num6 = bJ4xmPyTIMT((string?)item.Attribute("y"), 0.0) + bJ4xmPyTIMT((string?)item.Attribute("dy"), 0.0);
				string text7 = ((string?)item.Attribute("text-anchor")) ?? "start";
				string text8 = ((string?)item.Attribute("dominant-baseline")) ?? "";
				textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Size desiredSize = textBlock.DesiredSize;
				double width2 = desiredSize.Width;
				desiredSize = textBlock.DesiredSize;
				double height2 = desiredSize.Height;
				if (text7 == "middle")
				{
					num5 -= width2 / 2.0;
				}
				else if (text7 == "end")
				{
					num5 -= width2;
				}
				num6 -= ((!(text8 == "middle")) ? (height2 * 0.8) : (height2 / 2.0));
				Canvas.SetLeft(textBlock, num5);
				Canvas.SetTop(textBlock, num6);
				canvas.Children.Add(textBlock);
				break;
			}
			case "polygon":
			{
				PointCollection pointCollection2 = new PointCollection();
				string[] array2 = (((string?)item.Attribute("points")) ?? "").Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array2.Length; i++)
				{
					string[] array4 = array2[i].Split(',');
					if (array4.Length == 2)
					{
						pointCollection2.Add(new Point(bJ4xmPyTIMT(array4[0], 0.0), bJ4xmPyTIMT(array4[1], 0.0)));
					}
				}
				string text4 = (string?)item.Attribute("fill");
				Brush fill3 = ((string.IsNullOrEmpty(text4) || text4 == "none") ? Brushes.Transparent : Hex(text4));
				canvas.Children.Add(new Polygon
				{
					Points = pointCollection2,
					Stroke = (((string?)item.Attribute("stroke") != null && (string?)item.Attribute("stroke") != "none") ? brush : null),
					StrokeThickness = num3,
					StrokeDashArray = strokeDashArray,
					Fill = fill3
				});
				break;
			}
			case "circle":
			{
				double num4 = bJ4xmPyTIMT((string?)item.Attribute("r"), 3.0);
				Brush fill = Hex(((string?)item.Attribute("fill")) ?? "#000000");
				Ellipse element = new Ellipse
				{
					Width = 2.0 * num4,
					Height = 2.0 * num4,
					Fill = fill
				};
				Canvas.SetLeft(element, bJ4xmPyTIMT((string?)item.Attribute("cx"), 0.0) - num4);
				Canvas.SetTop(element, bJ4xmPyTIMT((string?)item.Attribute("cy"), 0.0) - num4);
				canvas.Children.Add(element);
				break;
			}
			}
		}
		return canvas;
	}

	private static string o0Dxm3DCH1v(string string_0)
	{
		StringBuilder stringBuilder = new StringBuilder(string_0.Length);
		bool flag = false;
		foreach (char c in string_0)
		{
			if (c == '\r' || c == '\n' || c == '\t' || c == ' ')
			{
				if (!flag)
				{
					stringBuilder.Append(' ');
				}
				flag = true;
			}
			else
			{
				stringBuilder.Append(c);
				flag = false;
			}
		}
		return stringBuilder.ToString();
	}

	private static int LbGxmZ5BKjD(string? string_0, int int_0)
	{
		if (int.TryParse(string_0, NumberStyles.Integer, (IFormatProvider?)NbhxmDJ8raK, out var result))
		{
			return result;
		}
		return int_0;
	}

	private static double bJ4xmPyTIMT(string? string_0, double double_0)
	{
		if (!double.TryParse(string_0, NumberStyles.Float, (IFormatProvider?)NbhxmDJ8raK, out var result))
		{
			return double_0;
		}
		return result;
	}

	private static GridLength? S0FxmRwx9Jx(string? string_0, string? string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0, "width\\s*:\\s*([\\d\\.]+)(%|px|pt)?", RegexOptions.IgnoreCase);
			if (match.Success && double.TryParse(match.Groups[1].Value, NumberStyles.Float, (IFormatProvider?)NbhxmDJ8raK, out var result))
			{
				string text = match.Groups[2].Value.ToLowerInvariant();
				switch (text)
				{
				case "px":
				case "pt":
					return new GridLength(result, GridUnitType.Pixel);
				case "%":
					return new GridLength(result, GridUnitType.Star);
				default:
					if (!string.IsNullOrEmpty(text))
					{
						break;
					}
					goto case "px";
				}
			}
		}
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			string text2 = string_1.Trim();
			if (text2.EndsWith("%") && double.TryParse(text2.Substring(0, text2.Length - 1), NumberStyles.Float, (IFormatProvider?)NbhxmDJ8raK, out var result2))
			{
				return new GridLength(result2, GridUnitType.Star);
			}
			if (double.TryParse(text2.Replace("px", "").Trim(), NumberStyles.Float, (IFormatProvider?)NbhxmDJ8raK, out var result3))
			{
				return new GridLength(result3, GridUnitType.Pixel);
			}
		}
		return null;
	}

	private static DoubleCollection? AWvxmJTwQIC(string? string_0, double double_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		DoubleCollection doubleCollection = new DoubleCollection();
		string[] array = string_0.Split(new char[2] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
		foreach (string string_1 in array)
		{
			doubleCollection.Add(bJ4xmPyTIMT(string_1, 1.0) / Math.Max(double_0, 0.1));
		}
		return doubleCollection;
	}

	private static Brush Hex(string hex)
	{
		if (string.IsNullOrWhiteSpace(hex) || hex == "none")
		{
			return Brushes.Transparent;
		}
		if (hex.StartsWith("url(#barGrad)", StringComparison.OrdinalIgnoreCase))
		{
			return new SolidColorBrush(Color.FromRgb(252, 165, 165));
		}
		if (!hex.StartsWith("url(#shearGrad)", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Brush brush = (Brush)new BrushConverter().ConvertFromString(hex);
				if (((Freezable)brush).CanFreeze)
				{
					((Freezable)brush).Freeze();
				}
				return brush;
			}
			catch
			{
				return Brushes.Black;
			}
		}
		return new SolidColorBrush(Color.FromRgb(191, 219, 254));
	}

	static HtmlFlowDocumentBuilder()
	{
		NbhxmDJ8raK = CultureInfo.InvariantCulture;
		PQFxmb3rqyk = Hex("#1A3C6E");
		PMHxmv1nrqn = Hex("#222222");
		pT0xmBBP2M8 = Hex("#555555");
		gIJxmGFObHu = Hex("#9AA5B1");
		GfWxmhGQYsC = Hex("#DCE6F1");
		wOAxmwrXfXg = Hex("#F3F6FA");
		rG6xmQ03Jc5 = Hex("#FFF5D6");
		Blue = Hex("#0D47A1");
		Red = Hex("#B71C1C");
		TEuxm63ERf8 = Hex("#F7F9FC");
		OeHxmrt72TK = Hex("#FFF8E1");
		WMMxmX301dM = Hex("#F0C36D");
		zcGxm0m2aVo = Hex("#8A6D00");
		ybixm2vt9Ld = Hex("#666666");
	}

	internal static bool d8el8A6iXZQKSVptS5bB()
	{
		return e5ZOj46irsbrJvCQsfZV == null;
	}
}

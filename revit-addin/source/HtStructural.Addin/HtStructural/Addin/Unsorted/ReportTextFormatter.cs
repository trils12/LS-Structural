using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace HtStructural.Addin.Unsorted;

public static class ReportTextFormatter
{
	public static readonly DependencyProperty ReportTextProperty;

	private static readonly FontFamily iFJMSRH1aP;

	private static readonly SolidColorBrush qhKMWuat7i;

	private static readonly SolidColorBrush R7LM8jINP0;

	private static readonly SolidColorBrush KpwM5xH7YI;

	private static readonly SolidColorBrush SQNMuyMrJ2;

	private static readonly SolidColorBrush je1M1qZ6Ya;

	private static readonly SolidColorBrush mGhM7QUsN7;

	private static readonly SolidColorBrush PFrMOGLfnq;

	private static readonly SolidColorBrush WbPMqFk08P;

	private static readonly SolidColorBrush zfPMgVl1Gn;

	private static readonly SolidColorBrush pEPMaQPm8T;

	private static readonly SolidColorBrush shMMKsyUFQ;

	private static readonly SolidColorBrush DX7MEgU3Bm;

	private static readonly Regex sVwM4OStwP;

	private static object XBpsGBhIpDUMu7kMIKyw;

	public static string GetReportText(DependencyObject obj)
	{
		return (string)obj.GetValue(ReportTextProperty);
	}

	public static void SetReportText(DependencyObject obj, object value)
	{
		obj.SetValue(ReportTextProperty, value);
	}

	static ReportTextFormatter()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		ReportTextProperty = DependencyProperty.RegisterAttached("ReportText", typeof(string), typeof(ReportTextFormatter), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)pEWMfllIFO));
		iFJMSRH1aP = new FontFamily("Consolas, Courier New");
		qhKMWuat7i = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C9D1D9"));
		R7LM8jINP0 = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8B949E"));
		KpwM5xH7YI = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6E7681"));
		SQNMuyMrJ2 = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#58A6FF"));
		je1M1qZ6Ya = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#79C0FF"));
		mGhM7QUsN7 = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFCA28"));
		PFrMOGLfnq = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3FB950"));
		WbPMqFk08P = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F85149"));
		zfPMgVl1Gn = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFA657"));
		pEPMaQPm8T = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D2A8FF"));
		shMMKsyUFQ = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#79C0FF"));
		DX7MEgU3Bm = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCDCAA"));
		sVwM4OStwP = new Regex("(?<fail>\\b(KHÔNG ĐẠT|FAIL|Không đạt|Nguy hiểm|KHONG DAT)\\b)|(?<pass>\\b(ĐẠT|OK|Thỏa mãn|Thỏa|THỎA|DAT)\\b)|(?<ratio>\\b\\d+(\\.\\d+)?%)|(?<panel>\\b(Ô\\s*1A|Ô\\s*1B|Ô\\s*2|Ô\\s*3|Ô\\s*[A-D][0-9]?|[A-D][1-2]|Ô khống chế|Governing Check|Governing)\\b)|(?<std>\\b(TCVN\\s*5575:2024|TCVN\\s*5574:2018|TCVN\\s*2737:2023|Phụ lục\\s+[A-Z]|Mục\\s*\\d+(\\.\\d+)?|Điều\\s*\\d+(\\.\\d+)?|Bảng\\s*[A-Z0-9.]+)\\b)|(?<formula>(σ_max|q_max|q_min|q_d|x_lim|ξ_R|tp,req|t_p,req|t_req|M_max|M_Rd|γc|βf|βs|V_Rd|V_friction|V_key|V_bolt|hwf|hww|A_sa,req|Asa|P_max|F_preload|H_act|H_0|f_ba|R_ba|R_b|R_b,loc|min|max|Lan,req|Lan,act|Lan|L_a|σ_eq|σ_td|τ_wf|τ_ws|τ_ww)\\b|[≤≥√·±→])|(?<num>\\b-?\\d+(\\.\\d+)?\\s*(kNm/m|N·mm/mm|Nmm/mm|MPa|kNm|kN|mm²|cm²|mm)\\b)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
		((Freezable)qhKMWuat7i).Freeze();
		((Freezable)R7LM8jINP0).Freeze();
		((Freezable)KpwM5xH7YI).Freeze();
		((Freezable)SQNMuyMrJ2).Freeze();
		((Freezable)je1M1qZ6Ya).Freeze();
		((Freezable)mGhM7QUsN7).Freeze();
		((Freezable)PFrMOGLfnq).Freeze();
		((Freezable)WbPMqFk08P).Freeze();
		((Freezable)zfPMgVl1Gn).Freeze();
		((Freezable)pEPMaQPm8T).Freeze();
		((Freezable)shMMKsyUFQ).Freeze();
		((Freezable)DX7MEgU3Bm).Freeze();
	}

	private static void pEWMfllIFO(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is RichTextBox object_)
		{
			RTaMIeBLKi(object_, e.NewValue as string);
		}
	}

	private static void RTaMIeBLKi(object object_1, string string_0)
	{
		((RichTextBox)object_1).Document.Blocks.Clear();
		((RichTextBox)object_1).Document.PageWidth = 2500.0;
		((RichTextBox)object_1).Document.PagePadding = new Thickness(14.0, 12.0, 14.0, 12.0);
		((RichTextBox)object_1).Document.Background = Brushes.Transparent;
		((Control)object_1).FontFamily = iFJMSRH1aP;
		((RichTextBox)object_1).Document.FontFamily = iFJMSRH1aP;
		((RichTextBox)object_1).Document.FontSize = 12.0;
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		string[] array = string_0.Split(new string[2] { "\r\n", "\n" }, StringSplitOptions.None);
		foreach (string text in array)
		{
			Paragraph paragraph = new Paragraph
			{
				Margin = new Thickness(0.0),
				LineHeight = 19.0,
				FontFamily = iFJMSRH1aP,
				FontSize = 12.0
			};
			if (!string.IsNullOrWhiteSpace(text))
			{
				if (text.StartsWith("===") || text.StartsWith("---"))
				{
					paragraph.Inlines.Add(new Run(text)
					{
						Foreground = R7LM8jINP0
					});
					((RichTextBox)object_1).Document.Blocks.Add(paragraph);
				}
				else if (text.Contains("LIÊN KẾT CHÂN CỘT") || text.Contains("THUYET MINH") || text.Contains("THUYẾT MINH") || text.Contains("LIÊN KẾT") || text.Contains("LIEN KET"))
				{
					paragraph.Inlines.Add(new Run(text)
					{
						Foreground = SQNMuyMrJ2,
						FontWeight = FontWeights.Bold,
						FontSize = 13.5
					});
					((RichTextBox)object_1).Document.Blocks.Add(paragraph);
				}
				else if (text.StartsWith("A. ") || text.StartsWith("B. ") || text.StartsWith("C. ") || text.StartsWith("PHẦN A") || text.StartsWith("PHẦN B") || text.StartsWith("PHẦN C") || text.StartsWith("IV. KẾT LUẬN") || Regex.IsMatch(text, "^\\[[0-9]+\\]"))
				{
					SolidColorBrush foreground = ((!text.StartsWith("IV") && !text.StartsWith("B.") && !text.StartsWith("PHẦN B") && !text.Contains("BANG TONG HOP")) ? je1M1qZ6Ya : mGhM7QUsN7);
					paragraph.Inlines.Add(new Run(text)
					{
						Foreground = foreground,
						FontWeight = FontWeights.Bold,
						FontSize = 12.5
					});
					((RichTextBox)object_1).Document.Blocks.Add(paragraph);
				}
				else if ((text.Contains("STT") && (text.Contains("Nội dung") || text.Contains("Hạng mục") || text.Contains("Hang muc"))) || text.Contains("Mã ô") || text.Contains("| TT |") || text.Contains("| Tổ hợp |") || text.Contains("| To hop |"))
				{
					paragraph.Inlines.Add(new Run(text)
					{
						Foreground = mGhM7QUsN7,
						FontWeight = FontWeights.Bold
					});
					((RichTextBox)object_1).Document.Blocks.Add(paragraph);
				}
				else if (text.StartsWith("|--") || text.StartsWith("+--") || text.Contains("|---|") || text.Contains("+---+"))
				{
					paragraph.Inlines.Add(new Run(text)
					{
						Foreground = KpwM5xH7YI
					});
					((RichTextBox)object_1).Document.Blocks.Add(paragraph);
				}
				else if (!Regex.IsMatch(text, "^[0-9]+\\.\\s+BƯỚC\\s+[0-9]+:") && !Regex.IsMatch(text, "^[B|b]uoc\\s+[0-9]+:") && !Regex.IsMatch(text, "^[B|b]ước\\s+[0-9]+:") && !text.StartsWith("1. Vật liệu:") && !text.StartsWith("2. Tiết diện:") && !text.StartsWith("3. Nội lực ULS:") && !text.StartsWith("1. Tiêu chuẩn") && !text.StartsWith("2. Đặc tính") && !text.StartsWith("3. Kích thước") && !text.StartsWith("4. Nội lực"))
				{
					if (text.TrimStart().StartsWith("1.1 ") || text.TrimStart().StartsWith("1.2 ") || text.TrimStart().StartsWith("1.3 ") || text.TrimStart().StartsWith("1.4 ") || text.TrimStart().StartsWith("2.1 ") || text.TrimStart().StartsWith("2.2 "))
					{
						paragraph.Inlines.Add(new Run(text)
						{
							Foreground = je1M1qZ6Ya,
							FontWeight = FontWeights.SemiBold
						});
						((RichTextBox)object_1).Document.Blocks.Add(paragraph);
					}
					else if (text.TrimStart().StartsWith("- Công thức") || text.TrimStart().StartsWith("+ Công thức") || text.TrimStart().StartsWith("Cong thuc") || text.TrimStart().StartsWith("Công thức"))
					{
						J3aMydswjI(paragraph, text, pEPMaQPm8T, bool_0: true);
						((RichTextBox)object_1).Document.Blocks.Add(paragraph);
					}
					else if (text.TrimStart().StartsWith("- Diễn giải") || text.TrimStart().StartsWith("+ Diễn giải") || text.TrimStart().StartsWith("The so") || text.TrimStart().StartsWith("Thế số"))
					{
						J3aMydswjI(paragraph, text, DX7MEgU3Bm);
						((RichTextBox)object_1).Document.Blocks.Add(paragraph);
					}
					else if (text.TrimStart().StartsWith("- Kết quả") || text.TrimStart().StartsWith("+ Kết quả") || text.TrimStart().StartsWith("Ket qua") || text.TrimStart().StartsWith("Kết quả"))
					{
						J3aMydswjI(paragraph, text, je1M1qZ6Ya, bool_0: true);
						((RichTextBox)object_1).Document.Blocks.Add(paragraph);
					}
					else if (!text.StartsWith("KET LUAN TONG THE:") && !text.StartsWith("KẾT LUẬN TỔNG THỂ:"))
					{
						J3aMydswjI(paragraph, text);
						((RichTextBox)object_1).Document.Blocks.Add(paragraph);
					}
					else
					{
						J3aMydswjI(paragraph, text, mGhM7QUsN7, bool_0: true);
						((RichTextBox)object_1).Document.Blocks.Add(paragraph);
					}
				}
				else
				{
					paragraph.Inlines.Add(new Run(text)
					{
						Foreground = SQNMuyMrJ2,
						FontWeight = FontWeights.Bold
					});
					((RichTextBox)object_1).Document.Blocks.Add(paragraph);
				}
			}
			else
			{
				paragraph.Inlines.Add(new Run(""));
				((RichTextBox)object_1).Document.Blocks.Add(paragraph);
			}
		}
	}

	private static void J3aMydswjI(Paragraph paragraph_0, string string_0, SolidColorBrush solidColorBrush_12 = null, bool bool_0 = false)
	{
		int num = 0;
		MatchCollection matchCollection = sVwM4OStwP.Matches(string_0);
		SolidColorBrush foreground = solidColorBrush_12 ?? qhKMWuat7i;
		foreach (Match item in matchCollection)
		{
			if (item.Index > num)
			{
				string text = string_0.Substring(num, item.Index - num);
				paragraph_0.Inlines.Add(new Run(text)
				{
					Foreground = foreground,
					FontWeight = (bool_0 ? FontWeights.SemiBold : FontWeights.Normal)
				});
			}
			if (!item.Groups["fail"].Success)
			{
				if (!item.Groups["pass"].Success)
				{
					if (item.Groups["ratio"].Success)
					{
						if (!double.TryParse(item.Value.TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || result <= 100.0)
						{
							paragraph_0.Inlines.Add(new Run(item.Value)
							{
								Foreground = PFrMOGLfnq,
								FontWeight = FontWeights.SemiBold
							});
						}
						else
						{
							paragraph_0.Inlines.Add(new Run(item.Value)
							{
								Foreground = WbPMqFk08P,
								FontWeight = FontWeights.Bold
							});
						}
					}
					else if (item.Groups["panel"].Success)
					{
						paragraph_0.Inlines.Add(new Run(item.Value)
						{
							Foreground = zfPMgVl1Gn,
							FontWeight = FontWeights.Bold
						});
					}
					else if (!item.Groups["std"].Success)
					{
						if (item.Groups["formula"].Success)
						{
							paragraph_0.Inlines.Add(new Run(item.Value)
							{
								Foreground = shMMKsyUFQ,
								FontWeight = FontWeights.SemiBold
							});
						}
						else if (item.Groups["num"].Success)
						{
							paragraph_0.Inlines.Add(new Run(item.Value)
							{
								Foreground = DX7MEgU3Bm
							});
						}
						else
						{
							paragraph_0.Inlines.Add(new Run(item.Value)
							{
								Foreground = foreground,
								FontWeight = (bool_0 ? FontWeights.SemiBold : FontWeights.Normal)
							});
						}
					}
					else
					{
						paragraph_0.Inlines.Add(new Run(item.Value)
						{
							Foreground = pEPMaQPm8T
						});
					}
				}
				else
				{
					paragraph_0.Inlines.Add(new Run(item.Value)
					{
						Foreground = PFrMOGLfnq,
						FontWeight = FontWeights.Bold
					});
				}
			}
			else
			{
				paragraph_0.Inlines.Add(new Run(item.Value)
				{
					Foreground = WbPMqFk08P,
					FontWeight = FontWeights.Bold
				});
			}
			num = item.Index + item.Length;
		}
		if (num < string_0.Length)
		{
			string text2 = string_0.Substring(num);
			paragraph_0.Inlines.Add(new Run(text2)
			{
				Foreground = foreground,
				FontWeight = (bool_0 ? FontWeights.SemiBold : FontWeights.Normal)
			});
		}
		if (paragraph_0.Inlines.Count == 0)
		{
			paragraph_0.Inlines.Add(new Run(""));
		}
	}

	internal static bool kYgP94hItLsBPICqWiYY()
	{
		return XBpsGBhIpDUMu7kMIKyw == null;
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public static class RebarShapeFormatter
{
	private struct DjkpNn33aSnO00HxST9L
	{
		public string Text;

		public double Cx;

		public double Cy;

		public double jHN33KPUqP3;

		public double a3b33EqCLMU;
	}

	internal static object BfES08wiOkim8ZLRvbYu;

	public static double S8UsZuwgRj6(double double_0)
	{
		if (double_0 > 0.0)
		{
			return Math.Round(0.006165 * double_0 * double_0, 3, MidpointRounding.AwayFromZero);
		}
		return 0.0;
	}

	public static string voDsZ1Ajtcs(object object_1)
	{
		string text = ((string)(object_1 ?? "01")).Trim().ToUpperInvariant();
		if (text.StartsWith("HT_", StringComparison.Ordinal))
		{
			text = text.Substring(3);
		}
		if (text.StartsWith("M_", StringComparison.Ordinal))
		{
			text = text.Substring(2);
		}
		if (text.Length == 1 && char.IsDigit(text[0]))
		{
			text = "0" + text;
		}
		if (text != null)
		{
			int length = text.Length;
			if (length == 2)
			{
				switch (text[1])
				{
				case 'P':
					break;
				case 'S':
					goto IL_0088;
				case '0':
					goto IL_009b;
				case '9':
					goto IL_00e4;
				case '5':
					goto IL_0146;
				case '6':
					goto IL_0183;
				case '1':
					goto IL_01c5;
				case 'L':
					goto IL_01f6;
				case '7':
					goto IL_0209;
				case '4':
					goto IL_021c;
				case '3':
					goto IL_022f;
				case '2':
					goto IL_025c;
				default:
					goto IL_0272;
				}
				if (text == "SP")
				{
					goto IL_0086;
				}
			}
			else if (length == 3 && text == "KXD")
			{
				goto IL_0086;
			}
		}
		goto IL_0272;
		IL_00e4:
		if (text == "09")
		{
			goto IL_0086;
		}
		goto IL_0272;
		IL_009b:
		if (text == "10")
		{
			goto IL_0086;
		}
		goto IL_0272;
		IL_0183:
		if (text == "06" || text == "16")
		{
			goto IL_0086;
		}
		goto IL_0272;
		IL_0146:
		if (text == "05")
		{
			goto IL_0086;
		}
		goto IL_0272;
		IL_01c5:
		if (text == "01" || text == "11")
		{
			goto IL_0086;
		}
		goto IL_0272;
		IL_0272:
		return "01";
		IL_01f6:
		if (text == "CL")
		{
			goto IL_0086;
		}
		goto IL_0272;
		IL_0209:
		if (text == "07")
		{
			goto IL_0086;
		}
		goto IL_0272;
		IL_0086:
		return text;
		IL_021c:
		if (text == "04")
		{
			goto IL_0086;
		}
		goto IL_0272;
		IL_025c:
		switch (text)
		{
		case "02":
		case "12":
		case "22":
			break;
		default:
			goto IL_0272;
		}
		goto IL_0086;
		IL_022f:
		if (text == "03" || text == "T3")
		{
			goto IL_0086;
		}
		goto IL_0272;
		IL_0088:
		if (text == "CS")
		{
			goto IL_0086;
		}
		goto IL_0272;
	}

	private static double JemsZ7Yff13(double double_0, int int_0)
	{
		if (double_0 > 0.0)
		{
			if (int_0 > 1)
			{
				return Math.Round(double_0 / (double)int_0) * (double)int_0;
			}
			return Math.Round(double_0);
		}
		return 0.0;
	}

	private static string cSMsZO07ibK(string string_0, double double_0, int int_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0) || !(double_0 <= 0.0))
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				if (string_0.IndexOf('(') >= 0 || string_0.IndexOf('R') >= 0)
				{
					return string_0.Trim();
				}
				if (double.TryParse(string_0.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && result > 0.0)
				{
					return $"{JemsZ7Yff13(result, int_0):0}";
				}
				return string_0.Trim();
			}
			return $"{JemsZ7Yff13(double_0, int_0):0}";
		}
		return "";
	}

	public static string elnsZq2Geps(RebarScheduleRowItem rebarScheduleRowItem_0, int int_0 = 1, bool bool_0 = true)
	{
		if (rebarScheduleRowItem_0 == null)
		{
			return "";
		}
		string text = voDsZ1Ajtcs(rebarScheduleRowItem_0.ShapeCode);
		string text2 = cSMsZO07ibK(rebarScheduleRowItem_0.L1Text, rebarScheduleRowItem_0.L1Mm, int_0);
		string text3 = cSMsZO07ibK(rebarScheduleRowItem_0.L2Text, rebarScheduleRowItem_0.L2Mm, int_0);
		string text4 = cSMsZO07ibK(rebarScheduleRowItem_0.L3Text, rebarScheduleRowItem_0.L3Mm, int_0);
		string value = cSMsZO07ibK(rebarScheduleRowItem_0.L4Text, rebarScheduleRowItem_0.L4Mm, int_0);
		string text5 = cSMsZO07ibK(rebarScheduleRowItem_0.L5Text, rebarScheduleRowItem_0.L5Mm, int_0);
		string text6 = cSMsZO07ibK(rebarScheduleRowItem_0.GocText, 0.0, int_0);
		switch (text)
		{
		case "06":
		case "07":
		case "09":
			if (string.IsNullOrEmpty(text6))
			{
				return $"B={text2}, C={text3}, D={text4}";
			}
			return $"B={text2}, C={text3}, D={text4} ({text6})";
		case "03":
			if (!string.IsNullOrEmpty(text6))
			{
				return $"B={text2}, C={text3} ({text6})";
			}
			return "B=" + text2 + ", C=" + text3;
		case "16":
		{
			string text10 = ((!string.IsNullOrEmpty(text2)) ? text2 : text6);
			if (bool_0 && !string.IsNullOrEmpty(text10))
			{
				return $"A={text10}, B={text3}, C={((!string.IsNullOrEmpty(text4)) ? text4 : text10)}";
			}
			return "B=" + text3;
		}
		case "10":
		case "11":
		case "12":
			if (!string.IsNullOrEmpty(text6))
			{
				return $"A={text2}, B={text3}, C={text4}, D={value} ({text6})";
			}
			return $"A={text2}, B={text3}, C={text4}, D={value}";
		case "22":
		{
			XocsZgQqu7q(text2, text3, out var string_, out var string_2);
			string value2;
			if (string.IsNullOrEmpty(text6))
			{
				value2 = (string.IsNullOrEmpty(text5) ? text4 : text5);
			}
			else
			{
				value2 = text6;
			}
			if (bool_0 && !string.IsNullOrEmpty(value2))
			{
				return $"A={value2}, B={string_}, C={string_2}, D={string_}, E={string_2}";
			}
			return $"B={string_}, C={string_2}, D={string_}, E={string_2}";
		}
		case "04":
		case "05":
			return $"B={text2}, C={text3}, D={text4}";
		case "CS":
			if (string.IsNullOrEmpty(text3))
			{
				return "A=" + text2 + ", C=" + text4;
			}
			return $"A={text2}, B={text3}, C={text4}";
		case "02":
			return "B=" + text2 + ", C=" + text3;
		case "CL":
			return $"A={text2}, B={text3}, C={text4}, D={value}";
		case "KXD":
		{
			List<string> list = cfVsZaRpUwn(rebarScheduleRowItem_0, int_0);
			if (list.Count <= 0)
			{
				if (!string.IsNullOrEmpty(text3))
				{
					return "B=" + text2 + ", C=" + text3;
				}
				return $"B={JemsZ7Yff13(rebarScheduleRowItem_0.LengthMm, int_0):0}";
			}
			List<string> list2 = new List<string>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				string text8 = ((i >= 26) ? $"L{i + 1}" : ((char)(65 + i)).ToString());
				list2.Add(text8 + "=" + list[i]);
			}
			string text9 = string.Join(", ", list2);
			if (!string.IsNullOrEmpty(text6))
			{
				return text9 + " (" + text6 + ")";
			}
			return text9;
		}
		case "SP":
		{
			List<string> list3 = new List<string>();
			if (!string.IsNullOrEmpty(text2))
			{
				list3.Add("D=" + text2);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				list3.Add("a=" + text3);
			}
			if (!string.IsNullOrEmpty(text4))
			{
				list3.Add("H=" + text4);
			}
			if (!string.IsNullOrEmpty(text6))
			{
				list3.Add(text6);
			}
			if (list3.Count > 0)
			{
				return string.Join(", ", list3);
			}
			return $"L={JemsZ7Yff13(rebarScheduleRowItem_0.LengthMm, int_0):0}";
		}
		case "T3":
		{
			string value3;
			if (string.IsNullOrEmpty(text6))
			{
				value3 = ((!string.IsNullOrEmpty(text3)) ? text3 : text4);
			}
			else
			{
				value3 = text6;
			}
			string text7 = ((!string.IsNullOrEmpty(text2)) ? text2 : $"{JemsZ7Yff13(rebarScheduleRowItem_0.LengthMm, int_0):0}");
			if (bool_0 && !string.IsNullOrEmpty(value3))
			{
				return $"D={text7} ({value3})";
			}
			return "D=" + text7;
		}
		default:
			return text2;
		case "01":
			if (!string.IsNullOrEmpty(text2))
			{
				return "B=" + text2;
			}
			return $"B={JemsZ7Yff13(rebarScheduleRowItem_0.LengthMm, int_0):0}";
		}
	}

	private static void XocsZgQqu7q(string string_0, string string_1, out string string_2, out string string_3)
	{
		if (!double.TryParse(string_0, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !double.TryParse(string_1, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2) || !(result2 > result))
		{
			string_2 = (string.IsNullOrEmpty(string_0) ? string_1 : string_0);
			string_3 = (string.IsNullOrEmpty(string_1) ? string_0 : string_1);
		}
		else
		{
			string_2 = string_1;
			string_3 = string_0;
		}
	}

	private static List<string> cfVsZaRpUwn(RebarScheduleRowItem rebarScheduleRowItem_0, int int_0)
	{
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		if (rebarScheduleRowItem_0 != null)
		{
			if (rebarScheduleRowItem_0.CustomSegmentLengthsMm != null && rebarScheduleRowItem_0.CustomSegmentLengthsMm.Count > 0)
			{
				foreach (double item in rebarScheduleRowItem_0.CustomSegmentLengthsMm)
				{
					if (item > 0.5)
					{
						list.Add(cSMsZO07ibK(null, item, int_0));
					}
				}
				if (list.Count > 0)
				{
					return list;
				}
			}
			string[] array = new string[5] { rebarScheduleRowItem_0.L1Text, rebarScheduleRowItem_0.L2Text, rebarScheduleRowItem_0.L3Text, rebarScheduleRowItem_0.L4Text, rebarScheduleRowItem_0.L5Text };
			double[] array2 = new double[5] { rebarScheduleRowItem_0.L1Mm, rebarScheduleRowItem_0.L2Mm, rebarScheduleRowItem_0.L3Mm, rebarScheduleRowItem_0.L4Mm, rebarScheduleRowItem_0.L5Mm };
			for (int i = 0; i < array.Length; i++)
			{
				string text = cSMsZO07ibK(array[i], array2[i], int_0);
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
			}
			if (list.Count == 0 && rebarScheduleRowItem_0.CustomPreviewPoints != null && rebarScheduleRowItem_0.CustomPreviewPoints.Count >= 2)
			{
				for (int j = 0; j + 1 < rebarScheduleRowItem_0.CustomPreviewPoints.Count; j++)
				{
					Point val = rebarScheduleRowItem_0.CustomPreviewPoints[j + 1];
					double x = val.X;
					val = rebarScheduleRowItem_0.CustomPreviewPoints[j];
					double num = x - val.X;
					val = rebarScheduleRowItem_0.CustomPreviewPoints[j + 1];
					double y = val.Y;
					val = rebarScheduleRowItem_0.CustomPreviewPoints[j];
					double num2 = y - val.Y;
					double num3 = Math.Sqrt(num * num + num2 * num2);
					if (!(num3 < 5.0))
					{
						list.Add(cSMsZO07ibK(null, num3, int_0));
					}
				}
			}
			return list;
		}
		return list;
	}

	private static void CWxsZK4Z9w7(RebarScheduleRowItem rebarScheduleRowItem_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, int int_0, List<Point> list_0, List<DjkpNn33aSnO00HxST9L> list_1)
	{
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = cfVsZaRpUwn(rebarScheduleRowItem_0, int_0);
		if (list.Count == 0 && rebarScheduleRowItem_0.LengthMm > 0.0)
		{
			string text = cSMsZO07ibK(null, rebarScheduleRowItem_0.LengthMm, int_0);
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
		}
		double num = 0.5 * (double_3 + double_4);
		double num2 = 0.5 * (double_1 + double_2);
		if (list.Count > 1)
		{
			if (list.Count != 2)
			{
				if (list.Count != 3)
				{
					double num3 = double_1 + 0.36 * (double_2 - double_1);
					double num4 = double_1 + 0.64 * (double_2 - double_1);
					if (list.Count != 4)
					{
						double num5 = Math.Min(10.0, 0.35 * (double_4 - double_3));
						list_0.Add(new Point(num3, double_3 + num5));
						list_0.Add(new Point(double_1, double_3));
						list_0.Add(new Point(double_1, double_4));
						list_0.Add(new Point(double_2, double_4));
						list_0.Add(new Point(double_2, double_3));
						list_0.Add(new Point(num4, double_3 + num5));
						list_1.Add(new DjkpNn33aSnO00HxST9L
						{
							Text = list[0],
							Cx = 0.5 * (num3 + double_1),
							Cy = double_3 - double_5 * 0.6,
							jHN33KPUqP3 = 0.0,
							a3b33EqCLMU = 0.82
						});
						list_1.Add(new DjkpNn33aSnO00HxST9L
						{
							Text = list[1],
							Cx = double_1 - double_5,
							Cy = num,
							jHN33KPUqP3 = -90.0,
							a3b33EqCLMU = 0.82
						});
						list_1.Add(new DjkpNn33aSnO00HxST9L
						{
							Text = list[2],
							Cx = num2,
							Cy = double_4 + double_5 * 0.85,
							jHN33KPUqP3 = 0.0,
							a3b33EqCLMU = 0.82
						});
						list_1.Add(new DjkpNn33aSnO00HxST9L
						{
							Text = list[3],
							Cx = double_2 + double_5,
							Cy = num,
							jHN33KPUqP3 = 90.0,
							a3b33EqCLMU = 0.82
						});
						list_1.Add(new DjkpNn33aSnO00HxST9L
						{
							Text = list[4],
							Cx = 0.5 * (double_2 + num4),
							Cy = double_3 - double_5 * 0.6,
							jHN33KPUqP3 = 0.0,
							a3b33EqCLMU = 0.82
						});
					}
					else
					{
						list_0.Add(new Point(double_1, double_3));
						list_0.Add(new Point(double_1, num));
						list_0.Add(new Point(num2, num));
						list_0.Add(new Point(num2, double_4));
						list_0.Add(new Point(double_2, double_4));
						list_1.Add(new DjkpNn33aSnO00HxST9L
						{
							Text = list[0],
							Cx = double_1 - double_5,
							Cy = 0.5 * (double_3 + num),
							jHN33KPUqP3 = -90.0,
							a3b33EqCLMU = 0.84
						});
						list_1.Add(new DjkpNn33aSnO00HxST9L
						{
							Text = list[1],
							Cx = 0.5 * (double_1 + num2),
							Cy = num - double_5 * 0.72,
							jHN33KPUqP3 = 0.0,
							a3b33EqCLMU = 0.84
						});
						list_1.Add(new DjkpNn33aSnO00HxST9L
						{
							Text = list[2],
							Cx = num2 - double_5 * 0.8,
							Cy = 0.5 * (num + double_4),
							jHN33KPUqP3 = -90.0,
							a3b33EqCLMU = 0.84
						});
						list_1.Add(new DjkpNn33aSnO00HxST9L
						{
							Text = list[3],
							Cx = 0.5 * (num2 + double_2),
							Cy = double_4 + double_5 * 0.85,
							jHN33KPUqP3 = 0.0,
							a3b33EqCLMU = 0.84
						});
					}
				}
				else
				{
					list_0.Add(new Point(double_1, double_3));
					list_0.Add(new Point(double_1, double_4));
					list_0.Add(new Point(double_2, double_4));
					list_0.Add(new Point(double_2, double_3));
					list_1.Add(new DjkpNn33aSnO00HxST9L
					{
						Text = list[0],
						Cx = double_1 - double_5,
						Cy = num,
						jHN33KPUqP3 = -90.0,
						a3b33EqCLMU = 0.9
					});
					list_1.Add(new DjkpNn33aSnO00HxST9L
					{
						Text = list[1],
						Cx = num2,
						Cy = double_4 + double_5,
						jHN33KPUqP3 = 0.0,
						a3b33EqCLMU = 0.9
					});
					list_1.Add(new DjkpNn33aSnO00HxST9L
					{
						Text = list[2],
						Cx = double_2 + double_5,
						Cy = num,
						jHN33KPUqP3 = 90.0,
						a3b33EqCLMU = 0.9
					});
				}
			}
			else
			{
				list_0.Add(new Point(double_1, double_3));
				list_0.Add(new Point(double_1, double_4));
				list_0.Add(new Point(double_2, double_4));
				list_1.Add(new DjkpNn33aSnO00HxST9L
				{
					Text = list[0],
					Cx = double_1 - double_5,
					Cy = num,
					jHN33KPUqP3 = -90.0,
					a3b33EqCLMU = 0.92
				});
				list_1.Add(new DjkpNn33aSnO00HxST9L
				{
					Text = list[1],
					Cx = num2,
					Cy = double_4 + double_5,
					jHN33KPUqP3 = 0.0,
					a3b33EqCLMU = 0.92
				});
			}
		}
		else
		{
			list_0.Add(new Point(double_1, num));
			list_0.Add(new Point(double_2, num));
			string text2 = ((list.Count != 1) ? cSMsZO07ibK(null, rebarScheduleRowItem_0.LengthMm, int_0) : list[0]);
			if (!string.IsNullOrEmpty(text2))
			{
				list_1.Add(new DjkpNn33aSnO00HxST9L
				{
					Text = text2,
					Cx = double_0 * 0.5,
					Cy = num + double_5,
					jHN33KPUqP3 = 0.0,
					a3b33EqCLMU = 1.0
				});
			}
		}
	}

	private static void jfcsZE1oXhS(RebarScheduleRowItem rebarScheduleRowItem_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, int int_0, out List<Point> list_0, out List<DjkpNn33aSnO00HxST9L> list_1)
	{
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0999: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0747: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0755: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0814: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0861: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		list_0 = new List<Point>();
		list_1 = new List<DjkpNn33aSnO00HxST9L>();
		if (rebarScheduleRowItem_0 == null)
		{
			return;
		}
		if (rebarScheduleRowItem_0.CustomPreviewPoints != null && rebarScheduleRowItem_0.CustomPreviewPoints.Count >= 2)
		{
			Point item = rebarScheduleRowItem_0.CustomPreviewPoints[0];
			Point val = rebarScheduleRowItem_0.CustomPreviewPoints[rebarScheduleRowItem_0.CustomPreviewPoints.Count - 1];
			double num = Math.Sqrt((val.X - item.X) * (val.X - item.X) + (val.Y - item.Y) * (val.Y - item.Y));
			bool flag = rebarScheduleRowItem_0.CustomPreviewPoints.Count >= 4 && num < 5.0;
			List<Point> list = new List<Point> { item };
			for (int i = 1; i < rebarScheduleRowItem_0.CustomPreviewPoints.Count; i++)
			{
				Point val2 = list[list.Count - 1];
				Point item2 = rebarScheduleRowItem_0.CustomPreviewPoints[i];
				double num2 = item2.X - val2.X;
				double num3 = item2.Y - val2.Y;
				if (!(Math.Sqrt(num2 * num2 + num3 * num3) < 5.0))
				{
					list.Add(item2);
				}
			}
			Point val4;
			if (flag && list.Count >= 3)
			{
				Point val3 = list[list.Count - 1];
				double x = val3.X;
				val4 = list[0];
				double num4 = x - val4.X;
				double x2 = val3.X;
				val4 = list[0];
				double num5 = num4 * (x2 - val4.X);
				double y = val3.Y;
				val4 = list[0];
				double num6 = y - val4.Y;
				double y2 = val3.Y;
				val4 = list[0];
				if (Math.Sqrt(num5 + num6 * (y2 - val4.Y)) < 5.0)
				{
					list[list.Count - 1] = list[0];
				}
				else
				{
					list.Add(list[0]);
				}
			}
			if (list.Count > 2)
			{
				double num7 = Math.Cos(Math.PI / 72.0);
				List<Point> list2 = new List<Point> { list[0] };
				for (int j = 1; j + 1 < list.Count; j++)
				{
					Point val5 = list2[list2.Count - 1];
					Point item3 = list[j];
					Point val6 = list[j + 1];
					double num8 = item3.X - val5.X;
					double num9 = item3.Y - val5.Y;
					double num10 = val6.X - item3.X;
					double num11 = val6.Y - item3.Y;
					double num12 = Math.Sqrt(num8 * num8 + num9 * num9);
					double num13 = Math.Sqrt(num10 * num10 + num11 * num11);
					if (num12 < 5.0 || !(num13 >= 5.0) || !((num8 * num10 + num9 * num11) / (num12 * num13) >= num7))
					{
						list2.Add(item3);
					}
				}
				list2.Add(list[list.Count - 1]);
				list = list2;
			}
			if (list.Count < 2)
			{
				return;
			}
			int num14 = list.Count - 1;
			List<double> list3 = new List<double>(num14);
			List<Point> list4 = new List<Point>(num14);
			for (int k = 0; k < num14; k++)
			{
				val4 = list[k + 1];
				double x3 = val4.X;
				val4 = list[k];
				double num15 = x3 - val4.X;
				val4 = list[k + 1];
				double y3 = val4.Y;
				val4 = list[k];
				double num16 = y3 - val4.Y;
				double num17 = Math.Max(1.0, Math.Sqrt(num15 * num15 + num16 * num16));
				list3.Add(num17);
				list4.Add(new Point(num15 / num17, (0.0 - num16) / num17));
			}
			List<string> list5 = cfVsZaRpUwn(rebarScheduleRowItem_0, int_0);
			List<double> list6 = new List<double>(num14);
			List<string> list7 = new List<string>(num14);
			for (int l = 0; l < num14; l++)
			{
				string text = ((l >= list5.Count) ? cSMsZO07ibK(null, list3[l], int_0) : list5[l]);
				list7.Add(text);
				if (!double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
				{
					list6.Add(list3[l]);
				}
				else
				{
					list6.Add(result);
				}
			}
			double num18 = Math.Max(1.0, list6.Max());
			List<Point> list8 = new List<Point>(num14 + 1)
			{
				new Point(0.0, 0.0)
			};
			for (int m = 0; m < num14; m++)
			{
				double x4 = list6[m] / num18;
				double num19 = Math.Max(0.32, Math.Min(1.0, Math.Pow(x4, 0.5)));
				Point val7 = list8[list8.Count - 1];
				double x5 = val7.X;
				val4 = list4[m];
				double num20 = x5 + val4.X * num19;
				double y4 = val7.Y;
				val4 = list4[m];
				list8.Add(new Point(num20, y4 + val4.Y * num19));
			}
			if (flag && list8.Count >= 4)
			{
				val4 = list8[list8.Count - 1];
				double x6 = val4.X;
				val4 = list8[0];
				double num21 = x6 - val4.X;
				val4 = list8[list8.Count - 1];
				double y5 = val4.Y;
				val4 = list8[0];
				double num22 = y5 - val4.Y;
				for (int n = 1; n < list8.Count; n++)
				{
					double num23 = (double)n / (double)num14;
					int index = n;
					val4 = list8[n];
					double num24 = val4.X - num21 * num23;
					val4 = list8[n];
					list8[index] = new Point(num24, val4.Y - num22 * num23);
				}
				list8[list8.Count - 1] = list8[0];
			}
			double num25 = list8.Min((Point p) => p.X);
			double num26 = list8.Max((Point p) => p.X);
			double num27 = list8.Min((Point p) => p.Y);
			double num28 = list8.Max((Point p) => p.Y);
			double num29 = Math.Max(0.05, num26 - num25);
			double num30 = Math.Max(0.05, num28 - num27);
			double num31 = Math.Max(40.0, double_3 - double_2);
			double num32 = Math.Max(16.0, double_5 - double_4);
			double num33 = num31 / num29;
			double num34 = num32 / num30;
			for (int num35 = 0; num35 < list8.Count; num35++)
			{
				Point val8 = list8[num35];
				list_0.Add(new Point(double_2 + (val8.X - num25) * num33, double_4 + (val8.Y - num27) * num34));
			}
			double num36 = list_0.Average((Point p) => p.X);
			double double_8 = list_0.Average((Point p) => p.Y);
			double num37 = double_6 * 0.86;
			double a3b33EqCLMU = ((num14 >= 4) ? 0.84 : 0.88);
			for (int num38 = 0; num38 < num14; num38++)
			{
				string text2 = list7[num38];
				if (string.IsNullOrWhiteSpace(text2))
				{
					continue;
				}
				Point val9 = list_0[num38];
				Point val10 = list_0[num38 + 1];
				double num39 = val10.X - val9.X;
				double num40 = val10.Y - val9.Y;
				double num41 = Math.Max(1.0, Math.Sqrt(num39 * num39 + num40 * num40));
				double num42 = num39 / num41;
				double num43 = num40 / num41;
				double num44 = 0.5 * (val9.X + val10.X);
				double num45 = 0.5 * (val9.Y + val10.Y);
				Point val11 = new Point(0.0 - num43, num42);
				Point val12 = new Point(num43, 0.0 - num42);
				Point point_ = new Point(num44 + val11.X * num37, num45 + val11.Y * num37);
				Point point_2 = new Point(num44 + val12.X * num37, num45 + val12.Y * num37);
				double num46 = fedsZ4aLgjj(point_, num38, list_0, num36, double_8);
				double num47 = fedsZ4aLgjj(point_2, num38, list_0, num36, double_8);
				Point val13 = ((num46 < num47) ? val12 : val11);
				bool flag2 = Math.Abs(num40) > Math.Abs(num39) * 2.2;
				bool flag3 = Math.Abs(num39) > Math.Abs(num40) * 2.2;
				double num48 = 0.0;
				if (flag2)
				{
					bool flag4 = num44 <= num36;
					val13 = new Point(flag4 ? (-1.0) : 1.0, 0.0);
					num48 = (flag4 ? (-90.0) : 90.0);
				}
				else if (!flag3)
				{
					num48 = Math.Atan2(num40, num39) * 180.0 / Math.PI;
					if (!(num48 > 90.0))
					{
						if (num48 <= -90.0)
						{
							num48 += 180.0;
						}
					}
					else
					{
						num48 -= 180.0;
					}
				}
				else
				{
					num48 = 0.0;
				}
				double num49 = num44 + val13.X * num37;
				double num50 = num45 + val13.Y * num37;
				for (int num51 = 0; num51 < list_1.Count; num51++)
				{
					DjkpNn33aSnO00HxST9L djkpNn33aSnO00HxST9L = list_1[num51];
					double num52 = num49 - djkpNn33aSnO00HxST9L.Cx;
					double num53 = num50 - djkpNn33aSnO00HxST9L.Cy;
					double num54 = Math.Sqrt(num52 * num52 + num53 * num53);
					double num55 = double_7 * 1.35;
					if (!(num54 >= num55))
					{
						num49 += val13.X * (num55 - num54) * 0.65 + num42 * (double_7 * 0.35);
						num50 += val13.Y * (num55 - num54) * 0.65 + num43 * (double_7 * 0.35);
					}
				}
				double num56 = Math.Max(8.0, double_7 * 0.65);
				double num57 = Math.Max(6.0, double_7 * 0.52);
				num49 = Math.Max(num56, Math.Min(double_0 - num56, num49));
				num50 = Math.Max(num57, Math.Min(double_1 - num57, num50));
				list_1.Add(new DjkpNn33aSnO00HxST9L
				{
					Text = text2,
					Cx = num49,
					Cy = num50,
					jHN33KPUqP3 = num48,
					a3b33EqCLMU = a3b33EqCLMU
				});
			}
		}
		else
		{
			CWxsZK4Z9w7(rebarScheduleRowItem_0, double_0, double_2, double_3, double_4, double_5, double_6, int_0, list_0, list_1);
		}
	}

	private static double fedsZ4aLgjj(Point point_0, int int_0, List<Point> list_0, double double_0, double double_1)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		double num = 9999.0;
		for (int i = 0; i + 1 < list_0.Count; i++)
		{
			if (i != int_0)
			{
				double num2 = he1sZobYcCI(point_0, list_0[i], list_0[i + 1]);
				if (num2 < num)
				{
					num = num2;
				}
			}
		}
		double num3 = Math.Sqrt((point_0.X - double_0) * (point_0.X - double_0) + (point_0.Y - double_1) * (point_0.Y - double_1));
		return num * 2.0 + num3 * 0.35;
	}

	private static double he1sZobYcCI(Point point_0, Point point_1, Point point_2)
	{
		double num = point_2.X - point_1.X;
		double num2 = point_2.Y - point_1.Y;
		double num3 = num * num + num2 * num2;
		if (num3 > 1E-06)
		{
			double val = ((point_0.X - point_1.X) * num + (point_0.Y - point_1.Y) * num2) / num3;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num4 = point_1.X + val * num;
			double num5 = point_1.Y + val * num2;
			return Math.Sqrt((point_0.X - num4) * (point_0.X - num4) + (point_0.Y - num5) * (point_0.Y - num5));
		}
		return Math.Sqrt((point_0.X - point_1.X) * (point_0.X - point_1.X) + (point_0.Y - point_1.Y) * (point_0.Y - point_1.Y));
	}

	private static void BJnsZkBC566(double double_0, double double_1, out double double_2, out double double_3, double double_4, double double_5, double double_6)
	{
		double num = Math.Max(20.0, double_4 - double_6 * 2.0);
		double num2 = Math.Max(20.0, double_5 - double_6 * 2.0);
		double_2 = num / Math.Max(double_0, 1.0);
		double_3 = num2 / Math.Max(double_1, 1.0);
		double num3 = double_2 / Math.Max(double_3, 0.0001);
		double num4 = 0.25;
		if (num3 >= num4)
		{
			if (double_3 / Math.Max(double_2, 0.0001) < num4)
			{
				double_3 = double_2 * num4;
			}
		}
		else
		{
			double_2 = double_3 * num4;
		}
		double val = double_0 * double_2;
		double val2 = double_1 * double_3;
		double num5 = Math.Min(num / Math.Max(val, 1.0), num2 / Math.Max(val2, 1.0));
		double_2 *= num5;
		double_3 *= num5;
	}

	public static string uRCsZA1TllM(RebarScheduleRowItem rebarScheduleRowItem_0, RebarScheduleRenderOptions rebarScheduleRenderOptions_0 = null)
	{
		if (rebarScheduleRowItem_0 == null)
		{
			return string.Empty;
		}
		RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni9 = rebarScheduleRenderOptions_0 ?? new RebarScheduleRenderOptions();
		double num = Math.Max(120.0, yUQQUjscqjPVaXfUyni9.ImageWidth);
		double num2 = Math.Max(0.4, num / 300.0);
		double num3 = Math.Max(1.0, yUQQUjscqjPVaXfUyni9.StrokeWidth) * num2;
		double num4 = Math.Max(8.0, yUQQUjscqjPVaXfUyni9.FontSize) * num2;
		int int_ = Math.Max(1, yUQQUjscqjPVaXfUyni9.RoundFactor);
		bool includeHooks = yUQQUjscqjPVaXfUyni9.IncludeHooks;
		string text = (string.IsNullOrWhiteSpace(yUQQUjscqjPVaXfUyni9.LineColorHex) ? "#0000FF" : yUQQUjscqjPVaXfUyni9.LineColorHex.Trim());
		string object_ = ((!string.IsNullOrWhiteSpace(yUQQUjscqjPVaXfUyni9.TextColorHex)) ? yUQQUjscqjPVaXfUyni9.TextColorHex.Trim() : "#000000");
		double num5 = num4 * 0.78;
		double num6 = 8.0 * num2;
		double num7 = 34.0 * num2;
		double num8 = Math.Max(58.0 * num2, num7 + num5 + num4 * 0.85 + 6.0 * num2);
		string text2 = voDsZ1Ajtcs(rebarScheduleRowItem_0.ShapeCode);
		string text3 = cSMsZO07ibK(rebarScheduleRowItem_0.L1Text, rebarScheduleRowItem_0.L1Mm, int_);
		string text4 = cSMsZO07ibK(rebarScheduleRowItem_0.L2Text, rebarScheduleRowItem_0.L2Mm, int_);
		string text5 = cSMsZO07ibK(rebarScheduleRowItem_0.L3Text, rebarScheduleRowItem_0.L3Mm, int_);
		string string_ = cSMsZO07ibK(rebarScheduleRowItem_0.L4Text, rebarScheduleRowItem_0.L4Mm, int_);
		string text6 = cSMsZO07ibK(rebarScheduleRowItem_0.L5Text, rebarScheduleRowItem_0.L5Mm, int_);
		string text7 = cSMsZO07ibK(rebarScheduleRowItem_0.GocText, 0.0, int_);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 {0:0.#} {1:0.#}\" width=\"{0:0.#}\" height=\"{1:0.#}\">", num, num8));
		switch (text2)
		{
		case "02":
		{
			double num66 = 186.0 * num2;
			double num67 = (num - num66) * 0.5;
			double num68 = num67 + num66;
			double num69 = num6;
			double num70 = num7;
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0:0.#},{1:0.#} {0:0.#},{2:0.#} {3:0.#},{2:0.#}\" fill=\"none\" stroke=\"{4}\" stroke-width=\"{5:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", num67, num69, num70, num68, text, num3));
			itTsZdpwGik(stringBuilder, text3, num67 - num5, (num69 + num70) * 0.5, -90.0, num4, object_);
			itTsZdpwGik(stringBuilder, text4, (num67 + num68) * 0.5, num70 + num5, 0.0, num4, object_);
			break;
		}
		case "22":
		{
			XocsZgQqu7q(text3, text4, out var string_5, out var string_6);
			double num83 = 170.0 * num2;
			double num84 = num7 - num6;
			double num85 = (num - num83) * 0.5;
			double num86 = num6;
			double num87 = num85 + num83;
			double num88 = num7;
			double num89 = 3.5 * num2;
			double num90 = 11.0 * num2;
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <rect x=\"{0:0.#}\" y=\"{1:0.#}\" width=\"{2:0.#}\" height=\"{3:0.#}\" rx=\"{4:0.#}\" ry=\"{4:0.#}\" fill=\"none\" stroke=\"{5}\" stroke-width=\"{6:0.#}\"/>", num85, num86, num83, num84, num89, text, num3));
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <line x1=\"{0:0.#}\" y1=\"{1:0.#}\" x2=\"{2:0.#}\" y2=\"{3:0.#}\" stroke=\"{4}\" stroke-width=\"{5:0.#}\" stroke-linecap=\"round\"/>", num87 - num89, num86, num87 - num89 - num90 * 0.75, num86 + num90 * 0.75, text, num3 * 0.9));
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <line x1=\"{0:0.#}\" y1=\"{1:0.#}\" x2=\"{2:0.#}\" y2=\"{3:0.#}\" stroke=\"{4}\" stroke-width=\"{5:0.#}\" stroke-linecap=\"round\"/>", num87, num86 + num89, num87 - num90 * 0.75, num86 + num89 + num90 * 0.75, text, num3 * 0.9));
			itTsZdpwGik(stringBuilder, string_5, (num85 + num87) * 0.5, num88 + num5, 0.0, num4, object_);
			itTsZdpwGik(stringBuilder, string_6, num85 - num5, (num86 + num88) * 0.5, -90.0, num4, object_);
			string text12;
			if (string.IsNullOrEmpty(text7))
			{
				text12 = (string.IsNullOrEmpty(text6) ? text5 : text6);
			}
			else
			{
				text12 = text7;
			}
			if (includeHooks && !string.IsNullOrEmpty(text12))
			{
				double num91 = Math.Max(7.0 * num2, Math.Min(num4 * 0.7, (num88 - num86) * 0.62));
				double double_9 = num87 - num89 - num90 * 0.75 - num91 * 0.75 - 2.0 * num2;
				double double_10 = (num86 + num88) * 0.5;
				itTsZdpwGik(stringBuilder, text12, double_9, double_10, 0.0, num91, object_);
			}
			break;
		}
		case "CL":
		{
			double num49 = 182.0 * num2;
			double num50 = (num - num49) * 0.5 - 6.0 * num2;
			double num51 = num50 + num49;
			double num52 = num50 + 0.23 * num49;
			double num53 = num50 + 0.37 * num49;
			double num54 = num6 + 0.34 * (num7 - num6);
			double num55 = num54 - Math.Max(4.5 * num2, 0.24 * (num7 - num6));
			double num56 = num7;
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0:0.#},{1:0.#} {2:0.#},{1:0.#} {3:0.#},{4:0.#} {5:0.#},{4:0.#} {5:0.#},{6:0.#}\" fill=\"none\" stroke=\"{7}\" stroke-width=\"{8:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", num50, num55, num52, num53, num54, num51, num56, text, num3));
			itTsZdpwGik(stringBuilder, text3, 0.5 * (num50 + num52), num55 + num5 * 0.68, 0.0, num4 * 0.85, object_);
			if (!string.IsNullOrEmpty(text4))
			{
				double num57 = Math.Atan2(num54 - num55, num53 - num52);
				double double_8 = num57 * 180.0 / Math.PI;
				double num58 = Math.Sin(num57);
				double num59 = 0.0 - Math.Cos(num57);
				itTsZdpwGik(stringBuilder, text4, 0.5 * (num52 + num53) + num58 * num5 * 0.6, 0.5 * (num55 + num54) + num59 * num5 * 0.6, double_8, num4 * 0.74, object_);
			}
			itTsZdpwGik(stringBuilder, text5, 0.5 * (num53 + num51), num54 + num5 * 0.68, 0.0, num4 * 0.88, object_);
			itTsZdpwGik(stringBuilder, string_, num51 + num5 * 0.68, 0.5 * (num54 + num56), 90.0, num4 * 0.85, object_);
			break;
		}
		case "03":
		{
			double num77 = 186.0 * num2;
			double num78 = (num - num77) * 0.5;
			double num79 = num78 + 0.36 * num77;
			double num80 = num78 + num77;
			double num81 = num6;
			double num82 = num7;
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0:0.#},{1:0.#} {2:0.#},{3:0.#} {4:0.#},{3:0.#}\" fill=\"none\" stroke=\"{5}\" stroke-width=\"{6:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", num78, num81, num79, num82, num80, text, num3));
			itTsZdpwGik(stringBuilder, text3, 0.5 * (num78 + num79) + 8.0 * num2, 0.5 * (num81 + num82) - 4.0 * num2, 0.0, num4 * 0.9, object_);
			itTsZdpwGik(stringBuilder, text4, 0.5 * (num79 + num80), num82 + num5, 0.0, num4, object_);
			break;
		}
		case "06":
		case "07":
		{
			double num60 = 186.0 * num2;
			double num61 = (num - num60) * 0.5;
			double num62 = num61 + 0.56 * num60;
			double num63 = num61 + num60;
			double num64 = num6;
			double num65 = num7;
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0:0.#},{1:0.#} {0:0.#},{2:0.#} {3:0.#},{2:0.#} {4:0.#},{1:0.#}\" fill=\"none\" stroke=\"{5}\" stroke-width=\"{6:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", num61, num65, num64, num62, num63, text, num3));
			itTsZdpwGik(stringBuilder, text3, num61 - num5, 0.5 * (num64 + num65), -90.0, num4 * 0.9, object_);
			itTsZdpwGik(stringBuilder, text4, 0.5 * (num61 + num62), num64 + num5 * 0.82, 0.0, num4 * 0.92, object_);
			itTsZdpwGik(stringBuilder, text5, 0.5 * (num62 + num63) + 8.0 * num2, 0.5 * (num64 + num65) - 4.0 * num2, 0.0, num4 * 0.9, object_);
			break;
		}
		case "05":
		{
			double num71 = 186.0 * num2;
			double num72 = (num - num71) * 0.5;
			double num73 = num72 + num71;
			double num74 = num6;
			double num75 = num7;
			double num76 = 0.5 * (num74 + num75);
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0:0.#},{1:0.#} {0:0.#},{2:0.#} {3:0.#},{2:0.#} {3:0.#},{4:0.#}\" fill=\"none\" stroke=\"{5}\" stroke-width=\"{6:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", num72, num74, num76, num73, num75, text, num3));
			itTsZdpwGik(stringBuilder, text3, num72 - num5, 0.5 * (num74 + num76), -90.0, num4 * 0.9, object_);
			itTsZdpwGik(stringBuilder, text4, 0.5 * (num72 + num73), num76 - num5 * 0.72, 0.0, num4 * 0.92, object_);
			itTsZdpwGik(stringBuilder, text5, num73 + num5, 0.5 * (num76 + num75), 90.0, num4 * 0.9, object_);
			break;
		}
		case "KXD":
		{
			double num16 = 186.0 * num2;
			double num17 = (num - num16) * 0.5;
			double double_4 = num17 + num16;
			double double_5 = num6 + 4.0 * num2;
			double double_6 = num7 + 2.0 * num2;
			jfcsZE1oXhS(rebarScheduleRowItem_0, num, num8, num17, double_4, double_5, double_6, num5, num4, int_, out var list_3, out var list_4);
			if (list_3.Count < 2)
			{
				break;
			}
			string arg2 = string.Join(" ", list_3.Select((Point p) => string.Format(CultureInfo.InvariantCulture, "{0:0.#},{1:0.#}", p.X, p.Y)));
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0}\" fill=\"none\" stroke=\"{1}\" stroke-width=\"{2:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", arg2, text, num3));
			foreach (DjkpNn33aSnO00HxST9L item in list_4)
			{
				itTsZdpwGik(stringBuilder, item.Text, item.Cx, item.Cy, item.jHN33KPUqP3, num4 * item.a3b33EqCLMU, object_);
			}
			break;
		}
		case "10":
		case "11":
		case "12":
		{
			double num92 = 186.0 * num2;
			double num93 = (num - num92) * 0.5;
			double num94 = num93 + 0.34 * num92;
			double num95 = num93 + 0.72 * num92;
			double num96 = num93 + num92;
			double num97 = num6;
			double num98 = num7;
			double num99 = num97 + 0.68 * (num98 - num97);
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0:0.#},{1:0.#} {0:0.#},{2:0.#} {3:0.#},{2:0.#} {4:0.#},{5:0.#} {6:0.#},{5:0.#}\" fill=\"none\" stroke=\"{7}\" stroke-width=\"{8:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", num93, num99, num97, num94, num95, num98, num96, text, num3));
			itTsZdpwGik(stringBuilder, text3, num93 - num5, 0.5 * (num97 + num99), -90.0, num4 * 0.86, object_);
			itTsZdpwGik(stringBuilder, text4, 0.5 * (num93 + num94), num97 + num5 * 0.82, 0.0, num4 * 0.88, object_);
			itTsZdpwGik(stringBuilder, text5, 0.5 * (num94 + num95) + 8.0 * num2, 0.5 * (num97 + num98) - 4.0 * num2, 0.0, num4 * 0.88, object_);
			itTsZdpwGik(stringBuilder, string_, 0.5 * (num95 + num96), num98 + num5 * 0.85, 0.0, num4 * 0.88, object_);
			break;
		}
		case "09":
		{
			double num42 = 186.0 * num2;
			double num43 = (num - num42) * 0.5;
			double num44 = num43 + 0.34 * num42;
			double num45 = num43 + 0.66 * num42;
			double num46 = num43 + num42;
			double num47 = num6;
			double num48 = num7;
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0:0.#},{1:0.#} {2:0.#},{1:0.#} {3:0.#},{4:0.#} {5:0.#},{4:0.#}\" fill=\"none\" stroke=\"{6}\" stroke-width=\"{7:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", num43, num47, num44, num45, num48, num46, text, num3));
			itTsZdpwGik(stringBuilder, text3, 0.5 * (num43 + num44), num47 + num5 * 0.82, 0.0, num4 * 0.9, object_);
			itTsZdpwGik(stringBuilder, text4, 0.5 * (num44 + num45) + 8.0 * num2, 0.5 * (num47 + num48) - 4.0 * num2, 0.0, num4 * 0.9, object_);
			itTsZdpwGik(stringBuilder, text5, 0.5 * (num45 + num46), num48 + num5 * 0.85, 0.0, num4 * 0.9, object_);
			break;
		}
		case "CS":
		{
			double num100 = 186.0 * num2;
			double num101 = (num - num100) * 0.5;
			double num102 = num101 + num100;
			double num103 = num101 + 0.24 * num100;
			double num104 = num101 + 0.38 * num100;
			double num105 = 0.5 * (num6 + num7) + 3.0 * num2;
			double num106 = num105 - Math.Max(5.0 * num2, 0.26 * (num7 - num6));
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0:0.#},{1:0.#} {2:0.#},{1:0.#} {3:0.#},{4:0.#} {5:0.#},{4:0.#}\" fill=\"none\" stroke=\"{6}\" stroke-width=\"{7:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", num101, num106, num103, num104, num105, num102, text, num3));
			itTsZdpwGik(stringBuilder, text3, 0.5 * (num101 + num103), num106 + num5 * 0.68, 0.0, num4 * 0.88, object_);
			if (!string.IsNullOrEmpty(text4))
			{
				double num107 = Math.Atan2(num105 - num106, num104 - num103);
				double double_11 = num107 * 180.0 / Math.PI;
				double num108 = Math.Sin(num107);
				double num109 = 0.0 - Math.Cos(num107);
				itTsZdpwGik(stringBuilder, text4, 0.5 * (num103 + num104) + num108 * num5 * 0.62, 0.5 * (num106 + num105) + num109 * num5 * 0.62, double_11, num4 * 0.76, object_);
			}
			itTsZdpwGik(stringBuilder, text5, 0.5 * (num104 + num102), num105 + num5 * 0.68, 0.0, num4 * 0.9, object_);
			break;
		}
		case "04":
		{
			double num18 = Math.Max((rebarScheduleRowItem_0.L1Mm <= 0.0) ? 200.0 : rebarScheduleRowItem_0.L1Mm, 80.0);
			double num19 = Math.Max((rebarScheduleRowItem_0.L3Mm <= 0.0) ? num18 : rebarScheduleRowItem_0.L3Mm, 80.0);
			double val = Math.Max(num18, num19);
			double num20 = 186.0 * num2;
			double num21 = num7 - num6;
			double num22 = num21 * Math.Max(0.65, num18 / Math.Max(val, 1.0));
			double num23 = num21 * Math.Max(0.65, num19 / Math.Max(val, 1.0));
			double num24 = (num - num20) * 0.5;
			double num25 = num24 + num20;
			double num26 = num7;
			double num27 = num26 - num22;
			double num28 = num26 - num23;
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0:0.#},{1:0.#} {0:0.#},{2:0.#} {3:0.#},{2:0.#} {3:0.#},{4:0.#}\" fill=\"none\" stroke=\"{5}\" stroke-width=\"{6:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", num24, num27, num26, num25, num28, text, num3));
			itTsZdpwGik(stringBuilder, text3, num24 - num5, (num27 + num26) * 0.5, -90.0, num4, object_);
			itTsZdpwGik(stringBuilder, text4, (num24 + num25) * 0.5, num26 + num5, 0.0, num4, object_);
			itTsZdpwGik(stringBuilder, (!string.IsNullOrEmpty(text5)) ? text5 : text3, num25 + num5, (num28 + num26) * 0.5, 90.0, num4, object_);
			break;
		}
		case "T3":
		{
			double num12 = num7 - num6;
			double num13 = Math.Max(10.0 * num2, num12 * 0.5);
			double num14 = num * 0.5;
			double num15 = (num6 + num7) * 0.5;
			double double_ = Math.Max(2.4 * num2, 0.14 * num13);
			double double_2 = Math.Max(6.0 * num2, 0.44 * num13);
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <circle cx=\"{0:0.#}\" cy=\"{1:0.#}\" r=\"{2:0.#}\" fill=\"none\" stroke=\"{3}\" stroke-width=\"{4:0.#}\"/>", num14, num15, num13, text, num3));
			AoQsZFfWgRA(num14, num15, num13, -Math.PI / 4.0, double_, double_2, out var list_, out var list_2);
			List<Point>[] array = new List<Point>[2] { list_, list_2 };
			foreach (List<Point> source in array)
			{
				string arg = string.Join(" ", source.Select((Point p) => string.Format(CultureInfo.InvariantCulture, "{0:0.#},{1:0.#}", p.X, p.Y)));
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0}\" fill=\"none\" stroke=\"{1}\" stroke-width=\"{2:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", arg, text, num3 * 0.92));
			}
			string string_3 = (string.IsNullOrEmpty(text3) ? cSMsZO07ibK(null, rebarScheduleRowItem_0.LengthMm, int_) : ("D=" + text3));
			itTsZdpwGik(stringBuilder, string_3, num14, num15 + num13 + num5 * 0.72, 0.0, num4, object_);
			string text8;
			if (string.IsNullOrEmpty(text7))
			{
				text8 = ((!string.IsNullOrEmpty(text4)) ? text4 : text5);
			}
			else
			{
				text8 = text7;
			}
			if (includeHooks && !string.IsNullOrEmpty(text8))
			{
				double double_3 = Math.Max(7.0 * num2, num4 * 0.72);
				itTsZdpwGik(stringBuilder, text8, num14 + num13 + num5 * 0.85, num15 - num13 * 0.35, 0.0, double_3, object_);
			}
			break;
		}
		case "16":
		{
			double num34 = 176.0 * num2;
			double num35 = 24.0 * num2;
			double num36 = num35 * 0.5;
			double num37 = 24.0 * num2;
			double num38 = (num - num34) * 0.5;
			double num39 = num38 + num34;
			double num40 = num7;
			double num41 = num40 - num35;
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <path d=\"M {0:0.#} {1:0.#} L {2:0.#} {1:0.#} A {3:0.#} {3:0.#} 0 0 0 {2:0.#} {4:0.#} L {5:0.#} {4:0.#} A {3:0.#} {3:0.#} 0 0 0 {5:0.#} {1:0.#} L {6:0.#} {1:0.#}\" fill=\"none\" stroke=\"{7}\" stroke-width=\"{8:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", num38 + num37, num41, num38 + num36, num36, num40, num39 - num36, num39 - num37, text, num3));
			string text11 = ((!string.IsNullOrEmpty(text3)) ? text3 : text7);
			string string_4 = ((!string.IsNullOrEmpty(text5)) ? text5 : text11);
			if (includeHooks)
			{
				itTsZdpwGik(stringBuilder, text11, num38 - num5, (num41 + num40) * 0.5, -90.0, num4, object_);
				itTsZdpwGik(stringBuilder, string_4, num39 + num5, (num41 + num40) * 0.5, 90.0, num4, object_);
			}
			itTsZdpwGik(stringBuilder, text4, (num38 + num39) * 0.5, num40 + num5, 0.0, num4, object_);
			break;
		}
		case "SP":
		{
			double num29 = 176.0 * num2;
			double num30 = (num - num29) * 0.5;
			double num31 = num30 + num29;
			double num32 = num6;
			double num33 = num7;
			double double_7 = (num32 + num33) * 0.5;
			List<Point> source2 = bN3sZYBajnY(num30, num31, num32, num33);
			string arg3 = string.Join(" ", source2.Select((Point p) => string.Format(CultureInfo.InvariantCulture, "{0:0.#},{1:0.#}", p.X, p.Y)));
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <polyline points=\"{0}\" fill=\"none\" stroke=\"{1}\" stroke-width=\"{2:0.#}\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>", arg3, text, num3));
			if (!string.IsNullOrEmpty(text3))
			{
				itTsZdpwGik(stringBuilder, "D=" + text3, num30 - num5, double_7, -90.0, num4 * 0.85, object_);
			}
			string text9 = (string.IsNullOrEmpty(text4) ? text5 : ("a=" + text4));
			if (!string.IsNullOrEmpty(text9))
			{
				itTsZdpwGik(stringBuilder, text9, num * 0.5, num33 + num5, 0.0, num4 * 0.88, object_);
			}
			string text10 = ((string.IsNullOrEmpty(text5) || string.IsNullOrEmpty(text4)) ? text7 : ("H=" + text5));
			if (!string.IsNullOrEmpty(text10))
			{
				itTsZdpwGik(stringBuilder, text10, num31 + num5, double_7, 90.0, num4 * 0.85, object_);
			}
			break;
		}
		case "01":
		{
			double num9 = 28.0 * num2;
			double num10 = num - 28.0 * num2;
			double num11 = 24.0 * num2;
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <line x1=\"{0:0.#}\" y1=\"{1:0.#}\" x2=\"{2:0.#}\" y2=\"{1:0.#}\" stroke=\"{3}\" stroke-width=\"{4:0.#}\" stroke-linecap=\"round\"/>", num9, num11, num10, text, num3));
			string string_2 = ((!string.IsNullOrEmpty(text3)) ? text3 : cSMsZO07ibK(null, rebarScheduleRowItem_0.LengthMm, int_));
			itTsZdpwGik(stringBuilder, string_2, num * 0.5, num11 + num5, 0.0, num4, object_);
			break;
		}
		}
		stringBuilder.AppendLine("</svg>");
		return stringBuilder.ToString();
	}

	private static void AoQsZFfWgRA(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, out List<Point> list_0, out List<Point> list_1)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Cos(double_3);
		double num2 = Math.Sin(double_3);
		Point val = new Point(num, num2);
		Point val2 = new Point(0.0 - num2, num);
		Point val3 = new Point(double_0 + (double_2 - double_4) * val.X, double_1 + (double_2 - double_4) * val.Y);
		double num3 = Math.PI * 3.0 / 4.0;
		list_0 = new List<Point>(6);
		list_1 = new List<Point>(6);
		for (int i = 0; i < 2; i++)
		{
			double num4 = ((i == 0) ? 1.0 : (-1.0));
			List<Point> list = ((i != 0) ? list_1 : list_0);
			for (int j = 0; j <= 4; j++)
			{
				double num5 = num4 * (num3 * (double)j / 4.0);
				double num6 = Math.Cos(num5);
				double num7 = Math.Sin(num5);
				list.Add(new Point(val3.X + double_4 * (num6 * val.X + num7 * val2.X), val3.Y + double_4 * (num6 * val.Y + num7 * val2.Y)));
			}
			double num8 = Math.Cos(num3);
			double num9 = Math.Sin(num3);
			Point val4 = new Point(num4 * ((0.0 - num4) * num9 * val.X + num8 * val2.X), num4 * ((0.0 - num4) * num9 * val.Y + num8 * val2.Y));
			Point val5 = list[list.Count - 1];
			list.Add(new Point(val5.X + double_5 * val4.X, val5.Y + double_5 * val4.Y));
		}
	}

	private static List<Point> bN3sZYBajnY(double double_0, double double_1, double double_2, double double_3, int int_0 = 5)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.5 * (double_2 + double_3);
		double num2 = Math.Max(4.0, 0.46 * (double_3 - double_2));
		double num3 = Math.Min(14.0, 0.08 * (double_1 - double_0));
		double num4 = double_0 + num3;
		double num5 = double_1 - num3;
		double num6 = Math.Max(16.0, num5 - num4) / ((double)int_0 + 0.75);
		double num7 = 0.44 * num6;
		List<Point> list = new List<Point>(int_0 * 16 + 4)
		{
			new Point(double_0, num),
			new Point(num4, num)
		};
		for (int i = 0; i <= int_0 * 16; i++)
		{
			double num8 = (double)i / 16.0;
			double num9 = num4 + num7 + num6 * num8 - num7 * Math.Cos(Math.PI * 2.0 * num8);
			double num10 = num - num2 * Math.Sin(Math.PI * 2.0 * num8);
			list.Add(new Point(num9, num10));
		}
		list.Add(new Point(double_1, num));
		return list;
	}

	private static void itTsZdpwGik(StringBuilder stringBuilder_0, string string_0, double double_0, double double_1, double double_2, double double_3, object object_1)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = SecurityElement.Escape(string_0.Trim()) ?? "";
			if (Math.Abs(double_2) <= 0.01)
			{
				stringBuilder_0.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <text x=\"{0:0.#}\" y=\"{1:0.#}\" font-family=\"Arial, Segoe UI\" font-size=\"{2:0.#}\" font-weight=\"600\" fill=\"{3}\" text-anchor=\"middle\" dominant-baseline=\"central\">{4}</text>", double_0, double_1, double_3, object_1, text));
			}
			else
			{
				stringBuilder_0.AppendLine(string.Format(CultureInfo.InvariantCulture, "  <text x=\"{0:0.#}\" y=\"{1:0.#}\" transform=\"rotate({2:0.#} {0:0.#} {1:0.#})\" font-family=\"Arial, Segoe UI\" font-size=\"{3:0.#}\" font-weight=\"600\" fill=\"{4}\" text-anchor=\"middle\" dominant-baseline=\"central\">{5}</text>", double_0, double_1, double_2, double_3, object_1, text));
			}
		}
	}

	public static DrawingImage ro7sZpdRWdp(RebarScheduleRowItem rebarScheduleRowItem_0, bool bool_0 = true, double double_0 = 18.0)
	{
		RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni8_ = new RebarScheduleRenderOptions
		{
			FontSize = double_0
		};
		return wqysZt4tLrX(rebarScheduleRowItem_0, bool_0, yUQQUjscqjPVaXfUyni8_);
	}

	public static DrawingImage wqysZt4tLrX(RebarScheduleRowItem rebarScheduleRowItem_0, bool bool_0, RebarScheduleRenderOptions rebarScheduleRenderOptions_0)
	{
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_17eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_180f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_102b: Unknown result type (might be due to invalid IL or missing references)
		//IL_103d: Unknown result type (might be due to invalid IL or missing references)
		//IL_104f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1061: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c14: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_170e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1723: Unknown result type (might be due to invalid IL or missing references)
		//IL_172c: Unknown result type (might be due to invalid IL or missing references)
		//IL_174c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1761: Unknown result type (might be due to invalid IL or missing references)
		//IL_176a: Unknown result type (might be due to invalid IL or missing references)
		//IL_178a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1190: Unknown result type (might be due to invalid IL or missing references)
		if (rebarScheduleRowItem_0 == null)
		{
			return null;
		}
		try
		{
			RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni9 = rebarScheduleRenderOptions_0 ?? new RebarScheduleRenderOptions();
			double num = Math.Max(120.0, yUQQUjscqjPVaXfUyni9.ImageWidth);
			double num2 = Math.Max(0.4, num / 300.0);
			double thickness = Math.Max(1.0, yUQQUjscqjPVaXfUyni9.StrokeWidth) * num2;
			double tJt334XFq5q = Math.Max(8.0, yUQQUjscqjPVaXfUyni9.FontSize) * num2;
			int int_ = Math.Max(1, yUQQUjscqjPVaXfUyni9.RoundFactor);
			bool includeHooks = yUQQUjscqjPVaXfUyni9.IncludeHooks;
			double num3 = tJt334XFq5q * 0.78;
			double num4 = 8.0 * num2;
			double num5 = 34.0 * num2;
			double num6 = Math.Max(58.0 * num2, num5 + num3 + tJt334XFq5q * 0.85 + 6.0 * num2);
			string text = voDsZ1Ajtcs(rebarScheduleRowItem_0.ShapeCode);
			string text2 = cSMsZO07ibK(rebarScheduleRowItem_0.L1Text, rebarScheduleRowItem_0.L1Mm, int_);
			string text3 = cSMsZO07ibK(rebarScheduleRowItem_0.L2Text, rebarScheduleRowItem_0.L2Mm, int_);
			string text4 = cSMsZO07ibK(rebarScheduleRowItem_0.L3Text, rebarScheduleRowItem_0.L3Mm, int_);
			string string_ = cSMsZO07ibK(rebarScheduleRowItem_0.L4Text, rebarScheduleRowItem_0.L4Mm, int_);
			string text5 = cSMsZO07ibK(rebarScheduleRowItem_0.L5Text, rebarScheduleRowItem_0.L5Mm, int_);
			string text6 = cSMsZO07ibK(rebarScheduleRowItem_0.GocText, 0.0, int_);
			DrawingGroup drawingGroup = new DrawingGroup();
			DrawingContext JZF33obFbqb = drawingGroup.Open();
			try
			{
				Brush brush = ((!bool_0) ? Brushes.Transparent : Brushes.White);
				JZF33obFbqb.DrawRectangle(brush, null, new Rect(0.0, 0.0, num, num6));
				JZF33obFbqb.PushClip(new RectangleGeometry(new Rect(0.0, 0.0, num, num6)));
				Color color;
				try
				{
					color = (Color)ColorConverter.ConvertFromString(string.IsNullOrWhiteSpace(yUQQUjscqjPVaXfUyni9.LineColorHex) ? "#0000FF" : yUQQUjscqjPVaXfUyni9.LineColorHex.Trim());
				}
				catch
				{
					color = Colors.Blue;
				}
				SolidColorBrush solidColorBrush = new SolidColorBrush(color);
				((Freezable)solidColorBrush).Freeze();
				Pen pen = new Pen(solidColorBrush, thickness)
				{
					StartLineCap = PenLineCap.Round,
					EndLineCap = PenLineCap.Round,
					LineJoin = PenLineJoin.Round
				};
				((Freezable)pen).Freeze();
				Color color2;
				try
				{
					string text7 = ((!string.IsNullOrWhiteSpace(yUQQUjscqjPVaXfUyni9.TextColorHex)) ? yUQQUjscqjPVaXfUyni9.TextColorHex.Trim() : "#000000");
					if (!bool_0 && (string.Equals(text7, "#000000", StringComparison.OrdinalIgnoreCase) || string.Equals(text7, "Black", StringComparison.OrdinalIgnoreCase)))
					{
						color2 = Colors.White;
					}
					else
					{
						color2 = ((bool_0 && (string.Equals(text7, "#FFFFFF", StringComparison.OrdinalIgnoreCase) || string.Equals(text7, "White", StringComparison.OrdinalIgnoreCase))) ? Colors.Black : ((Color)ColorConverter.ConvertFromString(text7)));
					}
				}
				catch
				{
					color2 = (bool_0 ? Colors.Black : Colors.White);
				}
				SolidColorBrush eQN33k345Zo = new SolidColorBrush(color2);
				((Freezable)eQN33k345Zo).Freeze();
				switch (text)
				{
				case "01":
				{
					double num94 = 28.0 * num2;
					double num95 = num - 28.0 * num2;
					double num96 = 24.0 * num2;
					JZF33obFbqb.DrawLine(pen, new Point(num94, num96), new Point(num95, num96));
					YfVsPHC9dY9((!string.IsNullOrEmpty(text2)) ? text2 : cSMsZO07ibK(null, rebarScheduleRowItem_0.LengthMm, int_), num * 0.5, num96 + num3);
					break;
				}
				case "22":
				{
					XocsZgQqu7q(text2, text3, out var string_2, out var string_3);
					double num12 = 170.0 * num2;
					double num13 = num5 - num4;
					double num14 = (num - num12) * 0.5;
					double num15 = num4;
					double num16 = num14 + num12;
					double num17 = num5;
					double num18 = 3.5 * num2;
					double num19 = 11.0 * num2;
					JZF33obFbqb.DrawRoundedRectangle(null, pen, new Rect(num14, num15, num12, num13), num18, num18);
					JZF33obFbqb.DrawLine(pen, new Point(num16 - num18, num15), new Point(num16 - num18 - num19 * 0.75, num15 + num19 * 0.75));
					JZF33obFbqb.DrawLine(pen, new Point(num16, num15 + num18), new Point(num16 - num19 * 0.75, num15 + num18 + num19 * 0.75));
					YfVsPHC9dY9(string_2, (num14 + num16) * 0.5, num17 + num3);
					YfVsPHC9dY9(string_3, num14 - num3, (num15 + num17) * 0.5, -90.0);
					string text10;
					if (string.IsNullOrEmpty(text6))
					{
						text10 = ((!string.IsNullOrEmpty(text5)) ? text5 : text4);
					}
					else
					{
						text10 = text6;
					}
					if (includeHooks && !string.IsNullOrEmpty(text10))
					{
						double num20 = Math.Max(7.0 * num2, Math.Min(tJt334XFq5q * 0.7, (num17 - num15) * 0.62));
						double double_2 = num20 / Math.Max(1.0, tJt334XFq5q);
						double double_3 = num16 - num18 - num19 * 0.75 - num20 * 0.75 - 2.0 * num2;
						double double_4 = (num15 + num17) * 0.5;
						YfVsPHC9dY9(text10, double_3, double_4, 0.0, double_2);
					}
					break;
				}
				case "CS":
				{
					double num53 = 186.0 * num2;
					double num54 = (num - num53) * 0.5;
					double num55 = num54 + num53;
					double num56 = num54 + 0.24 * num53;
					double num57 = num54 + 0.38 * num53;
					double num58 = 0.5 * (num4 + num5) + 3.0 * num2;
					double num59 = num58 - Math.Max(5.0 * num2, 0.26 * (num5 - num4));
					StreamGeometry streamGeometry7 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext7 = streamGeometry7.Open())
					{
						streamGeometryContext7.BeginFigure(new Point(num54, num59), isFilled: false, isClosed: false);
						streamGeometryContext7.LineTo(new Point(num56, num59), isStroked: true, isSmoothJoin: true);
						streamGeometryContext7.LineTo(new Point(num57, num58), isStroked: true, isSmoothJoin: true);
						streamGeometryContext7.LineTo(new Point(num55, num58), isStroked: true, isSmoothJoin: true);
					}
					((Freezable)streamGeometry7).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry7);
					YfVsPHC9dY9(text2, 0.5 * (num54 + num56), num59 + num3 * 0.68, 0.0, 0.88);
					if (!string.IsNullOrEmpty(text3))
					{
						double num60 = Math.Atan2(num58 - num59, num57 - num56);
						double double_8 = num60 * 180.0 / Math.PI;
						double num61 = Math.Sin(num60);
						double num62 = 0.0 - Math.Cos(num60);
						YfVsPHC9dY9(text3, 0.5 * (num56 + num57) + num61 * num3 * 0.62, 0.5 * (num59 + num58) + num62 * num3 * 0.62, double_8, 0.76);
					}
					YfVsPHC9dY9(text4, 0.5 * (num57 + num55), num58 + num3 * 0.68, 0.0, 0.9);
					break;
				}
				case "10":
				case "11":
				case "12":
				{
					double num86 = 186.0 * num2;
					double num87 = (num - num86) * 0.5;
					double num88 = num87 + 0.34 * num86;
					double num89 = num87 + 0.72 * num86;
					double num90 = num87 + num86;
					double num91 = num4;
					double num92 = num5;
					double num93 = num91 + 0.68 * (num92 - num91);
					StreamGeometry streamGeometry11 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext11 = streamGeometry11.Open())
					{
						streamGeometryContext11.BeginFigure(new Point(num87, num93), isFilled: false, isClosed: false);
						streamGeometryContext11.LineTo(new Point(num87, num91), isStroked: true, isSmoothJoin: true);
						streamGeometryContext11.LineTo(new Point(num88, num91), isStroked: true, isSmoothJoin: true);
						streamGeometryContext11.LineTo(new Point(num89, num92), isStroked: true, isSmoothJoin: true);
						streamGeometryContext11.LineTo(new Point(num90, num92), isStroked: true, isSmoothJoin: true);
					}
					((Freezable)streamGeometry11).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry11);
					YfVsPHC9dY9(text2, num87 - num3, 0.5 * (num91 + num93), -90.0, 0.86);
					YfVsPHC9dY9(text3, 0.5 * (num87 + num88), num91 + num3 * 0.82, 0.0, 0.88);
					YfVsPHC9dY9(text4, 0.5 * (num88 + num89) + 8.0 * num2, 0.5 * (num91 + num92) - 4.0 * num2, 0.0, 0.88);
					YfVsPHC9dY9(string_, 0.5 * (num89 + num90), num92 + num3 * 0.85, 0.0, 0.88);
					break;
				}
				case "KXD":
				{
					double num46 = 186.0 * num2;
					double num47 = (num - num46) * 0.5;
					double double_5 = num47 + num46;
					double double_6 = num4 + 4.0 * num2;
					double double_7 = num5 + 2.0 * num2;
					jfcsZE1oXhS(rebarScheduleRowItem_0, num, num6, num47, double_5, double_6, double_7, num3, tJt334XFq5q, int_, out var list_, out var list_2);
					if (list_.Count < 2)
					{
						break;
					}
					StreamGeometry streamGeometry5 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext5 = streamGeometry5.Open())
					{
						for (int j = 0; j < list_.Count; j++)
						{
							if (j != 0)
							{
								streamGeometryContext5.LineTo(list_[j], isStroked: true, isSmoothJoin: true);
							}
							else
							{
								streamGeometryContext5.BeginFigure(list_[j], isFilled: false, isClosed: false);
							}
						}
					}
					((Freezable)streamGeometry5).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry5);
					foreach (DjkpNn33aSnO00HxST9L item in list_2)
					{
						YfVsPHC9dY9(item.Text, item.Cx, item.Cy, item.jHN33KPUqP3, item.a3b33EqCLMU);
					}
					break;
				}
				case "06":
				case "07":
				{
					double num80 = 186.0 * num2;
					double num81 = (num - num80) * 0.5;
					double num82 = num81 + 0.56 * num80;
					double num83 = num81 + num80;
					double num84 = num4;
					double num85 = num5;
					StreamGeometry streamGeometry10 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext10 = streamGeometry10.Open())
					{
						streamGeometryContext10.BeginFigure(new Point(num81, num85), isFilled: false, isClosed: false);
						streamGeometryContext10.LineTo(new Point(num81, num84), isStroked: true, isSmoothJoin: true);
						streamGeometryContext10.LineTo(new Point(num82, num84), isStroked: true, isSmoothJoin: true);
						streamGeometryContext10.LineTo(new Point(num83, num85), isStroked: true, isSmoothJoin: true);
					}
					((Freezable)streamGeometry10).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry10);
					YfVsPHC9dY9(text2, num81 - num3, 0.5 * (num84 + num85), -90.0, 0.9);
					YfVsPHC9dY9(text3, 0.5 * (num81 + num82), num84 + num3 * 0.82, 0.0, 0.92);
					YfVsPHC9dY9(text4, 0.5 * (num82 + num83) + 8.0 * num2, 0.5 * (num84 + num85) - 4.0 * num2, 0.0, 0.9);
					break;
				}
				case "CL":
				{
					double num69 = 182.0 * num2;
					double num70 = (num - num69) * 0.5 - 6.0 * num2;
					double num71 = num70 + num69;
					double num72 = num70 + 0.23 * num69;
					double num73 = num70 + 0.37 * num69;
					double num74 = num4 + 0.34 * (num5 - num4);
					double num75 = num74 - Math.Max(4.5 * num2, 0.24 * (num5 - num4));
					double num76 = num5;
					StreamGeometry streamGeometry9 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext9 = streamGeometry9.Open())
					{
						streamGeometryContext9.BeginFigure(new Point(num70, num75), isFilled: false, isClosed: false);
						streamGeometryContext9.LineTo(new Point(num72, num75), isStroked: true, isSmoothJoin: true);
						streamGeometryContext9.LineTo(new Point(num73, num74), isStroked: true, isSmoothJoin: true);
						streamGeometryContext9.LineTo(new Point(num71, num74), isStroked: true, isSmoothJoin: true);
						streamGeometryContext9.LineTo(new Point(num71, num76), isStroked: true, isSmoothJoin: true);
					}
					((Freezable)streamGeometry9).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry9);
					YfVsPHC9dY9(text2, 0.5 * (num70 + num72), num75 + num3 * 0.68, 0.0, 0.85);
					if (!string.IsNullOrEmpty(text3))
					{
						double num77 = Math.Atan2(num74 - num75, num73 - num72);
						double double_9 = num77 * 180.0 / Math.PI;
						double num78 = Math.Sin(num77);
						double num79 = 0.0 - Math.Cos(num77);
						YfVsPHC9dY9(text3, 0.5 * (num72 + num73) + num78 * num3 * 0.6, 0.5 * (num75 + num74) + num79 * num3 * 0.6, double_9, 0.74);
					}
					YfVsPHC9dY9(text4, 0.5 * (num73 + num71), num74 + num3 * 0.68, 0.0, 0.88);
					YfVsPHC9dY9(string_, num71 + num3 * 0.68, 0.5 * (num74 + num76), 90.0, 0.85);
					break;
				}
				case "05":
				{
					double num63 = 186.0 * num2;
					double num64 = (num - num63) * 0.5;
					double num65 = num64 + num63;
					double num66 = num4;
					double num67 = num5;
					double num68 = 0.5 * (num66 + num67);
					StreamGeometry streamGeometry8 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext8 = streamGeometry8.Open())
					{
						streamGeometryContext8.BeginFigure(new Point(num64, num66), isFilled: false, isClosed: false);
						streamGeometryContext8.LineTo(new Point(num64, num68), isStroked: true, isSmoothJoin: true);
						streamGeometryContext8.LineTo(new Point(num65, num68), isStroked: true, isSmoothJoin: true);
						streamGeometryContext8.LineTo(new Point(num65, num67), isStroked: true, isSmoothJoin: true);
					}
					((Freezable)streamGeometry8).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry8);
					YfVsPHC9dY9(text2, num64 - num3, 0.5 * (num66 + num68), -90.0, 0.9);
					YfVsPHC9dY9(text3, 0.5 * (num64 + num65), num68 - num3 * 0.72, 0.0, 0.92);
					YfVsPHC9dY9(text4, num65 + num3, 0.5 * (num68 + num67), 90.0, 0.9);
					break;
				}
				case "02":
				{
					double num48 = 186.0 * num2;
					double num49 = (num - num48) * 0.5;
					double num50 = num49 + num48;
					double num51 = num4;
					double num52 = num5;
					StreamGeometry streamGeometry6 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext6 = streamGeometry6.Open())
					{
						streamGeometryContext6.BeginFigure(new Point(num49, num51), isFilled: false, isClosed: false);
						streamGeometryContext6.LineTo(new Point(num49, num52), isStroked: true, isSmoothJoin: true);
						streamGeometryContext6.LineTo(new Point(num50, num52), isStroked: true, isSmoothJoin: true);
					}
					((Freezable)streamGeometry6).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry6);
					YfVsPHC9dY9(text2, num49 - num3, (num51 + num52) * 0.5, -90.0);
					YfVsPHC9dY9(text3, (num49 + num50) * 0.5, num52 + num3);
					break;
				}
				case "04":
				{
					double num35 = Math.Max((rebarScheduleRowItem_0.L1Mm <= 0.0) ? 200.0 : rebarScheduleRowItem_0.L1Mm, 80.0);
					double num36 = Math.Max((!(rebarScheduleRowItem_0.L3Mm <= 0.0)) ? rebarScheduleRowItem_0.L3Mm : num35, 80.0);
					double val = Math.Max(num35, num36);
					double num37 = 186.0 * num2;
					double num38 = num5 - num4;
					double num39 = num38 * Math.Max(0.65, num35 / Math.Max(val, 1.0));
					double num40 = num38 * Math.Max(0.65, num36 / Math.Max(val, 1.0));
					double num41 = (num - num37) * 0.5;
					double num42 = num41 + num37;
					double num43 = num5;
					double num44 = num43 - num39;
					double num45 = num43 - num40;
					StreamGeometry streamGeometry4 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
					{
						streamGeometryContext4.BeginFigure(new Point(num41, num44), isFilled: false, isClosed: false);
						streamGeometryContext4.LineTo(new Point(num41, num43), isStroked: true, isSmoothJoin: true);
						streamGeometryContext4.LineTo(new Point(num42, num43), isStroked: true, isSmoothJoin: true);
						streamGeometryContext4.LineTo(new Point(num42, num45), isStroked: true, isSmoothJoin: true);
					}
					((Freezable)streamGeometry4).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry4);
					YfVsPHC9dY9(text2, num41 - num3, (num44 + num43) * 0.5, -90.0);
					YfVsPHC9dY9(text3, (num41 + num42) * 0.5, num43 + num3);
					YfVsPHC9dY9(string.IsNullOrEmpty(text4) ? text2 : text4, num42 + num3, (num45 + num43) * 0.5, 90.0);
					break;
				}
				case "16":
				{
					double num21 = 176.0 * num2;
					double num22 = 24.0 * num2;
					double num23 = num22 * 0.5;
					double num24 = 24.0 * num2;
					double num25 = (num - num21) * 0.5;
					double num26 = num25 + num21;
					double num27 = num5;
					double num28 = num27 - num22;
					StreamGeometry streamGeometry2 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
					{
						streamGeometryContext2.BeginFigure(new Point(num25 + num24, num28), isFilled: false, isClosed: false);
						streamGeometryContext2.LineTo(new Point(num25 + num23, num28), isStroked: true, isSmoothJoin: true);
						streamGeometryContext2.ArcTo(new Point(num25 + num23, num27), new Size(num23, num23), 0.0, isLargeArc: false, SweepDirection.Counterclockwise, isStroked: true, isSmoothJoin: true);
						streamGeometryContext2.LineTo(new Point(num26 - num23, num27), isStroked: true, isSmoothJoin: true);
						streamGeometryContext2.ArcTo(new Point(num26 - num23, num28), new Size(num23, num23), 0.0, isLargeArc: false, SweepDirection.Counterclockwise, isStroked: true, isSmoothJoin: true);
						streamGeometryContext2.LineTo(new Point(num26 - num24, num28), isStroked: true, isSmoothJoin: true);
					}
					((Freezable)streamGeometry2).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry2);
					string text11 = ((!string.IsNullOrEmpty(text2)) ? text2 : text6);
					string string_4 = ((!string.IsNullOrEmpty(text4)) ? text4 : text11);
					if (includeHooks)
					{
						YfVsPHC9dY9(text11, num25 - num3, (num28 + num27) * 0.5, -90.0);
						YfVsPHC9dY9(string_4, num26 + num3, (num28 + num27) * 0.5, 90.0);
					}
					YfVsPHC9dY9(text3, (num25 + num26) * 0.5, num27 + num3);
					break;
				}
				case "03":
				{
					double num29 = 186.0 * num2;
					double num30 = (num - num29) * 0.5;
					double num31 = num30 + 0.36 * num29;
					double num32 = num30 + num29;
					double num33 = num4;
					double num34 = num5;
					StreamGeometry streamGeometry3 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
					{
						streamGeometryContext3.BeginFigure(new Point(num30, num33), isFilled: false, isClosed: false);
						streamGeometryContext3.LineTo(new Point(num31, num34), isStroked: true, isSmoothJoin: true);
						streamGeometryContext3.LineTo(new Point(num32, num34), isStroked: true, isSmoothJoin: true);
					}
					((Freezable)streamGeometry3).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry3);
					YfVsPHC9dY9(text2, 0.5 * (num30 + num31) + 8.0 * num2, 0.5 * (num33 + num34) - 4.0 * num2, 0.0, 0.9);
					YfVsPHC9dY9(text3, 0.5 * (num31 + num32), num34 + num3);
					break;
				}
				case "09":
				{
					double num97 = 186.0 * num2;
					double num98 = (num - num97) * 0.5;
					double num99 = num98 + 0.34 * num97;
					double num100 = num98 + 0.66 * num97;
					double num101 = num98 + num97;
					double num102 = num4;
					double num103 = num5;
					StreamGeometry streamGeometry12 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext12 = streamGeometry12.Open())
					{
						streamGeometryContext12.BeginFigure(new Point(num98, num102), isFilled: false, isClosed: false);
						streamGeometryContext12.LineTo(new Point(num99, num102), isStroked: true, isSmoothJoin: true);
						streamGeometryContext12.LineTo(new Point(num100, num103), isStroked: true, isSmoothJoin: true);
						streamGeometryContext12.LineTo(new Point(num101, num103), isStroked: true, isSmoothJoin: true);
					}
					((Freezable)streamGeometry12).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry12);
					YfVsPHC9dY9(text2, 0.5 * (num98 + num99), num102 + num3 * 0.82, 0.0, 0.9);
					YfVsPHC9dY9(text3, 0.5 * (num99 + num100) + 8.0 * num2, 0.5 * (num102 + num103) - 4.0 * num2, 0.0, 0.9);
					YfVsPHC9dY9(text4, 0.5 * (num100 + num101), num103 + num3 * 0.85, 0.0, 0.9);
					break;
				}
				case "T3":
				{
					double num104 = num5 - num4;
					double num105 = Math.Max(10.0 * num2, num104 * 0.5);
					double num106 = num * 0.5;
					double num107 = (num4 + num5) * 0.5;
					double double_10 = Math.Max(2.4 * num2, 0.14 * num105);
					double double_11 = Math.Max(6.0 * num2, 0.44 * num105);
					JZF33obFbqb.DrawEllipse(null, pen, new Point(num106, num107), num105, num105);
					AoQsZFfWgRA(num106, num107, num105, -Math.PI / 4.0, double_10, double_11, out var list_3, out var list_4);
					List<Point>[] array = new List<Point>[2] { list_3, list_4 };
					foreach (List<Point> list2 in array)
					{
						StreamGeometry streamGeometry13 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext13 = streamGeometry13.Open())
						{
							for (int l = 0; l < list2.Count; l++)
							{
								if (l != 0)
								{
									streamGeometryContext13.LineTo(list2[l], isStroked: true, isSmoothJoin: true);
								}
								else
								{
									streamGeometryContext13.BeginFigure(list2[l], isFilled: false, isClosed: false);
								}
							}
						}
						((Freezable)streamGeometry13).Freeze();
						JZF33obFbqb.DrawGeometry(null, pen, streamGeometry13);
					}
					YfVsPHC9dY9((!string.IsNullOrEmpty(text2)) ? ("D=" + text2) : cSMsZO07ibK(null, rebarScheduleRowItem_0.LengthMm, int_), num106, num107 + num105 + num3 * 0.72);
					string text12;
					if (string.IsNullOrEmpty(text6))
					{
						text12 = (string.IsNullOrEmpty(text3) ? text4 : text3);
					}
					else
					{
						text12 = text6;
					}
					if (includeHooks && !string.IsNullOrEmpty(text12))
					{
						double double_12 = Math.Max(0.45, Math.Min(0.75, 0.72));
						YfVsPHC9dY9(text12, num106 + num105 + num3 * 0.85, num107 - num105 * 0.35, 0.0, double_12);
					}
					break;
				}
				case "SP":
				{
					double num7 = 176.0 * num2;
					double num8 = (num - num7) * 0.5;
					double num9 = num8 + num7;
					double num10 = num4;
					double num11 = num5;
					double double_ = (num10 + num11) * 0.5;
					List<Point> list = bN3sZYBajnY(num8, num9, num10, num11);
					StreamGeometry streamGeometry = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						for (int i = 0; i < list.Count; i++)
						{
							if (i == 0)
							{
								streamGeometryContext.BeginFigure(list[i], isFilled: false, isClosed: false);
							}
							else
							{
								streamGeometryContext.LineTo(list[i], isStroked: true, isSmoothJoin: true);
							}
						}
					}
					((Freezable)streamGeometry).Freeze();
					JZF33obFbqb.DrawGeometry(null, pen, streamGeometry);
					if (!string.IsNullOrEmpty(text2))
					{
						YfVsPHC9dY9("D=" + text2, num8 - num3, double_, -90.0, 0.85);
					}
					string text8 = (string.IsNullOrEmpty(text3) ? text4 : ("a=" + text3));
					if (!string.IsNullOrEmpty(text8))
					{
						YfVsPHC9dY9(text8, num * 0.5, num11 + num3, 0.0, 0.88);
					}
					string text9 = ((!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text3)) ? ("H=" + text4) : text6);
					if (!string.IsNullOrEmpty(text9))
					{
						YfVsPHC9dY9(text9, num9 + num3, double_, 90.0, 0.85);
					}
					break;
				}
				}
				JZF33obFbqb.Pop();
				void YfVsPHC9dY9(string text13, double offsetX, double offsetY, double num112 = 0.0, double num109 = 1.0)
				{
					//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
					if (!string.IsNullOrWhiteSpace(text13))
					{
						double num108 = tJt334XFq5q * num109;
						FormattedText formattedText = new FormattedText(text13.Trim(), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Arial"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), num108, eQN33k345Zo);
						double num110 = ((formattedText.Width <= 0.0) ? ((double)text13.Trim().Length * (num108 * 0.56)) : formattedText.Width);
						double num111 = ((formattedText.Height <= 0.0) ? (num108 * 1.15) : formattedText.Height);
						JZF33obFbqb.PushTransform(new TranslateTransform(offsetX, offsetY));
						if (!(Math.Abs(num112) <= 0.01))
						{
							JZF33obFbqb.PushTransform(new RotateTransform(num112));
						}
						JZF33obFbqb.DrawText(formattedText, new Point((0.0 - num110) * 0.5, (0.0 - num111) * 0.5));
						if (!(Math.Abs(num112) <= 0.01))
						{
							JZF33obFbqb.Pop();
						}
						JZF33obFbqb.Pop();
					}
				}
			}
			finally
			{
				if (JZF33obFbqb != null)
				{
					((IDisposable)JZF33obFbqb).Dispose();
				}
			}
			((Freezable)drawingGroup).Freeze();
			DrawingImage drawingImage = new DrawingImage(drawingGroup);
			((Freezable)drawingImage).Freeze();
			return drawingImage;
		}
		catch
		{
			return null;
		}
	}

	public static void oPFsZz0Dyrl(DrawingImage drawingImage_0, string string_0, int int_0 = 600, int int_1 = 360)
	{
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Rect val = ((drawingImage_0?.Drawing != null) ? drawingImage_0.Drawing.Bounds : Rect.Empty);
		int num = Math.Max(240, int_0);
		double val2 = ((!(val.Width <= 1.0) && !(val.Height <= 1.0)) ? (val.Width / val.Height) : ((double)num / (double)Math.Max(60, int_1)));
		int num2 = Math.Max(60, (int)Math.Round((double)num / Math.Max(0.35, val2)));
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			drawingContext.DrawRectangle(Brushes.White, null, new Rect(0.0, 0.0, (double)num, (double)num2));
			if (val.Width <= 0.0 || !(val.Height > 0.0))
			{
				if (drawingImage_0?.Drawing != null)
				{
					double scaleX = (double)num / 300.0;
					double scaleY = (double)num2 / 180.0;
					drawingContext.PushTransform(new ScaleTransform(scaleX, scaleY));
					drawingContext.DrawDrawing(drawingImage_0.Drawing);
					drawingContext.Pop();
				}
			}
			else
			{
				double num3 = 4.0;
				double num4 = Math.Max(10.0, (double)num - 8.0);
				double num5 = Math.Max(10.0, (double)num2 - 8.0);
				double val3 = num4 / val.Width;
				double val4 = num5 / val.Height;
				double num6 = Math.Min(val3, val4);
				double offsetX = num3 - val.Left * num6 + (num4 - val.Width * num6) / 2.0;
				double offsetY = num3 - val.Top * num6 + (num5 - val.Height * num6) / 2.0;
				drawingContext.PushTransform(new TranslateTransform(offsetX, offsetY));
				drawingContext.PushTransform(new ScaleTransform(num6, num6));
				drawingContext.DrawDrawing(drawingImage_0.Drawing);
				drawingContext.Pop();
				drawingContext.Pop();
			}
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(num, num2, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using FileStream stream = new FileStream(string_0, FileMode.Create, FileAccess.Write);
		pngBitmapEncoder.Save(stream);
	}

	public static void iQFsPVYu0cs(IList<RebarScheduleRowItem> ilist_0, string string_0, string string_1, string string_2)
	{
		lessPnfGJ7l(null, string_2, string_0, string_1, ilist_0);
	}

	public static void lessPnfGJ7l(Window window_0, string string_0, string string_1, string string_2, IList<RebarScheduleRowItem> ilist_0, RebarScheduleRenderOptions rebarScheduleRenderOptions_0 = null)
	{
		if (ilist_0 == null || !ilist_0.Any((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow))
		{
			if (window_0 == null)
			{
				MessageBox.Show("Không có dữ liệu thống kê cốt thép 2D để xuất Excel.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show(window_0, "Không có dữ liệu thống kê cốt thép 2D để xuất Excel.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Excel Workbook (*.xlsx)|*.xlsx",
			FileName = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0 : "Bang_Thong_Ke_Thep_2D.xlsx"),
			Title = "Xuất Bảng Thống Kê Khối Lượng Thép 2D ra Excel"
		};
		if (((window_0 == null) ? saveFileDialog.ShowDialog() : saveFileDialog.ShowDialog(window_0)) != true)
		{
			return;
		}
		try
		{
			lUEsPs4Jyvc(saveFileDialog.FileName, string_1, string_2, ilist_0, rebarScheduleRenderOptions_0);
			string messageBoxText = "Đã xuất khối lượng thép 2D ra Excel thành công:\n" + saveFileDialog.FileName + "\n\nBạn có muốn mở file Excel vừa xuất không?";
			if (((window_0 == null) ? MessageBox.Show(messageBoxText, "Xuất Excel thành công", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) : MessageBox.Show(window_0, messageBoxText, "Xuất Excel thành công", MessageBoxButton.YesNo, MessageBoxImage.Asterisk)) == MessageBoxResult.Yes)
			{
				try
				{
					Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
					{
						UseShellExecute = true
					});
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch (Exception ex)
		{
			string messageBoxText2 = "Lỗi khi xuất file Excel:\n" + ex.Message;
			if (window_0 == null)
			{
				MessageBox.Show(messageBoxText2, "Lỗi xuất Excel", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			else
			{
				MessageBox.Show(window_0, messageBoxText2, "Lỗi xuất Excel", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	public static void lUEsPs4Jyvc(string string_0, string string_1, string string_2, IList<RebarScheduleRowItem> ilist_0, RebarScheduleRenderOptions rebarScheduleRenderOptions_0 = null)
	{
		//IL_5e8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e4f: Unknown result type (might be due to invalid IL or missing references)
		if (!string_0.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
		{
			string_0 = Path.ChangeExtension(string_0, ".xlsx");
		}
		RebarScheduleRenderOptions yUQQUjscqjPVaXfUyni9 = rebarScheduleRenderOptions_0 ?? new RebarScheduleRenderOptions();
		int int_ = Math.Max(360, (int)Math.Round(yUQQUjscqjPVaXfUyni9.ImageWidth * 2.0));
		int int_2 = Math.Max(140, (int)Math.Round(yUQQUjscqjPVaXfUyni9.ImageHeight * 2.0));
		double num = Math.Max(120.0, yUQQUjscqjPVaXfUyni9.ImageWidth) / Math.Max(70.0, yUQQUjscqjPVaXfUyni9.ImageHeight);
		double num2 = Math.Max(46.0, Math.Min(180.0, Math.Round(yUQQUjscqjPVaXfUyni9.RowHeight * 0.62)));
		dynamic val = null;
		dynamic val2 = null;
		dynamic val3 = null;
		Dictionary<string, Tuple<string, double>> dictionary = new Dictionary<string, Tuple<string, double>>(StringComparer.Ordinal);
		List<string> list = new List<string>();
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Add();
				val3 = val2.Worksheets[1];
				val3.Name = "THONG KE THEP";
				val3.Cells[1, 1] = ((!string.IsNullOrWhiteSpace(string_1)) ? string_1.ToUpperInvariant() : "BẢNG THỐNG KÊ CỐT THÉP");
				dynamic val4 = val3.Range[val3.Cells[1, 1], val3.Cells[1, 10]];
				val4.Merge();
				val4.Font.Bold = true;
				val4.Font.Size = 14;
				val4.HorizontalAlignment = -4108;
				val4.VerticalAlignment = -4108;
				val3.Rows[1].RowHeight = 28;
				int num3 = 3;
				int num4 = 4;
				val3.Rows[num3].RowHeight = 20;
				val3.Rows[num4].RowHeight = 22;
				val3.Cells[num3, 1] = "TÊN\nCẤU KIỆN";
				val3.Cells[num3, 2] = "SỐ\nHIỆU";
				val3.Cells[num3, 3] = "HÌNH DẠNG &\nKÍCH THƯỚC (mm)";
				val3.Cells[num3, 4] = "Ø\n(mm)";
				val3.Cells[num3, 5] = "CHIỀU DÀI\n1 THANH (mm)";
				val3.Cells[num3, 6] = "SỐ\nC.KIỆN";
				val3.Cells[num3, 7] = "SỐ THANH";
				val3.Cells[num4, 7] = "MỘT CK";
				val3.Cells[num4, 8] = "TOÀN BỘ";
				val3.Cells[num3, 9] = "TỔNG\nCHIỀU DÀI (m)";
				val3.Cells[num3, 10] = "TỔNG\nTRỌNG LƯỢNG (kg)";
				int[] array = new int[8] { 1, 2, 3, 4, 5, 6, 9, 10 };
				foreach (int num5 in array)
				{
					dynamic val5 = val3.Range[val3.Cells[num3, num5], val3.Cells[num4, num5]];
					val5.Merge();
				}
				dynamic val6 = val3.Range[val3.Cells[num3, 7], val3.Cells[num3, 8]];
				val6.Merge();
				dynamic val7 = val3.Range[val3.Cells[num3, 1], val3.Cells[num4, 10]];
				val7.Font.Bold = true;
				val7.Font.Size = 10;
				val7.WrapText = true;
				val7.Interior.Color = 14277081;
				val7.HorizontalAlignment = -4108;
				val7.VerticalAlignment = -4108;
				val7.Borders.LineStyle = 1;
				val3.Columns[1].ColumnWidth = 18;
				val3.Columns[2].ColumnWidth = 9;
				val3.Columns[3].ColumnWidth = 34;
				val3.Columns[4].ColumnWidth = 9;
				val3.Columns[5].ColumnWidth = 15;
				val3.Columns[6].ColumnWidth = 11;
				val3.Columns[7].ColumnWidth = 11;
				val3.Columns[8].ColumnWidth = 12;
				val3.Columns[9].ColumnWidth = 16;
				val3.Columns[10].ColumnWidth = 18;
				int num6 = num4 + 1;
				int num7 = num6;
				int j = 0;
				List<int> list2 = new List<int>();
				List<int> list3 = new List<int>();
				while (j < ilist_0.Count)
				{
					RebarScheduleRowItem rebarScheduleRowItem = ilist_0[j];
					if (rebarScheduleRowItem != null)
					{
						if (!rebarScheduleRowItem.IsGroupHeaderRow)
						{
							if (!rebarScheduleRowItem.IsSubtotalRow)
							{
								string text = (rebarScheduleRowItem.CompName ?? "").Trim();
								string b = (rebarScheduleRowItem.StoryName ?? "").Trim();
								int num8 = num6;
								int value = Math.Max(1, rebarScheduleRowItem.NumComps);
								for (; j < ilist_0.Count; j++)
								{
									RebarScheduleRowItem rebarScheduleRowItem2 = ilist_0[j];
									if (rebarScheduleRowItem2 == null || rebarScheduleRowItem2.IsGroupHeaderRow || rebarScheduleRowItem2.IsSubtotalRow || !string.Equals((rebarScheduleRowItem2.CompName ?? "").Trim(), text, StringComparison.Ordinal) || !string.Equals((rebarScheduleRowItem2.StoryName ?? "").Trim(), b, StringComparison.Ordinal))
									{
										break;
									}
									val3.Rows[num6].RowHeight = num2;
									int num9 = Math.Max(0, rebarScheduleRowItem2.DiaMm);
									double num10 = S8UsZuwgRj6(num9);
									int num11 = Math.Max(1, rebarScheduleRowItem2.NumComps);
									int num12 = Math.Max(0, rebarScheduleRowItem2.CountPerComp);
									double num13 = Math.Round(rebarScheduleRowItem2.LengthMm);
									if (!yUQQUjscqjPVaXfUyni9.MergeComponentCells)
									{
										val3.Cells[num6, 1] = ((!string.IsNullOrWhiteSpace(text)) ? $"{text} (SL: {num11})" : $"(SL: {num11})");
									}
									val3.Cells[num6, 2] = rebarScheduleRowItem2.BarMark ?? "";
									val3.Cells[num6, 4] = num9;
									val3.Cells[num6, 5] = num13;
									val3.Cells[num6, 6] = num11;
									val3.Cells[num6, 7] = num12;
									val3.Cells[num6, 8].Formula = $"=F{num6}*G{num6}";
									val3.Cells[num6, 9].Formula = $"=ROUND(H{num6}*E{num6}/1000, 2)";
									val3.Cells[num6, 10].Formula = $"=ROUND(I{num6}*{num10.ToString("F3", CultureInfo.InvariantCulture)}, 2)";
									val3.Cells[num6, 5].NumberFormat = "#,##0";
									val3.Cells[num6, 8].NumberFormat = "#,##0";
									val3.Cells[num6, 9].NumberFormat = "#,##0.00";
									val3.Cells[num6, 10].NumberFormat = "#,##0.00";
									dynamic val8 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 10]];
									val8.Borders.LineStyle = 1;
									val8.HorizontalAlignment = -4108;
									val8.VerticalAlignment = -4108;
									string value2 = ((rebarScheduleRowItem2.CustomSegmentLengthsMm != null && rebarScheduleRowItem2.CustomSegmentLengthsMm.Count > 0) ? string.Join(",", rebarScheduleRowItem2.CustomSegmentLengthsMm.Select((double x) => Math.Round(x).ToString(CultureInfo.InvariantCulture))) : "");
									string value3 = ((rebarScheduleRowItem2.CustomPreviewPoints != null && rebarScheduleRowItem2.CustomPreviewPoints.Count > 0) ? string.Join(";", rebarScheduleRowItem2.CustomPreviewPoints.Select((Point p) => $"{Math.Round(p.X)},{Math.Round(p.Y)}")) : "");
									string key = $"{voDsZ1Ajtcs(rebarScheduleRowItem2.ShapeCode)}|{rebarScheduleRowItem2.L1Text}|{rebarScheduleRowItem2.L2Text}|{rebarScheduleRowItem2.L3Text}|{rebarScheduleRowItem2.L4Text}|{rebarScheduleRowItem2.L5Text}|{value2}|{value3}|{rebarScheduleRowItem2.GocText}|{yUQQUjscqjPVaXfUyni9.StrokeWidth}|{yUQQUjscqjPVaXfUyni9.FontSize}|{yUQQUjscqjPVaXfUyni9.ImageWidth}|{yUQQUjscqjPVaXfUyni9.ImageHeight}|{yUQQUjscqjPVaXfUyni9.LineColorHex}|{yUQQUjscqjPVaXfUyni9.TextColorHex}|{yUQQUjscqjPVaXfUyni9.RoundFactor}|{yUQQUjscqjPVaXfUyni9.IncludeHooks}";
									if (!dictionary.TryGetValue(key, out var value4))
									{
										DrawingImage drawingImage = wqysZt4tLrX(rebarScheduleRowItem2, bool_0: true, yUQQUjscqjPVaXfUyni9);
										if (drawingImage != null)
										{
											string text2 = Path.Combine(Path.GetTempPath(), $"ht_shop2d_{Guid.NewGuid():N}.png");
											oPFsZz0Dyrl(drawingImage, text2, int_, int_2);
											Rect val9 = ((drawingImage.Drawing == null) ? Rect.Empty : drawingImage.Drawing.Bounds);
											double item = ((!(val9.Width <= 1.0) && !(val9.Height <= 1.0)) ? (val9.Width / val9.Height) : num);
											value4 = (dictionary[key] = Tuple.Create(text2, item));
											list.Add(text2);
										}
									}
									if (value4 == null || string.IsNullOrEmpty(value4.Item1) || !File.Exists(value4.Item1))
									{
										val3.Cells[num6, 3] = voDsZ1Ajtcs(rebarScheduleRowItem2.ShapeCode);
									}
									else
									{
										try
										{
											dynamic val10 = val3.Cells[num6, 3];
											double num14 = (double)val10.Left;
											double num15 = (double)val10.Top;
											double num16 = (double)val10.Width;
											double num17 = (double)val10.Height;
											double num18 = ((value4.Item2 <= 0.2) ? num : value4.Item2);
											double num19 = Math.Max(10.0, num16 - 6.0);
											double num20 = num19 / num18;
											if (!(num20 <= num17 - 4.0))
											{
												num20 = Math.Max(10.0, num17 - 4.0);
												num19 = num20 * num18;
											}
											double num21 = num14 + (num16 - num19) * 0.5;
											double num22 = num15 + (num17 - num20) * 0.5;
											dynamic val11 = val3.Shapes;
											dynamic val12 = val11.AddPicture(value4.Item1, false, true, num21, num22, num19, num20);
											try
											{
												val12.Placement = 1;
											}
											catch
											{
											}
										}
										catch
										{
											val3.Cells[num6, 3] = voDsZ1Ajtcs(rebarScheduleRowItem2.ShapeCode);
										}
									}
									list2.Add(num6);
									list3.Add(num6);
									num6++;
								}
								int num23 = num6 - 1;
								if (yUQQUjscqjPVaXfUyni9.MergeComponentCells && num23 >= num8)
								{
									string text3 = ((!string.IsNullOrWhiteSpace(text)) ? $"{text}\n(SL: {value})" : $"(SL: {value})");
									val3.Cells[num8, 1] = text3;
									dynamic val13 = val3.Range[val3.Cells[num8, 1], val3.Cells[num23, 1]];
									if (num23 > num8)
									{
										val13.Merge();
									}
									val13.Font.Bold = true;
									val13.WrapText = true;
									val13.HorizontalAlignment = -4108;
									val13.VerticalAlignment = -4108;
								}
							}
							else
							{
								val3.Rows[num6].RowHeight = 23;
								val3.Cells[num6, 1] = ((!string.IsNullOrWhiteSpace(rebarScheduleRowItem.SubtotalLabel)) ? rebarScheduleRowItem.SubtotalLabel : "TỔNG CỘNG");
								dynamic val14 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 8]];
								val14.Merge();
								val14.HorizontalAlignment = -4108;
								val14.VerticalAlignment = -4108;
								if (list2.Count <= 0)
								{
									val3.Cells[num6, 9] = 0.0;
									val3.Cells[num6, 10] = 0.0;
								}
								else
								{
									int value5 = list2.First();
									int value6 = list2.Last();
									val3.Cells[num6, 9].Formula = $"=SUM(I{value5}:I{value6})";
									val3.Cells[num6, 10].Formula = $"=SUM(J{value5}:J{value6})";
								}
								val3.Cells[num6, 9].NumberFormat = "#,##0.00";
								val3.Cells[num6, 10].NumberFormat = "#,##0.00";
								dynamic val15 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 10]];
								val15.Font.Bold = true;
								val15.Interior.Color = 15987699;
								val15.HorizontalAlignment = -4108;
								val15.VerticalAlignment = -4108;
								val15.Borders.LineStyle = 1;
								list2.Clear();
								num6++;
								j++;
							}
						}
						else
						{
							list2.Clear();
							val3.Rows[num6].RowHeight = 24;
							val3.Cells[num6, 1] = (rebarScheduleRowItem.GroupTitle ?? "").Trim();
							dynamic val16 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 10]];
							val16.Merge();
							val16.Font.Bold = true;
							val16.Font.Size = 11;
							val16.Interior.Color = 15132390;
							val16.HorizontalAlignment = -4108;
							val16.VerticalAlignment = -4108;
							val16.Borders.LineStyle = 1;
							num6++;
							j++;
						}
					}
					else
					{
						j++;
					}
				}
				int value7 = Math.Max(num7, num6 - 1);
				List<int> list4 = (from d in (from r in ilist_0
						where r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow && r.DiaMm > 0
						select r.DiaMm).Distinct()
					orderby d
					select d).ToList();
				if (list4.Count > 0 && yUQQUjscqjPVaXfUyni9.IncludeDiameterSummary)
				{
					num6++;
					val3.Rows[num6].RowHeight = 24;
					val3.Cells[num6, 1] = "BẢNG TỔNG HỢP KHỐI LƯỢNG THÉP THEO ĐƯỜNG KÍNH";
					dynamic val17 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 10]];
					val17.Merge();
					val17.Font.Bold = true;
					val17.Font.Size = 11;
					val17.Interior.Color = 14277081;
					val17.HorizontalAlignment = -4108;
					val17.VerticalAlignment = -4108;
					val17.Borders.LineStyle = 1;
					num6++;
					val3.Rows[num6].RowHeight = 22;
					val3.Cells[num6, 1] = "ĐƯỜNG KÍNH (mm)";
					val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 4]].Merge();
					val3.Cells[num6, 5] = "TỔNG SỐ THANH";
					val3.Range[val3.Cells[num6, 5], val3.Cells[num6, 7]].Merge();
					val3.Cells[num6, 8] = "KG/M";
					val3.Cells[num6, 9] = "TỔNG DÀI (m)";
					val3.Cells[num6, 10] = "KHỐI LƯỢNG (kg)";
					dynamic val18 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 10]];
					val18.Font.Bold = true;
					val18.Interior.Color = 15132390;
					val18.HorizontalAlignment = -4108;
					val18.VerticalAlignment = -4108;
					val18.Borders.LineStyle = 1;
					num6++;
					int value8 = num6;
					foreach (int item2 in list4)
					{
						val3.Rows[num6].RowHeight = 21;
						double value9 = S8UsZuwgRj6(item2);
						val3.Cells[num6, 1] = $"Ø{item2}";
						val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 4]].Merge();
						val3.Cells[num6, 5].Formula = $"=ROUND(I{num6}/11.7, 0)";
						val3.Range[val3.Cells[num6, 5], val3.Cells[num6, 7]].Merge();
						val3.Cells[num6, 8] = Math.Round(value9, 3);
						val3.Cells[num6, 9].Formula = $"=ROUND(SUMIF(D{num7}:D{value7}, {item2}, I{num7}:I{value7}), 2)";
						val3.Cells[num6, 10].Formula = $"=ROUND(I{num6}*H{num6}, 2)";
						val3.Cells[num6, 5].NumberFormat = "#,##0";
						val3.Cells[num6, 8].NumberFormat = "0.000";
						val3.Cells[num6, 9].NumberFormat = "#,##0.00";
						val3.Cells[num6, 10].NumberFormat = "#,##0.00";
						dynamic val19 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 10]];
						val19.HorizontalAlignment = -4108;
						val19.VerticalAlignment = -4108;
						val19.Borders.LineStyle = 1;
						num6++;
					}
					int value10 = num6 - 1;
					val3.Rows[num6].RowHeight = 24;
					val3.Cells[num6, 1] = ((!string.IsNullOrWhiteSpace(string_2)) ? string_2.ToUpperInvariant() : "TỔNG CỘNG KHỐI LƯỢNG THÉP");
					val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 8]].Merge();
					val3.Cells[num6, 9].Formula = $"=SUM(I{value8}:I{value10})";
					val3.Cells[num6, 10].Formula = $"=SUM(J{value8}:J{value10})";
					val3.Cells[num6, 9].NumberFormat = "#,##0.00";
					val3.Cells[num6, 10].NumberFormat = "#,##0.00";
					dynamic val20 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 10]];
					val20.Font.Bold = true;
					val20.Interior.Color = 14277081;
					val20.HorizontalAlignment = -4108;
					val20.VerticalAlignment = -4108;
					val20.Borders.LineStyle = 1;
					num6++;
				}
				if (list4.Count > 0 && yUQQUjscqjPVaXfUyni9.IncludeBoqSummary)
				{
					num6++;
					val3.Rows[num6].RowHeight = 24;
					val3.Cells[num6, 1] = "BẢNG TỔNG HỢP KHỐI LƯỢNG THÉP THEO NHÓM ĐƯỜNG KÍNH (DỰ TOÁN)";
					dynamic val21 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 10]];
					val21.Merge();
					val21.Font.Bold = true;
					val21.Font.Size = 11;
					val21.Interior.Color = 14277081;
					val21.HorizontalAlignment = -4108;
					val21.VerticalAlignment = -4108;
					val21.Borders.LineStyle = 1;
					num6++;
					val3.Rows[num6].RowHeight = 22;
					val3.Cells[num6, 1] = "NHÓM ĐƯỜNG KÍNH DỰ TOÁN";
					val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 5]].Merge();
					val3.Cells[num6, 6] = "TỔNG SỐ THANH";
					val3.Range[val3.Cells[num6, 6], val3.Cells[num6, 8]].Merge();
					val3.Cells[num6, 9] = "TỔNG DÀI (m)";
					val3.Cells[num6, 10] = "KHỐI LƯỢNG (kg)";
					dynamic val22 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 10]];
					val22.Font.Bold = true;
					val22.Interior.Color = 15132390;
					val22.HorizontalAlignment = -4108;
					val22.VerticalAlignment = -4108;
					val22.Borders.LineStyle = 1;
					num6++;
					int value11 = num6;
					(string, string, string)[] array2 = new (string, string, string)[3]
					{
						("Thép Ø <= 10 mm (Thép cuộn, thép đai)", $"=ROUND(SUMIF(D{num7}:D{value7}, \"<=10\", I{num7}:I{value7}), 2)", $"=ROUND(SUMIF(D{num7}:D{value7}, \"<=10\", J{num7}:J{value7}), 2)"),
						("Thép 10 mm < Ø <= 18 mm (Thép thanh nhỏ và vừa)", $"=ROUND(SUMIFS(I{num7}:I{value7}, D{num7}:D{value7}, \">10\", D{num7}:D{value7}, \"<=18\"), 2)", $"=ROUND(SUMIFS(J{num7}:J{value7}, D{num7}:D{value7}, \">10\", D{num7}:D{value7}, \"<=18\"), 2)"),
						("Thép Ø > 18 mm (Thép thanh lớn)", $"=ROUND(SUMIF(D{num7}:D{value7}, \">18\", I{num7}:I{value7}), 2)", $"=ROUND(SUMIF(D{num7}:D{value7}, \">18\", J{num7}:J{value7}), 2)")
					};
					for (int i = 0; i < array2.Length; i++)
					{
						(string, string, string) tuple2 = array2[i];
						val3.Rows[num6].RowHeight = 21;
						val3.Cells[num6, 1] = tuple2.Item1;
						val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 5]].Merge();
						val3.Cells[num6, 6].Formula = $"=ROUND(I{num6}/11.7, 0)";
						val3.Range[val3.Cells[num6, 6], val3.Cells[num6, 8]].Merge();
						val3.Cells[num6, 9].Formula = tuple2.Item2;
						val3.Cells[num6, 10].Formula = tuple2.Item3;
						val3.Cells[num6, 6].NumberFormat = "#,##0";
						val3.Cells[num6, 9].NumberFormat = "#,##0.00";
						val3.Cells[num6, 10].NumberFormat = "#,##0.00";
						dynamic val23 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 10]];
						val23.HorizontalAlignment = -4108;
						val23.VerticalAlignment = -4108;
						val23.Borders.LineStyle = 1;
						num6++;
					}
					int value12 = num6 - 1;
					val3.Rows[num6].RowHeight = 23;
					val3.Cells[num6, 1] = "TỔNG CỘNG THEO NHÓM ĐƯỜNG KÍNH";
					val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 5]].Merge();
					val3.Cells[num6, 6].Formula = $"=SUM(F{value11}:F{value12})";
					val3.Range[val3.Cells[num6, 6], val3.Cells[num6, 8]].Merge();
					val3.Cells[num6, 9].Formula = $"=SUM(I{value11}:I{value12})";
					val3.Cells[num6, 10].Formula = $"=SUM(J{value11}:J{value12})";
					val3.Cells[num6, 6].NumberFormat = "#,##0";
					val3.Cells[num6, 9].NumberFormat = "#,##0.00";
					val3.Cells[num6, 10].NumberFormat = "#,##0.00";
					dynamic val24 = val3.Range[val3.Cells[num6, 1], val3.Cells[num6, 10]];
					val24.Font.Bold = true;
					val24.Interior.Color = 14277081;
					val24.HorizontalAlignment = -4108;
					val24.VerticalAlignment = -4108;
					val24.Borders.LineStyle = 1;
				}
				if (File.Exists(string_0))
				{
					File.Delete(string_0);
				}
				val2.SaveAs(string_0, 51);
				return;
			}
			throw new InvalidOperationException("Máy tính chưa cài đặt Microsoft Excel.");
		}
		finally
		{
			if (val3 != null)
			{
				try
				{
					Marshal.FinalReleaseComObject(val3);
				}
				catch
				{
				}
			}
			if (val2 != null)
			{
				try
				{
					val2.Close(false);
				}
				catch
				{
				}
				try
				{
					Marshal.FinalReleaseComObject(val2);
				}
				catch
				{
				}
			}
			if (val != null)
			{
				try
				{
					val.Quit();
				}
				catch
				{
				}
				try
				{
					Marshal.FinalReleaseComObject(val);
				}
				catch
				{
				}
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
			foreach (string item3 in list)
			{
				try
				{
					if (File.Exists(item3))
					{
						File.Delete(item3);
					}
				}
				catch
				{
				}
			}
		}
	}

	internal static bool DdGAm3wiqNBqM4vho4QU()
	{
		return BfES08wiOkim8ZLRvbYu == null;
	}
}

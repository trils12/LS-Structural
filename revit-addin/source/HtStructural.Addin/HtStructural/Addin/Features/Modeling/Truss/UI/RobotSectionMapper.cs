using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using HtStructural.Addin.Features.Modeling.Truss.Services;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public static class RobotSectionMapper
{
	internal static object RtEZUQQBZS3uhBqtSCfa;

	public static RobotSectionSpec wQJlNBr3dfO(SteelProfile steelProfile_0, Func<string, string> func_0)
	{
		double num;
		double num2;
		double num3;
		double num4;
		double num5;
		RobotSectionSpec robotSectionSpec2;
		string text;
		if (steelProfile_0 != null)
		{
			num = steelProfile_0.Height / 1000.0;
			num2 = steelProfile_0.Width / 1000.0;
			num3 = steelProfile_0.WebThickness / 1000.0;
			num4 = steelProfile_0.FlangeThickness / 1000.0;
			num5 = steelProfile_0.Gap / 1000.0;
			robotSectionSpec2 = new RobotSectionSpec
			{
				OriginalName = steelProfile_0.Name,
				Name = ((func_0 == null) ? W8RlNhcji2v(steelProfile_0.Name) : func_0(W8RlNhcji2v(steelProfile_0.Name)))
			};
			text = (steelProfile_0.Category ?? string.Empty).ToUpperInvariant();
			if (text != null)
			{
				switch (text.Length)
				{
				case 15:
					goto IL_016e;
				case 6:
					goto IL_01da;
				case 9:
					goto IL_0261;
				case 7:
					goto IL_02b7;
				case 8:
					goto IL_030d;
				case 10:
					goto IL_036f;
				}
			}
			goto IL_00a6;
		}
		return QOKlNGHtBqA(func_0, "Thanh khong gan tiet dien");
		IL_036f:
		if (!(text == "PIPE_ROUND"))
		{
			goto IL_00a6;
		}
		robotSectionSpec2.Shape = RobotSectionShape.Tube;
		robotSectionSpec2.SectionTypeCode = 4;
		robotSectionSpec2.H = num;
		robotSectionSpec2.B = num;
		robotSectionSpec2.Tw = num3;
		robotSectionSpec2.Tf = num3;
		goto IL_00f4;
		IL_01da:
		char c = text[0];
		if (c == 'H')
		{
			if (!(text == "H_BEAM"))
			{
				goto IL_00a6;
			}
		}
		else if (c != 'I' || !(text == "I_BEAM"))
		{
			goto IL_00a6;
		}
		robotSectionSpec2.Shape = RobotSectionShape.ISection;
		robotSectionSpec2.SectionTypeCode = 2;
		robotSectionSpec2.H = num;
		robotSectionSpec2.B = num2;
		robotSectionSpec2.Tf = ((num4 <= 0.0) ? num3 : num4);
		robotSectionSpec2.Tw = num3;
		goto IL_00f4;
		IL_030d:
		if (!(text == "BOX_RECT"))
		{
			goto IL_00a6;
		}
		robotSectionSpec2.Shape = RobotSectionShape.Box;
		robotSectionSpec2.SectionTypeCode = 1;
		robotSectionSpec2.H = num;
		robotSectionSpec2.B = ((num2 <= 0.0) ? num : num2);
		robotSectionSpec2.Tw = num3;
		robotSectionSpec2.Tf = ((num4 <= 0.0) ? num3 : num4);
		goto IL_00f4;
		IL_02b7:
		if (!(text == "L_ANGLE"))
		{
			goto IL_00a6;
		}
		robotSectionSpec2.Shape = RobotSectionShape.Angle;
		robotSectionSpec2.SectionTypeCode = 7;
		robotSectionSpec2.H = num;
		robotSectionSpec2.B = num2;
		robotSectionSpec2.Tw = num3;
		robotSectionSpec2.Tf = ((num4 <= 0.0) ? num3 : num4);
		goto IL_00f4;
		IL_0261:
		if (!(text == "C_CHANNEL"))
		{
			goto IL_00a6;
		}
		robotSectionSpec2.Shape = RobotSectionShape.Channel;
		robotSectionSpec2.SectionTypeCode = 6;
		robotSectionSpec2.H = num;
		robotSectionSpec2.B = num2;
		robotSectionSpec2.Tf = ((num4 <= 0.0) ? num3 : num4);
		robotSectionSpec2.Tw = num3;
		goto IL_00f4;
		IL_00a6:
		if (num4 <= 0.0 || !(num2 > 0.0) || !(Math.Abs(num2 - num) > 1E-06))
		{
			if (!(num2 > 0.0) || (steelProfile_0.Name != null && steelProfile_0.Name.ToUpperInvariant().Contains("ONG")))
			{
				robotSectionSpec2.Shape = RobotSectionShape.Tube;
				robotSectionSpec2.SectionTypeCode = 4;
				robotSectionSpec2.H = num;
				robotSectionSpec2.B = num;
				robotSectionSpec2.Tw = num3;
				robotSectionSpec2.Tf = num3;
			}
			else
			{
				robotSectionSpec2.Shape = RobotSectionShape.Box;
				robotSectionSpec2.SectionTypeCode = 1;
				robotSectionSpec2.H = num;
				robotSectionSpec2.B = ((num2 <= 0.0) ? num : num2);
				robotSectionSpec2.Tw = num3;
				robotSectionSpec2.Tf = num3;
			}
		}
		else
		{
			robotSectionSpec2.Shape = RobotSectionShape.ISection;
			robotSectionSpec2.SectionTypeCode = 2;
			robotSectionSpec2.H = num;
			robotSectionSpec2.B = num2;
			robotSectionSpec2.Tf = num4;
			robotSectionSpec2.Tw = num3;
		}
		goto IL_00f4;
		IL_00f4:
		string text2 = Validate(robotSectionSpec2);
		if (text2 == null)
		{
			return robotSectionSpec2;
		}
		RobotSectionSpec robotSectionSpec3 = QOKlNGHtBqA(func_0, $"Tiet dien '{steelProfile_0.Name}': {text2} - dung hop 100x100x4 thay the");
		robotSectionSpec3.OriginalName = steelProfile_0.Name;
		return robotSectionSpec3;
		IL_016e:
		if (!(text == "LL_DOUBLE_ANGLE"))
		{
			goto IL_00a6;
		}
		robotSectionSpec2.Shape = RobotSectionShape.DblAngle;
		robotSectionSpec2.SectionTypeCode = 1;
		robotSectionSpec2.H = num;
		robotSectionSpec2.B = num2 * 2.0 + num5;
		robotSectionSpec2.Tw = num3;
		robotSectionSpec2.Tf = ((num4 <= 0.0) ? num3 : num4);
		robotSectionSpec2.Gap = num5;
		goto IL_00f4;
	}

	private static string Validate(RobotSectionSpec s)
	{
		if (s.H > 0.0)
		{
			if (s.Tw > 0.0)
			{
				if (s.Shape != RobotSectionShape.Tube)
				{
					if (s.B > 0.0)
					{
						if (s.Tf > 0.0)
						{
							if (s.Tf < s.H / 2.0)
							{
								if (s.Tw < s.B / 2.0)
								{
									return null;
								}
								return "be day bung >= nua be rong";
							}
							return "be day canh >= nua chieu cao";
						}
						return "be day canh <= 0";
					}
					return "be rong <= 0";
				}
				if (!(s.Tw >= s.H / 2.0))
				{
					return null;
				}
				return "be day thanh >= ban kinh ong";
			}
			return "be day <= 0";
		}
		return "chieu cao <= 0";
	}

	private static RobotSectionSpec QOKlNGHtBqA(Func<string, string> func_0, string string_0)
	{
		return new RobotSectionSpec
		{
			Name = ((func_0 == null) ? "TR_MAC_DINH" : func_0("TR_MAC_DINH")),
			OriginalName = "TR_MAC_DINH",
			Shape = RobotSectionShape.Box,
			SectionTypeCode = 1,
			H = 0.1,
			B = 0.1,
			Tf = 0.004,
			Tw = 0.004,
			Warning = string_0
		};
	}

	public static string W8RlNhcji2v(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string text = string_0.Replace('Đ', 'D').Replace('đ', 'd').Normalize(NormalizationForm.FormD);
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			string text2 = text;
			foreach (char c in text2)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
				{
					stringBuilder.Append(c);
				}
			}
			string text3 = stringBuilder.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
			StringBuilder stringBuilder2 = new StringBuilder(text3.Length);
			bool flag = false;
			text2 = text3;
			foreach (char c2 in text2)
			{
				if ((c2 >= 'A' && c2 <= 'Z') || (c2 >= '0' && c2 <= '9') || c2 == '.' || c2 == '-')
				{
					stringBuilder2.Append(c2);
					flag = false;
				}
				else if (!flag)
				{
					stringBuilder2.Append('_');
					flag = true;
				}
			}
			string text4 = stringBuilder2.ToString().Trim('_');
			if (text4.Length == 0)
			{
				text4 = "SEC";
			}
			string text5 = "TR_" + text4;
			if (text5.Length > 40)
			{
				text5 = text5.Substring(0, 40).TrimEnd('_', '.');
			}
			return text5;
		}
		return "TR_MAC_DINH";
	}

	public static Func<string, string> c8rlNw4RVTM()
	{
		HashSet<string> E7WJBmWXv9I = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		return (string baseName) =>
		{
			if (string.IsNullOrEmpty(baseName))
			{
				baseName = "TR_MAC_DINH";
			}
			if (!E7WJBmWXv9I.Add(baseName))
			{
				int num = 2;
				string text;
				while (true)
				{
					if (num >= 1000)
					{
						return baseName + "_X";
					}
					text = baseName + "_" + num;
					if (text.Length > 40)
					{
						text = baseName.Substring(0, Math.Max(1, 36)) + "_" + num;
					}
					if (E7WJBmWXv9I.Add(text))
					{
						break;
					}
					num++;
				}
				return text;
			}
			return baseName;
		};
	}

	internal static bool MPpeCXQBPytYm0nYIcda()
	{
		return RtEZUQQBZS3uhBqtSCfa == null;
	}
}

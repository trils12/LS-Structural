using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using HtStructural.Addin.Features.Modeling.Truss.Services;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public static class EtabsSectionMapper
{
	private static object txRotIQvGF1jSPOZL0ny;

	public static EtabsSectionSpec VrRlx9UM5In(SteelProfile steelProfile_0, Func<string, string> func_0)
	{
		double num;
		double num2;
		double num3;
		double num4;
		double dis;
		EtabsSectionSpec etabsSectionSpec2;
		string text;
		if (steelProfile_0 != null)
		{
			num = steelProfile_0.Height / 1000.0;
			num2 = steelProfile_0.Width / 1000.0;
			num3 = steelProfile_0.WebThickness / 1000.0;
			num4 = steelProfile_0.FlangeThickness / 1000.0;
			dis = steelProfile_0.Gap / 1000.0;
			etabsSectionSpec2 = new EtabsSectionSpec
			{
				OriginalName = steelProfile_0.Name,
				Name = ((func_0 == null) ? WbxlxmN0Q64(steelProfile_0.Name) : func_0(WbxlxmN0Q64(steelProfile_0.Name)))
			};
			text = (steelProfile_0.Category ?? string.Empty).ToUpperInvariant();
			if (text != null)
			{
				switch (text.Length)
				{
				case 15:
					goto IL_014d;
				case 6:
					goto IL_01a4;
				case 9:
					goto IL_0224;
				case 7:
					goto IL_0263;
				case 8:
					goto IL_02b1;
				case 10:
					goto IL_02fc;
				}
			}
			goto IL_00a0;
		}
		return nZClxx6iMvs(func_0, "Thanh khong gan tiet dien");
		IL_00a0:
		if (num4 <= 0.0)
		{
			if (!(num2 > 0.0) || !(Math.Abs(num2 - num) >= 1E-09))
			{
				etabsSectionSpec2.Shape = EtabsSectionShape.Pipe;
				etabsSectionSpec2.T3 = num;
				etabsSectionSpec2.Tw = num3;
			}
			else
			{
				etabsSectionSpec2.Shape = EtabsSectionShape.Tube;
				etabsSectionSpec2.T3 = num;
				etabsSectionSpec2.T2 = num2;
				etabsSectionSpec2.Tw = num3;
				etabsSectionSpec2.Tf = num3;
			}
		}
		else
		{
			etabsSectionSpec2.Shape = EtabsSectionShape.ISection;
			etabsSectionSpec2.T3 = num;
			etabsSectionSpec2.T2 = num2;
			etabsSectionSpec2.Tf = num4;
			etabsSectionSpec2.Tw = num3;
			etabsSectionSpec2.T2b = num2;
			etabsSectionSpec2.Tfb = num4;
		}
		goto IL_00d6;
		IL_01a4:
		char c = text[0];
		if (c == 'H')
		{
			if (!(text == "H_BEAM"))
			{
				goto IL_00a0;
			}
		}
		else if (c != 'I' || !(text == "I_BEAM"))
		{
			goto IL_00a0;
		}
		etabsSectionSpec2.Shape = EtabsSectionShape.ISection;
		etabsSectionSpec2.T3 = num;
		etabsSectionSpec2.T2 = num2;
		etabsSectionSpec2.Tf = num4;
		etabsSectionSpec2.Tw = num3;
		etabsSectionSpec2.T2b = num2;
		etabsSectionSpec2.Tfb = num4;
		goto IL_00d6;
		IL_0224:
		if (!(text == "C_CHANNEL"))
		{
			goto IL_00a0;
		}
		etabsSectionSpec2.Shape = EtabsSectionShape.Channel;
		etabsSectionSpec2.T3 = num;
		etabsSectionSpec2.T2 = num2;
		etabsSectionSpec2.Tf = num4;
		etabsSectionSpec2.Tw = num3;
		goto IL_00d6;
		IL_00d6:
		string text2 = Validate(etabsSectionSpec2);
		if (text2 == null)
		{
			return etabsSectionSpec2;
		}
		EtabsSectionSpec etabsSectionSpec3 = nZClxx6iMvs(func_0, $"Tiết diện '{steelProfile_0.Name}': {text2} — dùng hộp 100x100x4 thay thế");
		etabsSectionSpec3.OriginalName = steelProfile_0.Name;
		return etabsSectionSpec3;
		IL_014d:
		if (!(text == "LL_DOUBLE_ANGLE"))
		{
			goto IL_00a0;
		}
		etabsSectionSpec2.Shape = EtabsSectionShape.DblAngle;
		etabsSectionSpec2.T3 = num;
		etabsSectionSpec2.T2 = num2;
		etabsSectionSpec2.Tw = num3;
		etabsSectionSpec2.Tf = ((num4 <= 0.0) ? num3 : num4);
		etabsSectionSpec2.Dis = dis;
		goto IL_00d6;
		IL_02b1:
		if (!(text == "BOX_RECT"))
		{
			goto IL_00a0;
		}
		etabsSectionSpec2.Shape = EtabsSectionShape.Tube;
		etabsSectionSpec2.T3 = num;
		etabsSectionSpec2.T2 = num2;
		etabsSectionSpec2.Tw = num3;
		etabsSectionSpec2.Tf = ((num4 <= 0.0) ? num3 : num4);
		goto IL_00d6;
		IL_0263:
		if (!(text == "L_ANGLE"))
		{
			goto IL_00a0;
		}
		etabsSectionSpec2.Shape = EtabsSectionShape.Angle;
		etabsSectionSpec2.T3 = num;
		etabsSectionSpec2.T2 = num2;
		etabsSectionSpec2.Tw = num3;
		etabsSectionSpec2.Tf = ((num4 <= 0.0) ? num3 : num4);
		goto IL_00d6;
		IL_02fc:
		if (!(text == "PIPE_ROUND"))
		{
			goto IL_00a0;
		}
		etabsSectionSpec2.Shape = EtabsSectionShape.Pipe;
		etabsSectionSpec2.T3 = num;
		etabsSectionSpec2.Tw = num3;
		goto IL_00d6;
	}

	private static string Validate(EtabsSectionSpec s)
	{
		if (s.T3 > 0.0)
		{
			if (s.Tw > 0.0)
			{
				if (s.Shape != EtabsSectionShape.Pipe)
				{
					if (s.T2 > 0.0)
					{
						if (s.Tf > 0.0)
						{
							if (s.Tf < s.T3 / 2.0)
							{
								if (s.Tw < s.T2 / 2.0)
								{
									return null;
								}
								return "bề dày bụng >= nửa bề rộng";
							}
							return "bề dày cánh >= nửa chiều cao";
						}
						return "bề dày cánh <= 0";
					}
					return "bề rộng <= 0";
				}
				if (s.Tw < s.T3 / 2.0)
				{
					return null;
				}
				return "bề dày thành >= bán kính ống";
			}
			return "bề dày <= 0";
		}
		return "chiều cao <= 0";
	}

	private static EtabsSectionSpec nZClxx6iMvs(Func<string, string> func_0, string string_0)
	{
		return new EtabsSectionSpec
		{
			Name = ((func_0 == null) ? "TR_MAC_DINH" : func_0("TR_MAC_DINH")),
			OriginalName = "TR_MAC_DINH",
			Shape = EtabsSectionShape.Tube,
			T3 = 0.1,
			T2 = 0.1,
			Tf = 0.004,
			Tw = 0.004,
			Warning = string_0
		};
	}

	public static string WbxlxmN0Q64(string string_0)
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
				if ((c2 < 'A' || c2 > 'Z') && (c2 < '0' || c2 > '9') && c2 != '.' && c2 != '-')
				{
					if (!flag)
					{
						stringBuilder2.Append('_');
						flag = true;
					}
				}
				else
				{
					stringBuilder2.Append(c2);
					flag = false;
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

	public static Func<string, string> Qdrlxj2PNaM()
	{
		HashSet<string> REeJvHS11tN = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		return (string baseName) =>
		{
			if (string.IsNullOrEmpty(baseName))
			{
				baseName = "TR_MAC_DINH";
			}
			if (REeJvHS11tN.Add(baseName))
			{
				return baseName;
			}
			for (int i = 2; i < 1000; i++)
			{
				string text = baseName + "_" + i;
				if (text.Length > 40)
				{
					text = baseName.Substring(0, Math.Max(1, 36)) + "_" + i;
				}
				if (REeJvHS11tN.Add(text))
				{
					return text;
				}
			}
			return baseName + "_X";
		};
	}

	internal static bool gwGG78Qvhc3XJoH3Je6E()
	{
		return txRotIQvGF1jSPOZL0ny == null;
	}
}

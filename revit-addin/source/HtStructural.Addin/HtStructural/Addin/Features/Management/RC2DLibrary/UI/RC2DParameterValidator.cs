using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public static class RC2DParameterValidator
{
	internal static object jJ8Vmbw5guV4HRoTdkND;

	public static double kcaLIOQoo5A(double double_0, string string_0, double double_1 = 20000.0)
	{
		if (double.IsNaN(double_0) || double.IsInfinity(double_0) || double_0 <= 0.0 || double_0 > double_1)
		{
			throw new InvalidOperationException(string_0 + ": phải lớn hơn 0 và không vượt " + double_1 + ".");
		}
		return double_0;
	}

	public static int Integer(double value, object name, int min, int max)
	{
		if (double.IsNaN(value) || double.IsInfinity(value) || value != Math.Truncate(value) || value < (double)min || value > (double)max)
		{
			throw new InvalidOperationException((string)name + ": yêu cầu số nguyên trong khoảng " + min + ".." + max + ".");
		}
		return (int)value;
	}

	public static int Hook(RC2DComponent source, string end)
	{
		int num = source.Text("HT_Hook_" + end + "_Type", "135") switch
		{
			"135" => 135, 
			"180" => 180, 
			"90" => 90, 
			"NONE" => 0, 
			_ => -1, 
		};
		if (num >= 0)
		{
			if (source.Parameters.ContainsKey("HT_Hook_" + end + "_Angle_deg") && source.Number("HT_Hook_" + end + "_Angle_deg", num) != (double)num)
			{
				throw new InvalidOperationException(source.Id + ": góc móc và kiểu móc không khớp.");
			}
			return num;
		}
		throw new InvalidOperationException(source.Id + ": mốc dầm hỗ trợ móc NONE/90/135/180.");
	}

	public static RC2DBeamSectionModel FvuLIqwRTiO(RC2DBeamProfile rC2DBeamProfile_0)
	{
		if (rC2DBeamProfile_0 == null || !(rC2DBeamProfile_0.HostCategory == "SECTION"))
		{
			if (rC2DBeamProfile_0 == null || string.IsNullOrWhiteSpace(rC2DBeamProfile_0.Id) || rC2DBeamProfile_0.HostCategory != "BEAM" || rC2DBeamProfile_0.Components == null || rC2DBeamProfile_0.Components.Count == 0 || rC2DBeamProfile_0.Components.Count > 20)
			{
				throw new InvalidOperationException("DesignProfile dầm thiếu dữ liệu hoặc vượt 20 component.");
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (RC2DComponent component in rC2DBeamProfile_0.Components)
			{
				if (component == null || string.IsNullOrWhiteSpace(component.Id) || !hashSet.Add(component.Id) || component.Parameters == null)
				{
					throw new InvalidOperationException("Component thiếu/trùng identity hoặc tham số.");
				}
				if (Enumerable.Contains(new string[4] { "SEC_RECT", "BAR_ROW", "ST_RECT", "ST_CROSSTIE" }, component.Code))
				{
					string[] first;
					if (component.Code == "SEC_RECT")
					{
						first = new string[3] { "HT_B", "HT_H", "HT_Cover" };
					}
					else
					{
						first = ((component.Code == "BAR_ROW") ? new string[4] { "HT_Bar_Count", "HT_Bar_Dia", "HT_Layer_Index", "HT_Bar_Role" } : new string[10] { "HT_Bar_Dia", "HT_Bar_Spacing", "HT_Leg_Count", "HT_Bend_Radius", "HT_Hook_Start_Type", "HT_Hook_End_Type", "HT_Hook_Start_Angle_deg", "HT_Hook_End_Angle_deg", "HT_Hook_Start_Length", "HT_Hook_End_Length" });
					}
					HashSet<string> hashSet2 = new HashSet<string>(first.Concat(new string[3] { "HT_Rotation_deg", "HT_Offset_X", "HT_Offset_Y" }));
					foreach (string key in component.Parameters.Keys)
					{
						if (!hashSet2.Contains(key))
						{
							throw new InvalidOperationException(component.Id + ": chưa hỗ trợ đầu vào " + key + ".");
						}
					}
					string[] array = new string[2] { "HT_Rotation_deg", "HT_Offset_Y" };
					foreach (string text in array)
					{
						if (component.Number(text, 0.0) != 0.0)
						{
							throw new InvalidOperationException(component.Id + ": chưa hỗ trợ " + text + " khác 0.");
						}
					}
					if (component.Code != "ST_CROSSTIE" && component.Number("HT_Offset_X", 0.0) != 0.0)
					{
						throw new InvalidOperationException(component.Id + ": chỉ đai phụ hỗ trợ lệch X ở mốc này.");
					}
					continue;
				}
				throw new InvalidOperationException("Profile dầm chưa hỗ trợ: " + component.Code);
			}
			List<RC2DComponent> list = rC2DBeamProfile_0.Components.Where((RC2DComponent c) => c.Code == "SEC_RECT").ToList();
			List<RC2DComponent> list2 = rC2DBeamProfile_0.Components.Where((RC2DComponent c) => c.Code == "ST_RECT").ToList();
			if (list.Count != 1 || list2.Count != 1)
			{
				throw new InvalidOperationException("Profile phải có một tiết diện và một đai ngoài.");
			}
			RC2DComponent rC2DComponent2 = list[0];
			RC2DComponent rC2DComponent3 = list2[0];
			RC2DBeamSectionModel rC2DBeamSectionModel2 = new RC2DBeamSectionModel
			{
				Profile = rC2DBeamProfile_0,
				Tie = rC2DComponent3,
				B = kcaLIOQoo5A(rC2DComponent2.Number("HT_B", 0.0), "HT_B"),
				H = kcaLIOQoo5A(rC2DComponent2.Number("HT_H", 0.0), "HT_H"),
				Cover = kcaLIOQoo5A(rC2DComponent2.Number("HT_Cover", 35.0), "HT_Cover", 500.0),
				TieDia = kcaLIOQoo5A(rC2DComponent3.Number("HT_Bar_Dia", 12.0), "Đường kính đai", 80.0)
			};
			rC2DBeamSectionModel2.Radius = kcaLIOQoo5A(rC2DComponent3.Number("HT_Bend_Radius", 3.0 * rC2DBeamSectionModel2.TieDia), "Bán kính tim đai", 1000.0);
			rC2DBeamSectionModel2.HookLength = kcaLIOQoo5A(rC2DComponent3.Number("HT_Hook_Start_Length", 10.0 * rC2DBeamSectionModel2.TieDia), "Đoạn thẳng móc", 2000.0);
			kcaLIOQoo5A(rC2DComponent3.Number("HT_Hook_End_Length", rC2DBeamSectionModel2.HookLength), "Đoạn thẳng móc cuối", 2000.0);
			if (!(rC2DBeamSectionModel2.Radius < rC2DBeamSectionModel2.TieDia / 2.0))
			{
				double num = rC2DBeamSectionModel2.B - 2.0 * rC2DBeamSectionModel2.Cover - rC2DBeamSectionModel2.TieDia;
				double num2 = rC2DBeamSectionModel2.H - 2.0 * rC2DBeamSectionModel2.Cover - rC2DBeamSectionModel2.TieDia;
				if (!(Math.Min(num, num2) > 2.0 * rC2DBeamSectionModel2.Radius + 1.0))
				{
					throw new InvalidOperationException("Tiết diện không đủ cho lớp bảo vệ và bán kính đai.");
				}
				if (Integer(rC2DComponent3.Number("HT_Leg_Count", 2.0), "HT_Leg_Count", 2, 2) == 2)
				{
					Hook(rC2DComponent3, "Start");
					Hook(rC2DComponent3, "End");
					foreach (RC2DComponent item in rC2DBeamProfile_0.Components.Where((RC2DComponent c) => c.Code == "BAR_ROW"))
					{
						string text2 = item.Text("HT_Bar_Role", "");
						if (!text2.StartsWith("BEAM_TOP", StringComparison.Ordinal) && !text2.StartsWith("BEAM_BOTTOM", StringComparison.Ordinal))
						{
							throw new InvalidOperationException(item.Id + ": thiếu vai trò BEAM_TOP/BEAM_BOTTOM.");
						}
						RC2DBarRow rC2DBarRow2 = new RC2DBarRow
						{
							Source = item,
							Top = text2.StartsWith("BEAM_TOP", StringComparison.Ordinal),
							Layer = Integer(item.Number("HT_Layer_Index", 1.0), "HT_Layer_Index", 1, 3),
							Count = Integer(item.Number("HT_Bar_Count", 0.0), "HT_Bar_Count", 1, 40),
							Dia = kcaLIOQoo5A(item.Number("HT_Bar_Dia", 0.0), "Đường kính thép dọc", 80.0)
						};
						double num3 = rC2DBeamSectionModel2.Cover + rC2DBeamSectionModel2.TieDia / 2.0 + Math.Max(rC2DBeamSectionModel2.Radius, (rC2DBeamSectionModel2.TieDia + rC2DBarRow2.Dia) / 2.0);
						rC2DBarRow2.Width = rC2DBeamSectionModel2.B - 2.0 * num3;
						if (rC2DBarRow2.Width <= 0.0 || (rC2DBarRow2.Count > 1 && rC2DBarRow2.Width / (double)(rC2DBarRow2.Count - 1) - rC2DBarRow2.Dia < Math.Max(25.0, rC2DBarRow2.Dia)))
						{
							throw new InvalidOperationException(item.Id + ": không đủ khoảng hở ngang (quy tắc mặc định max(25 mm, đường kính)).");
						}
						rC2DBeamSectionModel2.Rows.Add(rC2DBarRow2);
					}
					if (rC2DBeamSectionModel2.Rows.Count == 0)
					{
						throw new InvalidOperationException("Profile chưa có hàng thép.");
					}
					double num4 = 0.0;
					double num5 = 0.0;
					bool[] array2 = new bool[2] { true, false };
					foreach (bool top in array2)
					{
						double num6 = rC2DBeamSectionModel2.Cover + rC2DBeamSectionModel2.TieDia;
						int num7 = 1;
						foreach (RC2DBarRow item2 in from r in rC2DBeamSectionModel2.Rows
							where r.Top == top
							orderby r.Layer
							select r)
						{
							if (item2.Layer == num7++)
							{
								item2.Y = (top ? (rC2DBeamSectionModel2.H - num6 - item2.Dia / 2.0) : (num6 + item2.Dia / 2.0));
								num6 += item2.Dia + Math.Max(25.0, item2.Dia);
								if (!top)
								{
									num5 = item2.Y + item2.Dia / 2.0;
								}
								else
								{
									num4 = rC2DBeamSectionModel2.H - item2.Y + item2.Dia / 2.0;
								}
								continue;
							}
							throw new InvalidOperationException("Chỉ số lớp phải liên tiếp và không trùng trên từng mặt.");
						}
					}
					if (num4 + num5 + 25.0 < rC2DBeamSectionModel2.H)
					{
						foreach (RC2DComponent item3 in rC2DBeamProfile_0.Components.Where((RC2DComponent c) => c.Code == "ST_CROSSTIE"))
						{
							double num8 = kcaLIOQoo5A(item3.Number("HT_Bar_Dia", rC2DBeamSectionModel2.TieDia), "Đường kính đai phụ", 80.0);
							double value = item3.Number("HT_Offset_X", 0.0);
							double num9 = kcaLIOQoo5A(item3.Number("HT_Bend_Radius", 3.0 * num8), "Bán kính đai phụ", 1000.0);
							double val = kcaLIOQoo5A(item3.Number("HT_Hook_Start_Length", 10.0 * num8), "Móc đầu đai phụ", 2000.0);
							double val2 = kcaLIOQoo5A(item3.Number("HT_Hook_End_Length", 10.0 * num8), "Móc cuối đai phụ", 2000.0);
							if (!(num9 > num8 / 2.0) || num2 <= 2.0 * num9 + 1.0 || !(Math.Abs(value) + 2.0 * num9 + Math.Max(val, val2) < num / 2.0))
							{
								throw new InvalidOperationException(item3.Id + ": đai phụ/móc vượt vùng tiết diện.");
							}
							Hook(item3, "Start");
							Hook(item3, "End");
							rC2DBeamSectionModel2.CrossTies.Add(item3);
						}
						rC2DBeamSectionModel2.Rows.Sort((RC2DBarRow a, RC2DBarRow b) =>
						{
							if (a.Top == b.Top)
							{
								return a.Layer.CompareTo(b.Layer);
							}
							return (!a.Top) ? 1 : (-1);
						});
						return rC2DBeamSectionModel2;
					}
					throw new InvalidOperationException("Các lớp thép trên/dưới giao nhau.");
				}
				throw new InvalidOperationException("Đai ngoài phải có hai nhánh.");
			}
			throw new InvalidOperationException("Bán kính tim đai nhỏ hơn nửa đường kính.");
		}
		if (string.IsNullOrWhiteSpace(rC2DBeamProfile_0.Id) || rC2DBeamProfile_0.Components == null || rC2DBeamProfile_0.Components.Count != 1 || rC2DBeamProfile_0.Components[0]?.Code != "SEC_RECT")
		{
			throw new InvalidOperationException("Profile SECTION phải chứa đúng một SEC_RECT.");
		}
		RC2DComponent rC2DComponent4 = rC2DBeamProfile_0.Components[0];
		if (string.IsNullOrWhiteSpace(rC2DComponent4.Id) || rC2DComponent4.Parameters == null || rC2DComponent4.Parameters.Keys.Any((string k) => k != "HT_B" && k != "HT_H"))
		{
			throw new InvalidOperationException("Profile SEC_RECT yêu cầu identity và chỉ hai đầu vào HT_B, HT_H.");
		}
		return new RC2DBeamSectionModel
		{
			Profile = rC2DBeamProfile_0,
			B = kcaLIOQoo5A(rC2DComponent4.Number("HT_B", 0.0), "HT_B"),
			H = kcaLIOQoo5A(rC2DComponent4.Number("HT_H", 0.0), "HT_H")
		};
	}

	internal static bool U1FJrXw5a84WQKSb5CJQ()
	{
		return jJ8Vmbw5guV4HRoTdkND == null;
	}
}

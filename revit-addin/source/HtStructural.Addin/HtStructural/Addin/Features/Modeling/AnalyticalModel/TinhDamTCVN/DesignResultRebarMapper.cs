using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

internal static class DesignResultRebarMapper
{
	internal static object v6VcV168bo6nHuHgvv0F;

	public static List<RebarSetModel> FoAjfsRVSrD(MultiSpanDesignResult multiSpanDesignResult_0, int int_0)
	{
		List<RebarSetModel> list = new List<RebarSetModel>();
		if (multiSpanDesignResult_0?.SpanResults == null || multiSpanDesignResult_0.SpanResults.Count == 0)
		{
			return list;
		}
		string bottom_CS = multiSpanDesignResult_0.SpanResults[0].Bottom_CS;
		int num = 0;
		string text = null;
		if (!string.IsNullOrEmpty(bottom_CS) && bottom_CS != "OverLimit")
		{
			string[] array = bottom_CS.Split(new char[1] { '+' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 0)
			{
				foreach (var item3 in tkMjfUoaDq0(array[0]))
				{
					int item = item3.Item1;
					string item2 = item3.Item2;
					num = item;
					text = item2;
					list.Add(new RebarSetModel
					{
						Type = BeamRebarType.BottomMain,
						Quantity = item,
						Diameter = item2,
						LayerIndex = 1,
						StartSupportIndex = 0,
						EndSupportIndex = int_0,
						SplitSide = RebarSplitSide.None,
						SectionIndex = "0,1,2"
					});
				}
			}
		}
		for (int i = 1; i <= int_0; i++)
		{
			SpanRebarResult spanRebarResult = multiSpanDesignResult_0.SpanResults[i - 1];
			string bottom_CS2 = spanRebarResult.Bottom_CS;
			int num2 = 1;
			double num3 = ((spanRebarResult.Width <= 0.0) ? 200.0 : spanRebarResult.Width);
			if (!string.IsNullOrEmpty(bottom_CS2) && bottom_CS2 != "OverLimit")
			{
				List<(int, string, int)> list2 = tkMjfUoaDq0(bottom_CS2, num3);
				bool flag = false;
				foreach (var item4 in list2)
				{
					var (num4, text2, _) = item4;
					if (text2 == text && !flag)
					{
						num4 -= num;
						flag = true;
					}
					if (item4.Item3 > num2)
					{
						num2 = item4.Item3;
					}
					if (num4 > 0)
					{
						list.Add(new RebarSetModel
						{
							Type = BeamRebarType.BottomAdd,
							Quantity = num4,
							Diameter = text2,
							LayerIndex = item4.Item3,
							StartSupportIndex = i - 1,
							EndSupportIndex = i,
							SplitSide = RebarSplitSide.None,
							SectionIndex = "0,1,2"
						});
					}
				}
			}
			string bottom_AddSpan = spanRebarResult.Bottom_AddSpan;
			if (string.IsNullOrEmpty(bottom_AddSpan) || !(bottom_AddSpan != "OverLimit"))
			{
				continue;
			}
			List<(int, string, int)> list3 = tkMjfUoaDq0(bottom_AddSpan, num3);
			int num5 = ((list3.Count > 0) ? list3[0].Item1 : 0);
			int num6 = ((num2 < 2 && num < 3 && (num5 < 2 || !(num3 <= 250.0)) && (num + num5 <= 3 || !(num3 <= 250.0))) ? 1 : (num2 + 1));
			foreach (var (quantity, diameter, _) in list3)
			{
				list.Add(new RebarSetModel
				{
					Type = BeamRebarType.BottomAdd,
					Quantity = quantity,
					Diameter = diameter,
					LayerIndex = num6++,
					StartSupportIndex = i - 1,
					EndSupportIndex = i,
					SplitSide = RebarSplitSide.None,
					SectionIndex = "0,1,2"
				});
			}
		}
		string[] array2 = k6fjfHHckHX(multiSpanDesignResult_0.SpanResults, int_0);
		int num7 = 0;
		string text3 = null;
		if (array2.Length != 0)
		{
			string text4 = null;
			string[] array3 = array2;
			foreach (string text5 in array3)
			{
				if (!string.IsNullOrEmpty(text5) && text5 != "OverLimit")
				{
					text4 = text5;
					break;
				}
			}
			if (!string.IsNullOrEmpty(text4))
			{
				string[] array4 = text4.Split(new char[1] { '+' }, StringSplitOptions.RemoveEmptyEntries);
				if (array4.Length != 0)
				{
					List<(int, string, int)> list4 = tkMjfUoaDq0(array4[0]);
					if (list4.Count > 0)
					{
						(num7, text3, _) = list4[0];
						list.Add(new RebarSetModel
						{
							Type = BeamRebarType.TopMain,
							Quantity = num7,
							Diameter = text3,
							LayerIndex = 1,
							StartSupportIndex = 0,
							EndSupportIndex = int_0,
							SplitSide = RebarSplitSide.None,
							SectionIndex = "0,1,2"
						});
					}
				}
			}
		}
		for (int k = 0; k <= int_0; k++)
		{
			string text6 = array2[k];
			if (string.IsNullOrEmpty(text6) || text6 == "OverLimit")
			{
				continue;
			}
			double double_ = 200.0;
			if (k >= multiSpanDesignResult_0.SpanResults.Count || !(multiSpanDesignResult_0.SpanResults[k].Width > 0.0))
			{
				if (k > 0 && k - 1 < multiSpanDesignResult_0.SpanResults.Count && multiSpanDesignResult_0.SpanResults[k - 1].Width > 0.0)
				{
					double_ = multiSpanDesignResult_0.SpanResults[k - 1].Width;
				}
			}
			else
			{
				double_ = multiSpanDesignResult_0.SpanResults[k].Width;
			}
			List<(int, string, int)> list5 = tkMjfUoaDq0(text6, double_);
			bool flag2 = false;
			foreach (var item5 in list5)
			{
				var (num8, text7, _) = item5;
				if (text7 == text3 && !flag2)
				{
					num8 -= num7;
					flag2 = true;
				}
				if (num8 > 0)
				{
					list.Add(new RebarSetModel
					{
						Type = BeamRebarType.TopAdd,
						Quantity = num8,
						Diameter = text7,
						LayerIndex = item5.Item3,
						StartSupportIndex = k,
						EndSupportIndex = k,
						SplitSide = RebarSplitSide.None,
						SectionIndex = "0,1,2"
					});
				}
			}
		}
		for (int l = 1; l <= int_0; l++)
		{
			SpanRebarResult spanRebarResult2 = multiSpanDesignResult_0.SpanResults[l - 1];
			string stirrup_Support = spanRebarResult2.Stirrup_Support;
			string stirrup_Mid = spanRebarResult2.Stirrup_Mid;
			if (!string.IsNullOrEmpty(stirrup_Support))
			{
				var (value, num9) = pRNjfLTsupe(stirrup_Support);
				double spacingCenter;
				if (string.IsNullOrEmpty(stirrup_Mid))
				{
					double num10 = num9;
					spacingCenter = num10;
				}
				else
				{
					spacingCenter = pRNjfLTsupe(stirrup_Mid).Item2;
				}
				StirrupDistributionType stirrupDist = StirrupDistributionType.Files3Zone;
				if (spanRebarResult2.IsConsole || (spanRebarResult2.SpanLength > 0.0 && spanRebarResult2.SpanLength <= 2000.0))
				{
					stirrupDist = StirrupDistributionType.Uniform;
					spacingCenter = num9;
				}
				list.Add(new RebarSetModel
				{
					Type = BeamRebarType.Stirrup,
					Quantity = 1,
					Diameter = $"D{value}",
					LayerIndex = 1,
					StartSupportIndex = l - 1,
					EndSupportIndex = l,
					StirrupDist = stirrupDist,
					SpacingSupport = num9,
					SpacingCenter = spacingCenter,
					SplitSide = RebarSplitSide.None,
					SectionIndex = "0,1,2"
				});
			}
		}
		return list;
	}

	internal static string[] k6fjfHHckHX(List<SpanRebarResult> list_0, int int_0)
	{
		string[] array = new string[int_0 + 1];
		if (list_0 == null || list_0.Count == 0)
		{
			return array;
		}
		array[0] = list_0[0].Top_Left;
		array[int_0] = list_0[int_0 - 1].Top_Right;
		for (int i = 1; i <= int_0 - 1; i++)
		{
			string top_Right = list_0[i - 1].Top_Right;
			string top_Left = list_0[i].Top_Left;
			double num = zXQjfCosbNl(top_Right);
			double num2 = zXQjfCosbNl(top_Left);
			array[i] = ((num < num2) ? top_Left : top_Right);
		}
		return array;
	}

	internal static List<(int, string, int)> tkMjfUoaDq0(string string_0, double double_0 = 200.0)
	{
		List<(int, string, int)> list = new List<(int, string, int)>();
		if (string.IsNullOrWhiteSpace(string_0) || string_0.Trim() == "OverLimit")
		{
			return list;
		}
		string[] array = string_0.Split('+');
		int result = 0;
		if (array.Length != 0)
		{
			string text = array[0].Trim().ToLower();
			int num = text.IndexOf('d');
			if (num > 0)
			{
				int.TryParse(text.Substring(0, num).Trim(), out result);
			}
		}
		if (result <= 0)
		{
			result = 2;
		}
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim().ToLower();
			int num2 = text2.IndexOf('d');
			if (num2 >= 0)
			{
				string s = text2.Substring(0, num2).Trim();
				string s2 = text2.Substring(num2 + 1).Trim();
				if (int.TryParse(s, out var result2) && int.TryParse(s2, out var result3) && result2 > 0 && result3 > 0)
				{
					list.Add(new ValueTuple<int, string, int>(item3: (i == 0) ? 1 : ((array.Length == 2) ? ((result < 3 && (result2 < 2 || !(double_0 <= 250.0)) && result + result2 <= 3) ? 1 : 2) : ((i == 1) ? 1 : i)), item1: result2, item2: $"D{result3}"));
				}
			}
		}
		return list;
	}

	internal static (int, double) pRNjfLTsupe(string string_0)
	{
		int item = MultiSpanBeamDesigner.PrbjyWMoLr7(string_0);
		double item2 = MultiSpanBeamDesigner.GbfjySh3Ast(string_0);
		return (item, item2);
	}

	internal static double zXQjfCosbNl(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0) && !(string_0.Trim() == "OverLimit"))
		{
			double num = 0.0;
			string[] array = string_0.Split('+');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim().ToLower();
				int num2 = text.IndexOf('d');
				if (num2 >= 0 && int.TryParse(text.Substring(0, num2).Trim(), out var result) && int.TryParse(text.Substring(num2 + 1).Trim(), out var result2))
				{
					num += (double)result * Math.PI * (double)result2 * (double)result2 / 400.0;
				}
			}
			return num;
		}
		return 0.0;
	}

	public static string DQfjfi8gWDh(MultiSpanDesignResult multiSpanDesignResult_0)
	{
		if (multiSpanDesignResult_0?.SpanResults == null || multiSpanDesignResult_0.SpanResults.Count == 0)
		{
			return "—";
		}
		return dvyjfMIZMmR(multiSpanDesignResult_0.SpanResults[0].Bottom_CS);
	}

	public static string yAujfe0HXyI(MultiSpanDesignResult multiSpanDesignResult_0)
	{
		if (multiSpanDesignResult_0?.SpanResults == null || multiSpanDesignResult_0.SpanResults.Count == 0)
		{
			return "—";
		}
		string string_ = "";
		double num = 0.0;
		foreach (SpanRebarResult spanResult in multiSpanDesignResult_0.SpanResults)
		{
			string[] array = new string[2] { spanResult.Top_Left, spanResult.Top_Right };
			foreach (string text in array)
			{
				double num2 = zXQjfCosbNl(text);
				if (!(num2 <= num))
				{
					num = num2;
					string_ = text;
				}
			}
		}
		return dvyjfMIZMmR(string_);
	}

	public static string PAvjflP84Gp(MultiSpanDesignResult multiSpanDesignResult_0)
	{
		if (multiSpanDesignResult_0?.SpanResults == null || multiSpanDesignResult_0.SpanResults.Count == 0)
		{
			return "—";
		}
		SpanRebarResult spanRebarResult = multiSpanDesignResult_0.SpanResults[0];
		var (value, num) = pRNjfLTsupe(spanRebarResult.Stirrup_Support);
		double num3;
		if (string.IsNullOrEmpty(spanRebarResult.Stirrup_Mid))
		{
			double num2 = num;
			num3 = num2;
		}
		else
		{
			num3 = pRNjfLTsupe(spanRebarResult.Stirrup_Mid).Item2;
		}
		if (!(Math.Abs(num - num3) >= 0.1))
		{
			return $"D{value}@{(int)num}";
		}
		return $"D{value}@{(int)num}/{(int)num3}";
	}

	private static string dvyjfMIZMmR(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0) && !(string_0 == "OverLimit"))
		{
			return string.Join("+", (from p in string_0.Split('+')
				select p.Trim().ToLower() into p
				where p.Contains('d')
				select p).Select((string p) =>
			{
				int num = p.IndexOf('d');
				return (p.Substring(0, num) + "D" + p.Substring(num + 1)).ToUpper().Replace("D", "D");
			}));
		}
		return "—";
	}

	internal static bool cjdnjI68vV5ECcbaIX4N()
	{
		return v6VcV168bo6nHuHgvv0F == null;
	}
}

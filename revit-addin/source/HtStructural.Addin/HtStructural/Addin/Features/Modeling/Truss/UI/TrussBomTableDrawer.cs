using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

internal sealed class TrussBomTableDrawer
{
	private enum Al
	{
		L,
		C,
		R
	}

	private readonly DraftingCanvas LInlT5Z9vHA;

	private readonly Action<string> m7LlTuPIUHn;

	internal static object NRJw1JQBOr8GZjVcMKwc;

	public TrussBomTableDrawer(DraftingCanvas draftingCanvas_1, Action<string> action_1)
	{
		LInlT5Z9vHA = draftingCanvas_1;
		m7LlTuPIUHn = action_1 ?? ((Action<string>)((string _) =>
		{
		}));
	}

	public void jWxlTfKevv0(TrussShopDrawingData trussShopDrawingData_0)
	{
		if (trussShopDrawingData_0 != null)
		{
			double num = 0.0;
			num -= bIflTI8jt22(trussShopDrawingData_0, 0.0, num);
			num -= 14.0;
			num -= IJmlTyaCThY(trussShopDrawingData_0, 0.0, num);
			num -= 14.0;
			num -= DinlTShuoUp(trussShopDrawingData_0, 0.0, num);
			m7LlTuPIUHn($"[Table] BOM {trussShopDrawingData_0.Bom.Count} dong, ban ma {trussShopDrawingData_0.PlateBom.Count} dong, cat thanh {trussShopDrawingData_0.Marks.Count} dong");
		}
	}

	private double bIflTI8jt22(TrussShopDrawingData trussShopDrawingData_0, double double_0, double double_1)
	{
		double[] ireadOnlyList_ = new double[7] { 12.0, 58.0, 46.0, 13.0, 26.0, 20.0, 25.0 };
		string[] ireadOnlyList_2 = new string[7] { "TT", "Tiết diện", "Mã hiệu", "SL", "Tổng dài (m)", "kg/m", "Tổng KL (kg)" };
		Al[] ireadOnlyList_3 = new Al[7]
		{
			Al.C,
			Al.L,
			Al.L,
			Al.C,
			Al.R,
			Al.R,
			Al.R
		};
		List<string[]> list = trussShopDrawingData_0.Bom.Select((TrussMemberBomItem r) => new string[7]
		{
			r.No.ToString(CultureInfo.InvariantCulture),
			r.ProfileName,
			r.Marks,
			r.Quantity.ToString(CultureInfo.InvariantCulture),
			r.TotalLengthM.ToString("F2", CultureInfo.InvariantCulture),
			r.UnitWeightKgM.ToString("F2", CultureInfo.InvariantCulture),
			r.TotalWeightKg.ToString("F1", CultureInfo.InvariantCulture)
		}).ToList();
		list.Add(new string[7]
		{
			string.Empty,
			"TỔNG THÉP THANH",
			string.Empty,
			trussShopDrawingData_0.Bom.Sum((TrussMemberBomItem r) => r.Quantity).ToString(CultureInfo.InvariantCulture),
			trussShopDrawingData_0.Bom.Sum((TrussMemberBomItem r) => r.TotalLengthM).ToString("F2", CultureInfo.InvariantCulture),
			string.Empty,
			trussShopDrawingData_0.TotalSteelWeightKg.ToString("F1", CultureInfo.InvariantCulture)
		});
		return FqclTWqnfNI(double_0, double_1, "BẢNG THỐNG KÊ VẬT TƯ", ireadOnlyList_, ireadOnlyList_2, ireadOnlyList_3, list);
	}

	private double IJmlTyaCThY(TrussShopDrawingData trussShopDrawingData_0, double double_0, double double_1)
	{
		double[] ireadOnlyList_ = new double[7] { 12.0, 22.0, 14.0, 34.0, 13.0, 22.0, 50.0 };
		string[] ireadOnlyList_2 = new string[7] { "TT", "Mã bản mã", "t (mm)", "Kích thước (mm)", "SL", "KL (kg)", "Tại nút" };
		Al[] ireadOnlyList_3 = new Al[7]
		{
			Al.C,
			Al.C,
			Al.C,
			Al.C,
			Al.C,
			Al.R,
			Al.L
		};
		List<string[]> list = trussShopDrawingData_0.PlateBom.Select((TrussPlateBomItem r) => new string[7]
		{
			r.No.ToString(CultureInfo.InvariantCulture),
			r.PlateMark,
			r.ThicknessMm.ToString("F0", CultureInfo.InvariantCulture),
			$"{r.WidthMm:F0} x {r.HeightMm:F0}",
			r.Quantity.ToString(CultureInfo.InvariantCulture),
			(r.WeightKg * (double)r.Quantity).ToString("F2", CultureInfo.InvariantCulture),
			r.JointKeys
		}).ToList();
		list.Add(new string[7]
		{
			string.Empty,
			"TỔNG BẢN MÃ",
			string.Empty,
			string.Empty,
			trussShopDrawingData_0.PlateBom.Sum((TrussPlateBomItem r) => r.Quantity).ToString(CultureInfo.InvariantCulture),
			trussShopDrawingData_0.TotalPlateWeightKg.ToString("F2", CultureInfo.InvariantCulture),
			string.Empty
		});
		return FqclTWqnfNI(double_0, double_1, "BẢNG THỐNG KÊ BẢN MÃ", ireadOnlyList_, ireadOnlyList_2, ireadOnlyList_3, list);
	}

	private double DinlTShuoUp(TrussShopDrawingData trussShopDrawingData_0, double double_0, double double_1)
	{
		double[] ireadOnlyList_ = new double[9] { 16.0, 24.0, 54.0, 24.0, 17.0, 17.0, 12.0, 21.0, 23.0 };
		string[] ireadOnlyList_2 = new string[9] { "Mã", "Loại", "Tiết diện", "Dài cắt (mm)", "Góc 1", "Góc 2", "SL", "KL/thanh", "Tổng KL" };
		Al[] ireadOnlyList_3 = new Al[9]
		{
			Al.C,
			Al.L,
			Al.L,
			Al.R,
			Al.R,
			Al.R,
			Al.C,
			Al.R,
			Al.R
		};
		List<string[]> ireadOnlyList_4 = (from m in trussShopDrawingData_0.Marks.OrderBy((TrussMemberMark m) => m.Mark, StringComparer.Ordinal)
			select new string[9]
			{
				m.Mark,
				m.TypeText,
				m.ProfileName,
				m.CutLengthMm.ToString("F0", CultureInfo.InvariantCulture),
				(!m.IsMergedChordRun) ? m.AngleStartDeg.ToString("F1", CultureInfo.InvariantCulture) : "—",
				(!m.IsMergedChordRun) ? m.AngleEndDeg.ToString("F1", CultureInfo.InvariantCulture) : "—",
				m.Quantity.ToString(CultureInfo.InvariantCulture),
				m.UnitWeightKg.ToString("F2", CultureInfo.InvariantCulture),
				m.TotalWeightKg.ToString("F1", CultureInfo.InvariantCulture)
			}).ToList();
		double num = FqclTWqnfNI(double_0, double_1, "BẢNG CẮT THANH", ireadOnlyList_, ireadOnlyList_2, ireadOnlyList_3, ireadOnlyList_4);
		List<string> list = new List<string> { "Ghi chú: Cánh trên/cánh dưới chạy liên tục qua nút, không cắt tại nút — chiều dài là tim-tim,", "đã gộp các đoạn thẳng hàng thành một cây. Góc 1/Góc 2 là góc cắt hai đầu so với thanh cánh tại nút;", "thanh xéo đối xứng gương nhau có góc khác nhau nên được tách thành hai mã riêng." };
		if (!(Math.Abs(trussShopDrawingData_0.MemberExtensionMm) <= 1E-06))
		{
			list.Add($"Chiều dài cắt đã cộng phần dư gia công {trussShopDrawingData_0.MemberExtensionMm:F0} mm mỗi thanh.");
		}
		double num2 = double_1 - num - 4.0;
		foreach (string item in list)
		{
			LInlT5Z9vHA.U4UlTVgHAQm(double_0, num2, item, HorizontalTextAlignment.Left, VerticalTextAlignment.Top);
			num2 -= 4.4;
		}
		return num + 4.0 + (double)list.Count * 4.4;
	}

	private double FqclTWqnfNI(double double_0, double double_1, string string_0, IReadOnlyList<double> ireadOnlyList_0, IReadOnlyList<string> ireadOnlyList_1, IReadOnlyList<Al> ireadOnlyList_2, IReadOnlyList<string[]> ireadOnlyList_3)
	{
		TrussDrawingStyles styles = LInlT5Z9vHA.Styles;
		double num = ireadOnlyList_0.Sum();
		LInlT5Z9vHA.U4UlTVgHAQm(double_0, double_1, string_0);
		double num2 = double_1 - 3.0;
		double num3 = 8.0 + (double)ireadOnlyList_3.Count * 7.0;
		double double_2 = num2 - num3;
		LInlT5Z9vHA.YqRlcdwTfLa(double_0, double_2, num, num3, styles.NY5lc7fs06G);
		double num4 = num2 - 8.0;
		for (int i = 0; i <= ireadOnlyList_3.Count; i++)
		{
			LInlT5Z9vHA.zG9lcYNGxh8(LInlT5Z9vHA.rVtlcFFDDu5(double_0, num4), LInlT5Z9vHA.rVtlcFFDDu5(double_0 + num, num4), styles.NY5lc7fs06G);
			num4 -= 7.0;
		}
		double num5 = double_0;
		for (int j = 0; j < ireadOnlyList_0.Count - 1; j++)
		{
			num5 += ireadOnlyList_0[j];
			LInlT5Z9vHA.zG9lcYNGxh8(LInlT5Z9vHA.rVtlcFFDDu5(num5, double_2), LInlT5Z9vHA.rVtlcFFDDu5(num5, num2), styles.NY5lc7fs06G);
		}
		r5nlT8fLjTQ(double_0, num2 - 4.0, ireadOnlyList_0, ireadOnlyList_2, ireadOnlyList_1, bool_0: true);
		double num6 = num2 - 8.0 - 3.5;
		foreach (string[] item in ireadOnlyList_3)
		{
			r5nlT8fLjTQ(double_0, num6, ireadOnlyList_0, ireadOnlyList_2, item, bool_0: false);
			num6 -= 7.0;
		}
		return 3.0 + num3;
	}

	private void r5nlT8fLjTQ(double double_0, double double_1, IReadOnlyList<double> ireadOnlyList_0, IReadOnlyList<Al> ireadOnlyList_1, IReadOnlyList<string> ireadOnlyList_2, bool bool_0)
	{
		double num = double_0;
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			string text = ((i >= ireadOnlyList_2.Count) ? string.Empty : ireadOnlyList_2[i]);
			if (!string.IsNullOrEmpty(text))
			{
				Al al = ((i < ireadOnlyList_1.Count) ? ireadOnlyList_1[i] : Al.L);
				double double_2;
				HorizontalTextAlignment horizontalTextAlignment_;
				if (al == Al.C)
				{
					double_2 = num + ireadOnlyList_0[i] / 2.0;
					horizontalTextAlignment_ = HorizontalTextAlignment.Center;
				}
				else if (al == Al.R)
				{
					double_2 = num + ireadOnlyList_0[i] - 1.6;
					horizontalTextAlignment_ = HorizontalTextAlignment.Right;
				}
				else
				{
					double_2 = num + 1.6;
					horizontalTextAlignment_ = HorizontalTextAlignment.Left;
				}
				if (bool_0)
				{
					double_2 = num + ireadOnlyList_0[i] / 2.0;
					horizontalTextAlignment_ = HorizontalTextAlignment.Center;
				}
				LInlT5Z9vHA.U4UlTVgHAQm(double_2, double_1, text, horizontalTextAlignment_, VerticalTextAlignment.Middle);
			}
			num += ireadOnlyList_0[i];
		}
	}

	internal static bool xcfpvDQBqhc4QQraeQG6()
	{
		return NRJw1JQBOr8GZjVcMKwc == null;
	}
}

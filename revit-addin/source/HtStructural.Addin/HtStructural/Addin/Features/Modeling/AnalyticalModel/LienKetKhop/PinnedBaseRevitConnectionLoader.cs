using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public static class PinnedBaseRevitConnectionLoader
{
	internal static object pnbSGI6NzXBXkJC0MqP3;

	public static void Load(Element column, PinnedBaseDesignInput input)
	{
		SteelColumnBaseConfig c = SteelColumnBaseConfigStorage.Oc9Ts4xVH2C(column);
		if (c == null)
		{
			throw new InvalidOperationException("Cột chưa lưu liên kết từ tool dựng hình.");
		}
		Tuple<int, double> tuple = HvgxuMYwccx(c.BoltSpacingXText);
		Tuple<int, double> tuple2 = HvgxuMYwccx(c.BoltSpacingYText);
		if (!string.IsNullOrWhiteSpace(c.BoltOutsideSpacingYText) && c.BoltOutsideSpacingYText.Trim() != "0")
		{
			throw new InvalidOperationException("Liên kết có neo ngoài cánh; chưa hỗ trợ chuyển sang nhóm neo chữ nhật chân khớp.");
		}
		Tuple<int, double> tuple3 = HvgxuMYwccx(c.WebStiffenerSpacingText);
		Tuple<int, double> tuple4 = HvgxuMYwccx(c.FlangeStiffenerSpacingText);
		PinnedBaseBoltSizePreset pinnedBaseBoltSizePreset2 = PinnedBasePresetCatalog.BoltSizes.FirstOrDefault((PinnedBaseBoltSizePreset b) => string.Equals(b.Name, c.BoltDiameter.Trim(), StringComparison.OrdinalIgnoreCase));
		if (pinnedBaseBoltSizePreset2 == null)
		{
			throw new InvalidOperationException("Không tìm được diện tích ren cho " + c.BoltDiameter);
		}
		input.PlateWidthMm = c.PlateWidth;
		input.PlateLengthMm = c.PlateLength;
		input.PlateThicknessMm = c.PlateThickness;
		input.BoltCountX = tuple.Item1;
		input.BoltSpacingXMm = tuple.Item2;
		input.BoltCountY = tuple2.Item1;
		input.BoltSpacingYMm = tuple2.Item2;
		input.BoltSizeName = pinnedBaseBoltSizePreset2.Name;
		input.BoltDiameterMm = pinnedBaseBoltSizePreset2.DiameterMm;
		input.BoltAsaMm2 = pinnedBaseBoltSizePreset2.AsaMm2;
		input.HasWebStiffener = c.HasWebStiffener;
		input.WebStiffenerCount = tuple3.Item1;
		input.WebStiffenerSpacingMm = tuple3.Item2;
		input.WebStiffenerThicknessMm = c.WebStiffenerThickness;
		input.WebStiffenerHeightMm = c.WebStiffenerHeight;
		input.WebStiffenerWidthMm = c.WebStiffenerWidth;
		input.HasFlangeStiffener = c.HasFlangeStiffener;
		input.FlangeStiffenerCount = tuple4.Item1;
		input.FlangeStiffenerSpacingMm = tuple4.Item2;
		input.FlangeStiffenerThicknessMm = c.FlangeStiffenerThickness;
		input.FlangeStiffenerHeightMm = c.FlangeStiffenerHeight;
		input.FlangeStiffenerWidthMm = c.FlangeStiffenerWidth;
		double weldSizeFlangeMm = (input.WeldSizeWebMm = c.WeldSize);
		input.WeldSizeFlangeMm = weldSizeFlangeMm;
	}

	private static Tuple<int, double> HvgxuMYwccx(string string_0)
	{
		List<double> AVTbvfhjA6U = new List<double>();
		string[] array = (string_0 ?? "").Split(new char[4] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('*');
			int num = ((array2.Length != 2) ? 1 : int.Parse(array2[0], CultureInfo.InvariantCulture));
			double num2 = double.Parse(array2[^1], CultureInfo.InvariantCulture);
			if (num < 1 || num > 19 || num2 < 0.0 || double.IsNaN(num2) || double.IsInfinity(num2))
			{
				throw new InvalidOperationException("Khoảng cách liên kết không hợp lệ.");
			}
			if (!(num2 <= 0.0))
			{
				for (int j = 0; j < num; j++)
				{
					AVTbvfhjA6U.Add(num2);
				}
			}
		}
		if (AVTbvfhjA6U.Count > 19 || AVTbvfhjA6U.Any((double x) => Math.Abs(x - AVTbvfhjA6U[0]) > 1E-06))
		{
			throw new InvalidOperationException("Chưa hỗ trợ nhóm neo/sườn có bước không đều. Hãy nhập tay cấu hình phù hợp.");
		}
		return Tuple.Create(AVTbvfhjA6U.Count + 1, AVTbvfhjA6U.FirstOrDefault());
	}

	internal static bool UnJkeS6cVLuXGgjmpfeG()
	{
		return pnbSGI6NzXBXkJC0MqP3 == null;
	}
}

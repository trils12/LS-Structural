using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public static class TankCsvExporter
{
	private static object kOR3MNQclSQjcs8VJj2L;

	public static string Export(string filePath, TankDesignContext ctx)
	{
		StringBuilder stringBuilder = new StringBuilder();
		TankModel model = ctx.Model;
		stringBuilder.AppendLine("sep=;");
		stringBuilder.AppendLine(Row("HTTANK", model.Code, model.Name));
		stringBuilder.AppendLine(Row("Long be (mm)", uv4ef8FJbPM(model.InnerLength, "0"), uv4ef8FJbPM(model.InnerWidth, "0"), uv4ef8FJbPM(model.InnerHeight, "0")));
		stringBuilder.AppendLine(Row("Dung tich huu ich (m3)", uv4ef8FJbPM(ctx.Geometry.UsefulVolume, "0.00")));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(Row("BANG THONG KE THEP"));
		stringBuilder.AppendLine(Row("So hieu", "Cau kien", "Mo ta", "Hinh dang", "D", "a (mm)", "SL", "L (mm)", "Tong L (m)", "KL (kg)"));
		double num = 0.0;
		foreach (TankRebarItem item in ctx.Items)
		{
			stringBuilder.AppendLine(Row(item.Mark, item.Element, item.Description, ShapeText(item), item.Dia.ToString(CultureInfo.InvariantCulture), uv4ef8FJbPM(item.Spacing, "0"), item.Count.ToString(CultureInfo.InvariantCulture), uv4ef8FJbPM(item.LengthEach, "0"), uv4ef8FJbPM(item.TotalLength, "0.0"), uv4ef8FJbPM(item.Weight, "0.0")));
			num += item.Weight;
		}
		stringBuilder.AppendLine(Row("", "TONG", "", "", "", "", "", "", "", uv4ef8FJbPM(num, "0.0")));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(Row("BANG KHOI LUONG"));
		stringBuilder.AppendLine(Row("Nhom", "Hang muc", "DV", "Khoi luong"));
		foreach (TankQuantityLine line in ctx.Quantity.Lines)
		{
			stringBuilder.AppendLine(Row(line.Category, line.Name, line.Unit, uv4ef8FJbPM(line.Quantity, "0.00")));
		}
		stringBuilder.AppendLine();
		if (ctx.Geometry.Warnings.Count > 0)
		{
			stringBuilder.AppendLine(Row("CANH BAO"));
			foreach (string warning in ctx.Geometry.Warnings)
			{
				stringBuilder.AppendLine(Row(warning));
			}
		}
		string directoryName = Path.GetDirectoryName(filePath);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		File.WriteAllText(filePath, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		return "Da xuat bang thep va khoi luong ra: " + filePath;
	}

	private static string uv4ef8FJbPM(double double_0, string string_0)
	{
		return double_0.ToString(string_0, CultureInfo.InvariantCulture);
	}

	private static string ShapeText(TankRebarItem it)
	{
		List<string> list = new List<string>();
		if (it.Segs != null)
		{
			double[] segs = it.Segs;
			foreach (double double_ in segs)
			{
				list.Add(uv4ef8FJbPM(double_, "0"));
			}
		}
		return it.ShapeKind.ToString() + ((list.Count <= 0) ? "" : (" " + string.Join("-", list)));
	}

	private static string Row(params string[] cells)
	{
		List<string> list = new List<string>();
		foreach (string s in cells)
		{
			list.Add(Escape(s));
		}
		return string.Join(";", list);
	}

	private static string Escape(string s)
	{
		if (s != null)
		{
			if (s.IndexOf(';') >= 0 || s.IndexOf('"') >= 0 || s.IndexOf('\n') >= 0)
			{
				return "\"" + s.Replace("\"", "\"\"") + "\"";
			}
			return s;
		}
		return "";
	}

	internal static bool AC2QaNQcMvwoKHhbYWxM()
	{
		return kOR3MNQclSQjcs8VJj2L == null;
	}
}

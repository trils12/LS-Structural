using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class GridLevelGenerator
{
	internal static object SuxaM8QSrVKkN7RAiQtj;

	public IDraftCommand qWxMsBQ9Kap(DraftDocument draftDocument_0, string string_0, string string_1, bool bool_0)
	{
		if (draftDocument_0 == null)
		{
			throw new ArgumentNullException("document");
		}
		IReadOnlyList<double> ienumerable_ = UlPMshYhbBh(string_0, "nhịp X");
		IReadOnlyList<double> ienumerable_2 = UlPMshYhbBh(string_1, "nhịp Y");
		List<IDraftCommand> list = new List<IDraftCommand>();
		if (bool_0)
		{
			list.AddRange(((IEnumerable<DraftGrid>)draftDocument_0.Grids).Select((Func<DraftGrid, IDraftCommand>)((DraftGrid item) => new DeleteGridCommand(item.Id))));
		}
		List<double> list2 = KolMswQvojU(ienumerable_);
		List<double> list3 = KolMswQvojU(ienumerable_2);
		for (int num = 0; num < list2.Count; num++)
		{
			list.Add(new AddGridCommand(new DraftGrid(DraftEntityId.tUjlq3yy5Z6(), (num + 1).ToString(CultureInfo.InvariantCulture), GridAxis.X, list2[num])));
		}
		for (int num2 = 0; num2 < list3.Count; num2++)
		{
			list.Add(new AddGridCommand(new DraftGrid(DraftEntityId.tUjlq3yy5Z6(), GridName(num2), GridAxis.Y, list3[num2])));
		}
		return new CompositeDraftCommand("Tạo hệ trục theo chuỗi nhịp", list);
	}

	public IDraftCommand BZGMsG4E4Z0(DraftDocument draftDocument_0, double double_0, string string_0, bool bool_0 = false)
	{
		if (draftDocument_0 != null)
		{
			List<double> list = (from value in KolMswQvojU(UlPMshYhbBh(string_0, "chiều cao tầng"))
				select value + double_0).ToList();
			List<IDraftCommand> list2 = new List<IDraftCommand>();
			if (bool_0)
			{
				foreach (DraftLevel level in draftDocument_0.Levels)
				{
					list2.Add(new DeleteLevelCommand(level.Id));
				}
			}
			for (int num = 0; num < list.Count; num++)
			{
				double g3tJ5J6ZU1W = list[num];
				if (bool_0 || !draftDocument_0.Levels.Any((DraftLevel level) => Math.Abs(level.ElevationMm - g3tJ5J6ZU1W) <= 1.0))
				{
					string text;
					if (num != 0)
					{
						if (num == list.Count - 1 && list.Count >= 2)
						{
							text = "Tầng mái";
						}
						else
						{
							text = ((num == list.Count - 2 && list.Count >= 4) ? "Sân thượng" : $"Lầu {num}");
						}
					}
					else
					{
						text = "Tầng trệt";
					}
					if (!bool_0)
					{
						text = XLNMsQHOiBA(draftDocument_0, text);
					}
					list2.Add(new AddLevelCommand(new DraftLevel(DraftLevelId.tkClqDctpf7(), text, g3tJ5J6ZU1W)));
				}
			}
			if (list2.Count == 0)
			{
				throw new InvalidOperationException("Các cao trình này đã tồn tại.");
			}
			return new CompositeDraftCommand("Tạo cao trình theo chiều cao tầng", list2);
		}
		throw new ArgumentNullException("document");
	}

	public static IReadOnlyList<double> UlPMshYhbBh(string string_0, string string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Split(new char[6] { ';', ',', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			List<double> list = new List<double>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				string[] array3 = text.Split(new char[3] { 'x', 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
				if (!double.TryParse(array3[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result > 0.0))
				{
					throw new InvalidOperationException($"Giá trị '{text}' trong {string_1} không hợp lệ.");
				}
				int result2 = 1;
				if (array3.Length <= 1 || (int.TryParse(array3[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out result2) && result2 > 0 && result2 <= 100))
				{
					for (int j = 0; j < result2; j++)
					{
						list.Add(result);
					}
					continue;
				}
				throw new InvalidOperationException("Số lần lặp '" + text + "' không hợp lệ.");
			}
			if (list.Count == 0)
			{
				throw new InvalidOperationException("Chưa nhập " + string_1 + ".");
			}
			return list;
		}
		throw new InvalidOperationException("Chưa nhập " + string_1 + ".");
	}

	private static List<double> KolMswQvojU(IEnumerable<double> ienumerable_0)
	{
		List<double> list = new List<double> { 0.0 };
		double num = 0.0;
		foreach (double item in ienumerable_0)
		{
			num += item;
			list.Add(num);
		}
		return list;
	}

	private static string GridName(int index)
	{
		string text = string.Empty;
		int num = index;
		do
		{
			text = (char)(65 + num % 26) + text;
			num = num / 26 - 1;
		}
		while (num >= 0);
		return text;
	}

	private static string XLNMsQHOiBA(DraftDocument draftDocument_0, string string_0)
	{
		if (!draftDocument_0.Levels.Any((DraftLevel item) => string.Equals(item.Name, string_0, StringComparison.OrdinalIgnoreCase)))
		{
			return string_0;
		}
		int i80J5BomVZ0 = 2;
		while (draftDocument_0.Levels.Any((DraftLevel item) => string.Equals(item.Name, string_0 + " " + i80J5BomVZ0, StringComparison.OrdinalIgnoreCase)))
		{
			i80J5BomVZ0++;
		}
		return string_0 + " " + i80J5BomVZ0;
	}

	internal static bool rRG9BwQSXbyumuJm1irt()
	{
		return SuxaM8QSrVKkN7RAiQtj == null;
	}
}

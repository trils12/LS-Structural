using System.Collections.Generic;
using System.IO;
using System.Text;

namespace HtStructural.Addin.Features.Estimation.Quantity;

internal static class CsvReader
{
	private static object N4jYblwVCKBtPDIsOTYV;

	public static IEnumerable<string[]> WwgnAPgfRPN(string string_0)
	{
		foreach (string[] item in Rc6nAJe595Z(string_0))
		{
			yield return item;
		}
	}

	public static IEnumerable<string[]> Rg0nARlKRpD(Stream stream_0)
	{
		foreach (string[] item in iyhnAD0h3Ue(stream_0))
		{
			yield return item;
		}
	}

	private static IEnumerable<string[]> Rc6nAJe595Z(string string_0)
	{
		using StreamReader reader = new StreamReader(string_0, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
		foreach (string[] item in AAonAbZRmWo(reader))
		{
			yield return item;
		}
	}

	private static IEnumerable<string[]> iyhnAD0h3Ue(Stream stream_0)
	{
		using StreamReader reader = new StreamReader(stream_0, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, -1, leaveOpen: true);
		foreach (string[] item in AAonAbZRmWo(reader))
		{
			yield return item;
		}
	}

	private static IEnumerable<string[]> AAonAbZRmWo(StreamReader streamReader_0)
	{
		string string_;
		while ((string_ = streamReader_0.ReadLine()) != null)
		{
			yield return wvtnAvNeRyg(string_);
		}
	}

	private static string[] wvtnAvNeRyg(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			List<string> list = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			for (int i = 0; i < string_0.Length; i++)
			{
				char c = string_0[i];
				if (c != '"')
				{
					if (c == ',' && !flag)
					{
						list.Add(stringBuilder.ToString());
						stringBuilder.Clear();
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
				else if (!flag || i + 1 >= string_0.Length || string_0[i + 1] != '"')
				{
					flag = !flag;
				}
				else
				{
					stringBuilder.Append('"');
					i++;
				}
			}
			list.Add(stringBuilder.ToString());
			return list.ToArray();
		}
		return new string[1] { string.Empty };
	}

	internal static bool x20rCUwVirekSGRrDrYy()
	{
		return N4jYblwVCKBtPDIsOTYV == null;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public static class IfcStepWriter
{
	private static readonly char[] CgZLXgkoOf5;

	internal static object btrrPsw8BvYr8xC1iVqy;

	public static void Merge(string hostIfcPath, IList<RevitLinkInstance> linkInstances, Dictionary<string, string> linkTemplatePaths, string outputIfcPath, object request, IfcExportResult result)
	{
		if (File.Exists(hostIfcPath))
		{
			string[] array = File.ReadAllLines(hostIfcPath, Encoding.UTF8);
			long num = 0L;
			long num2 = -1L;
			long num3 = -1L;
			long num4 = -1L;
			long num5 = -1L;
			int num6 = -1;
			double num7 = 304.8;
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (!text.StartsWith("#", StringComparison.Ordinal))
				{
					if (text.Equals("ENDSEC;", StringComparison.OrdinalIgnoreCase) && i > 10)
					{
						num6 = i;
					}
					continue;
				}
				int num8 = text.IndexOf('=');
				if (num8 <= 1 || !long.TryParse(text.Substring(1, num8 - 1), out var result2))
				{
					continue;
				}
				if (result2 > num)
				{
					num = result2;
				}
				string text2 = text.Substring(num8 + 1).TrimStart();
				if (!text2.StartsWith("IFCPROJECT(", StringComparison.OrdinalIgnoreCase))
				{
					if (!text2.StartsWith("IFCSITE(", StringComparison.OrdinalIgnoreCase))
					{
						if (!text2.StartsWith("IFCOWNERHISTORY(", StringComparison.OrdinalIgnoreCase) || num5 >= 0L)
						{
							if (!text2.StartsWith("IFCSIUNIT(", StringComparison.OrdinalIgnoreCase) || text2.IndexOf(".LENGTHUNIT.", StringComparison.OrdinalIgnoreCase) < 0)
							{
								continue;
							}
							if (text2.IndexOf(".MILLI.", StringComparison.OrdinalIgnoreCase) < 0)
							{
								if (text2.IndexOf(".METRE.", StringComparison.OrdinalIgnoreCase) >= 0)
								{
									num7 = 0.3048;
								}
							}
							else
							{
								num7 = 304.8;
							}
						}
						else
						{
							num5 = result2;
						}
					}
					else
					{
						num3 = result2;
						num4 = QJhLXWe4u6A(text2);
					}
				}
				else
				{
					num2 = result2;
				}
			}
			if (num2 >= 0L)
			{
				if (num3 >= 0L)
				{
					if (num5 < 0L)
					{
						num5 = 1L;
					}
					if (num4 < 0L)
					{
						num4 = 1L;
					}
					if (num6 >= 0)
					{
						Math.Max(num + 1000L, 100000L);
						using StreamWriter streamWriter = new StreamWriter(outputIfcPath, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
						for (int j = 0; j < num6; j++)
						{
							streamWriter.WriteLine(array[j]);
						}
						int num9 = 0;
						foreach (RevitLinkInstance linkInstance in linkInstances)
						{
							num9++;
							Document linkDocument = linkInstance.GetLinkDocument();
							if (linkDocument == null || !linkTemplatePaths.TryGetValue(linkDocument.PathName, out var value) || !File.Exists(value))
							{
								continue;
							}
							Transform transform = linkInstance.GetTransform();
							bool flag = transform.HasReflection || transform.Determinant < -1E-06;
							XYZ origin = transform.Origin;
							double double_ = origin.X * num7;
							double double_2 = origin.Y * num7;
							double double_3 = origin.Z * num7;
							XYZ xYZ = transform.BasisX.Normalize();
							transform.BasisY.Normalize();
							XYZ xYZ2 = transform.BasisZ.Normalize();
							long num10 = num9 * 1000000L;
							long value2 = num10 + 1L;
							long value3 = num10 + 2L;
							long value4 = num10 + 3L;
							long value5 = num10 + 4L;
							long num11 = num10 + 5L;
							streamWriter.WriteLine($"#{value2}=IFCCARTESIANPOINT(({rmlLX1DDyFv(double_)},{rmlLX1DDyFv(double_2)},{rmlLX1DDyFv(double_3)}));");
							streamWriter.WriteLine($"#{value3}=IFCDIRECTION(({rmlLX1DDyFv(xYZ2.X)},{rmlLX1DDyFv(xYZ2.Y)},{rmlLX1DDyFv(xYZ2.Z)}));");
							streamWriter.WriteLine($"#{value4}=IFCDIRECTION(({rmlLX1DDyFv(xYZ.X)},{rmlLX1DDyFv(xYZ.Y)},{rmlLX1DDyFv(xYZ.Z)}));");
							streamWriter.WriteLine($"#{value5}=IFCAXIS2PLACEMENT3D(#{value2},#{value3},#{value4});");
							streamWriter.WriteLine($"#{num11}=IFCLOCALPLACEMENT(#{num4},#{value5});");
							long num12 = -1L;
							using (StreamReader streamReader = new StreamReader(value, Encoding.UTF8))
							{
								bool flag2 = false;
								string text3;
								while ((text3 = streamReader.ReadLine()) != null)
								{
									string text4 = text3.Trim();
									if (!text4.Equals("DATA;", StringComparison.OrdinalIgnoreCase))
									{
										if (text4.Equals("ENDSEC;", StringComparison.OrdinalIgnoreCase))
										{
											flag2 = false;
											break;
										}
										if (!flag2 || !text4.StartsWith("#", StringComparison.Ordinal))
										{
											continue;
										}
										int num13 = text4.IndexOf('=');
										if (num13 <= 1 || !long.TryParse(text4.Substring(1, num13 - 1), out var result3))
										{
											continue;
										}
										string text5 = text4.Substring(num13 + 1).TrimStart();
										int num14 = text5.IndexOf('(');
										if (num14 <= 0)
										{
											continue;
										}
										string text6 = text5.Substring(0, num14).Trim().ToUpperInvariant();
										if (!(text6 == "IFCPROJECT") && (!(text6 == "IFCRELAGGREGATES") || text5.IndexOf("IFCPROJECT", StringComparison.OrdinalIgnoreCase) < 0) && !(text6 == "IFCSITE"))
										{
											if (!(text6 == "IFCBUILDING"))
											{
												string value6 = bwHLX6YLGga(result3, num10, text6, text5, flag, num9);
												streamWriter.WriteLine(value6);
												continue;
											}
											num12 = result3 + num10;
											zeLLX8lLncM(text5);
											string value7 = Pa2LXQGlUn6(result3, num10, text5, num11, linkInstance.Name, num9);
											streamWriter.WriteLine(value7);
										}
									}
									else
									{
										flag2 = true;
									}
								}
							}
							if (num12 > 0L)
							{
								long value8 = num10 + 6L;
								string value9 = uHiLXOLsr4A($"RelSiteBldg_{linkInstance.Id.bqynAg4Pog4()}_{num9}");
								streamWriter.WriteLine($"#{value8}=IFCRELAGGREGATES('{value9}',#{num5},$,$,#{num3},(#{num12}));");
							}
							result.Warnings.Add($"{linkInstance.Name}: Da tich hop vao IFC tong (Instance {num9}{((!flag) ? "" : " - Mirrored")}).");
						}
						streamWriter.WriteLine("ENDSEC;");
						streamWriter.WriteLine();
						streamWriter.WriteLine("END-ISO-10303-21;");
						return;
					}
					throw new InvalidOperationException("File IFC host thieu ENDSEC ket thuc section DATA.");
				}
				throw new InvalidOperationException("File IFC host thieu IfcSite hop le.");
			}
			throw new InvalidOperationException("File IFC host thieu IfcProject hop le.");
		}
		throw new FileNotFoundException("Khong tim thay file IFC host: " + hostIfcPath);
	}

	private static string Pa2LXQGlUn6(long long_0, long long_1, string string_0, long long_2, string string_1, int int_0)
	{
		long value = long_0 + long_1;
		int num = string_0.IndexOf('(');
		int num2 = string_0.LastIndexOf(')');
		if (num >= 0 && num2 > num)
		{
			List<string> list = UIyLXu8EalZ(string_0.Substring(num + 1, num2 - num - 1));
			if (list.Count > 0)
			{
				list[0] = "'" + uHiLXOLsr4A(list[0].Trim('\'') + "_" + int_0) + "'";
			}
			if (list.Count > 2)
			{
				string text = p4JLX7bEGes(string_1);
				list[2] = "'" + text + "'";
			}
			if (list.Count > 5)
			{
				list[5] = $"#{long_2}";
			}
			string value2 = string.Join(",", list.Select((string a) => iCALXSTiicK(a, long_1)));
			return $"#{value}=IFCBUILDING({value2});";
		}
		return $"#{value}={string_0}";
	}

	private static string bwHLX6YLGga(long long_0, long long_1, string string_0, string string_1, bool bool_0, int int_0)
	{
		long value = long_0 + long_1;
		int num = string_1.IndexOf('(');
		int num2 = string_1.LastIndexOf(')');
		if (num >= 0 && num2 > num)
		{
			string string_2 = string_1.Substring(num + 1, num2 - num - 1);
			if (bool_0)
			{
				switch (string_0)
				{
				case "IFCCARTESIANPOINTLIST3D":
					string_2 = KhfLXI5JdPc(string_2);
					break;
				case "IFCCARTESIANPOINT":
					string_2 = kN6LX0sZyDq(string_2);
					break;
				case "IFCINDEXEDPOLYGONALFACE":
					string_2 = OgjLXyZE2Hk(string_2);
					break;
				case "IFCDIRECTION":
					string_2 = kN6LX0sZyDq(string_2);
					break;
				case "IFCCARTESIANPOINTLIST2D":
					string_2 = nL9LXfmJeqL(string_2);
					break;
				}
			}
			string text = iCALXSTiicK(string_2, long_1);
			if (int_0 > 1 && JjmLXrT7cDS(string_0))
			{
				text = noLLXXV764p(text, int_0);
			}
			return $"#{value}={string_0}({text});";
		}
		return $"#{value}={iCALXSTiicK(string_1, long_1)}";
	}

	private static bool JjmLXrT7cDS(string string_0)
	{
		if (!string_0.StartsWith("IFC", StringComparison.Ordinal))
		{
			return false;
		}
		if (!string_0.EndsWith("TYPE", StringComparison.Ordinal))
		{
			switch (string_0)
			{
			case "IFCWALL":
			case "IFCCOLUMN":
			case "IFCBEAM":
			case "IFCSLAB":
			case "IFCFOOTING":
			case "IFCREINFORCINGBAR":
			case "IFCBUILDINGELEMENTPROXY":
			case "IFCMEMBER":
			case "IFCPLATE":
			case "IFCROOF":
			case "IFCSTAIR":
			case "IFCDOOR":
			case "IFCWINDOW":
			case "IFCOPENINGELEMENT":
			case "IFCBUILDINGSTOREY":
			case "IFCPROPERTYSET":
			case "IFCELEMENTQUANTITY":
			case "IFCRELDEFINESBYPROPERTIES":
			case "IFCRELDEFINESBYTYPE":
			case "IFCRELCONTAINEDINSPATIALSTRUCTURE":
			case "IFCRELVOIDSELEMENT":
				break;
			default:
				return string_0 == "IFCRELASSOCIATESMATERIAL";
			}
		}
		return true;
	}

	private static string noLLXXV764p(string string_0, int int_0)
	{
		int num = string_0.IndexOf('\'');
		if (num >= 0)
		{
			int num2 = string_0.IndexOf('\'', num + 1);
			if (num2 > num && num2 - num == 23)
			{
				string text = uHiLXOLsr4A(string_0.Substring(num + 1, 22) + "_" + int_0);
				return string_0.Substring(0, num + 1) + text + string_0.Substring(num2);
			}
		}
		return string_0;
	}

	private static string kN6LX0sZyDq(string string_0)
	{
		int num = string_0.IndexOf('(');
		int num2 = string_0.LastIndexOf(')');
		if (num >= 0 && num2 > num)
		{
			string[] array = string_0.Substring(num + 1, num2 - num - 1).Split(',');
			if (array.Length >= 2 && double.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				array[1] = rmlLX1DDyFv(0.0 - result);
				return "(" + string.Join(",", array) + ")";
			}
		}
		return string_0;
	}

	private static string nL9LXfmJeqL(string string_0)
	{
		int num = string_0.IndexOf("((");
		int num2 = string_0.LastIndexOf("))");
		if (num < 0 || num2 <= num)
		{
			return string_0;
		}
		string text = string_0.Substring(num + 2, num2 - num - 2);
		List<string> list = new List<string>();
		int startIndex = 0;
		while ((startIndex = text.IndexOf('(', startIndex)) >= 0)
		{
			int num3 = text.IndexOf(')', startIndex);
			if (num3 < 0)
			{
				break;
			}
			string text2 = text.Substring(startIndex + 1, num3 - startIndex - 1);
			string[] array = text2.Split(',');
			if (array.Length < 2 || !double.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				list.Add("(" + text2 + ")");
			}
			else
			{
				array[1] = rmlLX1DDyFv(0.0 - result);
				list.Add("(" + string.Join(",", array) + ")");
			}
			startIndex = num3 + 1;
		}
		return "((" + string.Join(",", list) + "))";
	}

	private static string KhfLXI5JdPc(string string_0)
	{
		int num = string_0.IndexOf("((");
		int num2 = string_0.LastIndexOf("))");
		if (num < 0 || num2 <= num)
		{
			return string_0;
		}
		string text = string_0.Substring(num + 2, num2 - num - 2);
		List<string> list = new List<string>();
		int startIndex = 0;
		while ((startIndex = text.IndexOf('(', startIndex)) >= 0)
		{
			int num3 = text.IndexOf(')', startIndex);
			if (num3 < 0)
			{
				break;
			}
			string text2 = text.Substring(startIndex + 1, num3 - startIndex - 1);
			string[] array = text2.Split(',');
			if (array.Length >= 3 && double.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				array[1] = rmlLX1DDyFv(0.0 - result);
				list.Add("(" + string.Join(",", array) + ")");
			}
			else
			{
				list.Add("(" + text2 + ")");
			}
			startIndex = num3 + 1;
		}
		return "((" + string.Join(",", list) + "))";
	}

	private static string OgjLXyZE2Hk(string string_0)
	{
		int num = string_0.IndexOf('(');
		int num2 = string_0.LastIndexOf(')');
		if (num >= 0 && num2 > num)
		{
			string[] array = string_0.Substring(num + 1, num2 - num - 1).Trim('(', ')').Split(',');
			if (array.Length > 2)
			{
				Array.Reverse(array);
				return "((" + string.Join(",", array) + "))";
			}
		}
		return string_0;
	}

	public static string iCALXSTiicK(string string_0, long long_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			StringBuilder stringBuilder = new StringBuilder(string_0.Length + 64);
			bool flag = false;
			int length = string_0.Length;
			for (int i = 0; i < length; i++)
			{
				char c = string_0[i];
				if (c == '\'')
				{
					flag = !flag;
					stringBuilder.Append(c);
				}
				else if (!flag && c == '#')
				{
					int num = i + 1;
					int j;
					for (j = num; j < length && char.IsDigit(string_0[j]); j++)
					{
					}
					if (j <= num || !long.TryParse(string_0.Substring(num, j - num), out var result))
					{
						stringBuilder.Append(c);
						continue;
					}
					stringBuilder.Append('#').Append(result + long_0);
					i = j - 1;
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}
		return string_0;
	}

	private static long QJhLXWe4u6A(string string_0)
	{
		List<string> list = UIyLXu8EalZ(MIKLX5dSX4C(string_0));
		if (list.Count <= 5 || !list[5].StartsWith("#", StringComparison.Ordinal) || !long.TryParse(list[5].Substring(1), out var result))
		{
			return -1L;
		}
		return result;
	}

	private static long zeLLX8lLncM(string string_0)
	{
		List<string> list = UIyLXu8EalZ(MIKLX5dSX4C(string_0));
		if (list.Count <= 5 || !list[5].StartsWith("#", StringComparison.Ordinal) || !long.TryParse(list[5].Substring(1), out var result))
		{
			return -1L;
		}
		return result;
	}

	private static string MIKLX5dSX4C(string string_0)
	{
		int num = string_0.IndexOf('(');
		int num2 = string_0.LastIndexOf(')');
		if (num < 0 || num2 <= num)
		{
			return "";
		}
		return string_0.Substring(num + 1, num2 - num - 1);
	}

	private static List<string> UIyLXu8EalZ(string string_0)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		int num = 0;
		foreach (char c in string_0)
		{
			if (c != '\'')
			{
				if (!flag)
				{
					if (c != '(')
					{
						if (c != ')')
						{
							if (c == ',' && num == 0)
							{
								list.Add(stringBuilder.ToString().Trim());
								stringBuilder.Clear();
								continue;
							}
						}
						else
						{
							num--;
						}
					}
					else
					{
						num++;
					}
				}
			}
			else
			{
				flag = !flag;
			}
			stringBuilder.Append(c);
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(stringBuilder.ToString().Trim());
		}
		return list;
	}

	private static string rmlLX1DDyFv(double double_0)
	{
		if (Math.Abs(double_0) >= 1E-12)
		{
			string text = double_0.ToString("G17", CultureInfo.InvariantCulture);
			if (!text.Contains(".") && !text.Contains("E") && !text.Contains("e"))
			{
				text += ".";
			}
			return text;
		}
		return "0.";
	}

	private static string p4JLX7bEGes(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			return string_0.Replace("'", "''");
		}
		return "";
	}

	public static string uHiLXOLsr4A(string string_0)
	{
		using MD5 mD = MD5.Create();
		return g4OLXqIa8Eq(new Guid(mD.ComputeHash(Encoding.UTF8.GetBytes(string_0))));
	}

	public static string g4OLXqIa8Eq(Guid guid_0)
	{
		byte[] value = guid_0.ToByteArray();
		uint[] array = new uint[4]
		{
			BitConverter.ToUInt32(value, 0),
			BitConverter.ToUInt32(value, 4),
			BitConverter.ToUInt32(value, 8),
			BitConverter.ToUInt32(value, 12)
		};
		char[] array2 = new char[22];
		uint num = array[0];
		array2[0] = CgZLXgkoOf5[(num >> 26) & 0x3F];
		array2[1] = CgZLXgkoOf5[(num >> 20) & 0x3F];
		array2[2] = CgZLXgkoOf5[(num >> 14) & 0x3F];
		array2[3] = CgZLXgkoOf5[(num >> 8) & 0x3F];
		array2[4] = CgZLXgkoOf5[(num >> 2) & 0x3F];
		uint num2 = (num & 3) << 4;
		num = array[1];
		array2[5] = CgZLXgkoOf5[num2 | ((num >> 28) & 0xF)];
		array2[6] = CgZLXgkoOf5[(num >> 22) & 0x3F];
		array2[7] = CgZLXgkoOf5[(num >> 16) & 0x3F];
		array2[8] = CgZLXgkoOf5[(num >> 10) & 0x3F];
		array2[9] = CgZLXgkoOf5[(num >> 4) & 0x3F];
		num2 = (num & 0xF) << 2;
		num = array[2];
		array2[10] = CgZLXgkoOf5[num2 | ((num >> 30) & 3)];
		array2[11] = CgZLXgkoOf5[(num >> 24) & 0x3F];
		array2[12] = CgZLXgkoOf5[(num >> 18) & 0x3F];
		array2[13] = CgZLXgkoOf5[(num >> 12) & 0x3F];
		array2[14] = CgZLXgkoOf5[(num >> 6) & 0x3F];
		array2[15] = CgZLXgkoOf5[num & 0x3F];
		num = array[3];
		array2[16] = CgZLXgkoOf5[(num >> 26) & 0x3F];
		array2[17] = CgZLXgkoOf5[(num >> 20) & 0x3F];
		array2[18] = CgZLXgkoOf5[(num >> 14) & 0x3F];
		array2[19] = CgZLXgkoOf5[(num >> 8) & 0x3F];
		array2[20] = CgZLXgkoOf5[(num >> 2) & 0x3F];
		array2[21] = CgZLXgkoOf5[(num & 3) << 4];
		return new string(array2);
	}

	static IfcStepWriter()
	{
		CgZLXgkoOf5 = new char[64]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J',
			'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T',
			'U', 'V', 'W', 'X', 'Y', 'Z', 'a', 'b', 'c', 'd',
			'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n',
			'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x',
			'y', 'z', '_', '$'
		};
	}

	internal static bool Faxsflw8G2ZILlp366Wf()
	{
		return btrrPsw8BvYr8xC1iVqy == null;
	}
}

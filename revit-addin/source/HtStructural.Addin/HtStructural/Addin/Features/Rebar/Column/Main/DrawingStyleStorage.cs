using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Media;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public static class DrawingStyleStorage
{
	public static readonly Tuple<string, string, string>[] mcRnQf7mvVm;

	public static readonly Tuple<string, string>[] AsNnQIo8Xqd;

	public static readonly Dictionary<string, double[]> XlwnQyusPZW;

	public static readonly Dictionary<string, Tuple<int, string>> jZjnQSaGkKU;

	public static readonly Dictionary<string, Tuple<int, string>> DvCnQWRyGrH;

	public static readonly ShopTextScaleGroup[] YlgnQ85BKeB;

	public static readonly double[] wEAnQ5KEK78;

	private static DrawingStyleSettings g7BnQu44Bl8;

	[CompilerGenerated]
	private static Action V6xnQ1T2BGL;

	private static object TfpFb8hA1wewOptYt2rA;

	public static DrawingStyleSettings Current
	{
		get
		{
			if (g7BnQu44Bl8 == null)
			{
				g7BnQu44Bl8 = Load();
			}
			return g7BnQu44Bl8;
		}
	}

	public static event Action StyleChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = V6xnQ1T2BGL;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref V6xnQ1T2BGL, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = V6xnQ1T2BGL;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref V6xnQ1T2BGL, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static string ggbnQBPgfry()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "drawing_style.json");
	}

	public static DrawingStyleSettings By2nQGh7r88()
	{
		DrawingStyleSettings drawingStyleSettings2 = new DrawingStyleSettings
		{
			TextMm = 2.0,
			OneLayoutPerFrame = false,
			SeparateScheduleFrame = true
		};
		foreach (KeyValuePair<string, double[]> item in XlwnQyusPZW)
		{
			drawingStyleSettings2.Scales[item.Key] = new double[2]
			{
				item.Value[0],
				item.Value[1]
			};
		}
		Tuple<string, string, string>[] array = mcRnQf7mvVm;
		foreach (Tuple<string, string, string> tuple in array)
		{
			drawingStyleSettings2.Layers[tuple.Item1] = new List<object> { tuple.Item3, 0, "" };
		}
		return drawingStyleSettings2;
	}

	public static DrawingStyleSettings Load()
	{
		DrawingStyleSettings drawingStyleSettings2 = By2nQGh7r88();
		try
		{
			string path = ggbnQBPgfry();
			if (File.Exists(path))
			{
				Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText(path, Encoding.UTF8));
				if (dictionary != null)
				{
					if (dictionary.TryGetValue("text_mm", out var value) && value != null && double.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
					{
						drawingStyleSettings2.TextMm = Math.Max(0.8, Math.Min(6.0, result));
					}
					if (dictionary.TryGetValue("one_layout_per_frame", out var value2) && value2 != null)
					{
						drawingStyleSettings2.OneLayoutPerFrame = Convert.ToBoolean(value2);
					}
					if (dictionary.TryGetValue("separate_schedule_frame", out var value3) && value3 != null)
					{
						drawingStyleSettings2.SeparateScheduleFrame = Convert.ToBoolean(value3);
					}
					if (dictionary.TryGetValue("scales", out var value4) && value4 != null)
					{
						Dictionary<string, double[]> dictionary2 = JsonConvert.DeserializeObject<Dictionary<string, double[]>>(JsonConvert.SerializeObject(value4));
						if (dictionary2 != null)
						{
							foreach (KeyValuePair<string, double[]> item2 in dictionary2)
							{
								if (item2.Value != null && item2.Value.Length >= 2)
								{
									drawingStyleSettings2.Scales[item2.Key] = new double[2]
									{
										Math.Max(1.0, item2.Value[0]),
										Math.Max(1.0, item2.Value[1])
									};
								}
							}
						}
					}
					if (dictionary.TryGetValue("block_over", out var value5) && value5 != null)
					{
						Dictionary<string, double> dictionary3 = JsonConvert.DeserializeObject<Dictionary<string, double>>(JsonConvert.SerializeObject(value5));
						if (dictionary3 != null)
						{
							foreach (KeyValuePair<string, double> item3 in dictionary3)
							{
								if (item3.Value > 0.0)
								{
									drawingStyleSettings2.BlockOver[item3.Key] = item3.Value;
								}
							}
						}
					}
					if (dictionary.TryGetValue("layers", out var value6) && value6 != null)
					{
						Dictionary<string, List<object>> dictionary4 = JsonConvert.DeserializeObject<Dictionary<string, List<object>>>(JsonConvert.SerializeObject(value6));
						if (dictionary4 != null)
						{
							foreach (KeyValuePair<string, List<object>> item4 in dictionary4)
							{
								if (!drawingStyleSettings2.Layers.ContainsKey(item4.Key) || item4.Value == null || item4.Value.Count < 1)
								{
									continue;
								}
								string text = Convert.ToString(item4.Value[0])?.Trim();
								if (string.IsNullOrEmpty(text))
								{
									text = Convert.ToString(drawingStyleSettings2.Layers[item4.Key][0]);
								}
								int num = ((item4.Value.Count > 1 && int.TryParse(Convert.ToString(item4.Value[1]), out var result2)) ? result2 : 0);
								object obj;
								if (item4.Value.Count > 2)
								{
									string? text2 = Convert.ToString(item4.Value[2]);
									if (text2 == null)
									{
										obj = null;
									}
									else
									{
										obj = text2.Trim();
										if (obj != null)
										{
											goto IL_0134;
										}
									}
									obj = "";
								}
								else
								{
									obj = "";
								}
								goto IL_0134;
								IL_0134:
								string item = (string)obj;
								drawingStyleSettings2.Layers[item4.Key] = new List<object> { text, num, item };
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		g7BnQu44Bl8 = drawingStyleSettings2;
		return drawingStyleSettings2;
	}

	public static void Save(DrawingStyleSettings data = null)
	{
		if (data != null)
		{
			g7BnQu44Bl8 = data;
		}
		if (g7BnQu44Bl8 == null)
		{
			return;
		}
		try
		{
			string path = ggbnQBPgfry();
			string directoryName = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(new Dictionary<string, object>
			{
				{ "text_mm", g7BnQu44Bl8.TextMm },
				{ "scales", g7BnQu44Bl8.Scales },
				{ "layers", g7BnQu44Bl8.Layers },
				{ "block_over", g7BnQu44Bl8.BlockOver },
				{ "one_layout_per_frame", g7BnQu44Bl8.OneLayoutPerFrame },
				{ "separate_schedule_frame", g7BnQu44Bl8.SeparateScheduleFrame }
			}, Formatting.Indented);
			File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
		V6xnQ1T2BGL?.Invoke();
	}

	public static double lfnnQhBtEDi(string string_0, double double_1, double double_2)
	{
		ShopTextScaleGroup[] ylgnQ85BKeB = YlgnQ85BKeB;
		foreach (ShopTextScaleGroup shopTextScaleGroup in ylgnQ85BKeB)
		{
			if (string.Equals(shopTextScaleGroup.GroupKey, string_0, StringComparison.OrdinalIgnoreCase))
			{
				return shopTextScaleGroup.Factor * double_1 * ((!shopTextScaleGroup.ScaleByTextMm) ? 1.0 : (double_2 / 2.0));
			}
		}
		return double_1;
	}

	public static double th6nQwW7wbT(string string_0, double double_1)
	{
		DrawingStyleSettings current = Current;
		string key = string.Format(CultureInfo.InvariantCulture, "{0:G}|{1}", double_1, string_0);
		if (current.BlockOver == null || !current.BlockOver.TryGetValue(key, out var value) || !(value > 0.0))
		{
			return lfnnQhBtEDi(string_0, double_1, current.TextMm);
		}
		return value;
	}

	public static string aKHnQQJXOCy(string string_0)
	{
		string n = (string_0 ?? "").ToUpperInvariant();
		if (!n.StartsWith("HT_BLOCK_THEP"))
		{
			ShopTextScaleGroup[] ylgnQ85BKeB = YlgnQ85BKeB;
			int num = 0;
			ShopTextScaleGroup shopTextScaleGroup;
			while (true)
			{
				if (num >= ylgnQ85BKeB.Length)
				{
					return null;
				}
				shopTextScaleGroup = ylgnQ85BKeB[num];
				if (shopTextScaleGroup.Prefixes.Any((string p) => n.StartsWith(p, StringComparison.OrdinalIgnoreCase)) && (!(shopTextScaleGroup.GroupKey == "tag") || (n.Length >= 5 && char.IsDigit(n[4]))))
				{
					break;
				}
				num++;
			}
			return shopTextScaleGroup.GroupKey;
		}
		return null;
	}

	public static double jnunQ6wfXdK(string string_0, double double_1, double double_2)
	{
		string text = aKHnQQJXOCy(string_0);
		if (string.IsNullOrEmpty(text))
		{
			return double_1;
		}
		return th6nQwW7wbT(text, double_2);
	}

	public static string cA3nQrhU8aO(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string text = string_0;
			Tuple<string, string, string>[] array;
			if (!string_0.StartsWith("HT_", StringComparison.OrdinalIgnoreCase))
			{
				if (string_0 == "KC_LOT")
				{
					text = "KC_MANH";
				}
			}
			else
			{
				array = mcRnQf7mvVm;
				foreach (Tuple<string, string, string> tuple in array)
				{
					if (string.Equals(tuple.Item3, string_0, StringComparison.OrdinalIgnoreCase))
					{
						text = tuple.Item1;
						break;
					}
				}
			}
			DrawingStyleSettings current = Current;
			if (current.Layers != null && current.Layers.TryGetValue(text, out var value) && value != null && value.Count > 0)
			{
				string text2 = Convert.ToString(value[0])?.Trim();
				if (!string.IsNullOrEmpty(text2))
				{
					return text2;
				}
			}
			array = mcRnQf7mvVm;
			foreach (Tuple<string, string, string> tuple2 in array)
			{
				if (string.Equals(tuple2.Item1, text, StringComparison.OrdinalIgnoreCase))
				{
					return tuple2.Item3;
				}
			}
			return string_0;
		}
		return "HT_net thay";
	}

	public static List<Tuple<string, int, string>> BgmnQXtDAcD()
	{
		List<Tuple<string, int, string>> list = new List<Tuple<string, int, string>>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		DrawingStyleSettings current = Current;
		Tuple<string, string, string>[] array = mcRnQf7mvVm;
		int num = 0;
		while (num < array.Length)
		{
			Tuple<string, string, string> tuple = array[num];
			string text = tuple.Item3;
			int num2 = 0;
			string text2 = "";
			object obj;
			if (current.Layers != null && current.Layers.TryGetValue(tuple.Item1, out var value) && value != null && value.Count > 0)
			{
				string text3 = Convert.ToString(value[0])?.Trim();
				if (!string.IsNullOrEmpty(text3))
				{
					text = text3;
				}
				if (value.Count > 1 && int.TryParse(Convert.ToString(value[1]), out var result))
				{
					num2 = result;
				}
				if (value.Count > 2)
				{
					string? text4 = Convert.ToString(value[2]);
					if (text4 != null)
					{
						obj = text4.Trim();
						if (obj != null)
						{
							goto IL_0140;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_0140;
				}
			}
			goto IL_00b1;
			IL_00b1:
			int num3 = 7;
			string text5 = "";
			if (!DvCnQWRyGrH.TryGetValue(text, out var value2))
			{
				if (DvCnQWRyGrH.TryGetValue(tuple.Item3, out var value3))
				{
					num3 = value3.Item1;
					text5 = ((!(value3.Item2 == "Continuous")) ? value3.Item2 : "");
				}
			}
			else
			{
				num3 = value2.Item1;
				text5 = ((!(value2.Item2 == "Continuous")) ? value2.Item2 : "");
			}
			int item = ((num2 <= 0) ? num3 : num2);
			string item2;
			if (string.IsNullOrEmpty(text2))
			{
				item2 = text5;
			}
			else
			{
				item2 = ((!(text2 == "Continuous")) ? text2 : "");
			}
			if (hashSet.Add(text))
			{
				list.Add(Tuple.Create(text, item, item2));
			}
			num++;
			continue;
			IL_0140:
			text2 = (string)obj;
			goto IL_00b1;
		}
		foreach (KeyValuePair<string, Tuple<int, string>> item3 in DvCnQWRyGrH)
		{
			if (hashSet.Add(item3.Key))
			{
				list.Add(Tuple.Create(item3.Key, item3.Value.Item1, (!(item3.Value.Item2 == "Continuous")) ? item3.Value.Item2 : ""));
			}
		}
		return list;
	}

	public static Color xOsnQ0mL9DK(int int_0)
	{
		switch (int_0)
		{
		case 50:
			return Color.FromRgb(byte.MaxValue, 213, 79);
		case 30:
			return Color.FromRgb(byte.MaxValue, 152, 0);
		case 220:
			return Color.FromRgb(byte.MaxValue, 64, 129);
		case 1:
			return Color.FromRgb(byte.MaxValue, 59, 59);
		case 2:
			return Color.FromRgb(byte.MaxValue, 235, 59);
		case 3:
			return Color.FromRgb(0, 230, 118);
		case 4:
			return Color.FromRgb(0, 229, byte.MaxValue);
		case 5:
			return Color.FromRgb(68, 138, byte.MaxValue);
		case 6:
			return Color.FromRgb(224, 64, 251);
		case 7:
			return Color.FromRgb(245, 245, 245);
		case 8:
			return Color.FromRgb(110, 118, 129);
		case 9:
			return Color.FromRgb(158, 167, 178);
		default:
			if (int_0 >= 250 && int_0 <= 255)
			{
				byte b = (new byte[6] { 51, 80, 105, 130, 190, 255 })[int_0 - 250];
				byte b2 = b;
				return Color.FromRgb(b, b2, b2);
			}
			if (int_0 >= 10 && int_0 <= 249)
			{
				double double_ = (double)((int_0 - 10) / 10) * 15.0;
				int num = (int_0 - 10) % 10;
				double double_2 = ((num % 2 == 0) ? 1.0 : 0.5);
				double double_3 = (new double[10] { 1.0, 1.0, 0.65, 0.65, 0.5, 0.5, 0.4, 0.4, 0.3, 0.3 })[num];
				return rlinQ2TkMGU(double_, double_2, double_3);
			}
			return Color.FromRgb(90, 96, 108);
		case 94:
			return Color.FromRgb(102, 187, 106);
		}
	}

	private static Color rlinQ2TkMGU(double double_1, double double_2, double double_3)
	{
		double num = double_3 * double_2;
		double num2 = num * (1.0 - Math.Abs(double_1 / 60.0 % 2.0 - 1.0));
		double num3 = double_3 - num;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		if (double_1 >= 60.0)
		{
			if (double_1 >= 120.0)
			{
				if (double_1 >= 180.0)
				{
					if (double_1 >= 240.0)
					{
						if (double_1 >= 300.0)
						{
							num4 = num;
							num6 = num2;
						}
						else
						{
							num4 = num2;
							num6 = num;
						}
					}
					else
					{
						num5 = num2;
						num6 = num;
					}
				}
				else
				{
					num5 = num;
					num6 = num2;
				}
			}
			else
			{
				num4 = num2;
				num5 = num;
			}
		}
		else
		{
			num4 = num;
			num5 = num2;
		}
		return Color.FromRgb((byte)Math.Round((num4 + num3) * 255.0), (byte)Math.Round((num5 + num3) * 255.0), (byte)Math.Round((num6 + num3) * 255.0));
	}

	static DrawingStyleStorage()
	{
		mcRnQf7mvVm = new Tuple<string, string, string>[12]
		{
			Tuple.Create("KC_TRUC", "Trục / lưới trục", "HT_grid"),
			Tuple.Create("KC_COT", "Cột", "HT_cot"),
			Tuple.Create("KC_COC", "Cọc", "HT_Coc"),
			Tuple.Create("KC_DAI", "Nét thấy (đài, dầm, thân)", "HT_net thay"),
			Tuple.Create("KC_MANH", "Nét mảnh", "HT_net manh"),
			Tuple.Create("KC_KHUAT", "Nét khuất", "HT_net khuat"),
			Tuple.Create("KC_KHUNG", "Khung bản vẽ", "HT_net khung"),
			Tuple.Create("KC_THEP", "Thép chủ", "HT_thep chu"),
			Tuple.Create("KC_THEP_DAI", "Thép đai", "HT_thep dai"),
			Tuple.Create("KC_DIM", "Kích thước", "HT_dim"),
			Tuple.Create("KC_TEXT", "Chữ / ghi chú", "HT_text"),
			Tuple.Create("KC_HATCH", "Mặt cắt (hatch)", "HT_Hatch")
		};
		AsNnQIo8Xqd = new Tuple<string, string>[4]
		{
			Tuple.Create("footing", "Móng / đài"),
			Tuple.Create("column", "Cột"),
			Tuple.Create("beam", "Dầm"),
			Tuple.Create("stair", "Thang")
		};
		XlwnQyusPZW = new Dictionary<string, double[]>
		{
			{
				"footing",
				new double[2] { 20.0, 10.0 }
			},
			{
				"column",
				new double[2] { 25.0, 12.5 }
			},
			{
				"beam",
				new double[2] { 20.0, 10.0 }
			},
			{
				"stair",
				new double[2] { 20.0, 10.0 }
			}
		};
		jZjnQSaGkKU = new Dictionary<string, Tuple<int, string>>
		{
			{
				"KC_TRUC",
				Tuple.Create(1, "CENTER")
			},
			{
				"KC_COT",
				Tuple.Create(4, "Continuous")
			},
			{
				"KC_COC",
				Tuple.Create(6, "Continuous")
			},
			{
				"KC_DAI",
				Tuple.Create(2, "Continuous")
			},
			{
				"KC_MANH",
				Tuple.Create(8, "Continuous")
			},
			{
				"KC_KHUAT",
				Tuple.Create(8, "DASHED")
			},
			{
				"KC_KHUNG",
				Tuple.Create(7, "Continuous")
			},
			{
				"KC_THEP",
				Tuple.Create(1, "Continuous")
			},
			{
				"KC_THEP_DAI",
				Tuple.Create(3, "Continuous")
			},
			{
				"KC_DIM",
				Tuple.Create(3, "Continuous")
			},
			{
				"KC_TEXT",
				Tuple.Create(7, "Continuous")
			},
			{
				"KC_HATCH",
				Tuple.Create(8, "Continuous")
			}
		};
		DvCnQWRyGrH = new Dictionary<string, Tuple<int, string>>(StringComparer.OrdinalIgnoreCase)
		{
			{
				"HT_grid",
				Tuple.Create(8, "CENTER")
			},
			{
				"HT_cot",
				Tuple.Create(7, "Continuous")
			},
			{
				"HT_Coc",
				Tuple.Create(50, "HIDDEN")
			},
			{
				"HT_net thay",
				Tuple.Create(4, "Continuous")
			},
			{
				"HT_net manh",
				Tuple.Create(8, "Continuous")
			},
			{
				"HT_net khuat",
				Tuple.Create(9, "HIDDEN")
			},
			{
				"HT_net khung",
				Tuple.Create(3, "Continuous")
			},
			{
				"HT_thep chu",
				Tuple.Create(1, "Continuous")
			},
			{
				"HT_thep dai",
				Tuple.Create(220, "Continuous")
			},
			{
				"HT_dim",
				Tuple.Create(8, "Continuous")
			},
			{
				"HT_text",
				Tuple.Create(7, "Continuous")
			},
			{
				"HT_Hatch",
				Tuple.Create(8, "Continuous")
			},
			{
				"HT_Link",
				Tuple.Create(94, "Continuous")
			},
			{
				"HT_Name",
				Tuple.Create(3, "Continuous")
			},
			{
				"HT_doituong",
				Tuple.Create(6, "Continuous")
			}
		};
		YlgnQ85BKeB = new ShopTextScaleGroup[6]
		{
			new ShopTextScaleGroup
			{
				GroupKey = "tag",
				Label = "Tag thép (HT_T1…T8)",
				Prefixes = new string[1] { "HT_T" },
				ScaleByTextMm = true,
				Factor = 1.0
			},
			new ShopTextScaleGroup
			{
				GroupKey = "sec",
				Label = "Ký hiệu mặt cắt (HT_MC_*)",
				Prefixes = new string[1] { "HT_MC_" },
				ScaleByTextMm = true,
				Factor = 1.0
			},
			new ShopTextScaleGroup
			{
				GroupKey = "grid",
				Label = "Bong bóng trục (HT_block_GRID1)",
				Prefixes = new string[1] { "HT_BLOCK_GRID" },
				ScaleByTextMm = true,
				Factor = 1.0
			},
			new ShopTextScaleGroup
			{
				GroupKey = "ct",
				Label = "Cao độ / chú thích (HT_block_CT)",
				Prefixes = new string[3] { "HT_BLOCK_CT", "HT_BLOCK_KHTCT", "HT_CAODO" },
				ScaleByTextMm = true,
				Factor = 1.0
			},
			new ShopTextScaleGroup
			{
				GroupKey = "sched",
				Label = "Bảng thống kê (HT_01…22, HT_KXD)",
				Prefixes = new string[5] { "HT_0", "HT_1", "HT_2", "HT_KXD", "HT_TIEUDE" },
				ScaleByTextMm = false,
				Factor = 0.005
			},
			new ShopTextScaleGroup
			{
				GroupKey = "name",
				Label = "Tên bản vẽ (HT_block_Ten)",
				Prefixes = new string[1] { "HT_BLOCK_TEN" },
				ScaleByTextMm = false,
				Factor = 0.9
			}
		};
		wEAnQ5KEK78 = new double[11]
		{
			10.0, 15.0, 20.0, 25.0, 30.0, 40.0, 50.0, 75.0, 100.0, 150.0,
			200.0
		};
	}

	internal static bool GR6p4VhA74xtoUVCA3tX()
	{
		return TfpFb8hA1wewOptYt2rA == null;
	}
}

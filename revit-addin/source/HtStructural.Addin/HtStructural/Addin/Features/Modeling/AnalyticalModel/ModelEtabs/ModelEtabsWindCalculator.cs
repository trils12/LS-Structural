using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public static class ModelEtabsWindCalculator
{
	private static readonly double[] Py3mgLeP6jw;

	private static readonly Dictionary<string, double[]> rBWmgCllxoW;

	private static object yLSvC76w5Bwbi5LlFZNo;

	public static double pWLmgVN8nfn(string string_0)
	{
		object obj;
		if (string_0 == null)
		{
			obj = null;
		}
		else
		{
			obj = string_0.ToUpper();
			if (obj != null)
			{
				goto IL_000b;
			}
		}
		obj = "II-B";
		goto IL_000b;
		IL_000b:
		string text = (string)obj;
		if (text != null)
		{
			switch (text.Length)
			{
			case 5:
			{
				char c = text[4];
				if (c != 'A')
				{
					if (c == 'B' && text == "III-B")
					{
						return 1.25;
					}
				}
				else if (text == "III-A")
				{
					return 1.25;
				}
				break;
			}
			case 3:
			{
				char c = text[0];
				if (c != 'I')
				{
					if (c == 'V')
					{
						if (text == "V-A")
						{
							return 1.85;
						}
						if (text == "V-B")
						{
							return 1.85;
						}
					}
				}
				else
				{
					if (text == "I-A")
					{
						return 0.65;
					}
					if (text == "I-B")
					{
						return 0.65;
					}
				}
				break;
			}
			case 4:
			{
				char c = text[1];
				if (c == 'I')
				{
					if (text == "II-A")
					{
						return 0.95;
					}
					if (text == "II-B")
					{
						return 0.95;
					}
				}
				else if (c == 'V')
				{
					if (text == "IV-A")
					{
						return 1.55;
					}
					if (text == "IV-B")
					{
						return 1.55;
					}
				}
				break;
			}
			}
		}
		return 0.95;
	}

	public static double w7VmgnTmx5B(double double_1, string string_0)
	{
		object obj;
		if (double_1 > 3.0)
		{
			if (string_0 != null)
			{
				obj = string_0.ToUpper();
				if (obj != null)
				{
					goto IL_0021;
				}
			}
			else
			{
				obj = null;
			}
			obj = "B";
			goto IL_0021;
		}
		Dictionary<string, double[]> dictionary = rBWmgCllxoW;
		object obj2;
		if (string_0 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = string_0.ToUpper();
			if (obj2 != null)
			{
				goto IL_00f6;
			}
		}
		obj2 = "B";
		goto IL_00f6;
		IL_0021:
		string key = (string)obj;
		if (!rBWmgCllxoW.ContainsKey(key))
		{
			key = "B";
		}
		double[] array = rBWmgCllxoW[key];
		if (double_1 < Py3mgLeP6jw[Py3mgLeP6jw.Length - 1])
		{
			for (int i = 0; i < Py3mgLeP6jw.Length - 1; i++)
			{
				if (!(double_1 < Py3mgLeP6jw[i]) && double_1 <= Py3mgLeP6jw[i + 1])
				{
					double num = Py3mgLeP6jw[i];
					double num2 = Py3mgLeP6jw[i + 1];
					double num3 = array[i];
					double num4 = array[i + 1];
					return num3 + (num4 - num3) * (double_1 - num) / (num2 - num);
				}
			}
			return 0.74;
		}
		return array[^1];
		IL_00f6:
		return dictionary[(string)obj2][0];
	}

	public static double Jc8mgspqewk(double double_1, string string_0)
	{
		if (!(double_1 >= 3.0))
		{
			double_1 = 3.0;
		}
		object obj;
		if (string_0 != null)
		{
			obj = string_0.ToUpper();
			if (obj != null)
			{
				goto IL_001f;
			}
		}
		else
		{
			obj = null;
		}
		obj = "B";
		goto IL_001f;
		IL_001f:
		string text = (string)obj;
		double num = 0.19;
		switch (text)
		{
		case "C":
			num = 0.28;
			break;
		case "A":
			num = 0.12;
			break;
		case "B":
			num = 0.19;
			break;
		case "D":
			num = 0.38;
			break;
		}
		return num * Math.Pow(10.0 / double_1, 0.16);
	}

	public static double xBpmgH0Mq54(double double_1, double double_2, string string_0)
	{
		double num = Math.Max(3.0, 0.6 * double_1);
		double num2 = Jc8mgspqewk(num, string_0);
		double val = 100.0 * Math.Pow(num / 10.0, 0.3);
		double num3 = Math.Sqrt(1.0 / (1.0 + 0.63 * Math.Pow((double_2 + double_1) / Math.Max(1.0, val), 0.63)));
		double value = 0.925 * (1.0 + 5.779999999999999 * num2 * num3) / (1.0 + 5.779999999999999 * num2);
		return Math.Max(0.85, Math.Min(1.25, Math.Round(value, 3)));
	}

	public static List<WindStoryLoad> pN2mgUHiXtt(StructuralModel3D structuralModel3D_0)
	{
		List<WindStoryLoad> list = new List<WindStoryLoad>();
		if (structuralModel3D_0 == null || structuralModel3D_0.Stories == null || structuralModel3D_0.Stories.Count <= 1)
		{
			return list;
		}
		WindLoadConfig windLoadConfig = structuralModel3D_0.WindConfig ?? new WindLoadConfig();
		windLoadConfig.Q0 = pWLmgVN8nfn(windLoadConfig.WindZone);
		double num = ((structuralModel3D_0.XGrids.Count <= 0) ? 0.0 : structuralModel3D_0.XGrids.Min((GridAxisData g) => g.Position));
		double num2 = ((structuralModel3D_0.XGrids.Count <= 0) ? 10.0 : structuralModel3D_0.XGrids.Max((GridAxisData g) => g.Position));
		double num3 = ((structuralModel3D_0.YGrids.Count <= 0) ? 0.0 : structuralModel3D_0.YGrids.Min((GridAxisData g) => g.Position));
		double num4 = ((structuralModel3D_0.YGrids.Count <= 0) ? 10.0 : structuralModel3D_0.YGrids.Max((GridAxisData g) => g.Position));
		double num5 = Math.Abs(num2 - num);
		double num6 = Math.Abs(num4 - num3);
		double elevation = structuralModel3D_0.Stories.Last().Elevation;
		double num7 = xBpmgH0Mq54(elevation, num6, windLoadConfig.TerrainType);
		double num8 = xBpmgH0Mq54(elevation, num5, windLoadConfig.TerrainType);
		for (int num9 = 1; num9 < structuralModel3D_0.Stories.Count; num9++)
		{
			StoryLevelData storyLevelData = structuralModel3D_0.Stories[num9];
			double elevation2 = storyLevelData.Elevation;
			double height = storyLevelData.Height;
			double num10 = ((num9 >= structuralModel3D_0.Stories.Count - 1) ? storyLevelData.Height : structuralModel3D_0.Stories[num9 + 1].Height);
			double num11 = (height + num10) / 2.0;
			double num12 = w7VmgnTmx5B(elevation2, windLoadConfig.TerrainType);
			double num13 = ((windLoadConfig.GammaP <= 0.0) ? 2.1 : windLoadConfig.GammaP);
			double num14 = windLoadConfig.Q0 * num12 * num13;
			double num15 = num14 * 0.8 * num7;
			double num16 = num14 * 0.6 * num7;
			double num17 = num14 * 0.8 * num8;
			double num18 = num14 * 0.6 * num8;
			double value = num15 * num11;
			double value2 = num16 * num11;
			double value3 = num17 * num11;
			double value4 = num18 * num11;
			double value5 = (num15 + num16) * num6 * num11;
			double value6 = (num17 + num18) * num5 * num11;
			WindStoryLoad item = new WindStoryLoad
			{
				StoryName = storyLevelData.Name,
				Elevation = elevation2,
				StoryHeight = height,
				Kz = Math.Round(num12, 3),
				Qk = Math.Round(num14 * num7, 3),
				ForceWx = Math.Round(value5, 2),
				ForceWy = Math.Round(value6, 2),
				LineLoadWxDon = Math.Round(value, 2),
				LineLoadWxHut = Math.Round(value2, 2),
				LineLoadWyDon = Math.Round(value3, 2),
				LineLoadWyHut = Math.Round(value4, 2)
			};
			list.Add(item);
		}
		structuralModel3D_0.WindStoryLoads = list;
		return list;
	}

	static ModelEtabsWindCalculator()
	{
		Py3mgLeP6jw = new double[15]
		{
			3.0, 5.0, 10.0, 15.0, 20.0, 30.0, 40.0, 50.0, 60.0, 80.0,
			100.0, 150.0, 200.0, 300.0, 400.0
		};
		rBWmgCllxoW = new Dictionary<string, double[]>
		{
			{
				"A",
				new double[15]
				{
					0.82, 0.9, 1.0, 1.07, 1.13, 1.21, 1.27, 1.32, 1.36, 1.43,
					1.49, 1.6, 1.68, 1.8, 1.89
				}
			},
			{
				"B",
				new double[15]
				{
					0.54, 0.62, 0.74, 0.82, 0.88, 0.98, 1.05, 1.11, 1.16, 1.24,
					1.31, 1.43, 1.52, 1.66, 1.76
				}
			},
			{
				"C",
				new double[15]
				{
					0.34, 0.4, 0.5, 0.57, 0.63, 0.72, 0.79, 0.85, 0.9, 0.99,
					1.06, 1.19, 1.29, 1.44, 1.55
				}
			},
			{
				"D",
				new double[15]
				{
					0.22, 0.26, 0.33, 0.39, 0.44, 0.52, 0.59, 0.65, 0.7, 0.78,
					0.85, 0.98, 1.08, 1.23, 1.34
				}
			}
		};
	}

	internal static bool j4dwDL6wuAoPKpuEi5Zu()
	{
		return yLSvC76w5Bwbi5LlFZNo == null;
	}
}

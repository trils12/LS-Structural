using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public static class QuickModelGenerator
{
	internal static object RW1gUF6Y6Ga35O61UDCk;

	public static List<double> Tv0N1BWR2Ro(string? input, double double_0 = 6.0)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(input))
		{
			string[] array = input.Split(new char[4] { ',', ';', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (text.Contains("*") || text.Contains("x") || text.Contains("X"))
				{
					char separator;
					if (text.Contains("*"))
					{
						separator = '*';
					}
					else
					{
						separator = ((!text.Contains("x")) ? 'X' : 'x');
					}
					string[] array2 = text.Split(separator);
					if (array2.Length == 2 && int.TryParse(array2[0].Trim(), out var result) && double.TryParse(array2[1].Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result2) && result > 0 && result2 > 0.0)
					{
						for (int j = 0; j < result; j++)
						{
							list.Add(result2);
						}
						continue;
					}
				}
				if (double.TryParse(text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result3) && result3 > 0.0)
				{
					list.Add(result3);
				}
			}
			if (list.Count == 0)
			{
				list.Add(double_0);
			}
			return list;
		}
		list.Add(double_0);
		return list;
	}

	public static List<double> ACRN1GaBLT9(string? input, int int_0, double double_0 = 3.3)
	{
		List<double> list = Tv0N1BWR2Ro(input, double_0);
		if (int_0 <= 0)
		{
			int_0 = list.Count;
		}
		List<double> list2 = new List<double>();
		for (int i = 0; i < int_0; i++)
		{
			if (i >= list.Count)
			{
				list2.Add(list.Last());
			}
			else
			{
				list2.Add(list[i]);
			}
		}
		return list2;
	}

	public static string UHDN1hilduf(int int_0)
	{
		string text = "";
		for (int_0++; int_0 > 0; int_0 = (int_0 - 1) / 26)
		{
			int num = (int_0 - 1) % 26;
			text = (char)(65 + num) + text;
		}
		return text;
	}

	public static double OX5N1wcFrRY(string string_0)
	{
		string text = string_0?.Trim().ToUpperInvariant();
		if (text != null)
		{
			int length = text.Length;
			if (length == 3)
			{
				switch (text[1])
				{
				case '4':
					if (text == "B40")
					{
						return 36000000.0;
					}
					break;
				case '2':
					if (text == "B20")
					{
						return 27500000.0;
					}
					if (text == "B25")
					{
						return 30000000.0;
					}
					break;
				case '1':
					if (text == "B15")
					{
						return 24000000.0;
					}
					break;
				case '3':
					if (!(text == "B30"))
					{
						if (text == "B35")
						{
							return 34500000.0;
						}
						break;
					}
					return 32500000.0;
				}
			}
			else if (length == 5 && text == "B22.5")
			{
				return 29000000.0;
			}
		}
		return 30000000.0;
	}

	public static void OTMN1QVcFoA(HtFemEngine yju4XAN5B8vaWQyoLta7_0, QuickModelSettings quickModelSettings_0)
	{
		yju4XAN5B8vaWQyoLta7_0.Nodes.Clear();
		yju4XAN5B8vaWQyoLta7_0.Columns.Clear();
		yju4XAN5B8vaWQyoLta7_0.Beams.Clear();
		yju4XAN5B8vaWQyoLta7_0.Slabs.Clear();
		yju4XAN5B8vaWQyoLta7_0.ShellMesh.Clear();
		yju4XAN5B8vaWQyoLta7_0.Levels.Clear();
		yju4XAN5B8vaWQyoLta7_0.Grids.Clear();
		yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Clear();
		yju4XAN5B8vaWQyoLta7_0.RevitCombinations.Clear();
		List<double> list4;
		List<double> list5;
		List<double> list6;
		List<string> list7;
		List<string> list8;
		List<string> list9;
		if (quickModelSettings_0.GridsX == null || quickModelSettings_0.GridsX.Count < 2 || quickModelSettings_0.GridsY == null || quickModelSettings_0.GridsY.Count < 2 || quickModelSettings_0.Stories == null || quickModelSettings_0.Stories.Count < 2)
		{
			List<double> list = Tv0N1BWR2Ro(quickModelSettings_0.SpanStringX);
			List<double> list2 = Tv0N1BWR2Ro(quickModelSettings_0.SpanStringY, 5.0);
			List<double> list3 = ACRN1GaBLT9(quickModelSettings_0.StoryHeightString, quickModelSettings_0.NumStories);
			list4 = new List<double> { 0.0 };
			foreach (double item in list)
			{
				list4.Add(list4.Last() + item);
			}
			list5 = new List<double> { 0.0 };
			foreach (double item2 in list2)
			{
				list5.Add(list5.Last() + item2);
			}
			list6 = new List<double> { 0.0 };
			foreach (double item3 in list3)
			{
				list6.Add(list6.Last() + item3);
			}
			list7 = list4.Select((double _, int i) => $"{i + 1}").ToList();
			list8 = list5.Select((double _, int j) => UHDN1hilduf(j)).ToList();
			list9 = list6.Select((double _, int s) => (s == 0) ? "Base" : ("F" + ((s >= 10) ? $"{s}" : $"0{s}"))).ToList();
		}
		else
		{
			quickModelSettings_0.WhpN1VPKwej();
			list4 = quickModelSettings_0.GridsX.Select((QuickModelGridRow g) => g.Ordinate).ToList();
			list5 = quickModelSettings_0.GridsY.Select((QuickModelGridRow g) => g.Ordinate).ToList();
			list6 = quickModelSettings_0.Stories.Select((QuickModelStoryRow st) => st.Elevation).ToList();
			list7 = quickModelSettings_0.GridsX.Select((QuickModelGridRow g) => string.IsNullOrWhiteSpace(g.Name) ? "?" : g.Name.Trim()).ToList();
			list8 = quickModelSettings_0.GridsY.Select((QuickModelGridRow g) => string.IsNullOrWhiteSpace(g.Name) ? "?" : g.Name.Trim()).ToList();
			list9 = quickModelSettings_0.Stories.Select((QuickModelStoryRow st) => string.IsNullOrWhiteSpace(st.Name) ? "?" : st.Name.Trim()).ToList();
		}
		int count = list4.Count;
		int count2 = list5.Count;
		int num = list6.Count - 1;
		for (int num2 = 0; num2 < list6.Count; num2++)
		{
			yju4XAN5B8vaWQyoLta7_0.Levels.Add(new HtLevel
			{
				Id = num2,
				Name = list9[num2],
				Elevation = list6[num2],
				StoryIndex = num2
			});
		}
		double num3 = list4.First();
		double num4 = list4.Last();
		double num5 = list5.First();
		double num6 = list5.Last();
		double num7 = 1.0;
		for (int num8 = 0; num8 < count; num8++)
		{
			yju4XAN5B8vaWQyoLta7_0.Grids.Add(new HtGridLine
			{
				Id = num8 + 1,
				Name = list7[num8],
				X1 = list4[num8],
				Y1 = num5 - num7,
				X2 = list4[num8],
				Y2 = num6 + num7,
				Direction = "Y"
			});
		}
		for (int num9 = 0; num9 < count2; num9++)
		{
			yju4XAN5B8vaWQyoLta7_0.Grids.Add(new HtGridLine
			{
				Id = 100 + num9 + 1,
				Name = list8[num9],
				X1 = num3 - num7,
				Y1 = list5[num9],
				X2 = num4 + num7,
				Y2 = list5[num9],
				Direction = "X"
			});
		}
		wO7N160ogXi(yju4XAN5B8vaWQyoLta7_0, quickModelSettings_0.AutoAddSelfWeight);
		if (quickModelSettings_0.BlankModelOnly)
		{
			yju4XAN5B8vaWQyoLta7_0.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(yju4XAN5B8vaWQyoLta7_0);
			yju4XAN5B8vaWQyoLta7_0.IsBenchmarkModel = false;
			return;
		}
		int num10 = 0;
		HtNode[,,] array = new HtNode[list6.Count, count2, count];
		for (int num11 = 0; num11 < list6.Count; num11++)
		{
			double z = list6[num11];
			for (int num12 = 0; num12 < count2; num12++)
			{
				for (int num13 = 0; num13 < count; num13++)
				{
					HtNode htNode = new HtNode(num10++, list4[num13], list5[num12], z, num11, num13, num12);
					yju4XAN5B8vaWQyoLta7_0.Nodes.Add(htNode);
					array[num11, num12, num13] = htNode;
				}
			}
		}
		double width = quickModelSettings_0.ColumnWidthMm / 1000.0;
		double height = quickModelSettings_0.ColumnHeightMm / 1000.0;
		double width2 = quickModelSettings_0.BeamWidthMm / 1000.0;
		double height2 = quickModelSettings_0.BeamHeightMm / 1000.0;
		double thickness = quickModelSettings_0.SlabThicknessMm / 1000.0;
		double e = OX5N1wcFrRY(quickModelSettings_0.ConcreteGrade);
		int num14 = 0;
		for (int num15 = 0; num15 < num; num15++)
		{
			for (int num16 = 0; num16 < count2; num16++)
			{
				for (int num17 = 0; num17 < count; num17++)
				{
					HtNode htNode2 = array[num15, num16, num17];
					HtNode htNode3 = array[num15 + 1, num16, num17];
					yju4XAN5B8vaWQyoLta7_0.Columns.Add(new HtColumn
					{
						Id = num14++,
						Name = "C_" + list7[num17] + "_" + list8[num16],
						NBot = htNode2,
						NTop = htNode3,
						Story = num15 + 1,
						GridI = num17,
						GridJ = num16,
						Width = width,
						Height = height,
						L = htNode3.Z - htNode2.Z,
						E = e
					});
				}
			}
		}
		for (int num18 = 1; num18 <= num; num18++)
		{
			for (int num19 = 0; num19 < count2; num19++)
			{
				string text = list8[num19];
				for (int num20 = 0; num20 < count - 1; num20++)
				{
					HtNode htNode4 = array[num18, num19, num20];
					HtNode htNode5 = array[num18, num19, num20 + 1];
					yju4XAN5B8vaWQyoLta7_0.Beams.Add(new HtBeam
					{
						Id = num14++,
						Name = "B_X_" + text + "_" + list7[num20],
						N1 = htNode4,
						N2 = htNode5,
						Story = num18,
						Dir = "X",
						AxisName = text,
						SpanIdx = num20,
						L = htNode5.X - htNode4.X,
						Width = width2,
						Height = height2,
						E = e,
						QWall = quickModelSettings_0.WallLoadOnBeams
					});
				}
			}
			for (int num21 = 0; num21 < count; num21++)
			{
				string text2 = list7[num21];
				for (int num22 = 0; num22 < count2 - 1; num22++)
				{
					HtNode htNode6 = array[num18, num22, num21];
					HtNode htNode7 = array[num18, num22 + 1, num21];
					yju4XAN5B8vaWQyoLta7_0.Beams.Add(new HtBeam
					{
						Id = num14++,
						Name = "B_Y_" + text2 + "_" + list8[num22],
						N1 = htNode6,
						N2 = htNode7,
						Story = num18,
						Dir = "Y",
						AxisName = text2,
						AxisIdx = num21,
						SpanIdx = num22,
						L = htNode7.Y - htNode6.Y,
						Width = width2,
						Height = height2,
						E = e,
						QWall = quickModelSettings_0.WallLoadOnBeams
					});
				}
			}
			int num23 = 0;
			double z2 = ((num18 < list6.Count) ? list6[num18] : 0.0);
			for (int num24 = 0; num24 < count2 - 1; num24++)
			{
				for (int num25 = 0; num25 < count - 1; num25++)
				{
					int num26 = num23++;
					HtSlab htSlab = new HtSlab
					{
						Id = num18 * 100 + num26 + 1,
						Name = $"Slab S{num18}-B{num26 + 1}",
						Story = num18,
						Bay = num26,
						X1 = list4[num25],
						X2 = list4[num25 + 1],
						Y1 = list5[num24],
						Y2 = list5[num24 + 1],
						Thickness = thickness,
						HasOpening = false,
						QDead = quickModelSettings_0.SlabSdl,
						QLive = quickModelSettings_0.SlabLl
					};
					if (!(quickModelSettings_0.SlabSdl <= 0.001))
					{
						htSlab.CaseLoads["SDL"] = quickModelSettings_0.SlabSdl;
					}
					if (!(quickModelSettings_0.SlabLl <= 0.001))
					{
						htSlab.CaseLoads["LIVE"] = quickModelSettings_0.SlabLl;
					}
					htSlab.Boundary = new List<HtVec>
					{
						new HtVec(list4[num25], list5[num24], z2),
						new HtVec(list4[num25 + 1], list5[num24], z2),
						new HtVec(list4[num25 + 1], list5[num24 + 1], z2),
						new HtVec(list4[num25], list5[num24 + 1], z2)
					};
					yju4XAN5B8vaWQyoLta7_0.Slabs.Add(htSlab);
				}
			}
		}
		yju4XAN5B8vaWQyoLta7_0.FemModel = HtFemAnalysisRunner.AwFN5nfovyq(yju4XAN5B8vaWQyoLta7_0);
	}

	public static void wO7N160ogXi(HtFemEngine yju4XAN5B8vaWQyoLta7_0, bool bool_0 = true)
	{
		yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Clear();
		yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
		{
			Id = 1,
			Name = "Dead",
			Nature = "Dead",
			IsSelfWeight = bool_0,
			SelfWeightMultiplier = ((!bool_0) ? 0.0 : 1.0)
		});
		yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
		{
			Id = 2,
			Name = "WALL",
			Nature = "Dead",
			IsSelfWeight = false,
			SelfWeightMultiplier = 0.0
		});
		yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
		{
			Id = 3,
			Name = "SDL",
			Nature = "Dead",
			IsSelfWeight = false,
			SelfWeightMultiplier = 0.0
		});
		yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
		{
			Id = 4,
			Name = "LIVE",
			Nature = "Live",
			IsSelfWeight = false,
			SelfWeightMultiplier = 0.0
		});
		yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
		{
			Id = 5,
			Name = "WINDX",
			Nature = "Wind",
			IsSelfWeight = false,
			SelfWeightMultiplier = 0.0
		});
		yju4XAN5B8vaWQyoLta7_0.RevitLoadCases.Add(new HtRevitLoadCase
		{
			Id = 6,
			Name = "WINDY",
			Nature = "Wind",
			IsSelfWeight = false,
			SelfWeightMultiplier = 0.0
		});
		yju4XAN5B8vaWQyoLta7_0.RevitCombinations.Clear();
		List<HtRevitLoadCombination> list = new List<HtRevitLoadCombination>();
		HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
		{
			Id = 1,
			Name = "UCOMBO1",
			Type = "Combination"
		};
		htRevitLoadCombination.Components["Dead"] = 1.1;
		htRevitLoadCombination.Components["WALL"] = 1.15;
		htRevitLoadCombination.Components["SDL"] = 1.15;
		list.Add(htRevitLoadCombination);
		HtRevitLoadCombination htRevitLoadCombination2 = new HtRevitLoadCombination
		{
			Id = 2,
			Name = "UCOMBO2",
			Type = "Combination"
		};
		htRevitLoadCombination2.Components["Dead"] = 1.1;
		htRevitLoadCombination2.Components["WALL"] = 1.15;
		htRevitLoadCombination2.Components["SDL"] = 1.15;
		htRevitLoadCombination2.Components["LIVE"] = 1.3;
		list.Add(htRevitLoadCombination2);
		HtRevitLoadCombination htRevitLoadCombination3 = new HtRevitLoadCombination
		{
			Id = 3,
			Name = "SCOMBO1",
			Type = "Combination"
		};
		htRevitLoadCombination3.Components["Dead"] = 1.0;
		htRevitLoadCombination3.Components["WALL"] = 1.0;
		htRevitLoadCombination3.Components["SDL"] = 1.0;
		list.Add(htRevitLoadCombination3);
		HtRevitLoadCombination htRevitLoadCombination4 = new HtRevitLoadCombination
		{
			Id = 4,
			Name = "SCOMBO2",
			Type = "Combination"
		};
		htRevitLoadCombination4.Components["Dead"] = 1.0;
		htRevitLoadCombination4.Components["WALL"] = 1.0;
		htRevitLoadCombination4.Components["SDL"] = 1.0;
		htRevitLoadCombination4.Components["LIVE"] = 1.0;
		list.Add(htRevitLoadCombination4);
		HtRevitLoadCombination htRevitLoadCombination5 = new HtRevitLoadCombination
		{
			Id = 5,
			Name = "TTTX_TTTT",
			Type = "Combination"
		};
		htRevitLoadCombination5.Components["Dead"] = 1.0;
		htRevitLoadCombination5.Components["WALL"] = 1.0;
		htRevitLoadCombination5.Components["SDL"] = 1.0;
		htRevitLoadCombination5.Components["LIVE"] = 1.0;
		list.Add(htRevitLoadCombination5);
		HtRevitLoadCombination htRevitLoadCombination6 = new HtRevitLoadCombination
		{
			Id = 6,
			Name = "TTTX_TTDH",
			Type = "Combination"
		};
		htRevitLoadCombination6.Components["Dead"] = 1.0;
		htRevitLoadCombination6.Components["WALL"] = 1.0;
		htRevitLoadCombination6.Components["SDL"] = 1.0;
		htRevitLoadCombination6.Components["LIVE"] = 0.35;
		list.Add(htRevitLoadCombination6);
		HtRevitLoadCombination htRevitLoadCombination7 = new HtRevitLoadCombination
		{
			Id = 7,
			Name = "BAO_ULS",
			Type = "Envelope"
		};
		htRevitLoadCombination7.Components["UCOMBO1"] = 1.0;
		htRevitLoadCombination7.Components["UCOMBO2"] = 1.0;
		list.Add(htRevitLoadCombination7);
		HtRevitLoadCombination htRevitLoadCombination8 = new HtRevitLoadCombination
		{
			Id = 8,
			Name = "BAO_SLS",
			Type = "Envelope"
		};
		htRevitLoadCombination8.Components["TTTX_TTTT"] = 1.0;
		htRevitLoadCombination8.Components["TTTX_TTDH"] = 1.0;
		list.Add(htRevitLoadCombination8);
		yju4XAN5B8vaWQyoLta7_0.RevitCombinations.AddRange(list);
	}

	public static FemSolverModel vGHN1rJQxOQ(HtFemEngine yju4XAN5B8vaWQyoLta7_0, object object_1)
	{
		return HtFemAnalysisRunner.AwFN5nfovyq(yju4XAN5B8vaWQyoLta7_0);
	}

	internal static bool obRZdJ6YrsU68F4vvtnm()
	{
		return RW1gUF6Y6Ga35O61UDCk == null;
	}
}

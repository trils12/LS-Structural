using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CSiAPIv1;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.UI;

public class EtabsDisplacementDataProvider : IDisplacementDataProvider
{
	private readonly cSapModel M5Aj9IKaA7f;

	internal static object gs2VBu6XdyWCnfpLouUT;

	public EtabsDisplacementDataProvider(cSapModel cSapModel_1)
	{
		M5Aj9IKaA7f = cSapModel_1;
	}

	public List<StoryInfo> KV4hh1m67Qc()
	{
		double BaseElevation = 0.0;
		int NumberStories = 0;
		string[] StoryNames = null;
		double[] StoryElevations = null;
		double[] StoryHeights = null;
		bool[] IsMasterStory = null;
		string[] SimilarToStory = null;
		bool[] SpliceAbove = null;
		double[] SpliceHeight = null;
		int[] color = null;
		if (M5Aj9IKaA7f.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0)
		{
			List<StoryInfo> list = new List<StoryInfo>(NumberStories + 1);
			list.Add(new StoryInfo
			{
				Name = "Base",
				Height = 0.0,
				Elevation = BaseElevation,
				Index = -1
			});
			for (int i = 0; i < NumberStories; i++)
			{
				list.Add(new StoryInfo
				{
					Name = StoryNames[i],
					Height = StoryHeights[i],
					Elevation = StoryElevations[i],
					Index = i
				});
			}
			list.Reverse();
			return list;
		}
		return new List<StoryInfo>();
	}

	public List<StoryDriftData> bpIhh7POeHM(IEnumerable<string> ienumerable_0)
	{
		List<StoryDriftData> list = new List<StoryDriftData>();
		if (ienumerable_0.Any())
		{
			foreach (string item in ienumerable_0)
			{
				N7Lj9f7g318(item);
				int NumberResults = 0;
				string[] Story = null;
				string[] LoadCase = null;
				string[] StepType = null;
				double[] StepNum = null;
				string[] Direction = null;
				double[] Drift = null;
				string[] Label = null;
				double[] X = null;
				double[] Y = null;
				double[] Z = null;
				if (M5Aj9IKaA7f.Results.StoryDrifts(ref NumberResults, ref Story, ref LoadCase, ref StepType, ref StepNum, ref Direction, ref Drift, ref Label, ref X, ref Y, ref Z) == 0 && NumberResults != 0)
				{
					for (int i = 0; i < NumberResults; i++)
					{
						list.Add(new StoryDriftData
						{
							Story = Story[i],
							LoadCase = LoadCase[i],
							Direction = Direction[i],
							Drift = Drift[i],
							Z = Z[i]
						});
					}
				}
			}
			return list;
		}
		return list;
	}

	public List<StoryDisplacementData> vPuhhODKeNp(IEnumerable<string> ienumerable_0)
	{
		List<StoryDisplacementData> list = new List<StoryDisplacementData>();
		if (ienumerable_0 == null || !ienumerable_0.Any())
		{
			return list;
		}
		try
		{
			List<string> n7KBl5lRuH6 = Mu5hhqRRbs0();
			List<string> GBFBluBmv4G = u31hhgHiups();
			string[] LoadCombinationList = ienumerable_0.Where((string c) => n7KBl5lRuH6.Contains(c)).ToArray();
			string[] LoadCaseList = ienumerable_0.Where((string c) => GBFBluBmv4G.Contains(c)).ToArray();
			if (LoadCombinationList.Length == 0)
			{
				LoadCombinationList = new string[1] { "" };
			}
			if (LoadCaseList.Length == 0)
			{
				LoadCaseList = new string[1] { "" };
			}
			M5Aj9IKaA7f.DatabaseTables.SetLoadCombinationsSelectedForDisplay(ref LoadCombinationList);
			M5Aj9IKaA7f.DatabaseTables.SetLoadCasesSelectedForDisplay(ref LoadCaseList);
			string[] FieldKeyList = new string[0];
			string groupName = "";
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			if (M5Aj9IKaA7f.DatabaseTables.GetTableForDisplayArray("Story Max Over Avg Displacements", ref FieldKeyList, groupName, ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords == 0 || TableData == null || FieldsKeysIncluded == null)
			{
				return list;
			}
			int num = FieldsKeysIncluded.Length;
			int num2 = F5Ij909xWwX(FieldsKeysIncluded, "Story");
			int num3 = F5Ij909xWwX(FieldsKeysIncluded, "OutputCase", "Case", "Output Case");
			int num4 = F5Ij909xWwX(FieldsKeysIncluded, "Direction", "Dir");
			int num5 = F5Ij909xWwX(FieldsKeysIncluded, "Maximum", "Max", "MaxDisp");
			int num6 = F5Ij909xWwX(FieldsKeysIncluded, "Average", "Avg", "AvgDisp");
			if (num2 < 0 || num5 < 0 || num4 < 0)
			{
				return list;
			}
			for (int num7 = 0; num7 < NumberRecords; num7++)
			{
				try
				{
					int num8 = num7 * num;
					string loadCase = ((num3 < 0) ? "" : TableData[num8 + num3]);
					list.Add(new StoryDisplacementData
					{
						Story = TableData[num8 + num2],
						LoadCase = loadCase,
						Direction = TableData[num8 + num4],
						MaxDisp = OU0j92Kw59J(TableData, num8, num5),
						AvgDisp = ((num6 < 0) ? 0.0 : OU0j92Kw59J(TableData, num8, num6))
					});
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static int F5Ij909xWwX(object object_1, params string[] possibleNames)
	{
		for (int i = 0; i < ((Array)object_1).Length; i++)
		{
			foreach (string b in possibleNames)
			{
				if (string.Equals((string?)((object[])object_1)[i], b, StringComparison.OrdinalIgnoreCase))
				{
					return i;
				}
			}
		}
		return -1;
	}

	private static double OU0j92Kw59J(object object_1, int int_0, int int_1)
	{
		string text = (string)((object[])object_1)[int_0 + int_1];
		if (string.IsNullOrEmpty(text))
		{
			return 0.0;
		}
		if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		double.TryParse(text, out result);
		return result;
	}

	public List<string> Mu5hhqRRbs0()
	{
		int NumberNames = 0;
		string[] MyName = null;
		M5Aj9IKaA7f.RespCombo.GetNameList(ref NumberNames, ref MyName);
		object obj;
		if (MyName != null)
		{
			obj = MyName.ToList();
			if (obj != null)
			{
				goto IL_002e;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<string>();
		goto IL_002e;
		IL_002e:
		return (List<string>)obj;
	}

	public List<string> u31hhgHiups()
	{
		int NumberNames = 0;
		string[] MyName = null;
		M5Aj9IKaA7f.LoadCases.GetNameList(ref NumberNames, ref MyName);
		object obj;
		if (MyName != null)
		{
			obj = MyName.ToList();
			if (obj != null)
			{
				goto IL_002f;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<string>();
		goto IL_002f;
		IL_002f:
		return (List<string>)obj;
	}

	private void N7Lj9f7g318(string string_0)
	{
		M5Aj9IKaA7f.Results.Setup.DeselectAllCasesAndCombosForOutput();
		if (M5Aj9IKaA7f.Results.Setup.SetComboSelectedForOutput(string_0) != 0)
		{
			M5Aj9IKaA7f.Results.Setup.SetCaseSelectedForOutput(string_0);
		}
	}

	internal static bool ojL2ny6XpqpFOg3Wl0HW()
	{
		return gs2VBu6XdyWCnfpLouUT == null;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.UI;

public class RobotDisplacementDataProvider : IDisplacementDataProvider
{
	private class Ox7WSKBl0iTubnMmIgME
	{
		[CompilerGenerated]
		private int sGEBl27T20M;

		[CompilerGenerated]
		private string oHBBlfkSLDh;

		[CompilerGenerated]
		private double DgUBlI5FVEZ;

		[CompilerGenerated]
		private int NO3BlyGtemw;

		[CompilerGenerated]
		private int tdJBlSZfTmc;

		private static object AX5LpZITtctEcGPI54b5;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return sGEBl27T20M;
			}
			[CompilerGenerated]
			set
			{
				sGEBl27T20M = value;
			}
		}

		public string Story
		{
			[CompilerGenerated]
			get
			{
				return oHBBlfkSLDh;
			}
			[CompilerGenerated]
			set
			{
				oHBBlfkSLDh = value;
			}
		}

		public double Length
		{
			[CompilerGenerated]
			get
			{
				return DgUBlI5FVEZ;
			}
			[CompilerGenerated]
			set
			{
				DgUBlI5FVEZ = value;
			}
		}

		public int StartNode
		{
			[CompilerGenerated]
			get
			{
				return NO3BlyGtemw;
			}
			[CompilerGenerated]
			set
			{
				NO3BlyGtemw = value;
			}
		}

		public int EndNode
		{
			[CompilerGenerated]
			get
			{
				return tdJBlSZfTmc;
			}
			[CompilerGenerated]
			set
			{
				tdJBlSZfTmc = value;
			}
		}

		internal static bool i1VB8oITzSiKNSOVF6vw()
		{
			return AX5LpZITtctEcGPI54b5 == null;
		}
	}

	private readonly RobotApplicationConnector EnDj93bsmIj;

	internal static object f5Ovrx6XavUG5egJdQSE;

	public RobotDisplacementDataProvider(RobotApplicationConnector robotApplicationConnector_1)
	{
		EnDj93bsmIj = robotApplicationConnector_1;
	}

	public List<string> Mu5hhqRRbs0()
	{
		List<string> list = new List<string>();
		if (EnDj93bsmIj.IsConnected)
		{
			try
			{
				object object_ = EnDj93bsmIj.JqKmsn4Fmp7(EnDj93bsmIj.RobotApplication, "Project");
				object object_2 = EnDj93bsmIj.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = EnDj93bsmIj.JqKmsn4Fmp7(object_2, "Cases");
				object object_4 = EnDj93bsmIj.m11msHmsXiX(object_3, "GetAll", null);
				int num = (int)EnDj93bsmIj.JqKmsn4Fmp7(object_4, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_5 = EnDj93bsmIj.m11msHmsXiX(object_4, "Get", new object[1] { i });
					int value = (int)EnDj93bsmIj.JqKmsn4Fmp7(object_5, "Number");
					string value2 = (string)EnDj93bsmIj.JqKmsn4Fmp7(object_5, "Name");
					list.Add($"{value} - {value2}");
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<string> u31hhgHiups()
	{
		return Mu5hhqRRbs0();
	}

	public List<StoryInfo> KV4hh1m67Qc()
	{
		List<StoryInfo> list = new List<StoryInfo>();
		if (EnDj93bsmIj.IsConnected)
		{
			try
			{
				object object_ = EnDj93bsmIj.JqKmsn4Fmp7(EnDj93bsmIj.RobotApplication, "Project");
				object object_2 = EnDj93bsmIj.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = EnDj93bsmIj.JqKmsn4Fmp7(object_2, "Storeys");
				int num = (int)EnDj93bsmIj.JqKmsn4Fmp7(object_3, "Count");
				double num2 = double.MaxValue;
				bool flag = false;
				for (int i = 1; i <= num; i++)
				{
					object object_4 = EnDj93bsmIj.m11msHmsXiX(object_3, "Get", new object[1] { i });
					string name = (string)EnDj93bsmIj.JqKmsn4Fmp7(object_4, "Name");
					double num3 = (double)EnDj93bsmIj.JqKmsn4Fmp7(object_4, "Level");
					double num4 = (double)EnDj93bsmIj.JqKmsn4Fmp7(object_4, "Height");
					if (!flag || num3 < num2)
					{
						num2 = num3;
						flag = true;
					}
					list.Add(new StoryInfo
					{
						Name = name,
						Height = num4,
						Elevation = num3 + num4,
						Index = i
					});
				}
				if (flag)
				{
					list.Insert(0, new StoryInfo
					{
						Name = "Base",
						Height = 0.0,
						Elevation = num2,
						Index = -1
					});
				}
				list.Reverse();
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	private List<Ox7WSKBl0iTubnMmIgME> nFjj9clQrcV()
	{
		List<Ox7WSKBl0iTubnMmIgME> list = new List<Ox7WSKBl0iTubnMmIgME>();
		object object_ = EnDj93bsmIj.JqKmsn4Fmp7(EnDj93bsmIj.RobotApplication, "Project");
		object object_2 = EnDj93bsmIj.JqKmsn4Fmp7(object_, "Structure");
		object object_3 = EnDj93bsmIj.JqKmsn4Fmp7(object_2, "Bars");
		object object_4 = EnDj93bsmIj.m11msHmsXiX(object_3, "GetAll", null);
		object object_5 = EnDj93bsmIj.JqKmsn4Fmp7(object_2, "Nodes");
		object object_6 = EnDj93bsmIj.JqKmsn4Fmp7(object_2, "Storeys");
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		int num = (int)EnDj93bsmIj.JqKmsn4Fmp7(object_6, "Count");
		try
		{
			for (int i = 1; i <= num; i++)
			{
				object object_7 = EnDj93bsmIj.m11msHmsXiX(object_6, "Get", new object[1] { i });
				string key = (string)EnDj93bsmIj.JqKmsn4Fmp7(object_7, "Name");
				double num2 = (double)EnDj93bsmIj.JqKmsn4Fmp7(object_7, "Level");
				double num3 = (double)EnDj93bsmIj.JqKmsn4Fmp7(object_7, "Height");
				dictionary[key] = num2 + num3;
			}
		}
		catch
		{
		}
		int num4 = (int)EnDj93bsmIj.JqKmsn4Fmp7(object_4, "Count");
		for (int j = 1; j <= num4; j++)
		{
			object object_8 = EnDj93bsmIj.m11msHmsXiX(object_4, "Get", new object[1] { j });
			int id = (int)EnDj93bsmIj.JqKmsn4Fmp7(object_8, "Number");
			double length = (double)EnDj93bsmIj.JqKmsn4Fmp7(object_8, "Length");
			int num5 = (int)EnDj93bsmIj.JqKmsn4Fmp7(object_8, "StartNode");
			int num6 = (int)EnDj93bsmIj.JqKmsn4Fmp7(object_8, "EndNode");
			object obj2 = EnDj93bsmIj.m11msHmsXiX(object_5, "Get", new object[1] { num5 });
			object obj3 = EnDj93bsmIj.m11msHmsXiX(object_5, "Get", new object[1] { num6 });
			if (obj2 == null || obj3 == null)
			{
				continue;
			}
			double num7 = (double)EnDj93bsmIj.JqKmsn4Fmp7(obj2, "Z");
			double num8 = (double)EnDj93bsmIj.JqKmsn4Fmp7(obj3, "Z");
			double num9 = (double)EnDj93bsmIj.JqKmsn4Fmp7(obj2, "X");
			double num10 = (double)EnDj93bsmIj.JqKmsn4Fmp7(obj2, "Y");
			double num11 = (double)EnDj93bsmIj.JqKmsn4Fmp7(obj3, "X");
			double num12 = (double)EnDj93bsmIj.JqKmsn4Fmp7(obj3, "Y");
			if (!(Math.Abs(num9 - num11) < 0.01) || !(Math.Abs(num10 - num12) < 0.01) || !(Math.Abs(num7 - num8) > 0.1))
			{
				continue;
			}
			string text = "NA";
			double num13 = double.MaxValue;
			double num14 = Math.Max(num7, num8);
			foreach (KeyValuePair<string, double> item in dictionary)
			{
				double num15 = Math.Abs(item.Value - num14);
				if (num15 < num13)
				{
					num13 = num15;
					text = item.Key;
				}
			}
			if (text != "NA")
			{
				list.Add(new Ox7WSKBl0iTubnMmIgME
				{
					Id = id,
					Story = text,
					Length = length,
					StartNode = ((num7 >= num8) ? num6 : num5),
					EndNode = ((num7 >= num8) ? num5 : num6)
				});
			}
		}
		return list;
	}

	public List<StoryDriftData> bpIhh7POeHM(IEnumerable<string> ienumerable_0)
	{
		List<StoryDriftData> list = new List<StoryDriftData>();
		if (!EnDj93bsmIj.IsConnected || ienumerable_0 == null || !ienumerable_0.Any())
		{
			return list;
		}
		List<Ox7WSKBl0iTubnMmIgME> list2 = nFjj9clQrcV();
		if (list2.Count != 0)
		{
			object object_ = EnDj93bsmIj.JqKmsn4Fmp7(EnDj93bsmIj.RobotApplication, "Project");
			object object_2 = EnDj93bsmIj.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = EnDj93bsmIj.JqKmsn4Fmp7(object_2, "Results");
			object object_4 = EnDj93bsmIj.JqKmsn4Fmp7(object_3, "Nodes");
			object object_5 = EnDj93bsmIj.JqKmsn4Fmp7(object_4, "Displacements");
			IEnumerable<IGrouping<string, Ox7WSKBl0iTubnMmIgME>> enumerable = from c in list2
				group c by c.Story;
			{
				foreach (string item in ienumerable_0)
				{
					int num = oefj9TaL91q(item);
					if (num <= 0)
					{
						continue;
					}
					foreach (IGrouping<string, Ox7WSKBl0iTubnMmIgME> item2 in enumerable)
					{
						double num2 = 0.0;
						double num3 = 0.0;
						foreach (Ox7WSKBl0iTubnMmIgME item3 in item2)
						{
							try
							{
								object object_6 = EnDj93bsmIj.m11msHmsXiX(object_5, "Value", new object[2] { item3.EndNode, num });
								object object_7 = EnDj93bsmIj.m11msHmsXiX(object_5, "Value", new object[2] { item3.StartNode, num });
								double num4 = (double)EnDj93bsmIj.JqKmsn4Fmp7(object_6, "UX");
								double num5 = (double)EnDj93bsmIj.JqKmsn4Fmp7(object_6, "UY");
								double num6 = (double)EnDj93bsmIj.JqKmsn4Fmp7(object_7, "UX");
								double num7 = (double)EnDj93bsmIj.JqKmsn4Fmp7(object_7, "UY");
								double num8 = Math.Abs(num4 - num6) / item3.Length;
								double num9 = Math.Abs(num5 - num7) / item3.Length;
								if (!(num8 <= num2))
								{
									num2 = num8;
								}
								if (num9 > num3)
								{
									num3 = num9;
								}
							}
							catch
							{
							}
						}
						list.Add(new StoryDriftData
						{
							Story = item2.Key,
							LoadCase = item,
							Direction = "X",
							Drift = num2,
							Z = 0.0
						});
						list.Add(new StoryDriftData
						{
							Story = item2.Key,
							LoadCase = item,
							Direction = "Y",
							Drift = num3,
							Z = 0.0
						});
					}
				}
				return list;
			}
		}
		return list;
	}

	public List<StoryDisplacementData> vPuhhODKeNp(IEnumerable<string> ienumerable_0)
	{
		List<StoryDisplacementData> list = new List<StoryDisplacementData>();
		if (!EnDj93bsmIj.IsConnected || ienumerable_0 == null || !ienumerable_0.Any())
		{
			return list;
		}
		List<Ox7WSKBl0iTubnMmIgME> list2 = nFjj9clQrcV();
		if (list2.Count != 0)
		{
			object object_ = EnDj93bsmIj.JqKmsn4Fmp7(EnDj93bsmIj.RobotApplication, "Project");
			object object_2 = EnDj93bsmIj.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = EnDj93bsmIj.JqKmsn4Fmp7(object_2, "Results");
			object object_4 = EnDj93bsmIj.JqKmsn4Fmp7(object_3, "Nodes");
			object object_5 = EnDj93bsmIj.JqKmsn4Fmp7(object_4, "Displacements");
			IEnumerable<IGrouping<string, Ox7WSKBl0iTubnMmIgME>> enumerable = from c in list2
				group c by c.Story;
			{
				foreach (string item in ienumerable_0)
				{
					int num = oefj9TaL91q(item);
					if (num <= 0)
					{
						continue;
					}
					foreach (IGrouping<string, Ox7WSKBl0iTubnMmIgME> item2 in enumerable)
					{
						double num2 = 0.0;
						double num3 = 0.0;
						foreach (Ox7WSKBl0iTubnMmIgME item3 in item2)
						{
							try
							{
								object object_6 = EnDj93bsmIj.m11msHmsXiX(object_5, "Value", new object[2] { item3.EndNode, num });
								double num4 = Math.Abs((double)EnDj93bsmIj.JqKmsn4Fmp7(object_6, "UX"));
								double num5 = Math.Abs((double)EnDj93bsmIj.JqKmsn4Fmp7(object_6, "UY"));
								if (!(num4 <= num2))
								{
									num2 = num4;
								}
								if (num5 > num3)
								{
									num3 = num5;
								}
							}
							catch
							{
							}
						}
						list.Add(new StoryDisplacementData
						{
							Story = item2.Key,
							LoadCase = item,
							Direction = "X",
							MaxDisp = num2,
							AvgDisp = num2
						});
						list.Add(new StoryDisplacementData
						{
							Story = item2.Key,
							LoadCase = item,
							Direction = "Y",
							MaxDisp = num3,
							AvgDisp = num3
						});
					}
				}
				return list;
			}
		}
		return list;
	}

	private int oefj9TaL91q(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return -1;
		}
		string[] array = string_0.Split('-');
		if (array.Length != 0 && int.TryParse(array[0].Trim(), out var result))
		{
			return result;
		}
		return -1;
	}

	internal static bool hHw0sm6XKcDNGfHyqWum()
	{
		return f5Ovrx6XavUG5egJdQSE == null;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

internal class EtabsAnalysisConnector : IAnalysisConnector
{
	private object mUoNZQfaGPE;

	private cSapModel ykTNZ6ABn9g;

	private Dictionary<string, (double, double)> uSZNZrtyByy;

	internal static object DadFbO6Em2GmYE0LtDQl;

	public bool IsConnected => ykTNZ6ABn9g != null;

	public EtabsAnalysisConnector()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		tDhNZTlElcl(out Unsafe.As<object, cOAPI>(ref mUoNZQfaGPE), out ykTNZ6ABn9g);
	}

	private static void tDhNZTlElcl(out cOAPI cOAPI_0, out cSapModel cSapModel_1)
	{
		try
		{
			object obj = null;
			try
			{
				obj = GetActiveObject("CSI.ETABS.API.ETABSObject");
			}
			catch
			{
				try
				{
					obj = ((cHelper)new Helper()).GetObject("CSI.ETABS.API.ETABSObject");
				}
				catch
				{
				}
			}
			if (obj == null)
			{
				throw new InvalidOperationException("Khong lay duoc doi tuong CSI.ETABS.API.ETABSObject.");
			}
			cOAPI_0 = (cOAPI)obj;
			cSapModel_1 = cOAPI_0.SapModel;
		}
		catch (Exception ex)
		{
			throw new Exception("Khong the ket noi den ETABS. Hay chac chan rang ETABS dang chay.\n" + ex.Message);
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void MnNNZ3CcfgE([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	public static object GetActiveObject(string progId)
	{
		MnNNZ3CcfgE(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public string CrthhRp9b5u()
	{
		if (!IsConnected)
		{
			return "";
		}
		try
		{
			string modelFilename = ykTNZ6ABn9g.GetModelFilename();
			if (!string.IsNullOrEmpty(modelFilename))
			{
				return Path.GetFileName(modelFilename);
			}
		}
		catch
		{
		}
		return "Unknown";
	}

	public List<WindStoryItem> TOyhhJZZlB8()
	{
		List<WindStoryItem> list = new List<WindStoryItem>();
		if (IsConnected)
		{
			uSZNZrtyByy = null;
			try
			{
				ykTNZ6ABn9g.SetPresentUnits(eUnits.kN_m_C);
			}
			catch
			{
			}
			try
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
				if (ykTNZ6ABn9g.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null && NumberStories > 0)
				{
					for (int i = 0; i < NumberStories; i++)
					{
						if (!string.Equals(StoryNames[i], "Base", StringComparison.OrdinalIgnoreCase))
						{
							list.Add(new WindStoryItem
							{
								StoryName = StoryNames[i],
								Elevation = Math.Round(StoryElevations[i], 3),
								StoryHeight = Math.Round(StoryHeights[i], 3),
								Bx = 0.0,
								By = 0.0
							});
						}
					}
				}
			}
			catch
			{
			}
			if (list.Count == 0)
			{
				try
				{
					int NumberNames = 0;
					string[] MyName = null;
					if (ykTNZ6ABn9g.Story.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null && NumberNames > 0)
					{
						for (int j = 0; j < NumberNames; j++)
						{
							string text = MyName[j];
							if (!string.Equals(text, "Base", StringComparison.OrdinalIgnoreCase))
							{
								double Elevation = 0.0;
								double Height = 0.0;
								ykTNZ6ABn9g.Story.GetElevation(text, ref Elevation);
								ykTNZ6ABn9g.Story.GetHeight(text, ref Height);
								list.Add(new WindStoryItem
								{
									StoryName = text,
									Elevation = Math.Round(Elevation, 3),
									StoryHeight = Math.Round(Height, 3),
									Bx = 0.0,
									By = 0.0
								});
							}
						}
					}
				}
				catch
				{
				}
			}
			if (list.Count == 0)
			{
				try
				{
					list = XOtNZZdnFij();
				}
				catch
				{
				}
			}
			list.Sort((WindStoryItem a, WindStoryItem b) => a.Elevation.CompareTo(b.Elevation));
			return list;
		}
		return list;
	}

	private List<WindStoryItem> XOtNZZdnFij()
	{
		List<WindStoryItem> list = new List<WindStoryItem>();
		try
		{
			string[] FieldKeyList = new string[0];
			string groupName = "";
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			string[] array = new string[2] { "Story Data", "Story Definitions" };
			foreach (string tableKey in array)
			{
				if (ykTNZ6ABn9g.DatabaseTables.GetTableForDisplayArray(tableKey, ref FieldKeyList, groupName, ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords <= 0 || TableData == null || FieldsKeysIncluded == null)
				{
					continue;
				}
				int num = FieldsKeysIncluded.Length;
				int num2 = OH0NZvViK1O(FieldsKeysIncluded, "Story", "StoryName", "Name");
				int num3 = OH0NZvViK1O(FieldsKeysIncluded, "Elevation", "Elev");
				int num4 = OH0NZvViK1O(FieldsKeysIncluded, "Height", "StoryHeight");
				if (num2 < 0 || num3 < 0)
				{
					continue;
				}
				for (int j = 0; j < NumberRecords; j++)
				{
					int num5 = j * num;
					string text = TableData[num5 + num2]?.Trim();
					if (!string.IsNullOrEmpty(text) && !string.Equals(text, "Base", StringComparison.OrdinalIgnoreCase))
					{
						double value = JWYNZBHGkgh(TableData, num5, num3);
						double value2 = ((num4 < 0) ? 0.0 : JWYNZBHGkgh(TableData, num5, num4));
						list.Add(new WindStoryItem
						{
							StoryName = text,
							Elevation = Math.Round(value, 3),
							StoryHeight = Math.Round(value2, 3),
							Bx = 0.0,
							By = 0.0
						});
					}
				}
				if (list.Count > 0)
				{
					break;
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public List<ModalModeItem> ELrhhbZ2d4B()
	{
		List<ModalModeItem> list = new List<ModalModeItem>();
		if (IsConnected)
		{
			try
			{
				ykTNZ6ABn9g.SetPresentUnits(eUnits.kN_m_C);
				list = tLANZPv6CWF();
				if (list.Count == 0)
				{
					list = sTZNZREWTE7();
				}
				if (list.Count == 0)
				{
					list = rmINZJJ3XWV();
				}
				if (list.Count > 0)
				{
					ModalModeItem modalModeItem2 = list.OrderByDescending((ModalModeItem m) => m.MassRatioX).First();
					if (!(modalModeItem2.MassRatioX <= 0.0))
					{
						modalModeItem2.IsSelectedX = true;
					}
					ModalModeItem modalModeItem3 = list.OrderByDescending((ModalModeItem m) => m.MassRatioY).First();
					if (modalModeItem3.MassRatioY > 0.0)
					{
						modalModeItem3.IsSelectedY = true;
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	private List<ModalModeItem> tLANZPv6CWF()
	{
		List<ModalModeItem> list = new List<ModalModeItem>();
		try
		{
			string[] FieldKeyList = new string[0];
			string groupName = "";
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			if (ykTNZ6ABn9g.DatabaseTables.GetTableForDisplayArray("Modal Participating Mass Ratios", ref FieldKeyList, groupName, ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords == 0 || TableData == null || FieldsKeysIncluded == null)
			{
				return list;
			}
			int num = FieldsKeysIncluded.Length;
			OH0NZvViK1O(FieldsKeysIncluded, "Case", "OutputCase", "Output Case");
			int num2 = OH0NZvViK1O(FieldsKeysIncluded, "StepNum", "Step Num", "Step Number", "Mode");
			int num3 = OH0NZvViK1O(FieldsKeysIncluded, "Period", "T");
			int num4 = OH0NZvViK1O(FieldsKeysIncluded, "UX", "Mass UX", "MassUX");
			int num5 = OH0NZvViK1O(FieldsKeysIncluded, "UY", "Mass UY", "MassUY");
			if (num3 < 0)
			{
				return list;
			}
			for (int i = 0; i < NumberRecords; i++)
			{
				try
				{
					int int_ = i * num;
					double num6 = JWYNZBHGkgh(TableData, int_, num3);
					if (!(num6 > 0.0))
					{
						continue;
					}
					int modeId = i + 1;
					if (num2 >= 0)
					{
						double num7 = JWYNZBHGkgh(TableData, int_, num2);
						if (num7 > 0.0)
						{
							modeId = (int)Math.Round(num7);
						}
					}
					double num8 = 0.0;
					double num9 = 0.0;
					if (num4 >= 0)
					{
						num8 = JWYNZBHGkgh(TableData, int_, num4);
					}
					if (num5 >= 0)
					{
						num9 = JWYNZBHGkgh(TableData, int_, num5);
					}
					bool flag = !(num8 <= 1.0) || num9 > 1.0;
					list.Add(new ModalModeItem
					{
						ModeId = modeId,
						Period = Math.Round(num6, 4),
						Frequency = Math.Round(1.0 / num6, 4),
						MassRatioX = ((!flag) ? Math.Round(num8 * 100.0, 2) : Math.Round(num8, 2)),
						MassRatioY = ((!flag) ? Math.Round(num9 * 100.0, 2) : Math.Round(num9, 2)),
						IsSelectedX = false,
						IsSelectedY = false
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

	private List<ModalModeItem> sTZNZREWTE7()
	{
		List<ModalModeItem> list = new List<ModalModeItem>();
		try
		{
			string[] FieldKeyList = new string[0];
			string groupName = "";
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			if (ykTNZ6ABn9g.DatabaseTables.GetTableForDisplayArray("Modal Periods And Frequencies", ref FieldKeyList, groupName, ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords == 0 || TableData == null || FieldsKeysIncluded == null)
			{
				return list;
			}
			int num = FieldsKeysIncluded.Length;
			int num2 = OH0NZvViK1O(FieldsKeysIncluded, "StepNum", "Step Num", "Mode");
			int num3 = OH0NZvViK1O(FieldsKeysIncluded, "Period", "T");
			int num4 = OH0NZvViK1O(FieldsKeysIncluded, "Frequency", "CyclicFreq", "Cyclic Freq");
			if (num3 < 0)
			{
				return list;
			}
			for (int i = 0; i < NumberRecords; i++)
			{
				try
				{
					int int_ = i * num;
					double num5 = JWYNZBHGkgh(TableData, int_, num3);
					if (!(num5 > 0.0))
					{
						continue;
					}
					int modeId = i + 1;
					if (num2 >= 0)
					{
						double num6 = JWYNZBHGkgh(TableData, int_, num2);
						if (num6 > 0.0)
						{
							modeId = (int)Math.Round(num6);
						}
					}
					double value = ((num5 <= 0.0) ? 0.0 : (1.0 / num5));
					if (num4 >= 0)
					{
						double num7 = JWYNZBHGkgh(TableData, int_, num4);
						if (num7 > 0.0)
						{
							value = num7;
						}
					}
					list.Add(new ModalModeItem
					{
						ModeId = modeId,
						Period = Math.Round(num5, 4),
						Frequency = Math.Round(value, 4),
						MassRatioX = 0.0,
						MassRatioY = 0.0,
						IsSelectedX = false,
						IsSelectedY = false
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

	private List<ModalModeItem> rmINZJJ3XWV()
	{
		List<ModalModeItem> list = new List<ModalModeItem>();
		try
		{
			string text = GYNNZDUi1uV();
			if (string.IsNullOrEmpty(text))
			{
				return list;
			}
			ykTNZ6ABn9g.Results.Setup.DeselectAllCasesAndCombosForOutput();
			ykTNZ6ABn9g.Results.Setup.SetCaseSelectedForOutput(text);
			int NumberResults = 0;
			string[] LoadCase = null;
			string[] StepType = null;
			double[] StepNum = null;
			double[] Period = null;
			double[] UX = null;
			double[] UY = null;
			double[] UZ = null;
			double[] SumUX = null;
			double[] SumUY = null;
			double[] SumUZ = null;
			double[] RX = null;
			double[] RY = null;
			double[] RZ = null;
			double[] SumRX = null;
			double[] SumRY = null;
			double[] SumRZ = null;
			if (ykTNZ6ABn9g.Results.ModalParticipatingMassRatios(ref NumberResults, ref LoadCase, ref StepType, ref StepNum, ref Period, ref UX, ref UY, ref UZ, ref SumUX, ref SumUY, ref SumUZ, ref RX, ref RY, ref RZ, ref SumRX, ref SumRY, ref SumRZ) == 0 && NumberResults > 0)
			{
				for (int i = 0; i < NumberResults; i++)
				{
					list.Add(new ModalModeItem
					{
						ModeId = i + 1,
						Period = Math.Round(Period[i], 4),
						Frequency = ((Period[i] <= 0.0) ? 0.0 : Math.Round(1.0 / Period[i], 4)),
						MassRatioX = Math.Round(UX[i] * 100.0, 2),
						MassRatioY = Math.Round(UY[i] * 100.0, 2),
						IsSelectedX = false,
						IsSelectedY = false
					});
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private string GYNNZDUi1uV()
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (ykTNZ6ABn9g.LoadCases.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null)
			{
				return "Modal";
			}
			string[] array = MyName;
			foreach (string text in array)
			{
				if (string.Equals(text, "Modal", StringComparison.OrdinalIgnoreCase))
				{
					return text;
				}
			}
			array = MyName;
			foreach (string text2 in array)
			{
				if (text2.IndexOf("Modal", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return text2;
				}
			}
		}
		catch
		{
		}
		return "Modal";
	}

	public (double, double) L25hhBy9eu3(string string_0)
	{
		double item = 0.0;
		double item2 = 0.0;
		if (!IsConnected || string.IsNullOrEmpty(string_0))
		{
			return (item, item2);
		}
		try
		{
			if (uSZNZrtyByy == null)
			{
				uSZNZrtyByy = QTfNZbm9gTU();
			}
			if (uSZNZrtyByy != null && uSZNZrtyByy.TryGetValue(string_0, out var value))
			{
				return value;
			}
		}
		catch
		{
		}
		return (item, item2);
	}

	private Dictionary<string, (double, double)> QTfNZbm9gTU()
	{
		Dictionary<string, (double, double)> dictionary = new Dictionary<string, (double, double)>(StringComparer.OrdinalIgnoreCase);
		try
		{
			ykTNZ6ABn9g.SetPresentUnits(eUnits.kN_m_C);
			int NumberNames = 0;
			string[] MyName = null;
			if (ykTNZ6ABn9g.PointObj.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null || NumberNames == 0)
			{
				return dictionary;
			}
			Dictionary<string, (double, double, double, double)> dictionary2 = new Dictionary<string, (double, double, double, double)>(StringComparer.OrdinalIgnoreCase);
			string[] array = MyName;
			foreach (string name in array)
			{
				try
				{
					string Label = "";
					string Story = "";
					ykTNZ6ABn9g.PointObj.GetLabelFromName(name, ref Label, ref Story);
					if (!string.IsNullOrEmpty(Story))
					{
						double X = 0.0;
						double Y = 0.0;
						double Z = 0.0;
						ykTNZ6ABn9g.PointObj.GetCoordCartesian(name, ref X, ref Y, ref Z);
						if (dictionary2.TryGetValue(Story, out var value))
						{
							dictionary2[Story] = (Math.Min(value.Item1, X), Math.Max(value.Item2, X), Math.Min(value.Item3, Y), Math.Max(value.Item4, Y));
						}
						else
						{
							dictionary2[Story] = (X, X, Y, Y);
						}
					}
				}
				catch
				{
				}
			}
			foreach (KeyValuePair<string, (double, double, double, double)> item in dictionary2)
			{
				dictionary[item.Key] = (Math.Round(item.Value.Item2 - item.Value.Item1, 2), Math.Round(item.Value.Item4 - item.Value.Item3, 2));
			}
		}
		catch
		{
		}
		return dictionary;
	}

	private static int OH0NZvViK1O(object object_2, params string[] possibleNames)
	{
		if (object_2 != null && possibleNames != null)
		{
			string[] array = possibleNames;
			int num = 0;
			int num2;
			while (true)
			{
				if (num < array.Length)
				{
					string value = array[num];
					num2 = Array.IndexOf((string[])object_2, value);
					if (num2 >= 0)
					{
						break;
					}
					num++;
					continue;
				}
				for (int i = 0; i < ((Array)object_2).Length; i++)
				{
					array = possibleNames;
					foreach (string b in array)
					{
						if (string.Equals((string?)((object[])object_2)[i], b, StringComparison.OrdinalIgnoreCase))
						{
							return i;
						}
					}
				}
				return -1;
			}
			return num2;
		}
		return -1;
	}

	private static double JWYNZBHGkgh(object object_2, int int_0, int int_1)
	{
		if (int_1 < 0 || int_0 + int_1 >= ((Array)object_2).Length)
		{
			return 0.0;
		}
		string text = (string)((object[])object_2)[int_0 + int_1];
		if (string.IsNullOrEmpty(text))
		{
			return 0.0;
		}
		if (!double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			double.TryParse(text, out result);
			return result;
		}
		return result;
	}

	public bool VtLhhQ1sZwT()
	{
		if (!IsConnected)
		{
			return false;
		}
		try
		{
			return ykTNZ6ABn9g.SetPresentUnits(eUnits.kN_m_C) == 0;
		}
		catch
		{
			return false;
		}
	}

	public List<string> EVINZGM2Efo()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				ykTNZ6ABn9g.LoadPatterns.GetNameList(ref NumberNames, ref MyName);
				if (MyName == null)
				{
					return list;
				}
				for (int i = 0; i < NumberNames; i++)
				{
					eLoadPatternType MyType = (eLoadPatternType)0;
					ykTNZ6ABn9g.LoadPatterns.GetLoadType(MyName[i], ref MyType);
					if (MyType == eLoadPatternType.Wind)
					{
						list.Add(MyName[i]);
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<(string, int)> I1Rhhho3W6F()
	{
		List<(string, int)> list = new List<(string, int)>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				ykTNZ6ABn9g.LoadPatterns.GetNameList(ref NumberNames, ref MyName);
				if (MyName == null)
				{
					return list;
				}
				for (int i = 0; i < NumberNames; i++)
				{
					eLoadPatternType MyType = (eLoadPatternType)0;
					ykTNZ6ABn9g.LoadPatterns.GetLoadType(MyName[i], ref MyType);
					list.Add((MyName[i], (int)MyType));
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<(string, string, double, double)> IN5hhGSLrEm()
	{
		List<(string, string, double, double)> list = new List<(string, string, double, double)>();
		if (IsConnected)
		{
			try
			{
				ykTNZ6ABn9g.SetPresentUnits(eUnits.kN_m_C);
				string[] FieldKeyList = new string[0];
				string groupName = "";
				int TableVersion = 0;
				string[] FieldsKeysIncluded = null;
				int NumberRecords = 0;
				string[] TableData = null;
				string[] array = new string[3] { "Diaphragm Center of Mass", "Centers of Mass and Rigidity", "Diaphragm Centers of Rigidity" };
				foreach (string tableKey in array)
				{
					try
					{
						if (ykTNZ6ABn9g.DatabaseTables.GetTableForDisplayArray(tableKey, ref FieldKeyList, groupName, ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords <= 0 || FieldsKeysIncluded == null)
						{
							continue;
						}
						int num = OH0NZvViK1O(FieldsKeysIncluded, "Story", "Level");
						int num2 = OH0NZvViK1O(FieldsKeysIncluded, "Diaphragm", "Diaph", "DiaphName");
						int num3 = OH0NZvViK1O(FieldsKeysIncluded, "XCCM", "XCM", "X", "XCoord");
						int num4 = OH0NZvViK1O(FieldsKeysIncluded, "YCCM", "YCM", "Y", "YCoord");
						if (num < 0 || num2 < 0 || num3 < 0 || num4 < 0)
						{
							continue;
						}
						int num5 = FieldsKeysIncluded.Length;
						CultureInfo invariantCulture = CultureInfo.InvariantCulture;
						for (int j = 0; j < NumberRecords; j++)
						{
							int num6 = j * num5;
							string ke2GL1jPD5B = TableData[num6 + num] ?? "";
							string text = TableData[num6 + num2] ?? "";
							string s = TableData[num6 + num3] ?? "";
							string s2 = TableData[num6 + num4] ?? "";
							if (!string.IsNullOrEmpty(ke2GL1jPD5B) && double.TryParse(s, NumberStyles.Any, invariantCulture, out var result) && double.TryParse(s2, NumberStyles.Any, invariantCulture, out var result2))
							{
								string item = (string.IsNullOrEmpty(text) ? "D1" : text);
								if (!list.Any(((string, string, double, double) r) => string.Equals(r.Item1, ke2GL1jPD5B, StringComparison.OrdinalIgnoreCase)))
								{
									list.Add((ke2GL1jPD5B, item, Math.Round(result, 3), Math.Round(result2, 3)));
								}
							}
						}
						if (list.Count <= 0)
						{
							continue;
						}
						return list;
					}
					catch
					{
					}
				}
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				array = new string[3] { "Area Assignments - Diaphragms", "Joint Assignments - Diaphragms", "Auto Seismic - User Defined" };
				foreach (string tableKey2 in array)
				{
					try
					{
						if (ykTNZ6ABn9g.DatabaseTables.GetTableForDisplayArray(tableKey2, ref FieldKeyList, groupName, ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords <= 0 || FieldsKeysIncluded == null)
						{
							continue;
						}
						int num7 = OH0NZvViK1O(FieldsKeysIncluded, "Story", "Level");
						int num8 = OH0NZvViK1O(FieldsKeysIncluded, "Diaphragm", "Diaph", "DiaphName");
						if (num7 < 0 || num8 < 0)
						{
							continue;
						}
						int num9 = FieldsKeysIncluded.Length;
						for (int num10 = 0; num10 < NumberRecords; num10++)
						{
							int num11 = num10 * num9;
							string text2 = TableData[num11 + num7] ?? "";
							string value = TableData[num11 + num8] ?? "";
							if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(value) && !dictionary.ContainsKey(text2))
							{
								dictionary[text2] = value;
							}
						}
						if (dictionary.Count <= 0)
						{
							continue;
						}
						break;
					}
					catch
					{
					}
				}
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
				ykTNZ6ABn9g.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
				if (StoryNames != null)
				{
					array = StoryNames;
					foreach (string text3 in array)
					{
						if (!string.Equals(text3, "Base", StringComparison.OrdinalIgnoreCase) && !dictionary.ContainsKey(text3))
						{
							dictionary[text3] = "D1";
						}
					}
				}
				int NumberNames = 0;
				string[] MyName = null;
				ykTNZ6ABn9g.PointObj.GetNameList(ref NumberNames, ref MyName);
				Dictionary<string, List<(double, double)>> dictionary2 = new Dictionary<string, List<(double, double)>>(StringComparer.OrdinalIgnoreCase);
				if (MyName != null && MyName.Length != 0)
				{
					array = MyName;
					foreach (string name in array)
					{
						try
						{
							string Label = "";
							string Story = "";
							ykTNZ6ABn9g.PointObj.GetLabelFromName(name, ref Label, ref Story);
							if (!string.IsNullOrEmpty(Story))
							{
								double X = 0.0;
								double Y = 0.0;
								double Z = 0.0;
								ykTNZ6ABn9g.PointObj.GetCoordCartesian(name, ref X, ref Y, ref Z);
								if (!dictionary2.ContainsKey(Story))
								{
									dictionary2[Story] = new List<(double, double)>();
								}
								dictionary2[Story].Add((X, Y));
							}
						}
						catch
						{
						}
					}
				}
				foreach (KeyValuePair<string, string> item2 in dictionary)
				{
					string key = item2.Key;
					string value2 = item2.Value;
					if (!dictionary2.TryGetValue(key, out var value3) || value3.Count <= 0)
					{
						list.Add((key, value2, 0.0, 0.0));
						continue;
					}
					double num12 = 0.0;
					double num13 = 0.0;
					foreach (var item3 in value3)
					{
						num12 += item3.Item1;
						num13 += item3.Item2;
					}
					list.Add((key, value2, Math.Round(num12 / (double)value3.Count, 3), Math.Round(num13 / (double)value3.Count, 3)));
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public (bool, string) omQhwcMivli(string string_0, List<(string, string, double, double, double, double)> list_0, string string_1, List<(string, string, double, double, double, double)> list_1)
	{
		if (IsConnected)
		{
			bool flag = !string.IsNullOrWhiteSpace(string_0) && list_0 != null && list_0.Count > 0;
			bool flag2 = !string.IsNullOrWhiteSpace(string_1) && list_1 != null && list_1.Count > 0;
			if (flag || flag2)
			{
				try
				{
					try
					{
						if (ykTNZ6ABn9g.GetModelIsLocked() && ykTNZ6ABn9g.SetModelIsLocked(Lockit: false) != 0)
						{
							return (false, "Mo hinh ETABS dang bi khoa (Locked) va khong the tu dong mo khoa. Vui long mo khoa (Analyze > Unlock Model) trong ETABS roi thu lai.");
						}
					}
					catch (Exception ex)
					{
						return (false, "Loi khi kiem tra mo khoa mo hinh ETABS: " + ex.Message);
					}
					ykTNZ6ABn9g.SetPresentUnits(eUnits.kN_m_C);
					string text = ((!flag) ? "" : string_0.Trim());
					string text2 = ((!flag2) ? "" : string_1.Trim());
					int NumberNames = 0;
					string[] MyName = null;
					ykTNZ6ABn9g.LoadPatterns.GetNameList(ref NumberNames, ref MyName);
					HashSet<string> hashSet = new HashSet<string>(MyName ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
					if (flag && !hashSet.Contains(text))
					{
						ykTNZ6ABn9g.LoadPatterns.Add(text, eLoadPatternType.Wind);
						hashSet.Add(text);
					}
					if (flag2 && !hashSet.Contains(text2))
					{
						ykTNZ6ABn9g.LoadPatterns.Add(text2, eLoadPatternType.Wind);
						hashSet.Add(text2);
					}
					int NumberNames2 = 0;
					string[] MyName2 = null;
					try
					{
						ykTNZ6ABn9g.Diaphragm.GetNameList(ref NumberNames2, ref MyName2);
					}
					catch
					{
					}
					HashSet<string> n2iGL7oqwZF = new HashSet<string>(MyName2 ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
					if (!n2iGL7oqwZF.Contains("D1"))
					{
						try
						{
							ykTNZ6ABn9g.Diaphragm.SetDiaphragm("D1", SemiRigid: true);
							n2iGL7oqwZF.Add("D1");
						}
						catch
						{
						}
					}
					if (flag)
					{
						foreach (var item in list_0)
						{
							egpNZwNX8xn(item.Item2);
						}
					}
					if (flag2)
					{
						foreach (var item2 in list_1)
						{
							egpNZwNX8xn(item2.Item2);
						}
					}
					string tableKey = "Load Pattern Definitions - Auto Wind - User Loads";
					try
					{
						int NumberTables = 0;
						string[] TableKey = null;
						string[] TableName = null;
						int[] ImportType = null;
						ykTNZ6ABn9g.DatabaseTables.GetAvailableTables(ref NumberTables, ref TableKey, ref TableName, ref ImportType);
						if (TableKey != null)
						{
							string text3 = null;
							string text4 = null;
							string[] array = TableKey;
							foreach (string text5 in array)
							{
								if (!string.IsNullOrEmpty(text5))
								{
									if (text5.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 && text5.IndexOf("User Loads", StringComparison.OrdinalIgnoreCase) >= 0)
									{
										text3 = text5;
										break;
									}
									if (text4 == null && text5.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 && text5.IndexOf("User", StringComparison.OrdinalIgnoreCase) >= 0 && text5.IndexOf("Coeff", StringComparison.OrdinalIgnoreCase) < 0)
									{
										text4 = text5;
									}
								}
							}
							if (string.IsNullOrEmpty(text3))
							{
								if (!string.IsNullOrEmpty(text4))
								{
									tableKey = text4;
								}
							}
							else
							{
								tableKey = text3;
							}
						}
					}
					catch
					{
					}
					bool flag3 = false;
					string text6 = "";
					int TableVersion = 0;
					string[] FieldsKeysIncluded = null;
					int NumberRecords = 0;
					string[] TableData = null;
					if (ykTNZ6ABn9g.DatabaseTables.GetTableForEditingArray("Load Pattern Definitions", "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) == 0 && FieldsKeysIncluded != null && NumberRecords > 0)
					{
						int num = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("Name", StringComparison.OrdinalIgnoreCase) || f.Equals("LoadPattern", StringComparison.OrdinalIgnoreCase));
						int num2 = Array.FindIndex(FieldsKeysIncluded, (string f) => f.Equals("AutoLoad", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Auto", StringComparison.OrdinalIgnoreCase) >= 0);
						if (num >= 0 && num2 >= 0)
						{
							int num3 = FieldsKeysIncluded.Length;
							for (int num4 = 0; num4 < NumberRecords; num4++)
							{
								string text7 = TableData[num4 * num3 + num] ?? "";
								if ((flag && text7.Equals(text, StringComparison.OrdinalIgnoreCase)) || (flag2 && text7.Equals(text2, StringComparison.OrdinalIgnoreCase)))
								{
									TableData[num4 * num3 + num2] = "User Loads";
								}
							}
							ykTNZ6ABn9g.DatabaseTables.SetTableForEditingArray("Load Pattern Definitions", ref TableVersion, ref FieldsKeysIncluded, NumberRecords, ref TableData);
						}
					}
					int TableVersion2 = 0;
					string[] FieldsKeysIncluded2 = null;
					int NumberRecords2 = 0;
					string[] TableData2 = null;
					if (ykTNZ6ABn9g.DatabaseTables.GetTableForEditingArray(tableKey, "", ref TableVersion2, ref FieldsKeysIncluded2, ref NumberRecords2, ref TableData2) != 0 || FieldsKeysIncluded2 == null || FieldsKeysIncluded2.Length == 0)
					{
						int NumberFields = 0;
						string[] FieldName = null;
						string[] Description = null;
						string[] UnitsString = null;
						bool[] IsImportable = null;
						ykTNZ6ABn9g.DatabaseTables.GetAllFieldsInTable(tableKey, ref TableVersion2, ref NumberFields, ref FieldsKeysIncluded2, ref FieldName, ref Description, ref UnitsString, ref IsImportable);
						if (FieldsKeysIncluded2 == null || FieldsKeysIncluded2.Length == 0)
						{
							FieldsKeysIncluded2 = new string[11]
							{
								"Name", "NumberSets", "Reversible", "SetNumber", "Story", "Diaphragm", "Fx", "Fy", "Mz", "X",
								"Y"
							};
						}
					}
					int num5 = FieldsKeysIncluded2.Length;
					int num6 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Name", StringComparison.OrdinalIgnoreCase));
					int num7 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("NumberSets", StringComparison.OrdinalIgnoreCase) || f.IndexOf("Set", StringComparison.OrdinalIgnoreCase) >= 0);
					int num8 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Reversible", StringComparison.OrdinalIgnoreCase));
					int num9 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("SetNumber", StringComparison.OrdinalIgnoreCase));
					int num10 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Story", StringComparison.OrdinalIgnoreCase));
					int num11 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Diaphragm", StringComparison.OrdinalIgnoreCase) || f.Equals("Diaph", StringComparison.OrdinalIgnoreCase));
					int num12 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Fx", StringComparison.OrdinalIgnoreCase));
					int num13 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Fy", StringComparison.OrdinalIgnoreCase));
					int num14 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Mz", StringComparison.OrdinalIgnoreCase));
					int num15 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("X", StringComparison.OrdinalIgnoreCase) || f.IndexOf("XCoord", StringComparison.OrdinalIgnoreCase) >= 0);
					int num16 = Array.FindIndex(FieldsKeysIncluded2, (string f) => f.Equals("Y", StringComparison.OrdinalIgnoreCase) || f.IndexOf("YCoord", StringComparison.OrdinalIgnoreCase) >= 0);
					if (num6 >= 0 && num10 >= 0 && (num12 >= 0 || num13 >= 0))
					{
						List<string[]> list = new List<string[]>();
						if (NumberRecords2 > 0 && TableData2 != null)
						{
							for (int num17 = 0; num17 < NumberRecords2; num17++)
							{
								string text8 = TableData2[num17 * num5 + num6] ?? "";
								bool num18 = flag && text8.Equals(text, StringComparison.OrdinalIgnoreCase);
								bool flag4 = flag2 && text8.Equals(text2, StringComparison.OrdinalIgnoreCase);
								if (!num18 && !flag4)
								{
									string[] array2 = new string[num5];
									for (int num19 = 0; num19 < num5; num19++)
									{
										array2[num19] = TableData2[num17 * num5 + num19] ?? "";
									}
									list.Add(array2);
								}
							}
						}
						List<string[]> list2 = new List<string[]>();
						CultureInfo invariantCulture = CultureInfo.InvariantCulture;
						if (flag)
						{
							foreach (var item3 in list_0)
							{
								string[] array3 = new string[num5];
								for (int num20 = 0; num20 < num5; num20++)
								{
									array3[num20] = "";
								}
								if (num6 >= 0)
								{
									array3[num6] = text;
								}
								if (num7 >= 0)
								{
									array3[num7] = "1";
								}
								if (num8 >= 0)
								{
									array3[num8] = "Yes";
								}
								if (num9 >= 0)
								{
									array3[num9] = "1";
								}
								if (num10 >= 0)
								{
									array3[num10] = item3.Item1;
								}
								if (num11 >= 0)
								{
									array3[num11] = (string.IsNullOrEmpty(item3.Item2) ? "D1" : item3.Item2);
								}
								if (num12 >= 0)
								{
									array3[num12] = item3.Item3.ToString("F4", invariantCulture);
								}
								if (num13 >= 0)
								{
									array3[num13] = item3.Item4.ToString("F4", invariantCulture);
								}
								if (num14 >= 0)
								{
									array3[num14] = "0";
								}
								if (num15 >= 0)
								{
									array3[num15] = item3.Item5.ToString("F4", invariantCulture);
								}
								if (num16 >= 0)
								{
									array3[num16] = item3.Item6.ToString("F4", invariantCulture);
								}
								list2.Add(array3);
							}
						}
						if (flag2)
						{
							foreach (var item4 in list_1)
							{
								string[] array4 = new string[num5];
								for (int num21 = 0; num21 < num5; num21++)
								{
									array4[num21] = "";
								}
								if (num6 >= 0)
								{
									array4[num6] = text2;
								}
								if (num7 >= 0)
								{
									array4[num7] = "1";
								}
								if (num8 >= 0)
								{
									array4[num8] = "Yes";
								}
								if (num9 >= 0)
								{
									array4[num9] = "1";
								}
								if (num10 >= 0)
								{
									array4[num10] = item4.Item1;
								}
								if (num11 >= 0)
								{
									array4[num11] = (string.IsNullOrEmpty(item4.Item2) ? "D1" : item4.Item2);
								}
								if (num12 >= 0)
								{
									array4[num12] = item4.Item3.ToString("F4", invariantCulture);
								}
								if (num13 >= 0)
								{
									array4[num13] = item4.Item4.ToString("F4", invariantCulture);
								}
								if (num14 >= 0)
								{
									array4[num14] = "0";
								}
								if (num15 >= 0)
								{
									array4[num15] = item4.Item5.ToString("F4", invariantCulture);
								}
								if (num16 >= 0)
								{
									array4[num16] = item4.Item6.ToString("F4", invariantCulture);
								}
								list2.Add(array4);
							}
						}
						int num22 = list.Count + list2.Count;
						string[] TableData3 = new string[num22 * num5];
						int num23 = 0;
						foreach (string[] item5 in list)
						{
							for (int num24 = 0; num24 < num5; num24++)
							{
								TableData3[num23++] = item5[num24];
							}
						}
						foreach (string[] item6 in list2)
						{
							for (int num25 = 0; num25 < num5; num25++)
							{
								TableData3[num23++] = item6[num25];
							}
						}
						ykTNZ6ABn9g.DatabaseTables.SetTableForEditingArray(tableKey, ref TableVersion2, ref FieldsKeysIncluded2, num22, ref TableData3);
					}
					int NumFatalErrors = 0;
					int NumErrorMsgs = 0;
					int NumWarnMsgs = 0;
					int NumInfoMsgs = 0;
					string ImportLog = "";
					int num26 = ykTNZ6ABn9g.DatabaseTables.ApplyEditedTables(FillImportLog: false, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog);
					text6 = ImportLog ?? "";
					if (num26 == 0 && NumFatalErrors == 0 && NumErrorMsgs == 0)
					{
						flag3 = true;
					}
					int num27 = 0;
					int num28 = 0;
					double num29 = 0.0;
					double num30 = 0.0;
					if (flag)
					{
						foreach (var item7 in list_0)
						{
							num29 += item7.Item3;
							if (!flag3)
							{
								string diaph = (string.IsNullOrEmpty(item7.Item2) ? "D1" : item7.Item2);
								if (ykTNZ6ABn9g.LoadPatterns.AutoWind.SetUserLoad(text, diaph, item7.Item3, item7.Item4, 0.0, item7.Item5, item7.Item6) == 0)
								{
									num27++;
								}
							}
							else
							{
								num27++;
							}
						}
					}
					if (flag2)
					{
						foreach (var item8 in list_1)
						{
							num30 += item8.Item4;
							if (!flag3)
							{
								string diaph2 = (string.IsNullOrEmpty(item8.Item2) ? "D1" : item8.Item2);
								if (ykTNZ6ABn9g.LoadPatterns.AutoWind.SetUserLoad(text2, diaph2, item8.Item3, item8.Item4, 0.0, item8.Item5, item8.Item6) == 0)
								{
									num28++;
								}
							}
							else
							{
								num28++;
							}
						}
					}
					string CodeName = "";
					string CodeName2 = "";
					if (flag)
					{
						ykTNZ6ABn9g.LoadPatterns.GetAutoWindCode(text, ref CodeName);
					}
					if (flag2)
					{
						ykTNZ6ABn9g.LoadPatterns.GetAutoWindCode(text2, ref CodeName2);
					}
					bool flag5 = !flag || (!string.IsNullOrEmpty(CodeName) && CodeName.IndexOf("User", StringComparison.OrdinalIgnoreCase) >= 0);
					bool flag6 = !flag2 || (!string.IsNullOrEmpty(CodeName2) && CodeName2.IndexOf("User", StringComparison.OrdinalIgnoreCase) >= 0);
					if (flag3 || flag5 || flag6 || num27 != 0 || num28 != 0)
					{
						try
						{
							int NumberNames3 = 0;
							string[] MyName3 = null;
							ykTNZ6ABn9g.PointObj.GetNameList(ref NumberNames3, ref MyName3);
							if (MyName3 != null && MyName3.Length != 0)
							{
								string[] array = MyName3;
								foreach (string text9 in array)
								{
									if (text9.StartsWith("WindPt_", StringComparison.OrdinalIgnoreCase))
									{
										try
										{
											ykTNZ6ABn9g.PointObj.DeleteSpecialPoint(text9);
										}
										catch
										{
										}
									}
								}
							}
						}
						catch
						{
						}
						try
						{
							ykTNZ6ABn9g.View.RefreshView(0, Zoom: false);
						}
						catch
						{
						}
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.AppendLine("Da gan thanh cong tai gio vao bang 'User Wind Loads on Diaphragms' cua ETABS:");
						if (flag)
						{
							StringBuilder stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder3 = stringBuilder2;
							StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(52, 4, stringBuilder2);
							handler.AppendLiteral("  - Phuong X ('");
							handler.AppendFormatted(text);
							handler.AppendLiteral("'): ");
							handler.AppendFormatted(num27);
							handler.AppendLiteral(" tang, tong Fx = ");
							handler.AppendFormatted(num29, "F1");
							handler.AppendLiteral(" kN (AutoLoad: ");
							handler.AppendFormatted(string.IsNullOrEmpty(CodeName) ? "User Loads" : CodeName);
							handler.AppendLiteral(")");
							stringBuilder3.AppendLine(ref handler);
						}
						if (flag2)
						{
							StringBuilder stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder4 = stringBuilder2;
							StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(52, 4, stringBuilder2);
							handler.AppendLiteral("  - Phuong Y ('");
							handler.AppendFormatted(text2);
							handler.AppendLiteral("'): ");
							handler.AppendFormatted(num28);
							handler.AppendLiteral(" tang, tong Fy = ");
							handler.AppendFormatted(num30, "F1");
							handler.AppendLiteral(" kN (AutoLoad: ");
							handler.AppendFormatted(string.IsNullOrEmpty(CodeName2) ? "User Loads" : CodeName2);
							handler.AppendLiteral(")");
							stringBuilder4.AppendLine(ref handler);
						}
						return (true, stringBuilder.ToString().TrimEnd());
					}
					string text10 = "Khong the gan tai gio vao bang User Wind Loads cua ETABS.";
					if (!string.IsNullOrWhiteSpace(text6))
					{
						text10 = text10 + "\nLog tu ETABS: " + text6;
					}
					text10 += "\n\nGoi y: Vui long dung nut 'Copy Wx (7 cot)' va 'Copy Wy (7 cot)' tren giao dien de dan truc tiep vao bang ETABS (Ctrl+V).";
					return (false, text10);
					void egpNZwNX8xn(string text11)
					{
						if (!string.IsNullOrWhiteSpace(text11) && !n2iGL7oqwZF.Contains(text11))
						{
							try
							{
								ykTNZ6ABn9g.Diaphragm.SetDiaphragm(text11, SemiRigid: true);
								n2iGL7oqwZF.Add(text11);
							}
							catch
							{
							}
						}
					}
				}
				catch (Exception ex2)
				{
					return (false, "Loi khi gan tai vao ETABS: " + ex2.Message);
				}
			}
			return (false, "Khong co du lieu tai gio de gan vao ETABS.");
		}
		return (false, "Khong ket noi duoc ETABS.");
	}

	public (bool, string) IeXhwN2sgqc(string string_0, List<(string, string, double, double, double, double)> list_0)
	{
		return omQhwcMivli(string_0, list_0, null, null);
	}

	private string N3vNZhJmn4r(string string_0, double double_0, double double_1)
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			ykTNZ6ABn9g.PointObj.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string result = null;
				double num = double.MaxValue;
				string[] array = MyName;
				foreach (string text in array)
				{
					try
					{
						string Label = "";
						string Story = "";
						ykTNZ6ABn9g.PointObj.GetLabelFromName(text, ref Label, ref Story);
						if (string.Equals(Story, string_0, StringComparison.OrdinalIgnoreCase))
						{
							double X = 0.0;
							double Y = 0.0;
							double Z = 0.0;
							ykTNZ6ABn9g.PointObj.GetCoordCartesian(text, ref X, ref Y, ref Z);
							double num2 = Math.Sqrt((X - double_0) * (X - double_0) + (Y - double_1) * (Y - double_1));
							if (!(num2 >= num))
							{
								num = num2;
								result = text;
							}
						}
					}
					catch
					{
					}
				}
				return result;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public List<string> MGFhwjNjj8e()
	{
		List<string> list = new List<string>();
		if (IsConnected)
		{
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (ykTNZ6ABn9g.GroupDef.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string text in array)
					{
						if (!string.Equals(text, "All", StringComparison.OrdinalIgnoreCase))
						{
							list.Add(text);
						}
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public (int, int, List<string>) coAhwTvbZDu(string string_0, string string_1, int int_0, Dictionary<string, double> dictionary_1)
	{
		List<string> list = new List<string>();
		int num = 0;
		int num2 = 0;
		if (IsConnected)
		{
			try
			{
				ykTNZ6ABn9g.SetPresentUnits(eUnits.kN_m_C);
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (ykTNZ6ABn9g.GroupDef.GetAssignments(string_0, ref NumberItems, ref ObjectType, ref ObjectName) != 0 || NumberItems == 0)
				{
					list.Add("Group '" + string_0 + "' khong co doi tuong hoac khong ton tai.");
					return (0, 0, list);
				}
				for (int i = 0; i < NumberItems; i++)
				{
					if (ObjectType[i] != 2)
					{
						continue;
					}
					num2++;
					string text = ObjectName[i];
					try
					{
						string Point = "";
						string Point2 = "";
						ykTNZ6ABn9g.FrameObj.GetPoints(text, ref Point, ref Point2);
						string Label = "";
						string tNaGLqMGKVZ = "";
						ykTNZ6ABn9g.PointObj.GetLabelFromName(Point, ref Label, ref tNaGLqMGKVZ);
						double value;
						if (!string.IsNullOrEmpty(tNaGLqMGKVZ))
						{
							if (dictionary_1.TryGetValue(tNaGLqMGKVZ, out value))
							{
								goto IL_011b;
							}
							KeyValuePair<string, double> keyValuePair = dictionary_1.FirstOrDefault((KeyValuePair<string, double> kv) => string.Equals(kv.Key, tNaGLqMGKVZ, StringComparison.OrdinalIgnoreCase));
							if (keyValuePair.Key != null)
							{
								value = keyValuePair.Value;
								goto IL_011b;
							}
							list.Add($"  {text} (tang {tNaGLqMGKVZ}): khong co du lieu tai.");
						}
						else
						{
							list.Add("  " + text + ": khong xac dinh Story.");
						}
						continue;
						IL_011b:
						if (Math.Abs(value) >= 0.001)
						{
							int num3 = ykTNZ6ABn9g.FrameObj.SetLoadDistributed(text, string_1, 1, int_0, 0.0, 1.0, value, value, "Global", RelDist: true, Replace: false);
							if (num3 != 0)
							{
								list.Add($"  {text} (tang {tNaGLqMGKVZ}): ret={num3}");
							}
							else
							{
								num++;
							}
						}
					}
					catch (Exception ex)
					{
						list.Add("  " + text + ": " + ex.Message);
					}
				}
				try
				{
					ykTNZ6ABn9g.View.RefreshView(0, Zoom: false);
				}
				catch
				{
				}
			}
			catch (Exception ex2)
			{
				list.Add("Loi: " + ex2.Message);
			}
			return (num, num2, list);
		}
		list.Add("Khong ket noi ETABS.");
		return (0, 0, list);
	}

	public (int, int, string) hQlhw3L57pw(string string_0, string string_1)
	{
		int num = 0;
		int num2 = 0;
		if (IsConnected)
		{
			try
			{
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (ykTNZ6ABn9g.GroupDef.GetAssignments(string_0, ref NumberItems, ref ObjectType, ref ObjectName) != 0 || NumberItems == 0)
				{
					return (0, 0, "Group '" + string_0 + "' khong ton tai hoac rong.");
				}
				for (int i = 0; i < NumberItems; i++)
				{
					if (ObjectType[i] == 2)
					{
						num2++;
						if (ykTNZ6ABn9g.FrameObj.DeleteLoadDistributed(ObjectName[i], string_1) == 0)
						{
							num++;
						}
					}
				}
				try
				{
					ykTNZ6ABn9g.View.RefreshView(0, Zoom: false);
				}
				catch
				{
				}
			}
			catch (Exception ex)
			{
				return (num, num2, "Loi: " + ex.Message);
			}
			return (num, num2, $"Da xoa {num}/{num2} dam.");
		}
		return (0, 0, "Khong ket noi ETABS.");
	}

	public void Close()
	{
		ykTNZ6ABn9g = null;
		mUoNZQfaGPE = null;
	}

	internal static bool UpxC1q6Ej2bXegPvssay()
	{
		return DadFbO6Em2GmYE0LtDQl == null;
	}
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class ColumnConfigRepository
{
	public class ColumnConfigData
	{
		internal static object g5nf4wr7x4RKNoBUNBKQ;

		public DateTime LastSaved { get; set; } = DateTime.Now;

		public string HostMark { get; set; }

		public double FoundationHeight { get; set; }

		public string SelectedQuantityParameter { get; set; } = "";

		public string SelectedLevelParameter { get; set; } = "Comments";

		public bool EnableAutoPartition { get; set; } = true;

		public double Cover { get; set; } = 25.0;

		public double LapLengthMultiplier { get; set; } = 40.0;

		public double CutRebarLapMultiplier { get; set; } = 30.0;

		public double CutRebarBendMultiplier { get; set; } = 30.0;

		public double StirrupOffset { get; set; } = 50.0;

		public double SectionOffsetThreshold { get; set; } = 51.0;

		public int SupportZoneDivisor { get; set; } = 4;

		public double TopAnchorLength { get; set; } = 300.0;

		public double DowelHorizontalBend { get; set; } = 400.0;

		public bool ReverseFoundationDowelBend { get; set; }

		public bool SeparateFoundationDowels { get; set; }

		public bool EnableSpliceCrank { get; set; }

		public double SpliceCrankOffsetMultiplier { get; set; } = 1.0;

		public double SpliceCrankSlope { get; set; } = 6.0;

		public List<double> DowelHookAngles { get; set; } = new List<double>();

		public bool EnableFoundationDowelStirrup { get; set; }

		public FoundationDowelStirrupMode FoundationDowelStirrupMode { get; set; }

		public int FoundationDowelStirrupCount { get; set; } = 3;

		public double FoundationDowelStirrupSpacing { get; set; } = 300.0;

		public bool EnableSoleSplicing { get; set; } = true;

		public double SpliceGap { get; set; } = 100.0;

		public bool UseSpliceGapAuto { get; set; } = true;

		public string StructuralHookCLink { get; set; } = "";

		public string StructuralHookClosed { get; set; } = "";

		public bool EnableBeamJointStirrups { get; set; }

		public List<MainRebarConfig> MainRebars { get; set; } = new List<MainRebarConfig>();

		public List<StirrupConfig> Stirrups { get; set; } = new List<StirrupConfig>();

		public List<StructuralStirrupConfig> StructuralStirrups { get; set; } = new List<StructuralStirrupConfig>();

		public List<LevelBoundaryConfig> LevelBoundaries { get; set; } = new List<LevelBoundaryConfig>();

		internal static bool zZPeWPr7mlaUBp84CnSJ()
		{
			return g5nf4wr7x4RKNoBUNBKQ == null;
		}
	}

	public class LevelBoundaryConfig
	{
		private static object lhNvkWr7NwS3pCFxbRYt;

		public int BoundaryIndex { get; set; }

		public string LevelName { get; set; }

		public bool IsIgnored { get; set; }

		public bool IsDirectRebar { get; set; }

		public bool IsNoStagger { get; set; }

		internal static bool dd94hQr7cCEJyR6e4t5Z()
		{
			return lhNvkWr7NwS3pCFxbRYt == null;
		}
	}

	public class MainRebarConfig
	{
		private static object AXKD1Rr73UptkhQJKaxP;

		public int StoryIndex { get; set; }

		public string Diameter { get; set; }

		public string SideBDiameter { get; set; }

		public string SideHDiameter { get; set; }

		public int QuantityB { get; set; }

		public int QuantityH { get; set; }

		public double LapLength { get; set; }

		public bool IsDowel { get; set; }

		public bool HasTopAnchor { get; set; }

		public double Cover { get; set; }

		internal static bool TkeH6Mr7Z79vPS9Igtst()
		{
			return AXKD1Rr73UptkhQJKaxP == null;
		}
	}

	public class StirrupConfig
	{
		private static object nZo7Xlr7RcA1oUdkwyKY;

		public int StoryIndex { get; set; }

		public string Diameter { get; set; }

		public double SpacingSupport { get; set; }

		public double SpacingCenter { get; set; }

		public string DistributionType { get; set; }

		public string ShapeName { get; set; }

		public string HookName { get; set; }

		internal static bool GQEtnbr7Jrx6HnglbK7b()
		{
			return nZo7Xlr7RcA1oUdkwyKY == null;
		}
	}

	public class StructuralStirrupConfig
	{
		internal static object b0fJbpr7bwEwcNDfnxiP;

		public int StoryIndex { get; set; }

		public string Diameter { get; set; }

		public string HookName { get; set; }

		public string ShapeName { get; set; }

		public double SpacingSupport { get; set; }

		public double SpacingCenter { get; set; }

		public bool IsUniform { get; set; }

		public bool IsFollowMain { get; set; }

		public List<int[]> DefinedPairs { get; set; } = new List<int[]>();

		public bool IsClosedStirrup { get; set; }

		internal static bool lvpKtgr7v9N7u15J2BCE()
		{
			return b0fJbpr7bwEwcNDfnxiP == null;
		}
	}

	private static readonly string klrsL8lr6MK;

	private static readonly string qJ3sL598RCr;

	private static readonly HashSet<string> RLnsLuuVdRS;

	internal static object NmTk5cwUMvVquFJA1qfy;

	public static void fEHsLGVKiFc(object object_1)
	{
		try
		{
			if (!Directory.Exists(klrsL8lr6MK))
			{
				Directory.CreateDirectory(klrsL8lr6MK);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q((ColumnDetailingSettings)object_1);
			File.WriteAllText(qJ3sL598RCr, contents);
		}
		catch (Exception)
		{
		}
	}

	public static ColumnDetailingSettings IcvsLhCqYKD()
	{
		try
		{
			if (File.Exists(qJ3sL598RCr))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<ColumnDetailingSettings>(File.ReadAllText(qJ3sL598RCr)) ?? new ColumnDetailingSettings();
			}
		}
		catch (Exception)
		{
		}
		return new ColumnDetailingSettings();
	}

	public static void TxMsLwNbuc5(ColumnDetailingSettings columnDetailingSettings_0, string string_2)
	{
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			if (text != null && columnDetailingSettings_0 != null)
			{
				Dictionary<string, string> dictionary = SqliteSchemaHelper.RYPsDwTCwXi(columnDetailingSettings_0);
				List<ColumnRebarSideRule> list = columnDetailingSettings_0.RebarSideRules ?? new List<ColumnRebarSideRule>();
				dictionary["RebarSideRules_Count"] = list.Count.ToString(CultureInfo.InvariantCulture);
				for (int i = 0; i < list.Count; i++)
				{
					ColumnRebarSideRule columnRebarSideRule = list[i] ?? new ColumnRebarSideRule();
					dictionary[$"RebarSideRules_{i}_MaxSideValue"] = columnRebarSideRule.MaxSideValue.ToString("R", CultureInfo.InvariantCulture);
					dictionary[$"RebarSideRules_{i}_RebarCount"] = columnRebarSideRule.RebarCount.ToString(CultureInfo.InvariantCulture);
					dictionary[$"RebarSideRules_{i}_Diameter"] = columnRebarSideRule.Diameter ?? "";
				}
				ColumnDetailingDatabase.AtUsV01IWQN(text, dictionary);
			}
		}
		catch (Exception)
		{
		}
	}

	public static ColumnDetailingSettings FyVsLQG6cxc(string string_2)
	{
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			if (text == null)
			{
				return null;
			}
			Dictionary<string, string> dictionary = ColumnDetailingDatabase.ic4sV2PPPtW(text);
			if (dictionary != null && dictionary.Count > 0)
			{
				ColumnDetailingSettings columnDetailingSettings = new ColumnDetailingSettings();
				SqliteSchemaHelper.dcCsDQwsyxA(columnDetailingSettings, dictionary);
				if (dictionary.TryGetValue("RebarSideRules_Count", out var value) && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result >= 0)
				{
					columnDetailingSettings.RebarSideRules = new List<ColumnRebarSideRule>();
					for (int i = 0; i < result; i++)
					{
						double maxSideValue = ((dictionary.TryGetValue($"RebarSideRules_{i}_MaxSideValue", out var value2) && double.TryParse(value2, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2)) ? result2 : 300.0);
						int rebarCount = ((dictionary.TryGetValue($"RebarSideRules_{i}_RebarCount", out var value3) && int.TryParse(value3, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3)) ? result3 : 2);
						string diameter = ((!dictionary.TryGetValue($"RebarSideRules_{i}_Diameter", out var value4)) ? "D16" : value4);
						columnDetailingSettings.RebarSideRules.Add(new ColumnRebarSideRule
						{
							MaxSideValue = maxSideValue,
							RebarCount = rebarCount,
							Diameter = diameter
						});
					}
				}
				return columnDetailingSettings;
			}
			string path = Path.Combine(string_2, "ColumnGeneralSettings.json");
			if (File.Exists(path))
			{
				ColumnDetailingSettings columnDetailingSettings2 = JsonSerializerHelper.cGBnYC0I6N9<ColumnDetailingSettings>(File.ReadAllText(path));
				if (columnDetailingSettings2 != null)
				{
					TxMsLwNbuc5(columnDetailingSettings2, string_2);
					return columnDetailingSettings2;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static void BB9sL6QgMkS(string string_2, string string_3, ColumnConfigData columnConfigData_0, IEnumerable<Element> ienumerable_0 = null, int? nullable_0 = null, IEnumerable<ElementId> ienumerable_1 = null)
	{
		try
		{
			if (columnConfigData_0 == null)
			{
				return;
			}
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			if (text == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(string_3))
			{
				columnConfigData_0.HostMark = string_3;
			}
			columnConfigData_0.LastSaved = DateTime.Now;
			object obj;
			if (ienumerable_0 != null)
			{
				obj = ienumerable_0.Where((Element e) => e?.IsValidObject ?? false).ToList();
				if (obj != null)
				{
					goto IL_004b;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<Element>();
			goto IL_004b;
			IL_004b:
			List<Element> list = (List<Element>)obj;
			List<string> list2 = ColumnDetailingDatabase.YALsVPtn5JM("COL_MARK", columnConfigData_0.HostMark, list);
			if (list2.Count == 0)
			{
				return;
			}
			ColumnDetailingRecord columnDetailingRecord = ColumnDetailingDatabase.JPUsVBx2eFW(text, list2);
			if (columnDetailingRecord != null && RLnsLuuVdRS.Contains(text + "|" + columnDetailingRecord.GroupGuid))
			{
				return;
			}
			List<string> ienumerable_2 = ColumnDetailingDatabase.fTRsVZWTYfG(list);
			int? nullable_1 = ((columnDetailingRecord == null) ? ((int?)null) : ColumnDetailingDatabase.TljsVb7tp2k(text, columnDetailingRecord.GroupGuid));
			int? nullable_2 = nullable_0;
			if (!nullable_2.HasValue && (columnDetailingRecord == null || columnDetailingRecord.Detailing == null))
			{
				nullable_2 = ColumnDetailingDatabase.TlesVuDtXEq(text, ienumerable_2);
			}
			Element? element = list.FirstOrDefault();
			object obj2;
			if (element != null)
			{
				Document document = element.Document;
				if (document != null)
				{
					obj2 = document.Title;
					if (obj2 != null)
					{
						goto IL_00c6;
					}
				}
				else
				{
					obj2 = null;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_00c6;
			IL_00c6:
			string object_ = (string)obj2;
			Action<IDbConnection, IDbTransaction, string, string> action_ = ColumnDetailingDatabase.q0DsV77YE3J(columnConfigData_0);
			ColumnDetailingSaveResult columnDetailingSaveResult = ColumnDetailingDatabase.apnsVwNiSoo(text, list2, columnConfigData_0.HostMark, "", object_, action_, nullable_1, nullable_2);
			if (columnDetailingSaveResult.Status == ColumnDetailingSaveStatus.Conflict)
			{
				if (MessageBox.Show($"Cau hinh cot {columnConfigData_0.HostMark} da duoc cap nhat o phien khac\n(boi {columnDetailingSaveResult.CurrentUpdatedBy}, luc {columnDetailingSaveResult.CurrentUpdatedUtc}).\n\n" + "Yes: Ghi de bang cau hinh hien tai\nNo: Khong luu, giu ban trong CSDL", "Xung dot cau hinh cot", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
				{
					RLnsLuuVdRS.Add(text + "|" + columnDetailingSaveResult.GroupGuid);
					return;
				}
				columnDetailingSaveResult = ColumnDetailingDatabase.apnsVwNiSoo(text, list2, columnConfigData_0.HostMark, "", object_, action_, null, nullable_2, bool_0: true);
			}
			if (ienumerable_1 != null && !string.IsNullOrEmpty(columnDetailingSaveResult.GroupGuid))
			{
				ColumnDetailingDatabase.kG1sV1HfNGc(text, columnDetailingSaveResult.GroupGuid, ienumerable_1);
			}
		}
		catch (Exception)
		{
		}
	}

	public static ColumnConfigData pcUsLrAl8ye(string string_2, string string_3, IEnumerable<Element> ienumerable_0 = null)
	{
		string string_4;
		int int_;
		return L7vsLXfQIBQ(string_2, string_3, ienumerable_0, out string_4, out int_);
	}

	public static ColumnConfigData L7vsLXfQIBQ(string string_2, string string_3, IEnumerable<Element> ienumerable_0, out string string_4, out int int_0)
	{
		string_4 = null;
		int_0 = 0;
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			if (text == null)
			{
				return null;
			}
			List<string> list = ColumnDetailingDatabase.YALsVPtn5JM("COL_MARK", string_3, ienumerable_0);
			ColumnDetailingRecord columnDetailingRecord = ((list.Count <= 0) ? null : ColumnDetailingDatabase.JPUsVBx2eFW(text, list));
			if (columnDetailingRecord == null && !string.IsNullOrWhiteSpace(string_3))
			{
				string text2 = ColumnDetailingDatabase.cFEsVykKQF4(text, string_3, "col_header");
				if (!string.IsNullOrEmpty(text2))
				{
					columnDetailingRecord = ColumnDetailingDatabase.JPUsVBx2eFW(text, new string[1] { "COL_MARK:" + ColumnDetailingDatabase.RIGsVR1d5N3(string_3) });
					if (columnDetailingRecord == null)
					{
						ColumnConfigData columnConfigData = ColumnDetailingDatabase.karsVGvqPqV(text, text2, "detailing", ColumnDetailingDatabase.YxysVq2atO9);
						if (columnConfigData != null)
						{
							string_4 = text2;
							return columnConfigData;
						}
					}
				}
			}
			if (columnDetailingRecord != null && columnDetailingRecord.Detailing != null)
			{
				ColumnConfigData columnConfigData2 = ColumnDetailingDatabase.karsVGvqPqV(text, columnDetailingRecord.GroupGuid, "detailing", ColumnDetailingDatabase.YxysVq2atO9);
				if (columnConfigData2 != null)
				{
					string_4 = columnDetailingRecord.GroupGuid;
					int_0 = columnDetailingRecord.Detailing.BasedOnDesignRev;
					RLnsLuuVdRS.Remove(text + "|" + columnDetailingRecord.GroupGuid);
					ColumnDetailingDatabase.RnRsVDja2nT(text, columnDetailingRecord);
					return columnConfigData2;
				}
			}
			string text3 = "RECT_FILE:" + ColumnDetailingDatabase.RIGsVR1d5N3(string_3);
			if (!ColumnDetailingDatabase.slZsVf4727t(text, new string[1] { text3 }))
			{
				string path = Path.Combine(string_2, ColumnDetailingDatabase.RIGsVR1d5N3(string_3) + ".columncfg");
				if (File.Exists(path))
				{
					ColumnConfigData columnConfigData3 = JsonSerializerHelper.cGBnYC0I6N9<ColumnConfigData>(File.ReadAllText(path));
					if (columnConfigData3 != null)
					{
						if (string.IsNullOrEmpty(columnConfigData3.HostMark))
						{
							columnConfigData3.HostMark = string_3;
						}
						List<string> ienumerable_1 = ColumnDetailingDatabase.fTRsVZWTYfG(ienumerable_0);
						int num = ColumnDetailingDatabase.TlesVuDtXEq(text, ienumerable_1);
						ColumnDetailingSaveResult columnDetailingSaveResult = ColumnDetailingDatabase.apnsVwNiSoo(text, list, columnConfigData3.HostMark, "", "", ColumnDetailingDatabase.q0DsV77YE3J(columnConfigData3), null, num, bool_0: true);
						ColumnDetailingDatabase.Cc7sVIO8yUg(text, new string[1] { text3 }, columnDetailingSaveResult.GroupGuid);
						string_4 = columnDetailingSaveResult.GroupGuid;
						int_0 = num;
						return columnConfigData3;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static bool KjrsL0stoOx(string string_2, string string_3, IEnumerable<Element> ienumerable_0, out string string_4, out int int_0, out int int_1)
	{
		string_4 = null;
		int_0 = 0;
		int_1 = 0;
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			if (text != null)
			{
				List<string> list = ColumnDetailingDatabase.fTRsVZWTYfG(ienumerable_0);
				if (list.Count != 0)
				{
					int_0 = ColumnDetailingDatabase.TlesVuDtXEq(text, list);
					if (int_0 > 0)
					{
						List<string> ireadOnlyList_ = ColumnDetailingDatabase.YALsVPtn5JM("COL_MARK", string_3, ienumerable_0);
						ColumnDetailingRecord columnDetailingRecord = ColumnDetailingDatabase.JPUsVBx2eFW(text, ireadOnlyList_);
						if (columnDetailingRecord?.Detailing != null)
						{
							string_4 = columnDetailingRecord.GroupGuid;
							int_1 = columnDetailingRecord.Detailing.BasedOnDesignRev;
							return int_0 > int_1;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static void qSUsL2lN2ie(string string_2, string string_3, int int_0)
	{
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			if (text != null && !string.IsNullOrEmpty(string_3))
			{
				ColumnDetailingDatabase.fxAsVQ1gxHd(text, string_3, int_0);
			}
		}
		catch
		{
		}
	}

	public static void eDTsLfBhvna(string string_2, string string_3, IEnumerable<Element> ienumerable_0 = null)
	{
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			if (text != null)
			{
				List<string> ireadOnlyList_ = ColumnDetailingDatabase.YALsVPtn5JM("COL_MARK", string_3, ienumerable_0);
				string text2 = "RECT_FILE:" + ColumnDetailingDatabase.RIGsVR1d5N3(string_3);
				ColumnDetailingDatabase.Cc7sVIO8yUg(text, new string[1] { text2 }, null);
				ColumnDetailingDatabase.uLisV6BAJua(text, ireadOnlyList_);
			}
			if (!string.IsNullOrEmpty(string_2) && Directory.Exists(string_2))
			{
				string path = Path.Combine(string_2, ColumnDetailingDatabase.RIGsVR1d5N3(string_3) + ".columncfg");
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static int XuSsLI76Iij(string string_2)
	{
		int num = 0;
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			if (text != null)
			{
				foreach (string item in ColumnDetailingDatabase.YGvsVSOBVij(text, "col_header"))
				{
					num += ColumnDetailingDatabase.H1msVruAOxB(text, item);
				}
			}
			if (!string.IsNullOrEmpty(string_2) && Directory.Exists(string_2))
			{
				string[] files = Directory.GetFiles(string_2, "*.columncfg");
				List<string> list = new List<string>();
				string[] array = files;
				foreach (string path in array)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
					list.Add("RECT_FILE:" + ColumnDetailingDatabase.RIGsVR1d5N3(fileNameWithoutExtension));
					File.Delete(path);
					num++;
				}
				if (text != null && list.Count > 0)
				{
					ColumnDetailingDatabase.Cc7sVIO8yUg(text, list, null);
				}
			}
		}
		catch (Exception)
		{
		}
		return num;
	}

	public static List<ColumnConfigData> zgDsLyZOYyu(string string_2)
	{
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			if (text != null)
			{
				return ColumnDetailingDatabase.tQ7sVWxx3Ei(text);
			}
			return new List<ColumnConfigData>();
		}
		catch
		{
			return new List<ColumnConfigData>();
		}
	}

	public static bool jynsLWbRjjX(string string_2, string string_3, IEnumerable<Element> ienumerable_0 = null)
	{
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			object obj2;
			if (text != null)
			{
				List<string> list = ColumnDetailingDatabase.YALsVPtn5JM("COL_MARK", string_3, ienumerable_0);
				object obj;
				if (list.Count > 0)
				{
					obj = ColumnDetailingDatabase.JPUsVBx2eFW(text, list);
					if (obj != null)
					{
						obj2 = ((ColumnDetailingRecord)obj).Detailing;
						goto IL_0030;
					}
				}
				else
				{
					obj = null;
				}
				obj2 = null;
				goto IL_0030;
			}
			return false;
			IL_0030:
			if (obj2 == null)
			{
				if (string.IsNullOrWhiteSpace(string_3) || ColumnDetailingDatabase.cFEsVykKQF4(text, string_3, "col_header") == null)
				{
					string text2 = "RECT_FILE:" + ColumnDetailingDatabase.RIGsVR1d5N3(string_3);
					if (!ColumnDetailingDatabase.slZsVf4727t(text, new string[1] { text2 }))
					{
						return File.Exists(Path.Combine(string_2, ColumnDetailingDatabase.RIGsVR1d5N3(string_3) + ".columncfg"));
					}
					return false;
				}
				return true;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	static ColumnConfigRepository()
	{
		klrsL8lr6MK = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "ColumnDetailing");
		qJ3sL598RCr = Path.Combine(klrsL8lr6MK, "settings.json");
		RLnsLuuVdRS = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
	}

	internal static bool e5GxS6wU9yQ3EtF4sMfW()
	{
		return NmTk5cwUMvVquFJA1qfy == null;
	}
}

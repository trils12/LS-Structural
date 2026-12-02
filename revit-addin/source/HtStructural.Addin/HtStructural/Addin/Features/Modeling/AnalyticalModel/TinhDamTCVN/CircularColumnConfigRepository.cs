using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using HtStructural.Addin.Services;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

internal static class CircularColumnConfigRepository
{
	private static readonly UTF8Encoding u7rsLJCoS8B;

	private static readonly string l7QsLDlbOSg;

	private static readonly string tXvsLblr51a;

	private static object zyxrjDwUn6B1te0Fj0d8;

	public static void FFbsLmOM50o(object object_1)
	{
		if (object_1 != null)
		{
			Directory.CreateDirectory(l7QsLDlbOSg);
			File.WriteAllText(tXvsLblr51a, JsonSerializerHelper.McUnYeWLV6q((CircularColumnDetailingSettings)object_1), u7rsLJCoS8B);
		}
	}

	public static CircularColumnDetailingSettings o9DsLjlWcfw()
	{
		try
		{
			if (File.Exists(tXvsLblr51a))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<CircularColumnDetailingSettings>(File.ReadAllText(tXvsLblr51a, u7rsLJCoS8B)) ?? new CircularColumnDetailingSettings();
			}
			return new CircularColumnDetailingSettings();
		}
		catch
		{
			return new CircularColumnDetailingSettings();
		}
	}

	public static void jRosLNSP2Ve(string string_2, CircularColumnConfigData circularColumnConfigData_0, IEnumerable<Element> ienumerable_0 = null, IEnumerable<ElementId> ienumerable_1 = null)
	{
		if (circularColumnConfigData_0 == null || string.IsNullOrWhiteSpace(string_2))
		{
			return;
		}
		Directory.CreateDirectory(string_2);
		string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
		if (text == null)
		{
			return;
		}
		circularColumnConfigData_0.LastSaved = DateTime.Now;
		object obj;
		if (ienumerable_0 != null)
		{
			obj = ienumerable_0.Where((Element e) => e?.IsValidObject ?? false).ToList();
			if (obj != null)
			{
				goto IL_004d;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<Element>();
		goto IL_004d;
		IL_004d:
		List<Element> list = (List<Element>)obj;
		List<string> list2 = ColumnDetailingDatabase.YALsVPtn5JM("CCOL_MARK", circularColumnConfigData_0.HostMark, list);
		if (list2.Count == 0)
		{
			return;
		}
		List<string> ienumerable_2 = ColumnDetailingDatabase.fTRsVZWTYfG(list);
		int value = ColumnDetailingDatabase.TlesVuDtXEq(text, ienumerable_2);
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
					goto IL_0095;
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
		goto IL_0095;
		IL_0095:
		string object_ = (string)obj2;
		ColumnDetailingSaveResult columnDetailingSaveResult = ColumnDetailingDatabase.apnsVwNiSoo(text, list2, circularColumnConfigData_0.HostMark, "", object_, ColumnDetailingDatabase.ShQsVgTleiS(circularColumnConfigData_0), null, value, bool_0: true);
		if (ienumerable_1 != null && !string.IsNullOrEmpty(columnDetailingSaveResult.GroupGuid))
		{
			ColumnDetailingDatabase.kG1sV1HfNGc(text, columnDetailingSaveResult.GroupGuid, ienumerable_1);
		}
	}

	public static CircularColumnConfigData A2ksLc8raZi(string string_2, string string_3, IEnumerable<Element> ienumerable_0 = null)
	{
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			if (text == null)
			{
				return null;
			}
			List<string> list = ColumnDetailingDatabase.YALsVPtn5JM("CCOL_MARK", string_3, ienumerable_0);
			ColumnDetailingRecord columnDetailingRecord = ((list.Count <= 0) ? null : ColumnDetailingDatabase.JPUsVBx2eFW(text, list));
			if (columnDetailingRecord != null && columnDetailingRecord.Detailing != null)
			{
				CircularColumnConfigData circularColumnConfigData = ColumnDetailingDatabase.karsVGvqPqV(text, columnDetailingRecord.GroupGuid, "detailing", ColumnDetailingDatabase.WDTsVK43oN2);
				if (circularColumnConfigData != null)
				{
					ColumnDetailingDatabase.RnRsVDja2nT(text, columnDetailingRecord);
					return circularColumnConfigData;
				}
			}
			if (!string.IsNullOrWhiteSpace(string_3))
			{
				string text2 = ColumnDetailingDatabase.cFEsVykKQF4(text, string_3, "ccol_header");
				if (!string.IsNullOrEmpty(text2))
				{
					CircularColumnConfigData circularColumnConfigData2 = ColumnDetailingDatabase.karsVGvqPqV(text, text2, "detailing", ColumnDetailingDatabase.WDTsVK43oN2);
					if (circularColumnConfigData2 != null)
					{
						return circularColumnConfigData2;
					}
				}
			}
			string text3 = "CIRC_FILE:" + TsKsLRAksND(string_3);
			if (!ColumnDetailingDatabase.slZsVf4727t(text, new string[1] { text3 }))
			{
				string path = QGKsLPBEQl0(string_2, string_3);
				if (File.Exists(path))
				{
					CircularColumnConfigData circularColumnConfigData3 = JsonSerializerHelper.cGBnYC0I6N9<CircularColumnConfigData>(File.ReadAllText(path, u7rsLJCoS8B));
					if (circularColumnConfigData3 != null)
					{
						if (string.IsNullOrEmpty(circularColumnConfigData3.HostMark))
						{
							circularColumnConfigData3.HostMark = string_3;
						}
						ColumnDetailingSaveResult columnDetailingSaveResult = ColumnDetailingDatabase.apnsVwNiSoo(text, list, circularColumnConfigData3.HostMark, "", "", ColumnDetailingDatabase.ShQsVgTleiS(circularColumnConfigData3), null, 0, bool_0: true);
						ColumnDetailingDatabase.Cc7sVIO8yUg(text, new string[1] { text3 }, columnDetailingSaveResult.GroupGuid);
						return circularColumnConfigData3;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static bool LbOsLTJFNsH(string string_2, string string_3, IEnumerable<Element> ienumerable_0 = null)
	{
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			object obj2;
			if (text != null)
			{
				List<string> list = ColumnDetailingDatabase.YALsVPtn5JM("CCOL_MARK", string_3, ienumerable_0);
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
				if (string.IsNullOrWhiteSpace(string_3) || ColumnDetailingDatabase.cFEsVykKQF4(text, string_3, "ccol_header") == null)
				{
					string text2 = "CIRC_FILE:" + TsKsLRAksND(string_3);
					if (!ColumnDetailingDatabase.slZsVf4727t(text, new string[1] { text2 }))
					{
						return File.Exists(QGKsLPBEQl0(string_2, string_3));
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

	public static bool Wx6sL3Xe3oC(string string_2, string string_3, IEnumerable<Element> ienumerable_0 = null)
	{
		bool result = false;
		try
		{
			string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
			if (text != null)
			{
				List<string> ireadOnlyList_ = ColumnDetailingDatabase.YALsVPtn5JM("CCOL_MARK", string_3, ienumerable_0);
				string text2 = "CIRC_FILE:" + TsKsLRAksND(string_3);
				ColumnDetailingDatabase.Cc7sVIO8yUg(text, new string[1] { text2 }, null);
				if (ColumnDetailingDatabase.uLisV6BAJua(text, ireadOnlyList_) > 0)
				{
					result = true;
				}
			}
			string path = QGKsLPBEQl0(string_2, string_3);
			if (File.Exists(path))
			{
				File.Delete(path);
				result = true;
			}
		}
		catch
		{
		}
		return result;
	}

	public static int PVdsLZVaLHA(string string_2)
	{
		if (!string.IsNullOrWhiteSpace(string_2) && Directory.Exists(string_2))
		{
			int num = 0;
			try
			{
				string text = ColumnDetailingDatabase.JbmsVTKSJ0G(string_2);
				if (text != null)
				{
					foreach (string item in ColumnDetailingDatabase.YGvsVSOBVij(text, "ccol_header"))
					{
						num += ColumnDetailingDatabase.H1msVruAOxB(text, item);
					}
				}
				string[] files = Directory.GetFiles(string_2, "*.circularcolumncfg");
				List<string> list = new List<string>();
				string[] array = files;
				foreach (string path in array)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
					list.Add("CIRC_FILE:" + TsKsLRAksND(fileNameWithoutExtension));
					File.Delete(path);
					num++;
				}
				if (text != null && list.Count > 0)
				{
					ColumnDetailingDatabase.Cc7sVIO8yUg(text, list, null);
				}
			}
			catch
			{
			}
			return num;
		}
		return 0;
	}

	private static string QGKsLPBEQl0(object object_1, string string_2)
	{
		return Path.Combine((string)(object_1 ?? ""), TsKsLRAksND(string_2) + ".circularcolumncfg");
	}

	private static string TsKsLRAksND(string string_2)
	{
		return ColumnDetailingDatabase.RIGsVR1d5N3(string.IsNullOrWhiteSpace(string_2) ? "CircularColumn" : string_2);
	}

	static CircularColumnConfigRepository()
	{
		u7rsLJCoS8B = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
		l7QsLDlbOSg = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "CircularColumnDetailing");
		tXvsLblr51a = Path.Combine(l7QsLDlbOSg, "settings.json");
	}

	internal static bool joCWDowUsHkcj5PTU75r()
	{
		return zyxrjDwUn6B1te0Fj0d8 == null;
	}
}

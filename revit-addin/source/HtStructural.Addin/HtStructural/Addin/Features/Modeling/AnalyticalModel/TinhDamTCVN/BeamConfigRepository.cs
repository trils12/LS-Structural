using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using Autodesk.Revit.DB;
using HtStructural.Addin.Core.Storage.BeamRebarDb;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class BeamConfigRepository
{
	public sealed class ALB65J3susP96QxLZqX2
	{
		[CompilerGenerated]
		private string VJS3s1UwUFq;

		[CompilerGenerated]
		private string hFa3s7Hm6Rh;

		[CompilerGenerated]
		private string YGF3sO8VxQh;

		[CompilerGenerated]
		private int iUK3sqX8iT2;

		[CompilerGenerated]
		private int Ote3sgwTdUs;

		[CompilerGenerated]
		private string WeD3saSsiyq;

		[CompilerGenerated]
		private string E3u3sK2HEDN;

		[CompilerGenerated]
		private string DgC3sEWYWK6;

		internal static object RxmM5Sr5CJFX7AJDj9Te;

		public string DbPath
		{
			[CompilerGenerated]
			get
			{
				return VJS3s1UwUFq;
			}
			[CompilerGenerated]
			set
			{
				VJS3s1UwUFq = value;
			}
		}

		public string GroupGuid
		{
			[CompilerGenerated]
			get
			{
				return hFa3s7Hm6Rh;
			}
			[CompilerGenerated]
			set
			{
				hFa3s7Hm6Rh = value;
			}
		}

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return YGF3sO8VxQh;
			}
			[CompilerGenerated]
			set
			{
				YGF3sO8VxQh = value;
			}
		}

		public int DesignRev
		{
			[CompilerGenerated]
			get
			{
				return iUK3sqX8iT2;
			}
			[CompilerGenerated]
			set
			{
				iUK3sqX8iT2 = value;
			}
		}

		public int BasedOnDesignRev
		{
			[CompilerGenerated]
			get
			{
				return Ote3sgwTdUs;
			}
			[CompilerGenerated]
			set
			{
				Ote3sgwTdUs = value;
			}
		}

		public string Source
		{
			[CompilerGenerated]
			get
			{
				return WeD3saSsiyq;
			}
			[CompilerGenerated]
			set
			{
				WeD3saSsiyq = value;
			}
		}

		public string UpdatedUtc
		{
			[CompilerGenerated]
			get
			{
				return E3u3sK2HEDN;
			}
			[CompilerGenerated]
			set
			{
				E3u3sK2HEDN = value;
			}
		}

		public string UpdatedBy
		{
			[CompilerGenerated]
			get
			{
				return DgC3sEWYWK6;
			}
			[CompilerGenerated]
			set
			{
				DgC3sEWYWK6 = value;
			}
		}

		internal static bool BeZu6ur5iT7vE7ZAklwq()
		{
			return RxmM5Sr5CJFX7AJDj9Te == null;
		}
	}

	public class BeamConfigData
	{
		internal static object kB60Hqr5laNA0JmbYwJH;

		public DateTime LastSaved { get; set; } = DateTime.Now;

		public string ProjectName { get; set; }

		public string LevelName { get; set; }

		public string BeamMark { get; set; }

		public string UniqueId { get; set; }

		public string ConfigFilePath { get; set; }

		public int SpanCount { get; set; }

		public double BeamWidth { get; set; }

		public double BeamHeight { get; set; }

		public double Cover { get; set; }

		public Dictionary<int, int> ManualSpanMap { get; set; } = new Dictionary<int, int>();

		public bool RebarInRevitSpace { get; set; }

		public List<SpanConfigData> Spans { get; set; } = new List<SpanConfigData>();

		public List<RebarSetModel> RebarSets { get; set; } = new List<RebarSetModel>();

		public List<BeamStructuralStirrupModel> StructuralStirrups { get; set; } = new List<BeamStructuralStirrupModel>();

		public List<SecondaryBeamInfo> SecondaryBeams { get; set; } = new List<SecondaryBeamInfo>();

		public List<double> MergedSupportParams { get; set; } = new List<double>();

		public double SideBarMinHeight { get; set; } = 450.0;

		public int SideBarDiameter { get; set; } = 12;

		public int SideBarLayers { get; set; }

		public double SideBarAnchor { get; set; } = 200.0;

		public bool SideBarContinuous { get; set; } = true;

		public string SideBarTieDiameter { get; set; } = "D8";

		public double SideBarTieSpacing { get; set; } = 300.0;

		public string SideBarTieSelectedHook { get; set; } = "";

		public BeamDetailingSettings GeneralSettings { get; set; }

		internal static bool YagkoRr5MeK11si4Gh0L()
		{
			return kB60Hqr5laNA0JmbYwJH == null;
		}
	}

	public class VirtualSupportConfigData
	{
		internal static object jCalGnr5xtsjNnniEmi7;

		public double DistanceFromStart { get; set; }

		public double PosX { get; set; }

		public double PosY { get; set; }

		public double PosZ { get; set; }

		public double WidthBefore { get; set; }

		public double HeightBefore { get; set; }

		public double WidthAfter { get; set; }

		public double HeightAfter { get; set; }

		public double SupportWidth { get; set; }

		internal static bool bWnBPlr5m0U6Y1cqBjFc()
		{
			return jCalGnr5xtsjNnniEmi7 == null;
		}
	}

	public class SpanConfigData
	{
		private static object KQVZ6Or5NbQhbTUUmlsd;

		public int Index { get; set; }

		public double Length { get; set; }

		public double Width { get; set; }

		public double Height { get; set; }

		public double LeftSupportWidth { get; set; }

		public double RightSupportWidth { get; set; }

		public double LeftSupportHeight { get; set; }

		public double RightSupportHeight { get; set; }

		public double X1 { get; set; }

		public double Y1 { get; set; }

		public double X2 { get; set; }

		public double Y2 { get; set; }

		public List<VirtualSupportConfigData> VirtualSupports { get; set; } = new List<VirtualSupportConfigData>();

		internal static bool Onbrftr5csH3VPvwtpDA()
		{
			return KQVZ6Or5NbQhbTUUmlsd == null;
		}
	}

	private static readonly HashSet<string> tiInz1sFovX;

	private static string mFFnz79WkcQ;

	private static DateTime jkInzOlMrYL;

	private static readonly string XmQnzqlh3mA;

	private static readonly string Cf8nzg7iiwD;

	private static readonly string sYSnza07odi;

	[CompilerGenerated]
	private static readonly Dictionary<string, BeamConfigData> XQBnzKx14iG;

	[CompilerGenerated]
	private static List<object> T8DnzEEu3hp;

	internal static object Hne9pYwsrbSQa6V98veh;

	public static Dictionary<string, BeamConfigData> InMemoryConfigs
	{
		[CompilerGenerated]
		get
		{
			return XQBnzKx14iG;
		}
	}

	public static List<object> SharedDetailingGroups
	{
		[CompilerGenerated]
		get
		{
			return T8DnzEEu3hp;
		}
		[CompilerGenerated]
		set
		{
			T8DnzEEu3hp = value;
		}
	}

	public static string qsFnzsnElEu(string string_4 = null)
	{
		string text = null;
		if (!string.IsNullOrWhiteSpace(string_4))
		{
			try
			{
				if (!Directory.Exists(string_4))
				{
					Directory.CreateDirectory(string_4);
				}
			}
			catch
			{
			}
		}
		if (string.IsNullOrWhiteSpace(string_4) || !Directory.Exists(string_4))
		{
			string text2 = xnynzv35fun()?.ConfigFolderPath;
			if (!string.IsNullOrWhiteSpace(text2) && Directory.Exists(text2))
			{
				text = text2;
			}
		}
		else
		{
			text = string_4;
		}
		if (text == null)
		{
			return null;
		}
		try
		{
			return Path.Combine(Path.GetFullPath(text).TrimEnd('\\', '/'), "HtBeamRebar.htrebar");
		}
		catch
		{
			return null;
		}
	}

	public static void AQtnzHqhljH(string string_4, BeamConfigData beamConfigData_0, string string_5, string string_6, IEnumerable<Element> ienumerable_0 = null)
	{
		if (beamConfigData_0 == null)
		{
			return;
		}
		try
		{
			if (!string.IsNullOrEmpty(string_5))
			{
				beamConfigData_0.BeamMark = string_5;
			}
			beamConfigData_0.UniqueId = string_4;
			beamConfigData_0.LastSaved = DateTime.Now;
			object obj;
			if (ienumerable_0 != null)
			{
				obj = ienumerable_0.Where((Element e) => e?.IsValidObject ?? false).ToList();
				if (obj != null)
				{
					goto IL_0048;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<Element>();
			goto IL_0048;
			IL_0048:
			List<Element> list = (List<Element>)obj;
			List<string> list2 = C9QnzZjMvJv(string_4, list);
			if (list2.Count == 0)
			{
				return;
			}
			string text = qsFnzsnElEu(string_6);
			if (text != null)
			{
				Element? element = list.FirstOrDefault();
				string levelName = GetLevelName(element);
				string string_7 = eBGnzPPdGLC(element);
				LayerRowsWriteCallback e33SgLsJ7MQBu5BMGOkV_ = BeamConfigSqlMapper.EWhntAy9vGD(beamConfigData_0);
				BeamLayerState beamLayerState = BeamLayerDatabase.rwbsJ4bs5l3(text, list2);
				if (beamLayerState != null)
				{
					BeamLayerDatabase.jyasDU6na1e(text, beamLayerState.GroupGuid);
				}
				int? nullable_ = ((beamLayerState != null && beamLayerState.Detailing == null) ? BeamLayerDatabase.i8LsDLICCPy(text, beamLayerState.GroupGuid) : ((int?)null));
				BeamDetailingSaveResult beamDetailingSaveResult2 = BeamLayerDatabase.P3bsJd82drB(text, list2, beamConfigData_0.BeamMark, levelName, string_7, e33SgLsJ7MQBu5BMGOkV_, null, nullable_, bool_0: true);
				if (beamDetailingSaveResult2.Status == DetailingSaveStatus.Conflict)
				{
					if (MessageBox.Show($"Cau hinh dam {beamConfigData_0.BeamMark} da duoc cap nhat o phien khac\n(boi {beamDetailingSaveResult2.CurrentUpdatedBy}, luc {ok7nzJpZj8s(beamDetailingSaveResult2.CurrentUpdatedUtc)}).\n\n" + "Yes: Ghi de bang cau hinh hien tai (ban cua phien kia se MAT)\nNo: Khong luu, giu ban trong CSDL (chon lai dam de nap ban moi)", "Xung dot cau hinh dam", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
					{
						tiInz1sFovX.Add(LS2nzRP3edD(text, beamDetailingSaveResult2.GroupGuid));
					}
					else
					{
						BeamLayerDatabase.P3bsJd82drB(text, list2, beamConfigData_0.BeamMark, levelName, string_7, e33SgLsJ7MQBu5BMGOkV_, null, nullable_, bool_0: true);
					}
				}
			}
			else
			{
				T7inzDtP9Ef("Chua chon thu muc cau hinh dam.\nCau hinh dam chua duoc luu vao CSDL.");
			}
		}
		catch (Exception ex)
		{
			T7inzDtP9Ef("Loi luu cau hinh dam " + beamConfigData_0?.BeamMark + " vao CSDL:\n" + ex.Message);
		}
	}

	public static int oqxnzU7thhb(IEnumerable<Element> ienumerable_0, BeamConfigData beamConfigData_0, string string_4, string string_5, object object_1, string string_6 = null, string string_7 = null)
	{
		object obj;
		if (beamConfigData_0 != null)
		{
			if (ienumerable_0 != null)
			{
				obj = ienumerable_0.Where((Element e) => e?.IsValidObject ?? false).ToList();
				if (obj != null)
				{
					goto IL_0028;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<Element>();
			goto IL_0028;
		}
		throw new ArgumentNullException("config");
		IL_0028:
		List<Element> list = (List<Element>)obj;
		List<string> list2 = C9QnzZjMvJv(null, list);
		if (list2.Count != 0)
		{
			string text = qsFnzsnElEu(string_5);
			if (text != null)
			{
				if (!string.IsNullOrEmpty(string_4))
				{
					beamConfigData_0.BeamMark = string_4;
				}
				beamConfigData_0.LastSaved = DateTime.Now;
				beamConfigData_0.UniqueId = list2.First();
				Element? element = list.FirstOrDefault();
				string levelName = GetLevelName(element);
				string string_8 = eBGnzPPdGLC(element);
				int num = BeamLayerDatabase.JWGsJYhmFoh(text, list2, beamConfigData_0.BeamMark, levelName, string_8, object_1, string_6, string_7, BeamConfigSqlMapper.EWhntAy9vGD(beamConfigData_0));
				try
				{
					BeamLayerState beamLayerState = BeamLayerDatabase.rwbsJ4bs5l3(text, list2);
					BeamConfigData beamConfigData = yvynzxDnGMg((beamLayerState?.Detailing == null) ? null : BeamLayerDatabase.HlxsJk2GFih(text, beamLayerState.GroupGuid, "DETAILING", BeamConfigSqlMapper.jVxntYhukod), beamConfigData_0);
					BeamDetailingSaveResult beamDetailingSaveResult2 = BeamLayerDatabase.P3bsJd82drB(text, list2, beamConfigData.BeamMark, levelName, string_8, BeamConfigSqlMapper.EWhntAy9vGD(beamConfigData), null, num, bool_0: true);
					BeamLayerDatabase.zXlsDCDumDG(text, beamDetailingSaveResult2.GroupGuid, beamDetailingSaveResult2.NewRev);
				}
				catch (Exception)
				{
				}
				{
					foreach (string item in list2)
					{
						XQBnzKx14iG[item] = beamConfigData_0;
					}
					return num;
				}
			}
			throw new InvalidOperationException("Chua chon thu muc cau hinh dam - khong the luu ket qua thiet ke vao CSDL.");
		}
		throw new InvalidOperationException("Khong co dam Revit hop le de luu thiet ke.");
	}

	public static int sHKnzLONQM0(IEnumerable<Element> ienumerable_0, string string_4, string string_5, string string_6, object object_1, string string_7 = null, string string_8 = null)
	{
		BeamConfigData beamConfigData = JsonSerializerHelper.cGBnYC0I6N9<BeamConfigData>(string_4);
		if (beamConfigData == null)
		{
			throw new InvalidOperationException("Khong chuyen duoc du lieu thiet ke sang dinh dang tool ve thep.");
		}
		return oqxnzU7thhb(ienumerable_0, beamConfigData, string_5, string_6, object_1, string_7, string_8);
	}

	public static BeamConfigData yyenzC66aJr(Element element_0, string string_4, string string_5 = null, IEnumerable<string> ienumerable_0 = null, string string_6 = null)
	{
		try
		{
			string text = ((!string.IsNullOrEmpty(string_4)) ? string_4 : element_0?.UniqueId);
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = qsFnzsnElEu(string_6);
				if (text2 != null)
				{
					BeamLayerState beamLayerState = BeamLayerDatabase.rwbsJ4bs5l3(text2, new string[1] { text });
					if (beamLayerState == null)
					{
						return peXnzcDTtgV(text2, element_0, text, string_5, ienumerable_0);
					}
					return W5Jnz3yXO9S(text2, beamLayerState, text);
				}
				return null;
			}
			return null;
		}
		catch (Exception ex)
		{
			T7inzDtP9Ef("Loi doc cau hinh dam " + string_5 + " tu CSDL:\n" + ex.Message);
			return null;
		}
	}

	public static bool rATnziEQCpF(IEnumerable<string> ienumerable_0, string string_4, string string_5, out bool bool_0)
	{
		bool_0 = false;
		try
		{
			List<string> list = C9QnzZjMvJv(null, null, ienumerable_0);
			if (list.Count != 0)
			{
				string text = qsFnzsnElEu(string_5);
				if (text != null)
				{
					BeamLayerState beamLayerState = BeamLayerDatabase.rwbsJ4bs5l3(text, list);
					if (beamLayerState == null)
					{
						List<string> ienumerable_1 = WsZnzT5Qmxd(list, string_4, Path.GetDirectoryName(text));
						bool_0 = BeamLayerDatabase.Sw3sDnwroPV(text, ienumerable_1);
						return false;
					}
					bool_0 = true;
					return beamLayerState.HasAnyLayer;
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

	public static List<string> akqnzeAgOuc(string string_4, string string_5)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_4))
			{
				string text = qsFnzsnElEu(string_5);
				if (text != null)
				{
					BeamLayerState beamLayerState = BeamLayerDatabase.rwbsJ4bs5l3(text, new string[1] { string_4 });
					return (beamLayerState != null) ? BeamLayerDatabase.pxDsJFORVaX(text, beamLayerState.GroupGuid) : new List<string>();
				}
				return new List<string>();
			}
			return new List<string>();
		}
		catch (Exception)
		{
			return new List<string>();
		}
	}

	public static ALB65J3susP96QxLZqX2 d3BnzllEtQ8(IEnumerable<string> ienumerable_0, string string_4)
	{
		try
		{
			string text = qsFnzsnElEu(string_4);
			if (text != null)
			{
				BeamLayerState beamLayerState = BeamLayerDatabase.rwbsJ4bs5l3(text, C9QnzZjMvJv(null, null, ienumerable_0));
				if (beamLayerState == null || !beamLayerState.IsDesignStale)
				{
					return null;
				}
				return new ALB65J3susP96QxLZqX2
				{
					DbPath = text,
					GroupGuid = beamLayerState.GroupGuid,
					Mark = beamLayerState.Mark,
					DesignRev = beamLayerState.Design.Rev,
					BasedOnDesignRev = beamLayerState.Detailing.BasedOnDesignRev,
					Source = beamLayerState.Design.Source,
					UpdatedUtc = beamLayerState.Design.UpdatedUtc,
					UpdatedBy = beamLayerState.Design.UpdatedBy
				};
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static bool yEOnzMimAuF(ALB65J3susP96QxLZqX2 alb65J3susP96QxLZqX2_0)
	{
		if (alb65J3susP96QxLZqX2_0 == null)
		{
			return false;
		}
		try
		{
			BeamLayerState beamLayerState = BeamLayerDatabase.LB3sJolaQ7F(alb65J3susP96QxLZqX2_0.DbPath, alb65J3susP96QxLZqX2_0.GroupGuid);
			if (beamLayerState?.Design == null)
			{
				return false;
			}
			BeamConfigData beamConfigData = BeamLayerDatabase.HlxsJk2GFih(alb65J3susP96QxLZqX2_0.DbPath, alb65J3susP96QxLZqX2_0.GroupGuid, "DESIGN", BeamConfigSqlMapper.jVxntYhukod);
			BeamConfigData beamConfigData_ = ((beamLayerState.Detailing != null) ? BeamLayerDatabase.HlxsJk2GFih(alb65J3susP96QxLZqX2_0.DbPath, alb65J3susP96QxLZqX2_0.GroupGuid, "DETAILING", BeamConfigSqlMapper.jVxntYhukod) : null);
			if (beamConfigData == null)
			{
				return false;
			}
			BeamConfigData beamConfigData2 = yvynzxDnGMg(beamConfigData_, beamConfigData);
			List<string> list = BeamLayerDatabase.pxDsJFORVaX(alb65J3susP96QxLZqX2_0.DbPath, alb65J3susP96QxLZqX2_0.GroupGuid);
			List<string> ienumerable_ = ((list.Count <= 0) ? new List<string> { beamConfigData2.UniqueId } : new List<string> { list[0] });
			BeamDetailingSaveResult beamDetailingSaveResult2 = BeamLayerDatabase.P3bsJd82drB(alb65J3susP96QxLZqX2_0.DbPath, ienumerable_, beamConfigData2.BeamMark, null, null, BeamConfigSqlMapper.EWhntAy9vGD(beamConfigData2), null, beamLayerState.Design.Rev, bool_0: true);
			BeamLayerDatabase.zXlsDCDumDG(alb65J3susP96QxLZqX2_0.DbPath, beamDetailingSaveResult2.GroupGuid, beamDetailingSaveResult2.NewRev);
			return true;
		}
		catch (Exception ex)
		{
			T7inzDtP9Ef("Loi cap nhat thep tu thiet ke cho dam " + alb65J3susP96QxLZqX2_0.Mark + ":\n" + ex.Message);
			return false;
		}
	}

	public static void tGDnz9kBVee(ALB65J3susP96QxLZqX2 alb65J3susP96QxLZqX2_0)
	{
		if (alb65J3susP96QxLZqX2_0 != null)
		{
			try
			{
				BeamLayerDatabase.TuCsJpy2mds(alb65J3susP96QxLZqX2_0.DbPath, alb65J3susP96QxLZqX2_0.GroupGuid, alb65J3susP96QxLZqX2_0.DesignRev);
			}
			catch (Exception ex)
			{
				T7inzDtP9Ef("Loi danh dau thiet ke cho dam " + alb65J3susP96QxLZqX2_0.Mark + ":\n" + ex.Message);
			}
		}
	}

	public static BeamConfigData yvynzxDnGMg(BeamConfigData beamConfigData_0, BeamConfigData beamConfigData_1)
	{
		if (beamConfigData_0 != null)
		{
			int num = beamConfigData_1.Spans?.Count ?? beamConfigData_1.SpanCount;
			int num2 = beamConfigData_0.Spans?.Count ?? beamConfigData_0.SpanCount;
			bool flag = num > 0 && num == num2;
			beamConfigData_1.BeamMark = (string.IsNullOrEmpty(beamConfigData_1.BeamMark) ? beamConfigData_0.BeamMark : beamConfigData_1.BeamMark);
			if (((beamConfigData_1.SecondaryBeams == null || beamConfigData_1.SecondaryBeams.Count == 0) & flag) && beamConfigData_0.SecondaryBeams != null)
			{
				beamConfigData_1.SecondaryBeams = beamConfigData_0.SecondaryBeams;
			}
			if (((beamConfigData_1.MergedSupportParams == null || beamConfigData_1.MergedSupportParams.Count == 0) & flag) && beamConfigData_0.MergedSupportParams != null)
			{
				beamConfigData_1.MergedSupportParams = beamConfigData_0.MergedSupportParams;
			}
			beamConfigData_1.SideBarMinHeight = beamConfigData_0.SideBarMinHeight;
			beamConfigData_1.SideBarDiameter = beamConfigData_0.SideBarDiameter;
			beamConfigData_1.SideBarLayers = beamConfigData_0.SideBarLayers;
			beamConfigData_1.SideBarAnchor = beamConfigData_0.SideBarAnchor;
			beamConfigData_1.SideBarContinuous = beamConfigData_0.SideBarContinuous;
			beamConfigData_1.SideBarTieDiameter = beamConfigData_0.SideBarTieDiameter;
			beamConfigData_1.SideBarTieSpacing = beamConfigData_0.SideBarTieSpacing;
			beamConfigData_1.SideBarTieSelectedHook = beamConfigData_0.SideBarTieSelectedHook;
			if (!(beamConfigData_0.Cover <= 0.0))
			{
				beamConfigData_1.Cover = beamConfigData_0.Cover;
			}
			beamConfigData_1.GeneralSettings = beamConfigData_0.GeneralSettings ?? beamConfigData_1.GeneralSettings;
			if (!beamConfigData_1.RebarInRevitSpace && (beamConfigData_1.ManualSpanMap == null || beamConfigData_1.ManualSpanMap.Count == 0) && beamConfigData_0.ManualSpanMap != null)
			{
				beamConfigData_1.ManualSpanMap = beamConfigData_0.ManualSpanMap;
			}
			if ((beamConfigData_1.StructuralStirrups == null || beamConfigData_1.StructuralStirrups.Count == 0) && beamConfigData_0.StructuralStirrups != null)
			{
				beamConfigData_1.StructuralStirrups = beamConfigData_0.StructuralStirrups;
			}
		}
		beamConfigData_1.LastSaved = DateTime.Now;
		return beamConfigData_1;
	}

	public static void LPynzmp9JMJ(IEnumerable<string> ienumerable_0, string string_4)
	{
		try
		{
			string text = qsFnzsnElEu(string_4);
			if (text != null)
			{
				BeamLayerState beamLayerState = BeamLayerDatabase.rwbsJ4bs5l3(text, C9QnzZjMvJv(null, null, ienumerable_0));
				if (beamLayerState != null)
				{
					BeamLayerDatabase.VZOsDH1Tk9b(text, beamLayerState);
					tiInz1sFovX.Remove(LS2nzRP3edD(text, beamLayerState.GroupGuid));
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static int DeleteBeamConfig(IEnumerable<string> uniqueIds, string customFolderPath, bool design = true, bool detailing = true, string beamMark = null)
	{
		try
		{
			List<string> list = C9QnzZjMvJv(null, null, uniqueIds);
			foreach (string item in list)
			{
				XQBnzKx14iG.Remove(item);
			}
			string text = qsFnzsnElEu(customFolderPath);
			if (text == null || list.Count == 0)
			{
				return 0;
			}
			int result = BeamLayerDatabase.KM2sJtyIOFZ(text, list, design, detailing, beamMark);
			BeamLayerDatabase.k4hsDsGvChq(object_2: BeamLayerDatabase.rwbsJ4bs5l3(text, list)?.GroupGuid, string_0: text, ienumerable_0: WsZnzT5Qmxd(list, beamMark, Path.GetDirectoryName(text)));
			return result;
		}
		catch (Exception ex)
		{
			T7inzDtP9Ef("Loi xoa cau hinh dam trong CSDL:\n" + ex.Message);
			return 0;
		}
	}

	public static void uKcnzjmbjvF(object object_1, string string_4)
	{
		try
		{
			if (object_1 != null && !string.IsNullOrEmpty(string_4) && Directory.Exists(string_4))
			{
				string text = qsFnzsnElEu(string_4);
				if (text != null)
				{
					BeamLayerDatabase.hlGsDV5Z0Vp(text, SqliteSchemaHelper.RYPsDwTCwXi(object_1));
				}
			}
		}
		catch (Exception ex)
		{
			T7inzDtP9Ef("Loi luu cai dat chung vao CSDL:\n" + ex.Message);
		}
	}

	public static BeamDetailingSettings HVMnzNl4VFp(string string_4)
	{
		try
		{
			if (string.IsNullOrEmpty(string_4) || !Directory.Exists(string_4))
			{
				return null;
			}
			string text = qsFnzsnElEu(string_4);
			if (text == null)
			{
				return null;
			}
			Dictionary<string, string> dictionary = BeamLayerDatabase.HITsJzty310(text);
			if (dictionary.Count <= 0)
			{
				BeamDetailingSettings beamDetailingSettings = iBinzhiUkrO(string_4);
				if (beamDetailingSettings != null)
				{
					BeamLayerDatabase.hlGsDV5Z0Vp(text, SqliteSchemaHelper.RYPsDwTCwXi(beamDetailingSettings));
				}
				return beamDetailingSettings;
			}
			BeamDetailingSettings beamDetailingSettings2 = new BeamDetailingSettings();
			SqliteSchemaHelper.dcCsDQwsyxA(beamDetailingSettings2, dictionary);
			beamDetailingSettings2.EnsureAnchorMatrixDefaultVersion();
			return beamDetailingSettings2;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static BeamConfigData peXnzcDTtgV(string string_4, Element element_0, string string_5, string string_6, IEnumerable<string> ienumerable_0)
	{
		string directoryName = Path.GetDirectoryName(string_4);
		List<string> ienumerable_1 = WsZnzT5Qmxd(new List<string> { string_5 }, string_6, directoryName);
		if (!BeamLayerDatabase.Sw3sDnwroPV(string_4, ienumerable_1))
		{
			BeamConfigData beamConfigData = null;
			try
			{
				beamConfigData = NG2nzWfD18W(null, string_5, string_6, ienumerable_0, directoryName);
			}
			catch (Exception)
			{
			}
			if (beamConfigData != null)
			{
				string string_7 = (string.IsNullOrEmpty(beamConfigData.BeamMark) ? string_6 : beamConfigData.BeamMark);
				string levelName = GetLevelName(element_0);
				string string_8 = eBGnzPPdGLC(element_0);
				string[] ienumerable_2 = new string[1] { string_5 };
				LayerRowsWriteCallback e33SgLsJ7MQBu5BMGOkV_ = BeamConfigSqlMapper.EWhntAy9vGD(beamConfigData);
				string object_;
				if (!beamConfigData.RebarInRevitSpace)
				{
					BeamLayerDatabase.JWGsJYhmFoh(string_4, ienumerable_2, string_7, levelName, string_8, "LEGACY", null, null, e33SgLsJ7MQBu5BMGOkV_);
					object_ = BeamLayerDatabase.rwbsJ4bs5l3(string_4, ienumerable_2)?.GroupGuid;
				}
				else
				{
					object_ = BeamLayerDatabase.P3bsJd82drB(string_4, ienumerable_2, string_7, levelName, string_8, e33SgLsJ7MQBu5BMGOkV_, null, null, bool_0: true).GroupGuid;
				}
				BeamLayerDatabase.k4hsDsGvChq(string_4, ienumerable_1, object_);
				beamConfigData.UniqueId = string_5;
				return beamConfigData;
			}
			return null;
		}
		return null;
	}

	private static List<string> WsZnzT5Qmxd(IEnumerable<string> ienumerable_0, string string_4, string string_5)
	{
		List<string> list = new List<string>();
		if (ienumerable_0 != null)
		{
			foreach (string item in ienumerable_0)
			{
				if (!string.IsNullOrEmpty(item))
				{
					list.Add("uid:" + item);
				}
			}
		}
		if (!string.IsNullOrEmpty(string_4))
		{
			string text = doFnz0MGw97(string_4);
			if (!string.IsNullOrEmpty(text) && !string.Equals(text, "Beam", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "Group", StringComparison.OrdinalIgnoreCase))
			{
				list.Add("mark:" + (string_5 ?? "").Trim().TrimEnd('\\', '/').ToLowerInvariant() + "|" + text.ToLowerInvariant());
			}
		}
		return list;
	}

	private static BeamConfigData W5Jnz3yXO9S(string string_4, BeamLayerState beamLayerState_0, string string_5)
	{
		if (beamLayerState_0.IsDesignStale)
		{
			try
			{
				BeamConfigData beamConfigData = BeamLayerDatabase.HlxsJk2GFih(string_4, beamLayerState_0.GroupGuid, "DESIGN", BeamConfigSqlMapper.jVxntYhukod);
				BeamConfigData beamConfigData_ = ((beamLayerState_0.Detailing != null) ? BeamLayerDatabase.HlxsJk2GFih(string_4, beamLayerState_0.GroupGuid, "DETAILING", BeamConfigSqlMapper.jVxntYhukod) : null);
				if (beamConfigData != null)
				{
					BeamConfigData beamConfigData2 = yvynzxDnGMg(beamConfigData_, beamConfigData);
					List<string> list = BeamLayerDatabase.pxDsJFORVaX(string_4, beamLayerState_0.GroupGuid);
					List<string> ienumerable_ = ((list.Count <= 0) ? new List<string> { string_5 } : new List<string> { list[0] });
					BeamDetailingSaveResult beamDetailingSaveResult2 = BeamLayerDatabase.P3bsJd82drB(string_4, ienumerable_, beamConfigData2.BeamMark, null, null, BeamConfigSqlMapper.EWhntAy9vGD(beamConfigData2), null, beamLayerState_0.Design.Rev, bool_0: true);
					BeamLayerDatabase.zXlsDCDumDG(string_4, beamDetailingSaveResult2.GroupGuid, beamDetailingSaveResult2.NewRev);
					beamConfigData2.UniqueId = string_5;
					if (string.IsNullOrEmpty(beamConfigData2.BeamMark))
					{
						beamConfigData2.BeamMark = beamLayerState_0.Mark;
					}
					return beamConfigData2;
				}
			}
			catch
			{
			}
		}
		string text;
		if (beamLayerState_0.Detailing != null)
		{
			text = "DETAILING";
		}
		else
		{
			text = ((beamLayerState_0.Design == null) ? null : "DESIGN");
		}
		if (text != null)
		{
			BeamConfigData beamConfigData3 = BeamLayerDatabase.HlxsJk2GFih(string_4, beamLayerState_0.GroupGuid, text, BeamConfigSqlMapper.jVxntYhukod);
			if (beamConfigData3 == null)
			{
				return null;
			}
			beamConfigData3.UniqueId = string_5;
			if (string.IsNullOrEmpty(beamConfigData3.BeamMark))
			{
				beamConfigData3.BeamMark = beamLayerState_0.Mark;
			}
			return beamConfigData3;
		}
		return null;
	}

	private static List<string> C9QnzZjMvJv(string string_4, IEnumerable<Element> ienumerable_0, IEnumerable<string> ienumerable_1 = null)
	{
		List<string> GZk3soNenkt = new List<string>();
		if (ienumerable_0 != null)
		{
			foreach (Element item in ienumerable_0)
			{
				try
				{
					v6knz5YkyRL(item?.UniqueId);
				}
				catch
				{
				}
			}
		}
		v6knz5YkyRL(string_4);
		if (ienumerable_1 != null)
		{
			foreach (string item2 in ienumerable_1)
			{
				v6knz5YkyRL(item2);
			}
		}
		return GZk3soNenkt;
		void v6knz5YkyRL(string text)
		{
			if (!string.IsNullOrWhiteSpace(text) && !GZk3soNenkt.Contains(text, StringComparer.OrdinalIgnoreCase))
			{
				GZk3soNenkt.Add(text);
			}
		}
	}

	private static string GetLevelName(Element e)
	{
		if (e != null)
		{
			try
			{
				Document document = e.Document;
				if (e.LevelId != null && e.LevelId != ElementId.InvalidElementId && document.GetElement(e.LevelId) is Level { Name: var name })
				{
					return name;
				}
				ElementId elementId = e.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId();
				if (elementId != null && elementId != ElementId.InvalidElementId && document.GetElement(elementId) is Level { Name: var name2 })
				{
					return name2;
				}
			}
			catch
			{
			}
			return null;
		}
		return null;
	}

	private static string eBGnzPPdGLC(Element element_0)
	{
		try
		{
			return element_0?.Document?.Title;
		}
		catch
		{
			return null;
		}
	}

	private static string LS2nzRP3edD(string string_4, string string_5)
	{
		return string_4 + "|" + string_5;
	}

	private static string ok7nzJpZj8s(string string_4)
	{
		if (DateTime.TryParse(string_4, null, DateTimeStyles.RoundtripKind, out var result))
		{
			return result.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
		}
		return string_4 ?? "?";
	}

	private static void T7inzDtP9Ef(string string_4)
	{
		if (!(string_4 == mFFnz79WkcQ) || !((DateTime.Now - jkInzOlMrYL).TotalSeconds < 60.0))
		{
			mFFnz79WkcQ = string_4;
			jkInzOlMrYL = DateTime.Now;
			try
			{
				MessageBox.Show(string_4, "Luu cau hinh dam", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			catch
			{
			}
		}
	}

	public static void c3enzbkihmH(BeamDetailingSettings beamDetailingSettings_0)
	{
		try
		{
			if (!Directory.Exists(XmQnzqlh3mA))
			{
				Directory.CreateDirectory(XmQnzqlh3mA);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(beamDetailingSettings_0);
			File.WriteAllText(Cf8nzg7iiwD, contents);
			if (beamDetailingSettings_0.StoryMappings == null)
			{
				return;
			}
			foreach (StoryMapItem storyMapping in beamDetailingSettings_0.StoryMappings)
			{
				if (string.IsNullOrEmpty(storyMapping.BeamConfigFolderPath) || !Directory.Exists(storyMapping.BeamConfigFolderPath))
				{
					continue;
				}
				try
				{
					Path.Combine(storyMapping.BeamConfigFolderPath, "BeamGeneralSettings.json");
					uKcnzjmbjvF(beamDetailingSettings_0, storyMapping.BeamConfigFolderPath);
					string path = Path.Combine(storyMapping.BeamConfigFolderPath, "settings.json");
					if (File.Exists(path))
					{
						try
						{
							File.Delete(path);
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static BeamDetailingSettings xnynzv35fun()
	{
		try
		{
			if (File.Exists(Cf8nzg7iiwD))
			{
				BeamDetailingSettings? obj = JsonSerializerHelper.cGBnYC0I6N9<BeamDetailingSettings>(File.ReadAllText(Cf8nzg7iiwD)) ?? new BeamDetailingSettings();
				obj.EnsureAnchorMatrixDefaultVersion();
				return obj;
			}
		}
		catch (Exception)
		{
		}
		return new BeamDetailingSettings();
	}

	public static BeamDetailingSettings kWVnzBgmQte()
	{
		return new BeamDetailingSettings();
	}

	internal static void e4XnzGbkL2r(object object_1, string string_4)
	{
		try
		{
			if (string.IsNullOrEmpty(string_4) || !Directory.Exists(string_4))
			{
				return;
			}
			string path = Path.Combine(string_4, "BeamGeneralSettings.json");
			string contents = JsonSerializerHelper.McUnYeWLV6q((BeamDetailingSettings)object_1);
			File.WriteAllText(path, contents);
			string path2 = Path.Combine(string_4, "settings.json");
			if (!File.Exists(path2))
			{
				return;
			}
			try
			{
				File.Delete(path2);
			}
			catch
			{
			}
		}
		catch (Exception)
		{
		}
	}

	internal static BeamDetailingSettings iBinzhiUkrO(string string_4)
	{
		try
		{
			if (string.IsNullOrEmpty(string_4) || !Directory.Exists(string_4))
			{
				return null;
			}
			string path = Path.Combine(string_4, "BeamGeneralSettings.json");
			if (File.Exists(path))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<BeamDetailingSettings>(File.ReadAllText(path));
			}
			string path2 = Path.Combine(string_4, "settings.json");
			if (File.Exists(path2))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<BeamDetailingSettings>(File.ReadAllText(path2));
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static string nujnzwyZb8n(string string_4)
	{
		if (!string.IsNullOrWhiteSpace(string_4))
		{
			string text = Path.GetFileNameWithoutExtension(string_4.Trim());
			if (string.IsNullOrWhiteSpace(text))
			{
				text = string_4.Trim();
			}
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char c in invalidFileNameChars)
			{
				text = text.Replace(c.ToString(), "_");
			}
			return text.Trim();
		}
		return "Project";
	}

	public static string V3unzQ4kWD7(string string_4)
	{
		if (string.IsNullOrWhiteSpace(string_4))
		{
			return "AllLevels";
		}
		string text = string_4.Trim();
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char c in invalidFileNameChars)
		{
			text = text.Replace(c.ToString(), "_");
		}
		return text.Trim();
	}

	public static string lURnz6TM1Wc(string string_4, string string_5)
	{
		string text = nujnzwyZb8n(string_4);
		string text2 = V3unzQ4kWD7(string_5);
		return text + "_" + text2 + "_";
	}

	public static bool eYHnzrkgoUn(string string_4, string string_5, string string_6)
	{
		if (string.IsNullOrWhiteSpace(string_4))
		{
			return false;
		}
		string value = lURnz6TM1Wc(string_5, string_6);
		if (string_4.StartsWith(value, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		string value2 = nujnzwyZb8n(string_5) + "_";
		if (!string_4.StartsWith(value2, StringComparison.OrdinalIgnoreCase))
		{
			int num = 0;
			for (int i = 0; i < string_4.Length; i++)
			{
				if (string_4[i] == '_')
				{
					num++;
				}
			}
			if (num >= 2)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool afQnzX9q1Av(BeamConfigData beamConfigData_0, string string_4, string string_5)
	{
		if (beamConfigData_0 == null)
		{
			return false;
		}
		if (!string.IsNullOrWhiteSpace(beamConfigData_0.ProjectName) && !string.IsNullOrWhiteSpace(string_4))
		{
			string a = nujnzwyZb8n(string_4);
			string b = nujnzwyZb8n(beamConfigData_0.ProjectName);
			if (!string.Equals(a, b, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		if (!string.IsNullOrWhiteSpace(beamConfigData_0.LevelName) && !string.IsNullOrWhiteSpace(string_5))
		{
			string a2 = V3unzQ4kWD7(string_5);
			string b2 = V3unzQ4kWD7(beamConfigData_0.LevelName);
			if (!string.Equals(a2, b2, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		return true;
	}

	private static string doFnz0MGw97(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			return "Beam";
		}
		List<string> values = (from p in string_4.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
			select Regex.Replace(p.Trim(), "\\.\\d+$", "")).Distinct().ToList();
		string text = string.Join(", ", values);
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char c in invalidFileNameChars)
		{
			text = text.Replace(c.ToString(), "");
		}
		return text.Trim();
	}

	public static void iSrnz2GOPFe(string string_4, BeamConfigData beamConfigData_0)
	{
		qsynzftE298(string_4, beamConfigData_0, null);
	}

	public static void qsynzftE298(string string_4, BeamConfigData beamConfigData_0, string string_5)
	{
		lIPnzIDdJXa(string_4, beamConfigData_0, null, string_5);
	}

	public static void lIPnzIDdJXa(string string_4, BeamConfigData beamConfigData_0, string string_5, string string_6)
	{
		AQtnzHqhljH(string_4, beamConfigData_0, string_5, string_6);
	}

	internal static void TV5nzyEx6VM(string string_4, BeamConfigData beamConfigData_0, string string_5, string string_6, IEnumerable<Element> ienumerable_0 = null)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_5) && beamConfigData_0 != null)
			{
				beamConfigData_0.BeamMark = string_5;
			}
			beamConfigData_0.UniqueId = string_4;
			beamConfigData_0.LastSaved = DateTime.Now;
			XQBnzKx14iG[string_4] = beamConfigData_0;
			if (ienumerable_0 != null)
			{
				try
				{
					List<Element> list = ienumerable_0.Where((Element e) => e?.IsValidObject ?? false).ToList();
					if (list.Count > 0)
					{
						string string_7 = JsonSerializerHelper.McUnYeWLV6q(beamConfigData_0);
						BeamRebarElementStorage.TnCeT3Ec4E3(list[0].Document, list, string_7, beamConfigData_0.BeamMark, (!beamConfigData_0.RebarInRevitSpace) ? "TinhDam" : "VeThep", (!beamConfigData_0.RebarInRevitSpace) ? "Designed" : "Detailed");
					}
				}
				catch (Exception)
				{
				}
			}
			string text = doFnz0MGw97(beamConfigData_0.BeamMark);
			string text2 = null;
			bool flag = false;
			if (string.IsNullOrEmpty(string_6) || !Directory.Exists(string_6))
			{
				BeamDetailingSettings beamDetailingSettings = xnynzv35fun();
				if (beamDetailingSettings != null && !string.IsNullOrEmpty(beamDetailingSettings.ConfigFolderPath) && Directory.Exists(beamDetailingSettings.ConfigFolderPath))
				{
					text2 = beamDetailingSettings.ConfigFolderPath;
					flag = true;
				}
			}
			else
			{
				text2 = string_6;
				flag = true;
			}
			if (!flag || string.IsNullOrEmpty(text2))
			{
				return;
			}
			bool flag2;
			string path = ((!(flag2 = string.IsNullOrEmpty(text) || string.Equals(text, "Beam", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "Group", StringComparison.OrdinalIgnoreCase))) ? (text + ".beamcfg") : (text + "_" + string_4 + ".beamcfg"));
			string text3 = Path.Combine(text2, path);
			try
			{
				if (File.Exists(text3))
				{
					BeamConfigData beamConfigData = JsonSerializerHelper.cGBnYC0I6N9<BeamConfigData>(File.ReadAllText(text3));
					if (beamConfigData != null)
					{
						if (!beamConfigData_0.RebarInRevitSpace)
						{
							beamConfigData.RebarSets = ((beamConfigData_0.RebarSets == null) ? new List<RebarSetModel>() : new List<RebarSetModel>(beamConfigData_0.RebarSets));
							if (beamConfigData_0.StructuralStirrups != null && beamConfigData_0.StructuralStirrups.Count > 0)
							{
								beamConfigData.StructuralStirrups = new List<BeamStructuralStirrupModel>(beamConfigData_0.StructuralStirrups);
							}
							beamConfigData.RebarInRevitSpace = false;
							beamConfigData.Spans = ((beamConfigData_0.Spans == null) ? new List<SpanConfigData>() : new List<SpanConfigData>(beamConfigData_0.Spans));
							beamConfigData.SpanCount = beamConfigData.Spans.Count;
							if (beamConfigData_0.SecondaryBeams != null && beamConfigData_0.SecondaryBeams.Count > 0)
							{
								beamConfigData.SecondaryBeams = new List<SecondaryBeamInfo>(beamConfigData_0.SecondaryBeams);
							}
							if (beamConfigData_0.MergedSupportParams != null && beamConfigData_0.MergedSupportParams.Count > 0)
							{
								beamConfigData.MergedSupportParams = new List<double>(beamConfigData_0.MergedSupportParams);
							}
							if (beamConfigData_0.SideBarLayers > 0)
							{
								beamConfigData.SideBarMinHeight = beamConfigData_0.SideBarMinHeight;
								beamConfigData.SideBarDiameter = beamConfigData_0.SideBarDiameter;
								beamConfigData.SideBarLayers = beamConfigData_0.SideBarLayers;
								beamConfigData.SideBarAnchor = beamConfigData_0.SideBarAnchor;
								beamConfigData.SideBarContinuous = beamConfigData_0.SideBarContinuous;
								beamConfigData.SideBarTieDiameter = beamConfigData_0.SideBarTieDiameter;
								beamConfigData.SideBarTieSpacing = beamConfigData_0.SideBarTieSpacing;
								beamConfigData.SideBarTieSelectedHook = beamConfigData_0.SideBarTieSelectedHook;
							}
							if (beamConfigData_0.GeneralSettings != null)
							{
								beamConfigData.GeneralSettings = beamConfigData_0.GeneralSettings;
							}
						}
						else
						{
							beamConfigData.Spans = ((beamConfigData_0.Spans == null) ? new List<SpanConfigData>() : new List<SpanConfigData>(beamConfigData_0.Spans));
							beamConfigData.SpanCount = beamConfigData.Spans.Count;
							beamConfigData.RebarSets = ((beamConfigData_0.RebarSets == null) ? new List<RebarSetModel>() : new List<RebarSetModel>(beamConfigData_0.RebarSets));
							beamConfigData.StructuralStirrups = ((beamConfigData_0.StructuralStirrups == null) ? new List<BeamStructuralStirrupModel>() : new List<BeamStructuralStirrupModel>(beamConfigData_0.StructuralStirrups));
							beamConfigData.RebarInRevitSpace = true;
							if (beamConfigData_0.SecondaryBeams != null)
							{
								beamConfigData.SecondaryBeams = new List<SecondaryBeamInfo>(beamConfigData_0.SecondaryBeams);
							}
							if (beamConfigData_0.MergedSupportParams != null)
							{
								beamConfigData.MergedSupportParams = new List<double>(beamConfigData_0.MergedSupportParams);
							}
							beamConfigData.SideBarMinHeight = beamConfigData_0.SideBarMinHeight;
							beamConfigData.SideBarDiameter = beamConfigData_0.SideBarDiameter;
							beamConfigData.SideBarLayers = beamConfigData_0.SideBarLayers;
							beamConfigData.SideBarAnchor = beamConfigData_0.SideBarAnchor;
							beamConfigData.SideBarContinuous = beamConfigData_0.SideBarContinuous;
							beamConfigData.SideBarTieDiameter = beamConfigData_0.SideBarTieDiameter;
							beamConfigData.SideBarTieSpacing = beamConfigData_0.SideBarTieSpacing;
							beamConfigData.SideBarTieSelectedHook = beamConfigData_0.SideBarTieSelectedHook;
							if (beamConfigData_0.GeneralSettings != null)
							{
								beamConfigData.GeneralSettings = beamConfigData_0.GeneralSettings;
							}
						}
						if (beamConfigData_0.ManualSpanMap != null && beamConfigData_0.ManualSpanMap.Count > 0)
						{
							beamConfigData.ManualSpanMap = beamConfigData_0.ManualSpanMap;
						}
						beamConfigData.BeamMark = beamConfigData_0.BeamMark;
						beamConfigData.UniqueId = string_4;
						beamConfigData.BeamWidth = beamConfigData_0.BeamWidth;
						beamConfigData.BeamHeight = beamConfigData_0.BeamHeight;
						beamConfigData.Cover = beamConfigData_0.Cover;
						beamConfigData.GeneralSettings = beamConfigData_0.GeneralSettings ?? beamConfigData.GeneralSettings;
						beamConfigData.LastSaved = DateTime.Now;
						beamConfigData_0 = beamConfigData;
					}
				}
			}
			catch
			{
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(beamConfigData_0);
			File.WriteAllText(text3, contents);
			if (!flag)
			{
				return;
			}
			try
			{
				string[] files = Directory.GetFiles(text2, "*" + string_4 + "*");
				foreach (string text4 in files)
				{
					if (File.Exists(text4) && !string.Equals(text4, text3, StringComparison.OrdinalIgnoreCase))
					{
						File.Delete(text4);
					}
				}
				if (!flag2 && !string.IsNullOrEmpty(beamConfigData_0.BeamMark))
				{
					string text5 = Regex.Replace(beamConfigData_0.BeamMark.Replace(",", "_").Replace(" ", "").Replace("-", "-"), "_+", "_").Trim('_');
					string text6 = Path.Combine(text2, text5 + ".beamcfg");
					if (File.Exists(text6) && !string.Equals(text6, text3, StringComparison.OrdinalIgnoreCase))
					{
						File.Delete(text6);
					}
				}
			}
			catch
			{
			}
		}
		catch (Exception)
		{
		}
	}

	public static BeamConfigData U4jnzSODuvF(string string_4, string string_5 = null, IEnumerable<string> ienumerable_0 = null, string string_6 = null)
	{
		return yyenzC66aJr(null, string_4, string_5, ienumerable_0, string_6);
	}

	internal static BeamConfigData NG2nzWfD18W(Element element_0, string string_4, string string_5 = null, IEnumerable<string> ienumerable_0 = null, string string_6 = null)
	{
		try
		{
			BeamConfigData beamConfigData = null;
			if (element_0 != null && BeamRebarElementStorage.SBFeTNh8YXn(element_0, out var eqBI50eTHy9RJi7239km_) && !string.IsNullOrWhiteSpace(eqBI50eTHy9RJi7239km_.ConfigPayloadJson))
			{
				try
				{
					beamConfigData = JsonSerializerHelper.cGBnYC0I6N9<BeamConfigData>(eqBI50eTHy9RJi7239km_.ConfigPayloadJson);
				}
				catch
				{
				}
			}
			BeamDetailingSettings beamDetailingSettings = xnynzv35fun();
			BeamConfigData beamConfigData2 = null;
			string text = null;
			if (string.IsNullOrEmpty(string_6) || !Directory.Exists(string_6))
			{
				if (beamDetailingSettings != null && !string.IsNullOrEmpty(beamDetailingSettings.ConfigFolderPath) && Directory.Exists(beamDetailingSettings.ConfigFolderPath))
				{
					text = beamDetailingSettings.ConfigFolderPath;
				}
			}
			else
			{
				text = string_6;
			}
			bool flag;
			if (flag = !string.IsNullOrEmpty(text))
			{
				if (!string.IsNullOrEmpty(string_5))
				{
					string text2 = doFnz0MGw97(string_5);
					string text3 = Path.Combine(text, text2 + ".beamcfg");
					if (File.Exists(text3))
					{
						beamConfigData2 = OeOnz80tNQW(text3);
					}
				}
				if (beamConfigData2 == null && !string.IsNullOrEmpty(string_5))
				{
					string text4 = Regex.Replace(string_5.Replace(",", "_").Replace(" ", "").Replace("-", "-"), "_+", "_").Trim('_');
					string text5 = Path.Combine(text, text4 + ".beamcfg");
					if (File.Exists(text5))
					{
						beamConfigData2 = OeOnz80tNQW(text5);
					}
				}
				if (beamConfigData2 == null && ienumerable_0 != null)
				{
					foreach (string item in ienumerable_0)
					{
						if (string.IsNullOrEmpty(item))
						{
							continue;
						}
						string text6 = doFnz0MGw97(item);
						string text7 = Path.Combine(text, text6 + ".beamcfg");
						if (File.Exists(text7))
						{
							beamConfigData2 = OeOnz80tNQW(text7);
							if (beamConfigData2 != null)
							{
								break;
							}
						}
						string text8 = Regex.Replace(item.Replace(",", "_").Replace(" ", "").Replace("-", "-"), "_+", "_").Trim('_');
						string text9 = Path.Combine(text, text8 + ".beamcfg");
						if (File.Exists(text9))
						{
							beamConfigData2 = OeOnz80tNQW(text9);
							if (beamConfigData2 != null)
							{
								break;
							}
						}
					}
				}
				if (beamConfigData2 == null && !string.IsNullOrEmpty(string_4))
				{
					string[] files = Directory.GetFiles(text, "*" + string_4 + "*.beamcfg");
					if (files.Length == 0 || !File.Exists(files[0]))
					{
						string[] files2 = Directory.GetFiles(text, "*" + string_4 + "*.json");
						if (files2.Length != 0 && File.Exists(files2[0]))
						{
							beamConfigData2 = OeOnz80tNQW(files2[0]);
						}
					}
					else
					{
						beamConfigData2 = OeOnz80tNQW(files[0]);
					}
				}
			}
			if (beamConfigData2 == null && !flag && !string.IsNullOrEmpty(string_4))
			{
				string[] array = ((!Directory.Exists(sYSnza07odi)) ? new string[0] : Directory.GetFiles(sYSnza07odi, "*" + string_4 + "*.beamcfg"));
				if (array.Length == 0 || !File.Exists(array[0]))
				{
					string text10 = Path.Combine(sYSnza07odi, string_4 + ".beamcfg");
					if (!File.Exists(text10))
					{
						string text11 = Path.Combine(sYSnza07odi, string_4 + ".json");
						if (!File.Exists(text11))
						{
							if (!string.IsNullOrEmpty(string_5))
							{
								string text12 = doFnz0MGw97(string_5);
								string text13 = Path.Combine(sYSnza07odi, text12 + ".beamcfg");
								if (File.Exists(text13))
								{
									beamConfigData2 = OeOnz80tNQW(text13);
								}
							}
						}
						else
						{
							beamConfigData2 = OeOnz80tNQW(text11);
						}
					}
					else
					{
						beamConfigData2 = OeOnz80tNQW(text10);
					}
				}
				else
				{
					beamConfigData2 = OeOnz80tNQW(array[0]);
				}
			}
			BeamConfigData value = null;
			if (!string.IsNullOrEmpty(string_4))
			{
				XQBnzKx14iG.TryGetValue(string_4, out value);
			}
			BeamConfigData beamConfigData3 = null;
			if (beamConfigData == null || beamConfigData2 == null)
			{
				if (beamConfigData == null)
				{
					if (beamConfigData2 == null)
					{
						if (value != null)
						{
							beamConfigData3 = value;
						}
					}
					else
					{
						beamConfigData3 = beamConfigData2;
					}
				}
				else
				{
					beamConfigData3 = beamConfigData;
				}
			}
			else
			{
				bool flag2 = u58nzux87TX(beamConfigData);
				bool flag3 = u58nzux87TX(beamConfigData2);
				if (flag2 && !flag3)
				{
					beamConfigData3 = beamConfigData;
				}
				else if (!flag2 & flag3)
				{
					beamConfigData3 = beamConfigData2;
				}
				else
				{
					beamConfigData3 = ((beamConfigData2 != null) ? beamConfigData2 : beamConfigData);
				}
			}
			if (beamConfigData3 != null && value != null && value.LastSaved > beamConfigData3.LastSaved.AddSeconds(2.0))
			{
				beamConfigData3 = value;
			}
			if (beamConfigData3 != null)
			{
				if (!string.IsNullOrEmpty(string_4))
				{
					XQBnzKx14iG[string_4] = beamConfigData3;
				}
				return beamConfigData3;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static bool IsSpansCollinear(List<SpanConfigData> spansA, List<SpanConfigData> spansB)
	{
		if (spansA == null || spansA.Count == 0 || spansB == null || spansB.Count == 0)
		{
			return true;
		}
		double num = spansA.Min((SpanConfigData s) => Math.Min(s.X1, s.X2));
		double num2 = spansA.Min((SpanConfigData s) => Math.Min(s.Y1, s.Y2));
		double num3 = spansA.Max((SpanConfigData s) => Math.Max(s.X1, s.X2));
		double num4 = spansA.Max((SpanConfigData s) => Math.Max(s.Y1, s.Y2));
		double num5 = num3 - num;
		double num6 = num4 - num2;
		double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
		if (num7 >= 0.001)
		{
			foreach (SpanConfigData item in spansB)
			{
				double num8 = Math.Abs(num5 * (num2 - item.Y1) - (num - item.X1) * num6) / num7;
				double num9 = Math.Abs(num5 * (num2 - item.Y2) - (num - item.X2) * num6) / num7;
				if (!(num8 <= 0.3) || num9 > 0.3)
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	public static bool IsSpansCollinear(double x1A, double y1A, double x2A, double y2A, double x1B, double y1B, double x2B, double y2B)
	{
		double num = x2A - x1A;
		double num2 = y2A - y1A;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.001)
		{
			double num4 = Math.Abs(num * (y1A - y1B) - (x1A - x1B) * num2) / num3;
			double num5 = Math.Abs(num * (y1A - y2B) - (x1A - x2B) * num2) / num3;
			if (num4 > 0.3)
			{
				return false;
			}
			return num5 <= 0.3;
		}
		return true;
	}

	private static BeamConfigData OeOnz80tNQW(string string_4)
	{
		try
		{
			if (File.Exists(string_4))
			{
				string text = File.ReadAllText(string_4);
				string string_5 = text;
				if (string_4.EndsWith(".beamcfg", StringComparison.OrdinalIgnoreCase))
				{
					string text2 = text.Trim();
					if (!text2.StartsWith("{") && !text2.StartsWith("["))
					{
						byte[] bytes = Convert.FromBase64String(text2);
						string_5 = Encoding.UTF8.GetString(bytes);
					}
				}
				return JsonSerializerHelper.cGBnYC0I6N9<BeamConfigData>(string_5);
			}
		}
		catch
		{
		}
		return null;
	}

	static BeamConfigRepository()
	{
		tiInz1sFovX = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		jkInzOlMrYL = DateTime.MinValue;
		XmQnzqlh3mA = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BeamDetailing");
		Cf8nzg7iiwD = Path.Combine(XmQnzqlh3mA, "settings.json");
		sYSnza07odi = Path.Combine(XmQnzqlh3mA, "Configs");
		XQBnzKx14iG = new Dictionary<string, BeamConfigData>(StringComparer.OrdinalIgnoreCase);
		T8DnzEEu3hp = new List<object>();
	}

	[CompilerGenerated]
	internal static bool u58nzux87TX(BeamConfigData beamConfigData_0)
	{
		if (beamConfigData_0 != null)
		{
			if (beamConfigData_0.RebarSets == null || beamConfigData_0.RebarSets.Count <= 0)
			{
				if (beamConfigData_0.StructuralStirrups == null)
				{
					return false;
				}
				return beamConfigData_0.StructuralStirrups.Count > 0;
			}
			return true;
		}
		return false;
	}

	internal static bool FnA2o0wsX5ccR5j3WAED()
	{
		return Hne9pYwsrbSQa6V98veh == null;
	}
}

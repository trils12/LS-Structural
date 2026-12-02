using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.Services.V2;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class BeamDetailingSettingsStorage
{
	public class BeamConfigData
	{
		internal static object ASJnFvrqwwHZByAfRu45;

		public DateTime LastSaved { get; set; } = DateTime.Now;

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

		internal static bool v5hdrLrqQewYSdvHyPDm()
		{
			return ASJnFvrqwwHZByAfRu45 == null;
		}
	}

	public class SpanConfigData
	{
		private static object UqroD8rqrJDFOTiFTs4h;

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

		internal static bool eWMSnvrqXaaemyy8HrJD()
		{
			return UqroD8rqrJDFOTiFTs4h == null;
		}
	}

	private static readonly string eKQsx3BOyvV;

	private static readonly string MZHsxZnmlCk;

	private static readonly string PR4sxPhk8UR;

	[CompilerGenerated]
	private static readonly Dictionary<string, BeamConfigData> HbQsxROhRWo;

	[CompilerGenerated]
	private static List<object> omBsxJaCQHj;

	internal static object ssjiSVwLF1TaJOmm8kCp;

	public static Dictionary<string, BeamConfigData> InMemoryConfigs
	{
		[CompilerGenerated]
		get
		{
			return HbQsxROhRWo;
		}
	}

	public static List<object> SharedDetailingGroups
	{
		[CompilerGenerated]
		get
		{
			return omBsxJaCQHj;
		}
		[CompilerGenerated]
		set
		{
			omBsxJaCQHj = value;
		}
	}

	public static void U7DsxLKKFxN(BeamDetailingSettings beamDetailingSettings_0)
	{
		try
		{
			if (!Directory.Exists(eKQsx3BOyvV))
			{
				Directory.CreateDirectory(eKQsx3BOyvV);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(beamDetailingSettings_0);
			File.WriteAllText(MZHsxZnmlCk, contents);
			if (beamDetailingSettings_0.StoryMappings == null)
			{
				return;
			}
			foreach (StoryMapItem storyMapping in beamDetailingSettings_0.StoryMappings)
			{
				if (!string.IsNullOrEmpty(storyMapping.BeamConfigFolderPath) && Directory.Exists(storyMapping.BeamConfigFolderPath))
				{
					try
					{
						File.WriteAllText(Path.Combine(storyMapping.BeamConfigFolderPath, "settings.json"), contents);
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static BeamDetailingSettings xrasxCF7ngf()
	{
		try
		{
			if (File.Exists(MZHsxZnmlCk))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<BeamDetailingSettings>(File.ReadAllText(MZHsxZnmlCk)) ?? new BeamDetailingSettings();
			}
		}
		catch (Exception)
		{
		}
		return new BeamDetailingSettings();
	}

	public static BeamDetailingSettings I4Osxi9mjhB()
	{
		return new BeamDetailingSettings();
	}

	public static void JGnsxeyEeJ8(object object_1, string string_3)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_3) && Directory.Exists(string_3))
			{
				string path = Path.Combine(string_3, "BeamGeneralSettings.json");
				string contents = JsonSerializerHelper.McUnYeWLV6q((BeamDetailingSettings)object_1);
				File.WriteAllText(path, contents);
			}
		}
		catch (Exception)
		{
		}
	}

	public static BeamDetailingSettings XMwsxlY0Wwb(string string_3)
	{
		try
		{
			if (string.IsNullOrEmpty(string_3) || !Directory.Exists(string_3))
			{
				return null;
			}
			string path = Path.Combine(string_3, "BeamGeneralSettings.json");
			if (File.Exists(path))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<BeamDetailingSettings>(File.ReadAllText(path));
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static string fhmsxMhDZgi(string string_3)
	{
		if (!string.IsNullOrEmpty(string_3))
		{
			List<string> values = (from p in string_3.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				select Regex.Replace(p.Trim(), "\\.\\d+$", "")).Distinct().ToList();
			string text = string.Join(", ", values);
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char c in invalidFileNameChars)
			{
				text = text.Replace(c.ToString(), "");
			}
			return text.Trim();
		}
		return "Beam";
	}

	public static void F9qsx9wwm7v(string string_3, BeamConfigData beamConfigData_0)
	{
		ttVsxxcutlo(string_3, beamConfigData_0, null);
	}

	public static void ttVsxxcutlo(string string_3, BeamConfigData beamConfigData_0, string string_4)
	{
		w8nsxmPGP7q(string_3, beamConfigData_0, null, string_4);
	}

	public static void w8nsxmPGP7q(string string_3, BeamConfigData beamConfigData_0, string string_4, string string_5)
	{
		kkesxjE0p9R(string_3, beamConfigData_0, string_4, string_5);
	}

	public static void kkesxjE0p9R(string string_3, BeamConfigData beamConfigData_0, string string_4, string string_5, IEnumerable<Element> ienumerable_0 = null)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_4) && beamConfigData_0 != null)
			{
				beamConfigData_0.BeamMark = string_4;
			}
			beamConfigData_0.UniqueId = string_3;
			HbQsxROhRWo[string_3] = beamConfigData_0;
			if (ienumerable_0 != null)
			{
				try
				{
					List<Element> list = ienumerable_0.Where((Element e) => e?.IsValidObject ?? false).ToList();
					if (list.Count > 0)
					{
						string string_6 = JsonSerializerHelper.McUnYeWLV6q(beamConfigData_0);
						BeamRebarElementStorage.TnCeT3Ec4E3(list[0].Document, list, string_6, beamConfigData_0.BeamMark, (!beamConfigData_0.RebarInRevitSpace) ? "TinhDam" : "VeThep", (!beamConfigData_0.RebarInRevitSpace) ? "Designed" : "Detailed");
					}
				}
				catch (Exception)
				{
				}
			}
			string text = fhmsxMhDZgi(beamConfigData_0.BeamMark);
			try
			{
				if (!Directory.Exists(PR4sxPhk8UR))
				{
					Directory.CreateDirectory(PR4sxPhk8UR);
				}
				string[] files = Directory.GetFiles(PR4sxPhk8UR, "*" + string_3 + "*");
				foreach (string path in files)
				{
					if (File.Exists(path))
					{
						File.Delete(path);
					}
				}
				string path2 = Path.Combine(PR4sxPhk8UR, text + "_" + string_3 + ".beamcfg");
				string contents = JsonSerializerHelper.McUnYeWLV6q(beamConfigData_0);
				File.WriteAllText(path2, contents);
			}
			catch
			{
			}
			string text2 = PR4sxPhk8UR;
			bool flag = false;
			if (string.IsNullOrEmpty(string_5) || !Directory.Exists(string_5))
			{
				BeamDetailingSettings beamDetailingSettings = xrasxCF7ngf();
				if (!(flag = beamDetailingSettings != null && !string.IsNullOrEmpty(beamDetailingSettings.ConfigFolderPath) && Directory.Exists(beamDetailingSettings.ConfigFolderPath)))
				{
					if (!Directory.Exists(PR4sxPhk8UR))
					{
						Directory.CreateDirectory(PR4sxPhk8UR);
					}
				}
				else
				{
					text2 = beamDetailingSettings.ConfigFolderPath;
				}
			}
			else
			{
				text2 = string_5;
				flag = true;
			}
			bool flag2;
			string path3 = ((!(flag2 = string.IsNullOrEmpty(text) || string.Equals(text, "Beam", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "Group", StringComparison.OrdinalIgnoreCase))) ? (text + ".beamcfg") : (text + "_" + string_3 + ".beamcfg"));
			string text3 = Path.Combine(text2, path3);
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
						}
						if (beamConfigData_0.ManualSpanMap != null && beamConfigData_0.ManualSpanMap.Count > 0)
						{
							beamConfigData.ManualSpanMap = beamConfigData_0.ManualSpanMap;
						}
						beamConfigData.BeamMark = beamConfigData_0.BeamMark;
						beamConfigData.UniqueId = string_3;
						beamConfigData.BeamWidth = beamConfigData_0.BeamWidth;
						beamConfigData.BeamHeight = beamConfigData_0.BeamHeight;
						beamConfigData.Cover = beamConfigData_0.Cover;
						beamConfigData.LastSaved = DateTime.Now;
						beamConfigData_0 = beamConfigData;
					}
				}
			}
			catch
			{
			}
			string contents2 = JsonSerializerHelper.McUnYeWLV6q(beamConfigData_0);
			File.WriteAllText(text3, contents2);
			if (!flag)
			{
				return;
			}
			try
			{
				string[] files = Directory.GetFiles(text2, "*" + string_3 + "*");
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

	public static BeamConfigData xHBsxNjXYH9(string string_3, string string_4 = null, IEnumerable<string> ienumerable_0 = null, string string_5 = null)
	{
		return A57sxcSqFhc(null, string_3, string_4, ienumerable_0, string_5);
	}

	public static BeamConfigData A57sxcSqFhc(Element element_0, string string_3, string string_4 = null, IEnumerable<string> ienumerable_0 = null, string string_5 = null)
	{
		try
		{
			if (element_0 != null && BeamRebarElementStorage.SBFeTNh8YXn(element_0, out var eqBI50eTHy9RJi7239km_) && !string.IsNullOrWhiteSpace(eqBI50eTHy9RJi7239km_.ConfigPayloadJson))
			{
				BeamConfigData beamConfigData = JsonSerializerHelper.cGBnYC0I6N9<BeamConfigData>(eqBI50eTHy9RJi7239km_.ConfigPayloadJson);
				if (beamConfigData != null)
				{
					if (!string.IsNullOrEmpty(string_3))
					{
						HbQsxROhRWo[string_3] = beamConfigData;
					}
					return beamConfigData;
				}
			}
			BeamDetailingSettings beamDetailingSettings = xrasxCF7ngf();
			BeamConfigData beamConfigData2 = null;
			string text = null;
			if (string.IsNullOrEmpty(string_5) || !Directory.Exists(string_5))
			{
				if (beamDetailingSettings != null && !string.IsNullOrEmpty(beamDetailingSettings.ConfigFolderPath) && Directory.Exists(beamDetailingSettings.ConfigFolderPath))
				{
					text = beamDetailingSettings.ConfigFolderPath;
				}
			}
			else
			{
				text = string_5;
			}
			bool flag;
			if (!(flag = !string.IsNullOrEmpty(text)) && HbQsxROhRWo.TryGetValue(string_3, out var value) && value != null)
			{
				return value;
			}
			if (flag)
			{
				if (!string.IsNullOrEmpty(string_4))
				{
					string text2 = fhmsxMhDZgi(string_4);
					string text3 = Path.Combine(text, text2 + ".beamcfg");
					if (File.Exists(text3))
					{
						beamConfigData2 = HjRsxTA7Ve6(text3);
					}
				}
				if (beamConfigData2 == null && !string.IsNullOrEmpty(string_4))
				{
					string text4 = Regex.Replace(string_4.Replace(",", "_").Replace(" ", "").Replace("-", "-"), "_+", "_").Trim('_');
					string text5 = Path.Combine(text, text4 + ".beamcfg");
					if (File.Exists(text5))
					{
						beamConfigData2 = HjRsxTA7Ve6(text5);
					}
				}
				if (beamConfigData2 == null)
				{
					string[] files = Directory.GetFiles(text, "*" + string_3 + "*.beamcfg");
					if (files.Length == 0 || !File.Exists(files[0]))
					{
						string[] files2 = Directory.GetFiles(text, "*" + string_3 + "*.json");
						if (files2.Length != 0 && File.Exists(files2[0]))
						{
							beamConfigData2 = HjRsxTA7Ve6(files2[0]);
						}
					}
					else
					{
						beamConfigData2 = HjRsxTA7Ve6(files[0]);
					}
				}
			}
			if (beamConfigData2 == null && !flag)
			{
				string[] array = ((!Directory.Exists(PR4sxPhk8UR)) ? new string[0] : Directory.GetFiles(PR4sxPhk8UR, "*" + string_3 + "*.beamcfg"));
				if (array.Length == 0 || !File.Exists(array[0]))
				{
					string text6 = Path.Combine(PR4sxPhk8UR, string_3 + ".beamcfg");
					if (!File.Exists(text6))
					{
						string text7 = Path.Combine(PR4sxPhk8UR, string_3 + ".json");
						if (!File.Exists(text7))
						{
							if (!string.IsNullOrEmpty(string_4))
							{
								string text8 = fhmsxMhDZgi(string_4);
								string text9 = Path.Combine(PR4sxPhk8UR, text8 + ".beamcfg");
								if (File.Exists(text9))
								{
									beamConfigData2 = HjRsxTA7Ve6(text9);
								}
							}
						}
						else
						{
							beamConfigData2 = HjRsxTA7Ve6(text7);
						}
					}
					else
					{
						beamConfigData2 = HjRsxTA7Ve6(text6);
					}
				}
				else
				{
					beamConfigData2 = HjRsxTA7Ve6(array[0]);
				}
			}
			if (beamConfigData2 != null)
			{
				HbQsxROhRWo[string_3] = beamConfigData2;
				return beamConfigData2;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static BeamConfigData HjRsxTA7Ve6(string string_3)
	{
		try
		{
			if (File.Exists(string_3))
			{
				BeamConfigData beamConfigData = JsonSerializerHelper.cGBnYC0I6N9<BeamConfigData>(File.ReadAllText(string_3));
				if (beamConfigData != null)
				{
					beamConfigData.ConfigFilePath = string_3;
				}
				return beamConfigData;
			}
		}
		catch
		{
		}
		return null;
	}

	static BeamDetailingSettingsStorage()
	{
		eKQsx3BOyvV = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BeamDetailing");
		MZHsxZnmlCk = Path.Combine(eKQsx3BOyvV, "settings.json");
		PR4sxPhk8UR = Path.Combine(eKQsx3BOyvV, "Configs");
		HbQsxROhRWo = new Dictionary<string, BeamConfigData>(StringComparer.OrdinalIgnoreCase);
		omBsxJaCQHj = new List<object>();
	}

	internal static bool WAathSwLY75AMprlCmx4()
	{
		return ssjiSVwLF1TaJOmm8kCp == null;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

internal static class BeamConfigStorage
{
	public class BeamConfigData
	{
		internal static object A3KVMKru68TUCGyxNw9j;

		public DateTime LastSaved { get; set; } = DateTime.Now;

		public string BeamMark { get; set; }

		public string UniqueId { get; set; }

		public string ConfigFilePath { get; set; }

		public int SpanCount { get; set; }

		public double BeamWidth { get; set; }

		public double BeamHeight { get; set; }

		public double Cover { get; set; }

		public Dictionary<int, int> ManualSpanMap { get; set; } = new Dictionary<int, int>();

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

		internal static bool fT5Qf4rur1ngQUBasxHv()
		{
			return A3KVMKru68TUCGyxNw9j == null;
		}
	}

	public class SpanConfigData
	{
		internal static object SSA4MYru0VP9rkFinSVs;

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

		internal static bool inbNdxru2MVixbfllkvK()
		{
			return SSA4MYru0VP9rkFinSVs == null;
		}
	}

	private static readonly string i61sULQoZGf;

	private static readonly string IOtsUClweno;

	private static readonly string rdvsUicXG8t;

	[CompilerGenerated]
	private static readonly Dictionary<string, BeamConfigData> qMNsUeUUJcO;

	[CompilerGenerated]
	private static List<object> tussUlmaItH;

	internal static object su3mSEwH3yV00w06qaEp;

	public static Dictionary<string, BeamConfigData> InMemoryConfigs
	{
		[CompilerGenerated]
		get
		{
			return qMNsUeUUJcO;
		}
	}

	public static List<object> SharedDetailingGroups
	{
		[CompilerGenerated]
		get
		{
			return tussUlmaItH;
		}
		[CompilerGenerated]
		set
		{
			tussUlmaItH = value;
		}
	}

	public static void Yv9sHdac8VG(object object_1)
	{
		try
		{
			if (!Directory.Exists(i61sULQoZGf))
			{
				Directory.CreateDirectory(i61sULQoZGf);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q((BeamDetailingSettings)object_1);
			File.WriteAllText(IOtsUClweno, contents);
		}
		catch (Exception)
		{
		}
	}

	public static BeamDetailingSettings jFEsHpmlxjc()
	{
		try
		{
			if (File.Exists(IOtsUClweno))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<BeamDetailingSettings>(File.ReadAllText(IOtsUClweno)) ?? new BeamDetailingSettings();
			}
		}
		catch (Exception)
		{
		}
		return new BeamDetailingSettings();
	}

	public static BeamDetailingSettings XdZsHthQ4US()
	{
		return new BeamDetailingSettings();
	}

	public static void UwJsHzo049e(object object_1, string string_3)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_3) && Directory.Exists(string_3))
			{
				string path = Path.Combine(string_3, "DamMongGeneralSettings.json");
				string contents = JsonSerializerHelper.McUnYeWLV6q((BeamDetailingSettings)object_1);
				File.WriteAllText(path, contents);
			}
		}
		catch (Exception)
		{
		}
	}

	public static BeamDetailingSettings o9msUVxBHyZ(string string_3)
	{
		try
		{
			if (string.IsNullOrEmpty(string_3) || !Directory.Exists(string_3))
			{
				return null;
			}
			string path = Path.Combine(string_3, "DamMongGeneralSettings.json");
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

	private static string tL6sUnQFDWd(string string_3)
	{
		if (string.IsNullOrEmpty(string_3))
		{
			return "Beam";
		}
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

	public static void MtTsUssYJ8M(string string_3, BeamConfigData beamConfigData_0)
	{
		try
		{
			beamConfigData_0.UniqueId = string_3;
			qMNsUeUUJcO[string_3] = beamConfigData_0;
			string text = tL6sUnQFDWd(beamConfigData_0.BeamMark);
			try
			{
				if (!Directory.Exists(rdvsUicXG8t))
				{
					Directory.CreateDirectory(rdvsUicXG8t);
				}
				string[] files = Directory.GetFiles(rdvsUicXG8t, "*" + string_3 + "*");
				foreach (string path in files)
				{
					if (File.Exists(path))
					{
						File.Delete(path);
					}
				}
				string path2 = Path.Combine(rdvsUicXG8t, text + "_" + string_3 + ".dmcfg");
				string contents = JsonSerializerHelper.McUnYeWLV6q(beamConfigData_0);
				File.WriteAllText(path2, contents);
			}
			catch
			{
			}
			BeamDetailingSettings beamDetailingSettings = jFEsHpmlxjc();
			string configFolderPath = rdvsUicXG8t;
			bool flag;
			if (flag = beamDetailingSettings != null && !string.IsNullOrEmpty(beamDetailingSettings.ConfigFolderPath) && Directory.Exists(beamDetailingSettings.ConfigFolderPath))
			{
				configFolderPath = beamDetailingSettings.ConfigFolderPath;
			}
			else if (!Directory.Exists(rdvsUicXG8t))
			{
				Directory.CreateDirectory(rdvsUicXG8t);
			}
			bool flag2;
			string path3 = ((flag2 = string.IsNullOrEmpty(text) || string.Equals(text, "Beam", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "Group", StringComparison.OrdinalIgnoreCase)) ? (text + "_" + string_3 + ".dmcfg") : (text + ".dmcfg"));
			string text2 = Path.Combine(configFolderPath, path3);
			try
			{
				if (File.Exists(text2))
				{
					BeamConfigData beamConfigData = JsonSerializerHelper.cGBnYC0I6N9<BeamConfigData>(File.ReadAllText(text2));
					if (beamConfigData != null)
					{
						if (beamConfigData.Spans == null)
						{
							beamConfigData.Spans = new List<SpanConfigData>();
						}
						foreach (SpanConfigData K143UwIN9pe in beamConfigData_0.Spans)
						{
							if (beamConfigData.Spans.FirstOrDefault((SpanConfigData s) =>
							{
								if (!(Math.Abs(s.X1 - K143UwIN9pe.X1) >= 0.2) && Math.Abs(s.Y1 - K143UwIN9pe.Y1) < 0.2 && Math.Abs(s.X2 - K143UwIN9pe.X2) < 0.2 && !(Math.Abs(s.Y2 - K143UwIN9pe.Y2) >= 0.2))
								{
									return true;
								}
								return !(Math.Abs(s.X1 - K143UwIN9pe.X2) >= 0.2) && Math.Abs(s.Y1 - K143UwIN9pe.Y2) < 0.2 && Math.Abs(s.X2 - K143UwIN9pe.X1) < 0.2 && Math.Abs(s.Y2 - K143UwIN9pe.Y1) < 0.2;
							}) == null)
							{
								beamConfigData.Spans.Add(K143UwIN9pe);
							}
						}
						beamConfigData.SpanCount = beamConfigData.Spans.Count;
						beamConfigData.RebarSets = beamConfigData_0.RebarSets;
						beamConfigData.StructuralStirrups = beamConfigData_0.StructuralStirrups;
						beamConfigData.BeamMark = beamConfigData_0.BeamMark;
						beamConfigData.UniqueId = string_3;
						beamConfigData_0 = beamConfigData;
					}
				}
			}
			catch
			{
			}
			string contents2 = JsonSerializerHelper.McUnYeWLV6q(beamConfigData_0);
			File.WriteAllText(text2, contents2);
			if (flag)
			{
				try
				{
					string[] files = Directory.GetFiles(configFolderPath, "*" + string_3 + "*");
					foreach (string text3 in files)
					{
						if (File.Exists(text3) && !string.Equals(text3, text2, StringComparison.OrdinalIgnoreCase))
						{
							File.Delete(text3);
						}
					}
					if (!flag2 && !string.IsNullOrEmpty(beamConfigData_0.BeamMark))
					{
						string text4 = Regex.Replace(beamConfigData_0.BeamMark.Replace(",", "_").Replace(" ", "").Replace("-", "-"), "_+", "_").Trim('_');
						string text5 = Path.Combine(configFolderPath, text4 + ".beamcfg");
						if (File.Exists(text5) && !string.Equals(text5, text2, StringComparison.OrdinalIgnoreCase))
						{
							File.Delete(text5);
						}
					}
				}
				catch
				{
				}
			}
			if (beamConfigData_0 != null)
			{
				qMNsUeUUJcO[string_3] = beamConfigData_0;
			}
		}
		catch (Exception)
		{
		}
	}

	public static BeamConfigData mAhsUH2nhSo(string string_3, string string_4 = null, IEnumerable<string> ienumerable_0 = null)
	{
		try
		{
			if (qMNsUeUUJcO.TryGetValue(string_3, out var value) && value != null)
			{
				return value;
			}
			BeamDetailingSettings beamDetailingSettings = jFEsHpmlxjc();
			BeamConfigData beamConfigData = null;
			bool flag;
			if (flag = beamDetailingSettings != null && !string.IsNullOrEmpty(beamDetailingSettings.ConfigFolderPath) && Directory.Exists(beamDetailingSettings.ConfigFolderPath))
			{
				if (!string.IsNullOrEmpty(string_4))
				{
					string text = tL6sUnQFDWd(string_4);
					string text2 = Path.Combine(beamDetailingSettings.ConfigFolderPath, text + ".dmcfg");
					if (!File.Exists(text2))
					{
						text2 = Path.Combine(beamDetailingSettings.ConfigFolderPath, text + ".beamcfg");
					}
					if (File.Exists(text2))
					{
						beamConfigData = fs9sUUmgeVR(text2);
					}
				}
				if (beamConfigData == null && !string.IsNullOrEmpty(string_4))
				{
					string text3 = Regex.Replace(string_4.Replace(",", "_").Replace(" ", "").Replace("-", "-"), "_+", "_").Trim('_');
					string text4 = Path.Combine(beamDetailingSettings.ConfigFolderPath, text3 + ".dmcfg");
					if (!File.Exists(text4))
					{
						text4 = Path.Combine(beamDetailingSettings.ConfigFolderPath, text3 + ".beamcfg");
					}
					if (File.Exists(text4))
					{
						beamConfigData = fs9sUUmgeVR(text4);
					}
				}
				if (beamConfigData == null && ienumerable_0 != null)
				{
					foreach (string item in ienumerable_0)
					{
						if (string.IsNullOrEmpty(item))
						{
							continue;
						}
						string text5 = tL6sUnQFDWd(item);
						string text6 = Path.Combine(beamDetailingSettings.ConfigFolderPath, text5 + ".dmcfg");
						if (!File.Exists(text6))
						{
							text6 = Path.Combine(beamDetailingSettings.ConfigFolderPath, text5 + ".beamcfg");
						}
						if (File.Exists(text6))
						{
							beamConfigData = fs9sUUmgeVR(text6);
							if (beamConfigData != null)
							{
								break;
							}
						}
						string text7 = Regex.Replace(item.Replace(",", "_").Replace(" ", "").Replace("-", "-"), "_+", "_").Trim('_');
						string text8 = Path.Combine(beamDetailingSettings.ConfigFolderPath, text7 + ".dmcfg");
						if (!File.Exists(text8))
						{
							text8 = Path.Combine(beamDetailingSettings.ConfigFolderPath, text7 + ".beamcfg");
						}
						if (File.Exists(text8))
						{
							beamConfigData = fs9sUUmgeVR(text8);
							if (beamConfigData != null)
							{
								break;
							}
						}
					}
				}
				if (beamConfigData == null)
				{
					string[] files = Directory.GetFiles(beamDetailingSettings.ConfigFolderPath, "*" + string_3 + "*.dmcfg");
					if (files.Length == 0)
					{
						files = Directory.GetFiles(beamDetailingSettings.ConfigFolderPath, "*" + string_3 + "*.beamcfg");
					}
					if (files.Length == 0 || !File.Exists(files[0]))
					{
						string[] files2 = Directory.GetFiles(beamDetailingSettings.ConfigFolderPath, "*" + string_3 + "*.json");
						if (files2.Length != 0 && File.Exists(files2[0]))
						{
							beamConfigData = fs9sUUmgeVR(files2[0]);
						}
					}
					else
					{
						beamConfigData = fs9sUUmgeVR(files[0]);
					}
				}
			}
			if (beamConfigData == null && !flag)
			{
				string[] array = ((!Directory.Exists(rdvsUicXG8t)) ? new string[0] : Directory.GetFiles(rdvsUicXG8t, "*" + string_3 + "*.dmcfg"));
				if (array.Length == 0 && Directory.Exists(rdvsUicXG8t))
				{
					array = Directory.GetFiles(rdvsUicXG8t, "*" + string_3 + "*.beamcfg");
				}
				if (array.Length == 0 || !File.Exists(array[0]))
				{
					string[] array2 = ((!Directory.Exists(rdvsUicXG8t)) ? new string[0] : Directory.GetFiles(rdvsUicXG8t, "*" + string_3 + "*.json"));
					if (array2.Length == 0 || !File.Exists(array2[0]))
					{
						string text9 = Path.Combine(rdvsUicXG8t, string_3 + ".dmcfg");
						if (!File.Exists(text9))
						{
							text9 = Path.Combine(rdvsUicXG8t, string_3 + ".beamcfg");
						}
						if (!File.Exists(text9))
						{
							string text10 = Path.Combine(rdvsUicXG8t, string_3 + ".json");
							if (!File.Exists(text10))
							{
								if (!string.IsNullOrEmpty(string_4))
								{
									string text11 = tL6sUnQFDWd(string_4);
									string text12 = Path.Combine(rdvsUicXG8t, text11 + ".dmcfg");
									if (!File.Exists(text12))
									{
										text12 = Path.Combine(rdvsUicXG8t, text11 + ".beamcfg");
									}
									if (File.Exists(text12))
									{
										beamConfigData = fs9sUUmgeVR(text12);
									}
								}
							}
							else
							{
								beamConfigData = fs9sUUmgeVR(text10);
							}
						}
						else
						{
							beamConfigData = fs9sUUmgeVR(text9);
						}
					}
					else
					{
						beamConfigData = fs9sUUmgeVR(array2[0]);
					}
				}
				else
				{
					beamConfigData = fs9sUUmgeVR(array[0]);
				}
			}
			if (beamConfigData != null)
			{
				qMNsUeUUJcO[string_3] = beamConfigData;
				return beamConfigData;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private static BeamConfigData fs9sUUmgeVR(string string_3)
	{
		try
		{
			if (File.Exists(string_3))
			{
				BeamConfigData beamConfigData = JsonSerializerHelper.cGBnYC0I6N9<BeamConfigData>(File.ReadAllText(string_3));
				if (beamConfigData != null)
				{
					beamConfigData.UniqueId = Path.GetFileNameWithoutExtension(string_3).Split('_').Last();
					beamConfigData.ConfigFilePath = string_3;
				}
				return beamConfigData;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	static BeamConfigStorage()
	{
		i61sULQoZGf = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "DamMongDetailing");
		IOtsUClweno = Path.Combine(i61sULQoZGf, "settings.json");
		rdvsUicXG8t = Path.Combine(i61sULQoZGf, "Configs");
		qMNsUeUUJcO = new Dictionary<string, BeamConfigData>(StringComparer.OrdinalIgnoreCase);
		tussUlmaItH = new List<object>();
	}

	internal static bool SW9os5wHZRw9l319jDmc()
	{
		return su3mSEwH3yV00w06qaEp == null;
	}
}

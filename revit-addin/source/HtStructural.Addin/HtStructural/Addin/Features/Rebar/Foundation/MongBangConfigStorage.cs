using System;
using System.Collections.Generic;
using System.IO;

namespace HtStructural.Addin.Features.Rebar.Foundation;

internal static class MongBangConfigStorage
{
	public class MongBangGlobalSettings
	{
		private static object ns6kBi2LsvxO2a4Gl0I3;

		public string ConfigFolderPath { get; set; }

		public int Cover { get; set; } = 30;

		internal static bool w7sNhm2LHkmMnbL5Rjyr()
		{
			return ns6kBi2LsvxO2a4Gl0I3 == null;
		}
	}

	public class MongBangConfigData
	{
		private static object XUN0py2LLFbpotmXgch2;

		public string HostMark { get; set; }

		public DateTime LastSaved { get; set; }

		public RebarSettingConfig SpreadingLow { get; set; }

		public double SpreadingLowHookLength { get; set; }

		public bool SpreadingLowHasLeftHook { get; set; }

		public bool SpreadingLowHasRightHook { get; set; }

		public RebarSettingConfig SpreadingHigh { get; set; }

		public RebarSettingConfig MainBottom { get; set; }

		public RebarSettingConfig MainBottomLayer2 { get; set; }

		public List<ExtraRebarConfig> MainBottomExtraList { get; set; } = new List<ExtraRebarConfig>();

		public bool IsMainBottomExtraEnabled { get; set; }

		public RebarSettingConfig MainTop { get; set; }

		public RebarSettingConfig MainTopLayer2 { get; set; }

		public List<ExtraRebarConfig> MainTopExtraList { get; set; } = new List<ExtraRebarConfig>();

		public bool IsMainTopExtraEnabled { get; set; }

		public RebarSettingConfig MainStirrup { get; set; }

		public string MainStirrupHook { get; set; }

		public RebarSettingConfig SideBar { get; set; }

		public RebarSettingConfig SideTie { get; set; }

		public string SideTieHook { get; set; }

		public RebarSettingConfig SingleLegStirrup { get; set; }

		public string SingleStirrupHook { get; set; }

		public bool HasSingleLegStirrup { get; set; }

		public bool UseClosedStirrup { get; set; }

		public List<int[]> SingleStirrupPairs { get; set; } = new List<int[]>();

		public bool HasSideConstruction { get; set; }

		public int Cover { get; set; }

		public double RoundingStepMM { get; set; }

		public double MainBottomOffsetMM { get; set; }

		public double ExtraBottomOffsetMM { get; set; }

		public double TopZoneRatio { get; set; }

		public double BottomZoneRatio { get; set; }

		public double AnchorageTopFactor { get; set; }

		public double AnchorageBottomFactor { get; set; }

		public double AnchorageTopLength { get; set; }

		public double AnchorageBottomLength { get; set; }

		public string TagParamName { get; set; }

		public string TagSpreadingLow { get; set; }

		public string TagSpreadingHigh { get; set; }

		public string TagMainBottom { get; set; }

		public string TagMainTop { get; set; }

		public string TagMainStirrup { get; set; }

		public string TagMainStirrupDense { get; set; }

		public string TagMainStirrupSpan { get; set; }

		public string TagSideBar { get; set; }

		public string TagSideTie { get; set; }

		public string TagSingleLegStirrup { get; set; }

		public string TagSingleLegStirrupDense { get; set; }

		public string TagSingleLegStirrupSpan { get; set; }

		public string TagClosedStirrup { get; set; }

		public string TagMainTopExtra { get; set; }

		public string TagMainBottomExtra { get; set; }

		public string DirectionXText { get; set; }

		public string DirectionYText { get; set; }

		public string DirectionOtherText { get; set; }

		public string SelectedDirectionParameter { get; set; }

		public List<SpanConfig> SpanConfigs { get; set; } = new List<SpanConfig>();

		internal static bool eLknrM2LC15rCcOIkJuO()
		{
			return XUN0py2LLFbpotmXgch2 == null;
		}
	}

	public class RebarSettingConfig
	{
		internal static object W1l8Hf2LeM94x71XjaIH;

		public string Diameter { get; set; }

		public int Quantity { get; set; }

		public double Spacing { get; set; }

		public bool? IsEnabled { get; set; }

		internal static bool ifMcCP2LlrOZJ9LrXObM()
		{
			return W1l8Hf2LeM94x71XjaIH == null;
		}
	}

	public class ExtraRebarConfig
	{
		internal static object jvovSx2L9YWB38vxLEJn;

		public string LocationName { get; set; }

		public string Diameter { get; set; }

		public int Quantity { get; set; }

		public double? LeftOffset { get; set; }

		public double? RightOffset { get; set; }

		internal static bool NCI2282Lx4fhQiJnsXLu()
		{
			return jvovSx2L9YWB38vxLEJn == null;
		}
	}

	public class SpanConfig
	{
		private static object I3hXQf2LjPdwwuMQcehW;

		public int Index { get; set; }

		public string Diameter { get; set; }

		public string LayoutType { get; set; }

		public double Spacing { get; set; }

		public double SpacingDense { get; set; }

		internal static bool qWWKMA2LNaC5Sn2taICF()
		{
			return I3hXQf2LjPdwwuMQcehW == null;
		}
	}

	private static object XTSusOwtlR7eWtco8RDi;

	public static string GFbin2VJefe()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "MongBangDetailing");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static void IqNinfv1vvs(object object_1)
	{
		try
		{
			string path = Path.Combine(GFbin2VJefe(), "settings.json");
			string contents = JsonSerializerHelper.McUnYeWLV6q((MongBangGlobalSettings)object_1);
			File.WriteAllText(path, contents);
		}
		catch (Exception)
		{
		}
	}

	public static MongBangGlobalSettings aG3inIb5ZM9()
	{
		try
		{
			string path = Path.Combine(GFbin2VJefe(), "settings.json");
			if (File.Exists(path))
			{
				MongBangGlobalSettings mongBangGlobalSettings = JsonSerializerHelper.cGBnYC0I6N9<MongBangGlobalSettings>(File.ReadAllText(path));
				if (mongBangGlobalSettings != null)
				{
					return mongBangGlobalSettings;
				}
			}
		}
		catch
		{
		}
		return new MongBangGlobalSettings();
	}

	public static void cQbinyrsMMs(string string_0, string string_1, object object_1)
	{
		if (string.IsNullOrEmpty(string_0) || !Directory.Exists(string_0))
		{
			return;
		}
		try
		{
			string path = pbain5yYA8R(string_1) + ".mbcfg";
			string path2 = Path.Combine(string_0, path);
			string contents = JsonSerializerHelper.McUnYeWLV6q((MongBangConfigData)object_1);
			File.WriteAllText(path2, contents);
		}
		catch (Exception)
		{
		}
	}

	public static MongBangConfigData ObGinSHoBdZ(string string_0, string string_1)
	{
		if (string.IsNullOrEmpty(string_0) || !Directory.Exists(string_0))
		{
			return null;
		}
		try
		{
			string path = pbain5yYA8R(string_1) + ".mbcfg";
			string path2 = Path.Combine(string_0, path);
			if (File.Exists(path2))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<MongBangConfigData>(File.ReadAllText(path2));
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static void JwtinWI8DtQ(string string_0, string string_1)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_0) && Directory.Exists(string_0))
			{
				string path = pbain5yYA8R(string_1) + ".mbcfg";
				string path2 = Path.Combine(string_0, path);
				if (File.Exists(path2))
				{
					File.Delete(path2);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static List<string> LYKin8eFocm(string string_0)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(string_0) || !Directory.Exists(string_0))
		{
			return list;
		}
		try
		{
			string[] files = Directory.GetFiles(string_0, "*.mbcfg");
			foreach (string path in files)
			{
				list.Add(Path.GetFileNameWithoutExtension(path));
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	private static string pbain5yYA8R(string string_0)
	{
		return string.Join("_", string_0.Split(Path.GetInvalidFileNameChars()));
	}

	internal static bool foTefbwtMoqqTxKx1jPJ()
	{
		return XTSusOwtlR7eWtco8RDi == null;
	}
}

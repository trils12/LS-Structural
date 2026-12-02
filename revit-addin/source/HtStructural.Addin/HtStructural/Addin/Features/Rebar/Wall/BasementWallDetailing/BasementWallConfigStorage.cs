using System;
using System.Collections.Generic;
using System.IO;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

public static class BasementWallConfigStorage
{
	private static readonly string tv5sCHQdNZj;

	private static readonly string tUcsCUZN2TE;

	private static readonly string rImsCLDmpER;

	private static object c3wDXYwUJcylPnuy6I1L;

	public static void tiUsLpBYGu2(object object_1)
	{
		try
		{
			if (!Directory.Exists(tv5sCHQdNZj))
			{
				Directory.CreateDirectory(tv5sCHQdNZj);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q((BasementWallDetailModel)object_1);
			File.WriteAllText(rImsCLDmpER, contents);
		}
		catch
		{
		}
	}

	public static void yJGsLtxZoqf(BasementWallDetailModel basementWallDetailModel_0)
	{
		try
		{
			if (File.Exists(rImsCLDmpER))
			{
				BasementWallDetailModel basementWallDetailModel = JsonSerializerHelper.cGBnYC0I6N9<BasementWallDetailModel>(File.ReadAllText(rImsCLDmpER));
				if (basementWallDetailModel != null)
				{
					lpfsCnKLm8i(basementWallDetailModel_0, basementWallDetailModel);
				}
			}
		}
		catch
		{
		}
	}

	public static void DQ5sLzVTEup(string string_3, object object_1)
	{
		try
		{
			if (!Directory.Exists(tUcsCUZN2TE))
			{
				Directory.CreateDirectory(tUcsCUZN2TE);
			}
			string text = string.Join("_", string_3.Split(Path.GetInvalidFileNameChars()));
			string path = Path.Combine(tUcsCUZN2TE, text + ".json");
			string contents = JsonSerializerHelper.McUnYeWLV6q((BasementWallDetailModel)object_1);
			File.WriteAllText(path, contents);
		}
		catch (Exception ex)
		{
			try
			{
				File.WriteAllText(Path.Combine(tv5sCHQdNZj, "error.log"), ex.ToString());
			}
			catch
			{
			}
		}
	}

	public static List<BasementWallDetailModel> JRHsCV88150()
	{
		List<BasementWallDetailModel> list = new List<BasementWallDetailModel>();
		try
		{
			if (Directory.Exists(tUcsCUZN2TE))
			{
				string[] files = Directory.GetFiles(tUcsCUZN2TE, "*.json");
				foreach (string path in files)
				{
					BasementWallDetailModel basementWallDetailModel = JsonSerializerHelper.cGBnYC0I6N9<BasementWallDetailModel>(File.ReadAllText(path));
					if (basementWallDetailModel != null)
					{
						basementWallDetailModel.ConfigName = Path.GetFileNameWithoutExtension(path);
						list.Add(basementWallDetailModel);
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static void lpfsCnKLm8i(BasementWallDetailModel basementWallDetailModel_0, BasementWallDetailModel basementWallDetailModel_1)
	{
		if (basementWallDetailModel_0 != null && basementWallDetailModel_1 != null)
		{
			basementWallDetailModel_0.ConfigName = basementWallDetailModel_1.ConfigName;
			basementWallDetailModel_0.CommonCover = basementWallDetailModel_1.CommonCover;
			basementWallDetailModel_0.AnchorageMultiplier = basementWallDetailModel_1.AnchorageMultiplier;
			basementWallDetailModel_0.TopHookLength = basementWallDetailModel_1.TopHookLength;
			basementWallDetailModel_0.BottomHookLength = basementWallDetailModel_1.BottomHookLength;
			basementWallDetailModel_0.TopOffset = basementWallDetailModel_1.TopOffset;
			basementWallDetailModel_0.BottomOffset = basementWallDetailModel_1.BottomOffset;
			basementWallDetailModel_0.TopHookType = basementWallDetailModel_1.TopHookType;
			basementWallDetailModel_0.HorizontalHookType = basementWallDetailModel_1.HorizontalHookType;
			basementWallDetailModel_0.VerticalDiameter = basementWallDetailModel_1.VerticalDiameter;
			basementWallDetailModel_0.VerticalSpacing = basementWallDetailModel_1.VerticalSpacing;
			basementWallDetailModel_0.HasTopHookInner = basementWallDetailModel_1.HasTopHookInner;
			basementWallDetailModel_0.TopHookLengthInner = basementWallDetailModel_1.TopHookLengthInner;
			basementWallDetailModel_0.FlipTopHookInner = basementWallDetailModel_1.FlipTopHookInner;
			basementWallDetailModel_0.HasTopHookOuter = basementWallDetailModel_1.HasTopHookOuter;
			basementWallDetailModel_0.TopHookLengthOuter = basementWallDetailModel_1.TopHookLengthOuter;
			basementWallDetailModel_0.FlipTopHookOuter = basementWallDetailModel_1.FlipTopHookOuter;
			basementWallDetailModel_0.HasBottomHookInner = basementWallDetailModel_1.HasBottomHookInner;
			basementWallDetailModel_0.BottomHookLengthInner = basementWallDetailModel_1.BottomHookLengthInner;
			basementWallDetailModel_0.FlipBottomHookInner = basementWallDetailModel_1.FlipBottomHookInner;
			basementWallDetailModel_0.HasBottomHookOuter = basementWallDetailModel_1.HasBottomHookOuter;
			basementWallDetailModel_0.BottomHookLengthOuter = basementWallDetailModel_1.BottomHookLengthOuter;
			basementWallDetailModel_0.FlipBottomHookOuter = basementWallDetailModel_1.FlipBottomHookOuter;
			basementWallDetailModel_0.HorizontalDiameter = basementWallDetailModel_1.HorizontalDiameter;
			basementWallDetailModel_0.HorizontalSpacing = basementWallDetailModel_1.HorizontalSpacing;
			basementWallDetailModel_0.HorizontalHookLength = basementWallDetailModel_1.HorizontalHookLength;
			basementWallDetailModel_0.HasHorizontalHook = basementWallDetailModel_1.HasHorizontalHook;
			basementWallDetailModel_0.FlipHorizontalLayer = basementWallDetailModel_1.FlipHorizontalLayer;
			basementWallDetailModel_0.HasCLink = basementWallDetailModel_1.HasCLink;
			basementWallDetailModel_0.CLinkDiameter = basementWallDetailModel_1.CLinkDiameter;
			basementWallDetailModel_0.CLinkVerticalSpacing = basementWallDetailModel_1.CLinkVerticalSpacing;
			basementWallDetailModel_0.CLinkHorizontalSpacing = basementWallDetailModel_1.CLinkHorizontalSpacing;
			basementWallDetailModel_0.CLinkHookType = basementWallDetailModel_1.CLinkHookType;
			basementWallDetailModel_0.FlipCLinkHook = basementWallDetailModel_1.FlipCLinkHook;
			basementWallDetailModel_0.CLinkStartRow = basementWallDetailModel_1.CLinkStartRow;
			basementWallDetailModel_0.CLinkSkipTopRow = basementWallDetailModel_1.CLinkSkipTopRow;
			basementWallDetailModel_0.ShowConcrete3D = basementWallDetailModel_1.ShowConcrete3D;
			basementWallDetailModel_0.ShowWireframe3D = basementWallDetailModel_1.ShowWireframe3D;
			basementWallDetailModel_0.ShowVerticalRebar3D = basementWallDetailModel_1.ShowVerticalRebar3D;
			basementWallDetailModel_0.ShowHorizontalRebar3D = basementWallDetailModel_1.ShowHorizontalRebar3D;
			basementWallDetailModel_0.ShowCLinks3D = basementWallDetailModel_1.ShowCLinks3D;
			basementWallDetailModel_0.ShowColumns3D = basementWallDetailModel_1.ShowColumns3D;
			basementWallDetailModel_0.ConcreteOpacity3D = basementWallDetailModel_1.ConcreteOpacity3D;
			basementWallDetailModel_0.ExcludeColumnsFromRebar = basementWallDetailModel_1.ExcludeColumnsFromRebar;
		}
	}

	public static void oZTsCsqX3Og(string string_3)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_3))
			{
				string text = string.Join("_", string_3.Split(Path.GetInvalidFileNameChars()));
				string path = Path.Combine(tUcsCUZN2TE, text + ".json");
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
		}
		catch
		{
		}
	}

	static BasementWallConfigStorage()
	{
		tv5sCHQdNZj = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BasementWallDetailing");
		tUcsCUZN2TE = Path.Combine(tv5sCHQdNZj, "Configs");
		rImsCLDmpER = Path.Combine(tv5sCHQdNZj, "last_settings.json");
	}

	internal static bool CTGd9RwUDYCnr30xecSJ()
	{
		return c3wDXYwUJcylPnuy6I1L == null;
	}
}

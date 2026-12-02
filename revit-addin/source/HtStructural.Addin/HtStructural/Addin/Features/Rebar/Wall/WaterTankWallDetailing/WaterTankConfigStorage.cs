using System;
using System.Collections.Generic;
using System.IO;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;

public static class WaterTankConfigStorage
{
	private static readonly string GsVCuQrNQGy;

	private static readonly string JVhCu6TjD8u;

	private static readonly string FfaCurSgVxB;

	private static object CM5NThwY3uL0wofEqZfJ;

	public static void oYNCuD3677M(object object_1)
	{
		try
		{
			if (!Directory.Exists(GsVCuQrNQGy))
			{
				Directory.CreateDirectory(GsVCuQrNQGy);
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q((WaterTankWallDetailModel)object_1);
			File.WriteAllText(FfaCurSgVxB, contents);
		}
		catch
		{
		}
	}

	public static WaterTankWallDetailModel fNxCubi9LuN()
	{
		try
		{
			if (File.Exists(FfaCurSgVxB))
			{
				return JsonSerializerHelper.cGBnYC0I6N9<WaterTankWallDetailModel>(File.ReadAllText(FfaCurSgVxB));
			}
		}
		catch
		{
		}
		return null;
	}

	public static void jhVCuvsi2aF(WaterTankWallDetailModel waterTankWallDetailModel_0)
	{
		if (waterTankWallDetailModel_0 != null)
		{
			WaterTankWallDetailModel waterTankWallDetailModel = fNxCubi9LuN();
			if (waterTankWallDetailModel != null)
			{
				qVACuwQXuAh(waterTankWallDetailModel_0, waterTankWallDetailModel);
			}
		}
	}

	public static void Q1uCuBXmR0f(WaterTankWallDetailModel waterTankWallDetailModel_0)
	{
		if (waterTankWallDetailModel_0 == null)
		{
			return;
		}
		try
		{
			if (!Directory.Exists(JVhCu6TjD8u))
			{
				Directory.CreateDirectory(JVhCu6TjD8u);
			}
			string text = (string.IsNullOrWhiteSpace(waterTankWallDetailModel_0.Name) ? "Preset_1" : waterTankWallDetailModel_0.Name);
			string text2 = string.Join("_", text.Split(Path.GetInvalidFileNameChars()));
			string path = Path.Combine(JVhCu6TjD8u, text2 + ".json");
			string contents = JsonSerializerHelper.McUnYeWLV6q(waterTankWallDetailModel_0);
			File.WriteAllText(path, contents);
		}
		catch (Exception ex)
		{
			try
			{
				File.WriteAllText(Path.Combine(GsVCuQrNQGy, "error.log"), ex.ToString());
			}
			catch
			{
			}
		}
	}

	public static List<WaterTankWallDetailModel> spPCuG0vJBS()
	{
		List<WaterTankWallDetailModel> list = new List<WaterTankWallDetailModel>();
		try
		{
			if (Directory.Exists(JVhCu6TjD8u))
			{
				string[] files = Directory.GetFiles(JVhCu6TjD8u, "*.json");
				foreach (string path in files)
				{
					WaterTankWallDetailModel waterTankWallDetailModel = JsonSerializerHelper.cGBnYC0I6N9<WaterTankWallDetailModel>(File.ReadAllText(path));
					if (waterTankWallDetailModel != null)
					{
						waterTankWallDetailModel.Name = Path.GetFileNameWithoutExtension(path);
						list.Add(waterTankWallDetailModel);
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static void qXCCuh0imba(string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			return;
		}
		try
		{
			string text = string.Join("_", string_2.Split(Path.GetInvalidFileNameChars()));
			string path = Path.Combine(JVhCu6TjD8u, text + ".json");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}

	public static void qVACuwQXuAh(WaterTankWallDetailModel waterTankWallDetailModel_0, WaterTankWallDetailModel waterTankWallDetailModel_1)
	{
		if (waterTankWallDetailModel_0 != null && waterTankWallDetailModel_1 != null)
		{
			waterTankWallDetailModel_0.Name = waterTankWallDetailModel_1.Name;
			waterTankWallDetailModel_0.CommonCover = waterTankWallDetailModel_1.CommonCover;
			waterTankWallDetailModel_0.CoverLeftRight = waterTankWallDetailModel_1.CoverLeftRight;
			waterTankWallDetailModel_0.CoverTopBottom = waterTankWallDetailModel_1.CoverTopBottom;
			waterTankWallDetailModel_0.CoverStartEnd = waterTankWallDetailModel_1.CoverStartEnd;
			waterTankWallDetailModel_0.UseNumberWithSpacing = waterTankWallDetailModel_1.UseNumberWithSpacing;
			waterTankWallDetailModel_0.VerticalDiameter = waterTankWallDetailModel_1.VerticalDiameter;
			waterTankWallDetailModel_0.VerticalSpacing = waterTankWallDetailModel_1.VerticalSpacing;
			waterTankWallDetailModel_0.HasTopHookInner = waterTankWallDetailModel_1.HasTopHookInner;
			waterTankWallDetailModel_0.TopHookLengthInner = waterTankWallDetailModel_1.TopHookLengthInner;
			waterTankWallDetailModel_0.FlipTopHookInner = waterTankWallDetailModel_1.FlipTopHookInner;
			waterTankWallDetailModel_0.HasTopHookOuter = waterTankWallDetailModel_1.HasTopHookOuter;
			waterTankWallDetailModel_0.TopHookLengthOuter = waterTankWallDetailModel_1.TopHookLengthOuter;
			waterTankWallDetailModel_0.FlipTopHookOuter = waterTankWallDetailModel_1.FlipTopHookOuter;
			waterTankWallDetailModel_0.HasBottomHookInner = waterTankWallDetailModel_1.HasBottomHookInner;
			waterTankWallDetailModel_0.BottomHookLengthInner = waterTankWallDetailModel_1.BottomHookLengthInner;
			waterTankWallDetailModel_0.FlipBottomHookInner = waterTankWallDetailModel_1.FlipBottomHookInner;
			waterTankWallDetailModel_0.HasBottomHookOuter = waterTankWallDetailModel_1.HasBottomHookOuter;
			waterTankWallDetailModel_0.BottomHookLengthOuter = waterTankWallDetailModel_1.BottomHookLengthOuter;
			waterTankWallDetailModel_0.FlipBottomHookOuter = waterTankWallDetailModel_1.FlipBottomHookOuter;
			waterTankWallDetailModel_0.TopOffset = waterTankWallDetailModel_1.TopOffset;
			waterTankWallDetailModel_0.BottomOffset = waterTankWallDetailModel_1.BottomOffset;
			waterTankWallDetailModel_0.HorizontalDiameter = waterTankWallDetailModel_1.HorizontalDiameter;
			waterTankWallDetailModel_0.HorizontalSpacing = waterTankWallDetailModel_1.HorizontalSpacing;
			waterTankWallDetailModel_0.HasHorizontalHook = waterTankWallDetailModel_1.HasHorizontalHook;
			waterTankWallDetailModel_0.HorizontalHookType = waterTankWallDetailModel_1.HorizontalHookType;
			waterTankWallDetailModel_0.HorizontalHookLength = waterTankWallDetailModel_1.HorizontalHookLength;
			waterTankWallDetailModel_0.FlipHorizontalLayer = waterTankWallDetailModel_1.FlipHorizontalLayer;
			waterTankWallDetailModel_0.HasCLink = waterTankWallDetailModel_1.HasCLink;
			waterTankWallDetailModel_0.CLinkDiameter = waterTankWallDetailModel_1.CLinkDiameter;
			waterTankWallDetailModel_0.CLinkVerticalSpacing = waterTankWallDetailModel_1.CLinkVerticalSpacing;
			waterTankWallDetailModel_0.CLinkHorizontalSpacing = waterTankWallDetailModel_1.CLinkHorizontalSpacing;
			waterTankWallDetailModel_0.CLinkHookType = waterTankWallDetailModel_1.CLinkHookType;
			waterTankWallDetailModel_0.CLinkStartRow = waterTankWallDetailModel_1.CLinkStartRow;
			waterTankWallDetailModel_0.CLinkSkipTopRow = waterTankWallDetailModel_1.CLinkSkipTopRow;
			waterTankWallDetailModel_0.FlipCLinkHook = waterTankWallDetailModel_1.FlipCLinkHook;
			waterTankWallDetailModel_0.EnableBottomHaunch = waterTankWallDetailModel_1.EnableBottomHaunch;
			waterTankWallDetailModel_0.BottomHaunchDiameter = waterTankWallDetailModel_1.BottomHaunchDiameter;
			waterTankWallDetailModel_0.BottomHaunchSpacing = waterTankWallDetailModel_1.BottomHaunchSpacing;
			waterTankWallDetailModel_0.BottomChamferX = waterTankWallDetailModel_1.BottomChamferX;
			waterTankWallDetailModel_0.BottomChamferY = waterTankWallDetailModel_1.BottomChamferY;
			waterTankWallDetailModel_0.BottomHaunchL1 = waterTankWallDetailModel_1.BottomHaunchL1;
			waterTankWallDetailModel_0.BottomHaunchL3 = waterTankWallDetailModel_1.BottomHaunchL3;
			waterTankWallDetailModel_0.EnableCornerHaunch = waterTankWallDetailModel_1.EnableCornerHaunch;
			waterTankWallDetailModel_0.CornerHaunchDiameter = waterTankWallDetailModel_1.CornerHaunchDiameter;
			waterTankWallDetailModel_0.CornerHaunchSpacing = waterTankWallDetailModel_1.CornerHaunchSpacing;
			waterTankWallDetailModel_0.CornerChamferX = waterTankWallDetailModel_1.CornerChamferX;
			waterTankWallDetailModel_0.CornerChamferY = waterTankWallDetailModel_1.CornerChamferY;
			waterTankWallDetailModel_0.CornerHaunchL1 = waterTankWallDetailModel_1.CornerHaunchL1;
			waterTankWallDetailModel_0.CornerHaunchL3 = waterTankWallDetailModel_1.CornerHaunchL3;
			waterTankWallDetailModel_0.EnableBottomSlabRebar = waterTankWallDetailModel_1.EnableBottomSlabRebar;
			waterTankWallDetailModel_0.BottomSlabBottomDiaX = waterTankWallDetailModel_1.BottomSlabBottomDiaX;
			waterTankWallDetailModel_0.BottomSlabBottomSpacingX = waterTankWallDetailModel_1.BottomSlabBottomSpacingX;
			waterTankWallDetailModel_0.BottomSlabBottomHookX = waterTankWallDetailModel_1.BottomSlabBottomHookX;
			waterTankWallDetailModel_0.BottomSlabBottomDiaY = waterTankWallDetailModel_1.BottomSlabBottomDiaY;
			waterTankWallDetailModel_0.BottomSlabBottomSpacingY = waterTankWallDetailModel_1.BottomSlabBottomSpacingY;
			waterTankWallDetailModel_0.BottomSlabBottomHookY = waterTankWallDetailModel_1.BottomSlabBottomHookY;
			waterTankWallDetailModel_0.EnableBottomSlabTopMesh = waterTankWallDetailModel_1.EnableBottomSlabTopMesh;
			waterTankWallDetailModel_0.BottomSlabTopDiaX = waterTankWallDetailModel_1.BottomSlabTopDiaX;
			waterTankWallDetailModel_0.BottomSlabTopSpacingX = waterTankWallDetailModel_1.BottomSlabTopSpacingX;
			waterTankWallDetailModel_0.BottomSlabTopHookX = waterTankWallDetailModel_1.BottomSlabTopHookX;
			waterTankWallDetailModel_0.BottomSlabTopDiaY = waterTankWallDetailModel_1.BottomSlabTopDiaY;
			waterTankWallDetailModel_0.BottomSlabTopSpacingY = waterTankWallDetailModel_1.BottomSlabTopSpacingY;
			waterTankWallDetailModel_0.BottomSlabTopHookY = waterTankWallDetailModel_1.BottomSlabTopHookY;
			waterTankWallDetailModel_0.EnableBottomSlabChairs = waterTankWallDetailModel_1.EnableBottomSlabChairs;
			waterTankWallDetailModel_0.BottomSlabChairDia = waterTankWallDetailModel_1.BottomSlabChairDia;
			waterTankWallDetailModel_0.BottomSlabChairSpacing = waterTankWallDetailModel_1.BottomSlabChairSpacing;
			waterTankWallDetailModel_0.BottomSlabCoverBottom = ((waterTankWallDetailModel_1.BottomSlabCoverBottom <= 0.0) ? 25.0 : waterTankWallDetailModel_1.BottomSlabCoverBottom);
			waterTankWallDetailModel_0.BottomSlabCoverTop = ((waterTankWallDetailModel_1.BottomSlabCoverTop <= 0.0) ? 25.0 : waterTankWallDetailModel_1.BottomSlabCoverTop);
			waterTankWallDetailModel_0.BottomSlabCoverSide = ((waterTankWallDetailModel_1.BottomSlabCoverSide <= 0.0) ? 25.0 : waterTankWallDetailModel_1.BottomSlabCoverSide);
		}
	}

	static WaterTankConfigStorage()
	{
		GsVCuQrNQGy = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "WaterTankWallDetailing");
		JVhCu6TjD8u = Path.Combine(GsVCuQrNQGy, "Configs");
		FfaCurSgVxB = Path.Combine(GsVCuQrNQGy, "last_settings.json");
	}

	internal static bool RogMP6wYZDM0a7bxAurL()
	{
		return CM5NThwY3uL0wofEqZfJ == null;
	}
}

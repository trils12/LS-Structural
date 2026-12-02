using System;
using System.IO;
using System.Linq;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using HtStructural.Addin.Windows;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

public static class SlabUserSettingsStorage
{
	private static object CgOAvvwU0hckDWMpory9;

	private static string BIEsC32ml2G()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SlabDetailing");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "user_settings.json");
	}

	public static void MjHsCZNuPWS(SlabDetailingModel slabDetailingModel_0, RebarInfoSettings rebarInfoSettings_0, bool bool_0 = true, SlabDrawingMode slabDrawingMode_0 = SlabDrawingMode.Bottom)
	{
		try
		{
			SlabUserSettings slabUserSettings = new SlabUserSettings
			{
				InfoSettings = (rebarInfoSettings_0 ?? new RebarInfoSettings()),
				Cover = (slabDetailingModel_0.SelectedSlab?.Cover ?? 20.0)
			};
			SlabDetailingSlab selectedSlab = slabDetailingModel_0.SelectedSlab;
			object obj;
			if (selectedSlab != null)
			{
				obj = selectedSlab.HatLengthFactor;
				if (obj != null)
				{
					goto IL_0047;
				}
			}
			else
			{
				obj = null;
			}
			obj = "L/4";
			goto IL_0047;
			IL_01c2:
			object obj2;
			slabUserSettings.TopHookType = (string)obj2;
			slabUserSettings.IsCreateTopAdd = slabDetailingModel_0.SelectedSlab?.IsCreateTopAdd ?? true;
			slabUserSettings.ExtendTopAddToCantileverBoundary = slabDetailingModel_0.SelectedSlab?.ExtendTopAddToCantileverBoundary ?? false;
			slabUserSettings.IsCreateTopAddDistribution = slabDetailingModel_0.SelectedSlab?.IsCreateTopAddDistribution ?? true;
			slabUserSettings.IsCreate2DPresentation = bool_0;
			slabUserSettings.DrawingMode = slabDrawingMode_0;
			SlabDetailingSlab selectedSlab2 = slabDetailingModel_0.SelectedSlab;
			object obj3;
			if (selectedSlab2 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = selectedSlab2.TopAddDistributionDiameter;
				if (obj3 != null)
				{
					goto IL_022a;
				}
			}
			obj3 = "D6";
			goto IL_022a;
			IL_014b:
			object obj4;
			slabUserSettings.BottomHookType = (string)obj4;
			slabUserSettings.BottomHookLengthX = (slabDetailingModel_0.SelectedSlab?.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Bottom && set.Direction == "X")?.HookLength).GetValueOrDefault();
			slabUserSettings.BottomHookLengthY = (slabDetailingModel_0.SelectedSlab?.RebarSets.FirstOrDefault((SlabRebarSetItem set) => set.Layer == SlabRebarLayer.Bottom && set.Direction == "Y")?.HookLength).GetValueOrDefault();
			slabUserSettings.IsCreateTopHook = slabDetailingModel_0.SelectedSlab?.IsCreateTopHook ?? false;
			SlabDetailingSlab selectedSlab3 = slabDetailingModel_0.SelectedSlab;
			if (selectedSlab3 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedSlab3.TopHookType;
				if (obj2 != null)
				{
					goto IL_01c2;
				}
			}
			obj2 = "None";
			goto IL_01c2;
			IL_0278:
			object obj5;
			slabUserSettings.SpacerDiameter = (string)obj5;
			slabUserSettings.SpacerSpacingX = slabDetailingModel_0.SelectedSlab?.SpacerSpacingX ?? 1000.0;
			slabUserSettings.SpacerSpacingY = slabDetailingModel_0.SelectedSlab?.SpacerSpacingY ?? 1000.0;
			slabUserSettings.SpacerHookLength = slabDetailingModel_0.SelectedSlab?.SpacerHookLength ?? 200.0;
			slabUserSettings.IgnoreSmallHoles = slabDetailingModel_0.SelectedSlab?.IgnoreSmallHoles ?? false;
			slabUserSettings.SmallHoleThreshold = slabDetailingModel_0.SelectedSlab?.SmallHoleThreshold ?? 1000.0;
			slabUserSettings.SplitThreshold = slabDetailingModel_0.SelectedSlab?.SplitThreshold ?? 100.0;
			slabUserSettings.CoverTop = slabDetailingModel_0.SelectedSlab?.CoverTop ?? 15.0;
			slabUserSettings.CoverBottom = slabDetailingModel_0.SelectedSlab?.CoverBottom ?? 15.0;
			slabUserSettings.CoverAnchor = slabDetailingModel_0.SelectedSlab?.CoverAnchor ?? 15.0;
			slabUserSettings.BeamTolerance = slabDetailingModel_0.BeamTolerance;
			slabUserSettings.EdgeBeamWidth = slabDetailingModel_0.EdgeBeamWidth;
			slabUserSettings.InternalBeamWidth = slabDetailingModel_0.InternalBeamWidth;
			string contents = JsonConvert.SerializeObject(slabUserSettings, Formatting.Indented);
			File.WriteAllText(BIEsC32ml2G(), contents);
			return;
			IL_0047:
			slabUserSettings.HatLengthFactor = (string)obj;
			slabUserSettings.L4Rounding = slabDetailingModel_0.SelectedSlab?.L4Rounding ?? 50.0;
			slabUserSettings.MinHatSpan = slabDetailingModel_0.SelectedSlab?.MinHatSpan ?? 800.0;
			slabUserSettings.BendLengthA = slabDetailingModel_0.SelectedSlab?.BendLengthA ?? 150.0;
			slabUserSettings.BendLengthB = slabDetailingModel_0.SelectedSlab?.BendLengthB ?? 100.0;
			slabUserSettings.IsCreateBottom = slabDetailingModel_0.SelectedSlab?.IsCreateBottom ?? true;
			slabUserSettings.IsCreateTop = slabDetailingModel_0.SelectedSlab?.IsCreateTop ?? false;
			slabUserSettings.IsInvertBottom = slabDetailingModel_0.SelectedSlab?.IsInvertBottom ?? false;
			slabUserSettings.IsInvertTop = slabDetailingModel_0.SelectedSlab?.IsInvertTop ?? false;
			slabUserSettings.IsCreateBottomHook = slabDetailingModel_0.SelectedSlab?.IsCreateBottomHook ?? false;
			slabUserSettings.UseVaryingConstraints = slabDetailingModel_0.SelectedSlab?.UseVaryingConstraints ?? false;
			SlabDetailingSlab selectedSlab4 = slabDetailingModel_0.SelectedSlab;
			if (selectedSlab4 == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = selectedSlab4.BottomHookType;
				if (obj4 != null)
				{
					goto IL_014b;
				}
			}
			obj4 = "None";
			goto IL_014b;
			IL_022a:
			slabUserSettings.TopAddDistributionDiameter = (string)obj3;
			slabUserSettings.TopAddDistributionSpacing = slabDetailingModel_0.SelectedSlab?.TopAddDistributionSpacing ?? 300.0;
			slabUserSettings.IsCreateSpacer = slabDetailingModel_0.SelectedSlab?.IsCreateSpacer ?? false;
			SlabDetailingSlab selectedSlab5 = slabDetailingModel_0.SelectedSlab;
			if (selectedSlab5 == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = selectedSlab5.SpacerDiameter;
				if (obj5 != null)
				{
					goto IL_0278;
				}
			}
			obj5 = "D10";
			goto IL_0278;
		}
		catch (Exception)
		{
		}
	}

	public static SlabUserSettings zF8sCP1Et1W()
	{
		try
		{
			string path = BIEsC32ml2G();
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<SlabUserSettings>(File.ReadAllText(path));
			}
		}
		catch (Exception)
		{
		}
		return new SlabUserSettings();
	}

	internal static bool RC7RcwwU2Tb8maVl5RPK()
	{
		return CgOAvvwU0hckDWMpory9 == null;
	}
}

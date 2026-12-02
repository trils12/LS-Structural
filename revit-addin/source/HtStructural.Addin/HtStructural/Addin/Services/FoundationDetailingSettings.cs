namespace HtStructural.Addin.Services;

public class FoundationDetailingSettings
{
	internal static object kls4RVwUcKu5qjxrLaDR;

	public bool QuickApplyTop { get; set; } = true;

	public string QuickTopXDiameter { get; set; } = "D16";

	public double QuickTopXSpacing { get; set; } = 200.0;

	public string QuickTopYDiameter { get; set; } = "D16";

	public double QuickTopYSpacing { get; set; } = 200.0;

	public double QuickTopBendLength { get; set; }

	public bool QuickApplyBottom { get; set; } = true;

	public string QuickBottomXDiameter { get; set; } = "D16";

	public double QuickBottomXSpacing { get; set; } = 200.0;

	public string QuickBottomYDiameter { get; set; } = "D16";

	public double QuickBottomYSpacing { get; set; } = 200.0;

	public double QuickBottomBendLength { get; set; }

	public bool QuickApplyReinforce { get; set; }

	public string QuickReinforceDiameter { get; set; } = "D16";

	public double QuickReinforceSpacing { get; set; } = 150.0;

	public bool QuickApplySideV { get; set; }

	public string QuickSideVDiameter { get; set; } = "D12";

	public double QuickSideVSpacing { get; set; } = 200.0;

	public double QuickSideVBendLength { get; set; } = 200.0;

	public bool QuickApplySideH { get; set; }

	public string QuickSideHDiameter { get; set; } = "D12";

	public int QuickSideHQuantity { get; set; } = 3;

	public double QuickSideHBendLength { get; set; }

	public bool QuickApplyConst { get; set; }

	public string QuickConstDiameter { get; set; } = "D12";

	public double QuickConstSpacing { get; set; } = 1000.0;

	public string QuickConstShape { get; set; } = "Ghế";

	public double QuickConstBendLength { get; set; } = 100.0;

	public bool QuickApplyOtherConst { get; set; }

	public string QuickOtherConstDiameterX { get; set; } = "D12";

	public string QuickOtherConstDiameterY { get; set; } = "D12";

	public double QuickOtherConstSpacing { get; set; } = 200.0;

	public double QuickOtherConstBendLength { get; set; }

	public bool MD_ApplyBottomX { get; set; } = true;

	public string MD_BottomXDiameter { get; set; } = "D12";

	public double MD_BottomXSpacing { get; set; } = 150.0;

	public bool MD_BottomXHasLeftHook { get; set; } = true;

	public double MD_BottomXLeftHookLength { get; set; } = 200.0;

	public bool MD_BottomXHasRightHook { get; set; } = true;

	public double MD_BottomXRightHookLength { get; set; } = 200.0;

	public bool MD_ApplyBottomY { get; set; } = true;

	public string MD_BottomYDiameter { get; set; } = "D12";

	public double MD_BottomYSpacing { get; set; } = 150.0;

	public bool MD_BottomYHasLeftHook { get; set; } = true;

	public double MD_BottomYLeftHookLength { get; set; } = 200.0;

	public bool MD_BottomYHasRightHook { get; set; } = true;

	public double MD_BottomYRightHookLength { get; set; } = 200.0;

	public bool MD_ApplyCover { get; set; }

	public int MD_Cover { get; set; } = 50;

	public bool MD_ApplyLayerSwap { get; set; }

	public bool MD_IsLayerSwapped { get; set; }

	internal static bool zwwKPSwUTaSXD8sN8fij()
	{
		return kls4RVwUcKu5qjxrLaDR == null;
	}
}

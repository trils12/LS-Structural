using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

[Regeneration(RegenerationOption.Manual)]
[Transaction(TransactionMode.ReadOnly)]
public sealed class HtTankSelfTestCommand : IExternalCommand
{
	private static object vsk9kGQNq7UrgUBF0KT3;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (string code in TankPresetLibrary.Codes)
			{
				num += mQbe0pEXyl5(code, stringBuilder);
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine((num != 0) ? ("KET QUA: FAIL (" + num + " loi)") : "KET QUA: PASS");
			TaskDialog taskDialog = new TaskDialog("HtTank - Tu kiem GD1");
			taskDialog.MainInstruction = ((num == 0) ? "PASS" : "FAIL");
			taskDialog.MainContent = stringBuilder.ToString();
			taskDialog.Show();
			return (num != 0) ? Result.Failed : Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	private static int mQbe0pEXyl5(string string_0, StringBuilder stringBuilder_0)
	{
		int num = 0;
		TankModel tankModel = TankPresetLibrary.dZZeSNYwTCb(string_0);
		TankRebarConfig tankRebarConfig = TankPresetLibrary.lnveScPxvPu(string_0);
		TankGeometry tankGeometry = TankGeometryCalculator.j0VeWTCvHwe(tankModel);
		List<TankRebarItem> list = TankRebarScheduleBuilder.crVeW2o4wk9(tankModel, tankRebarConfig);
		TankQuantitySummary tankQuantitySummary = TankQuantityCalculator.BU2eWtBrxUv(tankModel, tankGeometry, list);
		stringBuilder_0.AppendLine("=== " + string_0 + " - " + tankModel.Name + " ===");
		stringBuilder_0.AppendLine(string.Format(CultureInfo.InvariantCulture, "Long be: {0:0} x {1:0} x {2:0} mm | Ngoai: {3:0} x {4:0} | Cao tong: {5:0}", tankModel.InnerLength, tankModel.InnerWidth, tankModel.InnerHeight, tankGeometry.OuterLength, tankGeometry.OuterWidth, tankGeometry.TotalHeight));
		stringBuilder_0.AppendLine(string.Format(CultureInfo.InvariantCulture, "Dung tich huu ich: {0:0.00} m3 | BT: {1:0.00} m3 | Thep: {2:0.0} kg ({3:0.0} kg/m3)", tankGeometry.UsefulVolume, tankQuantitySummary.ConcreteVolume, tankQuantitySummary.RebarWeight, tankQuantitySummary.SteelRatio));
		stringBuilder_0.AppendLine("So nhom thep: " + list.Count + " | So canh bao: " + tankGeometry.Warnings.Count);
		foreach (string warning in tankGeometry.Warnings)
		{
			stringBuilder_0.AppendLine("  ! " + warning);
		}
		num += Check(stringBuilder_0, "BT > 0", tankQuantitySummary.ConcreteVolume > 0.0);
		num += Check(stringBuilder_0, "Thep > 0", tankQuantitySummary.RebarWeight > 0.0);
		num += Check(stringBuilder_0, "Ham luong thep 20-250 kg/m3", !(tankQuantitySummary.SteelRatio < 20.0) && tankQuantitySummary.SteelRatio <= 250.0);
		double num2 = 0.0;
		foreach (double compartmentVolume in tankGeometry.CompartmentVolumes)
		{
			num2 += compartmentVolume;
		}
		num += Check(stringBuilder_0, "Tong ngan = dung tich huu ich", Math.Abs(num2 - tankGeometry.UsefulVolume) < 1E-09);
		double num3 = 0.0;
		foreach (double value in tankQuantitySummary.RebarByDia.Values)
		{
			num3 += value;
		}
		num += Check(stringBuilder_0, "Tong thep theo D = tong thep", Math.Abs(num3 - tankQuantitySummary.RebarWeight) < 1E-06);
		if (tankModel.Kind != TankKind.Septic)
		{
			num += Check(stringBuilder_0, "BN: so ngan dung ty le", tankGeometry.CompartmentLengths.Count == tankModel.CompartmentRatios.Length);
			num += Check(stringBuilder_0, "BN: dung tich >= 2 m3", tankGeometry.UsefulVolume >= 2.0);
		}
		else
		{
			num += Check(stringBuilder_0, "TH: dung tich huu ich >= 3 m3", tankGeometry.UsefulVolume >= tankModel.MinVolume - 1E-09);
			num += Check(stringBuilder_0, "TH: so ngan dung ty le", tankGeometry.CompartmentLengths.Count == tankModel.CompartmentRatios.Length);
			num += Check(stringBuilder_0, "TH: rong >= 900", tankModel.InnerWidth >= 900.0);
		}
		if (tankModel.WallMaterial == TankWallMaterial.Brick)
		{
			num += Check(stringBuilder_0, "Gach: co khoi xay, khong co BT thanh", !(tankGeometry.VolBrick <= 0.0) && tankGeometry.VolWall == 0.0);
		}
		if (tankModel.IsBrick() && !(tankModel.BeamTop() <= 0.0))
		{
			num += Check(stringBuilder_0, "Gach: co thep giang", TankRebarScheduleBuilder.Find(list, "BEAM_MAIN") != null);
		}
		if (tankModel.IsPrecast())
		{
			num += Check(stringBuilder_0, "Tam dan: co tam + thep tam dan", tankGeometry.SlabCount > 0 && TankRebarScheduleBuilder.Find(list, "SLAB_MAIN") != null);
		}
		TankDesignContext tankDesignContext = new TankDesignContext(tankModel, tankRebarConfig);
		List<TankDrawingPage> list2 = TankDrawingPageLayout.zw1eyEC9Evy(tankModel, tankRebarConfig);
		stringBuilder_0.AppendLine("So to ban ve: " + list2.Count + " (ty le 1:" + ((list2.Count > 0) ? list2[0].FrameScale : 0) + ")");
		num += Check(stringBuilder_0, "Co it nhat 1 to ban ve", list2.Count >= 1);
		num += Check(stringBuilder_0, "Tat ca to co noi dung", list2.TrueForAll((TankDrawingPage p) => !SceneComposer.IsEmpty(p.Scene)));
		num += Check(stringBuilder_0, "Mat bang co net", TankPlanDrawer.UoNeIErKw2u(tankDesignContext, 25.0).Lines.Count + TankPlanDrawer.UoNeIErKw2u(tankDesignContext, 25.0).Polys.Count > 0);
		num += Check(stringBuilder_0, "Mat cat thep co thanh thep", TankRebarPlanDrawer.mL9eyxEGT7V(tankDesignContext, 25.0).Circles.Count > 0);
		string path = Path.Combine(Path.GetTempPath(), "HtTank_selftest");
		try
		{
			SceneDxfExporter.Export(Path.Combine(path, string_0 + ".dxf"), string_0, tankModel.Name, list2);
			TankCsvExporter.Export(Path.Combine(path, string_0 + ".csv"), tankDesignContext);
			num += Check(stringBuilder_0, "Ghi DXF", File.Exists(Path.Combine(path, string_0 + ".dxf")));
			num += Check(stringBuilder_0, "Ghi CSV", File.Exists(Path.Combine(path, string_0 + ".csv")));
		}
		catch (Exception ex)
		{
			num += Check(stringBuilder_0, "Xuat file: " + ex.Message, ok: false);
		}
		stringBuilder_0.AppendLine();
		return num;
	}

	private static int Check(StringBuilder sb, string name, bool ok)
	{
		sb.AppendLine((ok ? "  [OK]   " : "  [LOI]  ") + name);
		return (!ok) ? 1 : 0;
	}

	internal static bool F2bksKQNg75gIuuVL7w0()
	{
		return vsk9kGQNq7UrgUBF0KT3 == null;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class WarehouseSteelModelGenerator
{
	private static object nIK7g4Q5FiyOUMoDYL1H;

	public static HtSteelModel VOnMwER8jla(string string_0, string string_1, HtWarehouseParameters htWarehouseParameters_0)
	{
		HtSteelModel htSteelModel = new HtSteelModel
		{
			ProjectId = string_0,
			Name = string_1
		};
		Apply(htSteelModel, "GEN-WAREHOUSE-1", htWarehouseParameters_0);
		return htSteelModel;
	}

	public static void Apply(HtSteelModel model, string generatorId, HtWarehouseParameters parameters)
	{
		if (model != null)
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (Enum.TryParse<FramePresetType>(parameters.Preset, out var result))
			{
				model.Parts.RemoveAll((HtPart part) => string.Equals(part.SourceId, generatorId, StringComparison.Ordinal));
				HashSet<string> hashSet_ = new HashSet<string>(model.DetachedPartIds, StringComparer.Ordinal);
				HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
				iVSMw4XNJdf(model, generatorId, result, parameters, hashSet_, hashSet);
				HashSet<string> BQ5JFno5lSa = new HashSet<string>(model.Parts.Select((HtPart p) => p.Id), StringComparer.Ordinal);
				model.Assemblies.RemoveAll((HtAssembly assembly) => !BQ5JFno5lSa.Contains(assembly.MainPartId));
				foreach (HtPart TreJFHG0oHo in model.Parts)
				{
					if (hashSet.Contains(TreJFHG0oHo.Id) && !model.Assemblies.Exists((HtAssembly a) => a.Id == TreJFHG0oHo.AssemblyId))
					{
						model.Assemblies.Add(new HtAssembly
						{
							Id = TreJFHG0oHo.AssemblyId,
							Mark = TreJFHG0oHo.Mark,
							MainPartId = TreJFHG0oHo.Id,
							PartIds = new List<string> { TreJFHG0oHo.Id }
						});
					}
				}
				model.Generators.RemoveAll((HtGeneratorRecord g) => g.Id == generatorId);
				model.Generators.Add(new HtGeneratorRecord
				{
					Id = generatorId,
					Kind = "Warehouse",
					ParametersJson = JsonConvert.SerializeObject(parameters)
				});
				model.ModifiedUtc = DateTime.UtcNow;
				return;
			}
			throw new ArgumentException("Preset khong hop le: " + parameters.Preset);
		}
		throw new ArgumentNullException("model");
	}

	private static void iVSMw4XNJdf(HtSteelModel htSteelModel_0, string string_0, FramePresetType framePresetType_0, HtWarehouseParameters htWarehouseParameters_0, HashSet<string> hashSet_0, HashSet<string> hashSet_1)
	{
		double J25JFm4wTOe = Math.Max(6000.0, htWarehouseParameters_0.SpanMm);
		double N25JFlxMdI4 = Math.Max(3000.0, htWarehouseParameters_0.EaveHeightMm);
		double LZYJFMue21b = Math.Max(0.02, htWarehouseParameters_0.RoofPitchPercent / 100.0);
		double num = Math.Max(3000.0, htWarehouseParameters_0.FrameSpacingMm);
		int num2 = Math.Max(2, Math.Min(50, htWarehouseParameters_0.FrameCount));
		bool includeSecondary = htWarehouseParameters_0.IncludeSecondary;
		bool flag = htWarehouseParameters_0.IncludeCrane || framePresetType_0 == FramePresetType.K07CoCauTruc;
		bool flag2 = htWarehouseParameters_0.IncludeMezzanine || framePresetType_0 == FramePresetType.K08CoSanLung;
		bool flag3 = htWarehouseParameters_0.IncludeLeanTo || framePresetType_0 == FramePresetType.K05PortalMaiPhu;
		bool includeSkylight = htWarehouseParameters_0.IncludeSkylight;
		double w5ZJFxEUYk1 = J25JFm4wTOe * 0.5;
		double num3 = Math.Atan(LZYJFMue21b) * 180.0 / Math.PI;
		double RyhJF3Tr6Vl = Ln1MwYKuaow(J25JFm4wTOe * 0.012, 350.0, 500.0);
		double kV0JFeg91bW = Ln1MwYKuaow(J25JFm4wTOe * 0.023, 600.0, 900.0);
		double zOPJFNtH85l = Ln1MwYKuaow(J25JFm4wTOe * 0.014, 400.0, 550.0);
		double wUYJFcyOLqs = Ln1MwYKuaow(J25JFm4wTOe * 0.018, 500.0, 680.0);
		double MSQJFjWC3UY = QeNMwFGbLTL(w5ZJFxEUYk1 * 0.28);
		HtISection htISection_ = kSCMwk758oq(string.Format(CultureInfo.InvariantCulture, "CT-I-({0:0}-{1:0})x250x8x14", RyhJF3Tr6Vl, kV0JFeg91bW), RyhJF3Tr6Vl, kV0JFeg91bW, 250.0, 250.0, 8.0, 14.0);
		HtISection htISection_2 = kSCMwk758oq(string.Format(CultureInfo.InvariantCulture, "K1-I-({0:0}-{1:0})x250x8x12", kV0JFeg91bW, zOPJFNtH85l), kV0JFeg91bW, zOPJFNtH85l, 250.0, 240.0, 8.0, 12.0);
		HtISection htISection_3 = kSCMwk758oq(string.Format(CultureInfo.InvariantCulture, "K2-I-({0:0}-{1:0})x240x8x12", zOPJFNtH85l, wUYJFcyOLqs), zOPJFNtH85l, wUYJFcyOLqs, 240.0, 240.0, 8.0, 12.0);
		HtISection htISection_4 = kSCMwk758oq(string.Format(CultureInfo.InvariantCulture, "K2-I-({0:0}-{1:0})x240x8x12", wUYJFcyOLqs, zOPJFNtH85l), wUYJFcyOLqs, zOPJFNtH85l, 240.0, 240.0, 8.0, 12.0);
		HtISection htISection_5 = kSCMwk758oq(string.Format(CultureInfo.InvariantCulture, "K1-I-({0:0}-{1:0})x250x8x12", zOPJFNtH85l, kV0JFeg91bW), zOPJFNtH85l, kV0JFeg91bW, 240.0, 250.0, 8.0, 12.0);
		HtISection htISection = UniformI("CDH-H250x175x7x11", 250.0, 175.0, 7.0, 11.0);
		HtISection htISection_6 = UniformI("TC-H200x100x5.5x8", 200.0, 100.0, 5.5, 8.0);
		HtISection htISection_7 = UniformI("TC-H150x100x5x7", 150.0, 100.0, 5.0, 7.0);
		HtISection htISection_8 = UniformI("GM-L75x75x6", 75.0, 75.0, 6.0, 6.0);
		HtISection htISection_9 = UniformI("GC-L90x90x8", 90.0, 90.0, 8.0, 8.0);
		HtISection htISection_10 = UniformI("XG-Z200x68x20x2.2", 200.0, 68.0, 2.2, 2.5);
		HtISection htISection2 = UniformI("XG-C200x65x20x2.0", 200.0, 65.0, 2.0, 2.5);
		HtISection htISection_11 = UniformI("TG-D12", 16.0, 16.0, 12.0, 4.0);
		bool WqaJFiv4qjM = framePresetType_0 == FramePresetType.K03MotMaiDoc;
		bool wh3JF9bPFl9 = framePresetType_0 == FramePresetType.K06KeoDan;
		int num4 = ((framePresetType_0 == FramePresetType.K02HaiMaiLech) ? 1 : ((framePresetType_0 == FramePresetType.K04NhieuNhip) ? 2 : 0));
		HtISection htISection_12 = UniformI("CG-H300x250x8x12", 300.0, 250.0, 8.0, 12.0);
		double num5 = BDCMQnLYEU6(MSQJFjWC3UY);
		double num6 = BDCMQnLYEU6(w5ZJFxEUYk1);
		double num7 = ((!WqaJFiv4qjM) ? N25JFlxMdI4 : BDCMQnLYEU6(J25JFm4wTOe - kV0JFeg91bW));
		double oQYJFTRXIdb = Math.Max(1000.0, N25JFlxMdI4 - 16.0 - 25.0);
		double double_ = (kV0JFeg91bW - RyhJF3Tr6Vl) / oQYJFTRXIdb;
		double num8 = Math.Max(1000.0, num7 - 16.0 - 25.0);
		double num9 = (kV0JFeg91bW - RyhJF3Tr6Vl) / num8;
		double num10 = kV0JFeg91bW + 24.0;
		double num11 = MSQJFjWC3UY - 20.0;
		double num12 = MSQJFjWC3UY + 20.0;
		double num13 = w5ZJFxEUYk1 - 22.0;
		double num14 = w5ZJFxEUYk1 + 22.0;
		double num15 = J25JFm4wTOe - MSQJFjWC3UY - 20.0;
		double num16 = J25JFm4wTOe - MSQJFjWC3UY + 20.0;
		double num17 = J25JFm4wTOe - kV0JFeg91bW - 24.0;
		for (int i = 0; i < num2; i++)
		{
			double y = (double)i * num;
			string text = string.Format(CultureInfo.InvariantCulture, "K01:F{0:000}", i + 1);
			QbdMQVDsSb0(text + ":C-L", HtPartKind.Column, "Column", "C-L", new HtPoint3(0.0, y, 25.0), new HtPoint3(0.0, y, N25JFlxMdI4 - 16.0), htISection_, HtSectionAnchor.BottomCenter, -90.0);
			QbdMQVDsSb0(text + ":C-R", HtPartKind.Column, "Column", "C-R", new HtPoint3(J25JFm4wTOe, y, 25.0), new HtPoint3(J25JFm4wTOe, y, num7 - 16.0), htISection_, HtSectionAnchor.BottomCenter, 90.0);
			for (int j = 1; j <= num4; j++)
			{
				double num18 = J25JFm4wTOe * (double)j / (double)(num4 + 1);
				double z = BDCMQnLYEU6(num18) - IK9MQsjb4M4(num18) - 18.0;
				QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "{0}:CG-{1}", text, j), HtPartKind.Column, "GableColumn", "CG-" + j, new HtPoint3(num18, y, 18.0), new HtPoint3(num18, y, z), htISection_12, HtSectionAnchor.Center, 90.0);
			}
			QbdMQVDsSb0(text + ":K1-L", HtPartKind.Beam, "Rafter", "K1-L", new HtPoint3(num10, y, BDCMQnLYEU6(num10)), new HtPoint3(num11, y, BDCMQnLYEU6(num11)), htISection_2, HtSectionAnchor.TopCenter, 0.0, double_);
			QbdMQVDsSb0(text + ":K2-L", HtPartKind.Beam, "Rafter", "K2-L", new HtPoint3(num12, y, BDCMQnLYEU6(num12)), new HtPoint3(num13, y, BDCMQnLYEU6(num13)), htISection_3, HtSectionAnchor.TopCenter);
			QbdMQVDsSb0(text + ":K2-R", HtPartKind.Beam, "Rafter", "K2-R", new HtPoint3(num14, y, BDCMQnLYEU6(num14)), new HtPoint3(num15, y, BDCMQnLYEU6(num15)), htISection_4, HtSectionAnchor.TopCenter);
			QbdMQVDsSb0(text + ":K1-R", HtPartKind.Beam, "Rafter", "K1-R", new HtPoint3(num16, y, BDCMQnLYEU6(num16)), new HtPoint3(num17, y, BDCMQnLYEU6(num17)), htISection_5, HtSectionAnchor.TopCenter, 0.0, 0.0, 0.0 - num9);
		}
		int num19 = ((J25JFm4wTOe < 24000.0) ? 3 : 5);
		double num20 = J25JFm4wTOe / (double)num19;
		double[] array = ((num2 <= 1) ? new double[1] : new double[2]
		{
			0.0,
			(double)(num2 - 1) * num
		});
		for (int k = 0; k < array.Length; k++)
		{
			double y2 = array[k];
			string arg = ((k != 0) ? "EW2" : "EW1");
			for (int l = 1; l < num19; l++)
			{
				double num21 = (double)l * num20;
				double z2 = BDCMQnLYEU6(num21) - IK9MQsjb4M4(num21) - 14.0;
				QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "SYS:GABLE:{0}:C{1}", arg, l), HtPartKind.Column, "GableColumn", "CDH-" + l, new HtPoint3(num21, y2, 18.0), new HtPoint3(num21, y2, z2), htISection, HtSectionAnchor.Center);
			}
		}
		if (includeSecondary && num2 >= 2)
		{
			HashSet<int> hashSet = new HashSet<int> { 0 };
			if (num2 >= 3)
			{
				hashSet.Add(num2 - 2);
			}
			double num22 = kV0JFeg91bW + 180.0;
			double num23 = w5ZJFxEUYk1 - 220.0;
			int num24 = Math.Max(4, (int)Math.Ceiling((num23 - num22) / 1450.0));
			List<double> list = new List<double>();
			for (int m = 0; m <= num24; m++)
			{
				double num25 = num22 + (num23 - num22) * (double)m / (double)num24;
				if (!(Math.Abs(num25 - MSQJFjWC3UY) >= 200.0))
				{
					num25 = ((num25 >= MSQJFjWC3UY) ? (MSQJFjWC3UY + 210.0) : (MSQJFjWC3UY - 210.0));
				}
				list.Add(Math.Round(num25));
			}
			List<double> list2 = new List<double>();
			for (double num26 = 1200.0; num26 <= N25JFlxMdI4 - 300.0; num26 += 1550.0)
			{
				list2.Add(num26);
			}
			if (list2.Count == 0 || N25JFlxMdI4 - 220.0 - list2[list2.Count - 1] > 650.0)
			{
				list2.Add(N25JFlxMdI4 - 220.0);
			}
			double num27 = N25JFlxMdI4 - kV0JFeg91bW - 180.0;
			double num28 = DCiMQUX4DVS(num27, true);
			double num29 = DCiMQUX4DVS(num27, false);
			double num30 = num27 * 0.52;
			double num31 = DCiMQUX4DVS(num30, true);
			double num32 = DCiMQUX4DVS(num30, false);
			double num33 = DCiMQUX4DVS(320.0, true);
			double num34 = DCiMQUX4DVS(320.0, false);
			for (int n = 0; n < num2 - 1; n++)
			{
				double num35 = (double)n * num;
				double num36 = (double)(n + 1) * num;
				string text2 = string.Format(CultureInfo.InvariantCulture, "B{0:00}", n + 1);
				QbdMQVDsSb0("SYS:STRUT:" + text2 + ":EAVE-L", HtPartKind.Beam, "TieStrut", "TC-VAI", new HtPoint3(num28, num35 + 16.0, num27), new HtPoint3(num28, num36 - 16.0, num27), htISection_6, HtSectionAnchor.Center);
				QbdMQVDsSb0("SYS:STRUT:" + text2 + ":EAVE-R", HtPartKind.Beam, "TieStrut", "TC-VAI", new HtPoint3(num29, num35 + 16.0, num27), new HtPoint3(num29, num36 - 16.0, num27), htISection_6, HtSectionAnchor.Center);
				double z3 = num5 - zOPJFNtH85l * 0.5;
				QbdMQVDsSb0("SYS:STRUT:" + text2 + ":SPL-L", HtPartKind.Beam, "TieStrut", "TC-MAI", new HtPoint3(MSQJFjWC3UY - 180.0, num35 + 16.0, z3), new HtPoint3(MSQJFjWC3UY - 180.0, num36 - 16.0, z3), htISection_7, HtSectionAnchor.Center);
				QbdMQVDsSb0("SYS:STRUT:" + text2 + ":SPL-R", HtPartKind.Beam, "TieStrut", "TC-MAI", new HtPoint3(J25JFm4wTOe - MSQJFjWC3UY + 180.0, num35 + 16.0, z3), new HtPoint3(J25JFm4wTOe - MSQJFjWC3UY + 180.0, num36 - 16.0, z3), htISection_7, HtSectionAnchor.Center);
				double z4 = num6 - wUYJFcyOLqs * 0.5;
				QbdMQVDsSb0("SYS:STRUT:" + text2 + ":RIDGE", HtPartKind.Beam, "TieStrut", "TC-DINH", new HtPoint3(w5ZJFxEUYk1 - 220.0, num35 + 16.0, z4), new HtPoint3(w5ZJFxEUYk1 - 220.0, num36 - 16.0, z4), htISection_7, HtSectionAnchor.Center);
				if (hashSet.Contains(n))
				{
					(double, double)[] array2 = new (double, double)[4]
					{
						(kV0JFeg91bW + 260.0, MSQJFjWC3UY - 220.0),
						(MSQJFjWC3UY + 220.0, w5ZJFxEUYk1 - 240.0),
						(w5ZJFxEUYk1 + 240.0, J25JFm4wTOe - MSQJFjWC3UY - 220.0),
						(J25JFm4wTOe - MSQJFjWC3UY + 220.0, J25JFm4wTOe - kV0JFeg91bW - 260.0)
					};
					for (int num37 = 0; num37 < array2.Length; num37++)
					{
						double item = array2[num37].Item1;
						double item2 = array2[num37].Item2;
						double z5 = BDCMQnLYEU6(item) - 110.0;
						double z6 = BDCMQnLYEU6(item2) - 110.0;
						string text3 = string.Format(CultureInfo.InvariantCulture, "Z{0}", num37 + 1);
						QbdMQVDsSb0("SYS:RBRACE:" + text2 + ":" + text3 + ":D1", HtPartKind.Beam, "Bracing", "GM-X", new HtPoint3(item, num35 + 140.0, z5), new HtPoint3(item2, num36 - 140.0, z6), htISection_8, HtSectionAnchor.Center);
						QbdMQVDsSb0("SYS:RBRACE:" + text2 + ":" + text3 + ":D2", HtPartKind.Beam, "Bracing", "GM-X", new HtPoint3(item2, num35 + 140.0, z6), new HtPoint3(item, num36 - 140.0, z5), htISection_8, HtSectionAnchor.Center);
					}
					for (int num38 = 0; num38 < 2; num38++)
					{
						bool flag4 = num38 == 0;
						double x = ((!flag4) ? num34 : num33);
						double x2 = ((!flag4) ? num32 : num31);
						double x3 = ((!flag4) ? num29 : num28);
						string text4 = ((!flag4) ? "R" : "L");
						QbdMQVDsSb0("SYS:WBRACE:" + text2 + ":" + text4 + ":B1", HtPartKind.Beam, "Bracing", "GC-X", new HtPoint3(x, num35 + 140.0, 320.0), new HtPoint3(x2, num36 - 140.0, num30), htISection_9, HtSectionAnchor.Center);
						QbdMQVDsSb0("SYS:WBRACE:" + text2 + ":" + text4 + ":B2", HtPartKind.Beam, "Bracing", "GC-X", new HtPoint3(x2, num35 + 140.0, num30), new HtPoint3(x, num36 - 140.0, 320.0), htISection_9, HtSectionAnchor.Center);
						QbdMQVDsSb0("SYS:WBRACE:" + text2 + ":" + text4 + ":MID", HtPartKind.Beam, "TieStrut", "TC-COT", new HtPoint3(x2, num35 + 16.0, num30), new HtPoint3(x2, num36 - 16.0, num30), htISection_7, HtSectionAnchor.Center);
						QbdMQVDsSb0("SYS:WBRACE:" + text2 + ":" + text4 + ":T1", HtPartKind.Beam, "Bracing", "GC-X", new HtPoint3(x2, num35 + 140.0, num30), new HtPoint3(x3, num36 - 140.0, num27), htISection_9, HtSectionAnchor.Center);
						QbdMQVDsSb0("SYS:WBRACE:" + text2 + ":" + text4 + ":T2", HtPartKind.Beam, "Bracing", "GC-X", new HtPoint3(x3, num35 + 140.0, num27), new HtPoint3(x2, num36 - 140.0, num30), htISection_9, HtSectionAnchor.Center);
					}
				}
				for (int num39 = 0; num39 < list.Count; num39++)
				{
					double num40 = list[num39];
					double z7 = BDCMQnLYEU6(num40);
					string string_1 = "XG-M" + (num39 + 1);
					QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "SYS:PURLIN:{0}:L{1:00}", text2, num39 + 1), HtPartKind.Beam, "Purlin", string_1, new HtPoint3(num40, num35, z7), new HtPoint3(num40, num36, z7), htISection_10, HtSectionAnchor.BottomCenter, 0.0 - num3);
					double num41 = J25JFm4wTOe - num40;
					double z8 = BDCMQnLYEU6(num41);
					QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "SYS:PURLIN:{0}:R{1:00}", text2, num39 + 1), HtPartKind.Beam, "Purlin", string_1, new HtPoint3(num41, num35, z8), new HtPoint3(num41, num36, z8), htISection_10, HtSectionAnchor.BottomCenter, num3, 0.0, 0.0, true);
				}
				double num42 = num3 * Math.PI / 180.0;
				double jBXJFZOsb0J = Math.Sin(num42);
				double RkaJFPEL6cQ = Math.Cos(num42);
				double[] array3 = new double[2]
				{
					num35 + num / 3.0,
					num35 + 2.0 * num / 3.0
				};
				for (int num43 = 0; num43 < array3.Length; num43++)
				{
					double num44 = array3[num43];
					string arg2 = "R" + (num43 + 1);
					for (int num45 = 0; num45 + 1 < list.Count; num45++)
					{
						double num46 = list[num45];
						double num47 = list[num45 + 1];
						QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "SYS:SAGROD:{0}:{1}:L{2:00}", text2, arg2, num45 + 1), HtPartKind.Beam, "SagRod", "TG-D12", DTrMQLWE6QJ(num46, num44, 152.0), DTrMQLWE6QJ(num47, num44, 44.0), htISection_11, HtSectionAnchor.Center);
						double double_2 = J25JFm4wTOe - num47;
						double double_3 = J25JFm4wTOe - num46;
						QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "SYS:SAGROD:{0}:{1}:R{2:00}", text2, arg2, num45 + 1), HtPartKind.Beam, "SagRod", "TG-D12", GDIMQCMF4Zr(double_2, num44, 44.0), GDIMQCMF4Zr(double_3, num44, 152.0), htISection_11, HtSectionAnchor.Center);
					}
					if (list.Count >= 1)
					{
						double num48 = list[list.Count - 1];
						double double_4 = J25JFm4wTOe - num48;
						QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "SYS:SAGROD:{0}:{1}:APEX", text2, arg2), HtPartKind.Beam, "SagRod", "TG-D12", DTrMQLWE6QJ(num48, num44, 152.0), GDIMQCMF4Zr(double_4, num44, 152.0), htISection_11, HtSectionAnchor.Center);
					}
					double x4 = (0.0 - htISection2.DepthStart) * 0.5;
					double x5 = J25JFm4wTOe + htISection2.DepthStart * 0.5;
					for (int num49 = 0; num49 + 1 < list2.Count; num49++)
					{
						double z9 = list2[num49];
						double z10 = list2[num49 + 1];
						QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "SYS:WSAGROD:{0}:{1}:L{2:00}", text2, arg2, num49 + 1), HtPartKind.Beam, "SagRod", "TG-D12", new HtPoint3(x4, num44, z9), new HtPoint3(x4, num44, z10), htISection_11, HtSectionAnchor.Center);
						QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "SYS:WSAGROD:{0}:{1}:R{2:00}", text2, arg2, num49 + 1), HtPartKind.Beam, "SagRod", "TG-D12", new HtPoint3(x5, num44, z9), new HtPoint3(x5, num44, z10), htISection_11, HtSectionAnchor.Center);
					}
				}
				double num50 = htISection2.DepthStart * 0.5;
				for (int num51 = 0; num51 < list2.Count; num51++)
				{
					double z11 = list2[num51];
					string string_2 = "XG-V" + (num51 + 1);
					QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "SYS:GIRT:{0}:L{1:00}", text2, num51 + 1), HtPartKind.Beam, "Girt", string_2, new HtPoint3(0.0 - num50, num35, z11), new HtPoint3(0.0 - num50, num36, z11), htISection2, HtSectionAnchor.Center, -90.0);
					QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "SYS:GIRT:{0}:R{1:00}", text2, num51 + 1), HtPartKind.Beam, "Girt", string_2, new HtPoint3(J25JFm4wTOe + num50, num35, z11), new HtPoint3(J25JFm4wTOe + num50, num36, z11), htISection2, HtSectionAnchor.Center, 90.0, 0.0, 0.0, true);
				}
				HtPoint3 DTrMQLWE6QJ(double num86, double y13, double num87)
				{
					return new HtPoint3(num86 - num87 * jBXJFZOsb0J, y13, BDCMQnLYEU6(num86) + num87 * RkaJFPEL6cQ);
				}
				HtPoint3 GDIMQCMF4Zr(double num86, double y13, double num87)
				{
					return new HtPoint3(num86 + num87 * jBXJFZOsb0J, y13, BDCMQnLYEU6(num86) + num87 * RkaJFPEL6cQ);
				}
			}
			List<double> list3 = new List<double>(list2);
			for (double num52 = N25JFlxMdI4 + 750.0; num52 <= num6 - 350.0; num52 += 1350.0)
			{
				list3.Add(num52);
			}
			double num53 = htISection.DepthStart * 0.5 + htISection2.DepthStart * 0.5;
			for (int num54 = 0; num54 < array.Length; num54++)
			{
				double y3 = array[num54] + ((num54 != 0) ? num53 : (0.0 - num53));
				double double_5 = ((num54 != 0) ? (-90.0) : 90.0);
				bool bool_ = num54 == 0;
				string arg3 = ((num54 != 0) ? "EW2" : "EW1");
				for (int num55 = 0; num55 < list3.Count; num55++)
				{
					double num56 = list3[num55];
					double val = 0.0;
					double val2 = J25JFm4wTOe;
					if (!(num56 <= N25JFlxMdI4 - 80.0) && LZYJFMue21b > 0.0001)
					{
						double num57 = kV0JFeg91bW + Math.Max(0.0, (num56 + 80.0 - N25JFlxMdI4) / LZYJFMue21b);
						val = Math.Min(w5ZJFxEUYk1 - 200.0, num57);
						val2 = Math.Max(w5ZJFxEUYk1 + 200.0, J25JFm4wTOe - num57);
					}
					for (int num58 = 0; num58 < num19; num58++)
					{
						double num59 = Math.Max(val, (double)num58 * num20);
						double num60 = Math.Min(val2, (double)(num58 + 1) * num20);
						if (num60 - num59 >= 350.0)
						{
							QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "SYS:EWGIRT:{0}:Z{1}:S{2}", arg3, num55 + 1, num58 + 1), HtPartKind.Beam, "Girt", "XG-DH" + (num55 + 1), new HtPoint3(num59, y3, num56), new HtPoint3(num60, y3, num56), htISection2, HtSectionAnchor.Center, double_5, 0.0, 0.0, bool_);
						}
					}
				}
			}
		}
		if (flag)
		{
			double num61 = Math.Round(N25JFlxMdI4 * 0.72 / 100.0) * 100.0;
			double num62 = 650.0;
			double num63 = RyhJF3Tr6Vl + 450.0;
			double x6 = J25JFm4wTOe - num63;
			HtISection htISection_13 = kSCMwk758oq("VC-I-(450-250)x220x8x12", 450.0, 250.0, 220.0, 220.0, 8.0, 12.0);
			HtISection htISection_14 = UniformI("DCT-H600x250x10x16", 600.0, 250.0, 10.0, 16.0);
			for (int num64 = 0; num64 < num2; num64++)
			{
				double y4 = (double)num64 * num;
				string text5 = string.Format(CultureInfo.InvariantCulture, "CRANE:F{0:000}", num64 + 1);
				QbdMQVDsSb0(text5 + ":VC-L", HtPartKind.Beam, "CraneBeam", "VC-L", new HtPoint3(450.0, y4, num61), new HtPoint3(450.0 + num62, y4, num61), htISection_13, HtSectionAnchor.TopCenter);
				QbdMQVDsSb0(text5 + ":VC-R", HtPartKind.Beam, "CraneBeam", "VC-R", new HtPoint3(J25JFm4wTOe - 450.0 - num62, y4, num61), new HtPoint3(J25JFm4wTOe - 450.0, y4, num61), htISection_13, HtSectionAnchor.TopCenter);
			}
			for (int num65 = 0; num65 < num2 - 1; num65++)
			{
				double y5 = (double)num65 * num;
				double y6 = (double)(num65 + 1) * num;
				string text6 = string.Format(CultureInfo.InvariantCulture, "CRANE:B{0:00}", num65 + 1);
				QbdMQVDsSb0(text6 + ":DCT-L", HtPartKind.Beam, "CraneBeam", "DCT-1", new HtPoint3(num63, y5, num61 + 300.0), new HtPoint3(num63, y6, num61 + 300.0), htISection_14, HtSectionAnchor.Center);
				QbdMQVDsSb0(text6 + ":DCT-R", HtPartKind.Beam, "CraneBeam", "DCT-1", new HtPoint3(x6, y5, num61 + 300.0), new HtPoint3(x6, y6, num61 + 300.0), htISection_14, HtSectionAnchor.Center);
			}
		}
		if (flag2)
		{
			double z12 = Math.Min(4200.0, N25JFlxMdI4 * 0.55);
			HtISection htISection_15 = UniformI("CSL-H300x300x10x15", 300.0, 300.0, 10.0, 15.0);
			HtISection htISection_16 = UniformI("DSL-H450x200x8x12", 450.0, 200.0, 8.0, 12.0);
			HtISection htISection_17 = UniformI("DSP-H250x125x6x9", 250.0, 125.0, 6.0, 9.0);
			int num66 = Math.Min(num2, 3);
			int num67 = 3;
			double num68 = J25JFm4wTOe / 4.0;
			for (int num69 = 0; num69 < num66; num69++)
			{
				double y7 = (double)num69 * num;
				string text7 = string.Format(CultureInfo.InvariantCulture, "MEZZ:F{0:00}", num69 + 1);
				for (int num70 = 1; num70 <= num67; num70++)
				{
					double x7 = (double)num70 * num68;
					QbdMQVDsSb0(text7 + ":CSL-" + num70, HtPartKind.Column, "MezzanineColumn", "CSL-1", new HtPoint3(x7, y7, 0.0), new HtPoint3(x7, y7, z12), htISection_15, HtSectionAnchor.Center);
				}
				QbdMQVDsSb0(text7 + ":DSL", HtPartKind.Beam, "MezzanineBeam", "DSL-1", new HtPoint3(400.0, y7, z12), new HtPoint3(J25JFm4wTOe - 400.0, y7, z12), htISection_16, HtSectionAnchor.TopCenter);
			}
			for (int num71 = 0; num71 < num66 - 1; num71++)
			{
				double y8 = (double)num71 * num;
				double y9 = (double)(num71 + 1) * num;
				for (int num72 = 1; num72 <= 5; num72++)
				{
					double x8 = J25JFm4wTOe * (double)num72 / 6.0;
					QbdMQVDsSb0(string.Format(CultureInfo.InvariantCulture, "MEZZ:B{0}:SUB{1}", num71 + 1, num72), HtPartKind.Beam, "MezzanineBeam", "DSP-1", new HtPoint3(x8, y8, z12), new HtPoint3(x8, y9, z12), htISection_17, HtSectionAnchor.TopCenter);
				}
			}
		}
		if (flag3)
		{
			double num73 = Math.Round(J25JFm4wTOe * 0.22 / 100.0) * 100.0;
			double z13 = Math.Max(3200.0, N25JFlxMdI4 - 2000.0);
			double z14 = N25JFlxMdI4 - 600.0;
			HtISection htISection_18 = UniformI("CMP-H300x150x6.5x9", 300.0, 150.0, 6.5, 9.0);
			HtISection htISection_19 = kSCMwk758oq("KMP-I-(400-250)x180x6x10", 400.0, 250.0, 180.0, 180.0, 6.0, 10.0);
			for (int num74 = 0; num74 < num2; num74++)
			{
				double y10 = (double)num74 * num;
				string text8 = string.Format(CultureInfo.InvariantCulture, "LEANTO:F{0:000}", num74 + 1);
				QbdMQVDsSb0(text8 + ":C", HtPartKind.Column, "Column", "CMP-1", new HtPoint3(0.0 - num73, y10, 0.0), new HtPoint3(0.0 - num73, y10, z13), htISection_18, HtSectionAnchor.BottomCenter, -90.0);
				QbdMQVDsSb0(text8 + ":K", HtPartKind.Beam, "Rafter", "KMP-1", new HtPoint3(0.0 - num73, y10, z13), new HtPoint3(0.0, y10, z14), htISection_19, HtSectionAnchor.TopCenter);
			}
		}
		if (includeSkylight)
		{
			double num75 = Math.Max(1200.0, J25JFm4wTOe * 0.045);
			double num76 = 950.0;
			HtISection htISection_20 = UniformI("CT-H150x100x5x7", 150.0, 100.0, 5.0, 7.0);
			for (int num77 = 0; num77 < num2; num77++)
			{
				double y11 = (double)num77 * num;
				string text9 = string.Format(CultureInfo.InvariantCulture, "SKY:F{0:000}", num77 + 1);
				double num78 = BDCMQnLYEU6(w5ZJFxEUYk1 - num75);
				double num79 = num78 + num76;
				double z15 = num79 + num75 * LZYJFMue21b;
				QbdMQVDsSb0(text9 + ":CL", HtPartKind.Column, "Skylight", "CT-C1", new HtPoint3(w5ZJFxEUYk1 - num75, y11, num78), new HtPoint3(w5ZJFxEUYk1 - num75, y11, num79), htISection_20, HtSectionAnchor.Center, -90.0);
				QbdMQVDsSb0(text9 + ":CR", HtPartKind.Column, "Skylight", "CT-C1", new HtPoint3(w5ZJFxEUYk1 + num75, y11, num78), new HtPoint3(w5ZJFxEUYk1 + num75, y11, num79), htISection_20, HtSectionAnchor.Center, 90.0);
				QbdMQVDsSb0(text9 + ":RL", HtPartKind.Beam, "Skylight", "CT-K1", new HtPoint3(w5ZJFxEUYk1 - num75, y11, num79), new HtPoint3(w5ZJFxEUYk1, y11, z15), htISection_20, HtSectionAnchor.TopCenter);
				QbdMQVDsSb0(text9 + ":RR", HtPartKind.Beam, "Skylight", "CT-K1", new HtPoint3(w5ZJFxEUYk1, y11, z15), new HtPoint3(w5ZJFxEUYk1 + num75, y11, num79), htISection_20, HtSectionAnchor.TopCenter);
			}
		}
		htSteelModel_0.Grids.Clear();
		double num80 = (double)(num2 - 1) * num;
		List<double> list4 = new List<double> { 0.0 };
		for (int num81 = 1; num81 <= num4; num81++)
		{
			list4.Add(J25JFm4wTOe * (double)num81 / (double)(num4 + 1));
		}
		list4.Add(J25JFm4wTOe);
		for (int num82 = 0; num82 < list4.Count; num82++)
		{
			string name = ((char)(65 + num82)).ToString(CultureInfo.InvariantCulture);
			htSteelModel_0.Grids.Add(new HtGridLine
			{
				Name = name,
				Start = new HtPoint3(list4[num82], -2000.0, 0.0),
				End = new HtPoint3(list4[num82], num80 + 2000.0, 0.0)
			});
		}
		for (int num83 = 0; num83 < num2; num83++)
		{
			double y12 = (double)num83 * num;
			htSteelModel_0.Grids.Add(new HtGridLine
			{
				Name = (num83 + 1).ToString(CultureInfo.InvariantCulture),
				Start = new HtPoint3(-2000.0, y12, 0.0),
				End = new HtPoint3(J25JFm4wTOe + 2000.0, y12, 0.0)
			});
		}
		htSteelModel_0.Levels.Clear();
		htSteelModel_0.Levels.Add(new HtLevel
		{
			Name = "EL ±0.000",
			Title = "Mặt bằng Chân cột & Bu lông neo",
			ElevationMm = 0.0,
			BottomOffsetMm = -500.0,
			TopOffsetMm = 600.0
		});
		if (flag2)
		{
			double num84 = Math.Min(4200.0, N25JFlxMdI4 * 0.55);
			htSteelModel_0.Levels.Add(new HtLevel
			{
				Name = string.Format(CultureInfo.InvariantCulture, "EL +{0:0.000}", num84 / 1000.0),
				Title = "Mặt bằng Sàn lửng",
				ElevationMm = num84,
				BottomOffsetMm = -600.0,
				TopOffsetMm = 500.0
			});
		}
		if (flag)
		{
			double num85 = Math.Round(N25JFlxMdI4 * 0.72 / 100.0) * 100.0;
			htSteelModel_0.Levels.Add(new HtLevel
			{
				Name = string.Format(CultureInfo.InvariantCulture, "EL +{0:0.000}", num85 / 1000.0),
				Title = "Mặt bằng Dầm cầu trục",
				ElevationMm = num85,
				BottomOffsetMm = -500.0,
				TopOffsetMm = 700.0
			});
		}
		htSteelModel_0.Levels.Add(new HtLevel
		{
			Name = string.Format(CultureInfo.InvariantCulture, "EL +{0:0.000}", N25JFlxMdI4 / 1000.0),
			Title = "Mặt bằng Khung & Vai cột",
			ElevationMm = N25JFlxMdI4,
			BottomOffsetMm = -900.0,
			TopOffsetMm = 400.0
		});
		htSteelModel_0.Levels.Add(new HtLevel
		{
			Name = string.Format(CultureInfo.InvariantCulture, "EL +{0:0.000}", num6 / 1000.0),
			Title = "Mặt bằng Xà gồ mái & Giằng mái",
			ElevationMm = num6,
			BottomOffsetMm = 0.0 - Math.Max(1200.0, num6 - N25JFlxMdI4 + 300.0),
			TopOffsetMm = 500.0
		});
		double BDCMQnLYEU6(double num87)
		{
			if (WqaJFiv4qjM)
			{
				double num86 = Math.Max(0.0, num87 - kV0JFeg91bW);
				return N25JFlxMdI4 + num86 * (LZYJFMue21b * 0.6);
			}
			if (!wh3JF9bPFl9)
			{
				double num88 = ((num87 > w5ZJFxEUYk1) ? (J25JFm4wTOe - num87) : num87);
				double num89 = Math.Max(0.0, num88 - kV0JFeg91bW);
				return N25JFlxMdI4 + num89 * LZYJFMue21b;
			}
			double num90 = Math.Max(1000.0, w5ZJFxEUYk1 - kV0JFeg91bW);
			double num91 = Math.Max(-1.0, Math.Min(1.0, (num87 - w5ZJFxEUYk1) / num90));
			double num92 = num90 * LZYJFMue21b * 1.15;
			return N25JFlxMdI4 + num92 * (1.0 - num91 * num91);
		}
		double C2CMQH4nc8j(double num87)
		{
			double num86 = Math.Max(0.0, Math.Min(1.0, (num87 - 25.0) / Math.Max(500.0, oQYJFTRXIdb)));
			return RyhJF3Tr6Vl + (kV0JFeg91bW - RyhJF3Tr6Vl) * num86;
		}
		double DCiMQUX4DVS(double double_6, bool flag5)
		{
			double num86 = C2CMQH4nc8j(double_6) * 0.5;
			if (flag5)
			{
				return num86;
			}
			return J25JFm4wTOe - num86;
		}
		double IK9MQsjb4M4(double num87)
		{
			double num86 = ((num87 > w5ZJFxEUYk1) ? (J25JFm4wTOe - num87) : num87);
			if (num86 > kV0JFeg91bW)
			{
				if (num86 > MSQJFjWC3UY)
				{
					double num88 = Math.Max(1.0, w5ZJFxEUYk1 - MSQJFjWC3UY);
					double num89 = (num86 - MSQJFjWC3UY) / num88;
					return zOPJFNtH85l + (wUYJFcyOLqs - zOPJFNtH85l) * num89;
				}
				double num90 = Math.Max(1.0, MSQJFjWC3UY - kV0JFeg91bW);
				double num91 = (num86 - kV0JFeg91bW) / num90;
				return kV0JFeg91bW + (zOPJFNtH85l - kV0JFeg91bW) * num91;
			}
			return kV0JFeg91bW;
		}
		void QbdMQVDsSb0(string text11, HtPartKind htPartKind_0, string role, string mark, HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, HtISection htISection_21, HtSectionAnchor htSectionAnchor_0, double rotationDegrees = 0.0, double startCutDxPerDz = 0.0, double endCutDxPerDz = 0.0, bool mirrorSection = false)
		{
			string text10 = "W:" + text11;
			if (!hashSet_0.Contains(text10))
			{
				hashSet_1.Add(text10);
				htSteelModel_0.Parts.Add(new HtPart
				{
					Id = text10,
					Kind = htPartKind_0,
					Role = role,
					Mark = mark,
					AssemblyId = "A:" + text10,
					SourceId = string_0,
					Start = htPoint3_0,
					End = htPoint3_1,
					Section = G0aMwA6bCns(htISection_21),
					Anchor = htSectionAnchor_0,
					RotationDegrees = rotationDegrees,
					MirrorSection = mirrorSection,
					StartCutDxPerDz = startCutDxPerDz,
					EndCutDxPerDz = endCutDxPerDz
				});
			}
		}
	}

	private static void C28Mwol6oSa(HtSteelModel htSteelModel_0, string string_0, FramePresetType framePresetType_0, HtWarehouseParameters htWarehouseParameters_0, HashSet<string> hashSet_0, HashSet<string> hashSet_1)
	{
		WarehouseFrameDesign jfXn3BMqGXq56WYPOChk_ = new FramePresetFactory().fyRMqIJ1kEh(framePresetType_0, htWarehouseParameters_0.SpanMm, htWarehouseParameters_0.EaveHeightMm, htWarehouseParameters_0.RoofPitchPercent, htWarehouseParameters_0.FrameSpacingMm, htWarehouseParameters_0.FrameCount, htWarehouseParameters_0.IncludeCrane, htWarehouseParameters_0.IncludeMezzanine, htWarehouseParameters_0.IncludeSecondary, htWarehouseParameters_0.IncludeLeanTo, htWarehouseParameters_0.IncludeSkylight);
		WarehouseRevitPayload warehouseRevitPayload2 = WarehouseRevitPayload.y7YMgPTVmbI(htSteelModel_0.ProjectId, jfXn3BMqGXq56WYPOChk_, false, false, false);
		foreach (WarehouseMemberPayload member in warehouseRevitPayload2.Members)
		{
			string text = "W:" + member.ElementKey;
			if (!hashSet_0.Contains(text))
			{
				hashSet_1.Add(text);
				htSteelModel_0.Parts.Add(new HtPart
				{
					Id = text,
					Kind = (IsColumn(member.Role) ? HtPartKind.Column : HtPartKind.Beam),
					Role = ((!member.FrameKey.StartsWith("SYS:", StringComparison.Ordinal)) ? member.Role.ToString() : member.FrameKey.Substring(4)),
					Mark = member.Mark,
					AssemblyId = "A:" + text,
					SourceId = string_0,
					Start = s0LMwdataDi(member.Start),
					End = s0LMwdataDi(member.End),
					Section = m9dMwtyoGge(member.Section),
					Anchor = wkRMwpBgt3K(member.Anchor),
					RotationDegrees = member.RotationDegrees,
					MirrorSection = member.MirrorSection
				});
			}
		}
		htSteelModel_0.Grids.Clear();
		foreach (WarehouseGridLine grid in warehouseRevitPayload2.Grids)
		{
			htSteelModel_0.Grids.Add(new HtGridLine
			{
				Name = grid.Name,
				Start = s0LMwdataDi(grid.Start),
				End = s0LMwdataDi(grid.End)
			});
		}
	}

	private static HtISection kSCMwk758oq(string string_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		return new HtISection
		{
			Name = string_0,
			Material = "Q355",
			DensityKgPerM3 = 7850.0,
			DepthStart = double_0,
			DepthEnd = double_1,
			TopFlangeWidthStart = double_2,
			TopFlangeWidthEnd = double_3,
			BottomFlangeWidthStart = double_2,
			BottomFlangeWidthEnd = double_3,
			WebThickness = double_4,
			TopFlangeThickness = double_5,
			BottomFlangeThickness = double_5
		};
	}

	private static HtISection UniformI(string name, double h, double b, double tw, double tf)
	{
		return kSCMwk758oq(name, h, h, b, b, tw, tf);
	}

	private static HtISection G0aMwA6bCns(HtISection htISection_0)
	{
		return new HtISection
		{
			Name = htISection_0.Name,
			Material = htISection_0.Material,
			DensityKgPerM3 = htISection_0.DensityKgPerM3,
			DepthStart = htISection_0.DepthStart,
			DepthEnd = htISection_0.DepthEnd,
			TopFlangeWidthStart = htISection_0.TopFlangeWidthStart,
			TopFlangeWidthEnd = htISection_0.TopFlangeWidthEnd,
			BottomFlangeWidthStart = htISection_0.BottomFlangeWidthStart,
			BottomFlangeWidthEnd = htISection_0.BottomFlangeWidthEnd,
			WebThickness = htISection_0.WebThickness,
			TopFlangeThickness = htISection_0.TopFlangeThickness,
			BottomFlangeThickness = htISection_0.BottomFlangeThickness
		};
	}

	private static double QeNMwFGbLTL(double double_0)
	{
		return Math.Round(double_0 / 50.0) * 50.0;
	}

	private static double Ln1MwYKuaow(double double_0, double double_1, double double_2)
	{
		return Math.Round(Math.Max(double_1, Math.Min(double_2, double_0)) / 50.0) * 50.0;
	}

	private static bool IsColumn(FrameMemberRole role)
	{
		if (role != FrameMemberRole.Column)
		{
			return role == FrameMemberRole.MezzanineColumn;
		}
		return true;
	}

	private static HtPoint3 s0LMwdataDi(FramePoint3 framePoint3_0)
	{
		return new HtPoint3(framePoint3_0.X, framePoint3_0.Y, framePoint3_0.Z);
	}

	private static HtSectionAnchor wkRMwpBgt3K(SectionAnchor sectionAnchor_0)
	{
		return sectionAnchor_0 switch
		{
			SectionAnchor.TopCenter => HtSectionAnchor.TopCenter, 
			SectionAnchor.BottomCenter => HtSectionAnchor.BottomCenter, 
			_ => HtSectionAnchor.Center, 
		};
	}

	private static HtISection m9dMwtyoGge(object object_1)
	{
		return new HtISection
		{
			Name = ((SectionDefinition)object_1).Name,
			Material = ((SectionDefinition)object_1).MaterialName,
			DensityKgPerM3 = ((SectionDefinition)object_1).DensityKgPerCubicMeter,
			DepthStart = ((WeldedSectionDefinition)object_1).Start.DepthMm,
			DepthEnd = ((WeldedSectionDefinition)object_1).End.DepthMm,
			TopFlangeWidthStart = ((WeldedSectionDefinition)object_1).Start.TopFlangeWidthMm,
			TopFlangeWidthEnd = ((WeldedSectionDefinition)object_1).End.TopFlangeWidthMm,
			BottomFlangeWidthStart = ((WeldedSectionDefinition)object_1).Start.BottomFlangeWidthMm,
			BottomFlangeWidthEnd = ((WeldedSectionDefinition)object_1).End.BottomFlangeWidthMm,
			WebThickness = ((WeldedSectionDefinition)object_1).WebThicknessMm,
			TopFlangeThickness = ((WeldedSectionDefinition)object_1).TopFlangeThicknessMm,
			BottomFlangeThickness = ((WeldedSectionDefinition)object_1).BottomFlangeThicknessMm
		};
	}

	public static string kmJMwzF04ZJ(HtWarehouseParameters htWarehouseParameters_0)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} · nhịp {1:0} · cao vai {2:0} · dốc {3:0.#}% · {4} khung @ {5:0}", htWarehouseParameters_0.Preset, htWarehouseParameters_0.SpanMm, htWarehouseParameters_0.EaveHeightMm, htWarehouseParameters_0.RoofPitchPercent, htWarehouseParameters_0.FrameCount, htWarehouseParameters_0.FrameSpacingMm);
	}

	internal static bool tp1cdJQ5YNTNjPGeO5aS()
	{
		return nIK7g4Q5FiyOUMoDYL1H == null;
	}
}

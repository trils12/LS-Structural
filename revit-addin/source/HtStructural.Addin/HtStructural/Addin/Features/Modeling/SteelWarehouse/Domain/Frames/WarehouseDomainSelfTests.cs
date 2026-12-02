using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Application.Commit;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Connections;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames.Topology;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Project;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Secondary;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Systems;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Truss;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Validation;
using HtStructural.Addin.Features.Modeling.SteelWarehouse;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal static class WarehouseDomainSelfTests
{
	private static object cqQoehQ7jHqhCW9C59VW;

	public static IReadOnlyList<SelfTestResult> VeZMSCIDF4Y()
	{
		List<SelfTestResult> list = new List<SelfTestResult>();
		cMFMS2dPc4P(list, "Geometry_3D_Distance", yh3MSijpLjd);
		cMFMS2dPc4P(list, "Number_InvariantCulture", YfOMSeYQI8k);
		cMFMS2dPc4P(list, "WeldedSection_AreaAndWeight", w6SMSl4Culp);
		cMFMS2dPc4P(list, "WeldedSection_Quantity", d1JMSM7fwgD);
		cMFMS2dPc4P(list, "Topology_Centerline", rTgMSmOIPBB);
		cMFMS2dPc4P(list, "Project_Valid", pQ0MSjdIahp);
		cMFMS2dPc4P(list, "Project_MissingSection", gtSMSNoJW1l);
		cMFMS2dPc4P(list, "K01_PortalSymmetric", uGTMScVGJFs);
		cMFMS2dPc4P(list, "K02_PortalAsymmetric", ptsMSTZm0oo);
		cMFMS2dPc4P(list, "K03_MonoPitch", EvLMS3F2oD2);
		cMFMS2dPc4P(list, "K04_MultiSpan", dGcMSZKtgN8);
		cMFMS2dPc4P(list, "K05_LeanTo", pKYMSPtkhaB);
		cMFMS2dPc4P(list, "Fabrication_Splice", YwmMSR1Ha5O);
		cMFMS2dPc4P(list, "Snapshot_Deterministic", ujsMSJNJZoI);
		cMFMS2dPc4P(list, "Topology_InvalidGeometry", AKLMSD5em5O);
		cMFMS2dPc4P(list, "Preview_K01_K08", bi4MSbgW9xv);
		cMFMS2dPc4P(list, "K06_TrussTopologies", Uj0MSv2XNWp);
		cMFMS2dPc4P(list, "K07_K08_Extensions", rZ8MSBhoI4C);
		cMFMS2dPc4P(list, "Secondary_Systems", jjqMSG8dm6N);
		cMFMS2dPc4P(list, "Connections_Deterministic", mRSMShCcjSU);
		cMFMS2dPc4P(list, "DrawingPackage_Deterministic", Q5DMSwhEwhE);
		cMFMS2dPc4P(list, "BOM_And_CsvInvariant", Mj7MSQ6krfI);
		cMFMS2dPc4P(list, "Snapshot_PhysicalFootprint", SAlMS6wriU2);
		cMFMS2dPc4P(list, "CommitPlanner_Idempotent", lpoMS9k7Q0f);
		cMFMS2dPc4P(list, "CommitPayload_DocumentationAndQuantity", jaoMSxIDIMu);
		return new ReadOnlyCollection<SelfTestResult>(list);
	}

	private static void yh3MSijpLjd()
	{
		FramePoint3 framePoint32 = new FramePoint3(0.0, 0.0, 0.0);
		FramePoint3 tKXLVHMuje3ZCxhU87GE_ = new FramePoint3(3000.0, 4000.0, 0.0);
		Ot6MSfSGt3k(5000.0, framePoint32.NFBMucYA1gb(tKXLVHMuje3ZCxhU87GE_), 0.0001);
		Ot6MSfSGt3k(1.0, new FrameVector3(1.0, 0.0, 0.0).Cross(new FrameVector3(0.0, 1.0, 0.0)).Z, 0.0001);
	}

	private static void YfOMSeYQI8k()
	{
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		try
		{
			Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("vi-VN");
			if (InvariantNumber.TryParse("12.5", out var value))
			{
				Ot6MSfSGt3k(12.5, value, 0.0001);
				if (InvariantNumber.Format(12.5) != "12.5")
				{
					throw new InvalidOperationException("Dinh dang so khong on dinh.");
				}
				return;
			}
			throw new InvalidOperationException("Khong doc duoc so theo InvariantCulture.");
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
	}

	private static void w6SMSl4Culp()
	{
		WeldedSectionDefinition weldedSectionDefinition = jHDMS01K2xB();
		Ot6MSfSGt3k(7840.0, weldedSectionDefinition.cMVhhNGB6QN(0.0), 0.0001);
		Ot6MSfSGt3k(11440.0, weldedSectionDefinition.cMVhhNGB6QN(1.0), 0.0001);
		Ot6MSfSGt3k(75.674, weldedSectionDefinition.EJEhhcbDJWS(1000.0), 0.001);
	}

	private static void d1JMSM7fwgD()
	{
		SectionQuantity sectionQuantity2 = SectionQuantityCalculator.Calculate(jHDMS01K2xB(), 1000.0, includeEndFaces: true);
		Ot6MSfSGt3k(9640000.0, sectionQuantity2.VolumeMm3, 0.001);
		Ot6MSfSGt3k(75.674, sectionQuantity2.WeightKg, 0.001);
		Ot6MSfSGt3k(2.20328, sectionQuantity2.PaintAreaM2, 1E-06);
	}

	private static void lpoMS9k7Q0f()
	{
		WarehouseFrameDesign jfXn3BMqGXq56WYPOChk_ = new FramePresetFactory().fyRMqIJ1kEh(FramePresetType.K01PortalHaiMai, 33000.0, 8000.0, 10.0, 8500.0, 2);
		WarehouseRevitPayload warehouseRevitPayload2 = WarehouseRevitPayload.y7YMgPTVmbI("TEST", jfXn3BMqGXq56WYPOChk_, bool_3: false, bool_4: false, bool_5: true);
		if (Enumerable.Count(CommitActionPlanner.Plan(warehouseRevitPayload2, Array.Empty<ExistingOwnedElement>()), (CommitAction item) => item.Kind == SteelWarehouseCommitActionKind.Create) == warehouseRevitPayload2.Members.Count)
		{
			List<ExistingOwnedElement> list = warehouseRevitPayload2.Members.Select((WarehouseMemberPayload item) => new ExistingOwnedElement(item.ElementKey, item.Signature)).ToList();
			list.Add(new ExistingOwnedElement("STALE", "old"));
			IReadOnlyList<CommitAction> source = CommitActionPlanner.Plan(warehouseRevitPayload2, list);
			if (Enumerable.Count(source, (CommitAction item) => item.Kind == SteelWarehouseCommitActionKind.Skip) == warehouseRevitPayload2.Members.Count)
			{
				if (Enumerable.Count(source, (CommitAction item) => item.Kind == SteelWarehouseCommitActionKind.DeleteManaged) == 1)
				{
					List<ExistingOwnedElement> existing = warehouseRevitPayload2.Members.Select((WarehouseMemberPayload item, int index) => new ExistingOwnedElement(item.ElementKey, (index == 0) ? "changed" : item.Signature)).ToList();
					if (Enumerable.Count(CommitActionPlanner.Plan(warehouseRevitPayload2, existing), (CommitAction item) => item.Kind == SteelWarehouseCommitActionKind.Update) != 1)
					{
						throw new InvalidOperationException("Planner khong phat hien member thay doi.");
					}
					return;
				}
				throw new InvalidOperationException("Planner khong phat hien stale managed element.");
			}
			throw new InvalidOperationException("Lan hai khong Skip cac member khong doi.");
		}
		throw new InvalidOperationException("Lan dau khong lap ke hoach Create day du.");
	}

	private static void jaoMSxIDIMu()
	{
		WarehouseFrameDesign jfXn3BMqGXq56WYPOChk_ = new FramePresetFactory().fyRMqIJ1kEh(FramePresetType.K07CoCauTruc, 30000.0, 8000.0, 10.0, 8500.0, 4);
		DrawingTypeSelection drawingTypeSelection = new DrawingTypeSelection("Structural Plan", "Building Section", "Detail View", "A1 metric", "Title w Line");
		WarehouseRevitPayload warehouseRevitPayload2 = WarehouseRevitPayload.y7YMgPTVmbI("TEST-DOC", jfXn3BMqGXq56WYPOChk_, bool_3: false, bool_4: false, bool_5: true, drawingTypeSelection);
		if (warehouseRevitPayload2.DrawingPackage == null || warehouseRevitPayload2.DrawingPackage.TypeSelection == null || !warehouseRevitPayload2.DrawingPackage.TypeSelection.IsComplete)
		{
			throw new InvalidOperationException("Commit payload thieu drawing type selection.");
		}
		if (warehouseRevitPayload2.Bom != null && warehouseRevitPayload2.Bom.TotalNetWeightKg > 0.0)
		{
			if (warehouseRevitPayload2.Members.Any((WarehouseMemberPayload item) => !(item.NetWeightKg > 0.0) || item.WasteWeightKg <= 0.0 || item.PaintAreaM2 <= 0.0))
			{
				throw new InvalidOperationException("Commit member thieu thong so khoi luong.");
			}
			return;
		}
		throw new InvalidOperationException("Commit payload thieu BOM.");
	}

	private static void rTgMSmOIPBB()
	{
		FrameTopology frameTopology = J1tMSXF6BSQ(SectionId.F5KM5nVlGKv());
		Ot6MSfSGt3k(8000.0, frameTopology.zE8M1JPt44N(frameTopology.Members[0]).Length, 0.0001);
		Ot6MSfSGt3k(8500.0, frameTopology.sGHM1DoPWkI(frameTopology.Nodes[1].Id, 8500.0).Y, 0.0001);
	}

	private static void pQ0MSjdIahp()
	{
		if (WarehouseProjectValidator.Validate(SUJMSr0fwKZ(bool_0: false)).Any((WarehouseValidationIssue issue) => issue.Severity == ValidationSeverity.Error))
		{
			throw new InvalidOperationException("Du an hop le van co loi invariant.");
		}
	}

	private static void gtSMSNoJW1l()
	{
		if (!WarehouseProjectValidator.Validate(SUJMSr0fwKZ(bool_0: true)).Any((WarehouseValidationIssue issue) => issue.Code == "SW_MEMBER_SECTION"))
		{
			throw new InvalidOperationException("Validator khong bat duoc tiet dien tham chieu bi thieu.");
		}
	}

	private static void uGTMScVGJFs()
	{
		SectionId a2JFhNM8zQyCrqvZLBsq_ = SectionId.F5KM5nVlGKv();
		SectionId sectionId_2 = SectionId.F5KM5nVlGKv();
		FrameTopology frameTopology = PortalFrameTopologyBuilder.tsDM10kbGQ6(PortalFrameParameters.UvOM1aLxBfL(33000.0, 7980.0, 10.0, 263.0, a2JFhNM8zQyCrqvZLBsq_, sectionId_2));
		FrameSnapshot frameSnapshot2 = FrameSnapshot.Create(frameTopology);
		Ot6MSfSGt3k(33526.0, frameSnapshot2.Bounds.Width, 0.001);
		Ot6MSfSGt3k(9630.0, frameTopology.Nodes.Single((FramesFrameNode item) => item.Name == "R").Position.Y, 0.001);
		if (Enumerable.Count(frameTopology.Members, (FrameMember item) => item.Role == FrameMemberRole.Column) != 2)
		{
			throw new InvalidOperationException("K01 sai so luong cot.");
		}
	}

	private static void ptsMSTZm0oo()
	{
		SectionId a2JFhNM8zQyCrqvZLBsq_ = SectionId.F5KM5nVlGKv();
		SectionId sectionId_2 = SectionId.F5KM5nVlGKv();
		FramesFrameNode framesFrameNode = PortalFrameTopologyBuilder.tsDM10kbGQ6(new PortalFrameParameters(33000.0, 8000.0, 7800.0, 10.0, 8.0, 0.0, 0.0, a2JFhNM8zQyCrqvZLBsq_, sectionId_2)).Nodes.Single((FramesFrameNode item) => item.Name == "R");
		Ot6MSfSGt3k(13555.5556, framesFrameNode.Position.X, 0.001);
		Ot6MSfSGt3k(9355.5556, framesFrameNode.Position.Y, 0.001);
	}

	private static void EvLMS3F2oD2()
	{
		SectionId a2JFhNM8zQyCrqvZLBsq_ = SectionId.F5KM5nVlGKv();
		SectionId sectionId_2 = SectionId.F5KM5nVlGKv();
		FrameTopology frameTopology = MonoPitchTopologyBuilder.KnyM1SkOaDT(new MonoPitchFrameParameters(12000.0, 6000.0, 8.0, bool_1: true, 0.0, 0.0, a2JFhNM8zQyCrqvZLBsq_, sectionId_2));
		Ot6MSfSGt3k(6960.0, frameTopology.Nodes.Single((FramesFrameNode item) => item.Name == "RE").Position.Y, 0.001);
		if (Enumerable.Count(frameTopology.Members, (FrameMember item) => item.Role == FrameMemberRole.Rafter) != 1)
		{
			throw new InvalidOperationException("K03 sai so luong keo.");
		}
	}

	private static void dGcMSZKtgN8()
	{
		SectionId a2JFhNM8zQyCrqvZLBsq_ = SectionId.F5KM5nVlGKv();
		SectionId sectionId_2 = SectionId.F5KM5nVlGKv();
		SectionId sectionId_3 = SectionId.F5KM5nVlGKv();
		FrameTopology frameTopology = MultiSpanTopologyBuilder.YPgM151Yfkv(new MultiSpanFrameParameters(new double[4] { 7990.0, 8500.0, 8500.0, 7990.0 }, 7980.0, 10.0, a2JFhNM8zQyCrqvZLBsq_, sectionId_2, sectionId_3));
		FrameSnapshot frameSnapshot2 = FrameSnapshot.Create(frameTopology);
		Ot6MSfSGt3k(32980.0, frameSnapshot2.Bounds.Width, 0.001);
		if (frameTopology.Members.Count == 13)
		{
			if (Enumerable.Count(frameTopology.Nodes, (FramesFrameNode item) => item.Name.StartsWith("R", StringComparison.Ordinal)) != 4)
			{
				throw new InvalidOperationException("K04 sai so luong dinh mai.");
			}
			return;
		}
		throw new InvalidOperationException("K04 sai so luong thanh.");
	}

	private static void pKYMSPtkhaB()
	{
		SectionId a2JFhNM8zQyCrqvZLBsq_ = SectionId.F5KM5nVlGKv();
		SectionId sectionId_2 = SectionId.F5KM5nVlGKv();
		FrameTopology frameTopology = PortalFrameTopologyBuilder.tsDM10kbGQ6(PortalFrameParameters.UvOM1aLxBfL(24000.0, 7500.0, 10.0, 0.0, a2JFhNM8zQyCrqvZLBsq_, sectionId_2));
		FrameTopology frameTopology2 = LeanToTopologyBuilder.W0XM17g0ulr(frameTopology, new LeanToParameters(LeanToSide.Left, 4000.0, 6000.0, a2JFhNM8zQyCrqvZLBsq_, sectionId_2));
		Ot6MSfSGt3k(-4000.0, frameTopology2.Nodes.Min((FramesFrameNode item) => item.Position.X), 0.001);
		if (frameTopology2.Members.Count != frameTopology.Members.Count + 2)
		{
			throw new InvalidOperationException("K05 khong them du cot va keo mai phu.");
		}
	}

	private static void YwmMSR1Ha5O()
	{
		SectionId a2JFhNM8zQyCrqvZLBsq_ = SectionId.F5KM5nVlGKv();
		SectionId sectionId_2 = SectionId.F5KM5nVlGKv();
		FrameTopology frameTopology = PortalFrameTopologyBuilder.tsDM10kbGQ6(PortalFrameParameters.UvOM1aLxBfL(24000.0, 7500.0, 10.0, 0.0, a2JFhNM8zQyCrqvZLBsq_, sectionId_2));
		FrameMember ireDnlnw19q = frameTopology.Members.First((FrameMember item) => item.Mark == "R-L");
		double length = frameTopology.zE8M1JPt44N(ireDnlnw19q).Length;
		FrameTopology qBcDnM5E9AZ = FrameMemberSplitter.Split(frameTopology, ireDnlnw19q.Id, new double[2]
		{
			length / 3.0,
			length * 2.0 / 3.0
		});
		List<FrameMember> list = qBcDnM5E9AZ.Members.Where((FrameMember item) => item.FabricationParentMemberId.HasValue && item.FabricationParentMemberId.Value.Equals(ireDnlnw19q.Id)).ToList();
		if (list.Count != 3)
		{
			throw new InvalidOperationException("Chia noi khong tao du ba doan.");
		}
		Ot6MSfSGt3k(length, list.Sum((FrameMember item) => qBcDnM5E9AZ.zE8M1JPt44N(item).Length), 0.001);
	}

	private static void ujsMSJNJZoI()
	{
		SectionId a2JFhNM8zQyCrqvZLBsq_ = SectionId.F5KM5nVlGKv();
		SectionId sectionId_2 = SectionId.F5KM5nVlGKv();
		PortalFrameParameters rPF5m0M1qAWkMrtbXvmY_ = PortalFrameParameters.UvOM1aLxBfL(18000.0, 6000.0, 12.0, 500.0, a2JFhNM8zQyCrqvZLBsq_, sectionId_2);
		string geometryKey = FrameSnapshot.Create(PortalFrameTopologyBuilder.tsDM10kbGQ6(rPF5m0M1qAWkMrtbXvmY_)).GeometryKey;
		string geometryKey2 = FrameSnapshot.Create(PortalFrameTopologyBuilder.tsDM10kbGQ6(rPF5m0M1qAWkMrtbXvmY_)).GeometryKey;
		if (!string.Equals(geometryKey, geometryKey2, StringComparison.Ordinal))
		{
			throw new InvalidOperationException("Snapshot hinh hoc khong deterministic.");
		}
	}

	private static void AKLMSD5em5O()
	{
		bool flag = false;
		try
		{
			PortalFrameTopologyBuilder.tsDM10kbGQ6(new PortalFrameParameters(10000.0, 10000.0, 5000.0, 5.0, 5.0, 0.0, 0.0, SectionId.F5KM5nVlGKv(), SectionId.F5KM5nVlGKv()));
		}
		catch (ArgumentException)
		{
			flag = true;
		}
		if (!flag)
		{
			throw new InvalidOperationException("Khong tu choi giao diem mai nam ngoai nhip.");
		}
	}

	private static void bi4MSbgW9xv()
	{
		FramePresetFactory framePresetFactory2 = new FramePresetFactory();
		FramePresetType[] array = new FramePresetType[8]
		{
			FramePresetType.K01PortalHaiMai,
			FramePresetType.K02HaiMaiLech,
			FramePresetType.K03MotMaiDoc,
			FramePresetType.K04NhieuNhip,
			FramePresetType.K05PortalMaiPhu,
			FramePresetType.K06KeoDan,
			FramePresetType.K07CoCauTruc,
			FramePresetType.K08CoSanLung
		};
		int num = 0;
		while (true)
		{
			if (num < array.Length)
			{
				FramePresetType framePresetType_ = array[num];
				WarehouseFrameDesign warehouseFrameDesign2 = framePresetFactory2.fyRMqIJ1kEh(framePresetType_, 33000.0, 8000.0, 10.0, 8500.0, 5);
				if (warehouseFrameDesign2.Snapshot.Members.Count == 0 || warehouseFrameDesign2.FrameStationsMm.Count != 5)
				{
					break;
				}
				num++;
				continue;
			}
			return;
		}
		throw new InvalidOperationException("Preset preview khong tao du geometry.");
	}

	private static void Uj0MSv2XNWp()
	{
		SectionId a2JFhNM8zQyCrqvZLBsq_ = SectionId.F5KM5nVlGKv();
		SectionId sectionId_2 = SectionId.F5KM5nVlGKv();
		SectionId sectionId_3 = SectionId.F5KM5nVlGKv();
		foreach (WarehouseTrussType value in Enum.GetValues(typeof(WarehouseTrussType)))
		{
			FrameTopology frameTopology = TrussFrameTopologyBuilder.aA6MWss2osG(new TrussFrameParameters(30000.0, 8000.0, 10.0, 1200.0, 8, value, a2JFhNM8zQyCrqvZLBsq_, sectionId_2, sectionId_3));
			if (Enumerable.Count(frameTopology.Members, (FrameMember item) => item.Role == FrameMemberRole.TrussTopChord) == 8)
			{
				if (Enumerable.Count(frameTopology.Members, (FrameMember item) => item.Role == FrameMemberRole.TrussWeb) >= 8)
				{
					if ((from item in frameTopology.Nodes
						group item by item.Name).Any((IGrouping<string, FramesFrameNode> group) => group.Count() > 1))
					{
						throw new InvalidOperationException("K06 trung ten node.");
					}
					continue;
				}
				throw new InvalidOperationException("K06 thieu thanh bung.");
			}
			throw new InvalidOperationException("K06 sai so thanh canh tren.");
		}
	}

	private static void rZ8MSBhoI4C()
	{
		FramePresetFactory framePresetFactory2 = new FramePresetFactory();
		WarehouseFrameDesign warehouseFrameDesign2 = framePresetFactory2.fyRMqIJ1kEh(FramePresetType.K04NhieuNhip, 33000.0, 8000.0, 10.0, 8500.0, 5, bool_0: true, bool_1: true);
		if (warehouseFrameDesign2.SpatialMembers.Any((SpatialMember item) => item.System == WarehouseSystemKind.Crane))
		{
			if (warehouseFrameDesign2.SpatialMembers.Any((SpatialMember item) => item.System == WarehouseSystemKind.Mezzanine))
			{
				WarehouseFrameDesign warehouseFrameDesign3 = framePresetFactory2.fyRMqIJ1kEh(FramePresetType.K06KeoDan, 30000.0, 8000.0, 10.0, 8500.0, 4, bool_0: false, bool_1: false, bool_2: true, bool_3: true, bool_4: true);
				if (!warehouseFrameDesign3.Topology.Members.Any((FrameMember item) => item.Mark.StartsWith("LT-", StringComparison.Ordinal)))
				{
					throw new InvalidOperationException("K06 thieu mai phu tuy chon.");
				}
				if (!warehouseFrameDesign3.SpatialMembers.Any((SpatialMember item) => item.System == WarehouseSystemKind.Skylight))
				{
					throw new InvalidOperationException("K06 thieu cua troi tuy chon.");
				}
				SectionId a2JFhNM8zQyCrqvZLBsq_ = SectionId.F5KM5nVlGKv();
				SectionId sectionId_2 = SectionId.F5KM5nVlGKv();
				SectionId sectionId = SectionId.F5KM5nVlGKv();
				FrameTopology frameTopology = PortalFrameTopologyBuilder.tsDM10kbGQ6(PortalFrameParameters.UvOM1aLxBfL(24000.0, 7500.0, 10.0, 0.0, a2JFhNM8zQyCrqvZLBsq_, sectionId_2));
				HashSet<FrameMemberId> source = new HashSet<FrameMemberId>(frameTopology.Members.Select((FrameMember item) => item.Id));
				FrameTopology xjbjwhM1ZNmx1AdIeGvT_ = CraneRunwayTopologyBuilder.uYRMWvRIngW(frameTopology, new CraneRunwayParameters(5200.0, 700.0, sectionId, sectionId));
				FrameTopology EE8Dnxlimin = MezzanineTopologyBuilder.LdIMWy1Te8q(xjbjwhM1ZNmx1AdIeGvT_, new MezzanineParameters(4200.0, 0.0, 10000.0, 4, a2JFhNM8zQyCrqvZLBsq_, sectionId));
				if (!source.All((FrameMemberId id) => EE8Dnxlimin.Members.Any((FrameMember item) => item.Id.Equals(id))))
				{
					throw new InvalidOperationException("He mo rong lam thay doi ID khung nen.");
				}
				return;
			}
			throw new InvalidOperationException("To hop thieu dam san lung.");
		}
		throw new InvalidOperationException("To hop thieu dam cau truc.");
	}

	private static void jjqMSG8dm6N()
	{
		WeldedSectionDefinition weldedSectionDefinition = jHDMS01K2xB();
		IReadOnlyList<SpatialMember> source = SecondaryMemberLayoutBuilder.VlXMWKAS7NP(PortalFrameTopologyBuilder.tsDM10kbGQ6(PortalFrameParameters.UvOM1aLxBfL(24000.0, 7500.0, 10.0, 0.0, weldedSectionDefinition.Id, weldedSectionDefinition.Id)), new double[3] { 0.0, 8500.0, 17000.0 }, weldedSectionDefinition, weldedSectionDefinition, weldedSectionDefinition, StationDistribution.jlyMWOHhH69(new double[3] { 1500.0, 1800.0, 1500.0 }), 1600.0, ColdFormedOrientation.OpeningOutward, BracingPattern.K);
		if (source.Any((SpatialMember item) => item.System == WarehouseSystemKind.Purlin && Math.Abs(item.RotationDegrees - 90.0) < 0.001))
		{
			if (source.Any((SpatialMember item) => item.System == WarehouseSystemKind.Girt) && source.Any((SpatialMember item) => item.System == WarehouseSystemKind.Bracing) && source.Any((SpatialMember item) => item.System == WarehouseSystemKind.SagRod))
			{
				if (source.GroupBy((SpatialMember item) => item.Id, StringComparer.Ordinal).Any((IGrouping<string, SpatialMember> group) => group.Count() > 1))
				{
					throw new InvalidOperationException("Trung ID he phu.");
				}
				return;
			}
			throw new InvalidOperationException("Thieu he phu dien hinh.");
		}
		throw new InvalidOperationException("Orientation he phu khong duoc giu.");
	}

	private static void mRSMShCcjSU()
	{
		WarehouseFrameDesign warehouseFrameDesign2 = new FramePresetFactory().fyRMqIJ1kEh(FramePresetType.K08CoSanLung, 30000.0, 8000.0, 10.0, 8500.0, 4);
		IReadOnlyList<WarehouseConnection> readOnlyList = WarehouseConnectionPlanner.bteM7dvk3hk(warehouseFrameDesign2.Topology, ConnectionDetailLevel.Fabrication);
		IReadOnlyList<WarehouseConnection> source = WarehouseConnectionPlanner.bteM7dvk3hk(warehouseFrameDesign2.Topology, ConnectionDetailLevel.Fabrication);
		if (readOnlyList.Count == 0 || !readOnlyList.Select((WarehouseConnection item) => item.Id).SequenceEqual(source.Select((WarehouseConnection item) => item.Id)))
		{
			throw new InvalidOperationException("Connection ID khong deterministic.");
		}
	}

	private static void Q5DMSwhEwhE()
	{
		WarehouseFrameDesign warehouseFrameDesign2 = new FramePresetFactory().fyRMqIJ1kEh(FramePresetType.K07CoCauTruc, 30000.0, 8000.0, 10.0, 8500.0, 4);
		IReadOnlyList<WarehouseConnection> ireadOnlyList_ = WarehouseConnectionPlanner.bteM7dvk3hk(warehouseFrameDesign2.Topology, ConnectionDetailLevel.Design);
		DrawingTypeSelection typeSelection = new DrawingTypeSelection("Structural Plan", "Building Section", "Detail", "A1", "No Title");
		WarehouseDrawingPackage warehouseDrawingPackage = WarehouseDrawingPackageBuilder.ng4MqcbHFHs(warehouseFrameDesign2, ireadOnlyList_, typeSelection);
		WarehouseDrawingPackage warehouseDrawingPackage2 = WarehouseDrawingPackageBuilder.ng4MqcbHFHs(warehouseFrameDesign2, ireadOnlyList_, typeSelection);
		if (warehouseDrawingPackage.TypeSelection == null || !warehouseDrawingPackage.TypeSelection.IsComplete || warehouseDrawingPackage.Sheets.Count != 3)
		{
			throw new InvalidOperationException("Drawing package chua du cau hinh.");
		}
		if (!warehouseDrawingPackage.Views.Select((WarehouseDrawingView item) => item.Id).SequenceEqual(warehouseDrawingPackage2.Views.Select((WarehouseDrawingView item) => item.Id)))
		{
			throw new InvalidOperationException("Drawing view ID khong deterministic.");
		}
	}

	private static void Mj7MSQ6krfI()
	{
		WarehouseFrameDesign warehouseFrameDesign2 = new FramePresetFactory().fyRMqIJ1kEh(FramePresetType.K08CoSanLung, 30000.0, 8000.0, 10.0, 8500.0, 4);
		IReadOnlyList<WarehouseConnection> connectionAssignments = WarehouseConnectionPlanner.bteM7dvk3hk(warehouseFrameDesign2.Topology, ConnectionDetailLevel.Fabrication);
		WarehouseBom warehouseBom2 = WarehouseBomCalculator.eMLMfq7OMLy(warehouseFrameDesign2, connectionAssignments);
		if (!(warehouseBom2.TotalNetWeightKg > 0.0) || warehouseBom2.TotalWasteWeightKg <= 0.0 || !(warehouseBom2.TotalPaintAreaM2 > 0.0))
		{
			throw new InvalidOperationException("BOM thieu net, hao hut hoac dien tich son.");
		}
		if (warehouseBom2.Members.Any((MemberBomItem item) => item.System == WarehouseSystemKind.Mezzanine.ToString()))
		{
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			try
			{
				Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("vi-VN");
				string text = BomCsvExporter.INRMqo5sYsW(warehouseBom2);
				if (!text.Contains("WasteWeightKg") || text.Contains(";"))
				{
					throw new InvalidOperationException("CSV khong dung schema invariant mong doi.");
				}
				return;
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = currentCulture;
			}
		}
		throw new InvalidOperationException("BOM thieu he san lung.");
	}

	private static void SAlMS6wriU2()
	{
		WeldedSectionDefinition weldedSectionDefinition = jHDMS01K2xB();
		FrameTopology frameTopology = J1tMSXF6BSQ(weldedSectionDefinition.Id);
		FrameSnapshotMember frameSnapshotMember2 = FrameSnapshot.Create(frameTopology, new SectionDefinition[1] { weldedSectionDefinition }).Members[0];
		Ot6MSfSGt3k(500.0, frameSnapshotMember2.StartDepthMm, 0.001);
		Ot6MSfSGt3k(700.0, frameSnapshotMember2.EndDepthMm, 0.001);
		if (!frameSnapshotMember2.MemberId.Equals(frameTopology.Members[0].Id))
		{
			throw new InvalidOperationException("Snapshot lam thay doi MemberId.");
		}
	}

	private static WarehouseProject SUJMSr0fwKZ(bool bool_0)
	{
		WeldedSectionDefinition weldedSectionDefinition = jHDMS01K2xB();
		WarehouseFrameType warehouseFrameType2 = new WarehouseFrameType(FrameTypeId.nK5M8u8YZKr(), "K01 - Portal hai mai", FramePresetType.K01PortalHaiMai, J1tMSXF6BSQ(weldedSectionDefinition.Id));
		return new WarehouseProject(WarehouseProjectId.ycKM8ykYaSe(), "Mau domain M1", new WarehouseLevel[1]
		{
			new WarehouseLevel(WarehouseLevelId.tAxM59tvJl9(), "Cot 0.000", 0.0)
		}, new WarehouseGrid[2]
		{
			new WarehouseGrid(WarehouseGridId.Sr7M5cl8doH(), "1", WarehouseGridDirection.Longitudinal, 0.0),
			new WarehouseGrid(WarehouseGridId.Sr7M5cl8doH(), "2", WarehouseGridDirection.Longitudinal, 8500.0)
		}, bool_0 ? Array.Empty<SectionDefinition>() : new SectionDefinition[1] { weldedSectionDefinition }, new WarehouseFrameType[1] { warehouseFrameType2 }, new WarehouseFrameInstance[1]
		{
			new WarehouseFrameInstance(FrameInstanceId.tIIM8gqDwZQ(), warehouseFrameType2.Id, 0.0)
		}, new FrameZone[1]
		{
			new FrameZone(FrameZoneId.zYSM5Co73LJ(), "Z1", warehouseFrameType2.Id, 0.0, 34000.0, 8500.0)
		});
	}

	private static FrameTopology J1tMSXF6BSQ(SectionId sectionId_0)
	{
		FramesFrameNode framesFrameNode = new FramesFrameNode(FrameNodeId.nF3M8oAeWA6(), "C1", new FramePoint2(0.0, 0.0), FrameNodeConstraint.FixedBase);
		FramesFrameNode framesFrameNode2 = new FramesFrameNode(FrameNodeId.nF3M8oAeWA6(), "E1", new FramePoint2(0.0, 8000.0), FrameNodeConstraint.InternalJoint);
		FrameMember frameMember = new FrameMember(FrameMemberId.VHQM8dDNVI7(), "C-01", framesFrameNode.Id, framesFrameNode2.Id, FrameMemberRole.Column, sectionId_0, SectionAnchor.WebCenter, 1);
		return new FrameTopology(new FramesFrameNode[2] { framesFrameNode, framesFrameNode2 }, new FrameMember[1] { frameMember });
	}

	private static WeldedSectionDefinition jHDMS01K2xB()
	{
		return new WeldedSectionDefinition(SectionId.F5KM5nVlGKv(), "I-(500-700)x200x8x10", "Q355", 7850.0, WeldedSectionShape.I, new SectionEndDimensions(500.0, 200.0, 200.0), new SectionEndDimensions(700.0, 300.0, 300.0), 8.0, 10.0, 10.0);
	}

	private static void cMFMS2dPc4P(ICollection<SelfTestResult> icollection_0, string string_0, Action action_0)
	{
		try
		{
			action_0();
			icollection_0.Add(new SelfTestResult(string_0, bool_1: true, null));
		}
		catch (Exception ex)
		{
			icollection_0.Add(new SelfTestResult(string_0, bool_1: false, ex.Message));
		}
	}

	private static void Ot6MSfSGt3k(double double_0, double double_1, double double_2)
	{
		if (Math.Abs(double_0 - double_1) > double_2)
		{
			throw new InvalidOperationException("Gia tri tinh toan khong nam trong sai so cho phep.");
		}
	}

	internal static bool kbxvAiQ7NIf90OMLiLjB()
	{
		return cqQoehQ7jHqhCW9C59VW == null;
	}
}

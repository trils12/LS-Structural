using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames.Topology;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Secondary;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Sections;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Truss;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class FramePresetFactory
{
	private readonly WeldedSectionDefinition rSbMqWOxeFe;

	private readonly WeldedSectionDefinition beMMq8TeAJj;

	private readonly WeldedSectionDefinition lNVMq5OIcUX;

	private readonly object wkOMquJuMyM;

	private readonly object zGdMq1rYH9B;

	private readonly object OVGMq7ZR6nr;

	private readonly object Y4TMqOfDmR5;

	private readonly WeldedSectionDefinition mLRMqq1yoy1;

	private readonly WeldedSectionDefinition iXnMqgNnmlK;

	internal static object tCpQWbQafc9OA4Q7MtP5;

	public FramePresetFactory()
	{
		rSbMqWOxeFe = new WeldedSectionDefinition(SectionId.F5KM5nVlGKv(), "CT-I-(700-500)x300x10x14", "Q355", 7850.0, WeldedSectionShape.I, new SectionEndDimensions(700.0, 300.0, 300.0), new SectionEndDimensions(500.0, 250.0, 250.0), 10.0, 14.0, 14.0);
		beMMq8TeAJj = new WeldedSectionDefinition(SectionId.F5KM5nVlGKv(), "CT-I-700x300x12x16", "Q355", 7850.0, WeldedSectionShape.H, new SectionEndDimensions(700.0, 300.0, 300.0), new SectionEndDimensions(700.0, 300.0, 300.0), 12.0, 16.0, 16.0);
		lNVMq5OIcUX = new WeldedSectionDefinition(SectionId.F5KM5nVlGKv(), "K-I-(800-500)x250x8x12", "Q355", 7850.0, WeldedSectionShape.I, new SectionEndDimensions(800.0, 250.0, 250.0), new SectionEndDimensions(500.0, 220.0, 220.0), 8.0, 12.0, 12.0);
		wkOMquJuMyM = Uniform("TR-H250x150x6x9", 250.0, 150.0, 6.0, 9.0);
		zGdMq1rYH9B = Uniform("TR-H150x100x5x7", 150.0, 100.0, 5.0, 7.0);
		OVGMq7ZR6nr = Uniform("CR-H700x300x12x20", 700.0, 300.0, 12.0, 20.0);
		Y4TMqOfDmR5 = Uniform("MZ-H400x200x8x12", 400.0, 200.0, 8.0, 12.0);
		mLRMqq1yoy1 = Uniform("SEC-H160x80x4x6", 160.0, 80.0, 4.0, 6.0);
		iXnMqgNnmlK = Uniform("BR-H80x60x4x4", 80.0, 60.0, 4.0, 4.0);
	}

	public WarehouseFrameDesign fyRMqIJ1kEh(FramePresetType framePresetType_0, double double_0, double double_1, double double_2, double double_3, int int_0, bool bool_0 = false, bool bool_1 = false, bool bool_2 = true, bool bool_3 = false, bool bool_4 = false)
	{
		if (int_0 < 1 || int_0 > 50)
		{
			throw new ArgumentOutOfRangeException("frameCount");
		}
		PortalFrameParameters.pTaM1Kho8fF(double_3, "frameSpacingMm");
		double[] array = (from index in Enumerable.Range(0, int_0)
			select (double)index * double_3).ToArray();
		CraneRunwayParameters u6gUMRMWcH1kceAa5oxR_ = new CraneRunwayParameters(Math.Max(2500.0, double_1 * 0.72), Math.Max(600.0, double_0 * 0.025), ((SectionDefinition)Y4TMqOfDmR5).Id, ((SectionDefinition)OVGMq7ZR6nr).Id);
		MezzanineParameters rO4mt7MWhVnc5S4mRiku_ = new MezzanineParameters(Math.Min(double_1 * 0.58, 4800.0), 0.0, double_0 * 0.48, 4, beMMq8TeAJj.Id, ((SectionDefinition)Y4TMqOfDmR5).Id);
		bool flag = bool_0 || framePresetType_0 == FramePresetType.K07CoCauTruc;
		bool flag2 = bool_1 || framePresetType_0 == FramePresetType.K08CoSanLung;
		FrameTopology frameTopology = PA6MqyxFLU5(framePresetType_0, double_0, double_1, double_2);
		if (bool_3 && framePresetType_0 != FramePresetType.K05PortalMaiPhu)
		{
			frameTopology = LeanToTopologyBuilder.W0XM17g0ulr(frameTopology, new LeanToParameters(LeanToSide.Left, double_0 * 0.22, Math.Max(1000.0, double_1 - 1800.0), rSbMqWOxeFe.Id, lNVMq5OIcUX.Id));
		}
		if (flag && framePresetType_0 != FramePresetType.K07CoCauTruc)
		{
			frameTopology = CraneRunwayTopologyBuilder.uYRMWvRIngW(frameTopology, u6gUMRMWcH1kceAa5oxR_);
		}
		if (flag2 && framePresetType_0 != FramePresetType.K08CoSanLung)
		{
			frameTopology = MezzanineTopologyBuilder.LdIMWy1Te8q(frameTopology, rO4mt7MWhVnc5S4mRiku_);
		}
		SectionDefinition[] array2 = new SectionDefinition[9]
		{
			rSbMqWOxeFe,
			beMMq8TeAJj,
			lNVMq5OIcUX,
			(SectionDefinition)wkOMquJuMyM,
			(SectionDefinition)zGdMq1rYH9B,
			(SectionDefinition)OVGMq7ZR6nr,
			(SectionDefinition)Y4TMqOfDmR5,
			mLRMqq1yoy1,
			iXnMqgNnmlK
		};
		FrameSnapshot qJ4TbUMu7rPGei7j5ecA_ = FrameSnapshot.Create(frameTopology, array2);
		List<SpatialMember> list = new List<SpatialMember>();
		if (bool_2)
		{
			list.AddRange(SecondaryMemberLayoutBuilder.VlXMWKAS7NP(frameTopology, array, mLRMqq1yoy1, mLRMqq1yoy1, iXnMqgNnmlK, StationDistribution.OnTMW7srTmH(6), 1600.0, ColdFormedOrientation.WebToHighSide, BracingPattern.X));
		}
		if (flag)
		{
			list.AddRange(CraneRunwayTopologyBuilder.zQIMWBWyLIx(frameTopology, array, u6gUMRMWcH1kceAa5oxR_, (SectionDefinition)OVGMq7ZR6nr));
		}
		if (flag2)
		{
			list.AddRange(MezzanineTopologyBuilder.U8lMWSynqRT(array, rO4mt7MWhVnc5S4mRiku_, (SectionDefinition)Y4TMqOfDmR5));
		}
		if (bool_4)
		{
			list.AddRange(SkylightMemberBuilder.GgUMW5nSKwR(frameTopology, array, Math.Max(1200.0, double_0 * 0.05), mLRMqq1yoy1));
		}
		return new WarehouseFrameDesign(framePresetType_0, frameTopology, qJ4TbUMu7rPGei7j5ecA_, array2, array, list);
	}

	private FrameTopology PA6MqyxFLU5(FramePresetType framePresetType_0, double double_0, double double_1, double double_2)
	{
		return framePresetType_0 switch
		{
			FramePresetType.K08CoSanLung => MezzanineTopologyBuilder.LdIMWy1Te8q(PortalFrameTopologyBuilder.tsDM10kbGQ6(PortalFrameParameters.UvOM1aLxBfL(double_0, double_1, double_2, 500.0, rSbMqWOxeFe.Id, lNVMq5OIcUX.Id)), new MezzanineParameters(Math.Min(double_1 * 0.58, 4800.0), 0.0, double_0 * 0.48, 4, beMMq8TeAJj.Id, ((SectionDefinition)Y4TMqOfDmR5).Id)), 
			FramePresetType.K01PortalHaiMai => PortalFrameTopologyBuilder.tsDM10kbGQ6(PortalFrameParameters.UvOM1aLxBfL(double_0, double_1, double_2, 500.0, rSbMqWOxeFe.Id, lNVMq5OIcUX.Id)), 
			FramePresetType.K02HaiMaiLech => PortalFrameTopologyBuilder.tsDM10kbGQ6(new PortalFrameParameters(double_0, double_1, Math.Max(1000.0, double_1 - 500.0), double_2, Math.Max(1.0, double_2 * 0.8), 500.0, 500.0, rSbMqWOxeFe.Id, lNVMq5OIcUX.Id)), 
			FramePresetType.K03MotMaiDoc => MonoPitchTopologyBuilder.KnyM1SkOaDT(new MonoPitchFrameParameters(double_0, double_1, double_2, bool_1: true, 500.0, 500.0, rSbMqWOxeFe.Id, lNVMq5OIcUX.Id)), 
			FramePresetType.K04NhieuNhip => MultiSpanTopologyBuilder.YPgM151Yfkv(new MultiSpanFrameParameters(IxMMqSBrKGq(double_0), double_1, double_2, rSbMqWOxeFe.Id, beMMq8TeAJj.Id, lNVMq5OIcUX.Id)), 
			FramePresetType.K05PortalMaiPhu => LeanToTopologyBuilder.W0XM17g0ulr(PortalFrameTopologyBuilder.tsDM10kbGQ6(PortalFrameParameters.UvOM1aLxBfL(double_0, double_1, double_2, 0.0, rSbMqWOxeFe.Id, lNVMq5OIcUX.Id)), new LeanToParameters(LeanToSide.Left, double_0 * 0.22, Math.Max(1000.0, double_1 - 1800.0), rSbMqWOxeFe.Id, lNVMq5OIcUX.Id)), 
			FramePresetType.K06KeoDan => TrussFrameTopologyBuilder.aA6MWss2osG(new TrussFrameParameters(double_0, double_1, double_2, Math.Max(900.0, double_0 * 0.045), 8, WarehouseTrussType.Pratt, rSbMqWOxeFe.Id, ((SectionDefinition)wkOMquJuMyM).Id, ((SectionDefinition)zGdMq1rYH9B).Id)), 
			FramePresetType.K07CoCauTruc => CraneRunwayTopologyBuilder.uYRMWvRIngW(PortalFrameTopologyBuilder.tsDM10kbGQ6(PortalFrameParameters.UvOM1aLxBfL(double_0, double_1, double_2, 500.0, rSbMqWOxeFe.Id, lNVMq5OIcUX.Id)), new CraneRunwayParameters(Math.Max(2500.0, double_1 * 0.72), Math.Max(600.0, double_0 * 0.025), ((SectionDefinition)Y4TMqOfDmR5).Id, ((SectionDefinition)OVGMq7ZR6nr).Id)), 
			_ => throw new NotSupportedException("Preset chua co geometry engine trong Milestone 3."), 
		};
	}

	private static WeldedSectionDefinition Uniform(string name, double depthMm, double widthMm, double webMm, double flangeMm)
	{
		SectionEndDimensions sectionEndDimensions = new SectionEndDimensions(depthMm, widthMm, widthMm);
		return new WeldedSectionDefinition(SectionId.F5KM5nVlGKv(), name, "Q355", 7850.0, WeldedSectionShape.H, sectionEndDimensions, sectionEndDimensions, webMm, flangeMm, flangeMm);
	}

	private static IReadOnlyList<double> IxMMqSBrKGq(double double_0)
	{
		PortalFrameParameters.pTaM1Kho8fF(double_0, "totalSpanMm");
		double num = double_0 * 0.26;
		double num2 = (double_0 - 2.0 * num) / 2.0;
		return new double[4] { num2, num, num, num2 };
	}

	internal static bool RD7Up3QaIMuAa1lT5YAH()
	{
		return tCpQWbQafc9OA4Q7MtP5 == null;
	}
}

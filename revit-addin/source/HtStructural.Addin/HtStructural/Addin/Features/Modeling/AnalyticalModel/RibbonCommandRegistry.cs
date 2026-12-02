using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;
using HtStructural.Addin.Features.Modeling.Foundation.ModelBeTongLot;
using HtStructural.Addin.Features.Rebar.Utility.SlabVisibility;
using HtStructural.Addin.Features.Modeling.RevitToCadBridge.UI;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Numbering.DanhSoTenDamGroup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamRobotTCVN;
using HtStructural.Addin.Features.Parameter.CopyViewFromLink;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamColumn;
using HtStructural.Addin.Features.Rebar.Wall.WaterTankWallDetailing;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoMcnDam;
using HtStructural.Addin.Features.ViewSheet.View.FloorFilterLegend;
using HtStructural.Addin.Features.Rebar.Wall.DimTagWall;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotHopThep;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.ColumnBase;
using HtStructural.Addin.Features.Rebar.Column.Stirrup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongBang;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Setup.HtMCP.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.BeamOverColumn;
using HtStructural.Addin.Commands;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Utility.RebarVolume;
using HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamBeam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.CreatePanel.UI;
using HtStructural.Addin.Features.Management.Downgrade;
using HtStructural.Addin.Features.Rebar.Beam.DamCong;
using HtStructural.Addin.Features.Modeling.Beam.DucDamHaCote;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.UI;
using HtStructural.Addin.Features.Management.IFCExport.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;
using HtStructural.Addin.Features.Estimation.Cost;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.UI;
using HtStructural.Addin.Features.Numbering.DanhSoToHopDam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSanRobot;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.DesignPropertyChanger;
using HtStructural.Addin.Features.ViewSheet.RenameBeamViews;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalCauThang;
using HtStructural.Addin.Features.ViewSheet.View.AlignViewports;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.CreatMcnDam;
using HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;
using HtStructural.Addin.Features.Numbering.RanhDat;
using HtStructural.Addin.Features.Modeling.Beam.ReassignLevel;
using HtStructural.Addin.Features.Modeling.Wall.ChiaVach;
using HtStructural.Addin.Features.Detailing.Section2DStudio.UI;
using HtStructural.Addin.Features.Numbering.PileNumber;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotRobotTCVN;
using HtStructural.Addin.Features.Rebar.Column.McnCot;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RobotQuickView;
using HtStructural.Addin.Features.Rebar.Utility.ShowFirstLast;
using HtStructural.Addin.Features.Rebar.Foundation.CocVuong;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDam;
using HtStructural.Addin.Features.Rebar.Column.McdCot;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThep;
using HtStructural.Addin.Features.Setup.HtAI.UI;
using HtStructural.Addin.Features.ViewSheet.Sheet.SheetCopy;
using HtStructural.Addin.Features.Rebar.Wall.WallDetailing;
using HtStructural.Addin.Features.Rebar.Slab.FloorRebar;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.AutoOrthogonalMembers.UI;
using HtStructural.Addin.Features.Modeling.ModelFromIFCLink;
using HtStructural.Addin.Features.Geometry.ThreeD;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;
using HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Numbering.ToaDoCoc;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;
using HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager;
using HtStructural.Addin.Features.Detailing.QuickRebarSchedule;
using HtStructural.Addin.Features.ViewSheet.TitleBlockSync;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongCoc;
using HtStructural.Addin.Features.Modeling.Beam.SplitBeam;
using HtStructural.Addin.Features.Modeling.Floor.AutoCreation;
using HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;
using HtStructural.Addin.Features.Rebar.Foundation.MongDon;
using HtStructural.Addin.Features.ViewSheet.ScheduleSplitter;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;
using HtStructural.Addin.Features.Rebar.Foundation.BoredPile;
using HtStructural.Addin.Features.Parameter.ParameterManager;
using HtStructural.Addin.Features.Modeling.SteelConnection.CoverPlateSplice;
using HtStructural.Addin.Features.Rebar.Utility.RebarNumber;
using HtStructural.Addin.Features.Modeling.Beam.LanhTo;
using HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;
using HtStructural.Addin.Features.Rebar.Slab.StairSectionAnnotation;
using HtStructural.Addin.Features.Parameter.CopyElementsFromLink;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.MOHINHDaiMong;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd.MultiMcd;
using HtStructural.Addin.Features.ViewSheet.Sheet.PdfManager;
using HtStructural.Addin.Features.Modeling.SteelConnection.FrontPlateSplice;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.SucChiuTaiCoc;
using HtStructural.Addin.Features.Rebar.Slab.Main;
using HtStructural.Addin.Features.Management.Lookup;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;
using HtStructural.Addin.Features.Rebar.Slab.StairDetailing;
using HtStructural.Addin.Features.Modeling.Beam.FromCad;
using HtStructural.Addin.Features.Rebar.Utility.RebarImage;
using HtStructural.Addin.Features.ViewSheet.Sheet.MergeAutoCAD.UI;
using HtStructural.Addin.Features.Rebar.Column.SectionDetail;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.mbCtMongCoc;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;
using HtStructural.Addin.Features.Modeling.Floor.Shaft;
using HtStructural.Addin.Features.Modeling.SteelConnection.MomentEndPlate;
using HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.UI;
using HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep;
using HtStructural.Addin.Features.Rebar.Beam.MainV2;
using HtStructural.Addin.Features.Rebar.Beam.Secondary;
using HtStructural.Addin.Features.Modeling.AutocadModel.CadToEtabs;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;
using HtStructural.Addin.Features.Modeling.AutocadModel.CadToRevit;
using HtStructural.Addin.Features.ViewSheet.ViewArranger;
using HtStructural.Addin.Features.ViewSheet.FoundationViewArranger;
using HtStructural.Addin.Features.Rebar.Utility.TagMultiRebar;
using HtStructural.Addin.Features.Numbering.ElementNumbering;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class RibbonCommandRegistry
{
	internal abstract class JracvWTtfhx8snxZ0xbx
	{
		internal static object SDVwmbrIWYXt1IDc8ckF;

		internal static bool t2XYRlrI82MjDKFRObds()
		{
			return SDVwmbrIWYXt1IDc8ckF == null;
		}
	}

	internal sealed class btJFdCTtIdl5XmTgYDlJ : JracvWTtfhx8snxZ0xbx
	{
		[CompilerGenerated]
		private readonly Type n7jTtSnWHVY;

		[CompilerGenerated]
		private readonly string? cWRTtWqIf2Z;

		[CompilerGenerated]
		private readonly string? PZcTt8tZb95;

		[CompilerGenerated]
		private readonly string? d3HTt50L6kh;

		[CompilerGenerated]
		private readonly string ft6TtuX14Bx;

		private static object? G6i7xVrIu3EmFyJLmc06;

		public Type CommandType
		{
			[CompilerGenerated]
			get
			{
				return n7jTtSnWHVY;
			}
		}

		public string? OverrideName
		{
			[CompilerGenerated]
			get
			{
				return cWRTtWqIf2Z;
			}
		}

		public string? OverrideText
		{
			[CompilerGenerated]
			get
			{
				return PZcTt8tZb95;
			}
		}

		public string? OverrideTooltip
		{
			[CompilerGenerated]
			get
			{
				return d3HTt50L6kh;
			}
		}

		public string IconBaseName
		{
			[CompilerGenerated]
			get
			{
				return ft6TtuX14Bx;
			}
		}

		public btJFdCTtIdl5XmTgYDlJ(Type commandType, string? string_4 = null, string? string_5 = null, string? string_6 = null, [CallerArgumentExpression("commandType")] string? commandTypeExpr = null)
		{
			n7jTtSnWHVY = commandType ?? throw new ArgumentNullException("commandType");
			string text = fcGTtyp0Znj(commandTypeExpr);
			cWRTtWqIf2Z = (string.IsNullOrWhiteSpace(string_4) ? text : string_4);
			PZcTt8tZb95 = string_5;
			d3HTt50L6kh = string_6;
			ft6TtuX14Bx = ((!string.IsNullOrWhiteSpace(OverrideName)) ? OverrideName : CommandType.Name);
		}

		private static string? fcGTtyp0Znj(string? string_4)
		{
			if (string.IsNullOrWhiteSpace(string_4))
			{
				return null;
			}
			string text = string_4.Trim();
			if (text.StartsWith("typeof(", StringComparison.Ordinal) && text.EndsWith(")", StringComparison.Ordinal))
			{
				text = text.Substring(7, text.Length - 8).Trim();
			}
			int num = text.LastIndexOf('.');
			if (num >= 0 && num < text.Length - 1)
			{
				text = text.Substring(num + 1).Trim();
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			return null;
		}

		internal static bool wGpdKwrI1AX4kcFambjR()
		{
			return G6i7xVrIu3EmFyJLmc06 == null;
		}
	}

	internal sealed class pw1JXETt1QC5wvrCaPOW : JracvWTtfhx8snxZ0xbx
	{
		[CompilerGenerated]
		private readonly string JnUTt7kyjAn;

		[CompilerGenerated]
		private readonly string qZOTtOa15kZ;

		[CompilerGenerated]
		private readonly IReadOnlyList<btJFdCTtIdl5XmTgYDlJ> NJXTtqsDaQg;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return JnUTt7kyjAn;
			}
		}

		public string Text
		{
			[CompilerGenerated]
			get
			{
				return qZOTtOa15kZ;
			}
		}

		public IReadOnlyList<btJFdCTtIdl5XmTgYDlJ> Buttons
		{
			[CompilerGenerated]
			get
			{
				return NJXTtqsDaQg;
			}
		}

		public pw1JXETt1QC5wvrCaPOW(string string_2, string string_3, IReadOnlyList<btJFdCTtIdl5XmTgYDlJ> ireadOnlyList_1)
		{
			JnUTt7kyjAn = string_2 ?? throw new ArgumentNullException("name");
			qZOTtOa15kZ = string_3 ?? throw new ArgumentNullException("text");
			NJXTtqsDaQg = ireadOnlyList_1 ?? throw new ArgumentNullException("buttons");
		}
	}

	internal sealed class kdw8KmTtgnkcO5rTW8HG : JracvWTtfhx8snxZ0xbx
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<JracvWTtfhx8snxZ0xbx> rH8TtaOgGNw;

		public IReadOnlyList<JracvWTtfhx8snxZ0xbx> Items
		{
			[CompilerGenerated]
			get
			{
				return rH8TtaOgGNw;
			}
		}

		public kdw8KmTtgnkcO5rTW8HG(IReadOnlyList<JracvWTtfhx8snxZ0xbx> ireadOnlyList_1)
		{
			rH8TtaOgGNw = ireadOnlyList_1 ?? throw new ArgumentNullException("items");
		}
	}

	internal sealed class t33WEHTtKVNZ7himCKQE
	{
		[CompilerGenerated]
		private readonly string fWVTtEHciI9;

		[CompilerGenerated]
		private readonly IReadOnlyList<JracvWTtfhx8snxZ0xbx> e6xTt4y26It;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return fWVTtEHciI9;
			}
		}

		public IReadOnlyList<JracvWTtfhx8snxZ0xbx> Items
		{
			[CompilerGenerated]
			get
			{
				return e6xTt4y26It;
			}
		}

		public t33WEHTtKVNZ7himCKQE(string string_1, IReadOnlyList<JracvWTtfhx8snxZ0xbx> ireadOnlyList_1)
		{
			fWVTtEHciI9 = string_1 ?? throw new ArgumentNullException("name");
			e6xTt4y26It = ireadOnlyList_1 ?? throw new ArgumentNullException("items");
		}
	}

	internal static IReadOnlyList<t33WEHTtKVNZ7himCKQE> KEXn3EUTXGn()
	{
		return new t33WEHTtKVNZ7himCKQE[9]
		{
			new t33WEHTtKVNZ7himCKQE("HT-AI", new JracvWTtfhx8snxZ0xbx[1]
			{
				new btJFdCTtIdl5XmTgYDlJ(typeof(HtAiCopilotCommand), null, "AI\nCopilot", "Tro ly AI Ket cau HtStructural da module: Cot thep, FEM 3D, Ban ve, CAD2D, TCVN ket noi offline.", "typeof(Features.Setup.HtAI.Commands.OpenAiCopilotCommand)")
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_ThamS, new JracvWTtfhx8snxZ0xbx[2]
			{
				new pw1JXETt1QC5wvrCaPOW("CopyParameterCommand", RibbonStrings.Ribbon_Panel_ThamS, new btJFdCTtIdl5XmTgYDlJ[6]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ParameterManagerCommand), null, "Quản Lý Tham Số", "Công cụ Quản lý Shared Parameter File (.txt) & Project Parameters (.rvt) tập trung kèm kiểm toán BIM.", "typeof(Features.ParamManager.ProjectParameterManagerCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CopyParameterCommand), null, RibbonStrings.Ribbon_Btn_CopyThamS, RibbonStrings.Ribbon_Tip_Saochpgitrgiacctham, "typeof(Commands.CopyParameterCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(PurgeUnusedCommand), null, RibbonStrings.Ribbon_Btn_Purge, RibbonStrings.Ribbon_Tip_Xaccitngkhngsdn, "typeof(Commands.PurgeUnusedCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CopyElementsFromLinkCommand), null, RibbonStrings.Ribbon_Btn_CopytLink, RibbonStrings.Ribbon_Tip_SaochpitngtfileRev, "typeof(Commands.CopyElementsFromLinkCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CopyViewFromLinkCommand), null, "Copy View từ Link", "Sao chép View, View Template và Filter từ dự án khác hoặc Revit Link", "typeof(Commands.CopyViewFromLinkCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ModelFromIfcLinkCommand), null, "Dựng từ IFC Link", "Trích xuất cấu kiện Cột, Dầm, Sàn từ file Link IFC và dựng lại trong Revit.", "typeof(Commands.ModelFromIfcLinkCommand)")
				}),
				new btJFdCTtIdl5XmTgYDlJ(typeof(SubcategoryPainterCommand), null, "Gán Sub\nCategory", "Chọn khối trong view 3D và gán subcategory cho nó mà không phải mở Family Editor. Hỗ trợ family lồng nhiều cấp.", "typeof(Features.Management.SubcategoryPainter.SubcategoryPainterCommand)")
			}),
			new t33WEHTtKVNZ7himCKQE("IFC", new JracvWTtfhx8snxZ0xbx[1]
			{
				new btJFdCTtIdl5XmTgYDlJ(typeof(IFCExportCommand), null, "HT IFC\nExport", "Xuất host và các Revit Link đã chọn thành một IFC trên Revit 2024, có kiểm tra tọa độ và báo cáo.", "typeof(Features.Management.IfcExport.IfcExportCommand)")
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_Chn, new JracvWTtfhx8snxZ0xbx[1]
			{
				new pw1JXETt1QC5wvrCaPOW("SelectElement2DCommand", RibbonStrings.Ribbon_Panel_Chn, new btJFdCTtIdl5XmTgYDlJ[5]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SelectElement2DCommand), null, RibbonStrings.Ribbon_Btn_Chn2D, RibbonStrings.Ribbon_Tip_Chnitng2D, "typeof(Commands.SelectElement2DCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SelectStructureCommand), null, RibbonStrings.Ribbon_Btn_ChnKtCu, RibbonStrings.Ribbon_Tip_Chnitngktcu, "typeof(Commands.SelectStructureCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SelectByParameterCommand), null, RibbonStrings.Ribbon_Btn_ChntheoParam, RibbonStrings.Ribbon_Tip_Chnitngtheothams, "typeof(Commands.SelectElementByParameterCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ColorManagerCommand), null, RibbonStrings.Ribbon_Btn_QunlMu, RibbonStrings.Ribbon_Tip_Qunlgnmuchoitng, "typeof(Commands.ColorManagerCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CategoryAppearanceCommand), null, RibbonStrings.Ribbon_Btn_HinThCategory, RibbonStrings.Ribbon_Tip_Gntrongsutgnmuth, "typeof(Commands.CategoryAppearanceCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_nhS, new JracvWTtfhx8snxZ0xbx[4]
			{
				new btJFdCTtIdl5XmTgYDlJ(typeof(DanhSoTenDamGroupCommand), null, "Đánh Số\nDầm", "Đánh số Dầm tự động theo nhóm và phương", "typeof(Features.Numbering.DanhSoTenDamGroup.DanhSoTenDamGroupCommand)"),
				new btJFdCTtIdl5XmTgYDlJ(typeof(DanhSoToHopDamCommand), null, "Đánh Số\nTổ Hợp", "Gom nhóm và đánh số dầm tổ hợp liên tục đồng dạng", "typeof(Features.Numbering.DanhSoToHopDam.DanhSoToHopDamCommand)"),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(DetailNumberCommand), null, RibbonStrings.Ribbon_Btn_SChiTit, RibbonStrings.Ribbon_Tip_nhschitit, "typeof(Commands.DetailNumberCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SheetNumberingCommand), null, RibbonStrings.Ribbon_Btn_SBnV, RibbonStrings.Ribbon_Tip_nhsbnv, "typeof(Commands.SheetNumberingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ElementNumberingCommand), null, RibbonStrings.Ribbon_Btn_SCuKin, RibbonStrings.Ribbon_Tip_nhscukin, "typeof(Commands.ElementNumberingCommand)")
				}),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(AssignColumnMarksCommand), null, RibbonStrings.Ribbon_Btn_TnCt, RibbonStrings.Ribbon_Tip_nhtncttheovtr, "typeof(Commands.AssignColumnMarksCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(GridLevelUtilsCommand), null, "Tiện Ích\nTrục/Tầng", "Đánh số tên trục tự động và các tiện ích Grid/Level", "typeof(Features.Annotation.GridLevel.GridLevelUtilsCommand)"),
					new pw1JXETt1QC5wvrCaPOW("PileTools", "Cọc", new btJFdCTtIdl5XmTgYDlJ[2]
					{
						new btJFdCTtIdl5XmTgYDlJ(typeof(PileNumberCommand), null, "Đánh Số Cọc", "Tự động đánh số thứ tự cọc theo nhóm đài móng và trình tự vị trí", "typeof(Features.Numbering.PileNumber.PileNumberCommand)"),
						new btJFdCTtIdl5XmTgYDlJ(typeof(ToaDoCocCommand), null, "Tọa Độ Cọc", "Tính toán và gán tọa độ X, Y, Z, đỉnh và mũi cọc vào parameter cọc. Hỗ trợ tự động cập nhật.", "typeof(Features.Numbering.ToaDoCoc.PileCoordinateCommand)")
					})
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_Dimension, new JracvWTtfhx8snxZ0xbx[2]
			{
				new pw1JXETt1QC5wvrCaPOW("PlanDimTools", "Tạo Dim", new btJFdCTtIdl5XmTgYDlJ[7]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(GridDimensionCommand), null, RibbonStrings.Ribbon_Btn_DimGrid, RibbonStrings.Ribbon_Tip_Dimlitrc, "typeof(Commands.GridDimensionCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(LevelDimensionCommand), null, RibbonStrings.Ribbon_Btn_DimLevel, RibbonStrings.Ribbon_Tip_Dimcao, "typeof(Commands.LevelDimensionCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(DimColumnCommand), null, "Dim Cột & Vách", "Tạo kích thước định vị Cột và Vách với hệ lưới gần nhất", "typeof(Commands.DimColumnCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(DimMongCocCommand), null, "Dim Cọc", RibbonStrings.Ribbon_Tip_Dimmngcc, "typeof(Commands.DimMongCocCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(FoundationGridDimCommand), null, "Dim Móng", RibbonStrings.Ribbon_Tip_DimMngLi, "typeof(Commands.FoundationGridDimCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(DimBeamCommand), null, RibbonStrings.Ribbon_Btn_DimDm, RibbonStrings.Ribbon_Tip_Dimdm, "typeof(Commands.DimBeamCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ColumnGridDimensionCommand), null, "Dim Dãy Cột", "Tạo kích thước định vị liên tục cho 1 dãy cột với hệ lưới", "typeof(Commands.ColumnRowDimensionCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("SectionDimTools", "Hiệu Chỉnh", new btJFdCTtIdl5XmTgYDlJ[6]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(DimOffsetCommand), null, RibbonStrings.Ribbon_Btn_DimOffset, RibbonStrings.Ribbon_Tip_Dimoffset, "typeof(Commands.DimOffsetCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(MergeDimensionCommand), null, RibbonStrings.Ribbon_Btn_GpDim, RibbonStrings.Ribbon_Tip_GpDim, "typeof(Commands.MergeDimensionCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(JoinDimensionCommand), null, "Nối Dim", "Nối các đoạn dim rời rạc thành một chuỗi dim liên tục", "typeof(Commands.JoinDimensionCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(FlipDimensionCommand), null, "Đảo Chân Dim", "Click liên tục để đảo chân Dimension; click lại để đảo về và nhấn ESC để kết thúc", "typeof(Commands.FlipDimensionCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SplitDimensionCommand), null, "Cắt Dim", "Cắt các chuỗi dim liên tục thành nhiều đoạn dim rời rạc", "typeof(Commands.SplitDimensionCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(DeleteZeroDimensionCommand), null, RibbonStrings.Ribbon_Btn_XaDim0, RibbonStrings.Ribbon_Tip_XaDimcgitr0, "typeof(Commands.DeleteZeroDimensionCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_TagVnBn, new JracvWTtfhx8snxZ0xbx[2]
			{
				new pw1JXETt1QC5wvrCaPOW("TagAndNoteTools", "Thiết Kế Tag", new btJFdCTtIdl5XmTgYDlJ[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(TagDesignerCommand), null, "Thiết Kế Tag", "Trình thiết kế Family Tag cấu kiện trực quan (Visual Tag Designer)", "typeof(Commands.TagDesignerCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(QuanlyGhiChuCommand), null, "Ghi chú Team", "Chụp vùng màn hình, ghi chú phối hợp và xuất HTML", "typeof(Features.Management.QuanlyGhiChu.QuanlyGhiChuCommand)")
				}),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(TagAlignmentCommand), null, RibbonStrings.Ribbon_Btn_CnTag, RibbonStrings.Ribbon_Tip_CnchnhTag, "typeof(Commands.TagAlignmentCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TextLineSyncCommand), null, RibbonStrings.Ribbon_Btn_SyncText, RibbonStrings.Ribbon_Tip_ngbdngtext, "typeof(Commands.TextLineSyncCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(FindReplaceTextCommand), null, RibbonStrings.Ribbon_Btn_FindReplace, RibbonStrings.Ribbon_Tip_Tmvthaythtext, "typeof(Commands.FindAndReplaceTextCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_BnV, new JracvWTtfhx8snxZ0xbx[3]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SheetCopyCommand), null, RibbonStrings.Ribbon_Btn_CopySheet, RibbonStrings.Ribbon_Tip_SaochpSheet, "typeof(Commands.SheetCopyCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SheetNumberUtilityCommand), null, RibbonStrings.Ribbon_Btn_SSheet, RibbonStrings.Ribbon_Tip_TinchnhsSheet, "typeof(Commands.SheetNumberUtilityCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ExportSheetsToCadCommand), null, RibbonStrings.Ribbon_Btn_ExportDWG, RibbonStrings.Ribbon_Tip_XutSheetrafileDWGCAD, "typeof(Commands.ExportSheetsToCadCommand)")
				}),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SplitScheduleCommand), null, "Split\nSchedule", "Chia bảng thống kê dài vào các sheet khác nhau", "typeof(Features.ViewSheet.ScheduleSplitter.SplitScheduleCommand)"),
					new pw1JXETt1QC5wvrCaPOW("ArrangeViewTools", "Dàn View", new btJFdCTtIdl5XmTgYDlJ[4]
					{
						new btJFdCTtIdl5XmTgYDlJ(typeof(ArrangeBeamViewsCommand), null, "Dàn View Dầm", "Tự động chia và dàn các View Mặt cắt dọc/ngang Dầm ra các Sheet", "typeof(Features.ViewSheet.ViewArranger.ArrangeBeamViewsCommand)"),
						new btJFdCTtIdl5XmTgYDlJ(typeof(RenameBeamViewsCommand), null, "Đổi Tên View", "Đổi tên view Dầm, Cột, Móng theo Mark cấu kiện", "typeof(Features.ViewSheet.RenameBeamViews.RenameBeamViewsCommand)"),
						new btJFdCTtIdl5XmTgYDlJ(typeof(ArrangeColumnViewsCommand), null, "Dàn View Cột", "Tự động chia và dàn các View Mặt cắt dọc/ngang Cột ra các Sheet", "typeof(Features.ViewSheet.ColumnViewArranger.ArrangeColumnViewsCommand)"),
						new btJFdCTtIdl5XmTgYDlJ(typeof(ArrangeFoundationViewsCommand), null, "Dàn View Móng", "Tự động dàn các View Mặt bằng/Mặt cắt Móng ra các Sheet", "typeof(Features.ViewSheet.FoundationViewArranger.ArrangeFoundationViewsCommand)")
					})
				}),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(PdfManagerCommand), null, "Xuất & Gộp\nPDF", "Xuất bản vẽ ra PDF, quản lý gộp file và tạo Bookmark tự động theo Sheet Name và Sheet Number.", "typeof(Features.ViewSheet.Sheet.PdfManager.PdfManagerCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(MergeAutoCadCommand), null, "Gộp Layout\nAutoCAD", "Gộp các Layouts bản vẽ từ nhiều file DWG vào một file AutoCAD duy nhất.", "typeof(Features.ViewSheet.Sheet.MergeAutoCAD.Commands.MergeLayoutsCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(BatchInsertViewsCommand), "BatchInsertViewsCommand", "Chèn View", "Chèn view mặt bằng hàng loạt vào Sheet, tự động tăng số hiệu sheet và đồng bộ tọa độ tuyệt đối.", "typeof(Commands.BatchInsertViewsCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_View, new JracvWTtfhx8snxZ0xbx[2]
			{
				new pw1JXETt1QC5wvrCaPOW("CreateViewTools", "Tạo & Copy View", new btJFdCTtIdl5XmTgYDlJ[6]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(CreatePlanViewsFromLevelCommand), null, RibbonStrings.Ribbon_Btn_ToViewPlan, RibbonStrings.Ribbon_Tip_ToViewmtbngtLevel, "typeof(Commands.CreatePlanViewsFromLevelCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(Create3DViewLevelCommand), null, RibbonStrings.Ribbon_Btn_ToView3D, RibbonStrings.Ribbon_Tip_ToView3DtLevel, "typeof(Commands.Create3DViewLevelCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ViewCopyCommand), null, RibbonStrings.Ribbon_Btn_CopyView, RibbonStrings.Ribbon_Tip_SaochpView, "typeof(Commands.ViewCopyCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(FloorFilterLegendCommand), null, RibbonStrings.Ribbon_Btn_FloorLegend, RibbonStrings.Ribbon_Tip_Legendlcsn, "typeof(Commands.FloorFilterLegendCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(MoveArray3DCommand), null, RibbonStrings.Ribbon_Btn_Move3D, RibbonStrings.Ribbon_Tip_MoveArray3D, "typeof(Commands.MoveArray3DCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TitleBlockSyncCommand), null, "Đồng bộ\nKhung Tên", "Đồng bộ vị trí Khung Tên giống nhau trên các Sheets", "typeof(Features.ViewSheet.TitleBlockSync.TitleBlockSyncCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("ViewTools", "Hiệu Chỉnh View", new btJFdCTtIdl5XmTgYDlJ[6]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ViewFilterCopyCommand), null, RibbonStrings.Ribbon_Btn_ViewFilter, RibbonStrings.Ribbon_Tip_BlcView, "typeof(Commands.ViewFilterCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(MoveCropViewCommand), null, RibbonStrings.Ribbon_Btn_MoveCrop, RibbonStrings.Ribbon_Tip_DichuynCropView, "typeof(Commands.MoveCropViewCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SelectCropViewCommand), null, RibbonStrings.Ribbon_Btn_SelectCrop, RibbonStrings.Ribbon_Tip_ChnCropView, "typeof(Commands.SelectCropViewCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(RoundCropViewCommand), null, RibbonStrings.Ribbon_Btn_RoundCrop, RibbonStrings.Ribbon_Tip_LmtrnCropView, "typeof(Commands.RoundCropViewCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ReferenceOtherViewCommand), null, RibbonStrings.Ribbon_Btn_ReferenceView, RibbonStrings.Ribbon_Tip_Chuynsectionthnhthamchi, "typeof(Commands.ReferenceOtherViewCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(AlignViewportsCommand), null, RibbonStrings.Ribbon_Btn_AlignViewport, RibbonStrings.Ribbon_Tip_Cnchnhviewporttrnsheet, "typeof(Commands.AlignViewportsCommand)")
				})
			})
		};
	}

	internal static IReadOnlyList<t33WEHTtKVNZ7himCKQE> v9Tn34FUV8Q()
	{
		return new t33WEHTtKVNZ7himCKQE[11]
		{
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_Ct, new JracvWTtfhx8snxZ0xbx[1]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ModelColumnCommand), null, RibbonStrings.Ribbon_Btn_DngCt, RibbonStrings.Ribbon_Tip_Dngctktcu, "typeof(Commands.ModelColumnCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SplitElementByLevelCommand), null, RibbonStrings.Ribbon_Btn_CttheoLevel, RibbonStrings.Ribbon_Tip_CtcukintheoLevel, "typeof(Commands.SplitElementByLevelCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_Mng, new JracvWTtfhx8snxZ0xbx[1]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ModelFoundationCommand), null, RibbonStrings.Ribbon_Btn_DngMng, RibbonStrings.Ribbon_Tip_Dngmngktcu, "typeof(Commands.ModelFoundationCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ModelBeTongLotCommand), null, "Bê Tông Lót", "Dựng bản bê tông lót dưới móng, dầm theo hình học 2D", "typeof(Features.Modeling.Foundation.ModelBeTongLot.ModelBeTongLotCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_Dm, new JracvWTtfhx8snxZ0xbx[3]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ModelVietnameseRoofPurlinsCommand), null, "Xà Gồ Mái", "Dựng hệ xà gồ, cầu phong, li tô 2-3 lớp cho mái Thái, mái Nhật.", "typeof(Commands.ModelVietnameseRoofPurlinsCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(AlignFloorsToBeamsCommand), null, RibbonStrings.Ribbon_Btn_CnSnDm, RibbonStrings.Ribbon_Tip_Cnchnhmpsnvodm, "typeof(Commands.AlignFloorToBeamCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(DucDamHaCoteCommand), null, "Đục Dầm\nHạ Cốt", "Đục dầm hạ cốt khu WC trên mặt bằng theo vùng pick hình chữ nhật", "typeof(Features.Modeling.Beam.DucDamHaCote.DucDamHaCoteCommand)")
				}),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(AlignStructuralElementsCommand), null, RibbonStrings.Ribbon_Btn_CnDmCt, RibbonStrings.Ribbon_Tip_Cnchnhdmcttheoliho, "typeof(Commands.AlignStructuralElementsCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(JoinCollinearBeamsCommand), null, RibbonStrings.Ribbon_Btn_NiDm, RibbonStrings.Ribbon_Tip_Niccondmcngphngn, "typeof(Commands.JoinCollinearBeamsCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(LanhToCommand), null, RibbonStrings.Ribbon_Btn_DngLanhT, RibbonStrings.Ribbon_Tip_Tngdngdmlanhttc, "typeof(Features.Modeling.Beam.LanhTo.LanhToCommand)")
				}),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ReassignLevelCommand), null, RibbonStrings.Ribbon_Btn_GnLevel, RibbonStrings.Ribbon_Tip_GnliLevelchoDmSn, "typeof(Commands.ReassignLevelCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SplitBeamCommand), null, "Chia Dầm", "Chia dầm liên tục thành nhiều đoạn tại cột, dầm giao, vách, móng", "typeof(Features.Modeling.Beam.SplitBeam.SplitBeamCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ChiaVachCommand), null, "Chia Vách", "Chia vách kết cấu thành nhiều đoạn tại lưới trục, cột, level, đáy/đỉnh dầm", "typeof(Features.Modeling.Walls.ChiaVach.ChiaVachCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_Sn, new JracvWTtfhx8snxZ0xbx[1]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(AutoFloorCreationCommand), null, RibbonStrings.Ribbon_Btn_AutoSn, RibbonStrings.Ribbon_Tip_Tosntngtdmbaokn, "typeof(Commands.AutoFloorCreationCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SplitFloorByLineCommand), null, RibbonStrings.Ribbon_Btn_ChiaSn, RibbonStrings.Ribbon_Tip_ChiasntheongDetailLin, "typeof(Commands.SplitFloorByLineCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(JoinCauKienCommand), null, RibbonStrings.Ribbon_Btn_JoinCuKin, RibbonStrings.Ribbon_Tip_Joincukinbtng, "typeof(Commands.JoinCauKienCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_ToMi, new JracvWTtfhx8snxZ0xbx[4]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SectionManagerCommand), null, RibbonStrings.Ribbon_Btn_QLSection, RibbonStrings.Ribbon_Tip_QunlSection, "typeof(Commands.SectionManagerCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CreateGridAndLevelCommand), null, RibbonStrings.Ribbon_Btn_GridLevel, RibbonStrings.Ribbon_Tip_ToGridvLevel, "typeof(Commands.CreateGridAndLevelCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ShaftOpeningCommand), null, RibbonStrings.Ribbon_Btn_ShaftOpening, RibbonStrings.Ribbon_Tip_TolmShafttdmsn, "typeof(Commands.ShaftOpeningCommand)")
				}),
				new btJFdCTtIdl5XmTgYDlJ(typeof(TownhouseFastModelCommand), "TownhouseFastModelCommand", "Dựng\nNhà Phố", "Dựng nhanh kết cấu nhà phố trên canvas, kiểm tra và đồng bộ an toàn vào Revit.", "typeof(Features.Modeling.TownhouseFastModel.Commands.TownhouseFastModelCommand)"),
				new btJFdCTtIdl5XmTgYDlJ(typeof(RanhDatCommand), null, "Vẽ Ranh\nĐất", "Dựng ranh giới đất từ danh sách tọa độ nhập tay hoặc copy từ Excel.", "typeof(Features.Numbering.RanhDat.RanhDatCommand)"),
				new btJFdCTtIdl5XmTgYDlJ(typeof(StairFamilyDesignerCommand), null, "Thiết kế\nCầu thang", "Thiết kế nhanh mặt bằng, tạo Generic Model Family bê tông hoặc cầu thang kiến trúc native Revit", "typeof(Features.Modeling.StairFamily.Commands.StairFamilyDesignerCommand)")
			}),
			new t33WEHTtKVNZ7himCKQE("Chuyển Đổi", new JracvWTtfhx8snxZ0xbx[1]
			{
				new btJFdCTtIdl5XmTgYDlJ(typeof(RevitDowngradeCommand), null, "Hạ Đời\nModel", "Hạ đời mô hình từ Revit 2027 xuống Revit phiên bản thấp hơn (2024+)", "typeof(Features.Management.Downgrade.RevitDowngradeCommand)")
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_Excel, new JracvWTtfhx8snxZ0xbx[1]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ElementToExcelCommand), null, RibbonStrings.Ribbon_Btn_ExportCK, RibbonStrings.Ribbon_Tip_XutcukinraExcel, "typeof(Commands.ElementToExcelCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ScheduleExporterCommand), null, RibbonStrings.Ribbon_Btn_ExportSchedule, RibbonStrings.Ribbon_Tip_Xutbngthngk, "typeof(Commands.ScheduleExporterCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_DTon, new JracvWTtfhx8snxZ0xbx[2]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ScanBeamsCommand), null, RibbonStrings.Ribbon_Btn_QutDm, RibbonStrings.Ribbon_Tip_Qutdm, "typeof(Commands.ScanBeamsCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(RebarManagerCommand), null, RibbonStrings.Ribbon_Btn_QLCtThp, RibbonStrings.Ribbon_Tip_Qunlctthp, "typeof(Commands.RebarManagerCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ScanColumnsCommand), null, RibbonStrings.Ribbon_Btn_QutCt, RibbonStrings.Ribbon_Tip_Qutct, "typeof(Commands.ScanColumnsCommand)")
				}),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ScanFoundationsCommand), null, RibbonStrings.Ribbon_Btn_QutMng, RibbonStrings.Ribbon_Tip_Qutmng, "typeof(Commands.ScanFoundationsCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(RoughStructureEstimationCommand), null, "Dự Toán CP", "Lập dự toán chi phí khối lượng phần thô (Bê tông, Ván khuôn, Cốt thép)", "typeof(Commands.RoughStructureEstimationCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(FormworkCommand), null, "Ván Khuôn", "Tính toán khối lượng và dựng mô hình ván khuôn 3D", "typeof(Commands.FormworkCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE("Steel", new JracvWTtfhx8snxZ0xbx[5]
			{
				new pw1JXETt1QC5wvrCaPOW("SteelBeamColumnPulldown", "Dầm - Cột", new btJFdCTtIdl5XmTgYDlJ[4]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelMomentEndPlateCommand), null, "Dầm - Cột (Mô-men)", "Thiết kế liên kết mô-men dầm - cột (Moment End Plate)", "typeof(Commands.SteelMomentEndPlateCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelShearBeamColumnCommand), null, "Dầm - Cột (Cắt)", "Thiết kế liên kết chịu cắt dầm - cột (Shear Connection)", "typeof(Commands.SteelShearBeamColumnCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelColumnTopRafterCommand), null, "Nút Cột - Kèo", "Thiết kế liên kết nút đỉnh cột thép và kèo mái (End plate, cap plate, stiffeners, bolts, welds)", "typeof(Commands.SteelColumnTopRafterCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelBeamOverColumnCommand), null, "Dầm Gác Cột", "Thiết kế liên kết dầm/kèo thép chạy liên tục qua đỉnh cột hoặc gối tựa khớp (Cap plate, fin plate, bolts)", "typeof(Commands.SteelBeamOverColumnCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("SteelSplicePulldown", "Nối Dầm", new btJFdCTtIdl5XmTgYDlJ[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelFrontPlateSpliceCommand), null, "Mặt Bích Đối Đầu", "Thiết kế liên kết mặt bích đối đầu dầm (Front Plate Splice)", "typeof(Commands.SteelFrontPlateSpliceCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelCoverPlateSpliceCommand), null, "Nối Dầm/Cột (Bản Kẹp)", "Thiết kế liên kết nối dầm, nối cột bằng 4 bản kẹp (2 cánh + 2 bụng) và bu lông cường độ cao (Cover Plate Splice)", "typeof(Commands.SteelCoverPlateSpliceCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelShearBeamBeamCommand), null, "Dầm - Dầm (Cắt)", "Thiết kế liên kết chịu cắt dầm - dầm (Shear Connection)", "typeof(Commands.SteelShearBeamBeamCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("SteelBaseStiffenerPulldown", "Chân Cột\n& Sườn", new btJFdCTtIdl5XmTgYDlJ[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelColumnBaseCommand), null, "Chân Cột", "Thiết kế liên kết chân cột (Column Base)", "typeof(Commands.SteelColumnBaseCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelWebStiffenerCommand), null, "Sườn Bụng Dầm/Cột", "Tạo các tấm sườn gia cường bản bụng dầm hoặc cột thép với đa dạng chế độ rải khoảng cách", "typeof(Commands.SteelWebStiffenerCommand)")
				}),
				new btJFdCTtIdl5XmTgYDlJ(typeof(GenericConnectionDetailerCommand), null, "Chi Tiết\nLK 3D", "Vẽ chi tiết liên kết thép 2D (bản mã, bu lông, sườn, hàn) trên 3 mặt phẳng và dựng mô hình 3D tổng quát", "typeof(Features.Modeling.SteelConnection.GenericDetailer.Commands.GenericConnectionDetailerCommand)"),
				new pw1JXETt1QC5wvrCaPOW("SteelStructurePulldown", "Hệ Khung\nThép", new btJFdCTtIdl5XmTgYDlJ[4]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(TrussDesignerCommand), null, "Dàn Thép", "Thiết kế & dựng mô hình Dàn Thép / Kèo Thép TCVN", "typeof(Features.Modeling.Truss.Commands.TrussDesignerCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelWarehousePreviewCommand), "SteelWarehousePreviewCommand", "Nhà Xưởng Thép", "Cấu hình và xem trước 2D/3D các mẫu khung thép nhà xưởng", "typeof(Features.Modeling.SteelWarehouse.Commands.SteelWarehousePreviewCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelStairDesignerCommand), null, "Cầu Thang Thép", "Thiết kế và dựng mô hình cầu thang thép thoát hiểm nhiều tầng", "typeof(Features.Modeling.SteelStair.Commands.SteelStairDesignerCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelProfileLibraryCommand), null, "Thư Viện Profile", "Tạo tiết diện, nạp Type Dầm/Cột thép và xuất Profile RFA", "typeof(Features.Modeling.SteelProfileLibrary.Commands.SteelProfileLibraryCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE("Bể", new JracvWTtfhx8snxZ0xbx[1]
			{
				new btJFdCTtIdl5XmTgYDlJ(typeof(HtTankWorkspaceCommand), null, "HT\nTank", "Triển khai bể nước ngầm và bể tự hoại: thông số, bản vẽ 2D, bảng thép, xuất Revit/DXF/CSV", "typeof(Features.Modeling.HtTank.HtTankWorkspaceCommand)")
			}),
			new t33WEHTtKVNZ7himCKQE("Studio", new JracvWTtfhx8snxZ0xbx[1]
			{
				new btJFdCTtIdl5XmTgYDlJ(typeof(FamilyStudioCommand), null, "Family\nStudio", "Mở studio thiết kế Family 3D trực quan (Bàn ghế, Tủ kệ, Thiết bị) và tự động dựng vào Revit qua MCP WebSocket.", "typeof(Features.Setup.HtMCP.Commands.OpenFamilyStudioCommand)")
			})
		};
	}

	internal static IReadOnlyList<t33WEHTtKVNZ7himCKQE> Xsdn3oh2W2u()
	{
		return new t33WEHTtKVNZ7himCKQE[8]
		{
			new t33WEHTtKVNZ7himCKQE("Analytical Model", new JracvWTtfhx8snxZ0xbx[3]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(DeleteDuplicateAnalyticalCommand), null, "Xóa Trùng Lặp", "Xóa các Analytical Member và Panel bị trùng lặp hình học", "typeof(Features.Modeling.AnalyticalModel.CleanupDuplicate.CleanupDuplicateCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(AutoSplitAnalyticalPanelsCommand), null, "Chia Sàn", "Tự động chia Analytical Panel (Sàn/Vách) bằng các đường giao cắt của Analytical Member", "typeof(Features.Modeling.AnalyticalModel.AutoDividePanels.AutoDividePanelsCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ConnectAnalyticalNodesCommand), null, "Nối Điểm", "Tự động kết nối các nút của Analytical Member nằm trong vùng sai số (Tolerance)", "typeof(Features.Modeling.AnalyticalModel.AutoConnectNodes.AutoConnectNodesCommand)")
				}),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ExtendTrimAnalyticalMembersCommand), null, "Extend / Trim", "Phóng/cắt các đầu ngàm tự do của Analytical Member đâm vào thanh giao nhau gần nhất", "typeof(Features.Modeling.AnalyticalModel.ExtendTrimMembers.ExtendTrimMembersCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(AlignAnalyticalPanelsCommand), null, "Align Panel", "Điều chỉnh biên của Analytical Panel để bắt điểm (snap) vào Analytical Member gần nhất", "typeof(Features.Modeling.AnalyticalModel.AlignPanels.AlignPanelsCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CreatePanelCommand), null, "Tạo Panel", "Tạo Analytical Panel (Sàn/Vách) từ mặt phẳng hoặc các nút chọn", "typeof(Features.Modeling.AnalyticalModel.CreatePanel.CreatePanelCommand)")
				}),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(AutoOrthogonalMembersCommand), null, "Căn Vuông Góc", "Tự động phát hiện và nắn thẳng các Dầm/Cột bị vẽ lệch phương so với trục tọa độ", "typeof(Features.Modeling.AnalyticalModel.AutoOrthogonalMembers.AutoOrthogonalMembersCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(JoinAnalyticalPanelLinesCommand), null, "Join Line\nSàn", "Gộp các đường bao Sàn (hoặc vách) nối tiếp nhau thành 1 đường liên tục để tối ưu hình học.", "typeof(Features.Modeling.AnalyticalModel.SimplifyPanelContour.SimplifyPanelContourCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE("Revit - Etabs", new JracvWTtfhx8snxZ0xbx[2]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new pw1JXETt1QC5wvrCaPOW("AnalyticalModelTools", RibbonStrings.Ribbon_Btn_SoDoTinh, new btJFdCTtIdl5XmTgYDlJ[3]
					{
						new btJFdCTtIdl5XmTgYDlJ(typeof(AnalyticalModelCommand), null, RibbonStrings.Ribbon_Btn_SoDoTinh, RibbonStrings.Ribbon_Tip_SoDoTinh, "typeof(Commands.AnalyticalModelCommand)"),
						new btJFdCTtIdl5XmTgYDlJ(typeof(AnalyticalModelManagerCommand), null, "Quản lý Mô hình", "Quản lý, khảo sát và chẩn đoán lỗi mô hình sơ đồ tính giống như ETABS", "typeof(Commands.AnalyticalModelManagerCommand)"),
						new btJFdCTtIdl5XmTgYDlJ(typeof(HtAnalysisCommand), null, "HT-Analysis", "Phân tích và kiểm chứng nội lực mô hình kết cấu chuẩn xác ETABS (< 0.13%)", "typeof(Features.Modeling.AnalyticalModel.HTAnalysis.HtAnalysisCommand)")
					}),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ModelEtabsCommand), null, "Mô Hình ETABS 3D", "Tạo mô hình 3D kết cấu, tùy chỉnh lưới/tầng/tiết diện và xuất sang ETABS, Robot, Revit", "typeof(Features.Modeling.AnalyticalModel.ModelEtabs.ModelEtabsCommand)"),
					new pw1JXETt1QC5wvrCaPOW("ExportEtabsTools", RibbonStrings.Ribbon_Btn_XuatETABS, new btJFdCTtIdl5XmTgYDlJ[3]
					{
						new btJFdCTtIdl5XmTgYDlJ(typeof(ExportEtabsCommand), null, RibbonStrings.Ribbon_Btn_XuatETABS, RibbonStrings.Ribbon_Tip_XuatETABS, "typeof(Commands.ExportEtabsCommand)"),
						new btJFdCTtIdl5XmTgYDlJ(typeof(ImportEtabsCommand), null, "Nhập ETABS", "Nhập mô hình từ ETABS đang chạy vào Revit (Grid, Level, Cột, Dầm, Vách, Sàn)", "typeof(Commands.ImportEtabsCommand)"),
						new btJFdCTtIdl5XmTgYDlJ(typeof(ExportRobotCommand), null, "Xuất Robot", "Xuất sơ đồ tính sang Autodesk Robot Structural Analysis đang mở (lưới, tầng, thanh, tấm, gối tựa, tải trọng, tổ hợp)", "typeof(Commands.ExportRobotCommand)")
					})
				}),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(AnalyticalCauThangCommand), null, RibbonStrings.Ribbon_Btn_CauThang, RibbonStrings.Ribbon_Tip_CauThang, "typeof(Features.Modeling.AnalyticalModel.AnalyticalCauThang.AnalyticalCauThangCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(StripModelingCommand), null, "Vẽ Stripmodel", "Vẽ dải Strip cho Sàn và xuất sang ETABS", "typeof(Features.Modeling.AnalyticalModel.StripModeling.StripModelingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ModelEtabsFoundationCommand), null, "Vẽ Móng ETABS", "Dựng hình, bố trí Móng theo lưới trên mặt bằng và xuất dữ liệu sang ETABS", "typeof(Features.Modeling.AnalyticalModel.MohinhDaiMong.ModelEtabsFoundationCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE("CAD 2D", new JracvWTtfhx8snxZ0xbx[2]
			{
				new btJFdCTtIdl5XmTgYDlJ(typeof(Cad2dCommand), null, "CAD 2D\nManager", "Quản lý khung DWG, Drafting View, Sheet và đồng bộ CAD giữ nguyên Viewport.", "typeof(Features.Modeling.AutocadModel.CAD2D.Commands.OpenCadManagerCommand)"),
				new btJFdCTtIdl5XmTgYDlJ(typeof(RevitToCadBridgeCommand), null, "3D sang\nAutoCAD", "Trích xuất hình học 3D & cốt thép từ Revit đẩy trực tiếp sang AutoCAD/ZWCAD (Mặt bằng, Dầm, Cột, Móng, Thống kê thép) hoặc xuất file .htcad.json.", "typeof(Features.Modeling.RevitToCadBridge.Commands.RevitToCadBridgeCommand)")
			}),
			new t33WEHTtKVNZ7himCKQE("Cad - Etabs", new JracvWTtfhx8snxZ0xbx[1]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(CadToEtabsCommand), null, "CAD to\nETABS", "Tự động xuất Lưới, Tầng và Element từ AutoCAD sang ETABS", "typeof(Features.Modeling.AutocadModel.CadToEtabs.CadToEtabsCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CadToRevitCommand), null, "CAD to\nRevit", "CAD to Revit", "typeof(Features.Modeling.AutocadModel.CadToRevit.CadToRevitCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CadLinkRevitCommand), null, "Batch\nCAD Link", "Tự động xuất liên tục hàng loạt các file DWG từ AutoCAD và dóng mốc tọa độ chính xác vào mặt bằng Revit.", "typeof(Features.Modeling.AutocadModel.CadLinkRevit.CadLinkRevitCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE("Gán Tải", new JracvWTtfhx8snxZ0xbx[2]
			{
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(AnalyticalWallLoadCommand), null, RibbonStrings.Ribbon_Btn_TaiTuong, RibbonStrings.Ribbon_Tip_TaiTuong, "typeof(Features.Modeling.AnalyticalModel.WallLoad.AnalyticalWallLoadCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(AnalyticalFloorLoadCommand), null, RibbonStrings.Ribbon_Btn_TaiSanAM, RibbonStrings.Ribbon_Tip_TaiSanAM, "typeof(Features.Modeling.AnalyticalModel.AnalyticalFloorLoad.AnalyticalFloorLoadCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(WindLoadCommand), null, RibbonStrings.Ribbon_Btn_TaiGio, RibbonStrings.Ribbon_Tip_TaiGio, "typeof(Features.Modeling.AnalyticalModel.Tinhgio.WindLoadCommand)")
				}),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(LoadCombinationsCommand), "LoadCombos", RibbonStrings.Ribbon_Btn_ToHopTL, RibbonStrings.Ribbon_Tip_ToHopTL, "typeof(Features.Modeling.AnalyticalModel.LoadCombinations.CreateLoadCombosCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(LoadVisibilityCommand), null, RibbonStrings.Ribbon_Btn_AnHienTai, RibbonStrings.Ribbon_Tip_AnHienTai, "typeof(Features.Modeling.AnalyticalModel.AnHienAnalyticalModel.LoadVisibilityCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SeismicLoadCommand), null, "Tải\nĐộng Đất", "Tính tải trọng động đất theo TCVN 9386:2025 (tĩnh lực ngang tương đương + phổ phản ứng), gán vào ETABS / Robot", "typeof(Features.Modeling.AnalyticalModel.TaiDongDat.SeismicLoadCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE("Tính toán BTCT", new JracvWTtfhx8snxZ0xbx[5]
			{
				new pw1JXETt1QC5wvrCaPOW("DesignMongGroup", "Móng", new btJFdCTtIdl5XmTgYDlJ[6]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhMongDonCommand), null, "Móng Đơn", "Tính toán thiết kế móng đơn từ dữ liệu nội lực ETABS", "typeof(Features.Modeling.AnalyticalModel.TinhMongDon.TinhMongDonCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhmongbangCommand), null, "Móng Băng", "Dựng hình nhanh Móng Băng chữ Thập/chữ T từ Lưới trục", "typeof(Features.Modeling.AnalyticalModel.Tinhmongbang.TinhMongBangCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhmongcocCommand), null, RibbonStrings.Ribbon_Btn_TinhMongCoc, RibbonStrings.Ribbon_Tip_TinhMongCoc, "typeof(Features.Modeling.AnalyticalModel.Tinhmongcoc.TinhMongCocCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SucChiuTaiCocCommand), null, "Sức Chịu Tải Cọc", "Tính toán sức chịu tải cọc theo TCVN 10304:2025 & so sánh kinh tế đa cọc", "typeof(Features.Modeling.AnalyticalModel.SucChiuTaiCoc.SucChiuTaiCocCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhMongDonRobotCommand), null, "Tính Móng Đơn (Robot)", "Tính toán thiết kế Móng Đơn TCVN từ nội lực của phần mềm Robot Structural Analysis", "typeof(Features.Modeling.AnalyticalModel.TinhMongDonRobot.TinhMongDonRobotCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhMongCocRobotCommand), null, "Tính Móng Cọc (Robot)", "Tính toán thiết kế Móng Cọc TCVN từ nội lực của phần mềm Robot Structural Analysis", "typeof(Features.Modeling.AnalyticalModel.TinhMongCocRobot.TinhMongCocRobotCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("DesignCotVachGroup", "Cột & Vách", new btJFdCTtIdl5XmTgYDlJ[5]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(LucDocQuyDoiCommand), null, "Lực Dọc Quy Đổi / P-Delta", "Kiểm tra lực dọc quy đổi cột, vách và hiệu ứng P-Delta từ ETABS hoặc Robot", "typeof(Features.Modeling.AnalyticalModel.LucDocQuyDoi.LucDocQuyDoiCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhCotTCVNCommand), null, RibbonStrings.Ribbon_Btn_TinhCot, RibbonStrings.Ribbon_Tip_TinhCot, "typeof(Features.Modeling.AnalyticalModel.TinhCotTCVN.TinhCotTCVNCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhCotTronCommand), null, "Cột Tròn", "Tính toán thiết kế Cột Tròn từ dữ liệu nội lực ETABS", "typeof(Features.Modeling.AnalyticalModel.TinhCotTron.TinhCotTronCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhCotRobotTCVNCommand), null, "Tính Cột (Robot)", "Tính toán thiết kế Cột TCVN từ nội lực của phần mềm Robot Structural Analysis", "typeof(Features.Modeling.AnalyticalModel.TinhCotRobotTCVN.TinhCotRobotTCVNCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhVachDonCommand), null, "Tính Vách Đơn", "Tính toán cốt thép vách đơn độc lập dựa trên nội lực ETABS", "typeof(Features.Modeling.AnalyticalModel.TinhVachDon.Commands.TinhVachDonCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("DesignDamGroup", "Dầm BT", new btJFdCTtIdl5XmTgYDlJ[5]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhDamTCVNCommand), null, RibbonStrings.Ribbon_Btn_TinhDam, RibbonStrings.Ribbon_Tip_TinhDam, "typeof(Features.Modeling.AnalyticalModel.TinhDamTCVN.TinhDamTCVNCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhDamRobotTCVNCommand), null, "Tính Dầm (Robot)", "Tính toán thiết kế Dầm từ dữ liệu nội lực phần mềm Robot Structural Analysis", "typeof(Features.Modeling.AnalyticalModel.TinhDamRobotTCVN.TinhDamRobotTCVNCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ToiUuHoaEtabsCommand), null, "Tối Ưu ETABS", "Tối ưu hóa tự động tiết diện Dầm & Cột trong mô hình ETABS theo TCVN 5574:2018", "typeof(Features.Modeling.AnalyticalModel.ToiUuHoaEtabs.ToiUuHoaEtabsCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(QuickBeam2DCommand), null, "Tính Nhanh\nDầm 2D", "Tính nhanh dầm 2D liên tục bằng giải thuật FEM Skyline LDLᵀ và bố trí thép theo TCVN 5574:2018", "typeof(Features.Modeling.AnalyticalModel.QuickBeam2D.QuickBeam2DCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ToiUuHoaRobotCommand), null, "Tối Ưu Robot", "Tối ưu hóa tự động tiết diện Dầm & Cột trong mô hình Robot Structural Analysis theo TCVN 5574:2018", "typeof(Features.Modeling.AnalyticalModel.ToiUuHoaRobot.ToiUuHoaRobotCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("DesignSanGroup", "Sàn", new btJFdCTtIdl5XmTgYDlJ[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhSanCommand), null, RibbonStrings.Ribbon_Btn_TinhSanDesign, RibbonStrings.Ribbon_Tip_TinhSanDesign, "typeof(Features.Modeling.AnalyticalModel.TinhSan.TinhSanCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(TinhSanRobotCommand), null, "Tính Sàn (Robot)", "Tính toán thiết kế Sàn TCVN từ nội lực của phần mềm Robot Structural Analysis", "typeof(Features.Modeling.AnalyticalModel.TinhSanRobot.TinhSanRobotCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("DesignThuyetMinhGroup", "Thuyết Minh", new btJFdCTtIdl5XmTgYDlJ[1]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ThuyetMinhKetCauCommand), null, RibbonStrings.Ribbon_Btn_ThuyetMinh, RibbonStrings.Ribbon_Tip_ThuyetMinh, "typeof(Features.Modeling.AnalyticalModel.ThuyetMinhKetCau.ThuyetMinhKetCauCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE("Tính toán KCT", new JracvWTtfhx8snxZ0xbx[4]
			{
				new pw1JXETt1QC5wvrCaPOW("DesignCotThepGroup", "Cột Thép", new btJFdCTtIdl5XmTgYDlJ[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelColumnDesignCommand), null, "Cột Thép I/H", "Kiểm toán cột thép chữ I/H tiết diện đều hoặc vát theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhCotThep.SteelColumnDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelBoxColumnDesignCommand), null, "Cột Thép Hộp", "Kiểm toán cột thép hộp kín theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhCotHopThep.SteelBoxColumnDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelPipeColumnDesignCommand), null, "Cột Thép Ống", "Kiểm toán cột thép ống tròn Cấp 2 theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhCotThepOngTron.SteelPipeColumnDesignCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("DesignDamThepGroup", "Dầm Thép", new btJFdCTtIdl5XmTgYDlJ[4]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelBeamDesignCommand), null, "Dầm Cấp 1 (Đàn hồi)", "Kiểm toán dầm thép chữ I/H cấp 1 theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhDamThep.SteelBeamDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelBeamClass2DesignCommand), null, "Dầm Cấp 2 (Đàn dẻo)", "Kiểm toán dầm thép chữ I/H cấp 2 (giai đoạn đàn dẻo) theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhDamThepCap2.SteelBeamClass2DesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelBoxBeamDesignCommand), null, "Dầm Thép Hộp (Cấp 2)", "Kiểm toán dầm thép hộp (Box Beam) Cấp 2 theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhDamHopThep.SteelBoxBeamDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelChannelBeamDesignCommand), null, "Dầm Thép C (Hình)", "Kiểm toán dầm thép hình chữ C theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhDamThepC.SteelChannelBeamDesignCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("DesignKeoNenGroup", "Kéo - Nén", new btJFdCTtIdl5XmTgYDlJ[5]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelBoxTrussDesignCommand), null, "Kéo Nén Hộp", "Thiết kế cấu kiện thép hộp chịu kéo, nén đúng tâm theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhKeoNenThepHop.SteelBoxTrussDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelPipeTrussDesignCommand), null, "Kéo Nén Ống", "Thiết kế cấu kiện thép ống tròn chịu kéo, nén đúng tâm theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhKeoNenThepOng.SteelPipeTrussDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SingleAngleTrussDesignCommand), null, "Kéo Nén V Đơn", "Thiết kế cấu kiện thép V đơn chịu kéo, nén đúng tâm theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon.SingleAngleTrussDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(DoubleAngleTrussDesignCommand), null, "Kéo Nén Góc Kép", "Thiết kế cấu kiện thép góc kép (2L ghép chữ T) chịu kéo, nén đúng tâm theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhKeoNenThepGocKep.DoubleAngleTrussDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SteelITrussDesignCommand), null, "Kéo Nén Chữ I", "Thiết kế cấu kiện thép chữ I chịu kéo, nén đúng tâm theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.TinhKeoNenThepI.SteelITrussDesignCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("DesignLienKetGroup", "Liên Kết", new btJFdCTtIdl5XmTgYDlJ[5]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(PinnedBaseDesignCommand), null, "Chân Cột Khớp", "Kiểm toán bản đế, sườn, hàn, neo và then chân cột I/H theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.LienKetKhop.PinnedBaseDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(FixedBaseDesignCommand), null, "Chân Cột Ngàm", "Kiểm toán chân cột ngàm I/H theo TCVN 5575:2024 & TCVN 5574:2018", "typeof(Features.Modeling.AnalyticalModel.LienKetNgam.FixedBaseDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(BeamColumnMomentDesignCommand), null, "Moment Cột - Dầm", "Kiểm toán liên kết moment Cột - Dầm (Mặt bích) theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.LienKetMoment.BeamColumnMomentDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(BeamSplicePlateDesignCommand), null, "Bản Bích Dầm - Dầm", "Kiểm toán liên kết bản bích Dầm - Dầm (Nối kèo thép) theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.LienKetBanBich.BeamSplicePlateDesignCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(FinPlateDesignCommand), null, "Dầm Phụ - Dầm Chính", "Kiểm toán Fin Plate / Shear Tab: bu lông, bản mã và đường hàn theo TCVN 5575:2024", "typeof(Features.Modeling.AnalyticalModel.LienKetFinPlate.FinPlateDesignCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE("Tiện ích", new JracvWTtfhx8snxZ0xbx[1]
			{
				new pw1JXETt1QC5wvrCaPOW("TienIchToolsGroup", "Tiện Ích", new btJFdCTtIdl5XmTgYDlJ[6]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(StructuralLookupCommand), null, "Tra Cứu Kết Cấu", "Tra cứu bố trí thép dọc/sàn, cường độ vật liệu bê tông/thép và quy đổi tương đương sang tiêu chuẩn BS/Eurocode cho ETABS.", "typeof(Features.Management.Lookup.StructuralLookupCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(RobotQuickViewCommand), null, "Nội Lực Robot", "Hiển thị nhanh biểu đồ nội lực (My, Fz, Mxx) trên phần mềm Robot Structural Analysis đang chạy.", "typeof(Features.Modeling.AnalyticalModel.RobotQuickView.RobotQuickViewCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(MassSourceCommand), null, "Nguồn Khối Lượng", "Khai báo nhanh nguồn khối lượng tham gia dao động (Mass Source) vào ETABS đang chạy.", "typeof(Features.Modeling.AnalyticalModel.MassSource.MassSourceCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(PierNumberingCommand), null, "Đánh Số Pier", "Đánh số tên Pier cho Vách trong ETABS đang chạy. Hỗ trợ gom nhóm theo tọa độ, đồng bộ Pier xuyên tầng.", "typeof(Features.Modeling.AnalyticalModel.PierNumber.PierNumberCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ChuyenViKetCauCommand), null, "Kiểm Tra Chuyển Vị", "Đồng bộ ETABS để kiểm tra giới hạn Chuyển vị đỉnh ngang tuyệt đối và Lệch tầng. Xuất báo cáo chuyên nghiệp ra Excel.", "typeof(Features.Modeling.AnalyticalModel.ChuyenViKetCau.CheckDisplacementCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(DesignPropertyChangerCommand), null, "Đổi Thuộc Tính Thiết Kế", "Đổi nhanh vật liệu bê tông, cốt thép dọc/đai, kiểu thiết kế cột/dầm và lớp cover cho các cấu kiện được chọn.", "typeof(Features.Modeling.AnalyticalModel.DesignPropertyChanger.DesignPropertyChangerCommand)")
				})
			})
		};
	}

	internal static IReadOnlyList<t33WEHTtKVNZ7himCKQE> hZSn3kMvKkd()
	{
		return new t33WEHTtKVNZ7himCKQE[6]
		{
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_ThpDm, new JracvWTtfhx8snxZ0xbx[3]
			{
				new pw1JXETt1QC5wvrCaPOW("BeamMainGroup", "Thép Dầm", new btJFdCTtIdl5XmTgYDlJ[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(BeamDetailingCommand), null, "Thép Dầm V1", RibbonStrings.Ribbon_Tip_Vvbtrthpdmchitit, "typeof(Commands.BeamDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(BeamDetailingV2Command), null, "Thép Dầm V2", "Bố trí cốt thép dầm V2 (thử nghiệm hỗ trợ gối vách)", "typeof(Commands.V2.BeamDetailingCommandV2)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(DamMongDetailingCommand), null, "Dầm Móng", "Bố trí thép dầm móng chi tiết (Dọc/Đai/Giá) với giao diện trực quan", "typeof(Commands.DamMongDetailingCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("BeamSpecialGroup", "Dầm Đặc Thù", new btJFdCTtIdl5XmTgYDlJ[5]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SlopedBeamDetailingCommand), null, "Thép Xiên", RibbonStrings.Ribbon_Tip_Vvbtrthpdmxinsl, "typeof(Commands.SlopedBeamDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(PolylineBeam2DCommand), null, "Dầm Mái / Thang 2D", "Triển khai bản vẽ 2D thuần cho dầm mái, dầm xiên, dầm cầu thang gãy khúc bất kỳ (MCD, Tách thanh, MCN, Bảng thống kê, xuất Revit Sheet & AutoCAD)", "typeof(Commands.PolylineBeam2DDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SecondaryBeamDetailingCommand), null, "Dầm Phụ", RibbonStrings.Ribbon_Tip_Vthpdmphlanhtdm, "typeof(Commands.SecondaryBeamDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CurvedBeamDetailingCommand), null, "Dầm Cong", "Bố trí cốt thép cho dầm cong dạng cung tròn hoặc dầm thẳng đơn lẻ", "typeof(Commands.CurvedBeamDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SimpleDamMongCommand), null, "Dầm Móng Đơn Giản", "Bố trí thép chủ trên/dưới, thép đai, thép hông và đai móc hông đơn giản chống giao trừ", "typeof(Commands.SimpleDamMongCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("BeamStirrupGroup", "Đai Dầm", new btJFdCTtIdl5XmTgYDlJ[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(BeamStirrupCanvasCommand), null, "Bố Trí Đai", RibbonStrings.Ribbon_Tip_BtraidmmngtrnCanva, "typeof(Commands.BeamStirrupCanvasCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(BeamStirrupCommand), null, "Sửa Đai Dầm", RibbonStrings.Ribbon_Tip_Hiuchnhaidmchnmuc, "typeof(Commands.BeamStirrupCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_ThpCtVch, new JracvWTtfhx8snxZ0xbx[2]
			{
				new pw1JXETt1QC5wvrCaPOW("ColumnGroup", "Thép Cột", new btJFdCTtIdl5XmTgYDlJ[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(ColumnDetailingCommand), null, "Vẽ Thép Cột", RibbonStrings.Ribbon_Tip_Vvbtrthpctchitit, "typeof(Commands.ColumnDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CircularStirrupCommand), null, "Cột Tròn", RibbonStrings.Ribbon_Tip_Vvbtrthpcttrn, "typeof(Commands.CircularColumnDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ColumnWallStirrupCommand), null, "Đai Cột / Vách", RibbonStrings.Ribbon_Tip_BtrthpaiCtVch, "typeof(Commands.ColumnWallStirrupCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("WallGroup", "Thép Vách", new btJFdCTtIdl5XmTgYDlJ[4]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(WallDetailingCommand), null, "Vẽ Thép Vách", RibbonStrings.Ribbon_Tip_Vvbtrthpvchchiti, "typeof(Commands.WallDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ShearWallDetailingCommand), null, "Thép Vách Lõi", RibbonStrings.Ribbon_Tip_Btrthpchovchliphc, "typeof(Commands.ShearWallDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(BasementWallDetailingCommand), null, "Vách Hầm", RibbonStrings.Ribbon_Tip_Btrthpvchhmvchch, "typeof(Commands.BasementWallDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(WaterTankWallDetailingCommand), null, "Vách Bể Nước", "Bố trí thép vách bể nước, nách chân móng 3 đoạn và nách góc VG1-VG4", "typeof(Features.Rebar.Wall.WaterTankWallDetailing.WaterTankWallDetailingCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_ThpSnMng, new JracvWTtfhx8snxZ0xbx[4]
			{
				new pw1JXETt1QC5wvrCaPOW("FoundationGroup", "Thép Móng", new btJFdCTtIdl5XmTgYDlJ[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(CoreFoundationDetailingCommand), null, "Móng Cọc / Bè", "Bố trí thép móng đài cọc, móng bè và móng lõi thang giật cấp", "typeof(Commands.CoreFoundationDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(MongDonDetailCommand), null, "Móng Đơn", RibbonStrings.Ribbon_Tip_VvbtrthpmngnPa, "typeof(Commands.MongDonDetailCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(MongBangDetailCommand), null, "Móng Băng", RibbonStrings.Ribbon_Tip_VvbtrthpmngbngS, "typeof(Commands.MongBangDetailCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("PileGroup", "Thép Cọc", new btJFdCTtIdl5XmTgYDlJ[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SquarePileDetailingCommand), null, "Thép Cọc Vuông", "Thiết kế Canvas cốt thép cọc vuông đúc sẵn: đoạn thân P1, đoạn mũi P2, lưới đầu cọc, thép mũi tim, móc cẩu và bản mã", "typeof(Commands.SquarePileDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(BoredPileDetailingCommand), null, "Cọc Khoan Nhồi", "Thiết kế Canvas cốt thép cọc khoan nhồi: mặt đứng, mặt cắt, bóc shop 2D, thép chờ đài và chia đoạn lồng", "typeof(Commands.BoredPileDetailingCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("SlabRebarGroup", "Thép Sàn", new btJFdCTtIdl5XmTgYDlJ[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SlabDetailingCommand), null, "Vẽ Thép Sàn", RibbonStrings.Ribbon_Tip_BtrthpsntngLpd, "typeof(Commands.SlabDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(FloorRebarDrawCommand), null, "Thép Sàn Theo Mặt", "Bố trí cốt thép sàn theo từng mặt Top/Bottom, phương X/Y", "typeof(Features.Rebar.Slab.FloorRebar.FloorRebarCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("StairRampGroup", "Thang & Rampe", new btJFdCTtIdl5XmTgYDlJ[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(StairDetailingCommand), null, "Thép Cầu Thang", RibbonStrings.Ribbon_Tip_Btrthpcuthang, "typeof(Commands.StairDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(RampSlabDetailingCommand), null, "Thép Rampe", RibbonStrings.Ribbon_Tip_Btrthpsndcrampe, "typeof(Commands.RampSlabDetailingCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_BnVThp, new JracvWTtfhx8snxZ0xbx[4]
			{
				new pw1JXETt1QC5wvrCaPOW("McnBeamGroup", "Bản Vẽ Dầm", new btJFdCTtIdl5XmTgYDlJ[5]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(AutoDimRebarCommand), null, "MCN Dầm", RibbonStrings.Ribbon_Tip_Tngtobnvmtctnga, "typeof(Features.Annotation.Dimension.Beam.AutoDimTagRebarDam.AutoDimRebarCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(AutoMcnDamCommand), null, "Auto MCN Dầm", "Ghi chú mặt cắt ngang dầm bằng giao diện cấu hình trực quan", "typeof(Features.Annotation.Dimension.Beam.AutoMcnDam.AutoMcnDamCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(AutoDimRebarMcdCommand), null, "MCD Dầm", RibbonStrings.Ribbon_Tip_Tngtobnvmtctdc, "typeof(Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd.AutoDimRebarMcdCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(BeamPresentation2DCommand), "BeamPresentation2D", "Auto MCD Dầm", "Trình bày bản vẽ dầm 2D tự động: tag thép, vẽ nét ngắt, dim và tạo mặt cắt ngang", "typeof(Commands.BeamPresentation2DCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(MultiMcdDetailingCommand), null, "Multi MCD Dầm", "Tự động tạo và dim nhiều mặt cắt dọc", "typeof(Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd.MultiMcd.MultiMcdDetailingCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("ColumnDrawGroup", "Bản Vẽ Cột", new btJFdCTtIdl5XmTgYDlJ[2]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(AutoDimRebarMcnColumnCommand), null, "MCN Cột", RibbonStrings.Ribbon_Tip_Tngtobnvmtctnga_1, "typeof(Features.Rebar.Column.McnCot.AutoDimRebarMcnColumnCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(AutoDimRebarMcdColumnCommand), null, "MCD Cột", RibbonStrings.Ribbon_Tip_Tngtobnvmtctdc_1, "typeof(Features.Rebar.Column.McdCot.AutoDimRebarMcdColumnCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("FoundationDrawGroup", "Bản Vẽ Móng", new btJFdCTtIdl5XmTgYDlJ[5]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(McnMongCocCommand), null, "MCN Móng Cọc", RibbonStrings.Ribbon_Tip_Tngtobnvmtctnga_2, "typeof(Features.Rebar.Foundation.Detail.McnMongCoc.McnMongCocCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(MbCtMongCocCommand), null, "MBCT Móng Cọc", RibbonStrings.Ribbon_Tip_Tngghichmtbngchit, "typeof(Features.Rebar.Foundation.Detail.mbCtMongCoc.MbCtMongCocCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(McnMongDonCommand), null, "Bản Vẽ Móng Đơn", "Tạo tự động Bản vẽ Móng Đơn (Mặt bằng & Mặt cắt 1-1, 2-2, A-A) trên Revit Sheet / Drafting View / AutoCAD", "typeof(Features.Rebar.Foundation.Detail.McnMongDon.McnMongDonCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(AutoDimMongBangCommand), null, "MCN Móng Băng", "Tạo tự động bản vẽ Chi tiết MCN Móng Băng", "typeof(Features.Rebar.Foundation.Detail.McnMongBang.AutoDimMongBangCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(McdMongBangCommand), null, "MCD Móng Băng", "Tạo tự động bản vẽ Chi tiết MCD Móng Băng", "typeof(Features.Rebar.Foundation.Detail.McdMongBang.McdMongBangCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("SectionAnnotationGroup", "Ghi Chú Chi Tiết", new btJFdCTtIdl5XmTgYDlJ[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(AutoDimRebarWallCommand), null, "Ghi Chú Vách", "Tự động ghi chú (Dim/Tag/Bending Detail) Mặt cắt dọc và Mặt cắt ngang Vách cứng", "typeof(Features.Rebar.Wall.DimTagWall.AutoDimRebarWallCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SlabSectionDetailingCommand), null, "Ghi Chú MC Sàn", "Tự động ghi kích thước và tag thép trên mặt cắt sàn", "typeof(Commands.SlabSectionDetailingCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(StairSectionAnnotationCommand), null, "Ghi Chú MC Thang", "Tự động ghi kích thước, cao độ và tag thép cho mặt cắt cầu thang", "typeof(Features.Rebar.Slab.StairSectionAnnotation.StairSectionAnnotationCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_ChiTit, new JracvWTtfhx8snxZ0xbx[2]
			{
				new btJFdCTtIdl5XmTgYDlJ(typeof(Section2DStudioCommand), null, "Section 2D\nStudio", "Triển khai mặt cắt chi tiết 2D (Detail 2D) hàng loạt cho Dầm, Cột, Vách, Móng với Canvas xem trước trực quan", "typeof(Features.Detailing.Section2DStudio.Section2DStudioCommand)"),
				new kdw8KmTtgnkcO5rTW8HG(new JracvWTtfhx8snxZ0xbx[3]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SplitBeamViewCommand), null, RibbonStrings.Ribbon_Btn_ChiaViewDm, RibbonStrings.Ribbon_Tip_Chiaviewdmthnhnhiusect, "typeof(Commands.SplitBeamViewCommand)"),
					new pw1JXETt1QC5wvrCaPOW("ChainSectionGroup", "Tạo View MCD", new btJFdCTtIdl5XmTgYDlJ[3]
					{
						new btJFdCTtIdl5XmTgYDlJ(typeof(LongitudinalBeamSectionCommand), null, "Tạo view MCD Dầm", RibbonStrings.Ribbon_Tip_TomtctdcchuidmLon, "typeof(Features.Annotation.Dimension.Beam.Longitudinal.LongitudinalBeamSectionCommand)"),
						new btJFdCTtIdl5XmTgYDlJ(typeof(ColumnSectionDetailCommand), null, "Tạo view MCD Cột", RibbonStrings.Ribbon_Tip_Tomtctdchnglotct, "typeof(Features.Rebar.Column.SectionDetail.ColumnSectionDetailCommand)"),
						new btJFdCTtIdl5XmTgYDlJ(typeof(FoundationDetailCommand), null, "Tạo view MóngCọc, Đơn", RibbonStrings.Ribbon_Tip_Tomtctngangmng, "typeof(Commands.FoundationDetailCommand)")
					}),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CreatMcnDamCommand), null, "MCN Dầm Pick", "Tạo mặt cắt ngang dầm bằng cách pick điểm trên view mặt cắt dọc", "typeof(Features.Annotation.Dimension.Beam.CreatMcnDam.CreatMcnDamCommand)")
				})
			}),
			new t33WEHTtKVNZ7himCKQE(RibbonStrings.Ribbon_Panel_Tinch, new JracvWTtfhx8snxZ0xbx[2]
			{
				new pw1JXETt1QC5wvrCaPOW("RebarUtilityTools", "Hiển Thị & Chọn", new btJFdCTtIdl5XmTgYDlJ[7]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(SlabRebarVisibilityCommand), null, RibbonStrings.Ribbon_Btn_BtTtThpSn, RibbonStrings.Ribbon_Tip_BtTthinththpsn, "typeof(Commands.SlabRebarVisibilityCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(RebarViewUnobscuredCommand), null, RibbonStrings.Ribbon_Btn_Thp3D, RibbonStrings.Ribbon_Tip_Bttthinththpni3D, "typeof(Commands.RebarViewUnobscuredCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(SelectRebarByCategoryCommand), null, RibbonStrings.Ribbon_Btn_ChnThp, RibbonStrings.Ribbon_Tip_ChnthpthuccategoryHost, "typeof(Commands.SelectRebarByCategoryCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(IsolateRebarCommand), null, RibbonStrings.Ribbon_Btn_IsolateThp, RibbonStrings.Ribbon_Tip_nttcthpkhngthuccu, "typeof(Commands.IsolateRebarCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ShowFirstLastCommand), null, RibbonStrings.Ribbon_Btn_FirstLast, RibbonStrings.Ribbon_Tip_HinthucuichoaiD6, "typeof(Features.Rebar.Utility.ShowFirstLast.ShowFirstLastCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ConfigManagerCommand), null, RibbonStrings.Ribbon_Btn_ConfigThp, RibbonStrings.Ribbon_Tip_Qunltptrungfilecuhn, "typeof(Features.Rebar.Utility.Config.ConfigManagerCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(RebarTypeManagerCommand), null, "Type & Móc Thép", "Tạo nhanh và quản lý danh sách đường kính (RebarBarType) và móc uốn (RebarHookType) chuẩn BIM.", "typeof(Features.Rebar.Utility.RebarTypeManager.RebarTypeManagerCommand)")
				}),
				new pw1JXETt1QC5wvrCaPOW("NumberTools", "Đánh Số & Thống Kê", new btJFdCTtIdl5XmTgYDlJ[9]
				{
					new btJFdCTtIdl5XmTgYDlJ(typeof(TagMultiRebarCommand), null, RibbonStrings.Ribbon_Btn_TagMultiRebar, RibbonStrings.Ribbon_Tip_Tagnhiuthanhthpcnglc, "typeof(Commands.TagMultiRebarCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CountElementsByMarkCommand), null, RibbonStrings.Ribbon_Btn_mCuKin, RibbonStrings.Ribbon_Tip_mscukincngMarkvg, "typeof(Commands.CountElementsByMarkCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(AssignPartitionFromHostMarkCommand), null, RibbonStrings.Ribbon_Btn_GnPartition, RibbonStrings.Ribbon_Tip_GnPartitionchothptHost, "typeof(Commands.AssignPartitionFromHostMarkCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(ConvertToVaryingSetCommand), null, RibbonStrings.Ribbon_Btn_GpThpSn, RibbonStrings.Ribbon_Tip_Chuynccthanhthpsnri, "typeof(Features.Rebar.Utility.VaryingRebarSet.ConvertToVaryingSetCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(CurvedFloorVaryingRebarCommand), null, "Thép Sàn Biến Đổi", "Tạo Shape Driven Varying Rebar Set theo biên Arc hoặc Line xiên của Floor.", "typeof(Features.Rebar.Utility.VaryingRebarSet.CreateCurvedFloorVaryingRebarCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(QuickRebarScheduleCommand), null, "Bảng Thống Kê", "Tạo nhanh bảng thống kê cốt thép theo Format nâng cao, xử lý chiều dài nối thép 11.7m theo từng loại cấu kiện.", "typeof(Features.Detailing.QuickRebarSchedule.QuickRebarScheduleCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(RebarNumberCommand), null, "Số Hiệu Thép", "Quản lý và đánh số hiệu cốt thép tự động", "typeof(Features.Rebar.Utility.RebarNumber.RebarNumberCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(RebarImageCommand), null, "Ảnh Hình Dạng", "Tạo hình dạng ảnh thép cho Rebar từ SVG và gán vào tham số Image", "typeof(Features.Rebar.Utility.RebarImage.RebarImageCommand)"),
					new btJFdCTtIdl5XmTgYDlJ(typeof(RebarVolumeCommand), null, "Thể Tích Thép", "Tính tổng thể tích cốt thép và gán vào cấu kiện (Cột, Dầm, Sàn, Móng, Vách).", "typeof(Features.Rebar.Utility.RebarVolume.RebarVolumeCommand)")
				})
			})
		};
	}

	internal static IReadOnlyList<t33WEHTtKVNZ7himCKQE> qPKn3AugS0Z()
	{
		List<t33WEHTtKVNZ7himCKQE> list = new List<t33WEHTtKVNZ7himCKQE>();
		list.AddRange(KEXn3EUTXGn());
		list.AddRange(v9Tn34FUV8Q());
		list.AddRange(Xsdn3oh2W2u());
		list.AddRange(hZSn3kMvKkd());
		return list;
	}
}

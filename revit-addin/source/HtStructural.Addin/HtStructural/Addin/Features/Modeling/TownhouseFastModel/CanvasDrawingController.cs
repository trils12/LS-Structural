using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Tools;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Canvas.Rendering;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CanvasDrawingController
{
	private readonly DraftSession zhDlY0lEWgp;

	private readonly List<DraftPoint> vUJlY2jQEyt = new List<DraftPoint>();

	private readonly Dictionary<StructuralElementCategory, DraftSectionId> LXvlYfKSFK1 = new Dictionary<StructuralElementCategory, DraftSectionId>();

	private readonly List<DraftSegment> JPMlYIDAtgl = new List<DraftSegment>();

	private DraftEntityId? E7jlYyIyKZS;

	private DraftEntityId m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();

	private DraftSegment? ibilYWVVlwG;

	private DraftEntityId? CU8lY8o4UrA;

	private DraftPoint? hpClY51p9ox;

	private DraftSegment? gvJlYuCrvwr;

	[CompilerGenerated]
	private CanvasToolKind SP7lY1dsqRC;

	[CompilerGenerated]
	private DraftLevelId VaulY7Wdl5p;

	[CompilerGenerated]
	private CanvasPrimitive? DlAlYOSXN02;

	[CompilerGenerated]
	private IReadOnlyList<CanvasPrimitive>? LrilYq35x5v;

	[CompilerGenerated]
	private string TT0lYgdkYyG = "Sẵn sàng";

	[CompilerGenerated]
	private ElementAlignment ydQlYayCQL6;

	[CompilerGenerated]
	private ColumnPlacementAnchor l87lYKRL6hq;

	[CompilerGenerated]
	private double ciRlYE7AXMM;

	[CompilerGenerated]
	private DraftLevelId? qvylY4eccZ9;

	[CompilerGenerated]
	private DraftLevelId? eHUlYoSIY1b;

	[CompilerGenerated]
	private double TqclYk0yK0R;

	[CompilerGenerated]
	private double giLlYAS5gnx;

	[CompilerGenerated]
	private double fJ3lYFAOcc4;

	[CompilerGenerated]
	private double fjSlYYkxp2C;

	[CompilerGenerated]
	private BeamDrawMode uDTlYd9Lo7a;

	[CompilerGenerated]
	private double ErhlYpjLxiH = 1000.0;

	[CompilerGenerated]
	private bool aeWlYtr62Vv = true;

	internal static object l63FqOQfBNfuams6Bbsg;

	public CanvasToolKind ActiveTool
	{
		[CompilerGenerated]
		get
		{
			return SP7lY1dsqRC;
		}
		[CompilerGenerated]
		private set
		{
			SP7lY1dsqRC = value;
		}
	}

	public DraftLevelId ActiveLevelId
	{
		[CompilerGenerated]
		get
		{
			return VaulY7Wdl5p;
		}
		[CompilerGenerated]
		private set
		{
			VaulY7Wdl5p = value;
		}
	}

	public DraftPoint? CommandStart
	{
		get
		{
			if (vUJlY2jQEyt.Count == 0)
			{
				return null;
			}
			return vUJlY2jQEyt[vUJlY2jQEyt.Count - 1];
		}
	}

	public CanvasPrimitive? Preview
	{
		[CompilerGenerated]
		get
		{
			return DlAlYOSXN02;
		}
		[CompilerGenerated]
		private set
		{
			DlAlYOSXN02 = value;
		}
	}

	public IReadOnlyList<CanvasPrimitive>? PreviewPrimitives
	{
		[CompilerGenerated]
		get
		{
			return LrilYq35x5v;
		}
		[CompilerGenerated]
		private set
		{
			LrilYq35x5v = value;
		}
	}

	public DraftSegment? AlignReferenceEdge => ibilYWVVlwG;

	public DraftSegment? ExtendReferenceLine => gvJlYuCrvwr;

	public IReadOnlyList<DraftSegment> ManualMeasureSegments => JPMlYIDAtgl;

	public string Status
	{
		[CompilerGenerated]
		get
		{
			return TT0lYgdkYyG;
		}
		[CompilerGenerated]
		private set
		{
			TT0lYgdkYyG = value;
		}
	}

	public bool IsDrawing => vUJlY2jQEyt.Count > 0;

	public ElementAlignment DrawAlignment
	{
		[CompilerGenerated]
		get
		{
			return ydQlYayCQL6;
		}
		[CompilerGenerated]
		set
		{
			ydQlYayCQL6 = value;
		}
	}

	public ColumnPlacementAnchor ColumnAnchor
	{
		[CompilerGenerated]
		get
		{
			return l87lYKRL6hq;
		}
		[CompilerGenerated]
		set
		{
			l87lYKRL6hq = value;
		}
	}

	public double ColumnRotationDegrees
	{
		[CompilerGenerated]
		get
		{
			return ciRlYE7AXMM;
		}
		[CompilerGenerated]
		set
		{
			ciRlYE7AXMM = value;
		}
	}

	public DraftLevelId? ColumnBaseLevelId
	{
		[CompilerGenerated]
		get
		{
			return qvylY4eccZ9;
		}
		[CompilerGenerated]
		set
		{
			qvylY4eccZ9 = value;
		}
	}

	public DraftLevelId? ColumnTopLevelId
	{
		[CompilerGenerated]
		get
		{
			return eHUlYoSIY1b;
		}
		[CompilerGenerated]
		set
		{
			eHUlYoSIY1b = value;
		}
	}

	public double ColumnBaseOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return TqclYk0yK0R;
		}
		[CompilerGenerated]
		set
		{
			TqclYk0yK0R = value;
		}
	}

	public double ColumnTopOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return giLlYAS5gnx;
		}
		[CompilerGenerated]
		set
		{
			giLlYAS5gnx = value;
		}
	}

	public double DrawOffsetX
	{
		[CompilerGenerated]
		get
		{
			return fJ3lYFAOcc4;
		}
		[CompilerGenerated]
		set
		{
			fJ3lYFAOcc4 = value;
		}
	}

	public double DrawOffsetY
	{
		[CompilerGenerated]
		get
		{
			return fjSlYYkxp2C;
		}
		[CompilerGenerated]
		set
		{
			fjSlYYkxp2C = value;
		}
	}

	public BeamDrawMode DrawBeamMode
	{
		[CompilerGenerated]
		get
		{
			return uDTlYd9Lo7a;
		}
		[CompilerGenerated]
		set
		{
			uDTlYd9Lo7a = value;
		}
	}

	public double OffsetDistanceMm
	{
		[CompilerGenerated]
		get
		{
			return ErhlYpjLxiH;
		}
		[CompilerGenerated]
		set
		{
			ErhlYpjLxiH = value;
		}
	}

	public bool OffsetIsCopy
	{
		[CompilerGenerated]
		get
		{
			return aeWlYtr62Vv;
		}
		[CompilerGenerated]
		set
		{
			aeWlYtr62Vv = value;
		}
	}

	public CanvasDrawingController(DraftSession draftSession_1, DraftLevelId cg7MEClqRoP1PRRXRqF0_1)
	{
		zhDlY0lEWgp = draftSession_1 ?? throw new ArgumentNullException("session");
		ActiveLevelId = cg7MEClqRoP1PRRXRqF0_1;
	}

	public void n7slF4SgXo7()
	{
		JPMlYIDAtgl.Clear();
	}

	public void kT7lFohk2yT(StructuralElementCategory structuralElementCategory_0, DraftSectionId draftSectionId_0)
	{
		LXvlYfKSFK1[structuralElementCategory_0] = draftSectionId_0;
	}

	public DraftSectionId? JcrlFkRP6ry(StructuralElementCategory structuralElementCategory_0)
	{
		if (LXvlYfKSFK1.TryGetValue(structuralElementCategory_0, out var value))
		{
			return value;
		}
		return null;
	}

	public void agXlFAu2S1k()
	{
		DrawBeamMode = DrawBeamMode switch
		{
			BeamDrawMode.SweepColumns => BeamDrawMode.PickLines, 
			BeamDrawMode.TwoPoints => BeamDrawMode.Continuous, 
			BeamDrawMode.Continuous => BeamDrawMode.Arc, 
			BeamDrawMode.Arc => BeamDrawMode.SweepColumns, 
			_ => BeamDrawMode.TwoPoints, 
		};
		Status = MkklFYTPPZ3();
	}

	public void jMalFFqUoX7(BeamDrawMode beamDrawMode_1)
	{
		DrawBeamMode = beamDrawMode_1;
		t8KlYbJQGHZ();
		Status = MkklFYTPPZ3();
	}

	public string MkklFYTPPZ3()
	{
		return DrawBeamMode switch
		{
			BeamDrawMode.PickLines => "Pick đường thẳng: Click vào trục / ranh đất / mép tường để tạo dầm ngay.", 
			BeamDrawMode.Arc => "Dầm cung tròn: Click điểm đầu -> điểm cuối -> điểm uốn cong.", 
			BeamDrawMode.SweepColumns => "Quét lướt cột: Click P1 -> P2 quét qua các cột để tự động nối dầm.", 
			BeamDrawMode.Continuous => "Dầm liên tục: Click các đỉnh dầm (Esc hoặc Enter để kết thúc).", 
			BeamDrawMode.TwoPoints => "Dầm 2 điểm: Click điểm đầu -> điểm cuối.", 
			_ => "Chọn điểm đầu dầm.", 
		};
	}

	public void edIlFdY1tmc()
	{
		DrawAlignment = DrawAlignment switch
		{
			ElementAlignment.Center => ElementAlignment.LeftFace, 
			ElementAlignment.LeftFace => ElementAlignment.RightFace, 
			_ => ElementAlignment.Center, 
		};
	}

	public void U4LlFpsdCKV()
	{
		ColumnAnchor = ColumnAnchor switch
		{
			ColumnPlacementAnchor.BottomRight => ColumnPlacementAnchor.BottomLeft, 
			ColumnPlacementAnchor.TopRight => ColumnPlacementAnchor.BottomRight, 
			ColumnPlacementAnchor.BottomLeft => ColumnPlacementAnchor.MiddleLeft, 
			ColumnPlacementAnchor.TopCenter => ColumnPlacementAnchor.BottomCenter, 
			ColumnPlacementAnchor.MiddleRight => ColumnPlacementAnchor.TopCenter, 
			ColumnPlacementAnchor.Center => ColumnPlacementAnchor.TopLeft, 
			ColumnPlacementAnchor.TopLeft => ColumnPlacementAnchor.TopRight, 
			ColumnPlacementAnchor.MiddleLeft => ColumnPlacementAnchor.MiddleRight, 
			_ => ColumnPlacementAnchor.Center, 
		};
	}

	public void LCulFt2YAU4()
	{
		ColumnRotationDegrees = (ColumnRotationDegrees + 90.0) % 180.0;
	}

	public DraftPoint tqMlFzw4458(DraftPoint draftPoint_0, SectionProfile? sectionProfile_0)
	{
		double num = ((sectionProfile_0 != null && !(sectionProfile_0.WidthMm <= 0.0)) ? sectionProfile_0.WidthMm : 200.0);
		double num2 = ((sectionProfile_0 == null || sectionProfile_0.DepthMm <= 0.0) ? num : sectionProfile_0.DepthMm);
		if (!(Math.Abs(ColumnRotationDegrees - 90.0) >= 1.0))
		{
			double num3 = num;
			num = num2;
			num2 = num3;
		}
		double num4 = num * 0.5;
		double num5 = num2 * 0.5;
		double num6;
		switch (ColumnAnchor)
		{
		case ColumnPlacementAnchor.TopRight:
		case ColumnPlacementAnchor.MiddleRight:
		case ColumnPlacementAnchor.BottomRight:
			num6 = 0.0 - num4;
			break;
		case ColumnPlacementAnchor.TopLeft:
		case ColumnPlacementAnchor.MiddleLeft:
		case ColumnPlacementAnchor.BottomLeft:
			num6 = num4;
			break;
		default:
			num6 = 0.0;
			break;
		}
		double num7 = num6;
		switch (ColumnAnchor)
		{
		case ColumnPlacementAnchor.TopLeft:
		case ColumnPlacementAnchor.TopCenter:
		case ColumnPlacementAnchor.TopRight:
			num6 = 0.0 - num5;
			break;
		case ColumnPlacementAnchor.BottomLeft:
		case ColumnPlacementAnchor.BottomCenter:
		case ColumnPlacementAnchor.BottomRight:
			num6 = num5;
			break;
		default:
			num6 = 0.0;
			break;
		}
		double num8 = num6;
		return new DraftPoint(draftPoint_0.X + num7 + DrawOffsetX, draftPoint_0.Y + num8 + DrawOffsetY);
	}

	public void WAOlYVTBTTa(DraftLevelId cg7MEClqRoP1PRRXRqF0_1)
	{
		ActiveLevelId = cg7MEClqRoP1PRRXRqF0_1;
		Cancel();
	}

	public void KAMlYn7mChQ(CanvasToolKind canvasToolKind_1)
	{
		Cancel();
		ActiveTool = canvasToolKind_1;
		Status = LdMlYBQRVXk(canvasToolKind_1);
	}

	public bool E8hlYsEicZK(DraftPoint draftPoint_0)
	{
		switch (ActiveTool)
		{
		case CanvasToolKind.Slab:
		case CanvasToolKind.Opening:
		case CanvasToolKind.Boundary:
			return sivlYlZEahS(draftPoint_0);
		default:
			return false;
		case CanvasToolKind.Column:
			return x0IlYLyvUuL(draftPoint_0, StructuralElementCategory.Column);
		case CanvasToolKind.Foundation:
			return x0IlYLyvUuL(draftPoint_0, StructuralElementCategory.Foundation);
		case CanvasToolKind.Beam:
		case CanvasToolKind.Wall:
		case CanvasToolKind.Grid:
			return KollYCp5fEq(draftPoint_0);
		case CanvasToolKind.Move:
			return F5flYMpdZq6(draftPoint_0);
		case CanvasToolKind.Copy:
			return joxlY991v9g(draftPoint_0);
		case CanvasToolKind.Align:
			return PDAlYx9cZBh(draftPoint_0);
		case CanvasToolKind.Offset:
			return gP2lYmvjRiJ(draftPoint_0);
		case CanvasToolKind.TrimExtend:
			return RHwlYjOfLdN(draftPoint_0);
		case CanvasToolKind.Extend:
			return pVmlYN7RKhs(draftPoint_0);
		case CanvasToolKind.Measure:
			return lWGlYDWxDGq(draftPoint_0);
		}
	}

	public void nr8lYH1INfl(DraftPoint draftPoint_0)
	{
		MIllYRGrL8D(draftPoint_0);
	}

	public bool krllYUhGqPR()
	{
		if (ActiveTool == CanvasToolKind.Slab || ActiveTool == CanvasToolKind.Opening || ActiveTool == CanvasToolKind.Boundary)
		{
			if (vUJlY2jQEyt.Count == 2 && (ActiveTool == CanvasToolKind.Opening || ActiveTool == CanvasToolKind.Slab))
			{
				DraftPoint draftPoint2 = vUJlY2jQEyt[0];
				DraftPoint draftPoint3 = vUJlY2jQEyt[1];
				DraftPoint draftPoint4 = new DraftPoint(draftPoint3.X, draftPoint2.Y);
				DraftPoint draftPoint5 = new DraftPoint(draftPoint2.X, draftPoint3.Y);
				vUJlY2jQEyt.Clear();
				vUJlY2jQEyt.AddRange(new DraftPoint[4] { draftPoint2, draftPoint4, draftPoint3, draftPoint5 });
			}
			if (vUJlY2jQEyt.Count >= 3)
			{
				DraftPolygon VTeJ8hSm3aC = new DraftPolygon(vUJlY2jQEyt);
				if (!(VTeJ8hSm3aC.AreaSquareMm > 0.01) || VTeJ8hSm3aC.CoWlaUhVXPP())
				{
					Status = "Đường bao không hợp lệ hoặc tự cắt.";
					return false;
				}
				if (ActiveTool == CanvasToolKind.Boundary)
				{
					DraftEntityId w2HOiolqcYGhlF7kiwDO_ = zhDlY0lEWgp.Document.SiteBoundary?.Id ?? DraftEntityId.tUjlq3yy5Z6();
					zhDlY0lEWgp.jsllAo6DhwW(new EditSiteBoundaryCommand(new DraftBoundary(w2HOiolqcYGhlF7kiwDO_, BoundaryKind.Site, VTeJ8hSm3aC)));
					t8KlYbJQGHZ();
					Status = "Đã cập nhật ranh đất.";
					return true;
				}
				StructuralElement yt13eglalaLmuXREb6Na_;
				if (ActiveTool != CanvasToolKind.Slab)
				{
					DraftPoint HmiJ8wnPEbg = new DraftPoint(VTeJ8hSm3aC.Vertices.Average((DraftPoint v) => v.X), VTeJ8hSm3aC.Vertices.Average((DraftPoint v) => v.Y));
					DraftEntityId draftEntityId_2 = zhDlY0lEWgp.Document.Elements.OfType<SlabElement>().FirstOrDefault((SlabElement slab) => slab.LevelId == ActiveLevelId && (slab.Boundary.Contains(HmiJ8wnPEbg) || VTeJ8hSm3aC.Vertices.Any((DraftPoint v) => slab.Boundary.Contains(v))))?.Id ?? DraftEntityId.JrTlqZKFeFQ;
					DraftLevelId cg7MEClqRoP1PRRXRqF0_ = ColumnBaseLevelId ?? ActiveLevelId;
					DraftLevelId? columnTopLevelId = ColumnTopLevelId;
					yt13eglalaLmuXREb6Na_ = new SlabOpeningElement(DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_, draftEntityId_2, VTeJ8hSm3aC, ColumnBaseOffsetMm, columnTopLevelId, ColumnTopOffsetMm);
				}
				else
				{
					DraftSectionId qycvoDlqBv7EOOJOOu3k_ = th9lYJoHNZo(StructuralElementCategory.Slab);
					yt13eglalaLmuXREb6Na_ = new SlabElement(DraftEntityId.tUjlq3yy5Z6(), ActiveLevelId, qycvoDlqBv7EOOJOOu3k_, VTeJ8hSm3aC);
				}
				zhDlY0lEWgp.jsllAo6DhwW(new AddElementCommand(yt13eglalaLmuXREb6Na_, (ActiveTool != CanvasToolKind.Slab) ? "Vẽ lỗ mở" : "Vẽ sàn"));
				t8KlYbJQGHZ();
				Status = ((ActiveTool != CanvasToolKind.Slab) ? "Đã tạo lỗ mở." : "Đã tạo sàn.");
				return true;
			}
			Status = "Cần ít nhất 3 điểm để khép vùng (hoặc click 2 góc đối diện).";
			return false;
		}
		Cancel();
		return false;
	}

	public void Cancel()
	{
		t8KlYbJQGHZ();
		Status = LdMlYBQRVXk(ActiveTool);
	}

	private bool x0IlYLyvUuL(DraftPoint draftPoint_0, StructuralElementCategory structuralElementCategory_0)
	{
		DraftSectionId qycvoDlqBv7EOOJOOu3k_ = th9lYJoHNZo(structuralElementCategory_0);
		zhDlY0lEWgp.Document.CKklgLXWDhO(qycvoDlqBv7EOOJOOu3k_, out var pRHT0GlqVLOP9ZMEH8dQ_);
		DraftPoint draftPoint_1 = ((structuralElementCategory_0 != StructuralElementCategory.Column) ? draftPoint_0 : tqMlFzw4458(draftPoint_0, pRHT0GlqVLOP9ZMEH8dQ_));
		DraftLevelId cg7MEClqRoP1PRRXRqF0_ = ColumnBaseLevelId ?? ActiveLevelId;
		StructuralElement yt13eglalaLmuXREb6Na_ = ((structuralElementCategory_0 == StructuralElementCategory.Column) ? ((StructuralElement)new ColumnElement(DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_, qycvoDlqBv7EOOJOOu3k_, draftPoint_1, ColumnRotationDegrees, ElementAlignment.Center, ColumnBaseOffsetMm, ColumnTopLevelId, ColumnTopOffsetMm)) : ((StructuralElement)new FoundationElement(DraftEntityId.tUjlq3yy5Z6(), ActiveLevelId, qycvoDlqBv7EOOJOOu3k_, draftPoint_1, ColumnRotationDegrees)));
		zhDlY0lEWgp.jsllAo6DhwW(new AddElementCommand(yt13eglalaLmuXREb6Na_, (structuralElementCategory_0 == StructuralElementCategory.Column) ? "Đặt cột" : "Đặt móng"));
		Status = ((structuralElementCategory_0 != StructuralElementCategory.Column) ? "Đã đặt móng." : "Đã đặt cột.");
		return true;
	}

	private bool KollYCp5fEq(DraftPoint draftPoint_0)
	{
		if (ActiveTool != CanvasToolKind.Beam)
		{
			if (vUJlY2jQEyt.Count == 0)
			{
				vUJlY2jQEyt.Add(draftPoint_0);
				m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
				Status = "Chọn điểm cuối.";
				return false;
			}
			DraftPoint draftPoint_1 = vUJlY2jQEyt[0];
			DraftSegment noge7elgqlsPUyYRUQcm_ = new DraftSegment(draftPoint_1, draftPoint_0);
			if (!(noge7elgqlsPUyYRUQcm_.Length > 0.1))
			{
				Status = "Cấu kiện phải có chiều dài lớn hơn 0.";
				return false;
			}
			if (ActiveTool != CanvasToolKind.Grid)
			{
				StructuralElement yt13eglalaLmuXREb6Na_ = new WallElement(DraftEntityId.tUjlq3yy5Z6(), ActiveLevelId, th9lYJoHNZo(StructuralElementCategory.Wall), noge7elgqlsPUyYRUQcm_, 3600.0, DrawAlignment);
				zhDlY0lEWgp.jsllAo6DhwW(new AddElementCommand(yt13eglalaLmuXREb6Na_, "Vẽ vách"));
				t8KlYbJQGHZ();
				Status = "Đã tạo vách. Chọn điểm đầu tiếp theo.";
				return true;
			}
			DraftVector2 direction = noge7elgqlsPUyYRUQcm_.Direction;
			GridAxis gridAxis = ((Math.Abs(direction.Y) < Math.Abs(direction.X)) ? GridAxis.Y : GridAxis.X);
			double double_ = ((gridAxis == GridAxis.X) ? ((draftPoint_1.X + draftPoint_0.X) * 0.5) : ((draftPoint_1.Y + draftPoint_0.Y) * 0.5));
			string text = G9RlYvsWQou(gridAxis);
			zhDlY0lEWgp.jsllAo6DhwW(new AddGridCommand(new DraftGrid(DraftEntityId.tUjlq3yy5Z6(), text, gridAxis, double_)));
			t8KlYbJQGHZ();
			Status = "Đã tạo trục " + text + ".";
			return true;
		}
		return o6NlYiFxMTU(draftPoint_0);
	}

	private bool o6NlYiFxMTU(DraftPoint draftPoint_0)
	{
		DraftSectionId qycvoDlqBv7EOOJOOu3k_ = th9lYJoHNZo(StructuralElementCategory.Beam);
		if (DrawBeamMode != BeamDrawMode.TwoPoints)
		{
			if (DrawBeamMode != BeamDrawMode.Continuous)
			{
				if (DrawBeamMode != BeamDrawMode.Arc)
				{
					if (DrawBeamMode != BeamDrawMode.SweepColumns)
					{
						if (DrawBeamMode != BeamDrawMode.PickLines)
						{
							return false;
						}
						DraftSegment? draftSegment = FlllYT4QfGm(draftPoint_0);
						if (!draftSegment.HasValue || !(draftSegment.Value.Length > 0.1))
						{
							Status = "Pick đường: Không tìm thấy đường thẳng (trục / ranh đất / mép tường) gần vị trí click.";
							return false;
						}
						BeamElement yt13eglalaLmuXREb6Na_ = new BeamElement(DraftEntityId.tUjlq3yy5Z6(), ActiveLevelId, qycvoDlqBv7EOOJOOu3k_, draftSegment.Value, DrawAlignment);
						zhDlY0lEWgp.jsllAo6DhwW(new AddElementCommand(yt13eglalaLmuXREb6Na_, "Pick đường tạo dầm"));
						t8KlYbJQGHZ();
						Status = $"Đã tạo dầm từ đường pick (L = {draftSegment.Value.Length:N0} mm). Tiếp tục click chọn đường khác...";
						return true;
					}
					if (vUJlY2jQEyt.Count != 0)
					{
						DraftPoint draftPoint2 = vUJlY2jQEyt[0];
						DraftPoint draftPoint3 = draftPoint_0;
						DraftSegment noge7elgqlsPUyYRUQcm_ = new DraftSegment(draftPoint2, draftPoint3);
						if (noge7elgqlsPUyYRUQcm_.Length > 0.1)
						{
							List<DraftPoint> list = BYTlYeAwriJ(draftPoint2, draftPoint3);
							if (list.Count >= 2)
							{
								List<IDraftCommand> list2 = new List<IDraftCommand>();
								for (int i = 0; i < list.Count - 1; i++)
								{
									DraftSegment draftSegment_2 = new DraftSegment(list[i], list[i + 1]);
									if (draftSegment_2.Length > 0.1)
									{
										BeamElement structuralElement_2 = new BeamElement(DraftEntityId.tUjlq3yy5Z6(), ActiveLevelId, qycvoDlqBv7EOOJOOu3k_, draftSegment_2, DrawAlignment);
										list2.Add(new AddElementCommand(structuralElement_2, "Nối dầm qua cột"));
									}
								}
								if (list2.Count > 0)
								{
									zhDlY0lEWgp.jsllAo6DhwW(new CompositeDraftCommand($"Quét tạo {list2.Count} dầm", list2));
									t8KlYbJQGHZ();
									Status = $"Đã quét lướt và tạo {list2.Count} dầm nối qua các cột.";
									return true;
								}
							}
							BeamElement structuralElement_3 = new BeamElement(DraftEntityId.tUjlq3yy5Z6(), ActiveLevelId, qycvoDlqBv7EOOJOOu3k_, noge7elgqlsPUyYRUQcm_, DrawAlignment);
							zhDlY0lEWgp.jsllAo6DhwW(new AddElementCommand(structuralElement_3, "Vẽ dầm"));
							t8KlYbJQGHZ();
							Status = "Đã tạo dầm. Chọn điểm đầu tiếp theo.";
							return true;
						}
						Status = "Đường quét quá ngắn.";
						return false;
					}
					vUJlY2jQEyt.Add(draftPoint_0);
					m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
					Status = "Quét lướt cột: Rê chuột quét qua các cột và click điểm kết thúc.";
					return false;
				}
				if (vUJlY2jQEyt.Count == 0)
				{
					vUJlY2jQEyt.Add(draftPoint_0);
					m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
					Status = "Dầm cung tròn: Chọn điểm cuối dầm.";
					return false;
				}
				if (vUJlY2jQEyt.Count == 1)
				{
					if (!draftPoint_0.hGHlgybdGhL(vUJlY2jQEyt[0]))
					{
						vUJlY2jQEyt.Add(draftPoint_0);
						m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
						Status = "Dầm cung tròn: Di chuyển chuột chọn độ uốn cong và click để tạo.";
						return false;
					}
					return false;
				}
				DraftPoint draftPoint_1 = vUJlY2jQEyt[0];
				DraftPoint draftPoint_2 = vUJlY2jQEyt[1];
				DraftPoint draftPoint_3 = draftPoint_0;
				BeamElement structuralElement_4 = new BeamElement(draftArc_0: new DraftArc(draftPoint_1, draftPoint_3, draftPoint_2), draftEntityId_1: DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_1: ActiveLevelId, draftSectionId_0: qycvoDlqBv7EOOJOOu3k_, elementAlignment_1: DrawAlignment);
				zhDlY0lEWgp.jsllAo6DhwW(new AddElementCommand(structuralElement_4, "Vẽ dầm cung tròn"));
				t8KlYbJQGHZ();
				Status = "Đã tạo 1 dầm cung tròn liên tục. Chọn điểm đầu tiếp theo.";
				return true;
			}
			if (vUJlY2jQEyt.Count == 0)
			{
				vUJlY2jQEyt.Add(draftPoint_0);
				m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
				Status = "Dầm liên tục: Chọn điểm tiếp theo (Esc/Enter để dừng).";
				return false;
			}
			DraftPoint draftPoint_4 = vUJlY2jQEyt[vUJlY2jQEyt.Count - 1];
			DraftSegment draftSegment_3 = new DraftSegment(draftPoint_4, draftPoint_0);
			if (draftSegment_3.Length > 0.1)
			{
				BeamElement structuralElement_5 = new BeamElement(DraftEntityId.tUjlq3yy5Z6(), ActiveLevelId, qycvoDlqBv7EOOJOOu3k_, draftSegment_3, DrawAlignment);
				zhDlY0lEWgp.jsllAo6DhwW(new AddElementCommand(structuralElement_5, "Vẽ dầm liên tục"));
				vUJlY2jQEyt.Clear();
				vUJlY2jQEyt.Add(draftPoint_0);
				m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
				Status = "Đã tạo dầm. Tiếp tục click điểm tiếp theo hoặc nhấn Esc để hoàn tất.";
				return true;
			}
			return false;
		}
		if (vUJlY2jQEyt.Count == 0)
		{
			vUJlY2jQEyt.Add(draftPoint_0);
			m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
			Status = "Dầm 2 điểm: Chọn điểm cuối.";
			return false;
		}
		DraftPoint draftPoint_5 = vUJlY2jQEyt[0];
		DraftSegment draftSegment_4 = new DraftSegment(draftPoint_5, draftPoint_0);
		if (!(draftSegment_4.Length <= 0.1))
		{
			BeamElement structuralElement_6 = new BeamElement(DraftEntityId.tUjlq3yy5Z6(), ActiveLevelId, qycvoDlqBv7EOOJOOu3k_, draftSegment_4, DrawAlignment);
			zhDlY0lEWgp.jsllAo6DhwW(new AddElementCommand(structuralElement_6, "Vẽ dầm 2 điểm"));
			t8KlYbJQGHZ();
			Status = "Đã tạo dầm. Chọn điểm đầu tiếp theo.";
			return true;
		}
		Status = "Dầm phải có chiều dài lớn hơn 0.";
		return false;
	}

	private List<DraftPoint> BYTlYeAwriJ(DraftPoint draftPoint_0, DraftPoint draftPoint_1)
	{
		List<(double, DraftPoint)> list = new List<(double, DraftPoint)>();
		DraftVector2 draftVector2 = draftPoint_1 - draftPoint_0;
		double length = draftVector2.Length;
		if (length > 1.0)
		{
			DraftVector2 draftVector22 = draftVector2 / length;
			foreach (ColumnElement item in (from columnElement_0 in zhDlY0lEWgp.Document.Elements.OfType<ColumnElement>()
				where columnElement_0.LevelId == ActiveLevelId
				select columnElement_0).ToList())
			{
				DraftPoint location = item.Location;
				DraftVector2 draftVector23 = location - draftPoint_0;
				double num = draftVector23.X * draftVector22.X + draftVector23.Y * draftVector22.Y;
				if (num >= -250.0 && num <= length + 250.0)
				{
					DraftPoint draftPoint2 = new DraftPoint(draftPoint_0.X + num * draftVector22.X, draftPoint_0.Y + num * draftVector22.Y);
					if (Math.Sqrt((location.X - draftPoint2.X) * (location.X - draftPoint2.X) + (location.Y - draftPoint2.Y) * (location.Y - draftPoint2.Y)) <= 400.0)
					{
						list.Add((num, location));
					}
				}
			}
			if (list.Count != 0)
			{
				list.Sort(((double T, DraftPoint Pt) a, (double T, DraftPoint Pt) b) => a.T.CompareTo(b.T));
				List<DraftPoint> list2 = new List<DraftPoint>();
				if (!(list[0].Item1 <= 300.0))
				{
					list2.Add(draftPoint_0);
				}
				foreach (var item2 in list)
				{
					if (list2.Count == 0 || !list2[list2.Count - 1].hGHlgybdGhL(item2.Item2, 50.0))
					{
						list2.Add(item2.Item2);
					}
				}
				if (!(length - list[list.Count - 1].Item1 <= 300.0) && (list2.Count == 0 || !list2[list2.Count - 1].hGHlgybdGhL(draftPoint_1, 50.0)))
				{
					list2.Add(draftPoint_1);
				}
				return list2;
			}
			return new List<DraftPoint> { draftPoint_0, draftPoint_1 };
		}
		return new List<DraftPoint> { draftPoint_0, draftPoint_1 };
	}

	private bool sivlYlZEahS(DraftPoint draftPoint_0)
	{
		if (vUJlY2jQEyt.Count == 0)
		{
			vUJlY2jQEyt.Add(draftPoint_0);
			m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
			if (ActiveTool != CanvasToolKind.Opening)
			{
				if (ActiveTool != CanvasToolKind.Slab)
				{
					Status = "Ranh đất: Click các đỉnh tiếp theo.";
				}
				else
				{
					Status = "Sàn: Click góc đối diện (chữ nhật) hoặc click thêm các đỉnh đa giác.";
				}
			}
			else
			{
				Status = "Lỗ mở: Click góc đối diện (hình chữ nhật) hoặc click thêm các đỉnh đa giác.";
			}
			return false;
		}
		if (vUJlY2jQEyt.Count == 1 && (ActiveTool == CanvasToolKind.Opening || ActiveTool == CanvasToolKind.Slab))
		{
			DraftPoint aUiJ8XerPhD = vUJlY2jQEyt[0];
			double num = Math.Abs(draftPoint_0.X - aUiJ8XerPhD.X);
			double num2 = Math.Abs(draftPoint_0.Y - aUiJ8XerPhD.Y);
			if (num >= 50.0 && num2 >= 50.0)
			{
				DraftPoint draftPoint2 = new DraftPoint(draftPoint_0.X, aUiJ8XerPhD.Y);
				DraftPoint sxUJ809CUH9 = draftPoint_0;
				DraftPoint draftPoint3 = new DraftPoint(aUiJ8XerPhD.X, draftPoint_0.Y);
				DraftPolygon f6nL0hlane3tVpcOMv3j_ = new DraftPolygon(new DraftPoint[4] { aUiJ8XerPhD, draftPoint2, sxUJ809CUH9, draftPoint3 });
				if (ActiveTool == CanvasToolKind.Opening)
				{
					DraftPoint Ek4J82ZMCRs = new DraftPoint((aUiJ8XerPhD.X + sxUJ809CUH9.X) * 0.5, (aUiJ8XerPhD.Y + sxUJ809CUH9.Y) * 0.5);
					SlabElement slabElement = zhDlY0lEWgp.Document.Elements.OfType<SlabElement>().FirstOrDefault((SlabElement slab) =>
					{
						if (!(slab.LevelId == ActiveLevelId))
						{
							return false;
						}
						return slab.Boundary.Contains(Ek4J82ZMCRs) || slab.Boundary.Contains(aUiJ8XerPhD) || slab.Boundary.Contains(sxUJ809CUH9);
					});
					DraftEntityId w2HOiolqcYGhlF7kiwDO_ = slabElement?.Id ?? DraftEntityId.JrTlqZKFeFQ;
					DraftLevelId cg7MEClqRoP1PRRXRqF0_ = ColumnBaseLevelId ?? ActiveLevelId;
					DraftLevelId? columnTopLevelId = ColumnTopLevelId;
					SlabOpeningElement yt13eglalaLmuXREb6Na_ = new SlabOpeningElement(DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_, w2HOiolqcYGhlF7kiwDO_, f6nL0hlane3tVpcOMv3j_, ColumnBaseOffsetMm, columnTopLevelId, ColumnTopOffsetMm);
					zhDlY0lEWgp.jsllAo6DhwW(new AddElementCommand(yt13eglalaLmuXREb6Na_, "Vẽ lỗ mở"));
					t8KlYbJQGHZ();
					Status = ((slabElement != null) ? $"Đã tạo lỗ mở chữ nhật ({num:0} × {num2:0} mm)." : $"Đã tạo lỗ mở ({num:0} × {num2:0} mm).");
					return true;
				}
				DraftSectionId qycvoDlqBv7EOOJOOu3k_ = th9lYJoHNZo(StructuralElementCategory.Slab);
				SlabElement structuralElement_2 = new SlabElement(DraftEntityId.tUjlq3yy5Z6(), ActiveLevelId, qycvoDlqBv7EOOJOOu3k_, f6nL0hlane3tVpcOMv3j_);
				zhDlY0lEWgp.jsllAo6DhwW(new AddElementCommand(structuralElement_2, "Vẽ sàn"));
				t8KlYbJQGHZ();
				Status = $"Đã tạo sàn chữ nhật ({num:0} × {num2:0} mm).";
				return true;
			}
		}
		if (vUJlY2jQEyt.Count < 2 || !draftPoint_0.hGHlgybdGhL(vUJlY2jQEyt[0], 200.0))
		{
			if (vUJlY2jQEyt.Count <= 0 || !vUJlY2jQEyt[vUJlY2jQEyt.Count - 1].hGHlgybdGhL(draftPoint_0))
			{
				vUJlY2jQEyt.Add(draftPoint_0);
				Status = ((vUJlY2jQEyt.Count >= 3) ? $"Đã chọn {vUJlY2jQEyt.Count} điểm. Click điểm đầu hoặc nhấn Enter để hoàn tất." : "Chọn điểm tiếp theo.");
				return false;
			}
			return false;
		}
		return krllYUhGqPR();
	}

	private bool F5flYMpdZq6(DraftPoint draftPoint_0)
	{
		if (vUJlY2jQEyt.Count != 0)
		{
			List<DraftEntityId> list = zhDlY0lEWgp.Selection.SelectedIds.Where((DraftEntityId draftEntityId_1) => zhDlY0lEWgp.Document.boXlgCnG9Rl(draftEntityId_1, out var _) || zhDlY0lEWgp.Document.imglgUvROSb(draftEntityId_1, out var _)).ToList();
			if (list.Count != 0)
			{
				DraftPoint draftPoint2 = vUJlY2jQEyt[0];
				DraftVector2 gn3RsClg81XuXEWYix6y_ = new DraftVector2(draftPoint_0.X - draftPoint2.X, draftPoint_0.Y - draftPoint2.Y);
				if (gn3RsClg81XuXEWYix6y_.Length > 0.1)
				{
					zhDlY0lEWgp.jsllAo6DhwW(ElementEditOperations.DjuldNdRs8M(zhDlY0lEWgp.Document, list, gn3RsClg81XuXEWYix6y_));
					t8KlYbJQGHZ();
					Status = $"Đã di chuyển {list.Count} đối tượng ({gn3RsClg81XuXEWYix6y_.X:N0} × {gn3RsClg81XuXEWYix6y_.Y:N0} mm). Click điểm gốc để di chuyển tiếp (hoặc Esc để kết thúc).";
					return true;
				}
				t8KlYbJQGHZ();
				Status = "Khoảng cách di chuyển quá nhỏ. Click chọn lại điểm gốc...";
				return false;
			}
			t8KlYbJQGHZ();
			Status = "Không có cấu kiện nào được chọn để di chuyển. Click chọn cấu kiện...";
			return false;
		}
		if (zhDlY0lEWgp.Selection.SelectedIds.Count <= 0)
		{
			StructuralElement structuralElement2 = UL8lY32wIsv(draftPoint_0);
			DraftGrid draftGrid = XXOlYZVcCP4(draftPoint_0);
			if (structuralElement2 == null)
			{
				if (draftGrid != null)
				{
					zhDlY0lEWgp.Selection.Uk2ldbR52nO(draftGrid.Id);
					vUJlY2jQEyt.Add(draftPoint_0);
					m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
					Status = "Di chuyển (MV): Đã chọn trục. Click điểm đích đến...";
					return false;
				}
				Status = "Di chuyển (MV): Click chọn cấu kiện cần di chuyển (hoặc quét chọn trước).";
				return false;
			}
			zhDlY0lEWgp.Selection.Uk2ldbR52nO(structuralElement2.Id);
			vUJlY2jQEyt.Add(draftPoint_0);
			m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
			Status = "Di chuyển (MV): Đã chọn cấu kiện. Click điểm đích đến...";
			return false;
		}
		vUJlY2jQEyt.Add(draftPoint_0);
		m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
		Status = "Di chuyển (MV): Đã chọn điểm gốc. Click điểm đích đến...";
		return false;
	}

	private bool joxlY991v9g(DraftPoint draftPoint_0)
	{
		if (vUJlY2jQEyt.Count == 0)
		{
			if (zhDlY0lEWgp.Selection.SelectedIds.Count <= 0)
			{
				StructuralElement structuralElement2 = UL8lY32wIsv(draftPoint_0);
				DraftGrid draftGrid = XXOlYZVcCP4(draftPoint_0);
				if (structuralElement2 != null)
				{
					zhDlY0lEWgp.Selection.Uk2ldbR52nO(structuralElement2.Id);
					vUJlY2jQEyt.Add(draftPoint_0);
					m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
					Status = "Sao chép (CO): Đã chọn cấu kiện. Click điểm đặt bản sao...";
					return false;
				}
				if (draftGrid != null)
				{
					zhDlY0lEWgp.Selection.Uk2ldbR52nO(draftGrid.Id);
					vUJlY2jQEyt.Add(draftPoint_0);
					m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
					Status = "Sao chép (CO): Đã chọn trục. Click điểm đặt bản sao...";
					return false;
				}
				Status = "Sao chép (CO): Click chọn cấu kiện cần sao chép (hoặc quét chọn trước).";
				return false;
			}
			vUJlY2jQEyt.Add(draftPoint_0);
			m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
			Status = "Sao chép (CO): Đã chọn điểm gốc. Click điểm đặt bản sao (Esc để kết thúc)...";
			return false;
		}
		List<DraftEntityId> list = zhDlY0lEWgp.Selection.SelectedIds.Where((DraftEntityId draftEntityId_1) => zhDlY0lEWgp.Document.boXlgCnG9Rl(draftEntityId_1, out var _) || zhDlY0lEWgp.Document.imglgUvROSb(draftEntityId_1, out var _)).ToList();
		if (list.Count == 0)
		{
			t8KlYbJQGHZ();
			Status = "Không có cấu kiện nào được chọn. Click chọn cấu kiện...";
			return false;
		}
		DraftPoint draftPoint2 = vUJlY2jQEyt[0];
		DraftVector2 gn3RsClg81XuXEWYix6y_ = new DraftVector2(draftPoint_0.X - draftPoint2.X, draftPoint_0.Y - draftPoint2.Y);
		if (gn3RsClg81XuXEWYix6y_.Length > 0.1)
		{
			IDraftCommand pP3YGlMn5lKjsLpj6hNA_ = ElementEditOperations.RjEldjmvm0P(zhDlY0lEWgp.Document, list, gn3RsClg81XuXEWYix6y_, out IReadOnlyList<DraftEntityId> _);
			zhDlY0lEWgp.jsllAo6DhwW(pP3YGlMn5lKjsLpj6hNA_);
			Status = $"Đã sao chép {list.Count} đối tượng. Tiếp tục click đặt thêm bản sao (Esc để kết thúc).";
			return true;
		}
		return false;
	}

	private bool PDAlYx9cZBh(DraftPoint draftPoint_0)
	{
		if (!ibilYWVVlwG.HasValue)
		{
			DraftSegment? draftSegment = Qq4lYcTXjWv(draftPoint_0);
			if (draftSegment.HasValue)
			{
				ibilYWVVlwG = draftSegment.Value;
				Status = "Căn chỉnh (AL): Đã chọn mốc chuẩn. Click vào cạnh cấu kiện cần gióng mép...";
				return false;
			}
			Status = "Không tìm thấy mép cấu kiện hoặc trục tại vị trí click. Hãy click vào mép dầm/cột/vách/trục mốc.";
			return false;
		}
		StructuralElement structuralElement2 = UL8lY32wIsv(draftPoint_0);
		if (structuralElement2 != null)
		{
			IDraftCommand pP3YGlMn5lKjsLpj6hNA_ = ElementEditOperations.iAcldcmWbPp(zhDlY0lEWgp.Document, structuralElement2.Id, ibilYWVVlwG.Value, draftPoint_0);
			zhDlY0lEWgp.jsllAo6DhwW(pP3YGlMn5lKjsLpj6hNA_);
			Status = "Đã căn chỉnh mép cấu kiện. Tiếp tục click cấu kiện khác để gióng (hoặc Esc để chọn lại mốc).";
			return true;
		}
		Status = "Click trúng cấu kiện cần gióng mép (hoặc Esc để chọn lại mốc).";
		return false;
	}

	private bool gP2lYmvjRiJ(DraftPoint draftPoint_0)
	{
		StructuralElement structuralElement2 = UL8lY32wIsv(draftPoint_0);
		IReadOnlyList<DraftEntityId> ireadOnlyList_;
		if (structuralElement2 != null)
		{
			DraftVector2 gn3RsClg81XuXEWYix6y_ = RrRlYPQJMWP(structuralElement2, draftPoint_0) * OffsetDistanceMm;
			if (OffsetIsCopy)
			{
				IDraftCommand pP3YGlMn5lKjsLpj6hNA_ = ElementEditOperations.RjEldjmvm0P(zhDlY0lEWgp.Document, new DraftEntityId[1] { structuralElement2.Id }, gn3RsClg81XuXEWYix6y_, out ireadOnlyList_);
				zhDlY0lEWgp.jsllAo6DhwW(pP3YGlMn5lKjsLpj6hNA_);
				Status = $"Đã tạo bản sao offset {OffsetDistanceMm:N0} mm. Tiếp tục click cấu kiện tiếp theo...";
			}
			else
			{
				IDraftCommand iDraftCommand_2 = ElementEditOperations.DjuldNdRs8M(zhDlY0lEWgp.Document, new DraftEntityId[1] { structuralElement2.Id }, gn3RsClg81XuXEWYix6y_);
				zhDlY0lEWgp.jsllAo6DhwW(iDraftCommand_2);
				Status = $"Đã dịch offset {OffsetDistanceMm:N0} mm. Tiếp tục click cấu kiện tiếp theo...";
			}
			return true;
		}
		DraftGrid draftGrid = XXOlYZVcCP4(draftPoint_0);
		if (draftGrid != null)
		{
			double num;
			if (draftGrid.Axis != GridAxis.X)
			{
				num = ((draftPoint_0.Y >= draftGrid.PositionMm) ? 1.0 : (-1.0));
			}
			else
			{
				num = ((draftPoint_0.X < draftGrid.PositionMm) ? (-1.0) : 1.0);
			}
			DraftVector2 draftVector2_2 = ((draftGrid.Axis != GridAxis.X) ? new DraftVector2(0.0, num * OffsetDistanceMm) : new DraftVector2(num * OffsetDistanceMm, 0.0));
			IDraftCommand iDraftCommand_3 = ElementEditOperations.RjEldjmvm0P(zhDlY0lEWgp.Document, new DraftEntityId[1] { draftGrid.Id }, draftVector2_2, out ireadOnlyList_);
			zhDlY0lEWgp.jsllAo6DhwW(iDraftCommand_3);
			Status = $"Đã offset trục {OffsetDistanceMm:N0} mm. Tiếp tục click đối tượng tiếp theo...";
			return true;
		}
		Status = "Offset: Click vào dầm/cột/vách hoặc trục để thực hiện offset.";
		return false;
	}

	private bool RHwlYjOfLdN(DraftPoint draftPoint_0)
	{
		if (CU8lY8o4UrA.HasValue)
		{
			StructuralElement? structuralElement2 = UL8lY32wIsv(draftPoint_0);
			DraftGrid draftGrid = ((structuralElement2 == null) ? XXOlYZVcCP4(draftPoint_0) : null);
			DraftEntityId draftEntityId = structuralElement2?.Id ?? draftGrid?.Id ?? DraftEntityId.JrTlqZKFeFQ;
			if (!draftEntityId.IsEmpty)
			{
				if (!(draftEntityId == CU8lY8o4UrA.Value))
				{
					try
					{
						IDraftCommand pP3YGlMn5lKjsLpj6hNA_ = ElementEditOperations.xKtldTlJN06(zhDlY0lEWgp.Document, CU8lY8o4UrA.Value, hpClY51p9ox.Value, draftEntityId, draftPoint_0);
						zhDlY0lEWgp.jsllAo6DhwW(pP3YGlMn5lKjsLpj6hNA_);
						t8KlYbJQGHZ();
						Status = "Đã Trim/Extend góc cấu kiện. Click cấu kiện tiếp theo để nối góc (hoặc Esc).";
						return true;
					}
					catch (Exception ex)
					{
						Status = "Không thể Trim/Extend: " + ex.Message;
						return false;
					}
				}
				Status = "Trim/Extend (TR): Cấu kiện 2 phải khác cấu kiện 1. Click cấu kiện giao nhau...";
				return false;
			}
			Status = "Trim/Extend (TR): Không tìm thấy cấu kiện hoặc trục thứ 2. Click vào cấu kiện thứ 2 (hoặc Esc để chọn lại).";
			return false;
		}
		StructuralElement structuralElement3 = UL8lY32wIsv(draftPoint_0);
		if (structuralElement3 is BeamElement || structuralElement3 is WallElement)
		{
			CU8lY8o4UrA = structuralElement3.Id;
			hpClY51p9ox = draftPoint_0;
			zhDlY0lEWgp.Selection.Uk2ldbR52nO(structuralElement3.Id);
			Status = "Trim/Extend (TR): Đã chọn cấu kiện 1. Click vào cấu kiện 2 (phần muốn giữ lại)...";
			return false;
		}
		Status = "Trim/Extend (TR): Hãy click vào Dầm hoặc Vách thứ 1 cần Trim/Extend.";
		return false;
	}

	private bool pVmlYN7RKhs(DraftPoint draftPoint_0)
	{
		if (!gvJlYuCrvwr.HasValue)
		{
			DraftSegment? draftSegment = Qq4lYcTXjWv(draftPoint_0);
			if (!draftSegment.HasValue)
			{
				Status = "Kéo dài (EX): Hãy click vào cạnh mốc (mép dầm, cột, vách hoặc trục).";
				return false;
			}
			gvJlYuCrvwr = draftSegment.Value;
			Status = "Kéo dài (EX): Đã chọn đường mốc chuẩn. Click vào dầm/vách cần kéo dài tới mốc (hoặc Esc)...";
			return false;
		}
		StructuralElement structuralElement2 = UL8lY32wIsv(draftPoint_0);
		if (!(structuralElement2 is BeamElement) && !(structuralElement2 is WallElement))
		{
			Status = "Kéo dài (EX): Click vào dầm hoặc vách cần kéo dài chạm mốc (hoặc Esc để chọn lại mốc).";
			return false;
		}
		try
		{
			IDraftCommand pP3YGlMn5lKjsLpj6hNA_ = ElementEditOperations.InLld3yCsKM(zhDlY0lEWgp.Document, structuralElement2.Id, draftPoint_0, gvJlYuCrvwr.Value);
			zhDlY0lEWgp.jsllAo6DhwW(pP3YGlMn5lKjsLpj6hNA_);
			Status = "Đã kéo dài cấu kiện. Tiếp tục click cấu kiện khác để phóng dài tới mốc (hoặc Esc kết thúc).";
			return true;
		}
		catch (Exception ex)
		{
			Status = "Không thể kéo dài: " + ex.Message;
			return false;
		}
	}

	private DraftSegment? Qq4lYcTXjWv(DraftPoint draftPoint_0)
	{
		foreach (DraftGrid grid in zhDlY0lEWgp.Document.Grids)
		{
			if (!(((grid.Axis != GridAxis.X) ? Math.Abs(draftPoint_0.Y - grid.PositionMm) : Math.Abs(draftPoint_0.X - grid.PositionMm)) > 200.0))
			{
				return (grid.Axis != GridAxis.X) ? new DraftSegment(new DraftPoint(-50000.0, grid.PositionMm), new DraftPoint(50000.0, grid.PositionMm)) : new DraftSegment(new DraftPoint(grid.PositionMm, -50000.0), new DraftPoint(grid.PositionMm, 50000.0));
			}
		}
		foreach (ColumnElement item in from columnElement_0 in zhDlY0lEWgp.Document.Elements.OfType<ColumnElement>()
			where columnElement_0.LevelId == ActiveLevelId
			select columnElement_0)
		{
			double num = 220.0;
			double num2 = 220.0;
			if (item.SectionProfileId.HasValue && zhDlY0lEWgp.Document.CKklgLXWDhO(item.SectionProfileId.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
			{
				num = ((pRHT0GlqVLOP9ZMEH8dQ_.WidthMm <= 0.0) ? 220.0 : pRHT0GlqVLOP9ZMEH8dQ_.WidthMm);
				num2 = ((pRHT0GlqVLOP9ZMEH8dQ_.DepthMm <= 0.0) ? 220.0 : pRHT0GlqVLOP9ZMEH8dQ_.DepthMm);
			}
			DraftPoint location = item.Location;
			DraftSegment value = new DraftSegment(new DraftPoint(location.X - num * 0.5, location.Y - num2 * 0.5), new DraftPoint(location.X - num * 0.5, location.Y + num2 * 0.5));
			DraftSegment value2 = new DraftSegment(new DraftPoint(location.X + num * 0.5, location.Y - num2 * 0.5), new DraftPoint(location.X + num * 0.5, location.Y + num2 * 0.5));
			DraftSegment value3 = new DraftSegment(new DraftPoint(location.X - num * 0.5, location.Y - num2 * 0.5), new DraftPoint(location.X + num * 0.5, location.Y - num2 * 0.5));
			DraftSegment value4 = new DraftSegment(new DraftPoint(location.X - num * 0.5, location.Y + num2 * 0.5), new DraftPoint(location.X + num * 0.5, location.Y + num2 * 0.5));
			if (value.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 150.0)
			{
				return value;
			}
			if (value2.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) > 150.0)
			{
				if (value3.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) > 150.0)
				{
					if (value4.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 150.0)
					{
						return value4;
					}
					continue;
				}
				return value3;
			}
			return value2;
		}
		foreach (BeamElement item2 in from beamElement_0 in zhDlY0lEWgp.Document.Elements.OfType<BeamElement>()
			where beamElement_0.LevelId == ActiveLevelId
			select beamElement_0)
		{
			double num3 = 200.0;
			if (item2.SectionProfileId.HasValue && zhDlY0lEWgp.Document.CKklgLXWDhO(item2.SectionProfileId.Value, out var sectionProfile_2))
			{
				num3 = ((sectionProfile_2.WidthMm <= 0.0) ? 200.0 : sectionProfile_2.WidthMm);
			}
			DraftVector2 draftVector2 = item2.CenterLine.Direction.Mt9lgurumdG().SV0lg1UGYiP();
			DraftSegment value5 = new DraftSegment(item2.CenterLine.Start + draftVector2 * (num3 * 0.5), item2.CenterLine.End + draftVector2 * (num3 * 0.5));
			DraftSegment value6 = new DraftSegment(item2.CenterLine.Start - draftVector2 * (num3 * 0.5), item2.CenterLine.End - draftVector2 * (num3 * 0.5));
			if (value5.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 150.0)
			{
				return value5;
			}
			if (value6.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) > 150.0)
			{
				if (item2.CenterLine.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 150.0)
				{
					return item2.CenterLine;
				}
				continue;
			}
			return value6;
		}
		foreach (WallElement item3 in from wallElement_0 in zhDlY0lEWgp.Document.Elements.OfType<WallElement>()
			where wallElement_0.LevelId == ActiveLevelId
			select wallElement_0)
		{
			double num4 = 220.0;
			if (item3.SectionProfileId.HasValue && zhDlY0lEWgp.Document.CKklgLXWDhO(item3.SectionProfileId.Value, out var sectionProfile_3))
			{
				num4 = ((sectionProfile_3.WidthMm <= 0.0) ? 220.0 : sectionProfile_3.WidthMm);
			}
			DraftVector2 draftVector22 = item3.CenterLine.Direction.Mt9lgurumdG().SV0lg1UGYiP();
			DraftSegment value7 = new DraftSegment(item3.CenterLine.Start + draftVector22 * (num4 * 0.5), item3.CenterLine.End + draftVector22 * (num4 * 0.5));
			DraftSegment value8 = new DraftSegment(item3.CenterLine.Start - draftVector22 * (num4 * 0.5), item3.CenterLine.End - draftVector22 * (num4 * 0.5));
			if (value7.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 150.0)
			{
				return value7;
			}
			if (value8.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) > 150.0)
			{
				if (item3.CenterLine.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 150.0)
				{
					return item3.CenterLine;
				}
				continue;
			}
			return value8;
		}
		return null;
	}

	public DraftSegment? FlllYT4QfGm(DraftPoint draftPoint_0)
	{
		if (zhDlY0lEWgp.Document.SiteBoundary?.Polygon != null)
		{
			DraftPolygon polygon = zhDlY0lEWgp.Document.SiteBoundary.Polygon;
			for (int i = 0; i < polygon.Vertices.Count; i++)
			{
				DraftPoint draftPoint_1 = polygon.Vertices[i];
				DraftPoint draftPoint_2 = polygon.Vertices[(i + 1) % polygon.Vertices.Count];
				DraftSegment value = new DraftSegment(draftPoint_1, draftPoint_2);
				if (!(value.Length <= 0.1) && value.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 250.0)
				{
					return value;
				}
			}
		}
		DraftGrid JEyJ88oxU96 = null;
		double num = 250.0;
		foreach (DraftGrid grid in zhDlY0lEWgp.Document.Grids)
		{
			double num2 = ((grid.Axis != GridAxis.X) ? Math.Abs(draftPoint_0.Y - grid.PositionMm) : Math.Abs(draftPoint_0.X - grid.PositionMm));
			if (num2 < num)
			{
				num = num2;
				JEyJ88oxU96 = grid;
			}
		}
		if (JEyJ88oxU96 == null)
		{
			foreach (WallElement item in from w in zhDlY0lEWgp.Document.Elements.OfType<WallElement>()
				where w.LevelId == ActiveLevelId
				select w)
			{
				double num3 = 220.0;
				if (item.SectionProfileId.HasValue && zhDlY0lEWgp.Document.CKklgLXWDhO(item.SectionProfileId.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
				{
					num3 = ((pRHT0GlqVLOP9ZMEH8dQ_.WidthMm <= 0.0) ? 220.0 : pRHT0GlqVLOP9ZMEH8dQ_.WidthMm);
				}
				DraftVector2 draftVector2 = item.CenterLine.Direction.Mt9lgurumdG().SV0lg1UGYiP();
				DraftSegment value2 = new DraftSegment(item.CenterLine.Start + draftVector2 * (num3 * 0.5), item.CenterLine.End + draftVector2 * (num3 * 0.5));
				DraftSegment value3 = new DraftSegment(item.CenterLine.Start - draftVector2 * (num3 * 0.5), item.CenterLine.End - draftVector2 * (num3 * 0.5));
				if (!(item.CenterLine.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 200.0))
				{
					if (value2.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) > 200.0)
					{
						if (value3.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 200.0)
						{
							return value3;
						}
						continue;
					}
					return value2;
				}
				return item.CenterLine;
			}
			foreach (SlabElement item2 in from s in zhDlY0lEWgp.Document.Elements.OfType<SlabElement>()
				where s.LevelId == ActiveLevelId
				select s)
			{
				DraftPolygon boundary = item2.Boundary;
				for (int num4 = 0; num4 < boundary.Vertices.Count; num4++)
				{
					DraftPoint draftPoint_3 = boundary.Vertices[num4];
					DraftPoint draftPoint_4 = boundary.Vertices[(num4 + 1) % boundary.Vertices.Count];
					DraftSegment value4 = new DraftSegment(draftPoint_3, draftPoint_4);
					if (!(value4.Length <= 0.1) && value4.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 200.0)
					{
						return value4;
					}
				}
			}
			foreach (BeamElement item3 in from b in zhDlY0lEWgp.Document.Elements.OfType<BeamElement>()
				where b.LevelId == ActiveLevelId
				select b)
			{
				double num5 = 200.0;
				if (item3.SectionProfileId.HasValue && zhDlY0lEWgp.Document.CKklgLXWDhO(item3.SectionProfileId.Value, out var sectionProfile_2))
				{
					num5 = ((sectionProfile_2.WidthMm <= 0.0) ? 200.0 : sectionProfile_2.WidthMm);
				}
				DraftVector2 draftVector22 = item3.CenterLine.Direction.Mt9lgurumdG().SV0lg1UGYiP();
				DraftSegment value5 = new DraftSegment(item3.CenterLine.Start + draftVector22 * (num5 * 0.5), item3.CenterLine.End + draftVector22 * (num5 * 0.5));
				DraftSegment value6 = new DraftSegment(item3.CenterLine.Start - draftVector22 * (num5 * 0.5), item3.CenterLine.End - draftVector22 * (num5 * 0.5));
				if (value5.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 200.0)
				{
					return value5;
				}
				if (value6.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) <= 200.0)
				{
					return value6;
				}
			}
			return null;
		}
		List<double> list = new List<double>();
		foreach (DraftGrid item4 in zhDlY0lEWgp.Document.Grids.Where((DraftGrid g) => g.Axis != JEyJ88oxU96.Axis).ToList())
		{
			list.Add(item4.PositionMm);
		}
		foreach (ColumnElement item5 in (from c in zhDlY0lEWgp.Document.Elements.OfType<ColumnElement>()
			where c.LevelId == ActiveLevelId
			select c).ToList())
		{
			if (((JEyJ88oxU96.Axis != GridAxis.X) ? Math.Abs(item5.Location.Y - JEyJ88oxU96.PositionMm) : Math.Abs(item5.Location.X - JEyJ88oxU96.PositionMm)) <= 300.0)
			{
				list.Add((JEyJ88oxU96.Axis != GridAxis.X) ? item5.Location.X : item5.Location.Y);
			}
		}
		if (zhDlY0lEWgp.Document.SiteBoundary?.Polygon != null)
		{
			DraftPolygon polygon2 = zhDlY0lEWgp.Document.SiteBoundary.Polygon;
			for (int num6 = 0; num6 < polygon2.Vertices.Count; num6++)
			{
				DraftPoint draftPoint2 = polygon2.Vertices[num6];
				DraftPoint draftPoint3 = polygon2.Vertices[(num6 + 1) % polygon2.Vertices.Count];
				if (JEyJ88oxU96.Axis != GridAxis.X)
				{
					if (!((draftPoint2.Y - JEyJ88oxU96.PositionMm) * (draftPoint3.Y - JEyJ88oxU96.PositionMm) > 0.0) && Math.Abs(draftPoint3.Y - draftPoint2.Y) > 0.0001)
					{
						double num7 = (JEyJ88oxU96.PositionMm - draftPoint2.Y) / (draftPoint3.Y - draftPoint2.Y);
						if (num7 >= 0.0 && num7 <= 1.0)
						{
							list.Add(draftPoint2.X + num7 * (draftPoint3.X - draftPoint2.X));
						}
					}
				}
				else if ((draftPoint2.X - JEyJ88oxU96.PositionMm) * (draftPoint3.X - JEyJ88oxU96.PositionMm) <= 0.0 && Math.Abs(draftPoint3.X - draftPoint2.X) > 0.0001)
				{
					double num8 = (JEyJ88oxU96.PositionMm - draftPoint2.X) / (draftPoint3.X - draftPoint2.X);
					if (num8 >= 0.0 && num8 <= 1.0)
					{
						list.Add(draftPoint2.Y + num8 * (draftPoint3.Y - draftPoint2.Y));
					}
				}
			}
		}
		List<double> list2 = (from v in list.Distinct()
			orderby v
			select v).ToList();
		double num9 = ((JEyJ88oxU96.Axis != GridAxis.X) ? draftPoint_0.X : draftPoint_0.Y);
		if (list2.Count >= 2)
		{
			for (int num10 = 0; num10 < list2.Count - 1; num10++)
			{
				double num11 = list2[num10];
				double num12 = list2[num10 + 1];
				if (!(num9 < num11 - 100.0) && num9 <= num12 + 100.0 && num12 - num11 > 200.0)
				{
					return (JEyJ88oxU96.Axis != GridAxis.X) ? new DraftSegment(new DraftPoint(num11, JEyJ88oxU96.PositionMm), new DraftPoint(num12, JEyJ88oxU96.PositionMm)) : new DraftSegment(new DraftPoint(JEyJ88oxU96.PositionMm, num11), new DraftPoint(JEyJ88oxU96.PositionMm, num12));
				}
			}
			double num13 = list2.First();
			double num14 = list2.Last();
			if (num14 - num13 > 200.0)
			{
				return (JEyJ88oxU96.Axis != GridAxis.X) ? new DraftSegment(new DraftPoint(num13, JEyJ88oxU96.PositionMm), new DraftPoint(num14, JEyJ88oxU96.PositionMm)) : new DraftSegment(new DraftPoint(JEyJ88oxU96.PositionMm, num13), new DraftPoint(JEyJ88oxU96.PositionMm, num14));
			}
		}
		return (JEyJ88oxU96.Axis != GridAxis.X) ? new DraftSegment(new DraftPoint(-10000.0, JEyJ88oxU96.PositionMm), new DraftPoint(10000.0, JEyJ88oxU96.PositionMm)) : new DraftSegment(new DraftPoint(JEyJ88oxU96.PositionMm, -10000.0), new DraftPoint(JEyJ88oxU96.PositionMm, 10000.0));
	}

	private StructuralElement? UL8lY32wIsv(DraftPoint draftPoint_0, bool bool_1 = false)
	{
		foreach (StructuralElement item in zhDlY0lEWgp.Document.Elements.Where((StructuralElement structuralElement_0) => CanvasSceneBuilder.XAOlog7quDS(zhDlY0lEWgp.Document, structuralElement_0, ActiveLevelId)))
		{
			if (!(item is ColumnElement { Location: var location } columnElement) || !(location.ED3lgIV0hQa(draftPoint_0) <= 220.0))
			{
				if (!(item is FoundationElement { Location: var location2 } qUqIEFlaWSHBMmuC8lt3) || !(location2.ED3lgIV0hQa(draftPoint_0) <= 300.0))
				{
					if (!(item is BeamElement { CenterLine: var centerLine } beamElement) || centerLine.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) > 180.0)
					{
						if (!(item is WallElement { CenterLine: var centerLine2 } wallElement) || centerLine2.p46lgaOtppR(draftPoint_0).ED3lgIV0hQa(draftPoint_0) > 180.0)
						{
							if (item is SlabOpeningElement slabOpeningElement && slabOpeningElement.Boundary.Contains(draftPoint_0))
							{
								return slabOpeningElement;
							}
							if (bool_1 && item is SlabElement slabElement && slabElement.Boundary.Contains(draftPoint_0))
							{
								return slabElement;
							}
							continue;
						}
						return wallElement;
					}
					return beamElement;
				}
				return qUqIEFlaWSHBMmuC8lt3;
			}
			return columnElement;
		}
		return null;
	}

	private DraftGrid? XXOlYZVcCP4(DraftPoint draftPoint_0)
	{
		foreach (DraftGrid grid in zhDlY0lEWgp.Document.Grids)
		{
			if (!(((grid.Axis != GridAxis.X) ? Math.Abs(draftPoint_0.Y - grid.PositionMm) : Math.Abs(draftPoint_0.X - grid.PositionMm)) > 200.0))
			{
				return grid;
			}
		}
		return null;
	}

	private DraftVector2 RrRlYPQJMWP(StructuralElement structuralElement_0, DraftPoint draftPoint_0)
	{
		if (structuralElement_0 is BeamElement { CenterLine: { Direction: var direction } } beamElement)
		{
			DraftVector2 draftVector2 = direction.Mt9lgurumdG().SV0lg1UGYiP();
			if (!((draftPoint_0 - beamElement.CenterLine.Midpoint()).Dot(draftVector2) < 0.0))
			{
				return draftVector2;
			}
			return -draftVector2;
		}
		if (structuralElement_0 is WallElement { CenterLine: { Direction: var direction2 } } wallElement)
		{
			DraftVector2 draftVector22 = direction2.Mt9lgurumdG().SV0lg1UGYiP();
			if (!((draftPoint_0 - wallElement.CenterLine.Midpoint()).Dot(draftVector22) < 0.0))
			{
				return draftVector22;
			}
			return -draftVector22;
		}
		if (structuralElement_0 is ColumnElement columnElement)
		{
			DraftVector2 draftVector23 = draftPoint_0 - columnElement.Location;
			if (Math.Abs(draftVector23.X) < Math.Abs(draftVector23.Y))
			{
				return new DraftVector2(0.0, (!(draftVector23.Y < 0.0)) ? 1 : (-1));
			}
			return new DraftVector2((!(draftVector23.X < 0.0)) ? 1 : (-1), 0.0);
		}
		return new DraftVector2(0.0, 1.0);
	}

	private void MIllYRGrL8D(DraftPoint draftPoint_0)
	{
		Preview = null;
		PreviewPrimitives = null;
		if (ActiveTool == CanvasToolKind.Column || ActiveTool == CanvasToolKind.Foundation)
		{
			StructuralElementCategory structuralElementCategory = ((ActiveTool != CanvasToolKind.Column) ? StructuralElementCategory.Foundation : StructuralElementCategory.Column);
			DraftSectionId qycvoDlqBv7EOOJOOu3k_ = th9lYJoHNZo(structuralElementCategory);
			zhDlY0lEWgp.Document.CKklgLXWDhO(qycvoDlqBv7EOOJOOu3k_, out var pRHT0GlqVLOP9ZMEH8dQ_);
			DraftPoint draftPoint_1 = tqMlFzw4458(draftPoint_0, pRHT0GlqVLOP9ZMEH8dQ_);
			Dictionary<DraftSectionId, SectionProfile> ireadOnlyDictionary_ = zhDlY0lEWgp.Document.Sections.ToDictionary((SectionProfile item) => item.Id);
			DraftLevelId cg7MEClqRoP1PRRXRqF0_ = ((structuralElementCategory == StructuralElementCategory.Column && ColumnBaseLevelId.HasValue) ? ColumnBaseLevelId.Value : ActiveLevelId);
			StructuralElement object_ = ((ActiveTool != CanvasToolKind.Column) ? ((StructuralElement)new FoundationElement(m2RlYS73X7n, ActiveLevelId, qycvoDlqBv7EOOJOOu3k_, draftPoint_1, ColumnRotationDegrees)) : ((StructuralElement)new ColumnElement(m2RlYS73X7n, cg7MEClqRoP1PRRXRqF0_, qycvoDlqBv7EOOJOOu3k_, draftPoint_1, ColumnRotationDegrees, ElementAlignment.Center, ColumnBaseOffsetMm, ColumnTopLevelId, ColumnTopOffsetMm)));
			Preview = CanvasSceneBuilder.wiFloKSyI8d(object_, ireadOnlyDictionary_);
			return;
		}
		if ((ActiveTool != CanvasToolKind.Move && ActiveTool != CanvasToolKind.Copy) || vUJlY2jQEyt.Count < 1)
		{
			if (ActiveTool != CanvasToolKind.Offset)
			{
				if (vUJlY2jQEyt.Count == 0)
				{
					if (ActiveTool != CanvasToolKind.Beam || DrawBeamMode != BeamDrawMode.PickLines)
					{
						return;
					}
					DraftSegment? draftSegment = FlllYT4QfGm(draftPoint_0);
					if (draftSegment.HasValue && draftSegment.Value.Length > 0.1)
					{
						Dictionary<DraftSectionId, SectionProfile> ireadOnlyDictionary_2 = zhDlY0lEWgp.Document.Sections.ToDictionary((SectionProfile item) => item.Id);
						StructuralElement object_2 = new BeamElement(m2RlYS73X7n, ActiveLevelId, th9lYJoHNZo(StructuralElementCategory.Beam), draftSegment.Value, DrawAlignment);
						Preview = CanvasSceneBuilder.wiFloKSyI8d(object_2, ireadOnlyDictionary_2);
					}
				}
				else if (ActiveTool == CanvasToolKind.Beam)
				{
					if (DrawBeamMode == BeamDrawMode.Arc && vUJlY2jQEyt.Count == 2)
					{
						DraftPoint draftPoint_2 = vUJlY2jQEyt[0];
						DraftPoint draftPoint_3 = vUJlY2jQEyt[1];
						DraftPoint draftPoint2 = draftPoint_0;
						if (!draftPoint_2.hGHlgybdGhL(draftPoint2) && !draftPoint_3.hGHlgybdGhL(draftPoint2))
						{
							Dictionary<DraftSectionId, SectionProfile> ireadOnlyDictionary_3 = zhDlY0lEWgp.Document.Sections.ToDictionary((SectionProfile item) => item.Id);
							StructuralElement object_3 = new BeamElement(draftArc_0: new DraftArc(draftPoint_2, draftPoint2, draftPoint_3), draftEntityId_1: m2RlYS73X7n, cg7MEClqRoP1PRRXRqF0_1: ActiveLevelId, draftSectionId_0: th9lYJoHNZo(StructuralElementCategory.Beam), elementAlignment_1: DrawAlignment);
							Preview = CanvasSceneBuilder.wiFloKSyI8d(object_3, ireadOnlyDictionary_3);
							return;
						}
					}
					if (DrawBeamMode != BeamDrawMode.SweepColumns || vUJlY2jQEyt.Count != 1)
					{
						DraftPoint draftPoint3 = vUJlY2jQEyt[vUJlY2jQEyt.Count - 1];
						if (!draftPoint3.hGHlgybdGhL(draftPoint_0))
						{
							Dictionary<DraftSectionId, SectionProfile> ireadOnlyDictionary_4 = zhDlY0lEWgp.Document.Sections.ToDictionary((SectionProfile item) => item.Id);
							StructuralElement object_4 = new BeamElement(m2RlYS73X7n, ActiveLevelId, th9lYJoHNZo(StructuralElementCategory.Beam), new DraftSegment(draftPoint3, draftPoint_0), DrawAlignment);
							Preview = CanvasSceneBuilder.wiFloKSyI8d(object_4, ireadOnlyDictionary_4);
						}
						else
						{
							Preview = new CanvasPrimitive(m2RlYS73X7n, CanvasPrimitiveKind.Beam, new DraftPoint[2] { draftPoint3, draftPoint_0 }, DraftBounds.YdjlAfD0uBM(new DraftPoint[2] { draftPoint3, draftPoint_0 }).c1ulA0NWyau(50.0));
						}
					}
					else
					{
						DraftPoint draftPoint_4 = vUJlY2jQEyt[0];
						List<DraftPoint> list = BYTlYeAwriJ(draftPoint_4, draftPoint_0);
						Preview = new CanvasPrimitive(m2RlYS73X7n, CanvasPrimitiveKind.Beam, list, DraftBounds.YdjlAfD0uBM(list).c1ulA0NWyau(100.0));
					}
				}
				else if (ActiveTool == CanvasToolKind.Wall || ActiveTool == CanvasToolKind.Grid)
				{
					CanvasPrimitiveKind canvasPrimitiveKind_ = ((ActiveTool != CanvasToolKind.Grid) ? CanvasPrimitiveKind.Wall : CanvasPrimitiveKind.Grid);
					DraftPoint draftPoint4 = vUJlY2jQEyt[0];
					if (ActiveTool == CanvasToolKind.Grid || draftPoint4.hGHlgybdGhL(draftPoint_0))
					{
						Preview = new CanvasPrimitive(m2RlYS73X7n, canvasPrimitiveKind_, new DraftPoint[2] { draftPoint4, draftPoint_0 }, DraftBounds.YdjlAfD0uBM(new DraftPoint[2] { draftPoint4, draftPoint_0 }).c1ulA0NWyau(50.0));
					}
					else
					{
						Dictionary<DraftSectionId, SectionProfile> ireadOnlyDictionary_5 = zhDlY0lEWgp.Document.Sections.ToDictionary((SectionProfile item) => item.Id);
						StructuralElement object_5 = new WallElement(m2RlYS73X7n, ActiveLevelId, th9lYJoHNZo(StructuralElementCategory.Wall), new DraftSegment(draftPoint4, draftPoint_0), 3600.0, DrawAlignment);
						Preview = CanvasSceneBuilder.wiFloKSyI8d(object_5, ireadOnlyDictionary_5);
					}
				}
				else if (ActiveTool == CanvasToolKind.Slab || ActiveTool == CanvasToolKind.Opening || ActiveTool == CanvasToolKind.Boundary)
				{
					CanvasPrimitiveKind canvasPrimitiveKind_2 = ((ActiveTool == CanvasToolKind.Boundary) ? CanvasPrimitiveKind.SiteBoundary : ((ActiveTool != CanvasToolKind.Slab) ? CanvasPrimitiveKind.Opening : CanvasPrimitiveKind.Slab));
					if (vUJlY2jQEyt.Count != 1 || (ActiveTool != CanvasToolKind.Opening && ActiveTool != CanvasToolKind.Slab))
					{
						List<DraftPoint> list2 = new List<DraftPoint>(vUJlY2jQEyt) { draftPoint_0 };
						Preview = new CanvasPrimitive(m2RlYS73X7n, canvasPrimitiveKind_2, list2, DraftBounds.YdjlAfD0uBM(list2));
						return;
					}
					DraftPoint draftPoint5 = vUJlY2jQEyt[0];
					DraftPoint draftPoint6 = new DraftPoint(draftPoint_0.X, draftPoint5.Y);
					DraftPoint draftPoint7 = draftPoint_0;
					DraftPoint draftPoint8 = new DraftPoint(draftPoint5.X, draftPoint_0.Y);
					DraftPoint[] array = new DraftPoint[4] { draftPoint5, draftPoint6, draftPoint7, draftPoint8 };
					Preview = new CanvasPrimitive(m2RlYS73X7n, canvasPrimitiveKind_2, array, DraftBounds.YdjlAfD0uBM(array));
				}
				else if (ActiveTool == CanvasToolKind.Measure && vUJlY2jQEyt.Count >= 1)
				{
					DraftPoint draftPoint9 = vUJlY2jQEyt[vUJlY2jQEyt.Count - 1];
					double length = (draftPoint_0 - draftPoint9).Length;
					double value = Math.Abs(draftPoint_0.X - draftPoint9.X);
					double value2 = Math.Abs(draftPoint_0.Y - draftPoint9.Y);
					Status = $"Đo khoảng cách (DI): L = {length:N0} mm (ΔX = {value:N0}, ΔY = {value2:N0}) -> Click để cố định đoạn đo (hoặc Esc để thoát).";
					Preview = new CanvasPrimitive(m2RlYS73X7n, CanvasPrimitiveKind.Beam, new DraftPoint[2] { draftPoint9, draftPoint_0 }, DraftBounds.YdjlAfD0uBM(new DraftPoint[2] { draftPoint9, draftPoint_0 }).c1ulA0NWyau(50.0));
				}
				return;
			}
			StructuralElement structuralElement2 = UL8lY32wIsv(draftPoint_0);
			if (structuralElement2 != null)
			{
				DraftVector2 gn3RsClg81XuXEWYix6y_ = RrRlYPQJMWP(structuralElement2, draftPoint_0) * OffsetDistanceMm;
				Dictionary<DraftSectionId, SectionProfile> ireadOnlyDictionary_6 = zhDlY0lEWgp.Document.Sections.ToDictionary((SectionProfile item) => item.Id);
				StructuralElement object_6 = ElementEditOperations.GxpldnHXvYQ(structuralElement2, gn3RsClg81XuXEWYix6y_);
				Preview = CanvasSceneBuilder.wiFloKSyI8d(object_6, ireadOnlyDictionary_6);
			}
			return;
		}
		DraftPoint draftPoint10 = vUJlY2jQEyt[0];
		DraftVector2 draftVector2_2 = draftPoint_0 - draftPoint10;
		if (!(draftVector2_2.Length > 1.0))
		{
			return;
		}
		Dictionary<DraftSectionId, SectionProfile> ireadOnlyDictionary_7 = zhDlY0lEWgp.Document.Sections.ToDictionary((SectionProfile item) => item.Id);
		List<CanvasPrimitive> list3 = new List<CanvasPrimitive>();
		foreach (DraftEntityId selectedId in zhDlY0lEWgp.Selection.SelectedIds)
		{
			if (zhDlY0lEWgp.Document.boXlgCnG9Rl(selectedId, out var yt13eglalaLmuXREb6Na_) && yt13eglalaLmuXREb6Na_ != null)
			{
				StructuralElement object_7 = ElementEditOperations.GxpldnHXvYQ(yt13eglalaLmuXREb6Na_, draftVector2_2);
				list3.Add(CanvasSceneBuilder.wiFloKSyI8d(object_7, ireadOnlyDictionary_7));
			}
		}
		list3.Add(new CanvasPrimitive(m2RlYS73X7n, CanvasPrimitiveKind.Beam, new DraftPoint[2] { draftPoint10, draftPoint_0 }, DraftBounds.YdjlAfD0uBM(new DraftPoint[2] { draftPoint10, draftPoint_0 }).c1ulA0NWyau(25.0)));
		PreviewPrimitives = list3;
	}

	public DraftSectionId th9lYJoHNZo(StructuralElementCategory structuralElementCategory_0)
	{
		if (!LXvlYfKSFK1.TryGetValue(structuralElementCategory_0, out var value) || !zhDlY0lEWgp.Document.CKklgLXWDhO(value, out var pRHT0GlqVLOP9ZMEH8dQ_) || !pRHT0GlqVLOP9ZMEH8dQ_.Supports(structuralElementCategory_0))
		{
			SectionProfile sectionProfile2 = (from item in zhDlY0lEWgp.Document.Sections
				where item.Supports(structuralElementCategory_0)
				orderby item.Name
				select item).FirstOrDefault();
			if (sectionProfile2 == null)
			{
				throw new InvalidOperationException($"Chưa có tiết diện phù hợp cho {structuralElementCategory_0}.");
			}
			LXvlYfKSFK1[structuralElementCategory_0] = sectionProfile2.Id;
			return sectionProfile2.Id;
		}
		return value;
	}

	private bool lWGlYDWxDGq(DraftPoint draftPoint_0)
	{
		if (vUJlY2jQEyt.Count == 0)
		{
			vUJlY2jQEyt.Add(draftPoint_0);
			Status = "Đo khoảng cách (DI): Đã chọn điểm 1. Di chuột và click điểm thứ 2...";
			return false;
		}
		DraftPoint draftPoint2 = vUJlY2jQEyt[0];
		DraftPoint draftPoint3 = draftPoint_0;
		vUJlY2jQEyt.Clear();
		double length = (draftPoint3 - draftPoint2).Length;
		if (length <= 1.0)
		{
			Status = "Đo khoảng cách (DI): Khoảng cách quá nhỏ. Click điểm mới để đo...";
			return false;
		}
		JPMlYIDAtgl.Add(new DraftSegment(draftPoint2, draftPoint3));
		double value = Math.Abs(draftPoint3.X - draftPoint2.X);
		double value2 = Math.Abs(draftPoint3.Y - draftPoint2.Y);
		Status = $"Đo khoảng cách (DI): L = {length:N0} (ΔX = {value:N0}, ΔY = {value2:N0}). Click điểm mới để đo tiếp (hoặc Esc để thoát).";
		return true;
	}

	private void t8KlYbJQGHZ()
	{
		vUJlY2jQEyt.Clear();
		m2RlYS73X7n = DraftEntityId.tUjlq3yy5Z6();
		E7jlYyIyKZS = null;
		ibilYWVVlwG = null;
		CU8lY8o4UrA = null;
		hpClY51p9ox = null;
		gvJlYuCrvwr = null;
		JPMlYIDAtgl.Clear();
		Preview = null;
		PreviewPrimitives = null;
	}

	private string G9RlYvsWQou(GridAxis gridAxis_0)
	{
		int num = Enumerable.Count(zhDlY0lEWgp.Document.Grids, (DraftGrid grid) => grid.Axis == gridAxis_0) + 1;
		if (gridAxis_0 != GridAxis.X)
		{
			return ((char)(65 + Math.Min(num - 1, 25))).ToString();
		}
		return num.ToString();
	}

	private static string LdMlYBQRVXk(CanvasToolKind canvasToolKind_1)
	{
		return canvasToolKind_1 switch
		{
			CanvasToolKind.Boundary => "Chọn các đỉnh ranh đất; Enter để kết thúc.", 
			CanvasToolKind.Column => "Chọn điểm đặt cột. (Space để đổi điểm neo, Tab để xoay 90°)", 
			CanvasToolKind.Beam => "Chọn điểm đầu dầm. (Space để đổi căn lề Trái/Tim/Phải, Q đổi chế độ vẽ)", 
			CanvasToolKind.Wall => "Chọn điểm đầu vách. (Space để đổi căn lề)", 
			CanvasToolKind.Slab => "Vẽ sàn: Click 2 góc đối diện (Chữ nhật) hoặc vẽ đa giác khép góc.", 
			CanvasToolKind.Opening => "Vẽ lỗ mở: Click 2 góc đối diện (Chữ nhật) hoặc vẽ đa giác khép góc.", 
			CanvasToolKind.Foundation => "Chọn điểm đặt móng.", 
			CanvasToolKind.Move => "Di chuyển (MV): Chọn điểm gốc (Base point)...", 
			CanvasToolKind.Copy => "Sao chép (CO): Chọn điểm gốc (Base point)...", 
			CanvasToolKind.Align => "Căn chỉnh (AL): Chọn cạnh/mốc chuẩn cần gióng đến...", 
			CanvasToolKind.Offset => "Offset (OF): Rê chuột qua cấu kiện chọn hướng và click tạo bản sao...", 
			CanvasToolKind.TrimExtend => "Trim/Extend (TR): Click cấu kiện 1 rồi click cấu kiện 2 (phần muốn giữ lại) để nối góc.", 
			CanvasToolKind.Extend => "Kéo dài (EX): Click chọn đường mốc chuẩn, sau đó click các dầm/vách cần phóng dài tới mốc.", 
			CanvasToolKind.Measure => "Đo khoảng cách (DI): Click điểm bắt đầu để đo (hoặc Esc để thoát).", 
			CanvasToolKind.Grid => "Chọn hai điểm xác định trục ngang hoặc dọc.", 
			_ => "Chọn cấu kiện trên canvas.", 
		};
	}

	[CompilerGenerated]
	private bool EARlYG561JV(ColumnElement columnElement_0)
	{
		return columnElement_0.LevelId == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool OA5lYh2wRVO(DraftEntityId draftEntityId_1)
	{
		if (zhDlY0lEWgp.Document.boXlgCnG9Rl(draftEntityId_1, out var _))
		{
			return true;
		}
		DraftGrid qctkcFlqWSLUZOg3NJGY_;
		return zhDlY0lEWgp.Document.imglgUvROSb(draftEntityId_1, out qctkcFlqWSLUZOg3NJGY_);
	}

	[CompilerGenerated]
	private bool CaqlYwPqgdO(DraftEntityId draftEntityId_1)
	{
		DraftGrid qctkcFlqWSLUZOg3NJGY_;
		if (!zhDlY0lEWgp.Document.boXlgCnG9Rl(draftEntityId_1, out var _))
		{
			return zhDlY0lEWgp.Document.imglgUvROSb(draftEntityId_1, out qctkcFlqWSLUZOg3NJGY_);
		}
		return true;
	}

	[CompilerGenerated]
	private bool YVxlYQeItDB(ColumnElement columnElement_0)
	{
		return columnElement_0.LevelId == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool y2rlY6KMJu0(BeamElement beamElement_0)
	{
		return beamElement_0.LevelId == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool JRTlYrmiAwK(WallElement wallElement_0)
	{
		return wallElement_0.LevelId == ActiveLevelId;
	}

	[CompilerGenerated]
	private bool Y4GlYXnXdFm(StructuralElement structuralElement_0)
	{
		return CanvasSceneBuilder.XAOlog7quDS(zhDlY0lEWgp.Document, structuralElement_0, ActiveLevelId);
	}

	internal static bool QdlcsxQfGLKcHpwnbJNU()
	{
		return l63FqOQfBNfuams6Bbsg == null;
	}
}

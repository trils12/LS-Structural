using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Drawing;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public sealed class HtSteelWorkspaceController : IHtSteelWorkspaceHost
{
	private readonly object rpPMRti6lG8;

	private readonly object p7NMRznrUB4;

	private readonly object e5aMJV2t55U;

	private readonly HtSteelWorkspaceViewModel lmDMJnLKpXM;

	private bool xOjMJsmjqpa;

	private static object NMDVcrQWYgZCX9xVaNO9;

	public HtSteelWorkspaceController(Window window_0, HtSteelViewport3D htSteelViewport3D_0, DrawingSheetCanvas drawingSheetCanvas_0, HtSteelWorkspaceViewModel htSteelWorkspaceViewModel_1)
	{
		rpPMRti6lG8 = window_0;
		p7NMRznrUB4 = htSteelViewport3D_0;
		e5aMJV2t55U = drawingSheetCanvas_0;
		lmDMJnLKpXM = htSteelWorkspaceViewModel_1;
		lmDMJnLKpXM.Host = this;
		((HtSteelViewport3D)p7NMRznrUB4).ShowEdges = htSteelWorkspaceViewModel_1.ShowEdges;
		((HtSteelViewport3D)p7NMRznrUB4).ShowGrids = htSteelWorkspaceViewModel_1.ShowGrids;
		((HtSteelViewport3D)p7NMRznrUB4).ShowMarks = htSteelWorkspaceViewModel_1.ShowMarks;
		((HtSteelViewport3D)p7NMRznrUB4).ShowComponentCones = htSteelWorkspaceViewModel_1.ShowComponentCones;
		((HtSteelViewport3D)p7NMRznrUB4).SnapEnd = htSteelWorkspaceViewModel_1.SnapEnd;
		((HtSteelViewport3D)p7NMRznrUB4).SnapMid = htSteelWorkspaceViewModel_1.SnapMid;
		((HtSteelViewport3D)p7NMRznrUB4).SnapGrid = htSteelWorkspaceViewModel_1.SnapGrid;
		((HtSteelViewport3D)p7NMRznrUB4).SnapIntersection = htSteelWorkspaceViewModel_1.SnapIntersection;
		((HtSteelViewport3D)p7NMRznrUB4).SnapPerpendicular = htSteelWorkspaceViewModel_1.SnapPerpendicular;
		((HtSteelViewport3D)p7NMRznrUB4).SnapNearest = htSteelWorkspaceViewModel_1.SnapNearest;
		((HtSteelViewport3D)p7NMRznrUB4).SnapCenter = htSteelWorkspaceViewModel_1.SnapCenter;
		((HtSteelViewport3D)p7NMRznrUB4).OrthoMode = htSteelWorkspaceViewModel_1.OrthoMode;
		((HtSteelViewport3D)p7NMRznrUB4).SelectionMode = htSteelWorkspaceViewModel_1.SelectionMode;
		((HtSteelViewport3D)p7NMRznrUB4).WorkPlaneZ = htSteelWorkspaceViewModel_1.WorkPlaneZ;
		lmDMJnLKpXM.PropertyChanged += VtdMPtau52Y;
		lmDMJnLKpXM.ModelChanged += b1GMPzrX3Ps;
		lmDMJnLKpXM.ViewFilterChanged += Aa7MPdvq08i;
		lmDMJnLKpXM.SelectionRequested += TRDMRVjE3Dk;
		lmDMJnLKpXM.DrawingSheetChanged += nLrMPpaHJH0;
		((HtSteelViewport3D)p7NMRznrUB4).SelectionChanged += uQbMRnhupbL;
		((HtSteelViewport3D)p7NMRznrUB4).EdgesUpdated += co5MRs9TitB;
		((HtSteelViewport3D)p7NMRznrUB4).ViewChanged += q2dMRHG5jfL;
		((HtSteelViewport3D)p7NMRznrUB4).ToolPromptChanged += X4iMRUcm0N1;
		((HtSteelViewport3D)p7NMRznrUB4).ContextRequested += E7NMRLb6fV2;
		((DrawingSheetCanvas)e5aMJV2t55U).TagsMoved += tJDMRCZiW4m;
		((DrawingSheetCanvas)e5aMJV2t55U).TagAnchorMoved += QpMMRixVe6f;
		((DrawingSheetCanvas)e5aMJV2t55U).DimsMoved += Sp8MRe1ItTl;
		((DrawingSheetCanvas)e5aMJV2t55U).BlockMoved += S6NMRlc48sr;
		((DrawingSheetCanvas)e5aMJV2t55U).ManualDimsAdded += peLMRMb9BE8;
		((DrawingSheetCanvas)e5aMJV2t55U).ManualTagAdded += CwxMR9Rlqh8;
		((DrawingSheetCanvas)e5aMJV2t55U).SectionCutAdded += nuGMRxJmw0W;
		((DrawingSheetCanvas)e5aMJV2t55U).SectionLine2PtAdded += StbMRmQGh63;
		((DrawingSheetCanvas)e5aMJV2t55U).DetailCalloutAdded += fPOMRj20pLn;
		((DrawingSheetCanvas)e5aMJV2t55U).LevelMarkAdded += gL6MRNfPCw2;
		((DrawingSheetCanvas)e5aMJV2t55U).TextNoteAdded += cbjMRcF7xhn;
		((DrawingSheetCanvas)e5aMJV2t55U).SelectionChanged += VxPMRTZdJHo;
		((DrawingSheetCanvas)e5aMJV2t55U).DimTextEditRequested += NVxMR3w53WY;
		((DrawingSheetCanvas)e5aMJV2t55U).TagTextEditRequested += x38MRZKBk0n;
		((DrawingSheetCanvas)e5aMJV2t55U).DeleteRequested += hxOMRPwIYtl;
		((DrawingSheetCanvas)e5aMJV2t55U).ContextRequested += YOmMRJXG2Fl;
		((DrawingSheetCanvas)e5aMJV2t55U).HostPartHighlighted += FEjMRRMj1AD;
		((UIElement)rpPMRti6lG8).PreviewKeyDown += Window_PreviewKeyDown;
		((Window)rpPMRti6lG8).Closing += PxpMPYkN5Gj;
		WARhhl2vhMp();
		((HtSteelViewport3D)p7NMRznrUB4).Qe5MDaub39K(lmDMJnLKpXM.cpSMiccbyAV(), false);
		((HtSteelViewport3D)p7NMRznrUB4).WWsMDKZoviY(lmDMJnLKpXM.Model, true);
		lmDMJnLKpXM.ViewName = ((HtSteelViewport3D)p7NMRznrUB4).ViewName;
	}

	public void boTMPFCJdkV()
	{
		lmDMJnLKpXM.PropertyChanged -= VtdMPtau52Y;
		lmDMJnLKpXM.ModelChanged -= b1GMPzrX3Ps;
		lmDMJnLKpXM.ViewFilterChanged -= Aa7MPdvq08i;
		lmDMJnLKpXM.SelectionRequested -= TRDMRVjE3Dk;
		lmDMJnLKpXM.DrawingSheetChanged -= nLrMPpaHJH0;
		((HtSteelViewport3D)p7NMRznrUB4).SelectionChanged -= uQbMRnhupbL;
		((HtSteelViewport3D)p7NMRznrUB4).EdgesUpdated -= co5MRs9TitB;
		((HtSteelViewport3D)p7NMRznrUB4).ViewChanged -= q2dMRHG5jfL;
		((HtSteelViewport3D)p7NMRznrUB4).ToolPromptChanged -= X4iMRUcm0N1;
		((HtSteelViewport3D)p7NMRznrUB4).ContextRequested -= E7NMRLb6fV2;
		((DrawingSheetCanvas)e5aMJV2t55U).TagsMoved -= tJDMRCZiW4m;
		((DrawingSheetCanvas)e5aMJV2t55U).TagAnchorMoved -= QpMMRixVe6f;
		((DrawingSheetCanvas)e5aMJV2t55U).DimsMoved -= Sp8MRe1ItTl;
		((DrawingSheetCanvas)e5aMJV2t55U).BlockMoved -= S6NMRlc48sr;
		((DrawingSheetCanvas)e5aMJV2t55U).ManualDimsAdded -= peLMRMb9BE8;
		((DrawingSheetCanvas)e5aMJV2t55U).ManualTagAdded -= CwxMR9Rlqh8;
		((DrawingSheetCanvas)e5aMJV2t55U).SectionCutAdded -= nuGMRxJmw0W;
		((DrawingSheetCanvas)e5aMJV2t55U).SectionLine2PtAdded -= StbMRmQGh63;
		((DrawingSheetCanvas)e5aMJV2t55U).DetailCalloutAdded -= fPOMRj20pLn;
		((DrawingSheetCanvas)e5aMJV2t55U).LevelMarkAdded -= gL6MRNfPCw2;
		((DrawingSheetCanvas)e5aMJV2t55U).TextNoteAdded -= cbjMRcF7xhn;
		((DrawingSheetCanvas)e5aMJV2t55U).SelectionChanged -= VxPMRTZdJHo;
		((DrawingSheetCanvas)e5aMJV2t55U).DimTextEditRequested -= NVxMR3w53WY;
		((DrawingSheetCanvas)e5aMJV2t55U).TagTextEditRequested -= x38MRZKBk0n;
		((DrawingSheetCanvas)e5aMJV2t55U).DeleteRequested -= hxOMRPwIYtl;
		((DrawingSheetCanvas)e5aMJV2t55U).ContextRequested -= YOmMRJXG2Fl;
		((DrawingSheetCanvas)e5aMJV2t55U).HostPartHighlighted -= FEjMRRMj1AD;
		((UIElement)rpPMRti6lG8).PreviewKeyDown -= Window_PreviewKeyDown;
		((Window)rpPMRti6lG8).Closing -= PxpMPYkN5Gj;
		if (lmDMJnLKpXM.Host == this)
		{
			lmDMJnLKpXM.Host = null;
		}
	}

	private void PxpMPYkN5Gj(object? sender, CancelEventArgs e)
	{
		lmDMJnLKpXM.t2qMiXaonOe();
	}

	private void Aa7MPdvq08i(ModelSliceFilter modelSliceFilter_0)
	{
		((HtSteelViewport3D)p7NMRznrUB4).Qe5MDaub39K(modelSliceFilter_0, false);
	}

	private void nLrMPpaHJH0(ShopDrawingSheet? shopDrawingSheet_0)
	{
		((DrawingSheetCanvas)e5aMJV2t55U).jC5TLyVUq44(shopDrawingSheet_0?.Page, true);
		WARhhl2vhMp();
	}

	public void n1IhG5Joncu(string string_0)
	{
		((HtSteelViewport3D)p7NMRznrUB4).IUqMDABeYUo(string_0);
	}

	public void w6yhhLv3RkF()
	{
		if (lmDMJnLKpXM.ShowDrawing2DCanvas)
		{
			((DrawingSheetCanvas)e5aMJV2t55U).jC5TLyVUq44(lmDMJnLKpXM.SelectedDrawingSheet?.Page, true);
		}
		else
		{
			((HtSteelViewport3D)p7NMRznrUB4).LcGMD4eD3U9();
		}
	}

	public void IjUhhC1jIic()
	{
		((HtSteelViewport3D)p7NMRznrUB4).PFHMDop5b8F();
	}

	public void eJuhhiRuQTQ(string string_0)
	{
		if (!lmDMJnLKpXM.IsModeDraw)
		{
			lmDMJnLKpXM.WorkspaceMode = "draw";
		}
		lmDMJnLKpXM.IsPreviewingDrawing2D = true;
		switch ((string_0 ?? "select").ToLowerInvariant())
		{
		default:
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.Select;
			lmDMJnLKpXM.StatusText = "Chế độ Chọn / Kéo 2D: Click chọn Dim / Nhãn (Tự động sáng Vàng cấu kiện Host); Kéo khung xanh để dời View trong Sheet; Phím Delete để xoá.";
			break;
		case "level":
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.LevelMark;
			lmDMJnLKpXM.StatusText = "Đặt Ký hiệu Cao độ 2D (Level Marker): Click vào cao độ cần ghi chú trên mặt đứng / mặt cắt.";
			break;
		case "dimh":
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.DimH;
			lmDMJnLKpXM.StatusText = "Thêm Dim ngang: Click điểm 1 -> Click điểm 2 -> Click đặt vị trí đường Dim (Click tiếp để nối chuỗi, Esc kết thúc).";
			break;
		case "delete":
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.DeleteAnn;
			lmDMJnLKpXM.StatusText = "Chế độ Click để Xoá: Click trực tiếp vào bất kỳ đường Dim hoặc Nhãn Tag nào trên bản vẽ để xoá ngay (Esc kết thúc).";
			break;
		case "tagweld":
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.TagWeld;
			lmDMJnLKpXM.StatusText = "Gắn ký hiệu đường hàn: Click điểm mũi tên tại vị trí hàn -> Click đặt nhánh ngang ký hiệu hàn.";
			break;
		case "text":
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.TextNote;
			lmDMJnLKpXM.StatusText = "Chèn Chữ Ghi chú 2D (Text Note): Click vị trí đặt chữ trên bản vẽ.";
			break;
		case "section":
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.Section2Pt;
			lmDMJnLKpXM.StatusText = "Vẽ Mặt cắt 2 điểm + Hướng nhìn: Click Điểm 1 -> Click Điểm 2 (phương mặt cắt) -> Click Điểm 3 (chọn hướng nhìn & độ sâu vùng cắt).";
			break;
		case "dimv":
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.DimV;
			lmDMJnLKpXM.StatusText = "Thêm Dim dọc: Click điểm 1 -> Click điểm 2 -> Click đặt vị trí đường Dim (Click tiếp để nối chuỗi, Esc kết thúc).";
			break;
		case "tagpart":
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.TagPlate;
			lmDMJnLKpXM.StatusText = "Gắn Tag cấu kiện / bản mã: Click điểm mũi tên vào cấu kiện -> Click đặt vị trí nhãn (Tự động trích xuất Mark & Tiết diện).";
			break;
		case "detail":
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.DetailCircle;
			lmDMJnLKpXM.StatusText = "Vẽ Vòng tròn Trích Chi tiết (Detail Callout): Click tâm vùng trích -> Click điểm bán kính vòng tròn trích.";
			break;
		case "dima":
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.DimAligned;
			lmDMJnLKpXM.StatusText = "Thêm Dim xiên song song cạnh: Click điểm 1 -> Click điểm 2 -> Click đặt khoảng offset đường Dim (Esc kết thúc).";
			break;
		}
		((UIElement)e5aMJV2t55U).Focus();
	}

	public void LTAhhetewYZ(string string_0)
	{
		IReadOnlyList<SheetAnnotationLayer> selectedAnnotations = ((DrawingSheetCanvas)e5aMJV2t55U).SelectedAnnotations;
		if (selectedAnnotations.Count < 2)
		{
			lmDMJnLKpXM.StatusText = "Hãy giữ Shift + Click hoặc quét khung chọn từ 2 Nhãn Tag / Đường Dim trở lên trước khi bấm Căn hàng.";
			return;
		}
		((DrawingSheetCanvas)e5aMJV2t55U).YFsTLFUR06R(string_0);
		lmDMJnLKpXM.StatusText = "Đã căn hàng " + selectedAnnotations.Count + " đối tượng 2D theo chế độ [" + string_0 + "].";
	}

	public void WARhhl2vhMp()
	{
		((DrawingSheetCanvas)e5aMJV2t55U).ShowLayerVisible = lmDMJnLKpXM.Show2DLayerVisible;
		((DrawingSheetCanvas)e5aMJV2t55U).ShowLayerHidden = lmDMJnLKpXM.Show2DLayerHidden;
		((DrawingSheetCanvas)e5aMJV2t55U).ShowLayerCenter = lmDMJnLKpXM.Show2DLayerCenter;
		((DrawingSheetCanvas)e5aMJV2t55U).ShowLayerDims = lmDMJnLKpXM.Show2DLayerDims;
		((DrawingSheetCanvas)e5aMJV2t55U).ShowLayerTags = lmDMJnLKpXM.Show2DLayerTags;
		((DrawingSheetCanvas)e5aMJV2t55U).ShowLayerHoles = lmDMJnLKpXM.Show2DLayerHoles;
		((DrawingSheetCanvas)e5aMJV2t55U).ShowViewFrames = lmDMJnLKpXM.Show2DViewFrames;
		((DrawingSheetCanvas)e5aMJV2t55U).ShowSolidFill2D = false;
		((DrawingSheetCanvas)e5aMJV2t55U).BoltSymbolStyle = lmDMJnLKpXM.BoltSymbolStyle2D;
		((DrawingSheetCanvas)e5aMJV2t55U).HoleCrossOvershoot = lmDMJnLKpXM.HoleCrossOvershoot2D;
		((DrawingSheetCanvas)e5aMJV2t55U).DimTickStyle = lmDMJnLKpXM.DimTickStyle2D;
		((DrawingSheetCanvas)e5aMJV2t55U).TagFrameStyle = lmDMJnLKpXM.TagFrameStyle2D;
		((DrawingSheetCanvas)e5aMJV2t55U).TextScaleFactor = lmDMJnLKpXM.TextScaleFactor2D;
		((DrawingSheetCanvas)e5aMJV2t55U).Snap2DEnd = lmDMJnLKpXM.Snap2DEnd;
		((DrawingSheetCanvas)e5aMJV2t55U).Snap2DMid = lmDMJnLKpXM.Snap2DMid;
		((DrawingSheetCanvas)e5aMJV2t55U).Snap2DCenter = lmDMJnLKpXM.Snap2DCenter;
		((DrawingSheetCanvas)e5aMJV2t55U).Snap2DGrid = lmDMJnLKpXM.Snap2DGrid;
		((UIElement)e5aMJV2t55U).InvalidateVisual();
	}

	public void EUehhMsKux5(string string_0)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SheetAnnotationLayer> selectedAnnotations = ((DrawingSheetCanvas)e5aMJV2t55U).SelectedAnnotations;
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (selectedAnnotations.Count == 0 || drawingSheetPage == null || string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		string text = string_0.Trim();
		foreach (SheetAnnotationLayer item in selectedAnnotations)
		{
			if (item.Kind != AnnItemKind.Dim || item.Dim == null)
			{
				DrawingSheetLayoutEngine.SFlTZRbZO0M(drawingSheetPage, (string)(object)item, new Point(item.funT3Mrd7wt, item.jSgT39QiJI4), item.Box.Left, item.Box.Top, text);
			}
			else
			{
				item.Dim.Text = text;
			}
		}
		((UIElement)e5aMJV2t55U).InvalidateVisual();
		lmDMJnLKpXM.StatusText = "Đã cập nhật nội dung ghi chú 2D thành: " + text;
	}

	public void c0shh98BLIb()
	{
		IReadOnlyList<SheetAnnotationLayer> selectedAnnotations = ((DrawingSheetCanvas)e5aMJV2t55U).SelectedAnnotations;
		if (selectedAnnotations.Count != 0)
		{
			SheetAnnotationLayer sheetAnnotationLayer2 = selectedAnnotations[0];
			if (sheetAnnotationLayer2.Kind != AnnItemKind.Dim)
			{
				x38MRZKBk0n(sheetAnnotationLayer2);
			}
			else
			{
				NVxMR3w53WY(sheetAnnotationLayer2);
			}
		}
		else
		{
			lmDMJnLKpXM.StatusText = "Hãy click chọn một đường Dim hoặc Nhãn Tag trên bản vẽ 2D trước khi bấm 'Sửa chữ' (hoặc Double-click trực tiếp).";
		}
	}

	public void idBhhxr8874()
	{
		List<SheetAnnotationLayer> list = ((DrawingSheetCanvas)e5aMJV2t55U).SelectedAnnotations.ToList();
		if (list.Count > 0)
		{
			hxOMRPwIYtl(list);
			((DrawingSheetCanvas)e5aMJV2t55U).swxTLS5MjBf();
		}
		else if (((DrawingSheetCanvas)e5aMJV2t55U).Mode == DrawEditMode.DeleteAnn)
		{
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.Select;
			lmDMJnLKpXM.Active2DTool = "select";
			lmDMJnLKpXM.StatusText = "Đã tắt chế độ Click xoá — quay về chế độ Chọn / Kéo 2D.";
		}
		else
		{
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.DeleteAnn;
			lmDMJnLKpXM.Active2DTool = "delete";
			lmDMJnLKpXM.StatusText = "Chế độ Click để Xoá: Hãy click trực tiếp vào bất kỳ đường Dim hoặc Nhãn Tag nào trên bản vẽ để xoá ngay (Esc để thoát).";
		}
	}

	public void zMChhmwWfjt()
	{
		if (lmDMJnLKpXM.ShowDrawing2DCanvas)
		{
			lmDMJnLKpXM.Active2DTool = "section";
			eJuhhiRuQTQ("section");
			return;
		}
		((HtSteelViewport3D)p7NMRznrUB4).QYeMb7WvRTT("Cắt Mặt cắt 2 điểm: Chọn Điểm 1 của đường cắt trên 3D (Esc để huỷ)", "Cắt Mặt cắt 2 điểm: Chọn Điểm 2 xác định phương mặt cắt", (Action<V3, V3>)((V3 v3_0, V3 v3_1) =>
		{
			double num = v3_1.X - v3_0.X;
			double num2 = v3_1.Y - v3_0.Y;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (num3 >= 50.0)
			{
				double nx = (0.0 - num2) / num3;
				double ny = num / num3;
				((HtSteelViewport3D)p7NMRznrUB4).dvoMb1VOdTH("Cắt Mặt cắt 2 điểm: Chọn Điểm 3 về phía hướng nhìn mặt cắt (xác định hướng nhìn & chiều sâu vùng cắt)", (Action<V3>)((V3 p3) =>
				{
					double num4 = (p3.X - v3_0.X) * nx + (p3.Y - v3_0.Y) * ny;
					int num5 = ((!(num4 < 0.0)) ? 1 : (-1));
					double num6 = nx * (double)num5;
					double num7 = ny * (double)num5;
					double double_ = Math.Max(800.0, Math.Round(Math.Abs(num4) / 50.0) * 50.0);
					lmDMJnLKpXM.Fk9Mi3GBJST(v3_0.X, v3_0.Y, v3_1.X, v3_1.Y, num6, num7, -350.0, double_);
					double double_2 = Math.Atan2(0.0 - num7, 0.0 - num6) * 180.0 / Math.PI;
					((HtSteelViewport3D)p7NMRznrUB4).xKQMDFGj4Af(double_2, 0.0, "Mặt cắt 2 điểm");
				}));
			}
			else
			{
				lmDMJnLKpXM.StatusText = "Hai điểm mặt cắt quá gần nhau.";
			}
		}));
	}

	public void esKhhsykV9X()
	{
		if (!lmDMJnLKpXM.HasSelection)
		{
			lmDMJnLKpXM.StatusText = "Chọn cấu kiện để ẩn.";
			return;
		}
		((HtSteelViewport3D)p7NMRznrUB4).x3OMb2AnrTU((IEnumerable<string>)lmDMJnLKpXM.Selection.ToList());
		lmDMJnLKpXM.StatusText = "Đã ẩn " + lmDMJnLKpXM.Selection.Count + " cấu kiện (Shift+H để hiện lại).";
	}

	public void oCLhhH4TIo7()
	{
		if (lmDMJnLKpXM.HasSelection)
		{
			((HtSteelViewport3D)p7NMRznrUB4).DuTMbfgCk95((IEnumerable<string>)lmDMJnLKpXM.Selection.ToList());
			lmDMJnLKpXM.StatusText = "Chỉ hiện " + lmDMJnLKpXM.Selection.Count + " cấu kiện.";
		}
		else
		{
			lmDMJnLKpXM.StatusText = "Chọn cấu kiện để chỉ hiện.";
		}
	}

	public void dl9hhUqvsXd()
	{
		((HtSteelViewport3D)p7NMRznrUB4).zpjMbIjXmCD();
		lmDMJnLKpXM.StatusText = "Hiện tất cả cấu kiện.";
	}

	public void yIJhGuiKTge(bool bool_1)
	{
		if (!lmDMJnLKpXM.HasSelection)
		{
			lmDMJnLKpXM.StatusText = "Chọn cấu kiện trước khi " + ((!bool_1) ? "di chuyển." : "sao chép.");
			return;
		}
		string text = (bool_1 ? "Sao chép" : "Di chuyển");
		((HtSteelViewport3D)p7NMRznrUB4).QYeMb7WvRTT(text + ": chọn điểm gốc (Esc để huỷ)", text + ": chọn điểm đích", (Action<V3, V3>)((V3 a, V3 b) =>
		{
			double double_ = b.X - a.X;
			double double_2 = b.Y - a.Y;
			double double_3 = b.Z - a.Z;
			if (bool_1)
			{
				lmDMJnLKpXM.LKqMC0m9F1e(double_, double_2, double_3, 1);
			}
			else
			{
				lmDMJnLKpXM.r7rMCXhVnTr(double_, double_2, double_3);
			}
		}));
	}

	public void O2bhG1D376Y()
	{
		if (lmDMJnLKpXM.HasSelection)
		{
			((HtSteelViewport3D)p7NMRznrUB4).dvoMb1VOdTH("Kéo đầu thanh: chọn điểm đích trên canvas (Esc để huỷ)", (Action<V3>)((V3 v3_0) =>
			{
				lmDMJnLKpXM.CtxMCfjuBcu(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z));
			}));
		}
		else
		{
			lmDMJnLKpXM.StatusText = "Chọn cấu kiện trước khi kéo đầu.";
		}
	}

	public void dHGhG7yoOd5()
	{
		if (!lmDMJnLKpXM.HasSelection)
		{
			lmDMJnLKpXM.StatusText = "Chọn cấu kiện trước khi cắt.";
			return;
		}
		((HtSteelViewport3D)p7NMRznrUB4).dvoMb1VOdTH("Cắt thanh: chọn điểm cắt trên thân thanh (Esc để huỷ)", (Action<V3>)((V3 v3_0) =>
		{
			lmDMJnLKpXM.SplitAtPoint(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z));
		}));
	}

	public void V36hGkhVaU3()
	{
		((HtSteelViewport3D)p7NMRznrUB4).j6CMbux9rRu("Kéo khớp tới thanh biên (Trim/Extend): Bước 1 — Click chọn Thanh cần kéo/cắt (Esc để kết thúc)", "Kéo khớp tới thanh biên (Trim/Extend): Bước 2 — Click chọn Thanh làm biên giới hạn (Cột/Kèo/Dầm)", false, (Action<string, string?>)((string string_0, string? boundaryId) =>
		{
			lmDMJnLKpXM.q5GMCd0G31M(string_0, boundaryId);
			V36hGkhVaU3();
		}));
	}

	public void WXahGApvX8D()
	{
		((HtSteelViewport3D)p7NMRznrUB4).QYeMb7WvRTT("Đường tham chiếu vẽ tạm (Q): chấm Điểm 1 trên lưới / cao trình / cấu kiện (Esc để kết thúc)", "Đường tham chiếu vẽ tạm (Q): chấm Điểm 2 (hoặc nhập khoảng cách L / tọa độ @dX,dY,dZ)", (Action<V3, V3>)((V3 v3_0, V3 v3_1) =>
		{
			lmDMJnLKpXM.gmjMin9iv76(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z));
			WXahGApvX8D();
		}));
	}

	public void FIBhGFSqqJF()
	{
		double double_ = Math.Max(0.0, lmDMJnLKpXM.ParsedConstructionOffsetMm);
		((HtSteelViewport3D)p7NMRznrUB4).By0Mb8uWkHv(double_, (Action<HtPoint3, HtPoint3, HtPoint3>)((HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, HtPoint3 htPoint3_2) =>
		{
			lmDMJnLKpXM.ao8MisvuZmi(htPoint3_0, htPoint3_1, htPoint3_2);
			FIBhGFSqqJF();
		}));
	}

	public void XMChGYyMxyg()
	{
		((HtSteelViewport3D)p7NMRznrUB4).QYeMb7WvRTT("Vòng tròn tham chiếu vẽ tạm: chấm Tâm vòng tròn (Esc để kết thúc)", "Vòng tròn tham chiếu vẽ tạm: chấm Điểm xác định bán kính R (hoặc nhập bán kính vào ô Tọa độ)", (Action<V3, V3>)((V3 v3_0, V3 v3_1) =>
		{
			lmDMJnLKpXM.MRWMiH7lDrM(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z), ((HtSteelViewport3D)p7NMRznrUB4).HCnMbSovo6h());
			XMChGYyMxyg();
		}));
	}

	public void yDuhGdrTCRF()
	{
		((HtSteelViewport3D)p7NMRznrUB4).z5XMbWTh0Th((Action<string>)((string string_0) =>
		{
			lmDMJnLKpXM.UtqMiUKdMpj(string_0);
		}));
	}

	public void cmyhGO3MLSl()
	{
		((HtSteelViewport3D)p7NMRznrUB4).dvoMb1VOdTH("Dựng Cột Tekla: chấm điểm chân cột trên giao lưới / cao trình (hoặc nhập X,Y,Z · Esc để kết thúc)", (Action<V3>)((V3 v3_0) =>
		{
			lmDMJnLKpXM.uX7MCg2vhEP(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z));
			cmyhGO3MLSl();
		}));
	}

	public void ApKhGqrN6k6()
	{
		CodeDisplayItem? selectedManualRoleOption = lmDMJnLKpXM.SelectedManualRoleOption;
		object obj;
		if (selectedManualRoleOption != null)
		{
			obj = selectedManualRoleOption.Code;
			if (obj != null)
			{
				goto IL_0021;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Beam";
		goto IL_0021;
		IL_0021:
		string text = PartRoleDisplay.Display(obj);
		((HtSteelViewport3D)p7NMRznrUB4).QYeMb7WvRTT("Dựng " + text + " (2 điểm): chấm Điểm đầu trên lưới / đầu cột / cao trình (Esc để kết thúc)", "Dựng " + text + " (2 điểm): chấm Điểm cuối (hoặc nhập @dX,dY,dZ)", (Action<V3, V3>)((V3 v3_0, V3 v3_1) =>
		{
			lmDMJnLKpXM.qJZMCaBo2CA(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z));
			ApKhGqrN6k6();
		}));
	}

	public void f36hGgEJaWe()
	{
		((HtSteelViewport3D)p7NMRznrUB4).QYeMb7WvRTT("Dựng Kèo 2 mái qua 2 cột: chấm Đỉnh cột Trái (Esc để kết thúc)", "Dựng Kèo 2 mái qua 2 cột: chấm Đỉnh cột Phải (tự tính đỉnh mái & gắn liên kết)", (Action<V3, V3>)((V3 v3_0, V3 v3_1) =>
		{
			lmDMJnLKpXM.Q5kMCKktVLQ(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z));
			f36hGgEJaWe();
		}));
	}

	public void cTPhGaXjpjV()
	{
		((HtSteelViewport3D)p7NMRznrUB4).j6CMbux9rRu("Rải dãy Xà gồ tự động: Click chọn Kèo / Cột thứ 1 (Esc để kết thúc)", "Rải dãy Xà gồ tự động: Click chọn Kèo / Cột thứ 2 (cùng phía mái hoặc vách)", false, (Action<string, string?>)((string string_0, string? idB) =>
		{
			if (!string.IsNullOrEmpty(string_0) && !string.IsNullOrEmpty(idB))
			{
				lmDMJnLKpXM.EqUMCEpKVue(string_0, idB);
				cTPhGaXjpjV();
			}
		}));
	}

	public void fd6hGKXiKVU()
	{
		((HtSteelViewport3D)p7NMRznrUB4).QYeMb7WvRTT("Dựng Giằng chữ X: chấm Góc thứ 1 của ô giằng (Chân cột 1 / Nút kèo 1 · Esc để kết thúc)", "Dựng Giằng chữ X: chấm Góc chéo đối diện của ô giằng (Đỉnh cột 2 / Nút kèo 2)", (Action<V3, V3>)((V3 v3_0, V3 v3_1) =>
		{
			lmDMJnLKpXM.yilMC4Dk9Uy(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z));
			fd6hGKXiKVU();
		}));
	}

	public void upAhGE8AHub()
	{
		((HtSteelViewport3D)p7NMRznrUB4).QYeMb7WvRTT("Vẽ Bản mã 3D mới: chọn điểm đầu (Esc để huỷ)", "Vẽ Bản mã 3D mới: chọn điểm cuối", (Action<V3, V3>)((V3 v3_0, V3 v3_1) =>
		{
			lmDMJnLKpXM.fQMMilW8Pfs(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z));
		}));
	}

	public void IA8hG4SRJyI()
	{
		ConnectionSample? selectedConnectionSample = lmDMJnLKpXM.SelectedConnectionSample;
		object obj;
		if (selectedConnectionSample == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedConnectionSample.DisplayText;
			if (obj != null)
			{
				goto IL_0021;
			}
		}
		obj = "Mẫu liên kết đang chọn";
		goto IL_0021;
		IL_0021:
		string text = (string)obj;
		((HtSteelViewport3D)p7NMRznrUB4).dvoMb1VOdTH("Gắn [" + text + "]: chấm vào nút giao / đầu thanh trên 3D (Esc để huỷ)", (Action<V3>)((V3 v3_0) =>
		{
			lmDMJnLKpXM.EZpMiMkvCtY(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z));
		}));
	}

	public void nGDhGoCJkED()
	{
		CodeDisplayItem? selectedManualConnectionOption = lmDMJnLKpXM.SelectedManualConnectionOption;
		object obj;
		if (selectedManualConnectionOption != null)
		{
			obj = selectedManualConnectionOption.Code;
			if (obj != null)
			{
				goto IL_0016;
			}
		}
		else
		{
			obj = null;
		}
		obj = "AUTO";
		goto IL_0016;
		IL_0042:
		object obj2;
		string text = (string)obj2;
		bool bool_ = string.Equals((string?)obj, "PEB_BASE_PLATE", StringComparison.OrdinalIgnoreCase);
		((HtSteelViewport3D)p7NMRznrUB4).j6CMbux9rRu("Gắn [" + text + "]: Bước 1 — Click chọn Cấu kiện CHÍNH (vd: Cột hoặc Kèo 1 · Esc để kết thúc)", "Gắn [" + text + "]: Bước 2 — Click chọn Cấu kiện PHỤ (vd: Kèo 2 / Xà gồ / Thanh giằng)", bool_, (Action<string, string?>)((string string_0, string? p2) =>
		{
			lmDMJnLKpXM.D4vMCoh5Isr(string_0, p2);
			nGDhGoCJkED();
		}));
		return;
		IL_0016:
		CodeDisplayItem? selectedManualConnectionOption2 = lmDMJnLKpXM.SelectedManualConnectionOption;
		if (selectedManualConnectionOption2 != null)
		{
			obj2 = selectedManualConnectionOption2.DisplayName;
			if (obj2 != null)
			{
				goto IL_0042;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "Liên kết thủ công";
		goto IL_0042;
	}

	public bool h6qhGtSIFiU(double double_0, double double_1, double double_2, bool bool_1)
	{
		return ((HtSteelViewport3D)p7NMRznrUB4).BPDMbOF4ofh(new V3(double_0, double_1, double_2), bool_1);
	}

	public bool mAKhGzMNWGy(double double_0)
	{
		return ((HtSteelViewport3D)p7NMRznrUB4).RaUMbqhM2Tp(double_0);
	}

	public HtPoint3 Y38hhVhX4kc()
	{
		return ((HtSteelViewport3D)p7NMRznrUB4).HCnMbSovo6h();
	}

	public void sjAhGp3iPbY()
	{
		if (lmDMJnLKpXM.SelectedComponent == null)
		{
			lmDMJnLKpXM.StatusText = "Hãy click chọn 1 liên kết nguồn trước khi chạy lệnh MA Sao chép.";
			return;
		}
		string name = lmDMJnLKpXM.SelectedComponent.Name;
		((HtSteelViewport3D)p7NMRznrUB4).zMlMb55XUkB(name, (Action<List<string>>)((List<string> list_0) =>
		{
			lmDMJnLKpXM.lm8MCDy1aK4(list_0);
		}));
	}

	public void nEGhhnI9XbY(string string_0)
	{
		double spanMm = lmDMJnLKpXM.SpanMm;
		double eaveHeightMm = lmDMJnLKpXM.EaveHeightMm;
		double num = lmDMJnLKpXM.RoofPitchPercent / 100.0;
		double num2 = spanMm * 0.5;
		double num3 = eaveHeightMm + num2 * num;
		double num4 = Math.Round(num2 * 0.28 / 50.0) * 50.0;
		double num5 = eaveHeightMm + num4 * num;
		switch ((string_0 ?? "eave").ToLowerInvariant())
		{
		case "base":
			((HtSteelViewport3D)p7NMRznrUB4).JrMMDkvthRE(new V3(300.0, 0.0, 150.0), 2200.0, (double?)(-55.0), (double?)22.0);
			lmDMJnLKpXM.StatusText = "Đang soi cận cảnh 3D: Liên kết Chân Cột (Bản đế PL25 + Sườn ST-BP + 6 Bu lông neo M24).";
			break;
		case "splice":
			((HtSteelViewport3D)p7NMRznrUB4).JrMMDkvthRE(new V3(num4, 0.0, num5 - 220.0), 2100.0, (double?)(-62.0), (double?)18.0);
			lmDMJnLKpXM.StatusText = "Đang soi cận cảnh 3D: Mối nối Kèo K1-K2 (2 Mặt bích PL20 + 8 Bu lông M20).";
			break;
		default:
			((HtSteelViewport3D)p7NMRznrUB4).JrMMDkvthRE(new V3(450.0, 0.0, eaveHeightMm - 380.0), 2600.0, (double?)(-58.0), (double?)20.0);
			lmDMJnLKpXM.StatusText = "Đang soi cận cảnh 3D: Nách Khung Cột-Kèo (Nắp cột + Bản bích PL24 + Sườn ngang/chéo + 10 Bu lông M24).";
			break;
		case "apex":
			((HtSteelViewport3D)p7NMRznrUB4).JrMMDkvthRE(new V3(num2, 0.0, num3 - 320.0), 2400.0, (double?)(-62.0), (double?)18.0);
			lmDMJnLKpXM.StatusText = "Đang soi cận cảnh 3D: Liên kết Đỉnh Kèo 2 Mái (2 Mặt bích PL22 + Sườn đỉnh + 8 Bu lông M22).";
			break;
		case "girt":
			((HtSteelViewport3D)p7NMRznrUB4).JrMMDkvthRE(new V3(0.0, 0.0, 2200.0), 1500.0, (double?)(-48.0), (double?)20.0);
			lmDMJnLKpXM.StatusText = "Đang soi cận cảnh 3D: Liên kết Con bọ Xà gồ tường C/Z (PL-BV + Sườn ST-BV + 2 Bu lông M12).";
			break;
		}
	}

	private void VtdMPtau52Y(object? sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		if (propertyName == null)
		{
			return;
		}
		switch (propertyName.Length)
		{
		case 18:
			if (propertyName == "ShowComponentCones")
			{
				((HtSteelViewport3D)p7NMRznrUB4).ShowComponentCones = lmDMJnLKpXM.ShowComponentCones;
			}
			break;
		case 12:
		case 14:
		case 15:
			break;
		case 9:
			switch (propertyName[4])
			{
			case 'M':
				if (propertyName == "ShowMarks")
				{
					((HtSteelViewport3D)p7NMRznrUB4).ShowMarks = lmDMJnLKpXM.ShowMarks;
				}
				break;
			case 'o':
				if (propertyName == "OrthoMode")
				{
					((HtSteelViewport3D)p7NMRznrUB4).OrthoMode = lmDMJnLKpXM.OrthoMode;
				}
				break;
			case 'E':
				if (propertyName == "ShowEdges")
				{
					((HtSteelViewport3D)p7NMRznrUB4).ShowEdges = lmDMJnLKpXM.ShowEdges;
				}
				break;
			case 'G':
				if (propertyName == "ShowGrids")
				{
					((HtSteelViewport3D)p7NMRznrUB4).ShowGrids = lmDMJnLKpXM.ShowGrids;
				}
				break;
			}
			break;
		case 10:
			switch (propertyName[0])
			{
			case 'W':
				if (propertyName == "WorkPlaneZ")
				{
					((HtSteelViewport3D)p7NMRznrUB4).WorkPlaneZ = lmDMJnLKpXM.WorkPlaneZ;
				}
				break;
			case 'S':
				if (propertyName == "SnapCenter")
				{
					((HtSteelViewport3D)p7NMRznrUB4).SnapCenter = lmDMJnLKpXM.SnapCenter;
				}
				break;
			}
			break;
		case 7:
			switch (propertyName[4])
			{
			case 'M':
				if (propertyName == "SnapMid")
				{
					((HtSteelViewport3D)p7NMRznrUB4).SnapMid = lmDMJnLKpXM.SnapMid;
				}
				break;
			case 'E':
				if (propertyName == "SnapEnd")
				{
					((HtSteelViewport3D)p7NMRznrUB4).SnapEnd = lmDMJnLKpXM.SnapEnd;
				}
				break;
			}
			break;
		case 11:
			if (propertyName == "SnapNearest")
			{
				((HtSteelViewport3D)p7NMRznrUB4).SnapNearest = lmDMJnLKpXM.SnapNearest;
			}
			break;
		case 17:
			if (propertyName == "SnapPerpendicular")
			{
				((HtSteelViewport3D)p7NMRznrUB4).SnapPerpendicular = lmDMJnLKpXM.SnapPerpendicular;
			}
			break;
		case 16:
			if (propertyName == "SnapIntersection")
			{
				((HtSteelViewport3D)p7NMRznrUB4).SnapIntersection = lmDMJnLKpXM.SnapIntersection;
			}
			break;
		case 13:
			if (propertyName == "SelectionMode")
			{
				((HtSteelViewport3D)p7NMRznrUB4).SelectionMode = lmDMJnLKpXM.SelectionMode;
			}
			break;
		case 8:
			if (propertyName == "SnapGrid")
			{
				((HtSteelViewport3D)p7NMRznrUB4).SnapGrid = lmDMJnLKpXM.SnapGrid;
			}
			break;
		}
	}

	private void b1GMPzrX3Ps(bool bool_1)
	{
		((HtSteelViewport3D)p7NMRznrUB4).WWsMDKZoviY(lmDMJnLKpXM.Model, bool_1);
		((HtSteelViewport3D)p7NMRznrUB4).k4dMDEoFeLs((IEnumerable<string>)lmDMJnLKpXM.Selection);
	}

	private void TRDMRVjE3Dk(IReadOnlyCollection<string> ireadOnlyCollection_0)
	{
		xOjMJsmjqpa = true;
		try
		{
			((HtSteelViewport3D)p7NMRznrUB4).k4dMDEoFeLs((IEnumerable<string>)ireadOnlyCollection_0);
		}
		finally
		{
			xOjMJsmjqpa = false;
		}
		lmDMJnLKpXM.C6RMC3gLnb8(ireadOnlyCollection_0);
	}

	private void uQbMRnhupbL(IReadOnlyCollection<string> ireadOnlyCollection_0)
	{
		if (!xOjMJsmjqpa)
		{
			lmDMJnLKpXM.C6RMC3gLnb8(ireadOnlyCollection_0);
		}
	}

	private void co5MRs9TitB()
	{
		lmDMJnLKpXM.EdgeInfo = "Nét cạnh " + ((HtSteelViewport3D)p7NMRznrUB4).LastEdgeMs + " ms";
	}

	private void q2dMRHG5jfL(string string_0)
	{
		lmDMJnLKpXM.ViewName = string_0;
	}

	private void X4iMRUcm0N1(string string_0)
	{
		lmDMJnLKpXM.StatusText = string_0;
	}

	private void E7NMRLb6fV2(Point point_0)
	{
		ContextMenu contextMenu = new ContextMenu();
		bool hasSelection = lmDMJnLKpXM.HasSelection;
		Add(contextMenu, "+ Vẽ Cột thép mới", "B", enabled: true, cmyhGO3MLSl);
		Add(contextMenu, "+ Vẽ Dầm / Kèo / Xà gồ / Giằng (2 điểm)", "G", enabled: true, ApKhGqrN6k6);
		Add(contextMenu, "+ Dựng Kèo 2 mái qua 2 cột", "R", enabled: true, f36hGgEJaWe);
		Add(contextMenu, "+ Rải dãy Xà gồ tự động (Chọn 2 Kèo/Cột)", "U", enabled: true, cTPhGaXjpjV);
		Add(contextMenu, "+ Dựng Giằng chữ X (Chọn 2 điểm chéo)", "D", enabled: true, fd6hGKXiKVU);
		Add(contextMenu, "+ Vẽ Bản mã 3D mới (2 điểm)", "P", enabled: true, upAhGE8AHub);
		Add(contextMenu, "+ Vẽ Đường tham chiếu tạm 2 điểm (Tekla)", "Q", enabled: true, WXahGApvX8D);
		Add(contextMenu, "+ Đường tham chiếu Song song (Offset)", "", enabled: true, FIBhGFSqqJF);
		Add(contextMenu, "+ Vòng tròn tham chiếu vẽ tạm", "", enabled: true, XMChGYyMxyg);
		Add(contextMenu, "Xoá tất cả Đường tham chiếu vẽ tạm", "", lmDMJnLKpXM.Model.ConstructionLines.Count > 0, () =>
		{
			lmDMJnLKpXM.o3AMiL9MJL9();
		});
		contextMenu.Items.Add(new Separator());
		Add(contextMenu, "+ Gắn Liên kết theo Cấu kiện (Chính -> Phụ)", "L", enabled: true, nGDhGoCJkED);
		Add(contextMenu, "+ Chấm điểm gắn Mẫu Liên kết 3D", "J", enabled: true, IA8hG4SRJyI);
		Add(contextMenu, "MA Sao chép thông số Liên kết đang chọn", "V", lmDMJnLKpXM.HasSelectedComponent, sjAhGp3iPbY);
		contextMenu.Items.Add(new Separator());
		Add(contextMenu, "Chế độ chọn: Đơn (Single Part)", "S", enabled: true, () =>
		{
			lmDMJnLKpXM.SelectionMode = "single";
		});
		Add(contextMenu, "Chế độ chọn: Liên kết (Component)", "", enabled: true, () =>
		{
			lmDMJnLKpXM.SelectionMode = "component";
		});
		Add(contextMenu, "Chế độ chọn: Tổ hợp hàn (Assembly)", "A", enabled: true, () =>
		{
			lmDMJnLKpXM.SelectionMode = "assembly";
		});
		Add(contextMenu, "Chế độ chọn: Khung ngang theo trục (Frame)", "T", enabled: true, () =>
		{
			lmDMJnLKpXM.SelectionMode = "frame";
		});
		contextMenu.Items.Add(new Separator());
		Add(contextMenu, "Di chuyển", "M", hasSelection, () =>
		{
			yIJhGuiKTge(bool_1: false);
		});
		Add(contextMenu, "Sao chép (Kèm Liên kết 3D)", "C", hasSelection, () =>
		{
			yIJhGuiKTge(bool_1: true);
		});
		Add(contextMenu, "Nhân bản Khung dọc các trục Y (Kèm Liên kết)", "", enabled: true, () =>
		{
			lmDMJnLKpXM.ReplicateAlongYGridsCommand.Execute(null);
		});
		Add(contextMenu, "Đối xứng qua tim nhà (Kèm Liên kết)", "", hasSelection, () =>
		{
			lmDMJnLKpXM.MirrorSelectionCommand.Execute(null);
		});
		Add(contextMenu, "Xoay +90 độ (Cột / Dầm đang chọn)", "", hasSelection, () =>
		{
			lmDMJnLKpXM.CWNMCwsWkWe();
		});
		Add(contextMenu, "Chuẩn phương chịu lực Cột (Cánh ngoài bám lưới)", "", enabled: true, () =>
		{
			lmDMJnLKpXM.tEjMCQsteL7();
		});
		Add(contextMenu, "Đảo chiều đầu-cuối (Đảo đầu vát)", "", hasSelection, () =>
		{
			lmDMJnLKpXM.FlipMemberDirectionCommand.Execute(null);
		});
		Add(contextMenu, "Kéo khớp tới thanh biên (Trim/Extend)", "W", enabled: true, V36hGkhVaU3);
		Add(contextMenu, "Kéo đầu tới điểm", "E", hasSelection, O2bhG1D376Y);
		Add(contextMenu, "Cắt thanh tại điểm", "X", hasSelection, dHGhG7yoOd5);
		Add(contextMenu, "Cắt đôi giữa thanh", "", hasSelection, () =>
		{
			lmDMJnLKpXM.XkPMCImeAPD();
		});
		Add(contextMenu, "Xoá", "Del", hasSelection, () =>
		{
			lmDMJnLKpXM.cxkMCrMG9yK();
		});
		contextMenu.Items.Add(new Separator());
		Add(contextMenu, "Soi cận cảnh: Nách khung Cột-Kèo", "", enabled: true, () =>
		{
			nEGhhnI9XbY("eave");
		});
		Add(contextMenu, "Soi cận cảnh: Đỉnh kèo 2 mái", "", enabled: true, () =>
		{
			nEGhhnI9XbY("apex");
		});
		Add(contextMenu, "Soi cận cảnh: Mối nối kèo K1-K2", "", enabled: true, () =>
		{
			nEGhhnI9XbY("splice");
		});
		Add(contextMenu, "Soi cận cảnh: Bản đế chân cột", "", enabled: true, () =>
		{
			nEGhhnI9XbY("base");
		});
		Add(contextMenu, "Soi cận cảnh: Con bọ xà gồ tường", "", enabled: true, () =>
		{
			nEGhhnI9XbY("girt");
		});
		contextMenu.Items.Add(new Separator());
		Add(contextMenu, "Ẩn", "H", hasSelection, esKhhsykV9X);
		Add(contextMenu, "Cô lập", "I", hasSelection, oCLhhH4TIo7);
		Add(contextMenu, "Hiện hết", "Shift+H", enabled: true, dl9hhUqvsXd);
		contextMenu.Items.Add(new Separator());
		Add(contextMenu, "Vừa chọn", "Shift+F", hasSelection, IjUhhC1jIic);
		Add(contextMenu, "Vừa hình", "F", enabled: true, w6yhhLv3RkF);
		contextMenu.PlacementTarget = (UIElement)p7NMRznrUB4;
		contextMenu.IsOpen = true;
	}

	private static void Add(ItemsControl menu, object header, string gesture, bool enabled, Action action)
	{
		MenuItem menuItem = new MenuItem
		{
			Header = header,
			InputGestureText = gesture,
			IsEnabled = enabled
		};
		menuItem.Click += (object sender, RoutedEventArgs e) =>
		{
			action();
		};
		menu.Items.Add(menuItem);
	}

	private void tJDMRCZiW4m(List<TagMoveOffset> list_0)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		double num = Math.Max(1.0, drawingSheetPage.FrameScale);
		foreach (TagMoveOffset lxhJEaD0Lj8 in list_0)
		{
			SheetAnnotationLayer sheetAnnotationLayer2 = drawingSheetPage.Annotations.FirstOrDefault((SheetAnnotationLayer a) => a.hwDT3L0Xrdm == lxhJEaD0Lj8.GBpTLTyVRYy && a.Key == lxhJEaD0Lj8.Key);
			if (sheetAnnotationLayer2 != null)
			{
				double double_ = sheetAnnotationLayer2.wwwT3eEkH4L + lxhJEaD0Lj8.Dx * num;
				double double_2 = sheetAnnotationLayer2.i9pT3lnsOQE + lxhJEaD0Lj8.Dy * num;
				DrawingSheetLayoutEngine.SFlTZRbZO0M(drawingSheetPage, (string)(object)sheetAnnotationLayer2, new Point(sheetAnnotationLayer2.funT3Mrd7wt, sheetAnnotationLayer2.jSgT39QiJI4), double_, double_2, sheetAnnotationLayer2.K8PT3NoDEmF?.Text);
			}
		}
		((UIElement)e5aMJV2t55U).InvalidateVisual();
		lmDMJnLKpXM.StatusText = "Đã di chuyển " + list_0.Count + " nhãn ghi chú trên bản vẽ 2D.";
	}

	private void QpMMRixVe6f(TagAnchorMove tagAnchorMove_0)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage != null && tagAnchorMove_0 != null)
		{
			double num = Math.Max(1.0, drawingSheetPage.FrameScale);
			SheetAnnotationLayer sheetAnnotationLayer2 = drawingSheetPage.Annotations.FirstOrDefault((SheetAnnotationLayer a) => a.hwDT3L0Xrdm == tagAnchorMove_0.m9MTLPyAsPi && a.Key == tagAnchorMove_0.Key);
			if (sheetAnnotationLayer2 != null)
			{
				double num2 = sheetAnnotationLayer2.wwwT3eEkH4L + tagAnchorMove_0.erATLRAhP5j * num;
				double num3 = sheetAnnotationLayer2.i9pT3lnsOQE + tagAnchorMove_0.uAETLJQ9YoG * num;
				double double_ = num2 + tagAnchorMove_0.tb8TLDfiFJy * num;
				double double_2 = num3 + tagAnchorMove_0.IUSTLbZI8vh * num;
				DrawingSheetLayoutEngine.SFlTZRbZO0M(drawingSheetPage, (string)(object)sheetAnnotationLayer2, new Point(num2, num3), double_, double_2, sheetAnnotationLayer2.K8PT3NoDEmF?.Text);
				((UIElement)e5aMJV2t55U).InvalidateVisual();
				lmDMJnLKpXM.StatusText = "Đã cập nhật điểm mũi tên Leader của nhãn.";
			}
		}
	}

	private void Sp8MRe1ItTl(List<DimMoveOffset> list_0)
	{
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		double num = Math.Max(1.0, drawingSheetPage.FrameScale);
		foreach (DimMoveOffset kAaJEoGcLRI in list_0)
		{
			SheetAnnotationLayer sheetAnnotationLayer2 = drawingSheetPage.Annotations.FirstOrDefault((SheetAnnotationLayer a) => a.hwDT3L0Xrdm == kAaJEoGcLRI.WjYTLGbgY1n && a.Key == kAaJEoGcLRI.Key);
			if (sheetAnnotationLayer2?.Dim == null)
			{
				continue;
			}
			SheetViewPlacement sheetViewPlacement = drawingSheetPage.Placements.FirstOrDefault((SheetViewPlacement p) => p.JiVT3QQGQI8 == kAaJEoGcLRI.WjYTLGbgY1n) ?? drawingSheetPage.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne);
			if (sheetViewPlacement != null)
			{
				if (sheetAnnotationLayer2.mI5T3xeVVPP || sheetAnnotationLayer2.Dim.Orientation == "A")
				{
					sheetAnnotationLayer2.Dim.N0AsmoeEyRh = kAaJEoGcLRI.pQLTLwBpk8n * sheetViewPlacement.K;
					double num2 = sheetAnnotationLayer2.Dim.X2 - sheetAnnotationLayer2.Dim.X1;
					double num3 = sheetAnnotationLayer2.Dim.Y2 - sheetAnnotationLayer2.Dim.Y1;
					double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
					double num5 = ((num4 <= 1E-06) ? 0.0 : ((0.0 - num3) / num4));
					double num6 = ((num4 <= 1E-06) ? 1.0 : (num2 / num4));
					Point val = new Point(sheetAnnotationLayer2.Dim.X1 + num5 * sheetAnnotationLayer2.Dim.N0AsmoeEyRh, sheetAnnotationLayer2.Dim.Y1 + num6 * sheetAnnotationLayer2.Dim.N0AsmoeEyRh);
					Point val2 = new Point(sheetAnnotationLayer2.Dim.X2 + num5 * sheetAnnotationLayer2.Dim.N0AsmoeEyRh, sheetAnnotationLayer2.Dim.Y2 + num6 * sheetAnnotationLayer2.Dim.N0AsmoeEyRh);
					Rect box = new Rect(val, val2);
					box.Inflate(2.5 * num, 2.5 * num);
					sheetAnnotationLayer2.Box = box;
				}
				else if (!sheetAnnotationLayer2.Horizontal)
				{
					sheetAnnotationLayer2.Dim.N0AsmoeEyRh = sheetViewPlacement.OasT3heArv3(kAaJEoGcLRI.pQLTLwBpk8n);
					sheetAnnotationLayer2.Box = new Rect(sheetAnnotationLayer2.Dim.N0AsmoeEyRh - 2.2 * num, Math.Min(sheetAnnotationLayer2.Dim.Y1, sheetAnnotationLayer2.Dim.Y2), 4.5 * num, Math.Max(1.0, Math.Abs(sheetAnnotationLayer2.Dim.Y2 - sheetAnnotationLayer2.Dim.Y1)));
				}
				else
				{
					sheetAnnotationLayer2.Dim.N0AsmoeEyRh = sheetViewPlacement.DOjT3wRFIQj(kAaJEoGcLRI.pQLTLwBpk8n);
					sheetAnnotationLayer2.Box = new Rect(Math.Min(sheetAnnotationLayer2.Dim.X1, sheetAnnotationLayer2.Dim.X2), sheetAnnotationLayer2.Dim.N0AsmoeEyRh - 2.2 * num, Math.Max(1.0, Math.Abs(sheetAnnotationLayer2.Dim.X2 - sheetAnnotationLayer2.Dim.X1)), 4.5 * num);
				}
			}
		}
		((UIElement)e5aMJV2t55U).InvalidateVisual();
		lmDMJnLKpXM.StatusText = "Đã kéo điều chỉnh vị trí đường kích thước (Dim).";
	}

	private void S6NMRlc48sr(BlockMoveInfo blockMoveInfo_0)
	{
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage != null && blockMoveInfo_0 != null)
		{
			double num = Math.Max(1.0, drawingSheetPage.FrameScale);
			int num2 = drawingSheetPage.Placements.FindIndex((SheetViewPlacement p) => string.Equals(p.lfqT36P49bV, blockMoveInfo_0.nlPTLrSGHvD, StringComparison.OrdinalIgnoreCase));
			if (num2 >= 0)
			{
				DrawingSheetLayoutEngine.rSlTZbTnYV0(drawingSheetPage, num2, blockMoveInfo_0.dt1TL0eOrTP * num, blockMoveInfo_0.P9BTL25vV9d * num);
				((UIElement)e5aMJV2t55U).InvalidateVisual();
				lmDMJnLKpXM.StatusText = "Đã di chuyển hình chiếu [" + blockMoveInfo_0.lBXTLXhf6cA + "] trong tờ bản vẽ A3 (Khung tên A3 được khóa cố định).";
			}
		}
	}

	private void peLMRMb9BE8(int int_0, List<V2[]> list_0, bool bool_1, double double_0)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		double num = Math.Max(1.0, drawingSheetPage.FrameScale);
		SheetViewPlacement sheetViewPlacement = drawingSheetPage.Placements.FirstOrDefault((SheetViewPlacement p) => p.JiVT3QQGQI8 == int_0) ?? drawingSheetPage.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne);
		if (sheetViewPlacement == null)
		{
			return;
		}
		bool isAlignedDimMode = ((DrawingSheetCanvas)e5aMJV2t55U).IsAlignedDimMode;
		foreach (V2[] item in list_0)
		{
			if (item == null || item.Length < 2)
			{
				continue;
			}
			Point val = new Point(sheetViewPlacement.OasT3heArv3(item[0].X), sheetViewPlacement.DOjT3wRFIQj(item[0].Y));
			Point val2 = new Point(sheetViewPlacement.OasT3heArv3(item[1].X), sheetViewPlacement.DOjT3wRFIQj(item[1].Y));
			string key = "MAN_DIM_" + Guid.NewGuid().ToString("N").Substring(0, 8);
			SceneDimension iwGfUosmEKvn1UoNYvB9 = new SceneDimension
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Layer = "HT_dim",
				XYSsmklBOOc = 1.0 / Math.Max(sheetViewPlacement.K, 1E-06)
			};
			if (!isAlignedDimMode)
			{
				if (!bool_1)
				{
					double num2 = Math.Abs(val2.Y - val.Y);
					if (!(num2 < 0.001))
					{
						iwGfUosmEKvn1UoNYvB9.Orientation = "V";
						iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh = sheetViewPlacement.OasT3heArv3(double_0);
						iwGfUosmEKvn1UoNYvB9.Text = Math.Round(num2 * iwGfUosmEKvn1UoNYvB9.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture);
						Rect box = new Rect(iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - 2.2 * num, Math.Min(val.Y, val2.Y), 4.5 * num, Math.Max(1.0, num2));
						drawingSheetPage.Scene.Dims.Add(iwGfUosmEKvn1UoNYvB9);
						drawingSheetPage.Annotations.Add(new SheetAnnotationLayer
						{
							Kind = AnnItemKind.Dim,
							hwDT3L0Xrdm = sheetViewPlacement.JiVT3QQGQI8,
							Key = key,
							Box = box,
							Horizontal = false,
							mI5T3xeVVPP = false,
							jHJT3ifqYgH = true,
							Dim = iwGfUosmEKvn1UoNYvB9
						});
					}
				}
				else
				{
					double num3 = Math.Abs(val2.X - val.X);
					if (!(num3 < 0.001))
					{
						iwGfUosmEKvn1UoNYvB9.Orientation = "H";
						iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh = sheetViewPlacement.DOjT3wRFIQj(double_0);
						iwGfUosmEKvn1UoNYvB9.Text = Math.Round(num3 * iwGfUosmEKvn1UoNYvB9.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture);
						Rect box2 = new Rect(Math.Min(val.X, val2.X), iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh - 2.2 * num, Math.Max(1.0, num3), 4.5 * num);
						drawingSheetPage.Scene.Dims.Add(iwGfUosmEKvn1UoNYvB9);
						drawingSheetPage.Annotations.Add(new SheetAnnotationLayer
						{
							Kind = AnnItemKind.Dim,
							hwDT3L0Xrdm = sheetViewPlacement.JiVT3QQGQI8,
							Key = key,
							Box = box2,
							Horizontal = true,
							mI5T3xeVVPP = false,
							jHJT3ifqYgH = true,
							Dim = iwGfUosmEKvn1UoNYvB9
						});
					}
				}
			}
			else
			{
				double num4 = val2.X - val.X;
				double num5 = val2.Y - val.Y;
				double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
				if (!(num6 < 0.001))
				{
					iwGfUosmEKvn1UoNYvB9.Orientation = "A";
					iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh = double_0 * sheetViewPlacement.K;
					iwGfUosmEKvn1UoNYvB9.Text = Math.Round(num6 * iwGfUosmEKvn1UoNYvB9.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture);
					double num7 = (0.0 - num5) / num6;
					double num8 = num4 / num6;
					Point val3 = new Point(val.X + num7 * iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh, val.Y + num8 * iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh);
					Point val4 = new Point(val2.X + num7 * iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh, val2.Y + num8 * iwGfUosmEKvn1UoNYvB9.N0AsmoeEyRh);
					Rect box3 = new Rect(val3, val4);
					box3.Inflate(2.5 * num, 2.5 * num);
					drawingSheetPage.Scene.Dims.Add(iwGfUosmEKvn1UoNYvB9);
					drawingSheetPage.Annotations.Add(new SheetAnnotationLayer
					{
						Kind = AnnItemKind.Dim,
						hwDT3L0Xrdm = sheetViewPlacement.JiVT3QQGQI8,
						Key = key,
						Box = box3,
						Horizontal = false,
						mI5T3xeVVPP = true,
						jHJT3ifqYgH = true,
						Dim = iwGfUosmEKvn1UoNYvB9
					});
				}
			}
		}
		((UIElement)e5aMJV2t55U).InvalidateVisual();
		lmDMJnLKpXM.StatusText = "Đã thêm kích thước (Dim) thủ công (Click tiếp để nối chuỗi, Esc / Chuột phải để kết thúc).";
	}

	private void CwxMR9Rlqh8(int int_0, bool bool_1, V2 v2_0, double double_0, double double_1)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage == null)
		{
			return;
		}
		SheetViewPlacement sheetViewPlacement = drawingSheetPage.Placements.FirstOrDefault((SheetViewPlacement p) => p.JiVT3QQGQI8 == int_0) ?? drawingSheetPage.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne);
		if (sheetViewPlacement == null)
		{
			return;
		}
		Point val = new Point(sheetViewPlacement.OasT3heArv3(v2_0.X), sheetViewPlacement.DOjT3wRFIQj(v2_0.Y));
		string string_ = string.Empty;
		string text2;
		if (bool_1)
		{
			string text = neDMRDOy0es((Window)rpPMRti6lG8, "Gắn ký hiệu đường hàn", "Nhập quy cách đường hàn (ví dụ: z6 - L180, z8 - L250):", "z6 - L180");
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			text2 = text.Trim();
		}
		else
		{
			PartHitRegion partHitRegion2 = ((DrawingSheetCanvas)e5aMJV2t55U).LastTaggedPart ?? ((DrawingSheetCanvas)e5aMJV2t55U).au5TLEHTk4l(val, 18.0);
			if (partHitRegion2 != null)
			{
				text2 = partHitRegion2.V6BT3P4PPjd();
				string_ = partHitRegion2.mKbT3Jxyt5U ?? string.Empty;
			}
			else
			{
				string text3 = neDMRDOy0es((Window)rpPMRti6lG8, "Gắn nhãn cấu kiện / ghi chú", "Nhập nội dung nhãn cấu kiện:", "PL12x150x200");
				if (string.IsNullOrWhiteSpace(text3))
				{
					return;
				}
				text2 = text3.Trim();
			}
		}
		string string_2 = "MAN_TAG_" + Guid.NewGuid().ToString("N").Substring(0, 8);
		DrawingSheetLayoutEngine.QauTZTwewKa(drawingSheetPage, sheetViewPlacement.JiVT3QQGQI8, string_2, val, text2, double_0, double_1, bool_1, string_);
		((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.Select;
		lmDMJnLKpXM.Active2DTool = "select";
		((UIElement)e5aMJV2t55U).InvalidateVisual();
		lmDMJnLKpXM.StatusText = "Đã gắn nhãn [" + text2 + "] (Có thể kéo thả vị trí nhãn hoặc Double-click để sửa chữ).";
	}

	private void nuGMRxJmw0W(int int_0, bool bool_1, double double_0, int int_1, double double_1)
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage == null)
		{
			return;
		}
		double num = Math.Max(1.0, drawingSheetPage.FrameScale);
		SheetViewPlacement sheetViewPlacement = drawingSheetPage.Placements.FirstOrDefault((SheetViewPlacement p) => p.JiVT3QQGQI8 == int_0) ?? drawingSheetPage.Placements.FirstOrDefault((SheetViewPlacement p) => !p.lBET3rWG4Ne);
		string text = neDMRDOy0es((Window)rpPMRti6lG8, "Ký hiệu Mặt cắt 2D", "Nhập tên ký hiệu Mặt cắt (ví dụ: A, B, C, D):", "D");
		if (!string.IsNullOrWhiteSpace(text))
		{
			string text2 = text.Trim().ToUpperInvariant();
			Point val;
			Point val2;
			if (sheetViewPlacement == null)
			{
				val = new Point(100.0 * num, 120.0 * num);
				val2 = new Point(100.0 * num, 220.0 * num);
			}
			else if (bool_1)
			{
				double num2 = sheetViewPlacement.DOjT3wRFIQj(double_0);
				val = new Point(sheetViewPlacement.SufT30BaJOO - 6.0 * num, num2);
				val2 = new Point(sheetViewPlacement.SufT30BaJOO + sheetViewPlacement.Width * sheetViewPlacement.K + 6.0 * num, num2);
			}
			else
			{
				double num3 = sheetViewPlacement.OasT3heArv3(double_0);
				val = new Point(num3, sheetViewPlacement.ugcT32IDRCI - 6.0 * num);
				val2 = new Point(num3, sheetViewPlacement.ugcT32IDRCI + sheetViewPlacement.Height * sheetViewPlacement.K + 6.0 * num);
			}
			DrawingScene scene = drawingSheetPage.Scene;
			scene.Lines.Add(new SceneLine
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Layer = "HT_grid",
				fswsmQdDQEI = "CENTER"
			});
			double num4 = val2.X - val.X;
			double num5 = val2.Y - val.Y;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			double num7 = ((num6 <= 0.0001) ? (-1.0) : ((0.0 - num5) / num6)) * ((int_1 < 0) ? (-1.0) : 1.0);
			double num8 = ((num6 <= 0.0001) ? 0.0 : (num4 / num6)) * ((int_1 < 0) ? (-1.0) : 1.0);
			double num9 = 4.2 * num;
			Point[] array = new Point[2] { val, val2 };
			for (int num10 = 0; num10 < array.Length; num10++)
			{
				Point val3 = array[num10];
				Point val4 = new Point(val3.X + num7 * num9, val3.Y + num8 * num9);
				scene.Lines.Add(new SceneLine
				{
					X1 = val3.X,
					Y1 = val3.Y,
					X2 = val4.X,
					Y2 = val4.Y,
					Layer = "HT_Name",
					fswsmQdDQEI = "SOLID",
					Symbol = true
				});
				scene.Texts.Add(new SceneText
				{
					X = val4.X + num7 * 1.8 * num,
					Y = val4.Y + num8 * 1.8 * num,
					Text = text2,
					Height = 1.9 * num,
					Layer = "HT_Name",
					Align = "CENTER"
				});
			}
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.Select;
			lmDMJnLKpXM.Active2DTool = "select";
			((UIElement)e5aMJV2t55U).InvalidateVisual();
			lmDMJnLKpXM.StatusText = "Đã thêm ký hiệu Mặt cắt [" + text2 + "-" + text2 + "] lên bản vẽ 2D.";
		}
	}

	private void StbMRmQGh63(int int_0, Point point_0, Point point_1, Vector vector_0, double double_0)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage == null)
		{
			return;
		}
		double num = Math.Max(1.0, drawingSheetPage.FrameScale);
		string text = neDMRDOy0es((Window)rpPMRti6lG8, "Mặt cắt 2 điểm + Hướng nhìn", "Nhập tên ký hiệu Mặt cắt (ví dụ: A, B, C, D, 1, 2):", "D");
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		string text2 = text.Trim().ToUpperInvariant();
		double num2 = point_1.X - point_0.X;
		double num3 = point_1.Y - point_0.Y;
		double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
		if (num4 < 0.001)
		{
			return;
		}
		double num5 = num2 / num4;
		double num6 = num3 / num4;
		double num7 = ((!(vector_0.Length <= 0.0001)) ? (vector_0.X / vector_0.Length) : (0.0 - num6));
		double num8 = ((vector_0.Length <= 0.0001) ? num5 : (vector_0.Y / vector_0.Length));
		double num9 = 4.6 * num;
		DrawingScene scene = drawingSheetPage.Scene;
		SceneLine item = new SceneLine
		{
			X1 = point_0.X,
			Y1 = point_0.Y,
			X2 = point_1.X,
			Y2 = point_1.Y,
			Layer = "HT_grid",
			fswsmQdDQEI = "CENTER"
		};
		scene.Lines.Add(item);
		double num10 = Math.Max(4.0 * num, double_0);
		Point val = new Point(point_0.X + num7 * num10, point_0.Y + num8 * num10);
		Point val2 = new Point(point_1.X + num7 * num10, point_1.Y + num8 * num10);
		SceneLine item2 = new SceneLine
		{
			X1 = point_0.X,
			Y1 = point_0.Y,
			X2 = val.X,
			Y2 = val.Y,
			Layer = "HT_net khuat",
			fswsmQdDQEI = "DASHED",
			Symbol = true
		};
		SceneLine item3 = new SceneLine
		{
			X1 = point_1.X,
			Y1 = point_1.Y,
			X2 = val2.X,
			Y2 = val2.Y,
			Layer = "HT_net khuat",
			fswsmQdDQEI = "DASHED",
			Symbol = true
		};
		SceneLine item4 = new SceneLine
		{
			X1 = val.X,
			Y1 = val.Y,
			X2 = val2.X,
			Y2 = val2.Y,
			Layer = "HT_net khuat",
			fswsmQdDQEI = "DASHED",
			Symbol = true
		};
		scene.Lines.Add(item2);
		scene.Lines.Add(item3);
		scene.Lines.Add(item4);
		int num11 = 0;
		Point[] array = new Point[2] { point_0, point_1 };
		for (int i = 0; i < array.Length; i++)
		{
			Point val3 = array[i];
			num11++;
			Point point_2 = new Point(val3.X + num7 * num9, val3.Y + num8 * num9);
			SceneLine item5 = new SceneLine
			{
				X1 = val3.X,
				Y1 = val3.Y,
				X2 = point_2.X,
				Y2 = point_2.Y,
				Layer = "HT_Name",
				fswsmQdDQEI = "SOLID",
				Symbol = true
			};
			SceneLine item6 = new SceneLine
			{
				X1 = point_2.X,
				Y1 = point_2.Y,
				X2 = point_2.X - num7 * 1.6 * num + num5 * 0.9 * num,
				Y2 = point_2.Y - num8 * 1.6 * num + num6 * 0.9 * num,
				Layer = "HT_Name",
				fswsmQdDQEI = "SOLID",
				Symbol = true
			};
			SceneLine item7 = new SceneLine
			{
				X1 = point_2.X,
				Y1 = point_2.Y,
				X2 = point_2.X - num7 * 1.6 * num - num5 * 0.9 * num,
				Y2 = point_2.Y - num8 * 1.6 * num - num6 * 0.9 * num,
				Layer = "HT_Name",
				fswsmQdDQEI = "SOLID",
				Symbol = true
			};
			scene.Lines.Add(item5);
			scene.Lines.Add(item6);
			scene.Lines.Add(item7);
			string string_ = "SEC2PT_" + text2 + "_" + num11 + "_" + Guid.NewGuid().ToString("N").Substring(0, 5);
			SheetAnnotationLayer sheetAnnotationLayer2 = DrawingSheetLayoutEngine.qf6TZchCjg1(drawingSheetPage, int_0, string_, point_2, text2, num7 * 2.2 - 1.5, num8 * 2.2 - 1.2, bool_0: false);
			if (num11 == 1)
			{
				sheetAnnotationLayer2.ExtraLines.Add(item);
				sheetAnnotationLayer2.ExtraLines.Add(item2);
				sheetAnnotationLayer2.ExtraLines.Add(item3);
				sheetAnnotationLayer2.ExtraLines.Add(item4);
			}
			sheetAnnotationLayer2.ExtraLines.Add(item5);
			sheetAnnotationLayer2.ExtraLines.Add(item6);
			sheetAnnotationLayer2.ExtraLines.Add(item7);
		}
		((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.Select;
		lmDMJnLKpXM.Active2DTool = "select";
		((UIElement)e5aMJV2t55U).InvalidateVisual();
		lmDMJnLKpXM.StatusText = string.Format(CultureInfo.InvariantCulture, "Đã tạo Mặt cắt 2 điểm [{0}-{0}] kèm hướng nhìn và vùng sâu mặt cắt (Có thể kéo/sửa/xoá ký hiệu [{0}]).", text2);
	}

	private void fPOMRj20pLn(Point point_0, double double_0)
	{
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage != null)
		{
			double num = Math.Max(1.0, drawingSheetPage.FrameScale);
			string text = neDMRDOy0es((Window)rpPMRti6lG8, "Vòng tròn Trích Chi tiết (Detail Callout)", "Nhập ký hiệu vùng trích (ví dụ: D1, D2, CT-3):", "D3");
			if (!string.IsNullOrWhiteSpace(text))
			{
				string text2 = text.Trim();
				DrawingScene scene = drawingSheetPage.Scene;
				scene.Circles.Add(new SceneCircle
				{
					CX = point_0.X,
					CY = point_0.Y,
					R = double_0,
					Layer = "HT_Name",
					FYQsm1I9AK3 = "DASHED",
					Symbol = true
				});
				double num2 = point_0.X + double_0 * 0.707;
				double num3 = point_0.Y + double_0 * 0.707;
				scene.Lines.Add(new SceneLine
				{
					X1 = num2,
					Y1 = num3,
					X2 = num2 + 4.0 * num,
					Y2 = num3 + 3.0 * num,
					Layer = "HT_Name",
					fswsmQdDQEI = "SOLID",
					Symbol = true
				});
				scene.Texts.Add(new SceneText
				{
					X = num2 + 4.5 * num,
					Y = num3 + 3.2 * num,
					Text = text2,
					Height = 1.65 * num,
					Layer = "HT_Name",
					Align = "LEFT"
				});
				((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.Select;
				lmDMJnLKpXM.Active2DTool = "select";
				((UIElement)e5aMJV2t55U).InvalidateVisual();
				lmDMJnLKpXM.StatusText = "Đã thêm vòng trích chi tiết [" + text2 + "] lên bản vẽ 2D.";
			}
		}
	}

	private void gL6MRNfPCw2(Point point_0)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage != null)
		{
			double num = Math.Max(1.0, drawingSheetPage.FrameScale);
			string text = neDMRDOy0es((Window)rpPMRti6lG8, "Ký hiệu Cao độ 2D (Level Marker)", "Nhập giá trị cao độ (ví dụ: +8.000, ±0.000):", "+8.000");
			if (!string.IsNullOrWhiteSpace(text))
			{
				string text2 = text.Trim();
				DrawingScene scene = drawingSheetPage.Scene;
				double x = point_0.X;
				double y = point_0.Y;
				scene.Lines.Add(new SceneLine
				{
					X1 = x - 3.5 * num,
					Y1 = y,
					X2 = x + 10.0 * num,
					Y2 = y,
					Layer = "HT_net manh",
					fswsmQdDQEI = "SOLID",
					Symbol = true
				});
				ScenePolyline scenePolyline = new ScenePolyline
				{
					kjdsmf7ri0R = true,
					Layer = "HT_net thay"
				};
				scenePolyline.gl8sm2foyLO.Add(new Point(x, y));
				scenePolyline.gl8sm2foyLO.Add(new Point(x - 1.6 * num, y + 2.2 * num));
				scenePolyline.gl8sm2foyLO.Add(new Point(x + 1.6 * num, y + 2.2 * num));
				scene.Polys.Add(scenePolyline);
				scene.Lines.Add(new SceneLine
				{
					X1 = x,
					Y1 = y + 2.2 * num,
					X2 = x + 9.5 * num,
					Y2 = y + 2.2 * num,
					Layer = "HT_net manh",
					fswsmQdDQEI = "SOLID",
					Symbol = true
				});
				scene.Texts.Add(new SceneText
				{
					X = x + 5.0 * num,
					Y = y + 3.8 * num,
					Text = text2,
					Height = 1.65 * num,
					Layer = "HT_Name",
					Align = "CENTER"
				});
				((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.Select;
				lmDMJnLKpXM.Active2DTool = "select";
				((UIElement)e5aMJV2t55U).InvalidateVisual();
				lmDMJnLKpXM.StatusText = "Đã chèn ký hiệu Cao độ [" + text2 + "] lên bản vẽ 2D.";
			}
		}
	}

	private void cbjMRcF7xhn(Point point_0)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage != null)
		{
			string text = neDMRDOy0es((Window)rpPMRti6lG8, "Chèn Chữ Ghi chú 2D (Text Note)", "Nhập nội dung ghi chú:", "HÀN GÓC LIÊN TỤC z=6mm");
			if (!string.IsNullOrWhiteSpace(text))
			{
				string string_ = "MAN_NOTE_" + Guid.NewGuid().ToString("N").Substring(0, 8);
				DrawingSheetLayoutEngine.qf6TZchCjg1(drawingSheetPage, 0, string_, point_0, text.Trim(), 0.0, 0.0, bool_0: false);
				((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.Select;
				lmDMJnLKpXM.Active2DTool = "select";
				((UIElement)e5aMJV2t55U).InvalidateVisual();
				lmDMJnLKpXM.StatusText = "Đã chèn chữ ghi chú [" + text.Trim() + "] lên bản vẽ 2D.";
			}
		}
	}

	private void VxPMRTZdJHo(int int_0)
	{
		IReadOnlyList<SheetAnnotationLayer> selectedAnnotations = ((DrawingSheetCanvas)e5aMJV2t55U).SelectedAnnotations;
		if (selectedAnnotations == null || selectedAnnotations.Count == 0)
		{
			lmDMJnLKpXM.HasSelected2DAnnotation = false;
			lmDMJnLKpXM.Selected2DAnnotationSummary = "Chưa chọn Dim / Tag / Symbol 2D";
			lmDMJnLKpXM.Selected2DAnnotationText = string.Empty;
			return;
		}
		lmDMJnLKpXM.HasSelected2DAnnotation = true;
		SheetAnnotationLayer sheetAnnotationLayer2 = selectedAnnotations[0];
		object obj;
		if (sheetAnnotationLayer2.Kind != AnnItemKind.Dim)
		{
			SceneText? k8PT3NoDEmF = sheetAnnotationLayer2.K8PT3NoDEmF;
			if (k8PT3NoDEmF == null)
			{
				obj = null;
			}
			else
			{
				obj = k8PT3NoDEmF.Text;
				if (obj != null)
				{
					goto IL_005c;
				}
			}
			obj = string.Empty;
		}
		else
		{
			SceneDimension? dim = sheetAnnotationLayer2.Dim;
			if (dim != null)
			{
				obj = dim.Text;
				if (obj != null)
				{
					goto IL_005c;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
		}
		goto IL_005c;
		IL_005c:
		string text = (string)obj;
		lmDMJnLKpXM.Selected2DAnnotationText = text;
		lmDMJnLKpXM.Selected2DAnnotationSummary = ((selectedAnnotations.Count != 1) ? string.Format(CultureInfo.InvariantCulture, "Đang chọn {0} đối tượng 2D (Có thể Căn hàng / Sửa chữ / Xoá)", selectedAnnotations.Count) : string.Format(CultureInfo.InvariantCulture, "Đang chọn: {0} [{1}]", (sheetAnnotationLayer2.Kind != AnnItemKind.Dim) ? "Nhãn Tag" : "Đường Dim", text));
	}

	private void NVxMR3w53WY(SheetAnnotationLayer sheetAnnotationLayer_0)
	{
		if (sheetAnnotationLayer_0?.Dim != null)
		{
			string string_ = sheetAnnotationLayer_0.Dim.Text ?? string.Empty;
			string text = neDMRDOy0es((Window)rpPMRti6lG8, "Sửa chữ kích thước (Dim)", "Nhập chữ hiển thị trên đường Dim:", string_);
			if (text != null)
			{
				sheetAnnotationLayer_0.Dim.Text = text.Trim();
				((UIElement)e5aMJV2t55U).InvalidateVisual();
				lmDMJnLKpXM.StatusText = "Đã cập nhật chữ kích thước thành: " + sheetAnnotationLayer_0.Dim.Text;
			}
		}
	}

	private void x38MRZKBk0n(SheetAnnotationLayer sheetAnnotationLayer_0)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage == null || sheetAnnotationLayer_0 == null)
		{
			return;
		}
		SceneText? k8PT3NoDEmF = sheetAnnotationLayer_0.K8PT3NoDEmF;
		object obj;
		if (k8PT3NoDEmF != null)
		{
			obj = k8PT3NoDEmF.Text;
			if (obj != null)
			{
				goto IL_0034;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0034;
		IL_0034:
		string string_ = (string)obj;
		string text = neDMRDOy0es((Window)rpPMRti6lG8, "Sửa nội dung nhãn (Tag)", "Nhập nội dung nhãn mới:", string_);
		if (text != null && !string.IsNullOrWhiteSpace(text))
		{
			DrawingSheetLayoutEngine.SFlTZRbZO0M(drawingSheetPage, (string)(object)sheetAnnotationLayer_0, new Point(sheetAnnotationLayer_0.funT3Mrd7wt, sheetAnnotationLayer_0.jSgT39QiJI4), sheetAnnotationLayer_0.Box.Left, sheetAnnotationLayer_0.Box.Top, text.Trim());
			((UIElement)e5aMJV2t55U).InvalidateVisual();
			lmDMJnLKpXM.StatusText = "Đã cập nhật nội dung nhãn thành: " + text.Trim();
		}
	}

	private void hxOMRPwIYtl(List<SheetAnnotationLayer> list_0)
	{
		DrawingSheetPage drawingSheetPage = lmDMJnLKpXM.SelectedDrawingSheet?.Page;
		if (drawingSheetPage == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		foreach (SheetAnnotationLayer item in list_0)
		{
			DrawingSheetLayoutEngine.anxTZDbhJop(drawingSheetPage, item);
		}
		((UIElement)e5aMJV2t55U).InvalidateVisual();
		lmDMJnLKpXM.StatusText = "Đã xoá " + list_0.Count + " mục kích thước / nhãn trên bản vẽ 2D.";
	}

	private void FEjMRRMj1AD(PartHitRegion? partHitRegion_0)
	{
		string text = partHitRegion_0?.mKbT3Jxyt5U;
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		HtPart htPart = lmDMJnLKpXM.Model.FindPart(text);
		HtSteelWorkspaceViewModel htSteelWorkspaceViewModel2;
		CultureInfo invariantCulture;
		string mark;
		object obj;
		if (htPart != null)
		{
			htSteelWorkspaceViewModel2 = lmDMJnLKpXM;
			invariantCulture = CultureInfo.InvariantCulture;
			mark = htPart.Mark;
			HtISection? section = htPart.Section;
			if (section != null)
			{
				obj = section.Name;
				if (obj != null)
				{
					goto IL_0053;
				}
			}
			else
			{
				obj = null;
			}
			obj = "-";
			goto IL_0053;
		}
		lmDMJnLKpXM.StatusText = "Đang làm sáng đối tượng Host [" + text + "] trên bản vẽ 2D.";
		return;
		IL_0053:
		htSteelWorkspaceViewModel2.Selected2DAnnotationSummary = string.Format(invariantCulture, "Nhãn gắn vào Host: {0} [{1}] ({2})", mark, obj, PartRoleDisplay.Display(htPart.Role));
		HtSteelWorkspaceViewModel htSteelWorkspaceViewModel3 = lmDMJnLKpXM;
		CultureInfo invariantCulture2 = CultureInfo.InvariantCulture;
		string mark2 = htPart.Mark;
		HtISection? section2 = htPart.Section;
		object obj2;
		if (section2 != null)
		{
			obj2 = section2.Name;
			if (obj2 != null)
			{
				goto IL_0097;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "-";
		goto IL_0097;
		IL_0097:
		htSteelWorkspaceViewModel3.StatusText = string.Format(invariantCulture2, "Đang làm sáng cấu kiện Host [{0} · {1}] (ID: {2}) của Nhãn đang chọn trên bản vẽ 2D.", mark2, obj2, htPart.Id);
	}

	private void YOmMRJXG2Fl(Point point_0)
	{
		ContextMenu contextMenu = new ContextMenu();
		List<SheetAnnotationLayer> T0uJ4jwRgit = ((DrawingSheetCanvas)e5aMJV2t55U).SelectedAnnotations.ToList();
		bool enabled = T0uJ4jwRgit.Count > 0;
		SheetAnnotationLayer VQHJ4NTbmT7 = T0uJ4jwRgit.FirstOrDefault();
		bool num = VQHJ4NTbmT7 != null && VQHJ4NTbmT7.Kind == AnnItemKind.Dim;
		string AsFJ4chuEtY = VQHJ4NTbmT7?.EydT3CBATNP;
		Add(contextMenu, "Xoá mục đang chọn (" + T0uJ4jwRgit.Count + ")", "Delete", enabled, () =>
		{
			hxOMRPwIYtl(T0uJ4jwRgit);
			((DrawingSheetCanvas)e5aMJV2t55U).swxTLS5MjBf();
		});
		if (num && VQHJ4NTbmT7?.Dim != null && lmDMJnLKpXM.SelectedDrawingSheet?.Page != null)
		{
			DrawingSheetPage XmdJ4ZTnke2 = lmDMJnLKpXM.SelectedDrawingSheet.Page;
			Add(contextMenu, "Xoá cả chuỗi Dim liên tục cùng hàng", "Alt+Click", enabled: true, () =>
			{
				List<SheetAnnotationLayer> list_ = XmdJ4ZTnke2.Annotations.Where((SheetAnnotationLayer a) => a.Kind == AnnItemKind.Dim && a.hwDT3L0Xrdm == VQHJ4NTbmT7.hwDT3L0Xrdm && a.Horizontal == VQHJ4NTbmT7.Horizontal && a.mI5T3xeVVPP == VQHJ4NTbmT7.mI5T3xeVVPP && a.Dim != null && Math.Abs(a.Dim.N0AsmoeEyRh - VQHJ4NTbmT7.Dim.N0AsmoeEyRh) <= 1.0).ToList();
				hxOMRPwIYtl(list_);
				((DrawingSheetCanvas)e5aMJV2t55U).swxTLS5MjBf();
			});
		}
		Add(contextMenu, "Chế độ Click để Xoá từng mục", "", enabled: true, () =>
		{
			lmDMJnLKpXM.Active2DTool = "delete";
			eJuhhiRuQTQ("delete");
		});
		Add(contextMenu, "Sửa chữ Dim / Nhãn đang chọn...", "Double-Click", enabled, c0shh98BLIb);
		if (!string.IsNullOrWhiteSpace(AsFJ4chuEtY))
		{
			Add(contextMenu, "Chọn & Soi cấu kiện Host [" + AsFJ4chuEtY + "] trên 3D", "", enabled: true, () =>
			{
				HtPart htPart = lmDMJnLKpXM.Model.FindPart(AsFJ4chuEtY);
				if (htPart != null)
				{
					lmDMJnLKpXM.IsPreviewingDrawing2D = false;
					((HtSteelViewport3D)p7NMRznrUB4).k4dMDEoFeLs((IEnumerable<string>)new string[1] { htPart.Id });
					((HtSteelViewport3D)p7NMRznrUB4).PFHMDop5b8F();
					lmDMJnLKpXM.StatusText = "Đã chuyển sang 3D và chọn cấu kiện Host [" + htPart.Mark + "].";
				}
			});
		}
		contextMenu.Items.Add(new Separator());
		Add(contextMenu, "Vẽ Mặt cắt 2 điểm + Chọn hướng nhìn", "", enabled: true, () =>
		{
			lmDMJnLKpXM.Active2DTool = "section";
			eJuhhiRuQTQ("section");
		});
		Add(contextMenu, "Thêm Dim ngang", "", enabled: true, () =>
		{
			lmDMJnLKpXM.Active2DTool = "dimh";
			eJuhhiRuQTQ("dimH");
		});
		Add(contextMenu, "Thêm Dim dọc", "", enabled: true, () =>
		{
			lmDMJnLKpXM.Active2DTool = "dimv";
			eJuhhiRuQTQ("dimV");
		});
		Add(contextMenu, "Thêm Dim xiên", "", enabled: true, () =>
		{
			lmDMJnLKpXM.Active2DTool = "dima";
			eJuhhiRuQTQ("dimA");
		});
		Add(contextMenu, "Gắn Nhãn cấu kiện (Tag CK)", "", enabled: true, () =>
		{
			lmDMJnLKpXM.Active2DTool = "tagpart";
			eJuhhiRuQTQ("tagPart");
		});
		Add(contextMenu, "Gắn Ký hiệu Hàn (Tag Hàn)", "", enabled: true, () =>
		{
			lmDMJnLKpXM.Active2DTool = "tagweld";
			eJuhhiRuQTQ("tagWeld");
		});
		contextMenu.Items.Add(new Separator());
		Add(contextMenu, "Căn trái các Nhãn đang chọn", "", T0uJ4jwRgit.Count >= 2, () =>
		{
			LTAhhetewYZ("left");
		});
		Add(contextMenu, "Căn phải các Nhãn đang chọn", "", T0uJ4jwRgit.Count >= 2, () =>
		{
			LTAhhetewYZ("right");
		});
		Add(contextMenu, "Căn ngang các Dim / Nhãn đang chọn", "", T0uJ4jwRgit.Count >= 2, () =>
		{
			LTAhhetewYZ("row");
		});
		contextMenu.Items.Add(new Separator());
		Add(contextMenu, "Zoom vừa trang bản vẽ A3", "F", enabled: true, w6yhhLv3RkF);
		contextMenu.PlacementTarget = (UIElement)e5aMJV2t55U;
		contextMenu.IsOpen = true;
	}

	private static string? neDMRDOy0es(Window window_0, string string_0, string string_1, string string_2)
	{
		Window Uf0J4DVkHyq = new Window
		{
			Title = string_0,
			Width = 360.0,
			Height = 148.0,
			WindowStartupLocation = WindowStartupLocation.CenterOwner,
			Owner = window_0,
			ResizeMode = ResizeMode.NoResize,
			WindowStyle = WindowStyle.ToolWindow,
			Background = new SolidColorBrush(Color.FromRgb(24, 25, 32)),
			Foreground = new SolidColorBrush(Color.FromRgb(224, 226, 236))
		};
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(12.0, 10.0, 12.0, 10.0)
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = string_1,
			FontSize = 12.0,
			Foreground = new SolidColorBrush(Color.FromRgb(184, 190, 204)),
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0)
		});
		TextBox mo7J4bqQcH6 = new TextBox
		{
			Text = (string_2 ?? string.Empty),
			Height = 26.0,
			Padding = new Thickness(6.0, 3.0, 6.0, 3.0),
			Background = new SolidColorBrush(Color.FromRgb(20, 21, 27)),
			Foreground = new SolidColorBrush(Color.FromRgb(236, 238, 244)),
			BorderBrush = new SolidColorBrush(Color.FromRgb(74, 82, 104)),
			CaretBrush = Brushes.White
		};
		stackPanel.Children.Add(mo7J4bqQcH6);
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		Button button = new Button
		{
			Content = "Đồng ý",
			Width = 76.0,
			Height = 26.0,
			IsDefault = true,
			Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
			Background = new SolidColorBrush(Color.FromRgb(74, 82, 104)),
			Foreground = Brushes.White,
			BorderBrush = new SolidColorBrush(Color.FromRgb(100, 110, 133))
		};
		Button element = new Button
		{
			Content = "Huỷ",
			Width = 68.0,
			Height = 26.0,
			IsCancel = true,
			Background = new SolidColorBrush(Color.FromRgb(40, 42, 52)),
			Foreground = new SolidColorBrush(Color.FromRgb(200, 204, 216)),
			BorderBrush = new SolidColorBrush(Color.FromRgb(50, 53, 68))
		};
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			Uf0J4DVkHyq.DialogResult = true;
		};
		stackPanel2.Children.Add(button);
		stackPanel2.Children.Add(element);
		stackPanel.Children.Add(stackPanel2);
		Uf0J4DVkHyq.Content = stackPanel;
		Uf0J4DVkHyq.Loaded += (object sender, RoutedEventArgs e) =>
		{
			mo7J4bqQcH6.Focus();
			mo7J4bqQcH6.SelectAll();
		};
		if (Uf0J4DVkHyq.ShowDialog() == true)
		{
			return mo7J4bqQcH6.Text;
		}
		return null;
	}

	private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected I4, but got Unknown
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Invalid comparison between Unknown and I4
		bool flag;
		bool flag2;
		bool flag3;
		Key key;
		if ((int)e.Key != 13 || !((HtSteelViewport3D)p7NMRznrUB4).IsPicking)
		{
			if (Keyboard.FocusedElement is TextBox || Keyboard.FocusedElement is ComboBox)
			{
				return;
			}
			flag = (Keyboard.Modifiers & (ModifierKeys)2) > 0;
			flag2 = (Keyboard.Modifiers & (ModifierKeys)4) > 0;
			flag3 = true;
			key = e.Key;
			if ((int)key != 2)
			{
				switch (key - 13)
				{
				case (System.Windows.Input.Key)19:
					break;
				case 0:
					goto IL_0076;
				case (System.Windows.Input.Key)42:
					goto IL_00e7;
				case (System.Windows.Input.Key)1:
				case (System.Windows.Input.Key)2:
				case (System.Windows.Input.Key)3:
				case (System.Windows.Input.Key)4:
				case (System.Windows.Input.Key)5:
				case (System.Windows.Input.Key)6:
				case (System.Windows.Input.Key)7:
				case (System.Windows.Input.Key)8:
				case (System.Windows.Input.Key)9:
				case (System.Windows.Input.Key)10:
				case (System.Windows.Input.Key)11:
				case (System.Windows.Input.Key)12:
				case (System.Windows.Input.Key)13:
				case (System.Windows.Input.Key)14:
				case (System.Windows.Input.Key)15:
				case (System.Windows.Input.Key)16:
				case (System.Windows.Input.Key)17:
				case (System.Windows.Input.Key)18:
				case (System.Windows.Input.Key)20:
				case (System.Windows.Input.Key)25:
				case (System.Windows.Input.Key)26:
				case (System.Windows.Input.Key)27:
				case (System.Windows.Input.Key)28:
				case (System.Windows.Input.Key)29:
				case (System.Windows.Input.Key)30:
				case (System.Windows.Input.Key)44:
				case (System.Windows.Input.Key)45:
				case (System.Windows.Input.Key)57:
				case (System.Windows.Input.Key)58:
				case (System.Windows.Input.Key)59:
				case (System.Windows.Input.Key)60:
					goto IL_00ea;
				case (System.Windows.Input.Key)23:
				case (System.Windows.Input.Key)63:
					goto IL_00fc;
				case (System.Windows.Input.Key)43:
					goto IL_010d;
				case (System.Windows.Input.Key)21:
				case (System.Windows.Input.Key)61:
					goto IL_0137;
				case (System.Windows.Input.Key)46:
					goto IL_0187;
				case (System.Windows.Input.Key)53:
					goto IL_018f;
				case (System.Windows.Input.Key)24:
				case (System.Windows.Input.Key)64:
					goto IL_02b2;
				case (System.Windows.Input.Key)51:
					goto IL_02c3;
				case (System.Windows.Input.Key)34:
					goto IL_02d4;
				case (System.Windows.Input.Key)22:
				case (System.Windows.Input.Key)62:
					goto IL_02e5;
				case (System.Windows.Input.Key)38:
					goto IL_02f6;
				case (System.Windows.Input.Key)35:
					goto IL_030f;
				case (System.Windows.Input.Key)47:
					goto IL_0320;
				case (System.Windows.Input.Key)36:
					goto IL_0332;
				case (System.Windows.Input.Key)49:
					goto IL_034b;
				default:
					goto IL_0398;
				case (System.Windows.Input.Key)37:
					goto IL_03a5;
				case (System.Windows.Input.Key)39:
					goto IL_03b6;
				case (System.Windows.Input.Key)48:
					goto IL_03c7;
				case (System.Windows.Input.Key)56:
					goto IL_03d8;
				case (System.Windows.Input.Key)32:
					goto IL_03ee;
				case (System.Windows.Input.Key)54:
					goto IL_03ff;
				case (System.Windows.Input.Key)40:
					goto IL_0410;
				case (System.Windows.Input.Key)41:
					goto IL_0436;
				case (System.Windows.Input.Key)33:
					goto IL_045a;
				case (System.Windows.Input.Key)55:
					goto IL_046c;
				case (System.Windows.Input.Key)50:
					goto IL_0494;
				case (System.Windows.Input.Key)31:
					goto IL_04b0;
				case (System.Windows.Input.Key)52:
					goto IL_04bb;
				}
			}
			if (lmDMJnLKpXM.ShowDrawing2DCanvas)
			{
				idBhhxr8874();
			}
			else if (lmDMJnLKpXM.HasSelection)
			{
				lmDMJnLKpXM.cxkMCrMG9yK();
			}
			goto IL_006b;
		}
		((HtSteelViewport3D)p7NMRznrUB4).P3TMbg66AFm();
		lmDMJnLKpXM.StatusText = "Đã huỷ lệnh.";
		e.Handled = true;
		return;
		IL_03b6:
		if (!flag)
		{
			oCLhhH4TIo7();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_00e7:
		if (!flag)
		{
			nGDhGoCJkED();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_046c:
		if (flag)
		{
			lmDMJnLKpXM.E2gMC5E3sGq();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_0410:
		if (!flag)
		{
			IA8hG4SRJyI();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_0320:
		if (!flag)
		{
			WXahGApvX8D();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_02e5:
		n1IhG5Joncu("top");
		goto IL_006b;
		IL_0076:
		if (lmDMJnLKpXM.ShowDrawing2DCanvas && ((DrawingSheetCanvas)e5aMJV2t55U).Mode != DrawEditMode.Select)
		{
			((DrawingSheetCanvas)e5aMJV2t55U).Mode = DrawEditMode.Select;
			lmDMJnLKpXM.Active2DTool = "select";
			((UIElement)e5aMJV2t55U).InvalidateVisual();
			lmDMJnLKpXM.StatusText = "Đã về chế độ Chọn / Kéo 2D.";
		}
		else
		{
			if (!((HtSteelViewport3D)p7NMRznrUB4).IsPicking)
			{
				goto IL_00ea;
			}
			((HtSteelViewport3D)p7NMRznrUB4).P3TMbg66AFm();
			lmDMJnLKpXM.StatusText = "Đã huỷ lệnh.";
		}
		goto IL_006b;
		IL_010d:
		if (!flag)
		{
			yIJhGuiKTge(bool_1: false);
			goto IL_006b;
		}
		goto IL_00ea;
		IL_0398:
		if ((int)key == 97)
		{
			lmDMJnLKpXM.OrthoMode = !lmDMJnLKpXM.OrthoMode;
			lmDMJnLKpXM.StatusText = (lmDMJnLKpXM.OrthoMode ? "Đã BẬT Khóa phương trực giao [ORTHO F8] (Cố định hướng vẽ theo X / Y / Z)." : "Đã TẮT Khóa phương trực giao [ORTHO F8].");
			goto IL_006b;
		}
		goto IL_00ea;
		IL_034b:
		if (!flag)
		{
			lmDMJnLKpXM.SelectionMode = "single";
			goto IL_006b;
		}
		goto IL_00ea;
		IL_04bb:
		if (!flag)
		{
			sjAhGp3iPbY();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_0436:
		if (!flag)
		{
			lmDMJnLKpXM.ShowMarks = !lmDMJnLKpXM.ShowMarks;
			goto IL_006b;
		}
		goto IL_00ea;
		IL_00ea:
		flag3 = false;
		goto IL_006b;
		IL_006b:
		if (flag3)
		{
			e.Handled = true;
		}
		return;
		IL_02c3:
		if (!flag)
		{
			cTPhGaXjpjV();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_04b0:
		if (!flag)
		{
			lmDMJnLKpXM.SelectionMode = "assembly";
			goto IL_006b;
		}
		goto IL_00ea;
		IL_02b2:
		n1IhG5Joncu("side");
		goto IL_006b;
		IL_03ee:
		if (!flag)
		{
			cmyhGO3MLSl();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_03c7:
		if (!flag)
		{
			f36hGgEJaWe();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_045a:
		if (!flag)
		{
			yIJhGuiKTge(bool_1: true);
			goto IL_006b;
		}
		goto IL_00ea;
		IL_0187:
		if (!flag)
		{
			upAhGE8AHub();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_02d4:
		if (!flag)
		{
			fd6hGKXiKVU();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_03d8:
		if (flag)
		{
			lmDMJnLKpXM.XtgMC8bf7jh();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_030f:
		if (!flag)
		{
			O2bhG1D376Y();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_03ff:
		if (!flag)
		{
			dHGhG7yoOd5();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_0332:
		if (flag2)
		{
			IjUhhC1jIic();
		}
		else
		{
			w6yhhLv3RkF();
		}
		goto IL_006b;
		IL_0137:
		n1IhG5Joncu("iso");
		goto IL_006b;
		IL_018f:
		if (!flag)
		{
			V36hGkhVaU3();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_03a5:
		if (!flag)
		{
			ApKhGqrN6k6();
			goto IL_006b;
		}
		goto IL_00ea;
		IL_0494:
		if (!flag)
		{
			lmDMJnLKpXM.SelectionMode = "frame";
			goto IL_006b;
		}
		goto IL_00ea;
		IL_02f6:
		if (!flag2)
		{
			esKhhsykV9X();
		}
		else
		{
			dl9hhUqvsXd();
		}
		goto IL_006b;
		IL_00fc:
		n1IhG5Joncu("front");
		goto IL_006b;
	}

	[CompilerGenerated]
	private void d7SMRbq72en(V3 v3_0, V3 v3_1)
	{
		double num = v3_1.X - v3_0.X;
		double num2 = v3_1.Y - v3_0.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 50.0)
		{
			double nx = (0.0 - num2) / num3;
			double ny = num / num3;
			((HtSteelViewport3D)p7NMRznrUB4).dvoMb1VOdTH("Cắt Mặt cắt 2 điểm: Chọn Điểm 3 về phía hướng nhìn mặt cắt (xác định hướng nhìn & chiều sâu vùng cắt)", (Action<V3>)((V3 p3) =>
			{
				double num4 = (p3.X - v3_0.X) * nx + (p3.Y - v3_0.Y) * ny;
				int num5 = ((!(num4 < 0.0)) ? 1 : (-1));
				double num6 = nx * (double)num5;
				double num7 = ny * (double)num5;
				double double_ = Math.Max(800.0, Math.Round(Math.Abs(num4) / 50.0) * 50.0);
				lmDMJnLKpXM.Fk9Mi3GBJST(v3_0.X, v3_0.Y, v3_1.X, v3_1.Y, num6, num7, -350.0, double_);
				double double_2 = Math.Atan2(0.0 - num7, 0.0 - num6) * 180.0 / Math.PI;
				((HtSteelViewport3D)p7NMRznrUB4).xKQMDFGj4Af(double_2, 0.0, "Mặt cắt 2 điểm");
			}));
		}
		else
		{
			lmDMJnLKpXM.StatusText = "Hai điểm mặt cắt quá gần nhau.";
		}
	}

	[CompilerGenerated]
	private void SbsMRvw6QdM(V3 v3_0)
	{
		lmDMJnLKpXM.CtxMCfjuBcu(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z));
	}

	[CompilerGenerated]
	private void O7eMRBkwOF3(V3 v3_0)
	{
		lmDMJnLKpXM.SplitAtPoint(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z));
	}

	[CompilerGenerated]
	private void m34MRG8DFSJ(string string_0, string? boundaryId)
	{
		lmDMJnLKpXM.q5GMCd0G31M(string_0, boundaryId);
		V36hGkhVaU3();
	}

	[CompilerGenerated]
	private void WhGMRhLE0Lr(V3 v3_0, V3 v3_1)
	{
		lmDMJnLKpXM.gmjMin9iv76(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z));
		WXahGApvX8D();
	}

	[CompilerGenerated]
	private void rf2MRwZeUjw(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, HtPoint3 htPoint3_2)
	{
		lmDMJnLKpXM.ao8MisvuZmi(htPoint3_0, htPoint3_1, htPoint3_2);
		FIBhGFSqqJF();
	}

	[CompilerGenerated]
	private void JpfMRQISfRU(V3 v3_0, V3 v3_1)
	{
		lmDMJnLKpXM.MRWMiH7lDrM(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z), ((HtSteelViewport3D)p7NMRznrUB4).HCnMbSovo6h());
		XMChGYyMxyg();
	}

	[CompilerGenerated]
	private void NCsMR6HWINu(string string_0)
	{
		lmDMJnLKpXM.UtqMiUKdMpj(string_0);
	}

	[CompilerGenerated]
	private void Xa5MRrVVwIq(V3 v3_0)
	{
		lmDMJnLKpXM.uX7MCg2vhEP(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z));
		cmyhGO3MLSl();
	}

	[CompilerGenerated]
	private void vQgMRXKB31M(V3 v3_0, V3 v3_1)
	{
		lmDMJnLKpXM.qJZMCaBo2CA(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z));
		ApKhGqrN6k6();
	}

	[CompilerGenerated]
	private void RHbMR0IcRKx(V3 v3_0, V3 v3_1)
	{
		lmDMJnLKpXM.Q5kMCKktVLQ(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z));
		f36hGgEJaWe();
	}

	[CompilerGenerated]
	private void EjnMR25uDBU(string string_0, string? idB)
	{
		if (!string.IsNullOrEmpty(string_0) && !string.IsNullOrEmpty(idB))
		{
			lmDMJnLKpXM.EqUMCEpKVue(string_0, idB);
			cTPhGaXjpjV();
		}
	}

	[CompilerGenerated]
	private void xhvMRfyJZVf(V3 v3_0, V3 v3_1)
	{
		lmDMJnLKpXM.yilMC4Dk9Uy(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z));
		fd6hGKXiKVU();
	}

	[CompilerGenerated]
	private void SerMRIuFYVL(V3 v3_0, V3 v3_1)
	{
		lmDMJnLKpXM.fQMMilW8Pfs(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z), new HtPoint3(v3_1.X, v3_1.Y, v3_1.Z));
	}

	[CompilerGenerated]
	private void ISVMRyKTBIX(V3 v3_0)
	{
		lmDMJnLKpXM.EZpMiMkvCtY(new HtPoint3(v3_0.X, v3_0.Y, v3_0.Z));
	}

	[CompilerGenerated]
	private void hR8MRSsTuTN(string string_0, string? p2)
	{
		lmDMJnLKpXM.D4vMCoh5Isr(string_0, p2);
		nGDhGoCJkED();
	}

	[CompilerGenerated]
	private void wCmMRW4dDRs(List<string> list_0)
	{
		lmDMJnLKpXM.lm8MCDy1aK4(list_0);
	}

	[CompilerGenerated]
	private void vPOMR8NbWV0()
	{
		lmDMJnLKpXM.o3AMiL9MJL9();
	}

	[CompilerGenerated]
	private void b9XMR5SsiD3()
	{
		lmDMJnLKpXM.SelectionMode = "single";
	}

	[CompilerGenerated]
	private void fAGMRuLWtiN()
	{
		lmDMJnLKpXM.SelectionMode = "component";
	}

	[CompilerGenerated]
	private void DoEMR1O5FgI()
	{
		lmDMJnLKpXM.SelectionMode = "assembly";
	}

	[CompilerGenerated]
	private void I91MR7E4ANQ()
	{
		lmDMJnLKpXM.SelectionMode = "frame";
	}

	[CompilerGenerated]
	private void kB1MROh6JH6()
	{
		yIJhGuiKTge(bool_1: false);
	}

	[CompilerGenerated]
	private void OrBMRqMfvSL()
	{
		yIJhGuiKTge(bool_1: true);
	}

	[CompilerGenerated]
	private void MRpMRgan9sc()
	{
		lmDMJnLKpXM.ReplicateAlongYGridsCommand.Execute(null);
	}

	[CompilerGenerated]
	private void DcZMRa4DECZ()
	{
		lmDMJnLKpXM.MirrorSelectionCommand.Execute(null);
	}

	[CompilerGenerated]
	private void d9BMRKwDfCa()
	{
		lmDMJnLKpXM.CWNMCwsWkWe();
	}

	[CompilerGenerated]
	private void nQWMRE0asof()
	{
		lmDMJnLKpXM.tEjMCQsteL7();
	}

	[CompilerGenerated]
	private void BICMR4mXHLO()
	{
		lmDMJnLKpXM.FlipMemberDirectionCommand.Execute(null);
	}

	[CompilerGenerated]
	private void a69MRoZ1Wf2()
	{
		lmDMJnLKpXM.XkPMCImeAPD();
	}

	[CompilerGenerated]
	private void gcJMRkDIVle()
	{
		lmDMJnLKpXM.cxkMCrMG9yK();
	}

	[CompilerGenerated]
	private void BcsMRA87nbQ()
	{
		nEGhhnI9XbY("eave");
	}

	[CompilerGenerated]
	private void SRGMRFaB344()
	{
		nEGhhnI9XbY("apex");
	}

	[CompilerGenerated]
	private void KQRMRYIoHvT()
	{
		nEGhhnI9XbY("splice");
	}

	[CompilerGenerated]
	private void kV5MRdWMKHP()
	{
		nEGhhnI9XbY("base");
	}

	[CompilerGenerated]
	private void hFMMRpFdL3R()
	{
		nEGhhnI9XbY("girt");
	}

	internal static bool ewUcRkQWdlvELiJkwowe()
	{
		return NMDVcrQWYgZCX9xVaNO9 == null;
	}
}

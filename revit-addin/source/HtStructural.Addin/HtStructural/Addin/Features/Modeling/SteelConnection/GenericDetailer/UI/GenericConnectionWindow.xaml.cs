using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Drawing;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Revit;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.Truss.UI;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.UI;

public partial class GenericConnectionWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private readonly GenericConnectionViewModel A3aTjz0PIIJ;

	private readonly List<ConnectionPlaneCanvas> QaQTNVClIyi = new List<ConnectionPlaneCanvas>();

	private readonly GcDraftingExportHandler? yDkTNn0qlo8;

	private readonly ExternalEvent? rJTTNs2udyA;

	private readonly GcRevitIntegrationHandler? pjfTNHC5uVY;

	private readonly ExternalEvent? TDHTNUtFEr5;

	private bool uOUTNLhZqde;

	internal static object yZ1a0BrlE7vhIppjq2o0;

	public GenericConnectionWindow()
		: this(null, null)
	{
	}

	public GenericConnectionWindow(GcDraftingExportHandler? gcDraftingExportHandler_1, ExternalEvent? externalEvent_2, GcRevitIntegrationHandler? gcRevitIntegrationHandler_1 = null, ExternalEvent? externalEvent_3 = null)
	{
		InitializeComponent();
		yDkTNn0qlo8 = gcDraftingExportHandler_1;
		rJTTNs2udyA = externalEvent_2;
		pjfTNHC5uVY = gcRevitIntegrationHandler_1;
		TDHTNUtFEr5 = externalEvent_3;
		A3aTjz0PIIJ = new GenericConnectionViewModel();
		DataContext = A3aTjz0PIIJ;
		if (pjfTNHC5uVY != null)
		{
			pjfTNHC5uVY.SetWindowVisibility = (bool bool_2) =>
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					if (!bool_2)
					{
						Hide();
					}
					else
					{
						WindowState = WindowState.Normal;
						Show();
						Activate();
					}
				}));
			};
			pjfTNHC5uVY.MembersPicked = (PickedMembersResult pickedMembersResult_0) =>
			{
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					A3aTjz0PIIJ.WG3TMEPmJ2U(pickedMembersResult_0);
					((UIElement)PickRevitButton).IsEnabled = true;
				}), Array.Empty<object>());
			};
			pjfTNHC5uVY.SheetsLoaded = (List<KeyValuePair<string, string>> list_1) =>
			{
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					A3aTjz0PIIJ.ODdTMy7oQuJ(list_1);
				}), Array.Empty<object>());
			};
			pjfTNHC5uVY.Completed = (string string_0) =>
			{
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					A3aTjz0PIIJ.Status = string_0;
					((UIElement)PickRevitButton).IsEnabled = true;
					((UIElement)Create3DRevitButton).IsEnabled = true;
				}), Array.Empty<object>());
			};
		}
		QaQTNVClIyi.Add(CanvasXZ);
		QaQTNVClIyi.Add(CanvasYZ);
		QaQTNVClIyi.Add(CanvasXY);
		foreach (ConnectionPlaneCanvas item in QaQTNVClIyi)
		{
			item.PolygonCompleted += w8mTjiPLJ4n;
			item.BoltPointPlaced += BPqTjeOooUh;
			item.MemberCompleted += OrwTjlJBOOQ;
			item.WeldCompleted += (ConnectionPlaneCanvas connectionPlaneCanvas_0, V2 v2_0, V2 v2_1) =>
			{
				A3aTjz0PIIJ.kubT9n3Yqk0(connectionPlaneCanvas_0.Plane, v2_0, v2_1);
			};
			item.PartClicked += zhGTjM6w313;
			item.PartSelected += (ConnectionPlaneCanvas connectionPlaneCanvas_0, string string_0, bool bool_2) =>
			{
				A3aTjz0PIIJ.UJFT96roToU(string_0, bool_2);
			};
			item.BoxSelected += (ConnectionPlaneCanvas connectionPlaneCanvas_0, List<string> list_1, bool bool_2) =>
			{
				A3aTjz0PIIJ.FCLT9rhIfST(list_1, bool_2);
			};
			item.PlateVertexDragStarted += (PlatePart platePart_0) =>
			{
				A3aTjz0PIIJ.xbvT9lS8tQV(platePart_0);
			};
			item.PlateVertexDragEnded += (PlatePart platePart_0) =>
			{
				A3aTjz0PIIJ.Pt2T9MLZ5Gc();
			};
			item.PlateCloneRequested += (ConnectionPlaneCanvas connectionPlaneCanvas_0, PlatePart platePart_0, V2 v2_0) =>
			{
				A3aTjz0PIIJ.n7vT9yO8HUO(platePart_0, v2_0);
			};
			item.EdgeLengthEditRequested += HDdTj9QijcI;
			item.DeleteRequested += (ConnectionPlaneCanvas connectionPlaneCanvas_0) =>
			{
				A3aTjz0PIIJ.ti1T90rf7V5();
			};
		}
		Viewport3DHost.PartPicked += (string string_0) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			A3aTjz0PIIJ.UJFT96roToU(string_0, (Keyboard.Modifiers & (ModifierKeys)2) > 0);
		};
		Viewport3DHost.WeldClick3D += (string string_0, V3 v3_0, V3 v3_1, bool bool_2) =>
		{
			A3aTjz0PIIJ.hVAT9sYOg7y(string_0, v3_0, v3_1, bool_2);
		};
		A3aTjz0PIIJ.SceneRebuilt += TegTjCJy5lu;
		A3aTjz0PIIJ.SampleLoaded += () =>
		{
			foreach (ConnectionPlaneCanvas item2 in QaQTNVClIyi)
			{
				item2.WJJTidSoL19();
			}
			Viewport3DHost.jJDTlAtjKqx();
		};
		A3aTjz0PIIJ.PropertyChanged += ymqTjHkrB8D;
		A3aTjz0PIIJ.DrawingRebuilt += () =>
		{
			DrawingPreview.jC5TLyVUq44(A3aTjz0PIIJ.CurrentPage, bool_19: false);
		};
		DrawingPreview.TagsMoved += (List<TagMoveOffset> list_1) =>
		{
			A3aTjz0PIIJ.TUsTM4iVJvD(list_1);
		};
		DrawingPreview.TagAnchorMoved += (TagAnchorMove tagAnchorMove_0) =>
		{
			A3aTjz0PIIJ.mXgTMoId6pH(tagAnchorMove_0);
		};
		DrawingPreview.DimsMoved += (List<DimMoveOffset> list_1) =>
		{
			A3aTjz0PIIJ.CqWTMAlW31W(list_1);
		};
		DrawingPreview.BlockMoved += (BlockMoveInfo blockMoveInfo_0) =>
		{
			A3aTjz0PIIJ.xxuTMFsGgLL(blockMoveInfo_0);
		};
		DrawingPreview.BlockSelected += (string string_0) =>
		{
			A3aTjz0PIIJ.Status = "Đang chọn khung [" + string_0 + "]. Giữ chuột trái kéo tới vị trí bất kỳ trên bản vẽ.";
		};
		DrawingPreview.DeleteRequested += (List<SheetAnnotationLayer> list_1) =>
		{
			A3aTjz0PIIJ.l8oTMY8NOBp(list_1);
		};
		DrawingPreview.ManualDimsAdded += (int int_0, List<V2[]> list_1, bool bool_2, double double_0) =>
		{
			A3aTjz0PIIJ.YC2TMzPEnPr(int_0, list_1, bool_2, double_0);
		};
		DrawingPreview.SectionCutAdded += (int int_0, bool bool_2, double double_0, int int_1, double double_1) =>
		{
			A3aTjz0PIIJ.TO2TMkYttZh(int_0, bool_2, double_0, int_1, double_1);
		};
		DrawingPreview.ManualTagAdded += (int int_0, bool bool_2, V2 v2_0, double double_0, double double_1) =>
		{
			A3aTjz0PIIJ.s7DTMt8UUUC(int_0, bool_2, v2_0, double_0, double_1);
		};
		DrawingPreview.DimTextEditRequested += c9QTjZcYGcn;
		DrawingPreview.TagTextEditRequested += XEtTjPfvNup;
		DrawingPreview.SelectionChanged += (int int_0) =>
		{
			if (int_0 > 0)
			{
				A3aTjz0PIIJ.Status = $"Đang chọn {int_0} chú thích. Kéo khung chữ hoặc kéo chấm tròn màu xanh ở đầu mũi tên để dời chân Leader.";
			}
		};
		PreviewKeyDown += Window_PreviewKeyDown;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			TegTjCJy5lu();
		};
	}

	private void ymqTjHkrB8D(object? sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		if (propertyName == null)
		{
			return;
		}
		switch (propertyName.Length)
		{
		case 9:
		case 13:
			break;
		case 14:
			if (!(propertyName == "SelectedPartId"))
			{
				break;
			}
			goto IL_00c5;
		case 7:
		{
			char c = propertyName[5];
			if (c == 'X')
			{
				if (!(propertyName == "DepthXZ") && !(propertyName == "DepthXY"))
				{
					break;
				}
			}
			else if (c != 'Y' || !(propertyName == "DepthYZ"))
			{
				break;
			}
			goto IL_0030;
		}
		case 11:
		{
			char c = propertyName[0];
			if (c == 'C')
			{
				if (propertyName == "CurrentPage")
				{
					DrawingPreview.jC5TLyVUq44(A3aTjz0PIIJ.CurrentPage, bool_19: false);
				}
				break;
			}
			if (c != 'F' || !(propertyName == "FilterPlate"))
			{
				break;
			}
			goto IL_0030;
		}
		case 12:
		{
			char c = propertyName[0];
			if (c != 'F')
			{
				if (c != 'S' || !(propertyName == "SelectedPart"))
				{
					break;
				}
				goto IL_00c5;
			}
			if (!(propertyName == "FilterMember"))
			{
				break;
			}
			goto IL_0030;
		}
		case 8:
		{
			char c = propertyName[5];
			if (c == 'n')
			{
				if (!(propertyName == "GridSnap"))
				{
					break;
				}
			}
			else if (c != 't' || !(propertyName == "GridStep"))
			{
				break;
			}
			goto IL_0030;
		}
		case 10:
			{
				char c = propertyName[6];
				if (c == 'B')
				{
					if (!(propertyName == "FilterBolt"))
					{
						break;
					}
				}
				else if (c != 'W' || !(propertyName == "FilterWeld"))
				{
					break;
				}
				goto IL_0030;
			}
			IL_0030:
			YE0TjLmBqyt();
			break;
			IL_00c5:
			p1lTjUj1L3A();
			break;
		}
	}

	private void p1lTjUj1L3A()
	{
		foreach (ConnectionPlaneCanvas item in QaQTNVClIyi)
		{
			item.SelectedPartId = A3aTjz0PIIJ.SelectedPartId;
			item.SelectedPartIds.Clear();
			foreach (string selectedPartId in A3aTjz0PIIJ.SelectedPartIds)
			{
				item.SelectedPartIds.Add(selectedPartId);
			}
			item.InvalidateVisual();
		}
		Viewport3DHost.jB3TlkIDnqo(A3aTjz0PIIJ.SelectedPartId, A3aTjz0PIIJ.SelectedPartIds);
	}

	private void YE0TjLmBqyt()
	{
		foreach (ConnectionPlaneCanvas item in QaQTNVClIyi)
		{
			item.GridStep = A3aTjz0PIIJ.GridStep;
			item.GridSnap = A3aTjz0PIIJ.GridSnap;
			item.CurrentDepth = A3aTjz0PIIJ.YH8T9eMEFwH(item.Plane);
			item.FilterMember = A3aTjz0PIIJ.FilterMember;
			item.FilterPlate = A3aTjz0PIIJ.FilterPlate;
			item.FilterBolt = A3aTjz0PIIJ.FilterBolt;
			item.FilterWeld = A3aTjz0PIIJ.FilterWeld;
			item.InvalidateVisual();
		}
	}

	private void TegTjCJy5lu()
	{
		YE0TjLmBqyt();
		foreach (ConnectionPlaneCanvas item in QaQTNVClIyi)
		{
			item.SelectedPartId = A3aTjz0PIIJ.SelectedPartId;
			item.SelectedPartIds.Clear();
			foreach (string selectedPartId in A3aTjz0PIIJ.SelectedPartIds)
			{
				item.SelectedPartIds.Add(selectedPartId);
			}
			item.TFNTiYKGTdj(A3aTjz0PIIJ.Model, A3aTjz0PIIJ.Solids);
		}
		Viewport3DHost.U9TTloFwl5I(A3aTjz0PIIJ.Solids, A3aTjz0PIIJ.SelectedPartId, A3aTjz0PIIJ.SelectedPartIds);
	}

	private void w8mTjiPLJ4n(ConnectionPlaneCanvas connectionPlaneCanvas_0, List<V2> list_1)
	{
		A3aTjz0PIIJ.SjRT9G1L0iq(connectionPlaneCanvas_0.Plane, list_1);
	}

	private void BPqTjeOooUh(ConnectionPlaneCanvas connectionPlaneCanvas_0, V2 v2_0)
	{
		A3aTjz0PIIJ.ztLT9hSvFWv(connectionPlaneCanvas_0.Plane, v2_0);
	}

	private void OrwTjlJBOOQ(ConnectionPlaneCanvas connectionPlaneCanvas_0, V2 v2_0, V2 v2_1)
	{
		A3aTjz0PIIJ.FHQT9QpLiaD(connectionPlaneCanvas_0.Plane, v2_0, v2_1);
	}

	private void zhGTjM6w313(ConnectionPlaneCanvas connectionPlaneCanvas_0, string string_0)
	{
		A3aTjz0PIIJ.UJFT96roToU(string_0);
	}

	private void HDdTj9QijcI(ConnectionPlaneCanvas connectionPlaneCanvas_0, PlatePart platePart_0, int int_0)
	{
		int count = platePart_0.Outline.Count;
		if (int_0 >= 0 && int_0 < count)
		{
			double length = (platePart_0.Outline[(int_0 + 1) % count] - platePart_0.Outline[int_0]).Length;
			TrussTextInputDialog trussTextInputDialog2 = new TrussTextInputDialog("Chỉnh kích thước cạnh " + platePart_0.Name, $"Nhập chiều dài chính xác cho cạnh #{int_0 + 1} (mm):", length.ToString("0.#", CultureInfo.InvariantCulture))
			{
				Owner = this
			};
			if (trussTextInputDialog2.ShowDialog() == true && double.TryParse(trussTextInputDialog2.Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && result > 1.0)
			{
				platePart_0.SetEdgeLength(int_0, result);
				A3aTjz0PIIJ.Status = $"Đã cập nhật cạnh #{int_0 + 1} của {platePart_0.Name} = {result:0.#} mm.";
			}
		}
	}

	private void h2WTjxTKAee(object sender, RoutedEventArgs e)
	{
		if (A3aTjz0PIIJ == null || !(sender is RadioButton { Tag: string tag }) || !Enum.TryParse<CanvasTool>(tag, out var result))
		{
			return;
		}
		A3aTjz0PIIJ.Tool = result;
		foreach (ConnectionPlaneCanvas item in QaQTNVClIyi)
		{
			item.Tool = result;
		}
		if (Viewport3DHost != null)
		{
			Viewport3DHost.Tool = result;
		}
	}

	private void X91TjmsDXCD(object sender, SelectionChangedEventArgs e)
	{
		if (e.OriginalSource != PlaneTabs)
		{
			return;
		}
		foreach (ConnectionPlaneCanvas item in QaQTNVClIyi)
		{
			item.EdFTipwPUow();
		}
		bool flag = ((Selector)PlaneTabs).SelectedItem == DrawingTab;
		A3aTjz0PIIJ.DrawingActive = flag;
		if (!flag)
		{
			int selectedIndex = ((Selector)PlaneTabs).SelectedIndex;
			A3aTjz0PIIJ.ActivePlane = ((selectedIndex == 1) ? PartPlane.YZ : ((selectedIndex == 2) ? PartPlane.XY : PartPlane.XZ));
		}
		if (flag)
		{
			A3aTjz0PIIJ.IPRTMqB3E3x();
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				DrawingPreview.jC5TLyVUq44(A3aTjz0PIIJ.CurrentPage, bool_19: true);
			}), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private void nEmTjjWGcpB(object sender, RoutedEventArgs e)
	{
		A3aTjz0PIIJ.lmTTM1HVWZ2(Viewport3DHost.Yaw, Viewport3DHost.Pitch);
	}

	private void GHhTjNcsvrq(object sender, RoutedEventArgs e)
	{
		DrawingPreview.UHPTLW4mpda();
	}

	private void ui8TjcgZ0yr(object sender, RoutedEventArgs e)
	{
		if (DrawingPreview != null && sender is RadioButton { Tag: string tag })
		{
			if (Enum.TryParse<DrawEditMode>(tag, out var result))
			{
				DrawingPreview.Mode = result;
			}
			switch (result)
			{
			case DrawEditMode.DimH:
			case DrawEditMode.DimV:
				A3aTjz0PIIJ.Status = "Dim thủ công: click 2 điểm (tự bắt đầu mút nét), click lần 3 đặt vị trí đường dim. Click tiếp để dim chuỗi, Esc / chuột phải để kết thúc.";
				break;
			case DrawEditMode.SectionH:
			case DrawEditMode.SectionV:
				A3aTjz0PIIJ.Status = "Tạo mặt cắt: Click lần 1 trên Mặt đứng / Mặt cạnh / Mặt bằng để đặt đường cắt; di chuột xác định hướng nhìn + vùng nhìn sâu rồi Click lần 2 để tạo Mặt cắt.";
				break;
			case DrawEditMode.TagPlate:
				A3aTjz0PIIJ.Status = "Ghi chú bản mã / cấu kiện (Tag BM): Click lần 1 vào cạnh hoặc mặt tấm bản mã (tự nhận PL1, PL2...), di chuột và Click lần 2 để đặt nhãn.";
				break;
			case DrawEditMode.TagWeld:
				A3aTjz0PIIJ.Status = "Ghi chú đường hàn (Tag hàn): Click lần 1 vào vị trí đường hàn (tự nhận z6, z8...), di chuột và Click lần 2 để đặt ký hiệu đường hàn.";
				break;
			}
		}
	}

	private void BnqTjTrZIgk(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag })
		{
			if (DrawingPreview.SelectedCount < 2)
			{
				A3aTjz0PIIJ.Status = "Chọn ít nhất 2 nhãn / dim (Ctrl+click hoặc quét khung) để gióng thẳng.";
			}
			else
			{
				DrawingPreview.YFsTLFUR06R(tag);
			}
		}
	}

	private void DvdTj3SCgmy(object sender, RoutedEventArgs e)
	{
		if (DrawingPreview.SelectedCount != 0)
		{
			A3aTjz0PIIJ.l8oTMY8NOBp(DrawingPreview.Selected.ToList());
		}
	}

	private void c9QTjZcYGcn(SheetAnnotationLayer sheetAnnotationLayer_0)
	{
		SceneDimension? dim = sheetAnnotationLayer_0.Dim;
		object obj;
		if (dim != null)
		{
			obj = dim.Text;
			if (obj != null)
			{
				goto IL_0017;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0017;
		IL_0017:
		string string_ = (string)obj;
		TrussTextInputDialog trussTextInputDialog2 = new TrussTextInputDialog("Sửa chữ kích thước", "Chữ hiển thị (để trống = số đo thật):", string_)
		{
			Owner = this
		};
		if (trussTextInputDialog2.ShowDialog() == true)
		{
			A3aTjz0PIIJ.XJwTMdYsswJ(sheetAnnotationLayer_0, trussTextInputDialog2.Value);
		}
	}

	private void XEtTjPfvNup(SheetAnnotationLayer sheetAnnotationLayer_0)
	{
		string string_ = ((sheetAnnotationLayer_0.Kind != AnnItemKind.Weld) ? "Sửa nội dung nhãn chi tiết" : "Sửa chữ ký hiệu đường hàn");
		string string_2 = ((sheetAnnotationLayer_0.Kind != AnnItemKind.Weld) ? "Nội dung nhãn (vd: PL1, PL2 (t=12), C1):" : "Chiều cao / ghi chú đường hàn (vd: z6, z8, a6):");
		TrussTextInputDialog trussTextInputDialog2 = new TrussTextInputDialog(string_, string_2, sheetAnnotationLayer_0.Text)
		{
			Owner = this
		};
		if (trussTextInputDialog2.ShowDialog() == true && !string.IsNullOrWhiteSpace(trussTextInputDialog2.Value))
		{
			A3aTjz0PIIJ.r2MTMpiEOYi(sheetAnnotationLayer_0, trussTextInputDialog2.Value);
		}
	}

	private void lcUTjRjDqUJ(object sender, RoutedEventArgs e)
	{
		if ((sender as FrameworkElement)?.DataContext is WeldPart weldPart)
		{
			weldPart.FlipLeg1();
		}
	}

	private void OfkTjJHRlJa(object sender, RoutedEventArgs e)
	{
		if ((sender as FrameworkElement)?.DataContext is WeldPart weldPart)
		{
			weldPart.FlipLeg2();
		}
	}

	private void Y5aTjDZSCIi(object sender, RoutedEventArgs e)
	{
		if ((sender as FrameworkElement)?.DataContext is BoltGroup boltGroup_)
		{
			A3aTjz0PIIJ.Nx0T9w0YQI8(boltGroup_);
		}
	}

	private void FXATjbjakW3(object sender, RoutedEventArgs e)
	{
		foreach (ConnectionPlaneCanvas item in QaQTNVClIyi)
		{
			if (item.HasActiveDraft && item.JuuTitKZQxP())
			{
				return;
			}
		}
		A3aTjz0PIIJ.Undo();
	}

	private void OfRTjvsneqN(object sender, RoutedEventArgs e)
	{
		foreach (ConnectionPlaneCanvas item in QaQTNVClIyi)
		{
			if (item.X7BTizf0naO())
			{
				return;
			}
		}
		A3aTjz0PIIJ.Redo();
	}

	private void i9fTjBjXnma(object sender, RoutedEventArgs e)
	{
		if (pjfTNHC5uVY != null && TDHTNUtFEr5 != null)
		{
			pjfTNHC5uVY.Action = GcRevitAction.PickMembers;
			((UIElement)PickRevitButton).IsEnabled = false;
			A3aTjz0PIIJ.Status = "Hãy chọn các cấu kiện Cột / Dầm tại nút liên kết trên màn hình Revit...";
			TDHTNUtFEr5.Raise();
		}
		else
		{
			A3aTjz0PIIJ.Status = "Không có kết nối Revit (ExternalEvent) để chọn cấu kiện.";
		}
	}

	private void gabTjGfcMKp(object sender, RoutedEventArgs e)
	{
		if (pjfTNHC5uVY != null && TDHTNUtFEr5 != null)
		{
			A3aTjz0PIIJ.mwpT9ueRfrs();
			pjfTNHC5uVY.Action = GcRevitAction.CreateDirectShapes;
			pjfTNHC5uVY.Model = A3aTjz0PIIJ.Model;
			pjfTNHC5uVY.Solids = A3aTjz0PIIJ.Solids.ToList();
			((UIElement)Create3DRevitButton).IsEnabled = false;
			A3aTjz0PIIJ.Status = "Đang tạo khối 3D DirectShape trong Revit...";
			TDHTNUtFEr5.Raise();
		}
		else
		{
			A3aTjz0PIIJ.Status = "Không có kết nối Revit (ExternalEvent) để tạo 3D.";
		}
	}

	public void iu2TjhM7uEh(Document? document_0)
	{
		if (document_0 == null)
		{
			return;
		}
		try
		{
			List<KeyValuePair<string, string>> ienumerable_ = GcRevitIntegrationHandler.y8HTNGEHLBI(document_0);
			A3aTjz0PIIJ.ODdTMy7oQuJ(ienumerable_);
		}
		catch
		{
		}
	}

	private void rYxTjw29Gog(object sender, RoutedEventArgs e)
	{
		if (pjfTNHC5uVY == null || TDHTNUtFEr5 == null)
		{
			A3aTjz0PIIJ.Status = "Không có kết nối Revit để tải danh sách Sheet.";
			return;
		}
		pjfTNHC5uVY.Action = GcRevitAction.LoadSheets;
		TDHTNUtFEr5.Raise();
	}

	private void bbuTjQWIH5U(object sender, RoutedEventArgs e)
	{
		if (yDkTNn0qlo8 == null || rJTTNs2udyA == null)
		{
			A3aTjz0PIIJ.Status = "Không có kết nối Revit (ExternalEvent) để xuất bản vẽ.";
			return;
		}
		A3aTjz0PIIJ.IPRTMqB3E3x();
		if (A3aTjz0PIIJ.Pages.Count == 0)
		{
			A3aTjz0PIIJ.Status = "Chưa có hình chiếu để xuất.";
			return;
		}
		yDkTNn0qlo8.Pages = A3aTjz0PIIJ.Pages;
		yDkTNn0qlo8.FrameScale = A3aTjz0PIIJ.Sheet.FrameScale;
		yDkTNn0qlo8.ConnectionName = A3aTjz0PIIJ.ConnectionName;
		yDkTNn0qlo8.SheetPrefix = A3aTjz0PIIJ.Sheet.SheetPrefix;
		yDkTNn0qlo8.TargetSheetNumber = A3aTjz0PIIJ.Sheet.TargetSheetNumber;
		yDkTNn0qlo8.SheetsUpdated = (List<KeyValuePair<string, string>> list_1) =>
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				A3aTjz0PIIJ.ODdTMy7oQuJ(list_1);
			}), Array.Empty<object>());
		};
		yDkTNn0qlo8.Completed = (string string_0) =>
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				A3aTjz0PIIJ.Status = string_0;
				((UIElement)ExportRevitButton).IsEnabled = true;
			}), Array.Empty<object>());
		};
		((UIElement)ExportRevitButton).IsEnabled = false;
		A3aTjz0PIIJ.Status = "Đang xuất bản vẽ sang Revit...";
		rJTTNs2udyA.Raise();
	}

	private void jqlTj6K5EFy(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag })
		{
			if (tag == "fit")
			{
				Viewport3DHost.jJDTlAtjKqx();
			}
			else
			{
				Viewport3DHost.zxsTlFouIJP(tag);
			}
		}
	}

	private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		if ((int)e.Key != 6 || !(Keyboard.FocusedElement is System.Windows.Controls.TextBox textBox))
		{
			if ((Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)0 || Keyboard.FocusedElement is System.Windows.Controls.TextBox)
			{
				return;
			}
			if ((int)e.Key != 69)
			{
				if ((int)e.Key == 68)
				{
					OfRTjvsneqN(this, new RoutedEventArgs());
					e.Handled = true;
				}
			}
			else
			{
				FXATjbjakW3(this, new RoutedEventArgs());
				e.Handled = true;
			}
		}
		else
		{
			textBox.GetBindingExpression(System.Windows.Controls.TextBox.TextProperty)?.UpdateSource();
			e.Handled = true;
		}
	}


	[CompilerGenerated]
	private void lrgTjr3RQ2A(bool bool_2)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			if (!bool_2)
			{
				Hide();
			}
			else
			{
				WindowState = WindowState.Normal;
				Show();
				Activate();
			}
		}));
	}

	[CompilerGenerated]
	private void OX3TjXtU78g(PickedMembersResult pickedMembersResult_0)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			A3aTjz0PIIJ.WG3TMEPmJ2U(pickedMembersResult_0);
			((UIElement)PickRevitButton).IsEnabled = true;
		}), Array.Empty<object>());
	}

	[CompilerGenerated]
	private void NkcTj0MFZVE(List<KeyValuePair<string, string>> list_1)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			A3aTjz0PIIJ.ODdTMy7oQuJ(list_1);
		}), Array.Empty<object>());
	}

	[CompilerGenerated]
	private void NUGTj27LLko(string string_0)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			A3aTjz0PIIJ.Status = string_0;
			((UIElement)PickRevitButton).IsEnabled = true;
			((UIElement)Create3DRevitButton).IsEnabled = true;
		}), Array.Empty<object>());
	}

	[CompilerGenerated]
	private void dEATjfVggRp(ConnectionPlaneCanvas connectionPlaneCanvas_0, V2 v2_0, V2 v2_1)
	{
		A3aTjz0PIIJ.kubT9n3Yqk0(connectionPlaneCanvas_0.Plane, v2_0, v2_1);
	}

	[CompilerGenerated]
	private void eSHTjI9SwNN(ConnectionPlaneCanvas connectionPlaneCanvas_0, string string_0, bool bool_2)
	{
		A3aTjz0PIIJ.UJFT96roToU(string_0, bool_2);
	}

	[CompilerGenerated]
	private void pCwTjyRV7M1(ConnectionPlaneCanvas connectionPlaneCanvas_0, List<string> list_1, bool bool_2)
	{
		A3aTjz0PIIJ.FCLT9rhIfST(list_1, bool_2);
	}

	[CompilerGenerated]
	private void zFsTjSa8bB9(PlatePart platePart_0)
	{
		A3aTjz0PIIJ.xbvT9lS8tQV(platePart_0);
	}

	[CompilerGenerated]
	private void YA3TjWfnhl2(PlatePart platePart_0)
	{
		A3aTjz0PIIJ.Pt2T9MLZ5Gc();
	}

	[CompilerGenerated]
	private void G91Tj8CCiWx(ConnectionPlaneCanvas connectionPlaneCanvas_0, PlatePart platePart_0, V2 v2_0)
	{
		A3aTjz0PIIJ.n7vT9yO8HUO(platePart_0, v2_0);
	}

	[CompilerGenerated]
	private void CYVTj5g6EH1(ConnectionPlaneCanvas connectionPlaneCanvas_0)
	{
		A3aTjz0PIIJ.ti1T90rf7V5();
	}

	[CompilerGenerated]
	private void BeRTju15DVB(string string_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		A3aTjz0PIIJ.UJFT96roToU(string_0, (Keyboard.Modifiers & (ModifierKeys)2) > 0);
	}

	[CompilerGenerated]
	private void F2iTj1ixEam(string string_0, V3 v3_0, V3 v3_1, bool bool_2)
	{
		A3aTjz0PIIJ.hVAT9sYOg7y(string_0, v3_0, v3_1, bool_2);
	}

	[CompilerGenerated]
	private void GC6Tj7sLDEc()
	{
		foreach (ConnectionPlaneCanvas item in QaQTNVClIyi)
		{
			item.WJJTidSoL19();
		}
		Viewport3DHost.jJDTlAtjKqx();
	}

	[CompilerGenerated]
	private void AuATjOiKexj()
	{
		DrawingPreview.jC5TLyVUq44(A3aTjz0PIIJ.CurrentPage, bool_19: false);
	}

	[CompilerGenerated]
	private void oH2Tjq3dykT(List<TagMoveOffset> list_1)
	{
		A3aTjz0PIIJ.TUsTM4iVJvD(list_1);
	}

	[CompilerGenerated]
	private void pxxTjgvxLYg(TagAnchorMove tagAnchorMove_0)
	{
		A3aTjz0PIIJ.mXgTMoId6pH(tagAnchorMove_0);
	}

	[CompilerGenerated]
	private void tcPTjaoKL1n(List<DimMoveOffset> list_1)
	{
		A3aTjz0PIIJ.CqWTMAlW31W(list_1);
	}

	[CompilerGenerated]
	private void lvbTjKEDfNU(BlockMoveInfo blockMoveInfo_0)
	{
		A3aTjz0PIIJ.xxuTMFsGgLL(blockMoveInfo_0);
	}

	[CompilerGenerated]
	private void sFjTjEcEf0e(string string_0)
	{
		A3aTjz0PIIJ.Status = "Đang chọn khung [" + string_0 + "]. Giữ chuột trái kéo tới vị trí bất kỳ trên bản vẽ.";
	}

	[CompilerGenerated]
	private void Ge1Tj4K0I38(List<SheetAnnotationLayer> list_1)
	{
		A3aTjz0PIIJ.l8oTMY8NOBp(list_1);
	}

	[CompilerGenerated]
	private void oA1TjoNdVBx(int int_0, List<V2[]> list_1, bool bool_2, double double_0)
	{
		A3aTjz0PIIJ.YC2TMzPEnPr(int_0, list_1, bool_2, double_0);
	}

	[CompilerGenerated]
	private void ecgTjk5bVf4(int int_0, bool bool_2, double double_0, int int_1, double double_1)
	{
		A3aTjz0PIIJ.TO2TMkYttZh(int_0, bool_2, double_0, int_1, double_1);
	}

	[CompilerGenerated]
	private void KJsTjAOAbTA(int int_0, bool bool_2, V2 v2_0, double double_0, double double_1)
	{
		A3aTjz0PIIJ.s7DTMt8UUUC(int_0, bool_2, v2_0, double_0, double_1);
	}

	[CompilerGenerated]
	private void nyXTjFT07fd(int int_0)
	{
		if (int_0 > 0)
		{
			A3aTjz0PIIJ.Status = $"Đang chọn {int_0} chú thích. Kéo khung chữ hoặc kéo chấm tròn màu xanh ở đầu mũi tên để dời chân Leader.";
		}
	}

	[CompilerGenerated]
	private void es9TjYfHTGm(object sender, RoutedEventArgs e)
	{
		TegTjCJy5lu();
	}

	[CompilerGenerated]
	private void cDBTjdJjRqe()
	{
		DrawingPreview.jC5TLyVUq44(A3aTjz0PIIJ.CurrentPage, bool_19: true);
	}

	[CompilerGenerated]
	private void DZoTjpvWS6n(List<KeyValuePair<string, string>> list_1)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			A3aTjz0PIIJ.ODdTMy7oQuJ(list_1);
		}), Array.Empty<object>());
	}

	[CompilerGenerated]
	private void hX1TjtvIowD(string string_0)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			A3aTjz0PIIJ.Status = string_0;
			((UIElement)ExportRevitButton).IsEnabled = true;
		}), Array.Empty<object>());
	}

	internal static bool UVRceUrl43PEZmueQMbM()
	{
		return yZ1a0BrlE7vhIppjq2o0 == null;
	}
}

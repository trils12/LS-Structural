using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Slab.Summary;
using HtStructural.Addin.Features.Annotation.Tag.RebarInfo;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

public partial class SlabDetailingWindow : BaseWindow, IComponentConnector
{
	private Point WWVs2VaUZX2;

	private bool Yrps2ni7G3X;

	[CompilerGenerated]
	private SlabDrawingCanvas l3Gs2sfBD8t;

	private ScaleTransform CanvasScale;

	private TranslateTransform EeKs2Hq5Z4Q;

	private SlabDetailingExternalHandler sCts2UbQw9E;

	private ExternalEvent lABs2LLWSjY;

	private bool ykYs2Cpd7il;

	internal static object VyZHwmwMObxoU5igUdbN;

	public SlabDrawingCanvas SlabCanvas
	{
		[CompilerGenerated]
		get
		{
			return l3Gs2sfBD8t;
		}
		[CompilerGenerated]
		private set
		{
			l3Gs2sfBD8t = value;
		}
	}

	private SlabDetailingViewModel VM => DataContext as SlabDetailingViewModel;

	public SlabDetailingWindow()
	{
		InitializeComponent();
		SlabCanvas = new SlabDrawingCanvas();
		SlabCanvas.ClipToBounds = true;
		SlabCanvas.IsHitTestVisible = false;
		SlabCanvas.SizeChanged += w1es0GvgKtX;
		TransformGroup transformGroup = new TransformGroup();
		CanvasScale = new ScaleTransform
		{
			ScaleX = 1.0,
			ScaleY = 1.0
		};
		EeKs2Hq5Z4Q = new TranslateTransform
		{
			X = 0.0,
			Y = 0.0
		};
		transformGroup.Children.Add(CanvasScale);
		transformGroup.Children.Add(EeKs2Hq5Z4Q);
		SlabCanvas.RenderTransform = transformGroup;
		((Panel)SlabCanvasContainer).Children.Add(SlabCanvas);
	}

	protected override void OnClosed(EventArgs e)
	{
		if (sCts2UbQw9E != null)
		{
			sCts2UbQw9E.Completed -= kXEs0aCrHd7;
		}
		lABs2LLWSjY?.Dispose();
		lABs2LLWSjY = null;
		sCts2UbQw9E = null;
		base.OnClosed(e);
		VM?.UFHHqH3NTfA();
	}

	internal void vpAs0BPmEV7(SlabDetailingExternalHandler slabDetailingExternalHandler_1, ExternalEvent externalEvent_1)
	{
		sCts2UbQw9E = slabDetailingExternalHandler_1 ?? throw new ArgumentNullException("handler");
		lABs2LLWSjY = externalEvent_1 ?? throw new ArgumentNullException("externalEvent");
		sCts2UbQw9E.Completed += kXEs0aCrHd7;
	}

	private void w1es0GvgKtX(object sender, SizeChangedEventArgs e)
	{
		if (VM != null)
		{
			VM.PlanetCanvas = SlabCanvas;
			VM.UpdateCanvas();
		}
	}

	private void iZCs0he4PhT(object sender, RoutedEventArgs e)
	{
		CanvasScale.ScaleX = 1.0;
		CanvasScale.ScaleY = 1.0;
		EeKs2Hq5Z4Q.X = 0.0;
		EeKs2Hq5Z4Q.Y = 0.0;
		VM?.UpdateCanvas();
	}

	private void JbMs0w5EhTC(object sender, RoutedEventArgs e)
	{
		CanvasScale.ScaleX = 1.0;
		CanvasScale.ScaleY = 1.0;
		EeKs2Hq5Z4Q.X = 0.0;
		EeKs2Hq5Z4Q.Y = 0.0;
		VM?.UpdateCanvas();
	}

	private void qJws0Qqp2jE(object sender, RoutedEventArgs e)
	{
		if (VM != null && PanelsGrid != null)
		{
			List<SlabPanel> list_ = ((MultiSelector)PanelsGrid).SelectedItems.Cast<SlabPanel>().ToList();
			VM.DWJHgx08uf4(list_);
		}
	}

	private void Uc5s06cjVLJ(object sender, RoutedEventArgs e)
	{
		VM?.bY0HgNL65dJ();
	}

	private void gLMs0rqyDPv(object sender, RoutedEventArgs e)
	{
		VM?.fCmHgcwKPl8();
	}

	private void lb4s0XPJLJl(object sender, RoutedEventArgs e)
	{
		if (VM != null)
		{
			List<SlabRebarSummaryRow> list_ = VM.YxIHq9FwcMP();
			SlabRebarInfoSummaryWindow slabRebarInfoSummaryWindow = new SlabRebarInfoSummaryWindow(VM, list_);
			slabRebarInfoSummaryWindow.Owner = this;
			slabRebarInfoSummaryWindow.ShowDialog();
		}
	}

	private void z1ds009n5dB(object sender, RoutedEventArgs e)
	{
		if (VM != null && PanelsGrid != null)
		{
			List<SlabPanel> list_ = ((MultiSelector)PanelsGrid).SelectedItems.Cast<SlabPanel>().ToList();
			VM.IppHgm6clAk(list_);
		}
	}

	private void J2os02MMLRG(object sender, RoutedEventArgs e)
	{
		if (VM == null)
		{
			return;
		}
		switch (MessageBox.Show("Bạn có muốn tự động gộp panel cho TOÀN BỘ các tầng không?\n\nYes: Áp dụng cho TẤT CẢ các tầng.\nNo: Chỉ áp dụng cho tầng HIỆN TẠI.\nCancel: Hủy lệnh.", "Xác nhận gộp panel", MessageBoxButton.YesNoCancel, MessageBoxImage.Question))
		{
		case MessageBoxResult.Cancel:
			break;
		default:
			VM.FgnHgjRd8Q0();
			break;
		case MessageBoxResult.Yes:
		{
			SlabDetailingSlab selectedSlab = VM.Model.SelectedSlab;
			foreach (SlabDetailingSlab slab in VM.Model.SlabList)
			{
				VM.Model.SelectedSlab = slab;
				VM.FgnHgjRd8Q0(bool_28: true);
			}
			VM.Model.SelectedSlab = selectedSlab;
			VM.UpdateCanvas();
			MessageBox.Show("Đã gộp panel cho toàn bộ các tầng.", Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			break;
		}
		}
	}

	private void uN3s0fMYIGg(object sender, RoutedEventArgs e)
	{
		VM?.ENtHq7vQxpA();
	}

	private void lngs0IR4alY(object sender, RoutedEventArgs e)
	{
		VM?.pBhHqzZ7pun();
	}

	private void Fels0yAYxWL(object sender, RoutedEventArgs e)
	{
		VM?.f5pHgVHO6f9();
	}

	private void Fiis0S9y0YQ(object sender, RoutedEventArgs e)
	{
		if (VM != null)
		{
			VM.ShowTopPreview = !VM.ShowTopPreview;
			if (VM.ShowTopPreview)
			{
				VM.PhKHgo5OMtW();
			}
			VM.UpdateCanvas();
		}
	}

	private void BfEs0WWLQa1(object sender, RoutedEventArgs e)
	{
		if (VM != null)
		{
			VM.ShowTopLayerPreview = !VM.ShowTopLayerPreview;
			VM.UpdateCanvas();
		}
	}

	private void wY9s08j5u8S(object sender, RoutedEventArgs e)
	{
		if (VM != null)
		{
			VM.ShowBottomPreview = !VM.ShowBottomPreview;
			VM.UpdateCanvas();
		}
	}

	private void ruXs05lq0IZ(object sender, RoutedEventArgs e)
	{
		VM?.XMyHOtA0m2U(SlabDrawingMode.Bottom);
	}

	private void KSds0ublPEv(object sender, RoutedEventArgs e)
	{
		VM?.XMyHOtA0m2U(SlabDrawingMode.Top);
	}

	private void ouZs01YnUHM(object sender, RoutedEventArgs e)
	{
		VM?.XMyHOtA0m2U(SlabDrawingMode.HatWithDistribution);
	}

	private void Xlqs07FddHX(object sender, RoutedEventArgs e)
	{
		VM?.XMyHOtA0m2U(SlabDrawingMode.TwoLayers);
	}

	private void Sf8s0OkDUWy(object sender, RoutedEventArgs e)
	{
		UVjs0gY2WKD(SlabDetailingExternalRequest.CreateReinforcement);
	}

	private void TBfs0qpQ9Lg(object sender, RoutedEventArgs e)
	{
		if (VM != null)
		{
			UVjs0gY2WKD(SlabDetailingExternalRequest.LoadRebarParameters);
		}
	}

	private void UVjs0gY2WKD(SlabDetailingExternalRequest slabDetailingExternalRequest_0)
	{
		if (sCts2UbQw9E == null || lABs2LLWSjY == null)
		{
			MessageBox.Show("External Event chưa được khởi tạo.", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		else if (sCts2UbQw9E.wIliYYXEg0A(slabDetailingExternalRequest_0))
		{
			IsEnabled = false;
			ExternalEventRequest externalEventRequest;
			try
			{
				externalEventRequest = lABs2LLWSjY.Raise();
			}
			catch (Exception ex)
			{
				sCts2UbQw9E.CPHiYduPWgi();
				IsEnabled = true;
				MessageBox.Show(ex.Message, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			if (externalEventRequest != ExternalEventRequest.Accepted)
			{
				sCts2UbQw9E.CPHiYduPWgi();
				IsEnabled = true;
				MessageBox.Show("Revit chưa nhận được yêu cầu. Vui lòng thử lại.", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show("Tool đang xử lý một yêu cầu khác.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void kXEs0aCrHd7(SlabDetailingExternalRequest slabDetailingExternalRequest_0, List<string> list_0, Exception exception_0)
	{
		IsEnabled = true;
		Activate();
		if (exception_0 == null)
		{
			switch (slabDetailingExternalRequest_0)
			{
			case SlabDetailingExternalRequest.CreateReinforcement:
				RZKs0KMUw4N();
				break;
			case SlabDetailingExternalRequest.LoadRebarParameters:
				if (VM != null)
				{
					AssignRebarInfoWindow assignRebarInfoWindow2 = new AssignRebarInfoWindow
					{
						Owner = this,
						WindowStartupLocation = WindowStartupLocation.CenterOwner
					};
					assignRebarInfoWindow2.d3KDgQGut0(VM.CurrentInfoSettings, list_0 ?? new List<string>());
					if (assignRebarInfoWindow2.ShowDialog() == true)
					{
						VM.CurrentInfoSettings = assignRebarInfoWindow2.Settings;
						MessageBox.Show("Đã lưu cấu hình. Nhấn 'Bố trí thép' để áp dụng.", Strings.Common_Dialog_Notice);
					}
				}
				break;
			}
		}
		else
		{
			MessageBox.Show(exception_0.Message, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void RZKs0KMUw4N()
	{
		if (VM == null)
		{
			return;
		}
		string text = ((VM.LastRebarCount <= 0) ? "Không có thanh thép nào được tạo." : $"Đã tạo thành công {VM.LastRebarCount} thanh thép.");
		if (VM.IsCreate2DPresentation)
		{
			text = (VM.UseBendingDetail2D ? (text + $"\nTrình bày 2D: {VM.LastBendingDetailCount} Bending Detail, {VM.LastSpreadRegionCount} vùng rải, {VM.LastRebarTagCount} Rebar Tag, {VM.Last2DDimensionCount} Dim neo sàn.") : (text + $"\nTrình bày 2D: {VM.Last2DItemCount} Detail Item, {VM.LastRebarTagCount} Rebar Tag, {VM.Last2DDimensionCount} Dim neo sàn."));
			if (VM.Last2DSingleSkippedCount > 0)
			{
				text += $"\nĐã bỏ qua {VM.Last2DSingleSkippedCount} Rebar Single khi trình bày 2D.";
			}
			if (!string.IsNullOrWhiteSpace(VM.Last2DWarning))
			{
				text = text + "\n" + VM.Last2DWarning;
			}
		}
		MessageBox.Show(text, Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void Wi5s0EOQtEg(object sender, MouseWheelEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!(sender is FrameworkElement))
		{
			return;
		}
		Point position = e.GetPosition(SlabCanvas);
		double num = ((e.Delta <= 0) ? 0.9 : 1.1);
		double num2 = CanvasScale.ScaleX * num;
		if (num2 >= 0.2 && !(num2 > 10.0))
		{
			EeKs2Hq5Z4Q.X -= position.X * (num - 1.0) * CanvasScale.ScaleX;
			EeKs2Hq5Z4Q.Y -= position.Y * (num - 1.0) * CanvasScale.ScaleY;
			CanvasScale.ScaleX = num2;
			CanvasScale.ScaleY = num2;
			if (VM != null)
			{
				VM.ZoomLevel = num2;
			}
		}
	}

	private void fTws04NuihZ(object sender, MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (e.MiddleButton == MouseButtonState.Pressed)
		{
			Yrps2ni7G3X = true;
			WWVs2VaUZX2 = e.GetPosition(this);
			(sender as FrameworkElement)?.CaptureMouse();
		}
	}

	private void RIks0otNEUr(object sender, MouseEventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (Yrps2ni7G3X && e.MiddleButton == MouseButtonState.Pressed)
		{
			Point position = e.GetPosition(this);
			EeKs2Hq5Z4Q.X += position.X - WWVs2VaUZX2.X;
			EeKs2Hq5Z4Q.Y += position.Y - WWVs2VaUZX2.Y;
			WWVs2VaUZX2 = position;
		}
	}

	private void bC9s0kKx5vs(object sender, MouseButtonEventArgs e)
	{
		if (Yrps2ni7G3X)
		{
			Yrps2ni7G3X = false;
			(sender as FrameworkElement)?.ReleaseMouseCapture();
		}
	}

	private void wV1s0Ab5xhr(object sender, RoutedEventArgs e)
	{
		if (VM != null)
		{
			MessageBox.Show((!VM.IsPickingEdge) ? "Đã tắt chế độ Pick Edge." : "Chế độ Pick Edge: Click chuột trái vào cạnh panel trên canvas để align L/4 song song với cạnh đó.", "Pick Edge", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void wqjs0Flum1D(object sender, RoutedEventArgs e)
	{
		if (VM != null)
		{
			MessageBox.Show(VM.IsPickingFullSpan ? "Chế độ Neo Tới Cạnh:\n1. Click đầu thanh thép mũ đại diện làm điểm nguồn.\n2. Click cạnh panel hoặc cạnh dầm cần neo tới.\n\nĐầu thanh sẽ dừng tại cạnh đích trừ cover. Chọn lại đúng cặp nguồn–đích để xóa liên kết." : "Đã tắt chế độ Neo Tới Cạnh.", "Neo Tới Cạnh", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void U4Ys0YIfipb(object sender, RoutedEventArgs e)
	{
		if (VM != null)
		{
			if (VM.IsPickingPanels)
			{
				VM.SelectedPanelsForMerging.Clear();
			}
			if (VM.IsPickingPanels)
			{
				MessageBox.Show("Chế độ Gộp Panel: Click chuột trái vào các ô sàn trên canvas để chọn, sau đó nhấn 'Xác nhận Gộp'.", "Gộp Panel", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
	}

	private void KcEs0dxfpvt(object sender, RoutedEventArgs e)
	{
		if (VM != null)
		{
			MessageBox.Show(VM.IsPickingSkipEdge ? "Chế độ Chọn Thanh Bỏ:\n1. Chọn Xem thép mũ, Xem thép trên hoặc Xem thép dưới.\n2. Click liên tiếp các thanh đại diện cần bỏ; thanh được chọn sẽ chuyển màu vàng.\n3. Click lại để bỏ chọn hoặc nhấn Xác nhận bỏ để áp dụng cả nhóm.\n\nNhấn Esc để hủy nhóm đang chọn." : "Đã tắt chế độ Chọn Thanh Bỏ.", "Chọn Thanh Bỏ", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void aCqs0ppbPH9(object sender, MouseButtonEventArgs e)
	{
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (VM == null || e.LeftButton != MouseButtonState.Pressed)
		{
			return;
		}
		object panelsGrid = PanelsGrid;
		object obj;
		if (panelsGrid == null)
		{
			obj = null;
		}
		else
		{
			IList selectedItems = ((MultiSelector)panelsGrid).SelectedItems;
			obj = ((selectedItems != null) ? selectedItems.Cast<SlabPanel>().ToList() : null);
		}
		List<SlabPanel> list_ = (List<SlabPanel>)obj;
		if (!VM.IsPickingAxisEdge)
		{
			if (VM.IsPickingEdge)
			{
				Point position = e.GetPosition(SlabCanvas);
				VM.FVeHqEK6RyX(position.X, position.Y, list_);
			}
			else if (!VM.IsPickingFullSpan)
			{
				if (!VM.IsPickingSkipEdge)
				{
					if (VM.IsPickingPanels)
					{
						Point position2 = e.GetPosition(SlabCanvas);
						VM.iWtHqpgpYUZ(position2.X, position2.Y);
					}
					else if (VM.IsPickingZoneJoin)
					{
						Point position3 = e.GetPosition(SlabCanvas);
						VM.jqRHqg33qK7(position3.X, position3.Y);
					}
				}
				else
				{
					Point position4 = e.GetPosition(SlabCanvas);
					VM.RCaHqtdmmeQ(position4.X, position4.Y);
				}
			}
			else
			{
				Point position5 = e.GetPosition(SlabCanvas);
				VM.pkRHq40gESy(position5.X, position5.Y, list_);
			}
		}
		else
		{
			Point position6 = e.GetPosition(SlabCanvas);
			VM.gqSHqK4oZT0(position6.X, position6.Y);
		}
	}

	private void DFGs0t8YoSP(object sender, RoutedEventArgs e)
	{
		if (VM != null)
		{
			MessageBox.Show((!VM.IsPickingZoneJoin) ? "Đã tắt chế độ Nối vùng rải." : "Chế độ Nối vùng rải:\n1. Click vào một thanh thép của vùng rải NGUỒN (vùng có chiều dài đúng) — thanh đó sẽ sáng vàng.\n2. Click vào một thanh thép của vùng bị LẺ.\n\nVùng lẻ sẽ được kéo dài theo vùng nguồn. Thao tác này chỉ kéo dài, không bao giờ cắt ngắn thép.\nLệnh áp dụng cho cả thép dưới, thép trên và thép mũ.\n\nCần có thanh thép hiện trên canvas mới pick được: bật 'Vẽ' cho lớp thép và tích 'Hiện phương X/Y'.\nNhấn Esc để thoát.", "Nối vùng rải", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void I8bs0zDEyBb(object sender, RoutedEventArgs e)
	{
		VM?.mV8HqqT73tr();
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 13 && VM != null && (VM.IsPickingEdge || VM.IsPickingFullSpan || VM.IsPickingPanels || VM.IsPickingSkipEdge || VM.IsPickingZoneJoin))
		{
			VM.IsPickingEdge = false;
			VM.IsPickingFullSpan = false;
			VM.IsPickingPanels = false;
			VM.IsPickingSkipEdge = false;
			VM.IsPickingZoneJoin = false;
			VM.SelectedPanelsForMerging.Clear();
			e.Handled = true;
		}
	}


	internal static bool tocTIwwMqRMSd6uoeB93()
	{
		return VyZHwmwMObxoU5igUdbN == null;
	}
}

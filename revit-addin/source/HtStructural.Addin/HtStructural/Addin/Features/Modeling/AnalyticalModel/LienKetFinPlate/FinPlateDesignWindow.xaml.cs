using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public partial class FinPlateDesignWindow : BaseWindow, IComponentConnector
{
	private readonly FinPlateDesignViewModel thlxhwI4Kax;

	[CompilerGenerated]
	private Action<FinPlateConnectionItem> YKExhQCQWDW;

	private System.Windows.Point? EUJxh6O9ZPL;

	private System.Windows.Point? J6jxhra5cKN;

	private System.Windows.Point? G1pxhXT5IHS;

	private Vector qtMxh0hiKTX;

	private Vector IEOxh2L0OVc;

	private double ll2xhf5NVTe = 1.0;

	private double YTxxhIlLwdN = -0.9;

	private double mVYxhyhTj6w = 0.45;

	private double TpNxhSZYRNq = 1100.0;

	private double SSwxhW2aUI0 = 1.0;

	private bool Taqxh8DRf4l;

	private bool RV2xh5BgcFf;

	internal static object Mj5bQp69SmPcrUqSSkiE;

	public event Action<FinPlateConnectionItem> ReadRevitRequested
	{
		[CompilerGenerated]
		add
		{
			Action<FinPlateConnectionItem> action = YKExhQCQWDW;
			Action<FinPlateConnectionItem> action2;
			do
			{
				action2 = action;
				Action<FinPlateConnectionItem> value2 = (Action<FinPlateConnectionItem>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref YKExhQCQWDW, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<FinPlateConnectionItem> action = YKExhQCQWDW;
			Action<FinPlateConnectionItem> action2;
			do
			{
				action2 = action;
				Action<FinPlateConnectionItem> value2 = (Action<FinPlateConnectionItem>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref YKExhQCQWDW, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public FinPlateDesignWindow(FinPlateDesignViewModel finPlateDesignViewModel_1)
	{
		FinPlateDesignWindow QBnbJWsOpcN = this;
		thlxhwI4Kax = finPlateDesignViewModel_1;
		InitializeComponent();
		DataContext = finPlateDesignViewModel_1;
		finPlateDesignViewModel_1.SceneChanged += zxTxG71tIGO;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			QBnbJWsOpcN.Fit();
		};
		Closed += (object? sender, EventArgs e) =>
		{
			finPlateDesignViewModel_1.SceneChanged -= QBnbJWsOpcN.zxTxG71tIGO;
		};
	}

	private void zpjxGPRWFDd(Action action_2)
	{
		try
		{
			action_2();
		}
		catch (Exception ex)
		{
			thlxhwI4Kax.Status = "Lỗi: " + ex.Message;
		}
	}

	private void HUkxGROHSxA()
	{
		if (!((DataGrid)LoadsGrid).CommitEdit(DataGridEditingUnit.Cell, true) || !((DataGrid)LoadsGrid).CommitEdit(DataGridEditingUnit.Row, true) || c3CxGJNh7Iu((DependencyObject)(object)this))
		{
			throw new InvalidOperationException("Sửa ô dữ liệu không hợp lệ trước khi tiếp tục.");
		}
	}

	private static bool c3CxGJNh7Iu(DependencyObject dependencyObject_0)
	{
		if (Validation.GetHasError(dependencyObject_0))
		{
			return true;
		}
		int num = 0;
		while (true)
		{
			if (num >= VisualTreeHelper.GetChildrenCount(dependencyObject_0))
			{
				return false;
			}
			if (c3CxGJNh7Iu(VisualTreeHelper.GetChild(dependencyObject_0, num)))
			{
				break;
			}
			num++;
		}
		return true;
	}

	private void YqWxGDQGDxA(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			thlxhwI4Kax.Calculate(all: false);
		});
	}

	private void u5gxGbC9xpN(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			thlxhwI4Kax.Calculate(all: true);
		});
	}

	private void PdhxGvKIl6i(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			thlxhwI4Kax.Add();
			Fit();
		});
	}

	private void aEixGB4Xjjr(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			thlxhwI4Kax.u8txBTZ1c9N();
		});
	}

	private void KtFxGGKJpKu(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			thlxhwI4Kax.p27xBltBN7h();
		});
	}

	private void D12xGhvdVeg(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			thlxhwI4Kax.UxuxBivl2LV();
		});
	}

	private void O3AxGwH0gFa(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			thlxhwI4Kax.fjvxBeTg7Zx();
		});
	}

	private void ECDxGQTpRJP(object sender, TextChangedEventArgs e)
	{
		if (!Taqxh8DRf4l && IsLoaded && sender is TextBox { IsKeyboardFocusWithin: not false })
		{
			thlxhwI4Kax.sC1xBxkjFBf();
		}
	}

	private void P0yxG6gQ4V5(object sender, DataGridCellEditEndingEventArgs e)
	{
		if (IsLoaded)
		{
			thlxhwI4Kax.sC1xBxkjFBf();
		}
	}

	private void iH5xGrn12b6(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			thlxhwI4Kax.Loads?.Add(new FinPlateCombo
			{
				Name = "ULS" + (thlxhwI4Kax.Loads.Count + 1),
				N = 0.0,
				V = 0.0
			});
		});
	}

	private void V4xxGXhb3AG(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			if (((Selector)LoadsGrid).SelectedItem is FinPlateCombo item)
			{
				thlxhwI4Kax.Loads.Remove(item);
			}
		});
	}

	private void wFpxG0HK3ue(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Bảng kiểm toán CSV (Excel)|*.csv"
			};
			FinPlateInput input = thlxhwI4Kax.Input;
			object obj;
			if (input == null)
			{
				obj = null;
			}
			else
			{
				obj = input.ConnectionId;
				if (obj != null)
				{
					goto IL_0035;
				}
			}
			obj = "Report";
			goto IL_0035;
			IL_0035:
			saveFileDialog.FileName = "FinPlate_" + (string?)obj + ".csv";
			SaveFileDialog saveFileDialog2 = saveFileDialog;
			if (saveFileDialog2.ShowDialog(this) == true)
			{
				thlxhwI4Kax.XDFxB3r9YWn(saveFileDialog2.FileName);
			}
		});
	}

	private void uRQxG2UZPTP(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			FinPlateReportBuilder.s4ixBtg9p04(thlxhwI4Kax.MYsxBZONh9c());
		});
	}

	private void ipOxGfahe1t(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			Clipboard.SetText(string.IsNullOrEmpty(thlxhwI4Kax.FullExplanationText) ? FinPlateReportBuilder.hyJxB4nFcQ3(thlxhwI4Kax.MYsxBZONh9c()) : thlxhwI4Kax.FullExplanationText);
			thlxhwI4Kax.Status = "Đã sao chép thuyết minh vào Clipboard.";
		});
	}

	private void Q5xxGIrnxTN(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void ILTxGyZEN4q(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Cấu hình liên kết (*.json)|*.json"
			};
			FinPlateInput input = thlxhwI4Kax.Input;
			object obj;
			if (input != null)
			{
				obj = input.ConnectionId;
				if (obj != null)
				{
					goto IL_0034;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Preset";
			goto IL_0034;
			IL_0034:
			saveFileDialog.FileName = "FinPlate_" + (string?)obj + ".json";
			SaveFileDialog saveFileDialog2 = saveFileDialog;
			if (saveFileDialog2.ShowDialog(this) == true)
			{
				thlxhwI4Kax.Save(saveFileDialog2.FileName);
			}
		});
	}

	private void L9OxGSKXvhK(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "Cấu hình liên kết (*.json)|*.json"
			};
			if (openFileDialog.ShowDialog(this) == true)
			{
				thlxhwI4Kax.Load(openFileDialog.FileName);
				Fit();
			}
		});
	}

	private void CAxxGWxoFKt(object sender, RoutedEventArgs e)
	{
		uRQxG2UZPTP(sender, e);
	}

	private void DHPxG8VaCq8(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void FP5xG5ibVZ1(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			if (YKExhQCQWDW == null || thlxhwI4Kax.Input == null)
			{
				throw new InvalidOperationException("Chức năng chọn dầm cần chạy trong phiên làm việc Revit.");
			}
			YKExhQCQWDW(thlxhwI4Kax.Selected);
		});
	}

	private void LCfxGuUn8Af(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			List<string> list = FinPlateEtabsReader.mpWxGiNaKgY();
			thlxhwI4Kax.EtabsCombos.Clear();
			foreach (string item in list)
			{
				thlxhwI4Kax.EtabsCombos.Add(new FinPlateEtabsComboItem
				{
					Name = item
				});
			}
			thlxhwI4Kax.Status = "Chọn các tổ hợp ULS cần nạp; sau đó chọn frame dầm phụ trong ETABS.";
		});
	}

	private void TbQxG1yjNTX(object sender, RoutedEventArgs e)
	{
		zpjxGPRWFDd(() =>
		{
			HUkxGROHSxA();
			if (thlxhwI4Kax.Input == null)
			{
				throw new InvalidOperationException("Thêm một nút mẫu trước khi nạp.");
			}
			List<FinPlateSavedItem> list = FinPlateEtabsReader.VnSxGlcsmU5((from c in thlxhwI4Kax.EtabsCombos
				where c.Selected
				select c.Name).ToList(), thlxhwI4Kax.Input);
			foreach (FinPlateSavedItem item in list)
			{
				thlxhwI4Kax.Add(item.Input, item.Combos);
			}
			thlxhwI4Kax.Status = "Đã nạp " + list.Count + " đầu dầm từ ETABS. Kiểm tra station, hướng trục và điểm đặt tải.";
		});
	}

	private Brush Brush(string key)
	{
		return (TryFindResource(key) as Brush) ?? Brushes.Gray;
	}

	private Color Color(string key)
	{
		return (Brush(key) as SolidColorBrush)?.Color ?? Colors.Gray;
	}

	private void zxTxG71tIGO()
	{
		if (!IsLoaded || Taqxh8DRf4l)
		{
			return;
		}
		Taqxh8DRf4l = true;
		try
		{
			Scene.Content = FinPlate3DPreviewBuilder.YLbxBuRnghE(thlxhwI4Kax.Input, Color("TextMutedBrush"), Color("PrimaryBrush"), Color("GoldBrush"), Color("PrimaryLightBrush"));
			hPKxGOQSWUb();
			rhkxGq9IyT8();
			Lkaxh9Y25td();
		}
		catch (Exception ex)
		{
			thlxhwI4Kax.Status = "Không thể dựng preview: " + ex.Message;
		}
		finally
		{
			Taqxh8DRf4l = false;
		}
	}

	private void hPKxGOQSWUb()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (IsLoaded)
		{
			FinPlate3DPreviewBuilder.fVZxBgTf9kk(Drawing, thlxhwI4Kax.Input, thlxhwI4Kax.SelectedCombo, ((FrameworkElement)DrawingHost).ActualWidth, ((FrameworkElement)DrawingHost).ActualHeight, ll2xhf5NVTe, qtMxh0hiKTX, Brush("TextMutedBrush"), Brush("PrimaryLightBrush"), Brush("GoldBrush"), Brush("TextPrimaryBrush"));
		}
	}

	private void rhkxGq9IyT8()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (IsLoaded && BoltAnalysisCanvas != null)
		{
			FinPlate3DPreviewBuilder.HkQxBaLPipI((Canvas)BoltAnalysisCanvas, thlxhwI4Kax.Input, thlxhwI4Kax.SelectedCombo, ((FrameworkElement)BoltAnalysisCanvas).ActualWidth, ((FrameworkElement)BoltAnalysisCanvas).ActualHeight, SSwxhW2aUI0, IEOxh2L0OVc, Brush("PrimaryBrush"), Brush("TextPrimaryBrush"), Brush("TextPrimaryBrush"), Brush("PrimaryLightBrush"), Brush("GoldBrush"), Brush("ErrorBrush"));
		}
	}

	private void NpVxGgLuq8Y(object sender, RoutedEventArgs e)
	{
		SSwxhW2aUI0 = Math.Min(10.0, SSwxhW2aUI0 * 1.2);
		rhkxGq9IyT8();
	}

	private void Sx0xGaIUkqP(object sender, RoutedEventArgs e)
	{
		SSwxhW2aUI0 = Math.Max(0.2, SSwxhW2aUI0 / 1.2);
		rhkxGq9IyT8();
	}

	private void OvXxGKA1KK1(object sender, RoutedEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		SSwxhW2aUI0 = 1.0;
		IEOxh2L0OVc = default;
		rhkxGq9IyT8();
	}

	private void G0RxGECkL8W(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)BoltAnalysisHost);
		double sSwxhW2aUI = SSwxhW2aUI0;
		SSwxhW2aUI0 = Math.Max(0.2, Math.Min(10.0, SSwxhW2aUI0 * ((e.Delta <= 0) ? 0.8695652173913044 : 1.15)));
		Point val = new Point(((FrameworkElement)BoltAnalysisHost).ActualWidth / 2.0, ((FrameworkElement)BoltAnalysisHost).ActualHeight / 2.0);
		IEOxh2L0OVc = position - val - (position - val - IEOxh2L0OVc) * (SSwxhW2aUI0 / sSwxhW2aUI);
		rhkxGq9IyT8();
		e.Handled = true;
	}

	private void BkkxG4lavCu(object sender, MouseButtonEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle)
		{
			G1pxhXT5IHS = e.GetPosition((IInputElement)BoltAnalysisHost);
			((UIElement)BoltAnalysisHost).CaptureMouse();
			e.Handled = true;
		}
	}

	private void XMRxGoVqewE(object sender, MouseEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (G1pxhXT5IHS.HasValue)
		{
			Point position = e.GetPosition((IInputElement)BoltAnalysisHost);
			IEOxh2L0OVc += position - G1pxhXT5IHS.Value;
			G1pxhXT5IHS = position;
			rhkxGq9IyT8();
		}
	}

	private void DAFxGkK5VjP(object sender, MouseButtonEventArgs e)
	{
		G1pxhXT5IHS = null;
		((UIElement)BoltAnalysisHost).ReleaseMouseCapture();
	}

	private void UHqxGACLmKP(object sender, MouseEventArgs e)
	{
		G1pxhXT5IHS = null;
	}

	private void Fit()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ll2xhf5NVTe = 1.0;
		qtMxh0hiKTX = default;
		SSwxhW2aUI0 = 1.0;
		IEOxh2L0OVc = default;
		if (FinPlate3DPreviewBuilder.RpExB1gLJhw(thlxhwI4Kax.Input))
		{
			TpNxhSZYRNq = Math.Max(850.0, Math.Max(thlxhwI4Kax.Input.PrimaryH, thlxhwI4Kax.Input.PlateB + thlxhwI4Kax.Input.BeamStart) * 2.4);
		}
		zxTxG71tIGO();
	}

	private void QPbxGFGb7mD(object sender, RoutedEventArgs e)
	{
		Fit();
	}

	private void faKxGYOGWyj(object sender, RoutedEventArgs e)
	{
		ll2xhf5NVTe = Math.Min(10.0, ll2xhf5NVTe * 1.2);
		hPKxGOQSWUb();
	}

	private void ChgxGdhVNjP(object sender, RoutedEventArgs e)
	{
		ll2xhf5NVTe = Math.Max(0.2, ll2xhf5NVTe / 1.2);
		hPKxGOQSWUb();
	}

	private void zlLxGpF8DDu(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl)
		{
			hPKxGOQSWUb();
			rhkxGq9IyT8();
		}
	}

	private void F7TxGtISGp0(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source is TabControl)
		{
			hPKxGOQSWUb();
		}
	}

	private void eonxGz9fQnt(object sender, SizeChangedEventArgs e)
	{
		hPKxGOQSWUb();
	}

	private void m3cxhVMN7R5(object sender, SizeChangedEventArgs e)
	{
		rhkxGq9IyT8();
	}

	private void IbgxhnoWUXE(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)DrawingHost);
		double num = ll2xhf5NVTe;
		ll2xhf5NVTe = Math.Max(0.2, Math.Min(10.0, ll2xhf5NVTe * ((e.Delta <= 0) ? 0.8695652173913044 : 1.15)));
		Point val = new Point(((FrameworkElement)DrawingHost).ActualWidth / 2.0, ((FrameworkElement)DrawingHost).ActualHeight / 2.0);
		qtMxh0hiKTX = position - val - (position - val - qtMxh0hiKTX) * (ll2xhf5NVTe / num);
		hPKxGOQSWUb();
		e.Handled = true;
	}

	private void BWQxhsM3NbG(object sender, MouseButtonEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle)
		{
			EUJxh6O9ZPL = e.GetPosition((IInputElement)DrawingHost);
			((UIElement)DrawingHost).CaptureMouse();
			e.Handled = true;
		}
	}

	private void mXCxhHUD0ZT(object sender, MouseEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (EUJxh6O9ZPL.HasValue)
		{
			Point position = e.GetPosition((IInputElement)DrawingHost);
			qtMxh0hiKTX += position - EUJxh6O9ZPL.Value;
			EUJxh6O9ZPL = position;
			hPKxGOQSWUb();
		}
	}

	private void vRBxhUIuMpq(object sender, MouseButtonEventArgs e)
	{
		EUJxh6O9ZPL = null;
		((UIElement)DrawingHost).ReleaseMouseCapture();
	}

	private void SIExhLb8wWh(object sender, MouseEventArgs e)
	{
		EUJxh6O9ZPL = null;
	}

	private void YSPxhCkUDSi(object sender, MouseButtonEventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Left)
		{
			J6jxhra5cKN = e.GetPosition(this);
			((UIElement)sender).CaptureMouse();
		}
	}

	private void ntixhiNhJh3(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (J6jxhra5cKN.HasValue)
		{
			Point position = e.GetPosition(this);
			double yTxxhIlLwdN = YTxxhIlLwdN;
			double x = position.X;
			Point value = J6jxhra5cKN.Value;
			YTxxhIlLwdN = yTxxhIlLwdN + (x - value.X) * 0.008;
			double num = mVYxhyhTj6w;
			double y = position.Y;
			value = J6jxhra5cKN.Value;
			mVYxhyhTj6w = Math.Max(-1.35, Math.Min(1.35, num + (y - value.Y) * 0.008));
			J6jxhra5cKN = position;
			Lkaxh9Y25td();
		}
	}

	private void eOpxhe5umlQ(object sender, MouseButtonEventArgs e)
	{
		J6jxhra5cKN = null;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void OoixhlBoUlm(object sender, MouseEventArgs e)
	{
		J6jxhra5cKN = null;
	}

	private void ltIxhMM4NcV(object sender, MouseWheelEventArgs e)
	{
		TpNxhSZYRNq = Math.Max(100.0, Math.Min(20000.0, TpNxhSZYRNq * ((e.Delta <= 0) ? 1.1363636363636365 : 0.88)));
		Lkaxh9Y25td();
	}

	private void Lkaxh9Y25td()
	{
		Point3D point3D = new Point3D((thlxhwI4Kax.Input?.PlateB ?? 190.0) / 2.0, 0.0, 0.0);
		Vector3D vector3D = new Vector3D(TpNxhSZYRNq * Math.Cos(mVYxhyhTj6w) * Math.Cos(YTxxhIlLwdN), TpNxhSZYRNq * Math.Cos(mVYxhyhTj6w) * Math.Sin(YTxxhIlLwdN), TpNxhSZYRNq * Math.Sin(mVYxhyhTj6w));
		((ProjectionCamera)Camera).Position = point3D + vector3D;
		((ProjectionCamera)Camera).LookDirection = -vector3D;
	}


	[CompilerGenerated]
	private void LwZxhxbIZcA()
	{
		HUkxGROHSxA();
		thlxhwI4Kax.Calculate(all: false);
	}

	[CompilerGenerated]
	private void CIuxhmv0db2()
	{
		HUkxGROHSxA();
		thlxhwI4Kax.Calculate(all: true);
	}

	[CompilerGenerated]
	private void Jw1xhji0WIB()
	{
		HUkxGROHSxA();
		thlxhwI4Kax.Add();
		Fit();
	}

	[CompilerGenerated]
	private void M90xhN7IsTH()
	{
		thlxhwI4Kax.u8txBTZ1c9N();
	}

	[CompilerGenerated]
	private void bi2xhcDGtoa()
	{
		HUkxGROHSxA();
		thlxhwI4Kax.p27xBltBN7h();
	}

	[CompilerGenerated]
	private void gnfxhToZ5tR()
	{
		HUkxGROHSxA();
		thlxhwI4Kax.UxuxBivl2LV();
	}

	[CompilerGenerated]
	private void PX3xh32K10E()
	{
		HUkxGROHSxA();
		thlxhwI4Kax.fjvxBeTg7Zx();
	}

	[CompilerGenerated]
	private void PGdxhZiv45i()
	{
		HUkxGROHSxA();
		thlxhwI4Kax.Loads?.Add(new FinPlateCombo
		{
			Name = "ULS" + (thlxhwI4Kax.Loads.Count + 1),
			N = 0.0,
			V = 0.0
		});
	}

	[CompilerGenerated]
	private void I4exhPmgVAq()
	{
		if (((Selector)LoadsGrid).SelectedItem is FinPlateCombo item)
		{
			thlxhwI4Kax.Loads.Remove(item);
		}
	}

	[CompilerGenerated]
	private void PgLxhRk0CHe()
	{
		HUkxGROHSxA();
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Bảng kiểm toán CSV (Excel)|*.csv"
		};
		FinPlateInput input = thlxhwI4Kax.Input;
		object obj;
		if (input == null)
		{
			obj = null;
		}
		else
		{
			obj = input.ConnectionId;
			if (obj != null)
			{
				goto IL_0035;
			}
		}
		obj = "Report";
		goto IL_0035;
		IL_0035:
		saveFileDialog.FileName = "FinPlate_" + (string?)obj + ".csv";
		SaveFileDialog saveFileDialog2 = saveFileDialog;
		if (saveFileDialog2.ShowDialog(this) == true)
		{
			thlxhwI4Kax.XDFxB3r9YWn(saveFileDialog2.FileName);
		}
	}

	[CompilerGenerated]
	private void qEvxhJuEWqB()
	{
		HUkxGROHSxA();
		FinPlateReportBuilder.s4ixBtg9p04(thlxhwI4Kax.MYsxBZONh9c());
	}

	[CompilerGenerated]
	private void c7bxhDuwTL8()
	{
		HUkxGROHSxA();
		Clipboard.SetText(string.IsNullOrEmpty(thlxhwI4Kax.FullExplanationText) ? FinPlateReportBuilder.hyJxB4nFcQ3(thlxhwI4Kax.MYsxBZONh9c()) : thlxhwI4Kax.FullExplanationText);
		thlxhwI4Kax.Status = "Đã sao chép thuyết minh vào Clipboard.";
	}

	[CompilerGenerated]
	private void GrHxhb5kWJ4()
	{
		HUkxGROHSxA();
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Cấu hình liên kết (*.json)|*.json"
		};
		FinPlateInput input = thlxhwI4Kax.Input;
		object obj;
		if (input != null)
		{
			obj = input.ConnectionId;
			if (obj != null)
			{
				goto IL_0034;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Preset";
		goto IL_0034;
		IL_0034:
		saveFileDialog.FileName = "FinPlate_" + (string?)obj + ".json";
		SaveFileDialog saveFileDialog2 = saveFileDialog;
		if (saveFileDialog2.ShowDialog(this) == true)
		{
			thlxhwI4Kax.Save(saveFileDialog2.FileName);
		}
	}

	[CompilerGenerated]
	private void nqHxhvjmIZj()
	{
		HUkxGROHSxA();
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Cấu hình liên kết (*.json)|*.json"
		};
		if (openFileDialog.ShowDialog(this) == true)
		{
			thlxhwI4Kax.Load(openFileDialog.FileName);
			Fit();
		}
	}

	[CompilerGenerated]
	private void yLwxhBY8gRr()
	{
		HUkxGROHSxA();
		if (YKExhQCQWDW == null || thlxhwI4Kax.Input == null)
		{
			throw new InvalidOperationException("Chức năng chọn dầm cần chạy trong phiên làm việc Revit.");
		}
		YKExhQCQWDW(thlxhwI4Kax.Selected);
	}

	[CompilerGenerated]
	private void rAHxhGnj8EP()
	{
		List<string> list = FinPlateEtabsReader.mpWxGiNaKgY();
		thlxhwI4Kax.EtabsCombos.Clear();
		foreach (string item in list)
		{
			thlxhwI4Kax.EtabsCombos.Add(new FinPlateEtabsComboItem
			{
				Name = item
			});
		}
		thlxhwI4Kax.Status = "Chọn các tổ hợp ULS cần nạp; sau đó chọn frame dầm phụ trong ETABS.";
	}

	[CompilerGenerated]
	private void QELxhhYYumn()
	{
		HUkxGROHSxA();
		if (thlxhwI4Kax.Input == null)
		{
			throw new InvalidOperationException("Thêm một nút mẫu trước khi nạp.");
		}
		List<FinPlateSavedItem> list = FinPlateEtabsReader.VnSxGlcsmU5((from c in thlxhwI4Kax.EtabsCombos
			where c.Selected
			select c.Name).ToList(), thlxhwI4Kax.Input);
		foreach (FinPlateSavedItem item in list)
		{
			thlxhwI4Kax.Add(item.Input, item.Combos);
		}
		thlxhwI4Kax.Status = "Đã nạp " + list.Count + " đầu dầm từ ETABS. Kiểm tra station, hướng trục và điểm đặt tải.";
	}

	internal static bool glfl1F69W5MOV51sNB4J()
	{
		return Mj5bQp69SmPcrUqSSkiE == null;
	}
}

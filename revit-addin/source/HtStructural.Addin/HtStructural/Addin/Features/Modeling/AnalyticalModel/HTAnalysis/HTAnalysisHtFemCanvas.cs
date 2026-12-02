using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis;

public class HTAnalysisHtFemCanvas : FrameworkElement
{
	private class DrvNmqGaHiwuUwKqIBpI
	{
		public string L5FGaUxlakh = "";

		public double UlNGaL92DtM;

		public double BmIGaCFxF0E;

		public double jyrGai5jfF3;

		public double RGEGaeHc7yX;

		public double VtlGalNu48U;

		public int lvZGaMEmckI;

		public int EMKGa9ihJlM;

		public BitmapSource? qNjGaxvvixW;

		private static object kh1o33yMWb1yvc6ImdOR;

		internal static bool MVshn3yM8hxExce2xOda()
		{
			return kh1o33yMWb1yvc6ImdOR == null;
		}
	}

	private class nYodlaGamdYHqek75Unf
	{
		public string Dc2GajRZa9e = "";

		public HtVec fhTGaNWkCdm;

		public HtVec OVCGacEgGgB;

		public HtVec OeNGaTxbpZQ;

		public int OtyGa3i7fBr;

		public int Yg6GaZpTxQi;

		public BitmapSource? YpVGaP6Hd4T;

		internal static object zemNkmyMusaxNxpfgmoU;

		internal static bool S2TQjnyM1N9E9E1KrAnG()
		{
			return zemNkmyMusaxNxpfgmoU == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass97_0
	{
		public double QR0GKfsaNaV;

		public HTAnalysisHtFemCanvas F9XGKI5uStw;

		public int TtwGKy1sFP7;

		public HtFemEngine z4jGKSotZxH;

		private static _003C_003Ec__DisplayClass97_0 vb8wgty9ow0cfLCMT0Zm;

		internal Point Q1xGKrPdFfn(double x, double y, double z, double ux_mm, double uy_mm, double uz_mm)
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			double double_ = x + ux_mm / 1000.0 * QR0GKfsaNaV;
			double double_2 = y + uy_mm / 1000.0 * QR0GKfsaNaV;
			double double_3 = z + uz_mm / 1000.0 * QR0GKfsaNaV;
			return F9XGKI5uStw.OhUcJRjj6EY(double_, double_2, double_3);
		}

		internal bool ygHGKXKD9W5(HtColumn c)
		{
			return c.Story == TtwGKy1sFP7;
		}

		internal bool QupGK0HNOW2(HtBeam b)
		{
			return b.Story == TtwGKy1sFP7;
		}

		internal bool UtKGK205kp6(HtShellQuad q)
		{
			return q.Story == TtwGKy1sFP7;
		}

		internal static bool fMGtiCy9kFNoVjW8sVIC()
		{
			return vb8wgty9ow0cfLCMT0Zm == null;
		}
	}

	public static readonly DependencyProperty LN5cDvQBvxj;

	private readonly Dictionary<string, DrvNmqGaHiwuUwKqIBpI> vQ1cDBily7X = new Dictionary<string, DrvNmqGaHiwuUwKqIBpI>();

	private readonly Dictionary<string, nYodlaGamdYHqek75Unf> OQOcDGl7Fli = new Dictionary<string, nYodlaGamdYHqek75Unf>();

	private double GMKcDhW7Wor = 32.0;

	private double zDUcDwQhWtd;

	private double XBkcDQi2uK6 = 20.0;

	private double HZwcD6j8L3u = -38.0;

	private double glHcDrll6ht = 24.0;

	private Point CFHcDXdyt1B;

	private Point HchcD0EulLR;

	private bool IdLcD2iJA1Y;

	private bool c0DcDfuMLcQ;

	private bool E7wcDIM0ZsR;

	private bool QfNcDya0RQH;

	private System.Windows.Point? eancDSMaN9Z;

	private Point Mt2cDWl4ZL5;

	private HtNode? K9fcD8XVE0P;

	private System.Windows.Point? uQicD53JS4Q;

	private HtNode? Bl7cDuiEHiJ;

	private Point e0LcD1ocDH2;

	private readonly Typeface pFkcD7xubPa = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);

	private readonly Typeface jgqcDOIxaVy = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

	private bool DlycDqsSxdB;

	private object b0GcDgrpHM4;

	private int pR6cDa6Lodd = -1;

	private int JJBcDKlmlG9 = int.MinValue;

	private (double, double, double) AOKcDEj4LfZ;

	private double vldcD4uWM7T = double.NaN;

	private double qs9cDog9m30 = double.NaN;

	private double bVpcDkrL09v;

	private double Q6OcDAVjlbY;

	private double thDcDFXixlr;

	private double agucDYPoe4e;

	private static readonly Pen brbcDd6aZSr;

	private string PL0cDpI9Z2R;

	private readonly Dictionary<HtShellQuad, double[]> s0ZcDtTEeui = new Dictionary<HtShellQuad, double[]>();

	private double ipQcDz0VbBV;

	private double OjOcbVU2kH6;

	private readonly Stopwatch iRocbnRkyN2 = new Stopwatch();

	private readonly List<(string, long)> dxJcbsfm6Lb = new List<(string, long)>();

	private DateTime ItccbHbQOJU = DateTime.MinValue;

	private static object Vb49lJ6tOtj3tYL9Ii8s;

	public HTAnalysisViewModel? ViewModel
	{
		get
		{
			return (HTAnalysisViewModel)((DependencyObject)this).GetValue(LN5cDvQBvxj);
		}
		set
		{
			((DependencyObject)this).SetValue(LN5cDvQBvxj, (object)value);
		}
	}

	private Typeface _typefaceNormal => jgqcDOIxaVy;

	private static void zrHcJjNNkjc(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is HTAnalysisHtFemCanvas qgg9QjcJxRh0genUWRm6)
		{
			if (e.OldValue is HTAnalysisViewModel hTAnalysisViewModel)
			{
				hTAnalysisViewModel.RequestRedraw -= qgg9QjcJxRh0genUWRm6.InvalidateVisual;
				hTAnalysisViewModel.RequestReset3DView -= qgg9QjcJxRh0genUWRm6.BUFcJcqCXXq;
				hTAnalysisViewModel.RequestFocus3DPoint -= qgg9QjcJxRh0genUWRm6.crmcJTumUSK;
				hTAnalysisViewModel.RequestCancelDrawing -= qgg9QjcJxRh0genUWRm6.vBIcJNL1AVC;
			}
			if (e.NewValue is HTAnalysisViewModel hTAnalysisViewModel2)
			{
				hTAnalysisViewModel2.RequestRedraw += qgg9QjcJxRh0genUWRm6.InvalidateVisual;
				hTAnalysisViewModel2.RequestReset3DView += qgg9QjcJxRh0genUWRm6.BUFcJcqCXXq;
				hTAnalysisViewModel2.RequestFocus3DPoint += qgg9QjcJxRh0genUWRm6.crmcJTumUSK;
				hTAnalysisViewModel2.RequestCancelDrawing += qgg9QjcJxRh0genUWRm6.vBIcJNL1AVC;
			}
			qgg9QjcJxRh0genUWRm6.vQ1cDBily7X.Clear();
			qgg9QjcJxRh0genUWRm6.OQOcDGl7Fli.Clear();
			qgg9QjcJxRh0genUWRm6.BUFcJcqCXXq();
		}
	}

	public void vBIcJNL1AVC()
	{
		Bl7cDuiEHiJ = null;
		InvalidateVisual();
	}

	public HTAnalysisHtFemCanvas()
	{
		ClipToBounds = true;
		Focusable = true;
		RenderOptions.SetBitmapScalingMode((DependencyObject)(object)this, BitmapScalingMode.LowQuality);
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			BUFcJcqCXXq();
		};
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			InvalidateVisual();
		};
	}

	public void BUFcJcqCXXq()
	{
		vQ1cDBily7X.Clear();
		OQOcDGl7Fli.Clear();
		if (!(ActualWidth > 0.0) || ActualHeight <= 0.0)
		{
			return;
		}
		HZwcD6j8L3u = -38.0;
		glHcDrll6ht = 24.0;
		zDUcDwQhWtd = 0.0;
		XBkcDQi2uK6 = 20.0;
		if (ViewModel == null || ViewModel.Engine.Nodes.Count <= 0)
		{
			GMKcDhW7Wor = Math.Max(12.0, Math.Min(ActualWidth / 22.0, ActualHeight / 14.0));
		}
		else
		{
			List<HtNode> nodes = ViewModel.Engine.Nodes;
			double num = Math.Max(1.0, nodes.Max((HtNode n) => n.X) - nodes.Min((HtNode n) => n.X));
			double num2 = Math.Max(1.0, nodes.Max((HtNode n) => n.Y) - nodes.Min((HtNode n) => n.Y));
			double num3 = Math.Max(1.0, nodes.Max((HtNode n) => n.Z) - nodes.Min((HtNode n) => n.Z));
			double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
			double num5 = Math.Min(ActualWidth, ActualHeight);
			GMKcDhW7Wor = Math.Max(5.0, Math.Min(num5 / (num4 * 0.95), 150.0));
		}
		InvalidateVisual();
	}

	public void crmcJTumUSK(double double_13, double double_14, double double_15)
	{
		if (ActualWidth > 0.0 && ActualHeight > 0.0)
		{
			(double, double, double) tuple = veNcJ3dxucb();
			double item = tuple.Item1;
			double item2 = tuple.Item2;
			double item3 = tuple.Item3;
			double num = double_13 - item;
			double num2 = double_14 - item2;
			double num3 = double_15 - item3;
			double num4 = HZwcD6j8L3u * Math.PI / 180.0;
			double num5 = glHcDrll6ht * Math.PI / 180.0;
			double num6 = Math.Cos(num4);
			double num7 = Math.Sin(num4);
			double num8 = Math.Cos(num5);
			double num9 = Math.Sin(num5);
			double num10 = num * num6 - num2 * num7;
			double num11 = (num * num7 + num2 * num6) * num9 + num3 * num8;
			zDUcDwQhWtd = (0.0 - num10) * GMKcDhW7Wor;
			XBkcDQi2uK6 = num11 * GMKcDhW7Wor;
			GMKcDhW7Wor = Math.Max(GMKcDhW7Wor, 28.0);
			InvalidateVisual();
		}
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		if (e.ChangedButton != MouseButton.Right || (Bl7cDuiEHiJ == null && (ViewModel == null || (!ViewModel.IsBeamToolActive && !(ViewModel.ActiveTool == "drawBeam")))))
		{
			if (e.ChangedButton == MouseButton.Right || (e.ChangedButton == MouseButton.Left && Keyboard.IsKeyDown((Key)116)))
			{
				c0DcDfuMLcQ = true;
				CFHcDXdyt1B = e.GetPosition(this);
				if (e.ChangedButton == MouseButton.Right)
				{
					HchcD0EulLR = CFHcDXdyt1B;
				}
				CaptureMouse();
				Cursor = Cursors.Hand;
				e.Handled = true;
			}
			else if (e.ChangedButton == MouseButton.Middle || (e.ChangedButton == MouseButton.Left && Keyboard.IsKeyDown((Key)18)))
			{
				IdLcD2iJA1Y = true;
				CFHcDXdyt1B = e.GetPosition(this);
				CaptureMouse();
				Cursor = Cursors.SizeAll;
				e.Handled = true;
			}
			else if (e.ChangedButton != MouseButton.Left || e.ClickCount != 2)
			{
				if (e.ChangedButton != MouseButton.Left)
				{
					return;
				}
				if (ViewModel != null && (ViewModel.IsBeamToolActive || ViewModel.ActiveTool == "drawBeam") && K9fcD8XVE0P != null)
				{
					if (Bl7cDuiEHiJ == null)
					{
						Bl7cDuiEHiJ = K9fcD8XVE0P;
						ViewModel.StatusMessage = $"3D Snap: Da bat Nut #{Bl7cDuiEHiJ.Id} (Z={Bl7cDuiEHiJ.Z:F2}m). Click nut tiep theo de tao Dam.";
						InvalidateVisual();
						return;
					}
					if (K9fcD8XVE0P.Id != Bl7cDuiEHiJ.Id)
					{
						YQIcJErc97k(Bl7cDuiEHiJ, K9fcD8XVE0P);
						if (ViewModel.BeamDrawSubMode == "Continuous")
						{
							Bl7cDuiEHiJ = K9fcD8XVE0P;
						}
						else
						{
							Bl7cDuiEHiJ = null;
						}
						InvalidateVisual();
						return;
					}
				}
				E7wcDIM0ZsR = true;
				QfNcDya0RQH = false;
				eancDSMaN9Z = e.GetPosition(this);
				Mt2cDWl4ZL5 = eancDSMaN9Z.Value;
				CaptureMouse();
				e.Handled = true;
			}
			else
			{
				BUFcJcqCXXq();
				e.Handled = true;
			}
		}
		else
		{
			vBIcJNL1AVC();
			ViewModel?.HRcNpYRu5AL();
			InvalidateVisual();
			e.Handled = true;
		}
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if ((Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2)
		{
			if ((int)e.Key != 69)
			{
				if ((int)e.Key == 68)
				{
					HTAnalysisViewModel? viewModel = ViewModel;
					if (viewModel != null && viewModel.RedoCommand?.CanExecute(null) == true)
					{
						ViewModel.RedoCommand.Execute(null);
						InvalidateVisual();
						e.Handled = true;
						return;
					}
				}
			}
			else
			{
				HTAnalysisViewModel? viewModel2 = ViewModel;
				if (viewModel2 != null && viewModel2.UndoCommand?.CanExecute(null) == true)
				{
					ViewModel.UndoCommand.Execute(null);
					InvalidateVisual();
					e.Handled = true;
					return;
				}
			}
		}
		if ((int)e.Key != 13)
		{
			if ((int)e.Key == 32 || (int)e.Key == 2)
			{
				HTAnalysisViewModel? viewModel3 = ViewModel;
				if (viewModel3 != null && viewModel3.DeleteSelectedElementCommand?.CanExecute(null) == true)
				{
					ViewModel.DeleteSelectedElementCommand.Execute(null);
					InvalidateVisual();
					e.Handled = true;
				}
			}
		}
		else
		{
			vBIcJNL1AVC();
			if (ViewModel != null)
			{
				ViewModel.HRcNpYRu5AL();
			}
			InvalidateVisual();
			e.Handled = true;
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Point val = (e0LcD1ocDH2 = e.GetPosition(this));
		double num = val.X - CFHcDXdyt1B.X;
		double num2 = val.Y - CFHcDXdyt1B.Y;
		if (c0DcDfuMLcQ)
		{
			HZwcD6j8L3u += num * 0.45;
			glHcDrll6ht = Math.Max(-85.0, Math.Min(85.0, glHcDrll6ht + num2 * 0.45));
			CFHcDXdyt1B = val;
			InvalidateVisual();
			e.Handled = true;
		}
		else if (!IdLcD2iJA1Y)
		{
			Vector val2;
			if (E7wcDIM0ZsR && eancDSMaN9Z.HasValue)
			{
				if (!QfNcDya0RQH)
				{
					val2 = val - eancDSMaN9Z.Value;
					if (val2.Length > 4.0)
					{
						QfNcDya0RQH = true;
					}
				}
				if (QfNcDya0RQH)
				{
					Mt2cDWl4ZL5 = val;
					InvalidateVisual();
					e.Handled = true;
				}
				return;
			}
			HtNode k9fcD8XVE0P = K9fcD8XVE0P;
			K9fcD8XVE0P = null;
			uQicD53JS4Q = null;
			if (ViewModel?.Engine?.Nodes != null && ViewModel.Engine.Nodes.Count > 0)
			{
				int selected3DStory = ViewModel.Selected3DStory;
				double num3 = 16.0;
				foreach (HtNode node in ViewModel.Engine.Nodes)
				{
					if (selected3DStory < 0 || node.Story == selected3DStory)
					{
						Point val3 = OhUcJRjj6EY(node.X, node.Y, node.Z);
						val2 = val - val3;
						double length = val2.Length;
						if (length < num3)
						{
							num3 = length;
							K9fcD8XVE0P = node;
							uQicD53JS4Q = val3;
						}
					}
				}
			}
			if (K9fcD8XVE0P != k9fcD8XVE0P || Bl7cDuiEHiJ != null)
			{
				InvalidateVisual();
			}
		}
		else
		{
			zDUcDwQhWtd += num;
			XBkcDQi2uK6 += num2;
			CFHcDXdyt1B = val;
			InvalidateVisual();
			e.Handled = true;
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseUp(e);
		if (e.ChangedButton != MouseButton.Right)
		{
			if (e.ChangedButton == MouseButton.Left && E7wcDIM0ZsR)
			{
				E7wcDIM0ZsR = false;
				ReleaseMouseCapture();
				Point position = e.GetPosition(this);
				if (QfNcDya0RQH && eancDSMaN9Z.HasValue)
				{
					Point value = eancDSMaN9Z.Value;
					double num = Math.Min(value.X, Mt2cDWl4ZL5.X);
					value = eancDSMaN9Z.Value;
					double num2 = Math.Max(value.X, Mt2cDWl4ZL5.X);
					value = eancDSMaN9Z.Value;
					double num3 = Math.Min(value.Y, Mt2cDWl4ZL5.Y);
					value = eancDSMaN9Z.Value;
					double num4 = Math.Max(value.Y, Mt2cDWl4ZL5.Y);
					Rect rect_ = new Rect(num, num3, Math.Max(1.0, num2 - num), Math.Max(1.0, num4 - num3));
					double x = Mt2cDWl4ZL5.X;
					value = eancDSMaN9Z.Value;
					bool bool_ = x >= value.X;
					bool bool_2 = Keyboard.IsKeyDown((Key)116) || Keyboard.IsKeyDown((Key)117) || Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119);
					veRcJqGyBZj(rect_, bool_, bool_2);
					QfNcDya0RQH = false;
					eancDSMaN9Z = null;
					InvalidateVisual();
					e.Handled = true;
				}
				else
				{
					QfNcDya0RQH = false;
					eancDSMaN9Z = null;
					mQucJKo0CDT(position);
					InvalidateVisual();
					e.Handled = true;
				}
			}
		}
		else
		{
			Point position2 = e.GetPosition(this);
			Vector val = position2 - HchcD0EulLR;
			if (val.Length < 5.0)
			{
				u1jcJok2Nyg(position2);
			}
		}
		if (c0DcDfuMLcQ || IdLcD2iJA1Y)
		{
			c0DcDfuMLcQ = false;
			IdLcD2iJA1Y = false;
			ReleaseMouseCapture();
			Cursor = Cursors.Arrow;
			InvalidateVisual();
			e.Handled = true;
		}
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		base.OnMouseWheel(e);
		double num = ((e.Delta <= 0) ? 0.87 : 1.15);
		GMKcDhW7Wor = Math.Max(5.0, Math.Min(250.0, GMKcDhW7Wor * num));
		InvalidateVisual();
		e.Handled = true;
	}

	private (double, double, double) veNcJ3dxucb()
	{
		object obj = ViewModel?.Engine?.Nodes;
		int num = ViewModel?.Engine?.Nodes?.Count ?? (-1);
		int num2 = ViewModel?.Selected3DStory ?? int.MinValue;
		if (!DlycDqsSxdB || obj != b0GcDgrpHM4 || num != pR6cDa6Lodd || num2 != JJBcDKlmlG9)
		{
			AOKcDEj4LfZ = CeYcJPiVk5Y();
			b0GcDgrpHM4 = obj;
			pR6cDa6Lodd = num;
			JJBcDKlmlG9 = num2;
			DlycDqsSxdB = true;
			return AOKcDEj4LfZ;
		}
		return AOKcDEj4LfZ;
	}

	private void PUDcJZGpmYN()
	{
		if (HZwcD6j8L3u != vldcD4uWM7T || glHcDrll6ht != qs9cDog9m30)
		{
			double num = HZwcD6j8L3u * Math.PI / 180.0;
			double num2 = glHcDrll6ht * Math.PI / 180.0;
			bVpcDkrL09v = Math.Cos(num);
			Q6OcDAVjlbY = Math.Sin(num);
			thDcDFXixlr = Math.Cos(num2);
			agucDYPoe4e = Math.Sin(num2);
			vldcD4uWM7T = HZwcD6j8L3u;
			qs9cDog9m30 = glHcDrll6ht;
		}
	}

	private (double, double, double) CeYcJPiVk5Y()
	{
		if (ViewModel == null || ViewModel.Engine.Nodes.Count == 0)
		{
			return (7.375, 1.64, 1.71);
		}
		List<HtNode> nodes = ViewModel.Engine.Nodes;
		if (ViewModel.Selected3DStory >= 0)
		{
			int lWUGaIAy8Y9 = ViewModel.Selected3DStory;
			List<HtBeam> list = ViewModel.Engine.Beams.Where((HtBeam b) => b.Story == lWUGaIAy8Y9).ToList();
			List<HtColumn> list2 = ViewModel.Engine.Columns.Where((HtColumn c) => c.Story == lWUGaIAy8Y9).ToList();
			HashSet<HtNode> hashSet = new HashSet<HtNode>();
			foreach (HtBeam item in list)
			{
				if (item.N1 != null)
				{
					hashSet.Add(item.N1);
				}
				if (item.N2 != null)
				{
					hashSet.Add(item.N2);
				}
			}
			foreach (HtColumn item2 in list2)
			{
				if (item2.NBot != null)
				{
					hashSet.Add(item2.NBot);
				}
				if (item2.NTop != null)
				{
					hashSet.Add(item2.NTop);
				}
			}
			if (hashSet.Count > 0)
			{
				double num = hashSet.Min((HtNode n) => n.X);
				double num2 = hashSet.Max((HtNode n) => n.X);
				double num3 = hashSet.Min((HtNode n) => n.Y);
				double num4 = hashSet.Max((HtNode n) => n.Y);
				double num5 = hashSet.Min((HtNode n) => n.Z);
				return new ValueTuple<double, double, double>(item3: (num5 + hashSet.Max((HtNode n) => n.Z)) / 2.0, item1: (num + num2) / 2.0, item2: (num3 + num4) / 2.0);
			}
		}
		double num6 = nodes.Min((HtNode n) => n.X);
		double num7 = nodes.Max((HtNode n) => n.X);
		double num8 = nodes.Min((HtNode n) => n.Y);
		double num9 = nodes.Max((HtNode n) => n.Y);
		double num10 = nodes.Min((HtNode n) => n.Z);
		double num11 = nodes.Max((HtNode n) => n.Z);
		return ((num6 + num7) / 2.0, (num8 + num9) / 2.0, (num10 + num11) / 2.0);
	}

	private Point OhUcJRjj6EY(double double_13, double double_14, double double_15)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		(double, double, double) tuple = veNcJ3dxucb();
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		double item3 = tuple.Item3;
		double num = double_13 - item;
		double num2 = double_14 - item2;
		double num3 = double_15 - item3;
		PUDcJZGpmYN();
		double num4 = bVpcDkrL09v;
		double q6OcDAVjlbY = Q6OcDAVjlbY;
		double num5 = thDcDFXixlr;
		double num6 = agucDYPoe4e;
		double num7 = num * num4 - num2 * q6OcDAVjlbY;
		double num8 = (num * q6OcDAVjlbY + num2 * num4) * num6 + num3 * num5;
		double num9 = ActualWidth / 2.0 + num7 * GMKcDhW7Wor + zDUcDwQhWtd;
		double num10 = ActualHeight / 2.0 - num8 * GMKcDhW7Wor + XBkcDQi2uK6;
		return new Point(num9, num10);
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2da4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2da9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dca: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_483d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4842: Unknown result type (might be due to invalid IL or missing references)
		//IL_485c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4861: Unknown result type (might be due to invalid IL or missing references)
		//IL_4866: Unknown result type (might be due to invalid IL or missing references)
		//IL_4868: Unknown result type (might be due to invalid IL or missing references)
		//IL_4874: Unknown result type (might be due to invalid IL or missing references)
		//IL_48e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ed5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eda: Unknown result type (might be due to invalid IL or missing references)
		//IL_2edf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ee1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f59: Unknown result type (might be due to invalid IL or missing references)
		//IL_68ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_63ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_63f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_6444: Unknown result type (might be due to invalid IL or missing references)
		//IL_6477: Unknown result type (might be due to invalid IL or missing references)
		//IL_65b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_6609: Unknown result type (might be due to invalid IL or missing references)
		//IL_6648: Unknown result type (might be due to invalid IL or missing references)
		//IL_6668: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6250: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_4acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4add: Unknown result type (might be due to invalid IL or missing references)
		//IL_4adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ebc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ee6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d46: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d68: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4dac: Unknown result type (might be due to invalid IL or missing references)
		//IL_4db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f29: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f83: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fce: Unknown result type (might be due to invalid IL or missing references)
		//IL_4dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ddb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4de6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_2023: Unknown result type (might be due to invalid IL or missing references)
		//IL_2028: Unknown result type (might be due to invalid IL or missing references)
		//IL_204d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2052: Unknown result type (might be due to invalid IL or missing references)
		//IL_2059: Unknown result type (might be due to invalid IL or missing references)
		//IL_205d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_094d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0958: Unknown result type (might be due to invalid IL or missing references)
		//IL_0963: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0979: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_098f: Unknown result type (might be due to invalid IL or missing references)
		//IL_099a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_597e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_5091: Unknown result type (might be due to invalid IL or missing references)
		//IL_5096: Unknown result type (might be due to invalid IL or missing references)
		//IL_50b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_50b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_50d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_50da: Unknown result type (might be due to invalid IL or missing references)
		//IL_50f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_50fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ce4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4bca: Unknown result type (might be due to invalid IL or missing references)
		//IL_5110: Unknown result type (might be due to invalid IL or missing references)
		//IL_511b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5126: Unknown result type (might be due to invalid IL or missing references)
		//IL_5131: Unknown result type (might be due to invalid IL or missing references)
		//IL_59bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_300e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_515e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5160: Unknown result type (might be due to invalid IL or missing references)
		//IL_516a: Unknown result type (might be due to invalid IL or missing references)
		//IL_516c: Unknown result type (might be due to invalid IL or missing references)
		//IL_51bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_51c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_437a: Unknown result type (might be due to invalid IL or missing references)
		//IL_437c: Unknown result type (might be due to invalid IL or missing references)
		//IL_58a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_58ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_5284: Unknown result type (might be due to invalid IL or missing references)
		//IL_52c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_5311: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ae3: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_5bcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_5588: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e61: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_55c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5421: Unknown result type (might be due to invalid IL or missing references)
		//IL_571b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5748: Unknown result type (might be due to invalid IL or missing references)
		//IL_577d: Unknown result type (might be due to invalid IL or missing references)
		//IL_57aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_389e: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_38c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_38c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_38e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_38ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_397f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5468: Unknown result type (might be due to invalid IL or missing references)
		//IL_54b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4035: Unknown result type (might be due to invalid IL or missing references)
		//IL_39dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_56a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_56b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_56c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_56d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_417e: Unknown result type (might be due to invalid IL or missing references)
		//IL_41b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_41fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b95: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_4208: Unknown result type (might be due to invalid IL or missing references)
		//IL_4232: Unknown result type (might be due to invalid IL or missing references)
		//IL_4265: Unknown result type (might be due to invalid IL or missing references)
		//IL_42b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_42b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_42d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_42c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_42c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_42c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_42c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_42c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_42ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1246: Unknown result type (might be due to invalid IL or missing references)
		//IL_1281: Unknown result type (might be due to invalid IL or missing references)
		//IL_1036: Unknown result type (might be due to invalid IL or missing references)
		//IL_103b: Unknown result type (might be due to invalid IL or missing references)
		//IL_103d: Unknown result type (might be due to invalid IL or missing references)
		//IL_107d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_3efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f54: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1604: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1697: Unknown result type (might be due to invalid IL or missing references)
		//IL_1415: Unknown result type (might be due to invalid IL or missing references)
		//IL_1463: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ef: Unknown result type (might be due to invalid IL or missing references)
		base.OnRender(dc);
		iRocbnRkyN2.Restart();
		dxJcbsfm6Lb.Clear();
		DlycDqsSxdB = false;
		Rect rectangle = new Rect(0.0, 0.0, ActualWidth, ActualHeight);
		Color color = ((ViewModel == null || !ViewModel.IsCanvasLightMode) ? Color.FromRgb(6, 9, 19) : Color.FromRgb(248, 250, 252));
		dc.DrawRectangle(new SolidColorBrush(color), null, rectangle);
		if (ViewModel == null || !(ActualWidth > 0.0) || ActualHeight <= 0.0)
		{
			return;
		}
		HtFemEngine engine = ViewModel.Engine;
		PgMcJGSBiR1("grid");
		if (ViewModel.IsShowGrids)
		{
			Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(50, 71, 85, 105)), 1.0)
			{
				DashStyle = DashStyles.Dash
			};
			Brush brush = new SolidColorBrush(Color.FromArgb(200, 15, 23, 42));
			Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(71, 85, 105)), 1.0);
			Brush foreground = new SolidColorBrush(Color.FromRgb(203, 213, 225));
			double num = 8.5;
			if (engine.Grids.Count <= 0)
			{
				for (int i = 0; i < HtFemEngine.imJN5qnyhf8.Length; i++)
				{
					double double_ = HtFemEngine.imJN5qnyhf8[i];
					Point val = OhUcJRjj6EY(double_, 0.0, 0.0);
					Point point = OhUcJRjj6EY(double_, 3.28, 0.0);
					dc.DrawLine(pen, val, point);
					dc.DrawEllipse(brush, pen2, val, num, num);
					FormattedText formattedText = new FormattedText($"{i + 1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground, 1.0);
					dc.DrawText(formattedText, new Point(val.X - formattedText.Width / 2.0, val.Y - formattedText.Height / 2.0));
				}
				string[] array = new string[2] { "A", "B" };
				for (int j = 0; j < HtFemEngine.UQeN5gPvmm3.Length; j++)
				{
					double double_2 = HtFemEngine.UQeN5gPvmm3[j];
					Point val2 = OhUcJRjj6EY(0.0, double_2, 0.0);
					Point point2 = OhUcJRjj6EY(14.75, double_2, 0.0);
					dc.DrawLine(pen, val2, point2);
					dc.DrawEllipse(brush, pen2, val2, num, num);
					FormattedText formattedText2 = new FormattedText(array[j], CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground, 1.0);
					dc.DrawText(formattedText2, new Point(val2.X - formattedText2.Width / 2.0, val2.Y - formattedText2.Height / 2.0));
				}
			}
			else
			{
				foreach (HtGridLine grid in engine.Grids)
				{
					Point val3 = OhUcJRjj6EY(grid.X1, grid.Y1, 0.0);
					Point point3 = OhUcJRjj6EY(grid.X2, grid.Y2, 0.0);
					dc.DrawLine(pen, val3, point3);
					dc.DrawEllipse(brush, pen2, val3, num, num);
					FormattedText formattedText3 = new FormattedText(grid.Name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground, 1.0);
					dc.DrawText(formattedText3, new Point(val3.X - formattedText3.Width / 2.0, val3.Y - formattedText3.Height / 2.0));
				}
			}
		}
		if (ViewModel.IsShow3DLevels && engine.Levels.Count > 0)
		{
			PEPcDxFWH3I(dc, engine);
		}
		PgMcJGSBiR1("deform");
		int LLCGa5UFyjR;
		List<HtColumn> list3;
		List<HtBeam> list4;
		double double_3;
		double double_4;
		double double_5;
		double double_6;
		double double_7;
		bool flag;
		bool bool_;
		Pen pen10;
		int num35;
		int num36;
		if (!ViewModel.HasValidResults || (!(ViewModel.DisplayMode == "deform") && !(ViewModel.DisplayMode == "def3D")))
		{
			LLCGa5UFyjR = ViewModel.Selected3DStory;
			List<HtSlab> list = ((LLCGa5UFyjR < 0) ? engine.Slabs : engine.Slabs.Where((HtSlab sl) => sl.Story == LLCGa5UFyjR).ToList());
			List<HtShellQuad> list2 = ((LLCGa5UFyjR >= 0) ? engine.ShellMesh.Where((HtShellQuad q) => q.Story == LLCGa5UFyjR).ToList() : engine.ShellMesh);
			list3 = ((LLCGa5UFyjR < 0) ? engine.Columns : engine.Columns.Where((HtColumn c) => c.Story == LLCGa5UFyjR).ToList());
			list4 = ((LLCGa5UFyjR < 0) ? engine.Beams : engine.Beams.Where((HtBeam htBeam) => htBeam.Story == LLCGa5UFyjR).ToList());
			double num2 = 1.0;
			double num3 = 1.0;
			double num4 = 1.0;
			double num5 = 1.0;
			double num6 = 1.0;
			if (ViewModel.HasValidResults && ViewModel.IsShowForces)
			{
				foreach (HtBeam item in list4)
				{
					if (!(Math.Abs(item.N) <= num5))
					{
						num5 = Math.Abs(item.N);
					}
					if (item.Stations.Count <= 0)
					{
						if (!(Math.Abs(item.Mleft) <= num2))
						{
							num2 = Math.Abs(item.Mleft);
						}
						if (!(Math.Abs(item.Mmid) <= num2))
						{
							num2 = Math.Abs(item.Mmid);
						}
						if (!(Math.Abs(item.Mright) <= num2))
						{
							num2 = Math.Abs(item.Mright);
						}
						if (!(Math.Abs(item.Vleft) <= num3))
						{
							num3 = Math.Abs(item.Vleft);
						}
						if (Math.Abs(item.Vright) > num3)
						{
							num3 = Math.Abs(item.Vright);
						}
						continue;
					}
					foreach (HtStationForce station in item.Stations)
					{
						if (!(Math.Abs(station.M3) <= num2))
						{
							num2 = Math.Abs(station.M3);
						}
						if (!(Math.Abs(station.V2) <= num3))
						{
							num3 = Math.Abs(station.V2);
						}
						if (!(Math.Abs(station.T) <= num6))
						{
							num6 = Math.Abs(station.T);
						}
						if (Math.Abs(station.N) > num5)
						{
							num5 = Math.Abs(station.N);
						}
					}
				}
				foreach (HtColumn item2 in list3)
				{
					double num7 = Math.Max(Math.Abs(item2.M3_top), Math.Abs(item2.M3_bot));
					double num8 = Math.Max(Math.Abs(item2.M2_top), Math.Abs(item2.M2_bot));
					if (!(num7 <= num4))
					{
						num4 = num7;
					}
					if (!(num8 <= num4))
					{
						num4 = num8;
					}
					if (Math.Abs(item2.N) > num5)
					{
						num5 = Math.Abs(item2.N);
					}
				}
			}
			double diagramScale = ViewModel.DiagramScale;
			double_3 = 0.35 * (diagramScale / 0.55) / Math.Max(5.0, num2);
			double_4 = 0.3 * (diagramScale / 0.55) / Math.Max(5.0, num3);
			double_5 = 0.3 * (diagramScale / 0.55) / Math.Max(5.0, num6);
			double_6 = 0.3 * (diagramScale / 0.55) / Math.Max(5.0, num4);
			double_7 = 0.3 * (diagramScale / 0.55) / Math.Max(10.0, num5);
			flag = ViewModel.IsShowValues && !c0DcDfuMLcQ && !IdLcD2iJA1Y;
			bool_ = ViewModel.IsShowLoadValues && !c0DcDfuMLcQ && !IdLcD2iJA1Y;
			PgMcJGSBiR1("slabs");
			if (ViewModel.IsShowSlabs)
			{
				Brush brush2 = new SolidColorBrush(Color.FromArgb(45, 14, 165, 233));
				Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(80, 56, 189, 248)), 1.0);
				Brush brush3 = new SolidColorBrush(Color.FromArgb(110, 56, 189, 248));
				Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 2.2);
				Brush brush4 = new SolidColorBrush(Color.FromArgb(35, 245, 158, 11));
				Pen pen5 = new Pen(new SolidColorBrush(Color.FromArgb(160, 245, 158, 11)), 1.2)
				{
					DashStyle = DashStyles.Dash
				};
				Pen pen6 = new Pen(new SolidColorBrush(Color.FromArgb(140, 245, 158, 11)), 1.0)
				{
					DashStyle = DashStyles.Dash
				};
				foreach (HtSlab idpGaODBwRj in list)
				{
					bool flag2;
					Brush brush5 = ((!(flag2 = ViewModel.SelectedSlab == idpGaODBwRj || ViewModel.SelectedSlabs.Contains(idpGaODBwRj))) ? brush2 : brush3);
					Pen pen7 = ((!flag2) ? pen3 : pen4);
					bool flag3;
					Point val4;
					if (!(flag3 = idpGaODBwRj.HasOpening && (idpGaODBwRj.Name.StartsWith("OP", StringComparison.OrdinalIgnoreCase) || !(idpGaODBwRj.Thickness > 0.001) || idpGaODBwRj.Holes == null || idpGaODBwRj.Holes.Count == 0)))
					{
						if (idpGaODBwRj.Boundary.Count < 3)
						{
							double double_8 = engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == idpGaODBwRj.Story)?.Elevation ?? 0.0;
							Point startPoint = OhUcJRjj6EY(idpGaODBwRj.X1, idpGaODBwRj.Y1, double_8);
							Point point4 = OhUcJRjj6EY(idpGaODBwRj.X2, idpGaODBwRj.Y1, double_8);
							Point point5 = OhUcJRjj6EY(idpGaODBwRj.X2, idpGaODBwRj.Y2, double_8);
							Point point6 = OhUcJRjj6EY(idpGaODBwRj.X1, idpGaODBwRj.Y2, double_8);
							StreamGeometry streamGeometry = new StreamGeometry();
							using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
							{
								streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
								streamGeometryContext.LineTo(point4, isStroked: true, isSmoothJoin: false);
								streamGeometryContext.LineTo(point5, isStroked: true, isSmoothJoin: false);
								streamGeometryContext.LineTo(point6, isStroked: true, isSmoothJoin: false);
							}
							((Freezable)streamGeometry).Freeze();
							if (idpGaODBwRj.HasOpening)
							{
								dc.DrawGeometry(brush4, pen5, streamGeometry);
							}
							else
							{
								dc.DrawGeometry(brush5, pen7, streamGeometry);
							}
							val4 = OhUcJRjj6EY((idpGaODBwRj.X1 + idpGaODBwRj.X2) / 2.0, (idpGaODBwRj.Y1 + idpGaODBwRj.Y2) / 2.0, double_8);
						}
						else
						{
							StreamGeometry streamGeometry2 = new StreamGeometry
							{
								FillRule = FillRule.EvenOdd
							};
							using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
							{
								foreach (List<HtVec> item3 in new List<HtVec>[1] { idpGaODBwRj.Boundary }.Concat(idpGaODBwRj.Holes))
								{
									if (item3.Count >= 3)
									{
										streamGeometryContext2.BeginFigure(OhUcJRjj6EY(item3[0].X, item3[0].Y, item3[0].Z), isFilled: true, isClosed: true);
										for (int num9 = 1; num9 < item3.Count; num9++)
										{
											streamGeometryContext2.LineTo(OhUcJRjj6EY(item3[num9].X, item3[num9].Y, item3[num9].Z), isStroked: true, isSmoothJoin: false);
										}
									}
								}
							}
							((Freezable)streamGeometry2).Freeze();
							dc.DrawGeometry(brush5, pen7, streamGeometry2);
							if (idpGaODBwRj.Holes != null && idpGaODBwRj.Holes.Count > 0)
							{
								foreach (List<HtVec> hole in idpGaODBwRj.Holes)
								{
									if (hole.Count < 3)
									{
										continue;
									}
									StreamGeometry streamGeometry3 = new StreamGeometry();
									using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
									{
										streamGeometryContext3.BeginFigure(OhUcJRjj6EY(hole[0].X, hole[0].Y, hole[0].Z), isFilled: true, isClosed: true);
										for (int num10 = 1; num10 < hole.Count; num10++)
										{
											streamGeometryContext3.LineTo(OhUcJRjj6EY(hole[num10].X, hole[num10].Y, hole[num10].Z), isStroked: true, isSmoothJoin: false);
										}
									}
									((Freezable)streamGeometry3).Freeze();
									dc.DrawGeometry(brush4, pen5, streamGeometry3);
									if (hole.Count != 4)
									{
										double double_9 = hole.Min((HtVec p) => p.X);
										double double_10 = hole.Max((HtVec p) => p.X);
										double double_11 = hole.Min((HtVec p) => p.Y);
										double double_12 = hole.Max((HtVec p) => p.Y);
										double double_13 = hole.Average((HtVec p) => p.Z);
										dc.DrawLine(pen6, OhUcJRjj6EY(double_9, double_11, double_13), OhUcJRjj6EY(double_10, double_12, double_13));
										dc.DrawLine(pen6, OhUcJRjj6EY(double_9, double_12, double_13), OhUcJRjj6EY(double_10, double_11, double_13));
									}
									else
									{
										dc.DrawLine(pen6, OhUcJRjj6EY(hole[0].X, hole[0].Y, hole[0].Z), OhUcJRjj6EY(hole[2].X, hole[2].Y, hole[2].Z));
										dc.DrawLine(pen6, OhUcJRjj6EY(hole[1].X, hole[1].Y, hole[1].Z), OhUcJRjj6EY(hole[3].X, hole[3].Y, hole[3].Z));
									}
								}
							}
							double double_14 = idpGaODBwRj.Boundary.Average((HtVec p) => p.X);
							double double_15 = idpGaODBwRj.Boundary.Average((HtVec p) => p.Y);
							double double_16 = idpGaODBwRj.Boundary.Average((HtVec p) => p.Z);
							val4 = OhUcJRjj6EY(double_14, double_15, double_16);
						}
						if (ViewModel.IsShowSlabSections && !c0DcDfuMLcQ && !IdLcD2iJA1Y && !idpGaODBwRj.HasOpening && !flag3)
						{
							FormattedText formattedText4 = new FormattedText((!string.IsNullOrEmpty(idpGaODBwRj.Name) && idpGaODBwRj.Name.StartsWith("S")) ? idpGaODBwRj.Name : $"S{Math.Round(idpGaODBwRj.Thickness * 1000.0)}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, new SolidColorBrush(Color.FromRgb(125, 211, 252)), 1.0);
							dc.DrawRoundedRectangle(rectangle: new Rect(val4.X - formattedText4.Width / 2.0 - 3.0, val4.Y - formattedText4.Height / 2.0 - 1.0, formattedText4.Width + 6.0, formattedText4.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(190, 15, 23, 42)), pen: new Pen(new SolidColorBrush(flag2 ? Color.FromRgb(245, 158, 11) : Color.FromRgb(30, 58, 95)), flag2 ? 1.2 : 0.7), radiusX: 2.0, radiusY: 2.0);
							dc.DrawText(formattedText4, new Point(val4.X - formattedText4.Width / 2.0, val4.Y - formattedText4.Height / 2.0));
						}
						if (ViewModel.IsShowSlabLocalAxes && !idpGaODBwRj.HasOpening && !flag3)
						{
							double double_17 = ((idpGaODBwRj.Boundary.Count >= 3) ? idpGaODBwRj.Boundary.Average((HtVec p) => p.Z) : (engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == idpGaODBwRj.Story)?.Elevation ?? 0.0));
							double double_18 = ((idpGaODBwRj.Boundary.Count < 3) ? ((idpGaODBwRj.X1 + idpGaODBwRj.X2) / 2.0) : idpGaODBwRj.Boundary.Average((HtVec p) => p.X));
							double double_19 = ((idpGaODBwRj.Boundary.Count < 3) ? ((idpGaODBwRj.Y1 + idpGaODBwRj.Y2) / 2.0) : idpGaODBwRj.Boundary.Average((HtVec p) => p.Y));
							q9ocDmCEg9B(dc, double_18, double_19, double_17, new HtVec(1.0, 0.0), new HtVec(0.0, 1.0), new HtVec(0.0, 0.0, 1.0), 0.6);
						}
						continue;
					}
					Brush brush6 = ((!flag2) ? brush4 : new SolidColorBrush(Color.FromArgb(70, 245, 158, 11)));
					Pen pen8 = ((!flag2) ? pen5 : new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.0)
					{
						DashStyle = DashStyles.Dash
					});
					if (idpGaODBwRj.Boundary == null || idpGaODBwRj.Boundary.Count < 3)
					{
						double double_20 = engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == idpGaODBwRj.Story)?.Elevation ?? 0.0;
						Point val5 = OhUcJRjj6EY(idpGaODBwRj.X1, idpGaODBwRj.Y1, double_20);
						Point val6 = OhUcJRjj6EY(idpGaODBwRj.X2, idpGaODBwRj.Y1, double_20);
						Point val7 = OhUcJRjj6EY(idpGaODBwRj.X2, idpGaODBwRj.Y2, double_20);
						Point val8 = OhUcJRjj6EY(idpGaODBwRj.X1, idpGaODBwRj.Y2, double_20);
						StreamGeometry streamGeometry4 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
						{
							streamGeometryContext4.BeginFigure(val5, isFilled: true, isClosed: true);
							streamGeometryContext4.LineTo(val6, isStroked: true, isSmoothJoin: false);
							streamGeometryContext4.LineTo(val7, isStroked: true, isSmoothJoin: false);
							streamGeometryContext4.LineTo(val8, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry4).Freeze();
						dc.DrawGeometry(brush6, pen8, streamGeometry4);
						dc.DrawLine(pen6, val5, val7);
						dc.DrawLine(pen6, val6, val8);
						val4 = OhUcJRjj6EY((idpGaODBwRj.X1 + idpGaODBwRj.X2) / 2.0, (idpGaODBwRj.Y1 + idpGaODBwRj.Y2) / 2.0, double_20);
					}
					else
					{
						StreamGeometry streamGeometry5 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext5 = streamGeometry5.Open())
						{
							streamGeometryContext5.BeginFigure(OhUcJRjj6EY(idpGaODBwRj.Boundary[0].X, idpGaODBwRj.Boundary[0].Y, idpGaODBwRj.Boundary[0].Z), isFilled: true, isClosed: true);
							for (int num11 = 1; num11 < idpGaODBwRj.Boundary.Count; num11++)
							{
								streamGeometryContext5.LineTo(OhUcJRjj6EY(idpGaODBwRj.Boundary[num11].X, idpGaODBwRj.Boundary[num11].Y, idpGaODBwRj.Boundary[num11].Z), isStroked: true, isSmoothJoin: false);
							}
						}
						((Freezable)streamGeometry5).Freeze();
						dc.DrawGeometry(brush6, pen8, streamGeometry5);
						if (idpGaODBwRj.Boundary.Count == 4)
						{
							dc.DrawLine(pen6, OhUcJRjj6EY(idpGaODBwRj.Boundary[0].X, idpGaODBwRj.Boundary[0].Y, idpGaODBwRj.Boundary[0].Z), OhUcJRjj6EY(idpGaODBwRj.Boundary[2].X, idpGaODBwRj.Boundary[2].Y, idpGaODBwRj.Boundary[2].Z));
							dc.DrawLine(pen6, OhUcJRjj6EY(idpGaODBwRj.Boundary[1].X, idpGaODBwRj.Boundary[1].Y, idpGaODBwRj.Boundary[1].Z), OhUcJRjj6EY(idpGaODBwRj.Boundary[3].X, idpGaODBwRj.Boundary[3].Y, idpGaODBwRj.Boundary[3].Z));
						}
						else
						{
							double double_21 = idpGaODBwRj.Boundary.Min((HtVec p) => p.X);
							double double_22 = idpGaODBwRj.Boundary.Max((HtVec p) => p.X);
							double double_23 = idpGaODBwRj.Boundary.Min((HtVec p) => p.Y);
							double double_24 = idpGaODBwRj.Boundary.Max((HtVec p) => p.Y);
							double double_25 = idpGaODBwRj.Boundary.Average((HtVec p) => p.Z);
							dc.DrawLine(pen6, OhUcJRjj6EY(double_21, double_23, double_25), OhUcJRjj6EY(double_22, double_24, double_25));
							dc.DrawLine(pen6, OhUcJRjj6EY(double_21, double_24, double_25), OhUcJRjj6EY(double_22, double_23, double_25));
						}
						double double_26 = idpGaODBwRj.Boundary.Average((HtVec p) => p.X);
						double double_27 = idpGaODBwRj.Boundary.Average((HtVec p) => p.Y);
						double double_28 = idpGaODBwRj.Boundary.Average((HtVec p) => p.Z);
						val4 = OhUcJRjj6EY(double_26, double_27, double_28);
					}
					if (!c0DcDfuMLcQ && !IdLcD2iJA1Y)
					{
						FormattedText formattedText5 = new FormattedText("LỖ MỞ", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.0);
						dc.DrawRoundedRectangle(rectangle: new Rect(val4.X - formattedText5.Width / 2.0 - 3.0, val4.Y - formattedText5.Height / 2.0 - 1.0, formattedText5.Width + 6.0, formattedText5.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(190, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 0.7), radiusX: 2.0, radiusY: 2.0);
						dc.DrawText(formattedText5, new Point(val4.X - formattedText5.Width / 2.0, val4.Y - formattedText5.Height / 2.0));
					}
				}
			}
			PgMcJGSBiR1("meshWire");
			if (ViewModel.IsShowFemMesh && list2.Count > 0)
			{
				xcxcJBfivYd(dc, brbcDd6aZSr, list2);
			}
			if (ViewModel.IsShowWallLocalAxes)
			{
				if (list2.Count > 0)
				{
					foreach (HtShellQuad item4 in list2)
					{
						if (item4.Vertices.Length == 4 && Math.Abs(item4.Vertices[0].Z - item4.Vertices[2].Z) > 0.1)
						{
							double double_29 = item4.Vertices.Average((HtVec v) => v.X);
							double double_30 = item4.Vertices.Average((HtVec v) => v.Y);
							double double_31 = item4.Vertices.Average((HtVec v) => v.Z);
							HtVec htVec = item4.Vertices[1] - item4.Vertices[0];
							htVec.Z = 0.0;
							HtVec htVec_ = ((htVec.Length <= 1E-06) ? new HtVec(1.0, 0.0) : htVec.Unit());
							HtVec htVec2 = new HtVec(0.0, 0.0, 1.0);
							HtVec htVec_2 = htVec_.Cross(htVec2).Unit();
							q9ocDmCEg9B(dc, double_29, double_30, double_31, htVec_, htVec2, htVec_2, 0.4);
						}
					}
				}
				foreach (FemLoadArea noneArea in engine.NoneAreas)
				{
					if (Math.Abs(noneArea.ARWNGhsWi4f().Z) < 0.3 && noneArea.Boundary.Count >= 3)
					{
						double double_32 = noneArea.Boundary.Average((HtVec p) => p.X);
						double double_33 = noneArea.Boundary.Average((HtVec p) => p.Y);
						double double_34 = noneArea.Boundary.Average((HtVec p) => p.Z);
						HtVec htVec3 = noneArea.Boundary[1] - noneArea.Boundary[0];
						htVec3.Z = 0.0;
						HtVec htVec_3 = ((htVec3.Length <= 1E-06) ? new HtVec(1.0, 0.0) : htVec3.Unit());
						HtVec htVec4 = new HtVec(0.0, 0.0, 1.0);
						HtVec htVec_4 = htVec_3.Cross(htVec4).Unit();
						q9ocDmCEg9B(dc, double_32, double_33, double_34, htVec_3, htVec4, htVec_4);
					}
				}
			}
			PgMcJGSBiR1("contour");
			if (ViewModel.HasValidResults && ViewModel.IsShowForces && ViewModel.IsShowSlabs && list2.Count > 0 && ViewModel.DisplayMode.StartsWith("shell"))
			{
				string displayMode = ViewModel.DisplayMode;
				bnCcJb0u5Ak(list2, displayMode);
				double num12 = ipQcDz0VbBV;
				double ojOcbVU2kH = OjOcbVU2kH6;
				Pen pen9 = new Pen(new SolidColorBrush(Color.FromArgb(45, 0, 0, 0)), 0.65);
				((Freezable)pen9).Freeze();
				List<HtShellQuad> list5 = new List<HtShellQuad>();
				List<HtShellQuad> list6 = new List<HtShellQuad>();
				foreach (HtShellQuad item5 in list2)
				{
					if (item5.Vertices.Length == 4)
					{
						double num13 = Math.Min(Math.Min(item5.Vertices[0].Z, item5.Vertices[1].Z), Math.Min(item5.Vertices[2].Z, item5.Vertices[3].Z));
						if (Math.Max(Math.Max(item5.Vertices[0].Z, item5.Vertices[1].Z), Math.Max(item5.Vertices[2].Z, item5.Vertices[3].Z)) - num13 <= 0.05)
						{
							list5.Add(item5);
						}
						else
						{
							list6.Add(item5);
						}
					}
				}
				PgMcJGSBiR1("contourFlat");
				if (list5.Count > 0)
				{
					IEnumerable<IGrouping<double, HtShellQuad>> source = from q in list5
						group q by Math.Round(q.Z, 2);
					foreach (IGrouping<double, HtShellQuad> item6 in (glHcDrll6ht < 0.0) ? source.OrderByDescending((IGrouping<double, HtShellQuad> g) => g.Key) : source.OrderBy((IGrouping<double, HtShellQuad> g) => g.Key))
					{
						PgMcJGSBiR1("fPrep");
						List<HtShellQuad> list7 = item6.ToList();
						if (list7.Count == 0)
						{
							continue;
						}
						double z = list7[0].Z;
						int story = list7[0].Story;
						string key = $"{story}_{Math.Round(z, 2):F2}";
						double num14 = list7.Min((HtShellQuad q) => Math.Min(q.P1.X, Math.Min(q.P2.X, Math.Min(q.P3.X, q.P4.X))));
						double num15 = list7.Max((HtShellQuad q) => Math.Max(q.P1.X, Math.Max(q.P2.X, Math.Max(q.P3.X, q.P4.X))));
						double num16 = list7.Min((HtShellQuad q) => Math.Min(q.P1.Y, Math.Min(q.P2.Y, Math.Min(q.P3.Y, q.P4.Y))));
						double num17 = list7.Max((HtShellQuad q) => Math.Max(q.P1.Y, Math.Max(q.P2.Y, Math.Max(q.P3.Y, q.P4.Y))));
						double num18 = num15 - num14;
						double num19 = num17 - num16;
						if (num18 <= 0.01 || num19 <= 0.01)
						{
							continue;
						}
						string text = $"{displayMode}_{ViewModel.ActiveCase}_{num12:F3}_{ojOcbVU2kH:F3}_{list7.Count}";
						PgMcJGSBiR1("fBmp");
						if (!vQ1cDBily7X.TryGetValue(key, out var value) || value.L5FGaUxlakh != text || value.qNjGaxvvixW == null)
						{
							double num20 = Math.Min(40.0, Math.Max(20.0, 1200.0 / Math.Max(num18, num19)));
							int num21 = (int)Math.Ceiling(num18 * num20) + 1;
							int num22 = (int)Math.Ceiling(num19 * num20) + 1;
							int[] array2 = new int[num21 * num22];
							foreach (HtShellQuad item7 in list7)
							{
								if (item7.Vertices.Length == 4)
								{
									double[] array3 = NWPcJvZACyU(item7, displayMode);
									double double_35 = array3[0];
									double double_36 = array3[1];
									double double_37 = array3[2];
									double double_38 = array3[3];
									HtFemCanvas.LyKcPU9ifkK(array2, num21, num22, num14, num17, num20, item7.P1.X, item7.P1.Y, double_35, item7.P2.X, item7.P2.Y, double_36, item7.P3.X, item7.P3.Y, double_37, item7.P4.X, item7.P4.Y, double_38, num12, ojOcbVU2kH, 245);
								}
							}
							BitmapSource bitmapSource = BitmapSource.Create(num21, num22, 96.0, 96.0, PixelFormats.Bgra32, null, array2, num21 * 4);
							((Freezable)bitmapSource).Freeze();
							value = new DrvNmqGaHiwuUwKqIBpI
							{
								L5FGaUxlakh = text,
								UlNGaL92DtM = num14,
								BmIGaCFxF0E = num15,
								jyrGai5jfF3 = num16,
								RGEGaeHc7yX = num17,
								VtlGalNu48U = z,
								lvZGaMEmckI = num21,
								EMKGa9ihJlM = num22,
								qNjGaxvvixW = bitmapSource
							};
							vQ1cDBily7X[key] = value;
						}
						PgMcJGSBiR1("fImg");
						Point val9 = OhUcJRjj6EY(value.UlNGaL92DtM, value.RGEGaeHc7yX, value.VtlGalNu48U);
						Point val10 = OhUcJRjj6EY(value.BmIGaCFxF0E, value.RGEGaeHc7yX, value.VtlGalNu48U);
						Point val11 = OhUcJRjj6EY(value.UlNGaL92DtM, value.jyrGai5jfF3, value.VtlGalNu48U);
						Matrix matrix = new Matrix((val10.X - val9.X) / (double)value.lvZGaMEmckI, (val10.Y - val9.Y) / (double)value.lvZGaMEmckI, (val11.X - val9.X) / (double)value.EMKGa9ihJlM, (val11.Y - val9.Y) / (double)value.EMKGa9ihJlM, val9.X, val9.Y);
						if (!(Math.Abs(matrix.Determinant) <= 1E-09) && !double.IsNaN(matrix.M11) && !double.IsInfinity(matrix.M11))
						{
							dc.PushTransform(new MatrixTransform(matrix));
							dc.DrawImage(value.qNjGaxvvixW, new Rect(0.0, 0.0, (double)value.lvZGaMEmckI, (double)value.EMKGa9ihJlM));
							dc.Pop();
						}
						PgMcJGSBiR1("fEdge");
						xcxcJBfivYd(dc, pen9, list7);
					}
				}
				PgMcJGSBiR1("contourIncl");
				if (list6.Count > 0)
				{
					IEnumerable<IGrouping<int, HtShellQuad>> source2 = from q in list6
						group q by (q.Bay != 0) ? q.Bay : ((int)Math.Round(q.Z * 100.0));
					foreach (IGrouping<int, HtShellQuad> item8 in (glHcDrll6ht < 0.0) ? source2.OrderByDescending((IGrouping<int, HtShellQuad> g) => g.Average((HtShellQuad q) => q.Z)) : source2.OrderBy((IGrouping<int, HtShellQuad> g) => g.Average((HtShellQuad q) => q.Z)))
					{
						List<HtShellQuad> list8 = item8.ToList();
						if (list8.Count == 0)
						{
							continue;
						}
						HtVec b = new HtVec(0.0, 0.0, 1.0);
						foreach (HtShellQuad item9 in list8)
						{
							if (item9.Vertices != null && item9.Vertices.Length >= 3)
							{
								HtVec htVec5 = item9.Vertices[0];
								HtVec htVec6 = item9.Vertices[1];
								_ = ref item9.Vertices[2];
								HtVec htVec7 = ((item9.Vertices.Length <= 3) ? item9.Vertices[2] : item9.Vertices[3]);
								HtVec htVec8 = new HtVec(htVec6.X - htVec5.X, htVec6.Y - htVec5.Y, htVec6.Z - htVec5.Z);
								HtVec b2 = new HtVec(htVec7.X - htVec5.X, htVec7.Y - htVec5.Y, htVec7.Z - htVec5.Z);
								HtVec htVec9 = htVec8.Cross(b2);
								if (!(htVec9.Length <= 0.0001))
								{
									b = htVec9.Unit();
									break;
								}
							}
						}
						if (!(b.Z >= 0.0))
						{
							b = new HtVec(0.0 - b.X, 0.0 - b.Y, 0.0 - b.Z);
						}
						HtVec htVec10 = b.Cross(new HtVec(0.0, 0.0, 1.0));
						HtVec ex;
						if (htVec10.Length <= 0.0001)
						{
							ex = new HtVec(1.0, 0.0);
						}
						else
						{
							ex = htVec10.Unit();
						}
						HtVec ey = ex.Cross(b).Unit();
						if (!(ey.Z >= 0.0))
						{
							ey = new HtVec(0.0 - ey.X, 0.0 - ey.Y, 0.0 - ey.Z);
						}
						HtVec j1tGaqGAdbY = list8[0].Vertices[0];
						double num23 = double.MaxValue;
						double num24 = double.MinValue;
						double num25 = double.MaxValue;
						double num26 = double.MinValue;
						foreach (HtShellQuad item10 in list8)
						{
							if (item10.Vertices == null)
							{
								continue;
							}
							HtVec[] vertices = item10.Vertices;
							foreach (HtVec htVec_5 in vertices)
							{
								double num28 = txKcDTILulg(htVec_5);
								double num29 = PL9cD3ik0hZ(htVec_5);
								if (!(num28 >= num23))
								{
									num23 = num28;
								}
								if (!(num28 <= num24))
								{
									num24 = num28;
								}
								if (!(num29 >= num25))
								{
									num25 = num29;
								}
								if (!(num29 <= num26))
								{
									num26 = num29;
								}
							}
						}
						double num30 = num24 - num23;
						double num31 = num26 - num25;
						if (num30 <= 0.01 || num31 <= 0.01)
						{
							continue;
						}
						string key2 = $"{item8.Key}_{list8.Count}_{Math.Round(list8[0].Z, 2):F2}";
						string text2 = $"{displayMode}_{ViewModel.ActiveCase}_{num12:F3}_{ojOcbVU2kH:F3}_{list8.Count}";
						if (!OQOcDGl7Fli.TryGetValue(key2, out var value2) || value2.Dc2GajRZa9e != text2 || value2.YpVGaP6Hd4T == null)
						{
							double num32 = Math.Min(40.0, Math.Max(20.0, 1200.0 / Math.Max(num30, num31)));
							int num33 = (int)Math.Ceiling(num30 * num32) + 1;
							int num34 = (int)Math.Ceiling(num31 * num32) + 1;
							int[] array4 = new int[num33 * num34];
							foreach (HtShellQuad item11 in list8)
							{
								if (item11.Vertices.Length == 4)
								{
									double[] array5 = NWPcJvZACyU(item11, displayMode);
									double double_39 = array5[0];
									double double_40 = array5[1];
									double double_41 = array5[2];
									double double_42 = array5[3];
									double double_43 = txKcDTILulg(item11.Vertices[0]);
									double double_44 = PL9cD3ik0hZ(item11.Vertices[0]);
									double double_45 = txKcDTILulg(item11.Vertices[1]);
									double double_46 = PL9cD3ik0hZ(item11.Vertices[1]);
									double double_47 = txKcDTILulg(item11.Vertices[2]);
									double double_48 = PL9cD3ik0hZ(item11.Vertices[2]);
									double double_49 = txKcDTILulg(item11.Vertices[3]);
									double double_50 = PL9cD3ik0hZ(item11.Vertices[3]);
									HtFemCanvas.LyKcPU9ifkK(array4, num33, num34, num23, num26, num32, double_43, double_44, double_39, double_45, double_46, double_40, double_47, double_48, double_41, double_49, double_50, double_42, num12, ojOcbVU2kH, 245);
								}
							}
							BitmapSource bitmapSource2 = BitmapSource.Create(num33, num34, 96.0, 96.0, PixelFormats.Bgra32, null, array4, num33 * 4);
							((Freezable)bitmapSource2).Freeze();
							HtVec fhTGaNWkCdm = new HtVec(j1tGaqGAdbY.X + num23 * ex.X + num26 * ey.X, j1tGaqGAdbY.Y + num23 * ex.Y + num26 * ey.Y, j1tGaqGAdbY.Z + num23 * ex.Z + num26 * ey.Z);
							HtVec oVCGacEgGgB = new HtVec(j1tGaqGAdbY.X + num24 * ex.X + num26 * ey.X, j1tGaqGAdbY.Y + num24 * ex.Y + num26 * ey.Y, j1tGaqGAdbY.Z + num24 * ex.Z + num26 * ey.Z);
							HtVec oeNGaTxbpZQ = new HtVec(j1tGaqGAdbY.X + num23 * ex.X + num25 * ey.X, j1tGaqGAdbY.Y + num23 * ex.Y + num25 * ey.Y, j1tGaqGAdbY.Z + num23 * ex.Z + num25 * ey.Z);
							value2 = new nYodlaGamdYHqek75Unf
							{
								Dc2GajRZa9e = text2,
								fhTGaNWkCdm = fhTGaNWkCdm,
								OVCGacEgGgB = oVCGacEgGgB,
								OeNGaTxbpZQ = oeNGaTxbpZQ,
								OtyGa3i7fBr = num33,
								Yg6GaZpTxQi = num34,
								YpVGaP6Hd4T = bitmapSource2
							};
							OQOcDGl7Fli[key2] = value2;
						}
						Point val12 = OhUcJRjj6EY(value2.fhTGaNWkCdm.X, value2.fhTGaNWkCdm.Y, value2.fhTGaNWkCdm.Z);
						Point val13 = OhUcJRjj6EY(value2.OVCGacEgGgB.X, value2.OVCGacEgGgB.Y, value2.OVCGacEgGgB.Z);
						Point val14 = OhUcJRjj6EY(value2.OeNGaTxbpZQ.X, value2.OeNGaTxbpZQ.Y, value2.OeNGaTxbpZQ.Z);
						Matrix matrix2 = new Matrix((val13.X - val12.X) / (double)value2.OtyGa3i7fBr, (val13.Y - val12.Y) / (double)value2.OtyGa3i7fBr, (val14.X - val12.X) / (double)value2.Yg6GaZpTxQi, (val14.Y - val12.Y) / (double)value2.Yg6GaZpTxQi, val12.X, val12.Y);
						if (!(Math.Abs(matrix2.Determinant) <= 1E-09) && !double.IsNaN(matrix2.M11) && !double.IsInfinity(matrix2.M11))
						{
							dc.PushTransform(new MatrixTransform(matrix2));
							dc.DrawImage(value2.YpVGaP6Hd4T, new Rect(0.0, 0.0, (double)value2.OtyGa3i7fBr, (double)value2.Yg6GaZpTxQi));
							dc.Pop();
						}
						xcxcJBfivYd(dc, pen9, list8);
						double PL9cD3ik0hZ(HtVec htVec13)
						{
							return (htVec13.X - j1tGaqGAdbY.X) * ey.X + (htVec13.Y - j1tGaqGAdbY.Y) * ey.Y + (htVec13.Z - j1tGaqGAdbY.Z) * ey.Z;
						}
						double txKcDTILulg(HtVec htVec13)
						{
							return (htVec13.X - j1tGaqGAdbY.X) * ex.X + (htVec13.Y - j1tGaqGAdbY.Y) * ex.Y + (htVec13.Z - j1tGaqGAdbY.Z) * ex.Z;
						}
					}
				}
				L2fcJ2DONGx(dc, num12, ojOcbVU2kH, displayMode);
			}
			PgMcJGSBiR1("columns");
			if (!ViewModel.IsShowColumns || !ViewModel.IsShowFemColumns)
			{
				goto IL_1cf6;
			}
			pen10 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 3.5);
			if (!ViewModel.IsModule6Rebar)
			{
				num35 = (ViewModel.IsDockTabRebarActive ? 1 : 0);
				if (num35 == 0)
				{
					num36 = 0;
					goto IL_3ae7;
				}
			}
			else
			{
				num35 = 1;
			}
			num36 = (ViewModel.IsRebarSubTabColumnActive ? 1 : 0);
			goto IL_3ae7;
		}
		tSHcJFoOXx6(dc, engine);
		qFQcJA1HufV(dc);
		FormattedText formattedText6 = new FormattedText("Xoay: Chuột phải / Shift + Trái | Di chuyển: Chuột giữa | Phóng to/nhỏ: Lăn chuột | Nhấp đúp: Khôi phục góc nhìn", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.5, new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1.0);
		dc.DrawText(formattedText6, new Point(15.0, ActualHeight - 25.0));
		return;
		IL_069a:
		L35cDsvHJiu(dc, engine, LLCGa5UFyjR, bool_);
		PgMcJGSBiR1("nodes");
		if (ViewModel.IsShowNodes && engine.Nodes.Count > 0)
		{
			Brush brush7 = new SolidColorBrush(Color.FromRgb(56, 189, 248));
			Pen pen11 = new Pen(new SolidColorBrush(Color.FromArgb(160, 186, 230, 253)), 1.0);
			Brush brush8 = new SolidColorBrush(Color.FromRgb(186, 230, 253));
			HashSet<int> iteGaAc9fTy = new HashSet<int>();
			if (LLCGa5UFyjR >= 0)
			{
				foreach (HtBeam item12 in list4)
				{
					if (item12.N1 != null)
					{
						iteGaAc9fTy.Add(item12.N1.Id);
					}
					if (item12.N2 != null)
					{
						iteGaAc9fTy.Add(item12.N2.Id);
					}
				}
				foreach (HtColumn item13 in list3)
				{
					if (item13.NBot != null)
					{
						iteGaAc9fTy.Add(item13.NBot.Id);
					}
					if (item13.NTop != null)
					{
						iteGaAc9fTy.Add(item13.NTop.Id);
					}
				}
			}
			IEnumerable<HtNode> enumerable;
			if (LLCGa5UFyjR >= 0)
			{
				enumerable = engine.Nodes.Where((HtNode n) => iteGaAc9fTy.Contains(n.Id));
			}
			else
			{
				IEnumerable<HtNode> nodes = engine.Nodes;
				enumerable = nodes;
			}
			foreach (HtNode item14 in enumerable)
			{
				Point center = OhUcJRjj6EY(item14.X, item14.Y, item14.Z);
				bool flag4;
				if (flag4 = ViewModel.SelectedNodes.Contains(item14))
				{
					Pen pen12 = new Pen(new SolidColorBrush(Color.FromArgb(140, 245, 158, 11)), 6.0);
					dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(245, 158, 11)), pen12, center, 4.5, 4.5);
				}
				else
				{
					dc.DrawEllipse(brush7, pen11, center, 3.2, 3.2);
				}
				if (flag)
				{
					FormattedText formattedText7 = new FormattedText($"{item14.Id}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, flag4 ? new SolidColorBrush(Color.FromRgb(245, 158, 11)) : brush8, 1.0);
					dc.DrawText(formattedText7, new Point(center.X + 4.0, center.Y - 5.0));
				}
			}
		}
		if (K9fcD8XVE0P != null && uQicD53JS4Q.HasValue)
		{
			Point value3 = uQicD53JS4Q.Value;
			Pen pen13 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 2.0);
			Brush brush9 = new SolidColorBrush(Color.FromArgb(50, 56, 189, 248));
			dc.DrawEllipse(brush9, pen13, value3, 7.0, 7.0);
			dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(56, 189, 248)), null, value3, 2.5, 2.5);
			FormattedText formattedText8 = new FormattedText($"Nut #{K9fcD8XVE0P.Id} (X={K9fcD8XVE0P.X:F2}, Y={K9fcD8XVE0P.Y:F2}, Z={K9fcD8XVE0P.Z:F2}m)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.5, Brushes.White, 1.0);
			Point origin = new Point(value3.X + 12.0, value3.Y - formattedText8.Height / 2.0);
			dc.DrawRoundedRectangle(rectangle: new Rect(origin.X - 4.0, origin.Y - 2.0, formattedText8.Width + 8.0, formattedText8.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 0.8), radiusX: 3.0, radiusY: 3.0);
			dc.DrawText(formattedText8, origin);
		}
		if (Bl7cDuiEHiJ != null)
		{
			Point val15 = OhUcJRjj6EY(Bl7cDuiEHiJ.X, Bl7cDuiEHiJ.Y, Bl7cDuiEHiJ.Z);
			Point point7 = uQicD53JS4Q ?? e0LcD1ocDH2;
			Pen pen14 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 2.0)
			{
				DashStyle = DashStyles.Dash
			};
			dc.DrawLine(pen14, val15, point7);
			dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(245, 158, 11)), null, val15, 4.0, 4.0);
			double num37 = (K9fcD8XVE0P?.X ?? Bl7cDuiEHiJ.X) - Bl7cDuiEHiJ.X;
			double num38 = (K9fcD8XVE0P?.Y ?? Bl7cDuiEHiJ.Y) - Bl7cDuiEHiJ.Y;
			double num39 = (K9fcD8XVE0P?.Z ?? Bl7cDuiEHiJ.Z) - Bl7cDuiEHiJ.Z;
			double value4 = Math.Sqrt(num37 * num37 + num38 * num38 + num39 * num39);
			FormattedText formattedText9 = new FormattedText((K9fcD8XVE0P != null) ? $"Dam 3D: L = {value4:F2}m (-> Nut #{K9fcD8XVE0P.Id})" : $"L = {value4:F2}m", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 10.0, Brushes.White, 1.0);
			Point origin2 = new Point((val15.X + point7.X) / 2.0 - formattedText9.Width / 2.0, (val15.Y + point7.Y) / 2.0 - 20.0);
			dc.DrawRoundedRectangle(rectangle: new Rect(origin2.X - 4.0, origin2.Y - 2.0, formattedText9.Width + 8.0, formattedText9.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.0), radiusX: 3.0, radiusY: 3.0);
			dc.DrawText(formattedText9, origin2);
		}
		PgMcJGSBiR1("overlay");
		qFQcJA1HufV(dc);
		if (QfNcDya0RQH && eancDSMaN9Z.HasValue)
		{
			Point value5 = eancDSMaN9Z.Value;
			Point mt2cDWl4ZL = Mt2cDWl4ZL5;
			Rect rectangle2 = new Rect(value5, mt2cDWl4ZL);
			bool flag5 = mt2cDWl4ZL.X >= value5.X;
			Color color2 = (flag5 ? Color.FromRgb(56, 189, 248) : Color.FromRgb(34, 197, 94));
			Color color3 = ((!flag5) ? Color.FromArgb(35, 34, 197, 94) : Color.FromArgb(35, 56, 189, 248));
			Pen pen15 = new Pen(new SolidColorBrush(color2), 1.5);
			if (!flag5)
			{
				pen15.DashStyle = DashStyles.Dash;
			}
			dc.DrawRectangle(new SolidColorBrush(color3), pen15, rectangle2);
			FormattedText formattedText10 = new FormattedText(flag5 ? "Window (Gom tron)" : "Crossing (Giao cat)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.5, Brushes.White, 1.0);
			Point origin3 = new Point(rectangle2.X + 6.0, rectangle2.Y - formattedText10.Height - 6.0);
			if (origin3.Y < 4.0)
			{
				origin3.Y = rectangle2.Y + 6.0;
			}
			dc.DrawRoundedRectangle(rectangle: new Rect(origin3.X - 3.0, origin3.Y - 2.0, formattedText10.Width + 6.0, formattedText10.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(210, 15, 23, 42)), pen: new Pen(new SolidColorBrush(color2), 0.8), radiusX: 3.0, radiusY: 3.0);
			dc.DrawText(formattedText10, origin3);
		}
		LCZcJX6PsPq(dc, ActualWidth, ActualHeight);
		FormattedText formattedText11 = new FormattedText("Quét chọn: Giữ chuột trái kéo | Xoay: Chuột phải / Shift + Trái | Di chuyển: Chuột giữa | Phóng to/nhỏ: Lăn chuột | Nhấp đúp: Khôi phục góc nhìn", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.5, new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1.0);
		dc.DrawText(formattedText11, new Point(15.0, ActualHeight - 25.0));
		PgMcJGSBiR1("end");
		RjscJhs4lp6();
		return;
		IL_3ae7:
		bool flag6 = (byte)num36 != 0;
		bool flag7 = num35 != 0 && ViewModel.IsRebarSubTabBeamActive;
		List<Rect> list9 = new List<Rect>();
		foreach (HtColumn item15 in list3)
		{
			if (item15.NBot == null || item15.NTop == null)
			{
				continue;
			}
			Point point8 = OhUcJRjj6EY(item15.NBot.X, item15.NBot.Y, item15.NBot.Z);
			Point point9 = OhUcJRjj6EY(item15.NTop.X, item15.NTop.Y, item15.NTop.Z);
			bool flag8;
			Color color4 = ((!(flag8 = ViewModel.SelectedColumn == item15 || ViewModel.SelectedColumns.Contains(item15))) ? ViewModel.jOYNpa9OwvG(item15) : Color.FromRgb(245, 158, 11));
			double double_51 = Math.Max(0.15, item15.Width);
			double double_52 = Math.Max(0.15, item15.Height);
			double num40 = item15.RotationDeg * Math.PI / 180.0;
			double num41 = Math.Cos(num40);
			double num42 = Math.Sin(num40);
			double double_53 = num41;
			double double_54 = num42;
			double double_55 = 0.0 - num42;
			double double_56 = num41;
			if (ViewModel.IsShow3DColumnsSolid)
			{
				XwucJwV509R(dc, item15, double_51, double_52, double_53, double_54, double_55, double_56, color4, flag8);
			}
			else
			{
				Pen pen16 = (flag8 ? pen10 : new Pen(new SolidColorBrush(color4), 2.5));
				dc.DrawLine(pen16, point8, point9);
				if (ViewModel.IsShowSectionSymbols)
				{
					K4scJ6RrZ3n(dc, item15, double_51, double_52, double_53, double_54, double_55, double_56, color4, flag8);
				}
			}
			if ((ViewModel.IsShowColumnLabels || ViewModel.IsShowColumnSections || ViewModel.ShowColLabelRebar || ViewModel.ShowColLabelFS || ViewModel.ShowColLabelMu || ViewModel.IsShowColumnAs) && !c0DcDfuMLcQ && !IdLcD2iJA1Y)
			{
				bool flag9 = flag7 && !flag8;
				List<string> list10 = new List<string>();
				string text3 = (string.IsNullOrEmpty(item15.GroupName) ? item15.Name : item15.GroupName);
				if (!flag9)
				{
					if (ViewModel.IsShowColumnLabels)
					{
						list10.Add(text3);
					}
					if (ViewModel.IsShowColumnSections)
					{
						list10.Add(item15.SectionDisplay);
					}
					if (ViewModel.ShowColLabelRebar && item15.IsDesigned && !string.IsNullOrEmpty(item15.RebarDisplay))
					{
						list10.Add(item15.RebarDisplay);
					}
					if (ViewModel.ShowColLabelFS && item15.IsDesigned && item15.SafetyFactor > 0.0)
					{
						list10.Add($"FS={item15.SafetyFactor:F2}");
					}
					if (ViewModel.ShowColLabelMu && item15.IsDesigned && item15.SteelRatio > 0.0)
					{
						list10.Add($"μ={item15.SteelRatio:F2}%");
					}
					if (ViewModel.IsShowColumnAs && item15.IsDesigned && item15.AsRequiredCm2 > 0.0)
					{
						list10.Add($"As={item15.AsRequiredCm2:F1}cm²");
					}
				}
				else if (!string.IsNullOrEmpty(text3))
				{
					list10.Add(text3);
				}
				if (list10.Count > 0)
				{
					string textToFormat = string.Join(" | ", list10);
					Point val16 = new Point((point8.X + point9.X) / 2.0, (point8.Y + point9.Y) / 2.0);
					double num43 = point9.X - point8.X;
					double num44 = point9.Y - point8.Y;
					double num45 = Math.Sqrt(num43 * num43 + num44 * num44);
					if (num45 > 8.0)
					{
						double num46 = (0.0 - num44) / num45;
						double num47;
						if (Math.Abs(num46) <= 0.15)
						{
							num47 = 1.0;
						}
						else
						{
							num47 = ((num46 < 0.0) ? (-1.0) : 1.0);
						}
						Color color5;
						if (flag8)
						{
							color5 = Color.FromRgb(245, 158, 11);
						}
						else
						{
							color5 = ((!flag9) ? color4 : Color.FromArgb(145, color4.R, color4.G, color4.B));
						}
						double emSize;
						if (flag9)
						{
							emSize = 7.2;
						}
						else
						{
							emSize = (flag6 ? 8.3 : 8.0);
						}
						Typeface typeface = ((!flag6) ? _typefaceNormal : pFkcD7xubPa);
						FormattedText formattedText12 = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, emSize, new SolidColorBrush(color5), 1.0);
						double num48 = formattedText12.Width + 6.0;
						double num49 = formattedText12.Height + 2.0;
						double num50 = 10.0 + formattedText12.Width * 0.5;
						Point val17 = new Point(val16.X + num47 * num50, val16.Y);
						Rect rectangle3 = new Rect(val17.X - num48 * 0.5, val17.Y - num49 * 0.5, num48, num49);
						Rect val18 = new Rect(rectangle3.X - 1.0, rectangle3.Y - 1.0, rectangle3.Width + 2.0, rectangle3.Height + 2.0);
						bool flag10;
						if (!(flag10 = flag8 || !olXcDlFGIIT(val18, list9)))
						{
							Point val19 = new Point(val16.X - num47 * num50, val16.Y);
							Rect val20 = new Rect(val19.X - num48 * 0.5, val19.Y - num49 * 0.5, num48, num49);
							Rect val21 = new Rect(val20.X - 1.0, val20.Y - 1.0, val20.Width + 2.0, val20.Height + 2.0);
							if (!olXcDlFGIIT(val21, list9))
							{
								val17 = val19;
								rectangle3 = val20;
								val18 = val21;
								flag10 = true;
							}
						}
						if (flag10)
						{
							list9.Add(val18);
							byte a = (byte)((!flag9) ? 215 : 120);
							byte a2;
							if (flag8)
							{
								a2 = byte.MaxValue;
							}
							else if (flag9)
							{
								a2 = 70;
							}
							else
							{
								a2 = (byte)(flag6 ? 190 : 130);
							}
							Color color6 = ((!flag8) ? Color.FromArgb(a2, color4.R, color4.G, color4.B) : Color.FromRgb(245, 158, 11));
							dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(a, 15, 23, 42)), new Pen(new SolidColorBrush(color6), (!flag6) ? 0.6 : 0.8), rectangle3, 2.0, 2.0);
							dc.DrawText(formattedText12, new Point(val17.X - formattedText12.Width / 2.0, val17.Y - formattedText12.Height / 2.0));
						}
					}
				}
			}
			if (!ViewModel.HasValidResults || !ViewModel.IsShowForces || !(ViewModel.DisplayMode == "N"))
			{
				if (!ViewModel.HasValidResults || !ViewModel.IsShowForces || (!(ViewModel.DisplayMode == "colM3") && !(ViewModel.DisplayMode == "colM2") && !(ViewModel.DisplayMode == "M3")))
				{
					if (ViewModel.HasValidResults && ViewModel.IsShowForces && ViewModel.DisplayMode == "V2")
					{
						U8ocJ7h9brp(dc, item15, double_4, ViewModel.IsFillDiagram, flag);
					}
				}
				else
				{
					T4ncJ55njlh(dc, item15, double_6, ViewModel.IsFillDiagram, flag, (ViewModel.DisplayMode == "M3") ? "colM3" : ViewModel.DisplayMode);
				}
			}
			else
			{
				ub2cJ1qFI7U(dc, item15, double_7, ViewModel.IsFillDiagram, flag);
			}
			if (ViewModel.IsShowColumnLocalAxes && item15.NBot != null && item15.NTop != null)
			{
				double double_57 = (item15.NBot.X + item15.NTop.X) / 2.0;
				double double_58 = (item15.NBot.Y + item15.NTop.Y) / 2.0;
				double double_59 = (item15.NBot.Z + item15.NTop.Z) / 2.0;
				HtVec htVec_6 = new HtVec(0.0, 0.0, 1.0);
				double num51 = item15.RotationDeg * Math.PI / 180.0;
				HtVec htVec_7 = new HtVec(Math.Cos(num51), Math.Sin(num51));
				HtVec htVec_8 = new HtVec(0.0 - Math.Sin(num51), Math.Cos(num51));
				q9ocDmCEg9B(dc, double_57, double_58, double_59, htVec_6, htVec_7, htVec_8, 0.45);
			}
		}
		goto IL_1cf6;
		IL_1cf6:
		PgMcJGSBiR1("supports");
		FoundationWorkspace foundationEngine = ViewModel.FoundationEngine;
		if (foundationEngine != null && (foundationEngine.PileCaps.Count > 0 || foundationEngine.StripFootings.Count > 0 || foundationEngine.TieBeams.Count > 0))
		{
			w2VcJYi3HfB(dc, engine, foundationEngine);
		}
		if (ViewModel.IsShowSupports && (list3.Count > 0 || engine.Nodes.Count > 0))
		{
			Brush brush10 = new SolidColorBrush(Color.FromArgb(180, 244, 63, 94));
			Pen pen17 = new Pen(new SolidColorBrush(Color.FromRgb(244, 63, 94)), 1.2);
			Pen pen18 = new Pen(new SolidColorBrush(Color.FromRgb(251, 113, 133)), 1.0);
			if (list3.Count <= 0)
			{
				if (engine.Nodes.Count > 0)
				{
					double pM8Ga4nc4NB = engine.Nodes.Min((HtNode n) => n.Z);
					foreach (HtNode item16 in engine.Nodes.Where((HtNode n) => Math.Abs(n.Z - pM8Ga4nc4NB) < 0.05))
					{
						double x = item16.X;
						double y = item16.Y;
						double z2 = item16.Z;
						double num52 = 0.3;
						double num53 = 0.2;
						Point startPoint2 = OhUcJRjj6EY(x, y, z2);
						Point point10 = OhUcJRjj6EY(x - num53, y - num53, z2 - num52);
						Point point11 = OhUcJRjj6EY(x + num53, y - num53, z2 - num52);
						Point point12 = OhUcJRjj6EY(x + num53, y + num53, z2 - num52);
						Point point13 = OhUcJRjj6EY(x - num53, y + num53, z2 - num52);
						StreamGeometry streamGeometry6 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext6 = streamGeometry6.Open())
						{
							streamGeometryContext6.BeginFigure(startPoint2, isFilled: true, isClosed: true);
							streamGeometryContext6.LineTo(point10, isStroked: true, isSmoothJoin: false);
							streamGeometryContext6.LineTo(point11, isStroked: true, isSmoothJoin: false);
							streamGeometryContext6.BeginFigure(startPoint2, isFilled: true, isClosed: true);
							streamGeometryContext6.LineTo(point11, isStroked: true, isSmoothJoin: false);
							streamGeometryContext6.LineTo(point12, isStroked: true, isSmoothJoin: false);
							streamGeometryContext6.BeginFigure(startPoint2, isFilled: true, isClosed: true);
							streamGeometryContext6.LineTo(point12, isStroked: true, isSmoothJoin: false);
							streamGeometryContext6.LineTo(point13, isStroked: true, isSmoothJoin: false);
							streamGeometryContext6.BeginFigure(startPoint2, isFilled: true, isClosed: true);
							streamGeometryContext6.LineTo(point13, isStroked: true, isSmoothJoin: false);
							streamGeometryContext6.LineTo(point10, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry6).Freeze();
						dc.DrawGeometry(brush10, pen17, streamGeometry6);
						Point point14 = OhUcJRjj6EY(x - num53 * 1.5, y, z2 - num52);
						Point point15 = OhUcJRjj6EY(x + num53 * 1.5, y, z2 - num52);
						dc.DrawLine(pen18, point14, point15);
					}
				}
			}
			else
			{
				double num54 = engine.Columns.Min((HtColumn c) => c.NBot?.Z ?? 0.0);
				foreach (HtColumn kxdGaKyxibg in list3)
				{
					if (kxdGaKyxibg.NBot != null && !(Math.Abs(kxdGaKyxibg.NBot.Z - num54) > 0.1) && (foundationEngine == null || !foundationEngine.PileCaps.Any((HtPileCapModel c) => c.ColumnId == kxdGaKyxibg.Id)) && (foundationEngine == null || !foundationEngine.StripFootings.Any((HtStripFootingModel s) => s.StartColumnId == kxdGaKyxibg.Id || s.EndColumnId == kxdGaKyxibg.Id)))
					{
						double x2 = kxdGaKyxibg.NBot.X;
						double y2 = kxdGaKyxibg.NBot.Y;
						double z3 = kxdGaKyxibg.NBot.Z;
						double num55 = 0.35;
						double num56 = 0.22;
						Point startPoint3 = OhUcJRjj6EY(x2, y2, z3);
						Point point16 = OhUcJRjj6EY(x2 - num56, y2 - num56, z3 - num55);
						Point point17 = OhUcJRjj6EY(x2 + num56, y2 - num56, z3 - num55);
						Point point18 = OhUcJRjj6EY(x2 + num56, y2 + num56, z3 - num55);
						Point point19 = OhUcJRjj6EY(x2 - num56, y2 + num56, z3 - num55);
						StreamGeometry streamGeometry7 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext7 = streamGeometry7.Open())
						{
							streamGeometryContext7.BeginFigure(startPoint3, isFilled: true, isClosed: true);
							streamGeometryContext7.LineTo(point16, isStroked: true, isSmoothJoin: false);
							streamGeometryContext7.LineTo(point17, isStroked: true, isSmoothJoin: false);
							streamGeometryContext7.BeginFigure(startPoint3, isFilled: true, isClosed: true);
							streamGeometryContext7.LineTo(point17, isStroked: true, isSmoothJoin: false);
							streamGeometryContext7.LineTo(point18, isStroked: true, isSmoothJoin: false);
							streamGeometryContext7.BeginFigure(startPoint3, isFilled: true, isClosed: true);
							streamGeometryContext7.LineTo(point18, isStroked: true, isSmoothJoin: false);
							streamGeometryContext7.LineTo(point19, isStroked: true, isSmoothJoin: false);
							streamGeometryContext7.BeginFigure(startPoint3, isFilled: true, isClosed: true);
							streamGeometryContext7.LineTo(point19, isStroked: true, isSmoothJoin: false);
							streamGeometryContext7.LineTo(point16, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry7).Freeze();
						dc.DrawGeometry(brush10, pen17, streamGeometry7);
						Point point20 = OhUcJRjj6EY(x2 - num56 * 1.5, y2, z3 - num55);
						Point point21 = OhUcJRjj6EY(x2 + num56 * 1.5, y2, z3 - num55);
						dc.DrawLine(pen18, point20, point21);
					}
				}
			}
		}
		PgMcJGSBiR1("beams");
		if (!ViewModel.IsShowBeams)
		{
			goto IL_069a;
		}
		Pen pen19 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 3.5);
		int num57;
		int num58;
		if (!ViewModel.IsModule6Rebar)
		{
			num57 = (ViewModel.IsDockTabRebarActive ? 1 : 0);
			if (num57 == 0)
			{
				num58 = 0;
				goto IL_0ab9;
			}
		}
		else
		{
			num57 = 1;
		}
		num58 = (ViewModel.IsRebarSubTabColumnActive ? 1 : 0);
		goto IL_0ab9;
		IL_0ab9:
		bool flag11 = (byte)num58 != 0;
		bool flag12 = num57 != 0 && ViewModel.IsRebarSubTabBeamActive;
		List<Rect> list11 = new List<Rect>();
		foreach (HtBeam item17 in list4)
		{
			if (item17.N1 == null || item17.N2 == null)
			{
				continue;
			}
			Point point22 = OhUcJRjj6EY(item17.N1.X, item17.N1.Y, item17.N1.Z);
			Point point23 = OhUcJRjj6EY(item17.N2.X, item17.N2.Y, item17.N2.Z);
			bool flag13;
			Color color7 = ((flag13 = ViewModel.SelectedBeam == item17 || ViewModel.SelectedBeams.Contains(item17)) ? Color.FromRgb(245, 158, 11) : ViewModel.PnLNpKFbkR2(item17));
			Pen pen20 = (flag13 ? pen19 : new Pen(new SolidColorBrush(color7), 2.0));
			dc.DrawLine(pen20, point22, point23);
			if (ViewModel.IsShowSectionSymbols)
			{
				tJTcJron2F2(dc, item17, color7, flag13);
			}
			bool flag14 = ViewModel.IsShowBeamRebar && (!string.IsNullOrEmpty(item17.RebarBottomMid) || !string.IsNullOrEmpty(item17.RebarTopLeft));
			if (((ViewModel.IsShowBeamSections || ViewModel.IsShowBeamLabels) | flag14) && !c0DcDfuMLcQ && !IdLcD2iJA1Y)
			{
				double num59 = point23.X - point22.X;
				double num60 = point23.Y - point22.Y;
				double num61 = Math.Sqrt(num59 * num59 + num60 * num60);
				if (num61 > 35.0)
				{
					double num62 = Math.Atan2(num60, num59) * 180.0 / Math.PI;
					if (num62 <= 90.0)
					{
						if (num62 < -90.0)
						{
							num62 += 180.0;
						}
					}
					else
					{
						num62 -= 180.0;
					}
					double num63 = (0.0 - num60) / num61;
					double num64 = num59 / num61;
					if (!(num64 <= 0.0) || (Math.Abs(num64) < 0.001 && num63 < 0.0))
					{
						num63 = 0.0 - num63;
						num64 = 0.0 - num64;
					}
					bool flag15 = flag11 && !flag13;
					string text4 = "";
					if (flag15)
					{
						if (!ViewModel.IsShowBeamLabels || string.IsNullOrEmpty(item17.Name))
						{
							if (ViewModel.IsShowBeamSections && !string.IsNullOrEmpty(item17.SectionDisplay))
							{
								text4 = item17.SectionDisplay;
							}
						}
						else
						{
							text4 = item17.Name;
						}
					}
					else if (!ViewModel.IsShowBeamLabels || !ViewModel.IsShowBeamSections)
					{
						if (!ViewModel.IsShowBeamSections)
						{
							if (ViewModel.IsShowBeamLabels)
							{
								text4 = item17.Name;
							}
						}
						else
						{
							text4 = item17.SectionDisplay;
						}
					}
					else
					{
						text4 = item17.Name + " (" + item17.SectionDisplay + ")";
					}
					Point val22 = new Point((point22.X + point23.X) / 2.0, (point22.Y + point23.Y) / 2.0);
					bool flag16 = false;
					if (!string.IsNullOrEmpty(text4))
					{
						double num65 = 10.0;
						Point point_ = new Point(val22.X + num63 * num65, val22.Y + num64 * num65);
						Color color8;
						if (flag13)
						{
							color8 = Color.FromRgb(245, 158, 11);
						}
						else
						{
							color8 = ((!flag15) ? Color.FromRgb(148, 163, 184) : Color.FromArgb(145, 148, 163, 184));
						}
						double emSize2;
						if (flag15)
						{
							emSize2 = 7.2;
						}
						else
						{
							emSize2 = ((!flag12) ? 8.0 : 8.2);
						}
						FormattedText formattedText13 = new FormattedText(text4, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, _typefaceNormal, emSize2, new SolidColorBrush(color8), 1.0);
						double num66 = formattedText13.Width + 4.0;
						double num67 = formattedText13.Height + 2.0;
						Rect rectangle4 = new Rect(point_.X - num66 * 0.5, point_.Y - num67 * 0.5, num66, num67);
						Rect val23 = sV0cDejyMG2(point_, num66 + 2.0, num67 + 2.0, num62);
						if (flag13 || !olXcDlFGIIT(val23, list11))
						{
							list11.Add(val23);
							byte a3 = (byte)((!flag15) ? 205 : 115);
							byte a4 = (byte)(flag15 ? 85 : byte.MaxValue);
							dc.PushTransform(new RotateTransform(num62, point_.X, point_.Y));
							dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(a3, 15, 23, 42)), new Pen(new SolidColorBrush(Color.FromArgb(a4, 40, 50, 70)), 0.6), rectangle4, 2.0, 2.0);
							dc.DrawText(formattedText13, new Point(point_.X - formattedText13.Width / 2.0, point_.Y - formattedText13.Height / 2.0));
							dc.Pop();
							flag16 = true;
						}
					}
					if (flag14 && !flag15 && ((num61 >= 65.0) | flag13))
					{
						Brush brush_ = new SolidColorBrush(Color.FromRgb(56, 189, 248));
						Brush brush_2 = new SolidColorBrush(Color.FromRgb(52, 211, 153));
						Brush brush_3 = new SolidColorBrush(Color.FromRgb(251, 191, 36));
						Brush brush_4 = new SolidColorBrush(Color.FromArgb(220, 10, 15, 24));
						Pen pen_ = new Pen(new SolidColorBrush(Color.FromRgb(45, 58, 82)), 0.6);
						Point point_2 = new Point(point22.X + num59 / 7.0, point22.Y + num60 / 7.0);
						Point point_3 = val22;
						Point point_4 = new Point(point22.X + num59 * 6.0 / 7.0, point22.Y + num60 * 6.0 / 7.0);
						double num68 = 10.5;
						double num69 = (flag16 ? 22.0 : 10.5);
						string text5 = ((!string.IsNullOrEmpty(item17.RebarStirrupLeft)) ? item17.RebarStirrupLeft : item17.RebarStirrup);
						string text6 = ((!string.IsNullOrEmpty(item17.RebarStirrupRight)) ? item17.RebarStirrupRight : item17.RebarStirrup);
						if (ViewModel.ShowBotRebar && !string.IsNullOrEmpty(item17.RebarBottomMid))
						{
							qWOcD9dYg5y(dc, item17.RebarBottomMid, point_3, (0.0 - num63) * num68, (0.0 - num64) * num68, num62, brush_2, brush_4, pen_, list11, flag13);
						}
						if ((num61 >= 115.0) | flag13)
						{
							if (ViewModel.ShowTopRebar && !string.IsNullOrEmpty(item17.RebarTopLeft))
							{
								qWOcD9dYg5y(dc, item17.RebarTopLeft, point_2, num63 * num68, num64 * num68, num62, brush_, brush_4, pen_, list11, flag13);
							}
							if (ViewModel.ShowTopRebar && !string.IsNullOrEmpty(item17.RebarTopRight))
							{
								qWOcD9dYg5y(dc, item17.RebarTopRight, point_4, num63 * num68, num64 * num68, num62, brush_, brush_4, pen_, list11, flag13);
							}
						}
						bool flag17 = string.Equals(item17.RebarTopMid, item17.RebarTopLeft, StringComparison.Ordinal) && string.Equals(item17.RebarTopMid, item17.RebarTopRight, StringComparison.Ordinal);
						if (ViewModel.ShowTopRebar && !string.IsNullOrEmpty(item17.RebarTopMid) && ((!flag17 || num61 >= 210.0) | flag13))
						{
							qWOcD9dYg5y(dc, item17.RebarTopMid, point_3, num63 * num69, num64 * num69, num62, brush_, brush_4, pen_, list11, flag13);
						}
						if (ViewModel.ShowStirrup && ((num61 >= 155.0) | flag13))
						{
							if (!string.IsNullOrEmpty(text5))
							{
								qWOcD9dYg5y(dc, text5, point_2, (0.0 - num63) * num68, (0.0 - num64) * num68, num62, brush_3, brush_4, pen_, list11, flag13);
							}
							if (!string.IsNullOrEmpty(text6) && ((!string.Equals(text6, text5, StringComparison.Ordinal) || num61 >= 230.0) | flag13))
							{
								qWOcD9dYg5y(dc, text6, point_4, (0.0 - num63) * num68, (0.0 - num64) * num68, num62, brush_3, brush_4, pen_, list11, flag13);
							}
							if (!string.IsNullOrEmpty(item17.RebarStirrupMid) && !string.Equals(item17.RebarStirrupMid, text5, StringComparison.Ordinal) && ((num61 >= 195.0) | flag13))
							{
								qWOcD9dYg5y(dc, item17.RebarStirrupMid, point_3, num63 * num69, num64 * num69, num62, brush_3, brush_4, pen_, list11, flag13);
							}
						}
					}
				}
			}
			if (ViewModel.HasValidResults && ViewModel.IsShowForces)
			{
				if (!(ViewModel.DisplayMode == "M3") || item17.Stations.Count <= 0)
				{
					if (!(ViewModel.DisplayMode == "V2"))
					{
						if (!(ViewModel.DisplayMode == "T"))
						{
							if (ViewModel.DisplayMode == "N")
							{
								QWKcJObrEjQ(dc, item17, double_7, ViewModel.IsFillDiagram, flag);
							}
						}
						else
						{
							cFgcJu9vFtT(dc, item17, double_5, ViewModel.IsFillDiagram, flag);
						}
					}
					else
					{
						BmgcJ8PgYSr(dc, item17, double_4, ViewModel.IsFillDiagram, flag);
					}
				}
				else
				{
					l33cJS9IdWg(dc, item17, double_3, ViewModel.IsFillDiagram, flag);
				}
			}
			if (ViewModel.IsShowBeamLocalAxes && item17.N1 != null && item17.N2 != null)
			{
				double double_60 = (item17.N1.X + item17.N2.X) / 2.0;
				double double_61 = (item17.N1.Y + item17.N2.Y) / 2.0;
				double double_62 = (item17.N1.Z + item17.N2.Z) / 2.0;
				HtVec htVec11 = new HtVec(item17.N2.X - item17.N1.X, item17.N2.Y - item17.N1.Y, item17.N2.Z - item17.N1.Z);
				if (htVec11.Length > 1E-06)
				{
					HtVec htVec12 = htVec11.Unit();
					HtVec b3 = ((Math.Abs(htVec12.Z) <= 0.99) ? new HtVec(0.0, 0.0, 1.0) : new HtVec(0.0, 1.0));
					HtVec htVec_9 = htVec12.Cross(b3).Unit();
					b3 = htVec_9.Cross(htVec12).Unit();
					q9ocDmCEg9B(dc, double_60, double_61, double_62, htVec12, b3, htVec_9, 0.45);
				}
			}
		}
		goto IL_069a;
	}

	private static Pen J1RcJJR6W24(Color color_0, double double_13, DashStyle dashStyle_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		Pen pen = new Pen(solidColorBrush, double_13);
		if (dashStyle_0 != null)
		{
			pen.DashStyle = dashStyle_0;
		}
		((Freezable)pen).Freeze();
		return pen;
	}

	private static (long, long, long) znjcJDQG8YN(HtVec htVec_0)
	{
		return ((long)Math.Round(htVec_0.X * 1000.0), (long)Math.Round(htVec_0.Y * 1000.0), (long)Math.Round(htVec_0.Z * 1000.0));
	}

	private void bnCcJb0u5Ak(IList<HtShellQuad> ilist_0, string string_1)
	{
		HtShellQuad htShellQuad = null;
		HtShellQuad htShellQuad2 = null;
		foreach (HtShellQuad item in ilist_0)
		{
			if (item.Vertices.Length == 4)
			{
				if (htShellQuad == null)
				{
					htShellQuad = item;
				}
				htShellQuad2 = item;
			}
		}
		if (htShellQuad != null)
		{
			string text = string_1 + "|" + ViewModel.ActiveCase + "|" + ilist_0.Count.ToString(CultureInfo.InvariantCulture) + "|" + RuntimeHelpers.GetHashCode(htShellQuad).ToString(CultureInfo.InvariantCulture) + "|" + RuntimeHelpers.GetHashCode(htShellQuad2).ToString(CultureInfo.InvariantCulture) + "|" + htShellQuad.GetCornerValue(string_1, 0).ToString("R", CultureInfo.InvariantCulture) + "|" + htShellQuad2.GetCornerValue(string_1, 2).ToString("R", CultureInfo.InvariantCulture);
			if (text == PL0cDpI9Z2R)
			{
				return;
			}
			Dictionary<(long, long, long), double> dictionary = new Dictionary<(long, long, long), double>();
			Dictionary<(long, long, long), int> dictionary2 = new Dictionary<(long, long, long), int>();
			foreach (HtShellQuad item2 in ilist_0)
			{
				if (item2.Vertices.Length == 4)
				{
					for (int i = 0; i < 4; i++)
					{
						(long, long, long) key = znjcJDQG8YN(item2.Vertices[i]);
						double cornerValue = item2.GetCornerValue(string_1, i);
						dictionary.TryGetValue(key, out var value);
						dictionary[key] = value + cornerValue;
						dictionary2.TryGetValue(key, out var value2);
						dictionary2[key] = value2 + 1;
					}
				}
			}
			s0ZcDtTEeui.Clear();
			double num = double.MaxValue;
			double num2 = double.MinValue;
			foreach (KeyValuePair<(long, long, long), double> item3 in dictionary)
			{
				double num3 = item3.Value / (double)dictionary2[item3.Key];
				if (!(num3 >= num))
				{
					num = num3;
				}
				if (num3 > num2)
				{
					num2 = num3;
				}
			}
			foreach (HtShellQuad item4 in ilist_0)
			{
				if (item4.Vertices.Length == 4)
				{
					double[] array = new double[4];
					for (int j = 0; j < 4; j++)
					{
						(long, long, long) key2 = znjcJDQG8YN(item4.Vertices[j]);
						array[j] = dictionary[key2] / (double)dictionary2[key2];
					}
					s0ZcDtTEeui[item4] = array;
				}
			}
			ipQcDz0VbBV = num;
			OjOcbVU2kH6 = num2;
			PL0cDpI9Z2R = text;
		}
		else
		{
			PL0cDpI9Z2R = null;
			s0ZcDtTEeui.Clear();
			ipQcDz0VbBV = 0.0;
			OjOcbVU2kH6 = 0.0;
		}
	}

	private double[] NWPcJvZACyU(HtShellQuad htShellQuad_0, string string_1)
	{
		if (!s0ZcDtTEeui.TryGetValue(htShellQuad_0, out var value))
		{
			return new double[4]
			{
				htShellQuad_0.GetCornerValue(string_1, 0),
				htShellQuad_0.GetCornerValue(string_1, 1),
				htShellQuad_0.GetCornerValue(string_1, 2),
				htShellQuad_0.GetCornerValue(string_1, 3)
			};
		}
		return value;
	}

	private void xcxcJBfivYd(DrawingContext drawingContext_0, Pen pen_1, IEnumerable<HtShellQuad> ienumerable_0)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		HashSet<((long, long, long), (long, long, long))> hashSet = new HashSet<((long, long, long), (long, long, long))>();
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			foreach (HtShellQuad item2 in ienumerable_0)
			{
				if (item2.Vertices.Length != 4)
				{
					continue;
				}
				for (int i = 0; i < 4; i++)
				{
					HtVec htVec_ = item2.Vertices[i];
					HtVec htVec_2 = item2.Vertices[(i + 1) % 4];
					(long, long, long) tuple = znjcJDQG8YN(htVec_);
					(long, long, long) tuple2 = znjcJDQG8YN(htVec_2);
					((long, long, long), (long, long, long)) item = ((tuple.CompareTo(tuple2) > 0) ? (tuple2, tuple) : (tuple, tuple2));
					if (hashSet.Add(item))
					{
						streamGeometryContext.BeginFigure(OhUcJRjj6EY(htVec_.X, htVec_.Y, htVec_.Z), isFilled: false, isClosed: false);
						streamGeometryContext.LineTo(OhUcJRjj6EY(htVec_2.X, htVec_2.Y, htVec_2.Z), isStroked: true, isSmoothJoin: false);
					}
				}
			}
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(null, pen_1, streamGeometry);
	}

	private void PgMcJGSBiR1(string string_1)
	{
		dxJcbsfm6Lb.Add((string_1, (long)((double)iRocbnRkyN2.ElapsedTicks * 1000000.0 / (double)Stopwatch.Frequency)));
	}

	private void RjscJhs4lp6()
	{
		long elapsedMilliseconds = iRocbnRkyN2.ElapsedMilliseconds;
		if (elapsedMilliseconds < 80L || (DateTime.Now - ItccbHbQOJU).TotalSeconds < 1.0)
		{
			return;
		}
		ItccbHbQOJU = DateTime.Now;
		StringBuilder stringBuilder = new StringBuilder($"Canvas3D khung cham {elapsedMilliseconds}ms (shell={(ViewModel?.Engine?.ShellMesh?.Count).GetValueOrDefault()}):");
		long num = 0L;
		string text = "start";
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		List<string> list = new List<string>();
		foreach (var item in dxJcbsfm6Lb)
		{
			if (!dictionary.ContainsKey(text))
			{
				dictionary[text] = 0.0;
				list.Add(text);
			}
			dictionary[text] += (double)(item.Item2 - num) / 1000.0;
			num = item.Item2;
			(text, _) = item;
		}
		foreach (string item2 in list)
		{
			if (dictionary[item2] >= 3.0)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 2, stringBuilder2);
				handler.AppendLiteral(" ");
				handler.AppendFormatted(item2);
				handler.AppendLiteral("=");
				handler.AppendFormatted(dictionary[item2], "F0");
				stringBuilder2.Append(ref handler);
			}
		}
		HtFemLogger.Info(stringBuilder.ToString());
	}

	private void XwucJwV509R(DrawingContext drawingContext_0, HtColumn htColumn_0, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, Color color_0, bool bool_5)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		if (htColumn_0.NBot != null && htColumn_0.NTop != null)
		{
			double z = htColumn_0.NBot.Z;
			double z2 = htColumn_0.NTop.Z;
			double x = htColumn_0.NBot.X;
			double y = htColumn_0.NBot.Y;
			double x2 = htColumn_0.NTop.X;
			double y2 = htColumn_0.NTop.Y;
			double num = double_13 * 0.5;
			double num2 = double_14 * 0.5;
			Point val = OhUcJRjj6EY(x - num * double_15 - num2 * double_17, y - num * double_16 - num2 * double_18, z);
			Point val2 = OhUcJRjj6EY(x + num * double_15 - num2 * double_17, y + num * double_16 - num2 * double_18, z);
			Point val3 = OhUcJRjj6EY(x + num * double_15 + num2 * double_17, y + num * double_16 + num2 * double_18, z);
			Point val4 = OhUcJRjj6EY(x - num * double_15 + num2 * double_17, y - num * double_16 + num2 * double_18, z);
			Point val5 = OhUcJRjj6EY(x2 - num * double_15 - num2 * double_17, y2 - num * double_16 - num2 * double_18, z2);
			Point val6 = OhUcJRjj6EY(x2 + num * double_15 - num2 * double_17, y2 + num * double_16 - num2 * double_18, z2);
			Point val7 = OhUcJRjj6EY(x2 + num * double_15 + num2 * double_17, y2 + num * double_16 + num2 * double_18, z2);
			Point val8 = OhUcJRjj6EY(x2 - num * double_15 + num2 * double_17, y2 - num * double_16 + num2 * double_18, z2);
			Pen pen_ = ((!bool_5) ? new Pen(new SolidColorBrush(Color.FromArgb(160, 20, 30, 45)), 0.6) : new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.8));
			Brush brush_ = new SolidColorBrush(Color.FromArgb(220, (byte)Math.Min(255, color_0.R + 25), (byte)Math.Min(255, color_0.G + 25), (byte)Math.Min(255, color_0.B + 25)));
			Brush brush_2 = new SolidColorBrush(Color.FromArgb(180, color_0.R, color_0.G, color_0.B));
			Brush brush_3 = new SolidColorBrush(Color.FromArgb(140, (byte)Math.Max(0, color_0.R - 25), (byte)Math.Max(0, color_0.G - 25), (byte)Math.Max(0, color_0.B - 25)));
			u7GcJQFR9vE(drawingContext_0, brush_, pen_, val5, val6, val7, val8);
			u7GcJQFR9vE(drawingContext_0, brush_2, pen_, val, val2, val6, val5);
			u7GcJQFR9vE(drawingContext_0, brush_3, pen_, val2, val3, val7, val6);
			u7GcJQFR9vE(drawingContext_0, brush_2, pen_, val3, val4, val8, val7);
			u7GcJQFR9vE(drawingContext_0, brush_3, pen_, val4, val, val5, val8);
		}
	}

	private void u7GcJQFR9vE(DrawingContext drawingContext_0, Brush brush_0, Pen pen_1, Point point_4, Point point_5, Point point_6, Point point_7)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(point_4, isFilled: true, isClosed: true);
			streamGeometryContext.LineTo(point_5, isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(point_6, isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(point_7, isStroked: true, isSmoothJoin: false);
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(brush_0, pen_1, streamGeometry);
	}

	private void K4scJ6RrZ3n(DrawingContext drawingContext_0, HtColumn htColumn_0, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, Color color_0, bool bool_5)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		if (htColumn_0.NBot != null && htColumn_0.NTop != null)
		{
			double num = (htColumn_0.NBot.X + htColumn_0.NTop.X) * 0.5;
			double num2 = (htColumn_0.NBot.Y + htColumn_0.NTop.Y) * 0.5;
			double double_19 = (htColumn_0.NBot.Z + htColumn_0.NTop.Z) * 0.5;
			double num3 = double_13 * 0.5;
			double num4 = double_14 * 0.5;
			Point point_ = OhUcJRjj6EY(num - num3 * double_15 - num4 * double_17, num2 - num3 * double_16 - num4 * double_18, double_19);
			Point point_2 = OhUcJRjj6EY(num + num3 * double_15 - num4 * double_17, num2 + num3 * double_16 - num4 * double_18, double_19);
			Point point_3 = OhUcJRjj6EY(num + num3 * double_15 + num4 * double_17, num2 + num3 * double_16 + num4 * double_18, double_19);
			Point point_4 = OhUcJRjj6EY(num - num3 * double_15 + num4 * double_17, num2 - num3 * double_16 + num4 * double_18, double_19);
			Pen pen_ = (bool_5 ? new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.2) : new Pen(new SolidColorBrush(color_0), 1.6));
			Brush brush_ = new SolidColorBrush(Color.FromArgb(40, color_0.R, color_0.G, color_0.B));
			u7GcJQFR9vE(drawingContext_0, brush_, pen_, point_, point_2, point_3, point_4);
		}
	}

	private void tJTcJron2F2(DrawingContext drawingContext_0, HtBeam htBeam_0, Color color_0, bool bool_5)
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		if (htBeam_0.N1 == null || htBeam_0.N2 == null)
		{
			return;
		}
		double x = htBeam_0.N1.X;
		double y = htBeam_0.N1.Y;
		double z = htBeam_0.N1.Z;
		double x2 = htBeam_0.N2.X;
		double y2 = htBeam_0.N2.Y;
		double z2 = htBeam_0.N2.Z;
		double num = x2 - x;
		double num2 = y2 - y;
		double num3 = z2 - z;
		double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		if (!(num4 < 0.05))
		{
			double num5 = num / num4;
			double num6 = num2 / num4;
			double num7 = num3 / num4;
			double num8 = Math.Sqrt(num5 * num5 + num6 * num6);
			double num9;
			double num10;
			double num11;
			if (num8 <= 0.0001)
			{
				num9 = 1.0;
				num10 = 0.0;
				num11 = 0.0;
			}
			else
			{
				num9 = (0.0 - num6) / num8;
				num10 = num5 / num8;
				num11 = 0.0;
			}
			double num12 = num6 * num11 - num7 * num10;
			double num13 = num7 * num9 - num5 * num11;
			double num14 = num5 * num10 - num6 * num9;
			if (!(num14 >= 0.0))
			{
				num12 = 0.0 - num12;
				num13 = 0.0 - num13;
				num14 = 0.0 - num14;
			}
			double num15 = Math.Max(0.1, htBeam_0.Width) * 0.5;
			double num16 = Math.Max(0.15, htBeam_0.Height) * 0.5;
			double num17 = (x + x2) * 0.5;
			double num18 = (y + y2) * 0.5;
			double num19 = (z + z2) * 0.5;
			Point point_ = OhUcJRjj6EY(num17 - num15 * num9 - num16 * num12, num18 - num15 * num10 - num16 * num13, num19 - num15 * num11 - num16 * num14);
			Point point_2 = OhUcJRjj6EY(num17 + num15 * num9 - num16 * num12, num18 + num15 * num10 - num16 * num13, num19 + num15 * num11 - num16 * num14);
			Point point_3 = OhUcJRjj6EY(num17 + num15 * num9 + num16 * num12, num18 + num15 * num10 + num16 * num13, num19 + num15 * num11 + num16 * num14);
			Point point_4 = OhUcJRjj6EY(num17 - num15 * num9 + num16 * num12, num18 - num15 * num10 + num16 * num13, num19 - num15 * num11 + num16 * num14);
			Pen pen_ = ((!bool_5) ? new Pen(new SolidColorBrush(color_0), 1.6) : new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.2));
			Brush brush_ = new SolidColorBrush(Color.FromArgb(40, color_0.R, color_0.G, color_0.B));
			u7GcJQFR9vE(drawingContext_0, brush_, pen_, point_, point_2, point_3, point_4);
		}
	}

	private void LCZcJX6PsPq(DrawingContext drawingContext_0, double double_13, double double_14)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null || (ViewModel.HasValidResults && ViewModel.IsShowForces && ViewModel.DisplayMode != null && ViewModel.DisplayMode.StartsWith("shell")) || (ViewModel.SelectedColumnColorMode == ColumnColorMode.Default && !ViewModel.IsShowSectionSymbols))
		{
			return;
		}
		double num = 180.0;
		double num2 = Math.Max(10.0, double_13 - num - 14.0);
		double num3 = 16.0;
		if (ViewModel.SelectedColumnColorMode == ColumnColorMode.Section || ViewModel.SelectedColumnColorMode == ColumnColorMode.Material)
		{
			List<KeyValuePair<string, Color>> list = ViewModel.DyNNtQxIQ49();
			if (list.Count != 0)
			{
				int num4 = Math.Min(list.Count, 14);
				num = 200.0;
				num2 = Math.Max(10.0, double_13 - num - 14.0);
				double num5 = 26.0 + (double)num4 * 15.0 + ((list.Count <= num4) ? 0.0 : 15.0) + 6.0;
				drawingContext_0.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0), new Rect(num2, num3, num, num5), 4.0, 4.0);
				FormattedText formattedText = new FormattedText(ViewModel.SectionColorLegendTitle, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.5, new SolidColorBrush(Color.FromRgb(251, 191, 36)), 1.0);
				drawingContext_0.DrawText(formattedText, new Point(num2 + (num - formattedText.Width) / 2.0, num3 + 6.0));
				double num6 = num3 + 24.0;
				for (int i = 0; i < num4; i++)
				{
					FQ4cJ0gdyvP(drawingContext_0, num2 + 12.0, num6, list[i].Value, list[i].Key);
					num6 += 15.0;
				}
				if (list.Count > num4)
				{
					FQ4cJ0gdyvP(drawingContext_0, num2 + 12.0, num6, Color.FromRgb(100, 116, 139), $"... và {list.Count - num4} mục khác");
				}
			}
		}
		else if (ViewModel.SelectedColumnColorMode != ColumnColorMode.FS)
		{
			if (ViewModel.SelectedColumnColorMode != ColumnColorMode.Group)
			{
				if (ViewModel.SelectedColumnColorMode == ColumnColorMode.Section)
				{
					double num7 = 48.0;
					drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(num2, num3, num, num7), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0), radiusX: 4.0, radiusY: 4.0);
					FormattedText formattedText2 = new FormattedText("MÀU THEO TIẾT DIỆN (b × h)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.5, new SolidColorBrush(Color.FromRgb(251, 191, 36)), 1.0);
					drawingContext_0.DrawText(formattedText2, new Point(num2 + (num - formattedText2.Width) / 2.0, num3 + 6.0));
					FormattedText formattedText3 = new FormattedText("Mỗi kích thước tiết diện được tô 1 màu", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, _typefaceNormal, 8.5, new SolidColorBrush(Color.FromRgb(203, 213, 225)), 1.0);
					drawingContext_0.DrawText(formattedText3, new Point(num2 + (num - formattedText3.Width) / 2.0, num3 + 25.0));
				}
			}
			else
			{
				double num8 = 48.0;
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(num2, num3, num, num8), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0), radiusX: 4.0, radiusY: 4.0);
				FormattedText formattedText4 = new FormattedText("MÀU THEO NHÓM (GROUP)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.5, new SolidColorBrush(Color.FromRgb(52, 211, 153)), 1.0);
				drawingContext_0.DrawText(formattedText4, new Point(num2 + (num - formattedText4.Width) / 2.0, num3 + 6.0));
				FormattedText formattedText5 = new FormattedText("Mỗi nhóm cột được tô 1 màu phân biệt", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, _typefaceNormal, 8.5, new SolidColorBrush(Color.FromRgb(203, 213, 225)), 1.0);
				drawingContext_0.DrawText(formattedText5, new Point(num2 + (num - formattedText5.Width) / 2.0, num3 + 25.0));
			}
		}
		else
		{
			double num9 = 92.0;
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(num2, num3, num, num9), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0), radiusX: 4.0, radiusY: 4.0);
			FormattedText formattedText6 = new FormattedText("CHÚ THÍCH HỆ SỐ FS (CỘT)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.5, new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.0);
			drawingContext_0.DrawText(formattedText6, new Point(num2 + (num - formattedText6.Width) / 2.0, num3 + 6.0));
			double num10 = num3 + 24.0;
			FQ4cJ0gdyvP(drawingContext_0, num2 + 12.0, num10, Color.FromRgb(59, 130, 246), "FS ≥ 2.0 (Dư an toàn)");
			num10 += 15.0;
			FQ4cJ0gdyvP(drawingContext_0, num2 + 12.0, num10, Color.FromRgb(34, 197, 94), "1.2 ≤ FS < 2.0 (Đạt)");
			num10 += 15.0;
			FQ4cJ0gdyvP(drawingContext_0, num2 + 12.0, num10, Color.FromRgb(249, 115, 22), "1.0 ≤ FS < 1.2 (Cận biên)");
			num10 += 15.0;
			FQ4cJ0gdyvP(drawingContext_0, num2 + 12.0, num10, Color.FromRgb(239, 68, 68), "FS < 1.0 (Không đạt)");
		}
	}

	private void FQ4cJ0gdyvP(DrawingContext drawingContext_0, double double_13, double double_14, Color color_0, string string_1)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		drawingContext_0.DrawRectangle(rectangle: new Rect(double_13, double_14 + 2.0, 10.0, 10.0), brush: new SolidColorBrush(color_0), pen: new Pen(new SolidColorBrush(Color.FromArgb(120, 0, 0, 0)), 0.5));
		FormattedText formattedText = new FormattedText(string_1, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, _typefaceNormal, 8.5, new SolidColorBrush(Color.FromRgb(226, 232, 240)), 1.0);
		drawingContext_0.DrawText(formattedText, new Point(double_13 + 16.0, double_14));
	}

	private void L2fcJ2DONGx(DrawingContext drawingContext_0, double double_13, double double_14, string string_1)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		string text = ((!(string_1 == "shellUz")) ? "kNm/m" : "mm");
		string text2 = string_1 switch
		{
			"shellMxx" => "Mxx (Uốn X)", 
			"shellMxy" => "Mxy (Xoắn)", 
			"shellMyy" => "Myy (Uốn Y)", 
			"shellUz" => "Uz (Độ võng)", 
			_ => string_1, 
		};
		double num = 260.0;
		double num2 = 12.0;
		double num3 = Math.Max(14.0, ActualWidth - num - 24.0);
		double num4 = 20.0;
		drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(num3 - 8.0, 2.0, 276.0, 46.0), brush: new SolidColorBrush(Color.FromArgb(225, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0), radiusX: 4.0, radiusY: 4.0);
		Color[] array = Enumerable.Reverse(HtFemCanvas.L4WcJHbamkM).Concat(HtFemCanvas.AV1cJseDOXI).ToArray();
		double num5 = num / (double)array.Length;
		for (int i = 0; i < array.Length; i++)
		{
			drawingContext_0.DrawRectangle(rectangle: new Rect(num3 + (double)i * num5, num4, num5, num2), brush: new SolidColorBrush(array[i]), pen: new Pen(new SolidColorBrush(Color.FromArgb(60, 0, 0, 0)), 0.5));
		}
		FormattedText formattedText = new FormattedText(text2 + " (" + text + ")", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.0, Brushes.White, 1.0);
		FormattedText formattedText2 = new FormattedText($"{double_13:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.0, new SolidColorBrush(Color.FromRgb(217, 70, 239)), 1.0);
		FormattedText formattedText3 = new FormattedText($"{double_13 * 0.5:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, jgqcDOIxaVy, 7.5, new SolidColorBrush(Color.FromRgb(249, 115, 22)), 1.0);
		FormattedText formattedText4 = new FormattedText("0.0", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.0, new SolidColorBrush(Color.FromRgb(34, 197, 94)), 1.0);
		FormattedText formattedText5 = new FormattedText($"+{double_14 * 0.5:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, jgqcDOIxaVy, 7.5, new SolidColorBrush(Color.FromRgb(6, 182, 212)), 1.0);
		FormattedText formattedText6 = new FormattedText($"+{double_14:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.0, new SolidColorBrush(Color.FromRgb(147, 197, 253)), 1.0);
		drawingContext_0.DrawText(formattedText, new Point(num3, num4 - formattedText.Height - 3.0));
		drawingContext_0.DrawText(formattedText2, new Point(num3, num4 + num2 + 2.0));
		drawingContext_0.DrawText(formattedText3, new Point(num3 + num * 0.25 - formattedText3.Width / 2.0, num4 + num2 + 2.0));
		drawingContext_0.DrawText(formattedText4, new Point(num3 + num * (2205.0 / 4095.0) - formattedText4.Width / 2.0, num4 + num2 + 2.0));
		drawingContext_0.DrawText(formattedText5, new Point(num3 + num * 0.75 - formattedText5.Width / 2.0, num4 + num2 + 2.0));
		drawingContext_0.DrawText(formattedText6, new Point(num3 + num - formattedText6.Width, num4 + num2 + 2.0));
	}

	private static List<(double, double)> sBncJfZRubL(List<HtStationForce> list_1, double double_13, double double_14, double double_15, int int_2)
	{
		List<(double, double)> list = new List<(double, double)>();
		if (list_1 == null || list_1.Count == 0 || double_13 <= 0.0 || !(double_15 > double_14))
		{
			return list;
		}
		int num = Math.Max(30, int_2);
		double num2 = (double_15 - double_14) / (double)num;
		for (int i = 0; i <= num; i++)
		{
			double num3 = double_14 + (double)i * num2;
			list.Add((num3, H1RcDZJSkmR(num3)));
		}
		foreach (HtStationForce aajGadaoF6t in list_1)
		{
			if (aajGadaoF6t.IsMeshNode && aajGadaoF6t.X > double_14 + 0.0001 && aajGadaoF6t.X < double_15 - 0.0001 && !list.Any(((double X, double M) r) => Math.Abs(r.X - aajGadaoF6t.X) < 0.0001))
			{
				list.Add((aajGadaoF6t.X, aajGadaoF6t.M3));
			}
		}
		return list.OrderBy(((double X, double M) r) => r.X).ToList();
		double H1RcDZJSkmR(double num4)
		{
			if (!(num4 > list_1[0].X))
			{
				return list_1[0].M3;
			}
			if (num4 < list_1[list_1.Count - 1].X)
			{
				for (int j = 0; j < list_1.Count - 1; j++)
				{
					if (!(num4 < list_1[j].X) && num4 <= list_1[j + 1].X)
					{
						double num5 = list_1[j + 1].X - list_1[j].X;
						if (!(num5 >= 1E-09))
						{
							return list_1[j].M3;
						}
						double num6 = (num4 - list_1[j].X) / num5;
						return list_1[j].M3 + num6 * (list_1[j + 1].M3 - list_1[j].M3);
					}
				}
				return list_1[list_1.Count - 1].M3;
			}
			return list_1[list_1.Count - 1].M3;
		}
	}

	private static List<(double, double, bool)> utPcJI9h2H1(List<HtStationForce> list_1, double double_13, double double_14, double double_15)
	{
		List<(double, double, bool)> list = new List<(double, double, bool)>();
		if (list_1 == null || list_1.Count == 0 || double_13 <= 0.0 || !(double_15 > double_14))
		{
			return list;
		}
		list.Add((double_14, TivcDPVJJ7x(double_14), true));
		foreach (HtStationForce item in list_1)
		{
			if (item.X > double_14 + 0.0001 && item.X < double_15 - 0.0001 && item.IsMeshNode)
			{
				list.Add((item.X, item.M3, true));
			}
		}
		list.Add((double_15, TivcDPVJJ7x(double_15), true));
		return list;
		double TivcDPVJJ7x(double num)
		{
			if (num > list_1[0].X)
			{
				if (num < list_1[list_1.Count - 1].X)
				{
					int num2 = 0;
					while (true)
					{
						if (num2 >= list_1.Count - 1)
						{
							return list_1[list_1.Count - 1].M3;
						}
						if (!(num < list_1[num2].X) && num <= list_1[num2 + 1].X)
						{
							break;
						}
						num2++;
					}
					double num3 = list_1[num2 + 1].X - list_1[num2].X;
					if (num3 < 1E-09)
					{
						return list_1[num2].M3;
					}
					double num4 = (num - list_1[num2].X) / num3;
					return list_1[num2].M3 + num4 * (list_1[num2 + 1].M3 - list_1[num2].M3);
				}
				return list_1[list_1.Count - 1].M3;
			}
			return list_1[0].M3;
		}
	}

	private static List<(double, double, bool)> A5pcJypUFv2(List<HtStationForce> list_1, double double_13, double double_14, double double_15)
	{
		List<(double, double, bool)> list = new List<(double, double, bool)>();
		if (list_1 == null || list_1.Count == 0 || double_13 <= 0.0 || !(double_15 > double_14))
		{
			return list;
		}
		list.Add((double_14, yyvcDR9e8Ym(double_14), true));
		foreach (HtStationForce item in list_1)
		{
			if (item.X > double_14 + 0.0001 && item.X < double_15 - 0.0001)
			{
				list.Add((item.X, item.T, item.IsMeshNode));
			}
		}
		list.Add((double_15, yyvcDR9e8Ym(double_15), true));
		return list;
		double yyvcDR9e8Ym(double num)
		{
			if (!(num > list_1[0].X))
			{
				return list_1[0].T;
			}
			if (!(num < list_1[list_1.Count - 1].X))
			{
				return list_1[list_1.Count - 1].T;
			}
			int num2 = 0;
			while (true)
			{
				if (num2 >= list_1.Count - 1)
				{
					return list_1[list_1.Count - 1].T;
				}
				if (!(num < list_1[num2].X) && num <= list_1[num2 + 1].X)
				{
					break;
				}
				num2++;
			}
			double num3 = list_1[num2 + 1].X - list_1[num2].X;
			if (num3 >= 1E-09)
			{
				double num4 = (num - list_1[num2].X) / num3;
				return list_1[num2].T + num4 * (list_1[num2 + 1].T - list_1[num2].T);
			}
			return list_1[num2].T;
		}
	}

	private void l33cJS9IdWg(DrawingContext drawingContext_0, HtBeam htBeam_0, double double_13, bool bool_5, bool bool_6)
	{
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b40: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		if (htBeam_0.N1 == null || htBeam_0.N2 == null || htBeam_0.IsNullSection || htBeam_0.Stations.Count == 0)
		{
			return;
		}
		Brush brush = new SolidColorBrush(Color.FromArgb(85, 250, 204, 21));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(90, 239, 68, 68));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.3);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.3);
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
		((Freezable)pen3).Freeze();
		Brush brush3 = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		double clipStart = htBeam_0.ClipStart;
		double clipEnd = htBeam_0.ClipEnd;
		clipStart = Math.Min(clipStart, htBeam_0.L * 0.35);
		clipEnd = Math.Min(clipEnd, htBeam_0.L * 0.35);
		List<(double, double)> list = sBncJfZRubL(htBeam_0.Stations, htBeam_0.L, clipStart, htBeam_0.L - clipEnd, 40);
		if (list.Count < 2)
		{
			return;
		}
		int count = list.Count;
		for (int i = 0; i < count - 1; i++)
		{
			(double, double) tuple = list[i];
			(double, double) tuple2 = list[i + 1];
			double num = tuple.Item1 / htBeam_0.L;
			double num2 = tuple2.Item1 / htBeam_0.L;
			double num3 = htBeam_0.N1.X + num * (htBeam_0.N2.X - htBeam_0.N1.X);
			double num4 = htBeam_0.N1.Y + num * (htBeam_0.N2.Y - htBeam_0.N1.Y);
			double num5 = htBeam_0.N1.Z + num * (htBeam_0.N2.Z - htBeam_0.N1.Z);
			double num6 = htBeam_0.N1.X + num2 * (htBeam_0.N2.X - htBeam_0.N1.X);
			double num7 = htBeam_0.N1.Y + num2 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
			double num8 = htBeam_0.N1.Z + num2 * (htBeam_0.N2.Z - htBeam_0.N1.Z);
			Point startPoint = OhUcJRjj6EY(num3, num4, num5);
			Point point = OhUcJRjj6EY(num6, num7, num8);
			Point val = OhUcJRjj6EY(num3, num4, num5 - tuple.Item2 * double_13);
			Point val2 = OhUcJRjj6EY(num6, num7, num8 - tuple2.Item2 * double_13);
			double item = tuple.Item2;
			double item2 = tuple2.Item2;
			if ((!(item < 0.0) && item2 >= 0.0) || (!(item > 0.0) && item2 <= 0.0))
			{
				Brush brush5 = ((item + item2 < 0.0) ? brush2 : brush);
				Pen pen4 = ((item + item2 < 0.0) ? pen2 : pen);
				if (bool_5)
				{
					StreamGeometry streamGeometry = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext.LineTo(val, isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(val2, isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry).Freeze();
					drawingContext_0.DrawGeometry(brush5, null, streamGeometry);
				}
				drawingContext_0.DrawLine(pen4, val, val2);
				continue;
			}
			double num9 = item2 - item;
			double val3 = ((Math.Abs(num9) <= 1E-09) ? 0.5 : ((0.0 - item) / num9));
			val3 = Math.Max(0.0, Math.Min(1.0, val3));
			double double_14 = num3 + val3 * (num6 - num3);
			double double_15 = num4 + val3 * (num7 - num4);
			double double_16 = num5 + val3 * (num8 - num5);
			Point val4 = OhUcJRjj6EY(double_14, double_15, double_16);
			if (bool_5)
			{
				StreamGeometry streamGeometry2 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
				{
					streamGeometryContext2.BeginFigure(startPoint, isFilled: true, isClosed: true);
					streamGeometryContext2.LineTo(val, isStroked: true, isSmoothJoin: false);
					streamGeometryContext2.LineTo(val4, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry2).Freeze();
				drawingContext_0.DrawGeometry((item < 0.0) ? brush2 : brush, null, streamGeometry2);
			}
			drawingContext_0.DrawLine((item < 0.0) ? pen2 : pen, val, val4);
			if (bool_5)
			{
				StreamGeometry streamGeometry3 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
				{
					streamGeometryContext3.BeginFigure(val4, isFilled: true, isClosed: true);
					streamGeometryContext3.LineTo(val2, isStroked: true, isSmoothJoin: false);
					streamGeometryContext3.LineTo(point, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry3).Freeze();
				drawingContext_0.DrawGeometry((item2 < 0.0) ? brush2 : brush, null, streamGeometry3);
			}
			drawingContext_0.DrawLine((item2 < 0.0) ? pen2 : pen, val4, val2);
		}
		List<(double, double, bool)> list2 = utPcJI9h2H1(htBeam_0.Stations, htBeam_0.L, clipStart, htBeam_0.L - clipEnd);
		if (list2 != null && list2.Count > 0)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				(double, double, bool) tuple3 = list2[j];
				double num10 = tuple3.Item1 / htBeam_0.L;
				double double_17 = htBeam_0.N1.X + num10 * (htBeam_0.N2.X - htBeam_0.N1.X);
				double double_18 = htBeam_0.N1.Y + num10 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
				double num11 = htBeam_0.N1.Z + num10 * (htBeam_0.N2.Z - htBeam_0.N1.Z);
				Point point2 = OhUcJRjj6EY(double_17, double_18, num11);
				Point point3 = OhUcJRjj6EY(double_17, double_18, num11 - tuple3.Item2 * double_13);
				if (j != 0 && j != list2.Count - 1)
				{
					if (tuple3.Item3)
					{
						drawingContext_0.DrawLine(pen3, point2, point3);
					}
				}
				else
				{
					Pen pen5 = ((tuple3.Item2 < 0.0) ? pen2 : pen);
					drawingContext_0.DrawLine(pen5, point2, point3);
				}
			}
		}
		if (!bool_6)
		{
			return;
		}
		HTAnalysisViewModel? viewModel = ViewModel;
		double num12 = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
		if (Math.Abs(htBeam_0.Mleft) >= num12)
		{
			double num13 = clipStart / htBeam_0.L;
			double double_19 = htBeam_0.N1.X + num13 * (htBeam_0.N2.X - htBeam_0.N1.X);
			double double_20 = htBeam_0.N1.Y + num13 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
			double double_21 = htBeam_0.N1.Z + num13 * (htBeam_0.N2.Z - htBeam_0.N1.Z) - htBeam_0.Mleft * double_13;
			Point val5 = OhUcJRjj6EY(double_19, double_20, double_21);
			Brush foreground = ((!(htBeam_0.Mleft < 0.0)) ? brush3 : brush4);
			FormattedText formattedText = new FormattedText($"{htBeam_0.Mleft:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground, 1.0);
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val5.X - formattedText.Width / 2.0 - 2.0, val5.Y - formattedText.Height - 1.0, formattedText.Width + 4.0, formattedText.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(180, 10, 15, 24)), pen: null, radiusX: 2.0, radiusY: 2.0);
			drawingContext_0.DrawText(formattedText, new Point(val5.X - formattedText.Width / 2.0, val5.Y - formattedText.Height));
		}
		if (Math.Abs(htBeam_0.Mmid) >= num12)
		{
			double num14 = htBeam_0.Stations.OrderByDescending((HtStationForce s) => s.M3).First().X / htBeam_0.L;
			double double_22 = htBeam_0.N1.Z + num14 * (htBeam_0.N2.Z - htBeam_0.N1.Z) - htBeam_0.Mmid * double_13;
			double double_23 = htBeam_0.N1.X + num14 * (htBeam_0.N2.X - htBeam_0.N1.X);
			double double_24 = htBeam_0.N1.Y + num14 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
			Point val6 = OhUcJRjj6EY(double_23, double_24, double_22);
			FormattedText formattedText2 = new FormattedText((!(htBeam_0.Mmid > 0.0)) ? $"{htBeam_0.Mmid:F1}" : $"+{htBeam_0.Mmid:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, brush3, 1.0);
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val6.X - formattedText2.Width / 2.0 - 2.0, val6.Y + 1.0, formattedText2.Width + 4.0, formattedText2.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(180, 10, 15, 24)), pen: null, radiusX: 2.0, radiusY: 2.0);
			drawingContext_0.DrawText(formattedText2, new Point(val6.X - formattedText2.Width / 2.0, val6.Y + 2.0));
		}
		if (Math.Abs(htBeam_0.Mright) >= num12)
		{
			double num15 = (htBeam_0.L - clipEnd) / htBeam_0.L;
			double double_25 = htBeam_0.N1.X + num15 * (htBeam_0.N2.X - htBeam_0.N1.X);
			double double_26 = htBeam_0.N1.Y + num15 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
			double double_27 = htBeam_0.N1.Z + num15 * (htBeam_0.N2.Z - htBeam_0.N1.Z) - htBeam_0.Mright * double_13;
			Point val7 = OhUcJRjj6EY(double_25, double_26, double_27);
			Brush foreground2 = ((htBeam_0.Mright < 0.0) ? brush4 : brush3);
			FormattedText formattedText3 = new FormattedText($"{htBeam_0.Mright:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground2, 1.0);
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val7.X - formattedText3.Width / 2.0 - 2.0, val7.Y - formattedText3.Height - 1.0, formattedText3.Width + 4.0, formattedText3.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(180, 10, 15, 24)), pen: null, radiusX: 2.0, radiusY: 2.0);
			drawingContext_0.DrawText(formattedText3, new Point(val7.X - formattedText3.Width / 2.0, val7.Y - formattedText3.Height));
		}
	}

	private static List<(double, double, bool)> CZXcJWVJOxV(List<HtStationForce> list_1, double double_13, double double_14, double double_15)
	{
		List<(double, double, bool)> list = new List<(double, double, bool)>();
		if (list_1 == null || list_1.Count == 0 || double_13 <= 0.0 || !(double_15 > double_14))
		{
			return list;
		}
		list.Add((double_14, EqicDJvdumP(double_14), true));
		foreach (HtStationForce item in list_1)
		{
			if (item.X > double_14 + 0.0001 && item.X < double_15 - 0.0001)
			{
				list.Add((item.X, item.V2, item.IsMeshNode));
			}
		}
		list.Add((double_15, EqicDJvdumP(double_15), true));
		return list;
		double EqicDJvdumP(double num)
		{
			if (!(num > list_1[0].X))
			{
				return list_1[0].V2;
			}
			if (!(num < list_1[list_1.Count - 1].X))
			{
				return list_1[list_1.Count - 1].V2;
			}
			for (int i = 0; i < list_1.Count - 1; i++)
			{
				if (!(num < list_1[i].X) && num <= list_1[i + 1].X)
				{
					double num2 = list_1[i + 1].X - list_1[i].X;
					if (num2 >= 1E-09)
					{
						double num3 = (num - list_1[i].X) / num2;
						return list_1[i].V2 + num3 * (list_1[i + 1].V2 - list_1[i].V2);
					}
					return list_1[i].V2;
				}
			}
			return list_1[list_1.Count - 1].V2;
		}
	}

	private void BmgcJ8PgYSr(DrawingContext drawingContext_0, HtBeam htBeam_0, double double_13, bool bool_5, bool bool_6)
	{
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_0870: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		if (htBeam_0.N1 == null || htBeam_0.N2 == null || htBeam_0.IsNullSection || htBeam_0.Stations.Count == 0)
		{
			return;
		}
		Brush brush = new SolidColorBrush(Color.FromArgb(85, 250, 204, 21));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(90, 239, 68, 68));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.3);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.3);
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(60, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
		((Freezable)pen3).Freeze();
		Brush brush3 = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		double clipStart = htBeam_0.ClipStart;
		double clipEnd = htBeam_0.ClipEnd;
		clipStart = Math.Min(clipStart, htBeam_0.L * 0.35);
		clipEnd = Math.Min(clipEnd, htBeam_0.L * 0.35);
		List<(double, double, bool)> list = CZXcJWVJOxV(htBeam_0.Stations, htBeam_0.L, clipStart, htBeam_0.L - clipEnd);
		if (list.Count < 2)
		{
			return;
		}
		int count = list.Count;
		for (int i = 0; i < count - 1; i++)
		{
			(double, double, bool) tuple = list[i];
			(double, double, bool) tuple2 = list[i + 1];
			double num = tuple.Item1 / htBeam_0.L;
			double num2 = tuple2.Item1 / htBeam_0.L;
			double num3 = htBeam_0.N1.X + num * (htBeam_0.N2.X - htBeam_0.N1.X);
			double num4 = htBeam_0.N1.Y + num * (htBeam_0.N2.Y - htBeam_0.N1.Y);
			double num5 = htBeam_0.N1.Z + num * (htBeam_0.N2.Z - htBeam_0.N1.Z);
			double num6 = htBeam_0.N1.X + num2 * (htBeam_0.N2.X - htBeam_0.N1.X);
			double num7 = htBeam_0.N1.Y + num2 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
			double num8 = htBeam_0.N1.Z + num2 * (htBeam_0.N2.Z - htBeam_0.N1.Z);
			Point val = OhUcJRjj6EY(num3, num4, num5);
			Point val2 = OhUcJRjj6EY(num6, num7, num8);
			Point val3 = OhUcJRjj6EY(num3, num4, num5 - tuple.Item2 * double_13);
			Point val4 = OhUcJRjj6EY(num6, num7, num8 - tuple2.Item2 * double_13);
			if (tuple2.Item1 - tuple.Item1 >= 0.0001)
			{
				if (i != 0)
				{
					if (tuple.Item3)
					{
						drawingContext_0.DrawLine(pen3, val, val3);
					}
				}
				else
				{
					drawingContext_0.DrawLine((tuple.Item2 < 0.0) ? pen2 : pen, val, val3);
				}
				if (i == count - 2)
				{
					drawingContext_0.DrawLine((tuple2.Item2 < 0.0) ? pen2 : pen, val2, val4);
				}
				double item = tuple.Item2;
				double item2 = tuple2.Item2;
				if ((!(item >= 0.0) || item2 < 0.0) && (item > 0.0 || !(item2 <= 0.0)))
				{
					double num9 = item2 - item;
					double val5 = ((Math.Abs(num9) <= 1E-09) ? 0.5 : ((0.0 - item) / num9));
					val5 = Math.Max(0.0, Math.Min(1.0, val5));
					double double_14 = num3 + val5 * (num6 - num3);
					double double_15 = num4 + val5 * (num7 - num4);
					double double_16 = num5 + val5 * (num8 - num5);
					Point val6 = OhUcJRjj6EY(double_14, double_15, double_16);
					if (bool_5)
					{
						StreamGeometry streamGeometry = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
						{
							streamGeometryContext.BeginFigure(val, isFilled: true, isClosed: true);
							streamGeometryContext.LineTo(val3, isStroked: true, isSmoothJoin: false);
							streamGeometryContext.LineTo(val6, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry).Freeze();
						drawingContext_0.DrawGeometry((item < 0.0) ? brush2 : brush, null, streamGeometry);
					}
					drawingContext_0.DrawLine((item < 0.0) ? pen2 : pen, val3, val6);
					if (bool_5)
					{
						StreamGeometry streamGeometry2 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
						{
							streamGeometryContext2.BeginFigure(val6, isFilled: true, isClosed: true);
							streamGeometryContext2.LineTo(val4, isStroked: true, isSmoothJoin: false);
							streamGeometryContext2.LineTo(val2, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry2).Freeze();
						drawingContext_0.DrawGeometry((item2 < 0.0) ? brush2 : brush, null, streamGeometry2);
					}
					drawingContext_0.DrawLine((item2 < 0.0) ? pen2 : pen, val6, val4);
					continue;
				}
				Brush brush5 = ((item + item2 < 0.0) ? brush2 : brush);
				Pen pen4 = ((item + item2 < 0.0) ? pen2 : pen);
				if (bool_5)
				{
					StreamGeometry streamGeometry3 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
					{
						streamGeometryContext3.BeginFigure(val, isFilled: true, isClosed: true);
						streamGeometryContext3.LineTo(val3, isStroked: true, isSmoothJoin: false);
						streamGeometryContext3.LineTo(val4, isStroked: true, isSmoothJoin: false);
						streamGeometryContext3.LineTo(val2, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry3).Freeze();
					drawingContext_0.DrawGeometry(brush5, null, streamGeometry3);
				}
				drawingContext_0.DrawLine(pen4, val3, val4);
			}
			else
			{
				Pen pen5;
				if (Math.Abs(tuple.Item2) <= Math.Abs(tuple2.Item2))
				{
					pen5 = ((!(tuple2.Item2 < 0.0)) ? pen : pen2);
				}
				else
				{
					pen5 = ((tuple.Item2 < 0.0) ? pen2 : pen);
				}
				drawingContext_0.DrawLine(pen5, val3, val4);
				drawingContext_0.DrawLine(pen3, val, val3);
			}
		}
		if (bool_6)
		{
			HTAnalysisViewModel? viewModel = ViewModel;
			double num10 = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
			if (Math.Abs(htBeam_0.Vleft) >= num10)
			{
				double num11 = clipStart / htBeam_0.L;
				double double_17 = htBeam_0.N1.X + num11 * (htBeam_0.N2.X - htBeam_0.N1.X);
				double double_18 = htBeam_0.N1.Y + num11 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
				double double_19 = htBeam_0.N1.Z + num11 * (htBeam_0.N2.Z - htBeam_0.N1.Z) - htBeam_0.Vleft * double_13;
				Point val7 = OhUcJRjj6EY(double_17, double_18, double_19);
				Brush foreground = ((htBeam_0.Vleft < 0.0) ? brush4 : brush3);
				FormattedText formattedText = new FormattedText($"{htBeam_0.Vleft:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground, 1.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val7.X - formattedText.Width / 2.0 - 2.0, val7.Y - formattedText.Height - 1.0, formattedText.Width + 4.0, formattedText.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(180, 10, 15, 24)), pen: null, radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText, new Point(val7.X - formattedText.Width / 2.0, val7.Y - formattedText.Height));
			}
			if (!(Math.Abs(htBeam_0.Vright) < num10))
			{
				double num12 = (htBeam_0.L - clipEnd) / htBeam_0.L;
				double double_20 = htBeam_0.N1.X + num12 * (htBeam_0.N2.X - htBeam_0.N1.X);
				double double_21 = htBeam_0.N1.Y + num12 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
				double double_22 = htBeam_0.N1.Z + num12 * (htBeam_0.N2.Z - htBeam_0.N1.Z) - htBeam_0.Vright * double_13;
				Point val8 = OhUcJRjj6EY(double_20, double_21, double_22);
				Brush foreground2 = ((!(htBeam_0.Vright < 0.0)) ? brush3 : brush4);
				FormattedText formattedText2 = new FormattedText($"{htBeam_0.Vright:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground2, 1.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val8.X - formattedText2.Width / 2.0 - 2.0, val8.Y - formattedText2.Height - 1.0, formattedText2.Width + 4.0, formattedText2.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(180, 10, 15, 24)), pen: null, radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText2, new Point(val8.X - formattedText2.Width / 2.0, val8.Y - formattedText2.Height));
			}
		}
	}

	private void T4ncJ55njlh(DrawingContext drawingContext_0, HtColumn htColumn_0, double double_13, bool bool_5, bool bool_6, string string_1)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		if (htColumn_0.NBot == null || htColumn_0.NTop == null)
		{
			return;
		}
		Brush brush = new SolidColorBrush(Color.FromArgb(85, 250, 204, 21));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(90, 239, 68, 68));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.3);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.3);
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.7);
		((Freezable)pen3).Freeze();
		Brush brush3 = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		bool flag;
		double num = ((flag = string_1 == "colM3") ? htColumn_0.M3_top : htColumn_0.M2_top);
		double num2 = (flag ? htColumn_0.M3_bot : htColumn_0.M2_bot);
		if (!(Math.Abs(num) >= 0.05) && Math.Abs(num2) < 0.05)
		{
			return;
		}
		Point val = OhUcJRjj6EY(htColumn_0.NBot.X, htColumn_0.NBot.Y, htColumn_0.NBot.Z);
		double num3 = Math.Max(htColumn_0.NBot.Z, htColumn_0.NTop.Z - htColumn_0.TopBeamH);
		Point val2 = OhUcJRjj6EY(htColumn_0.NTop.X, htColumn_0.NTop.Y, num3);
		double num4 = (flag ? (num2 * double_13) : 0.0);
		double num5 = (flag ? 0.0 : (num2 * double_13));
		Point val3 = OhUcJRjj6EY(htColumn_0.NBot.X + num4, htColumn_0.NBot.Y + num5, htColumn_0.NBot.Z);
		double num6 = ((!flag) ? 0.0 : (num * double_13));
		double num7 = ((!flag) ? (num * double_13) : 0.0);
		Point val4 = OhUcJRjj6EY(htColumn_0.NTop.X + num6, htColumn_0.NTop.Y + num7, num3);
		drawingContext_0.DrawLine(pen3, val, val3);
		drawingContext_0.DrawLine(pen3, val2, val4);
		if ((num2 < 0.0 || !(num >= 0.0)) && (num2 > 0.0 || !(num <= 0.0)))
		{
			double num8 = num - num2;
			double val5 = ((Math.Abs(num8) <= 1E-09) ? 0.5 : ((0.0 - num2) / num8));
			val5 = Math.Max(0.0, Math.Min(1.0, val5));
			double double_14 = htColumn_0.NBot.Z + val5 * (num3 - htColumn_0.NBot.Z);
			Point val6 = OhUcJRjj6EY(htColumn_0.NBot.X, htColumn_0.NBot.Y, double_14);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(val, bool_5, isClosed: true);
				streamGeometryContext.LineTo(val3, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(val6, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			if (bool_5)
			{
				drawingContext_0.DrawGeometry((num2 < 0.0) ? brush2 : brush, null, streamGeometry);
			}
			drawingContext_0.DrawGeometry(null, (num2 < 0.0) ? pen2 : pen, streamGeometry);
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(val6, bool_5, isClosed: true);
				streamGeometryContext2.LineTo(val4, isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(val2, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry2).Freeze();
			if (bool_5)
			{
				drawingContext_0.DrawGeometry((num < 0.0) ? brush2 : brush, null, streamGeometry2);
			}
			drawingContext_0.DrawGeometry(null, (num < 0.0) ? pen2 : pen, streamGeometry2);
		}
		else
		{
			Brush brush5 = ((num2 + num < 0.0) ? brush2 : brush);
			Pen pen4 = ((num2 + num < 0.0) ? pen2 : pen);
			StreamGeometry streamGeometry3 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
			{
				streamGeometryContext3.BeginFigure(val, bool_5, isClosed: true);
				streamGeometryContext3.LineTo(val3, isStroked: true, isSmoothJoin: false);
				streamGeometryContext3.LineTo(val4, isStroked: true, isSmoothJoin: false);
				streamGeometryContext3.LineTo(val2, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry3).Freeze();
			if (bool_5)
			{
				drawingContext_0.DrawGeometry(brush5, null, streamGeometry3);
			}
			drawingContext_0.DrawGeometry(null, pen4, streamGeometry3);
		}
		if (bool_6)
		{
			if (!(Math.Abs(num2) < 0.1))
			{
				Brush foreground = ((!(num2 < 0.0)) ? brush3 : brush4);
				FormattedText formattedText = new FormattedText($"{num2:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground, 1.0);
				drawingContext_0.DrawText(formattedText, new Point(val3.X + 4.0, val3.Y - 5.0));
			}
			if (!(Math.Abs(num) < 0.1))
			{
				Brush foreground2 = ((num < 0.0) ? brush4 : brush3);
				FormattedText formattedText2 = new FormattedText($"{num:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground2, 1.0);
				drawingContext_0.DrawText(formattedText2, new Point(val4.X + 4.0, val4.Y - 5.0));
			}
		}
	}

	private void cFgcJu9vFtT(DrawingContext drawingContext_0, HtBeam htBeam_0, double double_13, bool bool_5, bool bool_6)
	{
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		if (htBeam_0.N1 == null || htBeam_0.N2 == null || htBeam_0.IsNullSection || htBeam_0.Stations.Count < 2)
		{
			return;
		}
		Brush brush = new SolidColorBrush(Color.FromArgb(85, 250, 204, 21));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(90, 239, 68, 68));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.3);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.3);
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
		((Freezable)pen3).Freeze();
		Brush brush3 = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		double clipStart = htBeam_0.ClipStart;
		double clipEnd = htBeam_0.ClipEnd;
		clipStart = Math.Min(clipStart, htBeam_0.L * 0.35);
		clipEnd = Math.Min(clipEnd, htBeam_0.L * 0.35);
		List<(double, double, bool)> list = A5pcJypUFv2(htBeam_0.Stations, htBeam_0.L, clipStart, htBeam_0.L - clipEnd);
		if (list.Count < 2)
		{
			return;
		}
		int count = list.Count;
		for (int i = 0; i < count - 1; i++)
		{
			(double, double, bool) tuple = list[i];
			(double, double, bool) tuple2 = list[i + 1];
			double num = tuple.Item1 / htBeam_0.L;
			double num2 = tuple2.Item1 / htBeam_0.L;
			double double_14 = htBeam_0.N1.X + num * (htBeam_0.N2.X - htBeam_0.N1.X);
			double double_15 = htBeam_0.N1.Y + num * (htBeam_0.N2.Y - htBeam_0.N1.Y);
			double num3 = htBeam_0.N1.Z + num * (htBeam_0.N2.Z - htBeam_0.N1.Z);
			double double_16 = htBeam_0.N1.X + num2 * (htBeam_0.N2.X - htBeam_0.N1.X);
			double double_17 = htBeam_0.N1.Y + num2 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
			double num4 = htBeam_0.N1.Z + num2 * (htBeam_0.N2.Z - htBeam_0.N1.Z);
			Point val = OhUcJRjj6EY(double_14, double_15, num3);
			Point val2 = OhUcJRjj6EY(double_16, double_17, num4);
			Point val3 = OhUcJRjj6EY(double_14, double_15, num3 - tuple.Item2 * double_13);
			Point val4 = OhUcJRjj6EY(double_16, double_17, num4 - tuple2.Item2 * double_13);
			if (i == 0)
			{
				drawingContext_0.DrawLine((tuple.Item2 < 0.0) ? pen2 : pen, val, val3);
			}
			else if (tuple.Item3)
			{
				drawingContext_0.DrawLine(pen3, val, val3);
			}
			if (i == count - 2)
			{
				drawingContext_0.DrawLine((tuple2.Item2 < 0.0) ? pen2 : pen, val2, val4);
			}
			Brush brush5 = ((tuple.Item2 < 0.0) ? brush2 : brush);
			Pen pen4 = ((tuple.Item2 < 0.0) ? pen2 : pen);
			if (bool_5)
			{
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(val, isFilled: true, isClosed: true);
					streamGeometryContext.LineTo(val3, isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(val4, isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(val2, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry).Freeze();
				drawingContext_0.DrawGeometry(brush5, null, streamGeometry);
			}
			drawingContext_0.DrawLine(pen4, val3, val4);
		}
		if (bool_6)
		{
			HTAnalysisViewModel? viewModel = ViewModel;
			double num5 = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
			double item = list[0].Item2;
			double item2 = list[count - 1].Item2;
			if (Math.Abs(item) >= num5)
			{
				double num6 = clipStart / htBeam_0.L;
				double double_18 = htBeam_0.N1.X + num6 * (htBeam_0.N2.X - htBeam_0.N1.X);
				double double_19 = htBeam_0.N1.Y + num6 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
				double double_20 = htBeam_0.N1.Z + num6 * (htBeam_0.N2.Z - htBeam_0.N1.Z) - item * double_13;
				Point val5 = OhUcJRjj6EY(double_18, double_19, double_20);
				Brush foreground = ((item < 0.0) ? brush4 : brush3);
				FormattedText formattedText = new FormattedText($"{item:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground, 1.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val5.X - formattedText.Width / 2.0 - 2.0, val5.Y - formattedText.Height - 1.0, formattedText.Width + 4.0, formattedText.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(180, 10, 15, 24)), pen: null, radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText, new Point(val5.X - formattedText.Width / 2.0, val5.Y - formattedText.Height));
			}
			if (Math.Abs(item2) >= num5)
			{
				double num7 = (htBeam_0.L - clipEnd) / htBeam_0.L;
				double double_21 = htBeam_0.N1.X + num7 * (htBeam_0.N2.X - htBeam_0.N1.X);
				double double_22 = htBeam_0.N1.Y + num7 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
				double double_23 = htBeam_0.N1.Z + num7 * (htBeam_0.N2.Z - htBeam_0.N1.Z) - item2 * double_13;
				Point val6 = OhUcJRjj6EY(double_21, double_22, double_23);
				Brush foreground2 = ((item2 < 0.0) ? brush4 : brush3);
				FormattedText formattedText2 = new FormattedText($"{item2:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground2, 1.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val6.X - formattedText2.Width / 2.0 - 2.0, val6.Y - formattedText2.Height - 1.0, formattedText2.Width + 4.0, formattedText2.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(180, 10, 15, 24)), pen: null, radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText2, new Point(val6.X - formattedText2.Width / 2.0, val6.Y - formattedText2.Height));
			}
		}
	}

	private void ub2cJ1qFI7U(DrawingContext drawingContext_0, HtColumn htColumn_0, double double_13, bool bool_5, bool bool_6)
	{
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		if (htColumn_0.NBot == null || htColumn_0.NTop == null)
		{
			return;
		}
		double num = ((Math.Abs(htColumn_0.N_bot) <= 1E-06) ? htColumn_0.N : htColumn_0.N_bot);
		double num2 = ((Math.Abs(htColumn_0.N_top) <= 1E-06) ? htColumn_0.N : htColumn_0.N_top);
		double num3 = ((Math.Abs(num) < Math.Abs(num2)) ? num2 : num);
		if (Math.Abs(num3) < 0.01)
		{
			return;
		}
		Brush brush = ((num3 >= 0.0) ? new SolidColorBrush(Color.FromArgb(95, 250, 204, 21)) : new SolidColorBrush(Color.FromArgb(95, 239, 68, 68)));
		Pen pen = ((num3 >= 0.0) ? new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.4) : new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.4));
		Point val = OhUcJRjj6EY(htColumn_0.NBot.X, htColumn_0.NBot.Y, htColumn_0.NBot.Z);
		double double_14 = Math.Max(htColumn_0.NBot.Z + 0.1, htColumn_0.NTop.Z - htColumn_0.TopBeamH);
		Point val2 = OhUcJRjj6EY(htColumn_0.NTop.X, htColumn_0.NTop.Y, double_14);
		double num4 = val2.X - val.X;
		double num5 = val2.Y - val.Y;
		double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
		if (!(num6 > 0.001))
		{
			return;
		}
		double num7 = (0.0 - num5) / num6;
		double num8 = num4 / num6;
		double num9 = Math.Max(0.08, Math.Abs(num) * double_13);
		double num10 = Math.Max(0.08, Math.Abs(num2) * double_13);
		Point val3 = OhUcJRjj6EY(htColumn_0.NBot.X + num9, htColumn_0.NBot.Y, htColumn_0.NBot.Z);
		double val4 = Math.Sqrt((val3.X - val.X) * (val3.X - val.X) + (val3.Y - val.Y) * (val3.Y - val.Y)) / Math.Max(0.08, num9);
		double num11 = Math.Max(26.0, val4);
		double num12 = ((!(num3 >= 0.0)) ? 1.0 : (-1.0));
		Point val5 = new Point(val.X + num7 * num9 * num11 * num12, val.Y + num8 * num9 * num11 * num12);
		Point val6 = new Point(val2.X + num7 * num10 * num11 * num12, val2.Y + num8 * num10 * num11 * num12);
		if (bool_5)
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(val, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(val5, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(val6, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(val2, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(brush, null, streamGeometry);
		}
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(75, 248, 113, 113)), 0.8);
		((Freezable)pen2).Freeze();
		for (int i = 1; i <= 3; i++)
		{
			double num13 = (double)i / 4.0;
			Point point = new Point(val.X + (val2.X - val.X) * num13, val.Y + (val2.Y - val.Y) * num13);
			Point point2 = new Point(val5.X + (val6.X - val5.X) * num13, val5.Y + (val6.Y - val5.Y) * num13);
			drawingContext_0.DrawLine(pen2, point, point2);
		}
		drawingContext_0.DrawLine(pen, val5, val6);
		drawingContext_0.DrawLine(pen, val, val5);
		drawingContext_0.DrawLine(pen, val2, val6);
		if (bool_6)
		{
			HTAnalysisViewModel? viewModel = ViewModel;
			double num14 = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
			if (!(Math.Abs(num3) < num14))
			{
				Point val7 = new Point((val5.X + val6.X) / 2.0, (val5.Y + val6.Y) / 2.0);
				string textToFormat = ((!(num3 < 0.0)) ? $"+{num3:F0} kN" : $"{num3:F0} kN");
				Brush brush2 = ((num3 >= 0.0) ? new SolidColorBrush(Color.FromRgb(253, 224, 71)) : new SolidColorBrush(Color.FromRgb(248, 113, 113)));
				FormattedText formattedText = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.0, brush2, 1.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val7.X - formattedText.Width / 2.0 - 3.0, val7.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 6.0, formattedText.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(200, 15, 23, 42)), pen: new Pen(brush2, 0.8), radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText, new Point(val7.X - formattedText.Width / 2.0, val7.Y - formattedText.Height / 2.0));
			}
		}
	}

	private void U8ocJ7h9brp(DrawingContext drawingContext_0, HtColumn htColumn_0, double double_13, bool bool_5, bool bool_6)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		if (htColumn_0.NBot == null || htColumn_0.NTop == null)
		{
			return;
		}
		double num = ((Math.Abs(htColumn_0.V2) < Math.Abs(htColumn_0.V3)) ? htColumn_0.V3 : htColumn_0.V2);
		if (!(Math.Abs(num) >= 1E-06))
		{
			num = htColumn_0.V;
		}
		if (!(Math.Abs(num) >= 0.02))
		{
			return;
		}
		Brush brush = ((num >= 0.0) ? new SolidColorBrush(Color.FromArgb(95, 250, 204, 21)) : new SolidColorBrush(Color.FromArgb(95, 239, 68, 68)));
		Pen pen = ((num >= 0.0) ? new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.4) : new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.4));
		Point val = OhUcJRjj6EY(htColumn_0.NBot.X, htColumn_0.NBot.Y, htColumn_0.NBot.Z);
		double double_14 = Math.Max(htColumn_0.NBot.Z + 0.1, htColumn_0.NTop.Z - htColumn_0.TopBeamH);
		Point val2 = OhUcJRjj6EY(htColumn_0.NTop.X, htColumn_0.NTop.Y, double_14);
		double num2 = val2.X - val.X;
		double num3 = val2.Y - val.Y;
		double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
		if (!(num4 > 0.001))
		{
			return;
		}
		double num5 = (0.0 - num3) / num4;
		double num6 = num2 / num4;
		double num7 = Math.Max(0.08, Math.Abs(num) * double_13);
		Point val3 = OhUcJRjj6EY(htColumn_0.NBot.X + num7, htColumn_0.NBot.Y, htColumn_0.NBot.Z);
		double val4 = Math.Sqrt((val3.X - val.X) * (val3.X - val.X) + (val3.Y - val.Y) * (val3.Y - val.Y)) / num7;
		double num8 = num7 * Math.Max(26.0, val4);
		Point val5 = new Point(val.X + num5 * num8, val.Y + num6 * num8);
		Point val6 = new Point(val2.X + num5 * num8, val2.Y + num6 * num8);
		if (bool_5)
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(val, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(val5, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(val6, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(val2, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(brush, null, streamGeometry);
		}
		drawingContext_0.DrawLine(pen, val5, val6);
		drawingContext_0.DrawLine(pen, val, val5);
		drawingContext_0.DrawLine(pen, val2, val6);
		if (bool_6)
		{
			HTAnalysisViewModel? viewModel = ViewModel;
			double num9 = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
			if (Math.Abs(num) >= num9)
			{
				Point val7 = new Point((val5.X + val6.X) / 2.0, (val5.Y + val6.Y) / 2.0);
				string textToFormat = $"{num:F1} kN";
				Brush brush2 = ((num >= 0.0) ? new SolidColorBrush(Color.FromRgb(253, 224, 71)) : new SolidColorBrush(Color.FromRgb(248, 113, 113)));
				FormattedText formattedText = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.0, brush2, 1.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val7.X - formattedText.Width / 2.0 - 3.0, val7.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 6.0, formattedText.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(200, 15, 23, 42)), pen: new Pen(brush2, 0.8), radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText, new Point(val7.X - formattedText.Width / 2.0, val7.Y - formattedText.Height / 2.0));
			}
		}
	}

	private void QWKcJObrEjQ(DrawingContext drawingContext_0, HtBeam htBeam_0, double double_13, bool bool_5, bool bool_6)
	{
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		if (htBeam_0.N1 == null || htBeam_0.N2 == null || htBeam_0.IsNullSection)
		{
			return;
		}
		double num = ((Math.Abs(htBeam_0.N) <= 1E-06) ? (htBeam_0.Stations?.OrderByDescending((HtStationForce s) => Math.Abs(s.N)).FirstOrDefault()?.N).GetValueOrDefault() : htBeam_0.N);
		if (!(Math.Abs(num) >= 0.01))
		{
			return;
		}
		Brush brush = ((num >= 0.0) ? new SolidColorBrush(Color.FromArgb(85, 250, 204, 21)) : new SolidColorBrush(Color.FromArgb(85, 239, 68, 68)));
		Pen pen = ((num >= 0.0) ? new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.3) : new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.3));
		double clipStart = htBeam_0.ClipStart;
		double clipEnd = htBeam_0.ClipEnd;
		double num2 = Math.Min(clipStart, htBeam_0.L * 0.35);
		clipEnd = Math.Min(clipEnd, htBeam_0.L * 0.35);
		double num3 = num2 / htBeam_0.L;
		double num4 = (htBeam_0.L - clipEnd) / htBeam_0.L;
		double double_14 = htBeam_0.N1.X + num3 * (htBeam_0.N2.X - htBeam_0.N1.X);
		double double_15 = htBeam_0.N1.Y + num3 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
		double num5 = htBeam_0.N1.Z + num3 * (htBeam_0.N2.Z - htBeam_0.N1.Z);
		double double_16 = htBeam_0.N1.X + num4 * (htBeam_0.N2.X - htBeam_0.N1.X);
		double double_17 = htBeam_0.N1.Y + num4 * (htBeam_0.N2.Y - htBeam_0.N1.Y);
		double double_18 = htBeam_0.N1.Z + num4 * (htBeam_0.N2.Z - htBeam_0.N1.Z);
		Point val = OhUcJRjj6EY(double_14, double_15, num5);
		Point val2 = OhUcJRjj6EY(double_16, double_17, double_18);
		double num6 = val2.X - val.X;
		double num7 = val2.Y - val.Y;
		double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
		if (!(num8 > 0.001))
		{
			return;
		}
		double num9 = (0.0 - num7) / num8;
		double num10 = num6 / num8;
		double num11 = Math.Max(0.06, Math.Abs(num) * double_13);
		Point val3 = OhUcJRjj6EY(double_14, double_15, num5 + num11);
		double val4 = Math.Sqrt((val3.X - val.X) * (val3.X - val.X) + (val3.Y - val.Y) * (val3.Y - val.Y)) / num11;
		double num12 = num11 * Math.Max(22.0, val4);
		Point val5 = new Point(val.X + num9 * num12, val.Y + num10 * num12);
		Point val6 = new Point(val2.X + num9 * num12, val2.Y + num10 * num12);
		if (bool_5)
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(val, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(val5, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(val6, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(val2, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(brush, null, streamGeometry);
		}
		drawingContext_0.DrawLine(pen, val5, val6);
		drawingContext_0.DrawLine(pen, val, val5);
		drawingContext_0.DrawLine(pen, val2, val6);
		if (bool_6)
		{
			HTAnalysisViewModel? viewModel = ViewModel;
			double num13 = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
			if (!(Math.Abs(num) < num13))
			{
				Point val7 = new Point((val5.X + val6.X) / 2.0, (val5.Y + val6.Y) / 2.0);
				string textToFormat = ((!(num >= 0.0)) ? $"{num:F0} kN" : $"+{num:F0} kN");
				Brush brush2 = ((num >= 0.0) ? new SolidColorBrush(Color.FromRgb(253, 224, 71)) : new SolidColorBrush(Color.FromRgb(248, 113, 113)));
				FormattedText formattedText = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, brush2, 1.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val7.X - formattedText.Width / 2.0 - 3.0, val7.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 6.0, formattedText.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(200, 15, 23, 42)), pen: new Pen(brush2, 0.8), radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText, new Point(val7.X - formattedText.Width / 2.0, val7.Y - formattedText.Height / 2.0));
			}
		}
	}

	private void veRcJqGyBZj(Rect rect_0, bool bool_5, bool bool_6)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		HtFemEngine engine = ViewModel.Engine;
		if (!bool_6)
		{
			ViewModel.X2KNpkhD3iF();
		}
		int oiPGKidhFoG = ViewModel.Selected3DStory;
		IEnumerable<HtBeam> enumerable;
		if (oiPGKidhFoG >= 0)
		{
			enumerable = engine.Beams.Where((HtBeam b) => b.Story == oiPGKidhFoG);
		}
		else
		{
			IEnumerable<HtBeam> beams = engine.Beams;
			enumerable = beams;
		}
		IEnumerable<HtBeam> enumerable2 = enumerable;
		IEnumerable<HtColumn> enumerable3;
		if (oiPGKidhFoG >= 0)
		{
			enumerable3 = engine.Columns.Where((HtColumn c) => c.Story == oiPGKidhFoG);
		}
		else
		{
			IEnumerable<HtColumn> columns = engine.Columns;
			enumerable3 = columns;
		}
		IEnumerable<HtColumn> enumerable4 = enumerable3;
		IEnumerable<HtSlab> enumerable5;
		if (oiPGKidhFoG >= 0)
		{
			enumerable5 = engine.Slabs.Where((HtSlab s) => s.Story == oiPGKidhFoG);
		}
		else
		{
			IEnumerable<HtSlab> slabs = engine.Slabs;
			enumerable5 = slabs;
		}
		IEnumerable<HtSlab> enumerable6 = enumerable5;
		IEnumerable<HtNode> enumerable7;
		if (oiPGKidhFoG >= 0)
		{
			enumerable7 = engine.Nodes.Where((HtNode n) => n.Story == oiPGKidhFoG);
		}
		else
		{
			IEnumerable<HtNode> nodes = engine.Nodes;
			enumerable7 = nodes;
		}
		IEnumerable<HtNode> enumerable8 = enumerable7;
		if (ViewModel.SelectFilterColumns && ViewModel.IsShowColumns)
		{
			foreach (HtColumn item in enumerable4)
			{
				if (item.NBot != null && item.NTop != null)
				{
					Point val = OhUcJRjj6EY(item.NBot.X, item.NBot.Y, item.NBot.Z);
					Point val2 = OhUcJRjj6EY(item.NTop.X, item.NTop.Y, item.NTop.Z);
					bool flag = rect_0.Contains(val);
					bool flag2 = rect_0.Contains(val2);
					bool flag3 = (bool_5 ? (flag & flag2) : ((flag | flag2) || N12cJga3dKh(val.X, val.Y, val2.X, val2.Y, rect_0.Left, rect_0.Right, rect_0.Top, rect_0.Bottom)));
					if (flag3 && !ViewModel.SelectedColumns.Contains(item))
					{
						ViewModel.SelectedColumns.Add(item);
						ViewModel.SelectedColumn = item;
					}
				}
			}
		}
		if (ViewModel.SelectFilterBeams && ViewModel.IsShowBeams)
		{
			foreach (HtBeam item2 in enumerable2)
			{
				if (item2.N1 != null && item2.N2 != null)
				{
					Point val3 = OhUcJRjj6EY(item2.N1.X, item2.N1.Y, item2.N1.Z);
					Point val4 = OhUcJRjj6EY(item2.N2.X, item2.N2.Y, item2.N2.Z);
					bool flag4 = rect_0.Contains(val3);
					bool flag5 = rect_0.Contains(val4);
					bool flag6 = (bool_5 ? (flag4 & flag5) : ((flag4 | flag5) || N12cJga3dKh(val3.X, val3.Y, val4.X, val4.Y, rect_0.Left, rect_0.Right, rect_0.Top, rect_0.Bottom)));
					if (flag6 && !ViewModel.SelectedBeams.Contains(item2))
					{
						ViewModel.SelectedBeams.Add(item2);
						ViewModel.SelectedBeam = item2;
					}
				}
			}
		}
		if (ViewModel.SelectFilterSlabs && ViewModel.IsShowSlabs)
		{
			foreach (HtSlab item3 in enumerable6)
			{
				if (item3.Boundary != null && item3.Boundary.Count >= 3)
				{
					List<Point> source = item3.Boundary.Select((HtVec p) =>
					{
						//IL_0018: Unknown result type (might be due to invalid IL or missing references)
						return OhUcJRjj6EY(p.X, p.Y, p.Z);
					}).ToList();
					bool flag7 = ((!bool_5) ? (source.Any((Point p) =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						return rect_0.Contains(p);
					}) || (source.Min((Point p) => p.X) <= rect_0.Right && source.Max((Point p) => p.X) >= rect_0.Left && source.Min((Point p) => p.Y) <= rect_0.Bottom && source.Max((Point p) => p.Y) >= rect_0.Top)) : source.All((Point p) =>
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						return rect_0.Contains(p);
					}));
					if (flag7 && !ViewModel.SelectedSlabs.Contains(item3))
					{
						ViewModel.SelectedSlabs.Add(item3);
						ViewModel.SelectedSlab = item3;
					}
				}
			}
		}
		if (ViewModel.SelectFilterNodes && ViewModel.IsShowNodes)
		{
			foreach (HtNode item4 in enumerable8)
			{
				Point val5 = OhUcJRjj6EY(item4.X, item4.Y, item4.Z);
				if (rect_0.Contains(val5) && !ViewModel.SelectedNodes.Contains(item4))
				{
					ViewModel.SelectedNodes.Add(item4);
				}
			}
		}
		ViewModel.Tn0NpAopxoj();
	}

	private static bool N12cJga3dKh(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20)
	{
		if (i4FcDDThAQm(double_17, double_19, double_18, double_19) || i4FcDDThAQm(double_18, double_19, double_18, double_20) || i4FcDDThAQm(double_18, double_20, double_17, double_20))
		{
			return true;
		}
		return i4FcDDThAQm(double_17, double_20, double_17, double_19);
		bool i4FcDDThAQm(double double_21, double double_22, double double_23, double double_24)
		{
			double double_25;
			double double_26;
			return xpqcJaWSDFn(double_13, double_14, double_15, double_16, double_21, double_22, double_23, double_24, out double_25, out double_26);
		}
	}

	private static bool xpqcJaWSDFn(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, out double double_21, out double double_22)
	{
		double_21 = 0.0;
		double_22 = 0.0;
		double num = (double_13 - double_15) * (double_18 - double_20) - (double_14 - double_16) * (double_17 - double_19);
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = ((double_13 - double_17) * (double_18 - double_20) - (double_14 - double_18) * (double_17 - double_19)) / num;
			double num3 = (0.0 - ((double_13 - double_15) * (double_14 - double_18) - (double_14 - double_16) * (double_13 - double_17))) / num;
			if (num2 < 0.0 || !(num2 <= 1.0) || !(num3 >= 0.0) || !(num3 <= 1.0))
			{
				return false;
			}
			double_21 = double_13 + num2 * (double_15 - double_13);
			double_22 = double_14 + num2 * (double_16 - double_14);
			return true;
		}
		return false;
	}

	private void mQucJKo0CDT(Point point_4)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		HtFemEngine engine = ViewModel.Engine;
		bool flag = Keyboard.IsKeyDown((Key)116) || Keyboard.IsKeyDown((Key)117) || Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119);
		int JMvGKRRo1ah = ViewModel.Selected3DStory;
		IEnumerable<HtBeam> enumerable;
		if (JMvGKRRo1ah >= 0)
		{
			enumerable = engine.Beams.Where((HtBeam b) => b.Story == JMvGKRRo1ah);
		}
		else
		{
			IEnumerable<HtBeam> beams = engine.Beams;
			enumerable = beams;
		}
		IEnumerable<HtBeam> enumerable2 = enumerable;
		IEnumerable<HtColumn> enumerable3;
		if (JMvGKRRo1ah >= 0)
		{
			enumerable3 = engine.Columns.Where((HtColumn c) => c.Story == JMvGKRRo1ah);
		}
		else
		{
			IEnumerable<HtColumn> columns = engine.Columns;
			enumerable3 = columns;
		}
		IEnumerable<HtColumn> enumerable4 = enumerable3;
		IEnumerable<HtSlab> enumerable5;
		if (JMvGKRRo1ah >= 0)
		{
			enumerable5 = engine.Slabs.Where((HtSlab s) => s.Story == JMvGKRRo1ah);
		}
		else
		{
			IEnumerable<HtSlab> slabs = engine.Slabs;
			enumerable5 = slabs;
		}
		IEnumerable<HtSlab> enumerable6 = enumerable5;
		double num = 12.0;
		HtBeam htBeam = null;
		HtColumn htColumn = null;
		if (ViewModel.IsShowBeams)
		{
			foreach (HtBeam item in enumerable2)
			{
				if (item.N1 != null && item.N2 != null)
				{
					Point point_5 = OhUcJRjj6EY(item.N1.X, item.N1.Y, item.N1.Z);
					Point point_6 = OhUcJRjj6EY(item.N2.X, item.N2.Y, item.N2.Z);
					double num2 = x6NcJkFpmtn(point_4, point_5, point_6);
					if (num2 < num)
					{
						num = num2;
						htBeam = item;
						htColumn = null;
					}
				}
			}
		}
		if (ViewModel.IsShowColumns)
		{
			foreach (HtColumn item2 in enumerable4)
			{
				if (item2.NBot != null && item2.NTop != null)
				{
					Point point_7 = OhUcJRjj6EY(item2.NBot.X, item2.NBot.Y, item2.NBot.Z);
					Point point_8 = OhUcJRjj6EY(item2.NTop.X, item2.NTop.Y, item2.NTop.Z);
					double num3 = x6NcJkFpmtn(point_4, point_7, point_8);
					if (num3 < num)
					{
						num = num3;
						htColumn = item2;
						htBeam = null;
					}
				}
			}
		}
		if (htBeam == null)
		{
			if (htColumn == null)
			{
				if (ViewModel.IsShowSlabs)
				{
					foreach (HtSlab VE7GKvCqW36 in enumerable6)
					{
						bool flag2 = false;
						if (VE7GKvCqW36.Boundary.Count < 3)
						{
							double double_ = engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == VE7GKvCqW36.Story)?.Elevation ?? 0.0;
							List<Point> ilist_ = new List<Point>
							{
								OhUcJRjj6EY(VE7GKvCqW36.X1, VE7GKvCqW36.Y1, double_),
								OhUcJRjj6EY(VE7GKvCqW36.X2, VE7GKvCqW36.Y1, double_),
								OhUcJRjj6EY(VE7GKvCqW36.X2, VE7GKvCqW36.Y2, double_),
								OhUcJRjj6EY(VE7GKvCqW36.X1, VE7GKvCqW36.Y2, double_)
							};
							flag2 = iOecJ4B9eBu(point_4.X, point_4.Y, ilist_);
						}
						else
						{
							List<Point> ilist_2 = VE7GKvCqW36.Boundary.Select((HtVec v) =>
							{
								//IL_0018: Unknown result type (might be due to invalid IL or missing references)
								return OhUcJRjj6EY(v.X, v.Y, v.Z);
							}).ToList();
							flag2 = iOecJ4B9eBu(point_4.X, point_4.Y, ilist_2);
						}
						if (!flag2)
						{
							continue;
						}
						if (!flag)
						{
							ViewModel.X2KNpkhD3iF();
							ViewModel.SelectedSlab = VE7GKvCqW36;
							ViewModel.SelectedSlabs.Add(VE7GKvCqW36);
						}
						else if (!ViewModel.SelectedSlabs.Contains(VE7GKvCqW36))
						{
							ViewModel.SelectedSlabs.Add(VE7GKvCqW36);
							ViewModel.SelectedSlab = VE7GKvCqW36;
						}
						else
						{
							ViewModel.SelectedSlabs.Remove(VE7GKvCqW36);
							if (ViewModel.SelectedSlab == VE7GKvCqW36)
							{
								ViewModel.SelectedSlab = ViewModel.SelectedSlabs.LastOrDefault();
							}
						}
						ViewModel.Tn0NpAopxoj();
						return;
					}
				}
				if (!flag)
				{
					ViewModel.X2KNpkhD3iF();
					ViewModel.SelectedBeam = null;
					ViewModel.SelectedColumn = null;
					ViewModel.SelectedSlab = null;
					ViewModel.Tn0NpAopxoj();
				}
				return;
			}
			if (!flag)
			{
				ViewModel.X2KNpkhD3iF();
				ViewModel.SelectedColumn = htColumn;
				ViewModel.SelectedColumns.Add(htColumn);
			}
			else if (!ViewModel.SelectedColumns.Contains(htColumn))
			{
				ViewModel.SelectedColumns.Add(htColumn);
				ViewModel.SelectedColumn = htColumn;
			}
			else
			{
				ViewModel.SelectedColumns.Remove(htColumn);
				if (ViewModel.SelectedColumn == htColumn)
				{
					ViewModel.SelectedColumn = ViewModel.SelectedColumns.LastOrDefault();
				}
			}
			ViewModel.Tn0NpAopxoj();
			return;
		}
		if (!flag)
		{
			ViewModel.X2KNpkhD3iF();
			ViewModel.SelectedBeam = htBeam;
			ViewModel.SelectedBeams.Add(htBeam);
		}
		else if (ViewModel.SelectedBeams.Contains(htBeam))
		{
			ViewModel.SelectedBeams.Remove(htBeam);
			if (ViewModel.SelectedBeam == htBeam)
			{
				ViewModel.SelectedBeam = ViewModel.SelectedBeams.LastOrDefault();
			}
		}
		else
		{
			ViewModel.SelectedBeams.Add(htBeam);
			ViewModel.SelectedBeam = htBeam;
		}
		ViewModel.Tn0NpAopxoj();
	}

	private void YQIcJErc97k(HtNode htNode_2, HtNode htNode_3)
	{
		if (ViewModel?.Engine == null)
		{
			return;
		}
		HtFemEngine engine = ViewModel.Engine;
		double num = htNode_3.X - htNode_2.X;
		double num2 = htNode_3.Y - htNode_2.Y;
		double num3 = htNode_3.Z - htNode_2.Z;
		double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		if (num4 < 0.2)
		{
			return;
		}
		int value = Math.Max(htNode_2.Story, htNode_3.Story);
		if (engine.Beams.Any((HtBeam b) =>
		{
			if (b.N1 == null || b.N2 == null)
			{
				return false;
			}
			if (b.N1.Id == htNode_2.Id && b.N2.Id == htNode_3.Id)
			{
				return true;
			}
			return b.N1.Id == htNode_3.Id && b.N2.Id == htNode_2.Id;
		}))
		{
			ViewModel.StatusMessage = $"Dam giua Nut #{htNode_2.Id} va Nut #{htNode_3.Id} da ton tai.";
			return;
		}
		HtSectionCatalogItem htSectionCatalogItem = ViewModel.Is8NdyUSihO("Beam");
		if (htSectionCatalogItem != null)
		{
			string displayWithMaterial = htSectionCatalogItem.DisplayWithMaterial;
			ViewModel.y1dhwPJkOZZ("Ve dam 3D");
			FemModelEditResult femModelEditResult = FemModelEditHelper.cZ5NyDdXkoo(engine, htNode_2, htNode_3, htSectionCatalogItem, value);
			if (femModelEditResult.Beams.Count != 0)
			{
				HtBeam htBeam = femModelEditResult.Beams[0];
				ViewModel.SelectedBeam = htBeam;
				ViewModel.SelectedBeams.Add(htBeam);
				ViewModel.Tn0NpAopxoj();
				ViewModel.StatusMessage = $"Da tao Dam 3D {htBeam.Name} ({displayWithMaterial}, L={num4:F2}m) giua Nut #{htNode_2.Id} va Nut #{htNode_3.Id}";
			}
			else if (!string.IsNullOrEmpty(femModelEditResult.Message))
			{
				ViewModel.StatusMessage = femModelEditResult.Message;
			}
		}
	}

	private static bool iOecJ4B9eBu(double double_13, double double_14, IList<Point> ilist_0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		int index = ilist_0.Count - 1;
		while (num < ilist_0.Count)
		{
			Point val = ilist_0[num];
			bool flag2 = val.Y > double_14;
			val = ilist_0[index];
			if (flag2 != val.Y > double_14)
			{
				val = ilist_0[index];
				double x = val.X;
				val = ilist_0[num];
				double num2 = x - val.X;
				val = ilist_0[num];
				double num3 = num2 * (double_14 - val.Y);
				val = ilist_0[index];
				double y = val.Y;
				val = ilist_0[num];
				double num4 = num3 / (y - val.Y);
				val = ilist_0[num];
				if (double_13 < num4 + val.X)
				{
					flag = !flag;
				}
			}
			index = num++;
		}
		return flag;
	}

	private void u1jcJok2Nyg(Point point_4)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		HtFemEngine engine = ViewModel.Engine;
		double num = 12.0;
		HtBeam htBeam = null;
		HtColumn htColumn = null;
		int lsiGK6HxrBE = ViewModel.Selected3DStory;
		IEnumerable<HtBeam> enumerable;
		if (lsiGK6HxrBE >= 0)
		{
			enumerable = engine.Beams.Where((HtBeam b) => b.Story == lsiGK6HxrBE);
		}
		else
		{
			IEnumerable<HtBeam> beams = engine.Beams;
			enumerable = beams;
		}
		IEnumerable<HtColumn> enumerable2;
		if (lsiGK6HxrBE >= 0)
		{
			enumerable2 = engine.Columns.Where((HtColumn c) => c.Story == lsiGK6HxrBE);
		}
		else
		{
			IEnumerable<HtColumn> columns = engine.Columns;
			enumerable2 = columns;
		}
		IEnumerable<HtColumn> enumerable3 = enumerable2;
		foreach (HtBeam item in enumerable)
		{
			if (item.N1 != null && item.N2 != null)
			{
				Point point_5 = OhUcJRjj6EY(item.N1.X, item.N1.Y, item.N1.Z);
				Point point_6 = OhUcJRjj6EY(item.N2.X, item.N2.Y, item.N2.Z);
				double num2 = x6NcJkFpmtn(point_4, point_5, point_6);
				if (num2 < num)
				{
					num = num2;
					htBeam = item;
					htColumn = null;
				}
			}
		}
		foreach (HtColumn item2 in enumerable3)
		{
			if (item2.NBot != null && item2.NTop != null)
			{
				Point point_7 = OhUcJRjj6EY(item2.NBot.X, item2.NBot.Y, item2.NBot.Z);
				Point point_8 = OhUcJRjj6EY(item2.NTop.X, item2.NTop.Y, item2.NTop.Z);
				double num3 = x6NcJkFpmtn(point_4, point_7, point_8);
				if (num3 < num)
				{
					num = num3;
					htColumn = item2;
					htBeam = null;
				}
			}
		}
		if (htBeam != null || htColumn != null)
		{
			HtMemberDiagramDialog htMemberDiagramDialog = new HtMemberDiagramDialog(new HtMemberDiagramViewModel(htBeam, htColumn, ViewModel.Engine, ViewModel));
			Window window = Window.GetWindow((DependencyObject)(object)this);
			if (window != null)
			{
				htMemberDiagramDialog.Owner = window;
			}
			htMemberDiagramDialog.ShowDialog();
		}
	}

	private static double x6NcJkFpmtn(Point point_4, Point point_5, Point point_6)
	{
		double num = point_6.X - point_5.X;
		double num2 = point_6.Y - point_5.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double val = ((point_4.X - point_5.X) * num + (point_4.Y - point_5.Y) * num2) / num3;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num4 = point_5.X + val * num;
			double num5 = point_5.Y + val * num2;
			double num6 = point_4.X - num4;
			double num7 = point_4.Y - num5;
			return Math.Sqrt(num6 * num6 + num7 * num7);
		}
		double num8 = point_4.X - point_5.X;
		double num9 = point_4.Y - point_5.Y;
		return Math.Sqrt(num8 * num8 + num9 * num9);
	}

	private void qFQcJA1HufV(DrawingContext drawingContext_0)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		double num = 40.0;
		double num2 = ActualHeight - 55.0;
		double num3 = 25.0;
		double num4 = HZwcD6j8L3u * Math.PI / 180.0;
		double num5 = glHcDrll6ht * Math.PI / 180.0;
		double num6 = Math.Cos(num4);
		double num7 = Math.Sin(num4);
		double num8 = Math.Cos(num5);
		double num9 = Math.Sin(num5);
		drawingContext_0.DrawLine(point1: new Point(num + num3 * num6, num2 - num3 * (num7 * num9)), pen: new Pen(new SolidColorBrush(Color.FromRgb(239, 68, 68)), 2.0), point0: new Point(num, num2));
		drawingContext_0.DrawLine(point1: new Point(num - num3 * num7, num2 - num3 * (num6 * num9)), pen: new Pen(new SolidColorBrush(Color.FromRgb(34, 197, 94)), 2.0), point0: new Point(num, num2));
		drawingContext_0.DrawLine(point1: new Point(num, num2 - num3 * num8), pen: new Pen(new SolidColorBrush(Color.FromRgb(59, 130, 246)), 2.0), point0: new Point(num, num2));
	}

	private void tSHcJFoOXx6(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_2547: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_23aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_2413: Unknown result type (might be due to invalid IL or missing references)
		//IL_2418: Unknown result type (might be due to invalid IL or missing references)
		//IL_241d: Unknown result type (might be due to invalid IL or missing references)
		//IL_241f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2111: Unknown result type (might be due to invalid IL or missing references)
		//IL_2116: Unknown result type (might be due to invalid IL or missing references)
		//IL_2157: Unknown result type (might be due to invalid IL or missing references)
		//IL_215c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2161: Unknown result type (might be due to invalid IL or missing references)
		//IL_2163: Unknown result type (might be due to invalid IL or missing references)
		//IL_1598: Unknown result type (might be due to invalid IL or missing references)
		//IL_159d: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_162c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1364: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1281: Unknown result type (might be due to invalid IL or missing references)
		//IL_1286: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d57: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d85: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e18: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e23: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_2823: Unknown result type (might be due to invalid IL or missing references)
		//IL_285a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e92: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1984: Unknown result type (might be due to invalid IL or missing references)
		//IL_1989: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19da: Unknown result type (might be due to invalid IL or missing references)
		//IL_19e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f42: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass97_0 CS_0024_003C_003E8__locals57 = new _003C_003Ec__DisplayClass97_0();
		CS_0024_003C_003E8__locals57.F9XGKI5uStw = this;
		CS_0024_003C_003E8__locals57.z4jGKSotZxH = yju4XAN5B8vaWQyoLta7_0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		foreach (HtNode node in CS_0024_003C_003E8__locals57.z4jGKSotZxH.Nodes)
		{
			double num4 = Math.Sqrt(node.Ux * node.Ux + node.Uy * node.Uy);
			double num5 = Math.Sqrt(node.Ux * node.Ux + node.Uy * node.Uy + node.Uz * node.Uz);
			if (!(num5 <= num))
			{
				num = num5;
			}
			if (!(Math.Abs(node.Uz) <= num2))
			{
				num2 = Math.Abs(node.Uz);
			}
			if (num4 > num3)
			{
				num3 = num4;
			}
		}
		foreach (HtShellQuad item in CS_0024_003C_003E8__locals57.z4jGKSotZxH.ShellMesh)
		{
			if (item.UzNodes == null)
			{
				continue;
			}
			for (int i = 0; i < item.UzNodes.Length; i++)
			{
				double num6 = Math.Abs(item.UzNodes[i]);
				if (!(num6 <= num2))
				{
					num2 = num6;
				}
				if (!(num6 <= num))
				{
					num = num6;
				}
			}
		}
		double num7 = 15.0;
		if (CS_0024_003C_003E8__locals57.z4jGKSotZxH.Nodes.Count > 0)
		{
			double val = CS_0024_003C_003E8__locals57.z4jGKSotZxH.Nodes.Max((HtNode htNode) => htNode.X) - CS_0024_003C_003E8__locals57.z4jGKSotZxH.Nodes.Min((HtNode htNode) => htNode.X);
			double val2 = CS_0024_003C_003E8__locals57.z4jGKSotZxH.Nodes.Max((HtNode htNode) => htNode.Y) - CS_0024_003C_003E8__locals57.z4jGKSotZxH.Nodes.Min((HtNode htNode) => htNode.Y);
			double val3 = CS_0024_003C_003E8__locals57.z4jGKSotZxH.Nodes.Max((HtNode htNode) => htNode.Z) - CS_0024_003C_003E8__locals57.z4jGKSotZxH.Nodes.Min((HtNode htNode) => htNode.Z);
			num7 = Math.Max(val, Math.Max(val2, val3));
		}
		if (!(num7 >= 5.0))
		{
			num7 = 15.0;
		}
		double num8 = Math.Max(num, 0.001);
		double num9 = num7 * 0.06 / (num8 / 1000.0);
		CS_0024_003C_003E8__locals57.QR0GKfsaNaV = num9 * (ViewModel?.DiagramScale ?? 0.55);
		CS_0024_003C_003E8__locals57.TtwGKy1sFP7 = ViewModel?.Selected3DStory ?? (-1);
		List<HtColumn> list = ((CS_0024_003C_003E8__locals57.TtwGKy1sFP7 < 0) ? CS_0024_003C_003E8__locals57.z4jGKSotZxH.Columns : CS_0024_003C_003E8__locals57.z4jGKSotZxH.Columns.Where((HtColumn c) => c.Story == CS_0024_003C_003E8__locals57.TtwGKy1sFP7).ToList());
		List<HtBeam> list2 = ((CS_0024_003C_003E8__locals57.TtwGKy1sFP7 < 0) ? CS_0024_003C_003E8__locals57.z4jGKSotZxH.Beams : CS_0024_003C_003E8__locals57.z4jGKSotZxH.Beams.Where((HtBeam b) => b.Story == CS_0024_003C_003E8__locals57.TtwGKy1sFP7).ToList());
		List<HtShellQuad> list3 = ((CS_0024_003C_003E8__locals57.TtwGKy1sFP7 < 0) ? CS_0024_003C_003E8__locals57.z4jGKSotZxH.ShellMesh : CS_0024_003C_003E8__locals57.z4jGKSotZxH.ShellMesh.Where((HtShellQuad q) => q.Story == CS_0024_003C_003E8__locals57.TtwGKy1sFP7).ToList());
		Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(45, 148, 163, 184)), 1.0)
		{
			DashStyle = DashStyles.Dash
		};
		((Freezable)pen).Freeze();
		foreach (HtColumn item2 in list)
		{
			if (item2.NBot != null && item2.NTop != null)
			{
				drawingContext_0.DrawLine(pen, OhUcJRjj6EY(item2.NBot.X, item2.NBot.Y, item2.NBot.Z), OhUcJRjj6EY(item2.NTop.X, item2.NTop.Y, item2.NTop.Z));
			}
		}
		foreach (HtBeam item3 in list2)
		{
			if (item3.N1 != null && item3.N2 != null)
			{
				drawingContext_0.DrawLine(pen, OhUcJRjj6EY(item3.N1.X, item3.N1.Y, item3.N1.Z), OhUcJRjj6EY(item3.N2.X, item3.N2.Y, item3.N2.Z));
			}
		}
		HTAnalysisViewModel? viewModel = ViewModel;
		if (viewModel != null && viewModel.FoundationEngine?.ShowTieBeams == true)
		{
			foreach (HtTieBeamModel A75GK55Eyln in ViewModel.FoundationEngine.TieBeams)
			{
				HtPileCapModel icrGKKxfNbR = ViewModel.FoundationEngine.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == A75GK55Eyln.StartCapId);
				HtPileCapModel WXdGKEN8bmL = ViewModel.FoundationEngine.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == A75GK55Eyln.EndCapId);
				if (icrGKKxfNbR != null && WXdGKEN8bmL != null)
				{
					HtColumn htColumn = CS_0024_003C_003E8__locals57.z4jGKSotZxH.Columns.FirstOrDefault((HtColumn c) => c.Id == icrGKKxfNbR.ColumnId);
					HtColumn htColumn2 = CS_0024_003C_003E8__locals57.z4jGKSotZxH.Columns.FirstOrDefault((HtColumn c) => c.Id == WXdGKEN8bmL.ColumnId);
					if (htColumn?.NBot != null && htColumn2?.NBot != null)
					{
						drawingContext_0.DrawLine(pen, OhUcJRjj6EY(htColumn.NBot.X, htColumn.NBot.Y, htColumn.NBot.Z), OhUcJRjj6EY(htColumn2.NBot.X, htColumn2.NBot.Y, htColumn2.NBot.Z));
					}
				}
			}
		}
		HTAnalysisViewModel? viewModel2 = ViewModel;
		if (viewModel2 != null && viewModel2.IsShowSlabs && list3.Count > 0)
		{
			double WhiGK4ixxqc = list3.Min((HtShellQuad q) => q.Uz);
			double num10 = list3.Max((HtShellQuad q) => q.Uz);
			Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(40, 0, 0, 0)), 0.6);
			((Freezable)pen2).Freeze();
			Brush[] array = new Brush[128];
			double TtnGKoSeDh2 = Math.Max(0.0001, num10 - WhiGK4ixxqc);
			for (int num11 = 0; num11 < 128; num11++)
			{
				Color color = HtFemCanvas.i73cPMrmUHA(WhiGK4ixxqc + TtnGKoSeDh2 * ((double)num11 / 127.0), WhiGK4ixxqc, num10);
				SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromArgb(200, color.R, color.G, color.B));
				((Freezable)solidColorBrush).Freeze();
				array[num11] = solidColorBrush;
			}
			foreach (HtShellQuad item4 in list3.OrderBy((HtShellQuad q) => q.Z))
			{
				if (item4.Vertices.Length != 4)
				{
					continue;
				}
				HtVec htVec = item4.Vertices[0];
				HtVec htVec2 = item4.Vertices[1];
				HtVec htVec3 = item4.Vertices[2];
				HtVec htVec4 = item4.Vertices[3];
				double ux_mm = ((item4.UxNodes != null && item4.UxNodes.Length != 0) ? item4.UxNodes[0] : 0.0);
				double uy_mm = ((item4.UyNodes != null && item4.UyNodes.Length != 0) ? item4.UyNodes[0] : 0.0);
				double num12 = ((item4.UzNodes != null && item4.UzNodes.Length != 0) ? item4.UzNodes[0] : item4.Uz);
				Point val4 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(htVec.X, htVec.Y, htVec.Z, ux_mm, uy_mm, num12);
				double ux_mm2 = ((item4.UxNodes != null && item4.UxNodes.Length > 1) ? item4.UxNodes[1] : 0.0);
				double uy_mm2 = ((item4.UyNodes != null && item4.UyNodes.Length > 1) ? item4.UyNodes[1] : 0.0);
				double num13 = ((item4.UzNodes != null && item4.UzNodes.Length > 1) ? item4.UzNodes[1] : item4.Uz);
				Point val5 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(htVec2.X, htVec2.Y, htVec2.Z, ux_mm2, uy_mm2, num13);
				double ux_mm3 = ((item4.UxNodes == null || item4.UxNodes.Length <= 2) ? 0.0 : item4.UxNodes[2]);
				double uy_mm3 = ((item4.UyNodes == null || item4.UyNodes.Length <= 2) ? 0.0 : item4.UyNodes[2]);
				double num14 = ((item4.UzNodes != null && item4.UzNodes.Length > 2) ? item4.UzNodes[2] : item4.Uz);
				Point val6 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(htVec3.X, htVec3.Y, htVec3.Z, ux_mm3, uy_mm3, num14);
				double ux_mm4 = ((item4.UxNodes != null && item4.UxNodes.Length > 3) ? item4.UxNodes[3] : 0.0);
				double uy_mm4 = ((item4.UyNodes == null || item4.UyNodes.Length <= 3) ? 0.0 : item4.UyNodes[3]);
				double num15 = ((item4.UzNodes == null || item4.UzNodes.Length <= 3) ? item4.Uz : item4.UzNodes[3]);
				Point val7 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(htVec4.X, htVec4.Y, htVec4.Z, ux_mm4, uy_mm4, num15);
				Point[,] array2 = new Point[6, 6];
				double[,] array3 = new double[6, 6];
				for (int num16 = 0; num16 <= 5; num16++)
				{
					double num17 = (double)num16 / 5.0;
					for (int num18 = 0; num18 <= 5; num18++)
					{
						double num19 = (double)num18 / 5.0;
						double num20 = (1.0 - num17) * (1.0 - num19);
						double num21 = num17 * (1.0 - num19);
						double num22 = num17 * num19;
						double num23 = (1.0 - num17) * num19;
						double num24 = num20 * val4.X + num21 * val5.X + num22 * val6.X + num23 * val7.X;
						double num25 = num20 * val4.Y + num21 * val5.Y + num22 * val6.Y + num23 * val7.Y;
						array2[num16, num18] = new Point(num24, num25);
						array3[num16, num18] = num20 * num12 + num21 * num13 + num22 * num14 + num23 * num15;
					}
				}
				for (int num26 = 0; num26 < 5; num26++)
				{
					for (int num27 = 0; num27 < 5; num27++)
					{
						double double_ = (array3[num26, num27] + array3[num26 + 1, num27] + array3[num26 + 1, num27 + 1] + array3[num26, num27 + 1]) * 0.25;
						Brush brush = array[XDHcDbBSFmi(double_)];
						StreamGeometry streamGeometry = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
						{
							streamGeometryContext.BeginFigure(array2[num26, num27], isFilled: true, isClosed: true);
							streamGeometryContext.LineTo(array2[num26 + 1, num27], isStroked: true, isSmoothJoin: false);
							streamGeometryContext.LineTo(array2[num26 + 1, num27 + 1], isStroked: true, isSmoothJoin: false);
							streamGeometryContext.LineTo(array2[num26, num27 + 1], isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry).Freeze();
						drawingContext_0.DrawGeometry(brush, null, streamGeometry);
						int XDHcDbBSFmi(double num47)
						{
							int num46 = (int)Math.Round((num47 - WhiGK4ixxqc) / TtnGKoSeDh2 * 127.0);
							if (num46 < 0)
							{
								num46 = 0;
							}
							if (num46 >= 128)
							{
								num46 = 127;
							}
							return num46;
						}
					}
				}
				HTAnalysisViewModel? viewModel3 = ViewModel;
				if (viewModel3 != null && viewModel3.IsShowNodes)
				{
					drawingContext_0.DrawLine(pen2, val4, val5);
					drawingContext_0.DrawLine(pen2, val5, val6);
					drawingContext_0.DrawLine(pen2, val6, val7);
					drawingContext_0.DrawLine(pen2, val7, val4);
				}
			}
			L2fcJ2DONGx(drawingContext_0, WhiGK4ixxqc, num10, "shellUz");
		}
		FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2 = ViewModel?.FoundationEngine;
		HTAnalysisViewModel? viewModel4 = ViewModel;
		if (viewModel4 != null && viewModel4.IsShowColumns)
		{
			Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 2.8);
			((Freezable)pen3).Freeze();
			foreach (HtColumn QraGKAI1KNr in list)
			{
				HtPileCapModel htPileCapModel = tJ0Ku2NvcgRpSI7lxVT2?.PileCaps.FirstOrDefault((HtPileCapModel c) => c.ColumnId == QraGKAI1KNr.Id);
				double num28 = 0.0;
				if (htPileCapModel != null)
				{
					if (QraGKAI1KNr.NBot != null && !(Math.Abs(QraGKAI1KNr.NBot.Uz) <= 0.0001))
					{
						num28 = QraGKAI1KNr.NBot.Uz;
					}
					else
					{
						num28 = ((!(Math.Abs(htPileCapModel.SettlementMm) > 0.0001)) ? 0.0 : (0.0 - Math.Abs(htPileCapModel.SettlementMm)));
					}
				}
				if (QraGKAI1KNr.DeformedPoints.Count < 2)
				{
					if (QraGKAI1KNr.NBot != null && QraGKAI1KNr.NTop != null)
					{
						double uz_mm = ((Math.Abs(QraGKAI1KNr.NBot.Uz) <= 0.0001) ? num28 : QraGKAI1KNr.NBot.Uz);
						Point point = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(QraGKAI1KNr.NBot.X, QraGKAI1KNr.NBot.Y, QraGKAI1KNr.NBot.Z, QraGKAI1KNr.NBot.Ux, QraGKAI1KNr.NBot.Uy, uz_mm);
						Point point2 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(QraGKAI1KNr.NTop.X, QraGKAI1KNr.NTop.Y, QraGKAI1KNr.NTop.Z, QraGKAI1KNr.NTop.Ux, QraGKAI1KNr.NTop.Uy, QraGKAI1KNr.NTop.Uz);
						drawingContext_0.DrawLine(pen3, point, point2);
					}
					continue;
				}
				double num29 = 0.0;
				if (Math.Abs(num28) > 0.0001 && Math.Abs(QraGKAI1KNr.DeformedPoints[0].U.Z) < 0.0001)
				{
					num29 = num28;
				}
				StreamGeometry streamGeometry2 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
				{
					(HtVec, HtVec) tuple = QraGKAI1KNr.DeformedPoints[0];
					streamGeometryContext2.BeginFigure(CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(tuple.Item1.X, tuple.Item1.Y, tuple.Item1.Z, tuple.Item2.X, tuple.Item2.Y, tuple.Item2.Z + num29), isFilled: false, isClosed: false);
					for (int num30 = 1; num30 < QraGKAI1KNr.DeformedPoints.Count; num30++)
					{
						(HtVec, HtVec) tuple2 = QraGKAI1KNr.DeformedPoints[num30];
						double num31 = 1.0 - (double)num30 / (double)(QraGKAI1KNr.DeformedPoints.Count - 1);
						streamGeometryContext2.LineTo(CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(tuple2.Item1.X, tuple2.Item1.Y, tuple2.Item1.Z, tuple2.Item2.X, tuple2.Item2.Y, tuple2.Item2.Z + num29 * num31), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry2).Freeze();
				drawingContext_0.DrawGeometry(null, pen3, streamGeometry2);
			}
		}
		HTAnalysisViewModel? viewModel5 = ViewModel;
		if (viewModel5 != null && viewModel5.IsShowBeams)
		{
			Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(52, 211, 153)), 2.4);
			((Freezable)pen4).Freeze();
			foreach (HtBeam item5 in list2)
			{
				if (item5.DeformedPoints.Count < 2)
				{
					if (item5.N1 != null && item5.N2 != null)
					{
						Point point3 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(item5.N1.X, item5.N1.Y, item5.N1.Z, item5.N1.Ux, item5.N1.Uy, item5.N1.Uz);
						Point point4 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(item5.N2.X, item5.N2.Y, item5.N2.Z, item5.N2.Ux, item5.N2.Uy, item5.N2.Uz);
						drawingContext_0.DrawLine(pen4, point3, point4);
					}
					continue;
				}
				StreamGeometry streamGeometry3 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
				{
					(HtVec, HtVec) tuple3 = item5.DeformedPoints[0];
					streamGeometryContext3.BeginFigure(CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(tuple3.Item1.X, tuple3.Item1.Y, tuple3.Item1.Z, tuple3.Item2.X, tuple3.Item2.Y, tuple3.Item2.Z), isFilled: false, isClosed: false);
					for (int num32 = 1; num32 < item5.DeformedPoints.Count; num32++)
					{
						(HtVec, HtVec) tuple4 = item5.DeformedPoints[num32];
						streamGeometryContext3.LineTo(CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(tuple4.Item1.X, tuple4.Item1.Y, tuple4.Item1.Z, tuple4.Item2.X, tuple4.Item2.Y, tuple4.Item2.Z), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry3).Freeze();
				drawingContext_0.DrawGeometry(null, pen4, streamGeometry3);
			}
		}
		if (tJ0Ku2NvcgRpSI7lxVT2 != null && tJ0Ku2NvcgRpSI7lxVT2.ShowTieBeams && tJ0Ku2NvcgRpSI7lxVT2.TieBeams.Count > 0)
		{
			Pen pen5 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 2.6);
			((Freezable)pen5).Freeze();
			foreach (HtTieBeamModel kd6GKdJ44QQ in tJ0Ku2NvcgRpSI7lxVT2.TieBeams)
			{
				HtPileCapModel BAAGKzealSX = tJ0Ku2NvcgRpSI7lxVT2.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == kd6GKdJ44QQ.StartCapId);
				HtPileCapModel fydGEVWXjaE = tJ0Ku2NvcgRpSI7lxVT2.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == kd6GKdJ44QQ.EndCapId);
				if (BAAGKzealSX == null || fydGEVWXjaE == null)
				{
					continue;
				}
				HtColumn htColumn3 = CS_0024_003C_003E8__locals57.z4jGKSotZxH.Columns.FirstOrDefault((HtColumn c) => c.Id == BAAGKzealSX.ColumnId);
				HtColumn htColumn4 = CS_0024_003C_003E8__locals57.z4jGKSotZxH.Columns.FirstOrDefault((HtColumn c) => c.Id == fydGEVWXjaE.ColumnId);
				if (htColumn3?.NBot == null || htColumn4?.NBot == null)
				{
					continue;
				}
				if (kd6GKdJ44QQ.DeformedPoints.Count < 2)
				{
					double uz_mm2 = ((BAAGKzealSX != null && !(Math.Abs(BAAGKzealSX.SettlementMm) <= 0.0001)) ? (0.0 - Math.Abs(BAAGKzealSX.SettlementMm)) : htColumn3.NBot.Uz);
					double uz_mm3 = ((fydGEVWXjaE != null && !(Math.Abs(fydGEVWXjaE.SettlementMm) <= 0.0001)) ? (0.0 - Math.Abs(fydGEVWXjaE.SettlementMm)) : htColumn4.NBot.Uz);
					Point point5 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(htColumn3.NBot.X, htColumn3.NBot.Y, htColumn3.NBot.Z, htColumn3.NBot.Ux, htColumn3.NBot.Uy, uz_mm2);
					Point point6 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(htColumn4.NBot.X, htColumn4.NBot.Y, htColumn4.NBot.Z, htColumn4.NBot.Ux, htColumn4.NBot.Uy, uz_mm3);
					drawingContext_0.DrawLine(pen5, point5, point6);
					continue;
				}
				StreamGeometry streamGeometry4 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
				{
					(HtVec, HtVec) tuple5 = kd6GKdJ44QQ.DeformedPoints[0];
					streamGeometryContext4.BeginFigure(CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(tuple5.Item1.X, tuple5.Item1.Y, tuple5.Item1.Z, tuple5.Item2.X, tuple5.Item2.Y, tuple5.Item2.Z), isFilled: false, isClosed: false);
					for (int num33 = 1; num33 < kd6GKdJ44QQ.DeformedPoints.Count; num33++)
					{
						(HtVec, HtVec) tuple6 = kd6GKdJ44QQ.DeformedPoints[num33];
						streamGeometryContext4.LineTo(CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(tuple6.Item1.X, tuple6.Item1.Y, tuple6.Item1.Z, tuple6.Item2.X, tuple6.Item2.Y, tuple6.Item2.Z), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry4).Freeze();
				drawingContext_0.DrawGeometry(null, pen5, streamGeometry4);
			}
		}
		if (tJ0Ku2NvcgRpSI7lxVT2?.StripFootings != null && tJ0Ku2NvcgRpSI7lxVT2.StripFootings.Count > 0)
		{
			Pen pen6 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 2.6);
			((Freezable)pen6).Freeze();
			foreach (HtStripFootingModel JBkGEH1CtFi in tJ0Ku2NvcgRpSI7lxVT2.StripFootings)
			{
				HtColumn htColumn5 = CS_0024_003C_003E8__locals57.z4jGKSotZxH.Columns.FirstOrDefault((HtColumn c) => c.Id == JBkGEH1CtFi.StartColumnId);
				HtColumn htColumn6 = CS_0024_003C_003E8__locals57.z4jGKSotZxH.Columns.FirstOrDefault((HtColumn c) => c.Id == JBkGEH1CtFi.EndColumnId);
				if (htColumn5?.NBot != null && htColumn6?.NBot != null)
				{
					double uz = htColumn5.NBot.Uz;
					double uz2 = htColumn6.NBot.Uz;
					Point point7 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(htColumn5.NBot.X, htColumn5.NBot.Y, htColumn5.NBot.Z, htColumn5.NBot.Ux, htColumn5.NBot.Uy, uz);
					Point point8 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(htColumn6.NBot.X, htColumn6.NBot.Y, htColumn6.NBot.Z, htColumn6.NBot.Ux, htColumn6.NBot.Uy, uz2);
					drawingContext_0.DrawLine(pen6, point7, point8);
				}
			}
		}
		HTAnalysisViewModel? viewModel6 = ViewModel;
		if (viewModel6 != null && viewModel6.IsShowNodes && CS_0024_003C_003E8__locals57.z4jGKSotZxH.Nodes.Count > 0)
		{
			_003C_003Ec__DisplayClass97_0 pCFGECt3Lsb = CS_0024_003C_003E8__locals57;
			Brush brush2 = new SolidColorBrush(Color.FromRgb(250, 204, 21));
			Pen pen7 = new Pen(new SolidColorBrush(Color.FromArgb(180, 253, 224, 71)), 1.0);
			Brush foreground = new SolidColorBrush(Color.FromRgb(254, 240, 138));
			HashSet<int> K8UGELYDI9L = new HashSet<int>();
			if (pCFGECt3Lsb.TtwGKy1sFP7 >= 0)
			{
				foreach (HtBeam item6 in list2)
				{
					if (item6.N1 != null)
					{
						K8UGELYDI9L.Add(item6.N1.Id);
					}
					if (item6.N2 != null)
					{
						K8UGELYDI9L.Add(item6.N2.Id);
					}
				}
				foreach (HtColumn item7 in list)
				{
					if (item7.NBot != null)
					{
						K8UGELYDI9L.Add(item7.NBot.Id);
					}
					if (item7.NTop != null)
					{
						K8UGELYDI9L.Add(item7.NTop.Id);
					}
				}
			}
			IEnumerable<HtNode> enumerable;
			if (pCFGECt3Lsb.TtwGKy1sFP7 >= 0)
			{
				enumerable = pCFGECt3Lsb.z4jGKSotZxH.Nodes.Where((HtNode htNode) => K8UGELYDI9L.Contains(htNode.Id));
			}
			else
			{
				IEnumerable<HtNode> nodes = pCFGECt3Lsb.z4jGKSotZxH.Nodes;
				enumerable = nodes;
			}
			foreach (HtNode n in enumerable)
			{
				double num34 = n.Uz;
				if (!(Math.Abs(num34) >= 0.0001))
				{
					HtPileCapModel htPileCapModel2 = tJ0Ku2NvcgRpSI7lxVT2?.PileCaps.FirstOrDefault((HtPileCapModel c) => pCFGECt3Lsb.z4jGKSotZxH.Columns.FirstOrDefault((HtColumn colItem) => colItem.Id == c.ColumnId)?.NBot?.Id == n.Id);
					if (htPileCapModel2 != null && Math.Abs(htPileCapModel2.SettlementMm) > 0.0001)
					{
						num34 = 0.0 - Math.Abs(htPileCapModel2.SettlementMm);
					}
				}
				Point center = pCFGECt3Lsb.Q1xGKrPdFfn(n.X, n.Y, n.Z, n.Ux, n.Uy, num34);
				drawingContext_0.DrawEllipse(brush2, pen7, center, 3.2, 3.2);
				FormattedText formattedText = new FormattedText($"{n.Id}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground, 1.0);
				drawingContext_0.DrawText(formattedText, new Point(center.X + 4.0, center.Y - 5.0));
			}
		}
		if (tJ0Ku2NvcgRpSI7lxVT2 != null && tJ0Ku2NvcgRpSI7lxVT2.ShowPileCaps && tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Count > 0)
		{
			Brush brush_ = new SolidColorBrush(Color.FromArgb(140, 14, 116, 144));
			Pen pen_ = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.2);
			Pen pen8 = new Pen(new SolidColorBrush(Color.FromRgb(52, 211, 153)), 1.5);
			Pen pen_2 = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.2);
			foreach (HtPileCapModel bPRGK7uI1Kt in tJ0Ku2NvcgRpSI7lxVT2.PileCaps)
			{
				HtColumn htColumn7 = CS_0024_003C_003E8__locals57.z4jGKSotZxH.Columns.FirstOrDefault((HtColumn c) => c.Id == bPRGK7uI1Kt.ColumnId);
				if (htColumn7?.NBot == null)
				{
					continue;
				}
				double num35;
				if (Math.Abs(htColumn7.NBot.Uz) <= 0.0001)
				{
					num35 = ((!(Math.Abs(bPRGK7uI1Kt.SettlementMm) > 0.0001)) ? 0.0 : (0.0 - Math.Abs(bPRGK7uI1Kt.SettlementMm)));
				}
				else
				{
					num35 = htColumn7.NBot.Uz;
				}
				double ux = htColumn7.NBot.Ux;
				double uy = htColumn7.NBot.Uy;
				double z = htColumn7.NBot.Z;
				double num36 = z - Math.Max(0.4, bPRGK7uI1Kt.Thickness);
				T6tcDVQfuRS(drawingContext_0, bPRGK7uI1Kt, z, num36, ux, uy, num35, CS_0024_003C_003E8__locals57.QR0GKfsaNaV, brush_, pen_);
				if (!tJ0Ku2NvcgRpSI7lxVT2.ShowPiles)
				{
					continue;
				}
				foreach (HtPileModel pile in bPRGK7uI1Kt.Piles)
				{
					double num37 = ((Math.Abs(pile.SettlementMm) <= 0.0001) ? num35 : (0.0 - Math.Abs(pile.SettlementMm)));
					Point point9 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(pile.X, pile.Y, num36, ux, uy, num37);
					double num38 = 4.0;
					Point val8 = CS_0024_003C_003E8__locals57.Q1xGKrPdFfn(pile.X, pile.Y, num36 - num38, ux * 0.2, uy * 0.2, num37 * 0.4);
					drawingContext_0.DrawLine(pen8, point9, val8);
					so4cDni1ajG(drawingContext_0, val8, pen_2);
				}
			}
		}
		HTAnalysisViewModel? viewModel7 = ViewModel;
		if (viewModel7 != null && viewModel7.IsShowSupports && list.Count > 0)
		{
			double num39 = CS_0024_003C_003E8__locals57.z4jGKSotZxH.Columns.Min((HtColumn c) => c.NBot?.Z ?? 0.0);
			Brush brush3 = new SolidColorBrush(Color.FromArgb(180, 244, 63, 94));
			Pen pen9 = new Pen(new SolidColorBrush(Color.FromRgb(244, 63, 94)), 1.2);
			Pen pen10 = new Pen(new SolidColorBrush(Color.FromRgb(251, 113, 133)), 1.0);
			foreach (HtColumn EE7GKqc5LS4 in list)
			{
				if (EE7GKqc5LS4.NBot != null && !(Math.Abs(EE7GKqc5LS4.NBot.Z - num39) > 0.1) && (tJ0Ku2NvcgRpSI7lxVT2 == null || !tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Any((HtPileCapModel c) => c.ColumnId == EE7GKqc5LS4.Id)))
				{
					double x = EE7GKqc5LS4.NBot.X;
					double y = EE7GKqc5LS4.NBot.Y;
					double z2 = EE7GKqc5LS4.NBot.Z;
					double num40 = 0.35;
					double num41 = 0.22;
					Point startPoint = OhUcJRjj6EY(x, y, z2);
					Point point10 = OhUcJRjj6EY(x - num41, y - num41, z2 - num40);
					Point point11 = OhUcJRjj6EY(x + num41, y - num41, z2 - num40);
					Point point12 = OhUcJRjj6EY(x + num41, y + num41, z2 - num40);
					Point point13 = OhUcJRjj6EY(x - num41, y + num41, z2 - num40);
					StreamGeometry streamGeometry5 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext5 = streamGeometry5.Open())
					{
						streamGeometryContext5.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext5.LineTo(point10, isStroked: true, isSmoothJoin: false);
						streamGeometryContext5.LineTo(point11, isStroked: true, isSmoothJoin: false);
						streamGeometryContext5.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext5.LineTo(point11, isStroked: true, isSmoothJoin: false);
						streamGeometryContext5.LineTo(point12, isStroked: true, isSmoothJoin: false);
						streamGeometryContext5.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext5.LineTo(point12, isStroked: true, isSmoothJoin: false);
						streamGeometryContext5.LineTo(point13, isStroked: true, isSmoothJoin: false);
						streamGeometryContext5.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext5.LineTo(point13, isStroked: true, isSmoothJoin: false);
						streamGeometryContext5.LineTo(point10, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry5).Freeze();
					drawingContext_0.DrawGeometry(brush3, pen9, streamGeometry5);
					Point point14 = OhUcJRjj6EY(x - num41 * 1.5, y, z2 - num40);
					Point point15 = OhUcJRjj6EY(x + num41 * 1.5, y, z2 - num40);
					drawingContext_0.DrawLine(pen10, point14, point15);
				}
			}
		}
		string textToFormat = ((tJ0Ku2NvcgRpSI7lxVT2 == null || tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Count <= 0) ? "DEFORMED SHAPE (Biến dạng 3D)" : "DEFORMED SHAPE (Biến dạng Khung & Móng 3D - SSI)");
		HTAnalysisViewModel? viewModel8 = ViewModel;
		object obj;
		if (viewModel8 == null)
		{
			obj = null;
		}
		else
		{
			obj = viewModel8.ActiveCase;
			if (obj != null)
			{
				goto IL_08e7;
			}
		}
		obj = "1";
		goto IL_08e7;
		IL_08e7:
		string value = (string)obj;
		string value2 = ((tJ0Ku2NvcgRpSI7lxVT2 == null || tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Count <= 0) ? "" : $"  |  SSI: Khung + Móng đồng thời (Kz={tJ0Ku2NvcgRpSI7lxVT2.DefaultPileKz:F0})");
		string textToFormat2 = $"Phóng đại: {CS_0024_003C_003E8__locals57.QR0GKfsaNaV:F0}x  |  Max Uz: {num2:F2} mm  |  Max Uxy: {num3:F2} mm  |  TH: {value}{value2}";
		FormattedText formattedText2 = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 11.0, new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.0);
		FormattedText formattedText3 = new FormattedText(textToFormat2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, jgqcDOIxaVy, 9.5, new SolidColorBrush(Color.FromRgb(203, 213, 225)), 1.0);
		double num42 = Math.Max(formattedText2.Width, formattedText3.Width) + 20.0;
		double num43 = formattedText2.Height + formattedText3.Height + 12.0;
		double num44 = ActualWidth - num42 - 15.0;
		HTAnalysisViewModel? viewModel9 = ViewModel;
		double num45 = ((viewModel9 == null || !viewModel9.IsShowSlabs) ? 15.0 : 60.0);
		drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(num44, num45, num42, num43), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromArgb(160, 56, 189, 248)), 1.2), radiusX: 5.0, radiusY: 5.0);
		drawingContext_0.DrawText(formattedText2, new Point(num44 + 10.0, num45 + 5.0));
		drawingContext_0.DrawText(formattedText3, new Point(num44 + 10.0, num45 + 5.0 + formattedText2.Height + 2.0));
	}

	private void w2VcJYi3HfB(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, FoundationWorkspace foundationWorkspace_0)
	{
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		if (foundationWorkspace_0 == null)
		{
			return;
		}
		if (foundationWorkspace_0.ShowTieBeams && foundationWorkspace_0.TieBeams.Count > 0)
		{
			Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(200, 14, 165, 233)), 2.4);
			((Freezable)pen).Freeze();
			foreach (HtTieBeamModel CweGE93vxRg in foundationWorkspace_0.TieBeams)
			{
				HtPileCapModel HkfGEjsT97m = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == CweGE93vxRg.StartCapId);
				HtPileCapModel RbMGENcFmFk = foundationWorkspace_0.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == CweGE93vxRg.EndCapId);
				if (HkfGEjsT97m != null && RbMGENcFmFk != null)
				{
					HtColumn htColumn = yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) => c.Id == HkfGEjsT97m.ColumnId);
					HtColumn htColumn2 = yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) => c.Id == RbMGENcFmFk.ColumnId);
					double valueOrDefault = (htColumn?.NBot?.Z).GetValueOrDefault();
					double valueOrDefault2 = (htColumn2?.NBot?.Z).GetValueOrDefault();
					Point point = OhUcJRjj6EY(htColumn?.NBot?.X ?? CweGE93vxRg.X1, htColumn?.NBot?.Y ?? CweGE93vxRg.Y1, valueOrDefault);
					Point point2 = OhUcJRjj6EY(htColumn2?.NBot?.X ?? CweGE93vxRg.X2, htColumn2?.NBot?.Y ?? CweGE93vxRg.Y2, valueOrDefault2);
					drawingContext_0.DrawLine(pen, point, point2);
				}
			}
		}
		if (foundationWorkspace_0.ShowPileCaps && foundationWorkspace_0.PileCaps.Count > 0)
		{
			Brush brush = new SolidColorBrush(Color.FromArgb(140, 30, 41, 59));
			((Freezable)brush).Freeze();
			Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.2);
			((Freezable)pen2).Freeze();
			Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(34, 197, 94)), 1.5);
			((Freezable)pen3).Freeze();
			Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.2);
			((Freezable)pen4).Freeze();
			foreach (HtPileCapModel oraGETyYYF5 in foundationWorkspace_0.PileCaps)
			{
				double valueOrDefault3 = (yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) => c.Id == oraGETyYYF5.ColumnId)?.NBot?.Z).GetValueOrDefault();
				double num = valueOrDefault3 - Math.Max(0.4, oraGETyYYF5.Thickness);
				xjAcJzH3PbT(drawingContext_0, oraGETyYYF5, valueOrDefault3, num, brush, pen2);
				if (!foundationWorkspace_0.ShowPiles)
				{
					continue;
				}
				foreach (HtPileModel pile in oraGETyYYF5.Piles)
				{
					Point point3 = OhUcJRjj6EY(pile.X, pile.Y, num);
					double num2 = 4.0;
					Point val = OhUcJRjj6EY(pile.X, pile.Y, num - num2);
					drawingContext_0.DrawLine(pen3, point3, val);
					so4cDni1ajG(drawingContext_0, val, pen4);
				}
			}
		}
		if (foundationWorkspace_0.StripFootings.Count > 0)
		{
			j6AcJpWLnkG(drawingContext_0, yju4XAN5B8vaWQyoLta7_0, foundationWorkspace_0);
		}
		if (foundationWorkspace_0.SingleFootings.Count > 0)
		{
			eGrcJdvAVIM(drawingContext_0, yju4XAN5B8vaWQyoLta7_0, foundationWorkspace_0);
		}
	}

	private void eGrcJdvAVIM(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, FoundationWorkspace foundationWorkspace_0)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		if (foundationWorkspace_0.SingleFootings == null || foundationWorkspace_0.SingleFootings.Count == 0)
		{
			return;
		}
		Brush brush = new SolidColorBrush(Color.FromArgb(140, 22, 34, 56));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(180, 245, 158, 11));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.2);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.0);
		((Freezable)brush).Freeze();
		((Freezable)brush2).Freeze();
		((Freezable)pen).Freeze();
		((Freezable)pen2).Freeze();
		foreach (IsolatedFootingDesignRow eepGEZRHAwV in foundationWorkspace_0.SingleFootings)
		{
			double num = yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) => c.Id == eepGEZRHAwV.ColumnId)?.NBot?.Z ?? eepGEZRHAwV.Z;
			double double_ = num - Math.Max(0.3, eepGEZRHAwV.ThicknessH);
			double num2 = eepGEZRHAwV.Lx * 0.5;
			double num3 = eepGEZRHAwV.Ly * 0.5;
			Point val = OhUcJRjj6EY(eepGEZRHAwV.X - num2, eepGEZRHAwV.Y - num3, num);
			Point val2 = OhUcJRjj6EY(eepGEZRHAwV.X + num2, eepGEZRHAwV.Y - num3, num);
			Point val3 = OhUcJRjj6EY(eepGEZRHAwV.X + num2, eepGEZRHAwV.Y + num3, num);
			Point val4 = OhUcJRjj6EY(eepGEZRHAwV.X - num2, eepGEZRHAwV.Y + num3, num);
			Point val5 = OhUcJRjj6EY(eepGEZRHAwV.X - num2, eepGEZRHAwV.Y - num3, double_);
			Point val6 = OhUcJRjj6EY(eepGEZRHAwV.X + num2, eepGEZRHAwV.Y - num3, double_);
			Point val7 = OhUcJRjj6EY(eepGEZRHAwV.X + num2, eepGEZRHAwV.Y + num3, double_);
			Point val8 = OhUcJRjj6EY(eepGEZRHAwV.X - num2, eepGEZRHAwV.Y + num3, double_);
			bool flag = eepGEZRHAwV == foundationWorkspace_0.SelectedSingleFooting;
			Brush brush3 = (flag ? brush2 : brush);
			Pen pen3 = ((!flag) ? pen : pen2);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(val, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(val2, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(val3, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(val4, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(brush3, pen3, streamGeometry);
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(val5, isFilled: true, isClosed: true);
				streamGeometryContext2.LineTo(val6, isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(val7, isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(val8, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry2).Freeze();
			drawingContext_0.DrawGeometry(brush3, pen3, streamGeometry2);
			drawingContext_0.DrawLine(pen3, val, val5);
			drawingContext_0.DrawLine(pen3, val2, val6);
			drawingContext_0.DrawLine(pen3, val3, val7);
			drawingContext_0.DrawLine(pen3, val4, val8);
		}
	}

	private void j6AcJpWLnkG(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, FoundationWorkspace foundationWorkspace_0)
	{
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		if (foundationWorkspace_0.StripFootings == null || foundationWorkspace_0.StripFootings.Count == 0)
		{
			return;
		}
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 2.5);
		((Freezable)pen).Freeze();
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 3.5);
		((Freezable)pen2).Freeze();
		Brush brush = new SolidColorBrush(Color.FromArgb(140, 15, 23, 42));
		((Freezable)brush).Freeze();
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(180, 14, 165, 233)), 1.2);
		((Freezable)pen3).Freeze();
		Brush brush2 = new SolidColorBrush(Color.FromArgb(90, 14, 116, 144));
		((Freezable)brush2).Freeze();
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromArgb(140, 56, 189, 248)), 1.0);
		((Freezable)pen4).Freeze();
		Pen pen5 = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.2);
		((Freezable)pen5).Freeze();
		foreach (HtStripFootingModel TrjGaDnvsJ9 in foundationWorkspace_0.StripFootings)
		{
			HtColumn? htColumn = yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) => c.Id == TrjGaDnvsJ9.StartColumnId);
			HtColumn htColumn2 = yju4XAN5B8vaWQyoLta7_0.Columns.FirstOrDefault((HtColumn c) => c.Id == TrjGaDnvsJ9.EndColumnId);
			double num = htColumn?.NBot?.Z ?? (htColumn2?.NBot?.Z).GetValueOrDefault();
			double num2 = num - Math.Max(0.4, TrjGaDnvsJ9.BeamHeight);
			double double_ = num2 + Math.Max(0.15, TrjGaDnvsJ9.FlangeThickness);
			Point point = OhUcJRjj6EY(TrjGaDnvsJ9.X1, TrjGaDnvsJ9.Y1, num);
			Point point2 = OhUcJRjj6EY(TrjGaDnvsJ9.X2, TrjGaDnvsJ9.Y2, num);
			bool flag = TrjGaDnvsJ9 == foundationWorkspace_0.SelectedStripFooting || foundationWorkspace_0.SelectedStripFootings.Contains(TrjGaDnvsJ9);
			drawingContext_0.DrawLine(flag ? pen2 : pen, point, point2);
			double num3 = TrjGaDnvsJ9.X2 - TrjGaDnvsJ9.X1;
			double num4 = TrjGaDnvsJ9.Y2 - TrjGaDnvsJ9.Y1;
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 >= 0.1)
			{
				double num6 = (0.0 - num4) / num5;
				double num7 = num3 / num5;
				double num8 = TrjGaDnvsJ9.BeamWidth * 0.5;
				Point point_ = OhUcJRjj6EY(TrjGaDnvsJ9.X1 + num6 * num8, TrjGaDnvsJ9.Y1 + num7 * num8, num);
				Point point_2 = OhUcJRjj6EY(TrjGaDnvsJ9.X2 + num6 * num8, TrjGaDnvsJ9.Y2 + num7 * num8, num);
				Point point_3 = OhUcJRjj6EY(TrjGaDnvsJ9.X2 - num6 * num8, TrjGaDnvsJ9.Y2 - num7 * num8, num);
				Point point_4 = OhUcJRjj6EY(TrjGaDnvsJ9.X1 - num6 * num8, TrjGaDnvsJ9.Y1 - num7 * num8, num);
				Point point_5 = OhUcJRjj6EY(TrjGaDnvsJ9.X1 + num6 * num8, TrjGaDnvsJ9.Y1 + num7 * num8, num2);
				Point point_6 = OhUcJRjj6EY(TrjGaDnvsJ9.X2 + num6 * num8, TrjGaDnvsJ9.Y2 + num7 * num8, num2);
				Point point_7 = OhUcJRjj6EY(TrjGaDnvsJ9.X2 - num6 * num8, TrjGaDnvsJ9.Y2 - num7 * num8, num2);
				Point point_8 = OhUcJRjj6EY(TrjGaDnvsJ9.X1 - num6 * num8, TrjGaDnvsJ9.Y1 - num7 * num8, num2);
				OFrcJtame9w(drawingContext_0, point_, point_2, point_6, point_5, brush, pen3);
				OFrcJtame9w(drawingContext_0, point_3, point_4, point_8, point_7, brush, pen3);
				double num9 = TrjGaDnvsJ9.FlangeWidth * 0.5;
				Point point_9 = OhUcJRjj6EY(TrjGaDnvsJ9.X1 + num6 * num9, TrjGaDnvsJ9.Y1 + num7 * num9, double_);
				Point point_10 = OhUcJRjj6EY(TrjGaDnvsJ9.X2 + num6 * num9, TrjGaDnvsJ9.Y2 + num7 * num9, double_);
				Point val = OhUcJRjj6EY(TrjGaDnvsJ9.X2 - num6 * num9, TrjGaDnvsJ9.Y2 - num7 * num9, double_);
				Point val2 = OhUcJRjj6EY(TrjGaDnvsJ9.X1 - num6 * num9, TrjGaDnvsJ9.Y1 - num7 * num9, double_);
				Point val3 = OhUcJRjj6EY(TrjGaDnvsJ9.X1 + num6 * num9, TrjGaDnvsJ9.Y1 + num7 * num9, num2);
				Point val4 = OhUcJRjj6EY(TrjGaDnvsJ9.X2 + num6 * num9, TrjGaDnvsJ9.Y2 + num7 * num9, num2);
				Point val5 = OhUcJRjj6EY(TrjGaDnvsJ9.X2 - num6 * num9, TrjGaDnvsJ9.Y2 - num7 * num9, num2);
				Point val6 = OhUcJRjj6EY(TrjGaDnvsJ9.X1 - num6 * num9, TrjGaDnvsJ9.Y1 - num7 * num9, num2);
				OFrcJtame9w(drawingContext_0, point_9, point_10, val, val2, brush2, pen4);
				OFrcJtame9w(drawingContext_0, val3, val4, val5, val6, brush2, pen4);
				OFrcJtame9w(drawingContext_0, point_9, point_10, val4, val3, brush2, pen4);
				OFrcJtame9w(drawingContext_0, val, val2, val6, val5, brush2, pen4);
				int num10 = Math.Max(2, (int)Math.Round(num5 / 1.5));
				for (int num11 = 0; num11 <= num10; num11++)
				{
					double num12 = (double)num11 / (double)num10;
					double double_2 = TrjGaDnvsJ9.X1 + num12 * num3;
					double double_3 = TrjGaDnvsJ9.Y1 + num12 * num4;
					Point point_11 = OhUcJRjj6EY(double_2, double_3, num2);
					so4cDni1ajG(drawingContext_0, point_11, pen5);
				}
			}
		}
	}

	private static void OFrcJtame9w(DrawingContext drawingContext_0, Point point_4, Point point_5, Point point_6, Point point_7, Brush brush_0, Pen pen_1)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(point_4, isFilled: true, isClosed: true);
			streamGeometryContext.LineTo(point_5, isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(point_6, isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(point_7, isStroked: true, isSmoothJoin: false);
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(brush_0, pen_1, streamGeometry);
	}

	private void xjAcJzH3PbT(DrawingContext drawingContext_0, HtPileCapModel htPileCapModel_0, double double_13, double double_14, Brush brush_0, Pen pen_1)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		List<HtVec> boundaryPolygon = htPileCapModel_0.GetBoundaryPolygon();
		if (boundaryPolygon == null || boundaryPolygon.Count < 3)
		{
			return;
		}
		int count = boundaryPolygon.Count;
		Point[] array = new Point[count];
		Point[] array2 = new Point[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = OhUcJRjj6EY(boundaryPolygon[i].X, boundaryPolygon[i].Y, double_13);
			array2[i] = OhUcJRjj6EY(boundaryPolygon[i].X, boundaryPolygon[i].Y, double_14);
		}
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(array[0], isFilled: true, isClosed: true);
			for (int j = 1; j < count; j++)
			{
				streamGeometryContext.LineTo(array[j], isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(brush_0, pen_1, streamGeometry);
		StreamGeometry streamGeometry2 = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
		{
			streamGeometryContext2.BeginFigure(array2[0], isFilled: true, isClosed: true);
			for (int k = 1; k < count; k++)
			{
				streamGeometryContext2.LineTo(array2[k], isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry2).Freeze();
		drawingContext_0.DrawGeometry(null, pen_1, streamGeometry2);
		for (int l = 0; l < count; l++)
		{
			drawingContext_0.DrawLine(pen_1, array[l], array2[l]);
		}
	}

	private void T6tcDVQfuRS(DrawingContext drawingContext_0, HtPileCapModel htPileCapModel_0, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, Brush brush_0, Pen pen_1)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		List<HtVec> boundaryPolygon = htPileCapModel_0.GetBoundaryPolygon();
		if (boundaryPolygon == null || boundaryPolygon.Count < 3)
		{
			return;
		}
		double num = double_15 / 1000.0 * double_18;
		double num2 = double_16 / 1000.0 * double_18;
		double num3 = double_17 / 1000.0 * double_18;
		int count = boundaryPolygon.Count;
		Point[] array = new Point[count];
		Point[] array2 = new Point[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = OhUcJRjj6EY(boundaryPolygon[i].X + num, boundaryPolygon[i].Y + num2, double_13 + num3);
			array2[i] = OhUcJRjj6EY(boundaryPolygon[i].X + num, boundaryPolygon[i].Y + num2, double_14 + num3);
		}
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(array[0], isFilled: true, isClosed: true);
			for (int j = 1; j < count; j++)
			{
				streamGeometryContext.LineTo(array[j], isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(brush_0, pen_1, streamGeometry);
		StreamGeometry streamGeometry2 = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
		{
			streamGeometryContext2.BeginFigure(array2[0], isFilled: true, isClosed: true);
			for (int k = 1; k < count; k++)
			{
				streamGeometryContext2.LineTo(array2[k], isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry2).Freeze();
		drawingContext_0.DrawGeometry(null, pen_1, streamGeometry2);
		for (int l = 0; l < count; l++)
		{
			drawingContext_0.DrawLine(pen_1, array[l], array2[l]);
		}
	}

	private void so4cDni1ajG(DrawingContext drawingContext_0, Point point_4, Pen pen_1)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		double num = 12.0;
		double num2 = 3.5;
		double num3 = 2.4;
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			streamGeometryContext.BeginFigure(point_4, isFilled: false, isClosed: false);
			streamGeometryContext.LineTo(new Point(point_4.X, point_4.Y + num3 * 0.5), isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(new Point(point_4.X - num2, point_4.Y + num3 * 1.5), isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(new Point(point_4.X + num2, point_4.Y + num3 * 2.5), isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(new Point(point_4.X - num2, point_4.Y + num3 * 3.5), isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(new Point(point_4.X, point_4.Y + num3 * 4.5), isStroked: true, isSmoothJoin: false);
			streamGeometryContext.LineTo(new Point(point_4.X, point_4.Y + num), isStroked: true, isSmoothJoin: false);
		}
		((Freezable)streamGeometry).Freeze();
		drawingContext_0.DrawGeometry(null, pen_1, streamGeometry);
		drawingContext_0.DrawLine(pen_1, new Point(point_4.X - 5.0, point_4.Y + num), new Point(point_4.X + 5.0, point_4.Y + num));
	}

	private void L35cDsvHJiu(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_2, bool bool_5)
	{
		if (ViewModel == null || !ViewModel.IsShowLoads || (!ViewModel.IsShowLineLoads && !ViewModel.IsShowAreaLoads && !ViewModel.IsShowPointLoads && !ViewModel.IsShowWindLoads))
		{
			return;
		}
		if (yju4XAN5B8vaWQyoLta7_0.FemModel == null)
		{
			HtFemAnalysisRunner.AwFN5nfovyq(yju4XAN5B8vaWQyoLta7_0);
		}
		if (yju4XAN5B8vaWQyoLta7_0.FemModel != null)
		{
			string activeCase = ViewModel.ActiveCase;
			Dictionary<string, double> dictionary;
			try
			{
				dictionary = yju4XAN5B8vaWQyoLta7_0.FemModel.JbBNWj5qtRG(activeCase);
			}
			catch
			{
				dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase) { [activeCase ?? ""] = 1.0 };
			}
			if (dictionary == null || dictionary.Count == 0)
			{
				dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase) { [activeCase ?? ""] = 1.0 };
			}
			if (ViewModel.IsShowLineLoads)
			{
				oCOcDH2QhJZ(drawingContext_0, yju4XAN5B8vaWQyoLta7_0, int_2, dictionary, bool_5);
			}
			if (ViewModel.IsShowAreaLoads)
			{
				YvRcDU1pbR6(drawingContext_0, yju4XAN5B8vaWQyoLta7_0, int_2, dictionary, bool_5);
			}
			if (ViewModel.IsShowWindLoads || ViewModel.IsShowPointLoads)
			{
				jO0cDLgL6cb(drawingContext_0, yju4XAN5B8vaWQyoLta7_0, int_2, activeCase, dictionary, bool_5);
			}
			if (ViewModel.IsShowAreaLoads || ViewModel.IsShowSlabs)
			{
				xXOcDiEaB7f(drawingContext_0, yju4XAN5B8vaWQyoLta7_0, dictionary, bool_5);
			}
		}
	}

	private void oCOcDH2QhJZ(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_2, Dictionary<string, double> dictionary_3, bool bool_5)
	{
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041d: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_080f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_0823: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4b: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<HtBeam> source;
		if (int_2 >= 0)
		{
			source = yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam b) => b.Story == int_2);
		}
		else
		{
			IEnumerable<HtBeam> beams = yju4XAN5B8vaWQyoLta7_0.Beams;
			source = beams;
		}
		HashSet<int> hashSet = source.Select((HtBeam b) => b.Id).ToHashSet();
		IEnumerable<HtColumn> source2;
		if (int_2 >= 0)
		{
			source2 = yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn c) => c.Story == int_2);
		}
		else
		{
			IEnumerable<HtColumn> columns = yju4XAN5B8vaWQyoLta7_0.Columns;
			source2 = columns;
		}
		HashSet<int> hashSet2 = source2.Select((HtColumn c) => c.Id).ToHashSet();
		HtLevel htLevel = ((int_2 < 0) ? null : yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == int_2));
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromArgb(45, 249, 115, 22));
		((Freezable)solidColorBrush).Freeze();
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(249, 115, 22)), 1.5);
		((Freezable)pen).Freeze();
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(210, 249, 115, 22)), 1.0);
		((Freezable)pen2).Freeze();
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(254, 215, 170));
		((Freezable)solidColorBrush2).Freeze();
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromArgb(225, 20, 15, 10));
		((Freezable)solidColorBrush3).Freeze();
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(249, 115, 22)), 0.8);
		((Freezable)pen3).Freeze();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (FemFrameLoad load in yju4XAN5B8vaWQyoLta7_0.FemModel.Loads)
		{
			if (load.lNJNSK8uVjR || string.IsNullOrEmpty(load.Case))
			{
				continue;
			}
			double value = 0.0;
			bool flag = false;
			foreach (KeyValuePair<string, double> item in dictionary_3)
			{
				if (string.Equals(item.Key, load.Case, StringComparison.OrdinalIgnoreCase))
				{
					value = item.Value;
					flag = true;
					break;
				}
			}
			if (!flag || Math.Abs(value) < 1E-06)
			{
				continue;
			}
			bool flag2 = false;
			if (load.PqZNSOVyZdB <= 0 || (!hashSet.Contains(load.PqZNSOVyZdB) && !hashSet2.Contains(load.PqZNSOVyZdB)))
			{
				if (htLevel == null || !(Math.Abs(load.JndNSqJn3ot.Z - htLevel.Elevation) < 0.5))
				{
					if (int_2 < 0)
					{
						flag2 = true;
					}
				}
				else
				{
					flag2 = true;
				}
			}
			else
			{
				flag2 = true;
			}
			if (!flag2)
			{
				continue;
			}
			double num = Math.Sqrt(load.Force.X * load.Force.X + load.Force.Y * load.Force.Y + load.Force.Z * load.Force.Z);
			double num2 = num * Math.Abs(value);
			if (num2 < 0.01)
			{
				continue;
			}
			double num3 = Math.Min(0.85, Math.Max(0.35, num2 * 0.035));
			HtVec htVec = ((num <= 1E-06) ? new HtVec(0.0, 0.0, -1.0) : new HtVec(load.Force.X / num, load.Force.Y / num, load.Force.Z / num));
			bool flag3;
			HtVec htVec2 = ((!(flag3 = htVec.Z > 0.3)) ? (htVec * (0.0 - num3)) : new HtVec(0.0, 0.0, num3));
			Point startPoint = OhUcJRjj6EY(load.JndNSqJn3ot.X, load.JndNSqJn3ot.Y, load.JndNSqJn3ot.Z);
			Point point = OhUcJRjj6EY(load.End.X, load.End.Y, load.End.Z);
			Point point2 = OhUcJRjj6EY(load.JndNSqJn3ot.X + htVec2.X, load.JndNSqJn3ot.Y + htVec2.Y, load.JndNSqJn3ot.Z + htVec2.Z);
			Point point3 = OhUcJRjj6EY(load.End.X + htVec2.X, load.End.Y + htVec2.Y, load.End.Z + htVec2.Z);
			double num4 = Math.Sqrt((point.X - startPoint.X) * (point.X - startPoint.X) + (point.Y - startPoint.Y) * (point.Y - startPoint.Y));
			if (!(num4 >= 6.0))
			{
				continue;
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(solidColorBrush, pen, streamGeometry);
			int num5 = Math.Max(2, (int)(num4 / 24.0));
			for (int num6 = 0; num6 <= num5; num6++)
			{
				double num7 = (double)num6 / (double)num5;
				Point point4 = ((!flag3) ? new Point((1.0 - num7) * point2.X + num7 * point3.X, (1.0 - num7) * point2.Y + num7 * point3.Y) : new Point((1.0 - num7) * startPoint.X + num7 * point.X, (1.0 - num7) * startPoint.Y + num7 * point.Y));
				Point val = ((!flag3) ? new Point((1.0 - num7) * startPoint.X + num7 * point.X, (1.0 - num7) * startPoint.Y + num7 * point.Y) : new Point((1.0 - num7) * point2.X + num7 * point3.X, (1.0 - num7) * point2.Y + num7 * point3.Y));
				drawingContext_0.DrawLine(pen2, point4, val);
				double num8 = val.X - point4.X;
				double num9 = val.Y - point4.Y;
				double num10 = Math.Sqrt(num8 * num8 + num9 * num9);
				if (!(num10 <= 2.0))
				{
					double num11 = num8 / num10;
					double num12 = num9 / num10;
					double num13 = 0.0 - num12;
					double num14 = num11;
					Point point5 = new Point(val.X - num11 * 5.0 + num13 * 2.5, val.Y - num12 * 5.0 + num14 * 2.5);
					Point point6 = new Point(val.X - num11 * 5.0 - num13 * 2.5, val.Y - num12 * 5.0 - num14 * 2.5);
					drawingContext_0.DrawLine(pen2, val, point5);
					drawingContext_0.DrawLine(pen2, val, point6);
				}
			}
			if (!bool_5)
			{
				continue;
			}
			int pqZNSOVyZdB = load.PqZNSOVyZdB;
			int num15 = (dictionary.TryGetValue(pqZNSOVyZdB, out var value2) ? value2 : 0);
			dictionary[pqZNSOVyZdB] = num15 + 1;
			Point val2 = new Point((point2.X + point3.X) / 2.0, (point2.Y + point3.Y) / 2.0);
			string value3 = "";
			if (Math.Abs(load.Force.X) <= 0.01)
			{
				if (Math.Abs(load.Force.Y) <= 0.01)
				{
					if (!(Math.Abs(load.Force.Z) <= 0.01))
					{
						value3 = " (Z)";
					}
				}
				else
				{
					value3 = " (Y)";
				}
			}
			else
			{
				value3 = " (X)";
			}
			FormattedText formattedText = new FormattedText($"{load.Case}: {num2:F1} kN/m{value3}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, solidColorBrush2, 1.0);
			double num16 = (double)num15 * (formattedText.Height + 3.0);
			Rect rectangle = new Rect(val2.X - formattedText.Width / 2.0 - 3.0, val2.Y - formattedText.Height - 3.0 - num16, formattedText.Width + 6.0, formattedText.Height + 2.0);
			drawingContext_0.DrawRoundedRectangle(solidColorBrush3, pen3, rectangle, 2.0, 2.0);
			drawingContext_0.DrawText(formattedText, new Point(val2.X - formattedText.Width / 2.0, val2.Y - formattedText.Height - 2.0 - num16));
		}
	}

	private void YvRcDU1pbR6(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_2, Dictionary<string, double> dictionary_3, bool bool_5)
	{
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, FemPanel> dictionary = yju4XAN5B8vaWQyoLta7_0.FemModel.Panels.Where((FemPanel p) => int_2 < 0 || p.Story == int_2).ToDictionary((FemPanel p) => p.Id);
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromArgb(40, 249, 115, 22));
		((Freezable)solidColorBrush).Freeze();
		Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(160, 249, 115, 22)), 1.0)
		{
			DashStyle = DashStyles.Dash
		};
		((Freezable)pen).Freeze();
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(254, 215, 170));
		((Freezable)solidColorBrush2).Freeze();
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromArgb(40, 6, 182, 212));
		((Freezable)solidColorBrush3).Freeze();
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(160, 6, 182, 212)), 1.0)
		{
			DashStyle = DashStyles.Dash
		};
		((Freezable)pen2).Freeze();
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(Color.FromRgb(165, 243, 252));
		((Freezable)solidColorBrush4).Freeze();
		SolidColorBrush solidColorBrush5 = new SolidColorBrush(Color.FromArgb(225, 15, 23, 42));
		((Freezable)solidColorBrush5).Freeze();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (FemPanelLoad item in yju4XAN5B8vaWQyoLta7_0.FemModel.matNWcob2df)
		{
			if (string.IsNullOrEmpty(item.Case))
			{
				continue;
			}
			double num = 0.0;
			bool flag = false;
			foreach (KeyValuePair<string, double> item2 in dictionary_3)
			{
				if (string.Equals(item2.Key, item.Case, StringComparison.OrdinalIgnoreCase))
				{
					num = item2.Value;
					flag = true;
					break;
				}
			}
			if (!flag || Math.Abs(num) < 1E-06)
			{
				continue;
			}
			if (!dictionary.TryGetValue(item.PanelId, out var value))
			{
				if (item.DvKNSk3UHtR.Count <= 0 || int_2 < 0)
				{
					if (int_2 >= 0)
					{
						continue;
					}
				}
				else
				{
					HtLevel htLevel = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == int_2);
					if (htLevel != null && Math.Abs(item.DvKNSk3UHtR[0].Z - htLevel.Elevation) > 0.5)
					{
						continue;
					}
				}
			}
			double num2 = Math.Abs(item.Force.Z * num);
			if (num2 < 0.01)
			{
				continue;
			}
			List<HtVec> list = ((item.DvKNSk3UHtR.Count >= 3) ? item.DvKNSk3UHtR : value?.Uq3NS2pXvGq);
			if (list == null || list.Count < 3)
			{
				continue;
			}
			int num3;
			SolidColorBrush solidColorBrush6;
			if (item.Case.IndexOf("LIVE", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				num3 = 1;
			}
			else
			{
				num3 = ((item.Case.IndexOf("LL", StringComparison.OrdinalIgnoreCase) >= 0) ? 1 : 0);
				if (num3 == 0)
				{
					solidColorBrush6 = solidColorBrush;
					goto IL_0288;
				}
			}
			solidColorBrush6 = solidColorBrush3;
			goto IL_0288;
			IL_0288:
			Brush brush = solidColorBrush6;
			Pen pen3 = ((num3 == 0) ? pen : pen2);
			Brush foreground = ((num3 == 0) ? solidColorBrush2 : solidColorBrush4);
			Pen pen4 = ((num3 == 0) ? new Pen(new SolidColorBrush(Color.FromRgb(249, 115, 22)), 0.8) : new Pen(new SolidColorBrush(Color.FromRgb(6, 182, 212)), 0.8));
			double num4 = 0.03;
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(OhUcJRjj6EY(list[0].X, list[0].Y, list[0].Z + num4), isFilled: true, isClosed: true);
				for (int num5 = 1; num5 < list.Count; num5++)
				{
					streamGeometryContext.LineTo(OhUcJRjj6EY(list[num5].X, list[num5].Y, list[num5].Z + num4), isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(brush, pen3, streamGeometry);
			double double_ = list.Average((HtVec pt) => pt.X);
			double double_2 = list.Average((HtVec pt) => pt.Y);
			double num6 = list.Average((HtVec pt) => pt.Z) + num4;
			Point val = OhUcJRjj6EY(double_, double_2, num6);
			Point point = OhUcJRjj6EY(double_, double_2, num6 + 0.45);
			drawingContext_0.DrawLine(pen3, point, val);
			drawingContext_0.DrawLine(pen3, val, new Point(val.X - 3.0, val.Y - 5.0));
			drawingContext_0.DrawLine(pen3, val, new Point(val.X + 3.0, val.Y - 5.0));
			if (bool_5)
			{
				int panelId = item.PanelId;
				int num7 = (dictionary2.TryGetValue(panelId, out var value2) ? value2 : 0);
				dictionary2[panelId] = num7 + 1;
				FormattedText formattedText = new FormattedText($"{item.Case}: {num2:F2} kN/m²", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, foreground, 1.0);
				double num8 = (double)num7 * (formattedText.Height + 4.0);
				Rect rectangle = new Rect(point.X - formattedText.Width / 2.0 - 4.0, point.Y - formattedText.Height - 3.0 - num8, formattedText.Width + 8.0, formattedText.Height + 4.0);
				drawingContext_0.DrawRoundedRectangle(solidColorBrush5, pen4, rectangle, 2.0, 2.0);
				drawingContext_0.DrawText(formattedText, new Point(point.X - formattedText.Width / 2.0, point.Y - formattedText.Height - 1.0 - num8));
			}
		}
	}

	private void jO0cDLgL6cb(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_2, string string_1, Dictionary<string, double> dictionary_3, bool bool_5)
	{
		List<FemFrameLoad> list = yju4XAN5B8vaWQyoLta7_0.FemModel.Loads.Where((FemFrameLoad l) => l.lNJNSK8uVjR && !string.IsNullOrEmpty(l.Case)).ToList();
		bool flag = list.Any((FemFrameLoad l) => l.Case.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || l.Case.IndexOf("GIO", StringComparison.OrdinalIgnoreCase) >= 0);
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(0, 229, byte.MaxValue));
		((Freezable)solidColorBrush).Freeze();
		Pen pen = new Pen(solidColorBrush, 3.2);
		((Freezable)pen).Freeze();
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(52, 211, 153));
		((Freezable)solidColorBrush2).Freeze();
		Pen pen2 = new Pen(solidColorBrush2, 3.2);
		((Freezable)pen2).Freeze();
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromArgb(235, 15, 23, 42));
		((Freezable)solidColorBrush3).Freeze();
		if (!flag)
		{
			if (yju4XAN5B8vaWQyoLta7_0.StoryMasses.Count <= 0)
			{
				return;
			}
			bool flag2 = false;
			bool flag3 = false;
			double num = 0.0;
			double num2 = 0.0;
			foreach (KeyValuePair<string, double> item in dictionary_3)
			{
				if (item.Key.IndexOf("WindX", StringComparison.OrdinalIgnoreCase) >= 0 || item.Key.IndexOf("WX", StringComparison.OrdinalIgnoreCase) >= 0 || item.Key.IndexOf("GIOX", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					flag2 = true;
					num = item.Value;
				}
				if (item.Key.IndexOf("WindY", StringComparison.OrdinalIgnoreCase) >= 0 || item.Key.IndexOf("WY", StringComparison.OrdinalIgnoreCase) >= 0 || item.Key.IndexOf("GIOY", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					flag3 = true;
					num2 = item.Value;
				}
			}
			if (!flag2 && !flag3 && (string_1.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || string_1.IndexOf("GIO", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				if (!string_1.EndsWith("X", StringComparison.OrdinalIgnoreCase))
				{
					if (!string_1.EndsWith("Y", StringComparison.OrdinalIgnoreCase))
					{
						flag2 = true;
						flag3 = true;
						num = 1.0;
						num2 = 1.0;
					}
					else
					{
						flag3 = true;
						num2 = 1.0;
					}
				}
				else
				{
					flag2 = true;
					num = 1.0;
				}
			}
			{
				foreach (HtStoryMass storyMass in yju4XAN5B8vaWQyoLta7_0.StoryMasses)
				{
					if (int_2 < 0 || storyMass.StoryIndex == int_2)
					{
						if (flag2 && storyMass.Fx > 0.1)
						{
							double num3 = storyMass.Fx * num;
							RIScDCPPTKT(drawingContext_0, storyMass.Xcm, storyMass.Ycm, storyMass.Elevation, num3, 0.0, Math.Abs(num3), "WindX", solidColorBrush, pen, solidColorBrush3, bool_5);
						}
						if (flag3 && storyMass.Fy > 0.1)
						{
							double num4 = storyMass.Fy * num2;
							RIScDCPPTKT(drawingContext_0, storyMass.Xcm, storyMass.Ycm, storyMass.Elevation, 0.0, num4, Math.Abs(num4), "WindY", solidColorBrush2, pen2, solidColorBrush3, bool_5);
						}
					}
				}
				return;
			}
		}
		foreach (FemFrameLoad item2 in list)
		{
			double num5 = 0.0;
			bool flag4 = false;
			foreach (KeyValuePair<string, double> item3 in dictionary_3)
			{
				if (string.Equals(item3.Key, item2.Case, StringComparison.OrdinalIgnoreCase))
				{
					num5 = item3.Value;
					flag4 = true;
					break;
				}
			}
			if (!flag4 || Math.Abs(num5) < 1E-06)
			{
				continue;
			}
			if (int_2 >= 0)
			{
				HtLevel htLevel = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == int_2);
				if (htLevel != null && Math.Abs(item2.JndNSqJn3ot.Z - htLevel.Elevation) > 0.5)
				{
					continue;
				}
			}
			double num6 = item2.Force.X * num5;
			double num7 = item2.Force.Y * num5;
			double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
			if (!(num8 < 0.1))
			{
				bool flag5 = Math.Abs(num6) >= Math.Abs(num7);
				SolidColorBrush brush_ = ((!flag5) ? solidColorBrush2 : solidColorBrush);
				Pen pen_ = ((!flag5) ? pen2 : pen);
				RIScDCPPTKT(drawingContext_0, item2.JndNSqJn3ot.X, item2.JndNSqJn3ot.Y, item2.JndNSqJn3ot.Z, num6, num7, num8, item2.Case, brush_, pen_, solidColorBrush3, bool_5);
			}
		}
	}

	private void RIScDCPPTKT(DrawingContext drawingContext_0, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, string string_1, Brush brush_0, Pen pen_1, Brush brush_1, bool bool_5)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Min(4.2, Math.Max(1.4, double_18 / 28.0));
		double num2 = double_16 / double_18;
		double num3 = double_17 / double_18;
		double double_19 = double_13 - num2 * num;
		double double_20 = double_14 - num3 * num;
		Point point = OhUcJRjj6EY(double_19, double_20, double_15);
		Point val = OhUcJRjj6EY(double_13, double_14, double_15);
		double num4 = val.X - point.X;
		double num5 = val.Y - point.Y;
		double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
		if (num6 >= 6.0)
		{
			drawingContext_0.DrawLine(pen_1, point, val);
			double num7 = num4 / num6;
			double num8 = num5 / num6;
			double num9 = 0.0 - num8;
			double num10 = num7;
			double num11 = Math.Min(16.0, Math.Max(9.0, num6 * 0.28));
			double num12 = num11 * 0.55;
			Point point2 = new Point(val.X - num7 * num11 + num9 * num12, val.Y - num8 * num11 + num10 * num12);
			Point point3 = new Point(val.X - num7 * num11 - num9 * num12, val.Y - num8 * num11 - num10 * num12);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(val, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(brush_0, null, streamGeometry);
			if (bool_5)
			{
				FormattedText formattedText = new FormattedText($"{string_1}: {double_18:F1} kN", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 9.5, brush_0, 1.0);
				Point origin = new Point(point.X - formattedText.Width / 2.0, point.Y - formattedText.Height - 5.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin.X - 4.0, origin.Y - 2.0, formattedText.Width + 8.0, formattedText.Height + 4.0), brush: brush_1, pen: new Pen(brush_0, 0.8), radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText, origin);
			}
		}
	}

	private void xXOcDiEaB7f(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, Dictionary<string, double> dictionary_3, bool bool_5)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		if (yju4XAN5B8vaWQyoLta7_0.NoneAreas == null || yju4XAN5B8vaWQyoLta7_0.NoneAreas.Count == 0)
		{
			return;
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromArgb(40, 168, 85, 247));
		((Freezable)solidColorBrush).Freeze();
		Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(160, 168, 85, 247)), 1.2)
		{
			DashStyle = DashStyles.Dash
		};
		((Freezable)pen).Freeze();
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(200, 216, 180, 254)), 1.5);
		((Freezable)pen2).Freeze();
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromRgb(233, 213, byte.MaxValue));
		((Freezable)solidColorBrush2).Freeze();
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Color.FromArgb(220, 15, 23, 42));
		((Freezable)solidColorBrush3).Freeze();
		foreach (FemLoadArea noneArea in yju4XAN5B8vaWQyoLta7_0.NoneAreas)
		{
			List<HtVec> boundary = noneArea.Boundary;
			if (boundary == null || boundary.Count < 3)
			{
				continue;
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(OhUcJRjj6EY(boundary[0].X, boundary[0].Y, boundary[0].Z), isFilled: true, isClosed: true);
				for (int i = 1; i < boundary.Count; i++)
				{
					streamGeometryContext.LineTo(OhUcJRjj6EY(boundary[i].X, boundary[i].Y, boundary[i].Z), isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(solidColorBrush, pen, streamGeometry);
			double num = boundary.Average((HtVec p) => p.X);
			double num2 = boundary.Average((HtVec p) => p.Y);
			double num3 = boundary.Average((HtVec p) => p.Z);
			Point val = OhUcJRjj6EY(num, num2, num3);
			if (string.Equals(noneArea.DistributionType, "OneWay", StringComparison.OrdinalIgnoreCase))
			{
				HtVec htVec = ((noneArea.OneWayDirection.Length <= 0.1) ? new HtVec(1.0, 0.0) : noneArea.OneWayDirection.Unit());
				double num4 = 1.2;
				Point val2 = OhUcJRjj6EY(num - htVec.X * num4, num2 - htVec.Y * num4, num3 - htVec.Z * num4);
				Point val3 = OhUcJRjj6EY(num + htVec.X * num4, num2 + htVec.Y * num4, num3 + htVec.Z * num4);
				drawingContext_0.DrawLine(pen2, val2, val3);
				drawingContext_0.DrawEllipse(solidColorBrush2, null, val2, 2.5, 2.5);
				drawingContext_0.DrawEllipse(solidColorBrush2, null, val3, 2.5, 2.5);
			}
			if (!bool_5)
			{
				continue;
			}
			string value = ((!string.IsNullOrEmpty(noneArea.Name)) ? noneArea.Name : "None Area");
			string value2 = ((!string.Equals(noneArea.DistributionType, "TwoWay", StringComparison.OrdinalIgnoreCase)) ? "1-Way" : "2-Way");
			string value3 = "";
			if (dictionary_3 != null && noneArea.CaseLoads.Count > 0)
			{
				foreach (KeyValuePair<string, double> item in dictionary_3)
				{
					if (noneArea.CaseLoads.TryGetValue(item.Key, out var value4) && !(Math.Abs(value4) <= 0.001))
					{
						value3 = $" | {item.Key}: {value4 * item.Value:F2} kN/m²";
						break;
					}
				}
			}
			FormattedText formattedText = new FormattedText($"{value} [{value2}]{value3}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, solidColorBrush2, 1.0);
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val.X - formattedText.Width / 2.0 - 4.0, val.Y - formattedText.Height / 2.0 - 2.0, formattedText.Width + 8.0, formattedText.Height + 4.0), brush: solidColorBrush3, pen: new Pen(new SolidColorBrush(Color.FromArgb(120, 168, 85, 247)), 0.8), radiusX: 3.0, radiusY: 3.0);
			drawingContext_0.DrawText(formattedText, new Point(val.X - formattedText.Width / 2.0, val.Y - formattedText.Height / 2.0));
		}
	}

	private static Rect sV0cDejyMG2(Point point_4, double double_13, double double_14, double double_15)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Abs(double_15) * Math.PI / 180.0;
		double num2 = Math.Abs(Math.Cos(num));
		double num3 = Math.Abs(Math.Sin(num));
		double num4 = double_13 * num2 + double_14 * num3;
		double num5 = double_13 * num3 + double_14 * num2;
		return new Rect(point_4.X - num4 * 0.5, point_4.Y - num5 * 0.5, num4, num5);
	}

	private static bool olXcDlFGIIT(Rect rect_0, List<Rect>? list_1)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (list_1 == null || list_1.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < list_1.Count; i++)
		{
			Rect val = list_1[i];
			if (val.IntersectsWith(rect_0))
			{
				return true;
			}
		}
		return false;
	}

	private void APCcDMXkcaJ(DrawingContext drawingContext_0, string string_1, Point point_4, double double_13, double double_14, double double_15, Brush brush_0, Brush brush_1, Pen pen_1)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		qWOcD9dYg5y(drawingContext_0, string_1, point_4, double_13, double_14, double_15, brush_0, brush_1, pen_1, null, bool_5: true);
	}

	private bool qWOcD9dYg5y(DrawingContext drawingContext_0, string string_1, Point point_4, double double_13, double double_14, double double_15, Brush brush_0, Brush brush_1, Pen pen_1, List<Rect>? occupiedRects, bool bool_5)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(string_1))
		{
			Point point_5 = new Point(point_4.X + double_13, point_4.Y + double_14);
			FormattedText formattedText = new FormattedText(string_1, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 7.8, brush_0, 1.0);
			double num = formattedText.Width + 4.0;
			double num2 = formattedText.Height + 2.0;
			Rect rectangle = new Rect(point_5.X - num * 0.5, point_5.Y - num2 * 0.5, num, num2);
			Rect val = sV0cDejyMG2(point_5, num + 2.0, num2 + 2.0, double_15);
			if (bool_5 || !olXcDlFGIIT(val, occupiedRects))
			{
				occupiedRects?.Add(val);
				drawingContext_0.PushTransform(new RotateTransform(double_15, point_5.X, point_5.Y));
				drawingContext_0.DrawRoundedRectangle(brush_1, pen_1, rectangle, 2.0, 2.0);
				drawingContext_0.DrawText(formattedText, new Point(point_5.X - formattedText.Width / 2.0, point_5.Y - formattedText.Height / 2.0));
				drawingContext_0.Pop();
				return true;
			}
			return false;
		}
		return false;
	}

	private void PEPcDxFWH3I(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		if (yju4XAN5B8vaWQyoLta7_0.Levels == null || yju4XAN5B8vaWQyoLta7_0.Levels.Count == 0)
		{
			return;
		}
		double double_ = 0.0;
		double double_2 = 15.0;
		double double_3 = 0.0;
		double double_4 = 5.0;
		if (yju4XAN5B8vaWQyoLta7_0.Nodes.Count <= 0)
		{
			if (yju4XAN5B8vaWQyoLta7_0.Grids.Count > 0)
			{
				double_ = yju4XAN5B8vaWQyoLta7_0.Grids.Min((HtGridLine g) => Math.Min(g.X1, g.X2)) - 1.5;
				double_2 = yju4XAN5B8vaWQyoLta7_0.Grids.Max((HtGridLine g) => Math.Max(g.X1, g.X2)) + 1.5;
				double_3 = yju4XAN5B8vaWQyoLta7_0.Grids.Min((HtGridLine g) => Math.Min(g.Y1, g.Y2)) - 1.5;
				double_4 = yju4XAN5B8vaWQyoLta7_0.Grids.Max((HtGridLine g) => Math.Max(g.Y1, g.Y2)) + 1.5;
			}
		}
		else
		{
			double_ = yju4XAN5B8vaWQyoLta7_0.Nodes.Min((HtNode n) => n.X) - 1.5;
			double_2 = yju4XAN5B8vaWQyoLta7_0.Nodes.Max((HtNode n) => n.X) + 1.5;
			double_3 = yju4XAN5B8vaWQyoLta7_0.Nodes.Min((HtNode n) => n.Y) - 1.5;
			double_4 = yju4XAN5B8vaWQyoLta7_0.Nodes.Max((HtNode n) => n.Y) + 1.5;
		}
		Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(55, 56, 189, 248)), 0.9);
		pen.DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0);
		Pen pen2 = pen;
		((Freezable)pen2).Freeze();
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(160, 56, 189, 248)), 1.5);
		((Freezable)pen3).Freeze();
		Brush brush = new SolidColorBrush(Color.FromArgb(220, 15, 23, 42));
		((Freezable)brush).Freeze();
		Brush brush2 = new SolidColorBrush(Color.FromRgb(56, 189, 248));
		((Freezable)brush2).Freeze();
		Pen pen4 = new Pen(brush2, 0.8);
		((Freezable)pen4).Freeze();
		Brush brush3 = new SolidColorBrush(Color.FromArgb(235, 14, 116, 144));
		((Freezable)brush3).Freeze();
		Pen pen5 = new Pen(new SolidColorBrush(Color.FromRgb(34, 211, 238)), 1.2);
		((Freezable)pen5).Freeze();
		Brush brush4 = new SolidColorBrush(Color.FromRgb(224, 242, 254));
		((Freezable)brush4).Freeze();
		int activeStory = ViewModel.ActiveStory;
		foreach (HtLevel item in yju4XAN5B8vaWQyoLta7_0.Levels.OrderBy((HtLevel l) => l.Elevation))
		{
			double elevation = item.Elevation;
			bool flag = item.StoryIndex == activeStory;
			Point val = OhUcJRjj6EY(double_, double_3, elevation);
			Point val2 = OhUcJRjj6EY(double_2, double_3, elevation);
			Point val3 = OhUcJRjj6EY(double_2, double_4, elevation);
			Point val4 = OhUcJRjj6EY(double_, double_4, elevation);
			Pen pen6 = (flag ? pen3 : pen2);
			drawingContext_0.DrawLine(pen6, val, val2);
			drawingContext_0.DrawLine(pen6, val2, val3);
			drawingContext_0.DrawLine(pen6, val3, val4);
			drawingContext_0.DrawLine(pen6, val4, val);
			if (!c0DcDfuMLcQ && !IdLcD2iJA1Y)
			{
				string value = ((elevation < 0.0) ? "" : "+");
				FormattedText formattedText = new FormattedText($"{item.Name} (Z = {value}{elevation:F2}m)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.5, brush4, 1.0);
				Point origin = new Point(val.X - formattedText.Width - 10.0, val.Y - formattedText.Height / 2.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin.X - 4.0, origin.Y - 2.0, formattedText.Width + 8.0, formattedText.Height + 4.0), brush: (!flag) ? brush : brush3, pen: (!flag) ? pen4 : pen5, radiusX: 3.0, radiusY: 3.0);
				drawingContext_0.DrawText(formattedText, origin);
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(new Point(val.X - 6.0, val.Y), isFilled: true, isClosed: true);
					streamGeometryContext.LineTo(new Point(val.X - 1.0, val.Y - 3.0), isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(new Point(val.X - 1.0, val.Y + 3.0), isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry).Freeze();
				drawingContext_0.DrawGeometry(brush2, null, streamGeometry);
			}
		}
	}

	private void q9ocDmCEg9B(DrawingContext drawingContext_0, double double_13, double double_14, double double_15, HtVec htVec_0, HtVec htVec_1, HtVec htVec_2, double double_16 = 0.5)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		Point point_ = OhUcJRjj6EY(double_13, double_14, double_15);
		Point point_2 = OhUcJRjj6EY(double_13 + htVec_0.X * double_16, double_14 + htVec_0.Y * double_16, double_15 + htVec_0.Z * double_16);
		jx1cDjCDKYv(drawingContext_0, point_, point_2, Color.FromRgb(239, 68, 68), "1");
		Point point_3 = OhUcJRjj6EY(double_13 + htVec_1.X * double_16, double_14 + htVec_1.Y * double_16, double_15 + htVec_1.Z * double_16);
		jx1cDjCDKYv(drawingContext_0, point_, point_3, Color.FromRgb(16, 185, 129), "2");
		Point point_4 = OhUcJRjj6EY(double_13 + htVec_2.X * double_16, double_14 + htVec_2.Y * double_16, double_15 + htVec_2.Z * double_16);
		jx1cDjCDKYv(drawingContext_0, point_, point_4, Color.FromRgb(56, 189, 248), "3");
	}

	private void jx1cDjCDKYv(DrawingContext drawingContext_0, Point point_4, Point point_5, Color color_0, string string_1)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		double num = point_5.X - point_4.X;
		double num2 = point_5.Y - point_4.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1.0)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
			((Freezable)solidColorBrush).Freeze();
			Pen pen = new Pen(solidColorBrush, 1.8);
			((Freezable)pen).Freeze();
			drawingContext_0.DrawLine(pen, point_4, point_5);
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = 6.0;
			double num7 = 3.5;
			Point point = new Point(point_5.X - num4 * num6 - num5 * num7, point_5.Y - num5 * num6 + num4 * num7);
			Point point2 = new Point(point_5.X - num4 * num6 + num5 * num7, point_5.Y - num5 * num6 - num4 * num7);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(point_5, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(solidColorBrush, null, streamGeometry);
			if (!c0DcDfuMLcQ && !IdLcD2iJA1Y)
			{
				FormattedText formattedText = new FormattedText(string_1, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, pFkcD7xubPa, 8.0, solidColorBrush, 1.0);
				Point origin = new Point(point_5.X + num4 * 5.0 - formattedText.Width / 2.0, point_5.Y + num5 * 5.0 - formattedText.Height / 2.0);
				drawingContext_0.DrawText(formattedText, origin);
			}
		}
	}

	static HTAnalysisHtFemCanvas()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		LN5cDvQBvxj = DependencyProperty.Register("ViewModel", typeof(HTAnalysisViewModel), typeof(HTAnalysisHtFemCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, zrHcJjNNkjc));
		brbcDd6aZSr = J1RcJJR6W24(Color.FromArgb(140, 56, 189, 248), 0.8, DashStyles.Dash);
	}

	[CompilerGenerated]
	private void YVTcDNlKWNA(object sender, RoutedEventArgs e)
	{
		BUFcJcqCXXq();
	}

	[CompilerGenerated]
	private void SF2cDcgZyjh(object sender, SizeChangedEventArgs e)
	{
		InvalidateVisual();
	}

	internal static bool b0ifAc6tqgVixOvs4uqe()
	{
		return Vb49lJ6tOtj3tYL9Ii8s == null;
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Controls;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class HtFemCanvas : FrameworkElement
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass111_0
	{
		public HtFemCanvas XPMGuArx1ZI;

		public Point YHWGuFr1qfB;

		public double tLjGuY9He3N;

		public double oseGudyJhXO;

		public SnapPoint VUdGupOJ3Va;

		public int FWhGuthSqMo;

		public Func<HtBeam, bool> QYCGuzBsWhw;

		public Func<HtSlab, bool> EF8G1VULeSk;

		public Func<HtColumn, bool> OSMG1nZkE3p;

		public Func<HtBeam, bool> PMBG1sqRUAC;

		public Func<SlabDesignStrip, bool> RibG1HF7NNb;

		public Func<HtBeam, bool> RhtG1U8vlOY;

		public Func<HtBeam, bool> Rk9G1LXuhtj;

		private static _003C_003Ec__DisplayClass111_0 rbbYBkyim4w42ApXySwU;

		internal void An4GuOcS0n1(Point modelPt, HtSnapType type, string desc)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			Point val = XPMGuArx1ZI.MSIcZwI8Jmu(modelPt.X, modelPt.Y);
			Vector val2 = YHWGuFr1qfB - val;
			double length = val2.Length;
			if (length <= tLjGuY9He3N && !(length >= oseGudyJhXO))
			{
				oseGudyJhXO = length;
				VUdGupOJ3Va = new SnapPoint
				{
					ModelPt = modelPt,
					ScreenPt = val,
					Type = type,
					Description = desc
				};
			}
		}

		internal bool HeIGuqw5pp5(HtBeam b)
		{
			if (b.Story != FWhGuthSqMo || b.N1 == null)
			{
				return false;
			}
			return b.N2 != null;
		}

		internal bool byQGug3OfRP(HtBeam bm)
		{
			return bm.Story == FWhGuthSqMo;
		}

		internal bool OBkGuaI5OYa(HtSlab s)
		{
			return s.Story == FWhGuthSqMo;
		}

		internal bool cadGuK0nb1C(HtColumn col)
		{
			return col.Story == FWhGuthSqMo;
		}

		internal bool H5OGuEwDgXw(HtBeam bm)
		{
			return bm.Story == FWhGuthSqMo;
		}

		internal bool EvhGu4iMuWN(SlabDesignStrip s)
		{
			return s.Story == FWhGuthSqMo;
		}

		internal bool cWMGuoqNvkh(HtBeam bm)
		{
			return bm.Story == FWhGuthSqMo;
		}

		internal bool U1ZGukASwQV(HtBeam bm)
		{
			return bm.Story == FWhGuthSqMo;
		}

		internal static bool DxSMK5yijtXj06T9MFjm()
		{
			return rbbYBkyim4w42ApXySwU == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass36_0
	{
		public double cKCG7Qb1XXh;

		public double AoYG76h0QrA;

		public double LNJG7rOkKCg;

		public double lPRG7X0aVgP;

		public bool bk9G70ZKR2v;

		public int mNCG72pV1uB;

		public Func<HtBeam, bool> L5mG7fgvGAH;

		public Func<HtColumn, bool> yYPG7Iqn3Fq;

		public Func<HtSlab, bool> rskG7yxFvyJ;

		internal static _003C_003Ec__DisplayClass36_0 CcS1swyeeGgY7xZRLe2b;

		internal void R9lG7BoIcaB(double px, double py)
		{
			if (!(px >= cKCG7Qb1XXh))
			{
				cKCG7Qb1XXh = px;
			}
			if (!(px <= AoYG76h0QrA))
			{
				AoYG76h0QrA = px;
			}
			if (!(py >= LNJG7rOkKCg))
			{
				LNJG7rOkKCg = py;
			}
			if (py > lPRG7X0aVgP)
			{
				lPRG7X0aVgP = py;
			}
			bk9G70ZKR2v = true;
		}

		internal bool LWdG7GPCvrn(HtBeam bm)
		{
			return bm.Story == mNCG72pV1uB;
		}

		internal bool K6rG7hEsGN1(HtColumn col)
		{
			return col.Story == mNCG72pV1uB;
		}

		internal bool c3rG7wMpJ4p(HtSlab s)
		{
			return s.Story == mNCG72pV1uB;
		}

		internal static bool wAADmOyel9slimkZUCUS()
		{
			return CcS1swyeeGgY7xZRLe2b == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass37_1
	{
		public double pOIG7EsQLKa;

		public double W1IG74pXIoA;

		public double hELG7okMhEx;

		public double N3WG7kvAMeo;

		public bool Q5lG7ANgrI5;

		public int ld4G7Fkd8Ur;

		public Func<HtBeam, bool> cyjG7YyOB9W;

		public Func<HtPhysicalBeamDto, bool> Q7XG7dBqK9l;

		public Func<HtColumn, bool> HHdG7pPxJ0f;

		public Func<HtSlab, bool> xu9G7tDPotr;

		private static _003C_003Ec__DisplayClass37_1 sYBnllyejliKoxOQrDxL;

		internal void xRyG7ONhvee(double mx, double my)
		{
			if (!double.IsNaN(mx) && !double.IsNaN(my) && !double.IsInfinity(mx) && !double.IsInfinity(my))
			{
				if (mx < pOIG7EsQLKa)
				{
					pOIG7EsQLKa = mx;
				}
				if (!(mx <= W1IG74pXIoA))
				{
					W1IG74pXIoA = mx;
				}
				if (!(my >= hELG7okMhEx))
				{
					hELG7okMhEx = my;
				}
				if (my > N3WG7kvAMeo)
				{
					N3WG7kvAMeo = my;
				}
				Q5lG7ANgrI5 = true;
			}
		}

		internal bool empG7qvywqp(HtBeam bm)
		{
			return bm.Story == ld4G7Fkd8Ur;
		}

		internal bool jr6G7gkNgs9(HtPhysicalBeamDto b)
		{
			return b.Story == ld4G7Fkd8Ur;
		}

		internal bool E7uG7a54IKU(HtColumn col)
		{
			return col.Story == ld4G7Fkd8Ur;
		}

		internal bool vvxG7KyCbUp(HtSlab s)
		{
			return s.Story == ld4G7Fkd8Ur;
		}

		internal static bool VRk2ybyeNnHcFrIp2N1H()
		{
			return sYBnllyejliKoxOQrDxL == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass64_0
	{
		public int pjGGqu5G9u9;

		public string uimGq1WZIye;

		private static _003C_003Ec__DisplayClass64_0 oKCQYOylQmud3JrH0V8c;

		internal bool PQ3Gq8jQuLH(HtLevel l)
		{
			return l.StoryIndex == pjGGqu5G9u9;
		}

		internal bool SauGq5vjIg6(BeamChainMatchRow g)
		{
			if (g.StoryIndex >= 0)
			{
				return g.StoryIndex == pjGGqu5G9u9;
			}
			if (g.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW)
			{
				return tEVBk5Gb89e7Wet6HiBW.Story == pjGGqu5G9u9;
			}
			if (!string.IsNullOrEmpty(g.Story) && !string.IsNullOrEmpty(uimGq1WZIye))
			{
				if (string.Equals(g.Story, uimGq1WZIye, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				return g.Story.Contains(uimGq1WZIye);
			}
			return true;
		}

		internal static bool gvRM9Wyl6FhQeRu3ibBk()
		{
			return oKCQYOylQmud3JrH0V8c == null;
		}
	}

	public static readonly DependencyProperty lN5cRIgPehf;

	private double QuVcRyaqDjK = 35.0;

	private double XuZcRSju3Dc;

	private double BSVcRW6rTB9;

	private double NjmcR8rEbr1;

	private double Fv9cR55f5uA;

	private bool FfdcRu1DfDY;

	private Point F2jcR1UsvVH;

	private System.Windows.Point? m5KcR7WJRD2;

	private string? RdCcRO3fowg;

	private Dictionary<string, double>? FiRcRqBFUsK;

	private System.Windows.Point? OgccRgNwABD;

	private Point QlncRakvqtW;

	private System.Windows.Point? cjlcRKhAc6e;

	private BeamSupportNode? iQ2cRE6P0Mq;

	private bool mlxcR4VhY5S;

	private System.Windows.Point? Mq1cRohIKee;

	private Point sU1cRkcOJPM;

	private SnapPoint? tsKcRALKHDA;

	private System.Windows.Point? Ex7cRFULvMe;

	private System.Windows.Point? vMmcRYD9Vib;

	private System.Windows.Point? rJ0cRdD3bwW;

	private System.Windows.Point? QS4cRpv5mUW;

	private readonly List<Point> BE7cRtOKFJv = new List<Point>();

	private readonly Typeface krwcRztryrx = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

	private readonly Typeface EqmcJVN4PtL = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);

	private static readonly Brush aIicJnnhaBd;

	internal static readonly Color[] AV1cJseDOXI;

	internal static readonly Color[] L4WcJHbamkM;

	internal static readonly Color[] TGJcJUjlYy4;

	internal static readonly Color[] jwrcJL41Or4;

	private static object K8TiBQ6tILTlh73sEmD8;

	public HTAnalysisViewModel ViewModel
	{
		get
		{
			return (HTAnalysisViewModel)((DependencyObject)this).GetValue(lN5cRIgPehf);
		}
		set
		{
			((DependencyObject)this).SetValue(lN5cRIgPehf, (object)value);
		}
	}

	private static void S2VcZZCkdg9(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is HtFemCanvas htFemCanvas)
		{
			if (e.OldValue is HTAnalysisViewModel hTAnalysisViewModel)
			{
				hTAnalysisViewModel.PropertyChanged -= htFemCanvas.w4GcZRtna5s;
				hTAnalysisViewModel.RequestRedraw -= htFemCanvas.InvalidateVisual;
				hTAnalysisViewModel.RequestCancelDrawing -= htFemCanvas.Ia7cZPBAHsZ;
			}
			if (e.NewValue is HTAnalysisViewModel hTAnalysisViewModel2)
			{
				hTAnalysisViewModel2.PropertyChanged += htFemCanvas.w4GcZRtna5s;
				hTAnalysisViewModel2.RequestRedraw += htFemCanvas.InvalidateVisual;
				hTAnalysisViewModel2.RequestCancelDrawing += htFemCanvas.Ia7cZPBAHsZ;
			}
			htFemCanvas.InvalidateVisual();
		}
	}

	public void Ia7cZPBAHsZ()
	{
		Ex7cRFULvMe = null;
		vMmcRYD9Vib = null;
		rJ0cRdD3bwW = null;
		QS4cRpv5mUW = null;
		BE7cRtOKFJv.Clear();
		OgccRgNwABD = null;
		mlxcR4VhY5S = false;
		Mq1cRohIKee = null;
		InvalidateVisual();
	}

	private void w4GcZRtna5s(object sender, PropertyChangedEventArgs e)
	{
		if (string.IsNullOrEmpty(e.PropertyName))
		{
			InvalidateVisual();
		}
		else if (!(e.PropertyName == "ActiveTool"))
		{
			switch (e.PropertyName)
			{
			case "CalculationStatusText":
				return;
			case "ColumnRebarResults":
				return;
			case "IsCalculatingRebar":
				return;
			case "JointDisplacements":
				return;
			case "BeamRebarResults":
				return;
			case "LogConsoleOutput":
				return;
			case "SlabRebarResults":
				return;
			case "SelectedMemberForcesComboFilter":
				return;
			case "MemberForcesComboFilterOptions":
				return;
			case "ColumnForces":
				return;
			case "ActiveRebarSubTab":
				return;
			case "CalculationProgressPercent":
				return;
			case "CatalogCountDisplay":
				return;
			case "BeamForces":
				return;
			case "BeamChainMappingGroups":
				return;
			case "BeamSpanMappingResults":
				return;
			case "ActiveFoundationSubTab":
				return;
			case "AccuracySummary":
				return;
			case "CatalogSections":
				return;
			case "ForceEnvelopes":
				return;
			case "SectionsSubTab":
				return;
			case "ResultsSubTab":
				return;
			case "StatusMessage":
				return;
			case "ActiveDockTab":
				return;
			case "BaseReactions":
				return;
			}
			InvalidateVisual();
		}
		else
		{
			Ia7cZPBAHsZ();
		}
	}

	private static Brush MgjcZJKIk2Y(byte byte_0, byte byte_1, byte byte_2, byte byte_3)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromArgb(byte_0, byte_1, byte_2, byte_3));
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	public HtFemCanvas()
	{
		ClipToBounds = true;
		Focusable = true;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			UpfcZDQhDFG();
		};
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			InvalidateVisual();
		};
	}

	public void UpfcZDQhDFG()
	{
		XuZcRSju3Dc = 0.0;
		BSVcRW6rTB9 = 0.0;
		QuVcRyaqDjK = 35.0;
		cjlcRKhAc6e = null;
		NjmcR8rEbr1 = 0.0;
		Fv9cR55f5uA = 0.0;
		InvalidateVisual();
	}

	public void f0ncZbbjWlP(double double_4 = 0.0, double double_5 = 0.0)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass36_0 CS_0024_003C_003E8__locals35 = new _003C_003Ec__DisplayClass36_0();
		XuZcRSju3Dc = 0.0;
		BSVcRW6rTB9 = 0.0;
		cjlcRKhAc6e = null;
		if (ViewModel?.Engine == null)
		{
			QuVcRyaqDjK = 35.0;
			InvalidateVisual();
			return;
		}
		double num;
		if (double_4 <= 0.0)
		{
			num = ((ActualWidth <= 0.0) ? 1600.0 : ActualWidth);
		}
		else
		{
			num = double_4;
		}
		double num2;
		if (double_5 <= 0.0)
		{
			num2 = ((!(ActualHeight <= 0.0)) ? ActualHeight : 1000.0);
		}
		else
		{
			num2 = double_5;
		}
		double num3 = Math.Max(100.0, num - 160.0);
		double num4 = Math.Max(100.0, num2 - 160.0);
		if (ViewModel.IsViewTabElevActive)
		{
			HtGridLine htGridLine = ViewModel.SelectedElevationGrid ?? ViewModel.Engine.Grids.FirstOrDefault();
			if (htGridLine != null)
			{
				double num5 = htGridLine.X2 - htGridLine.X1;
				double num6 = htGridLine.Y2 - htGridLine.Y1;
				double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
				if (num7 < 0.001)
				{
					num7 = 1.0;
					num5 = 1.0;
					num6 = 0.0;
				}
				double num8 = num5 / num7;
				double num9 = num6 / num7;
				double num10 = 0.0 - num9;
				double num11 = num8;
				double num12 = double.MaxValue;
				double num13 = double.MinValue;
				double num14 = double.MaxValue;
				double num15 = double.MinValue;
				bool flag = false;
				foreach (HtColumn column in ViewModel.Engine.Columns)
				{
					if (column.NBot == null || column.NTop == null)
					{
						continue;
					}
					double num16 = Math.Abs((column.NBot.X - htGridLine.X1) * num10 + (column.NBot.Y - htGridLine.Y1) * num11);
					double num17 = Math.Abs((column.NTop.X - htGridLine.X1) * num10 + (column.NTop.Y - htGridLine.Y1) * num11);
					if (!(num16 > 0.45) && !(num17 > 0.45))
					{
						double num18 = (column.NBot.X - htGridLine.X1) * num8 + (column.NBot.Y - htGridLine.Y1) * num9;
						double num19 = (column.NTop.X - htGridLine.X1) * num8 + (column.NTop.Y - htGridLine.Y1) * num9;
						if (!(num18 >= num12))
						{
							num12 = num18;
						}
						if (!(num18 <= num13))
						{
							num13 = num18;
						}
						if (!(num19 >= num12))
						{
							num12 = num19;
						}
						if (!(num19 <= num13))
						{
							num13 = num19;
						}
						if (!(column.NBot.Z >= num14))
						{
							num14 = column.NBot.Z;
						}
						if (!(column.NTop.Z <= num15))
						{
							num15 = column.NTop.Z;
						}
						flag = true;
					}
				}
				foreach (HtBeam beam in ViewModel.Engine.Beams)
				{
					if (beam.N1 == null || beam.N2 == null)
					{
						continue;
					}
					double num20 = Math.Abs((beam.N1.X - htGridLine.X1) * num10 + (beam.N1.Y - htGridLine.Y1) * num11);
					double num21 = Math.Abs((beam.N2.X - htGridLine.X1) * num10 + (beam.N2.Y - htGridLine.Y1) * num11);
					if (!(num20 > 0.45) && !(num21 > 0.45))
					{
						double num22 = (beam.N1.X - htGridLine.X1) * num8 + (beam.N1.Y - htGridLine.Y1) * num9;
						double num23 = (beam.N2.X - htGridLine.X1) * num8 + (beam.N2.Y - htGridLine.Y1) * num9;
						if (!(num22 >= num12))
						{
							num12 = num22;
						}
						if (!(num22 <= num13))
						{
							num13 = num22;
						}
						if (!(num23 >= num12))
						{
							num12 = num23;
						}
						if (!(num23 <= num13))
						{
							num13 = num23;
						}
						if (!(beam.N1.Z >= num14))
						{
							num14 = beam.N1.Z;
						}
						if (!(beam.N2.Z <= num15))
						{
							num15 = beam.N2.Z;
						}
						flag = true;
					}
				}
				if (flag)
				{
					num12 -= 3.0;
					num13 += 1.8;
					num14--;
					num15 += 1.8;
				}
				else
				{
					num12 = -3.0;
					num13 = num7 + 2.0;
					num14 = ((ViewModel.Engine.Levels.Count <= 0) ? (-1.0) : (ViewModel.Engine.Levels.Min((HtLevel l) => l.Elevation) - 1.0));
					num15 = ((ViewModel.Engine.Levels.Count > 0) ? (ViewModel.Engine.Levels.Max((HtLevel l) => l.Elevation) + 1.8) : 10.0);
				}
				if (ViewModel.IsShowForces)
				{
					num14 -= 0.8;
					num15 += 0.8;
				}
				NjmcR8rEbr1 = (num12 + num13) / 2.0;
				Fv9cR55f5uA = (num14 + num15) / 2.0;
				double num24 = Math.Max(2.0, num13 - num12);
				double num25 = Math.Max(2.0, num15 - num14);
				double val = num3 / num24;
				double val2 = num4 / num25;
				QuVcRyaqDjK = Math.Max(12.0, Math.Min(240.0, Math.Min(val, val2)));
				InvalidateVisual();
				return;
			}
		}
		CS_0024_003C_003E8__locals35.mNCG72pV1uB = ViewModel.ActiveStory;
		HtFemEngine engine = ViewModel.Engine;
		CS_0024_003C_003E8__locals35.cKCG7Qb1XXh = double.MaxValue;
		CS_0024_003C_003E8__locals35.AoYG76h0QrA = double.MinValue;
		CS_0024_003C_003E8__locals35.LNJG7rOkKCg = double.MaxValue;
		CS_0024_003C_003E8__locals35.lPRG7X0aVgP = double.MinValue;
		CS_0024_003C_003E8__locals35.bk9G70ZKR2v = false;
		foreach (HtBeam item in engine.Beams.Where((HtBeam bm) => bm.Story == CS_0024_003C_003E8__locals35.mNCG72pV1uB))
		{
			if (item.N1 != null)
			{
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(item.N1.X, item.N1.Y);
			}
			if (item.N2 != null)
			{
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(item.N2.X, item.N2.Y);
			}
		}
		foreach (HtColumn item2 in engine.Columns.Where((HtColumn col) => col.Story == CS_0024_003C_003E8__locals35.mNCG72pV1uB))
		{
			HtNode htNode = item2.NTop ?? item2.NBot;
			if (htNode != null)
			{
				double num26 = item2.Width * 0.5;
				double num27 = item2.Height * 0.5;
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(htNode.X - num26, htNode.Y - num27);
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(htNode.X + num26, htNode.Y + num27);
			}
		}
		foreach (HtSlab item3 in engine.Slabs.Where((HtSlab s) => s.Story == CS_0024_003C_003E8__locals35.mNCG72pV1uB))
		{
			if (item3.Boundary == null || item3.Boundary.Count < 3)
			{
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(item3.X1, item3.Y1);
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(item3.X2, item3.Y2);
				continue;
			}
			foreach (HtVec item4 in item3.Boundary)
			{
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(item4.X, item4.Y);
			}
		}
		if (ViewModel.FoundationEngine != null && (ViewModel.iyyNYL8vejQ(CS_0024_003C_003E8__locals35.mNCG72pV1uB) || CS_0024_003C_003E8__locals35.mNCG72pV1uB == 0))
		{
			foreach (HtPileCapModel pileCap in ViewModel.FoundationEngine.PileCaps)
			{
				foreach (HtVec item5 in pileCap.GetBoundaryPolygon())
				{
					CS_0024_003C_003E8__locals35.R9lG7BoIcaB(item5.X, item5.Y);
				}
			}
			foreach (HtStripFootingModel stripFooting in ViewModel.FoundationEngine.StripFootings)
			{
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(stripFooting.X1, stripFooting.Y1);
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(stripFooting.X2, stripFooting.Y2);
			}
			foreach (IsolatedFootingDesignRow singleFooting in ViewModel.FoundationEngine.SingleFootings)
			{
				double num28 = singleFooting.Lx * 0.5;
				double num29 = singleFooting.Ly * 0.5;
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(singleFooting.X - num28, singleFooting.Y - num29);
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(singleFooting.X + num28, singleFooting.Y + num29);
			}
		}
		if (!CS_0024_003C_003E8__locals35.bk9G70ZKR2v && engine.Grids.Count > 0)
		{
			foreach (HtGridLine grid in engine.Grids)
			{
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(grid.X1, grid.Y1);
				CS_0024_003C_003E8__locals35.R9lG7BoIcaB(grid.X2, grid.Y2);
			}
		}
		if (CS_0024_003C_003E8__locals35.bk9G70ZKR2v && !(CS_0024_003C_003E8__locals35.AoYG76h0QrA - CS_0024_003C_003E8__locals35.cKCG7Qb1XXh <= 0.5) && CS_0024_003C_003E8__locals35.lPRG7X0aVgP - CS_0024_003C_003E8__locals35.LNJG7rOkKCg > 0.5)
		{
			double num30 = 1.6;
			double num31 = CS_0024_003C_003E8__locals35.cKCG7Qb1XXh - num30;
			double num32 = CS_0024_003C_003E8__locals35.AoYG76h0QrA + num30;
			double num33 = CS_0024_003C_003E8__locals35.LNJG7rOkKCg - num30;
			double num34 = CS_0024_003C_003E8__locals35.lPRG7X0aVgP + num30;
			cjlcRKhAc6e = new Point((num31 + num32) / 2.0, (num33 + num34) / 2.0);
			double num35 = Math.Max(2.0, num32 - num31);
			double num36 = Math.Max(2.0, num34 - num33);
			double val3 = num3 / num35;
			double val4 = num4 / num36;
			QuVcRyaqDjK = Math.Max(18.0, Math.Min(250.0, Math.Min(val3, val4)));
		}
		else
		{
			QuVcRyaqDjK = 35.0;
		}
		InvalidateVisual();
	}

	public Int32Rect rFdcZvYcEDl()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb6: Unknown result type (might be due to invalid IL or missing references)
		double zImG77aiq8T = ((ActualWidth <= 0.0) ? 1600.0 : ActualWidth);
		double h = ((ActualHeight <= 0.0) ? 1000.0 : ActualHeight);
		int num = Math.Max(100, (int)zImG77aiq8T);
		int num2 = Math.Max(100, (int)h);
		if (ViewModel?.Engine == null)
		{
			return new Int32Rect(0, 0, num, num2);
		}
		double b41G7S6KmRm = double.MaxValue;
		double cOHG7WpCAfx = double.MinValue;
		double TLCG78fqeLg = double.MaxValue;
		double rZBG75cL9A4 = double.MinValue;
		bool YBQG7uJ2Epi = false;
		if (ViewModel.IsViewTabElevActive)
		{
			HtGridLine htGridLine = ViewModel.SelectedElevationGrid ?? ViewModel.Engine.Grids.FirstOrDefault();
			if (htGridLine != null)
			{
				double num3 = htGridLine.X2 - htGridLine.X1;
				double num4 = htGridLine.Y2 - htGridLine.Y1;
				double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
				if (!(num5 >= 0.001))
				{
					num5 = 1.0;
					num3 = 1.0;
					num4 = 0.0;
				}
				double num6 = num3 / num5;
				double num7 = num4 / num5;
				double num8 = 0.0 - num7;
				double num9 = num6;
				foreach (HtColumn column in ViewModel.Engine.Columns)
				{
					if (column.NBot != null && column.NTop != null)
					{
						double num10 = Math.Abs((column.NBot.X - htGridLine.X1) * num8 + (column.NBot.Y - htGridLine.Y1) * num9);
						double num11 = Math.Abs((column.NTop.X - htGridLine.X1) * num8 + (column.NTop.Y - htGridLine.Y1) * num9);
						if (!(num10 > 0.45) && !(num11 > 0.45))
						{
							double double_ = (column.NBot.X - htGridLine.X1) * num6 + (column.NBot.Y - htGridLine.Y1) * num7;
							double double_2 = (column.NTop.X - htGridLine.X1) * num6 + (column.NTop.Y - htGridLine.Y1) * num7;
							Point val = LslcPzVfEDZ(double_, column.NBot.Z);
							Point val2 = LslcPzVfEDZ(double_2, column.NTop.Z);
							Kq3cPpjCPhl(val.X, val.Y);
							Kq3cPpjCPhl(val2.X, val2.Y);
						}
					}
				}
				foreach (HtBeam beam in ViewModel.Engine.Beams)
				{
					if (beam.N1 != null && beam.N2 != null)
					{
						double num12 = Math.Abs((beam.N1.X - htGridLine.X1) * num8 + (beam.N1.Y - htGridLine.Y1) * num9);
						double num13 = Math.Abs((beam.N2.X - htGridLine.X1) * num8 + (beam.N2.Y - htGridLine.Y1) * num9);
						if (!(num12 > 0.45) && !(num13 > 0.45))
						{
							double double_3 = (beam.N1.X - htGridLine.X1) * num6 + (beam.N1.Y - htGridLine.Y1) * num7;
							double double_4 = (beam.N2.X - htGridLine.X1) * num6 + (beam.N2.Y - htGridLine.Y1) * num7;
							Point val3 = LslcPzVfEDZ(double_3, beam.N1.Z);
							Point val4 = LslcPzVfEDZ(double_4, beam.N2.Z);
							Kq3cPpjCPhl(val3.X, val3.Y);
							Kq3cPpjCPhl(val4.X, val4.Y);
						}
					}
				}
				if (ViewModel.Engine.Levels.Count > 0)
				{
					foreach (HtLevel level in ViewModel.Engine.Levels)
					{
						Point val5 = LslcPzVfEDZ(-3.2, level.Elevation);
						Point val6 = LslcPzVfEDZ(num5 + 1.5, level.Elevation);
						Kq3cPpjCPhl(val5.X, val5.Y);
						Kq3cPpjCPhl(val6.X, val6.Y);
					}
					double num14 = ViewModel.Engine.Levels.Max((HtLevel l) => l.Elevation);
					Point val7 = LslcPzVfEDZ(num5 / 2.0, num14 + 1.4);
					Kq3cPpjCPhl(val7.X, val7.Y);
					double num15 = ViewModel.Engine.Levels.Min((HtLevel l) => l.Elevation);
					Point val8 = LslcPzVfEDZ(num5 / 2.0, num15 - 0.8);
					Kq3cPpjCPhl(val8.X, val8.Y);
				}
			}
		}
		else
		{
			_003C_003Ec__DisplayClass37_1 CS_0024_003C_003E8__locals39 = new _003C_003Ec__DisplayClass37_1();
			CS_0024_003C_003E8__locals39.ld4G7Fkd8Ur = ViewModel.ActiveStory;
			HtFemEngine engine = ViewModel.Engine;
			CS_0024_003C_003E8__locals39.pOIG7EsQLKa = double.MaxValue;
			CS_0024_003C_003E8__locals39.W1IG74pXIoA = double.MinValue;
			CS_0024_003C_003E8__locals39.hELG7okMhEx = double.MaxValue;
			CS_0024_003C_003E8__locals39.N3WG7kvAMeo = double.MinValue;
			CS_0024_003C_003E8__locals39.Q5lG7ANgrI5 = false;
			foreach (HtBeam item in engine.Beams.Where((HtBeam bm) => bm.Story == CS_0024_003C_003E8__locals39.ld4G7Fkd8Ur))
			{
				if (item.N1 != null)
				{
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(item.N1.X, item.N1.Y);
				}
				if (item.N2 != null)
				{
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(item.N2.X, item.N2.Y);
				}
			}
			if (engine.PhysicalBeams.Count > 0)
			{
				foreach (HtPhysicalBeamDto item2 in engine.PhysicalBeams.Where((HtPhysicalBeamDto b) => b.Story == CS_0024_003C_003E8__locals39.ld4G7Fkd8Ur))
				{
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(item2.X1, item2.Y1);
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(item2.X2, item2.Y2);
				}
			}
			foreach (HtColumn item3 in engine.Columns.Where((HtColumn col) => col.Story == CS_0024_003C_003E8__locals39.ld4G7Fkd8Ur))
			{
				HtNode htNode = item3.NTop ?? item3.NBot;
				if (htNode != null)
				{
					double num16 = Math.Max(item3.Width, 0.2) * 0.5;
					double num17 = Math.Max(item3.Height, 0.2) * 0.5;
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(htNode.X - num16, htNode.Y - num17);
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(htNode.X + num16, htNode.Y + num17);
				}
			}
			foreach (HtSlab item4 in engine.Slabs.Where((HtSlab s) => s.Story == CS_0024_003C_003E8__locals39.ld4G7Fkd8Ur))
			{
				if (item4.Boundary == null || item4.Boundary.Count < 3)
				{
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(item4.X1, item4.Y1);
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(item4.X2, item4.Y2);
					continue;
				}
				foreach (HtVec item5 in item4.Boundary)
				{
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(item5.X, item5.Y);
				}
			}
			if (ViewModel.FoundationEngine != null && (ViewModel.iyyNYL8vejQ(CS_0024_003C_003E8__locals39.ld4G7Fkd8Ur) || CS_0024_003C_003E8__locals39.ld4G7Fkd8Ur == 0))
			{
				foreach (HtPileCapModel pileCap in ViewModel.FoundationEngine.PileCaps)
				{
					foreach (HtVec item6 in pileCap.GetBoundaryPolygon())
					{
						CS_0024_003C_003E8__locals39.xRyG7ONhvee(item6.X, item6.Y);
					}
				}
				foreach (HtStripFootingModel stripFooting in ViewModel.FoundationEngine.StripFootings)
				{
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(stripFooting.X1, stripFooting.Y1);
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(stripFooting.X2, stripFooting.Y2);
				}
				foreach (IsolatedFootingDesignRow singleFooting in ViewModel.FoundationEngine.SingleFootings)
				{
					double num18 = singleFooting.Lx * 0.5;
					double num19 = singleFooting.Ly * 0.5;
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(singleFooting.X - num18, singleFooting.Y - num19);
					CS_0024_003C_003E8__locals39.xRyG7ONhvee(singleFooting.X + num18, singleFooting.Y + num19);
				}
			}
			if (!CS_0024_003C_003E8__locals39.Q5lG7ANgrI5)
			{
				if (engine.Grids.Count > 0)
				{
					foreach (HtGridLine grid in engine.Grids)
					{
						LuMcPt29klu(grid.X1, grid.Y1);
						LuMcPt29klu(grid.X2, grid.Y2);
					}
				}
			}
			else
			{
				CS_0024_003C_003E8__locals39.pOIG7EsQLKa -= 1.2;
				CS_0024_003C_003E8__locals39.W1IG74pXIoA += 1.2;
				CS_0024_003C_003E8__locals39.hELG7okMhEx -= 1.2;
				CS_0024_003C_003E8__locals39.N3WG7kvAMeo += 1.2;
				Point val9 = MSIcZwI8Jmu(CS_0024_003C_003E8__locals39.pOIG7EsQLKa, CS_0024_003C_003E8__locals39.N3WG7kvAMeo);
				Point val10 = MSIcZwI8Jmu(CS_0024_003C_003E8__locals39.W1IG74pXIoA, CS_0024_003C_003E8__locals39.N3WG7kvAMeo);
				Point val11 = MSIcZwI8Jmu(CS_0024_003C_003E8__locals39.pOIG7EsQLKa, CS_0024_003C_003E8__locals39.hELG7okMhEx);
				Point val12 = MSIcZwI8Jmu(CS_0024_003C_003E8__locals39.W1IG74pXIoA, CS_0024_003C_003E8__locals39.hELG7okMhEx);
				b41G7S6KmRm = Math.Min(Math.Min(val9.X, val10.X), Math.Min(val11.X, val12.X));
				cOHG7WpCAfx = Math.Max(Math.Max(val9.X, val10.X), Math.Max(val11.X, val12.X));
				TLCG78fqeLg = Math.Min(Math.Min(val9.Y, val10.Y), Math.Min(val11.Y, val12.Y));
				rZBG75cL9A4 = Math.Max(Math.Max(val9.Y, val10.Y), Math.Max(val11.Y, val12.Y));
				YBQG7uJ2Epi = true;
			}
		}
		if (YBQG7uJ2Epi)
		{
			double num20 = 25.0;
			int num21 = Math.Max(0, (int)Math.Floor(b41G7S6KmRm - num20));
			int num22 = Math.Max(0, (int)Math.Floor(TLCG78fqeLg - num20));
			int num23 = Math.Min(num, (int)Math.Ceiling(cOHG7WpCAfx + num20));
			int num24 = Math.Min(num2, (int)Math.Ceiling(rZBG75cL9A4 + num20));
			int num25 = num23 - num21;
			int num26 = num24 - num22;
			if (num25 < 100 || num26 < 100)
			{
				return new Int32Rect(0, 0, num, num2);
			}
			return new Int32Rect(num21, num22, num25, num26);
		}
		return new Int32Rect(0, 0, num, num2);
		void Kq3cPpjCPhl(double num27, double num28)
		{
			if (!double.IsNaN(num27) && !double.IsNaN(num28) && !double.IsInfinity(num27) && !double.IsInfinity(num28))
			{
				if (!(num27 >= b41G7S6KmRm))
				{
					b41G7S6KmRm = num27;
				}
				if (!(num27 <= cOHG7WpCAfx))
				{
					cOHG7WpCAfx = num27;
				}
				if (!(num28 >= TLCG78fqeLg))
				{
					TLCG78fqeLg = num28;
				}
				if (num28 > rZBG75cL9A4)
				{
					rZBG75cL9A4 = num28;
				}
				YBQG7uJ2Epi = true;
			}
		}
		Point LslcPzVfEDZ(double num30, double num32)
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			double num27 = zImG77aiq8T / 2.0;
			double num28 = h / 2.0;
			double num29 = num27 + (num30 - NjmcR8rEbr1) * QuVcRyaqDjK + XuZcRSju3Dc;
			double num31 = num28 - (num32 - Fv9cR55f5uA) * QuVcRyaqDjK + BSVcRW6rTB9;
			return new Point(num29, num31);
		}
		void LuMcPt29klu(double double_5, double double_6)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			Point val13 = MSIcZwI8Jmu(double_5, double_6);
			Kq3cPpjCPhl(val13.X, val13.Y);
		}
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e24: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0831: Unknown result type (might be due to invalid IL or missing references)
		//IL_0972: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0981: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		if (e.ChangedButton == MouseButton.Middle || (e.ChangedButton == MouseButton.Left && Keyboard.IsKeyDown((Key)18)))
		{
			FfdcRu1DfDY = true;
			F2jcR1UsvVH = e.GetPosition(this);
			CaptureMouse();
			Cursor = Cursors.Hand;
			return;
		}
		Point position;
		Point val;
		object obj;
		if (e.ChangedButton == MouseButton.Left)
		{
			position = e.GetPosition(this);
			(double, double) tuple = BvGcZQsTiyP(position);
			double item = tuple.Item1;
			double item2 = tuple.Item2;
			val = (Point)((tsKcRALKHDA != null) ? tsKcRALKHDA.ModelPt : new Point(item, item2));
			HTAnalysisViewModel viewModel = ViewModel;
			if (viewModel == null)
			{
				obj = null;
			}
			else
			{
				obj = viewModel.ActiveTool;
				if (obj != null)
				{
					goto IL_0517;
				}
			}
			obj = "select";
			goto IL_0517;
		}
		if (e.ChangedButton != MouseButton.Right)
		{
			return;
		}
		Point position2 = e.GetPosition(this);
		BeamSupportNode beamSupportNode2 = iQ2cRE6P0Mq;
		if (beamSupportNode2 == null && ViewModel?.SelectedBeamChainMappingGroup?.Nodes != null)
		{
			foreach (BeamSupportNode node in ViewModel.SelectedBeamChainMappingGroup.Nodes)
			{
				double num = position2.X - node.ScreenX;
				double num2 = position2.Y - node.ScreenY;
				if (!(num * num + num2 * num2 > 169.0))
				{
					beamSupportNode2 = node;
					break;
				}
			}
		}
		if (beamSupportNode2 == null || ViewModel == null)
		{
			if (!Ex7cRFULvMe.HasValue && BE7cRtOKFJv.Count <= 0 && !OgccRgNwABD.HasValue)
			{
				HTAnalysisViewModel viewModel2 = ViewModel;
				if (viewModel2 == null || !viewModel2.IsDrawingTieBeam)
				{
					HTAnalysisViewModel viewModel3 = ViewModel;
					if ((viewModel3 == null || !viewModel3.IsAligningCapEdge) && (ViewModel?.ActiveTool == null || !(ViewModel.ActiveTool != "select")))
					{
						eZicZy4bvY5(e.GetPosition(this));
						e.Handled = true;
						return;
					}
				}
			}
			Ia7cZPBAHsZ();
			if (ViewModel != null)
			{
				if (ViewModel.IsAligningCapEdge)
				{
					ViewModel.CancelAlignCapEdgeCommand?.Execute(null);
				}
				ViewModel.HRcNpYRu5AL();
			}
			InvalidateVisual();
			e.Handled = true;
		}
		else
		{
			mxxcZBFRm23(position2, beamSupportNode2);
			e.Handled = true;
		}
		return;
		IL_0144:
		string text;
		bool flag = ViewModel != null && (ViewModel.IsModule8Foundation || ViewModel.IsModule10SingleFooting || ViewModel.IsDockTabFoundationActive || ViewModel.IsDrawingTieBeam || text == "drawTieBeam");
		int num3;
		if (num3 != 0)
		{
			PENcPQFWp8B(Ex7cRFULvMe.Value, val);
		}
		else if (flag)
		{
			M7FcPwOeVKC(Ex7cRFULvMe.Value, val);
		}
		else
		{
			AddBeam(Ex7cRFULvMe.Value, val);
		}
		if (!(ViewModel?.BeamDrawSubMode == "Continuous"))
		{
			Ex7cRFULvMe = null;
			vMmcRYD9Vib = null;
		}
		else
		{
			Ex7cRFULvMe = val;
			vMmcRYD9Vib = MSIcZwI8Jmu(val.X, val.Y);
		}
		InvalidateVisual();
		return;
		IL_0517:
		text = (string)obj;
		HTAnalysisViewModel viewModel4 = ViewModel;
		if ((viewModel4 == null || !viewModel4.IsColumnToolActive) && !(text == "quickColumn"))
		{
			HTAnalysisViewModel viewModel5 = ViewModel;
			if (viewModel5 == null || !viewModel5.IsBeamToolActive)
			{
				switch (text)
				{
				case "drawBeam":
				case "quickBeam":
				case "drawTieBeam":
					break;
				default:
				{
					HTAnalysisViewModel viewModel6 = ViewModel;
					if ((viewModel6 != null && viewModel6.IsDrawingTieBeam) || text == "drawStripFooting")
					{
						break;
					}
					HTAnalysisViewModel viewModel7 = ViewModel;
					if (viewModel7 != null && viewModel7.IsDrawingStripFooting)
					{
						break;
					}
					HTAnalysisViewModel viewModel8 = ViewModel;
					Point val2;
					if (viewModel8 == null || !viewModel8.IsSlabToolActive)
					{
						switch (text)
						{
						case "support":
							hS8cPWSRYon(val);
							InvalidateVisual();
							return;
						case "release":
							o3ecP8JKL3H(val);
							InvalidateVisual();
							return;
						case "drawSlab":
						case "quickSlab":
						case "drawOpening":
							break;
						case "loadShell":
							uf3cZraQgNc(position);
							if (ViewModel?.SelectedSlab != null)
							{
								ViewModel.StatusMessage = $"Da gan tai dien p={ViewModel.ShellAreaLoadValue:F1} kN/m2 len {ViewModel.SelectedSlab.Name}";
							}
							InvalidateVisual();
							return;
						default:
							Mq1cRohIKee = position;
							sU1cRkcOJPM = position;
							mlxcR4VhY5S = false;
							CaptureMouse();
							return;
						case "drawStrip":
							if (OgccRgNwABD.HasValue)
							{
								val2 = OgccRgNwABD.Value;
								double x = val2.X;
								val2 = OgccRgNwABD.Value;
								double y = val2.Y;
								double x2 = val.X;
								double y2 = val.Y;
								double num4 = Math.Abs(x2 - x);
								double num5 = Math.Abs(y2 - y);
								if (!(num4 < 0.05) || num5 >= 0.05)
								{
									ViewModel?.y1dhwPJkOZZ("Ve dai Strip");
									string text2 = ((num4 < num5) ? "B" : "A");
									int story = ViewModel?.ActiveStory ?? 1;
									HTAnalysisViewModel viewModel9 = ViewModel;
									int num6 = ((viewModel9 == null || viewModel9.Engine.DesignStrips.Count <= 0) ? 1 : (ViewModel.Engine.DesignStrips.Max((SlabDesignStrip s) => s.Id) + 1));
									SlabDesignStrip slabDesignStrip = new SlabDesignStrip
									{
										Id = num6,
										Name = $"{((text2 == "A") ? "CSA" : "CSB")}{num6}",
										Story = story,
										Layer = text2,
										StripType = "Column",
										StartX = Math.Min(x, x2),
										StartY = ((text2 == "A") ? ((y + y2) / 2.0) : Math.Min(y, y2)),
										EndX = Math.Max(x, x2),
										EndY = ((text2 == "A") ? ((y + y2) / 2.0) : Math.Max(y, y2)),
										WidthLeft = 0.5,
										WidthRight = 0.5
									};
									ViewModel?.Engine.DesignStrips.Add(slabDesignStrip);
									ViewModel?.Engine.Fe4N5Ir7p9o(slabDesignStrip);
									if (ViewModel != null)
									{
										ViewModel.StatusMessage = $"Da tao dai {slabDesignStrip.Name} ({text2}, L={Math.Max(num4, num5):F2}m, w=1.0m)";
									}
									OgccRgNwABD = null;
									InvalidateVisual();
								}
							}
							else
							{
								OgccRgNwABD = val;
								if (ViewModel != null)
								{
									ViewModel.StatusMessage = $"Strip P1: ({val.X:F2}, {val.Y:F2}). Click diem P2 de hoan tat...";
								}
								InvalidateVisual();
							}
							return;
						case "loadFrame":
							uf3cZraQgNc(position);
							if (ViewModel?.SelectedBeam != null)
							{
								ViewModel.SelectedBeam.QWall = ViewModel.FrameLoadValue;
								ViewModel.StatusMessage = $"Da gan tai q={ViewModel.FrameLoadValue:F1} kN/m len {ViewModel.SelectedBeam.Name}";
							}
							InvalidateVisual();
							return;
						case "drawWall":
							if (!Ex7cRFULvMe.HasValue)
							{
								Ex7cRFULvMe = val;
								vMmcRYD9Vib = position;
								InvalidateVisual();
							}
							else
							{
								AddBeam(Ex7cRFULvMe.Value, val);
								Ex7cRFULvMe = null;
								vMmcRYD9Vib = null;
								InvalidateVisual();
							}
							return;
						}
					}
					HTAnalysisViewModel viewModel10 = ViewModel;
					if ((viewModel10 != null && viewModel10.IsSlabQuickBayMode) || text == "quickSlab")
					{
						iVxcPSbmJYu(val);
						InvalidateVisual();
						return;
					}
					HTAnalysisViewModel viewModel11 = ViewModel;
					if ((viewModel11 == null || !viewModel11.IsSlabOpeningMode) && !(text == "drawOpening"))
					{
						HTAnalysisViewModel viewModel12 = ViewModel;
						if (viewModel12 == null || !viewModel12.IsSlabArcMode)
						{
							HTAnalysisViewModel viewModel13 = ViewModel;
							if (viewModel13 == null || !viewModel13.IsSlabCircleMode)
							{
								HTAnalysisViewModel viewModel14 = ViewModel;
								if (viewModel14 == null || !viewModel14.IsSlabPolygonMode)
								{
									if (Ex7cRFULvMe.HasValue)
									{
										Point value = Ex7cRFULvMe.Value;
										Point val3 = val;
										if (!(Math.Abs(value.X - val3.X) <= 0.05) && Math.Abs(value.Y - val3.Y) > 0.05)
										{
											List<Point> list_ = new List<Point>
											{
												new Point(value.X, value.Y),
												new Point(val3.X, value.Y),
												new Point(val3.X, val3.Y),
												new Point(value.X, val3.Y)
											};
											MNTcPfLuEUm(list_);
										}
										Ex7cRFULvMe = null;
										vMmcRYD9Vib = null;
										InvalidateVisual();
									}
									else
									{
										Ex7cRFULvMe = val;
										vMmcRYD9Vib = position;
										InvalidateVisual();
									}
									return;
								}
								Vector val4;
								double num7;
								if (BE7cRtOKFJv.Count > 0)
								{
									val4 = BE7cRtOKFJv[0] - val;
									num7 = val4.Length;
								}
								else
								{
									num7 = 999.0;
								}
								double num8 = num7;
								double num9;
								if (BE7cRtOKFJv.Count > 0)
								{
									val2 = BE7cRtOKFJv[0];
									double x3 = val2.X;
									val2 = BE7cRtOKFJv[0];
									val4 = MSIcZwI8Jmu(x3, val2.Y) - position;
									num9 = val4.Length;
								}
								else
								{
									num9 = 999.0;
								}
								double num10 = num9;
								if ((e.ClickCount != 2 || BE7cRtOKFJv.Count < 3) && (BE7cRtOKFJv.Count < 3 || (!(num8 < 0.5) && !(num10 < 18.0))))
								{
									BE7cRtOKFJv.Add(val);
								}
								else
								{
									MNTcPfLuEUm(BE7cRtOKFJv);
									BE7cRtOKFJv.Clear();
								}
								InvalidateVisual();
							}
							else if (rJ0cRdD3bwW.HasValue)
							{
								KaCcP0PIFWa(rJ0cRdD3bwW.Value, val, ViewModel.ArcSlabSegments);
								rJ0cRdD3bwW = null;
								InvalidateVisual();
							}
							else
							{
								rJ0cRdD3bwW = val;
								InvalidateVisual();
							}
						}
						else if (!rJ0cRdD3bwW.HasValue)
						{
							rJ0cRdD3bwW = val;
							InvalidateVisual();
						}
						else if (QS4cRpv5mUW.HasValue)
						{
							sSMcPXXwjO3(rJ0cRdD3bwW.Value, QS4cRpv5mUW.Value, val, ViewModel.ArcSlabSegments);
							rJ0cRdD3bwW = null;
							QS4cRpv5mUW = null;
							InvalidateVisual();
						}
						else
						{
							QS4cRpv5mUW = val;
							InvalidateVisual();
						}
					}
					else if (!Ex7cRFULvMe.HasValue)
					{
						Ex7cRFULvMe = val;
						vMmcRYD9Vib = position;
						InvalidateVisual();
					}
					else
					{
						yTKcPIyX0EM(Ex7cRFULvMe.Value, val);
						Ex7cRFULvMe = null;
						vMmcRYD9Vib = null;
						InvalidateVisual();
					}
					return;
				}
				}
			}
			HTAnalysisViewModel viewModel15 = ViewModel;
			if (viewModel15 == null || !viewModel15.IsBeamSweepGridsMode)
			{
				HTAnalysisViewModel viewModel16 = ViewModel;
				if ((viewModel16 == null || !viewModel16.IsBeamQuickBayMode) && !(text == "quickBeam"))
				{
					HTAnalysisViewModel viewModel17 = ViewModel;
					if (viewModel17 == null || !viewModel17.IsBeamArcMode)
					{
						if (Ex7cRFULvMe.HasValue)
						{
							if (!(text == "drawStripFooting"))
							{
								HTAnalysisViewModel viewModel18 = ViewModel;
								if (viewModel18 == null || !viewModel18.IsDrawingStripFooting)
								{
									num3 = ((ViewModel != null && ViewModel.IsModule9StripFooting && !ViewModel.IsDrawingTieBeam) ? 1 : 0);
									goto IL_0144;
								}
							}
							num3 = 1;
							goto IL_0144;
						}
						Ex7cRFULvMe = val;
						vMmcRYD9Vib = position;
						InvalidateVisual();
						return;
					}
					if (rJ0cRdD3bwW.HasValue)
					{
						if (!QS4cRpv5mUW.HasValue)
						{
							QS4cRpv5mUW = val;
							InvalidateVisual();
							return;
						}
						uX5cPrU3SOL(rJ0cRdD3bwW.Value, QS4cRpv5mUW.Value, val, ViewModel.ArcBeamSegments);
						rJ0cRdD3bwW = null;
						QS4cRpv5mUW = null;
						InvalidateVisual();
					}
					else
					{
						rJ0cRdD3bwW = val;
						InvalidateVisual();
					}
					return;
				}
				sw2cPyKOQjl(val);
				InvalidateVisual();
				return;
			}
			Mq1cRohIKee = position;
			sU1cRkcOJPM = position;
			mlxcR4VhY5S = true;
			CaptureMouse();
			InvalidateVisual();
			return;
		}
		HTAnalysisViewModel viewModel19 = ViewModel;
		if (viewModel19 != null && viewModel19.IsColumnSweepGridsMode)
		{
			Mq1cRohIKee = position;
			sU1cRkcOJPM = position;
			mlxcR4VhY5S = true;
			CaptureMouse();
			InvalidateVisual();
		}
		else
		{
			RX6cP2Va9u5(val);
			InvalidateVisual();
		}
	}

	private void mxxcZBFRm23(Point point_2, BeamSupportNode beamSupportNode_1)
	{
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null && !beamSupportNode_1.IsLocked)
		{
			ContextMenu contextMenu = new ContextMenu
			{
				Background = new SolidColorBrush(Color.FromRgb(15, 23, 42)),
				BorderBrush = new SolidColorBrush(Color.FromRgb(51, 65, 85)),
				Foreground = new SolidColorBrush(Color.FromRgb(241, 245, 249))
			};
			MenuItem newItem = new MenuItem
			{
				Header = $"Nút {beamSupportNode_1.Name} ({beamSupportNode_1.PositionM:F2} m)",
				IsEnabled = false,
				FontWeight = FontWeights.Bold,
				Foreground = new SolidColorBrush(Color.FromRgb(56, 189, 248))
			};
			contextMenu.Items.Add(newItem);
			contextMenu.Items.Add(new Separator());
			bool flag = beamSupportNode_1.Role == "SUPPORT";
			MenuItem menuItem = new MenuItem
			{
				Header = ((!flag) ? "    " : "✓  ") + "Gối đỡ (G)",
				FontWeight = (flag ? FontWeights.Bold : FontWeights.Normal),
				Foreground = (flag ? new SolidColorBrush(Color.FromRgb(248, 113, 113)) : new SolidColorBrush(Color.FromRgb(241, 245, 249)))
			};
			menuItem.Click += (object sender, RoutedEventArgs e) =>
			{
				ViewModel.k1GNteQ14O7(beamSupportNode_1, "SUPPORT");
			};
			contextMenu.Items.Add(menuItem);
			bool flag2 = beamSupportNode_1.Role == "SECONDARY";
			MenuItem menuItem2 = new MenuItem
			{
				Header = (flag2 ? "✓  " : "    ") + "Dầm phụ (P)",
				FontWeight = ((!flag2) ? FontWeights.Normal : FontWeights.Bold),
				Foreground = ((!flag2) ? new SolidColorBrush(Color.FromRgb(241, 245, 249)) : new SolidColorBrush(Color.FromRgb(52, 211, 153)))
			};
			menuItem2.Click += (object sender, RoutedEventArgs e) =>
			{
				ViewModel.k1GNteQ14O7(beamSupportNode_1, "SECONDARY");
			};
			contextMenu.Items.Add(menuItem2);
			bool flag3 = beamSupportNode_1.Role == "PLANTING_COLUMN";
			MenuItem menuItem3 = new MenuItem
			{
				Header = ((!flag3) ? "    " : "✓  ") + "Cột cấy (T)",
				FontWeight = ((!flag3) ? FontWeights.Normal : FontWeights.Bold),
				Foreground = (flag3 ? new SolidColorBrush(Color.FromRgb(251, 191, 36)) : new SolidColorBrush(Color.FromRgb(241, 245, 249)))
			};
			menuItem3.Click += (object sender, RoutedEventArgs e) =>
			{
				ViewModel.k1GNteQ14O7(beamSupportNode_1, "PLANTING_COLUMN");
			};
			contextMenu.Items.Add(menuItem3);
			bool flag4 = beamSupportNode_1.Role == "DELETED";
			MenuItem menuItem4 = new MenuItem
			{
				Header = ((!flag4) ? "    " : "✓  ") + "Xóa liên kết (X)",
				FontWeight = ((!flag4) ? FontWeights.Normal : FontWeights.Bold),
				Foreground = ((!flag4) ? new SolidColorBrush(Color.FromRgb(241, 245, 249)) : new SolidColorBrush(Color.FromRgb(148, 163, 184)))
			};
			menuItem4.Click += (object sender, RoutedEventArgs e) =>
			{
				ViewModel.k1GNteQ14O7(beamSupportNode_1, "DELETED");
			};
			contextMenu.Items.Add(menuItem4);
			contextMenu.Items.Add(new Separator());
			MenuItem menuItem5 = new MenuItem
			{
				Header = "    Khôi phục mặc định"
			};
			menuItem5.Click += (object sender, RoutedEventArgs e) =>
			{
				ViewModel.k1GNteQ14O7(beamSupportNode_1, "DEFAULT");
			};
			contextMenu.Items.Add(menuItem5);
			contextMenu.PlacementTarget = this;
			contextMenu.PlacementRectangle = new Rect(point_2.X, point_2.Y, 1.0, 1.0);
			contextMenu.IsOpen = true;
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
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Invalid comparison between Unknown and I4
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Invalid comparison between Unknown and I4
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Invalid comparison between Unknown and I4
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Invalid comparison between Unknown and I4
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if ((Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2)
		{
			if ((int)e.Key == 69)
			{
				HTAnalysisViewModel viewModel = ViewModel;
				if (viewModel != null && viewModel.UndoCommand?.CanExecute(null) == true)
				{
					ViewModel.UndoCommand.Execute(null);
					InvalidateVisual();
					e.Handled = true;
					return;
				}
			}
			else if ((int)e.Key == 68)
			{
				HTAnalysisViewModel viewModel2 = ViewModel;
				if (viewModel2 != null && viewModel2.RedoCommand?.CanExecute(null) == true)
				{
					ViewModel.RedoCommand.Execute(null);
					InvalidateVisual();
					e.Handled = true;
					return;
				}
			}
		}
		if ((int)e.Key != 13)
		{
			if ((int)e.Key == 6 || (int)e.Key == 18)
			{
				if (!(ViewModel?.ActiveTool == "drawSlab"))
				{
					HTAnalysisViewModel viewModel3 = ViewModel;
					if (viewModel3 == null || !viewModel3.IsSlabPolygonMode)
					{
						return;
					}
				}
				if (BE7cRtOKFJv.Count >= 3)
				{
					MNTcPfLuEUm(BE7cRtOKFJv);
					BE7cRtOKFJv.Clear();
					InvalidateVisual();
					e.Handled = true;
				}
				return;
			}
			if ((int)e.Key != 32 && (int)e.Key != 2)
			{
				return;
			}
			HTAnalysisViewModel viewModel4 = ViewModel;
			if (viewModel4 == null || !viewModel4.IsModule8Foundation)
			{
				HTAnalysisViewModel viewModel5 = ViewModel;
				if (viewModel5 == null || !viewModel5.IsModule9StripFooting)
				{
					HTAnalysisViewModel viewModel6 = ViewModel;
					if (viewModel6 == null || !viewModel6.IsModule10SingleFooting)
					{
						goto IL_00c9;
					}
				}
			}
			if (ViewModel.FoundationEngine != null && (ViewModel.FoundationEngine.HasSelectedPileCap || ViewModel.FoundationEngine.HasSelectedTieBeam || ViewModel.FoundationEngine.HasSelectedSingleFooting))
			{
				ICommand deleteSelectedFoundationElementCommand = ViewModel.DeleteSelectedFoundationElementCommand;
				if (deleteSelectedFoundationElementCommand != null && deleteSelectedFoundationElementCommand.CanExecute(null))
				{
					ViewModel.DeleteSelectedFoundationElementCommand.Execute(null);
					InvalidateVisual();
					e.Handled = true;
				}
				return;
			}
			goto IL_00c9;
		}
		HTAnalysisViewModel viewModel7 = ViewModel;
		if (viewModel7 == null || !viewModel7.IsAligningCapEdge)
		{
			Ia7cZPBAHsZ();
			if (ViewModel != null)
			{
				ViewModel.HRcNpYRu5AL();
			}
			InvalidateVisual();
			e.Handled = true;
		}
		else
		{
			ViewModel.CancelAlignCapEdgeCommand?.Execute(null);
			InvalidateVisual();
			e.Handled = true;
		}
		return;
		IL_00c9:
		HTAnalysisViewModel viewModel8 = ViewModel;
		if (viewModel8 != null && viewModel8.DeleteSelectedElementCommand?.CanExecute(null) == true)
		{
			ViewModel.DeleteSelectedElementCommand.Execute(null);
			InvalidateVisual();
			e.Handled = true;
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		QlncRakvqtW = e.GetPosition(this);
		if (FfdcRu1DfDY)
		{
			Point position = e.GetPosition(this);
			XuZcRSju3Dc += position.X - F2jcR1UsvVH.X;
			BSVcRW6rTB9 += position.Y - F2jcR1UsvVH.Y;
			F2jcR1UsvVH = position;
			InvalidateVisual();
			return;
		}
		if (Mq1cRohIKee.HasValue)
		{
			Point position2 = e.GetPosition(this);
			if (!mlxcR4VhY5S)
			{
				Vector val = position2 - Mq1cRohIKee.Value;
				if (!(val.Length <= 4.0))
				{
					mlxcR4VhY5S = true;
				}
			}
			if (mlxcR4VhY5S)
			{
				sU1cRkcOJPM = position2;
				InvalidateVisual();
			}
		}
		SnapPoint snapPoint2 = tsKcRALKHDA;
		tsKcRALKHDA = i1mcPB2L8ju(QlncRakvqtW);
		if (!Ex7cRFULvMe.HasValue && BE7cRtOKFJv.Count <= 0 && !OgccRgNwABD.HasValue && tsKcRALKHDA == null && snapPoint2 == null && !mlxcR4VhY5S)
		{
			HTAnalysisViewModel viewModel = ViewModel;
			if (viewModel == null || !viewModel.IsDrawingTieBeam || ViewModel.FirstCapForTieBeam == null)
			{
				HTAnalysisViewModel viewModel2 = ViewModel;
				if ((viewModel2 == null || !viewModel2.IsAligningCapEdge) && !(ViewModel?.ActiveTool == "quickColumn"))
				{
					goto IL_0164;
				}
			}
		}
		InvalidateVisual();
		goto IL_0164;
		IL_0164:
		Point position3 = e.GetPosition(this);
		(double, double) tuple = BvGcZQsTiyP(position3);
		double pZuGOlWYIvk = tuple.Item1;
		double jYDGOMje1BE = tuple.Item2;
		int KPsGOePb6bu = ViewModel?.ActiveStory ?? 1;
		bool num = ViewModel != null && (ViewModel.IsModule8Foundation || ViewModel.IsModule9StripFooting || ViewModel.IsModule10SingleFooting || ViewModel.IsDockTabFoundationActive);
		FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2 = ViewModel?.FoundationEngine;
		if (!num || tJ0Ku2NvcgRpSI7lxVT2 == null || !tJ0Ku2NvcgRpSI7lxVT2.IsSolved || tJ0Ku2NvcgRpSI7lxVT2.CapMeshQuads.Count <= 0)
		{
			if (ViewModel == null || !ViewModel.IsShowForces || !ViewModel.DisplayMode.StartsWith("shell") || ViewModel.IsViewTabElevActive)
			{
				if (ViewModel == null || !ViewModel.IsShowNodes)
				{
					if (m5KcR7WJRD2.HasValue)
					{
						m5KcR7WJRD2 = null;
						RdCcRO3fowg = null;
						InvalidateVisual();
					}
				}
				else
				{
					if (m5KcR7WJRD2.HasValue)
					{
						m5KcR7WJRD2 = null;
						RdCcRO3fowg = null;
						InvalidateVisual();
					}
					double IOMGONAdAZn = ViewModel.Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == KPsGOePb6bu)?.Elevation ?? double.NaN;
					HtNode htNode = ViewModel.Engine.Nodes.FirstOrDefault((HtNode n) => (n.Story == KPsGOePb6bu || (!double.IsNaN(IOMGONAdAZn) && Math.Abs(n.Z - IOMGONAdAZn) < 0.5)) && !(Math.Abs(n.X - pZuGOlWYIvk) >= 0.35) && Math.Abs(n.Y - jYDGOMje1BE) < 0.35);
					if (htNode == null)
					{
						ToolTip = null;
					}
					else
					{
						ToolTip = $"Nut #{htNode.Id} — X: {htNode.X:F2}m, Y: {htNode.Y:F2}m, Z: {htNode.Z:F2}m";
					}
				}
			}
			else
			{
				List<HtShellQuad> list = ViewModel.Engine.ShellMesh.Where((HtShellQuad q) => q.Story == KPsGOePb6bu && kvFcPsUpxVv(q)).ToList();
				string displayMode = ViewModel.DisplayMode;
				HtShellQuad htShellQuad = null;
				double num2 = 0.0;
				foreach (HtShellQuad item in list)
				{
					double num3 = Math.Min(item.P1.X, Math.Min(item.P2.X, Math.Min(item.P3.X, item.P4.X)));
					double num4 = Math.Max(item.P1.X, Math.Max(item.P2.X, Math.Max(item.P3.X, item.P4.X)));
					double num5 = Math.Min(item.P1.Y, Math.Min(item.P2.Y, Math.Min(item.P3.Y, item.P4.Y)));
					double num6 = Math.Max(item.P1.Y, Math.Max(item.P2.Y, Math.Max(item.P3.Y, item.P4.Y)));
					if (!(pZuGOlWYIvk < num3 - 0.02) && !(pZuGOlWYIvk > num4 + 0.02) && !(jYDGOMje1BE < num5 - 0.02) && jYDGOMje1BE <= num6 + 0.02)
					{
						double double_ = ((FiRcRqBFUsK != null && FiRcRqBFUsK.TryGetValue(p8NcRVQgoJ9(item.P1.X, item.P1.Y), out var value)) ? value : item.GetCornerValue(displayMode, 0));
						double double_2 = ((FiRcRqBFUsK != null && FiRcRqBFUsK.TryGetValue(p8NcRVQgoJ9(item.P2.X, item.P2.Y), out var value2)) ? value2 : item.GetCornerValue(displayMode, 1));
						double double_3 = ((FiRcRqBFUsK != null && FiRcRqBFUsK.TryGetValue(p8NcRVQgoJ9(item.P3.X, item.P3.Y), out var value3)) ? value3 : item.GetCornerValue(displayMode, 2));
						double double_4 = ((FiRcRqBFUsK != null && FiRcRqBFUsK.TryGetValue(p8NcRVQgoJ9(item.P4.X, item.P4.Y), out var value4)) ? value4 : item.GetCornerValue(displayMode, 3));
						if (HQjcPLBL5nN(pZuGOlWYIvk, jYDGOMje1BE, item.P1.X, item.P1.Y, double_, item.P2.X, item.P2.Y, double_2, item.P3.X, item.P3.Y, double_3, item.P4.X, item.P4.Y, double_4, out var double_5))
						{
							htShellQuad = item;
							num2 = double_5;
							break;
						}
					}
				}
				if (htShellQuad != null)
				{
					double num7 = num2;
					string value5 = displayMode switch
					{
						"shellUz" => "Uz (Do vong)", 
						"shellMxy" => "Mxy (Xoan)", 
						"shellMyy" => "Myy (Uon Y)", 
						"shellMxx" => "Mxx (Uon X)", 
						_ => displayMode, 
					};
					string value6 = ((displayMode == "shellUz") ? "mm" : "kNm/m");
					string value7 = ((num7 <= 0.0) ? "" : "+");
					m5KcR7WJRD2 = position3;
					RdCcRO3fowg = $"{value5}: {value7}{num7:F2} {value6}\nX: {pZuGOlWYIvk:F2}m, Y: {jYDGOMje1BE:F2}m";
					ViewModel.StatusMessage = $"Toa do: X = {pZuGOlWYIvk:F2}m, Y = {jYDGOMje1BE:F2}m • {value5} = {value7}{num7:F2} {value6}";
					InvalidateVisual();
				}
				else if (m5KcR7WJRD2.HasValue)
				{
					m5KcR7WJRD2 = null;
					RdCcRO3fowg = null;
					InvalidateVisual();
				}
			}
		}
		else
		{
			HtShellQuad Ol9GOm09eGc = null;
			foreach (HtShellQuad capMeshQuad in tJ0Ku2NvcgRpSI7lxVT2.CapMeshQuads)
			{
				double num8 = Math.Min(capMeshQuad.P1.X, Math.Min(capMeshQuad.P2.X, Math.Min(capMeshQuad.P3.X, capMeshQuad.P4.X)));
				double num9 = Math.Max(capMeshQuad.P1.X, Math.Max(capMeshQuad.P2.X, Math.Max(capMeshQuad.P3.X, capMeshQuad.P4.X)));
				double num10 = Math.Min(capMeshQuad.P1.Y, Math.Min(capMeshQuad.P2.Y, Math.Min(capMeshQuad.P3.Y, capMeshQuad.P4.Y)));
				double num11 = Math.Max(capMeshQuad.P1.Y, Math.Max(capMeshQuad.P2.Y, Math.Max(capMeshQuad.P3.Y, capMeshQuad.P4.Y)));
				if (pZuGOlWYIvk >= num8 - 0.05 && pZuGOlWYIvk <= num9 + 0.05 && jYDGOMje1BE >= num10 - 0.05 && jYDGOMje1BE <= num11 + 0.05)
				{
					double num12 = (capMeshQuad.P2.X - capMeshQuad.P1.X) * (jYDGOMje1BE - capMeshQuad.P1.Y) - (capMeshQuad.P2.Y - capMeshQuad.P1.Y) * (pZuGOlWYIvk - capMeshQuad.P1.X);
					double num13 = (capMeshQuad.P3.X - capMeshQuad.P2.X) * (jYDGOMje1BE - capMeshQuad.P2.Y) - (capMeshQuad.P3.Y - capMeshQuad.P2.Y) * (pZuGOlWYIvk - capMeshQuad.P2.X);
					double num14 = (capMeshQuad.P4.X - capMeshQuad.P3.X) * (jYDGOMje1BE - capMeshQuad.P3.Y) - (capMeshQuad.P4.Y - capMeshQuad.P3.Y) * (pZuGOlWYIvk - capMeshQuad.P3.X);
					double num15 = (capMeshQuad.P1.X - capMeshQuad.P4.X) * (jYDGOMje1BE - capMeshQuad.P4.Y) - (capMeshQuad.P1.Y - capMeshQuad.P4.Y) * (pZuGOlWYIvk - capMeshQuad.P4.X);
					if ((num12 >= -1E-06 && num13 >= -1E-06 && num14 >= -1E-06 && !(num15 < -1E-06)) || (num12 <= 1E-06 && num13 <= 1E-06 && num14 <= 1E-06 && num15 <= 1E-06))
					{
						Ol9GOm09eGc = capMeshQuad;
						break;
					}
				}
			}
			if (Ol9GOm09eGc != null)
			{
				HtPileCapModel htPileCapModel = tJ0Ku2NvcgRpSI7lxVT2.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == Ol9GOm09eGc.CapId);
				HtStripFootingModel htStripFootingModel = tJ0Ku2NvcgRpSI7lxVT2.StripFootings.FirstOrDefault((HtStripFootingModel s) => 5000 + s.Id == Ol9GOm09eGc.CapId);
				string value8;
				if (htPileCapModel != null)
				{
					value8 = htPileCapModel.Name + " (" + htPileCapModel.ColumnName + ")";
				}
				else
				{
					value8 = ((htStripFootingModel == null) ? "Đài móng" : ("MÓNG BĂNG: " + htStripFootingModel.Name));
				}
				double value9 = ((Ol9GOm09eGc.Cz <= 0.0) ? 30000.0 : Ol9GOm09eGc.Cz) * (Math.Abs(Ol9GOm09eGc.Uz) / 1000.0);
				m5KcR7WJRD2 = position3;
				RdCcRO3fowg = $"{value8}\nσ (Nền): {value9:F1} kPa\nMxx: {Ol9GOm09eGc.Mxx:+0.0;-0.0;0.0} kNm/m\nMyy: {Ol9GOm09eGc.Myy:+0.0;-0.0;0.0} kNm/m\nMxy: {Ol9GOm09eGc.Mxy:+0.0;-0.0;0.0} kNm/m\nUz: {Ol9GOm09eGc.Uz:F2} mm\nX: {pZuGOlWYIvk:F2}m, Y: {jYDGOMje1BE:F2}m";
				ViewModel.StatusMessage = $"{value8} • σ={value9:F1} kPa | Mxx={Ol9GOm09eGc.Mxx:F1}, Myy={Ol9GOm09eGc.Myy:F1} kNm/m | Uz={Ol9GOm09eGc.Uz:F2}mm";
				InvalidateVisual();
			}
			else if (m5KcR7WJRD2.HasValue)
			{
				m5KcR7WJRD2 = null;
				RdCcRO3fowg = null;
				InvalidateVisual();
			}
		}
		BeamSupportNode beamSupportNode2 = null;
		if (ViewModel?.SelectedBeamChainMappingGroup?.Nodes != null)
		{
			foreach (BeamSupportNode node in ViewModel.SelectedBeamChainMappingGroup.Nodes)
			{
				double num16 = position3.X - node.ScreenX;
				double num17 = position3.Y - node.ScreenY;
				if (!(num16 * num16 + num17 * num17 > 144.0))
				{
					beamSupportNode2 = node;
					break;
				}
			}
		}
		if (beamSupportNode2 != iQ2cRE6P0Mq)
		{
			iQ2cRE6P0Mq = beamSupportNode2;
			if (iQ2cRE6P0Mq != null)
			{
				Cursor = Cursors.Hand;
				string text = iQ2cRE6P0Mq.Role switch
				{
					"SUPPORT" => "Gối đỡ (G)", 
					"SECONDARY" => "Dầm phụ (P)", 
					"PLANTING_COLUMN" => "Cột cấy (T)", 
					"DELETED" => "Đã xóa liên kết (X)", 
					_ => iQ2cRE6P0Mq.Role, 
				};
				ToolTip = iQ2cRE6P0Mq.Name + " (" + text + ")\nNhấp chuột phải để đổi vai trò";
			}
			else
			{
				Cursor = Cursors.Arrow;
			}
			InvalidateVisual();
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		tsKcRALKHDA = null;
		if (m5KcR7WJRD2.HasValue)
		{
			m5KcR7WJRD2 = null;
			RdCcRO3fowg = null;
		}
		if (iQ2cRE6P0Mq != null)
		{
			iQ2cRE6P0Mq = null;
		}
		InvalidateVisual();
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseUp(e);
		if (FfdcRu1DfDY && (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Left))
		{
			FfdcRu1DfDY = false;
			ReleaseMouseCapture();
			Cursor = Cursors.Arrow;
		}
		if (e.ChangedButton != MouseButton.Left || !Mq1cRohIKee.HasValue)
		{
			return;
		}
		Point position = e.GetPosition(this);
		ReleaseMouseCapture();
		if (mlxcR4VhY5S)
		{
			Point value = Mq1cRohIKee.Value;
			double num = Math.Min(value.X, sU1cRkcOJPM.X);
			value = Mq1cRohIKee.Value;
			double num2 = Math.Max(value.X, sU1cRkcOJPM.X);
			value = Mq1cRohIKee.Value;
			double num3 = Math.Min(value.Y, sU1cRkcOJPM.Y);
			value = Mq1cRohIKee.Value;
			double num4 = Math.Max(value.Y, sU1cRkcOJPM.Y);
			(double, double) tuple = BvGcZQsTiyP(new Point(num, num3));
			double item = tuple.Item1;
			double item2 = tuple.Item2;
			(double, double) tuple2 = BvGcZQsTiyP(new Point(num2, num4));
			double item3 = tuple2.Item1;
			double item4 = tuple2.Item2;
			double double_ = Math.Min(item, item3);
			double double_2 = Math.Max(item, item3);
			double double_3 = Math.Min(item2, item4);
			double double_4 = Math.Max(item2, item4);
			double x = sU1cRkcOJPM.X;
			value = Mq1cRohIKee.Value;
			bool bool_ = x >= value.X;
			if (ViewModel == null || !ViewModel.IsColumnToolActive || !ViewModel.IsColumnSweepGridsMode)
			{
				if (ViewModel == null || !ViewModel.IsBeamToolActive || !ViewModel.IsBeamSweepGridsMode)
				{
					if (ViewModel != null && (ViewModel.ActiveTool == "select" || ViewModel.IsSelectActive))
					{
						bool bool_2 = Keyboard.IsKeyDown((Key)116) || Keyboard.IsKeyDown((Key)117) || Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119);
						eIVcZXxfOL3(double_, double_2, double_3, double_4, bool_, bool_2);
					}
				}
				else
				{
					V0EcZfh6Gcn(double_, double_2, double_3, double_4);
				}
			}
			else
			{
				n1LcZ2iv3p1(double_, double_2, double_3, double_4);
			}
			mlxcR4VhY5S = false;
			Mq1cRohIKee = null;
			InvalidateVisual();
		}
		else
		{
			Mq1cRohIKee = null;
			mlxcR4VhY5S = false;
			uf3cZraQgNc(position);
			InvalidateVisual();
		}
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseWheel(e);
		Point position = e.GetPosition(this);
		double num = ((e.Delta <= 0) ? 0.87 : 1.15);
		double num2 = Math.Max(5.0, Math.Min(300.0, QuVcRyaqDjK * num));
		double num3 = ActualWidth / 2.0;
		double num4 = ActualHeight / 2.0;
		double num5 = position.X - num3 - XuZcRSju3Dc;
		double num6 = position.Y - num4 - BSVcRW6rTB9;
		XuZcRSju3Dc -= num5 * (num2 / QuVcRyaqDjK - 1.0);
		BSVcRW6rTB9 -= num6 * (num2 / QuVcRyaqDjK - 1.0);
		QuVcRyaqDjK = num2;
		InvalidateVisual();
		e.Handled = true;
	}

	public void FJicZGNUgaQ()
	{
		cjlcRKhAc6e = null;
		InvalidateVisual();
	}

	private (double, double) tEDcZhmekrZ()
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0665: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null)
		{
			HtFemEngine engine = ViewModel.Engine;
			if (engine != null)
			{
				Point value;
				if (!cjlcRKhAc6e.HasValue)
				{
					if (engine.Grids == null || engine.Grids.Count <= 0)
					{
						if (engine.PhysicalBeams != null && engine.PhysicalBeams.Count > 0)
						{
							List<HtPhysicalBeamDto> list = engine.PhysicalBeams.Where((HtPhysicalBeamDto htPhysicalBeamDto_0) => htPhysicalBeamDto_0.Story == ViewModel.ActiveStory).ToList();
							if (list.Count > 0)
							{
								double num = list.Min((HtPhysicalBeamDto b) => Math.Min(b.X1, b.X2));
								double num2 = list.Max((HtPhysicalBeamDto b) => Math.Max(b.X1, b.X2));
								double num3 = list.Min((HtPhysicalBeamDto b) => Math.Min(b.Y1, b.Y2));
								return new ValueTuple<double, double>(item2: (num3 + list.Max((HtPhysicalBeamDto b) => Math.Max(b.Y1, b.Y2))) / 2.0, item1: (num + num2) / 2.0);
							}
						}
						if (ViewModel.BeamChainMappingGroups != null && ViewModel.BeamChainMappingGroups.Count > 0)
						{
							List<BeamChainMatchRow> list2 = ViewModel.BeamChainMappingGroups.Where((BeamChainMatchRow beamChainMatchRow_0) =>
							{
								if (beamChainMatchRow_0.StoryIndex == ViewModel.ActiveStory)
								{
									return true;
								}
								return beamChainMatchRow_0.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW && tEVBk5Gb89e7Wet6HiBW.Story == ViewModel.ActiveStory;
							}).ToList();
							if (list2.Count > 0)
							{
								double num4 = list2.Min((BeamChainMatchRow g) => Math.Min(g.X1, g.X2));
								double num5 = list2.Max((BeamChainMatchRow g) => Math.Max(g.X1, g.X2));
								double num6 = list2.Min((BeamChainMatchRow g) => Math.Min(g.Y1, g.Y2));
								return new ValueTuple<double, double>(item2: (num6 + list2.Max((BeamChainMatchRow g) => Math.Max(g.Y1, g.Y2))) / 2.0, item1: (num4 + num5) / 2.0);
							}
						}
						if (!cjlcRKhAc6e.HasValue)
						{
							List<HtBeam> list3 = engine.Beams.Where((HtBeam htBeam_0) => htBeam_0.Story == ViewModel.ActiveStory).ToList();
							if (list3.Count <= 0)
							{
								if (engine.Nodes.Count <= 0)
								{
									return (7.375, 1.64);
								}
								double num7 = engine.Nodes.Min((HtNode n) => n.X);
								double num8 = engine.Nodes.Max((HtNode n) => n.X);
								double num9 = engine.Nodes.Min((HtNode n) => n.Y);
								double num10 = engine.Nodes.Max((HtNode n) => n.Y);
								cjlcRKhAc6e = new Point((num7 + num8) / 2.0, (num9 + num10) / 2.0);
								value = cjlcRKhAc6e.Value;
								double x = value.X;
								value = cjlcRKhAc6e.Value;
								return (x, value.Y);
							}
							double num11 = list3.Min((HtBeam b) => Math.Min(b.N1?.X ?? 0.0, b.N2?.X ?? 0.0));
							double num12 = list3.Max((HtBeam b) => Math.Max(b.N1?.X ?? 0.0, b.N2?.X ?? 0.0));
							double num13 = list3.Min((HtBeam b) => Math.Min(b.N1?.Y ?? 0.0, b.N2?.Y ?? 0.0));
							double num14 = list3.Max((HtBeam b) => Math.Max(b.N1?.Y ?? 0.0, b.N2?.Y ?? 0.0));
							cjlcRKhAc6e = new Point((num11 + num12) / 2.0, (num13 + num14) / 2.0);
							value = cjlcRKhAc6e.Value;
							double x2 = value.X;
							value = cjlcRKhAc6e.Value;
							return (x2, value.Y);
						}
						value = cjlcRKhAc6e.Value;
						double x3 = value.X;
						value = cjlcRKhAc6e.Value;
						return (x3, value.Y);
					}
					double num15 = engine.Grids.Min((HtGridLine g) => Math.Min(g.X1, g.X2));
					double num16 = engine.Grids.Max((HtGridLine g) => Math.Max(g.X1, g.X2));
					double num17 = engine.Grids.Min((HtGridLine g) => Math.Min(g.Y1, g.Y2));
					return new ValueTuple<double, double>(item2: (num17 + engine.Grids.Max((HtGridLine g) => Math.Max(g.Y1, g.Y2))) / 2.0, item1: (num15 + num16) / 2.0);
				}
				value = cjlcRKhAc6e.Value;
				double x4 = value.X;
				value = cjlcRKhAc6e.Value;
				return (x4, value.Y);
			}
			return (7.375, 1.64);
		}
		return (7.375, 1.64);
	}

	private Point MSIcZwI8Jmu(double double_4, double double_5)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		(double, double) tuple = tEDcZhmekrZ();
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		double num = ActualWidth / 2.0 + (double_4 - item) * QuVcRyaqDjK + XuZcRSju3Dc;
		double num2 = ActualHeight / 2.0 - (double_5 - item2) * QuVcRyaqDjK + BSVcRW6rTB9;
		return new Point(num, num2);
	}

	private (double, double) BvGcZQsTiyP(Point point_2)
	{
		(double, double) tuple = tEDcZhmekrZ();
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		double item3 = (point_2.X - ActualWidth / 2.0 - XuZcRSju3Dc) / QuVcRyaqDjK + item;
		double item4 = (0.0 - (point_2.Y - ActualHeight / 2.0 - BSVcRW6rTB9)) / QuVcRyaqDjK + item2;
		return (item3, item4);
	}

	private static double q3GcZ6iVJ5q(Point point_2, Point point_3, Point point_4)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		double num = point_4.X - point_3.X;
		double num2 = point_4.Y - point_3.Y;
		double num3 = num * num + num2 * num2;
		Vector val2;
		if (num3 >= 1E-08)
		{
			double num4 = Math.Max(0.0, Math.Min(1.0, ((point_2.X - point_3.X) * num + (point_2.Y - point_3.Y) * num2) / num3));
			Point val = new Point(point_3.X + num4 * num, point_3.Y + num4 * num2);
			val2 = point_2 - val;
			return val2.Length;
		}
		val2 = point_2 - point_3;
		return val2.Length;
	}

	private void uf3cZraQgNc(Point point_2)
	{
		//IL_27ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04da: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2662: Unknown result type (might be due to invalid IL or missing references)
		//IL_2667: Unknown result type (might be due to invalid IL or missing references)
		//IL_2678: Unknown result type (might be due to invalid IL or missing references)
		//IL_267d: Unknown result type (might be due to invalid IL or missing references)
		//IL_267f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2680: Unknown result type (might be due to invalid IL or missing references)
		//IL_2682: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b15: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b54: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b57: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_140d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1412: Unknown result type (might be due to invalid IL or missing references)
		//IL_1414: Unknown result type (might be due to invalid IL or missing references)
		//IL_1415: Unknown result type (might be due to invalid IL or missing references)
		//IL_1417: Unknown result type (might be due to invalid IL or missing references)
		//IL_2427: Unknown result type (might be due to invalid IL or missing references)
		//IL_242c: Unknown result type (might be due to invalid IL or missing references)
		//IL_243d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2442: Unknown result type (might be due to invalid IL or missing references)
		//IL_2444: Unknown result type (might be due to invalid IL or missing references)
		//IL_2445: Unknown result type (might be due to invalid IL or missing references)
		//IL_2447: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a47: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_24ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_24f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_250d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2512: Unknown result type (might be due to invalid IL or missing references)
		//IL_2514: Unknown result type (might be due to invalid IL or missing references)
		//IL_2515: Unknown result type (might be due to invalid IL or missing references)
		//IL_2517: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c25: Unknown result type (might be due to invalid IL or missing references)
		//IL_221b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2220: Unknown result type (might be due to invalid IL or missing references)
		//IL_2227: Unknown result type (might be due to invalid IL or missing references)
		//IL_222c: Unknown result type (might be due to invalid IL or missing references)
		//IL_222e: Unknown result type (might be due to invalid IL or missing references)
		//IL_222f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2231: Unknown result type (might be due to invalid IL or missing references)
		//IL_2284: Unknown result type (might be due to invalid IL or missing references)
		//IL_2289: Unknown result type (might be due to invalid IL or missing references)
		//IL_2290: Unknown result type (might be due to invalid IL or missing references)
		//IL_2295: Unknown result type (might be due to invalid IL or missing references)
		//IL_2297: Unknown result type (might be due to invalid IL or missing references)
		//IL_2298: Unknown result type (might be due to invalid IL or missing references)
		//IL_229a: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_22bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_22c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_22db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_12aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_12af: Unknown result type (might be due to invalid IL or missing references)
		//IL_12be: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_16e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1702: Unknown result type (might be due to invalid IL or missing references)
		//IL_1704: Unknown result type (might be due to invalid IL or missing references)
		//IL_1705: Unknown result type (might be due to invalid IL or missing references)
		//IL_1707: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ba3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ba8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f59: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		bool flag = Keyboard.IsKeyDown((Key)116) || Keyboard.IsKeyDown((Key)117) || Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119);
		double TWXGOT6RMZ8;
		double HKuGO3QcZKj;
		if (ViewModel.IsViewTabElevActive)
		{
			HtGridLine htGridLine = ViewModel.SelectedElevationGrid ?? ViewModel.Engine.Grids.FirstOrDefault();
			if (htGridLine != null)
			{
				double num = htGridLine.X2 - htGridLine.X1;
				double num2 = htGridLine.Y2 - htGridLine.Y1;
				double num3 = Math.Sqrt(num * num + num2 * num2);
				if (!(num3 >= 0.001))
				{
					num3 = 1.0;
					num = 1.0;
					num2 = 0.0;
				}
				double num4 = num / num3;
				double num5 = num2 / num3;
				double num6 = 0.0 - num5;
				double num7 = num4;
				double num8 = ((ViewModel.Engine.Levels.Count <= 0) ? 0.0 : ViewModel.Engine.Levels.Min((HtLevel l) => l.Elevation));
				double num9 = ((ViewModel.Engine.Levels.Count <= 0) ? 6.84 : ViewModel.Engine.Levels.Max((HtLevel l) => l.Elevation));
				TWXGOT6RMZ8 = ((NjmcR8rEbr1 == 0.0) ? (num3 / 2.0) : NjmcR8rEbr1);
				HKuGO3QcZKj = ((Fv9cR55f5uA == 0.0) ? ((num8 + num9) / 2.0) : Fv9cR55f5uA);
				foreach (HtColumn T0OGOPC0rUs in ViewModel.Engine.Columns)
				{
					if (T0OGOPC0rUs.NBot == null || T0OGOPC0rUs.NTop == null)
					{
						continue;
					}
					double num10 = Math.Abs((T0OGOPC0rUs.NBot.X - htGridLine.X1) * num6 + (T0OGOPC0rUs.NBot.Y - htGridLine.Y1) * num7);
					double num11 = Math.Abs((T0OGOPC0rUs.NTop.X - htGridLine.X1) * num6 + (T0OGOPC0rUs.NTop.Y - htGridLine.Y1) * num7);
					if (num10 > 0.35 || num11 > 0.35)
					{
						continue;
					}
					double double_ = (T0OGOPC0rUs.NBot.X - htGridLine.X1) * num4 + (T0OGOPC0rUs.NBot.Y - htGridLine.Y1) * num5;
					double double_2 = (T0OGOPC0rUs.NTop.X - htGridLine.X1) * num4 + (T0OGOPC0rUs.NTop.Y - htGridLine.Y1) * num5;
					Point point_3 = uSmcRUl6ad3(double_, T0OGOPC0rUs.NBot.Z);
					Point point_4 = uSmcRUl6ad3(double_2, T0OGOPC0rUs.NTop.Z);
					double num12 = q3GcZ6iVJ5q(point_2, point_3, point_4);
					double num13 = Math.Max(12.0, T0OGOPC0rUs.Width * QuVcRyaqDjK * 0.5 + 6.0);
					if (num12 > num13)
					{
						continue;
					}
					if (!flag)
					{
						ViewModel.X2KNpkhD3iF();
						ViewModel.SelectedColumn = T0OGOPC0rUs;
						ViewModel.SelectedColumns.Add(T0OGOPC0rUs);
					}
					else if (ViewModel.SelectedColumns.Contains(T0OGOPC0rUs))
					{
						ViewModel.SelectedColumns.Remove(T0OGOPC0rUs);
						if (ViewModel.SelectedColumn == T0OGOPC0rUs)
						{
							ViewModel.SelectedColumn = ViewModel.SelectedColumns.LastOrDefault();
						}
					}
					else
					{
						ViewModel.SelectedColumns.Add(T0OGOPC0rUs);
						ViewModel.SelectedColumn = T0OGOPC0rUs;
					}
					ColumnDesignRow columnDesignRow2 = ViewModel.ColumnRebarResults.FirstOrDefault((ColumnDesignRow r) => r.ElementName == T0OGOPC0rUs.Name || (r.Story == T0OGOPC0rUs.Story && r.ElementName == T0OGOPC0rUs.Name));
					if (columnDesignRow2 != null)
					{
						ViewModel.SelectedColumnRebarResult = columnDesignRow2;
						ViewModel.RequestScrollRebarItem?.Invoke(columnDesignRow2);
					}
					ViewModel.StatusMessage = $"Chon cot {T0OGOPC0rUs.Name} ({T0OGOPC0rUs.SectionDisplay}, H={T0OGOPC0rUs.L:F2}m) tren khung truc {htGridLine.Name}";
					ViewModel.Tn0NpAopxoj();
					InvalidateVisual();
					return;
				}
				foreach (HtBeam b in ViewModel.Engine.Beams)
				{
					if (b.N1 == null || b.N2 == null)
					{
						continue;
					}
					double num14 = Math.Abs((b.N1.X - htGridLine.X1) * num6 + (b.N1.Y - htGridLine.Y1) * num7);
					double num15 = Math.Abs((b.N2.X - htGridLine.X1) * num6 + (b.N2.Y - htGridLine.Y1) * num7);
					if (num14 > 0.35 || num15 > 0.35)
					{
						continue;
					}
					double double_3 = (b.N1.X - htGridLine.X1) * num4 + (b.N1.Y - htGridLine.Y1) * num5;
					double double_4 = (b.N2.X - htGridLine.X1) * num4 + (b.N2.Y - htGridLine.Y1) * num5;
					Point point_5 = uSmcRUl6ad3(double_3, b.N1.Z);
					Point point_6 = uSmcRUl6ad3(double_4, b.N2.Z);
					double num16 = q3GcZ6iVJ5q(point_2, point_5, point_6);
					double num17 = Math.Max(12.0, b.Height * QuVcRyaqDjK * 0.5 + 6.0);
					if (num16 > num17)
					{
						continue;
					}
					if (flag)
					{
						if (!ViewModel.SelectedBeams.Contains(b))
						{
							ViewModel.SelectedBeams.Add(b);
							ViewModel.SelectedBeam = b;
						}
						else
						{
							ViewModel.SelectedBeams.Remove(b);
							if (ViewModel.SelectedBeam == b)
							{
								ViewModel.SelectedBeam = ViewModel.SelectedBeams.LastOrDefault();
							}
						}
					}
					else
					{
						ViewModel.X2KNpkhD3iF();
						ViewModel.SelectedBeam = b;
						ViewModel.SelectedBeams.Add(b);
					}
					BeamDesignRow beamDesignRow2 = ViewModel.BeamRebarResults.FirstOrDefault((BeamDesignRow r) =>
					{
						if (r.ElementName == b.Name)
						{
							return true;
						}
						return r.Story == b.Story && r.ElementName == b.Name;
					});
					if (beamDesignRow2 != null)
					{
						ViewModel.SelectedBeamRebarResult = beamDesignRow2;
						ViewModel.RequestScrollRebarItem?.Invoke(beamDesignRow2);
					}
					ViewModel.StatusMessage = $"Chon dam {b.Name} ({b.SectionDisplay}, L={b.L:F2}m) tren khung truc {htGridLine.Name}";
					ViewModel.Tn0NpAopxoj();
					InvalidateVisual();
					return;
				}
				if (!flag)
				{
					ViewModel.X2KNpkhD3iF();
					ViewModel.Tn0NpAopxoj();
					InvalidateVisual();
				}
				return;
			}
		}
		var (num18, num19) = BvGcZQsTiyP(point_2);
		if (ViewModel.IsModule8Foundation || ViewModel.IsModule9StripFooting || ViewModel.IsModule10SingleFooting || ViewModel.IsDockTabFoundationActive)
		{
			FoundationWorkspace foundationEngine = ViewModel.FoundationEngine;
			if (foundationEngine != null)
			{
				if (ViewModel.IsAligningCapEdge)
				{
					HtPileCapModel htPileCapModel = ViewModel.AlignSelectedCap;
					if (htPileCapModel == null)
					{
						double num20 = 35.0;
						foreach (HtPileCapModel pileCap in foundationEngine.PileCaps)
						{
							List<HtVec> boundaryPolygon = pileCap.GetBoundaryPolygon();
							for (int num21 = 0; num21 < boundaryPolygon.Count; num21++)
							{
								Point point_7 = MSIcZwI8Jmu(boundaryPolygon[num21].X, boundaryPolygon[num21].Y);
								Point point_8 = MSIcZwI8Jmu(boundaryPolygon[(num21 + 1) % boundaryPolygon.Count].X, boundaryPolygon[(num21 + 1) % boundaryPolygon.Count].Y);
								double num22 = q3GcZ6iVJ5q(point_2, point_7, point_8);
								if (!(num22 >= num20))
								{
									num20 = num22;
									htPileCapModel = pileCap;
								}
							}
						}
					}
					if (htPileCapModel == null)
					{
						ViewModel.StatusMessage = "Vui long click chon 1 canh cua dai mong tren Canvas.";
						return;
					}
					if (ViewModel.AlignCapEdgeStep == 1)
					{
						List<HtVec> boundaryPolygon2 = htPileCapModel.GetBoundaryPolygon();
						int num23 = -1;
						double num24 = 40.0;
						for (int num25 = 0; num25 < boundaryPolygon2.Count; num25++)
						{
							HtVec htVec = boundaryPolygon2[num25];
							HtVec htVec2 = boundaryPolygon2[(num25 + 1) % boundaryPolygon2.Count];
							Point point_9 = MSIcZwI8Jmu(htVec.X, htVec.Y);
							Point point_10 = MSIcZwI8Jmu(htVec2.X, htVec2.Y);
							double num26 = q3GcZ6iVJ5q(point_2, point_9, point_10);
							if (num26 < num24)
							{
								num24 = num26;
								num23 = num25;
							}
						}
						if (num23 < 0)
						{
							ViewModel.StatusMessage = "Chua bat trung canh nao cua " + htPileCapModel.Name + ". Vui long click sat mep canh dai hon.";
						}
						else
						{
							HtVec htVec3 = boundaryPolygon2[num23];
							HtVec htVec4 = boundaryPolygon2[(num23 + 1) % boundaryPolygon2.Count];
							ViewModel.AlignSelectedCap = htPileCapModel;
							ViewModel.AlignPickedEdge = $"Canh {num23 + 1}";
							ViewModel.AlignPickedEdgeLine = (htVec3.X, htVec3.Y, htVec4.X, htVec4.Y);
							ViewModel.AlignCapEdgeStep = 2;
							ViewModel.StatusMessage = "Da chon canh cua " + htPileCapModel.Name + ". Buoc 2 - Click vao MEP DAM BIEN hoac DUONG LUOI TRUC de can bang mep (Esc de huy).";
						}
						InvalidateVisual();
						return;
					}
					if (ViewModel.AlignCapEdgeStep == 2)
					{
						double num27 = 45.0;
						double num28 = 0.0;
						bool flag2 = true;
						string value = "";
						foreach (HtTieBeamModel tieBeam in foundationEngine.TieBeams)
						{
							double num29 = tieBeam.X2 - tieBeam.X1;
							double num30 = tieBeam.Y2 - tieBeam.Y1;
							double num31 = Math.Sqrt(num29 * num29 + num30 * num30);
							if (!(num31 < 0.0001))
							{
								bool flag3 = Math.Abs(num29) < Math.Abs(num30);
								double num32 = (0.0 - num30) / num31;
								double num33 = num29 / num31;
								double num34 = tieBeam.Width * 0.5;
								double num35 = tieBeam.X1 + num32 * num34;
								double num36 = tieBeam.Y1 + num33 * num34;
								double num37 = tieBeam.X2 + num32 * num34;
								double num38 = tieBeam.Y2 + num33 * num34;
								Point point_11 = MSIcZwI8Jmu(num35, num36);
								Point point_12 = MSIcZwI8Jmu(num37, num38);
								double num39 = q3GcZ6iVJ5q(point_2, point_11, point_12);
								if (!(num39 >= num27))
								{
									num27 = num39;
									flag2 = flag3;
									num28 = (flag3 ? ((num35 + num37) * 0.5) : ((num36 + num38) * 0.5));
									value = "mep dam " + tieBeam.Name;
								}
								double num40 = tieBeam.X1 - num32 * num34;
								double num41 = tieBeam.Y1 - num33 * num34;
								double num42 = tieBeam.X2 - num32 * num34;
								double num43 = tieBeam.Y2 - num33 * num34;
								Point point_13 = MSIcZwI8Jmu(num40, num41);
								Point point_14 = MSIcZwI8Jmu(num42, num43);
								double num44 = q3GcZ6iVJ5q(point_2, point_13, point_14);
								if (!(num44 >= num27))
								{
									num27 = num44;
									flag2 = flag3;
									num28 = (flag3 ? ((num40 + num42) * 0.5) : ((num41 + num43) * 0.5));
									value = "mep dam " + tieBeam.Name;
								}
								Point point_15 = MSIcZwI8Jmu(tieBeam.X1, tieBeam.Y1);
								Point point_16 = MSIcZwI8Jmu(tieBeam.X2, tieBeam.Y2);
								double num45 = q3GcZ6iVJ5q(point_2, point_15, point_16);
								if (num45 < num27)
								{
									num27 = num45;
									flag2 = flag3;
									num28 = ((!flag3) ? ((tieBeam.Y1 + tieBeam.Y2) * 0.5) : ((tieBeam.X1 + tieBeam.X2) * 0.5));
									value = "tim dam " + tieBeam.Name;
								}
							}
						}
						if (ViewModel.Engine?.Grids != null)
						{
							foreach (HtGridLine grid in ViewModel.Engine.Grids)
							{
								Point point_17 = MSIcZwI8Jmu(grid.X1, grid.Y1);
								Point point_18 = MSIcZwI8Jmu(grid.X2, grid.Y2);
								double num46 = q3GcZ6iVJ5q(point_2, point_17, point_18);
								if (num46 < num27)
								{
									num27 = num46;
									num28 = ((!(flag2 = Math.Abs(grid.X2 - grid.X1) < Math.Abs(grid.Y2 - grid.Y1))) ? ((grid.Y1 + grid.Y2) * 0.5) : ((grid.X1 + grid.X2) * 0.5));
									value = "luoi truc " + grid.Name;
								}
							}
						}
						if (num27 >= 45.0 || !ViewModel.AlignPickedEdgeLine.HasValue)
						{
							ViewModel.StatusMessage = "Khong tim thay mep dam hoac luoi truc gan con tro chuot. Click lai gan hon hoac Esc de huy.";
							InvalidateVisual();
							return;
						}
						(double, double, double, double) value2 = ViewModel.AlignPickedEdgeLine.Value;
						bool flag4 = Math.Abs(value2.Item3 - value2.Item1) < Math.Abs(value2.Item4 - value2.Item2);
						bool flag5 = flag2;
						if (flag4 == flag2)
						{
							flag5 = flag4;
						}
						if (flag5)
						{
							double num47 = (value2.Item1 + value2.Item3) * 0.5;
							double num48 = num28 - num47;
							htPileCapModel.EccentricityX = Math.Round(htPileCapModel.EccentricityX + num48, 4);
						}
						else
						{
							double num49 = (value2.Item2 + value2.Item4) * 0.5;
							double num50 = num28 - num49;
							htPileCapModel.EccentricityY = Math.Round(htPileCapModel.EccentricityY + num50, 4);
						}
						htPileCapModel.RecomputeGeometry();
						htPileCapModel.UpdateConnectedTieBeams(foundationEngine);
						ViewModel.StatusMessage = $"Da can mep {htPileCapModel.Name} theo {value} (ex={htPileCapModel.EccentricityX:F3}m, ey={htPileCapModel.EccentricityY:F3}m). Tiep tuc click chon canh dai khac hoac nhan Esc de thoat.";
						ViewModel.AlignCapEdgeStep = 1;
						ViewModel.AlignSelectedCap = null;
						ViewModel.AlignPickedEdge = null;
						ViewModel.AlignPickedEdgeLine = null;
						InvalidateVisual();
						return;
					}
				}
				HtPileCapModel htPileCapModel2 = null;
				if (!ViewModel.IsModule9StripFooting)
				{
					foreach (HtPileCapModel pileCap2 in foundationEngine.PileCaps)
					{
						Point val = MSIcZwI8Jmu(pileCap2.Cx, pileCap2.Cy);
						double num51 = Math.Max(20.0, pileCap2.Length * QuVcRyaqDjK);
						double num52 = Math.Max(20.0, pileCap2.Width * QuVcRyaqDjK);
						Point val2 = point_2;
						if (!(Math.Abs(pileCap2.AngleDeg) <= 0.01))
						{
							double num53 = (0.0 - pileCap2.AngleDeg) * Math.PI / 180.0;
							double num54 = point_2.X - val.X;
							double num55 = point_2.Y - val.Y;
							val2 = new Point(val.X + num54 * Math.Cos(num53) - num55 * Math.Sin(num53), val.Y + num54 * Math.Sin(num53) + num55 * Math.Cos(num53));
						}
						if (Math.Abs(val2.X - val.X) <= num51 * 0.5 + 4.0 && !(Math.Abs(val2.Y - val.Y) > num52 * 0.5 + 4.0))
						{
							htPileCapModel2 = pileCap2;
							break;
						}
					}
				}
				if (htPileCapModel2 != null)
				{
					if (!ViewModel.IsDrawingTieBeam)
					{
						foundationEngine.SelectedTieBeam = null;
						if (!flag)
						{
							foundationEngine.SelectedPileCaps.Clear();
							foundationEngine.SelectedPileCaps.Add(htPileCapModel2);
							foundationEngine.SelectedPileCap = htPileCapModel2;
						}
						else if (foundationEngine.SelectedPileCaps.Contains(htPileCapModel2))
						{
							foundationEngine.SelectedPileCaps.Remove(htPileCapModel2);
							foundationEngine.SelectedPileCap = foundationEngine.SelectedPileCaps.LastOrDefault();
						}
						else
						{
							foundationEngine.SelectedPileCaps.Add(htPileCapModel2);
							foundationEngine.SelectedPileCap = htPileCapModel2;
						}
						if (foundationEngine.SelectedPileCaps.Count <= 1)
						{
							ViewModel.StatusMessage = $"Chon dai mong {htPileCapModel2.Name} (Cot {htPileCapModel2.ColumnName}, {htPileCapModel2.PileCount} coc, Hd={htPileCapModel2.ThicknessH:F2}m)";
						}
						else
						{
							ViewModel.StatusMessage = $"Da chon {foundationEngine.SelectedPileCaps.Count} dai mong ({string.Join(", ", foundationEngine.SelectedPileCaps.Select((HtPileCapModel c) => c.Name))}).";
						}
					}
					else if (ViewModel.FirstCapForTieBeam != null)
					{
						if (ViewModel.FirstCapForTieBeam != htPileCapModel2)
						{
							HtTieBeamModel htTieBeamModel = FoundationDesignCalculator.n7qNOFv6mGt(foundationEngine, ViewModel.FirstCapForTieBeam, htPileCapModel2, foundationEngine.DefaultBeamWidth, foundationEngine.DefaultBeamHeight);
							if (htTieBeamModel != null)
							{
								foundationEngine.SelectedTieBeam = htTieBeamModel;
								foundationEngine.SelectedPileCap = null;
								ViewModel.StatusMessage = $"Da tao dam mong {htTieBeamModel.Name} ({ViewModel.FirstCapForTieBeam.Name} - {htPileCapModel2.Name}).";
							}
							ViewModel.FirstCapForTieBeam = null;
							ViewModel.IsDrawingTieBeam = false;
						}
					}
					else
					{
						ViewModel.FirstCapForTieBeam = htPileCapModel2;
						ViewModel.StatusMessage = "Da chon " + htPileCapModel2.Name + ". Click chon Dai tiep theo de tao Dam mong (Esc hoac chuot phai de huy)...";
					}
					ViewModel.Tn0NpAopxoj();
					InvalidateVisual();
					return;
				}
				if (!ViewModel.IsDrawingTieBeam)
				{
					HtTieBeamModel htTieBeamModel2 = null;
					foreach (HtTieBeamModel tieBeam2 in foundationEngine.TieBeams)
					{
						Point point_19 = MSIcZwI8Jmu(tieBeam2.X1, tieBeam2.Y1);
						Point point_20 = MSIcZwI8Jmu(tieBeam2.X2, tieBeam2.Y2);
						double num56 = q3GcZ6iVJ5q(point_2, point_19, point_20);
						double num57 = Math.Max(10.0, tieBeam2.Width * QuVcRyaqDjK * 0.5 + 4.0);
						if (!(num56 > num57))
						{
							htTieBeamModel2 = tieBeam2;
							break;
						}
					}
					if (htTieBeamModel2 != null)
					{
						foundationEngine.SelectedTieBeam = htTieBeamModel2;
						foundationEngine.SelectedPileCap = null;
						foundationEngine.SelectedPileCaps.Clear();
						ViewModel.StatusMessage = $"Chon dam mong {htTieBeamModel2.Name} ({htTieBeamModel2.Width:F2}x{htTieBeamModel2.Height:F2}m, L={htTieBeamModel2.Length:F2}m)";
						ViewModel.Tn0NpAopxoj();
						InvalidateVisual();
						return;
					}
				}
				if (ViewModel.IsModule9StripFooting && foundationEngine.StripFootings.Count > 0)
				{
					HtStripFootingModel htStripFootingModel = null;
					foreach (HtStripFootingModel stripFooting in foundationEngine.StripFootings)
					{
						Point point_21 = MSIcZwI8Jmu(stripFooting.X1, stripFooting.Y1);
						Point point_22 = MSIcZwI8Jmu(stripFooting.X2, stripFooting.Y2);
						double num58 = q3GcZ6iVJ5q(point_2, point_21, point_22);
						double num59 = Math.Max(12.0, stripFooting.FlangeWidth * QuVcRyaqDjK * 0.5 + 4.0);
						if (!(num58 > num59))
						{
							htStripFootingModel = stripFooting;
							break;
						}
					}
					if (htStripFootingModel != null)
					{
						if (flag)
						{
							if (!foundationEngine.SelectedStripFootings.Contains(htStripFootingModel))
							{
								foundationEngine.SelectedStripFootings.Add(htStripFootingModel);
								foundationEngine.SelectedStripFooting = htStripFootingModel;
							}
							else
							{
								foundationEngine.SelectedStripFootings.Remove(htStripFootingModel);
								foundationEngine.SelectedStripFooting = foundationEngine.SelectedStripFootings.LastOrDefault();
							}
						}
						else
						{
							foundationEngine.SelectedStripFootings.Clear();
							foundationEngine.SelectedStripFootings.Add(htStripFootingModel);
							foundationEngine.SelectedStripFooting = htStripFootingModel;
						}
						foundationEngine.SelectedPileCap = null;
						foundationEngine.SelectedPileCaps.Clear();
						foundationEngine.SelectedTieBeam = null;
						if (foundationEngine.SelectedStripFootings.Count <= 1)
						{
							ViewModel.StatusMessage = $"Chon dam mong bang {htStripFootingModel.Name} ({htStripFootingModel.AxisName}, bxh={htStripFootingModel.BeamWidth:F2}x{htStripFootingModel.BeamHeight:F2}m, Bcanh={htStripFootingModel.FlangeWidth:F2}m, {htStripFootingModel.EccentricityDisplay})";
						}
						else
						{
							ViewModel.StatusMessage = $"Da chon {foundationEngine.SelectedStripFootings.Count} dam mong bang ({string.Join(", ", foundationEngine.SelectedStripFootings.Select((HtStripFootingModel s) => s.Name))}).";
						}
						ViewModel.Tn0NpAopxoj();
						InvalidateVisual();
						return;
					}
				}
				if ((ViewModel.IsModule10SingleFooting || foundationEngine.SingleFootings.Count > 0) && foundationEngine.SingleFootings.Count > 0)
				{
					IsolatedFootingDesignRow isolatedFootingDesignRow2 = null;
					foreach (IsolatedFootingDesignRow singleFooting in foundationEngine.SingleFootings)
					{
						Point val3 = MSIcZwI8Jmu(singleFooting.X, singleFooting.Y);
						double num60 = singleFooting.Lx * QuVcRyaqDjK * 0.5;
						double num61 = singleFooting.Ly * QuVcRyaqDjK * 0.5;
						Rect val4 = new Rect(val3.X - num60, val3.Y - num61, num60 * 2.0, num61 * 2.0);
						if (val4.Contains(point_2))
						{
							isolatedFootingDesignRow2 = singleFooting;
							break;
						}
					}
					if (isolatedFootingDesignRow2 != null)
					{
						try
						{
							foundationEngine.SelectedSingleFooting = isolatedFootingDesignRow2;
							foundationEngine.SelectedPileCap = null;
							foundationEngine.SelectedPileCaps.Clear();
							foundationEngine.SelectedTieBeam = null;
							foundationEngine.SelectedStripFooting = null;
							foundationEngine.SelectedStripFootings.Clear();
							ViewModel.StatusMessage = $"Chon Mong Don {isolatedFootingDesignRow2.Name} ({isolatedFootingDesignRow2.DimensionDisplay}) - Cot {isolatedFootingDesignRow2.ColumnName}";
							ViewModel.Tn0NpAopxoj();
							InvalidateVisual();
							return;
						}
						catch
						{
							return;
						}
					}
				}
				if (!ViewModel.IsDrawingTieBeam)
				{
					if (!flag)
					{
						foundationEngine.znoNvDXXobd();
					}
					ViewModel.Tn0NpAopxoj();
					InvalidateVisual();
					return;
				}
			}
		}
		if (ViewModel.IsRebarSubTabMappingActive || ViewModel.IsPlanModeRevit || ViewModel.IsPlanModeCombine)
		{
			if (ViewModel.SelectedBeamChainMappingGroup != null)
			{
				BeamChainMatchRow selectedBeamChainMappingGroup = ViewModel.SelectedBeamChainMappingGroup;
				double num62 = ((selectedBeamChainMappingGroup.Spans.Count <= 0) ? 0.0 : selectedBeamChainMappingGroup.Spans.Sum((BeamSpanMatchRow s) => s.SpanLengthM));
				foreach (BeamSupportNode node in selectedBeamChainMappingGroup.Nodes)
				{
					if (!node.IsLocked)
					{
						double num63 = 0.0;
						double num64 = 0.0;
						if (num62 <= 0.001)
						{
							num63 = selectedBeamChainMappingGroup.X1;
							num64 = selectedBeamChainMappingGroup.Y1;
						}
						else
						{
							double num65 = Math.Max(0.0, Math.Min(1.0, node.PositionM / num62));
							num63 = selectedBeamChainMappingGroup.X1 + num65 * (selectedBeamChainMappingGroup.X2 - selectedBeamChainMappingGroup.X1);
							num64 = selectedBeamChainMappingGroup.Y1 + num65 * (selectedBeamChainMappingGroup.Y2 - selectedBeamChainMappingGroup.Y1);
						}
						Point val5 = MSIcZwI8Jmu(num63, num64);
						Vector val6 = point_2 - val5;
						if (!(val6.Length > 16.0))
						{
							ViewModel.qsjNtiOL6Pt(node);
							InvalidateVisual();
							return;
						}
					}
				}
			}
			if (ViewModel.BeamChainMappingGroups.Count <= 0)
			{
				if (ViewModel.BeamSpanMappingResults.Count > 0)
				{
					foreach (BeamSpanMatchRow beamSpanMappingResult in ViewModel.BeamSpanMappingResults)
					{
						Point point_23 = MSIcZwI8Jmu(beamSpanMappingResult.X1, beamSpanMappingResult.Y1);
						Point point_24 = MSIcZwI8Jmu(beamSpanMappingResult.X2, beamSpanMappingResult.Y2);
						if (!(q3GcZ6iVJ5q(point_2, point_23, point_24) > 14.0))
						{
							ViewModel.SelectedBeamSpanMappingResult = beamSpanMappingResult;
							ViewModel.RequestScrollRebarItem?.Invoke(beamSpanMappingResult);
							InvalidateVisual();
							return;
						}
					}
				}
			}
			else
			{
				foreach (BeamChainMatchRow beamChainMappingGroup in ViewModel.BeamChainMappingGroups)
				{
					if ((beamChainMappingGroup.StoryIndex >= 0 && beamChainMappingGroup.StoryIndex != ViewModel.ActiveStory) || (beamChainMappingGroup.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW && tEVBk5Gb89e7Wet6HiBW.Story != ViewModel.ActiveStory))
					{
						continue;
					}
					foreach (BeamSpanMatchRow span in beamChainMappingGroup.Spans)
					{
						Point point_25 = MSIcZwI8Jmu(span.X1, span.Y1);
						Point point_26 = MSIcZwI8Jmu(span.X2, span.Y2);
						if (!(q3GcZ6iVJ5q(point_2, point_25, point_26) > 14.0))
						{
							ViewModel.SelectedBeamChainMappingGroup = beamChainMappingGroup;
							ViewModel.SelectedBeamSpanMappingResult = span;
							ViewModel.RequestScrollRebarItem?.Invoke(span);
							InvalidateVisual();
							return;
						}
					}
				}
			}
			if (ViewModel.Engine.PhysicalBeams.Count > 0)
			{
				int NBmGODmdCoT = ViewModel.ActiveStory;
				foreach (HtPhysicalBeamDto I1GGOBPmZ8h in ViewModel.Engine.PhysicalBeams.Where((HtPhysicalBeamDto htPhysicalBeamDto) => htPhysicalBeamDto.Story == NBmGODmdCoT).ToList())
				{
					Point point_27 = MSIcZwI8Jmu(I1GGOBPmZ8h.X1, I1GGOBPmZ8h.Y1);
					Point point_28 = MSIcZwI8Jmu(I1GGOBPmZ8h.X2, I1GGOBPmZ8h.Y2);
					double num66 = q3GcZ6iVJ5q(point_2, point_27, point_28);
					double num67 = Math.Max(I1GGOBPmZ8h.Width * 0.5 * QuVcRyaqDjK, 12.0);
					if (num66 > num67)
					{
						continue;
					}
					BeamChainMatchRow beamChainMatchRow2 = ViewModel.BeamChainMappingGroups.FirstOrDefault((BeamChainMatchRow g) => (!string.IsNullOrEmpty(I1GGOBPmZ8h.Mark) && (g.ChainName == I1GGOBPmZ8h.Mark || g.ChainName.StartsWith(I1GGOBPmZ8h.Mark + " "))) || g.Spans.Any((BeamSpanMatchRow s) =>
					{
						if (s.RevitElementId == I1GGOBPmZ8h.Id)
						{
							return true;
						}
						return !(Math.Abs(s.X1 - I1GGOBPmZ8h.X1) >= 0.2) && Math.Abs(s.Y1 - I1GGOBPmZ8h.Y1) < 0.2;
					}));
					if (beamChainMatchRow2 != null)
					{
						ViewModel.SelectedBeamChainMappingGroup = beamChainMatchRow2;
						InvalidateVisual();
						return;
					}
				}
			}
		}
		if (ViewModel.IsShowDesignStrips || (ViewModel.Engine.DesignStrips != null && ViewModel.Engine.DesignStrips.Count > 0))
		{
			foreach (SlabDesignStrip zqQGOw45hj3 in ViewModel.Engine.DesignStrips.Where((SlabDesignStrip slabDesignStrip_0) => slabDesignStrip_0.Story == ViewModel.ActiveStory).ToList())
			{
				Point point_29 = MSIcZwI8Jmu(zqQGOw45hj3.StartX, zqQGOw45hj3.StartY);
				Point point_30 = MSIcZwI8Jmu(zqQGOw45hj3.EndX, zqQGOw45hj3.EndY);
				double num68 = q3GcZ6iVJ5q(point_2, point_29, point_30);
				double num69 = Math.Max(12.0, (zqQGOw45hj3.WidthLeft + zqQGOw45hj3.WidthRight) * QuVcRyaqDjK * 0.5);
				if (!(num68 > num69))
				{
					ViewModel.SelectedDesignStrip = zqQGOw45hj3;
					SlabStripDesignResult slabStripDesignResult = ViewModel.SlabRebarResults.FirstOrDefault((SlabStripDesignResult r) => r.StripName.Equals(zqQGOw45hj3.Name, StringComparison.OrdinalIgnoreCase));
					if (slabStripDesignResult != null)
					{
						ViewModel.SelectedSlabRebarResult = slabStripDesignResult;
					}
					ViewModel.pbnNd3CEjmU();
					InvalidateVisual();
					return;
				}
			}
		}
		List<HtColumn> list = ViewModel.Engine.Columns.Where((HtColumn htColumn_0) => htColumn_0.Story == ViewModel.ActiveStory).ToList();
		if (list.Count == 0)
		{
			HtLevel aN9GO6OFQg2 = ViewModel.Engine.Levels.FirstOrDefault((HtLevel htLevel_0) => htLevel_0.StoryIndex == ViewModel.ActiveStory);
			if (aN9GO6OFQg2 != null)
			{
				list = ViewModel.Engine.Columns.Where((HtColumn c) => c.NBot != null && Math.Abs(c.NBot.Z - aN9GO6OFQg2.Elevation) < 0.2).ToList();
			}
		}
		foreach (HtColumn item in list)
		{
			HtNode htNode = ((item.Story == ViewModel.ActiveStory && item.NTop != null) ? item.NTop : (item.NBot ?? item.NTop));
			if (htNode == null)
			{
				continue;
			}
			Point val7 = MSIcZwI8Jmu(htNode.X, htNode.Y);
			double num70 = Math.Max(16.0, item.Width * QuVcRyaqDjK);
			double num71 = Math.Max(16.0, item.Height * QuVcRyaqDjK);
			Point val8 = point_2;
			if (!(Math.Abs(item.RotationDeg) <= 0.001))
			{
				double num72 = (0.0 - item.RotationDeg) * Math.PI / 180.0;
				double num73 = point_2.X - val7.X;
				double num74 = point_2.Y - val7.Y;
				val8 = new Point(val7.X + num73 * Math.Cos(num72) - num74 * Math.Sin(num72), val7.Y + num73 * Math.Sin(num72) + num74 * Math.Cos(num72));
			}
			if (!(Math.Abs(val8.X - val7.X) <= num70 / 2.0 + 8.0) || Math.Abs(val8.Y - val7.Y) > num71 / 2.0 + 8.0)
			{
				continue;
			}
			if (!flag)
			{
				ViewModel.X2KNpkhD3iF();
				ViewModel.SelectedColumn = item;
				ViewModel.SelectedColumns.Add(item);
			}
			else if (!ViewModel.SelectedColumns.Contains(item))
			{
				ViewModel.SelectedColumns.Add(item);
				ViewModel.SelectedColumn = item;
			}
			else
			{
				ViewModel.SelectedColumns.Remove(item);
				if (ViewModel.SelectedColumn == item)
				{
					ViewModel.SelectedColumn = ViewModel.SelectedColumns.LastOrDefault();
				}
			}
			ViewModel.Tn0NpAopxoj();
			return;
		}
		foreach (HtBeam item2 in ViewModel.Engine.Beams.Where((HtBeam htBeam_0) => htBeam_0.Story == ViewModel.ActiveStory))
		{
			if (item2.N1 == null || item2.N2 == null)
			{
				continue;
			}
			Point point_31 = MSIcZwI8Jmu(item2.N1.X, item2.N1.Y);
			Point point_32 = MSIcZwI8Jmu(item2.N2.X, item2.N2.Y);
			double num75 = q3GcZ6iVJ5q(point_2, point_31, point_32);
			double num76 = Math.Max(10.0, item2.Width * QuVcRyaqDjK / 2.0 + 6.0);
			if (num75 > num76)
			{
				continue;
			}
			if (!flag)
			{
				ViewModel.X2KNpkhD3iF();
				ViewModel.SelectedBeam = item2;
				ViewModel.SelectedBeams.Add(item2);
			}
			else if (!ViewModel.SelectedBeams.Contains(item2))
			{
				ViewModel.SelectedBeams.Add(item2);
				ViewModel.SelectedBeam = item2;
			}
			else
			{
				ViewModel.SelectedBeams.Remove(item2);
				if (ViewModel.SelectedBeam == item2)
				{
					ViewModel.SelectedBeam = ViewModel.SelectedBeams.LastOrDefault();
				}
			}
			ViewModel.Tn0NpAopxoj();
			return;
		}
		foreach (HtSlab item3 in ViewModel.Engine.Slabs.Where((HtSlab htSlab_0) => htSlab_0.Story == ViewModel.ActiveStory && htSlab_0.HasOpening))
		{
			bool flag6 = false;
			if (item3.Boundary == null || item3.Boundary.Count < 3)
			{
				double num77 = Math.Min(item3.X1, item3.X2);
				double num78 = Math.Max(item3.X1, item3.X2);
				double num79 = Math.Min(item3.Y1, item3.Y2);
				double num80 = Math.Max(item3.Y1, item3.Y2);
				flag6 = !(num18 < num77) && num18 <= num78 && num19 >= num79 && num19 <= num80;
			}
			else
			{
				flag6 = ljfcZWxbgHa(num18, num19, item3.Boundary);
			}
			if (!flag6)
			{
				continue;
			}
			if (flag)
			{
				if (!ViewModel.SelectedSlabs.Contains(item3))
				{
					ViewModel.SelectedSlabs.Add(item3);
					ViewModel.SelectedSlab = item3;
				}
				else
				{
					ViewModel.SelectedSlabs.Remove(item3);
					if (ViewModel.SelectedSlab == item3)
					{
						ViewModel.SelectedSlab = ViewModel.SelectedSlabs.LastOrDefault();
					}
				}
			}
			else
			{
				ViewModel.X2KNpkhD3iF();
				ViewModel.SelectedSlab = item3;
				ViewModel.SelectedSlabs.Add(item3);
			}
			ViewModel.Tn0NpAopxoj();
			return;
		}
		foreach (HtSlab item4 in ViewModel.Engine.Slabs.Where((HtSlab htSlab_0) => htSlab_0.Story == ViewModel.ActiveStory && !htSlab_0.HasOpening))
		{
			bool flag7 = false;
			if (item4.Boundary == null || item4.Boundary.Count < 3)
			{
				double num81 = Math.Min(item4.X1, item4.X2);
				double num82 = Math.Max(item4.X1, item4.X2);
				double num83 = Math.Min(item4.Y1, item4.Y2);
				double num84 = Math.Max(item4.Y1, item4.Y2);
				flag7 = !(num18 < num81) && num18 <= num82 && num19 >= num83 && num19 <= num84;
			}
			else
			{
				flag7 = ljfcZWxbgHa(num18, num19, item4.Boundary);
			}
			if (!flag7)
			{
				continue;
			}
			if (flag)
			{
				if (ViewModel.SelectedSlabs.Contains(item4))
				{
					ViewModel.SelectedSlabs.Remove(item4);
					if (ViewModel.SelectedSlab == item4)
					{
						ViewModel.SelectedSlab = ViewModel.SelectedSlabs.LastOrDefault();
					}
				}
				else
				{
					ViewModel.SelectedSlabs.Add(item4);
					ViewModel.SelectedSlab = item4;
				}
			}
			else
			{
				ViewModel.X2KNpkhD3iF();
				ViewModel.SelectedSlab = item4;
				ViewModel.SelectedSlabs.Add(item4);
			}
			ViewModel.Tn0NpAopxoj();
			return;
		}
		if (!flag)
		{
			ViewModel.X2KNpkhD3iF();
			ViewModel.SelectedBeam = null;
			ViewModel.SelectedColumn = null;
			ViewModel.SelectedSlab = null;
			ViewModel.Tn0NpAopxoj();
		}
		Point uSmcRUl6ad3(double num86, double num88)
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			double num85 = ActualWidth / 2.0 + (num86 - TWXGOT6RMZ8) * QuVcRyaqDjK + XuZcRSju3Dc;
			double num87 = ActualHeight / 2.0 - (num88 - HKuGO3QcZKj) * QuVcRyaqDjK + BSVcRW6rTB9;
			return new Point(num85, num87);
		}
	}

	private void eIVcZXxfOL3(double double_4, double double_5, double double_6, double double_7, bool bool_2, bool bool_3)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		if (!bool_3)
		{
			ViewModel.X2KNpkhD3iF();
		}
		HtFemEngine engine = ViewModel.Engine;
		int SNVGOyEaA2k = ViewModel.ActiveStory;
		if (ViewModel.IsModule8Foundation || ViewModel.IsModule9StripFooting || ViewModel.IsDockTabFoundationActive)
		{
			FoundationWorkspace foundationEngine = ViewModel.FoundationEngine;
			if (foundationEngine != null)
			{
				if (!bool_3)
				{
					foundationEngine.znoNvDXXobd();
				}
				if (ViewModel.IsModule9StripFooting || foundationEngine.StripFootings.Count > 0)
				{
					foreach (HtStripFootingModel stripFooting in foundationEngine.StripFootings)
					{
						bool flag = !(stripFooting.X1 < double_4) && stripFooting.X1 <= double_5 && stripFooting.Y1 >= double_6 && stripFooting.Y1 <= double_7;
						bool flag2 = !(stripFooting.X2 < double_4) && stripFooting.X2 <= double_5 && stripFooting.Y2 >= double_6 && stripFooting.Y2 <= double_7;
						bool num;
						if (!bool_2)
						{
							if (flag | flag2)
							{
								goto IL_07f7;
							}
							num = pRFcZ05Y2ij(stripFooting.X1, stripFooting.Y1, stripFooting.X2, stripFooting.Y2, double_4, double_5, double_6, double_7);
						}
						else
						{
							num = flag & flag2;
						}
						if (!num)
						{
							continue;
						}
						goto IL_07f7;
						IL_07f7:
						if (!foundationEngine.SelectedStripFootings.Contains(stripFooting))
						{
							foundationEngine.SelectedStripFootings.Add(stripFooting);
							foundationEngine.SelectedStripFooting = stripFooting;
						}
					}
				}
				if (ViewModel.IsModule8Foundation || foundationEngine.PileCaps.Count > 0)
				{
					foreach (HtPileCapModel pileCap in foundationEngine.PileCaps)
					{
						double num2 = pileCap.Length * 0.5;
						double num3 = pileCap.Width * 0.5;
						double num4 = pileCap.Cx - num2;
						double num5 = pileCap.Cx + num2;
						double num6 = pileCap.Cy - num3;
						double num7 = pileCap.Cy + num3;
						bool num8;
						if (!bool_2)
						{
							if (num5 < double_4 || !(num4 <= double_5) || !(num7 >= double_6))
							{
								continue;
							}
							num8 = num6 <= double_7;
						}
						else
						{
							if (num4 < double_4 || !(num5 <= double_5) || !(num6 >= double_6))
							{
								continue;
							}
							num8 = num7 <= double_7;
						}
						if (num8 && !foundationEngine.SelectedPileCaps.Contains(pileCap))
						{
							foundationEngine.SelectedPileCaps.Add(pileCap);
							foundationEngine.SelectedPileCap = pileCap;
						}
					}
				}
				if (ViewModel.SelectFilterBeams || ViewModel.IsModule8Foundation)
				{
					foreach (HtTieBeamModel tieBeam in foundationEngine.TieBeams)
					{
						bool flag3 = !(tieBeam.X1 < double_4) && tieBeam.X1 <= double_5 && tieBeam.Y1 >= double_6 && tieBeam.Y1 <= double_7;
						bool flag4 = !(tieBeam.X2 < double_4) && tieBeam.X2 <= double_5 && tieBeam.Y2 >= double_6 && tieBeam.Y2 <= double_7;
						bool num9;
						if (bool_2)
						{
							num9 = flag3 & flag4;
						}
						else
						{
							if (flag3 | flag4)
							{
								goto IL_05be;
							}
							num9 = pRFcZ05Y2ij(tieBeam.X1, tieBeam.Y1, tieBeam.X2, tieBeam.Y2, double_4, double_5, double_6, double_7);
						}
						if (!num9)
						{
							continue;
						}
						goto IL_05be;
						IL_05be:
						foundationEngine.SelectedTieBeam = tieBeam;
					}
				}
			}
		}
		if (ViewModel.SelectFilterColumns)
		{
			foreach (HtColumn item in engine.Columns.Where((HtColumn c) => c.Story == SNVGOyEaA2k))
			{
				HtNode htNode = item.NTop ?? item.NBot;
				if (htNode == null)
				{
					continue;
				}
				double num10 = item.Width / 2.0;
				double num11 = item.Height / 2.0;
				double num12 = htNode.X - num10;
				double num13 = htNode.X + num10;
				double num14 = htNode.Y - num11;
				double num15 = htNode.Y + num11;
				bool num16;
				if (!bool_2)
				{
					if (num13 < double_4 || !(num12 <= double_5) || !(num15 >= double_6))
					{
						continue;
					}
					num16 = num14 <= double_7;
				}
				else
				{
					if (!(num12 >= double_4) || num13 > double_5 || !(num14 >= double_6))
					{
						continue;
					}
					num16 = num15 <= double_7;
				}
				if (num16 && !ViewModel.SelectedColumns.Contains(item))
				{
					ViewModel.SelectedColumns.Add(item);
					ViewModel.SelectedColumn = item;
				}
			}
		}
		if (ViewModel.SelectFilterBeams)
		{
			foreach (HtBeam item2 in engine.Beams.Where((HtBeam bm) => bm.Story == SNVGOyEaA2k))
			{
				if (item2.N1 != null && item2.N2 != null)
				{
					bool flag5 = !(item2.N1.X < double_4) && item2.N1.X <= double_5 && item2.N1.Y >= double_6 && item2.N1.Y <= double_7;
					bool flag6 = !(item2.N2.X < double_4) && item2.N2.X <= double_5 && item2.N2.Y >= double_6 && item2.N2.Y <= double_7;
					bool flag7 = ((!bool_2) ? ((flag5 | flag6) || pRFcZ05Y2ij(item2.N1.X, item2.N1.Y, item2.N2.X, item2.N2.Y, double_4, double_5, double_6, double_7)) : (flag5 & flag6));
					if (flag7 && !ViewModel.SelectedBeams.Contains(item2))
					{
						ViewModel.SelectedBeams.Add(item2);
						ViewModel.SelectedBeam = item2;
					}
				}
			}
		}
		if (ViewModel.SelectFilterSlabs)
		{
			foreach (HtSlab item3 in engine.Slabs.Where((HtSlab s) => s.Story == SNVGOyEaA2k))
			{
				List<Point> source = ((item3.Boundary != null && item3.Boundary.Count >= 3) ? ((IEnumerable<HtVec>)item3.Boundary).Select((Func<HtVec, Point>)((HtVec p) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					return new Point(p.X, p.Y);
				})).ToList() : new List<Point>
				{
					new Point(item3.X1, item3.Y1),
					new Point(item3.X2, item3.Y1),
					new Point(item3.X2, item3.Y2),
					new Point(item3.X1, item3.Y2)
				});
				bool flag8 = (bool_2 ? source.All((Point p) => !(p.X < double_4) && p.X <= double_5 && p.Y >= double_6 && p.Y <= double_7) : (source.Any((Point p) => !(p.X < double_4) && p.X <= double_5 && p.Y >= double_6 && p.Y <= double_7) || (source.Min((Point p) => p.X) <= double_5 && source.Max((Point p) => p.X) >= double_4 && source.Min((Point p) => p.Y) <= double_7 && source.Max((Point p) => p.Y) >= double_6)));
				if (flag8 && !ViewModel.SelectedSlabs.Contains(item3))
				{
					ViewModel.SelectedSlabs.Add(item3);
					ViewModel.SelectedSlab = item3;
				}
			}
		}
		if (ViewModel.SelectFilterNodes)
		{
			foreach (HtNode item4 in engine.Nodes.Where((HtNode nd) => nd.Story == SNVGOyEaA2k))
			{
				if (item4.X >= double_4 && item4.X <= double_5 && item4.Y >= double_6 && item4.Y <= double_7 && !ViewModel.SelectedNodes.Contains(item4))
				{
					ViewModel.SelectedNodes.Add(item4);
				}
			}
		}
		ViewModel.Tn0NpAopxoj();
		ViewModel.StatusMessage = ViewModel.SelectionCountSummary;
		if (ViewModel.SelectedBeams.Count > 0 && (ViewModel.IsModule6Rebar || ViewModel.IsDockTabBeamRebarActive || ViewModel.IsRebarSubTabBeamActive))
		{
			ViewModel.tNFNYSIVRNX(ViewModel.SelectedBeams.ToList());
		}
	}

	private static bool pRFcZ05Y2ij(double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11)
	{
		if (axecR9pKWZe(double_8, double_10, double_9, double_10) || axecR9pKWZe(double_9, double_10, double_9, double_11) || axecR9pKWZe(double_9, double_11, double_8, double_11))
		{
			return true;
		}
		return axecR9pKWZe(double_8, double_11, double_8, double_10);
		bool axecR9pKWZe(double double_12, double double_13, double double_14, double double_15)
		{
			double double_16;
			double double_17;
			return j4CcPGQkqnU(double_4, double_5, double_6, double_7, double_12, double_13, double_14, double_15, out double_16, out double_17);
		}
	}

	private void n1LcZ2iv3p1(double double_4, double double_5, double double_6, double double_7)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Engine == null)
		{
			return;
		}
		List<Point> list = (from p in oDIcZI60l4r()
			where !(p.X < double_4 - 0.05) && p.X <= double_5 + 0.05 && p.Y >= double_6 - 0.05 && p.Y <= double_7 + 0.05
			select p).ToList();
		if (list.Count != 0)
		{
			ViewModel.y1dhwPJkOZZ("Quet luoi dat cot");
			int num = 0;
			foreach (Point item in list)
			{
				RX6cP2Va9u5(item);
				num++;
			}
			ViewModel.StatusMessage = $"Da quet va dat cot thanh cong tai {num} giao diem luoi truc.";
		}
		else
		{
			ViewModel.StatusMessage = "Khong tim thay giao diem luoi nao trong vung quet.";
		}
	}

	private void V0EcZfh6Gcn(double double_4, double double_5, double double_6, double double_7)
	{
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Engine == null)
		{
			return;
		}
		HtFemEngine engine = ViewModel.Engine;
		int TwKGOd49taE = ViewModel.ActiveStory;
		List<HtGridLine> grids = engine.Grids;
		if (grids.Count == 0)
		{
			ViewModel.StatusMessage = "Chua co luoi truc de quet dat dam.";
			return;
		}
		ViewModel.y1dhwPJkOZZ("Quet luoi dat dam");
		int num = 0;
		foreach (HtGridLine g in grids)
		{
			List<Point> list = new List<Point>();
			foreach (HtGridLine item in grids)
			{
				if (g != item && j4CcPGQkqnU(g.X1, g.Y1, g.X2, g.Y2, item.X1, item.Y1, item.X2, item.Y2, out var RZPGqsP7dxY, out var T9OGqHiMnoW) && RZPGqsP7dxY >= double_4 - 0.05 && RZPGqsP7dxY <= double_5 + 0.05 && T9OGqHiMnoW >= double_6 - 0.05 && T9OGqHiMnoW <= double_7 + 0.05 && !list.Any((Point p) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					Vector val2 = p - new Point(RZPGqsP7dxY, T9OGqHiMnoW);
					return val2.Length < 0.05;
				}))
				{
					list.Add(new Point(Math.Round(RZPGqsP7dxY, 3), Math.Round(T9OGqHiMnoW, 3)));
				}
			}
			if (list.Count < 2)
			{
				continue;
			}
			double F2UGOtBiZWL = g.X2 - g.X1;
			double jnfGOzZkYEj = g.Y2 - g.Y1;
			list = list.OrderBy((Point p) => (p.X - g.X1) * F2UGOtBiZWL + (p.Y - g.Y1) * jnfGOzZkYEj).ToList();
			for (int num2 = 0; num2 < list.Count - 1; num2++)
			{
				Point gShGqLivuNF = list[num2];
				Point US9GqCUpgBC = list[num2 + 1];
				Vector val = US9GqCUpgBC - gShGqLivuNF;
				if (val.Length >= 0.4 && !engine.Beams.Any((HtBeam b) =>
				{
					if (b.Story != TwKGOd49taE || b.N1 == null || b.N2 == null)
					{
						return false;
					}
					if (Math.Abs(b.N1.X - gShGqLivuNF.X) < 0.05 && Math.Abs(b.N1.Y - gShGqLivuNF.Y) < 0.05 && Math.Abs(b.N2.X - US9GqCUpgBC.X) < 0.05 && !(Math.Abs(b.N2.Y - US9GqCUpgBC.Y) >= 0.05))
					{
						return true;
					}
					return Math.Abs(b.N1.X - US9GqCUpgBC.X) < 0.05 && Math.Abs(b.N1.Y - US9GqCUpgBC.Y) < 0.05 && Math.Abs(b.N2.X - gShGqLivuNF.X) < 0.05 && Math.Abs(b.N2.Y - gShGqLivuNF.Y) < 0.05;
				}))
				{
					AddBeam(gShGqLivuNF, US9GqCUpgBC);
					num++;
				}
			}
		}
		if (num <= 0)
		{
			ViewModel.StatusMessage = "Cac nhip luoi trong vung quet da co san dam hoac khong hop le.";
			return;
		}
		ViewModel.StatusMessage = $"Da quet va dat {num} dam moi doc theo cac nhip luoi truc.";
	}

	private List<Point> oDIcZI60l4r()
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		List<Point> list = new List<Point>();
		if (ViewModel?.Engine?.Grids != null)
		{
			List<HtGridLine> grids = ViewModel.Engine.Grids;
			for (int i = 0; i < grids.Count; i++)
			{
				for (int j = i + 1; j < grids.Count; j++)
				{
					HtGridLine htGridLine = grids[i];
					HtGridLine htGridLine2 = grids[j];
					if (j4CcPGQkqnU(htGridLine.X1, htGridLine.Y1, htGridLine.X2, htGridLine.Y2, htGridLine2.X1, htGridLine2.Y1, htGridLine2.X2, htGridLine2.Y2, out var IqhGqlxH7ml, out var pYUGqMLFwTu) && !list.Any((Point p) => !(Math.Abs(p.X - IqhGqlxH7ml) >= 0.01) && Math.Abs(p.Y - pYUGqMLFwTu) < 0.01))
					{
						list.Add(new Point(Math.Round(IqhGqlxH7ml, 3), Math.Round(pYUGqMLFwTu, 3)));
					}
				}
			}
			return list;
		}
		return list;
	}

	private void eZicZy4bvY5(Point point_2)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		HtFemEngine engine = ViewModel.Engine;
		if (!ViewModel.IsViewTabElevActive)
		{
			var (num, num2) = BvGcZQsTiyP(point_2);
			foreach (HtColumn item in engine.Columns.Where((HtColumn htColumn_0) => htColumn_0.Story == ViewModel.ActiveStory))
			{
				if (item.NTop != null)
				{
					double num3 = Math.Abs(num - item.NTop.X);
					double num4 = Math.Abs(num2 - item.NTop.Y);
					if (num3 <= item.Width / 2.0 + 0.3 && !(num4 > item.Height / 2.0 + 0.3))
					{
						xRycZSd6wHN(null, item);
						return;
					}
				}
			}
			foreach (HtBeam item2 in engine.Beams.Where((HtBeam htBeam_0) => htBeam_0.Story == ViewModel.ActiveStory))
			{
				if (item2.N1 != null && item2.N2 != null)
				{
					Point point_3 = MSIcZwI8Jmu(item2.N1.X, item2.N1.Y);
					Point point_4 = MSIcZwI8Jmu(item2.N2.X, item2.N2.Y);
					if (!(q3GcZ6iVJ5q(point_2, point_3, point_4) > 12.0))
					{
						xRycZSd6wHN(item2, null);
						return;
					}
				}
			}
			if (!ViewModel.IsShowDesignStrips && (engine.DesignStrips == null || engine.DesignStrips.Count <= 0))
			{
				return;
			}
			{
				foreach (SlabDesignStrip k46GqjsIkqh in engine.DesignStrips.Where((SlabDesignStrip slabDesignStrip_0) => slabDesignStrip_0.Story == ViewModel.ActiveStory))
				{
					Point point_5 = MSIcZwI8Jmu(k46GqjsIkqh.StartX, k46GqjsIkqh.StartY);
					Point point_6 = MSIcZwI8Jmu(k46GqjsIkqh.EndX, k46GqjsIkqh.EndY);
					double num5 = Math.Max(12.0, (k46GqjsIkqh.WidthLeft + k46GqjsIkqh.WidthRight) * QuVcRyaqDjK * 0.5);
					if (!(q3GcZ6iVJ5q(point_2, point_5, point_6) > num5))
					{
						ViewModel.SelectedDesignStrip = k46GqjsIkqh;
						SlabStripDesignResult slabStripDesignResult = ViewModel.SlabRebarResults.FirstOrDefault((SlabStripDesignResult r) => r.StripName.Equals(k46GqjsIkqh.Name, StringComparison.OrdinalIgnoreCase));
						if (slabStripDesignResult != null)
						{
							ViewModel.SelectedSlabRebarResult = slabStripDesignResult;
						}
						ViewModel.pbnNd3CEjmU();
						break;
					}
				}
				return;
			}
		}
		HtGridLine htGridLine = ViewModel.SelectedElevationGrid ?? engine.Grids.FirstOrDefault();
		if (htGridLine == null)
		{
			return;
		}
		double num6 = htGridLine.X2 - htGridLine.X1;
		double num7 = htGridLine.Y2 - htGridLine.Y1;
		double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
		if (!(num8 >= 0.001))
		{
			num8 = 1.0;
			num6 = 1.0;
			num7 = 0.0;
		}
		double num9 = num6 / num8;
		double num10 = num7 / num8;
		double num11 = 0.0 - num10;
		double num12 = num9;
		double num13 = ((engine.Levels.Count <= 0) ? 0.0 : engine.Levels.Min((HtLevel l) => l.Elevation));
		double num14 = ((engine.Levels.Count > 0) ? engine.Levels.Max((HtLevel l) => l.Elevation) : 6.84);
		double uJhGq9w4YK9 = num8 / 2.0;
		double XDmGqx9iJfl = (num13 + num14) / 2.0;
		foreach (HtBeam beam in engine.Beams)
		{
			if (beam.N1 == null || beam.N2 == null)
			{
				continue;
			}
			double num15 = Math.Abs((beam.N1.X - htGridLine.X1) * num11 + (beam.N1.Y - htGridLine.Y1) * num12);
			double num16 = Math.Abs((beam.N2.X - htGridLine.X1) * num11 + (beam.N2.Y - htGridLine.Y1) * num12);
			if (!(num15 > 0.35) && !(num16 > 0.35))
			{
				double double_ = (beam.N1.X - htGridLine.X1) * num9 + (beam.N1.Y - htGridLine.Y1) * num10;
				double double_2 = (beam.N2.X - htGridLine.X1) * num9 + (beam.N2.Y - htGridLine.Y1) * num10;
				Point point_7 = FowcRxi9G09(double_, beam.N1.Z);
				Point point_8 = FowcRxi9G09(double_2, beam.N2.Z);
				if (!(q3GcZ6iVJ5q(point_2, point_7, point_8) > 12.0))
				{
					xRycZSd6wHN(beam, null);
					return;
				}
			}
		}
		foreach (HtColumn column in engine.Columns)
		{
			if (column.NBot == null || column.NTop == null)
			{
				continue;
			}
			double num17 = Math.Abs((column.NBot.X - htGridLine.X1) * num11 + (column.NBot.Y - htGridLine.Y1) * num12);
			double num18 = Math.Abs((column.NTop.X - htGridLine.X1) * num11 + (column.NTop.Y - htGridLine.Y1) * num12);
			if (!(num17 > 0.35) && !(num18 > 0.35))
			{
				double double_3 = (column.NBot.X - htGridLine.X1) * num9 + (column.NBot.Y - htGridLine.Y1) * num10;
				double double_4 = (column.NTop.X - htGridLine.X1) * num9 + (column.NTop.Y - htGridLine.Y1) * num10;
				Point point_9 = FowcRxi9G09(double_3, column.NBot.Z);
				Point point_10 = FowcRxi9G09(double_4, column.NTop.Z);
				if (!(q3GcZ6iVJ5q(point_2, point_9, point_10) > 12.0))
				{
					xRycZSd6wHN(null, column);
					break;
				}
			}
		}
		Point FowcRxi9G09(double num20, double num22)
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			double num19 = ActualWidth / 2.0 + (num20 - uJhGq9w4YK9) * QuVcRyaqDjK + XuZcRSju3Dc;
			double num21 = ActualHeight / 2.0 - (num22 - XDmGqx9iJfl) * QuVcRyaqDjK + BSVcRW6rTB9;
			return new Point(num19, num21);
		}
	}

	private void xRycZSd6wHN(HtBeam? htBeam_0, HtColumn? htColumn_0)
	{
		if ((htBeam_0 != null || htColumn_0 != null) && ViewModel != null)
		{
			HtMemberDiagramDialog htMemberDiagramDialog = new HtMemberDiagramDialog(new HtMemberDiagramViewModel(htBeam_0, htColumn_0, ViewModel.Engine, ViewModel));
			Window window = Window.GetWindow((DependencyObject)(object)this);
			if (window != null)
			{
				htMemberDiagramDialog.Owner = window;
			}
			htMemberDiagramDialog.ShowDialog();
		}
	}

	private static bool ljfcZWxbgHa(double double_4, double double_5, List<HtVec> list_1)
	{
		bool flag = false;
		int num = 0;
		int index = list_1.Count - 1;
		while (num < list_1.Count)
		{
			if (list_1[num].Y > double_5 != list_1[index].Y > double_5 && double_4 < (list_1[index].X - list_1[num].X) * (double_5 - list_1[num].Y) / (list_1[index].Y - list_1[num].Y) + list_1[num].X)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		base.OnRender(dc);
		Rect rectangle = new Rect(0.0, 0.0, ActualWidth, ActualHeight);
		Color color = ((ViewModel != null && ViewModel.IsCanvasLightMode) ? Color.FromRgb(248, 250, 252) : Color.FromRgb(6, 9, 19));
		dc.DrawRectangle(new SolidColorBrush(color), null, rectangle);
		if (ViewModel != null && !(ActualWidth <= 0.0) && ActualHeight > 0.0)
		{
			if (ViewModel.IsViewTabElevActive)
			{
				j1ScZOVmSlZ(dc);
				return;
			}
			sdIcZugyfDb(dc);
			WptcPu7Hn5r(dc);
			o1ecP5ps9kF(dc);
			X6UcPC46Q9g(dc);
		}
	}

	private void PbpcZ8nluS4(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		if (!ViewModel.IsShowGrids)
		{
			return;
		}
		bool num = ViewModel?.IsCanvasLightMode ?? false;
		bool flag = num;
		Pen pen = (num ? new Pen(new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.0)
		{
			DashStyle = DashStyles.Dash
		} : new Pen(new SolidColorBrush(Color.FromRgb(30, 41, 59)), 1.0)
		{
			DashStyle = DashStyles.Dash
		});
		Brush foreground = (flag ? new SolidColorBrush(Color.FromRgb(15, 23, 42)) : new SolidColorBrush(Color.FromRgb(148, 163, 184)));
		Pen pen2 = (flag ? new Pen(new SolidColorBrush(Color.FromRgb(71, 85, 105)), 1.2) : new Pen(new SolidColorBrush(Color.FromRgb(71, 85, 105)), 1.0));
		Brush brush = (flag ? Brushes.White : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
		if (yju4XAN5B8vaWQyoLta7_0.Grids.Count <= 0)
		{
			for (int i = 0; i < HtFemEngine.imJN5qnyhf8.Length; i++)
			{
				double double_ = HtFemEngine.imJN5qnyhf8[i];
				Point val = MSIcZwI8Jmu(double_, 4.08);
				Point point = MSIcZwI8Jmu(double_, -0.8);
				drawingContext_0.DrawLine(pen, val, point);
				drawingContext_0.DrawEllipse(brush, pen2, val, 10.0, 10.0);
				FormattedText formattedText = new FormattedText($"{i + 1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.0, foreground, 1.0);
				drawingContext_0.DrawText(formattedText, new Point(val.X - formattedText.Width / 2.0, val.Y - formattedText.Height / 2.0));
			}
			string[] array = new string[2] { "A", "B" };
			for (int j = 0; j < HtFemEngine.UQeN5gPvmm3.Length; j++)
			{
				double double_2 = HtFemEngine.UQeN5gPvmm3[j];
				Point val2 = MSIcZwI8Jmu(-0.8, double_2);
				Point point2 = MSIcZwI8Jmu(15.55, double_2);
				drawingContext_0.DrawLine(pen, val2, point2);
				drawingContext_0.DrawEllipse(brush, pen2, val2, 10.0, 10.0);
				FormattedText formattedText2 = new FormattedText(array[j], CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.0, foreground, 1.0);
				drawingContext_0.DrawText(formattedText2, new Point(val2.X - formattedText2.Width / 2.0, val2.Y - formattedText2.Height / 2.0));
			}
			return;
		}
		int Qx7Gq3HW6hT = ViewModel.ActiveStory;
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MaxValue;
		double num5 = double.MinValue;
		bool flag2 = false;
		foreach (HtBeam item in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam bm) => bm.Story == Qx7Gq3HW6hT))
		{
			if (item.N1 != null)
			{
				num2 = Math.Min(num2, item.N1.X);
				num3 = Math.Max(num3, item.N1.X);
				num4 = Math.Min(num4, item.N1.Y);
				num5 = Math.Max(num5, item.N1.Y);
				flag2 = true;
			}
			if (item.N2 != null)
			{
				num2 = Math.Min(num2, item.N2.X);
				num3 = Math.Max(num3, item.N2.X);
				num4 = Math.Min(num4, item.N2.Y);
				num5 = Math.Max(num5, item.N2.Y);
				flag2 = true;
			}
		}
		foreach (HtColumn item2 in yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn col) => col.Story == Qx7Gq3HW6hT))
		{
			HtNode htNode = item2.NTop ?? item2.NBot;
			if (htNode != null)
			{
				num2 = Math.Min(num2, htNode.X);
				num3 = Math.Max(num3, htNode.X);
				num4 = Math.Min(num4, htNode.Y);
				num5 = Math.Max(num5, htNode.Y);
				flag2 = true;
			}
		}
		foreach (HtSlab item3 in yju4XAN5B8vaWQyoLta7_0.Slabs.Where((HtSlab s) => s.Story == Qx7Gq3HW6hT))
		{
			if (item3.Boundary == null || item3.Boundary.Count < 3)
			{
				num2 = Math.Min(num2, Math.Min(item3.X1, item3.X2));
				num3 = Math.Max(num3, Math.Max(item3.X1, item3.X2));
				num4 = Math.Min(num4, Math.Min(item3.Y1, item3.Y2));
				num5 = Math.Max(num5, Math.Max(item3.Y1, item3.Y2));
				flag2 = true;
				continue;
			}
			foreach (HtVec item4 in item3.Boundary)
			{
				num2 = Math.Min(num2, item4.X);
				num3 = Math.Max(num3, item4.X);
				num4 = Math.Min(num4, item4.Y);
				num5 = Math.Max(num5, item4.Y);
				flag2 = true;
			}
		}
		if (ViewModel.FoundationEngine != null && (ViewModel.iyyNYL8vejQ(Qx7Gq3HW6hT) || Qx7Gq3HW6hT == 0))
		{
			foreach (HtPileCapModel pileCap in ViewModel.FoundationEngine.PileCaps)
			{
				num2 = Math.Min(num2, pileCap.Cx - pileCap.Length * 0.5);
				num3 = Math.Max(num3, pileCap.Cx + pileCap.Length * 0.5);
				num4 = Math.Min(num4, pileCap.Cy - pileCap.Width * 0.5);
				num5 = Math.Max(num5, pileCap.Cy + pileCap.Width * 0.5);
				flag2 = true;
			}
		}
		double num6 = ((!flag) ? 10.0 : 11.5);
		double emSize = (flag ? 10.5 : 9.5);
		foreach (HtGridLine grid in yju4XAN5B8vaWQyoLta7_0.Grids)
		{
			double num7 = grid.X1;
			double num8 = grid.Y1;
			double num9 = grid.X2;
			double num10 = grid.Y2;
			double double_3 = num7;
			double double_4 = num8;
			if (flag2 && num3 - num2 > 0.5 && num5 - num4 > 0.5)
			{
				if (Math.Abs(num9 - num7) <= Math.Abs(num10 - num8))
				{
					double num11 = (num7 + num9) * 0.5;
					if (num11 >= num2 - 3.0 && num11 <= num3 + 3.0)
					{
						double num12 = num4 - 1.2;
						double num13 = num5 + 1.2;
						num7 = num11;
						num9 = num11;
						if (grid.Y1 > grid.Y2)
						{
							num8 = num13;
							num10 = num12;
							double_3 = num11;
							double_4 = num13;
						}
						else
						{
							num8 = num12;
							num10 = num13;
							double_3 = num11;
							double_4 = num12;
						}
					}
				}
				else
				{
					double num14 = (num8 + num10) * 0.5;
					if (num14 >= num4 - 3.0 && num14 <= num5 + 3.0)
					{
						double num15 = num2 - 1.2;
						double num16 = num3 + 1.2;
						num8 = num14;
						num10 = num14;
						if (grid.X1 > grid.X2)
						{
							num7 = num16;
							num9 = num15;
							double_3 = num16;
							double_4 = num14;
						}
						else
						{
							num7 = num15;
							num9 = num16;
							double_3 = num15;
							double_4 = num14;
						}
					}
				}
			}
			Point point3 = MSIcZwI8Jmu(num7, num8);
			Point point4 = MSIcZwI8Jmu(num9, num10);
			drawingContext_0.DrawLine(pen, point3, point4);
			Point center = MSIcZwI8Jmu(double_3, double_4);
			drawingContext_0.DrawEllipse(brush, pen2, center, num6, num6);
			FormattedText formattedText3 = new FormattedText(grid.Name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, emSize, foreground, 1.0);
			drawingContext_0.DrawText(formattedText3, new Point(center.X - formattedText3.Width / 2.0, center.Y - formattedText3.Height / 2.0));
		}
	}

	private void nmOcZ5qgVM9(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0, bool bool_2, bool bool_3 = true)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Unknown result type (might be due to invalid IL or missing references)
		if (yju4XAN5B8vaWQyoLta7_0.PhysicalBeams.Count == 0 && yju4XAN5B8vaWQyoLta7_0.PhysicalColumns.Count == 0)
		{
			return;
		}
		bool flag = ViewModel?.IsCanvasLightMode ?? false;
		if (bool_3)
		{
			List<HtPhysicalBeamDto> list = yju4XAN5B8vaWQyoLta7_0.PhysicalBeams.Where((HtPhysicalBeamDto b) => b.Story == int_0).ToList();
			Brush brush;
			if (flag)
			{
				brush = (bool_2 ? new SolidColorBrush(Color.FromArgb(40, 226, 232, 240)) : new SolidColorBrush(Color.FromRgb(241, 245, 249)));
			}
			else
			{
				brush = (bool_2 ? new SolidColorBrush(Color.FromArgb(40, 15, 23, 42)) : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
			}
			Pen pen;
			if (flag)
			{
				pen = ((!bool_2) ? new Pen(new SolidColorBrush(Color.FromRgb(30, 58, 138)), 1.4) : new Pen(new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1.0));
			}
			else
			{
				pen = (bool_2 ? new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0) : new Pen(new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1.3));
			}
			Pen pen2 = (flag ? new Pen(new SolidColorBrush(Color.FromArgb(120, 100, 116, 139)), 0.8)
			{
				DashStyle = DashStyles.Dash
			} : new Pen(new SolidColorBrush(Color.FromArgb(70, 148, 163, 184)), 0.8)
			{
				DashStyle = DashStyles.Dash
			});
			Brush brush2 = ((!flag) ? new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)) : Brushes.White);
			Pen pen3 = (flag ? new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 0.8) : new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 0.8));
			Brush foreground = ((!flag) ? new SolidColorBrush(Color.FromRgb(203, 213, 225)) : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
			foreach (HtPhysicalBeamDto item in list)
			{
				double num = item.X2 - item.X1;
				double num2 = item.Y2 - item.Y1;
				double num3 = Math.Sqrt(num * num + num2 * num2);
				if (num3 < 0.001)
				{
					continue;
				}
				double num4 = (0.0 - num2) / num3;
				double num5 = num / num3;
				double num6 = Math.Max(item.Width, 0.15) * 0.5;
				Point startPoint = MSIcZwI8Jmu(item.X1 + num4 * num6, item.Y1 + num5 * num6);
				Point point = MSIcZwI8Jmu(item.X2 + num4 * num6, item.Y2 + num5 * num6);
				Point point2 = MSIcZwI8Jmu(item.X2 - num4 * num6, item.Y2 - num5 * num6);
				Point point3 = MSIcZwI8Jmu(item.X1 - num4 * num6, item.Y1 - num5 * num6);
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
					streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry).Freeze();
				drawingContext_0.DrawGeometry(brush, pen, streamGeometry);
				Point point4 = MSIcZwI8Jmu(item.X1, item.Y1);
				Point point5 = MSIcZwI8Jmu(item.X2, item.Y2);
				drawingContext_0.DrawLine(pen2, point4, point5);
				if (bool_2 || !ViewModel.IsShowBeamLabels)
				{
					continue;
				}
				Point val = new Point((point4.X + point5.X) * 0.5, (point4.Y + point5.Y) * 0.5);
				double num7 = Math.Atan2(num2, num) * 180.0 / Math.PI;
				if (num7 <= 90.0)
				{
					if (num7 < -90.0)
					{
						num7 += 180.0;
					}
				}
				else
				{
					num7 -= 180.0;
				}
				FormattedText formattedText = new FormattedText(string.IsNullOrEmpty(item.Mark) ? item.SectionName : $"{item.Mark} ({Math.Round(item.Width * 1000.0):F0}x{Math.Round(item.Height * 1000.0):F0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, flag ? 10.5 : 8.5, foreground, 1.0);
				Rect rectangle = new Rect(val.X - formattedText.Width * 0.5 - 3.0, val.Y - formattedText.Height * 0.5 - 1.0, formattedText.Width + 6.0, formattedText.Height + 2.0);
				drawingContext_0.PushTransform(new RotateTransform(num7, val.X, val.Y));
				drawingContext_0.DrawRoundedRectangle(brush2, pen3, rectangle, 2.0, 2.0);
				drawingContext_0.DrawText(formattedText, new Point(val.X - formattedText.Width * 0.5, val.Y - formattedText.Height * 0.5));
				drawingContext_0.Pop();
			}
		}
		if (yju4XAN5B8vaWQyoLta7_0.PhysicalColumns.Count <= 0)
		{
			return;
		}
		List<HtPhysicalColumnDto> list2 = yju4XAN5B8vaWQyoLta7_0.PhysicalColumns.Where((HtPhysicalColumnDto c) => c.Story == int_0 || c.TopStory == int_0).ToList();
		Brush brush3 = ((!flag) ? new SolidColorBrush(Color.FromRgb(30, 41, 59)) : new SolidColorBrush(Color.FromRgb(224, 242, 254)));
		Pen pen4 = ((!flag) ? new Pen(new SolidColorBrush(Color.FromRgb(226, 232, 240)), 1.5) : new Pen(new SolidColorBrush(Color.FromRgb(2, 132, 199)), 1.5));
		Pen pen5 = ((!flag) ? new Pen(new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1.0) : new Pen(new SolidColorBrush(Color.FromArgb(140, 2, 132, 199)), 1.0));
		Brush foreground2 = ((!flag) ? new SolidColorBrush(Color.FromRgb(241, 245, 249)) : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
		foreach (HtPhysicalColumnDto item2 in list2)
		{
			Point val2 = MSIcZwI8Jmu(item2.X, item2.Y);
			double num8 = item2.RotationDeg * Math.PI / 180.0;
			double num9 = Math.Cos(num8);
			double num10 = Math.Sin(num8);
			double num11 = Math.Max(item2.Width, 0.2) * 0.5;
			double num12 = Math.Max(item2.Height, 0.2) * 0.5;
			double num13 = num11 * num9;
			double num14 = num11 * num10;
			double num15 = num12 * (0.0 - num10);
			double num16 = num12 * num9;
			Point val3 = MSIcZwI8Jmu(item2.X + num13 + num15, item2.Y + num14 + num16);
			Point val4 = MSIcZwI8Jmu(item2.X - num13 + num15, item2.Y - num14 + num16);
			Point val5 = MSIcZwI8Jmu(item2.X - num13 - num15, item2.Y - num14 - num16);
			Point val6 = MSIcZwI8Jmu(item2.X + num13 - num15, item2.Y + num14 - num16);
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(val3, isFilled: true, isClosed: true);
				streamGeometryContext2.LineTo(val4, isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(val5, isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(val6, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry2).Freeze();
			drawingContext_0.DrawGeometry(brush3, pen4, streamGeometry2);
			drawingContext_0.DrawLine(pen5, val3, val5);
			drawingContext_0.DrawLine(pen5, val4, val6);
			if (!bool_2 && ViewModel.IsShowColumnLabels)
			{
				FormattedText formattedText2 = new FormattedText((!string.IsNullOrEmpty(item2.Mark)) ? $"{item2.Mark} ({Math.Round(item2.Width * 1000.0):F0}x{Math.Round(item2.Height * 1000.0):F0})" : item2.SectionName, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, (!flag) ? 8.5 : 10.5, foreground2, 1.0);
				drawingContext_0.DrawText(formattedText2, new Point(val2.X - formattedText2.Width * 0.5, val2.Y + Math.Max(item2.Width, item2.Height) * QuVcRyaqDjK * 0.5 + 2.0));
			}
		}
	}

	private void sdIcZugyfDb(DrawingContext drawingContext_0)
	{
		//IL_1fb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2010: Unknown result type (might be due to invalid IL or missing references)
		//IL_2015: Unknown result type (might be due to invalid IL or missing references)
		//IL_201a: Unknown result type (might be due to invalid IL or missing references)
		//IL_201c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2026: Unknown result type (might be due to invalid IL or missing references)
		//IL_2028: Unknown result type (might be due to invalid IL or missing references)
		//IL_2032: Unknown result type (might be due to invalid IL or missing references)
		//IL_2034: Unknown result type (might be due to invalid IL or missing references)
		//IL_203e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2040: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1823: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_20fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2101: Unknown result type (might be due to invalid IL or missing references)
		//IL_2103: Unknown result type (might be due to invalid IL or missing references)
		//IL_213c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2146: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_1904: Unknown result type (might be due to invalid IL or missing references)
		//IL_1909: Unknown result type (might be due to invalid IL or missing references)
		//IL_1957: Unknown result type (might be due to invalid IL or missing references)
		//IL_223c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2275: Unknown result type (might be due to invalid IL or missing references)
		//IL_22c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_230c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2311: Unknown result type (might be due to invalid IL or missing references)
		//IL_2322: Unknown result type (might be due to invalid IL or missing references)
		//IL_2327: Unknown result type (might be due to invalid IL or missing references)
		//IL_232b: Unknown result type (might be due to invalid IL or missing references)
		//IL_232d: Unknown result type (might be due to invalid IL or missing references)
		//IL_232f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2368: Unknown result type (might be due to invalid IL or missing references)
		//IL_2372: Unknown result type (might be due to invalid IL or missing references)
		//IL_237e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2385: Unknown result type (might be due to invalid IL or missing references)
		//IL_2394: Unknown result type (might be due to invalid IL or missing references)
		//IL_239b: Unknown result type (might be due to invalid IL or missing references)
		//IL_275f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2450: Unknown result type (might be due to invalid IL or missing references)
		//IL_248f: Unknown result type (might be due to invalid IL or missing references)
		//IL_24dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_2513: Unknown result type (might be due to invalid IL or missing references)
		//IL_278f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fda: Unknown result type (might be due to invalid IL or missing references)
		//IL_105f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1064: Unknown result type (might be due to invalid IL or missing references)
		//IL_1081: Unknown result type (might be due to invalid IL or missing references)
		//IL_1086: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_254d: Unknown result type (might be due to invalid IL or missing references)
		//IL_10de: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_2841: Unknown result type (might be due to invalid IL or missing references)
		//IL_2846: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2907: Unknown result type (might be due to invalid IL or missing references)
		//IL_264c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2656: Unknown result type (might be due to invalid IL or missing references)
		//IL_2668: Unknown result type (might be due to invalid IL or missing references)
		//IL_2672: Unknown result type (might be due to invalid IL or missing references)
		//IL_26db: Unknown result type (might be due to invalid IL or missing references)
		//IL_26e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_0903: Unknown result type (might be due to invalid IL or missing references)
		//IL_2937: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c69: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_120a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0681: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1324: Unknown result type (might be due to invalid IL or missing references)
		//IL_141f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1570: Unknown result type (might be due to invalid IL or missing references)
		//IL_163f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0a: Unknown result type (might be due to invalid IL or missing references)
		int SogGqXryCy5 = ViewModel.ActiveStory;
		HtFemEngine engine = ViewModel.Engine;
		string text = ViewModel.PlanViewMode ?? "COMBINE";
		bool flag = text == "REVIT";
		bool flag2 = text == "COMBINE";
		_ = text == "FEM";
		if (flag | flag2)
		{
			nmOcZ5qgVM9(drawingContext_0, engine, SogGqXryCy5, flag2, flag | flag2);
		}
		if (flag)
		{
			PbpcZ8nluS4(drawingContext_0, engine);
			GH9cZ7T7pBF(drawingContext_0);
			return;
		}
		if (ViewModel.IsShowSlabs)
		{
			Brush brush = new SolidColorBrush(Color.FromArgb(50, 15, 30, 54));
			Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(30, 58, 95)), 1.0);
			Brush brush2 = new SolidColorBrush(Color.FromArgb(70, 245, 158, 11));
			Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.5);
			Brush brush3 = new SolidColorBrush(Color.FromArgb(40, 245, 158, 11));
			Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.5)
			{
				DashStyle = DashStyles.Dash
			};
			Pen pen4 = new Pen(new SolidColorBrush(Color.FromArgb(190, 245, 158, 11)), 1.0)
			{
				DashStyle = DashStyles.Dash
			};
			foreach (HtSlab item in engine.Slabs.Where((HtSlab s) => s.Story == SogGqXryCy5))
			{
				bool flag3;
				Brush brush4 = ((flag3 = ViewModel.SelectedSlab == item || ViewModel.SelectedSlabs.Contains(item)) ? brush2 : brush);
				Pen pen5 = ((!flag3) ? pen : pen2);
				Point point_;
				if (!item.HasOpening || (!item.Name.StartsWith("OP", StringComparison.OrdinalIgnoreCase) && item.Thickness > 0.001 && item.Holes != null && item.Holes.Count != 0))
				{
					if (item.Boundary.Count < 3)
					{
						Point val = MSIcZwI8Jmu(item.X1, item.Y2);
						Point val2 = MSIcZwI8Jmu(item.X2, item.Y1);
						Rect rectangle = new Rect(val, val2);
						point_ = new Point(rectangle.X + rectangle.Width / 2.0, rectangle.Y + rectangle.Height / 2.0);
						drawingContext_0.DrawRectangle(brush4, pen5, rectangle);
					}
					else
					{
						StreamGeometry streamGeometry = new StreamGeometry
						{
							FillRule = FillRule.EvenOdd
						};
						using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
						{
							foreach (List<HtVec> item2 in new List<HtVec>[1] { item.Boundary }.Concat(item.Holes))
							{
								if (item2.Count >= 3)
								{
									streamGeometryContext.BeginFigure(MSIcZwI8Jmu(item2[0].X, item2[0].Y), isFilled: true, isClosed: true);
									for (int num = 1; num < item2.Count; num++)
									{
										streamGeometryContext.LineTo(MSIcZwI8Jmu(item2[num].X, item2[num].Y), isStroked: true, isSmoothJoin: false);
									}
								}
							}
						}
						((Freezable)streamGeometry).Freeze();
						drawingContext_0.DrawGeometry(brush4, pen5, streamGeometry);
						if (item.Holes != null && item.Holes.Count > 0)
						{
							foreach (List<HtVec> hole in item.Holes)
							{
								if (hole.Count < 3)
								{
									continue;
								}
								StreamGeometry streamGeometry2 = new StreamGeometry();
								using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
								{
									streamGeometryContext2.BeginFigure(MSIcZwI8Jmu(hole[0].X, hole[0].Y), isFilled: true, isClosed: true);
									for (int num2 = 1; num2 < hole.Count; num2++)
									{
										streamGeometryContext2.LineTo(MSIcZwI8Jmu(hole[num2].X, hole[num2].Y), isStroked: true, isSmoothJoin: false);
									}
								}
								((Freezable)streamGeometry2).Freeze();
								drawingContext_0.DrawGeometry(brush3, pen3, streamGeometry2);
								if (hole.Count != 4)
								{
									double double_ = hole.Min((HtVec p) => p.X);
									double double_2 = hole.Max((HtVec p) => p.X);
									double double_3 = hole.Min((HtVec p) => p.Y);
									double double_4 = hole.Max((HtVec p) => p.Y);
									drawingContext_0.DrawLine(pen4, MSIcZwI8Jmu(double_, double_3), MSIcZwI8Jmu(double_2, double_4));
									drawingContext_0.DrawLine(pen4, MSIcZwI8Jmu(double_, double_4), MSIcZwI8Jmu(double_2, double_3));
								}
								else
								{
									drawingContext_0.DrawLine(pen4, MSIcZwI8Jmu(hole[0].X, hole[0].Y), MSIcZwI8Jmu(hole[2].X, hole[2].Y));
									drawingContext_0.DrawLine(pen4, MSIcZwI8Jmu(hole[1].X, hole[1].Y), MSIcZwI8Jmu(hole[3].X, hole[3].Y));
								}
								double double_5 = hole.Average((HtVec p) => p.X);
								double double_6 = hole.Average((HtVec p) => p.Y);
								Point val3 = MSIcZwI8Jmu(double_5, double_6);
								FormattedText formattedText = new FormattedText("LỖ MỞ", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.0);
								drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val3.X - formattedText.Width / 2.0 - 4.0, val3.Y - formattedText.Height / 2.0 - 2.0, formattedText.Width + 8.0, formattedText.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(190, 10, 15, 24)), pen: new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 0.6), radiusX: 2.0, radiusY: 2.0);
								drawingContext_0.DrawText(formattedText, new Point(val3.X - formattedText.Width / 2.0, val3.Y - formattedText.Height / 2.0));
							}
						}
						double double_7 = item.Boundary.Average((HtVec p) => p.X);
						double double_8 = item.Boundary.Average((HtVec p) => p.Y);
						point_ = MSIcZwI8Jmu(double_7, double_8);
					}
					if (ViewModel.IsShowSlabSections)
					{
						FormattedText formattedText2 = new FormattedText($"Hs={Math.Round(item.Thickness * 1000.0)}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, new SolidColorBrush(Color.FromRgb(125, 211, 252)), 1.0);
						drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(point_.X - formattedText2.Width / 2.0 - 4.0, point_.Y - formattedText2.Height / 2.0 - 2.0, formattedText2.Width + 8.0, formattedText2.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(180, 10, 15, 24)), pen: new Pen(new SolidColorBrush(Color.FromRgb(30, 58, 95)), 0.8), radiusX: 2.0, radiusY: 2.0);
						drawingContext_0.DrawText(formattedText2, new Point(point_.X - formattedText2.Width / 2.0, point_.Y - formattedText2.Height / 2.0));
					}
					if (ViewModel.IsShowSlabLocalAxes && !item.HasOpening)
					{
						pyHcPOeVICx(drawingContext_0, point_);
					}
					continue;
				}
				Brush brush5 = (flag3 ? new SolidColorBrush(Color.FromArgb(70, 245, 158, 11)) : brush3);
				Pen pen6 = (flag3 ? new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.0)
				{
					DashStyle = DashStyles.Dash
				} : pen3);
				if (item.Boundary == null || item.Boundary.Count < 3)
				{
					Point val4 = MSIcZwI8Jmu(item.X1, item.Y2);
					Point val5 = MSIcZwI8Jmu(item.X2, item.Y1);
					Rect rectangle2 = new Rect(val4, val5);
					point_ = new Point(rectangle2.X + rectangle2.Width / 2.0, rectangle2.Y + rectangle2.Height / 2.0);
					drawingContext_0.DrawRectangle(brush5, pen6, rectangle2);
					drawingContext_0.DrawLine(pen4, rectangle2.TopLeft, rectangle2.BottomRight);
					drawingContext_0.DrawLine(pen4, rectangle2.BottomLeft, rectangle2.TopRight);
				}
				else
				{
					StreamGeometry streamGeometry3 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
					{
						streamGeometryContext3.BeginFigure(MSIcZwI8Jmu(item.Boundary[0].X, item.Boundary[0].Y), isFilled: true, isClosed: true);
						for (int num3 = 1; num3 < item.Boundary.Count; num3++)
						{
							streamGeometryContext3.LineTo(MSIcZwI8Jmu(item.Boundary[num3].X, item.Boundary[num3].Y), isStroked: true, isSmoothJoin: false);
						}
					}
					((Freezable)streamGeometry3).Freeze();
					drawingContext_0.DrawGeometry(brush5, pen6, streamGeometry3);
					if (item.Boundary.Count != 4)
					{
						double double_9 = item.Boundary.Min((HtVec p) => p.X);
						double double_10 = item.Boundary.Max((HtVec p) => p.X);
						double double_11 = item.Boundary.Min((HtVec p) => p.Y);
						double double_12 = item.Boundary.Max((HtVec p) => p.Y);
						drawingContext_0.DrawLine(pen4, MSIcZwI8Jmu(double_9, double_11), MSIcZwI8Jmu(double_10, double_12));
						drawingContext_0.DrawLine(pen4, MSIcZwI8Jmu(double_9, double_12), MSIcZwI8Jmu(double_10, double_11));
					}
					else
					{
						drawingContext_0.DrawLine(pen4, MSIcZwI8Jmu(item.Boundary[0].X, item.Boundary[0].Y), MSIcZwI8Jmu(item.Boundary[2].X, item.Boundary[2].Y));
						drawingContext_0.DrawLine(pen4, MSIcZwI8Jmu(item.Boundary[1].X, item.Boundary[1].Y), MSIcZwI8Jmu(item.Boundary[3].X, item.Boundary[3].Y));
					}
					double double_13 = item.Boundary.Average((HtVec p) => p.X);
					double double_14 = item.Boundary.Average((HtVec p) => p.Y);
					point_ = MSIcZwI8Jmu(double_13, double_14);
				}
				FormattedText formattedText3 = new FormattedText("LỖ MỞ", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(point_.X - formattedText3.Width / 2.0 - 4.0, point_.Y - formattedText3.Height / 2.0 - 2.0, formattedText3.Width + 8.0, formattedText3.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(190, 10, 15, 24)), pen: new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 0.8), radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText3, new Point(point_.X - formattedText3.Width / 2.0, point_.Y - formattedText3.Height / 2.0));
			}
		}
		if (ViewModel.HasValidResults && ViewModel.IsShowForces && ViewModel.DisplayMode.StartsWith("shell"))
		{
			WN7cPHAl9PZ(drawingContext_0, engine, SogGqXryCy5);
		}
		PbpcZ8nluS4(drawingContext_0, engine);
		if (ViewModel.IsShowBeams)
		{
			bool flag4 = ViewModel?.IsCanvasLightMode ?? false;
			bool flag5 = ViewModel.DisplayMode.StartsWith("shell") && ViewModel.HasValidResults && ViewModel.IsShowForces;
			Color color;
			if (flag4)
			{
				color = ((!flag5) ? Color.FromRgb(29, 78, 216) : Color.FromRgb(37, 99, 235));
			}
			else
			{
				color = ((!flag5) ? Color.FromRgb(51, 65, 85) : Color.FromArgb(51, 148, 163, 184));
			}
			Pen pen7 = new Pen(new SolidColorBrush(color), (!flag5) ? 2.0 : 2.5);
			bool flag6 = !flag5 && (ViewModel.SelectedColumnColorMode == ColumnColorMode.Section || ViewModel.SelectedColumnColorMode == ColumnColorMode.Material || ViewModel.SelectedColumnColorMode == ColumnColorMode.Group);
			Pen pen8 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 3.0);
			Pen pen9 = new Pen(new SolidColorBrush(Color.FromArgb(90, 245, 158, 11)), 8.0);
			if (!flag4)
			{
				new Pen(new SolidColorBrush(Color.FromArgb(140, 226, 232, 240)), 0.8).DashStyle = DashStyles.Dash;
			}
			else
			{
				new Pen(new SolidColorBrush(Color.FromArgb(140, 100, 116, 139)), 0.8).DashStyle = DashStyles.Dash;
			}
			Brush brush6 = (flag4 ? new SolidColorBrush(Color.FromRgb(15, 23, 42)) : new SolidColorBrush(Color.FromRgb(148, 163, 184)));
			Brush brush7 = ((!flag4) ? new SolidColorBrush(Color.FromArgb(200, 15, 23, 42)) : Brushes.White);
			Pen pen10 = ((!flag4) ? new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 0.8) : new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 0.8));
			Pen pen11 = new Pen(new SolidColorBrush(Color.FromRgb(14, 165, 233)), 2.5);
			Pen pen12 = new Pen(new SolidColorBrush(Color.FromRgb(99, 102, 241)), 2.5);
			Pen pen13 = new Pen(new SolidColorBrush(Color.FromRgb(16, 185, 129)), 2.5);
			Pen pen14 = new Pen(new SolidColorBrush(Color.FromRgb(20, 184, 166)), 2.5);
			foreach (HtBeam item3 in engine.Beams.Where((HtBeam bm) => bm.Story == SogGqXryCy5))
			{
				if (item3.N1 == null || item3.N2 == null)
				{
					continue;
				}
				Point val6 = MSIcZwI8Jmu(item3.N1.X, item3.N1.Y);
				Point val7 = MSIcZwI8Jmu(item3.N2.X, item3.N2.Y);
				bool flag7;
				if (!(flag7 = ViewModel.SelectedBeam == item3 || ViewModel.SelectedBeams.Contains(item3)))
				{
					if (flag5)
					{
						Pen pen15 = new Pen(new SolidColorBrush(Color.FromRgb(37, 99, 235)), 1.5);
						drawingContext_0.DrawLine(pen15, val6, val7);
					}
					else if (!string.IsNullOrEmpty(item3.WindBoundaryGroup))
					{
						Pen pen16;
						switch (item3.WindBoundaryGroup)
						{
						case "Y_Minus":
						case "Y_Windward":
							pen16 = pen13;
							break;
						case "X_Plus":
						case "X_Leeward":
							pen16 = pen12;
							break;
						default:
							pen16 = pen7;
							break;
						case "X_Minus":
						case "X_Windward":
							pen16 = pen11;
							break;
						case "Y_Plus":
						case "Y_Leeward":
							pen16 = pen14;
							break;
						}
						Pen pen17 = pen16;
						drawingContext_0.DrawLine(pen17, val6, val7);
					}
					else
					{
						drawingContext_0.DrawLine((!flag6) ? pen7 : new Pen(new SolidColorBrush(ViewModel.PnLNpKFbkR2(item3)), 2.6), val6, val7);
					}
				}
				else
				{
					drawingContext_0.DrawLine(pen9, val6, val7);
					drawingContext_0.DrawLine(pen8, val6, val7);
				}
				if ((ViewModel.IsShowBeamSections || ViewModel.IsShowBeamLabels || !string.IsNullOrEmpty(item3.WindBoundaryGroup)) && !ViewModel.IsRebarSubTabMappingActive)
				{
					string text2 = "";
					if (ViewModel.IsShowBeamLabels && ViewModel.IsShowBeamSections)
					{
						text2 = item3.Name + " (" + item3.SectionDisplay + ")";
					}
					else if (ViewModel.IsShowBeamSections)
					{
						text2 = item3.SectionDisplay;
					}
					else
					{
						text2 = (ViewModel.IsShowBeamLabels ? item3.Name : item3.SectionDisplay);
					}
					if (!string.IsNullOrEmpty(item3.WindBoundaryGroup))
					{
						string text3;
						switch (item3.WindBoundaryGroup)
						{
						default:
							text3 = item3.WindBoundaryGroup;
							break;
						case "X_Leeward":
						case "X_Plus":
							text3 = "Biên X+";
							break;
						case "Y_Windward":
						case "Y_Minus":
							text3 = "Biên Y-";
							break;
						case "Y_Leeward":
						case "Y_Plus":
							text3 = "Biên Y+";
							break;
						case "X_Windward":
						case "X_Minus":
							text3 = "Biên X-";
							break;
						}
						string text4 = text3;
						text2 = "[" + text4 + "] " + text2;
					}
					Point val8 = new Point((val6.X + val7.X) / 2.0, (val6.Y + val7.Y) / 2.0);
					double num4 = val7.X - val6.X;
					double num5 = val7.Y - val6.Y;
					double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
					if (!(num6 <= 0.0))
					{
						double num7 = Math.Atan2(num5, num4) * 180.0 / Math.PI;
						if (num7 <= 90.0)
						{
							if (!(num7 >= -90.0))
							{
								num7 += 180.0;
							}
						}
						else
						{
							num7 -= 180.0;
						}
						double num8 = (0.0 - num5) / num6;
						double num9 = num4 / num6;
						Point val9 = new Point(val8.X + num8 * 10.0, val8.Y + num9 * 10.0);
						FormattedText formattedText4 = new FormattedText(text2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, (!flag4) ? 8.5 : 10.5, (!flag7) ? brush6 : new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.0);
						Rect rectangle3 = new Rect(val9.X - formattedText4.Width / 2.0 - 3.0, val9.Y - formattedText4.Height / 2.0 - 1.0, formattedText4.Width + 6.0, formattedText4.Height + 2.0);
						drawingContext_0.PushTransform(new RotateTransform(num7, val9.X, val9.Y));
						drawingContext_0.DrawRoundedRectangle(brush7, pen10, rectangle3, 2.0, 2.0);
						drawingContext_0.DrawText(formattedText4, new Point(val9.X - formattedText4.Width / 2.0, val9.Y - formattedText4.Height / 2.0));
						drawingContext_0.Pop();
					}
				}
				if (ViewModel.IsShowBeamLocalAxes && item3.N1 != null && item3.N2 != null)
				{
					Point point_2 = new Point((val6.X + val7.X) / 2.0, (val6.Y + val7.Y) / 2.0);
					uFYcPqCkWGi(drawingContext_0, point_2, val6, val7);
				}
			}
		}
		if (ViewModel.IsShowColumns)
		{
			bool flag8 = ViewModel?.IsCanvasLightMode ?? false;
			bool flag9 = ViewModel.DisplayMode.StartsWith("shell") && ViewModel.HasValidResults && ViewModel.IsShowForces;
			Brush brush8;
			if (flag8)
			{
				brush8 = new SolidColorBrush(Color.FromRgb(224, 242, 254));
			}
			else
			{
				brush8 = (flag9 ? new SolidColorBrush(Color.FromRgb(37, 99, 235)) : new SolidColorBrush(Color.FromRgb(30, 41, 59)));
			}
			Pen pen18 = ((!flag8) ? new Pen(new SolidColorBrush((!flag9) ? Color.FromRgb(100, 116, 139) : Color.FromRgb(30, 64, 175)), (!flag9) ? 1.2 : 1.0) : new Pen(new SolidColorBrush(Color.FromRgb(2, 132, 199)), 1.3));
			Pen pen19 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.5);
			Pen pen20 = new Pen(new SolidColorBrush(Color.FromArgb(90, 245, 158, 11)), 5.0);
			Brush foreground = ((!flag8) ? new SolidColorBrush(Color.FromRgb(148, 163, 184)) : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
			Brush foreground2 = (flag8 ? new SolidColorBrush(Color.FromRgb(3, 105, 161)) : new SolidColorBrush(Color.FromRgb(56, 189, 248)));
			List<HtColumn> list = engine.Columns.Where((HtColumn c) => c.Story == SogGqXryCy5).ToList();
			bool flag10 = false;
			if (list.Count == 0 || (ViewModel != null && ViewModel.iyyNYL8vejQ(SogGqXryCy5)))
			{
				double kgFGqWdJjDX = engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == SogGqXryCy5)?.Elevation ?? ((engine.Columns.Count <= 0) ? 0.0 : engine.Columns.Min((HtColumn c) => c.NBot?.Z ?? 0.0));
				List<HtColumn> list2 = engine.Columns.Where((HtColumn c) =>
				{
					if (c.NTop != null && !(Math.Abs(c.NTop.Z - kgFGqWdJjDX) >= 0.5))
					{
						return true;
					}
					return c.NBot != null && Math.Abs(c.NBot.Z - kgFGqWdJjDX) < 0.5;
				}).ToList();
				if (list2.Count > 0)
				{
					list = list2;
					flag10 = list.All((HtColumn c) => c.NBot != null && Math.Abs(c.NBot.Z - kgFGqWdJjDX) < 0.5);
				}
			}
			foreach (HtColumn item4 in list)
			{
				HtNode htNode = ((flag10 && item4.NBot != null) ? item4.NBot : (item4.NTop ?? item4.NBot));
				if (htNode != null)
				{
					Point point_3 = MSIcZwI8Jmu(htNode.X, htNode.Y);
					double num10 = item4.RotationDeg * Math.PI / 180.0;
					double num11 = Math.Cos(num10);
					double num12 = Math.Sin(num10);
					double num13 = item4.Width * 0.5;
					double num14 = item4.Height * 0.5;
					double num15 = num13 * num11;
					double num16 = num13 * num12;
					double num17 = num14 * (0.0 - num12);
					double num18 = num14 * num11;
					Point startPoint = MSIcZwI8Jmu(htNode.X + num15 + num17, htNode.Y + num16 + num18);
					Point point = MSIcZwI8Jmu(htNode.X - num15 + num17, htNode.Y - num16 + num18);
					Point point2 = MSIcZwI8Jmu(htNode.X - num15 - num17, htNode.Y - num16 - num18);
					Point point3 = MSIcZwI8Jmu(htNode.X + num15 - num17, htNode.Y + num16 - num18);
					StreamGeometry streamGeometry4 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
					{
						streamGeometryContext4.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext4.LineTo(point, isStroked: true, isSmoothJoin: false);
						streamGeometryContext4.LineTo(point2, isStroked: true, isSmoothJoin: false);
						streamGeometryContext4.LineTo(point3, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry4).Freeze();
					bool flag11 = ViewModel.SelectedColumn == item4 || ViewModel.SelectedColumns.Contains(item4);
					Brush brush9 = ((!flag9) ? new SolidColorBrush(ViewModel.jOYNpa9OwvG(item4)) : brush8);
					if (flag11)
					{
						drawingContext_0.DrawGeometry(null, pen20, streamGeometry4);
					}
					drawingContext_0.DrawGeometry(brush9, flag11 ? pen19 : pen18, streamGeometry4);
					double num19 = point_3.Y + Math.Max(item4.Width, item4.Height) * QuVcRyaqDjK / 2.0 + 2.0;
					if (ViewModel.IsShowColumnLabels)
					{
						FormattedText formattedText5 = new FormattedText((!string.IsNullOrEmpty(item4.GroupName) && !item4.Name.Contains(item4.GroupName)) ? ("[" + item4.GroupName + "] " + item4.Name) : item4.Name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, (!flag8) ? 9.0 : 10.5, foreground, 1.0);
						drawingContext_0.DrawText(formattedText5, new Point(point_3.X - formattedText5.Width / 2.0, num19));
						num19 += formattedText5.Height;
					}
					if (ViewModel.IsShowColumnSections)
					{
						FormattedText formattedText6 = new FormattedText(item4.SectionDisplay, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, flag8 ? 9.5 : 8.0, foreground2, 1.0);
						drawingContext_0.DrawText(formattedText6, new Point(point_3.X - formattedText6.Width / 2.0, num19));
						num19 += formattedText6.Height;
					}
					if ((ViewModel.ShowColLabelRebar || ViewModel.IsShowColumnRebar) && item4.IsDesigned && !string.IsNullOrEmpty(item4.RebarDisplay))
					{
						FormattedText formattedText7 = new FormattedText((!ViewModel.IsShowColumnLabels && !string.IsNullOrEmpty(item4.GroupName)) ? ("[" + item4.GroupName + "] " + item4.RebarDisplay) : item4.RebarDisplay, foreground: (!flag8) ? new SolidColorBrush(Color.FromRgb(52, 211, 153)) : new SolidColorBrush(Color.FromRgb(5, 150, 105)), culture: CultureInfo.InvariantCulture, flowDirection: FlowDirection.LeftToRight, typeface: EqmcJVN4PtL, emSize: flag8 ? 10.5 : 8.5, pixelsPerDip: 1.0);
						drawingContext_0.DrawText(formattedText7, new Point(point_3.X - formattedText7.Width / 2.0, num19));
						num19 += formattedText7.Height;
					}
					if (ViewModel.IsShowColumnAs && item4.IsDesigned && item4.AsRequiredCm2 > 0.0)
					{
						FormattedText formattedText8 = new FormattedText(item4.AsDisplay, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.0, new SolidColorBrush(Color.FromRgb(251, 191, 36)), 1.0);
						drawingContext_0.DrawText(formattedText8, new Point(point_3.X - formattedText8.Width / 2.0, num19));
						num19 += formattedText8.Height;
					}
					if ((ViewModel.ShowColLabelFS || ViewModel.IsShowColumnFs) && item4.IsDesigned && item4.SafetyFactor > 0.0)
					{
						Brush foreground3 = new SolidColorBrush(HTAnalysisViewModel.XsuNF84p7Fs(item4.SafetyFactor));
						FormattedText formattedText9 = new FormattedText($"FS = {item4.SafetyFactor:F2}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, foreground3, 1.0);
						drawingContext_0.DrawText(formattedText9, new Point(point_3.X - formattedText9.Width / 2.0, num19));
						num19 += formattedText9.Height;
					}
					if (ViewModel.ShowColLabelMu && item4.IsDesigned && !(item4.SteelRatio <= 0.0))
					{
						FormattedText formattedText10 = new FormattedText($"μ = {item4.SteelRatio:F2}%", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, new SolidColorBrush(Color.FromRgb(147, 197, 253)), 1.0);
						drawingContext_0.DrawText(formattedText10, new Point(point_3.X - formattedText10.Width / 2.0, num19));
						num19 += formattedText10.Height;
					}
					if (ViewModel.IsShowColumnLocalAxes)
					{
						V7IcPgWZvrC(drawingContext_0, point_3, item4.RotationDeg);
					}
				}
			}
		}
		if (ViewModel.IsShowWallLocalAxes)
		{
			foreach (HtShellQuad item5 in engine.ShellMesh.Where((HtShellQuad q) => q.Story == SogGqXryCy5))
			{
				if (item5.Vertices.Length == 4 && Math.Abs(item5.Vertices[0].Z - item5.Vertices[2].Z) > 0.1)
				{
					double double_15 = item5.Vertices.Average((HtVec v) => v.X);
					double double_16 = item5.Vertices.Average((HtVec v) => v.Y);
					Point point_4 = MSIcZwI8Jmu(double_15, double_16);
					HtVec htVec = item5.Vertices[1] - item5.Vertices[0];
					double double_17 = Math.Atan2(htVec.Y, htVec.X) * 180.0 / Math.PI;
					u58cPalEVBV(drawingContext_0, point_4, double_17);
				}
			}
			foreach (FemLoadArea noneArea in engine.NoneAreas)
			{
				if (Math.Abs(noneArea.ARWNGhsWi4f().Z) < 0.3 && noneArea.Boundary.Count >= 3)
				{
					double double_18 = noneArea.Boundary.Average((HtVec p) => p.X);
					double double_19 = noneArea.Boundary.Average((HtVec p) => p.Y);
					Point point_5 = MSIcZwI8Jmu(double_18, double_19);
					HtVec htVec2 = noneArea.Boundary[1] - noneArea.Boundary[0];
					double double_20 = Math.Atan2(htVec2.Y, htVec2.X) * 180.0 / Math.PI;
					u58cPalEVBV(drawingContext_0, point_5, double_20);
				}
			}
		}
		if (ViewModel.IsShowFemMesh && engine.ShellMesh.Count > 0)
		{
			Pen pen21 = new Pen(new SolidColorBrush(Color.FromArgb(90, 56, 189, 248)), 0.8)
			{
				DashStyle = DashStyles.Dash
			};
			foreach (HtShellQuad item6 in engine.ShellMesh.Where((HtShellQuad q) => q.Story == SogGqXryCy5 && kvFcPsUpxVv(q)))
			{
				Point val10 = MSIcZwI8Jmu(item6.P1.X, item6.P1.Y);
				Point val11 = MSIcZwI8Jmu(item6.P2.X, item6.P2.Y);
				Point val12 = MSIcZwI8Jmu(item6.P3.X, item6.P3.Y);
				Point val13 = MSIcZwI8Jmu(item6.P4.X, item6.P4.Y);
				drawingContext_0.DrawLine(pen21, val10, val11);
				drawingContext_0.DrawLine(pen21, val11, val12);
				drawingContext_0.DrawLine(pen21, val12, val13);
				drawingContext_0.DrawLine(pen21, val13, val10);
			}
		}
		if (ViewModel.IsShowSupports)
		{
			double num20 = ((engine.Columns.Count <= 0) ? 0.0 : engine.Columns.Min((HtColumn c) => c.NBot?.Z ?? 0.0));
			double num21 = engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == SogGqXryCy5)?.Elevation ?? double.NaN;
			if (SogGqXryCy5 == 0 || (!double.IsNaN(num21) && Math.Abs(num21 - num20) < 0.2))
			{
				Pen pen22 = new Pen(new SolidColorBrush(Color.FromRgb(244, 63, 94)), 1.2);
				Brush brush10 = new SolidColorBrush(Color.FromArgb(100, 244, 63, 94));
				Pen pen23 = new Pen(new SolidColorBrush(Color.FromRgb(244, 63, 94)), 0.8);
				foreach (HtColumn column in engine.Columns)
				{
					if (column.NBot != null && Math.Abs(column.NBot.Z - num20) < 0.2)
					{
						Point val14 = MSIcZwI8Jmu(column.NBot.X, column.NBot.Y);
						double num22 = 12.0;
						Rect rectangle4 = new Rect(val14.X - 6.0, val14.Y - 6.0, num22, num22);
						drawingContext_0.DrawRectangle(brush10, pen22, rectangle4);
						drawingContext_0.DrawLine(pen23, rectangle4.TopLeft, rectangle4.BottomRight);
						drawingContext_0.DrawLine(pen23, rectangle4.BottomLeft, rectangle4.TopRight);
					}
				}
			}
		}
		if (ViewModel.IsShowNodes)
		{
			Brush brush11 = new SolidColorBrush(Color.FromRgb(56, 189, 248));
			Pen pen24 = new Pen(new SolidColorBrush(Color.FromArgb(140, 186, 230, 253)), 1.0);
			Brush brush12 = new SolidColorBrush(Color.FromRgb(186, 230, 253));
			double num23 = engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == SogGqXryCy5)?.Elevation ?? double.NaN;
			foreach (HtNode node in engine.Nodes)
			{
				if (node.Story == SogGqXryCy5 || (!double.IsNaN(num23) && Math.Abs(node.Z - num23) < 0.5))
				{
					Point center = MSIcZwI8Jmu(node.X, node.Y);
					bool flag12;
					if (flag12 = ViewModel.SelectedNodes.Contains(node))
					{
						Pen pen25 = new Pen(new SolidColorBrush(Color.FromArgb(140, 245, 158, 11)), 6.0);
						drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(245, 158, 11)), pen25, center, 4.5, 4.5);
					}
					else
					{
						drawingContext_0.DrawEllipse(brush11, pen24, center, 3.2, 3.2);
					}
					FormattedText formattedText11 = new FormattedText($"{node.Id}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.5, (!flag12) ? brush12 : new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.0);
					drawingContext_0.DrawText(formattedText11, new Point(center.X + 4.0, center.Y - 5.0));
				}
			}
		}
		if (ViewModel.IsShowLoads || ViewModel.IsModule3Loads)
		{
			ThkcPN3PaeV(drawingContext_0, engine, SogGqXryCy5, ViewModel.ActiveCase, ViewModel.IsShowLoadValues);
		}
		if (ViewModel.HasValidResults && ViewModel.IsShowForces)
		{
			double diagramScale = ViewModel.DiagramScale;
			bool isFillDiagram = ViewModel.IsFillDiagram;
			bool isShowValues = ViewModel.IsShowValues;
			if (ViewModel.DisplayMode == "M3")
			{
				fq4cZ4xilYN(drawingContext_0, engine, SogGqXryCy5, diagramScale, isFillDiagram, isShowValues);
			}
			else if (!(ViewModel.DisplayMode == "V2"))
			{
				if (ViewModel.DisplayMode == "T")
				{
					D5xcZzpe59V(drawingContext_0, engine, SogGqXryCy5, diagramScale, isFillDiagram, isShowValues);
				}
				else if (ViewModel.DisplayMode == "N")
				{
					IFpcPV7pB4b(drawingContext_0, engine, SogGqXryCy5);
				}
				else if (!(ViewModel.DisplayMode == "colM3") && !(ViewModel.DisplayMode == "colM2"))
				{
					ViewModel.DisplayMode.StartsWith("shell");
				}
				else
				{
					kS2cPnqe5IJ(drawingContext_0, engine, SogGqXryCy5, ViewModel.DisplayMode);
				}
			}
			else
			{
				L0dcZtq5AYp(drawingContext_0, engine, SogGqXryCy5, diagramScale, isFillDiagram, isShowValues);
			}
		}
		MorcPDxH8Tt(drawingContext_0, engine, SogGqXryCy5);
		oJucP3qmlno(drawingContext_0, engine, SogGqXryCy5);
		JXrcPvhZcd5(drawingContext_0);
		if (((flag2 | flag) || (ViewModel.IsRebarSubTabMappingActive && ViewModel.BeamSpanMappingResults.Count > 0)) && (ViewModel.BeamChainMappingGroups.Count > 0 || ViewModel.BeamSpanMappingResults.Count > 0))
		{
			GH9cZ7T7pBF(drawingContext_0);
		}
		bbDcZ1yLiJD(drawingContext_0);
		bool num24 = ViewModel != null && ViewModel.iyyNYL8vejQ(SogGqXryCy5);
		bool flag13 = ViewModel != null && (ViewModel.IsModule8Foundation || ViewModel.IsModule9StripFooting || ViewModel.IsModule10SingleFooting || ViewModel.IsDockTabFoundationActive);
		if (!num24)
		{
			return;
		}
		if (!flag13)
		{
			HTAnalysisViewModel viewModel = ViewModel;
			if (viewModel == null || !viewModel.IsModule6Rebar)
			{
				HTAnalysisViewModel viewModel2 = ViewModel;
				if (viewModel2 == null || !viewModel2.IsShowBeamRebar)
				{
					return;
				}
			}
		}
		A6ocPKL6f2P(drawingContext_0);
	}

	private void bbDcZ1yLiJD(DrawingContext drawingContext_0)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null || (ViewModel.SelectedColumnColorMode != ColumnColorMode.Section && ViewModel.SelectedColumnColorMode != ColumnColorMode.Material) || (ViewModel.HasValidResults && ViewModel.IsShowForces && ViewModel.DisplayMode != null && ViewModel.DisplayMode.StartsWith("shell")))
		{
			return;
		}
		List<KeyValuePair<string, Color>> list = ViewModel.DyNNtQxIQ49();
		if (list.Count != 0)
		{
			int num = Math.Min(list.Count, 14);
			double num2 = 200.0;
			double num3 = Math.Max(10.0, ActualWidth - num2 - 14.0);
			double num4 = 16.0;
			double num5 = 26.0 + (double)num * 15.0 + ((list.Count <= num) ? 0.0 : 15.0) + 6.0;
			drawingContext_0.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(225, 15, 23, 42)), new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0), new Rect(num3, num4, num2, num5), 4.0, 4.0);
			FormattedText formattedText = new FormattedText(ViewModel.SectionColorLegendTitle, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, new SolidColorBrush(Color.FromRgb(251, 191, 36)), 1.0);
			drawingContext_0.DrawText(formattedText, new Point(num3 + (num2 - formattedText.Width) / 2.0, num4 + 6.0));
			SolidColorBrush foreground = new SolidColorBrush(Color.FromRgb(226, 232, 240));
			Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(120, 0, 0, 0)), 0.5);
			double num6 = num4 + 24.0;
			for (int i = 0; i < num; i++)
			{
				drawingContext_0.DrawRectangle(new SolidColorBrush(list[i].Value), pen, new Rect(num3 + 12.0, num6 + 2.0, 10.0, 10.0));
				drawingContext_0.DrawText(new FormattedText(list[i].Key, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.5, foreground, 1.0), new Point(num3 + 28.0, num6));
				num6 += 15.0;
			}
			if (list.Count > num)
			{
				drawingContext_0.DrawText(new FormattedText($"... và {list.Count - num} mục khác", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.5, foreground, 1.0), new Point(num3 + 28.0, num6));
			}
		}
	}

	private void GH9cZ7T7pBF(DrawingContext drawingContext_0)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1218: Unknown result type (might be due to invalid IL or missing references)
		//IL_121a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_109b: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1143: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0804: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Unknown result type (might be due to invalid IL or missing references)
		//IL_0760: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c35: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass64_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass64_0();
		if (ViewModel == null || (ViewModel.BeamChainMappingGroups.Count == 0 && ViewModel.BeamSpanMappingResults.Count == 0))
		{
			return;
		}
		CS_0024_003C_003E8__locals11.pjGGqu5G9u9 = ViewModel.ActiveStory;
		HtLevel htLevel = ViewModel.Engine?.Levels?.FirstOrDefault((HtLevel l) => l.StoryIndex == CS_0024_003C_003E8__locals11.pjGGqu5G9u9);
		object obj;
		if (htLevel != null)
		{
			obj = htLevel.Name;
			if (obj != null)
			{
				goto IL_0dbe;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0dbe;
		IL_0ca7:
		object obj2;
		string text = (string)obj2;
		Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(165, 100, 116, 139)), 2.0)
		{
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round
		};
		Brush foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184));
		Brush brush = new SolidColorBrush(Color.FromArgb(200, 15, 23, 42));
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(80, 51, 65, 85)), 0.8);
		BeamChainMatchRow beamChainMatchRow2;
		foreach (BeamChainMatchRow beamChainMappingGroup in ViewModel.BeamChainMappingGroups)
		{
			if (!CS_0024_003C_003E8__locals11.SauGq5vjIg6(beamChainMappingGroup) || beamChainMappingGroup == beamChainMatchRow2 || (!string.IsNullOrEmpty(text) && beamChainMappingGroup.ChainName == text))
			{
				continue;
			}
			foreach (BeamSpanMatchRow span in beamChainMappingGroup.Spans)
			{
				if (Math.Abs(span.X1 - span.X2) >= 0.001 || !(Math.Abs(span.Y1 - span.Y2) < 0.001))
				{
					Point point = MSIcZwI8Jmu(span.X1, span.Y1);
					Point point2 = MSIcZwI8Jmu(span.X2, span.Y2);
					drawingContext_0.DrawLine(pen, point, point2);
				}
			}
			if (beamChainMappingGroup.Spans.Count > 0)
			{
				BeamSpanMatchRow beamSpanMatchRow2 = beamChainMappingGroup.Spans[beamChainMappingGroup.Spans.Count / 2];
				Point val = MSIcZwI8Jmu(beamSpanMatchRow2.X1, beamSpanMatchRow2.Y1);
				Point val2 = MSIcZwI8Jmu(beamSpanMatchRow2.X2, beamSpanMatchRow2.Y2);
				Point val3 = new Point((val.X + val2.X) * 0.5, (val.Y + val2.Y) * 0.5);
				FormattedText formattedText = new FormattedText(beamChainMappingGroup.ChainName, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.5, foreground, 1.0);
				Rect rectangle = new Rect(val3.X - formattedText.Width / 2.0 - 4.0, val3.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 8.0, formattedText.Height + 2.0);
				drawingContext_0.DrawRoundedRectangle(brush, pen2, rectangle, 2.0, 2.0);
				drawingContext_0.DrawText(formattedText, new Point(val3.X - formattedText.Width / 2.0, val3.Y - formattedText.Height / 2.0));
			}
		}
		if (beamChainMatchRow2 == null || !CS_0024_003C_003E8__locals11.SauGq5vjIg6(beamChainMatchRow2))
		{
			return;
		}
		bool flag;
		Color color = ((flag = beamChainMatchRow2.MatchStatus == "MATCHED") ? Color.FromRgb(16, 185, 129) : Color.FromRgb(239, 68, 68));
		Pen pen3 = new Pen(new SolidColorBrush(color), 3.5)
		{
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round
		};
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)), 1.2)
		{
			DashStyle = DashStyles.Dash
		};
		foreach (BeamSpanMatchRow span2 in beamChainMatchRow2.Spans)
		{
			if (!(Math.Abs(span2.X1 - span2.X2) >= 0.001) && Math.Abs(span2.Y1 - span2.Y2) < 0.001)
			{
				continue;
			}
			Point point3 = MSIcZwI8Jmu(span2.X1, span2.Y1);
			Point point4 = MSIcZwI8Jmu(span2.X2, span2.Y2);
			drawingContext_0.DrawLine(pen3, point3, point4);
			if (ViewModel.SelectedBeamSpanMappingResult == span2)
			{
				drawingContext_0.DrawLine(pen4, point3, point4);
			}
			if (span2.InnerFemDivisions != null && span2.InnerFemDivisions.Count > 0)
			{
				double num = point4.X - point3.X;
				double num2 = point4.Y - point3.Y;
				foreach (double innerFemDivision in span2.InnerFemDivisions)
				{
					if (!(innerFemDivision <= 0.05) && !(innerFemDivision >= 0.95))
					{
						double num3 = point3.X + num * innerFemDivision;
						double num4 = point3.Y + num2 * innerFemDivision;
						drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)), null, new Point(num3, num4), 2.5, 2.5);
					}
				}
			}
			double num5 = point4.X - point3.X;
			double num6 = point4.Y - point3.Y;
			double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
			if (!(num7 > 15.0))
			{
				continue;
			}
			double num8 = (0.0 - num6) / num7;
			double num9 = num5 / num7;
			Point val4 = new Point((point3.X + point4.X) * 0.5, (point3.Y + point4.Y) * 0.5);
			Point val5 = new Point(val4.X + num8 * 12.0, val4.Y + num9 * 12.0);
			double num10 = Math.Atan2(num6, num5) * 180.0 / Math.PI;
			if (num10 <= 90.0)
			{
				if (!(num10 >= -90.0))
				{
					num10 += 180.0;
				}
			}
			else
			{
				num10 -= 180.0;
			}
			FormattedText formattedText2 = new FormattedText($"Nhip {span2.SpanIndex + 1}: L={span2.SpanLengthM * 1000.0:F0}mm", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(251, 191, 36)), 1.0);
			Rect rectangle2 = new Rect(val5.X - formattedText2.Width * 0.5 - 3.0, val5.Y - formattedText2.Height * 0.5 - 1.0, formattedText2.Width + 6.0, formattedText2.Height + 2.0);
			drawingContext_0.PushTransform(new RotateTransform(num10, val5.X, val5.Y));
			drawingContext_0.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(230, 15, 23, 42)), new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 0.8), rectangle2, 2.0, 2.0);
			drawingContext_0.DrawText(formattedText2, new Point(val5.X - formattedText2.Width * 0.5, val5.Y - formattedText2.Height * 0.5));
			drawingContext_0.Pop();
		}
		double num11 = ((beamChainMatchRow2.Spans.Count <= 0) ? 0.0 : beamChainMatchRow2.Spans.Sum((BeamSpanMatchRow s) => s.SpanLengthM));
		foreach (BeamSupportNode node in beamChainMatchRow2.Nodes)
		{
			double num12 = 0.0;
			double num13 = 0.0;
			if (num11 <= 0.001)
			{
				num12 = beamChainMatchRow2.X1;
				num13 = beamChainMatchRow2.Y1;
			}
			else
			{
				double num14 = Math.Max(0.0, Math.Min(1.0, node.PositionM / num11));
				num12 = beamChainMatchRow2.X1 + num14 * (beamChainMatchRow2.X2 - beamChainMatchRow2.X1);
				num13 = beamChainMatchRow2.Y1 + num14 * (beamChainMatchRow2.Y2 - beamChainMatchRow2.Y1);
			}
			Point val6 = MSIcZwI8Jmu(num12, num13);
			node.ScreenX = val6.X;
			node.ScreenY = val6.Y;
			if (!node.IsLocked)
			{
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(new Point(val6.X, val6.Y - 7.0), isFilled: true, isClosed: true);
					streamGeometryContext.LineTo(new Point(val6.X + 7.0, val6.Y), isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(new Point(val6.X, val6.Y + 7.0), isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(new Point(val6.X - 7.0, val6.Y), isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry).Freeze();
				string text2 = "G";
				Brush brush2;
				Pen pen5;
				if (!(node.Role == "SUPPORT"))
				{
					if (!(node.Role == "SECONDARY"))
					{
						if (node.Role == "PLANTING_COLUMN")
						{
							brush2 = new SolidColorBrush(Color.FromRgb(180, 83, 9));
							pen5 = new Pen(new SolidColorBrush(Color.FromRgb(251, 191, 36)), 1.5);
							text2 = "T";
						}
						else if (node.Role == "DELETED")
						{
							brush2 = new SolidColorBrush(Color.FromRgb(51, 65, 85));
							pen5 = new Pen(new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.5);
							text2 = "X";
						}
						else
						{
							brush2 = new SolidColorBrush(Color.FromRgb(120, 53, 15));
							pen5 = new Pen(new SolidColorBrush(Color.FromRgb(252, 211, 77)), 1.5);
							text2 = "C";
						}
					}
					else
					{
						brush2 = new SolidColorBrush(Color.FromRgb(6, 95, 70));
						pen5 = new Pen(new SolidColorBrush(Color.FromRgb(52, 211, 153)), 1.5);
						text2 = "P";
					}
				}
				else
				{
					brush2 = new SolidColorBrush(Color.FromRgb(153, 27, 27));
					pen5 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.5);
					text2 = "G";
				}
				if (iQ2cRE6P0Mq == node)
				{
					Pen pen6 = new Pen(new SolidColorBrush(Color.FromArgb(200, 245, 158, 11)), 3.5);
					drawingContext_0.DrawGeometry(null, pen6, streamGeometry);
				}
				drawingContext_0.DrawGeometry(brush2, pen5, streamGeometry);
				FormattedText formattedText3 = new FormattedText(text2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 7.5, new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)), 1.0);
				drawingContext_0.DrawText(formattedText3, new Point(val6.X - formattedText3.Width * 0.5, val6.Y - formattedText3.Height * 0.5));
			}
			else
			{
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val6.X - 4.5, val6.Y - 4.5, 9.0, 9.0), brush: new SolidColorBrush(Color.FromRgb(30, 41, 59)), pen: new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.2), radiusX: 1.0, radiusY: 1.0);
			}
		}
		if (beamChainMatchRow2.Spans.Count > 0)
		{
			BeamSpanMatchRow beamSpanMatchRow3 = beamChainMatchRow2.Spans.First();
			BeamSpanMatchRow beamSpanMatchRow4 = beamChainMatchRow2.Spans.Last();
			Point val7 = MSIcZwI8Jmu(beamSpanMatchRow3.X1, beamSpanMatchRow3.Y1);
			Point val8 = MSIcZwI8Jmu(beamSpanMatchRow4.X2, beamSpanMatchRow4.Y2);
			Point val9 = new Point((val7.X + val8.X) * 0.5, (val7.Y + val8.Y) * 0.5);
			double num15 = val8.X - val7.X;
			double num16 = val8.Y - val7.Y;
			double num17 = Math.Sqrt(num15 * num15 + num16 * num16);
			double num18 = ((num17 <= 1.0) ? 0.0 : ((0.0 - num16) / num17));
			double num19 = ((num17 <= 1.0) ? (-1.0) : (num15 / num17));
			Point val10 = new Point(val9.X + num18 * 22.0, val9.Y + num19 * 22.0);
			FormattedText formattedText4 = new FormattedText($"{beamChainMatchRow2.ChainName} | {beamChainMatchRow2.RevitSpansCount} nhịp", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, new SolidColorBrush(Color.FromRgb(248, 250, 252)), 1.0);
			string textToFormat = ((!flag) ? "⚠ Lệch nhịp" : "✓ Khớp");
			Brush foreground2 = ((!flag) ? new SolidColorBrush(Color.FromRgb(248, 113, 113)) : new SolidColorBrush(Color.FromRgb(52, 211, 153)));
			Brush brush3 = (flag ? new SolidColorBrush(Color.FromArgb(220, 6, 95, 70)) : new SolidColorBrush(Color.FromArgb(220, 127, 29, 29)));
			FormattedText formattedText5 = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, foreground2, 1.0);
			FormattedText formattedText6 = new FormattedText($"FEM: {beamChainMatchRow2.FemChainName} ({beamChainMatchRow2.FemSpansCount} nhịp)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.0, new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.0);
			double num20 = Math.Max(formattedText4.Width + formattedText5.Width + 24.0, formattedText6.Width + 14.0);
			double num21 = formattedText4.Height + formattedText6.Height + 10.0;
			Rect rectangle3 = new Rect(val10.X - num20 * 0.5, val10.Y - num21 * 0.5, num20, num21);
			Brush brush4 = new SolidColorBrush(Color.FromArgb(240, 15, 23, 42));
			Pen pen7 = new Pen(new SolidColorBrush(color), 1.0);
			drawingContext_0.DrawRoundedRectangle(brush4, pen7, rectangle3, 4.0, 4.0);
			double num22 = rectangle3.Y + 4.0;
			drawingContext_0.DrawText(formattedText4, new Point(rectangle3.X + 6.0, num22));
			double num23 = rectangle3.X + 6.0 + formattedText4.Width + 6.0;
			Rect rectangle4 = new Rect(num23, num22 - 1.0, formattedText5.Width + 8.0, formattedText5.Height + 2.0);
			drawingContext_0.DrawRoundedRectangle(brush3, null, rectangle4, 3.0, 3.0);
			drawingContext_0.DrawText(formattedText5, new Point(num23 + 4.0, num22));
			double num24 = num22 + formattedText4.Height + 2.0;
			drawingContext_0.DrawText(formattedText6, new Point(rectangle3.X + 6.0, num24));
		}
		return;
		IL_0dbe:
		CS_0024_003C_003E8__locals11.uimGq1WZIye = (string)obj;
		beamChainMatchRow2 = ViewModel.SelectedBeamChainMappingGroup;
		if (beamChainMatchRow2 != null && !CS_0024_003C_003E8__locals11.SauGq5vjIg6(beamChainMatchRow2))
		{
			beamChainMatchRow2 = null;
		}
		if (beamChainMatchRow2 == null && ViewModel.BeamChainMappingGroups.Count > 0)
		{
			beamChainMatchRow2 = ViewModel.BeamChainMappingGroups.FirstOrDefault((BeamChainMatchRow g) =>
			{
				if (g.StoryIndex >= 0)
				{
					return g.StoryIndex == CS_0024_003C_003E8__locals11.pjGGqu5G9u9;
				}
				if (g.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW)
				{
					return tEVBk5Gb89e7Wet6HiBW.Story == CS_0024_003C_003E8__locals11.pjGGqu5G9u9;
				}
				return string.IsNullOrEmpty(g.Story) || string.IsNullOrEmpty(CS_0024_003C_003E8__locals11.uimGq1WZIye) || string.Equals(g.Story, CS_0024_003C_003E8__locals11.uimGq1WZIye, StringComparison.OrdinalIgnoreCase) || g.Story.Contains(CS_0024_003C_003E8__locals11.uimGq1WZIye);
			});
			if (beamChainMatchRow2 != null)
			{
				ViewModel.SelectedBeamChainMappingGroup = beamChainMatchRow2;
			}
		}
		if (beamChainMatchRow2 != null)
		{
			obj2 = beamChainMatchRow2.ChainName;
			if (obj2 != null)
			{
				goto IL_0ca7;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = ViewModel.SelectedBeamSpanMappingResult?.ChainName;
		goto IL_0ca7;
	}

	private void j1ScZOVmSlZ(DrawingContext drawingContext_0)
	{
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0901: Unknown result type (might be due to invalid IL or missing references)
		//IL_092d: Unknown result type (might be due to invalid IL or missing references)
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_106e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1073: Unknown result type (might be due to invalid IL or missing references)
		//IL_1086: Unknown result type (might be due to invalid IL or missing references)
		//IL_108b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a06: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1231: Unknown result type (might be due to invalid IL or missing references)
		//IL_127f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1797: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_17dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14db: Unknown result type (might be due to invalid IL or missing references)
		//IL_1529: Unknown result type (might be due to invalid IL or missing references)
		//IL_1603: Unknown result type (might be due to invalid IL or missing references)
		//IL_160d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1649: Unknown result type (might be due to invalid IL or missing references)
		HtFemEngine engine = ViewModel.Engine;
		HtGridLine htGridLine = ViewModel.SelectedElevationGrid;
		if (htGridLine == null)
		{
			htGridLine = engine.Grids.FirstOrDefault();
		}
		if (htGridLine == null)
		{
			htGridLine = new HtGridLine
			{
				Name = "A",
				X1 = 0.0,
				Y1 = 0.0,
				X2 = 14.75,
				Y2 = 0.0
			};
		}
		double num = htGridLine.X2 - htGridLine.X1;
		double num2 = htGridLine.Y2 - htGridLine.Y1;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 0.001))
		{
			num3 = 1.0;
			num = 1.0;
			num2 = 0.0;
		}
		double num4 = num / num3;
		double num5 = num2 / num3;
		double num6 = 0.0 - num5;
		double num7 = num4;
		double num8 = ((engine.Levels.Count <= 0) ? 0.0 : engine.Levels.Min((HtLevel l) => l.Elevation));
		double num9 = ((engine.Levels.Count <= 0) ? 6.84 : engine.Levels.Max((HtLevel l) => l.Elevation));
		double HrtGqOVb2qi = ((NjmcR8rEbr1 == 0.0) ? (num3 / 2.0) : NjmcR8rEbr1);
		double WflGqqnK1HF = ((Fv9cR55f5uA == 0.0) ? ((num8 + num9) / 2.0) : Fv9cR55f5uA);
		bool flag = ViewModel?.IsCanvasLightMode ?? false;
		FormattedText formattedText = new FormattedText($"MẶT ĐỨNG KHUNG TRỤC: {htGridLine.Name}  |  TỔ HỢP: {ViewModel.ActiveCase}  |  {ViewModel.DisplayModeTitle}", foreground: (!flag) ? new SolidColorBrush(Color.FromRgb(56, 189, 248)) : new SolidColorBrush(Color.FromRgb(2, 132, 199)), culture: CultureInfo.InvariantCulture, flowDirection: FlowDirection.LeftToRight, typeface: EqmcJVN4PtL, emSize: 11.5, pixelsPerDip: 1.0);
		drawingContext_0.DrawText(formattedText, new Point(14.0, 12.0));
		Pen pen = ((!flag) ? new Pen(new SolidColorBrush(Color.FromRgb(30, 41, 59)), 1.0)
		{
			DashStyle = DashStyles.Dash
		} : new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 1.0)
		{
			DashStyle = DashStyles.Dash
		});
		Brush foreground = (flag ? new SolidColorBrush(Color.FromRgb(71, 85, 105)) : new SolidColorBrush(Color.FromRgb(148, 163, 184)));
		Brush brush = ((!flag) ? new SolidColorBrush(Color.FromRgb(56, 189, 248)) : new SolidColorBrush(Color.FromRgb(2, 132, 199)));
		foreach (HtLevel level in engine.Levels)
		{
			Point val = blgcRcqon8C(-1.2, level.Elevation);
			Point point = blgcRcqon8C(num3 + 1.2, level.Elevation);
			drawingContext_0.DrawLine(pen, val, point);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(val, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(new Point(val.X - 7.0, val.Y - 7.0), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(new Point(val.X + 7.0, val.Y - 7.0), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(brush, null, streamGeometry);
			FormattedText formattedText2 = new FormattedText($"{level.Name} ({level.Elevation:+0.000;-0.000;0.000}m)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, (!flag) ? 9.5 : 10.0, foreground, 1.0);
			drawingContext_0.DrawText(formattedText2, new Point(val.X - 10.0 - formattedText2.Width, val.Y - formattedText2.Height / 2.0));
		}
		Pen pen2 = (flag ? new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 1.0)
		{
			DashStyle = DashStyles.Dash
		} : new Pen(new SolidColorBrush(Color.FromRgb(30, 41, 59)), 1.0)
		{
			DashStyle = DashStyles.Dash
		});
		Brush brush2 = ((!flag) ? new SolidColorBrush(Color.FromRgb(15, 23, 42)) : Brushes.White);
		Pen pen3 = (flag ? new Pen(new SolidColorBrush(Color.FromRgb(71, 85, 105)), 1.2) : new Pen(new SolidColorBrush(Color.FromRgb(71, 85, 105)), 1.0));
		Brush foreground2 = ((!flag) ? new SolidColorBrush(Color.FromRgb(240, 246, 252)) : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
		foreach (HtGridLine grid in engine.Grids)
		{
			if (!(grid.Name == htGridLine.Name))
			{
				double x = htGridLine.X1;
				double y = htGridLine.Y1;
				double x2 = htGridLine.X2;
				double y2 = htGridLine.Y2;
				double x3 = grid.X1;
				double y3 = grid.Y1;
				double x4 = grid.X2;
				double y4 = grid.Y2;
				double num10 = (x - x2) * (y3 - y4) - (y - y2) * (x3 - x4);
				if (!(Math.Abs(num10) < 1E-06))
				{
					double num11 = ((x * y2 - y * x2) * (x3 - x4) - (x - x2) * (x3 * y4 - y3 * x4)) / num10;
					double num12 = ((x * y2 - y * x2) * (y3 - y4) - (y - y2) * (x3 * y4 - y3 * x4)) / num10;
					double double_ = (num11 - htGridLine.X1) * num4 + (num12 - htGridLine.Y1) * num5;
					Point point2 = blgcRcqon8C(double_, num8 - 0.4);
					Point val2 = blgcRcqon8C(double_, num9 + 0.8);
					drawingContext_0.DrawLine(pen2, point2, val2);
					double num13 = ((!flag) ? 11.0 : 11.5);
					drawingContext_0.DrawEllipse(brush2, pen3, val2, num13, num13);
					FormattedText formattedText3 = new FormattedText(grid.Name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, flag ? 10.5 : 10.0, foreground2, 1.0);
					drawingContext_0.DrawText(formattedText3, new Point(val2.X - formattedText3.Width / 2.0, val2.Y - formattedText3.Height / 2.0));
				}
			}
		}
		Pen pen4 = ((!flag) ? new Pen(new SolidColorBrush(Color.FromRgb(100, 116, 139)), 3.0) : new Pen(new SolidColorBrush(Color.FromRgb(2, 132, 199)), 3.0));
		Pen pen5 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 4.0);
		Brush brush3 = ((!flag) ? new SolidColorBrush(Color.FromRgb(148, 163, 184)) : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
		Brush brush4 = ((!flag) ? new SolidColorBrush(Color.FromRgb(71, 85, 105)) : new SolidColorBrush(Color.FromRgb(71, 85, 105)));
		List<HtColumn> list = new List<HtColumn>();
		foreach (HtColumn column in engine.Columns)
		{
			if (column.NBot == null || column.NTop == null)
			{
				continue;
			}
			double num14 = Math.Abs((column.NBot.X - htGridLine.X1) * num6 + (column.NBot.Y - htGridLine.Y1) * num7);
			double num15 = Math.Abs((column.NTop.X - htGridLine.X1) * num6 + (column.NTop.Y - htGridLine.Y1) * num7);
			if (num14 > 0.45 || num15 > 0.45)
			{
				continue;
			}
			list.Add(column);
			double double_2 = (column.NBot.X - htGridLine.X1) * num4 + (column.NBot.Y - htGridLine.Y1) * num5;
			double double_3 = (column.NTop.X - htGridLine.X1) * num4 + (column.NTop.Y - htGridLine.Y1) * num5;
			Point point3 = blgcRcqon8C(double_2, column.NBot.Z);
			Point point4 = blgcRcqon8C(double_3, column.NTop.Z);
			bool flag2;
			Pen pen6 = ((!(flag2 = ViewModel.SelectedColumn == column)) ? pen4 : pen5);
			if (column.IsDesigned && ViewModel.IsShowColumnFs)
			{
				Color color = HTAnalysisViewModel.XsuNF84p7Fs(column.SafetyFactor);
				pen6 = (flag2 ? pen5 : new Pen(new SolidColorBrush(color), 2.5));
			}
			drawingContext_0.DrawLine(pen6, point3, point4);
			if (!(column.NBot.Z > num8 + 0.1))
			{
				drawingContext_0.DrawLine(new Pen(brush4, 2.0), new Point(point3.X - 10.0, point3.Y), new Point(point3.X + 10.0, point3.Y));
				for (int num16 = -8; num16 <= 8; num16 += 4)
				{
					drawingContext_0.DrawLine(new Pen(brush4, 1.0), new Point(point3.X + (double)num16, point3.Y), new Point(point3.X + (double)num16 - 3.0, point3.Y + 5.0));
				}
			}
			if (!ViewModel.IsShowColumnSections && !ViewModel.IsShowColumnLabels && (!ViewModel.IsShowColumnRebar || !column.IsDesigned))
			{
				continue;
			}
			string text = ((!string.IsNullOrEmpty(column.GroupName) && !column.Name.Contains(column.GroupName)) ? ("[" + column.GroupName + "] " + column.Name) : column.Name);
			string text2 = "";
			if (!ViewModel.IsShowColumnLabels || !ViewModel.IsShowColumnSections)
			{
				if (ViewModel.IsShowColumnSections)
				{
					text2 = column.SectionDisplay;
				}
				else if (ViewModel.IsShowColumnLabels)
				{
					text2 = text;
				}
			}
			else
			{
				text2 = text + " (" + column.SectionDisplay + ")";
			}
			if (ViewModel.IsShowColumnRebar && column.IsDesigned)
			{
				string text3 = ((ViewModel.IsShowColumnLabels || string.IsNullOrEmpty(column.GroupName)) ? column.RebarDisplay : ("[" + column.GroupName + "] " + column.RebarDisplay));
				if (ViewModel.IsShowColumnAs)
				{
					text3 = text3 + " (" + column.AsDisplay + ")";
				}
				if (ViewModel.IsShowColumnFs)
				{
					text3 += $" [FS={column.SafetyFactor:F2}]";
				}
				text2 = ((!string.IsNullOrEmpty(text2)) ? (text2 + " | " + text3) : text3);
			}
			Point val3 = new Point((point3.X + point4.X) / 2.0, (point3.Y + point4.Y) / 2.0);
			Brush foreground3 = ((column.IsDesigned && ViewModel.IsShowColumnFs) ? HTAnalysisViewModel.rxkNFWcwX3n(column.SafetyFactor) : brush3);
			FormattedText formattedText4 = new FormattedText(text2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, (!flag) ? 8.5 : 10.5, foreground3, 1.0);
			Point val4 = new Point(val3.X + 8.0, val3.Y);
			Rect rectangle = new Rect(val4.X - formattedText4.Width / 2.0 - 3.0, val4.Y - formattedText4.Height / 2.0 - 1.0, formattedText4.Width + 6.0, formattedText4.Height + 2.0);
			drawingContext_0.PushTransform(new RotateTransform(-90.0, val4.X, val4.Y));
			Brush brush5 = ((!flag) ? new SolidColorBrush(Color.FromArgb(190, 15, 23, 42)) : Brushes.White);
			Pen pen7 = ((!flag) ? null : new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 0.6));
			drawingContext_0.DrawRoundedRectangle(brush5, pen7, rectangle, 2.0, 2.0);
			drawingContext_0.DrawText(formattedText4, new Point(val4.X - formattedText4.Width / 2.0, val4.Y - formattedText4.Height / 2.0));
			drawingContext_0.Pop();
		}
		Pen pen8 = ((!flag) ? new Pen(new SolidColorBrush(Color.FromRgb(71, 85, 105)), 2.5) : new Pen(new SolidColorBrush(Color.FromRgb(71, 85, 105)), 2.5));
		Pen pen9 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 3.5);
		Brush brush6 = (flag ? new SolidColorBrush(Color.FromRgb(15, 23, 42)) : new SolidColorBrush(Color.FromRgb(226, 232, 240)));
		List<HtBeam> list2 = new List<HtBeam>();
		foreach (HtBeam beam in engine.Beams)
		{
			if (beam.N1 == null || beam.N2 == null)
			{
				continue;
			}
			double num17 = Math.Abs((beam.N1.X - htGridLine.X1) * num6 + (beam.N1.Y - htGridLine.Y1) * num7);
			double num18 = Math.Abs((beam.N2.X - htGridLine.X1) * num6 + (beam.N2.Y - htGridLine.Y1) * num7);
			if (num17 > 0.45 || !(num18 <= 0.45))
			{
				continue;
			}
			list2.Add(beam);
			double double_4 = (beam.N1.X - htGridLine.X1) * num4 + (beam.N1.Y - htGridLine.Y1) * num5;
			double double_5 = (beam.N2.X - htGridLine.X1) * num4 + (beam.N2.Y - htGridLine.Y1) * num5;
			Point point5 = blgcRcqon8C(double_4, beam.N1.Z);
			Point point6 = blgcRcqon8C(double_5, beam.N2.Z);
			bool flag3 = ViewModel.SelectedBeam == beam;
			drawingContext_0.DrawLine((!flag3) ? pen8 : pen9, point5, point6);
			if (ViewModel.IsShowBeamSections || ViewModel.IsShowBeamLabels)
			{
				string text4 = "";
				if (ViewModel.IsShowBeamLabels && ViewModel.IsShowBeamSections)
				{
					text4 = beam.Name + " (" + beam.SectionDisplay + ")";
				}
				else
				{
					text4 = (ViewModel.IsShowBeamSections ? beam.SectionDisplay : beam.Name);
				}
				Point val5 = new Point((point5.X + point6.X) / 2.0, (point5.Y + point6.Y) / 2.0);
				FormattedText formattedText5 = new FormattedText(text4, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, flag ? 10.5 : 9.0, (!flag3) ? brush6 : new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.0);
				Rect rectangle2 = new Rect(val5.X - formattedText5.Width / 2.0 - 3.0, val5.Y - formattedText5.Height - 3.0, formattedText5.Width + 6.0, formattedText5.Height + 2.0);
				Brush brush7 = (flag ? Brushes.White : new SolidColorBrush(Color.FromArgb(210, 15, 23, 42)));
				Pen pen10 = (flag ? new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 0.6) : new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 0.8));
				drawingContext_0.DrawRoundedRectangle(brush7, pen10, rectangle2, 2.0, 2.0);
				drawingContext_0.DrawText(formattedText5, new Point(val5.X - formattedText5.Width / 2.0, val5.Y - formattedText5.Height - 2.0));
			}
			if (!ViewModel.IsShowBeamRebar || (string.IsNullOrEmpty(beam.RebarBottomMid) && string.IsNullOrEmpty(beam.RebarTopLeft)))
			{
				continue;
			}
			Brush foreground4 = ((!flag) ? new SolidColorBrush(Color.FromRgb(56, 189, 248)) : new SolidColorBrush(Color.FromRgb(2, 132, 199)));
			Brush foreground5 = (flag ? new SolidColorBrush(Color.FromRgb(5, 150, 105)) : new SolidColorBrush(Color.FromRgb(52, 211, 153)));
			Brush foreground6 = (flag ? new SolidColorBrush(Color.FromRgb(217, 119, 6)) : new SolidColorBrush(Color.FromRgb(251, 191, 36)));
			Brush brush8 = ((!flag) ? new SolidColorBrush(Color.FromArgb(215, 15, 23, 42)) : Brushes.White);
			Pen pen11 = ((!flag) ? new Pen(new SolidColorBrush(Color.FromRgb(30, 41, 59)), 0.6) : new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 0.6));
			double[] array = new double[3]
			{
				1.0 / 6.0,
				0.5,
				5.0 / 6.0
			};
			string[] array2 = new string[3] { beam.RebarTopLeft, beam.RebarTopMid, beam.RebarTopRight };
			string[] array3 = new string[3] { beam.RebarBottomLeft, beam.RebarBottomMid, beam.RebarBottomRight };
			string[] array4 = new string[3] { beam.RebarStirrupLeft, beam.RebarStirrupMid, beam.RebarStirrupRight };
			for (int num19 = 0; num19 < 3; num19++)
			{
				double num20 = array[num19];
				double num21 = point5.X + (point6.X - point5.X) * num20;
				double num22 = point5.Y + (point6.Y - point5.Y) * num20;
				if (ViewModel.ShowTopRebar && !string.IsNullOrEmpty(array2[num19]))
				{
					FormattedText formattedText6 = new FormattedText(array2[num19], CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, (!flag) ? 8.0 : 10.5, foreground4, 1.0);
					Rect rectangle3 = new Rect(num21 - formattedText6.Width / 2.0 - 2.0, num22 - 16.0, formattedText6.Width + 4.0, formattedText6.Height + 2.0);
					drawingContext_0.DrawRoundedRectangle(brush8, pen11, rectangle3, 2.0, 2.0);
					drawingContext_0.DrawText(formattedText6, new Point(num21 - formattedText6.Width / 2.0, num22 - 15.0));
				}
				string text5 = (string.IsNullOrEmpty(array4[num19]) ? beam.RebarStirrup : array4[num19]);
				if (ViewModel.ShowStirrup && !string.IsNullOrEmpty(text5))
				{
					FormattedText formattedText7 = new FormattedText(text5, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, (!flag) ? 7.5 : 9.5, foreground6, 1.0);
					Rect rectangle4 = new Rect(num21 - formattedText7.Width / 2.0 - 2.0, num22 - formattedText7.Height / 2.0, formattedText7.Width + 4.0, formattedText7.Height + 2.0);
					drawingContext_0.DrawRoundedRectangle(brush8, pen11, rectangle4, 2.0, 2.0);
					drawingContext_0.DrawText(formattedText7, new Point(num21 - formattedText7.Width / 2.0, num22 - formattedText7.Height / 2.0 + 1.0));
				}
				if (ViewModel.ShowBotRebar && !string.IsNullOrEmpty(array3[num19]))
				{
					FormattedText formattedText8 = new FormattedText(array3[num19], CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, flag ? 10.5 : 8.0, foreground5, 1.0);
					Rect rectangle5 = new Rect(num21 - formattedText8.Width / 2.0 - 2.0, num22 + 5.0, formattedText8.Width + 4.0, formattedText8.Height + 2.0);
					drawingContext_0.DrawRoundedRectangle(brush8, pen11, rectangle5, 2.0, 2.0);
					drawingContext_0.DrawText(formattedText8, new Point(num21 - formattedText8.Width / 2.0, num22 + 6.0));
				}
			}
		}
		if (ViewModel.HasValidResults && ViewModel.IsShowForces)
		{
			double diagramScale = ViewModel.DiagramScale;
			bool isFillDiagram = ViewModel.IsFillDiagram;
			bool isShowValues = ViewModel.IsShowValues;
			if (ViewModel.DisplayMode == "M3")
			{
				fjXcZq8M9l5(drawingContext_0, list2, htGridLine, num4, num5, HrtGqOVb2qi, WflGqqnK1HF, diagramScale, isFillDiagram, isShowValues);
				doCcZg3pbg2(drawingContext_0, list, htGridLine, num4, num5, HrtGqOVb2qi, WflGqqnK1HF, diagramScale, isFillDiagram, isShowValues, "auto");
			}
			else if (!(ViewModel.DisplayMode == "colM3") && !(ViewModel.DisplayMode == "colM2"))
			{
				if (ViewModel.DisplayMode == "V2")
				{
					kbpcZaaboPD(drawingContext_0, list2, htGridLine, num4, num5, HrtGqOVb2qi, WflGqqnK1HF, diagramScale, isFillDiagram, isShowValues);
				}
				else if (!(ViewModel.DisplayMode == "T"))
				{
					if (ViewModel.DisplayMode == "N")
					{
						JfocZKLR8oA(drawingContext_0, list, list2, htGridLine, num4, num5, HrtGqOVb2qi, WflGqqnK1HF, diagramScale, isFillDiagram, isShowValues);
					}
				}
				else
				{
					iJ1cZEpVnSs(drawingContext_0, list2, htGridLine, num4, num5, HrtGqOVb2qi, WflGqqnK1HF, diagramScale, isFillDiagram, isShowValues);
				}
			}
			else
			{
				doCcZg3pbg2(drawingContext_0, list, htGridLine, num4, num5, HrtGqOVb2qi, WflGqqnK1HF, diagramScale, isFillDiagram, isShowValues, ViewModel.DisplayMode);
			}
		}
		if (ViewModel.IsShowLoads || ViewModel.IsModule3Loads)
		{
			Hv4cPT3ntZN(drawingContext_0, list2, htGridLine, num4, num5, HrtGqOVb2qi, WflGqqnK1HF, ViewModel.ActiveCase, ViewModel.IsShowLoadValues);
		}
		Point blgcRcqon8C(double num24, double num26)
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			double num23 = ActualWidth / 2.0 + (num24 - HrtGqOVb2qi) * QuVcRyaqDjK + XuZcRSju3Dc;
			double num25 = ActualHeight / 2.0 - (num26 - WflGqqnK1HF) * QuVcRyaqDjK + BSVcRW6rTB9;
			return new Point(num23, num25);
		}
	}

	private void fjXcZq8M9l5(DrawingContext drawingContext_0, List<HtBeam> list_1, HtGridLine htGridLine_0, double double_4, double double_5, double double_6, double double_7, double double_8, bool bool_2, bool bool_3)
	{
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		Brush brush_ = new SolidColorBrush(Color.FromArgb(90, 250, 204, 21));
		Brush brush_2 = new SolidColorBrush(Color.FromArgb(95, 239, 68, 68));
		Pen pen_ = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.5);
		Pen pen_2 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.5);
		Brush brush_3 = new SolidColorBrush(Color.FromArgb(70, 2, 132, 199));
		Pen pen_3 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.5);
		Brush brush = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush2 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		Brush brush3 = new SolidColorBrush(Color.FromRgb(224, 242, 254));
		bool flag = ViewModel?.IsDistinguishSigns ?? true;
		HTAnalysisViewModel viewModel = ViewModel;
		double num = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
		double num2 = 1.0;
		foreach (HtBeam item in list_1)
		{
			if (item.Stations == null || item.Stations.Count <= 0)
			{
				if (!(Math.Abs(item.Mleft) <= num2))
				{
					num2 = Math.Abs(item.Mleft);
				}
				if (!(Math.Abs(item.Mmid) <= num2))
				{
					num2 = Math.Abs(item.Mmid);
				}
				if (Math.Abs(item.Mright) > num2)
				{
					num2 = Math.Abs(item.Mright);
				}
				continue;
			}
			foreach (HtStationForce station in item.Stations)
			{
				if (Math.Abs(station.M3) > num2)
				{
					num2 = Math.Abs(station.M3);
				}
			}
		}
		double num3 = 0.55 * QuVcRyaqDjK * (double_8 / 1.0) / Math.Max(5.0, num2);
		foreach (HtBeam item2 in list_1)
		{
			if (item2.N1 == null || item2.N2 == null || item2.Stations.Count < 2)
			{
				continue;
			}
			double double_9 = (item2.N1.X - htGridLine_0.X1) * double_4 + (item2.N1.Y - htGridLine_0.Y1) * double_5;
			double double_10 = (item2.N2.X - htGridLine_0.X1) * double_4 + (item2.N2.Y - htGridLine_0.Y1) * double_5;
			Point point_ = FQicRTv7iRc(double_9, item2.N1.Z);
			Point point_2 = FQicRTv7iRc(double_10, item2.N2.Z);
			double num4 = point_2.X - point_.X;
			double num5 = point_2.Y - point_.Y;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (num6 <= 0.0)
			{
				continue;
			}
			double num7 = (0.0 - num5) / num6;
			double num8 = num4 / num6;
			if (!(num8 >= 0.0) || (Math.Abs(num8) < 1E-06 && num7 < 0.0))
			{
				num7 = 0.0 - num7;
				num8 = 0.0 - num8;
			}
			double clipStart = item2.ClipStart;
			double clipEnd = item2.ClipEnd;
			clipStart = Math.Min(clipStart, item2.L * 0.35);
			clipEnd = Math.Min(clipEnd, item2.L * 0.35);
			List<(double, double)> list_2 = ITvcZoe4mMc(item2.Stations, item2.L, clipStart, item2.L - clipEnd, 40);
			List<(double, double, bool)> list_3 = y5ecZkR8IeJ(item2.Stations, item2.L, clipStart, item2.L - clipEnd);
			if (!flag)
			{
				uUHcZpldFye(drawingContext_0, list_2, list_3, item2.L, point_, point_2, num4, num5, num7, num8, num3, bool_2, brush_3, pen_3);
			}
			else
			{
				SdccZdocATy(drawingContext_0, list_2, list_3, item2.L, point_, point_2, num4, num5, num7, num8, num3, bool_2, brush_, brush_2, pen_, pen_2);
			}
			if (bool_3)
			{
				double double_11 = 0.0;
				if (!(Math.Abs(item2.Mleft) < num))
				{
					Brush brush_4;
					if (flag)
					{
						brush_4 = ((item2.Mleft >= 0.0) ? brush : brush2);
					}
					else
					{
						brush_4 = brush3;
					}
					string string_ = ((item2.Mleft <= 0.0) ? $"{item2.Mleft:F1}" : $"+{item2.Mleft:F1}");
					Point point_3 = new Point(point_.X + clipStart / item2.L * num4, point_.Y + clipStart / item2.L * num5);
					BcfcZYkP4Oi(drawingContext_0, string_, point_3, num7, num8, item2.Mleft, num3, double_11, brush_4);
				}
				if (!(Math.Abs(item2.Mmid) < num))
				{
					Point point_4 = new Point((point_.X + point_2.X) / 2.0, (point_.Y + point_2.Y) / 2.0);
					Brush brush_5;
					if (flag)
					{
						brush_5 = ((item2.Mmid >= 0.0) ? brush : brush2);
					}
					else
					{
						brush_5 = brush;
					}
					string string_2 = ((item2.Mmid <= 0.0) ? $"{item2.Mmid:F1}" : $"+{item2.Mmid:F1}");
					BcfcZYkP4Oi(drawingContext_0, string_2, point_4, num7, num8, item2.Mmid, num3, double_11, brush_5);
				}
				if (Math.Abs(item2.Mright) >= num)
				{
					Brush brush_6;
					if (flag)
					{
						brush_6 = ((item2.Mright >= 0.0) ? brush : brush2);
					}
					else
					{
						brush_6 = brush3;
					}
					string string_3 = ((item2.Mright <= 0.0) ? $"{item2.Mright:F1}" : $"+{item2.Mright:F1}");
					Point point_5 = new Point(point_.X + (item2.L - clipEnd) / item2.L * num4, point_.Y + (item2.L - clipEnd) / item2.L * num5);
					BcfcZYkP4Oi(drawingContext_0, string_3, point_5, num7, num8, item2.Mright, num3, double_11, brush_6);
				}
			}
		}
		Point FQicRTv7iRc(double num10, double num12)
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			double num9 = ActualWidth / 2.0 + (num10 - double_6) * QuVcRyaqDjK + XuZcRSju3Dc;
			double num11 = ActualHeight / 2.0 - (num12 - double_7) * QuVcRyaqDjK + BSVcRW6rTB9;
			return new Point(num9, num11);
		}
	}

	private void doCcZg3pbg2(DrawingContext drawingContext_0, List<HtColumn> list_1, HtGridLine htGridLine_0, double double_4, double double_5, double double_6, double double_7, double double_8, bool bool_2, bool bool_3, string string_1)
	{
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_065d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		Brush brush = new SolidColorBrush(Color.FromArgb(90, 250, 204, 21));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(95, 239, 68, 68));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.5);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.5);
		Brush brush3 = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		Brush brush5 = new SolidColorBrush(Color.FromArgb(210, 15, 23, 42));
		double num = Math.Abs(htGridLine_0.X2 - htGridLine_0.X1);
		double num2 = Math.Abs(htGridLine_0.Y2 - htGridLine_0.Y1);
		bool flag = ((string_1 == "auto") ? (num >= num2) : (string_1 == "colM3" || string_1 == "M3"));
		double num3 = 1.0;
		foreach (HtColumn item in list_1)
		{
			double num4 = Math.Abs((!flag) ? item.M2_bot : item.M3_bot);
			double num5 = Math.Abs((!flag) ? item.M2_top : item.M3_top);
			if (!(num4 <= num3))
			{
				num3 = num4;
			}
			if (num5 > num3)
			{
				num3 = num5;
			}
		}
		double num6 = 0.5 * QuVcRyaqDjK * (double_8 / 1.0) / Math.Max(5.0, num3);
		foreach (HtColumn item2 in list_1)
		{
			if (item2.NBot == null || item2.NTop == null)
			{
				continue;
			}
			double double_9 = (item2.NBot.X - htGridLine_0.X1) * double_4 + (item2.NBot.Y - htGridLine_0.Y1) * double_5;
			double double_10 = (item2.NTop.X - htGridLine_0.X1) * double_4 + (item2.NTop.Y - htGridLine_0.Y1) * double_5;
			Point startPoint = u2kcR3G0aZv(double_9, item2.NBot.Z);
			double double_11 = Math.Max(item2.NBot.Z, item2.NTop.Z - item2.TopBeamH);
			Point point = u2kcR3G0aZv(double_10, double_11);
			double num7 = ((!flag) ? item2.M2_bot : item2.M3_bot);
			double num8 = ((!flag) ? item2.M2_top : item2.M3_top);
			if (!(Math.Abs(num7) >= 0.05) && Math.Abs(num8) < 0.05)
			{
				continue;
			}
			Point point2 = new Point(startPoint.X + num7 * num6, startPoint.Y);
			Point point3 = new Point(point.X + num8 * num6, point.Y);
			if ((num7 < 0.0 || num8 < 0.0) && (num7 > 0.0 || !(num8 <= 0.0)))
			{
				double num9 = num8 - num7;
				double val = ((Math.Abs(num9) <= 1E-09) ? 0.5 : ((0.0 - num7) / num9));
				val = Math.Max(0.0, Math.Min(1.0, val));
				Point val2 = new Point(startPoint.X + val * (point.X - startPoint.X), startPoint.Y + val * (point.Y - startPoint.Y));
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(startPoint, bool_2, isClosed: true);
					streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(val2, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry).Freeze();
				if (bool_2)
				{
					drawingContext_0.DrawGeometry((num7 < 0.0) ? brush2 : brush, null, streamGeometry);
				}
				drawingContext_0.DrawGeometry(null, (num7 < 0.0) ? pen2 : pen, streamGeometry);
				StreamGeometry streamGeometry2 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
				{
					streamGeometryContext2.BeginFigure(val2, bool_2, isClosed: true);
					streamGeometryContext2.LineTo(point3, isStroked: true, isSmoothJoin: false);
					streamGeometryContext2.LineTo(point, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry2).Freeze();
				if (bool_2)
				{
					drawingContext_0.DrawGeometry((num8 < 0.0) ? brush2 : brush, null, streamGeometry2);
				}
				drawingContext_0.DrawGeometry(null, (num8 < 0.0) ? pen2 : pen, streamGeometry2);
			}
			else
			{
				Brush brush6 = ((num7 + num8 < 0.0) ? brush2 : brush);
				Pen pen3 = ((num7 + num8 < 0.0) ? pen2 : pen);
				StreamGeometry streamGeometry3 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
				{
					streamGeometryContext3.BeginFigure(startPoint, bool_2, isClosed: true);
					streamGeometryContext3.LineTo(point2, isStroked: true, isSmoothJoin: false);
					streamGeometryContext3.LineTo(point3, isStroked: true, isSmoothJoin: false);
					streamGeometryContext3.LineTo(point, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry3).Freeze();
				if (bool_2)
				{
					drawingContext_0.DrawGeometry(brush6, null, streamGeometry3);
				}
				drawingContext_0.DrawGeometry(null, pen3, streamGeometry3);
			}
			if (bool_3)
			{
				if (!(Math.Abs(num7) < 0.1))
				{
					Brush foreground = ((num7 >= 0.0) ? brush3 : brush4);
					FormattedText formattedText = new FormattedText($"{num7:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground, 1.0);
					double num10 = point2.X + ((num7 < 0.0) ? (0.0 - formattedText.Width - 3.0) : 3.0);
					Rect rectangle = new Rect(num10 - 2.0, startPoint.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 4.0, formattedText.Height + 2.0);
					drawingContext_0.DrawRoundedRectangle(brush5, null, rectangle, 2.0, 2.0);
					drawingContext_0.DrawText(formattedText, new Point(num10, startPoint.Y - formattedText.Height / 2.0));
				}
				if (Math.Abs(num8) >= 0.1)
				{
					Brush foreground2 = ((num8 >= 0.0) ? brush3 : brush4);
					FormattedText formattedText2 = new FormattedText($"{num8:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground2, 1.0);
					double num11 = point3.X + ((num8 < 0.0) ? (0.0 - formattedText2.Width - 3.0) : 3.0);
					Rect rectangle2 = new Rect(num11 - 2.0, point.Y - formattedText2.Height / 2.0 - 1.0, formattedText2.Width + 4.0, formattedText2.Height + 2.0);
					drawingContext_0.DrawRoundedRectangle(brush5, null, rectangle2, 2.0, 2.0);
					drawingContext_0.DrawText(formattedText2, new Point(num11, point.Y - formattedText2.Height / 2.0));
				}
			}
		}
		Point u2kcR3G0aZv(double num13, double num15)
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			double num12 = ActualWidth / 2.0 + (num13 - double_6) * QuVcRyaqDjK + XuZcRSju3Dc;
			double num14 = ActualHeight / 2.0 - (num15 - double_7) * QuVcRyaqDjK + BSVcRW6rTB9;
			return new Point(num12, num14);
		}
	}

	private void kbpcZaaboPD(DrawingContext drawingContext_0, List<HtBeam> list_1, HtGridLine htGridLine_0, double double_4, double double_5, double double_6, double double_7, double double_8, bool bool_2, bool bool_3)
	{
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_0862: Unknown result type (might be due to invalid IL or missing references)
		//IL_086d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		Brush brush = new SolidColorBrush(Color.FromArgb(90, 250, 204, 21));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(95, 239, 68, 68));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.5);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.5);
		Brush brush3 = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		HTAnalysisViewModel viewModel = ViewModel;
		double num = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
		double num2 = 1.0;
		foreach (HtBeam item3 in list_1)
		{
			if (item3.Stations == null || item3.Stations.Count <= 0)
			{
				if (!(Math.Abs(item3.Vleft) <= num2))
				{
					num2 = Math.Abs(item3.Vleft);
				}
				if (Math.Abs(item3.Vright) > num2)
				{
					num2 = Math.Abs(item3.Vright);
				}
				continue;
			}
			foreach (HtStationForce station in item3.Stations)
			{
				if (Math.Abs(station.V2) > num2)
				{
					num2 = Math.Abs(station.V2);
				}
			}
		}
		double num3 = 0.5 * QuVcRyaqDjK * (double_8 / 1.0) / Math.Max(10.0, num2);
		foreach (HtBeam item4 in list_1)
		{
			if (item4.N1 == null || item4.N2 == null)
			{
				continue;
			}
			double double_9 = (item4.N1.X - htGridLine_0.X1) * double_4 + (item4.N1.Y - htGridLine_0.Y1) * double_5;
			double double_10 = (item4.N2.X - htGridLine_0.X1) * double_4 + (item4.N2.Y - htGridLine_0.Y1) * double_5;
			Point val = e8dcRZZDUvm(double_9, item4.N1.Z);
			Point val2 = e8dcRZZDUvm(double_10, item4.N2.Z);
			double num4 = val2.X - val.X;
			double num5 = val2.Y - val.Y;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (num6 <= 0.0)
			{
				continue;
			}
			double num7 = (0.0 - num5) / num6;
			double num8 = num4 / num6;
			if (!(num8 >= 0.0) || (Math.Abs(num8) < 1E-06 && num7 < 0.0))
			{
				num7 = 0.0 - num7;
				num8 = 0.0 - num8;
			}
			double clipStart = item4.ClipStart;
			double clipEnd = item4.ClipEnd;
			clipStart = Math.Min(clipStart, item4.L * 0.35);
			clipEnd = Math.Min(clipEnd, item4.L * 0.35);
			List<(double, double, bool)> list = Vs7cZFnKtpe(item4.Stations, item4.L, clipStart, item4.L - clipEnd);
			if (list.Count < 2)
			{
				continue;
			}
			Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
			((Freezable)pen3).Freeze();
			int count = list.Count;
			for (int i = 0; i < count - 1; i++)
			{
				(double, double, bool) tuple = list[i];
				(double, double, bool) tuple2 = list[i + 1];
				double num9 = tuple.Item1 / item4.L;
				double num10 = tuple2.Item1 / item4.L;
				Point val3 = new Point(val.X + num9 * num4, val.Y + num9 * num5);
				Point val4 = new Point(val.X + num10 * num4, val.Y + num10 * num5);
				Point val5 = new Point(val3.X + num7 * (tuple.Item2 * num3), val3.Y + num8 * (tuple.Item2 * num3));
				Point val6 = new Point(val4.X + num7 * (tuple2.Item2 * num3), val4.Y + num8 * (tuple2.Item2 * num3));
				if (tuple2.Item1 - tuple.Item1 >= 0.0001)
				{
					if (i != 0)
					{
						if (tuple.Item3)
						{
							drawingContext_0.DrawLine(pen3, val3, val5);
						}
					}
					else
					{
						drawingContext_0.DrawLine((tuple.Item2 < 0.0) ? pen2 : pen, val3, val5);
					}
					if (i == count - 2)
					{
						drawingContext_0.DrawLine((tuple2.Item2 < 0.0) ? pen2 : pen, val4, val6);
					}
					double item = tuple.Item2;
					double item2 = tuple2.Item2;
					if ((item < 0.0 || item2 < 0.0) && (item > 0.0 || !(item2 <= 0.0)))
					{
						double num11 = item2 - item;
						double val7 = ((Math.Abs(num11) <= 1E-09) ? 0.5 : ((0.0 - item) / num11));
						val7 = Math.Max(0.0, Math.Min(1.0, val7));
						Point val8 = new Point(val3.X + val7 * (val4.X - val3.X), val3.Y + val7 * (val4.Y - val3.Y));
						if (bool_2)
						{
							StreamGeometry streamGeometry = new StreamGeometry();
							using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
							{
								streamGeometryContext.BeginFigure(val3, isFilled: true, isClosed: true);
								streamGeometryContext.LineTo(val5, isStroked: true, isSmoothJoin: false);
								streamGeometryContext.LineTo(val8, isStroked: true, isSmoothJoin: false);
							}
							((Freezable)streamGeometry).Freeze();
							drawingContext_0.DrawGeometry((item < 0.0) ? brush2 : brush, null, streamGeometry);
						}
						drawingContext_0.DrawLine((item < 0.0) ? pen2 : pen, val5, val8);
						if (bool_2)
						{
							StreamGeometry streamGeometry2 = new StreamGeometry();
							using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
							{
								streamGeometryContext2.BeginFigure(val8, isFilled: true, isClosed: true);
								streamGeometryContext2.LineTo(val6, isStroked: true, isSmoothJoin: false);
								streamGeometryContext2.LineTo(val4, isStroked: true, isSmoothJoin: false);
							}
							((Freezable)streamGeometry2).Freeze();
							drawingContext_0.DrawGeometry((item2 < 0.0) ? brush2 : brush, null, streamGeometry2);
						}
						drawingContext_0.DrawLine((item2 < 0.0) ? pen2 : pen, val8, val6);
						continue;
					}
					Brush brush5 = ((item + item2 < 0.0) ? brush2 : brush);
					Pen pen4 = ((item + item2 < 0.0) ? pen2 : pen);
					if (bool_2)
					{
						StreamGeometry streamGeometry3 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
						{
							streamGeometryContext3.BeginFigure(val3, isFilled: true, isClosed: true);
							streamGeometryContext3.LineTo(val5, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.LineTo(val6, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.LineTo(val4, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry3).Freeze();
						drawingContext_0.DrawGeometry(brush5, null, streamGeometry3);
					}
					drawingContext_0.DrawLine(pen4, val5, val6);
				}
				else
				{
					Pen pen5;
					if (Math.Abs(tuple.Item2) <= Math.Abs(tuple2.Item2))
					{
						pen5 = ((tuple2.Item2 < 0.0) ? pen2 : pen);
					}
					else
					{
						pen5 = ((tuple.Item2 < 0.0) ? pen2 : pen);
					}
					drawingContext_0.DrawLine(pen5, val5, val6);
					drawingContext_0.DrawLine(pen3, val3, val5);
				}
			}
			if (bool_3)
			{
				if (!(Math.Abs(item4.Vleft) < num))
				{
					Brush foreground = ((item4.Vleft < 0.0) ? brush4 : brush3);
					FormattedText formattedText = new FormattedText($"{item4.Vleft:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground, 1.0);
					double num12 = clipStart / item4.L;
					Point val9 = new Point(val.X + num12 * num4, val.Y + num12 * num5 + num7 * (item4.Vleft * num3));
					drawingContext_0.DrawText(formattedText, new Point(val9.X, val9.Y - formattedText.Height));
				}
				if (Math.Abs(item4.Vright) >= num)
				{
					Brush foreground2 = ((item4.Vright < 0.0) ? brush4 : brush3);
					FormattedText formattedText2 = new FormattedText($"{item4.Vright:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground2, 1.0);
					double num13 = (item4.L - clipEnd) / item4.L;
					Point val10 = new Point(val.X + num13 * num4, val.Y + num13 * num5 + num7 * (item4.Vright * num3));
					drawingContext_0.DrawText(formattedText2, new Point(val10.X - formattedText2.Width, val10.Y - formattedText2.Height));
				}
			}
		}
		Point e8dcRZZDUvm(double num15, double num17)
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			double num14 = ActualWidth / 2.0 + (num15 - double_6) * QuVcRyaqDjK + XuZcRSju3Dc;
			double num16 = ActualHeight / 2.0 - (num17 - double_7) * QuVcRyaqDjK + BSVcRW6rTB9;
			return new Point(num14, num16);
		}
	}

	private void JfocZKLR8oA(DrawingContext drawingContext_0, List<HtColumn> list_1, List<HtBeam> list_2, HtGridLine htGridLine_0, double double_4, double double_5, double double_6, double double_7, double double_8, bool bool_2, bool bool_3)
	{
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_092a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		Brush brush = new SolidColorBrush(Color.FromArgb(85, 239, 68, 68));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(85, 250, 204, 21));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.4);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.4);
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
		((Freezable)pen3).Freeze();
		Brush brush3 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(250, 204, 21));
		Brush brush5 = new SolidColorBrush(Color.FromArgb(220, 15, 23, 42));
		double num = double_8 * 0.08;
		foreach (HtColumn item in list_1)
		{
			if (item.NBot == null || item.NTop == null)
			{
				continue;
			}
			double double_9 = (item.NBot.X - htGridLine_0.X1) * double_4 + (item.NBot.Y - htGridLine_0.Y1) * double_5;
			double double_10 = (item.NTop.X - htGridLine_0.X1) * double_4 + (item.NTop.Y - htGridLine_0.Y1) * double_5;
			Point val = MXQcRP5xRJZ(double_9, item.NBot.Z);
			double double_11 = Math.Max(item.NBot.Z, item.NTop.Z - item.TopBeamH);
			Point val2 = MXQcRP5xRJZ(double_10, double_11);
			double n = item.N;
			if (Math.Abs(n) < 0.5)
			{
				continue;
			}
			double num2 = Math.Max(4.0, Math.Min(60.0, Math.Abs(n) * num));
			double num3 = ((n > 0.0) ? (-1.0) : 1.0);
			Point val3 = new Point(val.X + num3 * num2, val.Y);
			Point val4 = new Point(val2.X + num3 * num2, val2.Y);
			Brush brush6 = ((n > 0.0) ? brush2 : brush);
			Pen pen4 = ((n > 0.0) ? pen2 : pen);
			if (bool_2)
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
				drawingContext_0.DrawGeometry(brush6, null, streamGeometry);
			}
			drawingContext_0.DrawLine(pen4, val3, val4);
			drawingContext_0.DrawLine(pen4, val, val3);
			drawingContext_0.DrawLine(pen4, val2, val4);
			if (bool_3)
			{
				Brush foreground = ((n > 0.0) ? brush4 : brush3);
				FormattedText formattedText = new FormattedText($"{n:F0} kN", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground, 1.0);
				Point val5 = new Point((val3.X + val4.X) / 2.0, (val3.Y + val4.Y) / 2.0);
				double num4 = ((num3 <= 0.0) ? (val5.X - formattedText.Width - 3.0) : (val5.X + 3.0));
				Rect rectangle = new Rect(num4 - 2.0, val5.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 4.0, formattedText.Height + 2.0);
				drawingContext_0.DrawRoundedRectangle(brush5, null, rectangle, 2.0, 2.0);
				drawingContext_0.DrawText(formattedText, new Point(num4, val5.Y - formattedText.Height / 2.0));
			}
		}
		foreach (HtBeam item2 in list_2)
		{
			if (item2.N1 == null || item2.N2 == null)
			{
				continue;
			}
			double double_12 = (item2.N1.X - htGridLine_0.X1) * double_4 + (item2.N1.Y - htGridLine_0.Y1) * double_5;
			double double_13 = (item2.N2.X - htGridLine_0.X1) * double_4 + (item2.N2.Y - htGridLine_0.Y1) * double_5;
			Point val6 = MXQcRP5xRJZ(double_12, item2.N1.Z);
			Point val7 = MXQcRP5xRJZ(double_13, item2.N2.Z);
			double num5 = val7.X - val6.X;
			double num6 = val7.Y - val6.Y;
			double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
			if (num7 <= 0.0)
			{
				continue;
			}
			double num8 = (0.0 - num6) / num7;
			double num9 = num5 / num7;
			double num10 = ((item2.Stations.Count <= 0) ? item2.N : item2.Stations.Average((HtStationForce s) => s.N));
			if (Math.Abs(num10) < 1.0)
			{
				continue;
			}
			double num11 = Math.Max(3.0, Math.Min(45.0, Math.Abs(num10) * num));
			double num12 = ((num10 > 0.0) ? (-1.0) : 1.0);
			Point val8 = new Point(val6.X + num8 * (num12 * num11), val6.Y + num9 * (num12 * num11));
			Point val9 = new Point(val7.X + num8 * (num12 * num11), val7.Y + num9 * (num12 * num11));
			Brush brush7 = ((num10 > 0.0) ? brush2 : brush);
			Pen pen5 = ((num10 > 0.0) ? pen2 : pen);
			if (bool_2)
			{
				StreamGeometry streamGeometry2 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
				{
					streamGeometryContext2.BeginFigure(val6, isFilled: true, isClosed: true);
					streamGeometryContext2.LineTo(val8, isStroked: true, isSmoothJoin: false);
					streamGeometryContext2.LineTo(val9, isStroked: true, isSmoothJoin: false);
					streamGeometryContext2.LineTo(val7, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry2).Freeze();
				drawingContext_0.DrawGeometry(brush7, null, streamGeometry2);
			}
			drawingContext_0.DrawLine(pen5, val8, val9);
			drawingContext_0.DrawLine(pen5, val6, val8);
			drawingContext_0.DrawLine(pen5, val7, val9);
			foreach (HtStationForce station in item2.Stations)
			{
				if (station.IsMeshNode && station.X > 0.05 && station.X < item2.L - 0.05)
				{
					double num13 = station.X / item2.L;
					Point point = new Point(val6.X + num13 * num5, val6.Y + num13 * num6);
					drawingContext_0.DrawLine(point1: new Point(point.X + num8 * (num12 * num11), point.Y + num9 * (num12 * num11)), pen: pen3, point0: point);
				}
			}
			if (bool_3)
			{
				Brush foreground2 = ((num10 > 0.0) ? brush4 : brush3);
				FormattedText formattedText2 = new FormattedText($"{num10:F1} kN", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground2, 1.0);
				Point val10 = new Point((val8.X + val9.X) / 2.0, (val8.Y + val9.Y) / 2.0);
				Rect rectangle2 = new Rect(val10.X - formattedText2.Width / 2.0 - 2.0, val10.Y - formattedText2.Height / 2.0 - 1.0, formattedText2.Width + 4.0, formattedText2.Height + 2.0);
				drawingContext_0.DrawRoundedRectangle(brush5, null, rectangle2, 2.0, 2.0);
				drawingContext_0.DrawText(formattedText2, new Point(val10.X - formattedText2.Width / 2.0, val10.Y - formattedText2.Height / 2.0));
			}
		}
		Point MXQcRP5xRJZ(double num15, double num17)
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			double num14 = ActualWidth / 2.0 + (num15 - double_6) * QuVcRyaqDjK + XuZcRSju3Dc;
			double num16 = ActualHeight / 2.0 - (num17 - double_7) * QuVcRyaqDjK + BSVcRW6rTB9;
			return new Point(num14, num16);
		}
	}

	private void iJ1cZEpVnSs(DrawingContext drawingContext_0, List<HtBeam> list_1, HtGridLine htGridLine_0, double double_4, double double_5, double double_6, double double_7, double double_8, bool bool_2, bool bool_3)
	{
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Unknown result type (might be due to invalid IL or missing references)
		Brush brush = new SolidColorBrush(Color.FromArgb(85, 250, 204, 21));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(90, 239, 68, 68));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.4);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.4);
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
		((Freezable)pen3).Freeze();
		Brush brush3 = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		HTAnalysisViewModel viewModel = ViewModel;
		double num = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
		double num2 = 1.0;
		foreach (HtBeam item3 in list_1)
		{
			if (item3.Stations == null || item3.Stations.Count <= 0)
			{
				continue;
			}
			foreach (HtStationForce station in item3.Stations)
			{
				if (Math.Abs(station.T) > num2)
				{
					num2 = Math.Abs(station.T);
				}
			}
		}
		double num3 = 0.5 * QuVcRyaqDjK * (double_8 / 1.0) / Math.Max(2.0, num2);
		foreach (HtBeam item4 in list_1)
		{
			if (item4.N1 == null || item4.N2 == null || item4.Stations.Count < 2)
			{
				continue;
			}
			double double_9 = (item4.N1.X - htGridLine_0.X1) * double_4 + (item4.N1.Y - htGridLine_0.Y1) * double_5;
			double double_10 = (item4.N2.X - htGridLine_0.X1) * double_4 + (item4.N2.Y - htGridLine_0.Y1) * double_5;
			Point val = CrHcRRCXUqT(double_9, item4.N1.Z);
			Point val2 = CrHcRRCXUqT(double_10, item4.N2.Z);
			double num4 = val2.X - val.X;
			double num5 = val2.Y - val.Y;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (num6 <= 0.0)
			{
				continue;
			}
			double num7 = (0.0 - num5) / num6;
			double num8 = num4 / num6;
			if (!(num8 >= 0.0) || (Math.Abs(num8) < 1E-06 && num7 < 0.0))
			{
				num7 = 0.0 - num7;
				num8 = 0.0 - num8;
			}
			double clipStart = item4.ClipStart;
			double clipEnd = item4.ClipEnd;
			clipStart = Math.Min(clipStart, item4.L * 0.35);
			clipEnd = Math.Min(clipEnd, item4.L * 0.35);
			List<(double, double, bool)> list = rrIcZAw2rFd(item4.Stations, item4.L, clipStart, item4.L - clipEnd);
			if (list.Count < 2)
			{
				continue;
			}
			int count = list.Count;
			for (int i = 0; i < count - 1; i++)
			{
				(double, double, bool) tuple = list[i];
				(double, double, bool) tuple2 = list[i + 1];
				double num9 = tuple.Item1 / item4.L;
				double num10 = tuple2.Item1 / item4.L;
				Point val3 = new Point(val.X + num9 * num4, val.Y + num9 * num5);
				Point val4 = new Point(val.X + num10 * num4, val.Y + num10 * num5);
				Point val5 = new Point(val3.X + num7 * (tuple.Item2 * num3), val3.Y + num8 * (tuple.Item2 * num3));
				Point val6 = new Point(val4.X + num7 * (tuple2.Item2 * num3), val4.Y + num8 * (tuple2.Item2 * num3));
				if (i != 0)
				{
					if (tuple.Item3)
					{
						drawingContext_0.DrawLine(pen3, val3, val5);
					}
				}
				else
				{
					drawingContext_0.DrawLine((tuple.Item2 < 0.0) ? pen2 : pen, val3, val5);
				}
				if (i == count - 2)
				{
					drawingContext_0.DrawLine((tuple2.Item2 < 0.0) ? pen2 : pen, val4, val6);
				}
				Brush brush5 = ((tuple.Item2 < 0.0) ? brush2 : brush);
				Pen pen4 = ((tuple.Item2 < 0.0) ? pen2 : pen);
				if (bool_2)
				{
					StreamGeometry streamGeometry = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						streamGeometryContext.BeginFigure(val3, isFilled: true, isClosed: true);
						streamGeometryContext.LineTo(val5, isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(val6, isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(val4, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry).Freeze();
					drawingContext_0.DrawGeometry(brush5, null, streamGeometry);
				}
				drawingContext_0.DrawLine(pen4, val5, val6);
			}
			if (bool_3)
			{
				double item = list[0].Item2;
				double item2 = list[count - 1].Item2;
				if (!(Math.Abs(item) < num))
				{
					Brush foreground = ((item < 0.0) ? brush4 : brush3);
					FormattedText formattedText = new FormattedText($"{item:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground, 1.0);
					Point val7 = new Point(val.X + clipStart / item4.L * num4, val.Y + clipStart / item4.L * num5);
					drawingContext_0.DrawText(formattedText, new Point(val7.X, val7.Y - formattedText.Height));
				}
				if (Math.Abs(item2) >= num)
				{
					Brush foreground2 = ((item2 < 0.0) ? brush4 : brush3);
					FormattedText formattedText2 = new FormattedText($"{item2:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground2, 1.0);
					Point val8 = new Point(val.X + (item4.L - clipEnd) / item4.L * num4, val.Y + (item4.L - clipEnd) / item4.L * num5);
					drawingContext_0.DrawText(formattedText2, new Point(val8.X - formattedText2.Width, val8.Y - formattedText2.Height));
				}
			}
		}
		Point CrHcRRCXUqT(double num12, double num14)
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			double num11 = ActualWidth / 2.0 + (num12 - double_6) * QuVcRyaqDjK + XuZcRSju3Dc;
			double num13 = ActualHeight / 2.0 - (num14 - double_7) * QuVcRyaqDjK + BSVcRW6rTB9;
			return new Point(num11, num13);
		}
	}

	private void fq4cZ4xilYN(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0, double double_4, bool bool_2, bool bool_3)
	{
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		Brush brush_ = new SolidColorBrush(Color.FromArgb(90, 250, 204, 21));
		Brush brush_2 = new SolidColorBrush(Color.FromArgb(95, 239, 68, 68));
		Pen pen_ = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.5);
		Pen pen_2 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.5);
		Brush brush_3 = new SolidColorBrush(Color.FromArgb(70, 2, 132, 199));
		Pen pen_3 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.5);
		Brush brush = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush2 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		Brush brush3 = new SolidColorBrush(Color.FromRgb(224, 242, 254));
		bool flag = ViewModel?.IsDistinguishSigns ?? true;
		HTAnalysisViewModel viewModel = ViewModel;
		double num = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
		double num2 = 1.0;
		foreach (HtBeam item3 in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam htBeam) => htBeam.Story == int_0))
		{
			if (item3.Stations == null || item3.Stations.Count <= 0)
			{
				if (!(Math.Abs(item3.Mleft) <= num2))
				{
					num2 = Math.Abs(item3.Mleft);
				}
				if (!(Math.Abs(item3.Mmid) <= num2))
				{
					num2 = Math.Abs(item3.Mmid);
				}
				if (Math.Abs(item3.Mright) > num2)
				{
					num2 = Math.Abs(item3.Mright);
				}
				continue;
			}
			foreach (HtStationForce station in item3.Stations)
			{
				if (Math.Abs(station.M3) > num2)
				{
					num2 = Math.Abs(station.M3);
				}
			}
		}
		double num3 = 0.55 * QuVcRyaqDjK * (double_4 / 1.0) / Math.Max(5.0, num2);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (HtBeam b in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam bm) => bm.Story == int_0))
		{
			if (b.N1 == null || b.N2 == null || b.Stations.Count < 2)
			{
				continue;
			}
			Point point_ = MSIcZwI8Jmu(b.N1.X, b.N1.Y);
			Point point_2 = MSIcZwI8Jmu(b.N2.X, b.N2.Y);
			double num4 = point_2.X - point_.X;
			double num5 = point_2.Y - point_.Y;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (!(num6 > 0.0))
			{
				continue;
			}
			double num7 = (0.0 - num5) / num6;
			double num8 = num4 / num6;
			if (Math.Abs(num4) < Math.Abs(num5))
			{
				if (!(num7 >= 0.0))
				{
					num7 = 0.0 - num7;
					num8 = 0.0 - num8;
				}
			}
			else if (num8 < 0.0)
			{
				num7 = 0.0 - num7;
				num8 = 0.0 - num8;
			}
			double num9;
			for (num9 = Math.Atan2(num5, num4) * 180.0 / Math.PI - 90.0; num9 < -90.0; num9 += 180.0)
			{
			}
			while (num9 > 90.0)
			{
				num9 -= 180.0;
			}
			double vDaGgeXbhfW = b.ClipStart;
			double bFFGgl9bbUd = b.ClipEnd;
			vDaGgeXbhfW = Math.Min(vDaGgeXbhfW, b.L * 0.35);
			bFFGgl9bbUd = Math.Min(bFFGgl9bbUd, b.L * 0.35);
			List<(double, double)> list = ITvcZoe4mMc(b.Stations, b.L, vDaGgeXbhfW, b.L - bFFGgl9bbUd, 40);
			List<(double, double, bool)> list_ = y5ecZkR8IeJ(b.Stations, b.L, vDaGgeXbhfW, b.L - bFFGgl9bbUd);
			if (!flag)
			{
				uUHcZpldFye(drawingContext_0, list, list_, b.L, point_, point_2, num4, num5, num7, num8, num3, bool_2, brush_3, pen_3);
			}
			else
			{
				SdccZdocATy(drawingContext_0, list, list_, b.L, point_, point_2, num4, num5, num7, num8, num3, bool_2, brush_, brush_2, pen_, pen_2);
			}
			if (!bool_3)
			{
				continue;
			}
			string item = $"{b.Dir}_{Math.Round(b.N1.X * 10.0):F0}_{Math.Round(b.N1.Y * 10.0):F0}";
			if (!hashSet.Contains(item) && Math.Abs(b.Mleft) >= num)
			{
				Brush brush_4;
				if (flag)
				{
					brush_4 = ((b.Mleft >= 0.0) ? brush : brush2);
				}
				else
				{
					brush_4 = brush3;
				}
				string string_ = ((!(b.Mleft > 0.0)) ? $"{b.Mleft:F2}" : $"+{b.Mleft:F2}");
				Point point_3 = new Point(point_.X + vDaGgeXbhfW / b.L * num4, point_.Y + vDaGgeXbhfW / b.L * num5);
				BcfcZYkP4Oi(drawingContext_0, string_, point_3, num7, num8, b.Mleft, num3, num9, brush_4);
				hashSet.Add(item);
			}
			if (!(Math.Abs(b.Mmid) < num))
			{
				List<(double, double)> list2 = list.Where(((double X, double M) s) => !(s.X < vDaGgeXbhfW) && s.X <= b.L - bFFGgl9bbUd).ToList();
				(double, double) tuple = ((list2.Count <= 0) ? default((double, double)) : list2.OrderBy(((double X, double M) s) => Math.Abs(s.M - b.Mmid)).FirstOrDefault());
				double num10 = ((!(tuple.Item1 <= 0.0) && !(b.L <= 0.0)) ? (tuple.Item1 / b.L) : 0.5);
				Point point_4 = new Point(point_.X + num10 * num4, point_.Y + num10 * num5);
				Brush brush_5;
				if (flag)
				{
					brush_5 = ((b.Mmid >= 0.0) ? brush : brush2);
				}
				else
				{
					brush_5 = brush;
				}
				string string_2 = ((!(b.Mmid > 0.0)) ? $"{b.Mmid:F2}" : $"+{b.Mmid:F2}");
				BcfcZYkP4Oi(drawingContext_0, string_2, point_4, num7, num8, b.Mmid, num3, num9, brush_5);
			}
			string item2 = $"{b.Dir}_{Math.Round(b.N2.X * 10.0):F0}_{Math.Round(b.N2.Y * 10.0):F0}";
			if (!hashSet.Contains(item2) && Math.Abs(b.Mright) >= num)
			{
				Brush brush_6;
				if (flag)
				{
					brush_6 = ((b.Mright >= 0.0) ? brush : brush2);
				}
				else
				{
					brush_6 = brush3;
				}
				string string_3 = ((b.Mright <= 0.0) ? $"{b.Mright:F2}" : $"+{b.Mright:F2}");
				Point point_5 = new Point(point_.X + (b.L - bFFGgl9bbUd) / b.L * num4, point_.Y + (b.L - bFFGgl9bbUd) / b.L * num5);
				BcfcZYkP4Oi(drawingContext_0, string_3, point_5, num7, num8, b.Mright, num3, num9, brush_6);
				hashSet.Add(item2);
			}
		}
	}

	private static List<(double, double)> ITvcZoe4mMc(List<HtStationForce> list_1, double double_4, double double_5, double double_6, int int_0)
	{
		List<(double, double)> list = new List<(double, double)>();
		if (list_1 == null || list_1.Count == 0 || !(double_6 > double_5))
		{
			return list;
		}
		int num = Math.Max(30, int_0);
		double num2 = (double_6 - double_5) / (double)num;
		for (int i = 0; i <= num; i++)
		{
			double num3 = double_5 + (double)i * num2;
			list.Add((num3, f6NcRJ0SXnj(num3)));
		}
		foreach (HtStationForce C6XGgmpxw1t in list_1)
		{
			if (C6XGgmpxw1t.IsMeshNode && C6XGgmpxw1t.X > double_5 + 0.0001 && C6XGgmpxw1t.X < double_6 - 0.0001 && !list.Any(((double X, double M) r) => Math.Abs(r.X - C6XGgmpxw1t.X) < 0.0001))
			{
				list.Add((C6XGgmpxw1t.X, C6XGgmpxw1t.M));
			}
		}
		return list.OrderBy(((double X, double M) r) => r.X).ToList();
		double f6NcRJ0SXnj(double num4)
		{
			if (!(num4 > list_1[0].X))
			{
				return list_1[0].M;
			}
			if (!(num4 < list_1[list_1.Count - 1].X))
			{
				return list_1[list_1.Count - 1].M;
			}
			for (int j = 0; j < list_1.Count - 1; j++)
			{
				if (!(num4 < list_1[j].X) && num4 <= list_1[j + 1].X)
				{
					double num5 = list_1[j + 1].X - list_1[j].X;
					if (num5 >= 1E-09)
					{
						double num6 = (num4 - list_1[j].X) / num5;
						return list_1[j].M + num6 * (list_1[j + 1].M - list_1[j].M);
					}
					return list_1[j].M;
				}
			}
			return list_1[list_1.Count - 1].M;
		}
	}

	private static List<(double, double, bool)> y5ecZkR8IeJ(List<HtStationForce> list_1, double double_4, double double_5, double double_6)
	{
		List<(double, double, bool)> list = new List<(double, double, bool)>();
		if (list_1 == null || list_1.Count == 0 || double_4 <= 0.0 || !(double_6 > double_5))
		{
			return list;
		}
		list.Add((double_5, PcicRD3846W(double_5), true));
		foreach (HtStationForce item in list_1)
		{
			if (item.X > double_5 + 0.0001 && item.X < double_6 - 0.0001 && item.IsMeshNode)
			{
				list.Add((item.X, item.M, true));
			}
		}
		list.Add((double_6, PcicRD3846W(double_6), true));
		return list;
		double PcicRD3846W(double num)
		{
			if (!(num > list_1[0].X))
			{
				return list_1[0].M;
			}
			if (!(num < list_1[list_1.Count - 1].X))
			{
				return list_1[list_1.Count - 1].M;
			}
			for (int i = 0; i < list_1.Count - 1; i++)
			{
				if (!(num < list_1[i].X) && num <= list_1[i + 1].X)
				{
					double num2 = list_1[i + 1].X - list_1[i].X;
					if (!(num2 >= 1E-09))
					{
						return list_1[i].M;
					}
					double num3 = (num - list_1[i].X) / num2;
					return list_1[i].M + num3 * (list_1[i + 1].M - list_1[i].M);
				}
			}
			return list_1[list_1.Count - 1].M;
		}
	}

	private static List<(double, double, bool)> rrIcZAw2rFd(List<HtStationForce> list_1, double double_4, double double_5, double double_6)
	{
		List<(double, double, bool)> list = new List<(double, double, bool)>();
		if (list_1 == null || list_1.Count == 0 || double_4 <= 0.0 || !(double_6 > double_5))
		{
			return list;
		}
		list.Add((double_5, AvucRb5GMPV(double_5), true));
		foreach (HtStationForce item in list_1)
		{
			if (item.X > double_5 + 0.0001 && item.X < double_6 - 0.0001)
			{
				list.Add((item.X, item.T, item.IsMeshNode));
			}
		}
		list.Add((double_6, AvucRb5GMPV(double_6), true));
		return list;
		double AvucRb5GMPV(double num)
		{
			if (!(num > list_1[0].X))
			{
				return list_1[0].T;
			}
			if (num < list_1[list_1.Count - 1].X)
			{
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
				if (!(num3 < 1E-09))
				{
					double num4 = (num - list_1[num2].X) / num3;
					return list_1[num2].T + num4 * (list_1[num2 + 1].T - list_1[num2].T);
				}
				return list_1[num2].T;
			}
			return list_1[list_1.Count - 1].T;
		}
	}

	private static List<(double, double, bool)> Vs7cZFnKtpe(List<HtStationForce> list_1, double double_4, double double_5, double double_6)
	{
		List<(double, double, bool)> list = new List<(double, double, bool)>();
		if (list_1 == null || list_1.Count == 0 || double_4 <= 0.0 || !(double_6 > double_5))
		{
			return list;
		}
		list.Add((double_5, TeRcRvNZwA0(double_5), true));
		foreach (HtStationForce item in list_1)
		{
			if (item.X > double_5 + 0.0001 && item.X < double_6 - 0.0001)
			{
				list.Add((item.X, item.V2, item.IsMeshNode));
			}
		}
		list.Add((double_6, TeRcRvNZwA0(double_6), true));
		return list;
		double TeRcRvNZwA0(double num)
		{
			if (num > list_1[0].X)
			{
				if (!(num < list_1[list_1.Count - 1].X))
				{
					return list_1[list_1.Count - 1].V2;
				}
				int num2 = 0;
				while (true)
				{
					if (num2 >= list_1.Count - 1)
					{
						return list_1[list_1.Count - 1].V2;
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
					return list_1[num2].V2 + num4 * (list_1[num2 + 1].V2 - list_1[num2].V2);
				}
				return list_1[num2].V2;
			}
			return list_1[0].V2;
		}
	}

	private void BcfcZYkP4Oi(DrawingContext drawingContext_0, string string_1, Point point_2, double double_4, double double_5, double double_6, double double_7, double double_8, Brush brush_0)
	{
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		bool num = ViewModel?.IsCanvasLightMode ?? false;
		Brush foreground = brush_0;
		Brush brush = (num ? Brushes.White : aIicJnnhaBd);
		Pen pen = ((!num) ? null : new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 0.6));
		if (num && brush_0 is SolidColorBrush solidColorBrush && !(0.299 * (double)(int)solidColorBrush.Color.R + 0.587 * (double)(int)solidColorBrush.Color.G + 0.114 * (double)(int)solidColorBrush.Color.B <= 175.0))
		{
			foreground = new SolidColorBrush(Color.FromRgb(15, 23, 42));
		}
		FormattedText formattedText = new FormattedText(string_1, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, foreground, 1.0);
		double value = double_6 * double_7;
		double num2 = 2.0;
		double num3 = Math.Abs(value) + num2;
		double num4 = ((double_6 < 0.0) ? (-1.0) : 1.0);
		Point val = new Point(point_2.X + double_4 * (num4 * num3), point_2.Y + double_5 * (num4 * num3));
		drawingContext_0.PushTransform(new RotateTransform(double_8, val.X, val.Y));
		Rect rectangle = new Rect(val.X - formattedText.Width / 2.0 - 2.0, val.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 4.0, formattedText.Height + 2.0);
		drawingContext_0.DrawRoundedRectangle(brush, pen, rectangle, 2.0, 2.0);
		drawingContext_0.DrawText(formattedText, new Point(val.X - formattedText.Width / 2.0, val.Y - formattedText.Height / 2.0));
		drawingContext_0.Pop();
	}

	private void SdccZdocATy(DrawingContext drawingContext_0, List<(double, double)> list_1, List<(double, double, bool)> list_2, double double_4, Point point_2, Point point_3, double double_5, double double_6, double double_7, double double_8, double double_9, bool bool_2, Brush brush_0, Brush brush_1, Pen pen_0, Pen pen_1)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		int num = list_1?.Count ?? 0;
		if (num < 2 || !(double_4 > 0.0))
		{
			return;
		}
		StreamGeometry streamGeometry = new StreamGeometry();
		StreamGeometry streamGeometry2 = new StreamGeometry();
		StreamGeometry streamGeometry3 = new StreamGeometry();
		StreamGeometry streamGeometry4 = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			using StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open();
			using StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open();
			using StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open();
			for (int i = 0; i < num - 1; i++)
			{
				(double, double) tuple = list_1[i];
				(double, double) tuple2 = list_1[i + 1];
				double num2 = tuple.Item1 / double_4;
				double num3 = tuple2.Item1 / double_4;
				Point startPoint = new Point(point_2.X + num2 * double_5, point_2.Y + num2 * double_6);
				Point point = new Point(point_2.X + num3 * double_5, point_2.Y + num3 * double_6);
				Point val = new Point(startPoint.X + double_7 * (tuple.Item2 * double_9), startPoint.Y + double_8 * (tuple.Item2 * double_9));
				Point point2 = new Point(point.X + double_7 * (tuple2.Item2 * double_9), point.Y + double_8 * (tuple2.Item2 * double_9));
				double item = tuple.Item2;
				double item2 = tuple2.Item2;
				if (item < 0.0 || !(item2 >= 0.0))
				{
					if (item > 0.0 || !(item2 <= 0.0))
					{
						double num4 = item2 - item;
						double val2 = ((Math.Abs(num4) <= 1E-09) ? 0.5 : ((0.0 - item) / num4));
						val2 = Math.Max(0.0, Math.Min(1.0, val2));
						double num5 = (tuple.Item1 + val2 * (tuple2.Item1 - tuple.Item1)) / double_4;
						Point val3 = new Point(point_2.X + num5 * double_5, point_2.Y + num5 * double_6);
						if (item < 0.0)
						{
							if (bool_2)
							{
								streamGeometryContext2.BeginFigure(startPoint, isFilled: true, isClosed: true);
								streamGeometryContext2.LineTo(val, isStroked: true, isSmoothJoin: false);
								streamGeometryContext2.LineTo(val3, isStroked: true, isSmoothJoin: false);
							}
							streamGeometryContext4.BeginFigure(val, isFilled: false, isClosed: false);
							streamGeometryContext4.LineTo(val3, isStroked: true, isSmoothJoin: false);
						}
						else
						{
							if (bool_2)
							{
								streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
								streamGeometryContext.LineTo(val, isStroked: true, isSmoothJoin: false);
								streamGeometryContext.LineTo(val3, isStroked: true, isSmoothJoin: false);
							}
							streamGeometryContext3.BeginFigure(val, isFilled: false, isClosed: false);
							streamGeometryContext3.LineTo(val3, isStroked: true, isSmoothJoin: false);
						}
						if (item2 < 0.0)
						{
							if (bool_2)
							{
								streamGeometryContext2.BeginFigure(val3, isFilled: true, isClosed: true);
								streamGeometryContext2.LineTo(point2, isStroked: true, isSmoothJoin: false);
								streamGeometryContext2.LineTo(point, isStroked: true, isSmoothJoin: false);
							}
							streamGeometryContext4.BeginFigure(val3, isFilled: false, isClosed: false);
							streamGeometryContext4.LineTo(point2, isStroked: true, isSmoothJoin: false);
						}
						else
						{
							if (bool_2)
							{
								streamGeometryContext.BeginFigure(val3, isFilled: true, isClosed: true);
								streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
								streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
							}
							streamGeometryContext3.BeginFigure(val3, isFilled: false, isClosed: false);
							streamGeometryContext3.LineTo(point2, isStroked: true, isSmoothJoin: false);
						}
					}
					else
					{
						if (bool_2)
						{
							streamGeometryContext2.BeginFigure(startPoint, isFilled: true, isClosed: true);
							streamGeometryContext2.LineTo(val, isStroked: true, isSmoothJoin: false);
							streamGeometryContext2.LineTo(point2, isStroked: true, isSmoothJoin: false);
							streamGeometryContext2.LineTo(point, isStroked: true, isSmoothJoin: false);
						}
						streamGeometryContext4.BeginFigure(val, isFilled: false, isClosed: false);
						streamGeometryContext4.LineTo(point2, isStroked: true, isSmoothJoin: false);
					}
				}
				else
				{
					if (bool_2)
					{
						streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext.LineTo(val, isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
					}
					streamGeometryContext3.BeginFigure(val, isFilled: false, isClosed: false);
					streamGeometryContext3.LineTo(point2, isStroked: true, isSmoothJoin: false);
				}
			}
		}
		((Freezable)streamGeometry).Freeze();
		((Freezable)streamGeometry2).Freeze();
		((Freezable)streamGeometry3).Freeze();
		((Freezable)streamGeometry4).Freeze();
		if (bool_2)
		{
			drawingContext_0.DrawGeometry(brush_0, null, streamGeometry);
			drawingContext_0.DrawGeometry(brush_1, null, streamGeometry2);
		}
		drawingContext_0.DrawGeometry(null, pen_0, streamGeometry3);
		drawingContext_0.DrawGeometry(null, pen_1, streamGeometry4);
		if (list_2 == null || list_2.Count <= 0)
		{
			return;
		}
		Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
		((Freezable)pen).Freeze();
		for (int j = 0; j < list_2.Count; j++)
		{
			(double, double, bool) tuple3 = list_2[j];
			double num6 = tuple3.Item1 / double_4;
			Point point3 = new Point(point_2.X + num6 * double_5, point_2.Y + num6 * double_6);
			Point point4 = new Point(point3.X + double_7 * (tuple3.Item2 * double_9), point3.Y + double_8 * (tuple3.Item2 * double_9));
			if (j == 0 || j == list_2.Count - 1)
			{
				Pen pen2 = ((tuple3.Item2 < 0.0) ? pen_1 : pen_0);
				drawingContext_0.DrawLine(pen2, point3, point4);
			}
			else if (tuple3.Item3)
			{
				drawingContext_0.DrawLine(pen, point3, point4);
			}
		}
	}

	private void uUHcZpldFye(DrawingContext drawingContext_0, List<(double, double)> list_1, List<(double, double, bool)> list_2, double double_4, Point point_2, Point point_3, double double_5, double double_6, double double_7, double double_8, double double_9, bool bool_2, Brush brush_0, Pen pen_0)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		int num = list_1?.Count ?? 0;
		if (num < 2 || !(double_4 > 0.0))
		{
			return;
		}
		StreamGeometry streamGeometry = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			Point startPoint = new Point(point_2.X + list_1[0].Item1 / double_4 * double_5, point_2.Y + list_1[0].Item1 / double_4 * double_6);
			Point point = new Point(point_2.X + list_1[num - 1].Item1 / double_4 * double_5, point_2.Y + list_1[num - 1].Item1 / double_4 * double_6);
			streamGeometryContext.BeginFigure(startPoint, bool_2, isClosed: false);
			for (int i = 0; i < num; i++)
			{
				(double, double) tuple = list_1[i];
				double num2 = tuple.Item1 / double_4;
				Point val = new Point(point_2.X + num2 * double_5, point_2.Y + num2 * double_6);
				double num3 = tuple.Item2 * double_9;
				Point point2 = new Point(val.X + double_7 * num3, val.Y + double_8 * num3);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
			}
			streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
		}
		((Freezable)streamGeometry).Freeze();
		if (bool_2)
		{
			drawingContext_0.DrawGeometry(brush_0, null, streamGeometry);
		}
		drawingContext_0.DrawGeometry(null, pen_0, streamGeometry);
		if (list_2 == null || list_2.Count <= 0)
		{
			return;
		}
		Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
		((Freezable)pen).Freeze();
		for (int j = 0; j < list_2.Count; j++)
		{
			(double, double, bool) tuple2 = list_2[j];
			double num4 = tuple2.Item1 / double_4;
			Point point3 = new Point(point_2.X + num4 * double_5, point_2.Y + num4 * double_6);
			Point point4 = new Point(point3.X + double_7 * (tuple2.Item2 * double_9), point3.Y + double_8 * (tuple2.Item2 * double_9));
			if (j == 0 || j == list_2.Count - 1)
			{
				drawingContext_0.DrawLine(pen_0, point3, point4);
			}
			else if (tuple2.Item3)
			{
				drawingContext_0.DrawLine(pen, point3, point4);
			}
		}
	}

	private void L0dcZtq5AYp(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0, double double_4, bool bool_2, bool bool_3)
	{
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_0615: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b39: Unknown result type (might be due to invalid IL or missing references)
		//IL_094a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a55: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		Brush brush = new SolidColorBrush(Color.FromArgb(90, 250, 204, 21));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(95, 239, 68, 68));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.5);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.5);
		Brush brush3 = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		HTAnalysisViewModel viewModel = ViewModel;
		double num = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
		double num2 = 1.0;
		foreach (HtBeam item3 in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam b) => b.Story == int_0))
		{
			if (item3.Stations == null || item3.Stations.Count <= 0)
			{
				if (!(Math.Abs(item3.Vleft) <= num2))
				{
					num2 = Math.Abs(item3.Vleft);
				}
				if (Math.Abs(item3.Vright) > num2)
				{
					num2 = Math.Abs(item3.Vright);
				}
				continue;
			}
			foreach (HtStationForce station in item3.Stations)
			{
				if (Math.Abs(station.V2) > num2)
				{
					num2 = Math.Abs(station.V2);
				}
			}
		}
		double num3 = 0.5 * QuVcRyaqDjK * (double_4 / 1.0) / Math.Max(10.0, num2);
		foreach (HtBeam item4 in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam bm) => bm.Story == int_0))
		{
			if (item4.N1 == null || item4.N2 == null)
			{
				continue;
			}
			Point val = MSIcZwI8Jmu(item4.N1.X, item4.N1.Y);
			Point val2 = MSIcZwI8Jmu(item4.N2.X, item4.N2.Y);
			double num4 = val2.X - val.X;
			double num5 = val2.Y - val.Y;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (!(num6 > 0.0))
			{
				continue;
			}
			double num7 = (0.0 - num5) / num6;
			double num8 = num4 / num6;
			double num9;
			for (num9 = Math.Atan2(num5, num4) * 180.0 / Math.PI - 90.0; num9 < -90.0; num9 += 180.0)
			{
			}
			while (num9 > 90.0)
			{
				num9 -= 180.0;
			}
			double clipStart = item4.ClipStart;
			double clipEnd = item4.ClipEnd;
			clipStart = Math.Min(clipStart, item4.L * 0.35);
			clipEnd = Math.Min(clipEnd, item4.L * 0.35);
			List<(double, double, bool)> list = Vs7cZFnKtpe(item4.Stations, item4.L, clipStart, item4.L - clipEnd);
			if (list.Count < 2)
			{
				continue;
			}
			Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
			((Freezable)pen3).Freeze();
			int count = list.Count;
			for (int num10 = 0; num10 < count - 1; num10++)
			{
				(double, double, bool) tuple = list[num10];
				(double, double, bool) tuple2 = list[num10 + 1];
				double num11 = tuple.Item1 / item4.L;
				double num12 = tuple2.Item1 / item4.L;
				Point val3 = new Point(val.X + num11 * num4, val.Y + num11 * num5);
				Point val4 = new Point(val.X + num12 * num4, val.Y + num12 * num5);
				Point val5 = new Point(val3.X + num7 * (tuple.Item2 * num3), val3.Y + num8 * (tuple.Item2 * num3));
				Point val6 = new Point(val4.X + num7 * (tuple2.Item2 * num3), val4.Y + num8 * (tuple2.Item2 * num3));
				if (tuple2.Item1 - tuple.Item1 >= 0.0001)
				{
					if (num10 != 0)
					{
						if (tuple.Item3)
						{
							drawingContext_0.DrawLine(pen3, val3, val5);
						}
					}
					else
					{
						drawingContext_0.DrawLine((tuple.Item2 < 0.0) ? pen2 : pen, val3, val5);
					}
					if (num10 == count - 2)
					{
						drawingContext_0.DrawLine((tuple2.Item2 < 0.0) ? pen2 : pen, val4, val6);
					}
					double item = tuple.Item2;
					double item2 = tuple2.Item2;
					if ((item < 0.0 || item2 < 0.0) && (item > 0.0 || !(item2 <= 0.0)))
					{
						double num13 = item2 - item;
						double val7 = ((Math.Abs(num13) <= 1E-09) ? 0.5 : ((0.0 - item) / num13));
						val7 = Math.Max(0.0, Math.Min(1.0, val7));
						Point val8 = new Point(val3.X + val7 * (val4.X - val3.X), val3.Y + val7 * (val4.Y - val3.Y));
						if (bool_2)
						{
							StreamGeometry streamGeometry = new StreamGeometry();
							using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
							{
								streamGeometryContext.BeginFigure(val3, isFilled: true, isClosed: true);
								streamGeometryContext.LineTo(val5, isStroked: true, isSmoothJoin: false);
								streamGeometryContext.LineTo(val8, isStroked: true, isSmoothJoin: false);
							}
							((Freezable)streamGeometry).Freeze();
							drawingContext_0.DrawGeometry((item < 0.0) ? brush2 : brush, null, streamGeometry);
						}
						drawingContext_0.DrawLine((item < 0.0) ? pen2 : pen, val5, val8);
						if (bool_2)
						{
							StreamGeometry streamGeometry2 = new StreamGeometry();
							using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
							{
								streamGeometryContext2.BeginFigure(val8, isFilled: true, isClosed: true);
								streamGeometryContext2.LineTo(val6, isStroked: true, isSmoothJoin: false);
								streamGeometryContext2.LineTo(val4, isStroked: true, isSmoothJoin: false);
							}
							((Freezable)streamGeometry2).Freeze();
							drawingContext_0.DrawGeometry((item2 < 0.0) ? brush2 : brush, null, streamGeometry2);
						}
						drawingContext_0.DrawLine((item2 < 0.0) ? pen2 : pen, val8, val6);
						continue;
					}
					Brush brush5 = ((item + item2 < 0.0) ? brush2 : brush);
					Pen pen4 = ((!(item + item2 < 0.0)) ? pen : pen2);
					if (bool_2)
					{
						StreamGeometry streamGeometry3 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
						{
							streamGeometryContext3.BeginFigure(val3, isFilled: true, isClosed: true);
							streamGeometryContext3.LineTo(val5, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.LineTo(val6, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.LineTo(val4, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry3).Freeze();
						drawingContext_0.DrawGeometry(brush5, null, streamGeometry3);
					}
					drawingContext_0.DrawLine(pen4, val5, val6);
				}
				else
				{
					Pen pen5;
					if (Math.Abs(tuple.Item2) > Math.Abs(tuple2.Item2))
					{
						pen5 = ((tuple.Item2 < 0.0) ? pen2 : pen);
					}
					else
					{
						pen5 = ((tuple2.Item2 >= 0.0) ? pen : pen2);
					}
					drawingContext_0.DrawLine(pen5, val5, val6);
					drawingContext_0.DrawLine(pen3, val3, val5);
				}
			}
			if (bool_3)
			{
				if (Math.Abs(item4.Vleft) >= num)
				{
					Brush foreground = ((!(item4.Vleft < 0.0)) ? brush3 : brush4);
					FormattedText formattedText = new FormattedText($"{item4.Vleft:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground, 1.0);
					double num14 = Math.Abs(item4.Vleft * num3) + 2.0;
					double num15 = ((item4.Vleft < 0.0) ? (-1.0) : 1.0);
					Point val9 = new Point(val.X + clipStart / item4.L * num4, val.Y + clipStart / item4.L * num5);
					Point val10 = new Point(val9.X + num7 * (num15 * num14), val9.Y + num8 * (num15 * num14));
					drawingContext_0.PushTransform(new RotateTransform(num9, val10.X, val10.Y));
					drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val10.X - formattedText.Width / 2.0 - 2.0, val10.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 4.0, formattedText.Height + 2.0), brush: aIicJnnhaBd, pen: null, radiusX: 2.0, radiusY: 2.0);
					drawingContext_0.DrawText(formattedText, new Point(val10.X - formattedText.Width / 2.0, val10.Y - formattedText.Height / 2.0));
					drawingContext_0.Pop();
				}
				if (Math.Abs(item4.Vright) >= num)
				{
					Brush foreground2 = ((item4.Vright < 0.0) ? brush4 : brush3);
					FormattedText formattedText2 = new FormattedText($"{item4.Vright:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground2, 1.0);
					double num16 = Math.Abs(item4.Vright * num3) + 2.0;
					double num17 = ((item4.Vright < 0.0) ? (-1.0) : 1.0);
					Point val11 = new Point(val.X + (item4.L - clipEnd) / item4.L * num4, val.Y + (item4.L - clipEnd) / item4.L * num5);
					Point val12 = new Point(val11.X + num7 * (num17 * num16), val11.Y + num8 * (num17 * num16));
					drawingContext_0.PushTransform(new RotateTransform(num9, val12.X, val12.Y));
					drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val12.X - formattedText2.Width / 2.0 - 2.0, val12.Y - formattedText2.Height / 2.0 - 1.0, formattedText2.Width + 4.0, formattedText2.Height + 2.0), brush: aIicJnnhaBd, pen: null, radiusX: 2.0, radiusY: 2.0);
					drawingContext_0.DrawText(formattedText2, new Point(val12.X - formattedText2.Width / 2.0, val12.Y - formattedText2.Height / 2.0));
					drawingContext_0.Pop();
				}
			}
		}
	}

	private void D5xcZzpe59V(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0, double double_4, bool bool_2, bool bool_3)
	{
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_055c: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e5: Unknown result type (might be due to invalid IL or missing references)
		Brush brush = new SolidColorBrush(Color.FromArgb(85, 250, 204, 21));
		Brush brush2 = new SolidColorBrush(Color.FromArgb(90, 239, 68, 68));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.4);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.4);
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(80, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
		((Freezable)pen3).Freeze();
		Brush brush3 = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		HTAnalysisViewModel viewModel = ViewModel;
		double num = ((viewModel != null && !viewModel.IsFilterSmallValues) ? 0.01 : (ViewModel?.MinDisplayThreshold ?? 1.0));
		double num2 = 1.0;
		foreach (HtBeam item3 in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam b) => b.Story == int_0))
		{
			if (item3.Stations == null || item3.Stations.Count <= 0)
			{
				continue;
			}
			foreach (HtStationForce station in item3.Stations)
			{
				if (Math.Abs(station.T) > num2)
				{
					num2 = Math.Abs(station.T);
				}
			}
		}
		double num3 = 0.5 * QuVcRyaqDjK * (double_4 / 1.0) / Math.Max(2.0, num2);
		foreach (HtBeam item4 in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam bm) => bm.Story == int_0))
		{
			if (item4.N1 == null || item4.N2 == null || item4.Stations.Count < 2)
			{
				continue;
			}
			Point val = MSIcZwI8Jmu(item4.N1.X, item4.N1.Y);
			Point val2 = MSIcZwI8Jmu(item4.N2.X, item4.N2.Y);
			double num4 = val2.X - val.X;
			double num5 = val2.Y - val.Y;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (!(num6 > 0.0))
			{
				continue;
			}
			double num7 = (0.0 - num5) / num6;
			double num8 = num4 / num6;
			double num9;
			for (num9 = Math.Atan2(num5, num4) * 180.0 / Math.PI - 90.0; num9 < -90.0; num9 += 180.0)
			{
			}
			while (num9 > 90.0)
			{
				num9 -= 180.0;
			}
			double clipStart = item4.ClipStart;
			double clipEnd = item4.ClipEnd;
			clipStart = Math.Min(clipStart, item4.L * 0.35);
			clipEnd = Math.Min(clipEnd, item4.L * 0.35);
			List<(double, double, bool)> list = rrIcZAw2rFd(item4.Stations, item4.L, clipStart, item4.L - clipEnd);
			if (list.Count < 2)
			{
				continue;
			}
			int count = list.Count;
			for (int num10 = 0; num10 < count - 1; num10++)
			{
				(double, double, bool) tuple = list[num10];
				(double, double, bool) tuple2 = list[num10 + 1];
				double num11 = tuple.Item1 / item4.L;
				double num12 = tuple2.Item1 / item4.L;
				Point val3 = new Point(val.X + num11 * num4, val.Y + num11 * num5);
				Point val4 = new Point(val.X + num12 * num4, val.Y + num12 * num5);
				Point val5 = new Point(val3.X + num7 * (tuple.Item2 * num3), val3.Y + num8 * (tuple.Item2 * num3));
				Point val6 = new Point(val4.X + num7 * (tuple2.Item2 * num3), val4.Y + num8 * (tuple2.Item2 * num3));
				if (num10 != 0)
				{
					if (tuple.Item3)
					{
						drawingContext_0.DrawLine(pen3, val3, val5);
					}
				}
				else
				{
					drawingContext_0.DrawLine((tuple.Item2 < 0.0) ? pen2 : pen, val3, val5);
				}
				if (num10 == count - 2)
				{
					drawingContext_0.DrawLine((tuple2.Item2 < 0.0) ? pen2 : pen, val4, val6);
				}
				Brush brush5 = ((tuple.Item2 < 0.0) ? brush2 : brush);
				Pen pen4 = ((tuple.Item2 < 0.0) ? pen2 : pen);
				if (bool_2)
				{
					StreamGeometry streamGeometry = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						streamGeometryContext.BeginFigure(val3, isFilled: true, isClosed: true);
						streamGeometryContext.LineTo(val5, isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(val6, isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(val4, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry).Freeze();
					drawingContext_0.DrawGeometry(brush5, null, streamGeometry);
				}
				drawingContext_0.DrawLine(pen4, val5, val6);
			}
			if (bool_3)
			{
				double item = list[0].Item2;
				double item2 = list[count - 1].Item2;
				if (!(Math.Abs(item) < num))
				{
					Brush foreground = ((item < 0.0) ? brush4 : brush3);
					FormattedText formattedText = new FormattedText($"{item:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground, 1.0);
					double num13 = Math.Abs(item * num3) + 2.0;
					double num14 = ((item < 0.0) ? (-1.0) : 1.0);
					Point val7 = new Point(val.X + clipStart / item4.L * num4, val.Y + clipStart / item4.L * num5);
					Point val8 = new Point(val7.X + num7 * (num14 * num13), val7.Y + num8 * (num14 * num13));
					drawingContext_0.PushTransform(new RotateTransform(num9, val8.X, val8.Y));
					drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val8.X - formattedText.Width / 2.0 - 2.0, val8.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 4.0, formattedText.Height + 2.0), brush: aIicJnnhaBd, pen: null, radiusX: 2.0, radiusY: 2.0);
					drawingContext_0.DrawText(formattedText, new Point(val8.X - formattedText.Width / 2.0, val8.Y - formattedText.Height / 2.0));
					drawingContext_0.Pop();
				}
				if (Math.Abs(item2) >= num)
				{
					Brush foreground2 = ((item2 < 0.0) ? brush4 : brush3);
					FormattedText formattedText2 = new FormattedText($"{item2:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground2, 1.0);
					double num15 = Math.Abs(item2 * num3) + 2.0;
					double num16 = ((!(item2 < 0.0)) ? 1.0 : (-1.0));
					Point val9 = new Point(val.X + (item4.L - clipEnd) / item4.L * num4, val.Y + (item4.L - clipEnd) / item4.L * num5);
					Point val10 = new Point(val9.X + num7 * (num16 * num15), val9.Y + num8 * (num16 * num15));
					drawingContext_0.PushTransform(new RotateTransform(num9, val10.X, val10.Y));
					drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val10.X - formattedText2.Width / 2.0 - 2.0, val10.Y - formattedText2.Height / 2.0 - 1.0, formattedText2.Width + 4.0, formattedText2.Height + 2.0), brush: aIicJnnhaBd, pen: null, radiusX: 2.0, radiusY: 2.0);
					drawingContext_0.DrawText(formattedText2, new Point(val10.X - formattedText2.Width / 2.0, val10.Y - formattedText2.Height / 2.0));
					drawingContext_0.Pop();
				}
			}
		}
	}

	private void IFpcPV7pB4b(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		Brush foreground = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		Brush brush = new SolidColorBrush(Color.FromArgb(230, 15, 23, 42));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(239, 68, 68)), 0.8);
		List<HtColumn> list = yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn c) => c.Story == int_0).ToList();
		bool flag = false;
		if (list.Count == 0)
		{
			HtLevel aJoGg6QbMJw = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == int_0);
			if (aJoGg6QbMJw != null)
			{
				list = yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn c) => c.NBot != null && Math.Abs(c.NBot.Z - aJoGg6QbMJw.Elevation) < 0.2).ToList();
				flag = list.Count > 0;
			}
		}
		foreach (HtColumn item in list)
		{
			HtNode htNode = ((flag && item.NBot != null) ? item.NBot : (item.NTop ?? item.NBot));
			if (htNode != null)
			{
				Point val = MSIcZwI8Jmu(htNode.X, htNode.Y);
				double value = ((!flag) ? item.N : Math.Abs(item.N));
				FormattedText formattedText = new FormattedText(flag ? $"Fz={value:F1} kN" : $"{value:F1} kN", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, foreground, 1.0);
				Rect rectangle = new Rect(val.X - formattedText.Width / 2.0 - 4.0, val.Y - formattedText.Height / 2.0 - 2.0, formattedText.Width + 8.0, formattedText.Height + 4.0);
				drawingContext_0.DrawRoundedRectangle(brush, pen, rectangle, 3.0, 3.0);
				drawingContext_0.DrawText(formattedText, new Point(val.X - formattedText.Width / 2.0, val.Y - formattedText.Height / 2.0));
			}
		}
	}

	private void kS2cPnqe5IJ(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0, string string_1)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		bool flag = string_1 == "colM3";
		Brush foreground = new SolidColorBrush(Color.FromRgb(250, 204, 21));
		Brush foreground2 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		Brush brush = new SolidColorBrush(Color.FromArgb(230, 15, 23, 42));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 0.8);
		foreach (HtColumn item in yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn c) => c.Story == int_0))
		{
			if (item.NTop != null)
			{
				Point val = MSIcZwI8Jmu(item.NTop.X, item.NTop.Y);
				double num = item.Width * QuVcRyaqDjK;
				_ = item.Height;
				double value = ((!flag) ? item.M2_top : item.M3_top);
				double value2 = (flag ? item.M3_bot : item.M2_bot);
				if (Math.Abs(value) >= 0.05 || !(Math.Abs(value2) < 0.05))
				{
					string textToFormat = $"T: {value:F1}";
					string textToFormat2 = $"B: {value2:F1} kNm";
					FormattedText formattedText = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground, 1.0);
					FormattedText formattedText2 = new FormattedText(textToFormat2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground2, 1.0);
					double num2 = Math.Max(formattedText.Width, formattedText2.Width) + 10.0;
					double num3 = formattedText.Height + formattedText2.Height + 5.0;
					double num4 = val.X + num / 2.0 + 4.0;
					double num5 = val.Y - num3 / 2.0;
					Rect rectangle = new Rect(num4, num5, num2, num3);
					drawingContext_0.DrawRoundedRectangle(brush, pen, rectangle, 3.0, 3.0);
					drawingContext_0.DrawText(formattedText, new Point(num4 + 5.0, num5 + 2.0));
					drawingContext_0.DrawText(formattedText2, new Point(num4 + 5.0, num5 + 3.0 + formattedText.Height));
				}
			}
		}
	}

	internal static bool kvFcPsUpxVv(HtShellQuad htShellQuad_0)
	{
		if (htShellQuad_0.Vertices != null && htShellQuad_0.Vertices.Length >= 3)
		{
			double num = double.MaxValue;
			double num2 = double.MinValue;
			HtVec[] vertices = htShellQuad_0.Vertices;
			for (int i = 0; i < vertices.Length; i++)
			{
				HtVec htVec = vertices[i];
				if (!(htVec.Z >= num))
				{
					num = htVec.Z;
				}
				if (!(htVec.Z <= num2))
				{
					num2 = htVec.Z;
				}
			}
			return num2 - num <= 0.05;
		}
		return true;
	}

	private void WN7cPHAl9PZ(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0)
	{
		//IL_0b7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b96: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_0764: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c10: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1243: Unknown result type (might be due to invalid IL or missing references)
		//IL_1261: Unknown result type (might be due to invalid IL or missing references)
		//IL_129e: Unknown result type (might be due to invalid IL or missing references)
		//IL_12db: Unknown result type (might be due to invalid IL or missing references)
		//IL_1318: Unknown result type (might be due to invalid IL or missing references)
		//IL_1341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d96: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ede: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf5: Unknown result type (might be due to invalid IL or missing references)
		List<HtShellQuad> list = yju4XAN5B8vaWQyoLta7_0.ShellMesh.Where((HtShellQuad q) => q.Story == int_0 && kvFcPsUpxVv(q)).ToList();
		if (list.Count == 0 || ViewModel == null)
		{
			return;
		}
		string wy3Gg5kdlDL = ViewModel.DisplayMode;
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		foreach (HtShellQuad item in list)
		{
			(double, double)[] array = new (double, double)[4] { item.P1, item.P2, item.P3, item.P4 };
			for (int num = 0; num < 4; num++)
			{
				double cornerValue = item.GetCornerValue(wy3Gg5kdlDL, num);
				string key = OuCcRBVBk1T(array[num].Item1, array[num].Item2);
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = 0.0;
					dictionary2[key] = 0;
				}
				dictionary[key] += cornerValue;
				dictionary2[key]++;
			}
		}
		Dictionary<string, double> woNGguDywxC = new Dictionary<string, double>();
		foreach (KeyValuePair<string, double> item2 in dictionary)
		{
			woNGguDywxC[item2.Key] = item2.Value / (double)dictionary2[item2.Key];
		}
		FiRcRqBFUsK = woNGguDywxC;
		double num2 = ((woNGguDywxC.Count <= 0) ? list.Min((HtShellQuad q) => q.GetValue(wy3Gg5kdlDL)) : woNGguDywxC.Values.Min());
		double num3 = ((woNGguDywxC.Count <= 0) ? list.Max((HtShellQuad q) => q.GetValue(wy3Gg5kdlDL)) : woNGguDywxC.Values.Max());
		Math.Max(1E-12, Math.Max(Math.Abs(num2), Math.Abs(num3)));
		double num4 = list.Min((HtShellQuad q) => Math.Min(q.P1.X, Math.Min(q.P2.X, Math.Min(q.P3.X, q.P4.X))));
		double num5 = list.Max((HtShellQuad q) => Math.Max(q.P1.X, Math.Max(q.P2.X, Math.Max(q.P3.X, q.P4.X))));
		double num6 = list.Min((HtShellQuad q) => Math.Min(q.P1.Y, Math.Min(q.P2.Y, Math.Min(q.P3.Y, q.P4.Y))));
		double num7 = list.Max((HtShellQuad q) => Math.Max(q.P1.Y, Math.Max(q.P2.Y, Math.Max(q.P3.Y, q.P4.Y))));
		double num8 = num5 - num4;
		double num9 = num7 - num6;
		if (!(num8 <= 0.01) && num9 > 0.01)
		{
			double num10 = Math.Max(25.0, Math.Min(60.0, QuVcRyaqDjK));
			int num11 = (int)Math.Ceiling(num8 * num10) + 1;
			int num12 = (int)Math.Ceiling(num9 * num10) + 1;
			int[] array2 = new int[num11 * num12];
			foreach (HtShellQuad item3 in list)
			{
				string key2 = OuCcRBVBk1T(item3.P1.X, item3.P1.Y);
				string key3 = OuCcRBVBk1T(item3.P2.X, item3.P2.Y);
				string key4 = OuCcRBVBk1T(item3.P3.X, item3.P3.Y);
				string key5 = OuCcRBVBk1T(item3.P4.X, item3.P4.Y);
				double double_ = (woNGguDywxC.TryGetValue(key2, out var value) ? value : item3.GetCornerValue(wy3Gg5kdlDL, 0));
				double double_2 = (woNGguDywxC.TryGetValue(key3, out var value2) ? value2 : item3.GetCornerValue(wy3Gg5kdlDL, 1));
				double double_3 = ((!woNGguDywxC.TryGetValue(key4, out var value3)) ? item3.GetCornerValue(wy3Gg5kdlDL, 2) : value3);
				double double_4 = (woNGguDywxC.TryGetValue(key5, out var value4) ? value4 : item3.GetCornerValue(wy3Gg5kdlDL, 3));
				LyKcPU9ifkK(array2, num11, num12, num4, num7, num10, item3.P1.X, item3.P1.Y, double_, item3.P2.X, item3.P2.Y, double_2, item3.P3.X, item3.P3.Y, double_3, item3.P4.X, item3.P4.Y, double_4, num2, num3, 245);
			}
			BitmapSource bitmapSource = BitmapSource.Create(num11, num12, 96.0, 96.0, PixelFormats.Bgra32, null, array2, num11 * 4);
			((Freezable)bitmapSource).Freeze();
			Point val = MSIcZwI8Jmu(num4, num7);
			Point val2 = MSIcZwI8Jmu(num5, num6);
			Rect rectangle = new Rect(val, val2);
			GeometryGroup geometryGroup = new GeometryGroup
			{
				FillRule = FillRule.EvenOdd
			};
			foreach (HtSlab item4 in yju4XAN5B8vaWQyoLta7_0.Slabs.Where((HtSlab s) => s.Story == int_0).ToList())
			{
				if (item4.Boundary == null || item4.Boundary.Count < 3)
				{
					Point val3 = MSIcZwI8Jmu(item4.X1, item4.Y2);
					Point val4 = MSIcZwI8Jmu(item4.X2, item4.Y1);
					RectangleGeometry rectangleGeometry = new RectangleGeometry(new Rect(val3, val4));
					((Freezable)rectangleGeometry).Freeze();
					geometryGroup.Children.Add(rectangleGeometry);
					continue;
				}
				StreamGeometry streamGeometry = new StreamGeometry
				{
					FillRule = FillRule.EvenOdd
				};
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					List<HtVec>[] first = new List<HtVec>[1] { item4.Boundary };
					IEnumerable<List<HtVec>> holes = item4.Holes;
					foreach (List<HtVec> item5 in first.Concat(holes ?? Enumerable.Empty<List<HtVec>>()))
					{
						if (item5 != null && item5.Count >= 3)
						{
							streamGeometryContext.BeginFigure(MSIcZwI8Jmu(item5[0].X, item5[0].Y), isFilled: true, isClosed: true);
							for (int num13 = 1; num13 < item5.Count; num13++)
							{
								streamGeometryContext.LineTo(MSIcZwI8Jmu(item5[num13].X, item5[num13].Y), isStroked: true, isSmoothJoin: false);
							}
						}
					}
				}
				((Freezable)streamGeometry).Freeze();
				geometryGroup.Children.Add(streamGeometry);
			}
			((Freezable)geometryGroup).Freeze();
			if (geometryGroup.Children.Count > 0)
			{
				drawingContext_0.PushClip(geometryGroup);
			}
			drawingContext_0.DrawImage(bitmapSource, rectangle);
			if (ViewModel.IsShowFemMesh)
			{
				Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(45, 0, 0, 0)), 0.65);
				((Freezable)pen).Freeze();
				foreach (HtShellQuad item6 in list)
				{
					Point val5 = MSIcZwI8Jmu(item6.P1.X, item6.P1.Y);
					Point val6 = MSIcZwI8Jmu(item6.P2.X, item6.P2.Y);
					Point val7 = MSIcZwI8Jmu(item6.P3.X, item6.P3.Y);
					Point val8 = MSIcZwI8Jmu(item6.P4.X, item6.P4.Y);
					drawingContext_0.DrawLine(pen, val5, val6);
					drawingContext_0.DrawLine(pen, val6, val7);
					drawingContext_0.DrawLine(pen, val7, val8);
					drawingContext_0.DrawLine(pen, val8, val5);
				}
			}
			if (geometryGroup.Children.Count > 0)
			{
				drawingContext_0.Pop();
			}
		}
		foreach (IGrouping<int, HtShellQuad> aQXGgqMfdoa in from q in list
			group q by q.Bay)
		{
			double num14 = aQXGgqMfdoa.SelectMany((HtShellQuad q) => new double[4]
			{
				(!woNGguDywxC.TryGetValue(OuCcRBVBk1T(q.P1.X, q.P1.Y), out var value6)) ? q.GetCornerValue(wy3Gg5kdlDL, 0) : value6,
				(!woNGguDywxC.TryGetValue(OuCcRBVBk1T(q.P2.X, q.P2.Y), out var value7)) ? q.GetCornerValue(wy3Gg5kdlDL, 1) : value7,
				(!woNGguDywxC.TryGetValue(OuCcRBVBk1T(q.P3.X, q.P3.Y), out var value8)) ? q.GetCornerValue(wy3Gg5kdlDL, 2) : value8,
				(!woNGguDywxC.TryGetValue(OuCcRBVBk1T(q.P4.X, q.P4.Y), out var value9)) ? q.GetCornerValue(wy3Gg5kdlDL, 3) : value9
			}).DefaultIfEmpty(0.0).Max();
			double num15 = aQXGgqMfdoa.SelectMany((HtShellQuad q) => new double[4]
			{
				(!woNGguDywxC.TryGetValue(OuCcRBVBk1T(q.P1.X, q.P1.Y), out var value6)) ? q.GetCornerValue(wy3Gg5kdlDL, 0) : value6,
				(!woNGguDywxC.TryGetValue(OuCcRBVBk1T(q.P2.X, q.P2.Y), out var value7)) ? q.GetCornerValue(wy3Gg5kdlDL, 1) : value7,
				(!woNGguDywxC.TryGetValue(OuCcRBVBk1T(q.P3.X, q.P3.Y), out var value8)) ? q.GetCornerValue(wy3Gg5kdlDL, 2) : value8,
				(!woNGguDywxC.TryGetValue(OuCcRBVBk1T(q.P4.X, q.P4.Y), out var value9)) ? q.GetCornerValue(wy3Gg5kdlDL, 3) : value9
			}).DefaultIfEmpty(0.0).Min();
			HtShellQuad htShellQuad = aQXGgqMfdoa.OrderBy((HtShellQuad q) => Math.Pow(q.Cx - aQXGgqMfdoa.Average((HtShellQuad x) => x.Cx), 2.0) + Math.Pow(q.Cy - aQXGgqMfdoa.Average((HtShellQuad x) => x.Cy), 2.0)).FirstOrDefault();
			if (htShellQuad != null && num14 > 0.5)
			{
				Point val9 = MSIcZwI8Jmu(htShellQuad.Cx, htShellQuad.Cy);
				FormattedText formattedText = new FormattedText($"+{num14:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, new SolidColorBrush(Color.FromRgb(6, 182, 212)), 1.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val9.X - formattedText.Width / 2.0 - 2.0, val9.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 4.0, formattedText.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(160, 15, 23, 42)), pen: null, radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText, new Point(val9.X - formattedText.Width / 2.0, val9.Y - formattedText.Height / 2.0));
			}
			if (!(num15 < -0.5))
			{
				continue;
			}
			(double, double) tuple = (0.0, 0.0);
			double num16 = double.MaxValue;
			foreach (HtShellQuad item7 in aQXGgqMfdoa)
			{
				(double, double)[] array3 = new (double, double)[4] { item7.P1, item7.P2, item7.P3, item7.P4 };
				for (int num17 = 0; num17 < 4; num17++)
				{
					double num18 = (woNGguDywxC.TryGetValue(OuCcRBVBk1T(array3[num17].Item1, array3[num17].Item2), out var value5) ? value5 : item7.GetCornerValue(wy3Gg5kdlDL, num17));
					if (!(Math.Abs(num18 - num15) >= num16))
					{
						num16 = Math.Abs(num18 - num15);
						tuple = array3[num17];
					}
				}
			}
			if (num16 < 0.1)
			{
				Point val10 = MSIcZwI8Jmu(tuple.Item1, tuple.Item2);
				FormattedText formattedText2 = new FormattedText($"{num15:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, new SolidColorBrush(Color.FromRgb(249, 115, 22)), 1.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val10.X - formattedText2.Width / 2.0 - 2.0, val10.Y - formattedText2.Height / 2.0 - 1.0, formattedText2.Width + 4.0, formattedText2.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(160, 15, 23, 42)), pen: null, radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText2, new Point(val10.X - formattedText2.Width / 2.0, val10.Y - formattedText2.Height / 2.0));
			}
		}
		string text = ((!(ViewModel.DisplayMode == "shellUz")) ? "kNm/m" : "mm");
		string text2 = ViewModel.DisplayMode switch
		{
			"shellMxx" => "Mxx (Uốn X)", 
			"shellUz" => "Uz (Độ võng)", 
			"shellMxy" => "Mxy (Xoắn)", 
			"shellMyy" => "Myy (Uốn Y)", 
			_ => ViewModel.DisplayMode, 
		};
		double num19 = 286.0;
		double num20 = 14.0;
		double num21 = Math.Max(14.0, ActualWidth - num19 - 24.0);
		double num22 = 24.0;
		drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(num21 - 8.0, 6.0, 302.0, 50.0), brush: new SolidColorBrush(Color.FromArgb(225, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0), radiusX: 4.0, radiusY: 4.0);
		Color[] array4 = Enumerable.Reverse(L4WcJHbamkM).Concat(AV1cJseDOXI).ToArray();
		double num23 = num19 / (double)array4.Length;
		for (int num24 = 0; num24 < array4.Length; num24++)
		{
			drawingContext_0.DrawRectangle(rectangle: new Rect(num21 + (double)num24 * num23, num22, num23, num20), brush: new SolidColorBrush(array4[num24]), pen: new Pen(new SolidColorBrush(Color.FromArgb(60, 0, 0, 0)), 0.5));
		}
		FormattedText formattedText3 = new FormattedText(text2 + " (" + text + ")", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, Brushes.White, 1.0);
		FormattedText formattedText4 = new FormattedText($"{num2:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(217, 70, 239)), 1.0);
		FormattedText formattedText5 = new FormattedText($"{num2 * 0.5:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.0, new SolidColorBrush(Color.FromRgb(249, 115, 22)), 1.0);
		FormattedText formattedText6 = new FormattedText("0.0", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(34, 197, 94)), 1.0);
		FormattedText formattedText7 = new FormattedText($"+{num3 * 0.5:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.0, new SolidColorBrush(Color.FromRgb(6, 182, 212)), 1.0);
		FormattedText formattedText8 = new FormattedText($"+{num3:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(147, 197, 253)), 1.0);
		drawingContext_0.DrawText(formattedText3, new Point(num21, num22 - formattedText3.Height - 3.0));
		drawingContext_0.DrawText(formattedText4, new Point(num21, num22 + num20 + 2.0));
		drawingContext_0.DrawText(formattedText5, new Point(num21 + num19 * 0.25 - formattedText5.Width / 2.0, num22 + num20 + 2.0));
		drawingContext_0.DrawText(formattedText6, new Point(num21 + num19 * (2205.0 / 4095.0) - formattedText6.Width / 2.0, num22 + num20 + 2.0));
		drawingContext_0.DrawText(formattedText7, new Point(num21 + num19 * 0.75 - formattedText7.Width / 2.0, num22 + num20 + 2.0));
		drawingContext_0.DrawText(formattedText8, new Point(num21 + num19 - formattedText8.Width, num22 + num20 + 2.0));
	}

	internal static void LyKcPU9ifkK(int[] int_0, int int_1, int int_2, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, byte byte_0 = 245)
	{
		double AVEGgawMvmM = 0.25 * (double_7 + double_10 + double_13 + double_16);
		double agiGggrxTjZ = 0.25 * (double_8 + double_11 + double_14 + double_17);
		double bWyGgA0yM8I = 0.25 * (double_9 + double_12 + double_15 + double_18);
		k6McRG2advZ(double_7, double_8, double_9, double_10, double_11, double_12);
		k6McRG2advZ(double_10, double_11, double_12, double_13, double_14, double_15);
		k6McRG2advZ(double_13, double_14, double_15, double_16, double_17, double_18);
		k6McRG2advZ(double_16, double_17, double_18, double_7, double_8, double_9);
		void k6McRG2advZ(double num3, double num5, double num25, double num4, double num2, double num26)
		{
			double num = (num2 - agiGggrxTjZ) * (num3 - AVEGgawMvmM) + (AVEGgawMvmM - num4) * (num5 - agiGggrxTjZ);
			if (Math.Abs(num) >= 1E-10)
			{
				double num6 = 1.0 / num;
				double num7 = Math.Min(num3, Math.Min(num4, AVEGgawMvmM)) - 0.06;
				double num8 = Math.Max(num3, Math.Max(num4, AVEGgawMvmM)) + 0.06;
				double num9 = Math.Min(num5, Math.Min(num2, agiGggrxTjZ)) - 0.06;
				double num10 = Math.Max(num5, Math.Max(num2, agiGggrxTjZ)) + 0.06;
				int num11 = Math.Max(0, Math.Min(int_1 - 1, (int)Math.Floor((num7 - double_4) * double_6)));
				int num12 = Math.Max(0, Math.Min(int_1 - 1, (int)Math.Ceiling((num8 - double_4) * double_6)));
				int num13 = Math.Max(0, Math.Min(int_2 - 1, (int)Math.Floor((double_5 - num10) * double_6)));
				int num14 = Math.Max(0, Math.Min(int_2 - 1, (int)Math.Ceiling((double_5 - num9) * double_6)));
				for (int i = num13; i <= num14; i++)
				{
					double num15 = double_5 - (double)i / double_6;
					int num16 = i * int_1;
					for (int j = num11; j <= num12; j++)
					{
						double num17 = double_4 + (double)j / double_6;
						double num18 = ((num2 - agiGggrxTjZ) * (num17 - AVEGgawMvmM) + (AVEGgawMvmM - num4) * (num15 - agiGggrxTjZ)) * num6;
						double num19 = ((agiGggrxTjZ - num5) * (num17 - AVEGgawMvmM) + (num3 - AVEGgawMvmM) * (num15 - agiGggrxTjZ)) * num6;
						double num20 = 1.0 - num18 - num19;
						if (num18 < -0.015 || !(num19 >= -0.015) || !(num20 >= -0.015))
						{
							if (int_0[num16 + j] == 0 && !(num18 < -0.05) && num19 >= -0.05 && num20 >= -0.25 && num20 < -0.015)
							{
								double num21 = Math.Max(0.0, Math.Min(1.0, num18));
								double num22 = Math.Max(0.0, Math.Min(1.0, num19));
								double num23 = num21 + num22;
								double num24 = ((num23 <= 1E-12) ? (0.5 * (num25 + num26)) : ((num21 * num25 + num22 * num26) / num23));
								if (double.IsNaN(num24) || double.IsInfinity(num24))
								{
									num24 = 0.0;
								}
								Color color_ = DZhcPiHUBAj(num24, double_19, double_20);
								int_0[num16 + j] = G95cP974SWO(color_, byte_0);
							}
						}
						else
						{
							double num27 = Math.Max(0.0, num18);
							double num28 = Math.Max(0.0, num19);
							double num29 = Math.Max(0.0, num20);
							double num30 = num27 + num28 + num29;
							double num31 = ((!(num30 <= 1E-12)) ? ((num27 * num25 + num28 * num26 + num29 * bWyGgA0yM8I) / num30) : bWyGgA0yM8I);
							if (double.IsNaN(num31) || double.IsInfinity(num31))
							{
								num31 = 0.0;
							}
							Color color_2 = DZhcPiHUBAj(num31, double_19, double_20);
							int_0[num16 + j] = G95cP974SWO(color_2, byte_0);
						}
					}
				}
			}
		}
	}

	internal static bool HQjcPLBL5nN(double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, out double double_18)
	{
		double_18 = 0.0;
		double JEnGgzIibtX = 0.25 * (double_6 + double_9 + double_12 + double_15);
		double iKuGgtOWSqV = 0.25 * (double_7 + double_10 + double_13 + double_16);
		double ltyGasc7skF = 0.25 * (double_8 + double_11 + double_14 + double_17);
		if (WgkcRhCwyBA(double_6, double_7, double_8, double_9, double_10, double_11, out double_18))
		{
			return true;
		}
		if (!WgkcRhCwyBA(double_9, double_10, double_11, double_12, double_13, double_14, out double_18))
		{
			if (WgkcRhCwyBA(double_12, double_13, double_14, double_15, double_16, double_17, out double_18))
			{
				return true;
			}
			if (!WgkcRhCwyBA(double_15, double_16, double_17, double_6, double_7, double_8, out double_18))
			{
				return false;
			}
			return true;
		}
		return true;
		bool WgkcRhCwyBA(double num3, double num5, double num14, double num4, double num2, double num15, out double reference)
		{
			reference = 0.0;
			double num = (num2 - iKuGgtOWSqV) * (num3 - JEnGgzIibtX) + (JEnGgzIibtX - num4) * (num5 - iKuGgtOWSqV);
			if (Math.Abs(num) >= 1E-10)
			{
				double num6 = 1.0 / num;
				double num7 = ((num2 - iKuGgtOWSqV) * (double_4 - JEnGgzIibtX) + (JEnGgzIibtX - num4) * (double_5 - iKuGgtOWSqV)) * num6;
				double num8 = ((iKuGgtOWSqV - num5) * (double_4 - JEnGgzIibtX) + (num3 - JEnGgzIibtX) * (double_5 - iKuGgtOWSqV)) * num6;
				double num9 = 1.0 - num7 - num8;
				if (num7 < -0.02 || !(num8 >= -0.02) || !(num9 >= -0.02))
				{
					return false;
				}
				double num10 = Math.Max(0.0, num7);
				double num11 = Math.Max(0.0, num8);
				double num12 = Math.Max(0.0, num9);
				double num13 = num10 + num11 + num12;
				reference = ((num13 <= 1E-12) ? ltyGasc7skF : ((num10 * num14 + num11 * num15 + num12 * ltyGasc7skF) / num13));
				return true;
			}
			return false;
		}
	}

	private void X6UcPC46Q9g(DrawingContext drawingContext_0)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		if (m5KcR7WJRD2.HasValue && !string.IsNullOrEmpty(RdCcRO3fowg))
		{
			Point value = m5KcR7WJRD2.Value;
			FormattedText formattedText = new FormattedText(RdCcRO3fowg, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, Brushes.White, 1.0);
			double num = formattedText.Width + 16.0;
			double num2 = formattedText.Height + 10.0;
			double num3 = value.X + 14.0;
			double num4 = value.Y + 14.0;
			if (num3 + num > ActualWidth - 10.0)
			{
				num3 = value.X - num - 12.0;
			}
			if (!(num4 + num2 <= ActualHeight - 10.0))
			{
				num4 = value.Y - num2 - 12.0;
			}
			if (!(num3 >= 10.0))
			{
				num3 = 10.0;
			}
			if (num4 < 10.0)
			{
				num4 = 10.0;
			}
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(num3, num4, num, num2), brush: new SolidColorBrush(Color.FromArgb(235, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.2), radiusX: 4.0, radiusY: 4.0);
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(56, 189, 248)), new Pen(Brushes.White, 1.0), value, 3.5, 3.5);
			drawingContext_0.DrawText(formattedText, new Point(num3 + 8.0, num4 + 5.0));
		}
	}

	internal static Color DZhcPiHUBAj(double double_4, double double_5, double double_6)
	{
		if (double_5 >= -1E-06 || !(double_6 > 1E-06))
		{
			if (double_5 < -1E-06)
			{
				double num = Math.Max(0.0001, double_6 - double_5);
				int num2 = (int)((double_6 - double_4) / num * (double)L4WcJHbamkM.Length);
				if (num2 < 0)
				{
					num2 = 0;
				}
				if (num2 >= L4WcJHbamkM.Length)
				{
					num2 = L4WcJHbamkM.Length - 1;
				}
				return L4WcJHbamkM[num2];
			}
			double num3 = Math.Max(0.0001, double_6 - double_5);
			int num4 = (int)((double_4 - double_5) / num3 * (double)AV1cJseDOXI.Length);
			if (num4 < 0)
			{
				num4 = 0;
			}
			if (num4 >= AV1cJseDOXI.Length)
			{
				num4 = AV1cJseDOXI.Length - 1;
			}
			return AV1cJseDOXI[num4];
		}
		if (double_4 >= 0.0)
		{
			double num5 = Math.Max(0.0001, double_6 / 6.0);
			int num6 = (int)(double_4 / num5);
			if (num6 >= AV1cJseDOXI.Length)
			{
				num6 = AV1cJseDOXI.Length - 1;
			}
			return AV1cJseDOXI[num6];
		}
		double num7 = Math.Max(0.0001, Math.Abs(double_5) / 7.0);
		int num8 = (int)(Math.Abs(double_4) / num7);
		if (num8 >= L4WcJHbamkM.Length)
		{
			num8 = L4WcJHbamkM.Length - 1;
		}
		return L4WcJHbamkM[num8];
	}

	internal static Color CXKcPeMCCeT(Color color_4, Color color_5, double double_4)
	{
		if (double_4 > 0.0)
		{
			if (double_4 < 1.0)
			{
				byte r = (byte)Math.Round((double)(int)color_4.R + (double)(color_5.R - color_4.R) * double_4);
				byte g = (byte)Math.Round((double)(int)color_4.G + (double)(color_5.G - color_4.G) * double_4);
				byte b = (byte)Math.Round((double)(int)color_4.B + (double)(color_5.B - color_4.B) * double_4);
				return Color.FromArgb((byte)Math.Round((double)(int)color_4.A + (double)(color_5.A - color_4.A) * double_4), r, g, b);
			}
			return color_5;
		}
		return color_4;
	}

	private static Color oubcPlc174X(object object_1, double double_4)
	{
		if (double_4 > 0.0)
		{
			if (double_4 < (double)(((Array)object_1).Length - 1))
			{
				int num = (int)double_4;
				double double_5 = double_4 - (double)num;
				return CXKcPeMCCeT(((Color[])object_1)[num], ((Color[])object_1)[num + 1], double_5);
			}
			return ((Color[])object_1)[^1];
		}
		return ((Color[])object_1)[0];
	}

	internal static Color i73cPMrmUHA(double double_4, double double_5, double double_6)
	{
		if (double_5 >= -1E-06 || !(double_6 > 1E-06))
		{
			if (double_5 < -1E-06)
			{
				double num = Math.Max(0.0001, double_6 - double_5);
				double double_7 = Math.Max(0.0, Math.Min(1.0, (double_6 - double_4) / num)) * (double)(L4WcJHbamkM.Length - 1);
				return oubcPlc174X(L4WcJHbamkM, double_7);
			}
			double num2 = Math.Max(0.0001, double_6 - double_5);
			double double_8 = Math.Max(0.0, Math.Min(1.0, (double_4 - double_5) / num2)) * (double)(AV1cJseDOXI.Length - 1);
			return oubcPlc174X(AV1cJseDOXI, double_8);
		}
		if (!(double_4 >= 0.0))
		{
			double double_9 = Math.Max(0.0, Math.Min(1.0, Math.Abs(double_4) / Math.Abs(double_5))) * (double)(L4WcJHbamkM.Length - 1);
			return oubcPlc174X(L4WcJHbamkM, double_9);
		}
		double double_10 = Math.Max(0.0, Math.Min(1.0, double_4 / double_6)) * (double)(AV1cJseDOXI.Length - 1);
		return oubcPlc174X(AV1cJseDOXI, double_10);
	}

	internal static int G95cP974SWO(Color color_4, byte byte_0 = 245)
	{
		return (byte_0 << 24) | (color_4.R << 16) | (color_4.G << 8) | color_4.B;
	}

	internal static Color bYQcPxWPolW(double double_4, double double_5)
	{
		return DZhcPiHUBAj(double_4, 0.0 - Math.Abs(double_5), Math.Abs(double_5));
	}

	internal static Color eoEcPjDehYj(double double_4, double double_5, double double_6)
	{
		Color[] tGJcJUjlYy = TGJcJUjlYy4;
		if (double_5 >= -1E-06 || !(double_6 > 1E-06))
		{
			if (double_5 < -1E-06)
			{
				double num = Math.Max(0.0001, double_6 - double_5);
				double num2 = Math.Max(0.0, Math.Min(1.0, (double_6 - double_4) / num));
				double double_7 = 7.0 - num2 * 7.0;
				return oubcPlc174X(tGJcJUjlYy, double_7);
			}
			double num3 = Math.Max(0.0001, double_6 - double_5);
			double num4 = Math.Max(0.0, Math.Min(1.0, (double_4 - double_5) / num3));
			double double_8 = 7.0 + num4 * ((double)(tGJcJUjlYy.Length - 1) - 7.0);
			return oubcPlc174X(tGJcJUjlYy, double_8);
		}
		int num5 = 7;
		if (double_4 > 0.0)
		{
			double num6 = Math.Max(0.0, Math.Min(1.0, double_4 / double_6));
			double double_9 = (double)num5 + num6 * (double)(tGJcJUjlYy.Length - 1 - num5);
			return oubcPlc174X(tGJcJUjlYy, double_9);
		}
		double num7 = Math.Max(0.0, Math.Min(1.0, Math.Abs(double_4) / Math.Abs(double_5)));
		double double_10 = (double)num5 - num7 * (double)num5;
		return oubcPlc174X(tGJcJUjlYy, double_10);
	}

	private void ThkcPN3PaeV(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0, string string_1, bool bool_2)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ada: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b28: Unknown result type (might be due to invalid IL or missing references)
		if (yju4XAN5B8vaWQyoLta7_0.FemModel == null)
		{
			HtFemAnalysisRunner.AwFN5nfovyq(yju4XAN5B8vaWQyoLta7_0);
		}
		if (yju4XAN5B8vaWQyoLta7_0.FemModel == null)
		{
			return;
		}
		Dictionary<string, double> dictionary;
		try
		{
			dictionary = yju4XAN5B8vaWQyoLta7_0.FemModel.JbBNWj5qtRG(string_1);
		}
		catch
		{
			dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase) { [string_1 ?? ""] = 1.0 };
		}
		if (dictionary == null || dictionary.Count == 0)
		{
			dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase) { [string_1 ?? ""] = 1.0 };
		}
		if (ViewModel.IsShowAreaLoads)
		{
			SolidColorBrush brush = new SolidColorBrush(Color.FromArgb(45, 249, 115, 22));
			Pen pen = new Pen(new SolidColorBrush(Color.FromArgb(140, 249, 115, 22)), 1.2)
			{
				DashStyle = DashStyles.Dash
			};
			SolidColorBrush foreground = new SolidColorBrush(Color.FromRgb(254, 215, 170));
			Dictionary<int, FemPanel> dictionary2 = yju4XAN5B8vaWQyoLta7_0.FemModel.Panels.Where((FemPanel p) => p.Story == int_0).ToDictionary((FemPanel p) => p.Id);
			Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
			foreach (FemPanelLoad item in yju4XAN5B8vaWQyoLta7_0.FemModel.matNWcob2df)
			{
				if (string.IsNullOrEmpty(item.Case))
				{
					continue;
				}
				double num = 0.0;
				bool flag = false;
				foreach (KeyValuePair<string, double> item2 in dictionary)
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
				if (!dictionary2.TryGetValue(item.PanelId, out var value))
				{
					if (item.DvKNSk3UHtR.Count <= 0)
					{
						continue;
					}
					HtLevel htLevel = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == int_0);
					if (htLevel != null && Math.Abs(item.DvKNSk3UHtR[0].Z - htLevel.Elevation) > 0.5)
					{
						continue;
					}
				}
				List<HtVec> list = ((item.DvKNSk3UHtR.Count >= 3) ? item.DvKNSk3UHtR : value?.Uq3NS2pXvGq);
				if (list == null || list.Count < 3)
				{
					continue;
				}
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(MSIcZwI8Jmu(list[0].X, list[0].Y), isFilled: true, isClosed: true);
					for (int num2 = 1; num2 < list.Count; num2++)
					{
						streamGeometryContext.LineTo(MSIcZwI8Jmu(list[num2].X, list[num2].Y), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry).Freeze();
				drawingContext_0.DrawGeometry(brush, pen, streamGeometry);
				if (bool_2)
				{
					int panelId = item.PanelId;
					int num3 = (dictionary3.TryGetValue(panelId, out var value2) ? value2 : 0);
					dictionary3[panelId] = num3 + 1;
					double value3 = Math.Abs(item.Force.Z * num);
					double double_ = list.Average((HtVec pt) => pt.X);
					double double_2 = list.Average((HtVec pt) => pt.Y);
					Point val = MSIcZwI8Jmu(double_, double_2);
					FormattedText formattedText = new FormattedText($"{item.Case}: {value3:F2} kN/m²", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, foreground, 1.0);
					double num4 = (double)num3 * (formattedText.Height + 4.0);
					drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val.X - formattedText.Width / 2.0 - 4.0, val.Y - formattedText.Height / 2.0 - 2.0 - num4, formattedText.Width + 8.0, formattedText.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(200, 20, 15, 10)), pen: new Pen(new SolidColorBrush(Color.FromRgb(249, 115, 22)), 0.8), radiusX: 2.0, radiusY: 2.0);
					drawingContext_0.DrawText(formattedText, new Point(val.X - formattedText.Width / 2.0, val.Y - formattedText.Height / 2.0 - num4));
				}
			}
		}
		if (ViewModel.IsShowLineLoads)
		{
			Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(249, 115, 22)), 1.8);
			Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(200, 249, 115, 22)), 1.0);
			SolidColorBrush foreground2 = new SolidColorBrush(Color.FromRgb(254, 215, 170));
			SolidColorBrush brush2 = new SolidColorBrush(Color.FromArgb(220, 20, 15, 10));
			Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(249, 115, 22)), 0.8);
			HashSet<int> hashSet = (from b in yju4XAN5B8vaWQyoLta7_0.Beams
				where b.Story == int_0
				select b.Id).ToHashSet();
			HtLevel htLevel2 = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == int_0);
			foreach (FemFrameLoad load in yju4XAN5B8vaWQyoLta7_0.FemModel.Loads)
			{
				if (load.lNJNSK8uVjR || string.IsNullOrEmpty(load.Case))
				{
					continue;
				}
				double num5 = 0.0;
				bool flag2 = false;
				foreach (KeyValuePair<string, double> item3 in dictionary)
				{
					if (string.Equals(item3.Key, load.Case, StringComparison.OrdinalIgnoreCase))
					{
						num5 = item3.Value;
						flag2 = true;
						break;
					}
				}
				if (!flag2 || Math.Abs(num5) < 1E-06)
				{
					continue;
				}
				bool flag3 = false;
				if (load.PqZNSOVyZdB <= 0 || !hashSet.Contains(load.PqZNSOVyZdB))
				{
					if (htLevel2 == null || Math.Abs(load.JndNSqJn3ot.Z - htLevel2.Elevation) >= 0.5)
					{
						if (htLevel2 == null && int_0 == 1)
						{
							flag3 = true;
						}
					}
					else
					{
						flag3 = true;
					}
				}
				else
				{
					flag3 = true;
				}
				if (!flag3)
				{
					continue;
				}
				Point val2 = MSIcZwI8Jmu(load.JndNSqJn3ot.X, load.JndNSqJn3ot.Y);
				Point val3 = MSIcZwI8Jmu(load.End.X, load.End.Y);
				double num6 = val3.X - val2.X;
				double num7 = val3.Y - val2.Y;
				double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
				if (num8 < 5.0)
				{
					continue;
				}
				double num9 = load.Force.X * num5;
				double num10 = load.Force.Y * num5;
				double num11 = Math.Sqrt(num9 * num9 + num10 * num10);
				bool flag4 = num11 > 0.0001;
				double num12 = (0.0 - num7) / num8;
				double num13 = num6 / num8;
				double num14 = 12.0;
				double num16;
				double num17;
				double num18;
				double num19;
				Point point;
				Point point2;
				if (flag4)
				{
					double num15 = 0.0 - num10;
					num16 = num9 / num11;
					num17 = num15 / num11;
					num18 = 0.0 - num17;
					num19 = num16;
					point = new Point(val2.X - num16 * num14, val2.Y - num17 * num14);
					point2 = new Point(val3.X - num16 * num14, val3.Y - num17 * num14);
				}
				else
				{
					num16 = 0.0 - num12;
					num17 = 0.0 - num13;
					num18 = num6 / num8;
					num19 = num7 / num8;
					point = new Point(val2.X + num12 * num14, val2.Y + num13 * num14);
					point2 = new Point(val3.X + num12 * num14, val3.Y + num13 * num14);
				}
				drawingContext_0.DrawLine(pen2, point, point2);
				int num20 = Math.Max(2, (int)(num8 / 18.0));
				for (int num21 = 0; num21 <= num20; num21++)
				{
					double num22 = (double)num21 / (double)num20;
					Point val4 = new Point(val2.X + num22 * num6, val2.Y + num22 * num7);
					Point point3 = new Point(point.X + num22 * (point2.X - point.X), point.Y + num22 * (point2.Y - point.Y));
					drawingContext_0.DrawLine(pen3, point3, val4);
					double num23 = 3.5;
					double num24 = 2.0;
					Point point4 = new Point(val4.X - num16 * num23 + num18 * num24, val4.Y - num17 * num23 + num19 * num24);
					Point point5 = new Point(val4.X - num16 * num23 - num18 * num24, val4.Y - num17 * num23 - num19 * num24);
					drawingContext_0.DrawLine(pen3, val4, point4);
					drawingContext_0.DrawLine(pen3, val4, point5);
				}
				if (!bool_2)
				{
					continue;
				}
				double value4 = Math.Sqrt(load.Force.X * load.Force.X + load.Force.Y * load.Force.Y + load.Force.Z * load.Force.Z) * Math.Abs(num5);
				string textToFormat = $"{load.Case}: {value4:F1} kN/m";
				Point val5 = ((!flag4) ? new Point((point.X + point2.X) / 2.0 + num12 * 5.0, (point.Y + point2.Y) / 2.0 + num13 * 5.0) : new Point((point.X + point2.X) / 2.0 - num16 * 5.0, (point.Y + point2.Y) / 2.0 - num17 * 5.0));
				double num25 = Math.Atan2(num7, num6) * 180.0 / Math.PI;
				if (num25 <= 90.0)
				{
					if (!(num25 >= -90.0))
					{
						num25 += 180.0;
					}
				}
				else
				{
					num25 -= 180.0;
				}
				FormattedText formattedText2 = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, foreground2, 1.0);
				Rect rectangle = new Rect(val5.X - formattedText2.Width / 2.0 - 3.0, val5.Y - formattedText2.Height / 2.0 - 1.0, formattedText2.Width + 6.0, formattedText2.Height + 2.0);
				drawingContext_0.PushTransform(new RotateTransform(num25, val5.X, val5.Y));
				drawingContext_0.DrawRoundedRectangle(brush2, pen4, rectangle, 2.0, 2.0);
				drawingContext_0.DrawText(formattedText2, new Point(val5.X - formattedText2.Width / 2.0, val5.Y - formattedText2.Height / 2.0));
				drawingContext_0.Pop();
			}
		}
		zOHcPcAvssO(drawingContext_0, yju4XAN5B8vaWQyoLta7_0, int_0, string_1, dictionary, bool_2);
	}

	private void zOHcPcAvssO(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0, string string_1, Dictionary<string, double> dictionary_1, bool bool_2)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebf: Unknown result type (might be due to invalid IL or missing references)
		if (yju4XAN5B8vaWQyoLta7_0 == null || (ViewModel != null && ViewModel.WindAssignMode == 0))
		{
			return;
		}
		bool flag = !string.IsNullOrEmpty(string_1) && (string_1.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || string_1.IndexOf("GIO", StringComparison.OrdinalIgnoreCase) >= 0 || string_1.IndexOf("W_", StringComparison.OrdinalIgnoreCase) >= 0 || string_1.EndsWith("WX", StringComparison.OrdinalIgnoreCase) || string_1.EndsWith("WY", StringComparison.OrdinalIgnoreCase));
		bool flag2 = dictionary_1?.Any((KeyValuePair<string, double> kv) =>
		{
			if (Math.Abs(kv.Value) <= 0.0001)
			{
				return false;
			}
			return kv.Key.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || kv.Key.IndexOf("GIO", StringComparison.OrdinalIgnoreCase) >= 0 || kv.Key.IndexOf("W_", StringComparison.OrdinalIgnoreCase) >= 0 || kv.Key.EndsWith("WX", StringComparison.OrdinalIgnoreCase) || kv.Key.EndsWith("WY", StringComparison.OrdinalIgnoreCase);
		}) ?? false;
		HTAnalysisViewModel viewModel = ViewModel;
		if (!(((viewModel != null && viewModel.IsShowWindLoads) || (ViewModel?.IsShowPointLoads ?? false)) | flag | flag2))
		{
			return;
		}
		HtStoryMass htStoryMass = yju4XAN5B8vaWQyoLta7_0.StoryMasses.FirstOrDefault((HtStoryMass s) => s.StoryIndex == int_0);
		if (htStoryMass == null)
		{
			HtLevel VRJGufDWjBX = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == int_0);
			if (VRJGufDWjBX != null)
			{
				htStoryMass = yju4XAN5B8vaWQyoLta7_0.StoryMasses.FirstOrDefault((HtStoryMass s) => Math.Abs(s.Elevation - VRJGufDWjBX.Elevation) < 0.5);
			}
		}
		if (htStoryMass == null)
		{
			return;
		}
		double xcm = htStoryMass.Xcm;
		double ycm = htStoryMass.Ycm;
		Point val = MSIcZwI8Jmu(xcm, ycm);
		double num = 6.0;
		SolidColorBrush brush = new SolidColorBrush(Color.FromArgb(220, 239, 68, 68));
		Pen pen = new Pen(Brushes.White, 1.5);
		drawingContext_0.DrawEllipse(brush, pen, val, num, num);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(200, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 1.0);
		drawingContext_0.DrawLine(pen2, new Point(val.X - 10.0, val.Y), new Point(val.X + 10.0, val.Y));
		drawingContext_0.DrawLine(pen2, new Point(val.X, val.Y - 10.0), new Point(val.X, val.Y + 10.0));
		drawingContext_0.DrawEllipse(null, new Pen(new SolidColorBrush(Color.FromArgb(120, 239, 68, 68)), 1.0)
		{
			DashStyle = DashStyles.Dash
		}, val, 12.0, 12.0);
		FormattedText formattedText = new FormattedText($"CM Tầng {htStoryMass.StoryIndex} ({htStoryMass.Xcm:F2}m, {htStoryMass.Ycm:F2}m)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.5, new SolidColorBrush(Color.FromRgb(203, 213, 225)), 1.0);
		Point origin = new Point(val.X + 14.0, val.Y - formattedText.Height / 2.0);
		drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin.X - 3.0, origin.Y - 1.0, formattedText.Width + 6.0, formattedText.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromArgb(100, 148, 163, 184)), 0.6), radiusX: 2.0, radiusY: 2.0);
		drawingContext_0.DrawText(formattedText, origin);
		double num2 = 0.0;
		double num3 = 0.0;
		bool flag3 = false;
		bool flag4 = false;
		if (dictionary_1 != null && dictionary_1.Count > 0)
		{
			foreach (KeyValuePair<string, double> item in dictionary_1)
			{
				string key = item.Key;
				if (key.IndexOf("WindX", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("WX", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("GIOX", StringComparison.OrdinalIgnoreCase) >= 0 || (key.EndsWith("X", StringComparison.OrdinalIgnoreCase) && key.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num2 += item.Value;
					flag3 = true;
				}
				if (key.IndexOf("WindY", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("WY", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("GIOY", StringComparison.OrdinalIgnoreCase) >= 0 || (key.EndsWith("Y", StringComparison.OrdinalIgnoreCase) && key.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num3 += item.Value;
					flag4 = true;
				}
			}
		}
		if (!flag3 && !flag4 && string_1 != null)
		{
			if (string_1.IndexOf("WindX", StringComparison.OrdinalIgnoreCase) >= 0 || string_1.IndexOf("WX", StringComparison.OrdinalIgnoreCase) >= 0 || string_1.IndexOf("GIOX", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				num2 = 1.0;
				flag3 = true;
			}
			else if (string_1.IndexOf("WindY", StringComparison.OrdinalIgnoreCase) >= 0 || string_1.IndexOf("WY", StringComparison.OrdinalIgnoreCase) >= 0 || string_1.IndexOf("GIOY", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				num3 = 1.0;
				flag4 = true;
			}
			else if (flag)
			{
				num2 = 1.0;
				num3 = 1.0;
				flag3 = true;
				flag4 = true;
			}
		}
		if (!flag3 && !flag4)
		{
			HTAnalysisViewModel viewModel2 = ViewModel;
			if (viewModel2 != null && viewModel2.IsShowWindLoads)
			{
				num2 = 1.0;
				num3 = 1.0;
			}
		}
		double num4;
		if (htStoryMass.FkX <= 0.0)
		{
			num4 = ((htStoryMass.Fx <= 0.0) ? 0.0 : htStoryMass.Fx);
		}
		else
		{
			num4 = htStoryMass.FkX;
		}
		double num5;
		if (htStoryMass.FkY <= 0.0)
		{
			num5 = ((htStoryMass.Fy <= 0.0) ? 0.0 : htStoryMass.Fy);
		}
		else
		{
			num5 = htStoryMass.FkY;
		}
		double value = ((htStoryMass.FttX <= 0.0) ? Math.Round(num4 * 2.1, 2) : htStoryMass.FttX);
		double value2 = ((htStoryMass.FttY <= 0.0) ? Math.Round(num5 * 2.1, 2) : htStoryMass.FttY);
		double num6 = num4 * num2;
		double num7 = num5 * num3;
		if (!(Math.Abs(num6) <= 0.05) || (Math.Abs(num2) > 0.01 && num4 > 0.05))
		{
			double num8 = ((Math.Abs(num6) <= 0.05) ? num4 : num6);
			double num9 = Math.Min(130.0, Math.Max(50.0, Math.Abs(num8) * 2.0));
			double num10 = ((num8 < 0.0) ? (-1.0) : 1.0);
			Point val2 = val;
			Point point = new Point(val.X - num10 * num9, val.Y);
			SolidColorBrush brush2 = new SolidColorBrush(Color.FromRgb(0, 229, byte.MaxValue));
			Pen pen3 = new Pen(brush2, 2.8);
			drawingContext_0.DrawLine(pen3, point, val2);
			double num11 = 9.0;
			Point point2 = new Point(val2.X - num10 * num11, val2.Y - 5.0);
			Point point3 = new Point(val2.X - num10 * num11, val2.Y + 5.0);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(val2, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(brush2, null, streamGeometry);
			if (bool_2)
			{
				string textToFormat = ((!(Math.Abs(num2 - 1.0) >= 0.05)) ? $"WindX: Fk = {num4:F1} kN (Ftt = {value:F1} kN)" : $"{string_1}: Fx = {Math.Abs(num6):F1} kN (Fk = {num4:F1} kN)");
				FormattedText formattedText2 = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, Brushes.White, 1.0);
				Point origin2 = new Point(point.X - ((num10 <= 0.0) ? (-8.0) : (formattedText2.Width + 8.0)), point.Y - formattedText2.Height / 2.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin2.X - 4.0, origin2.Y - 2.0, formattedText2.Width + 8.0, formattedText2.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(235, 15, 23, 42)), pen: new Pen(brush2, 1.0), radiusX: 3.0, radiusY: 3.0);
				drawingContext_0.DrawText(formattedText2, origin2);
			}
		}
		if (!(Math.Abs(num7) <= 0.05) || (Math.Abs(num3) > 0.01 && num5 > 0.05))
		{
			double num12 = ((Math.Abs(num7) <= 0.05) ? num5 : num7);
			double num13 = Math.Min(130.0, Math.Max(50.0, Math.Abs(num12) * 2.0));
			double num14 = ((num12 < 0.0) ? (-1.0) : 1.0);
			Point val3 = val;
			Point point4 = new Point(val.X, val.Y + num14 * num13);
			SolidColorBrush brush3 = new SolidColorBrush(Color.FromRgb(245, 158, 11));
			Pen pen4 = new Pen(brush3, 2.8);
			drawingContext_0.DrawLine(pen4, point4, val3);
			double num15 = 9.0;
			Point point5 = new Point(val3.X - 5.0, val3.Y + num14 * num15);
			Point point6 = new Point(val3.X + 5.0, val3.Y + num14 * num15);
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(val3, isFilled: true, isClosed: true);
				streamGeometryContext2.LineTo(point5, isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(point6, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry2).Freeze();
			drawingContext_0.DrawGeometry(brush3, null, streamGeometry2);
			if (bool_2)
			{
				string textToFormat2 = ((!(Math.Abs(num3 - 1.0) >= 0.05)) ? $"WindY: Fk = {num5:F1} kN (Ftt = {value2:F1} kN)" : $"{string_1}: Fy = {Math.Abs(num7):F1} kN (Fk = {num5:F1} kN)");
				FormattedText formattedText3 = new FormattedText(textToFormat2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, Brushes.White, 1.0);
				Point origin3 = new Point(point4.X - formattedText3.Width / 2.0, point4.Y + ((num14 <= 0.0) ? (0.0 - formattedText3.Height - 8.0) : 8.0));
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin3.X - 4.0, origin3.Y - 2.0, formattedText3.Width + 8.0, formattedText3.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(235, 15, 23, 42)), pen: new Pen(brush3, 1.0), radiusX: 3.0, radiusY: 3.0);
				drawingContext_0.DrawText(formattedText3, origin3);
			}
		}
	}

	private void Hv4cPT3ntZN(DrawingContext drawingContext_0, List<HtBeam> list_1, HtGridLine htGridLine_0, double double_4, double double_5, double double_6, double double_7, string string_1, bool bool_2)
	{
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Unknown result type (might be due to invalid IL or missing references)
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Engine?.FemModel == null || !ViewModel.IsShowLineLoads)
		{
			return;
		}
		Dictionary<string, double> dictionary;
		try
		{
			dictionary = ViewModel.Engine.FemModel.JbBNWj5qtRG(string_1);
		}
		catch
		{
			dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase) { [string_1 ?? ""] = 1.0 };
		}
		if (dictionary == null || dictionary.Count == 0)
		{
			dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase) { [string_1 ?? ""] = 1.0 };
		}
		HashSet<int> hashSet = list_1.Select((HtBeam b) => b.Id).ToHashSet();
		Dictionary<int, HtBeam> dictionary2 = list_1.ToDictionary((HtBeam b) => b.Id);
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(249, 115, 22)), 1.8);
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromArgb(200, 249, 115, 22)), 1.0);
		SolidColorBrush foreground = new SolidColorBrush(Color.FromRgb(254, 215, 170));
		SolidColorBrush brush = new SolidColorBrush(Color.FromArgb(220, 20, 15, 10));
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(249, 115, 22)), 0.8);
		foreach (FemFrameLoad load in ViewModel.Engine.FemModel.Loads)
		{
			if (load.lNJNSK8uVjR || !hashSet.Contains(load.PqZNSOVyZdB) || !dictionary2.TryGetValue(load.PqZNSOVyZdB, out var value) || value.N1 == null || value.N2 == null)
			{
				continue;
			}
			double num = 0.0;
			bool flag = false;
			foreach (KeyValuePair<string, double> item in dictionary)
			{
				if (string.Equals(item.Key, load.Case, StringComparison.OrdinalIgnoreCase))
				{
					num = item.Value;
					flag = true;
					break;
				}
			}
			if (!flag || Math.Abs(num) < 1E-06)
			{
				continue;
			}
			double num2 = Math.Abs(load.Force.Z * num);
			if (num2 >= 0.01)
			{
				double double_8 = (value.N1.X - htGridLine_0.X1) * double_4 + (value.N1.Y - htGridLine_0.Y1) * double_5;
				double double_9 = (value.N2.X - htGridLine_0.X1) * double_4 + (value.N2.Y - htGridLine_0.Y1) * double_5;
				double z = value.N1.Z;
				Point startPoint = Yr6cRwtBqvI(double_8, z);
				Point point = Yr6cRwtBqvI(double_9, z);
				double num3 = Math.Min(35.0, Math.Max(14.0, num2 * 2.2));
				Point val = new Point(startPoint.X, startPoint.Y - num3);
				Point val2 = new Point(point.X, point.Y - num3);
				SolidColorBrush brush2 = new SolidColorBrush(Color.FromArgb(40, 249, 115, 22));
				StreamGeometry streamGeometry = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
				{
					streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
					streamGeometryContext.LineTo(val, isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(val2, isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry).Freeze();
				drawingContext_0.DrawGeometry(brush2, null, streamGeometry);
				drawingContext_0.DrawLine(pen, val, val2);
				double num4 = Math.Abs(point.X - startPoint.X);
				int num5 = Math.Max(2, (int)(num4 / 20.0));
				for (int num6 = 0; num6 <= num5; num6++)
				{
					double num7 = (double)num6 / (double)num5;
					double num8 = startPoint.X + num7 * (point.X - startPoint.X);
					double y = startPoint.Y;
					double num9 = startPoint.Y - num3;
					drawingContext_0.DrawLine(pen2, new Point(num8, num9), new Point(num8, y));
					drawingContext_0.DrawLine(pen2, new Point(num8, y), new Point(num8 - 2.5, y - 4.0));
					drawingContext_0.DrawLine(pen2, new Point(num8, y), new Point(num8 + 2.5, y - 4.0));
				}
				if (bool_2)
				{
					FormattedText formattedText = new FormattedText($"{load.Case}: {num2:F1} kN/m", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, foreground, 1.0);
					Point val3 = new Point((val.X + val2.X) / 2.0, val.Y - 8.0);
					Rect rectangle = new Rect(val3.X - formattedText.Width / 2.0 - 3.0, val3.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 6.0, formattedText.Height + 2.0);
					drawingContext_0.DrawRoundedRectangle(brush, pen3, rectangle, 2.0, 2.0);
					drawingContext_0.DrawText(formattedText, new Point(val3.X - formattedText.Width / 2.0, val3.Y - formattedText.Height / 2.0));
				}
			}
		}
		Point Yr6cRwtBqvI(double num11, double num13)
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			double num10 = ActualWidth / 2.0 + (num11 - double_6) * QuVcRyaqDjK + XuZcRSju3Dc;
			double num12 = ActualHeight / 2.0 - (num13 - double_7) * QuVcRyaqDjK + BSVcRW6rTB9;
			return new Point(num10, num12);
		}
	}

	private void oJucP3qmlno(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0)
	{
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0715: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0944: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null || !ViewModel.IsShowBeamRebar || (!ViewModel.ShowTopRebar && !ViewModel.ShowBotRebar && !ViewModel.ShowStirrup))
		{
			return;
		}
		List<HtBeam> list = yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam htBeam) => htBeam.Story == int_0 && !htBeam.IsNullSection && htBeam.N1 != null && htBeam.N2 != null).ToList();
		if (list.Count == 0)
		{
			return;
		}
		double num = (double.TryParse(ViewModel.TextOffsetTop, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) ? result : 14.0);
		double num2 = (double.TryParse(ViewModel.TextOffsetBot, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2) ? result2 : 14.0);
		double num3 = (double.TryParse(ViewModel.PlanFontSize, NumberStyles.Any, CultureInfo.InvariantCulture, out var result3) ? Math.Max(7.0, result3) : 8.5);
		bool showTopRebar = ViewModel.ShowTopRebar;
		bool showBotRebar = ViewModel.ShowBotRebar;
		bool showStirrup = ViewModel.ShowStirrup;
		bool showRebarArea = ViewModel.ShowRebarArea;
		bool isCanvasLightMode = ViewModel.IsCanvasLightMode;
		if (isCanvasLightMode)
		{
			num3 = Math.Max(num3, 11.5);
			num = Math.Max(num, 16.0);
			num2 = Math.Max(num2, 16.0);
		}
		Brush brush = ((!isCanvasLightMode) ? new SolidColorBrush(Color.FromArgb(210, 10, 15, 24)) : Brushes.White);
		if (!((Freezable)brush).IsFrozen && ((Freezable)brush).CanFreeze)
		{
			((Freezable)brush).Freeze();
		}
		bool flag = ViewModel.iyyNYL8vejQ(int_0) & (ViewModel.FoundationEngine != null && (ViewModel.FoundationEngine.StripFootings.Count > 0 || ViewModel.FoundationEngine.TieBeams.Count > 0));
		foreach (HtBeam b in list)
		{
			if (b.N1 == null || b.N2 == null || (flag && (b.BeamType == "DẦM MÓNG" || b.BeamType == "MÓNG BĂNG" || ViewModel.FoundationEngine.StripFootings.Any((HtStripFootingModel sf) => Math.Min(Math.Sqrt(Math.Pow(b.N1.X - sf.X1, 2.0) + Math.Pow(b.N1.Y - sf.Y1, 2.0)) + Math.Sqrt(Math.Pow(b.N2.X - sf.X2, 2.0) + Math.Pow(b.N2.Y - sf.Y2, 2.0)), Math.Sqrt(Math.Pow(b.N1.X - sf.X2, 2.0) + Math.Pow(b.N1.Y - sf.Y2, 2.0)) + Math.Sqrt(Math.Pow(b.N2.X - sf.X1, 2.0) + Math.Pow(b.N2.Y - sf.Y1, 2.0))) < 0.35) || ViewModel.FoundationEngine.TieBeams.Any((HtTieBeamModel tb) => Math.Min(Math.Sqrt(Math.Pow(b.N1.X - tb.X1, 2.0) + Math.Pow(b.N1.Y - tb.Y1, 2.0)) + Math.Sqrt(Math.Pow(b.N2.X - tb.X2, 2.0) + Math.Pow(b.N2.Y - tb.Y2, 2.0)), Math.Sqrt(Math.Pow(b.N1.X - tb.X2, 2.0) + Math.Pow(b.N1.Y - tb.Y2, 2.0)) + Math.Sqrt(Math.Pow(b.N2.X - tb.X1, 2.0) + Math.Pow(b.N2.Y - tb.Y1, 2.0))) < 0.35))))
			{
				continue;
			}
			Point val = MSIcZwI8Jmu(b.N1.X, b.N1.Y);
			Point val2 = MSIcZwI8Jmu(b.N2.X, b.N2.Y);
			double num4 = val2.X - val.X;
			double num5 = val2.Y - val.Y;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (num6 < 12.0)
			{
				continue;
			}
			double num7 = num4 / num6;
			double num8 = num5 / num6;
			double value = Math.Atan2(num5, num4) * 180.0 / Math.PI;
			bool num9 = !(Math.Abs(value) <= 45.0) && Math.Abs(value) < 135.0;
			double num10 = 0.0;
			double num11;
			double num12;
			if (num9)
			{
				num10 = -90.0;
				num11 = -1.0;
				num12 = 0.0;
			}
			else
			{
				num10 = 0.0;
				num11 = 0.0;
				num12 = -1.0;
			}
			Point val3 = new Point(val.X + num7 * num6 / 6.0, val.Y + num8 * num6 / 6.0);
			Point val4 = new Point(val.X + num7 * num6 * 0.5, val.Y + num8 * num6 * 0.5);
			Point val5 = new Point(val.X + num7 * num6 * 5.0 / 6.0, val.Y + num8 * num6 * 5.0 / 6.0);
			double num13 = num3 + 3.0;
			double num14 = num;
			if (showTopRebar && !string.IsNullOrEmpty(b.RebarTopLeft))
			{
				string rebarTopLeft = b.RebarTopLeft;
				Brush brush_ = W3qcPZslvgC(b.RebarTopLeft);
				Point point_ = new Point(val3.X + num11 * num14, val3.Y + num12 * num14);
				zmucPRT9lDN(drawingContext_0, rebarTopLeft, point_, num10, brush_, num3, brush);
				num14 += num13;
				if (showRebarArea && b.AsReqLeft > 0.01)
				{
					string string_ = $"As: {b.AsReqLeft:F1} cm²";
					Brush brush_2 = new SolidColorBrush(Color.FromRgb(227, 179, 65));
					Point point_2 = new Point(val3.X + num11 * num14, val3.Y + num12 * num14);
					zmucPRT9lDN(drawingContext_0, string_, point_2, num10, brush_2, num3 * 0.88, brush);
					num14 += num13 * 0.9;
				}
			}
			if (showStirrup)
			{
				string text = (string.IsNullOrEmpty(b.RebarStirrupLeft) ? b.RebarStirrup : b.RebarStirrupLeft);
				if (!string.IsNullOrEmpty(text))
				{
					Brush brush_3 = gjycPP9o804(text);
					Point point_3 = new Point(val3.X + num11 * num14, val3.Y + num12 * num14);
					zmucPRT9lDN(drawingContext_0, text, point_3, num10, brush_3, num3, brush);
				}
			}
			if (showBotRebar)
			{
				string text2 = ((!string.IsNullOrEmpty(b.RebarBottomLeft)) ? b.RebarBottomLeft : b.RebarBottomMid);
				if (!string.IsNullOrEmpty(text2))
				{
					Brush brush_4 = W3qcPZslvgC(text2);
					Point point_4 = new Point(val3.X - num11 * num2, val3.Y - num12 * num2);
					zmucPRT9lDN(drawingContext_0, text2, point_4, num10, brush_4, num3, brush);
				}
			}
			double num15 = num;
			if (showTopRebar && !string.IsNullOrEmpty(b.RebarTopMid))
			{
				string rebarTopMid = b.RebarTopMid;
				Brush brush_5 = W3qcPZslvgC(b.RebarTopMid);
				Point point_5 = new Point(val4.X + num11 * num15, val4.Y + num12 * num15);
				zmucPRT9lDN(drawingContext_0, rebarTopMid, point_5, num10, brush_5, num3, brush);
				num15 += num13;
			}
			if (showStirrup)
			{
				string text3 = (string.IsNullOrEmpty(b.RebarStirrupMid) ? b.RebarStirrup : b.RebarStirrupMid);
				if (!string.IsNullOrEmpty(text3))
				{
					Brush brush_6 = gjycPP9o804(text3);
					Point point_6 = new Point(val4.X + num11 * num15, val4.Y + num12 * num15);
					zmucPRT9lDN(drawingContext_0, text3, point_6, num10, brush_6, num3, brush);
				}
			}
			if (showBotRebar && !string.IsNullOrEmpty(b.RebarBottomMid))
			{
				string rebarBottomMid = b.RebarBottomMid;
				Brush brush_7 = W3qcPZslvgC(b.RebarBottomMid);
				double num16 = num2;
				Point point_7 = new Point(val4.X - num11 * num16, val4.Y - num12 * num16);
				zmucPRT9lDN(drawingContext_0, rebarBottomMid, point_7, num10, brush_7, num3, brush);
				if (showRebarArea && b.AsReqMid > 0.01)
				{
					num16 += num13 * 0.9;
					string string_2 = $"As: {b.AsReqMid:F1} cm²";
					Brush brush_8 = new SolidColorBrush(Color.FromRgb(227, 179, 65));
					Point point_8 = new Point(val4.X - num11 * num16, val4.Y - num12 * num16);
					zmucPRT9lDN(drawingContext_0, string_2, point_8, num10, brush_8, num3 * 0.88, brush);
				}
			}
			double num17 = num;
			if (showTopRebar && !string.IsNullOrEmpty(b.RebarTopRight))
			{
				string rebarTopRight = b.RebarTopRight;
				Brush brush_9 = W3qcPZslvgC(b.RebarTopRight);
				Point point_9 = new Point(val5.X + num11 * num17, val5.Y + num12 * num17);
				zmucPRT9lDN(drawingContext_0, rebarTopRight, point_9, num10, brush_9, num3, brush);
				num17 += num13;
				if (showRebarArea && b.AsReqRight > 0.01)
				{
					string string_3 = $"As: {b.AsReqRight:F1} cm²";
					Brush brush_10 = new SolidColorBrush(Color.FromRgb(227, 179, 65));
					Point point_10 = new Point(val5.X + num11 * num17, val5.Y + num12 * num17);
					zmucPRT9lDN(drawingContext_0, string_3, point_10, num10, brush_10, num3 * 0.88, brush);
					num17 += num13 * 0.9;
				}
			}
			if (showStirrup)
			{
				string text4 = ((!string.IsNullOrEmpty(b.RebarStirrupRight)) ? b.RebarStirrupRight : b.RebarStirrup);
				if (!string.IsNullOrEmpty(text4))
				{
					Brush brush_11 = gjycPP9o804(text4);
					Point point_11 = new Point(val5.X + num11 * num17, val5.Y + num12 * num17);
					zmucPRT9lDN(drawingContext_0, text4, point_11, num10, brush_11, num3, brush);
				}
			}
			if (showBotRebar)
			{
				string text5 = (string.IsNullOrEmpty(b.RebarBottomRight) ? b.RebarBottomMid : b.RebarBottomRight);
				if (!string.IsNullOrEmpty(text5))
				{
					Brush brush_12 = W3qcPZslvgC(text5);
					Point point_12 = new Point(val5.X - num11 * num2, val5.Y - num12 * num2);
					zmucPRT9lDN(drawingContext_0, text5, point_12, num10, brush_12, num3, brush);
				}
			}
		}
	}

	private static Brush W3qcPZslvgC(object object_1)
	{
		Match match = Regex.Match((string)(object_1 ?? ""), "d(\\d+)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			return new SolidColorBrush(Color.FromRgb(0, 229, byte.MaxValue));
		}
		if (result <= 12)
		{
			return new SolidColorBrush(Color.FromRgb(100, 180, byte.MaxValue));
		}
		if (result > 14)
		{
			if (result <= 16)
			{
				return new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, 130));
			}
			if (result > 18)
			{
				if (result > 20)
				{
					if (result > 22)
					{
						if (result <= 25)
						{
							return new SolidColorBrush(Color.FromRgb(byte.MaxValue, 60, 20));
						}
						if (result <= 28)
						{
							return new SolidColorBrush(Color.FromRgb(240, 40, 40));
						}
						return new SolidColorBrush(Color.FromRgb(200, 20, 20));
					}
					return new SolidColorBrush(Color.FromRgb(byte.MaxValue, 95, 10));
				}
				return new SolidColorBrush(Color.FromRgb(byte.MaxValue, 145, 30));
			}
			return new SolidColorBrush(Color.FromRgb(byte.MaxValue, 195, 60));
		}
		return new SolidColorBrush(Color.FromRgb(0, 220, 220));
	}

	private static Brush gjycPP9o804(string string_1)
	{
		Match match = Regex.Match(string_1 ?? "", "a(\\d+)");
		if (!match.Success || !int.TryParse(match.Groups[1].Value, out var result))
		{
			return new SolidColorBrush(Color.FromRgb(56, 189, 248));
		}
		if (result <= 60)
		{
			return new SolidColorBrush(Color.FromRgb(240, 40, 40));
		}
		if (result > 80)
		{
			if (result <= 100)
			{
				return new SolidColorBrush(Color.FromRgb(byte.MaxValue, 145, 30));
			}
			if (result > 130)
			{
				if (result <= 160)
				{
					return new SolidColorBrush(Color.FromRgb(byte.MaxValue, byte.MaxValue, 130));
				}
				if (result > 200)
				{
					return new SolidColorBrush(Color.FromRgb(100, 180, byte.MaxValue));
				}
				return new SolidColorBrush(Color.FromRgb(0, 220, 220));
			}
			return new SolidColorBrush(Color.FromRgb(byte.MaxValue, 195, 60));
		}
		return new SolidColorBrush(Color.FromRgb(byte.MaxValue, 95, 10));
	}

	private void zmucPRT9lDN(DrawingContext drawingContext_0, string string_1, Point point_2, double double_4, Brush brush_0, double double_5, Brush brush_1)
	{
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		bool num = ViewModel?.IsCanvasLightMode ?? false;
		Brush foreground = brush_0;
		Pen pen = ((!num) ? null : new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 0.6));
		if (num && brush_0 is SolidColorBrush solidColorBrush && 0.299 * (double)(int)solidColorBrush.Color.R + 0.587 * (double)(int)solidColorBrush.Color.G + 0.114 * (double)(int)solidColorBrush.Color.B > 170.0)
		{
			byte r = (byte)Math.Max(0.0, (double)(int)solidColorBrush.Color.R * 0.65);
			byte g = (byte)Math.Max(0.0, (double)(int)solidColorBrush.Color.G * 0.65);
			byte b = (byte)Math.Max(0.0, (double)(int)solidColorBrush.Color.B * 0.65);
			foreground = new SolidColorBrush(Color.FromRgb(r, g, b));
		}
		FormattedText formattedText = new FormattedText(string_1, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, double_5, foreground, 1.0);
		drawingContext_0.PushTransform(new RotateTransform(double_4, point_2.X, point_2.Y));
		Rect rectangle = new Rect(point_2.X - formattedText.Width / 2.0 - 2.0, point_2.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 4.0, formattedText.Height + 2.0);
		drawingContext_0.DrawRoundedRectangle(brush_1, pen, rectangle, 2.0, 2.0);
		drawingContext_0.DrawText(formattedText, new Point(point_2.X - formattedText.Width / 2.0, point_2.Y - formattedText.Height / 2.0));
		drawingContext_0.Pop();
	}

	private void ca9cPJCK8IN(DrawingContext drawingContext_0, string string_1, Point point_2, double double_4, Brush brush_0, Brush brush_1)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ViewModel?.IsCanvasLightMode ?? false;
		Brush foreground = brush_0;
		Pen pen = ((!flag) ? null : new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 0.6));
		if (flag && brush_0 is SolidColorBrush solidColorBrush && 0.299 * (double)(int)solidColorBrush.Color.R + 0.587 * (double)(int)solidColorBrush.Color.G + 0.114 * (double)(int)solidColorBrush.Color.B > 170.0)
		{
			foreground = new SolidColorBrush(Color.FromRgb(15, 23, 42));
		}
		FormattedText formattedText = new FormattedText(string_1, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, (!flag) ? 8.5 : 10.5, foreground, 1.0);
		bool flag2 = Math.Abs(double_4) > 0.001;
		if (flag2)
		{
			drawingContext_0.PushTransform(new RotateTransform(double_4, point_2.X, point_2.Y));
		}
		Rect rectangle = new Rect(point_2.X - formattedText.Width / 2.0 - 2.0, point_2.Y - formattedText.Height / 2.0 - 1.0, formattedText.Width + 4.0, formattedText.Height + 2.0);
		drawingContext_0.DrawRoundedRectangle(brush_1, pen, rectangle, 2.0, 2.0);
		drawingContext_0.DrawText(formattedText, new Point(point_2.X - formattedText.Width / 2.0, point_2.Y - formattedText.Height / 2.0));
		if (flag2)
		{
			drawingContext_0.Pop();
		}
	}

	private void MorcPDxH8Tt(DrawingContext drawingContext_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0)
	{
		//IL_066b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0856: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null || !ViewModel.IsShowDesignStrips)
		{
			return;
		}
		List<SlabDesignStrip> list = yju4XAN5B8vaWQyoLta7_0.DesignStrips.Where((SlabDesignStrip s) => s.Story == int_0).ToList();
		if (list.Count == 0)
		{
			return;
		}
		bool isCanvasLightMode = ViewModel.IsCanvasLightMode;
		Brush brush = ((!isCanvasLightMode) ? new SolidColorBrush(Color.FromArgb(40, 244, 63, 94)) : new SolidColorBrush(Color.FromArgb(60, 244, 63, 94)));
		((Freezable)brush).Freeze();
		Pen pen = (isCanvasLightMode ? new Pen(new SolidColorBrush(Color.FromArgb(200, 225, 29, 72)), 1.2) : new Pen(new SolidColorBrush(Color.FromArgb(130, 244, 63, 94)), 1.0));
		((Freezable)pen).Freeze();
		Brush brush2 = (isCanvasLightMode ? new SolidColorBrush(Color.FromArgb(60, 2, 132, 199)) : new SolidColorBrush(Color.FromArgb(40, 56, 189, 248)));
		((Freezable)brush2).Freeze();
		Pen pen2 = (isCanvasLightMode ? new Pen(new SolidColorBrush(Color.FromArgb(200, 2, 132, 199)), 1.2) : new Pen(new SolidColorBrush(Color.FromArgb(130, 56, 189, 248)), 1.0));
		((Freezable)pen2).Freeze();
		Pen pen3 = (isCanvasLightMode ? new Pen(new SolidColorBrush(Color.FromArgb(220, 8, 145, 178)), 1.4)
		{
			DashStyle = DashStyles.Dash
		} : new Pen(new SolidColorBrush(Color.FromArgb(200, 34, 211, 238)), 1.2)
		{
			DashStyle = DashStyles.Dash
		});
		((Freezable)pen3).Freeze();
		Brush brush3 = ((!isCanvasLightMode) ? new SolidColorBrush(Color.FromRgb(226, 232, 240)) : new SolidColorBrush(Color.FromRgb(15, 23, 42)));
		((Freezable)brush3).Freeze();
		Brush brush4 = ((!isCanvasLightMode) ? new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)) : Brushes.White);
		if (((Freezable)brush4).IsFrozen)
		{
			if (isCanvasLightMode)
			{
				goto IL_0185;
			}
		}
		else if (((Freezable)brush4).CanFreeze)
		{
			((Freezable)brush4).Freeze();
			if (isCanvasLightMode)
			{
				goto IL_0185;
			}
		}
		else if (isCanvasLightMode)
		{
			goto IL_0185;
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(56, 189, 248));
		goto IL_019a;
		IL_0185:
		solidColorBrush = new SolidColorBrush(Color.FromRgb(2, 132, 199));
		goto IL_019a;
		IL_019a:
		Brush brush5 = solidColorBrush;
		((Freezable)brush5).Freeze();
		Brush brush6 = ((!isCanvasLightMode) ? new SolidColorBrush(Color.FromRgb(250, 204, 21)) : new SolidColorBrush(Color.FromRgb(180, 83, 9)));
		((Freezable)brush6).Freeze();
		Brush brush7 = new SolidColorBrush(Color.FromRgb(52, 211, 153));
		((Freezable)brush7).Freeze();
		Brush brush8 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		((Freezable)brush8).Freeze();
		foreach (SlabDesignStrip item in list)
		{
			bool flag;
			if (((flag = item.Layer == "A") && !ViewModel.ShowStripPX) || (!flag && !ViewModel.ShowStripPY))
			{
				continue;
			}
			Brush brush9 = (flag ? brush : brush2);
			Pen pen4 = (flag ? pen : pen2);
			Point startPoint;
			Point point;
			Point point2;
			Point point3;
			if (!flag)
			{
				startPoint = MSIcZwI8Jmu(item.StartX - item.WidthLeft, item.StartY);
				point = MSIcZwI8Jmu(item.EndX - item.WidthLeft, item.EndY);
				point2 = MSIcZwI8Jmu(item.EndX + item.WidthRight, item.EndY);
				point3 = MSIcZwI8Jmu(item.StartX + item.WidthRight, item.StartY);
			}
			else
			{
				startPoint = MSIcZwI8Jmu(item.StartX, item.StartY - item.WidthRight);
				point = MSIcZwI8Jmu(item.EndX, item.EndY - item.WidthRight);
				point2 = MSIcZwI8Jmu(item.EndX, item.EndY + item.WidthLeft);
				point3 = MSIcZwI8Jmu(item.StartX, item.StartY + item.WidthLeft);
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(brush9, pen4, streamGeometry);
			Point point4 = MSIcZwI8Jmu(item.StartX, item.StartY);
			Point point5 = MSIcZwI8Jmu(item.EndX, item.EndY);
			drawingContext_0.DrawLine(pen3, point4, point5);
			double num = point5.X - point4.X;
			double num2 = point5.Y - point4.Y;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (num3 < 5.0)
			{
				continue;
			}
			double num4 = item.EndX - item.StartX;
			double num5 = item.EndY - item.StartY;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			double num7 = (0.0 - num2) / num3;
			double num8 = num / num3;
			if (flag)
			{
				if (!(num8 >= 0.0))
				{
					num7 = 0.0 - num7;
					num8 = 0.0 - num8;
				}
			}
			else if (num7 < 0.0)
			{
				num7 = 0.0 - num7;
				num8 = 0.0 - num8;
			}
			Point point_ = new Point((point4.X + point5.X) / 2.0, (point4.Y + point5.Y) / 2.0);
			double double_ = (flag ? 0.0 : (-90.0));
			double num9 = item.TotalWidth * 0.5 * QuVcRyaqDjK;
			if (ViewModel.ShowStripName)
			{
				string text = $"{item.Name} ({item.TotalWidth:F1}m)";
				if (item.Spans != null && item.Spans.Count > 1)
				{
					text += $" [{item.Spans.Count} nhịp]";
				}
				ca9cPJCK8IN(drawingContext_0, text, point_, double_, brush3, brush4);
			}
			bool flag2 = !ViewModel.IsShowStripForces;
			if (ViewModel.ShowStripTopRebar & flag2)
			{
				if (item.Spans == null || item.Spans.Count <= 1 || !ViewModel.ShowStripAllStations)
				{
					if (ViewModel.ShowStripAllStations)
					{
						if (!string.IsNullOrEmpty(item.RebarTopStart) && !(item.MnegStart > -0.8))
						{
							string text2 = item.RebarTopStart;
							if (ViewModel.ShowStripAddRebar && !string.IsNullOrEmpty(item.RebarAddTop))
							{
								text2 = text2 + " +" + item.RebarAddTop;
							}
							if (ViewModel.ShowStripFs && item.FsTopStart > 0.0)
							{
								text2 += $" (Fs={item.FsTopStart:F2})";
							}
							Point point_2 = new Point(point4.X + 0.22 * num + num7 * (num9 + 12.0), point4.Y + 0.22 * num2 + num8 * (num9 + 12.0));
							Brush brush_ = ((item.FsTopStart <= 0.0 || item.FsTopStart >= 1.0) ? brush5 : brush8);
							ca9cPJCK8IN(drawingContext_0, "T1: " + text2, point_2, double_, brush_, brush4);
						}
						if (!string.IsNullOrEmpty(item.RebarTopEnd) && item.MnegEnd <= -0.8)
						{
							string text3 = item.RebarTopEnd;
							if (ViewModel.ShowStripAddRebar && !string.IsNullOrEmpty(item.RebarAddTop))
							{
								text3 = text3 + " +" + item.RebarAddTop;
							}
							if (ViewModel.ShowStripFs && !(item.FsTopEnd <= 0.0))
							{
								text3 += $" (Fs={item.FsTopEnd:F2})";
							}
							Point point_3 = new Point(point4.X + 0.78 * num + num7 * (num9 + 12.0), point4.Y + 0.78 * num2 + num8 * (num9 + 12.0));
							Brush brush_2 = ((!(item.FsTopEnd <= 0.0) && !(item.FsTopEnd >= 1.0)) ? brush8 : brush5);
							ca9cPJCK8IN(drawingContext_0, "T2: " + text3, point_3, double_, brush_2, brush4);
						}
					}
					else
					{
						string text4;
						if (!string.IsNullOrEmpty(item.RebarTopStart) && !(item.MnegStart > -0.8))
						{
							text4 = item.RebarTopStart;
						}
						else
						{
							text4 = ((string.IsNullOrEmpty(item.RebarTopEnd) || item.MnegEnd > -0.8) ? "" : item.RebarTopEnd);
						}
						if (!string.IsNullOrEmpty(text4))
						{
							if (ViewModel.ShowStripAddRebar && !string.IsNullOrEmpty(item.RebarAddTop))
							{
								text4 = text4 + " +" + item.RebarAddTop;
							}
							double num10 = Math.Min((item.FsTopStart <= 0.0) ? 99.0 : item.FsTopStart, (item.FsTopEnd <= 0.0) ? 99.0 : item.FsTopEnd);
							if (ViewModel.ShowStripFs && num10 < 90.0)
							{
								text4 += $" (Fs={num10:F2})";
							}
							Point point_4 = new Point(point_.X + num7 * (num9 + 12.0), point_.Y + num8 * (num9 + 12.0));
							Brush brush_3 = ((num10 >= 1.0) ? brush5 : brush8);
							ca9cPJCK8IN(drawingContext_0, "T: " + text4, point_4, double_, brush_3, brush4);
						}
					}
				}
				else
				{
					List<StripStationResult> list2 = item.Extrema?.Where((StripStationResult e) => e.IsSupport && !(e.M > -0.8) && !string.IsNullOrEmpty(e.RebarDesign)).ToList();
					if (list2 != null && list2.Count > 0)
					{
						foreach (StripStationResult item2 in list2)
						{
							double num11 = ((num6 <= 0.01) ? 0.0 : Math.Max(0.0, Math.Min(1.0, item2.S / num6)));
							string text5 = item2.RebarDesign;
							if (ViewModel.ShowStripFs && item2.Fs > 0.0)
							{
								text5 += $" (Fs={item2.Fs:F2})";
							}
							Point point_5 = new Point(point4.X + num11 * num + num7 * (num9 + 12.0), point4.Y + num11 * num2 + num8 * (num9 + 12.0));
							Brush brush_4 = ((item2.Fs > 0.0 && !(item2.Fs >= 1.0)) ? brush8 : brush5);
							ca9cPJCK8IN(drawingContext_0, "T(" + item2.Label + "): " + text5, point_5, double_, brush_4, brush4);
						}
					}
				}
			}
			if (ViewModel.ShowStripBotRebar & flag2)
			{
				if (item.Spans != null && item.Spans.Count > 1 && ViewModel.ShowStripAllStations)
				{
					foreach (StripSpanResult span in item.Spans)
					{
						if (!(span.MposMid < 0.8) && !string.IsNullOrEmpty(span.RebarBotMid))
						{
							double num12 = ((num6 <= 0.01) ? 0.5 : Math.Max(0.0, Math.Min(1.0, span.SPosMid / num6)));
							string text6 = span.RebarBotMid;
							if (ViewModel.ShowStripFs && !(span.FsBotMid <= 0.0))
							{
								text6 += $" (Fs={span.FsBotMid:F2})";
							}
							Point point_6 = new Point(point4.X + num12 * num - num7 * (num9 + 12.0), point4.Y + num12 * num2 - num8 * (num9 + 12.0));
							Brush brush_5 = ((!(span.FsBotMid <= 0.0) && !(span.FsBotMid >= 1.0)) ? brush8 : brush6);
							ca9cPJCK8IN(drawingContext_0, $"B(N{span.SpanIndex + 1}): {text6}", point_6, double_, brush_5, brush4);
						}
					}
				}
				else
				{
					string text7 = ((!(item.MposMid < 0.8) && !string.IsNullOrEmpty(item.RebarBotMid)) ? item.RebarBotMid : "");
					if (!string.IsNullOrEmpty(text7))
					{
						if (ViewModel.ShowStripAddRebar && !string.IsNullOrEmpty(item.RebarAddBot))
						{
							text7 = text7 + " +" + item.RebarAddBot;
						}
						if (ViewModel.ShowStripFs && item.FsBotMid > 0.0)
						{
							text7 += $" (Fs={item.FsBotMid:F2})";
						}
						Point point_7 = new Point(point_.X - num7 * (num9 + 12.0), point_.Y - num8 * (num9 + 12.0));
						Brush brush_6 = ((item.FsBotMid > 0.0 && !(item.FsBotMid >= 1.0)) ? brush8 : brush6);
						ca9cPJCK8IN(drawingContext_0, "B: " + text7, point_7, double_, brush_6, brush4);
					}
				}
			}
			if (ViewModel.ShowStripCrack)
			{
				double.TryParse(item.CrackShort, NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
				double.TryParse(item.CrackLong, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2);
				double num13 = Math.Max(result, result2);
				if (num13 > 0.001)
				{
					string text8 = item.CrackStatus ?? ((!(num13 > 0.3)) ? "OK" : "NG");
					string string_ = $"acrc={num13:F2}mm ({text8})";
					Point point_8 = new Point(point_.X - num7 * (num9 + 24.0), point_.Y - num8 * (num9 + 24.0));
					Brush brush_7 = ((!(text8 == "NG") && !(text8 == "KHONG DAT") && num13 <= 0.3) ? brush7 : brush8);
					ca9cPJCK8IN(drawingContext_0, string_, point_8, double_, brush_7, brush4);
				}
			}
			if (ViewModel.IsShowStripForces)
			{
				x1JcPby5Fmo(drawingContext_0, item);
			}
		}
	}

	private void x1JcPby5Fmo(DrawingContext drawingContext_0, SlabDesignStrip slabDesignStrip_0)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1100: Unknown result type (might be due to invalid IL or missing references)
		//IL_1124: Unknown result type (might be due to invalid IL or missing references)
		//IL_1140: Unknown result type (might be due to invalid IL or missing references)
		Point point = MSIcZwI8Jmu(slabDesignStrip_0.StartX, slabDesignStrip_0.StartY);
		Point point2 = MSIcZwI8Jmu(slabDesignStrip_0.EndX, slabDesignStrip_0.EndY);
		double num = point2.X - point.X;
		double num2 = point2.Y - point.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 10.0))
		{
			return;
		}
		double num4 = slabDesignStrip_0.EndX - slabDesignStrip_0.StartX;
		double num5 = slabDesignStrip_0.EndY - slabDesignStrip_0.StartY;
		double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
		if (!(num6 >= 0.05))
		{
			return;
		}
		double num7 = (0.0 - num2) / num3;
		double num8 = num / num3;
		bool num9 = slabDesignStrip_0.Layer == "A" || Math.Abs(num) >= Math.Abs(num2);
		if (Math.Abs(num) < Math.Abs(num2))
		{
			if (!(num7 >= 0.0))
			{
				num7 = 0.0 - num7;
				num8 = 0.0 - num8;
			}
		}
		else if (num8 < 0.0)
		{
			num7 = 0.0 - num7;
			num8 = 0.0 - num8;
		}
		double num10 = 10.0;
		if (slabDesignStrip_0.Spans != null && slabDesignStrip_0.Spans.Count > 0)
		{
			num10 = slabDesignStrip_0.Spans.Max((StripSpanResult sp) => Math.Max(Math.Abs(sp.MposMid), Math.Max(Math.Abs(sp.MnegStart), Math.Abs(sp.MnegEnd))));
		}
		else
		{
			num10 = ((slabDesignStrip_0.Stations != null && slabDesignStrip_0.Stations.Count > 0) ? slabDesignStrip_0.Stations.Max(((double s, double M, double V) st) => Math.Abs(st.M)) : Math.Max(Math.Abs(slabDesignStrip_0.MnegStart), Math.Max(Math.Abs(slabDesignStrip_0.MposMid), Math.Abs(slabDesignStrip_0.MnegEnd))));
		}
		if (!(num10 >= 1.0))
		{
			num10 = 1.0;
		}
		double val = 0.55 * QuVcRyaqDjK * (ViewModel.DiagramScale / 1.0) / Math.Max(8.0, num10);
		val = Math.Max(val, 1.2 * ViewModel.DiagramScale);
		Pen pen = ((!num9) ? new Pen(new SolidColorBrush(Color.FromArgb(170, 56, 189, 248)), 1.2)
		{
			DashStyle = DashStyles.Dash
		} : new Pen(new SolidColorBrush(Color.FromArgb(170, 244, 63, 94)), 1.2)
		{
			DashStyle = DashStyles.Dash
		});
		drawingContext_0.DrawLine(pen, point, point2);
		string textToFormat = ((!num9) ? ("Trục Y (" + slabDesignStrip_0.Name + ")") : ("Trục X (" + slabDesignStrip_0.Name + ")"));
		Brush brush = (num9 ? new SolidColorBrush(Color.FromRgb(244, 63, 94)) : new SolidColorBrush(Color.FromRgb(56, 189, 248)));
		FormattedText formattedText = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, brush, 1.0);
		Point origin = new Point(point.X - num7 * 14.0 - formattedText.Width * 0.5, point.Y - num8 * 14.0 - formattedText.Height * 0.5);
		drawingContext_0.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(210, 15, 23, 42)), new Pen(brush, 0.7), new Rect(origin.X - 3.0, origin.Y - 1.0, formattedText.Width + 6.0, formattedText.Height + 2.0), 2.0, 2.0);
		drawingContext_0.DrawText(formattedText, origin);
		Brush brush2 = new SolidColorBrush(Color.FromArgb(65, 250, 204, 21));
		Brush brush3 = new SolidColorBrush(Color.FromArgb(70, 239, 68, 68));
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.4);
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(248, 113, 113)), 1.4);
		Brush brush4 = new SolidColorBrush(Color.FromRgb(253, 224, 71));
		Brush brush5 = new SolidColorBrush(Color.FromRgb(248, 113, 113));
		Brush brush6 = new SolidColorBrush(Color.FromArgb(205, 15, 23, 42));
		List<(double, double, double, double)> list = new List<(double, double, double, double)>();
		if (slabDesignStrip_0.Spans == null || slabDesignStrip_0.Spans.Count <= 0)
		{
			int num11 = 40;
			double mnegStart = slabDesignStrip_0.MnegStart;
			double mposMid = slabDesignStrip_0.MposMid;
			double mnegEnd = slabDesignStrip_0.MnegEnd;
			double item = 0.0;
			double item2 = mnegStart;
			for (int num12 = 1; num12 <= num11; num12++)
			{
				double num13 = (double)num12 / (double)num11;
				double num14 = num13 * num6;
				double num15 = (1.0 - num13) * mnegStart + num13 * mnegEnd + 4.0 * num13 * (1.0 - num13) * (mposMid - 0.5 * (mnegStart + mnegEnd));
				list.Add((item, item2, num14, num15));
				item = num14;
				item2 = num15;
			}
		}
		else
		{
			foreach (StripSpanResult span in slabDesignStrip_0.Spans)
			{
				double num16 = span.EndS - span.StartS;
				if (num16 >= 0.05)
				{
					int num17 = 25;
					double val2 = (span.SPosMid - span.StartS) / num16;
					val2 = Math.Max(0.15, Math.Min(0.85, val2));
					double item3 = span.StartS;
					double item4 = span.MnegStart;
					for (int num18 = 1; num18 <= num17; num18++)
					{
						double num19 = (double)num18 / (double)num17;
						double num20 = span.StartS + num19 * num16;
						double num21 = (num19 - val2) * (num19 - 1.0) / val2;
						double num22 = num19 * (num19 - 1.0) / (val2 * (val2 - 1.0));
						double num23 = num19 * (num19 - val2) / (1.0 - val2);
						double num24 = span.MnegStart * num21 + span.MposMid * num22 + span.MnegEnd * num23;
						list.Add((item3, item4, num20, num24));
						item3 = num20;
						item4 = num24;
					}
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		StreamGeometry streamGeometry = new StreamGeometry();
		StreamGeometry streamGeometry2 = new StreamGeometry();
		StreamGeometry streamGeometry3 = new StreamGeometry();
		StreamGeometry streamGeometry4 = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
		{
			using StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open();
			using StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open();
			using StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open();
			foreach (var item7 in list)
			{
				double num25 = Math.Max(0.0, Math.Min(1.0, item7.Item1 / num6));
				double num26 = Math.Max(0.0, Math.Min(1.0, item7.Item3 / num6));
				Point startPoint = new Point(point.X + num25 * num, point.Y + num25 * num2);
				Point point3 = new Point(point.X + num26 * num, point.Y + num26 * num2);
				Point val3 = new Point(startPoint.X + num7 * item7.Item2 * val, startPoint.Y + num8 * item7.Item2 * val);
				Point point4 = new Point(point3.X + num7 * item7.Item4 * val, point3.Y + num8 * item7.Item4 * val);
				double item5 = item7.Item2;
				double item6 = item7.Item4;
				if (item5 < 0.0 || !(item6 >= 0.0))
				{
					if (item5 > 0.0 || !(item6 <= 0.0))
					{
						double num27 = item6 - item5;
						double val4 = ((Math.Abs(num27) <= 1E-09) ? 0.5 : ((0.0 - item5) / num27));
						val4 = Math.Max(0.0, Math.Min(1.0, val4));
						Point val5 = new Point(startPoint.X + val4 * (point3.X - startPoint.X), startPoint.Y + val4 * (point3.Y - startPoint.Y));
						if (item5 < 0.0)
						{
							streamGeometryContext2.BeginFigure(startPoint, isFilled: true, isClosed: true);
							streamGeometryContext2.LineTo(val3, isStroked: true, isSmoothJoin: false);
							streamGeometryContext2.LineTo(val5, isStroked: true, isSmoothJoin: false);
							streamGeometryContext4.BeginFigure(val3, isFilled: false, isClosed: false);
							streamGeometryContext4.LineTo(val5, isStroked: true, isSmoothJoin: false);
							streamGeometryContext.BeginFigure(val5, isFilled: true, isClosed: true);
							streamGeometryContext.LineTo(point4, isStroked: true, isSmoothJoin: false);
							streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.BeginFigure(val5, isFilled: false, isClosed: false);
							streamGeometryContext3.LineTo(point4, isStroked: true, isSmoothJoin: false);
						}
						else
						{
							streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
							streamGeometryContext.LineTo(val3, isStroked: true, isSmoothJoin: false);
							streamGeometryContext.LineTo(val5, isStroked: true, isSmoothJoin: false);
							streamGeometryContext3.BeginFigure(val3, isFilled: false, isClosed: false);
							streamGeometryContext3.LineTo(val5, isStroked: true, isSmoothJoin: false);
							streamGeometryContext2.BeginFigure(val5, isFilled: true, isClosed: true);
							streamGeometryContext2.LineTo(point4, isStroked: true, isSmoothJoin: false);
							streamGeometryContext2.LineTo(point3, isStroked: true, isSmoothJoin: false);
							streamGeometryContext4.BeginFigure(val5, isFilled: false, isClosed: false);
							streamGeometryContext4.LineTo(point4, isStroked: true, isSmoothJoin: false);
						}
					}
					else
					{
						streamGeometryContext2.BeginFigure(startPoint, isFilled: true, isClosed: true);
						streamGeometryContext2.LineTo(val3, isStroked: true, isSmoothJoin: false);
						streamGeometryContext2.LineTo(point4, isStroked: true, isSmoothJoin: false);
						streamGeometryContext2.LineTo(point3, isStroked: true, isSmoothJoin: false);
						streamGeometryContext4.BeginFigure(val3, isFilled: false, isClosed: false);
						streamGeometryContext4.LineTo(point4, isStroked: true, isSmoothJoin: false);
					}
				}
				else
				{
					streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
					streamGeometryContext.LineTo(val3, isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(point4, isStroked: true, isSmoothJoin: false);
					streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
					streamGeometryContext3.BeginFigure(val3, isFilled: false, isClosed: false);
					streamGeometryContext3.LineTo(point4, isStroked: true, isSmoothJoin: false);
				}
			}
		}
		((Freezable)streamGeometry).Freeze();
		((Freezable)streamGeometry2).Freeze();
		((Freezable)streamGeometry3).Freeze();
		((Freezable)streamGeometry4).Freeze();
		drawingContext_0.DrawGeometry(brush2, null, streamGeometry);
		drawingContext_0.DrawGeometry(brush3, null, streamGeometry2);
		drawingContext_0.DrawGeometry(null, pen2, streamGeometry3);
		drawingContext_0.DrawGeometry(null, pen3, streamGeometry4);
		if (slabDesignStrip_0.Extrema == null || slabDesignStrip_0.Extrema.Count <= 0)
		{
			double mnegStart2 = slabDesignStrip_0.MnegStart;
			double mposMid2 = slabDesignStrip_0.MposMid;
			double mnegEnd2 = slabDesignStrip_0.MnegEnd;
			if (!(mnegStart2 > -0.8))
			{
				string text = $"{mnegStart2:F1} kNm";
				if (!string.IsNullOrEmpty(slabDesignStrip_0.RebarTopStart))
				{
					text = text + "\n" + slabDesignStrip_0.RebarTopStart;
				}
				FormattedText formattedText2 = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.5, brush5, 1.0);
				Point origin2 = new Point(point.X - num7 * 10.0 - formattedText2.Width * 0.5, point.Y - num8 * 10.0 - formattedText2.Height * 0.5);
				drawingContext_0.DrawRoundedRectangle(brush6, new Pen(pen3.Brush, 0.6), new Rect(origin2.X - 2.0, origin2.Y - 1.0, formattedText2.Width + 4.0, formattedText2.Height + 2.0), 2.0, 2.0);
				drawingContext_0.DrawText(formattedText2, origin2);
			}
			if (mposMid2 >= 0.8)
			{
				string text2 = $"+{mposMid2:F1} kNm";
				if (!string.IsNullOrEmpty(slabDesignStrip_0.RebarBotMid))
				{
					text2 = text2 + "\n" + slabDesignStrip_0.RebarBotMid;
				}
				FormattedText formattedText3 = new FormattedText(text2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, brush4, 1.0);
				Point val6 = new Point((point.X + point2.X) * 0.5, (point.Y + point2.Y) * 0.5);
				Point origin3 = new Point(val6.X + num7 * (mposMid2 * val + 10.0) - formattedText3.Width * 0.5, val6.Y + num8 * (mposMid2 * val + 10.0) - formattedText3.Height * 0.5);
				drawingContext_0.DrawRoundedRectangle(brush6, new Pen(pen2.Brush, 0.6), new Rect(origin3.X - 2.0, origin3.Y - 1.0, formattedText3.Width + 4.0, formattedText3.Height + 2.0), 2.0, 2.0);
				drawingContext_0.DrawText(formattedText3, origin3);
			}
			if (mnegEnd2 <= -0.8)
			{
				string text3 = $"{mnegEnd2:F1} kNm";
				if (!string.IsNullOrEmpty(slabDesignStrip_0.RebarTopEnd))
				{
					text3 = text3 + "\n" + slabDesignStrip_0.RebarTopEnd;
				}
				FormattedText formattedText4 = new FormattedText(text3, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.5, brush5, 1.0);
				Point origin4 = new Point(point2.X - num7 * 10.0 - formattedText4.Width * 0.5, point2.Y - num8 * 10.0 - formattedText4.Height * 0.5);
				drawingContext_0.DrawRoundedRectangle(brush6, new Pen(pen3.Brush, 0.6), new Rect(origin4.X - 2.0, origin4.Y - 1.0, formattedText4.Width + 4.0, formattedText4.Height + 2.0), 2.0, 2.0);
				drawingContext_0.DrawText(formattedText4, origin4);
			}
			return;
		}
		foreach (StripStationResult item8 in slabDesignStrip_0.Extrema)
		{
			if (Math.Abs(item8.M) < 0.8)
			{
				continue;
			}
			bool flag = item8.M > 0.0;
			if ((!item8.IsSupport || !(item8.M > -0.8)) && (item8.IsSupport || !(item8.M < 0.8)))
			{
				double num28 = Math.Max(0.0, Math.Min(1.0, item8.S / num6));
				Point val7 = new Point(point.X + num28 * num, point.Y + num28 * num2);
				Point val8 = new Point(val7.X + num7 * item8.M * val, val7.Y + num8 * item8.M * val);
				string value = (flag ? "+" : "");
				string text4 = $"{value}{item8.M:F1} kNm";
				if (!string.IsNullOrEmpty(item8.RebarDesign))
				{
					text4 = text4 + "\n" + item8.RebarDesign;
				}
				Brush foreground = (flag ? brush4 : brush5);
				Typeface typeface = ((!item8.IsSupport) ? EqmcJVN4PtL : krwcRztryrx);
				FormattedText formattedText5 = new FormattedText(text4, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 8.5, foreground, 1.0);
				double num29 = (flag ? 10.0 : (-10.0));
				Point origin5 = new Point(val8.X + num7 * num29 - formattedText5.Width * 0.5, val8.Y + num8 * num29 - formattedText5.Height * 0.5);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin5.X - 2.0, origin5.Y - 1.0, formattedText5.Width + 4.0, formattedText5.Height + 2.0), brush: brush6, pen: new Pen(flag ? pen2.Brush : pen3.Brush, 0.6), radiusX: 2.0, radiusY: 2.0);
				drawingContext_0.DrawText(formattedText5, origin5);
			}
		}
	}

	private void JXrcPvhZcd5(DrawingContext drawingContext_0)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Unknown result type (might be due to invalid IL or missing references)
		if (!(ViewModel?.ActiveTool != "drawStrip") && OgccRgNwABD.HasValue)
		{
			Point val = OgccRgNwABD.Value;
			double x = val.X;
			val = OgccRgNwABD.Value;
			Point point = MSIcZwI8Jmu(x, val.Y);
			Point point2 = tsKcRALKHDA?.ScreenPt ?? QlncRakvqtW;
			val = OgccRgNwABD.Value;
			double x2 = val.X;
			val = OgccRgNwABD.Value;
			double y = val.Y;
			double num;
			double num2;
			if (tsKcRALKHDA == null)
			{
				(num, num2) = BvGcZQsTiyP(QlncRakvqtW);
			}
			else
			{
				val = tsKcRALKHDA.ModelPt;
				double x3 = val.X;
				val = tsKcRALKHDA.ModelPt;
				double y2 = val.Y;
				num2 = y2;
				num = x3;
			}
			double num3 = Math.Abs(num - x2);
			double num4 = Math.Abs(num2 - y);
			string text = ((num3 < num4) ? "B" : "A");
			double value = Math.Sqrt((num - x2) * (num - x2) + (num2 - y) * (num2 - y));
			Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.5)
			{
				DashStyle = DashStyles.Dash
			};
			drawingContext_0.DrawLine(pen, point, point2);
			Point startPoint;
			Point point3;
			Point point4;
			Point point5;
			if (!(text == "A"))
			{
				double num5 = (x2 + num) / 2.0;
				double double_ = Math.Min(y, num2);
				double double_2 = Math.Max(y, num2);
				startPoint = MSIcZwI8Jmu(num5 - 0.5, double_);
				point3 = MSIcZwI8Jmu(num5 - 0.5, double_2);
				point4 = MSIcZwI8Jmu(num5 + 0.5, double_2);
				point5 = MSIcZwI8Jmu(num5 + 0.5, double_);
			}
			else
			{
				double num6 = (y + num2) / 2.0;
				double double_3 = Math.Min(x2, num);
				double double_4 = Math.Max(x2, num);
				startPoint = MSIcZwI8Jmu(double_3, num6 - 0.5);
				point3 = MSIcZwI8Jmu(double_4, num6 - 0.5);
				point4 = MSIcZwI8Jmu(double_4, num6 + 0.5);
				point5 = MSIcZwI8Jmu(double_3, num6 + 0.5);
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(startPoint, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point3, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point4, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point5, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(new SolidColorBrush(Color.FromArgb(40, 250, 204, 21)), new Pen(new SolidColorBrush(Color.FromArgb(160, 250, 204, 21)), 1.0), streamGeometry);
			string value2 = ((tsKcRALKHDA == null) ? "" : (" [" + tsKcRALKHDA.Description + "]"));
			FormattedText formattedText = new FormattedText($"Strip Layer {text} (L={value:F2}m, w=1.0m){value2} - Nhap chuot trai hoan tat (Phai/ESC huy)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.0, Brushes.White, 1.0);
			Point origin = new Point(point2.X + 15.0, point2.Y + 15.0);
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin.X - 4.0, origin.Y - 2.0, formattedText.Width + 8.0, formattedText.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.0), radiusX: 3.0, radiusY: 3.0);
			drawingContext_0.DrawText(formattedText, origin);
		}
	}

	private SnapPoint? i1mcPB2L8ju(Point point_2)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee6: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		//IL_1171: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass111_0 CS_0024_003C_003E8__locals45 = new _003C_003Ec__DisplayClass111_0();
		CS_0024_003C_003E8__locals45.XPMGuArx1ZI = this;
		CS_0024_003C_003E8__locals45.YHWGuFr1qfB = point_2;
		if (ViewModel == null)
		{
			return null;
		}
		string text = ViewModel.ActiveTool ?? "select";
		if (!(text != "select") && !Ex7cRFULvMe.HasValue && BE7cRtOKFJv.Count <= 0 && !OgccRgNwABD.HasValue && !ViewModel.IsDrawingTieBeam)
		{
			return null;
		}
		HtFemEngine engine = ViewModel.Engine;
		if (engine != null)
		{
			CS_0024_003C_003E8__locals45.FWhGuthSqMo = ViewModel.ActiveStory;
			(double, double) tuple = BvGcZQsTiyP(CS_0024_003C_003E8__locals45.YHWGuFr1qfB);
			double item = tuple.Item1;
			double item2 = tuple.Item2;
			CS_0024_003C_003E8__locals45.tLjGuY9He3N = 18.0;
			CS_0024_003C_003E8__locals45.VUdGupOJ3Va = null;
			CS_0024_003C_003E8__locals45.oseGudyJhXO = double.MaxValue;
			if (ViewModel.EnableSnapGrid || ViewModel.EnableSnapIntersection)
			{
				List<HtGridLine> list = engine.Grids.Where((HtGridLine g) => Math.Abs(g.X1 - g.X2) < 0.001).ToList();
				List<HtGridLine> list2 = engine.Grids.Where((HtGridLine g) => Math.Abs(g.Y1 - g.Y2) < 0.001).ToList();
				foreach (HtGridLine item3 in list)
				{
					foreach (HtGridLine item4 in list2)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(item3.X1, item4.Y1), HtSnapType.GridIntersection, "Intersection " + item3.Name + " & " + item4.Name);
					}
				}
				for (int num = 0; num < engine.Grids.Count; num++)
				{
					for (int num2 = num + 1; num2 < engine.Grids.Count; num2++)
					{
						HtGridLine htGridLine = engine.Grids[num];
						HtGridLine htGridLine2 = engine.Grids[num2];
						if (j4CcPGQkqnU(htGridLine.X1, htGridLine.Y1, htGridLine.X2, htGridLine.Y2, htGridLine2.X1, htGridLine2.Y1, htGridLine2.X2, htGridLine2.Y2, out var double_, out var double_2))
						{
							CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(double_, double_2), HtSnapType.GridIntersection, "Intersection " + htGridLine.Name + " & " + htGridLine2.Name);
						}
					}
				}
			}
			if (ViewModel.EnableSnapIntersection)
			{
				List<HtBeam> list3 = engine.Beams.Where((HtBeam b) => b.Story == CS_0024_003C_003E8__locals45.FWhGuthSqMo && b.N1 != null && b.N2 != null).ToList();
				for (int num3 = 0; num3 < list3.Count; num3++)
				{
					for (int num4 = num3 + 1; num4 < list3.Count; num4++)
					{
						HtBeam htBeam = list3[num3];
						HtBeam htBeam2 = list3[num4];
						if (j4CcPGQkqnU(htBeam.N1.X, htBeam.N1.Y, htBeam.N2.X, htBeam.N2.Y, htBeam2.N1.X, htBeam2.N1.Y, htBeam2.N2.X, htBeam2.N2.Y, out var double_3, out var double_4))
						{
							CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(double_3, double_4), HtSnapType.BeamIntersection, "Intersection " + htBeam.Name + " & " + htBeam2.Name);
						}
					}
				}
			}
			if (ViewModel.EnableSnapEndpoint)
			{
				foreach (HtBeam item5 in engine.Beams.Where((HtBeam bm) => bm.Story == CS_0024_003C_003E8__locals45.FWhGuthSqMo))
				{
					if (item5.N1 != null)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(item5.N1.X, item5.N1.Y), HtSnapType.Endpoint, "Endpoint " + item5.Name + " Start");
					}
					if (item5.N2 != null)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(item5.N2.X, item5.N2.Y), HtSnapType.Endpoint, "Endpoint " + item5.Name + " End");
					}
				}
				foreach (HtSlab item6 in engine.Slabs.Where((HtSlab s) => s.Story == CS_0024_003C_003E8__locals45.FWhGuthSqMo))
				{
					foreach (HtVec item7 in item6.Boundary)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(item7.X, item7.Y), HtSnapType.Endpoint, "Corner " + item6.Name);
					}
				}
			}
			if (ViewModel.EnableSnapCenter)
			{
				foreach (HtColumn item8 in engine.Columns.Where((HtColumn col) => col.Story == CS_0024_003C_003E8__locals45.FWhGuthSqMo))
				{
					HtNode htNode = item8.NTop ?? item8.NBot;
					if (htNode != null)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(htNode.X, htNode.Y), HtSnapType.ColumnCenter, "Column " + item8.Name + " Center");
					}
				}
			}
			if (ViewModel.EnableSnapMidpoint)
			{
				foreach (HtBeam item9 in engine.Beams.Where((HtBeam bm) => bm.Story == CS_0024_003C_003E8__locals45.FWhGuthSqMo))
				{
					if (item9.N1 != null && item9.N2 != null)
					{
						double num5 = (item9.N1.X + item9.N2.X) / 2.0;
						double num6 = (item9.N1.Y + item9.N2.Y) / 2.0;
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(num5, num6), HtSnapType.Midpoint, "Midpoint " + item9.Name);
					}
				}
			}
			FoundationWorkspace foundationEngine = ViewModel.FoundationEngine;
			if ((ViewModel.IsModule8Foundation || ViewModel.IsModule9StripFooting || ViewModel.IsDockTabFoundationActive || ViewModel.IsDrawingTieBeam || text == "drawTieBeam" || ViewModel.IsDrawingStripFooting || text == "drawStripFooting") && foundationEngine != null)
			{
				if (ViewModel.EnableSnapCenter)
				{
					foreach (HtPileCapModel pileCap in foundationEngine.PileCaps)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(pileCap.ColumnCenterX, pileCap.ColumnCenterY), HtSnapType.ColumnCenter, "Cap " + pileCap.Name + " Center");
						foreach (HtPileModel pile in pileCap.Piles)
						{
							CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(pile.X, pile.Y), HtSnapType.ColumnCenter, $"Pile {pileCap.Name}-P{pile.Id}");
						}
					}
					foreach (HtColumnBaseReaction baseReaction in foundationEngine.BaseReactions)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(baseReaction.X, baseReaction.Y), HtSnapType.ColumnCenter, "Column " + baseReaction.ColumnName + " Center");
					}
				}
				if (ViewModel.EnableSnapEndpoint)
				{
					foreach (HtTieBeamModel tieBeam in foundationEngine.TieBeams)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(tieBeam.X1, tieBeam.Y1), HtSnapType.Endpoint, "TieBeam " + tieBeam.Name + " Start");
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(tieBeam.X2, tieBeam.Y2), HtSnapType.Endpoint, "TieBeam " + tieBeam.Name + " End");
					}
					foreach (HtStripFootingModel stripFooting in foundationEngine.StripFootings)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(stripFooting.X1, stripFooting.Y1), HtSnapType.Endpoint, "StripFooting " + stripFooting.Name + " Start");
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(stripFooting.X2, stripFooting.Y2), HtSnapType.Endpoint, "StripFooting " + stripFooting.Name + " End");
					}
				}
				if (ViewModel.EnableSnapMidpoint)
				{
					foreach (HtTieBeamModel tieBeam2 in foundationEngine.TieBeams)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point((tieBeam2.X1 + tieBeam2.X2) * 0.5, (tieBeam2.Y1 + tieBeam2.Y2) * 0.5), HtSnapType.Midpoint, "Midpoint " + tieBeam2.Name);
					}
					foreach (HtStripFootingModel stripFooting2 in foundationEngine.StripFootings)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point((stripFooting2.X1 + stripFooting2.X2) * 0.5, (stripFooting2.Y1 + stripFooting2.Y2) * 0.5), HtSnapType.Midpoint, "Midpoint " + stripFooting2.Name);
					}
				}
			}
			if (engine.DesignStrips != null && engine.DesignStrips.Count > 0)
			{
				foreach (SlabDesignStrip item10 in engine.DesignStrips.Where((SlabDesignStrip s) => s.Story == CS_0024_003C_003E8__locals45.FWhGuthSqMo))
				{
					if (ViewModel.EnableSnapEndpoint)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(item10.StartX, item10.StartY), HtSnapType.Endpoint, "Strip " + item10.Name + " Start");
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point(item10.EndX, item10.EndY), HtSnapType.Endpoint, "Strip " + item10.Name + " End");
					}
					if (ViewModel.EnableSnapMidpoint)
					{
						CS_0024_003C_003E8__locals45.An4GuOcS0n1(new Point((item10.StartX + item10.EndX) * 0.5, (item10.StartY + item10.EndY) * 0.5), HtSnapType.Midpoint, "Strip " + item10.Name + " Mid");
					}
				}
			}
			if (CS_0024_003C_003E8__locals45.VUdGupOJ3Va != null)
			{
				return CS_0024_003C_003E8__locals45.VUdGupOJ3Va;
			}
			Vector val3;
			if (ViewModel.EnableSnapPerpendicular && (Ex7cRFULvMe.HasValue || OgccRgNwABD.HasValue))
			{
				Point val = Ex7cRFULvMe ?? OgccRgNwABD.Value;
				SnapPoint snapPoint2 = null;
				double num7 = double.MaxValue;
				foreach (HtBeam item11 in engine.Beams.Where((HtBeam bm) => bm.Story == CS_0024_003C_003E8__locals45.FWhGuthSqMo))
				{
					if (item11.N1 != null && item11.N2 != null && kDtcPhSNJFy(val.X, val.Y, item11.N1.X, item11.N1.Y, item11.N2.X, item11.N2.Y, out var double_5, out var double_6))
					{
						Point val2 = MSIcZwI8Jmu(double_5, double_6);
						val3 = CS_0024_003C_003E8__locals45.YHWGuFr1qfB - val2;
						double length = val3.Length;
						if (length <= CS_0024_003C_003E8__locals45.tLjGuY9He3N && length < num7)
						{
							num7 = length;
							snapPoint2 = new SnapPoint
							{
								ModelPt = new Point(double_5, double_6),
								ScreenPt = val2,
								Type = HtSnapType.Perpendicular,
								Description = "Perpendicular " + item11.Name
							};
						}
					}
				}
				if (snapPoint2 != null)
				{
					return snapPoint2;
				}
			}
			if (ViewModel.EnableSnapOrtho && (Ex7cRFULvMe.HasValue || OgccRgNwABD.HasValue))
			{
				Point val4 = Ex7cRFULvMe ?? OgccRgNwABD.Value;
				double num8 = Math.Abs(item - val4.X);
				double num9 = Math.Abs(item2 - val4.Y);
				double num10 = ((num8 < num9) ? val4.X : item);
				double num11 = ((!(num8 < num9)) ? val4.Y : item2);
				Point val5 = MSIcZwI8Jmu(num10, num11);
				val3 = CS_0024_003C_003E8__locals45.YHWGuFr1qfB - val5;
				if (!(val3.Length > CS_0024_003C_003E8__locals45.tLjGuY9He3N * 1.5))
				{
					return new SnapPoint
					{
						ModelPt = new Point(num10, num11),
						ScreenPt = val5,
						Type = HtSnapType.Ortho,
						Description = ((num8 < num9) ? "Ortho [Y-Axis]" : "Ortho [X-Axis]")
					};
				}
			}
			if (ViewModel.EnableSnapGrid)
			{
				SnapPoint snapPoint3 = null;
				double num12 = double.MaxValue;
				foreach (HtGridLine grid in engine.Grids)
				{
					if (kDtcPhSNJFy(item, item2, grid.X1, grid.Y1, grid.X2, grid.Y2, out var double_7, out var double_8))
					{
						Point val6 = MSIcZwI8Jmu(double_7, double_8);
						val3 = CS_0024_003C_003E8__locals45.YHWGuFr1qfB - val6;
						double length2 = val3.Length;
						if (length2 <= CS_0024_003C_003E8__locals45.tLjGuY9He3N && length2 < num12)
						{
							num12 = length2;
							snapPoint3 = new SnapPoint
							{
								ModelPt = new Point(double_7, double_8),
								ScreenPt = val6,
								Type = HtSnapType.GridLine,
								Description = "[GRID] Axis " + grid.Name
							};
						}
					}
				}
				if (snapPoint3 != null)
				{
					return snapPoint3;
				}
			}
			if (ViewModel.EnableSnapNearest)
			{
				SnapPoint snapPoint4 = null;
				double num13 = double.MaxValue;
				foreach (HtBeam item12 in engine.Beams.Where((HtBeam bm) => bm.Story == CS_0024_003C_003E8__locals45.FWhGuthSqMo))
				{
					if (item12.N1 != null && item12.N2 != null && kDtcPhSNJFy(item, item2, item12.N1.X, item12.N1.Y, item12.N2.X, item12.N2.Y, out var double_9, out var double_10))
					{
						Point val7 = MSIcZwI8Jmu(double_9, double_10);
						val3 = CS_0024_003C_003E8__locals45.YHWGuFr1qfB - val7;
						double length3 = val3.Length;
						if (length3 <= CS_0024_003C_003E8__locals45.tLjGuY9He3N && length3 < num13)
						{
							num13 = length3;
							snapPoint4 = new SnapPoint
							{
								ModelPt = new Point(double_9, double_10),
								ScreenPt = val7,
								Type = HtSnapType.Nearest,
								Description = "Nearest on " + item12.Name
							};
						}
					}
				}
				if (snapPoint4 != null)
				{
					return snapPoint4;
				}
			}
			return null;
		}
		return null;
	}

	private static bool j4CcPGQkqnU(double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, out double double_12, out double double_13)
	{
		double_12 = 0.0;
		double_13 = 0.0;
		double num = (double_4 - double_6) * (double_9 - double_11) - (double_5 - double_7) * (double_8 - double_10);
		if (Math.Abs(num) >= 1E-07)
		{
			double num2 = ((double_4 - double_8) * (double_9 - double_11) - (double_5 - double_9) * (double_8 - double_10)) / num;
			double num3 = (0.0 - ((double_4 - double_6) * (double_5 - double_9) - (double_5 - double_7) * (double_4 - double_8))) / num;
			if (num2 < -0.01 || !(num2 <= 1.01) || !(num3 >= -0.01) || !(num3 <= 1.01))
			{
				return false;
			}
			double_12 = double_4 + num2 * (double_6 - double_4);
			double_13 = double_5 + num2 * (double_7 - double_5);
			return true;
		}
		return false;
	}

	private static bool kDtcPhSNJFy(double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, out double double_10, out double double_11)
	{
		double num = double_8 - double_6;
		double num2 = double_9 - double_7;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-08)
		{
			double num4 = ((double_4 - double_6) * num + (double_5 - double_7) * num2) / num3;
			if (num4 < 0.0 || !(num4 <= 1.0))
			{
				double_10 = 0.0;
				double_11 = 0.0;
				return false;
			}
			double_10 = double_6 + num4 * num;
			double_11 = double_7 + num4 * num2;
			return true;
		}
		double_10 = double_6;
		double_11 = double_7;
		return false;
	}

	private void AddBeam(Point p1, Point p2, bool suppressUndo = false)
	{
		if (ViewModel?.Engine == null)
		{
			return;
		}
		HtSectionCatalogItem htSectionCatalogItem = ViewModel.Is8NdyUSihO("Beam");
		if (htSectionCatalogItem == null)
		{
			return;
		}
		HtFemEngine engine = ViewModel.Engine;
		int activeStory = ViewModel.ActiveStory;
		if (FemModelEditHelper.LCqNybpXbi8(engine, p1.X, p1.Y, p2.X, p2.Y, activeStory) != null)
		{
			ViewModel.StatusMessage = "Da ton tai dam giua 2 diem nay.";
			return;
		}
		if (!mlxcR4VhY5S && !suppressUndo)
		{
			ViewModel.y1dhwPJkOZZ("Ve dam");
		}
		FemModelEditResult femModelEditResult = FemModelEditHelper.EYpNyvtJVBY(engine, p1.X, p1.Y, p2.X, p2.Y, activeStory, htSectionCatalogItem);
		if (femModelEditResult.Beams.Count != 0)
		{
			HtBeam htBeam = femModelEditResult.Beams[0];
			ViewModel.StatusMessage = $"Da tao Dam {htBeam.Name} ({htSectionCatalogItem.DisplayWithMaterial}, L={htBeam.L:F2}m)";
			ViewModel.SelectedBeam = htBeam;
		}
		else if (!string.IsNullOrEmpty(femModelEditResult.Message))
		{
			ViewModel.StatusMessage = femModelEditResult.Message;
		}
	}

	private void M7FcPwOeVKC(Point point_2, Point point_3)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2 = ViewModel?.FoundationEngine;
		if (tJ0Ku2NvcgRpSI7lxVT2 == null)
		{
			return;
		}
		HtPileCapModel BJHG193vYwo = tJ0Ku2NvcgRpSI7lxVT2.PileCaps.FirstOrDefault((HtPileCapModel c) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			Vector val = new Point(c.ColumnCenterX, c.ColumnCenterY) - point_2;
			if (!(val.Length >= 0.45))
			{
				return true;
			}
			return !(Math.Abs(point_2.X - c.ColumnCenterX) > c.Length * 0.5 + 0.1) && Math.Abs(point_2.Y - c.ColumnCenterY) <= c.Width * 0.5 + 0.1;
		});
		HtPileCapModel abnG1xSqVA1 = tJ0Ku2NvcgRpSI7lxVT2.PileCaps.FirstOrDefault((HtPileCapModel c) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			Vector val = new Point(c.ColumnCenterX, c.ColumnCenterY) - point_3;
			if (!(val.Length >= 0.45))
			{
				return true;
			}
			return !(Math.Abs(point_3.X - c.ColumnCenterX) > c.Length * 0.5 + 0.1) && Math.Abs(point_3.Y - c.ColumnCenterY) <= c.Width * 0.5 + 0.1;
		});
		if (BJHG193vYwo != null && abnG1xSqVA1 != null && BJHG193vYwo.Id == abnG1xSqVA1.Id)
		{
			return;
		}
		double num = ((BJHG193vYwo != null) ? BJHG193vYwo.ColumnCenterX : point_2.X);
		double num2 = ((BJHG193vYwo == null) ? point_2.Y : BJHG193vYwo.ColumnCenterY);
		double num3 = ((abnG1xSqVA1 != null) ? abnG1xSqVA1.ColumnCenterX : point_3.X);
		double num4 = ((abnG1xSqVA1 != null) ? abnG1xSqVA1.ColumnCenterY : point_3.Y);
		double num5 = num3 - num;
		double num6 = num4 - num2;
		double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
		if (!(num7 >= 0.1))
		{
			return;
		}
		if (BJHG193vYwo == null || abnG1xSqVA1 == null || !tJ0Ku2NvcgRpSI7lxVT2.TieBeams.Any((HtTieBeamModel b) => (b.StartCapId == BJHG193vYwo.Id && b.EndCapId == abnG1xSqVA1.Id) || (b.StartCapId == abnG1xSqVA1.Id && b.EndCapId == BJHG193vYwo.Id)))
		{
			int num8 = ((tJ0Ku2NvcgRpSI7lxVT2.TieBeams.Count <= 0) ? 1 : (tJ0Ku2NvcgRpSI7lxVT2.TieBeams.Max((HtTieBeamModel b) => b.Id) + 1));
			HtTieBeamModel htTieBeamModel = new HtTieBeamModel
			{
				Id = num8,
				Name = $"Gm{num8}",
				StartCapId = (BJHG193vYwo?.Id ?? 0),
				EndCapId = (abnG1xSqVA1?.Id ?? 0),
				X1 = num,
				Y1 = num2,
				X2 = num3,
				Y2 = num4,
				Width = ((tJ0Ku2NvcgRpSI7lxVT2.DefaultBeamWidth <= 0.0) ? 0.3 : tJ0Ku2NvcgRpSI7lxVT2.DefaultBeamWidth),
				Height = ((tJ0Ku2NvcgRpSI7lxVT2.DefaultBeamHeight <= 0.0) ? 0.6 : tJ0Ku2NvcgRpSI7lxVT2.DefaultBeamHeight),
				ConcreteGrade = "B25"
			};
			tJ0Ku2NvcgRpSI7lxVT2.TieBeams.Add(htTieBeamModel);
			BJHG193vYwo?.UpdateConnectedTieBeams(tJ0Ku2NvcgRpSI7lxVT2);
			abnG1xSqVA1?.UpdateConnectedTieBeams(tJ0Ku2NvcgRpSI7lxVT2);
			tJ0Ku2NvcgRpSI7lxVT2.SelectedTieBeam = htTieBeamModel;
			tJ0Ku2NvcgRpSI7lxVT2.SelectedPileCap = null;
			tJ0Ku2NvcgRpSI7lxVT2.SelectedPileCaps.Clear();
			string value = ((BJHG193vYwo != null && abnG1xSqVA1 != null) ? $"({BJHG193vYwo.Name} - {abnG1xSqVA1.Name})" : "");
			if (ViewModel != null)
			{
				ViewModel.StatusMessage = $"Da tao dam mong {htTieBeamModel.Name} {value} (L={num7:F2}m).";
			}
		}
		else if (ViewModel != null)
		{
			ViewModel.StatusMessage = $"Da ton tai dam giang giua {BJHG193vYwo.Name} va {abnG1xSqVA1.Name}.";
		}
	}

	private void PENcPQFWp8B(Point point_2, Point point_3)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2 = ViewModel?.FoundationEngine;
		if (tJ0Ku2NvcgRpSI7lxVT2 == null)
		{
			return;
		}
		HtColumnBaseReaction IVsG1Ry75UN = tJ0Ku2NvcgRpSI7lxVT2.BaseReactions.FirstOrDefault((HtColumnBaseReaction r) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			Vector val = new Point(r.X, r.Y) - point_2;
			return val.Length < 0.45;
		});
		HtColumnBaseReaction LwIG1JQPBVa = tJ0Ku2NvcgRpSI7lxVT2.BaseReactions.FirstOrDefault((HtColumnBaseReaction r) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			Vector val = new Point(r.X, r.Y) - point_3;
			return val.Length < 0.45;
		});
		if (IVsG1Ry75UN == null && tJ0Ku2NvcgRpSI7lxVT2.AllBaseReactions.Count > 0)
		{
			IVsG1Ry75UN = tJ0Ku2NvcgRpSI7lxVT2.AllBaseReactions.FirstOrDefault((HtColumnBaseReaction r) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				Vector val = new Point(r.X, r.Y) - point_2;
				return val.Length < 0.45;
			});
		}
		if (LwIG1JQPBVa == null && tJ0Ku2NvcgRpSI7lxVT2.AllBaseReactions.Count > 0)
		{
			LwIG1JQPBVa = tJ0Ku2NvcgRpSI7lxVT2.AllBaseReactions.FirstOrDefault((HtColumnBaseReaction r) =>
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				Vector val = new Point(r.X, r.Y) - point_3;
				return val.Length < 0.45;
			});
		}
		if (IVsG1Ry75UN != null && LwIG1JQPBVa != null && IVsG1Ry75UN.ColumnId == LwIG1JQPBVa.ColumnId)
		{
			return;
		}
		double QhCG1Dexb0k = ((IVsG1Ry75UN == null) ? point_2.X : IVsG1Ry75UN.X);
		double kTlG1b0Xjh0 = ((IVsG1Ry75UN != null) ? IVsG1Ry75UN.Y : point_2.Y);
		double oJtG1v5pyaJ = ((LwIG1JQPBVa == null) ? point_3.X : LwIG1JQPBVa.X);
		double iFvG1Betq9A = ((LwIG1JQPBVa == null) ? point_3.Y : LwIG1JQPBVa.Y);
		double num = oJtG1v5pyaJ - QhCG1Dexb0k;
		double num2 = iFvG1Betq9A - kTlG1b0Xjh0;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 0.1))
		{
			return;
		}
		if (IVsG1Ry75UN == null || LwIG1JQPBVa == null || !tJ0Ku2NvcgRpSI7lxVT2.StripFootings.Any((HtStripFootingModel s) =>
		{
			if (s.StartColumnId == IVsG1Ry75UN.ColumnId && s.EndColumnId == LwIG1JQPBVa.ColumnId)
			{
				return true;
			}
			return s.StartColumnId == LwIG1JQPBVa.ColumnId && s.EndColumnId == IVsG1Ry75UN.ColumnId;
		}))
		{
			if (tJ0Ku2NvcgRpSI7lxVT2.StripFootings.Any((HtStripFootingModel s) =>
			{
				if (!(Math.Abs(s.X1 - QhCG1Dexb0k) >= 0.05) && Math.Abs(s.Y1 - kTlG1b0Xjh0) < 0.05 && Math.Abs(s.X2 - oJtG1v5pyaJ) < 0.05 && !(Math.Abs(s.Y2 - iFvG1Betq9A) >= 0.05))
				{
					return true;
				}
				return !(Math.Abs(s.X1 - oJtG1v5pyaJ) >= 0.05) && Math.Abs(s.Y1 - iFvG1Betq9A) < 0.05 && Math.Abs(s.X2 - QhCG1Dexb0k) < 0.05 && Math.Abs(s.Y2 - kTlG1b0Xjh0) < 0.05;
			}))
			{
				if (ViewModel != null)
				{
					ViewModel.StatusMessage = "Da ton tai mong bang tai vi tri nay.";
				}
				return;
			}
			ViewModel?.y1dhwPJkOZZ("Ve mong bang thu cong");
			int num4 = ((tJ0Ku2NvcgRpSI7lxVT2.StripFootings.Count <= 0) ? 1 : (tJ0Ku2NvcgRpSI7lxVT2.StripFootings.Max((HtStripFootingModel b) => b.Id) + 1));
			double beamWidth = ((tJ0Ku2NvcgRpSI7lxVT2.DefaultStripBeamWidth <= 0.0) ? 0.3 : tJ0Ku2NvcgRpSI7lxVT2.DefaultStripBeamWidth);
			double beamHeight = ((tJ0Ku2NvcgRpSI7lxVT2.DefaultStripBeamHeight <= 0.0) ? 0.7 : tJ0Ku2NvcgRpSI7lxVT2.DefaultStripBeamHeight);
			double num5 = ((tJ0Ku2NvcgRpSI7lxVT2.DefaultStripFlangeWidth <= 0.0) ? 1.2 : tJ0Ku2NvcgRpSI7lxVT2.DefaultStripFlangeWidth);
			double flangeThickness = ((tJ0Ku2NvcgRpSI7lxVT2.DefaultStripFlangeThickness <= 0.0) ? 0.3 : tJ0Ku2NvcgRpSI7lxVT2.DefaultStripFlangeThickness);
			string text = ((IVsG1Ry75UN != null && LwIG1JQPBVa != null) ? ("_" + IVsG1Ry75UN.ColumnName + "_" + LwIG1JQPBVa.ColumnName) : $"_{num4}");
			HtStripFootingModel htStripFootingModel = new HtStripFootingModel
			{
				Id = num4,
				Name = "MB" + text,
				StartColumnId = (IVsG1Ry75UN?.ColumnId ?? (num4 * 100 + 1)),
				EndColumnId = (LwIG1JQPBVa?.ColumnId ?? (num4 * 100 + 2)),
				X1 = QhCG1Dexb0k,
				Y1 = kTlG1b0Xjh0,
				X2 = oJtG1v5pyaJ,
				Y2 = iFvG1Betq9A,
				BeamWidth = beamWidth,
				BeamHeight = beamHeight,
				FlangeWidth = num5,
				FlangeThickness = flangeThickness,
				WingLeft = num5 * 0.5,
				WingRight = num5 * 0.5,
				SoilModulusCz = ((tJ0Ku2NvcgRpSI7lxVT2.StripSoilModulusCz <= 0.0) ? 15000.0 : tJ0Ku2NvcgRpSI7lxVT2.StripSoilModulusCz),
				Direction = ((Math.Abs(num) < Math.Abs(num2)) ? "Y" : "X")
			};
			tJ0Ku2NvcgRpSI7lxVT2.StripFootings.Add(htStripFootingModel);
			FoundationDesignCalculator.pLfNqsQhQTE(tJ0Ku2NvcgRpSI7lxVT2);
			tJ0Ku2NvcgRpSI7lxVT2.SelectedStripFooting = htStripFootingModel;
			tJ0Ku2NvcgRpSI7lxVT2.SelectedStripFootings.Clear();
			tJ0Ku2NvcgRpSI7lxVT2.SelectedStripFootings.Add(htStripFootingModel);
			if (ViewModel != null)
			{
				string value = ((IVsG1Ry75UN != null && LwIG1JQPBVa != null) ? $"({IVsG1Ry75UN.ColumnName} - {LwIG1JQPBVa.ColumnName})" : "");
				ViewModel.StatusMessage = $"Da tao Mong bang {htStripFootingModel.Name} {value} (L={num3:F2}m, B={num5:F2}m).";
				ViewModel.lxfhwSHmRO6();
				ViewModel.HasValidResults = false;
			}
		}
		else if (ViewModel != null)
		{
			ViewModel.StatusMessage = $"Da ton tai mong bang giua cot {IVsG1Ry75UN.ColumnName} va {LwIG1JQPBVa.ColumnName}.";
		}
	}

	private static bool lsScP6nBe2m(Point point_2, Point point_3, Point point_4, out Point point_5, out double double_4)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		point_5 = new Point(0.0, 0.0);
		double_4 = 0.0;
		double num = 2.0 * (point_2.X * (point_3.Y - point_4.Y) + point_3.X * (point_4.Y - point_2.Y) + point_4.X * (point_2.Y - point_3.Y));
		if (Math.Abs(num) >= 1E-07)
		{
			double num2 = point_2.X * point_2.X + point_2.Y * point_2.Y;
			double num3 = point_3.X * point_3.X + point_3.Y * point_3.Y;
			double num4 = point_4.X * point_4.X + point_4.Y * point_4.Y;
			double num5 = (num2 * (point_3.Y - point_4.Y) + num3 * (point_4.Y - point_2.Y) + num4 * (point_2.Y - point_3.Y)) / num;
			double num6 = (num2 * (point_4.X - point_3.X) + num3 * (point_2.X - point_4.X) + num4 * (point_3.X - point_2.X)) / num;
			point_5 = new Point(num5, num6);
			double_4 = Math.Sqrt((num5 - point_2.X) * (num5 - point_2.X) + (num6 - point_2.Y) * (num6 - point_2.Y));
			return true;
		}
		return false;
	}

	private void uX5cPrU3SOL(Point point_2, Point point_3, Point point_4, int int_0)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Engine == null)
		{
			return;
		}
		if (int_0 < 3)
		{
			int_0 = 8;
		}
		if (lsScP6nBe2m(point_2, point_4, point_3, out var point_5, out var double_))
		{
			double num = Math.Atan2(point_2.Y - point_5.Y, point_2.X - point_5.X);
			double double_2 = Math.Atan2(point_4.Y - point_5.Y, point_4.X - point_5.X);
			double double_3 = Math.Atan2(point_3.Y - point_5.Y, point_3.X - point_5.X);
			double num2 = XmfcRQB3I8Q(XmfcRQB3I8Q(double_2) - XmfcRQB3I8Q(num));
			double num3 = XmfcRQB3I8Q(XmfcRQB3I8Q(double_3) - XmfcRQB3I8Q(num));
			double num4 = ((!(num2 < num3)) ? (num3 - Math.PI * 2.0) : num3);
			ViewModel.y1dhwPJkOZZ("Ve dam cong");
			List<Point> list = new List<Point>();
			for (int i = 0; i <= int_0; i++)
			{
				if (i == 0)
				{
					list.Add(point_2);
				}
				else if (i != int_0)
				{
					double num5 = (double)i / (double)int_0;
					double num6 = num + num5 * num4;
					list.Add(new Point(point_5.X + double_ * Math.Cos(num6), point_5.Y + double_ * Math.Sin(num6)));
				}
				else
				{
					list.Add(point_3);
				}
			}
			for (int j = 0; j < list.Count - 1; j++)
			{
				AddBeam(list[j], list[j + 1], suppressUndo: true);
			}
			double value = Math.Abs(double_ * num4);
			ViewModel.StatusMessage = $"Da tao Dam cong gom {int_0} phan doan (R={double_:F2}m, L={value:F2}m)";
		}
		else
		{
			AddBeam(point_2, point_3);
		}
	}

	private void sSMcPXXwjO3(Point point_2, Point point_3, Point point_4, int int_0)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Engine == null)
		{
			return;
		}
		if (int_0 < 6)
		{
			int_0 = 16;
		}
		if (lsScP6nBe2m(point_2, point_4, point_3, out var point_5, out var double_))
		{
			double num = Math.Atan2(point_2.Y - point_5.Y, point_2.X - point_5.X);
			double double_2 = Math.Atan2(point_4.Y - point_5.Y, point_4.X - point_5.X);
			double double_3 = Math.Atan2(point_3.Y - point_5.Y, point_3.X - point_5.X);
			double num2 = FaxcR6R20vm(FaxcR6R20vm(double_2) - FaxcR6R20vm(num));
			double num3 = FaxcR6R20vm(FaxcR6R20vm(double_3) - FaxcR6R20vm(num));
			double num4 = ((!(num2 < num3)) ? (num3 - Math.PI * 2.0) : num3);
			List<Point> list = new List<Point>();
			for (int i = 0; i <= int_0; i++)
			{
				if (i == 0)
				{
					list.Add(point_2);
					continue;
				}
				if (i == int_0)
				{
					list.Add(point_3);
					continue;
				}
				double num5 = (double)i / (double)int_0;
				double num6 = num + num5 * num4;
				list.Add(new Point(point_5.X + double_ * Math.Cos(num6), point_5.Y + double_ * Math.Sin(num6)));
			}
			MNTcPfLuEUm(list);
			ViewModel.StatusMessage = $"Da tao San cong bien tron (R={double_:F2}m, {list.Count} dinh)";
		}
		else
		{
			ViewModel.StatusMessage = "3 diem thang hang, khong the tao san cong.";
		}
	}

	private void KaCcP0PIFWa(Point point_2, Point point_3, int int_0)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Engine == null)
		{
			return;
		}
		if (int_0 < 12)
		{
			int_0 = 24;
		}
		double num = point_3.X - point_2.X;
		double num2 = point_3.Y - point_2.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.1)
		{
			List<Point> list = new List<Point>();
			for (int i = 0; i < int_0; i++)
			{
				double num4 = Math.PI * 2.0 * (double)i / (double)int_0;
				list.Add(new Point(point_2.X + num3 * Math.Cos(num4), point_2.Y + num3 * Math.Sin(num4)));
			}
			MNTcPfLuEUm(list);
			ViewModel.StatusMessage = $"Da tao San tron (R={num3:F2}m, {int_0} dinh)";
		}
	}

	private void RX6cP2Va9u5(Point point_2)
	{
		if (ViewModel?.Engine == null)
		{
			return;
		}
		HtFemEngine engine = ViewModel.Engine;
		int activeStory = ViewModel.ActiveStory;
		bool num = ViewModel.QuickColumnStoryRange?.Contains("All") ?? false;
		bool flag = num;
		int num2 = (num ? 1 : activeStory);
		int num3 = ((!flag) ? activeStory : ((engine.Levels.Count <= 0) ? 1 : engine.Levels.Max((HtLevel l) => l.StoryIndex)));
		if (num3 < num2)
		{
			num3 = num2;
		}
		if (!mlxcR4VhY5S)
		{
			ViewModel.y1dhwPJkOZZ("Dat cot");
		}
		HtSectionCatalogItem htSectionCatalogItem = ViewModel.Is8NdyUSihO("Column");
		if (htSectionCatalogItem == null)
		{
			return;
		}
		string displayWithMaterial = htSectionCatalogItem.DisplayWithMaterial;
		double quickColumnRotation = ViewModel.QuickColumnRotation;
		int num4 = 0;
		HtColumn htColumn = null;
		string text = string.Empty;
		for (int num5 = num2; num5 <= num3; num5++)
		{
			FemModelEditResult femModelEditResult = FemModelEditHelper.mqMNyhOXkpl(engine, point_2.X, point_2.Y, num5, htSectionCatalogItem, quickColumnRotation);
			if (femModelEditResult.Columns.Count == 0)
			{
				if (femModelEditResult.Errors.Count > 0)
				{
					text = femModelEditResult.Errors[0];
				}
			}
			else
			{
				htColumn = femModelEditResult.Columns[0];
				num4++;
			}
		}
		if (num4 > 0 && htColumn != null)
		{
			ViewModel.StatusMessage = ((!flag) ? $"Da tao Cot {htColumn.Name} ({displayWithMaterial}, {quickColumnRotation:F1}°) tai ({point_2.X:F2}, {point_2.Y:F2})" : $"Da tao {num4} cot ({displayWithMaterial}, {quickColumnRotation:F1}°) xuyen suot cac tang tu ({point_2.X:F2}, {point_2.Y:F2})");
			ViewModel.SelectedColumn = htColumn;
		}
		else
		{
			ViewModel.StatusMessage = ((text.Length <= 0) ? $"Cot tai vi tri ({point_2.X:F2}, {point_2.Y:F2}) da ton tai." : text);
		}
	}

	private void MNTcPfLuEUm(List<Point> list_1)
	{
		if (ViewModel?.Engine != null && list_1.Count >= 3)
		{
			HtFemEngine engine = ViewModel.Engine;
			int activeStory = ViewModel.ActiveStory;
			HtSectionCatalogItem htSectionCatalogItem = FemMaterialLibrary.aLmNISU3BSZ(engine, ViewModel.SlabThickness * 1000.0, ViewModel.SelectedSlabMaterial?.Name);
			ViewModel.y1dhwPJkOZZ("Ve san");
			FemModelEditResult femModelEditResult = FemModelEditHelper.q9YNyQqpJMp(engine, list_1.Select((Point pt) => new HtVec(pt.X, pt.Y)).ToList(), activeStory, htSectionCatalogItem);
			if (femModelEditResult.Slabs.Count != 0)
			{
				HtSlab htSlab = femModelEditResult.Slabs[0];
				ViewModel.StatusMessage = $"Da tao Ban San {htSlab.Name} ({list_1.Count} dinh, {htSectionCatalogItem.DisplayWithMaterial})";
				ViewModel.SelectedSlab = htSlab;
			}
			else if (!string.IsNullOrEmpty(femModelEditResult.Message))
			{
				ViewModel.StatusMessage = femModelEditResult.Message;
			}
		}
	}

	private void yTKcPIyX0EM(Point point_2, Point point_3)
	{
		if (ViewModel?.Engine == null)
		{
			return;
		}
		double LgNG16GFpWK = Math.Min(point_2.X, point_3.X);
		double TPkG1rrTU2H = Math.Max(point_2.X, point_3.X);
		double JSQG1XGo9f4 = Math.Min(point_2.Y, point_3.Y);
		double VO1G10XGGRd = Math.Max(point_2.Y, point_3.Y);
		if (!(Math.Abs(TPkG1rrTU2H - LgNG16GFpWK) < 0.05) && !(Math.Abs(VO1G10XGGRd - JSQG1XGo9f4) < 0.05))
		{
			ViewModel.y1dhwPJkOZZ("Ve lo mo san");
			HtFemEngine engine = ViewModel.Engine;
			int kB6G1QbsppY = ViewModel.ActiveStory;
			double num = engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == kB6G1QbsppY)?.Elevation ?? ((double)kB6G1QbsppY * 3.42);
			HtSlab nqrG120CVHs = engine.Slabs.FirstOrDefault((HtSlab s) =>
			{
				if (s.Story != kB6G1QbsppY)
				{
					return false;
				}
				if (s.Boundary.Count >= 3 && ljfcZWxbgHa((LgNG16GFpWK + TPkG1rrTU2H) / 2.0, (JSQG1XGo9f4 + VO1G10XGGRd) / 2.0, s.Boundary))
				{
					return true;
				}
				return LgNG16GFpWK >= s.X1 - 0.05 && TPkG1rrTU2H <= s.X2 + 0.05 && !(JSQG1XGo9f4 < s.Y1 - 0.05) && VO1G10XGGRd <= s.Y2 + 0.05;
			});
			double z = ((nqrG120CVHs != null && nqrG120CVHs.Boundary.Count > 0 && nqrG120CVHs.Boundary.Any((HtVec v) => Math.Abs(v.Z) > 0.0001)) ? nqrG120CVHs.Boundary.Average((HtVec v) => v.Z) : num);
			List<HtVec> list = new List<HtVec>
			{
				new HtVec(LgNG16GFpWK, JSQG1XGo9f4, z),
				new HtVec(TPkG1rrTU2H, JSQG1XGo9f4, z),
				new HtVec(TPkG1rrTU2H, VO1G10XGGRd, z),
				new HtVec(LgNG16GFpWK, VO1G10XGGRd, z)
			};
			if (nqrG120CVHs != null)
			{
				nqrG120CVHs.Holes.Add(list);
				nqrG120CVHs.HasOpening = true;
				if (engine.FemModel != null)
				{
					engine.FemModel.Panels.FirstOrDefault((FemPanel p) => p.Id == nqrG120CVHs.Id)?.Ux9NSfne4ph.Add(list);
				}
				ViewModel.StatusMessage = $"Da tao Lo Mo ({TPkG1rrTU2H - LgNG16GFpWK:F2}m x {VO1G10XGGRd - JSQG1XGo9f4:F2}m) tren San {nqrG120CVHs.Name}";
			}
			else
			{
				int num2 = ((engine.Slabs.Count <= 0) ? 1 : (engine.Slabs.Max((HtSlab s) => s.Id) + 1));
				HtSlab item = new HtSlab
				{
					Id = num2,
					Name = $"OP{num2}",
					Story = kB6G1QbsppY,
					Thickness = 0.0,
					HasOpening = true,
					X1 = LgNG16GFpWK,
					X2 = TPkG1rrTU2H,
					Y1 = JSQG1XGo9f4,
					Y2 = VO1G10XGGRd,
					Boundary = list
				};
				engine.Slabs.Add(item);
				ViewModel.StatusMessage = $"Da tao Lo Mo ({TPkG1rrTU2H - LgNG16GFpWK:F2}m x {VO1G10XGGRd - JSQG1XGo9f4:F2}m)";
			}
			ViewModel.lxfhwSHmRO6();
			ViewModel.HasValidResults = false;
		}
		else if (ViewModel != null)
		{
			ViewModel.StatusMessage = "Kich thuoc lo mo qua nho (< 0.05m), da bo qua.";
		}
	}

	private void sw2cPyKOQjl(Point point_2)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Engine == null)
		{
			return;
		}
		HtFemEngine engine = ViewModel.Engine;
		HtGridLine UpQG1I80L49 = null;
		double num = double.MaxValue;
		foreach (HtGridLine grid in engine.Grids)
		{
			if (kDtcPhSNJFy(point_2.X, point_2.Y, grid.X1, grid.Y1, grid.X2, grid.Y2, out var double_, out var double_2))
			{
				double num2 = Math.Sqrt(Math.Pow(point_2.X - double_, 2.0) + Math.Pow(point_2.Y - double_2, 2.0));
				if (num2 < num)
				{
					num = num2;
					UpQG1I80L49 = grid;
				}
			}
		}
		if (UpQG1I80L49 == null || !(num < 1.0))
		{
			return;
		}
		List<Point> list = new List<Point>
		{
			new Point(UpQG1I80L49.X1, UpQG1I80L49.Y1),
			new Point(UpQG1I80L49.X2, UpQG1I80L49.Y2)
		};
		foreach (HtGridLine grid2 in engine.Grids)
		{
			if (grid2 != UpQG1I80L49 && j4CcPGQkqnU(UpQG1I80L49.X1, UpQG1I80L49.Y1, UpQG1I80L49.X2, UpQG1I80L49.Y2, grid2.X1, grid2.Y1, grid2.X2, grid2.Y2, out var double_3, out var double_4))
			{
				list.Add(new Point(double_3, double_4));
			}
		}
		list = (from val in list.Distinct()
			orderby Math.Pow(val.X - UpQG1I80L49.X1, 2.0) + Math.Pow(val.Y - UpQG1I80L49.Y1, 2.0)
			select val).ToList();
		for (int num3 = 0; num3 < list.Count - 1; num3++)
		{
			Point p = list[num3];
			Point p2 = list[num3 + 1];
			if (kDtcPhSNJFy(point_2.X, point_2.Y, p.X, p.Y, p2.X, p2.Y, out var _, out var _))
			{
				AddBeam(p, p2);
				break;
			}
		}
	}

	private void iVxcPSbmJYu(Point point_2)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Engine != null)
		{
			HtFemEngine engine = ViewModel.Engine;
			List<HtGridLine> source = (from g in engine.Grids
				where Math.Abs(g.X1 - g.X2) < 0.001
				orderby g.X1
				select g).ToList();
			List<HtGridLine> source2 = (from g in engine.Grids
				where Math.Abs(g.Y1 - g.Y2) < 0.001
				orderby g.Y1
				select g).ToList();
			HtGridLine htGridLine = source.LastOrDefault((HtGridLine g) => g.X1 <= point_2.X);
			HtGridLine htGridLine2 = source.FirstOrDefault((HtGridLine g) => g.X1 > point_2.X);
			HtGridLine htGridLine3 = source2.LastOrDefault((HtGridLine g) => g.Y1 <= point_2.Y);
			HtGridLine htGridLine4 = source2.FirstOrDefault((HtGridLine g) => g.Y1 > point_2.Y);
			if (htGridLine != null && htGridLine2 != null && htGridLine3 != null && htGridLine4 != null)
			{
				List<Point> list_ = new List<Point>
				{
					new Point(htGridLine.X1, htGridLine3.Y1),
					new Point(htGridLine2.X1, htGridLine3.Y1),
					new Point(htGridLine2.X1, htGridLine4.Y1),
					new Point(htGridLine.X1, htGridLine4.Y1)
				};
				MNTcPfLuEUm(list_);
			}
		}
	}

	private void hS8cPWSRYon(Point point_2)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Engine != null)
		{
			HtFemEngine engine = ViewModel.Engine;
			int ypWG11g8j0T = ViewModel.ActiveStory;
			HtColumn htColumn = engine.Columns.FirstOrDefault((HtColumn c) => c.Story == ypWG11g8j0T && c.NTop != null && Math.Sqrt(Math.Pow(c.NTop.X - point_2.X, 2.0) + Math.Pow(c.NTop.Y - point_2.Y, 2.0)) < 0.35);
			if (htColumn != null)
			{
				ViewModel.StatusMessage = "Da gan Goi Tua cho Cot " + htColumn.Name;
			}
		}
	}

	private void o3ecP8JKL3H(Point point_2)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel?.Engine != null)
		{
			HtFemEngine engine = ViewModel.Engine;
			int BqXG1qdGNcL = ViewModel.ActiveStory;
			HtBeam htBeam = engine.Beams.FirstOrDefault((HtBeam b) => b.Story == BqXG1qdGNcL && b.N1 != null && b.N2 != null && kDtcPhSNJFy(point_2.X, point_2.Y, b.N1.X, b.N1.Y, b.N2.X, b.N2.Y, out var _, out var _));
			if (htBeam != null)
			{
				ViewModel.StatusMessage = "Da thay doi Lien Ket Khop (Release) cho Dam " + htBeam.Name;
			}
		}
	}

	private void o1ecP5ps9kF(DrawingContext drawingContext_0)
	{
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		if (tsKcRALKHDA == null)
		{
			return;
		}
		Point screenPt = tsKcRALKHDA.ScreenPt;
		switch (tsKcRALKHDA.Type)
		{
		case HtSnapType.Perpendicular:
		{
			Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(192, 132, 252)), 1.75);
			drawingContext_0.DrawLine(pen, new Point(screenPt.X - 5.0, screenPt.Y - 5.0), new Point(screenPt.X + 5.0, screenPt.Y - 5.0));
			drawingContext_0.DrawLine(pen, new Point(screenPt.X - 5.0, screenPt.Y - 5.0), new Point(screenPt.X - 5.0, screenPt.Y + 5.0));
			break;
		}
		case HtSnapType.Nearest:
		{
			Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.5);
			StreamGeometry streamGeometry2 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(new Point(screenPt.X - 5.0, screenPt.Y - 5.0), isFilled: false, isClosed: true);
				streamGeometryContext2.LineTo(new Point(screenPt.X + 5.0, screenPt.Y + 5.0), isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(new Point(screenPt.X - 5.0, screenPt.Y + 5.0), isStroked: true, isSmoothJoin: false);
				streamGeometryContext2.LineTo(new Point(screenPt.X + 5.0, screenPt.Y - 5.0), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry2).Freeze();
			drawingContext_0.DrawGeometry(Brushes.Transparent, pen, streamGeometry2);
			break;
		}
		case HtSnapType.GridIntersection:
		case HtSnapType.BeamIntersection:
		{
			Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.75);
			drawingContext_0.DrawLine(pen, new Point(screenPt.X - 6.0, screenPt.Y - 6.0), new Point(screenPt.X + 6.0, screenPt.Y + 6.0));
			drawingContext_0.DrawLine(pen, new Point(screenPt.X - 6.0, screenPt.Y + 6.0), new Point(screenPt.X + 6.0, screenPt.Y - 6.0));
			break;
		}
		case HtSnapType.Midpoint:
		{
			Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(34, 197, 94)), 1.75);
			StreamGeometry streamGeometry3 = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
			{
				streamGeometryContext3.BeginFigure(new Point(screenPt.X, screenPt.Y - 6.0), isFilled: false, isClosed: true);
				streamGeometryContext3.LineTo(new Point(screenPt.X - 6.0, screenPt.Y + 5.0), isStroked: true, isSmoothJoin: false);
				streamGeometryContext3.LineTo(new Point(screenPt.X + 6.0, screenPt.Y + 5.0), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry3).Freeze();
			drawingContext_0.DrawGeometry(Brushes.Transparent, pen, streamGeometry3);
			break;
		}
		case HtSnapType.GridLine:
		{
			Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.75);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(new Point(screenPt.X, screenPt.Y - 6.0), isFilled: false, isClosed: true);
				streamGeometryContext.LineTo(new Point(screenPt.X + 6.0, screenPt.Y), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(new Point(screenPt.X, screenPt.Y + 6.0), isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(new Point(screenPt.X - 6.0, screenPt.Y), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(Brushes.Transparent, pen, streamGeometry);
			break;
		}
		case HtSnapType.Ortho:
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(56, 189, 248)), null, screenPt, 3.0, 3.0);
			break;
		case HtSnapType.ColumnCenter:
		{
			Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(251, 113, 133)), 1.75);
			drawingContext_0.DrawEllipse(Brushes.Transparent, pen, screenPt, 6.0, 6.0);
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(251, 113, 133)), null, screenPt, 2.0, 2.0);
			break;
		}
		case HtSnapType.Endpoint:
		{
			Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.75);
			drawingContext_0.DrawRectangle(Brushes.Transparent, pen, new Rect(screenPt.X - 5.0, screenPt.Y - 5.0, 10.0, 10.0));
			break;
		}
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 3);
		defaultInterpolatedStringHandler.AppendFormatted(tsKcRALKHDA.Description);
		defaultInterpolatedStringHandler.AppendLiteral(" (");
		Point modelPt = tsKcRALKHDA.ModelPt;
		defaultInterpolatedStringHandler.AppendFormatted(modelPt.X, "F2");
		defaultInterpolatedStringHandler.AppendLiteral(", ");
		modelPt = tsKcRALKHDA.ModelPt;
		defaultInterpolatedStringHandler.AppendFormatted(modelPt.Y, "F2");
		defaultInterpolatedStringHandler.AppendLiteral(")");
		FormattedText formattedText = new FormattedText(defaultInterpolatedStringHandler.ToStringAndClear(), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, Brushes.White, 1.0);
		Point origin = new Point(screenPt.X + 14.0, screenPt.Y + 12.0);
		drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin.X - 4.0, origin.Y - 2.0, formattedText.Width + 8.0, formattedText.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.0), radiusX: 3.0, radiusY: 3.0);
		drawingContext_0.DrawText(formattedText, origin);
	}

	private void WptcPu7Hn5r(DrawingContext drawingContext_0)
	{
		//IL_12d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_12dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef2: Unknown result type (might be due to invalid IL or missing references)
		//IL_135e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1106: Unknown result type (might be due to invalid IL or missing references)
		//IL_1145: Unknown result type (might be due to invalid IL or missing references)
		//IL_1161: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b96: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_150e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1513: Unknown result type (might be due to invalid IL or missing references)
		//IL_1521: Unknown result type (might be due to invalid IL or missing references)
		//IL_1526: Unknown result type (might be due to invalid IL or missing references)
		//IL_152e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1533: Unknown result type (might be due to invalid IL or missing references)
		//IL_11eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1203: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0daf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1543: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1548: Unknown result type (might be due to invalid IL or missing references)
		//IL_154d: Unknown result type (might be due to invalid IL or missing references)
		//IL_154f: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_162c: Unknown result type (might be due to invalid IL or missing references)
		//IL_166b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1687: Unknown result type (might be due to invalid IL or missing references)
		//IL_1906: Unknown result type (might be due to invalid IL or missing references)
		//IL_190b: Unknown result type (might be due to invalid IL or missing references)
		//IL_192f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1934: Unknown result type (might be due to invalid IL or missing references)
		//IL_1982: Unknown result type (might be due to invalid IL or missing references)
		//IL_1990: Unknown result type (might be due to invalid IL or missing references)
		//IL_1992: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1afc: Unknown result type (might be due to invalid IL or missing references)
		//IL_142a: Unknown result type (might be due to invalid IL or missing references)
		//IL_142f: Unknown result type (might be due to invalid IL or missing references)
		//IL_143d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1442: Unknown result type (might be due to invalid IL or missing references)
		//IL_144a: Unknown result type (might be due to invalid IL or missing references)
		//IL_144f: Unknown result type (might be due to invalid IL or missing references)
		//IL_145a: Unknown result type (might be due to invalid IL or missing references)
		//IL_147c: Unknown result type (might be due to invalid IL or missing references)
		//IL_149e: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_16cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_170d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1714: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_183d: Unknown result type (might be due to invalid IL or missing references)
		//IL_186d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1889: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_14fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		string activeTool = ViewModel.ActiveTool;
		if (mlxcR4VhY5S && Mq1cRohIKee.HasValue)
		{
			Point value = Mq1cRohIKee.Value;
			Point val = sU1cRkcOJPM;
			Rect rectangle = new Rect(value, val);
			bool flag = val.X >= value.X;
			Color color = ((!flag) ? Color.FromRgb(34, 197, 94) : Color.FromRgb(56, 189, 248));
			Color color2 = (flag ? Color.FromArgb(35, 56, 189, 248) : Color.FromArgb(35, 34, 197, 94));
			Pen pen = new Pen(new SolidColorBrush(color), 1.5);
			if (!flag)
			{
				pen.DashStyle = DashStyles.Dash;
			}
			drawingContext_0.DrawRectangle(new SolidColorBrush(color2), pen, rectangle);
			string textToFormat = (flag ? "Window (Gom tron)" : "Crossing (Giao cat)");
			if (ViewModel.IsColumnSweepGridsMode)
			{
				textToFormat = "Quet luoi dat Cot";
			}
			else if (ViewModel.IsBeamSweepGridsMode)
			{
				textToFormat = "Quet luoi dat Dam";
			}
			FormattedText formattedText = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, Brushes.White, 1.0);
			Point origin = new Point(rectangle.X + 6.0, rectangle.Y - formattedText.Height - 6.0);
			if (origin.Y < 4.0)
			{
				origin.Y = rectangle.Y + 6.0;
			}
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin.X - 3.0, origin.Y - 2.0, formattedText.Width + 6.0, formattedText.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(210, 15, 23, 42)), pen: new Pen(new SolidColorBrush(color), 0.8), radiusX: 3.0, radiusY: 3.0);
			drawingContext_0.DrawText(formattedText, origin);
		}
		if (Ex7cRFULvMe.HasValue)
		{
			HTAnalysisViewModel viewModel = ViewModel;
			if ((viewModel == null || !viewModel.IsSlabOpeningMode) && activeTool != "drawOpening")
			{
				if (activeTool == "drawSlab")
				{
					HTAnalysisViewModel viewModel2 = ViewModel;
					if (viewModel2 == null || !viewModel2.IsSlabPolygonMode)
					{
						goto IL_0b55;
					}
				}
				HTAnalysisViewModel viewModel3 = ViewModel;
				if (viewModel3 != null && viewModel3.IsSlabToolActive && ViewModel.IsSlab2CornerRectMode)
				{
					goto IL_0b55;
				}
			}
		}
		goto IL_0a8d;
		IL_0a8d:
		if (activeTool == "quickColumn")
		{
			if (!IsMouseOver)
			{
				return;
			}
			Point val2 = tsKcRALKHDA?.ScreenPt ?? QlncRakvqtW;
			double num = 0.22;
			double num2 = 0.35;
			string text = ViewModel.SelectedColumnSection ?? string.Empty;
			if (ViewModel.Engine != null && FemMaterialLibrary.Ov2NI70eE4Q(ViewModel.Engine, text, out var double_, out var double_2))
			{
				num = double_;
				num2 = double_2;
			}
			double num3 = num * QuVcRyaqDjK;
			double num4 = num2 * QuVcRyaqDjK;
			double quickColumnRotation = ViewModel.QuickColumnRotation;
			Rect rectangle2 = new Rect(val2.X - num3 / 2.0, val2.Y - num4 / 2.0, num3, num4);
			Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.5)
			{
				DashStyle = DashStyles.Dash
			};
			Brush brush = new SolidColorBrush(Color.FromArgb(45, 56, 189, 248));
			bool flag2 = Math.Abs(quickColumnRotation) > 0.001;
			if (flag2)
			{
				drawingContext_0.PushTransform(new RotateTransform(quickColumnRotation, val2.X, val2.Y));
			}
			drawingContext_0.DrawRectangle(brush, pen2, rectangle2);
			drawingContext_0.DrawLine(pen2, rectangle2.TopLeft, rectangle2.BottomRight);
			drawingContext_0.DrawLine(pen2, rectangle2.BottomLeft, rectangle2.TopRight);
			if (flag2)
			{
				drawingContext_0.Pop();
			}
			FormattedText formattedText2 = new FormattedText($"Column: {text} (∠ {quickColumnRotation:F1}°)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, Brushes.White, 1.0);
			double num5 = Math.Max(8.0, Math.Min(ActualWidth - formattedText2.Width - 12.0, val2.X - formattedText2.Width / 2.0));
			double num6 = val2.Y + Math.Max(num3, num4) / 2.0 + 8.0;
			if (!(num6 + formattedText2.Height + 4.0 <= ActualHeight))
			{
				num6 = val2.Y - Math.Max(num3, num4) / 2.0 - formattedText2.Height - 12.0;
			}
			Point origin2 = new Point(num5, num6);
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin2.X - 4.0, origin2.Y - 2.0, formattedText2.Width + 8.0, formattedText2.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.0), radiusX: 3.0, radiusY: 3.0);
			drawingContext_0.DrawText(formattedText2, origin2);
		}
		if (activeTool == "drawOpening")
		{
			goto IL_0aaf;
		}
		HTAnalysisViewModel viewModel4 = ViewModel;
		if (viewModel4 != null && viewModel4.IsSlabToolActive)
		{
			HTAnalysisViewModel viewModel5 = ViewModel;
			if (viewModel5 != null && viewModel5.IsSlabOpeningMode)
			{
				goto IL_0aaf;
			}
		}
		goto IL_0ac0;
		IL_0ac1:
		int num7;
		bool flag3 = (byte)num7 != 0;
		if (!Ex7cRFULvMe.HasValue)
		{
			goto IL_000c;
		}
		if (!((activeTool == "drawBeam" || activeTool == "drawWall") | flag3) && !(activeTool == "drawTieBeam"))
		{
			HTAnalysisViewModel viewModel6 = ViewModel;
			if (viewModel6 == null || !viewModel6.IsDrawingTieBeam)
			{
				goto IL_000c;
			}
		}
		Point val3 = Ex7cRFULvMe.Value;
		double x = val3.X;
		val3 = Ex7cRFULvMe.Value;
		Point val4 = MSIcZwI8Jmu(x, val3.Y);
		Point val5 = tsKcRALKHDA?.ScreenPt ?? QlncRakvqtW;
		double num8;
		double num9;
		if (tsKcRALKHDA == null)
		{
			(num8, num9) = BvGcZQsTiyP(QlncRakvqtW);
		}
		else
		{
			val3 = tsKcRALKHDA.ModelPt;
			double x2 = val3.X;
			val3 = tsKcRALKHDA.ModelPt;
			double y = val3.Y;
			num9 = y;
			num8 = x2;
		}
		double num10 = num8;
		val3 = Ex7cRFULvMe.Value;
		double num11 = num10 - val3.X;
		double num12 = num9;
		val3 = Ex7cRFULvMe.Value;
		double num13 = num12 - val3.Y;
		double value2 = Math.Sqrt(num11 * num11 + num13 * num13);
		double num14 = Math.Atan2(num13, num11) * 180.0 / Math.PI;
		if (!(num14 >= 0.0))
		{
			num14 += 360.0;
		}
		Color color5;
		if (!(activeTool == "drawTieBeam"))
		{
			HTAnalysisViewModel viewModel7 = ViewModel;
			if ((viewModel7 == null || !viewModel7.IsDrawingTieBeam) && (ViewModel == null || (!ViewModel.IsModule8Foundation && !ViewModel.IsModule9StripFooting && !ViewModel.IsDockTabFoundationActive)))
			{
				Color color4;
				if (!flag3)
				{
					Color color3;
					if (activeTool == "drawBeam")
					{
						color3 = Color.FromRgb(56, 189, 248);
					}
					else
					{
						color3 = ((!(activeTool == "drawWall")) ? Color.FromRgb(56, 189, 248) : Color.FromRgb(96, 165, 250));
					}
					color4 = color3;
				}
				else
				{
					color4 = Color.FromRgb(251, 146, 60);
				}
				color5 = color4;
				goto IL_0432;
			}
		}
		color5 = Color.FromRgb(245, 158, 11);
		goto IL_0432;
		IL_0b55:
		val3 = Ex7cRFULvMe.Value;
		double x3 = val3.X;
		val3 = Ex7cRFULvMe.Value;
		Point val6 = MSIcZwI8Jmu(x3, val3.Y);
		Point val7 = tsKcRALKHDA?.ScreenPt ?? QlncRakvqtW;
		double num15;
		double num16;
		if (tsKcRALKHDA == null)
		{
			(num15, num16) = BvGcZQsTiyP(QlncRakvqtW);
		}
		else
		{
			val3 = tsKcRALKHDA.ModelPt;
			double x4 = val3.X;
			val3 = tsKcRALKHDA.ModelPt;
			double y = val3.Y;
			num16 = y;
			num15 = x4;
		}
		double num17 = num15;
		val3 = Ex7cRFULvMe.Value;
		double value3 = Math.Abs(num17 - val3.X);
		double num18 = num16;
		val3 = Ex7cRFULvMe.Value;
		double value4 = Math.Abs(num18 - val3.Y);
		Rect rectangle3 = new Rect(val6, val7);
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.75)
		{
			DashStyle = DashStyles.Dash
		};
		drawingContext_0.DrawRectangle(new SolidColorBrush(Color.FromArgb(40, 56, 189, 248)), pen3, rectangle3);
		FormattedText formattedText3 = new FormattedText($"Slab Rect: {value3:F2}m × {value4:F2}m (t={ViewModel.SlabThickness * 1000.0:F0}mm)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.0, Brushes.White, 1.0);
		Point origin3 = new Point((val6.X + val7.X) / 2.0 - formattedText3.Width / 2.0, Math.Min(val6.Y, val7.Y) - 20.0);
		drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin3.X - 4.0, origin3.Y - 2.0, formattedText3.Width + 8.0, formattedText3.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.0), radiusX: 3.0, radiusY: 3.0);
		drawingContext_0.DrawText(formattedText3, origin3);
		goto IL_0a8d;
		IL_000c:
		if (rJ0cRdD3bwW.HasValue)
		{
			double num19;
			double num20;
			if (tsKcRALKHDA == null)
			{
				(num19, num20) = BvGcZQsTiyP(QlncRakvqtW);
			}
			else
			{
				val3 = tsKcRALKHDA.ModelPt;
				double x5 = val3.X;
				val3 = tsKcRALKHDA.ModelPt;
				double y = val3.Y;
				num20 = y;
				num19 = x5;
			}
			Point point_ = new Point(num19, num20);
			Point val8 = MSIcZwI8Jmu(num19, num20);
			val3 = rJ0cRdD3bwW.Value;
			double x6 = val3.X;
			val3 = rJ0cRdD3bwW.Value;
			Point val9 = MSIcZwI8Jmu(x6, val3.Y);
			bool flag4 = ViewModel?.IsBeamArcMode ?? false;
			bool flag5 = ViewModel?.IsSlabArcMode ?? false;
			bool flag6 = ViewModel?.IsSlabCircleMode ?? false;
			Color color6 = (flag4 ? Color.FromRgb(56, 189, 248) : Color.FromRgb(52, 211, 153));
			Pen pen4 = new Pen(new SolidColorBrush(color6), 1.75)
			{
				DashStyle = DashStyles.Dash
			};
			if (!flag6)
			{
				if (!QS4cRpv5mUW.HasValue)
				{
					drawingContext_0.DrawLine(pen4, val9, val8);
					drawingContext_0.DrawEllipse(new SolidColorBrush(color6), null, val9, 3.5, 3.5);
					drawingContext_0.DrawEllipse(new SolidColorBrush(color6), null, val8, 3.5, 3.5);
					double x7 = point_.X;
					val3 = rJ0cRdD3bwW.Value;
					double num21 = Math.Pow(x7 - val3.X, 2.0);
					double y2 = point_.Y;
					val3 = rJ0cRdD3bwW.Value;
					double value5 = Math.Sqrt(num21 + Math.Pow(y2 - val3.Y, 2.0));
					FormattedText formattedText4 = new FormattedText((!flag4) ? $"Arc Slab: Click diem cuoi bien cong P2 (L = {value5:F2}m)" : $"Arc Beam: Click diem cuoi P2 (L = {value5:F2}m)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.0, Brushes.White, 1.0);
					Point origin4 = new Point(val8.X + 12.0, val8.Y - 22.0);
					drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin4.X - 4.0, origin4.Y - 2.0, formattedText4.Width + 8.0, formattedText4.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(color6), 1.0), radiusX: 3.0, radiusY: 3.0);
					drawingContext_0.DrawText(formattedText4, origin4);
				}
				else
				{
					val3 = QS4cRpv5mUW.Value;
					double x8 = val3.X;
					val3 = QS4cRpv5mUW.Value;
					Point val10 = MSIcZwI8Jmu(x8, val3.Y);
					drawingContext_0.DrawEllipse(new SolidColorBrush(color6), null, val9, 3.5, 3.5);
					drawingContext_0.DrawEllipse(new SolidColorBrush(color6), null, val10, 3.5, 3.5);
					drawingContext_0.DrawEllipse(new SolidColorBrush(color6), null, val8, 3.5, 3.5);
					if (!lsScP6nBe2m(rJ0cRdD3bwW.Value, point_, QS4cRpv5mUW.Value, out var point_2, out var double_3) || double_3 <= 0.05)
					{
						drawingContext_0.DrawLine(pen4, val9, val8);
						drawingContext_0.DrawLine(pen4, val8, val10);
					}
					else
					{
						val3 = rJ0cRdD3bwW.Value;
						double y3 = val3.Y - point_2.Y;
						val3 = rJ0cRdD3bwW.Value;
						double num22 = Math.Atan2(y3, val3.X - point_2.X);
						double double_4 = Math.Atan2(point_.Y - point_2.Y, point_.X - point_2.X);
						val3 = QS4cRpv5mUW.Value;
						double y4 = val3.Y - point_2.Y;
						val3 = QS4cRpv5mUW.Value;
						double double_5 = Math.Atan2(y4, val3.X - point_2.X);
						double num23 = xsccRrFBD8r(xsccRrFBD8r(double_4) - xsccRrFBD8r(num22));
						double num24 = xsccRrFBD8r(xsccRrFBD8r(double_5) - xsccRrFBD8r(num22));
						double num25 = ((!(num23 < num24)) ? (num24 - Math.PI * 2.0) : num24);
						int num26 = 24;
						StreamGeometry streamGeometry = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
						{
							streamGeometryContext.BeginFigure(val9, flag5, flag5);
							for (int i = 1; i <= num26; i++)
							{
								double num27 = (double)i / (double)num26;
								double num28 = num22 + num27 * num25;
								Point val11 = new Point(point_2.X + double_3 * Math.Cos(num28), point_2.Y + double_3 * Math.Sin(num28));
								streamGeometryContext.LineTo(MSIcZwI8Jmu(val11.X, val11.Y), isStroked: true, isSmoothJoin: false);
							}
						}
						((Freezable)streamGeometry).Freeze();
						Brush brush2 = ((!flag5) ? null : new SolidColorBrush(Color.FromArgb(35, color6.R, color6.G, color6.B)));
						drawingContext_0.DrawGeometry(brush2, pen4, streamGeometry);
						double value6 = Math.Abs(double_3 * num25);
						int value7 = ((!flag4) ? (ViewModel?.ArcSlabSegments ?? 16) : (ViewModel?.ArcBeamSegments ?? 8));
						FormattedText formattedText5 = new FormattedText($"Arc: R = {double_3:F2}m, L = {value6:F2}m ({value7} doan) — Click chot cung", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.0, Brushes.White, 1.0);
						Point origin5 = new Point(val8.X + 12.0, val8.Y - 22.0);
						drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin5.X - 4.0, origin5.Y - 2.0, formattedText5.Width + 8.0, formattedText5.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(color6), 1.0), radiusX: 3.0, radiusY: 3.0);
						drawingContext_0.DrawText(formattedText5, origin5);
					}
				}
			}
			else
			{
				double x9 = point_.X;
				val3 = rJ0cRdD3bwW.Value;
				double num29 = Math.Pow(x9 - val3.X, 2.0);
				double y5 = point_.Y;
				val3 = rJ0cRdD3bwW.Value;
				double num30 = Math.Sqrt(num29 + Math.Pow(y5 - val3.Y, 2.0));
				double num31 = num30 * QuVcRyaqDjK;
				drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromArgb(30, color6.R, color6.G, color6.B)), pen4, val9, num31, num31);
				drawingContext_0.DrawLine(pen4, val9, val8);
				drawingContext_0.DrawEllipse(new SolidColorBrush(color6), null, val9, 3.5, 3.5);
				drawingContext_0.DrawEllipse(new SolidColorBrush(color6), null, val8, 3.5, 3.5);
				FormattedText formattedText6 = new FormattedText($"Circle Slab: R = {num30:F2}m (Click de dat san)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.0, Brushes.White, 1.0);
				Point origin6 = new Point(val8.X + 12.0, val8.Y - 22.0);
				drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin6.X - 4.0, origin6.Y - 2.0, formattedText6.Width + 8.0, formattedText6.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(color6), 1.0), radiusX: 3.0, radiusY: 3.0);
				drawingContext_0.DrawText(formattedText6, origin6);
			}
		}
		if (BE7cRtOKFJv.Count <= 0)
		{
			return;
		}
		if (!(activeTool == "drawSlab"))
		{
			HTAnalysisViewModel viewModel8 = ViewModel;
			if (viewModel8 == null || !viewModel8.IsSlabToolActive || !ViewModel.IsSlabPolygonMode)
			{
				return;
			}
		}
		Pen pen5 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.5)
		{
			DashStyle = DashStyles.Dash
		};
		for (int j = 0; j < BE7cRtOKFJv.Count - 1; j++)
		{
			val3 = BE7cRtOKFJv[j];
			double x10 = val3.X;
			val3 = BE7cRtOKFJv[j];
			Point val12 = MSIcZwI8Jmu(x10, val3.Y);
			val3 = BE7cRtOKFJv[j + 1];
			double x11 = val3.X;
			val3 = BE7cRtOKFJv[j + 1];
			Point point = MSIcZwI8Jmu(x11, val3.Y);
			drawingContext_0.DrawLine(new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.75), val12, point);
			drawingContext_0.DrawEllipse(new SolidColorBrush(Color.FromRgb(56, 189, 248)), null, val12, 3.0, 3.0);
		}
		val3 = BE7cRtOKFJv.Last();
		double x12 = val3.X;
		val3 = BE7cRtOKFJv.Last();
		Point point2 = MSIcZwI8Jmu(x12, val3.Y);
		Point point3 = tsKcRALKHDA?.ScreenPt ?? QlncRakvqtW;
		drawingContext_0.DrawLine(pen5, point2, point3);
		FormattedText formattedText7 = new FormattedText($"Polygon: {BE7cRtOKFJv.Count} points (Click 1st point or Enter to close, Esc to cancel)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.0, Brushes.White, 1.0);
		Point origin7 = new Point(point3.X + 15.0, point3.Y + 28.0);
		drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin7.X - 4.0, origin7.Y - 2.0, formattedText7.Width + 8.0, formattedText7.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.0), radiusX: 3.0, radiusY: 3.0);
		drawingContext_0.DrawText(formattedText7, origin7);
		return;
		IL_0aaf:
		if (!(activeTool != "drawBeam") || !(activeTool != "drawWall") || !(activeTool != "drawTieBeam"))
		{
			goto IL_0ac0;
		}
		HTAnalysisViewModel viewModel9 = ViewModel;
		num7 = ((viewModel9 == null || !viewModel9.IsBeamToolActive) ? 1 : 0);
		goto IL_0ac1;
		IL_0ac0:
		num7 = 0;
		goto IL_0ac1;
		IL_0432:
		Color color7 = color5;
		Pen pen6 = new Pen(new SolidColorBrush(color7), 1.75)
		{
			DashStyle = DashStyles.Dash
		};
		if (!flag3)
		{
			drawingContext_0.DrawLine(pen6, val4, val5);
			drawingContext_0.DrawEllipse(new SolidColorBrush(color7), null, val4, 3.5, 3.5);
			drawingContext_0.DrawEllipse(new SolidColorBrush(color7), null, val5, 3.5, 3.5);
			FormattedText formattedText8 = new FormattedText($"L = {value2:F3} m   ∠ {num14:F1}°", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.0, Brushes.White, 1.0);
			Point val13 = new Point((val4.X + val5.X) / 2.0, (val4.Y + val5.Y) / 2.0);
			Point origin8 = new Point(val13.X - formattedText8.Width / 2.0, val13.Y - 22.0);
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin8.X - 4.0, origin8.Y - 2.0, formattedText8.Width + 8.0, formattedText8.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(color7), 1.0), radiusX: 3.0, radiusY: 3.0);
			drawingContext_0.DrawText(formattedText8, origin8);
		}
		else
		{
			Rect rectangle4 = new Rect(val4, val5);
			drawingContext_0.DrawRectangle(new SolidColorBrush(Color.FromArgb(35, 251, 146, 60)), pen6, rectangle4);
			drawingContext_0.DrawLine(pen6, rectangle4.TopLeft, rectangle4.BottomRight);
			drawingContext_0.DrawLine(pen6, rectangle4.BottomLeft, rectangle4.TopRight);
			FormattedText formattedText9 = new FormattedText($"Opening: {Math.Abs(num11):F2}m × {Math.Abs(num13):F2}m", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.0, Brushes.White, 1.0);
			Point origin9 = new Point((val4.X + val5.X) / 2.0 - formattedText9.Width / 2.0, Math.Min(val4.Y, val5.Y) - 18.0);
			drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin9.X - 4.0, origin9.Y - 2.0, formattedText9.Width + 8.0, formattedText9.Height + 4.0), brush: new SolidColorBrush(Color.FromArgb(220, 15, 23, 42)), pen: new Pen(new SolidColorBrush(color7), 1.0), radiusX: 3.0, radiusY: 3.0);
			drawingContext_0.DrawText(formattedText9, origin9);
		}
		goto IL_000c;
	}

	private void KCncP1Jvev8(DrawingContext drawingContext_0, Point point_2, Point point_3, Color color_4, string string_1)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		double num = point_3.X - point_2.X;
		double num2 = point_3.Y - point_2.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1.0)
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(color_4);
			((Freezable)solidColorBrush).Freeze();
			Pen pen = new Pen(solidColorBrush, 1.8);
			((Freezable)pen).Freeze();
			drawingContext_0.DrawLine(pen, point_2, point_3);
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = 6.0;
			double num7 = 3.5;
			Point point = new Point(point_3.X - num4 * num6 - num5 * num7, point_3.Y - num5 * num6 + num4 * num7);
			Point point2 = new Point(point_3.X - num4 * num6 + num5 * num7, point_3.Y - num5 * num6 - num4 * num7);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(point_3, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point2, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(solidColorBrush, null, streamGeometry);
			FormattedText formattedText = new FormattedText(string_1, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, solidColorBrush, 1.0);
			Point origin = new Point(point_3.X + num4 * 4.0 - formattedText.Width / 2.0, point_3.Y + num5 * 4.0 - formattedText.Height / 2.0);
			drawingContext_0.DrawText(formattedText, origin);
		}
	}

	private void WTwcP7gnFh2(DrawingContext drawingContext_0, Point point_2, Color color_4, string string_1)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_4);
		((Freezable)solidColorBrush).Freeze();
		Pen pen = new Pen(solidColorBrush, 1.2);
		((Freezable)pen).Freeze();
		drawingContext_0.DrawEllipse(null, pen, point_2, 4.0, 4.0);
		drawingContext_0.DrawEllipse(solidColorBrush, null, point_2, 1.5, 1.5);
		FormattedText formattedText = new FormattedText(string_1, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 7.5, solidColorBrush, 1.0);
		drawingContext_0.DrawText(formattedText, new Point(point_2.X + 5.0, point_2.Y - formattedText.Height / 2.0));
	}

	private void pyHcPOeVICx(DrawingContext drawingContext_0, Point point_2)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		double num = 25.0;
		KCncP1Jvev8(drawingContext_0, point_2, new Point(point_2.X + num, point_2.Y), Color.FromRgb(239, 68, 68), "1");
		KCncP1Jvev8(drawingContext_0, point_2, new Point(point_2.X, point_2.Y - num), Color.FromRgb(16, 185, 129), "2");
		WTwcP7gnFh2(drawingContext_0, new Point(point_2.X - 8.0, point_2.Y + 8.0), Color.FromRgb(56, 189, 248), "3");
	}

	private void uFYcPqCkWGi(DrawingContext drawingContext_0, Point point_2, Point point_3, Point point_4)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		double num = point_4.X - point_3.X;
		double num2 = point_4.Y - point_3.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-06)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			double num6 = Math.Min(25.0, num3 * 0.4);
			KCncP1Jvev8(drawingContext_0, point_2, new Point(point_2.X + num4 * num6, point_2.Y + num5 * num6), Color.FromRgb(239, 68, 68), "1");
			double num7 = 0.0 - num5;
			double num8 = num4;
			KCncP1Jvev8(drawingContext_0, point_2, new Point(point_2.X + num7 * (num6 * 0.8), point_2.Y + num8 * (num6 * 0.8)), Color.FromRgb(56, 189, 248), "3");
			WTwcP7gnFh2(drawingContext_0, new Point(point_2.X - num7 * 8.0, point_2.Y - num8 * 8.0), Color.FromRgb(16, 185, 129), "2");
		}
	}

	private void V7IcPgWZvrC(DrawingContext drawingContext_0, Point point_2, double double_4)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		double num = double_4 * Math.PI / 180.0;
		double num2 = 22.0;
		double num3 = Math.Cos(num);
		double num4 = 0.0 - Math.Sin(num);
		KCncP1Jvev8(drawingContext_0, point_2, new Point(point_2.X + num3 * num2, point_2.Y + num4 * num2), Color.FromRgb(16, 185, 129), "2");
		double num5 = 0.0 - Math.Sin(num);
		double num6 = 0.0 - Math.Cos(num);
		KCncP1Jvev8(drawingContext_0, point_2, new Point(point_2.X + num5 * num2, point_2.Y + num6 * num2), Color.FromRgb(56, 189, 248), "3");
		WTwcP7gnFh2(drawingContext_0, new Point(point_2.X - 8.0, point_2.Y + 8.0), Color.FromRgb(239, 68, 68), "1");
	}

	private void u58cPalEVBV(DrawingContext drawingContext_0, Point point_2, double double_4)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		double num = double_4 * Math.PI / 180.0;
		double num2 = 24.0;
		double num3 = Math.Cos(num);
		double num4 = 0.0 - Math.Sin(num);
		KCncP1Jvev8(drawingContext_0, point_2, new Point(point_2.X + num3 * num2, point_2.Y + num4 * num2), Color.FromRgb(239, 68, 68), "1");
		double num5 = 0.0 - num4;
		double num6 = num3;
		KCncP1Jvev8(drawingContext_0, point_2, new Point(point_2.X + num5 * 19.200000000000003, point_2.Y + num6 * 19.200000000000003), Color.FromRgb(56, 189, 248), "3");
		WTwcP7gnFh2(drawingContext_0, new Point(point_2.X - num5 * 8.0, point_2.Y - num6 * 8.0), Color.FromRgb(16, 185, 129), "2");
	}

	private void A6ocPKL6f2P(DrawingContext drawingContext_0)
	{
		//IL_5263: Unknown result type (might be due to invalid IL or missing references)
		//IL_5268: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3423: Unknown result type (might be due to invalid IL or missing references)
		//IL_3438: Unknown result type (might be due to invalid IL or missing references)
		//IL_344d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3462: Unknown result type (might be due to invalid IL or missing references)
		//IL_3477: Unknown result type (might be due to invalid IL or missing references)
		//IL_347c: Unknown result type (might be due to invalid IL or missing references)
		//IL_348d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3492: Unknown result type (might be due to invalid IL or missing references)
		//IL_34a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_34a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_34b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_34be: Unknown result type (might be due to invalid IL or missing references)
		//IL_34c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_34c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_34c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_36bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_36c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_36d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_36d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_5766: Unknown result type (might be due to invalid IL or missing references)
		//IL_576b: Unknown result type (might be due to invalid IL or missing references)
		//IL_57a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_57ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_5814: Unknown result type (might be due to invalid IL or missing references)
		//IL_492a: Unknown result type (might be due to invalid IL or missing references)
		//IL_492f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4940: Unknown result type (might be due to invalid IL or missing references)
		//IL_4945: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_5a4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_5abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3551: Unknown result type (might be due to invalid IL or missing references)
		//IL_3556: Unknown result type (might be due to invalid IL or missing references)
		//IL_356d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3572: Unknown result type (might be due to invalid IL or missing references)
		//IL_3589: Unknown result type (might be due to invalid IL or missing references)
		//IL_358e: Unknown result type (might be due to invalid IL or missing references)
		//IL_35a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_35aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_35af: Unknown result type (might be due to invalid IL or missing references)
		//IL_35b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_35bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_35bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_35c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_35c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_35d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_35d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_5663: Unknown result type (might be due to invalid IL or missing references)
		//IL_5684: Unknown result type (might be due to invalid IL or missing references)
		//IL_56ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_4951: Unknown result type (might be due to invalid IL or missing references)
		//IL_4953: Unknown result type (might be due to invalid IL or missing references)
		//IL_3749: Unknown result type (might be due to invalid IL or missing references)
		//IL_374b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4964: Unknown result type (might be due to invalid IL or missing references)
		//IL_4966: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_058f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_3217: Unknown result type (might be due to invalid IL or missing references)
		//IL_321c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3222: Unknown result type (might be due to invalid IL or missing references)
		//IL_5359: Unknown result type (might be due to invalid IL or missing references)
		//IL_535e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5385: Unknown result type (might be due to invalid IL or missing references)
		//IL_538a: Unknown result type (might be due to invalid IL or missing references)
		//IL_53b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_53b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_53dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_53e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_53f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_5401: Unknown result type (might be due to invalid IL or missing references)
		//IL_540c: Unknown result type (might be due to invalid IL or missing references)
		//IL_5417: Unknown result type (might be due to invalid IL or missing references)
		//IL_3257: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f76: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f91: Unknown result type (might be due to invalid IL or missing references)
		//IL_37f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_301c: Unknown result type (might be due to invalid IL or missing references)
		//IL_303d: Unknown result type (might be due to invalid IL or missing references)
		//IL_305e: Unknown result type (might be due to invalid IL or missing references)
		//IL_307f: Unknown result type (might be due to invalid IL or missing references)
		//IL_54b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_5b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_3096: Unknown result type (might be due to invalid IL or missing references)
		//IL_30a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_30ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_30b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0955: Unknown result type (might be due to invalid IL or missing references)
		//IL_3115: Unknown result type (might be due to invalid IL or missing references)
		//IL_38df: Unknown result type (might be due to invalid IL or missing references)
		//IL_3969: Unknown result type (might be due to invalid IL or missing references)
		//IL_39aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_39f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_319f: Unknown result type (might be due to invalid IL or missing references)
		//IL_54d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_4faf: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ea2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3df9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e83: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eed: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c74: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_41e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d78: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_41e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_5015: Unknown result type (might be due to invalid IL or missing references)
		//IL_5017: Unknown result type (might be due to invalid IL or missing references)
		//IL_5019: Unknown result type (might be due to invalid IL or missing references)
		//IL_501b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c98: Unknown result type (might be due to invalid IL or missing references)
		//IL_5c9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_663f: Unknown result type (might be due to invalid IL or missing references)
		//IL_63e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_63ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_640f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6414: Unknown result type (might be due to invalid IL or missing references)
		//IL_6435: Unknown result type (might be due to invalid IL or missing references)
		//IL_643a: Unknown result type (might be due to invalid IL or missing references)
		//IL_645b: Unknown result type (might be due to invalid IL or missing references)
		//IL_6460: Unknown result type (might be due to invalid IL or missing references)
		//IL_6496: Unknown result type (might be due to invalid IL or missing references)
		//IL_649a: Unknown result type (might be due to invalid IL or missing references)
		//IL_64a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_64ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_64ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_64be: Unknown result type (might be due to invalid IL or missing references)
		//IL_64cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_64d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_6984: Unknown result type (might be due to invalid IL or missing references)
		//IL_651e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6522: Unknown result type (might be due to invalid IL or missing references)
		//IL_6530: Unknown result type (might be due to invalid IL or missing references)
		//IL_6534: Unknown result type (might be due to invalid IL or missing references)
		//IL_6542: Unknown result type (might be due to invalid IL or missing references)
		//IL_6546: Unknown result type (might be due to invalid IL or missing references)
		//IL_5db2: Unknown result type (might be due to invalid IL or missing references)
		//IL_4311: Unknown result type (might be due to invalid IL or missing references)
		//IL_4332: Unknown result type (might be due to invalid IL or missing references)
		//IL_4349: Unknown result type (might be due to invalid IL or missing references)
		//IL_4354: Unknown result type (might be due to invalid IL or missing references)
		//IL_435f: Unknown result type (might be due to invalid IL or missing references)
		//IL_436a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e37: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_22f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2301: Unknown result type (might be due to invalid IL or missing references)
		//IL_231f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d41: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d53: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d57: Unknown result type (might be due to invalid IL or missing references)
		//IL_2447: Unknown result type (might be due to invalid IL or missing references)
		//IL_249c: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_43e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_43e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_43f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_43f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_43fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_4400: Unknown result type (might be due to invalid IL or missing references)
		//IL_4434: Unknown result type (might be due to invalid IL or missing references)
		//IL_4436: Unknown result type (might be due to invalid IL or missing references)
		//IL_5ec1: Unknown result type (might be due to invalid IL or missing references)
		//IL_5edd: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f03: Unknown result type (might be due to invalid IL or missing references)
		//IL_5f1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_609a: Unknown result type (might be due to invalid IL or missing references)
		//IL_60a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b71: Unknown result type (might be due to invalid IL or missing references)
		//IL_4b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_6833: Unknown result type (might be due to invalid IL or missing references)
		//IL_685b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e04: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e58: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_49fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4530: Unknown result type (might be due to invalid IL or missing references)
		//IL_45ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_45f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_4644: Unknown result type (might be due to invalid IL or missing references)
		//IL_629b: Unknown result type (might be due to invalid IL or missing references)
		//IL_62f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_630c: Unknown result type (might be due to invalid IL or missing references)
		//IL_632c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1499: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1519: Unknown result type (might be due to invalid IL or missing references)
		//IL_2acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2332: Unknown result type (might be due to invalid IL or missing references)
		//IL_2334: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_2017: Unknown result type (might be due to invalid IL or missing references)
		//IL_2025: Unknown result type (might be due to invalid IL or missing references)
		//IL_2045: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f13: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_26eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_26ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a23: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1862: Unknown result type (might be due to invalid IL or missing references)
		//IL_1864: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ba9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1901: Unknown result type (might be due to invalid IL or missing references)
		//IL_272a: Unknown result type (might be due to invalid IL or missing references)
		//IL_261d: Unknown result type (might be due to invalid IL or missing references)
		//IL_262c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2639: Unknown result type (might be due to invalid IL or missing references)
		//IL_1607: Unknown result type (might be due to invalid IL or missing references)
		//IL_16cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_212e: Unknown result type (might be due to invalid IL or missing references)
		//IL_41a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1718: Unknown result type (might be due to invalid IL or missing references)
		//IL_40cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_4114: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		FoundationWorkspace foundationEngine = ViewModel.FoundationEngine;
		if (foundationEngine == null)
		{
			return;
		}
		string text = foundationEngine.DisplayMode ?? "Piles";
		bool flag = ViewModel?.IsModule6Rebar ?? false;
		bool flag2 = ViewModel.IsShowForces && foundationEngine.IsSolved && !flag;
		bool flag3 = foundationEngine.IsSolved && !flag && ((flag2 && ViewModel.IsForceV2) || (!flag2 && foundationEngine.ShowBeamShears));
		bool flag4 = foundationEngine.IsSolved && !flag && !flag3 && ((flag2 && (ViewModel.IsForceM3 || ViewModel.IsForceColM3)) || (!flag2 && foundationEngine.ShowBeamMoments));
		bool flag5 = flag2 && (ViewModel.IsForceShellMxx || ViewModel.IsForceShellMyy || ViewModel.IsForceShellMxy || ViewModel.IsForceShellUz);
		int num;
		if (!foundationEngine.IsSolved || flag)
		{
			num = 0;
		}
		else
		{
			if (!flag5)
			{
				switch (text)
				{
				case "shellMxx":
				case "shellMyy":
				case "shellMxy":
					break;
				default:
					goto IL_58cd;
				}
			}
			num = 1;
		}
		goto IL_002a;
		IL_58cd:
		num = ((text == "shellUz") ? 1 : 0);
		goto IL_002a;
		IL_002a:
		bool flag6 = (byte)num != 0;
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.2)
		{
			DashStyle = DashStyles.Dash
		};
		Brush brush = new SolidColorBrush(Color.FromArgb(45, 14, 116, 144));
		new Pen(new SolidColorBrush(Color.FromRgb(14, 165, 233)), 1.5);
		new SolidColorBrush(Color.FromArgb(180, 15, 23, 42));
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.8);
		Brush brush2 = new SolidColorBrush(Color.FromArgb(200, 22, 34, 56));
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.5);
		Brush brush3 = new SolidColorBrush(Color.FromArgb(220, 30, 41, 59));
		new Pen(new SolidColorBrush(Color.FromRgb(2, 132, 199)), 1.5);
		new SolidColorBrush(Color.FromArgb(160, 15, 23, 42));
		new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.5);
		new SolidColorBrush(Color.FromArgb(140, 245, 158, 11));
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.2)
		{
			DashStyle = DashStyles.Dash
		};
		Brush brush4 = new SolidColorBrush(Color.FromArgb(140, 71, 85, 105));
		Pen pen5 = new Pen(new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.0);
		Pen pen6 = new Pen(new SolidColorBrush(Color.FromArgb(180, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
		new SolidColorBrush(Color.FromRgb(203, 213, 225));
		Brush foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184));
		Brush brush5 = new SolidColorBrush(Color.FromRgb(56, 189, 248));
		Brush brush6 = new SolidColorBrush(Color.FromRgb(52, 211, 153));
		Brush brush7 = new SolidColorBrush(Color.FromRgb(245, 158, 11));
		Brush brush8 = new SolidColorBrush(Color.FromRgb(239, 68, 68));
		bool flag7;
		if (flag7 = foundationEngine.IsSolved && (foundationEngine.ShowCapStressContour | flag6) && foundationEngine.CapMeshQuads.Count > 0)
		{
			PvHcP4CrtZu(drawingContext_0, foundationEngine);
		}
		if ((foundationEngine.ShowStripFootings | flag) && (ViewModel.IsModule9StripFooting || (foundationEngine.StripFootings.Count > 0 && !ViewModel.IsModule8Foundation)))
		{
			double num2 = ((foundationEngine.DefaultStripBeamWidth <= 0.0) ? 0.3 : foundationEngine.DefaultStripBeamWidth);
			double num3 = ((foundationEngine.DefaultStripFlangeWidth <= 0.0) ? 1.2 : foundationEngine.DefaultStripFlangeWidth);
			double double_ = Math.Max(0.05, (num3 - num2) * 0.5);
			double num4 = num2 * 0.5;
			Pen pen7 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.0);
			((Freezable)pen7).Freeze();
			Pen pen8 = new Pen(new SolidColorBrush(Color.FromArgb(50, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
			((Freezable)pen8).Freeze();
			bool flag8 = foundationEngine.StripDirectionMode == "both";
			if (foundationEngine.StripFootings.Count > 0 && foundationEngine.StripFootings.Any((HtStripFootingModel s) => s.SlabBoundary == null || s.SlabBoundary.Count < 3))
			{
				FoundationDesignCalculator.pLfNqsQhQTE(foundationEngine);
			}
			if (flag8)
			{
				if (foundationEngine.SoilBays.Count > 0)
				{
					foreach (HtSoilBay soilBay in foundationEngine.SoilBays)
					{
						MSIcZwI8Jmu(soilBay.X1, soilBay.Y2);
						MSIcZwI8Jmu(soilBay.X2, soilBay.Y2);
						MSIcZwI8Jmu(soilBay.X2, soilBay.Y1);
						MSIcZwI8Jmu(soilBay.X1, soilBay.Y1);
						Point val = MSIcZwI8Jmu(soilBay.HoleX1, soilBay.HoleY2);
						Point point = MSIcZwI8Jmu(soilBay.HoleX2, soilBay.HoleY2);
						Point val2 = MSIcZwI8Jmu(soilBay.HoleX2, soilBay.HoleY1);
						Point point2 = MSIcZwI8Jmu(soilBay.HoleX1, soilBay.HoleY1);
						drawingContext_0.DrawRectangle(null, pen, new Rect(val, val2));
						if (foundationEngine.ShowStripMiters && foundationEngine.AllMiterLines.Count == 0)
						{
							Point point3 = MSIcZwI8Jmu(soilBay.X1 - num4, soilBay.Y2 + num4);
							Point point4 = MSIcZwI8Jmu(soilBay.X2 + num4, soilBay.Y2 + num4);
							Point point5 = MSIcZwI8Jmu(soilBay.X2 + num4, soilBay.Y1 - num4);
							Point point6 = MSIcZwI8Jmu(soilBay.X1 - num4, soilBay.Y1 - num4);
							drawingContext_0.DrawLine(pen7, val, point3);
							drawingContext_0.DrawLine(pen7, point, point4);
							drawingContext_0.DrawLine(pen7, val2, point5);
							drawingContext_0.DrawLine(pen7, point2, point6);
						}
						if (foundationEngine.ShowStripHatch)
						{
							Y8kcPFigp6W(drawingContext_0, pen8, soilBay.X1, soilBay.X2, soilBay.Y1, soilBay.Y2, soilBay.HoleX1, soilBay.HoleX2, soilBay.HoleY1, soilBay.HoleY2);
						}
					}
				}
				eqxcPAAIqoM(drawingContext_0, foundationEngine, brush, pen, pen7, double_, num4);
			}
			double double_2 = ((foundationEngine.StripFootings.Count <= 0) ? 0.0 : foundationEngine.StripFootings.Average((HtStripFootingModel s) => (s.X1 + s.X2) * 0.5));
			double double_3 = ((foundationEngine.StripFootings.Count <= 0) ? 0.0 : foundationEngine.StripFootings.Average((HtStripFootingModel s) => (s.Y1 + s.Y2) * 0.5));
			MSIcZwI8Jmu(double_2, double_3);
			foreach (HtStripFootingModel stripFooting in foundationEngine.StripFootings)
			{
				Point val3 = MSIcZwI8Jmu(stripFooting.X1, stripFooting.Y1);
				Point val4 = MSIcZwI8Jmu(stripFooting.X2, stripFooting.Y2);
				double num5 = val4.X - val3.X;
				double num6 = val4.Y - val3.Y;
				double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
				if (!(num7 >= 1.0))
				{
					continue;
				}
				double num8 = (0.0 - num6) / num7;
				double num9 = num5 / num7;
				bool flag9;
				if (flag9 = foundationEngine.SelectedStripFooting == stripFooting || foundationEngine.SelectedStripFootings.Contains(stripFooting))
				{
					new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.4);
				}
				if (flag9)
				{
					new SolidColorBrush(Color.FromArgb(200, 245, 158, 11));
				}
				Pen pen9 = (flag9 ? new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.5)
				{
					DashStyle = DashStyles.Dash
				} : pen);
				Brush brush9 = ((!flag9) ? brush : new SolidColorBrush(Color.FromArgb(70, 245, 158, 11)));
				Point val5 = new Point((val3.X + val4.X) * 0.5, (val3.Y + val4.Y) * 0.5);
				if (foundationEngine.ShowStripFlanges | flag9)
				{
					List<HtVec> slabBoundary = stripFooting.SlabBoundary;
					if (slabBoundary != null && slabBoundary.Count >= 3)
					{
						StreamGeometry streamGeometry = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
						{
							streamGeometryContext.BeginFigure(MSIcZwI8Jmu(slabBoundary[0].X, slabBoundary[0].Y), isFilled: true, isClosed: true);
							for (int num10 = 1; num10 < slabBoundary.Count; num10++)
							{
								streamGeometryContext.LineTo(MSIcZwI8Jmu(slabBoundary[num10].X, slabBoundary[num10].Y), isStroked: true, isSmoothJoin: false);
							}
						}
						((Freezable)streamGeometry).Freeze();
						drawingContext_0.DrawGeometry(brush9, pen9, streamGeometry);
						if (foundationEngine.ShowCapMesh && !flag7 && foundationEngine.CapMeshQuads.Count > 0)
						{
							int Rw1G1KUFcBV = 5000 + stripFooting.Id;
							List<HtShellQuad> list = foundationEngine.CapMeshQuads.Where((HtShellQuad q) => q.CapId == Rw1G1KUFcBV).ToList();
							if (list.Count > 0)
							{
								drawingContext_0.PushClip(streamGeometry);
								Pen pen10 = new Pen(new SolidColorBrush(Color.FromArgb(90, 56, 189, 248)), 0.7);
								((Freezable)pen10).Freeze();
								foreach (HtShellQuad item in list)
								{
									Point val6 = MSIcZwI8Jmu(item.P1.X, item.P1.Y);
									Point val7 = MSIcZwI8Jmu(item.P2.X, item.P2.Y);
									Point val8 = MSIcZwI8Jmu(item.P3.X, item.P3.Y);
									Point val9 = MSIcZwI8Jmu(item.P4.X, item.P4.Y);
									if (Math.Abs(item.P4.X - item.P3.X) >= 1E-05 || !(Math.Abs(item.P4.Y - item.P3.Y) < 1E-05))
									{
										drawingContext_0.DrawLine(pen10, val6, val7);
										drawingContext_0.DrawLine(pen10, val7, val8);
										drawingContext_0.DrawLine(pen10, val8, val9);
										drawingContext_0.DrawLine(pen10, val9, val6);
									}
									else
									{
										drawingContext_0.DrawLine(pen10, val6, val7);
										drawingContext_0.DrawLine(pen10, val7, val8);
										drawingContext_0.DrawLine(pen10, val8, val6);
									}
								}
								drawingContext_0.Pop();
							}
						}
					}
				}
				Pen pen11 = ((!flag9) ? new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 2.2) : new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 3.0));
				((Freezable)pen11).Freeze();
				drawingContext_0.DrawLine(pen11, val3, val4);
				double num12;
				int num13;
				SolidColorBrush solidColorBrush;
				if (!flag4 || (!(Math.Abs(stripFooting.MMid) > 0.01) && Math.Abs(stripFooting.MLeft) <= 0.01 && !(Math.Abs(stripFooting.MRight) > 0.01) && (stripFooting.Stations == null || stripFooting.Stations.Count <= 0)))
				{
					if (flag3 && (!(Math.Abs(stripFooting.VMax) <= 0.01) || (stripFooting.Stations != null && stripFooting.Stations.Count > 0)))
					{
						double val10 = ((foundationEngine.StripFootings.Count <= 0) ? 10.0 : foundationEngine.StripFootings.Max((HtStripFootingModel s) => Math.Max(Math.Abs(s.VMax), (s.Stations != null && s.Stations.Count > 0) ? s.Stations.Max((HtStationForce st) => Math.Abs(st.V2)) : 0.0)));
						double val11;
						if (ViewModel != null)
						{
							val11 = ViewModel.DiagramScale;
						}
						else
						{
							val11 = ((foundationEngine.BeamShearScale <= 0.0) ? foundationEngine.BeamMomentScale : foundationEngine.BeamShearScale);
						}
						double num11 = Math.Max(0.1, val11);
						num12 = Math.Min(22.0, 0.28 * QuVcRyaqDjK / Math.Max(12.0, val10) * num11);
						HTAnalysisViewModel viewModel = ViewModel;
						if (viewModel == null)
						{
							num13 = 1;
						}
						else
						{
							num13 = (viewModel.IsDistinguishSigns ? 1 : 0);
							if (num13 == 0)
							{
								solidColorBrush = new SolidColorBrush(Color.FromArgb(190, 56, 189, 248));
								goto IL_0a9f;
							}
						}
						solidColorBrush = new SolidColorBrush(Color.FromArgb(190, 250, 204, 21));
						goto IL_0a9f;
					}
					goto IL_1150;
				}
				double val12 = ((foundationEngine.StripFootings.Count <= 0) ? 10.0 : foundationEngine.StripFootings.Max((HtStripFootingModel s) => Math.Max(Math.Abs(s.MMid), Math.Max(Math.Abs(s.MLeft), Math.Abs(s.MRight)))));
				double num14 = Math.Max(0.1, (ViewModel == null) ? foundationEngine.BeamMomentScale : ViewModel.DiagramScale);
				double num15 = Math.Min(22.0, 0.28 * QuVcRyaqDjK / Math.Max(12.0, val12) * num14);
				HTAnalysisViewModel viewModel2 = ViewModel;
				int num16;
				SolidColorBrush solidColorBrush2;
				if (viewModel2 == null)
				{
					num16 = 1;
				}
				else
				{
					num16 = (viewModel2.IsDistinguishSigns ? 1 : 0);
					if (num16 == 0)
					{
						solidColorBrush2 = new SolidColorBrush(Color.FromArgb(190, 56, 189, 248));
						goto IL_0f31;
					}
				}
				solidColorBrush2 = new SolidColorBrush(Color.FromArgb(190, 250, 204, 21));
				goto IL_0f31;
				IL_0f31:
				Brush brush10 = solidColorBrush2;
				Brush brush11 = ((num16 != 0) ? new SolidColorBrush(Color.FromArgb(190, 239, 68, 68)) : new SolidColorBrush(Color.FromArgb(190, 56, 189, 248)));
				Pen pen12 = ((num16 != 0) ? new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.3) : new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.3));
				Pen pen13 = ((num16 == 0) ? new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.3) : new Pen(new SolidColorBrush(Color.FromRgb(239, 68, 68)), 1.3));
				((Freezable)brush10).Freeze();
				((Freezable)brush11).Freeze();
				((Freezable)pen12).Freeze();
				((Freezable)pen13).Freeze();
				List<HtStationForce> list2 = ((stripFooting.Stations == null || stripFooting.Stations.Count < 2) ? new List<HtStationForce>() : stripFooting.Stations);
				if (list2.Count < 2)
				{
					double num17 = Math.Max(0.1, num7 / QuVcRyaqDjK);
					for (int num18 = 0; num18 <= 10; num18++)
					{
						double num19 = (double)num18 / 10.0;
						list2.Add(new HtStationForce
						{
							X = num19 * num17,
							M = stripFooting.MLeft * (1.0 - num19) + stripFooting.MRight * num19
						});
					}
				}
				double AdAG1kLgPlf = list2.First().X;
				double junG1AGxgGI = Math.Max(0.05, list2.Last().X - AdAG1kLgPlf);
				List<(double, double)> list_ = list2.Select((HtStationForce s) => (s.X - AdAG1kLgPlf, s.M)).ToList();
				List<(double, double, bool)> list_2 = new List<(double, double, bool)>
				{
					(0.0, list2.First().M, true),
					(junG1AGxgGI, list2.Last().M, true)
				};
				double num20 = num8;
				double num21 = num9;
				if (Math.Abs(num5) < Math.Abs(num6))
				{
					if (!(num20 >= 0.0))
					{
						num20 = 0.0 - num20;
						num21 = 0.0 - num21;
					}
				}
				else if (num21 < 0.0)
				{
					num20 = 0.0 - num20;
					num21 = 0.0 - num21;
				}
				SdccZdocATy(drawingContext_0, list_, list_2, junG1AGxgGI, val3, val4, num5, num6, num20, num21, num15, ViewModel?.IsFillDiagram ?? true, brush10, brush11, pen12, pen13);
				Brush hyZG1YD66do;
				Brush FMDG1FE9qTL;
				if (((ViewModel == null) ? foundationEngine.ShowBeamMomentBadges : ViewModel.IsShowValues) && list2.Count > 0)
				{
					double num22;
					for (num22 = Math.Atan2(num6, num5) * 180.0 / Math.PI - 90.0; num22 < -90.0; num22 += 180.0)
					{
					}
					while (num22 > 90.0)
					{
						num22 -= 180.0;
					}
					hyZG1YD66do = new SolidColorBrush(Color.FromRgb(253, 224, 71));
					FMDG1FE9qTL = new SolidColorBrush(Color.FromRgb(248, 113, 113));
					((Freezable)hyZG1YD66do).Freeze();
					((Freezable)FMDG1FE9qTL).Freeze();
					HTAnalysisViewModel viewModel3 = ViewModel;
					double num23 = ((viewModel3 != null && !viewModel3.IsFilterSmallValues) ? 0.05 : (ViewModel?.MinDisplayThreshold ?? 1.0));
					double m = list2.First().M;
					if (Math.Abs(m) >= num23)
					{
						string string_ = ((m <= 0.0) ? $"{m:F1}" : $"+{m:F1}");
						BcfcZYkP4Oi(drawingContext_0, string_, val3, num20, num21, m, num15, num22, byMcRXeG6Cu(m));
					}
					double m2 = list2.Last().M;
					if (Math.Abs(m2) >= num23)
					{
						string string_2 = ((m2 <= 0.0) ? $"{m2:F1}" : $"+{m2:F1}");
						BcfcZYkP4Oi(drawingContext_0, string_2, val4, num20, num21, m2, num15, num22, byMcRXeG6Cu(m2));
					}
					HtStationForce htStationForce = (from s in list2.Where((HtStationForce s) =>
						{
							double num113 = (s.X - AdAG1kLgPlf) / junG1AGxgGI;
							return !(num113 < 0.15) && num113 <= 0.85;
						})
						orderby Math.Abs(s.M) descending
						select s).FirstOrDefault() ?? list2.OrderBy((HtStationForce s) => Math.Abs(s.X - AdAG1kLgPlf - junG1AGxgGI * 0.5)).FirstOrDefault();
					if (htStationForce != null)
					{
						double num24 = Math.Max(0.0, Math.Min(1.0, (htStationForce.X - AdAG1kLgPlf) / junG1AGxgGI));
						double m3 = htStationForce.M;
						if (Math.Abs(m3) >= num23)
						{
							Point point_ = new Point(val3.X + num24 * num5, val3.Y + num24 * num6);
							string string_3 = ((m3 <= 0.0) ? $"{m3:F1}" : $"+{m3:F1}");
							BcfcZYkP4Oi(drawingContext_0, string_3, point_, num20, num21, m3, num15, num22, byMcRXeG6Cu(m3));
						}
					}
				}
				goto IL_1150;
				IL_1150:
				double num25 = Math.Atan2(num6, num5) * 180.0 / Math.PI;
				if (num25 <= 90.0)
				{
					if (!(num25 >= -90.0))
					{
						num25 += 180.0;
					}
				}
				else
				{
					num25 -= 180.0;
				}
				drawingContext_0.PushTransform(new RotateTransform(num25, val5.X, val5.Y));
				Brush brush12 = new SolidColorBrush(Color.FromArgb(215, 15, 23, 42));
				Pen pen14 = new Pen(new SolidColorBrush(Color.FromArgb(90, 56, 189, 248)), 0.8);
				((Freezable)brush12).Freeze();
				((Freezable)pen14).Freeze();
				bool num26 = (text == "Rebar" || (ViewModel?.IsShowBeamRebar ?? false)) | flag;
				bool flag10 = !(stripFooting.AsSpanBottom <= 0.0) || !string.IsNullOrEmpty(stripFooting.RebarBottomMid) || !string.IsNullOrEmpty(stripFooting.RebarTopLeft) || stripFooting.AsBotMid > 0.0 || stripFooting.AsTopLeft > 0.0;
				bool flag11 = (num26 && !flag4 && !flag3 && !flag6) & flag10;
				if (foundationEngine.ShowNames | flag)
				{
					FormattedText formattedText = new FormattedText($"{stripFooting.Name} ({stripFooting.BeamWidth * 1000.0:F0}x{stripFooting.BeamHeight * 1000.0:F0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, brush5, 1.0);
					double num27 = ((!flag11) ? (-10.0) : (-24.0));
					Point origin = new Point(val5.X - formattedText.Width * 0.5, val5.Y - formattedText.Height * 0.5 + num27);
					Rect rectangle = new Rect(origin.X - 3.0, origin.Y - 1.0, formattedText.Width + 6.0, formattedText.Height + 2.0);
					drawingContext_0.DrawRoundedRectangle(brush12, pen14, rectangle, 2.0, 2.0);
					drawingContext_0.DrawText(formattedText, origin);
				}
				if (!(text == "Soil") || stripFooting.PMax <= 0.0)
				{
					if (flag11)
					{
						bool flag12 = ViewModel?.ShowTopRebar ?? true;
						bool flag13 = ViewModel?.ShowBotRebar ?? true;
						bool flag14 = ViewModel?.ShowStirrup ?? true;
						bool flag15 = ViewModel?.ShowRebarArea ?? false;
						double num28 = Math.Max(22.0, num7 * 0.32);
						double[] array = new double[3]
						{
							0.0 - num28,
							0.0,
							num28
						};
						string[] array2 = new string[3] { stripFooting.RebarTopLeft, stripFooting.RebarTopMid, stripFooting.RebarTopRight };
						double[] array3 = new double[3] { stripFooting.AsTopLeft, stripFooting.AsTopMid, stripFooting.AsTopRight };
						string[] array4 = new string[3] { stripFooting.RebarBottomLeft, stripFooting.RebarBottomMid, stripFooting.RebarBottomRight };
						double[] array5 = new double[3] { stripFooting.AsBotLeft, stripFooting.AsBotMid, stripFooting.AsBotRight };
						string[] array6 = new string[3] { stripFooting.RebarStirrupLeft, stripFooting.RebarStirrupMid, stripFooting.RebarStirrupRight };
						for (int num29 = 0; num29 < 3; num29++)
						{
							double num30 = val5.X + array[num29];
							if (flag12 && !string.IsNullOrEmpty(array2[num29]))
							{
								string text2 = array2[num29];
								if (flag15 && !(array3[num29] <= 0.01))
								{
									text2 += $" ({array3[num29]:F1}cm²)";
								}
								Brush foreground2 = W3qcPZslvgC(array2[num29]);
								FormattedText formattedText2 = new FormattedText(text2, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, foreground2, 1.0);
								Point origin2 = new Point(num30 - formattedText2.Width * 0.5, val5.Y - 14.0);
								Rect rectangle2 = new Rect(origin2.X - 2.0, origin2.Y - 1.0, formattedText2.Width + 4.0, formattedText2.Height + 2.0);
								drawingContext_0.DrawRoundedRectangle(brush12, null, rectangle2, 2.0, 2.0);
								drawingContext_0.DrawText(formattedText2, origin2);
							}
							string text3 = (string.IsNullOrEmpty(array6[num29]) ? stripFooting.RebarStirrup : array6[num29]);
							if (flag14 && !string.IsNullOrEmpty(text3))
							{
								Brush foreground3 = gjycPP9o804(text3);
								FormattedText formattedText3 = new FormattedText(text3, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 7.5, foreground3, 1.0);
								Point origin3 = new Point(num30 - formattedText3.Width * 0.5, val5.Y - formattedText3.Height * 0.5);
								Rect rectangle3 = new Rect(origin3.X - 2.0, origin3.Y - 1.0, formattedText3.Width + 4.0, formattedText3.Height + 2.0);
								drawingContext_0.DrawRoundedRectangle(brush12, null, rectangle3, 2.0, 2.0);
								drawingContext_0.DrawText(formattedText3, origin3);
							}
							if (flag13 && !string.IsNullOrEmpty(array4[num29]))
							{
								string text4 = array4[num29];
								if (flag15 && !(array5[num29] <= 0.01))
								{
									text4 += $" ({array5[num29]:F1}cm²)";
								}
								Brush foreground4 = W3qcPZslvgC(array4[num29]);
								FormattedText formattedText4 = new FormattedText(text4, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, foreground4, 1.0);
								Point origin4 = new Point(num30 - formattedText4.Width * 0.5, val5.Y + 6.0);
								Rect rectangle4 = new Rect(origin4.X - 2.0, origin4.Y - 1.0, formattedText4.Width + 4.0, formattedText4.Height + 2.0);
								drawingContext_0.DrawRoundedRectangle(brush12, null, rectangle4, 2.0, 2.0);
								drawingContext_0.DrawText(formattedText4, origin4);
							}
						}
						if (!string.IsNullOrEmpty(stripFooting.RebarFlangeChosen))
						{
							string text5 = "Cánh: " + stripFooting.RebarFlangeChosen;
							if (flag15 && !(stripFooting.AsFlange <= 0.01))
							{
								text5 += $" ({stripFooting.AsFlange:F1}cm²/m)";
							}
							FormattedText formattedText5 = new FormattedText(text5, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, brush6, 1.0);
							Point origin5 = new Point(val5.X - formattedText5.Width * 0.5, val5.Y + 20.0);
							Rect rectangle5 = new Rect(origin5.X - 3.0, origin5.Y - 1.0, formattedText5.Width + 6.0, formattedText5.Height + 2.0);
							drawingContext_0.DrawRoundedRectangle(brush12, pen14, rectangle5, 2.0, 2.0);
							drawingContext_0.DrawText(formattedText5, origin5);
						}
					}
				}
				else
				{
					Brush foreground5 = ((!(stripFooting.Status == "DAT")) ? brush8 : brush6);
					FormattedText formattedText6 = new FormattedText($"P={stripFooting.PMax:F0}/{stripFooting.Rtc:F0} kPa", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, foreground5, 1.0);
					double num31 = 10.0;
					Point origin6 = new Point(val5.X - formattedText6.Width * 0.5, val5.Y - formattedText6.Height * 0.5 + num31);
					Rect rectangle6 = new Rect(origin6.X - 3.0, origin6.Y - 1.0, formattedText6.Width + 6.0, formattedText6.Height + 2.0);
					drawingContext_0.DrawRoundedRectangle(brush12, null, rectangle6, 2.0, 2.0);
					drawingContext_0.DrawText(formattedText6, origin6);
				}
				drawingContext_0.Pop();
				continue;
				IL_0a9f:
				Brush brush13 = solidColorBrush;
				Brush brush14 = ((num13 == 0) ? new SolidColorBrush(Color.FromArgb(190, 56, 189, 248)) : new SolidColorBrush(Color.FromArgb(190, 239, 68, 68)));
				Pen pen15 = ((num13 != 0) ? new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.3) : new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.3));
				Pen pen16 = ((num13 != 0) ? new Pen(new SolidColorBrush(Color.FromRgb(239, 68, 68)), 1.3) : new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.3));
				Pen pen17 = new Pen(new SolidColorBrush(Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 0.8);
				((Freezable)brush13).Freeze();
				((Freezable)brush14).Freeze();
				((Freezable)pen15).Freeze();
				((Freezable)pen16).Freeze();
				((Freezable)pen17).Freeze();
				List<HtStationForce> list3 = ((stripFooting.Stations == null || stripFooting.Stations.Count < 2) ? new List<HtStationForce>() : stripFooting.Stations);
				if (list3.Count < 2)
				{
					double num32 = Math.Max(0.1, num7 / QuVcRyaqDjK);
					double num33 = ((stripFooting.VMax <= 0.01) ? 10.0 : stripFooting.VMax);
					for (int num34 = 0; num34 <= 10; num34++)
					{
						double num35 = (double)num34 / 10.0;
						list3.Add(new HtStationForce
						{
							X = num35 * num32,
							V = num33 * (1.0 - 2.0 * num35)
						});
					}
				}
				double x = list3.First().X;
				double num36 = Math.Max(0.05, list3.Last().X - x);
				double num37 = num8;
				double num38 = num9;
				if (Math.Abs(num5) < Math.Abs(num6))
				{
					if (!(num37 >= 0.0))
					{
						num37 = 0.0 - num37;
						num38 = 0.0 - num38;
					}
				}
				else if (num38 < 0.0)
				{
					num37 = 0.0 - num37;
					num38 = 0.0 - num38;
				}
				int count = list3.Count;
				for (int num39 = 0; num39 < count - 1; num39++)
				{
					HtStationForce htStationForce2 = list3[num39];
					HtStationForce htStationForce3 = list3[num39 + 1];
					double num40 = (htStationForce2.X - x) / num36;
					double num41 = (htStationForce3.X - x) / num36;
					Point val13 = new Point(val3.X + num40 * num5, val3.Y + num40 * num6);
					Point val14 = new Point(val3.X + num41 * num5, val3.Y + num41 * num6);
					Point val15 = new Point(val13.X + num37 * (htStationForce2.V2 * num12), val13.Y + num38 * (htStationForce2.V2 * num12));
					Point val16 = new Point(val14.X + num37 * (htStationForce3.V2 * num12), val14.Y + num38 * (htStationForce3.V2 * num12));
					if (num39 != 0)
					{
						if (htStationForce2.IsMeshNode)
						{
							drawingContext_0.DrawLine(pen17, val13, val15);
						}
					}
					else
					{
						drawingContext_0.DrawLine((htStationForce2.V2 < 0.0) ? pen16 : pen15, val13, val15);
					}
					if (num39 == count - 2)
					{
						drawingContext_0.DrawLine((htStationForce3.V2 < 0.0) ? pen16 : pen15, val14, val16);
					}
					double v = htStationForce2.V2;
					double v2 = htStationForce3.V2;
					if ((v < 0.0 || !(v2 >= 0.0)) && (v > 0.0 || !(v2 <= 0.0)))
					{
						double num42 = v2 - v;
						double val17 = ((Math.Abs(num42) <= 1E-09) ? 0.5 : ((0.0 - v) / num42));
						val17 = Math.Max(0.0, Math.Min(1.0, val17));
						Point val18 = new Point(val13.X + val17 * (val14.X - val13.X), val13.Y + val17 * (val14.Y - val13.Y));
						HTAnalysisViewModel viewModel4 = ViewModel;
						if (viewModel4 == null || viewModel4.IsFillDiagram)
						{
							StreamGeometry streamGeometry2 = new StreamGeometry();
							using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
							{
								streamGeometryContext2.BeginFigure(val13, isFilled: true, isClosed: true);
								streamGeometryContext2.LineTo(val15, isStroked: true, isSmoothJoin: false);
								streamGeometryContext2.LineTo(val18, isStroked: true, isSmoothJoin: false);
							}
							((Freezable)streamGeometry2).Freeze();
							drawingContext_0.DrawGeometry((v < 0.0) ? brush14 : brush13, null, streamGeometry2);
							StreamGeometry streamGeometry3 = new StreamGeometry();
							using (StreamGeometryContext streamGeometryContext3 = streamGeometry3.Open())
							{
								streamGeometryContext3.BeginFigure(val18, isFilled: true, isClosed: true);
								streamGeometryContext3.LineTo(val16, isStroked: true, isSmoothJoin: false);
								streamGeometryContext3.LineTo(val14, isStroked: true, isSmoothJoin: false);
							}
							((Freezable)streamGeometry3).Freeze();
							drawingContext_0.DrawGeometry((v2 < 0.0) ? brush14 : brush13, null, streamGeometry3);
						}
						drawingContext_0.DrawLine((v < 0.0) ? pen16 : pen15, val15, val18);
						drawingContext_0.DrawLine((v2 < 0.0) ? pen16 : pen15, val18, val16);
						continue;
					}
					Brush brush15 = ((v + v2 < 0.0) ? brush14 : brush13);
					Pen pen18 = ((v + v2 < 0.0) ? pen16 : pen15);
					HTAnalysisViewModel viewModel5 = ViewModel;
					if (viewModel5 == null || viewModel5.IsFillDiagram)
					{
						StreamGeometry streamGeometry4 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext4 = streamGeometry4.Open())
						{
							streamGeometryContext4.BeginFigure(val13, isFilled: true, isClosed: true);
							streamGeometryContext4.LineTo(val15, isStroked: true, isSmoothJoin: false);
							streamGeometryContext4.LineTo(val16, isStroked: true, isSmoothJoin: false);
							streamGeometryContext4.LineTo(val14, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry4).Freeze();
						drawingContext_0.DrawGeometry(brush15, null, streamGeometry4);
					}
					drawingContext_0.DrawLine(pen18, val15, val16);
				}
				Brush UK4G1p7brV1;
				Brush KsgG1dPKxEM;
				if (((ViewModel != null) ? ViewModel.IsShowValues : foundationEngine.ShowBeamShearBadges) && list3.Count > 0)
				{
					double num43;
					for (num43 = Math.Atan2(num6, num5) * 180.0 / Math.PI - 90.0; num43 < -90.0; num43 += 180.0)
					{
					}
					while (num43 > 90.0)
					{
						num43 -= 180.0;
					}
					UK4G1p7brV1 = new SolidColorBrush(Color.FromRgb(253, 224, 71));
					KsgG1dPKxEM = new SolidColorBrush(Color.FromRgb(248, 113, 113));
					((Freezable)UK4G1p7brV1).Freeze();
					((Freezable)KsgG1dPKxEM).Freeze();
					HTAnalysisViewModel viewModel6 = ViewModel;
					double num44 = ((viewModel6 != null && !viewModel6.IsFilterSmallValues) ? 0.05 : (ViewModel?.MinDisplayThreshold ?? 1.0));
					double v3 = list3.First().V2;
					if (Math.Abs(v3) >= num44)
					{
						string string_4 = ((!(v3 <= 0.0)) ? $"+{v3:F1}" : $"{v3:F1}");
						BcfcZYkP4Oi(drawingContext_0, string_4, val3, num37, num38, v3, num12, num43, oBxcR0RsQqs(v3));
					}
					double v4 = list3.Last().V2;
					if (Math.Abs(v4) >= num44)
					{
						string string_5 = ((!(v4 > 0.0)) ? $"{v4:F1}" : $"+{v4:F1}");
						BcfcZYkP4Oi(drawingContext_0, string_5, val4, num37, num38, v4, num12, num43, oBxcR0RsQqs(v4));
					}
				}
				goto IL_1150;
				Brush byMcRXeG6Cu(double num113)
				{
					if (!(num113 >= 0.0))
					{
						return FMDG1FE9qTL;
					}
					return hyZG1YD66do;
				}
				Brush oBxcR0RsQqs(double num113)
				{
					if (!(num113 >= 0.0))
					{
						return KsgG1dPKxEM;
					}
					return UK4G1p7brV1;
				}
			}
			if (foundationEngine.TieBeams.Count > 0)
			{
				Brush brush16 = new SolidColorBrush(Color.FromArgb(160, 10, 19, 34));
				Pen pen19 = new Pen(new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1.2);
				((Freezable)brush16).Freeze();
				((Freezable)pen19).Freeze();
				foreach (HtTieBeamModel tieBeam in foundationEngine.TieBeams)
				{
					Point val19 = MSIcZwI8Jmu(tieBeam.X1, tieBeam.Y1);
					Point val20 = MSIcZwI8Jmu(tieBeam.X2, tieBeam.Y2);
					double num45 = val20.X - val19.X;
					double num46 = val20.Y - val19.Y;
					double num47 = Math.Sqrt(num45 * num45 + num46 * num46);
					if (!(num47 < 1.0))
					{
						double num48 = (0.0 - num46) / num47;
						double num49 = num45 / num47;
						double num50 = tieBeam.Width * QuVcRyaqDjK * 0.5;
						Point startPoint = new Point(val19.X + num48 * num50, val19.Y + num49 * num50);
						Point point7 = new Point(val20.X + num48 * num50, val20.Y + num49 * num50);
						Point point8 = new Point(val20.X - num48 * num50, val20.Y - num49 * num50);
						Point point9 = new Point(val19.X - num48 * num50, val19.Y - num49 * num50);
						StreamGeometry streamGeometry5 = new StreamGeometry();
						using (StreamGeometryContext streamGeometryContext5 = streamGeometry5.Open())
						{
							streamGeometryContext5.BeginFigure(startPoint, isFilled: true, isClosed: true);
							streamGeometryContext5.LineTo(point7, isStroked: true, isSmoothJoin: false);
							streamGeometryContext5.LineTo(point8, isStroked: true, isSmoothJoin: false);
							streamGeometryContext5.LineTo(point9, isStroked: true, isSmoothJoin: false);
						}
						((Freezable)streamGeometry5).Freeze();
						drawingContext_0.DrawGeometry(brush16, pen19, streamGeometry5);
						Point val21 = new Point((val19.X + val20.X) * 0.5, (val19.Y + val20.Y) * 0.5);
						if (foundationEngine.ShowNames)
						{
							FormattedText formattedText7 = new FormattedText(tieBeam.Name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(148, 163, 184)), 1.0);
							drawingContext_0.DrawText(formattedText7, new Point(val21.X - formattedText7.Width * 0.5, val21.Y - formattedText7.Height * 0.5));
						}
					}
				}
			}
		}
		List<HtColumnBaseReaction> list4 = (from r in (foundationEngine.AllBaseReactions.Count <= 0) ? foundationEngine.BaseReactions.ToList() : foundationEngine.AllBaseReactions
			group r by r.ColumnId into g
			select g.First()).ToList();
		if (list4.Count > 0)
		{
			Brush brush17 = new SolidColorBrush(Color.FromRgb(224, 108, 117));
			Pen pen20 = new Pen(Brushes.White, 1.2);
			((Freezable)brush17).Freeze();
			((Freezable)pen20).Freeze();
			foreach (HtColumnBaseReaction XrYG1zmJEI5 in list4)
			{
				Point point_2 = MSIcZwI8Jmu(XrYG1zmJEI5.X, XrYG1zmJEI5.Y);
				HtColumn htColumn = ViewModel?.Engine?.Columns?.FirstOrDefault((HtColumn c) =>
				{
					if (c.Id == XrYG1zmJEI5.ColumnId)
					{
						return true;
					}
					return c.NBot != null && Math.Abs(c.NBot.X - XrYG1zmJEI5.X) < 0.25 && Math.Abs(c.NBot.Y - XrYG1zmJEI5.Y) < 0.25;
				});
				double num51;
				if (htColumn != null && !(htColumn.Width <= 0.0))
				{
					num51 = htColumn.Width;
				}
				else
				{
					num51 = ((XrYG1zmJEI5.Width <= 0.0) ? 0.3 : XrYG1zmJEI5.Width);
				}
				double num52;
				if (htColumn != null && !(htColumn.Height <= 0.0))
				{
					num52 = htColumn.Height;
				}
				else
				{
					num52 = ((XrYG1zmJEI5.Height <= 0.0) ? 0.3 : XrYG1zmJEI5.Height);
				}
				double num53 = ((htColumn != null && htColumn.RotationDeg != 0.0) ? htColumn.RotationDeg : XrYG1zmJEI5.RotationDeg);
				double num54 = num53 * Math.PI / 180.0;
				double num55 = Math.Cos(num54);
				double num56 = Math.Sin(num54);
				double num57 = num51 * 0.5;
				double num58 = num52 * 0.5;
				double num59 = num57 * num55;
				double num60 = num57 * num56;
				double num61 = num58 * (0.0 - num56);
				double num62 = num58 * num55;
				Point startPoint2 = MSIcZwI8Jmu(XrYG1zmJEI5.X + num59 + num61, XrYG1zmJEI5.Y + num60 + num62);
				Point point10 = MSIcZwI8Jmu(XrYG1zmJEI5.X - num59 + num61, XrYG1zmJEI5.Y - num60 + num62);
				Point point11 = MSIcZwI8Jmu(XrYG1zmJEI5.X - num59 - num61, XrYG1zmJEI5.Y - num60 - num62);
				Point point12 = MSIcZwI8Jmu(XrYG1zmJEI5.X + num59 - num61, XrYG1zmJEI5.Y + num60 - num62);
				StreamGeometry streamGeometry6 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext6 = streamGeometry6.Open())
				{
					streamGeometryContext6.BeginFigure(startPoint2, isFilled: true, isClosed: true);
					streamGeometryContext6.LineTo(point10, isStroked: true, isSmoothJoin: false);
					streamGeometryContext6.LineTo(point11, isStroked: true, isSmoothJoin: false);
					streamGeometryContext6.LineTo(point12, isStroked: true, isSmoothJoin: false);
				}
				((Freezable)streamGeometry6).Freeze();
				drawingContext_0.DrawGeometry(brush17, pen20, streamGeometry6);
				if (foundationEngine.ShowNames)
				{
					FormattedText formattedText8 = new FormattedText(XrYG1zmJEI5.ColumnName, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, Brushes.White, 1.0);
					drawingContext_0.DrawText(formattedText8, new Point(point_2.X - formattedText8.Width * 0.5, point_2.Y - formattedText8.Height * 0.5));
				}
				HTAnalysisViewModel viewModel7 = ViewModel;
				if (viewModel7 != null && viewModel7.IsShowColumnLocalAxes)
				{
					V7IcPgWZvrC(drawingContext_0, point_2, num53);
				}
			}
		}
		if (ViewModel.IsModule9StripFooting)
		{
			GR7cPkuEw3u(drawingContext_0);
		}
		if ((foundationEngine.ShowTieBeams | flag) && !ViewModel.IsModule9StripFooting)
		{
			Pen pen21 = new Pen(new SolidColorBrush(Color.FromRgb(241, 245, 249)), 2.5);
			((Freezable)pen21).Freeze();
			Pen pen22 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 3.5);
			((Freezable)pen22).Freeze();
			foreach (HtTieBeamModel tieBeam2 in foundationEngine.TieBeams)
			{
				Point val22 = MSIcZwI8Jmu(tieBeam2.X1, tieBeam2.Y1);
				Point val23 = MSIcZwI8Jmu(tieBeam2.X2, tieBeam2.Y2);
				double num63 = val23.X - val22.X;
				double num64 = val23.Y - val22.Y;
				double num65 = Math.Sqrt(num63 * num63 + num64 * num64);
				if (num65 < 1.0)
				{
					continue;
				}
				bool flag16 = tieBeam2 == foundationEngine.SelectedTieBeam;
				bool flag17 = flag4 | flag3;
				if (!(tieBeam2.HasClearSpan & flag17))
				{
					drawingContext_0.DrawLine((!flag16) ? pen21 : pen22, val22, val23);
				}
				else
				{
					Point point13 = MSIcZwI8Jmu(tieBeam2.ClearX1, tieBeam2.ClearY1);
					Point point14 = MSIcZwI8Jmu(tieBeam2.ClearX2, tieBeam2.ClearY2);
					drawingContext_0.DrawLine(flag16 ? pen22 : pen21, val22, point13);
					drawingContext_0.DrawLine((!flag16) ? pen21 : pen22, point14, val23);
				}
				double num66 = Math.Atan2(num64, num63) * 180.0 / Math.PI;
				if (num66 <= 90.0)
				{
					if (!(num66 >= -90.0))
					{
						num66 += 180.0;
					}
				}
				else
				{
					num66 -= 180.0;
				}
				double num67 = (0.0 - num64) / num65;
				double num68 = num63 / num65;
				if (Math.Abs(num63) < Math.Abs(num64))
				{
					if (!(num67 >= 0.0))
					{
						num67 = 0.0 - num67;
						num68 = 0.0 - num68;
					}
				}
				else if (num68 > 0.0)
				{
					num67 = 0.0 - num67;
					num68 = 0.0 - num68;
				}
				Point val24 = new Point((val22.X + val23.X) * 0.5, (val22.Y + val23.Y) * 0.5);
				if (foundationEngine.ShowNames | flag)
				{
					FormattedText formattedText9 = new FormattedText($"{tieBeam2.Name} ({tieBeam2.Width * 1000.0:F0}x{tieBeam2.Height * 1000.0:F0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.0, (!flag16) ? brush5 : brush7, 1.0);
					double num69 = 11.0;
					Point val25 = new Point(val24.X + num67 * num69, val24.Y + num68 * num69);
					drawingContext_0.PushTransform(new RotateTransform(num66, val25.X, val25.Y));
					drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val25.X - formattedText9.Width * 0.5 - 3.0, val25.Y - formattedText9.Height * 0.5 - 1.0, formattedText9.Width + 6.0, formattedText9.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(210, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromArgb(90, 56, 189, 248)), 0.8), radiusX: 2.0, radiusY: 2.0);
					drawingContext_0.DrawText(formattedText9, new Point(val25.X - formattedText9.Width * 0.5, val25.Y - formattedText9.Height * 0.5));
					drawingContext_0.Pop();
				}
				Point val26;
				Point val27;
				double num70;
				double num71;
				double num73;
				double num74;
				double num76;
				int num77;
				SolidColorBrush solidColorBrush3;
				if (flag4 && (!(Math.Abs(tieBeam2.MMax) <= 0.01) || Math.Abs(tieBeam2.MStart) > 0.01 || Math.Abs(tieBeam2.MEnd) > 0.01 || (tieBeam2.Stations != null && tieBeam2.Stations.Count > 0)))
				{
					val26 = (tieBeam2.HasClearSpan ? MSIcZwI8Jmu(tieBeam2.ClearX1, tieBeam2.ClearY1) : val22);
					val27 = ((!tieBeam2.HasClearSpan) ? val23 : MSIcZwI8Jmu(tieBeam2.ClearX2, tieBeam2.ClearY2));
					num70 = val27.X - val26.X;
					num71 = val27.Y - val26.Y;
					double num72 = Math.Sqrt(num70 * num70 + num71 * num71);
					if (!(num72 >= 1.0))
					{
						val26 = val22;
						val27 = val23;
						num70 = num63;
						num71 = num64;
						num72 = num65;
					}
					num73 = (0.0 - num71) / num72;
					num74 = num70 / num72;
					if (Math.Abs(num70) < Math.Abs(num71))
					{
						if (!(num73 >= 0.0))
						{
							num73 = 0.0 - num73;
							num74 = 0.0 - num74;
						}
					}
					else if (num74 < 0.0)
					{
						num73 = 0.0 - num73;
						num74 = 0.0 - num74;
					}
					double val28 = ((foundationEngine.TieBeams.Count <= 0) ? 10.0 : foundationEngine.TieBeams.Max((HtTieBeamModel b) => Math.Max(Math.Abs(b.MMax), Math.Max(Math.Abs(b.MStart), Math.Abs(b.MEnd)))));
					double num75 = Math.Max(0.1, (ViewModel != null) ? ViewModel.DiagramScale : foundationEngine.BeamMomentScale);
					num76 = 0.35 * QuVcRyaqDjK / Math.Max(6.0, val28) * num75;
					HTAnalysisViewModel viewModel8 = ViewModel;
					if (viewModel8 != null)
					{
						num77 = (viewModel8.IsDistinguishSigns ? 1 : 0);
						if (num77 == 0)
						{
							solidColorBrush3 = new SolidColorBrush(Color.FromArgb(190, 56, 189, 248));
							goto IL_3b7a;
						}
					}
					else
					{
						num77 = 1;
					}
					solidColorBrush3 = new SolidColorBrush(Color.FromArgb(190, 250, 204, 21));
					goto IL_3b7a;
				}
				if (flag3 && Math.Abs(tieBeam2.VMax) > 0.01)
				{
					Point val29 = ((!tieBeam2.HasClearSpan) ? val22 : MSIcZwI8Jmu(tieBeam2.ClearX1, tieBeam2.ClearY1));
					Point val30 = (tieBeam2.HasClearSpan ? MSIcZwI8Jmu(tieBeam2.ClearX2, tieBeam2.ClearY2) : val23);
					double num78 = val30.X - val29.X;
					double num79 = val30.Y - val29.Y;
					double num80 = Math.Sqrt(num78 * num78 + num79 * num79);
					if (!(num80 >= 1.0))
					{
						val29 = val22;
						val30 = val23;
						num78 = num63;
						num79 = num64;
						num80 = num65;
					}
					double num81 = (0.0 - num79) / num80;
					double num82 = num78 / num80;
					if (Math.Abs(num78) < Math.Abs(num79))
					{
						if (!(num81 >= 0.0))
						{
							num81 = 0.0 - num81;
							num82 = 0.0 - num82;
						}
					}
					else if (num82 < 0.0)
					{
						num81 = 0.0 - num81;
						num82 = 0.0 - num82;
					}
					double val31 = ((foundationEngine.TieBeams.Count <= 0) ? 10.0 : foundationEngine.TieBeams.Max((HtTieBeamModel b) => Math.Abs(b.VMax)));
					double val32;
					if (ViewModel != null)
					{
						val32 = ViewModel.DiagramScale;
					}
					else
					{
						val32 = ((foundationEngine.BeamShearScale <= 0.0) ? foundationEngine.BeamMomentScale : foundationEngine.BeamShearScale);
					}
					double num83 = Math.Max(0.1, val32);
					double num84 = 0.35 * QuVcRyaqDjK / Math.Max(10.0, val31) * num83;
					double num85 = tieBeam2.VMax * num84;
					Point val33 = new Point(val29.X + num81 * num85, val29.Y + num82 * num85);
					Point val34 = new Point(val30.X + num81 * num85, val30.Y + num82 * num85);
					StreamGeometry streamGeometry7 = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext7 = streamGeometry7.Open())
					{
						streamGeometryContext7.BeginFigure(val29, isFilled: true, isClosed: true);
						streamGeometryContext7.LineTo(val33, isStroked: true, isSmoothJoin: false);
						streamGeometryContext7.LineTo(val34, isStroked: true, isSmoothJoin: false);
						streamGeometryContext7.LineTo(val30, isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry7).Freeze();
					Brush brush18 = new SolidColorBrush(Color.FromArgb(90, 244, 63, 94));
					Pen pen23 = new Pen(new SolidColorBrush(Color.FromRgb(244, 63, 94)), 1.2);
					((Freezable)brush18).Freeze();
					((Freezable)pen23).Freeze();
					HTAnalysisViewModel viewModel9 = ViewModel;
					if (viewModel9 == null || viewModel9.IsFillDiagram)
					{
						drawingContext_0.DrawGeometry(brush18, null, streamGeometry7);
					}
					drawingContext_0.DrawLine(pen23, val33, val34);
					drawingContext_0.DrawLine(pen23, val29, val33);
					drawingContext_0.DrawLine(pen23, val30, val34);
					drawingContext_0.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(180, 241, 245, 249)), 1.2), val29, val30);
					if ((ViewModel != null) ? ViewModel.IsShowValues : foundationEngine.ShowBeamShearBadges)
					{
						HTAnalysisViewModel viewModel10 = ViewModel;
						double num86 = ((viewModel10 != null && !viewModel10.IsFilterSmallValues) ? 0.05 : (ViewModel?.MinDisplayThreshold ?? 1.0));
						if (Math.Abs(tieBeam2.VMax) >= num86)
						{
							FormattedText formattedText10 = new FormattedText($"V={tieBeam2.VMax:F1} kN", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(251, 113, 133)), 1.0);
							Point val35 = new Point(val24.X + num81 * (num85 * 0.75), val24.Y + num82 * (num85 * 0.75));
							drawingContext_0.PushTransform(new RotateTransform(num66, val35.X, val35.Y));
							drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val35.X - formattedText10.Width * 0.5 - 3.0, val35.Y - formattedText10.Height * 0.5 - 1.0, formattedText10.Width + 6.0, formattedText10.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(210, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(244, 63, 94)), 0.8), radiusX: 2.0, radiusY: 2.0);
							drawingContext_0.DrawText(formattedText10, new Point(val35.X - formattedText10.Width * 0.5, val35.Y - formattedText10.Height * 0.5));
							drawingContext_0.Pop();
						}
					}
				}
				else if (!flag4 && !flag3 && !flag6 && ((text == "Rebar" || (ViewModel?.IsShowBeamRebar ?? false)) | flag) && (tieBeam2.AsTop > 0.0 || tieBeam2.AsBottom > 0.0 || !string.IsNullOrEmpty(tieBeam2.RebarBottomMid) || !string.IsNullOrEmpty(tieBeam2.RebarTopStart) || !(tieBeam2.AsBotMid <= 0.0) || tieBeam2.AsTopLeft > 0.0))
				{
					bool flag18 = ViewModel?.ShowTopRebar ?? true;
					bool flag19 = ViewModel?.ShowBotRebar ?? true;
					bool flag20 = ViewModel?.ShowStirrup ?? true;
					bool flag21 = ViewModel?.ShowRebarArea ?? false;
					drawingContext_0.PushTransform(new RotateTransform(num66, val24.X, val24.Y));
					Brush brush19 = new SolidColorBrush(Color.FromArgb(215, 15, 23, 42));
					((Freezable)brush19).Freeze();
					double num87 = Math.Max(20.0, num65 * 0.32);
					double[] array7 = new double[3]
					{
						0.0 - num87,
						0.0,
						num87
					};
					string[] array8 = new string[3] { tieBeam2.RebarTopStart, tieBeam2.RebarTopMid, tieBeam2.RebarTopEnd };
					double[] array9 = new double[3] { tieBeam2.AsTopStart, tieBeam2.AsTopMid, tieBeam2.AsTopEnd };
					string[] array10 = new string[3] { tieBeam2.RebarBottomStart, tieBeam2.RebarBottomMid, tieBeam2.RebarBottomEnd };
					double[] array11 = new double[3] { tieBeam2.AsBotStart, tieBeam2.AsBotMid, tieBeam2.AsBotEnd };
					string[] array12 = new string[3] { tieBeam2.RebarStirrupStart, tieBeam2.RebarStirrupMid, tieBeam2.RebarStirrupEnd };
					for (int num88 = 0; num88 < 3; num88++)
					{
						double num89 = val24.X + array7[num88];
						if (flag18 && !string.IsNullOrEmpty(array8[num88]))
						{
							string text6 = array8[num88];
							if (flag21 && array9[num88] > 0.01)
							{
								text6 += $" ({array9[num88]:F1}cm²)";
							}
							Brush foreground6 = W3qcPZslvgC(array8[num88]);
							FormattedText formattedText11 = new FormattedText(text6, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, foreground6, 1.0);
							Point origin7 = new Point(num89 - formattedText11.Width * 0.5, val24.Y - 14.0);
							Rect rectangle7 = new Rect(origin7.X - 2.0, origin7.Y - 1.0, formattedText11.Width + 4.0, formattedText11.Height + 2.0);
							drawingContext_0.DrawRoundedRectangle(brush19, null, rectangle7, 2.0, 2.0);
							drawingContext_0.DrawText(formattedText11, origin7);
						}
						string text7 = ((!string.IsNullOrEmpty(array12[num88])) ? array12[num88] : tieBeam2.RebarStirrup);
						if (flag20 && !string.IsNullOrEmpty(text7))
						{
							Brush foreground7 = gjycPP9o804(text7);
							FormattedText formattedText12 = new FormattedText(text7, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 7.5, foreground7, 1.0);
							Point origin8 = new Point(num89 - formattedText12.Width * 0.5, val24.Y - formattedText12.Height * 0.5);
							Rect rectangle8 = new Rect(origin8.X - 2.0, origin8.Y - 1.0, formattedText12.Width + 4.0, formattedText12.Height + 2.0);
							drawingContext_0.DrawRoundedRectangle(brush19, null, rectangle8, 2.0, 2.0);
							drawingContext_0.DrawText(formattedText12, origin8);
						}
						if (flag19 && !string.IsNullOrEmpty(array10[num88]))
						{
							string text8 = array10[num88];
							if (flag21 && !(array11[num88] <= 0.01))
							{
								text8 += $" ({array11[num88]:F1}cm²)";
							}
							Brush foreground8 = W3qcPZslvgC(array10[num88]);
							FormattedText formattedText13 = new FormattedText(text8, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, foreground8, 1.0);
							Point origin9 = new Point(num89 - formattedText13.Width * 0.5, val24.Y + 6.0);
							Rect rectangle9 = new Rect(origin9.X - 2.0, origin9.Y - 1.0, formattedText13.Width + 4.0, formattedText13.Height + 2.0);
							drawingContext_0.DrawRoundedRectangle(brush19, null, rectangle9, 2.0, 2.0);
							drawingContext_0.DrawText(formattedText13, origin9);
						}
					}
					drawingContext_0.Pop();
				}
				goto IL_3f02;
				IL_3b7a:
				Brush brush20 = solidColorBrush3;
				Brush brush21 = ((num77 == 0) ? new SolidColorBrush(Color.FromArgb(190, 56, 189, 248)) : new SolidColorBrush(Color.FromArgb(190, 239, 68, 68)));
				Pen pen24 = ((num77 != 0) ? new Pen(new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.3) : new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.3));
				Pen pen25 = ((num77 != 0) ? new Pen(new SolidColorBrush(Color.FromRgb(239, 68, 68)), 1.3) : new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.3));
				((Freezable)brush20).Freeze();
				((Freezable)brush21).Freeze();
				((Freezable)pen24).Freeze();
				((Freezable)pen25).Freeze();
				List<HtStationForce> list5 = ((tieBeam2.Stations != null && tieBeam2.Stations.Count >= 2) ? tieBeam2.Stations : new List<HtStationForce>());
				if (list5.Count < 2)
				{
					double num90 = ((tieBeam2.ClearLength <= 0.05) ? 1.0 : tieBeam2.ClearLength);
					for (int num91 = 0; num91 <= 10; num91++)
					{
						double num92 = (double)num91 / 10.0;
						list5.Add(new HtStationForce
						{
							X = num92 * num90,
							M = tieBeam2.MStart * (1.0 - num92) + tieBeam2.MEnd * num92
						});
					}
				}
				double UnqG7nBIiog = list5.First().X;
				double num93 = Math.Max(0.05, list5.Last().X - UnqG7nBIiog);
				List<(double, double)> list_3 = list5.Select((HtStationForce s) => (s.X - UnqG7nBIiog, s.M)).ToList();
				List<(double, double, bool)> list_4 = new List<(double, double, bool)>
				{
					(0.0, list5.First().M, true),
					(num93, list5.Last().M, true)
				};
				SdccZdocATy(drawingContext_0, list_3, list_4, num93, val26, val27, num70, num71, num73, num74, num76, ViewModel?.IsFillDiagram ?? true, brush20, brush21, pen24, pen25);
				Pen pen26 = new Pen(new SolidColorBrush(Color.FromArgb(180, 241, 245, 249)), 1.2);
				((Freezable)pen26).Freeze();
				drawingContext_0.DrawLine(pen26, val26, val27);
				Brush qBtG7HL3IQC;
				Brush VptG7sVqyUh;
				if (((ViewModel == null) ? foundationEngine.ShowBeamMomentBadges : ViewModel.IsShowValues) && list5.Count > 0)
				{
					double num94;
					for (num94 = Math.Atan2(num71, num70) * 180.0 / Math.PI - 90.0; num94 < -90.0; num94 += 180.0)
					{
					}
					while (num94 > 90.0)
					{
						num94 -= 180.0;
					}
					qBtG7HL3IQC = new SolidColorBrush(Color.FromRgb(253, 224, 71));
					VptG7sVqyUh = new SolidColorBrush(Color.FromRgb(248, 113, 113));
					((Freezable)qBtG7HL3IQC).Freeze();
					((Freezable)VptG7sVqyUh).Freeze();
					HTAnalysisViewModel viewModel11 = ViewModel;
					double num95 = ((viewModel11 != null && !viewModel11.IsFilterSmallValues) ? 0.05 : (ViewModel?.MinDisplayThreshold ?? 1.0));
					double m4 = list5.First().M;
					if (Math.Abs(m4) >= num95)
					{
						string string_6 = ((m4 <= 0.0) ? $"{m4:F1}" : $"+{m4:F1}");
						BcfcZYkP4Oi(drawingContext_0, string_6, val26, num73, num74, m4, num76, num94, wIZcR2wKg44(m4));
					}
					double m5 = list5.Last().M;
					if (!(Math.Abs(m5) < num95))
					{
						string string_7 = ((!(m5 > 0.0)) ? $"{m5:F1}" : $"+{m5:F1}");
						BcfcZYkP4Oi(drawingContext_0, string_7, val27, num73, num74, m5, num76, num94, wIZcR2wKg44(m5));
					}
					HtStationForce htStationForce4 = list5.OrderByDescending((HtStationForce s) => Math.Abs(s.M)).FirstOrDefault();
					if (htStationForce4 != null)
					{
						double num96 = Math.Max(0.0, Math.Min(1.0, (htStationForce4.X - UnqG7nBIiog) / num93));
						double m6 = htStationForce4.M;
						if (num96 >= 0.15 && num96 <= 0.85 && Math.Abs(m6) >= num95 && Math.Abs(m6 - m4) > 0.5 && Math.Abs(m6 - m5) > 0.5)
						{
							Point point_3 = new Point(val26.X + num96 * num70, val26.Y + num96 * num71);
							string string_8 = ((m6 <= 0.0) ? $"{m6:F1}" : $"+{m6:F1}");
							BcfcZYkP4Oi(drawingContext_0, string_8, point_3, num73, num74, m6, num76, num94, wIZcR2wKg44(m6));
						}
					}
				}
				goto IL_3f02;
				IL_3f02:
				if (foundationEngine.ShowDimensions)
				{
					FormattedText formattedText14 = new FormattedText($"L={tieBeam2.Length:F2}m", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.0, foreground, 1.0);
					double num97 = (foundationEngine.ShowNames ? (-11.0) : 0.0);
					Point val36 = new Point(val24.X + num67 * num97, val24.Y + num68 * num97);
					drawingContext_0.PushTransform(new RotateTransform(num66, val36.X, val36.Y));
					drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(val36.X - formattedText14.Width * 0.5 - 2.0, val36.Y - formattedText14.Height * 0.5 - 1.0, formattedText14.Width + 4.0, formattedText14.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(190, 15, 23, 42)), pen: null, radiusX: 2.0, radiusY: 2.0);
					drawingContext_0.DrawText(formattedText14, new Point(val36.X - formattedText14.Width * 0.5, val36.Y - formattedText14.Height * 0.5));
					drawingContext_0.Pop();
				}
				Brush wIZcR2wKg44(double num113)
				{
					if (!(num113 >= 0.0))
					{
						return VptG7sVqyUh;
					}
					return qBtG7HL3IQC;
				}
			}
		}
		if (ViewModel.IsDrawingTieBeam && ViewModel.FirstCapForTieBeam != null && !Ex7cRFULvMe.HasValue && !ViewModel.IsModule9StripFooting)
		{
			Point point15 = MSIcZwI8Jmu(ViewModel.FirstCapForTieBeam.Cx, ViewModel.FirstCapForTieBeam.Cy);
			Pen pen27 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.0)
			{
				DashStyle = DashStyles.Dash
			};
			drawingContext_0.DrawLine(pen27, point15, QlncRakvqtW);
			FormattedText formattedText15 = new FormattedText("Click chon Dai thu 2 de noi dam (Esc hoac Phai chuot de huy)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.0, brush7, 1.0);
			drawingContext_0.DrawText(formattedText15, new Point(QlncRakvqtW.X + 12.0, QlncRakvqtW.Y - 14.0));
		}
		if ((foundationEngine.ShowPileCaps | flag) && !ViewModel.IsModule9StripFooting)
		{
			Pen pen28 = new Pen(new SolidColorBrush(Color.FromArgb(90, 56, 189, 248)), 0.8)
			{
				DashStyle = DashStyles.Dash
			};
			((Freezable)pen28).Freeze();
			foreach (HtPileCapModel hRpG7CqMu8p in foundationEngine.PileCaps)
			{
				Point point16 = MSIcZwI8Jmu(hRpG7CqMu8p.Cx, hRpG7CqMu8p.Cy);
				double num98 = hRpG7CqMu8p.Width * QuVcRyaqDjK;
				double num99 = hRpG7CqMu8p.Length * QuVcRyaqDjK;
				Rect val37 = new Rect(point16.X - num99 * 0.5, point16.Y - num98 * 0.5, num99, num98);
				bool flag22 = hRpG7CqMu8p == foundationEngine.SelectedPileCap || foundationEngine.SelectedPileCaps.Contains(hRpG7CqMu8p) || (ViewModel.IsDrawingTieBeam && hRpG7CqMu8p == ViewModel.FirstCapForTieBeam);
				Brush brush22;
				if (flag7)
				{
					brush22 = (flag22 ? new SolidColorBrush(Color.FromArgb(40, 245, 158, 11)) : Brushes.Transparent);
				}
				else
				{
					brush22 = (flag22 ? brush3 : brush2);
				}
				List<HtVec> boundaryPolygon = hRpG7CqMu8p.GetBoundaryPolygon();
				StreamGeometry streamGeometry8 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext8 = streamGeometry8.Open())
				{
					Point startPoint3 = MSIcZwI8Jmu(boundaryPolygon[0].X, boundaryPolygon[0].Y);
					streamGeometryContext8.BeginFigure(startPoint3, isFilled: true, isClosed: true);
					for (int num100 = 1; num100 < boundaryPolygon.Count; num100++)
					{
						streamGeometryContext8.LineTo(MSIcZwI8Jmu(boundaryPolygon[num100].X, boundaryPolygon[num100].Y), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry8).Freeze();
				drawingContext_0.DrawGeometry(brush22, (!flag22) ? pen2 : pen3, streamGeometry8);
				drawingContext_0.PushClip(streamGeometry8);
				if (foundationEngine.ShowCapMesh && !flag7 && foundationEngine.CapMeshQuads.Count > 0)
				{
					foreach (HtShellQuad item2 in foundationEngine.CapMeshQuads.Where((HtShellQuad q) => q.CapId == hRpG7CqMu8p.Id).ToList())
					{
						Point val38 = MSIcZwI8Jmu(item2.P1.X, item2.P1.Y);
						Point val39 = MSIcZwI8Jmu(item2.P2.X, item2.P2.Y);
						Point val40 = MSIcZwI8Jmu(item2.P3.X, item2.P3.Y);
						Point val41 = MSIcZwI8Jmu(item2.P4.X, item2.P4.Y);
						if (Math.Abs(item2.P4.X - item2.P3.X) >= 1E-05 || !(Math.Abs(item2.P4.Y - item2.P3.Y) < 1E-05))
						{
							drawingContext_0.DrawLine(pen28, val38, val39);
							drawingContext_0.DrawLine(pen28, val39, val40);
							drawingContext_0.DrawLine(pen28, val40, val41);
							drawingContext_0.DrawLine(pen28, val41, val38);
						}
						else
						{
							drawingContext_0.DrawLine(pen28, val38, val39);
							drawingContext_0.DrawLine(pen28, val39, val40);
							drawingContext_0.DrawLine(pen28, val40, val38);
						}
					}
				}
				bool flag23;
				if (flag23 = Math.Abs(hRpG7CqMu8p.AngleDeg) > 0.01)
				{
					drawingContext_0.PushTransform(new RotateTransform(0.0 - hRpG7CqMu8p.AngleDeg, point16.X, point16.Y));
				}
				if (foundationEngine.ShowNames | flag)
				{
					FormattedText formattedText16 = new FormattedText(string.IsNullOrEmpty(hRpG7CqMu8p.ColumnName) ? hRpG7CqMu8p.Name : (hRpG7CqMu8p.Name + " (" + hRpG7CqMu8p.ColumnName + ")"), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, (!flag22) ? brush5 : brush7, 1.0);
					drawingContext_0.DrawText(formattedText16, new Point(val37.Left + 4.0, val37.Top + 3.0));
				}
				if (!foundationEngine.IsSolved || !foundationEngine.ShowPileForces || !(text == "Piles") || hRpG7CqMu8p.MaxPileForce <= 0.0)
				{
					if (!flag4 && !flag3 && !flag6 && ((text == "Rebar" || (ViewModel?.IsShowBeamRebar ?? false)) | flag) && (hRpG7CqMu8p.AsBotX > 0.0 || hRpG7CqMu8p.AsBotY > 0.0 || !(hRpG7CqMu8p.AsX <= 0.0) || !string.IsNullOrEmpty(hRpG7CqMu8p.RebarDescBotX) || !string.IsNullOrEmpty(hRpG7CqMu8p.RebarDescX)))
					{
						bool num101 = ViewModel?.ShowTopRebar ?? true;
						bool num102 = ViewModel?.ShowBotRebar ?? true;
						bool flag24 = ViewModel?.ShowRebarArea ?? false;
						string text9 = ((!string.IsNullOrEmpty(hRpG7CqMu8p.RebarDescBotX)) ? hRpG7CqMu8p.RebarDescBotX : hRpG7CqMu8p.RebarDescX);
						string text10 = (string.IsNullOrEmpty(hRpG7CqMu8p.RebarDescBotY) ? hRpG7CqMu8p.RebarDescY : hRpG7CqMu8p.RebarDescBotY);
						string rebarDescTopX = hRpG7CqMu8p.RebarDescTopX;
						string rebarDescTopY = hRpG7CqMu8p.RebarDescTopY;
						List<(string, Brush)> list6 = new List<(string, Brush)>();
						if (num102 && (!string.IsNullOrEmpty(text9) || !string.IsNullOrEmpty(text10)))
						{
							string text11 = "B: X:" + text9 + " | Y:" + text10;
							if (flag24 && (!(hRpG7CqMu8p.AsBotX <= 0.0) || hRpG7CqMu8p.AsBotY > 0.0))
							{
								text11 += $" ({hRpG7CqMu8p.AsBotX:F1},{hRpG7CqMu8p.AsBotY:F1}cm²)";
							}
							list6.Add((text11, brush6));
						}
						if (num101 && (!string.IsNullOrEmpty(rebarDescTopX) || !string.IsNullOrEmpty(rebarDescTopY)) && (hRpG7CqMu8p.AsTopX > 0.0 || hRpG7CqMu8p.AsTopY > 0.0))
						{
							string text12 = "T: X:" + rebarDescTopX + " | Y:" + rebarDescTopY;
							if (flag24)
							{
								text12 += $" ({hRpG7CqMu8p.AsTopX:F1},{hRpG7CqMu8p.AsTopY:F1}cm²)";
							}
							list6.Add((text12, brush5));
						}
						double num103 = val37.Bottom - 3.0;
						for (int num104 = list6.Count - 1; num104 >= 0; num104--)
						{
							FormattedText formattedText17 = new FormattedText(list6[num104].Item1, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, list6[num104].Item2, 1.0);
							num103 -= formattedText17.Height;
							Point origin10 = new Point(val37.Left + 4.0, num103);
							drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(origin10.X - 2.0, origin10.Y - 1.0, formattedText17.Width + 4.0, formattedText17.Height + 2.0), brush: new SolidColorBrush(Color.FromArgb(215, 15, 23, 42)), pen: null, radiusX: 2.0, radiusY: 2.0);
							drawingContext_0.DrawText(formattedText17, origin10);
							num103 -= 2.0;
						}
					}
				}
				else
				{
					Brush foreground9 = ((hRpG7CqMu8p.Status == "DAT") ? brush6 : brush8);
					FormattedText formattedText18 = new FormattedText($"Pmax={hRpG7CqMu8p.MaxPileForce:F0}/{hRpG7CqMu8p.PileRallow:F0}kN ({hRpG7CqMu8p.MaxRatio:P0})", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, foreground9, 1.0);
					drawingContext_0.DrawText(formattedText18, new Point(val37.Left + 4.0, val37.Bottom - formattedText18.Height - 3.0));
				}
				if (flag23)
				{
					drawingContext_0.Pop();
				}
				drawingContext_0.Pop();
				Point point17 = MSIcZwI8Jmu(hRpG7CqMu8p.ColumnCenterX, hRpG7CqMu8p.ColumnCenterY);
				if (!(Math.Abs(hRpG7CqMu8p.EccentricityX) <= 0.01) || Math.Abs(hRpG7CqMu8p.EccentricityY) > 0.01)
				{
					drawingContext_0.DrawLine(pen4, point17, point16);
					if (flag22)
					{
						FormattedText formattedText19 = new FormattedText($"e=({hRpG7CqMu8p.EccentricityX:+0.00;-0.00;0.00}, {hRpG7CqMu8p.EccentricityY:+0.00;-0.00;0.00})m", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.0, brush7, 1.0);
						drawingContext_0.DrawText(formattedText19, new Point(point16.X + 4.0, point16.Y - 12.0));
					}
				}
				if (!foundationEngine.ShowColumns || ViewModel.IsShowColumns || !(hRpG7CqMu8p.ColumnWidth > 0.01) || !(hRpG7CqMu8p.ColumnHeight > 0.01))
				{
					goto IL_5dc7;
				}
				HtFemEngine engine = ViewModel.Engine;
				object obj;
				double num105;
				if (engine == null)
				{
					obj = null;
				}
				else
				{
					obj = engine.Columns.FirstOrDefault((HtColumn c) => c.Id == hRpG7CqMu8p.ColumnId);
					if (obj != null)
					{
						num105 = ((HtColumn)obj).RotationDeg;
						goto IL_67a5;
					}
				}
				num105 = 0.0;
				goto IL_67a5;
				IL_67a5:
				double num106 = num105;
				double num107 = Math.Max(8.0, hRpG7CqMu8p.ColumnWidth * QuVcRyaqDjK);
				double num108 = Math.Max(8.0, hRpG7CqMu8p.ColumnHeight * QuVcRyaqDjK);
				Rect rectangle10 = new Rect(point17.X - num107 * 0.5, point17.Y - num108 * 0.5, num107, num108);
				bool flag25 = Math.Abs(num106) > 0.001;
				if (flag25)
				{
					drawingContext_0.PushTransform(new RotateTransform(num106, point17.X, point17.Y));
				}
				drawingContext_0.DrawRectangle(brush4, pen5, rectangle10);
				if (flag25)
				{
					drawingContext_0.Pop();
				}
				goto IL_5dc7;
				IL_5dc7:
				if (!(foundationEngine.ShowPiles | flag))
				{
					continue;
				}
				bool flag26 = hRpG7CqMu8p.PileShape == "Square";
				foreach (HtPileModel pile in hRpG7CqMu8p.Piles)
				{
					Point center = MSIcZwI8Jmu(pile.X, pile.Y);
					double num109 = Math.Max(4.0, pile.Diameter * 0.5 * QuVcRyaqDjK);
					Brush brush23 = brush5;
					if (pile.ActualForce > 0.0)
					{
						if (!(pile.Status == "VUOT TAI") && !(pile.Status == "NHO COC"))
						{
							brush23 = ((!(pile.Status == "CANH BAO")) ? brush6 : brush7);
						}
						else
						{
							brush23 = brush8;
						}
					}
					if (!flag26)
					{
						drawingContext_0.DrawEllipse(brush23, null, center, num109, num109);
					}
					else
					{
						Rect rectangle11 = new Rect(center.X - num109, center.Y - num109, num109 * 2.0, num109 * 2.0);
						drawingContext_0.DrawRectangle(brush23, null, rectangle11);
					}
					drawingContext_0.DrawLine(pen6, new Point(center.X - num109, center.Y), new Point(center.X + num109, center.Y));
					drawingContext_0.DrawLine(pen6, new Point(center.X, center.Y - num109), new Point(center.X, center.Y + num109));
					if (foundationEngine.ShowPileForces)
					{
						FormattedText formattedText20 = new FormattedText((foundationEngine.IsSolved && pile.ActualForce > 0.0) ? $"{pile.ActualForce:F0}k" : $"c{pile.Id}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.0, brush23, 1.0);
						drawingContext_0.DrawText(formattedText20, new Point(center.X + num109 + 2.0, center.Y - formattedText20.Height * 0.5));
					}
				}
			}
		}
		if (foundationEngine.ShowColumnReactions && foundationEngine.PileCaps.Count == 0 && foundationEngine.StripFootings.Count == 0)
		{
			foreach (HtColumnBaseReaction item3 in from c in foundationEngine.BaseReactions
				group c by c.ColumnId into g
				select g.First())
			{
				Point val42 = MSIcZwI8Jmu(item3.X, item3.Y);
				double num110 = Math.Max(12.0, item3.Width * QuVcRyaqDjK);
				double num111 = Math.Max(12.0, item3.Height * QuVcRyaqDjK);
				drawingContext_0.DrawRectangle(rectangle: new Rect(val42.X - num110 * 0.5, val42.Y - num111 * 0.5, num110, num111), brush: new SolidColorBrush(Color.FromArgb(160, 245, 158, 11)), pen: new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.5));
				FormattedText formattedText21 = new FormattedText($"N={item3.N:F0} kN", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, brush7, 1.0);
				drawingContext_0.DrawText(formattedText21, new Point(val42.X - formattedText21.Width * 0.5, val42.Y + num111 * 0.5 + 2.0));
			}
		}
		if (ViewModel.IsAligningCapEdge)
		{
			HtPileCapModel alignSelectedCap = ViewModel.AlignSelectedCap;
			string textToFormat;
			if (alignSelectedCap != null)
			{
				textToFormat = ((ViewModel.AlignCapEdgeStep != 1) ? $"CĂN MÉP ĐÀI [{alignSelectedCap.Name} - {ViewModel.AlignPickedEdge}]: Bước 2 - Click chọn MÉP DẦM hoặc LƯỚI TRỤC để căn bằng (Nhấn Esc để thoát)" : ("CĂN MÉP ĐÀI [" + alignSelectedCap.Name + "]: Bước 1 - Click chọn CẠNH ĐÀI MÓNG cần căn chỉnh (Nhấn Esc để thoát)"));
			}
			else
			{
				textToFormat = "CĂN MÉP ĐÀI: Bước 1 - Click chọn CẠNH ĐÀI MÓNG cần căn chỉnh (Nhấn Esc để thoát)";
			}
			FormattedText formattedText22 = new FormattedText(textToFormat, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 10.5, Brushes.White, 1.0);
			Rect rectangle12 = new Rect((ActualWidth - formattedText22.Width - 24.0) * 0.5, 16.0, formattedText22.Width + 24.0, 28.0);
			drawingContext_0.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(230, 2, 132, 199)), null, rectangle12, 6.0, 6.0);
			drawingContext_0.DrawText(formattedText22, new Point(rectangle12.Left + 12.0, rectangle12.Top + 6.0));
			Pen pen29 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 3.5);
			Pen pen30 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.0)
			{
				DashStyle = DashStyles.Dash
			};
			if (alignSelectedCap != null)
			{
				List<HtVec> boundaryPolygon2 = alignSelectedCap.GetBoundaryPolygon();
				StreamGeometry streamGeometry9 = new StreamGeometry();
				using (StreamGeometryContext streamGeometryContext9 = streamGeometry9.Open())
				{
					Point startPoint4 = MSIcZwI8Jmu(boundaryPolygon2[0].X, boundaryPolygon2[0].Y);
					streamGeometryContext9.BeginFigure(startPoint4, isFilled: true, isClosed: true);
					for (int num112 = 1; num112 < boundaryPolygon2.Count; num112++)
					{
						streamGeometryContext9.LineTo(MSIcZwI8Jmu(boundaryPolygon2[num112].X, boundaryPolygon2[num112].Y), isStroked: true, isSmoothJoin: false);
					}
				}
				((Freezable)streamGeometry9).Freeze();
				drawingContext_0.DrawGeometry(null, pen30, streamGeometry9);
				if (ViewModel.AlignCapEdgeStep == 2 && ViewModel.AlignPickedEdgeLine.HasValue)
				{
					(double, double, double, double) value = ViewModel.AlignPickedEdgeLine.Value;
					Point point18 = MSIcZwI8Jmu(value.Item1, value.Item2);
					Point point19 = MSIcZwI8Jmu(value.Item3, value.Item4);
					drawingContext_0.DrawLine(pen29, point18, point19);
				}
			}
		}
		if (foundationEngine.SingleFootings.Count > 0 && (ViewModel.IsModule10SingleFooting || ViewModel.IsDockTabFoundationActive || !ViewModel.IsModule8Foundation))
		{
			xXfcPE4xbyK(drawingContext_0, foundationEngine);
		}
	}

	private void xXfcPE4xbyK(DrawingContext drawingContext_0, FoundationWorkspace foundationWorkspace_0)
	{
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		if (foundationWorkspace_0.SingleFootings == null || foundationWorkspace_0.SingleFootings.Count == 0)
		{
			return;
		}
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.8);
		Brush brush = new SolidColorBrush(Color.FromArgb(170, 15, 23, 42));
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.5);
		Brush brush2 = new SolidColorBrush(Color.FromArgb(200, 30, 41, 59));
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromArgb(120, 56, 189, 248)), 1.0)
		{
			DashStyle = DashStyles.Dash
		};
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(239, 68, 68)), 2.0);
		Pen pen5 = new Pen(new SolidColorBrush(Color.FromRgb(52, 211, 153)), 2.0);
		((Freezable)pen).Freeze();
		((Freezable)brush).Freeze();
		((Freezable)pen2).Freeze();
		((Freezable)brush2).Freeze();
		((Freezable)pen3).Freeze();
		((Freezable)pen4).Freeze();
		((Freezable)pen5).Freeze();
		Brush brush3 = new SolidColorBrush(Color.FromRgb(56, 189, 248));
		Brush brush4 = new SolidColorBrush(Color.FromRgb(245, 158, 11));
		Brush brush5 = new SolidColorBrush(Color.FromRgb(52, 211, 153));
		Brush brush6 = new SolidColorBrush(Color.FromRgb(239, 68, 68));
		Brush brush7 = new SolidColorBrush(Color.FromRgb(148, 163, 184));
		((Freezable)brush3).Freeze();
		((Freezable)brush4).Freeze();
		((Freezable)brush5).Freeze();
		((Freezable)brush6).Freeze();
		((Freezable)brush7).Freeze();
		foreach (IsolatedFootingDesignRow singleFooting in foundationWorkspace_0.SingleFootings)
		{
			Point val = MSIcZwI8Jmu(singleFooting.X, singleFooting.Y);
			double num = singleFooting.Ly * QuVcRyaqDjK;
			double num2 = singleFooting.Lx * QuVcRyaqDjK;
			Rect rectangle = new Rect(val.X - num2 * 0.5, val.Y - num * 0.5, num2, num);
			bool flag;
			Pen pen6;
			if (flag = singleFooting == foundationWorkspace_0.SelectedSingleFooting)
			{
				pen6 = pen2;
			}
			else if (singleFooting.Status == "DAT")
			{
				pen6 = pen5;
			}
			else
			{
				pen6 = ((!(singleFooting.Status == "KO DAT")) ? pen : pen4);
			}
			Brush brush8 = (flag ? brush2 : brush);
			drawingContext_0.DrawRectangle(brush8, pen6, rectangle);
			drawingContext_0.DrawLine(pen3, rectangle.TopLeft, rectangle.BottomRight);
			drawingContext_0.DrawLine(pen3, rectangle.BottomLeft, rectangle.TopRight);
			FormattedText formattedText = new FormattedText($"{singleFooting.Name} ({singleFooting.Lx:F2}x{singleFooting.Ly:F2}m)", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, flag ? brush4 : brush3, 1.0);
			drawingContext_0.DrawText(formattedText, new Point(rectangle.Left + 4.0, rectangle.Top + 3.0));
			if (singleFooting.Status != "CHUA TINH")
			{
				Brush foreground = (singleFooting.IsPass ? brush5 : brush6);
				FormattedText formattedText2 = new FormattedText($"{singleFooting.Status} | pmax={singleFooting.Pmax:F1}/{singleFooting.SoilCapacityRtc * 1.2:F0} kPa | S={singleFooting.SettlementMm:F1}mm", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, foreground, 1.0);
				drawingContext_0.DrawText(formattedText2, new Point(rectangle.Left + 4.0, rectangle.Bottom - formattedText2.Height - 3.0));
				if (!string.IsNullOrEmpty(singleFooting.RebarChosenX) && singleFooting.RebarChosenX != "-")
				{
					FormattedText formattedText3 = new FormattedText("X:" + singleFooting.RebarChosenX.Split(' ')[0] + "  Y:" + singleFooting.RebarChosenY.Split(' ')[0], CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.0, brush7, 1.0);
					drawingContext_0.DrawText(formattedText3, new Point(rectangle.Left + 4.0, rectangle.Top + formattedText.Height + 5.0));
				}
			}
		}
	}

	private void PvHcP4CrtZu(DrawingContext drawingContext_0, FoundationWorkspace foundationWorkspace_0)
	{
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_084d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_086d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_088d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08df: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_0924: Unknown result type (might be due to invalid IL or missing references)
		//IL_092e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_093a: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9d: Unknown result type (might be due to invalid IL or missing references)
		List<HtShellQuad> capMeshQuads = foundationWorkspace_0.CapMeshQuads;
		if (capMeshQuads.Count == 0 || ViewModel == null)
		{
			return;
		}
		string tlFG79yuA91;
		if (foundationWorkspace_0.ShowCapStressContour || ViewModel.SelectedForceComponent == "Soil" || foundationWorkspace_0.DisplayMode == "Soil")
		{
			tlFG79yuA91 = "Soil";
		}
		else if (ViewModel.IsForceShellMyy || foundationWorkspace_0.DisplayMode == "shellMyy")
		{
			tlFG79yuA91 = "shellMyy";
		}
		else if (!ViewModel.IsForceShellMxy && !(foundationWorkspace_0.DisplayMode == "shellMxy"))
		{
			if (ViewModel.IsForceShellUz || foundationWorkspace_0.DisplayMode == "shellUz")
			{
				tlFG79yuA91 = "shellUz";
			}
			else if (ViewModel.IsForceShellMxx || foundationWorkspace_0.DisplayMode == "shellMxx")
			{
				tlFG79yuA91 = "shellMxx";
			}
			else
			{
				tlFG79yuA91 = "Soil";
			}
		}
		else
		{
			tlFG79yuA91 = "shellMxy";
		}
		string string_ = tlFG79yuA91 switch
		{
			"shellMyy" => "Myy (Uốn Y đài)", 
			"shellUz" => "Uz (Độ lún đài)", 
			"shellMxy" => "Mxy (Xoắn đài)", 
			"Soil" => "σ — Phản lực nền", 
			_ => "Mxx (Uốn X đài)", 
		};
		string text = tlFG79yuA91;
		string text2;
		if (text == "shellUz")
		{
			text2 = "mm";
		}
		else
		{
			text2 = ((!(text == "Soil")) ? "kNm/m" : "kPa");
		}
		string string_2 = text2;
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
		foreach (HtShellQuad item in capMeshQuads)
		{
			(double, double)[] array = new (double, double)[4] { item.P1, item.P2, item.P3, item.P4 };
			for (int i = 0; i < 4; i++)
			{
				double cornerValue = item.GetCornerValue(tlFG79yuA91, i);
				string key = j4KcRfCj47e(array[i].Item1, array[i].Item2);
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = 0.0;
					dictionary2[key] = 0;
				}
				dictionary[key] += cornerValue;
				dictionary2[key]++;
			}
		}
		Dictionary<string, double> dictionary3 = new Dictionary<string, double>();
		foreach (KeyValuePair<string, double> item2 in dictionary)
		{
			dictionary3[item2.Key] = item2.Value / (double)dictionary2[item2.Key];
		}
		double sVXG7xDxub1 = ((dictionary3.Count <= 0) ? capMeshQuads.Min((HtShellQuad q) => q.GetValue(tlFG79yuA91)) : dictionary3.Values.Min());
		double wtfG7msCyHM = ((dictionary3.Count <= 0) ? capMeshQuads.Max((HtShellQuad q) => q.GetValue(tlFG79yuA91)) : dictionary3.Values.Max());
		if (!(Math.Abs(wtfG7msCyHM - sVXG7xDxub1) >= 0.1))
		{
			wtfG7msCyHM = sVXG7xDxub1 + 1.0;
		}
		Dictionary<int, List<HtShellQuad>> dictionary4 = (from q in capMeshQuads
			group q by q.CapId).ToDictionary((IGrouping<int, HtShellQuad> g) => g.Key, (IGrouping<int, HtShellQuad> g) => g.ToList());
		Pen pen = ((!foundationWorkspace_0.ShowCapMesh) ? null : new Pen(new SolidColorBrush(Color.FromArgb(50, 0, 0, 0)), 0.65));
		if (pen != null)
		{
			((Freezable)pen).Freeze();
		}
		foreach (HtPileCapModel pileCap in foundationWorkspace_0.PileCaps)
		{
			if (!dictionary4.TryGetValue(pileCap.Id, out var value) || value.Count == 0)
			{
				continue;
			}
			List<HtVec> boundaryPolygon = pileCap.GetBoundaryPolygon();
			if (boundaryPolygon.Count < 3)
			{
				continue;
			}
			StreamGeometry streamGeometry = new StreamGeometry
			{
				FillRule = FillRule.EvenOdd
			};
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(MSIcZwI8Jmu(boundaryPolygon[0].X, boundaryPolygon[0].Y), isFilled: true, isClosed: true);
				for (int num = 1; num < boundaryPolygon.Count; num++)
				{
					streamGeometryContext.LineTo(MSIcZwI8Jmu(boundaryPolygon[num].X, boundaryPolygon[num].Y), isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry).Freeze();
			double m0lG7clLmc7 = boundaryPolygon.Min((HtVec p) => p.X);
			double num2 = boundaryPolygon.Max((HtVec p) => p.X);
			double num3 = boundaryPolygon.Min((HtVec p) => p.Y);
			double wfvG73ygwCU = boundaryPolygon.Max((HtVec p) => p.Y);
			double num4 = num2 - m0lG7clLmc7;
			double num5 = wfvG73ygwCU - num3;
			if (num4 < 0.0001 || num5 < 0.0001)
			{
				continue;
			}
			double vREG7jqg5Tf = Math.Max(50.0, Math.Min(180.0, QuVcRyaqDjK));
			int eKKG7No3y6H = (int)Math.Ceiling(num4 * vREG7jqg5Tf) + 1;
			int x2DG7Tqm700 = (int)Math.Ceiling(num5 * vREG7jqg5Tf) + 1;
			int[] NSrG7ZdinCm = new int[eKKG7No3y6H * x2DG7Tqm700];
			foreach (HtShellQuad item3 in value)
			{
				string key2 = j4KcRfCj47e(item3.P1.X, item3.P1.Y);
				string key3 = j4KcRfCj47e(item3.P2.X, item3.P2.Y);
				string key4 = j4KcRfCj47e(item3.P3.X, item3.P3.Y);
				string key5 = j4KcRfCj47e(item3.P4.X, item3.P4.Y);
				double vA = ((!dictionary3.TryGetValue(key2, out var value2)) ? item3.GetCornerValue(tlFG79yuA91, 0) : value2);
				double vB = (dictionary3.TryGetValue(key3, out var value3) ? value3 : item3.GetCornerValue(tlFG79yuA91, 1));
				double num6 = (dictionary3.TryGetValue(key4, out var value4) ? value4 : item3.GetCornerValue(tlFG79yuA91, 2));
				double vC = ((!dictionary3.TryGetValue(key5, out var value5)) ? item3.GetCornerValue(tlFG79yuA91, 3) : value5);
				APDG7lwoCC8(item3.P1, item3.P2, item3.P3, vA, vB, num6);
				double num7 = Math.Abs(item3.P4.X - item3.P3.X) + Math.Abs(item3.P4.Y - item3.P3.Y);
				double num8 = Math.Abs(item3.P4.X - item3.P1.X) + Math.Abs(item3.P4.Y - item3.P1.Y);
				if (num7 > 0.0001 && num8 > 0.0001)
				{
					APDG7lwoCC8(item3.P1, item3.P3, item3.P4, vA, num6, vC);
				}
			}
			BitmapSource bitmapSource = BitmapSource.Create(eKKG7No3y6H, x2DG7Tqm700, 96.0, 96.0, PixelFormats.Bgra32, null, NSrG7ZdinCm, eKKG7No3y6H * 4);
			((Freezable)bitmapSource).Freeze();
			double num9 = (double)eKKG7No3y6H / vREG7jqg5Tf;
			double num10 = (double)x2DG7Tqm700 / vREG7jqg5Tf;
			Point val = MSIcZwI8Jmu(m0lG7clLmc7, wfvG73ygwCU);
			Point val2 = MSIcZwI8Jmu(m0lG7clLmc7 + num9, wfvG73ygwCU - num10);
			Rect rectangle = new Rect(val, val2);
			drawingContext_0.PushClip(streamGeometry);
			drawingContext_0.DrawImage(bitmapSource, rectangle);
			if (pen != null)
			{
				foreach (HtShellQuad item4 in value)
				{
					Point val3 = MSIcZwI8Jmu(item4.P1.X, item4.P1.Y);
					Point val4 = MSIcZwI8Jmu(item4.P2.X, item4.P2.Y);
					Point val5 = MSIcZwI8Jmu(item4.P3.X, item4.P3.Y);
					Point val6 = MSIcZwI8Jmu(item4.P4.X, item4.P4.Y);
					if (Math.Abs(item4.P4.X - item4.P3.X) >= 1E-05 || !(Math.Abs(item4.P4.Y - item4.P3.Y) < 1E-05))
					{
						drawingContext_0.DrawLine(pen, val3, val4);
						drawingContext_0.DrawLine(pen, val4, val5);
						drawingContext_0.DrawLine(pen, val5, val6);
						drawingContext_0.DrawLine(pen, val6, val3);
					}
					else
					{
						drawingContext_0.DrawLine(pen, val3, val4);
						drawingContext_0.DrawLine(pen, val4, val5);
						drawingContext_0.DrawLine(pen, val5, val3);
					}
				}
			}
			drawingContext_0.Pop();
			void APDG7lwoCC8((double X, double Y) pA, (double X, double Y) pB, (double X, double Y) pC, double num36, double num37, double num38)
			{
				double num21 = (pB.Y - pC.Y) * (pA.X - pC.X) + (pC.X - pB.X) * (pA.Y - pC.Y);
				if (Math.Abs(num21) >= 1E-12)
				{
					double num22 = Math.Min(pA.X, Math.Min(pB.X, pC.X)) - 1.0 / vREG7jqg5Tf;
					double num23 = Math.Max(pA.X, Math.Max(pB.X, pC.X)) + 1.0 / vREG7jqg5Tf;
					double num24 = Math.Min(pA.Y, Math.Min(pB.Y, pC.Y)) - 1.0 / vREG7jqg5Tf;
					double num25 = Math.Max(pA.Y, Math.Max(pB.Y, pC.Y)) + 1.0 / vREG7jqg5Tf;
					int num26 = Math.Max(0, Math.Min(eKKG7No3y6H - 1, (int)Math.Floor((num22 - m0lG7clLmc7) * vREG7jqg5Tf)));
					int num27 = Math.Max(0, Math.Min(eKKG7No3y6H - 1, (int)Math.Ceiling((num23 - m0lG7clLmc7) * vREG7jqg5Tf)));
					int num28 = Math.Max(0, Math.Min(x2DG7Tqm700 - 1, (int)Math.Floor((wfvG73ygwCU - num25) * vREG7jqg5Tf)));
					int num29 = Math.Max(0, Math.Min(x2DG7Tqm700 - 1, (int)Math.Ceiling((wfvG73ygwCU - num24) * vREG7jqg5Tf)));
					for (int j = num28; j <= num29; j++)
					{
						double num30 = wfvG73ygwCU - ((double)j + 0.5) / vREG7jqg5Tf;
						int num31 = j * eKKG7No3y6H;
						for (int k = num26; k <= num27; k++)
						{
							double num32 = m0lG7clLmc7 + ((double)k + 0.5) / vREG7jqg5Tf;
							double num33 = ((pB.Y - pC.Y) * (num32 - pC.X) + (pC.X - pB.X) * (num30 - pC.Y)) / num21;
							double num34 = ((pC.Y - pA.Y) * (num32 - pC.X) + (pA.X - pC.X) * (num30 - pC.Y)) / num21;
							double num35 = 1.0 - num33 - num34;
							if (!(num33 < -0.002) && num34 >= -0.002 && num35 >= -0.002)
							{
								Color color_ = eoEcPjDehYj(num33 * num36 + num34 * num37 + num35 * num38, sVXG7xDxub1, wtfG7msCyHM);
								NSrG7ZdinCm[num31 + k] = G95cP974SWO(color_, 240);
							}
						}
					}
				}
			}
		}
		foreach (HtStripFootingModel stripFooting in foundationWorkspace_0.StripFootings)
		{
			int key6 = 5000 + stripFooting.Id;
			if (!dictionary4.TryGetValue(key6, out var value6) || value6.Count == 0)
			{
				continue;
			}
			List<HtVec> slabBoundary = stripFooting.SlabBoundary;
			if (slabBoundary == null || slabBoundary.Count < 3)
			{
				continue;
			}
			StreamGeometry streamGeometry2 = new StreamGeometry
			{
				FillRule = FillRule.EvenOdd
			};
			using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
			{
				streamGeometryContext2.BeginFigure(MSIcZwI8Jmu(slabBoundary[0].X, slabBoundary[0].Y), isFilled: true, isClosed: true);
				for (int num11 = 1; num11 < slabBoundary.Count; num11++)
				{
					streamGeometryContext2.LineTo(MSIcZwI8Jmu(slabBoundary[num11].X, slabBoundary[num11].Y), isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry2).Freeze();
			double rc5G7JZLAds = slabBoundary.Min((HtVec p) => p.X);
			double num12 = slabBoundary.Max((HtVec p) => p.X);
			double num13 = slabBoundary.Min((HtVec p) => p.Y);
			double zSIG7bieM25 = slabBoundary.Max((HtVec p) => p.Y);
			double num14 = num12 - rc5G7JZLAds;
			double num15 = zSIG7bieM25 - num13;
			if (num14 < 0.0001 || num15 < 0.0001)
			{
				continue;
			}
			double nxuG7PhtYPp = Math.Max(50.0, Math.Min(180.0, QuVcRyaqDjK));
			int diMG7Rdlvqk = (int)Math.Ceiling(num14 * nxuG7PhtYPp) + 1;
			int IqoG7DIJXpE = (int)Math.Ceiling(num15 * nxuG7PhtYPp) + 1;
			int[] bpWG7vLQw6F = new int[diMG7Rdlvqk * IqoG7DIJXpE];
			foreach (HtShellQuad item5 in value6)
			{
				string key7 = j4KcRfCj47e(item5.P1.X, item5.P1.Y);
				string key8 = j4KcRfCj47e(item5.P2.X, item5.P2.Y);
				string key9 = j4KcRfCj47e(item5.P3.X, item5.P3.Y);
				string key10 = j4KcRfCj47e(item5.P4.X, item5.P4.Y);
				double vA2 = (dictionary3.TryGetValue(key7, out var value7) ? value7 : item5.GetCornerValue(tlFG79yuA91, 0));
				double vB2 = ((!dictionary3.TryGetValue(key8, out var value8)) ? item5.GetCornerValue(tlFG79yuA91, 1) : value8);
				double num16 = (dictionary3.TryGetValue(key9, out var value9) ? value9 : item5.GetCornerValue(tlFG79yuA91, 2));
				double vC2 = (dictionary3.TryGetValue(key10, out var value10) ? value10 : item5.GetCornerValue(tlFG79yuA91, 3));
				BeQG7MHKiuJ(item5.P1, item5.P2, item5.P3, vA2, vB2, num16);
				double num17 = Math.Abs(item5.P4.X - item5.P3.X) + Math.Abs(item5.P4.Y - item5.P3.Y);
				double num18 = Math.Abs(item5.P4.X - item5.P1.X) + Math.Abs(item5.P4.Y - item5.P1.Y);
				if (num17 > 0.0001 && num18 > 0.0001)
				{
					BeQG7MHKiuJ(item5.P1, item5.P3, item5.P4, vA2, num16, vC2);
				}
			}
			BitmapSource bitmapSource2 = BitmapSource.Create(diMG7Rdlvqk, IqoG7DIJXpE, 96.0, 96.0, PixelFormats.Bgra32, null, bpWG7vLQw6F, diMG7Rdlvqk * 4);
			((Freezable)bitmapSource2).Freeze();
			double num19 = (double)diMG7Rdlvqk / nxuG7PhtYPp;
			double num20 = (double)IqoG7DIJXpE / nxuG7PhtYPp;
			Point val7 = MSIcZwI8Jmu(rc5G7JZLAds, zSIG7bieM25);
			Point val8 = MSIcZwI8Jmu(rc5G7JZLAds + num19, zSIG7bieM25 - num20);
			Rect rectangle2 = new Rect(val7, val8);
			drawingContext_0.PushClip(streamGeometry2);
			drawingContext_0.DrawImage(bitmapSource2, rectangle2);
			if (pen != null)
			{
				foreach (HtShellQuad item6 in value6)
				{
					Point val9 = MSIcZwI8Jmu(item6.P1.X, item6.P1.Y);
					Point val10 = MSIcZwI8Jmu(item6.P2.X, item6.P2.Y);
					Point val11 = MSIcZwI8Jmu(item6.P3.X, item6.P3.Y);
					Point val12 = MSIcZwI8Jmu(item6.P4.X, item6.P4.Y);
					if (Math.Abs(item6.P4.X - item6.P3.X) >= 1E-05 || !(Math.Abs(item6.P4.Y - item6.P3.Y) < 1E-05))
					{
						drawingContext_0.DrawLine(pen, val9, val10);
						drawingContext_0.DrawLine(pen, val10, val11);
						drawingContext_0.DrawLine(pen, val11, val12);
						drawingContext_0.DrawLine(pen, val12, val9);
					}
					else
					{
						drawingContext_0.DrawLine(pen, val9, val10);
						drawingContext_0.DrawLine(pen, val10, val11);
						drawingContext_0.DrawLine(pen, val11, val9);
					}
				}
			}
			drawingContext_0.Pop();
			void BeQG7MHKiuJ((double X, double Y) pA, (double X, double Y) pB, (double X, double Y) pC, double num36, double num37, double num38)
			{
				double num21 = (pB.Y - pC.Y) * (pA.X - pC.X) + (pC.X - pB.X) * (pA.Y - pC.Y);
				if (Math.Abs(num21) >= 1E-12)
				{
					double num22 = Math.Min(pA.X, Math.Min(pB.X, pC.X)) - 1.0 / nxuG7PhtYPp;
					double num23 = Math.Max(pA.X, Math.Max(pB.X, pC.X)) + 1.0 / nxuG7PhtYPp;
					double num24 = Math.Min(pA.Y, Math.Min(pB.Y, pC.Y)) - 1.0 / nxuG7PhtYPp;
					double num25 = Math.Max(pA.Y, Math.Max(pB.Y, pC.Y)) + 1.0 / nxuG7PhtYPp;
					int num26 = Math.Max(0, Math.Min(diMG7Rdlvqk - 1, (int)Math.Floor((num22 - rc5G7JZLAds) * nxuG7PhtYPp)));
					int num27 = Math.Max(0, Math.Min(diMG7Rdlvqk - 1, (int)Math.Ceiling((num23 - rc5G7JZLAds) * nxuG7PhtYPp)));
					int num28 = Math.Max(0, Math.Min(IqoG7DIJXpE - 1, (int)Math.Floor((zSIG7bieM25 - num25) * nxuG7PhtYPp)));
					int num29 = Math.Max(0, Math.Min(IqoG7DIJXpE - 1, (int)Math.Ceiling((zSIG7bieM25 - num24) * nxuG7PhtYPp)));
					for (int j = num28; j <= num29; j++)
					{
						double num30 = zSIG7bieM25 - ((double)j + 0.5) / nxuG7PhtYPp;
						int num31 = j * diMG7Rdlvqk;
						for (int k = num26; k <= num27; k++)
						{
							double num32 = rc5G7JZLAds + ((double)k + 0.5) / nxuG7PhtYPp;
							double num33 = ((pB.Y - pC.Y) * (num32 - pC.X) + (pC.X - pB.X) * (num30 - pC.Y)) / num21;
							double num34 = ((pC.Y - pA.Y) * (num32 - pC.X) + (pA.X - pC.X) * (num30 - pC.Y)) / num21;
							double num35 = 1.0 - num33 - num34;
							if (!(num33 < -0.002) && num34 >= -0.002 && num35 >= -0.002)
							{
								Color color_ = eoEcPjDehYj(num33 * num36 + num34 * num37 + num35 * num38, sVXG7xDxub1, wtfG7msCyHM);
								bpWG7vLQw6F[num31 + k] = G95cP974SWO(color_, 240);
							}
						}
					}
				}
			}
		}
		ohNcPoYReyG(drawingContext_0, string_, string_2, sVXG7xDxub1, wtfG7msCyHM);
	}

	private void ohNcPoYReyG(DrawingContext drawingContext_0, string string_1, string string_2, double double_4, double double_5)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		double num = 286.0;
		double num2 = 14.0;
		double num3 = 14.0;
		double num4 = 36.0;
		drawingContext_0.DrawRoundedRectangle(rectangle: new Rect(6.0, 18.0, 302.0, 50.0), brush: new SolidColorBrush(Color.FromArgb(225, 15, 23, 42)), pen: new Pen(new SolidColorBrush(Color.FromRgb(51, 65, 85)), 1.0), radiusX: 4.0, radiusY: 4.0);
		Color[] tGJcJUjlYy = TGJcJUjlYy4;
		double num5 = num / (double)tGJcJUjlYy.Length;
		for (int i = 0; i < tGJcJUjlYy.Length; i++)
		{
			drawingContext_0.DrawRectangle(rectangle: new Rect(num3 + (double)i * num5, num4, num5, num2), brush: new SolidColorBrush(tGJcJUjlYy[i]), pen: new Pen(new SolidColorBrush(Color.FromArgb(60, 0, 0, 0)), 0.5));
		}
		FormattedText formattedText = new FormattedText(string_1 + " (" + string_2 + ")", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 9.5, Brushes.White, 1.0);
		drawingContext_0.DrawText(formattedText, new Point(num3, num4 - formattedText.Height - 3.0));
		if (double_4 >= -1E-06 || !(double_5 > 1E-06))
		{
			double num6 = Math.Max(0.0001, double_5 - double_4);
			FormattedText formattedText2 = new FormattedText($"{double_4:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.0);
			FormattedText formattedText3 = new FormattedText($"{double_4 + num6 * 0.25:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.0, new SolidColorBrush(Color.FromRgb(163, 230, 53)), 1.0);
			FormattedText formattedText4 = new FormattedText($"{double_4 + num6 * 0.5:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(34, 197, 94)), 1.0);
			FormattedText formattedText5 = new FormattedText($"{double_4 + num6 * 0.75:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.0, new SolidColorBrush(Color.FromRgb(6, 182, 212)), 1.0);
			FormattedText formattedText6 = new FormattedText($"+{double_5:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(37, 99, 235)), 1.0);
			drawingContext_0.DrawText(formattedText2, new Point(num3, num4 + num2 + 2.0));
			drawingContext_0.DrawText(formattedText3, new Point(num3 + num * 0.25 - formattedText3.Width / 2.0, num4 + num2 + 2.0));
			drawingContext_0.DrawText(formattedText4, new Point(num3 + num * 0.5 - formattedText4.Width / 2.0, num4 + num2 + 2.0));
			drawingContext_0.DrawText(formattedText5, new Point(num3 + num * 0.75 - formattedText5.Width / 2.0, num4 + num2 + 2.0));
			drawingContext_0.DrawText(formattedText6, new Point(num3 + num - formattedText6.Width, num4 + num2 + 2.0));
		}
		else
		{
			FormattedText formattedText7 = new FormattedText($"{double_4:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(217, 70, 239)), 1.0);
			FormattedText formattedText8 = new FormattedText($"{double_4 * 0.5:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.0, new SolidColorBrush(Color.FromRgb(239, 68, 68)), 1.0);
			FormattedText formattedText9 = new FormattedText("0.0", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(250, 204, 21)), 1.0);
			FormattedText formattedText10 = new FormattedText($"{double_5 * 0.5:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.0, new SolidColorBrush(Color.FromRgb(34, 197, 94)), 1.0);
			FormattedText formattedText11 = new FormattedText($"+{double_5:F1}", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(37, 99, 235)), 1.0);
			drawingContext_0.DrawText(formattedText7, new Point(num3, num4 + num2 + 2.0));
			drawingContext_0.DrawText(formattedText8, new Point(num3 + num * 0.25 - formattedText8.Width / 2.0, num4 + num2 + 2.0));
			drawingContext_0.DrawText(formattedText9, new Point(num3 + num * 0.5 - formattedText9.Width / 2.0, num4 + num2 + 2.0));
			drawingContext_0.DrawText(formattedText10, new Point(num3 + num * 0.75 - formattedText10.Width / 2.0, num4 + num2 + 2.0));
			drawingContext_0.DrawText(formattedText11, new Point(num3 + num - formattedText11.Width, num4 + num2 + 2.0));
		}
	}

	private void GR7cPkuEw3u(DrawingContext drawingContext_0)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		double num = 14.0;
		double num2 = ActualHeight - 34.0;
		if (num2 < 40.0)
		{
			num2 = 40.0;
		}
		Rect rectangle = new Rect(num, num2, 450.0, 24.0);
		Brush brush = new SolidColorBrush(Color.FromArgb(225, 11, 17, 27));
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(30, 41, 59)), 1.0);
		((Freezable)brush).Freeze();
		((Freezable)pen).Freeze();
		drawingContext_0.DrawRoundedRectangle(brush, pen, rectangle, 4.0, 4.0);
		double num3 = num + 10.0;
		double num4 = num2 + 5.0;
		Brush brush2 = new SolidColorBrush(Color.FromArgb(180, 71, 85, 105));
		Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(203, 213, 225)), 1.0);
		((Freezable)brush2).Freeze();
		((Freezable)pen2).Freeze();
		drawingContext_0.DrawRectangle(brush2, pen2, new Rect(num3, num4 + 2.0, 9.0, 9.0));
		num3 += 13.0;
		FormattedText formattedText = new FormattedText("Suon dam DM", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.5, new SolidColorBrush(Color.FromRgb(203, 213, 225)), 1.0);
		drawingContext_0.DrawText(formattedText, new Point(num3, num4));
		num3 += formattedText.Width + 14.0;
		Brush brush3 = new SolidColorBrush(Color.FromArgb(50, 14, 165, 233));
		Pen pen3 = new Pen(new SolidColorBrush(Color.FromRgb(56, 189, 248)), 1.0)
		{
			DashStyle = DashStyles.Dash
		};
		((Freezable)brush3).Freeze();
		((Freezable)pen3).Freeze();
		drawingContext_0.DrawRectangle(brush3, pen3, new Rect(num3, num4 + 2.0, 9.0, 9.0));
		num3 += 13.0;
		FormattedText formattedText2 = new FormattedText("Ban mong canh", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.5, new SolidColorBrush(Color.FromRgb(186, 230, 253)), 1.0);
		drawingContext_0.DrawText(formattedText2, new Point(num3, num4));
		num3 += formattedText2.Width + 14.0;
		Pen pen4 = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 2.0);
		((Freezable)pen4).Freeze();
		drawingContext_0.DrawLine(pen4, new Point(num3, num4 + 6.0), new Point(num3 + 11.0, num4 + 6.0));
		num3 += 15.0;
		FormattedText formattedText3 = new FormattedText("Vat 45 do o dat - Cot", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, EqmcJVN4PtL, 8.5, new SolidColorBrush(Color.FromRgb(251, 191, 36)), 1.0);
		drawingContext_0.DrawText(formattedText3, new Point(num3, num4));
		num3 += formattedText3.Width + 14.0;
		Brush brush4 = new SolidColorBrush(Color.FromRgb(224, 108, 117));
		Pen pen5 = new Pen(Brushes.White, 1.0);
		((Freezable)brush4).Freeze();
		((Freezable)pen5).Freeze();
		drawingContext_0.DrawRectangle(brush4, pen5, new Rect(num3, num4 + 2.0, 9.0, 9.0));
		num3 += 13.0;
		FormattedText formattedText4 = new FormattedText("Cot BTCT", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, krwcRztryrx, 8.5, new SolidColorBrush(Color.FromRgb(241, 245, 249)), 1.0);
		drawingContext_0.DrawText(formattedText4, new Point(num3, num4));
	}

	private void eqxcPAAIqoM(DrawingContext drawingContext_0, FoundationWorkspace foundationWorkspace_0, Brush brush_0, Pen pen_0, Pen pen_1, double double_4, double double_5)
	{
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		if (foundationWorkspace_0.ShowStripMiters && foundationWorkspace_0.AllMiterLines.Count > 0)
		{
			foreach (var allMiterLine in foundationWorkspace_0.AllMiterLines)
			{
				Point point = MSIcZwI8Jmu(allMiterLine.X1, allMiterLine.Y1);
				Point point2 = MSIcZwI8Jmu(allMiterLine.X2, allMiterLine.Y2);
				drawingContext_0.DrawLine(pen_1, point, point2);
			}
		}
		Pen pen;
		if (foundationWorkspace_0.ExteriorFlangeRingPolygon.Count < 3)
		{
			if (foundationWorkspace_0.StripOuterWingMode || foundationWorkspace_0.OuterPolygon.Count <= 0)
			{
				return;
			}
			List<(double, double)> list = new List<(double, double)>();
			using (IEnumerator<HtOuterVertex> enumerator2 = foundationWorkspace_0.OuterPolygon.GetEnumerator())
			{
				double x;
				double y;
				for (; enumerator2.MoveNext(); list.Add((x, y)))
				{
					HtOuterVertex current2 = enumerator2.Current;
					x = current2.X;
					y = current2.Y;
					string type = current2.Type;
					if (type != null)
					{
						int length = type.Length;
						if (length == 9)
						{
							char c = type[7];
							if (c == 'B')
							{
								if (type == "corner-BR")
								{
									x = current2.X + double_5;
									y = current2.Y - double_5;
									continue;
								}
								if (type == "corner-BL")
								{
									x = current2.X - double_5;
									y = current2.Y - double_5;
									continue;
								}
							}
							else if (c == 'T')
							{
								if (type == "corner-TL")
								{
									x = current2.X - double_5;
									y = current2.Y + double_5;
									continue;
								}
								if (type == "corner-TR")
								{
									x = current2.X + double_5;
									y = current2.Y + double_5;
									continue;
								}
							}
						}
						else if (length == 12)
						{
							char c = type[5];
							if (c == 'i')
							{
								if (type == "step-inner-R")
								{
									goto IL_0135;
								}
								if (type == "step-inner-L")
								{
									goto IL_0152;
								}
							}
							else if (c == 'o')
							{
								if (type == "step-outer-R")
								{
									goto IL_0135;
								}
								if (type == "step-outer-L")
								{
									goto IL_0152;
								}
							}
						}
					}
					x = current2.X - double_5;
					y = current2.Y - double_5;
					continue;
					IL_0135:
					x = current2.X + double_5;
					y = current2.Y - double_5;
					continue;
					IL_0152:
					x = current2.X - double_5;
					y = current2.Y - double_5;
				}
			}
			pen = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.8);
			pen.DashStyle = new DashStyle(new double[2] { 5.0, 3.0 }, 0.0);
			Pen pen2 = pen;
			((Freezable)pen2).Freeze();
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(MSIcZwI8Jmu(list[0].Item1, list[0].Item2), isFilled: true, isClosed: true);
				for (int i = 1; i < list.Count; i++)
				{
					streamGeometryContext.LineTo(MSIcZwI8Jmu(list[i].Item1, list[i].Item2), isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(null, pen2, streamGeometry);
			return;
		}
		pen = new Pen(new SolidColorBrush(Color.FromRgb(245, 158, 11)), 1.8);
		pen.DashStyle = new DashStyle(new double[2] { 5.0, 3.0 }, 0.0);
		Pen pen3 = pen;
		((Freezable)pen3).Freeze();
		StreamGeometry streamGeometry2 = new StreamGeometry();
		using (StreamGeometryContext streamGeometryContext2 = streamGeometry2.Open())
		{
			streamGeometryContext2.BeginFigure(MSIcZwI8Jmu(foundationWorkspace_0.ExteriorFlangeRingPolygon[0].X, foundationWorkspace_0.ExteriorFlangeRingPolygon[0].Y), isFilled: true, isClosed: true);
			for (int j = 1; j < foundationWorkspace_0.ExteriorFlangeRingPolygon.Count; j++)
			{
				streamGeometryContext2.LineTo(MSIcZwI8Jmu(foundationWorkspace_0.ExteriorFlangeRingPolygon[j].X, foundationWorkspace_0.ExteriorFlangeRingPolygon[j].Y), isStroked: true, isSmoothJoin: false);
			}
		}
		((Freezable)streamGeometry2).Freeze();
		drawingContext_0.DrawGeometry(null, pen3, streamGeometry2);
	}

	private void Y8kcPFigp6W(DrawingContext drawingContext_0, Pen pen_0, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.45;
		double num2 = 0.15;
		for (double num3 = double_8 + 0.3; num3 < double_9 - 0.2; num3 += num)
		{
			Point point = MSIcZwI8Jmu(num3, double_7);
			Point point2 = MSIcZwI8Jmu(num3, double_7 - num2);
			drawingContext_0.DrawLine(pen_0, point, point2);
			Point point3 = MSIcZwI8Jmu(num3, double_6);
			Point point4 = MSIcZwI8Jmu(num3, double_6 + num2);
			drawingContext_0.DrawLine(pen_0, point3, point4);
		}
		for (double num4 = double_10 + 0.3; num4 < double_11 - 0.2; num4 += num)
		{
			Point point5 = MSIcZwI8Jmu(double_4, num4);
			Point point6 = MSIcZwI8Jmu(double_4 + num2, num4);
			drawingContext_0.DrawLine(pen_0, point5, point6);
			Point point7 = MSIcZwI8Jmu(double_5, num4);
			Point point8 = MSIcZwI8Jmu(double_5 - num2, num4);
			drawingContext_0.DrawLine(pen_0, point7, point8);
		}
	}

	static HtFemCanvas()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		lN5cRIgPehf = DependencyProperty.Register("ViewModel", typeof(HTAnalysisViewModel), typeof(HtFemCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, S2VcZZCkdg9));
		aIicJnnhaBd = MgjcZJKIk2Y(190, 10, 15, 24);
		AV1cJseDOXI = new Color[6]
		{
			Color.FromRgb(34, 197, 94),
			Color.FromRgb(20, 184, 166),
			Color.FromRgb(6, 182, 212),
			Color.FromRgb(2, 132, 199),
			Color.FromRgb(37, 99, 235),
			Color.FromRgb(29, 78, 216)
		};
		L4WcJHbamkM = new Color[7]
		{
			Color.FromRgb(254, 240, 138),
			Color.FromRgb(250, 204, 21),
			Color.FromRgb(251, 191, 36),
			Color.FromRgb(249, 115, 22),
			Color.FromRgb(234, 88, 12),
			Color.FromRgb(239, 68, 68),
			Color.FromRgb(217, 70, 239)
		};
		TGJcJUjlYy4 = new Color[15]
		{
			Color.FromRgb(192, 38, 211),
			Color.FromRgb(185, 28, 28),
			Color.FromRgb(239, 68, 68),
			Color.FromRgb(234, 88, 12),
			Color.FromRgb(249, 115, 22),
			Color.FromRgb(251, 146, 60),
			Color.FromRgb(251, 191, 36),
			Color.FromRgb(250, 204, 21),
			Color.FromRgb(163, 230, 53),
			Color.FromRgb(34, 197, 94),
			Color.FromRgb(16, 185, 129),
			Color.FromRgb(6, 182, 212),
			Color.FromRgb(14, 165, 233),
			Color.FromRgb(37, 99, 235),
			Color.FromRgb(30, 58, 138)
		};
		jwrcJL41Or4 = TGJcJUjlYy4;
	}

	[CompilerGenerated]
	private void JE6cPYDsXj0(object sender, RoutedEventArgs e)
	{
		UpfcZDQhDFG();
	}

	[CompilerGenerated]
	private void dVRcPdYocFW(object sender, SizeChangedEventArgs e)
	{
		InvalidateVisual();
	}

	[CompilerGenerated]
	internal static string p8NcRVQgoJ9(double double_4, double double_5)
	{
		return $"{Math.Round(double_4, 3):F3}_{Math.Round(double_5, 3):F3}";
	}

	[CompilerGenerated]
	private bool gd2cRnJg6sm(HtPhysicalBeamDto htPhysicalBeamDto_0)
	{
		return htPhysicalBeamDto_0.Story == ViewModel.ActiveStory;
	}

	[CompilerGenerated]
	private bool dpucRsl0MPW(BeamChainMatchRow beamChainMatchRow_0)
	{
		if (beamChainMatchRow_0.StoryIndex == ViewModel.ActiveStory)
		{
			return true;
		}
		if (!(beamChainMatchRow_0.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW))
		{
			return false;
		}
		return tEVBk5Gb89e7Wet6HiBW.Story == ViewModel.ActiveStory;
	}

	[CompilerGenerated]
	private bool nrdcRHBBNHv(HtBeam htBeam_0)
	{
		return htBeam_0.Story == ViewModel.ActiveStory;
	}

	[CompilerGenerated]
	private bool Y6EcRLWm8VU(SlabDesignStrip slabDesignStrip_0)
	{
		return slabDesignStrip_0.Story == ViewModel.ActiveStory;
	}

	[CompilerGenerated]
	private bool pQAcRCpvGZB(HtColumn htColumn_0)
	{
		return htColumn_0.Story == ViewModel.ActiveStory;
	}

	[CompilerGenerated]
	private bool jJEcRii9k1O(HtLevel htLevel_0)
	{
		return htLevel_0.StoryIndex == ViewModel.ActiveStory;
	}

	[CompilerGenerated]
	private bool D6hcRePDP4L(HtBeam htBeam_0)
	{
		return htBeam_0.Story == ViewModel.ActiveStory;
	}

	[CompilerGenerated]
	private bool OtpcRlITN6v(HtSlab htSlab_0)
	{
		if (htSlab_0.Story != ViewModel.ActiveStory)
		{
			return false;
		}
		return htSlab_0.HasOpening;
	}

	[CompilerGenerated]
	private bool hb1cRMBEQGk(HtSlab htSlab_0)
	{
		if (htSlab_0.Story != ViewModel.ActiveStory)
		{
			return false;
		}
		return !htSlab_0.HasOpening;
	}

	[CompilerGenerated]
	private bool LHhcRmGiPut(HtColumn htColumn_0)
	{
		return htColumn_0.Story == ViewModel.ActiveStory;
	}

	[CompilerGenerated]
	private bool GQecRjaDALa(HtBeam htBeam_0)
	{
		return htBeam_0.Story == ViewModel.ActiveStory;
	}

	[CompilerGenerated]
	private bool VVncRNfUFgu(SlabDesignStrip slabDesignStrip_0)
	{
		return slabDesignStrip_0.Story == ViewModel.ActiveStory;
	}

	[CompilerGenerated]
	internal static string OuCcRBVBk1T(double double_4, double double_5)
	{
		return $"{Math.Round(double_4, 3):F3}_{Math.Round(double_5, 3):F3}";
	}

	[CompilerGenerated]
	internal static double XmfcRQB3I8Q(double double_4)
	{
		while (double_4 < 0.0)
		{
			double_4 += Math.PI * 2.0;
		}
		while (double_4 >= Math.PI * 2.0)
		{
			double_4 -= Math.PI * 2.0;
		}
		return double_4;
	}

	[CompilerGenerated]
	internal static double FaxcR6R20vm(double double_4)
	{
		while (double_4 < 0.0)
		{
			double_4 += Math.PI * 2.0;
		}
		while (double_4 >= Math.PI * 2.0)
		{
			double_4 -= Math.PI * 2.0;
		}
		return double_4;
	}

	[CompilerGenerated]
	internal static double xsccRrFBD8r(double double_4)
	{
		while (double_4 < 0.0)
		{
			double_4 += Math.PI * 2.0;
		}
		while (double_4 >= Math.PI * 2.0)
		{
			double_4 -= Math.PI * 2.0;
		}
		return double_4;
	}

	[CompilerGenerated]
	internal static string j4KcRfCj47e(double double_4, double double_5)
	{
		return $"{Math.Round(double_4, 3):F3}_{Math.Round(double_5, 3):F3}";
	}

	internal static bool thoZcJ6ty0uWUr2sbE8U()
	{
		return K8TiBQ6tILTlh73sEmD8 == null;
	}
}

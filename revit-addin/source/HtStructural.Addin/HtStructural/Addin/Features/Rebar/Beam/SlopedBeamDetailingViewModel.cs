using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using Microsoft.Win32;
using HtStructural.Addin.Features.Rebar.Beam.DamXien.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Beam;

public class SlopedBeamDetailingViewModel : ObservableObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass286_0
	{
		public SlopedBeamSpan uguZ9gr17XR;

		public double HOLZ9aGbukQ;

		public double m1;

		public double MQWZ9KoA3Fv;

		public double hU8Z9EYm6Og;

		public double bOIZ94KSfvM;

		public double IGWZ9oDdspw;

		public double m2;

		public double BosZ9kSPFvr;

		public double KDZZ9ANSFlQ;

		public double q3XZ9FS6Kb2;

		public SlopedBeamDetailingViewModel vjnZ9Yeup94;

		public double CrKZ9dvdqh8;

		private static _003C_003Ec__DisplayClass286_0 iF9vnCXRsNiBCwRHaji2;

		internal bool Jl9Z9WAweFo(SlopedBeamSpan s)
		{
			return s.Beam.Id == uguZ9gr17XR.Beam.Id;
		}

		internal bool KDJZ98XvkdG(SlopedBeamSpan s)
		{
			return s.Beam.Id != uguZ9gr17XR.Beam.Id;
		}

		internal double VyVZ95kPBOB(double x)
		{
			return HOLZ9aGbukQ + m1 * (x - MQWZ9KoA3Fv);
		}

		internal double HdjZ9uoRkAE(double x)
		{
			return hU8Z9EYm6Og + m1 * (x - bOIZ94KSfvM);
		}

		internal double veJZ91SyVci(double x)
		{
			return IGWZ9oDdspw + m2 * (x - BosZ9kSPFvr);
		}

		internal double I2CZ97pCmjK(double x)
		{
			return KDZZ9ANSFlQ + m2 * (x - q3XZ9FS6Kb2);
		}

		internal void OaAZ9OKOVyG(double xEdge, double yColTop, double yBeamTop, double yBeamBot, double yColBot, double beamStartX, double beamEndX)
		{
			if (xEdge < beamStartX - 2.0 || !(xEdge <= beamEndX + 2.0))
			{
				vjnZ9Yeup94.CanvasLines.Add(new CanvasLineItem
				{
					X1 = xEdge,
					Y1 = yColTop,
					X2 = xEdge,
					Y2 = yColBot,
					Stroke = Brushes.DarkGray,
					Thickness = 1.0
				});
				return;
			}
			vjnZ9Yeup94.CanvasLines.Add(new CanvasLineItem
			{
				X1 = xEdge,
				Y1 = yColTop,
				X2 = xEdge,
				Y2 = yBeamTop,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
			vjnZ9Yeup94.CanvasLines.Add(new CanvasLineItem
			{
				X1 = xEdge,
				Y1 = yBeamBot,
				X2 = xEdge,
				Y2 = yColBot,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
		}

		internal void glkZ9qu2QKy(int spanIndex, double startX, double startY, double angle, double length, double beamH, bool isRising)
		{
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_049a: Unknown result type (might be due to invalid IL or missing references)
			//IL_049c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass286_1 CS_0024_003C_003E8__locals49 = new _003C_003Ec__DisplayClass286_1();
			CS_0024_003C_003E8__locals49.HDdZxiiylVM = this;
			CS_0024_003C_003E8__locals49.f5AZxVV4LC8 = spanIndex;
			CS_0024_003C_003E8__locals49.ukkZxHNCLVe = angle;
			CS_0024_003C_003E8__locals49.X6NZxU0ANye = startX;
			CS_0024_003C_003E8__locals49.qStZxLIxWjG = isRising;
			CS_0024_003C_003E8__locals49.iceZxCLnMTA = startY;
			List<RebarSetModel> list = vjnZ9Yeup94.RebarList.Where((RebarSetModel r) => r.Type == BeamRebarType.Stirrup && r.StartSupportIndex <= CS_0024_003C_003E8__locals49.f5AZxVV4LC8 && r.EndSupportIndex >= CS_0024_003C_003E8__locals49.f5AZxVV4LC8 + 1).ToList();
			if (!list.Any())
			{
				return;
			}
			SlopedBeamSpan slopedBeamSpan2 = vjnZ9Yeup94.SelectedGroup.Spans[CS_0024_003C_003E8__locals49.f5AZxVV4LC8];
			bool flag = slopedBeamSpan2.StartElevation > slopedBeamSpan2.EndElevation;
			bool flag2 = slopedBeamSpan2.EndElevation > slopedBeamSpan2.StartElevation;
			CS_0024_003C_003E8__locals49.k00Zxn5gYCO = 0.0;
			for (int num = 0; num < CS_0024_003C_003E8__locals49.f5AZxVV4LC8; num++)
			{
				CS_0024_003C_003E8__locals49.k00Zxn5gYCO += vjnZ9Yeup94.SelectedGroup.Spans[num].ActualLength;
			}
			CS_0024_003C_003E8__locals49.fW2ZxsnFrZR = CS_0024_003C_003E8__locals49.k00Zxn5gYCO + length;
			List<SlopedBeamSupport> list2 = (from s in vjnZ9Yeup94.SelectedGroup.Supports
				where !(s.CenterParam <= CS_0024_003C_003E8__locals49.k00Zxn5gYCO + 100.0) && s.CenterParam < CS_0024_003C_003E8__locals49.fW2ZxsnFrZR - 100.0
				orderby s.CenterParam
				select s).ToList();
			List<Tuple<double, double, int>> list3 = new List<Tuple<double, double, int>>();
			double num2 = CS_0024_003C_003E8__locals49.ukkZxHNCLVe;
			double num3 = Math.Abs(Math.Cos(num2));
			if (!(num3 >= 0.01))
			{
				num3 = 1.0;
			}
			double num4 = Math.Tan(num2);
			double height = slopedBeamSpan2.Height;
			double num5 = 0.0;
			foreach (SlopedBeamSupport item6 in list2)
			{
				double num6 = item6.CenterParam - CS_0024_003C_003E8__locals49.k00Zxn5gYCO;
				double num7 = (0.0 - item6.Width) / 2.0 / num3 - height / 2.0 * num4;
				double num8 = item6.Width / 2.0 / num3 - height / 2.0 * num4;
				double num9 = Math.Max(num5, num6 + num7);
				double val = Math.Min(length, num6 + num8);
				if (!(num9 - num5 <= 50.0))
				{
					int item = 0;
					if (num5 == 0.0 && !flag)
					{
						item = 1;
					}
					list3.Add(new Tuple<double, double, int>(num5, num9, item));
				}
				num5 = Math.Max(num5, val);
			}
			if (!(length - num5 <= 50.0))
			{
				int item2 = 0;
				if (CS_0024_003C_003E8__locals49.f5AZxVV4LC8 != 0 || flag)
				{
					if (CS_0024_003C_003E8__locals49.f5AZxVV4LC8 == vjnZ9Yeup94.SelectedGroup.Spans.Count - 1 && !flag2)
					{
						item2 = 2;
					}
				}
				else
				{
					item2 = 1;
				}
				list3.Add(new Tuple<double, double, int>(num5, length, item2));
			}
			foreach (RebarSetModel item7 in list)
			{
				List<double> list4 = new List<double>();
				foreach (Tuple<double, double, int> item8 in list3)
				{
					double item3 = item8.Item1;
					double item4 = item8.Item2;
					int item5 = item8.Item3;
					double num10 = item4 - item3;
					double num11 = 50.0;
					double num12 = ((item7.SpacingSupport <= 0.0) ? 150.0 : item7.SpacingSupport);
					double num13 = ((item7.SpacingCenter <= 0.0) ? 200.0 : item7.SpacingCenter);
					StirrupDistributionType stirrupDistributionType = item7.StirrupDist;
					if (vjnZ9Yeup94.SelectedGroup.SpanDistributionOverrides.ContainsKey(CS_0024_003C_003E8__locals49.f5AZxVV4LC8))
					{
						stirrupDistributionType = vjnZ9Yeup94.SelectedGroup.SpanDistributionOverrides[CS_0024_003C_003E8__locals49.f5AZxVV4LC8];
					}
					if (stirrupDistributionType == StirrupDistributionType.Uniform)
					{
						double num14 = num13;
						for (double num15 = item3 + num11; num15 <= item4 - num11; num15 += num14)
						{
							list4.Add(num15);
						}
						double num16 = item3 * Math.Cos(CS_0024_003C_003E8__locals49.ukkZxHNCLVe) * CrKZ9dvdqh8;
						double num17 = item3 * Math.Sin(CS_0024_003C_003E8__locals49.ukkZxHNCLVe) * CrKZ9dvdqh8;
						double double_ = CS_0024_003C_003E8__locals49.X6NZxU0ANye + num16;
						double double_2 = (CS_0024_003C_003E8__locals49.qStZxLIxWjG ? (CS_0024_003C_003E8__locals49.iceZxCLnMTA - num17) : (CS_0024_003C_003E8__locals49.iceZxCLnMTA + num17));
						double num18 = item4 * Math.Cos(CS_0024_003C_003E8__locals49.ukkZxHNCLVe) * CrKZ9dvdqh8;
						double num19 = item4 * Math.Sin(CS_0024_003C_003E8__locals49.ukkZxHNCLVe) * CrKZ9dvdqh8;
						double double_3 = CS_0024_003C_003E8__locals49.X6NZxU0ANye + num18;
						double double_4 = ((!CS_0024_003C_003E8__locals49.qStZxLIxWjG) ? (CS_0024_003C_003E8__locals49.iceZxCLnMTA + num19) : (CS_0024_003C_003E8__locals49.iceZxCLnMTA - num19));
						vjnZ9Yeup94.hyvHZ8gSTns(double_, double_2, double_3, double_4, 60.0, $"a{num14:F0}");
						continue;
					}
					double num20 = ((vjnZ9Yeup94.sbKHP7Y0tDs != null) ? vjnZ9Yeup94.sbKHP7Y0tDs.SupportRounding : 50.0);
					double num21 = ((vjnZ9Yeup94.sbKHP7Y0tDs == null) ? 4.0 : vjnZ9Yeup94.sbKHP7Y0tDs.SupportReinforcementDivisor);
					double num22 = Math.Round(num10 / num21 / num20) * num20;
					double num23 = Math.Round(num10 / num21 / num20) * num20;
					double num24 = item3 + num22;
					double num25 = item4 - num23;
					double num26 = ((item5 != 1) ? num12 : num13);
					double num27 = num13;
					double num28 = ((item5 != 2) ? num12 : num13);
					double num29;
					for (num29 = item3 + num11; num29 <= num24; num29 += num26)
					{
						list4.Add(num29);
					}
					Point val2 = CS_0024_003C_003E8__locals49.wXAZ9zgwii4(item3);
					Point val3 = CS_0024_003C_003E8__locals49.wXAZ9zgwii4(num24);
					vjnZ9Yeup94.hyvHZ8gSTns(val2.X, val2.Y, val3.X, val3.Y, 60.0, $"a{num26:F0}");
					num29 = num24;
					if (list4.Any())
					{
						num29 = Math.Max(num29, list4.Last() + num26);
					}
					double num30 = num25;
					if (num29 < num30)
					{
						for (; num29 <= num30; num29 += num27)
						{
							list4.Add(num29);
						}
					}
					Point val4 = val3;
					Point val5 = CS_0024_003C_003E8__locals49.wXAZ9zgwii4(num25);
					vjnZ9Yeup94.hyvHZ8gSTns(val4.X, val4.Y, val5.X, val5.Y, 60.0, $"a{num27:F0}");
					num29 = num25;
					if (list4.Any())
					{
						num29 = Math.Max(num29, list4.Last() + num27);
					}
					for (; num29 <= item4 - num11; num29 += num28)
					{
						list4.Add(num29);
					}
					Point val6 = val5;
					Point val7 = CS_0024_003C_003E8__locals49.wXAZ9zgwii4(item4);
					vjnZ9Yeup94.hyvHZ8gSTns(val6.X, val6.Y, val7.X, val7.Y, 60.0, $"a{num28:F0}");
				}
				foreach (double item9 in list4)
				{
					double num31 = item9 * Math.Cos(CS_0024_003C_003E8__locals49.ukkZxHNCLVe) * CrKZ9dvdqh8;
					double num32 = item9 * Math.Sin(CS_0024_003C_003E8__locals49.ukkZxHNCLVe) * CrKZ9dvdqh8;
					double num33;
					double num34;
					double num35;
					double num36;
					if (CS_0024_003C_003E8__locals49.qStZxLIxWjG)
					{
						num33 = CS_0024_003C_003E8__locals49.X6NZxU0ANye + num31;
						num34 = CS_0024_003C_003E8__locals49.iceZxCLnMTA - num32;
						num35 = Math.Sin(CS_0024_003C_003E8__locals49.ukkZxHNCLVe);
						num36 = Math.Cos(CS_0024_003C_003E8__locals49.ukkZxHNCLVe);
					}
					else
					{
						num33 = CS_0024_003C_003E8__locals49.X6NZxU0ANye + num31;
						num34 = CS_0024_003C_003E8__locals49.iceZxCLnMTA + num32;
						num35 = 0.0 - Math.Sin(CS_0024_003C_003E8__locals49.ukkZxHNCLVe);
						num36 = Math.Cos(CS_0024_003C_003E8__locals49.ukkZxHNCLVe);
					}
					double num37 = 3.0;
					double num38 = beamH - 6.0;
					double num39 = num33 + num37 * num35;
					double num40 = num34 + num37 * num36;
					double x = num39 + num38 * num35;
					double y = num40 + num38 * num36;
					SolidColorBrush stroke = ((item7 == vjnZ9Yeup94.CurrentRebarSet) ? Brushes.Red : Brushes.Blue);
					double thickness = 1.0;
					vjnZ9Yeup94.CanvasLines.Add(new CanvasLineItem
					{
						X1 = num39,
						Y1 = num40,
						X2 = x,
						Y2 = y,
						Stroke = stroke,
						Thickness = thickness
					});
				}
			}
		}

		internal static bool oo1kn3XRHt3jT0U3cGMU()
		{
			return iF9vnCXRsNiBCwRHaji2 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass286_1
	{
		public int f5AZxVV4LC8;

		public double k00Zxn5gYCO;

		public double fW2ZxsnFrZR;

		public double ukkZxHNCLVe;

		public double X6NZxU0ANye;

		public bool qStZxLIxWjG;

		public double iceZxCLnMTA;

		public _003C_003Ec__DisplayClass286_0 HDdZxiiylVM;

		internal static _003C_003Ec__DisplayClass286_1 G48BkCXRLAgJiasyXQlb;

		internal bool zjAZ9pMjJAl(RebarSetModel r)
		{
			if (r.Type != BeamRebarType.Stirrup || r.StartSupportIndex > f5AZxVV4LC8)
			{
				return false;
			}
			return r.EndSupportIndex >= f5AZxVV4LC8 + 1;
		}

		internal bool umEZ9tfMmri(SlopedBeamSupport s)
		{
			if (s.CenterParam <= k00Zxn5gYCO + 100.0)
			{
				return false;
			}
			return s.CenterParam < fW2ZxsnFrZR - 100.0;
		}

		internal Point wXAZ9zgwii4(double dLocal)
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			double num = dLocal * Math.Cos(ukkZxHNCLVe) * HDdZxiiylVM.CrKZ9dvdqh8;
			double num2 = dLocal * Math.Sin(ukkZxHNCLVe) * HDdZxiiylVM.CrKZ9dvdqh8;
			double num3 = X6NZxU0ANye + num;
			double num4 = (qStZxLIxWjG ? (iceZxCLnMTA - num2) : (iceZxCLnMTA + num2));
			return new Point(num3, num4);
		}

		internal static bool jfXUAyXRC45gvdlVS887()
		{
			return G48BkCXRLAgJiasyXQlb == null;
		}
	}

	private readonly UIDocument J93HP5ZXLpA;

	private readonly Document GWqHPuBerkY;

	private readonly SlopedBeamDetailingContext WyqHP17LsSk;

	private readonly BeamDetailingSettings sbKHP7Y0tDs;

	private string mGlHPOnorZP = "TopMain";

	private SlopedBeamGroup L25HPqqiJrv;

	private int KnJHPg2BOvR;

	private object FmLHPaac2Ld;

	[CompilerGenerated]
	private bool kQdHPKDHPMI;

	[CompilerGenerated]
	private Action TlsHPEqAqSk;

	private bool xwHHP4emojj;

	private bool pwdHPoR6Sxm;

	[CompilerGenerated]
	private readonly ObservableCollection<RebarSetModel> oBIHPkFwHxW;

	[CompilerGenerated]
	private readonly ObservableCollection<CanvasLineItem> qkbHPAfoSMA;

	[CompilerGenerated]
	private readonly ObservableCollection<CanvasRectItem> asIHPFnHV35;

	[CompilerGenerated]
	private readonly ObservableCollection<CanvasTextItem> li6HPYJvRJT;

	[CompilerGenerated]
	private readonly ObservableCollection<CanvasLineItem> wLFHPd1nDMv;

	[CompilerGenerated]
	private readonly ObservableCollection<CanvasTextItem> BFFHPpFb8K3;

	[CompilerGenerated]
	private readonly ObservableCollection<SlopedBeamLevelNode> OtKHPtdudB6;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSectionNameItem> VXKHPz9p2DI;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamInfoItem> JalHRVVFmuP;

	private ObservableCollection<string> MgsHRnH19UE;

	private ObservableCollection<int> nXCHRsrGI49;

	private ObservableCollection<string> YUAHRHjqLPl;

	private ObservableCollection<int> KQIHRUKpZbI;

	private ObservableCollection<string> RCOHRLLpItR;

	private string oRyHRCyj5Pe;

	[CompilerGenerated]
	private readonly ObservableCollection<object> nIBHRi2MD3o = new ObservableCollection<object>();

	[CompilerGenerated]
	private readonly ObservableCollection<object> LXUHRe1DJta = new ObservableCollection<object>();

	[CompilerGenerated]
	private readonly ObservableCollection<object> LvCHRldpKWT = new ObservableCollection<object>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> OGJHRMeOawP = new ObservableCollection<string>();

	private double qN0HR9s2LIV = 50.0;

	private double aW5HRxaXdog = 4.0;

	private double z58HRmfHSqr = 50.0;

	private double gLsHRjjrQtv = 25.0;

	private double bREHRNV2BNl = 40.0;

	private double owLHRcYLNai = 20.0;

	private double NmPHRTggbYx = 40.0;

	private double EW7HR3mnfnj = 150.0;

	private bool DY1HRZjEtRv;

	[CompilerGenerated]
	private double AMDHRPIQrvd = 4.0;

	[CompilerGenerated]
	private double G6iHRRmE75X = 6.0;

	[CompilerGenerated]
	private bool x4CHRJ4AyAd;

	[CompilerGenerated]
	private bool di6HRDV2XUv;

	[CompilerGenerated]
	private string ovNHRb8iST7 = "X";

	[CompilerGenerated]
	private string bFXHRvNqBT8 = "Y";

	[CompilerGenerated]
	private string Bd4HRB2VOSe = "Other";

	[CompilerGenerated]
	private string pSdHRGnFBqI;

	[CompilerGenerated]
	private readonly ObservableCollection<string> PgkHRhu4mhh = new ObservableCollection<string>();

	private string aT4HRwCJHbB;

	private bool kkeHRQktMLl = true;

	private string jBlHR6ksTR1;

	private int uK2HRrFna9T;

	[CompilerGenerated]
	private ICommand XuRHRXTq8nr;

	[CompilerGenerated]
	private ICommand vMMHR0AjTGL;

	[CompilerGenerated]
	private ICommand uMnHR2sE1JB;

	[CompilerGenerated]
	private ICommand s7THRf7rrYt;

	[CompilerGenerated]
	private ICommand sNGHRIYO65E;

	[CompilerGenerated]
	private ICommand Ul8HRyjJBib;

	[CompilerGenerated]
	private ICommand JmEHRS147ia;

	[CompilerGenerated]
	private ICommand uL8HRWkX3ei;

	[CompilerGenerated]
	private ICommand c3rHR8gsGFJ;

	[CompilerGenerated]
	private ICommand CDFHR5QTgp3;

	[CompilerGenerated]
	private ICommand GuhHRuqjjmP;

	[CompilerGenerated]
	private ICommand uCxHR1jqTIq;

	[CompilerGenerated]
	private ICommand uNWHR7Y7Tl1;

	[CompilerGenerated]
	private ICommand s0jHRO1BRqB;

	[CompilerGenerated]
	private ICommand Le8HRqkCvB6;

	[CompilerGenerated]
	private ICommand MasHRgyAEQO;

	[CompilerGenerated]
	private ICommand k79HRaZF0ac;

	internal static object rf2YZ5wmA0ZkjH5y6elO;

	public bool ShouldCreateRebar
	{
		[CompilerGenerated]
		get
		{
			return kQdHPKDHPMI;
		}
		[CompilerGenerated]
		private set
		{
			kQdHPKDHPMI = value;
		}
	}

	public string CurrentMode
	{
		get
		{
			return mGlHPOnorZP;
		}
		set
		{
			mGlHPOnorZP = value;
			OnPropertyChanged("CurrentMode");
			XXIHZ2VHL3b();
		}
	}

	public bool IsStirrupTabSelected
	{
		get
		{
			return xwHHP4emojj;
		}
		set
		{
			xwHHP4emojj = value;
			OnPropertyChanged("IsStirrupTabSelected");
		}
	}

	public bool IsAddRebarTabSelected
	{
		get
		{
			return pwdHPoR6Sxm;
		}
		set
		{
			pwdHPoR6Sxm = value;
			OnPropertyChanged("IsAddRebarTabSelected");
		}
	}

	public ObservableCollection<RebarSetModel> RebarList
	{
		[CompilerGenerated]
		get
		{
			return oBIHPkFwHxW;
		}
	}

	public RebarSetModel CurrentRebarSet
	{
		get
		{
			return (RebarSetModel)FmLHPaac2Ld;
		}
		set
		{
			if (FmLHPaac2Ld != null)
			{
				((ObservableObject)FmLHPaac2Ld).PropertyChanged -= m3GHZJp977k;
			}
			FmLHPaac2Ld = value;
			if (FmLHPaac2Ld != null)
			{
				((ObservableObject)FmLHPaac2Ld).PropertyChanged += m3GHZJp977k;
			}
			if (FmLHPaac2Ld != null)
			{
				((ObservableObject)FmLHPaac2Ld).PropertyChanged += m3GHZJp977k;
			}
			OnPropertyChanged("CurrentRebarSet");
			OnPropertyChanged("AddRebarPositionLabel");
			OnPropertyChanged("AddRebarLocationList");
			UpdateCanvas();
		}
	}

	public SlopedBeamGroup SelectedGroup
	{
		get
		{
			return L25HPqqiJrv;
		}
		set
		{
			L25HPqqiJrv = value;
			OnPropertyChanged("SelectedGroup");
			OnPropertyChanged("SlopeAngleDisplay");
			if (L25HPqqiJrv != null)
			{
				DDYHZGSSpCB(L25HPqqiJrv);
				ywkHZbqvfqy(L25HPqqiJrv);
				ulmHZvF940N(L25HPqqiJrv);
				x66HZ3kDxAs();
			}
			UpdateCanvas();
			qARHZrVeKrO();
			bkWHZTqlqEv();
			RefreshRebarList();
		}
	}

	public string SlopeAngleDisplay
	{
		get
		{
			if (SelectedGroup == null)
			{
				return "N/A";
			}
			return $"{SelectedGroup.SlopeAngle:F1}°";
		}
	}

	public ObservableCollection<CanvasLineItem> CanvasLines
	{
		[CompilerGenerated]
		get
		{
			return qkbHPAfoSMA;
		}
	}

	public ObservableCollection<CanvasRectItem> CanvasShapes
	{
		[CompilerGenerated]
		get
		{
			return asIHPFnHV35;
		}
	}

	public ObservableCollection<CanvasTextItem> CanvasTexts
	{
		[CompilerGenerated]
		get
		{
			return li6HPYJvRJT;
		}
	}

	public ObservableCollection<CanvasLineItem> CurrentSectionLines
	{
		[CompilerGenerated]
		get
		{
			return wLFHPd1nDMv;
		}
	}

	public ObservableCollection<CanvasTextItem> CurrentSectionTexts
	{
		[CompilerGenerated]
		get
		{
			return BFFHPpFb8K3;
		}
	}

	public ObservableCollection<SlopedBeamLevelNode> BeamLevelItems
	{
		[CompilerGenerated]
		get
		{
			return OtKHPtdudB6;
		}
	}

	public ObservableCollection<BeamSectionNameItem> SupportDisplayList
	{
		[CompilerGenerated]
		get
		{
			return VXKHPz9p2DI;
		}
	}

	public ObservableCollection<BeamInfoItem> SecondaryBeamList
	{
		[CompilerGenerated]
		get
		{
			return JalHRVVFmuP;
		}
	}

	public ObservableCollection<string> BarDiameters
	{
		get
		{
			ObservableCollection<string> observableCollection = MgsHRnH19UE;
			if (observableCollection == null)
			{
				ObservableCollection<string> observableCollection2 = new ObservableCollection<string>
				{
					"6", "8", "10", "12", "14", "16", "18", "20", "22", "25",
					"28", "32"
				};
				ObservableCollection<string> observableCollection3 = observableCollection2;
				MgsHRnH19UE = observableCollection2;
				observableCollection = observableCollection3;
			}
			return observableCollection;
		}
		set
		{
			MgsHRnH19UE = value;
			OnPropertyChanged("BarDiameters");
		}
	}

	public ObservableCollection<int> LayerOptions
	{
		get
		{
			ObservableCollection<int> observableCollection = nXCHRsrGI49;
			if (observableCollection == null)
			{
				ObservableCollection<int> observableCollection2 = new ObservableCollection<int> { 1, 2, 3 };
				ObservableCollection<int> observableCollection3 = observableCollection2;
				nXCHRsrGI49 = observableCollection2;
				observableCollection = observableCollection3;
			}
			return observableCollection;
		}
		set
		{
			nXCHRsrGI49 = value;
			OnPropertyChanged("LayerOptions");
		}
	}

	public ObservableCollection<string> SupportLabels
	{
		get
		{
			return YUAHRHjqLPl ?? (YUAHRHjqLPl = new ObservableCollection<string>());
		}
		set
		{
			YUAHRHjqLPl = value;
			OnPropertyChanged("SupportLabels");
		}
	}

	public ObservableCollection<int> SpanNumbers
	{
		get
		{
			return KQIHRUKpZbI ?? (KQIHRUKpZbI = new ObservableCollection<int>());
		}
		set
		{
			KQIHRUKpZbI = value;
			OnPropertyChanged("SpanNumbers");
		}
	}

	public ObservableCollection<string> SectionViews
	{
		get
		{
			return RCOHRLLpItR ?? (RCOHRLLpItR = new ObservableCollection<string>());
		}
		set
		{
			RCOHRLLpItR = value;
			OnPropertyChanged("SectionViews");
		}
	}

	public string SelectedSectionView
	{
		get
		{
			return oRyHRCyj5Pe;
		}
		set
		{
			oRyHRCyj5Pe = value;
			OnPropertyChanged("SelectedSectionView");
			J3tHZawRvwC();
		}
	}

	public ObservableCollection<object> AllRebarShapes
	{
		[CompilerGenerated]
		get
		{
			return nIBHRi2MD3o;
		}
	}

	public ObservableCollection<object> StirrupDistributionTypes
	{
		[CompilerGenerated]
		get
		{
			return LXUHRe1DJta;
		}
	}

	public ObservableCollection<object> StirrupHookTypes
	{
		[CompilerGenerated]
		get
		{
			return LvCHRldpKWT;
		}
	}

	public string AddRebarPositionLabel
	{
		get
		{
			if (CurrentRebarSet != null)
			{
				if (CurrentRebarSet.Type != BeamRebarType.BottomAdd)
				{
					return "Vị trí gối";
				}
				return "Vị trí nhịp";
			}
			return "Vị trí";
		}
	}

	public IEnumerable AddRebarLocationList
	{
		get
		{
			if (CurrentRebarSet != null)
			{
				if (CurrentRebarSet.Type != BeamRebarType.BottomAdd)
				{
					return SupportLabels;
				}
				return SpanLabels;
			}
			return SupportLabels;
		}
	}

	public ObservableCollection<string> SpanLabels
	{
		[CompilerGenerated]
		get
		{
			return OGJHRMeOawP;
		}
	}

	public double StirrupOffset
	{
		get
		{
			return qN0HR9s2LIV;
		}
		set
		{
			qN0HR9s2LIV = value;
			OnPropertyChanged("StirrupOffset");
			UpdateCanvas();
		}
	}

	public double SupportZoneDivisor
	{
		get
		{
			return aW5HRxaXdog;
		}
		set
		{
			aW5HRxaXdog = value;
			OnPropertyChanged("SupportZoneDivisor");
			UpdateCanvas();
		}
	}

	public double SupportRounding
	{
		get
		{
			return z58HRmfHSqr;
		}
		set
		{
			z58HRmfHSqr = value;
			OnPropertyChanged("SupportRounding");
			UpdateCanvas();
		}
	}

	public double ConcreteCover
	{
		get
		{
			return gLsHRjjrQtv;
		}
		set
		{
			gLsHRjjrQtv = value;
			OnPropertyChanged("ConcreteCover");
			x66HZ3kDxAs();
			UpdateCanvas();
		}
	}

	public double TopAnchorMultiplier
	{
		get
		{
			return bREHRNV2BNl;
		}
		set
		{
			bREHRNV2BNl = value;
			OnPropertyChanged("TopAnchorMultiplier");
			x66HZ3kDxAs();
			UpdateCanvas();
		}
	}

	public double BottomAnchorMultiplier
	{
		get
		{
			return owLHRcYLNai;
		}
		set
		{
			owLHRcYLNai = value;
			OnPropertyChanged("BottomAnchorMultiplier");
			x66HZ3kDxAs();
			UpdateCanvas();
		}
	}

	public double LayerSpacing
	{
		get
		{
			return NmPHRTggbYx;
		}
		set
		{
			NmPHRTggbYx = value;
			OnPropertyChanged("LayerSpacing");
			UpdateCanvas();
		}
	}

	public double MinBendLength
	{
		get
		{
			return EW7HR3mnfnj;
		}
		set
		{
			EW7HR3mnfnj = value;
			OnPropertyChanged("MinBendLength");
			x66HZ3kDxAs();
			UpdateCanvas();
		}
	}

	public bool AnchorAtBeamHeight
	{
		get
		{
			return DY1HRZjEtRv;
		}
		set
		{
			DY1HRZjEtRv = value;
			OnPropertyChanged("AnchorAtBeamHeight");
			x66HZ3kDxAs();
			UpdateCanvas();
		}
	}

	public double SupportReinforcementDivisor
	{
		[CompilerGenerated]
		get
		{
			return AMDHRPIQrvd;
		}
		[CompilerGenerated]
		set
		{
			AMDHRPIQrvd = value;
		}
	}

	public double MidspanReinforcementDivisor
	{
		[CompilerGenerated]
		get
		{
			return G6iHRRmE75X;
		}
		[CompilerGenerated]
		set
		{
			G6iHRRmE75X = value;
		}
	}

	public bool EnableHangerStirrups
	{
		[CompilerGenerated]
		get
		{
			return x4CHRJ4AyAd;
		}
		[CompilerGenerated]
		set
		{
			x4CHRJ4AyAd = value;
		}
	}

	public bool EnableDiagonalBars
	{
		[CompilerGenerated]
		get
		{
			return di6HRDV2XUv;
		}
		[CompilerGenerated]
		set
		{
			di6HRDV2XUv = value;
		}
	}

	public string DirectionXText
	{
		[CompilerGenerated]
		get
		{
			return ovNHRb8iST7;
		}
		[CompilerGenerated]
		set
		{
			ovNHRb8iST7 = value;
		}
	}

	public string DirectionYText
	{
		[CompilerGenerated]
		get
		{
			return bFXHRvNqBT8;
		}
		[CompilerGenerated]
		set
		{
			bFXHRvNqBT8 = value;
		}
	}

	public string DirectionOtherText
	{
		[CompilerGenerated]
		get
		{
			return Bd4HRB2VOSe;
		}
		[CompilerGenerated]
		set
		{
			Bd4HRB2VOSe = value;
		}
	}

	public string SelectedDirectionParameter
	{
		[CompilerGenerated]
		get
		{
			return pSdHRGnFBqI;
		}
		[CompilerGenerated]
		set
		{
			pSdHRGnFBqI = value;
		}
	}

	public ObservableCollection<string> RebarParameterList
	{
		[CompilerGenerated]
		get
		{
			return PgkHRhu4mhh;
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return aT4HRwCJHbB ?? "";
		}
		set
		{
			aT4HRwCJHbB = value;
			OnPropertyChanged("ConfigFolderPath");
			OnPropertyChanged("ConfigFolderDisplay");
			if (sbKHP7Y0tDs != null)
			{
				sbKHP7Y0tDs.ConfigFolderPath = value;
				BeamConfigRepository.c3enzbkihmH(sbKHP7Y0tDs);
			}
		}
	}

	public string ConfigFolderDisplay
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigFolderPath))
			{
				return "(Chưa chọn)";
			}
			return Path.GetFileName(ConfigFolderPath);
		}
	}

	public bool IsGroupByLevel
	{
		get
		{
			return kkeHRQktMLl;
		}
		set
		{
			kkeHRQktMLl = value;
			OnPropertyChanged("IsGroupByLevel");
			PopulateBeamListItems();
		}
	}

	public string SearchText
	{
		get
		{
			return jBlHR6ksTR1;
		}
		set
		{
			jBlHR6ksTR1 = value;
			OnPropertyChanged("SearchText");
			PopulateBeamListItems();
		}
	}

	public int SelectedSupportIndex
	{
		get
		{
			return uK2HRrFna9T;
		}
		set
		{
			uK2HRrFna9T = value;
			OnPropertyChanged("SelectedSupportIndex");
		}
	}

	public ICommand SelectModeCommand
	{
		[CompilerGenerated]
		get
		{
			return XuRHRXTq8nr;
		}
		[CompilerGenerated]
		private set
		{
			XuRHRXTq8nr = value;
		}
	}

	public ICommand SettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return vMMHR0AjTGL;
		}
		[CompilerGenerated]
		private set
		{
			vMMHR0AjTGL = value;
		}
	}

	public ICommand QuickRebarLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return uMnHR2sE1JB;
		}
		[CompilerGenerated]
		private set
		{
			uMnHR2sE1JB = value;
		}
	}

	public ICommand AddRebarLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return s7THRf7rrYt;
		}
		[CompilerGenerated]
		private set
		{
			s7THRf7rrYt = value;
		}
	}

	public ICommand RemoveRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return sNGHRIYO65E;
		}
		[CompilerGenerated]
		private set
		{
			sNGHRIYO65E = value;
		}
	}

	public ICommand ClearAllCommand
	{
		[CompilerGenerated]
		get
		{
			return Ul8HRyjJBib;
		}
		[CompilerGenerated]
		private set
		{
			Ul8HRyjJBib = value;
		}
	}

	public ICommand PreviousGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return JmEHRS147ia;
		}
		[CompilerGenerated]
		private set
		{
			JmEHRS147ia = value;
		}
	}

	public ICommand NextGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return uL8HRWkX3ei;
		}
		[CompilerGenerated]
		private set
		{
			uL8HRWkX3ei = value;
		}
	}

	public ICommand ApplyConfigToSelectedGroupsCommand
	{
		[CompilerGenerated]
		get
		{
			return c3rHR8gsGFJ;
		}
		[CompilerGenerated]
		private set
		{
			c3rHR8gsGFJ = value;
		}
	}

	public ICommand SelectConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return CDFHR5QTgp3;
		}
		[CompilerGenerated]
		private set
		{
			CDFHR5QTgp3 = value;
		}
	}

	public ICommand SaveToConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return GuhHRuqjjmP;
		}
		[CompilerGenerated]
		private set
		{
			GuhHRuqjjmP = value;
		}
	}

	public ICommand SaveAllToConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return uCxHR1jqTIq;
		}
		[CompilerGenerated]
		private set
		{
			uCxHR1jqTIq = value;
		}
	}

	public ICommand ClearCurrentConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return uNWHR7Y7Tl1;
		}
		[CompilerGenerated]
		private set
		{
			uNWHR7Y7Tl1 = value;
		}
	}

	public ICommand ClearAllConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return s0jHRO1BRqB;
		}
		[CompilerGenerated]
		private set
		{
			s0jHRO1BRqB = value;
		}
	}

	public ICommand ShowRebarTypeListCommand
	{
		[CompilerGenerated]
		get
		{
			return Le8HRqkCvB6;
		}
		[CompilerGenerated]
		private set
		{
			Le8HRqkCvB6 = value;
		}
	}

	public ICommand DeleteSelectedSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return MasHRgyAEQO;
		}
		[CompilerGenerated]
		private set
		{
			MasHRgyAEQO = value;
		}
	}

	public ICommand DeleteSelectedSecondaryBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return k79HRaZF0ac;
		}
		[CompilerGenerated]
		private set
		{
			k79HRaZF0ac = value;
		}
	}

	public event Action RequestClose
	{
		[CompilerGenerated]
		add
		{
			Action action = TlsHPEqAqSk;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref TlsHPEqAqSk, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = TlsHPEqAqSk;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref TlsHPEqAqSk, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public SlopedBeamDetailingViewModel(UIDocument uidocument_1, Document document_1, SlopedBeamDetailingContext slopedBeamDetailingContext_1)
	{
		J93HP5ZXLpA = uidocument_1;
		GWqHPuBerkY = document_1;
		WyqHP17LsSk = slopedBeamDetailingContext_1;
		sbKHP7Y0tDs = BeamConfigRepository.xnynzv35fun();
		BeamDetailingSettings beamDetailingSettings = sbKHP7Y0tDs;
		object obj;
		if (beamDetailingSettings == null)
		{
			obj = null;
		}
		else
		{
			obj = beamDetailingSettings.ConfigFolderPath;
			if (obj != null)
			{
				goto IL_0146;
			}
		}
		obj = "";
		goto IL_0146;
		IL_0146:
		ConfigFolderPath = (string)obj;
		oBIHPkFwHxW = new ObservableCollection<RebarSetModel>();
		RebarList.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			UpdateCanvas();
		};
		qkbHPAfoSMA = new ObservableCollection<CanvasLineItem>();
		asIHPFnHV35 = new ObservableCollection<CanvasRectItem>();
		li6HPYJvRJT = new ObservableCollection<CanvasTextItem>();
		wLFHPd1nDMv = new ObservableCollection<CanvasLineItem>();
		BFFHPpFb8K3 = new ObservableCollection<CanvasTextItem>();
		VXKHPz9p2DI = new ObservableCollection<BeamSectionNameItem>();
		JalHRVVFmuP = new ObservableCollection<BeamInfoItem>();
		OtKHPtdudB6 = new ObservableCollection<SlopedBeamLevelNode>();
		StirrupDistributionTypes.Add(new StirrupDistributionOption
		{
			Value = StirrupDistributionType.Uniform,
			DisplayName = "Rải đều"
		});
		StirrupDistributionTypes.Add(new StirrupDistributionOption
		{
			Value = StirrupDistributionType.Files3Zone,
			DisplayName = "3 Vùng (Files)"
		});
		StirrupDistributionTypes.Add(new StirrupDistributionOption
		{
			Value = StirrupDistributionType.TwoZone,
			DisplayName = "2 Vùng"
		});
		graHZRRnAa7();
		Kw5HZQEQirY();
		zWNHZ08sNuV("Stirrup");
	}

	private void bkWHZTqlqEv()
	{
		if (L25HPqqiJrv != null)
		{
			SupportLabels.Clear();
			for (int i = 0; i < L25HPqqiJrv.Supports.Count; i++)
			{
				SupportLabels.Add($"{i}");
			}
			SpanLabels.Clear();
			for (int j = 0; j < L25HPqqiJrv.Spans.Count; j++)
			{
				SpanLabels.Add($"Span {j + 1}");
			}
		}
	}

	private void x66HZ3kDxAs()
	{
		if (SelectedGroup == null)
		{
			return;
		}
		foreach (RebarSetModel rebarSet in SelectedGroup.RebarSets)
		{
			RecalculateAnchorage(rebarSet, SelectedGroup);
		}
	}

	private void RecalculateAnchorage(RebarSetModel rb, SlopedBeamGroup groupContext = null)
	{
		SlopedBeamGroup Al4Z90ORyv3 = groupContext ?? SelectedGroup;
		if (rb == null || Al4Z90ORyv3 == null || !double.TryParse(rb.Diameter.Replace("D", "").Replace("T", "").Replace("Φ", ""), out var result))
		{
			return;
		}
		try
		{
			if (rb.Type == BeamRebarType.TopMain || rb.Type == BeamRebarType.BottomMain)
			{
				double num = ((rb.Type == BeamRebarType.TopMain) ? TopAnchorMultiplier : BottomAnchorMultiplier) * result;
				bool bool_ = rb.Type == BeamRebarType.TopMain;
				bool flag = false;
				if (rb.StartSupportIndex == 0 && Al4Z90ORyv3.Supports.Count > 0)
				{
					SlopedBeamSupport slopedBeamSupport = Al4Z90ORyv3.Supports[0];
					if (slopedBeamSupport.CenterParam > slopedBeamSupport.Width / 2.0 + 50.0)
					{
						flag = true;
						double num2 = Al4Z90ORyv3.Height - 2.0 * ConcreteCover;
						if (!(num2 >= MinBendLength))
						{
							num2 = MinBendLength;
						}
						rb.AnchorXLeft = num2;
						rb.AnchorLeft = slopedBeamSupport.CenterParam - ConcreteCover + num2;
					}
				}
				if (!flag)
				{
					double double_ = num;
					double double_2 = 0.0;
					uTqHPmcJkGm(ref double_, ref double_2, rb.StartSupportIndex, bool_, true);
					rb.AnchorLeft = double_;
					rb.AnchorXLeft = double_2;
				}
				bool flag2 = false;
				int num3 = Al4Z90ORyv3.Supports.Count - 1;
				if (rb.EndSupportIndex >= num3 && Al4Z90ORyv3.Supports.Count > 0)
				{
					SlopedBeamSupport slopedBeamSupport2 = Al4Z90ORyv3.Supports[num3];
					double num4 = Al4Z90ORyv3.Spans.Sum((SlopedBeamSpan s) => s.ActualLength) - slopedBeamSupport2.CenterParam;
					if (num4 > slopedBeamSupport2.Width / 2.0 + 50.0)
					{
						flag2 = true;
						double num5 = Al4Z90ORyv3.Height - 2.0 * ConcreteCover;
						if (num5 < MinBendLength)
						{
							num5 = MinBendLength;
						}
						rb.AnchorXRight = num5;
						rb.AnchorRight = num4 - ConcreteCover + num5;
					}
				}
				if (!flag2)
				{
					double double_3 = num;
					double double_4 = 0.0;
					uTqHPmcJkGm(ref double_3, ref double_4, rb.EndSupportIndex, bool_, true);
					rb.AnchorRight = double_3;
					rb.AnchorXRight = double_4;
				}
			}
			else if (rb.Type != BeamRebarType.TopAdd)
			{
				if (rb.Type == BeamRebarType.BottomAdd)
				{
					rb.AnchorXLeft = 0.0;
					rb.AnchorXRight = 0.0;
				}
			}
			else
			{
				double topAnchorMultiplier = TopAnchorMultiplier;
				if (rb.StartSupportIndex == 0)
				{
					double double_5 = 0.0;
					double double_6 = topAnchorMultiplier * result;
					uTqHPmcJkGm(ref double_6, ref double_5, 0, true, true);
					rb.AnchorXLeft = double_5;
					rb.AnchorLeft = double_6;
				}
				else
				{
					rb.AnchorXLeft = 0.0;
				}
				if (Al4Z90ORyv3 == null || rb.StartSupportIndex < Al4Z90ORyv3.Supports.Count - 1)
				{
					rb.AnchorXRight = 0.0;
					return;
				}
				double double_7 = 0.0;
				double double_8 = topAnchorMultiplier * result;
				int int_ = Al4Z90ORyv3.Supports.Count - 1;
				uTqHPmcJkGm(ref double_8, ref double_7, int_, true, true);
				rb.AnchorXRight = double_7;
				rb.AnchorRight = double_8;
			}
		}
		catch (Exception)
		{
		}
		void uTqHPmcJkGm(ref double reference, ref double reference2, int int_2, bool flag3, bool flag4 = false)
		{
			double num6 = D67HZPamrvS(int_2, Al4Z90ORyv3);
			double num7 = zaHHZZwh57t(int_2, Al4Z90ORyv3);
			double num8 = Math.Cos(Al4Z90ORyv3.SlopeAngle * Math.PI / 180.0);
			if (!(num8 >= 0.1))
			{
				num8 = 1.0;
			}
			double num9 = (num7 - ConcreteCover) / num8;
			double num10 = (num7 / 2.0 - ConcreteCover) / num8;
			double num11 = reference;
			if (num6 <= 0.0)
			{
				double num12 = num11 - num9;
				if (num12 <= 0.0)
				{
					reference2 = 0.0;
				}
				else
				{
					double num13 = Math.Round(num12);
					reference2 = ((num13 >= MinBendLength) ? num13 : MinBendLength);
				}
			}
			else
			{
				double num14 = num6 - 2.0 * ConcreteCover;
				if (!(num14 >= MinBendLength))
				{
					num14 = MinBendLength;
				}
				if (flag3)
				{
					double num15 = num11 - num9;
					if (num15 <= 0.0)
					{
						reference2 = 0.0;
					}
					else
					{
						if (num15 > num14)
						{
							num15 = num14;
						}
						if (num15 < MinBendLength)
						{
							num15 = MinBendLength;
						}
						if (!(num15 <= num14))
						{
							num15 = num14;
						}
						reference2 = Math.Round(num15);
					}
				}
				else
				{
					reference2 = 0.0;
				}
			}
			if (flag4)
			{
				reference = num10 + reference2;
			}
			else
			{
				reference = num9 + reference2;
			}
		}
	}

	private double zaHHZZwh57t(int int_2, SlopedBeamGroup slopedBeamGroup_1)
	{
		if (slopedBeamGroup_1 == null || slopedBeamGroup_1.Supports.Count == 0)
		{
			return 300.0;
		}
		if (int_2 < 0 || int_2 >= slopedBeamGroup_1.Supports.Count)
		{
			return 300.0;
		}
		return slopedBeamGroup_1.Supports[int_2].Width;
	}

	private double D67HZPamrvS(int int_2, SlopedBeamGroup slopedBeamGroup_1)
	{
		if (slopedBeamGroup_1 == null || slopedBeamGroup_1.Supports.Count == 0)
		{
			return 0.0;
		}
		if (int_2 < 0 || int_2 >= slopedBeamGroup_1.Supports.Count)
		{
			return 0.0;
		}
		return slopedBeamGroup_1.Supports[int_2].Height;
	}

	private void graHZRRnAa7()
	{
		SelectModeCommand = new BeamRelayCommand((object object_3) =>
		{
			zWNHZ08sNuV(object_3 as string);
		});
		SettingsCommand = new BeamRelayCommand((object object_3) =>
		{
			n7fHZdcNNHI();
		});
		QuickRebarLayoutCommand = new BeamRelayCommand((object object_3) =>
		{
			tPgHZpbyxGT();
		});
		AddRebarLayerCommand = new BeamRelayCommand((object object_3) =>
		{
			OmGHZo8nvA5(object_3 as string);
		});
		RemoveRebarCommand = new BeamRelayCommand((object object_3) =>
		{
			pXGHZz7jHXE();
		});
		ClearAllCommand = new BeamRelayCommand((object object_3) =>
		{
			laFHPVw1R1T();
		});
		PreviousGroupCommand = new BeamRelayCommand((object object_3) =>
		{
			qODHPnD1Hh9();
		});
		NextGroupCommand = new BeamRelayCommand((object object_3) =>
		{
			MHjHPsacqy8();
		});
		ApplyConfigToSelectedGroupsCommand = new BeamRelayCommand((object object_3) =>
		{
			vG6HPHSh2dC();
		});
		SelectConfigFolderCommand = new BeamRelayCommand((object object_3) =>
		{
			t3eHPUj1FeM();
		});
		SaveToConfigFolderCommand = new BeamRelayCommand((object object_3) =>
		{
			TN9HPLQbwtd();
		});
		SaveAllToConfigFolderCommand = new BeamRelayCommand((object object_3) =>
		{
			Hi4HPCf1YEC();
		});
		ClearCurrentConfigCommand = new BeamRelayCommand((object object_3) =>
		{
			xiDHPiVo0dc();
		});
		ClearAllConfigCommand = new BeamRelayCommand((object object_3) =>
		{
			VmJHPelHcpf();
		});
		ShowRebarTypeListCommand = new BeamRelayCommand((object object_3) =>
		{
			jVZHPlSgJaX();
		});
		DeleteSelectedSupportCommand = new BeamRelayCommand((object object_3) =>
		{
			DBCHPMhqPx3();
		});
		DeleteSelectedSecondaryBeamCommand = new BeamRelayCommand((object object_3) =>
		{
			poGHP9hXTJC(object_3);
		});
	}

	private void m3GHZJp977k(object sender, PropertyChangedEventArgs e)
	{
		if (!(sender is RebarSetModel rebarSetModel) || rebarSetModel != CurrentRebarSet)
		{
			return;
		}
		int num;
		int num2;
		if (!(e.PropertyName == "Diameter") && !e.PropertyName.Contains("SupportIndex"))
		{
			num = ((e.PropertyName == "Type") ? 1 : 0);
			if (num == 0 && !e.PropertyName.Contains("Anchor") && !(e.PropertyName == "LayerIndex") && !(e.PropertyName == "StirrupDist"))
			{
				num2 = (e.PropertyName.Contains("Spacing") ? 1 : 0);
				goto IL_0045;
			}
		}
		else
		{
			num = 1;
		}
		num2 = 1;
		goto IL_0045;
		IL_0045:
		bool flag = (byte)num2 != 0;
		if (num != 0)
		{
			if (rebarSetModel.Type == BeamRebarType.TopAdd || rebarSetModel.Type == BeamRebarType.BottomAdd)
			{
				X7EHZkXZ3TW(rebarSetModel);
			}
			RecalculateAnchorage(rebarSetModel, SelectedGroup);
		}
		if (flag)
		{
			UpdateCanvas();
		}
	}

	private bool b7RHZDuiUOM(SlopedBeamSupport slopedBeamSupport_0)
	{
		if (slopedBeamSupport_0 != null)
		{
			if (slopedBeamSupport_0.Name == "Đỉnh")
			{
				return false;
			}
			if (slopedBeamSupport_0.IsColumn || slopedBeamSupport_0.IsWall || slopedBeamSupport_0.IsBeam)
			{
				return true;
			}
			return slopedBeamSupport_0.Width > 50.0;
		}
		return false;
	}

	private void ywkHZbqvfqy(SlopedBeamGroup slopedBeamGroup_1)
	{
		if (slopedBeamGroup_1 == null || slopedBeamGroup_1.Supports == null || slopedBeamGroup_1.RebarSets.Any((RebarSetModel r) => r.Type == BeamRebarType.TopAdd))
		{
			return;
		}
		string diameter = "16";
		if (BarDiameters.Count > 0)
		{
			diameter = BarDiameters.FirstOrDefault((string x) => x == "16") ?? BarDiameters[0];
		}
		for (int num = 0; num < slopedBeamGroup_1.Supports.Count; num++)
		{
			SlopedBeamSupport peCEQdnJqIkkXeiJJrgf_ = slopedBeamGroup_1.Supports[num];
			if (b7RHZDuiUOM(peCEQdnJqIkkXeiJJrgf_) || (num != 0 && num != slopedBeamGroup_1.Supports.Count - 1))
			{
				RebarSetModel rebarSetModel = new RebarSetModel
				{
					Type = BeamRebarType.TopAdd,
					Diameter = diameter,
					Quantity = 2,
					LayerIndex = 2,
					StartSupportIndex = num,
					EndSupportIndex = num + 1,
					ExpansionMode = 0
				};
				X7EHZkXZ3TW(rebarSetModel, slopedBeamGroup_1);
				RecalculateAnchorage(rebarSetModel, slopedBeamGroup_1);
				slopedBeamGroup_1.RebarSets.Add(rebarSetModel);
			}
		}
	}

	private void ulmHZvF940N(SlopedBeamGroup slopedBeamGroup_1)
	{
		if (slopedBeamGroup_1 == null || slopedBeamGroup_1.Spans == null || slopedBeamGroup_1.RebarSets.Any((RebarSetModel r) => r.Type == BeamRebarType.BottomAdd))
		{
			return;
		}
		string diameter = "16";
		if (BarDiameters.Count > 0)
		{
			diameter = BarDiameters.FirstOrDefault((string x) => x == "16") ?? BarDiameters[0];
		}
		for (int num = 0; num < slopedBeamGroup_1.Spans.Count; num++)
		{
			if (num + 1 < slopedBeamGroup_1.Supports.Count)
			{
				SlopedBeamSupport peCEQdnJqIkkXeiJJrgf_ = slopedBeamGroup_1.Supports[num];
				SlopedBeamSupport slopedBeamSupport_2 = slopedBeamGroup_1.Supports[num + 1];
				if (!((num == 0 && !b7RHZDuiUOM(peCEQdnJqIkkXeiJJrgf_)) | (num + 1 == slopedBeamGroup_1.Supports.Count - 1 && !b7RHZDuiUOM(slopedBeamSupport_2))))
				{
					RebarSetModel rebarSetModel = new RebarSetModel
					{
						Type = BeamRebarType.BottomAdd,
						Diameter = diameter,
						Quantity = 2,
						LayerIndex = 2,
						StartSupportIndex = num,
						EndSupportIndex = num + 1,
						AnchorLeft = 0.0,
						AnchorRight = 0.0
					};
					X7EHZkXZ3TW(rebarSetModel, slopedBeamGroup_1);
					RecalculateAnchorage(rebarSetModel, slopedBeamGroup_1);
					slopedBeamGroup_1.RebarSets.Add(rebarSetModel);
				}
			}
		}
	}

	private void F7PHZB9lMbx(SlopedBeamGroup slopedBeamGroup_1)
	{
		if (slopedBeamGroup_1 == null || slopedBeamGroup_1.Supports == null || slopedBeamGroup_1.Supports.Count == 0)
		{
			return;
		}
		bool flag = slopedBeamGroup_1.RebarSets.Any((RebarSetModel r) => r.Type == BeamRebarType.TopMain);
		bool flag2 = slopedBeamGroup_1.RebarSets.Any((RebarSetModel r) => r.Type == BeamRebarType.BottomMain);
		if (flag & flag2)
		{
			return;
		}
		string diameter = "20";
		if (BarDiameters.Count > 0)
		{
			diameter = BarDiameters.FirstOrDefault((string x) => x == "20") ?? BarDiameters.LastOrDefault();
		}
		int endSupportIndex = slopedBeamGroup_1.Supports.Count - 1;
		slopedBeamGroup_1.IsApex = false;
		slopedBeamGroup_1.ApexSupportIndex = -1;
		foreach (SlopedBeamSupport support in slopedBeamGroup_1.Supports)
		{
			_ = support;
		}
		if (!flag)
		{
			try
			{
				RebarSetModel rebarSetModel = new RebarSetModel
				{
					Type = BeamRebarType.TopMain,
					Diameter = diameter,
					Quantity = 2,
					LayerIndex = 1,
					StartSupportIndex = 0,
					EndSupportIndex = endSupportIndex,
					ExpansionMode = 0
				};
				try
				{
					RecalculateAnchorage(rebarSetModel, slopedBeamGroup_1);
				}
				catch
				{
				}
				slopedBeamGroup_1.RebarSets.Add(rebarSetModel);
			}
			catch (Exception)
			{
			}
		}
		if (flag2)
		{
			return;
		}
		try
		{
			RebarSetModel rebarSetModel2 = new RebarSetModel
			{
				Type = BeamRebarType.BottomMain,
				Diameter = diameter,
				Quantity = 2,
				LayerIndex = 1,
				StartSupportIndex = 0,
				EndSupportIndex = endSupportIndex,
				ExpansionMode = 0
			};
			try
			{
				RecalculateAnchorage(rebarSetModel2, slopedBeamGroup_1);
			}
			catch
			{
			}
			slopedBeamGroup_1.RebarSets.Add(rebarSetModel2);
		}
		catch (Exception)
		{
		}
	}

	private void DDYHZGSSpCB(SlopedBeamGroup slopedBeamGroup_1)
	{
		if (slopedBeamGroup_1 == null || slopedBeamGroup_1.Spans == null || slopedBeamGroup_1.Spans.Count == 0 || slopedBeamGroup_1.RebarSets.Any((RebarSetModel r) => r.Type == BeamRebarType.Stirrup))
		{
			return;
		}
		RebarHookType rebarHookType = null;
		if (StirrupHookTypes.Count > 0)
		{
			rebarHookType = StirrupHookTypes.OfType<RebarHookType>().FirstOrDefault((RebarHookType h) => h.Name.Contains("135"));
			if (rebarHookType == null && StirrupHookTypes.Count > 0)
			{
				rebarHookType = StirrupHookTypes[0] as RebarHookType;
			}
		}
		for (int num = 0; num < slopedBeamGroup_1.Spans.Count; num++)
		{
			RebarSetModel item = new RebarSetModel
			{
				Type = BeamRebarType.Stirrup,
				Diameter = "8",
				Quantity = 0,
				LayerIndex = 1,
				StirrupDist = StirrupDistributionType.Files3Zone,
				SpacingSupport = 100.0,
				SpacingCenter = 200.0,
				StartSupportIndex = num,
				EndSupportIndex = num + 1,
				SelectedHook = rebarHookType
			};
			slopedBeamGroup_1.RebarSets.Add(item);
		}
	}

	private void uAoHZhDIech()
	{
		try
		{
			StirrupHookTypes.Clear();
			foreach (RebarHookType item in (from RebarHookType h in new FilteredElementCollector(GWqHPuBerkY).OfClass(typeof(RebarHookType))
				where h.Style == RebarStyle.StirrupTie
				orderby h.Name
				select h).ToList())
			{
				StirrupHookTypes.Add(item);
			}
		}
		catch (Exception)
		{
		}
	}

	private void gTDHZwxZS4t()
	{
		try
		{
			AllRebarShapes.Clear();
			foreach (RebarShape item in (from RebarShape s in new FilteredElementCollector(GWqHPuBerkY).OfClass(typeof(RebarShape))
				orderby s.Name
				select s).ToList())
			{
				AllRebarShapes.Add(item);
			}
		}
		catch (Exception)
		{
		}
	}

	private void Kw5HZQEQirY()
	{
		uAoHZhDIech();
		gTDHZwxZS4t();
		if (WyqHP17LsSk?.Groups == null || WyqHP17LsSk.Groups.Count == 0)
		{
			return;
		}
		KnJHPg2BOvR = 0;
		SelectedGroup = WyqHP17LsSk.Groups[0];
		if (WyqHP17LsSk.Groups != null)
		{
			foreach (SlopedBeamGroup group in WyqHP17LsSk.Groups)
			{
				UWOHZXpAeIj(group);
				DDYHZGSSpCB(group);
				ywkHZbqvfqy(group);
				ulmHZvF940N(group);
				F7PHZB9lMbx(group);
				foreach (RebarSetModel rebarSet in group.RebarSets)
				{
					RecalculateAnchorage(rebarSet, group);
				}
			}
		}
		bkWHZTqlqEv();
		SpanNumbers.Clear();
		for (int i = 0; i < SelectedGroup.Spans.Count; i++)
		{
			SpanNumbers.Add(i + 1);
		}
		SectionViews.Clear();
		for (int j = 0; j < SelectedGroup.Spans.Count; j++)
		{
			SectionViews.Add($"Mặt cắt {j + 1}");
		}
		if (SectionViews.Count > 0)
		{
			SelectedSectionView = SectionViews[0];
		}
		PopulateBeamListItems();
		qARHZrVeKrO();
		x66HZ3kDxAs();
		UpdateCanvas();
	}

	private void PopulateBeamListItems()
	{
		BeamLevelItems.Clear();
		if (WyqHP17LsSk?.Groups == null)
		{
			return;
		}
		IEnumerable<SlopedBeamGroup> enumerable = WyqHP17LsSk.Groups.AsEnumerable();
		if (!string.IsNullOrWhiteSpace(SearchText))
		{
			enumerable = enumerable.Where((SlopedBeamGroup slopedBeamGroup_1) => slopedBeamGroup_1.Name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		if (!IsGroupByLevel)
		{
			SlopedBeamLevelNode slopedBeamLevelNode = new SlopedBeamLevelNode
			{
				LevelName = "Tất cả"
			};
			int num = 0;
			foreach (SlopedBeamGroup item3 in enumerable)
			{
				SlopedBeamGroupNode item = lhEHZ6rfytR(item3, num++);
				slopedBeamLevelNode.BeamGroups.Add(item);
			}
			if (slopedBeamLevelNode.BeamGroups.Count > 0)
			{
				BeamLevelItems.Add(slopedBeamLevelNode);
			}
			return;
		}
		SlopedBeamLevelNode slopedBeamLevelNode2 = new SlopedBeamLevelNode
		{
			LevelName = "Level 1"
		};
		int num2 = 0;
		foreach (SlopedBeamGroup item4 in enumerable)
		{
			SlopedBeamGroupNode item2 = lhEHZ6rfytR(item4, num2++);
			slopedBeamLevelNode2.BeamGroups.Add(item2);
		}
		if (slopedBeamLevelNode2.BeamGroups.Count > 0)
		{
			BeamLevelItems.Add(slopedBeamLevelNode2);
		}
	}

	private SlopedBeamGroupNode lhEHZ6rfytR(SlopedBeamGroup slopedBeamGroup_1, int int_2)
	{
		SlopedBeamGroupNode slopedBeamGroupNode = new SlopedBeamGroupNode
		{
			GroupIndex = int_2,
			DisplayName = slopedBeamGroup_1.Name,
			Section = $"{slopedBeamGroup_1.Width:F0}x{slopedBeamGroup_1.Height:F0}",
			SlopeAngle = slopedBeamGroup_1.SlopeAngle,
			SpanInfo = $"{slopedBeamGroup_1.Spans.Count} nhịp"
		};
		for (int i = 0; i < slopedBeamGroup_1.Spans.Count; i++)
		{
			SlopedBeamSpan slopedBeamSpan2 = slopedBeamGroup_1.Spans[i];
			SlopedBeamSpanNode pXJZ9ySb6b7 = new SlopedBeamSpanNode
			{
				SpanIndex = i,
				GroupIndex = int_2,
				DisplayName = $"Nhịp {i + 1}",
				Section = $"{slopedBeamSpan2.Width:F0}x{slopedBeamSpan2.Height:F0}",
				Length = $"{slopedBeamSpan2.ActualLength:F0}",
				ActualLength = slopedBeamSpan2.ActualLength,
				DistributionType = (slopedBeamGroup_1.SpanDistributionOverrides.ContainsKey(i) ? slopedBeamGroup_1.SpanDistributionOverrides[i] : StirrupDistributionType.Uniform)
			};
			pXJZ9ySb6b7.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "DistributionType")
				{
					slopedBeamGroup_1.SpanDistributionOverrides[pXJZ9ySb6b7.SpanIndex] = pXJZ9ySb6b7.DistributionType;
					if (SelectedGroup == slopedBeamGroup_1)
					{
						UpdateCanvas();
					}
				}
			};
			slopedBeamGroupNode.SpanItems.Add(pXJZ9ySb6b7);
		}
		foreach (SlopedBeamSpanNode spanItem in slopedBeamGroupNode.SpanItems)
		{
			spanItem.ivYnDDhTOWa(slopedBeamGroup_1.RebarSets);
		}
		return slopedBeamGroupNode;
	}

	private void qARHZrVeKrO()
	{
		SupportDisplayList.Clear();
		if (SelectedGroup?.Supports == null)
		{
			return;
		}
		foreach (SlopedBeamSupport support in SelectedGroup.Supports)
		{
			SupportDisplayList.Add(new BeamSectionNameItem
			{
				Name = support.Name,
				Section = $"{support.Width:F0}x{support.Height:F0}"
			});
		}
	}

	private void UWOHZXpAeIj(SlopedBeamGroup slopedBeamGroup_1)
	{
	}

	private void zWNHZ08sNuV(string string_8)
	{
		CurrentMode = string_8;
		RefreshRebarList();
	}

	private void XXIHZ2VHL3b()
	{
		IsStirrupTabSelected = CurrentMode == "Stirrup";
		IsAddRebarTabSelected = CurrentMode == "TopAdd" || CurrentMode == "BottomAdd";
	}

	private void RefreshRebarList()
	{
		RebarList.Clear();
		if (SelectedGroup?.RebarSets == null)
		{
			return;
		}
		foreach (RebarSetModel item in SelectedGroup.RebarSets.Where((RebarSetModel rebarSetModel_0) => rebarSetModel_0.Type.ToString() == CurrentMode))
		{
			RebarList.Add(item);
		}
	}

	private void TrTHZfmcy7X()
	{
		if (BeamLevelItems == null)
		{
			return;
		}
		foreach (SlopedBeamLevelNode beamLevelItem in BeamLevelItems)
		{
			foreach (SlopedBeamGroupNode beamGroup in beamLevelItem.BeamGroups)
			{
				if (beamGroup.GroupIndex < 0 || beamGroup.GroupIndex >= WyqHP17LsSk.Groups.Count)
				{
					continue;
				}
				SlopedBeamGroup slopedBeamGroup = WyqHP17LsSk.Groups[beamGroup.GroupIndex];
				foreach (SlopedBeamSpanNode spanItem in beamGroup.SpanItems)
				{
					spanItem.ivYnDDhTOWa(slopedBeamGroup.RebarSets);
				}
			}
		}
	}

	private void UpdateCanvas()
	{
		TrTHZfmcy7X();
		CanvasLines.Clear();
		CanvasShapes.Clear();
		CanvasTexts.Clear();
		if (SelectedGroup != null)
		{
			UjbHZSSCoqO();
			humHZI4GJsu();
		}
	}

	private void humHZI4GJsu()
	{
		if (SelectedGroup?.Supports != null && SelectedGroup.Supports.Any())
		{
			_ = SelectedGroup.IsApex;
			_ = SelectedGroup.Supports.OrderBy((SlopedBeamSupport x) => x.CenterParam).ToList().Count;
		}
	}

	private void lP2HZyXZXO6(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15)
	{
	}

	private void UjbHZSSCoqO()
	{
		if (SelectedGroup == null || SelectedGroup.Spans.Count == 0)
		{
			return;
		}
		double num = 800.0;
		double num2 = 400.0;
		double num3 = 80.0;
		double num4 = 80.0;
		double num5 = 60.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = ((SelectedGroup.Height <= 0.0) ? 300.0 : SelectedGroup.Height);
		foreach (SlopedBeamSpan span in SelectedGroup.Spans)
		{
			double slopeAngle = span.SlopeAngle;
			double num9 = span.ActualLength * Math.Cos(Math.Abs(slopeAngle));
			double num10 = span.ActualLength * Math.Sin(Math.Abs(slopeAngle));
			num6 += num9;
			num7 += num10;
		}
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = Path.Combine(text, "debug_canvas_geometry.txt");
			string value = $"DrawSlopedBeamElevation: TotalHorizLen={num6:F0} SectionH={num8} VertDrop={num7:F0} Spans={SelectedGroup.Spans.Count}";
			File.WriteAllText(path, $"[{DateTime.Now:HH:mm:ss}] {value}\n");
			foreach (SlopedBeamSpan span2 in SelectedGroup.Spans)
			{
				File.AppendAllText(path, $"[{DateTime.Now:HH:mm:ss}] Span ActLen={span2.ActualLength:F0} Slope={span2.SlopeAngle:F2}\n");
			}
		}
		catch
		{
		}
		double num11 = num - 2.0 * num3;
		double num12 = num2 - num4 - num5;
		double val = num11 / Math.Max(num6, 1.0);
		double val2 = num7 + num8;
		double val3 = num12 / Math.Max(val2, 1.0);
		double num13 = Math.Min(val, val3);
		if (!(num13 >= 0.02))
		{
			num13 = 0.02;
		}
		if (!(num13 <= 0.5))
		{
			num13 = 0.5;
		}
		num13 *= 1.5;
		double num14 = Math.Max(num8 * num13, 30.0);
		double num15 = num7 * num13 + num14;
		double double_ = num4 + (num12 - num15) / 2.0;
		if (SelectedGroup.Spans.Select((SlopedBeamSpan s) => s.Beam.Id).Distinct().Count() == 2)
		{
			yI6HZWuJNWt(num3, double_, num13, num14, num);
		}
		else
		{
			SOnHZqO18Dp(num3, double_, num13, num14);
		}
	}

	private void yI6HZWuJNWt(double double_10, double double_11, double double_12, double double_13, double double_14)
	{
		_003C_003Ec__DisplayClass286_0 CS_0024_003C_003E8__locals142 = new _003C_003Ec__DisplayClass286_0();
		CS_0024_003C_003E8__locals142.vjnZ9Yeup94 = this;
		CS_0024_003C_003E8__locals142.CrKZ9dvdqh8 = double_12;
		if (SelectedGroup.Spans.Count < 2)
		{
			return;
		}
		CS_0024_003C_003E8__locals142.uguZ9gr17XR = SelectedGroup.Spans[0];
		List<SlopedBeamSpan> list = SelectedGroup.Spans.Where((SlopedBeamSpan s) => s.Beam.Id == CS_0024_003C_003E8__locals142.uguZ9gr17XR.Beam.Id).ToList();
		List<SlopedBeamSpan> list2 = SelectedGroup.Spans.Where((SlopedBeamSpan s) => s.Beam.Id != CS_0024_003C_003E8__locals142.uguZ9gr17XR.Beam.Id).ToList();
		double num = list.Sum((SlopedBeamSpan s) => s.ActualLength);
		double num2 = list2.Sum((SlopedBeamSpan s) => s.ActualLength);
		double num3 = num;
		double num4 = num2;
		SlopedBeamSupport slopedBeamSupport = SelectedGroup.Supports.FirstOrDefault();
		SlopedBeamSupport slopedBeamSupport2 = SelectedGroup.Supports.LastOrDefault();
		double num5 = Math.Abs(list[0].SlopeAngle);
		double num6 = Math.Abs(list2[0].SlopeAngle);
		double num7 = num * Math.Cos(num5) + num2 * Math.Cos(num6);
		CS_0024_003C_003E8__locals142.CrKZ9dvdqh8 = (double_14 - 150.0) / num7;
		CS_0024_003C_003E8__locals142.CrKZ9dvdqh8 = Math.Min(CS_0024_003C_003E8__locals142.CrKZ9dvdqh8, 0.12);
		CS_0024_003C_003E8__locals142.CrKZ9dvdqh8 *= 1.5;
		double num8 = SelectedGroup.Supports.FirstOrDefault()?.Width ?? 300.0;
		double num9 = num8 * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
		double num10 = num * Math.Cos(num5) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
		double num11 = num * Math.Sin(num5) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
		double num12 = num2 * Math.Cos(num6) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
		double num13 = num2 * Math.Sin(num6) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
		CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv = double_10 + 80.0;
		CS_0024_003C_003E8__locals142.HOLZ9aGbukQ = double_11 + num11 + double_13 + 100.0;
		CS_0024_003C_003E8__locals142.BosZ9kSPFvr = CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv + num10;
		CS_0024_003C_003E8__locals142.IGWZ9oDdspw = CS_0024_003C_003E8__locals142.HOLZ9aGbukQ - num11;
		double num14 = CS_0024_003C_003E8__locals142.BosZ9kSPFvr + num12;
		double num15 = CS_0024_003C_003E8__locals142.IGWZ9oDdspw + num13;
		double num16 = CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv;
		double num17 = CS_0024_003C_003E8__locals142.HOLZ9aGbukQ;
		foreach (SlopedBeamSpan item in list)
		{
			double actualLength = item.ActualLength;
			double num18 = actualLength * Math.Cos(num5) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
			double num19 = actualLength * Math.Sin(num5) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
			double num20 = num16 + num18;
			double num21 = num17 - num19;
			double num22 = (num16 + num20) / 2.0;
			double num23 = (num17 + num21) / 2.0;
			CanvasTexts.Add(new CanvasTextItem
			{
				Text = (item.DisplayName ?? $"Span {SelectedGroup.Spans.IndexOf(item) + 1}"),
				X = num22 - 20.0,
				Y = num23 - 40.0,
				Color = Brushes.Red,
				FontSize = 14.0,
				FontWeight = FontWeights.Bold
			});
			CS_0024_003C_003E8__locals142.glkZ9qu2QKy(SelectedGroup.Spans.IndexOf(item), num16, num17, num5, actualLength, double_13, isRising: true);
			num16 = num20;
			num17 = num21;
		}
		num16 = CS_0024_003C_003E8__locals142.BosZ9kSPFvr;
		num17 = CS_0024_003C_003E8__locals142.IGWZ9oDdspw;
		foreach (SlopedBeamSpan item2 in list2)
		{
			double actualLength2 = item2.ActualLength;
			double num24 = actualLength2 * Math.Cos(num6) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
			double num25 = actualLength2 * Math.Sin(num6) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
			double num26 = num16 + num24;
			double num27 = num17 + num25;
			double num28 = (num16 + num26) / 2.0;
			double num29 = (num17 + num27) / 2.0;
			CanvasTexts.Add(new CanvasTextItem
			{
				Text = (item2.DisplayName ?? $"Span {SelectedGroup.Spans.IndexOf(item2) + 1}"),
				X = num28 - 20.0,
				Y = num29 - 40.0,
				Color = Brushes.Red,
				FontSize = 14.0,
				FontWeight = FontWeights.Bold
			});
			CS_0024_003C_003E8__locals142.glkZ9qu2QKy(SelectedGroup.Spans.IndexOf(item2), num16, num17, num6, actualLength2, double_13, isRising: false);
			num16 = num26;
			num17 = num27;
		}
		PAMHZgMb92G(list, list2, CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv, CS_0024_003C_003E8__locals142.HOLZ9aGbukQ, CS_0024_003C_003E8__locals142.BosZ9kSPFvr, CS_0024_003C_003E8__locals142.IGWZ9oDdspw, CS_0024_003C_003E8__locals142.CrKZ9dvdqh8, double_13, true);
		double num30 = Math.Sin(num5) * double_13;
		double num31 = Math.Cos(num5) * double_13;
		double num32 = (0.0 - Math.Sin(num6)) * double_13;
		double num33 = Math.Cos(num6) * double_13;
		CS_0024_003C_003E8__locals142.bOIZ94KSfvM = CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv + num30;
		CS_0024_003C_003E8__locals142.hU8Z9EYm6Og = CS_0024_003C_003E8__locals142.HOLZ9aGbukQ + num31;
		double num34 = num14 + num32;
		double num35 = num15 + num33;
		CS_0024_003C_003E8__locals142.m1 = 0.0 - Math.Tan(num5);
		CS_0024_003C_003E8__locals142.m2 = Math.Tan(num6);
		CS_0024_003C_003E8__locals142.q3XZ9FS6Kb2 = (CS_0024_003C_003E8__locals142.m1 * CS_0024_003C_003E8__locals142.bOIZ94KSfvM - CS_0024_003C_003E8__locals142.m2 * num34 + num35 - CS_0024_003C_003E8__locals142.hU8Z9EYm6Og) / (CS_0024_003C_003E8__locals142.m1 - CS_0024_003C_003E8__locals142.m2);
		CS_0024_003C_003E8__locals142.KDZZ9ANSFlQ = CS_0024_003C_003E8__locals142.m1 * (CS_0024_003C_003E8__locals142.q3XZ9FS6Kb2 - CS_0024_003C_003E8__locals142.bOIZ94KSfvM) + CS_0024_003C_003E8__locals142.hU8Z9EYm6Og;
		double num36 = slopedBeamSupport?.CenterParam ?? (num3 * 0.3);
		double num37 = slopedBeamSupport2?.CenterParam ?? (num3 + num4 * 0.7);
		double num38 = CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv + num36 * Math.Cos(num5) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
		double num39 = CS_0024_003C_003E8__locals142.BosZ9kSPFvr + (num37 - num3) * Math.Cos(num6) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
		double num40 = num38 - num9 / 2.0;
		double num41 = num38 + num9 / 2.0;
		double num42 = num39 - num9 / 2.0;
		double num43 = num39 + num9 / 2.0;
		double num44 = Math.Max(CS_0024_003C_003E8__locals142.HOLZ9aGbukQ, num15) + 100.0;
		double num45 = 50.0;
		double num46 = CS_0024_003C_003E8__locals142.VyVZ95kPBOB(num40);
		double num47 = CS_0024_003C_003E8__locals142.HdjZ9uoRkAE(num40);
		double num48 = CS_0024_003C_003E8__locals142.VyVZ95kPBOB(num41);
		double num49 = CS_0024_003C_003E8__locals142.HdjZ9uoRkAE(num41);
		double num50 = Math.Min(num46, num48) - num45;
		double num51 = CS_0024_003C_003E8__locals142.veJZ91SyVci(num42);
		double num52 = CS_0024_003C_003E8__locals142.I2CZ97pCmjK(num42);
		double num53 = CS_0024_003C_003E8__locals142.veJZ91SyVci(num43);
		double num54 = CS_0024_003C_003E8__locals142.I2CZ97pCmjK(num43);
		double num55 = Math.Min(num51, num53) - num45;
		CS_0024_003C_003E8__locals142.OaAZ9OKOVyG(num40, num50, num46, num47, num44, Math.Min(CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv, CS_0024_003C_003E8__locals142.bOIZ94KSfvM), Math.Max(CS_0024_003C_003E8__locals142.BosZ9kSPFvr, CS_0024_003C_003E8__locals142.q3XZ9FS6Kb2));
		CS_0024_003C_003E8__locals142.OaAZ9OKOVyG(num41, num50, num48, num49, num44, Math.Min(CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv, CS_0024_003C_003E8__locals142.bOIZ94KSfvM), Math.Max(CS_0024_003C_003E8__locals142.BosZ9kSPFvr, CS_0024_003C_003E8__locals142.q3XZ9FS6Kb2));
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num40,
			Y1 = num50,
			X2 = num41,
			Y2 = num50,
			Stroke = Brushes.DarkGray,
			Thickness = 1.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num40,
			Y1 = num44,
			X2 = num41,
			Y2 = num44,
			Stroke = Brushes.DarkGray,
			Thickness = 1.0
		});
		if (!(CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv >= num40))
		{
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv,
				Y1 = CS_0024_003C_003E8__locals142.HOLZ9aGbukQ,
				X2 = num40,
				Y2 = num46,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
		}
		if (!(CS_0024_003C_003E8__locals142.BosZ9kSPFvr <= num41))
		{
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num41,
				Y1 = num48,
				X2 = CS_0024_003C_003E8__locals142.BosZ9kSPFvr,
				Y2 = CS_0024_003C_003E8__locals142.IGWZ9oDdspw,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
		}
		if (!(CS_0024_003C_003E8__locals142.bOIZ94KSfvM >= num40))
		{
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = CS_0024_003C_003E8__locals142.bOIZ94KSfvM,
				Y1 = CS_0024_003C_003E8__locals142.hU8Z9EYm6Og,
				X2 = num40,
				Y2 = num47,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
		}
		if (!(CS_0024_003C_003E8__locals142.q3XZ9FS6Kb2 <= num41))
		{
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num41,
				Y1 = num49,
				X2 = CS_0024_003C_003E8__locals142.q3XZ9FS6Kb2,
				Y2 = CS_0024_003C_003E8__locals142.KDZZ9ANSFlQ,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
		}
		if (CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv < num40 - 1.0 || !(CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv <= num41 + 1.0) || CS_0024_003C_003E8__locals142.bOIZ94KSfvM < num40 - 1.0 || !(CS_0024_003C_003E8__locals142.bOIZ94KSfvM <= num41 + 1.0))
		{
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv,
				Y1 = CS_0024_003C_003E8__locals142.HOLZ9aGbukQ,
				X2 = CS_0024_003C_003E8__locals142.bOIZ94KSfvM,
				Y2 = CS_0024_003C_003E8__locals142.hU8Z9EYm6Og,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
		}
		CS_0024_003C_003E8__locals142.OaAZ9OKOVyG(num42, num55, num51, num52, num44, Math.Min(CS_0024_003C_003E8__locals142.BosZ9kSPFvr, CS_0024_003C_003E8__locals142.q3XZ9FS6Kb2), Math.Max(num14, num34));
		CS_0024_003C_003E8__locals142.OaAZ9OKOVyG(num43, num55, num53, num54, num44, Math.Min(CS_0024_003C_003E8__locals142.BosZ9kSPFvr, CS_0024_003C_003E8__locals142.q3XZ9FS6Kb2), Math.Max(num14, num34));
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num42,
			Y1 = num55,
			X2 = num43,
			Y2 = num55,
			Stroke = Brushes.DarkGray,
			Thickness = 1.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num42,
			Y1 = num44,
			X2 = num43,
			Y2 = num44,
			Stroke = Brushes.DarkGray,
			Thickness = 1.0
		});
		if (!(CS_0024_003C_003E8__locals142.BosZ9kSPFvr >= num42))
		{
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = CS_0024_003C_003E8__locals142.BosZ9kSPFvr,
				Y1 = CS_0024_003C_003E8__locals142.IGWZ9oDdspw,
				X2 = num42,
				Y2 = num51,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
		}
		if (!(num14 <= num43))
		{
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num43,
				Y1 = num53,
				X2 = num14,
				Y2 = num15,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
		}
		if (!(CS_0024_003C_003E8__locals142.q3XZ9FS6Kb2 >= num42))
		{
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = CS_0024_003C_003E8__locals142.q3XZ9FS6Kb2,
				Y1 = CS_0024_003C_003E8__locals142.KDZZ9ANSFlQ,
				X2 = num42,
				Y2 = num52,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
		}
		if (!(num34 <= num43))
		{
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num43,
				Y1 = num54,
				X2 = num34,
				Y2 = num35,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
		}
		if (num14 < num42 - 1.0 || !(num14 <= num43 + 1.0) || !(num34 >= num42 - 1.0) || !(num34 <= num43 + 1.0))
		{
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num14,
				Y1 = num15,
				X2 = num34,
				Y2 = num35,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
		}
		foreach (SlopedBeamSupport support in SelectedGroup.Supports)
		{
			double num56 = 0.0;
			num56 = ((!(support.CenterParam > num + 1.0)) ? (CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv + support.CenterParam * Math.Cos(num5) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8) : (CS_0024_003C_003E8__locals142.BosZ9kSPFvr + (support.CenterParam - num) * Math.Cos(num6) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8));
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num56,
				Y1 = double_11 - 20.0,
				X2 = num56,
				Y2 = num44 + 40.0,
				Stroke = Brushes.Gray,
				Thickness = 1.0,
				DashArray = new DoubleCollection { 4.0, 4.0 }
			});
			CanvasTexts.Add(new CanvasTextItem
			{
				Text = support.Name,
				X = num56 - 10.0,
				Y = num44 + 45.0,
				Color = Brushes.Gray,
				FontSize = 11.0,
				FontWeight = FontWeights.Bold
			});
		}
		double num57 = 0.0;
		for (int num58 = 0; num58 < list.Count; num58++)
		{
			SlopedBeamSpan slopedBeamSpan2 = list[num58];
			double startX = CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv + num57 * Math.Cos(num5) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
			double startY = CS_0024_003C_003E8__locals142.HOLZ9aGbukQ - num57 * Math.Sin(num5) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
			CS_0024_003C_003E8__locals142.glkZ9qu2QKy(SelectedGroup.Spans.IndexOf(slopedBeamSpan2), startX, startY, num5, slopedBeamSpan2.ActualLength, double_13, isRising: true);
			num57 += slopedBeamSpan2.ActualLength;
		}
		double num59 = 0.0;
		for (int num60 = 0; num60 < list2.Count; num60++)
		{
			SlopedBeamSpan slopedBeamSpan3 = list2[num60];
			double startX2 = CS_0024_003C_003E8__locals142.BosZ9kSPFvr + num59 * Math.Cos(num6) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
			double startY2 = CS_0024_003C_003E8__locals142.IGWZ9oDdspw + num59 * Math.Sin(num6) * CS_0024_003C_003E8__locals142.CrKZ9dvdqh8;
			CS_0024_003C_003E8__locals142.glkZ9qu2QKy(SelectedGroup.Spans.IndexOf(slopedBeamSpan3), startX2, startY2, num6, slopedBeamSpan3.ActualLength, double_13, isRising: false);
			num59 += slopedBeamSpan3.ActualLength;
		}
		foreach (RebarSetModel item3 in RebarList.Where((RebarSetModel r) => r.Type != BeamRebarType.Stirrup))
		{
			if (item3.Quantity == 0)
			{
				continue;
			}
			bool flag = item3.Type == BeamRebarType.TopMain || item3.Type == BeamRebarType.TopAdd;
			bool flag2;
			SolidColorBrush stroke = ((flag2 = item3 == CurrentRebarSet) ? Brushes.Red : Brushes.BlueViolet);
			double thickness = 2.0;
			double num61 = 6.0;
			double num62 = 3.0 + (double)(item3.LayerIndex - 1) * num61;
			if (item3.Type == BeamRebarType.TopMain || item3.Type == BeamRebarType.BottomMain)
			{
				double num63 = Math.Sin(num5);
				double num64 = Math.Cos(num5);
				double num65 = (flag ? 1 : (-1));
				double num66 = 0.0 - Math.Sin(num6);
				double num67 = Math.Cos(num6);
				double num68 = (flag ? 1 : (-1));
				double num69 = ((!flag) ? CS_0024_003C_003E8__locals142.bOIZ94KSfvM : CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv);
				double num70 = (flag ? CS_0024_003C_003E8__locals142.HOLZ9aGbukQ : CS_0024_003C_003E8__locals142.hU8Z9EYm6Og);
				double num71 = ((!flag) ? CS_0024_003C_003E8__locals142.q3XZ9FS6Kb2 : CS_0024_003C_003E8__locals142.BosZ9kSPFvr);
				double num72 = (flag ? CS_0024_003C_003E8__locals142.IGWZ9oDdspw : CS_0024_003C_003E8__locals142.KDZZ9ANSFlQ);
				double num73 = (flag ? num14 : num34);
				double num74 = ((!flag) ? num35 : num15);
				double num75 = num69 + num65 * num62 * num63;
				double num76 = num70 + num65 * num62 * num64;
				double num77 = num71 + num65 * num62 * num63;
				double num78 = num72 + num65 * num62 * num64;
				double num79 = num71 + num68 * num62 * num66;
				double num80 = num72 + num68 * num62 * num67;
				double num81 = num73 + num68 * num62 * num66;
				double num82 = num74 + num68 * num62 * num67;
				CanvasLines.Add(new CanvasLineItem
				{
					X1 = num75,
					Y1 = num76,
					X2 = num77,
					Y2 = num78,
					Stroke = stroke,
					Thickness = thickness
				});
				if (flag2 && (item3.Type == BeamRebarType.TopAdd || item3.Type == BeamRebarType.BottomAdd))
				{
					rtmHZOfj5RS(num75, num76, num77, num78, flag, CS_0024_003C_003E8__locals142.CrKZ9dvdqh8);
				}
				CanvasLines.Add(new CanvasLineItem
				{
					X1 = num79,
					Y1 = num80,
					X2 = num81,
					Y2 = num82,
					Stroke = stroke,
					Thickness = thickness
				});
				if (flag2 && (item3.Type == BeamRebarType.TopAdd || item3.Type == BeamRebarType.BottomAdd))
				{
					rtmHZOfj5RS(num79, num80, num81, num82, flag, CS_0024_003C_003E8__locals142.CrKZ9dvdqh8);
				}
				if (item3.Type == BeamRebarType.TopMain || item3.Type == BeamRebarType.BottomMain)
				{
					CanvasLines.Add(new CanvasLineItem
					{
						X1 = num77,
						Y1 = num78,
						X2 = num79,
						Y2 = num80,
						Stroke = stroke,
						Thickness = thickness
					});
				}
			}
		}
		CanvasTexts.Add(new CanvasTextItem
		{
			X = CS_0024_003C_003E8__locals142.BosZ9kSPFvr - 15.0,
			Y = CS_0024_003C_003E8__locals142.IGWZ9oDdspw - 25.0,
			Text = "Đỉnh",
			Color = Brushes.Green,
			FontSize = 11.0
		});
		ObservableCollection<CanvasTextItem> canvasTexts = CanvasTexts;
		CanvasTextItem canvasTextItem = new CanvasTextItem
		{
			X = num38 - 10.0,
			Y = num44 + 15.0
		};
		object obj;
		if (slopedBeamSupport == null)
		{
			obj = null;
		}
		else
		{
			obj = slopedBeamSupport.Name;
			if (obj != null)
			{
				goto IL_1014;
			}
		}
		obj = "G1";
		goto IL_1014;
		IL_1014:
		canvasTextItem.Text = (string)obj;
		canvasTextItem.Color = Brushes.Blue;
		canvasTextItem.FontSize = 11.0;
		canvasTexts.Add(canvasTextItem);
		ObservableCollection<CanvasTextItem> canvasTexts2 = CanvasTexts;
		CanvasTextItem canvasTextItem2 = new CanvasTextItem
		{
			X = num39 - 10.0,
			Y = num44 + 15.0
		};
		object obj2;
		if (slopedBeamSupport2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = slopedBeamSupport2.Name;
			if (obj2 != null)
			{
				goto IL_1077;
			}
		}
		obj2 = "G2";
		goto IL_1077;
		IL_1077:
		canvasTextItem2.Text = (string)obj2;
		canvasTextItem2.Color = Brushes.Blue;
		canvasTextItem2.FontSize = 11.0;
		canvasTexts2.Add(canvasTextItem2);
		hyvHZ8gSTns(CS_0024_003C_003E8__locals142.MQWZ9KoA3Fv, CS_0024_003C_003E8__locals142.HOLZ9aGbukQ, CS_0024_003C_003E8__locals142.BosZ9kSPFvr, CS_0024_003C_003E8__locals142.IGWZ9oDdspw, -25.0, $"{num3:F0}");
		hyvHZ8gSTns(CS_0024_003C_003E8__locals142.BosZ9kSPFvr, CS_0024_003C_003E8__locals142.IGWZ9oDdspw, num14, num15, -25.0, $"{num4:F0}");
		double num83 = num44 + 45.0;
		aljHZ79aVxT(num40, num41, num83, $"{num8:F0}");
		aljHZ79aVxT(num42, num43, num83, $"{num8:F0}");
		double double_15 = num83 + 30.0;
		aljHZ79aVxT(num38, num39, double_15, $"{Math.Abs(num37 - num36):F0}");
	}

	private void hyvHZ8gSTns(double double_10, double double_11, double double_12, double double_13, double double_14, string string_8)
	{
		double num = double_12 - double_10;
		double num2 = double_13 - double_11;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1.0)
		{
			double num4 = (0.0 - num2) / num3;
			double num5 = num / num3;
			double num6 = double_10 + num4 * Math.Abs(double_14);
			double num7 = double_11 + num5 * Math.Abs(double_14);
			double num8 = double_12 + num4 * Math.Abs(double_14);
			double num9 = double_13 + num5 * Math.Abs(double_14);
			if (!(double_14 >= 0.0))
			{
				num6 = double_10 - num4 * Math.Abs(double_14);
				num7 = double_11 - num5 * Math.Abs(double_14);
				num8 = double_12 - num4 * Math.Abs(double_14);
				num9 = double_13 - num5 * Math.Abs(double_14);
			}
			double num10 = 3.0;
			double num11 = -3.0;
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num6,
				Y1 = num7,
				X2 = num8,
				Y2 = num9,
				Stroke = Brushes.LightGray,
				Thickness = 1.0
			});
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = double_10,
				Y1 = double_11,
				X2 = num6 + num5 * 5.0,
				Y2 = num7 - num4 * 5.0,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = double_12,
				Y1 = double_13,
				X2 = num8 + num5 * 5.0,
				Y2 = num9 - num4 * 5.0,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num6 - num10,
				Y1 = num7 - num11,
				X2 = num6 + num10,
				Y2 = num7 + num11,
				Stroke = Brushes.LightGray,
				Thickness = 1.0
			});
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num8 - num10,
				Y1 = num9 - num11,
				X2 = num8 + num10,
				Y2 = num9 + num11,
				Stroke = Brushes.LightGray,
				Thickness = 1.0
			});
			double num12 = (num6 + num8) / 2.0;
			double num13 = (num7 + num9) / 2.0;
			double num14 = Math.Atan2(num2, num) * 180.0 / Math.PI;
			if (!(num14 <= 90.0))
			{
				num14 -= 180.0;
			}
			if (!(num14 >= -90.0))
			{
				num14 += 180.0;
			}
			CanvasTexts.Add(new CanvasTextItem
			{
				X = num12 - 10.0,
				Y = num13 - 10.0,
				Text = string_8,
				Color = Brushes.White,
				FontSize = 8.0,
				FontWeight = FontWeights.Bold,
				Angle = num14,
				HasBackground = false,
				TextAlignment = TextAlignment.Center
			});
		}
	}

	private void dpGHZ5o4ToD(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, string string_8, string string_9, bool bool_7)
	{
		double num = double_10 - double_12 / 2.0;
		double num2 = double_10 + double_12 / 2.0;
		double num3 = double_11 - double_13;
		double num4 = double_11 + double_13;
		Math.Tan(double_14);
		Math.Tan(double_14);
		if (string_8 == "right")
		{
			Math.Tan(double_14);
			Math.Tan(double_14);
		}
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num,
			Y1 = num3,
			X2 = num,
			Y2 = num4,
			Stroke = Brushes.DarkGray,
			Thickness = 2.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num2,
			Y1 = num3,
			X2 = num2,
			Y2 = num4,
			Stroke = Brushes.DarkGray,
			Thickness = 2.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num,
			Y1 = num4,
			X2 = num2,
			Y2 = num4,
			Stroke = Brushes.DarkGray,
			Thickness = 2.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num,
			Y1 = num3,
			X2 = num2,
			Y2 = num3,
			Stroke = Brushes.DarkGray,
			Thickness = 2.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = double_10,
			Y1 = num3 - 20.0,
			X2 = double_10,
			Y2 = num4 + 20.0,
			Stroke = Brushes.Gray,
			Thickness = 1.0
		});
		CanvasTexts.Add(new CanvasTextItem
		{
			X = double_10 - 10.0,
			Y = num4 + 25.0,
			Text = string_9,
			Color = Brushes.Blue,
			FontSize = 12.0
		});
		string text = ((!bool_7) ? "Dầm" : "Cột");
		CanvasTexts.Add(new CanvasTextItem
		{
			X = double_10 - 15.0,
			Y = num4 + 40.0,
			Text = text,
			Color = Brushes.DarkGray,
			FontSize = 9.0
		});
	}

	private void XpsHZuYb1yv(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, string string_8, double double_16, bool bool_7 = false, bool bool_8 = false, List<Tuple<double, double>> list_0 = null)
	{
		double num = double_12 - double_10;
		double num2 = double_13 - double_11;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1.0)
		{
			double num4 = num / num3;
			double num5 = 0.0 - num2 / num3;
			double num6 = num4;
			if (!(num6 >= 0.0))
			{
				num5 = 0.0 - num5;
				num6 = 0.0 - num6;
			}
			double num7 = double_10 + num5 * double_14;
			double num8 = double_11 + num6 * double_14;
			double num9 = double_12 + num5 * double_14;
			double num10 = double_13 + num6 * double_14;
			ofLHP09BVrn(double_10, double_11, double_12, double_13, Brushes.DarkGray, 1.0);
			ofLHP09BVrn(num7, num8, num9, num10, Brushes.DarkGray, 1.0);
			if (!bool_7)
			{
				CanvasLines.Add(new CanvasLineItem
				{
					X1 = double_10,
					Y1 = double_11,
					X2 = num7,
					Y2 = num8,
					Stroke = Brushes.DarkGray,
					Thickness = 1.0
				});
			}
			if (!bool_8)
			{
				CanvasLines.Add(new CanvasLineItem
				{
					X1 = double_12,
					Y1 = double_13,
					X2 = num9,
					Y2 = num10,
					Stroke = Brushes.DarkGray,
					Thickness = 1.0
				});
			}
		}
		void ofLHP09BVrn(double num12, double num17, double num13, double num16, Brush brush_0, double thickness)
		{
			if (list_0 != null && list_0.Count != 0)
			{
				List<Tuple<double, double>> list = list_0.OrderBy((Tuple<double, double> r) => r.Item1).ToList();
				double num11 = Math.Min(num12, num13);
				double num14 = Math.Max(num12, num13);
				double num15 = ((Math.Abs(num13 - num12) <= 0.1) ? 0.0 : ((num16 - num17) / (num13 - num12)));
				double num18 = num11;
				foreach (Tuple<double, double> item3 in list)
				{
					double item = item3.Item1;
					double item2 = item3.Item2;
					if (!(num18 >= item) && item <= num14)
					{
						double num19 = Math.Min(item, num14);
						double y = num17 + (num18 - num12) * num15;
						double y2 = num17 + (num19 - num12) * num15;
						if (num19 > num18)
						{
							CanvasLines.Add(new CanvasLineItem
							{
								X1 = num18,
								Y1 = y,
								X2 = num19,
								Y2 = y2,
								Stroke = brush_0,
								Thickness = thickness
							});
						}
					}
					num18 = Math.Max(num18, item2);
				}
				if (!(num18 >= num14))
				{
					double y3 = num17 + (num18 - num12) * num15;
					CanvasLines.Add(new CanvasLineItem
					{
						X1 = num18,
						Y1 = y3,
						X2 = num14,
						Y2 = num16,
						Stroke = brush_0,
						Thickness = thickness
					});
				}
			}
			else
			{
				CanvasLines.Add(new CanvasLineItem
				{
					X1 = num12,
					Y1 = num17,
					X2 = num13,
					Y2 = num16,
					Stroke = brush_0,
					Thickness = thickness
				});
			}
		}
	}

	private void j1eHZ1CkQO4(double double_10, double double_11, double double_12, double double_13, string string_8)
	{
		double num = double_10 - double_12 / 2.0;
		double num2 = double_10 + double_12 / 2.0;
		double num3 = double_11 + double_13;
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num,
			Y1 = double_11,
			X2 = num2,
			Y2 = double_11,
			Stroke = Brushes.DarkGray,
			Thickness = 2.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num2,
			Y1 = double_11,
			X2 = num2,
			Y2 = num3,
			Stroke = Brushes.DarkGray,
			Thickness = 2.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num2,
			Y1 = num3,
			X2 = num,
			Y2 = num3,
			Stroke = Brushes.DarkGray,
			Thickness = 2.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num,
			Y1 = num3,
			X2 = num,
			Y2 = double_11,
			Stroke = Brushes.DarkGray,
			Thickness = 2.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num,
			Y1 = double_11,
			X2 = num2,
			Y2 = num3,
			Stroke = Brushes.LightGray,
			Thickness = 1.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = num2,
			Y1 = double_11,
			X2 = num,
			Y2 = num3,
			Stroke = Brushes.LightGray,
			Thickness = 1.0
		});
		CanvasTexts.Add(new CanvasTextItem
		{
			X = double_10 - 10.0,
			Y = num3 + 10.0,
			Text = string_8,
			Color = Brushes.Blue,
			FontSize = 12.0
		});
	}

	private void aljHZ79aVxT(double double_10, double double_11, double double_12, string string_8)
	{
		double num = 3.0;
		double num2 = -3.0;
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = double_10,
			Y1 = double_12,
			X2 = double_11,
			Y2 = double_12,
			Stroke = Brushes.LightGray,
			Thickness = 1.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = double_10,
			Y1 = double_12 - 10.0,
			X2 = double_10,
			Y2 = double_12 + 5.0,
			Stroke = Brushes.DarkGray,
			Thickness = 0.5
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = double_11,
			Y1 = double_12 - 10.0,
			X2 = double_11,
			Y2 = double_12 + 5.0,
			Stroke = Brushes.DarkGray,
			Thickness = 0.5
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = double_10 - num,
			Y1 = double_12 - num2,
			X2 = double_10 + num,
			Y2 = double_12 + num2,
			Stroke = Brushes.LightGray,
			Thickness = 1.0
		});
		CanvasLines.Add(new CanvasLineItem
		{
			X1 = double_11 - num,
			Y1 = double_12 - num2,
			X2 = double_11 + num,
			Y2 = double_12 + num2,
			Stroke = Brushes.LightGray,
			Thickness = 1.0
		});
		CanvasTexts.Add(new CanvasTextItem
		{
			X = (double_10 + double_11) / 2.0 - 10.0,
			Y = double_12 - 12.0,
			Text = string_8,
			Color = Brushes.White,
			FontSize = 8.0,
			HasBackground = false,
			TextAlignment = TextAlignment.Center
		});
	}

	private void rtmHZOfj5RS(double double_10, double double_11, double double_12, double double_13, bool bool_7, double double_14, string string_8 = null)
	{
		double num = double_12 - double_10;
		double num2 = double_13 - double_11;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 5.0)
		{
			double num4 = (0.0 - num2) / num3;
			double num5 = num / num3;
			double num6 = ((!bool_7) ? 85 : (-45));
			double num7 = num4 * num6;
			double num8 = num5 * num6;
			double num9 = double_10 + num7;
			double num10 = double_11 + num8;
			double num11 = double_12 + num7;
			double num12 = double_13 + num8;
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num9,
				Y1 = num10,
				X2 = num11,
				Y2 = num12,
				Stroke = Brushes.LightGray,
				Thickness = 1.0
			});
			double num13 = 3.0;
			double num14 = -3.0;
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = double_10,
				Y1 = double_11,
				X2 = num9 + num4 * 5.0,
				Y2 = num10 + num5 * 5.0,
				Stroke = Brushes.DarkGray,
				Thickness = 0.5
			});
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = double_12,
				Y1 = double_13,
				X2 = num11 + num4 * 5.0,
				Y2 = num12 + num5 * 5.0,
				Stroke = Brushes.DarkGray,
				Thickness = 0.5
			});
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num9 - num13,
				Y1 = num10 - num14,
				X2 = num9 + num13,
				Y2 = num10 + num14,
				Stroke = Brushes.LightGray,
				Thickness = 1.0
			});
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num11 - num13,
				Y1 = num12 - num14,
				X2 = num11 + num13,
				Y2 = num12 + num14,
				Stroke = Brushes.LightGray,
				Thickness = 1.0
			});
			double num15 = (num9 + num11) / 2.0;
			double num16 = (num10 + num12) / 2.0;
			double value = num3 / double_14;
			string text = string_8 ?? $"{value:F0}";
			double num17 = Math.Atan2(num2, num) * 180.0 / Math.PI;
			if (!(num17 <= 90.0))
			{
				num17 -= 180.0;
			}
			if (!(num17 >= -90.0))
			{
				num17 += 180.0;
			}
			CanvasTexts.Add(new CanvasTextItem
			{
				X = num15 - 10.0,
				Y = num16 - 10.0,
				Text = text,
				Color = Brushes.White,
				FontSize = 8.0,
				FontWeight = FontWeights.Bold,
				Angle = num17,
				HasBackground = false,
				TextAlignment = TextAlignment.Center
			});
		}
	}

	private void SOnHZqO18Dp(double double_10, double double_11, double double_12, double double_13)
	{
		int count = SelectedGroup.Spans.Count;
		double uWmZxxvESGK = ((count <= 0) ? 0.0 : SelectedGroup.Spans[0].SlopeAngle);
		List<Tuple<double, double>> list = new List<Tuple<double, double>>();
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < SelectedGroup.Supports.Count; i++)
		{
			SlopedBeamSupport slopedBeamSupport = SelectedGroup.Supports[i];
			double num3 = double_10 + slopedBeamSupport.CenterParam * Math.Cos(uWmZxxvESGK) * double_12;
			double num4 = ((slopedBeamSupport.Width <= 0.0) ? 300.0 : slopedBeamSupport.Width) * double_12;
			double num5 = num3 - num4 / 2.0;
			double num6 = num3 + num4 / 2.0;
			list.Add(Tuple.Create(num5, num6));
			if (i == 0)
			{
				num = num5;
			}
			if (i == SelectedGroup.Supports.Count - 1)
			{
				num2 = num6;
			}
		}
		if (SelectedGroup.Supports.Count > 0)
		{
			list.Add(Tuple.Create(-100000.0, num));
			list.Add(Tuple.Create(num2, 100000.0));
		}
		double num7 = 0.0;
		for (int j = 0; j < SelectedGroup.Spans.Count; j++)
		{
			SlopedBeamSpan slopedBeamSpan2 = SelectedGroup.Spans[j];
			double num8 = double_10 + num7 * Math.Cos(uWmZxxvESGK) * double_12;
			double num9 = num8 + slopedBeamSpan2.ActualLength * Math.Cos(uWmZxxvESGK) * double_12;
			double double_14 = aBXHP2vjQ1v(num8);
			double double_15 = aBXHP2vjQ1v(num9);
			double double_16 = ((!(slopedBeamSpan2.Height <= 0.0)) ? slopedBeamSpan2.Height : 300.0) * double_12;
			if (j == 0)
			{
				num8 = num - 100.0;
				double_14 = aBXHP2vjQ1v(num8);
			}
			if (j == SelectedGroup.Spans.Count - 1)
			{
				num9 = num2 + 100.0;
				double_15 = aBXHP2vjQ1v(num9);
			}
			bool bool_ = j == 0;
			bool bool_2 = j == SelectedGroup.Spans.Count - 1;
			XpsHZuYb1yv(num8, double_14, num9, double_15, double_16, Math.Abs(uWmZxxvESGK), "linear", slopedBeamSpan2.ActualLength, bool_, bool_2, list);
			num7 += slopedBeamSpan2.ActualLength;
		}
		int count2 = SelectedGroup.Supports.Count;
		int num10 = 0;
		foreach (SlopedBeamSupport support in SelectedGroup.Supports)
		{
			double num11 = double_10 + support.CenterParam * Math.Cos(uWmZxxvESGK) * double_12;
			double num12 = ((support.Width <= 0.0) ? 300.0 : support.Width) * double_12;
			double num13 = 100.0;
			double num14 = num11 - num12 / 2.0;
			double num15 = num11 + num12 / 2.0;
			double num16 = aBXHP2vjQ1v(num14);
			double num17 = dXcHPIwGuKr(num14);
			double num18 = aBXHP2vjQ1v(num15);
			double num19 = dXcHPIwGuKr(num15);
			double num20 = Math.Min(num16, num18) - 20.0;
			double num21 = Math.Max(num17, num19) + num13;
			bool flag = num10 == 0;
			bool flag2 = num10 == count2 - 1;
			if (flag)
			{
				CanvasLines.Add(new CanvasLineItem
				{
					X1 = num14,
					Y1 = num20,
					X2 = num14,
					Y2 = num21,
					Stroke = Brushes.DarkGray,
					Thickness = 1.0
				});
			}
			else
			{
				CanvasLines.Add(new CanvasLineItem
				{
					X1 = num14,
					Y1 = num20,
					X2 = num14,
					Y2 = num16,
					Stroke = Brushes.DarkGray,
					Thickness = 1.0
				});
				CanvasLines.Add(new CanvasLineItem
				{
					X1 = num14,
					Y1 = num17,
					X2 = num14,
					Y2 = num21,
					Stroke = Brushes.DarkGray,
					Thickness = 1.0
				});
			}
			if (!flag2)
			{
				CanvasLines.Add(new CanvasLineItem
				{
					X1 = num15,
					Y1 = num20,
					X2 = num15,
					Y2 = num18,
					Stroke = Brushes.DarkGray,
					Thickness = 1.0
				});
				CanvasLines.Add(new CanvasLineItem
				{
					X1 = num15,
					Y1 = num19,
					X2 = num15,
					Y2 = num21,
					Stroke = Brushes.DarkGray,
					Thickness = 1.0
				});
			}
			else
			{
				CanvasLines.Add(new CanvasLineItem
				{
					X1 = num15,
					Y1 = num20,
					X2 = num15,
					Y2 = num21,
					Stroke = Brushes.DarkGray,
					Thickness = 1.0
				});
			}
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num14,
				Y1 = num20,
				X2 = num15,
				Y2 = num20,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num14,
				Y1 = num21,
				X2 = num15,
				Y2 = num21,
				Stroke = Brushes.DarkGray,
				Thickness = 1.0
			});
			CanvasLines.Add(new CanvasLineItem
			{
				X1 = num11,
				Y1 = num20 - 20.0,
				X2 = num11,
				Y2 = num21 + 30.0,
				Stroke = Brushes.Gray,
				Thickness = 1.0,
				DashArray = new DoubleCollection { 4.0, 4.0 }
			});
			CanvasTexts.Add(new CanvasTextItem
			{
				Text = support.Name,
				X = num11 - 10.0,
				Y = num21 + 35.0,
				Color = Brushes.Gray,
				FontSize = 11.0,
				FontWeight = FontWeights.Bold
			});
			num10++;
		}
		double num22 = double_10;
		double num23 = double_11;
		foreach (SlopedBeamSpan span in SelectedGroup.Spans)
		{
			double num24 = span.ActualLength * double_12;
			double slopeAngle = span.SlopeAngle;
			num22 += num24 * Math.Cos(slopeAngle);
			num23 -= num24 * Math.Sin(slopeAngle);
		}
		double num25 = double_13 * 0.12;
		double num26 = 0.0 - Math.Sin(uWmZxxvESGK);
		double num27 = Math.Cos(uWmZxxvESGK);
		if (num27 < 0.0)
		{
			num26 = 0.0 - num26;
			num27 = 0.0 - num27;
		}
		List<RebarSetModel> list2 = SelectedGroup.RebarSets?.Where((RebarSetModel r) => r.Type == BeamRebarType.TopMain || r.Type == BeamRebarType.TopAdd || r.Type == BeamRebarType.BottomMain || r.Type == BeamRebarType.BottomAdd).ToList();
		if (list2 != null && list2.Count > 0)
		{
			List<double> list3 = new List<double>();
			list3.Add(double_10);
			double num28 = double_10;
			double num29 = double_11;
			foreach (SlopedBeamSpan span2 in SelectedGroup.Spans)
			{
				double num30 = span2.ActualLength * double_12;
				double slopeAngle2 = span2.SlopeAngle;
				num28 += num30 * Math.Cos(slopeAngle2);
				num29 -= num30 * Math.Sin(slopeAngle2);
				list3.Add(num28);
			}
			int num31 = 0;
			foreach (RebarSetModel item19 in list2)
			{
				bool flag3 = item19.Type == BeamRebarType.TopMain || item19.Type == BeamRebarType.TopAdd;
				double num32 = double_13 * 0.15;
				if (!flag3)
				{
					_ = item19.LayerIndex;
				}
				else
				{
					_ = item19.LayerIndex;
				}
				bool flag4;
				SolidColorBrush stroke = ((!(flag4 = item19 == CurrentRebarSet)) ? Brushes.BlueViolet : Brushes.Red);
				double thickness = 2.0;
				int num33 = Math.Max(0, item19.StartSupportIndex + num31);
				int num34 = ((item19.Type != BeamRebarType.TopAdd) ? Math.Min(list3.Count - 1, item19.EndSupportIndex + num31) : num33);
				double num35 = 0.0;
				double num36 = 0.0;
				bool flag5 = false;
				double num37 = Math.Cos(uWmZxxvESGK);
				double num38 = Math.Abs(num37);
				if (!(num38 >= 0.05))
				{
					num38 = 1.0;
				}
				double num39 = ((num37 < 0.0) ? (-1.0) : 1.0);
				if (num33 != num34)
				{
					if (num33 < list3.Count && num34 < list3.Count && num34 > num33)
					{
						num35 = list3[num33];
						num36 = list3[num34];
						double num40 = item19.AnchorLeft - item19.AnchorXLeft;
						double num41 = item19.AnchorRight - item19.AnchorXRight;
						double num42 = num40 * double_12 * num38;
						double num43 = num41 * double_12 * num38;
						num35 -= num42 * num39;
						num36 += num43 * num39;
						flag5 = true;
					}
				}
				else if (num33 < list3.Count)
				{
					int index = Math.Min(num33, list3.Count - 1);
					double num44 = list3[index];
					double num45 = Math.Max(0.0, item19.AnchorLeft - item19.AnchorXLeft) * double_12 * num38;
					double num46 = Math.Max(0.0, item19.AnchorRight - item19.AnchorXRight) * double_12 * num38;
					num35 = num44 - num45 * num39;
					num36 = num44 + num46 * num39;
					flag5 = true;
				}
				if (!flag5)
				{
					continue;
				}
				double num47 = num22 - double_10;
				double num48 = num23 - double_11;
				double num49 = Math.Sqrt(num47 * num47 + num48 * num48);
				double num50 = (0.0 - num48) / num49;
				double num51 = num47 / num49;
				double num52 = ((num49 <= 0.001) ? 0.0 : (num48 / num47));
				List<double> list4 = new List<double>();
				list4.Add(num35);
				foreach (double item20 in list3)
				{
					if (item20 > num35 + 1.0 && item20 < num36 - 1.0)
					{
						list4.Add(item20);
					}
				}
				list4.Add(num36);
				List<Tuple<double, double>> list5 = new List<Tuple<double, double>>();
				for (int num53 = 0; num53 < list4.Count - 1; num53++)
				{
					double num54 = list4[num53];
					double num55 = list4[num53 + 1];
					double double_17 = (num54 + num55) / 2.0;
					double num56 = JK0HPf3EjYq(double_17);
					double num57 = (flag3 ? (num25 + (double)(item19.LayerIndex - 1) * num32) : (num56 - num25 - (double)(item19.LayerIndex - 1) * num32));
					double num58 = double_11 + (num54 - double_10) * num52;
					double num59 = double_11 + (num55 - double_10) * num52;
					double num60 = num54 + num57 * num50;
					double num61 = num58 + num57 * num51;
					double num62 = num55 + num57 * num50;
					double num63 = num59 + num57 * num51;
					double num64 = num + num25;
					double num65 = num2 - num25;
					if (!(num60 >= num64))
					{
						double num66 = num64 - num60;
						num60 = num64;
						num61 += num66 * num52;
					}
					if (!(num62 <= num65))
					{
						double num67 = num65 - num62;
						num62 = num65;
						num63 += num67 * num52;
					}
					if (!(num60 <= num65))
					{
						num60 = num65;
						num61 = num63;
					}
					if (!(num62 >= num64))
					{
						num62 = num64;
						num63 = num61;
					}
					list5.Add(Tuple.Create(num60, num61));
					list5.Add(Tuple.Create(num62, num63));
				}
				HashSet<int> hashSet = new HashSet<int>();
				for (int num68 = 1; num68 < list5.Count - 1; num68 += 2)
				{
					Tuple<double, double> tuple = list5[num68];
					Tuple<double, double> tuple2 = list5[num68 + 1];
					double num69 = tuple2.Item2 - tuple.Item2;
					if (Math.Abs(num69) / double_12 <= 51.0)
					{
						if (!(Math.Abs(num69) <= 2.0))
						{
							double num70 = Math.Abs(num69) * 6.0;
							double num71 = 200.0 * double_12;
							if (!(num69 > 0.0))
							{
								double num72 = tuple2.Item1 - num71;
								double item = tuple2.Item2 - num71 * num52;
								list5[num68 + 1] = Tuple.Create(num72, item);
								double item2 = num72 - num70;
								double item3 = tuple.Item2 - (num70 + num71) * num52;
								list5[num68] = Tuple.Create(item2, item3);
							}
							else
							{
								double num73 = tuple.Item1 + num71;
								double item4 = tuple.Item2 + num71 * num52;
								list5[num68] = Tuple.Create(num73, item4);
								double item5 = num73 + num70;
								double item6 = tuple2.Item2 + (num70 + num71) * num52;
								list5[num68 + 1] = Tuple.Create(item5, item6);
							}
						}
					}
					else
					{
						hashSet.Add(num68);
						double num74 = (flag3 ? 1.0 : (-1.0)) * (300.0 * double_12);
						CanvasLines.Add(new CanvasLineItem
						{
							X1 = tuple.Item1,
							Y1 = tuple.Item2,
							X2 = tuple.Item1,
							Y2 = tuple.Item2 + num74,
							Stroke = stroke,
							Thickness = thickness
						});
						CanvasLines.Add(new CanvasLineItem
						{
							X1 = tuple2.Item1,
							Y1 = tuple2.Item2,
							X2 = tuple2.Item1,
							Y2 = tuple2.Item2 + num74,
							Stroke = stroke,
							Thickness = thickness
						});
					}
				}
				for (int num75 = 0; num75 < list5.Count - 1; num75++)
				{
					if (!hashSet.Contains(num75))
					{
						CanvasLines.Add(new CanvasLineItem
						{
							X1 = list5[num75].Item1,
							Y1 = list5[num75].Item2,
							X2 = list5[num75 + 1].Item1,
							Y2 = list5[num75 + 1].Item2,
							Stroke = stroke,
							Thickness = thickness
						});
					}
				}
				if (flag4 && (item19.Type == BeamRebarType.TopAdd || item19.Type == BeamRebarType.BottomAdd))
				{
					rtmHZOfj5RS(list5.First().Item1, list5.First().Item2, list5.Last().Item1, list5.Last().Item2, flag3, double_12);
				}
				double num76 = 0.0;
				double num77 = ((!flag3) ? (-1.0) : 1.0);
				double item7 = list5.First().Item1;
				double item8 = list5.First().Item2;
				if (!(item19.AnchorXLeft <= 0.0))
				{
					double num78 = item19.AnchorXLeft * double_12;
					double num79 = item7 + num76 * num78;
					double num80 = item8 + num77 * num78;
					CanvasLines.Add(new CanvasLineItem
					{
						X1 = item7,
						Y1 = item8,
						X2 = num79,
						Y2 = num80,
						Stroke = stroke,
						Thickness = thickness
					});
					if (flag4 && (item19.Type == BeamRebarType.TopAdd || item19.Type == BeamRebarType.BottomAdd))
					{
						rtmHZOfj5RS(item7, item8, num79, num80, !flag3, double_12, $"H={item19.AnchorXLeft}");
					}
				}
				double item9 = list5.Last().Item1;
				double item10 = list5.Last().Item2;
				if (item19.AnchorXRight > 0.0)
				{
					double num81 = item19.AnchorXRight * double_12;
					double num82 = item9 + num76 * num81;
					double num83 = item10 + num77 * num81;
					CanvasLines.Add(new CanvasLineItem
					{
						X1 = item9,
						Y1 = item10,
						X2 = num82,
						Y2 = num83,
						Stroke = stroke,
						Thickness = thickness
					});
					if (flag4 && (item19.Type == BeamRebarType.TopAdd || item19.Type == BeamRebarType.BottomAdd))
					{
						rtmHZOfj5RS(item9, item10, num82, num83, !flag3, double_12, $"H={item19.AnchorXRight}");
					}
				}
			}
		}
		if (SelectedGroup.RebarSets != null)
		{
			foreach (RebarSetModel item21 in SelectedGroup.RebarSets.Where((RebarSetModel r) => r.Type == BeamRebarType.Stirrup))
			{
				int startSupportIndex = item21.StartSupportIndex;
				int endSupportIndex = item21.EndSupportIndex;
				double num84 = double_10;
				double num85 = double_11;
				int num86 = 0;
				foreach (SlopedBeamSpan span3 in SelectedGroup.Spans)
				{
					double num87 = span3.ActualLength * double_12;
					double slopeAngle3 = span3.SlopeAngle;
					double num88 = num84 + num87 * Math.Cos(slopeAngle3);
					double num89 = num85 - num87 * Math.Sin(slopeAngle3);
					if (num86 >= startSupportIndex && num86 < endSupportIndex)
					{
						double num90 = Math.Sin(slopeAngle3);
						double num91 = Math.Cos(slopeAngle3);
						if (!(num91 >= 0.0))
						{
							num90 = 0.0 - num90;
							num91 = 0.0 - num91;
						}
						StirrupDistributionType stirrupDistributionType = item21.StirrupDist;
						if (SelectedGroup.SpanDistributionOverrides.ContainsKey(num86))
						{
							stirrupDistributionType = SelectedGroup.SpanDistributionOverrides[num86];
						}
						double item11 = ((item21.SpacingSupport <= 0.0) ? 100.0 : item21.SpacingSupport);
						double item12 = ((!(item21.SpacingCenter <= 0.0)) ? item21.SpacingCenter : 200.0);
						List<Tuple<double, double, double>> list6 = new List<Tuple<double, double, double>>();
						double actualLength = span3.ActualLength;
						double num92 = zaHHZZwh57t(num86, SelectedGroup);
						double num93 = zaHHZZwh57t(num86 + 1, SelectedGroup);
						double num94 = num92 / 2.0;
						double num95 = actualLength - num93 / 2.0;
						Math.Max(0.0, num95 - num94);
						if (stirrupDistributionType == StirrupDistributionType.Files3Zone)
						{
							double num96 = ((sbKHP7Y0tDs != null) ? sbKHP7Y0tDs.SupportZoneDivisor : 4.0);
							double num97 = ((sbKHP7Y0tDs == null) ? 50.0 : sbKHP7Y0tDs.SupportRounding);
							double num98 = Math.Round(actualLength / num96 / num97) * num97;
							double num99 = actualLength - 2.0 * num98;
							list6.Add(new Tuple<double, double, double>(0.0, num98, item11));
							list6.Add(new Tuple<double, double, double>(num98, num98 + num99, item12));
							list6.Add(new Tuple<double, double, double>(num98 + num99, actualLength, item11));
						}
						else if (stirrupDistributionType != StirrupDistributionType.TwoZone)
						{
							list6.Add(new Tuple<double, double, double>(0.0, actualLength, item12));
						}
						else
						{
							double num100 = actualLength / 3.0;
							list6.Add(new Tuple<double, double, double>(0.0, num100, item11));
							list6.Add(new Tuple<double, double, double>(num100, 2.0 * num100, item12));
							list6.Add(new Tuple<double, double, double>(2.0 * num100, actualLength, item11));
						}
						foreach (Tuple<double, double, double> item22 in list6)
						{
							double item13 = item22.Item1;
							double item14 = item22.Item2;
							double item15 = item22.Item3;
							int num101 = (int)((item14 - item13) / item15);
							if (num101 < 1)
							{
								num101 = 1;
							}
							for (int num102 = 0; num102 <= num101; num102++)
							{
								double num103 = item13 + (double)num102 * item15;
								if (num103 > item14 || num103 >= actualLength)
								{
									break;
								}
								double num104 = num103 / actualLength;
								double num105 = num84 + (num88 - num84) * num104;
								double num106 = num85 + (num89 - num85) * num104;
								double num107 = ((span3.Height <= 0.0) ? 300.0 : span3.Height) * double_12;
								double num108 = num107 * 0.12;
								double num109 = num105 + num90 * num108;
								double num110 = num106 + num91 * num108;
								double num111 = num107 - 2.0 * num108;
								double x = num109 + num90 * num111;
								double y = num110 + num91 * num111;
								bool flag6 = false;
								foreach (Tuple<double, double> item23 in list)
								{
									if (num105 >= item23.Item1 && !(num105 > item23.Item2))
									{
										flag6 = true;
										break;
									}
								}
								if (!flag6)
								{
									SolidColorBrush stroke2 = ((item21 != CurrentRebarSet) ? Brushes.Green : Brushes.Orange);
									double thickness2 = 1.0;
									CanvasLines.Add(new CanvasLineItem
									{
										X1 = num109,
										Y1 = num110,
										X2 = x,
										Y2 = y,
										Stroke = stroke2,
										Thickness = thickness2
									});
								}
							}
						}
						Math.Sin(slopeAngle3);
						foreach (Tuple<double, double, double> item24 in list6)
						{
							double item16 = item24.Item1;
							double item17 = item24.Item2;
							double item18 = item24.Item3;
							double num112 = item16 / actualLength;
							double num113 = item17 / actualLength;
							double num114 = num84 + (num88 - num84) * num112;
							double num115 = num85 + (num89 - num85) * num112;
							double num116 = num84 + (num88 - num84) * num113;
							double num117 = num85 + (num89 - num85) * num113;
							double num118 = Math.Sin(slopeAngle3);
							double num119 = Math.Cos(slopeAngle3);
							if (!(num119 >= 0.0))
							{
								num118 = 0.0 - num118;
								num119 = 0.0 - num119;
							}
							double num120 = -40.0;
							double num121 = num114 + num118 * num120;
							double num122 = num115 + num119 * num120;
							double num123 = num116 + num118 * num120;
							double num124 = num117 + num119 * num120;
							double x2 = num114 - num118 * 5.0;
							double y2 = num115 - num119 * 5.0;
							double x3 = num121 - num118 * 5.0;
							double y3 = num122 - num119 * 5.0;
							CanvasLines.Add(new CanvasLineItem
							{
								X1 = x2,
								Y1 = y2,
								X2 = x3,
								Y2 = y3,
								Stroke = Brushes.DarkGray,
								Thickness = 0.5
							});
							double x4 = num116 - num118 * 5.0;
							double y4 = num117 - num119 * 5.0;
							double x5 = num123 - num118 * 5.0;
							double y5 = num124 - num119 * 5.0;
							CanvasLines.Add(new CanvasLineItem
							{
								X1 = x4,
								Y1 = y4,
								X2 = x5,
								Y2 = y5,
								Stroke = Brushes.DarkGray,
								Thickness = 0.5
							});
							CanvasLines.Add(new CanvasLineItem
							{
								X1 = num121,
								Y1 = num122,
								X2 = num123,
								Y2 = num124,
								Stroke = Brushes.LightGray,
								Thickness = 0.5
							});
							double num125 = num123 - num121;
							double num126 = num124 - num122;
							double num127 = Math.Sqrt(num125 * num125 + num126 * num126);
							double num128 = ((num127 <= 0.0) ? 1.0 : (num125 / num127));
							double num129 = ((num127 <= 0.0) ? 0.0 : (num126 / num127));
							double num130 = 3.0 * num128 + 3.0 * num129;
							double num131 = 3.0 * num129 - 3.0 * num128;
							CanvasLines.Add(new CanvasLineItem
							{
								X1 = num121 - num130,
								Y1 = num122 - num131,
								X2 = num121 + num130,
								Y2 = num122 + num131,
								Stroke = Brushes.LightGray,
								Thickness = 1.0
							});
							CanvasLines.Add(new CanvasLineItem
							{
								X1 = num123 - num130,
								Y1 = num124 - num131,
								X2 = num123 + num130,
								Y2 = num124 + num131,
								Stroke = Brushes.LightGray,
								Thickness = 1.0
							});
							double num132 = (num121 + num123) / 2.0;
							double num133 = (num122 + num124) / 2.0;
							double x6 = num132 - 10.0 * num128 + 9.0 * num129;
							double y6 = num133 - 10.0 * num129 - 9.0 * num128;
							double num134 = Math.Atan2(num126, num125) * 180.0 / Math.PI;
							if (!(num134 <= 90.0))
							{
								num134 -= 180.0;
							}
							if (!(num134 >= -90.0))
							{
								num134 += 180.0;
							}
							CanvasTexts.Add(new CanvasTextItem
							{
								X = x6,
								Y = y6,
								Text = $"{item17 - item16:F0}\na{item18:F0}",
								Color = Brushes.White,
								FontSize = 8.0,
								Angle = num134,
								TextAlignment = TextAlignment.Center
							});
						}
					}
					num84 = num88;
					num85 = num89;
					num86++;
				}
			}
		}
		double num135 = double_10;
		double num136 = double_11;
		int num137 = 0;
		foreach (SlopedBeamSpan span4 in SelectedGroup.Spans)
		{
			double num138 = span4.ActualLength * double_12;
			double slopeAngle4 = span4.SlopeAngle;
			double num139 = num135 + num138 * Math.Cos(slopeAngle4);
			double num140 = num136 - num138 * Math.Sin(slopeAngle4);
			double num141 = (num135 + num139) / 2.0;
			double num142 = (num136 + num140) / 2.0;
			CanvasTexts.Add(new CanvasTextItem
			{
				Text = $"Span {num137 + 1} ({span4.Width:F0}x{span4.Height:F0})",
				X = num141 - 45.0,
				Y = num142 + double_13 + 15.0,
				Color = Brushes.LightGray,
				FontSize = 9.0,
				Angle = (0.0 - slopeAngle4) * 180.0 / Math.PI,
				TextAlignment = TextAlignment.Center
			});
			num135 = num139;
			num136 = num140;
			num137++;
		}
		List<double> list7 = new List<double>();
		double num143 = double_10;
		list7.Add(double_10);
		foreach (SlopedBeamSpan span5 in SelectedGroup.Spans)
		{
			double num144 = span5.ActualLength * double_12;
			double slopeAngle5 = span5.SlopeAngle;
			num143 += num144 * Math.Cos(slopeAngle5);
			list7.Add(num143);
		}
		double double_18 = double_11 + double_13 + 150.0;
		List<SlopedBeamSupport> supports = SelectedGroup.Supports;
		if (list7.Count <= 1)
		{
			return;
		}
		for (int num145 = 0; num145 < list7.Count - 1 && num145 < supports.Count - 1; num145++)
		{
			double num146 = list7[num145];
			double num147 = list7[num145 + 1];
			if (!(num147 >= num146))
			{
				double num148 = num146;
				num146 = num147;
				num147 = num148;
			}
			double value = Math.Abs(supports[num145 + 1].CenterParam - supports[num145].CenterParam);
			aljHZ79aVxT(num146, num147, double_18, $"{value:F0}");
		}
		double JK0HPf3EjYq(double num151)
		{
			double num149 = Math.Cos(uWmZxxvESGK);
			if (!(Math.Abs(num149) >= 0.01))
			{
				num149 = 1.0;
			}
			double num150 = (num151 - double_10) / (num149 * double_12);
			double num152 = 0.0;
			foreach (SlopedBeamSpan span6 in SelectedGroup.Spans)
			{
				num152 += span6.ActualLength;
				if (!(num150 > num152 + 0.001))
				{
					return ((span6.Height <= 0.0) ? 300.0 : span6.Height) * double_12;
				}
			}
			return (SelectedGroup.Spans.LastOrDefault()?.Height ?? 300.0) * double_12;
		}
		double aBXHP2vjQ1v(double num149)
		{
			return double_11 - (num149 - double_10) * Math.Tan(uWmZxxvESGK);
		}
		double dXcHPIwGuKr(double double_19)
		{
			return aBXHP2vjQ1v(double_19) + JK0HPf3EjYq(double_19);
		}
	}

	private void PAMHZgMb92G(List<SlopedBeamSpan> list_0, List<SlopedBeamSpan> list_1, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, bool bool_7)
	{
		if (SelectedGroup?.RebarSets == null)
		{
			return;
		}
		List<double> list = new List<double>();
		double num = 0.0;
		list.Add(0.0);
		foreach (SlopedBeamSpan item11 in list_0)
		{
			num += item11.ActualLength;
			list.Add(num);
		}
		double AtyZxNSi330 = num;
		foreach (SlopedBeamSpan item12 in list_1)
		{
			num += item12.ActualLength;
			list.Add(num);
		}
		double iO9ZxRatB2F = num;
		double bLDZxPWqn3w = Math.Abs(list_0.FirstOrDefault()?.SlopeAngle ?? 0.0);
		double U6bZxbiQAqK = Math.Abs(list_1.FirstOrDefault()?.SlopeAngle ?? 0.0);
		double num2 = 0.0 - Math.Tan(bLDZxPWqn3w);
		double num3 = Math.Tan(U6bZxbiQAqK);
		double s6jZxTYnMAT = (num2 * double_10 - num3 * double_12 + double_13 - double_11) / (num2 - num3);
		double rb0ZxZxGdju = num2 * (s6jZxTYnMAT - double_10) + double_11;
		double num4 = Math.Sqrt(1.0 + num2 * num2);
		double hLOZxvVQ1xV = (0.0 - num2) / num4;
		double L78ZxGJssCh = 1.0 / num4;
		double num5 = double_12 - s6jZxTYnMAT;
		double num6 = double_13 - rb0ZxZxGdju;
		double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
		double AxVZxB2xl1Y = (0.0 - num6) / num7;
		double O8tZxhu1GT8 = num5 / num7;
		double num8 = s6jZxTYnMAT - double_10;
		double num9 = rb0ZxZxGdju - double_11;
		double num10 = Math.Sqrt(num8 * num8 + num9 * num9);
		hLOZxvVQ1xV = (0.0 - num9) / num10;
		L78ZxGJssCh = num8 / num10;
		List<RebarSetModel> list2 = SelectedGroup.RebarSets.Where((RebarSetModel r) => r.Type == BeamRebarType.TopMain || r.Type == BeamRebarType.TopAdd || r.Type == BeamRebarType.BottomMain || r.Type == BeamRebarType.BottomAdd).ToList();
		int num11 = 0;
		try
		{
			string path = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural"), "debug_canvas_rebar_detailed.txt");
			if (SelectedGroup.Supports.Count > 0 && SelectedGroup.Spans.Count > 0)
			{
				double centerParam = SelectedGroup.Supports[0].CenterParam;
				double actualLength = SelectedGroup.Spans[0].ActualLength;
				File.AppendAllText(path, $"\n[{DateTime.Now:HH:mm:ss}] [DETECTION] Supp0={centerParam:F0} Span0={actualLength:F0} => ");
				if (centerParam <= actualLength * 0.5)
				{
					File.AppendAllText(path, "NO OFFSET\n");
				}
				else
				{
					num11 = 1;
					File.AppendAllText(path, "OFFSET APPLIED (IndexOffset=1)\n");
				}
			}
			File.AppendAllText(path, $"[INFO] SupportStations Count={list.Count}: {string.Join(", ", list)}\n");
			foreach (RebarSetModel item13 in list2)
			{
				try
				{
					File.AppendAllText(path, $"[REBAR] Type={item13.Type} OriginalIndices=[{item13.StartSupportIndex}, {item13.EndSupportIndex}] ");
					int num12 = Math.Max(0, item13.StartSupportIndex + num11);
					bool flag;
					int num13 = ((!(flag = item13.Type == BeamRebarType.TopAdd)) ? Math.Min(list.Count - 1, item13.EndSupportIndex + num11) : num12);
					File.AppendAllText(path, $"-> AdjustedIndices=[{num12}, {num13}] ");
					bool L76ZxQHrRBD;
					double YPbZxwg3eJC;
					if (num12 < list.Count)
					{
						double num14 = item13.AnchorLeft - item13.AnchorXLeft;
						double num15 = item13.AnchorRight - item13.AnchorXRight;
						double num16 = list[num12] - num14;
						double num17 = ((num12 != num13) ? (list[num13] + num15) : (list[num12] + num15));
						File.AppendAllText(path, $"Anchors(L/R)={item13.AnchorLeft:F0}/{item13.AnchorRight:F0} Straight(L/R)={num14:F0}/{num15:F0} -> Stations=[{num16:F0}, {num17:F0}]\n");
						if (list.Count == 2 && num17 > iO9ZxRatB2F)
						{
							num17 = iO9ZxRatB2F;
						}
						if (!(num17 >= num16) && !flag)
						{
							double num18 = num16;
							num16 = num17;
							num17 = num18;
						}
						if (!(num17 > num16))
						{
							continue;
						}
						L76ZxQHrRBD = item13.Type == BeamRebarType.TopMain || item13.Type == BeamRebarType.TopAdd;
						double num19 = double_15 * 0.15;
						double num20 = double_15 * 0.12;
						YPbZxwg3eJC = ((!L76ZxQHrRBD) ? (double_15 - num20 - (double)(item13.LayerIndex - 1) * num19) : (num20 + (double)(item13.LayerIndex - 1) * num19));
						if (num17 > AtyZxNSi330)
						{
							if (num16 < AtyZxNSi330)
							{
								var (x, y) = QbKHPyWxvW8(num16);
								var (num21, num22) = QbKHPyWxvW8(AtyZxNSi330);
								var (x2, y2) = QbKHPyWxvW8(num17);
								CanvasLines.Add(new CanvasLineItem
								{
									X1 = x,
									Y1 = y,
									X2 = num21,
									Y2 = num22,
									Stroke = Brushes.Blue,
									Thickness = 2.0
								});
								CanvasLines.Add(new CanvasLineItem
								{
									X1 = num21,
									Y1 = num22,
									X2 = x2,
									Y2 = y2,
									Stroke = Brushes.Blue,
									Thickness = 2.0
								});
							}
							else
							{
								var (x3, y3) = QbKHPyWxvW8(num16);
								var (x4, y4) = QbKHPyWxvW8(num17);
								CanvasLines.Add(new CanvasLineItem
								{
									X1 = x3,
									Y1 = y3,
									X2 = x4,
									Y2 = y4,
									Stroke = Brushes.Blue,
									Thickness = 2.0
								});
							}
						}
						else
						{
							var (x5, y5) = QbKHPyWxvW8(num16);
							var (x6, y6) = QbKHPyWxvW8(num17);
							CanvasLines.Add(new CanvasLineItem
							{
								X1 = x5,
								Y1 = y5,
								X2 = x6,
								Y2 = y6,
								Stroke = Brushes.Blue,
								Thickness = 2.0
							});
						}
						if (!(item13.AnchorXLeft <= 0.0))
						{
							(double, double) tuple8 = QbKHPyWxvW8(num16);
							double item = tuple8.Item1;
							double item2 = tuple8.Item2;
							(double, double) tuple9 = vKLHPSJsio0(num16);
							double item3 = tuple9.Item1;
							double item4 = tuple9.Item2;
							double num23 = item13.AnchorXLeft * double_14;
							double x7 = item + item3 * num23;
							double y7 = item2 + item4 * num23;
							CanvasLines.Add(new CanvasLineItem
							{
								X1 = item,
								Y1 = item2,
								X2 = x7,
								Y2 = y7,
								Stroke = Brushes.Blue,
								Thickness = 2.0
							});
						}
						if (!(item13.AnchorXRight <= 0.0))
						{
							(double, double) tuple10 = QbKHPyWxvW8(num17);
							double item5 = tuple10.Item1;
							double item6 = tuple10.Item2;
							(double, double) tuple11 = vKLHPSJsio0(num17);
							double item7 = tuple11.Item1;
							double item8 = tuple11.Item2;
							double num24 = item13.AnchorXRight * double_14;
							double x8 = item5 + item7 * num24;
							double y8 = item6 + item8 * num24;
							CanvasLines.Add(new CanvasLineItem
							{
								X1 = item5,
								Y1 = item6,
								X2 = x8,
								Y2 = y8,
								Stroke = Brushes.Blue,
								Thickness = 2.0
							});
						}
						continue;
					}
					File.AppendAllText(path, "SKIPPED (Out of Range)\n");
					(double, double) QbKHPyWxvW8(double num25)
					{
						if (num25 > AtyZxNSi330)
						{
							double num26 = num25 - AtyZxNSi330;
							double val = iO9ZxRatB2F - AtyZxNSi330;
							double num27 = num26 / Math.Max(val, 1.0);
							double item9 = s6jZxTYnMAT + (double_12 - s6jZxTYnMAT) * num27;
							double num28 = rb0ZxZxGdju + (double_13 - rb0ZxZxGdju) * num27;
							double num29 = YPbZxwg3eJC / Math.Cos(U6bZxbiQAqK);
							return (item9, num28 + num29);
						}
						double num30 = num25 / Math.Max(AtyZxNSi330, 1.0);
						double item10 = double_10 + (s6jZxTYnMAT - double_10) * num30;
						double num31 = double_11 + (rb0ZxZxGdju - double_11) * num30;
						double num32 = YPbZxwg3eJC / Math.Cos(bLDZxPWqn3w);
						return (item10, num31 + num32);
					}
					(double, double) vKLHPSJsio0(double num26)
					{
						double num25 = ((num26 > AtyZxNSi330) ? AxVZxB2xl1Y : hLOZxvVQ1xV);
						double num27 = ((num26 > AtyZxNSi330) ? O8tZxhu1GT8 : L78ZxGJssCh);
						if (!L76ZxQHrRBD)
						{
							return (num25, num27);
						}
						return (0.0 - num25, 0.0 - num27);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private void J3tHZawRvwC()
	{
		CurrentSectionLines.Clear();
		CurrentSectionTexts.Clear();
	}

	public void kP7HZK34CTJ(int int_2)
	{
		if (WyqHP17LsSk?.Groups != null && int_2 >= 0 && int_2 < WyqHP17LsSk.Groups.Count)
		{
			KnJHPg2BOvR = int_2;
			SelectedGroup = WyqHP17LsSk.Groups[int_2];
			RefreshRebarList();
			qARHZrVeKrO();
		}
	}

	public void Tx4HZEbDufV(int int_2, int int_3)
	{
		kP7HZK34CTJ(int_2);
	}

	public void Uw0HZ4Twd9M()
	{
		OmGHZo8nvA5("1");
	}

	private void OmGHZo8nvA5(string string_8)
	{
		if (!int.TryParse(string_8, out var result))
		{
			result = 1;
		}
		BeamRebarType beamRebarType = BeamRebarType.TopMain;
		if (Enum.TryParse<BeamRebarType>(CurrentMode, out var result2))
		{
			beamRebarType = result2;
		}
		RebarSetModel rebarSetModel = new RebarSetModel
		{
			Type = beamRebarType,
			Diameter = ((beamRebarType != BeamRebarType.Stirrup) ? "16" : "8"),
			Quantity = ((beamRebarType != BeamRebarType.Stirrup) ? 2 : 0),
			LayerIndex = result,
			StirrupDist = StirrupDistributionType.Files3Zone,
			SpacingSupport = 100.0,
			SpacingCenter = 200.0,
			StartSupportIndex = 0,
			EndSupportIndex = ((beamRebarType != BeamRebarType.TopAdd) ? 1 : 0)
		};
		if (beamRebarType == BeamRebarType.TopAdd || beamRebarType == BeamRebarType.BottomAdd)
		{
			X7EHZkXZ3TW(rebarSetModel);
		}
		if (beamRebarType == BeamRebarType.Stirrup)
		{
			rebarSetModel.SpacingSupport = 100.0;
			rebarSetModel.SpacingCenter = 200.0;
		}
		RecalculateAnchorage(rebarSetModel, SelectedGroup);
		if (SelectedGroup != null)
		{
			SelectedGroup.RebarSets.Add(rebarSetModel);
		}
		RebarList.Add(rebarSetModel);
		CurrentRebarSet = rebarSetModel;
		UpdateCanvas();
	}

	private void X7EHZkXZ3TW(RebarSetModel rebarSetModel_0, SlopedBeamGroup slopedBeamGroup_1 = null)
	{
		SlopedBeamGroup slopedBeamGroup = slopedBeamGroup_1 ?? SelectedGroup;
		if (slopedBeamGroup == null || slopedBeamGroup.Spans == null || slopedBeamGroup.Spans.Count == 0)
		{
			return;
		}
		try
		{
			if (rebarSetModel_0.Type != BeamRebarType.TopAdd)
			{
				if (rebarSetModel_0.Type == BeamRebarType.BottomAdd)
				{
					int startSupportIndex = rebarSetModel_0.StartSupportIndex;
					if (startSupportIndex >= 0 && startSupportIndex < slopedBeamGroup.Spans.Count)
					{
						double a = slopedBeamGroup.Spans[startSupportIndex].ActualLength / 6.0;
						rebarSetModel_0.AnchorLeft = 0.0 - Math.Round(a);
						rebarSetModel_0.AnchorRight = 0.0 - Math.Round(a);
						rebarSetModel_0.EndSupportIndex = startSupportIndex + 1;
					}
				}
				return;
			}
			int startSupportIndex2 = rebarSetModel_0.StartSupportIndex;
			if (startSupportIndex2 >= 0)
			{
				double num = 0.0;
				double num2 = 0.0;
				if (startSupportIndex2 > 0 && startSupportIndex2 <= slopedBeamGroup.Spans.Count)
				{
					num = slopedBeamGroup.Spans[startSupportIndex2 - 1].ActualLength;
				}
				if (startSupportIndex2 < slopedBeamGroup.Spans.Count)
				{
					num2 = slopedBeamGroup.Spans[startSupportIndex2].ActualLength;
				}
				double num3 = ((sbKHP7Y0tDs != null) ? sbKHP7Y0tDs.SupportReinforcementDivisor : 4.0);
				double num4 = ((sbKHP7Y0tDs == null) ? 50.0 : sbKHP7Y0tDs.SupportRounding);
				double num5 = ((num <= 0.0) ? 0.0 : (num / num3));
				double num6 = ((num2 <= 0.0) ? 0.0 : (num2 / num3));
				if (num5 == 0.0 && startSupportIndex2 == 0 && slopedBeamGroup.Supports.Count > 0)
				{
					num5 = Math.Max(((!(slopedBeamGroup.Supports[0].Width <= 0.0)) ? slopedBeamGroup.Supports[0].Width : 300.0) / 2.0 - 20.0, 100.0);
				}
				if (num6 == 0.0 && startSupportIndex2 == slopedBeamGroup.Supports.Count - 1 && slopedBeamGroup.Supports.Count > startSupportIndex2)
				{
					num6 = Math.Max(((slopedBeamGroup.Supports[startSupportIndex2].Width <= 0.0) ? 300.0 : slopedBeamGroup.Supports[startSupportIndex2].Width) / 2.0 - 20.0, 100.0);
				}
				rebarSetModel_0.AnchorLeft = Math.Round(num5 / num4) * num4;
				rebarSetModel_0.AnchorRight = Math.Round(num6 / num4) * num4;
				rebarSetModel_0.EndSupportIndex = rebarSetModel_0.StartSupportIndex + 1;
			}
		}
		catch (Exception)
		{
		}
	}

	public void d4SHZAmVkNa(IList ilist_0)
	{
		if (ilist_0 == null)
		{
			return;
		}
		foreach (RebarSetModel item in ilist_0.Cast<RebarSetModel>().ToList())
		{
			RebarList.Remove(item);
			SelectedGroup?.RebarSets.Remove(item);
		}
		UpdateCanvas();
	}

	public void wQgHZF7FWBH(double double_10, double double_11)
	{
	}

	public void uWBHZYltcA0()
	{
		ShouldCreateRebar = true;
		TlsHPEqAqSk?.Invoke();
	}

	private void n7fHZdcNNHI()
	{
		BeamSettingWindow beamSettingWindow2 = new BeamSettingWindow();
		beamSettingWindow2.DataContext = this;
		beamSettingWindow2.ShowDialog();
	}

	private void tPgHZpbyxGT()
	{
		SlopedBeamBulkRebarViewModel slopedBeamBulkRebarViewModel = new SlopedBeamBulkRebarViewModel(BarDiameters, new ObservableCollection<RebarHookType>(StirrupHookTypes.Cast<RebarHookType>()), StirrupDistributionTypes, new ObservableCollection<SlopedBeamGroup>(WyqHP17LsSk.Groups));
		string text = sbKHP7Y0tDs.QuickLayoutConfigFolderPath;
		if (string.IsNullOrEmpty(text) || !Directory.Exists(text))
		{
			text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BeamQuickLayoutConfigs");
			try
			{
				Directory.CreateDirectory(text);
			}
			catch
			{
			}
			sbKHP7Y0tDs.QuickLayoutConfigFolderPath = text;
			BeamConfigRepository.c3enzbkihmH(sbKHP7Y0tDs);
		}
		slopedBeamBulkRebarViewModel.ConfigFolderPath = text;
		slopedBeamBulkRebarViewModel.OnApply = (SlopedBeamBulkRebarViewModel slopedBeamBulkRebarViewModel_0) =>
		{
			sbKHP7Y0tDs.QuickLayoutConfigFolderPath = slopedBeamBulkRebarViewModel_0.ConfigFolderPath;
			BeamConfigRepository.c3enzbkihmH(sbKHP7Y0tDs);
			nOjHZt25C57(slopedBeamBulkRebarViewModel_0);
		};
		SlopedBeamQuickLayoutWindow slopedBeamQuickLayoutWindow = new SlopedBeamQuickLayoutWindow();
		slopedBeamQuickLayoutWindow.DataContext = slopedBeamBulkRebarViewModel;
		slopedBeamQuickLayoutWindow.ShowDialog();
	}

	private void nOjHZt25C57(SlopedBeamBulkRebarViewModel slopedBeamBulkRebarViewModel_0)
	{
		List<SlopedBeamGroup> list = (from g in slopedBeamBulkRebarViewModel_0.LevelGroups.SelectMany((SlopedBeamLevelGroupItem lg) => lg.Groups)
			where g.IsSelected
			select g.Model).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (SlopedBeamGroup item2 in list)
		{
			item2.RebarSets.Clear();
			RebarHookType rebarHookType = null;
			if (StirrupHookTypes.Count > 0)
			{
				IEnumerable<RebarHookType> source = StirrupHookTypes.Cast<RebarHookType>();
				rebarHookType = source.FirstOrDefault((RebarHookType h) => h.Name.Contains("135")) ?? source.First();
			}
			if (StirrupHookTypes.Count > 0)
			{
				IEnumerable<RebarHookType> source2 = StirrupHookTypes.Cast<RebarHookType>();
				if (source2.FirstOrDefault((RebarHookType h) => h.Name.Contains("90")) == null)
				{
					source2.First();
				}
			}
			if (slopedBeamBulkRebarViewModel_0.ApplyStirrup)
			{
				for (int num = 0; num < item2.Spans.Count; num++)
				{
					RebarSetModel item = new RebarSetModel
					{
						Type = BeamRebarType.Stirrup,
						Diameter = slopedBeamBulkRebarViewModel_0.StirrupDiameter,
						LayerIndex = 1,
						StirrupDist = slopedBeamBulkRebarViewModel_0.StirrupDistribution,
						SpacingSupport = slopedBeamBulkRebarViewModel_0.StirrupSpacingSupport,
						SpacingCenter = slopedBeamBulkRebarViewModel_0.StirrupSpacingCenter,
						StartSupportIndex = num,
						EndSupportIndex = num + 1,
						SelectedHook = (slopedBeamBulkRebarViewModel_0.StirrupHook ?? rebarHookType)
					};
					item2.RebarSets.Add(item);
				}
			}
			if (slopedBeamBulkRebarViewModel_0.ApplyTopMain)
			{
				if (slopedBeamBulkRebarViewModel_0.IsTopMainL1 && slopedBeamBulkRebarViewModel_0.TopMainL1Quantity > 0)
				{
					RebarSetModel rebarSetModel = new RebarSetModel
					{
						Type = BeamRebarType.TopMain,
						Diameter = slopedBeamBulkRebarViewModel_0.TopMainL1Diameter,
						Quantity = slopedBeamBulkRebarViewModel_0.TopMainL1Quantity,
						LayerIndex = 1,
						StartSupportIndex = 0,
						EndSupportIndex = item2.Supports.Count - 1,
						SelectedHook = rebarHookType
					};
					try
					{
						RecalculateAnchorage(rebarSetModel, item2);
					}
					catch
					{
					}
					item2.RebarSets.Add(rebarSetModel);
				}
				if (slopedBeamBulkRebarViewModel_0.IsTopMainL2 && slopedBeamBulkRebarViewModel_0.TopMainL2Quantity > 0)
				{
					RebarSetModel rebarSetModel2 = new RebarSetModel
					{
						Type = BeamRebarType.TopMain,
						Diameter = slopedBeamBulkRebarViewModel_0.TopMainL2Diameter,
						Quantity = slopedBeamBulkRebarViewModel_0.TopMainL2Quantity,
						LayerIndex = 2,
						StartSupportIndex = 0,
						EndSupportIndex = item2.Supports.Count - 1,
						SelectedHook = rebarHookType
					};
					try
					{
						RecalculateAnchorage(rebarSetModel2, item2);
					}
					catch
					{
					}
					item2.RebarSets.Add(rebarSetModel2);
				}
				if (slopedBeamBulkRebarViewModel_0.IsTopMainL3 && slopedBeamBulkRebarViewModel_0.TopMainL3Quantity > 0)
				{
					RebarSetModel rebarSetModel3 = new RebarSetModel
					{
						Type = BeamRebarType.TopMain,
						Diameter = slopedBeamBulkRebarViewModel_0.TopMainL3Diameter,
						Quantity = slopedBeamBulkRebarViewModel_0.TopMainL3Quantity,
						LayerIndex = 3,
						StartSupportIndex = 0,
						EndSupportIndex = item2.Supports.Count - 1,
						SelectedHook = rebarHookType
					};
					try
					{
						RecalculateAnchorage(rebarSetModel3, item2);
					}
					catch
					{
					}
					item2.RebarSets.Add(rebarSetModel3);
				}
			}
			if (slopedBeamBulkRebarViewModel_0.ApplyBottomMain)
			{
				if (slopedBeamBulkRebarViewModel_0.IsBottomMainL1 && slopedBeamBulkRebarViewModel_0.BottomMainL1Quantity > 0)
				{
					RebarSetModel rebarSetModel4 = new RebarSetModel
					{
						Type = BeamRebarType.BottomMain,
						Diameter = slopedBeamBulkRebarViewModel_0.BottomMainL1Diameter,
						Quantity = slopedBeamBulkRebarViewModel_0.BottomMainL1Quantity,
						LayerIndex = 1,
						StartSupportIndex = 0,
						EndSupportIndex = item2.Supports.Count - 1,
						SelectedHook = rebarHookType
					};
					try
					{
						RecalculateAnchorage(rebarSetModel4, item2);
					}
					catch
					{
					}
					item2.RebarSets.Add(rebarSetModel4);
				}
				if (slopedBeamBulkRebarViewModel_0.IsBottomMainL2 && slopedBeamBulkRebarViewModel_0.BottomMainL2Quantity > 0)
				{
					RebarSetModel rebarSetModel5 = new RebarSetModel
					{
						Type = BeamRebarType.BottomMain,
						Diameter = slopedBeamBulkRebarViewModel_0.BottomMainL2Diameter,
						Quantity = slopedBeamBulkRebarViewModel_0.BottomMainL2Quantity,
						LayerIndex = 2,
						StartSupportIndex = 0,
						EndSupportIndex = item2.Supports.Count - 1,
						SelectedHook = rebarHookType
					};
					try
					{
						RecalculateAnchorage(rebarSetModel5, item2);
					}
					catch
					{
					}
					item2.RebarSets.Add(rebarSetModel5);
				}
				if (slopedBeamBulkRebarViewModel_0.IsBottomMainL3 && slopedBeamBulkRebarViewModel_0.BottomMainL3Quantity > 0)
				{
					RebarSetModel rebarSetModel6 = new RebarSetModel
					{
						Type = BeamRebarType.BottomMain,
						Diameter = slopedBeamBulkRebarViewModel_0.BottomMainL3Diameter,
						Quantity = slopedBeamBulkRebarViewModel_0.BottomMainL3Quantity,
						LayerIndex = 3,
						StartSupportIndex = 0,
						EndSupportIndex = item2.Supports.Count - 1,
						SelectedHook = rebarHookType
					};
					try
					{
						RecalculateAnchorage(rebarSetModel6, item2);
					}
					catch
					{
					}
					item2.RebarSets.Add(rebarSetModel6);
				}
			}
			if (slopedBeamBulkRebarViewModel_0.ApplyTopAdd)
			{
				for (int num2 = 0; num2 < item2.Supports.Count; num2++)
				{
					if (slopedBeamBulkRebarViewModel_0.IsTopAddL1 && slopedBeamBulkRebarViewModel_0.TopAddL1Quantity > 0)
					{
						RebarSetModel rebarSetModel7 = new RebarSetModel
						{
							Type = BeamRebarType.TopAdd,
							Diameter = slopedBeamBulkRebarViewModel_0.TopAddL1Diameter,
							Quantity = slopedBeamBulkRebarViewModel_0.TopAddL1Quantity,
							LayerIndex = 1,
							StartSupportIndex = num2,
							EndSupportIndex = num2 + 1,
							SelectedHook = rebarHookType
						};
						X7EHZkXZ3TW(rebarSetModel7, item2);
						try
						{
							RecalculateAnchorage(rebarSetModel7, item2);
						}
						catch
						{
						}
						item2.RebarSets.Add(rebarSetModel7);
					}
					if (slopedBeamBulkRebarViewModel_0.IsTopAddL2 && slopedBeamBulkRebarViewModel_0.TopAddL2Quantity > 0)
					{
						RebarSetModel rebarSetModel8 = new RebarSetModel
						{
							Type = BeamRebarType.TopAdd,
							Diameter = slopedBeamBulkRebarViewModel_0.TopAddL2Diameter,
							Quantity = slopedBeamBulkRebarViewModel_0.TopAddL2Quantity,
							LayerIndex = 2,
							StartSupportIndex = num2,
							EndSupportIndex = num2 + 1,
							SelectedHook = rebarHookType
						};
						X7EHZkXZ3TW(rebarSetModel8, item2);
						try
						{
							RecalculateAnchorage(rebarSetModel8, item2);
						}
						catch
						{
						}
						item2.RebarSets.Add(rebarSetModel8);
					}
				}
			}
			if (!slopedBeamBulkRebarViewModel_0.ApplyBottomAdd)
			{
				continue;
			}
			for (int num3 = 0; num3 < item2.Spans.Count; num3++)
			{
				if (slopedBeamBulkRebarViewModel_0.IsLimitAddRebar && item2.Spans[num3].Length <= slopedBeamBulkRebarViewModel_0.AddRebarLimit)
				{
					continue;
				}
				if (slopedBeamBulkRebarViewModel_0.IsBottomAddL1 && slopedBeamBulkRebarViewModel_0.BottomAddL1Quantity > 0)
				{
					RebarSetModel rebarSetModel9 = new RebarSetModel
					{
						Type = BeamRebarType.BottomAdd,
						Diameter = slopedBeamBulkRebarViewModel_0.BottomAddL1Diameter,
						Quantity = slopedBeamBulkRebarViewModel_0.BottomAddL1Quantity,
						LayerIndex = 1,
						StartSupportIndex = num3,
						EndSupportIndex = num3 + 1,
						SelectedHook = rebarHookType
					};
					X7EHZkXZ3TW(rebarSetModel9, item2);
					try
					{
						RecalculateAnchorage(rebarSetModel9, item2);
					}
					catch
					{
					}
					item2.RebarSets.Add(rebarSetModel9);
				}
				if (slopedBeamBulkRebarViewModel_0.IsBottomAddL2 && slopedBeamBulkRebarViewModel_0.BottomAddL2Quantity > 0)
				{
					RebarSetModel rebarSetModel10 = new RebarSetModel
					{
						Type = BeamRebarType.BottomAdd,
						Diameter = slopedBeamBulkRebarViewModel_0.BottomAddL2Diameter,
						Quantity = slopedBeamBulkRebarViewModel_0.BottomAddL2Quantity,
						LayerIndex = 2,
						StartSupportIndex = num3,
						EndSupportIndex = num3 + 1,
						SelectedHook = rebarHookType
					};
					X7EHZkXZ3TW(rebarSetModel10, item2);
					try
					{
						RecalculateAnchorage(rebarSetModel10, item2);
					}
					catch
					{
					}
					item2.RebarSets.Add(rebarSetModel10);
				}
			}
		}
		if (SelectedGroup != null)
		{
			SlopedBeamGroup selectedGroup = SelectedGroup;
			SelectedGroup = null;
			SelectedGroup = selectedGroup;
			x66HZ3kDxAs();
			UpdateCanvas();
			RefreshRebarList();
		}
		MessageBox.Show($"Đã áp dụng bố trí thép nhanh cho {list.Count} dầm.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void pXGHZz7jHXE()
	{
		if (CurrentRebarSet != null)
		{
			RebarList.Remove(CurrentRebarSet);
			SelectedGroup?.RebarSets.Remove(CurrentRebarSet);
			CurrentRebarSet = RebarList.FirstOrDefault();
			UpdateCanvas();
		}
	}

	private void laFHPVw1R1T()
	{
		RebarList.Clear();
		if (SelectedGroup != null)
		{
			foreach (RebarSetModel item in SelectedGroup.RebarSets.Where((RebarSetModel rebarSetModel_0) => rebarSetModel_0.Type.ToString() == CurrentMode).ToList())
			{
				SelectedGroup.RebarSets.Remove(item);
			}
		}
		CurrentRebarSet = null;
		UpdateCanvas();
	}

	private void qODHPnD1Hh9()
	{
		if (WyqHP17LsSk?.Groups != null && WyqHP17LsSk.Groups.Count != 0)
		{
			KnJHPg2BOvR = (KnJHPg2BOvR - 1 + WyqHP17LsSk.Groups.Count) % WyqHP17LsSk.Groups.Count;
			SelectedGroup = WyqHP17LsSk.Groups[KnJHPg2BOvR];
			RefreshRebarList();
			qARHZrVeKrO();
		}
	}

	private void MHjHPsacqy8()
	{
		if (WyqHP17LsSk?.Groups != null && WyqHP17LsSk.Groups.Count != 0)
		{
			KnJHPg2BOvR = (KnJHPg2BOvR + 1) % WyqHP17LsSk.Groups.Count;
			SelectedGroup = WyqHP17LsSk.Groups[KnJHPg2BOvR];
			RefreshRebarList();
			qARHZrVeKrO();
		}
	}

	private void vG6HPHSh2dC()
	{
		MessageBox.Show("Áp dụng cấu hình - sẽ implement ở Giai đoạn 2", "Thông báo");
	}

	private void t3eHPUj1FeM()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			CheckFileExists = false,
			FileName = "Config Folder",
			Filter = "Folder|*.folder"
		};
		if (openFileDialog.ShowDialog() == true)
		{
			ConfigFolderPath = Path.GetDirectoryName(openFileDialog.FileName);
		}
	}

	private void TN9HPLQbwtd()
	{
		MessageBox.Show("Lưu cấu hình - sẽ implement ở Giai đoạn 2", "Thông báo");
	}

	private void Hi4HPCf1YEC()
	{
		MessageBox.Show("Lưu tất cả cấu hình - sẽ implement ở Giai đoạn 2", "Thông báo");
	}

	private void xiDHPiVo0dc()
	{
		laFHPVw1R1T();
	}

	private void VmJHPelHcpf()
	{
		if (WyqHP17LsSk?.Groups == null)
		{
			return;
		}
		foreach (SlopedBeamGroup group in WyqHP17LsSk.Groups)
		{
			group.RebarSets.Clear();
		}
		RebarList.Clear();
		CurrentRebarSet = null;
		UpdateCanvas();
	}

	private void jVZHPlSgJaX()
	{
		MessageBox.Show("Danh sách loại thép - sẽ implement ở Giai đoạn 2", "Thông báo");
	}

	private void DBCHPMhqPx3()
	{
		if (SelectedSupportIndex >= 0 && SelectedGroup?.Supports != null && SelectedSupportIndex < SelectedGroup.Supports.Count)
		{
			SelectedGroup.Supports.RemoveAt(SelectedSupportIndex);
			qARHZrVeKrO();
			UpdateCanvas();
		}
	}

	private void poGHP9hXTJC(object object_3)
	{
	}

	[CompilerGenerated]
	private void YgRHPxd872h(object? sender, NotifyCollectionChangedEventArgs e)
	{
		UpdateCanvas();
	}

	[CompilerGenerated]
	private void GtMHPjOvQJP(object object_3)
	{
		zWNHZ08sNuV(object_3 as string);
	}

	[CompilerGenerated]
	private void dsWHPNLp34M(object object_3)
	{
		n7fHZdcNNHI();
	}

	[CompilerGenerated]
	private void QPlHPcDP7MQ(object object_3)
	{
		tPgHZpbyxGT();
	}

	[CompilerGenerated]
	private void b13HPTprpR0(object object_3)
	{
		OmGHZo8nvA5(object_3 as string);
	}

	[CompilerGenerated]
	private void PFEHP3cejU0(object object_3)
	{
		pXGHZz7jHXE();
	}

	[CompilerGenerated]
	private void A5EHPZqGioB(object object_3)
	{
		laFHPVw1R1T();
	}

	[CompilerGenerated]
	private void WMPHPPxHnh2(object object_3)
	{
		qODHPnD1Hh9();
	}

	[CompilerGenerated]
	private void T84HPRcNNZi(object object_3)
	{
		MHjHPsacqy8();
	}

	[CompilerGenerated]
	private void sLCHPJaO2GQ(object object_3)
	{
		vG6HPHSh2dC();
	}

	[CompilerGenerated]
	private void RGJHPDhsUix(object object_3)
	{
		t3eHPUj1FeM();
	}

	[CompilerGenerated]
	private void dZgHPbrSOy3(object object_3)
	{
		TN9HPLQbwtd();
	}

	[CompilerGenerated]
	private void Qh3HPv0rtSZ(object object_3)
	{
		Hi4HPCf1YEC();
	}

	[CompilerGenerated]
	private void R08HPBQ1a7Y(object object_3)
	{
		xiDHPiVo0dc();
	}

	[CompilerGenerated]
	private void CIrHPG9fw61(object object_3)
	{
		VmJHPelHcpf();
	}

	[CompilerGenerated]
	private void F85HPhfoQd7(object object_3)
	{
		jVZHPlSgJaX();
	}

	[CompilerGenerated]
	private void ohKHPwbJjZ7(object object_3)
	{
		DBCHPMhqPx3();
	}

	[CompilerGenerated]
	private void sPgHPQYKXgK(object object_3)
	{
		poGHP9hXTJC(object_3);
	}

	[CompilerGenerated]
	private bool jsNHPru1msw(SlopedBeamGroup slopedBeamGroup_1)
	{
		return slopedBeamGroup_1.Name.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	[CompilerGenerated]
	private bool bQYHPXDcXSl(RebarSetModel rebarSetModel_0)
	{
		return rebarSetModel_0.Type.ToString() == CurrentMode;
	}

	[CompilerGenerated]
	private void h67HPWK5v94(SlopedBeamBulkRebarViewModel slopedBeamBulkRebarViewModel_0)
	{
		sbKHP7Y0tDs.QuickLayoutConfigFolderPath = slopedBeamBulkRebarViewModel_0.ConfigFolderPath;
		BeamConfigRepository.c3enzbkihmH(sbKHP7Y0tDs);
		nOjHZt25C57(slopedBeamBulkRebarViewModel_0);
	}

	[CompilerGenerated]
	private bool eFPHP8IFwE5(RebarSetModel rebarSetModel_0)
	{
		return rebarSetModel_0.Type.ToString() == CurrentMode;
	}

	internal static bool smMYGKwmFUdjJ9HFvD1F()
	{
		return rf2YZ5wmA0ZkjH5y6elO == null;
	}
}

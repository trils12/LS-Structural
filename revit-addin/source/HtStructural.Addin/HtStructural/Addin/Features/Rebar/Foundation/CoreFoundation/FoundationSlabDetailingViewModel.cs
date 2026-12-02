using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using HtStructural.Addin.ViewModels;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongCoc;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.mbCtMongCoc;
using HtStructural.Addin.Features.Rebar.Foundation.Main;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Beam;
using Microsoft.Win32;
using HtStructural.Addin.Features.Rebar.Foundation.QuickLayout;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class FoundationSlabDetailingViewModel : ObservableObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass496_0
	{
		public double CvV30jyi1lE;

		public double ud830N3AkiE;

		public List<(double, double, double, double)> HQ730cOwTta;

		public double top;

		public double VCe30TpjAVb;

		public double left;

		public double right;

		public double yEN3039njZN;

		private static _003C_003Ec__DisplayClass496_0 uAadP7rAdJ6EjyKK9lq2;

		internal bool glU30i43Umg((double X, double Y1, double Y2) v)
		{
			if (v.Y2 - v.Y1 < CvV30jyi1lE * 0.8)
			{
				return false;
			}
			return v.X <= ud830N3AkiE * 0.12;
		}

		internal bool Jvd30eb4Zro((double X, double Y1, double Y2) v)
		{
			if (v.Y2 - v.Y1 < CvV30jyi1lE * 0.8)
			{
				return false;
			}
			return v.X >= ud830N3AkiE * 0.88;
		}

		internal bool hp630lKxuvM((double Y, double X1, double X2) h)
		{
			if (h.X2 - h.X1 < ud830N3AkiE * 0.8)
			{
				return false;
			}
			return h.Y <= CvV30jyi1lE * 0.12;
		}

		internal bool vQV30MYWo4W((double Y, double X1, double X2) h)
		{
			if (h.X2 - h.X1 < ud830N3AkiE * 0.8)
			{
				return false;
			}
			return h.Y >= CvV30jyi1lE * 0.88;
		}

		internal bool zXg309GorER(double x0, double x1, double y0, double y1)
		{
			double num = x1 - x0;
			double num2 = y1 - y0;
			if (!(num >= 5.0) || !(num2 >= 5.0))
			{
				return false;
			}
			int num3 = 0;
			foreach (var item in HQ730cOwTta)
			{
				double num4 = Math.Min(item.Item1, item.Item3);
				double num5 = Math.Max(item.Item1, item.Item3);
				double num6 = Math.Min(item.Item2, item.Item4);
				double num7 = Math.Max(item.Item2, item.Item4);
				if (!(num4 < x0 - 2.0) && !(num5 > x1 + 2.0) && !(num6 < y0 - 2.0) && !(num7 > y1 + 2.0) && !(Math.Sqrt((num5 - num4) * (num5 - num4) + (num7 - num6) * (num7 - num6)) < 0.5) && !(num5 <= x0 + 2.5) && !(num4 >= x1 - 2.5) && !(num7 <= y0 + 2.5) && !(num6 >= y1 - 2.5) && (num7 - num6 >= 1.5 || !(num5 - num4 >= num * 0.95)) && (num5 - num4 >= 1.5 || !(num7 - num6 >= num2 * 0.95)) && ++num3 >= 3)
				{
					return true;
				}
			}
			return false;
		}

		internal bool bSa30xj3ylJ((double X, double Y1, double Y2) v)
		{
			if (v.Y2 - v.Y1 < (top - VCe30TpjAVb) * 0.45 || !(v.X > left + (right - left) * 0.55))
			{
				return false;
			}
			return v.X < right - 5.0;
		}

		internal bool JFY30mJOVyh((double Y, double X1, double X2) h)
		{
			if (h.Y <= VCe30TpjAVb + 5.0 || !(h.Y < VCe30TpjAVb + (top - VCe30TpjAVb) * 0.4) || !(h.X2 - h.X1 >= (right - left) * 0.15) || !(h.X2 >= yEN3039njZN - 3.0))
			{
				return false;
			}
			return h.X1 < yEN3039njZN - 5.0;
		}

		internal static bool tMYTIPrAp024S5Zf0qWN()
		{
			return uAadP7rAdJ6EjyKK9lq2 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass521_0
	{
		public string NHr30hfCjXK;

		public StackPanel lWY30wIFYcV;

		public List<System.Windows.Controls.ComboBox> combos;

		public FoundationSlabDetailingViewModel Grr30QalATH;

		public bool Bo7306iHywl;

		public BaseWindow SQg30rA7ZTR;

		internal static _003C_003Ec__DisplayClass521_0 zS2UFQrFsMNpw7fEhSLn;

		internal System.Windows.Controls.ComboBox L6Q30R6DKVW(string label, string current, Action<string> setter)
		{
			System.Windows.Controls.Grid grid = new System.Windows.Controls.Grid
			{
				Margin = new Thickness(0.0, 4.0, 0.0, 4.0)
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(220.0)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			TextBlock element = new TextBlock
			{
				Text = label,
				VerticalAlignment = VerticalAlignment.Center,
				Foreground = Brushes.WhiteSmoke,
				FontWeight = FontWeights.SemiBold
			};
			System.Windows.Controls.ComboBox fXl300lrqSL = new System.Windows.Controls.ComboBox
			{
				Height = 26.0,
				ItemsSource = NYUs5peuFhv(NHr30hfCjXK),
				SelectedItem = current
			};
			if (fXl300lrqSL.SelectedItem == null)
			{
				fXl300lrqSL.SelectedIndex = 0;
			}
			fXl300lrqSL.SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				if (fXl300lrqSL.SelectedItem is string obj)
				{
					setter(obj);
				}
			};
			System.Windows.Controls.Grid.SetColumn(element, 0);
			System.Windows.Controls.Grid.SetColumn(fXl300lrqSL, 1);
			grid.Children.Add(element);
			grid.Children.Add(fXl300lrqSL);
			lWY30wIFYcV.Children.Add(grid);
			combos.Add(fXl300lrqSL);
			return fXl300lrqSL;
		}

		internal void oL230JdmyLU(string v)
		{
			Grr30QalATH.RevitPlanBottomConfigName = v;
		}

		internal void CZE30DFw7V8(string v)
		{
			Grr30QalATH.RevitPlanTopConfigName = v;
		}

		internal void H7t30b8NfM0(string v)
		{
			Grr30QalATH.RevitSectionConfigName = v;
		}

		internal void lsE30vhrOLc(object sender, RoutedEventArgs e)
		{
			if (Bo7306iHywl)
			{
				Grr30QalATH.OMFsunHgBn1();
			}
			else
			{
				Grr30QalATH.d17susOh8nh();
			}
		}

		internal void bkM30B5PlaP(object sender, RoutedEventArgs e)
		{
			foreach (System.Windows.Controls.ComboBox item in combos)
			{
				string selectedItem = item.SelectedItem as string;
				item.ItemsSource = NYUs5peuFhv(NHr30hfCjXK);
				item.SelectedItem = selectedItem;
				if (item.SelectedItem == null)
				{
					item.SelectedIndex = 0;
				}
			}
		}

		internal void AY130GjgaVD(object sender, RoutedEventArgs e)
		{
			SQg30rA7ZTR.Close();
		}

		internal static bool jjrxvPrFHKIPmP7r7S5A()
		{
			return zS2UFQrFsMNpw7fEhSLn == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass558_0
	{
		public double min;

		public double max;

		public List<(double, double)> mHT32IGm04c;

		public double L1x32yCouYN;

		internal static _003C_003Ec__DisplayClass558_0 JCUaocrFy1inAlfvHa0L;

		internal double iFq322XgVoj(double v)
		{
			return Math.Max(min, Math.Min(max, v));
		}

		internal bool x0M32fCRDSO(double v)
		{
			if (mHT32IGm04c != null)
			{
				return mHT32IGm04c.All(((double A, double B) b) => !(v >= Math.Min(b.A, b.B) - L1x32yCouYN) || v > Math.Max(b.A, b.B) + L1x32yCouYN);
			}
			return true;
		}

		internal static bool kakfnZrFSPTiAGjL7CKw()
		{
			return JCUaocrFy1inAlfvHa0L == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass607_0
	{
		public Document BT13fJFwaAI;

		public ViewSheet cWy3fDZEutf;

		public XYZ Pyb3fbo1UVh;

		public double AKv3fvAmElA;

		public double hGe3fBRQ4vS;

		private static _003C_003Ec__DisplayClass607_0 SoMkt6rYbm9CTcQH8jj1;

		internal Viewport h2m3fZqADQ6(Autodesk.Revit.DB.View v)
		{
			if (v == null || !Viewport.CanAddViewToSheet(BT13fJFwaAI, cWy3fDZEutf.Id, v.Id))
			{
				return null;
			}
			try
			{
				return Viewport.Create(BT13fJFwaAI, cWy3fDZEutf.Id, v.Id, Pyb3fbo1UVh);
			}
			catch
			{
				return null;
			}
		}

		internal double xZE3fPnCR9w(List<Viewport> r)
		{
			return r.Max((Viewport v) => fQ1sgPvBMld(v).Item2) + AKv3fvAmElA;
		}

		internal double dNS3fR7VULy(List<Viewport> r)
		{
			return r.Sum((Viewport v) => fQ1sgPvBMld(v).Item1) + hGe3fBRQ4vS * (double)(r.Count - 1);
		}

		internal static bool oa3XXZrYvtKFYeP0xsFX()
		{
			return SoMkt6rYbm9CTcQH8jj1 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass636_0
	{
		public double qkW3fILN6Ut;

		public double X2p3fy4tXWe;

		public double R8V3fS5cvJ4;

		public Func<(double, double), string> zcx3fWMtXgP;

		public Func<(double, double), string> eym3f8Obu5a;

		internal static _003C_003Ec__DisplayClass636_0 IYAfRMrYQqU8vYNjuVex;

		internal double YO93frjOhjv(double x)
		{
			return x * qkW3fILN6Ut + X2p3fy4tXWe;
		}

		internal double sDK3fXQrbuJ(double y)
		{
			return y * qkW3fILN6Ut + R8V3fS5cvJ4;
		}

		internal double LQ33f0tgS32(double s)
		{
			return s * qkW3fILN6Ut;
		}

		internal string Q5S3f2RHpB7((double X, double Y) pt)
		{
			return jNKs10d8gPZ(YO93frjOhjv(pt.X)) + " " + jNKs10d8gPZ(sDK3fXQrbuJ(pt.Y));
		}

		internal string C903ffagFHl((double X, double Y) pt)
		{
			return jNKs10d8gPZ(YO93frjOhjv(pt.X)) + " " + jNKs10d8gPZ(sDK3fXQrbuJ(pt.Y));
		}

		internal static bool B3GYoWrY6HL4WS1t6MDP()
		{
			return IYAfRMrYQqU8vYNjuVex == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass641_0
	{
		public double BYd3IscjbbR;

		public double LSg3IHLpsZV;

		public double zCJ3IUTh6Xy;

		public Func<(double, double), string> frl3IL7EDP6;

		internal static _003C_003Ec__DisplayClass641_0 d1YywkrYS4Xv5yIoBpKV;

		internal double SEL3fzmO8iZ(double x)
		{
			return BYd3IscjbbR + x * LSg3IHLpsZV;
		}

		internal double snt3IVhfboP(double y)
		{
			return zCJ3IUTh6Xy + y * LSg3IHLpsZV;
		}

		internal string S1C3InheHQx((double X, double Y) v)
		{
			return FormattableString.Invariant($"{SEL3fzmO8iZ(v.X):F1},{snt3IVhfboP(v.Y):F1}");
		}

		internal static bool e9CngZrYWOJmj0BCbi3p()
		{
			return d1YywkrYS4Xv5yIoBpKV == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass655_0
	{
		public double qFN3ImmyCoK;

		public double eVX3Ij5oKxV;

		public double t4H3INBu7xE;

		public double fav3IcgDyoY;

		internal static _003C_003Ec__DisplayClass655_0 zIxNs7rYgall60Lq1vVU;

		internal double qH73IM66ZII(double x)
		{
			return qFN3ImmyCoK + x * eVX3Ij5oKxV;
		}

		internal double sKy3I9pAmYo(double y)
		{
			return t4H3INBu7xE - y * eVX3Ij5oKxV;
		}

		internal double sdB3IxRQyxX(double baseThk)
		{
			return Math.Max(0.5, Math.Min(2.6, baseThk * Math.Max(0.45, Math.Min(1.2, fav3IcgDyoY * 0.45))));
		}

		internal static bool AC5MOfrYaT7DOq3S1dHE()
		{
			return zIxNs7rYgall60Lq1vVU == null;
		}
	}

	[CompilerGenerated]
	private Action ASHsaMlpxZl;

	private bool baOsa99ZUlU = true;

	private bool AuRsaxp0d08;

	[CompilerGenerated]
	private ICommand N09samrogGM;

	private bool TXWsaj5VK86;

	[CompilerGenerated]
	private ICommand hKNsaNcGKgV;

	[CompilerGenerated]
	private double hNisacOstMy = 0.15;

	[CompilerGenerated]
	private double DYPsaTMlMN7 = 200.0;

	[CompilerGenerated]
	private double o46sa3ITmn7 = 150.0;

	[CompilerGenerated]
	private double WF0saZdsxod = 300.0;

	[CompilerGenerated]
	private double LGisaPWwEey = 200.0;

	[CompilerGenerated]
	private bool F9OsaRfKhD5;

	private bool aCRsaJFbeus;

	private bool eKNsaDnrbBf;

	private string W2AsabbYe9c = "None";

	[CompilerGenerated]
	private ICommand OyssavDdjWb;

	[CompilerGenerated]
	private ICommand Px1saBb7Gyw;

	[CompilerGenerated]
	private ICommand N2rsaGUoY4u;

	[CompilerGenerated]
	private ICommand TKGsahPXiYX;

	private bool CUfsawIZBlG = true;

	private int RLWsaQjf8u3 = 25;

	[CompilerGenerated]
	private readonly List<int> lr8sa6vxgr1 = new List<int> { 20, 25, 30, 40, 50 };

	private bool ULFsarNAmJx = true;

	[CompilerGenerated]
	private readonly ObservableCollection<TitleBlockMetrics> MqNsaXh8Pii = new ObservableCollection<TitleBlockMetrics>();

	private TitleBlockMetrics fsJsa0YuIDN;

	private bool GWlsa2N9SK7 = true;

	private readonly bool YMIsafEM4N1 = true;

	private bool ewksaIe5LFv = true;

	private bool MsMsayX8Hkr;

	[CompilerGenerated]
	private ICommand dfFsaSTfhAA;

	[CompilerGenerated]
	private ICommand R6EsaWweU8M;

	[CompilerGenerated]
	private double SFGsa8S6XCB = 40.0;

	[CompilerGenerated]
	private double lqVsa529g01 = 30.0;

	[CompilerGenerated]
	private double tTWsau98U5r = 1010.0;

	[CompilerGenerated]
	private double gxJsa1yMpg7 = 590.0;

	private bool MXgsa7GrB1J = true;

	private bool LJWsaO9lI0p = true;

	private bool twisaqDiRWt = true;

	private bool OeTsagCuiy8;

	private bool WaMsaaPGopv = true;

	private bool aVesaKc0scv = true;

	private bool JIksaEVPh3q;

	private double x4Asa473OeW = 100.0;

	private double pUssao4Klu6 = 180.0;

	private double yc4sakHHskx = 160.0;

	private double KNlsaAMOqUE = 70.0;

	private double luRsaF4MDf2 = 95.0;

	private double UcHsaYdLDbK = 100.0;

	private string PehsadN6ULO = "HT_net thay";

	private string S3HsapWBYl5 = "HT_net khuat";

	private string xrHsatQyyfg = "HT_thep chu";

	private string xZGsazDpx7W = "HT_thep dai";

	private string XvVsKV4yYiu = "HT_dim";

	private string M3DsKnBt9ym = "HT_grid";

	private string roHsKss25Dc = "HT_text";

	private string nktsKHe7uuR = "HT_net khung";

	private string ddisKUGkpuP = "HT_Hatch";

	private string CwksKLygue6 = "HT_Coc";

	private string LXqsKC1UdHO = "HT_text";

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationSheetOption> bkHsKiB5W2S = new ObservableCollection<FoundationSheetOption>();

	private FoundationSheetOption NbSsKe54Wtd;

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationBarScheduleItem> DsusKlfBATg = new ObservableCollection<FoundationBarScheduleItem>();

	private double olRsKMXE2xa;

	[CompilerGenerated]
	private readonly ObservableCollection<string> nkSsK9qMLvf = new ObservableCollection<string>();

	private string CZHsKxa4LQp;

	[CompilerGenerated]
	private ICommand xInsKmI1JFh;

	[CompilerGenerated]
	private ICommand RcAsKjofeTA;

	[CompilerGenerated]
	private ICommand LkmsKNcytoT;

	[CompilerGenerated]
	private ICommand UsasKcaxoqZ;

	[CompilerGenerated]
	private ICommand I4LsKTsVjBU;

	[CompilerGenerated]
	private ICommand TeRsK3jWGrV;

	[CompilerGenerated]
	private ICommand LIXsKZcgBq7;

	[CompilerGenerated]
	private ICommand qcdsKPdkFwQ;

	[CompilerGenerated]
	private ICommand aMosKRIwrsR;

	[CompilerGenerated]
	private ICommand LfLsKJLkq5P;

	[CompilerGenerated]
	private ICommand O1RsKDRwqjc;

	[CompilerGenerated]
	private ICommand gCFsKbfuwCP;

	[CompilerGenerated]
	private ICommand JU4sKvawtfb;

	[CompilerGenerated]
	private ICommand MGDsKBDw0lS;

	[CompilerGenerated]
	private ICommand GyMsKG1X251;

	[CompilerGenerated]
	private ICommand lYcsKhqr5fY;

	[CompilerGenerated]
	private ICommand i5gsKw9tZIE;

	[CompilerGenerated]
	private ICommand Dr2sKQlsP6L;

	[CompilerGenerated]
	private ICommand JgEsK6akaq1;

	[CompilerGenerated]
	private ICommand G3tsKrxPwPW;

	[CompilerGenerated]
	private ICommand UM6sKXrln1p;

	[CompilerGenerated]
	private ICommand USIsK0RR29S;

	[CompilerGenerated]
	private ICommand K6JsK21dyPu;

	[CompilerGenerated]
	private ICommand yLksKf7X7jq;

	[CompilerGenerated]
	private ICommand qHlsKIZmNSl;

	[CompilerGenerated]
	private ICommand viGsKy9KDXO;

	[CompilerGenerated]
	private ICommand HeesKSKm5GU;

	[CompilerGenerated]
	private ICommand SwjsKW6jXad;

	[CompilerGenerated]
	private readonly ObservableCollection<string> hi4sK8HqouD = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> YTDsK5pF2HV = new ObservableCollection<string>();

	private ExternalEvent SD5sKuqYZeQ;

	private FoundationSlabDetailingHandler jflsK1D1qsB;

	private bool LStsK7OoMka;

	private string eOnsKOsyVwT = "Default";

	private string tnhsKq4TRNL = "Default";

	private string knPsKgZN8Xf = "Default";

	private bool ikWsKa88QG4;

	private object mXLsKKrOi2L;

	private readonly List<string> cvlsKEWXfXp = new List<string>();

	private List<string> sAWsK4yVuut = new List<string>();

	private static readonly Typeface LJosKog8pF6;

	private static readonly Typeface cUSsKkE2CHp;

	[CompilerGenerated]
	private readonly ObservableCollection<string> DFqsKA9v4Tf = new ObservableCollection<string> { "<Không gán>" };

	private string OJgsKFQ56n5 = "<Không gán>";

	private BeamRelayCommand UjWsKYj6ETl;

	private BeamRelayCommand BhEsKd0y46b;

	[CompilerGenerated]
	private bool df7sKpJN1Z7;

	private RebarScheduleViewModel eNesKtxgMtN;

	private BeamRelayCommand ER4sKzliwky;

	private Dictionary<string, Dictionary<string, double[]>> kvIsEViIOuB;

	private readonly List<FoundationViewBlockHit> v9bsEn32kxh = new List<FoundationViewBlockHit>();

	private double yu1sEsJpjf7 = 1.0;

	private int g7gsEHtkgcQ = 25;

	private BeamRelayCommand pvOsEUS2msu;

	private Document QsjsELA8JSh;

	private readonly FoundationSlabDetailingHandler auXsECPNfJZ;

	private readonly ExternalEvent Oa6sEiJ3vmY;

	private readonly object J7ysEe0VCUH;

	private bool FHlsElWp10F;

	private bool QovsEMeH0nJ;

	private bool WibsE9gytbl;

	private readonly DispatcherTimer KGqsEx13qwS;

	private object LbGsEmuQs5B;

	[CompilerGenerated]
	private readonly bool u3gsEjUwvA7;

	private string rlCsENSiUK2;

	private string EPOsEcDdkUD;

	[CompilerGenerated]
	private readonly ICommand JHisETQwcJ3;

	[CompilerGenerated]
	private readonly ICommand XAbsE3FT0rp;

	[CompilerGenerated]
	private readonly ICommand eKpsEZdquQg;

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewShapeItem> DITsEPbEJG3 = new ObservableCollection<PreviewShapeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> i7RsER92yJ9 = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> qqPsEJRMsln = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewShapeItem> kdhsEDASf5t = new ObservableCollection<PreviewShapeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> LHTsEbQ5acT = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> TdLsEvvPSOX = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewShapeItem> BYssEBNCBHA = new ObservableCollection<PreviewShapeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> fnBsEGJNol9 = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> iwssEh7v79y = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private List<string> dAUsEwffvZ0 = new List<string>();

	[CompilerGenerated]
	private List<string> F1dsEQyWqI7 = new List<string>();

	[CompilerGenerated]
	private Action s5EsE6RlLVt;

	[CompilerGenerated]
	private Action olEsErxvwWt;

	private bool T9BsEXN2fox;

	private string XkUsE07Ttgx = "MainRebar";

	private string WccsE2pTJMS = "Side";

	private bool GtssEfHTieG = true;

	private FoundationTreeItem zwusEIiL99y;

	private FoundationGroupModel O9IsEySFUpH;

	[CompilerGenerated]
	private FoundationBulkRebarViewModel OCpsESY1pdG;

	private int Mw2sEWEQmnX;

	[CompilerGenerated]
	private ICommand oGBsE8l4CIB;

	[CompilerGenerated]
	private ICommand s5ZsE57WFF0;

	[CompilerGenerated]
	private ICommand qKXsEuQL8Z1;

	[CompilerGenerated]
	private ICommand BVjsE1Jsj92;

	[CompilerGenerated]
	private ICommand dyGsE7qVQHy;

	[CompilerGenerated]
	private ICommand W9vsEODZFC8;

	private bool ex1sEqLfO8E;

	private bool c1wsEgXukhS;

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationTreeItem> Op1sEa6PdTY = new ObservableCollection<FoundationTreeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationTreeItem> VE1sEKvZfyM = new ObservableCollection<FoundationTreeItem>();

	private bool IBjsEEN1I61 = true;

	private bool XjisE4tx4KP = true;

	private bool gtIsEou1KoS;

	private bool O1osEkPUcxx;

	private bool G0QsEAEV6v5;

	private bool ORJsEFMF19p;

	private bool W4hsEY5kUqm;

	private object Xq5sEds10VO;

	[CompilerGenerated]
	private readonly ICommand FqysEpWrwy8;

	[CompilerGenerated]
	private readonly ICommand yeisEtM3DP6;

	[CompilerGenerated]
	private readonly ICommand WmUsEz7iZKY;

	[CompilerGenerated]
	private readonly ICommand wEJs4VcWOK1;

	[CompilerGenerated]
	private readonly ICommand fUcs4nk46Ap;

	[CompilerGenerated]
	private readonly ICommand FNss4sZtDx4;

	[CompilerGenerated]
	private readonly ICommand V4Ls4HdvZkn;

	[CompilerGenerated]
	private readonly ICommand sFTs4Ul2y0g;

	[CompilerGenerated]
	private readonly ICommand zvfs4LV2209;

	[CompilerGenerated]
	private readonly ICommand EN3s4CsFpsU;

	[CompilerGenerated]
	private bool oGps4iaIUAN;

	private bool cIps4eeIe74;

	private int xbys4lyd5Wv;

	private bool cIos4MBGM09;

	private bool zk5s498HUsS;

	private bool UdAs4xyKOFp;

	[CompilerGenerated]
	private readonly List<string> BKCs4mO6pB9 = new List<string> { "All", "X", "Y" };

	private static Dictionary<string, Autodesk.Revit.DB.Color> egPs4jixYvd;

	private static Random KvHs4NF2A5j;

	private static object j0De6lw9qkh1lPRk4JDV;

	public bool AutoUpdateOnInput
	{
		get
		{
			return baOsa99ZUlU;
		}
		set
		{
			if (baOsa99ZUlU != value)
			{
				baOsa99ZUlU = value;
				OnPropertyChanged("AutoUpdateOnInput");
			}
		}
	}

	public bool HasPendingParameterChanges
	{
		get
		{
			return AuRsaxp0d08;
		}
		set
		{
			if (AuRsaxp0d08 != value)
			{
				AuRsaxp0d08 = value;
				OnPropertyChanged("HasPendingParameterChanges");
				OnPropertyChanged("ApplyParametersButtonText");
			}
		}
	}

	public string ApplyParametersButtonText
	{
		get
		{
			if (HasPendingParameterChanges)
			{
				return "Áp dụng thông số *";
			}
			return "Áp dụng thông số";
		}
	}

	public ICommand ApplyParametersCommand
	{
		[CompilerGenerated]
		get
		{
			return N09samrogGM;
		}
		[CompilerGenerated]
		private set
		{
			N09samrogGM = value;
		}
	}

	public ObservableCollection<string> RebarTemplateNames => SavedPresetNames;

	public string SelectedRebarTemplateName
	{
		get
		{
			return SelectedPresetName;
		}
		set
		{
			if (!(SelectedPresetName == value))
			{
				SelectedPresetName = value;
				OnPropertyChanged("SelectedRebarTemplateName");
				OnPropertyChanged("NewTemplateNameInput");
			}
		}
	}

	public string NewTemplateNameInput
	{
		get
		{
			return SelectedPresetName;
		}
		set
		{
			if (!(SelectedPresetName == value))
			{
				SelectedPresetName = value;
				OnPropertyChanged("NewTemplateNameInput");
				OnPropertyChanged("SelectedRebarTemplateName");
			}
		}
	}

	public bool ApplyTemplateToCheckedFoundations
	{
		get
		{
			return TXWsaj5VK86;
		}
		set
		{
			if (TXWsaj5VK86 != value)
			{
				TXWsaj5VK86 = value;
				OnPropertyChanged("ApplyTemplateToCheckedFoundations");
			}
		}
	}

	public ICommand ApplyRebarTemplateCommand => LoadTemplatePresetCommand;

	public ICommand SaveRebarTemplateCommand => SaveTemplatePresetCommand;

	public ICommand DeleteRebarTemplateCommand
	{
		[CompilerGenerated]
		get
		{
			return hKNsaNcGKgV;
		}
		[CompilerGenerated]
		private set
		{
			hKNsaNcGKgV = value;
		}
	}

	public double CoverTop
	{
		get
		{
			return ((FoundationSlabModel)J7ysEe0VCUH).CoverTop;
		}
		set
		{
			if (Math.Abs(((FoundationSlabModel)J7ysEe0VCUH).CoverTop - value) >= 0.01)
			{
				((FoundationSlabModel)J7ysEe0VCUH).CoverTop = value;
				OnPropertyChanged("CoverTop");
				hQIs7obfkhR();
			}
		}
	}

	public double CoverBottom
	{
		get
		{
			return ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom;
		}
		set
		{
			if (Math.Abs(((FoundationSlabModel)J7ysEe0VCUH).CoverBottom - value) >= 0.01)
			{
				((FoundationSlabModel)J7ysEe0VCUH).CoverBottom = value;
				OnPropertyChanged("CoverBottom");
				hQIs7obfkhR();
			}
		}
	}

	public double CoverSide
	{
		get
		{
			return ((FoundationSlabModel)J7ysEe0VCUH).CoverSide;
		}
		set
		{
			if (Math.Abs(((FoundationSlabModel)J7ysEe0VCUH).CoverSide - value) >= 0.01)
			{
				((FoundationSlabModel)J7ysEe0VCUH).CoverSide = value;
				OnPropertyChanged("CoverSide");
				hQIs7obfkhR();
			}
		}
	}

	public List<int> DrawingScaleOptions => AvailableDrawingScales;

	public FoundationSheetOption SelectedTargetSheet
	{
		get
		{
			return SelectedSheetOption;
		}
		set
		{
			if (SelectedSheetOption != value)
			{
				SelectedSheetOption = value;
				OnPropertyChanged("SelectedTargetSheet");
			}
		}
	}

	public ICommand OpenDrawingSettingsCommand => OpenDrawingSettingsDialogCommand;

	public ICommand ExportRevitSheetCommand => CreateRevitViewsAndSheetCommand;

	public ICommand ExportAutoCadCommand => ExportFoundationDwgCommand;

	public double PlanInteractionScale
	{
		[CompilerGenerated]
		get
		{
			return hNisacOstMy;
		}
		[CompilerGenerated]
		private set
		{
			hNisacOstMy = value;
		}
	}

	public double PlanInteractionOriginX
	{
		[CompilerGenerated]
		get
		{
			return DYPsaTMlMN7;
		}
		[CompilerGenerated]
		private set
		{
			DYPsaTMlMN7 = value;
		}
	}

	public double PlanInteractionOriginY
	{
		[CompilerGenerated]
		get
		{
			return o46sa3ITmn7;
		}
		[CompilerGenerated]
		private set
		{
			o46sa3ITmn7 = value;
		}
	}

	public double PlanInteractionLengthPx
	{
		[CompilerGenerated]
		get
		{
			return WF0saZdsxod;
		}
		[CompilerGenerated]
		private set
		{
			WF0saZdsxod = value;
		}
	}

	public double PlanInteractionWidthPx
	{
		[CompilerGenerated]
		get
		{
			return LGisaPWwEey;
		}
		[CompilerGenerated]
		private set
		{
			LGisaPWwEey = value;
		}
	}

	public bool PlanInteractionFlipY
	{
		[CompilerGenerated]
		get
		{
			return F9OsaRfKhD5;
		}
		[CompilerGenerated]
		private set
		{
			F9OsaRfKhD5 = value;
		}
	}

	public bool IsShopDrawingMode
	{
		get
		{
			return aCRsaJFbeus;
		}
		set
		{
			if (aCRsaJFbeus == value)
			{
				return;
			}
			if (!value)
			{
				if (!eKNsaDnrbBf)
				{
					pXVs5QPjj6v(1);
					return;
				}
				aCRsaJFbeus = false;
				OnPropertyChanged("IsShopDrawingMode");
				OnPropertyChanged("IsPreviewLayoutMode");
			}
			else
			{
				pXVs5QPjj6v(2);
			}
		}
	}

	public bool IsScheduleManagerMode
	{
		get
		{
			return eKNsaDnrbBf;
		}
		set
		{
			if (eKNsaDnrbBf != value)
			{
				if (value)
				{
					pXVs5QPjj6v(3);
				}
				else if (aCRsaJFbeus)
				{
					eKNsaDnrbBf = false;
					OnPropertyChanged("IsScheduleManagerMode");
					OnPropertyChanged("IsPreviewLayoutMode");
				}
				else
				{
					pXVs5QPjj6v(1);
				}
			}
		}
	}

	public bool IsPreviewLayoutMode
	{
		get
		{
			if (!aCRsaJFbeus)
			{
				return !eKNsaDnrbBf;
			}
			return false;
		}
	}

	public string ActiveSectionCutPickTarget
	{
		get
		{
			return W2AsabbYe9c;
		}
		set
		{
			if (!(W2AsabbYe9c == value))
			{
				W2AsabbYe9c = value ?? "None";
				vv9s50v1kec();
				OnPropertyChanged("ActiveSectionCutPickTarget");
				OnPropertyChanged("IsSectionCutPickModeActive");
				OnPropertyChanged("IsPickingSectionX");
				OnPropertyChanged("IsPickingSectionY");
				OnPropertyChanged("IsDraggingFarClipMode");
				OnPropertyChanged("IsSectionEditMode");
				OnPropertyChanged("SectionEditModeButtonText");
				k8JsOvnBgVM();
			}
		}
	}

	public bool IsSectionCutPickModeActive
	{
		get
		{
			if (!string.IsNullOrEmpty(W2AsabbYe9c))
			{
				return W2AsabbYe9c != "None";
			}
			return false;
		}
	}

	public bool IsPickingSectionX => W2AsabbYe9c == "MC1";

	public bool IsPickingSectionY => W2AsabbYe9c == "MC2";

	public bool IsDraggingFarClipMode => W2AsabbYe9c == "FarClip";

	public bool IsSectionEditMode
	{
		get
		{
			return IsSectionCutPickModeActive;
		}
		set
		{
			ActiveSectionCutPickTarget = ((!value) ? "None" : "FarClip");
		}
	}

	public string SectionEditModeButtonText
	{
		get
		{
			if (IsSectionCutPickModeActive)
			{
				return "Đang sửa MC (Tắt)";
			}
			return "Sửa MC";
		}
	}

	public ICommand ToggleSectionEditModeCommand
	{
		[CompilerGenerated]
		get
		{
			return OyssavDdjWb;
		}
		[CompilerGenerated]
		private set
		{
			OyssavDdjWb = value;
		}
	}

	public ICommand SetShopLayoutDragModeCommand
	{
		[CompilerGenerated]
		get
		{
			return Px1saBb7Gyw;
		}
		[CompilerGenerated]
		private set
		{
			Px1saBb7Gyw = value;
		}
	}

	public ICommand SetShopSectionEditModeCommand
	{
		[CompilerGenerated]
		get
		{
			return N2rsaGUoY4u;
		}
		[CompilerGenerated]
		private set
		{
			N2rsaGUoY4u = value;
		}
	}

	public ICommand SetShopPickRegionModeCommand
	{
		[CompilerGenerated]
		get
		{
			return TKGsahPXiYX;
		}
		[CompilerGenerated]
		private set
		{
			TKGsahPXiYX = value;
		}
	}

	public bool IsShopLayoutDragMode
	{
		get
		{
			if (!IsSectionCutPickModeActive)
			{
				return !IsPickingTitleBlockRegion;
			}
			return false;
		}
		set
		{
			if (value)
			{
				E6ws52Ug3tb("Drag");
			}
		}
	}

	public bool IsShopSectionEditMode
	{
		get
		{
			return IsSectionCutPickModeActive;
		}
		set
		{
			if (!value)
			{
				if (IsSectionCutPickModeActive)
				{
					aMps5X4rHIG("None");
					kcAs56DCTmR();
					k8JsOvnBgVM();
				}
			}
			else if (!IsSectionCutPickModeActive)
			{
				E6ws52Ug3tb("Section");
			}
		}
	}

	public bool IsShopPickRegionMode
	{
		get
		{
			return IsPickingTitleBlockRegion;
		}
		set
		{
			if (value)
			{
				if (!IsPickingTitleBlockRegion)
				{
					E6ws52Ug3tb("Region");
				}
			}
			else if (IsPickingTitleBlockRegion)
			{
				FJus5r7VxH5();
				kcAs56DCTmR();
				k8JsOvnBgVM();
			}
		}
	}

	public double SectionCutXMm
	{
		get
		{
			return SectionCutVMm;
		}
		set
		{
			SectionCutVMm = value;
			OnPropertyChanged("SectionCutXMm");
		}
	}

	public double SectionCutYMm
	{
		get
		{
			return SectionCutUMm;
		}
		set
		{
			SectionCutUMm = value;
			OnPropertyChanged("SectionCutYMm");
		}
	}

	public ICommand FlipSectionXCommand => FlipSectionLookXCommand;

	public ICommand FlipSectionYCommand => FlipSectionLookYCommand;

	public ICommand ResetSectionCutsCommand => CenterSectionCutsCommand;

	public bool EnableSectionCutX
	{
		get
		{
			return SelectedFoundation?.ShowSectionCutX ?? true;
		}
		set
		{
			if (SelectedFoundation != null)
			{
				if (!value && !SelectedFoundation.ShowSectionCutY)
				{
					SelectedFoundation.ShowSectionCutY = true;
					OnPropertyChanged("EnableSectionCutY");
				}
				if (SelectedFoundation.ShowSectionCutX != value)
				{
					SelectedFoundation.ShowSectionCutX = value;
					OnPropertyChanged("EnableSectionCutX");
					k8JsOvnBgVM();
				}
			}
		}
	}

	public bool EnableSectionCutY
	{
		get
		{
			return SelectedFoundation?.ShowSectionCutY ?? true;
		}
		set
		{
			if (SelectedFoundation != null)
			{
				if (!value && !SelectedFoundation.ShowSectionCutX)
				{
					SelectedFoundation.ShowSectionCutX = true;
					OnPropertyChanged("EnableSectionCutX");
				}
				if (SelectedFoundation.ShowSectionCutY != value)
				{
					SelectedFoundation.ShowSectionCutY = value;
					OnPropertyChanged("EnableSectionCutY");
					k8JsOvnBgVM();
				}
			}
		}
	}

	public bool ShowSectionCutOverlay
	{
		get
		{
			return CUfsawIZBlG;
		}
		set
		{
			if (CUfsawIZBlG != value)
			{
				CUfsawIZBlG = value;
				OnPropertyChanged("ShowSectionCutOverlay");
				k8JsOvnBgVM();
			}
		}
	}

	public double SectionCutUMm
	{
		get
		{
			return SelectedFoundation?.SectionCutU ?? 0.0;
		}
		set
		{
			if (SelectedFoundation != null)
			{
				double num = Math.Max(50.0, Math.Min(Math.Max(50.0, SelectedFoundation.Length - 50.0), Math.Round(value, 0)));
				if (Math.Abs(SelectedFoundation.SectionCutU - num) >= 0.5)
				{
					SelectedFoundation.SectionCutU = num;
					OnPropertyChanged("SectionCutUMm");
					k8JsOvnBgVM();
				}
			}
		}
	}

	public double SectionCutVMm
	{
		get
		{
			return SelectedFoundation?.SectionCutV ?? 0.0;
		}
		set
		{
			if (SelectedFoundation != null)
			{
				double num = Math.Max(50.0, Math.Min(Math.Max(50.0, SelectedFoundation.Width - 50.0), Math.Round(value, 0)));
				if (Math.Abs(SelectedFoundation.SectionCutV - num) >= 0.5)
				{
					SelectedFoundation.SectionCutV = num;
					OnPropertyChanged("SectionCutVMm");
					k8JsOvnBgVM();
				}
			}
		}
	}

	public double SectionFarClipXMm
	{
		get
		{
			return SelectedFoundation?.SectionFarClipX ?? 600.0;
		}
		set
		{
			if (SelectedFoundation != null)
			{
				double num = Math.Max(150.0, Math.Min(Math.Max(300.0, SelectedFoundation.Width), Math.Round(value, 0)));
				if (Math.Abs(SelectedFoundation.SectionFarClipX - num) >= 0.5)
				{
					SelectedFoundation.SectionFarClipX = num;
					OnPropertyChanged("SectionFarClipXMm");
					k8JsOvnBgVM();
				}
			}
		}
	}

	public double SectionFarClipYMm
	{
		get
		{
			return SelectedFoundation?.SectionFarClipY ?? 600.0;
		}
		set
		{
			if (SelectedFoundation != null)
			{
				double num = Math.Max(150.0, Math.Min(Math.Max(300.0, SelectedFoundation.Length), Math.Round(value, 0)));
				if (Math.Abs(SelectedFoundation.SectionFarClipY - num) >= 0.5)
				{
					SelectedFoundation.SectionFarClipY = num;
					OnPropertyChanged("SectionFarClipYMm");
					k8JsOvnBgVM();
				}
			}
		}
	}

	public string SectionLookXText
	{
		get
		{
			if ((SelectedFoundation?.SectionLookSignX ?? 1) < 0)
			{
				return "Nhìn xuống (-Y)";
			}
			return "Nhìn lên (+Y)";
		}
	}

	public string SectionLookYText
	{
		get
		{
			if ((SelectedFoundation?.SectionLookSignY ?? (-1)) >= 0)
			{
				return "Nhìn phải (+X)";
			}
			return "Nhìn trái (-X)";
		}
	}

	public int SelectedDrawingScale
	{
		get
		{
			return RLWsaQjf8u3;
		}
		set
		{
			if (RLWsaQjf8u3 != value)
			{
				RLWsaQjf8u3 = value;
				OnPropertyChanged("SelectedDrawingScale");
				if (ULFsarNAmJx)
				{
					ULFsarNAmJx = false;
					OnPropertyChanged("AutoFitDrawingScale");
				}
				k8JsOvnBgVM();
			}
		}
	}

	public List<int> AvailableDrawingScales
	{
		[CompilerGenerated]
		get
		{
			return lr8sa6vxgr1;
		}
	}

	public bool AutoFitDrawingScale
	{
		get
		{
			return ULFsarNAmJx;
		}
		set
		{
			if (ULFsarNAmJx != value)
			{
				ULFsarNAmJx = value;
				OnPropertyChanged("AutoFitDrawingScale");
				if (value)
				{
					k8JsOvnBgVM();
				}
			}
		}
	}

	public ObservableCollection<TitleBlockMetrics> AvailableRevitTitleBlocks
	{
		[CompilerGenerated]
		get
		{
			return MqNsaXh8Pii;
		}
	}

	public TitleBlockMetrics SelectedRevitTitleBlock
	{
		get
		{
			return fsJsa0YuIDN;
		}
		set
		{
			if (fsJsa0YuIDN == value)
			{
				return;
			}
			fsJsa0YuIDN = value;
			OnPropertyChanged("SelectedRevitTitleBlock");
			if (!LStsK7OoMka)
			{
				if (value != null && !value.IsMetricsMeasured)
				{
					gp7s5gsM7bM(value);
				}
				k8JsOvnBgVM();
			}
		}
	}

	public bool IsUseRevitTitleBlock
	{
		get
		{
			return GWlsa2N9SK7;
		}
		set
		{
			if (GWlsa2N9SK7 != value)
			{
				GWlsa2N9SK7 = value;
				OnPropertyChanged("IsUseRevitTitleBlock");
				k8JsOvnBgVM();
			}
		}
	}

	public bool IsExportAllFoundations
	{
		get
		{
			return ewksaIe5LFv;
		}
		set
		{
			if (ewksaIe5LFv == value)
			{
				return;
			}
			ewksaIe5LFv = value;
			OnPropertyChanged("IsExportAllFoundations");
			if (YMIsafEM4N1)
			{
				return;
			}
			OnPropertyChanged("IsExportAllFoundations");
			if (FoundationListItems == null)
			{
				return;
			}
			foreach (FoundationTreeItem foundationListItem in FoundationListItems)
			{
				foundationListItem.IsSelected = value;
			}
		}
	}

	public bool IsPickingTitleBlockRegion
	{
		get
		{
			return MsMsayX8Hkr;
		}
		set
		{
			if (MsMsayX8Hkr != value)
			{
				MsMsayX8Hkr = value;
				if (value && W2AsabbYe9c != "None")
				{
					aMps5X4rHIG("None");
				}
				kcAs56DCTmR();
				OnPropertyChanged("IsPickingTitleBlockRegion");
				OnPropertyChanged("PickTitleBlockRegionButtonText");
				if (!value || IsShopDrawingMode)
				{
					k8JsOvnBgVM();
				}
				else
				{
					IsShopDrawingMode = true;
				}
			}
		}
	}

	public string PickTitleBlockRegionButtonText
	{
		get
		{
			if (IsPickingTitleBlockRegion)
			{
				return "Đang Pick...";
			}
			return "Pick vùng";
		}
	}

	public ICommand PickTitleBlockRegionCommand
	{
		[CompilerGenerated]
		get
		{
			return dfFsaSTfhAA;
		}
		[CompilerGenerated]
		private set
		{
			dfFsaSTfhAA = value;
		}
	}

	public ICommand ResetTitleBlockRegionCommand
	{
		[CompilerGenerated]
		get
		{
			return R6EsaWweU8M;
		}
		[CompilerGenerated]
		private set
		{
			R6EsaWweU8M = value;
		}
	}

	public double TitleBlockCanvasLeftPx
	{
		[CompilerGenerated]
		get
		{
			return SFGsa8S6XCB;
		}
		[CompilerGenerated]
		private set
		{
			SFGsa8S6XCB = value;
		}
	}

	public double TitleBlockCanvasTopPx
	{
		[CompilerGenerated]
		get
		{
			return lqVsa529g01;
		}
		[CompilerGenerated]
		private set
		{
			lqVsa529g01 = value;
		}
	}

	public double TitleBlockCanvasRightPx
	{
		[CompilerGenerated]
		get
		{
			return tTWsau98U5r;
		}
		[CompilerGenerated]
		private set
		{
			tTWsau98U5r = value;
		}
	}

	public double TitleBlockCanvasBottomPx
	{
		[CompilerGenerated]
		get
		{
			return gxJsa1yMpg7;
		}
		[CompilerGenerated]
		private set
		{
			gxJsa1yMpg7 = value;
		}
	}

	public bool ShowShopGridLines
	{
		get
		{
			return MXgsa7GrB1J;
		}
		set
		{
			if (MXgsa7GrB1J != value)
			{
				MXgsa7GrB1J = value;
				OnPropertyChanged("ShowShopGridLines");
				k8JsOvnBgVM();
			}
		}
	}

	public bool ShowShopPiles
	{
		get
		{
			return LJWsaO9lI0p;
		}
		set
		{
			if (LJWsaO9lI0p != value)
			{
				LJWsaO9lI0p = value;
				OnPropertyChanged("ShowShopPiles");
				k8JsOvnBgVM();
			}
		}
	}

	public bool ShowShopColumnNeck
	{
		get
		{
			return twisaqDiRWt;
		}
		set
		{
			if (twisaqDiRWt != value)
			{
				twisaqDiRWt = value;
				OnPropertyChanged("ShowShopColumnNeck");
				k8JsOvnBgVM();
			}
		}
	}

	public bool IgnoreWallAsColumnNeck
	{
		get
		{
			return OeTsagCuiy8;
		}
		set
		{
			if (OeTsagCuiy8 == value)
			{
				return;
			}
			OeTsagCuiy8 = value;
			OnPropertyChanged("IgnoreWallAsColumnNeck");
			tdts5Y8Lfjp();
			if (((FoundationSlabModel)J7ysEe0VCUH)?.FoundationList != null)
			{
				foreach (FoundationItemModel foundation in ((FoundationSlabModel)J7ysEe0VCUH).FoundationList)
				{
					if (foundation != null)
					{
						foundation.KZkn2NolGNf(OeTsagCuiy8);
						if (foundation.DetectedColumns != null && foundation.DetectedColumns.Any((FoundationColumnNeck c) => c?.IsWall ?? false))
						{
							foundation.nrin2cslol9(OeTsagCuiy8);
						}
					}
				}
			}
			OnPropertyChanged("DetectionInfo");
			Le9s5uikuE0();
			k8JsOvnBgVM();
		}
	}

	public bool ShowShopDimensions
	{
		get
		{
			return WaMsaaPGopv;
		}
		set
		{
			if (WaMsaaPGopv != value)
			{
				WaMsaaPGopv = value;
				OnPropertyChanged("ShowShopDimensions");
				k8JsOvnBgVM();
			}
		}
	}

	public bool ShowShopRebarTags
	{
		get
		{
			return aVesaKc0scv;
		}
		set
		{
			if (aVesaKc0scv != value)
			{
				aVesaKc0scv = value;
				OnPropertyChanged("ShowShopRebarTags");
				k8JsOvnBgVM();
			}
		}
	}

	public bool ShowShopScheduleTable
	{
		get
		{
			return JIksaEVPh3q;
		}
		set
		{
			if (JIksaEVPh3q != value)
			{
				JIksaEVPh3q = value;
				OnPropertyChanged("ShowShopScheduleTable");
				k8JsOvnBgVM();
			}
		}
	}

	public double LeanConcreteOffsetMm
	{
		get
		{
			return x4Asa473OeW;
		}
		set
		{
			if (Math.Abs(x4Asa473OeW - value) >= 0.1)
			{
				x4Asa473OeW = Math.Max(0.0, value);
				OnPropertyChanged("LeanConcreteOffsetMm");
				k8JsOvnBgVM();
			}
		}
	}

	public double LeanConcreteThicknessMm
	{
		get
		{
			return SelectedFoundation?.LeanConcreteThicknessMm ?? 100.0;
		}
		set
		{
			if (SelectedFoundation != null)
			{
				SelectedFoundation.LeanConcreteThicknessMm = Math.Max(50.0, value);
				OnPropertyChanged("LeanConcreteThicknessMm");
				k8JsOvnBgVM();
			}
		}
	}

	public double TopElevationMeters
	{
		get
		{
			return SelectedFoundation?.TopElevationMeters ?? (-0.85);
		}
		set
		{
			if (SelectedFoundation != null)
			{
				SelectedFoundation.TopElevationMeters = value;
				OnPropertyChanged("TopElevationMeters");
				k8JsOvnBgVM();
			}
		}
	}

	public double ShopDimOffsetMm
	{
		get
		{
			return pUssao4Klu6;
		}
		set
		{
			double num = Math.Max(60.0, Math.Min(1200.0, Math.Round(value, 0)));
			if (Math.Abs(pUssao4Klu6 - num) >= 0.5)
			{
				pUssao4Klu6 = num;
				OnPropertyChanged("ShopDimOffsetMm");
				k8JsOvnBgVM();
			}
		}
	}

	public double ShopDimRowSpacingMm
	{
		get
		{
			return yc4sakHHskx;
		}
		set
		{
			double num = Math.Max(60.0, Math.Min(1000.0, Math.Round(value, 0)));
			if (Math.Abs(yc4sakHHskx - num) >= 0.5)
			{
				yc4sakHHskx = num;
				OnPropertyChanged("ShopDimRowSpacingMm");
				k8JsOvnBgVM();
			}
		}
	}

	public double ShopTagOffsetMm
	{
		get
		{
			return KNlsaAMOqUE;
		}
		set
		{
			double num = Math.Max(20.0, Math.Min(1000.0, Math.Round(value, 0)));
			if (Math.Abs(KNlsaAMOqUE - num) >= 0.5)
			{
				KNlsaAMOqUE = num;
				OnPropertyChanged("ShopTagOffsetMm");
				k8JsOvnBgVM();
			}
		}
	}

	public double ShopTagShelfLenMm
	{
		get
		{
			return luRsaF4MDf2;
		}
		set
		{
			double num = Math.Max(55.0, Math.Min(600.0, Math.Round(value, 0)));
			if (Math.Abs(luRsaF4MDf2 - num) >= 0.5)
			{
				luRsaF4MDf2 = num;
				OnPropertyChanged("ShopTagShelfLenMm");
				k8JsOvnBgVM();
			}
		}
	}

	public double ShopPileEmbedmentMm
	{
		get
		{
			return UcHsaYdLDbK;
		}
		set
		{
			double num = Math.Max(50.0, Math.Min(500.0, Math.Round(value, 0)));
			if (!(Math.Abs(UcHsaYdLDbK - num) >= 0.5))
			{
				return;
			}
			UcHsaYdLDbK = num;
			if (SelectedFoundation?.DetectedPiles != null)
			{
				foreach (FoundationPileInfo detectedPile in SelectedFoundation.DetectedPiles)
				{
					detectedPile.EmbedmentMm = num;
				}
			}
			OnPropertyChanged("ShopPileEmbedmentMm");
			Gcus7hCof08();
			Y7SsuhtKKXb();
			k8JsOvnBgVM();
		}
	}

	public string CadLayerConcrete
	{
		get
		{
			return PehsadN6ULO;
		}
		set
		{
			if (!(PehsadN6ULO == value))
			{
				PehsadN6ULO = value;
				OnPropertyChanged("CadLayerConcrete");
			}
		}
	}

	public string CadLayerHidden
	{
		get
		{
			return S3HsapWBYl5;
		}
		set
		{
			if (!(S3HsapWBYl5 == value))
			{
				S3HsapWBYl5 = value;
				OnPropertyChanged("CadLayerHidden");
			}
		}
	}

	public string CadLayerRebarMain
	{
		get
		{
			return xrHsatQyyfg;
		}
		set
		{
			if (!(xrHsatQyyfg == value))
			{
				xrHsatQyyfg = value;
				OnPropertyChanged("CadLayerRebarMain");
			}
		}
	}

	public string CadLayerRebarStirrup
	{
		get
		{
			return xZGsazDpx7W;
		}
		set
		{
			if (!(xZGsazDpx7W == value))
			{
				xZGsazDpx7W = value;
				OnPropertyChanged("CadLayerRebarStirrup");
			}
		}
	}

	public string CadLayerDimension
	{
		get
		{
			return XvVsKV4yYiu;
		}
		set
		{
			if (!(XvVsKV4yYiu == value))
			{
				XvVsKV4yYiu = value;
				OnPropertyChanged("CadLayerDimension");
			}
		}
	}

	public string CadLayerGrid
	{
		get
		{
			return M3DsKnBt9ym;
		}
		set
		{
			if (!(M3DsKnBt9ym == value))
			{
				M3DsKnBt9ym = value;
				OnPropertyChanged("CadLayerGrid");
			}
		}
	}

	public string CadLayerText
	{
		get
		{
			return roHsKss25Dc;
		}
		set
		{
			if (!(roHsKss25Dc == value))
			{
				roHsKss25Dc = value;
				OnPropertyChanged("CadLayerText");
			}
		}
	}

	public string CadLayerTable
	{
		get
		{
			return nktsKHe7uuR;
		}
		set
		{
			if (!(nktsKHe7uuR == value))
			{
				nktsKHe7uuR = value;
				OnPropertyChanged("CadLayerTable");
			}
		}
	}

	public string CadLayerHatch
	{
		get
		{
			return ddisKUGkpuP;
		}
		set
		{
			if (!(ddisKUGkpuP == value))
			{
				ddisKUGkpuP = value;
				OnPropertyChanged("CadLayerHatch");
			}
		}
	}

	public string CadLayerPile
	{
		get
		{
			return CwksKLygue6;
		}
		set
		{
			if (!(CwksKLygue6 == value))
			{
				CwksKLygue6 = value;
				OnPropertyChanged("CadLayerPile");
			}
		}
	}

	public string CadTextStyleName
	{
		get
		{
			return LXqsKC1UdHO;
		}
		set
		{
			if (!(LXqsKC1UdHO == value))
			{
				LXqsKC1UdHO = value;
				OnPropertyChanged("CadTextStyleName");
			}
		}
	}

	public ObservableCollection<FoundationSheetOption> AvailableSheets
	{
		[CompilerGenerated]
		get
		{
			return bkHsKiB5W2S;
		}
	}

	public FoundationSheetOption SelectedSheetOption
	{
		get
		{
			return NbSsKe54Wtd;
		}
		set
		{
			NbSsKe54Wtd = value;
			OnPropertyChanged("SelectedSheetOption");
			OnPropertyChanged("SelectedTargetSheet");
		}
	}

	public ObservableCollection<FoundationBarScheduleItem> ShopScheduleRows
	{
		[CompilerGenerated]
		get
		{
			return DsusKlfBATg;
		}
	}

	public double TotalFoundationRebarWeightKg
	{
		get
		{
			return olRsKMXE2xa;
		}
		set
		{
			olRsKMXE2xa = value;
			OnPropertyChanged("TotalFoundationRebarWeightKg");
		}
	}

	public ObservableCollection<string> SavedPresetNames
	{
		[CompilerGenerated]
		get
		{
			return nkSsK9qMLvf;
		}
	}

	public string SelectedPresetName
	{
		get
		{
			return CZHsKxa4LQp;
		}
		set
		{
			CZHsKxa4LQp = value;
			OnPropertyChanged("SelectedPresetName");
			OnPropertyChanged("SelectedRebarTemplateName");
			OnPropertyChanged("NewTemplateNameInput");
		}
	}

	public ICommand ToggleShopDrawingModeCommand
	{
		[CompilerGenerated]
		get
		{
			return xInsKmI1JFh;
		}
		[CompilerGenerated]
		private set
		{
			xInsKmI1JFh = value;
		}
	}

	public ICommand FlipSectionLookXCommand
	{
		[CompilerGenerated]
		get
		{
			return RcAsKjofeTA;
		}
		[CompilerGenerated]
		private set
		{
			RcAsKjofeTA = value;
		}
	}

	public ICommand FlipSectionLookYCommand
	{
		[CompilerGenerated]
		get
		{
			return LkmsKNcytoT;
		}
		[CompilerGenerated]
		private set
		{
			LkmsKNcytoT = value;
		}
	}

	public ICommand CenterSectionCutsCommand
	{
		[CompilerGenerated]
		get
		{
			return UsasKcaxoqZ;
		}
		[CompilerGenerated]
		private set
		{
			UsasKcaxoqZ = value;
		}
	}

	public ICommand TogglePickSectionXCommand
	{
		[CompilerGenerated]
		get
		{
			return I4LsKTsVjBU;
		}
		[CompilerGenerated]
		private set
		{
			I4LsKTsVjBU = value;
		}
	}

	public ICommand TogglePickSectionYCommand
	{
		[CompilerGenerated]
		get
		{
			return TeRsK3jWGrV;
		}
		[CompilerGenerated]
		private set
		{
			TeRsK3jWGrV = value;
		}
	}

	public ICommand ToggleDragFarClipCommand
	{
		[CompilerGenerated]
		get
		{
			return LIXsKZcgBq7;
		}
		[CompilerGenerated]
		private set
		{
			LIXsKZcgBq7 = value;
		}
	}

	public ICommand CreateRevitViewsAndSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return qcdsKPdkFwQ;
		}
		[CompilerGenerated]
		private set
		{
			qcdsKPdkFwQ = value;
		}
	}

	public ICommand ExportFoundationDwgCommand
	{
		[CompilerGenerated]
		get
		{
			return aMosKRIwrsR;
		}
		[CompilerGenerated]
		private set
		{
			aMosKRIwrsR = value;
		}
	}

	public ICommand OpenDrawingSettingsDialogCommand
	{
		[CompilerGenerated]
		get
		{
			return LfLsKJLkq5P;
		}
		[CompilerGenerated]
		private set
		{
			LfLsKJLkq5P = value;
		}
	}

	public ICommand OpenRevitPlanDetailSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return O1RsKDRwqjc;
		}
		[CompilerGenerated]
		private set
		{
			O1RsKDRwqjc = value;
		}
	}

	public ICommand OpenRevitSectionDetailSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return gCFsKbfuwCP;
		}
		[CompilerGenerated]
		private set
		{
			gCFsKbfuwCP = value;
		}
	}

	public ICommand SaveTemplatePresetCommand
	{
		[CompilerGenerated]
		get
		{
			return JU4sKvawtfb;
		}
		[CompilerGenerated]
		private set
		{
			JU4sKvawtfb = value;
		}
	}

	public ICommand LoadTemplatePresetCommand
	{
		[CompilerGenerated]
		get
		{
			return MGDsKBDw0lS;
		}
		[CompilerGenerated]
		private set
		{
			MGDsKBDw0lS = value;
		}
	}

	public ICommand ExportTemplateJsonCommand
	{
		[CompilerGenerated]
		get
		{
			return GyMsKG1X251;
		}
		[CompilerGenerated]
		private set
		{
			GyMsKG1X251 = value;
		}
	}

	public ICommand ImportTemplateJsonCommand
	{
		[CompilerGenerated]
		get
		{
			return lYcsKhqr5fY;
		}
		[CompilerGenerated]
		private set
		{
			lYcsKhqr5fY = value;
		}
	}

	public ICommand OpenMbCtWindowDirectCommand
	{
		[CompilerGenerated]
		get
		{
			return i5gsKw9tZIE;
		}
		[CompilerGenerated]
		private set
		{
			i5gsKw9tZIE = value;
		}
	}

	public ICommand OpenMcnWindowDirectCommand
	{
		[CompilerGenerated]
		get
		{
			return Dr2sKQlsP6L;
		}
		[CompilerGenerated]
		private set
		{
			Dr2sKQlsP6L = value;
		}
	}

	public ICommand ExportFoundationDraftingSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return JgEsK6akaq1;
		}
		[CompilerGenerated]
		private set
		{
			JgEsK6akaq1 = value;
		}
	}

	public ICommand ExportAllFoundationsDraftingSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return G3tsKrxPwPW;
		}
		[CompilerGenerated]
		private set
		{
			G3tsKrxPwPW = value;
		}
	}

	public ICommand CreateFoundationDraftingViewOnlyCommand
	{
		[CompilerGenerated]
		get
		{
			return UM6sKXrln1p;
		}
		[CompilerGenerated]
		private set
		{
			UM6sKXrln1p = value;
		}
	}

	public ICommand SwitchToStep1Command
	{
		[CompilerGenerated]
		get
		{
			return USIsK0RR29S;
		}
		[CompilerGenerated]
		private set
		{
			USIsK0RR29S = value;
		}
	}

	public ICommand SwitchToStep2Command
	{
		[CompilerGenerated]
		get
		{
			return K6JsK21dyPu;
		}
		[CompilerGenerated]
		private set
		{
			K6JsK21dyPu = value;
		}
	}

	public ICommand SwitchToStep3Command
	{
		[CompilerGenerated]
		get
		{
			return yLksKf7X7jq;
		}
		[CompilerGenerated]
		private set
		{
			yLksKf7X7jq = value;
		}
	}

	public ICommand ApplyCurrentSettingsToCheckedCommand
	{
		[CompilerGenerated]
		get
		{
			return qHlsKIZmNSl;
		}
		[CompilerGenerated]
		private set
		{
			qHlsKIZmNSl = value;
		}
	}

	public ICommand OpenMbCtSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return viGsKy9KDXO;
		}
		[CompilerGenerated]
		private set
		{
			viGsKy9KDXO = value;
		}
	}

	public ICommand OpenMcnSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return HeesKSKm5GU;
		}
		[CompilerGenerated]
		private set
		{
			HeesKSKm5GU = value;
		}
	}

	public ICommand RefreshRevitDetailConfigListsCommand
	{
		[CompilerGenerated]
		get
		{
			return SwjsKW6jXad;
		}
		[CompilerGenerated]
		private set
		{
			SwjsKW6jXad = value;
		}
	}

	public ObservableCollection<string> AvailableMbConfigs
	{
		[CompilerGenerated]
		get
		{
			return hi4sK8HqouD;
		}
	}

	public ObservableCollection<string> AvailableMcnConfigs
	{
		[CompilerGenerated]
		get
		{
			return YTDsK5pF2HV;
		}
	}

	public string RevitPlanBottomConfigName
	{
		get
		{
			return eOnsKOsyVwT;
		}
		set
		{
			eOnsKOsyVwT = ((!string.IsNullOrWhiteSpace(value)) ? value : "Default");
			OnPropertyChanged("RevitPlanBottomConfigName");
			tdts5Y8Lfjp();
		}
	}

	public string RevitPlanTopConfigName
	{
		get
		{
			return tnhsKq4TRNL;
		}
		set
		{
			tnhsKq4TRNL = (string.IsNullOrWhiteSpace(value) ? "Default" : value);
			OnPropertyChanged("RevitPlanTopConfigName");
			tdts5Y8Lfjp();
		}
	}

	public string RevitSectionConfigName
	{
		get
		{
			return knPsKgZN8Xf;
		}
		set
		{
			knPsKgZN8Xf = (string.IsNullOrWhiteSpace(value) ? "Default" : value);
			OnPropertyChanged("RevitSectionConfigName");
			tdts5Y8Lfjp();
		}
	}

	private static string SheetConfigChoiceFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "FoundationSheetConfigs.json");

	public ObservableCollection<string> AvailableDraftingViewTemplates
	{
		[CompilerGenerated]
		get
		{
			return DFqsKA9v4Tf;
		}
	}

	public string SelectedDraftingViewTemplate
	{
		get
		{
			return OJgsKFQ56n5;
		}
		set
		{
			OJgsKFQ56n5 = (string.IsNullOrWhiteSpace(value) ? "<Không gán>" : value);
			OnPropertyChanged("SelectedDraftingViewTemplate");
		}
	}

	public ICommand SelectDraftingViewTemplateCommand => UjWsKYj6ETl ?? (UjWsKYj6ETl = new BeamRelayCommand((object object_6) =>
	{
		SelectedDraftingViewTemplate = object_6 as string;
	}));

	public ICommand ExportUnifiedDraftingSheetCommand => BhEsKd0y46b ?? (BhEsKd0y46b = new BeamRelayCommand((object object_6) =>
	{
		dRys7nZVOVh();
	}));

	public bool IsAutoExportScheduleWithDrawing
	{
		[CompilerGenerated]
		get
		{
			return df7sKpJN1Z7;
		}
		[CompilerGenerated]
		set
		{
			df7sKpJN1Z7 = value;
		}
	}

	public RebarScheduleViewModel FoundationScheduleManagerVM
	{
		get
		{
			if (eNesKtxgMtN == null)
			{
				eNesKtxgMtN = new RebarScheduleViewModel("BẢNG THỐNG KÊ CỐT THÉP MÓNG", "TỔNG CỘNG KHỐI LƯỢNG THÉP MÓNG", "ThongKeThepMong_2D.xlsx");
				eNesKtxgMtN.RefreshFromDrawingRequested = () =>
				{
					vlis7U4kmgi(bool_41: true);
				};
				eNesKtxgMtN.OverridesChanged = (IReadOnlyList<RebarScheduleRowItem> ireadOnlyList_0) =>
				{
					ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb("", QsjsELA8JSh, "FOUNDATION");
					object obj;
					if (ireadOnlyList_0 != null)
					{
						obj = (ireadOnlyList_0 as IList<RebarScheduleRowItem>) ?? ireadOnlyList_0.ToList();
					}
					else
					{
						IList<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
						obj = list;
					}
					IList<RebarScheduleRowItem> ilist_ = (IList<RebarScheduleRowItem>)obj;
					shopDomainSyncState.ScheduleOverrides = ShopDomainSyncService.PcesN29V71f(ilist_, shopDomainSyncState.ScheduleOverrides);
					ShopDomainSyncService.txQsNhpcOuh("", QsjsELA8JSh, shopDomainSyncState);
				};
				eNesKtxgMtN.ResetOverridesRequested = () =>
				{
					ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb("", QsjsELA8JSh, "FOUNDATION");
					shopDomainSyncState.ScheduleOverrides?.Clear();
					ShopDomainSyncService.txQsNhpcOuh("", QsjsELA8JSh, shopDomainSyncState);
					vlis7U4kmgi(bool_41: false);
				};
				eNesKtxgMtN.ExportRevitScheduleRequested = (Window window_0, ScheduleExportRequest scheduleExportRequest_0) =>
				{
					AELs7LC3bDQ(window_0, scheduleExportRequest_0);
				};
				eNesKtxgMtN.UpdateRevitScheduleSheetsRequested = (Window window_0) =>
				{
					FoundationScheduleManagerVM.ExportRevitScheduleDraftingCommand?.Execute(window_0);
				};
			}
			return eNesKtxgMtN;
		}
	}

	public ICommand ExportFoundationShopExcelCommand => ER4sKzliwky ?? (ER4sKzliwky = new BeamRelayCommand((object object_6) =>
	{
		Lybs7Cm8x9T();
	}));

	private static string ViewLayoutFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "FoundationViewLayouts.json");

	private string ViewLayoutDocKey
	{
		get
		{
			try
			{
				string text = QsjsELA8JSh?.PathName;
				object obj;
				if (!string.IsNullOrWhiteSpace(text))
				{
					obj = text;
				}
				else
				{
					Document qsjsELA8JSh = QsjsELA8JSh;
					if (qsjsELA8JSh != null)
					{
						obj = qsjsELA8JSh.Title;
						if (obj != null)
						{
							goto IL_003d;
						}
					}
					else
					{
						obj = null;
					}
					obj = "_";
				}
				goto IL_003d;
				IL_003d:
				return (string)obj;
			}
			catch
			{
				return "_";
			}
		}
	}

	private Dictionary<string, double[]> CurrentDocLayouts
	{
		get
		{
			if (kvIsEViIOuB == null)
			{
				try
				{
					if (File.Exists(ViewLayoutFile))
					{
						kvIsEViIOuB = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, double[]>>>(File.ReadAllText(ViewLayoutFile));
					}
				}
				catch
				{
					kvIsEViIOuB = null;
				}
				if (kvIsEViIOuB == null)
				{
					kvIsEViIOuB = new Dictionary<string, Dictionary<string, double[]>>(StringComparer.OrdinalIgnoreCase);
				}
			}
			string viewLayoutDocKey = ViewLayoutDocKey;
			if (!kvIsEViIOuB.TryGetValue(viewLayoutDocKey, out var value) || value == null)
			{
				value = new Dictionary<string, double[]>(StringComparer.OrdinalIgnoreCase);
				kvIsEViIOuB[viewLayoutDocKey] = value;
			}
			return value;
		}
	}

	public bool HasCustomViewLayout
	{
		get
		{
			FoundationItemModel selectedFoundation = SelectedFoundation;
			if (selectedFoundation == null)
			{
				return false;
			}
			string goy3ycB07Xj = hNws73HFvY4(selectedFoundation, "", bool_41: false);
			return CurrentDocLayouts.Keys.Any((string k) => k.StartsWith(goy3ycB07Xj, StringComparison.OrdinalIgnoreCase));
		}
	}

	public ICommand ResetShopViewLayoutCommand => pvOsEUS2msu ?? (pvOsEUS2msu = new BeamRelayCommand((object object_6) =>
	{
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation != null)
		{
			string Ein3yJ8D6rE = hNws73HFvY4(selectedFoundation, "", bool_41: false);
			foreach (string item in CurrentDocLayouts.Keys.Where((string x) => x.StartsWith(Ein3yJ8D6rE, StringComparison.OrdinalIgnoreCase)).ToList())
			{
				CurrentDocLayouts.Remove(item);
			}
			mGBs7Tkx8rc();
			OnPropertyChanged("HasCustomViewLayout");
			k8JsOvnBgVM();
		}
	}));

	public bool IsCoreToolMode
	{
		[CompilerGenerated]
		get
		{
			return u3gsEjUwvA7;
		}
	}

	public bool IsLegacyToolMode => !IsCoreToolMode;

	public string ApplyButtonText => "Vẽ thép";

	public string FoundationListHeader
	{
		get
		{
			if (!IsCoreToolMode)
			{
				return "DANH SÁCH MÓNG ĐÀI CỌC";
			}
			return "DANH SÁCH MÓNG LÕI THANG — NHẤN ĐỂ MỞ / THU GỌN";
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return rlCsENSiUK2;
		}
		set
		{
			rlCsENSiUK2 = value;
			OnPropertyChanged("ConfigFolderPath");
			FoundationSlabGlobalSettings foundationSlabGlobalSettings = FoundationSlabConfigStorage.p4fijKL2ywl();
			foundationSlabGlobalSettings.ConfigFolderPath = value;
			FoundationSlabConfigStorage.KEMijEgNFtc(foundationSlabGlobalSettings);
			if (SelectedFoundation != null)
			{
				HJ1s7QqcxO3(SelectedFoundation);
			}
		}
	}

	public string ConfigStatusMessage
	{
		get
		{
			return EPOsEcDdkUD;
		}
		set
		{
			EPOsEcDdkUD = value;
			OnPropertyChanged("ConfigStatusMessage");
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return JHisETQwcJ3;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return XAbsE3FT0rp;
		}
	}

	public ICommand DeleteCurrentConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return eKpsEZdquQg;
		}
	}

	public ObservableCollection<PreviewShapeItem> ElevationShapes
	{
		[CompilerGenerated]
		get
		{
			return DITsEPbEJG3;
		}
	}

	public ObservableCollection<PreviewLineItem> ElevationLines
	{
		[CompilerGenerated]
		get
		{
			return i7RsER92yJ9;
		}
	}

	public ObservableCollection<PreviewTextItem> ElevationTexts
	{
		[CompilerGenerated]
		get
		{
			return qqPsEJRMsln;
		}
	}

	public ObservableCollection<PreviewShapeItem> SectionXShapes
	{
		[CompilerGenerated]
		get
		{
			return kdhsEDASf5t;
		}
	}

	public ObservableCollection<PreviewLineItem> SectionXLines
	{
		[CompilerGenerated]
		get
		{
			return LHTsEbQ5acT;
		}
	}

	public ObservableCollection<PreviewTextItem> SectionXTexts
	{
		[CompilerGenerated]
		get
		{
			return TdLsEvvPSOX;
		}
	}

	public ObservableCollection<PreviewShapeItem> SectionYShapes
	{
		[CompilerGenerated]
		get
		{
			return BYssEBNCBHA;
		}
	}

	public ObservableCollection<PreviewLineItem> SectionYLines
	{
		[CompilerGenerated]
		get
		{
			return fnBsEGJNol9;
		}
	}

	public ObservableCollection<PreviewTextItem> SectionYTexts
	{
		[CompilerGenerated]
		get
		{
			return iwssEh7v79y;
		}
	}

	public FoundationSlabModel Model => (FoundationSlabModel)J7ysEe0VCUH;

	public ObservableCollection<FoundationItemModel> FoundationList => ((FoundationSlabModel)J7ysEe0VCUH).FoundationList;

	public ObservableCollection<FoundationRebarSetting> TopRebarList => ((FoundationSlabModel)J7ysEe0VCUH).TopRebarList;

	public ObservableCollection<FoundationRebarSetting> BottomRebarList => ((FoundationSlabModel)J7ysEe0VCUH).BottomRebarList;

	public ObservableCollection<FoundationReinforceZone> BottomReinforceList => ((FoundationSlabModel)J7ysEe0VCUH).BottomReinforceList;

	public ObservableCollection<FoundationRebarSetting> SideHorizontalRebarList => ((FoundationSlabModel)J7ysEe0VCUH).SideHorizontalRebarList;

	public ObservableCollection<FoundationRebarSetting> SideVerticalRebarList => ((FoundationSlabModel)J7ysEe0VCUH).SideVerticalRebarList;

	public ObservableCollection<FoundationChairSetting> ConstructionRebarList => ((FoundationSlabModel)J7ysEe0VCUH).ConstructionRebarList;

	public ObservableCollection<FoundationMeshLayerSetting> OtherConstructionRebarList => ((FoundationSlabModel)J7ysEe0VCUH).OtherConstructionRebarList;

	public List<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return dAUsEwffvZ0;
		}
		[CompilerGenerated]
		private set
		{
			dAUsEwffvZ0 = value;
		}
	}

	public List<string> HookTypes
	{
		[CompilerGenerated]
		get
		{
			return F1dsEQyWqI7;
		}
		[CompilerGenerated]
		private set
		{
			F1dsEQyWqI7 = value;
		}
	}

	public Action RequestCloseWindow
	{
		[CompilerGenerated]
		get
		{
			return s5EsE6RlLVt;
		}
		[CompilerGenerated]
		set
		{
			s5EsE6RlLVt = value;
		}
	}

	public bool IsTopSettingsExpanded
	{
		get
		{
			return T9BsEXN2fox;
		}
		set
		{
			if (T9BsEXN2fox != value)
			{
				T9BsEXN2fox = value;
				OnPropertyChanged("IsTopSettingsExpanded");
				OnPropertyChanged("TopSettingsToggleText");
				DblsOJmAB08();
			}
		}
	}

	public string TopSettingsToggleText
	{
		get
		{
			if (IsTopSettingsExpanded)
			{
				return "Thu gọn thiết lập";
			}
			return "Mở rộng thiết lập";
		}
	}

	public string CurrentMode
	{
		get
		{
			return XkUsE07Ttgx;
		}
		set
		{
			if (!(XkUsE07Ttgx == value))
			{
				XkUsE07Ttgx = value;
				OnPropertyChanged("CurrentMode");
				DblsOJmAB08();
			}
		}
	}

	public bool IsGeneralTabSelected
	{
		get
		{
			if (IsTopSettingsExpanded)
			{
				return CurrentMode == "General";
			}
			return false;
		}
	}

	public bool IsMainRebarTabSelected
	{
		get
		{
			if (!IsTopSettingsExpanded)
			{
				return false;
			}
			if (!(CurrentMode == "MainRebar") && !(CurrentMode == "TopRebar"))
			{
				return CurrentMode == "BottomRebar";
			}
			return true;
		}
	}

	public bool IsReinforceTabSelected
	{
		get
		{
			if (IsTopSettingsExpanded)
			{
				if (!(CurrentMode == "Reinforce"))
				{
					return CurrentMode == "BottomReinforce";
				}
				return true;
			}
			return false;
		}
	}

	public bool IsConstructionTabSelected
	{
		get
		{
			if (IsTopSettingsExpanded)
			{
				if (CurrentMode == "Construction" || CurrentMode == "SideVertical" || CurrentMode == "SideHorizontal")
				{
					return true;
				}
				return CurrentMode == "OtherConstruction";
			}
			return false;
		}
	}

	public bool IsGeometryTabSelected => false;

	public bool IsCoreUpstandTabSelected => false;

	public bool IsTopRebarTabSelected
	{
		get
		{
			if (!(CurrentMode == "TopRebar"))
			{
				return IsMainRebarTabSelected;
			}
			return true;
		}
	}

	public bool IsBottomRebarTabSelected
	{
		get
		{
			if (!(CurrentMode == "BottomRebar"))
			{
				return IsMainRebarTabSelected;
			}
			return true;
		}
	}

	public bool IsBottomReinforceTabSelected
	{
		get
		{
			if (CurrentMode == "BottomReinforce")
			{
				return true;
			}
			return IsReinforceTabSelected;
		}
	}

	public bool IsSideVerticalTabSelected
	{
		get
		{
			if (!(CurrentMode == "SideVertical"))
			{
				if (IsConstructionTabSelected)
				{
					return ConstructionSubTab == "Side";
				}
				return false;
			}
			return true;
		}
	}

	public bool IsSideHorizontalTabSelected
	{
		get
		{
			if (!(CurrentMode == "SideHorizontal"))
			{
				if (!IsConstructionTabSelected)
				{
					return false;
				}
				return ConstructionSubTab == "Side";
			}
			return true;
		}
	}

	public bool IsOtherConstructionTabSelected
	{
		get
		{
			if (CurrentMode == "OtherConstruction")
			{
				return true;
			}
			if (!IsConstructionTabSelected)
			{
				return false;
			}
			return ConstructionSubTab == "ChairAndMiddle";
		}
	}

	public string ConstructionSubTab
	{
		get
		{
			return WccsE2pTJMS;
		}
		set
		{
			WccsE2pTJMS = value;
			OnPropertyChanged("ConstructionSubTab");
			OnPropertyChanged("IsSideSubTabSelected");
			OnPropertyChanged("IsChairAndMiddleSubTabSelected");
			DblsOJmAB08();
		}
	}

	public bool IsSideSubTabSelected => ConstructionSubTab == "Side";

	public bool IsChairAndMiddleSubTabSelected => ConstructionSubTab == "ChairAndMiddle";

	public bool IsCoreUpstandSubTabSelected => false;

	public bool IsFoundationListExpanded
	{
		get
		{
			return GtssEfHTieG;
		}
		set
		{
			if (GtssEfHTieG != value)
			{
				GtssEfHTieG = value;
				OnPropertyChanged("IsFoundationListExpanded");
			}
		}
	}

	public FoundationRebarSetting TopRebarX
	{
		get
		{
			ObservableCollection<FoundationRebarSetting> topRebarList = TopRebarList;
			object obj;
			if (topRebarList != null)
			{
				obj = topRebarList.FirstOrDefault((FoundationRebarSetting x) => x.Direction == "X");
				if (obj != null)
				{
					goto IL_0019;
				}
			}
			else
			{
				obj = null;
			}
			ObservableCollection<FoundationRebarSetting> topRebarList2 = TopRebarList;
			if (topRebarList2 != null)
			{
				obj = topRebarList2.ElementAtOrDefault(0);
				goto IL_0019;
			}
			return null;
			IL_0019:
			return (FoundationRebarSetting)obj;
		}
	}

	public FoundationRebarSetting TopRebarY
	{
		get
		{
			ObservableCollection<FoundationRebarSetting> topRebarList = TopRebarList;
			object obj;
			if (topRebarList == null)
			{
				obj = null;
			}
			else
			{
				obj = topRebarList.FirstOrDefault((FoundationRebarSetting x) => x.Direction == "Y");
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			ObservableCollection<FoundationRebarSetting> topRebarList2 = TopRebarList;
			if (topRebarList2 != null)
			{
				obj = topRebarList2.ElementAtOrDefault(1);
				goto IL_001b;
			}
			return null;
			IL_001b:
			return (FoundationRebarSetting)obj;
		}
	}

	public FoundationRebarSetting BottomRebarX
	{
		get
		{
			ObservableCollection<FoundationRebarSetting> bottomRebarList = BottomRebarList;
			object obj;
			if (bottomRebarList == null)
			{
				obj = null;
			}
			else
			{
				obj = bottomRebarList.FirstOrDefault((FoundationRebarSetting x) => x.Direction == "X");
				if (obj != null)
				{
					goto IL_0049;
				}
			}
			ObservableCollection<FoundationRebarSetting> bottomRebarList2 = BottomRebarList;
			if (bottomRebarList2 == null)
			{
				return null;
			}
			obj = bottomRebarList2.ElementAtOrDefault(0);
			goto IL_0049;
			IL_0049:
			return (FoundationRebarSetting)obj;
		}
	}

	public FoundationRebarSetting BottomRebarY
	{
		get
		{
			ObservableCollection<FoundationRebarSetting> bottomRebarList = BottomRebarList;
			object obj;
			if (bottomRebarList == null)
			{
				obj = null;
			}
			else
			{
				obj = bottomRebarList.FirstOrDefault((FoundationRebarSetting x) => x.Direction == "Y");
				if (obj != null)
				{
					goto IL_0047;
				}
			}
			ObservableCollection<FoundationRebarSetting> bottomRebarList2 = BottomRebarList;
			if (bottomRebarList2 == null)
			{
				return null;
			}
			obj = bottomRebarList2.ElementAtOrDefault(1);
			goto IL_0047;
			IL_0047:
			return (FoundationRebarSetting)obj;
		}
	}

	public FoundationReinforceZone BottomReinforceItem => BottomReinforceList?.FirstOrDefault();

	public FoundationRebarSetting SideVerticalX
	{
		get
		{
			ObservableCollection<FoundationRebarSetting> sideVerticalRebarList = SideVerticalRebarList;
			object obj;
			if (sideVerticalRebarList != null)
			{
				obj = sideVerticalRebarList.FirstOrDefault((FoundationRebarSetting x) => x.Direction == "X");
				if (obj != null)
				{
					goto IL_0030;
				}
			}
			else
			{
				obj = null;
			}
			ObservableCollection<FoundationRebarSetting> sideVerticalRebarList2 = SideVerticalRebarList;
			if (sideVerticalRebarList2 != null)
			{
				obj = sideVerticalRebarList2.ElementAtOrDefault(0);
				goto IL_0030;
			}
			return null;
			IL_0030:
			return (FoundationRebarSetting)obj;
		}
	}

	public FoundationRebarSetting SideVerticalY
	{
		get
		{
			ObservableCollection<FoundationRebarSetting> sideVerticalRebarList = SideVerticalRebarList;
			object obj;
			if (sideVerticalRebarList != null)
			{
				obj = sideVerticalRebarList.FirstOrDefault((FoundationRebarSetting x) => x.Direction == "Y");
				if (obj != null)
				{
					goto IL_0049;
				}
			}
			else
			{
				obj = null;
			}
			ObservableCollection<FoundationRebarSetting> sideVerticalRebarList2 = SideVerticalRebarList;
			if (sideVerticalRebarList2 == null)
			{
				return null;
			}
			obj = sideVerticalRebarList2.ElementAtOrDefault(1);
			goto IL_0049;
			IL_0049:
			return (FoundationRebarSetting)obj;
		}
	}

	public bool IsSideVerticalEnabled
	{
		get
		{
			if (SideVerticalRebarList != null)
			{
				return SideVerticalRebarList.Any((FoundationRebarSetting x) => x.IsEnabled);
			}
			return false;
		}
		set
		{
			if (SideVerticalRebarList == null)
			{
				return;
			}
			foreach (FoundationRebarSetting sideVerticalRebar in SideVerticalRebarList)
			{
				sideVerticalRebar.IsEnabled = value;
			}
			OnPropertyChanged("IsSideVerticalEnabled");
		}
	}

	public FoundationRebarSetting SideHorizontalItem => SideHorizontalRebarList?.FirstOrDefault();

	public string SideHorizontalWingLabel
	{
		get
		{
			if (SelectedFoundation != null && SelectedFoundation.HasSlopedChamferBottom)
			{
				return "SL Đai Cánh móng:";
			}
			return "Số lượng đai:";
		}
	}

	public bool IsSideHorizontalDeepVisible
	{
		get
		{
			if (SelectedFoundation != null)
			{
				return SelectedFoundation.HasSlopedChamferBottom;
			}
			return false;
		}
	}

	public FoundationChairSetting ConstructionItem => ConstructionRebarList?.FirstOrDefault();

	public FoundationMeshLayerSetting OtherConstructionItem => OtherConstructionRebarList?.FirstOrDefault();

	public FoundationTreeItem SelectedRow
	{
		get
		{
			return zwusEIiL99y;
		}
		set
		{
			if (zwusEIiL99y == value && (value == null || Xq5sEds10VO == value.Parent))
			{
				return;
			}
			zwusEIiL99y = value;
			OnPropertyChanged("SelectedRow");
			OnPropertyChanged("SelectedFoundationInfoText");
			if (value != null && value.Parent != null)
			{
				FoundationGroupModel foundationGroupModel2 = ((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups.FirstOrDefault((FoundationGroupModel g) => g.Foundations.Contains(value.Parent));
				if (foundationGroupModel2 != null && O9IsEySFUpH != foundationGroupModel2)
				{
					SelectedGroup = foundationGroupModel2;
				}
				if (Xq5sEds10VO != value.Parent)
				{
					SelectedFoundation = value.Parent;
				}
				OnPropertyChanged("SelectedFoundationInfoText");
			}
		}
	}

	public FoundationGroupModel SelectedGroup
	{
		get
		{
			return O9IsEySFUpH;
		}
		set
		{
			if (value != O9IsEySFUpH)
			{
				FoundationGroupModel o9IsEySFUpH = O9IsEySFUpH;
				O9IsEySFUpH = value;
				OnPropertyChanged("SelectedGroup");
				OnPropertyChanged("SelectedFoundationInfoText");
				if (value != null)
				{
					aWwsOcHj9gQ(value, o9IsEySFUpH);
					bcAs7yg93VU(value.CoreRebarSettings);
					OnPropertyChanged("CoreRebarSettings");
				}
			}
		}
	}

	public string SelectedFoundationInfoText
	{
		get
		{
			if (SelectedRow == null)
			{
				if (SelectedGroup != null)
				{
					FoundationItemModel foundationItemModel = SelectedGroup.Foundations?.FirstOrDefault();
					string text = (string.IsNullOrEmpty(foundationItemModel?.Mark) ? SelectedGroup.Name : foundationItemModel.Mark);
					string text2 = ((foundationItemModel != null) ? $"{foundationItemModel.Length:F0}x{foundationItemModel.Width:F0}x{foundationItemModel.Thickness:F0}" : null);
					if (string.IsNullOrEmpty(text2))
					{
						return text ?? "MD";
					}
					return text + " (" + text2 + " mm)";
				}
				return "MD";
			}
			FoundationItemModel parent = SelectedRow.Parent;
			string text3;
			if (string.IsNullOrEmpty(parent?.Mark))
			{
				text3 = ((!string.IsNullOrEmpty(SelectedRow.DisplayName)) ? SelectedRow.DisplayName : "MD");
			}
			else
			{
				text3 = parent.Mark;
			}
			string text4 = ((parent != null) ? $"{parent.Length:F0}x{parent.Width:F0}x{parent.Thickness:F0}" : SelectedRow.Section);
			if (!string.IsNullOrEmpty(text4))
			{
				return text3 + " (" + text4 + " mm)";
			}
			return text3 ?? "MD";
		}
	}

	public FoundationBulkRebarViewModel QuickLayoutVm
	{
		[CompilerGenerated]
		get
		{
			return OCpsESY1pdG;
		}
		[CompilerGenerated]
		private set
		{
			OCpsESY1pdG = value;
		}
	}

	public int SelectedLeftTabIndex
	{
		get
		{
			return Mw2sEWEQmnX;
		}
		set
		{
			if (Mw2sEWEQmnX != value)
			{
				Mw2sEWEQmnX = value;
				OnPropertyChanged("SelectedLeftTabIndex");
			}
		}
	}

	public ICommand ApplyQuickLayoutFromTabCommand
	{
		[CompilerGenerated]
		get
		{
			return oGBsE8l4CIB;
		}
		[CompilerGenerated]
		private set
		{
			oGBsE8l4CIB = value;
		}
	}

	public ICommand ToggleTopSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return s5ZsE57WFF0;
		}
		[CompilerGenerated]
		private set
		{
			s5ZsE57WFF0 = value;
		}
	}

	public ICommand SwitchToQuickLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return qKXsEuQL8Z1;
		}
		[CompilerGenerated]
		private set
		{
			qKXsEuQL8Z1 = value;
		}
	}

	public ICommand SwitchToListCommand
	{
		[CompilerGenerated]
		get
		{
			return BVjsE1Jsj92;
		}
		[CompilerGenerated]
		private set
		{
			BVjsE1Jsj92 = value;
		}
	}

	public ICommand SelectAllFoundationsCommand
	{
		[CompilerGenerated]
		get
		{
			return dyGsE7qVQHy;
		}
		[CompilerGenerated]
		private set
		{
			dyGsE7qVQHy = value;
		}
	}

	public ICommand UnselectAllFoundationsCommand
	{
		[CompilerGenerated]
		get
		{
			return W9vsEODZFC8;
		}
		[CompilerGenerated]
		private set
		{
			W9vsEODZFC8 = value;
		}
	}

	public int FoundationGroupCount => (((FoundationSlabModel)J7ysEe0VCUH)?.FoundationGroups?.Count).GetValueOrDefault();

	public ObservableCollection<FoundationTreeItem> FoundationListItems
	{
		[CompilerGenerated]
		get
		{
			return Op1sEa6PdTY;
		}
	}

	public ObservableCollection<FoundationTreeItem> PrimaryFoundationRows
	{
		[CompilerGenerated]
		get
		{
			return VE1sEKvZfyM;
		}
	}

	public string CheckedFoundationCountText
	{
		get
		{
			int count = PrimaryFoundationRows.Count;
			int value = Enumerable.Count(PrimaryFoundationRows, (FoundationTreeItem r) => r.IsSelected);
			return $"Đã chọn: {value}/{count} móng";
		}
	}

	public bool HasTopRebarColumn
	{
		get
		{
			return IBjsEEN1I61;
		}
		set
		{
			IBjsEEN1I61 = value;
			OnPropertyChanged("HasTopRebarColumn");
		}
	}

	public bool HasBottomRebarColumn
	{
		get
		{
			return XjisE4tx4KP;
		}
		set
		{
			XjisE4tx4KP = value;
			OnPropertyChanged("HasBottomRebarColumn");
		}
	}

	public bool HasReinforceColumn
	{
		get
		{
			return gtIsEou1KoS;
		}
		set
		{
			gtIsEou1KoS = value;
			OnPropertyChanged("HasReinforceColumn");
		}
	}

	public bool HasSideVerticalColumn
	{
		get
		{
			return O1osEkPUcxx;
		}
		set
		{
			O1osEkPUcxx = value;
			OnPropertyChanged("HasSideVerticalColumn");
		}
	}

	public bool HasSideHorizontalColumn
	{
		get
		{
			return G0QsEAEV6v5;
		}
		set
		{
			G0QsEAEV6v5 = value;
			OnPropertyChanged("HasSideHorizontalColumn");
		}
	}

	public bool HasConstructionColumn
	{
		get
		{
			return ORJsEFMF19p;
		}
		set
		{
			ORJsEFMF19p = value;
			OnPropertyChanged("HasConstructionColumn");
		}
	}

	public bool HasOtherConstructionColumn
	{
		get
		{
			return W4hsEY5kUqm;
		}
		set
		{
			W4hsEY5kUqm = value;
			OnPropertyChanged("HasOtherConstructionColumn");
		}
	}

	public FoundationItemModel SelectedFoundation
	{
		get
		{
			return (FoundationItemModel)Xq5sEds10VO;
		}
		set
		{
			try
			{
				if (Xq5sEds10VO != null)
				{
					((ObservableObject)Xq5sEds10VO).PropertyChanged -= C6es7BZOZs1;
				}
				Xq5sEds10VO = value;
				OnPropertyChanged("SelectedFoundation");
				if (Xq5sEds10VO != null)
				{
					((ObservableObject)Xq5sEds10VO).PropertyChanged += C6es7BZOZs1;
					((FoundationSlabModel)J7ysEe0VCUH).Partition = ((FoundationItemModel)Xq5sEds10VO).Mark;
					if (((FoundationItemModel)Xq5sEds10VO).FoundationElement != null)
					{
						ElementId levelId = ((FoundationItemModel)Xq5sEds10VO).FoundationElement.LevelId;
						if (levelId != ElementId.InvalidElementId && QsjsELA8JSh.GetElement(levelId) is Level level)
						{
							((FoundationSlabModel)J7ysEe0VCUH).Level = level.Name;
						}
					}
					kBos7vay1sL();
					if (!((FoundationItemModel)Xq5sEds10VO).HasCustomDirection)
					{
						((FoundationItemModel)Xq5sEds10VO).Bp0n2TKL1pN();
					}
					if (!((FoundationItemModel)Xq5sEds10VO).SectionCutsInitialized)
					{
						((FoundationItemModel)Xq5sEds10VO).nrin2cslol9(IgnoreWallAsColumnNeck);
					}
					HJ1s7QqcxO3((FoundationItemModel)Xq5sEds10VO);
				}
				OnPropertyChanged("SolidCandidates");
				OnPropertyChanged("HasMultipleSolids");
				OnPropertyChanged("SelectedSolidCandidate");
				OnPropertyChanged("DetectionInfo");
				OnPropertyChanged("CoreSolidCandidates");
				OnPropertyChanged("HasCoreSolidCandidates");
				OnPropertyChanged("SelectedCoreSolidCandidate");
				OnPropertyChanged("CoreDetectionInfo");
				Le9s5uikuE0();
				OnPropertyChanged("SelectedFoundationInfoText");
				OnPropertyChanged("SideHorizontalWingLabel");
				OnPropertyChanged("IsSideHorizontalDeepVisible");
				if (Xq5sEds10VO != null && (zwusEIiL99y == null || zwusEIiL99y.Parent != Xq5sEds10VO))
				{
					FoundationTreeItem foundationTreeItem = PrimaryFoundationRows.FirstOrDefault((FoundationTreeItem foundationTreeItem_1) => foundationTreeItem_1.Parent == Xq5sEds10VO);
					if (foundationTreeItem != null)
					{
						zwusEIiL99y = foundationTreeItem;
						OnPropertyChanged("SelectedRow");
						OnPropertyChanged("SelectedFoundationInfoText");
					}
				}
				G1Os7d8nVvP();
				k8JsOvnBgVM();
			}
			catch (Exception)
			{
			}
		}
	}

	public List<FoundationSolidInfo> SolidCandidates
	{
		get
		{
			FoundationItemModel selectedFoundation = SelectedFoundation;
			object obj;
			if (selectedFoundation != null)
			{
				obj = selectedFoundation.SolidCandidates;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<FoundationSolidInfo>();
			goto IL_001b;
			IL_001b:
			return (List<FoundationSolidInfo>)obj;
		}
	}

	public bool HasMultipleSolids => SolidCandidates.Count > 1;

	public string DetectionInfo
	{
		get
		{
			FoundationItemModel selectedFoundation = SelectedFoundation;
			if (selectedFoundation != null)
			{
				string text = selectedFoundation.DetectionInfo ?? "";
				int num = ((selectedFoundation.DetectedColumns != null) ? Enumerable.Count(selectedFoundation.DetectedColumns, (FoundationColumnNeck c) => c != null && !c.IsWall) : 0);
				int num2 = ((selectedFoundation.DetectedColumns != null) ? Enumerable.Count(selectedFoundation.DetectedColumns, (FoundationColumnNeck c) => c?.IsWall ?? false) : 0);
				if (num != 0 || num2 != 0)
				{
					string text2;
					if (IgnoreWallAsColumnNeck)
					{
						text2 = ((num2 <= 0) ? $"Cổ cột: {num} cột" : $"Cổ cột: {num} cột (đã bỏ qua {num2} tường/vách)");
					}
					else
					{
						text2 = ((num2 <= 0) ? $"Cổ cột: {num} cột" : $"Cổ cột: {num} cột + {num2} tường/vách");
					}
					if (!string.IsNullOrWhiteSpace(text))
					{
						return text + " | " + text2;
					}
					return text2;
				}
				return text;
			}
			return "";
		}
	}

	public FoundationStepAnchorSettings CoreRebarSettings => SelectedGroup?.CoreRebarSettings;

	public List<FoundationSolidInfo> CoreSolidCandidates
	{
		get
		{
			FoundationItemModel selectedFoundation = SelectedFoundation;
			object obj;
			if (selectedFoundation != null)
			{
				obj = selectedFoundation.CoreSolidCandidates;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<FoundationSolidInfo>();
			goto IL_001b;
			IL_001b:
			return (List<FoundationSolidInfo>)obj;
		}
	}

	public bool HasCoreSolidCandidates => CoreSolidCandidates.Count > 0;

	public string CoreDetectionInfo
	{
		get
		{
			FoundationItemModel selectedFoundation = SelectedFoundation;
			object obj;
			if (selectedFoundation != null)
			{
				obj = selectedFoundation.CoreDetectionInfo;
				if (obj != null)
				{
					goto IL_001e;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Chưa nhận diện được khối lõi giật cấp riêng.";
			goto IL_001e;
			IL_001e:
			return (string)obj;
		}
	}

	public FoundationSolidInfo SelectedCoreSolidCandidate
	{
		get
		{
			FoundationItemModel QtE3rPowxIR = SelectedFoundation;
			return QtE3rPowxIR?.CoreSolidCandidates?.FirstOrDefault((FoundationSolidInfo c) => c.Index == QtE3rPowxIR.SelectedCoreSolidIndex);
		}
		set
		{
			FoundationItemModel selectedFoundation = SelectedFoundation;
			if (selectedFoundation != null && value != null && value.Index != selectedFoundation.SelectedCoreSolidIndex)
			{
				FoundationSolidDetector.SoXiNB1R3Ie(selectedFoundation, value, bool_0: true);
				selectedFoundation.nrin2cslol9(IgnoreWallAsColumnNeck);
				OnPropertyChanged("SelectedCoreSolidCandidate");
				OnPropertyChanged("CoreDetectionInfo");
				k8JsOvnBgVM();
			}
		}
	}

	public FoundationSolidInfo SelectedSolidCandidate
	{
		get
		{
			FoundationItemModel jlA3rJdsLbG = SelectedFoundation;
			if (jlA3rJdsLbG?.SolidCandidates != null)
			{
				return jlA3rJdsLbG.SolidCandidates.FirstOrDefault((FoundationSolidInfo c) => c.Index == jlA3rJdsLbG.SelectedSolidIndex);
			}
			return null;
		}
		set
		{
			FoundationItemModel selectedFoundation = SelectedFoundation;
			if (selectedFoundation != null && value != null && value.Index != selectedFoundation.SelectedSolidIndex)
			{
				FoundationSolidDetector.Apply(selectedFoundation, value, isManual: true);
				CoreFoundationDetailingCommand.Rg2UPQd9OLj(QsjsELA8JSh, selectedFoundation);
				selectedFoundation.KZkn2NolGNf(IgnoreWallAsColumnNeck);
				selectedFoundation.nrin2cslol9(IgnoreWallAsColumnNeck);
				Le9s5uikuE0();
				OnPropertyChanged("SelectedFoundationInfoText");
				selectedFoundation.HasCustomDirection = false;
				selectedFoundation.SelectedEdgeIndex = -1;
				selectedFoundation.IsPerpendicular = false;
				selectedFoundation.Bp0n2TKL1pN();
				OnPropertyChanged("SelectedSolidCandidate");
				OnPropertyChanged("DetectionInfo");
				G1Os7d8nVvP();
				k8JsOvnBgVM();
			}
		}
	}

	public ICommand SelectModeCommand
	{
		[CompilerGenerated]
		get
		{
			return FqysEpWrwy8;
		}
	}

	public ICommand SelectConstructionSubTabCommand
	{
		[CompilerGenerated]
		get
		{
			return yeisEtM3DP6;
		}
	}

	public ICommand ToggleFoundationListCommand
	{
		[CompilerGenerated]
		get
		{
			return WmUsEz7iZKY;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return wEJs4VcWOK1;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return fUcs4nk46Ap;
		}
	}

	public ICommand RefreshCommand
	{
		[CompilerGenerated]
		get
		{
			return FNss4sZtDx4;
		}
	}

	public ICommand CopySettingsToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return V4Ls4HdvZkn;
		}
	}

	public ICommand DeleteSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return sFTs4Ul2y0g;
		}
	}

	public ICommand OpenQuickLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return zvfs4LV2209;
		}
	}

	public ICommand ShowFamilyGuideCommand
	{
		[CompilerGenerated]
		get
		{
			return EN3s4CsFpsU;
		}
	}

	internal bool SuppressAutoConfigLoad
	{
		[CompilerGenerated]
		get
		{
			return oGps4iaIUAN;
		}
		[CompilerGenerated]
		set
		{
			oGps4iaIUAN = value;
		}
	}

	public List<string> SideRebarDirections
	{
		[CompilerGenerated]
		get
		{
			return BKCs4mO6pB9;
		}
	}

	public event Action Canvas2DChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = ASHsaMlpxZl;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ASHsaMlpxZl, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = ASHsaMlpxZl;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ASHsaMlpxZl, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action Preview3DChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = olEsErxvwWt;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref olEsErxvwWt, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = olEsErxvwWt;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref olEsErxvwWt, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public (double, double) H7Js5GfCwKg(double double_16, double double_17)
	{
		double num = Math.Max(1E-06, PlanInteractionScale);
		double item = PlanInteractionOriginX + double_16 * num;
		double item2 = ((!PlanInteractionFlipY) ? (PlanInteractionOriginY + double_17 * num) : (PlanInteractionOriginY + PlanInteractionWidthPx - double_17 * num));
		return (item, item2);
	}

	public (double, double) Bn4s5hC6ic7(double double_16, double double_17)
	{
		double num = Math.Max(1E-06, PlanInteractionScale);
		double item = (double_16 - PlanInteractionOriginX) / num;
		double item2 = ((!PlanInteractionFlipY) ? ((double_17 - PlanInteractionOriginY) / num) : ((PlanInteractionOriginY + PlanInteractionWidthPx - double_17) / num));
		return (item, item2);
	}

	internal void Xxcs5waw2Jw(int int_4)
	{
		pXVs5QPjj6v(int_4);
	}

	private void pXVs5QPjj6v(int int_4)
	{
		bool flag = int_4 == 2;
		bool flag2 = int_4 == 3;
		if (aCRsaJFbeus == flag && eKNsaDnrbBf == flag2)
		{
			return;
		}
		aCRsaJFbeus = flag;
		eKNsaDnrbBf = flag2;
		if (int_4 != 2)
		{
			W2AsabbYe9c = "None";
			MsMsayX8Hkr = false;
			kcAs56DCTmR();
		}
		OnPropertyChanged("IsShopDrawingMode");
		OnPropertyChanged("IsScheduleManagerMode");
		OnPropertyChanged("IsPreviewLayoutMode");
		if (!flag2)
		{
			if (flag)
			{
				Y7SsuhtKKXb();
				k8JsOvnBgVM();
			}
			else
			{
				k8JsOvnBgVM();
			}
		}
		else
		{
			vlis7U4kmgi(bool_41: false);
		}
	}

	private void kcAs56DCTmR()
	{
		OnPropertyChanged("IsShopLayoutDragMode");
		OnPropertyChanged("IsShopSectionEditMode");
		OnPropertyChanged("IsShopPickRegionMode");
	}

	private void FJus5r7VxH5()
	{
		if (MsMsayX8Hkr)
		{
			MsMsayX8Hkr = false;
			OnPropertyChanged("IsPickingTitleBlockRegion");
			OnPropertyChanged("PickTitleBlockRegionButtonText");
		}
	}

	private void aMps5X4rHIG(string string_20)
	{
		string text = string_20 ?? "None";
		if (!(W2AsabbYe9c == text))
		{
			W2AsabbYe9c = text;
			OnPropertyChanged("ActiveSectionCutPickTarget");
			OnPropertyChanged("IsSectionCutPickModeActive");
			OnPropertyChanged("IsPickingSectionX");
			OnPropertyChanged("IsPickingSectionY");
			OnPropertyChanged("IsDraggingFarClipMode");
			OnPropertyChanged("IsSectionEditMode");
			OnPropertyChanged("SectionEditModeButtonText");
		}
	}

	private void vv9s50v1kec()
	{
		if (W2AsabbYe9c != "None")
		{
			FJus5r7VxH5();
			if (!IsShopDrawingMode)
			{
				pXVs5QPjj6v(2);
			}
		}
		kcAs56DCTmR();
	}

	private void E6ws52Ug3tb(string string_20)
	{
		if (!string.Equals(string_20, "Section", StringComparison.OrdinalIgnoreCase))
		{
			if (!string.Equals(string_20, "Region", StringComparison.OrdinalIgnoreCase))
			{
				FJus5r7VxH5();
				aMps5X4rHIG("None");
			}
			else
			{
				aMps5X4rHIG("None");
				if (!MsMsayX8Hkr)
				{
					MsMsayX8Hkr = true;
					OnPropertyChanged("IsPickingTitleBlockRegion");
					OnPropertyChanged("PickTitleBlockRegionButtonText");
				}
			}
		}
		else
		{
			FJus5r7VxH5();
			if (string.IsNullOrEmpty(W2AsabbYe9c) || W2AsabbYe9c == "None")
			{
				aMps5X4rHIG("FarClip");
			}
		}
		kcAs56DCTmR();
		if (IsShopDrawingMode)
		{
			k8JsOvnBgVM();
		}
		else
		{
			pXVs5QPjj6v(2);
		}
	}

	public void HUes5fw5Hxk(double double_16, double double_17, double double_18, double double_19)
	{
		TitleBlockMetrics selectedRevitTitleBlock = SelectedRevitTitleBlock;
		if (selectedRevitTitleBlock != null)
		{
			double num = Math.Max(10.0, TitleBlockCanvasRightPx - TitleBlockCanvasLeftPx);
			double num2 = Math.Max(10.0, TitleBlockCanvasBottomPx - TitleBlockCanvasTopPx);
			double val = (Math.Min(double_16, double_18) - TitleBlockCanvasLeftPx) / num;
			double val2 = (Math.Max(double_16, double_18) - TitleBlockCanvasLeftPx) / num;
			double val3 = (TitleBlockCanvasBottomPx - Math.Max(double_17, double_19)) / num2;
			double val4 = (TitleBlockCanvasBottomPx - Math.Min(double_17, double_19)) / num2;
			val = Math.Max(0.01, Math.Min(0.95, val));
			val2 = Math.Max(val + 0.08, Math.Min(0.99, val2));
			val3 = Math.Max(0.01, Math.Min(0.95, val3));
			val4 = Math.Max(val3 + 0.08, Math.Min(0.99, val4));
			selectedRevitTitleBlock.InnerMinXRatio = Math.Round(val, 4);
			selectedRevitTitleBlock.InnerMaxXRatio = Math.Round(val2, 4);
			selectedRevitTitleBlock.InnerMinYRatio = Math.Round(val3, 4);
			selectedRevitTitleBlock.InnerMaxYRatio = Math.Round(val4, 4);
			selectedRevitTitleBlock.InnerWidthMm = Math.Round(selectedRevitTitleBlock.WidthMm * (selectedRevitTitleBlock.InnerMaxXRatio - selectedRevitTitleBlock.InnerMinXRatio), 0);
			selectedRevitTitleBlock.InnerHeightMm = Math.Round(selectedRevitTitleBlock.HeightMm * (selectedRevitTitleBlock.InnerMaxYRatio - selectedRevitTitleBlock.InnerMinYRatio), 0);
			selectedRevitTitleBlock.HasCustomPickedRegion = true;
			IsPickingTitleBlockRegion = false;
			k8JsOvnBgVM();
		}
	}

	public double lt5s5Ilgkc2(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		if (UcHsaYdLDbK < 50.0)
		{
			FoundationPileInfo fOEVEYnyFc7vCOFX9XH5 = efj1Pjn2Mp6NNsuaeNp6_0?.DetectedPiles?.FirstOrDefault();
			if (fOEVEYnyFc7vCOFX9XH5 == null || !(fOEVEYnyFc7vCOFX9XH5.EmbedmentMm >= 80.0))
			{
				return 100.0;
			}
			return Math.Round(fOEVEYnyFc7vCOFX9XH5.EmbedmentMm, 0);
		}
		return UcHsaYdLDbK;
	}

	public double Hvhs5yKYbLl(FoundationRebarSetting foundationRebarSetting_0, double double_16, double double_17, double double_18, double double_19, bool bool_41)
	{
		double num = (bool_41 ? Math.Max(double_18, double_19 + 10.0) : double_18);
		double num2 = Math.Max(100.0, Math.Round(double_16 - double_17 - num, 0));
		double num3 = Math.Max(100.0, Math.Round(double_16 - double_17 - double_18, 0));
		if (foundationRebarSetting_0 == null)
		{
			return num2;
		}
		if (!foundationRebarSetting_0.BendEnabled && Math.Abs(foundationRebarSetting_0.BendLength - 100.0) >= 1.0)
		{
			return 0.0;
		}
		double num4 = Math.Round(foundationRebarSetting_0.BendLength, 0);
		if (!(num4 <= 0.0) && !(Math.Abs(num4 - 100.0) < 1.0) && (!bool_41 || Math.Abs(num4 - num3) >= 1.0))
		{
			return Math.Max(50.0, Math.Min(num2, num4));
		}
		return num2;
	}

	public void DIDs5SsE4KP()
	{
		string revitPlanBottomConfigName = RevitPlanBottomConfigName;
		string revitPlanTopConfigName = RevitPlanTopConfigName;
		string revitSectionConfigName = RevitSectionConfigName;
		AvailableMbConfigs.Clear();
		foreach (string item in NYUs5peuFhv("MbCtMongCoc"))
		{
			AvailableMbConfigs.Add(item);
		}
		AvailableMcnConfigs.Clear();
		foreach (string item2 in NYUs5peuFhv("McnMongCoc"))
		{
			AvailableMcnConfigs.Add(item2);
		}
		if (AvailableMbConfigs.Count <= 0 || AvailableMbConfigs.Contains(revitPlanBottomConfigName))
		{
			OnPropertyChanged("RevitPlanBottomConfigName");
		}
		else
		{
			RevitPlanBottomConfigName = AvailableMbConfigs[0];
		}
		if (AvailableMbConfigs.Count > 0 && !AvailableMbConfigs.Contains(revitPlanTopConfigName))
		{
			RevitPlanTopConfigName = AvailableMbConfigs[0];
		}
		else
		{
			OnPropertyChanged("RevitPlanTopConfigName");
		}
		if (AvailableMcnConfigs.Count <= 0 || AvailableMcnConfigs.Contains(revitSectionConfigName))
		{
			OnPropertyChanged("RevitSectionConfigName");
		}
		else
		{
			RevitSectionConfigName = AvailableMcnConfigs[0];
		}
	}

	private void PTEs5Wkyv2a()
	{
		ToggleShopDrawingModeCommand = new BeamRelayCommand((object object_6) =>
		{
			if (object_6 is string a)
			{
				if (string.Equals(a, "Schedule", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Step3", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "3", StringComparison.OrdinalIgnoreCase))
				{
					pXVs5QPjj6v(3);
				}
				else if (string.Equals(a, "Shop", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Step2", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "2", StringComparison.OrdinalIgnoreCase))
				{
					pXVs5QPjj6v(2);
				}
				else
				{
					pXVs5QPjj6v(1);
				}
			}
			else
			{
				pXVs5QPjj6v((IsShopDrawingMode || IsScheduleManagerMode) ? 1 : 2);
			}
		});
		FlipSectionLookXCommand = new BeamRelayCommand((object object_6) =>
		{
			if (SelectedFoundation != null)
			{
				SelectedFoundation.SectionLookSignX = -SelectedFoundation.SectionLookSignX;
				OnPropertyChanged("SectionLookXText");
				k8JsOvnBgVM();
			}
		});
		FlipSectionLookYCommand = new BeamRelayCommand((object object_6) =>
		{
			if (SelectedFoundation != null)
			{
				SelectedFoundation.SectionLookSignY = -SelectedFoundation.SectionLookSignY;
				OnPropertyChanged("SectionLookYText");
				k8JsOvnBgVM();
			}
		});
		CenterSectionCutsCommand = new BeamRelayCommand((object object_6) =>
		{
			if (SelectedFoundation != null)
			{
				SelectedFoundation.nrin2cslol9(IgnoreWallAsColumnNeck);
				ActiveSectionCutPickTarget = "None";
				Le9s5uikuE0();
				k8JsOvnBgVM();
			}
		});
		TogglePickSectionXCommand = new BeamRelayCommand((object object_6) =>
		{
			ActiveSectionCutPickTarget = ((!(ActiveSectionCutPickTarget == "MC1")) ? "MC1" : "None");
		});
		TogglePickSectionYCommand = new BeamRelayCommand((object object_6) =>
		{
			ActiveSectionCutPickTarget = ((!(ActiveSectionCutPickTarget == "MC2")) ? "MC2" : "None");
		});
		ToggleDragFarClipCommand = new BeamRelayCommand((object object_6) =>
		{
			ActiveSectionCutPickTarget = ((!(ActiveSectionCutPickTarget == "FarClip")) ? "FarClip" : "None");
		});
		ToggleSectionEditModeCommand = new BeamRelayCommand((object object_6) =>
		{
			ActiveSectionCutPickTarget = ((!IsSectionCutPickModeActive) ? "FarClip" : "None");
		});
		ApplyParametersCommand = new BeamRelayCommand((object object_6) =>
		{
			HasPendingParameterChanges = false;
			G1Os7d8nVvP();
			Y7SsuhtKKXb();
			k8JsOvnBgVM();
		});
		DeleteRebarTemplateCommand = new BeamRelayCommand((object object_6) =>
		{
			dyts1uAeqAf();
		});
		PickTitleBlockRegionCommand = new BeamRelayCommand((object object_6) =>
		{
			IsPickingTitleBlockRegion = !IsPickingTitleBlockRegion;
		});
		ResetTitleBlockRegionCommand = new BeamRelayCommand((object object_6) =>
		{
			IsPickingTitleBlockRegion = false;
			TitleBlockMetrics selectedRevitTitleBlock = SelectedRevitTitleBlock;
			if (selectedRevitTitleBlock != null)
			{
				selectedRevitTitleBlock.InnerMinXRatio = selectedRevitTitleBlock.DefaultInnerMinXRatio;
				selectedRevitTitleBlock.InnerMinYRatio = selectedRevitTitleBlock.DefaultInnerMinYRatio;
				selectedRevitTitleBlock.InnerMaxXRatio = selectedRevitTitleBlock.DefaultInnerMaxXRatio;
				selectedRevitTitleBlock.InnerMaxYRatio = selectedRevitTitleBlock.DefaultInnerMaxYRatio;
				selectedRevitTitleBlock.InnerWidthMm = Math.Round(selectedRevitTitleBlock.WidthMm * (selectedRevitTitleBlock.InnerMaxXRatio - selectedRevitTitleBlock.InnerMinXRatio), 0);
				selectedRevitTitleBlock.InnerHeightMm = Math.Round(selectedRevitTitleBlock.HeightMm * (selectedRevitTitleBlock.InnerMaxYRatio - selectedRevitTitleBlock.InnerMinYRatio), 0);
				selectedRevitTitleBlock.HasCustomPickedRegion = false;
			}
			k8JsOvnBgVM();
		});
		CreateRevitViewsAndSheetCommand = new BeamRelayCommand((object object_6) =>
		{
			EKYs1cXCtOp();
		});
		ExportFoundationDwgCommand = new BeamRelayCommand((object object_6) =>
		{
			X7Ys1yTBKUk();
		});
		OpenDrawingSettingsDialogCommand = new BeamRelayCommand((object object_6) =>
		{
			plYsuHeeool();
		});
		OpenRevitPlanDetailSettingsCommand = new BeamRelayCommand((object object_6) =>
		{
			mxQs5zWYrHY();
		});
		OpenRevitSectionDetailSettingsCommand = new BeamRelayCommand((object object_6) =>
		{
			j6qsuVBX4AO();
		});
		SaveTemplatePresetCommand = new BeamRelayCommand((object object_6) =>
		{
			ghMsui5lhsu();
		});
		LoadTemplatePresetCommand = new BeamRelayCommand((object object_6) =>
		{
			EW8sueYEtxE();
		});
		ExportTemplateJsonCommand = new BeamRelayCommand((object object_6) =>
		{
			VD4sulxKxkh();
		});
		ImportTemplateJsonCommand = new BeamRelayCommand((object object_6) =>
		{
			DhWsuMSC7BJ();
		});
		OpenMbCtWindowDirectCommand = new BeamRelayCommand((object object_6) =>
		{
			OMFsunHgBn1();
		});
		OpenMcnWindowDirectCommand = new BeamRelayCommand((object object_6) =>
		{
			d17susOh8nh();
		});
		ExportFoundationDraftingSheetCommand = new BeamRelayCommand((object object_6) =>
		{
			t2Es7Mv5OTq(bool_41: false);
		});
		ExportAllFoundationsDraftingSheetCommand = new BeamRelayCommand((object object_6) =>
		{
			t2Es7Mv5OTq(bool_41: true);
		});
		CreateFoundationDraftingViewOnlyCommand = new BeamRelayCommand((object object_6) =>
		{
			ejcs7ePcVoc();
		});
		SwitchToStep1Command = new BeamRelayCommand((object object_6) =>
		{
			pXVs5QPjj6v(1);
		});
		SwitchToStep2Command = new BeamRelayCommand((object object_6) =>
		{
			pXVs5QPjj6v(2);
		});
		SwitchToStep3Command = new BeamRelayCommand((object object_6) =>
		{
			pXVs5QPjj6v(3);
		});
		ApplyCurrentSettingsToCheckedCommand = new BeamRelayCommand((object object_6) =>
		{
			M9Csuvpm6Xr();
		});
		SetShopLayoutDragModeCommand = new BeamRelayCommand((object object_6) =>
		{
			E6ws52Ug3tb("Drag");
		});
		SetShopSectionEditModeCommand = new BeamRelayCommand((object object_6) =>
		{
			E6ws52Ug3tb("Section");
		});
		SetShopPickRegionModeCommand = new BeamRelayCommand((object object_6) =>
		{
			E6ws52Ug3tb("Region");
		});
		OpenMbCtSettingsCommand = new BeamRelayCommand((object object_6) =>
		{
			OMFsunHgBn1();
		});
		OpenMcnSettingsCommand = new BeamRelayCommand((object object_6) =>
		{
			d17susOh8nh();
		});
		RefreshRevitDetailConfigListsCommand = new BeamRelayCommand((object object_6) =>
		{
			DIDs5SsE4KP();
		});
		if (!ikWsKa88QG4)
		{
			WMUs5FFHoq5();
		}
		if (OeTsagCuiy8 && ((FoundationSlabModel)J7ysEe0VCUH)?.FoundationList != null)
		{
			foreach (FoundationItemModel foundation in ((FoundationSlabModel)J7ysEe0VCUH).FoundationList)
			{
				if (foundation != null)
				{
					foundation.KZkn2NolGNf(bool_8: true);
					if (foundation.DetectedColumns != null && foundation.DetectedColumns.Any((FoundationColumnNeck c) => c?.IsWall ?? false))
					{
						foundation.nrin2cslol9(bool_8: true);
					}
				}
			}
		}
		DIDs5SsE4KP();
		SOjs7sWCTxA();
		JKZs51hkjrY();
		enqs57Jq27h();
		qFUsuCnuvax();
	}

	private Window PSXs58KWDjC()
	{
		System.Windows.Application current = System.Windows.Application.Current;
		object obj;
		if (current == null)
		{
			obj = null;
		}
		else
		{
			obj = current.Windows.OfType<FoundationSlabDetailingWindow>().FirstOrDefault((FoundationSlabDetailingWindow w) => w.IsVisible && w.IsLoaded);
			if (obj != null)
			{
				goto IL_007d;
			}
		}
		System.Windows.Application current2 = System.Windows.Application.Current;
		if (current2 == null)
		{
			return null;
		}
		obj = current2.Windows.OfType<Window>().FirstOrDefault((Window w) => w.IsActive && w.IsLoaded);
		goto IL_007d;
		IL_007d:
		return (Window)obj;
	}

	private void xkTs55o7cxx(Window window_0)
	{
		if (window_0 != null)
		{
			Window window = PSXs58KWDjC();
			if (window == null || window == window_0)
			{
				window_0.Topmost = true;
				window_0.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			}
			else
			{
				window_0.Owner = window;
				window_0.Topmost = window.Topmost;
				window_0.WindowStartupLocation = WindowStartupLocation.CenterOwner;
			}
		}
	}

	public void Le9s5uikuE0()
	{
		OnPropertyChanged("EnableSectionCutX");
		OnPropertyChanged("EnableSectionCutY");
		OnPropertyChanged("SectionCutUMm");
		OnPropertyChanged("SectionCutVMm");
		OnPropertyChanged("SectionCutXMm");
		OnPropertyChanged("SectionCutYMm");
		OnPropertyChanged("SectionFarClipXMm");
		OnPropertyChanged("SectionFarClipYMm");
		OnPropertyChanged("SectionLookXText");
		OnPropertyChanged("SectionLookYText");
		OnPropertyChanged("LeanConcreteThicknessMm");
		OnPropertyChanged("TopElevationMeters");
		Y7SsuhtKKXb();
	}

	private void JKZs51hkjrY()
	{
		AvailableSheets.Clear();
		FoundationSheetOption foundationSheetOption = new FoundationSheetOption
		{
			IsCreateNew = true
		};
		AvailableSheets.Add(foundationSheetOption);
		SelectedSheetOption = foundationSheetOption;
		if (QsjsELA8JSh == null)
		{
			return;
		}
		try
		{
			foreach (ViewSheet item in (from ViewSheet s in new FilteredElementCollector(QsjsELA8JSh).OfClass(typeof(ViewSheet))
				where !s.IsPlaceholder
				orderby s.SheetNumber
				select s).ToList())
			{
				AvailableSheets.Add(new FoundationSheetOption
				{
					SheetId = item.Id,
					SheetNumber = item.SheetNumber,
					SheetName = item.Name,
					IsCreateNew = false
				});
			}
		}
		catch
		{
		}
	}

	private void enqs57Jq27h()
	{
		AvailableRevitTitleBlocks.Clear();
		if (QsjsELA8JSh == null)
		{
			return;
		}
		try
		{
			List<FamilyInstance> list = new FilteredElementCollector(QsjsELA8JSh).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().OfType<FamilyInstance>()
				.ToList();
			List<FamilySymbol> list2 = (from x in new FilteredElementCollector(QsjsELA8JSh).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().OfType<FamilySymbol>()
				orderby x.FamilyName, x.Name
				select x).ToList();
			Dictionary<long, FamilyInstance> dictionary = new Dictionary<long, FamilyInstance>();
			foreach (FamilyInstance item in list)
			{
				long key = item.GetTypeId().bqynAg4Pog4();
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = item;
				}
			}
			foreach (FamilySymbol item2 in list2)
			{
				TitleBlockMetrics titleBlockMetrics2 = new TitleBlockMetrics
				{
					SymbolId = item2.Id,
					FamilyName = (item2.FamilyName ?? ""),
					TypeName = (item2.Name ?? "")
				};
				pIWs5A9aK7l(item2, titleBlockMetrics2);
				if (dictionary.TryGetValue(item2.Id.bqynAg4Pog4(), out var value))
				{
					JcLs5O0WsVA(value, titleBlockMetrics2);
				}
				if (TitleBlockMetricsCache.rmRs0srgtU6(titleBlockMetrics2))
				{
					titleBlockMetrics2.IsMetricsMeasured = true;
				}
				AvailableRevitTitleBlocks.Add(titleBlockMetrics2);
			}
			LStsK7OoMka = true;
			try
			{
				SelectedRevitTitleBlock = AvailableRevitTitleBlocks.FirstOrDefault((TitleBlockMetrics x) => x.DisplayName.IndexOf("A3", StringComparison.OrdinalIgnoreCase) >= 0) ?? AvailableRevitTitleBlocks.FirstOrDefault();
			}
			finally
			{
				LStsK7OoMka = false;
			}
			fCis5qDW3Vj(SelectedRevitTitleBlock);
			try
			{
				jflsK1D1qsB = new FoundationSlabDetailingHandler();
				SD5sKuqYZeQ = ExternalEvent.Create(jflsK1D1qsB);
			}
			catch
			{
				SD5sKuqYZeQ = null;
			}
		}
		catch
		{
		}
	}

	private static void JcLs5O0WsVA(Element element_0, TitleBlockMetrics titleBlockMetrics_1)
	{
		try
		{
			double num = element_0.get_Parameter(BuiltInParameter.SHEET_WIDTH)?.AsDouble() ?? 0.0;
			double num2 = element_0.get_Parameter(BuiltInParameter.SHEET_HEIGHT)?.AsDouble() ?? 0.0;
			if (num > 0.0001 && !(num2 <= 0.0001))
			{
				titleBlockMetrics_1.WidthMm = Math.Round(num * 304.8, 0);
				titleBlockMetrics_1.HeightMm = Math.Round(num2 * 304.8, 0);
				titleBlockMetrics_1.InnerWidthMm = Math.Round(titleBlockMetrics_1.WidthMm * (titleBlockMetrics_1.InnerMaxXRatio - titleBlockMetrics_1.InnerMinXRatio), 0);
				titleBlockMetrics_1.InnerHeightMm = Math.Round(titleBlockMetrics_1.HeightMm * (titleBlockMetrics_1.InnerMaxYRatio - titleBlockMetrics_1.InnerMinYRatio), 0);
			}
		}
		catch
		{
		}
	}

	private void fCis5qDW3Vj(TitleBlockMetrics titleBlockMetrics_1)
	{
		if (titleBlockMetrics_1 == null || titleBlockMetrics_1.IsMetricsMeasured || QsjsELA8JSh == null)
		{
			return;
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			FamilySymbol zAX30HBuT5F = QsjsELA8JSh.GetElement(titleBlockMetrics_1.SymbolId) as FamilySymbol;
			if (zAX30HBuT5F == null)
			{
				return;
			}
			FamilyInstance familyInstance = new FilteredElementCollector(QsjsELA8JSh).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().OfType<FamilyInstance>()
				.FirstOrDefault((FamilyInstance x) => x.GetTypeId() == zAX30HBuT5F.Id);
			if (familyInstance != null)
			{
				b4ss5aVbNnf(familyInstance, titleBlockMetrics_1);
			}
			if (titleBlockMetrics_1.PreviewLinesMm.Count == 0 && zAX30HBuT5F.Family != null)
			{
				Ln6s54VrtHC(titleBlockMetrics_1, ACjs5EowfYZ(zAX30HBuT5F.Family));
			}
			if (titleBlockMetrics_1.PreviewLinesMm.Count == 0 && !QsjsELA8JSh.IsReadOnly && !QsjsELA8JSh.IsModifiable)
			{
				try
				{
					using TransactionGroup transactionGroup = new TransactionGroup(QsjsELA8JSh, "HT Measure TitleBlock");
					transactionGroup.Start();
					try
					{
						using Transaction transaction = new Transaction(QsjsELA8JSh, "HT Temp TitleBlock Sheet");
						transaction.Start();
						if (!zAX30HBuT5F.IsActive)
						{
							zAX30HBuT5F.Activate();
						}
						ViewSheet viewSheet = ViewSheet.Create(QsjsELA8JSh, zAX30HBuT5F.Id);
						QsjsELA8JSh.Regenerate();
						FamilyInstance familyInstance2 = new FilteredElementCollector(QsjsELA8JSh, viewSheet.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().OfType<FamilyInstance>()
							.FirstOrDefault();
						if (familyInstance2 != null)
						{
							b4ss5aVbNnf(familyInstance2, titleBlockMetrics_1);
						}
						transaction.RollBack();
					}
					finally
					{
						try
						{
							transactionGroup.RollBack();
						}
						catch
						{
						}
					}
				}
				catch (Exception)
				{
				}
			}
			titleBlockMetrics_1.IsMetricsMeasured = true;
			TitleBlockMetricsCache.Store(titleBlockMetrics_1);
			titleBlockMetrics_1.Nlxs8D2MhLs();
		}
		catch
		{
		}
		finally
		{
			FoundationPerfLogger.Mark($"    Do khung ten '{titleBlockMetrics_1.DisplayName}': {stopwatch.ElapsedMilliseconds} ms");
		}
	}

	private void gp7s5gsM7bM(TitleBlockMetrics titleBlockMetrics_1)
	{
		if (titleBlockMetrics_1 == null || titleBlockMetrics_1.IsMetricsMeasured || LStsK7OoMka || SD5sKuqYZeQ == null || jflsK1D1qsB == null)
		{
			return;
		}
		jflsK1D1qsB.pYdH7eG91JX((UIApplication app) =>
		{
			fCis5qDW3Vj(titleBlockMetrics_1);
			if (titleBlockMetrics_1 == SelectedRevitTitleBlock)
			{
				k8JsOvnBgVM();
			}
		});
		SD5sKuqYZeQ.Raise();
	}

	private void b4ss5aVbNnf(FamilyInstance familyInstance_0, TitleBlockMetrics titleBlockMetrics_1)
	{
		try
		{
			Autodesk.Revit.DB.View view = QsjsELA8JSh.GetElement(familyInstance_0.OwnerViewId) as Autodesk.Revit.DB.View;
			double num = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.SHEET_WIDTH)?.AsDouble() ?? 0.0;
			double num2 = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.SHEET_HEIGHT)?.AsDouble() ?? 0.0;
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(view);
			if (!(num > 0.0001) && boundingBoxXYZ != null)
			{
				num = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
			}
			if (!(num2 > 0.0001) && boundingBoxXYZ != null)
			{
				num2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
			}
			if (!(num > 0.0001) || !(num2 > 0.0001))
			{
				return;
			}
			titleBlockMetrics_1.WidthMm = Math.Round(num * 304.8, 0);
			titleBlockMetrics_1.HeightMm = Math.Round(num2 * 304.8, 0);
			bool flag = titleBlockMetrics_1.WidthMm >= titleBlockMetrics_1.HeightMm;
			double value = 0.045;
			double value2 = 0.145;
			double value3 = ((!flag) ? 0.955 : 0.835);
			double value4 = 0.955;
			titleBlockMetrics_1.PreviewLinesMm.Clear();
			try
			{
				List<(double, double, double, double)> list = new List<(double, double, double, double)>();
				using (Options options = new Options())
				{
					if (view != null)
					{
						options.View = view;
					}
					dZWs5kr5dJR(((Element)familyInstance_0).get_Geometry(options), 0.0, 0.0, list);
				}
				if (list.Count == 0)
				{
					using Options options2 = new Options();
					dZWs5kr5dJR(((Element)familyInstance_0).get_Geometry(options2), 0.0, 0.0, list);
				}
				double num3;
				double num4;
				if (boundingBoxXYZ == null)
				{
					if (list.Count <= 0)
					{
						num3 = 0.0;
						num4 = 0.0;
					}
					else
					{
						num3 = list.Min(((double X1, double Y1, double X2, double Y2) l) => Math.Min(l.X1, l.X2));
						num4 = list.Min(((double X1, double Y1, double X2, double Y2) l) => Math.Min(l.Y1, l.Y2));
					}
				}
				else
				{
					num3 = boundingBoxXYZ.Min.X * 304.8;
					num4 = boundingBoxXYZ.Min.Y * 304.8;
				}
				foreach (var item in list)
				{
					titleBlockMetrics_1.PreviewLinesMm.Add((item.Item1 - num3, item.Item2 - num4, item.Item3 - num3, item.Item4 - num4));
				}
				kDGs5oNACNf($"{titleBlockMetrics_1.FamilyName}:{titleBlockMetrics_1.TypeName} W={titleBlockMetrics_1.WidthMm} H={titleBlockMetrics_1.HeightMm} bb={boundingBoxXYZ != null} lines={titleBlockMetrics_1.PreviewLinesMm.Count}");
				if (titleBlockMetrics_1.PreviewLinesMm.Count > 0)
				{
					(double, double, double, double)? tuple = TxBs5KQabIh(titleBlockMetrics_1.PreviewLinesMm, Math.Max(100.0, titleBlockMetrics_1.WidthMm), Math.Max(100.0, titleBlockMetrics_1.HeightMm));
					if (tuple.HasValue)
					{
						value = tuple.Value.Item1;
						value2 = tuple.Value.Item2;
						value3 = tuple.Value.Item3;
						value4 = tuple.Value.Item4;
					}
					kDGs5oNACNf("  region=" + ((!tuple.HasValue) ? "KHONG NHAN DIEN DUOC" : $"{tuple.Value.Item1:F3},{tuple.Value.Item2:F3},{tuple.Value.Item3:F3},{tuple.Value.Item4:F3}"));
				}
			}
			catch
			{
			}
			titleBlockMetrics_1.DefaultInnerMinXRatio = Math.Round(value, 4);
			titleBlockMetrics_1.DefaultInnerMinYRatio = Math.Round(value2, 4);
			titleBlockMetrics_1.DefaultInnerMaxXRatio = Math.Round(value3, 4);
			titleBlockMetrics_1.DefaultInnerMaxYRatio = Math.Round(value4, 4);
			titleBlockMetrics_1.InnerMinXRatio = titleBlockMetrics_1.DefaultInnerMinXRatio;
			titleBlockMetrics_1.InnerMinYRatio = titleBlockMetrics_1.DefaultInnerMinYRatio;
			titleBlockMetrics_1.InnerMaxXRatio = titleBlockMetrics_1.DefaultInnerMaxXRatio;
			titleBlockMetrics_1.InnerMaxYRatio = titleBlockMetrics_1.DefaultInnerMaxYRatio;
			titleBlockMetrics_1.InnerWidthMm = Math.Round(titleBlockMetrics_1.WidthMm * (titleBlockMetrics_1.InnerMaxXRatio - titleBlockMetrics_1.InnerMinXRatio), 0);
			titleBlockMetrics_1.InnerHeightMm = Math.Round(titleBlockMetrics_1.HeightMm * (titleBlockMetrics_1.InnerMaxYRatio - titleBlockMetrics_1.InnerMinYRatio), 0);
		}
		catch
		{
		}
	}

	private static (double, double, double, double)? TxBs5KQabIh(List<(double, double, double, double)> list_7, double double_16, double double_17)
	{
		_003C_003Ec__DisplayClass496_0 CS_0024_003C_003E8__locals65 = new _003C_003Ec__DisplayClass496_0();
		CS_0024_003C_003E8__locals65.CvV30jyi1lE = double_17;
		CS_0024_003C_003E8__locals65.ud830N3AkiE = double_16;
		CS_0024_003C_003E8__locals65.HQ730cOwTta = list_7;
		if (CS_0024_003C_003E8__locals65.HQ730cOwTta == null || CS_0024_003C_003E8__locals65.HQ730cOwTta.Count == 0 || CS_0024_003C_003E8__locals65.ud830N3AkiE <= 0.0 || !(CS_0024_003C_003E8__locals65.CvV30jyi1lE > 0.0))
		{
			return null;
		}
		List<(double, double, double)> source = CS_0024_003C_003E8__locals65.HQ730cOwTta.Where(((double X1, double Y1, double X2, double Y2) l) => Math.Abs(l.X1 - l.X2) < 1.5).Select(((double X1, double Y1, double X2, double Y2) l) => (X: (l.X1 + l.X2) * 0.5, Y1: Math.Min(l.Y1, l.Y2), Y2: Math.Max(l.Y1, l.Y2))).ToList();
		List<(double, double, double)> source2 = CS_0024_003C_003E8__locals65.HQ730cOwTta.Where(((double X1, double Y1, double X2, double Y2) l) => Math.Abs(l.Y1 - l.Y2) < 1.5).Select(((double X1, double Y1, double X2, double Y2) l) => (Y: (l.Y1 + l.Y2) * 0.5, X1: Math.Min(l.X1, l.X2), X2: Math.Max(l.X1, l.X2))).ToList();
		CS_0024_003C_003E8__locals65.left = source.Where(((double X, double Y1, double Y2) v) => !(v.Y2 - v.Y1 < CS_0024_003C_003E8__locals65.CvV30jyi1lE * 0.8) && v.X <= CS_0024_003C_003E8__locals65.ud830N3AkiE * 0.12).Select(((double X, double Y1, double Y2) v) => v.X).DefaultIfEmpty(0.0)
			.Max();
		CS_0024_003C_003E8__locals65.right = source.Where(((double X, double Y1, double Y2) v) => !(v.Y2 - v.Y1 < CS_0024_003C_003E8__locals65.CvV30jyi1lE * 0.8) && v.X >= CS_0024_003C_003E8__locals65.ud830N3AkiE * 0.88).Select(((double X, double Y1, double Y2) v) => v.X).DefaultIfEmpty(CS_0024_003C_003E8__locals65.ud830N3AkiE)
			.Min();
		CS_0024_003C_003E8__locals65.VCe30TpjAVb = source2.Where(((double Y, double X1, double X2) h) => !(h.X2 - h.X1 < CS_0024_003C_003E8__locals65.ud830N3AkiE * 0.8) && h.Y <= CS_0024_003C_003E8__locals65.CvV30jyi1lE * 0.12).Select(((double Y, double X1, double X2) h) => h.Y).DefaultIfEmpty(0.0)
			.Max();
		CS_0024_003C_003E8__locals65.top = source2.Where(((double Y, double X1, double X2) h) => !(h.X2 - h.X1 < CS_0024_003C_003E8__locals65.ud830N3AkiE * 0.8) && h.Y >= CS_0024_003C_003E8__locals65.CvV30jyi1lE * 0.88).Select(((double Y, double X1, double X2) h) => h.Y).DefaultIfEmpty(CS_0024_003C_003E8__locals65.CvV30jyi1lE)
			.Min();
		if (!(CS_0024_003C_003E8__locals65.right - CS_0024_003C_003E8__locals65.left >= CS_0024_003C_003E8__locals65.ud830N3AkiE * 0.5) || !(CS_0024_003C_003E8__locals65.top - CS_0024_003C_003E8__locals65.VCe30TpjAVb >= CS_0024_003C_003E8__locals65.CvV30jyi1lE * 0.5))
		{
			return null;
		}
		double num = CS_0024_003C_003E8__locals65.right;
		double num2 = CS_0024_003C_003E8__locals65.VCe30TpjAVb;
		List<double> list = (from x in source.Where(((double X, double Y1, double Y2) v) => !(v.Y2 - v.Y1 < (CS_0024_003C_003E8__locals65.top - CS_0024_003C_003E8__locals65.VCe30TpjAVb) * 0.45) && v.X > CS_0024_003C_003E8__locals65.left + (CS_0024_003C_003E8__locals65.right - CS_0024_003C_003E8__locals65.left) * 0.55 && v.X < CS_0024_003C_003E8__locals65.right - 5.0).Select(((double X, double Y1, double Y2) v) => v.X).Distinct()
			orderby x
			select x).ToList();
		foreach (double tKh30Pwhm38 in list)
		{
			double num3 = list.Where((double x) => x > tKh30Pwhm38 + 5.0).DefaultIfEmpty(CS_0024_003C_003E8__locals65.right).Min();
			if (CS_0024_003C_003E8__locals65.zXg309GorER(tKh30Pwhm38, num3, CS_0024_003C_003E8__locals65.VCe30TpjAVb, CS_0024_003C_003E8__locals65.top) || (CS_0024_003C_003E8__locals65.zXg309GorER(tKh30Pwhm38, CS_0024_003C_003E8__locals65.right, CS_0024_003C_003E8__locals65.VCe30TpjAVb, CS_0024_003C_003E8__locals65.top) && num3 >= CS_0024_003C_003E8__locals65.right - 5.0))
			{
				num = Math.Min(num, tKh30Pwhm38);
				break;
			}
		}
		CS_0024_003C_003E8__locals65.yEN3039njZN = num;
		foreach (var item in (from h in source2.Where(((double Y, double X1, double X2) h) => !(h.Y <= CS_0024_003C_003E8__locals65.VCe30TpjAVb + 5.0) && h.Y < CS_0024_003C_003E8__locals65.VCe30TpjAVb + (CS_0024_003C_003E8__locals65.top - CS_0024_003C_003E8__locals65.VCe30TpjAVb) * 0.4 && h.X2 - h.X1 >= (CS_0024_003C_003E8__locals65.right - CS_0024_003C_003E8__locals65.left) * 0.15 && h.X2 >= CS_0024_003C_003E8__locals65.yEN3039njZN - 3.0 && h.X1 < CS_0024_003C_003E8__locals65.yEN3039njZN - 5.0).Select(((double Y, double X1, double X2) h) => (Y: h.Y, X1: h.X1))
			orderby h.Y
			select h).ToList())
		{
			if (CS_0024_003C_003E8__locals65.zXg309GorER(Math.Max(CS_0024_003C_003E8__locals65.left, item.X1 - 2.0), CS_0024_003C_003E8__locals65.yEN3039njZN, CS_0024_003C_003E8__locals65.VCe30TpjAVb, item.Y))
			{
				num2 = Math.Max(num2, item.Y);
			}
		}
		double num4 = 6.0;
		double num5 = (CS_0024_003C_003E8__locals65.left + num4) / CS_0024_003C_003E8__locals65.ud830N3AkiE;
		double num6 = (num - num4) / CS_0024_003C_003E8__locals65.ud830N3AkiE;
		double num7 = (num2 + num4) / CS_0024_003C_003E8__locals65.CvV30jyi1lE;
		double num8 = (CS_0024_003C_003E8__locals65.top - num4) / CS_0024_003C_003E8__locals65.CvV30jyi1lE;
		if (!(num6 - num5 >= 0.3) || !(num8 - num7 >= 0.3))
		{
			return null;
		}
		return (Math.Round(num5, 4), Math.Round(num7, 4), Math.Round(num6, 4), Math.Round(num8, 4));
	}

	private List<(double, double, double, double)> ACjs5EowfYZ(Family family_0)
	{
		List<(double, double, double, double)> list = new List<(double, double, double, double)>();
		if (QsjsELA8JSh == null || family_0 == null || QsjsELA8JSh.IsModifiable || !family_0.IsEditable)
		{
			return list;
		}
		Document document = null;
		try
		{
			document = QsjsELA8JSh.EditFamily(family_0);
			foreach (CurveElement item in new FilteredElementCollector(document).OfClass(typeof(CurveElement)).Cast<CurveElement>())
			{
				Curve geometryCurve = item.GeometryCurve;
				if (geometryCurve == null || !geometryCurve.IsBound)
				{
					continue;
				}
				if (!(geometryCurve is Line))
				{
					IList<XYZ> list2 = geometryCurve.Tessellate();
					for (int i = 0; i < list2.Count - 1; i++)
					{
						list.Add((list2[i].X * 304.8, list2[i].Y * 304.8, list2[i + 1].X * 304.8, list2[i + 1].Y * 304.8));
					}
				}
				else
				{
					XYZ endPoint = geometryCurve.GetEndPoint(0);
					XYZ endPoint2 = geometryCurve.GetEndPoint(1);
					list.Add((endPoint.X * 304.8, endPoint.Y * 304.8, endPoint2.X * 304.8, endPoint2.Y * 304.8));
				}
				if (list.Count > 1500)
				{
					break;
				}
			}
			kDGs5oNACNf($"Family '{family_0.Name}': doc {list.Count} net tu family");
		}
		catch (Exception ex)
		{
			kDGs5oNACNf("Family '" + family_0?.Name + "': loi EditFamily " + ex.Message);
		}
		finally
		{
			try
			{
				document?.Close(saveModified: false);
			}
			catch
			{
			}
		}
		return list;
	}

	private static void Ln6s54VrtHC(TitleBlockMetrics titleBlockMetrics_1, List<(double, double, double, double)> list_7)
	{
		if (titleBlockMetrics_1 == null || list_7 == null || list_7.Count == 0)
		{
			return;
		}
		double num = list_7.Min(((double X1, double Y1, double X2, double Y2) l) => Math.Min(l.X1, l.X2));
		double num2 = list_7.Max(((double X1, double Y1, double X2, double Y2) l) => Math.Max(l.X1, l.X2));
		double num3 = list_7.Min(((double X1, double Y1, double X2, double Y2) l) => Math.Min(l.Y1, l.Y2));
		double num4 = list_7.Max(((double X1, double Y1, double X2, double Y2) l) => Math.Max(l.Y1, l.Y2));
		double num5 = num2 - num;
		double num6 = num4 - num3;
		if (!(num5 >= 50.0) || !(num6 >= 50.0))
		{
			return;
		}
		double num7 = ((titleBlockMetrics_1.WidthMm <= 50.0) ? num5 : titleBlockMetrics_1.WidthMm);
		double num8 = ((titleBlockMetrics_1.HeightMm <= 50.0) ? num6 : titleBlockMetrics_1.HeightMm);
		double num9 = ((Math.Abs(num5 - num7) > num7 * 0.03 && !(num5 > num7)) ? (num - (num7 - num5) * 0.5) : num);
		double num10 = ((Math.Abs(num6 - num8) > num8 * 0.03 && !(num6 > num8)) ? (num3 - (num8 - num6) * 0.5) : num3);
		titleBlockMetrics_1.PreviewLinesMm.Clear();
		foreach (var item2 in list_7)
		{
			(double, double, double, double) item = (item2.Item1 - num9, item2.Item2 - num10, item2.Item3 - num9, item2.Item4 - num10);
			if (!(Math.Max(item.Item1, item.Item3) > num7 + 1.0) && !(Math.Max(item.Item2, item.Item4) > num8 + 1.0))
			{
				titleBlockMetrics_1.PreviewLinesMm.Add(item);
			}
		}
		if (!(titleBlockMetrics_1.WidthMm > 50.0))
		{
			titleBlockMetrics_1.WidthMm = Math.Round(num5, 0);
		}
		if (!(titleBlockMetrics_1.HeightMm > 50.0))
		{
			titleBlockMetrics_1.HeightMm = Math.Round(num6, 0);
		}
		(double, double, double, double)? tuple = TxBs5KQabIh(titleBlockMetrics_1.PreviewLinesMm, Math.Max(100.0, titleBlockMetrics_1.WidthMm), Math.Max(100.0, titleBlockMetrics_1.HeightMm));
		kDGs5oNACNf($"{titleBlockMetrics_1.FamilyName}:{titleBlockMetrics_1.TypeName} (family) lines={titleBlockMetrics_1.PreviewLinesMm.Count} region={((!tuple.HasValue) ? "KHONG NHAN DIEN DUOC" : $"{tuple.Value.Item1:F3},{tuple.Value.Item2:F3},{tuple.Value.Item3:F3},{tuple.Value.Item4:F3}")}");
		if (tuple.HasValue)
		{
			titleBlockMetrics_1.DefaultInnerMinXRatio = tuple.Value.Item1;
			titleBlockMetrics_1.DefaultInnerMinYRatio = tuple.Value.Item2;
			titleBlockMetrics_1.DefaultInnerMaxXRatio = tuple.Value.Item3;
			titleBlockMetrics_1.DefaultInnerMaxYRatio = tuple.Value.Item4;
			if (!titleBlockMetrics_1.HasCustomPickedRegion)
			{
				titleBlockMetrics_1.InnerMinXRatio = tuple.Value.Item1;
				titleBlockMetrics_1.InnerMinYRatio = tuple.Value.Item2;
				titleBlockMetrics_1.InnerMaxXRatio = tuple.Value.Item3;
				titleBlockMetrics_1.InnerMaxYRatio = tuple.Value.Item4;
			}
			titleBlockMetrics_1.InnerWidthMm = Math.Round(titleBlockMetrics_1.WidthMm * (titleBlockMetrics_1.InnerMaxXRatio - titleBlockMetrics_1.InnerMinXRatio), 0);
			titleBlockMetrics_1.InnerHeightMm = Math.Round(titleBlockMetrics_1.HeightMm * (titleBlockMetrics_1.InnerMaxYRatio - titleBlockMetrics_1.InnerMinYRatio), 0);
		}
	}

	private static void kDGs5oNACNf(string string_20)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Logs");
			Directory.CreateDirectory(text);
			File.AppendAllText(Path.Combine(text, "titleblock_detect.log"), $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {string_20}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private static void dZWs5kr5dJR(object object_6, double double_16, double double_17, List<(double, double, double, double)> list_7)
	{
		if ((GeometryObject)object_6 == null || list_7 == null || list_7.Count > 800)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_6)
		{
			if (list_7.Count > 800)
			{
				break;
			}
			if (!(item is GeometryInstance geometryInstance))
			{
				if (!(item is Line { IsBound: not false } line))
				{
					if (!(item is PolyLine polyLine))
					{
						continue;
					}
					IList<XYZ> coordinates = polyLine.GetCoordinates();
					for (int i = 0; i < coordinates.Count - 1; i++)
					{
						double num = (coordinates[i].X - double_16) * 304.8;
						double num2 = (coordinates[i].Y - double_17) * 304.8;
						double num3 = (coordinates[i + 1].X - double_16) * 304.8;
						double num4 = (coordinates[i + 1].Y - double_17) * 304.8;
						if (!(Math.Abs(num3 - num) + Math.Abs(num4 - num2) < 4.0))
						{
							list_7.Add((num, num2, num3, num4));
						}
					}
				}
				else
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					double num5 = (endPoint.X - double_16) * 304.8;
					double num6 = (endPoint.Y - double_17) * 304.8;
					double num7 = (endPoint2.X - double_16) * 304.8;
					double num8 = (endPoint2.Y - double_17) * 304.8;
					if (Math.Abs(num7 - num5) + Math.Abs(num8 - num6) >= 4.0)
					{
						list_7.Add((num5, num6, num7, num8));
					}
				}
			}
			else
			{
				try
				{
					dZWs5kr5dJR(geometryInstance.GetInstanceGeometry(), double_16, double_17, list_7);
				}
				catch
				{
				}
			}
		}
	}

	private static void pIWs5A9aK7l(object object_6, TitleBlockMetrics titleBlockMetrics_1)
	{
		string text = (((ElementType)object_6).FamilyName + " " + ((Element)object_6).Name).ToUpperInvariant();
		if (text.Contains("A0"))
		{
			titleBlockMetrics_1.WidthMm = 1189.0;
			titleBlockMetrics_1.HeightMm = 841.0;
		}
		else if (text.Contains("A1"))
		{
			titleBlockMetrics_1.WidthMm = 841.0;
			titleBlockMetrics_1.HeightMm = 594.0;
		}
		else if (!text.Contains("A2"))
		{
			if (text.Contains("A4"))
			{
				titleBlockMetrics_1.WidthMm = 297.0;
				titleBlockMetrics_1.HeightMm = 210.0;
			}
			else
			{
				titleBlockMetrics_1.WidthMm = 420.0;
				titleBlockMetrics_1.HeightMm = 297.0;
			}
		}
		else
		{
			titleBlockMetrics_1.WidthMm = 594.0;
			titleBlockMetrics_1.HeightMm = 420.0;
		}
		titleBlockMetrics_1.DefaultInnerMinXRatio = 0.045;
		titleBlockMetrics_1.DefaultInnerMinYRatio = 0.145;
		titleBlockMetrics_1.DefaultInnerMaxXRatio = 0.955;
		titleBlockMetrics_1.DefaultInnerMaxYRatio = 0.955;
		titleBlockMetrics_1.InnerMinXRatio = titleBlockMetrics_1.DefaultInnerMinXRatio;
		titleBlockMetrics_1.InnerMinYRatio = titleBlockMetrics_1.DefaultInnerMinYRatio;
		titleBlockMetrics_1.InnerMaxXRatio = titleBlockMetrics_1.DefaultInnerMaxXRatio;
		titleBlockMetrics_1.InnerMaxYRatio = titleBlockMetrics_1.DefaultInnerMaxYRatio;
		titleBlockMetrics_1.InnerWidthMm = Math.Round(titleBlockMetrics_1.WidthMm * (titleBlockMetrics_1.InnerMaxXRatio - titleBlockMetrics_1.InnerMinXRatio), 0);
		titleBlockMetrics_1.InnerHeightMm = Math.Round(titleBlockMetrics_1.HeightMm * (titleBlockMetrics_1.InnerMaxYRatio - titleBlockMetrics_1.InnerMinYRatio), 0);
	}

	private void WMUs5FFHoq5()
	{
		try
		{
			if (File.Exists(SheetConfigChoiceFile))
			{
				var anonymousTypeObject = new
				{
					PlanBottom = "Default",
					PlanTop = "Default",
					Section = "Default",
					IgnoreWallAsColumnNeck = false
				};
				var anon = JsonConvert.DeserializeAnonymousType(File.ReadAllText(SheetConfigChoiceFile), anonymousTypeObject);
				eOnsKOsyVwT = (string.IsNullOrWhiteSpace(anon?.PlanBottom) ? "Default" : anon.PlanBottom);
				tnhsKq4TRNL = ((!string.IsNullOrWhiteSpace(anon?.PlanTop)) ? anon.PlanTop : "Default");
				knPsKgZN8Xf = ((!string.IsNullOrWhiteSpace(anon?.Section)) ? anon.Section : "Default");
				OeTsagCuiy8 = anon?.IgnoreWallAsColumnNeck ?? false;
			}
		}
		catch
		{
		}
		ikWsKa88QG4 = true;
	}

	private void tdts5Y8Lfjp()
	{
		if (!ikWsKa88QG4)
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(SheetConfigChoiceFile));
			File.WriteAllText(SheetConfigChoiceFile, JsonConvert.SerializeObject(new
			{
				PlanBottom = eOnsKOsyVwT,
				PlanTop = tnhsKq4TRNL,
				Section = knPsKgZN8Xf,
				IgnoreWallAsColumnNeck = OeTsagCuiy8
			}, Formatting.Indented));
		}
		catch
		{
		}
	}

	private static string WHas5diINtr(string string_20)
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", string_20);
		try
		{
			string path = Path.Combine(text, "machine.json");
			if (File.Exists(path))
			{
				var anonymousTypeObject = new
				{
					ConfigFolderPath = ""
				};
				var anon = JsonConvert.DeserializeAnonymousType(File.ReadAllText(path), anonymousTypeObject);
				if (!string.IsNullOrEmpty(anon?.ConfigFolderPath) && Directory.Exists(anon.ConfigFolderPath))
				{
					return anon.ConfigFolderPath;
				}
			}
		}
		catch
		{
		}
		return text;
	}

	private static List<string> NYUs5peuFhv(string string_20)
	{
		List<string> list = new List<string>();
		try
		{
			string path = WHas5diINtr(string_20);
			if (Directory.Exists(path))
			{
				list.AddRange(from n in (from fp in Directory.GetFiles(path, "*.json")
						where !Path.GetFileName(fp).Equals("machine.json", StringComparison.OrdinalIgnoreCase)
						select fp).Select(Path.GetFileNameWithoutExtension)
					orderby n
					select n);
			}
		}
		catch
		{
		}
		list.RemoveAll((string n) => n.Equals("Default", StringComparison.OrdinalIgnoreCase));
		list.Insert(0, "Default");
		return list;
	}

	private void pcjs5t83uZ2(bool bool_41)
	{
		_003C_003Ec__DisplayClass521_0 CS_0024_003C_003E8__locals34 = new _003C_003Ec__DisplayClass521_0();
		CS_0024_003C_003E8__locals34.Grr30QalATH = this;
		CS_0024_003C_003E8__locals34.Bo7306iHywl = bool_41;
		if (!ikWsKa88QG4)
		{
			WMUs5FFHoq5();
		}
		CS_0024_003C_003E8__locals34.NHr30hfCjXK = ((!CS_0024_003C_003E8__locals34.Bo7306iHywl) ? "McnMongCoc" : "MbCtMongCoc");
		CS_0024_003C_003E8__locals34.SQg30rA7ZTR = new BaseWindow
		{
			Title = ((!CS_0024_003C_003E8__locals34.Bo7306iHywl) ? "HT Structural - Cấu hình Mặt cắt khi xuất Revit" : "HT Structural - Cấu hình Mặt bằng chi tiết khi xuất Revit"),
			Width = 560.0,
			Height = ((!CS_0024_003C_003E8__locals34.Bo7306iHywl) ? 280 : 330)
		};
		xkTs55o7cxx(CS_0024_003C_003E8__locals34.SQg30rA7ZTR);
		try
		{
			CS_0024_003C_003E8__locals34.SQg30rA7ZTR.Resources.MergedDictionaries.Add(new ResourceDictionary
			{
				Source = new Uri("/LSTool;component/UI/Themes/Theme.xaml", UriKind.RelativeOrAbsolute)
			});
		}
		catch
		{
		}
		CS_0024_003C_003E8__locals34.lWY30wIFYcV = new StackPanel
		{
			Margin = new Thickness(16.0)
		};
		CS_0024_003C_003E8__locals34.lWY30wIFYcV.Children.Add(new TextBlock
		{
			Text = ((!CS_0024_003C_003E8__locals34.Bo7306iHywl) ? "Chọn cấu hình (tag, dim, view template...) áp vào các mặt cắt MC 1-1 / MC 2-2 khi bấm Xuất Revit Sheet:" : "Chọn cấu hình (tag, dim, view template...) áp vào TỪNG mặt bằng khi bấm Xuất Revit Sheet:"),
			TextWrapping = TextWrapping.Wrap,
			Foreground = Brushes.LightGray,
			Margin = new Thickness(0.0, 0.0, 0.0, 10.0)
		});
		CS_0024_003C_003E8__locals34.combos = new List<System.Windows.Controls.ComboBox>();
		if (!CS_0024_003C_003E8__locals34.Bo7306iHywl)
		{
			CS_0024_003C_003E8__locals34.L6Q30R6DKVW("Mặt cắt MC 1-1 / 2-2 dùng cấu hình:", RevitSectionConfigName, (string v) =>
			{
				CS_0024_003C_003E8__locals34.Grr30QalATH.RevitSectionConfigName = v;
			});
		}
		else
		{
			CS_0024_003C_003E8__locals34.L6Q30R6DKVW("MB thép LỚP DƯỚI dùng cấu hình:", RevitPlanBottomConfigName, (string v) =>
			{
				CS_0024_003C_003E8__locals34.Grr30QalATH.RevitPlanBottomConfigName = v;
			});
			CS_0024_003C_003E8__locals34.L6Q30R6DKVW("MB thép LỚP TRÊN dùng cấu hình:", RevitPlanTopConfigName, (string v) =>
			{
				CS_0024_003C_003E8__locals34.Grr30QalATH.RevitPlanTopConfigName = v;
			});
		}
		CS_0024_003C_003E8__locals34.lWY30wIFYcV.Children.Add(new TextBlock
		{
			Text = ((!CS_0024_003C_003E8__locals34.Bo7306iHywl) ? "• Tạo / sửa cấu hình: bấm \"Mở bảng cài đặt MCN\", chỉnh thông số, đặt TÊN cấu hình rồi Lưu; sau đó bấm \"Làm mới\" để thấy tên mới." : "• Tạo / sửa cấu hình: bấm \"Mở bảng cài đặt MBCT\", chỉnh thông số, đặt TÊN cấu hình rồi Lưu; sau đó bấm \"Làm mới\" để thấy tên mới.\n• Tool tự bật tag lớp dưới cho MB lớp dưới và tag lớp trên cho MB lớp trên."),
			TextWrapping = TextWrapping.Wrap,
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)),
			Margin = new Thickness(0.0, 10.0, 0.0, 10.0)
		});
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Right
		};
		System.Windows.Controls.Button button = oPQsgCDYQTs((!CS_0024_003C_003E8__locals34.Bo7306iHywl) ? "Mở bảng cài đặt MCN..." : "Mở bảng cài đặt MBCT...", 180.0);
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			if (CS_0024_003C_003E8__locals34.Bo7306iHywl)
			{
				CS_0024_003C_003E8__locals34.Grr30QalATH.OMFsunHgBn1();
			}
			else
			{
				CS_0024_003C_003E8__locals34.Grr30QalATH.d17susOh8nh();
			}
		};
		System.Windows.Controls.Button button2 = oPQsgCDYQTs("Làm mới", 90.0);
		button2.Click += (object sender, RoutedEventArgs e) =>
		{
			foreach (System.Windows.Controls.ComboBox item in CS_0024_003C_003E8__locals34.combos)
			{
				string selectedItem = item.SelectedItem as string;
				item.ItemsSource = NYUs5peuFhv(CS_0024_003C_003E8__locals34.NHr30hfCjXK);
				item.SelectedItem = selectedItem;
				if (item.SelectedItem == null)
				{
					item.SelectedIndex = 0;
				}
			}
		};
		System.Windows.Controls.Button button3 = oPQsgCDYQTs("Đóng", 90.0);
		if (CS_0024_003C_003E8__locals34.SQg30rA7ZTR.TryFindResource("PrimaryButtonStyle") is Style style)
		{
			button3.Style = style;
		}
		button3.Click += (object sender, RoutedEventArgs e) =>
		{
			CS_0024_003C_003E8__locals34.SQg30rA7ZTR.Close();
		};
		stackPanel.Children.Add(button);
		stackPanel.Children.Add(button2);
		stackPanel.Children.Add(button3);
		CS_0024_003C_003E8__locals34.lWY30wIFYcV.Children.Add(stackPanel);
		CS_0024_003C_003E8__locals34.SQg30rA7ZTR.Content = CS_0024_003C_003E8__locals34.lWY30wIFYcV;
		CS_0024_003C_003E8__locals34.SQg30rA7ZTR.Show();
	}

	private void mxQs5zWYrHY()
	{
		pcjs5t83uZ2(bool_41: true);
	}

	private void j6qsuVBX4AO()
	{
		pcjs5t83uZ2(bool_41: false);
	}

	private void OMFsunHgBn1()
	{
		if (auXsECPNfJZ != null && Oa6sEiJ3vmY != null)
		{
			auXsECPNfJZ.pYdH7eG91JX((UIApplication uiapplication_0) =>
			{
				try
				{
					UIDocument uidocument_ = uiapplication_0.ActiveUIDocument ?? new UIDocument(QsjsELA8JSh);
					MbCtMongCocViewModel yaT30IDvRKd = new MbCtMongCocViewModel(uidocument_);
					if (!ikWsKa88QG4)
					{
						WMUs5FFHoq5();
					}
					yaT30IDvRKd.m6ri7Mfn4EI(RevitPlanBottomConfigName);
					MbCtMongCocWindow mbCtMongCocWindow2 = new MbCtMongCocWindow(yaT30IDvRKd);
					mbCtMongCocWindow2.Closed += (object? sender, EventArgs e) =>
					{
						try
						{
							yaT30IDvRKd.cDji79ERpoR();
							DIDs5SsE4KP();
							if (!string.IsNullOrWhiteSpace(yaT30IDvRKd.SelectedConfigName))
							{
								RevitPlanBottomConfigName = yaT30IDvRKd.SelectedConfigName;
								if (RevitPlanTopConfigName == "Default")
								{
									RevitPlanTopConfigName = yaT30IDvRKd.SelectedConfigName;
								}
							}
						}
						catch
						{
						}
					};
					xkTs55o7cxx(mbCtMongCocWindow2);
					mbCtMongCocWindow2.Show();
				}
				catch (Exception ex2)
				{
					System.Windows.MessageBox.Show("Không thể mở Cài đặt MBCT Móng Cọc: " + ex2.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			});
			Oa6sEiJ3vmY.Raise();
			try
			{
				nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
				if (mainWindowHandle != IntPtr.Zero)
				{
					gHXs1BCn4Zb(mainWindowHandle);
				}
				return;
			}
			catch
			{
				return;
			}
		}
		try
		{
			MbCtMongCocWindow mbCtMongCocWindow = new MbCtMongCocWindow(new MbCtMongCocViewModel(new UIDocument(QsjsELA8JSh)));
			xkTs55o7cxx(mbCtMongCocWindow);
			mbCtMongCocWindow.Show();
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Không thể mở Cài đặt MBCT Móng Cọc: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void d17susOh8nh()
	{
		if (auXsECPNfJZ == null || Oa6sEiJ3vmY == null)
		{
			try
			{
				McnMongCocWindow mcnMongCocWindow2 = new McnMongCocWindow(new McnMongCocViewModel(new UIDocument(QsjsELA8JSh)));
				xkTs55o7cxx(mcnMongCocWindow2);
				mcnMongCocWindow2.Show();
				return;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Không thể mở Cài đặt MCN Móng Cọc: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
		}
		auXsECPNfJZ.pYdH7eG91JX((UIApplication uiapplication_0) =>
		{
			try
			{
				UIDocument uidocument_ = uiapplication_0.ActiveUIDocument ?? new UIDocument(QsjsELA8JSh);
				McnMongCocViewModel wtn30Wpqstx = new McnMongCocViewModel(uidocument_);
				if (!ikWsKa88QG4)
				{
					WMUs5FFHoq5();
				}
				wtn30Wpqstx.i27ihz84SAM(RevitSectionConfigName);
				McnMongCocWindow mcnMongCocWindow3 = new McnMongCocWindow(wtn30Wpqstx);
				mcnMongCocWindow3.Closed += (object? sender, EventArgs e) =>
				{
					try
					{
						wtn30Wpqstx.f7XiwVO3nbb();
						DIDs5SsE4KP();
						if (!string.IsNullOrWhiteSpace(wtn30Wpqstx.SelectedConfigName))
						{
							RevitSectionConfigName = wtn30Wpqstx.SelectedConfigName;
						}
					}
					catch
					{
					}
				};
				xkTs55o7cxx(mcnMongCocWindow3);
				mcnMongCocWindow3.Show();
			}
			catch (Exception ex2)
			{
				System.Windows.MessageBox.Show("Không thể mở Cài đặt MCN Móng Cọc: " + ex2.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		});
		Oa6sEiJ3vmY.Raise();
		try
		{
			nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
			if (mainWindowHandle != IntPtr.Zero)
			{
				gHXs1BCn4Zb(mainWindowHandle);
			}
		}
		catch
		{
		}
	}

	private void plYsuHeeool()
	{
		if (!ikWsKa88QG4)
		{
			WMUs5FFHoq5();
		}
		DIDs5SsE4KP();
		if (mXLsKKrOi2L != null && ((FrameworkElement)mXLsKKrOi2L).IsLoaded)
		{
			((FrameworkElement)mXLsKKrOi2L).DataContext = this;
			if (((Window)mXLsKKrOi2L).WindowState == WindowState.Minimized)
			{
				((Window)mXLsKKrOi2L).WindowState = WindowState.Normal;
			}
			((Window)mXLsKKrOi2L).Activate();
			return;
		}
		FoundationDrawingSettingsWindow MIE301f9jBp = new FoundationDrawingSettingsWindow
		{
			DataContext = this
		};
		mXLsKKrOi2L = MIE301f9jBp;
		xkTs55o7cxx(MIE301f9jBp);
		MIE301f9jBp.Closed += (object? sender, EventArgs e) =>
		{
			if (mXLsKKrOi2L == MIE301f9jBp)
			{
				mXLsKKrOi2L = null;
			}
			k8JsOvnBgVM();
		};
		MIE301f9jBp.Show();
	}

	private void t5usuUysVbV()
	{
		BaseWindow lCJ32CHOtLd = new BaseWindow
		{
			Title = "HT Structural - Cài đặt Xuất Bản Vẽ AutoCAD (Iso_HT.dwg)",
			Width = 540.0,
			Height = 520.0
		};
		xkTs55o7cxx(lCJ32CHOtLd);
		try
		{
			lCJ32CHOtLd.Resources.MergedDictionaries.Add(new ResourceDictionary
			{
				Source = new Uri("/LSTool;component/UI/Themes/Theme.xaml", UriKind.RelativeOrAbsolute)
			});
		}
		catch
		{
		}
		System.Windows.Controls.Grid grid = new System.Windows.Controls.Grid
		{
			Margin = new Thickness(14.0)
		};
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		ScrollViewer scrollViewer = new ScrollViewer
		{
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto
		};
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(ohQsglmSKUc("1. THÀNH PHẦN HIỂN THỊ & KHUNG TÊN AUTOCAD"));
		stackPanel.Children.Add(DngsgMtrICk("Dàn bản vẽ vào Khung tên Revit (block HT_TB_<Family>_<Type>)", IsUseRevitTitleBlock, (bool v) =>
		{
			IsUseRevitTitleBlock = v;
		}));
		stackPanel.Children.Add(DngsgMtrICk("Hiển thị hệ Lưới trục & Block HT_block_GRID1", ShowShopGridLines, (bool v) =>
		{
			ShowShopGridLines = v;
		}));
		stackPanel.Children.Add(DngsgMtrICk("Hiển thị Cọc & ký hiệu ngắt cọc", ShowShopPiles, (bool v) =>
		{
			ShowShopPiles = v;
		}));
		stackPanel.Children.Add(DngsgMtrICk("Hiển thị Cổ cột, Dầm móng giao & Thép chờ", ShowShopColumnNeck, (bool v) =>
		{
			ShowShopColumnNeck = v;
		}));
		stackPanel.Children.Add(DngsgMtrICk("Hiển thị Chuỗi kích thước 2 lớp & Block cao độ HT_block_CT", ShowShopDimensions, (bool v) =>
		{
			ShowShopDimensions = v;
		}));
		stackPanel.Children.Add(DngsgMtrICk("Hiển thị Nhãn Tag thép (HT_T2/T6/T4/T8) & Chấm thép (HT_block_THEP)", ShowShopRebarTags, (bool v) =>
		{
			ShowShopRebarTags = v;
		}));
		stackPanel.Children.Add(DngsgMtrICk("Xuất kèm Bảng thống kê cốt thép (HT_Tieude + HT_01/02/04/22)", ShowShopScheduleTable, (bool v) =>
		{
			ShowShopScheduleTable = v;
		}));
		stackPanel.Children.Add(ohQsglmSKUc("2. KHOẢNG CÁCH HÀNG DIM, TAG THÉP & CỌC NGÀM (MM)"));
		stackPanel.Children.Add(qktsgxKIVxx("Khoảng cách hàng Dim 1 cách móng (mm):", ShopDimOffsetMm, (double v) =>
		{
			ShopDimOffsetMm = v;
		}));
		stackPanel.Children.Add(qktsgxKIVxx("Khoảng cách giữa các hàng Dim (mm):", ShopDimRowSpacingMm, (double v) =>
		{
			ShopDimRowSpacingMm = v;
		}));
		stackPanel.Children.Add(qktsgxKIVxx("Khoảng cách Tag thép cách móng (mm):", ShopTagOffsetMm, (double v) =>
		{
			ShopTagOffsetMm = v;
		}));
		stackPanel.Children.Add(qktsgxKIVxx("Chiều dài kệ chữ Tag thép (mm):", ShopTagShelfLenMm, (double v) =>
		{
			ShopTagShelfLenMm = v;
		}));
		stackPanel.Children.Add(qktsgxKIVxx("Chiều sâu cọc ngàm vào đài (mm):", ShopPileEmbedmentMm, (double v) =>
		{
			ShopPileEmbedmentMm = v;
		}));
		stackPanel.Children.Add(ohQsglmSKUc("3. CẤU HÌNH LAYER & TEXTSTYLE CHUẨN ISO_HT.DWG"));
		stackPanel.Children.Add(vCMsg9LK8Ie("Layer nét cắt bê tông:", CadLayerConcrete, (string v) =>
		{
			CadLayerConcrete = v;
		}));
		stackPanel.Children.Add(vCMsg9LK8Ie("Layer nét khuất / dầm giao:", CadLayerHidden, (string v) =>
		{
			CadLayerHidden = v;
		}));
		stackPanel.Children.Add(vCMsg9LK8Ie("Layer cốt thép chủ (HT_block_THEP):", CadLayerRebarMain, (string v) =>
		{
			CadLayerRebarMain = v;
		}));
		stackPanel.Children.Add(vCMsg9LK8Ie("Layer cốt thép đai:", CadLayerRebarStirrup, (string v) =>
		{
			CadLayerRebarStirrup = v;
		}));
		stackPanel.Children.Add(vCMsg9LK8Ie("Layer kích thước (HT_dim_*):", CadLayerDimension, (string v) =>
		{
			CadLayerDimension = v;
		}));
		stackPanel.Children.Add(vCMsg9LK8Ie("Layer trục định vị:", CadLayerGrid, (string v) =>
		{
			CadLayerGrid = v;
		}));
		stackPanel.Children.Add(vCMsg9LK8Ie("Layer chữ & chú thích:", CadLayerText, (string v) =>
		{
			CadLayerText = v;
		}));
		stackPanel.Children.Add(vCMsg9LK8Ie("Layer bảng thống kê:", CadLayerTable, (string v) =>
		{
			CadLayerTable = v;
		}));
		stackPanel.Children.Add(vCMsg9LK8Ie("Text Style AutoCAD:", CadTextStyleName, (string v) =>
		{
			CadTextStyleName = v;
		}));
		scrollViewer.Content = stackPanel;
		System.Windows.Controls.Grid.SetRow(scrollViewer, 0);
		grid.Children.Add(scrollViewer);
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		System.Windows.Controls.Button button = new System.Windows.Controls.Button
		{
			Content = "Đóng & Cập nhật",
			Width = 130.0,
			Height = 26.0,
			Padding = new Thickness(12.0, 0.0, 12.0, 0.0)
		};
		if (lCJ32CHOtLd.TryFindResource("PrimaryButtonStyle") is Style style)
		{
			button.Style = style;
		}
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			lCJ32CHOtLd.DialogResult = true;
			lCJ32CHOtLd.Close();
		};
		stackPanel2.Children.Add(button);
		System.Windows.Controls.Grid.SetRow(stackPanel2, 1);
		grid.Children.Add(stackPanel2);
		lCJ32CHOtLd.Content = grid;
		lCJ32CHOtLd.ShowDialog();
		k8JsOvnBgVM();
	}

	private string gXHsuLLpGjn()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "FoundationSlabDetailing", "Presets");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public void qFUsuCnuvax()
	{
		SavedPresetNames.Clear();
		try
		{
			foreach (string item in from f in Directory.GetFiles(gXHsuLLpGjn(), "*.json")
				orderby f
				select f)
			{
				SavedPresetNames.Add(Path.GetFileNameWithoutExtension(item));
			}
			if (string.IsNullOrEmpty(SelectedPresetName) && SavedPresetNames.Count > 0)
			{
				SelectedPresetName = SavedPresetNames[0];
			}
		}
		catch
		{
		}
	}

	private void ghMsui5lhsu()
	{
		if (SelectedFoundation != null)
		{
			string text = ((!string.IsNullOrWhiteSpace(SelectedPresetName)) ? SelectedPresetName.Trim() : $"MauMong_{SelectedFoundation.Length:F0}x{SelectedFoundation.Width:F0}");
			string text2 = string.Join("_", text.Split(Path.GetInvalidFileNameChars()));
			string string_ = Path.Combine(gXHsuLLpGjn(), text2 + ".json");
			oI8su901c1b(string_);
			qFUsuCnuvax();
			SelectedPresetName = text2;
			ConfigStatusMessage = "Đã lưu mẫu: " + text2;
		}
	}

	private void EW8sueYEtxE()
	{
		if (string.IsNullOrWhiteSpace(SelectedPresetName))
		{
			return;
		}
		string text = Path.Combine(gXHsuLLpGjn(), SelectedPresetName + ".json");
		if (File.Exists(text))
		{
			duOsuBKMVvA(text, ApplyTemplateToCheckedFoundations);
			if (!ApplyTemplateToCheckedFoundations)
			{
				ConfigStatusMessage = "Đã nạp mẫu: " + SelectedPresetName;
				return;
			}
			int count = qbhsOl3BCtV().Count;
			ConfigStatusMessage = ((count <= 0) ? ("Đã nạp mẫu: " + SelectedPresetName) : $"Đã nạp mẫu '{SelectedPresetName}' cho {count} móng được tích.");
		}
	}

	private void VD4sulxKxkh()
	{
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
		{
			Title = "Xuất mẫu cấu hình thép móng (.json)",
			Filter = "JSON Template (*.json)|*.json"
		};
		FoundationItemModel selectedFoundation = SelectedFoundation;
		object obj;
		if (selectedFoundation != null)
		{
			obj = selectedFoundation.Mark;
			if (obj != null)
			{
				goto IL_003c;
			}
		}
		else
		{
			obj = null;
		}
		obj = "M1";
		goto IL_003c;
		IL_003c:
		saveFileDialog.FileName = "MauThepMong_" + (string?)obj + ".json";
		Microsoft.Win32.SaveFileDialog saveFileDialog2 = saveFileDialog;
		if (saveFileDialog2.ShowDialog() == true)
		{
			oI8su901c1b(saveFileDialog2.FileName);
			ConfigStatusMessage = "Đã xuất mẫu: " + Path.GetFileName(saveFileDialog2.FileName);
		}
	}

	private void DhWsuMSC7BJ()
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
		{
			Title = "Nhập mẫu cấu hình thép móng (.json)",
			Filter = "JSON Template (*.json)|*.json"
		};
		if (openFileDialog.ShowDialog() == true && File.Exists(openFileDialog.FileName))
		{
			duOsuBKMVvA(openFileDialog.FileName);
			ConfigStatusMessage = "Đã nhập mẫu: " + Path.GetFileName(openFileDialog.FileName);
		}
	}

	private void oI8su901c1b(string string_20)
	{
		FoundationSlabConfigData foundationSlabConfigData = new FoundationSlabConfigData();
		FoundationItemModel selectedFoundation = SelectedFoundation;
		object obj;
		if (selectedFoundation != null)
		{
			obj = selectedFoundation.Mark;
			if (obj != null)
			{
				goto IL_001d;
			}
		}
		else
		{
			obj = null;
		}
		obj = "M1";
		goto IL_001d;
		IL_001d:
		foundationSlabConfigData.Mark = (string)obj;
		foundationSlabConfigData.CoverTop = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop;
		foundationSlabConfigData.CoverBottom = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom;
		foundationSlabConfigData.CoverSide = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide;
		foundationSlabConfigData.IsTopSwap = SelectedFoundation?.IsTopSwap ?? false;
		foundationSlabConfigData.IsBottomSwap = SelectedFoundation?.IsBottomSwap ?? false;
		foundationSlabConfigData.CoreRebarSettings = ((SelectedGroup?.CoreRebarSettings == null) ? null : new FoundationCoreRebarSettingsConfig
		{
			StepAnchorMode = SelectedGroup.CoreRebarSettings.StepAnchorMode,
			StepTopDevelopmentMultiplier = SelectedGroup.CoreRebarSettings.StepTopDevelopmentMultiplier,
			StepTopFixedLength = SelectedGroup.CoreRebarSettings.StepTopFixedLength,
			PitAnchorMode = SelectedGroup.CoreRebarSettings.PitAnchorMode,
			PitDevelopmentMultiplier = SelectedGroup.CoreRebarSettings.PitDevelopmentMultiplier,
			PitFixedLength = SelectedGroup.CoreRebarSettings.PitFixedLength
		});
		foundationSlabConfigData.TopRebarList = TopRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
		{
			Direction = x.Direction,
			Diameter = x.Diameter,
			Spacing = x.Spacing,
			BendEnabled = x.BendEnabled,
			BendLength = x.BendLength,
			BendLengthInner = x.BendLengthInner,
			IsEnabled = x.IsEnabled
		}).ToList();
		foundationSlabConfigData.BottomRebarList = BottomRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
		{
			Direction = x.Direction,
			Diameter = x.Diameter,
			Spacing = x.Spacing,
			BendEnabled = x.BendEnabled,
			BendLength = x.BendLength,
			BendLengthInner = x.BendLengthInner,
			IsEnabled = x.IsEnabled
		}).ToList();
		foundationSlabConfigData.BottomReinforceList = BottomReinforceList.Select((FoundationReinforceZone x) => new FoundationReinforceConfig
		{
			ZoneName = x.ZoneName,
			ZoneLength = x.ZoneLength,
			ZoneWidth = x.ZoneWidth,
			IsXEnabled = x.IsXEnabled,
			DiameterX = x.DiameterX,
			IsYEnabled = x.IsYEnabled,
			DiameterY = x.DiameterY,
			Spacing = x.Spacing,
			IsEnabled = x.IsEnabled
		}).ToList();
		foundationSlabConfigData.SideVerticalRebarList = SideVerticalRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
		{
			Direction = x.Direction,
			Diameter = x.Diameter,
			Spacing = x.Spacing,
			BendEnabled = x.BendEnabled,
			BendLength = x.BendLength,
			IsEnabled = x.IsEnabled,
			ShapeType = x.ShapeType
		}).ToList();
		foundationSlabConfigData.SideHorizontalRebarList = SideHorizontalRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
		{
			Diameter = x.Diameter,
			Spacing = x.Spacing,
			Quantity = x.Quantity,
			WingQuantity = x.WingQuantity,
			DeepQuantity = x.DeepQuantity,
			BendEnabled = x.BendEnabled,
			BendLength = x.BendLength,
			IsEnabled = x.IsEnabled
		}).ToList();
		foundationSlabConfigData.ConstructionRebarList = ConstructionRebarList.Select((FoundationChairSetting x) => new FoundationConstructionConfig
		{
			Shape = x.Shape,
			Diameter = x.Diameter,
			Height = x.Height,
			Width = x.Width,
			SpacingX = x.SpacingX,
			SpacingY = x.SpacingY,
			BendLength = x.BendLength,
			IsEnabled = x.IsEnabled
		}).ToList();
		foundationSlabConfigData.OtherConstructionRebarList = OtherConstructionRebarList.Select((FoundationMeshLayerSetting x) => new FoundationOtherConstructionConfig
		{
			IsEnabled = x.IsEnabled,
			LayerQuantity = x.LayerQuantity,
			WingLayerQuantity = x.WingLayerQuantity,
			DeepLayerQuantity = x.DeepLayerQuantity,
			SpacingZ = x.SpacingZ,
			DiameterX = x.DiameterX,
			DiameterY = x.DiameterY,
			Spacing = x.Spacing,
			BendLength = x.BendLength
		}).ToList();
		string contents = JsonSerializerHelper.McUnYeWLV6q(foundationSlabConfigData);
		File.WriteAllText(string_20, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	private static FoundationRebarSetting LyGsux4WVEv(FoundationRebarSetting foundationRebarSetting_0)
	{
		if (foundationRebarSetting_0 == null)
		{
			return null;
		}
		return new FoundationRebarSetting
		{
			Direction = foundationRebarSetting_0.Direction,
			Diameter = foundationRebarSetting_0.Diameter,
			Spacing = foundationRebarSetting_0.Spacing,
			Quantity = foundationRebarSetting_0.Quantity,
			WingQuantity = foundationRebarSetting_0.WingQuantity,
			DeepQuantity = foundationRebarSetting_0.DeepQuantity,
			BendEnabled = foundationRebarSetting_0.BendEnabled,
			BendLength = foundationRebarSetting_0.BendLength,
			BendLengthInner = foundationRebarSetting_0.BendLengthInner,
			IsEnabled = foundationRebarSetting_0.IsEnabled,
			ShapeType = foundationRebarSetting_0.ShapeType
		};
	}

	private static FoundationRebarSetting TKSsumDUQgE(FoundationRebarSetConfig foundationRebarSetConfig_0, double double_16 = 200.0)
	{
		if (foundationRebarSetConfig_0 == null)
		{
			return null;
		}
		return new FoundationRebarSetting
		{
			Direction = foundationRebarSetConfig_0.Direction,
			Diameter = foundationRebarSetConfig_0.Diameter,
			Spacing = ((foundationRebarSetConfig_0.Spacing <= 0.0) ? double_16 : foundationRebarSetConfig_0.Spacing),
			Quantity = foundationRebarSetConfig_0.Quantity,
			WingQuantity = ((foundationRebarSetConfig_0.WingQuantity <= 0) ? 2 : foundationRebarSetConfig_0.WingQuantity),
			DeepQuantity = ((foundationRebarSetConfig_0.DeepQuantity <= 0) ? 3 : foundationRebarSetConfig_0.DeepQuantity),
			BendEnabled = foundationRebarSetConfig_0.BendEnabled,
			BendLength = foundationRebarSetConfig_0.BendLength,
			BendLengthInner = ((foundationRebarSetConfig_0.BendLengthInner <= 0.0) ? 1200.0 : foundationRebarSetConfig_0.BendLengthInner),
			IsEnabled = foundationRebarSetConfig_0.IsEnabled,
			ShapeType = foundationRebarSetConfig_0.ShapeType
		};
	}

	private static FoundationReinforceZone xjVsujA3us0(FoundationReinforceZone foundationReinforceZone_0)
	{
		if (foundationReinforceZone_0 == null)
		{
			return null;
		}
		return new FoundationReinforceZone
		{
			ZoneName = foundationReinforceZone_0.ZoneName,
			ZoneLength = foundationReinforceZone_0.ZoneLength,
			ZoneWidth = foundationReinforceZone_0.ZoneWidth,
			IsXEnabled = foundationReinforceZone_0.IsXEnabled,
			DiameterX = foundationReinforceZone_0.DiameterX,
			IsYEnabled = foundationReinforceZone_0.IsYEnabled,
			DiameterY = foundationReinforceZone_0.DiameterY,
			Spacing = foundationReinforceZone_0.Spacing,
			IsEnabled = foundationReinforceZone_0.IsEnabled
		};
	}

	private static FoundationReinforceZone rvasuN8on23(FoundationReinforceConfig foundationReinforceConfig_0)
	{
		if (foundationReinforceConfig_0 != null)
		{
			return new FoundationReinforceZone
			{
				ZoneName = foundationReinforceConfig_0.ZoneName,
				ZoneLength = foundationReinforceConfig_0.ZoneLength,
				ZoneWidth = foundationReinforceConfig_0.ZoneWidth,
				IsXEnabled = foundationReinforceConfig_0.IsXEnabled,
				DiameterX = foundationReinforceConfig_0.DiameterX,
				IsYEnabled = foundationReinforceConfig_0.IsYEnabled,
				DiameterY = foundationReinforceConfig_0.DiameterY,
				Spacing = foundationReinforceConfig_0.Spacing,
				IsEnabled = foundationReinforceConfig_0.IsEnabled
			};
		}
		return null;
	}

	private static FoundationChairSetting SD2sucK7iva(FoundationChairSetting foundationChairSetting_0)
	{
		if (foundationChairSetting_0 == null)
		{
			return null;
		}
		return new FoundationChairSetting
		{
			Shape = foundationChairSetting_0.Shape,
			Diameter = foundationChairSetting_0.Diameter,
			Height = foundationChairSetting_0.Height,
			Width = foundationChairSetting_0.Width,
			SpacingX = foundationChairSetting_0.SpacingX,
			SpacingY = foundationChairSetting_0.SpacingY,
			BendLength = foundationChairSetting_0.BendLength,
			IsEnabled = foundationChairSetting_0.IsEnabled
		};
	}

	private static FoundationChairSetting CCfsuTywyef(FoundationConstructionConfig foundationConstructionConfig_0)
	{
		if (foundationConstructionConfig_0 == null)
		{
			return null;
		}
		return new FoundationChairSetting
		{
			Shape = foundationConstructionConfig_0.Shape,
			Diameter = foundationConstructionConfig_0.Diameter,
			Height = foundationConstructionConfig_0.Height,
			Width = foundationConstructionConfig_0.Width,
			SpacingX = foundationConstructionConfig_0.SpacingX,
			SpacingY = foundationConstructionConfig_0.SpacingY,
			BendLength = foundationConstructionConfig_0.BendLength,
			IsEnabled = foundationConstructionConfig_0.IsEnabled
		};
	}

	private static FoundationMeshLayerSetting kv8su3YXL4P(FoundationMeshLayerSetting foundationMeshLayerSetting_0)
	{
		if (foundationMeshLayerSetting_0 != null)
		{
			return new FoundationMeshLayerSetting
			{
				IsEnabled = foundationMeshLayerSetting_0.IsEnabled,
				LayerQuantity = foundationMeshLayerSetting_0.LayerQuantity,
				WingLayerQuantity = foundationMeshLayerSetting_0.WingLayerQuantity,
				DeepLayerQuantity = foundationMeshLayerSetting_0.DeepLayerQuantity,
				SpacingZ = foundationMeshLayerSetting_0.SpacingZ,
				DiameterX = foundationMeshLayerSetting_0.DiameterX,
				DiameterY = foundationMeshLayerSetting_0.DiameterY,
				Spacing = foundationMeshLayerSetting_0.Spacing,
				BendLength = foundationMeshLayerSetting_0.BendLength
			};
		}
		return null;
	}

	private static FoundationMeshLayerSetting AgpsuZhEW4f(FoundationOtherConstructionConfig foundationOtherConstructionConfig_0)
	{
		if (foundationOtherConstructionConfig_0 == null)
		{
			return null;
		}
		return new FoundationMeshLayerSetting
		{
			IsEnabled = foundationOtherConstructionConfig_0.IsEnabled,
			LayerQuantity = foundationOtherConstructionConfig_0.LayerQuantity,
			WingLayerQuantity = ((foundationOtherConstructionConfig_0.WingLayerQuantity <= 0) ? 2 : foundationOtherConstructionConfig_0.WingLayerQuantity),
			DeepLayerQuantity = ((foundationOtherConstructionConfig_0.DeepLayerQuantity <= 0) ? 3 : foundationOtherConstructionConfig_0.DeepLayerQuantity),
			SpacingZ = ((!string.IsNullOrWhiteSpace(foundationOtherConstructionConfig_0.SpacingZ)) ? foundationOtherConstructionConfig_0.SpacingZ : "400"),
			DiameterX = foundationOtherConstructionConfig_0.DiameterX,
			DiameterY = foundationOtherConstructionConfig_0.DiameterY,
			Spacing = foundationOtherConstructionConfig_0.Spacing,
			BendLength = foundationOtherConstructionConfig_0.BendLength
		};
	}

	private static void zMhsuPxDBvb(FoundationStepAnchorSettings foundationStepAnchorSettings_0, FoundationStepAnchorSettings foundationStepAnchorSettings_1)
	{
		if (foundationStepAnchorSettings_0 != null && foundationStepAnchorSettings_1 != null)
		{
			foundationStepAnchorSettings_1.IsEnabled = foundationStepAnchorSettings_0.IsEnabled;
			foundationStepAnchorSettings_1.StepAnchorMode = foundationStepAnchorSettings_0.StepAnchorMode;
			foundationStepAnchorSettings_1.StepTopDevelopmentMultiplier = foundationStepAnchorSettings_0.StepTopDevelopmentMultiplier;
			foundationStepAnchorSettings_1.StepTopFixedLength = foundationStepAnchorSettings_0.StepTopFixedLength;
			foundationStepAnchorSettings_1.PitAnchorMode = foundationStepAnchorSettings_0.PitAnchorMode;
			foundationStepAnchorSettings_1.PitDevelopmentMultiplier = foundationStepAnchorSettings_0.PitDevelopmentMultiplier;
			foundationStepAnchorSettings_1.PitFixedLength = foundationStepAnchorSettings_0.PitFixedLength;
		}
	}

	private static void pJCsuRqnniI(FoundationCoreRebarSettingsConfig foundationCoreRebarSettingsConfig_0, FoundationStepAnchorSettings foundationStepAnchorSettings_0)
	{
		if (foundationCoreRebarSettingsConfig_0 != null && foundationStepAnchorSettings_0 != null)
		{
			foundationStepAnchorSettings_0.StepAnchorMode = foundationCoreRebarSettingsConfig_0.StepAnchorMode;
			foundationStepAnchorSettings_0.StepTopDevelopmentMultiplier = foundationCoreRebarSettingsConfig_0.StepTopDevelopmentMultiplier;
			foundationStepAnchorSettings_0.StepTopFixedLength = foundationCoreRebarSettingsConfig_0.StepTopFixedLength;
			foundationStepAnchorSettings_0.PitAnchorMode = foundationCoreRebarSettingsConfig_0.PitAnchorMode;
			foundationStepAnchorSettings_0.PitDevelopmentMultiplier = foundationCoreRebarSettingsConfig_0.PitDevelopmentMultiplier;
			foundationStepAnchorSettings_0.PitFixedLength = foundationCoreRebarSettingsConfig_0.PitFixedLength;
		}
	}

	private static void ASisuJAdRUF(FoundationSlabConfigData foundationSlabConfigData_0, ICollection<FoundationRebarSetting> icollection_0, ICollection<FoundationRebarSetting> icollection_1, ICollection<FoundationReinforceZone> icollection_2, ICollection<FoundationRebarSetting> icollection_3, ICollection<FoundationRebarSetting> icollection_4, ICollection<FoundationChairSetting> icollection_5, ICollection<FoundationMeshLayerSetting> icollection_6)
	{
		if (foundationSlabConfigData_0 == null)
		{
			return;
		}
		if (foundationSlabConfigData_0.TopRebarList != null && icollection_0 != null)
		{
			icollection_0.Clear();
			foreach (FoundationRebarSetConfig topRebar in foundationSlabConfigData_0.TopRebarList)
			{
				FoundationRebarSetting foundationRebarSetting2 = TKSsumDUQgE(topRebar, 150.0);
				if (foundationRebarSetting2 != null)
				{
					icollection_0.Add(foundationRebarSetting2);
				}
			}
		}
		if (foundationSlabConfigData_0.BottomRebarList != null && icollection_1 != null)
		{
			icollection_1.Clear();
			foreach (FoundationRebarSetConfig bottomRebar in foundationSlabConfigData_0.BottomRebarList)
			{
				FoundationRebarSetting foundationRebarSetting3 = TKSsumDUQgE(bottomRebar, 150.0);
				if (foundationRebarSetting3 != null)
				{
					icollection_1.Add(foundationRebarSetting3);
				}
			}
		}
		if (foundationSlabConfigData_0.BottomReinforceList != null && icollection_2 != null)
		{
			icollection_2.Clear();
			foreach (FoundationReinforceConfig bottomReinforce in foundationSlabConfigData_0.BottomReinforceList)
			{
				FoundationReinforceZone foundationReinforceZone2 = rvasuN8on23(bottomReinforce);
				if (foundationReinforceZone2 != null)
				{
					icollection_2.Add(foundationReinforceZone2);
				}
			}
		}
		if (foundationSlabConfigData_0.SideVerticalRebarList != null && icollection_3 != null)
		{
			icollection_3.Clear();
			foreach (FoundationRebarSetConfig sideVerticalRebar in foundationSlabConfigData_0.SideVerticalRebarList)
			{
				FoundationRebarSetting foundationRebarSetting4 = TKSsumDUQgE(sideVerticalRebar);
				if (foundationRebarSetting4 != null)
				{
					icollection_3.Add(foundationRebarSetting4);
				}
			}
		}
		if (foundationSlabConfigData_0.SideHorizontalRebarList != null && icollection_4 != null)
		{
			icollection_4.Clear();
			foreach (FoundationRebarSetConfig sideHorizontalRebar in foundationSlabConfigData_0.SideHorizontalRebarList)
			{
				FoundationRebarSetting foundationRebarSetting5 = TKSsumDUQgE(sideHorizontalRebar);
				if (foundationRebarSetting5 != null)
				{
					icollection_4.Add(foundationRebarSetting5);
				}
			}
		}
		if (foundationSlabConfigData_0.ConstructionRebarList != null && icollection_5 != null)
		{
			icollection_5.Clear();
			foreach (FoundationConstructionConfig constructionRebar in foundationSlabConfigData_0.ConstructionRebarList)
			{
				FoundationChairSetting foundationChairSetting2 = CCfsuTywyef(constructionRebar);
				if (foundationChairSetting2 != null)
				{
					icollection_5.Add(foundationChairSetting2);
				}
			}
		}
		if (foundationSlabConfigData_0.OtherConstructionRebarList == null || icollection_6 == null)
		{
			return;
		}
		icollection_6.Clear();
		foreach (FoundationOtherConstructionConfig otherConstructionRebar in foundationSlabConfigData_0.OtherConstructionRebarList)
		{
			FoundationMeshLayerSetting foundationMeshLayerSetting2 = AgpsuZhEW4f(otherConstructionRebar);
			if (foundationMeshLayerSetting2 != null)
			{
				icollection_6.Add(foundationMeshLayerSetting2);
			}
		}
	}

	internal void MjcsuDmiLE0(FoundationSlabConfigData foundationSlabConfigData_0, FoundationGroupModel foundationGroupModel_1)
	{
		vtBsub7nhtg(foundationSlabConfigData_0, foundationGroupModel_1);
	}

	private void vtBsub7nhtg(FoundationSlabConfigData foundationSlabConfigData_0, FoundationGroupModel foundationGroupModel_1)
	{
		if (foundationSlabConfigData_0 == null || foundationGroupModel_1 == null)
		{
			return;
		}
		ASisuJAdRUF(foundationSlabConfigData_0, foundationGroupModel_1.TopRebarList, foundationGroupModel_1.BottomRebarList, foundationGroupModel_1.BottomReinforceList, foundationGroupModel_1.SideVerticalRebarList, foundationGroupModel_1.SideHorizontalRebarList, foundationGroupModel_1.ConstructionRebarList, foundationGroupModel_1.OtherConstructionRebarList);
		if (foundationSlabConfigData_0.CoreRebarSettings != null)
		{
			if (foundationGroupModel_1.CoreRebarSettings == null)
			{
				foundationGroupModel_1.CoreRebarSettings = new FoundationStepAnchorSettings();
			}
			pJCsuRqnniI(foundationSlabConfigData_0.CoreRebarSettings, foundationGroupModel_1.CoreRebarSettings);
		}
	}

	private void M9Csuvpm6Xr()
	{
		if (SelectedFoundation == null)
		{
			return;
		}
		List<(FoundationItemModel, FoundationGroupModel)> list = qbhsOl3BCtV();
		if (list.Count != 0)
		{
			List<FoundationRebarSetting> list2 = (from x in TopRebarList.Select(LyGsux4WVEv)
				where x != null
				select x).ToList();
			List<FoundationRebarSetting> list3 = (from x in BottomRebarList.Select(LyGsux4WVEv)
				where x != null
				select x).ToList();
			List<FoundationReinforceZone> list4 = (from x in BottomReinforceList.Select(xjVsujA3us0)
				where x != null
				select x).ToList();
			List<FoundationRebarSetting> list5 = (from x in SideVerticalRebarList.Select(LyGsux4WVEv)
				where x != null
				select x).ToList();
			List<FoundationRebarSetting> list6 = (from x in SideHorizontalRebarList.Select(LyGsux4WVEv)
				where x != null
				select x).ToList();
			List<FoundationChairSetting> list7 = (from x in ConstructionRebarList.Select(SD2sucK7iva)
				where x != null
				select x).ToList();
			List<FoundationMeshLayerSetting> list8 = (from x in OtherConstructionRebarList.Select(kv8su3YXL4P)
				where x != null
				select x).ToList();
			FoundationStepAnchorSettings foundationStepAnchorSettings = SelectedGroup?.CoreRebarSettings;
			bool isTopSwap = SelectedFoundation.IsTopSwap;
			bool isBottomSwap = SelectedFoundation.IsBottomSwap;
			HashSet<FoundationGroupModel> hashSet = new HashSet<FoundationGroupModel>();
			foreach (var (foundationItemModel, foundationGroupModel2) in list)
			{
				if (foundationItemModel != null)
				{
					foundationItemModel.IsTopSwap = isTopSwap;
					foundationItemModel.IsBottomSwap = isBottomSwap;
				}
				if (foundationGroupModel2 == null || !hashSet.Add(foundationGroupModel2))
				{
					if (foundationItemModel != null)
					{
						cu7s7ppLttg(foundationItemModel, foundationGroupModel2);
					}
					continue;
				}
				if (foundationGroupModel2 != SelectedGroup)
				{
					foundationGroupModel2.TopRebarList.Clear();
					foreach (FoundationRebarSetting item in list2)
					{
						foundationGroupModel2.TopRebarList.Add(LyGsux4WVEv(item));
					}
					foundationGroupModel2.BottomRebarList.Clear();
					foreach (FoundationRebarSetting item2 in list3)
					{
						foundationGroupModel2.BottomRebarList.Add(LyGsux4WVEv(item2));
					}
					foundationGroupModel2.BottomReinforceList.Clear();
					foreach (FoundationReinforceZone item3 in list4)
					{
						foundationGroupModel2.BottomReinforceList.Add(xjVsujA3us0(item3));
					}
					foundationGroupModel2.SideVerticalRebarList.Clear();
					foreach (FoundationRebarSetting item4 in list5)
					{
						foundationGroupModel2.SideVerticalRebarList.Add(LyGsux4WVEv(item4));
					}
					foundationGroupModel2.SideHorizontalRebarList.Clear();
					foreach (FoundationRebarSetting item5 in list6)
					{
						foundationGroupModel2.SideHorizontalRebarList.Add(LyGsux4WVEv(item5));
					}
					foundationGroupModel2.ConstructionRebarList.Clear();
					foreach (FoundationChairSetting item6 in list7)
					{
						foundationGroupModel2.ConstructionRebarList.Add(SD2sucK7iva(item6));
					}
					foundationGroupModel2.OtherConstructionRebarList.Clear();
					foreach (FoundationMeshLayerSetting item7 in list8)
					{
						foundationGroupModel2.OtherConstructionRebarList.Add(kv8su3YXL4P(item7));
					}
					if (foundationStepAnchorSettings != null)
					{
						if (foundationGroupModel2.CoreRebarSettings == null)
						{
							foundationGroupModel2.CoreRebarSettings = new FoundationStepAnchorSettings();
						}
						zMhsuPxDBvb(foundationStepAnchorSettings, foundationGroupModel2.CoreRebarSettings);
					}
				}
				foreach (FoundationItemModel foundation in foundationGroupModel2.Foundations)
				{
					if (foundation != null)
					{
						foundation.IsTopSwap = isTopSwap;
						foundation.IsBottomSwap = isBottomSwap;
						cu7s7ppLttg(foundation, foundationGroupModel2);
					}
				}
			}
			KNMsOVaSSrG();
			G1Os7d8nVvP();
			Y7SsuhtKKXb();
			k8JsOvnBgVM();
			HasPendingParameterChanges = false;
			ConfigStatusMessage = $"Đã áp thông số từ {SelectedFoundation.Mark} cho {list.Count} móng được tích.";
		}
		else
		{
			System.Windows.MessageBox.Show("Vui lòng tích chọn ít nhất một móng để áp thông số thép.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void duOsuBKMVvA(string string_20, bool bool_41 = false)
	{
		try
		{
			FoundationSlabConfigData foundationSlabConfigData = JsonSerializerHelper.cGBnYC0I6N9<FoundationSlabConfigData>(File.ReadAllText(string_20, Encoding.UTF8));
			if (foundationSlabConfigData == null)
			{
				return;
			}
			if (!(foundationSlabConfigData.CoverTop <= 0.0))
			{
				CoverTop = foundationSlabConfigData.CoverTop;
			}
			if (!(foundationSlabConfigData.CoverBottom <= 0.0))
			{
				CoverBottom = foundationSlabConfigData.CoverBottom;
			}
			if (!(foundationSlabConfigData.CoverSide <= 0.0))
			{
				CoverSide = foundationSlabConfigData.CoverSide;
			}
			List<(FoundationItemModel, FoundationGroupModel)> list = ((!bool_41) ? new List<(FoundationItemModel, FoundationGroupModel)>() : qbhsOl3BCtV());
			if (!bool_41 || list.Count <= 0)
			{
				if (SelectedGroup == null)
				{
					if (SelectedFoundation != null)
					{
						SelectedFoundation.IsTopSwap = foundationSlabConfigData.IsTopSwap;
						SelectedFoundation.IsBottomSwap = foundationSlabConfigData.IsBottomSwap;
						cu7s7ppLttg(SelectedFoundation, null);
					}
					ASisuJAdRUF(foundationSlabConfigData, TopRebarList, BottomRebarList, BottomReinforceList, SideVerticalRebarList, SideHorizontalRebarList, ConstructionRebarList, OtherConstructionRebarList);
				}
				else
				{
					vtBsub7nhtg(foundationSlabConfigData, SelectedGroup);
					foreach (FoundationItemModel foundation in SelectedGroup.Foundations)
					{
						if (foundation != null)
						{
							foundation.IsTopSwap = foundationSlabConfigData.IsTopSwap;
							foundation.IsBottomSwap = foundationSlabConfigData.IsBottomSwap;
							cu7s7ppLttg(foundation, SelectedGroup);
						}
					}
					dSss1sqPaVL(SelectedGroup);
					bcAs7yg93VU(SelectedGroup.CoreRebarSettings);
					OnPropertyChanged("CoreRebarSettings");
				}
			}
			else
			{
				HashSet<FoundationGroupModel> hashSet = new HashSet<FoundationGroupModel>();
				foreach (var (foundationItemModel, foundationGroupModel2) in list)
				{
					if (foundationItemModel != null)
					{
						foundationItemModel.IsTopSwap = foundationSlabConfigData.IsTopSwap;
						foundationItemModel.IsBottomSwap = foundationSlabConfigData.IsBottomSwap;
					}
					if (foundationGroupModel2 == null || !hashSet.Add(foundationGroupModel2))
					{
						if (foundationItemModel != null)
						{
							cu7s7ppLttg(foundationItemModel, foundationGroupModel2);
						}
						continue;
					}
					vtBsub7nhtg(foundationSlabConfigData, foundationGroupModel2);
					foreach (FoundationItemModel foundation2 in foundationGroupModel2.Foundations)
					{
						if (foundation2 != null)
						{
							foundation2.IsTopSwap = foundationSlabConfigData.IsTopSwap;
							foundation2.IsBottomSwap = foundationSlabConfigData.IsBottomSwap;
							cu7s7ppLttg(foundation2, foundationGroupModel2);
						}
					}
				}
				if (SelectedGroup != null && hashSet.Contains(SelectedGroup))
				{
					dSss1sqPaVL(SelectedGroup);
					bcAs7yg93VU(SelectedGroup.CoreRebarSettings);
					OnPropertyChanged("CoreRebarSettings");
				}
			}
			KNMsOVaSSrG();
			G1Os7d8nVvP();
			Y7SsuhtKKXb();
			k8JsOvnBgVM();
			HasPendingParameterChanges = false;
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Không thể nạp file mẫu: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void eHusuGUtdEP(string string_20)
	{
		try
		{
			FoundationSlabConfigData foundationSlabConfigData = JsonSerializerHelper.cGBnYC0I6N9<FoundationSlabConfigData>(File.ReadAllText(string_20, Encoding.UTF8));
			if (foundationSlabConfigData != null)
			{
				CoverTop = foundationSlabConfigData.CoverTop;
				CoverBottom = foundationSlabConfigData.CoverBottom;
				CoverSide = foundationSlabConfigData.CoverSide;
				if (SelectedFoundation != null)
				{
					SelectedFoundation.IsTopSwap = foundationSlabConfigData.IsTopSwap;
					SelectedFoundation.IsBottomSwap = foundationSlabConfigData.IsBottomSwap;
				}
				string directoryName = Path.GetDirectoryName(string_20);
				if (SelectedFoundation != null)
				{
					string mark = SelectedFoundation.Mark;
					SelectedFoundation.Mark = foundationSlabConfigData.Mark;
					string configFolderPath = ConfigFolderPath;
					rlCsENSiUK2 = directoryName;
					Ol9s7w6LhPy(SelectedFoundation);
					SelectedFoundation.Mark = mark;
					rlCsENSiUK2 = configFolderPath;
				}
				G1Os7d8nVvP();
				Y7SsuhtKKXb();
				k8JsOvnBgVM();
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Không thể nạp file mẫu: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	public void Y7SsuhtKKXb()
	{
		ShopScheduleRows.Clear();
		FoundationItemModel selectedFoundation = SelectedFoundation;
		int ysq32baRdGY;
		double H;
		double kXr32Z6gyM2;
		double T6s32PNXEJ2;
		double sOe32coZopq;
		double Ga232T1mdPR;
		bool pmF32J8uKCA;
		double B9c32R07lqP;
		int fIo32DxaeiQ;
		if (selectedFoundation != null)
		{
			ysq32baRdGY = Math.Max(1, SelectedGroup?.Foundations?.Count ?? 1);
			double num = Math.Max(300.0, selectedFoundation.Length);
			double num2 = Math.Max(300.0, selectedFoundation.Width);
			H = Math.Max(200.0, selectedFoundation.Thickness);
			kXr32Z6gyM2 = Math.Max(20.0, CoverTop);
			T6s32PNXEJ2 = Math.Max(20.0, CoverBottom);
			double num3 = Math.Max(20.0, CoverSide);
			sOe32coZopq = Math.Max(100.0, Math.Round(num - 2.0 * num3, 0));
			Ga232T1mdPR = Math.Max(100.0, Math.Round(num2 - 2.0 * num3, 0));
			pmF32J8uKCA = selectedFoundation.DetectedPiles != null && selectedFoundation.DetectedPiles.Count > 0;
			B9c32R07lqP = (pmF32J8uKCA ? lt5s5Ilgkc2(selectedFoundation) : 0.0);
			double num4 = Math.Max(100.0, Math.Round(H - kXr32Z6gyM2 - (pmF32J8uKCA ? Math.Max(T6s32PNXEJ2, B9c32R07lqP) : T6s32PNXEJ2), 0));
			fIo32DxaeiQ = 1;
			FhKsgmkSsic("Thép dưới", "X", BottomRebarX);
			FhKsgmkSsic("Thép dưới", "Y", BottomRebarY);
			FhKsgmkSsic("Thép trên", "X", TopRebarX);
			FhKsgmkSsic("Thép trên", "Y", TopRebarY);
			FoundationRebarSetting sideHorizontalItem = SideHorizontalItem;
			if (sideHorizontalItem != null && sideHorizontalItem.IsEnabled && sideHorizontalItem.Quantity > 0)
			{
				double num5 = PKSsuwNkxuE(sideHorizontalItem.Diameter);
				double num6 = ((sideHorizontalItem.BendLength <= 0.0) ? Math.Max(150.0, 10.0 * num5) : sideHorizontalItem.BendLength);
				double cutLengthMm = 2.0 * (sOe32coZopq + Ga232T1mdPR) + 2.0 * num6;
				ShopScheduleRows.Add(new FoundationBarScheduleItem
				{
					BarNumber = fIo32DxaeiQ++,
					LayerGroup = "Đai hông ngang",
					ShapeCode = $"Đai kín ({sOe32coZopq:F0}x{Ga232T1mdPR:F0})",
					ShapeBlockName = "HT_22",
					Diameter = (sideHorizontalItem.Diameter ?? "D12"),
					DiameterMm = num5,
					SpacingMm = 200.0,
					LegAMm = Ga232T1mdPR,
					BodyBMm = sOe32coZopq,
					LegCMm = num6,
					CutLengthMm = cutLengthMm,
					CountPerFoundation = Math.Max(1, sideHorizontalItem.Quantity),
					FoundationCount = ysq32baRdGY
				});
			}
			FoundationChairSetting constructionItem = ConstructionItem;
			if (constructionItem != null && constructionItem.IsEnabled)
			{
				double diameterMm = PKSsuwNkxuE(constructionItem.Diameter);
				double num7 = ((constructionItem.Height <= 0.0) ? Math.Max(120.0, num4 - 40.0) : constructionItem.Height);
				double num8 = ((!(constructionItem.Width <= 0.0)) ? constructionItem.Width : 400.0);
				double num9 = ((constructionItem.BendLength <= 0.0) ? 250.0 : constructionItem.BendLength);
				int num10 = Math.Max(1, (int)Math.Floor(sOe32coZopq / Math.Max(300.0, constructionItem.SpacingX)));
				int num11 = Math.Max(1, (int)Math.Floor(Ga232T1mdPR / Math.Max(300.0, constructionItem.SpacingY)));
				ShopScheduleRows.Add(new FoundationBarScheduleItem
				{
					BarNumber = fIo32DxaeiQ++,
					LayerGroup = "Thép chân chó",
					ShapeCode = $"Chân chó H={num7:F0}",
					ShapeBlockName = "HT_04",
					Diameter = (constructionItem.Diameter ?? "D14"),
					DiameterMm = diameterMm,
					SpacingMm = constructionItem.SpacingX,
					LegAMm = num9 + num7,
					BodyBMm = num8,
					LegCMm = num9 + num7,
					CutLengthMm = num8 + 2.0 * num7 + 2.0 * num9,
					CountPerFoundation = Math.Max(2, num10 * num11),
					FoundationCount = ysq32baRdGY
				});
			}
			TotalFoundationRebarWeightKg = Math.Round(ShopScheduleRows.Sum((FoundationBarScheduleItem r) => r.TotalWeightKg), 2);
		}
		else
		{
			TotalFoundationRebarWeightKg = 0.0;
		}
		void FhKsgmkSsic(string string_20, string string_21, FoundationRebarSetting foundationRebarSetting_0)
		{
			if (foundationRebarSetting_0 != null && foundationRebarSetting_0.IsEnabled)
			{
				double num12 = PKSsuwNkxuE(foundationRebarSetting_0.Diameter);
				double num13 = Math.Max(50.0, foundationRebarSetting_0.Spacing);
				bool flag = string_21 == "X";
				double num14 = (flag ? sOe32coZopq : Ga232T1mdPR);
				double num15 = ((!flag) ? sOe32coZopq : Ga232T1mdPR);
				int countPerFoundation = Math.Max(2, (int)Math.Ceiling(num15 / num13) + 1);
				double num16 = Math.Round(Hvhs5yKYbLl(foundationRebarSetting_0, H, kXr32Z6gyM2, T6s32PNXEJ2, B9c32R07lqP, pmF32J8uKCA));
				if (!(num14 + 2.0 * num16 <= 11700.0) && num12 > 0.0)
				{
					double num17 = Math.Round(40.0 * num12 / 10.0, MidpointRounding.AwayFromZero) * 10.0;
					int num18 = (int)Math.Ceiling((num14 + 2.0 * num16 - 11700.0) / Math.Max(1000.0, 11700.0 - num17));
					if (num18 > 0)
					{
						num14 += (double)num18 * num17;
					}
				}
				string shapeBlockName = ((num16 <= 0.0) ? "HT_01" : "HT_04");
				string shapeCode = ((num16 <= 0.0) ? $"Thẳng ({num14:F0})" : $"U ({num16:F0}+{num14:F0}+{num16:F0})");
				ShopScheduleRows.Add(new FoundationBarScheduleItem
				{
					BarNumber = fIo32DxaeiQ++,
					LayerGroup = string_20 + " (" + string_21 + ")",
					ShapeCode = shapeCode,
					ShapeBlockName = shapeBlockName,
					Diameter = (foundationRebarSetting_0.Diameter ?? "D16"),
					DiameterMm = num12,
					SpacingMm = num13,
					LegAMm = num16,
					BodyBMm = num14,
					LegCMm = num16,
					CutLengthMm = num14 + 2.0 * num16,
					CountPerFoundation = countPerFoundation,
					FoundationCount = ysq32baRdGY
				});
			}
		}
	}

	private static double PKSsuwNkxuE(string string_20)
	{
		if (string.IsNullOrWhiteSpace(string_20))
		{
			return 16.0;
		}
		if (double.TryParse(new string(string_20.Where((char c) => char.IsDigit(c) || c == '.').ToArray()), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && !(result <= 0.0))
		{
			return result;
		}
		return 16.0;
	}

	public FoundationShopDrawingLayout JZmsuQ2cedg()
	{
		Y7SsuhtKKXb();
		FoundationShopDrawingLayout foundationShopDrawingLayout = new FoundationShopDrawingLayout();
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation != null)
		{
			double num = Math.Max(400.0, selectedFoundation.Length);
			double num2 = Math.Max(400.0, selectedFoundation.Width);
			double num3 = Math.Max(250.0, selectedFoundation.Thickness);
			FoundationStepRegion detectedLeanConcrete = selectedFoundation.DetectedLeanConcrete;
			double num4 = detectedLeanConcrete?.MinXMm ?? (0.0 - Math.Max(0.0, LeanConcreteOffsetMm));
			double num5 = detectedLeanConcrete?.MaxXMm ?? (num + Math.Max(0.0, LeanConcreteOffsetMm));
			double num6 = detectedLeanConcrete?.MinYMm ?? (0.0 - Math.Max(0.0, LeanConcreteOffsetMm));
			double num7 = detectedLeanConcrete?.MaxYMm ?? (num2 + Math.Max(0.0, LeanConcreteOffsetMm));
			double double_ = detectedLeanConcrete?.ThicknessMm ?? Math.Max(50.0, selectedFoundation.LeanConcreteThicknessMm);
			Math.Max(20.0, CoverTop);
			Math.Max(20.0, CoverBottom);
			Math.Max(20.0, CoverSide);
			double double_2 = Math.Max(80.0, Math.Min(num - 80.0, (selectedFoundation.SectionCutU <= 0.0) ? (num * 0.5) : selectedFoundation.SectionCutU));
			double double_3 = Math.Max(80.0, Math.Min(num2 - 80.0, (selectedFoundation.SectionCutV <= 0.0) ? (num2 * 0.5) : selectedFoundation.SectionCutV));
			double double_4 = Math.Max(150.0, (selectedFoundation.SectionFarClipX <= 0.0) ? (num2 * 0.55) : selectedFoundation.SectionFarClipX);
			double double_5 = Math.Max(150.0, (selectedFoundation.SectionFarClipY <= 0.0) ? (num * 0.55) : selectedFoundation.SectionFarClipY);
			int num8 = Math.Max(10, SelectedDrawingScale);
			double num9 = 2.5 * (double)num8;
			double num10 = 3.8 * (double)num8;
			double num11 = 0.8800000000000001 * (double)num8;
			double num12 = 0.5 * (double)num8;
			double num13 = 5.0 * num12;
			FoundationColumnNeck foundationColumnNeck2 = selectedFoundation.pFan2jjsKRU(IgnoreWallAsColumnNeck).FirstOrDefault();
			double num14 = Math.Round(Math.Min(num, num2) * 0.22, 0);
			bool flag = ShowShopColumnNeck && selectedFoundation.DetectedBeams != null && selectedFoundation.DetectedBeams.Any((FoundationBeamCrossing b) => b.IsAlongX && b.EntersLeft);
			bool flag2 = ShowShopColumnNeck && selectedFoundation.DetectedBeams != null && selectedFoundation.DetectedBeams.Any((FoundationBeamCrossing b) => b.IsAlongX && b.EntersRight);
			bool flag3 = ShowShopColumnNeck && selectedFoundation.DetectedBeams != null && selectedFoundation.DetectedBeams.Any((FoundationBeamCrossing b) => !b.IsAlongX && b.EntersBottom);
			bool flag4 = ShowShopColumnNeck && selectedFoundation.DetectedBeams != null && selectedFoundation.DetectedBeams.Any((FoundationBeamCrossing b) => !b.IsAlongX && b.EntersTop);
			Math.Max(Math.Max(0.0, 0.0 - num4), (!flag) ? 0.0 : num14);
			double num15 = Math.Max(Math.Max(0.0, num5 - num), flag2 ? num14 : 0.0);
			double num16 = Math.Max(Math.Max(0.0, 0.0 - num6), flag3 ? num14 : 0.0);
			double num17 = Math.Max(Math.Max(0.0, num7 - num2), flag4 ? num14 : 0.0);
			double num18 = 460.0;
			double num19 = 780.0;
			double num20 = (ShowShopGridLines ? (0.0 - num16 - num19 - num13 * 2.2) : (0.0 - num16 - num18));
			double num21 = Math.Min(0.0 - num16 - num18 - 380.0, num20 - num10 * 2.4);
			IWksurF62wP(foundationShopDrawingLayout, selectedFoundation);
			bool flag5 = selectedFoundation.ShowSectionCutX;
			bool showSectionCutY = selectedFoundation.ShowSectionCutY;
			if (!flag5 && !showSectionCutY)
			{
				flag5 = true;
			}
			double num22 = ((foundationColumnNeck2 != null && !(foundationColumnNeck2.LapMultiplier <= 0.0)) ? foundationColumnNeck2.LapMultiplier : 40.0);
			double num23 = ((foundationColumnNeck2 != null) ? Math.Round(num22 * foundationColumnNeck2.MainBarDiaMm, 0) : 640.0);
			double num24 = ((foundationColumnNeck2 != null) ? Math.Max(450.0, foundationColumnNeck2.NeckHeightMm) : 600.0);
			double num25 = ((!ShowShopColumnNeck || foundationColumnNeck2 == null) ? 450.0 : (num24 + 2.0 * num23 + 550.0));
			double num26 = num21 - num3 - num25 - 650.0;
			double num27 = num + num15 + Math.Max(RLHsufVbsQM(num6), num14) + 2350.0;
			int count = foundationShopDrawingLayout.Primitives.Count;
			if (flag5)
			{
				kFpsuIpwYd4(foundationShopDrawingLayout, selectedFoundation, 0.0, num26, num, double_3, double_4, bool_41: true, $"MC: 1-1 (TL 1:{num8})", Math.Max(100.0, 0.0 - num4), Math.Max(100.0, num5 - num), double_, num9, num10, num11, num12, num13);
			}
			Dhas7Pj1SSU(foundationShopDrawingLayout, count, "Sec1");
			int count2 = foundationShopDrawingLayout.Primitives.Count;
			if (showSectionCutY)
			{
				double double_6 = ((!flag5) ? 0.0 : num27);
				kFpsuIpwYd4(foundationShopDrawingLayout, selectedFoundation, double_6, num26, num2, double_2, double_5, bool_41: false, $"MC: 2-2 (TL 1:{num8})", Math.Max(100.0, 0.0 - num6), Math.Max(100.0, num7 - num2), double_, num9, num10, num11, num12, num13);
			}
			Dhas7Pj1SSU(foundationShopDrawingLayout, count2, "Sec2");
			int count3 = foundationShopDrawingLayout.Primitives.Count;
			if (ShowShopColumnNeck && foundationColumnNeck2 != null)
			{
				double double_7 = ((flag5 & showSectionCutY) ? (num27 + num2 + num17 + 1750.0) : (((!flag5) ? num2 : num) + num15 + 1750.0));
				double double_8 = num26 + num3 * 0.5;
				R5csuyDWWyc(foundationShopDrawingLayout, foundationColumnNeck2, double_7, double_8, num8, num9, num10, num11);
			}
			Dhas7Pj1SSU(foundationShopDrawingLayout, count3, "Neck");
			foundationShopDrawingLayout.RDDs5NDbnYB();
			wJRs7RcvmTG(foundationShopDrawingLayout, selectedFoundation, num8);
			foundationShopDrawingLayout.LockBounds = true;
			cfQsu6DBk5a(foundationShopDrawingLayout, num8);
			return foundationShopDrawingLayout;
		}
		return foundationShopDrawingLayout;
	}

	private static void cfQsu6DBk5a(FoundationShopDrawingLayout foundationShopDrawingLayout_0, int int_4)
	{
		if (foundationShopDrawingLayout_0 == null || foundationShopDrawingLayout_0.Primitives == null || foundationShopDrawingLayout_0.Primitives.Count == 0)
		{
			return;
		}
		double WDM32vGQ4Ly = double.MaxValue;
		double XPL32BjXlaR = double.MaxValue;
		double LJj32Ga6yb5 = double.MinValue;
		double dRF32hn31FN = double.MinValue;
		double num = Math.Max(10.0, int_4);
		double num2 = 1.8 * num;
		foreach (FoundationShopPrimitive primitive in foundationShopDrawingLayout_0.Primitives)
		{
			if (primitive == null || primitive.IsCanvasPreviewOnly)
			{
				continue;
			}
			switch (primitive.Kind)
			{
			case FoundationShopPrimKind.Polyline:
			case FoundationShopPrimKind.Hatch:
			case FoundationShopPrimKind.Leader:
				if (primitive.Points == null)
				{
					break;
				}
				foreach (var point in primitive.Points)
				{
					TEysgjxYlUw(point.X, point.Y);

				}
				break;
			case FoundationShopPrimKind.DimLinear:
			{
				TEysgjxYlUw(primitive.X1, primitive.Y1);
				TEysgjxYlUw(primitive.X2, primitive.Y2);
				TEysgjxYlUw(primitive.X3, primitive.Y3);
				double num14 = 0.5 * (primitive.X1 + primitive.X2);
				double num15 = 0.5 * (primitive.Y1 + primitive.Y2);
				double double_ = ((primitive.X3 > num14) ? (primitive.X3 + num2) : (primitive.X3 - num2));
				double double_2 = ((primitive.Y3 < num15) ? (primitive.Y3 - num2) : (primitive.Y3 + num2));
				TEysgjxYlUw(double_, double_2);
				break;
			}
			case FoundationShopPrimKind.Text:
			{
				double num4 = Math.Max(1.0, primitive.TextHeight);
				double num5 = (double)(primitive.Text ?? "").Length * num4 * 0.78;
				double num6;
				if (primitive.Justify == 1)
				{
					num6 = (0.0 - num5) * 0.5;
				}
				else
				{
					num6 = ((primitive.Justify != 2) ? 0.0 : (0.0 - num5));
				}
				double num7 = primitive.RotationDeg * Math.PI / 180.0;
				double num8 = Math.Cos(num7);
				double num9 = Math.Sin(num7);
				double num10 = 0.0 - num9;
				double num11 = num8;
				double[] array = new double[2]
				{
					num6,
					num6 + num5
				};
				foreach (double num12 in array)
				{
					double[] array2 = new double[2]
					{
						-0.6 * num4,
						0.6 * num4
					};
					foreach (double num13 in array2)
					{
						TEysgjxYlUw(primitive.X1 + num8 * num12 + num10 * num13, primitive.Y1 + num9 * num12 + num11 * num13);
					}
				}
				break;
			}
			case FoundationShopPrimKind.Circle:
				TEysgjxYlUw(primitive.X1 - primitive.Radius, primitive.Y1 - primitive.Radius);
				TEysgjxYlUw(primitive.X1 + primitive.Radius, primitive.Y1 + primitive.Radius);
				break;
			case FoundationShopPrimKind.Block:
			{
				double num3 = Math.Max(Math.Max(1.0, primitive.BlockScale) * 6.0, primitive.TextHeight);
				if (!string.Equals(primitive.BlockName, "HT_block_THEP", StringComparison.OrdinalIgnoreCase))
				{
					if ((primitive.BlockName ?? "").StartsWith("HT_T", StringComparison.OrdinalIgnoreCase))
					{
						num3 = Math.Max(1.0, primitive.BlockScale) * 14.0;
					}
				}
				else
				{
					num3 = Math.Max(1.0, primitive.BlockScale);
				}
				TEysgjxYlUw(primitive.X1 - num3, primitive.Y1 - num3);
				TEysgjxYlUw(primitive.X1 + num3, primitive.Y1 + num3);
				break;
			}
			case FoundationShopPrimKind.Line:
				TEysgjxYlUw(primitive.X1, primitive.Y1);
				TEysgjxYlUw(primitive.X2, primitive.Y2);
				break;
			}
		}
		if (!(WDM32vGQ4Ly >= LJj32Ga6yb5) && !(XPL32BjXlaR >= dRF32hn31FN))
		{
			double num16 = Math.Max(22.0, 2.2 * num);
			double item = WDM32vGQ4Ly - num16;
			double item2 = XPL32BjXlaR - num16;
			double item3 = LJj32Ga6yb5 + num16;
			double item4 = dRF32hn31FN + num16;
			foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
			{
				Kind = FoundationShopPrimKind.Polyline,
				Layer = "HT_net manh",
				Closed = true,
				IsDashed = true,
				IsSymbol = true,
				StrokeThickness = 0.85,
				Points = new List<(double, double)>
				{
					(item, item2),
					(item3, item2),
					(item3, item4),
					(item, item4)
				}
			});
		}
	
		void TEysgjxYlUw(double num17, double num18)
					{
						if (!double.IsNaN(num17) && !double.IsInfinity(num17) && !double.IsNaN(num18) && !double.IsInfinity(num18))
						{
							if (!(num17 >= WDM32vGQ4Ly))
							{
								WDM32vGQ4Ly = num17;
							}
							if (!(num18 >= XPL32BjXlaR))
							{
								XPL32BjXlaR = num18;
							}
							if (!(num17 <= LJj32Ga6yb5))
							{
								LJj32Ga6yb5 = num17;
							}
							if (num18 > dRF32hn31FN)
							{
								dRF32hn31FN = num18;
							}
						}
					}
	}

	private void IWksurF62wP(FoundationShopDrawingLayout foundationShopDrawingLayout_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		if (foundationShopDrawingLayout_0 != null && efj1Pjn2Mp6NNsuaeNp6_0 != null)
		{
			double num = Math.Max(400.0, efj1Pjn2Mp6NNsuaeNp6_0.Length);
			FoundationStepRegion detectedLeanConcrete = efj1Pjn2Mp6NNsuaeNp6_0.DetectedLeanConcrete;
			double num2 = detectedLeanConcrete?.MinXMm ?? (0.0 - Math.Max(100.0, LeanConcreteOffsetMm));
			double num3 = detectedLeanConcrete?.MaxXMm ?? (num + Math.Max(100.0, LeanConcreteOffsetMm));
			double num4 = Math.Round(Math.Min(num, Math.Max(400.0, efj1Pjn2Mp6NNsuaeNp6_0.Width)) * 0.22, 0);
			bool flag = ShowShopColumnNeck && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams.Any((FoundationBeamCrossing b) => b.IsAlongX && b.EntersLeft);
			bool flag2 = ShowShopColumnNeck && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams.Any((FoundationBeamCrossing b) => b.IsAlongX && b.EntersRight);
			double num5 = Math.Max(Math.Max(100.0, 0.0 - num2), flag ? num4 : 0.0);
			double num6 = Math.Max(Math.Max(100.0, num3 - num), flag2 ? num4 : 0.0);
			int count = foundationShopDrawingLayout_0.Primitives.Count;
			SeUsuXxmOVA(foundationShopDrawingLayout_0, efj1Pjn2Mp6NNsuaeNp6_0, 0.0, bool_41: false);
			Dhas7Pj1SSU(foundationShopDrawingLayout_0, count, "PlanBot");
			if ((TopRebarX != null && TopRebarX.IsEnabled) || (TopRebarY != null && TopRebarY.IsEnabled))
			{
				double double_ = num + num5 + num6 + 1950.0;
				int count2 = foundationShopDrawingLayout_0.Primitives.Count;
				SeUsuXxmOVA(foundationShopDrawingLayout_0, efj1Pjn2Mp6NNsuaeNp6_0, double_, bool_41: true);
				Dhas7Pj1SSU(foundationShopDrawingLayout_0, count2, "PlanTop");
			}
		}
	}

	private void SeUsuXxmOVA(FoundationShopDrawingLayout foundationShopDrawingLayout_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, double double_16, bool bool_41)
	{
		double num = Math.Max(400.0, efj1Pjn2Mp6NNsuaeNp6_0.Length);
		double num2 = Math.Max(400.0, efj1Pjn2Mp6NNsuaeNp6_0.Width);
		double double_17 = Math.Max(250.0, efj1Pjn2Mp6NNsuaeNp6_0.Thickness);
		double num3 = Math.Max(100.0, LeanConcreteOffsetMm);
		FoundationStepRegion detectedLeanConcrete = efj1Pjn2Mp6NNsuaeNp6_0.DetectedLeanConcrete;
		double num4 = detectedLeanConcrete?.MinXMm ?? (0.0 - num3);
		double num5 = detectedLeanConcrete?.MaxXMm ?? (num + num3);
		double num6 = detectedLeanConcrete?.MinYMm ?? (0.0 - num3);
		double num7 = detectedLeanConcrete?.MaxYMm ?? (num2 + num3);
		double double_18 = Math.Max(20.0, CoverTop);
		double double_19 = Math.Max(20.0, CoverBottom);
		double num8 = Math.Max(20.0, CoverSide);
		double num9 = Math.Max(80.0, Math.Min(num - 80.0, (efj1Pjn2Mp6NNsuaeNp6_0.SectionCutU <= 0.0) ? (num * 0.5) : efj1Pjn2Mp6NNsuaeNp6_0.SectionCutU));
		double num10 = Math.Max(80.0, Math.Min(num2 - 80.0, (efj1Pjn2Mp6NNsuaeNp6_0.SectionCutV <= 0.0) ? (num2 * 0.5) : efj1Pjn2Mp6NNsuaeNp6_0.SectionCutV));
		int num11 = Math.Max(10, SelectedDrawingScale);
		double num12 = 2.5 * (double)num11;
		double num13 = 3.8 * (double)num11;
		double num14 = 0.8800000000000001 * (double)num11;
		double num15 = 0.5 * (double)num11;
		double num16 = 5.0 * num15;
		List<FoundationColumnNeck> list = efj1Pjn2Mp6NNsuaeNp6_0.pFan2jjsKRU(IgnoreWallAsColumnNeck);
		list.FirstOrDefault();
		double num17 = Math.Round(Math.Min(num, num2) * 0.22, 0);
		bool flag = ShowShopColumnNeck && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams.Any((FoundationBeamCrossing b) => b.IsAlongX && b.EntersLeft);
		bool flag2 = ShowShopColumnNeck && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams.Any((FoundationBeamCrossing b) => b.IsAlongX && b.EntersRight);
		bool flag3 = ShowShopColumnNeck && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams.Any((FoundationBeamCrossing b) => !b.IsAlongX && b.EntersBottom);
		bool flag4 = ShowShopColumnNeck && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams.Any((FoundationBeamCrossing b) => !b.IsAlongX && b.EntersTop);
		double num18 = Math.Max(Math.Max(100.0, 0.0 - num4), (!flag) ? 0.0 : num17);
		double num19 = Math.Max(Math.Max(100.0, num5 - num), flag2 ? num17 : 0.0);
		double num20 = Math.Max(Math.Max(100.0, 0.0 - num6), (!flag3) ? 0.0 : num17);
		double num21 = Math.Max(Math.Max(100.0, num7 - num2), (!flag4) ? 0.0 : num17);
		List<(double, double)> list2 = ((detectedLeanConcrete != null) ? jPtsu1JDQ4Y(detectedLeanConcrete.OutlineVertices, num4, num6, num5, num7) : null);
		if (list2 == null)
		{
			if (efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices == null || efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices.Count < 3)
			{
				uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerDimension, double_16 + num4, num6, num5 - num4, num7 - num6, bool_41: false, 1.0);
			}
			else
			{
				List<(double, double)> list3 = FoundationPreviewBuilder.N5QijRT3XRM(efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices, 0.0 - num3);
				if (list3 == null || list3.Count < 3)
				{
					uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerDimension, double_16 + num4, num6, num5 - num4, num7 - num6, bool_41: false, 1.0);
				}
				else
				{
					List<(double, double)> list_ = list3.Select(((double X, double Y) p) => (p.X + double_16, p.Y)).ToList();
					FAosu72o3Hn(foundationShopDrawingLayout_0, CadLayerDimension, list_, bool_41: false, 1.0);
				}
			}
		}
		else
		{
			List<(double, double)> list_2 = list2.Select(((double X, double Y) p) => (p.X + double_16, p.Y)).ToList();
			FAosu72o3Hn(foundationShopDrawingLayout_0, CadLayerDimension, list_2, bool_41: false, 1.0);
		}
		List<(double, double)> list4 = jPtsu1JDQ4Y(efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices, 0.0, 0.0, num, num2);
		if (list4 == null)
		{
			uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerConcrete, double_16, 0.0, num, num2, bool_41: false, 2.0);
		}
		else
		{
			List<(double, double)> list_3 = list4.Select(((double X, double Y) p) => (p.X + double_16, p.Y)).ToList();
			FAosu72o3Hn(foundationShopDrawingLayout_0, CadLayerConcrete, list_3, bool_41: false, 2.0);
		}
		if (ShowShopColumnNeck && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams.Count > 0)
		{
			foreach (FoundationBeamCrossing detectedBeam in efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams)
			{
				if (detectedBeam.IsAlongX)
				{
					double num22 = Math.Max(0.0, detectedBeam.CenterCoordMm - detectedBeam.WidthMm * 0.5);
					double num23 = Math.Min(num2, detectedBeam.CenterCoordMm + detectedBeam.WidthMm * 0.5);
					if (detectedBeam.EntersLeft)
					{
						AddLine(foundationShopDrawingLayout_0, "HT_net thay", double_16 - num17, num22, double_16, num22, dashed: false, center: false, 1.1);
						AddLine(foundationShopDrawingLayout_0, "HT_net thay", double_16 - num17, num23, double_16, num23, dashed: false, center: false, 1.1);
						O3csuYisvxA(foundationShopDrawingLayout_0, CadLayerDimension, double_16 - num17, num22, double_16 - num17, num23);
					}
					if (detectedBeam.EntersRight)
					{
						AddLine(foundationShopDrawingLayout_0, "HT_net thay", double_16 + num, num22, double_16 + num + num17, num22, dashed: false, center: false, 1.1);
						AddLine(foundationShopDrawingLayout_0, "HT_net thay", double_16 + num, num23, double_16 + num + num17, num23, dashed: false, center: false, 1.1);
						O3csuYisvxA(foundationShopDrawingLayout_0, CadLayerDimension, double_16 + num + num17, num22, double_16 + num + num17, num23);
					}
				}
				else
				{
					double num24 = Math.Max(0.0, detectedBeam.CenterCoordMm - detectedBeam.WidthMm * 0.5);
					double num25 = Math.Min(num, detectedBeam.CenterCoordMm + detectedBeam.WidthMm * 0.5);
					if (detectedBeam.EntersBottom)
					{
						AddLine(foundationShopDrawingLayout_0, "HT_net thay", double_16 + num24, 0.0 - num17, double_16 + num24, 0.0, dashed: false, center: false, 1.1);
						AddLine(foundationShopDrawingLayout_0, "HT_net thay", double_16 + num25, 0.0 - num17, double_16 + num25, 0.0, dashed: false, center: false, 1.1);
						O3csuYisvxA(foundationShopDrawingLayout_0, CadLayerDimension, double_16 + num24, 0.0 - num17, double_16 + num25, 0.0 - num17);
					}
					if (detectedBeam.EntersTop)
					{
						AddLine(foundationShopDrawingLayout_0, "HT_net thay", double_16 + num24, num2, double_16 + num24, num2 + num17, dashed: false, center: false, 1.1);
						AddLine(foundationShopDrawingLayout_0, "HT_net thay", double_16 + num25, num2, double_16 + num25, num2 + num17, dashed: false, center: false, 1.1);
						O3csuYisvxA(foundationShopDrawingLayout_0, CadLayerDimension, double_16 + num24, num2 + num17, double_16 + num25, num2 + num17);
					}
				}
			}
		}
		if (ShowShopPiles && efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles != null)
		{
			foreach (FoundationPileInfo detectedPile in efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles)
			{
				double num26 = double_16 + detectedPile.CenterXMm;
				double centerYMm = detectedPile.CenterYMm;
				double double_20 = num26 - detectedPile.WidthXMm * 0.5;
				double double_21 = centerYMm - detectedPile.WidthYMm * 0.5;
				if (!detectedPile.IsCircular)
				{
					uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerPile, double_20, double_21, detectedPile.WidthXMm, detectedPile.WidthYMm, bool_41: true);
					AddLine(foundationShopDrawingLayout_0, CadLayerGrid, num26 - detectedPile.WidthXMm * 0.6, centerYMm, num26 + detectedPile.WidthXMm * 0.6, centerYMm, dashed: false, center: true, 0.8);
					AddLine(foundationShopDrawingLayout_0, CadLayerGrid, num26, centerYMm - detectedPile.WidthYMm * 0.6, num26, centerYMm + detectedPile.WidthYMm * 0.6, dashed: false, center: true, 0.8);
					continue;
				}
				double num27 = detectedPile.WidthXMm * 0.5;
				foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
				{
					Kind = FoundationShopPrimKind.Circle,
					Layer = CadLayerPile,
					X1 = num26,
					Y1 = centerYMm,
					Radius = num27,
					IsDashed = true,
					StrokeThickness = 1.2
				});
				AddLine(foundationShopDrawingLayout_0, CadLayerGrid, num26 - num27 * 1.18, centerYMm, num26 + num27 * 1.18, centerYMm, dashed: false, center: true, 0.8);
				AddLine(foundationShopDrawingLayout_0, CadLayerGrid, num26, centerYMm - num27 * 1.18, num26, centerYMm + num27 * 1.18, dashed: false, center: true, 0.8);
			}
		}
		if (ShowShopColumnNeck && list.Count > 0)
		{
			foreach (FoundationColumnNeck item5 in list)
			{
				double double_22 = double_16 + item5.CenterXMm - item5.WidthXMm * 0.5;
				double double_23 = item5.CenterYMm - item5.WidthYMm * 0.5;
				List<(double, double)> list5 = jPtsu1JDQ4Y(item5.OutlineVertices, item5.CenterXMm - item5.WidthXMm * 0.5, item5.CenterYMm - item5.WidthYMm * 0.5, item5.CenterXMm + item5.WidthXMm * 0.5, item5.CenterYMm + item5.WidthYMm * 0.5);
				if (list5 == null)
				{
					uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerText, double_22, double_23, item5.WidthXMm, item5.WidthYMm, bool_41: false, 1.8);
				}
				else
				{
					List<(double, double)> list_4 = list5.Select(((double X, double Y) p) => (p.X + double_16, p.Y)).ToList();
					FAosu72o3Hn(foundationShopDrawingLayout_0, CadLayerText, list_4, bool_41: false, 1.8);
				}
				caRsug7fm9a(foundationShopDrawingLayout_0, CadLayerHatch, double_22, double_23, item5.WidthXMm, item5.WidthYMm, "ANSI31", 18.0);
			}
		}
		FoundationRebarSetting foundationRebarSetting2 = ((!bool_41) ? BottomRebarX : TopRebarX);
		FoundationRebarSetting foundationRebarSetting3 = (bool_41 ? TopRebarY : BottomRebarY);
		bool bool_42;
		double double_24 = ((!(bool_42 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles.Count > 0)) ? 0.0 : lt5s5Ilgkc2(efj1Pjn2Mp6NNsuaeNp6_0));
		double double_25 = Math.Max(60.0, 2.2 * num12);
		List<(double, double)> list6 = new List<(double, double)>();
		List<(double, double)> list7 = new List<(double, double)>();
		if (ShowShopColumnNeck && list.Count > 0)
		{
			foreach (FoundationColumnNeck item6 in list)
			{
				list6.Add((item6.CenterXMm - item6.WidthXMm * 0.5, item6.CenterXMm + item6.WidthXMm * 0.5));
				list7.Add((item6.CenterYMm - item6.WidthYMm * 0.5, item6.CenterYMm + item6.WidthYMm * 0.5));
			}
		}
		double num28 = SX5su0lTpip((!bool_41) ? (num2 * 0.14) : (num2 * 0.25), num8 + 70.0, num2 - num8 - 70.0, list7, double_25);
		double num29 = SX5su0lTpip(bool_41 ? (num * 0.36) : (num * 0.6), num8 + 90.0, num - num8 - 90.0, list6, double_25);
		(double, double) tuple = OvWsu2G5dWh(efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices, num28, bool_41: true, num8, num, num2);
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		(double, double) tuple2 = OvWsu2G5dWh(efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices, num29, bool_41: false, num8, num, num2);
		double item3 = tuple2.Item1;
		double item4 = tuple2.Item2;
		double num30 = Math.Min(165.0, Math.Max(95.0, Math.Min(num, num2) * 0.09));
		double num31 = Hvhs5yKYbLl(foundationRebarSetting2, double_17, double_18, double_19, double_24, bool_42);
		double num32 = Hvhs5yKYbLl(foundationRebarSetting3, double_17, double_18, double_19, double_24, bool_42);
		bool flag5 = num31 > 0.0;
		bool flag6 = num32 > 0.0;
		double num33 = (bool_41 ? (-1.0) : 1.0);
		double num34 = ((!bool_41) ? (-1.0) : 1.0);
		DELsuqygPYN(bool_41: !bool_41, list_7: (!flag5) ? new List<(double, double)>
		{
			(double_16 + item, num28),
			(double_16 + item2, num28)
		} : new List<(double, double)>
		{
			(double_16 + item, num28 + num33 * num30),
			(double_16 + item, num28),
			(double_16 + item2, num28),
			(double_16 + item2, num28 + num33 * num30)
		}, foundationShopDrawingLayout_0: foundationShopDrawingLayout_0, string_20: CadLayerRebarMain, double_16: PKSsuwNkxuE(foundationRebarSetting2?.Diameter), double_17: 2.2);
		DELsuqygPYN(list_7: flag6 ? new List<(double, double)>
		{
			(double_16 + num29 + num34 * num30, item3),
			(double_16 + num29, item3),
			(double_16 + num29, item4),
			(double_16 + num29 + num34 * num30, item4)
		} : new List<(double, double)>
		{
			(double_16 + num29, item3),
			(double_16 + num29, item4)
		}, foundationShopDrawingLayout_0: foundationShopDrawingLayout_0, string_20: CadLayerRebarMain, double_16: PKSsuwNkxuE(foundationRebarSetting3?.Diameter), double_17: 2.2);
		double num35 = num12 * 0.78;
		double num36 = num35 * 0.5 + 0.8 * (double)num11;
		List<(double, double)> list_5 = new List<(double, double)>(list7) { (num28 - num35 * 3.0, num28 + num35 * 3.0) };
		double num37 = SX5su0lTpip((item3 + item4) * 0.5, item3 + num35 * 2.5, item4 - num35 * 2.5, list_5, num35 * 2.2);
		List<(double, double)> list_6 = new List<(double, double)>(list6) { (num29 - num35 * 2.0, num29 + num35 * 2.0) };
		double num38 = SX5su0lTpip((item + item2) * 0.5, item + num35 * 2.5, item2 - num35 * 2.5, list_6, num35 * 2.2);
		double value = Math.Round(item2 - item, 0);
		double value2 = Math.Round(item4 - item3, 0);
		AddText(foundationShopDrawingLayout_0, CadLayerRebarMain, double_16 + num38, num28 + (bool_41 ? num36 : (0.0 - num36)), $"{value:F0}", num35, 1);
		if (flag5)
		{
			AddText(foundationShopDrawingLayout_0, CadLayerRebarMain, double_16 + item - num36, num28 + num33 * num30 * 0.5, $"{num31:F0}", num35, 1, 90.0);
			AddText(foundationShopDrawingLayout_0, CadLayerRebarMain, double_16 + item2 + num36, num28 + num33 * num30 * 0.5, $"{num31:F0}", num35, 1, 90.0);
		}
		AddText(foundationShopDrawingLayout_0, CadLayerRebarMain, double_16 + num29 + ((!bool_41) ? num36 : (0.0 - num36)), num37, $"{value2:F0}", num35, 1, 90.0);
		if (flag6)
		{
			AddText(foundationShopDrawingLayout_0, CadLayerRebarMain, double_16 + num29 + num34 * num30 * 0.5, item3 - num36, $"{num32:F0}", num35, 1);
			AddText(foundationShopDrawingLayout_0, CadLayerRebarMain, double_16 + num29 + num34 * num30 * 0.5, item4 + num36, $"{num32:F0}", num35, 1);
		}
		if (ShowShopRebarTags)
		{
			string string_;
			if (foundationRebarSetting2 != null)
			{
				string_ = $"{TMusu8n0FMj(foundationRebarSetting2.Diameter)}a{foundationRebarSetting2.Spacing:F0}";
			}
			else
			{
				string_ = ((!bool_41) ? "Ø12a150" : "Ø12a120");
			}
			string string_2;
			if (foundationRebarSetting3 != null)
			{
				string_2 = $"{TMusu8n0FMj(foundationRebarSetting3.Diameter)}a{foundationRebarSetting3.Spacing:F0}";
			}
			else
			{
				string_2 = ((!bool_41) ? "Ø12a150" : "Ø12a120");
			}
			string string_3 = (bool_41 ? "1" : "3");
			string string_4 = ((!bool_41) ? "4" : "2");
			double num39 = ((ShowShopColumnNeck && list.Count > 0) ? list.Average((FoundationColumnNeck c) => c.CenterXMm) : (num * 0.5));
			bool flag7 = num29 >= num39;
			List<(double, double)> list_7 = new List<(double, double)>(list7)
			{
				(num28 - num12 * 2.5, num28 + num12 * 2.5),
				(num37 - num35 * 3.0, num37 + num35 * 3.0)
			};
			double num40 = SX5su0lTpip(num2 * 0.36, item3 + num12 * 1.5, item4 - num12 * 1.5, list_7, num12 * 1.2);
			double double_26 = double_16 + num29 + ((!flag7) ? (-1.0) : 1.0) * Math.Max(40.0, 0.8 * (double)num11);
			z4Bsu4TARDJ(foundationShopDrawingLayout_0, double_16 + num29, num40, double_26, num40, string_3, string_2, num14, num12 * 0.85, flag7);
			bool flag8 = !bool_41;
			List<(double, double)> list_8 = new List<(double, double)>(list6)
			{
				(num29 - num12 * 2.0, num29 + num12 * 2.0),
				(num38 - num35 * 3.0, num38 + num35 * 3.0)
			};
			double num41 = SX5su0lTpip(num * 0.3, item + num12 * 1.5, item2 - num12 * 1.5, list_8, num12 * 1.2);
			double num42 = double_16 + num41;
			double double_27 = num28 + (flag8 ? 1.0 : (-1.0)) * Math.Max(80.0, 1.6 * num12);
			bool bool_43 = num41 >= num39;
			z4Bsu4TARDJ(foundationShopDrawingLayout_0, num42, num28, num42, double_27, string_4, string_, num14, num12 * 0.85, bool_43);
		}
		double num43 = Math.Max(80.0, ShopDimOffsetMm);
		double num44 = num43 + Math.Max(80.0, ShopDimRowSpacingMm);
		double num45 = num44 + 190.0;
		double num46 = num44 + 310.0;
		if (ShowShopGridLines)
		{
			foreach (FoundationGridLine detectedGrid in efj1Pjn2Mp6NNsuaeNp6_0.DetectedGrids)
			{
				if (!detectedGrid.IsAlongX)
				{
					double num47 = 0.0 - num20 - num46;
					double num48 = num2 + num21 + num46;
					AddLine(foundationShopDrawingLayout_0, CadLayerGrid, double_16 + detectedGrid.CoordMm, num47, double_16 + detectedGrid.CoordMm, num48, dashed: false, center: true, 0.9);
					swTsuKSuGrU(foundationShopDrawingLayout_0, double_16 + detectedGrid.CoordMm, num48 + num16, detectedGrid.Name, num15, num16, num12);
					swTsuKSuGrU(foundationShopDrawingLayout_0, double_16 + detectedGrid.CoordMm, num47 - num16, detectedGrid.Name, num15, num16, num12);
				}
				else
				{
					double num49 = double_16 - num18 - num46;
					double num50 = double_16 + num + num19 + num46;
					AddLine(foundationShopDrawingLayout_0, CadLayerGrid, num49, detectedGrid.CoordMm, num50, detectedGrid.CoordMm, dashed: false, center: true, 0.9);
					swTsuKSuGrU(foundationShopDrawingLayout_0, num49 - num16, detectedGrid.CoordMm, detectedGrid.Name, num15, num16, num12);
					swTsuKSuGrU(foundationShopDrawingLayout_0, num50 + num16, detectedGrid.CoordMm, detectedGrid.Name, num15, num16, num12);
				}
			}
		}
		if (ShowShopDimensions)
		{
			List<double> list8 = new List<double>
			{
				double_16 + num4,
				double_16,
				double_16 + num,
				double_16 + num5
			};
			foreach (FoundationGridLine item7 in efj1Pjn2Mp6NNsuaeNp6_0.DetectedGrids.Where((FoundationGridLine x) => !x.IsAlongX))
			{
				list8.Add(double_16 + item7.CoordMm);
			}
			Px0sutvG13H(foundationShopDrawingLayout_0, list8, 0.0, 0.0 - num20 - num43, num12);
			MAvsupJedr7(foundationShopDrawingLayout_0, double_16, 0.0, double_16 + num, 0.0, double_16 + num * 0.5, 0.0 - num20 - num44, $"{num:F0}", num12);
			List<double> list9 = new List<double>
			{
				double_16,
				double_16 + num
			};
			foreach (FoundationPileInfo detectedPile2 in efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles)
			{
				list9.Add(double_16 + detectedPile2.CenterXMm);
			}
			foreach (FoundationGridLine item8 in efj1Pjn2Mp6NNsuaeNp6_0.DetectedGrids.Where((FoundationGridLine x) => !x.IsAlongX))
			{
				list9.Add(double_16 + item8.CoordMm);
			}
			Px0sutvG13H(foundationShopDrawingLayout_0, list9, num2, num2 + num21 + num43, num12);
			List<double> list10 = new List<double>
			{
				double_16,
				double_16 + num
			};
			foreach (FoundationGridLine item9 in efj1Pjn2Mp6NNsuaeNp6_0.DetectedGrids.Where((FoundationGridLine x) => !x.IsAlongX))
			{
				list10.Add(double_16 + item9.CoordMm);
			}
			if (list10.Count <= 2)
			{
				MAvsupJedr7(foundationShopDrawingLayout_0, double_16, num2, double_16 + num, num2, double_16 + num * 0.5, num2 + num21 + num44, $"{num:F0}", num12);
			}
			else
			{
				Px0sutvG13H(foundationShopDrawingLayout_0, list10, num2, num2 + num21 + num44, num12);
			}
			List<double> list_9 = new List<double> { num6, 0.0, num2, num7 };
			I6WsuzdA2d0(foundationShopDrawingLayout_0, list_9, double_16, double_16 - num18 - num43, num12);
			MAvsupJedr7(foundationShopDrawingLayout_0, double_16, 0.0, double_16, num2, double_16 - num18 - num44, num2 * 0.5, $"{num2:F0}", num12);
			List<double> list11 = new List<double> { 0.0, num2 };
			foreach (FoundationPileInfo detectedPile3 in efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles)
			{
				list11.Add(detectedPile3.CenterYMm);
			}
			I6WsuzdA2d0(foundationShopDrawingLayout_0, list11, double_16 + num, double_16 + num + num19 + num43, num12);
			MAvsupJedr7(foundationShopDrawingLayout_0, double_16 + num, 0.0, double_16 + num, num2, double_16 + num + num19 + num44, num2 * 0.5, $"{num2:F0}", num12);
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.ShowSectionCutX)
		{
			AddLine(foundationShopDrawingLayout_0, CadLayerGrid, double_16 - num18 - num45, num10, double_16 + num + num19 + num45, num10, dashed: false, center: true, 0.9);
			B5Jsuk3nVUy(foundationShopDrawingLayout_0, double_16 - num18 - num45, double_16 + num + num19 + num45, num10, "1", efj1Pjn2Mp6NNsuaeNp6_0.SectionLookSignX, num14, num12);
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.ShowSectionCutY)
		{
			AddLine(foundationShopDrawingLayout_0, CadLayerGrid, double_16 + num9, 0.0 - num20 - num45, double_16 + num9, num2 + num21 + num45, dashed: false, center: true, 0.9);
			IXTsuA1qCdL(foundationShopDrawingLayout_0, double_16 + num9, 0.0 - num20 - num45, num2 + num21 + num45, "2", efj1Pjn2Mp6NNsuaeNp6_0.SectionLookSignY, num14, num12);
		}
		double num51 = (ShowShopGridLines ? (0.0 - num20 - num46 - num16 * 2.2) : (0.0 - num20 - num44));
		double double_28 = Math.Min(0.0 - num20 - num44 - 380.0, num51 - num13 * 2.4);
		string value3 = (bool_41 ? (efj1Pjn2Mp6NNsuaeNp6_0.Mark + "  THÉP MÓNG LỚP TRÊN") : (efj1Pjn2Mp6NNsuaeNp6_0.Mark + "  THÉP MÓNG LỚP DƯỚI"));
		sQwsuagCwvJ(foundationShopDrawingLayout_0, double_16 + num * 0.5, double_28, $"{value3} (TL 1:{num11})", num13, num14);
	}

	private static double SX5su0lTpip(double double_16, double double_17, double double_18, List<(double, double)> list_7, double double_19)
	{
		_003C_003Ec__DisplayClass558_0 obj = new _003C_003Ec__DisplayClass558_0();
		obj.min = double_17;
		obj.max = double_18;
		obj.mHT32IGm04c = list_7;
		obj.L1x32yCouYN = double_19;
		if (!(obj.max >= obj.min))
		{
			double max = obj.min;
			obj.min = obj.max;
			obj.max = max;
		}
		double num = obj.iFq322XgVoj(double_16);
		if (!obj.x0M32fCRDSO(num))
		{
			List<double> list = new List<double>();
			if (obj.mHT32IGm04c != null)
			{
				foreach (var item in obj.mHT32IGm04c)
				{
					list.Add(Math.Min(item.Item1, item.Item2) - obj.L1x32yCouYN - 1.0);
					list.Add(Math.Max(item.Item1, item.Item2) + obj.L1x32yCouYN + 1.0);
				}
			}
			int num2 = 24;
			for (int i = 0; i <= num2; i++)
			{
				list.Add(obj.min + (obj.max - obj.min) * (double)i / (double)num2);
			}
			double num3 = double.NaN;
			double num4 = double.MaxValue;
			foreach (double item2 in list)
			{
				if (!(item2 < obj.min - 1E-06) && !(item2 > obj.max + 1E-06) && obj.x0M32fCRDSO(item2))
				{
					double num5 = Math.Abs(item2 - num);
					if (num5 < num4)
					{
						num4 = num5;
						num3 = item2;
					}
				}
			}
			return Math.Round((!double.IsNaN(num3)) ? num3 : num, 0);
		}
		return Math.Round(num, 0);
	}

	private static (double, double) OvWsu2G5dWh(List<(double, double)> list_7, double double_16, bool bool_41, double double_17, double double_18, double double_19)
	{
		double val = ((!bool_41) ? double_19 : double_18) - double_17;
		if (list_7 == null || list_7.Count < 3)
		{
			return (double_17, Math.Max(double_17 + 100.0, val));
		}
		List<double> list = new List<double>();
		int count = list_7.Count;
		for (int i = 0; i < count; i++)
		{
			(double, double) tuple = list_7[i];
			(double, double) tuple2 = list_7[(i + 1) % count];
			double num;
			if (!bool_41)
			{
				(num, _) = tuple;
			}
			else
			{
				num = tuple.Item2;
			}
			double num2 = num;
			double num3;
			if (!bool_41)
			{
				(num3, _) = tuple2;
			}
			else
			{
				num3 = tuple2.Item2;
			}
			double num4 = num3;
			double num5;
			if (bool_41)
			{
				(num5, _) = tuple;
			}
			else
			{
				num5 = tuple.Item2;
			}
			double num6 = num5;
			double num7;
			if (bool_41)
			{
				(num7, _) = tuple2;
			}
			else
			{
				num7 = tuple2.Item2;
			}
			double num8 = num7;
			if ((!(num2 > double_16) && !(num4 <= double_16)) || (!(num4 > double_16) && num2 > double_16))
			{
				double num9 = (double_16 - num2) / (num4 - num2);
				list.Add(num6 + num9 * (num8 - num6));
			}
		}
		if (list.Count >= 2)
		{
			list.Sort();
			double num10 = Math.Round(list.First() + double_17, 0);
			double num11 = Math.Round(list.Last() - double_17, 0);
			if (num11 > num10 + 80.0)
			{
				return (num10, num11);
			}
			return (double_17, Math.Max(double_17 + 100.0, val));
		}
		return (double_17, Math.Max(double_17 + 100.0, val));
	}

	private static double RLHsufVbsQM(double double_16)
	{
		return Math.Max(100.0, 0.0 - double_16);
	}

	private void kFpsuIpwYd4(FoundationShopDrawingLayout foundationShopDrawingLayout_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, double double_16, double double_17, double double_18, double double_19, double double_20, bool bool_41, string string_20, double double_21, double double_22, double double_23, double double_24, double double_25, double double_26, double double_27, double double_28)
	{
		double num = Math.Max(250.0, efj1Pjn2Mp6NNsuaeNp6_0.Thickness);
		double num2 = Math.Max(20.0, CoverTop);
		double num3 = Math.Max(20.0, CoverBottom);
		double num4 = Math.Max(20.0, CoverSide);
		uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerHatch, double_16 - double_21, double_17 - double_23, double_18 + double_21 + double_22, double_23, bool_41: false, 0.85);
		caRsug7fm9a(foundationShopDrawingLayout_0, CadLayerHatch, double_16 - double_21, double_17 - double_23, double_18 + double_21 + double_22, double_23, "AR-CONC", 0.35);
		uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerConcrete, double_16, double_17, double_18, num, bool_41: false, 2.0);
		List<FoundationColumnNeck> list = efj1Pjn2Mp6NNsuaeNp6_0.pFan2jjsKRU(IgnoreWallAsColumnNeck);
		FoundationColumnNeck foundationColumnNeck2 = null;
		double num5 = 600.0;
		double num6 = 40.0;
		double num7 = 640.0;
		double num8 = double_17 + num;
		if (ShowShopColumnNeck && list.Count > 0)
		{
			foreach (FoundationColumnNeck item11 in list)
			{
				double num9 = Math.Abs(((!bool_41) ? item11.CenterXMm : item11.CenterYMm) - double_19);
				double num10 = ((!bool_41) ? item11.WidthXMm : item11.WidthYMm) * 0.5;
				if (!(num9 <= double_20 + num10))
				{
					continue;
				}
				if (foundationColumnNeck2 == null)
				{
					foundationColumnNeck2 = item11;
				}
				double num11 = ((!bool_41) ? item11.CenterYMm : item11.CenterXMm);
				double num12 = ((!bool_41) ? item11.WidthYMm : item11.WidthXMm);
				double num13 = Math.Max(450.0, item11.NeckHeightMm);
				num5 = num13;
				double num14 = Math.Max(12.0, item11.MainBarDiaMm);
				num6 = ((item11.LapMultiplier <= 0.0) ? 40.0 : item11.LapMultiplier);
				num7 = Math.Round(num6 * num14, 0);
				double num15 = double_16 + num11 - num12 * 0.5;
				double num16 = double_16 + num11 + num12 * 0.5;
				double gpF32Eb8Q8h = double_17 + num;
				double num17 = gpF32Eb8Q8h + num13;
				if (!(num17 <= num8))
				{
					num8 = num17;
				}
				AddLine(foundationShopDrawingLayout_0, CadLayerText, num15, gpF32Eb8Q8h, num15, num17, dashed: false, center: false, 1.6);
				AddLine(foundationShopDrawingLayout_0, CadLayerText, num16, gpF32Eb8Q8h, num16, num17, dashed: false, center: false, 1.6);
				O3csuYisvxA(foundationShopDrawingLayout_0, CadLayerDimension, num15 - 45.0, num17, num16 + 45.0, num17);
				double num18 = gpF32Eb8Q8h + num13 * 0.72;
				string string_21 = (string.IsNullOrWhiteSpace(item11.Mark) ? "C1" : item11.Mark);
				AddLine(foundationShopDrawingLayout_0, CadLayerDimension, num15 - 110.0, num18, num15 - 15.0, num18, dashed: false, center: false, 1.1);
				AddLine(foundationShopDrawingLayout_0, CadLayerDimension, num16 + 15.0, num18, num16 + 110.0, num18, dashed: false, center: false, 1.1);
				B5Jsuk3nVUy(foundationShopDrawingLayout_0, num15 - 110.0, num16 + 110.0, num18, string_21, 1, double_26 * 0.85, double_24 * 0.85);
				int num19 = Math.Max(2, bool_41 ? item11.BarsAlongX : item11.BarsAlongY);
				double num20 = Math.Max(20.0, item11.CoverMm);
				bool flag;
				double num21 = ((flag = efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles.Count > 0) ? lt5s5Ilgkc2(efj1Pjn2Mp6NNsuaeNp6_0) : 0.0);
				double item = double_17 + Math.Max(num3, (!flag) ? num3 : (num21 + 10.0)) + 26.0;
				double num22 = num15 + num20 + num14 * 0.5;
				double num23 = num16 - num20 - num14 * 0.5;
				if (!(num23 > num22 + 30.0))
				{
					num22 = num15 + 30.0;
					num23 = num16 - 30.0;
				}
				double num24 = Math.Min(210.0, Math.Max(120.0, num12 * 0.45));
				double num25 = 26.0;
				List<double> list2 = new List<double>();
				for (int i = 0; i < num19; i++)
				{
					double num26 = ((num19 != 1) ? ((double)i / (double)(num19 - 1)) : 0.5);
					double num27 = Math.Round(num22 + num26 * (num23 - num22), 0);
					list2.Add(num27);
					bool flag2 = ((num19 < 3) ? (i == 0) : (i == 0 || i == num19 - 1));
					double num28 = num17 + (flag2 ? (2.0 * num7) : num7);
					if (!(num28 <= num8))
					{
						num8 = num28;
					}
					double num29;
					if (i != 0)
					{
						num29 = ((i != num19 - 1) ? (-1.0) : 1.0);
					}
					else
					{
						num29 = -1.0;
					}
					double num30 = ((i == num19 - 1 && num19 >= 2) ? (-1.0) : 1.0);
					DELsuqygPYN(foundationShopDrawingLayout_0, "HT_ThepCot", new List<(double, double)>
					{
						(num27 + num29 * num24, item),
						(num27, item),
						(num27, num28),
						(num27 - num30 * num25, num28 - num25)
					}, num14, 1.9);
				}
				bool flag3 = item11 == foundationColumnNeck2;
				if ((ShowShopDimensions & flag3) && list2.Count >= 2)
				{
					Px0sutvG13H(foundationShopDrawingLayout_0, list2, num17 + num7 + 40.0, num17 + num7 + 90.0, double_24 * 0.78);
				}
				double num31 = Math.Max(100.0, item11.StirrupSpacingMm);
				List<double> list3 = new List<double>();
				double num32 = double_17 + Math.Max(num3, flag ? (num21 + 10.0) : num3) + 110.0;
				double num33 = gpF32Eb8Q8h - 50.0;
				if (!(num33 <= num32 + 20.0))
				{
					for (int j = 0; j < 3; j++)
					{
						list3.Add(num32 + (num33 - num32) * (double)j / 2.0);
					}
				}
				for (double num34 = gpF32Eb8Q8h + 50.0; num34 <= num17 - 55.0; num34 += num31)
				{
					list3.Add(num34);
				}
				foreach (double item12 in list3)
				{
					AddLine(foundationShopDrawingLayout_0, CadLayerRebarStirrup, num22 - 8.0, item12, num23 + 8.0, item12, dashed: false, center: false, 1.3);
					foreach (double item13 in list2)
					{
						AddLine(foundationShopDrawingLayout_0, CadLayerDimension, item13 - 14.0, item12 - 14.0, item13 + 14.0, item12 + 14.0, dashed: false, center: false, 0.85);
					}
				}
				if (!(ShowShopRebarTags & flag3))
				{
					continue;
				}
				double num35 = double_24 * 0.82;
				double num36 = (double)Math.Max(10, SelectedDrawingScale) * 0.8;
				string text = $"THÉP CHỜ {item11.TotalMainBars}Ø{item11.MainBarDiaMm:F0}";
				string text2 = $"ĐAI Ø{item11.StirrupDiaMm:F0}a{item11.StirrupSpacingMm:F0}";
				double num37 = (double)Math.Max(text.Length, text2.Length) * num35 * 0.72;
				double num38 = num16 + num36 * 1.5;
				double x = num38 + num37 + num36;
				double num39 = num17 + num7 * 0.55;
				AddLine(foundationShopDrawingLayout_0, CadLayerDimension, list2.First(), num39, x, num39, dashed: false, center: false, 0.85);
				foreach (double item14 in list2)
				{
					AddLine(foundationShopDrawingLayout_0, CadLayerDimension, item14 - 14.0, num39 - 14.0, item14 + 14.0, num39 + 14.0, dashed: false, center: false, 0.9);
				}
				AddText(foundationShopDrawingLayout_0, CadLayerText, num38, num39 + num36 + num35 * 0.5, text, num35);
				double XC032oEeoJI = Math.Min(num17 - num35 * 1.5, gpF32Eb8Q8h + Math.Max(260.0, num13 * 0.52));
				XC032oEeoJI = Math.Min(XC032oEeoJI, num39 - 2.5 * double_24);
				double num40 = (from v in list3
					where v > gpF32Eb8Q8h
					orderby Math.Abs(v - XC032oEeoJI)
					select v).FirstOrDefault();
				if (!(num40 <= gpF32Eb8Q8h))
				{
					XC032oEeoJI = num40;
				}
				AddLine(foundationShopDrawingLayout_0, CadLayerDimension, num23 - 20.0, XC032oEeoJI, x, XC032oEeoJI, dashed: false, center: false, 0.85);
				AddText(foundationShopDrawingLayout_0, CadLayerText, num38, XC032oEeoJI + num36 + num35 * 0.5, text2, num35);
			}
		}
		double num41 = Math.Round(Math.Max(60.0, Math.Min(1.2 * double_24, double_18 * 0.08)), 0);
		double num42 = Math.Round(num * 0.65, 0);
		double num43 = double_17 + num - num42;
		double num44 = double_17 + num;
		if (efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams.Count > 0)
		{
			FoundationBeamCrossing foundationBeamCrossing2 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedBeams.FirstOrDefault((FoundationBeamCrossing b) => b.IsAlongX == bool_41);
			if (foundationBeamCrossing2 != null)
			{
				num43 = double_17 + Math.Max(100.0, foundationBeamCrossing2.BottomZFromCapBaseMm);
				num44 = double_17 + Math.Min(num, foundationBeamCrossing2.TopZFromCapBaseMm);
			}
		}
		AddLine(foundationShopDrawingLayout_0, CadLayerConcrete, double_16 - num41, num44, double_16, num44, dashed: false, center: false, 1.3);
		AddLine(foundationShopDrawingLayout_0, CadLayerConcrete, double_16 - num41, num43, double_16, num43, dashed: false, center: false, 1.3);
		O3csuYisvxA(foundationShopDrawingLayout_0, CadLayerDimension, double_16 - num41, num43 - 30.0, double_16 - num41, num44 + 30.0);
		AddLine(foundationShopDrawingLayout_0, CadLayerConcrete, double_16 + double_18, num44, double_16 + double_18 + num41, num44, dashed: false, center: false, 1.3);
		AddLine(foundationShopDrawingLayout_0, CadLayerConcrete, double_16 + double_18, num43, double_16 + double_18 + num41, num43, dashed: false, center: false, 1.3);
		O3csuYisvxA(foundationShopDrawingLayout_0, CadLayerDimension, double_16 + double_18 + num41, num43 - 30.0, double_16 + double_18 + num41, num44 + 30.0);
		bool flag4;
		double num45 = ((flag4 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles != null && efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles.Count > 0) ? lt5s5Ilgkc2(efj1Pjn2Mp6NNsuaeNp6_0) : 0.0);
		List<double> list4 = new List<double>();
		if (ShowShopPiles & flag4)
		{
			List<FoundationPileInfo> list5 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles.Where((FoundationPileInfo p) => Math.Abs((bool_41 ? p.CenterYMm : p.CenterXMm) - double_19) <= double_20 + (bool_41 ? p.WidthYMm : p.WidthXMm) * 0.5).ToList();
			if (list5.Count == 0)
			{
				list5 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles;
			}
			foreach (FoundationPileInfo item15 in (from p in list5
				group p by Math.Round((bool_41 ? p.CenterXMm : p.CenterYMm) / 20.0) * 20.0 into g
				select g.First() into p
				orderby bool_41 ? p.CenterXMm : p.CenterYMm
				select p).ToList())
			{
				double num46 = (bool_41 ? item15.CenterXMm : item15.CenterYMm);
				list4.Add(double_16 + num46);
				double num47 = (bool_41 ? item15.WidthXMm : item15.WidthYMm);
				double num48 = Math.Max(380.0, double_23 + Math.Max(60.0, ShopDimOffsetMm) + 140.0);
				double num49 = Math.Min(Math.Max(double_23 + 150.0, 2.0 * double_24), num48 - 1.2 * double_24);
				double num50 = num45;
				double num51 = double_16 + num46 - num47 * 0.5;
				double num52 = double_16 + num46 + num47 * 0.5;
				double num53 = double_17 + num50;
				double num54 = double_17 - num49;
				AddLine(foundationShopDrawingLayout_0, CadLayerHatch, num51, num54, num51, num53, dashed: false, center: false, 0.85);
				AddLine(foundationShopDrawingLayout_0, CadLayerHatch, num52, num54, num52, num53, dashed: false, center: false, 0.85);
				AddLine(foundationShopDrawingLayout_0, CadLayerHatch, num51, num53, num52, num53, dashed: false, center: false, 0.85);
				AddLine(foundationShopDrawingLayout_0, CadLayerGrid, double_16 + num46, num54 - 60.0, double_16 + num46, num53 + 80.0, dashed: false, center: true, 0.75);
				O3csuYisvxA(foundationShopDrawingLayout_0, CadLayerHatch, num51 - 35.0, num54, num52 + 35.0, num54);
				double num55 = Math.Max(35.0, num47 * 0.3);
				double num56 = Math.Max(95.0, num47 * 0.58);
				double y = double_17 + num3;
				double y2 = double_17 + num * 0.55;
				AddLine(foundationShopDrawingLayout_0, CadLayerRebarMain, double_16 + num46 - num55, y, double_16 + num46 - num56, y2, dashed: false, center: false, 1.8);
				AddLine(foundationShopDrawingLayout_0, CadLayerRebarMain, double_16 + num46 + num55, y, double_16 + num46 + num56, y2, dashed: false, center: false, 1.8);
			}
		}
		double num57 = double_16 + num4;
		double num58 = double_16 + double_18 - num4;
		FoundationRebarSetting foundationRebarSetting2;
		if (!bool_41)
		{
			foundationRebarSetting2 = BottomRebarY;
			if (foundationRebarSetting2 != null)
			{
				goto IL_02db;
			}
		}
		else
		{
			foundationRebarSetting2 = BottomRebarX;
			if (foundationRebarSetting2 != null)
			{
				goto IL_02db;
			}
		}
		object string_22 = null;
		goto IL_02e0;
		IL_1cca:
		object obj;
		string item2 = TMusu8n0FMj((string)obj);
		FoundationRebarSetting foundationRebarSetting3;
		string item3 = $"a{foundationRebarSetting3?.Spacing ?? 120.0:F0}";
		FoundationRebarSetting foundationRebarSetting4;
		object obj2;
		if (foundationRebarSetting4 != null)
		{
			obj2 = foundationRebarSetting4.Diameter;
			if (obj2 != null)
			{
				goto IL_1d25;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "D12";
		goto IL_1d25;
		IL_206c:
		sQwsuagCwvJ(foundationShopDrawingLayout_0, double_16 + double_18 * 0.5, double_17 - 980.0, string_20, double_25, double_26);
		return;
		IL_02db:
		string_22 = foundationRebarSetting2.Diameter;
		goto IL_02e0;
		IL_1823:
		object obj3;
		string item4 = TMusu8n0FMj((string)obj3);
		FoundationRebarSetting foundationRebarSetting5;
		string item5 = $"a{foundationRebarSetting5?.Spacing ?? 150.0:F0}";
		string item6 = ((SideHorizontalItem == null) ? "1Ø10" : ("1" + TMusu8n0FMj(SideHorizontalItem.Diameter)));
		double num59 = 2.5 * double_24;
		double num60 = Math.Max(45.0, 1.0 * double_24);
		List<(string, double, List<double>, string, string)> list6 = new List<(string, double, List<double>, string, string)>();
		List<double> list7 = new List<double>();
		for (double num61 = num58 - 40.0; num61 >= num57 + 40.0; num61 -= num60 * 0.5)
		{
			list7.Add(num61);
		}
		bool flag5;
		double num62;
		double num63;
		List<double> list8;
		string item7;
		string item8;
		if (flag5)
		{
			list6.Add(("1", num62, list7, item2, item3));
			list6.Add(("2", num63, (list8.Count <= 0) ? list7 : list8.OrderByDescending((double v) => v).ToList(), item7, item8));
		}
		double num64;
		list6.Add(("5", num64, list7, item6, ""));
		double num65;
		List<double> list9;
		list6.Add(("4", num65, (list9.Count <= 0) ? list7 : list9.OrderByDescending((double v) => v).ToList(), item4, item5));
		double num66;
		string item9;
		string item10;
		list6.Add(("3", num66, list7, item9, item10));
		int num67 = list6.FindIndex(((string Mark, double TY, List<double> XOpts, string Top, string Bot) t) => t.Mark == "5");
		List<double> list10 = list6.Select(((string Mark, double TY, List<double> XOpts, string Top, string Bot) t) => t.TY).ToList();
		for (int num68 = num67 - 1; num68 >= 0; num68--)
		{
			list10[num68] = Math.Max(list10[num68], list10[num68 + 1] + num59);
		}
		for (int num69 = num67 + 1; num69 < list6.Count; num69++)
		{
			list10[num69] = Math.Min(list10[num69], list10[num69 - 1] - num59);
		}
		double double_30;
		for (int num70 = 0; num70 < list6.Count; num70++)
		{
			(string, double, List<double>, string, string) tuple = list6[num70];
			int num71 = Math.Abs(num70 - num67);
			double YCR32AvDfKc = num58 - 40.0 - (double)num71 * num60;
			double double_29 = ((tuple.Item3.Count <= 0) ? YCR32AvDfKc : tuple.Item3.OrderBy((double v) => Math.Abs(v - YCR32AvDfKc)).First());
			SG1suSpxeG2(foundationShopDrawingLayout_0, double_29, tuple.Item2, double_30, list10[num70], tuple.Item1, tuple.Item4, tuple.Item5, double_26, double_24);
		}
		goto IL_16ae;
		IL_14cf:
		double topElevationMeters = efj1Pjn2Mp6NNsuaeNp6_0.TopElevationMeters;
		double double_31 = topElevationMeters - num / 1000.0;
		int num72;
		double double_33;
		if (num72 != 0)
		{
			double double_32 = topElevationMeters + num5 / 1000.0;
			oKfsuFIAqro(foundationShopDrawingLayout_0, double_33, double_17 + num + num5, bQDsu5rFkRr(double_32), double_26, double_24);
		}
		oKfsuFIAqro(foundationShopDrawingLayout_0, double_33, double_17 + num, bQDsu5rFkRr(topElevationMeters), double_26, double_24);
		oKfsuFIAqro(foundationShopDrawingLayout_0, double_33, double_17, bQDsu5rFkRr(double_31), double_26, double_24);
		double num74;
		double num73 = double_17 - Math.Max(380.0, double_23 + num74 + 140.0);
		double num75;
		double double_34 = num73 - num75;
		List<double> list11 = new List<double>
		{
			double_16 - double_21,
			double_16,
			double_16 + double_18,
			double_16 + double_18 + double_22
		};
		list11.AddRange(list4);
		Px0sutvG13H(foundationShopDrawingLayout_0, list11, double_17 - double_23, num73, double_24);
		MAvsupJedr7(foundationShopDrawingLayout_0, double_16, double_17 - double_23, double_16 + double_18, double_17 - double_23, double_16 + double_18 * 0.5, double_34, $"{double_18:F0}", double_24);
		goto IL_206c;
		IL_16ae:
		if (ShowShopGridLines)
		{
			foreach (FoundationGridLine item16 in efj1Pjn2Mp6NNsuaeNp6_0.DetectedGrids.Where((FoundationGridLine g) => g.IsAlongX != bool_41).ToList())
			{
				double num76 = double_16 + item16.CoordMm;
				double y3 = double_17 - 580.0;
				double y4 = num8 + 120.0;
				AddLine(foundationShopDrawingLayout_0, CadLayerGrid, num76, y3, num76, y4, dashed: false, center: true, 0.9);
			}
		}
		int num77;
		if (ShowShopDimensions)
		{
			if (ShowShopColumnNeck)
			{
				num72 = ((foundationColumnNeck2 != null) ? 1 : 0);
				if (num72 != 0)
				{
					num77 = 1;
					goto IL_12a1;
				}
			}
			else
			{
				num72 = 0;
			}
			num77 = ((flag4 && num45 > 0.0) ? 1 : 0);
			goto IL_12a1;
		}
		goto IL_206c;
		IL_139c:
		string string_23 = $"{num6:0}d";
		double num78;
		MAvsupJedr7(foundationShopDrawingLayout_0, double_16, double_17 + num, double_16, double_17 + num + num5, num78, double_17 + num + num5 * 0.5, $"{num5:F0}", double_24);
		MAvsupJedr7(foundationShopDrawingLayout_0, double_16, double_17 + num + num5, double_16, double_17 + num + num5 + num7, num78, double_17 + num + num5 + num7 * 0.5, string_23, double_24);
		MAvsupJedr7(foundationShopDrawingLayout_0, double_16, double_17 + num + num5 + num7, double_16, double_17 + num + num5 + 2.0 * num7, num78, double_17 + num + num5 + 1.5 * num7, string_23, double_24);
		double num79;
		MAvsupJedr7(foundationShopDrawingLayout_0, double_16, double_17, double_16, double_17 + num + num5, num79, double_17 + (num + num5) * 0.5, $"{num + num5:F0}", double_24);
		goto IL_14cf;
		IL_1d25:
		item7 = TMusu8n0FMj((string)obj2);
		item8 = $"a{foundationRebarSetting4?.Spacing ?? 120.0:F0}";
		FoundationRebarSetting foundationRebarSetting6;
		object obj4;
		if (foundationRebarSetting6 != null)
		{
			obj4 = foundationRebarSetting6.Diameter;
			if (obj4 != null)
			{
				goto IL_17d1;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "D12";
		goto IL_17d1;
		IL_17d1:
		item9 = TMusu8n0FMj((string)obj4);
		item10 = $"a{foundationRebarSetting6?.Spacing ?? 150.0:F0}";
		if (foundationRebarSetting5 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = foundationRebarSetting5.Diameter;
			if (obj3 != null)
			{
				goto IL_1823;
			}
		}
		obj3 = "D12";
		goto IL_1823;
		IL_12a1:
		num74 = Math.Max(60.0, ShopDimOffsetMm);
		num75 = Math.Max(60.0, ShopDimRowSpacingMm);
		num78 = double_16 - Math.Max(double_21, num41) - num74;
		num79 = num78 - num75;
		double_33 = ((num77 == 0) ? num78 : num79) - Math.Max(180.0, num75 * 1.25);
		MAvsupJedr7(foundationShopDrawingLayout_0, double_16 - double_21, double_17 - double_23, double_16 - double_21, double_17, num78, double_17 - double_23 * 0.5, $"{double_23:F0}", double_24);
		if (!flag4 || !(num45 > 0.0))
		{
			MAvsupJedr7(foundationShopDrawingLayout_0, double_16, double_17, double_16, double_17 + num, num78, double_17 + num * 0.5, $"{num:F0}", double_24);
			if (num72 != 0)
			{
				goto IL_139c;
			}
		}
		else
		{
			MAvsupJedr7(foundationShopDrawingLayout_0, double_16, double_17, double_16, double_17 + num45, num78, double_17 + num45 * 0.5, $"{num45:F0}", double_24);
			MAvsupJedr7(foundationShopDrawingLayout_0, double_16, double_17 + num45, double_16, double_17 + num, num78, double_17 + (num45 + num) * 0.5, $"{num - num45:F0}", double_24);
			if (num72 != 0)
			{
				goto IL_139c;
			}
		}
		if (flag4 && num45 > 0.0)
		{
			MAvsupJedr7(foundationShopDrawingLayout_0, double_16, double_17, double_16, double_17 + num, num79, double_17 + num * 0.5, $"{num:F0}", double_24);
		}
		goto IL_14cf;
		IL_02e0:
		double num80 = PKSsuwNkxuE((string)string_22);
		num66 = double_17 + ((!flag4) ? num3 : Math.Max(num3, num45 + 10.0 + num80 * 0.5));
		num62 = double_17 + num - num2;
		foundationRebarSetting6 = (bool_41 ? BottomRebarX : BottomRebarY);
		foundationRebarSetting5 = (bool_41 ? BottomRebarY : BottomRebarX);
		foundationRebarSetting3 = (bool_41 ? TopRebarX : TopRebarY);
		foundationRebarSetting4 = ((!bool_41) ? TopRebarX : TopRebarY);
		if (foundationRebarSetting6 == null || foundationRebarSetting6.IsEnabled)
		{
			double num81 = Hvhs5yKYbLl(foundationRebarSetting6, num, num2, num3, num45, flag4);
			List<(double, double)> list_ = ((num81 <= 0.0) ? new List<(double, double)>
			{
				(num57, num66),
				(num58, num66)
			} : new List<(double, double)>
			{
				(num57, num66 + num81),
				(num57, num66),
				(num58, num66),
				(num58, num66 + num81)
			});
			DELsuqygPYN(foundationShopDrawingLayout_0, CadLayerRebarMain, list_, PKSsuwNkxuE(foundationRebarSetting6?.Diameter), 2.2);
		}
		double num82 = 11.0;
		num65 = num66 + num82 + 6.0;
		double num83 = Math.Max(100.0, foundationRebarSetting5?.Spacing ?? 150.0);
		list9 = new List<double>();
		for (double num84 = num57 + 30.0; num84 <= num58 - 30.0; num84 += num83)
		{
			list9.Add(num84);
			e0nsuEPObfm(foundationShopDrawingLayout_0, num84, num65, num82);
		}
		flag5 = (foundationRebarSetting3 != null && foundationRebarSetting3.IsEnabled) || (foundationRebarSetting4?.IsEnabled ?? false);
		num63 = num62 - num82 - 6.0;
		list8 = new List<double>();
		if (flag5)
		{
			double num85 = Hvhs5yKYbLl(foundationRebarSetting3, num, num2, num3, num45, flag4);
			List<(double, double)> list_2 = ((!(num85 <= 0.0)) ? new List<(double, double)>
			{
				(num57 + 10.0, num62 - num85),
				(num57 + 10.0, num62),
				(num58 - 10.0, num62),
				(num58 - 10.0, num62 - num85)
			} : new List<(double, double)>
			{
				(num57 + 10.0, num62),
				(num58 - 10.0, num62)
			});
			DELsuqygPYN(foundationShopDrawingLayout_0, CadLayerRebarMain, list_2, PKSsuwNkxuE(foundationRebarSetting3?.Diameter));
			double num86 = Math.Max(100.0, foundationRebarSetting4?.Spacing ?? 120.0);
			for (double num87 = num57 + 30.0; num87 <= num58 - 30.0; num87 += num86)
			{
				list8.Add(num87);
				e0nsuEPObfm(foundationShopDrawingLayout_0, num87, num63, num82);
			}
		}
		num64 = double_17 + (num66 - double_17 + num62 - double_17) * 0.5;
		AddLine(foundationShopDrawingLayout_0, CadLayerRebarMain, num57, num64, num58, num64, dashed: false, center: false, 1.6);
		e0nsuEPObfm(foundationShopDrawingLayout_0, num57 + 18.0, num64 + 12.0, num82 * 0.85);
		e0nsuEPObfm(foundationShopDrawingLayout_0, num58 - 18.0, num64 + 12.0, num82 * 0.85);
		if (!ShowShopRebarTags)
		{
			goto IL_16ae;
		}
		double_30 = double_16 + double_18 + Math.Max(double_22, num41 * 0.55) + Math.Max(20.0, ShopTagOffsetMm);
		if (foundationRebarSetting3 == null)
		{
			obj = null;
		}
		else
		{
			obj = foundationRebarSetting3.Diameter;
			if (obj != null)
			{
				goto IL_1cca;
			}
		}
		obj = "D12";
		goto IL_1cca;
	}

	private void R5csuyDWWyc(FoundationShopDrawingLayout foundationShopDrawingLayout_0, FoundationColumnNeck foundationColumnNeck_0, double double_16, double double_17, int int_4, double double_18, double double_19, double double_20)
	{
		if (foundationShopDrawingLayout_0 == null || foundationColumnNeck_0 == null)
		{
			return;
		}
		double num = 2.0;
		double num2 = Math.Max(200.0, foundationColumnNeck_0.WidthXMm) * num;
		double num3 = Math.Max(200.0, foundationColumnNeck_0.WidthYMm) * num;
		double num4 = Math.Max(20.0, foundationColumnNeck_0.CoverMm) * num;
		double num5 = double_16 - num2 * 0.5;
		double num6 = double_17 - num3 * 0.5;
		uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerConcrete, num5, num6, num2, num3, bool_41: false, 2.0);
		AddLine(foundationShopDrawingLayout_0, CadLayerGrid, num5 - 120.0, double_17, num5 + num2 + 120.0, double_17, dashed: false, center: true, 0.8);
		AddLine(foundationShopDrawingLayout_0, CadLayerGrid, double_16, num6 - 120.0, double_16, num6 + num3 + 120.0, dashed: false, center: true, 0.8);
		double num7 = num5 + num4;
		double num8 = num6 + num4;
		double num9 = Math.Max(60.0, num2 - 2.0 * num4);
		double num10 = Math.Max(60.0, num3 - 2.0 * num4);
		uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerRebarStirrup, num7, num8, num9, num10, bool_41: false, 1.5);
		AddLine(foundationShopDrawingLayout_0, CadLayerRebarStirrup, num7 + num9, num8 + num10, num7 + num9 - 32.0, num8 + num10 - 32.0, dashed: false, center: false, 1.3);
		AddLine(foundationShopDrawingLayout_0, CadLayerRebarStirrup, num7 + num9 - 10.0, num8 + num10, num7 + num9 - 42.0, num8 + num10 - 32.0, dashed: false, center: false, 1.3);
		int num11 = Math.Max(2, foundationColumnNeck_0.BarsAlongX);
		int num12 = Math.Max(2, foundationColumnNeck_0.BarsAlongY);
		double num13 = Math.Max(12.0, foundationColumnNeck_0.MainBarDiaMm * 0.5 * num * 0.75);
		double num14 = num7 + num13 + 4.0;
		double num15 = num7 + num9 - num13 - 4.0;
		double num16 = num8 + num13 + 4.0;
		double num17 = num8 + num10 - num13 - 4.0;
		List<(double, double)> list = new List<(double, double)>();
		for (int i = 0; i < num11; i++)
		{
			double num18 = ((num11 != 1) ? ((double)i / (double)(num11 - 1)) : 0.5);
			double item = num14 + num18 * (num15 - num14);
			list.Add((item, num16));
			list.Add((item, num17));
		}
		for (int j = 1; j < num12 - 1; j++)
		{
			double num19 = (double)j / (double)(num12 - 1);
			double num20 = num16 + num19 * (num17 - num16);
			list.Add((num14, num20));
			list.Add((num15, num20));
			AddLine(foundationShopDrawingLayout_0, CadLayerRebarStirrup, num14, num20, num15, num20);
		}
		for (int k = 1; k < num11 - 1; k++)
		{
			double num21 = (double)k / (double)(num11 - 1);
			double num22 = num14 + num21 * (num15 - num14);
			AddLine(foundationShopDrawingLayout_0, CadLayerRebarStirrup, num22, num16, num22, num17);
		}
		foreach (var item2 in list)
		{
			e0nsuEPObfm(foundationShopDrawingLayout_0, item2.Item1, item2.Item2, num13);
		}
		MAvsupJedr7(foundationShopDrawingLayout_0, num5, num6, num5 + num2, num6, double_16, num6 - 150.0, $"{foundationColumnNeck_0.WidthXMm:F0}", double_18);
		MAvsupJedr7(foundationShopDrawingLayout_0, num5, num6, num5, num6 + num3, num5 - 150.0, double_17, $"{foundationColumnNeck_0.WidthYMm:F0}", double_18);
		double double_21 = num5 + num2 + 80.0;
		(double, double) tuple = list.OrderByDescending(((double X, double Y) p) => p.X + p.Y).FirstOrDefault();
		SG1suSpxeG2(foundationShopDrawingLayout_0, tuple.Item1, tuple.Item2, double_21, tuple.Item2, "C1", $"{foundationColumnNeck_0.TotalMainBars}Ø{foundationColumnNeck_0.MainBarDiaMm:F0}", "", double_20, double_18);
		double num23 = num6 + num3 * 0.25;
		SG1suSpxeG2(foundationShopDrawingLayout_0, num7 + num9, num23, double_21, num23, "C2", $"Ø{foundationColumnNeck_0.StirrupDiaMm:F0}", $"a{foundationColumnNeck_0.StirrupSpacingMm:F0}", double_20, double_18);
		int value = Math.Max(5, int_4 / 2);
		string value2 = (string.IsNullOrWhiteSpace(foundationColumnNeck_0.Mark) ? "C1" : foundationColumnNeck_0.Mark);
		sQwsuagCwvJ(foundationShopDrawingLayout_0, double_16, num6 - 380.0, $"MẶT CẮT {value2} (TL 1:{value})", double_19, double_20);
	}

	private void SG1suSpxeG2(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, double double_18, double double_19, string string_20, string string_21, string string_22, double double_20, double double_21)
	{
		string dimStyle = $"HT_dim_{SelectedDrawingScale}_R";
		double num = Math.Max((double)(string_21 ?? "").Length * double_21 * 0.78, (double)(string_22 ?? "").Length * double_21 * 0.75) * 0.75;
		double num2 = Math.Max(Math.Max(60.0, ShopTagShelfLenMm), num + 1.6 * (double)Math.Max(10, SelectedDrawingScale));
		double num3 = 2.8 * double_20;
		double num4 = double_18 + num2 + num3;
		List<(double, double)> list = new List<(double, double)> { (double_16, double_17) };
		if (!(Math.Abs(double_17 - double_19) <= 1.0))
		{
			list.Add((double_16, double_19));
		}
		list.Add((double_18 + num2, double_19));
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Leader,
			Layer = "HT_Link",
			DimStyle = dimStyle,
			Points = list,
			StrokeThickness = 0.9
		});
		double x = double_18 + num2 - 0.6 * (double)Math.Max(10, SelectedDrawingScale);
		if (!string.IsNullOrEmpty(string_21))
		{
			AddText(foundationShopDrawingLayout_0, CadLayerText, x, double_19 + double_21 * 0.45, string_21, double_21 * 0.78, 2);
		}
		if (!string.IsNullOrEmpty(string_22))
		{
			AddText(foundationShopDrawingLayout_0, CadLayerText, x, double_19 - double_21 * 0.55, string_22, double_21 * 0.75, 2);
		}
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Circle,
			Layer = CadLayerText,
			X1 = num4,
			Y1 = double_19,
			Radius = num3,
			StrokeThickness = 1.2
		});
		AddText(foundationShopDrawingLayout_0, CadLayerText, num4, double_19, string_20 ?? "1", double_21 * 0.85, 1);
	}

	private void VgosuWcCvZH(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, string string_20, double double_18, double double_19)
	{
		double[] array = new double[9] { 180.0, 140.0, 420.0, 140.0, 220.0, 180.0, 180.0, 240.0, 240.0 };
		string[] array2 = new string[9] { "CK", "SH", "HÌNH DẠNG", "Ø", "DÀI (mm)", "SỐ CK", "SL/1CK", "TỔNG DÀI (m)", "KL (kg)" };
		double num = array.Sum();
		double num2 = 160.0;
		double num3 = 135.0;
		int count = foundationShopDrawingLayout_0.Primitives.Count;
		AddText(foundationShopDrawingLayout_0, CadLayerText, double_16 + num * 0.5, double_17 + 90.0, "BẢNG THỐNG KÊ CỐT THÉP MÓNG " + string_20, double_19, 1);
		double num4 = double_17;
		uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerTable, double_16, num4 - num2, num, num2, bool_41: false, 1.5);
		double num5 = double_16;
		for (int i = 0; i < array.Length; i++)
		{
			if (i > 0)
			{
				AddLine(foundationShopDrawingLayout_0, CadLayerTable, num5, num4, num5, num4 - num2, dashed: false, center: false, 1.0);
			}
			AddText(foundationShopDrawingLayout_0, CadLayerText, num5 + array[i] * 0.5, num4 - num2 * 0.5, array2[i], double_18 * 0.82, 1);
			num5 += array[i];
		}
		num4 -= num2;
		foreach (FoundationBarScheduleItem shopScheduleRow in ShopScheduleRows)
		{
			uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerTable, double_16, num4 - num3, num, num3, bool_41: false, 1.0);
			string[] array3 = new string[9]
			{
				$"{string_20} (SL: {Math.Max(1, shopScheduleRow.FoundationCount)})",
				shopScheduleRow.BarNumber.ToString(),
				shopScheduleRow.ShapeCode,
				shopScheduleRow.Diameter,
				shopScheduleRow.CutLengthMm.ToString("F0"),
				shopScheduleRow.FoundationCount.ToString(),
				shopScheduleRow.CountPerFoundation.ToString(),
				shopScheduleRow.TotalLengthM.ToString("F2", CultureInfo.InvariantCulture),
				shopScheduleRow.TotalWeightKg.ToString("F2", CultureInfo.InvariantCulture)
			};
			num5 = double_16;
			for (int j = 0; j < array.Length; j++)
			{
				if (j > 0)
				{
					AddLine(foundationShopDrawingLayout_0, CadLayerTable, num5, num4, num5, num4 - num3, dashed: false, center: false, 0.8);
				}
				AddText(foundationShopDrawingLayout_0, CadLayerText, num5 + array[j] * 0.5, num4 - num3 * 0.5, array3[j], double_18 * 0.82, 1);
				num5 += array[j];
			}
			num4 -= num3;
		}
		uocsuu4DlG4(foundationShopDrawingLayout_0, CadLayerTable, double_16, num4 - num3, num, num3, bool_41: false, 1.5);
		AddText(foundationShopDrawingLayout_0, CadLayerText, double_16 + (num - array[8]) * 0.5, num4 - num3 * 0.5, "TỔNG KHỐI LƯỢNG CỐT THÉP (kg)", double_18 * 0.9, 1);
		AddText(foundationShopDrawingLayout_0, CadLayerText, double_16 + num - array[8] * 0.5, num4 - num3 * 0.5, TotalFoundationRebarWeightKg.ToString("F2", CultureInfo.InvariantCulture), double_18 * 0.95, 1);
		for (int k = count; k < foundationShopDrawingLayout_0.Primitives.Count; k++)
		{
			foundationShopDrawingLayout_0.Primitives[k].IsCanvasPreviewOnly = true;
		}
	}

	private static string TMusu8n0FMj(string string_20)
	{
		double value = PKSsuwNkxuE(string_20);
		return $"Ø{value:F0}";
	}

	private static string bQDsu5rFkRr(double double_16)
	{
		if (Math.Abs(double_16) >= 0.0005)
		{
			return ((double_16 <= 0.0) ? "" : "+") + double_16.ToString("0.000", CultureInfo.InvariantCulture);
		}
		return "±0.000";
	}

	private static void AddLine(FoundationShopDrawingLayout d, string layer, double x1, double y1, double x2, double y2, bool dashed = false, bool center = false, double thick = 1.2)
	{
		d.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Line,
			Layer = layer,
			X1 = x1,
			Y1 = y1,
			X2 = x2,
			Y2 = y2,
			IsDashed = dashed,
			IsCenterLine = center,
			StrokeThickness = thick
		});
	}

	private static void uocsuu4DlG4(FoundationShopDrawingLayout foundationShopDrawingLayout_0, string string_20, double double_16, double double_17, double double_18, double double_19, bool bool_41 = false, double double_20 = 1.2)
	{
		List<(double, double)> points = new List<(double, double)>
		{
			(double_16, double_17),
			(double_16 + double_18, double_17),
			(double_16 + double_18, double_17 + double_19),
			(double_16, double_17 + double_19)
		};
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Polyline,
			Layer = string_20,
			Points = points,
			Closed = true,
			IsDashed = bool_41,
			StrokeThickness = double_20
		});
	}

	private static List<(double, double)> jPtsu1JDQ4Y(List<(double, double)> list_7, double double_16, double double_17, double double_18, double double_19)
	{
		if (list_7 == null || list_7.Count < 3 || double_18 <= double_16 || !(double_19 > double_17))
		{
			return null;
		}
		List<(double, double)> list = CoreFoundationDetailingCommand.UnjUP0Z1Ok6(list_7, double_16 - 2.0, double_17 - 2.0, double_18 + 2.0, double_19 + 2.0);
		if (list == null || list.Count < 3)
		{
			return null;
		}
		double num = 0.0;
		for (int i = 0; i < list.Count; i++)
		{
			(double, double) tuple = list[i];
			(double, double) tuple2 = list[(i + 1) % list.Count];
			num += tuple.Item1 * tuple2.Item2 - tuple2.Item1 * tuple.Item2;
		}
		num = Math.Abs(num) * 0.5;
		double num2 = (double_18 - double_16) * (double_19 - double_17);
		if (num >= 0.35 * num2)
		{
			return list;
		}
		return null;
	}

	private static void FAosu72o3Hn(FoundationShopDrawingLayout foundationShopDrawingLayout_0, string string_20, List<(double, double)> list_7, bool bool_41 = false, double double_16 = 1.5)
	{
		if (list_7 != null && list_7.Count >= 3)
		{
			foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
			{
				Kind = FoundationShopPrimKind.Polyline,
				Layer = string_20,
				Points = new List<(double, double)>(list_7),
				Closed = true,
				IsDashed = bool_41,
				StrokeThickness = double_16
			});
		}
	}

	private static void vPTsuOlgyWS(FoundationShopDrawingLayout foundationShopDrawingLayout_0, string string_20, List<(double, double)> list_7, double double_16 = 1.8, bool bool_41 = false)
	{
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Polyline,
			Layer = string_20,
			Points = list_7,
			Closed = false,
			IsDashed = bool_41,
			StrokeThickness = double_16
		});
	}

	private static void DELsuqygPYN(FoundationShopDrawingLayout foundationShopDrawingLayout_0, string string_20, List<(double, double)> list_7, double double_16, double double_17 = 2.0, bool bool_41 = false)
	{
		if (list_7 == null || list_7.Count < 2)
		{
			return;
		}
		if (list_7.Count != 2)
		{
			double num = Math.Max(26.0, Math.Min(55.0, Math.Max(12.0, double_16) * 2.2));
			List<(double, double)> list = new List<(double, double)>();
			List<(int, double)> list2 = new List<(int, double)>();
			list.Add(list_7[0]);
			for (int i = 1; i < list_7.Count - 1; i++)
			{
				(double, double) tuple = list_7[i - 1];
				(double, double) item = list_7[i];
				(double, double) tuple2 = list_7[i + 1];
				double num2 = tuple.Item1 - item.Item1;
				double num3 = tuple.Item2 - item.Item2;
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				double num5 = tuple2.Item1 - item.Item1;
				double num6 = tuple2.Item2 - item.Item2;
				double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
				if (!(num4 >= 0.001) || !(num7 >= 0.001))
				{
					list.Add(item);
					continue;
				}
				double num8 = num2 / num4;
				double num9 = num3 / num4;
				double num10 = num5 / num7;
				double num11 = num6 / num7;
				double num12 = Math.Acos(Math.Max(-0.999, Math.Min(0.999, num8 * num10 + num9 * num11)));
				if (!(num12 >= 0.15) || !(num12 <= 3.061592653589793))
				{
					list.Add(item);
					continue;
				}
				double num13 = Math.Tan(num12 * 0.5);
				if (num13 >= 0.001)
				{
					double num14 = Math.Min(0.35 * Math.Min(num4, num7), num / num13);
					if (num14 >= 4.0)
					{
						(double, double) item2 = (item.Item1 + num8 * num14, item.Item2 + num9 * num14);
						(double, double) item3 = (item.Item1 + num10 * num14, item.Item2 + num11 * num14);
						double num15 = (0.0 - num8) * num11 - (0.0 - num9) * num10;
						double item4 = Math.Tan((Math.PI - num12) * 0.25) * ((num15 < 0.0) ? (-1.0) : 1.0);
						int count = list.Count;
						list.Add(item2);
						list2.Add((count, item4));
						list.Add(item3);
					}
					else
					{
						list.Add(item);
					}
				}
				else
				{
					list.Add(item);
				}
			}
			list.Add(list_7[list_7.Count - 1]);
			foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
			{
				Kind = FoundationShopPrimKind.Polyline,
				Layer = string_20,
				Points = list,
				Bulges = list2,
				Closed = false,
				IsDashed = bool_41,
				StrokeThickness = double_17
			});
		}
		else
		{
			vPTsuOlgyWS(foundationShopDrawingLayout_0, string_20, list_7, double_17, bool_41);
		}
	}

	private static void caRsug7fm9a(FoundationShopDrawingLayout foundationShopDrawingLayout_0, string string_20, double double_16, double double_17, double double_18, double double_19, string string_21 = "ANSI31", double double_20 = 20.0)
	{
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Hatch,
			Layer = string_20,
			HatchPattern = string_21,
			HatchScale = double_20,
			Closed = true,
			Points = new List<(double, double)>
			{
				(double_16, double_17),
				(double_16 + double_18, double_17),
				(double_16 + double_18, double_17 + double_19),
				(double_16, double_17 + double_19)
			}
		});
	}

	private static void AddText(FoundationShopDrawingLayout d, string layer, double x, double y, string text, double h, int justify = 0, double rotDeg = 0.0)
	{
		if (!string.IsNullOrEmpty(text))
		{
			d.Primitives.Add(new FoundationShopPrimitive
			{
				Kind = FoundationShopPrimKind.Text,
				Layer = layer,
				X1 = x,
				Y1 = y,
				Text = text,
				TextHeight = h,
				Justify = justify,
				RotationDeg = rotDeg
			});
		}
	}

	private void sQwsuagCwvJ(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, string string_20, double double_18, double double_19)
	{
		AddText(foundationShopDrawingLayout_0, "HT_Name", double_16, double_17, string_20, double_18, 1);
		AddLine(foundationShopDrawingLayout_0, CadLayerDimension, double_16 - (double)string_20.Length * double_18 * 0.28, double_17 - double_18 * 0.65, double_16 + (double)string_20.Length * double_18 * 0.28, double_17 - double_18 * 0.65, dashed: false, center: false, 1.0);
		int count = foundationShopDrawingLayout_0.Primitives.Count;
		if (count >= 2)
		{
			foundationShopDrawingLayout_0.Primitives[count - 1].IsViewTitle = true;
			foundationShopDrawingLayout_0.Primitives[count - 2].IsViewTitle = true;
		}
	}

	private void swTsuKSuGrU(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, string string_20, double double_18, double double_19, double double_20)
	{
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Block,
			Layer = CadLayerGrid,
			X1 = double_16,
			Y1 = double_17,
			BlockName = "HT_block_GRID1",
			BlockScale = double_18,
			TextHeight = double_20,
			BlockAttrs = new Dictionary<string, string> { ["GRID"] = string_20 ?? "1" }
		});
	}

	private void e0nsuEPObfm(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, double double_18)
	{
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Block,
			Layer = CadLayerRebarMain,
			X1 = double_16,
			Y1 = double_17,
			BlockName = "HT_block_THEP",
			BlockScale = double_18 * 2.0
		});
	}

	private void z4Bsu4TARDJ(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, double double_18, double double_19, string string_20, string string_21, double double_20, double double_21, bool bool_41 = true)
	{
		string dimStyle = $"HT_dim_{SelectedDrawingScale}_R";
		double num = (bool_41 ? 1.0 : (-1.0));
		int length = (string_21 ?? "").Length;
		double num2 = (double)length * 2.4 * double_20 * 0.72;
		double val = ((length <= 9) ? (5.0 * double_20 + num2 * 0.5 + 0.8 * double_20) : (1.0 * double_20));
		double num3 = Math.Max(Math.Max(65.0, ShopTagShelfLenMm * 0.9), val);
		double num4 = double_18 + num * num3;
		List<(double, double)> list = new List<(double, double)> { (double_16, double_17) };
		if (!(Math.Abs(double_17 - double_19) <= 1.0))
		{
			list.Add((double_16, double_19));
		}
		list.Add((num4, double_19));
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Leader,
			Layer = "HT_Link",
			DimStyle = dimStyle,
			Points = list,
			StrokeThickness = 0.9
		});
		string blockName = ((!bool_41) ? "HT_T2" : "HT_T6");
		string value = (string_21 ?? "").Replace("Ø", "%%c");
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Block,
			Layer = CadLayerText,
			X1 = num4,
			Y1 = double_19,
			BlockName = blockName,
			BlockScale = double_20,
			TextHeight = double_21,
			BlockAttrs = new Dictionary<string, string>
			{
				["DK2"] = value,
				["SH3"] = string_20 ?? "1"
			}
		});
	}

	private void LjLsuoyeuLy(FoundationShopDrawingLayout foundationShopDrawingLayout_0, List<double> list_7, double double_16, double double_17, double double_18, string string_20, string string_21, double double_19, double double_20, bool bool_41 = true)
	{
		if (list_7 == null || list_7.Count == 0)
		{
			return;
		}
		string dimStyle = $"HT_dim_{SelectedDrawingScale}_T";
		double num = ((!bool_41) ? (-1.0) : 1.0);
		double num2 = Math.Max(65.0, ShopTagShelfLenMm * 0.9);
		double num3 = double_17 + num * num2;
		foreach (double item2 in list_7)
		{
			AddLine(foundationShopDrawingLayout_0, "HT_Link", item2, double_16, item2, double_18, dashed: false, center: false, 0.85);
		}
		double item = list_7.Min();
		double val = list_7.Max();
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Leader,
			Layer = "HT_Link",
			DimStyle = dimStyle,
			Points = new List<(double, double)>
			{
				(item, double_16),
				(item, double_18),
				(Math.Max(val, num3), double_18)
			},
			StrokeThickness = 0.9
		});
		string blockName = ((!bool_41) ? "HT_T2" : "HT_T6");
		string value = (string_21 ?? "").Replace("Ø", "%%c");
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Block,
			Layer = CadLayerText,
			X1 = num3,
			Y1 = double_18,
			BlockName = blockName,
			BlockScale = double_19,
			TextHeight = double_20,
			BlockAttrs = new Dictionary<string, string>
			{
				["DK2"] = value,
				["SH3"] = string_20 ?? "2"
			}
		});
	}

	private void B5Jsuk3nVUy(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, double double_18, string string_20, int int_4, double double_19, double double_20)
	{
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Block,
			Layer = CadLayerDimension,
			X1 = double_16,
			Y1 = double_18,
			BlockName = "HT_MC_N_L",
			BlockScale = double_19,
			TextHeight = double_20,
			BlockAttrs = new Dictionary<string, string> { ["DETAIL"] = string_20 }
		});
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Block,
			Layer = CadLayerDimension,
			X1 = double_17,
			Y1 = double_18,
			BlockName = "HT_MC_N_R",
			BlockScale = double_19,
			TextHeight = double_20,
			BlockAttrs = new Dictionary<string, string> { ["DETAIL"] = string_20 }
		});
	}

	private void IXTsuA1qCdL(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, double double_18, string string_20, int int_4, double double_19, double double_20)
	{
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Block,
			Layer = CadLayerDimension,
			X1 = double_16,
			Y1 = double_17,
			BlockName = "HT_MC_D_B",
			BlockScale = double_19,
			TextHeight = double_20,
			BlockAttrs = new Dictionary<string, string> { ["DETAIL"] = string_20 }
		});
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Block,
			Layer = CadLayerDimension,
			X1 = double_16,
			Y1 = double_18,
			BlockName = "HT_MC_D_T",
			BlockScale = double_19,
			TextHeight = double_20,
			BlockAttrs = new Dictionary<string, string> { ["DETAIL"] = string_20 }
		});
	}

	private void oKfsuFIAqro(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, string string_20, double double_18, double double_19)
	{
		string value = (string_20 ?? "").Replace("±", "%%p");
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.Block,
			Layer = CadLayerDimension,
			X1 = double_16,
			Y1 = double_17,
			BlockName = "HT_block_CT",
			BlockScale = double_18,
			TextHeight = double_19,
			BlockAttrs = new Dictionary<string, string> { ["CT"] = value }
		});
	}

	private static void O3csuYisvxA(FoundationShopDrawingLayout foundationShopDrawingLayout_0, string string_20, double double_16, double double_17, double double_18, double double_19)
	{
		double num = (double_16 + double_18) * 0.5;
		double num2 = (double_17 + double_19) * 0.5;
		double num3 = double_18 - double_16;
		double num4 = double_19 - double_17;
		double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (num5 >= 10.0)
		{
			double num6 = num3 / num5;
			double num7 = num4 / num5;
			double num8 = 0.0 - num7;
			double num9 = num6;
			double num10 = Math.Min(45.0, num5 * 0.12);
			vPTsuOlgyWS(foundationShopDrawingLayout_0, string_20, new List<(double, double)>
			{
				(double_16, double_17),
				(num - num6 * num10, num2 - num7 * num10),
				(num - num6 * num10 * 0.4 + num8 * num10, num2 - num7 * num10 * 0.4 + num9 * num10),
				(num + num6 * num10 * 0.4 - num8 * num10, num2 + num7 * num10 * 0.4 - num9 * num10),
				(num + num6 * num10, num2 + num7 * num10),
				(double_18, double_19)
			}, 0.9);
		}
	}

	private static void CrhsudXIC6x(FoundationShopDrawingLayout foundationShopDrawingLayout_0, string string_20, double double_16, double double_17, double double_18, double double_19)
	{
		AddLine(foundationShopDrawingLayout_0, string_20, double_16, double_17, double_16 + double_18, double_17 + double_19, dashed: true, center: false, 0.7);
		AddLine(foundationShopDrawingLayout_0, string_20, double_16 + double_18, double_17, double_16, double_17 + double_19, dashed: true, center: false, 0.7);
	}

	private void MAvsupJedr7(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, string string_20, double double_22)
	{
		foundationShopDrawingLayout_0.Primitives.Add(new FoundationShopPrimitive
		{
			Kind = FoundationShopPrimKind.DimLinear,
			Layer = CadLayerDimension,
			DimStyle = $"HT_dim_{SelectedDrawingScale}",
			X1 = double_16,
			Y1 = double_17,
			X2 = double_18,
			Y2 = double_19,
			X3 = double_20,
			Y3 = double_21,
			Text = string_20,
			TextHeight = double_22
		});
	}

	private void Px0sutvG13H(FoundationShopDrawingLayout foundationShopDrawingLayout_0, List<double> list_7, double double_16, double double_17, double double_18)
	{
		List<double> list = list_7.OrderBy((double v) => v).ToList();
		List<double> list2 = new List<double>();
		foreach (double item in list)
		{
			if (list2.Count == 0 || Math.Abs(item - list2.Last()) >= 25.0)
			{
				list2.Add(Math.Round(item, 0));
			}
		}
		for (int num = 0; num < list2.Count - 1; num++)
		{
			double num2 = list2[num];
			double num3 = list2[num + 1];
			double num4 = num3 - num2;
			if (num4 >= 25.0)
			{
				MAvsupJedr7(foundationShopDrawingLayout_0, num2, double_16, num3, double_16, (num2 + num3) * 0.5, double_17, $"{num4:F0}", double_18);
			}
		}
	}

	private void I6WsuzdA2d0(FoundationShopDrawingLayout foundationShopDrawingLayout_0, List<double> list_7, double double_16, double double_17, double double_18)
	{
		List<double> list = list_7.OrderBy((double v) => v).ToList();
		List<double> list2 = new List<double>();
		foreach (double item in list)
		{
			if (list2.Count == 0 || Math.Abs(item - list2.Last()) >= 25.0)
			{
				list2.Add(Math.Round(item, 0));
			}
		}
		for (int num = 0; num < list2.Count - 1; num++)
		{
			double num2 = list2[num];
			double num3 = list2[num + 1];
			double num4 = num3 - num2;
			if (num4 >= 25.0)
			{
				MAvsupJedr7(foundationShopDrawingLayout_0, double_16, num2, double_16, num3, double_17, (num2 + num3) * 0.5, $"{num4:F0}", double_18);
			}
		}
	}

	private List<(FoundationItemModel, FoundationGroupModel)> gHxs1VQrUr1(bool? nullable_0 = null)
	{
		if (!(nullable_0 ?? IsExportAllFoundations))
		{
			List<(FoundationItemModel, FoundationGroupModel)> list = new List<(FoundationItemModel, FoundationGroupModel)>();
			if (SelectedFoundation != null)
			{
				FoundationGroupModel item = SelectedGroup ?? ((FoundationSlabModel)J7ysEe0VCUH)?.FoundationGroups?.FirstOrDefault((FoundationGroupModel foundationGroupModel_1) => foundationGroupModel_1.Foundations != null && foundationGroupModel_1.Foundations.Contains(SelectedFoundation));
				list.Add((SelectedFoundation, item));
			}
			return list;
		}
		return qbhsOl3BCtV();
	}

	private List<(FoundationItemModel, FoundationGroupModel)> N8Ss1nprLXV()
	{
		List<(FoundationItemModel, FoundationGroupModel)> q0U32dJZTkM = new List<(FoundationItemModel, FoundationGroupModel)>();
		HashSet<long> i5J32FRDqFD = new HashSet<long>();
		if (IsExportAllFoundations && ((FoundationSlabModel)J7ysEe0VCUH)?.FoundationGroups != null)
		{
			foreach (FoundationGroupModel foundationGroup in ((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups)
			{
				foreach (FoundationItemModel foundation in foundationGroup.Foundations)
				{
					h3wsgcLk0iY(foundation, foundationGroup);
				}
			}
		}
		if (q0U32dJZTkM.Count == 0 && FoundationListItems != null)
		{
			foreach (FoundationTreeItem item3 in FoundationListItems.Where((FoundationTreeItem r) => r.IsPrimaryRow && r.IsSelected && r.Parent != null))
			{
				h3wsgcLk0iY(item3.Parent, null);
			}
		}
		if (q0U32dJZTkM.Count == 0 && SelectedFoundation != null)
		{
			h3wsgcLk0iY(SelectedFoundation, SelectedGroup);
		}
		return q0U32dJZTkM;
		void h3wsgcLk0iY(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationGroupModel foundationGroupModel_1)
		{
			if (efj1Pjn2Mp6NNsuaeNp6_0 == null)
			{
				return;
			}
			long item = ((efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement == null) ? efj1Pjn2Mp6NNsuaeNp6_0.GetHashCode() : efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.Id.bqynAg4Pog4());
			if (!i5J32FRDqFD.Add(item))
			{
				return;
			}
			object obj = foundationGroupModel_1;
			if (obj == null)
			{
				object j7ysEe0VCUH = J7ysEe0VCUH;
				if (j7ysEe0VCUH == null)
				{
					obj = null;
				}
				else
				{
					ObservableCollection<FoundationGroupModel> foundationGroups = ((FoundationSlabModel)j7ysEe0VCUH).FoundationGroups;
					if (foundationGroups == null)
					{
						obj = null;
					}
					else
					{
						obj = foundationGroups.FirstOrDefault((FoundationGroupModel gr) => gr.Foundations.Contains(efj1Pjn2Mp6NNsuaeNp6_0));
						if (obj != null)
						{
							goto IL_0052;
						}
					}
				}
				obj = SelectedGroup;
			}
			goto IL_0052;
			IL_0052:
			FoundationGroupModel item2 = (FoundationGroupModel)obj;
			q0U32dJZTkM.Add((efj1Pjn2Mp6NNsuaeNp6_0, item2));
		}
	}

	private void dSss1sqPaVL(FoundationGroupModel foundationGroupModel_1)
	{
		if (foundationGroupModel_1 == null)
		{
			return;
		}
		TopRebarList.Clear();
		foreach (FoundationRebarSetting topRebar in foundationGroupModel_1.TopRebarList)
		{
			TopRebarList.Add(topRebar);
		}
		BottomRebarList.Clear();
		foreach (FoundationRebarSetting bottomRebar in foundationGroupModel_1.BottomRebarList)
		{
			BottomRebarList.Add(bottomRebar);
		}
		BottomReinforceList.Clear();
		foreach (FoundationReinforceZone bottomReinforce in foundationGroupModel_1.BottomReinforceList)
		{
			BottomReinforceList.Add(bottomReinforce);
		}
		SideHorizontalRebarList.Clear();
		foreach (FoundationRebarSetting sideHorizontalRebar in foundationGroupModel_1.SideHorizontalRebarList)
		{
			SideHorizontalRebarList.Add(sideHorizontalRebar);
		}
		SideVerticalRebarList.Clear();
		foreach (FoundationRebarSetting sideVerticalRebar in foundationGroupModel_1.SideVerticalRebarList)
		{
			SideVerticalRebarList.Add(sideVerticalRebar);
		}
		ConstructionRebarList.Clear();
		foreach (FoundationChairSetting constructionRebar in foundationGroupModel_1.ConstructionRebarList)
		{
			ConstructionRebarList.Add(constructionRebar);
		}
		OtherConstructionRebarList.Clear();
		foreach (FoundationMeshLayerSetting otherConstructionRebar in foundationGroupModel_1.OtherConstructionRebarList)
		{
			OtherConstructionRebarList.Add(otherConstructionRebar);
		}
	}

	private int C0Vs1HDyaoW(Document document_1, List<(FoundationItemModel, FoundationGroupModel)> list_7, bool bool_41 = true)
	{
		if (document_1 == null || list_7 == null || list_7.Count == 0)
		{
			return 0;
		}
		FoundationItemModel selectedFoundation = SelectedFoundation;
		FoundationGroupModel selectedGroup = SelectedGroup;
		FoundationTreeItem selectedRow = SelectedRow;
		bool flag = ex1sEqLfO8E;
		int num = 0;
		try
		{
			if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
			{
				ConfigFolderPath = FoundationSlabConfigStorage.RR8ij4GSjuL();
			}
			ex1sEqLfO8E = true;
			using Transaction transaction = new Transaction(document_1, "Tự Động Tạo Thép 3D Móng Đài Cọc");
			transaction.Start();
			foreach (var (foundationItemModel, foundationGroupModel2) in list_7)
			{
				if (foundationItemModel?.FoundationElement == null)
				{
					continue;
				}
				SkcsOM6mJjW(document_1, new Element[2]
				{
					foundationItemModel.FoundationElement,
					foundationItemModel.CompositeInnerFoundation?.FoundationElement
				});
				if (foundationGroupModel2 != null)
				{
					O9IsEySFUpH = foundationGroupModel2;
					bcAs7yg93VU(foundationGroupModel2.CoreRebarSettings);
					OnPropertyChanged("SelectedGroup");
					OnPropertyChanged("CoreRebarSettings");
					dSss1sqPaVL(foundationGroupModel2);
				}
				SelectedFoundation = foundationItemModel;
				if (foundationGroupModel2 != null)
				{
					dSss1sqPaVL(foundationGroupModel2);
				}
				int num2 = 0;
				if (!foundationItemModel.IsMongCoc)
				{
					num2 += EuisOt4cEBT(TopRebarList, FoundationRebarLayer.Top);
					num2 += EuisOt4cEBT(BottomRebarList, FoundationRebarLayer.Bottom);
					num2 += LE0sOzGFm4D();
					num2 += iSnsOoQnDQe(SideHorizontalRebarList, bool_41: false);
					num2 += iSnsOoQnDQe(SideVerticalRebarList, bool_41: true);
					num2 += Ihesqcyljc6();
					num2 += SDZsqZfFmXC();
				}
				else
				{
					num2 += zF7sqvuJdZX(foundationItemModel);
				}
				if (foundationItemModel.HasCompositeCoreStep || foundationItemModel.CompositeInnerFoundation != null)
				{
					num2 += qc6sqGkAHlH(foundationItemModel);
					double value = ((foundationItemModel.CompositeInnerFoundation == null) ? foundationItemModel.BasePoint.Z : foundationItemModel.CompositeInnerFoundation.TopPoint.Z) + ((FoundationSlabModel)J7ysEe0VCUH).CoverSide.UkxndTOb2wG();
					double value2 = foundationItemModel.TopPoint.Z - ((FoundationSlabModel)J7ysEe0VCUH).CoverTop.UkxndTOb2wG();
					List<(double, double)> list = foundationItemModel.CompositeInnerBoundaryVertices ?? foundationItemModel.BoundaryHoles?.FirstOrDefault();
					if (list != null && list.Count >= 3)
					{
						num2 += iSnsOoQnDQe(SideHorizontalRebarList, bool_41: false, list, value, value2, bool_42: true);
						num2 += iSnsOoQnDQe(SideVerticalRebarList, bool_41: true, list, value, value2, bool_42: true);
					}
				}
				if (IsCoreToolMode && foundationItemModel.HasCoreUpstand && foundationGroupModel2 != null && foundationGroupModel2.CoreRebarSettings?.IsEnabled == true)
				{
					num2 += jdEsqhtwmd4(foundationItemModel, foundationGroupModel2);
				}
				num += num2;
				if (bool_41)
				{
					dlIs7r3Xcdc(foundationItemModel);
				}
			}
			transaction.Commit();
		}
		catch (Exception)
		{
		}
		finally
		{
			if (selectedGroup != null)
			{
				O9IsEySFUpH = selectedGroup;
				bcAs7yg93VU(selectedGroup.CoreRebarSettings);
				OnPropertyChanged("SelectedGroup");
				OnPropertyChanged("CoreRebarSettings");
				dSss1sqPaVL(selectedGroup);
			}
			if (selectedFoundation != null)
			{
				SelectedFoundation = selectedFoundation;
			}
			if (selectedGroup != null)
			{
				dSss1sqPaVL(selectedGroup);
			}
			if (selectedRow != null)
			{
				SelectedRow = selectedRow;
			}
			ex1sEqLfO8E = flag;
		}
		return num;
	}

	private ViewPlan qpts1UfqhjP(Document document_1, UIDocument uidocument_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, ViewFamilyType viewFamilyType_0, double double_16, string string_20 = null)
	{
		if (document_1 == null || efj1Pjn2Mp6NNsuaeNp6_0 == null)
		{
			return null;
		}
		double num = efj1Pjn2Mp6NNsuaeNp6_0.BasePoint?.X ?? 0.0;
		double num2 = efj1Pjn2Mp6NNsuaeNp6_0.BasePoint?.Y ?? 0.0;
		double num3 = efj1Pjn2Mp6NNsuaeNp6_0.BasePoint?.Z ?? 0.0;
		double X7V3fnM7Gew = efj1Pjn2Mp6NNsuaeNp6_0.TopPoint?.Z ?? (num3 + efj1Pjn2Mp6NNsuaeNp6_0.Thickness.UkxndTOb2wG());
		Math.Max(1.0, efj1Pjn2Mp6NNsuaeNp6_0.Length.UkxndTOb2wG());
		Math.Max(1.0, efj1Pjn2Mp6NNsuaeNp6_0.Width.UkxndTOb2wG());
		double num4 = 150.0;
		double num6;
		double num7;
		double num8;
		double num9;
		if (efj1Pjn2Mp6NNsuaeNp6_0.DetectedLeanConcrete == null)
		{
			double num5 = Math.Max(0.0, LeanConcreteOffsetMm);
			num6 = 0.0 - num5;
			num7 = 0.0 - num5;
			num8 = efj1Pjn2Mp6NNsuaeNp6_0.Length + num5;
			num9 = efj1Pjn2Mp6NNsuaeNp6_0.Width + num5;
		}
		else
		{
			num6 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedLeanConcrete.MinXMm;
			num7 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedLeanConcrete.MinYMm;
			num8 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedLeanConcrete.MaxXMm;
			num9 = efj1Pjn2Mp6NNsuaeNp6_0.DetectedLeanConcrete.MaxYMm;
		}
		XYZ xYZ = new XYZ(num + (num6 - num4).UkxndTOb2wG(), num2 + (num7 - num4).UkxndTOb2wG(), num3 - 4.0);
		XYZ xYZ2 = new XYZ(num + (num8 + num4).UkxndTOb2wG(), num2 + (num9 + num4).UkxndTOb2wG(), X7V3fnM7Gew + 2.0);
		ViewPlan viewPlan = null;
		Level level = null;
		if (efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement != null && efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.LevelId != ElementId.InvalidElementId)
		{
			level = document_1.GetElement(efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.LevelId) as Level;
		}
		if (level == null)
		{
			level = (from Level lv in new FilteredElementCollector(document_1).OfClass(typeof(Level))
				orderby Math.Abs(lv.Elevation - X7V3fnM7Gew)
				select lv).FirstOrDefault();
		}
		List<ViewPlan> source = (from ViewPlan v in new FilteredElementCollector(document_1).OfClass(typeof(ViewPlan))
			where !v.IsTemplate && (v.ViewType == ViewType.EngineeringPlan || v.ViewType == ViewType.FloorPlan) && v.GenLevel != null
			select v).ToList();
		ViewPlan viewPlan2 = ((uidocument_0?.ActiveView is ViewPlan && !uidocument_0.ActiveView.IsTemplate) ? ((ViewPlan)uidocument_0.ActiveView) : source.OrderBy((ViewPlan v) => Math.Abs(v.GenLevel.Elevation - X7V3fnM7Gew)).FirstOrDefault());
		if (viewPlan2 != null)
		{
			try
			{
				ElementId elementId = ((viewFamilyType_0 == null || !(viewFamilyType_0.Id != ElementId.InvalidElementId)) ? viewPlan2.GetTypeId() : viewFamilyType_0.Id);
				if (elementId != null && elementId != ElementId.InvalidElementId)
				{
					viewPlan = ViewSection.CreateCallout(document_1, viewPlan2.Id, elementId, xYZ, xYZ2) as ViewPlan;
				}
			}
			catch
			{
			}
		}
		if (viewPlan == null && viewFamilyType_0 != null && level != null)
		{
			try
			{
				viewPlan = ViewPlan.Create(document_1, viewFamilyType_0.Id, level.Id);
			}
			catch
			{
			}
		}
		if (viewPlan != null)
		{
			try
			{
				viewPlan.ViewTemplateId = ElementId.InvalidElementId;
			}
			catch
			{
			}
			try
			{
				viewPlan.CropBoxActive = true;
				viewPlan.CropBoxVisible = false;
				BoundingBoxXYZ cropBox = viewPlan.CropBox;
				cropBox.Min = new XYZ(xYZ.X, xYZ.Y, cropBox.Min.Z);
				cropBox.Max = new XYZ(xYZ2.X, xYZ2.Y, cropBox.Max.Z);
				viewPlan.CropBox = cropBox;
			}
			catch
			{
			}
			try
			{
				double num10 = viewPlan.GenLevel?.Elevation ?? level?.Elevation ?? 0.0;
				double num11 = X7V3fnM7Gew - num10;
				double num12 = num3 - num10;
				PlanViewRange viewRange = viewPlan.GetViewRange();
				Level genLevel = viewPlan.GenLevel;
				object obj5;
				if (genLevel == null)
				{
					obj5 = null;
				}
				else
				{
					obj5 = genLevel.Id;
					if (obj5 != null)
					{
						goto IL_0054;
					}
				}
				if (level != null)
				{
					obj5 = level.Id;
					if (obj5 != null)
					{
						goto IL_0054;
					}
				}
				else
				{
					obj5 = null;
				}
				obj5 = ElementId.InvalidElementId;
				goto IL_0054;
				IL_0054:
				ElementId elementId2 = (ElementId)obj5;
				if (elementId2 != ElementId.InvalidElementId)
				{
					try
					{
						viewRange.SetLevelId(PlanViewPlane.TopClipPlane, elementId2);
					}
					catch
					{
					}
					try
					{
						viewRange.SetLevelId(PlanViewPlane.CutPlane, elementId2);
					}
					catch
					{
					}
					try
					{
						viewRange.SetLevelId(PlanViewPlane.BottomClipPlane, elementId2);
					}
					catch
					{
					}
					try
					{
						viewRange.SetLevelId(PlanViewPlane.ViewDepthPlane, elementId2);
					}
					catch
					{
					}
				}
				viewRange.SetOffset(PlanViewPlane.TopClipPlane, num11 + 4.0);
				viewRange.SetOffset(PlanViewPlane.CutPlane, num11 + 1.0);
				viewRange.SetOffset(PlanViewPlane.BottomClipPlane, num12 - 6.0);
				viewRange.SetOffset(PlanViewPlane.ViewDepthPlane, num12 - 9.0);
				viewPlan.SetViewRange(viewRange);
			}
			catch (Exception)
			{
			}
			string string_21 = ((!string.IsNullOrWhiteSpace(string_20)) ? string_20 : ("MB MÓNG " + efj1Pjn2Mp6NNsuaeNp6_0.Mark));
			VTts1Jb2ZTG(document_1, viewPlan, string_21, SelectedDrawingScale);
			GyHs1xQmZ06(document_1, viewPlan, efj1Pjn2Mp6NNsuaeNp6_0);
		}
		return viewPlan;
	}

	private static List<string> bi3s1LpkbXT(string string_20)
	{
		List<string> auM3fHDUb57 = new List<string>();
		try
		{
			lPcsgTxpcj0(Environment.GetEnvironmentVariable("HT_STRUCTURAL_EXT_ROOT"));
			string text = Path.GetDirectoryName(typeof(FoundationSlabDetailingViewModel).Assembly.Location);
			for (int i = 0; i < 7; i++)
			{
				if (string.IsNullOrEmpty(text))
				{
					break;
				}
				lPcsgTxpcj0(Path.Combine(text, "ExtensionData", "HT-Structural.tab"));
				lPcsgTxpcj0(Path.Combine(text, "Core", "ExtensionData", "HT-Structural.tab"));
				lPcsgTxpcj0(Path.Combine(text, "HT-Structural.tab"));
				text = Directory.GetParent(text)?.FullName;
			}
			lPcsgTxpcj0("F:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\Core\\ExtensionData\\HT-Structural.tab");
		}
		catch
		{
		}
		return auM3fHDUb57;
		void lPcsgTxpcj0(string text2)
		{
			if (!string.IsNullOrWhiteSpace(text2))
			{
				string[] array = new string[5] { string_20, "2024", "2025", "2023", "2026" };
				foreach (string text3 in array)
				{
					if (!string.IsNullOrWhiteSpace(text3))
					{
						string text4 = Path.Combine(text2, text3, "Family");
						if (Directory.Exists(text4) && !auM3fHDUb57.Contains(text4))
						{
							auM3fHDUb57.Add(text4);
						}
					}
				}
			}
		}
	}

	private static Family gb4s1COnYeI(Document document_1, string string_20)
	{
		if (string.IsNullOrWhiteSpace(string_20))
		{
			return null;
		}
		return new FilteredElementCollector(document_1).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family fm) => string.Equals(fm.Name, string_20, StringComparison.OrdinalIgnoreCase));
	}

	private static Family iZJs1iFPpqj(Document document_1, string string_20, params string[] fileNames)
	{
		foreach (string item in bi3s1LpkbXT(string_20))
		{
			foreach (string text in fileNames)
			{
				try
				{
					string text2 = Directory.GetFiles(item, text + ".rfa", SearchOption.AllDirectories).FirstOrDefault();
					if (string.IsNullOrEmpty(text2))
					{
						continue;
					}
					Family family = null;
					using (Transaction transaction = new Transaction(document_1, "Nạp family HT"))
					{
						transaction.Start();
						if (!document_1.LoadFamily(text2, out family))
						{
							family = gb4s1COnYeI(document_1, Path.GetFileNameWithoutExtension(text2));
						}
						transaction.Commit();
					}
					if (family == null)
					{
						continue;
					}
					return family;
				}
				catch
				{
				}
			}
		}
		return null;
	}

	private static void UGxs1e00O52(Document document_1, string string_20, MbCtMongCocSettings mbCtMongCocSettings_0)
	{
		if (document_1 == null || mbCtMongCocSettings_0 == null)
		{
			return;
		}
		try
		{
			if (mbCtMongCocSettings_0.IsCreateBreakLine && gb4s1COnYeI(document_1, mbCtMongCocSettings_0.BreakLineFamilyName) == null)
			{
				Family family = iZJs1iFPpqj(document_1, string_20, mbCtMongCocSettings_0.BreakLineFamilyName, "@BS-Break Line _Nhieu ty le");
				if (family != null)
				{
					mbCtMongCocSettings_0.BreakLineFamilyName = family.Name;
				}
			}
		}
		catch
		{
		}
	}

	private static void s7vs1l7YnSJ(Document document_1, string string_20, McnMongCocSettings mcnMongCocSettings_0)
	{
		if (document_1 == null || mcnMongCocSettings_0 == null)
		{
			return;
		}
		try
		{
			if (mcnMongCocSettings_0.IsCreateBreakLine && gb4s1COnYeI(document_1, mcnMongCocSettings_0.BreakLineFamilyName) == null)
			{
				Family family = iZJs1iFPpqj(document_1, string_20, mcnMongCocSettings_0.BreakLineFamilyName, "@BS-Break Line _Nhieu ty le");
				if (family != null)
				{
					mcnMongCocSettings_0.BreakLineFamilyName = family.Name;
				}
			}
			if (!mcnMongCocSettings_0.IsPlace2DPile || gb4s1COnYeI(document_1, mcnMongCocSettings_0.PileFamilyName) != null)
			{
				return;
			}
			Family family2 = gb4s1COnYeI(document_1, "BS_FM_Detail Cọc 2D") ?? iZJs1iFPpqj(document_1, string_20, mcnMongCocSettings_0.PileFamilyName, "BS_FM_Detail Cọc 2D", "BS_FM_Detail Coc 2D");
			if (family2 != null)
			{
				mcnMongCocSettings_0.PileFamilyName = family2.Name;
				List<string> list = (from id in family2.GetFamilySymbolIds()
					select (document_1.GetElement(id) as FamilySymbol)?.Name into n
					where n != null
					select n).ToList();
				if (!list.Contains(mcnMongCocSettings_0.PileFamilyTypeName ?? ""))
				{
					mcnMongCocSettings_0.PileFamilyTypeName = list.FirstOrDefault();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static ViewSection uM0s1MtC4wY(Document document_1, object object_6, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		if (((ViewFamilyType)object_6).ViewFamily != ViewFamily.Detail)
		{
			return ViewSection.CreateSection(document_1, ((Element)object_6).Id, boundingBoxXYZ_0);
		}
		return ViewSection.CreateDetail(document_1, ((Element)object_6).Id, boundingBoxXYZ_0);
	}

	private static void x6ls19PEI4J(Document document_1, Autodesk.Revit.DB.View view_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		if (document_1 == null || view_0 == null || efj1Pjn2Mp6NNsuaeNp6_0?.FoundationElement == null)
		{
			return;
		}
		try
		{
			IList<Rebar> list = RebarHostData.GetRebarHostData(efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement)?.GetRebarsInHost();
			if (list == null || list.Count == 0)
			{
				return;
			}
			using Transaction transaction = new Transaction(document_1, "Ẩn thép dưới bê tông (MB móng)");
			transaction.Start();
			foreach (Rebar item in list)
			{
				try
				{
					item.SetUnobscuredInView(view_0, unobscured: false);
				}
				catch
				{
				}
			}
			transaction.Commit();
		}
		catch (Exception)
		{
		}
	}

	private static void GyHs1xQmZ06(Document document_1, ViewPlan viewPlan_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		if (document_1 == null || viewPlan_0 == null || efj1Pjn2Mp6NNsuaeNp6_0?.DetectedPiles == null || efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles.Count == 0 || efj1Pjn2Mp6NNsuaeNp6_0.BasePoint == null)
		{
			return;
		}
		try
		{
			GraphicsStyle JQi3f9RZmKL = null;
			try
			{
				Category category = document_1.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
				if (category?.SubCategories != null)
				{
					Category category2 = null;
					foreach (Category subCategory in category.SubCategories)
					{
						string text = (subCategory.Name ?? "").ToUpperInvariant();
						if (text == "<HIDDEN>" || text == "<KHUẤT>")
						{
							category2 = subCategory;
							break;
						}
						if (category2 == null && (text.Contains("HIDDEN") || text.Contains("KHUAT") || text.Contains("KHUẤT") || text.Contains("DASH")))
						{
							category2 = subCategory;
						}
					}
					JQi3f9RZmKL = category2?.GetGraphicsStyle(GraphicsStyleType.Projection);
				}
			}
			catch
			{
			}
			double z = ((viewPlan_0.GenLevel != null) ? viewPlan_0.GenLevel.Elevation : efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Z);
			XYZ dx = (efj1Pjn2Mp6NNsuaeNp6_0.DirectionX ?? XYZ.BasisX).Normalize();
			XYZ dy = (efj1Pjn2Mp6NNsuaeNp6_0.DirectionY ?? XYZ.BasisY).Normalize();
			XYZ cDo3fMWBfLi = new XYZ(efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.X, efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Y, z);
			foreach (FoundationPileInfo detectedPile in efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles)
			{
				XYZ xYZ = Nd3sg311Ecq(detectedPile.CenterXMm, detectedPile.CenterYMm);
				if (!detectedPile.IsCircular)
				{
					double num = (detectedPile.WidthXMm * 0.5).UkxndTOb2wG();
					double num2 = (detectedPile.WidthYMm * 0.5).UkxndTOb2wG();
					if (!(num < 0.05) && !(num2 < 0.05))
					{
						XYZ xYZ2 = xYZ - dx * num - dy * num2;
						XYZ xYZ3 = xYZ + dx * num - dy * num2;
						XYZ xYZ4 = xYZ + dx * num + dy * num2;
						XYZ xYZ5 = xYZ - dx * num + dy * num2;
						esCsgZOWUJc(Line.CreateBound(xYZ2, xYZ3));
						esCsgZOWUJc(Line.CreateBound(xYZ3, xYZ4));
						esCsgZOWUJc(Line.CreateBound(xYZ4, xYZ5));
						esCsgZOWUJc(Line.CreateBound(xYZ5, xYZ2));
					}
				}
				else
				{
					double num3 = (Math.Max(detectedPile.WidthXMm, detectedPile.WidthYMm) * 0.5).UkxndTOb2wG();
					if (!(num3 < 0.05))
					{
						esCsgZOWUJc(Arc.Create(xYZ, num3, 0.0, Math.PI, dx, dy));
						esCsgZOWUJc(Arc.Create(xYZ, num3, Math.PI, Math.PI * 2.0, dx, dy));
					}
				}
			}
			XYZ Nd3sg311Ecq(double double_16, double double_17)
			{
				return cDo3fMWBfLi + dx * double_16.UkxndTOb2wG() + dy * double_17.UkxndTOb2wG();
			}
			void esCsgZOWUJc(Curve curve_0)
			{
				try
				{
					DetailCurve detailCurve = document_1.Create.NewDetailCurve(viewPlan_0, curve_0);
					if (detailCurve != null && JQi3f9RZmKL != null)
					{
						detailCurve.LineStyle = JQi3f9RZmKL;
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static MbCtMongCocSettings Oags1mclDPr(MbCtMongCocSettings mbCtMongCocSettings_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, bool bool_41, bool bool_42)
	{
		MbCtMongCocSettings mbCtMongCocSettings = null;
		try
		{
			if (mbCtMongCocSettings_0 != null)
			{
				mbCtMongCocSettings = JsonConvert.DeserializeObject<MbCtMongCocSettings>(JsonConvert.SerializeObject(mbCtMongCocSettings_0));
			}
		}
		catch
		{
		}
		if (mbCtMongCocSettings == null)
		{
			mbCtMongCocSettings = new MbCtMongCocSettings();
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0?.FoundationElement != null && !string.IsNullOrWhiteSpace(efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.Name))
		{
			mbCtMongCocSettings.SelectedFoundationTypeName = efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.Name;
		}
		if (!bool_41)
		{
			if (bool_42)
			{
				mbCtMongCocSettings.IsTagBottomXRebar = false;
				mbCtMongCocSettings.IsTagBottomYRebar = false;
				mbCtMongCocSettings.IsTagTopXRebar = true;
				mbCtMongCocSettings.IsTagTopYRebar = true;
				if (string.IsNullOrWhiteSpace(mbCtMongCocSettings_0?.SelectedTopViewTemplateName) || !(mbCtMongCocSettings_0.SelectedTopViewTemplateName != "<Không áp dụng>"))
				{
					if (!string.IsNullOrWhiteSpace(mbCtMongCocSettings_0?.SelectedBottomViewTemplateName) && mbCtMongCocSettings_0.SelectedBottomViewTemplateName != "<Không áp dụng>")
					{
						mbCtMongCocSettings.SelectedTopViewTemplateName = mbCtMongCocSettings_0.SelectedBottomViewTemplateName;
					}
				}
				else
				{
					mbCtMongCocSettings.SelectedTopViewTemplateName = mbCtMongCocSettings_0.SelectedTopViewTemplateName;
				}
			}
		}
		else
		{
			mbCtMongCocSettings.IsTagBottomXRebar = true;
			mbCtMongCocSettings.IsTagBottomYRebar = true;
			mbCtMongCocSettings.IsTagTopXRebar = false;
			mbCtMongCocSettings.IsTagTopYRebar = false;
			if (!string.IsNullOrWhiteSpace(mbCtMongCocSettings_0?.SelectedBottomViewTemplateName) && mbCtMongCocSettings_0.SelectedBottomViewTemplateName != "<Không áp dụng>")
			{
				mbCtMongCocSettings.SelectedBottomViewTemplateName = mbCtMongCocSettings_0.SelectedBottomViewTemplateName;
			}
		}
		return mbCtMongCocSettings;
	}

	private static McnMongCocSettings SWhs1j8k1oO(object object_6, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		McnMongCocSettings mcnMongCocSettings = null;
		try
		{
			if (object_6 != null)
			{
				mcnMongCocSettings = JsonConvert.DeserializeObject<McnMongCocSettings>(JsonConvert.SerializeObject(object_6));
			}
		}
		catch
		{
		}
		if (mcnMongCocSettings == null)
		{
			mcnMongCocSettings = new McnMongCocSettings();
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0?.FoundationElement != null && !string.IsNullOrWhiteSpace(efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.Name))
		{
			mcnMongCocSettings.SelectedFoundationTypeName = efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement.Name;
		}
		return mcnMongCocSettings;
	}

	internal (List<ViewSheet>, List<Autodesk.Revit.DB.View>, List<string>, List<string>) ljrs1NWaSFk(UIApplication uiapplication_0, bool bool_41)
	{
		List<string> list = new List<string>();
		List<(FoundationItemModel, FoundationGroupModel)> list2 = gHxs1VQrUr1(bool_41);
		if (list2.Count != 0)
		{
			return z85s1TBhQV7(uiapplication_0, list2, !SuppressAutoConfigLoad, bool_42: true, list);
		}
		string item = ((bool_41 && qbhsOl3BCtV().Count == 0) ? "Khong co mong nao duoc tich chon de xuat ban ve Revit." : "Chua co du lieu mong de xuat ban ve Revit.");
		list.Add(item);
		return (new List<ViewSheet>(), new List<Autodesk.Revit.DB.View>(), new List<string>(), list);
	}

	private void EKYs1cXCtOp()
	{
		List<(FoundationItemModel, FoundationGroupModel)> Syd3fj3s2H6 = gHxs1VQrUr1();
		if (Syd3fj3s2H6.Count != 0)
		{
			if (auXsECPNfJZ != null && Oa6sEiJ3vmY != null)
			{
				auXsECPNfJZ.pYdH7eG91JX((UIApplication app) =>
				{
					z85s1TBhQV7(app, Syd3fj3s2H6, bool_41: true, bool_42: false, new List<string>());
				});
				Oa6sEiJ3vmY.Raise();
			}
		}
		else
		{
			System.Windows.MessageBox.Show((IsExportAllFoundations && qbhsOl3BCtV().Count == 0) ? "Vui lòng tích chọn ít nhất một móng để xuất bản vẽ Revit." : "Chưa có dữ liệu móng để xuất bản vẽ Revit.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private (List<ViewSheet>, List<Autodesk.Revit.DB.View>, List<string>, List<string>) z85s1TBhQV7(UIApplication uiapplication_0, List<(FoundationItemModel, FoundationGroupModel)> list_7, bool bool_41, bool bool_42, List<string> list_8)
	{
		List<ViewSheet> list = new List<ViewSheet>();
		HashSet<long> hashSet = new HashSet<long>();
		List<Autodesk.Revit.DB.View> list2 = new List<Autodesk.Revit.DB.View>();
		List<string> list3 = new List<string>();
		if (list_8 == null)
		{
			list_8 = new List<string>();
		}
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		Document document = uIDocument?.Document;
		if (document != null)
		{
			QsjsELA8JSh = document;
			try
			{
				ViewSheet viewSheet = null;
				int num = 0;
				if (!ikWsKa88QG4)
				{
					WMUs5FFHoq5();
				}
				cvlsKEWXfXp.Clear();
				using (TransactionGroup transactionGroup = new TransactionGroup(document, "Tạo Bản Vẽ Móng Đài Cọc"))
				{
					transactionGroup.Start();
					C0Vs1HDyaoW(document, list_7, bool_41);
					MbCtMongCocSettings eej3f3tHiBx = FeSs1PSVK2o(document, RevitPlanBottomConfigName);
					MbCtMongCocSettings mbCtMongCocSettings_ = FeSs1PSVK2o(document, RevitPlanTopConfigName);
					McnMongCocSettings fCP3fTJvE6r = GXos1RuUklW(document, RevitSectionConfigName);
					List<ViewFamilyType> source = new FilteredElementCollector(document).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().ToList();
					object obj;
					if (!string.IsNullOrWhiteSpace(fCP3fTJvE6r?.SelectedSectionViewFamilyTypeName))
					{
						obj = source.FirstOrDefault((ViewFamilyType viewFamilyType2) => (viewFamilyType2.ViewFamily == ViewFamily.Section || viewFamilyType2.ViewFamily == ViewFamily.Detail) && string.Equals(viewFamilyType2.Name, fCP3fTJvE6r.SelectedSectionViewFamilyTypeName, StringComparison.OrdinalIgnoreCase));
						if (obj != null)
						{
							goto IL_0120;
						}
					}
					else
					{
						obj = null;
					}
					obj = source.FirstOrDefault((ViewFamilyType viewFamilyType2) => viewFamilyType2.ViewFamily == ViewFamily.Section) ?? source.FirstOrDefault((ViewFamilyType viewFamilyType2) => viewFamilyType2.ViewFamily == ViewFamily.Detail);
					goto IL_0120;
					IL_0158:
					object obj2;
					ViewFamilyType viewFamilyType_ = (ViewFamilyType)obj2;
					ViewFamilyType viewFamilyType;
					if (viewFamilyType == null)
					{
						transactionGroup.RollBack();
						if (!bool_42)
						{
							System.Windows.MessageBox.Show("Không tìm thấy ViewFamilyType cho Section trong dự án.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						else
						{
							list_8.Add("Khong tim thay ViewFamilyType cho Section trong du an.");
						}
						return (list, list2, list3, list_8);
					}
					List<(FoundationItemModel, ViewPlan, ViewPlan, ViewSection, ViewSection)> list4 = new List<(FoundationItemModel, ViewPlan, ViewPlan, ViewSection, ViewSection)>();
					using (Transaction transaction = new Transaction(document, "Tạo Views Móng Đài Cọc"))
					{
						transaction.Start();
						foreach (var item8 in list_7)
						{
							FoundationItemModel item = item8.Item1;
							FoundationGroupModel item2 = item8.Item2;
							ViewPlan viewPlan = null;
							ViewPlan viewPlan2 = null;
							ViewSection viewSection = null;
							ViewSection viewSection2 = null;
							double num2 = item.BasePoint?.X ?? 0.0;
							double num3 = item.BasePoint?.Y ?? 0.0;
							double num4 = item.BasePoint?.Z ?? 0.0;
							double num5 = item.TopPoint?.Z ?? (num4 + item.Thickness.UkxndTOb2wG());
							double num6 = item.Length.UkxndTOb2wG();
							double num7 = item.Width.UkxndTOb2wG();
							double num8 = Math.Max(1.0, num5 - num4);
							double x = num2 + ((item.SectionCutU <= 0.0) ? (item.Length * 0.5) : item.SectionCutU).UkxndTOb2wG();
							double y = num3 + ((item.SectionCutV <= 0.0) ? (item.Width * 0.5) : item.SectionCutV).UkxndTOb2wG();
							double z = Math.Max(1.0, ((item.SectionFarClipX <= 0.0) ? 600.0 : item.SectionFarClipX).UkxndTOb2wG());
							double z2 = Math.Max(1.0, ((item.SectionFarClipY <= 0.0) ? 600.0 : item.SectionFarClipY).UkxndTOb2wG());
							double double_ = 600.0.UkxndTOb2wG();
							double num9 = ((item.DetectedLeanConcrete?.ThicknessMm ?? Math.Max(50.0, item.LeanConcreteThicknessMm)) + 400.0).UkxndTOb2wG();
							double num10 = 200.0.UkxndTOb2wG();
							double num11 = 200.0.UkxndTOb2wG();
							bool flag = item.ShowSectionCutX;
							bool showSectionCutY = item.ShowSectionCutY;
							if (!flag && !showSectionCutY)
							{
								flag = true;
							}
							if (flag)
							{
								Autodesk.Revit.DB.Transform identity = Autodesk.Revit.DB.Transform.Identity;
								identity.Origin = new XYZ(num2 + num6 * 0.5, y, (num4 + num5) * 0.5);
								int num12 = ((item.SectionLookSignX >= 0) ? 1 : (-1));
								identity.BasisX = ((num12 < 0) ? XYZ.BasisX : (-XYZ.BasisX));
								identity.BasisY = XYZ.BasisZ;
								identity.BasisZ = identity.BasisX.CrossProduct(identity.BasisY);
								BoundingBoxXYZ boundingBoxXYZ_ = new BoundingBoxXYZ
								{
									Transform = identity,
									Min = new XYZ((0.0 - num6) * 0.5 - num11, (0.0 - num8) * 0.5 - num9, 0.0),
									Max = new XYZ(num6 * 0.5 + num11, num8 * 0.5 + num10, z)
								};
								viewSection = uM0s1MtC4wY(document, viewFamilyType, boundingBoxXYZ_);
								VTts1Jb2ZTG(document, viewSection, item.Mark + "_MCN1", SelectedDrawingScale);
								try
								{
									document.Regenerate();
								}
								catch
								{
								}
								zx5s1Z9Z9Pu(document, viewSection, item);
								if (viewSection != null)
								{
									list2.Add(viewSection);
								}
							}
							if (showSectionCutY)
							{
								Autodesk.Revit.DB.Transform identity2 = Autodesk.Revit.DB.Transform.Identity;
								identity2.Origin = new XYZ(x, num3 + num7 * 0.5, (num4 + num5) * 0.5);
								int num13 = ((item.SectionLookSignY >= 0) ? 1 : (-1));
								identity2.BasisX = ((num13 < 0) ? (-XYZ.BasisY) : XYZ.BasisY);
								identity2.BasisY = XYZ.BasisZ;
								identity2.BasisZ = identity2.BasisX.CrossProduct(identity2.BasisY);
								BoundingBoxXYZ boundingBoxXYZ_2 = new BoundingBoxXYZ
								{
									Transform = identity2,
									Min = new XYZ((0.0 - num7) * 0.5 - num11, (0.0 - num8) * 0.5 - num9, 0.0),
									Max = new XYZ(num7 * 0.5 + num11, num8 * 0.5 + num10, z2)
								};
								viewSection2 = uM0s1MtC4wY(document, viewFamilyType, boundingBoxXYZ_2);
								VTts1Jb2ZTG(document, viewSection2, item.Mark + "_MCN2", SelectedDrawingScale);
								try
								{
									document.Regenerate();
								}
								catch
								{
								}
								zx5s1Z9Z9Pu(document, viewSection2, item);
								if (viewSection2 != null)
								{
									list2.Add(viewSection2);
								}
							}
							bool flag2 = ((item2?.TopRebarList != null && item2.TopRebarList.Count > 0) ? item2.TopRebarList : TopRebarList)?.Any((FoundationRebarSetting r) => r.IsEnabled) ?? false;
							if (!((eej3f3tHiBx?.IsSplitTopBottomPlanViews ?? true) & flag2))
							{
								viewPlan = qpts1UfqhjP(document, uIDocument, item, viewFamilyType_, double_, item.Mark + " - THÉP MÓNG");
							}
							else
							{
								viewPlan = qpts1UfqhjP(document, uIDocument, item, viewFamilyType_, double_, item.Mark + " - THÉP MÓNG LỚP DƯỚI");
								viewPlan2 = qpts1UfqhjP(document, uIDocument, item, viewFamilyType_, double_, item.Mark + " - THÉP MÓNG LỚP TRÊN");
							}
							if (viewPlan != null)
							{
								list2.Add(viewPlan);
							}
							if (viewPlan2 != null)
							{
								list2.Add(viewPlan2);
							}
							list4.Add((item, viewPlan, viewPlan2, viewSection, viewSection2));
						}
						transaction.Commit();
					}
					foreach (var item9 in list4)
					{
						bool bool_43 = item9.Item2 != null && item9.Item3 != null;
						if (item9.Item2 != null)
						{
							try
							{
								MbCtMongCocSettings mbCtMongCocSettings = Oags1mclDPr(eej3f3tHiBx, item9.Item1, bool_43, bool_42: false);
								UGxs1e00O52(document, uiapplication_0.Application.VersionNumber, mbCtMongCocSettings);
								MbCtMongCocAnnotator mbCtMongCocAnnotator2 = new MbCtMongCocAnnotator(uIDocument, mbCtMongCocSettings);
								Element foundationElement = item9.Item1.FoundationElement;
								object obj5;
								if (foundationElement != null)
								{
									obj5 = foundationElement.Id;
									if (obj5 != null)
									{
										goto IL_09af;
									}
								}
								else
								{
									obj5 = null;
								}
								obj5 = ElementId.InvalidElementId;
								goto IL_09af;
								IL_09af:
								mbCtMongCocAnnotator2.TargetFoundationElementId = (ElementId)obj5;
								mbCtMongCocAnnotator2.XOxiu239SWK(item9.Item2);
								if (mbCtMongCocSettings.IsCreateBendingDetail)
								{
									x6ls19PEI4J(document, item9.Item2, item9.Item1);
								}
								using Transaction transaction2 = new Transaction(document, "Ve net khuat coc MB");
								transaction2.Start();
								GyHs1xQmZ06(document, item9.Item2, item9.Item1);
								transaction2.Commit();
							}
							catch (Exception ex)
							{
								if (bool_42)
								{
									list_8.Add("MbCtMongCoc Bottom (" + item9.Item1.Mark + "): " + ex.Message);
								}
							}
						}
						if (item9.Item3 != null)
						{
							try
							{
								MbCtMongCocSettings mbCtMongCocSettings2 = Oags1mclDPr(mbCtMongCocSettings_, item9.Item1, bool_41: false, bool_42: true);
								if (string.IsNullOrWhiteSpace(mbCtMongCocSettings2.SelectedTopViewTemplateName) && !string.IsNullOrWhiteSpace(eej3f3tHiBx?.SelectedBottomViewTemplateName))
								{
									mbCtMongCocSettings2.SelectedTopViewTemplateName = eej3f3tHiBx.SelectedBottomViewTemplateName;
								}
								UGxs1e00O52(document, uiapplication_0.Application.VersionNumber, mbCtMongCocSettings2);
								MbCtMongCocAnnotator mbCtMongCocAnnotator3 = new MbCtMongCocAnnotator(uIDocument, mbCtMongCocSettings2);
								Element foundationElement2 = item9.Item1.FoundationElement;
								object obj6;
								if (foundationElement2 != null)
								{
									obj6 = foundationElement2.Id;
									if (obj6 != null)
									{
										goto IL_0ac5;
									}
								}
								else
								{
									obj6 = null;
								}
								obj6 = ElementId.InvalidElementId;
								goto IL_0ac5;
								IL_0ac5:
								mbCtMongCocAnnotator3.TargetFoundationElementId = (ElementId)obj6;
								mbCtMongCocAnnotator3.XOxiu239SWK(item9.Item3);
								if (mbCtMongCocSettings2.IsCreateBendingDetail)
								{
									x6ls19PEI4J(document, item9.Item3, item9.Item1);
								}
								using Transaction transaction3 = new Transaction(document, "Ve net khuat coc MB");
								transaction3.Start();
								GyHs1xQmZ06(document, item9.Item3, item9.Item1);
								transaction3.Commit();
							}
							catch (Exception ex2)
							{
								if (bool_42)
								{
									list_8.Add("MbCtMongCoc Top (" + item9.Item1.Mark + "): " + ex2.Message);
								}
							}
						}
						try
						{
							McnMongCocSettings mcnMongCocSettings = SWhs1j8k1oO(fCP3fTJvE6r, item9.Item1);
							s7vs1l7YnSJ(document, uiapplication_0.Application.VersionNumber, mcnMongCocSettings);
							McnMongCocAnnotator ptwLISiGKCofAy6EX3t3 = new McnMongCocAnnotator(uIDocument, mcnMongCocSettings);
							Element foundationElement3 = item9.Item1.FoundationElement;
							object obj7;
							if (foundationElement3 != null)
							{
								obj7 = foundationElement3.Id;
								if (obj7 != null)
								{
									goto IL_08ca;
								}
							}
							else
							{
								obj7 = null;
							}
							obj7 = ElementId.InvalidElementId;
							goto IL_08ca;
							IL_08ca:
							ptwLISiGKCofAy6EX3t3.TargetFoundationElementId = (ElementId)obj7;
							McnMongCocAnnotator ptwLISiGKCofAy6EX3t4 = ptwLISiGKCofAy6EX3t3;
							if (item9.Item4 != null)
							{
								ptwLISiGKCofAy6EX3t4.I1jiG4QAMWi(item9.Item4);
							}
							if (item9.Item5 != null)
							{
								ptwLISiGKCofAy6EX3t4.I1jiG4QAMWi(item9.Item5);
							}
						}
						catch (Exception ex3)
						{
							if (bool_42)
							{
								list_8.Add("McnMongCoc (" + item9.Item1.Mark + "): " + ex3.Message);
							}
						}
					}
					using (Transaction transaction4 = new Transaction(document, "Dàn Bản Vẽ Móng Vào Khung Tên Revit"))
					{
						transaction4.Start();
						ElementId elementId = ((SelectedRevitTitleBlock != null && SelectedRevitTitleBlock.SymbolId != ElementId.InvalidElementId) ? SelectedRevitTitleBlock.SymbolId : new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().FirstElementId());
						for (int num14 = 0; num14 < list4.Count; num14++)
						{
							(FoundationItemModel, ViewPlan, ViewPlan, ViewSection, ViewSection) tuple = list4[num14];
							FoundationItemModel item3 = tuple.Item1;
							ViewPlan item4 = tuple.Item2;
							ViewPlan item5 = tuple.Item3;
							ViewSection item6 = tuple.Item4;
							ViewSection item7 = tuple.Item5;
							ViewSheet viewSheet2 = null;
							if (num14 == 0 && list4.Count == 1 && SelectedSheetOption != null && !SelectedSheetOption.IsCreateNew && SelectedSheetOption.SheetId != ElementId.InvalidElementId)
							{
								viewSheet2 = document.GetElement(SelectedSheetOption.SheetId) as ViewSheet;
							}
							if (viewSheet2 == null)
							{
								viewSheet2 = ViewSheet.Create(document, elementId ?? ElementId.InvalidElementId);
								viewSheet2.Name = "CHI TIẾT THÉP MÓNG " + item3.Mark;
								gews1bucOJR(document, viewSheet2, "KC-M" + item3.Mark);
							}
							if (viewSheet2 != null)
							{
								bhws1DXwNaq(document, viewSheet2, elementId);
								nBMs13U2qbK(document, viewSheet2, item4, item5, item6, item7);
								viewSheet = viewSheet2;
								if (hashSet.Add(viewSheet2.Id.bqynAg4Pog4()))
								{
									list.Add(viewSheet2);
								}
								num++;
							}
						}
						transaction4.Commit();
					}
					transactionGroup.Assimilate();
					goto end_IL_0077;
					IL_0120:
					viewFamilyType = (ViewFamilyType)obj;
					if (!string.IsNullOrWhiteSpace(eej3f3tHiBx?.SelectedPlanViewFamilyTypeName))
					{
						obj2 = source.FirstOrDefault((ViewFamilyType viewFamilyType2) => (viewFamilyType2.ViewFamily == ViewFamily.StructuralPlan || viewFamilyType2.ViewFamily == ViewFamily.FloorPlan) && string.Equals(viewFamilyType2.Name, eej3f3tHiBx.SelectedPlanViewFamilyTypeName, StringComparison.OrdinalIgnoreCase));
						if (obj2 != null)
						{
							goto IL_0158;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = source.OrderByDescending((ViewFamilyType viewFamilyType2) => viewFamilyType2.ViewFamily == ViewFamily.StructuralPlan).FirstOrDefault((ViewFamilyType viewFamilyType2) => viewFamilyType2.ViewFamily == ViewFamily.StructuralPlan || viewFamilyType2.ViewFamily == ViewFamily.FloorPlan);
					goto IL_0158;
					end_IL_0077:;
				}
				JKZs51hkjrY();
				if (cvlsKEWXfXp.Count > 0)
				{
					list3.AddRange(cvlsKEWXfXp.Distinct());
					string value = string.Join(", ", list3);
					if (!ikWsKa88QG4)
					{
						WMUs5FFHoq5();
					}
					cvlsKEWXfXp.Clear();
					if (!bool_42)
					{
						System.Windows.MessageBox.Show($"Sheet {value}: các view vượt vùng vẽ của khung tên ở TL 1:{SelectedDrawingScale}.\nHãy tăng tỉ lệ hoặc chọn khung tên lớn hơn.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}
					else
					{
						list_8.Add($"Sheet {value}: cac view vuot vung ve cua khung ten o TL 1:{SelectedDrawingScale}.");
					}
				}
				if (viewSheet != null)
				{
					try
					{
						uIDocument.ActiveView = viewSheet;
					}
					catch
					{
					}
				}
			}
			catch (Exception ex4)
			{
				if (!bool_42)
				{
					throw;
				}
				list_8.Add("Loi tao ban ve Revit mong: " + ex4.Message);
			}
			return (list, list2, list3, list_8);
		}
		list_8.Add("Khong tim thay Document Revit dang mo.");
		return (list, list2, list3, list_8);
	}

	private void nBMs13U2qbK(Document document_1, ViewSheet viewSheet_0, ViewPlan viewPlan_0, ViewPlan viewPlan_1, ViewSection viewSection_0, ViewSection viewSection_1)
	{
		_003C_003Ec__DisplayClass607_0 CS_0024_003C_003E8__locals19 = new _003C_003Ec__DisplayClass607_0();
		CS_0024_003C_003E8__locals19.BT13fJFwaAI = document_1;
		CS_0024_003C_003E8__locals19.cWy3fDZEutf = viewSheet_0;
		FamilyInstance familyInstance = new FilteredElementCollector(CS_0024_003C_003E8__locals19.BT13fJFwaAI, CS_0024_003C_003E8__locals19.cWy3fDZEutf.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().FirstOrDefault() as FamilyInstance;
		double num = 0.08;
		double num2 = 0.08;
		double num3 = 1.25;
		double num4 = 0.92;
		if (familyInstance != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox((Autodesk.Revit.DB.View)CS_0024_003C_003E8__locals19.cWy3fDZEutf);
			if (boundingBoxXYZ != null && boundingBoxXYZ.Max.X > boundingBoxXYZ.Min.X + 0.1 && boundingBoxXYZ.Max.Y > boundingBoxXYZ.Min.Y + 0.1)
			{
				double num5 = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
				double num6 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				bool flag = num5 >= num6;
				double num7 = ((SelectedRevitTitleBlock == null) ? 0.055 : SelectedRevitTitleBlock.InnerMinXRatio);
				double num8;
				if (SelectedRevitTitleBlock != null)
				{
					num8 = SelectedRevitTitleBlock.InnerMinYRatio;
				}
				else
				{
					num8 = (flag ? 0.065 : 0.155);
				}
				double num9;
				if (SelectedRevitTitleBlock != null)
				{
					num9 = SelectedRevitTitleBlock.InnerMaxXRatio;
				}
				else
				{
					num9 = ((!flag) ? 0.945 : 0.825);
				}
				double num10;
				if (SelectedRevitTitleBlock != null)
				{
					num10 = SelectedRevitTitleBlock.InnerMaxYRatio;
				}
				else
				{
					num10 = ((!flag) ? 0.955 : 0.935);
				}
				num = boundingBoxXYZ.Min.X + num5 * num7;
				num2 = boundingBoxXYZ.Min.Y + num6 * num8;
				num3 = boundingBoxXYZ.Min.X + num5 * num9;
				num4 = boundingBoxXYZ.Min.Y + num6 * num10;
			}
		}
		CS_0024_003C_003E8__locals19.Pyb3fbo1UVh = new XYZ((num + num3) * 0.5, (num2 + num4) * 0.5, 0.0);
		Viewport item = CS_0024_003C_003E8__locals19.h2m3fZqADQ6(viewPlan_0);
		Viewport item2 = CS_0024_003C_003E8__locals19.h2m3fZqADQ6(viewPlan_1);
		Viewport item3 = CS_0024_003C_003E8__locals19.h2m3fZqADQ6(viewSection_0);
		Viewport item4 = CS_0024_003C_003E8__locals19.h2m3fZqADQ6(viewSection_1);
		CS_0024_003C_003E8__locals19.BT13fJFwaAI.Regenerate();
		CS_0024_003C_003E8__locals19.AKv3fvAmElA = 15.0 / 254.0;
		CS_0024_003C_003E8__locals19.hGe3fBRQ4vS = 0.049212598425196846;
		double num11 = 25.0 / 762.0;
		List<List<Viewport>> list = new List<List<Viewport>>
		{
			new List<Viewport> { item, item2 }.Where((Viewport v) => v != null).ToList(),
			new List<Viewport> { item3, item4 }.Where((Viewport v) => v != null).ToList()
		}.Where((List<Viewport> r) => r.Count > 0).ToList();
		double num12 = Math.Max(0.1, num3 - num);
		double num13 = Math.Max(0.1, num4 - num2);
		List<double> list2 = list.Select((List<Viewport> r) => r.Max((Viewport v) => fQ1sgPvBMld(v).Item2) + CS_0024_003C_003E8__locals19.AKv3fvAmElA).ToList();
		List<double> list3 = list.Select((List<Viewport> r) => r.Sum((Viewport v) => fQ1sgPvBMld(v).Item1) + CS_0024_003C_003E8__locals19.hGe3fBRQ4vS * (double)(r.Count - 1)).ToList();
		double num14 = list2.Sum() + num11 * (double)Math.Max(0, list.Count - 1);
		double num15 = ((list3.Count <= 0) ? 0.0 : list3.Max());
		if (!(num14 <= num13) && list.Count > 1)
		{
			List<Viewport> list4 = list.SelectMany((List<Viewport> r) => r).ToList();
			double num16 = list4.Sum((Viewport v) => fQ1sgPvBMld(v).Item1) + CS_0024_003C_003E8__locals19.hGe3fBRQ4vS * (double)(list4.Count - 1);
			if (num16 <= num12)
			{
				list = new List<List<Viewport>> { list4 };
				list2 = new List<double> { list4.Max((Viewport v) => fQ1sgPvBMld(v).Item2) + CS_0024_003C_003E8__locals19.AKv3fvAmElA };
				list3 = new List<double> { num16 };
				num14 = list2[0];
				num15 = num16;
			}
		}
		double num17 = num2 + num14;
		for (int num18 = 0; num18 < list.Count; num18++)
		{
			double num19 = num17;
			double num20 = num + Math.Max(0.0, (num12 - list3[num18]) * 0.5);
			foreach (Viewport item5 in list[num18])
			{
				(double, double) tuple = fQ1sgPvBMld(item5);
				double x = num20 + tuple.Item1 * 0.5;
				double y = num19 - tuple.Item2 * 0.5;
				try
				{
					item5.SetBoxCenter(new XYZ(x, y, 0.0));
				}
				catch
				{
				}
				num20 += tuple.Item1 + CS_0024_003C_003E8__locals19.hGe3fBRQ4vS;
			}
			num17 -= list2[num18] + num11;
		}
		if (!(num14 <= num13 + 1E-06) || num15 > num12 + 1E-06)
		{
			cvlsKEWXfXp.Add(CS_0024_003C_003E8__locals19.cWy3fDZEutf.SheetNumber);
		}
	}

	private static void zx5s1Z9Z9Pu(object object_6, Autodesk.Revit.DB.View view_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		if (object_6 == null || view_0 == null)
		{
			return;
		}
		try
		{
			view_0.CropBoxActive = true;
			view_0.CropBoxVisible = false;
		}
		catch
		{
		}
		try
		{
			object obj2;
			object obj3;
			if (efj1Pjn2Mp6NNsuaeNp6_0?.FoundationElement != null)
			{
				obj2 = RebarHostData.GetRebarHostData(efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement);
				if (obj2 != null)
				{
					obj3 = ((RebarHostData)obj2).GetRebarsInHost();
					goto IL_003b;
				}
			}
			else
			{
				obj2 = null;
			}
			obj3 = null;
			goto IL_003b;
			IL_003b:
			IList<Rebar> list = (IList<Rebar>)obj3;
			if (list == null || list.Count == 0)
			{
				return;
			}
			XYZ origin = view_0.Origin;
			XYZ source = -view_0.ViewDirection;
			foreach (Rebar item2 in list)
			{
				try
				{
					int numberOfBarPositions = item2.NumberOfBarPositions;
					if (numberOfBarPositions < 2)
					{
						continue;
					}
					List<(int, double)> list2 = new List<(int, double)>();
					for (int i = 0; i < numberOfBarPositions; i++)
					{
						if (!item2.DoesBarExistAtPosition(i))
						{
							continue;
						}
						Curve curve = item2.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, i)?.OrderByDescending((Curve c) => c.Length).FirstOrDefault();
						if (!(curve == null))
						{
							XYZ xYZ = curve.Evaluate(0.5, normalized: true);
							try
							{
								xYZ = item2.GetMovedBarTransform(i).OfPoint(xYZ);
							}
							catch
							{
							}
							list2.Add((i, (xYZ - origin).DotProduct(source)));
						}
					}
					if (list2.Count < 2 || !(list2.Max(((int Index, double D) x) => x.D) - list2.Min(((int Index, double D) x) => x.D) >= 125.0 / 762.0))
					{
						continue;
					}
					int item = list2.OrderBy(((int Index, double D) x) => Math.Abs(x.D)).First().Item1;
					foreach (var item3 in list2)
					{
						try
						{
							item2.SetBarHiddenStatus(view_0, item3.Item1, item3.Item1 != item);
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
		}
		catch (Exception)
		{
		}
	}

	private static MbCtMongCocSettings FeSs1PSVK2o(Document document_1, string string_20 = null)
	{
		MbCtMongCocSettings mbCtMongCocSettings = null;
		try
		{
			string text = WHas5diINtr("MbCtMongCoc");
			if (Directory.Exists(text))
			{
				string text2 = Path.Combine(text, ((!string.IsNullOrWhiteSpace(string_20)) ? string_20 : "Default") + ".json");
				string text3 = Path.Combine(text, "Default.json");
				string text4;
				if (File.Exists(text2))
				{
					text4 = text2;
				}
				else
				{
					text4 = (File.Exists(text3) ? text3 : null);
				}
				if (!string.IsNullOrEmpty(text4) && File.Exists(text4))
				{
					mbCtMongCocSettings = JsonConvert.DeserializeObject<MbCtMongCocSettings>(File.ReadAllText(text4, Encoding.UTF8));
				}
			}
		}
		catch
		{
		}
		if (mbCtMongCocSettings == null)
		{
			mbCtMongCocSettings = new MbCtMongCocSettings();
		}
		if (string.IsNullOrEmpty(mbCtMongCocSettings.SelectedDimTypeName) && document_1 != null)
		{
			DimensionType dimensionType = new FilteredElementCollector(document_1).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType d) => d.StyleType == DimensionStyleType.Linear);
			if (dimensionType != null)
			{
				mbCtMongCocSettings.SelectedDimTypeName = dimensionType.Name;
			}
		}
		return mbCtMongCocSettings;
	}

	private static McnMongCocSettings GXos1RuUklW(Document document_1, string string_20 = null)
	{
		McnMongCocSettings mcnMongCocSettings = null;
		try
		{
			string text = WHas5diINtr("McnMongCoc");
			if (Directory.Exists(text))
			{
				string text2 = Path.Combine(text, ((!string.IsNullOrWhiteSpace(string_20)) ? string_20 : "Default") + ".json");
				string text3 = Path.Combine(text, "Default.json");
				string text4;
				if (File.Exists(text2))
				{
					text4 = text2;
				}
				else
				{
					text4 = ((!File.Exists(text3)) ? null : text3);
				}
				if (!string.IsNullOrEmpty(text4) && File.Exists(text4))
				{
					mcnMongCocSettings = JsonConvert.DeserializeObject<McnMongCocSettings>(File.ReadAllText(text4, Encoding.UTF8));
				}
			}
		}
		catch
		{
		}
		if (mcnMongCocSettings == null)
		{
			mcnMongCocSettings = new McnMongCocSettings();
		}
		if (string.IsNullOrEmpty(mcnMongCocSettings.SelectedDimTypeName) && document_1 != null)
		{
			DimensionType dimensionType = new FilteredElementCollector(document_1).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType d) => d.StyleType == DimensionStyleType.Linear);
			if (dimensionType != null)
			{
				mcnMongCocSettings.SelectedDimTypeName = dimensionType.Name;
			}
		}
		return mcnMongCocSettings;
	}

	private static void VTts1Jb2ZTG(Document document_1, object object_6, string string_20, int int_4)
	{
		if (object_6 == null)
		{
			return;
		}
		try
		{
			((Element)object_6).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE)?.Set(0);
		}
		catch
		{
		}
		try
		{
			((Autodesk.Revit.DB.View)object_6).Scale = Math.Max(10, int_4);
		}
		catch
		{
		}
		try
		{
			((Autodesk.Revit.DB.View)object_6).DetailLevel = ViewDetailLevel.Fine;
		}
		catch
		{
		}
		try
		{
			((Autodesk.Revit.DB.View)object_6).DisplayStyle = DisplayStyle.HLR;
		}
		catch
		{
		}
		for (int i = 0; i < 30; i++)
		{
			string name = ((i == 0) ? string_20 : $"{string_20} ({i})");
			try
			{
				((Element)object_6).Name = name;
			}
			catch
			{
				continue;
			}
			break;
		}
		try
		{
			foreach (Rebar item in new FilteredElementCollector(document_1).OfClass(typeof(Rebar)).Cast<Rebar>().ToList())
			{
				try
				{
					item.SetUnobscuredInView((Autodesk.Revit.DB.View)object_6, unobscured: true);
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

	private static void bhws1DXwNaq(Document document_1, object object_6, ElementId elementId_0)
	{
		if (document_1 == null || object_6 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return;
		}
		try
		{
			if (document_1.GetElement(elementId_0) is FamilySymbol { IsActive: false } familySymbol)
			{
				familySymbol.Activate();
				document_1.Regenerate();
			}
			List<FamilyInstance> list = new FilteredElementCollector(document_1, ((Element)object_6).Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().OfType<FamilyInstance>()
				.ToList();
			if (list.Count == 0)
			{
				if (document_1.GetElement(elementId_0) is FamilySymbol symbol)
				{
					document_1.Create.NewFamilyInstance(XYZ.Zero, symbol, (Autodesk.Revit.DB.View)object_6);
				}
			}
			else
			{
				foreach (FamilyInstance item in list)
				{
					if (item.GetTypeId() != elementId_0)
					{
						item.ChangeTypeId(elementId_0);
					}
				}
			}
			document_1.Regenerate();
		}
		catch (Exception)
		{
		}
	}

	private static void gews1bucOJR(object object_6, ViewSheet viewSheet_0, string string_20)
	{
		for (int i = 1; i <= 99; i++)
		{
			string sheetNumber = ((i != 1) ? $"{string_20}-{i:D2}" : string_20);
			try
			{
				viewSheet_0.SheetNumber = sheetNumber;
				break;
			}
			catch
			{
			}
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID")]
	private static extern int Foms1v1fFZK([MarshalAs(UnmanagedType.LPWStr)] string string_20, out Guid guid_0);

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
	private static extern bool gHXs1BCn4Zb(nint intptr_0);

	private static object GetActiveComObject(string progId)
	{
		if (Foms1v1fFZK(progId, out var guid_) != 0)
		{
			throw new COMException("ProgID not found: " + progId);
		}
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	private static string IABs1GjWbJS()
	{
		string text = null;
		try
		{
			string directoryName = Path.GetDirectoryName(typeof(FoundationSlabDetailingViewModel).Assembly.Location);
			if (!string.IsNullOrEmpty(directoryName))
			{
				string text2 = Path.Combine(directoryName, "Template");
				if (Directory.Exists(text2))
				{
					text = text2;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Template");
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
			}
			string path = Path.Combine(text, ".ht_write_test.tmp");
			File.WriteAllText(path, "ok");
			File.Delete(path);
			return text;
		}
		catch
		{
			text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Template");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
	}

	private static string ResolveIsoHtTemplatePath()
	{
		try
		{
			List<string> list = new List<string>();
			string[] array = new string[2]
			{
				Path.GetDirectoryName(typeof(FoundationSlabDetailingViewModel).Assembly.Location) ?? "",
				AppDomain.CurrentDomain.BaseDirectory ?? ""
			};
			foreach (string text in array)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				string text2 = text;
				for (int j = 0; j <= 8; j++)
				{
					if (string.IsNullOrWhiteSpace(text2))
					{
						break;
					}
					list.Add(Path.Combine(text2, "Template"));
					list.Add(Path.Combine(text2, "Resources", "Template"));
					list.Add(Path.Combine(text2, "Features", "Rebar", "Beam", "Main", "Template"));
					list.Add(Path.Combine(text2, "Features", "Rebar", "Column", "Main", "Template"));
					list.Add(Path.Combine(text2, "src", "HtStructural.Addin", "Resources", "Template"));
					list.Add(Path.Combine(text2, "HtStructural", "src", "HtStructural.Addin", "Resources", "Template"));
					text2 = Directory.GetParent(text2)?.FullName;
				}
			}
			list.Add("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\Resources\\Template");
			list.Add("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\Features\\Rebar\\Beam\\Main\\Template");
			list.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Template"));
			list.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Template"));
			string[] array2 = new string[3] { "Iso_HT.dwg", "iso_HT.dwg", "ISO_HT.dwg" };
			foreach (string item in list.Distinct(StringComparer.OrdinalIgnoreCase))
			{
				if (!Directory.Exists(item))
				{
					continue;
				}
				array = array2;
				foreach (string path in array)
				{
					string text3 = Path.Combine(item, path);
					if (File.Exists(text3))
					{
						return text3;
					}
				}
			}
			Assembly assembly = typeof(FoundationSlabDetailingViewModel).Assembly;
			string text4 = assembly.GetManifestResourceNames().FirstOrDefault((string n) => n.EndsWith("Iso_HT.dwg", StringComparison.OrdinalIgnoreCase));
			if (!string.IsNullOrEmpty(text4))
			{
				string text5 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Template");
				if (!Directory.Exists(text5))
				{
					Directory.CreateDirectory(text5);
				}
				string text6 = Path.Combine(text5, "Iso_HT.dwg");
				using Stream stream = assembly.GetManifestResourceStream(text4);
				if (stream != null)
				{
					using (FileStream destination = new FileStream(text6, FileMode.Create, FileAccess.Write, FileShare.Read))
					{
						stream.CopyTo(destination);
					}
					if (File.Exists(text6))
					{
						return text6;
					}
				}
			}
		}
		catch
		{
		}
		return "";
	}

	private static string NxLs1hZIwFw(string string_20)
	{
		if (string.IsNullOrWhiteSpace(string_20))
		{
			return "";
		}
		string text = string_20.Replace('Đ', 'D').Replace('đ', 'd').Normalize(NormalizationForm.FormD);
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		string text2 = text;
		foreach (char c in text2)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
			{
				stringBuilder.Append((c < '\u0080' && (char.IsLetterOrDigit(c) || c == '-' || c == '_')) ? c : '_');
			}
		}
		string text3 = stringBuilder.ToString();
		while (text3.Contains("__"))
		{
			text3 = text3.Replace("__", "_");
		}
		return text3.Trim('_');
	}

	private static string npBs1w0RD6H(TitleBlockMetrics titleBlockMetrics_1)
	{
		if (titleBlockMetrics_1 != null)
		{
			string text = ("HT_TB_" + NxLs1hZIwFw(titleBlockMetrics_1.FamilyName) + "_" + NxLs1hZIwFw(titleBlockMetrics_1.TypeName)).TrimEnd('_');
			if (text.Length <= 120)
			{
				return text;
			}
			return text.Substring(0, 120);
		}
		return "HT_TB_FRAME";
	}

	private string Vaks1QiuhS5(TitleBlockMetrics titleBlockMetrics_1)
	{
		Document qsjsELA8JSh = QsjsELA8JSh;
		object obj;
		if (qsjsELA8JSh == null)
		{
			obj = null;
		}
		else
		{
			obj = qsjsELA8JSh.Title;
			if (obj != null)
			{
				goto IL_0015;
			}
		}
		obj = "doc";
		goto IL_0015;
		IL_0015:
		string value = dY4sgR2iPhT(NxLs1hZIwFw((string)obj), 40);
		string value2 = dY4sgR2iPhT(NxLs1hZIwFw(titleBlockMetrics_1?.FamilyName), 40);
		string value3 = dY4sgR2iPhT(NxLs1hZIwFw(titleBlockMetrics_1?.TypeName), 40);
		string value4 = ((titleBlockMetrics_1 != null && titleBlockMetrics_1.SymbolId != null) ? titleBlockMetrics_1.SymbolId.bqynAg4Pog4().ToString() : "0");
		return $"ht_fnd_tb_{value}_{value2}_{value3}_{value4}";
	}

	private string Cots16xuHJ9(TitleBlockMetrics titleBlockMetrics_1)
	{
		if (titleBlockMetrics_1 == null || titleBlockMetrics_1.SymbolId == ElementId.InvalidElementId)
		{
			return null;
		}
		string path = IABs1GjWbJS();
		string text = Vaks1QiuhS5(titleBlockMetrics_1);
		string text2 = Path.Combine(path, text + ".dwg");
		if (!File.Exists(text2))
		{
			return null;
		}
		return text2;
	}

	private string ExportRevitTitleBlockToDwg(TitleBlockMetrics tbItem)
	{
		if (QsjsELA8JSh != null && tbItem != null && !(tbItem.SymbolId == ElementId.InvalidElementId))
		{
			string text = IABs1GjWbJS();
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string text2 = Vaks1QiuhS5(tbItem);
			string text3 = Path.Combine(text, text2 + ".dwg");
			string path = Path.Combine(text, text2 + ".pcp");
			try
			{
				if (File.Exists(text3))
				{
					File.Delete(text3);
				}
			}
			catch
			{
			}
			try
			{
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
			catch
			{
			}
			try
			{
				using (TransactionGroup transactionGroup = new TransactionGroup(QsjsELA8JSh, "Temp Export Foundation TitleBlock"))
				{
					transactionGroup.Start();
					try
					{
						ViewSheet viewSheet = null;
						using (Transaction transaction = new Transaction(QsjsELA8JSh, "Create Temp Sheet"))
						{
							transaction.Start();
							if (QsjsELA8JSh.GetElement(tbItem.SymbolId) is FamilySymbol { IsActive: false } familySymbol)
							{
								familySymbol.Activate();
								QsjsELA8JSh.Regenerate();
							}
							viewSheet = ViewSheet.Create(QsjsELA8JSh, tbItem.SymbolId);
							QsjsELA8JSh.Regenerate();
							FamilyInstance familyInstance = new FilteredElementCollector(QsjsELA8JSh, viewSheet.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().OfType<FamilyInstance>()
								.FirstOrDefault();
							if (familyInstance != null)
							{
								b4ss5aVbNnf(familyInstance, tbItem);
							}
							transaction.Commit();
						}
						if (viewSheet != null)
						{
							DWGExportOptions options = new DWGExportOptions
							{
								FileVersion = ACADVersion.Default,
								MergedViews = true,
								ExportingAreas = false,
								TargetUnit = ExportUnit.Millimeter
							};
							QsjsELA8JSh.Export(text, text2, new List<ElementId> { viewSheet.Id }, options);
						}
					}
					finally
					{
						try
						{
							transactionGroup.RollBack();
						}
						catch
						{
						}
					}
				}
				try
				{
					if (File.Exists(path))
					{
						File.Delete(path);
					}
				}
				catch
				{
				}
				if (!File.Exists(text3))
				{
					return Directory.GetFiles(text, text2 + "*.dwg").FirstOrDefault();
				}
				return text3;
			}
			catch (Exception)
			{
				return null;
			}
		}
		return null;
	}

	private static string sLjs1r4Abxo(string string_20)
	{
		if (string.IsNullOrEmpty(string_20))
		{
			return "";
		}
		return string_20.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ")
			.Replace("\n", " ");
	}

	private static string SO2s1X1F3cr(string string_20)
	{
		if (string.IsNullOrEmpty(string_20))
		{
			return "";
		}
		return sLjs1r4Abxo(string_20.Replace("Ø", "%%c").Replace("ø", "%%c").Replace("±", "%%p"));
	}

	private static string jNKs10d8gPZ(double double_16)
	{
		if (double.IsNaN(double_16) || double.IsInfinity(double_16))
		{
			return "0.000";
		}
		return double_16.ToString("0.000", CultureInfo.InvariantCulture);
	}

	private List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> Njss12xXlMh(bool? nullable_0 = null)
	{
		return bues1fecT26(gHxs1VQrUr1(nullable_0));
	}

	private List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> bues1fecT26(List<(FoundationItemModel, FoundationGroupModel)> list_7)
	{
		List<(FoundationItemModel, FoundationGroupModel)> list = list_7 ?? gHxs1VQrUr1();
		List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> list2 = new List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)>();
		if (list.Count != 0)
		{
			FoundationItemModel selectedFoundation = SelectedFoundation;
			FoundationGroupModel selectedGroup = SelectedGroup;
			FoundationTreeItem selectedRow = SelectedRow;
			bool flag = ex1sEqLfO8E;
			ex1sEqLfO8E = true;
			try
			{
				foreach (var (foundationItemModel, foundationGroupModel2) in list)
				{
					if (foundationItemModel != null)
					{
						if (foundationGroupModel2 != null)
						{
							O9IsEySFUpH = foundationGroupModel2;
							bcAs7yg93VU(foundationGroupModel2.CoreRebarSettings);
							OnPropertyChanged("SelectedGroup");
							OnPropertyChanged("CoreRebarSettings");
							dSss1sqPaVL(foundationGroupModel2);
						}
						SelectedFoundation = foundationItemModel;
						if (foundationGroupModel2 != null)
						{
							dSss1sqPaVL(foundationGroupModel2);
						}
						G1Os7d8nVvP();
						FoundationShopDrawingLayout foundationShopDrawingLayout = JZmsuQ2cedg();
						if (foundationShopDrawingLayout.Primitives.Count > 0)
						{
							List<FoundationBarScheduleItem> item = ShopScheduleRows.ToList();
							list2.Add((foundationItemModel, foundationShopDrawingLayout, item));
						}
					}
				}
				return list2;
			}
			finally
			{
				if (selectedGroup != null)
				{
					O9IsEySFUpH = selectedGroup;
					bcAs7yg93VU(selectedGroup.CoreRebarSettings);
					OnPropertyChanged("SelectedGroup");
					OnPropertyChanged("CoreRebarSettings");
					dSss1sqPaVL(selectedGroup);
				}
				if (selectedFoundation != null)
				{
					SelectedFoundation = selectedFoundation;
				}
				if (selectedGroup != null)
				{
					dSss1sqPaVL(selectedGroup);
				}
				if (selectedRow != null)
				{
					SelectedRow = selectedRow;
				}
				ex1sEqLfO8E = flag;
				Y7SsuhtKKXb();
			}
		}
		return list2;
	}

	internal (bool, string, string?, int, List<string>, string) UT3s1IJZ7w5(UIApplication uiapplication_0, bool bool_41, string? saveAsDwgPath = null)
	{
		if (uiapplication_0?.ActiveUIDocument?.Document != null)
		{
			QsjsELA8JSh = uiapplication_0.ActiveUIDocument.Document;
		}
		List<(FoundationItemModel, FoundationGroupModel)> list_ = gHxs1VQrUr1(bool_41);
		List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> list = bues1fecT26(list_);
		if (list.Count != 0)
		{
			string text = null;
			if (IsUseRevitTitleBlock && SelectedRevitTitleBlock != null)
			{
				string text2 = Cots16xuHJ9(SelectedRevitTitleBlock);
				try
				{
					text = ExportRevitTitleBlockToDwg(SelectedRevitTitleBlock);
				}
				catch
				{
				}
				if (string.IsNullOrEmpty(text) || !File.Exists(text))
				{
					text = text2;
				}
			}
			return qDis1WEjg5q(list, text, saveAsDwgPath, bool_41: true);
		}
		string item = ((bool_41 && qbhsOl3BCtV().Count == 0) ? "Khong co mong nao duoc tich chon de xuat ban ve AutoCAD." : "Khong co du lieu mong de xuat ban ve AutoCAD.");
		return (false, string.Empty, null, 0, new List<string>(), item);
	}

	private void X7Ys1yTBKUk()
	{
		List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> Qs83fwAX79h = Njss12xXlMh();
		if (Qs83fwAX79h.Count != 0)
		{
			if (IsUseRevitTitleBlock && SelectedRevitTitleBlock != null)
			{
				string KWk3fQjPdkg = Cots16xuHJ9(SelectedRevitTitleBlock);
				if (auXsECPNfJZ != null && Oa6sEiJ3vmY != null)
				{
					TitleBlockMetrics Udw3f6xJVe2 = SelectedRevitTitleBlock;
					auXsECPNfJZ.pYdH7eG91JX((UIApplication app) =>
					{
						string text = null;
						try
						{
							text = ExportRevitTitleBlockToDwg(Udw3f6xJVe2);
						}
						catch
						{
						}
						if (string.IsNullOrEmpty(text) || !File.Exists(text))
						{
							text = KWk3fQjPdkg;
						}
						O43s1SeQP7r(Qs83fwAX79h, text);
					});
					Oa6sEiJ3vmY.Raise();
					try
					{
						nint mainWindowHandle = Process.GetCurrentProcess().MainWindowHandle;
						if (mainWindowHandle != IntPtr.Zero)
						{
							gHXs1BCn4Zb(mainWindowHandle);
						}
						return;
					}
					catch
					{
						return;
					}
				}
			}
			string string_ = ((IsUseRevitTitleBlock && SelectedRevitTitleBlock != null) ? Cots16xuHJ9(SelectedRevitTitleBlock) : null);
			O43s1SeQP7r(Qs83fwAX79h, string_);
		}
		else
		{
			System.Windows.MessageBox.Show((IsExportAllFoundations && qbhsOl3BCtV().Count == 0) ? "Vui lòng tích chọn ít nhất một móng để xuất bản vẽ AutoCAD." : "Vui lòng chọn cấu kiện móng để xuất bản vẽ AutoCAD.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void O43s1SeQP7r(List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> list_7, string string_20)
	{
		qDis1WEjg5q(list_7, string_20, null, bool_41: false);
	}

	private (bool, string, string?, int, List<string>, string) qDis1WEjg5q(List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> exportItems, string? string_20, string? string_21, bool bool_41)
	{
		string text = string.Empty;
		int int_ = 0;
		List<string> list = new List<string>();
		try
		{
			string text2 = IABs1GjWbJS();
			string string_22 = ResolveIsoHtTemplatePath();
			text = Path.Combine(text2, "ht_foundation_detail_export.lsp");
			string contents = LWVs186Vhhq(exportItems, string_22, string_20, out int_);
			File.WriteAllText(text, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			if (sAWsK4yVuut != null && sAWsK4yVuut.Count > 0)
			{
				list.AddRange(sAWsK4yVuut.Distinct());
			}
			dynamic val = null;
			try
			{
				val = GetActiveComObject("AutoCAD.Application");
			}
			catch
			{
				try
				{
					Type typeFromProgID = Type.GetTypeFromProgID("AutoCAD.Application");
					if (typeFromProgID != null)
					{
						val = Activator.CreateInstance(typeFromProgID);
					}
				}
				catch
				{
				}
			}
			if (!((val == null) ? true : false))
			{
				val.Visible = true;
				dynamic val2 = null;
				try
				{
					val2 = val.ActiveDocument;
				}
				catch
				{
				}
				if (val2 == null)
				{
					val2 = val.Documents.Add();
				}
				string value = text2.Replace("\\", "/");
				string value2 = text.Replace("\\", "/");
				string text3 = $"(setvar \"SECURELOAD\" 0) (if (not (vl-string-search (strcase \"{value}\") (strcase (getvar \"TRUSTEDPATHS\")))) (setvar \"TRUSTEDPATHS\" (strcat (getvar \"TRUSTEDPATHS\") \";\" \"{value}\"))) (load \"{value2}\")\n";
				val2.SendCommand(text3);
				string item = null;
				if (val2 != null && !string.IsNullOrWhiteSpace(string_21))
				{
					string directoryName = Path.GetDirectoryName(string_21);
					if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					int num = 15000;
					int i = 0;
					Thread.Sleep(250);
					for (; i < num; Thread.Sleep(250), i += 250)
					{
						try
						{
							dynamic acadState = val.GetAcadState();
							if (!((acadState != null && (bool)acadState.IsQuiescent) ? true : false))
							{
								continue;
							}
						}
						catch
						{
							continue;
						}
						break;
					}
					Unsafe.SkipInit(out COMException obj6);
					COMException ex = default;
					Unsafe.SkipInit(out int result);
					for (int j = 0; j < 5; j++)
					{
						try
						{
							val2.SaveAs(string_21);
							item = string_21;
						}
						catch (System.Exception obj5) when (((Func<bool>)delegate
						{
							// Could not convert BlockContainer to single expression
							obj6 = obj5 as COMException;
							if (obj6 != null)
							{
								ex = obj6;
								result = ((j < 4 && ex.ErrorCode == -2147418111) ? 1 : 0);
							}
							else
							{
								result = 0;
							}
							return (byte)result != 0;
						}).Invoke())
						{
							Thread.Sleep(400);
							continue;
						}
						break;
					}
				}
				if (!bool_41)
				{
					string value3 = string.Join(", ", exportItems.Select(((FoundationItemModel Foundation, FoundationShopDrawingLayout ShopData, List<FoundationBarScheduleItem> ScheduleRows) x) =>
					{
						var (foundationItemModel, _, _) = x;
						object obj7;
						if (foundationItemModel != null)
						{
							obj7 = foundationItemModel.Mark;
							if (obj7 != null)
							{
								goto IL_001c;
							}
						}
						else
						{
							obj7 = null;
						}
						obj7 = "Móng";
						goto IL_001c;
						IL_001c:
						return (string)obj7;
					}));
					string value4 = ((list.Count <= 0) ? "" : $"\n\nLưu ý: Nội dung móng {string.Join(", ", list)} vượt vùng in của khung tên ở TL 1:{Math.Max(10, SelectedDrawingScale)} (bản vẽ vẫn giữ đúng tỉ lệ). Hãy tăng tỉ lệ hoặc chọn khung tên lớn hơn.");
					System.Windows.MessageBox.Show($"Đã xuất thành công {exportItems.Count} bản vẽ móng ({value3} - {int_} đối tượng) trực tiếp vào bản vẽ AutoCAD đang mở!{value4}", "Xuất Bản Vẽ AutoCAD Hoàn Tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return (true, text, item, int_, list, string.Empty);
			}
			if (!bool_41)
			{
				System.Windows.MessageBox.Show("Không tìm thấy AutoCAD trên máy. Vui lòng mở AutoCAD trước khi xuất bản vẽ.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			return (false, text, null, int_, list, "Khong tim thay AutoCAD COM tren may (da ghi file .lsp).");
		}
		catch (Exception ex2)
		{
			if (!bool_41)
			{
				System.Windows.MessageBox.Show("Lỗi xuất bản vẽ sang AutoCAD: " + ex2.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			return (false, text, null, int_, list, ex2.Message);
		}
	}

	private string LWVs186Vhhq(List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> list_7, string string_20, string string_21, out int int_4)
	{
		int_4 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		string value = sLjs1r4Abxo((string_20 ?? "").Replace("\\", "/"));
		string value2 = sLjs1r4Abxo((string_21 ?? "").Replace("\\", "/"));
		string value3 = sLjs1r4Abxo(npBs1w0RD6H(SelectedRevitTitleBlock));
		stringBuilder.AppendLine(";; ==========================================================================");
		stringBuilder.AppendLine(";; HT STRUCTURAL - FOUNDATION DETAILING AUTOLISP EXPORT (ISO_HT.DWG STANDARD)");
		stringBuilder.AppendLine(";; ==========================================================================");
		stringBuilder.AppendLine("(vl-load-com)");
		stringBuilder.AppendLine("(setq *ht_ms* nil)");
		stringBuilder.AppendLine("(setq *ht_revit_tb_raw_w* nil)");
		stringBuilder.AppendLine("(setq *ht_revit_tb_raw_h* nil)");
		stringBuilder.AppendLine("(setq *ht_revit_tb_min* nil)");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2421, 3, stringBuilder2);
		handler.AppendLiteral("\r\n(defun _ht_ensure_template (doc / acad ver dbx col_objs sa nm blk)\r\n  (if (and (/= \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\" \"\") (findfile \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\") (null (tblsearch \"BLOCK\" \"HT_Tieude\")))\r\n    (progn\r\n      (setq acad (vlax-get-acad-object))\r\n      (setq ver (substr (getvar \"ACADVER\") 1 2))\r\n      (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad (strcat \"ObjectDBX.AxDbDocument.\" ver))))\r\n      (if (or (vl-catch-all-error-p dbx) (null dbx))\r\n        (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad \"ObjectDBX.AxDbDocument\")))\r\n      )\r\n      (if (and dbx (not (vl-catch-all-error-p dbx)))\r\n        (progn\r\n          (vl-catch-all-apply 'vla-Open (list dbx \"");
		handler.AppendFormatted(value);
		handler.AppendLiteral("\"))\r\n          (foreach tbl_getter (list 'vla-get-Linetypes 'vla-get-Layers 'vla-get-TextStyles 'vla-get-DimStyles)\r\n            (setq col_objs nil)\r\n            (vlax-for item (vl-catch-all-apply tbl_getter (list dbx))\r\n              (setq nm (strcase (vla-get-Name item)))\r\n              (if (and (/= nm \"0\") (/= nm \"DEFPOINTS\") (/= nm \"BYLAYER\") (/= nm \"BYBLOCK\") (/= nm \"CONTINUOUS\") (/= nm \"STANDARD\"))\r\n                (setq col_objs (cons item col_objs))\r\n              )\r\n            )\r\n            (if col_objs\r\n              (progn\r\n                (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\r\n                (vlax-safearray-fill sa (reverse col_objs))\r\n                (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vl-catch-all-apply tbl_getter (list doc))))\r\n              )\r\n            )\r\n          )\r\n          (setq col_objs nil)\r\n          (vlax-for blk (vla-get-Blocks dbx)\r\n            (setq nm (vla-get-Name blk))\r\n            (if (and (/= (substr nm 1 1) \"*\")\r\n                     (not (wcmatch (strcase nm) \"HT_ALL*\"))\r\n                     (= (vla-get-IsLayout blk) :vlax-false)\r\n                     (= (vla-get-IsXRef blk) :vlax-false))\r\n              (setq col_objs (cons blk col_objs))\r\n            )\r\n          )\r\n          (if col_objs\r\n            (progn\r\n              (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\r\n              (vlax-safearray-fill sa (reverse col_objs))\r\n              (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vla-get-Blocks doc)))\r\n            )\r\n          )\r\n          (vl-catch-all-apply 'vlax-release-object (list dbx))\r\n        )\r\n      )\r\n    )\r\n  )\r\n  (if (tblsearch \"STYLE\" \"HT_text\")\r\n    (setvar \"TEXTSTYLE\" \"HT_text\")\r\n  )\r\n)");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(6051, 7, stringBuilder2);
		handler.AppendLiteral("\r\n(defun _ht_block_extents (blkdef / minPt maxPt p1 p2 minX minY maxX maxY)\r\n  (setq minX 1e99 minY 1e99 maxX -1e99 maxY -1e99)\r\n  (vlax-for ent blkdef\r\n    (if (not (vl-catch-all-error-p (vl-catch-all-apply 'vla-GetBoundingBox (list ent 'minPt 'maxPt))))\r\n      (progn\r\n        (setq p1 (vlax-safearray->list minPt))\r\n        (setq p2 (vlax-safearray->list maxPt))\r\n        (if (< (car p1) minX) (setq minX (car p1)))\r\n        (if (< (cadr p1) minY) (setq minY (cadr p1)))\r\n        (if (> (car p2) maxX) (setq maxX (car p2)))\r\n        (if (> (cadr p2) maxY) (setq maxY (cadr p2)))\r\n      )\r\n    )\r\n  )\r\n  (if (and (> maxX minX) (> maxY minY)) (list minX minY maxX maxY) nil)\r\n)\r\n\r\n(defun _ht_ensure_revit_titleblock (doc / acad ver dbx col_objs sa nm blk tb_def minPt maxPt p1 p2 minX minY maxX maxY ext)\r\n  (setq *ht_revit_tb_raw_w* nil)\r\n  (setq *ht_revit_tb_raw_h* nil)\r\n  (setq *ht_revit_tb_min* nil)\r\n  ;; Block khung ten da co trong ban ve -> DUNG LAI block do (khong import / khong ghi de)\r\n  (if (tblsearch \"BLOCK\" \"");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("\")\r\n    (progn\r\n      (setq ext (_ht_block_extents (vla-Item (vla-get-Blocks doc) \"");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("\")))\r\n      (if ext\r\n        (progn\r\n          (setq *ht_revit_tb_min* (list (car ext) (cadr ext)))\r\n          (setq *ht_revit_tb_raw_w* (- (caddr ext) (car ext)))\r\n          (setq *ht_revit_tb_raw_h* (- (cadddr ext) (cadr ext)))\r\n        )\r\n      )\r\n    )\r\n  )\r\n  (if (and (null *ht_revit_tb_raw_w*) (/= \"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\" \"\") (findfile \"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\"))\r\n    (progn\r\n      (setq acad (vlax-get-acad-object))\r\n      (setq ver (substr (getvar \"ACADVER\") 1 2))\r\n      (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad (strcat \"ObjectDBX.AxDbDocument.\" ver))))\r\n      (if (or (vl-catch-all-error-p dbx) (null dbx))\r\n        (setq dbx (vl-catch-all-apply 'vla-GetInterfaceObject (list acad \"ObjectDBX.AxDbDocument\")))\r\n      )\r\n      (if (and dbx (not (vl-catch-all-error-p dbx)))\r\n        (progn\r\n          (vl-catch-all-apply 'vla-Open (list dbx \"");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("\"))\r\n          (foreach tbl_getter (list 'vla-get-Linetypes 'vla-get-Layers 'vla-get-TextStyles 'vla-get-DimStyles)\r\n            (setq col_objs nil)\r\n            (vlax-for item (vl-catch-all-apply tbl_getter (list dbx))\r\n              (setq nm (strcase (vla-get-Name item)))\r\n              (if (and (/= nm \"0\") (/= nm \"BYLAYER\") (/= nm \"BYBLOCK\") (/= nm \"CONTINUOUS\") (/= nm \"STANDARD\"))\r\n                (setq col_objs (cons item col_objs))\r\n              )\r\n            )\r\n            (if col_objs\r\n              (progn\r\n                (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\r\n                (vlax-safearray-fill sa (reverse col_objs))\r\n                (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vl-catch-all-apply tbl_getter (list doc))))\r\n              )\r\n            )\r\n          )\r\n          (setq col_objs nil)\r\n          (vlax-for blk (vla-get-Blocks dbx)\r\n            (setq nm (vla-get-Name blk))\r\n            (if (and (/= (substr nm 1 1) \"*\")\r\n                     (= (vla-get-IsLayout blk) :vlax-false)\r\n                     (= (vla-get-IsXRef blk) :vlax-false))\r\n              (setq col_objs (cons blk col_objs))\r\n            )\r\n          )\r\n          (if col_objs\r\n            (progn\r\n              (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\r\n              (vlax-safearray-fill sa (reverse col_objs))\r\n              (vl-catch-all-apply 'vla-CopyObjects (list dbx sa (vla-get-Blocks doc)))\r\n            )\r\n          )\r\n          (setq col_objs nil)\r\n          (vlax-for blk (vla-get-Blocks dbx)\r\n            (if (and (= (vla-get-IsLayout blk) :vlax-true)\r\n                     (/= (strcase (vla-get-Name blk)) \"*MODEL_SPACE\")\r\n                     (null col_objs))\r\n              (vlax-for ent blk\r\n                (if (/= (strcase (vla-get-ObjectName ent)) \"ACDBVIEWPORT\")\r\n                  (setq col_objs (cons ent col_objs))\r\n                )\r\n              )\r\n            )\r\n          )\r\n          (if (null col_objs)\r\n            (vlax-for ent (vla-get-ModelSpace dbx)\r\n              (if (/= (strcase (vla-get-ObjectName ent)) \"ACDBVIEWPORT\")\r\n                (setq col_objs (cons ent col_objs))\r\n              )\r\n            )\r\n          )\r\n          (if col_objs\r\n            (progn\r\n              (if (vl-catch-all-error-p (setq tb_def (vl-catch-all-apply 'vla-Item (list (vla-get-Blocks doc) \"");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("\"))))\r\n                (setq tb_def (vla-Add (vla-get-Blocks doc) (vlax-3d-point 0.0 0.0 0.0) \"");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("\"))\r\n                (vlax-for old_e tb_def (vl-catch-all-apply 'vla-Delete (list old_e)))\r\n              )\r\n              (setq sa (vlax-make-safearray vlax-vbObject (cons 0 (1- (length col_objs)))))\r\n              (vlax-safearray-fill sa (reverse col_objs))\r\n              (vl-catch-all-apply 'vla-CopyObjects (list dbx sa tb_def))\r\n              (setq minX 1e99 minY 1e99 maxX -1e99 maxY -1e99)\r\n              (vlax-for ent tb_def\r\n                (if (not (vl-catch-all-error-p (vl-catch-all-apply 'vla-GetBoundingBox (list ent 'minPt 'maxPt))))\r\n                  (progn\r\n                    (setq p1 (vlax-safearray->list minPt))\r\n                    (setq p2 (vlax-safearray->list maxPt))\r\n                    (if (< (car p1) minX) (setq minX (car p1)))\r\n                    (if (< (cadr p1) minY) (setq minY (cadr p1)))\r\n                    (if (> (car p2) maxX) (setq maxX (car p2)))\r\n                    (if (> (cadr p2) maxY) (setq maxY (cadr p2)))\r\n                  )\r\n                )\r\n              )\r\n              (if (and (> maxX minX) (> maxY minY))\r\n                (progn\r\n                  (vlax-for ent tb_def\r\n                    (vl-catch-all-apply 'vla-Move (list ent (vlax-3d-point minX minY 0.0) (vlax-3d-point 0.0 0.0 0.0)))\r\n                  )\r\n                  (setq *ht_revit_tb_min* (list 0.0 0.0))\r\n                  (setq *ht_revit_tb_raw_w* (- maxX minX))\r\n                  (setq *ht_revit_tb_raw_h* (- maxY minY))\r\n                )\r\n              )\r\n            )\r\n          )\r\n          (vl-catch-all-apply 'vlax-release-object (list dbx))\r\n        )\r\n      )\r\n    )\r\n  )\r\n)");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder.AppendLine("\r\n(defun _ht_ensure_lyr (doc nm col lt / lyr)\r\n  (if (vl-catch-all-error-p (setq lyr (vl-catch-all-apply 'vla-Item (list (vla-get-Layers doc) nm))))\r\n    (progn\r\n      (setq lyr (vla-Add (vla-get-Layers doc) nm))\r\n      (vl-catch-all-apply 'vla-put-Color (list lyr col))\r\n    )\r\n    (vl-catch-all-apply 'vla-put-Color (list lyr col))\r\n  )\r\n  (if (and lt (/= lt \"\"))\r\n    (progn\r\n      (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes doc) lt \"acadiso.lin\"))\r\n      (vl-catch-all-apply 'vla-Load (list (vla-get-Linetypes doc) lt \"acad.lin\"))\r\n      (vl-catch-all-apply 'vla-put-Linetype (list lyr lt))\r\n    )\r\n  )\r\n  lyr\r\n)\r\n\r\n(defun _ht_add_line (x1 y1 x2 y2 lyr / o)\r\n  (setq o (vla-AddLine *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0)))\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (if (or (= (strcase lyr) \"HT_NET KHUAT\") (= (strcase lyr) \"HT_THEP CHU_DUT\") (= (strcase lyr) \"HT_COC\") (= (strcase lyr) \"HT_GRID\"))\r\n    (vl-catch-all-apply 'vla-put-LinetypeScale (list o 8.0))\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_add_circle (cx cy r lyr / o)\r\n  (setq o (vla-AddCircle *ht_ms* (vlax-3d-point cx cy 0.0) r))\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (if (= (strcase lyr) \"HT_COC\")\r\n    (vl-catch-all-apply 'vla-put-LinetypeScale (list o 8.0))\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_add_poly (coords closed_flag lyr bulges / sa o)\r\n  (setq sa (vlax-make-safearray vlax-vbDouble (cons 0 (1- (length coords)))))\r\n  (vlax-safearray-fill sa coords)\r\n  (setq o (vla-AddLightWeightPolyline *ht_ms* sa))\r\n  (vla-put-Closed o closed_flag)\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (if (or (= (strcase lyr) \"HT_NET KHUAT\") (= (strcase lyr) \"HT_THEP CHU_DUT\") (= (strcase lyr) \"HT_COC\"))\r\n    (vl-catch-all-apply 'vla-put-LinetypeScale (list o 8.0))\r\n  )\r\n  (foreach bp bulges\r\n    (vl-catch-all-apply 'vla-SetBulge (list o (car bp) (cdr bp)))\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_add_hatch (coords pat sc ang lyr / poly h loopSa)\r\n  (setq poly (_ht_add_poly coords :vlax-true lyr '()))\r\n  (if poly\r\n    (progn\r\n      (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* 0 pat :vlax-false)))\r\n      (if (or (vl-catch-all-error-p h) (null h))\r\n        (setq h (vl-catch-all-apply 'vla-AddHatch (list *ht_ms* 0 \"ANSI31\" :vlax-false)))\r\n      )\r\n      (if (and h (not (vl-catch-all-error-p h)))\r\n        (progn\r\n          (vl-catch-all-apply 'vla-put-Layer (list h lyr))\r\n          (vl-catch-all-apply 'vla-put-PatternScale (list h (if (> sc 0.0) sc 1.0)))\r\n          (vl-catch-all-apply 'vla-put-PatternAngle (list h ang))\r\n          (vl-catch-all-apply 'vla-put-EntityTransparency (list h \"50\"))\r\n          (setq loopSa (vlax-make-safearray vlax-vbObject '(0 . 0)))\r\n          (vlax-safearray-put-element loopSa 0 poly)\r\n          (vl-catch-all-apply 'vla-AppendOuterLoop (list h loopSa))\r\n          (vl-catch-all-apply 'vla-Evaluate (list h))\r\n        )\r\n      )\r\n      (vl-catch-all-apply 'vla-Delete (list poly))\r\n    )\r\n  )\r\n  h\r\n)\r\n\r\n(defun _ht_add_leader (pts_list lyr dst tsf / dxf_lst en o)\r\n  (setq dxf_lst\r\n    (list\r\n      '(0 . \"LEADER\")\r\n      '(100 . \"AcDbEntity\")\r\n      (cons 8 lyr)\r\n      '(100 . \"AcDbLeader\")\r\n      (cons 3 (if (and dst (/= dst \"\") (tblsearch \"DIMSTYLE\" dst)) dst \"Standard\"))\r\n      '(71 . 1)\r\n      '(72 . 0)\r\n      '(73 . 3)\r\n      '(74 . 0)\r\n      '(75 . 0)\r\n      (cons 76 (length pts_list))\r\n    )\r\n  )\r\n  (setq dxf_lst (append dxf_lst (mapcar '(lambda (pt) (cons 10 pt)) pts_list)))\r\n  (setq en (entmakex dxf_lst))\r\n  (if en\r\n    (progn\r\n      (setq o (vlax-ename->vla-object en))\r\n      (if (and tsf (> tsf 0.0))\r\n        (vl-catch-all-apply 'vla-put-ScaleFactor (list o tsf))\r\n      )\r\n      o\r\n    )\r\n    nil\r\n  )\r\n)\r\n\r\n(defun _ht_add_dim (x1 y1 x2 y2 px py rot lyr dst dtxt lscale tsf / o sf)\r\n  (setq o (vla-AddDimRotated *ht_ms* (vlax-3d-point x1 y1 0.0) (vlax-3d-point x2 y2 0.0) (vlax-3d-point px py 0.0) rot))\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (if (tblsearch \"DIMSTYLE\" dst)\r\n    (vl-catch-all-apply 'vla-put-StyleName (list o dst))\r\n  )\r\n  (setq sf (if (and tsf (> tsf 0.0)) tsf 25.0))\r\n  (vl-catch-all-apply 'vla-put-ScaleFactor (list o sf))\r\n  (vl-catch-all-apply 'vla-put-TextHeight (list o 2.0))\r\n  (vl-catch-all-apply 'vla-put-PrimaryUnitsPrecision (list o acDimPrecisionZero))\r\n  (if (and lscale (> lscale 0.0))\r\n    (vl-catch-all-apply 'vla-put-LinearScaleFactor (list o lscale))\r\n  )\r\n  (if (and dtxt (/= dtxt \"\"))\r\n    (vl-catch-all-apply 'vla-put-TextOverride (list o dtxt))\r\n    (vl-catch-all-apply 'vla-put-TextOverride (list o \"\"))\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_add_text (txt x y h rot lyr align / o pt)\r\n  (setq pt (vlax-3d-point x y 0.0))\r\n  (setq o (vla-AddText *ht_ms* txt pt h))\r\n  (if (tblsearch \"STYLE\" \"HT_text\")\r\n    (vl-catch-all-apply 'vla-put-StyleName (list o \"HT_text\"))\r\n  )\r\n  (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n  (if (> (abs rot) 1e-4)\r\n    (vl-catch-all-apply 'vla-put-Rotation (list o rot))\r\n  )\r\n  (cond\r\n    ((= align \"CENTER\")\r\n      (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleCenter))\r\n      (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\r\n    )\r\n    ((= align \"RIGHT\")\r\n      (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleRight))\r\n      (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\r\n    )\r\n    ((= align \"LEFT\")\r\n      (vl-catch-all-apply 'vla-put-Alignment (list o acAlignmentMiddleLeft))\r\n      (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list o pt))\r\n    )\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_center_att (att ax ay ah)\r\n  (vl-catch-all-apply 'vla-put-Alignment (list att acAlignmentMiddleCenter))\r\n  (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list att (vlax-3d-point ax ay 0.0)))\r\n  (vl-catch-all-apply 'vla-put-Height (list att ah))\r\n)\r\n\r\n(defun _ht_insert_block (bname x y sc rot lyr attrs / o ub is_sched tag pair xs mir)\r\n  (setq xs sc mir nil)\r\n  (if (and (= (strcase bname) \"HT_MC_N_L\") (not (tblsearch \"BLOCK\" bname)) (tblsearch \"BLOCK\" \"HT_MC_N_R\"))\r\n    (setq bname \"HT_MC_N_R\" xs (- sc) mir T)\r\n  )\r\n  (if (tblsearch \"BLOCK\" bname)\r\n    (progn\r\n      (setq o (vla-InsertBlock *ht_ms* (vlax-3d-point x y 0.0) bname xs sc sc rot))\r\n      (vl-catch-all-apply 'vla-put-Layer (list o lyr))\r\n      (setq ub (strcase bname))\r\n      (setq is_sched (wcmatch ub \"HT_0*,HT_1*,HT_2*,HT_KXD\"))\r\n      (if (= ub \"HT_22_DISABLED\")\r\n        (progn\r\n          (vl-catch-all-apply '(lambda () (vlax-for ent (vla-Item (vla-get-Blocks (vla-get-ActiveDocument (vlax-get-acad-object))) \"HT_22\") (if (= (strcase (vla-get-Layer ent)) \"HT_THEP CHU\") (vla-Delete ent)))) '())\r\n          (_ht_add_poly (list (+ x (* 3610.292 sc)) (- y (* 660.0 sc)) (+ x (* 6200.292 sc)) (- y (* 660.0 sc)) (+ x (* 6255.292 sc)) (- y (* 605.0 sc)) (+ x (* 6255.292 sc)) (- y (* 295.0 sc)) (+ x (* 6200.292 sc)) (- y (* 240.0 sc)) (+ x (* 3610.292 sc)) (- y (* 240.0 sc)) (+ x (* 3555.292 sc)) (- y (* 295.0 sc)) (+ x (* 3555.292 sc)) (- y (* 605.0 sc))) :vlax-true \"HT_thep chu\" '((1 . 0.41421356) (3 . 0.41421356) (5 . 0.41421356) (7 . 0.41421356)))\r\n          (_ht_add_line (+ x (* 6200.292 sc)) (- y (* 240.0 sc)) (+ x (* 6020.292 sc)) (- y (* 420.0 sc)) \"HT_thep chu\")\r\n          (_ht_add_line (+ x (* 6255.292 sc)) (- y (* 295.0 sc)) (+ x (* 6075.292 sc)) (- y (* 475.0 sc)) \"HT_thep chu\")\r\n          (if (setq pair (assoc \"L1\" attrs)) (progn (_ht_add_text (cdr pair) (+ x (* 4905.292 sc)) (- y (* 125.0 sc)) (* 165.0 sc) 0.0 \"HT_text\" \"CENTER\") (_ht_add_text (cdr pair) (+ x (* 4905.292 sc)) (- y (* 775.0 sc)) (* 165.0 sc) 0.0 \"HT_text\" \"CENTER\")))\r\n          (if (setq pair (assoc \"L2\" attrs)) (progn (_ht_add_text (cdr pair) (+ x (* 3230.0 sc)) (- y (* 450.0 sc)) (* 165.0 sc) 1.570796 \"HT_text\" \"CENTER\") (_ht_add_text (cdr pair) (+ x (* 6580.0 sc)) (- y (* 450.0 sc)) (* 165.0 sc) 1.570796 \"HT_text\" \"CENTER\")))\r\n          (if (setq pair (or (assoc \"GOC\" attrs) (assoc \"L5\" attrs) (assoc \"L3\" attrs))) (progn (_ht_add_text (cdr pair) (+ x (* 5935.0 sc)) (- y (* 315.0 sc)) (* 150.0 sc) 0.785398 \"HT_text\" \"CENTER\") (_ht_add_text (cdr pair) (+ x (* 6145.0 sc)) (- y (* 525.0 sc)) (* 150.0 sc) 0.785398 \"HT_text\" \"CENTER\")))\r\n        )\r\n      )\r\n      (if (and attrs (= (vla-get-HasAttributes o) :vlax-true))\r\n        (foreach att (vlax-invoke o 'GetAttributes)\r\n          (setq tag (strcase (vla-get-TagString att)))\r\n          (if (setq pair (assoc (vla-get-TagString att) attrs))\r\n            (vl-catch-all-apply 'vla-put-TextString (list att (cdr pair)))\r\n          )\r\n          (cond\r\n            ((= ub \"HT_T8\")\r\n              (if (= tag \"SH3\") (_ht_center_att att (+ x (* 2.5 sc)) y (* 2.5 sc)))\r\n              (if (= tag \"DKKC2\")\r\n                (progn\r\n                  (vl-catch-all-apply 'vla-put-Alignment (list att acAlignmentRight))\r\n                  (vl-catch-all-apply 'vla-put-TextAlignmentPoint (list att (vlax-3d-point (- x (* 0.85 sc)) (- y (* 1.20 sc)) 0.0)))\r\n                  (vl-catch-all-apply 'vla-put-Height (list att (* 2.4 sc)))\r\n                )\r\n              )\r\n            )\r\n            ((= ub \"HT_T4\")\r\n              (if (> (abs rot) 0.1)\r\n                (progn\r\n                  (if (= tag \"SH2\")\r\n                    (progn\r\n                      (vl-catch-all-apply 'vla-put-Rotation (list att 0.0))\r\n                      (_ht_center_att att x (- y (* 2.5 sc)) (* 2.5 sc))\r\n                    )\r\n                  )\r\n                  (if (= tag \"DKKC1\")\r\n                    (progn\r\n                      (vl-catch-all-apply 'vla-put-Rotation (list att rot))\r\n                      (vl-catch-all-apply 'vla-put-Alignment (list att acAlignmentLeft))\r\n                      (vl-catch-all-apply 'vla-put-InsertionPoint (list att (vlax-3d-point (+ x (* 1.15 sc)) (+ y (* 0.6 sc)) 0.0)))\r\n                      (vl-catch-all-apply 'vla-put-Height (list att (* 2.4 sc)))\r\n                    )\r\n                  )\r\n                )\r\n                (progn\r\n                  (if (= tag \"SH2\") (_ht_center_att att (- x (* 2.5 sc)) y (* 2.5 sc)))\r\n                  (if (= tag \"DKKC1\")\r\n                    (progn\r\n                      (vl-catch-all-apply 'vla-put-Alignment (list att acAlignmentLeft))\r\n                      (vl-catch-all-apply 'vla-put-InsertionPoint (list att (vlax-3d-point (+ x (* 0.5 sc)) (- y (* 1.20 sc)) 0.0)))\r\n                      (vl-catch-all-apply 'vla-put-Height (list att (* 2.4 sc)))\r\n                    )\r\n                  )\r\n                )\r\n              )\r\n            )\r\n            ((= ub \"HT_T1\")\r\n              (if (= tag \"SH4\") (_ht_center_att att (- x (* 7.5 sc)) y (* 2.5 sc)))\r\n              (if (= tag \"SH3\") (_ht_center_att att (- x (* 2.5 sc)) y (* 2.5 sc)))\r\n              (if (= tag \"DK2\") (_ht_center_att att (+ x (* 5.0 sc)) (+ y (* 1.95 sc)) (* 2.4 sc)))\r\n            )\r\n            ((= ub \"HT_T2\")\r\n              (if (= tag \"SH3\") (_ht_center_att att (- x (* 2.5 sc)) y (* 2.5 sc)))\r\n              (if (= tag \"DK2\")\r\n                (if (> (strlen (vla-get-TextString att)) 9)\r\n                  (progn\r\n                    (_ht_add_line x y (+ x (* 24.0 sc)) y \"HT_net manh\")\r\n                    (_ht_center_att att (+ x (* 12.0 sc)) (+ y (* 1.95 sc)) (* 2.4 sc))\r\n                  )\r\n                  (_ht_center_att att (+ x (* 5.0 sc)) (+ y (* 1.95 sc)) (* 2.4 sc))\r\n                )\r\n              )\r\n            )\r\n            ((= ub \"HT_T5\")\r\n              (if (= tag \"SH3\") (_ht_center_att att (+ x (* 2.5 sc)) y (* 2.5 sc)))\r\n              (if (= tag \"SH4\") (_ht_center_att att (+ x (* 7.5 sc)) y (* 2.5 sc)))\r\n              (if (= tag \"DK2\") (_ht_center_att att (- x (* 5.0 sc)) (+ y (* 1.95 sc)) (* 2.4 sc)))\r\n            )\r\n            ((= ub \"HT_T6\")\r\n              (if (= tag \"SH3\") (_ht_center_att att (+ x (* 2.5 sc)) y (* 2.5 sc)))\r\n              (if (= tag \"DK2\")\r\n                (if (> (strlen (vla-get-TextString att)) 9)\r\n                  (progn\r\n                    (_ht_add_line x y (- x (* 24.0 sc)) y \"HT_net manh\")\r\n                    (_ht_center_att att (- x (* 12.0 sc)) (+ y (* 1.95 sc)) (* 2.4 sc))\r\n                  )\r\n                  (_ht_center_att att (- x (* 5.0 sc)) (+ y (* 1.95 sc)) (* 2.4 sc))\r\n                )\r\n              )\r\n            )\r\n            ((= ub \"HT_T3\")\r\n              (if (= tag \"SH2\") (_ht_center_att att (- x (* 2.5 sc)) y (* 2.5 sc)))\r\n              (if (= tag \"KC1\") (_ht_center_att att (+ x (* 7.0 sc)) (+ y (* 1.95 sc)) (* 2.2 sc)))\r\n              (if (= tag \"KC2\") (_ht_center_att att (+ x (* 7.0 sc)) (- y (* 1.95 sc)) (* 2.2 sc)))\r\n            )\r\n            ((= ub \"HT_T7\")\r\n              (if (= tag \"SH2\") (_ht_center_att att (+ x (* 2.5 sc)) y (* 2.5 sc)))\r\n              (if (= tag \"KC1\") (_ht_center_att att (- x (* 7.0 sc)) (+ y (* 1.95 sc)) (* 2.2 sc)))\r\n              (if (= tag \"KC2\") (_ht_center_att att (- x (* 7.0 sc)) (- y (* 1.95 sc)) (* 2.2 sc)))\r\n            )\r\n            ((= ub \"HT_MC_N_L\")\r\n              nil\r\n            )\r\n            ((= ub \"HT_MC_N_R\")\r\n              (if (and mir (= tag \"DETAIL\"))\r\n                (progn\r\n                  (vl-catch-all-apply 'vla-put-Rotation (list att 0.0))\r\n                  (vl-catch-all-apply 'vla-put-Backward (list att :vlax-false))\r\n                  (vl-catch-all-apply 'vla-put-ScaleFactor (list att 1.0))\r\n                  (_ht_center_att att (- x (* 2.43 sc)) (+ y (* 2.064 sc)) (* 2.5 sc))\r\n                )\r\n              )\r\n            )\r\n            ((= ub \"HT_BLOCK_GRID1\")\r\n              (if (= tag \"GRID\") (_ht_center_att att x y (* 4.0 sc)))\r\n            )\r\n            (is_sched\r\n              (cond\r\n                ((= tag \"SHT\") (_ht_center_att att (+ x (* 2011.06 sc)) (- y (* 575.0 sc)) (* 220.0 sc)))\r\n                ((= tag \"DK\") (_ht_center_att att (+ x (* 8011.06 sc)) (- y (* 575.0 sc)) (* 220.0 sc)))\r\n                ((= tag \"CDT\") (_ht_center_att att (+ x (* 10011.06 sc)) (- y (* 575.0 sc)) (* 220.0 sc)))\r\n                ((= tag \"SCK\") (_ht_center_att att (+ x (* 11011.06 sc)) (- y (* 575.0 sc)) (* 220.0 sc)))\r\n                ((= tag \"MCK\") (_ht_center_att att (+ x (* 12011.06 sc)) (- y (* 575.0 sc)) (* 220.0 sc)))\r\n                ((= tag \"ALL_CK\") (_ht_center_att att (+ x (* 13011.06 sc)) (- y (* 575.0 sc)) (* 220.0 sc)))\r\n                ((or (= tag \"LENGHT\") (= tag \"LENGTH\")) (_ht_center_att att (+ x (* 15011.06 sc)) (- y (* 575.0 sc)) (* 220.0 sc)))\r\n                ((= tag \"KL\") (_ht_center_att att (+ x (* 17011.06 sc)) (- y (* 575.0 sc)) (* 220.0 sc)))\r\n\r\n                ((wcmatch tag \"L1,L2,L3,L4,L5,L6,L7,GOC\")\r\n                  (vl-catch-all-apply 'vla-put-Height (list att (* 168.0 sc)))\r\n                )\r\n              )\r\n            )\r\n          )\r\n        )\r\n      )\r\n    )\r\n  )\r\n  o\r\n)\r\n\r\n(defun _ht_insert_revit_tb (bname sx sy outW outH ix1 iy1 ix2 iy2 sf paperW / sc ref mn)\r\n  (if (and *ht_revit_tb_raw_w* (> *ht_revit_tb_raw_w* 1e-3) (tblsearch \"BLOCK\" bname))\r\n    (progn\r\n      ;; Khung ten Revit xuat DWG theo mm giay -> chen dung ti le ban ve 1:sf; chi tu co gian neu kich thuoc lech > 10%\r\n      (if (and sf paperW (> paperW 1e-3) (< (abs (- *ht_revit_tb_raw_w* paperW)) (* 0.10 paperW)))\r\n        (setq sc (float sf))\r\n        (setq sc (/ outW (float *ht_revit_tb_raw_w*)))\r\n      )\r\n      (setq mn (if *ht_revit_tb_min* *ht_revit_tb_min* (list 0.0 0.0)))\r\n      ;; Giu nguyen BLOCK REFERENCE khung ten (khong explode) de sua/thay khung ten de dang\r\n      (setq ref (vl-catch-all-apply 'vla-InsertBlock\r\n                  (list *ht_ms* (vlax-3d-point (- sx (* sc (car mn))) (- sy (* sc (cadr mn))) 0.0) bname sc sc sc 0.0)))\r\n      (if (and ref (not (vl-catch-all-error-p ref)))\r\n        (vl-catch-all-apply 'vla-put-Layer (list ref \"HT_KhungTen\"))\r\n      )\r\n    )\r\n    (progn\r\n      (_ht_add_poly (list sx sy (+ sx outW) sy (+ sx outW) (+ sy outH) sx (+ sy outH)) :vlax-true \"HT_net khung\" '())\r\n      (_ht_add_poly (list ix1 iy1 ix2 iy1 ix2 iy2 ix1 iy2) :vlax-true \"HT_net thay\" '())\r\n    )\r\n  )\r\n)\r\n");
		stringBuilder.AppendLine("(defun c:HT_DRAW_FOUNDATION_DETAIL ( / acad doc)");
		stringBuilder.AppendLine("  (setq acad (vlax-get-acad-object))");
		stringBuilder.AppendLine("  (setq doc (vla-get-ActiveDocument acad))");
		stringBuilder.AppendLine("  (setq *ht_ms* (vla-get-ModelSpace doc))");
		stringBuilder.AppendLine("  (setvar \"MEASUREMENT\" 1)");
		stringBuilder.AppendLine("  (setvar \"FIELDDISPLAY\" 0)");
		stringBuilder.AppendLine("  (setvar \"FIELDEVAL\" 31)");
		stringBuilder.AppendLine("  (_ht_ensure_template doc)");
		stringBuilder.AppendLine("  (_ht_ensure_revit_titleblock doc)");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
		handler.AppendLiteral("  (_ht_ensure_lyr doc \"");
		handler.AppendFormatted(sLjs1r4Abxo(CadLayerConcrete));
		handler.AppendLiteral("\" 4 \"\")");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net manh\" 8 \"\")");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("  (_ht_ensure_lyr doc \"");
		handler.AppendFormatted(sLjs1r4Abxo(CadLayerHidden));
		handler.AppendLiteral("\" 9 \"HIDDEN\")");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
		handler.AppendLiteral("  (_ht_ensure_lyr doc \"");
		handler.AppendFormatted(sLjs1r4Abxo(CadLayerRebarMain));
		handler.AppendLiteral("\" 1 \"\")");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_thep chu_dut\" 1 \"HIDDEN\")");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
		handler.AppendLiteral("  (_ht_ensure_lyr doc \"");
		handler.AppendFormatted(sLjs1r4Abxo(CadLayerRebarStirrup));
		handler.AppendLiteral("\" 220 \"\")");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
		handler.AppendLiteral("  (_ht_ensure_lyr doc \"");
		handler.AppendFormatted(sLjs1r4Abxo(CadLayerDimension));
		handler.AppendLiteral("\" 8 \"\")");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("  (_ht_ensure_lyr doc \"");
		handler.AppendFormatted(sLjs1r4Abxo(CadLayerGrid));
		handler.AppendLiteral("\" 8 \"CENTER\")");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
		handler.AppendLiteral("  (_ht_ensure_lyr doc \"");
		handler.AppendFormatted(sLjs1r4Abxo(CadLayerText));
		handler.AppendLiteral("\" 7 \"\")");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
		handler.AppendLiteral("  (_ht_ensure_lyr doc \"");
		handler.AppendFormatted(sLjs1r4Abxo(CadLayerTable));
		handler.AppendLiteral("\" 3 \"\")");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
		handler.AppendLiteral("  (_ht_ensure_lyr doc \"");
		handler.AppendFormatted(sLjs1r4Abxo(CadLayerHatch));
		handler.AppendLiteral("\" 251 \"\")");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
		handler.AppendLiteral("  (_ht_ensure_lyr doc \"");
		handler.AppendFormatted(sLjs1r4Abxo(CadLayerPile));
		handler.AppendLiteral("\" 251 \"HIDDEN\")");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_ThepCot\" 4 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Link\" 140 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_Name\" 3 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_KhungTen\" 7 \"\")");
		stringBuilder.AppendLine("  (_ht_ensure_lyr doc \"HT_net thay\" 2 \"\")");
		int num = Math.Max(10, SelectedDrawingScale);
		double num2 = 0.0;
		List<string> list = new List<string>();
		double num3 = 0.0;
		for (int i = 0; i < list_7.Count; i++)
		{
			_003C_003Ec__DisplayClass636_0 CS_0024_003C_003E8__locals36 = new _003C_003Ec__DisplayClass636_0();
			FoundationShopDrawingLayout item = list_7[i].Item2;
			if (item == null || item.Primitives.Count == 0)
			{
				continue;
			}
			CS_0024_003C_003E8__locals36.qkW3fILN6Ut = 1.0;
			CS_0024_003C_003E8__locals36.X2p3fy4tXWe = num2 - item.MinX;
			CS_0024_003C_003E8__locals36.R8V3fS5cvJ4 = 0.0 - item.MinY;
			double num4 = Math.Max(3000.0, item.Width * 1.18);
			if (!IsUseRevitTitleBlock || SelectedRevitTitleBlock == null)
			{
				goto IL_0652;
			}
			double num5 = SelectedRevitTitleBlock.WidthMm * (double)num;
			double num6 = SelectedRevitTitleBlock.HeightMm * (double)num;
			double num7 = num2 + num5 * SelectedRevitTitleBlock.InnerMinXRatio;
			double num8 = num6 * SelectedRevitTitleBlock.InnerMinYRatio;
			double num9 = num2 + num5 * SelectedRevitTitleBlock.InnerMaxXRatio;
			double num10 = num6 * SelectedRevitTitleBlock.InnerMaxYRatio;
			double num11 = Math.Max(500.0, num9 - num7);
			double num12 = Math.Max(400.0, num10 - num8);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(39, 10, stringBuilder2);
			handler.AppendLiteral("  (_ht_insert_revit_tb \"");
			handler.AppendFormatted(value3);
			handler.AppendLiteral("\" ");
			handler.AppendFormatted(jNKs10d8gPZ(num2));
			handler.AppendLiteral(" 0.0 ");
			handler.AppendFormatted(jNKs10d8gPZ(num5));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(jNKs10d8gPZ(num6));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(jNKs10d8gPZ(num7));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(jNKs10d8gPZ(num8));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(jNKs10d8gPZ(num9));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(jNKs10d8gPZ(num10));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(num);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(jNKs10d8gPZ(SelectedRevitTitleBlock.WidthMm));
			handler.AppendLiteral(")");
			stringBuilder15.AppendLine(ref handler);
			int_4++;
			double num13 = Math.Max(100.0, item.Width);
			double num14 = Math.Max(100.0, item.Height);
			CS_0024_003C_003E8__locals36.qkW3fILN6Ut = 1.0;
			CS_0024_003C_003E8__locals36.X2p3fy4tXWe = num7 + Math.Max(0.0, (num11 - num13) * 0.5) - item.MinX;
			CS_0024_003C_003E8__locals36.R8V3fS5cvJ4 = num8 - item.MinY;
			object obj;
			if (!(num13 <= num11 + 1.0) || num14 > num12 + 1.0)
			{
				FoundationItemModel item2 = list_7[i].Item1;
				if (item2 != null)
				{
					obj = item2.Mark;
					if (obj != null)
					{
						goto IL_16db;
					}
				}
				else
				{
					obj = null;
				}
				obj = $"#{i + 1}";
				goto IL_16db;
			}
			goto IL_16e0;
			IL_16db:
			list.Add((string)obj);
			goto IL_16e0;
			IL_16e0:
			num4 = num5 * 1.12;
			goto IL_0652;
			IL_0652:
			double double_ = (double)num * CS_0024_003C_003E8__locals36.qkW3fILN6Ut;
			double double_2 = ((CS_0024_003C_003E8__locals36.qkW3fILN6Ut <= 0.0001) ? 1.0 : (1.0 / CS_0024_003C_003E8__locals36.qkW3fILN6Ut));
			StringBuilder stringBuilder16 = new StringBuilder();
			foreach (FoundationShopPrimitive primitive in item.Primitives)
			{
				StringBuilder stringBuilder17 = ((!primitive.IsCanvasPreviewOnly) ? stringBuilder : stringBuilder16);
				string text = sLjs1r4Abxo(primitive.Layer);
				switch (primitive.Kind)
				{
				case FoundationShopPrimKind.Leader:
				{
					if (primitive.Points == null || primitive.Points.Count < 2)
					{
						break;
					}
					List<(double, double)> list2 = new List<(double, double)>();
					foreach (var point in primitive.Points)
					{
						double num19 = CS_0024_003C_003E8__locals36.YO93frjOhjv(point.X);
						double num20 = CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(point.Y);
						if (list2.Count == 0 || Math.Abs(list2[list2.Count - 1].Item1 - num19) > 0.05 || Math.Abs(list2[list2.Count - 1].Item2 - num20) > 0.05)
						{
							list2.Add((num19, num20));
						}
					}
					if (list2.Count >= 2)
					{
						string value8 = "'(" + string.Join(" ", list2.Select(((double X, double Y) pt) => $"({jNKs10d8gPZ(pt.X)} {jNKs10d8gPZ(pt.Y)} 0.0)")) + ")";
						stringBuilder2 = stringBuilder17;
						StringBuilder stringBuilder21 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(26, 4, stringBuilder2);
						handler.AppendLiteral("  (_ht_add_leader ");
						handler.AppendFormatted(value8);
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(text);
						handler.AppendLiteral("\" \"");
						handler.AppendFormatted(sLjs1r4Abxo(primitive.DimStyle));
						handler.AppendLiteral("\" ");
						handler.AppendFormatted(jNKs10d8gPZ(double_));
						handler.AppendLiteral(")");
						stringBuilder21.AppendLine(ref handler);
						int_4++;
					}
					break;
				}
				case FoundationShopPrimKind.Line:
				{
					double num21 = CS_0024_003C_003E8__locals36.YO93frjOhjv(primitive.X1);
					double num22 = CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(primitive.Y1);
					double num23 = CS_0024_003C_003E8__locals36.YO93frjOhjv(primitive.X2);
					double num24 = CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(primitive.Y2);
					if (Math.Abs(num21 - num23) >= 0.001 || !(Math.Abs(num22 - num24) < 0.001))
					{
						string value9;
						if (primitive.IsCenterLine)
						{
							value9 = sLjs1r4Abxo(CadLayerGrid);
						}
						else if (primitive.IsDashed)
						{
							value9 = ((!(primitive.Layer == CadLayerRebarMain)) ? sLjs1r4Abxo(CadLayerHidden) : "HT_thep chu_dut");
						}
						else
						{
							value9 = text;
						}
						stringBuilder2 = stringBuilder17;
						StringBuilder stringBuilder22 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(23, 5, stringBuilder2);
						handler.AppendLiteral("  (_ht_add_line ");
						handler.AppendFormatted(jNKs10d8gPZ(num21));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(num22));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(num23));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(num24));
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(value9);
						handler.AppendLiteral("\")");
						stringBuilder22.AppendLine(ref handler);
						int_4++;
					}
					break;
				}
				case FoundationShopPrimKind.Polyline:
					if (primitive.Points.Count >= 2)
					{
						string value10 = string.Join(" ", primitive.Points.Select(((double X, double Y) pt) => jNKs10d8gPZ(CS_0024_003C_003E8__locals36.YO93frjOhjv(pt.X)) + " " + jNKs10d8gPZ(CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(pt.Y))));
						string value11 = ((!primitive.Closed) ? ":vlax-false" : ":vlax-true");
						string value12;
						if (primitive.IsDashed)
						{
							value12 = ((!(primitive.Layer == CadLayerRebarMain)) ? sLjs1r4Abxo(CadLayerHidden) : "HT_thep chu_dut");
						}
						else
						{
							value12 = text;
						}
						string value13 = ((primitive.Bulges != null && primitive.Bulges.Count > 0) ? ("(list " + string.Join(" ", primitive.Bulges.Select(((int Index, double Bulge) bp) => $"(cons {bp.Index} {jNKs10d8gPZ(bp.Bulge)})")) + ")") : "'()");
						stringBuilder2 = stringBuilder17;
						StringBuilder stringBuilder24 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(29, 4, stringBuilder2);
						handler.AppendLiteral("  (_ht_add_poly (list ");
						handler.AppendFormatted(value10);
						handler.AppendLiteral(") ");
						handler.AppendFormatted(value11);
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(value12);
						handler.AppendLiteral("\" ");
						handler.AppendFormatted(value13);
						handler.AppendLiteral(")");
						stringBuilder24.AppendLine(ref handler);
						int_4++;
					}
					break;
				case FoundationShopPrimKind.Hatch:
					if (primitive.Points != null && primitive.Points.Count >= 3)
					{
						string value6 = string.Join(" ", primitive.Points.Select(((double X, double Y) pt) => jNKs10d8gPZ(CS_0024_003C_003E8__locals36.YO93frjOhjv(pt.X)) + " " + jNKs10d8gPZ(CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(pt.Y))));
						string value7 = sLjs1r4Abxo((!string.IsNullOrEmpty(primitive.HatchPattern)) ? primitive.HatchPattern : "AR-CONC");
						double double_5 = Math.Max(0.05, primitive.HatchScale * CS_0024_003C_003E8__locals36.qkW3fILN6Ut * ((double)num / 25.0));
						double double_6 = primitive.RotationDeg * Math.PI / 180.0;
						stringBuilder2 = stringBuilder17;
						StringBuilder stringBuilder20 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(33, 5, stringBuilder2);
						handler.AppendLiteral("  (_ht_add_hatch (list ");
						handler.AppendFormatted(value6);
						handler.AppendLiteral(") \"");
						handler.AppendFormatted(value7);
						handler.AppendLiteral("\" ");
						handler.AppendFormatted(jNKs10d8gPZ(double_5));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(double_6));
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(text);
						handler.AppendLiteral("\")");
						stringBuilder20.AppendLine(ref handler);
						int_4++;
					}
					break;
				case FoundationShopPrimKind.Circle:
				{
					double double_7 = Math.Max(0.1, CS_0024_003C_003E8__locals36.LQ33f0tgS32(primitive.Radius));
					stringBuilder2 = stringBuilder17;
					StringBuilder stringBuilder23 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(24, 4, stringBuilder2);
					handler.AppendLiteral("  (_ht_add_circle ");
					handler.AppendFormatted(jNKs10d8gPZ(CS_0024_003C_003E8__locals36.YO93frjOhjv(primitive.X1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(jNKs10d8gPZ(CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(primitive.Y1)));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(jNKs10d8gPZ(double_7));
					handler.AppendLiteral(" \"");
					handler.AppendFormatted(text);
					handler.AppendLiteral("\")");
					stringBuilder23.AppendLine(ref handler);
					int_4++;
					break;
				}
				case FoundationShopPrimKind.Text:
					if (!string.IsNullOrEmpty(primitive.Text))
					{
						double double_8 = primitive.RotationDeg * Math.PI / 180.0;
						string value14;
						if (primitive.Justify == 1)
						{
							value14 = "CENTER";
						}
						else
						{
							value14 = ((primitive.Justify != 2) ? "LEFT" : "RIGHT");
						}
						stringBuilder2 = stringBuilder17;
						StringBuilder stringBuilder25 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(29, 7, stringBuilder2);
						handler.AppendLiteral("  (_ht_add_text \"");
						handler.AppendFormatted(SO2s1X1F3cr(primitive.Text));
						handler.AppendLiteral("\" ");
						handler.AppendFormatted(jNKs10d8gPZ(CS_0024_003C_003E8__locals36.YO93frjOhjv(primitive.X1)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(primitive.Y1)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(Math.Max(1.0, CS_0024_003C_003E8__locals36.LQ33f0tgS32(primitive.TextHeight))));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(double_8));
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(text);
						handler.AppendLiteral("\" \"");
						handler.AppendFormatted(value14);
						handler.AppendLiteral("\")");
						stringBuilder25.AppendLine(ref handler);
						int_4++;
					}
					break;
				case FoundationShopPrimKind.DimLinear:
				{
					double num15 = CS_0024_003C_003E8__locals36.YO93frjOhjv(primitive.X1);
					double num16 = CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(primitive.Y1);
					double num17 = CS_0024_003C_003E8__locals36.YO93frjOhjv(primitive.X2);
					double num18 = CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(primitive.Y2);
					if (Math.Abs(num15 - num17) >= 0.001 || !(Math.Abs(num16 - num18) < 0.001))
					{
						double double_4 = ((!(Math.Abs(primitive.Y1 - primitive.Y2) <= Math.Abs(primitive.X1 - primitive.X2))) ? (Math.PI / 2.0) : 0.0);
						string value5 = SO2s1X1F3cr(primitive.Text ?? "");
						stringBuilder2 = stringBuilder17;
						StringBuilder stringBuilder19 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(33, 12, stringBuilder2);
						handler.AppendLiteral("  (_ht_add_dim ");
						handler.AppendFormatted(jNKs10d8gPZ(num15));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(num16));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(num17));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(num18));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(CS_0024_003C_003E8__locals36.YO93frjOhjv(primitive.X3)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(primitive.Y3)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(double_4));
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(text);
						handler.AppendLiteral("\" \"");
						handler.AppendFormatted(sLjs1r4Abxo(primitive.DimStyle));
						handler.AppendLiteral("\" \"");
						handler.AppendFormatted(value5);
						handler.AppendLiteral("\" ");
						handler.AppendFormatted(jNKs10d8gPZ(double_2));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(double_));
						handler.AppendLiteral(")");
						stringBuilder19.AppendLine(ref handler);
						int_4++;
					}
					break;
				}
				case FoundationShopPrimKind.Block:
					if (!string.IsNullOrEmpty(primitive.BlockName))
					{
						string value4 = ((primitive.BlockAttrs != null && primitive.BlockAttrs.Count > 0) ? ("'(" + string.Join(" ", primitive.BlockAttrs.Select((KeyValuePair<string, string> kv) => $"(\"{sLjs1r4Abxo(kv.Key)}\" . \"{SO2s1X1F3cr(kv.Value)}\")")) + ")") : "nil");
						double double_3 = primitive.RotationDeg * Math.PI / 180.0;
						stringBuilder2 = stringBuilder17;
						StringBuilder stringBuilder18 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(31, 7, stringBuilder2);
						handler.AppendLiteral("  (_ht_insert_block \"");
						handler.AppendFormatted(sLjs1r4Abxo(primitive.BlockName));
						handler.AppendLiteral("\" ");
						handler.AppendFormatted(jNKs10d8gPZ(CS_0024_003C_003E8__locals36.YO93frjOhjv(primitive.X1)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(primitive.Y1)));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(Math.Max(0.001, CS_0024_003C_003E8__locals36.LQ33f0tgS32(primitive.BlockScale))));
						handler.AppendLiteral(" ");
						handler.AppendFormatted(jNKs10d8gPZ(double_3));
						handler.AppendLiteral(" \"");
						handler.AppendFormatted(text);
						handler.AppendLiteral("\" ");
						handler.AppendFormatted(value4);
						handler.AppendLiteral(")");
						stringBuilder18.AppendLine(ref handler);
						int_4++;
					}
					break;
				}
			}
			num3 = Math.Max(num3, CS_0024_003C_003E8__locals36.sDK3fXQrbuJ(item.MaxY));
			num2 += num4;
		}
		if (ShowShopScheduleTable)
		{
			List<(string, List<FoundationBarScheduleItem>)> list3 = list_7.Where(((FoundationItemModel Foundation, FoundationShopDrawingLayout ShopData, List<FoundationBarScheduleItem> ScheduleRows) x) => x.ScheduleRows != null && x.ScheduleRows.Count > 0).Select(((FoundationItemModel Foundation, FoundationShopDrawingLayout ShopData, List<FoundationBarScheduleItem> ScheduleRows) x) =>
			{
				var (foundationItemModel, _, _) = x;
				object obj2;
				if (foundationItemModel != null)
				{
					obj2 = foundationItemModel.Mark;
					if (obj2 != null)
					{
						goto IL_001c;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "M";
				goto IL_001c;
				IL_001c:
				return (Mark: (string)obj2, Rows: x.ScheduleRows);
			}).ToList();
			if (list3.Count > 0)
			{
				S7Vs15TJj3S(stringBuilder, list3, num2, num3, num, ref int_4);
			}
		}
		stringBuilder.AppendLine("  (vl-catch-all-apply 'vla-ZoomExtents (list acad))");
		stringBuilder.AppendLine("  (princ \"\\n[HT Structural] Da xuat Ban Ve Trien Khai Mong chuan Iso_HT.dwg!\\n\")");
		stringBuilder.AppendLine("  (princ)");
		stringBuilder.AppendLine(")");
		stringBuilder.AppendLine("(c:HT_DRAW_FOUNDATION_DETAIL)");
		sAWsK4yVuut = list;
		return stringBuilder.ToString();
	}

	private void S7Vs15TJj3S(StringBuilder stringBuilder_0, List<(string, List<FoundationBarScheduleItem>)> list_7, double double_16, double double_17, int int_4, ref int int_5)
	{
		int h4i3fkL7OfJ = 0;
		double num = 1.0 / 110.0 * (double)int_4;
		double[] array = new double[11]
		{
			0.0, 1405.29, 2405.29, 7405.29, 8405.29, 10405.29, 11405.29, 12405.29, 13405.29, 15405.29,
			17405.29
		};
		for (int i = 0; i < array.Length; i++)
		{
			array[i] *= num;
		}
		double num2 = array[10];
		double A443fYbLU8M = 2000.0 * num;
		double YWk3fdkGZY9 = 900.0 * num;
		double num3 = 2.0 * (double)int_4;
		double num4 = 3.5 * (double)int_4;
		double bkB3fFdDZjX = num4 * 2.2;
		double num5 = 12.0 * (double)int_4;
		string text = sLjs1r4Abxo(CadLayerTable);
		string eBk3fpailDf = sLjs1r4Abxo(CadLayerText);
		string[] array2 = new string[10] { "CK", "SH", "HÌNH DẠNG - KÍCH THƯỚC (mm)", "Ø", "DÀI (mm)", "SỐ CK", "SL/1CK", "TỔNG SL", "TỔNG DÀI (m)", "KL (kg)" };
		List<(string, FoundationBarScheduleItem)> list = new List<(string, FoundationBarScheduleItem)>();
		foreach (var item4 in list_7)
		{
			foreach (FoundationBarScheduleItem item5 in item4.Item2)
			{
				list.Add((item4.Item1, item5));
			}
		}
		double num6 = list.Sum(((string Mark, FoundationBarScheduleItem Row) x) => x.Row.TotalLengthM);
		double num7 = list.Sum(((string Mark, FoundationBarScheduleItem Row) x) => x.Row.TotalWeightKg);
		List<IGrouping<int, FoundationBarScheduleItem>> list2 = (from r in list.Select(((string Mark, FoundationBarScheduleItem Row) x) => x.Row)
			where r != null
			group r by (int)Math.Round(PKSsuwNkxuE(r.Diameter)) into g
			where g.Key > 0
			orderby g.Key
			select g).ToList();
		int num8 = ((list2.Count <= 0) ? 1 : (list2.Count + 3));
		bool Ydy3f5hpjce = IsUseRevitTitleBlock && SelectedRevitTitleBlock != null;
		double OIN3f7jLmJm = ((!Ydy3f5hpjce) ? 0.0 : (SelectedRevitTitleBlock.WidthMm * (double)int_4));
		double CeH3fgBN9ni = ((!Ydy3f5hpjce) ? 0.0 : (SelectedRevitTitleBlock.HeightMm * (double)int_4));
		string DAs3f4MMljq = sLjs1r4Abxo(npBs1w0RD6H(SelectedRevitTitleBlock));
		double dJq3f1kaw7T = double_16;
		double Tch3fuaVnv0 = 0.0;
		double lu83fqGUeLx = 0.0;
		double cqI3fag5PRR = 0.0;
		double qc43fKuiorw = 0.0;
		kGxsgJdv7Uj();
		double num9 = Tch3fuaVnv0 + 3.0 * (double)int_4;
		bool flag = true;
		int num10 = 0;
		int num11 = 0;
		while ((num10 < list.Count || num10 == 0) && ++num11 <= 500)
		{
			double num12 = qc43fKuiorw - bkB3fFdDZjX - A443fYbLU8M;
			int num13 = list.Count - num10;
			int num14 = (int)Math.Floor((num12 - lu83fqGUeLx - 3.0 * (double)int_4) / YWk3fdkGZY9);
			bool flag2;
			int num15 = ((!(flag2 = num13 + num8 <= num14)) ? Math.Max(1, num14) : num13);
			if (num14 >= 2 || flag2 || flag)
			{
				if (flag)
				{
					dpQsgvv56a8("BẢNG THỐNG KÊ CỐT THÉP MÓNG", num9 + num2 * 0.5, qc43fKuiorw - num4 * 1.1, num4, 0.0, "CENTER");
				}
				stringBuilder_0.AppendLine("  (if (tblsearch \"BLOCK\" \"HT_Tieude\")");
				stringBuilder_0.AppendLine("    (progn");
				StringBuilder stringBuilder = stringBuilder_0;
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(50, 4, stringBuilder);
				handler.AppendLiteral("      (_ht_insert_block \"HT_Tieude\" ");
				handler.AppendFormatted(jNKs10d8gPZ(num9));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(jNKs10d8gPZ(num12));
				handler.AppendLiteral(" ");
				handler.AppendFormatted(jNKs10d8gPZ(num));
				handler.AppendLiteral(" 0.0 \"");
				handler.AppendFormatted(text);
				handler.AppendLiteral("\" nil)");
				stringBuilder2.AppendLine(ref handler);
				for (int num16 = 0; num16 < num15; num16++)
				{
					FoundationBarScheduleItem item = list[num10 + num16].Item2;
					string string_ = ((!string.IsNullOrEmpty(item.ShapeBlockName)) ? item.ShapeBlockName : "HT_04");
					string value = item.TotalLengthM.ToString("F2", CultureInfo.InvariantCulture);
					string value2 = item.TotalWeightKg.ToString("F2", CultureInfo.InvariantCulture);
					Dictionary<string, string> source = new Dictionary<string, string>
					{
						["SHT"] = item.BarNumber.ToString(),
						["DK"] = PKSsuwNkxuE(item.Diameter).ToString("F0"),
						["L1"] = ((item.LegAMm <= 0.0) ? item.BodyBMm.ToString("F0") : item.LegAMm.ToString("F0")),
						["L2"] = item.BodyBMm.ToString("F0"),
						["L3"] = item.LegCMm.ToString("F0"),
						["CDT"] = item.CutLengthMm.ToString("F0"),
						["SCK"] = item.FoundationCount.ToString(),
						["MCK"] = item.CountPerFoundation.ToString(),
						["ALL_CK"] = item.TotalCount.ToString(),
						["Lenght"] = value,
						["Length"] = value,
						["KL"] = value2
					};
					string value3 = "'(" + string.Join(" ", source.Select((KeyValuePair<string, string> kv) => $"(\"{sLjs1r4Abxo(kv.Key)}\" . \"{sLjs1r4Abxo(kv.Value)}\")")) + ")";
					stringBuilder = stringBuilder_0;
					StringBuilder stringBuilder3 = stringBuilder;
					handler = new StringBuilder.AppendInterpolatedStringHandler(38, 6, stringBuilder);
					handler.AppendLiteral("      (_ht_insert_block \"");
					handler.AppendFormatted(sLjs1r4Abxo(string_));
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(jNKs10d8gPZ(num9));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(jNKs10d8gPZ(num12 - (double)num16 * YWk3fdkGZY9));
					handler.AppendLiteral(" ");
					handler.AppendFormatted(jNKs10d8gPZ(num));
					handler.AppendLiteral(" 0.0 \"");
					handler.AppendFormatted(text);
					handler.AppendLiteral("\" ");
					handler.AppendFormatted(value3);
					handler.AppendLiteral(")");
					stringBuilder3.AppendLine(ref handler);
					h4i3fkL7OfJ++;
				}
				stringBuilder_0.AppendLine("    )");
				stringBuilder_0.AppendLine("    (progn");
				double num17 = num12 + A443fYbLU8M;
				double double_18 = num12 - (double)num15 * YWk3fdkGZY9;
				wursgbjHetJ(num9, num17, num9 + num2, num17, text);
				wursgbjHetJ(num9, num12, num9 + num2, num12, text);
				for (int num18 = 0; num18 < array.Length; num18++)
				{
					wursgbjHetJ(num9 + array[num18], num17, num9 + array[num18], double_18, text);
				}
				for (int num19 = 0; num19 < array2.Length; num19++)
				{
					dpQsgvv56a8(array2[num19], num9 + (array[num19] + array[num19 + 1]) * 0.5, num12 + A443fYbLU8M * 0.5, num3 * 0.8, 0.0, "CENTER");
				}
				for (int num20 = 0; num20 < num15; num20++)
				{
					FoundationBarScheduleItem item2 = list[num10 + num20].Item2;
					double num21 = num12 - (double)(num20 + 1) * YWk3fdkGZY9;
					double double_19 = num21 + YWk3fdkGZY9 * 0.5;
					wursgbjHetJ(num9 + array[1], num21, num9 + num2, num21, text);
					string[] array3 = new string[10]
					{
						null,
						item2.BarNumber.ToString(),
						item2.DimensionsSummary,
						TMusu8n0FMj(item2.Diameter),
						item2.CutLengthMm.ToString("F0"),
						item2.FoundationCount.ToString(),
						item2.CountPerFoundation.ToString(),
						item2.TotalCount.ToString(),
						item2.TotalLengthM.ToString("F2", CultureInfo.InvariantCulture),
						item2.TotalWeightKg.ToString("F2", CultureInfo.InvariantCulture)
					};
					for (int num22 = 1; num22 < array3.Length; num22++)
					{
						dpQsgvv56a8(array3[num22], num9 + (array[num22] + array[num22 + 1]) * 0.5, double_19, num3 * 0.85, 0.0, "CENTER");
					}
				}
				stringBuilder_0.AppendLine("    )");
				stringBuilder_0.AppendLine("  )");
				int num23 = 0;
				for (int num24 = 1; num24 <= num15; num24++)
				{
					if (num24 == num15 || list[num10 + num24].Item1 != list[num10 + num23].Item1)
					{
						double num25 = num12 - (double)num23 * YWk3fdkGZY9;
						double num26 = num12 - (double)num24 * YWk3fdkGZY9;
						string item3 = list[num10 + num23].Item1;
						int value4 = Math.Max(1, list[num10 + num23].Item2.FoundationCount);
						string text2 = $"(SL: {value4})";
						stringBuilder_0.AppendLine("  (progn");
						wursgbjHetJ(num9, num26, num9 + array[1], num26, text);
						double num27 = num25 - num26;
						if (!(num27 > (double)Math.Max(item3.Length, text2.Length) * num3 * 0.9 + num3))
						{
							double num28 = (num25 + num26) * 0.5;
							double num29 = Math.Min(0.26 * num27, 0.62 * num3);
							dpQsgvv56a8(item3, num9 + array[1] * 0.5, num28 + num29, num3, 0.0, "CENTER");
							dpQsgvv56a8(text2, num9 + array[1] * 0.5, num28 - num29, num3 * 0.92, 0.0, "CENTER");
						}
						else
						{
							dpQsgvv56a8(item3, num9 + array[1] * 0.36, (num25 + num26) * 0.5, num3, Math.PI / 2.0, "CENTER");
							dpQsgvv56a8(text2, num9 + array[1] * 0.68, (num25 + num26) * 0.5, num3 * 0.92, Math.PI / 2.0, "CENTER");
						}
						stringBuilder_0.AppendLine("  )");
						num23 = num24;
					}
				}
				if (flag2)
				{
					double num30 = num12 - (double)num15 * YWk3fdkGZY9;
					if (list2.Count > 0)
					{
						int[] array4 = new int[5] { 3, 5, 7, 8, 9 };
						double num31 = num30;
						double num32 = num31 - YWk3fdkGZY9;
						stringBuilder_0.AppendLine("  (progn");
						wursgbjHetJ(num9, num31, num9 + num2, num31, text);
						wursgbjHetJ(num9, num32, num9 + num2, num32, text);
						wursgbjHetJ(num9, num31, num9, num32, text);
						wursgbjHetJ(num9 + num2, num31, num9 + num2, num32, text);
						dpQsgvv56a8("BẢNG TỔNG HỢP KHỐI LƯỢNG THÉP THEO ĐƯỜNG KÍNH", num9 + 0.5 * num2, 0.5 * (num31 + num32), num3 * 1.05, 0.0, "CENTER");
						double num33 = num32;
						double num34 = num33 - YWk3fdkGZY9;
						double double_20 = 0.5 * (num33 + num34);
						wursgbjHetJ(num9, num34, num9 + num2, num34, text);
						wursgbjHetJ(num9, num33, num9, num34, text);
						wursgbjHetJ(num9 + num2, num33, num9 + num2, num34, text);
						int[] array5 = array4;
						foreach (int num36 in array5)
						{
							wursgbjHetJ(num9 + array[num36], num33, num9 + array[num36], num34, text);
						}
						dpQsgvv56a8("PHÂN LOẠI THÉP", num9 + 0.5 * (array[0] + array[3]), double_20, num3 * 0.9, 0.0, "CENTER");
						dpQsgvv56a8("ĐƯỜNG KÍNH (mm)", num9 + 0.5 * (array[3] + array[5]), double_20, num3 * 0.9, 0.0, "CENTER");
						dpQsgvv56a8("TỔNG SỐ THANH", num9 + 0.5 * (array[5] + array[7]), double_20, num3 * 0.9, 0.0, "CENTER");
						dpQsgvv56a8("KG/M", num9 + 0.5 * (array[7] + array[8]), double_20, num3 * 0.9, 0.0, "CENTER");
						dpQsgvv56a8("TỔNG DÀI (m)", num9 + 0.5 * (array[8] + array[9]), double_20, num3 * 0.9, 0.0, "CENTER");
						dpQsgvv56a8("KHỐI LƯỢNG (kg)", num9 + 0.5 * (array[9] + array[10]), double_20, num3 * 0.9, 0.0, "CENTER");
						double num37 = num34;
						double num38 = 0.0;
						double num39 = 0.0;
						foreach (IGrouping<int, FoundationBarScheduleItem> item6 in list2)
						{
							int key = item6.Key;
							double num40 = Math.Round(item6.Sum((FoundationBarScheduleItem x) => x.TotalLengthM), 2);
							int value5 = ((!(num40 <= 0.0)) ? Math.Max(1, (int)Math.Round(num40 / 11.7, MidpointRounding.AwayFromZero)) : 0);
							double num41 = Math.Round((double)(key * key) * 0.006165, 3);
							double num42 = Math.Round(num40 * num41, 2);
							num38 += num40;
							num39 += num42;
							double num43 = num37 - YWk3fdkGZY9;
							double double_21 = 0.5 * (num37 + num43);
							wursgbjHetJ(num9, num43, num9 + num2, num43, text);
							wursgbjHetJ(num9, num37, num9, num43, text);
							wursgbjHetJ(num9 + num2, num37, num9 + num2, num43, text);
							array5 = array4;
							foreach (int num44 in array5)
							{
								wursgbjHetJ(num9 + array[num44], num37, num9 + array[num44], num43, text);
							}
							string string_2 = ((key > 10) ? "Thép Ø > 10mm" : "Thép Ø <= 10mm");
							dpQsgvv56a8(string_2, num9 + 0.5 * (array[0] + array[3]), double_21, num3 * 0.9, 0.0, "CENTER");
							dpQsgvv56a8($"Ø{key}", num9 + 0.5 * (array[3] + array[5]), double_21, num3, 0.0, "CENTER");
							dpQsgvv56a8($"{value5}", num9 + 0.5 * (array[5] + array[7]), double_21, num3, 0.0, "CENTER");
							dpQsgvv56a8(num41.ToString("F3", CultureInfo.InvariantCulture), num9 + 0.5 * (array[7] + array[8]), double_21, num3 * 0.9, 0.0, "CENTER");
							dpQsgvv56a8(num40.ToString("F2", CultureInfo.InvariantCulture), num9 + 0.5 * (array[8] + array[9]), double_21, num3, 0.0, "CENTER");
							dpQsgvv56a8(num42.ToString("F2", CultureInfo.InvariantCulture), num9 + 0.5 * (array[9] + array[10]), double_21, num3, 0.0, "CENTER");
							num37 = num43;
						}
						num6 = Math.Round(num38, 2);
						num7 = Math.Round(num39, 2);
						stringBuilder_0.AppendLine("  )");
						num30 = num37;
					}
					double num45 = num30 - YWk3fdkGZY9;
					stringBuilder_0.AppendLine("  (progn");
					wursgbjHetJ(num9, num30, num9 + num2, num30, text);
					wursgbjHetJ(num9, num45, num9 + num2, num45, text);
					wursgbjHetJ(num9, num30, num9, num45, text);
					wursgbjHetJ(num9 + array[8], num30, num9 + array[8], num45, text);
					wursgbjHetJ(num9 + array[9], num30, num9 + array[9], num45, text);
					wursgbjHetJ(num9 + num2, num30, num9 + num2, num45, text);
					double double_22 = (num30 + num45) * 0.5;
					dpQsgvv56a8("TỔNG CỘNG KHỐI LƯỢNG THÉP MÓNG", num9 + array[8] * 0.5, double_22, num3, 0.0, "CENTER");
					dpQsgvv56a8(num6.ToString("F2", CultureInfo.InvariantCulture), num9 + (array[8] + array[9]) * 0.5, double_22, num3, 0.0, "CENTER");
					dpQsgvv56a8(num7.ToString("F2", CultureInfo.InvariantCulture), num9 + (array[9] + array[10]) * 0.5, double_22, num3, 0.0, "CENTER");
					stringBuilder_0.AppendLine("  )");
					h4i3fkL7OfJ++;
					break;
				}
				num10 += num15;
				num9 += num2 + num5;
				flag = false;
				if (num9 + num2 > cqI3fag5PRR)
				{
					dJq3f1kaw7T += ((!Ydy3f5hpjce) ? (num2 + num5) : (OIN3f7jLmJm * 1.12));
					kGxsgJdv7Uj();
					num9 = Tch3fuaVnv0 + 3.0 * (double)int_4;
					flag = true;
				}
			}
			else
			{
				dJq3f1kaw7T += ((!Ydy3f5hpjce) ? (num2 + num5) : (OIN3f7jLmJm * 1.12));
				kGxsgJdv7Uj();
				num9 = Tch3fuaVnv0 + 3.0 * (double)int_4;
				flag = true;
			}
		}
		int_5 += h4i3fkL7OfJ;
		void dpQsgvv56a8(string object_, double double_23, double double_24, double double_25, double double_26, string value6)
		{
			StringBuilder stringBuilder4 = stringBuilder_0;
			StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(33, 7, stringBuilder4);
			handler2.AppendLiteral("      (_ht_add_text \"");
			handler2.AppendFormatted(YvhsgDNKU9K(object_));
			handler2.AppendLiteral("\" ");
			handler2.AppendFormatted(jNKs10d8gPZ(double_23));
			handler2.AppendLiteral(" ");
			handler2.AppendFormatted(jNKs10d8gPZ(double_24));
			handler2.AppendLiteral(" ");
			handler2.AppendFormatted(jNKs10d8gPZ(double_25));
			handler2.AppendLiteral(" ");
			handler2.AppendFormatted(jNKs10d8gPZ(double_26));
			handler2.AppendLiteral(" \"");
			handler2.AppendFormatted(eBk3fpailDf);
			handler2.AppendLiteral("\" \"");
			handler2.AppendFormatted(value6);
			handler2.AppendLiteral("\")");
			stringBuilder4.AppendLine(ref handler2);
		}
		void kGxsgJdv7Uj()
		{
			if (!Ydy3f5hpjce)
			{
				Tch3fuaVnv0 = dJq3f1kaw7T;
				cqI3fag5PRR = dJq3f1kaw7T + 1000000000.0;
				qc43fKuiorw = Math.Max(double_17, bkB3fFdDZjX + A443fYbLU8M + 10.0 * YWk3fdkGZY9);
				lu83fqGUeLx = -1000000000000.0;
			}
			else
			{
				Tch3fuaVnv0 = dJq3f1kaw7T + OIN3f7jLmJm * SelectedRevitTitleBlock.InnerMinXRatio;
				lu83fqGUeLx = CeH3fgBN9ni * SelectedRevitTitleBlock.InnerMinYRatio;
				cqI3fag5PRR = dJq3f1kaw7T + OIN3f7jLmJm * SelectedRevitTitleBlock.InnerMaxXRatio;
				qc43fKuiorw = CeH3fgBN9ni * SelectedRevitTitleBlock.InnerMaxYRatio;
				StringBuilder stringBuilder4 = stringBuilder_0;
				StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(39, 10, stringBuilder4);
				handler2.AppendLiteral("  (_ht_insert_revit_tb \"");
				handler2.AppendFormatted(DAs3f4MMljq);
				handler2.AppendLiteral("\" ");
				handler2.AppendFormatted(jNKs10d8gPZ(dJq3f1kaw7T));
				handler2.AppendLiteral(" 0.0 ");
				handler2.AppendFormatted(jNKs10d8gPZ(OIN3f7jLmJm));
				handler2.AppendLiteral(" ");
				handler2.AppendFormatted(jNKs10d8gPZ(CeH3fgBN9ni));
				handler2.AppendLiteral(" ");
				handler2.AppendFormatted(jNKs10d8gPZ(Tch3fuaVnv0));
				handler2.AppendLiteral(" ");
				handler2.AppendFormatted(jNKs10d8gPZ(lu83fqGUeLx));
				handler2.AppendLiteral(" ");
				handler2.AppendFormatted(jNKs10d8gPZ(cqI3fag5PRR));
				handler2.AppendLiteral(" ");
				handler2.AppendFormatted(jNKs10d8gPZ(qc43fKuiorw));
				handler2.AppendLiteral(" ");
				handler2.AppendFormatted(int_4);
				handler2.AppendLiteral(" ");
				handler2.AppendFormatted(jNKs10d8gPZ(SelectedRevitTitleBlock.WidthMm));
				handler2.AppendLiteral(")");
				stringBuilder4.AppendLine(ref handler2);
				h4i3fkL7OfJ++;
			}
		}
		void wursgbjHetJ(double double_23, double double_24, double double_25, double double_26, string value6)
		{
			StringBuilder stringBuilder4 = stringBuilder_0;
			StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(27, 5, stringBuilder4);
			handler2.AppendLiteral("      (_ht_add_line ");
			handler2.AppendFormatted(jNKs10d8gPZ(double_23));
			handler2.AppendLiteral(" ");
			handler2.AppendFormatted(jNKs10d8gPZ(double_24));
			handler2.AppendLiteral(" ");
			handler2.AppendFormatted(jNKs10d8gPZ(double_25));
			handler2.AppendLiteral(" ");
			handler2.AppendFormatted(jNKs10d8gPZ(double_26));
			handler2.AppendLiteral(" \"");
			handler2.AppendFormatted(value6);
			handler2.AppendLiteral("\")");
			stringBuilder4.AppendLine(ref handler2);
		}
	}

	private void dyts1uAeqAf()
	{
		if (string.IsNullOrWhiteSpace(SelectedPresetName))
		{
			return;
		}
		try
		{
			string path = Path.Combine(gXHsuLLpGjn(), SelectedPresetName + ".json");
			if (File.Exists(path))
			{
				File.Delete(path);
				ConfigStatusMessage = "Đã xóa mẫu: " + SelectedPresetName;
				SelectedPresetName = "";
				qFUsuCnuvax();
			}
		}
		catch (Exception ex)
		{
			ConfigStatusMessage = "Lỗi xóa mẫu: " + ex.Message;
		}
	}

	public void dCxs11M2vSo()
	{
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation != null)
		{
			double num = 620.0;
			double num2 = Math.Min(1050.0, num) - 120.0;
			double val = Math.Max(selectedFoundation.Length, selectedFoundation.Width);
			double num3 = num2 / Math.Max(1.0, val);
			double num4 = selectedFoundation.Length * num3;
			double num5 = selectedFoundation.Width * num3;
			double num6 = (1050.0 - num4) / 2.0;
			double num7 = (num - num5) / 2.0;
			PlanInteractionScale = num3;
			PlanInteractionOriginX = num6;
			PlanInteractionOriginY = num7;
			PlanInteractionLengthPx = num4;
			PlanInteractionWidthPx = num5;
			PlanInteractionFlipY = false;
			H8ds1OvDs4u(selectedFoundation, num3, num6, num7);
			LO1s179RNR1(num7 + num5 * 0.5);
			PlanInteractionFlipY = true;
			if (ShowSectionCutOverlay)
			{
				SZ9s1qxJQeA(selectedFoundation, ElevationShapes, ElevationLines, ElevationTexts);
			}
		}
	}

	private void LO1s179RNR1(double double_16)
	{
		for (int i = 0; i < ElevationLines.Count; i++)
		{
			PreviewLineItem uZJxMEHRKusRO5Oihq12 = ElevationLines[i];
			uZJxMEHRKusRO5Oihq12.Y1 = NQlsgBoyXvw(uZJxMEHRKusRO5Oihq12.Y1);
			uZJxMEHRKusRO5Oihq12.Y2 = NQlsgBoyXvw(uZJxMEHRKusRO5Oihq12.Y2);
		}
		foreach (PreviewShapeItem elevationShape in ElevationShapes)
		{
			if (string.IsNullOrEmpty(elevationShape.Points))
			{
				continue;
			}
			string[] array = elevationShape.Points.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			for (int j = 0; j < array.Length; j++)
			{
				string[] array2 = array[j].Split(',');
				if (array2.Length == 2 && double.TryParse(array2[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && double.TryParse(array2[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					array[j] = FormattableString.Invariant($"{result:F2},{NQlsgBoyXvw(result2):F2}");
				}
			}
			elevationShape.Points = string.Join(" ", array);
		}
		foreach (PreviewTextItem elevationText in ElevationTexts)
		{
			double num = Math.Max(1.0, elevationText.FontSize * 1.33);
			elevationText.Y = NQlsgBoyXvw(elevationText.Y + num * 0.5) - num * 0.5;
		}
		double NQlsgBoyXvw(double num2)
		{
			return 2.0 * double_16 - num2;
		}
	}

	private void H8ds1OvDs4u(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, double double_16, double double_17, double double_18)
	{
		_003C_003Ec__DisplayClass641_0 CS_0024_003C_003E8__locals13 = new _003C_003Ec__DisplayClass641_0();
		CS_0024_003C_003E8__locals13.BYd3IscjbbR = double_17;
		CS_0024_003C_003E8__locals13.LSg3IHLpsZV = double_16;
		CS_0024_003C_003E8__locals13.zCJ3IUTh6Xy = double_18;
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null)
		{
			return;
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles != null)
		{
			foreach (FoundationPileInfo detectedPile in efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles)
			{
				double num = CS_0024_003C_003E8__locals13.SEL3fzmO8iZ(detectedPile.CenterXMm);
				double num2 = CS_0024_003C_003E8__locals13.snt3IVhfboP(detectedPile.CenterYMm);
				string stroke = "#A5B4FC";
				if (detectedPile.IsCircular)
				{
					double num3 = Math.Max(2.0, Math.Max(detectedPile.WidthXMm, detectedPile.WidthYMm) * 0.5 * CS_0024_003C_003E8__locals13.LSg3IHLpsZV);
					int num4 = 32;
					for (int i = 0; i < num4; i++)
					{
						double num5 = Math.PI * 2.0 * (double)i / (double)num4;
						double num6 = Math.PI * 2.0 * (double)(i + 1) / (double)num4;
						ElevationLines.Add(new PreviewLineItem
						{
							X1 = num + num3 * Math.Cos(num5),
							Y1 = num2 + num3 * Math.Sin(num5),
							X2 = num + num3 * Math.Cos(num6),
							Y2 = num2 + num3 * Math.Sin(num6),
							Stroke = stroke,
							Thickness = 1.3,
							StrokeDashArray = ((i % 2 == 0) ? null : "0 10")
						});
					}
				}
				else
				{
					double num7 = detectedPile.WidthXMm * 0.5 * CS_0024_003C_003E8__locals13.LSg3IHLpsZV;
					double num8 = detectedPile.WidthYMm * 0.5 * CS_0024_003C_003E8__locals13.LSg3IHLpsZV;
					(double, double)[] array = new (double, double)[4]
					{
						(num - num7, num2 - num8),
						(num + num7, num2 - num8),
						(num + num7, num2 + num8),
						(num - num7, num2 + num8)
					};
					for (int j = 0; j < 4; j++)
					{
						(double, double) tuple = array[j];
						(double, double) tuple2 = array[(j + 1) % 4];
						ElevationLines.Add(new PreviewLineItem
						{
							X1 = tuple.Item1,
							Y1 = tuple.Item2,
							X2 = tuple2.Item1,
							Y2 = tuple2.Item2,
							Stroke = stroke,
							Thickness = 1.3,
							StrokeDashArray = "4 3"
						});
					}
				}
				double num9 = Math.Max(4.0, Math.Min(detectedPile.WidthXMm, detectedPile.WidthYMm) * 0.6 * CS_0024_003C_003E8__locals13.LSg3IHLpsZV);
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num - num9,
					Y1 = num2,
					X2 = num + num9,
					Y2 = num2,
					Stroke = "#64748B",
					Thickness = 0.8,
					StrokeDashArray = "6 2 2 2"
				});
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num,
					Y1 = num2 - num9,
					X2 = num,
					Y2 = num2 + num9,
					Stroke = "#64748B",
					Thickness = 0.8,
					StrokeDashArray = "6 2 2 2"
				});
				if (!string.IsNullOrWhiteSpace(detectedPile.Mark))
				{
					ElevationTexts.Add(new PreviewTextItem
					{
						X = num + 3.0,
						Y = num2 + 2.0,
						Text = detectedPile.Mark,
						Color = "#A5B4FC",
						FontSize = 9.5,
						FontWeight = "Bold"
					});
				}
			}
		}
		List<FoundationColumnNeck> list = efj1Pjn2Mp6NNsuaeNp6_0.pFan2jjsKRU(IgnoreWallAsColumnNeck);
		if (!ShowShopColumnNeck || list.Count <= 0)
		{
			return;
		}
		foreach (FoundationColumnNeck item in list)
		{
			List<(double, double)> source = jPtsu1JDQ4Y(item.OutlineVertices, item.CenterXMm - item.WidthXMm * 0.5, item.CenterYMm - item.WidthYMm * 0.5, item.CenterXMm + item.WidthXMm * 0.5, item.CenterYMm + item.WidthYMm * 0.5) ?? new List<(double, double)>
			{
				(item.CenterXMm - item.WidthXMm * 0.5, item.CenterYMm - item.WidthYMm * 0.5),
				(item.CenterXMm + item.WidthXMm * 0.5, item.CenterYMm - item.WidthYMm * 0.5),
				(item.CenterXMm + item.WidthXMm * 0.5, item.CenterYMm + item.WidthYMm * 0.5),
				(item.CenterXMm - item.WidthXMm * 0.5, item.CenterYMm + item.WidthYMm * 0.5)
			};
			ElevationShapes.Add(new PreviewShapeItem
			{
				Points = string.Join(" ", source.Select(((double X, double Y) v) => FormattableString.Invariant($"{CS_0024_003C_003E8__locals13.SEL3fzmO8iZ(v.X):F1},{CS_0024_003C_003E8__locals13.snt3IVhfboP(v.Y):F1}"))),
				Stroke = "#F8FAFC",
				Fill = "#66F59E0B",
				Thickness = 1.6
			});
			ElevationTexts.Add(new PreviewTextItem
			{
				X = CS_0024_003C_003E8__locals13.SEL3fzmO8iZ(item.CenterXMm) - 8.0,
				Y = CS_0024_003C_003E8__locals13.snt3IVhfboP(item.CenterYMm) - 7.0,
				Text = (string.IsNullOrWhiteSpace(item.Mark) ? "C" : item.Mark),
				Color = "#FDE68A",
				FontSize = 10.5,
				FontWeight = "Bold"
			});
		}
	}

	private void SZ9s1qxJQeA(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, ObservableCollection<PreviewShapeItem> observableCollection_18, ObservableCollection<PreviewLineItem> observableCollection_19, ObservableCollection<PreviewTextItem> observableCollection_20, bool bool_41 = true)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null)
		{
			return;
		}
		ObservableCollection<PreviewLineItem> observableCollection = ((!bool_41) ? new ObservableCollection<PreviewLineItem>() : observableCollection_19);
		ObservableCollection<PreviewShapeItem> observableCollection2 = ((!bool_41) ? new ObservableCollection<PreviewShapeItem>() : observableCollection_18);
		ObservableCollection<PreviewTextItem> observableCollection3 = ((!bool_41) ? new ObservableCollection<PreviewTextItem>() : observableCollection_20);
		(double, double) tuple = H7Js5GfCwKg(0.0, 0.0);
		(double, double) tuple2 = H7Js5GfCwKg(efj1Pjn2Mp6NNsuaeNp6_0.Length, efj1Pjn2Mp6NNsuaeNp6_0.Width);
		double num = Math.Min(tuple.Item1, tuple2.Item1);
		double num2 = Math.Max(tuple.Item1, tuple2.Item1);
		double num3 = Math.Min(tuple.Item2, tuple2.Item2);
		double num4 = Math.Max(tuple.Item2, tuple2.Item2);
		if (efj1Pjn2Mp6NNsuaeNp6_0.ShowSectionCutX)
		{
			double num5 = Math.Max(0.0, Math.Min(efj1Pjn2Mp6NNsuaeNp6_0.Width, efj1Pjn2Mp6NNsuaeNp6_0.SectionCutV));
			(double, double) tuple3 = H7Js5GfCwKg(0.0, num5);
			H7Js5GfCwKg(efj1Pjn2Mp6NNsuaeNp6_0.Length, num5);
			double item = tuple3.Item2;
			double num6 = 26.0;
			observableCollection.Add(new PreviewLineItem
			{
				X1 = num - num6,
				Y1 = item,
				X2 = num2 + num6,
				Y2 = item,
				Stroke = ((!IsPickingSectionX) ? "#00E5FF" : "#38BDF8"),
				Thickness = ((!IsPickingSectionX) ? 1.6 : 2.4),
				StrokeDashArray = "8 3 2 3"
			});
			double double_ = num5 + (double)((efj1Pjn2Mp6NNsuaeNp6_0.SectionLookSignX >= 0) ? 1 : (-1)) * Math.Max(150.0, efj1Pjn2Mp6NNsuaeNp6_0.SectionFarClipX);
			(double, double) tuple4 = H7Js5GfCwKg(0.0, double_);
			double num7 = ((tuple4.Item2 >= item) ? 1.0 : (-1.0));
			double[] array = new double[2]
			{
				num - num6 + 4.0,
				num2 + num6 - 4.0
			};
			foreach (double num8 in array)
			{
				double num9 = item + num7 * 16.0;
				observableCollection.Add(new PreviewLineItem
				{
					X1 = num8,
					Y1 = item,
					X2 = num8,
					Y2 = num9,
					Stroke = "#00E5FF",
					Thickness = 1.8
				});
				observableCollection2.Add(new PreviewShapeItem
				{
					Points = FormattableString.Invariant($"{num8},{num9} {num8 - 4.0},{num9 - num7 * 6.0} {num8 + 4.0},{num9 - num7 * 6.0}"),
					Stroke = "#00E5FF",
					Fill = "#00E5FF",
					Thickness = 1.0
				});
			}
			observableCollection3.Add(new PreviewTextItem
			{
				X = num - num6 - 18.0,
				Y = item - 8.0,
				Text = "1",
				Color = "#00E5FF",
				FontSize = 12.0,
				FontWeight = "Bold"
			});
			observableCollection3.Add(new PreviewTextItem
			{
				X = num2 + num6 + 6.0,
				Y = item - 8.0,
				Text = "1",
				Color = "#00E5FF",
				FontSize = 12.0,
				FontWeight = "Bold"
			});
			if (IsSectionCutPickModeActive)
			{
				double item2 = tuple4.Item2;
				observableCollection_19.Add(new PreviewLineItem
				{
					X1 = num,
					Y1 = item2,
					X2 = num2,
					Y2 = item2,
					Stroke = "#00E5FF",
					Thickness = 1.1,
					StrokeDashArray = "4 3"
				});
				observableCollection_19.Add(new PreviewLineItem
				{
					X1 = num,
					Y1 = item,
					X2 = num,
					Y2 = item2,
					Stroke = "#00E5FF",
					Thickness = 0.9,
					StrokeDashArray = "3 3"
				});
				observableCollection_19.Add(new PreviewLineItem
				{
					X1 = num2,
					Y1 = item,
					X2 = num2,
					Y2 = item2,
					Stroke = "#00E5FF",
					Thickness = 0.9,
					StrokeDashArray = "3 3"
				});
			}
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.ShowSectionCutY)
		{
			double num10 = Math.Max(0.0, Math.Min(efj1Pjn2Mp6NNsuaeNp6_0.Length, efj1Pjn2Mp6NNsuaeNp6_0.SectionCutU));
			double item3 = H7Js5GfCwKg(num10, 0.0).Item1;
			double num11 = 26.0;
			observableCollection.Add(new PreviewLineItem
			{
				X1 = item3,
				Y1 = num3 - num11,
				X2 = item3,
				Y2 = num4 + num11,
				Stroke = ((!IsPickingSectionY) ? "#F59E0B" : "#FBBF24"),
				Thickness = ((!IsPickingSectionY) ? 1.6 : 2.4),
				StrokeDashArray = "8 3 2 3"
			});
			double double_2 = num10 + (double)((efj1Pjn2Mp6NNsuaeNp6_0.SectionLookSignY >= 0) ? 1 : (-1)) * Math.Max(150.0, efj1Pjn2Mp6NNsuaeNp6_0.SectionFarClipY);
			(double, double) tuple5 = H7Js5GfCwKg(double_2, 0.0);
			double num12 = ((tuple5.Item1 <= item3) ? (-1.0) : 1.0);
			double[] array = new double[2]
			{
				num3 - num11 + 4.0,
				num4 + num11 - 4.0
			};
			foreach (double num13 in array)
			{
				double num14 = item3 + num12 * 16.0;
				observableCollection.Add(new PreviewLineItem
				{
					X1 = item3,
					Y1 = num13,
					X2 = num14,
					Y2 = num13,
					Stroke = "#F59E0B",
					Thickness = 1.8
				});
				observableCollection2.Add(new PreviewShapeItem
				{
					Points = FormattableString.Invariant($"{num14},{num13} {num14 - num12 * 6.0},{num13 - 4.0} {num14 - num12 * 6.0},{num13 + 4.0}"),
					Stroke = "#F59E0B",
					Fill = "#F59E0B",
					Thickness = 1.0
				});
			}
			observableCollection3.Add(new PreviewTextItem
			{
				X = item3 - 5.0,
				Y = num3 - num11 - 18.0,
				Text = "2",
				Color = "#F59E0B",
				FontSize = 12.0,
				FontWeight = "Bold"
			});
			observableCollection3.Add(new PreviewTextItem
			{
				X = item3 - 5.0,
				Y = num4 + num11 + 4.0,
				Text = "2",
				Color = "#F59E0B",
				FontSize = 12.0,
				FontWeight = "Bold"
			});
			if (IsSectionCutPickModeActive)
			{
				var (num15, _) = tuple5;
				observableCollection_19.Add(new PreviewLineItem
				{
					X1 = num15,
					Y1 = num3,
					X2 = num15,
					Y2 = num4,
					Stroke = "#F59E0B",
					Thickness = 1.1,
					StrokeDashArray = "4 3"
				});
				observableCollection_19.Add(new PreviewLineItem
				{
					X1 = item3,
					Y1 = num3,
					X2 = num15,
					Y2 = num3,
					Stroke = "#F59E0B",
					Thickness = 0.9,
					StrokeDashArray = "3 3"
				});
				observableCollection_19.Add(new PreviewLineItem
				{
					X1 = item3,
					Y1 = num4,
					X2 = num15,
					Y2 = num4,
					Stroke = "#F59E0B",
					Thickness = 0.9,
					StrokeDashArray = "3 3"
				});
			}
		}
	}

	public void nojs1gUeyiq()
	{
		if (IsShopDrawingMode)
		{
			r6Ns1Kc1VwK();
			return;
		}
		r6Ns1Kc1VwK(bool_41: false);
		a6gs1a3SXL0();
	}

	private void a6gs1a3SXL0()
	{
		FoundationItemModel selectedFoundation = SelectedFoundation;
		List<(double, double)> list = selectedFoundation?.BoundaryVertices;
		if (list != null && list.Count >= 3)
		{
			int selectedEdgeIndex = selectedFoundation.SelectedEdgeIndex;
			if (selectedEdgeIndex >= 0 && selectedEdgeIndex < list.Count)
			{
				(double, double) tuple = H7Js5GfCwKg(list[selectedEdgeIndex].Item1, list[selectedEdgeIndex].Item2);
				(double, double) tuple2 = H7Js5GfCwKg(list[(selectedEdgeIndex + 1) % list.Count].Item1, list[(selectedEdgeIndex + 1) % list.Count].Item2);
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = tuple.Item1,
					Y1 = tuple.Item2,
					X2 = tuple2.Item1,
					Y2 = tuple2.Item2,
					Stroke = "#FF4081",
					Thickness = 3.0,
					StrokeDashArray = "6 3"
				});
			}
		}
	}

	public void r6Ns1Kc1VwK(bool bool_41 = true)
	{
		ElevationShapes.Clear();
		ElevationLines.Clear();
		ElevationTexts.Clear();
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation == null)
		{
			return;
		}
		Y7SsuhtKKXb();
		double num = Math.Max(400.0, selectedFoundation.Length);
		double num2 = Math.Max(400.0, selectedFoundation.Width);
		int OJs3IiEH6Cn = Math.Max(10, SelectedDrawingScale);
		double num3 = 620.0;
		double num4 = 28.0;
		double num5 = 994.0;
		double num6 = 564.0;
		if (!bool_41 || !IsUseRevitTitleBlock || SelectedRevitTitleBlock == null)
		{
			FoundationShopDrawingLayout foundationShopDrawingLayout = new FoundationShopDrawingLayout();
			IWksurF62wP(foundationShopDrawingLayout, selectedFoundation);
			foundationShopDrawingLayout.RDDs5NDbnYB();
			double num7 = Math.Min(num5 / Math.Max(100.0, foundationShopDrawingLayout.Width), num6 / Math.Max(100.0, foundationShopDrawingLayout.Height));
			double num8 = num4 + (num5 - foundationShopDrawingLayout.Width * num7) * 0.5 - foundationShopDrawingLayout.MinX * num7;
			double num9 = num4 + (num6 - foundationShopDrawingLayout.Height * num7) * 0.5 + foundationShopDrawingLayout.MaxY * num7;
			PlanInteractionScale = num7;
			PlanInteractionOriginX = num8;
			PlanInteractionOriginY = num9 - num2 * num7;
			PlanInteractionLengthPx = num * num7;
			PlanInteractionWidthPx = num2 * num7;
			PlanInteractionFlipY = true;
			upZs1YvWJL5(foundationShopDrawingLayout, num7, num8, num9, OJs3IiEH6Cn, ElevationShapes, ElevationLines, ElevationTexts);
			if (ShowSectionCutOverlay && IsSectionCutPickModeActive)
			{
				SZ9s1qxJQeA(selectedFoundation, ElevationShapes, ElevationLines, ElevationTexts, bool_41: false);
			}
			return;
		}
		FoundationShopDrawingLayout foundationShopDrawingLayout2 = JZmsuQ2cedg();
		if (foundationShopDrawingLayout2.Primitives.Count == 0)
		{
			return;
		}
		double num10 = Math.Max(100.0, SelectedRevitTitleBlock.WidthMm) * (double)OJs3IiEH6Cn;
		double num11 = Math.Max(100.0, SelectedRevitTitleBlock.HeightMm) * (double)OJs3IiEH6Cn;
		double num12 = Math.Min(num5 / num10, num6 / num11);
		double num13 = num10 * num12;
		double num14 = num11 * num12;
		double num15 = num4 + (num5 - num13) * 0.5;
		double num16 = num4 + (num6 - num14) * 0.5;
		double num17 = num15 + num13;
		double num18 = num16 + num14;
		TitleBlockCanvasLeftPx = num15;
		TitleBlockCanvasTopPx = num16;
		TitleBlockCanvasRightPx = num17;
		TitleBlockCanvasBottomPx = num18;
		ElevationLines.Add(new PreviewLineItem
		{
			X1 = num15,
			Y1 = num16,
			X2 = num17,
			Y2 = num16,
			Stroke = "#4FC3F7",
			Thickness = 1.6
		});
		ElevationLines.Add(new PreviewLineItem
		{
			X1 = num17,
			Y1 = num16,
			X2 = num17,
			Y2 = num18,
			Stroke = "#4FC3F7",
			Thickness = 1.6
		});
		ElevationLines.Add(new PreviewLineItem
		{
			X1 = num17,
			Y1 = num18,
			X2 = num15,
			Y2 = num18,
			Stroke = "#4FC3F7",
			Thickness = 1.6
		});
		ElevationLines.Add(new PreviewLineItem
		{
			X1 = num15,
			Y1 = num18,
			X2 = num15,
			Y2 = num16,
			Stroke = "#4FC3F7",
			Thickness = 1.6
		});
		double num19 = Math.Max(1.0, SelectedRevitTitleBlock.WidthMm);
		double num20 = Math.Max(1.0, SelectedRevitTitleBlock.HeightMm);
		if (SelectedRevitTitleBlock.PreviewLinesMm == null || SelectedRevitTitleBlock.PreviewLinesMm.Count <= 0)
		{
			if (num19 < num20)
			{
				double num21 = num18 - num14 * 0.145;
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num15,
					Y1 = num21,
					X2 = num17,
					Y2 = num21,
					Stroke = "#334E68",
					Thickness = 1.0
				});
			}
			else
			{
				double num22 = num15 + num13 * 0.835;
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num22,
					Y1 = num16,
					X2 = num22,
					Y2 = num18,
					Stroke = "#334E68",
					Thickness = 1.0
				});
			}
		}
		else
		{
			foreach (var item in SelectedRevitTitleBlock.PreviewLinesMm)
			{
				double x = num15 + item.X1 / num19 * num13;
				double y = num18 - item.Y1 / num20 * num14;
				double x2 = num15 + item.X2 / num19 * num13;
				double y2 = num18 - item.Y2 / num20 * num14;
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = x,
					Y1 = y,
					X2 = x2,
					Y2 = y2,
					Stroke = "#5B7A99",
					Thickness = 0.8
				});
			}
		}
		double num23 = num15 + SelectedRevitTitleBlock.InnerMinXRatio * num13;
		double num24 = num15 + SelectedRevitTitleBlock.InnerMaxXRatio * num13;
		double num25 = num18 - SelectedRevitTitleBlock.InnerMinYRatio * num14;
		double num26 = num18 - SelectedRevitTitleBlock.InnerMaxYRatio * num14;
		string stroke = ((!IsPickingTitleBlockRegion) ? "#00E676" : "#FBBF24");
		double thickness = ((!IsPickingTitleBlockRegion) ? 1.1 : 1.8);
		ElevationLines.Add(new PreviewLineItem
		{
			X1 = num23,
			Y1 = num26,
			X2 = num24,
			Y2 = num26,
			Stroke = stroke,
			Thickness = thickness,
			StrokeDashArray = "5 3"
		});
		ElevationLines.Add(new PreviewLineItem
		{
			X1 = num24,
			Y1 = num26,
			X2 = num24,
			Y2 = num25,
			Stroke = stroke,
			Thickness = thickness,
			StrokeDashArray = "5 3"
		});
		ElevationLines.Add(new PreviewLineItem
		{
			X1 = num24,
			Y1 = num25,
			X2 = num23,
			Y2 = num25,
			Stroke = stroke,
			Thickness = thickness,
			StrokeDashArray = "5 3"
		});
		ElevationLines.Add(new PreviewLineItem
		{
			X1 = num23,
			Y1 = num25,
			X2 = num23,
			Y2 = num26,
			Stroke = stroke,
			Thickness = thickness,
			StrokeDashArray = "5 3"
		});
		ElevationTexts.Add(new PreviewTextItem
		{
			X = num15 + 6.0,
			Y = Math.Max(4.0, num16 - 16.0),
			Text = ((!IsPickingTitleBlockRegion) ? $"KHUNG TÊN: {SelectedRevitTitleBlock.DisplayName} (TL 1:{OJs3IiEH6Cn})" : "ĐANG PICK VÙNG VẼ: Click điểm 1 và điểm 2 bên trong khung tên trên mặt phẳng này..."),
			Color = (IsPickingTitleBlockRegion ? "#FBBF24" : "#38BDF8"),
			FontSize = 10.5,
			FontWeight = "Bold"
		});
		double num27 = Math.Max(40.0, num24 - num23);
		double num28 = Math.Max(40.0, num25 - num26);
		double num29 = Math.Max(100.0, foundationShopDrawingLayout2.Width);
		double num30 = Math.Max(100.0, foundationShopDrawingLayout2.Height);
		double num31 = num12;
		double num32 = num23 + Math.Max(0.0, (num27 - num29 * num31) * 0.5) - foundationShopDrawingLayout2.MinX * num31;
		double num33 = num25 + foundationShopDrawingLayout2.MinY * num31;
		if (ShowShopScheduleTable)
		{
			ElevationTexts.Add(new PreviewTextItem
			{
				X = num15 + 6.0,
				Y = Math.Min(num3 - 34.0, num18 + 20.0),
				Text = "Bảng thống kê thép: xuất CAD gộp 1 bảng cho tất cả móng, dàn ở tờ khung tên cuối",
				Color = "#94A3B8",
				FontSize = 10.0,
				FontWeight = "Normal"
			});
		}
		if (!(num29 * num31 <= num27 + 0.5) || num30 * num31 > num28 + 0.5)
		{
			int okG3IlCCgp4 = bFMs1Evtqmx(num29 / (double)OJs3IiEH6Cn, num30 / (double)OJs3IiEH6Cn, num19 * (SelectedRevitTitleBlock.InnerMaxXRatio - SelectedRevitTitleBlock.InnerMinXRatio), num20 * (SelectedRevitTitleBlock.InnerMaxYRatio - SelectedRevitTitleBlock.InnerMinYRatio), OJs3IiEH6Cn);
			if (AutoFitDrawingScale)
			{
				List<int> list = (from v in AvailableDrawingScales
					where v > OJs3IiEH6Cn
					orderby v
					select v).ToList();
				if (list.Count > 0)
				{
					int num34 = list.FirstOrDefault((int v) => v >= okG3IlCCgp4);
					if (num34 <= 0)
					{
						num34 = list.Last();
					}
					RLWsaQjf8u3 = num34;
					OnPropertyChanged("SelectedDrawingScale");
					Dispatcher.CurrentDispatcher.BeginInvoke((Delegate)new Action(k8JsOvnBgVM), (DispatcherPriority)4, Array.Empty<object>());
				}
			}
			ElevationTexts.Add(new PreviewTextItem
			{
				X = num15 + 6.0,
				Y = Math.Min(num3 - 18.0, num18 + 4.0),
				Text = ((okG3IlCCgp4 <= OJs3IiEH6Cn) ? $"Lưu ý: Nội dung vượt vùng in ở TL 1:{OJs3IiEH6Cn} -> chọn khung tên lớn hơn" : $"Lưu ý: Nội dung vượt vùng in ở TL 1:{OJs3IiEH6Cn} -> nên chọn TL 1:{okG3IlCCgp4} hoặc khung tên lớn hơn"),
				Color = "#F87171",
				FontSize = 10.5,
				FontWeight = "Bold"
			});
		}
		(double, double) tuple = olEs7ZTH39D(selectedFoundation, "PlanBot", bool_41: false);
		PlanInteractionScale = num31;
		PlanInteractionOriginX = num32 + tuple.Item1 * (double)OJs3IiEH6Cn * num31;
		PlanInteractionOriginY = num33 - tuple.Item2 * (double)OJs3IiEH6Cn * num31 - num2 * num31;
		PlanInteractionLengthPx = num * num31;
		PlanInteractionWidthPx = num2 * num31;
		PlanInteractionFlipY = true;
		upZs1YvWJL5(foundationShopDrawingLayout2, num31, num32, num33, OJs3IiEH6Cn, ElevationShapes, ElevationLines, ElevationTexts);
		evms7Jn3uaj(foundationShopDrawingLayout2, num31, num32, num33, OJs3IiEH6Cn);
		if (ShowSectionCutOverlay && IsSectionCutPickModeActive)
		{
			SZ9s1qxJQeA(selectedFoundation, ElevationShapes, ElevationLines, ElevationTexts, bool_41: false);
		}
	}

	private int bFMs1Evtqmx(double double_16, double double_17, double double_18, double double_19, int int_4)
	{
		double num = Math.Max(double_16 / Math.Max(1.0, double_18), double_17 / Math.Max(1.0, double_19));
		double num2 = (double)int_4 * num;
		foreach (int item in (AvailableDrawingScales ?? new List<int>()).OrderBy((int v) => v).ToList())
		{
			if (!((double)item < num2))
			{
				return item;
			}
		}
		return (int)(Math.Ceiling(num2 / 5.0) * 5.0);
	}

	public void zKUs1434mqM(bool bool_41)
	{
		ObservableCollection<PreviewShapeItem> observableCollection = ((!bool_41) ? SectionYShapes : SectionXShapes);
		ObservableCollection<PreviewLineItem> observableCollection2 = (bool_41 ? SectionXLines : SectionYLines);
		ObservableCollection<PreviewTextItem> observableCollection3 = (bool_41 ? SectionXTexts : SectionYTexts);
		observableCollection.Clear();
		observableCollection2.Clear();
		observableCollection3.Clear();
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation != null)
		{
			Y7SsuhtKKXb();
			double num = Math.Max(400.0, selectedFoundation.Length);
			double num2 = Math.Max(400.0, selectedFoundation.Width);
			FoundationStepRegion detectedLeanConcrete = selectedFoundation.DetectedLeanConcrete;
			double num3 = detectedLeanConcrete?.MinXMm ?? (0.0 - Math.Max(0.0, LeanConcreteOffsetMm));
			double num4 = detectedLeanConcrete?.MaxXMm ?? (num + Math.Max(0.0, LeanConcreteOffsetMm));
			double num5 = detectedLeanConcrete?.MinYMm ?? (0.0 - Math.Max(0.0, LeanConcreteOffsetMm));
			double num6 = detectedLeanConcrete?.MaxYMm ?? (num2 + Math.Max(0.0, LeanConcreteOffsetMm));
			double double_ = detectedLeanConcrete?.ThicknessMm ?? Math.Max(50.0, selectedFoundation.LeanConcreteThicknessMm);
			double num7 = Math.Max(80.0, Math.Min(num - 80.0, (selectedFoundation.SectionCutU <= 0.0) ? (num * 0.5) : selectedFoundation.SectionCutU));
			double num8 = Math.Max(80.0, Math.Min(num2 - 80.0, (selectedFoundation.SectionCutV <= 0.0) ? (num2 * 0.5) : selectedFoundation.SectionCutV));
			double num9 = Math.Max(150.0, (selectedFoundation.SectionFarClipX <= 0.0) ? (num2 * 0.55) : selectedFoundation.SectionFarClipX);
			double num10 = Math.Max(150.0, (selectedFoundation.SectionFarClipY <= 0.0) ? (num * 0.55) : selectedFoundation.SectionFarClipY);
			int num11 = Math.Max(10, SelectedDrawingScale);
			double num12 = 2.5 * (double)num11;
			double num13 = 3.8 * (double)num11;
			double num14 = 0.8800000000000001 * (double)num11;
			double num15 = 0.5 * (double)num11;
			double double_2 = 5.0 * num15;
			FoundationShopDrawingLayout foundationShopDrawingLayout = new FoundationShopDrawingLayout();
			string string_ = (bool_41 ? $"MẶT CẮT 1-1 - {selectedFoundation.Mark ?? "M1"} (TL 1:{num11})" : $"MẶT CẮT 2-2 - {selectedFoundation.Mark ?? "M1"} (TL 1:{num11})");
			double num16 = (bool_41 ? num : num2);
			double double_3 = (bool_41 ? Math.Max(100.0, 0.0 - num3) : Math.Max(100.0, 0.0 - num5));
			double num17 = (bool_41 ? Math.Max(100.0, num4 - num) : Math.Max(100.0, num6 - num2));
			kFpsuIpwYd4(foundationShopDrawingLayout, selectedFoundation, 0.0, 0.0, num16, (!bool_41) ? num7 : num8, bool_41 ? num9 : num10, bool_41, string_, double_3, num17, double_, num12, num13, num14, num15, double_2);
			FoundationColumnNeck foundationColumnNeck2 = selectedFoundation.pFan2jjsKRU(IgnoreWallAsColumnNeck).FirstOrDefault();
			if (ShowShopColumnNeck && foundationColumnNeck2 != null)
			{
				double double_4 = num16 + num17 + 1650.0;
				double double_5 = Math.Max(250.0, selectedFoundation.Thickness) * 0.5;
				R5csuyDWWyc(foundationShopDrawingLayout, foundationColumnNeck2, double_4, double_5, num11, num12, num13, num14);
			}
			foundationShopDrawingLayout.RDDs5NDbnYB();
			double num18 = 42.0;
			double num19 = 966.0;
			double num20 = 536.0;
			double num21 = Math.Min(num19 / Math.Max(100.0, foundationShopDrawingLayout.Width), num20 / Math.Max(100.0, foundationShopDrawingLayout.Height));
			double double_6 = num18 + (num19 - foundationShopDrawingLayout.Width * num21) * 0.5 - foundationShopDrawingLayout.MinX * num21;
			double double_7 = num18 + (num20 - foundationShopDrawingLayout.Height * num21) * 0.5 + foundationShopDrawingLayout.MaxY * num21;
			upZs1YvWJL5(foundationShopDrawingLayout, num21, double_6, double_7, num11, observableCollection, observableCollection2, observableCollection3);
		}
	}

	private static (double, double) luAs1o3Y84M(string string_20, double double_16, bool bool_41)
	{
		try
		{
			System.Windows.Media.FormattedText formattedText = new System.Windows.Media.FormattedText(string_20 ?? "", CultureInfo.InvariantCulture, System.Windows.FlowDirection.LeftToRight, (!bool_41) ? LJosKog8pF6 : cUSsKkE2CHp, Math.Max(0.1, double_16), Brushes.White, 1.0);
			return (formattedText.WidthIncludingTrailingWhitespace, formattedText.Height);
		}
		catch
		{
			return ((double)(string_20 ?? "").Length * double_16 * 0.55, double_16 * 1.33);
		}
	}

	private static void DHns1kE7Pm7(ObservableCollection<PreviewTextItem> observableCollection_18, string string_20, double double_16, double double_17, double double_18, int int_4, double double_19, string string_21, bool bool_41)
	{
		if (!string.IsNullOrEmpty(string_20) && observableCollection_18 != null && !double.IsNaN(double_16) && !double.IsNaN(double_17) && !double.IsInfinity(double_16) && !double.IsInfinity(double_17) && double_18 >= 0.35)
		{
			double num = double_18 * 1.38;
			(double, double) tuple = luAs1o3Y84M(string_20, num, bool_41);
			double item = tuple.Item1;
			double item2 = tuple.Item2;
			double num2 = double_19 * Math.PI / 180.0;
			double num3 = Math.Cos(num2);
			double num4 = 0.0 - Math.Sin(num2);
			double num5 = Math.Sin(num2);
			double num6 = Math.Cos(num2);
			double num7;
			if (int_4 == 1)
			{
				num7 = 0.0;
			}
			else
			{
				num7 = ((int_4 != 2) ? (item * 0.5) : ((0.0 - item) * 0.5));
			}
			double num8 = double_16 + num3 * num7 + num5 * num * 0.08;
			double num9 = double_17 + num4 * num7 + num6 * num * 0.08;
			observableCollection_18.Add(new PreviewTextItem
			{
				X = num8 - item * 0.5,
				Y = num9 - item2 * 0.5,
				Text = string_20,
				Color = string_21,
				FontSize = num,
				FontWeight = ((!bool_41) ? "Normal" : "Bold"),
				Rotation = ((Math.Abs(double_19) <= 0.01) ? 0.0 : (0.0 - double_19))
			});
		}
	}

	private static string bV8s1Ahqysw(double double_16, double double_17, double double_18, int int_4)
	{
		int_4 = Math.Max(8, int_4);
		List<string> list = new List<string>(int_4);
		for (int i = 0; i < int_4; i++)
		{
			double num = Math.PI * 2.0 * (double)i / (double)int_4;
			list.Add(FormattableString.Invariant($"{double_16 + double_18 * Math.Cos(num):F2},{double_17 + double_18 * Math.Sin(num):F2}"));
		}
		return string.Join(" ", list);
	}

	private string uGms1F5QgF4(string string_20, bool bool_41, bool bool_42)
	{
		if (string.IsNullOrEmpty(string_20))
		{
			return "#CBD5E1";
		}
		if (!(string_20 == CadLayerConcrete))
		{
			if (string_20 == "HT_ThepCot")
			{
				return "#00B4D8";
			}
			if (!(string_20 == CadLayerRebarMain))
			{
				if (string_20 == CadLayerRebarStirrup)
				{
					return "#FBBF24";
				}
				if (!((string_20 == CadLayerGrid) | bool_41))
				{
					if (string_20 == CadLayerDimension)
					{
						return "#94A3B8";
					}
					if (!((string_20 == CadLayerHidden) | bool_42))
					{
						if (string_20 == CadLayerPile)
						{
							return "#64748B";
						}
						if (string_20 == CadLayerHatch)
						{
							return "#475569";
						}
						if (string_20 == CadLayerTable)
						{
							return "#4ADE80";
						}
						if (!(string_20 == CadLayerText))
						{
							return string_20 switch
							{
								"HT_net thay" => "#E2E8F0", 
								"HT_Name" => "#4ADE80", 
								"HT_Link" => "#94A3B8", 
								_ => "#CBD5E1", 
							};
						}
						return "#E2E8F0";
					}
					return "#78909C";
				}
				return "#64748B";
			}
			return "#FF5252";
		}
		return "#2DD4BF";
	}

	private void upZs1YvWJL5(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, double double_18, int int_4, ObservableCollection<PreviewShapeItem> observableCollection_18, ObservableCollection<PreviewLineItem> observableCollection_19, ObservableCollection<PreviewTextItem> observableCollection_20)
	{
		_003C_003Ec__DisplayClass655_0 CS_0024_003C_003E8__locals46 = new _003C_003Ec__DisplayClass655_0();
		CS_0024_003C_003E8__locals46.qFN3ImmyCoK = double_17;
		CS_0024_003C_003E8__locals46.eVX3Ij5oKxV = double_16;
		CS_0024_003C_003E8__locals46.t4H3INBu7xE = double_18;
		if (foundationShopDrawingLayout_0 == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals46.fav3IcgDyoY = Math.Max(1E-06, (double)int_4 * CS_0024_003C_003E8__locals46.eVX3Ij5oKxV);
		foreach (FoundationShopPrimitive primitive in foundationShopDrawingLayout_0.Primitives)
		{
			string text = uGms1F5QgF4(primitive.Layer, primitive.IsCenterLine, primitive.IsDashed);
			string text2;
			if (primitive.IsCenterLine)
			{
				text2 = "10 3 2 3";
			}
			else
			{
				text2 = ((!primitive.IsDashed) ? null : "5 3");
			}
			switch (primitive.Kind)
			{
			case FoundationShopPrimKind.Leader:
				if (primitive.Points != null && primitive.Points.Count >= 2)
				{
					for (int num2 = 0; num2 < primitive.Points.Count - 1; num2++)
					{
						(double, double) tuple = primitive.Points[num2];
						(double, double) tuple2 = primitive.Points[num2 + 1];
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = CS_0024_003C_003E8__locals46.qH73IM66ZII(tuple.Item1),
							Y1 = CS_0024_003C_003E8__locals46.sKy3I9pAmYo(tuple.Item2),
							X2 = CS_0024_003C_003E8__locals46.qH73IM66ZII(tuple2.Item1),
							Y2 = CS_0024_003C_003E8__locals46.sKy3I9pAmYo(tuple2.Item2),
							Stroke = "#94A3B8",
							Thickness = CS_0024_003C_003E8__locals46.sdB3IxRQyxX(0.9)
						});
					}
					double num3 = CS_0024_003C_003E8__locals46.qH73IM66ZII(primitive.Points[0].X);
					double num4 = CS_0024_003C_003E8__locals46.sKy3I9pAmYo(primitive.Points[0].Y);
					double num5 = 0.9 * CS_0024_003C_003E8__locals46.fav3IcgDyoY;
					observableCollection_19.Add(new PreviewLineItem
					{
						X1 = num3 - num5,
						Y1 = num4 + num5,
						X2 = num3 + num5,
						Y2 = num4 - num5,
						Stroke = "#FBBF24",
						Thickness = CS_0024_003C_003E8__locals46.sdB3IxRQyxX(1.3)
					});
				}
				break;
			case FoundationShopPrimKind.Line:
				observableCollection_19.Add(new PreviewLineItem
				{
					X1 = CS_0024_003C_003E8__locals46.qH73IM66ZII(primitive.X1),
					Y1 = CS_0024_003C_003E8__locals46.sKy3I9pAmYo(primitive.Y1),
					X2 = CS_0024_003C_003E8__locals46.qH73IM66ZII(primitive.X2),
					Y2 = CS_0024_003C_003E8__locals46.sKy3I9pAmYo(primitive.Y2),
					Stroke = text,
					Thickness = CS_0024_003C_003E8__locals46.sdB3IxRQyxX(primitive.StrokeThickness),
					StrokeDashArray = text2
				});
				break;
			case FoundationShopPrimKind.Polyline:
				sHxs1dVSL5O(primitive, (double x) => CS_0024_003C_003E8__locals46.qFN3ImmyCoK + x * CS_0024_003C_003E8__locals46.eVX3Ij5oKxV, (double y) => CS_0024_003C_003E8__locals46.t4H3INBu7xE - y * CS_0024_003C_003E8__locals46.eVX3Ij5oKxV, text, text2, CS_0024_003C_003E8__locals46.sdB3IxRQyxX(primitive.StrokeThickness), observableCollection_19);
				break;
			case FoundationShopPrimKind.Hatch:
				Yfls1pjCZnG(primitive, (double x) => CS_0024_003C_003E8__locals46.qFN3ImmyCoK + x * CS_0024_003C_003E8__locals46.eVX3Ij5oKxV, (double y) => CS_0024_003C_003E8__locals46.t4H3INBu7xE - y * CS_0024_003C_003E8__locals46.eVX3Ij5oKxV, CS_0024_003C_003E8__locals46.fav3IcgDyoY, observableCollection_19);
				break;
			case FoundationShopPrimKind.Circle:
			{
				double num = Math.Max(0.6, primitive.Radius * CS_0024_003C_003E8__locals46.eVX3Ij5oKxV);
				double double_19 = CS_0024_003C_003E8__locals46.qH73IM66ZII(primitive.X1);
				double double_20 = CS_0024_003C_003E8__locals46.sKy3I9pAmYo(primitive.Y1);
				bool flag = primitive.Layer == CadLayerText;
				observableCollection_18.Add(new PreviewShapeItem
				{
					Points = bV8s1Ahqysw(double_19, double_20, num, (num <= 12.0) ? 20 : 40),
					Stroke = ((!flag) ? text : "#FBBF24"),
					Fill = ((primitive.Layer == CadLayerRebarMain) ? text : ((!flag) ? "Transparent" : "#1E293B")),
					StrokeDashArray = ((!primitive.IsDashed) ? null : "4 3"),
					Thickness = CS_0024_003C_003E8__locals46.sdB3IxRQyxX(1.0)
				});
				break;
			}
			case FoundationShopPrimKind.DimLinear:
				sv7s1tuYebK(primitive, (double x) => CS_0024_003C_003E8__locals46.qFN3ImmyCoK + x * CS_0024_003C_003E8__locals46.eVX3Ij5oKxV, (double y) => CS_0024_003C_003E8__locals46.t4H3INBu7xE - y * CS_0024_003C_003E8__locals46.eVX3Ij5oKxV, CS_0024_003C_003E8__locals46.fav3IcgDyoY, observableCollection_19, observableCollection_20);
				break;
			case FoundationShopPrimKind.Block:
				HbPs1zq3KkG(primitive, (double x) => CS_0024_003C_003E8__locals46.qFN3ImmyCoK + x * CS_0024_003C_003E8__locals46.eVX3Ij5oKxV, (double y) => CS_0024_003C_003E8__locals46.t4H3INBu7xE - y * CS_0024_003C_003E8__locals46.eVX3Ij5oKxV, CS_0024_003C_003E8__locals46.eVX3Ij5oKxV, int_4, observableCollection_18, observableCollection_19, observableCollection_20);
				break;
			case FoundationShopPrimKind.Text:
				if (!string.IsNullOrEmpty(primitive.Text))
				{
					string string_;
					if (primitive.Layer == CadLayerRebarMain)
					{
						string_ = "#FF5252";
					}
					else if (primitive.Layer == CadLayerConcrete)
					{
						string_ = "#2DD4BF";
					}
					else
					{
						string_ = ((primitive.Layer == "HT_Name") ? "#4ADE80" : "#F1F5F9");
					}
					bool bool_ = primitive.Layer == "HT_Name" || primitive.TextHeight > 3.0 * (double)int_4;
					DHns1kE7Pm7(observableCollection_20, primitive.Text, CS_0024_003C_003E8__locals46.qH73IM66ZII(primitive.X1), CS_0024_003C_003E8__locals46.sKy3I9pAmYo(primitive.Y1), primitive.TextHeight * CS_0024_003C_003E8__locals46.eVX3Ij5oKxV, primitive.Justify, primitive.RotationDeg, string_, bool_);
				}
				break;
			}
		}
	}

	private static void sHxs1dVSL5O(FoundationShopPrimitive jrdpi3s853Q3Uo9BcAO5_0, Func<double, double> func_0, Func<double, double> func_1, string string_20, string string_21, double double_16, ObservableCollection<PreviewLineItem> observableCollection_18)
	{
		if (jrdpi3s853Q3Uo9BcAO5_0.Points == null || jrdpi3s853Q3Uo9BcAO5_0.Points.Count < 2)
		{
			return;
		}
		int count = jrdpi3s853Q3Uo9BcAO5_0.Points.Count;
		int num = ((!jrdpi3s853Q3Uo9BcAO5_0.Closed) ? (count - 1) : count);
		for (int i = 0; i < num; i++)
		{
			(double, double) tuple = jrdpi3s853Q3Uo9BcAO5_0.Points[i];
			(double, double) tuple2 = jrdpi3s853Q3Uo9BcAO5_0.Points[(i + 1) % count];
			double num2 = 0.0;
			if (jrdpi3s853Q3Uo9BcAO5_0.Bulges != null)
			{
				foreach (var bulge in jrdpi3s853Q3Uo9BcAO5_0.Bulges)
				{
					if (bulge.Index == i)
					{
						num2 = bulge.Bulge;
						break;
					}
				}
			}
			if (Math.Abs(num2) > 0.0001)
			{
				double num3 = tuple2.Item1 - tuple.Item1;
				double num4 = tuple2.Item2 - tuple.Item2;
				double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
				if (num5 > 1E-06)
				{
					double num6 = 4.0 * Math.Atan(num2);
					double num7 = num5 / (2.0 * Math.Sin(Math.Abs(num6) * 0.5));
					double num8 = num7 * Math.Cos(Math.Abs(num6) * 0.5);
					double num9 = (tuple.Item1 + tuple2.Item1) * 0.5;
					double num10 = (tuple.Item2 + tuple2.Item2) * 0.5;
					double num11 = (0.0 - num4) / num5;
					double num12 = num3 / num5;
					double num13 = ((num2 > 0.0 != Math.Abs(num6) < Math.PI) ? (-1.0) : 1.0);
					double num14 = num9 + num13 * num8 * num11;
					double num15 = num10 + num13 * num8 * num12;
					double num16 = Math.Atan2(tuple.Item2 - num15, tuple.Item1 - num14);
					int num17 = Math.Max(4, (int)Math.Ceiling(Math.Abs(num6) / (Math.PI / 24.0)));
					double arg = tuple.Item1;
					double arg2 = tuple.Item2;
					for (int j = 1; j <= num17; j++)
					{
						double num18 = num16 + num6 * (double)j / (double)num17;
						double num19;
						if (j == num17)
						{
							(num19, _) = tuple2;
						}
						else
						{
							num19 = num14 + num7 * Math.Cos(num18);
						}
						double num20 = num19;
						double num21 = ((j != num17) ? (num15 + num7 * Math.Sin(num18)) : tuple2.Item2);
						observableCollection_18.Add(new PreviewLineItem
						{
							X1 = func_0(arg),
							Y1 = func_1(arg2),
							X2 = func_0(num20),
							Y2 = func_1(num21),
							Stroke = string_20,
							Thickness = double_16,
							StrokeDashArray = string_21
						});
						arg = num20;
						arg2 = num21;
					}
					continue;
				}
			}
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = func_0(tuple.Item1),
				Y1 = func_1(tuple.Item2),
				X2 = func_0(tuple2.Item1),
				Y2 = func_1(tuple2.Item2),
				Stroke = string_20,
				Thickness = double_16,
				StrokeDashArray = string_21
			});
		}
	}

	private static void Yfls1pjCZnG(FoundationShopPrimitive jrdpi3s853Q3Uo9BcAO5_0, Func<double, double> func_0, Func<double, double> func_1, double double_16, ObservableCollection<PreviewLineItem> observableCollection_18)
	{
		if (jrdpi3s853Q3Uo9BcAO5_0.Points == null || jrdpi3s853Q3Uo9BcAO5_0.Points.Count < 3)
		{
			return;
		}
		double num = jrdpi3s853Q3Uo9BcAO5_0.Points.Min(((double X, double Y) pt) => func_0(pt.X));
		double num2 = jrdpi3s853Q3Uo9BcAO5_0.Points.Max(((double X, double Y) pt) => func_0(pt.X));
		double num3 = jrdpi3s853Q3Uo9BcAO5_0.Points.Min(((double X, double Y) pt) => func_1(pt.Y));
		double num4 = jrdpi3s853Q3Uo9BcAO5_0.Points.Max(((double X, double Y) pt) => func_1(pt.Y));
		if (!(num2 - num >= 0.5) || !(num4 - num3 >= 0.5))
		{
			return;
		}
		bool flag = (jrdpi3s853Q3Uo9BcAO5_0.HatchPattern ?? "").IndexOf("CONC", StringComparison.OrdinalIgnoreCase) >= 0;
		double num5 = Math.Max(2.0, ((!flag) ? 1.6 : 2.5) * double_16);
		int num6 = 400;
		int num7 = 0;
		double num8 = num + num3 + num5 * 0.5;
		while (num8 < num2 + num4 && num7 < num6)
		{
			double num9 = Math.Max(num, num8 - num4);
			double num10 = Math.Min(num2, num8 - num3);
			if (num10 - num9 >= 0.3)
			{
				observableCollection_18.Add(new PreviewLineItem
				{
					X1 = num9,
					Y1 = num8 - num9,
					X2 = num10,
					Y2 = num8 - num10,
					Stroke = "#475569",
					Thickness = 0.6,
					StrokeDashArray = ((!flag) ? null : "2 3")
				});
			}
			num8 += num5;
			num7++;
		}
	}

	private void sv7s1tuYebK(FoundationShopPrimitive jrdpi3s853Q3Uo9BcAO5_0, Func<double, double> func_0, Func<double, double> func_1, double double_16, ObservableCollection<PreviewLineItem> observableCollection_18, ObservableCollection<PreviewTextItem> observableCollection_19)
	{
		double num = func_0(jrdpi3s853Q3Uo9BcAO5_0.X1);
		double num2 = func_1(jrdpi3s853Q3Uo9BcAO5_0.Y1);
		double num3 = func_0(jrdpi3s853Q3Uo9BcAO5_0.X2);
		double num4 = func_1(jrdpi3s853Q3Uo9BcAO5_0.Y2);
		double num5 = func_0(jrdpi3s853Q3Uo9BcAO5_0.X3);
		double num6 = func_1(jrdpi3s853Q3Uo9BcAO5_0.Y3);
		bool flag;
		double num7 = ((!(flag = Math.Abs(jrdpi3s853Q3Uo9BcAO5_0.Y1 - jrdpi3s853Q3Uo9BcAO5_0.Y2) <= Math.Abs(jrdpi3s853Q3Uo9BcAO5_0.X1 - jrdpi3s853Q3Uo9BcAO5_0.X2))) ? Math.Abs(jrdpi3s853Q3Uo9BcAO5_0.Y2 - jrdpi3s853Q3Uo9BcAO5_0.Y1) : Math.Abs(jrdpi3s853Q3Uo9BcAO5_0.X2 - jrdpi3s853Q3Uo9BcAO5_0.X1));
		if (!(num7 >= 1.0))
		{
			return;
		}
		double num8 = 0.75 * double_16;
		double num9 = 1.0 * double_16;
		double num10 = 2.0 * double_16;
		double num11 = 0.8 * double_16;
		double num12 = Math.Max(0.5, Math.Min(1.0, 0.35 * double_16));
		string string_ = (string.IsNullOrEmpty(jrdpi3s853Q3Uo9BcAO5_0.Text) ? $"{num7:F0}" : jrdpi3s853Q3Uo9BcAO5_0.Text);
		if (!flag)
		{
			double num13 = num5;
			double num14 = Math.Sign(num13 - num);
			if (num14 == 0.0)
			{
				num14 = -1.0;
			}
			double num15 = Math.Sign(num13 - num3);
			if (num15 == 0.0)
			{
				num15 = -1.0;
			}
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num,
				Y1 = num2,
				X2 = num13 + num14 * num9,
				Y2 = num2,
				Stroke = "#94A3B8",
				Thickness = num12
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num3,
				Y1 = num4,
				X2 = num13 + num15 * num9,
				Y2 = num4,
				Stroke = "#94A3B8",
				Thickness = num12
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num13,
				Y1 = num2,
				X2 = num13,
				Y2 = num4,
				Stroke = "#94A3B8",
				Thickness = num12
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num13 - num8,
				Y1 = num2 + num8,
				X2 = num13 + num8,
				Y2 = num2 - num8,
				Stroke = "#FBBF24",
				Thickness = num12 * 1.6
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num13 - num8,
				Y1 = num4 + num8,
				X2 = num13 + num8,
				Y2 = num4 - num8,
				Stroke = "#FBBF24",
				Thickness = num12 * 1.6
			});
			DHns1kE7Pm7(observableCollection_19, string_, num13 - num11 - num10 * 0.5, (num2 + num4) * 0.5, num10, 1, 90.0, "#E2E8F0", bool_41: false);
		}
		else
		{
			double num16 = num6;
			double num17 = Math.Sign(num16 - num2);
			if (num17 == 0.0)
			{
				num17 = 1.0;
			}
			double num18 = Math.Sign(num16 - num4);
			if (num18 == 0.0)
			{
				num18 = 1.0;
			}
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num,
				Y1 = num2,
				X2 = num,
				Y2 = num16 + num17 * num9,
				Stroke = "#94A3B8",
				Thickness = num12
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num3,
				Y1 = num4,
				X2 = num3,
				Y2 = num16 + num18 * num9,
				Stroke = "#94A3B8",
				Thickness = num12
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num,
				Y1 = num16,
				X2 = num3,
				Y2 = num16,
				Stroke = "#94A3B8",
				Thickness = num12
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num - num8,
				Y1 = num16 + num8,
				X2 = num + num8,
				Y2 = num16 - num8,
				Stroke = "#FBBF24",
				Thickness = num12 * 1.6
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num3 - num8,
				Y1 = num16 + num8,
				X2 = num3 + num8,
				Y2 = num16 - num8,
				Stroke = "#FBBF24",
				Thickness = num12 * 1.6
			});
			DHns1kE7Pm7(observableCollection_19, string_, (num + num3) * 0.5, num16 - num11 - num10 * 0.5, num10, 1, 0.0, "#E2E8F0", bool_41: false);
		}
	}

	private void HbPs1zq3KkG(FoundationShopPrimitive jrdpi3s853Q3Uo9BcAO5_0, Func<double, double> func_0, Func<double, double> func_1, double double_16, int int_4, ObservableCollection<PreviewShapeItem> observableCollection_18, ObservableCollection<PreviewLineItem> observableCollection_19, ObservableCollection<PreviewTextItem> observableCollection_20)
	{
		double num = func_0(jrdpi3s853Q3Uo9BcAO5_0.X1);
		double num2 = func_1(jrdpi3s853Q3Uo9BcAO5_0.Y1);
		string text = jrdpi3s853Q3Uo9BcAO5_0.BlockName ?? "";
		double num3 = Math.Max(1E-06, jrdpi3s853Q3Uo9BcAO5_0.BlockScale * double_16);
		double num4 = Math.Max(0.6, Math.Min(1.6, 0.35 * (double)int_4 * double_16));
		if (!text.Equals("HT_block_THEP", StringComparison.OrdinalIgnoreCase))
		{
			if (text.Equals("HT_T2", StringComparison.OrdinalIgnoreCase) || text.Equals("HT_T6", StringComparison.OrdinalIgnoreCase) || text.Equals("HT_T4", StringComparison.OrdinalIgnoreCase) || text.Equals("HT_T8", StringComparison.OrdinalIgnoreCase))
			{
				string string_ = X3ksgGJxQqO("SH3", X3ksgGJxQqO("SH2", "1"));
				string text2 = REGsghhrcME(X3ksgGJxQqO("DK2", X3ksgGJxQqO("DKKC2", X3ksgGJxQqO("DKKC1", ""))));
				double num5 = ((!text.Equals("HT_T6", StringComparison.OrdinalIgnoreCase) && !text.Equals("HT_T8", StringComparison.OrdinalIgnoreCase)) ? (-1.0) : 1.0);
				double num6 = 2.5 * num3;
				double double_17 = num + num5 * num6;
				observableCollection_18.Add(new PreviewShapeItem
				{
					Points = bV8s1Ahqysw(double_17, num2, num6, 20),
					Stroke = "#FBBF24",
					Fill = "#1E293B",
					Thickness = num4
				});
				DHns1kE7Pm7(observableCollection_20, string_, double_17, num2, 2.0 * num3, 1, 0.0, "#FBBF24", bool_41: true);
				if (!string.IsNullOrEmpty(text2))
				{
					bool flag = text2.Length > 9;
					double double_18 = num - num5 * ((!flag) ? 5.0 : 12.0) * num3;
					if (flag)
					{
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num,
							Y1 = num2,
							X2 = num - num5 * 24.0 * num3,
							Y2 = num2,
							Stroke = "#94A3B8",
							Thickness = num4
						});
					}
					DHns1kE7Pm7(observableCollection_20, text2, double_18, num2 - 1.95 * num3, 2.4 * num3 * 0.82, 1, 0.0, "#38BDF8", bool_41: false);
				}
			}
			else if (!text.Equals("HT_block_GRID1", StringComparison.OrdinalIgnoreCase))
			{
				if (!text.Equals("HT_block_CT", StringComparison.OrdinalIgnoreCase))
				{
					if (!text.StartsWith("HT_MC_", StringComparison.OrdinalIgnoreCase))
					{
						double num7 = Math.Max(1.0, 1.5 * num3);
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num - num7,
							Y1 = num2,
							X2 = num + num7,
							Y2 = num2,
							Stroke = "#94A3B8",
							Thickness = 0.6
						});
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num,
							Y1 = num2 - num7,
							X2 = num,
							Y2 = num2 + num7,
							Stroke = "#94A3B8",
							Thickness = 0.6
						});
						return;
					}
					string text3 = X3ksgGJxQqO("DETAIL", "1");
					string text4 = ((!(text3 == "1")) ? "#F59E0B" : "#00E5FF");
					string text5 = text.ToUpperInvariant();
					double num8 = 4.0 * num3;
					double num9 = 1.2 * num3;
					double thickness = Math.Max(1.2, num4 * 1.8);
					if (!text5.StartsWith("HT_MC_N_"))
					{
						double num10 = ((!text5.EndsWith("_B")) ? 1.0 : (-1.0));
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num,
							Y1 = num2,
							X2 = num,
							Y2 = num2 + num10 * 3.0 * num3,
							Stroke = text4,
							Thickness = thickness
						});
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num,
							Y1 = num2,
							X2 = num + num8,
							Y2 = num2,
							Stroke = text4,
							Thickness = num4
						});
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num + num8,
							Y1 = num2,
							X2 = num + num8 - num9,
							Y2 = num2 - num9 * 0.6,
							Stroke = text4,
							Thickness = num4
						});
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num + num8,
							Y1 = num2,
							X2 = num + num8 - num9,
							Y2 = num2 + num9 * 0.6,
							Stroke = text4,
							Thickness = num4
						});
						DHns1kE7Pm7(observableCollection_20, text3, num + 2.064 * num3, num2 - num10 * 2.43 * num3, 2.5 * num3 * 0.82, 1, 0.0, text4, bool_41: true);
					}
					else
					{
						double num11 = ((!text5.EndsWith("_L")) ? (-1.0) : 1.0);
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num,
							Y1 = num2,
							X2 = num + num11 * 3.0 * num3,
							Y2 = num2,
							Stroke = text4,
							Thickness = thickness
						});
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num,
							Y1 = num2,
							X2 = num,
							Y2 = num2 - num8,
							Stroke = text4,
							Thickness = num4
						});
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num,
							Y1 = num2 - num8,
							X2 = num - num9 * 0.6,
							Y2 = num2 - num8 + num9,
							Stroke = text4,
							Thickness = num4
						});
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num,
							Y1 = num2 - num8,
							X2 = num + num9 * 0.6,
							Y2 = num2 - num8 + num9,
							Stroke = text4,
							Thickness = num4
						});
						DHns1kE7Pm7(observableCollection_20, text3, num - num11 * 2.43 * num3, num2 - 2.064 * num3, 2.5 * num3 * 0.82, 1, 0.0, text4, bool_41: true);
					}
				}
				else
				{
					string string_2 = REGsghhrcME(X3ksgGJxQqO("CT", "±0.000"));
					double num12 = 2.4 * num3;
					double num13 = 1.6 * num3;
					observableCollection_18.Add(new PreviewShapeItem
					{
						Points = FormattableString.Invariant($"{num:F2},{num2:F2} {num - num13:F2},{num2 - num12:F2} {num + num13:F2},{num2 - num12:F2}"),
						Stroke = "#38BDF8",
						Fill = "Transparent",
						Thickness = num4
					});
					observableCollection_19.Add(new PreviewLineItem
					{
						X1 = num - num13,
						Y1 = num2 - num12,
						X2 = num + 14.0 * num3,
						Y2 = num2 - num12,
						Stroke = "#38BDF8",
						Thickness = num4
					});
					double num14 = Math.Max(0.1, jrdpi3s853Q3Uo9BcAO5_0.TextHeight * double_16);
					DHns1kE7Pm7(observableCollection_20, string_2, num + num13 + 0.6 * num3, num2 - num12 - 0.7 * num3 - num14 * 0.5, num14, 0, 0.0, "#E2E8F0", bool_41: false);
				}
			}
			else
			{
				string string_3 = X3ksgGJxQqO("GRID", "1");
				double double_19 = 5.0 * num3;
				observableCollection_18.Add(new PreviewShapeItem
				{
					Points = bV8s1Ahqysw(num, num2, double_19, 24),
					Stroke = "#94A3B8",
					Fill = "#0F172A",
					Thickness = num4
				});
				DHns1kE7Pm7(observableCollection_20, string_3, num, num2, 4.0 * num3 * 0.82, 1, 0.0, "#F8FAFC", bool_41: true);
			}
		}
		else
		{
			double double_20 = Math.Max(0.8, 0.5 * num3);
			observableCollection_18.Add(new PreviewShapeItem
			{
				Points = bV8s1Ahqysw(num, num2, double_20, 12),
				Stroke = "#FF5252",
				Fill = "#FF5252",
				Thickness = 0.6
			});
		}
		string X3ksgGJxQqO(object object_6, object object_7)
		{
			if (jrdpi3s853Q3Uo9BcAO5_0.BlockAttrs == null || !jrdpi3s853Q3Uo9BcAO5_0.BlockAttrs.TryGetValue((string)object_6, out var value) || value == null)
			{
				return (string)object_7;
			}
			return value;
		}
	}

	public void rpts7V9orFh(string string_20, double double_16, double double_17, bool bool_41)
	{
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation == null || string.IsNullOrEmpty(string_20))
		{
			return;
		}
		var (num, num2) = Bn4s5hC6ic7(double_16, double_17);
		switch (string_20)
		{
		case "FarY":
		{
			double num4 = num - selectedFoundation.SectionCutU;
			if (!(Math.Abs(num4) <= 20.0))
			{
				selectedFoundation.SectionLookSignY = ((!(num4 < 0.0)) ? 1 : (-1));
				selectedFoundation.SectionFarClipY = Math.Max(150.0, Math.Min(Math.Max(300.0, selectedFoundation.Length), Math.Round(Math.Abs(num4), 0)));
				OnPropertyChanged("SectionFarClipYMm");
				OnPropertyChanged("SectionLookYText");
			}
			break;
		}
		case "CutY":
		case "MC2":
		{
			double sectionCutU = Math.Max(50.0, Math.Min(Math.Max(50.0, selectedFoundation.Length - 50.0), Math.Round(num, 0)));
			selectedFoundation.SectionCutU = sectionCutU;
			OnPropertyChanged("SectionCutUMm");
			OnPropertyChanged("SectionCutYMm");
			break;
		}
		case "CutX":
		case "MC1":
		{
			double sectionCutV = Math.Max(50.0, Math.Min(Math.Max(50.0, selectedFoundation.Width - 50.0), Math.Round(num2, 0)));
			selectedFoundation.SectionCutV = sectionCutV;
			OnPropertyChanged("SectionCutVMm");
			OnPropertyChanged("SectionCutXMm");
			break;
		}
		case "FarX":
		{
			double num3 = num2 - selectedFoundation.SectionCutV;
			if (Math.Abs(num3) > 20.0)
			{
				selectedFoundation.SectionLookSignX = ((!(num3 < 0.0)) ? 1 : (-1));
				selectedFoundation.SectionFarClipX = Math.Max(150.0, Math.Min(Math.Max(300.0, selectedFoundation.Width), Math.Round(Math.Abs(num3), 0)));
				OnPropertyChanged("SectionFarClipXMm");
				OnPropertyChanged("SectionLookXText");
			}
			break;
		}
		}
		if (!bool_41)
		{
			nojs1gUeyiq();
			ASHsaMlpxZl?.Invoke();
		}
		else
		{
			k8JsOvnBgVM();
		}
	}

	private void dRys7nZVOVh()
	{
		t2Es7Mv5OTq(IsExportAllFoundations);
	}

	public void SOjs7sWCTxA()
	{
		string oJgsKFQ56n = OJgsKFQ56n5;
		AvailableDraftingViewTemplates.Clear();
		AvailableDraftingViewTemplates.Add("<Không gán>");
		if (QsjsELA8JSh == null)
		{
			return;
		}
		try
		{
			foreach (string item in (from Autodesk.Revit.DB.View v in new FilteredElementCollector(QsjsELA8JSh).OfClass(typeof(Autodesk.Revit.DB.View))
				where v.IsTemplate && (v.ViewType == ViewType.DraftingView || v.ViewType == ViewType.Detail || v.ViewType == ViewType.Section)
				select v.Name into n
				where !string.IsNullOrWhiteSpace(n)
				select n).Distinct().OrderBy((string n) => n, StringComparer.CurrentCultureIgnoreCase).ToList())
			{
				AvailableDraftingViewTemplates.Add(item);
			}
		}
		catch
		{
		}
		SelectedDraftingViewTemplate = (AvailableDraftingViewTemplates.Contains(oJgsKFQ56n) ? oJgsKFQ56n : "<Không gán>");
	}

	private static ElementId S7Ns7HNTLk0(Document document_1, string string_20)
	{
		if (document_1 == null || string.IsNullOrWhiteSpace(string_20) || string_20 == "<Không gán>")
		{
			return ElementId.InvalidElementId;
		}
		try
		{
			Autodesk.Revit.DB.View view = new FilteredElementCollector(document_1).OfClass(typeof(Autodesk.Revit.DB.View)).Cast<Autodesk.Revit.DB.View>().FirstOrDefault((Autodesk.Revit.DB.View v) => v.IsTemplate && string.Equals(v.Name, string_20, StringComparison.OrdinalIgnoreCase));
			return (view == null) ? ElementId.InvalidElementId : view.Id;
		}
		catch
		{
			return ElementId.InvalidElementId;
		}
	}

	public void vlis7U4kmgi(bool bool_41)
	{
		try
		{
			List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> list = Njss12xXlMh();
			if (list.Count == 0)
			{
				list = HgYs7xKYXui();
			}
			List<RebarScheduleRowItem> list2 = new List<RebarScheduleRowItem>();
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb("", QsjsELA8JSh, "FOUNDATION");
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (var item2 in list)
			{
				if (item2.Item3 == null || item2.Item3.Count == 0)
				{
					continue;
				}
				string text = ShopDrawingNamingHelper.WOFsN9rLANE(item2.Item1?.Mark, "M1");
				hashSet.Add(text);
				List<RebarScheduleRowItem> list3 = new List<RebarScheduleRowItem>();
				foreach (FoundationBarScheduleItem item3 in item2.Item3)
				{
					if (item3 != null)
					{
						string text2;
						if (string.IsNullOrWhiteSpace(item3.ShapeBlockName))
						{
							if (!(item3.LegAMm > 1.0) && !(item3.LegCMm > 1.0))
							{
								text2 = "HT_01";
							}
							else
							{
								text2 = ((item3.LegCMm > 1.0) ? "HT_04" : "HT_02");
							}
						}
						else
						{
							text2 = item3.ShapeBlockName.Trim().ToUpperInvariant();
						}
						double num = 0.0;
						double l2Mm = 0.0;
						double l3Mm = 0.0;
						string gocText = "";
						switch (text2)
						{
						case "HT_02":
							num = item3.LegAMm;
							l2Mm = item3.BodyBMm;
							break;
						case "HT_01":
							num = item3.BodyBMm;
							break;
						case "HT_22":
							num = item3.BodyBMm;
							l2Mm = item3.LegAMm;
							gocText = ((item3.LegCMm <= 0.0) ? "" : $"{Math.Round(item3.LegCMm):0}");
							break;
						default:
							num = item3.LegAMm;
							l2Mm = item3.BodyBMm;
							l3Mm = item3.LegCMm;
							break;
						}
						string text3 = item3.LayerGroup ?? "Móng";
						string text4 = item3.BarNumber.ToString();
						RebarScheduleRowItem item = new RebarScheduleRowItem
						{
							IsLoading = false,
							CompName = text,
							StoryName = text3,
							OriginBarMark = text4,
							OriginKey = ShopDomainSyncService.jDOsNQmQaB8(text, text3, text4),
							BarMark = text4,
							ShapeCode = text2,
							DiaMm = (int)Math.Round(PKSsuwNkxuE(item3.Diameter)),
							LengthMm = item3.CutLengthMm,
							NumComps = Math.Max(1, item3.FoundationCount),
							CountPerComp = Math.Max(1, item3.CountPerFoundation),
							L1Mm = num,
							L2Mm = l2Mm,
							L3Mm = l3Mm,
							GocText = gocText,
							IsSelected = true
						};
						list2.Add(item);
						list3.Add(item);
					}
				}
				if (list3.Count > 0)
				{
					ShopDomainSyncService.mSEsN7Lfwu8(shopDomainSyncState, text, text, list3[0].StoryName ?? "Móng", Math.Max(1, list3[0].NumComps), list3);
				}
			}
			List<RebarScheduleRowItem> list4 = ShopDomainSyncService.bxwsNOIqdXy(shopDomainSyncState, hashSet);
			if (list4.Count > 0)
			{
				list2.AddRange(list4);
			}
			ShopDomainSyncService.AG6sN0MK9ei(list2, shopDomainSyncState.ScheduleOverrides);
			foreach (RebarScheduleRowItem item4 in list2)
			{
				if (item4 != null)
				{
					item4.IsLoading = false;
				}
			}
			ShopDomainSyncService.txQsNhpcOuh("", QsjsELA8JSh, shopDomainSyncState);
			FoundationScheduleManagerVM.Y4gsTtxB1Hs(list2, "BẢNG THỐNG KÊ CỐT THÉP MÓNG", "TỔNG CỘNG KHỐI LƯỢNG THÉP MÓNG", "ThongKeThepMong_2D.xlsx");
			if (bool_41 && list2.Count == 0)
			{
				System.Windows.MessageBox.Show("Chưa có dữ liệu cốt thép móng 2D để thống kê.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			if (bool_41)
			{
				System.Windows.MessageBox.Show("Lỗi khi nạp bảng thống kê thép móng:\n" + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void AELs7LC3bDQ(Window window_0, ScheduleExportRequest scheduleExportRequest_0)
	{
		if (scheduleExportRequest_0 == null || auXsECPNfJZ == null || Oa6sEiJ3vmY == null)
		{
			return;
		}
		if ((scheduleExportRequest_0.Rows == null || scheduleExportRequest_0.Rows.Count == 0) && eNesKtxgMtN != null)
		{
			vlis7U4kmgi(bool_41: false);
			scheduleExportRequest_0.Rows = eNesKtxgMtN.AllRows.ToList();
			if (scheduleExportRequest_0.CheckedComponentNames == null || scheduleExportRequest_0.CheckedComponentNames.Count == 0)
			{
				scheduleExportRequest_0.CheckedComponentNames = (from c in eNesKtxgMtN.ComponentExportItems
					where c != null && c.IsChecked && !string.IsNullOrWhiteSpace(c.CompName)
					select c.CompName).ToList();
			}
		}
		if (scheduleExportRequest_0.Rows != null && scheduleExportRequest_0.Rows.Any((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow && !r.IsSubtotalRow && r.IsSelected))
		{
			TitleBlockMetrics D1h3IGiPsSW = SelectedRevitTitleBlock;
			int QEE3IhUYDOg = Math.Max(10, SelectedDrawingScale);
			string fJ53IwKaFST = SelectedDraftingViewTemplate;
			auXsECPNfJZ.pYdH7eG91JX((UIApplication app) =>
			{
				UIDocument activeUIDocument = app.ActiveUIDocument;
				Document document = activeUIDocument?.Document;
				if (document != null)
				{
					ShopDomainSyncState syncState = ShopDomainSyncService.yZXsNGAEnrb("", document, "FOUNDATION");
					ElementId elementId = ElementId.InvalidElementId;
					if (scheduleExportRequest_0.PlaceOnSheet)
					{
						elementId = ((D1h3IGiPsSW != null && D1h3IGiPsSW.SymbolId != ElementId.InvalidElementId) ? D1h3IGiPsSW.SymbolId : new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().FirstElementId());
						if (elementId == null || elementId == ElementId.InvalidElementId)
						{
							System.Windows.MessageBox.Show("Không tìm thấy Khung tên Revit hợp lệ để dàn Bảng Thống Kê.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
							return;
						}
					}
					double num = Math.Max(200.0, D1h3IGiPsSW?.WidthMm ?? 420.0);
					double num2 = Math.Max(150.0, D1h3IGiPsSW?.HeightMm ?? 297.0);
					double num3 = D1h3IGiPsSW?.InnerMinXRatio ?? 0.045;
					double num4 = D1h3IGiPsSW?.InnerMinYRatio ?? 0.145;
					double num5 = D1h3IGiPsSW?.InnerMaxXRatio ?? 0.835;
					double num6 = D1h3IGiPsSW?.InnerMaxYRatio ?? 0.955;
					DraftingExportResult draftingExportResult = RebarSchedule2DExporter.YuXscb2eEVu(new ShopDrawingContext
					{
						Doc = document,
						UiDoc = activeUIDocument,
						Domain = "FOUNDATION",
						ConfigFolderPath = "",
						SyncState = syncState,
						FrameScale = QEE3IhUYDOg,
						PaperInnerWidthMm = Math.Max(200.0, num * (num5 - num3)),
						PaperInnerHeightMm = Math.Max(150.0, num2 * (num6 - num4)),
						PaperPadLeftMm = num * num3,
						PaperPadBottomMm = num2 * num4,
						TitleBlockSymbolId = ((!scheduleExportRequest_0.PlaceOnSheet) ? ElementId.InvalidElementId : elementId),
						ViewTemplateId = S7Ns7HNTLk0(document, fJ53IwKaFST),
						ResolveComponentMark = (string cn) => ShopDrawingNamingHelper.WOFsN9rLANE(cn, "M1"),
						ResolveComponentKey = (string cn) => ShopDrawingNamingHelper.WOFsN9rLANE(cn, "M1"),
						OpenResultView = true
					}, scheduleExportRequest_0);
					JKZs51hkjrY();
					string text = ((draftingExportResult.ReportLines.Count <= 0) ? "Không xuất được bảng thống kê 2D nào." : ($"Đã xuất/cập nhật {draftingExportResult.ReportLines.Count} bảng thống kê thép móng ({draftingExportResult.TotalElements} đối tượng):\n• " + string.Join("\n• ", draftingExportResult.ReportLines)));
					if (draftingExportResult.Warnings.Count > 0)
					{
						text = text + "\n\nLưu ý:\n• " + string.Join("\n• ", draftingExportResult.Warnings);
					}
					System.Windows.MessageBox.Show(text, "Xuất Thống Kê Thép Móng 2D", MessageBoxButton.OK, (draftingExportResult.Warnings.Count <= 0) ? MessageBoxImage.Asterisk : MessageBoxImage.Exclamation);
				}
			});
			Oa6sEiJ3vmY.Raise();
		}
		else
		{
			System.Windows.MessageBox.Show("Chưa có dữ liệu dòng thép nào được chọn để xuất Bảng Thống Kê 2D Móng.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void Lybs7Cm8x9T()
	{
		vlis7U4kmgi(bool_41: true);
		IsScheduleManagerMode = true;
	}

	internal (ViewDrafting?, List<ViewSheet>, List<string>) N9Qs7iC6u8M(UIApplication uiapplication_0, bool bool_41, bool bool_42)
	{
		List<string> list = new List<string>();
		List<ViewSheet> item = new List<ViewSheet>();
		int int_;
		FoundationItemModel selectedFoundation;
		FoundationShopDrawingLayout foundationShopDrawingLayout;
		object obj;
		if (uiapplication_0?.ActiveUIDocument?.Document != null)
		{
			int_ = Math.Max(10, SelectedDrawingScale);
			if (!bool_41)
			{
				List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> list2 = ((!bool_42) ? HgYs7xKYXui() : Njss12xXlMh(true));
				if (list2.Count != 0)
				{
					TitleBlockMetrics selectedRevitTitleBlock = SelectedRevitTitleBlock;
					FoundationSheetOption selectedSheetOption = SelectedSheetOption;
					ElementId elementId_ = ((selectedSheetOption != null && !selectedSheetOption.IsCreateNew && selectedSheetOption.SheetId != ElementId.InvalidElementId) ? selectedSheetOption.SheetId : ElementId.InvalidElementId);
					item = nvVs79KDbnY(uiapplication_0, list2, selectedRevitTitleBlock, elementId_, int_, IsAutoExportScheduleWithDrawing && ShowShopScheduleTable, SelectedDraftingViewTemplate, bool_42: true, list);
					return (null, item, list);
				}
				string item2 = ((bool_42 && qbhsOl3BCtV().Count == 0) ? "Khong co mong nao duoc tich chon de xuat ban ve Drafting." : "Chua co du lieu mong de xuat ban ve Drafting.");
				list.Add(item2);
				return (null, item, list);
			}
			selectedFoundation = SelectedFoundation;
			if (selectedFoundation != null)
			{
				Y7SsuhtKKXb();
				foundationShopDrawingLayout = JZmsuQ2cedg();
				if (foundationShopDrawingLayout == null || foundationShopDrawingLayout.Primitives.Count == 0)
				{
					list.Add("Chua co du lieu hinh hoc ban ve trien khai mong.");
					return (null, item, list);
				}
				ObservableCollection<FoundationBarScheduleItem> shopScheduleRows = ShopScheduleRows;
				if (shopScheduleRows != null)
				{
					obj = shopScheduleRows.ToList();
					if (obj != null)
					{
						goto IL_012d;
					}
				}
				else
				{
					obj = null;
				}
				obj = new List<FoundationBarScheduleItem>();
				goto IL_012d;
			}
			list.Add("Chua co mong nao duoc chon de tao Drafting View.");
			return (null, item, list);
		}
		list.Add("Khong tim thay Document Revit dang mo.");
		return (null, item, list);
		IL_012d:
		List<FoundationBarScheduleItem> list3 = (List<FoundationBarScheduleItem>)obj;
		bool bool_43 = IsAutoExportScheduleWithDrawing && ShowShopScheduleTable && list3.Count > 0;
		string string_ = ((!string.IsNullOrWhiteSpace(selectedFoundation.Mark)) ? selectedFoundation.Mark.Trim() : "M1");
		return (rHLs7l4nhER(uiapplication_0, foundationShopDrawingLayout, list3, int_, bool_43, string_, SelectedDraftingViewTemplate, bool_42: true, list), item, list);
	}

	private void ejcs7ePcVoc()
	{
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation == null || auXsECPNfJZ == null || Oa6sEiJ3vmY == null)
		{
			return;
		}
		int nHS3I22idds = Math.Max(10, SelectedDrawingScale);
		Y7SsuhtKKXb();
		FoundationShopDrawingLayout rE83IXIYICq = JZmsuQ2cedg();
		if (rE83IXIYICq == null || rE83IXIYICq.Primitives.Count == 0)
		{
			System.Windows.MessageBox.Show("Chưa có dữ liệu hình học bản vẽ triển khai móng.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		ObservableCollection<FoundationBarScheduleItem> shopScheduleRows = ShopScheduleRows;
		object obj;
		if (shopScheduleRows != null)
		{
			obj = shopScheduleRows.ToList();
			if (obj != null)
			{
				goto IL_0083;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<FoundationBarScheduleItem>();
		goto IL_0083;
		IL_0083:
		List<FoundationBarScheduleItem> g7K3I0Mkf3h = (List<FoundationBarScheduleItem>)obj;
		bool CCq3IfCSAvH = IsAutoExportScheduleWithDrawing && ShowShopScheduleTable && g7K3I0Mkf3h.Count > 0;
		string a3i3IIoWysI = ((!string.IsNullOrWhiteSpace(selectedFoundation.Mark)) ? selectedFoundation.Mark.Trim() : "M1");
		string bOW3Iya2tHC = SelectedDraftingViewTemplate;
		auXsECPNfJZ.pYdH7eG91JX((UIApplication app) =>
		{
			List<string> list_ = new List<string>();
			rHLs7l4nhER(app, rE83IXIYICq, g7K3I0Mkf3h, nHS3I22idds, CCq3IfCSAvH, a3i3IIoWysI, bOW3Iya2tHC, bool_42: false, list_);
		});
		Oa6sEiJ3vmY.Raise();
	}

	private ViewDrafting? rHLs7l4nhER(UIApplication uiapplication_0, FoundationShopDrawingLayout foundationShopDrawingLayout_0, List<FoundationBarScheduleItem> list_7, int int_4, bool bool_41, string string_20, string string_21, bool bool_42, List<string> list_8)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			DrawingScene tmcTvYsmzVDt6gxiuBxi_ = ToDraftScene(foundationShopDrawingLayout_0, int_4);
			if (bool_41)
			{
				double double_ = foundationShopDrawingLayout_0.MaxX + 20.0 * (double)int_4;
				double maxY = foundationShopDrawingLayout_0.MaxY;
				e9ns7caVUDo(tmcTvYsmzVDt6gxiuBxi_, new List<(string, List<FoundationBarScheduleItem>)> { (string_20, list_7) }, double_, maxY, int_4);
			}
			string I5L3I5euNod = ShopDrawingNamingHelper.WOFsN9rLANE(string_20, "M1");
			string lQP3IuR6ceT = ShopDrawingNamingHelper.iV3sNxxpYwV("FOUNDATION", I5L3I5euNod);
			List<string> BRx3I1V9nBa = ShopDrawingNamingHelper.NAfsNcgt2Ur("FOUNDATION", I5L3I5euNod);
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb("", document, "FOUNDATION");
			if (shopDomainSyncState.RevitSheets == null)
			{
				shopDomainSyncState.RevitSheets = new List<ShopSheetBindingRecord>();
			}
			if (shopDomainSyncState.ExportedComponentNames == null)
			{
				shopDomainSyncState.ExportedComponentNames = new List<string>();
			}
			ShopSheetBindingRecord shopSheetBindingRecord = shopDomainSyncState.RevitSheets.FirstOrDefault((ShopSheetBindingRecord b) =>
			{
				if (b == null || b.IsScheduleSheet)
				{
					return false;
				}
				return string.Equals(b.ScheduleComponentKey, I5L3I5euNod, StringComparison.OrdinalIgnoreCase) || (b.Slots != null && b.Slots.Any((ShopSlotBindingRecord s) => s != null && string.Equals(s.ComponentKey, I5L3I5euNod, StringComparison.OrdinalIgnoreCase))) || string.Equals(b.LastAutoViewName, lQP3IuR6ceT, StringComparison.OrdinalIgnoreCase) || BRx3I1V9nBa.Any((string ln) => string.Equals(b.ViewName, ln, StringComparison.OrdinalIgnoreCase));
			});
			object obj;
			if (!string.IsNullOrWhiteSpace(shopSheetBindingRecord?.LastAutoViewName))
			{
				obj = shopSheetBindingRecord.LastAutoViewName;
			}
			else
			{
				if (shopSheetBindingRecord != null)
				{
					obj = shopSheetBindingRecord.ViewName;
					if (obj != null)
					{
						goto IL_00df;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
			}
			goto IL_00df;
			IL_02b8:
			ShopSheetBindingRecord shopSheetBindingRecord2;
			object obj2;
			shopSheetBindingRecord2.ViewportUniqueId = (string)obj2;
			DraftingSheetResult draftingSheetResult2;
			object obj3;
			if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
			{
				if (shopSheetBindingRecord != null)
				{
					obj3 = shopSheetBindingRecord.SheetNumber;
					if (obj3 != null)
					{
						goto IL_02de;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "";
			}
			else
			{
				obj3 = draftingSheetResult2.Sheet.SheetNumber ?? "";
			}
			goto IL_02de;
			IL_00df:
			string string_22 = (string)obj;
			RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(document, int_4);
			revitDraftingRenderer.T4ysjDrZVID();
			draftingSheetResult2 = revitDraftingRenderer.awlsjwRqBZK(elementId_0: S7Ns7HNTLk0(document, string_21), drawingScene_0: tmcTvYsmzVDt6gxiuBxi_, string_0: lQP3IuR6ceT, string_1: shopSheetBindingRecord?.ViewUniqueId, bool_0: true, string_2: string_22, bool_1: true, ienumerable_0: BRx3I1V9nBa);
			ViewDrafting viewDrafting = draftingSheetResult2?.View;
			if (draftingSheetResult2 == null)
			{
				goto IL_0139;
			}
			shopSheetBindingRecord2 = new ShopSheetBindingRecord
			{
				Domain = "FOUNDATION",
				IsPerComponentView = true,
				IsScheduleSheet = false,
				ScheduleScope = "NONE",
				ScheduleComponentKey = I5L3I5euNod,
				ScheduleComponentName = I5L3I5euNod,
				LastAutoViewName = lQP3IuR6ceT,
				PageOrder = 0,
				ViewName = ((viewDrafting != null && viewDrafting.IsValidObject) ? viewDrafting.Name : lQP3IuR6ceT),
				ViewUniqueId = (draftingSheetResult2.ViewUniqueId ?? "")
			};
			object obj4;
			if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
			{
				if (shopSheetBindingRecord != null)
				{
					obj4 = shopSheetBindingRecord.SheetUniqueId;
					if (obj4 != null)
					{
						goto IL_029a;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = "";
			}
			else
			{
				obj4 = draftingSheetResult2.Sheet.UniqueId;
			}
			goto IL_029a;
			IL_0304:
			object obj5;
			shopSheetBindingRecord2.SheetName = (string)obj5;
			shopSheetBindingRecord2.FrameScale = int_4;
			shopSheetBindingRecord2.Slots = new List<ShopSlotBindingRecord>
			{
				new ShopSlotBindingRecord
				{
					ComponentKey = I5L3I5euNod,
					BaseComponentName = I5L3I5euNod,
					OwnerKey = I5L3I5euNod,
					FrameScale = int_4
				}
			};
			ShopSheetBindingRecord item = shopSheetBindingRecord2;
			if (shopSheetBindingRecord != null)
			{
				shopDomainSyncState.RevitSheets.Remove(shopSheetBindingRecord);
			}
			shopDomainSyncState.RevitSheets.Add(item);
			if (!shopDomainSyncState.ExportedComponentNames.Any((string x) => string.Equals(x, I5L3I5euNod, StringComparison.OrdinalIgnoreCase)))
			{
				shopDomainSyncState.ExportedComponentNames.Add(I5L3I5euNod);
			}
			ShopDrawingNamingHelper.OM3sNJCH1DH(document, shopDomainSyncState, "FOUNDATION", new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { { I5L3I5euNod, I5L3I5euNod } });
			ShopDomainSyncService.txQsNhpcOuh("", document, shopDomainSyncState);
			goto IL_0139;
			IL_02de:
			shopSheetBindingRecord2.SheetNumber = (string)obj3;
			if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
			{
				if (shopSheetBindingRecord != null)
				{
					obj5 = shopSheetBindingRecord.SheetName;
					if (obj5 != null)
					{
						goto IL_0304;
					}
				}
				else
				{
					obj5 = null;
				}
				obj5 = "";
			}
			else
			{
				obj5 = draftingSheetResult2.Sheet.Name ?? "";
			}
			goto IL_0304;
			IL_0139:
			if (viewDrafting != null)
			{
				try
				{
					activeUIDocument.ActiveView = viewDrafting;
				}
				catch
				{
				}
			}
			if (eNesKtxgMtN != null)
			{
				vlis7U4kmgi(bool_41: false);
			}
			return viewDrafting;
			IL_029a:
			shopSheetBindingRecord2.SheetUniqueId = (string)obj4;
			if (!string.IsNullOrWhiteSpace(draftingSheetResult2.ViewportUniqueId))
			{
				obj2 = draftingSheetResult2.ViewportUniqueId;
			}
			else
			{
				if (shopSheetBindingRecord != null)
				{
					obj2 = shopSheetBindingRecord.ViewportUniqueId;
					if (obj2 != null)
					{
						goto IL_02b8;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = "";
			}
			goto IL_02b8;
		}
		catch (Exception ex)
		{
			if (!bool_42)
			{
				System.Windows.MessageBox.Show("Lỗi tạo Drafting View móng: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			else
			{
				list_8?.Add("Loi tao Drafting View mong: " + ex.Message);
			}
			return null;
		}
	}

	private void t2Es7Mv5OTq(bool bool_41)
	{
		if (auXsECPNfJZ == null || Oa6sEiJ3vmY == null)
		{
			return;
		}
		int YVL3I4l0FL7 = Math.Max(10, SelectedDrawingScale);
		List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> SBG3Ia0IWEV = (bool_41 ? Njss12xXlMh(true) : HgYs7xKYXui());
		if (SBG3Ia0IWEV.Count == 0)
		{
			System.Windows.MessageBox.Show(((bool_41 || IsExportAllFoundations) && qbhsOl3BCtV().Count == 0) ? "Vui lòng tích chọn ít nhất một móng để xuất bản vẽ Drafting." : "Chưa có dữ liệu móng để xuất bản vẽ Drafting.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		TitleBlockMetrics Khc3IKxc1Hq = SelectedRevitTitleBlock;
		FoundationSheetOption selectedSheetOption = SelectedSheetOption;
		ElementId zNr3IE1ZqE6 = ((selectedSheetOption != null && !selectedSheetOption.IsCreateNew && selectedSheetOption.SheetId != ElementId.InvalidElementId) ? selectedSheetOption.SheetId : ElementId.InvalidElementId);
		bool G3I3IoGExtk = IsAutoExportScheduleWithDrawing && ShowShopScheduleTable;
		string T8t3IkV59in = SelectedDraftingViewTemplate;
		auXsECPNfJZ.pYdH7eG91JX((UIApplication app) =>
		{
			List<string> list_ = new List<string>();
			nvVs79KDbnY(app, SBG3Ia0IWEV, Khc3IKxc1Hq, zNr3IE1ZqE6, YVL3I4l0FL7, G3I3IoGExtk, T8t3IkV59in, bool_42: false, list_);
		});
		Oa6sEiJ3vmY.Raise();
	}

	private List<ViewSheet> nvVs79KDbnY(UIApplication uiapplication_0, List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> list_7, TitleBlockMetrics titleBlockMetrics_1, ElementId elementId_0, int int_4, bool bool_41, string string_20, bool bool_42, List<string> list_8)
	{
		List<ViewSheet> aYn3IFYp6dD = new List<ViewSheet>();
		HashSet<long> opI3IATN3So = new HashSet<long>();
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			Document lR33IYQVjZJ = activeUIDocument.Document;
			ViewSheet viewSheet_ = null;
			ElementId elementId_1 = ((titleBlockMetrics_1 != null && titleBlockMetrics_1.SymbolId != ElementId.InvalidElementId) ? titleBlockMetrics_1.SymbolId : new FilteredElementCollector(lR33IYQVjZJ).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().FirstElementId());
			double num = Math.Max(100.0, titleBlockMetrics_1?.WidthMm ?? 420.0) * (double)int_4;
			double num2 = Math.Max(100.0, titleBlockMetrics_1?.HeightMm ?? 297.0) * (double)int_4;
			double num3 = titleBlockMetrics_1?.InnerMinXRatio ?? 0.045;
			double num4 = titleBlockMetrics_1?.InnerMinYRatio ?? 0.145;
			double num5 = titleBlockMetrics_1?.InnerMaxXRatio ?? 0.835;
			double num6 = titleBlockMetrics_1?.InnerMaxYRatio ?? 0.955;
			double num7 = num * num3;
			double num8 = num2 * num4;
			double num9 = num * num5;
			double num10 = num2 * num6;
			double num11 = Math.Max(100.0, num9 - num7);
			double double_ = Math.Max(100.0, num10 - num8);
			RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(lR33IYQVjZJ, int_4);
			revitDraftingRenderer.T4ysjDrZVID();
			ElementId elementId_2 = S7Ns7HNTLk0(lR33IYQVjZJ, string_20);
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb("", lR33IYQVjZJ, "FOUNDATION");
			if (shopDomainSyncState.RevitSheets == null)
			{
				shopDomainSyncState.RevitSheets = new List<ShopSheetBindingRecord>();
			}
			if (shopDomainSyncState.ExportedComponentNames == null)
			{
				shopDomainSyncState.ExportedComponentNames = new List<string>();
			}
			List<DraftingViewRenamePlan> list = new List<DraftingViewRenamePlan>();
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < list_7.Count; i++)
			{
				(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>) tuple = list_7[i];
				string string_21 = ((!string.IsNullOrWhiteSpace(tuple.Item1?.Mark)) ? tuple.Item1.Mark.Trim() : $"M{i + 1}");
				string NXw3yV6BcHo = ShopDrawingNamingHelper.WOFsN9rLANE(string_21, $"M{i + 1}");
				FoundationShopDrawingLayout item = tuple.Item2;
				if (item == null || item.Primitives.Count == 0)
				{
					continue;
				}
				item.RDDs5NDbnYB();
				double dx = num7 + Math.Max(0.0, (num11 - item.Width) * 0.5) - item.MinX;
				double dy = num8 - item.MinY;
				DrawingScene tmcTvYsmzVDt6gxiuBxi_ = ToDraftScene(item, int_4, dx, dy);
				string sfs3ynaPJGL = ShopDrawingNamingHelper.iV3sNxxpYwV("FOUNDATION", NXw3yV6BcHo);
				List<string> v5q3ysZDYWY = ShopDrawingNamingHelper.NAfsNcgt2Ur("FOUNDATION", NXw3yV6BcHo);
				ShopSheetBindingRecord shopSheetBindingRecord = shopDomainSyncState.RevitSheets.FirstOrDefault((ShopSheetBindingRecord b) =>
				{
					if (b == null || b.IsScheduleSheet)
					{
						return false;
					}
					return string.Equals(b.ScheduleComponentKey, NXw3yV6BcHo, StringComparison.OrdinalIgnoreCase) || (b.Slots != null && b.Slots.Any((ShopSlotBindingRecord s) => s != null && string.Equals(s.ComponentKey, NXw3yV6BcHo, StringComparison.OrdinalIgnoreCase))) || string.Equals(b.LastAutoViewName, sfs3ynaPJGL, StringComparison.OrdinalIgnoreCase) || v5q3ysZDYWY.Any((string ln) => string.Equals(b.ViewName, ln, StringComparison.OrdinalIgnoreCase));
				});
				object obj;
				if (!string.IsNullOrWhiteSpace(shopSheetBindingRecord?.LastAutoViewName))
				{
					obj = shopSheetBindingRecord.LastAutoViewName;
				}
				else
				{
					if (shopSheetBindingRecord != null)
					{
						obj = shopSheetBindingRecord.ViewName;
						if (obj != null)
						{
							goto IL_03c5;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
				}
				goto IL_03c5;
				IL_03c5:
				string text = (string)obj;
				ViewSheet viewSheet_2 = ((i == 0 && list_7.Count == 1 && elementId_0 != null && elementId_0 != ElementId.InvalidElementId) ? (lR33IYQVjZJ.GetElement(elementId_0) as ViewSheet) : null);
				DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.eWhsjh5B7j8(tmcTvYsmzVDt6gxiuBxi_, sfs3ynaPJGL, elementId_1, viewSheet_2, (ViewSheet sh) =>
				{
					sh.Name = "CHI TIẾT THÉP MÓNG " + NXw3yV6BcHo;
					gews1bucOJR(lR33IYQVjZJ, sh, "KC-M" + NXw3yV6BcHo);
				}, elementId_2, shopSheetBindingRecord?.ViewUniqueId, shopSheetBindingRecord?.SheetUniqueId, bool_0: true, bool_1: true, text, bool_2: false, v5q3ysZDYWY);
				if (draftingSheetResult2 == null)
				{
					goto IL_0425;
				}
				ShopSheetBindingRecord shopSheetBindingRecord2 = new ShopSheetBindingRecord
				{
					Domain = "FOUNDATION",
					IsPerComponentView = true,
					IsScheduleSheet = false,
					ScheduleScope = "NONE",
					ScheduleComponentKey = NXw3yV6BcHo,
					ScheduleComponentName = NXw3yV6BcHo,
					LastAutoViewName = sfs3ynaPJGL,
					PageOrder = 0,
					ViewName = ((draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject) ? draftingSheetResult2.View.Name : sfs3ynaPJGL),
					ViewUniqueId = (draftingSheetResult2.ViewUniqueId ?? "")
				};
				object obj2;
				if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
				{
					if (shopSheetBindingRecord != null)
					{
						obj2 = shopSheetBindingRecord.SheetUniqueId;
						if (obj2 != null)
						{
							goto IL_0571;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "";
				}
				else
				{
					obj2 = draftingSheetResult2.Sheet.UniqueId;
				}
				goto IL_0571;
				IL_0425:
				if (draftingSheetResult2?.Sheet != null)
				{
					viewSheet_ = draftingSheetResult2.Sheet;
					v2xsgIZ1pP3(draftingSheetResult2.Sheet);
				}
				continue;
				IL_0571:
				shopSheetBindingRecord2.SheetUniqueId = (string)obj2;
				object obj3;
				if (!string.IsNullOrWhiteSpace(draftingSheetResult2.ViewportUniqueId))
				{
					obj3 = draftingSheetResult2.ViewportUniqueId;
				}
				else
				{
					if (shopSheetBindingRecord != null)
					{
						obj3 = shopSheetBindingRecord.ViewportUniqueId;
						if (obj3 != null)
						{
							goto IL_058f;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "";
				}
				goto IL_058f;
				IL_058f:
				shopSheetBindingRecord2.ViewportUniqueId = (string)obj3;
				object obj4;
				if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
				{
					if (shopSheetBindingRecord != null)
					{
						obj4 = shopSheetBindingRecord.SheetNumber;
						if (obj4 != null)
						{
							goto IL_05b5;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = "";
				}
				else
				{
					obj4 = draftingSheetResult2.Sheet.SheetNumber ?? "";
				}
				goto IL_05b5;
				IL_05b5:
				shopSheetBindingRecord2.SheetNumber = (string)obj4;
				object obj5;
				if (draftingSheetResult2.Sheet == null || !draftingSheetResult2.Sheet.IsValidObject)
				{
					if (shopSheetBindingRecord != null)
					{
						obj5 = shopSheetBindingRecord.SheetName;
						if (obj5 != null)
						{
							goto IL_05db;
						}
					}
					else
					{
						obj5 = null;
					}
					obj5 = "";
				}
				else
				{
					obj5 = draftingSheetResult2.Sheet.Name ?? "";
				}
				goto IL_05db;
				IL_05db:
				shopSheetBindingRecord2.SheetName = (string)obj5;
				shopSheetBindingRecord2.FrameScale = int_4;
				shopSheetBindingRecord2.Slots = new List<ShopSlotBindingRecord>
				{
					new ShopSlotBindingRecord
					{
						ComponentKey = NXw3yV6BcHo,
						BaseComponentName = NXw3yV6BcHo,
						OwnerKey = NXw3yV6BcHo,
						FrameScale = int_4
					}
				};
				ShopSheetBindingRecord shopSheetBindingRecord3 = shopSheetBindingRecord2;
				if (shopSheetBindingRecord != null)
				{
					shopDomainSyncState.RevitSheets.Remove(shopSheetBindingRecord);
				}
				shopDomainSyncState.RevitSheets.Add(shopSheetBindingRecord3);
				if (!shopDomainSyncState.ExportedComponentNames.Any((string x) => string.Equals(x, NXw3yV6BcHo, StringComparison.OrdinalIgnoreCase)))
				{
					shopDomainSyncState.ExportedComponentNames.Add(NXw3yV6BcHo);
				}
				dictionary[NXw3yV6BcHo] = NXw3yV6BcHo;
				if (draftingSheetResult2.View != null && draftingSheetResult2.View.IsValidObject)
				{
					list.Add(new DraftingViewRenamePlan
					{
						View = draftingSheetResult2.View,
						TargetName = sfs3ynaPJGL,
						PreviousAutoName = text,
						Record = shopSheetBindingRecord3
					});
				}
				goto IL_0425;
			}
			if (list.Count > 0)
			{
				ShopDrawingNamingHelper.NKesNRu2qtE(lR33IYQVjZJ, list);
			}
			ShopDrawingNamingHelper.OM3sNJCH1DH(lR33IYQVjZJ, shopDomainSyncState, "FOUNDATION", dictionary);
			if (bool_41)
			{
				List<(string, List<FoundationBarScheduleItem>)> list2 = list_7.Where(((FoundationItemModel Foundation, FoundationShopDrawingLayout ShopData, List<FoundationBarScheduleItem> ScheduleRows) it) => it.ScheduleRows != null && it.ScheduleRows.Count > 0).Select(((FoundationItemModel Foundation, FoundationShopDrawingLayout ShopData, List<FoundationBarScheduleItem> ScheduleRows) it) => (Mark: (!string.IsNullOrWhiteSpace(it.Foundation?.Mark)) ? it.Foundation.Mark.Trim() : "M1", Rows: it.ScheduleRows)).ToList();
				if (list2.Count > 0)
				{
					HashSet<long> hashSet = new HashSet<long>(from id in new FilteredElementCollector(lR33IYQVjZJ).OfClass(typeof(ViewSheet)).ToElementIds()
						select id.HRlnAakAwKx());
					JMns7NCAotB(revitDraftingRenderer, lR33IYQVjZJ, elementId_1, elementId_2, list2, num7, num10, num11, double_, int_4, ref viewSheet_);
					foreach (ViewSheet item2 in new FilteredElementCollector(lR33IYQVjZJ).OfClass(typeof(ViewSheet)).Cast<ViewSheet>())
					{
						if (!hashSet.Contains(item2.Id.HRlnAakAwKx()))
						{
							v2xsgIZ1pP3(item2);
						}
					}
					if (viewSheet_ != null)
					{
						v2xsgIZ1pP3(viewSheet_);
					}
				}
			}
			ShopDomainSyncService.txQsNhpcOuh("", lR33IYQVjZJ, shopDomainSyncState);
			if (eNesKtxgMtN != null)
			{
				vlis7U4kmgi(bool_41: false);
			}
			JKZs51hkjrY();
			if (viewSheet_ != null)
			{
				try
				{
					activeUIDocument.ActiveView = viewSheet_;
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			if (!bool_42)
			{
				System.Windows.MessageBox.Show("Lỗi xuất Drafting Sheet móng: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			else
			{
				list_8?.Add("Loi xuat Drafting Sheet mong: " + ex.Message);
			}
		}
		return aYn3IFYp6dD;
		void v2xsgIZ1pP3(Element element_0)
		{
			if (element_0 != null && opI3IATN3So.Add(element_0.Id.HRlnAakAwKx()))
			{
				aYn3IFYp6dD.Add((ViewSheet)element_0);
			}
		}
	}

	private List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> HgYs7xKYXui()
	{
		List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)> list = new List<(FoundationItemModel, FoundationShopDrawingLayout, List<FoundationBarScheduleItem>)>();
		FoundationShopDrawingLayout foundationShopDrawingLayout;
		object obj;
		if (SelectedFoundation != null)
		{
			Y7SsuhtKKXb();
			foundationShopDrawingLayout = JZmsuQ2cedg();
			ObservableCollection<FoundationBarScheduleItem> shopScheduleRows = ShopScheduleRows;
			if (shopScheduleRows != null)
			{
				obj = shopScheduleRows.ToList();
				if (obj != null)
				{
					goto IL_002c;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<FoundationBarScheduleItem>();
			goto IL_002c;
		}
		return list;
		IL_002c:
		List<FoundationBarScheduleItem> item = (List<FoundationBarScheduleItem>)obj;
		if (foundationShopDrawingLayout != null && foundationShopDrawingLayout.Primitives.Count > 0)
		{
			list.Add((SelectedFoundation, foundationShopDrawingLayout, item));
		}
		return list;
	}

	private DrawingScene ToDraftScene(FoundationShopDrawingLayout data, int scale, double dx = 0.0, double dy = 0.0)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene drawingScene = new DrawingScene();
		if (data != null)
		{
			foreach (FoundationShopPrimitive primitive in data.Primitives)
			{
				if (!primitive.IsCanvasPreviewOnly)
				{
					string text = ((!string.IsNullOrWhiteSpace(primitive.Layer)) ? primitive.Layer : "HT_net thay");
					string text2;
					if (primitive.IsCenterLine)
					{
						text2 = "CENTER";
					}
					else
					{
						text2 = ((!primitive.IsDashed) ? "SOLID" : "DASHED");
					}
					switch (primitive.Kind)
					{
					case FoundationShopPrimKind.Leader:
						if (primitive.Points != null && primitive.Points.Count >= 2)
						{
							List<Point> list = ((IEnumerable<(double, double)>)primitive.Points).Select((Func<(double, double), Point>)(((double X, double Y) pt) =>
							{
								//IL_001a: Unknown result type (might be due to invalid IL or missing references)
								return new Point(pt.X + dx, pt.Y + dy);
							})).ToList();
							drawingScene.Leaders.Add(new SceneLeader
							{
								gY6smd5Z7uL = list,
								Layer = text
							});
							double num2 = 0.75 * (double)scale;
							Point val = list[0];
							drawingScene.Lines.Add(new SceneLine
							{
								X1 = val.X - num2,
								Y1 = val.Y - num2,
								X2 = val.X + num2,
								Y2 = val.Y + num2,
								Layer = CadLayerDimension,
								Symbol = true
							});
						}
						break;
					case FoundationShopPrimKind.Block:
						nCgs7jmFpsS(drawingScene, primitive, scale, dx, dy);
						break;
					case FoundationShopPrimKind.Hatch:
						S73s7mlNtQf(drawingScene, primitive, scale, dx, dy);
						break;
					case FoundationShopPrimKind.Text:
						if (!string.IsNullOrWhiteSpace(primitive.Text))
						{
							drawingScene.Texts.Add(new SceneText
							{
								X = primitive.X1 + dx,
								Y = primitive.Y1 + dy,
								Text = primitive.Text,
								Height = Math.Max(1.6 * (double)scale, primitive.TextHeight),
								omusmaMeFcL = primitive.RotationDeg,
								Align = ((primitive.Justify == 1) ? "CENTER" : ((primitive.Justify != 2) ? "LEFT" : "RIGHT")),
								Layer = text
							});
						}
						break;
					case FoundationShopPrimKind.Polyline:
						if (primitive.Points != null && primitive.Points.Count >= 2)
						{
							ScenePolyline scenePolyline = new ScenePolyline
							{
								kjdsmf7ri0R = primitive.Closed,
								Layer = text,
								JSxsmINC5fp = text2,
								Symbol = primitive.IsSymbol,
								gl8sm2foyLO = ((IEnumerable<(double, double)>)primitive.Points).Select((Func<(double, double), Point>)(((double X, double Y) pt) =>
								{
									//IL_001a: Unknown result type (might be due to invalid IL or missing references)
									return new Point(pt.X + dx, pt.Y + dy);
								})).ToList()
							};
							if (primitive.Bulges != null && primitive.Bulges.Count > 0)
							{
								foreach (var bulge in primitive.Bulges)
								{
									scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(bulge.Index, bulge.Bulge));
								}
							}
							drawingScene.Polys.Add(scenePolyline);
						}
						break;
					case FoundationShopPrimKind.Line:
						drawingScene.Lines.Add(new SceneLine
						{
							X1 = primitive.X1 + dx,
							Y1 = primitive.Y1 + dy,
							X2 = primitive.X2 + dx,
							Y2 = primitive.Y2 + dy,
							Layer = text,
							fswsmQdDQEI = text2,
							Symbol = primitive.IsSymbol
						});
						break;
					case FoundationShopPrimKind.Circle:
						if (primitive.Radius > 0.1)
						{
							drawingScene.Circles.Add(new SceneCircle
							{
								CX = primitive.X1 + dx,
								CY = primitive.Y1 + dy,
								R = primitive.Radius,
								Layer = text,
								FYQsm1I9AK3 = text2,
								Fill = ((!(text == CadLayerRebarMain)) ? "" : "#FF5252")
							});
						}
						break;
					case FoundationShopPrimKind.DimLinear:
					{
						bool flag;
						double num = ((flag = Math.Abs(primitive.Y1 - primitive.Y2) <= Math.Abs(primitive.X1 - primitive.X2)) ? Math.Abs(primitive.X2 - primitive.X1) : Math.Abs(primitive.Y2 - primitive.Y1));
						if (num >= 5.0)
						{
							drawingScene.Dims.Add(new SceneDimension
							{
								Orientation = ((!flag) ? "V" : "H"),
								X1 = primitive.X1 + dx,
								Y1 = primitive.Y1 + dy,
								X2 = primitive.X2 + dx,
								Y2 = primitive.Y2 + dy,
								N0AsmoeEyRh = ((!flag) ? (primitive.X3 + dx) : (primitive.Y3 + dy)),
								Text = (string.IsNullOrWhiteSpace(primitive.Text) ? $"{num:F0}" : primitive.Text),
								Layer = CadLayerDimension
							});
						}
						break;
					}
					}
				}
			}
			return drawingScene;
		}
		return drawingScene;
	}

	private static void S73s7mlNtQf(DrawingScene drawingScene_0, FoundationShopPrimitive jrdpi3s853Q3Uo9BcAO5_0, int int_4, double double_16, double double_17)
	{
		if (jrdpi3s853Q3Uo9BcAO5_0.Points == null || jrdpi3s853Q3Uo9BcAO5_0.Points.Count < 3)
		{
			return;
		}
		double num = jrdpi3s853Q3Uo9BcAO5_0.Points.Min(((double X, double Y) pt) => pt.X) + double_16;
		double num2 = jrdpi3s853Q3Uo9BcAO5_0.Points.Max(((double X, double Y) pt) => pt.X) + double_16;
		double num3 = jrdpi3s853Q3Uo9BcAO5_0.Points.Min(((double X, double Y) pt) => pt.Y) + double_17;
		double num4 = jrdpi3s853Q3Uo9BcAO5_0.Points.Max(((double X, double Y) pt) => pt.Y) + double_17;
		if (num2 - num < 5.0 || !(num4 - num3 >= 5.0))
		{
			return;
		}
		bool flag = (jrdpi3s853Q3Uo9BcAO5_0.HatchPattern ?? "").IndexOf("CONC", StringComparison.OrdinalIgnoreCase) >= 0;
		double num5 = Math.Max(20.0, ((!flag) ? 1.7 : 2.6) * (double)int_4);
		int num6 = 180;
		int num7 = 0;
		double num8 = num3 - num2 + num5 * 0.5;
		while (num8 < num4 - num && num7 < num6)
		{
			double num9 = Math.Max(num, num3 - num8);
			double num10 = Math.Min(num2, num4 - num8);
			if (num10 - num9 >= 5.0)
			{
				drawingScene_0.Lines.Add(new SceneLine
				{
					X1 = num9,
					Y1 = num9 + num8,
					X2 = num10,
					Y2 = num10 + num8,
					Layer = "HT_hatch",
					fswsmQdDQEI = (flag ? "DASHED" : "SOLID"),
					Symbol = true
				});
			}
			num8 += num5;
			num7++;
		}
	}

	private void nCgs7jmFpsS(DrawingScene drawingScene_0, FoundationShopPrimitive jrdpi3s853Q3Uo9BcAO5_0, int int_4, double double_16, double double_17)
	{
		//IL_08ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0900: Unknown result type (might be due to invalid IL or missing references)
		//IL_0913: Unknown result type (might be due to invalid IL or missing references)
		double num = jrdpi3s853Q3Uo9BcAO5_0.X1 + double_16;
		double num2 = jrdpi3s853Q3Uo9BcAO5_0.Y1 + double_17;
		string text = jrdpi3s853Q3Uo9BcAO5_0.BlockName ?? "";
		double num3 = Math.Max(0.1, jrdpi3s853Q3Uo9BcAO5_0.BlockScale);
		if (text.Equals("HT_block_THEP", StringComparison.OrdinalIgnoreCase))
		{
			double r = Math.Max(8.0, 0.5 * num3);
			drawingScene_0.Circles.Add(new SceneCircle
			{
				CX = num,
				CY = num2,
				R = r,
				Layer = CadLayerRebarMain,
				Fill = "#FF5252",
				Symbol = true
			});
		}
		else if (text.Equals("HT_T2", StringComparison.OrdinalIgnoreCase) || text.Equals("HT_T6", StringComparison.OrdinalIgnoreCase) || text.Equals("HT_T4", StringComparison.OrdinalIgnoreCase) || text.Equals("HT_T8", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = x5dsgy4grur("SH3", x5dsgy4grur("SH2", "1"));
			string text3 = NfgsgSXpKmj(x5dsgy4grur("DK2", x5dsgy4grur("DKKC2", x5dsgy4grur("DKKC1", ""))));
			double num4 = ((!text.Equals("HT_T6", StringComparison.OrdinalIgnoreCase) && !text.Equals("HT_T8", StringComparison.OrdinalIgnoreCase)) ? (-1.0) : 1.0);
			double num5 = 2.5 * num3;
			double num6 = num + num4 * num5;
			drawingScene_0.Circles.Add(new SceneCircle
			{
				CX = num6,
				CY = num2,
				R = num5,
				Layer = CadLayerText,
				Symbol = true
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = num6,
				Y = num2,
				Text = text2,
				Height = Math.Max(1.6 * (double)int_4, 2.0 * num3),
				Align = "CENTER",
				Layer = CadLayerText
			});
			if (!string.IsNullOrWhiteSpace(text3))
			{
				bool flag = text3.Length > 9;
				double x = num - num4 * ((!flag) ? 5.0 : 12.0) * num3;
				if (flag)
				{
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num,
						Y1 = num2,
						X2 = num - num4 * 24.0 * num3,
						Y2 = num2,
						Layer = "HT_Link",
						Symbol = true
					});
				}
				drawingScene_0.Texts.Add(new SceneText
				{
					X = x,
					Y = num2 + 1.8 * num3,
					Text = text3,
					Height = Math.Max(1.6 * (double)int_4, 2.1 * num3),
					Align = "CENTER",
					Layer = CadLayerText
				});
			}
		}
		else if (text.Equals("HT_block_GRID1", StringComparison.OrdinalIgnoreCase))
		{
			string text4 = x5dsgy4grur("GRID", "1");
			double r2 = 5.0 * num3;
			drawingScene_0.Circles.Add(new SceneCircle
			{
				CX = num,
				CY = num2,
				R = r2,
				Layer = CadLayerGrid,
				Symbol = true
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = num,
				Y = num2,
				Text = text4,
				Height = Math.Max(2.0 * (double)int_4, 3.4 * num3),
				Align = "CENTER",
				Layer = CadLayerText
			});
		}
		else if (!text.Equals("HT_block_CT", StringComparison.OrdinalIgnoreCase))
		{
			if (text.StartsWith("HT_MC_", StringComparison.OrdinalIgnoreCase))
			{
				string text5 = x5dsgy4grur("DETAIL", "1");
				string text6 = text.ToUpperInvariant();
				double num7 = 4.0 * num3;
				double num8 = 1.2 * num3;
				if (!text6.StartsWith("HT_MC_N_"))
				{
					double num9 = ((!text6.EndsWith("_B")) ? (-1.0) : 1.0);
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num,
						Y1 = num2,
						X2 = num,
						Y2 = num2 + num9 * 3.0 * num3,
						Layer = CadLayerRebarStirrup,
						Symbol = true
					});
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num,
						Y1 = num2,
						X2 = num + num7,
						Y2 = num2,
						Layer = CadLayerDimension,
						Symbol = true
					});
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num + num7,
						Y1 = num2,
						X2 = num + num7 - num8,
						Y2 = num2 + num8 * 0.6,
						Layer = CadLayerDimension,
						Symbol = true
					});
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num + num7,
						Y1 = num2,
						X2 = num + num7 - num8,
						Y2 = num2 - num8 * 0.6,
						Layer = CadLayerDimension,
						Symbol = true
					});
					drawingScene_0.Texts.Add(new SceneText
					{
						X = num + 2.064 * num3,
						Y = num2 + num9 * 2.43 * num3,
						Text = text5,
						Height = Math.Max(1.8 * (double)int_4, 2.2 * num3),
						Align = "CENTER",
						Layer = CadLayerText
					});
				}
				else
				{
					double num10 = (text6.EndsWith("_L") ? 1.0 : (-1.0));
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num,
						Y1 = num2,
						X2 = num + num10 * 3.0 * num3,
						Y2 = num2,
						Layer = CadLayerRebarStirrup,
						Symbol = true
					});
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num,
						Y1 = num2,
						X2 = num,
						Y2 = num2 + num7,
						Layer = CadLayerDimension,
						Symbol = true
					});
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num,
						Y1 = num2 + num7,
						X2 = num - num8 * 0.6,
						Y2 = num2 + num7 - num8,
						Layer = CadLayerDimension,
						Symbol = true
					});
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = num,
						Y1 = num2 + num7,
						X2 = num + num8 * 0.6,
						Y2 = num2 + num7 - num8,
						Layer = CadLayerDimension,
						Symbol = true
					});
					drawingScene_0.Texts.Add(new SceneText
					{
						X = num - num10 * 2.43 * num3,
						Y = num2 + 2.064 * num3,
						Text = text5,
						Height = Math.Max(1.8 * (double)int_4, 2.2 * num3),
						Align = "CENTER",
						Layer = CadLayerText
					});
				}
			}
		}
		else
		{
			string text7 = NfgsgSXpKmj(x5dsgy4grur("CT", "±0.000"));
			double num11 = 2.4 * num3;
			double num12 = 1.6 * num3;
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = CadLayerDimension,
				Symbol = true,
				gl8sm2foyLO = new List<Point>
				{
					new Point(num, num2),
					new Point(num - num12, num2 + num11),
					new Point(num + num12, num2 + num11)
				}
			});
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = num - num12,
				Y1 = num2 + num11,
				X2 = num + 14.0 * num3,
				Y2 = num2 + num11,
				Layer = CadLayerDimension,
				Symbol = true
			});
			double num13 = Math.Max(1.8 * (double)int_4, jrdpi3s853Q3Uo9BcAO5_0.TextHeight);
			drawingScene_0.Texts.Add(new SceneText
			{
				X = num + num12 + 0.6 * num3,
				Y = num2 + num11 + 0.7 * num3 + num13 * 0.5,
				Text = text7,
				Height = num13,
				Align = "LEFT",
				Layer = CadLayerText
			});
		}
		string x5dsgy4grur(object object_6, object object_7)
		{
			if (jrdpi3s853Q3Uo9BcAO5_0.BlockAttrs == null || !jrdpi3s853Q3Uo9BcAO5_0.BlockAttrs.TryGetValue((string)object_6, out var value) || value == null)
			{
				return (string)object_7;
			}
			return value;
		}
	}

	private void JMns7NCAotB(RevitDraftingRenderer revitDraftingRenderer_0, Document document_1, ElementId elementId_0, ElementId elementId_1, List<(string, List<FoundationBarScheduleItem>)> list_7, double double_16, double double_17, double double_18, double double_19, int int_4, ref ViewSheet viewSheet_0)
	{
		if (list_7 == null || list_7.Count == 0)
		{
			return;
		}
		double num = 5.0 * (double)int_4;
		double num2 = 4.5 * (double)int_4;
		double num3 = 1.0 / 110.0 * (double)int_4;
		double num4 = 17405.29 * num3;
		double num5 = 2000.0 * num3;
		double num6 = 900.0 * num3;
		double num7 = Math.Max(num5 + 6.0 * num6, double_19 - 2.0 * num2);
		int num8 = Math.Max(6, (int)Math.Floor((num7 - num5) / num6) - 1);
		double value = list_7.Sum(((string Mark, List<FoundationBarScheduleItem> Rows) it) => it.Rows.Sum((FoundationBarScheduleItem r) => r.TotalLengthM));
		double value2 = list_7.Sum(((string Mark, List<FoundationBarScheduleItem> Rows) it) => it.Rows.Sum((FoundationBarScheduleItem r) => r.TotalWeightKg));
		List<FoundationBarScheduleItem> list = (from r in list_7.SelectMany(((string Mark, List<FoundationBarScheduleItem> Rows) it) => it.Rows)
			where r != null
			select r).ToList();
		int num9 = (from r in list
			select (int)Math.Round(PKSsuwNkxuE(r.Diameter)) into d
			where d > 0
			select d).Distinct().Count();
		List<List<(string, List<FoundationBarScheduleItem>)>> list2 = new List<List<(string, List<FoundationBarScheduleItem>)>>();
		List<(string, List<FoundationBarScheduleItem>)> list3 = new List<(string, List<FoundationBarScheduleItem>)>();
		int num10 = 0;
		for (int num11 = 0; num11 < list_7.Count; num11++)
		{
			(string, List<FoundationBarScheduleItem>) item = list_7[num11];
			int num12 = ((num11 == list_7.Count - 1) ? ((num9 <= 0) ? 1 : (num9 + 3)) : 0);
			if (list3.Count > 0 && num10 + item.Item2.Count + num12 > num8)
			{
				list2.Add(list3);
				list3 = new List<(string, List<FoundationBarScheduleItem>)>();
				num10 = 0;
			}
			list3.Add(item);
			num10 += item.Item2.Count;
		}
		if (list3.Count > 0)
		{
			list2.Add(list3);
		}
		double num13 = 10.0 * (double)int_4;
		int num14 = ((2.0 * num4 + num13 > double_18 - 2.0 * num) ? 1 : 2);
		int num15 = (list2.Count + num14 - 1) / num14;
		int num16 = 0;
		for (int num17 = 0; num17 < list2.Count; num17 += num14)
		{
			num16++;
			int num18 = Math.Min(num14, list2.Count - num17);
			double num19 = (double)num18 * num4 + (double)(num18 - 1) * num13;
			double num20 = double_16 + Math.Max(num, 0.5 * (double_18 - num19));
			double double_20 = double_17 - num2 - num5;
			DrawingScene tmcTvYsmzVDt6gxiuBxi_ = new DrawingScene();
			for (int num21 = 0; num21 < num18; num21++)
			{
				int num22 = num17 + num21;
				bool bool_ = num22 == list2.Count - 1;
				double double_21 = num20 + (double)num21 * (num4 + num13);
				e9ns7caVUDo(tmcTvYsmzVDt6gxiuBxi_, list2[num22], double_21, double_20, int_4, bool_41: true, bool_, value, value2, list);
			}
			string string_ = ShopDrawingNamingHelper.ih7sNNXtZwU("FOUNDATION", num16, num15);
			int pTB3ym6CjsE = num16;
			int OES3yxnmRwy = num15;
			DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer_0.vJ4sjvsTXyd(tmcTvYsmzVDt6gxiuBxi_, string_, elementId_0, null, (ViewSheet sh) =>
			{
				sh.Name = ((OES3yxnmRwy > 1) ? $"BẢNG THỐNG KÊ THÉP MÓNG - TỜ {pTB3ym6CjsE}/{OES3yxnmRwy}" : "BẢNG THỐNG KÊ THÉP MÓNG");
				gews1bucOJR(document_1, sh, "KC-M-TK");
			}, elementId_1);
			if (viewSheet_0 == null && draftingSheetResult2?.Sheet != null)
			{
				viewSheet_0 = draftingSheetResult2.Sheet;
			}
		}
	}

	private void e9ns7caVUDo(DrawingScene drawingScene_0, List<(string, List<FoundationBarScheduleItem>)> list_7, double double_16, double double_17, int int_4, bool bool_41 = false, bool bool_42 = true, double? nullable_0 = null, double? nullable_1 = null, List<FoundationBarScheduleItem> list_8 = null)
	{
		//IL_0d1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_120f: Unknown result type (might be due to invalid IL or missing references)
		//IL_121f: Unknown result type (might be due to invalid IL or missing references)
		//IL_122f: Unknown result type (might be due to invalid IL or missing references)
		//IL_123d: Unknown result type (might be due to invalid IL or missing references)
		if (drawingScene_0 == null || list_7 == null || list_7.Count == 0)
		{
			return;
		}
		double num = 2.0;
		double num2 = 1.0 / 110.0 * (double)int_4;
		double[] array = new double[11]
		{
			0.0,
			1405.292 * num2,
			2405.292 * num2,
			7405.292 * num2,
			8405.292 * num2,
			10405.292 * num2,
			11405.292 * num2,
			12405.292 * num2,
			13405.292 * num2,
			15405.292 * num2,
			17405.292 * num2
		};
		double num3 = array[10];
		double num4 = 2000.0 * num2;
		double num5 = 900.0 * num2;
		double num6 = ((!bool_41) ? (double_17 - 2800.0 * num2 - num4) : double_17);
		RevitDraftingRenderer.WvqsjotdTy3(drawingScene_0, "HT_Tieude", double_16, num6, num2, null);
		int num7 = 0;
		double num8 = 0.0;
		double num9 = 0.0;
		foreach (var item in list_7)
		{
			if (item.Item2 == null || item.Item2.Count == 0)
			{
				continue;
			}
			int num10 = num7;
			foreach (FoundationBarScheduleItem item2 in item.Item2)
			{
				double double_18 = num6 - (double)num7 * num5;
				string text;
				if (string.IsNullOrWhiteSpace(item2.ShapeBlockName))
				{
					if (!(item2.LegAMm > 1.0) && !(item2.LegCMm > 1.0))
					{
						text = "HT_01";
					}
					else
					{
						text = ((item2.LegCMm > 1.0) ? "HT_04" : "HT_02");
					}
				}
				else
				{
					text = item2.ShapeBlockName.Trim().ToUpperInvariant();
				}
				string text2 = "";
				string value = "";
				string value2 = "";
				string value3 = "";
				switch (text)
				{
				default:
					text2 = ((item2.LegAMm <= 0.0) ? "" : $"{Math.Round(item2.LegAMm):0}");
					value = ((item2.BodyBMm <= 0.0) ? "" : $"{Math.Round(item2.BodyBMm):0}");
					value2 = ((item2.LegCMm <= 0.0) ? "" : $"{Math.Round(item2.LegCMm):0}");
					break;
				case "HT_01":
					text2 = ((item2.BodyBMm <= 0.0) ? "" : $"{Math.Round(item2.BodyBMm):0}");
					break;
				case "HT_02":
					text2 = ((item2.LegAMm <= 0.0) ? "" : $"{Math.Round(item2.LegAMm):0}");
					value = ((item2.BodyBMm <= 0.0) ? "" : $"{Math.Round(item2.BodyBMm):0}");
					break;
				case "HT_22":
					text2 = ((item2.BodyBMm <= 0.0) ? "" : $"{Math.Round(item2.BodyBMm):0}");
					value = ((item2.LegAMm <= 0.0) ? "" : $"{Math.Round(item2.LegAMm):0}");
					value3 = ((item2.LegCMm <= 0.0) ? "" : $"{Math.Round(item2.LegCMm):0}");
					break;
				}
				Dictionary<string, string> idictionary_ = new Dictionary<string, string>
				{
					{
						"SHT",
						item2.BarNumber.ToString()
					},
					{ "L1", text2 },
					{ "L2", value },
					{ "L3", value2 },
					{ "Goc", value3 },
					{
						"DK",
						PKSsuwNkxuE(item2.Diameter).ToString("F0")
					},
					{
						"CDT",
						item2.CutLengthMm.ToString("F0")
					},
					{
						"SCK",
						item2.FoundationCount.ToString()
					},
					{
						"MCK",
						item2.CountPerFoundation.ToString()
					},
					{
						"ALL_CK",
						item2.TotalCount.ToString()
					},
					{
						"Lenght",
						item2.TotalLengthM.ToString("F2", CultureInfo.InvariantCulture)
					},
					{
						"Length",
						item2.TotalLengthM.ToString("F2", CultureInfo.InvariantCulture)
					},
					{
						"KL",
						item2.TotalWeightKg.ToString("F2", CultureInfo.InvariantCulture)
					}
				};
				RevitDraftingRenderer.WvqsjotdTy3(drawingScene_0, text, double_16, double_18, num2, idictionary_);
				num8 += item2.TotalLengthM;
				num9 += item2.TotalWeightKg;
				num7++;
			}
			double num11 = num6 - (double)num10 * num5;
			double num12 = num6 - (double)num7 * num5;
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_16,
				Y1 = num12,
				X2 = double_16 + array[1],
				Y2 = num12,
				Layer = CadLayerTable,
				Symbol = true
			});
			string text3 = ((!string.IsNullOrWhiteSpace(item.Item1)) ? item.Item1.Trim() : "M1");
			int value4 = ((item.Item2 == null || item.Item2.Count <= 0) ? 1 : Math.Max(1, item.Item2[0].FoundationCount));
			string text4 = $"(SL: {value4})";
			double num13 = Math.Abs(num11 - num12);
			double num14 = num * (double)int_4;
			double val = (num13 - 1.5 * num14) / Math.Max(1.0, 0.72 * (double)text3.Length);
			double num15 = Math.Min(num14 * 1.15, Math.Max(num14 * 0.75, val));
			double val2 = (num13 - 1.5 * num14) / Math.Max(1.0, 0.72 * (double)text4.Length);
			double height = Math.Min(num15 * 0.92, Math.Max(num14 * 0.68, val2));
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_16 + 0.36 * array[1],
				Y = 0.5 * (num11 + num12),
				Text = text3,
				Height = num15,
				omusmaMeFcL = 90.0,
				Align = "CENTER",
				Layer = CadLayerText
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_16 + 0.68 * array[1],
				Y = 0.5 * (num11 + num12),
				Text = text4,
				Height = height,
				omusmaMeFcL = 90.0,
				Align = "CENTER",
				Layer = CadLayerText
			});
		}
		double num16 = num6 - (double)num7 * num5;
		if (bool_42)
		{
			List<IGrouping<int, FoundationBarScheduleItem>> list = (from r in (list_8 != null && list_8.Count > 0) ? list_8 : (from r in list_7.SelectMany(((string Mark, List<FoundationBarScheduleItem> Rows) it) => it.Rows ?? new List<FoundationBarScheduleItem>())
					where r != null
					select r).ToList()
				group r by (int)Math.Round(PKSsuwNkxuE(r.Diameter)) into g
				where g.Key > 0
				orderby g.Key
				select g).ToList();
			if (list.Count > 0)
			{
				double num17 = num * (double)int_4;
				double num18 = num16;
				double num19 = num18 - num5;
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = true,
					Layer = CadLayerTable,
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(double_16, num19),
						new Point(double_16 + num3, num19),
						new Point(double_16 + num3, num18),
						new Point(double_16, num18)
					}
				});
				drawingScene_0.Texts.Add(new SceneText
				{
					X = double_16 + 0.5 * num3,
					Y = 0.5 * (num18 + num19),
					Text = "BẢNG TỔNG HỢP KHỐI LƯỢNG THÉP THEO ĐƯỜNG KÍNH",
					Height = num17 * 1.05,
					Align = "CENTER",
					Layer = CadLayerText
				});
				double num20 = num19;
				double num21 = num20 - num5;
				double y = 0.5 * (num20 + num21);
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = true,
					Layer = CadLayerTable,
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(double_16, num21),
						new Point(double_16 + num3, num21),
						new Point(double_16 + num3, num20),
						new Point(double_16, num20)
					}
				});
				int[] array2 = new int[5] { 3, 5, 7, 8, 9 };
				int[] array3 = array2;
				foreach (int num23 in array3)
				{
					drawingScene_0.Lines.Add(new SceneLine
					{
						X1 = double_16 + array[num23],
						Y1 = num20,
						X2 = double_16 + array[num23],
						Y2 = num21,
						Layer = CadLayerTable,
						Symbol = true
					});
				}
				drawingScene_0.Texts.Add(new SceneText
				{
					X = double_16 + 0.5 * (array[0] + array[3]),
					Y = y,
					Text = "PHÂN LOẠI THÉP",
					Height = num17 * 0.92,
					Align = "CENTER",
					Layer = CadLayerText
				});
				drawingScene_0.Texts.Add(new SceneText
				{
					X = double_16 + 0.5 * (array[3] + array[5]),
					Y = y,
					Text = "ĐƯỜNG KÍNH (mm)",
					Height = num17 * 0.92,
					Align = "CENTER",
					Layer = CadLayerText
				});
				drawingScene_0.Texts.Add(new SceneText
				{
					X = double_16 + 0.5 * (array[5] + array[7]),
					Y = y,
					Text = "TỔNG SỐ THANH",
					Height = num17 * 0.92,
					Align = "CENTER",
					Layer = CadLayerText
				});
				drawingScene_0.Texts.Add(new SceneText
				{
					X = double_16 + 0.5 * (array[7] + array[8]),
					Y = y,
					Text = "KG/M",
					Height = num17 * 0.92,
					Align = "CENTER",
					Layer = CadLayerText
				});
				drawingScene_0.Texts.Add(new SceneText
				{
					X = double_16 + 0.5 * (array[8] + array[9]),
					Y = y,
					Text = "TỔNG DÀI (m)",
					Height = num17 * 0.92,
					Align = "CENTER",
					Layer = CadLayerText
				});
				drawingScene_0.Texts.Add(new SceneText
				{
					X = double_16 + 0.5 * (array[9] + array[10]),
					Y = y,
					Text = "KHỐI LƯỢNG (kg)",
					Height = num17 * 0.92,
					Align = "CENTER",
					Layer = CadLayerText
				});
				double num24 = num21;
				foreach (IGrouping<int, FoundationBarScheduleItem> item3 in list)
				{
					int key = item3.Key;
					int value5 = item3.Sum((FoundationBarScheduleItem x) => x.TotalCount);
					double num25 = Math.Round(item3.Sum((FoundationBarScheduleItem x) => x.TotalLengthM), 2);
					double num26 = Math.Round((double)(key * key) * 0.006165, 3);
					double num27 = Math.Round(item3.Sum((FoundationBarScheduleItem x) => x.TotalWeightKg), 2);
					double num28 = num24 - num5;
					double y2 = 0.5 * (num24 + num28);
					drawingScene_0.Polys.Add(new ScenePolyline
					{
						kjdsmf7ri0R = true,
						Layer = CadLayerTable,
						Symbol = true,
						gl8sm2foyLO = new List<Point>
						{
							new Point(double_16, num28),
							new Point(double_16 + num3, num28),
							new Point(double_16 + num3, num24),
							new Point(double_16, num24)
						}
					});
					array3 = array2;
					foreach (int num29 in array3)
					{
						drawingScene_0.Lines.Add(new SceneLine
						{
							X1 = double_16 + array[num29],
							Y1 = num24,
							X2 = double_16 + array[num29],
							Y2 = num28,
							Layer = CadLayerTable,
							Symbol = true
						});
					}
					string text5 = ((key >= 10) ? "Thép chịu lực (CB400-V)" : "Thép đai (CB240-T)");
					drawingScene_0.Texts.Add(new SceneText
					{
						X = double_16 + 0.5 * (array[0] + array[3]),
						Y = y2,
						Text = text5,
						Height = num17 * 0.92,
						Align = "CENTER",
						Layer = CadLayerText
					});
					drawingScene_0.Texts.Add(new SceneText
					{
						X = double_16 + 0.5 * (array[3] + array[5]),
						Y = y2,
						Text = $"Ø{key}",
						Height = num17,
						Align = "CENTER",
						Layer = CadLayerText
					});
					drawingScene_0.Texts.Add(new SceneText
					{
						X = double_16 + 0.5 * (array[5] + array[7]),
						Y = y2,
						Text = $"{value5}",
						Height = num17,
						Align = "CENTER",
						Layer = CadLayerText
					});
					drawingScene_0.Texts.Add(new SceneText
					{
						X = double_16 + 0.5 * (array[7] + array[8]),
						Y = y2,
						Text = num26.ToString("F3", CultureInfo.InvariantCulture),
						Height = num17 * 0.92,
						Align = "CENTER",
						Layer = CadLayerText
					});
					drawingScene_0.Texts.Add(new SceneText
					{
						X = double_16 + 0.5 * (array[8] + array[9]),
						Y = y2,
						Text = num25.ToString("F2", CultureInfo.InvariantCulture),
						Height = num17,
						Align = "CENTER",
						Layer = CadLayerText
					});
					drawingScene_0.Texts.Add(new SceneText
					{
						X = double_16 + 0.5 * (array[9] + array[10]),
						Y = y2,
						Text = num27.ToString("F2", CultureInfo.InvariantCulture),
						Height = num17,
						Align = "CENTER",
						Layer = CadLayerText
					});
					num24 = num28;
				}
				num16 = num24;
			}
			double num30 = nullable_0 ?? num8;
			double num31 = nullable_1 ?? num9;
			double num32 = num16 - num5;
			drawingScene_0.Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = CadLayerTable,
				Symbol = true,
				gl8sm2foyLO = new List<Point>
				{
					new Point(double_16, num32),
					new Point(double_16 + num3, num32),
					new Point(double_16 + num3, num16),
					new Point(double_16, num16)
				}
			});
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_16 + array[8],
				Y1 = num16,
				X2 = double_16 + array[8],
				Y2 = num32,
				Layer = CadLayerTable,
				Symbol = true
			});
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_16 + array[9],
				Y1 = num16,
				X2 = double_16 + array[9],
				Y2 = num32,
				Layer = CadLayerTable,
				Symbol = true
			});
			double y3 = 0.5 * (num16 + num32);
			double height2 = num * (double)int_4;
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_16 + 0.5 * array[8],
				Y = y3,
				Text = "TỔNG CỘNG KHỐI LƯỢNG THÉP MÓNG",
				Height = height2,
				Align = "CENTER",
				Layer = CadLayerText
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_16 + 0.5 * (array[8] + array[9]),
				Y = y3,
				Text = num30.ToString("F2", CultureInfo.InvariantCulture),
				Height = height2,
				Align = "CENTER",
				Layer = CadLayerText
			});
			drawingScene_0.Texts.Add(new SceneText
			{
				X = double_16 + 0.5 * (array[9] + array[10]),
				Y = y3,
				Text = num31.ToString("F2", CultureInfo.InvariantCulture),
				Height = height2,
				Align = "CENTER",
				Layer = CadLayerText
			});
		}
		else
		{
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_16,
				Y1 = num16,
				X2 = double_16 + num3,
				Y2 = num16,
				Layer = CadLayerTable,
				Symbol = true
			});
		}
	}

	private void mGBs7Tkx8rc()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(ViewLayoutFile));
			File.WriteAllText(ViewLayoutFile, JsonConvert.SerializeObject(kvIsEViIOuB, Formatting.Indented));
		}
		catch
		{
		}
	}

	private static string hNws73HFvY4(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, string string_20, bool bool_41)
	{
		return (string.IsNullOrWhiteSpace(efj1Pjn2Mp6NNsuaeNp6_0?.Mark) ? "M" : efj1Pjn2Mp6NNsuaeNp6_0.Mark.Trim()) + "|" + string_20 + ((!bool_41) ? "" : "|T");
	}

	private (double, double) olEs7ZTH39D(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, string string_20, bool bool_41)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null || string.IsNullOrEmpty(string_20))
		{
			return (0.0, 0.0);
		}
		if (!CurrentDocLayouts.TryGetValue(hNws73HFvY4(efj1Pjn2Mp6NNsuaeNp6_0, string_20, bool_41), out var value) || value == null || value.Length < 2)
		{
			return (0.0, 0.0);
		}
		return (value[0], value[1]);
	}

	private static void Dhas7Pj1SSU(FoundationShopDrawingLayout foundationShopDrawingLayout_0, int int_4, string string_20)
	{
		if (foundationShopDrawingLayout_0 == null)
		{
			return;
		}
		for (int i = Math.Max(0, int_4); i < foundationShopDrawingLayout_0.Primitives.Count; i++)
		{
			if (string.IsNullOrEmpty(foundationShopDrawingLayout_0.Primitives[i].ViewKey))
			{
				foundationShopDrawingLayout_0.Primitives[i].ViewKey = string_20;
			}
		}
	}

	private void wJRs7RcvmTG(FoundationShopDrawingLayout foundationShopDrawingLayout_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, int int_4)
	{
		if (foundationShopDrawingLayout_0 == null || efj1Pjn2Mp6NNsuaeNp6_0 == null)
		{
			return;
		}
		Dictionary<string, (double, double)> prL3yTZ87RH = new Dictionary<string, (double, double)>();
		foreach (FoundationShopPrimitive primitive in foundationShopDrawingLayout_0.Primitives)
		{
			if (!string.IsNullOrEmpty(primitive.ViewKey))
			{
				var (num, num2) = n5tsgWXwu0D(primitive.ViewKey, bool_41: false);
				if (primitive.IsViewTitle)
				{
					(double, double) tuple2 = n5tsgWXwu0D(primitive.ViewKey, bool_41: true);
					num += tuple2.Item1;
					num2 += tuple2.Item2;
				}
				if (!(Math.Abs(num) <= 1E-06) || Math.Abs(num2) > 1E-06)
				{
					primitive.CHfs81YbckZ(num * (double)int_4, num2 * (double)int_4);
				}
			}
		}
		(double, double) n5tsgWXwu0D(string string_20, bool bool_41)
		{
			string key = string_20 + ((!bool_41) ? "" : "|T");
			if (!prL3yTZ87RH.TryGetValue(key, out var value))
			{
				value = olEs7ZTH39D(efj1Pjn2Mp6NNsuaeNp6_0, string_20, bool_41);
				prL3yTZ87RH[key] = value;
			}
			return value;
		}
	}

	private void evms7Jn3uaj(FoundationShopDrawingLayout foundationShopDrawingLayout_0, double double_16, double double_17, double double_18, int int_4)
	{
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		v9bsEn32kxh.Clear();
		yu1sEsJpjf7 = Math.Max(1E-09, double_16);
		g7gsEHtkgcQ = Math.Max(1, int_4);
		if (foundationShopDrawingLayout_0 == null)
		{
			return;
		}
		foreach (IGrouping<(string, bool), FoundationShopPrimitive> item in from p in foundationShopDrawingLayout_0.Primitives
			where !string.IsNullOrEmpty(p.ViewKey)
			group p by (ViewKey: p.ViewKey, IsViewTitle: p.IsViewTitle))
		{
			FoundationShopDrawingLayout foundationShopDrawingLayout = new FoundationShopDrawingLayout();
			foundationShopDrawingLayout.Primitives.AddRange(item);
			foundationShopDrawingLayout.RDDs5NDbnYB();
			double num = (item.Key.Item2 ? 30 : 150);
			double num2 = foundationShopDrawingLayout.MinX + (item.Key.Item2 ? (150.0 - num) : 0.0);
			double num3 = foundationShopDrawingLayout.MaxX - ((!item.Key.Item2) ? 0.0 : (150.0 - num));
			double num4 = foundationShopDrawingLayout.MinY + (item.Key.Item2 ? (150.0 - num) : 0.0);
			double num5 = foundationShopDrawingLayout.MaxY - (item.Key.Item2 ? (150.0 - num) : 0.0);
			Rect rect = new Rect(new Point(double_17 + num2 * double_16, double_18 - num5 * double_16), new Point(double_17 + num3 * double_16, double_18 - num4 * double_16));
			v9bsEn32kxh.Add(new FoundationViewBlockHit
			{
				ViewKey = item.Key.Item1,
				IsTitle = item.Key.Item2,
				Rect = rect,
				Label = ((!item.Key.Item2) ? item.Key.Item1 : "Tên view")
			});
		}
	}

	public FoundationViewBlockHit rSTs7DhsMdO(double double_16, double double_17)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!IsShopDrawingMode)
		{
			return null;
		}
		Point p = new Point(double_16, double_17);
		return (from b in v9bsEn32kxh.Where((FoundationViewBlockHit b) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				Rect rect = b.Rect;
				return rect.Contains(p);
			})
			orderby b.IsTitle descending
			select b).ThenBy((FoundationViewBlockHit b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			Rect rect = b.Rect;
			double width = rect.Width;
			rect = b.Rect;
			return width * rect.Height;
		}).FirstOrDefault();
	}

	public void O3hs7bwLwR2(FoundationViewBlockHit foundationViewBlockHit_0, double double_16, double double_17)
	{
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (foundationViewBlockHit_0 != null && selectedFoundation != null)
		{
			double num = 1.0 / (yu1sEsJpjf7 * (double)g7gsEHtkgcQ);
			double num2 = Math.Round(double_16 * num, 2);
			double num3 = Math.Round((0.0 - double_17) * num, 2);
			(double, double) tuple = olEs7ZTH39D(selectedFoundation, foundationViewBlockHit_0.ViewKey, foundationViewBlockHit_0.IsTitle);
			CurrentDocLayouts[hNws73HFvY4(selectedFoundation, foundationViewBlockHit_0.ViewKey, foundationViewBlockHit_0.IsTitle)] = new double[2]
			{
				tuple.Item1 + num2,
				tuple.Item2 + num3
			};
			mGBs7Tkx8rc();
			OnPropertyChanged("HasCustomViewLayout");
			k8JsOvnBgVM();
		}
	}

	private void kBos7vay1sL()
	{
		if (J7ysEe0VCUH == null || ((FoundationSlabModel)J7ysEe0VCUH).SideVerticalRebarList == null)
		{
			return;
		}
		foreach (FoundationRebarSetting item in ((FoundationSlabModel)J7ysEe0VCUH).SideVerticalRebarList.Where((FoundationRebarSetting x) => x.Direction == "Z").ToList())
		{
			((FoundationSlabModel)J7ysEe0VCUH).SideVerticalRebarList.Remove(item);
		}
	}

	private void C6es7BZOZs1(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsTopSwap" || e.PropertyName == "IsBottomSwap" || e.PropertyName == "HasCustomDirection" || e.PropertyName == "IsPerpendicular" || e.PropertyName == "SelectedEdgeIndex")
		{
			hQIs7obfkhR();
		}
		else if (!(e.PropertyName == "TopRebarInfo"))
		{
			if (e.PropertyName == "BottomRebarInfo" && !FHlsElWp10F)
			{
				rDPs7G5cZVv(SelectedFoundation.BottomRebarInfo, BottomRebarList);
			}
		}
		else if (!FHlsElWp10F)
		{
			rDPs7G5cZVv(SelectedFoundation.TopRebarInfo, TopRebarList);
		}
	}

	private void rDPs7G5cZVv(string string_20, ObservableCollection<FoundationRebarSetting> observableCollection_18)
	{
		if (string.IsNullOrEmpty(string_20))
		{
			return;
		}
		try
		{
			FHlsElWp10F = true;
			string[] array = string_20.Split(new char[2] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string obj in array)
			{
				string text = obj.Trim();
				string I3p3rbggbDC = "";
				if (!text.StartsWith("X:"))
				{
					if (!text.StartsWith("Y:"))
					{
						continue;
					}
					I3p3rbggbDC = "Y";
				}
				else
				{
					I3p3rbggbDC = "X";
				}
				string[] array2 = text.Substring(2).Trim().Split(new char[1] { 'a' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length != 2)
				{
					continue;
				}
				string text2 = array2[0].Trim();
				if (!double.TryParse(array2[1].Trim(), out var result))
				{
					continue;
				}
				FoundationRebarSetting foundationRebarSetting2 = observableCollection_18.FirstOrDefault((FoundationRebarSetting x) => x.Direction == I3p3rbggbDC);
				if (foundationRebarSetting2 != null)
				{
					if (foundationRebarSetting2.Diameter != text2)
					{
						foundationRebarSetting2.Diameter = text2;
					}
					if (foundationRebarSetting2.Spacing != result)
					{
						foundationRebarSetting2.Spacing = result;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Parse Error: " + ex.Message);
		}
		finally
		{
			FHlsElWp10F = false;
		}
	}

	private void Gcus7hCof08()
	{
		if (SelectedFoundation == null)
		{
			return;
		}
		double thickness = SelectedFoundation.Thickness;
		double coverTop = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop;
		double coverBottom = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom;
		int num;
		double num2;
		if (SelectedFoundation.DetectedPiles == null)
		{
			num = 0;
		}
		else
		{
			num = ((SelectedFoundation.DetectedPiles.Count > 0) ? 1 : 0);
			if (num != 0)
			{
				num2 = lt5s5Ilgkc2(SelectedFoundation);
				goto IL_01f3;
			}
		}
		num2 = 0.0;
		goto IL_01f3;
		IL_01f3:
		double val = num2;
		double num3 = ((num != 0) ? Math.Max(coverBottom, val) : coverBottom);
		double num4 = Math.Max(100.0, Math.Round(thickness - coverTop - num3, 0));
		foreach (FoundationRebarSetting topRebar in TopRebarList)
		{
			if (!topRebar.BendEnabled)
			{
				topRebar.BendEnabled = true;
			}
			if (Math.Abs(topRebar.BendLength - num4) > 1.0)
			{
				topRebar.BendLength = num4;
			}
		}
		double num5 = num4;
		foreach (FoundationRebarSetting bottomRebar in BottomRebarList)
		{
			if (!bottomRebar.BendEnabled)
			{
				bottomRebar.BendEnabled = true;
			}
			if (!(Math.Abs(bottomRebar.BendLength - num5) <= 1.0))
			{
				bottomRebar.BendLength = num5;
			}
			double num6 = YtUsO707DuQ(bottomRebar.Diameter);
			double bendLengthInner = Math.Round(40.0 * num6, 0);
			if (!(bottomRebar.BendLengthInner > 0.0) || Math.Abs(bottomRebar.BendLengthInner - 1200.0) < 1.0 || Math.Abs(bottomRebar.BendLengthInner - 640.0) < 1.0)
			{
				bottomRebar.BendLengthInner = bendLengthInner;
			}
		}
		double num7 = 200.0;
		foreach (FoundationRebarSetting sideVerticalRebar in SideVerticalRebarList)
		{
			if (!sideVerticalRebar.BendEnabled)
			{
				sideVerticalRebar.BendEnabled = true;
			}
			if (Math.Abs(sideVerticalRebar.BendLength - num7) > 1.0)
			{
				sideVerticalRebar.BendLength = num7;
			}
		}
	}

	private void Ol9s7w6LhPy(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null)
		{
			return;
		}
		ConfigStatusMessage = "";
		FoundationSlabConfigData foundationSlabConfigData = FoundationSlabConfigStorage.E0EijkdGODB(ConfigFolderPath, efj1Pjn2Mp6NNsuaeNp6_0.Mark);
		if (foundationSlabConfigData == null)
		{
			return;
		}
		try
		{
			((FoundationSlabModel)J7ysEe0VCUH).CoverTop = foundationSlabConfigData.CoverTop;
			((FoundationSlabModel)J7ysEe0VCUH).CoverBottom = foundationSlabConfigData.CoverBottom;
			((FoundationSlabModel)J7ysEe0VCUH).CoverSide = foundationSlabConfigData.CoverSide;
			((FoundationSlabModel)J7ysEe0VCUH).TopLayerName = foundationSlabConfigData.TopLayerName;
			((FoundationSlabModel)J7ysEe0VCUH).BottomLayerName = foundationSlabConfigData.BottomLayerName;
			((FoundationSlabModel)J7ysEe0VCUH).ReinforceLayerName = foundationSlabConfigData.ReinforceLayerName;
			((FoundationSlabModel)J7ysEe0VCUH).SideVerticalLayerName = foundationSlabConfigData.SideVerticalLayerName;
			((FoundationSlabModel)J7ysEe0VCUH).SideHorizontalLayerName = foundationSlabConfigData.SideHorizontalLayerName;
			((FoundationSlabModel)J7ysEe0VCUH).ConstructionLayerName = foundationSlabConfigData.ConstructionLayerName;
			efj1Pjn2Mp6NNsuaeNp6_0.IsTopSwap = foundationSlabConfigData.IsTopSwap;
			efj1Pjn2Mp6NNsuaeNp6_0.IsBottomSwap = foundationSlabConfigData.IsBottomSwap;
			foreach (FoundationRebarSetConfig JZ43rBXn5GJ in foundationSlabConfigData.TopRebarList)
			{
				FoundationRebarSetting foundationRebarSetting2 = ((FoundationSlabModel)J7ysEe0VCUH).TopRebarList.FirstOrDefault((FoundationRebarSetting x) => x.Direction == JZ43rBXn5GJ.Direction);
				if (foundationRebarSetting2 != null)
				{
					foundationRebarSetting2.Diameter = JZ43rBXn5GJ.Diameter;
					foundationRebarSetting2.Spacing = JZ43rBXn5GJ.Spacing;
					foundationRebarSetting2.BendEnabled = JZ43rBXn5GJ.BendEnabled;
					foundationRebarSetting2.BendLength = JZ43rBXn5GJ.BendLength;
					foundationRebarSetting2.BendLengthInner = ((!(JZ43rBXn5GJ.BendLengthInner <= 0.0) && JZ43rBXn5GJ.BendLengthInner != 1200.0) ? JZ43rBXn5GJ.BendLengthInner : 1800.0);
					foundationRebarSetting2.IsEnabled = JZ43rBXn5GJ.IsEnabled;
				}
			}
			foreach (FoundationRebarSetConfig lvX3rhLW5rF in foundationSlabConfigData.BottomRebarList)
			{
				FoundationRebarSetting foundationRebarSetting3 = ((FoundationSlabModel)J7ysEe0VCUH).BottomRebarList.FirstOrDefault((FoundationRebarSetting x) => x.Direction == lvX3rhLW5rF.Direction);
				if (foundationRebarSetting3 != null)
				{
					foundationRebarSetting3.Diameter = lvX3rhLW5rF.Diameter;
					foundationRebarSetting3.Spacing = lvX3rhLW5rF.Spacing;
					foundationRebarSetting3.BendEnabled = lvX3rhLW5rF.BendEnabled;
					foundationRebarSetting3.BendLength = lvX3rhLW5rF.BendLength;
					double num = YtUsO707DuQ(foundationRebarSetting3.Diameter);
					double num2 = Math.Round(40.0 * num, 0);
					foundationRebarSetting3.BendLengthInner = ((!(lvX3rhLW5rF.BendLengthInner <= 0.0) && lvX3rhLW5rF.BendLengthInner != 1200.0 && lvX3rhLW5rF.BendLengthInner != 640.0) ? lvX3rhLW5rF.BendLengthInner : num2);
					foundationRebarSetting3.IsEnabled = lvX3rhLW5rF.IsEnabled;
				}
			}
			if (((FoundationSlabModel)J7ysEe0VCUH).BottomReinforceList.Count == foundationSlabConfigData.BottomReinforceList.Count)
			{
				for (int num3 = 0; num3 < ((FoundationSlabModel)J7ysEe0VCUH).BottomReinforceList.Count; num3++)
				{
					FoundationReinforceZone foundationReinforceZone2 = ((FoundationSlabModel)J7ysEe0VCUH).BottomReinforceList[num3];
					FoundationReinforceConfig foundationReinforceConfig = foundationSlabConfigData.BottomReinforceList[num3];
					foundationReinforceZone2.ZoneName = foundationReinforceConfig.ZoneName;
					foundationReinforceZone2.ZoneLength = foundationReinforceConfig.ZoneLength;
					foundationReinforceZone2.ZoneWidth = foundationReinforceConfig.ZoneWidth;
					foundationReinforceZone2.IsXEnabled = foundationReinforceConfig.IsXEnabled;
					foundationReinforceZone2.DiameterX = foundationReinforceConfig.DiameterX;
					foundationReinforceZone2.IsYEnabled = foundationReinforceConfig.IsYEnabled;
					foundationReinforceZone2.DiameterY = foundationReinforceConfig.DiameterY;
					foundationReinforceZone2.Spacing = foundationReinforceConfig.Spacing;
					foundationReinforceZone2.IsEnabled = foundationReinforceConfig.IsEnabled;
				}
			}
			if (((FoundationSlabModel)J7ysEe0VCUH).SideVerticalRebarList.Count > 0 && foundationSlabConfigData.SideVerticalRebarList.Count > 0)
			{
				foreach (FoundationRebarSetConfig Mue3rQ20YnI in foundationSlabConfigData.SideVerticalRebarList)
				{
					FoundationRebarSetting foundationRebarSetting4 = ((FoundationSlabModel)J7ysEe0VCUH).SideVerticalRebarList.FirstOrDefault((FoundationRebarSetting x) => x.Direction == Mue3rQ20YnI.Direction);
					if (foundationRebarSetting4 != null)
					{
						foundationRebarSetting4.Diameter = Mue3rQ20YnI.Diameter;
						foundationRebarSetting4.Spacing = Mue3rQ20YnI.Spacing;
						foundationRebarSetting4.BendEnabled = Mue3rQ20YnI.BendEnabled;
						foundationRebarSetting4.BendLength = Mue3rQ20YnI.BendLength;
						foundationRebarSetting4.ShapeType = Mue3rQ20YnI.ShapeType;
						foundationRebarSetting4.IsEnabled = Mue3rQ20YnI.IsEnabled;
					}
				}
			}
			if (foundationSlabConfigData.SideHorizontalRebarList != null && foundationSlabConfigData.SideHorizontalRebarList.Count > 0)
			{
				FoundationRebarSetConfig foundationRebarSetConfig = foundationSlabConfigData.SideHorizontalRebarList.FirstOrDefault();
				FoundationRebarSetting foundationRebarSetting5 = ((FoundationSlabModel)J7ysEe0VCUH).SideHorizontalRebarList.FirstOrDefault();
				if (foundationRebarSetConfig != null && foundationRebarSetting5 != null)
				{
					foundationRebarSetting5.Diameter = foundationRebarSetConfig.Diameter;
					foundationRebarSetting5.Quantity = foundationRebarSetConfig.Quantity;
					foundationRebarSetting5.WingQuantity = foundationRebarSetConfig.WingQuantity;
					foundationRebarSetting5.DeepQuantity = foundationRebarSetConfig.DeepQuantity;
					foundationRebarSetting5.BendEnabled = foundationRebarSetConfig.BendEnabled;
					foundationRebarSetting5.BendLength = foundationRebarSetConfig.BendLength;
					foundationRebarSetting5.IsEnabled = foundationRebarSetConfig.IsEnabled;
				}
			}
			if (foundationSlabConfigData.ConstructionRebarList != null && foundationSlabConfigData.ConstructionRebarList.Count > 0)
			{
				FoundationConstructionConfig foundationConstructionConfig = foundationSlabConfigData.ConstructionRebarList.FirstOrDefault();
				FoundationChairSetting foundationChairSetting2 = ((FoundationSlabModel)J7ysEe0VCUH).ConstructionRebarList.FirstOrDefault();
				if (foundationConstructionConfig != null && foundationChairSetting2 != null)
				{
					foundationChairSetting2.Shape = foundationConstructionConfig.Shape;
					foundationChairSetting2.Diameter = foundationConstructionConfig.Diameter;
					bool flag = (foundationChairSetting2.IsAutoHeight = !(foundationConstructionConfig.Height > 0.0) || foundationConstructionConfig.Height == 200.0 || foundationConstructionConfig.Height == 500.0);
					zk5s498HUsS = true;
					try
					{
						foundationChairSetting2.Height = (flag ? eqlsOP4uLPl() : foundationConstructionConfig.Height);
					}
					finally
					{
						zk5s498HUsS = false;
					}
					foundationChairSetting2.Width = foundationConstructionConfig.Width;
					foundationChairSetting2.SpacingX = foundationConstructionConfig.SpacingX;
					foundationChairSetting2.SpacingY = foundationConstructionConfig.SpacingY;
					foundationChairSetting2.BendLength = foundationConstructionConfig.BendLength;
					foundationChairSetting2.IsEnabled = foundationConstructionConfig.IsEnabled;
				}
			}
			if (foundationSlabConfigData.OtherConstructionRebarList != null && foundationSlabConfigData.OtherConstructionRebarList.Count > 0)
			{
				FoundationOtherConstructionConfig foundationOtherConstructionConfig = foundationSlabConfigData.OtherConstructionRebarList.FirstOrDefault();
				FoundationMeshLayerSetting foundationMeshLayerSetting2 = ((FoundationSlabModel)J7ysEe0VCUH).OtherConstructionRebarList.FirstOrDefault();
				if (foundationOtherConstructionConfig != null && foundationMeshLayerSetting2 != null)
				{
					foundationMeshLayerSetting2.IsEnabled = foundationOtherConstructionConfig.IsEnabled;
					foundationMeshLayerSetting2.LayerQuantity = foundationOtherConstructionConfig.LayerQuantity;
					foundationMeshLayerSetting2.WingLayerQuantity = foundationOtherConstructionConfig.WingLayerQuantity;
					foundationMeshLayerSetting2.DeepLayerQuantity = foundationOtherConstructionConfig.DeepLayerQuantity;
					foundationMeshLayerSetting2.SpacingZ = foundationOtherConstructionConfig.SpacingZ ?? "400";
					foundationMeshLayerSetting2.DiameterX = foundationOtherConstructionConfig.DiameterX;
					foundationMeshLayerSetting2.DiameterY = foundationOtherConstructionConfig.DiameterY;
					foundationMeshLayerSetting2.Spacing = foundationOtherConstructionConfig.Spacing;
					foundationMeshLayerSetting2.BendLength = foundationOtherConstructionConfig.BendLength;
				}
			}
			if (foundationSlabConfigData.CoreRebarSettings != null && SelectedGroup?.CoreRebarSettings != null)
			{
				SelectedGroup.CoreRebarSettings.StepAnchorMode = foundationSlabConfigData.CoreRebarSettings.StepAnchorMode;
				SelectedGroup.CoreRebarSettings.StepTopDevelopmentMultiplier = foundationSlabConfigData.CoreRebarSettings.StepTopDevelopmentMultiplier;
				SelectedGroup.CoreRebarSettings.StepTopFixedLength = foundationSlabConfigData.CoreRebarSettings.StepTopFixedLength;
				SelectedGroup.CoreRebarSettings.PitAnchorMode = foundationSlabConfigData.CoreRebarSettings.PitAnchorMode;
				SelectedGroup.CoreRebarSettings.PitDevelopmentMultiplier = foundationSlabConfigData.CoreRebarSettings.PitDevelopmentMultiplier;
				SelectedGroup.CoreRebarSettings.PitFixedLength = foundationSlabConfigData.CoreRebarSettings.PitFixedLength;
			}
			ConfigStatusMessage = "(Đã tải cấu hình lưu)";
		}
		catch (Exception ex)
		{
			ConfigStatusMessage = "(Lỗi tải config: " + ex.Message + ")";
		}
	}

	private void HJ1s7QqcxO3(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0 != null && !WibsE9gytbl && !ex1sEqLfO8E && !SuppressAutoConfigLoad)
		{
			Ol9s7w6LhPy(efj1Pjn2Mp6NNsuaeNp6_0);
		}
	}

	public void Yu1s76rWb8v()
	{
		if (SelectedFoundation != null)
		{
			if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
			{
				ConfigFolderPath = FoundationSlabConfigStorage.RR8ij4GSjuL();
			}
			FoundationSlabConfigStorage.h8cijog2IMh(new FoundationSlabConfigData
			{
				Mark = SelectedFoundation.Mark,
				CoverTop = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop,
				CoverBottom = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom,
				CoverSide = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide,
				TopLayerName = ((FoundationSlabModel)J7ysEe0VCUH).TopLayerName,
				BottomLayerName = ((FoundationSlabModel)J7ysEe0VCUH).BottomLayerName,
				ReinforceLayerName = ((FoundationSlabModel)J7ysEe0VCUH).ReinforceLayerName,
				SideVerticalLayerName = ((FoundationSlabModel)J7ysEe0VCUH).SideVerticalLayerName,
				SideHorizontalLayerName = ((FoundationSlabModel)J7ysEe0VCUH).SideHorizontalLayerName,
				ConstructionLayerName = ((FoundationSlabModel)J7ysEe0VCUH).ConstructionLayerName,
				IsTopSwap = SelectedFoundation.IsTopSwap,
				IsBottomSwap = SelectedFoundation.IsBottomSwap,
				TopRebarList = ((FoundationSlabModel)J7ysEe0VCUH).TopRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
				{
					Direction = x.Direction,
					Diameter = x.Diameter,
					Spacing = x.Spacing,
					BendEnabled = x.BendEnabled,
					BendLength = x.BendLength,
					BendLengthInner = x.BendLengthInner,
					IsEnabled = x.IsEnabled
				}).ToList(),
				BottomRebarList = ((FoundationSlabModel)J7ysEe0VCUH).BottomRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
				{
					Direction = x.Direction,
					Diameter = x.Diameter,
					Spacing = x.Spacing,
					BendEnabled = x.BendEnabled,
					BendLength = x.BendLength,
					BendLengthInner = x.BendLengthInner,
					IsEnabled = x.IsEnabled
				}).ToList(),
				BottomReinforceList = ((FoundationSlabModel)J7ysEe0VCUH).BottomReinforceList.Select((FoundationReinforceZone x) => new FoundationReinforceConfig
				{
					ZoneName = x.ZoneName,
					ZoneLength = x.ZoneLength,
					ZoneWidth = x.ZoneWidth,
					IsXEnabled = x.IsXEnabled,
					DiameterX = x.DiameterX,
					IsYEnabled = x.IsYEnabled,
					DiameterY = x.DiameterY,
					Spacing = x.Spacing,
					IsEnabled = x.IsEnabled
				}).ToList(),
				SideVerticalRebarList = ((FoundationSlabModel)J7ysEe0VCUH).SideVerticalRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
				{
					Direction = x.Direction,
					Diameter = x.Diameter,
					Spacing = x.Spacing,
					BendEnabled = x.BendEnabled,
					BendLength = x.BendLength,
					IsEnabled = x.IsEnabled,
					ShapeType = x.ShapeType
				}).ToList(),
				SideHorizontalRebarList = ((FoundationSlabModel)J7ysEe0VCUH).SideHorizontalRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
				{
					Diameter = x.Diameter,
					Quantity = x.Quantity,
					BendEnabled = x.BendEnabled,
					BendLength = x.BendLength,
					IsEnabled = x.IsEnabled
				}).ToList(),
				ConstructionRebarList = ((FoundationSlabModel)J7ysEe0VCUH).ConstructionRebarList.Select((FoundationChairSetting x) => new FoundationConstructionConfig
				{
					Shape = x.Shape,
					Diameter = x.Diameter,
					Height = x.Height,
					Width = x.Width,
					SpacingX = x.SpacingX,
					SpacingY = x.SpacingY,
					BendLength = x.BendLength,
					IsEnabled = x.IsEnabled
				}).ToList(),
				OtherConstructionRebarList = ((FoundationSlabModel)J7ysEe0VCUH).OtherConstructionRebarList.Select((FoundationMeshLayerSetting x) => new FoundationOtherConstructionConfig
				{
					IsEnabled = x.IsEnabled,
					LayerQuantity = x.LayerQuantity,
					WingLayerQuantity = x.WingLayerQuantity,
					DeepLayerQuantity = x.DeepLayerQuantity,
					SpacingZ = x.SpacingZ,
					DiameterX = x.DiameterX,
					DiameterY = x.DiameterY,
					Spacing = x.Spacing,
					BendLength = x.BendLength
				}).ToList(),
				CoreRebarSettings = ((SelectedGroup?.CoreRebarSettings != null) ? new FoundationCoreRebarSettingsConfig
				{
					StepAnchorMode = SelectedGroup.CoreRebarSettings.StepAnchorMode,
					StepTopDevelopmentMultiplier = SelectedGroup.CoreRebarSettings.StepTopDevelopmentMultiplier,
					StepTopFixedLength = SelectedGroup.CoreRebarSettings.StepTopFixedLength,
					PitAnchorMode = SelectedGroup.CoreRebarSettings.PitAnchorMode,
					PitDevelopmentMultiplier = SelectedGroup.CoreRebarSettings.PitDevelopmentMultiplier,
					PitFixedLength = SelectedGroup.CoreRebarSettings.PitFixedLength
				} : null)
			}, ConfigFolderPath);
			ConfigStatusMessage = $"Đã lưu lúc {DateTime.Now:HH:mm:ss}";
		}
	}

	private void dlIs7r3Xcdc(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0 != null)
		{
			if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
			{
				ConfigFolderPath = FoundationSlabConfigStorage.RR8ij4GSjuL();
			}
			FoundationSlabConfigStorage.h8cijog2IMh(new FoundationSlabConfigData
			{
				Mark = efj1Pjn2Mp6NNsuaeNp6_0.Mark,
				CoverTop = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop,
				CoverBottom = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom,
				CoverSide = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide,
				TopLayerName = ((FoundationSlabModel)J7ysEe0VCUH).TopLayerName,
				BottomLayerName = ((FoundationSlabModel)J7ysEe0VCUH).BottomLayerName,
				ReinforceLayerName = ((FoundationSlabModel)J7ysEe0VCUH).ReinforceLayerName,
				SideVerticalLayerName = ((FoundationSlabModel)J7ysEe0VCUH).SideVerticalLayerName,
				SideHorizontalLayerName = ((FoundationSlabModel)J7ysEe0VCUH).SideHorizontalLayerName,
				ConstructionLayerName = ((FoundationSlabModel)J7ysEe0VCUH).ConstructionLayerName,
				IsTopSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsTopSwap,
				IsBottomSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsBottomSwap,
				TopRebarList = TopRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
				{
					Direction = x.Direction,
					Diameter = x.Diameter,
					Spacing = x.Spacing,
					BendEnabled = x.BendEnabled,
					BendLength = x.BendLength,
					BendLengthInner = x.BendLengthInner,
					IsEnabled = x.IsEnabled
				}).ToList(),
				BottomRebarList = BottomRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
				{
					Direction = x.Direction,
					Diameter = x.Diameter,
					Spacing = x.Spacing,
					BendEnabled = x.BendEnabled,
					BendLength = x.BendLength,
					BendLengthInner = x.BendLengthInner,
					IsEnabled = x.IsEnabled
				}).ToList(),
				BottomReinforceList = BottomReinforceList.Select((FoundationReinforceZone x) => new FoundationReinforceConfig
				{
					ZoneName = x.ZoneName,
					ZoneLength = x.ZoneLength,
					ZoneWidth = x.ZoneWidth,
					IsXEnabled = x.IsXEnabled,
					DiameterX = x.DiameterX,
					IsYEnabled = x.IsYEnabled,
					DiameterY = x.DiameterY,
					Spacing = x.Spacing,
					IsEnabled = x.IsEnabled
				}).ToList(),
				SideVerticalRebarList = SideVerticalRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
				{
					Direction = x.Direction,
					Diameter = x.Diameter,
					Spacing = x.Spacing,
					BendEnabled = x.BendEnabled,
					BendLength = x.BendLength,
					IsEnabled = x.IsEnabled,
					ShapeType = x.ShapeType
				}).ToList(),
				SideHorizontalRebarList = SideHorizontalRebarList.Select((FoundationRebarSetting x) => new FoundationRebarSetConfig
				{
					Diameter = x.Diameter,
					Quantity = x.Quantity,
					BendEnabled = x.BendEnabled,
					BendLength = x.BendLength,
					IsEnabled = x.IsEnabled
				}).ToList(),
				ConstructionRebarList = ConstructionRebarList.Select((FoundationChairSetting x) => new FoundationConstructionConfig
				{
					Shape = x.Shape,
					Diameter = x.Diameter,
					Height = x.Height,
					Width = x.Width,
					SpacingX = x.SpacingX,
					SpacingY = x.SpacingY,
					BendLength = x.BendLength,
					IsEnabled = x.IsEnabled
				}).ToList(),
				OtherConstructionRebarList = OtherConstructionRebarList.Select((FoundationMeshLayerSetting x) => new FoundationOtherConstructionConfig
				{
					IsEnabled = x.IsEnabled,
					LayerQuantity = x.LayerQuantity,
					WingLayerQuantity = x.WingLayerQuantity,
					DeepLayerQuantity = x.DeepLayerQuantity,
					SpacingZ = x.SpacingZ,
					DiameterX = x.DiameterX,
					DiameterY = x.DiameterY,
					Spacing = x.Spacing,
					BendLength = x.BendLength
				}).ToList(),
				CoreRebarSettings = ((SelectedGroup?.CoreRebarSettings == null) ? null : new FoundationCoreRebarSettingsConfig
				{
					StepAnchorMode = SelectedGroup.CoreRebarSettings.StepAnchorMode,
					StepTopDevelopmentMultiplier = SelectedGroup.CoreRebarSettings.StepTopDevelopmentMultiplier,
					StepTopFixedLength = SelectedGroup.CoreRebarSettings.StepTopFixedLength,
					PitAnchorMode = SelectedGroup.CoreRebarSettings.PitAnchorMode,
					PitDevelopmentMultiplier = SelectedGroup.CoreRebarSettings.PitDevelopmentMultiplier,
					PitFixedLength = SelectedGroup.CoreRebarSettings.PitFixedLength
				})
			}, ConfigFolderPath);
		}
	}

	private void r5Ns7X9wUV4()
	{
		if (SelectedFoundation != null && System.Windows.MessageBox.Show("Bạn có chắc muốn xóa cấu hình đã lưu cho " + SelectedFoundation.Mark + "?", Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			FoundationSlabConfigStorage.o8sijF7X6RV(ConfigFolderPath, SelectedFoundation.Mark);
			ConfigStatusMessage = "(Đã xóa cấu hình)";
		}
	}

	private void ebBs70YHORm()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (Directory.Exists(ConfigFolderPath))
		{
			folderBrowserDialog.SelectedPath = ConfigFolderPath;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
		}
	}

	public FoundationSlabDetailingViewModel(Document document_1, FoundationSlabModel foundationSlabModel_0, bool bool_41 = false, bool bool_42 = true)
	{
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0610: Expected Obj, but got Unknown
		QsjsELA8JSh = document_1;
		J7ysEe0VCUH = foundationSlabModel_0;
		u3gsEjUwvA7 = bool_41;
		SuppressAutoConfigLoad = !bool_42;
		xbys4lyd5Wv++;
		try
		{
			auXsECPNfJZ = new FoundationSlabDetailingHandler();
			Oa6sEiJ3vmY = ExternalEvent.Create(auXsECPNfJZ);
		}
		catch
		{
		}
		using (FoundationPerfLogger.ScxsXYUd3JT("  VM.LoadRebarTypes"))
		{
			HbXsORgJgCw();
		}
		FqysEpWrwy8 = new BeamRelayCommand((object object_6) =>
		{
			string text = object_6?.ToString();
			if (!IsTopSettingsExpanded || !(CurrentMode == text))
			{
				CurrentMode = text;
				IsTopSettingsExpanded = true;
			}
			else
			{
				IsTopSettingsExpanded = false;
			}
		});
		ToggleTopSettingsCommand = new BeamRelayCommand((object object_6) =>
		{
			IsTopSettingsExpanded = !IsTopSettingsExpanded;
		});
		yeisEtM3DP6 = new BeamRelayCommand((object object_6) =>
		{
			ConstructionSubTab = object_6?.ToString();
		});
		WmUsEz7iZKY = new BeamRelayCommand((object object_6) =>
		{
			IsFoundationListExpanded = !IsFoundationListExpanded;
		});
		wEJs4VcWOK1 = new BeamRelayCommand((object object_6) =>
		{
			ExecuteApply(object_6);
		});
		fUcs4nk46Ap = new BeamRelayCommand((object p) =>
		{
			(p as Window)?.Close();
		});
		FNss4sZtDx4 = new BeamRelayCommand((object object_6) =>
		{
			k8JsOvnBgVM();
		});
		SelectAllFoundationsCommand = new BeamRelayCommand((object object_6) =>
		{
			fTksOCD3tWE(bool_41: true);
		});
		UnselectAllFoundationsCommand = new BeamRelayCommand((object object_6) =>
		{
			fTksOCD3tWE(bool_41: false);
		});
		V4Ls4HdvZkn = new BeamRelayCommand((object object_6) =>
		{
			Iqss75aZ6s8();
		});
		sFTs4Ul2y0g = new BeamRelayCommand((object object_6) =>
		{
			lLys7E8ig4s();
		});
		zvfs4LV2209 = new BeamRelayCommand((object object_6) =>
		{
			Qous71NXIal();
		});
		ApplyQuickLayoutFromTabCommand = new BeamRelayCommand((object object_6) =>
		{
			zcps7K1Ou0f();
		});
		SwitchToQuickLayoutCommand = new BeamRelayCommand((object object_6) =>
		{
			SelectedLeftTabIndex = 1;
		});
		SwitchToListCommand = new BeamRelayCommand((object object_6) =>
		{
			SelectedLeftTabIndex = 0;
		});
		EN3s4CsFpsU = new BeamRelayCommand((object object_6) =>
		{
			uuos7uWOKl9(object_6);
		});
		JHisETQwcJ3 = new BeamRelayCommand((object object_6) =>
		{
			ebBs70YHORm();
		});
		XAbsE3FT0rp = new BeamRelayCommand((object object_6) =>
		{
			Yu1s76rWb8v();
		});
		eKpsEZdquQg = new BeamRelayCommand((object object_6) =>
		{
			r5Ns7X9wUV4();
		});
		pr0s7fhXN9U();
		Toss7gU3jS8();
		t2Vs7IxF2Zv();
		KGqsEx13qwS = new DispatcherTimer();
		KGqsEx13qwS.Interval = TimeSpan.FromMilliseconds(150.0);
		KGqsEx13qwS.Tick += (object? sender, EventArgs e) =>
		{
			KGqsEx13qwS.Stop();
			k8JsOvnBgVM();
		};
		using (FoundationPerfLogger.ScxsXYUd3JT("  VM.InitShopDrawingAndTemplates"))
		{
			PTEs5Wkyv2a();
		}
		using (FoundationPerfLogger.ScxsXYUd3JT("  VM.PopulateFoundationListItems"))
		{
			dkLsOxgZMEP(bool_42 && !SuppressAutoConfigLoad);
		}
		if (((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups.Count > 0)
		{
			SelectedGroup = ((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups[0];
			FoundationTreeItem foundationTreeItem = FoundationListItems.FirstOrDefault();
			if (foundationTreeItem != null)
			{
				SelectedRow = foundationTreeItem;
			}
		}
		xbys4lyd5Wv = 0;
		using (FoundationPerfLogger.ScxsXYUd3JT("  VM.UpdateAllCanvas (initial)"))
		{
			k8JsOvnBgVM();
		}
	}

	public void Ulks72b85BH()
	{
		cIos4MBGM09 = true;
		DispatcherTimer kGqsEx13qwS = KGqsEx13qwS;
		if (kGqsEx13qwS != null)
		{
			kGqsEx13qwS.Stop();
		}
		try
		{
			if (mXLsKKrOi2L != null)
			{
				((Window)mXLsKKrOi2L).Close();
				mXLsKKrOi2L = null;
			}
		}
		catch
		{
		}
	}

	private void pr0s7fhXN9U()
	{
		FoundationSlabGlobalSettings foundationSlabGlobalSettings = FoundationSlabConfigStorage.p4fijKL2ywl();
		if (string.IsNullOrEmpty(foundationSlabGlobalSettings.ConfigFolderPath))
		{
			ConfigFolderPath = FoundationSlabConfigStorage.RR8ij4GSjuL();
		}
		else
		{
			ConfigFolderPath = foundationSlabGlobalSettings.ConfigFolderPath;
		}
	}

	private void t2Vs7IxF2Zv()
	{
		foreach (FoundationRebarSetting topRebar in TopRebarList)
		{
			topRebar.PropertyChanged += l4vs7kVVbPs;
		}
		foreach (FoundationRebarSetting bottomRebar in BottomRebarList)
		{
			bottomRebar.PropertyChanged += l4vs7kVVbPs;
		}
		TopRebarList.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (e.NewItems != null)
			{
				foreach (FoundationRebarSetting newItem in e.NewItems)
				{
					newItem.PropertyChanged += l4vs7kVVbPs;
				}
			}
			hQIs7obfkhR();
		};
		BottomRebarList.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (e.NewItems != null)
			{
				foreach (FoundationRebarSetting newItem2 in e.NewItems)
				{
					newItem2.PropertyChanged += l4vs7kVVbPs;
				}
			}
			hQIs7obfkhR();
		};
		BottomReinforceList.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (e.NewItems != null)
			{
				foreach (FoundationReinforceZone newItem3 in e.NewItems)
				{
					newItem3.PropertyChanged += lCEs7AWK2sK;
				}
			}
			hQIs7obfkhR();
		};
		foreach (FoundationReinforceZone bottomReinforce in BottomReinforceList)
		{
			bottomReinforce.PropertyChanged += lCEs7AWK2sK;
		}
		SideHorizontalRebarList.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (e.NewItems != null)
			{
				foreach (FoundationRebarSetting newItem4 in e.NewItems)
				{
					newItem4.PropertyChanged += l4vs7kVVbPs;
				}
			}
			hQIs7obfkhR();
		};
		foreach (FoundationRebarSetting sideHorizontalRebar in SideHorizontalRebarList)
		{
			sideHorizontalRebar.PropertyChanged += l4vs7kVVbPs;
		}
		SideVerticalRebarList.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (e.NewItems != null)
			{
				foreach (FoundationRebarSetting newItem5 in e.NewItems)
				{
					newItem5.PropertyChanged += l4vs7kVVbPs;
				}
			}
			hQIs7obfkhR();
		};
		foreach (FoundationRebarSetting sideVerticalRebar in SideVerticalRebarList)
		{
			sideVerticalRebar.PropertyChanged += l4vs7kVVbPs;
		}
		ConstructionRebarList.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (e.NewItems != null)
			{
				foreach (FoundationChairSetting newItem6 in e.NewItems)
				{
					newItem6.PropertyChanged += dbps7FVcV3T;
				}
			}
			hQIs7obfkhR();
		};
		foreach (FoundationChairSetting constructionRebar in ConstructionRebarList)
		{
			constructionRebar.PropertyChanged += dbps7FVcV3T;
		}
		OtherConstructionRebarList.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (e.NewItems != null)
			{
				foreach (FoundationMeshLayerSetting newItem7 in e.NewItems)
				{
					newItem7.PropertyChanged += CWWs7YTMLOK;
				}
			}
			hQIs7obfkhR();
		};
		foreach (FoundationMeshLayerSetting otherConstructionRebar in OtherConstructionRebarList)
		{
			otherConstructionRebar.PropertyChanged += CWWs7YTMLOK;
		}
		((ObservableObject)J7ysEe0VCUH).PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			hQIs7obfkhR();
		};
	}

	private void bcAs7yg93VU(FoundationStepAnchorSettings foundationStepAnchorSettings_0)
	{
		if (LbGsEmuQs5B != null)
		{
			((ObservableObject)LbGsEmuQs5B).PropertyChanged -= Mfgs7S929M6;
		}
		LbGsEmuQs5B = foundationStepAnchorSettings_0;
		if (LbGsEmuQs5B != null)
		{
			((ObservableObject)LbGsEmuQs5B).PropertyChanged += Mfgs7S929M6;
		}
	}

	private void Mfgs7S929M6(object sender, PropertyChangedEventArgs e)
	{
		KNMsOVaSSrG();
		hQIs7obfkhR();
	}

	private void iops7WnvmZ0(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
	}

	private void fxGs78ES8Al(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
	}

	private void Iqss75aZ6s8()
	{
		if (SelectedGroup == null)
		{
			return;
		}
		List<FoundationRebarSetting> source = TopRebarList.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()).ToList();
		List<FoundationRebarSetting> source2 = BottomRebarList.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()).ToList();
		List<FoundationReinforceZone> source3 = BottomReinforceList.Select((FoundationReinforceZone x) => x.vMknfdEeM6W()).ToList();
		List<FoundationRebarSetting> source4 = SideVerticalRebarList.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()).ToList();
		List<FoundationRebarSetting> source5 = SideHorizontalRebarList.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()).ToList();
		List<FoundationChairSetting> source6 = ConstructionRebarList.Select((FoundationChairSetting x) => x.kn7nIlwQIQb()).ToList();
		int num = 0;
		foreach (FoundationGroupModel foundationGroup in ((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups)
		{
			if (foundationGroup == SelectedGroup)
			{
				continue;
			}
			foundationGroup.TopRebarList = new ObservableCollection<FoundationRebarSetting>(source.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()));
			foundationGroup.BottomRebarList = new ObservableCollection<FoundationRebarSetting>(source2.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()));
			foundationGroup.BottomReinforceList = new ObservableCollection<FoundationReinforceZone>(source3.Select((FoundationReinforceZone x) => x.vMknfdEeM6W()));
			foundationGroup.SideVerticalRebarList = new ObservableCollection<FoundationRebarSetting>(source4.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()));
			foundationGroup.SideHorizontalRebarList = new ObservableCollection<FoundationRebarSetting>(source5.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()));
			foundationGroup.ConstructionRebarList = new ObservableCollection<FoundationChairSetting>(source6.Select((FoundationChairSetting x) => x.kn7nIlwQIQb()));
			foundationGroup.OtherConstructionRebarList = new ObservableCollection<FoundationMeshLayerSetting>(OtherConstructionRebarList.Select((FoundationMeshLayerSetting x) => x.YbrnyPikfXR()));
			foundationGroup.CoreRebarSettings = SelectedGroup.CoreRebarSettings.vM0nyHi60Jh();
			foreach (FoundationItemModel foundation in foundationGroup.Foundations)
			{
				cu7s7ppLttg(foundation, foundationGroup);
			}
			num++;
		}
		System.Windows.MessageBox.Show($"Đã sao chép thiết lập cho {num} nhóm khác.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void uuos7uWOKl9(object object_6)
	{
		try
		{
			FoundationFamilyGuideWindow foundationFamilyGuideWindow = new FoundationFamilyGuideWindow
			{
				DetectionInfo = DetectionInfo
			};
			xkTs55o7cxx(foundationFamilyGuideWindow);
			foundationFamilyGuideWindow.ShowDialog();
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(ex.Message, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void Qous71NXIal()
	{
		FoundationDetailingSettings foundationDetailingSettings = FoundationDetailingConfigStorage.hXXsLkBcOWP();
		FoundationBulkRebarViewModel foundationBulkRebarViewModel2 = new FoundationBulkRebarViewModel(new ObservableCollection<string>(BarDiameters))
		{
			ApplyTop = foundationDetailingSettings.QuickApplyTop,
			TopXDiameter = foundationDetailingSettings.QuickTopXDiameter,
			TopXSpacing = foundationDetailingSettings.QuickTopXSpacing,
			TopYDiameter = foundationDetailingSettings.QuickTopYDiameter,
			TopYSpacing = foundationDetailingSettings.QuickTopYSpacing,
			TopBendLength = foundationDetailingSettings.QuickTopBendLength,
			ApplyBottom = foundationDetailingSettings.QuickApplyBottom,
			BottomXDiameter = foundationDetailingSettings.QuickBottomXDiameter,
			BottomXSpacing = foundationDetailingSettings.QuickBottomXSpacing,
			BottomYDiameter = foundationDetailingSettings.QuickBottomYDiameter,
			BottomYSpacing = foundationDetailingSettings.QuickBottomYSpacing,
			BottomBendLength = foundationDetailingSettings.QuickBottomBendLength,
			ApplyReinforce = foundationDetailingSettings.QuickApplyReinforce,
			ReinforceDiameter = foundationDetailingSettings.QuickReinforceDiameter,
			ReinforceSpacing = foundationDetailingSettings.QuickReinforceSpacing,
			ApplySideV = foundationDetailingSettings.QuickApplySideV,
			SideVDiameter = foundationDetailingSettings.QuickSideVDiameter,
			SideVSpacing = foundationDetailingSettings.QuickSideVSpacing,
			SideVBendLength = foundationDetailingSettings.QuickSideVBendLength,
			ApplySideH = foundationDetailingSettings.QuickApplySideH,
			SideHDiameter = foundationDetailingSettings.QuickSideHDiameter,
			SideHQuantity = foundationDetailingSettings.QuickSideHQuantity,
			ApplyConst = foundationDetailingSettings.QuickApplyConst,
			ConstDiameter = foundationDetailingSettings.QuickConstDiameter,
			ConstSpacing = foundationDetailingSettings.QuickConstSpacing,
			ConstShape = foundationDetailingSettings.QuickConstShape,
			ApplyOtherConst = foundationDetailingSettings.QuickApplyOtherConst,
			OtherConstDiameterX = foundationDetailingSettings.QuickOtherConstDiameterX,
			OtherConstDiameterY = foundationDetailingSettings.QuickOtherConstDiameterY,
			OtherConstSpacing = foundationDetailingSettings.QuickOtherConstSpacing,
			OtherConstBendLength = foundationDetailingSettings.QuickOtherConstBendLength,
			SideHBendLength = foundationDetailingSettings.QuickSideHBendLength,
			ConstBendLength = foundationDetailingSettings.QuickConstBendLength
		};
		foreach (FoundationGroupModel foundationGroup in ((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups)
		{
			foundationBulkRebarViewModel2.FoundationGroups.Add(new FoundationSelectableItem
			{
				Name = foundationGroup.Name,
				Index = ((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups.IndexOf(foundationGroup),
				IsSelected = (foundationGroup == SelectedGroup)
			});
		}
		FoundationQuickLayoutWindow foundationQuickLayoutWindow = new FoundationQuickLayoutWindow
		{
			DataContext = foundationBulkRebarViewModel2
		};
		xkTs55o7cxx(foundationQuickLayoutWindow);
		foundationQuickLayoutWindow.ShowDialog();
		if (foundationBulkRebarViewModel2.IsConfirmed)
		{
			foundationDetailingSettings.QuickApplyTop = foundationBulkRebarViewModel2.ApplyTop;
			foundationDetailingSettings.QuickTopXDiameter = foundationBulkRebarViewModel2.TopXDiameter;
			foundationDetailingSettings.QuickTopXSpacing = foundationBulkRebarViewModel2.TopXSpacing;
			foundationDetailingSettings.QuickTopYDiameter = foundationBulkRebarViewModel2.TopYDiameter;
			foundationDetailingSettings.QuickTopYSpacing = foundationBulkRebarViewModel2.TopYSpacing;
			foundationDetailingSettings.QuickTopBendLength = foundationBulkRebarViewModel2.TopBendLength;
			foundationDetailingSettings.QuickApplyBottom = foundationBulkRebarViewModel2.ApplyBottom;
			foundationDetailingSettings.QuickBottomXDiameter = foundationBulkRebarViewModel2.BottomXDiameter;
			foundationDetailingSettings.QuickBottomXSpacing = foundationBulkRebarViewModel2.BottomXSpacing;
			foundationDetailingSettings.QuickBottomYDiameter = foundationBulkRebarViewModel2.BottomYDiameter;
			foundationDetailingSettings.QuickBottomYSpacing = foundationBulkRebarViewModel2.BottomYSpacing;
			foundationDetailingSettings.QuickBottomBendLength = foundationBulkRebarViewModel2.BottomBendLength;
			foundationDetailingSettings.QuickApplyReinforce = foundationBulkRebarViewModel2.ApplyReinforce;
			foundationDetailingSettings.QuickReinforceDiameter = foundationBulkRebarViewModel2.ReinforceDiameter;
			foundationDetailingSettings.QuickReinforceSpacing = foundationBulkRebarViewModel2.ReinforceSpacing;
			foundationDetailingSettings.QuickApplySideV = foundationBulkRebarViewModel2.ApplySideV;
			foundationDetailingSettings.QuickSideVDiameter = foundationBulkRebarViewModel2.SideVDiameter;
			foundationDetailingSettings.QuickSideVSpacing = foundationBulkRebarViewModel2.SideVSpacing;
			foundationDetailingSettings.QuickSideVBendLength = foundationBulkRebarViewModel2.SideVBendLength;
			foundationDetailingSettings.QuickApplySideH = foundationBulkRebarViewModel2.ApplySideH;
			foundationDetailingSettings.QuickSideHDiameter = foundationBulkRebarViewModel2.SideHDiameter;
			foundationDetailingSettings.QuickSideHQuantity = foundationBulkRebarViewModel2.SideHQuantity;
			foundationDetailingSettings.QuickSideHBendLength = foundationBulkRebarViewModel2.SideHBendLength;
			foundationDetailingSettings.QuickApplyConst = foundationBulkRebarViewModel2.ApplyConst;
			foundationDetailingSettings.QuickConstDiameter = foundationBulkRebarViewModel2.ConstDiameter;
			foundationDetailingSettings.QuickConstSpacing = foundationBulkRebarViewModel2.ConstSpacing;
			foundationDetailingSettings.QuickConstShape = foundationBulkRebarViewModel2.ConstShape;
			foundationDetailingSettings.QuickConstBendLength = foundationBulkRebarViewModel2.ConstBendLength;
			foundationDetailingSettings.QuickApplyOtherConst = foundationBulkRebarViewModel2.ApplyOtherConst;
			foundationDetailingSettings.QuickOtherConstDiameterX = foundationBulkRebarViewModel2.OtherConstDiameterX;
			foundationDetailingSettings.QuickOtherConstDiameterY = foundationBulkRebarViewModel2.OtherConstDiameterY;
			foundationDetailingSettings.QuickOtherConstSpacing = foundationBulkRebarViewModel2.OtherConstSpacing;
			foundationDetailingSettings.QuickOtherConstBendLength = foundationBulkRebarViewModel2.OtherConstBendLength;
			FoundationDetailingConfigStorage.DjBsLoVrcYp(foundationDetailingSettings);
			eEfs7qWSftd(foundationBulkRebarViewModel2);
		}
	}

	internal void U9fs77NIams(FoundationGroupModel foundationGroupModel_1)
	{
		if (foundationGroupModel_1 != null)
		{
			O9IsEySFUpH = foundationGroupModel_1;
			bcAs7yg93VU(foundationGroupModel_1.CoreRebarSettings);
			OnPropertyChanged("SelectedGroup");
			OnPropertyChanged("CoreRebarSettings");
			dSss1sqPaVL(foundationGroupModel_1);
		}
	}

	internal void Xurs7OLu7Y7(FoundationBulkRebarViewModel foundationBulkRebarViewModel_1)
	{
		if (foundationBulkRebarViewModel_1 != null)
		{
			eEfs7qWSftd(foundationBulkRebarViewModel_1);
		}
	}

	private void eEfs7qWSftd(FoundationBulkRebarViewModel foundationBulkRebarViewModel_1)
	{
		WibsE9gytbl = true;
		try
		{
			foreach (FoundationSelectableItem item in foundationBulkRebarViewModel_1.FoundationGroups.Where((FoundationSelectableItem g) => g.IsSelected))
			{
				FoundationGroupModel foundationGroupModel2 = ((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups[item.Index];
				if (foundationBulkRebarViewModel_1.ApplyTop)
				{
					if (foundationGroupModel2.TopRebarList.Count == 0)
					{
						foundationGroupModel2.TopRebarList.Add(new FoundationRebarSetting
						{
							Layer = FoundationRebarLayer.Top,
							Direction = "X"
						});
						foundationGroupModel2.TopRebarList.Add(new FoundationRebarSetting
						{
							Layer = FoundationRebarLayer.Top,
							Direction = "Y"
						});
					}
					else if (foundationGroupModel2.TopRebarList.Count == 1)
					{
						string direction = ((!(foundationGroupModel2.TopRebarList[0].Direction == "X")) ? "X" : "Y");
						foundationGroupModel2.TopRebarList.Add(new FoundationRebarSetting
						{
							Layer = FoundationRebarLayer.Top,
							Direction = direction
						});
					}
					foreach (FoundationRebarSetting topRebar in foundationGroupModel2.TopRebarList)
					{
						if (topRebar.Direction == "X")
						{
							topRebar.Diameter = foundationBulkRebarViewModel_1.TopXDiameter;
							topRebar.Spacing = foundationBulkRebarViewModel_1.TopXSpacing;
						}
						else
						{
							topRebar.Diameter = foundationBulkRebarViewModel_1.TopYDiameter;
							topRebar.Spacing = foundationBulkRebarViewModel_1.TopYSpacing;
						}
						topRebar.BendLength = foundationBulkRebarViewModel_1.TopBendLength;
						topRebar.BendEnabled = foundationBulkRebarViewModel_1.TopBendLength > 0.0;
						topRebar.IsEnabled = true;
					}
				}
				else
				{
					foreach (FoundationRebarSetting topRebar2 in foundationGroupModel2.TopRebarList)
					{
						topRebar2.IsEnabled = false;
					}
				}
				if (!foundationBulkRebarViewModel_1.ApplyBottom)
				{
					foreach (FoundationRebarSetting bottomRebar in foundationGroupModel2.BottomRebarList)
					{
						bottomRebar.IsEnabled = false;
					}
				}
				else
				{
					if (foundationGroupModel2.BottomRebarList.Count == 0)
					{
						foundationGroupModel2.BottomRebarList.Add(new FoundationRebarSetting
						{
							Layer = FoundationRebarLayer.Bottom,
							Direction = "X"
						});
						foundationGroupModel2.BottomRebarList.Add(new FoundationRebarSetting
						{
							Layer = FoundationRebarLayer.Bottom,
							Direction = "Y"
						});
					}
					else if (foundationGroupModel2.BottomRebarList.Count == 1)
					{
						string direction2 = ((!(foundationGroupModel2.BottomRebarList[0].Direction == "X")) ? "X" : "Y");
						foundationGroupModel2.BottomRebarList.Add(new FoundationRebarSetting
						{
							Layer = FoundationRebarLayer.Bottom,
							Direction = direction2
						});
					}
					foreach (FoundationRebarSetting bottomRebar2 in foundationGroupModel2.BottomRebarList)
					{
						if (bottomRebar2.Direction == "X")
						{
							bottomRebar2.Diameter = foundationBulkRebarViewModel_1.BottomXDiameter;
							bottomRebar2.Spacing = foundationBulkRebarViewModel_1.BottomXSpacing;
						}
						else
						{
							bottomRebar2.Diameter = foundationBulkRebarViewModel_1.BottomYDiameter;
							bottomRebar2.Spacing = foundationBulkRebarViewModel_1.BottomYSpacing;
						}
						bottomRebar2.BendLength = foundationBulkRebarViewModel_1.BottomBendLength;
						bottomRebar2.BendEnabled = foundationBulkRebarViewModel_1.BottomBendLength > 0.0;
						bottomRebar2.IsEnabled = true;
					}
				}
				if (!foundationBulkRebarViewModel_1.ApplyReinforce)
				{
					foreach (FoundationReinforceZone bottomReinforce in foundationGroupModel2.BottomReinforceList)
					{
						bottomReinforce.IsEnabled = false;
					}
				}
				else
				{
					if (foundationGroupModel2.BottomReinforceList.Count == 0)
					{
						foundationGroupModel2.BottomReinforceList.Add(new FoundationReinforceZone
						{
							ZoneName = "GC1",
							ZoneLength = Math.Max(1000.0, foundationGroupModel2.Length * 0.5),
							ZoneWidth = Math.Max(1000.0, foundationGroupModel2.Width * 0.5),
							IsXEnabled = true,
							DiameterX = foundationBulkRebarViewModel_1.ReinforceDiameter,
							IsYEnabled = true,
							DiameterY = foundationBulkRebarViewModel_1.ReinforceDiameter,
							Spacing = foundationBulkRebarViewModel_1.ReinforceSpacing,
							IsEnabled = true
						});
					}
					foreach (FoundationReinforceZone bottomReinforce2 in foundationGroupModel2.BottomReinforceList)
					{
						bottomReinforce2.DiameterX = foundationBulkRebarViewModel_1.ReinforceDiameter;
						bottomReinforce2.DiameterY = foundationBulkRebarViewModel_1.ReinforceDiameter;
						bottomReinforce2.Spacing = foundationBulkRebarViewModel_1.ReinforceSpacing;
						bottomReinforce2.IsEnabled = true;
					}
				}
				if (!foundationBulkRebarViewModel_1.ApplySideV)
				{
					foreach (FoundationRebarSetting sideVerticalRebar in foundationGroupModel2.SideVerticalRebarList)
					{
						sideVerticalRebar.IsEnabled = false;
					}
				}
				else
				{
					if (foundationGroupModel2.SideVerticalRebarList.Count == 0)
					{
						foundationGroupModel2.SideVerticalRebarList.Add(new FoundationRebarSetting
						{
							Layer = FoundationRebarLayer.SideVertical,
							Direction = "X",
							Diameter = foundationBulkRebarViewModel_1.SideVDiameter,
							Spacing = foundationBulkRebarViewModel_1.SideVSpacing,
							BendLength = foundationBulkRebarViewModel_1.SideVBendLength,
							BendEnabled = (foundationBulkRebarViewModel_1.SideVBendLength > 0.0),
							IsEnabled = true
						});
						foundationGroupModel2.SideVerticalRebarList.Add(new FoundationRebarSetting
						{
							Layer = FoundationRebarLayer.SideVertical,
							Direction = "Y",
							Diameter = foundationBulkRebarViewModel_1.SideVDiameter,
							Spacing = foundationBulkRebarViewModel_1.SideVSpacing,
							BendLength = foundationBulkRebarViewModel_1.SideVBendLength,
							BendEnabled = (foundationBulkRebarViewModel_1.SideVBendLength > 0.0),
							IsEnabled = true
						});
					}
					foreach (FoundationRebarSetting sideVerticalRebar2 in foundationGroupModel2.SideVerticalRebarList)
					{
						sideVerticalRebar2.Diameter = foundationBulkRebarViewModel_1.SideVDiameter;
						sideVerticalRebar2.Spacing = foundationBulkRebarViewModel_1.SideVSpacing;
						sideVerticalRebar2.BendLength = foundationBulkRebarViewModel_1.SideVBendLength;
						sideVerticalRebar2.BendEnabled = foundationBulkRebarViewModel_1.SideVBendLength > 0.0;
						sideVerticalRebar2.IsEnabled = true;
					}
				}
				if (!foundationBulkRebarViewModel_1.ApplySideH)
				{
					foreach (FoundationRebarSetting sideHorizontalRebar in foundationGroupModel2.SideHorizontalRebarList)
					{
						sideHorizontalRebar.IsEnabled = false;
					}
				}
				else
				{
					if (foundationGroupModel2.SideHorizontalRebarList.Count == 0)
					{
						foundationGroupModel2.SideHorizontalRebarList.Add(new FoundationRebarSetting
						{
							Layer = FoundationRebarLayer.SideHorizontal,
							Direction = "All",
							Diameter = foundationBulkRebarViewModel_1.SideHDiameter,
							Quantity = foundationBulkRebarViewModel_1.SideHQuantity,
							WingQuantity = foundationBulkRebarViewModel_1.SideHQuantity,
							BendLength = foundationBulkRebarViewModel_1.SideHBendLength,
							BendEnabled = (foundationBulkRebarViewModel_1.SideHBendLength > 0.0),
							IsEnabled = true
						});
					}
					foreach (FoundationRebarSetting sideHorizontalRebar2 in foundationGroupModel2.SideHorizontalRebarList)
					{
						sideHorizontalRebar2.Diameter = foundationBulkRebarViewModel_1.SideHDiameter;
						sideHorizontalRebar2.Quantity = foundationBulkRebarViewModel_1.SideHQuantity;
						sideHorizontalRebar2.WingQuantity = foundationBulkRebarViewModel_1.SideHQuantity;
						sideHorizontalRebar2.BendLength = foundationBulkRebarViewModel_1.SideHBendLength;
						sideHorizontalRebar2.BendEnabled = foundationBulkRebarViewModel_1.SideHBendLength > 0.0;
						sideHorizontalRebar2.IsEnabled = true;
					}
				}
				if (foundationBulkRebarViewModel_1.ApplyConst)
				{
					if (foundationGroupModel2.ConstructionRebarList.Count == 0)
					{
						foundationGroupModel2.ConstructionRebarList.Add(new FoundationChairSetting
						{
							Diameter = foundationBulkRebarViewModel_1.ConstDiameter,
							SpacingX = foundationBulkRebarViewModel_1.ConstSpacing,
							SpacingY = foundationBulkRebarViewModel_1.ConstSpacing,
							Shape = foundationBulkRebarViewModel_1.ConstShape,
							BendLength = foundationBulkRebarViewModel_1.ConstBendLength,
							BendEnabled = (foundationBulkRebarViewModel_1.ConstBendLength > 0.0),
							IsEnabled = true
						});
					}
					bool flag = true;
					foreach (FoundationChairSetting constructionRebar in foundationGroupModel2.ConstructionRebarList)
					{
						if (!flag)
						{
							constructionRebar.IsEnabled = false;
							continue;
						}
						constructionRebar.Diameter = foundationBulkRebarViewModel_1.ConstDiameter;
						constructionRebar.SpacingX = foundationBulkRebarViewModel_1.ConstSpacing;
						constructionRebar.SpacingY = foundationBulkRebarViewModel_1.ConstSpacing;
						constructionRebar.Shape = foundationBulkRebarViewModel_1.ConstShape;
						constructionRebar.BendLength = foundationBulkRebarViewModel_1.ConstBendLength;
						constructionRebar.BendEnabled = foundationBulkRebarViewModel_1.ConstBendLength > 0.0;
						constructionRebar.IsEnabled = true;
						flag = false;
					}
				}
				else
				{
					foreach (FoundationChairSetting constructionRebar2 in foundationGroupModel2.ConstructionRebarList)
					{
						constructionRebar2.IsEnabled = false;
					}
				}
				if (!foundationBulkRebarViewModel_1.ApplyOtherConst)
				{
					foreach (FoundationMeshLayerSetting otherConstructionRebar in foundationGroupModel2.OtherConstructionRebarList)
					{
						otherConstructionRebar.IsEnabled = false;
					}
				}
				else
				{
					if (foundationGroupModel2.OtherConstructionRebarList.Count == 0)
					{
						foundationGroupModel2.OtherConstructionRebarList.Add(new FoundationMeshLayerSetting
						{
							LayerQuantity = 1,
							WingLayerQuantity = 2,
							DeepLayerQuantity = 3,
							SpacingZ = "400",
							DiameterX = foundationBulkRebarViewModel_1.OtherConstDiameterX,
							DiameterY = foundationBulkRebarViewModel_1.OtherConstDiameterY,
							Spacing = foundationBulkRebarViewModel_1.OtherConstSpacing,
							BendLength = foundationBulkRebarViewModel_1.OtherConstBendLength,
							BendEnabled = (foundationBulkRebarViewModel_1.OtherConstBendLength > 0.0),
							IsEnabled = true
						});
					}
					foreach (FoundationMeshLayerSetting otherConstructionRebar2 in foundationGroupModel2.OtherConstructionRebarList)
					{
						otherConstructionRebar2.DiameterX = foundationBulkRebarViewModel_1.OtherConstDiameterX;
						otherConstructionRebar2.DiameterY = foundationBulkRebarViewModel_1.OtherConstDiameterY;
						otherConstructionRebar2.Spacing = foundationBulkRebarViewModel_1.OtherConstSpacing;
						otherConstructionRebar2.BendLength = foundationBulkRebarViewModel_1.OtherConstBendLength;
						otherConstructionRebar2.BendEnabled = foundationBulkRebarViewModel_1.OtherConstBendLength > 0.0;
						otherConstructionRebar2.IsEnabled = true;
					}
				}
				foreach (FoundationItemModel foundation in foundationGroupModel2.Foundations)
				{
					cu7s7ppLttg(foundation, foundationGroupModel2);
				}
			}
			if (SelectedGroup != null)
			{
				aWwsOcHj9gQ(SelectedGroup, null);
			}
			dkLsOxgZMEP(bool_41: false);
			k8JsOvnBgVM();
		}
		finally
		{
			WibsE9gytbl = false;
		}
	}

	private void Toss7gU3jS8()
	{
		FoundationDetailingSettings foundationDetailingSettings = FoundationDetailingConfigStorage.hXXsLkBcOWP();
		QuickLayoutVm = new FoundationBulkRebarViewModel(new ObservableCollection<string>(BarDiameters))
		{
			ApplyTop = foundationDetailingSettings.QuickApplyTop,
			TopXDiameter = (foundationDetailingSettings.QuickTopXDiameter ?? BarDiameters.FirstOrDefault((string d) => d.Contains("16")) ?? BarDiameters.FirstOrDefault()),
			TopXSpacing = ((foundationDetailingSettings.QuickTopXSpacing <= 0.0) ? 200.0 : foundationDetailingSettings.QuickTopXSpacing),
			TopYDiameter = (foundationDetailingSettings.QuickTopYDiameter ?? BarDiameters.FirstOrDefault((string d) => d.Contains("16")) ?? BarDiameters.FirstOrDefault()),
			TopYSpacing = ((foundationDetailingSettings.QuickTopYSpacing <= 0.0) ? 200.0 : foundationDetailingSettings.QuickTopYSpacing),
			TopBendLength = foundationDetailingSettings.QuickTopBendLength,
			ApplyBottom = foundationDetailingSettings.QuickApplyBottom,
			BottomXDiameter = (foundationDetailingSettings.QuickBottomXDiameter ?? BarDiameters.FirstOrDefault((string d) => d.Contains("16")) ?? BarDiameters.FirstOrDefault()),
			BottomXSpacing = ((foundationDetailingSettings.QuickBottomXSpacing <= 0.0) ? 200.0 : foundationDetailingSettings.QuickBottomXSpacing),
			BottomYDiameter = (foundationDetailingSettings.QuickBottomYDiameter ?? BarDiameters.FirstOrDefault((string d) => d.Contains("16")) ?? BarDiameters.FirstOrDefault()),
			BottomYSpacing = ((foundationDetailingSettings.QuickBottomYSpacing <= 0.0) ? 200.0 : foundationDetailingSettings.QuickBottomYSpacing),
			BottomBendLength = foundationDetailingSettings.QuickBottomBendLength,
			ApplyReinforce = foundationDetailingSettings.QuickApplyReinforce,
			ReinforceDiameter = (foundationDetailingSettings.QuickReinforceDiameter ?? BarDiameters.FirstOrDefault((string d) => d.Contains("16")) ?? BarDiameters.FirstOrDefault()),
			ReinforceSpacing = ((foundationDetailingSettings.QuickReinforceSpacing <= 0.0) ? 150.0 : foundationDetailingSettings.QuickReinforceSpacing),
			ApplySideV = foundationDetailingSettings.QuickApplySideV,
			SideVDiameter = (foundationDetailingSettings.QuickSideVDiameter ?? BarDiameters.FirstOrDefault((string d) => d.Contains("12")) ?? BarDiameters.FirstOrDefault()),
			SideVSpacing = ((foundationDetailingSettings.QuickSideVSpacing <= 0.0) ? 200.0 : foundationDetailingSettings.QuickSideVSpacing),
			SideVBendLength = ((foundationDetailingSettings.QuickSideVBendLength <= 0.0) ? 200.0 : foundationDetailingSettings.QuickSideVBendLength),
			ApplySideH = foundationDetailingSettings.QuickApplySideH,
			SideHDiameter = (foundationDetailingSettings.QuickSideHDiameter ?? BarDiameters.FirstOrDefault((string d) => d.Contains("12")) ?? BarDiameters.FirstOrDefault()),
			SideHQuantity = ((foundationDetailingSettings.QuickSideHQuantity <= 0) ? 3 : foundationDetailingSettings.QuickSideHQuantity),
			SideHBendLength = foundationDetailingSettings.QuickSideHBendLength,
			ApplyConst = foundationDetailingSettings.QuickApplyConst,
			ConstDiameter = (foundationDetailingSettings.QuickConstDiameter ?? BarDiameters.FirstOrDefault((string d) => d.Contains("10")) ?? BarDiameters.FirstOrDefault()),
			ConstSpacing = ((foundationDetailingSettings.QuickConstSpacing <= 0.0) ? 1000.0 : foundationDetailingSettings.QuickConstSpacing),
			ConstShape = (string.IsNullOrEmpty(foundationDetailingSettings.QuickConstShape) ? "Ghế" : foundationDetailingSettings.QuickConstShape),
			ConstBendLength = ((foundationDetailingSettings.QuickConstBendLength <= 0.0) ? 100.0 : foundationDetailingSettings.QuickConstBendLength),
			ApplyOtherConst = foundationDetailingSettings.QuickApplyOtherConst,
			OtherConstDiameterX = (foundationDetailingSettings.QuickOtherConstDiameterX ?? BarDiameters.FirstOrDefault((string d) => d.Contains("12")) ?? BarDiameters.FirstOrDefault()),
			OtherConstDiameterY = (foundationDetailingSettings.QuickOtherConstDiameterY ?? BarDiameters.FirstOrDefault((string d) => d.Contains("12")) ?? BarDiameters.FirstOrDefault()),
			OtherConstSpacing = ((foundationDetailingSettings.QuickOtherConstSpacing <= 0.0) ? 200.0 : foundationDetailingSettings.QuickOtherConstSpacing),
			OtherConstBendLength = foundationDetailingSettings.QuickOtherConstBendLength
		};
		TsGs7aLiKcV();
	}

	private void TsGs7aLiKcV()
	{
		if (QuickLayoutVm == null || ((FoundationSlabModel)J7ysEe0VCUH)?.FoundationGroups == null)
		{
			return;
		}
		Dictionary<string, bool> dictionary = QuickLayoutVm.FoundationGroups.ToDictionary((FoundationSelectableItem g) => g.Name, (FoundationSelectableItem g) => g.IsSelected);
		QuickLayoutVm.FoundationGroups.Clear();
		foreach (FoundationGroupModel foundationGroup in ((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups)
		{
			bool isSelected = !dictionary.TryGetValue(foundationGroup.Name, out var value) | value;
			QuickLayoutVm.FoundationGroups.Add(new FoundationSelectableItem
			{
				Name = foundationGroup.Name,
				Index = ((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups.IndexOf(foundationGroup),
				IsSelected = isSelected
			});
		}
	}

	private void zcps7K1Ou0f()
	{
		if (QuickLayoutVm != null)
		{
			List<FoundationSelectableItem> list = QuickLayoutVm.FoundationGroups.Where((FoundationSelectableItem g) => g.IsSelected).ToList();
			if (list.Any())
			{
				FoundationDetailingSettings foundationDetailingSettings = FoundationDetailingConfigStorage.hXXsLkBcOWP();
				foundationDetailingSettings.QuickApplyTop = QuickLayoutVm.ApplyTop;
				foundationDetailingSettings.QuickTopXDiameter = QuickLayoutVm.TopXDiameter;
				foundationDetailingSettings.QuickTopXSpacing = QuickLayoutVm.TopXSpacing;
				foundationDetailingSettings.QuickTopYDiameter = QuickLayoutVm.TopYDiameter;
				foundationDetailingSettings.QuickTopYSpacing = QuickLayoutVm.TopYSpacing;
				foundationDetailingSettings.QuickTopBendLength = QuickLayoutVm.TopBendLength;
				foundationDetailingSettings.QuickApplyBottom = QuickLayoutVm.ApplyBottom;
				foundationDetailingSettings.QuickBottomXDiameter = QuickLayoutVm.BottomXDiameter;
				foundationDetailingSettings.QuickBottomXSpacing = QuickLayoutVm.BottomXSpacing;
				foundationDetailingSettings.QuickBottomYDiameter = QuickLayoutVm.BottomYDiameter;
				foundationDetailingSettings.QuickBottomYSpacing = QuickLayoutVm.BottomYSpacing;
				foundationDetailingSettings.QuickBottomBendLength = QuickLayoutVm.BottomBendLength;
				foundationDetailingSettings.QuickApplyReinforce = QuickLayoutVm.ApplyReinforce;
				foundationDetailingSettings.QuickReinforceDiameter = QuickLayoutVm.ReinforceDiameter;
				foundationDetailingSettings.QuickReinforceSpacing = QuickLayoutVm.ReinforceSpacing;
				foundationDetailingSettings.QuickApplySideV = QuickLayoutVm.ApplySideV;
				foundationDetailingSettings.QuickSideVDiameter = QuickLayoutVm.SideVDiameter;
				foundationDetailingSettings.QuickSideVSpacing = QuickLayoutVm.SideVSpacing;
				foundationDetailingSettings.QuickSideVBendLength = QuickLayoutVm.SideVBendLength;
				foundationDetailingSettings.QuickApplySideH = QuickLayoutVm.ApplySideH;
				foundationDetailingSettings.QuickSideHDiameter = QuickLayoutVm.SideHDiameter;
				foundationDetailingSettings.QuickSideHQuantity = QuickLayoutVm.SideHQuantity;
				foundationDetailingSettings.QuickSideHBendLength = QuickLayoutVm.SideHBendLength;
				foundationDetailingSettings.QuickApplyConst = QuickLayoutVm.ApplyConst;
				foundationDetailingSettings.QuickConstDiameter = QuickLayoutVm.ConstDiameter;
				foundationDetailingSettings.QuickConstSpacing = QuickLayoutVm.ConstSpacing;
				foundationDetailingSettings.QuickConstShape = QuickLayoutVm.ConstShape;
				foundationDetailingSettings.QuickConstBendLength = QuickLayoutVm.ConstBendLength;
				foundationDetailingSettings.QuickApplyOtherConst = QuickLayoutVm.ApplyOtherConst;
				foundationDetailingSettings.QuickOtherConstDiameterX = QuickLayoutVm.OtherConstDiameterX;
				foundationDetailingSettings.QuickOtherConstDiameterY = QuickLayoutVm.OtherConstDiameterY;
				foundationDetailingSettings.QuickOtherConstSpacing = QuickLayoutVm.OtherConstSpacing;
				foundationDetailingSettings.QuickOtherConstBendLength = QuickLayoutVm.OtherConstBendLength;
				FoundationDetailingConfigStorage.DjBsLoVrcYp(foundationDetailingSettings);
				eEfs7qWSftd(QuickLayoutVm);
				dkLsOxgZMEP(bool_41: false);
				k8JsOvnBgVM();
				System.Windows.MessageBox.Show($"Đã áp dụng bố trí nhanh thành công cho {list.Count} móng.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				SelectedLeftTabIndex = 0;
			}
			else
			{
				System.Windows.MessageBox.Show("Vui lòng tích chọn ít nhất một móng để áp dụng bố trí nhanh.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
	}

	private void lLys7E8ig4s()
	{
		if (SelectedGroup != null)
		{
			SelectedGroup.TopRebarList.Clear();
			SelectedGroup.BottomRebarList.Clear();
			SelectedGroup.BottomReinforceList.Clear();
			SelectedGroup.SideVerticalRebarList.Clear();
			SelectedGroup.SideHorizontalRebarList.Clear();
			SelectedGroup.ConstructionRebarList.Clear();
			TopRebarList.Clear();
			BottomRebarList.Clear();
			BottomReinforceList.Clear();
			SideVerticalRebarList.Clear();
			SideHorizontalRebarList.Clear();
			ConstructionRebarList.Clear();
			KNMsOVaSSrG();
			System.Windows.MessageBox.Show("Đã xoá thiết lập của nhóm này.", "HT Structural");
		}
	}

	private void mPns74hZdjq(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_1)
	{
		efj1Pjn2Mp6NNsuaeNp6_1.CoverTop = efj1Pjn2Mp6NNsuaeNp6_0.CoverTop;
		efj1Pjn2Mp6NNsuaeNp6_1.CoverBottom = efj1Pjn2Mp6NNsuaeNp6_0.CoverBottom;
		efj1Pjn2Mp6NNsuaeNp6_1.CoverSide = efj1Pjn2Mp6NNsuaeNp6_0.CoverSide;
		efj1Pjn2Mp6NNsuaeNp6_1.IsTopSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsTopSwap;
		efj1Pjn2Mp6NNsuaeNp6_1.IsBottomSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsBottomSwap;
		efj1Pjn2Mp6NNsuaeNp6_1.TopRebarSettings = efj1Pjn2Mp6NNsuaeNp6_0.TopRebarSettings.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()).ToList();
		efj1Pjn2Mp6NNsuaeNp6_1.BottomRebarSettings = efj1Pjn2Mp6NNsuaeNp6_0.BottomRebarSettings.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()).ToList();
		efj1Pjn2Mp6NNsuaeNp6_1.BottomReinforceSettings = efj1Pjn2Mp6NNsuaeNp6_0.BottomReinforceSettings.Select((FoundationReinforceZone x) => x.vMknfdEeM6W()).ToList();
		efj1Pjn2Mp6NNsuaeNp6_1.SideVerticalRebarSettings = efj1Pjn2Mp6NNsuaeNp6_0.SideVerticalRebarSettings.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()).ToList();
		efj1Pjn2Mp6NNsuaeNp6_1.SideHorizontalRebarSettings = efj1Pjn2Mp6NNsuaeNp6_0.SideHorizontalRebarSettings.Select((FoundationRebarSetting x) => x.rnZnfWLw1mo()).ToList();
		efj1Pjn2Mp6NNsuaeNp6_1.ConstructionRebarSettings = efj1Pjn2Mp6NNsuaeNp6_0.ConstructionRebarSettings.Select((FoundationChairSetting x) => x.kn7nIlwQIQb()).ToList();
		efj1Pjn2Mp6NNsuaeNp6_1.OtherConstructionRebarSettings = efj1Pjn2Mp6NNsuaeNp6_0.OtherConstructionRebarSettings.Select((FoundationMeshLayerSetting x) => x.YbrnyPikfXR()).ToList();
		efj1Pjn2Mp6NNsuaeNp6_1.TopRebarInfo = efj1Pjn2Mp6NNsuaeNp6_0.TopRebarInfo;
		efj1Pjn2Mp6NNsuaeNp6_1.BottomRebarInfo = efj1Pjn2Mp6NNsuaeNp6_0.BottomRebarInfo;
		efj1Pjn2Mp6NNsuaeNp6_1.ReinforceInfo = efj1Pjn2Mp6NNsuaeNp6_0.ReinforceInfo;
		efj1Pjn2Mp6NNsuaeNp6_1.SideVerticalInfo = efj1Pjn2Mp6NNsuaeNp6_0.SideVerticalInfo;
		efj1Pjn2Mp6NNsuaeNp6_1.SideHorizontalInfo = efj1Pjn2Mp6NNsuaeNp6_0.SideHorizontalInfo;
		efj1Pjn2Mp6NNsuaeNp6_1.ConstructionInfo = efj1Pjn2Mp6NNsuaeNp6_0.ConstructionInfo;
		efj1Pjn2Mp6NNsuaeNp6_1.OtherConstructionInfo = efj1Pjn2Mp6NNsuaeNp6_0.OtherConstructionInfo;
		efj1Pjn2Mp6NNsuaeNp6_1.HasSettings = true;
	}

	private void hQIs7obfkhR()
	{
		if (!cIos4MBGM09 && !cIps4eeIe74 && xbys4lyd5Wv <= 0 && KGqsEx13qwS != null)
		{
			KGqsEx13qwS.Stop();
			if (!AutoUpdateOnInput)
			{
				HasPendingParameterChanges = true;
				ConfigStatusMessage = "(Đã thay đổi thông số - Nhấn 'Áp dụng thông số' để cập nhật)";
			}
			else
			{
				KGqsEx13qwS.Start();
			}
		}
	}

	private void l4vs7kVVbPs(object sender, PropertyChangedEventArgs e)
	{
		if (sender is FoundationRebarSetting foundationRebarSetting2 && SideVerticalRebarList.Contains(foundationRebarSetting2) && !QovsEMeH0nJ)
		{
			try
			{
				QovsEMeH0nJ = true;
				foreach (FoundationRebarSetting sideVerticalRebar in SideVerticalRebarList)
				{
					if (sideVerticalRebar != foundationRebarSetting2)
					{
						switch (e.PropertyName)
						{
						case "Diameter":
							sideVerticalRebar.Diameter = foundationRebarSetting2.Diameter;
							break;
						case "BendLength":
							sideVerticalRebar.BendLength = foundationRebarSetting2.BendLength;
							break;
						case "BendEnabled":
							sideVerticalRebar.BendEnabled = foundationRebarSetting2.BendEnabled;
							break;
						case "ShapeType":
							sideVerticalRebar.ShapeType = foundationRebarSetting2.ShapeType;
							break;
						case "IsEnabled":
							sideVerticalRebar.IsEnabled = foundationRebarSetting2.IsEnabled;
							break;
						case "Spacing":
							sideVerticalRebar.Spacing = foundationRebarSetting2.Spacing;
							break;
						}
					}
				}
			}
			finally
			{
				QovsEMeH0nJ = false;
			}
			if (e.PropertyName == "IsEnabled")
			{
				OnPropertyChanged("IsSideVerticalEnabled");
			}
		}
		if (e.PropertyName == "Diameter" || e.PropertyName == "Spacing" || e.PropertyName == "Direction" || e.PropertyName == "ShapeType" || e.PropertyName == "BendEnabled" || e.PropertyName == "BendLength" || e.PropertyName == "StartOffset" || e.PropertyName == "EndOffset" || e.PropertyName == "IsEnabled" || e.PropertyName == "WingQuantity" || e.PropertyName == "DeepQuantity")
		{
			if (e.PropertyName == "WingQuantity" && sender is FoundationRebarSetting foundationRebarSetting3 && SideHorizontalRebarList.Contains(foundationRebarSetting3))
			{
				foundationRebarSetting3.Quantity = foundationRebarSetting3.WingQuantity;
			}
			KNMsOVaSSrG();
			hQIs7obfkhR();
		}
		else if (e.PropertyName == "Quantity")
		{
			if (sender is FoundationRebarSetting foundationRebarSetting4 && SideHorizontalRebarList.Contains(foundationRebarSetting4) && foundationRebarSetting4.Quantity != foundationRebarSetting4.WingQuantity)
			{
				foundationRebarSetting4.WingQuantity = foundationRebarSetting4.Quantity;
			}
			KNMsOVaSSrG();
			hQIs7obfkhR();
		}
	}

	private void lCEs7AWK2sK(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsEnabled" || e.PropertyName == "Spacing" || e.PropertyName == "IsXEnabled" || e.PropertyName == "IsYEnabled" || e.PropertyName == "DiameterX" || e.PropertyName == "DiameterY" || e.PropertyName == "ZoneLength" || e.PropertyName == "ZoneWidth" || e.PropertyName == "Extend")
		{
			KNMsOVaSSrG();
			hQIs7obfkhR();
		}
	}

	private void dbps7FVcV3T(object sender, PropertyChangedEventArgs e)
	{
		if (zk5s498HUsS)
		{
			return;
		}
		if (e.PropertyName == "Height" && sender is FoundationChairSetting foundationChairSetting2)
		{
			if (!(foundationChairSetting2.Height <= 0.0))
			{
				double num = eqlsOP4uLPl();
				if (Math.Abs(foundationChairSetting2.Height - num) <= 1.0)
				{
					foundationChairSetting2.IsAutoHeight = true;
				}
				else
				{
					foundationChairSetting2.IsAutoHeight = false;
				}
			}
			else
			{
				foundationChairSetting2.IsAutoHeight = true;
				zk5s498HUsS = true;
				try
				{
					foundationChairSetting2.Height = eqlsOP4uLPl();
				}
				finally
				{
					zk5s498HUsS = false;
				}
			}
		}
		KNMsOVaSSrG();
		hQIs7obfkhR();
	}

	private void CWWs7YTMLOK(object sender, PropertyChangedEventArgs e)
	{
		if (!UdAs4xyKOFp && sender is FoundationMeshLayerSetting foundationMeshLayerSetting2 && SelectedFoundation != null)
		{
			double double_ = SelectedFoundation.Thickness - ((FoundationSlabModel)J7ysEe0VCUH).CoverTop - ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom;
			double j5F3rXOwcSn;
			if (SelectedFoundation.CompositeInnerFoundation != null)
			{
				j5F3rXOwcSn = SelectedFoundation.Thickness - (SelectedFoundation.CompositeInnerFoundation.TopPoint.Z - SelectedFoundation.BasePoint.Z).swCnd3aqcXu();
			}
			else
			{
				j5F3rXOwcSn = ((SelectedFoundation.WingThickness <= 0.0) ? 1200.0 : (SelectedFoundation.Thickness - SelectedFoundation.WingThickness));
			}
			if (e.PropertyName == "SpacingZ")
			{
				List<double> source = foundationMeshLayerSetting2.Gs8nyZy5NwE(double_);
				int wingLayerQuantity = Enumerable.Count(source, (double h) => h < j5F3rXOwcSn - 10.0);
				int deepLayerQuantity = Enumerable.Count(source, (double h) => h >= j5F3rXOwcSn - 10.0);
				UdAs4xyKOFp = true;
				try
				{
					foundationMeshLayerSetting2.WingLayerQuantity = wingLayerQuantity;
					foundationMeshLayerSetting2.DeepLayerQuantity = deepLayerQuantity;
				}
				finally
				{
					UdAs4xyKOFp = false;
				}
			}
		}
		hQIs7obfkhR();
	}

	private void G1Os7d8nVvP()
	{
		if (SelectedFoundation == null)
		{
			return;
		}
		double length = SelectedFoundation.Length;
		double width = SelectedFoundation.Width;
		double thickness = SelectedFoundation.Thickness;
		double coverSide = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide;
		double coverTop = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop;
		double coverBottom = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom;
		foreach (FoundationRebarSetting topRebar in TopRebarList)
		{
			double double_ = ((topRebar.Direction == "X") ? width : length);
			PwcsOTVekPo(topRebar, double_, coverSide);
		}
		foreach (FoundationRebarSetting bottomRebar in BottomRebarList)
		{
			double double_2 = ((!(bottomRebar.Direction == "X")) ? length : width);
			PwcsOTVekPo(bottomRebar, double_2, coverSide);
		}
		foreach (FoundationReinforceZone bottomReinforce in BottomReinforceList)
		{
			if (bottomReinforce.IsEnabled)
			{
				GkCsO3XDgkp(bottomReinforce);
			}
		}
		foreach (FoundationRebarSetting sideVerticalRebar in SideVerticalRebarList)
		{
			_ = sideVerticalRebar.IsEnabled;
		}
		foreach (FoundationRebarSetting sideHorizontalRebar in SideHorizontalRebarList)
		{
			if (sideHorizontalRebar.IsEnabled)
			{
				rejsOZ99C7j(sideHorizontalRebar, thickness - coverTop - coverBottom);
			}
		}
		double height = eqlsOP4uLPl();
		zk5s498HUsS = true;
		try
		{
			foreach (FoundationChairSetting constructionRebar in ConstructionRebarList)
			{
				if (constructionRebar.IsAutoHeight || !(constructionRebar.Height > 0.0) || constructionRebar.Height == 200.0 || constructionRebar.Height == 500.0)
				{
					constructionRebar.IsAutoHeight = true;
					constructionRebar.Height = height;
				}
			}
		}
		finally
		{
			zk5s498HUsS = false;
		}
		KNMsOVaSSrG();
	}

	private void cu7s7ppLttg(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationGroupModel foundationGroupModel_1)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null || foundationGroupModel_1 == null)
		{
			return;
		}
		List<FoundationTreeItem> list = FoundationListItems.Where((FoundationTreeItem r) => r.Parent == efj1Pjn2Mp6NNsuaeNp6_0).ToList();
		if (list.Count < 2)
		{
			return;
		}
		FoundationTreeItem foundationTreeItem = list.FirstOrDefault((FoundationTreeItem r) => r.Direction == "X");
		FoundationTreeItem foundationTreeItem2 = list.FirstOrDefault((FoundationTreeItem r) => r.Direction == "Y");
		if (foundationTreeItem != null)
		{
			foundationTreeItem.TopInfo = dtHs7tGLbqb(foundationGroupModel_1.TopRebarList, "X");
			foundationTreeItem.BottomInfo = dtHs7tGLbqb(foundationGroupModel_1.BottomRebarList, "X");
			foundationTreeItem.ReinforceInfo = Evks7zqgYqB(foundationGroupModel_1.BottomReinforceList, "X");
			foundationTreeItem.SideVerticalInfo = (foundationGroupModel_1.SideVerticalRebarList.Any((FoundationRebarSetting x) => x.IsEnabled) ? string.Join("; ", from x in foundationGroupModel_1.SideVerticalRebarList
				where x.IsEnabled
				select (x.BendLength <= 0.0) ? $"{x.Diameter}a{x.Spacing}" : $"{x.Diameter}a{x.Spacing} k{x.BendLength}") : "-");
			foundationTreeItem.SideHorizontalInfo = (foundationGroupModel_1.SideHorizontalRebarList.Any((FoundationRebarSetting x) => x.IsEnabled) ? string.Join("; ", foundationGroupModel_1.SideHorizontalRebarList.Where((FoundationRebarSetting x) => x.IsEnabled).Select((FoundationRebarSetting x) =>
			{
				string text = ((efj1Pjn2Mp6NNsuaeNp6_0 != null && efj1Pjn2Mp6NNsuaeNp6_0.HasSlopedChamferBottom) ? $"{x.WingQuantity}/{x.DeepQuantity}" : $"{x.WingQuantity}");
				return (!(x.BendLength <= 0.0)) ? $"{x.Diameter} (n={text}, k{x.BendLength})" : (x.Diameter + " (n=" + text + ")");
			})) : "-");
			foundationTreeItem.ConstructionInfo = ((!foundationGroupModel_1.ConstructionRebarList.Any((FoundationChairSetting x) => x.IsEnabled)) ? "-" : string.Join("; ", from x in foundationGroupModel_1.ConstructionRebarList
				where x.IsEnabled
				select (!(x.BendLength <= 0.0)) ? $"{x.Shape}: {x.Diameter} k{x.BendLength}" : (x.Shape + ": " + x.Diameter)));
			foundationTreeItem.OtherConstructionInfo = (foundationGroupModel_1.OtherConstructionRebarList.Any((FoundationMeshLayerSetting x) => x.IsEnabled) ? string.Join("; ", from x in foundationGroupModel_1.OtherConstructionRebarList
				where x.IsEnabled
				select (x.BendLength <= 0.0) ? $"{x.DiameterX}a{x.Spacing}" : $"{x.DiameterX}a{x.Spacing} k{x.BendLength}") : "-");
			foundationTreeItem.GroupBadgeText = cKKsOHvcM7I(efj1Pjn2Mp6NNsuaeNp6_0);
			foundationTreeItem.CompactRebarSummary = lsvsOLab5Vn(foundationGroupModel_1);
		}
		if (foundationTreeItem2 != null)
		{
			foundationTreeItem2.TopInfo = dtHs7tGLbqb(foundationGroupModel_1.TopRebarList, "Y");
			foundationTreeItem2.BottomInfo = dtHs7tGLbqb(foundationGroupModel_1.BottomRebarList, "Y");
			foundationTreeItem2.ReinforceInfo = Evks7zqgYqB(foundationGroupModel_1.BottomReinforceList, "Y");
			foundationTreeItem2.SideVerticalInfo = "-";
			foundationTreeItem2.SideHorizontalInfo = "-";
			foundationTreeItem2.ConstructionInfo = "-";
			foundationTreeItem2.OtherConstructionInfo = (foundationGroupModel_1.OtherConstructionRebarList.Any((FoundationMeshLayerSetting x) => x.IsEnabled) ? string.Join("; ", from x in foundationGroupModel_1.OtherConstructionRebarList
				where x.IsEnabled
				select (x.BendLength <= 0.0) ? $"{x.DiameterY}a{x.Spacing}" : $"{x.DiameterY}a{x.Spacing} k{x.BendLength}") : "-");
		}
		efj1Pjn2Mp6NNsuaeNp6_0.TopRebarInfo = n2gsOjxS6oX(foundationGroupModel_1.TopRebarList);
		efj1Pjn2Mp6NNsuaeNp6_0.BottomRebarInfo = n2gsOjxS6oX(foundationGroupModel_1.BottomRebarList);
	}

	private string dtHs7tGLbqb(IEnumerable<FoundationRebarSetting> ienumerable_0, string string_20)
	{
		FoundationRebarSetting foundationRebarSetting2 = ienumerable_0.FirstOrDefault((FoundationRebarSetting x) => x.IsEnabled && x.Direction == string_20);
		if (foundationRebarSetting2 != null)
		{
			if (foundationRebarSetting2.BendLength <= 0.0)
			{
				return $"{foundationRebarSetting2.Diameter}a{foundationRebarSetting2.Spacing}";
			}
			return $"{foundationRebarSetting2.Diameter}a{foundationRebarSetting2.Spacing} k{foundationRebarSetting2.BendLength}";
		}
		return "-";
	}

	private string Evks7zqgYqB(IEnumerable<FoundationReinforceZone> ienumerable_0, string string_20)
	{
		List<FoundationReinforceZone> list = ienumerable_0.Where((FoundationReinforceZone s) => s.IsEnabled).ToList();
		List<string> list2 = new List<string>();
		foreach (FoundationReinforceZone item in list)
		{
			if (string_20 == "X" && item.IsXEnabled)
			{
				list2.Add($"{item.DiameterX}a{item.Spacing}");
			}
			if (string_20 == "Y" && item.IsYEnabled)
			{
				list2.Add($"{item.DiameterY}a{item.Spacing}");
			}
		}
		if (list2.Count > 0)
		{
			return string.Join("; ", list2);
		}
		return "-";
	}

	private void KNMsOVaSSrG()
	{
		if (SelectedGroup == null || FHlsElWp10F)
		{
			return;
		}
		foreach (FoundationItemModel foundation in SelectedGroup.Foundations)
		{
			cu7s7ppLttg(foundation, SelectedGroup);
		}
		GNYsOn62nl3();
	}

	private void GNYsOn62nl3()
	{
		if (FoundationListItems != null && FoundationListItems.Count != 0)
		{
			HasTopRebarColumn = FoundationListItems.Any((FoundationTreeItem r) => !string.IsNullOrEmpty(r.TopInfo) && r.TopInfo != "-");
			HasBottomRebarColumn = FoundationListItems.Any((FoundationTreeItem r) => !string.IsNullOrEmpty(r.BottomInfo) && r.BottomInfo != "-");
			HasReinforceColumn = FoundationListItems.Any((FoundationTreeItem r) => !string.IsNullOrEmpty(r.ReinforceInfo) && r.ReinforceInfo != "-");
			HasSideVerticalColumn = FoundationListItems.Any((FoundationTreeItem r) => !string.IsNullOrEmpty(r.SideVerticalInfo) && r.SideVerticalInfo != "-");
			HasSideHorizontalColumn = FoundationListItems.Any((FoundationTreeItem r) => !string.IsNullOrEmpty(r.SideHorizontalInfo) && r.SideHorizontalInfo != "-");
			HasConstructionColumn = FoundationListItems.Any((FoundationTreeItem r) => !string.IsNullOrEmpty(r.ConstructionInfo) && r.ConstructionInfo != "-");
			HasOtherConstructionColumn = FoundationListItems.Any((FoundationTreeItem r) => !string.IsNullOrEmpty(r.OtherConstructionInfo) && r.OtherConstructionInfo != "-");
		}
	}

	private void IkOsOs7AN5I()
	{
	}

	private static string cKKsOHvcM7I(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null)
		{
			return "Móng bè";
		}
		int num = ((efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles != null) ? efj1Pjn2Mp6NNsuaeNp6_0.DetectedPiles.Count : 0);
		if (num > 0)
		{
			return $"Đài {num} cọc";
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.IsMongCoc)
		{
			return "Đài cọc";
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.HasCoreUpstand)
		{
			return "Lõi giật cấp";
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep)
		{
			return "Giật cấp";
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.HasSlopedChamferBottom)
		{
			return "Vát đáy";
		}
		return "Móng bè";
	}

	private static string wSOsOUr3EZr(IEnumerable<FoundationRebarSetting> ienumerable_0)
	{
		if (ienumerable_0 != null)
		{
			FoundationRebarSetting foundationRebarSetting2 = ienumerable_0.FirstOrDefault((FoundationRebarSetting r) => r.IsEnabled && string.Equals(r.Direction, "X", StringComparison.OrdinalIgnoreCase));
			FoundationRebarSetting foundationRebarSetting3 = ienumerable_0.FirstOrDefault((FoundationRebarSetting r) => r.IsEnabled && string.Equals(r.Direction, "Y", StringComparison.OrdinalIgnoreCase));
			if (foundationRebarSetting2 != null || foundationRebarSetting3 != null)
			{
				if (foundationRebarSetting2 == null || foundationRebarSetting3 == null)
				{
					FoundationRebarSetting foundationRebarSetting4 = foundationRebarSetting2 ?? foundationRebarSetting3;
					return $"{foundationRebarSetting4.Direction}:{foundationRebarSetting4.Diameter}a{foundationRebarSetting4.Spacing:F0}";
				}
				string text = $"{foundationRebarSetting2.Diameter}a{foundationRebarSetting2.Spacing:F0}";
				string text2 = $"{foundationRebarSetting3.Diameter}a{foundationRebarSetting3.Spacing:F0}";
				if (string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
				{
					return text;
				}
				return "X:" + text + ", Y:" + text2;
			}
			return null;
		}
		return null;
	}

	private static string lsvsOLab5Vn(FoundationGroupModel foundationGroupModel_1)
	{
		if (foundationGroupModel_1 != null)
		{
			List<string> list = new List<string>();
			string text = wSOsOUr3EZr(foundationGroupModel_1.BottomRebarList);
			if (!string.IsNullOrEmpty(text))
			{
				list.Add("Dưới " + text);
			}
			string text2 = wSOsOUr3EZr(foundationGroupModel_1.TopRebarList);
			if (!string.IsNullOrEmpty(text2))
			{
				list.Add("Trên " + text2);
			}
			if (foundationGroupModel_1.BottomReinforceList != null && foundationGroupModel_1.BottomReinforceList.Any((FoundationReinforceZone r) => r.IsEnabled))
			{
				list.Add("GC");
			}
			if (foundationGroupModel_1.CoreRebarSettings != null && foundationGroupModel_1.CoreRebarSettings.IsEnabled && foundationGroupModel_1.Foundations != null && foundationGroupModel_1.Foundations.Any((FoundationItemModel fd) => fd.HasCoreUpstand))
			{
				list.Add("Lõi");
			}
			if (list.Count <= 0)
			{
				return "Chưa bố trí thép";
			}
			return string.Join(" | ", list);
		}
		return "Chưa bố trí thép";
	}

	private void fTksOCD3tWE(bool bool_41)
	{
		c1wsEgXukhS = true;
		try
		{
			foreach (FoundationTreeItem primaryFoundationRow in PrimaryFoundationRows)
			{
				primaryFoundationRow.IsSelected = bool_41;
			}
			foreach (FoundationTreeItem foundationListItem in FoundationListItems)
			{
				if (foundationListItem.IsSelected != bool_41)
				{
					foundationListItem.hfGnyXawWYe(bool_41);
				}
			}
		}
		finally
		{
			c1wsEgXukhS = false;
		}
		YSgsOeEgkYd();
	}

	private void J3JsOiIMgRR(FoundationTreeItem foundationTreeItem_1)
	{
		if (!c1wsEgXukhS)
		{
			YSgsOeEgkYd();
		}
	}

	public void YSgsOeEgkYd()
	{
		OnPropertyChanged("CheckedFoundationCountText");
	}

	internal List<(FoundationItemModel, FoundationGroupModel)> qbhsOl3BCtV()
	{
		List<(FoundationItemModel, FoundationGroupModel)> list = new List<(FoundationItemModel, FoundationGroupModel)>();
		HashSet<long> hashSet = new HashSet<long>();
		object obj;
		if (PrimaryFoundationRows == null || PrimaryFoundationRows.Count <= 0)
		{
			obj = ((FoundationListItems == null) ? Enumerable.Empty<FoundationTreeItem>() : FoundationListItems.Where((FoundationTreeItem r) => r.IsPrimaryRow));
		}
		else
		{
			IEnumerable<FoundationTreeItem> primaryFoundationRows = PrimaryFoundationRows;
			obj = primaryFoundationRows;
		}
		foreach (FoundationTreeItem item3 in (IEnumerable<FoundationTreeItem>)obj)
		{
			if (item3 == null || !item3.IsSelected || item3.Parent == null)
			{
				continue;
			}
			FoundationItemModel tb93rWFj5IL = item3.Parent;
			long item = ((tb93rWFj5IL.FoundationElement == null) ? tb93rWFj5IL.GetHashCode() : tb93rWFj5IL.FoundationElement.Id.bqynAg4Pog4());
			if (hashSet.Add(item))
			{
				FoundationGroupModel item2 = ((FoundationSlabModel)J7ysEe0VCUH)?.FoundationGroups?.FirstOrDefault((FoundationGroupModel g) => g.Foundations.Contains(tb93rWFj5IL));
				list.Add((tb93rWFj5IL, item2));
			}
		}
		return list;
	}

	internal static void SkcsOM6mJjW(Document document_1, IEnumerable<Element> ienumerable_0)
	{
		if (document_1 == null || ienumerable_0 == null)
		{
			return;
		}
		List<Element> list = new List<Element>();
		HashSet<long> hashSet = new HashSet<long>();
		foreach (Element item2 in ienumerable_0)
		{
			if (item2 != null && !(item2.Id == ElementId.InvalidElementId))
			{
				long item = item2.Id.bqynAg4Pog4();
				if (hashSet.Add(item))
				{
					list.Add(item2);
				}
			}
		}
		if (hashSet.Count == 0)
		{
			return;
		}
		HashSet<ElementId> hashSet2 = new HashSet<ElementId>();
		foreach (Element item3 in list)
		{
			try
			{
				IList<Rebar> list2 = RebarHostData.GetRebarHostData(item3)?.GetRebarsInHost();
				if (list2 == null)
				{
					continue;
				}
				foreach (Rebar item4 in list2)
				{
					if (item4 != null && item4.Id != ElementId.InvalidElementId)
					{
						hashSet2.Add(item4.Id);
					}
				}
			}
			catch
			{
			}
		}
		foreach (Element item5 in new FilteredElementCollector(document_1).OfClass(typeof(Rebar)).WhereElementIsNotElementType().ToElements())
		{
			if (!(item5 is Rebar rebar))
			{
				continue;
			}
			try
			{
				if (hashSet.Contains(rebar.GetHostId().bqynAg4Pog4()))
				{
					hashSet2.Add(rebar.Id);
				}
			}
			catch
			{
			}
		}
		if (hashSet2.Count <= 0)
		{
			return;
		}
		List<ElementId> list3 = new List<ElementId>();
		foreach (ElementId item6 in hashSet2)
		{
			if (document_1.GetElement(item6) != null)
			{
				list3.Add(item6);
			}
		}
		if (list3.Count > 0)
		{
			document_1.Delete(list3);
		}
	}

	internal void ojVsO99KuYk(bool bool_41 = false)
	{
		dkLsOxgZMEP(bool_41 && !SuppressAutoConfigLoad);
	}

	private void dkLsOxgZMEP(bool bool_41 = true)
	{
		bool flag = bool_41 && !SuppressAutoConfigLoad;
		Dictionary<long, bool> dictionary = new Dictionary<long, bool>();
		if (PrimaryFoundationRows.Count > 0)
		{
			foreach (FoundationTreeItem primaryFoundationRow in PrimaryFoundationRows)
			{
				if (primaryFoundationRow?.Parent != null)
				{
					long key = ((primaryFoundationRow.Parent.FoundationElement == null) ? primaryFoundationRow.Parent.GetHashCode() : primaryFoundationRow.Parent.FoundationElement.Id.bqynAg4Pog4());
					dictionary[key] = primaryFoundationRow.IsSelected;
				}
			}
		}
		FoundationListItems.Clear();
		PrimaryFoundationRows.Clear();
		if (((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups != null)
		{
			foreach (FoundationGroupModel foundationGroup in ((FoundationSlabModel)J7ysEe0VCUH).FoundationGroups)
			{
				if (flag)
				{
					FoundationItemModel foundationItemModel = foundationGroup.Foundations.FirstOrDefault();
					if (foundationItemModel != null)
					{
						mh6sOmvEhFC(foundationGroup, foundationItemModel.Mark);
					}
				}
				foreach (FoundationItemModel foundation in foundationGroup.Foundations)
				{
					long key2 = ((foundation.FoundationElement == null) ? foundation.GetHashCode() : foundation.FoundationElement.Id.bqynAg4Pog4());
					bool isSelected = !dictionary.TryGetValue(key2, out var value) || value;
					FoundationTreeItem foundationTreeItem = new FoundationTreeItem
					{
						Parent = foundation,
						Direction = "X",
						DisplayName = (string.IsNullOrEmpty(foundation.Mark) ? foundation.DisplayName : foundation.Mark),
						Section = $"{foundation.Length:F0}x{foundation.Width:F0}x{foundation.Thickness:F0}",
						Mark = foundation.Mark,
						GroupBadgeText = cKKsOHvcM7I(foundation),
						IsSelected = isSelected
					};
					FoundationTreeItem foundationTreeItem2 = (foundationTreeItem.PairedRow = new FoundationTreeItem
					{
						Parent = foundation,
						Direction = "Y",
						DisplayName = "",
						Section = "",
						Mark = "",
						IsSelected = isSelected
					});
					foundationTreeItem2.PairedRow = foundationTreeItem;
					foundationTreeItem.SelectionToggledCallback = J3JsOiIMgRR;
					foundationTreeItem2.SelectionToggledCallback = J3JsOiIMgRR;
					FoundationListItems.Add(foundationTreeItem);
					FoundationListItems.Add(foundationTreeItem2);
					PrimaryFoundationRows.Add(foundationTreeItem);
					cu7s7ppLttg(foundation, foundationGroup);
				}
			}
			YSgsOeEgkYd();
			GNYsOn62nl3();
			TsGs7aLiKcV();
		}
		else
		{
			YSgsOeEgkYd();
		}
	}

	private void mh6sOmvEhFC(FoundationGroupModel foundationGroupModel_1, string string_20)
	{
		if (foundationGroupModel_1 == null || string.IsNullOrEmpty(string_20))
		{
			return;
		}
		FoundationSlabConfigData foundationSlabConfigData = FoundationSlabConfigStorage.E0EijkdGODB(ConfigFolderPath, string_20);
		if (foundationSlabConfigData == null)
		{
			return;
		}
		try
		{
			foundationGroupModel_1.TopRebarList.Clear();
			foundationGroupModel_1.BottomRebarList.Clear();
			foundationGroupModel_1.BottomReinforceList.Clear();
			foundationGroupModel_1.SideVerticalRebarList.Clear();
			foundationGroupModel_1.SideHorizontalRebarList.Clear();
			foundationGroupModel_1.ConstructionRebarList.Clear();
			foundationGroupModel_1.OtherConstructionRebarList.Clear();
			if (foundationSlabConfigData.TopRebarList != null)
			{
				foreach (FoundationRebarSetConfig topRebar in foundationSlabConfigData.TopRebarList)
				{
					foundationGroupModel_1.TopRebarList.Add(new FoundationRebarSetting
					{
						Direction = topRebar.Direction,
						Diameter = topRebar.Diameter,
						Spacing = topRebar.Spacing,
						BendEnabled = topRebar.BendEnabled,
						BendLength = topRebar.BendLength,
						BendLengthInner = ((topRebar.BendLengthInner <= 0.0) ? 1200.0 : topRebar.BendLengthInner),
						IsEnabled = topRebar.IsEnabled
					});
				}
			}
			if (foundationSlabConfigData.BottomRebarList != null)
			{
				foreach (FoundationRebarSetConfig bottomRebar in foundationSlabConfigData.BottomRebarList)
				{
					foundationGroupModel_1.BottomRebarList.Add(new FoundationRebarSetting
					{
						Direction = bottomRebar.Direction,
						Diameter = bottomRebar.Diameter,
						Spacing = bottomRebar.Spacing,
						BendEnabled = bottomRebar.BendEnabled,
						BendLength = bottomRebar.BendLength,
						BendLengthInner = ((bottomRebar.BendLengthInner <= 0.0) ? 1200.0 : bottomRebar.BendLengthInner),
						IsEnabled = bottomRebar.IsEnabled
					});
				}
			}
			if (foundationSlabConfigData.BottomReinforceList != null)
			{
				foreach (FoundationReinforceConfig bottomReinforce in foundationSlabConfigData.BottomReinforceList)
				{
					foundationGroupModel_1.BottomReinforceList.Add(new FoundationReinforceZone
					{
						ZoneName = bottomReinforce.ZoneName,
						ZoneLength = bottomReinforce.ZoneLength,
						ZoneWidth = bottomReinforce.ZoneWidth,
						IsXEnabled = bottomReinforce.IsXEnabled,
						DiameterX = bottomReinforce.DiameterX,
						IsYEnabled = bottomReinforce.IsYEnabled,
						DiameterY = bottomReinforce.DiameterY,
						Spacing = bottomReinforce.Spacing,
						IsEnabled = bottomReinforce.IsEnabled
					});
				}
			}
			if (foundationSlabConfigData.SideVerticalRebarList != null)
			{
				foreach (FoundationRebarSetConfig sideVerticalRebar in foundationSlabConfigData.SideVerticalRebarList)
				{
					foundationGroupModel_1.SideVerticalRebarList.Add(new FoundationRebarSetting
					{
						Direction = sideVerticalRebar.Direction,
						Diameter = sideVerticalRebar.Diameter,
						Spacing = sideVerticalRebar.Spacing,
						BendEnabled = sideVerticalRebar.BendEnabled,
						BendLength = sideVerticalRebar.BendLength,
						IsEnabled = sideVerticalRebar.IsEnabled,
						ShapeType = sideVerticalRebar.ShapeType
					});
				}
			}
			if (foundationSlabConfigData.SideHorizontalRebarList != null)
			{
				foreach (FoundationRebarSetConfig sideHorizontalRebar in foundationSlabConfigData.SideHorizontalRebarList)
				{
					foundationGroupModel_1.SideHorizontalRebarList.Add(new FoundationRebarSetting
					{
						Diameter = sideHorizontalRebar.Diameter,
						Spacing = sideHorizontalRebar.Spacing,
						Quantity = sideHorizontalRebar.Quantity,
						WingQuantity = sideHorizontalRebar.WingQuantity,
						DeepQuantity = sideHorizontalRebar.DeepQuantity,
						BendEnabled = sideHorizontalRebar.BendEnabled,
						BendLength = sideHorizontalRebar.BendLength,
						IsEnabled = sideHorizontalRebar.IsEnabled
					});
				}
			}
			if (foundationSlabConfigData.ConstructionRebarList != null)
			{
				foreach (FoundationConstructionConfig constructionRebar in foundationSlabConfigData.ConstructionRebarList)
				{
					double height = constructionRebar.Height;
					bool flag = !(height > 0.0) || height == 200.0 || height == 500.0;
					foundationGroupModel_1.ConstructionRebarList.Add(new FoundationChairSetting
					{
						Shape = constructionRebar.Shape,
						Diameter = constructionRebar.Diameter,
						Height = (flag ? 0.0 : height),
						IsAutoHeight = flag,
						Width = constructionRebar.Width,
						SpacingX = constructionRebar.SpacingX,
						SpacingY = constructionRebar.SpacingY,
						BendLength = constructionRebar.BendLength,
						IsEnabled = constructionRebar.IsEnabled
					});
				}
			}
			if (foundationSlabConfigData.OtherConstructionRebarList == null)
			{
				return;
			}
			foreach (FoundationOtherConstructionConfig otherConstructionRebar in foundationSlabConfigData.OtherConstructionRebarList)
			{
				foundationGroupModel_1.OtherConstructionRebarList.Add(new FoundationMeshLayerSetting
				{
					IsEnabled = otherConstructionRebar.IsEnabled,
					LayerQuantity = otherConstructionRebar.LayerQuantity,
					WingLayerQuantity = otherConstructionRebar.WingLayerQuantity,
					DeepLayerQuantity = otherConstructionRebar.DeepLayerQuantity,
					SpacingZ = (otherConstructionRebar.SpacingZ ?? "400"),
					DiameterX = otherConstructionRebar.DiameterX,
					DiameterY = otherConstructionRebar.DiameterY,
					Spacing = otherConstructionRebar.Spacing,
					BendLength = otherConstructionRebar.BendLength
				});
			}
		}
		catch (Exception)
		{
		}
	}

	private string n2gsOjxS6oX(IEnumerable<FoundationRebarSetting> ienumerable_0)
	{
		if (ienumerable_0 == null || !ienumerable_0.Any())
		{
			return "";
		}
		List<FoundationRebarSetting> list = ienumerable_0.Where((FoundationRebarSetting s) => s.IsEnabled).ToList();
		if (list.Count != 0)
		{
			return string.Join("; ", list.Select((FoundationRebarSetting x) => $"{x.Direction}: {x.Diameter}a{x.Spacing}"));
		}
		return "";
	}

	private string sdmsONkUA1o(IEnumerable<FoundationReinforceZone> ienumerable_0)
	{
		if (ienumerable_0 == null || !ienumerable_0.Any())
		{
			return "";
		}
		List<FoundationReinforceZone> list = ienumerable_0.Where((FoundationReinforceZone s) => s.IsEnabled).ToList();
		if (list.Count != 0)
		{
			return string.Join("; ", list.Select((FoundationReinforceZone x) => x.ZoneName));
		}
		return "";
	}

	private void aWwsOcHj9gQ(FoundationGroupModel foundationGroupModel_1, FoundationGroupModel foundationGroupModel_2)
	{
		if (foundationGroupModel_1 == null)
		{
			return;
		}
		TopRebarList.Clear();
		foreach (FoundationRebarSetting topRebar in foundationGroupModel_1.TopRebarList)
		{
			TopRebarList.Add(topRebar);
		}
		BottomRebarList.Clear();
		foreach (FoundationRebarSetting bottomRebar in foundationGroupModel_1.BottomRebarList)
		{
			BottomRebarList.Add(bottomRebar);
		}
		BottomReinforceList.Clear();
		foreach (FoundationReinforceZone bottomReinforce in foundationGroupModel_1.BottomReinforceList)
		{
			BottomReinforceList.Add(bottomReinforce);
		}
		SideHorizontalRebarList.Clear();
		foreach (FoundationRebarSetting sideHorizontalRebar in foundationGroupModel_1.SideHorizontalRebarList)
		{
			SideHorizontalRebarList.Add(sideHorizontalRebar);
		}
		SideVerticalRebarList.Clear();
		foreach (FoundationRebarSetting sideVerticalRebar in foundationGroupModel_1.SideVerticalRebarList)
		{
			SideVerticalRebarList.Add(sideVerticalRebar);
		}
		ConstructionRebarList.Clear();
		foreach (FoundationChairSetting constructionRebar in foundationGroupModel_1.ConstructionRebarList)
		{
			if (constructionRebar.IsAutoHeight || constructionRebar.Height <= 0.0 || constructionRebar.Height == 200.0 || constructionRebar.Height == 500.0)
			{
				constructionRebar.IsAutoHeight = true;
				constructionRebar.Height = eqlsOP4uLPl();
			}
			ConstructionRebarList.Add(constructionRebar);
		}
		OtherConstructionRebarList.Clear();
		foreach (FoundationMeshLayerSetting otherConstructionRebar in foundationGroupModel_1.OtherConstructionRebarList)
		{
			OtherConstructionRebarList.Add(otherConstructionRebar);
		}
		if (foundationGroupModel_1.Foundations.Any())
		{
			SelectedFoundation = foundationGroupModel_1.Foundations[0];
		}
		UrTsOD85BUY();
		k8JsOvnBgVM();
	}

	private void PwcsOTVekPo(FoundationRebarSetting foundationRebarSetting_0, double double_16, double double_17)
	{
		double num = double_16 - 2.0 * double_17;
		if (!(num > 0.0) || foundationRebarSetting_0.Spacing <= 0.0)
		{
			foundationRebarSetting_0.Quantity = 2;
			foundationRebarSetting_0.ActualSpacing = 100.0;
			return;
		}
		double num2 = Math.Max(50.0, foundationRebarSetting_0.Spacing);
		int num3 = Math.Min(500, (int)Math.Floor(num / num2) + 1);
		if (num3 < 2)
		{
			num3 = 2;
		}
		double value = num / (double)(num3 - 1);
		foundationRebarSetting_0.Quantity = num3;
		foundationRebarSetting_0.ActualSpacing = Math.Round(value, 0);
	}

	private void GkCsO3XDgkp(FoundationReinforceZone foundationReinforceZone_0)
	{
		_ = foundationReinforceZone_0.Spacing;
	}

	private void rejsOZ99C7j(FoundationRebarSetting foundationRebarSetting_0, double double_16)
	{
		if (double_16 > 0.0)
		{
			if (foundationRebarSetting_0.WingQuantity <= 0)
			{
				if (foundationRebarSetting_0.Quantity <= 0)
				{
					if (foundationRebarSetting_0.Spacing <= 0.0)
					{
						foundationRebarSetting_0.Quantity = 1;
						foundationRebarSetting_0.WingQuantity = 1;
						foundationRebarSetting_0.ActualSpacing = Math.Round(double_16 / 2.0, 0);
						return;
					}
					int num = (int)Math.Floor(double_16 / foundationRebarSetting_0.Spacing);
					if (num < 1)
					{
						num = 1;
					}
					double value = double_16 / (double)(num + 1);
					foundationRebarSetting_0.Quantity = num;
					foundationRebarSetting_0.WingQuantity = num;
					foundationRebarSetting_0.ActualSpacing = Math.Round(value, 0);
				}
				else
				{
					int num2 = (foundationRebarSetting_0.WingQuantity = foundationRebarSetting_0.Quantity);
					double value2 = ((num2 > 0) ? (double_16 / (double)(num2 + 1)) : double_16);
					foundationRebarSetting_0.ActualSpacing = Math.Round(value2, 0);
				}
			}
			else
			{
				foundationRebarSetting_0.Quantity = foundationRebarSetting_0.WingQuantity;
				double value3 = double_16 / (double)(foundationRebarSetting_0.WingQuantity + 1);
				foundationRebarSetting_0.ActualSpacing = Math.Round(value3, 0);
			}
		}
		else
		{
			foundationRebarSetting_0.ActualSpacing = 0.0;
		}
	}

	public double eqlsOP4uLPl()
	{
		if (SelectedFoundation == null)
		{
			return 0.0;
		}
		double thickness = SelectedFoundation.Thickness;
		double coverTop = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop;
		double coverBottom = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom;
		FoundationRebarSetting foundationRebarSetting2 = TopRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting foundationRebarSetting3 = TopRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		FoundationRebarSetting foundationRebarSetting4 = BottomRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting foundationRebarSetting5 = BottomRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		double num = ((foundationRebarSetting2 != null && foundationRebarSetting2.IsEnabled) ? YtUsO707DuQ(foundationRebarSetting2.Diameter) : 0.0);
		double num2 = ((foundationRebarSetting3 != null && foundationRebarSetting3.IsEnabled) ? YtUsO707DuQ(foundationRebarSetting3.Diameter) : 0.0);
		double num3 = ((foundationRebarSetting4 != null && foundationRebarSetting4.IsEnabled) ? YtUsO707DuQ(foundationRebarSetting4.Diameter) : 0.0);
		double num4 = ((foundationRebarSetting5 != null && foundationRebarSetting5.IsEnabled) ? YtUsO707DuQ(foundationRebarSetting5.Diameter) : 0.0);
		double num5 = num + num2;
		double num6 = num3 + num4;
		double num7 = thickness - coverTop - coverBottom - num5 - num6;
		if (num7 < 50.0)
		{
			num7 = Math.Max(50.0, thickness - coverTop - coverBottom);
		}
		return Math.Round(num7, 0);
	}

	private void HbXsORgJgCw()
	{
		if (QsjsELA8JSh != null)
		{
			List<string> list = (from RebarBarType x in new FilteredElementCollector(QsjsELA8JSh).OfClass(typeof(RebarBarType))
				select x.Name into x
				orderby x
				select x).ToList();
			BarDiameters = (list.Any() ? list : new List<string> { "D10", "D12", "D14", "D16", "D18", "D20", "D22", "D25", "D28", "D32" });
			OnPropertyChanged("BarDiameters");
			List<string> list2 = (from RebarHookType x in new FilteredElementCollector(QsjsELA8JSh).OfClass(typeof(RebarHookType))
				select x.Name into x
				orderby x
				select x).ToList();
			HookTypes = (list2.Any() ? list2 : new List<string> { "Stirrup/Tie - 135 deg." });
			OnPropertyChanged("HookTypes");
		}
	}

	private void DblsOJmAB08()
	{
		OnPropertyChanged("IsGeneralTabSelected");
		OnPropertyChanged("IsMainRebarTabSelected");
		OnPropertyChanged("IsReinforceTabSelected");
		OnPropertyChanged("IsConstructionTabSelected");
		OnPropertyChanged("IsGeometryTabSelected");
		OnPropertyChanged("IsCoreUpstandTabSelected");
		OnPropertyChanged("IsTopRebarTabSelected");
		OnPropertyChanged("IsBottomRebarTabSelected");
		OnPropertyChanged("IsBottomReinforceTabSelected");
		OnPropertyChanged("IsSideVerticalTabSelected");
		OnPropertyChanged("IsSideHorizontalTabSelected");
		OnPropertyChanged("IsOtherConstructionTabSelected");
		OnPropertyChanged("IsSideSubTabSelected");
		OnPropertyChanged("IsChairAndMiddleSubTabSelected");
		OnPropertyChanged("IsCoreUpstandSubTabSelected");
		UrTsOD85BUY();
	}

	public void UrTsOD85BUY()
	{
		OnPropertyChanged("TopRebarX");
		OnPropertyChanged("TopRebarY");
		OnPropertyChanged("BottomRebarX");
		OnPropertyChanged("BottomRebarY");
		OnPropertyChanged("BottomReinforceItem");
		OnPropertyChanged("SideVerticalX");
		OnPropertyChanged("SideVerticalY");
		OnPropertyChanged("IsSideVerticalEnabled");
		OnPropertyChanged("SideHorizontalItem");
		OnPropertyChanged("SideHorizontalWingLabel");
		OnPropertyChanged("IsSideHorizontalDeepVisible");
		OnPropertyChanged("ConstructionItem");
		OnPropertyChanged("OtherConstructionItem");
	}

	private (double, double) DJisObUBlmj()
	{
		if (SelectedFoundation != null)
		{
			if (!SelectedFoundation.HasCustomDirection || SelectedFoundation.BoundaryVertices == null || SelectedFoundation.BoundaryVertices.Count == 0)
			{
				return (SelectedFoundation.Length, SelectedFoundation.Width);
			}
			XYZ SN63ruBZFRG = SelectedFoundation.DirectionX ?? XYZ.BasisX;
			XYZ SOJ3r1rd5MC = SelectedFoundation.DirectionY ?? XYZ.BasisY;
			List<double> source = SelectedFoundation.BoundaryVertices.Select(((double X, double Y) p) => p.X * SN63ruBZFRG.X + p.Y * SN63ruBZFRG.Y).ToList();
			List<double> source2 = SelectedFoundation.BoundaryVertices.Select(((double X, double Y) p) => p.X * SOJ3r1rd5MC.X + p.Y * SOJ3r1rd5MC.Y).ToList();
			double num = source.Min();
			double num2 = source.Max();
			double num3 = source2.Min();
			double num4 = source2.Max();
			return (num2 - num, num4 - num3);
		}
		return (0.0, 0.0);
	}

	public void k8JsOvnBgVM()
	{
		if (xbys4lyd5Wv > 0 || cIps4eeIe74 || cIos4MBGM09)
		{
			return;
		}
		cIps4eeIe74 = true;
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			G1Os7d8nVvP();
			KNMsOVaSSrG();
			nojs1gUeyiq();
			zKUs1434mqM(bool_41: true);
			zKUs1434mqM(bool_41: false);
			HasPendingParameterChanges = false;
			long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			ASHsaMlpxZl?.Invoke();
			long elapsedMilliseconds2 = stopwatch.ElapsedMilliseconds;
			olEsErxvwWt?.Invoke();
			FoundationPerfLogger.qRPsXF3AfTO($"    UpdateAllCanvas: tinh+sinh hinh {elapsedMilliseconds} ms, ve 2D {elapsedMilliseconds2 - elapsedMilliseconds} ms, 3D {stopwatch.ElapsedMilliseconds - elapsedMilliseconds2} ms | MB {ElevationShapes.Count + ElevationLines.Count + ElevationTexts.Count} / MC1 {SectionXShapes.Count + SectionXLines.Count + SectionXTexts.Count} / MC2 {SectionYShapes.Count + SectionYLines.Count + SectionYTexts.Count} doi tuong");
		}
		catch (Exception)
		{
		}
		finally
		{
			cIps4eeIe74 = false;
			DispatcherTimer kGqsEx13qwS = KGqsEx13qwS;
			if (kGqsEx13qwS != null)
			{
				kGqsEx13qwS.Stop();
			}
		}
	}

	private void jw6sOBaO8TZ()
	{
		ElevationShapes.Clear();
		ElevationLines.Clear();
		ElevationTexts.Clear();
		if (SelectedFoundation == null)
		{
			return;
		}
		double num = 1050.0;
		double num2 = 620.0;
		double num3 = Math.Min(num, num2) - 120.0;
		double val = Math.Max(SelectedFoundation.Length, SelectedFoundation.Width);
		double w5q3rKDqmun = num3 / Math.Max(1.0, val);
		double num4 = SelectedFoundation.Length * w5q3rKDqmun;
		double num5 = SelectedFoundation.Width * w5q3rKDqmun;
		double CDD3raEVh6h = (num - num4) / 2.0;
		double BJi3rEdXkeQ = (num2 - num5) / 2.0;
		if (SelectedFoundation.BoundaryVertices == null || SelectedFoundation.BoundaryVertices.Count < 3)
		{
			ElevationShapes.Add(new PreviewShapeItem
			{
				Points = FormattableString.Invariant($"{CDD3raEVh6h},{BJi3rEdXkeQ} {CDD3raEVh6h + num4},{BJi3rEdXkeQ} {CDD3raEVh6h + num4},{BJi3rEdXkeQ + num5} {CDD3raEVh6h},{BJi3rEdXkeQ + num5}"),
				Stroke = "#B0BEC5",
				Thickness = 2.0,
				Fill = "#37474F"
			});
		}
		else
		{
			List<string> values = SelectedFoundation.BoundaryVertices.Select(((double X, double Y) v) => FormattableString.Invariant($"{CDD3raEVh6h + v.X * w5q3rKDqmun},{BJi3rEdXkeQ + v.Y * w5q3rKDqmun}")).ToList();
			ElevationShapes.Add(new PreviewShapeItem
			{
				Points = string.Join(" ", values),
				Stroke = "#B0BEC5",
				Thickness = 2.0,
				Fill = "#37474F"
			});
			if (SelectedFoundation.SelectedEdgeIndex >= 0)
			{
				int selectedEdgeIndex = SelectedFoundation.SelectedEdgeIndex;
				int index = (selectedEdgeIndex + 1) % SelectedFoundation.BoundaryVertices.Count;
				(double, double) tuple = SelectedFoundation.BoundaryVertices[selectedEdgeIndex];
				(double, double) tuple2 = SelectedFoundation.BoundaryVertices[index];
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = CDD3raEVh6h + tuple.Item1 * w5q3rKDqmun,
					Y1 = BJi3rEdXkeQ + tuple.Item2 * w5q3rKDqmun,
					X2 = CDD3raEVh6h + tuple2.Item1 * w5q3rKDqmun,
					Y2 = BJi3rEdXkeQ + tuple2.Item2 * w5q3rKDqmun,
					Stroke = "#FF4081",
					Thickness = 4.0,
					StrokeDashArray = "6 3"
				});
				double num6 = CDD3raEVh6h + (tuple.Item1 + tuple2.Item1) / 2.0 * w5q3rKDqmun;
				double num7 = BJi3rEdXkeQ + (tuple.Item2 + tuple2.Item2) / 2.0 * w5q3rKDqmun;
				double num8 = tuple2.Item1 - tuple.Item1;
				double num9 = tuple2.Item2 - tuple.Item2;
				if (SelectedFoundation.IsPerpendicular)
				{
					double num10 = num8;
					num8 = 0.0 - num9;
					num9 = num10;
				}
				double num11 = Math.Sqrt(num8 * num8 + num9 * num9);
				if (num11 > 0.001)
				{
					num8 /= num11;
					num9 /= num11;
				}
				double num12 = 30.0;
				double num13 = num6 + num8 * num12;
				double num14 = num7 + num9 * num12;
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num6,
					Y1 = num7,
					X2 = num13,
					Y2 = num14,
					Stroke = "#FF4081",
					Thickness = 2.0
				});
				double num15 = 6.0;
				double num16 = Math.Atan2(num9, num8) + Math.PI * 5.0 / 6.0;
				double x = num13 + num15 * Math.Cos(num16);
				double y = num14 + num15 * Math.Sin(num16);
				double num17 = Math.Atan2(num9, num8) - Math.PI * 5.0 / 6.0;
				double x2 = num13 + num15 * Math.Cos(num17);
				double y2 = num14 + num15 * Math.Sin(num17);
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num13,
					Y1 = num14,
					X2 = x,
					Y2 = y,
					Stroke = "#FF4081",
					Thickness = 2.0
				});
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num13,
					Y1 = num14,
					X2 = x2,
					Y2 = y2,
					Stroke = "#FF4081",
					Thickness = 2.0
				});
				ElevationTexts.Add(new PreviewTextItem
				{
					X = num13 + num8 * 10.0 - 5.0,
					Y = num14 + num9 * 10.0 - 8.0,
					Text = "X",
					Color = "#FF4081",
					FontSize = 14.0,
					FontWeight = "Bold"
				});
			}
		}
		p3bsOG2iwbR(CDD3raEVh6h, BJi3rEdXkeQ, w5q3rKDqmun);
		double double_ = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide * w5q3rKDqmun;
		FoundationRebarSetting foundationRebarSetting2 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		if (foundationRebarSetting2 != null && foundationRebarSetting2.Quantity > 1)
		{
			NMisOwGJYT4(ElevationLines, foundationRebarSetting2, SelectedFoundation.DirectionX, w5q3rKDqmun, CDD3raEVh6h, BJi3rEdXkeQ, double_, "#00E5FF");
		}
		FoundationRebarSetting foundationRebarSetting3 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		if (foundationRebarSetting3 != null && foundationRebarSetting3.Quantity > 1)
		{
			NMisOwGJYT4(ElevationLines, foundationRebarSetting3, SelectedFoundation.DirectionY, w5q3rKDqmun, CDD3raEVh6h, BJi3rEdXkeQ, double_, "#00E5FF");
		}
		FoundationRebarSetting foundationRebarSetting4 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		if (foundationRebarSetting4 != null && foundationRebarSetting4.Quantity > 1)
		{
			NMisOwGJYT4(ElevationLines, foundationRebarSetting4, SelectedFoundation.DirectionX, w5q3rKDqmun, CDD3raEVh6h, BJi3rEdXkeQ, double_, "#FFCA28", bool_41: true);
		}
		FoundationRebarSetting foundationRebarSetting5 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		if (foundationRebarSetting5 != null && foundationRebarSetting5.Quantity > 1)
		{
			NMisOwGJYT4(ElevationLines, foundationRebarSetting5, SelectedFoundation.DirectionY, w5q3rKDqmun, CDD3raEVh6h, BJi3rEdXkeQ, double_, "#FFCA28", bool_41: true);
		}
		FoundationRebarSetting foundationRebarSetting6 = SideVerticalRebarList.FirstOrDefault((FoundationRebarSetting r) => r.IsEnabled);
		if (IsSideVerticalTabSelected && foundationRebarSetting6 != null && SelectedFoundation.BoundaryVertices != null && SelectedFoundation.BoundaryVertices.Count >= 3)
		{
			List<string> values2 = SelectedFoundation.BoundaryVertices.Select(((double X, double Y) v) => FormattableString.Invariant($"{CDD3raEVh6h + v.X * w5q3rKDqmun},{BJi3rEdXkeQ + v.Y * w5q3rKDqmun}")).ToList();
			ElevationShapes.Add(new PreviewShapeItem
			{
				Points = string.Join(" ", values2),
				Stroke = "#00E676",
				Thickness = 2.0,
				Fill = "Transparent"
			});
		}
		FoundationRebarSetting foundationRebarSetting7 = SideHorizontalRebarList.FirstOrDefault((FoundationRebarSetting r) => r.IsEnabled);
		FoundationRebarSetting foundationRebarSetting8 = SideVerticalRebarList.FirstOrDefault((FoundationRebarSetting r) => r.IsEnabled);
		if (IsSideHorizontalTabSelected && foundationRebarSetting7 != null && (((foundationRebarSetting7.WingQuantity >= 0) ? foundationRebarSetting7.WingQuantity : 0) + ((foundationRebarSetting7.DeepQuantity >= 0) ? foundationRebarSetting7.DeepQuantity : 0) + foundationRebarSetting7.Quantity > 0 || foundationRebarSetting7.Spacing > 0.0) && SelectedFoundation.BoundaryVertices != null && SelectedFoundation.BoundaryVertices.Count >= 3)
		{
			double num18 = ((foundationRebarSetting8 != null && foundationRebarSetting8.IsEnabled) ? YtUsO707DuQ(foundationRebarSetting8.Diameter) : 0.0);
			double num19 = YtUsO707DuQ(foundationRebarSetting7.Diameter);
			double num20 = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide + num18 + num19 / 2.0;
			List<string> values3 = FoundationPreviewBuilder.N5QijRT3XRM(SelectedFoundation.BoundaryVertices, num20).Select(((double X, double Y) v) => FormattableString.Invariant($"{CDD3raEVh6h + v.X * w5q3rKDqmun},{BJi3rEdXkeQ + v.Y * w5q3rKDqmun}")).ToList();
			ElevationShapes.Add(new PreviewShapeItem
			{
				Points = string.Join(" ", values3),
				Stroke = "#AB47BC",
				Thickness = 2.2,
				Fill = "Transparent"
			});
			if (SelectedFoundation.HasCompositeCoreStep && SelectedFoundation.CompositeInnerBoundaryVertices != null && SelectedFoundation.CompositeInnerBoundaryVertices.Count >= 3)
			{
				List<string> values4 = FoundationPreviewBuilder.N5QijRT3XRM(SelectedFoundation.CompositeInnerBoundaryVertices, 0.0 - num20).Select(((double X, double Y) v) => FormattableString.Invariant($"{CDD3raEVh6h + v.X * w5q3rKDqmun},{BJi3rEdXkeQ + v.Y * w5q3rKDqmun}")).ToList();
				ElevationShapes.Add(new PreviewShapeItem
				{
					Points = string.Join(" ", values4),
					Stroke = "#AB47BC",
					Thickness = 2.2,
					Fill = "Transparent"
				});
			}
		}
		FoundationMeshLayerSetting foundationMeshLayerSetting2 = OtherConstructionRebarList.FirstOrDefault((FoundationMeshLayerSetting r) => r.IsEnabled);
		if (IsOtherConstructionTabSelected && foundationMeshLayerSetting2 != null)
		{
			FoundationRebarSetting jt3YOJnfIaibehPx7HOP_ = new FoundationRebarSetting
			{
				Direction = "X",
				Diameter = foundationMeshLayerSetting2.DiameterX,
				Spacing = foundationMeshLayerSetting2.Spacing,
				Quantity = 2
			};
			FoundationRebarSetting foundationRebarSetting_2 = new FoundationRebarSetting
			{
				Direction = "Y",
				Diameter = foundationMeshLayerSetting2.DiameterY,
				Spacing = foundationMeshLayerSetting2.Spacing,
				Quantity = 2
			};
			NMisOwGJYT4(ElevationLines, jt3YOJnfIaibehPx7HOP_, SelectedFoundation.DirectionX, w5q3rKDqmun, CDD3raEVh6h, BJi3rEdXkeQ, double_, "#AB47BC");
			NMisOwGJYT4(ElevationLines, foundationRebarSetting_2, SelectedFoundation.DirectionY, w5q3rKDqmun, CDD3raEVh6h, BJi3rEdXkeQ, double_, "#AB47BC");
		}
		double num21 = 30.0;
		double num22 = 4.0;
		if (SelectedFoundation.BoundaryVertices == null || SelectedFoundation.BoundaryVertices.Count < 3)
		{
			return;
		}
		List<(double, double)> boundaryVertices = SelectedFoundation.BoundaryVertices;
		for (int num23 = 0; num23 < boundaryVertices.Count; num23++)
		{
			(double, double) tuple3 = boundaryVertices[num23];
			(double, double) tuple4 = boundaryVertices[(num23 + 1) % boundaryVertices.Count];
			double num24 = CDD3raEVh6h + tuple3.Item1 * w5q3rKDqmun;
			double num25 = BJi3rEdXkeQ + tuple3.Item2 * w5q3rKDqmun;
			double num26 = CDD3raEVh6h + tuple4.Item1 * w5q3rKDqmun;
			double num27 = BJi3rEdXkeQ + tuple4.Item2 * w5q3rKDqmun;
			double num28 = num26 - num24;
			double num29 = num27 - num25;
			double num30 = Math.Sqrt(num28 * num28 + num29 * num29);
			if (!(num30 < 1.0))
			{
				double num31 = num29 / num30;
				double num32 = (0.0 - num28) / num30;
				double num33 = num24 + num31 * num21;
				double num34 = num25 + num32 * num21;
				double num35 = num26 + num31 * num21;
				double num36 = num27 + num32 * num21;
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num33,
					Y1 = num34,
					X2 = num35,
					Y2 = num36,
					Stroke = "#78909C",
					Thickness = 1.0
				});
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num33 - num31 * num22,
					Y1 = num34 - num32 * num22,
					X2 = num33 + num31 * num22,
					Y2 = num34 + num32 * num22,
					Stroke = "#78909C",
					Thickness = 1.0
				});
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num35 - num31 * num22,
					Y1 = num36 - num32 * num22,
					X2 = num35 + num31 * num22,
					Y2 = num36 + num32 * num22,
					Stroke = "#78909C",
					Thickness = 1.0
				});
				double num37 = 5.0;
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num24 + num31 * num37,
					Y1 = num25 + num32 * num37,
					X2 = num33 + num31 * num22,
					Y2 = num34 + num32 * num22,
					Stroke = "#78909C",
					Thickness = 0.5
				});
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num26 + num31 * num37,
					Y1 = num27 + num32 * num37,
					X2 = num35 + num31 * num22,
					Y2 = num36 + num32 * num22,
					Stroke = "#78909C",
					Thickness = 0.5
				});
				double value = Math.Sqrt((tuple4.Item1 - tuple3.Item1) * (tuple4.Item1 - tuple3.Item1) + (tuple4.Item2 - tuple3.Item2) * (tuple4.Item2 - tuple3.Item2));
				double num38 = (num33 + num35) / 2.0;
				double num39 = (num34 + num36) / 2.0;
				double num40 = Math.Atan2(num29, num28) * 180.0 / Math.PI;
				if (!(num40 <= 90.0) || num40 <= -90.0)
				{
					num40 += 180.0;
				}
				double num41 = 12.0;
				double num42 = num38 + num31 * num41;
				double num43 = num39 + num32 * num41;
				num42 -= 15.0;
				num43 -= 8.0;
				ElevationTexts.Add(new PreviewTextItem
				{
					X = num42,
					Y = num43,
					Text = $"{value:F0}",
					Color = "#B0BEC5",
					FontSize = 14.0,
					Rotation = num40
				});
			}
		}
	}

	private void p3bsOG2iwbR(double double_16, double double_17, double double_18)
	{
		if (!IsCoreToolMode)
		{
			return;
		}
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation == null || !selectedFoundation.HasCoreStep)
		{
			return;
		}
		if (selectedFoundation.HasCompositeCoreStep && selectedFoundation.CompositeInnerBoundaryVertices.Count >= 3)
		{
			IEnumerable<string> values = selectedFoundation.CompositeInnerBoundaryVertices.Select(((double X, double Y) p) => FormattableString.Invariant($"{double_16 + p.X * double_18},{double_17 + p.Y * double_18}"));
			ElevationShapes.Add(new PreviewShapeItem
			{
				Points = string.Join(" ", values),
				Stroke = "#7C4DFF",
				Thickness = 2.2,
				Fill = "#223F2B96"
			});
		}
		IEnumerable<string> values2 = selectedFoundation.CoreBoundaryVertices.Select(((double X, double Y) p) => FormattableString.Invariant($"{double_16 + p.X * double_18},{double_17 + p.Y * double_18}"));
		ElevationShapes.Add(new PreviewShapeItem
		{
			Points = string.Join(" ", values2),
			Stroke = "#AB47BC",
			Thickness = 3.0,
			Fill = "#334A148C"
		});
		XYZ GaI3rdKel9a = selectedFoundation.DirectionX ?? XYZ.BasisX;
		XYZ yUS3rpnscNy = selectedFoundation.DirectionY ?? XYZ.BasisY;
		List<(double, double)> list = selectedFoundation.BoundaryVertices.Select(((double X, double Y) p) => (p.X * GaI3rdKel9a.X + p.Y * GaI3rdKel9a.Y, p.X * yUS3rpnscNy.X + p.Y * yUS3rpnscNy.Y)).ToList();
		if (list.Count >= 3)
		{
			double double_19 = list.Min(((double U, double V) p) => p.U);
			double double_20 = list.Max(((double U, double V) p) => p.U);
			double double_21 = list.Min(((double U, double V) p) => p.V);
			double double_22 = list.Max(((double U, double V) p) => p.V);
			cQwsOh8bdPy(double_16, double_17, double_18, double_19, selectedFoundation.SectionCutV, double_20, selectedFoundation.SectionCutV, GaI3rdKel9a, yUS3rpnscNy, "PX");
			cQwsOh8bdPy(double_16, double_17, double_18, selectedFoundation.SectionCutU, double_21, selectedFoundation.SectionCutU, double_22, GaI3rdKel9a, yUS3rpnscNy, "PY");
		}
	}

	private void cQwsOh8bdPy(double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, XYZ xyz_0, XYZ xyz_1, string string_20)
	{
		double num = double_21 - double_19;
		double num2 = double_22 - double_20;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.001)
		{
			double num4 = 25.0 / double_18;
			double num5 = num / num3;
			double num6 = num2 / num3;
			double num7 = double_19 - num5 * num4;
			double num8 = double_20 - num6 * num4;
			double num9 = double_21 + num5 * num4;
			double num10 = double_22 + num6 * num4;
			double num11 = num7 * xyz_0.X + num8 * xyz_1.X;
			double num12 = num7 * xyz_0.Y + num8 * xyz_1.Y;
			double num13 = num9 * xyz_0.X + num10 * xyz_1.X;
			double num14 = num9 * xyz_0.Y + num10 * xyz_1.Y;
			double num15 = double_16 + num11 * double_18;
			double num16 = double_17 + num12 * double_18;
			double num17 = double_16 + num13 * double_18;
			double num18 = double_17 + num14 * double_18;
			ElevationLines.Add(new PreviewLineItem
			{
				X1 = num15,
				Y1 = num16,
				X2 = num17,
				Y2 = num18,
				Stroke = "#607D8B",
				Thickness = 0.8,
				StrokeDashArray = "6 4"
			});
			ElevationTexts.Add(new PreviewTextItem
			{
				X = num15 - num5 * 18.0 - 8.0,
				Y = num16 - num6 * 18.0 - 7.0,
				Text = string_20,
				Color = "#90A4AE",
				FontSize = 11.0,
				FontWeight = "Bold"
			});
			ElevationTexts.Add(new PreviewTextItem
			{
				X = num17 + num5 * 6.0 - 2.0,
				Y = num18 + num6 * 6.0 - 7.0,
				Text = string_20,
				Color = "#90A4AE",
				FontSize = 11.0,
				FontWeight = "Bold"
			});
		}
	}

	private void NMisOwGJYT4(ObservableCollection<PreviewLineItem> observableCollection_18, FoundationRebarSetting foundationRebarSetting_0, XYZ xyz_0, double double_16, double double_17, double double_18, double double_19, string string_20, bool bool_41 = false)
	{
		if (SelectedFoundation == null || SelectedFoundation.BoundaryVertices == null || SelectedFoundation.BoundaryVertices.Count < 3)
		{
			return;
		}
		double BH03XVX87An = xyz_0.X;
		double Kw53XnrK9Mt = xyz_0.Y;
		double num = Math.Sqrt(BH03XVX87An * BH03XVX87An + Kw53XnrK9Mt * Kw53XnrK9Mt);
		if (!(num >= 0.001))
		{
			return;
		}
		BH03XVX87An /= num;
		Kw53XnrK9Mt /= num;
		double UPY3Xs4ysQE = 0.0 - Kw53XnrK9Mt;
		double rZ93XH7Au0N = BH03XVX87An;
		var list = SelectedFoundation.BoundaryVertices.Select(((double X, double Y) p) => new
		{
			X = p.X * double_16,
			Y = p.Y * double_16,
			U = p.X * double_16 * BH03XVX87An + p.Y * double_16 * Kw53XnrK9Mt,
			V = p.X * double_16 * UPY3Xs4ysQE + p.Y * double_16 * rZ93XH7Au0N
		}).ToList();
		double num2 = list.Min(anon3 => anon3.V) + double_19;
		double num3 = list.Max(anon3 => anon3.V) - double_19;
		if (!(num2 < num3))
		{
			return;
		}
		bool flag = foundationRebarSetting_0.Direction == "X";
		double num4;
		if (bool_41)
		{
			num4 = ((!flag) ? 0.78 : 0.8);
		}
		else
		{
			num4 = ((!flag) ? 0.22 : 0.2);
		}
		double num5 = num2 + (num3 - num2) * num4;
		List<double> list2 = new List<double>();
		for (int num6 = 0; num6 < list.Count; num6++)
		{
			var anon = list[num6];
			var anon2 = list[(num6 + 1) % list.Count];
			double v = anon.V;
			double v2 = anon2.V;
			if ((!(v > num5) && !(v2 <= num5)) || (!(v2 > num5) && v > num5))
			{
				double num7 = (num5 - v) / (v2 - v);
				double item = anon.U + num7 * (anon2.U - anon.U);
				list2.Add(item);
			}
		}
		list2.Sort();
		for (int num8 = 0; num8 < list2.Count - 1; num8 += 2)
		{
			double num9 = list2[num8] + double_19;
			double num10 = list2[num8 + 1] - double_19;
			if (!(num10 > num9))
			{
				continue;
			}
			double num11 = num9 * BH03XVX87An + num5 * UPY3Xs4ysQE;
			double num12 = num9 * Kw53XnrK9Mt + num5 * rZ93XH7Au0N;
			double num13 = num10 * BH03XVX87An + num5 * UPY3Xs4ysQE;
			double num14 = num10 * Kw53XnrK9Mt + num5 * rZ93XH7Au0N;
			int num15;
			string text;
			if (foundationRebarSetting_0.Layer == FoundationRebarLayer.Top)
			{
				num15 = 1;
			}
			else
			{
				num15 = ((foundationRebarSetting_0.Layer == FoundationRebarLayer.Bottom) ? 1 : 0);
				if (num15 == 0)
				{
					text = string_20;
					goto IL_02fa;
				}
			}
			text = "#90A4AE";
			goto IL_02fa;
			IL_02fa:
			string stroke = text;
			string color;
			if (num15 != 0)
			{
				color = ((!bool_41) ? "#00E5FF" : "#FFCA28");
			}
			else
			{
				color = string_20;
			}
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_17 + num11,
				Y1 = double_18 + num12,
				X2 = double_17 + num13,
				Y2 = double_18 + num14,
				Stroke = stroke,
				Thickness = ((!bool_41) ? 2.2 : 1.8),
				StrokeDashArray = ((!bool_41) ? null : "6 3")
			});
			double num16 = 12.0;
			double num17 = ((!bool_41) ? 1.0 : (-1.0));
			double num18 = ((!flag) ? UPY3Xs4ysQE : (0.0 - UPY3Xs4ysQE)) * num16 * num17;
			double num19 = ((!flag) ? rZ93XH7Au0N : (0.0 - rZ93XH7Au0N)) * num16 * num17;
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_17 + num11,
				Y1 = double_18 + num12,
				X2 = double_17 + num11 + num18,
				Y2 = double_18 + num12 + num19,
				Stroke = stroke,
				Thickness = 1.8
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_17 + num13,
				Y1 = double_18 + num14,
				X2 = double_17 + num13 + num18,
				Y2 = double_18 + num14 + num19,
				Stroke = stroke,
				Thickness = 1.8
			});
			double num20 = num9 + (num10 - num9) * ((!bool_41) ? 0.18 : 0.82);
			double num21 = num20 * BH03XVX87An + num2 * UPY3Xs4ysQE;
			double num22 = num20 * Kw53XnrK9Mt + num2 * rZ93XH7Au0N;
			double num23 = num20 * BH03XVX87An + num3 * UPY3Xs4ysQE;
			double num24 = num20 * Kw53XnrK9Mt + num3 * rZ93XH7Au0N;
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_17 + num21,
				Y1 = double_18 + num22,
				X2 = double_17 + num23,
				Y2 = double_18 + num24,
				Stroke = "#78909C",
				Thickness = 1.0,
				StrokeDashArray = "4,3"
			});
			double num25 = 6.0;
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_17 + num21 - BH03XVX87An * num25,
				Y1 = double_18 + num22 - Kw53XnrK9Mt * num25,
				X2 = double_17 + num21 + BH03XVX87An * num25,
				Y2 = double_18 + num22 + Kw53XnrK9Mt * num25,
				Stroke = "#78909C",
				Thickness = 1.2
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_17 + num23 - BH03XVX87An * num25,
				Y1 = double_18 + num24 - Kw53XnrK9Mt * num25,
				X2 = double_17 + num23 + BH03XVX87An * num25,
				Y2 = double_18 + num24 + Kw53XnrK9Mt * num25,
				Stroke = "#78909C",
				Thickness = 1.2
			});
			string value = Regex.Match(foundationRebarSetting_0.Diameter ?? "16", "\\d+").Value;
			if (string.IsNullOrEmpty(value))
			{
				value = "16";
			}
			string text2 = $"@{value}a{foundationRebarSetting_0.Spacing}";
			string text3;
			if (bool_41)
			{
				text3 = ((!(foundationRebarSetting_0.Direction == "Y")) ? "X-TOP" : "Y-TOP");
			}
			else
			{
				text3 = ((!(foundationRebarSetting_0.Direction == "Y")) ? "X-BOT" : "Y-BOT");
			}
			string text4 = text3 + ": " + text2;
			double num26 = Math.Atan2(Kw53XnrK9Mt, BH03XVX87An) * 180.0 / Math.PI;
			if (!(num26 <= 90.0) || num26 <= -90.0)
			{
				num26 += 180.0;
			}
			double num27 = double_17 + num11 + (num13 - num11) * ((!bool_41) ? 0.28 : 0.68);
			double num28 = double_18 + num12 + (num14 - num12) * ((!bool_41) ? 0.28 : 0.68);
			double num29 = ((!bool_41) ? 12 : (-14));
			double x = num27 + UPY3Xs4ysQE * num29 - 25.0;
			double y = num28 + rZ93XH7Au0N * num29 - 8.0;
			ElevationTexts.Add(new PreviewTextItem
			{
				X = x,
				Y = y,
				Text = text4,
				Color = color,
				FontSize = 12.0,
				FontWeight = "SemiBold",
				Rotation = num26
			});
		}
	}

	private void joZsOQbgk2x()
	{
		SectionXShapes.Clear();
		SectionXLines.Clear();
		SectionXTexts.Clear();
		if (SelectedFoundation == null)
		{
			return;
		}
		double num = 620.0;
		double num2 = 460.0;
		double item = DJisObUBlmj().Item2;
		double val = 950.0 / Math.Max(1.0, item);
		double num3 = ((!SelectedFoundation.HasCoreUpstand) ? 0.0 : SelectedFoundation.CoreRiseHeightMm);
		double num4 = Math.Max(1.0, SelectedFoundation.Thickness + num3);
		double val2 = num2 / num4;
		double num5 = Math.Min(val, val2);
		double num6 = item * num5;
		double num7 = SelectedFoundation.Thickness * num5;
		double num8 = (1050.0 - num6) / 2.0;
		double num9 = (num - num4 * num5) / 2.0 + num3 * num5;
		double double_ = num9 - num3 * num5;
		SectionXShapes.Add(new PreviewShapeItem
		{
			Points = IJasOyQK3P9(bool_41: true, num8, num9, num6, num7, num5),
			Stroke = "#B0BEC5",
			Thickness = 2.0,
			Fill = "#37474F"
		});
		if (SelectedFoundation.HasSlopedChamferBottom)
		{
			SgYsOSyM3GV(bool_41: true, num8, num9, num6, num7, num5, SectionXShapes, SectionXLines, SectionXTexts);
			return;
		}
		fIFsOrFKAn3(bool_41: true, num8, double_, num9, num5, SectionXShapes, SectionXLines, SectionXTexts);
		double num10 = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop * num5;
		double num11 = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom * num5;
		double num12 = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide * num5;
		FoundationRebarSetting foundationRebarSetting2 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting foundationRebarSetting3 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		FoundationRebarSetting foundationRebarSetting4 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting foundationRebarSetting5 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		double val3 = YtUsO707DuQ(foundationRebarSetting2?.Diameter) * num5;
		double val4 = YtUsO707DuQ(foundationRebarSetting3?.Diameter) * num5;
		double val5 = YtUsO707DuQ(foundationRebarSetting4?.Diameter) * num5;
		double val6 = YtUsO707DuQ(foundationRebarSetting5?.Diameter) * num5;
		val3 = Math.Max(val3, 4.0);
		val4 = Math.Max(val4, 3.0);
		val5 = Math.Max(val5, 4.0);
		val6 = Math.Max(val6, 3.0);
		bool isTopSwap = SelectedFoundation.IsTopSwap;
		if (IsTopRebarTabSelected)
		{
			if (SelectedFoundation.HasCompositeCoreStep)
			{
				ql7sO019frn(bool_41: true, num8, num9, num6, num5, foundationRebarSetting3, foundationRebarSetting2, SectionXLines, SectionXShapes);
			}
			if (!SelectedFoundation.HasCompositeCoreStep && foundationRebarSetting2 != null && foundationRebarSetting2.Quantity > 0)
			{
				iDpsO1akNjW(double_17: isTopSwap ? (num9 + num10 + val4 + val3 / 2.0) : (num9 + num10 + val3 / 2.0), observableCollection_18: SectionXShapes, double_16: num8 + num12, double_18: num6 - 2.0 * num12, int_4: foundationRebarSetting2.Quantity, double_19: val3 / 2.0, string_20: "#FFCA28", bool_41: true);
			}
			if (!SelectedFoundation.HasCompositeCoreStep && foundationRebarSetting3 != null)
			{
				double num13 = (isTopSwap ? (num9 + num10 + val4 / 2.0) : (num9 + num10 + val3 + val4 / 2.0));
				SectionXLines.Add(new PreviewLineItem
				{
					X1 = num8 + num12,
					Y1 = num13,
					X2 = num8 + num6 - num12,
					Y2 = num13,
					Stroke = "#40C4FF",
					Thickness = val4
				});
			}
		}
		bool isBottomSwap = SelectedFoundation.IsBottomSwap;
		if (IsBottomRebarTabSelected)
		{
			if (foundationRebarSetting4 != null && foundationRebarSetting4.Quantity > 0)
			{
				iDpsO1akNjW(double_17: isBottomSwap ? (num9 + num7 - num11 - val6 - val5 / 2.0) : (num9 + num7 - num11 - val5 / 2.0), observableCollection_18: SectionXShapes, double_16: num8 + num12, double_18: num6 - 2.0 * num12, int_4: foundationRebarSetting4.Quantity, double_19: val5 / 2.0, string_20: "#FFCA28", bool_41: true);
			}
			if (foundationRebarSetting5 != null)
			{
				double num14 = ((!isBottomSwap) ? (num9 + num7 - num11 - val5 - val6 / 2.0) : (num9 + num7 - num11 - val6 / 2.0));
				SectionXLines.Add(new PreviewLineItem
				{
					X1 = num8 + num12,
					Y1 = num14,
					X2 = num8 + num6 - num12,
					Y2 = num14,
					Stroke = "#40C4FF",
					Thickness = val6
				});
			}
		}
		if (IsBottomReinforceTabSelected)
		{
			FoundationReinforceZone foundationReinforceZone2 = BottomReinforceList.FirstOrDefault((FoundationReinforceZone r) => r.IsEnabled);
			if (foundationReinforceZone2 != null)
			{
				double num15 = 16.0 * num5;
				double double_2 = num9 + num7 - num11 - val5 - val6 - num15 / 2.0;
				double double_3 = foundationReinforceZone2.Spacing * num5;
				zhZsOuFD83b(SectionXShapes, num8 + num12, double_2, num6 - 2.0 * num12, double_3, num15 / 2.0, "#00E676", bool_41: true);
			}
		}
		if (IsTopRebarTabSelected && !SelectedFoundation.HasCompositeCoreStep && foundationRebarSetting3 != null && foundationRebarSetting3.BendEnabled && foundationRebarSetting3.BendLength > 0.0)
		{
			double num16 = num9 + num10 + val3 + val4 / 2.0;
			double num17 = foundationRebarSetting3.BendLength * num5;
			double y = num16 + num17;
			SectionXLines.Add(new PreviewLineItem
			{
				X1 = num8 + num12,
				Y1 = num16,
				X2 = num8 + num12,
				Y2 = y,
				Stroke = "#40C4FF",
				Thickness = val4
			});
			SectionXLines.Add(new PreviewLineItem
			{
				X1 = num8 + num6 - num12,
				Y1 = num16,
				X2 = num8 + num6 - num12,
				Y2 = y,
				Stroke = "#40C4FF",
				Thickness = val4
			});
		}
		if (IsBottomRebarTabSelected && foundationRebarSetting5 != null && foundationRebarSetting5.BendEnabled && foundationRebarSetting5.BendLength > 0.0)
		{
			double num18 = num9 + num7 - num11 - val5 - val6 / 2.0;
			double num19 = foundationRebarSetting5.BendLength * num5;
			double y2 = num18 - num19;
			SectionXLines.Add(new PreviewLineItem
			{
				X1 = num8 + num12,
				Y1 = num18,
				X2 = num8 + num12,
				Y2 = y2,
				Stroke = "#40C4FF",
				Thickness = val6
			});
			SectionXLines.Add(new PreviewLineItem
			{
				X1 = num8 + num6 - num12,
				Y1 = num18,
				X2 = num8 + num6 - num12,
				Y2 = y2,
				Stroke = "#40C4FF",
				Thickness = val6
			});
		}
		FoundationRebarSetting foundationRebarSetting6 = SideVerticalRebarList.FirstOrDefault((FoundationRebarSetting r) => r.IsEnabled);
		if (IsSideVerticalTabSelected && foundationRebarSetting6 != null)
		{
			double thickness = YtUsO707DuQ(foundationRebarSetting6.Diameter) * num5;
			double num20 = foundationRebarSetting6.BendLength * num5;
			double num21 = ((!isTopSwap) ? val3 : val4);
			double num22 = (isTopSwap ? val3 : val4);
			double num23 = num9 + num10 + num21 + num22 / 2.0;
			double num24 = ((!isBottomSwap) ? val5 : val6);
			double num25 = (isBottomSwap ? val5 : val6);
			double num26 = num9 + num7 - num11 - num24 - num25 / 2.0;
			SectionXLines.Add(new PreviewLineItem
			{
				X1 = num8 + num12,
				Y1 = num23,
				X2 = num8 + num12,
				Y2 = num26,
				Stroke = "#00E676",
				Thickness = thickness
			});
			SectionXLines.Add(new PreviewLineItem
			{
				X1 = num8 + num12,
				Y1 = num23,
				X2 = num8 + num12 + num20,
				Y2 = num23,
				Stroke = "#00E676",
				Thickness = thickness
			});
			SectionXLines.Add(new PreviewLineItem
			{
				X1 = num8 + num12,
				Y1 = num26,
				X2 = num8 + num12 + num20,
				Y2 = num26,
				Stroke = "#00E676",
				Thickness = thickness
			});
			SectionXLines.Add(new PreviewLineItem
			{
				X1 = num8 + num6 - num12,
				Y1 = num23,
				X2 = num8 + num6 - num12,
				Y2 = num26,
				Stroke = "#00E676",
				Thickness = thickness
			});
			SectionXLines.Add(new PreviewLineItem
			{
				X1 = num8 + num6 - num12,
				Y1 = num23,
				X2 = num8 + num6 - num12 - num20,
				Y2 = num23,
				Stroke = "#00E676",
				Thickness = thickness
			});
			SectionXLines.Add(new PreviewLineItem
			{
				X1 = num8 + num6 - num12,
				Y1 = num26,
				X2 = num8 + num6 - num12 - num20,
				Y2 = num26,
				Stroke = "#00E676",
				Thickness = thickness
			});
		}
		FoundationRebarSetting foundationRebarSetting7 = SideHorizontalRebarList.FirstOrDefault((FoundationRebarSetting r) => r.IsEnabled);
		if (IsSideHorizontalTabSelected && foundationRebarSetting7 != null && (foundationRebarSetting7.Quantity > 0 || foundationRebarSetting7.WingQuantity > 0))
		{
			double num27 = YtUsO707DuQ(foundationRebarSetting7.Diameter) * num5;
			double num28 = Math.Max(2.5, num27 / 2.0);
			double num29 = (isTopSwap ? val4 : val3);
			double num30 = ((!isTopSwap) ? val4 : val3);
			double num31 = num9 + num10 + num29 + num30 / 2.0;
			double num32 = ((!isBottomSwap) ? val5 : val6);
			double num33 = ((!isBottomSwap) ? val6 : val5);
			double num34 = num9 + num7 - num11 - num32 - num33 / 2.0;
			double num35 = ((foundationRebarSetting6 == null || !foundationRebarSetting6.IsEnabled) ? 0.0 : (YtUsO707DuQ(foundationRebarSetting6.Diameter) * num5));
			double double_4 = num8 + num12 + num35 + num28;
			double double_5 = num8 + num6 - num12 - num35 - num28;
			double num36 = num34 - num31;
			if (!(num36 > 0.0))
			{
				return;
			}
			int num37 = ((foundationRebarSetting7.WingQuantity <= 0) ? Math.Max(1, foundationRebarSetting7.Quantity) : foundationRebarSetting7.WingQuantity);
			double num38 = num36 / (double)(num37 + 1);
			for (int num39 = 0; num39 < num37; num39++)
			{
				double num40 = num31 + (double)(num39 + 1) * num38;
				jHUsO5eI6rl(SectionXShapes, double_4, num40, num28, "#00E676");
				jHUsO5eI6rl(SectionXShapes, double_5, num40, num28, "#00E676");
				if (SelectedFoundation.HasCompositeCoreStep && xNRsOIajFR2(bool_41: true, num8, num5, out var double_6, out var double_7))
				{
					double num41 = (SelectedFoundation.CompositeInnerFoundation.TopPoint.Z - SelectedFoundation.BasePoint.Z).swCnd3aqcXu();
					double num42 = num9 + Math.Max(0.0, SelectedFoundation.Thickness - num41) * num5;
					if (num40 <= num42 - num12)
					{
						double double_8 = double_6 - num12 - num35 - num28;
						double double_9 = double_7 + num12 + num35 + num28;
						jHUsO5eI6rl(SectionXShapes, double_8, num40, num28, "#00E676");
						jHUsO5eI6rl(SectionXShapes, double_9, num40, num28, "#00E676");
					}
				}
			}
		}
		xvqsOXwvvu8(bool_41: true, num8, num9, num6, num7, num5, SectionXLines);
		double num43 = 15.0;
		double num44 = num8 + num6 + num43;
		SectionXLines.Add(new PreviewLineItem
		{
			X1 = num44,
			Y1 = num9,
			X2 = num44,
			Y2 = num9 + num7,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionXLines.Add(new PreviewLineItem
		{
			X1 = num44 - 3.0,
			Y1 = num9,
			X2 = num44 + 3.0,
			Y2 = num9,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionXLines.Add(new PreviewLineItem
		{
			X1 = num44 - 3.0,
			Y1 = num9 + num7,
			X2 = num44 + 3.0,
			Y2 = num9 + num7,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionXTexts.Add(new PreviewTextItem
		{
			X = num44 + 4.0,
			Y = num9 + num7 / 2.0,
			Text = $"{SelectedFoundation.Thickness:F0}",
			Color = "#B0BEC5",
			FontSize = 11.0,
			Rotation = -90.0
		});
		double num45 = num9 + num7 + num43;
		SectionXLines.Add(new PreviewLineItem
		{
			X1 = num8,
			Y1 = num45,
			X2 = num8 + num6,
			Y2 = num45,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionXLines.Add(new PreviewLineItem
		{
			X1 = num8,
			Y1 = num45 - 3.0,
			X2 = num8,
			Y2 = num45 + 3.0,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionXLines.Add(new PreviewLineItem
		{
			X1 = num8 + num6,
			Y1 = num45 - 3.0,
			X2 = num8 + num6,
			Y2 = num45 + 3.0,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionXTexts.Add(new PreviewTextItem
		{
			X = num8 + num6 / 2.0 - 15.0,
			Y = num45 + 3.0,
			Text = $"{item:F0}",
			Color = "#B0BEC5",
			FontSize = 11.0
		});
	}

	private void QmqsO67TjX9()
	{
		SectionYShapes.Clear();
		SectionYLines.Clear();
		SectionYTexts.Clear();
		if (SelectedFoundation == null)
		{
			return;
		}
		double num = 620.0;
		double num2 = 460.0;
		double item = DJisObUBlmj().Item1;
		double val = 950.0 / Math.Max(1.0, item);
		double num3 = ((!SelectedFoundation.HasCoreUpstand) ? 0.0 : SelectedFoundation.CoreRiseHeightMm);
		double num4 = Math.Max(1.0, SelectedFoundation.Thickness + num3);
		double val2 = num2 / num4;
		double num5 = Math.Min(val, val2);
		double num6 = item * num5;
		double num7 = SelectedFoundation.Thickness * num5;
		double num8 = (1050.0 - num6) / 2.0;
		double num9 = (num - num4 * num5) / 2.0 + num3 * num5;
		double double_ = num9 - num3 * num5;
		SectionYShapes.Add(new PreviewShapeItem
		{
			Points = IJasOyQK3P9(bool_41: false, num8, num9, num6, num7, num5),
			Stroke = "#B0BEC5",
			Thickness = 2.0,
			Fill = "#37474F"
		});
		if (SelectedFoundation.HasSlopedChamferBottom)
		{
			SgYsOSyM3GV(bool_41: false, num8, num9, num6, num7, num5, SectionYShapes, SectionYLines, SectionYTexts);
			return;
		}
		fIFsOrFKAn3(bool_41: false, num8, double_, num9, num5, SectionYShapes, SectionYLines, SectionYTexts);
		double num10 = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop * num5;
		double num11 = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom * num5;
		double num12 = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide * num5;
		FoundationRebarSetting foundationRebarSetting2 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting foundationRebarSetting3 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		FoundationRebarSetting foundationRebarSetting4 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting foundationRebarSetting5 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		double val3 = YtUsO707DuQ(foundationRebarSetting2?.Diameter) * num5;
		double val4 = YtUsO707DuQ(foundationRebarSetting3?.Diameter) * num5;
		double val5 = YtUsO707DuQ(foundationRebarSetting4?.Diameter) * num5;
		double val6 = YtUsO707DuQ(foundationRebarSetting5?.Diameter) * num5;
		val3 = Math.Max(val3, 3.0);
		val4 = Math.Max(val4, 4.0);
		val5 = Math.Max(val5, 3.0);
		val6 = Math.Max(val6, 4.0);
		bool isTopSwap = SelectedFoundation.IsTopSwap;
		if (IsTopRebarTabSelected)
		{
			if (SelectedFoundation.HasCompositeCoreStep)
			{
				ql7sO019frn(bool_41: false, num8, num9, num6, num5, foundationRebarSetting2, foundationRebarSetting3, SectionYLines, SectionYShapes);
			}
			if (!SelectedFoundation.HasCompositeCoreStep && foundationRebarSetting2 != null)
			{
				double num13 = (isTopSwap ? (num9 + num10 + val4 + val3 / 2.0) : (num9 + num10 + val3 / 2.0));
				SectionYLines.Add(new PreviewLineItem
				{
					X1 = num8 + num12,
					Y1 = num13,
					X2 = num8 + num6 - num12,
					Y2 = num13,
					Stroke = "#FFCA28",
					Thickness = val3
				});
			}
			if (!SelectedFoundation.HasCompositeCoreStep && foundationRebarSetting3 != null && foundationRebarSetting3.Quantity > 0)
			{
				iDpsO1akNjW(double_17: (!isTopSwap) ? (num9 + num10 + val3 + val4 / 2.0) : (num9 + num10 + val4 / 2.0), observableCollection_18: SectionYShapes, double_16: num8 + num12, double_18: num6 - 2.0 * num12, int_4: foundationRebarSetting3.Quantity, double_19: val4 / 2.0, string_20: "#40C4FF", bool_41: true);
			}
		}
		bool isBottomSwap = SelectedFoundation.IsBottomSwap;
		if (IsBottomRebarTabSelected)
		{
			if (foundationRebarSetting4 != null)
			{
				double num14 = ((!isBottomSwap) ? (num9 + num7 - num11 - val5 / 2.0) : (num9 + num7 - num11 - val6 - val5 / 2.0));
				SectionYLines.Add(new PreviewLineItem
				{
					X1 = num8 + num12,
					Y1 = num14,
					X2 = num8 + num6 - num12,
					Y2 = num14,
					Stroke = "#FFCA28",
					Thickness = val5
				});
			}
			if (foundationRebarSetting5 != null && foundationRebarSetting5.Quantity > 0)
			{
				iDpsO1akNjW(double_17: (!isBottomSwap) ? (num9 + num7 - num11 - val5 - val6 / 2.0) : (num9 + num7 - num11 - val6 / 2.0), observableCollection_18: SectionYShapes, double_16: num8 + num12, double_18: num6 - 2.0 * num12, int_4: foundationRebarSetting5.Quantity, double_19: val6 / 2.0, string_20: "#40C4FF", bool_41: true);
			}
		}
		if (IsBottomReinforceTabSelected)
		{
			FoundationReinforceZone foundationReinforceZone2 = BottomReinforceList.FirstOrDefault((FoundationReinforceZone r) => r.IsEnabled);
			if (foundationReinforceZone2 != null)
			{
				double num15 = 16.0 * num5;
				double num16 = num9 + num7 - num11 - val5 - val6 - num15 / 2.0;
				_ = foundationReinforceZone2.Spacing;
				SectionYLines.Add(new PreviewLineItem
				{
					X1 = num8 + num12,
					Y1 = num16,
					X2 = num8 + num6 - num12,
					Y2 = num16,
					Stroke = "#00E676",
					Thickness = num15
				});
			}
		}
		if (IsTopRebarTabSelected && !SelectedFoundation.HasCompositeCoreStep && foundationRebarSetting2 != null && foundationRebarSetting2.BendEnabled && foundationRebarSetting2.BendLength > 0.0)
		{
			double num17 = num9 + num10 + val3 / 2.0;
			double num18 = foundationRebarSetting2.BendLength * num5;
			double y = num17 + num18;
			SectionYLines.Add(new PreviewLineItem
			{
				X1 = num8 + num12,
				Y1 = num17,
				X2 = num8 + num12,
				Y2 = y,
				Stroke = "#FFCA28",
				Thickness = val3
			});
			SectionYLines.Add(new PreviewLineItem
			{
				X1 = num8 + num6 - num12,
				Y1 = num17,
				X2 = num8 + num6 - num12,
				Y2 = y,
				Stroke = "#FFCA28",
				Thickness = val3
			});
		}
		if (IsBottomRebarTabSelected && foundationRebarSetting4 != null && foundationRebarSetting4.BendEnabled && !(foundationRebarSetting4.BendLength <= 0.0))
		{
			double num19 = num9 + num7 - num11 - val5 / 2.0;
			double num20 = foundationRebarSetting4.BendLength * num5;
			double y2 = num19 - num20;
			SectionYLines.Add(new PreviewLineItem
			{
				X1 = num8 + num12,
				Y1 = num19,
				X2 = num8 + num12,
				Y2 = y2,
				Stroke = "#FFCA28",
				Thickness = val5
			});
			SectionYLines.Add(new PreviewLineItem
			{
				X1 = num8 + num6 - num12,
				Y1 = num19,
				X2 = num8 + num6 - num12,
				Y2 = y2,
				Stroke = "#FFCA28",
				Thickness = val5
			});
		}
		FoundationRebarSetting foundationRebarSetting6 = SideVerticalRebarList.FirstOrDefault((FoundationRebarSetting r) => r.IsEnabled);
		if (IsSideVerticalTabSelected && foundationRebarSetting6 != null)
		{
			double thickness = YtUsO707DuQ(foundationRebarSetting6.Diameter) * num5;
			double num21 = foundationRebarSetting6.BendLength * num5;
			double num22 = ((!isTopSwap) ? val3 : val4);
			double num23 = ((!isTopSwap) ? val4 : val3);
			double num24 = num9 + num10 + num22 + num23 / 2.0;
			double num25 = (isBottomSwap ? val6 : val5);
			double num26 = (isBottomSwap ? val5 : val6);
			double num27 = num9 + num7 - num11 - num25 - num26 / 2.0;
			SectionYLines.Add(new PreviewLineItem
			{
				X1 = num8 + num12,
				Y1 = num24,
				X2 = num8 + num12,
				Y2 = num27,
				Stroke = "#00E676",
				Thickness = thickness
			});
			SectionYLines.Add(new PreviewLineItem
			{
				X1 = num8 + num12,
				Y1 = num24,
				X2 = num8 + num12 + num21,
				Y2 = num24,
				Stroke = "#00E676",
				Thickness = thickness
			});
			SectionYLines.Add(new PreviewLineItem
			{
				X1 = num8 + num12,
				Y1 = num27,
				X2 = num8 + num12 + num21,
				Y2 = num27,
				Stroke = "#00E676",
				Thickness = thickness
			});
			SectionYLines.Add(new PreviewLineItem
			{
				X1 = num8 + num6 - num12,
				Y1 = num24,
				X2 = num8 + num6 - num12,
				Y2 = num27,
				Stroke = "#00E676",
				Thickness = thickness
			});
			SectionYLines.Add(new PreviewLineItem
			{
				X1 = num8 + num6 - num12,
				Y1 = num24,
				X2 = num8 + num6 - num12 - num21,
				Y2 = num24,
				Stroke = "#00E676",
				Thickness = thickness
			});
			SectionYLines.Add(new PreviewLineItem
			{
				X1 = num8 + num6 - num12,
				Y1 = num27,
				X2 = num8 + num6 - num12 - num21,
				Y2 = num27,
				Stroke = "#00E676",
				Thickness = thickness
			});
		}
		FoundationRebarSetting foundationRebarSetting7 = SideHorizontalRebarList.FirstOrDefault((FoundationRebarSetting r) => r.IsEnabled);
		if (IsSideHorizontalTabSelected && foundationRebarSetting7 != null && (foundationRebarSetting7.Quantity > 0 || foundationRebarSetting7.WingQuantity > 0))
		{
			double num28 = YtUsO707DuQ(foundationRebarSetting7.Diameter) * num5 / 2.0;
			double num29 = ((!isTopSwap) ? val3 : val4);
			double num30 = ((!isTopSwap) ? val4 : val3);
			double num31 = num9 + num10 + num29 + num30 / 2.0;
			double num32 = ((!isBottomSwap) ? val5 : val6);
			double num33 = (isBottomSwap ? val5 : val6);
			double num34 = num9 + num7 - num11 - num32 - num33 / 2.0;
			double num35 = ((foundationRebarSetting6 != null && foundationRebarSetting6.IsEnabled) ? (YtUsO707DuQ(foundationRebarSetting6.Diameter) * num5) : 0.0);
			double double_2 = num8 + num12 + num35 + num28;
			double double_3 = num8 + num6 - num12 - num35 - num28;
			double num36 = num34 - num31;
			if (!(num36 > 0.0))
			{
				return;
			}
			int num37 = ((foundationRebarSetting7.WingQuantity <= 0) ? Math.Max(1, foundationRebarSetting7.Quantity) : foundationRebarSetting7.WingQuantity);
			double num38 = num36 / (double)(num37 + 1);
			for (int num39 = 0; num39 < num37; num39++)
			{
				double num40 = num31 + (double)(num39 + 1) * num38;
				jHUsO5eI6rl(SectionYShapes, double_2, num40, num28, "#00E676");
				jHUsO5eI6rl(SectionYShapes, double_3, num40, num28, "#00E676");
				if (SelectedFoundation.HasCompositeCoreStep && xNRsOIajFR2(bool_41: false, num8, num5, out var double_4, out var double_5))
				{
					double num41 = (SelectedFoundation.CompositeInnerFoundation.TopPoint.Z - SelectedFoundation.BasePoint.Z).swCnd3aqcXu();
					double num42 = num9 + Math.Max(0.0, SelectedFoundation.Thickness - num41) * num5;
					if (num40 <= num42 - num12)
					{
						double double_6 = double_4 - num12 - num35 - num28;
						double double_7 = double_5 + num12 + num35 + num28;
						jHUsO5eI6rl(SectionYShapes, double_6, num40, num28, "#00E676");
						jHUsO5eI6rl(SectionYShapes, double_7, num40, num28, "#00E676");
					}
				}
			}
		}
		xvqsOXwvvu8(bool_41: false, num8, num9, num6, num7, num5, SectionYLines);
		double num43 = 15.0;
		double num44 = num8 + num6 + num43;
		SectionYLines.Add(new PreviewLineItem
		{
			X1 = num44,
			Y1 = num9,
			X2 = num44,
			Y2 = num9 + num7,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionYLines.Add(new PreviewLineItem
		{
			X1 = num44 - 3.0,
			Y1 = num9,
			X2 = num44 + 3.0,
			Y2 = num9,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionYLines.Add(new PreviewLineItem
		{
			X1 = num44 - 3.0,
			Y1 = num9 + num7,
			X2 = num44 + 3.0,
			Y2 = num9 + num7,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionYTexts.Add(new PreviewTextItem
		{
			X = num44 + 4.0,
			Y = num9 + num7 / 2.0,
			Text = $"{SelectedFoundation.Thickness:F0}",
			Color = "#B0BEC5",
			FontSize = 11.0,
			Rotation = -90.0
		});
		double num45 = num9 + num7 + num43;
		SectionYLines.Add(new PreviewLineItem
		{
			X1 = num8,
			Y1 = num45,
			X2 = num8 + num6,
			Y2 = num45,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionYLines.Add(new PreviewLineItem
		{
			X1 = num8,
			Y1 = num45 - 3.0,
			X2 = num8,
			Y2 = num45 + 3.0,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionYLines.Add(new PreviewLineItem
		{
			X1 = num8 + num6,
			Y1 = num45 - 3.0,
			X2 = num8 + num6,
			Y2 = num45 + 3.0,
			Stroke = "#78909C",
			Thickness = 1.0
		});
		SectionYTexts.Add(new PreviewTextItem
		{
			X = num8 + num6 / 2.0 - 15.0,
			Y = num45 + 3.0,
			Text = $"{item:F0}",
			Color = "#B0BEC5",
			FontSize = 11.0
		});
	}

	private void fIFsOrFKAn3(bool bool_41, double double_16, double double_17, double double_18, double double_19, ObservableCollection<PreviewShapeItem> observableCollection_18, ObservableCollection<PreviewLineItem> observableCollection_19, ObservableCollection<PreviewTextItem> observableCollection_20)
	{
		if (!IsCoreToolMode)
		{
			return;
		}
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation == null || !selectedFoundation.HasCoreUpstand || selectedFoundation.CoreBoundaryVertices == null)
		{
			return;
		}
		XYZ vFS3XCR4FcG = selectedFoundation.DirectionX ?? XYZ.BasisX;
		XYZ BOf3XilPilY = selectedFoundation.DirectionY ?? XYZ.BasisY;
		List<(double, double)> list = selectedFoundation.BoundaryVertices.Select(((double X, double Y) p) => (p.X * vFS3XCR4FcG.X + p.Y * vFS3XCR4FcG.Y, p.X * BOf3XilPilY.X + p.Y * BOf3XilPilY.Y)).ToList();
		List<(double, double)> list2 = selectedFoundation.CoreBoundaryVertices.Select(((double X, double Y) p) => (p.X * vFS3XCR4FcG.X + p.Y * vFS3XCR4FcG.Y, p.X * BOf3XilPilY.X + p.Y * BOf3XilPilY.Y)).ToList();
		if (list.Count < 3 || list2.Count < 3)
		{
			return;
		}
		double num;
		List<double> list3;
		if (!bool_41)
		{
			num = list.Min(((double X, double Y) p) => p.X);
			list3 = LLHsOawAwF6(list2, selectedFoundation.SectionCutV, 0.0);
		}
		else
		{
			num = list.Min(((double X, double Y) p) => p.Y);
			list3 = zQWsOKBgLR5(list2, selectedFoundation.SectionCutU, 0.0);
		}
		FoundationStepAnchorSettings coreRebarSettings = CoreRebarSettings;
		double num2 = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide * double_19;
		double num3 = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop * double_19;
		double val = Math.Min(selectedFoundation.Thickness - ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom, Math.Max(0.0, coreRebarSettings?.VerticalAnchorLength ?? 0.0)) * double_19;
		for (int num4 = 0; num4 + 1 < list3.Count; num4 += 2)
		{
			double num5 = double_16 + (list3[num4] - num) * double_19;
			double num6 = double_16 + (list3[num4 + 1] - num) * double_19;
			if (!(num6 > num5))
			{
				continue;
			}
			observableCollection_18.Add(new PreviewShapeItem
			{
				Points = FormattableString.Invariant($"{num5},{double_17} {num6},{double_17} {num6},{double_18} {num5},{double_18}"),
				Stroke = "#AB47BC",
				Thickness = 2.0,
				Fill = "#4A37474F"
			});
			if (coreRebarSettings != null && coreRebarSettings.IsEnabled)
			{
				double num7 = num5 + num2;
				double num8 = num6 - num2;
				double num9 = double_17 + num3;
				double y = double_18 + Math.Max(0.0, val);
				if (!(num8 <= num7))
				{
					observableCollection_19.Add(new PreviewLineItem
					{
						X1 = num7,
						Y1 = num9,
						X2 = num7,
						Y2 = y,
						Stroke = "#66BB6A",
						Thickness = 2.2
					});
					observableCollection_19.Add(new PreviewLineItem
					{
						X1 = num8,
						Y1 = num9,
						X2 = num8,
						Y2 = y,
						Stroke = "#66BB6A",
						Thickness = 2.2
					});
				}
				double num10 = Math.Max(8.0, coreRebarSettings.HorizontalSpacing * double_19);
				for (double num11 = num9; num11 <= double_18 - num3 + 0.1; num11 += num10)
				{
					observableCollection_19.Add(new PreviewLineItem
					{
						X1 = num7,
						Y1 = num11,
						X2 = num8,
						Y2 = num11,
						Stroke = "#FFEE58",
						Thickness = 1.8
					});
				}
			}
		}
		observableCollection_20.Add(new PreviewTextItem
		{
			X = double_16 + 4.0,
			Y = double_17 - 2.0,
			Text = ((!bool_41) ? "PY qua lõi" : "PX qua lõi"),
			Color = ((!bool_41) ? "#7C4DFF" : "#FF4081"),
			FontSize = 10.0,
			FontWeight = "Bold"
		});
	}

	private void xvqsOXwvvu8(bool bool_41, double double_16, double double_17, double double_18, double double_19, double double_20, ObservableCollection<PreviewLineItem> observableCollection_18)
	{
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation == null || !selectedFoundation.HasCompositeCoreStep || !xNRsOIajFR2(bool_41, double_16, double_20, out var double_21, out var double_22))
		{
			return;
		}
		double num = (selectedFoundation.CompositeInnerFoundation.TopPoint.Z - selectedFoundation.BasePoint.Z).swCnd3aqcXu();
		double num2 = double_17 + Math.Max(0.0, selectedFoundation.Thickness - num) * double_20;
		double num3 = double_17 + double_19 - (((FoundationSlabModel)J7ysEe0VCUH).CoverBottom + 30.0) * double_20;
		double num4 = double_17 + (((FoundationSlabModel)J7ysEe0VCUH).CoverTop + 30.0) * double_20;
		double num5 = num2 + (((FoundationSlabModel)J7ysEe0VCUH).CoverTop + 30.0) * double_20;
		double num6 = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide * double_20;
		_ = new (double, double, double)[3]
		{
			(double_16 + num6, double_21 - num6, num4),
			(double_21 + num6, double_22 - num6, num5),
			(double_22 + num6, double_16 + double_18 - num6, num4)
		};
		if (!IsGeneralTabSelected && (IsConstructionTabSelected || IsChairAndMiddleSubTabSelected || ConstructionSubTab == "ChairAndMiddle"))
		{
			FoundationChairSetting foundationChairSetting2 = ConstructionRebarList?.FirstOrDefault((FoundationChairSetting x) => x.IsEnabled);
			if (foundationChairSetting2 != null)
			{
				double num7 = ((foundationChairSetting2.Width <= 50.0) ? 400.0 : foundationChairSetting2.Width) * double_20 / 2.0;
				double num8 = ((foundationChairSetting2.BendLength <= 0.0) ? 0.0 : foundationChairSetting2.BendLength) * double_20;
				string text = (foundationChairSetting2.Shape ?? "U").ToUpperInvariant();
				double num9 = ((!bool_41) ? foundationChairSetting2.SpacingY : foundationChairSetting2.SpacingX);
				if (!(num9 > 50.0))
				{
					num9 = 500.0;
				}
				double num10 = double_18 / double_20;
				double coverSide = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide;
				for (double num11 = coverSide + num9 / 2.0; !(num11 > num10 - coverSide + 10.0); num11 += num9)
				{
					double num12 = double_16 + num11 * double_20;
					double num13 = ((!(num12 < double_21) && !(num12 > double_22)) ? num5 : num4);
					double num14 = num3;
					double num15 = num14 - num13;
					if (num15 >= 12.0)
					{
						double val = ((foundationChairSetting2.Height <= 0.0) ? num15 : (foundationChairSetting2.Height * double_20));
						double num16 = num14 - Math.Min(num15, val);
						double num17 = num14;
						switch (text)
						{
						case "U":
						case "C":
						{
							double num20 = ((!(foundationChairSetting2.BendLength <= 0.0)) ? foundationChairSetting2.BendLength : ((foundationChairSetting2.Width <= 50.0) ? 100.0 : foundationChairSetting2.Width)) * double_20;
							observableCollection_18.Add(new PreviewLineItem
							{
								X1 = num12,
								Y1 = num16,
								X2 = num12,
								Y2 = num17,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_18.Add(new PreviewLineItem
							{
								X1 = num12 - num20,
								Y1 = num16,
								X2 = num12,
								Y2 = num16,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_18.Add(new PreviewLineItem
							{
								X1 = num12 - num20,
								Y1 = num17,
								X2 = num12,
								Y2 = num17,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							break;
						}
						case "CHAIR":
						case "GHE":
						{
							double num19 = ((num8 <= 0.0) ? Math.Max(6.0, 100.0 * double_20) : num8);
							observableCollection_18.Add(new PreviewLineItem
							{
								X1 = num12 - num7,
								Y1 = num16,
								X2 = num12 + num7,
								Y2 = num16,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_18.Add(new PreviewLineItem
							{
								X1 = num12 - num7,
								Y1 = num16,
								X2 = num12 - num7,
								Y2 = num17,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_18.Add(new PreviewLineItem
							{
								X1 = num12 - num7,
								Y1 = num17,
								X2 = num12 - num7 - num19,
								Y2 = num17,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_18.Add(new PreviewLineItem
							{
								X1 = num12 + num7,
								Y1 = num16,
								X2 = num12 + num7,
								Y2 = num17,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_18.Add(new PreviewLineItem
							{
								X1 = num12 + num7,
								Y1 = num17,
								X2 = num12 + num7 + num19,
								Y2 = num17,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							break;
						}
						default:
						{
							double num18 = ((num8 <= 0.0) ? Math.Max(6.0, 100.0 * double_20) : num8);
							observableCollection_18.Add(new PreviewLineItem
							{
								X1 = num12,
								Y1 = num16,
								X2 = num12 + num7 * 2.0,
								Y2 = num16,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_18.Add(new PreviewLineItem
							{
								X1 = num12,
								Y1 = num16,
								X2 = num12,
								Y2 = num17,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_18.Add(new PreviewLineItem
							{
								X1 = num12,
								Y1 = num17,
								X2 = num12 - num18,
								Y2 = num17,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							break;
						}
						}
					}
				}
			}
		}
		if (IsGeneralTabSelected || (!IsOtherConstructionTabSelected && !IsConstructionTabSelected))
		{
			return;
		}
		foreach (FoundationMeshLayerSetting item in OtherConstructionRebarList.Where((FoundationMeshLayerSetting x) => x.IsEnabled))
		{
			double num21 = num4;
			double num22 = num3;
			double double_23 = selectedFoundation.Thickness - ((FoundationSlabModel)J7ysEe0VCUH).CoverTop - ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom;
			List<double> list = new List<double>();
			if (string.IsNullOrWhiteSpace(item.SpacingZ))
			{
				int wingLayerQuantity = item.WingLayerQuantity;
				int deepLayerQuantity = item.DeepLayerQuantity;
				double num23 = num2 - num21;
				if (wingLayerQuantity > 0 && num23 > 10.0)
				{
					double num24 = num23 / (double)(wingLayerQuantity + 1);
					for (int num25 = 1; num25 <= wingLayerQuantity; num25++)
					{
						list.Add(num21 + (double)num25 * num24);
					}
				}
				double num26 = num22 - num2;
				if (deepLayerQuantity > 0 && num26 > 10.0)
				{
					double num27 = num26 / (double)(deepLayerQuantity + 1);
					for (int num28 = 1; num28 <= deepLayerQuantity; num28++)
					{
						list.Add(num2 + (double)num28 * num27);
					}
				}
				if (list.Count == 0)
				{
					int layerQuantity = item.LayerQuantity;
					double num29 = num22 - num21;
					if (layerQuantity > 0 && num29 > 10.0)
					{
						double num30 = num29 / ((double)layerQuantity + 1.0);
						for (int num31 = 1; num31 <= layerQuantity; num31++)
						{
							list.Add(num21 + (double)num31 * num30);
						}
					}
				}
			}
			else
			{
				foreach (double item2 in item.Gs8nyZy5NwE(double_23))
				{
					list.Add(num21 + item2 * double_20);
				}
			}
			bool flag = ((selectedFoundation.CompositeInnerFoundation == null) ? (selectedFoundation.Thickness - num) : (selectedFoundation.CompositeInnerFoundation.TopPoint.Z - selectedFoundation.BasePoint.Z).swCnd3aqcXu()) > 900.0;
			foreach (double item3 in list)
			{
				double num32 = double_16 + num6;
				double num33 = double_16 + double_18 - num6;
				if (!(item3 >= num2 - 2.0) || !flag)
				{
					double num34 = double_21 - num6;
					if (!(num34 <= num32 + 10.0))
					{
						VibsO2km1kD(observableCollection_18, num32, item3, num34, item3, "#AB47BC", 1.6);
					}
					double num35 = double_22 + num6;
					if (num33 > num35 + 10.0)
					{
						VibsO2km1kD(observableCollection_18, num35, item3, num33, item3, "#AB47BC", 1.6);
					}
				}
				else
				{
					VibsO2km1kD(observableCollection_18, num32, item3, num33, item3, "#AB47BC", 1.6);
				}
			}
		}
	}

	private void ql7sO019frn(bool bool_41, double double_16, double double_17, double double_18, double double_19, FoundationRebarSetting foundationRebarSetting_0, FoundationRebarSetting foundationRebarSetting_1, ObservableCollection<PreviewLineItem> observableCollection_18, ObservableCollection<PreviewShapeItem> observableCollection_19)
	{
		FoundationItemModel w6d3XlDv7ZJ = SelectedFoundation;
		FoundationItemModel foundationItemModel = w6d3XlDv7ZJ;
		if (foundationItemModel == null || !foundationItemModel.HasCompositeCoreStep || !xNRsOIajFR2(bool_41, double_16, double_19, out var double_20, out var double_21))
		{
			return;
		}
		double num = (w6d3XlDv7ZJ.CompositeInnerFoundation.TopPoint.Z - w6d3XlDv7ZJ.BasePoint.Z).swCnd3aqcXu();
		double arg = double_17 + Math.Max(0.0, w6d3XlDv7ZJ.Thickness - num) * double_19;
		double num2 = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide * double_19;
		double num3 = double_16 + num2;
		double num4 = double_20 - num2;
		double num5 = double_21 + num2;
		double num6 = double_16 + double_18 - num2;
		double tqh3X9AcBKl = YtUsO707DuQ(TopRebarList.FirstOrDefault((FoundationRebarSetting x) => x.Direction == "X")?.Diameter);
		double Q0G3XMtRGE7 = YtUsO707DuQ(TopRebarList.FirstOrDefault((FoundationRebarSetting x) => x.Direction == "Y")?.Diameter);
		Func<FoundationRebarSetting, double, double> func = (FoundationRebarSetting set, double surfaceY) =>
		{
			if (set == null)
			{
				return surfaceY;
			}
			bool flag = string.Equals(set.Direction, "X", StringComparison.OrdinalIgnoreCase);
			bool flag2 = (!w6d3XlDv7ZJ.IsTopSwap & flag) || (w6d3XlDv7ZJ.IsTopSwap && !flag);
			double num12 = ((!w6d3XlDv7ZJ.IsTopSwap) ? tqh3X9AcBKl : Q0G3XMtRGE7);
			double num13 = YtUsO707DuQ(set.Diameter);
			double num14 = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop + (flag2 ? (num13 / 2.0) : (num12 + num13 / 2.0));
			return surfaceY + num14 * double_19;
		};
		if (foundationRebarSetting_0 != null && foundationRebarSetting_0.IsEnabled)
		{
			double num7 = YtUsO707DuQ(foundationRebarSetting_0.Diameter);
			double double_22 = Math.Max(2.0, num7 * double_19);
			string string_ = ((!string.Equals(foundationRebarSetting_0.Direction, "X", StringComparison.OrdinalIgnoreCase)) ? "#40C4FF" : "#FFCA28");
			double num8 = func(foundationRebarSetting_0, double_17);
			double num9 = func(foundationRebarSetting_0, arg);
			VibsO2km1kD(observableCollection_18, num3, num8, num4, num8, string_, double_22);
			VibsO2km1kD(observableCollection_18, num5, num8, num6, num8, string_, double_22);
			double num10 = Math.Max(0.0, CoreRebarSettings?.StepTopDevelopmentMultiplier ?? 40.0) * num7 * double_19;
			double double_23 = Math.Max(num3, double_20 - num10);
			double double_24 = Math.Min(num6, double_21 + num10);
			VibsO2km1kD(observableCollection_18, double_23, num9, double_24, num9, string_, double_22);
			if (foundationRebarSetting_0.BendEnabled && foundationRebarSetting_0.BendLength > 0.0)
			{
				double double_25 = num8 + foundationRebarSetting_0.BendLength * double_19;
				VibsO2km1kD(observableCollection_18, num3, num8, num3, double_25, string_, double_22);
				VibsO2km1kD(observableCollection_18, num4, num8, num4, double_25, string_, double_22);
				VibsO2km1kD(observableCollection_18, num5, num8, num5, double_25, string_, double_22);
				VibsO2km1kD(observableCollection_18, num6, num8, num6, double_25, string_, double_22);
			}
		}
		if (foundationRebarSetting_1 != null && foundationRebarSetting_1.IsEnabled)
		{
			double num11 = YtUsO707DuQ(foundationRebarSetting_1.Diameter);
			double double_26 = Math.Max(1.5, num11 * double_19 / 2.0);
			double double_27 = Math.Max(1.0, foundationRebarSetting_1.Spacing * double_19);
			string string_2 = ((!string.Equals(foundationRebarSetting_1.Direction, "X", StringComparison.OrdinalIgnoreCase)) ? "#40C4FF" : "#FFCA28");
			double double_28 = func(foundationRebarSetting_1, double_17);
			double double_29 = func(foundationRebarSetting_1, arg);
			om1sOfKW0Nx(observableCollection_19, num3, num4, double_28, double_27, double_26, string_2);
			om1sOfKW0Nx(observableCollection_19, num5, num6, double_28, double_27, double_26, string_2);
			om1sOfKW0Nx(observableCollection_19, double_20 + num2, double_21 - num2, double_29, double_27, double_26, string_2);
		}
	}

	private static void VibsO2km1kD(ObservableCollection<PreviewLineItem> observableCollection_18, double double_16, double double_17, double double_18, double double_19, string string_20, double double_20)
	{
		if (Math.Abs(double_18 - double_16) + Math.Abs(double_19 - double_17) >= 0.5)
		{
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_16,
				Y1 = double_17,
				X2 = double_18,
				Y2 = double_19,
				Stroke = string_20,
				Thickness = double_20
			});
		}
	}

	private void om1sOfKW0Nx(ObservableCollection<PreviewShapeItem> observableCollection_18, double double_16, double double_17, double double_18, double double_19, double double_20, string string_20)
	{
		double num = double_17 - double_16;
		if (num >= 1.0)
		{
			int int_ = Math.Max(1, (int)Math.Floor(num / Math.Max(1.0, double_19)) + 1);
			iDpsO1akNjW(observableCollection_18, double_16, double_18, num, int_, double_20, string_20, bool_41: true);
		}
	}

	private bool xNRsOIajFR2(bool bool_41, double double_16, double double_17, out double double_18, out double double_19)
	{
		double num = 0.0;
		double_19 = 0.0;
		double_18 = num;
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation != null && selectedFoundation.HasCompositeCoreStep)
		{
			XYZ Atm3XcyqfHG = selectedFoundation.DirectionX ?? XYZ.BasisX;
			XYZ GT03XTSlMI2 = selectedFoundation.DirectionY ?? XYZ.BasisY;
			List<(double, double)> list = selectedFoundation.BoundaryVertices.Select(((double X, double Y) p) => (p.X * Atm3XcyqfHG.X + p.Y * Atm3XcyqfHG.Y, p.X * GT03XTSlMI2.X + p.Y * GT03XTSlMI2.Y)).ToList();
			List<(double, double)> list2 = selectedFoundation.CompositeInnerBoundaryVertices.Select(((double X, double Y) p) => (p.X * Atm3XcyqfHG.X + p.Y * Atm3XcyqfHG.Y, p.X * GT03XTSlMI2.X + p.Y * GT03XTSlMI2.Y)).ToList();
			if (list.Count < 3 || list2.Count < 3)
			{
				return false;
			}
			double num2;
			List<double> list3;
			if (!bool_41)
			{
				num2 = list.Min(((double X, double Y) p) => p.X);
				list3 = LLHsOawAwF6(list2, selectedFoundation.SectionCutV, 0.0);
			}
			else
			{
				num2 = list.Min(((double X, double Y) p) => p.Y);
				list3 = zQWsOKBgLR5(list2, selectedFoundation.SectionCutU, 0.0);
			}
			if (list3.Count >= 2)
			{
				double_18 = double_16 + (list3[0] - num2) * double_17;
				double_19 = double_16 + (list3[1] - num2) * double_17;
				return double_19 > double_18;
			}
			return false;
		}
		return false;
	}

	private string IJasOyQK3P9(bool bool_41, double double_16, double double_17, double double_18, double double_19, double double_20)
	{
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation != null)
		{
			if (!selectedFoundation.HasSlopedChamferBottom)
			{
				if (selectedFoundation.HasCompositeCoreStep && selectedFoundation.CompositeInnerBoundaryVertices != null)
				{
					XYZ T773XP8x8Li = selectedFoundation.DirectionX ?? XYZ.BasisX;
					XYZ DKg3XRZ8eZM = selectedFoundation.DirectionY ?? XYZ.BasisY;
					List<(double, double)> list = selectedFoundation.BoundaryVertices.Select(((double X, double Y) p) => (p.X * T773XP8x8Li.X + p.Y * T773XP8x8Li.Y, p.X * DKg3XRZ8eZM.X + p.Y * DKg3XRZ8eZM.Y)).ToList();
					List<(double, double)> list2 = selectedFoundation.CompositeInnerBoundaryVertices.Select(((double X, double Y) p) => (p.X * T773XP8x8Li.X + p.Y * T773XP8x8Li.Y, p.X * DKg3XRZ8eZM.X + p.Y * DKg3XRZ8eZM.Y)).ToList();
					if (list.Count >= 3 && list2.Count >= 3)
					{
						double num;
						List<double> list3;
						if (!bool_41)
						{
							num = list.Min(((double X, double Y) p) => p.X);
							list3 = LLHsOawAwF6(list2, selectedFoundation.SectionCutV, 0.0);
						}
						else
						{
							num = list.Min(((double X, double Y) p) => p.Y);
							list3 = zQWsOKBgLR5(list2, selectedFoundation.SectionCutU, 0.0);
						}
						if (list3.Count >= 2)
						{
							double val = double_16 + (list3[0] - num) * double_20;
							double val2 = double_16 + (list3[1] - num) * double_20;
							double num2 = (selectedFoundation.CompositeInnerFoundation.TopPoint.Z - selectedFoundation.BasePoint.Z).swCnd3aqcXu();
							double num3 = double_17 + Math.Max(0.0, selectedFoundation.Thickness - num2) * double_20;
							val = Math.Max(double_16, Math.Min(double_16 + double_18, val));
							val2 = Math.Max(val, Math.Min(double_16 + double_18, val2));
							return FormattableString.Invariant($"{double_16},{double_17} {val},{double_17} {val},{num3} {val2},{num3} {val2},{double_17} {double_16 + double_18},{double_17} {double_16 + double_18},{double_17 + double_19} {double_16},{double_17 + double_19}");
						}
					}
				}
				return FormattableString.Invariant($"{double_16},{double_17} {double_16 + double_18},{double_17} {double_16 + double_18},{double_17 + double_19} {double_16},{double_17 + double_19}");
			}
			double num4 = ((!bool_41) ? selectedFoundation.WingBottomLengthY : selectedFoundation.WingLeftLengthX) * double_20;
			double num5 = (bool_41 ? selectedFoundation.ChamferRunLeftX : selectedFoundation.ChamferRunBottomY) * double_20;
			double num6 = (bool_41 ? selectedFoundation.WingRightLengthX : selectedFoundation.WingTopLengthY) * double_20;
			double num7 = ((!bool_41) ? selectedFoundation.ChamferRunTopY : selectedFoundation.ChamferRunRightX) * double_20;
			double num8 = selectedFoundation.WingThickness * double_20;
			double num9 = selectedFoundation.Thickness * double_20;
			bool num10 = selectedFoundation.HasCompositeCoreStep && selectedFoundation.CompositeInnerFoundation != null;
			double num11 = double_16 + num4;
			double num12 = double_16 + double_18 - num6;
			double num13 = ((selectedFoundation.CompositeInnerFoundation == null) ? 1200.0 : (selectedFoundation.Thickness - (selectedFoundation.CompositeInnerFoundation.TopPoint.Z - selectedFoundation.BasePoint.Z).swCnd3aqcXu()));
			double num14 = double_17 + num13 * double_20;
			if (num10 && xNRsOIajFR2(bool_41, double_16, double_20, out var double_21, out var double_22))
			{
				num11 = double_21;
				num12 = double_22;
			}
			List<string> list4 = new List<string> { string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", double_16, double_17) };
			if (num10 && !(num12 <= num11))
			{
				list4.Add(string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", num11, double_17));
				list4.Add(string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", num11, num14));
				list4.Add(string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", num12, num14));
				list4.Add(string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", num12, double_17));
			}
			list4.Add(string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", double_16 + double_18, double_17));
			list4.Add(string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", double_16 + double_18, double_17 + num8));
			list4.Add(string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", double_16 + double_18 - num6, double_17 + num8));
			list4.Add(string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", double_16 + double_18 - num6 - num7, double_17 + num9));
			list4.Add(string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", double_16 + num4 + num5, double_17 + num9));
			list4.Add(string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", double_16 + num4, double_17 + num8));
			list4.Add(string.Format(CultureInfo.InvariantCulture, "{0:F1},{1:F1}", double_16, double_17 + num8));
			return string.Join(" ", list4);
		}
		return FormattableString.Invariant($"{double_16},{double_17} {double_16 + double_18},{double_17} {double_16 + double_18},{double_17 + double_19} {double_16},{double_17 + double_19}");
	}

	private void SgYsOSyM3GV(bool bool_41, double double_16, double double_17, double double_18, double double_19, double double_20, ObservableCollection<PreviewShapeItem> observableCollection_18, ObservableCollection<PreviewLineItem> observableCollection_19, ObservableCollection<PreviewTextItem> observableCollection_20)
	{
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation == null || !selectedFoundation.HasSlopedChamferBottom)
		{
			return;
		}
		double num = ((!bool_41) ? selectedFoundation.WingBottomLengthY : selectedFoundation.WingLeftLengthX) * double_20;
		double num2 = ((!bool_41) ? selectedFoundation.ChamferRunBottomY : selectedFoundation.ChamferRunLeftX) * double_20;
		double num3 = ((!bool_41) ? selectedFoundation.WingTopLengthY : selectedFoundation.WingRightLengthX) * double_20;
		double num4 = ((!bool_41) ? selectedFoundation.ChamferRunTopY : selectedFoundation.ChamferRunRightX) * double_20;
		double num5 = selectedFoundation.WingThickness * double_20;
		double num6 = selectedFoundation.Thickness * double_20;
		double num7 = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop * double_20;
		double num8 = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom * double_20;
		double num9 = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide * double_20;
		bool flag = selectedFoundation.HasCompositeCoreStep && selectedFoundation.CompositeInnerFoundation != null;
		double num10 = double_16 + num;
		double num11 = double_16 + double_18 - num3;
		double num12 = ((selectedFoundation.CompositeInnerFoundation == null) ? 1200.0 : (selectedFoundation.Thickness - (selectedFoundation.CompositeInnerFoundation.TopPoint.Z - selectedFoundation.BasePoint.Z).swCnd3aqcXu()));
		double num13 = double_17 + num12 * double_20;
		if (flag && xNRsOIajFR2(bool_41, double_16, double_20, out var double_21, out var double_22))
		{
			num10 = double_21;
			num11 = double_22;
		}
		FoundationRebarSetting foundationRebarSetting2 = (bool_41 ? TopRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X") : TopRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y"));
		FoundationRebarSetting foundationRebarSetting3 = (bool_41 ? BottomRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X") : BottomRebarList?.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y"));
		double num14 = Math.Max(120.0 * double_20, Math.Min(350.0 * double_20, num5 - num7 - num8));
		double num15 = ((foundationRebarSetting2 != null && foundationRebarSetting2.BendEnabled && !(foundationRebarSetting2.BendLength <= 0.0)) ? (foundationRebarSetting2.BendLength * double_20) : num14);
		double num16;
		if (foundationRebarSetting2 != null && foundationRebarSetting2.BendEnabled && !(foundationRebarSetting2.BendLengthInner <= 0.0))
		{
			num16 = foundationRebarSetting2.BendLengthInner * double_20;
		}
		else
		{
			num16 = ((foundationRebarSetting2 != null && foundationRebarSetting2.BendEnabled && !(foundationRebarSetting2.BendLength <= 0.0)) ? (foundationRebarSetting2.BendLength * double_20) : Math.Min(num12 * double_20, 150.0 * double_20));
		}
		double num17 = Math.Max(120.0 * double_20, Math.Min(350.0 * double_20, num5 - num7 - num8));
		double num18 = ((foundationRebarSetting3 != null && foundationRebarSetting3.BendEnabled && !(foundationRebarSetting3.BendLength <= 0.0)) ? (foundationRebarSetting3.BendLength * double_20) : num17);
		double num19 = YtUsO707DuQ(foundationRebarSetting2?.Diameter);
		double num20 = (SelectedGroup?.CoreRebarSettings?.ASbnynoloYc(num19) ?? Math.Round(40.0 * num19, 0)) * double_20;
		double num21 = YtUsO707DuQ(foundationRebarSetting3?.Diameter);
		double num22 = (SelectedGroup?.CoreRebarSettings?.hjQnyscGLQ6(num21) ?? Math.Round(40.0 * num21, 0)) * double_20;
		double num23 = ((foundationRebarSetting3 != null && foundationRebarSetting3.BendLengthInner > 0.0 && foundationRebarSetting3.BendLengthInner != 1200.0 && foundationRebarSetting3.BendLengthInner != 640.0 && foundationRebarSetting3.BendLengthInner != 480.0) ? (foundationRebarSetting3.BendLengthInner * double_20) : num22);
		double num24 = 3.0;
		double num25 = 4.2;
		if (!IsGeneralTabSelected && IsTopRebarTabSelected)
		{
			double num26 = double_17 + num7;
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = double_16 + num9,
				Y1 = num26,
				X2 = double_16 + num9,
				Y2 = num26 + num15,
				Stroke = "#00E5FF",
				Thickness = 2.4
			});
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = double_16 + num9,
				Y1 = num26,
				X2 = num10 - num9,
				Y2 = num26,
				Stroke = "#00E5FF",
				Thickness = 2.4
			});
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = num10 - num9,
				Y1 = num26,
				X2 = num10 - num9,
				Y2 = num26 + num16,
				Stroke = "#00E5FF",
				Thickness = 2.4
			});
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = double_16 + double_18 - num9,
				Y1 = num26,
				X2 = double_16 + double_18 - num9,
				Y2 = num26 + num15,
				Stroke = "#00E5FF",
				Thickness = 2.4
			});
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = num11 + num9,
				Y1 = num26,
				X2 = double_16 + double_18 - num9,
				Y2 = num26,
				Stroke = "#00E5FF",
				Thickness = 2.4
			});
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = num11 + num9,
				Y1 = num26,
				X2 = num11 + num9,
				Y2 = num26 + num16,
				Stroke = "#00E5FF",
				Thickness = 2.4
			});
			T59sO8Ov8mj(observableCollection_18, double_16 + num9 + 20.0 * double_20, num26 + num25, num10 - double_16 - 2.0 * num9 - 40.0 * double_20, 250.0 * double_20, num24, "#00E5FF");
			T59sO8Ov8mj(observableCollection_18, num11 + num9 + 20.0 * double_20, num26 + num25, double_16 + double_18 - num11 - 2.0 * num9 - 40.0 * double_20, 250.0 * double_20, num24, "#00E5FF");
			if (flag)
			{
				double num27 = num13 + num7;
				double x = Math.Max(double_16 + num9, num10 - num20);
				double x2 = Math.Min(double_16 + double_18 - num9, num11 + num20);
				observableCollection_19.Add(new PreviewLineItem
				{
					X1 = x,
					Y1 = num27,
					X2 = x2,
					Y2 = num27,
					Stroke = "#FFD600",
					Thickness = 2.4
				});
				T59sO8Ov8mj(observableCollection_18, num10 + 20.0 * double_20, num27 + num25, num11 - num10 - 40.0 * double_20, 250.0 * double_20, num24, "#FFD600");
			}
		}
		if (!IsGeneralTabSelected && (IsBottomRebarTabSelected || IsBottomReinforceTabSelected))
		{
			double num28 = double_17 + num5 - num8;
			double num29 = double_17 + num6 - num8;
			double x3 = Math.Min(double_16 + double_18 - num9, double_16 + num + num23);
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = double_16 + num9,
				Y1 = num28,
				X2 = double_16 + num9,
				Y2 = num28 - num18,
				Stroke = "#00E5FF",
				Thickness = 2.4
			});
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = double_16 + num9,
				Y1 = num28,
				X2 = x3,
				Y2 = num28,
				Stroke = "#00E5FF",
				Thickness = 2.4
			});
			double x4 = Math.Max(double_16 + num9, double_16 + double_18 - num3 - num23);
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = double_16 + double_18 - num9,
				Y1 = num28,
				X2 = double_16 + double_18 - num9,
				Y2 = num28 - num18,
				Stroke = "#00E5FF",
				Thickness = 2.4
			});
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = x4,
				Y1 = num28,
				X2 = double_16 + double_18 - num9,
				Y2 = num28,
				Stroke = "#00E5FF",
				Thickness = 2.4
			});
			double num30 = double_16 + num;
			double num31 = num28;
			double num32 = double_16 + num + num2;
			double num33 = num29;
			double num34 = double_16 + double_18 - num3 - num4;
			double num35 = num29;
			double num36 = double_16 + double_18 - num3;
			double num37 = num28;
			double num38 = num30 - num32;
			double num39 = num31 - num33;
			double num40 = Math.Sqrt(num38 * num38 + num39 * num39);
			double num41 = ((num40 <= 0.0) ? (-0.7071) : (num38 / num40));
			double num42 = ((num40 <= 0.0) ? (-0.7071) : (num39 / num40));
			double x5 = num30 + num41 * num23;
			double y = num31 + num42 * num23;
			double num43 = num36 - num34;
			double num44 = num37 - num35;
			double num45 = Math.Sqrt(num43 * num43 + num44 * num44);
			double num46 = ((num45 <= 0.0) ? 0.7071 : (num43 / num45));
			double num47 = ((num45 <= 0.0) ? (-0.7071) : (num44 / num45));
			double x6 = num36 + num46 * num23;
			double y2 = num37 + num47 * num23;
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = x5,
				Y1 = y,
				X2 = num32,
				Y2 = num33,
				Stroke = "#00E676",
				Thickness = 2.4
			});
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = num32,
				Y1 = num33,
				X2 = num34,
				Y2 = num35,
				Stroke = "#00E676",
				Thickness = 2.4
			});
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = num34,
				Y1 = num35,
				X2 = x6,
				Y2 = y2,
				Stroke = "#00E676",
				Thickness = 2.4
			});
			T59sO8Ov8mj(observableCollection_18, double_16 + num9 + 20.0 * double_20, num28 - num25, num - num9 - 20.0 * double_20, 250.0 * double_20, num24, "#00E5FF");
			double num48 = num32 - num30;
			double num49 = num33 - num31;
			double num50 = Math.Sqrt(num48 * num48 + num49 * num49);
			double num51 = ((num50 <= 0.0) ? 0.7071 : (num49 / num50));
			double num52 = ((num50 <= 0.0) ? (-0.7071) : ((0.0 - num48) / num50));
			int num53 = Math.Max(2, (int)(num50 / Math.Max(28.0, 250.0 * double_20)));
			for (int num54 = 1; num54 <= num53; num54++)
			{
				double num55 = (double)num54 / (double)(num53 + 1);
				double num56 = num30 + num55 * num48;
				double num57 = num31 + num55 * num49;
				double double_23 = num56 + num51 * num25;
				double double_24 = num57 + num52 * num25;
				jHUsO5eI6rl(observableCollection_18, double_23, double_24, num24, "#00E676");
			}
			T59sO8Ov8mj(observableCollection_18, num32 + 25.0 * double_20, num29 - num25, num34 - num32 - 50.0 * double_20, 250.0 * double_20, num24, "#00E676");
			double num58 = num36 - num34;
			double num59 = num37 - num35;
			double num60 = Math.Sqrt(num58 * num58 + num59 * num59);
			double num61 = ((num60 <= 0.0) ? (-0.7071) : (num59 / num60));
			double num62 = ((num60 <= 0.0) ? (-0.7071) : ((0.0 - num58) / num60));
			int num63 = Math.Max(2, (int)(num60 / Math.Max(28.0, 250.0 * double_20)));
			for (int num64 = 1; num64 <= num63; num64++)
			{
				double num65 = (double)num64 / (double)(num63 + 1);
				double num66 = num34 + num65 * num58;
				double num67 = num35 + num65 * num59;
				double double_25 = num66 + num61 * num25;
				double double_26 = num67 + num62 * num25;
				jHUsO5eI6rl(observableCollection_18, double_25, double_26, num24, "#00E676");
			}
			T59sO8Ov8mj(observableCollection_18, num36 + 20.0 * double_20, num28 - num25, num3 - num9 - 20.0 * double_20, 250.0 * double_20, num24, "#00E5FF");
		}
		if (!IsGeneralTabSelected && IsSideVerticalTabSelected)
		{
			double y3 = double_17 + num5 - num8;
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = double_16 + num9,
				Y1 = double_17 + num7,
				X2 = double_16 + num9,
				Y2 = y3,
				Stroke = "#AB47BC",
				Thickness = 2.0
			});
			observableCollection_19.Add(new PreviewLineItem
			{
				X1 = double_16 + double_18 - num9,
				Y1 = double_17 + num7,
				X2 = double_16 + double_18 - num9,
				Y2 = y3,
				Stroke = "#AB47BC",
				Thickness = 2.0
			});
			if (flag && xNRsOIajFR2(bool_41, double_16, double_20, out var double_27, out var double_28))
			{
				observableCollection_19.Add(new PreviewLineItem
				{
					X1 = double_27 - num9,
					Y1 = double_17 + num7,
					X2 = double_27 - num9,
					Y2 = num13,
					Stroke = "#AB47BC",
					Thickness = 2.0
				});
				observableCollection_19.Add(new PreviewLineItem
				{
					X1 = double_28 + num9,
					Y1 = double_17 + num7,
					X2 = double_28 + num9,
					Y2 = num13,
					Stroke = "#AB47BC",
					Thickness = 2.0
				});
			}
		}
		if (!IsGeneralTabSelected && (IsSideHorizontalTabSelected || (IsConstructionTabSelected && ConstructionSubTab == "Side")))
		{
			FoundationRebarSetting foundationRebarSetting4 = SideHorizontalRebarList?.FirstOrDefault((FoundationRebarSetting s) => s.IsEnabled);
			if (foundationRebarSetting4 != null)
			{
				double num68 = num9 + 4.0;
				double double_29 = 3.0;
				int num69 = ((foundationRebarSetting4.WingQuantity <= 0) ? foundationRebarSetting4.Quantity : foundationRebarSetting4.WingQuantity);
				if (num69 <= 0 && foundationRebarSetting4.Spacing > 50.0 && num5 - num7 - num8 > 10.0)
				{
					num69 = Math.Max(1, (int)Math.Round((num5 - num7 - num8) / (foundationRebarSetting4.Spacing * double_20)));
				}
				if (num69 > 0)
				{
					double num70 = double_17 + num7;
					double num71 = (double_17 + num5 - num8 - num70) / (double)(num69 + 1);
					for (int num72 = 1; num72 <= num69; num72++)
					{
						double double_30 = num70 + (double)num72 * num71;
						jHUsO5eI6rl(observableCollection_18, double_16 + num68, double_30, double_29, "#AB47BC");
						jHUsO5eI6rl(observableCollection_18, double_16 + double_18 - num68, double_30, double_29, "#AB47BC");
					}
				}
				if (flag && xNRsOIajFR2(bool_41, double_16, double_20, out var double_31, out var double_32))
				{
					double num73 = double_17 + num7;
					double num74 = num13 - num73;
					int num75 = ((num69 > 0) ? num69 : ((!(foundationRebarSetting4.Spacing <= 50.0) && !(num74 <= 10.0)) ? Math.Max(1, (int)Math.Round(num74 / (foundationRebarSetting4.Spacing * double_20))) : 0));
					if (num75 > 0 && num74 > 10.0)
					{
						double num76 = num74 / (double)(num75 + 1);
						for (int num77 = 1; num77 <= num75; num77++)
						{
							double double_33 = num73 + (double)num77 * num76;
							jHUsO5eI6rl(observableCollection_18, double_31 - num68, double_33, double_29, "#AB47BC");
							jHUsO5eI6rl(observableCollection_18, double_32 + num68, double_33, double_29, "#AB47BC");
						}
					}
				}
			}
		}
		if (!IsGeneralTabSelected && (IsOtherConstructionTabSelected || (IsConstructionTabSelected && ConstructionSubTab == "ChairAndMiddle")))
		{
			FoundationMeshLayerSetting foundationMeshLayerSetting2 = OtherConstructionRebarList?.FirstOrDefault((FoundationMeshLayerSetting o) => o.IsEnabled);
			if (foundationMeshLayerSetting2 != null)
			{
				double num78 = double_17 + num7;
				double num79 = double_17 + num6 - num8;
				double double_34 = selectedFoundation.Thickness - ((FoundationSlabModel)J7ysEe0VCUH).CoverTop - ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom;
				double num80 = ((!flag) ? (double_17 + ((num5 <= 10.0) ? (num6 / 2.0) : num5)) : num13);
				List<double> list = new List<double>();
				if (string.IsNullOrWhiteSpace(foundationMeshLayerSetting2.SpacingZ))
				{
					int wingLayerQuantity = foundationMeshLayerSetting2.WingLayerQuantity;
					int deepLayerQuantity = foundationMeshLayerSetting2.DeepLayerQuantity;
					double num81 = num80 - num78;
					if (wingLayerQuantity > 0 && num81 > 10.0)
					{
						double num82 = num81 / (double)(wingLayerQuantity + 1);
						for (int num83 = 1; num83 <= wingLayerQuantity; num83++)
						{
							list.Add(num78 + (double)num83 * num82);
						}
					}
					double num84 = num79 - num80;
					if (deepLayerQuantity > 0 && num84 > 10.0)
					{
						double num85 = num84 / (double)(deepLayerQuantity + 1);
						for (int num86 = 1; num86 <= deepLayerQuantity; num86++)
						{
							list.Add(num80 + (double)num86 * num85);
						}
					}
				}
				else
				{
					foreach (double item in foundationMeshLayerSetting2.Gs8nyZy5NwE(double_34))
					{
						list.Add(num78 + item * double_20);
					}
				}
				bool flag2 = ((selectedFoundation.CompositeInnerFoundation == null) ? (selectedFoundation.Thickness - num12) : (selectedFoundation.CompositeInnerFoundation.TopPoint.Z - selectedFoundation.BasePoint.Z).swCnd3aqcXu()) > 900.0;
				foreach (double item2 in list)
				{
					double num87 = double_16 + num9;
					double num88 = double_16 + double_18 - num9;
					if (!(num6 <= num5 + 10.0) && item2 >= double_17 + num5 - 1.0)
					{
						double val = double_17 + num6 - (double_17 + num5);
						double num89 = Math.Max(0.0, Math.Min(1.0, (item2 - (double_17 + num5)) / Math.Max(1.0, val)));
						double num90 = num8 + 20.0;
						num87 = double_16 + num + num2 * num89 + num9 + num90;
						num88 = double_16 + double_18 - (num3 + num4 * num89) - num9 - num90;
					}
					if (num88 <= num87 + 10.0)
					{
						continue;
					}
					if (!flag || (item2 >= num80 - 2.0 && flag2) || !xNRsOIajFR2(bool_41, double_16, double_20, out var double_35, out var double_36))
					{
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num87,
							Y1 = item2,
							X2 = num88,
							Y2 = item2,
							Stroke = "#AB47BC",
							Thickness = 1.6,
							StrokeDashArray = "3 2"
						});
						continue;
					}
					double num91 = double_35 - num9;
					if (!(num91 <= num87 + 10.0))
					{
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num87,
							Y1 = item2,
							X2 = num91,
							Y2 = item2,
							Stroke = "#AB47BC",
							Thickness = 1.6,
							StrokeDashArray = "3 2"
						});
					}
					double num92 = double_36 + num9;
					if (num88 > num92 + 10.0)
					{
						observableCollection_19.Add(new PreviewLineItem
						{
							X1 = num92,
							Y1 = item2,
							X2 = num88,
							Y2 = item2,
							Stroke = "#AB47BC",
							Thickness = 1.6,
							StrokeDashArray = "3 2"
						});
					}
				}
				if (IsOtherConstructionTabSelected && list.Count > 0)
				{
					List<double> list2 = new List<double> { num78 };
					list2.AddRange(list);
					list2.Add(num79);
					double num93 = double_16 + double_18 - num9 - 20.0;
					if (!(num93 >= double_16 + 50.0))
					{
						num93 = double_16 + 50.0;
					}
					for (int num94 = 0; num94 < list2.Count - 1; num94++)
					{
						double num95 = list2[num94];
						double num96 = list2[num94 + 1];
						double num97 = (num96 - num95) / double_20;
						if (!(num97 <= 15.0))
						{
							whisOWSPI46(observableCollection_19, observableCollection_20, num93, num95, num93, num96, 0.0, $"{num97:F0}", bool_41: false, "#AB47BC");
						}
					}
				}
			}
		}
		if (!IsGeneralTabSelected && (IsOtherConstructionTabSelected || (IsConstructionTabSelected && ConstructionSubTab == "ChairAndMiddle")))
		{
			FoundationChairSetting foundationChairSetting2 = ConstructionRebarList?.FirstOrDefault((FoundationChairSetting c) => c.IsEnabled);
			if (foundationChairSetting2 != null)
			{
				double num98 = ((foundationChairSetting2.Width <= 50.0) ? 400.0 : foundationChairSetting2.Width) * double_20 / 2.0;
				double num99 = ((foundationChairSetting2.BendLength <= 0.0) ? 0.0 : foundationChairSetting2.BendLength) * double_20;
				string text = (foundationChairSetting2.Shape ?? "U").ToUpperInvariant();
				double num100 = ((!bool_41) ? foundationChairSetting2.SpacingY : foundationChairSetting2.SpacingX);
				if (!(num100 > 50.0))
				{
					num100 = 500.0;
				}
				double num101 = double_18 / double_20;
				double coverSide = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide;
				double num102 = ((!bool_41) ? selectedFoundation.WingBottomLengthY : selectedFoundation.WingLeftLengthX);
				double num103 = ((!bool_41) ? selectedFoundation.ChamferRunBottomY : selectedFoundation.ChamferRunLeftX);
				double num104 = ((!bool_41) ? selectedFoundation.WingTopLengthY : selectedFoundation.WingRightLengthX);
				double num105 = ((!bool_41) ? selectedFoundation.ChamferRunTopY : selectedFoundation.ChamferRunRightX);
				double num106 = (num10 - double_16) / double_20;
				double num107 = (num11 - double_16) / double_20;
				List<double> list3 = new List<double>();
				double num108 = Math.Max(250.0, Math.Min(350.0, num100 / 2.0));
				if (!flag)
				{
					double num109 = coverSide + num108;
					double num110 = num101 - coverSide - num108;
					if (!(num110 <= num109))
					{
						int num111 = Math.Max(1, (int)Math.Round((num110 - num109) / num100) + 1);
						double num112 = ((num111 <= 1) ? 0.0 : ((num110 - num109) / (double)(num111 - 1)));
						for (int num113 = 0; num113 < num111; num113++)
						{
							list3.Add((num111 != 1) ? (num109 + (double)num113 * num112) : ((num109 + num110) / 2.0));
						}
					}
				}
				else
				{
					double num114 = coverSide + num108;
					double num115 = num106 - num108;
					if (!(num115 <= num114))
					{
						int num116 = Math.Max(1, (int)Math.Round((num115 - num114) / num100) + 1);
						double num117 = ((num116 <= 1) ? 0.0 : ((num115 - num114) / (double)(num116 - 1)));
						for (int num118 = 0; num118 < num116; num118++)
						{
							list3.Add((num116 != 1) ? (num114 + (double)num118 * num117) : ((num114 + num115) / 2.0));
						}
					}
					double num119 = num106 + num108;
					double num120 = num107 - num108;
					if (!(num120 <= num119))
					{
						int num121 = Math.Max(1, (int)Math.Round((num120 - num119) / num100) + 1);
						double num122 = ((num121 <= 1) ? 0.0 : ((num120 - num119) / (double)(num121 - 1)));
						for (int num123 = 0; num123 < num121; num123++)
						{
							list3.Add((num121 != 1) ? (num119 + (double)num123 * num122) : ((num119 + num120) / 2.0));
						}
					}
					double num124 = num107 + num108;
					double num125 = num101 - coverSide - num108;
					if (num125 > num124)
					{
						int num126 = Math.Max(1, (int)Math.Round((num125 - num124) / num100) + 1);
						double num127 = ((num126 <= 1) ? 0.0 : ((num125 - num124) / (double)(num126 - 1)));
						for (int num128 = 0; num128 < num126; num128++)
						{
							list3.Add((num126 != 1) ? (num124 + (double)num128 * num127) : ((num124 + num125) / 2.0));
						}
					}
				}
				foreach (double item3 in list3)
				{
					double num129 = double_17 + num7;
					double num130 = double_17 + num5 - num8;
					if (item3 >= num102)
					{
						if (item3 >= num102 + num103)
						{
							if (item3 > num101 - num104 - num105)
							{
								if (item3 > num101 - num104)
								{
									num129 = double_17 + num7;
									num130 = double_17 + num5 - num8;
								}
								else
								{
									double num131 = (num101 - num104 - item3) / Math.Max(1.0, num105);
									num129 = double_17 + num7;
									num130 = double_17 + num5 + (num6 - num5) * num131 - num8;
								}
							}
							else if (!flag || !(item3 >= num106) || !(item3 <= num107))
							{
								num129 = double_17 + num7;
								num130 = double_17 + num6 - num8;
							}
							else
							{
								num129 = num13 + num7;
								num130 = double_17 + num6 - num8;
							}
						}
						else
						{
							double num132 = (item3 - num102) / Math.Max(1.0, num103);
							num129 = double_17 + num7;
							num130 = double_17 + num5 + (num6 - num5) * num132 - num8;
						}
					}
					else
					{
						num129 = double_17 + num7;
						num130 = double_17 + num5 - num8;
					}
					double num133 = num130 - num129;
					if (!(num133 < 12.0))
					{
						double val2 = ((foundationChairSetting2.Height <= 0.0) ? num133 : (foundationChairSetting2.Height * double_20));
						double num134 = num130 - Math.Min(num133, val2);
						double num135 = num130;
						double num136 = double_16 + item3 * double_20;
						switch (text)
						{
						case "U":
						case "C":
						{
							double num139 = ((!(foundationChairSetting2.BendLength <= 0.0)) ? foundationChairSetting2.BendLength : ((foundationChairSetting2.Width <= 50.0) ? 100.0 : foundationChairSetting2.Width)) * double_20;
							observableCollection_19.Add(new PreviewLineItem
							{
								X1 = num136,
								Y1 = num134,
								X2 = num136,
								Y2 = num135,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_19.Add(new PreviewLineItem
							{
								X1 = num136 - num139,
								Y1 = num134,
								X2 = num136,
								Y2 = num134,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_19.Add(new PreviewLineItem
							{
								X1 = num136 - num139,
								Y1 = num135,
								X2 = num136,
								Y2 = num135,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							break;
						}
						case "CHAIR":
						case "GHE":
						{
							double num138 = ((num99 <= 0.0) ? Math.Max(6.0, 100.0 * double_20) : num99);
							observableCollection_19.Add(new PreviewLineItem
							{
								X1 = num136 - num98,
								Y1 = num134,
								X2 = num136 + num98,
								Y2 = num134,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_19.Add(new PreviewLineItem
							{
								X1 = num136 - num98,
								Y1 = num134,
								X2 = num136 - num98,
								Y2 = num135,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_19.Add(new PreviewLineItem
							{
								X1 = num136 - num98,
								Y1 = num135,
								X2 = num136 - num98 - num138,
								Y2 = num135,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_19.Add(new PreviewLineItem
							{
								X1 = num136 + num98,
								Y1 = num134,
								X2 = num136 + num98,
								Y2 = num135,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_19.Add(new PreviewLineItem
							{
								X1 = num136 + num98,
								Y1 = num135,
								X2 = num136 + num98 + num138,
								Y2 = num135,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							break;
						}
						default:
						{
							double num137 = ((num99 <= 0.0) ? Math.Max(6.0, 100.0 * double_20) : num99);
							observableCollection_19.Add(new PreviewLineItem
							{
								X1 = num136,
								Y1 = num134,
								X2 = num136 + num98 * 2.0,
								Y2 = num134,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_19.Add(new PreviewLineItem
							{
								X1 = num136,
								Y1 = num134,
								X2 = num136,
								Y2 = num135,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							observableCollection_19.Add(new PreviewLineItem
							{
								X1 = num136,
								Y1 = num135,
								X2 = num136 - num137,
								Y2 = num135,
								Stroke = "#00E5FF",
								Thickness = 1.8,
								StrokeDashArray = "4 2"
							});
							break;
						}
						}
					}
				}
			}
		}
		double double_37 = 35.0;
		double double_38 = 65.0;
		double double_39 = -35.0;
		double double_40 = -65.0;
		double double_41 = 35.0;
		double num140 = double_16 + num + num2;
		double num141 = double_16 + double_18 - num3 - num4;
		double num142 = double_17 + num6;
		double num143 = double_17 + num5;
		if (!(num <= 10.0))
		{
			whisOWSPI46(observableCollection_19, observableCollection_20, double_16, num142, double_16 + num, num142, double_37, $"{num / double_20:F0}", bool_41: true);
		}
		if (!(num2 <= 10.0))
		{
			whisOWSPI46(observableCollection_19, observableCollection_20, double_16 + num, num142, num140, num142, double_37, $"{num2 / double_20:F0}", bool_41: true);
		}
		if (!(num141 <= num140 + 10.0))
		{
			whisOWSPI46(observableCollection_19, observableCollection_20, num140, num142, num141, num142, double_37, $"{(num141 - num140) / double_20:F0}", bool_41: true);
		}
		if (!(num4 <= 10.0))
		{
			whisOWSPI46(observableCollection_19, observableCollection_20, num141, num142, double_16 + double_18 - num3, num142, double_37, $"{num4 / double_20:F0}", bool_41: true);
		}
		if (!(num3 <= 10.0))
		{
			whisOWSPI46(observableCollection_19, observableCollection_20, double_16 + double_18 - num3, num142, double_16 + double_18, num142, double_37, $"{num3 / double_20:F0}", bool_41: true);
		}
		whisOWSPI46(observableCollection_19, observableCollection_20, double_16, num142, double_16 + double_18, num142, double_38, $"{double_18 / double_20:F0}", bool_41: true);
		whisOWSPI46(observableCollection_19, observableCollection_20, double_16, double_17, double_16, num143, double_39, $"{selectedFoundation.WingThickness:F0}", bool_41: false);
		if (!(num6 <= num5 + 10.0))
		{
			whisOWSPI46(observableCollection_19, observableCollection_20, double_16, num143, double_16, num142, double_39, $"{selectedFoundation.Thickness - selectedFoundation.WingThickness:F0}", bool_41: false);
		}
		whisOWSPI46(observableCollection_19, observableCollection_20, double_16, double_17, double_16, num142, double_40, $"{selectedFoundation.Thickness:F0}", bool_41: false);
		if (flag && num11 > num10)
		{
			whisOWSPI46(observableCollection_19, observableCollection_20, double_16 + double_18, double_17, double_16 + double_18, num13, double_41, $"{num12:F0}", bool_41: false);
			if (!(num142 <= num13 + 10.0))
			{
				whisOWSPI46(observableCollection_19, observableCollection_20, double_16 + double_18, num13, double_16 + double_18, num142, double_41, $"{selectedFoundation.Thickness - num12:F0}", bool_41: false);
			}
			double double_42 = -30.0;
			whisOWSPI46(observableCollection_19, observableCollection_20, num10, double_17, num11, double_17, double_42, $"{(num11 - num10) / double_20:F0}", bool_41: true);
		}
	}

	private void whisOWSPI46(ObservableCollection<PreviewLineItem> observableCollection_18, ObservableCollection<PreviewTextItem> observableCollection_19, double double_16, double double_17, double double_18, double double_19, double double_20, string string_20, bool bool_41, string string_21 = "#B0BEC5")
	{
		double num = 4.0;
		if (!bool_41)
		{
			double num2 = double_16 + double_20;
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num2,
				Y1 = double_17,
				X2 = num2,
				Y2 = double_19,
				Stroke = string_21,
				Thickness = 0.9
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_16 + (double)(Math.Sign(double_20) * 2),
				Y1 = double_17,
				X2 = num2 + (double)(Math.Sign(double_20) * 4),
				Y2 = double_17,
				Stroke = string_21,
				Thickness = 0.6
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_18 + (double)(Math.Sign(double_20) * 2),
				Y1 = double_19,
				X2 = num2 + (double)(Math.Sign(double_20) * 4),
				Y2 = double_19,
				Stroke = string_21,
				Thickness = 0.6
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num2 - num,
				Y1 = double_17 + num,
				X2 = num2 + num,
				Y2 = double_17 - num,
				Stroke = string_21,
				Thickness = 1.1
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = num2 - num,
				Y1 = double_19 + num,
				X2 = num2 + num,
				Y2 = double_19 - num,
				Stroke = string_21,
				Thickness = 1.1
			});
			double num3 = (double_17 + double_19) / 2.0;
			observableCollection_19.Add(new PreviewTextItem
			{
				X = ((double_20 <= 0.0) ? (num2 - (double)string_20.Length * 7.5 - 4.0) : (num2 + 4.0)),
				Y = num3 - 6.0,
				Text = string_20,
				Color = string_21,
				FontSize = 11.0,
				FontWeight = "Bold"
			});
		}
		else
		{
			double num4 = double_17 + double_20;
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_16,
				Y1 = num4,
				X2 = double_18,
				Y2 = num4,
				Stroke = string_21,
				Thickness = 0.9
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_16,
				Y1 = double_17 + (double)(Math.Sign(double_20) * 2),
				X2 = double_16,
				Y2 = num4 + (double)(Math.Sign(double_20) * 4),
				Stroke = string_21,
				Thickness = 0.6
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_18,
				Y1 = double_19 + (double)(Math.Sign(double_20) * 2),
				X2 = double_18,
				Y2 = num4 + (double)(Math.Sign(double_20) * 4),
				Stroke = string_21,
				Thickness = 0.6
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_16 - num,
				Y1 = num4 + num,
				X2 = double_16 + num,
				Y2 = num4 - num,
				Stroke = string_21,
				Thickness = 1.1
			});
			observableCollection_18.Add(new PreviewLineItem
			{
				X1 = double_18 - num,
				Y1 = num4 + num,
				X2 = double_18 + num,
				Y2 = num4 - num,
				Stroke = string_21,
				Thickness = 1.1
			});
			double num5 = (double_16 + double_18) / 2.0;
			observableCollection_19.Add(new PreviewTextItem
			{
				X = num5 - (double)string_20.Length * 3.5,
				Y = ((double_20 <= 0.0) ? (num4 - 16.0) : (num4 + 4.0)),
				Text = string_20,
				Color = string_21,
				FontSize = 11.0,
				FontWeight = "Bold"
			});
		}
	}

	private void T59sO8Ov8mj(ObservableCollection<PreviewShapeItem> observableCollection_18, double double_16, double double_17, double double_18, double double_19, double double_20, string string_20)
	{
		if (double_18 > 0.0)
		{
			double num = Math.Max(20.0, double_19);
			int num2 = Math.Max(2, (int)Math.Round(double_18 / num) + 1);
			double num3 = double_18 / (double)Math.Max(1, num2 - 1);
			for (int i = 0; i < num2; i++)
			{
				double double_21 = double_16 + (double)i * num3;
				jHUsO5eI6rl(observableCollection_18, double_21, double_17, double_20, string_20);
			}
		}
	}

	private void jHUsO5eI6rl(ObservableCollection<PreviewShapeItem> observableCollection_18, double double_16, double double_17, double double_18, string string_20)
	{
		string text = "";
		for (int i = 0; i <= 8; i++)
		{
			double num = (double)i * Math.PI / 4.0;
			double num2 = double_16 + double_18 * Math.Cos(num);
			double num3 = double_17 + double_18 * Math.Sin(num);
			text += FormattableString.Invariant($"{num2:F1},{num3:F1} ");
		}
		observableCollection_18.Add(new PreviewShapeItem
		{
			Points = text.Trim(),
			Stroke = string_20,
			Thickness = 1.0,
			Fill = string_20
		});
	}

	private void zhZsOuFD83b(ObservableCollection<PreviewShapeItem> observableCollection_18, double double_16, double double_17, double double_18, double double_19, double double_20, string string_20, bool bool_41)
	{
		if (!(double_19 > 0.0))
		{
			double_19 = 30.0;
		}
		int num = (int)(double_18 / double_19) + 1;
		if (num < 2)
		{
			num = 2;
		}
		iDpsO1akNjW(observableCollection_18, double_16, double_17, double_18, num, double_20, string_20, bool_41);
	}

	private void iDpsO1akNjW(ObservableCollection<PreviewShapeItem> observableCollection_18, double double_16, double double_17, double double_18, int int_4, double double_19, string string_20, bool bool_41)
	{
		if (int_4 < 1 || !(double_18 > 0.0))
		{
			return;
		}
		if (int_4 != 1)
		{
			double num = double_18 / (double)(int_4 - 1);
			for (int i = 0; i < int_4; i++)
			{
				double double_20 = double_16 + (double)i * num;
				jHUsO5eI6rl(observableCollection_18, double_20, double_17, double_19, string_20);
			}
		}
		else
		{
			jHUsO5eI6rl(observableCollection_18, double_16 + double_18 / 2.0, double_17, double_19, string_20);
		}
	}

	private double YtUsO707DuQ(string string_20)
	{
		if (string.IsNullOrEmpty(string_20))
		{
			return 16.0;
		}
		if (double.TryParse(string_20.ToUpper().Replace("D", "").Replace("Φ", "")
			.Replace("PHI", "")
			.Replace("MM", "")
			.Trim(), out var result))
		{
			return result;
		}
		return 16.0;
	}

	private List<double> B1CsOO2mF4P(List<double> list_7, List<double> list_8)
	{
		List<double> list = new List<double>();
		if (list_7 == null || list_8 == null)
		{
			return list;
		}
		for (int i = 0; i + 1 < list_7.Count; i += 2)
		{
			double val = list_7[i];
			double val2 = list_7[i + 1];
			for (int j = 0; j + 1 < list_8.Count; j += 2)
			{
				double val3 = list_8[j];
				double val4 = list_8[j + 1];
				double num = Math.Max(val, val3);
				double num2 = Math.Min(val2, val4);
				if (!(num >= num2))
				{
					list.Add(num);
					list.Add(num2);
				}
			}
		}
		return list;
	}

	private List<double> qcxsOqtxw9S(List<double> list_7, List<double> list_8)
	{
		List<(double, double)> list = new List<(double, double)>();
		for (int i = 0; i + 1 < list_7.Count; i += 2)
		{
			list.Add((list_7[i], list_7[i + 1]));
		}
		for (int j = 0; j + 1 < list_8.Count; j += 2)
		{
			double num = list_8[j];
			double num2 = list_8[j + 1];
			List<(double, double)> list2 = new List<(double, double)>();
			foreach (var item in list)
			{
				if (!(num2 > item.Item1) || !(num < item.Item2))
				{
					list2.Add(item);
					continue;
				}
				if (!(num <= item.Item1))
				{
					list2.Add((item.Item1, Math.Min(num, item.Item2)));
				}
				if (num2 < item.Item2)
				{
					list2.Add((Math.Max(num2, item.Item1), item.Item2));
				}
			}
			list = list2;
		}
		List<double> list3 = new List<double>();
		foreach (var item2 in list.Where(((double Start, double End) x) => x.End > x.Start))
		{
			list3.Add(item2.Item1);
			list3.Add(item2.Item2);
		}
		return list3;
	}

	private List<(double, double)> ckZsOgITtpV(List<(double, double)> list_7, double double_16)
	{
		if (list_7 == null || list_7.Count < 3)
		{
			return list_7;
		}
		if (Math.Abs(double_16) >= 0.0001)
		{
			return huUsOAOurKk(list_7, 0.0 - double_16) ?? list_7;
		}
		return list_7;
	}

	private List<double> LLHsOawAwF6(List<(double, double)> list_7, double double_16, double double_17)
	{
		List<double> list = new List<double>();
		if (list_7 == null || list_7.Count < 3)
		{
			return list;
		}
		int count = list_7.Count;
		for (int i = 0; i < count; i++)
		{
			(double, double) tuple = list_7[i];
			(double, double) tuple2 = list_7[(i + 1) % count];
			if ((!(tuple.Item2 > double_16) && !(tuple2.Item2 <= double_16)) || (!(tuple2.Item2 > double_16) && tuple.Item2 > double_16))
			{
				double num = (double_16 - tuple.Item2) / (tuple2.Item2 - tuple.Item2);
				double item = tuple.Item1 + num * (tuple2.Item1 - tuple.Item1);
				list.Add(item);
			}
		}
		list.Sort();
		for (int j = 0; j < list.Count; j++)
		{
			if (j % 2 != 0)
			{
				list[j] -= double_17;
			}
			else
			{
				list[j] += double_17;
			}
		}
		return list;
	}

	private List<double> zQWsOKBgLR5(List<(double, double)> list_7, double double_16, double double_17)
	{
		List<double> list = new List<double>();
		if (list_7 == null || list_7.Count < 3)
		{
			return list;
		}
		int count = list_7.Count;
		for (int i = 0; i < count; i++)
		{
			(double, double) tuple = list_7[i];
			(double, double) tuple2 = list_7[(i + 1) % count];
			if ((!(tuple.Item1 > double_16) && !(tuple2.Item1 <= double_16)) || (!(tuple2.Item1 > double_16) && tuple.Item1 > double_16))
			{
				double num = (double_16 - tuple.Item1) / (tuple2.Item1 - tuple.Item1);
				double item = tuple.Item2 + num * (tuple2.Item2 - tuple.Item2);
				list.Add(item);
			}
		}
		list.Sort();
		for (int j = 0; j < list.Count; j++)
		{
			if (j % 2 != 0)
			{
				list[j] -= double_17;
			}
			else
			{
				list[j] += double_17;
			}
		}
		return list;
	}

	private (double, double) xrJsOEpMxlv(List<(double, double)> list_7)
	{
		if (list_7 == null || list_7.Count == 0)
		{
			return (0.0, 0.0);
		}
		double item = list_7.Min(((double X, double Y) p) => p.Y);
		double item2 = list_7.Max(((double X, double Y) p) => p.Y);
		return (item, item2);
	}

	private (double, double) gl3sO4SMNBw(List<(double, double)> list_7)
	{
		if (list_7 == null || list_7.Count == 0)
		{
			return (0.0, 0.0);
		}
		double item = list_7.Min(((double X, double Y) p) => p.X);
		double item2 = list_7.Max(((double X, double Y) p) => p.X);
		return (item, item2);
	}

	private int iSnsOoQnDQe(ObservableCollection<FoundationRebarSetting> observableCollection_18, bool bool_41, List<(double, double)> list_7 = null, double? nullable_0 = null, double? nullable_1 = null, bool bool_42 = false)
	{
		int num = 0;
		if (observableCollection_18 == null || !observableCollection_18.Any((FoundationRebarSetting foundationRebarSetting6) => foundationRebarSetting6.IsEnabled))
		{
			if (bool_41)
			{
				Log("[FOUNDATION-SIDE-VERTICAL] disabled; skipped");
			}
			return 0;
		}
		Element element = SelectedFoundation?.FoundationElement;
		if (element != null)
		{
			List<(double, double)> list = list_7 ?? SelectedFoundation.BoundaryVertices;
			if (list == null || list.Count < 3)
			{
				list = new List<(double, double)>
				{
					(0.0, 0.0),
					(SelectedFoundation.Length, 0.0),
					(SelectedFoundation.Length, SelectedFoundation.Width),
					(0.0, SelectedFoundation.Width)
				};
			}
			FoundationRebarSetting foundationRebarSetting2 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
			FoundationRebarSetting foundationRebarSetting3 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
			FoundationRebarSetting foundationRebarSetting4 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
			FoundationRebarSetting foundationRebarSetting5 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
			double num2 = YtUsO707DuQ(foundationRebarSetting2?.Diameter);
			double num3 = YtUsO707DuQ(foundationRebarSetting3?.Diameter);
			double num4 = YtUsO707DuQ(foundationRebarSetting4?.Diameter);
			double num5 = YtUsO707DuQ(foundationRebarSetting5?.Diameter);
			bool isTopSwap = SelectedFoundation.IsTopSwap;
			double num6 = (isTopSwap ? num3 : num2);
			double num7 = (isTopSwap ? num2 : num3);
			double num8 = SelectedFoundation.TopPoint.Z - (((FoundationSlabModel)J7ysEe0VCUH).CoverTop + num6 + num7 / 2.0).UkxndTOb2wG();
			bool isBottomSwap = SelectedFoundation.IsBottomSwap;
			double num9 = (isBottomSwap ? num5 : num4);
			double num10 = (isBottomSwap ? num4 : num5);
			double num11 = SelectedFoundation.BasePoint.Z + (((FoundationSlabModel)J7ysEe0VCUH).CoverBottom + num9 + num10 / 2.0).UkxndTOb2wG();
			if (!nullable_0.HasValue)
			{
				if (!bool_42 && SelectedFoundation.HasSlopedChamferBottom)
				{
					double wingThickness = SelectedFoundation.WingThickness;
					num11 = SelectedFoundation.TopPoint.Z - (wingThickness - ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom - num9 - num10 / 2.0).UkxndTOb2wG();
				}
			}
			else
			{
				num11 = nullable_0.Value;
			}
			if (nullable_1.HasValue)
			{
				num8 = nullable_1.Value;
			}
			double num12 = num8 - num11;
			Log($"CreateSideRebar: Limits Z=[{num11:F3}, {num8:F3}], H={num12:F3}");
			if (num12 > 0.0)
			{
				foreach (FoundationRebarSetting item6 in observableCollection_18)
				{
					if (item6.IsEnabled)
					{
						Log($"Processing SideSet: Dir={item6.Direction}, Qty={item6.Quantity}");
						try
						{
							RebarBarType rebarBarType = d80sqNpQsgZ(item6.Diameter);
							if (rebarBarType != null)
							{
								if (bool_41)
								{
									double num13 = YtUsO707DuQ(item6.Diameter) / 2.0;
									double num14 = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide + num13;
									List<(double, double)> list2 = huUsOAOurKk(list, (!bool_42) ? num14 : (0.0 - num14));
									if (list2 == null || list2.Count < 3)
									{
										Log("Vertical OffsetPolygon failed or too few vertices.");
									}
									else
									{
										Log($"Generating Vertical Rebar Sets for {list2.Count} edges.");
										double num15 = item6.BendLength.UkxndTOb2wG();
										int count = list2.Count;
										for (int num16 = 0; num16 < count; num16++)
										{
											(double, double) tuple = list2[num16];
											(double, double) tuple2 = list2[(num16 + 1) % count];
											double num17 = tuple2.Item1 - tuple.Item1;
											double num18 = tuple2.Item2 - tuple.Item2;
											double num19 = Math.Sqrt(num17 * num17 + num18 * num18);
											double arrayLength = num19.UkxndTOb2wG();
											if (num19 >= 1.0)
											{
												XYZ xYZ = RgUsOF6qWNm(tuple.Item1, tuple.Item2, num11);
												XYZ xYZ2 = RgUsOF6qWNm(tuple.Item1, tuple.Item2, num8);
												XYZ xYZ3 = (RgUsOF6qWNm(tuple2.Item1, tuple2.Item2, num8) - xYZ2).Normalize();
												double value = xYZ3.DotProduct(SelectedFoundation.DirectionX);
												double value2 = xYZ3.DotProduct(SelectedFoundation.DirectionY);
												string text = ((!(Math.Abs(value) > Math.Abs(value2))) ? "Y" : "X");
												string direction = item6.Direction;
												if (string.IsNullOrEmpty(direction) || !(direction != "All") || !(direction != text))
												{
													XYZ xYZ4 = XYZ.BasisZ.CrossProduct(xYZ3).Normalize();
													if (bool_42)
													{
														xYZ4 = -xYZ4;
													}
													_ = xYZ2 + xYZ4 * 0.1;
													if (!item6.BendEnabled && item6.BendLength > 0.0)
													{
														item6.BendEnabled = true;
													}
													double bendLength = item6.BendLength;
													double num20 = YtUsO707DuQ(item6.Diameter);
													double num21 = bendLength;
													if (!(bendLength <= 0.0))
													{
														num21 = bendLength - 0.5 * num20;
														if (num21 < 0.0)
														{
															num21 = 0.0;
														}
													}
													num15 = num21.UkxndTOb2wG();
													if (!(num15 >= 0.05))
													{
														num15 = 0.5;
													}
													List<Curve> list3 = new List<Curve>();
													if (!(item6.ShapeType == "Hat"))
													{
														if (!item6.BendEnabled)
														{
															list3.Add(Line.CreateBound(xYZ2, xYZ));
														}
														else
														{
															XYZ endpoint = xYZ2 + xYZ4 * num15;
															XYZ endpoint2 = xYZ + xYZ4 * num15;
															list3.Add(Line.CreateBound(endpoint, xYZ2));
															list3.Add(Line.CreateBound(xYZ2, xYZ));
															list3.Add(Line.CreateBound(xYZ, endpoint2));
														}
													}
													else
													{
														double num22 = 200.0.UkxndTOb2wG();
														double num23 = num15;
														XYZ xYZ5 = xYZ2;
														XYZ xYZ6 = xYZ;
														XYZ xYZ7 = xYZ2 + xYZ4 * num22;
														XYZ xYZ8 = xYZ + xYZ4 * num22;
														XYZ endpoint3 = xYZ6 - xYZ4 * num23;
														XYZ endpoint4 = xYZ8 + xYZ4 * num23;
														list3.Add(Line.CreateBound(endpoint3, xYZ6));
														list3.Add(Line.CreateBound(xYZ6, xYZ5));
														list3.Add(Line.CreateBound(xYZ5, xYZ7));
														list3.Add(Line.CreateBound(xYZ7, xYZ8));
														list3.Add(Line.CreateBound(xYZ8, endpoint4));
													}
													XYZ norm = xYZ3;
													try
													{
														Rebar rebar = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element, norm, list3, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
														if (rebar != null)
														{
															RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
															double spacing = item6.Spacing.UkxndTOb2wG();
															shapeDrivenAccessor.SetLayoutAsMaximumSpacing(spacing, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: false);
															BFfsqxfWJEd(rebar, FoundationRebarLayer.SideVertical);
															num++;
														}
													}
													catch (Exception ex)
													{
														Log($"Failed to create vertical bar set for edge {num16}: {ex.Message}");
													}
												}
											}
										}
									}
								}
								else
								{
									double num24 = ((SideVerticalRebarList != null && SideVerticalRebarList.Any((FoundationRebarSetting s) => s.IsEnabled)) ? YtUsO707DuQ(SideVerticalRebarList.FirstOrDefault((FoundationRebarSetting s) => s.IsEnabled)?.Diameter) : 0.0);
									double num25 = YtUsO707DuQ(item6.Diameter) / 2.0;
									double num26 = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide + num24 + num25;
									List<(double, List<(double, double)>)> list4 = new List<(double, List<(double, double)>)>();
									if (!bool_42)
									{
										if (!SelectedFoundation.HasSlopedChamferBottom)
										{
											double num27 = num8;
											double num28 = num11;
											double num29 = num27 - num28;
											int num30 = ((item6.WingQuantity <= 0) ? item6.Quantity : item6.WingQuantity);
											if (num30 <= 0 && item6.Spacing > 0.0 && num29 > 0.0)
											{
												num30 = (int)(num29 / item6.Spacing.UkxndTOb2wG());
											}
											if (num30 > 0 && num29 > 0.0)
											{
												List<(double, double)> list5 = list_7 ?? SelectedFoundation.BoundaryVertices;
												if (list5 != null && list5.Count >= 3)
												{
													double num31 = num29 / (double)(num30 + 1);
													for (int num32 = 1; num32 <= num30; num32++)
													{
														double item = num27 - (double)num32 * num31;
														list4.Add((item, list5));
													}
												}
											}
										}
										else
										{
											double num33 = num8;
											double num34 = SelectedFoundation.TopPoint.Z - (SelectedFoundation.WingThickness - ((FoundationSlabModel)J7ysEe0VCUH).CoverTop).UkxndTOb2wG();
											if (!(num34 >= num11))
											{
												num34 = num11;
											}
											double num35 = num33 - num34;
											int num36 = ((item6.WingQuantity <= 0) ? item6.Quantity : item6.WingQuantity);
											if (num36 <= 0 && item6.Spacing > 0.0 && num35 > 0.0)
											{
												num36 = (int)(num35 / item6.Spacing.UkxndTOb2wG());
											}
											if (num36 > 0 && num35 > 0.0 && SelectedFoundation.BoundaryVertices != null && SelectedFoundation.BoundaryVertices.Count >= 3)
											{
												double num37 = num35 / (double)(num36 + 1);
												for (int num38 = 1; num38 <= num36; num38++)
												{
													double item2 = num33 - (double)num38 * num37;
													list4.Add((item2, SelectedFoundation.BoundaryVertices));
												}
											}
										}
									}
									else
									{
										double num39 = num8;
										double num40 = num11;
										double num41 = num39 - num40;
										int num42 = ((item6.WingQuantity <= 0) ? item6.Quantity : item6.WingQuantity);
										if (num42 <= 0 && item6.Spacing > 0.0 && num41 > 0.0)
										{
											num42 = (int)(num41 / item6.Spacing.UkxndTOb2wG());
										}
										if (num42 > 0 && num41 > 0.0 && list_7 != null && list_7.Count >= 3)
										{
											double num43 = num41 / (double)(num42 + 1);
											for (int num44 = 1; num44 <= num42; num44++)
											{
												double item3 = num39 - (double)num44 * num43;
												list4.Add((item3, list_7));
											}
										}
									}
									Log($"SideHorizontal: Total loops to create = {list4.Count}");
									for (int num45 = 0; num45 < list4.Count; num45++)
									{
										(double, List<(double, double)>) tuple3 = list4[num45];
										double item4 = tuple3.Item1;
										List<(double, double)> item5 = tuple3.Item2;
										List<(double, double)> list6 = huUsOAOurKk(item5, (!bool_42) ? num26 : (0.0 - num26));
										if (list6 != null && list6.Count >= 3)
										{
											List<Curve> list7 = new List<Curve>();
											for (int num46 = 0; num46 < list6.Count; num46++)
											{
												(double, double) tuple4 = list6[num46];
												(double, double) tuple5 = list6[(num46 + 1) % list6.Count];
												if (Math.Sqrt(Math.Pow(tuple5.Item1 - tuple4.Item1, 2.0) + Math.Pow(tuple5.Item2 - tuple4.Item2, 2.0)) >= 1.0)
												{
													XYZ endpoint5 = RgUsOF6qWNm(tuple4.Item1, tuple4.Item2, item4);
													XYZ endpoint6 = RgUsOF6qWNm(tuple5.Item1, tuple5.Item2, item4);
													try
													{
														list7.Add(Line.CreateBound(endpoint5, endpoint6));
													}
													catch
													{
													}
												}
											}
											if (list7.Count >= 3)
											{
												try
												{
													XYZ basisZ = XYZ.BasisZ;
													Rebar rebar2 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.StirrupTie, rebarBarType, null, null, element, basisZ, list7, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
													if (rebar2 != null)
													{
														BFfsqxfWJEd(rebar2, FoundationRebarLayer.SideHorizontal);
														num++;
													}
												}
												catch (Exception ex2)
												{
													Log($"Error creating Side Loop at Z={item4:F3}: {ex2.Message}");
												}
											}
										}
									}
								}
							}
							else
							{
								Log("BarType '" + item6.Diameter + "' not found.");
							}
						}
						catch (Exception)
						{
						}
					}
				}
				return num;
			}
			return 0;
		}
		return 0;
	}

	private List<(double, double)> tpAsOkBEMno(List<(double, double)> list_7)
	{
		if (list_7 == null || list_7.Count < 3)
		{
			return list_7;
		}
		List<(double, double)> list = new List<(double, double)>();
		for (int i = 0; i < list_7.Count; i++)
		{
			(double, double) item = list_7[i];
			if (list.Count != 0)
			{
				if (!(Math.Sqrt(Math.Pow(item.Item1 - list.Last().Item1, 2.0) + Math.Pow(item.Item2 - list.Last().Item2, 2.0)) <= 1.0))
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(item);
			}
		}
		if (list.Count > 2 && Math.Sqrt(Math.Pow(list[0].Item1 - list.Last().Item1, 2.0) + Math.Pow(list[0].Item2 - list.Last().Item2, 2.0)) <= 1.0)
		{
			list.RemoveAt(list.Count - 1);
		}
		if (list.Count >= 3)
		{
			List<(double, double)> list2 = new List<(double, double)>();
			for (int j = 0; j < list.Count; j++)
			{
				(double, double) tuple = list[(j + list.Count - 1) % list.Count];
				(double, double) item2 = list[j];
				(double, double) tuple2 = list[(j + 1) % list.Count];
				double num = item2.Item1 - tuple.Item1;
				double num2 = item2.Item2 - tuple.Item2;
				double num3 = Math.Sqrt(num * num + num2 * num2);
				double num4 = tuple2.Item1 - item2.Item1;
				double num5 = tuple2.Item2 - item2.Item2;
				double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
				if (!(num3 >= 0.1) || !(num6 >= 0.1))
				{
					list2.Add(item2);
				}
				else if (!(Math.Abs(num * num5 - num2 * num4) / (num3 * num6) < 0.01))
				{
					list2.Add(item2);
				}
			}
			return list2;
		}
		return list;
	}

	private List<(double, double)> huUsOAOurKk(List<(double, double)> list_7, double double_16)
	{
		if (list_7 == null || list_7.Count < 3)
		{
			return null;
		}
		List<(double, double)> list = tpAsOkBEMno(list_7);
		if (list.Count >= 3)
		{
			double num = 0.0;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				(double, double) tuple = list[i];
				(double, double) tuple2 = list[(i + 1) % count];
				num += tuple.Item1 * tuple2.Item2 - tuple2.Item1 * tuple.Item2;
			}
			num *= 0.5;
			List<(double, double)> list2 = new List<(double, double)>(list);
			if (!(num >= 0.0))
			{
				list2.Reverse();
			}
			List<(double, double)> list3 = new List<(double, double)>();
			List<(double, double)> list4 = new List<(double, double)>();
			for (int j = 0; j < count; j++)
			{
				(double, double) tuple3 = list2[j];
				(double, double) tuple4 = list2[(j + 1) % count];
				double num2 = tuple4.Item1 - tuple3.Item1;
				double num3 = tuple4.Item2 - tuple3.Item2;
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				if (num4 >= 1E-06)
				{
					list4.Add(((0.0 - num3) / num4, num2 / num4));
				}
				else
				{
					list4.Add((0.0, 0.0));
				}
			}
			if (list4.Count == count)
			{
				for (int k = 0; k < count; k++)
				{
					int index = (k + count - 1) % count;
					(double, double) tuple5 = list2[k];
					double num5 = list4[index].Item1 * list4[k].Item2 - list4[index].Item2 * list4[k].Item1;
					double num6 = double_16 * list4[k].Item2 - double_16 * list4[index].Item2;
					double num7 = list4[index].Item1 * double_16 - list4[k].Item1 * double_16;
					if (Math.Abs(num5) >= 1E-06)
					{
						list3.Add((tuple5.Item1 + num6 / num5, tuple5.Item2 + num7 / num5));
					}
					else
					{
						list3.Add((tuple5.Item1 + list4[k].Item1 * double_16, tuple5.Item2 + list4[k].Item2 * double_16));
					}
				}
				return list3;
			}
			return null;
		}
		return null;
	}

	private XYZ RgUsOF6qWNm(double double_16, double double_17, double double_18)
	{
		if (SelectedFoundation == null)
		{
			return new XYZ(double_16, double_17, double_18);
		}
		XYZ basePoint = SelectedFoundation.BasePoint;
		if (SelectedFoundation.DirectionX == null)
		{
			_ = XYZ.BasisX;
		}
		if (SelectedFoundation.DirectionY == null)
		{
			_ = XYZ.BasisY;
		}
		double num = double_16.UkxndTOb2wG();
		double num2 = double_17.UkxndTOb2wG();
		XYZ xYZ = basePoint + num * XYZ.BasisX + num2 * XYZ.BasisY;
		return new XYZ(xYZ.X, xYZ.Y, double_18);
	}

	private void ExecuteApply(object parameter)
	{
		if (Oa6sEiJ3vmY == null || auXsECPNfJZ == null)
		{
			mZ5sOdg4I8r(null);
			return;
		}
		auXsECPNfJZ.pYdH7eG91JX((UIApplication uiapplication_0) =>
		{
			mZ5sOdg4I8r(uiapplication_0);
		});
		Oa6sEiJ3vmY.Raise();
	}

	internal (int, int, List<long>, List<string>) iyTsOY8Ly6U(Document document_1, IList<(FoundationItemModel, FoundationGroupModel)>? explicitTargets = null, bool bool_41 = false)
	{
		return bMpsOpEW86T(null, document_1, explicitTargets, bool_41, bool_42: true);
	}

	private void mZ5sOdg4I8r(UIApplication uiapplication_0)
	{
		bMpsOpEW86T(uiapplication_0, null, null, bool_41: true, bool_42: false);
	}

	private (int, int, List<long>, List<string>) bMpsOpEW86T(UIApplication? uiapplication_0, Document? document_1, IList<(FoundationItemModel, FoundationGroupModel)>? explicitTargets, bool bool_41, bool bool_42)
	{
		List<long> list = new List<long>();
		List<string> list2 = new List<string>();
		if (document_1 == null)
		{
			if (uiapplication_0?.ActiveUIDocument?.Document != null)
			{
				QsjsELA8JSh = uiapplication_0.ActiveUIDocument.Document;
			}
		}
		else
		{
			QsjsELA8JSh = document_1;
		}
		if (QsjsELA8JSh != null)
		{
			List<(FoundationItemModel, FoundationGroupModel)> list3;
			if (explicitTargets == null)
			{
				list3 = qbhsOl3BCtV();
			}
			else
			{
				list3 = new List<(FoundationItemModel, FoundationGroupModel)>();
				foreach (var Oy33XDN142R in explicitTargets)
				{
					if (Oy33XDN142R.Item1 == null)
					{
						continue;
					}
					object obj = Oy33XDN142R.Item2;
					if (obj == null)
					{
						object j7ysEe0VCUH = J7ysEe0VCUH;
						if (j7ysEe0VCUH != null)
						{
							ObservableCollection<FoundationGroupModel> foundationGroups = ((FoundationSlabModel)j7ysEe0VCUH).FoundationGroups;
							if (foundationGroups != null)
							{
								obj = foundationGroups.FirstOrDefault((FoundationGroupModel g) => g.Foundations != null && g.Foundations.Contains(Oy33XDN142R.Item1));
								if (obj != null)
								{
									goto IL_0851;
								}
							}
							else
							{
								obj = null;
							}
						}
						else
						{
							obj = null;
						}
						obj = SelectedGroup;
					}
					goto IL_0851;
					IL_0851:
					FoundationGroupModel item = (FoundationGroupModel)obj;
					list3.Add((Oy33XDN142R.Item1, item));
				}
			}
			if (list3.Count != 0)
			{
				FoundationTreeItem selectedRow = SelectedRow;
				FoundationItemModel selectedFoundation = SelectedFoundation;
				FoundationGroupModel selectedGroup = SelectedGroup;
				try
				{
					if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
					{
						ConfigFolderPath = FoundationSlabConfigStorage.RR8ij4GSjuL();
					}
					ex1sEqLfO8E = true;
					int num = 0;
					int num2 = 0;
					using (Transaction transaction = (QsjsELA8JSh.IsModifiable ? null : new Transaction(QsjsELA8JSh, "Tạo thép móng bè")))
					{
						transaction?.Start();
						List<Element> GLe3XvaqZeI = new List<Element>();
						HashSet<long> g0D3XbfFIMM = new HashSet<long>();
						foreach (var item3 in list3)
						{
							seXsalCUy6q(item3.Item1?.FoundationElement);
							seXsalCUy6q(item3.Item1?.CompositeInnerFoundation?.FoundationElement);
						}
						SkcsOM6mJjW(QsjsELA8JSh, GLe3XvaqZeI);
						HashSet<long> hashSet = new HashSet<long>();
						foreach (Element item4 in GLe3XvaqZeI)
						{
							IList<Rebar> list4 = RebarHostData.GetRebarHostData(item4)?.GetRebarsInHost();
							if (list4 == null)
							{
								continue;
							}
							foreach (Rebar item5 in list4)
							{
								hashSet.Add(item5.Id.bqynAg4Pog4());
							}
						}
						foreach (var (foundationItemModel, foundationGroupModel2) in list3)
						{
							if (foundationItemModel == null || foundationItemModel.FoundationElement == null)
							{
								continue;
							}
							if (foundationGroupModel2 != null)
							{
								dSss1sqPaVL(foundationGroupModel2);
							}
							if (SelectedFoundation != foundationItemModel)
							{
								SelectedFoundation = foundationItemModel;
							}
							int num3 = 0;
							if (!foundationItemModel.IsMongCoc)
							{
								num3 += EuisOt4cEBT(TopRebarList, FoundationRebarLayer.Top);
								num3 += EuisOt4cEBT(BottomRebarList, FoundationRebarLayer.Bottom);
								num3 += LE0sOzGFm4D();
								num3 += iSnsOoQnDQe(SideHorizontalRebarList, bool_41: false);
								num3 += iSnsOoQnDQe(SideVerticalRebarList, bool_41: true);
								num3 += Ihesqcyljc6();
								num3 += SDZsqZfFmXC();
							}
							else
							{
								num3 += zF7sqvuJdZX(foundationItemModel);
							}
							if (foundationItemModel.HasCompositeCoreStep || foundationItemModel.CompositeInnerFoundation != null)
							{
								num3 += qc6sqGkAHlH(foundationItemModel);
								double value = ((foundationItemModel.CompositeInnerFoundation == null) ? foundationItemModel.BasePoint.Z : foundationItemModel.CompositeInnerFoundation.TopPoint.Z) + ((FoundationSlabModel)J7ysEe0VCUH).CoverSide.UkxndTOb2wG();
								double value2 = foundationItemModel.TopPoint.Z - ((FoundationSlabModel)J7ysEe0VCUH).CoverTop.UkxndTOb2wG();
								List<(double, double)> list5 = foundationItemModel.CompositeInnerBoundaryVertices ?? foundationItemModel.BoundaryHoles?.FirstOrDefault();
								if (list5 != null && list5.Count >= 3)
								{
									num3 += iSnsOoQnDQe(SideHorizontalRebarList, bool_41: false, list5, value, value2, bool_42: true);
									num3 += iSnsOoQnDQe(SideVerticalRebarList, bool_41: true, list5, value, value2, bool_42: true);
								}
							}
							if (IsCoreToolMode && foundationItemModel.HasCoreUpstand && foundationGroupModel2 != null && foundationGroupModel2.CoreRebarSettings?.IsEnabled == true)
							{
								num3 += jdEsqhtwmd4(foundationItemModel, foundationGroupModel2);
							}
							if (num3 <= 0)
							{
								if (bool_42)
								{
									list2.Add("Khong tao duoc thanh thep nao cho mong " + foundationItemModel.Mark + ".");
								}
							}
							else
							{
								num2++;
							}
							num += num3;
							if (bool_41)
							{
								dlIs7r3Xcdc(foundationItemModel);
							}
						}
						HashSet<long> hashSet2 = new HashSet<long>();
						foreach (Element item6 in GLe3XvaqZeI)
						{
							IList<Rebar> list6 = RebarHostData.GetRebarHostData(item6)?.GetRebarsInHost();
							if (list6 == null)
							{
								continue;
							}
							foreach (Rebar item7 in list6)
							{
								long item2 = item7.Id.bqynAg4Pog4();
								if (!hashSet.Contains(item2) && hashSet2.Add(item2))
								{
									list.Add(item2);
								}
							}
						}
						transaction?.Commit();
						void seXsalCUy6q(Element? element_0)
						{
							if (element_0 != null && element_0.Id != ElementId.InvalidElementId && g0D3XbfFIMM.Add(element_0.Id.bqynAg4Pog4()))
							{
								GLe3XvaqZeI.Add(element_0);
							}
						}
					}
					if (selectedGroup != null)
					{
						O9IsEySFUpH = selectedGroup;
						dSss1sqPaVL(selectedGroup);
						bcAs7yg93VU(selectedGroup.CoreRebarSettings);
						OnPropertyChanged("SelectedGroup");
						OnPropertyChanged("CoreRebarSettings");
					}
					if (selectedFoundation != null)
					{
						SelectedFoundation = selectedFoundation;
					}
					if (selectedRow != null)
					{
						SelectedRow = selectedRow;
					}
					ex1sEqLfO8E = false;
					KNMsOVaSSrG();
					k8JsOvnBgVM();
					if (bool_42)
					{
						if (num == 0 && list2.Count == 0)
						{
							list2.Add("Khong co thanh thep nao duoc tao. Vui long kiem tra lai thiet lap.");
						}
					}
					else if (num <= 0)
					{
						System.Windows.MessageBox.Show("Không có thanh thép nào được tạo. Vui lòng kiểm tra lại thiết lập.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}
					else
					{
						System.Windows.MessageBox.Show($"Đã tạo thành công {num} thanh thép cho {num2} móng!", Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
					return (num, num2, list, list2);
				}
				catch (Exception ex)
				{
					if (!bool_42)
					{
						System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
					}
					else
					{
						list2.Add("Loi tao thep 3D mong: " + ex.Message);
					}
					return (0, 0, list, list2);
				}
				finally
				{
					if (ex1sEqLfO8E)
					{
						if (selectedGroup != null)
						{
							O9IsEySFUpH = selectedGroup;
							dSss1sqPaVL(selectedGroup);
							bcAs7yg93VU(selectedGroup.CoreRebarSettings);
							OnPropertyChanged("SelectedGroup");
							OnPropertyChanged("CoreRebarSettings");
						}
						if (selectedFoundation != null)
						{
							SelectedFoundation = selectedFoundation;
						}
						if (selectedRow != null)
						{
							SelectedRow = selectedRow;
						}
						ex1sEqLfO8E = false;
						KNMsOVaSSrG();
					}
				}
			}
			if (!bool_42)
			{
				System.Windows.MessageBox.Show("Chưa tích chọn móng nào để vẽ thép 3D! Vui lòng tích chọn ít nhất một móng.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				list2.Add("Chua tich chon mong nao de ve thep 3D.");
			}
			return (0, 0, list, list2);
		}
		if (bool_42)
		{
			list2.Add("Khong tim thay Document Revit dang mo.");
		}
		return (0, 0, list, list2);
	}

	private int EuisOt4cEBT(ObservableCollection<FoundationRebarSetting> observableCollection_18, FoundationRebarLayer foundationRebarLayer_0, double double_16 = 0.0, List<(double, double)> list_7 = null)
	{
		int num = 0;
		Element element = SelectedFoundation?.FoundationElement;
		if (element != null)
		{
			List<(double, double)> list = SelectedFoundation.BoundaryVertices;
			if (list == null || list.Count < 3)
			{
				list = new List<(double, double)>
				{
					(0.0, 0.0),
					(SelectedFoundation.Length, 0.0),
					(SelectedFoundation.Length, SelectedFoundation.Width),
					(0.0, SelectedFoundation.Width)
				};
			}
			FoundationRebarSetting foundationRebarSetting2 = observableCollection_18.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
			FoundationRebarSetting foundationRebarSetting3 = observableCollection_18.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
			double num2 = YtUsO707DuQ(foundationRebarSetting2?.Diameter);
			double num3 = YtUsO707DuQ(foundationRebarSetting3?.Diameter);
			{
				foreach (FoundationRebarSetting item in observableCollection_18)
				{
					if (!item.IsEnabled)
					{
						continue;
					}
					if (foundationRebarLayer_0 != FoundationRebarLayer.Bottom || !SelectedFoundation.HasSlopedChamferBottom)
					{
						try
						{
							bool flag = item.Direction == "X";
							double num4 = YtUsO707DuQ(item.Diameter);
							bool isTopSwap = SelectedFoundation.IsTopSwap;
							bool isBottomSwap = SelectedFoundation.IsBottomSwap;
							double double_17;
							if (foundationRebarLayer_0 != FoundationRebarLayer.Top)
							{
								if (isBottomSwap)
								{
									double_17 = ((!flag) ? (SelectedFoundation.BasePoint.Z + (((FoundationSlabModel)J7ysEe0VCUH).CoverBottom + num4 / 2.0).UkxndTOb2wG()) : (SelectedFoundation.BasePoint.Z + (((FoundationSlabModel)J7ysEe0VCUH).CoverBottom + num3 + num4 / 2.0).UkxndTOb2wG()));
								}
								else
								{
									double_17 = (flag ? (SelectedFoundation.BasePoint.Z + (((FoundationSlabModel)J7ysEe0VCUH).CoverBottom + num4 / 2.0).UkxndTOb2wG()) : (SelectedFoundation.BasePoint.Z + (((FoundationSlabModel)J7ysEe0VCUH).CoverBottom + num2 + num4 / 2.0).UkxndTOb2wG()));
								}
							}
							else if (isTopSwap)
							{
								double_17 = ((!flag) ? (SelectedFoundation.TopPoint.Z - (((FoundationSlabModel)J7ysEe0VCUH).CoverTop + num4 / 2.0).UkxndTOb2wG()) : (SelectedFoundation.TopPoint.Z - (((FoundationSlabModel)J7ysEe0VCUH).CoverTop + num3 + num4 / 2.0).UkxndTOb2wG()));
							}
							else
							{
								double_17 = (flag ? (SelectedFoundation.TopPoint.Z - (((FoundationSlabModel)J7ysEe0VCUH).CoverTop + num4 / 2.0).UkxndTOb2wG()) : (SelectedFoundation.TopPoint.Z - (((FoundationSlabModel)J7ysEe0VCUH).CoverTop + num2 + num4 / 2.0).UkxndTOb2wG()));
							}
							List<List<(double, double)>> list_8;
							if (foundationRebarLayer_0 == FoundationRebarLayer.Bottom)
							{
								list_8 = null;
							}
							else if (SelectedFoundation.BoundaryHoles != null && SelectedFoundation.BoundaryHoles.Count > 0)
							{
								list_8 = SelectedFoundation.BoundaryHoles;
							}
							else if (SelectedFoundation.HasCompositeCoreStep && SelectedFoundation.CompositeInnerBoundaryVertices != null && SelectedFoundation.CompositeInnerBoundaryVertices.Count >= 3)
							{
								list_8 = new List<List<(double, double)>> { SelectedFoundation.CompositeInnerBoundaryVertices };
							}
							else
							{
								list_8 = ((SelectedFoundation.HasCoreUpstand && SelectedFoundation.CoreBoundaryVertices != null && SelectedFoundation.CoreBoundaryVertices.Count >= 3) ? new List<List<(double, double)>> { SelectedFoundation.CoreBoundaryVertices } : null);
							}
							double double_18;
							if (double_16 <= 0.0)
							{
								double_18 = ((foundationRebarLayer_0 != FoundationRebarLayer.Top || list_7 == null) ? 0.0 : (SelectedGroup?.CoreRebarSettings?.ASbnynoloYc(num4) ?? (40.0 * num4)));
							}
							else
							{
								double_18 = double_16 * num4;
							}
							num += qvlsqsTMSit(item, foundationRebarLayer_0, element, list, double_17, num2, list_7, list_8, double_18);
						}
						catch (Exception)
						{
						}
					}
					else
					{
						num += fDYsqQnPV6Z(item, element, list);
					}
				}
				return num;
			}
		}
		return 0;
	}

	private int LE0sOzGFm4D()
	{
		int num = 0;
		Element element = SelectedFoundation?.FoundationElement;
		if (element != null)
		{
			double num2 = 0.0;
			foreach (FoundationRebarSetting bottomRebar in BottomRebarList)
			{
				if (bottomRebar.IsEnabled)
				{
					num2 += YtUsO707DuQ(bottomRebar.Diameter);
				}
			}
			double num3 = SelectedFoundation.BasePoint.Z + (((FoundationSlabModel)J7ysEe0VCUH).CoverBottom + num2).UkxndTOb2wG();
			XYZ xYZ = SelectedFoundation.DirectionX ?? XYZ.BasisX;
			XYZ xYZ2 = SelectedFoundation.DirectionY ?? XYZ.BasisY;
			List<(double, double)> list = SelectedFoundation.BoundaryVertices;
			if (list == null || list.Count < 3)
			{
				list = new List<(double, double)>
				{
					(0.0, 0.0),
					(SelectedFoundation.Length, 0.0),
					(SelectedFoundation.Length, SelectedFoundation.Width),
					(0.0, SelectedFoundation.Width)
				};
			}
			double num4 = double.MaxValue;
			double num5 = double.MinValue;
			double num6 = double.MaxValue;
			double num7 = double.MinValue;
			foreach (var item3 in list)
			{
				double num8 = item3.Item1 * xYZ.X + item3.Item2 * xYZ.Y;
				double num9 = item3.Item1 * xYZ2.X + item3.Item2 * xYZ2.Y;
				if (!(num8 >= num4))
				{
					num4 = num8;
				}
				if (!(num8 <= num5))
				{
					num5 = num8;
				}
				if (!(num9 >= num6))
				{
					num6 = num9;
				}
				if (num9 > num7)
				{
					num7 = num9;
				}
			}
			double num10 = (num4 + num5) / 2.0;
			double num11 = (num6 + num7) / 2.0;
			{
				foreach (FoundationReinforceZone bottomReinforce in BottomReinforceList)
				{
					if (!bottomReinforce.IsEnabled)
					{
						continue;
					}
					double zoneLength = bottomReinforce.ZoneLength;
					double zoneWidth = bottomReinforce.ZoneWidth;
					double num12 = num10 - zoneLength / 2.0;
					double num13 = num10 + zoneLength / 2.0;
					double num14 = num11 - zoneWidth / 2.0;
					double num15 = num11 + zoneWidth / 2.0;
					Log($"Reinforce Zone {bottomReinforce.ZoneName}: L={zoneLength:F0}, W={zoneWidth:F0}, CenterU={num10:F0}, CenterV={num11:F0}");
					Log($"UV Corners: ({num12:F0}, {num14:F0}) to ({num13:F0}, {num15:F0})");
					List<(double, double)> list2 = new List<(double, double)>
					{
						(num12, num14),
						(num13, num14),
						(num13, num15),
						(num12, num15)
					};
					List<(double, double)> list3 = new List<(double, double)>();
					foreach (var item4 in list2)
					{
						double item = item4.Item1 * xYZ.X + item4.Item2 * xYZ2.X;
						double item2 = item4.Item1 * xYZ.Y + item4.Item2 * xYZ2.Y;
						list3.Add((item, item2));
					}
					Log("Zone Polygon Relative Vertices: " + string.Join(", ", list3.Select(((double X, double Y) p) => $"({p.X:F0}, {p.Y:F0})")));
					if (bottomReinforce.IsXEnabled)
					{
						FoundationRebarSetting jt3YOJnfIaibehPx7HOP_ = new FoundationRebarSetting
						{
							Direction = "X",
							Diameter = bottomReinforce.DiameterX,
							Spacing = bottomReinforce.Spacing,
							Quantity = 0,
							BendEnabled = false
						};
						double num16 = YtUsO707DuQ(bottomReinforce.DiameterX);
						double double_ = num3 + (num16 / 2.0).UkxndTOb2wG();
						Log($"Creating Reinforce X: Dia={bottomReinforce.DiameterX}, Spacing={bottomReinforce.Spacing}");
						num += qvlsqsTMSit(jt3YOJnfIaibehPx7HOP_, FoundationRebarLayer.BottomReinforce, element, list3, double_, num16, list);
					}
					if (bottomReinforce.IsYEnabled)
					{
						FoundationRebarSetting foundationRebarSetting_2 = new FoundationRebarSetting
						{
							Direction = "Y",
							Diameter = bottomReinforce.DiameterY,
							Spacing = bottomReinforce.Spacing,
							Quantity = 0,
							BendEnabled = false
						};
						double num17 = YtUsO707DuQ(bottomReinforce.DiameterY);
						double num18 = YtUsO707DuQ(bottomReinforce.DiameterX);
						double double_2 = num3 + (num18 + num17 / 2.0).UkxndTOb2wG();
						num += qvlsqsTMSit(foundationRebarSetting_2, FoundationRebarLayer.BottomReinforce, element, list3, double_2, num17, list);
					}
				}
				return num;
			}
		}
		return 0;
	}

	private XYZ mgwsqVYAqgg(XYZ xyz_0, double double_16, double double_17, double double_18)
	{
		if (SelectedFoundation == null || !SelectedFoundation.HasCustomDirection)
		{
			return new XYZ(xyz_0.X + double_16.UkxndTOb2wG(), xyz_0.Y + double_17.UkxndTOb2wG(), double_18);
		}
		XYZ directionX = SelectedFoundation.DirectionX;
		XYZ directionY = SelectedFoundation.DirectionY;
		double num = double_16.UkxndTOb2wG();
		double num2 = double_17.UkxndTOb2wG();
		return new XYZ(xyz_0.X + num * directionX.X + num2 * directionY.X, xyz_0.Y + num * directionX.Y + num2 * directionY.Y, double_18);
	}

	private XYZ V5msqnj13ju(bool bool_41)
	{
		if (bool_41)
		{
			return XYZ.BasisY;
		}
		return XYZ.BasisX;
	}

	private int qvlsqsTMSit(FoundationRebarSetting foundationRebarSetting_0, FoundationRebarLayer foundationRebarLayer_0, Element element_0, List<(double, double)> list_7, double double_16, double double_17, List<(double, double)> list_8 = null, List<List<(double, double)>> list_9 = null, double double_18 = 0.0)
	{
		Log($"--- START CreatePolygonRebars: Layer={foundationRebarLayer_0}, Dir={foundationRebarSetting_0.Direction} ---");
		int num = 0;
		RebarBarType rebarBarType = d80sqNpQsgZ(foundationRebarSetting_0.Diameter);
		if (rebarBarType != null)
		{
			bool flag = foundationRebarSetting_0.Direction == "X";
			double num2 = YtUsO707DuQ(foundationRebarSetting_0.Diameter);
			double war3X62RX5a = num2 / 2.0;
			double num3 = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide + war3X62RX5a;
			if (foundationRebarLayer_0 == FoundationRebarLayer.BottomReinforce)
			{
				num3 = 0.0;
			}
			XYZ basePoint = SelectedFoundation.BasePoint;
			XYZ cJZ3XheEkM0 = SelectedFoundation.DirectionX ?? XYZ.BasisX;
			XYZ q2e3Xw6eiR8 = SelectedFoundation.DirectionY ?? XYZ.BasisY;
			Log($"Global BasePoint: {basePoint}");
			Log($"DirectionX: {cJZ3XheEkM0}");
			Log($"DirectionY: {q2e3Xw6eiR8}");
			List<(double, double)> list = list_7;
			List<(double, double)> list2 = list_8;
			List<List<(double, double)>> list3 = list_9;
			if (!SelectedFoundation.HasCustomDirection)
			{
				list = tpAsOkBEMno(list_7);
				if (list_8 != null)
				{
					list2 = tpAsOkBEMno(list_8);
				}
				if (list_9 != null)
				{
					list3 = list_9.Select(tpAsOkBEMno).ToList();
				}
			}
			else
			{
				Log("Applying Custom Direction Transform...");
				Func<(double, double), (double, double)> spy3XXpsANl = ((double X, double Y) p) =>
				{
					XYZ xYZ = new XYZ(p.X, p.Y, 0.0);
					double item7 = xYZ.DotProduct(cJZ3XheEkM0);
					double item8 = xYZ.DotProduct(q2e3Xw6eiR8);
					return (item7, item8);
				};
				list = list_7.Select(spy3XXpsANl).ToList();
				if (list_8 != null)
				{
					list2 = list_8.Select(spy3XXpsANl).ToList();
				}
				if (list_9 != null)
				{
					list3 = list_9.Select((List<(double X, double Y)> h) => h.Select(spy3XXpsANl).ToList()).ToList();
				}
				list = tpAsOkBEMno(list);
				if (list2 != null)
				{
					list2 = tpAsOkBEMno(list2);
				}
				if (list3 != null)
				{
					list3 = list3.Select(tpAsOkBEMno).ToList();
				}
				Log("Transformed Polygon Vertices (First 3): " + string.Join(", ", list.Take(3).Select(((double X, double Y) v) => $"({v.X:F1}, {v.Y:F1})")));
			}
			List<(double, double)> list4 = huUsOAOurKk(list, num3);
			List<(double, double)> list5 = ((list2 == null) ? null : huUsOAOurKk(list2, ((FoundationSlabModel)J7ysEe0VCUH).CoverSide + war3X62RX5a));
			List<List<(double, double)>> list6 = list3?.Select((List<(double X, double Y)> h) => huUsOAOurKk(h, 0.0 - (((FoundationSlabModel)J7ysEe0VCUH).CoverSide + war3X62RX5a)) ?? h).ToList();
			if (list4 == null || list4.Count < 3)
			{
				Log("Offset Algorithm failed or polygon too small after cover application.");
				Log("Fallback to scalar offset logic.");
				list4 = list;
				list5 = list2;
				list6 = list3;
			}
			if (!flag)
			{
				(double, double) tuple = gl3sO4SMNBw(list4);
				double item = tuple.Item1;
				double item2 = tuple.Item2;
				double num4 = item + 1.0;
				double num5 = item2 - 1.0 - num4;
				if (!(num5 > 0.0))
				{
					return 0;
				}
				int num6 = (int)Math.Floor(num5 / foundationRebarSetting_0.Spacing) + 1;
				if (num6 < 2)
				{
					num6 = 2;
				}
				double num7 = num5 / (double)(num6 - 1);
				List<(double, double, double, bool, bool)> list7 = new List<(double, double, double, bool, bool)>();
				for (int num8 = 0; num8 < num6; num8++)
				{
					double num9 = num4 + (double)num8 * num7;
					List<double> list8 = zQWsOKBgLR5(list4, num9, 0.0);
					List<double> source = new List<double>(list8);
					double double_19 = ((double_18 <= 0.0) ? 0.0 : (double_18 + num3));
					TgmsqBr0WA8(list8, double_19);
					if (list5 != null)
					{
						List<double> list_10 = zQWsOKBgLR5(list5, num9, 0.0);
						List<double> list9 = B1CsOO2mF4P(list8, list_10);
						if (list9.Count != list8.Count)
						{
							Log($"Bar {num8} at U={num9:F0} clipped. Zone segments: {list8.Count / 2}, Found: {list9.Count / 2}");
						}
						list8 = list9;
					}
					if (list6 != null)
					{
						foreach (List<(double, double)> item9 in list6)
						{
							List<double> list_11 = zQWsOKBgLR5(item9, num9, 0.0);
							list8 = qcxsOqtxw9S(list8, list_11);
						}
					}
					if (list8.Count != 0)
					{
						for (int num10 = 0; num10 + 1 < list8.Count; num10 += 2)
						{
							double fM43XWuXem8 = list8[num10];
							double Mb23X88vICP = list8[num10 + 1];
							if (Mb23X88vICP - fM43XWuXem8 >= 100.0)
							{
								bool item3 = source.Any((double oy) => Math.Abs(oy - fM43XWuXem8) <= 30.0);
								bool item4 = source.Any((double oy) => Math.Abs(oy - Mb23X88vICP) <= 30.0);
								list7.Add((num9, fM43XWuXem8, Mb23X88vICP, item3, item4));
							}
							else
							{
								Log($"Segment {num10 / 2} too short ({Mb23X88vICP - fM43XWuXem8:F1}mm). Skipping.");
							}
						}
					}
					else
					{
						Log($"Bar {num8} at U={num9:F0} completely outside foundation boundary.");
					}
				}
				Log($"Collected {list7.Count} valid bars for Layer={foundationRebarLayer_0}, Dir={foundationRebarSetting_0.Direction}.");
				if (list7.Count == 0)
				{
					Log($"No bars created for Layer={foundationRebarLayer_0}, Dir={foundationRebarSetting_0.Direction}");
					return 0;
				}
				try
				{
					num += Ds3sqHjKHHG(list7, bool_41: false, element_0, rebarBarType, basePoint, double_16, foundationRebarSetting_0, foundationRebarLayer_0, cJZ3XheEkM0, q2e3Xw6eiR8);
				}
				catch (Exception ex)
				{
					Log($"CRITICAL ERROR in CreateVaryingRebars for {foundationRebarLayer_0}: {ex.Message}");
				}
			}
			else
			{
				Log("Processing X-Direction (Scanning along Y/V axis)...");
				var (num11, num12) = xrJsOEpMxlv(list4);
				Log($"Y/V Range (offset): Min={num11:F1}, Max={num12:F1}");
				double num13 = num11 + 1.0;
				double num14 = num12 - 1.0 - num13;
				Log($"Distribution Length: {num14:F1} (Effective Y Range)");
				if (!(num14 > 0.0))
				{
					Log("Distribution length <= 0. Aborting.");
					return 0;
				}
				int num15 = (int)Math.Floor(num14 / foundationRebarSetting_0.Spacing) + 1;
				if (num15 < 2)
				{
					num15 = 2;
				}
				double num16 = num14 / (double)(num15 - 1);
				Log($"Calculated NumBars: {num15}, Spacing={num16:F1}");
				List<(double, double, double, bool, bool)> list10 = new List<(double, double, double, bool, bool)>();
				for (int num17 = 0; num17 < num15; num17++)
				{
					double num18 = num13 + (double)num17 * num16;
					List<double> list11 = LLHsOawAwF6(list4, num18, 0.0);
					List<double> source2 = new List<double>(list11);
					double double_20 = ((double_18 <= 0.0) ? 0.0 : (double_18 + num3));
					TgmsqBr0WA8(list11, double_20);
					if (list5 != null)
					{
						List<double> list_12 = LLHsOawAwF6(list5, num18, 0.0);
						List<double> list12 = B1CsOO2mF4P(list11, list_12);
						if (list12.Count != list11.Count)
						{
							Log($"Bar {num17} at V={num18:F0} clipped. Zone segments: {list11.Count / 2}, Found: {list12.Count / 2}");
						}
						list11 = list12;
					}
					if (list6 != null)
					{
						foreach (List<(double, double)> item10 in list6)
						{
							List<double> list_13 = LLHsOawAwF6(item10, num18, 0.0);
							list11 = qcxsOqtxw9S(list11, list_13);
						}
					}
					if (list11.Count != 0)
					{
						for (int num19 = 0; num19 + 1 < list11.Count; num19 += 2)
						{
							double Xyx3Xfp2aZ8 = list11[num19];
							double Npl3XIXllTc = list11[num19 + 1];
							if (Npl3XIXllTc - Xyx3Xfp2aZ8 >= 100.0)
							{
								bool item5 = source2.Any((double ox) => Math.Abs(ox - Xyx3Xfp2aZ8) <= 30.0);
								bool item6 = source2.Any((double ox) => Math.Abs(ox - Npl3XIXllTc) <= 30.0);
								list10.Add((num18, Xyx3Xfp2aZ8, Npl3XIXllTc, item5, item6));
							}
							else
							{
								Log($"Segment {num19 / 2} too short ({Npl3XIXllTc - Xyx3Xfp2aZ8:F1}mm). Skipping.");
							}
						}
					}
					else
					{
						Log($"Bar {num17} at V={num18:F0} completely outside foundation boundary.");
					}
				}
				Log($"Collected {list10.Count} valid bars for Layer={foundationRebarLayer_0}, Dir={foundationRebarSetting_0.Direction}.");
				if (list10.Count == 0)
				{
					Log($"No bars created for Layer={foundationRebarLayer_0}, Dir={foundationRebarSetting_0.Direction}");
					return 0;
				}
				try
				{
					num += Ds3sqHjKHHG(list10, bool_41: true, element_0, rebarBarType, basePoint, double_16, foundationRebarSetting_0, foundationRebarLayer_0, cJZ3XheEkM0, q2e3Xw6eiR8);
				}
				catch (Exception ex2)
				{
					Log($"CRITICAL ERROR in CreateVaryingRebars for {foundationRebarLayer_0}: {ex2.Message}");
				}
			}
			return num;
		}
		Log("Error: BarType " + foundationRebarSetting_0.Diameter + " not found.");
		return 0;
	}

	private int Ds3sqHjKHHG(List<(double, double, double, bool, bool)> list_7, bool bool_41, Element element_0, RebarBarType rebarBarType_0, XYZ xyz_0, double double_16, FoundationRebarSetting foundationRebarSetting_0, FoundationRebarLayer foundationRebarLayer_0, XYZ xyz_1 = null, XYZ xyz_2 = null)
	{
		if (list_7 == null || list_7.Count == 0)
		{
			return 0;
		}
		int num = 0;
		List<List<(double, double, double, bool, bool)>> list = e8UsqCC5lgt(list_7, foundationRebarSetting_0);
		Log($"[FOUNDATION-VARYING-ZONE] Layer={foundationRebarLayer_0}; Dir={foundationRebarSetting_0.Direction}; Zones={list.Count}; Bars={list_7.Count}");
		foreach (List<(double, double, double, bool, bool)> item in list)
		{
			num = ((w3csqefAjym(item, foundationRebarSetting_0) && qjTsqlbEHsX(item, bool_41, element_0, rebarBarType_0, xyz_0, double_16, foundationRebarSetting_0, foundationRebarLayer_0, xyz_1, xyz_2)) ? (num + 1) : (num + w26sqUdEKFF(item, bool_41, element_0, rebarBarType_0, xyz_0, double_16, foundationRebarSetting_0, foundationRebarLayer_0, xyz_1, xyz_2)));
		}
		return num;
	}

	private int w26sqUdEKFF(List<(double, double, double, bool, bool)> list_7, bool bool_41, Element element_0, RebarBarType rebarBarType_0, XYZ xyz_0, double double_16, FoundationRebarSetting foundationRebarSetting_0, FoundationRebarLayer foundationRebarLayer_0, XYZ xyz_1 = null, XYZ xyz_2 = null)
	{
		if (list_7 == null || list_7.Count == 0)
		{
			return 0;
		}
		int num = 0;
		List<(double, double, double, bool, bool)> list = list_7.OrderBy(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) b) => b.pos).ToList();
		(double, double, double, bool, bool) tuple = list.First();
		if (!dENsqiAdfi9(list))
		{
			double num2 = list.Average(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) b) => b.start);
			double num3 = list.Average(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) b) => b.end);
			double num4;
			if (!bool_41)
			{
				(num4, _, _, _, _) = tuple;
			}
			else
			{
				num4 = num2;
			}
			double double_17 = num4;
			double num5;
			if (!bool_41)
			{
				(num5, _, _, _, _) = tuple;
			}
			else
			{
				num5 = num3;
			}
			double double_18 = num5;
			double num6;
			if (bool_41)
			{
				(num6, _, _, _, _) = tuple;
			}
			else
			{
				num6 = num2;
			}
			double double_19 = num6;
			double num7;
			if (bool_41)
			{
				(num7, _, _, _, _) = tuple;
			}
			else
			{
				num7 = num3;
			}
			double double_20 = num7;
			double double_21 = foundationRebarSetting_0.BendLength;
			double double_22 = foundationRebarSetting_0.BendLength;
			if (foundationRebarLayer_0 == FoundationRebarLayer.Top)
			{
				if (tuple.Item4)
				{
					double_21 = foundationRebarSetting_0.BendLength;
				}
				else
				{
					double_21 = ((foundationRebarSetting_0.BendLengthInner <= 0.0) ? foundationRebarSetting_0.BendLength : foundationRebarSetting_0.BendLengthInner);
				}
				if (tuple.Item5)
				{
					double_22 = foundationRebarSetting_0.BendLength;
				}
				else
				{
					double_22 = ((foundationRebarSetting_0.BendLengthInner <= 0.0) ? foundationRebarSetting_0.BendLength : foundationRebarSetting_0.BendLengthInner);
				}
			}
			List<Curve> list2 = TVxsq9jlAT9(xyz_0, bool_41, double_17, double_18, double_19, double_20, double_16, foundationRebarSetting_0.BendEnabled, double_21, double_22, YtUsO707DuQ(foundationRebarSetting_0.Diameter), foundationRebarLayer_0, xyz_1, xyz_2);
			if (list2.Count > 0)
			{
				try
				{
					XYZ norm = ((!bool_41) ? (xyz_1 ?? XYZ.BasisX) : (xyz_2 ?? XYZ.BasisY));
					Rebar rebar = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType_0, null, null, element_0, norm, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar != null)
					{
						if (list.Count > 1)
						{
							double num8 = list.Last().Item1 - tuple.Item1;
							if (num8 > 10.0)
							{
								rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(foundationRebarSetting_0.Spacing.UkxndTOb2wG(), num8.UkxndTOb2wG(), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							}
						}
						BFfsqxfWJEd(rebar, foundationRebarLayer_0, foundationRebarSetting_0.Direction);
						num++;
					}
				}
				catch (Exception ex)
				{
					Log($"CreateVaryingRebars zone failed for {foundationRebarLayer_0}/{foundationRebarSetting_0.Direction}: {ex.Message}");
				}
			}
		}
		else
		{
			foreach (var item in list)
			{
				double num9;
				if (!bool_41)
				{
					(num9, _, _, _, _) = item;
				}
				else
				{
					num9 = item.Item2;
				}
				double double_23 = num9;
				double num10;
				if (!bool_41)
				{
					(num10, _, _, _, _) = item;
				}
				else
				{
					num10 = item.Item3;
				}
				double double_24 = num10;
				double num11;
				if (bool_41)
				{
					(num11, _, _, _, _) = item;
				}
				else
				{
					num11 = item.Item2;
				}
				double double_25 = num11;
				double num12;
				if (bool_41)
				{
					(num12, _, _, _, _) = item;
				}
				else
				{
					num12 = item.Item3;
				}
				double double_26 = num12;
				double double_27 = foundationRebarSetting_0.BendLength;
				double double_28 = foundationRebarSetting_0.BendLength;
				if (foundationRebarLayer_0 == FoundationRebarLayer.Top)
				{
					if (item.Item4)
					{
						double_27 = foundationRebarSetting_0.BendLength;
					}
					else
					{
						double_27 = ((foundationRebarSetting_0.BendLengthInner <= 0.0) ? foundationRebarSetting_0.BendLength : foundationRebarSetting_0.BendLengthInner);
					}
					if (item.Item5)
					{
						double_28 = foundationRebarSetting_0.BendLength;
					}
					else
					{
						double_28 = ((foundationRebarSetting_0.BendLengthInner <= 0.0) ? foundationRebarSetting_0.BendLength : foundationRebarSetting_0.BendLengthInner);
					}
				}
				List<Curve> list3 = TVxsq9jlAT9(xyz_0, bool_41, double_23, double_24, double_25, double_26, double_16, foundationRebarSetting_0.BendEnabled, double_27, double_28, YtUsO707DuQ(foundationRebarSetting_0.Diameter), foundationRebarLayer_0, xyz_1, xyz_2);
				if (list3.Count == 0)
				{
					continue;
				}
				try
				{
					XYZ norm2 = ((!bool_41) ? (xyz_1 ?? XYZ.BasisX) : (xyz_2 ?? XYZ.BasisY));
					Rebar rebar2 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType_0, null, null, element_0, norm2, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar2 != null)
					{
						BFfsqxfWJEd(rebar2, foundationRebarLayer_0, foundationRebarSetting_0.Direction);
						num++;
					}
				}
				catch (Exception ex2)
				{
					Log($"CreateVaryingRebars individual failed for {foundationRebarLayer_0}/{foundationRebarSetting_0.Direction}: {ex2.Message}");
				}
			}
		}
		return num;
	}

	private static bool NY1sqLZtBjm(List<(double, double, double, bool, bool)> list_7, double double_16)
	{
		if (list_7 == null || list_7.Count <= 2)
		{
			return true;
		}
		(double, double, double, bool, bool) tuple = list_7[0];
		(double, double, double, bool, bool) tuple2 = list_7[list_7.Count - 1];
		double num = tuple2.Item1 - tuple.Item1;
		if (num > 0.001)
		{
			for (int i = 1; i < list_7.Count - 1; i++)
			{
				(double, double, double, bool, bool) tuple3 = list_7[i];
				double num2 = (tuple3.Item1 - tuple.Item1) / num;
				double num3 = tuple.Item2 + num2 * (tuple2.Item2 - tuple.Item2);
				double num4 = tuple.Item3 + num2 * (tuple2.Item3 - tuple.Item3);
				if (!(Math.Abs(tuple3.Item2 - num3) <= double_16) || !(Math.Abs(tuple3.Item3 - num4) <= double_16))
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	private static List<List<(double, double, double, bool, bool)>> e8UsqCC5lgt(List<(double, double, double, bool, bool)> list_7, FoundationRebarSetting foundationRebarSetting_0)
	{
		if (list_7 == null || list_7.Count == 0)
		{
			return new List<List<(double, double, double, bool, bool)>>();
		}
		List<(double, double, double, bool, bool)> list = list_7.OrderBy(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => bar.pos).ToList();
		if (list.Count >= 3)
		{
			double double_ = Math.Max(foundationRebarSetting_0.Spacing + 50.0, foundationRebarSetting_0.Spacing * 1.8);
			List<List<(double, double, double, bool, bool)>> list2 = EkUsqMAepii(list, double_);
			List<List<(double, double, double, bool, bool)>> list3 = new List<List<(double, double, double, bool, bool)>>();
			double double_2 = Math.Max(15.0, foundationRebarSetting_0.Spacing * 0.15);
			{
				foreach (List<(double, double, double, bool, bool)> item in list2)
				{
					if (item.Count >= 3)
					{
						List<(double, double, double, bool, bool)> list4 = item.OrderBy(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => bar.pos).ToList();
						int count = list4.Count;
						int num = 0;
						while (num < count)
						{
							int num2;
							for (num2 = num + 1; num2 < count && NY1sqLZtBjm(list4.GetRange(num, num2 - num + 1), double_2); num2++)
							{
							}
							List<(double, double, double, bool, bool)> range = list4.GetRange(num, num2 - num);
							if (range.Count > 0)
							{
								list3.Add(range);
							}
							num = num2;
						}
					}
					else
					{
						list3.Add(item.OrderBy(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => bar.pos).ToList());
					}
				}
				return list3;
			}
		}
		return new List<List<(double, double, double, bool, bool)>> { list };
	}

	private static bool dENsqiAdfi9(List<(double, double, double, bool, bool)> list_7)
	{
		if (list_7 == null || list_7.Count < 2)
		{
			return false;
		}
		if (!(list_7.Max(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => bar.start) - list_7.Min(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => bar.start) <= 2.0))
		{
			return true;
		}
		return list_7.Max(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => bar.end) - list_7.Min(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => bar.end) > 2.0;
	}

	private static bool w3csqefAjym(List<(double, double, double, bool, bool)> list_7, FoundationRebarSetting foundationRebarSetting_0)
	{
		if (list_7 == null || list_7.Count < 2 || foundationRebarSetting_0 == null)
		{
			return false;
		}
		if (list_7.GroupBy(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => Math.Round(bar.pos, 3)).All((IGrouping<double, (double pos, double start, double end, bool isStartOuter, bool isEndOuter)> group) => group.Count() == 1))
		{
			double num = Math.Max(foundationRebarSetting_0.Spacing + 50.0, foundationRebarSetting_0.Spacing * 1.8);
			double num2 = Math.Max(500.0, foundationRebarSetting_0.Spacing * 4.0);
			for (int num3 = 1; num3 < list_7.Count; num3++)
			{
				if (list_7[num3].Item1 - list_7[num3 - 1].Item1 <= num)
				{
					if (Math.Abs(list_7[num3].Item2 - list_7[num3 - 1].Item2) <= num2)
					{
						if (!(Math.Abs(list_7[num3].Item3 - list_7[num3 - 1].Item3) <= num2))
						{
							return false;
						}
						continue;
					}
					return false;
				}
				return false;
			}
			double num4 = list_7.Max(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => bar.start) - list_7.Min(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => bar.start);
			double num5 = list_7.Max(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => bar.end) - list_7.Min(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) bar) => bar.end);
			if (num4 > 2.0 || !(num5 <= 2.0))
			{
				double num6 = list_7.Last().Item1 - list_7.First().Item1;
				if (num6 > 10.0)
				{
					double num7 = Math.Max(30.0, foundationRebarSetting_0.Spacing * 0.25);
					foreach (var item in list_7)
					{
						double num8 = (item.Item1 - list_7.First().Item1) / num6;
						double num9 = list_7.First().Item2 + num8 * (list_7.Last().Item2 - list_7.First().Item2);
						double num10 = list_7.First().Item3 + num8 * (list_7.Last().Item3 - list_7.First().Item3);
						if (!(Math.Abs(item.Item2 - num9) <= num7) || Math.Abs(item.Item3 - num10) > num7)
						{
							return false;
						}
					}
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private bool qjTsqlbEHsX(List<(double, double, double, bool, bool)> list_7, bool bool_41, Element element_0, RebarBarType rebarBarType_0, XYZ xyz_0, double double_16, FoundationRebarSetting foundationRebarSetting_0, FoundationRebarLayer foundationRebarLayer_0, XYZ xyz_1, XYZ xyz_2)
	{
		(double, double, double, bool, bool) tuple = list_7.First();
		double num = list_7.Last().Item1 - tuple.Item1;
		if (num > 10.0)
		{
			double num2 = foundationRebarSetting_0.BendLength;
			double num3 = foundationRebarSetting_0.BendLength;
			if (foundationRebarLayer_0 == FoundationRebarLayer.Top)
			{
				if (tuple.Item4)
				{
					num2 = foundationRebarSetting_0.BendLength;
				}
				else
				{
					num2 = ((foundationRebarSetting_0.BendLengthInner <= 0.0) ? foundationRebarSetting_0.BendLength : foundationRebarSetting_0.BendLengthInner);
				}
				if (tuple.Item5)
				{
					num3 = foundationRebarSetting_0.BendLength;
				}
				else
				{
					num3 = ((foundationRebarSetting_0.BendLengthInner <= 0.0) ? foundationRebarSetting_0.BendLength : foundationRebarSetting_0.BendLengthInner);
				}
			}
			double num4;
			if (!bool_41)
			{
				(num4, _, _, _, _) = tuple;
			}
			else
			{
				num4 = tuple.Item2;
			}
			double double_17 = num4;
			double num5;
			if (!bool_41)
			{
				(num5, _, _, _, _) = tuple;
			}
			else
			{
				num5 = tuple.Item3;
			}
			double double_18 = num5;
			double num6;
			if (bool_41)
			{
				(num6, _, _, _, _) = tuple;
			}
			else
			{
				num6 = tuple.Item2;
			}
			double double_19 = num6;
			double num7;
			if (bool_41)
			{
				(num7, _, _, _, _) = tuple;
			}
			else
			{
				num7 = tuple.Item3;
			}
			double double_20 = num7;
			double num8 = YtUsO707DuQ(foundationRebarSetting_0.Diameter);
			List<Curve> list = TVxsq9jlAT9(xyz_0, bool_41, double_17, double_18, double_19, double_20, double_16, foundationRebarSetting_0.BendEnabled, num2, num3, num8, foundationRebarLayer_0, xyz_1, xyz_2);
			if (list.Count != 0)
			{
				bool flag = false;
				using SubTransaction subTransaction = new SubTransaction(QsjsELA8JSh);
				try
				{
					subTransaction.Start();
					flag = true;
					XYZ norm = ((!bool_41) ? (xyz_1 ?? XYZ.BasisX) : (xyz_2 ?? XYZ.BasisY));
					Rebar rebar = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType_0, null, null, element_0, norm, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar != null)
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
						shapeDrivenAccessor.SetLayoutAsMaximumSpacing(foundationRebarSetting_0.Spacing.UkxndTOb2wG(), num.UkxndTOb2wG(), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						string value = VaryingRebarValidator.Y5ZeH1atavL(rebar, shapeDrivenAccessor);
						QsjsELA8JSh.Regenerate();
						double num9 = Math.Max(0.0, num2 - 0.5 * num8).UkxndTOb2wG();
						double num10 = Math.Max(0.0, num3 - 0.5 * num8).UkxndTOb2wG();
						bool flag2 = foundationRebarSetting_0.BendEnabled && num9 > 0.05;
						bool num11 = foundationRebarSetting_0.BendEnabled && num10 > 0.05;
						int? nullable_ = ((!flag2) ? ((int?)null) : new int?(0));
						int? nullable_2 = ((!num11) ? ((int?)null) : new int?(list.Count - 1));
						double num12 = (((FoundationSlabModel)J7ysEe0VCUH).CoverSide + 0.5 * num8).UkxndTOb2wG();
						new RebarConstraintHelper().xJ4eHIxhAxJ(rebar, element_0, num12, num12, nullable_, nullable_2);
						QsjsELA8JSh.Regenerate();
						if (!VaryingRebarValidator.Validate(QsjsELA8JSh, rebar, out var message))
						{
							throw new InvalidOperationException("Revit khong tao duoc varying geometry: " + message);
						}
						BFfsqxfWJEd(rebar, foundationRebarLayer_0, foundationRebarSetting_0.Direction);
						subTransaction.Commit();
						flag = false;
						Log($"[FOUNDATION-VARYING] success layer={foundationRebarLayer_0}; dir={foundationRebarSetting_0.Direction}; bars={rebar.NumberOfBarPositions}; bend={foundationRebarSetting_0.BendEnabled}; api={value}; validation={message}");
						return true;
					}
					throw new InvalidOperationException("Khong tao duoc master rebar cho host mong.");
				}
				catch (Exception ex)
				{
					if (flag)
					{
						try
						{
							subTransaction.RollBack();
						}
						catch
						{
						}
					}
					Log($"[FOUNDATION-VARYING] fallback layer={foundationRebarLayer_0}; dir={foundationRebarSetting_0.Direction}; reason={ex.Message}");
					return false;
				}
			}
			return false;
		}
		return false;
	}

	private static List<List<(double, double, double, bool, bool)>> EkUsqMAepii(List<(double, double, double, bool, bool)> list_7, double double_16)
	{
		List<List<(double, double, double, bool, bool)>> list = new List<List<(double, double, double, bool, bool)>>();
		if (list_7 == null || list_7.Count == 0)
		{
			return list;
		}
		List<(double, double, double, bool, bool)> list2 = list_7.OrderBy(((double pos, double start, double end, bool isStartOuter, bool isEndOuter) b) => b.pos).ToList();
		List<(double, double, double, bool, bool)> list3 = new List<(double, double, double, bool, bool)> { list2[0] };
		for (int num = 1; num < list2.Count; num++)
		{
			if (!(list2[num].Item1 - list2[num - 1].Item1 <= double_16))
			{
				list.Add(list3);
				list3 = new List<(double, double, double, bool, bool)>();
			}
			list3.Add(list2[num]);
		}
		list.Add(list3);
		return list;
	}

	private List<Curve> TVxsq9jlAT9(XYZ xyz_0, bool bool_41, double double_16, double double_17, double double_18, double double_19, double double_20, bool bool_42, double double_21, double double_22, double double_23, FoundationRebarLayer foundationRebarLayer_0, XYZ xyz_1 = null, XYZ xyz_2 = null)
	{
		List<Curve> list = new List<Curve>();
		if (xyz_1 == null)
		{
			xyz_1 = XYZ.BasisX;
		}
		if (xyz_2 == null)
		{
			xyz_2 = XYZ.BasisY;
		}
		if (!xyz_1.IsUnitLength())
		{
			xyz_1 = xyz_1.Normalize();
		}
		if (!xyz_2.IsUnitLength())
		{
			xyz_2 = xyz_2.Normalize();
		}
		double num = double_16.UkxndTOb2wG();
		double num2 = double_17.UkxndTOb2wG();
		double num3 = double_18.UkxndTOb2wG();
		double num4 = double_19.UkxndTOb2wG();
		double num5 = double_21 - 0.5 * double_23;
		if (!(num5 >= 0.0))
		{
			num5 = 0.0;
		}
		double num6 = num5.UkxndTOb2wG();
		double num7 = double_22 - 0.5 * double_23;
		if (!(num7 >= 0.0))
		{
			num7 = 0.0;
		}
		double num8 = num7.UkxndTOb2wG();
		XYZ xYZ = xyz_0 + num * xyz_1 + num3 * xyz_2;
		XYZ xYZ2 = xyz_0 + num2 * xyz_1 + num4 * xyz_2;
		XYZ xYZ3 = new XYZ(xYZ.X, xYZ.Y, double_20);
		XYZ xYZ4 = new XYZ(xYZ2.X, xYZ2.Y, double_20);
		if (!bool_42)
		{
			try
			{
				list.Add(Line.CreateBound(xYZ3, xYZ4));
			}
			catch
			{
			}
		}
		else if (foundationRebarLayer_0 != FoundationRebarLayer.Top)
		{
			XYZ endpoint = xYZ3 + new XYZ(0.0, 0.0, num6);
			XYZ endpoint2 = xYZ4 + new XYZ(0.0, 0.0, num8);
			try
			{
				if (!(num6 <= 0.05))
				{
					list.Add(Line.CreateBound(endpoint, xYZ3));
				}
				list.Add(Line.CreateBound(xYZ3, xYZ4));
				if (num8 > 0.05)
				{
					list.Add(Line.CreateBound(xYZ4, endpoint2));
				}
			}
			catch
			{
			}
		}
		else
		{
			XYZ endpoint3 = xYZ3 - new XYZ(0.0, 0.0, num6);
			XYZ endpoint4 = xYZ4 - new XYZ(0.0, 0.0, num8);
			try
			{
				if (!(num6 <= 0.05))
				{
					list.Add(Line.CreateBound(endpoint3, xYZ3));
				}
				list.Add(Line.CreateBound(xYZ3, xYZ4));
				if (num8 > 0.05)
				{
					list.Add(Line.CreateBound(xYZ4, endpoint4));
				}
			}
			catch
			{
			}
		}
		return list;
	}

	private void BFfsqxfWJEd(Rebar rebar_0, FoundationRebarLayer foundationRebarLayer_0, string string_20 = null)
	{
		if (rebar_0 == null)
		{
			return;
		}
		try
		{
			if (!string.IsNullOrEmpty(((FoundationSlabModel)J7ysEe0VCUH).Partition))
			{
				Parameter parameter = rebar_0.LookupParameter("Partition");
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(((FoundationSlabModel)J7ysEe0VCUH).Partition);
				}
			}
			string text = foundationRebarLayer_0 switch
			{
				FoundationRebarLayer.OtherConstruction => "Thép lớp giữa", 
				FoundationRebarLayer.BottomReinforce => ((FoundationSlabModel)J7ysEe0VCUH).ReinforceLayerName, 
				FoundationRebarLayer.SideHorizontal => ((FoundationSlabModel)J7ysEe0VCUH).SideHorizontalLayerName, 
				FoundationRebarLayer.CoreHorizontal => "Thép ngang lõi giật cấp", 
				FoundationRebarLayer.Construction => ((FoundationSlabModel)J7ysEe0VCUH).ConstructionLayerName, 
				FoundationRebarLayer.SideVertical => ((FoundationSlabModel)J7ysEe0VCUH).SideVerticalLayerName, 
				FoundationRebarLayer.Top => ((FoundationSlabModel)J7ysEe0VCUH).TopLayerName, 
				FoundationRebarLayer.Bottom => ((FoundationSlabModel)J7ysEe0VCUH).BottomLayerName, 
				FoundationRebarLayer.CoreVertical => "Thép đứng lõi giật cấp", 
				_ => "", 
			};
			if (!string.IsNullOrEmpty(string_20) && (foundationRebarLayer_0 == FoundationRebarLayer.Top || foundationRebarLayer_0 == FoundationRebarLayer.Bottom || foundationRebarLayer_0 == FoundationRebarLayer.OtherConstruction))
			{
				text = text + " P" + string_20.ToUpper();
			}
			Parameter parameter2 = ((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(text);
			}
			f0MsqmGXKxx(rebar_0);
			Gt3sqjrgb3l(rebar_0, text);
		}
		catch
		{
		}
	}

	private void f0MsqmGXKxx(Rebar rebar_0)
	{
		try
		{
			foreach (View3D item in (from View3D v in new FilteredElementCollector(QsjsELA8JSh).OfClass(typeof(View3D))
				where !v.IsTemplate
				select v).ToList())
			{
				try
				{
					rebar_0.SetUnobscuredInView(item, unobscured: true);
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

	private void Gt3sqjrgb3l(Rebar rebar_0, string string_20)
	{
		if (string.IsNullOrEmpty(string_20))
		{
			return;
		}
		try
		{
			if (!egPs4jixYvd.ContainsKey(string_20))
			{
				byte red = (byte)KvHs4NF2A5j.Next(50, 200);
				byte green = (byte)KvHs4NF2A5j.Next(50, 200);
				byte blue = (byte)KvHs4NF2A5j.Next(50, 200);
				egPs4jixYvd[string_20] = new Autodesk.Revit.DB.Color(red, green, blue);
			}
			Autodesk.Revit.DB.Color color = egPs4jixYvd[string_20];
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetProjectionLineColor(color);
			overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
			FillPatternElement fillPatternElement = new FilteredElementCollector(QsjsELA8JSh).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement x) => x.GetFillPattern().IsSolidFill);
			if (fillPatternElement != null)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(fillPatternElement.Id);
			}
			QsjsELA8JSh.ActiveView.SetElementOverrides(rebar_0.Id, overrideGraphicSettings);
		}
		catch
		{
		}
	}

	private RebarBarType d80sqNpQsgZ(string string_20)
	{
		if (!string.IsNullOrWhiteSpace(string_20))
		{
			string g2R3X7ncRJe = string_20.Trim();
			string zcf3XOML8OK = new string(g2R3X7ncRJe.Where(char.IsDigit).ToArray());
			List<RebarBarType> source = new FilteredElementCollector(QsjsELA8JSh).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
			RebarBarType rebarBarType = source.FirstOrDefault((RebarBarType x) => x.Name.Equals(g2R3X7ncRJe, StringComparison.OrdinalIgnoreCase));
			if (rebarBarType == null)
			{
				rebarBarType = source.FirstOrDefault((RebarBarType x) => x.Name.Equals("D" + g2R3X7ncRJe, StringComparison.OrdinalIgnoreCase) || ("D" + x.Name).Equals(g2R3X7ncRJe, StringComparison.OrdinalIgnoreCase));
				if (rebarBarType == null)
				{
					if (!string.IsNullOrEmpty(zcf3XOML8OK))
					{
						rebarBarType = source.FirstOrDefault((RebarBarType x) => new string(x.Name.Where(char.IsDigit).ToArray()) == zcf3XOML8OK);
						if (rebarBarType != null)
						{
							return rebarBarType;
						}
					}
					return source.FirstOrDefault();
				}
				return rebarBarType;
			}
			return rebarBarType;
		}
		return null;
	}

	private void Log(string message)
	{
		try
		{
			File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "HtStructural_Log.txt"), $"{DateTime.Now:HH:mm:ss} - {message}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private int Ihesqcyljc6()
	{
		Element element = SelectedFoundation?.FoundationElement;
		if (element != null)
		{
			List<FoundationChairSetting> list = ConstructionRebarList.Where((FoundationChairSetting c) => c.IsEnabled).ToList();
			if (list.Count == 0)
			{
				return 0;
			}
			List<(double, double)> boundaryVertices = SelectedFoundation.BoundaryVertices;
			if (boundaryVertices != null && boundaryVertices.Count >= 3)
			{
				int num = 0;
				XYZ PYB3Xa5numn = SelectedFoundation.DirectionX ?? XYZ.BasisX;
				XYZ Emp3XKXiNqs = SelectedFoundation.DirectionY ?? XYZ.BasisY;
				XYZ xYZ = PYB3Xa5numn;
				XYZ basisZ = XYZ.BasisZ;
				XYZ basePoint = SelectedFoundation.BasePoint;
				Func<(double, double), (double, double)> bcs3XEQ8SmC = ((double X, double Y) p) =>
				{
					XYZ xYZ12 = new XYZ(p.X, p.Y, 0.0);
					return (xYZ12.DotProduct(PYB3Xa5numn), xYZ12.DotProduct(Emp3XKXiNqs));
				};
				List<(double, double)> list2 = boundaryVertices.Select(bcs3XEQ8SmC).ToList();
				List<(double, double)> list3 = ((SelectedFoundation.HasCompositeCoreStep && SelectedFoundation.CompositeInnerBoundaryVertices != null && SelectedFoundation.CompositeInnerBoundaryVertices.Count >= 3) ? SelectedFoundation.CompositeInnerBoundaryVertices.Select(bcs3XEQ8SmC).ToList() : null);
				List<List<(double, double)>> list4 = ((SelectedFoundation.CompositeInnerBoundaryHoles != null) ? SelectedFoundation.CompositeInnerBoundaryHoles.Select((List<(double X, double Y)> h) => h.Select(bcs3XEQ8SmC).ToList()).ToList() : null);
				double num2 = list2.Min(((double U, double V) p) => p.U);
				double num3 = list2.Max(((double U, double V) p) => p.U);
				double num4 = list2.Min(((double U, double V) p) => p.V);
				double num5 = list2.Max(((double U, double V) p) => p.V);
				FoundationRebarSetting foundationRebarSetting2 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
				FoundationRebarSetting foundationRebarSetting3 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
				FoundationRebarSetting foundationRebarSetting4 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
				FoundationRebarSetting foundationRebarSetting5 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
				double num6 = YtUsO707DuQ(foundationRebarSetting2?.Diameter);
				double num7 = YtUsO707DuQ(foundationRebarSetting3?.Diameter);
				double num8 = YtUsO707DuQ(foundationRebarSetting4?.Diameter);
				double num9 = YtUsO707DuQ(foundationRebarSetting5?.Diameter);
				bool isTopSwap = SelectedFoundation.IsTopSwap;
				double num10 = ((!isTopSwap) ? num6 : num7);
				double num11 = (isTopSwap ? num6 : num7);
				double double_ = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop + num10 + num11;
				_ = SelectedFoundation.TopPoint.Z;
				double_.UkxndTOb2wG();
				bool isBottomSwap = SelectedFoundation.IsBottomSwap;
				double num12 = ((!isBottomSwap) ? num8 : num9);
				double num13 = ((!isBottomSwap) ? num9 : num8);
				_ = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom;
				double num14 = 200.0.UkxndTOb2wG();
				{
					foreach (FoundationChairSetting item3 in list)
					{
						RebarBarType rebarBarType = d80sqNpQsgZ(item3.Diameter);
						if (rebarBarType == null)
						{
							continue;
						}
						double num15 = item3.SpacingX;
						double num16 = item3.SpacingY;
						if (!(num15 > 0.0))
						{
							num15 = 1000.0;
						}
						if (!(num16 > 0.0))
						{
							num16 = 1000.0;
						}
						double num17 = ((item3.Height <= 0.0) ? 0.0 : item3.Height.UkxndTOb2wG());
						double num18 = item3.Width / 2.0;
						if (!(num18 > 0.0))
						{
							num18 = 100.0;
						}
						double num19 = num18.UkxndTOb2wG();
						double num20 = YtUsO707DuQ(item3.Diameter);
						double num21 = item3.BendLength;
						if (!(item3.BendLength <= 0.0))
						{
							num21 = item3.BendLength - 0.5 * num20;
							if (num21 < 0.0)
							{
								num21 = 0.0;
							}
						}
						double num22 = ((item3.BendLength <= 0.0) ? num14 : num21.UkxndTOb2wG());
						double num23 = Math.Min(200.0, num15 / 2.0);
						double num24 = Math.Min(200.0, num16 / 2.0);
						double num25 = num2 + num23;
						double num26 = num4 + num24;
						int num27 = Math.Max(1, (int)Math.Floor((num3 - num23 - num25) / num15) + 1);
						int num28 = Math.Max(1, (int)Math.Floor((num5 - num24 - num26) / num16) + 1);
						for (int num29 = 0; num29 < num27; num29++)
						{
							double num30 = num25 + (double)num29 * num15;
							List<(int, double, double, double, double, double, double, bool, double)> list5 = new List<(int, double, double, double, double, double, double, bool, double)>();
							for (int num31 = 0; num31 < num28; num31++)
							{
								double num32 = num26 + (double)num31 * num16;
								double FIK3XkcRv3g = ((!(item3.Shape == "U")) ? num30 : (num30 - num18));
								double JoD3XAPE3ht = num32;
								if (!lvasqJ0Ai53((FIK3XkcRv3g, JoD3XAPE3ht), list2))
								{
									continue;
								}
								double num33 = Math.Max(250.0, Math.Min(350.0, num15 / 2.0));
								bool flag;
								if (yLQsqD0NLpg((FIK3XkcRv3g, JoD3XAPE3ht), list2) >= num33 && (!(flag = list3 != null && lvasqJ0Ai53((FIK3XkcRv3g, JoD3XAPE3ht), list3)) || list4 == null || !list4.Any((List<(double U, double V)> h) => lvasqJ0Ai53((FIK3XkcRv3g, JoD3XAPE3ht), h))) && (list3 == null || !(yLQsqD0NLpg((FIK3XkcRv3g, JoD3XAPE3ht), list3) < num33)))
								{
									double double_2 = FIK3XkcRv3g * PYB3Xa5numn.X + JoD3XAPE3ht * Emp3XKXiNqs.X;
									double double_3 = FIK3XkcRv3g * PYB3Xa5numn.Y + JoD3XAPE3ht * Emp3XKXiNqs.Y;
									double num34 = ((FoundationSlabModel)J7ysEe0VCUH).CoverTop + num10 + num11 + num20 / 2.0;
									double num35 = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom + num12 + num13 + num20 / 2.0;
									FoundationPreviewBuilder.kIgijlgZ8K6(SelectedFoundation, double_2, double_3, PYB3Xa5numn, Emp3XKXiNqs, out var double_4, out var double_5);
									double num36 = SelectedFoundation.BasePoint.Z + (double_4 + num35).UkxndTOb2wG();
									double num37 = ((!flag) ? (SelectedFoundation.BasePoint.Z + (double_5 - num34).UkxndTOb2wG()) : (SelectedFoundation.CompositeInnerFoundation.TopPoint.Z - num34.UkxndTOb2wG())) - num36;
									if (!(num37 <= QsjsELA8JSh.Application.ShortCurveTolerance))
									{
										double item = ((num17 <= 0.0) ? num37 : Math.Min(num17, num37));
										list5.Add((num31, num30, num32, FIK3XkcRv3g, JoD3XAPE3ht, num36, item, flag, double_4));
									}
								}
							}
							if (list5.Count == 0)
							{
								continue;
							}
							List<List<(int, double, double, double, double, double, double, bool, double)>> list6 = new List<List<(int, double, double, double, double, double, double, bool, double)>>();
							List<(int, double, double, double, double, double, double, bool, double)> list7 = null;
							for (int num38 = 0; num38 < list5.Count; num38++)
							{
								(int, double, double, double, double, double, double, bool, double) item2 = list5[num38];
								if (list7 != null)
								{
									(int, double, double, double, double, double, double, bool, double) tuple = list7.Last();
									if (item2.Item1 != tuple.Item1 + 1 || item2.Item8 != tuple.Item8 || !(Math.Abs(item2.Item6 - tuple.Item6) < 0.005) || !(Math.Abs(item2.Item7 - tuple.Item7) < 0.005))
									{
										list6.Add(list7);
										list7 = new List<(int, double, double, double, double, double, double, bool, double)> { item2 };
									}
									else
									{
										list7.Add(item2);
									}
								}
								else
								{
									list7 = new List<(int, double, double, double, double, double, double, bool, double)> { item2 };
								}
							}
							if (list7 != null && list7.Count > 0)
							{
								list6.Add(list7);
							}
							foreach (List<(int, double, double, double, double, double, double, bool, double)> item4 in list6)
							{
								(int, double, double, double, double, double, double, bool, double) tuple2 = item4[0];
								try
								{
									List<Curve> list8 = new List<Curve>();
									if (!(item3.Shape == "U"))
									{
										XYZ xYZ2 = basePoint + tuple2.Item2.UkxndTOb2wG() * PYB3Xa5numn + tuple2.Item3.UkxndTOb2wG() * Emp3XKXiNqs;
										XYZ xYZ3 = new XYZ(xYZ2.X, xYZ2.Y, tuple2.Item6);
										XYZ xYZ4 = xYZ3 - xYZ * num19;
										XYZ xYZ5 = xYZ3 + xYZ * num19;
										XYZ xYZ6 = xYZ4 + basisZ * tuple2.Item7;
										XYZ xYZ7 = xYZ5 + basisZ * tuple2.Item7;
										XYZ endpoint = xYZ4 - xYZ * num22;
										XYZ endpoint2 = xYZ5 + xYZ * num22;
										list8.Add(Line.CreateBound(endpoint, xYZ4));
										list8.Add(Line.CreateBound(xYZ4, xYZ6));
										list8.Add(Line.CreateBound(xYZ6, xYZ7));
										list8.Add(Line.CreateBound(xYZ7, xYZ5));
										list8.Add(Line.CreateBound(xYZ5, endpoint2));
									}
									else
									{
										double num39 = ((!(num21 <= 0.0)) ? num21 : 100.0);
										XYZ xYZ8 = xYZ;
										if (SelectedFoundation.HasSlopedChamferBottom)
										{
											double double_6 = (tuple2.Item4 + num39) * PYB3Xa5numn.X + tuple2.Item5 * Emp3XKXiNqs.X;
											double double_7 = (tuple2.Item4 + num39) * PYB3Xa5numn.Y + tuple2.Item5 * Emp3XKXiNqs.Y;
											FoundationPreviewBuilder.kIgijlgZ8K6(SelectedFoundation, double_6, double_7, PYB3Xa5numn, Emp3XKXiNqs, out var double_8, out var _);
											if (!(double_8 <= tuple2.Item9 + 2.0))
											{
												xYZ8 = -xYZ;
											}
										}
										double num40 = num39.UkxndTOb2wG();
										XYZ xYZ9 = basePoint + tuple2.Item4.UkxndTOb2wG() * PYB3Xa5numn + tuple2.Item5.UkxndTOb2wG() * Emp3XKXiNqs;
										XYZ xYZ10 = new XYZ(xYZ9.X, xYZ9.Y, tuple2.Item6);
										XYZ xYZ11 = xYZ10 + basisZ * tuple2.Item7;
										XYZ endpoint3 = xYZ10 + xYZ8 * num40;
										XYZ endpoint4 = xYZ11 + xYZ8 * num40;
										list8.Add(Line.CreateBound(endpoint4, xYZ11));
										list8.Add(Line.CreateBound(xYZ11, xYZ10));
										list8.Add(Line.CreateBound(xYZ10, endpoint3));
									}
									Element host = (tuple2.Item8 ? SelectedFoundation.CompositeInnerFoundation.FoundationElement : element);
									Rebar rebar = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, host, Emp3XKXiNqs, list8, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar != null)
									{
										if (item4.Count > 1)
										{
											rebar.GetShapeDrivenAccessor()?.SetLayoutAsNumberWithSpacing(item4.Count, num16.UkxndTOb2wG(), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										}
										BFfsqxfWJEd(rebar, FoundationRebarLayer.Construction);
										num += item4.Count;
									}
								}
								catch (Exception ex)
								{
									Log("CreateConstructionRebar failed in " + ((!tuple2.Item8) ? "outer" : "inner") + " region: " + ex.Message);
								}
							}
						}
					}
					return num;
				}
			}
			return 0;
		}
		return 0;
	}

	private List<(double, double)> YvDsqTum35r(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, double double_16)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0 == null || efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices == null || efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices.Count < 3)
		{
			return efj1Pjn2Mp6NNsuaeNp6_0?.BoundaryVertices;
		}
		if (efj1Pjn2Mp6NNsuaeNp6_0.HasSlopedChamferBottom)
		{
			double num = efj1Pjn2Mp6NNsuaeNp6_0.Thickness - efj1Pjn2Mp6NNsuaeNp6_0.WingThickness;
			if (num > 10.0)
			{
				double num2 = efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Z + num.UkxndTOb2wG();
				if (double_16 < num2 - 0.0001)
				{
					double num3 = Math.Max(0.01, num.UkxndTOb2wG());
					double num4 = Math.Max(0.0, Math.Min(1.0, (num2 - double_16) / num3));
					XYZ hSM3XpDwQka = efj1Pjn2Mp6NNsuaeNp6_0.DirectionX ?? XYZ.BasisX;
					XYZ kCy3Xt6jXJ7 = efj1Pjn2Mp6NNsuaeNp6_0.DirectionY ?? XYZ.BasisY;
					List<(double, double)> source = efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices.Select(((double X, double Y) p) => (p.X * hSM3XpDwQka.X + p.Y * hSM3XpDwQka.Y, p.X * kCy3Xt6jXJ7.X + p.Y * kCy3Xt6jXJ7.Y)).ToList();
					double num5 = source.Min(((double U, double V) p) => p.U);
					double num6 = source.Max(((double U, double V) p) => p.U);
					double num7 = source.Min(((double U, double V) p) => p.V);
					double num8 = source.Max(((double U, double V) p) => p.V);
					double num9 = 150.0;
					double num10 = num5 + (efj1Pjn2Mp6NNsuaeNp6_0.WingLeftLengthX + efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunLeftX * num4 + ((num4 <= 0.0) ? 0.0 : num9));
					double num11 = num6 - (efj1Pjn2Mp6NNsuaeNp6_0.WingRightLengthX + efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunRightX * num4 + ((num4 <= 0.0) ? 0.0 : num9));
					double num12 = num7 + (efj1Pjn2Mp6NNsuaeNp6_0.WingBottomLengthY + efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunBottomY * num4 + ((num4 <= 0.0) ? 0.0 : num9));
					double num13 = num8 - (efj1Pjn2Mp6NNsuaeNp6_0.WingTopLengthY + efj1Pjn2Mp6NNsuaeNp6_0.ChamferRunTopY * num4 + ((num4 <= 0.0) ? 0.0 : num9));
					if (!(num11 > num10) || !(num13 > num12))
					{
						return new List<(double, double)>();
					}
					return new List<(double, double)>
					{
						(num10, num12),
						(num11, num12),
						(num11, num13),
						(num10, num13)
					}.Select(((double U, double V) uv) => (uv.U * hSM3XpDwQka.X + uv.V * kCy3Xt6jXJ7.X, uv.U * hSM3XpDwQka.Y + uv.V * kCy3Xt6jXJ7.Y)).ToList();
				}
				return efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices;
			}
			return efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices;
		}
		return efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices;
	}

	private List<List<(double, double)>> RcLsq3YPuFq(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, double double_16)
	{
		List<List<(double, double)>> list = new List<List<(double, double)>>();
		if (efj1Pjn2Mp6NNsuaeNp6_0 != null)
		{
			if (efj1Pjn2Mp6NNsuaeNp6_0.BoundaryHoles != null)
			{
				list.AddRange(efj1Pjn2Mp6NNsuaeNp6_0.BoundaryHoles);
			}
			if (efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices != null && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices.Count >= 3)
			{
				double num = ((efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation == null) ? (efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Z + (efj1Pjn2Mp6NNsuaeNp6_0.Thickness - 1200.0).UkxndTOb2wG()) : efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation.TopPoint.Z);
				bool flag = (num - efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Z).swCnd3aqcXu() > 900.0;
				if (!(double_16 <= num + 0.0001) || !flag)
				{
					list.Add(efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerBoundaryVertices);
				}
			}
			return list;
		}
		return list;
	}

	private int SDZsqZfFmXC()
	{
		List<FoundationMeshLayerSetting> list = OtherConstructionRebarList.Where((FoundationMeshLayerSetting c) => c.IsEnabled).ToList();
		if (list.Count != 0)
		{
			FoundationItemModel selectedFoundation = SelectedFoundation;
			if (selectedFoundation?.FoundationElement != null)
			{
				return D8EsqRDuaY5(selectedFoundation, list, selectedFoundation.BoundaryHoles);
			}
			return 0;
		}
		return 0;
	}

	private static List<List<(double, double, double)>> BFUsqPFSckd(IEnumerable<(double, double, double)> ienumerable_0, double double_16)
	{
		List<(double, double, double)> list = ienumerable_0.OrderBy(((double pos, double start, double end) x) => x.pos).ToList();
		List<List<(double, double, double)>> list2 = new List<List<(double, double, double)>>();
		if (list.Count != 0)
		{
			List<(double, double, double)> list3 = new List<(double, double, double)> { list[0] };
			for (int num = 1; num < list.Count; num++)
			{
				if (!(list[num].Item1 - list[num - 1].Item1 <= double_16))
				{
					list2.Add(list3);
					list3 = new List<(double, double, double)>();
				}
				list3.Add(list[num]);
			}
			list2.Add(list3);
			return list2;
		}
		return list2;
	}

	private int D8EsqRDuaY5(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, List<FoundationMeshLayerSetting> list_7, List<List<(double, double)>> list_8)
	{
		Element element = efj1Pjn2Mp6NNsuaeNp6_0?.FoundationElement;
		List<(double, double)> list = efj1Pjn2Mp6NNsuaeNp6_0?.BoundaryVertices;
		if (element == null || list == null || list.Count < 3)
		{
			return 0;
		}
		FoundationRebarSetting foundationRebarSetting2 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting foundationRebarSetting3 = TopRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		FoundationRebarSetting foundationRebarSetting4 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
		FoundationRebarSetting foundationRebarSetting5 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
		double num = YtUsO707DuQ(foundationRebarSetting2?.Diameter);
		double num2 = YtUsO707DuQ(foundationRebarSetting3?.Diameter);
		double num3 = YtUsO707DuQ(foundationRebarSetting4?.Diameter);
		double num4 = YtUsO707DuQ(foundationRebarSetting5?.Diameter);
		bool isTopSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsTopSwap;
		double num5 = (isTopSwap ? num2 : num);
		double num6 = (isTopSwap ? num : num2);
		double num7 = efj1Pjn2Mp6NNsuaeNp6_0.TopPoint.Z - (((FoundationSlabModel)J7ysEe0VCUH).CoverTop + num5 + num6 / 2.0).UkxndTOb2wG();
		bool isBottomSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsBottomSwap;
		double num8 = (isBottomSwap ? num4 : num3);
		double num9 = (isBottomSwap ? num3 : num4);
		double num10 = efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Z + (((FoundationSlabModel)J7ysEe0VCUH).CoverBottom + num8 + num9 / 2.0).UkxndTOb2wG();
		double num11 = num7 - num10;
		if (num11 > 0.05)
		{
			int num12 = 0;
			{
				foreach (FoundationMeshLayerSetting item in list_7)
				{
					double num13 = YtUsO707DuQ(item.DiameterX);
					double num14 = YtUsO707DuQ(item.DiameterY);
					List<double> list2 = new List<double>();
					double double_ = (num7 - num10).swCnd3aqcXu();
					if (string.IsNullOrWhiteSpace(item.SpacingZ))
					{
						int wingLayerQuantity = item.WingLayerQuantity;
						int deepLayerQuantity = item.DeepLayerQuantity;
						double num15 = ((efj1Pjn2Mp6NNsuaeNp6_0.HasCompositeCoreStep && efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation != null) ? efj1Pjn2Mp6NNsuaeNp6_0.CompositeInnerFoundation.TopPoint.Z : (efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Z + (efj1Pjn2Mp6NNsuaeNp6_0.Thickness - 1200.0).UkxndTOb2wG()));
						double num16 = num7 - num15;
						if (wingLayerQuantity > 0 && num16 > 0.05)
						{
							double num17 = num16 / (double)(wingLayerQuantity + 1);
							for (int num18 = 1; num18 <= wingLayerQuantity; num18++)
							{
								list2.Add(num7 - (double)num18 * num17);
							}
						}
						double num19 = num15 - num10;
						if (deepLayerQuantity > 0 && num19 > 0.05)
						{
							double num20 = num19 / (double)(deepLayerQuantity + 1);
							for (int num21 = 1; num21 <= deepLayerQuantity; num21++)
							{
								list2.Add(num15 - (double)num21 * num20);
							}
						}
					}
					else
					{
						foreach (double item2 in item.Gs8nyZy5NwE(double_))
						{
							list2.Add(num7 - item2.UkxndTOb2wG());
						}
					}
					if (list2.Count == 0)
					{
						int num22;
						if (item.LayerQuantity > 0)
						{
							num22 = item.LayerQuantity;
						}
						else
						{
							num22 = ((item.Spacing <= 0.0) ? 2 : ((int)(num11 / item.Spacing.UkxndTOb2wG())));
						}
						if (num22 > 0)
						{
							double num23 = num11 / (double)(num22 + 1);
							for (int num24 = 1; num24 <= num22; num24++)
							{
								list2.Add(num7 - (double)num24 * num23);
							}
						}
					}
					foreach (double item3 in list2)
					{
						List<(double, double)> list3 = YvDsqTum35r(efj1Pjn2Mp6NNsuaeNp6_0, item3);
						if (list3 != null && list3.Count >= 3)
						{
							List<List<(double, double)>> list_9 = RcLsq3YPuFq(efj1Pjn2Mp6NNsuaeNp6_0, item3);
							double double_2 = item3 - (num14 / 2.0).UkxndTOb2wG();
							FoundationRebarSetting jt3YOJnfIaibehPx7HOP_ = new FoundationRebarSetting
							{
								Direction = "X",
								Diameter = item.DiameterX,
								Spacing = item.Spacing,
								Quantity = 0,
								IsEnabled = true,
								BendEnabled = (item.BendEnabled && item.BendLength > 0.0),
								BendLength = item.BendLength
							};
							num12 += qvlsqsTMSit(jt3YOJnfIaibehPx7HOP_, FoundationRebarLayer.OtherConstruction, element, list3, double_2, num13, null, list_9);
							double double_3 = item3 + (num13 / 2.0).UkxndTOb2wG();
							FoundationRebarSetting foundationRebarSetting_2 = new FoundationRebarSetting
							{
								Direction = "Y",
								Diameter = item.DiameterY,
								Spacing = item.Spacing,
								Quantity = 0,
								IsEnabled = true,
								BendEnabled = (item.BendEnabled && item.BendLength > 0.0),
								BendLength = item.BendLength
							};
							num12 += qvlsqsTMSit(foundationRebarSetting_2, FoundationRebarLayer.OtherConstruction, element, list3, double_3, num14, null, list_9);
						}
					}
				}
				return num12;
			}
		}
		return 0;
	}

	private bool lvasqJ0Ai53((double, double) valueTuple_0, List<(double, double)> list_7)
	{
		bool flag = false;
		int index = list_7.Count - 1;
		for (int i = 0; i < list_7.Count; i++)
		{
			if (list_7[i].Item2 > valueTuple_0.Item2 != list_7[index].Item2 > valueTuple_0.Item2 && valueTuple_0.Item1 < (list_7[index].Item1 - list_7[i].Item1) * (valueTuple_0.Item2 - list_7[i].Item2) / (list_7[index].Item2 - list_7[i].Item2) + list_7[i].Item1)
			{
				flag = !flag;
			}
			index = i;
		}
		return flag;
	}

	private static double yLQsqD0NLpg((double, double) valueTuple_0, List<(double, double)> list_7)
	{
		if (list_7 == null || list_7.Count < 2)
		{
			return double.MaxValue;
		}
		double num = double.MaxValue;
		for (int i = 0; i < list_7.Count; i++)
		{
			(double, double) tuple = list_7[i];
			(double, double) tuple2 = list_7[(i + 1) % list_7.Count];
			double num2 = K0EsqbfSm0r(valueTuple_0.Item1, valueTuple_0.Item2, tuple.Item1, tuple.Item2, tuple2.Item1, tuple2.Item2);
			if (!(num2 >= num))
			{
				num = num2;
			}
		}
		return num;
	}

	private static double K0EsqbfSm0r(double double_16, double double_17, double double_18, double double_19, double double_20, double double_21)
	{
		double num = double_20 - double_18;
		double num2 = double_21 - double_19;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double num4 = Math.Max(0.0, Math.Min(1.0, ((double_16 - double_18) * num + (double_17 - double_19) * num2) / num3));
			double num5 = double_18 + num4 * num;
			double num6 = double_19 + num4 * num2;
			double num7 = double_16 - num5;
			double num8 = double_17 - num6;
			return Math.Sqrt(num7 * num7 + num8 * num8);
		}
		double num9 = double_16 - double_18;
		double num10 = double_17 - double_19;
		return Math.Sqrt(num9 * num9 + num10 * num10);
	}

	private int zF7sqvuJdZX(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		return 0 + EuisOt4cEBT(TopRebarList, FoundationRebarLayer.Top) + EuisOt4cEBT(BottomRebarList, FoundationRebarLayer.Bottom) + LE0sOzGFm4D() + iSnsOoQnDQe(SideHorizontalRebarList, bool_41: false) + iSnsOoQnDQe(SideVerticalRebarList, bool_41: true) + Ihesqcyljc6() + SDZsqZfFmXC();
	}

	private static void TgmsqBr0WA8(List<double> list_7, double double_16)
	{
		if (list_7 != null && double_16 > 0.0)
		{
			for (int i = 0; i + 1 < list_7.Count; i += 2)
			{
				list_7[i] -= double_16;
				list_7[i + 1] += double_16;
			}
		}
	}

	private int qc6sqGkAHlH(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0)
	{
		FoundationItemModel foundationItemModel = efj1Pjn2Mp6NNsuaeNp6_0?.CompositeInnerFoundation;
		if (foundationItemModel?.FoundationElement != null)
		{
			FoundationItemModel xq5sEds10VO = (FoundationItemModel)Xq5sEds10VO;
			try
			{
				foundationItemModel.DirectionX = efj1Pjn2Mp6NNsuaeNp6_0.DirectionX;
				foundationItemModel.DirectionY = efj1Pjn2Mp6NNsuaeNp6_0.DirectionY;
				foundationItemModel.HasCustomDirection = efj1Pjn2Mp6NNsuaeNp6_0.HasCustomDirection;
				foundationItemModel.IsTopSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsTopSwap;
				foundationItemModel.IsBottomSwap = efj1Pjn2Mp6NNsuaeNp6_0.IsBottomSwap;
				Xq5sEds10VO = foundationItemModel;
				double mNc30Vgs3Ii = (efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.X - foundationItemModel.BasePoint.X).swCnd3aqcXu();
				double TQC30nQ4AfI = (efj1Pjn2Mp6NNsuaeNp6_0.BasePoint.Y - foundationItemModel.BasePoint.Y).swCnd3aqcXu();
				List<(double, double)> list_ = efj1Pjn2Mp6NNsuaeNp6_0.BoundaryVertices.Select(((double X, double Y) p) => (p.X + mNc30Vgs3Ii, p.Y + TQC30nQ4AfI)).ToList();
				ObservableCollection<FoundationRebarSetting> observableCollection_ = new ObservableCollection<FoundationRebarSetting>(TopRebarList.Select((FoundationRebarSetting x) =>
				{
					FoundationRebarSetting foundationRebarSetting2 = x.rnZnfWLw1mo();
					foundationRebarSetting2.BendEnabled = false;
					foundationRebarSetting2.BendLength = 0.0;
					return foundationRebarSetting2;
				}));
				return EuisOt4cEBT(observableCollection_, FoundationRebarLayer.Top, 0.0, list_);
			}
			finally
			{
				Xq5sEds10VO = xq5sEds10VO;
			}
		}
		return 0;
	}

	private int jdEsqhtwmd4(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationGroupModel foundationGroupModel_1)
	{
		if (efj1Pjn2Mp6NNsuaeNp6_0?.FoundationElement == null || foundationGroupModel_1 == null || foundationGroupModel_1.CoreRebarSettings?.IsEnabled != true)
		{
			return 0;
		}
		FoundationPreviewData foundationPreviewData = FoundationPreviewBuilder.c5pijHpvwe7(efj1Pjn2Mp6NNsuaeNp6_0, (FoundationSlabModel)J7ysEe0VCUH, foundationGroupModel_1);
		int num = 0;
		foreach (FoundationPreviewBar item in foundationPreviewData.Bars.Where((FoundationPreviewBar x) => x.IsCoreBar))
		{
			if (item.Points.Count < 2)
			{
				continue;
			}
			RebarBarType rebarBarType = d80sqNpQsgZ(item.Diameter);
			if (rebarBarType == null)
			{
				throw new InvalidOperationException("Không tìm thấy loại thép " + item.Diameter + " cho lõi giật cấp.");
			}
			List<Curve> list = new List<Curve>();
			for (int num2 = 0; num2 + 1 < item.Points.Count; num2++)
			{
				XYZ xYZ = pPfsqwogftp(efj1Pjn2Mp6NNsuaeNp6_0, item.Points[num2]);
				XYZ xYZ2 = pPfsqwogftp(efj1Pjn2Mp6NNsuaeNp6_0, item.Points[num2 + 1]);
				if (!(xYZ.DistanceTo(xYZ2) <= QsjsELA8JSh.Application.ShortCurveTolerance))
				{
					list.Add(Line.CreateBound(xYZ, xYZ2));
				}
			}
			if (list.Count != 0)
			{
				XYZ xYZ3 = list[0].GetEndPoint(1) - list[0].GetEndPoint(0);
				XYZ norm;
				if (item.Kind == FoundationPreviewBarKind.CoreHorizontal)
				{
					norm = XYZ.BasisZ;
				}
				else
				{
					norm = ((!(Math.Abs(xYZ3.Normalize().DotProduct(XYZ.BasisX)) < 0.95)) ? XYZ.BasisY : XYZ.BasisX);
				}
				Rebar rebar = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, (item.Kind == FoundationPreviewBarKind.CoreHorizontal) ? RebarStyle.StirrupTie : RebarStyle.Standard, rebarBarType, null, null, efj1Pjn2Mp6NNsuaeNp6_0.FoundationElement, norm, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					BFfsqxfWJEd(rebar, (item.Kind != FoundationPreviewBarKind.CoreVertical) ? FoundationRebarLayer.CoreHorizontal : FoundationRebarLayer.CoreVertical);
					num++;
				}
			}
		}
		return num;
	}

	private static XYZ pPfsqwogftp(FoundationItemModel efj1Pjn2Mp6NNsuaeNp6_0, FoundationPoint3 xlkps6imqmvRkxHBNmU2_0)
	{
		XYZ xYZ = efj1Pjn2Mp6NNsuaeNp6_0.BasePoint ?? XYZ.Zero;
		return new XYZ(xYZ.X + xlkps6imqmvRkxHBNmU2_0.X.UkxndTOb2wG(), xYZ.Y + xlkps6imqmvRkxHBNmU2_0.Y.UkxndTOb2wG(), xYZ.Z + xlkps6imqmvRkxHBNmU2_0.Z.UkxndTOb2wG());
	}

	private int fDYsqQnPV6Z(FoundationRebarSetting foundationRebarSetting_0, Element element_0, List<(double, double)> list_7)
	{
		if (element_0 == null || foundationRebarSetting_0 == null || !foundationRebarSetting_0.IsEnabled)
		{
			return 0;
		}
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation == null || !selectedFoundation.HasSlopedChamferBottom)
		{
			return 0;
		}
		RebarBarType rebarBarType = d80sqNpQsgZ(foundationRebarSetting_0.Diameter);
		if (rebarBarType != null)
		{
			bool flag = foundationRebarSetting_0.Direction == "X";
			double num = YtUsO707DuQ(foundationRebarSetting_0.Diameter);
			XYZ xYZ = selectedFoundation.BasePoint ?? XYZ.Zero;
			XYZ xYZ2 = selectedFoundation.DirectionX ?? XYZ.BasisX;
			XYZ xYZ3 = selectedFoundation.DirectionY ?? XYZ.BasisY;
			List<(double, double)> list = FoundationPreviewBuilder.CClij3Rt2xI(list_7, xYZ2, xYZ3);
			if (list == null || list.Count < 3)
			{
				return 0;
			}
			double num2 = list.Min(((double U, double V) p) => p.U);
			double num3 = list.Max(((double U, double V) p) => p.U);
			double num4 = list.Min(((double U, double V) p) => p.V);
			double num5 = list.Max(((double U, double V) p) => p.V);
			double num6 = ((!flag) ? num4 : num2);
			double num7 = ((!flag) ? num5 : num3);
			double num8 = ((!flag) ? num2 : num4);
			double num9 = ((!flag) ? num3 : num5);
			double num10 = num7 - num6;
			double thickness = selectedFoundation.Thickness;
			double wingThickness = selectedFoundation.WingThickness;
			double num11 = ((!flag) ? selectedFoundation.WingBottomLengthY : selectedFoundation.WingLeftLengthX);
			double num12 = ((!flag) ? selectedFoundation.ChamferRunBottomY : selectedFoundation.ChamferRunLeftX);
			double num13 = ((!flag) ? selectedFoundation.WingTopLengthY : selectedFoundation.WingRightLengthX);
			double num14 = ((!flag) ? selectedFoundation.ChamferRunTopY : selectedFoundation.ChamferRunRightX);
			double num15 = ((!flag) ? selectedFoundation.WingLeftLengthX : selectedFoundation.WingBottomLengthY);
			double num16 = ((!flag) ? selectedFoundation.ChamferRunLeftX : selectedFoundation.ChamferRunBottomY);
			double num17 = ((!flag) ? selectedFoundation.WingRightLengthX : selectedFoundation.WingTopLengthY);
			double num18 = ((!flag) ? selectedFoundation.ChamferRunRightX : selectedFoundation.ChamferRunTopY);
			FoundationRebarSetting foundationRebarSetting2 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "X");
			FoundationRebarSetting foundationRebarSetting3 = BottomRebarList.FirstOrDefault((FoundationRebarSetting r) => r.Direction == "Y");
			double num19 = YtUsO707DuQ(foundationRebarSetting2?.Diameter);
			double num20 = YtUsO707DuQ(foundationRebarSetting3?.Diameter);
			bool isBottomSwap = selectedFoundation.IsBottomSwap;
			double num21 = 0.0;
			if (isBottomSwap)
			{
				num21 = (flag ? num20 : 0.0);
			}
			else
			{
				num21 = ((!flag) ? num19 : 0.0);
			}
			double double_ = thickness - wingThickness + ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom + num / 2.0 + num21;
			double double_2 = ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom + num / 2.0 + num21;
			double num22 = xYZ.Z + double_.UkxndTOb2wG();
			double num23 = xYZ.Z + double_2.UkxndTOb2wG();
			double num24 = SelectedGroup?.CoreRebarSettings?.hjQnyscGLQ6(num) ?? Math.Round(40.0 * num, 0);
			double num25 = ((!(foundationRebarSetting_0.BendLengthInner <= 0.0) && foundationRebarSetting_0.BendLengthInner != 1200.0 && foundationRebarSetting_0.BendLengthInner != 640.0 && foundationRebarSetting_0.BendLengthInner != 480.0) ? foundationRebarSetting_0.BendLengthInner : num24);
			if (!(num25 >= 100.0))
			{
				num25 = num24;
			}
			double num26 = ((foundationRebarSetting_0.BendEnabled && !(foundationRebarSetting_0.BendLength <= 0.0)) ? foundationRebarSetting_0.BendLength : Math.Max(120.0, Math.Min(350.0, wingThickness - ((FoundationSlabModel)J7ysEe0VCUH).CoverTop - ((FoundationSlabModel)J7ysEe0VCUH).CoverBottom))).UkxndTOb2wG();
			double coverSide = ((FoundationSlabModel)J7ysEe0VCUH).CoverSide;
			double num27 = Math.Max(50.0, foundationRebarSetting_0.Spacing);
			double spacing = num27.UkxndTOb2wG();
			XYZ norm = ((!flag) ? xYZ2 : xYZ3);
			int num28 = 0;
			double num29 = num8 + coverSide;
			double num30 = num8 + num15;
			double num31 = num8 + num15;
			double num32 = num8 + num15 + num16;
			double num33 = num9 - num17 - num18;
			double num34 = num9 - num17 - num18;
			double num35 = num9 - num17;
			double num36 = num9 - coverSide;
			double double_3 = num6 + num11 + num12;
			double double_4 = num6 + num10 - num13 - num14;
			double num37 = Math.Min(num10 - coverSide, num11 + num25);
			double num38 = Math.Max(coverSide, num10 - num13 - num25);
			double num39 = num30 - num29;
			if (!(num39 <= 20.0))
			{
				List<Curve> list2 = new List<Curve>();
				XYZ xYZ4 = qWisq6fP9Tt(flag, num6 + coverSide, num29, num22, xYZ, xYZ2, xYZ3);
				XYZ xYZ5 = qWisq6fP9Tt(flag, num7 - coverSide, num29, num22, xYZ, xYZ2, xYZ3);
				if (!foundationRebarSetting_0.BendEnabled || !(num26 > 0.05))
				{
					list2.Add(Line.CreateBound(xYZ4, xYZ5));
				}
				else
				{
					XYZ endpoint = qWisq6fP9Tt(flag, num6 + coverSide, num29, num22 + num26, xYZ, xYZ2, xYZ3);
					XYZ endpoint2 = qWisq6fP9Tt(flag, num7 - coverSide, num29, num22 + num26, xYZ, xYZ2, xYZ3);
					list2.Add(Line.CreateBound(endpoint, xYZ4));
					list2.Add(Line.CreateBound(xYZ4, xYZ5));
					list2.Add(Line.CreateBound(xYZ5, endpoint2));
				}
				try
				{
					Rebar rebar = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar != null)
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num39.UkxndTOb2wG(), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						BFfsqxfWJEd(rebar, FoundationRebarLayer.Bottom, foundationRebarSetting_0.Direction);
						num28++;
					}
				}
				catch (Exception ex)
				{
					Log("CreateSlopedChamferBottomRebars Zone1 error: " + ex.Message);
				}
			}
			double num40 = Math.Sqrt(num16 * num16 + Math.Pow(thickness - wingThickness, 2.0));
			int num41 = Math.Max(1, (int)Math.Round(num40 / num27));
			for (int num42 = 0; num42 < num41; num42++)
			{
				double num43 = ((double)num42 + 0.5) / (double)num41;
				double double_5 = num31 + num43 * num16;
				double num44 = num22 - num43 * (num22 - num23);
				List<Curve> list3 = new List<Curve>();
				XYZ xYZ6 = qWisq6fP9Tt(flag, num6 + coverSide, double_5, num22, xYZ, xYZ2, xYZ3);
				XYZ endpoint3 = qWisq6fP9Tt(flag, num6 + num37, double_5, num22, xYZ, xYZ2, xYZ3);
				if (foundationRebarSetting_0.BendEnabled && num26 > 0.05)
				{
					XYZ endpoint4 = qWisq6fP9Tt(flag, num6 + coverSide, double_5, num22 + num26, xYZ, xYZ2, xYZ3);
					list3.Add(Line.CreateBound(endpoint4, xYZ6));
				}
				list3.Add(Line.CreateBound(xYZ6, endpoint3));
				try
				{
					Rebar rebar2 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar2 != null)
					{
						BFfsqxfWJEd(rebar2, FoundationRebarLayer.Bottom, foundationRebarSetting_0.Direction);
						num28++;
					}
				}
				catch
				{
				}
				List<Curve> list4 = new List<Curve>();
				XYZ endpoint5 = qWisq6fP9Tt(flag, num6 + num38, double_5, num22, xYZ, xYZ2, xYZ3);
				XYZ xYZ7 = qWisq6fP9Tt(flag, num6 + num10 - coverSide, double_5, num22, xYZ, xYZ2, xYZ3);
				list4.Add(Line.CreateBound(endpoint5, xYZ7));
				if (foundationRebarSetting_0.BendEnabled && num26 > 0.05)
				{
					XYZ endpoint6 = qWisq6fP9Tt(flag, num6 + num10 - coverSide, double_5, num22 + num26, xYZ, xYZ2, xYZ3);
					list4.Add(Line.CreateBound(xYZ7, endpoint6));
				}
				try
				{
					Rebar rebar3 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list4, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar3 != null)
					{
						BFfsqxfWJEd(rebar3, FoundationRebarLayer.Bottom, foundationRebarSetting_0.Direction);
						num28++;
					}
				}
				catch
				{
				}
				double num45 = (num22 - num44).swCnd3aqcXu();
				double num46 = Math.Sqrt(num12 * num12 + num45 * num45);
				double num47 = ((num46 <= 0.0) ? 0.7071 : (num12 / num46));
				double num48 = ((num46 <= 0.0) ? 0.7071 : (num45 / num46));
				double num49 = Math.Sqrt(num14 * num14 + num45 * num45);
				double num50 = ((num49 <= 0.0) ? 0.7071 : (num14 / num49));
				double num51 = ((num49 <= 0.0) ? 0.7071 : (num45 / num49));
				double num52 = num11 - num47 * num25;
				double double_6 = num22.swCnd3aqcXu() + num48 * num25;
				double num53 = num10 - num13 + num50 * num25;
				double double_7 = num22.swCnd3aqcXu() + num51 * num25;
				List<Curve> list5 = new List<Curve>();
				XYZ xYZ8 = qWisq6fP9Tt(flag, num6 + num52, double_5, double_6.UkxndTOb2wG(), xYZ, xYZ2, xYZ3);
				XYZ xYZ9 = qWisq6fP9Tt(flag, double_3, double_5, num44, xYZ, xYZ2, xYZ3);
				XYZ xYZ10 = qWisq6fP9Tt(flag, double_4, double_5, num44, xYZ, xYZ2, xYZ3);
				XYZ xYZ11 = qWisq6fP9Tt(flag, num6 + num53, double_5, double_7.UkxndTOb2wG(), xYZ, xYZ2, xYZ3);
				if (!(xYZ8.DistanceTo(xYZ9) <= QsjsELA8JSh.Application.ShortCurveTolerance))
				{
					list5.Add(Line.CreateBound(xYZ8, xYZ9));
				}
				if (!(xYZ9.DistanceTo(xYZ10) <= QsjsELA8JSh.Application.ShortCurveTolerance))
				{
					list5.Add(Line.CreateBound(xYZ9, xYZ10));
				}
				if (!(xYZ10.DistanceTo(xYZ11) <= QsjsELA8JSh.Application.ShortCurveTolerance))
				{
					list5.Add(Line.CreateBound(xYZ10, xYZ11));
				}
				if (list5.Count != 3)
				{
					continue;
				}
				try
				{
					Rebar rebar4 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list5, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar4 != null)
					{
						BFfsqxfWJEd(rebar4, FoundationRebarLayer.Bottom, foundationRebarSetting_0.Direction);
						num28++;
					}
				}
				catch
				{
				}
			}
			double num54 = num33 - num32;
			if (!(num54 <= 20.0))
			{
				List<Curve> list6 = new List<Curve>();
				XYZ xYZ12 = qWisq6fP9Tt(flag, num6 + coverSide, num32, num22, xYZ, xYZ2, xYZ3);
				XYZ endpoint7 = qWisq6fP9Tt(flag, num6 + num37, num32, num22, xYZ, xYZ2, xYZ3);
				if (!foundationRebarSetting_0.BendEnabled || !(num26 > 0.05))
				{
					list6.Add(Line.CreateBound(xYZ12, endpoint7));
				}
				else
				{
					XYZ endpoint8 = qWisq6fP9Tt(flag, num6 + coverSide, num32, num22 + num26, xYZ, xYZ2, xYZ3);
					list6.Add(Line.CreateBound(endpoint8, xYZ12));
					list6.Add(Line.CreateBound(xYZ12, endpoint7));
				}
				try
				{
					Rebar rebar5 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list6, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar5 != null)
					{
						rebar5.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num54.UkxndTOb2wG(), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						BFfsqxfWJEd(rebar5, FoundationRebarLayer.Bottom, foundationRebarSetting_0.Direction);
						num28++;
					}
				}
				catch (Exception ex2)
				{
					Log("CreateSlopedChamferBottomRebars WingLeft error: " + ex2.Message);
				}
				List<Curve> list7 = new List<Curve>();
				XYZ endpoint9 = qWisq6fP9Tt(flag, num6 + num38, num32, num22, xYZ, xYZ2, xYZ3);
				XYZ xYZ13 = qWisq6fP9Tt(flag, num6 + num10 - coverSide, num32, num22, xYZ, xYZ2, xYZ3);
				if (!foundationRebarSetting_0.BendEnabled || !(num26 > 0.05))
				{
					list7.Add(Line.CreateBound(endpoint9, xYZ13));
				}
				else
				{
					XYZ endpoint10 = qWisq6fP9Tt(flag, num6 + num10 - coverSide, num32, num22 + num26, xYZ, xYZ2, xYZ3);
					list7.Add(Line.CreateBound(endpoint9, xYZ13));
					list7.Add(Line.CreateBound(xYZ13, endpoint10));
				}
				try
				{
					Rebar rebar6 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list7, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar6 != null)
					{
						rebar6.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num54.UkxndTOb2wG(), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						BFfsqxfWJEd(rebar6, FoundationRebarLayer.Bottom, foundationRebarSetting_0.Direction);
						num28++;
					}
				}
				catch (Exception ex3)
				{
					Log("CreateSlopedChamferBottomRebars WingRight error: " + ex3.Message);
				}
				try
				{
					double num55 = (num22 - num23).swCnd3aqcXu();
					double num56 = Math.Sqrt(num12 * num12 + num55 * num55);
					double num57 = ((num56 <= 0.0) ? 0.7071 : (num12 / num56));
					double num58 = ((num56 <= 0.0) ? 0.7071 : (num55 / num56));
					double num59 = Math.Sqrt(num14 * num14 + num55 * num55);
					double num60 = ((num59 <= 0.0) ? 0.7071 : (num14 / num59));
					double num61 = ((num59 <= 0.0) ? 0.7071 : (num55 / num59));
					double num62 = num11 - num57 * num25;
					double double_8 = num22.swCnd3aqcXu() + num58 * num25;
					double num63 = num10 - num13 + num60 * num25;
					double double_9 = num22.swCnd3aqcXu() + num61 * num25;
					XYZ xYZ14 = qWisq6fP9Tt(flag, num6 + num62, num32, double_8.UkxndTOb2wG(), xYZ, xYZ2, xYZ3);
					XYZ xYZ15 = qWisq6fP9Tt(flag, double_3, num32, num23, xYZ, xYZ2, xYZ3);
					XYZ xYZ16 = qWisq6fP9Tt(flag, double_4, num32, num23, xYZ, xYZ2, xYZ3);
					XYZ xYZ17 = qWisq6fP9Tt(flag, num6 + num63, num32, double_9.UkxndTOb2wG(), xYZ, xYZ2, xYZ3);
					List<Curve> list8 = new List<Curve>();
					if (!(xYZ14.DistanceTo(xYZ15) <= QsjsELA8JSh.Application.ShortCurveTolerance))
					{
						list8.Add(Line.CreateBound(xYZ14, xYZ15));
					}
					if (!(xYZ15.DistanceTo(xYZ16) <= QsjsELA8JSh.Application.ShortCurveTolerance))
					{
						list8.Add(Line.CreateBound(xYZ15, xYZ16));
					}
					if (!(xYZ16.DistanceTo(xYZ17) <= QsjsELA8JSh.Application.ShortCurveTolerance))
					{
						list8.Add(Line.CreateBound(xYZ16, xYZ17));
					}
					if (list8.Count == 3)
					{
						Rebar rebar7 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list8, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
						if (rebar7 != null)
						{
							rebar7.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num54.UkxndTOb2wG(), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							BFfsqxfWJEd(rebar7, FoundationRebarLayer.Bottom, foundationRebarSetting_0.Direction);
							num28++;
						}
					}
				}
				catch (Exception ex4)
				{
					Log("CreateSlopedChamferBottomRebars SlopedDeep error: " + ex4.Message);
				}
			}
			double num64 = Math.Sqrt(num18 * num18 + Math.Pow(thickness - wingThickness, 2.0));
			int num65 = Math.Max(1, (int)Math.Round(num64 / num27));
			for (int num66 = 0; num66 < num65; num66++)
			{
				double num67 = ((double)num66 + 0.5) / (double)num65;
				double double_10 = num34 + num67 * num18;
				double double_11 = num23 + num67 * (num22 - num23);
				List<Curve> list9 = new List<Curve>();
				XYZ xYZ18 = qWisq6fP9Tt(flag, num6 + coverSide, double_10, num22, xYZ, xYZ2, xYZ3);
				XYZ endpoint11 = qWisq6fP9Tt(flag, num6 + num37, double_10, num22, xYZ, xYZ2, xYZ3);
				if (foundationRebarSetting_0.BendEnabled && num26 > 0.05)
				{
					XYZ endpoint12 = qWisq6fP9Tt(flag, num6 + coverSide, double_10, num22 + num26, xYZ, xYZ2, xYZ3);
					list9.Add(Line.CreateBound(endpoint12, xYZ18));
				}
				list9.Add(Line.CreateBound(xYZ18, endpoint11));
				try
				{
					Rebar rebar8 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list9, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar8 != null)
					{
						BFfsqxfWJEd(rebar8, FoundationRebarLayer.Bottom, foundationRebarSetting_0.Direction);
						num28++;
					}
				}
				catch
				{
				}
				List<Curve> list10 = new List<Curve>();
				XYZ endpoint13 = qWisq6fP9Tt(flag, num6 + num38, double_10, num22, xYZ, xYZ2, xYZ3);
				XYZ xYZ19 = qWisq6fP9Tt(flag, num6 + num10 - coverSide, double_10, num22, xYZ, xYZ2, xYZ3);
				list10.Add(Line.CreateBound(endpoint13, xYZ19));
				if (foundationRebarSetting_0.BendEnabled && num26 > 0.05)
				{
					XYZ endpoint14 = qWisq6fP9Tt(flag, num6 + num10 - coverSide, double_10, num22 + num26, xYZ, xYZ2, xYZ3);
					list10.Add(Line.CreateBound(xYZ19, endpoint14));
				}
				try
				{
					Rebar rebar9 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list10, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar9 != null)
					{
						BFfsqxfWJEd(rebar9, FoundationRebarLayer.Bottom, foundationRebarSetting_0.Direction);
						num28++;
					}
				}
				catch
				{
				}
				List<Curve> list11 = new List<Curve>();
				XYZ xYZ20 = qWisq6fP9Tt(flag, num6 + num11 - num25, double_10, num22, xYZ, xYZ2, xYZ3);
				XYZ xYZ21 = qWisq6fP9Tt(flag, num6 + num11, double_10, num22, xYZ, xYZ2, xYZ3);
				XYZ xYZ22 = qWisq6fP9Tt(flag, double_3, double_10, double_11, xYZ, xYZ2, xYZ3);
				XYZ xYZ23 = qWisq6fP9Tt(flag, double_4, double_10, double_11, xYZ, xYZ2, xYZ3);
				XYZ xYZ24 = qWisq6fP9Tt(flag, num6 + num10 - num13, double_10, num22, xYZ, xYZ2, xYZ3);
				XYZ xYZ25 = qWisq6fP9Tt(flag, num6 + num10 - num13 + num25, double_10, num22, xYZ, xYZ2, xYZ3);
				if (!(xYZ20.DistanceTo(xYZ21) <= QsjsELA8JSh.Application.ShortCurveTolerance))
				{
					list11.Add(Line.CreateBound(xYZ20, xYZ21));
				}
				if (!(xYZ21.DistanceTo(xYZ22) <= QsjsELA8JSh.Application.ShortCurveTolerance))
				{
					list11.Add(Line.CreateBound(xYZ21, xYZ22));
				}
				if (!(xYZ22.DistanceTo(xYZ23) <= QsjsELA8JSh.Application.ShortCurveTolerance))
				{
					list11.Add(Line.CreateBound(xYZ22, xYZ23));
				}
				if (!(xYZ23.DistanceTo(xYZ24) <= QsjsELA8JSh.Application.ShortCurveTolerance))
				{
					list11.Add(Line.CreateBound(xYZ23, xYZ24));
				}
				if (!(xYZ24.DistanceTo(xYZ25) <= QsjsELA8JSh.Application.ShortCurveTolerance))
				{
					list11.Add(Line.CreateBound(xYZ24, xYZ25));
				}
				if (list11.Count != 5)
				{
					continue;
				}
				try
				{
					Rebar rebar10 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list11, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar10 != null)
					{
						BFfsqxfWJEd(rebar10, FoundationRebarLayer.Bottom, foundationRebarSetting_0.Direction);
						num28++;
					}
				}
				catch
				{
				}
			}
			double num68 = num36 - num35;
			if (num68 > 20.0)
			{
				List<Curve> list12 = new List<Curve>();
				XYZ xYZ26 = qWisq6fP9Tt(flag, num6 + coverSide, num35, num22, xYZ, xYZ2, xYZ3);
				XYZ xYZ27 = qWisq6fP9Tt(flag, num7 - coverSide, num35, num22, xYZ, xYZ2, xYZ3);
				if (!foundationRebarSetting_0.BendEnabled || !(num26 > 0.05))
				{
					list12.Add(Line.CreateBound(xYZ26, xYZ27));
				}
				else
				{
					XYZ endpoint15 = qWisq6fP9Tt(flag, num6 + coverSide, num35, num22 + num26, xYZ, xYZ2, xYZ3);
					XYZ endpoint16 = qWisq6fP9Tt(flag, num7 - coverSide, num35, num22 + num26, xYZ, xYZ2, xYZ3);
					list12.Add(Line.CreateBound(endpoint15, xYZ26));
					list12.Add(Line.CreateBound(xYZ26, xYZ27));
					list12.Add(Line.CreateBound(xYZ27, endpoint16));
				}
				try
				{
					Rebar rebar11 = RebarApiCompat.CreateFromCurves(QsjsELA8JSh, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, list12, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar11 != null)
					{
						rebar11.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num68.UkxndTOb2wG(), barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						BFfsqxfWJEd(rebar11, FoundationRebarLayer.Bottom, foundationRebarSetting_0.Direction);
						num28++;
					}
				}
				catch (Exception ex5)
				{
					Log("CreateSlopedChamferBottomRebars Zone5 error: " + ex5.Message);
				}
			}
			return num28;
		}
		Log("BarType '" + foundationRebarSetting_0.Diameter + "' not found for sloped chamfer bottom.");
		return 0;
	}

	private static XYZ qWisq6fP9Tt(bool bool_41, double double_16, double double_17, double double_18, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double double_19 = (bool_41 ? double_16 : double_17);
		double double_20 = ((!bool_41) ? double_16 : double_17);
		double num = double_19.UkxndTOb2wG();
		double num2 = double_20.UkxndTOb2wG();
		return new XYZ(xyz_0.X + num * xyz_1.X + num2 * xyz_2.X, xyz_0.Y + num * xyz_1.Y + num2 * xyz_2.Y, double_18);
	}

	static FoundationSlabDetailingViewModel()
	{
		LJosKog8pF6 = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		cUSsKkE2CHp = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
		egPs4jixYvd = new Dictionary<string, Autodesk.Revit.DB.Color>();
		KvHs4NF2A5j = new Random();
	}

	[CompilerGenerated]
	private void fcasqrt1FmI(object object_6)
	{
		if (object_6 is string a)
		{
			if (string.Equals(a, "Schedule", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Step3", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "3", StringComparison.OrdinalIgnoreCase))
			{
				pXVs5QPjj6v(3);
			}
			else if (string.Equals(a, "Shop", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "Step2", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "2", StringComparison.OrdinalIgnoreCase))
			{
				pXVs5QPjj6v(2);
			}
			else
			{
				pXVs5QPjj6v(1);
			}
		}
		else
		{
			pXVs5QPjj6v((IsShopDrawingMode || IsScheduleManagerMode) ? 1 : 2);
		}
	}

	[CompilerGenerated]
	private void mUksqXIhCUj(object object_6)
	{
		if (SelectedFoundation != null)
		{
			SelectedFoundation.SectionLookSignX = -SelectedFoundation.SectionLookSignX;
			OnPropertyChanged("SectionLookXText");
			k8JsOvnBgVM();
		}
	}

	[CompilerGenerated]
	private void rQIsq0HWqqT(object object_6)
	{
		if (SelectedFoundation != null)
		{
			SelectedFoundation.SectionLookSignY = -SelectedFoundation.SectionLookSignY;
			OnPropertyChanged("SectionLookYText");
			k8JsOvnBgVM();
		}
	}

	[CompilerGenerated]
	private void QoYsq24lqHS(object object_6)
	{
		if (SelectedFoundation != null)
		{
			SelectedFoundation.nrin2cslol9(IgnoreWallAsColumnNeck);
			ActiveSectionCutPickTarget = "None";
			Le9s5uikuE0();
			k8JsOvnBgVM();
		}
	}

	[CompilerGenerated]
	private void pclsqfXmlq9(object object_6)
	{
		ActiveSectionCutPickTarget = ((!(ActiveSectionCutPickTarget == "MC1")) ? "MC1" : "None");
	}

	[CompilerGenerated]
	private void Od5sqIlP39Q(object object_6)
	{
		ActiveSectionCutPickTarget = ((!(ActiveSectionCutPickTarget == "MC2")) ? "MC2" : "None");
	}

	[CompilerGenerated]
	private void RWVsqyOYpdt(object object_6)
	{
		ActiveSectionCutPickTarget = ((!(ActiveSectionCutPickTarget == "FarClip")) ? "FarClip" : "None");
	}

	[CompilerGenerated]
	private void A06sqSf1vqA(object object_6)
	{
		ActiveSectionCutPickTarget = ((!IsSectionCutPickModeActive) ? "FarClip" : "None");
	}

	[CompilerGenerated]
	private void q2GsqWQmhWL(object object_6)
	{
		HasPendingParameterChanges = false;
		G1Os7d8nVvP();
		Y7SsuhtKKXb();
		k8JsOvnBgVM();
	}

	[CompilerGenerated]
	private void tJLsq8p87VJ(object object_6)
	{
		dyts1uAeqAf();
	}

	[CompilerGenerated]
	private void I40sq5YqGfv(object object_6)
	{
		IsPickingTitleBlockRegion = !IsPickingTitleBlockRegion;
	}

	[CompilerGenerated]
	private void FICsquiBjZb(object object_6)
	{
		IsPickingTitleBlockRegion = false;
		TitleBlockMetrics selectedRevitTitleBlock = SelectedRevitTitleBlock;
		if (selectedRevitTitleBlock != null)
		{
			selectedRevitTitleBlock.InnerMinXRatio = selectedRevitTitleBlock.DefaultInnerMinXRatio;
			selectedRevitTitleBlock.InnerMinYRatio = selectedRevitTitleBlock.DefaultInnerMinYRatio;
			selectedRevitTitleBlock.InnerMaxXRatio = selectedRevitTitleBlock.DefaultInnerMaxXRatio;
			selectedRevitTitleBlock.InnerMaxYRatio = selectedRevitTitleBlock.DefaultInnerMaxYRatio;
			selectedRevitTitleBlock.InnerWidthMm = Math.Round(selectedRevitTitleBlock.WidthMm * (selectedRevitTitleBlock.InnerMaxXRatio - selectedRevitTitleBlock.InnerMinXRatio), 0);
			selectedRevitTitleBlock.InnerHeightMm = Math.Round(selectedRevitTitleBlock.HeightMm * (selectedRevitTitleBlock.InnerMaxYRatio - selectedRevitTitleBlock.InnerMinYRatio), 0);
			selectedRevitTitleBlock.HasCustomPickedRegion = false;
		}
		k8JsOvnBgVM();
	}

	[CompilerGenerated]
	private void lBdsq1ErSIX(object object_6)
	{
		EKYs1cXCtOp();
	}

	[CompilerGenerated]
	private void DLNsq7nlHp9(object object_6)
	{
		X7Ys1yTBKUk();
	}

	[CompilerGenerated]
	private void mWXsqOv5QeL(object object_6)
	{
		plYsuHeeool();
	}

	[CompilerGenerated]
	private void wKFsqqovgO4(object object_6)
	{
		mxQs5zWYrHY();
	}

	[CompilerGenerated]
	private void bkJsqgbDCOU(object object_6)
	{
		j6qsuVBX4AO();
	}

	[CompilerGenerated]
	private void jW8sqa6hQb5(object object_6)
	{
		ghMsui5lhsu();
	}

	[CompilerGenerated]
	private void S8nsqKSNwJ5(object object_6)
	{
		EW8sueYEtxE();
	}

	[CompilerGenerated]
	private void OOFsqEnAFGu(object object_6)
	{
		VD4sulxKxkh();
	}

	[CompilerGenerated]
	private void O1Lsq4lT8jO(object object_6)
	{
		DhWsuMSC7BJ();
	}

	[CompilerGenerated]
	private void hmysqo9IFO5(object object_6)
	{
		OMFsunHgBn1();
	}

	[CompilerGenerated]
	private void T0jsqkh0mXh(object object_6)
	{
		d17susOh8nh();
	}

	[CompilerGenerated]
	private void yupsqADfIuN(object object_6)
	{
		t2Es7Mv5OTq(bool_41: false);
	}

	[CompilerGenerated]
	private void EJQsqF2yyKM(object object_6)
	{
		t2Es7Mv5OTq(bool_41: true);
	}

	[CompilerGenerated]
	private void JhfsqYELoui(object object_6)
	{
		ejcs7ePcVoc();
	}

	[CompilerGenerated]
	private void eHbsqdC0aLM(object object_6)
	{
		pXVs5QPjj6v(1);
	}

	[CompilerGenerated]
	private void UOJsqpfss06(object object_6)
	{
		pXVs5QPjj6v(2);
	}

	[CompilerGenerated]
	private void n9hsqt7LCCs(object object_6)
	{
		pXVs5QPjj6v(3);
	}

	[CompilerGenerated]
	private void JjKsqzsgAca(object object_6)
	{
		M9Csuvpm6Xr();
	}

	[CompilerGenerated]
	private void p3XsgVbhyHp(object object_6)
	{
		E6ws52Ug3tb("Drag");
	}

	[CompilerGenerated]
	private void yqjsgnp327k(object object_6)
	{
		E6ws52Ug3tb("Section");
	}

	[CompilerGenerated]
	private void wyOsgs9PeGw(object object_6)
	{
		E6ws52Ug3tb("Region");
	}

	[CompilerGenerated]
	private void P2VsgHAe5de(object object_6)
	{
		OMFsunHgBn1();
	}

	[CompilerGenerated]
	private void oyZsgUCMW3x(object object_6)
	{
		d17susOh8nh();
	}

	[CompilerGenerated]
	private void EhUsgLJxIHx(object object_6)
	{
		DIDs5SsE4KP();
	}

	[CompilerGenerated]
	internal static System.Windows.Controls.Button oPQsgCDYQTs(object object_6, double double_16)
	{
		return new System.Windows.Controls.Button
		{
			Content = object_6,
			Width = double_16,
			Height = 28.0,
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0)
		};
	}

	[CompilerGenerated]
	private void vAssgiq9NFR(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument uidocument_ = uiapplication_0.ActiveUIDocument ?? new UIDocument(QsjsELA8JSh);
			MbCtMongCocViewModel yaT30IDvRKd = new MbCtMongCocViewModel(uidocument_);
			if (!ikWsKa88QG4)
			{
				WMUs5FFHoq5();
			}
			yaT30IDvRKd.m6ri7Mfn4EI(RevitPlanBottomConfigName);
			MbCtMongCocWindow mbCtMongCocWindow = new MbCtMongCocWindow(yaT30IDvRKd);
			mbCtMongCocWindow.Closed += (object? sender, EventArgs e) =>
			{
				try
				{
					yaT30IDvRKd.cDji79ERpoR();
					DIDs5SsE4KP();
					if (!string.IsNullOrWhiteSpace(yaT30IDvRKd.SelectedConfigName))
					{
						RevitPlanBottomConfigName = yaT30IDvRKd.SelectedConfigName;
						if (RevitPlanTopConfigName == "Default")
						{
							RevitPlanTopConfigName = yaT30IDvRKd.SelectedConfigName;
						}
					}
				}
				catch
				{
				}
			};
			xkTs55o7cxx(mbCtMongCocWindow);
			mbCtMongCocWindow.Show();
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Không thể mở Cài đặt MBCT Móng Cọc: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	[CompilerGenerated]
	private void tndsgeJTca4(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument uidocument_ = uiapplication_0.ActiveUIDocument ?? new UIDocument(QsjsELA8JSh);
			McnMongCocViewModel wtn30Wpqstx = new McnMongCocViewModel(uidocument_);
			if (!ikWsKa88QG4)
			{
				WMUs5FFHoq5();
			}
			wtn30Wpqstx.i27ihz84SAM(RevitSectionConfigName);
			McnMongCocWindow mcnMongCocWindow2 = new McnMongCocWindow(wtn30Wpqstx);
			mcnMongCocWindow2.Closed += (object? sender, EventArgs e) =>
			{
				try
				{
					wtn30Wpqstx.f7XiwVO3nbb();
					DIDs5SsE4KP();
					if (!string.IsNullOrWhiteSpace(wtn30Wpqstx.SelectedConfigName))
					{
						RevitSectionConfigName = wtn30Wpqstx.SelectedConfigName;
					}
				}
				catch
				{
				}
			};
			xkTs55o7cxx(mcnMongCocWindow2);
			mcnMongCocWindow2.Show();
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Không thể mở Cài đặt MCN Móng Cọc: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	[CompilerGenerated]
	internal static TextBlock ohQsglmSKUc(string string_20)
	{
		return new TextBlock
		{
			Text = string_20,
			FontWeight = FontWeights.SemiBold,
			FontSize = 12.0,
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 181, 246)),
			Margin = new Thickness(0.0, 8.0, 0.0, 6.0)
		};
	}

	[CompilerGenerated]
	internal static System.Windows.Controls.CheckBox DngsgMtrICk(object object_6, bool bool_41, Action<bool> action_2)
	{
		System.Windows.Controls.CheckBox checkBox = new System.Windows.Controls.CheckBox();
		checkBox.Content = object_6;
		checkBox.IsChecked = bool_41;
		checkBox.Margin = new Thickness(0.0, 3.0, 0.0, 3.0);
		checkBox.Foreground = Brushes.WhiteSmoke;
		checkBox.Checked += (object sender, RoutedEventArgs e) =>
		{
			action_2(obj: true);
		};
		checkBox.Unchecked += (object sender, RoutedEventArgs e) =>
		{
			action_2(obj: false);
		};
		return checkBox;
	}

	[CompilerGenerated]
	internal static FrameworkElement vCMsg9LK8Ie(string string_20, string string_21, Action<string> action_2)
	{
		System.Windows.Controls.Grid grid = new System.Windows.Controls.Grid
		{
			Margin = new Thickness(0.0, 3.0, 0.0, 3.0),
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(240.0)
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				}
			}
		};
		TextBlock element = new TextBlock
		{
			Text = string_20,
			VerticalAlignment = VerticalAlignment.Center,
			Foreground = Brushes.LightGray
		};
		System.Windows.Controls.TextBox vFo32xgwDMf = new System.Windows.Controls.TextBox
		{
			Text = string_21,
			Height = 26.0,
			VerticalContentAlignment = VerticalAlignment.Center,
			Padding = new Thickness(6.0, 0.0, 6.0, 0.0)
		};
		vFo32xgwDMf.TextChanged += (object sender, TextChangedEventArgs e) =>
		{
			action_2(vFo32xgwDMf.Text);
		};
		System.Windows.Controls.Grid.SetColumn(element, 0);
		System.Windows.Controls.Grid.SetColumn(vFo32xgwDMf, 1);
		grid.Children.Add(element);
		grid.Children.Add(vFo32xgwDMf);
		return grid;
	}

	[CompilerGenerated]
	internal static FrameworkElement qktsgxKIVxx(string string_20, double double_16, Action<double> action_2)
	{
		System.Windows.Controls.Grid grid = new System.Windows.Controls.Grid
		{
			Margin = new Thickness(0.0, 3.0, 0.0, 3.0),
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(240.0)
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				}
			}
		};
		TextBlock element = new TextBlock
		{
			Text = string_20,
			VerticalAlignment = VerticalAlignment.Center,
			Foreground = Brushes.LightGray
		};
		System.Windows.Controls.TextBox oLG32jHwe9a = new System.Windows.Controls.TextBox
		{
			Text = double_16.ToString("F0", CultureInfo.InvariantCulture),
			Height = 26.0,
			VerticalContentAlignment = VerticalAlignment.Center,
			Padding = new Thickness(6.0, 0.0, 6.0, 0.0)
		};
		oLG32jHwe9a.TextChanged += (object sender, TextChangedEventArgs e) =>
		{
			if (double.TryParse(oLG32jHwe9a.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && result > 0.0)
			{
				action_2(result);
			}
		};
		System.Windows.Controls.Grid.SetColumn(element, 0);
		System.Windows.Controls.Grid.SetColumn(oLG32jHwe9a, 1);
		grid.Children.Add(element);
		grid.Children.Add(oLG32jHwe9a);
		return grid;
	}

	[CompilerGenerated]
	private bool DlDsgN3ktPR(FoundationGroupModel foundationGroupModel_1)
	{
		if (foundationGroupModel_1.Foundations != null)
		{
			return foundationGroupModel_1.Foundations.Contains(SelectedFoundation);
		}
		return false;
	}

	[CompilerGenerated]
	internal static (double, double) fQ1sgPvBMld(Viewport viewport_0)
	{
		if (viewport_0 != null)
		{
			try
			{
				Outline boxOutline = viewport_0.GetBoxOutline();
				return (Math.Max(0.02, boxOutline.MaximumPoint.X - boxOutline.MinimumPoint.X), Math.Max(0.02, boxOutline.MaximumPoint.Y - boxOutline.MinimumPoint.Y));
			}
			catch
			{
				return (0.3, 0.3);
			}
		}
		return (0.0, 0.0);
	}

	[CompilerGenerated]
	internal static string dY4sgR2iPhT(string string_20, int int_4)
	{
		if (string_20.Length <= int_4)
		{
			return string_20;
		}
		return string_20.Substring(0, int_4);
	}

	[CompilerGenerated]
	internal static string YvhsgDNKU9K(object object_6)
	{
		return SO2s1X1F3cr((string)(object_6 ?? ""));
	}

	[CompilerGenerated]
	internal static string REGsghhrcME(object object_6)
	{
		return ((string)(object_6 ?? "")).Replace("%%c", "Ø").Replace("%%C", "Ø").Replace("%%p", "±")
			.Replace("%%P", "±");
	}

	[CompilerGenerated]
	private void FGWsgwhFJB3(object object_6)
	{
		SelectedDraftingViewTemplate = object_6 as string;
	}

	[CompilerGenerated]
	private void t9osgQ1LbH1(object object_6)
	{
		dRys7nZVOVh();
	}

	[CompilerGenerated]
	private void rTesg6kJEYZ()
	{
		vlis7U4kmgi(bool_41: true);
	}

	[CompilerGenerated]
	private void TwCsgrlDrhD(IReadOnlyList<RebarScheduleRowItem> ireadOnlyList_0)
	{
		ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb("", QsjsELA8JSh, "FOUNDATION");
		object obj;
		if (ireadOnlyList_0 != null)
		{
			obj = (ireadOnlyList_0 as IList<RebarScheduleRowItem>) ?? ireadOnlyList_0.ToList();
		}
		else
		{
			IList<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
			obj = list;
		}
		IList<RebarScheduleRowItem> ilist_ = (IList<RebarScheduleRowItem>)obj;
		shopDomainSyncState.ScheduleOverrides = ShopDomainSyncService.PcesN29V71f(ilist_, shopDomainSyncState.ScheduleOverrides);
		ShopDomainSyncService.txQsNhpcOuh("", QsjsELA8JSh, shopDomainSyncState);
	}

	[CompilerGenerated]
	private void s3OsgXBgVBk()
	{
		ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb("", QsjsELA8JSh, "FOUNDATION");
		shopDomainSyncState.ScheduleOverrides?.Clear();
		ShopDomainSyncService.txQsNhpcOuh("", QsjsELA8JSh, shopDomainSyncState);
		vlis7U4kmgi(bool_41: false);
	}

	[CompilerGenerated]
	private void S60sg0e7ac5(Window window_0, ScheduleExportRequest scheduleExportRequest_0)
	{
		AELs7LC3bDQ(window_0, scheduleExportRequest_0);
	}

	[CompilerGenerated]
	private void KZ5sg2TCuHB(Window window_0)
	{
		FoundationScheduleManagerVM.ExportRevitScheduleDraftingCommand?.Execute(window_0);
	}

	[CompilerGenerated]
	private void mausgf1G4mj(object object_6)
	{
		Lybs7Cm8x9T();
	}

	[CompilerGenerated]
	internal static string NfgsgSXpKmj(object object_6)
	{
		return ((string)(object_6 ?? "")).Replace("%%c", "Ø").Replace("%%C", "Ø").Replace("%%p", "±")
			.Replace("%%P", "±");
	}

	[CompilerGenerated]
	private void ofksg8U6gk2(object object_6)
	{
		FoundationItemModel selectedFoundation = SelectedFoundation;
		if (selectedFoundation == null)
		{
			return;
		}
		string Ein3yJ8D6rE = hNws73HFvY4(selectedFoundation, "", bool_41: false);
		foreach (string item in CurrentDocLayouts.Keys.Where((string x) => x.StartsWith(Ein3yJ8D6rE, StringComparison.OrdinalIgnoreCase)).ToList())
		{
			CurrentDocLayouts.Remove(item);
		}
		mGBs7Tkx8rc();
		OnPropertyChanged("HasCustomViewLayout");
		k8JsOvnBgVM();
	}

	[CompilerGenerated]
	private bool Y7msg5nbaf2(FoundationTreeItem foundationTreeItem_1)
	{
		return foundationTreeItem_1.Parent == Xq5sEds10VO;
	}

	[CompilerGenerated]
	private void edysguHQnVi(object object_6)
	{
		string text = object_6?.ToString();
		if (!IsTopSettingsExpanded || !(CurrentMode == text))
		{
			CurrentMode = text;
			IsTopSettingsExpanded = true;
		}
		else
		{
			IsTopSettingsExpanded = false;
		}
	}

	[CompilerGenerated]
	private void BJDsg1ne03r(object object_6)
	{
		IsTopSettingsExpanded = !IsTopSettingsExpanded;
	}

	[CompilerGenerated]
	private void I3vsg7auD0B(object object_6)
	{
		ConstructionSubTab = object_6?.ToString();
	}

	[CompilerGenerated]
	private void tkGsgO2rk9C(object object_6)
	{
		IsFoundationListExpanded = !IsFoundationListExpanded;
	}

	[CompilerGenerated]
	private void C6csgqEWv8r(object object_6)
	{
		ExecuteApply(object_6);
	}

	[CompilerGenerated]
	private void K99sggyAdqW(object object_6)
	{
		k8JsOvnBgVM();
	}

	[CompilerGenerated]
	private void H38sga9CwBS(object object_6)
	{
		fTksOCD3tWE(bool_41: true);
	}

	[CompilerGenerated]
	private void XOVsgKUVH1y(object object_6)
	{
		fTksOCD3tWE(bool_41: false);
	}

	[CompilerGenerated]
	private void HkTsgEt52iG(object object_6)
	{
		Iqss75aZ6s8();
	}

	[CompilerGenerated]
	private void bMOsg46kPhP(object object_6)
	{
		lLys7E8ig4s();
	}

	[CompilerGenerated]
	private void P1JsgoCaHAD(object object_6)
	{
		Qous71NXIal();
	}

	[CompilerGenerated]
	private void w4EsgkQruDc(object object_6)
	{
		zcps7K1Ou0f();
	}

	[CompilerGenerated]
	private void Qx2sgAsgnhR(object object_6)
	{
		SelectedLeftTabIndex = 1;
	}

	[CompilerGenerated]
	private void h5WsgFxJQSk(object object_6)
	{
		SelectedLeftTabIndex = 0;
	}

	[CompilerGenerated]
	private void EgYsgYXoM5A(object object_6)
	{
		uuos7uWOKl9(object_6);
	}

	[CompilerGenerated]
	private void UOUsgd0KlFp(object object_6)
	{
		ebBs70YHORm();
	}

	[CompilerGenerated]
	private void N1Psgpfmti5(object object_6)
	{
		Yu1s76rWb8v();
	}

	[CompilerGenerated]
	private void jlesgt5i9HI(object object_6)
	{
		r5Ns7X9wUV4();
	}

	[CompilerGenerated]
	private void M1lsgzjBLgm(object? sender, EventArgs e)
	{
		KGqsEx13qwS.Stop();
		k8JsOvnBgVM();
	}

	[CompilerGenerated]
	private void sK9saVfuNfA(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (FoundationRebarSetting newItem in e.NewItems)
			{
				newItem.PropertyChanged += l4vs7kVVbPs;
			}
		}
		hQIs7obfkhR();
	}

	[CompilerGenerated]
	private void H8XsanXQgjc(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (FoundationRebarSetting newItem in e.NewItems)
			{
				newItem.PropertyChanged += l4vs7kVVbPs;
			}
		}
		hQIs7obfkhR();
	}

	[CompilerGenerated]
	private void DIhsasC5C9F(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (FoundationReinforceZone newItem in e.NewItems)
			{
				newItem.PropertyChanged += lCEs7AWK2sK;
			}
		}
		hQIs7obfkhR();
	}

	[CompilerGenerated]
	private void SsXsaHHVd4K(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (FoundationRebarSetting newItem in e.NewItems)
			{
				newItem.PropertyChanged += l4vs7kVVbPs;
			}
		}
		hQIs7obfkhR();
	}

	[CompilerGenerated]
	private void HmDsaUST00K(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (FoundationRebarSetting newItem in e.NewItems)
			{
				newItem.PropertyChanged += l4vs7kVVbPs;
			}
		}
		hQIs7obfkhR();
	}

	[CompilerGenerated]
	private void DHQsaLhZKEx(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (FoundationChairSetting newItem in e.NewItems)
			{
				newItem.PropertyChanged += dbps7FVcV3T;
			}
		}
		hQIs7obfkhR();
	}

	[CompilerGenerated]
	private void WjpsaChKqlW(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (FoundationMeshLayerSetting newItem in e.NewItems)
			{
				newItem.PropertyChanged += CWWs7YTMLOK;
			}
		}
		hQIs7obfkhR();
	}

	[CompilerGenerated]
	private void FZUsaiY3C7B(object? sender, PropertyChangedEventArgs e)
	{
		hQIs7obfkhR();
	}

	[CompilerGenerated]
	private void fNksae1AVY4(UIApplication uiapplication_0)
	{
		mZ5sOdg4I8r(uiapplication_0);
	}

	internal static bool RW0gbfw9gmZRkqZoiUHK()
	{
		return j0De6lw9qkh1lPRk4JDV == null;
	}
}

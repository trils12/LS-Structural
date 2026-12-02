using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public sealed class HtSteelWorkspaceViewModel : INotifyPropertyChanged
{
	private sealed class HtSteelSessionSnapshot
	{
		private static object vBVAjyfcEZSanXkOUKBO;

		public string ModelJson { get; set; } = string.Empty;

		public string CurrentFile { get; set; } = string.Empty;

		public string FrameSubMode { get; set; } = "template";

		public bool IsManualBlankModel { get; set; }

		public string GridXSpacings { get; set; } = string.Empty;

		public string GridXLabels { get; set; } = string.Empty;

		public string GridYSpacings { get; set; } = string.Empty;

		public string GridYLabels { get; set; } = string.Empty;

		public string LevelElevations { get; set; } = string.Empty;

		public string LevelTitles { get; set; } = string.Empty;

		public double WorkPlaneZ { get; set; }

		public string ManualRoleCode { get; set; } = "Column";

		public string ManualSectionLabel { get; set; } = string.Empty;

		public string ManualRafterStyleCode { get; set; } = "Tapered3";

		public int ManualRafterSegments { get; set; } = 2;

		public string ManualSpliceRatioPercent { get; set; } = "28";

		public string ManualHApex { get; set; } = "600";

		public string ManualMark { get; set; } = "C";

		public string ManualMaterial { get; set; } = "Q355";

		public string ManualHStart { get; set; } = "400";

		public string ManualHEnd { get; set; } = "750";

		public string ManualWidth { get; set; } = "250";

		public string ManualTw { get; set; } = "8";

		public string ManualTf { get; set; } = "14";

		public string ManualRotDeg { get; set; } = "-90";

		public string ManualAnchor { get; set; } = "Mép dưới";

		public string ManualColBotZ { get; set; } = "0";

		public string ManualColTopZ { get; set; } = "8000";

		public double RoofPitchPercent { get; set; } = 10.0;

		internal static bool lrannIfc4SyqcBBlpJmj()
		{
			return vBVAjyfcEZSanXkOUKBO == null;
		}
	}

	private sealed class V6ZCNwJqcOM1JbYT9Vg1
	{
		[CompilerGenerated]
		private string P3tJqT2qtfS = string.Empty;

		[CompilerGenerated]
		private string JK6Jq3RGKkC = "I";

		[CompilerGenerated]
		private double vLOJqZCg1fs;

		[CompilerGenerated]
		private double vYSJqPBMpsj;

		[CompilerGenerated]
		private double aqxJqR1AfrZ;

		[CompilerGenerated]
		private double fgpJqJGiXMX;

		[CompilerGenerated]
		private double f5wJqDKPPUv;

		[CompilerGenerated]
		private double FMnJqbmOh8M;

		[CompilerGenerated]
		private double aE1JqvQvWDi;

		internal static object KGRjxFfckiRlObTLhsBm;

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return P3tJqT2qtfS;
			}
			[CompilerGenerated]
			set
			{
				P3tJqT2qtfS = value;
			}
		}

		public string Kind
		{
			[CompilerGenerated]
			get
			{
				return JK6Jq3RGKkC;
			}
			[CompilerGenerated]
			set
			{
				JK6Jq3RGKkC = value;
			}
		}

		public double H1
		{
			[CompilerGenerated]
			get
			{
				return vLOJqZCg1fs;
			}
			[CompilerGenerated]
			set
			{
				vLOJqZCg1fs = value;
			}
		}

		public double H2
		{
			[CompilerGenerated]
			get
			{
				return vYSJqPBMpsj;
			}
			[CompilerGenerated]
			set
			{
				vYSJqPBMpsj = value;
			}
		}

		public double B
		{
			[CompilerGenerated]
			get
			{
				return aqxJqR1AfrZ;
			}
			[CompilerGenerated]
			set
			{
				aqxJqR1AfrZ = value;
			}
		}

		public double Tw
		{
			[CompilerGenerated]
			get
			{
				return fgpJqJGiXMX;
			}
			[CompilerGenerated]
			set
			{
				fgpJqJGiXMX = value;
			}
		}

		public double Tf
		{
			[CompilerGenerated]
			get
			{
				return f5wJqDKPPUv;
			}
			[CompilerGenerated]
			set
			{
				f5wJqDKPPUv = value;
			}
		}

		public double Bb
		{
			[CompilerGenerated]
			get
			{
				return FMnJqbmOh8M;
			}
			[CompilerGenerated]
			set
			{
				FMnJqbmOh8M = value;
			}
		}

		public double Tfb
		{
			[CompilerGenerated]
			get
			{
				return aE1JqvQvWDi;
			}
			[CompilerGenerated]
			set
			{
				aE1JqvQvWDi = value;
			}
		}

		internal static bool sAM4infcAtayHsjO2EUv()
		{
			return KGRjxFfckiRlObTLhsBm == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1530_0
	{
		public List<HtPart> RwTJqz3uPyo;

		public string y2LJgVjSOtk;

		internal static _003C_003Ec__DisplayClass1530_0 pf5psSfTuJW0dkPhF8u0;

		internal string exuJqpd0O7T(Func<HtPart, string> pick)
		{
			if (RwTJqz3uPyo.Count != 0)
			{
				List<string> list = RwTJqz3uPyo.Select(pick).Distinct().ToList();
				if (list.Count == 1)
				{
					return list[0];
				}
				return string.Empty;
			}
			return string.Empty;
		}

		internal bool HItJqtEkEjl(SectionPreset s)
		{
			return string.Equals(s.Label, y2LJgVjSOtk, StringComparison.Ordinal);
		}

		internal static bool Q3sWRwfT1HVk9tfkBrW3()
		{
			return pf5psSfTuJW0dkPhF8u0 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1531_0
	{
		public List<HtPart> qAGJgL2yScI;

		public HtSteelWorkspaceViewModel JO3JgC1WWpU;

		public List<string> GwcJgiM16EM;

		public PartEditRequest LQcJgeujJs0;

		internal static _003C_003Ec__DisplayClass1531_0 uvx4BYfTOcD1iO0TdKRC;

		internal string P0AJgnDJBV0(Func<HtPart, string> pick)
		{
			List<string> list = qAGJgL2yScI.Select(pick).Distinct().ToList();
			if (list.Count == 1)
			{
				return list[0];
			}
			return string.Empty;
		}

		internal double? bkDJgsWGDp3(string edit, string propName, Func<HtPart, string> current, string label)
		{
			if (!string.IsNullOrWhiteSpace(edit))
			{
				if (JO3JgC1WWpU.MUeMT0Ao5NL.Contains(propName) || !(edit.Trim() == P0AJgnDJBV0(current)))
				{
					if (double.TryParse(edit.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
					{
						return result;
					}
					throw new FormatException(label + ": \"" + edit + "\" không phải số.");
				}
				return null;
			}
			return null;
		}

		internal string zSCJgHQtJpN(HtPart p)
		{
			return JO3JgC1WWpU.AnchorOptions[(int)p.Anchor];
		}

		internal string K2jJgUuZN4F()
		{
			int num = PartEditOperations.GwtMhMUTpkr(JO3JgC1WWpU.Model, GwcJgiM16EM, LQcJgeujJs0);
			int num2 = SteelModelConnectionGenerator.vp6MQTr8koW(JO3JgC1WWpU.Model, GwcJgiM16EM);
			if (num2 <= 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "Đã sửa thuộc tính cho {0} cấu kiện đang chọn", num);
			}
			return string.Format(CultureInfo.InvariantCulture, "Đã sửa {0} cấu kiện và tự động cập nhật {1} chi tiết liên kết theo thông số mới", num, num2);
		}

		internal static bool HHGqVrfTqgCa6Ff8Ucpj()
		{
			return uvx4BYfTOcD1iO0TdKRC == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass344_0
	{
		public HtSteelWorkspaceViewModel naRJEQEPyV7;

		public HtRoofSystem LkvJE6tFiyQ;

		internal static _003C_003Ec__DisplayClass344_0 lm3kL0fPdaxJY0DblDmF;

		internal SectionPreset IfEJEhA8pKc(HtISection? s)
		{
			SectionPreset? sectionPreset;
			if (s == null)
			{
				sectionPreset = iqnMxx6LgOU;
			}
			else
			{
				sectionPreset = naRJEQEPyV7.CnpFrameSections.FirstOrDefault((SectionPreset o) => o.Label == s.Name);
				if (sectionPreset == null)
				{
					return iqnMxx6LgOU;
				}
			}
			return sectionPreset;
		}

		internal bool eIGJEwnpwJF(SectionPreset o)
		{
			return o.Label == LkvJE6tFiyQ.Section?.Name;
		}

		internal static bool CE0Mq5fPpkP5sv90BcrF()
		{
			return lm3kL0fPdaxJY0DblDmF == null;
		}
	}

	private static readonly (string, string)[] r5kM9QK8JlA;

	private static readonly (string, string)[] tM1M96P7yCn;

	private static readonly (string, string)[] gd6M9rjlS0S;

	private static readonly (string, string)[] nv6M9XaHJhC;

	private static readonly (string, string)[] ICfM90drMjL;

	private static readonly (string, string)[] nNGM9214KAF;

	private static readonly (string, string)[] iseM9fUrGFe;

	private static readonly string[] JiaM9IbS3YC;

	private string y56M9yVIH6J = "Không";

	private string LWUM9SOOnDk = "Cả 2 đầu hồi";

	private string TOLM9Wj7cB6 = "2 ô biên";

	private bool xyxM98qdTqN = true;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> bpRM95skbgB = ICfM90drMjL.Select(((string label, string code) t) => t.label).ToList();

	[CompilerGenerated]
	private readonly IReadOnlyList<string> OApM9u85hYb = nNGM9214KAF.Select(((string label, string code) t) => t.label).ToList();

	[CompilerGenerated]
	private readonly IReadOnlyList<string> uenM918J5JD = iseM9fUrGFe.Select(((string label, string code) t) => t.label).ToList();

	[CompilerGenerated]
	private ICommand Y7wM97J9lTw;

	private string vprM9O4a3uG = string.Empty;

	private string WHRM9q4y7bM = "Chữ X";

	private string LYiM9gpCElQ = "Tự động";

	private string jGFM9a8GXAs = "Chữ X";

	private string jBOM9KeLLbX = "Tự động";

	private string louM9EuHUp9 = "Cả 2 tường dọc";

	private string F1ZM94gVuSe = "Tại nút giằng + vai cột";

	private string mmsM9o1p14U = string.Empty;

	private SectionPreset? eM0M9k83cbw;

	private SectionPreset? veYM9A5PjlB;

	private SectionPreset? KqZM9F5wEoX;

	private SectionPreset? aToM9YDoQX3;

	private bool rZCM9dTOujM = true;

	private bool UwMM9pbjJeG = true;

	private bool aQwM9t8Xs1d;

	private bool UdIM9zfgDBv;

	private BracingPreviewData? ckLMxVi5yRm;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> Ey0MxnoZppO = r5kM9QK8JlA.Select(((string label, string code) t) => t.label).ToList();

	[CompilerGenerated]
	private readonly IReadOnlyList<string> W6wMxsIfPsp = tM1M96P7yCn.Select(((string label, string code) t) => t.label).ToList();

	[CompilerGenerated]
	private readonly IReadOnlyList<string> ULxMxHS4vDT = gd6M9rjlS0S.Select(((string label, string code) t) => t.label).ToList();

	[CompilerGenerated]
	private readonly IReadOnlyList<string> MkZMxUHJCrn = nv6M9XaHJhC.Select(((string label, string code) t) => t.label).ToList();

	[CompilerGenerated]
	private readonly IReadOnlyList<string> FQRMxLrSsVr = new string[7] { "Tự động", "1", "2", "3", "4", "5", "6" };

	[CompilerGenerated]
	private readonly IReadOnlyList<string> NFQMxCvuPMD = new string[5] { "Tự động", "1", "2", "3", "4" };

	[CompilerGenerated]
	private readonly ObservableCollection<SectionPreset> tgtMxiJS77q = new ObservableCollection<SectionPreset>();

	[CompilerGenerated]
	private readonly ObservableCollection<SectionPreset> AxUMxedR1k4 = new ObservableCollection<SectionPreset>();

	[CompilerGenerated]
	private ICommand rx2Mxlkuj5F;

	[CompilerGenerated]
	private ICommand nHwMxM9oyDL;

	[CompilerGenerated]
	private ICommand Ds3Mx9eg9wW;

	private static readonly SectionPreset iqnMxx6LgOU;

	private static readonly string[] G37MxmCqHRL;

	private static readonly string[] QM3MxjufgN2;

	private static readonly HashSet<string> MotMxNDjfPU;

	private string FIaMxc82lqe = "Mái phụ (lean-to)";

	private string jOCMxTagMVa = G37MxmCqHRL[0];

	private string? sQGMx3Uvr4j;

	private string? p7gMxZdnivA;

	private string? fEHMxPPfxfN;

	private string yqVMxRYim0M = "6000";

	private string Pu9MxJnFN4p = "5000";

	private string taMMxDFc9DK = "10";

	private string MBrMxbVncIk = "0";

	private string DLiMxventdc = "0";

	private string mYNMxBwFxL8 = "200";

	private string y4KMxGhSSQg = "1500";

	private string rVmMxhZkaCi = string.Empty;

	private string WriMxwltO1Y = "Tự động";

	private string YEIMxQnl7Cl = "12";

	private string pfaMx6TTfiq = "0";

	private string OFFMxrlVS97 = "0";

	private string t0XMxXdB23J = "1500";

	private string zlJMx0cwxGb = "20";

	private string giZMx2Ypi7i = "0";

	private string YiJMxfveH3k = string.Empty;

	private SectionPreset? lAJMxIgCXTN;

	private SectionPreset? N3YMxyX5GMm;

	private SectionPreset? wenMxSR06ZM;

	private bool RubMxWpCn0n = true;

	private bool D7ZMx8GWRKQ;

	private bool XUgMx5hnIAe = true;

	private bool vxkMxuVDxXV = true;

	private bool RdTMx1DPxlX = true;

	private bool CXwMx7gx9WV;

	private LeanToPreviewData? QMgMxOdjA4o;

	private int MNnMxqLnemT = -1;

	private bool l5sMxgMkKHG;

	private readonly List<HtRowOverride> TRCMxa8Xyjh = new List<HtRowOverride>();

	[CompilerGenerated]
	private readonly IReadOnlyList<string> XWhMxKwP3In = new string[2] { "Mái phụ (lean-to)", "Mái che canopy" };

	[CompilerGenerated]
	private readonly IReadOnlyList<string> AJJMxENIm8H = new string[5] { "Tự động", "0", "1", "2", "3" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> at3Mx4vGacV = new ObservableCollection<string>(G37MxmCqHRL);

	[CompilerGenerated]
	private readonly ObservableCollection<string> dP2MxoRFshX = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<SectionPreset> X9KMxknwPmP = new ObservableCollection<SectionPreset>();

	[CompilerGenerated]
	private readonly ObservableCollection<SectionPreset> sIIMxAEgLN0 = new ObservableCollection<SectionPreset>();

	[CompilerGenerated]
	private ICommand GXNMxFUCFMp;

	[CompilerGenerated]
	private ICommand NF1MxY7jFDh;

	[CompilerGenerated]
	private ICommand exAMxdX0Wdt;

	[CompilerGenerated]
	private ICommand TPPMxpCediT;

	[CompilerGenerated]
	private ICommand rGcMxtEPZva;

	private readonly HtSteelRevitBridge? nJKMxzSsppK;

	private object FheMmVrnUn1;

	private object cGZMmnZCkKF;

	private double R5DMmsvfaMg = 33000.0;

	private double yyGMmH21u6n = 8000.0;

	private double eqnMmUIGytV = 10.0;

	private double apPMmLFeZ8S = 8500.0;

	private int Px2MmCkNRwR = 5;

	private bool yK1MmiVMNOo = true;

	private bool HXBMmeru27E = true;

	private bool YBwMmlQSfdK;

	private bool GagMmMlIdYh;

	private bool HkZMm954pDc;

	private bool MwsMmxhWUvl;

	private bool forMmmU7D1B;

	private bool n9ZMmj3SFIj = true;

	private string IL1MmNR3Udi = "Sẵn sàng";

	private string FmGMmcLM8OP = string.Empty;

	private IReadOnlyCollection<string> g0hMmTPaRrn = Array.Empty<string>();

	private string? RUuMm3E7k0y;

	[CompilerGenerated]
	private Action<bool>? xuSMmZafwlJ;

	[CompilerGenerated]
	private Action<ModelSliceFilter>? tpDMmPQsj0q;

	[CompilerGenerated]
	private Action<ShopDrawingSheet?>? b3KMmRmBBKx;

	[CompilerGenerated]
	private readonly IReadOnlyList<FramePresetChoice> bScMmJuEI5F;

	[CompilerGenerated]
	private readonly IReadOnlyList<CodeDisplayItem> iujMmDm22dB;

	[CompilerGenerated]
	private readonly ObservableCollection<SectionPreset> RE3MmbHBcfk;

	[CompilerGenerated]
	private HtSteelModel QfVMmvoNfnd;

	[CompilerGenerated]
	private readonly ObservableCollection<RoleSummaryItem> ib9MmBj8Nng = new ObservableCollection<RoleSummaryItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<ShopDrawingSheet> nLDMmGDDn5H = new ObservableCollection<ShopDrawingSheet>();

	[CompilerGenerated]
	private readonly ObservableCollection<ShopDrawingSheet> apeMmhDtgNN = new ObservableCollection<ShopDrawingSheet>();

	[CompilerGenerated]
	private readonly ObservableCollection<SlicePreset> JNEMmwideaF = new ObservableCollection<SlicePreset>();

	[CompilerGenerated]
	private readonly ICommand OYaMmQhHSsD;

	[CompilerGenerated]
	private readonly ICommand iYxMm6E9IQ1;

	[CompilerGenerated]
	private readonly ICommand Cq8MmrZ1Epv;

	[CompilerGenerated]
	private readonly ICommand BjgMmXStlIq;

	[CompilerGenerated]
	private readonly ICommand GSNMm0V0RDn;

	[CompilerGenerated]
	private readonly ICommand vcuMm2rqPxt;

	[CompilerGenerated]
	private readonly ICommand wLGMmfSC4IQ;

	[CompilerGenerated]
	private readonly ICommand kBsMmIn8Klh;

	[CompilerGenerated]
	private readonly ICommand RoIMmyR7QEm;

	[CompilerGenerated]
	private readonly ICommand owHMmSyagbW;

	[CompilerGenerated]
	private readonly ICommand ss7MmW1Jmbd;

	[CompilerGenerated]
	private readonly ICommand tw7Mm8qwxyN;

	[CompilerGenerated]
	private readonly ICommand VJdMm5TL4MS;

	[CompilerGenerated]
	private readonly ICommand gjRMmukdc8r;

	[CompilerGenerated]
	private readonly ICommand aSLMm18dUZ0;

	[CompilerGenerated]
	private readonly ICommand iDOMm7TkDqd;

	[CompilerGenerated]
	private readonly ICommand v2lMmOxNtSg;

	[CompilerGenerated]
	private readonly ICommand hCHMmql35bC;

	[CompilerGenerated]
	private readonly ICommand rtWMmgeS9Hu;

	[CompilerGenerated]
	private readonly ICommand CLcMma6OSlM;

	[CompilerGenerated]
	private readonly ICommand NMbMmKDKxcC;

	[CompilerGenerated]
	private readonly ICommand qjhMmEXYZEO;

	[CompilerGenerated]
	private readonly ICommand lCFMm4Ji3uS;

	[CompilerGenerated]
	private readonly ICommand ghvMmow1ABa;

	[CompilerGenerated]
	private readonly ICommand ztVMmkRQiot;

	[CompilerGenerated]
	private readonly ICommand BHbMmA6xwtg;

	[CompilerGenerated]
	private readonly ICommand yMlMmF15Anm;

	[CompilerGenerated]
	private readonly ICommand V4FMmYv0qSC;

	[CompilerGenerated]
	private readonly ICommand wyYMmdQr8v6;

	[CompilerGenerated]
	private readonly ICommand acqMmpfTUMN;

	[CompilerGenerated]
	private readonly ICommand RnTMmtvlkem;

	[CompilerGenerated]
	private readonly ICommand mhYMmzWa6g3;

	[CompilerGenerated]
	private readonly ICommand plAMjVvI0OD;

	[CompilerGenerated]
	private readonly ICommand DDUMjn7UYXt;

	[CompilerGenerated]
	private readonly ICommand P4iMjsbCet4;

	[CompilerGenerated]
	private readonly ICommand GF7MjH8FMKR;

	[CompilerGenerated]
	private readonly ICommand kupMjULpe7V;

	[CompilerGenerated]
	private readonly ICommand fJGMjLgSZfD;

	[CompilerGenerated]
	private readonly ICommand RSmMjC4rdpT;

	[CompilerGenerated]
	private readonly ICommand NPJMjiTNV6S;

	[CompilerGenerated]
	private readonly ICommand XJFMje3tK4V;

	[CompilerGenerated]
	private readonly ICommand w13Mjl2K5TP;

	[CompilerGenerated]
	private readonly ICommand F4FMjMZlLvx;

	[CompilerGenerated]
	private readonly ICommand WqqMj9rKdx1;

	[CompilerGenerated]
	private readonly ICommand Y2hMjx1F4Jg;

	[CompilerGenerated]
	private readonly ICommand YAiMjmAxKPy;

	[CompilerGenerated]
	private readonly ICommand QMQMjjfri7s;

	[CompilerGenerated]
	private readonly ICommand tsnMjNV5qSn;

	[CompilerGenerated]
	private readonly ICommand qgQMjcGkTAN;

	[CompilerGenerated]
	private readonly ICommand rhoMjT4lYqg;

	[CompilerGenerated]
	private readonly ICommand EREMj36i9V1;

	[CompilerGenerated]
	private readonly ICommand PvvMjZ42INs;

	[CompilerGenerated]
	private readonly ICommand xQpMjPkE6mk;

	[CompilerGenerated]
	private readonly ICommand wWAMjRveCdm;

	[CompilerGenerated]
	private readonly ICommand W4nMjJXvpK9;

	[CompilerGenerated]
	private readonly ICommand KUsMjDW1yT7;

	[CompilerGenerated]
	private readonly ICommand AlYMjb2sVY9;

	[CompilerGenerated]
	private readonly ICommand Nm6Mjvij703;

	[CompilerGenerated]
	private readonly ICommand hKEMjBBxPiP;

	[CompilerGenerated]
	private readonly ICommand g2dMjGJsaiq;

	[CompilerGenerated]
	private readonly ICommand n5AMjhefNyU;

	[CompilerGenerated]
	private readonly ICommand isqMjwIGSbD;

	[CompilerGenerated]
	private readonly ICommand IxtMjQ0pD98;

	[CompilerGenerated]
	private readonly ICommand ReMMj6kPZLq;

	[CompilerGenerated]
	private readonly ICommand nyUMjrGxmb3;

	[CompilerGenerated]
	private readonly ICommand DpfMjXKqThT;

	[CompilerGenerated]
	private readonly ICommand llqMj00Ijug;

	[CompilerGenerated]
	private readonly ICommand MwhMj2dMScb;

	[CompilerGenerated]
	private readonly ICommand o8YMjfioRsr;

	[CompilerGenerated]
	private readonly ICommand FjeMjIncf8j;

	[CompilerGenerated]
	private readonly ICommand r8HMjyQWIlv;

	[CompilerGenerated]
	private readonly ICommand ckYMjStdqgr;

	[CompilerGenerated]
	private readonly ICommand BNhMjW9ToKO;

	[CompilerGenerated]
	private readonly ICommand WDMMj8jDlem;

	[CompilerGenerated]
	private readonly ICommand B0AMj5lCITg;

	[CompilerGenerated]
	private readonly ICommand af8MjuduLTk;

	[CompilerGenerated]
	private readonly ICommand TYYMj1EZBOU;

	[CompilerGenerated]
	private readonly ICommand qZQMj7bvTuh;

	private bool vKqMjOYFdoN;

	private SlicePreset? SuIMjq8DN8K;

	private string FM9MjgiotRt = "-1200";

	private string S3fMjad0Z5K = "1500";

	private bool h8fMjKH8jlk = true;

	private bool cDeMjETsLsK = true;

	private bool pM6Mj41iEGO = true;

	private bool LdaMjo7Xgu4 = true;

	private bool NttMjkYYQ9T = true;

	private bool EU0MjApxCIf = true;

	private bool w54MjFOrM0C = true;

	private bool UDOMjYkaXbH = true;

	private string RYlMjd2mYu9 = "frame";

	private bool tEAMjp4sdoA = true;

	private ShopDrawingSheet? YxWMjtOKuee;

	private bool GfeMjz1Tssa = true;

	private bool l8hMNVwZaAQ = true;

	private bool EVWMNngWSco;

	private string EL7MNsSpsWE = "template";

	private bool lo1MNHIt0qB;

	private bool PIQMNUDTgnf;

	private string My5MNLb6Ha3 = "0 2*16500";

	private string yM4MNCDUXiC = "A B C";

	private string wxVMNihM6ec = "0 4*8500";

	private string JcwMNeCdQij = "1 2 3 4 5";

	private string PpMMNlhddpE = "0 4200 8000 9650";

	private string ce4MNMNZ0bc = "Mặt móng | Sàn lửng / Vai cột | Đỉnh cột (Eave) | Đỉnh mái (Apex)";

	private string Lx0MN9qkkHl = "0";

	private double TFTMNxwxik2;

	private CodeDisplayItem? XaIMNmswJFK;

	private SectionPreset? CjnMNjQ8Kfj;

	private string WRyMNNXGkBD = "C";

	private string kg8MNcePHS6 = "Q355";

	private string xWvMNTKV3WR = "400";

	private string csBMN3Z5kO9 = "750";

	private string glIMNZN06ti = "250";

	private string A87MNP54cB5 = "8";

	private string kCvMNRKPvuI = "14";

	private string wTFMNJpn6nr = "0";

	private string JefMNDvYRrb = "Tâm";

	private string xqEMNbjkQ9B = "0";

	private string IBXMNvZvDwj = "8000";

	private string O4lMNBx3daO = "0";

	private string GpZMNGBU3rG = "0";

	private string UduMNhrWbTu = "0";

	private string UXiMNwOxJ0Q = "1350";

	private bool mpRMNQPYfYs = true;

	private int sQNMN6OxfIc = 2;

	private string AqcMNruIerl = "28";

	private string YHTMNX9YXoJ = "600";

	private CodeDisplayItem? fpHMN0LoRuV;

	private string rd9MN29ZEKX = "0,0,0";

	private string N9uMNfM2sMM = "1200";

	private CodeDisplayItem? KSVMNImFZ4R;

	[CompilerGenerated]
	private IReadOnlyList<CodeDisplayItem> KgkMNyLgHYU = Array.Empty<CodeDisplayItem>();

	[CompilerGenerated]
	private IReadOnlyList<CodeDisplayItem> yLbMNS40wF3 = Array.Empty<CodeDisplayItem>();

	[CompilerGenerated]
	private readonly IReadOnlyList<int> hZjMNWBV5kn = new int[3] { 1, 2, 3 };

	[CompilerGenerated]
	private IReadOnlyList<CodeDisplayItem> e6OMN8sHLvJ = Array.Empty<CodeDisplayItem>();

	[CompilerGenerated]
	private readonly IReadOnlyList<string> pF0MN59eJ4j = new string[13]
	{
		"Column", "GableColumn", "Rafter", "Beam", "Purlin", "Girt", "Bracing", "TieStrut", "SagRod", "CraneBeam",
		"MezzanineBeam", "MezzanineColumn", "Plate"
	};

	private string K3IMNui1kYQ = "ALL";

	private string tCwMN1w633U = string.Empty;

	private string u8qMN7iiHNu = "select";

	private bool rFdMNO4d0Uy = true;

	private bool S8VMNqHKcay = true;

	private bool tk2MNgoL0QI = true;

	private bool ElOMNa1lcTV = true;

	private bool FevMNK9VRBq = true;

	private bool CunMNEZCWJe = true;

	private bool N5nMN45dA7e = true;

	private string rU6MNoKrgDG = "CrossCircle";

	private double aZqMNkfrXg7 = 1.45;

	private string DWWMNA8T2HI = "Slash";

	private string kuoMNF4cfmG = "Underline";

	private double Dn8MNY5o0yk = 1.0;

	private bool rITMNdEdtmq = true;

	private bool WlTMNpU0Saq = true;

	private bool dMvMNtZikVZ = true;

	private bool r2nMNzfjdjf = true;

	private string kZZMcV6ZAK0 = "Chưa chọn Dim / Tag / Symbol 2D";

	private string EWZMcnlgj5s = string.Empty;

	private bool esiMcsv3PDk;

	private CodeDisplayItem? exPMcHmBspZ;

	private CodeDisplayItem? FGOMcU0nAlB;

	private CodeDisplayItem? jXtMcLxBA1d;

	[CompilerGenerated]
	private IReadOnlyList<CodeDisplayItem> GkBMcCB3ZbE = Array.Empty<CodeDisplayItem>();

	[CompilerGenerated]
	private IReadOnlyList<CodeDisplayItem> z9oMci4BsiT = Array.Empty<CodeDisplayItem>();

	[CompilerGenerated]
	private IReadOnlyList<CodeDisplayItem> OMsMcewDM0N = Array.Empty<CodeDisplayItem>();

	private string gN6MclTa5iy = "Tất cả";

	private string PIgMcMfsZ4D = string.Empty;

	private ConnectionSample? ABTMc9viGWe;

	[CompilerGenerated]
	private List<string> eEnMcxKgB6T = new List<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<ConnectionSample> dxLMcm0DIgj = new ObservableCollection<ConnectionSample>();

	[CompilerGenerated]
	private IHtSteelWorkspaceHost? wrQMcjQ6hin;

	[CompilerGenerated]
	private readonly ObservableCollection<PartListItem> lmnMcNu4jWv = new ObservableCollection<PartListItem>();

	private string UyYMccaby4T = "Phối cảnh 3D";

	private bool gVKMcTjfO1q = true;

	private bool V0FMc3ybsWt = true;

	private bool L4FMcZNAe7R = true;

	private bool DwbMcPgmOlZ = true;

	private bool f1lMcRSTAhH = true;

	private bool BD0McJZ3Hjd = true;

	private bool ejLMcDufmBA = true;

	private bool epkMcbPWIWk = true;

	private bool qxrMcvrGHZj;

	private string LhwMcB9L2mX = "component";

	[CompilerGenerated]
	private readonly ICommand ssKMcGwmj8y;

	[CompilerGenerated]
	private readonly ICommand mhsMchTPgpI;

	[CompilerGenerated]
	private readonly ICommand qRPMcwVAsBl;

	[CompilerGenerated]
	private readonly ICommand YdvMcQbiULn;

	[CompilerGenerated]
	private readonly ICommand RD5Mc6pexfG;

	[CompilerGenerated]
	private readonly ICommand pqYMcrs98Pe;

	[CompilerGenerated]
	private readonly ICommand tZRMcXB0M6W;

	[CompilerGenerated]
	private readonly ICommand PM3Mc0BwPt5;

	[CompilerGenerated]
	private readonly ICommand NwsMc2j8Nki;

	[CompilerGenerated]
	private readonly ICommand aQFMcf0Y4cF;

	[CompilerGenerated]
	private readonly ICommand P07McIZL39v;

	[CompilerGenerated]
	private readonly ICommand fTUMcyUKdvv;

	[CompilerGenerated]
	private readonly ICommand cnYMcSXvPmR;

	[CompilerGenerated]
	private readonly ICommand fk8McWgiDt9;

	[CompilerGenerated]
	private readonly ICommand jeYMc8yehXO;

	private HtConnectionComponent? vJ1Mc5omvME;

	private bool ypCMcuDGGSc;

	private ObservableCollection<CodeDisplayItem> t3rMc1AwQeW = new ObservableCollection<CodeDisplayItem>();

	private CodeDisplayItem? CctMc7cpUNY;

	private string BnLMcOhTsOS = "24";

	private string wWjMcqDp4BS = "250";

	private string naZMcgtUfdg = "12";

	private string rC3McaGOhF4 = "110";

	private string DHCMcK2YEvO = "35";

	private string vdGMcEgFkD8 = "15";

	private string M02Mc4t3XWf = "24";

	private string b2QMcoke7Jf = "5";

	private string mpHMckwc8Sk = "2";

	private string I2nMcADeBYQ = "120";

	private string DlXMcFHf3P1 = "130";

	private string UhYMcYwvRQS = "10.9";

	private string vrcMcd7vaKZ = "105";

	private string TF9McpRnahu = "60";

	private bool AyeMctL9IXq = true;

	private bool x6fMczl4d7y = true;

	private bool sZxMTVV1ktR = true;

	private bool fTKMTnES5VM = true;

	private bool OlgMTs3I6mk;

	private bool UohMTHr87SV = true;

	private string ltpMTUx5ayG = "6";

	private int l2uMTLB5daD;

	private int KRNMTC0BVqq;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> kQmMTiuOn8N = new string[2] { "8.8", "10.9" };

	[CompilerGenerated]
	private Action<IReadOnlyCollection<string>>? d4yMTedY9qL;

	private readonly SteelModelUndoStack iVLMTlKSSlr = new SteelModelUndoStack();

	private string ILWMTM1yYvS = string.Empty;

	private string aRQMT9wNNx0 = string.Empty;

	private string XG7MTxmSxtH = string.Empty;

	private string SCyMTmWrwCv = string.Empty;

	private string RwvMTjOWnM6 = string.Empty;

	private string EelMTNGcpus = string.Empty;

	private string yH9MTcsSnqW = string.Empty;

	private string CGPMTTu48dG = string.Empty;

	private string kQXMT3WM3yj = string.Empty;

	private string ix1MTZ2eVa7 = string.Empty;

	private string PSRMTPggrg0 = string.Empty;

	private string z4yMTR0N5oK = string.Empty;

	private string jmpMTJnPoHu = string.Empty;

	private string EvTMTDmwvud = string.Empty;

	private string qSxMTbPoKRk = string.Empty;

	private string SqoMTvciH2T = string.Empty;

	private string JGsMTBKVRUh = "0";

	private string fFLMTG6HwpS = "0";

	private string SFbMTh6Wgbp = "0";

	private string fmxMTwDkAJX = "0";

	private string OI0MTQJ4avQ = "0";

	private int xF4MT6lwSGN = 1;

	private SectionPreset? bM7MTrqEZtf;

	private bool LHCMTX9pn9v;

	private readonly HashSet<string> MUeMT0Ao5NL = new HashSet<string>(StringComparer.Ordinal);

	[CompilerGenerated]
	private readonly IReadOnlyList<string> EQ5MT2AvHJu = new string[3] { "Tâm", "Mép trên", "Mép dưới" };

	[CompilerGenerated]
	private readonly ICommand XQGMTfe6yiN;

	[CompilerGenerated]
	private readonly ICommand WYlMTID1FuK;

	private bool LG9MTyMBgJ0;

	private bool sfFMTSyLmdL = true;

	private string U1kMTWKTn3h = string.Empty;

	private bool b9kMT84uPeq;

	private static readonly string[] mxXMT5OrvpD;

	private static readonly string[] Fe0MTuhxm5u;

	private static readonly string[] A4rMT1keiYn;

	private string PXyMT74qJIK = "column";

	private string hntMTOo5SMY = "IT";

	private string OENMTq8gLyp = "250";

	private string W3pMTgklnZG = "14";

	private string apMMTabNQ3M = string.Empty;

	private bool b5ZMTK0iNCM;

	private bool MAMMTEWjv12;

	private bool Dc9MT4MSe8D;

	private int aMcMToaxRuw = 4;

	private bool KuvMTkaBroP;

	private string? YCOMTAca4O3;

	private string? V3OMTFA1eAB;

	private LevelOption? pAyMTYxeG9F;

	private LevelOption? r8MMTdVDY3b;

	private string P68MTpkIypW = "260";

	private string wDwMTttnLnd = "16";

	private PointCollection txJMTzUqhuS = new PointCollection();

	[CompilerGenerated]
	private readonly ObservableCollection<CodeDisplayItem> lCTM3V4ymTm = new ObservableCollection<CodeDisplayItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<SectionPreset> WdOM3n7wiJN = new ObservableCollection<SectionPreset>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> Fd2M3sq0Mst = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> LCPM3HNQkuo = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<LevelOption> cCQM3U6oqpj = new ObservableCollection<LevelOption>();

	[CompilerGenerated]
	private readonly IReadOnlyList<CodeDisplayItem> IUQM3LrqkLJ = new List<CodeDisplayItem>
	{
		new CodeDisplayItem("I", "I đều (tổ hợp hàn / cán nóng)"),
		new CodeDisplayItem("IT", "I vát (thay đổi chiều cao)"),
		new CodeDisplayItem("C", "C cán nguội (xà gồ C)"),
		new CodeDisplayItem("Z", "Z cán nguội (xà gồ Z)"),
		new CodeDisplayItem("L", "Thép góc L"),
		new CodeDisplayItem("BOX", "Hộp / ống vuông"),
		new CodeDisplayItem("D", "Thép tròn đặc (ty giằng)")
	};

	[CompilerGenerated]
	private readonly IReadOnlyList<string> U9qM3CWVE2U = new string[4] { "0", "90", "180", "-90" };

	[CompilerGenerated]
	private ICommand MBWM3iyqNJe;

	[CompilerGenerated]
	private ICommand tmuM3eawd0Y;

	[CompilerGenerated]
	private ICommand rNWM3lbSOr4;

	[CompilerGenerated]
	private ICommand uwpM3M9nWJZ;

	[CompilerGenerated]
	private ICommand cO6M39jfP07;

	[CompilerGenerated]
	private ICommand dCGM3xEO5IW;

	[CompilerGenerated]
	private ICommand NFtM3mwr7ac;

	private string VAXM3jrTkET = "plate";

	private string WqmM3NEfBA4 = "0";

	private string wMVM3c3TXnI = "0";

	private string S8PM3Tpw1OD = string.Empty;

	private string NPMM33vfX6F = "0";

	private string l6aM3ZnTwhv = "0";

	private string ya0M3Pgv6Nv = "0";

	private string SYvM3ROvhjO = "0";

	private string iPDM3JZquwd = "0";

	private string MKKM3DLidyT = "0";

	private ConnectionSideViewData? wrxM3bqVt4L;

	private bool a9VM3vsfBKA;

	private static readonly string[] YH5M3BeBA9s;

	private string KYLM3GRfnfl = "Cả 2 mái";

	private string? bswM3hWw5ZL;

	private string? H8rM3wdUydd;

	private string B3VM3Qc1Vxo = "0";

	private string HPdM36KV19k = "200";

	private string dhjM3rvQxFB = "1500";

	private string RDcM3XrsFVR = string.Empty;

	private SectionPreset? GdwM30AK5nG;

	private bool BlSM32B3CuP;

	private bool zyMM3frJ6oy;

	private bool CtVM3IaRwxS = true;

	private bool wDgM3yv5O9J = true;

	private string zVCM3S8YuTN = "10";

	private string LRCM3WLv7o5 = "0";

	private string U0lM38lev5Y = "0";

	private string MN1M35JrIUd = "Tự động";

	private string HM8M3uNUerr = "12";

	private RoofPurlinPreviewData? ysWM31tihyZ;

	private int NpDM37nQUyi = -1;

	private string SLQM3OHg2TU = "0";

	private string b5VM3qvnICc = string.Empty;

	private readonly List<HtRowOverride> V0OM3gvcORx = new List<HtRowOverride>();

	private bool DreM3a30pJF;

	private string? FM6M3KdsXB8;

	private string? zs9M3EPIW0b;

	private string UcXM3499qws = "2400";

	private string plnM3o90PDh = "900";

	private string D7gM3kWZxSl = "600";

	private string gqrM3AMWWyp = string.Empty;

	private string vbCM3F2A4r6 = "2";

	private string Jr4M3YZJbOA = "1";

	private SectionPreset? KJ5M3dZJl3A;

	private SectionPreset? wvPM3p5rrWP;

	private SectionPreset? pO8M3tZPNsW;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> RKwM3zTS4Pg = new string[3] { "Cả 2 mái", "Mái trái", "Mái phải" };

	[CompilerGenerated]
	private readonly IReadOnlyList<string> y1CMZVbYWZ0 = new string[5] { "Tự động", "0", "1", "2", "3" };

	[CompilerGenerated]
	private readonly ObservableCollection<SectionPreset> twGMZnU97qw = new ObservableCollection<SectionPreset>();

	[CompilerGenerated]
	private readonly ObservableCollection<SectionPreset> EHEMZs4dA3D = new ObservableCollection<SectionPreset>();

	[CompilerGenerated]
	private ICommand hFVMZHGXYJA;

	[CompilerGenerated]
	private ICommand JRZMZUTeYxe;

	[CompilerGenerated]
	private ICommand BaMMZLvp6Ik;

	[CompilerGenerated]
	private ICommand yADMZCxEtlP;

	[CompilerGenerated]
	private ICommand YZsMZiT2XCm;

	[CompilerGenerated]
	private ICommand kuSMZetiwT1;

	private static readonly string[] Y98MZlOdEF2;

	private static readonly (string, string)[] E46MZMWjqRn;

	private string nFXMZ97YF3k = "Tường dọc trái";

	private string niGMZxDYavv = "0";

	private string F49MZmkeeAH = "0";

	private string ALbMZjGBmiD = "200";

	private string He2MZN5d873 = "1500";

	private string znGMZccmc7s = string.Empty;

	private SectionPreset? IjjMZTAblZ1;

	private bool iKgMZ3KOPYX;

	private bool TjqMZZOU70l = true;

	private bool DHKMZPVojMl = true;

	private string fg9MZRvJchp = "Tự động";

	private string J5qMZJb3Uhb = "12";

	private WallGirtPreviewData? xA9MZDrWGfx;

	private int Yn8MZbeTTXf = -1;

	private int RpnMZvEYiJn = -1;

	private string maSMZBtnik5 = "0";

	private string grjMZGUJjOC = string.Empty;

	private readonly List<HtRowOverride> OBnMZh3OOeN = new List<HtRowOverride>();

	private readonly List<HtWallOpening> MdkMZwtupPF = new List<HtWallOpening>();

	private bool YyQMZQPpkfg;

	private bool vJ9MZ64nonu;

	private bool aIMMZrIy3eG;

	private string LXrMZXMyCiD = "Cửa cuốn";

	private string GHFMZ0xwiKK = "1000";

	private string zIIMZ2RZRZU = "4000";

	private string NkJMZf2T0IT = "4500";

	private string iPMMZIW1oGt = "0";

	private string iTjMZyU4ofR = "600";

	private string? fxJMZSebFQO;

	private SectionPreset? mCOMZWLGvnE;

	private SectionPreset? M6JMZ8iT4OX;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> qZNMZ5cIw9B = new string[5] { "Tường dọc trái", "Tường dọc phải", "Cả 2 tường dọc", "Đầu hồi đầu", "Đầu hồi cuối" };

	[CompilerGenerated]
	private readonly IReadOnlyList<string> J41MZuyIdl8 = E46MZMWjqRn.Select(((string label, string kind) k) => k.label).ToList();

	[CompilerGenerated]
	private readonly ObservableCollection<string> kbpMZ1lhfT3 = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> xN1MZ7hIhGc = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<SectionPreset> USfMZOISd0B = new ObservableCollection<SectionPreset>();

	[CompilerGenerated]
	private ICommand zt4MZqw8sU3;

	[CompilerGenerated]
	private ICommand L46MZggTTo6;

	[CompilerGenerated]
	private ICommand dbvMZaf9ZIJ;

	[CompilerGenerated]
	private ICommand dOsMZKh66IK;

	[CompilerGenerated]
	private ICommand MXuMZES5a0C;

	[CompilerGenerated]
	private ICommand MjqMZ4Suj0Z;

	internal static object VQk1nyQWb7pGV87uLD8I;

	public IReadOnlyList<string> BrcGableTypeOptions
	{
		[CompilerGenerated]
		get
		{
			return bpRM95skbgB;
		}
	}

	public IReadOnlyList<string> BrcGableSideOptions
	{
		[CompilerGenerated]
		get
		{
			return OApM9u85hYb;
		}
	}

	public IReadOnlyList<string> BrcGablePanelOptions
	{
		[CompilerGenerated]
		get
		{
			return uenM918J5JD;
		}
	}

	public string BrcGableType
	{
		get
		{
			return y56M9yVIH6J;
		}
		set
		{
			Set(ref y56M9yVIH6J, value ?? "Không", "BrcGableType");
		}
	}

	public string BrcGableSides
	{
		get
		{
			return LWUM9SOOnDk;
		}
		set
		{
			Set(ref LWUM9SOOnDk, value ?? "Cả 2 đầu hồi", "BrcGableSides");
		}
	}

	public string BrcGablePanels
	{
		get
		{
			return TOLM9Wj7cB6;
		}
		set
		{
			Set(ref TOLM9Wj7cB6, value ?? "2 ô biên", "BrcGablePanels");
		}
	}

	public bool AutoRebuildSystems
	{
		get
		{
			return xyxM98qdTqN;
		}
		set
		{
			Set(ref xyxM98qdTqN, value, "AutoRebuildSystems");
		}
	}

	public ICommand RebuildAllSystemsCommand
	{
		[CompilerGenerated]
		get
		{
			return Y7wM97J9lTw;
		}
		[CompilerGenerated]
		private set
		{
			Y7wM97J9lTw = value;
		}
	}

	public IReadOnlyList<string> BrcRoofTypeOptions
	{
		[CompilerGenerated]
		get
		{
			return Ey0MxnoZppO;
		}
	}

	public IReadOnlyList<string> BrcWallTypeOptions
	{
		[CompilerGenerated]
		get
		{
			return W6wMxsIfPsp;
		}
	}

	public IReadOnlyList<string> BrcSideOptions
	{
		[CompilerGenerated]
		get
		{
			return ULxMxHS4vDT;
		}
	}

	public IReadOnlyList<string> BrcStrutOptions
	{
		[CompilerGenerated]
		get
		{
			return MkZMxUHJCrn;
		}
	}

	public IReadOnlyList<string> BrcPanelOptions
	{
		[CompilerGenerated]
		get
		{
			return FQRMxLrSsVr;
		}
	}

	public IReadOnlyList<string> BrcTierOptions
	{
		[CompilerGenerated]
		get
		{
			return NFQMxCvuPMD;
		}
	}

	public ObservableCollection<SectionPreset> BrcBraceSections
	{
		[CompilerGenerated]
		get
		{
			return tgtMxiJS77q;
		}
	}

	public ObservableCollection<SectionPreset> BrcStrutSections
	{
		[CompilerGenerated]
		get
		{
			return AxUMxedR1k4;
		}
	}

	public ICommand ApplyBracingCommand
	{
		[CompilerGenerated]
		get
		{
			return rx2Mxlkuj5F;
		}
		[CompilerGenerated]
		private set
		{
			rx2Mxlkuj5F = value;
		}
	}

	public ICommand DeleteBracingCommand
	{
		[CompilerGenerated]
		get
		{
			return nHwMxM9oyDL;
		}
		[CompilerGenerated]
		private set
		{
			nHwMxM9oyDL = value;
		}
	}

	public ICommand ToggleBraceBayCommand
	{
		[CompilerGenerated]
		get
		{
			return Ds3Mx9eg9wW;
		}
		[CompilerGenerated]
		private set
		{
			Ds3Mx9eg9wW = value;
		}
	}

	public string BrcBaysText
	{
		get
		{
			return vprM9O4a3uG;
		}
		set
		{
			Set(ref vprM9O4a3uG, value ?? string.Empty, "BrcBaysText");
		}
	}

	public string BrcRoofType
	{
		get
		{
			return WHRM9q4y7bM;
		}
		set
		{
			Set(ref WHRM9q4y7bM, value ?? "Chữ X", "BrcRoofType");
		}
	}

	public string BrcRoofPanels
	{
		get
		{
			return LYiM9gpCElQ;
		}
		set
		{
			Set(ref LYiM9gpCElQ, value ?? "Tự động", "BrcRoofPanels");
		}
	}

	public string BrcWallType
	{
		get
		{
			return jGFM9a8GXAs;
		}
		set
		{
			Set(ref jGFM9a8GXAs, value ?? "Chữ X", "BrcWallType");
		}
	}

	public string BrcWallTiers
	{
		get
		{
			return jBOM9KeLLbX;
		}
		set
		{
			Set(ref jBOM9KeLLbX, value ?? "Tự động", "BrcWallTiers");
		}
	}

	public string BrcWallSides
	{
		get
		{
			return louM9EuHUp9;
		}
		set
		{
			Set(ref louM9EuHUp9, value ?? "Cả 2 tường dọc", "BrcWallSides");
		}
	}

	public string BrcStrutMode
	{
		get
		{
			return F1ZM94gVuSe;
		}
		set
		{
			Set(ref F1ZM94gVuSe, value ?? "Tại nút giằng + vai cột", "BrcStrutMode");
		}
	}

	public SectionPreset? BrcRoofSection
	{
		get
		{
			return eM0M9k83cbw;
		}
		set
		{
			Set(ref eM0M9k83cbw, value, "BrcRoofSection");
		}
	}

	public SectionPreset? BrcWallSection
	{
		get
		{
			return veYM9A5PjlB;
		}
		set
		{
			Set(ref veYM9A5PjlB, value, "BrcWallSection");
		}
	}

	public SectionPreset? BrcStrutSection
	{
		get
		{
			return KqZM9F5wEoX;
		}
		set
		{
			Set(ref KqZM9F5wEoX, value, "BrcStrutSection");
		}
	}

	public SectionPreset? BrcEaveSection
	{
		get
		{
			return aToM9YDoQX3;
		}
		set
		{
			Set(ref aToM9YDoQX3, value, "BrcEaveSection");
		}
	}

	public bool BrcConnections
	{
		get
		{
			return rZCM9dTOujM;
		}
		set
		{
			Set(ref rZCM9dTOujM, value, "BrcConnections");
		}
	}

	public bool BrcReplaceOld
	{
		get
		{
			return UwMM9pbjJeG;
		}
		set
		{
			Set(ref UwMM9pbjJeG, value, "BrcReplaceOld");
		}
	}

	public BracingPreviewData? BrcPreview
	{
		get
		{
			return ckLMxVi5yRm;
		}
		private set
		{
			Set(ref ckLMxVi5yRm, value, "BrcPreview");
		}
	}

	public string BrcStatus
	{
		get
		{
			return mmsM9o1p14U;
		}
		private set
		{
			Set(ref mmsM9o1p14U, value, "BrcStatus");
		}
	}

	public IReadOnlyList<string> CnpKindOptions
	{
		[CompilerGenerated]
		get
		{
			return XWhMxKwP3In;
		}
	}

	public IReadOnlyList<string> CnpSagOptions
	{
		[CompilerGenerated]
		get
		{
			return AJJMxENIm8H;
		}
	}

	public ObservableCollection<string> CnpWallOptions
	{
		[CompilerGenerated]
		get
		{
			return at3Mx4vGacV;
		}
	}

	public ObservableCollection<string> CnpGridNames
	{
		[CompilerGenerated]
		get
		{
			return dP2MxoRFshX;
		}
	}

	public ObservableCollection<SectionPreset> CnpFrameSections
	{
		[CompilerGenerated]
		get
		{
			return X9KMxknwPmP;
		}
	}

	public ObservableCollection<SectionPreset> CnpPurlinSections
	{
		[CompilerGenerated]
		get
		{
			return sIIMxAEgLN0;
		}
	}

	public ICommand ApplyCanopyCommand
	{
		[CompilerGenerated]
		get
		{
			return GXNMxFUCFMp;
		}
		[CompilerGenerated]
		private set
		{
			GXNMxFUCFMp = value;
		}
	}

	public ICommand DeleteCanopyCommand
	{
		[CompilerGenerated]
		get
		{
			return NF1MxY7jFDh;
		}
		[CompilerGenerated]
		private set
		{
			NF1MxY7jFDh = value;
		}
	}

	public ICommand NewCanopyCommand
	{
		[CompilerGenerated]
		get
		{
			return exAMxdX0Wdt;
		}
		[CompilerGenerated]
		private set
		{
			exAMxdX0Wdt = value;
		}
	}

	public ICommand ApplyCnpRowShiftCommand
	{
		[CompilerGenerated]
		get
		{
			return TPPMxpCediT;
		}
		[CompilerGenerated]
		private set
		{
			TPPMxpCediT = value;
		}
	}

	public ICommand ClearCnpRowShiftsCommand
	{
		[CompilerGenerated]
		get
		{
			return rGcMxtEPZva;
		}
		[CompilerGenerated]
		private set
		{
			rGcMxtEPZva = value;
		}
	}

	public string CnpKind
	{
		get
		{
			return FIaMxc82lqe;
		}
		set
		{
			if (!Set(ref FIaMxc82lqe, value ?? "Mái phụ (lean-to)", "CnpKind"))
			{
				return;
			}
			Dc1Mif1UTfq("CnpIsLean");
			Dc1Mif1UTfq("CnpIsCanopy");
			if (!l5sMxgMkKHG)
			{
				string[] array = ((!CnpIsLean) ? QM3MxjufgN2 : G37MxmCqHRL);
				CnpWallOptions.Clear();
				string[] array2 = array;
				foreach (string item in array2)
				{
					CnpWallOptions.Add(item);
				}
				jOCMxTagMVa = array[0];
				Dc1Mif1UTfq("CnpWall");
				NmTMCC0ak3P(bool_83: true);
			}
		}
	}

	public string CnpWall
	{
		get
		{
			return jOCMxTagMVa;
		}
		set
		{
			if (value != null && Set(ref jOCMxTagMVa, value, "CnpWall") && !l5sMxgMkKHG)
			{
				NmTMCC0ak3P(bool_83: false);
			}
		}
	}

	public bool CnpIsLean => FIaMxc82lqe == "Mái phụ (lean-to)";

	public bool CnpIsCanopy => !CnpIsLean;

	public string? CnpGridFrom
	{
		get
		{
			return sQGMx3Uvr4j;
		}
		set
		{
			Set(ref sQGMx3Uvr4j, value, "CnpGridFrom");
		}
	}

	public string? CnpGridTo
	{
		get
		{
			return p7gMxZdnivA;
		}
		set
		{
			Set(ref p7gMxZdnivA, value, "CnpGridTo");
		}
	}

	public string CnpWidth
	{
		get
		{
			return yqVMxRYim0M;
		}
		set
		{
			Set(ref yqVMxRYim0M, value, "CnpWidth");
		}
	}

	public string CnpHeight
	{
		get
		{
			return Pu9MxJnFN4p;
		}
		set
		{
			Set(ref Pu9MxJnFN4p, value, "CnpHeight");
		}
	}

	public string CnpSlope
	{
		get
		{
			return taMMxDFc9DK;
		}
		set
		{
			Set(ref taMMxDFc9DK, value, "CnpSlope");
		}
	}

	public string CnpOverhang
	{
		get
		{
			return MBrMxbVncIk;
		}
		set
		{
			Set(ref MBrMxbVncIk, value, "CnpOverhang");
		}
	}

	public string CnpE1
	{
		get
		{
			return DLiMxventdc;
		}
		set
		{
			Set(ref DLiMxventdc, value, "CnpE1");
		}
	}

	public string CnpE2
	{
		get
		{
			return mYNMxBwFxL8;
		}
		set
		{
			Set(ref mYNMxBwFxL8, value, "CnpE2");
		}
	}

	public string CnpMaxSpacing
	{
		get
		{
			return y4KMxGhSSQg;
		}
		set
		{
			Set(ref y4KMxGhSSQg, value, "CnpMaxSpacing");
		}
	}

	public string CnpSpacingList
	{
		get
		{
			return rVmMxhZkaCi;
		}
		set
		{
			Set(ref rVmMxhZkaCi, value, "CnpSpacingList");
		}
	}

	public string CnpSag
	{
		get
		{
			return WriMxwltO1Y;
		}
		set
		{
			Set(ref WriMxwltO1Y, value ?? "Tự động", "CnpSag");
		}
	}

	public string CnpSagDia
	{
		get
		{
			return YEIMxQnl7Cl;
		}
		set
		{
			Set(ref YEIMxQnl7Cl, value, "CnpSagDia");
		}
	}

	public string CnpExtStart
	{
		get
		{
			return pfaMx6TTfiq;
		}
		set
		{
			Set(ref pfaMx6TTfiq, value, "CnpExtStart");
		}
	}

	public string CnpExtEnd
	{
		get
		{
			return OFFMxrlVS97;
		}
		set
		{
			Set(ref OFFMxrlVS97, value, "CnpExtEnd");
		}
	}

	public string CnpTieHeight
	{
		get
		{
			return t0XMxXdB23J;
		}
		set
		{
			Set(ref t0XMxXdB23J, value, "CnpTieHeight");
		}
	}

	public string CnpTieDia
	{
		get
		{
			return zlJMx0cwxGb;
		}
		set
		{
			Set(ref zlJMx0cwxGb, value, "CnpTieDia");
		}
	}

	public SectionPreset? CnpMemberSection
	{
		get
		{
			return lAJMxIgCXTN;
		}
		set
		{
			Set(ref lAJMxIgCXTN, value, "CnpMemberSection");
		}
	}

	public SectionPreset? CnpColumnSection
	{
		get
		{
			return N3YMxyX5GMm;
		}
		set
		{
			Set(ref N3YMxyX5GMm, value, "CnpColumnSection");
		}
	}

	public SectionPreset? CnpPurlinSection
	{
		get
		{
			return wenMxSR06ZM;
		}
		set
		{
			Set(ref wenMxSR06ZM, value, "CnpPurlinSection");
		}
	}

	public bool CnpCleats
	{
		get
		{
			return RubMxWpCn0n;
		}
		set
		{
			Set(ref RubMxWpCn0n, value, "CnpCleats");
		}
	}

	public bool CnpFlipLip
	{
		get
		{
			return D7ZMx8GWRKQ;
		}
		set
		{
			Set(ref D7ZMx8GWRKQ, value, "CnpFlipLip");
		}
	}

	public bool CnpConnections
	{
		get
		{
			return XUgMx5hnIAe;
		}
		set
		{
			Set(ref XUgMx5hnIAe, value, "CnpConnections");
		}
	}

	public bool CnpReplaceOld
	{
		get
		{
			return vxkMxuVDxXV;
		}
		set
		{
			Set(ref vxkMxuVDxXV, value, "CnpReplaceOld");
		}
	}

	public bool CnpEdgeBeam
	{
		get
		{
			return RdTMx1DPxlX;
		}
		set
		{
			Set(ref RdTMx1DPxlX, value, "CnpEdgeBeam");
		}
	}

	public bool CnpTie
	{
		get
		{
			return CXwMx7gx9WV;
		}
		set
		{
			Set(ref CXwMx7gx9WV, value, "CnpTie");
		}
	}

	public string CnpRowShift
	{
		get
		{
			return giZMx2Ypi7i;
		}
		set
		{
			Set(ref giZMx2Ypi7i, value, "CnpRowShift");
		}
	}

	public LeanToPreviewData? CnpPreview
	{
		get
		{
			return QMgMxOdjA4o;
		}
		private set
		{
			Set(ref QMgMxOdjA4o, value, "CnpPreview");
		}
	}

	public string CnpStatus
	{
		get
		{
			return YiJMxfveH3k;
		}
		private set
		{
			Set(ref YiJMxfveH3k, value, "CnpStatus");
		}
	}

	public string CnpEditingText
	{
		get
		{
			HtRoofSystem htRoofSystem = AVvMLtdlwsI();
			if (htRoofSystem != null)
			{
				return "Đang sửa hệ " + htRoofSystem.Id;
			}
			return "Sẽ tạo hệ mới";
		}
	}

	public int CnpSelectedRow
	{
		get
		{
			return MNnMxqLnemT;
		}
		set
		{
			if (Set(ref MNnMxqLnemT, value, "CnpSelectedRow"))
			{
				CnpRowShift = (TRCMxa8Xyjh.FirstOrDefault((HtRowOverride o) => o.Index == value)?.ShiftMm ?? 0.0).ToString("0", CultureInfo.InvariantCulture);
				Dc1Mif1UTfq("CnpSelectedRowText");
				BCtMCsmPETG();
			}
		}
	}

	public string CnpSelectedRowText
	{
		get
		{
			if (MNnMxqLnemT < 0)
			{
				return "Click 1 xà gồ trên hình để dịch riêng";
			}
			return "Hàng " + (MNnMxqLnemT + 1).ToString(CultureInfo.InvariantCulture) + " (tính từ diềm)";
		}
	}

	private string CnpKindCode
	{
		get
		{
			if (CnpIsLean)
			{
				return "LeanTo";
			}
			return "Canopy";
		}
	}

	public IReadOnlyList<FramePresetChoice> Presets
	{
		[CompilerGenerated]
		get
		{
			return bScMmJuEI5F;
		}
	}

	public IReadOnlyList<CodeDisplayItem> EaveVariants
	{
		[CompilerGenerated]
		get
		{
			return iujMmDm22dB;
		}
	}

	public ObservableCollection<SectionPreset> PresetSections
	{
		[CompilerGenerated]
		get
		{
			return RE3MmbHBcfk;
		}
	}

	public HtSteelModel Model
	{
		[CompilerGenerated]
		get
		{
			return QfVMmvoNfnd;
		}
		[CompilerGenerated]
		private set
		{
			QfVMmvoNfnd = value;
		}
	}

	public ObservableCollection<RoleSummaryItem> RoleSummaries
	{
		[CompilerGenerated]
		get
		{
			return ib9MmBj8Nng;
		}
	}

	public ObservableCollection<ShopDrawingSheet> DrawingSheets
	{
		[CompilerGenerated]
		get
		{
			return nLDMmGDDn5H;
		}
	}

	public ObservableCollection<ShopDrawingSheet> FilteredDrawingSheets
	{
		[CompilerGenerated]
		get
		{
			return apeMmhDtgNN;
		}
	}

	public ObservableCollection<SlicePreset> ViewSlices
	{
		[CompilerGenerated]
		get
		{
			return JNEMmwideaF;
		}
	}

	public ICommand GenerateCommand
	{
		[CompilerGenerated]
		get
		{
			return OYaMmQhHSsD;
		}
	}

	public ICommand UndoCommand
	{
		[CompilerGenerated]
		get
		{
			return iYxMm6E9IQ1;
		}
	}

	public ICommand ViewCommand
	{
		[CompilerGenerated]
		get
		{
			return Cq8MmrZ1Epv;
		}
	}

	public ICommand MoveToolCommand
	{
		[CompilerGenerated]
		get
		{
			return BjgMmXStlIq;
		}
	}

	public ICommand CopyToolCommand
	{
		[CompilerGenerated]
		get
		{
			return GSNMm0V0RDn;
		}
	}

	public ICommand ExtendToolCommand
	{
		[CompilerGenerated]
		get
		{
			return vcuMm2rqPxt;
		}
	}

	public ICommand SplitToolCommand
	{
		[CompilerGenerated]
		get
		{
			return wLGMmfSC4IQ;
		}
	}

	public ICommand ExtendNumericCommand
	{
		[CompilerGenerated]
		get
		{
			return kBsMmIn8Klh;
		}
	}

	public ICommand SplitMidCommand
	{
		[CompilerGenerated]
		get
		{
			return RoIMmyR7QEm;
		}
	}

	public ICommand DrawColumnToolCommand
	{
		[CompilerGenerated]
		get
		{
			return owHMmSyagbW;
		}
	}

	public ICommand DrawBeamToolCommand
	{
		[CompilerGenerated]
		get
		{
			return ss7MmW1Jmbd;
		}
	}

	public ICommand DrawPortalRafterToolCommand
	{
		[CompilerGenerated]
		get
		{
			return tw7Mm8qwxyN;
		}
	}

	public ICommand DrawPurlinArrayToolCommand
	{
		[CompilerGenerated]
		get
		{
			return VJdMm5TL4MS;
		}
	}

	public ICommand DrawXBracingToolCommand
	{
		[CompilerGenerated]
		get
		{
			return gjRMmukdc8r;
		}
	}

	public ICommand DrawPlateToolCommand
	{
		[CompilerGenerated]
		get
		{
			return aSLMm18dUZ0;
		}
	}

	public ICommand PlaceConnectionToolCommand
	{
		[CompilerGenerated]
		get
		{
			return iDOMm7TkDqd;
		}
	}

	public ICommand PickConnectionPartsCommand
	{
		[CompilerGenerated]
		get
		{
			return v2lMmOxNtSg;
		}
	}

	public ICommand TrimToMemberToolCommand
	{
		[CompilerGenerated]
		get
		{
			return hCHMmql35bC;
		}
	}

	public ICommand DrawConstructionLineCommand
	{
		[CompilerGenerated]
		get
		{
			return rtWMmgeS9Hu;
		}
	}

	public ICommand DrawParallelConstructionLineCommand
	{
		[CompilerGenerated]
		get
		{
			return CLcMma6OSlM;
		}
	}

	public ICommand DrawConstructionCircleCommand
	{
		[CompilerGenerated]
		get
		{
			return NMbMmKDKxcC;
		}
	}

	public ICommand DeleteConstructionLineCommand
	{
		[CompilerGenerated]
		get
		{
			return qjhMmEXYZEO;
		}
	}

	public ICommand ClearConstructionLinesCommand
	{
		[CompilerGenerated]
		get
		{
			return lCFMm4Ji3uS;
		}
	}

	public ICommand BatchColumnsOnGridCommand
	{
		[CompilerGenerated]
		get
		{
			return ghvMmow1ABa;
		}
	}

	public ICommand AutoGableColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return ztVMmkRQiot;
		}
	}

	public ICommand ReplicateAlongYGridsCommand
	{
		[CompilerGenerated]
		get
		{
			return BHbMmA6xwtg;
		}
	}

	public ICommand MirrorSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return yMlMmF15Anm;
		}
	}

	public ICommand FlipMemberDirectionCommand
	{
		[CompilerGenerated]
		get
		{
			return V4FMmYv0qSC;
		}
	}

	public ICommand RotateSelected90Command
	{
		[CompilerGenerated]
		get
		{
			return wyYMmdQr8v6;
		}
	}

	public ICommand AutoOrientSelectedColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return acqMmpfTUMN;
		}
	}

	public ICommand ApplyManualPanelToSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return RnTMmtvlkem;
		}
	}

	public ICommand AutoTieStrutsAndSagRodsCommand
	{
		[CompilerGenerated]
		get
		{
			return mhYMmzWa6g3;
		}
	}

	public ICommand AutoCraneBracketsCommand
	{
		[CompilerGenerated]
		get
		{
			return plAMjVvI0OD;
		}
	}

	public ICommand PrevViewSliceCommand
	{
		[CompilerGenerated]
		get
		{
			return DDUMjn7UYXt;
		}
	}

	public ICommand NextViewSliceCommand
	{
		[CompilerGenerated]
		get
		{
			return P4iMjsbCet4;
		}
	}

	public ICommand SetFrameSubModeCommand
	{
		[CompilerGenerated]
		get
		{
			return GF7MjH8FMKR;
		}
	}

	public ICommand ApplyGridsCommand
	{
		[CompilerGenerated]
		get
		{
			return kupMjULpe7V;
		}
	}

	public ICommand NewBlankManualModelCommand
	{
		[CompilerGenerated]
		get
		{
			return fJGMjLgSZfD;
		}
	}

	public ICommand SubmitCoordInputCommand
	{
		[CompilerGenerated]
		get
		{
			return RSmMjC4rdpT;
		}
	}

	public ICommand FocusZoneCommand
	{
		[CompilerGenerated]
		get
		{
			return NPJMjiTNV6S;
		}
	}

	public ICommand SelectRoleCommand
	{
		[CompilerGenerated]
		get
		{
			return XJFMje3tK4V;
		}
	}

	public ICommand ModeCommand
	{
		[CompilerGenerated]
		get
		{
			return w13Mjl2K5TP;
		}
	}

	public ICommand GeneratePortalConnectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return F4FMjMZlLvx;
		}
	}

	public ICommand AttachSampleConnectionCommand
	{
		[CompilerGenerated]
		get
		{
			return WqqMj9rKdx1;
		}
	}

	public ICommand ClearConnectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return Y2hMjx1F4Jg;
		}
	}

	public ICommand BuildDrawingsCommand
	{
		[CompilerGenerated]
		get
		{
			return YAiMjmAxKPy;
		}
	}

	public ICommand BuildSelectedAssemblyDrawingCommand
	{
		[CompilerGenerated]
		get
		{
			return QMQMjjfri7s;
		}
	}

	public ICommand BuildSelectedSinglePartDrawingCommand
	{
		[CompilerGenerated]
		get
		{
			return tsnMjNV5qSn;
		}
	}

	public ICommand SetSheetFilterCommand
	{
		[CompilerGenerated]
		get
		{
			return qgQMjcGkTAN;
		}
	}

	public ICommand SelectSheetPartsIn3DCommand
	{
		[CompilerGenerated]
		get
		{
			return rhoMjT4lYqg;
		}
	}

	public ICommand ToggleFreezeSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return EREMj36i9V1;
		}
	}

	public ICommand ExportRevitSheetsCommand
	{
		[CompilerGenerated]
		get
		{
			return PvvMjZ42INs;
		}
	}

	public ICommand ExportCadDrawingsCommand
	{
		[CompilerGenerated]
		get
		{
			return xQpMjPkE6mk;
		}
	}

	public ICommand SyncToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return wWAMjRveCdm;
		}
	}

	public ICommand LoadFromRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return W4nMjJXvpK9;
		}
	}

	public ICommand DeleteFromRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return KUsMjDW1yT7;
		}
	}

	public ICommand HideCommand
	{
		[CompilerGenerated]
		get
		{
			return AlYMjb2sVY9;
		}
	}

	public ICommand IsolateCommand
	{
		[CompilerGenerated]
		get
		{
			return Nm6Mjvij703;
		}
	}

	public ICommand ShowAllCommand
	{
		[CompilerGenerated]
		get
		{
			return hKEMjBBxPiP;
		}
	}

	public ICommand FitCommand
	{
		[CompilerGenerated]
		get
		{
			return g2dMjGJsaiq;
		}
	}

	public ICommand FitSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return n5AMjhefNyU;
		}
	}

	public ICommand ApplyViewRangeCommand
	{
		[CompilerGenerated]
		get
		{
			return isqMjwIGSbD;
		}
	}

	public ICommand ResetViewRangeCommand
	{
		[CompilerGenerated]
		get
		{
			return IxtMjQ0pD98;
		}
	}

	public ICommand PickSection2PtCommand
	{
		[CompilerGenerated]
		get
		{
			return ReMMj6kPZLq;
		}
	}

	public ICommand CanvasSelectModeCommand
	{
		[CompilerGenerated]
		get
		{
			return nyUMjrGxmb3;
		}
	}

	public ICommand CanvasDimHCommand
	{
		[CompilerGenerated]
		get
		{
			return DpfMjXKqThT;
		}
	}

	public ICommand CanvasDimVCommand
	{
		[CompilerGenerated]
		get
		{
			return llqMj00Ijug;
		}
	}

	public ICommand CanvasDimAlignedCommand
	{
		[CompilerGenerated]
		get
		{
			return MwhMj2dMScb;
		}
	}

	public ICommand CanvasTagPartCommand
	{
		[CompilerGenerated]
		get
		{
			return o8YMjfioRsr;
		}
	}

	public ICommand CanvasTagWeldCommand
	{
		[CompilerGenerated]
		get
		{
			return FjeMjIncf8j;
		}
	}

	public ICommand CanvasSectionCutCommand
	{
		[CompilerGenerated]
		get
		{
			return r8HMjyQWIlv;
		}
	}

	public ICommand CanvasDetailCircleCommand
	{
		[CompilerGenerated]
		get
		{
			return ckYMjStdqgr;
		}
	}

	public ICommand CanvasLevelMarkCommand
	{
		[CompilerGenerated]
		get
		{
			return BNhMjW9ToKO;
		}
	}

	public ICommand CanvasTextNoteCommand
	{
		[CompilerGenerated]
		get
		{
			return WDMMj8jDlem;
		}
	}

	public ICommand CanvasAlignCommand
	{
		[CompilerGenerated]
		get
		{
			return B0AMj5lCITg;
		}
	}

	public ICommand ApplySelected2DAnnotationTextCommand
	{
		[CompilerGenerated]
		get
		{
			return af8MjuduLTk;
		}
	}

	public ICommand CanvasEditTextCommand
	{
		[CompilerGenerated]
		get
		{
			return TYYMj1EZBOU;
		}
	}

	public ICommand CanvasDeleteAnnCommand
	{
		[CompilerGenerated]
		get
		{
			return qZQMj7bvTuh;
		}
	}

	public SlicePreset? SelectedViewSlice
	{
		get
		{
			return SuIMjq8DN8K;
		}
		set
		{
			if (Set(ref SuIMjq8DN8K, value, "SelectedViewSlice") && !vKqMjOYFdoN && value != null)
			{
				FM9MjgiotRt = value.DefaultNegMm.ToString("0", CultureInfo.InvariantCulture);
				S3fMjad0Z5K = value.DefaultPosMm.ToString("0", CultureInfo.InvariantCulture);
				Dc1Mif1UTfq("ViewRangeNegMm");
				Dc1Mif1UTfq("ViewRangePosMm");
				if (value.Mode == "PlanLevel")
				{
					WorkPlaneZText = value.CoordMm.ToString("0", CultureInfo.InvariantCulture);
				}
				SrTMiZ390D0(bool_83: true);
			}
		}
	}

	public string ViewRangeNegMm
	{
		get
		{
			return FM9MjgiotRt;
		}
		set
		{
			Set(ref FM9MjgiotRt, value, "ViewRangeNegMm");
		}
	}

	public string ViewRangePosMm
	{
		get
		{
			return S3fMjad0Z5K;
		}
		set
		{
			Set(ref S3fMjad0Z5K, value, "ViewRangePosMm");
		}
	}

	public bool FilterColumns
	{
		get
		{
			return h8fMjKH8jlk;
		}
		set
		{
			if (Set(ref h8fMjKH8jlk, value, "FilterColumns"))
			{
				liQMiReuKZq();
			}
		}
	}

	public bool FilterRafters
	{
		get
		{
			return cDeMjETsLsK;
		}
		set
		{
			if (Set(ref cDeMjETsLsK, value, "FilterRafters"))
			{
				liQMiReuKZq();
			}
		}
	}

	public bool FilterPurlins
	{
		get
		{
			return pM6Mj41iEGO;
		}
		set
		{
			if (Set(ref pM6Mj41iEGO, value, "FilterPurlins"))
			{
				liQMiReuKZq();
			}
		}
	}

	public bool FilterBracing
	{
		get
		{
			return LdaMjo7Xgu4;
		}
		set
		{
			if (Set(ref LdaMjo7Xgu4, value, "FilterBracing"))
			{
				liQMiReuKZq();
			}
		}
	}

	public bool FilterPlates
	{
		get
		{
			return NttMjkYYQ9T;
		}
		set
		{
			if (Set(ref NttMjkYYQ9T, value, "FilterPlates"))
			{
				liQMiReuKZq();
			}
		}
	}

	public bool FilterBolts
	{
		get
		{
			return EU0MjApxCIf;
		}
		set
		{
			if (Set(ref EU0MjApxCIf, value, "FilterBolts"))
			{
				liQMiReuKZq();
			}
		}
	}

	public bool FilterWelds
	{
		get
		{
			return w54MjFOrM0C;
		}
		set
		{
			if (Set(ref w54MjFOrM0C, value, "FilterWelds"))
			{
				Dc1Mif1UTfq("ShowWelds");
				liQMiReuKZq();
			}
		}
	}

	public bool ShowWelds
	{
		get
		{
			return w54MjFOrM0C;
		}
		set
		{
			FilterWelds = value;
		}
	}

	public bool FilterDims
	{
		get
		{
			return UDOMjYkaXbH;
		}
		set
		{
			if (Set(ref UDOMjYkaXbH, value, "FilterDims"))
			{
				liQMiReuKZq();
			}
		}
	}

	public string WorkspaceMode
	{
		get
		{
			return RYlMjd2mYu9;
		}
		set
		{
			if (Set(ref RYlMjd2mYu9, value, "WorkspaceMode"))
			{
				Dc1Mif1UTfq("IsModeFrame");
				Dc1Mif1UTfq("IsModeConn");
				Dc1Mif1UTfq("IsModeDraw");
				if (RYlMjd2mYu9 == "draw" && DrawingSheets.Count == 0 && Model.Parts.Count > 0)
				{
					YG4MiJDRTds();
				}
				Dc1Mif1UTfq("ShowDrawing2DCanvas");
			}
		}
	}

	public bool IsModeFrame
	{
		get
		{
			return RYlMjd2mYu9 == "frame";
		}
		set
		{
			if (value)
			{
				WorkspaceMode = "frame";
			}
		}
	}

	public bool IsModeConn
	{
		get
		{
			return RYlMjd2mYu9 == "conn";
		}
		set
		{
			if (value)
			{
				WorkspaceMode = "conn";
			}
		}
	}

	public bool IsModeDraw
	{
		get
		{
			return RYlMjd2mYu9 == "draw";
		}
		set
		{
			if (value)
			{
				WorkspaceMode = "draw";
			}
		}
	}

	public bool IsPreviewingDrawing2D
	{
		get
		{
			return tEAMjp4sdoA;
		}
		set
		{
			if (Set(ref tEAMjp4sdoA, value, "IsPreviewingDrawing2D"))
			{
				Dc1Mif1UTfq("ShowDrawing2DCanvas");
			}
		}
	}

	public bool ShowDrawing2DCanvas
	{
		get
		{
			if (!IsModeDraw || !IsPreviewingDrawing2D)
			{
				return false;
			}
			return YxWMjtOKuee != null;
		}
	}

	public ShopDrawingSheet? SelectedDrawingSheet
	{
		get
		{
			return YxWMjtOKuee;
		}
		set
		{
			if (Set(ref YxWMjtOKuee, value, "SelectedDrawingSheet"))
			{
				Dc1Mif1UTfq("ShowDrawing2DCanvas");
				Dc1Mif1UTfq("SelectedSheetStatusSummary");
				b3KMmRmBBKx?.Invoke(YxWMjtOKuee);
			}
		}
	}

	public bool CreateRevitSheets
	{
		get
		{
			return GfeMjz1Tssa;
		}
		set
		{
			Set(ref GfeMjz1Tssa, value, "CreateRevitSheets");
		}
	}

	public bool CreateRevitSchedule
	{
		get
		{
			return l8hMNVwZaAQ;
		}
		set
		{
			Set(ref l8hMNVwZaAQ, value, "CreateRevitSchedule");
		}
	}

	public bool ExportAllCadSheets
	{
		get
		{
			return EVWMNngWSco;
		}
		set
		{
			Set(ref EVWMNngWSco, value, "ExportAllCadSheets");
		}
	}

	public IReadOnlyList<CodeDisplayItem> ManualRoleOptions
	{
		[CompilerGenerated]
		get
		{
			return KgkMNyLgHYU;
		}
		[CompilerGenerated]
		private set
		{
			KgkMNyLgHYU = value;
		}
	}

	public IReadOnlyList<CodeDisplayItem> ManualRafterStyleOptions
	{
		[CompilerGenerated]
		get
		{
			return yLbMNS40wF3;
		}
		[CompilerGenerated]
		private set
		{
			yLbMNS40wF3 = value;
		}
	}

	public IReadOnlyList<int> ManualRafterSegmentOptions
	{
		[CompilerGenerated]
		get
		{
			return hZjMNWBV5kn;
		}
	}

	public IReadOnlyList<CodeDisplayItem> ManualConnectionOptions
	{
		[CompilerGenerated]
		get
		{
			return e6OMN8sHLvJ;
		}
		[CompilerGenerated]
		private set
		{
			e6OMN8sHLvJ = value;
		}
	}

	public IReadOnlyList<string> RoleCodeOptions
	{
		[CompilerGenerated]
		get
		{
			return pF0MN59eJ4j;
		}
	}

	public string FrameSubMode
	{
		get
		{
			return EL7MNsSpsWE;
		}
		set
		{
			string text = ((!string.IsNullOrWhiteSpace(value)) ? value.Trim().ToLowerInvariant() : "template");
			if (Set(ref EL7MNsSpsWE, text, "FrameSubMode"))
			{
				Dc1Mif1UTfq("IsFrameTemplateMode");
				Dc1Mif1UTfq("IsFrameManualMode");
				StatusText = ((!(text == "manual")) ? "Chế độ THEO MẪU PEB: Chọn mẫu khung K01..K08 và sinh nhanh toàn bộ nhà xưởng." : "Chế độ DỰNG THỦ CÔNG TEKLA: Định nghĩa Lưới trục (X/Y), Cao trình (Z), Mặt phẳng làm việc (Z_work) và dựng từng Cột, Kèo, Dầm, Xà gồ, Giằng, Liên kết chính xác.");
			}
		}
	}

	public bool IsFrameTemplateMode
	{
		get
		{
			return EL7MNsSpsWE == "template";
		}
		set
		{
			if (value)
			{
				FrameSubMode = "template";
			}
		}
	}

	public bool IsFrameManualMode
	{
		get
		{
			return EL7MNsSpsWE == "manual";
		}
		set
		{
			if (value)
			{
				FrameSubMode = "manual";
			}
		}
	}

	public string GridXSpacings
	{
		get
		{
			return My5MNLb6Ha3;
		}
		set
		{
			Set(ref My5MNLb6Ha3, value, "GridXSpacings");
		}
	}

	public string GridXLabels
	{
		get
		{
			return yM4MNCDUXiC;
		}
		set
		{
			Set(ref yM4MNCDUXiC, value, "GridXLabels");
		}
	}

	public string GridYSpacings
	{
		get
		{
			return wxVMNihM6ec;
		}
		set
		{
			Set(ref wxVMNihM6ec, value, "GridYSpacings");
		}
	}

	public string GridYLabels
	{
		get
		{
			return JcwMNeCdQij;
		}
		set
		{
			Set(ref JcwMNeCdQij, value, "GridYLabels");
		}
	}

	public string LevelElevations
	{
		get
		{
			return PpMMNlhddpE;
		}
		set
		{
			Set(ref PpMMNlhddpE, value, "LevelElevations");
		}
	}

	public string LevelTitles
	{
		get
		{
			return ce4MNMNZ0bc;
		}
		set
		{
			Set(ref ce4MNMNZ0bc, value, "LevelTitles");
		}
	}

	public string WorkPlaneZText
	{
		get
		{
			return Lx0MN9qkkHl;
		}
		set
		{
			if (Set(ref Lx0MN9qkkHl, value, "WorkPlaneZText") && double.TryParse((value ?? string.Empty).Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				WorkPlaneZ = result;
			}
		}
	}

	public double WorkPlaneZ
	{
		get
		{
			return TFTMNxwxik2;
		}
		set
		{
			if (Set(ref TFTMNxwxik2, value, "WorkPlaneZ"))
			{
				string text = value.ToString("0", CultureInfo.InvariantCulture);
				if (Lx0MN9qkkHl != text)
				{
					Lx0MN9qkkHl = text;
					Dc1Mif1UTfq("WorkPlaneZText");
				}
			}
		}
	}

	public CodeDisplayItem? SelectedManualRoleOption
	{
		get
		{
			return XaIMNmswJFK;
		}
		set
		{
			if (Set(ref XaIMNmswJFK, value, "SelectedManualRoleOption") && value != null)
			{
				A0NMC9jK5Dl(value.Code);
			}
		}
	}

	public SectionPreset? SelectedManualSectionPreset
	{
		get
		{
			return CjnMNjQ8Kfj;
		}
		set
		{
			if (Set(ref CjnMNjQ8Kfj, value, "SelectedManualSectionPreset") && value != null)
			{
				ManualHStart = value.DepthStart.ToString("0.###", CultureInfo.InvariantCulture);
				ManualHEnd = value.DepthEnd.ToString("0.###", CultureInfo.InvariantCulture);
				ManualWidth = value.FlangeWidth.ToString("0.###", CultureInfo.InvariantCulture);
				ManualTw = value.WebThickness.ToString("0.###", CultureInfo.InvariantCulture);
				ManualTf = value.FlangeThickness.ToString("0.###", CultureInfo.InvariantCulture);
			}
		}
	}

	public string ManualMark
	{
		get
		{
			return WRyMNNXGkBD;
		}
		set
		{
			Set(ref WRyMNNXGkBD, value, "ManualMark");
		}
	}

	public string ManualMaterial
	{
		get
		{
			return kg8MNcePHS6;
		}
		set
		{
			Set(ref kg8MNcePHS6, value, "ManualMaterial");
		}
	}

	public string ManualHStart
	{
		get
		{
			return xWvMNTKV3WR;
		}
		set
		{
			Set(ref xWvMNTKV3WR, value, "ManualHStart");
		}
	}

	public string ManualHEnd
	{
		get
		{
			return csBMN3Z5kO9;
		}
		set
		{
			Set(ref csBMN3Z5kO9, value, "ManualHEnd");
		}
	}

	public string ManualWidth
	{
		get
		{
			return glIMNZN06ti;
		}
		set
		{
			Set(ref glIMNZN06ti, value, "ManualWidth");
		}
	}

	public string ManualTw
	{
		get
		{
			return A87MNP54cB5;
		}
		set
		{
			Set(ref A87MNP54cB5, value, "ManualTw");
		}
	}

	public string ManualTf
	{
		get
		{
			return kCvMNRKPvuI;
		}
		set
		{
			Set(ref kCvMNRKPvuI, value, "ManualTf");
		}
	}

	public string ManualRotDeg
	{
		get
		{
			return wTFMNJpn6nr;
		}
		set
		{
			Set(ref wTFMNJpn6nr, value, "ManualRotDeg");
		}
	}

	public string ManualAnchor
	{
		get
		{
			return JefMNDvYRrb;
		}
		set
		{
			Set(ref JefMNDvYRrb, value, "ManualAnchor");
		}
	}

	public string ManualColBotZ
	{
		get
		{
			return xqEMNbjkQ9B;
		}
		set
		{
			Set(ref xqEMNbjkQ9B, value, "ManualColBotZ");
		}
	}

	public string ManualColTopZ
	{
		get
		{
			return IBXMNvZvDwj;
		}
		set
		{
			Set(ref IBXMNvZvDwj, value, "ManualColTopZ");
		}
	}

	public string ManualOffsetX
	{
		get
		{
			return O4lMNBx3daO;
		}
		set
		{
			Set(ref O4lMNBx3daO, value, "ManualOffsetX");
		}
	}

	public string ManualOffsetY
	{
		get
		{
			return GpZMNGBU3rG;
		}
		set
		{
			Set(ref GpZMNGBU3rG, value, "ManualOffsetY");
		}
	}

	public string ManualOffsetZ
	{
		get
		{
			return UduMNhrWbTu;
		}
		set
		{
			Set(ref UduMNhrWbTu, value, "ManualOffsetZ");
		}
	}

	public string ManualPurlinSpacing
	{
		get
		{
			return UXiMNwOxJ0Q;
		}
		set
		{
			Set(ref UXiMNwOxJ0Q, value, "ManualPurlinSpacing");
		}
	}

	public bool ManualSplitRafter
	{
		get
		{
			return mpRMNQPYfYs;
		}
		set
		{
			if (!Set(ref mpRMNQPYfYs, value, "ManualSplitRafter"))
			{
				return;
			}
			if (!value || sQNMN6OxfIc >= 2)
			{
				if (!value && sQNMN6OxfIc > 1)
				{
					ManualRafterSegments = 1;
				}
			}
			else
			{
				ManualRafterSegments = 2;
			}
		}
	}

	public int ManualRafterSegments
	{
		get
		{
			return sQNMN6OxfIc;
		}
		set
		{
			int num = Math.Max(1, Math.Min(3, value));
			if (Set(ref sQNMN6OxfIc, num, "ManualRafterSegments"))
			{
				bool flag = num >= 2;
				if (mpRMNQPYfYs != flag)
				{
					mpRMNQPYfYs = flag;
					Dc1Mif1UTfq("ManualSplitRafter");
				}
			}
		}
	}

	public string ManualSpliceRatioPercent
	{
		get
		{
			return AqcMNruIerl;
		}
		set
		{
			Set(ref AqcMNruIerl, value, "ManualSpliceRatioPercent");
		}
	}

	public string ManualHApex
	{
		get
		{
			return YHTMNX9YXoJ;
		}
		set
		{
			Set(ref YHTMNX9YXoJ, value, "ManualHApex");
		}
	}

	public CodeDisplayItem? SelectedManualRafterStyle
	{
		get
		{
			return fpHMN0LoRuV;
		}
		set
		{
			Set(ref fpHMN0LoRuV, value, "SelectedManualRafterStyle");
		}
	}

	public string CoordInputText
	{
		get
		{
			return rd9MN29ZEKX;
		}
		set
		{
			Set(ref rd9MN29ZEKX, value, "CoordInputText");
		}
	}

	public string ConstructionOffsetMm
	{
		get
		{
			return N9uMNfM2sMM;
		}
		set
		{
			Set(ref N9uMNfM2sMM, value, "ConstructionOffsetMm");
		}
	}

	public double ParsedConstructionOffsetMm => NwjMCWmaH5Z(N9uMNfM2sMM, "Offset đường tham chiếu");

	public CodeDisplayItem? SelectedManualConnectionOption
	{
		get
		{
			return KSVMNImFZ4R;
		}
		set
		{
			Set(ref KSVMNImFZ4R, value, "SelectedManualConnectionOption");
		}
	}

	public IReadOnlyList<CodeDisplayItem> BoltSymbolStyleOptions
	{
		[CompilerGenerated]
		get
		{
			return GkBMcCB3ZbE;
		}
		[CompilerGenerated]
		private set
		{
			GkBMcCB3ZbE = value;
		}
	}

	public IReadOnlyList<CodeDisplayItem> DimTickStyleOptions
	{
		[CompilerGenerated]
		get
		{
			return z9oMci4BsiT;
		}
		[CompilerGenerated]
		private set
		{
			z9oMci4BsiT = value;
		}
	}

	public IReadOnlyList<CodeDisplayItem> TagFrameStyleOptions
	{
		[CompilerGenerated]
		get
		{
			return OMsMcewDM0N;
		}
		[CompilerGenerated]
		private set
		{
			OMsMcewDM0N = value;
		}
	}

	public string DrawingCategoryFilter
	{
		get
		{
			return K3IMNui1kYQ;
		}
		set
		{
			string value2 = (string.IsNullOrWhiteSpace(value) ? "ALL" : value.Trim().ToUpperInvariant());
			if (Set(ref K3IMNui1kYQ, value2, "DrawingCategoryFilter"))
			{
				Dc1Mif1UTfq("IsSheetFilterAll");
				Dc1Mif1UTfq("IsSheetFilterGA");
				Dc1Mif1UTfq("IsSheetFilterAsm");
				Dc1Mif1UTfq("IsSheetFilterSp");
				AreMCmWtEyk();
			}
		}
	}

	public bool IsSheetFilterAll
	{
		get
		{
			return K3IMNui1kYQ == "ALL";
		}
		set
		{
			if (value)
			{
				DrawingCategoryFilter = "ALL";
			}
		}
	}

	public bool IsSheetFilterGA
	{
		get
		{
			return K3IMNui1kYQ == "G";
		}
		set
		{
			if (value)
			{
				DrawingCategoryFilter = "G";
			}
		}
	}

	public bool IsSheetFilterAsm
	{
		get
		{
			return K3IMNui1kYQ == "A";
		}
		set
		{
			if (value)
			{
				DrawingCategoryFilter = "A";
			}
		}
	}

	public bool IsSheetFilterSp
	{
		get
		{
			return K3IMNui1kYQ == "W";
		}
		set
		{
			if (value)
			{
				DrawingCategoryFilter = "W";
			}
		}
	}

	public string DrawingSearchText
	{
		get
		{
			return tCwMN1w633U;
		}
		set
		{
			if (Set(ref tCwMN1w633U, value, "DrawingSearchText"))
			{
				AreMCmWtEyk();
			}
		}
	}

	public string SelectedSheetStatusSummary
	{
		get
		{
			if (YxWMjtOKuee == null)
			{
				return "Chưa chọn bản vẽ";
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} {1} · Mark: {2} · SL: {3} · TL {4} · [{5}]", YxWMjtOKuee.CategoryBadge, YxWMjtOKuee.SheetNumber, YxWMjtOKuee.Mark, YxWMjtOKuee.Quantity, YxWMjtOKuee.ScaleText, YxWMjtOKuee.StatusLabel);
		}
	}

	public string Active2DTool
	{
		get
		{
			return u8qMN7iiHNu;
		}
		set
		{
			string value2 = (string.IsNullOrWhiteSpace(value) ? "select" : value.Trim().ToLowerInvariant());
			if (Set(ref u8qMN7iiHNu, value2, "Active2DTool"))
			{
				Dc1Mif1UTfq("Is2DToolSelect");
				Dc1Mif1UTfq("Is2DToolDimH");
				Dc1Mif1UTfq("Is2DToolDimV");
				Dc1Mif1UTfq("Is2DToolDimA");
				Dc1Mif1UTfq("Is2DToolTagPart");
				Dc1Mif1UTfq("Is2DToolTagWeld");
				Dc1Mif1UTfq("Is2DToolSection");
				Dc1Mif1UTfq("Is2DToolDetail");
				Dc1Mif1UTfq("Is2DToolLevel");
				Dc1Mif1UTfq("Is2DToolText");
				Dc1Mif1UTfq("Is2DToolDelete");
			}
		}
	}

	public bool Is2DToolSelect => u8qMN7iiHNu == "select";

	public bool Is2DToolDimH => u8qMN7iiHNu == "dimh";

	public bool Is2DToolDimV => u8qMN7iiHNu == "dimv";

	public bool Is2DToolDimA => u8qMN7iiHNu == "dima";

	public bool Is2DToolTagPart => u8qMN7iiHNu == "tagpart";

	public bool Is2DToolTagWeld => u8qMN7iiHNu == "tagweld";

	public bool Is2DToolSection => u8qMN7iiHNu == "section";

	public bool Is2DToolDetail => u8qMN7iiHNu == "detail";

	public bool Is2DToolLevel => u8qMN7iiHNu == "level";

	public bool Is2DToolText => u8qMN7iiHNu == "text";

	public bool Is2DToolDelete => u8qMN7iiHNu == "delete";

	public bool Show2DLayerVisible
	{
		get
		{
			return rFdMNO4d0Uy;
		}
		set
		{
			if (Set(ref rFdMNO4d0Uy, value, "Show2DLayerVisible"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public bool Show2DLayerHidden
	{
		get
		{
			return S8VMNqHKcay;
		}
		set
		{
			if (Set(ref S8VMNqHKcay, value, "Show2DLayerHidden"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public bool Show2DLayerCenter
	{
		get
		{
			return tk2MNgoL0QI;
		}
		set
		{
			if (Set(ref tk2MNgoL0QI, value, "Show2DLayerCenter"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public bool Show2DLayerDims
	{
		get
		{
			return ElOMNa1lcTV;
		}
		set
		{
			if (Set(ref ElOMNa1lcTV, value, "Show2DLayerDims"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public bool Show2DLayerTags
	{
		get
		{
			return FevMNK9VRBq;
		}
		set
		{
			if (Set(ref FevMNK9VRBq, value, "Show2DLayerTags"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public bool Show2DLayerHoles
	{
		get
		{
			return CunMNEZCWJe;
		}
		set
		{
			if (Set(ref CunMNEZCWJe, value, "Show2DLayerHoles"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public bool Show2DViewFrames
	{
		get
		{
			return N5nMN45dA7e;
		}
		set
		{
			if (Set(ref N5nMN45dA7e, value, "Show2DViewFrames"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public string BoltSymbolStyle2D
	{
		get
		{
			return rU6MNoKrgDG;
		}
		set
		{
			if (Set(ref rU6MNoKrgDG, value, "BoltSymbolStyle2D"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public double HoleCrossOvershoot2D
	{
		get
		{
			return aZqMNkfrXg7;
		}
		set
		{
			if (Set(ref aZqMNkfrXg7, Math.Max(1.0, Math.Min(2.5, value)), "HoleCrossOvershoot2D"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public string DimTickStyle2D
	{
		get
		{
			return DWWMNA8T2HI;
		}
		set
		{
			if (Set(ref DWWMNA8T2HI, value, "DimTickStyle2D"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public string TagFrameStyle2D
	{
		get
		{
			return kuoMNF4cfmG;
		}
		set
		{
			if (Set(ref kuoMNF4cfmG, value, "TagFrameStyle2D"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public double TextScaleFactor2D
	{
		get
		{
			return Dn8MNY5o0yk;
		}
		set
		{
			if (Set(ref Dn8MNY5o0yk, Math.Max(0.7, Math.Min(1.6, value)), "TextScaleFactor2D"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public CodeDisplayItem? SelectedBoltSymbolOption
	{
		get
		{
			return exPMcHmBspZ;
		}
		set
		{
			if (Set(ref exPMcHmBspZ, value, "SelectedBoltSymbolOption") && value != null)
			{
				BoltSymbolStyle2D = value.Code;
			}
		}
	}

	public CodeDisplayItem? SelectedDimTickOption
	{
		get
		{
			return FGOMcU0nAlB;
		}
		set
		{
			if (Set(ref FGOMcU0nAlB, value, "SelectedDimTickOption") && value != null)
			{
				DimTickStyle2D = value.Code;
			}
		}
	}

	public CodeDisplayItem? SelectedTagFrameOption
	{
		get
		{
			return jXtMcLxBA1d;
		}
		set
		{
			if (Set(ref jXtMcLxBA1d, value, "SelectedTagFrameOption") && value != null)
			{
				TagFrameStyle2D = value.Code;
			}
		}
	}

	public bool Snap2DEnd
	{
		get
		{
			return rITMNdEdtmq;
		}
		set
		{
			if (Set(ref rITMNdEdtmq, value, "Snap2DEnd"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public bool Snap2DMid
	{
		get
		{
			return WlTMNpU0Saq;
		}
		set
		{
			if (Set(ref WlTMNpU0Saq, value, "Snap2DMid"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public bool Snap2DCenter
	{
		get
		{
			return dMvMNtZikVZ;
		}
		set
		{
			if (Set(ref dMvMNtZikVZ, value, "Snap2DCenter"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public bool Snap2DGrid
	{
		get
		{
			return r2nMNzfjdjf;
		}
		set
		{
			if (Set(ref r2nMNzfjdjf, value, "Snap2DGrid"))
			{
				Host?.WARhhl2vhMp();
			}
		}
	}

	public bool HasSelected2DAnnotation
	{
		get
		{
			return esiMcsv3PDk;
		}
		set
		{
			Set(ref esiMcsv3PDk, value, "HasSelected2DAnnotation");
		}
	}

	public string Selected2DAnnotationSummary
	{
		get
		{
			return kZZMcV6ZAK0;
		}
		set
		{
			Set(ref kZZMcV6ZAK0, value, "Selected2DAnnotationSummary");
		}
	}

	public string Selected2DAnnotationText
	{
		get
		{
			return EWZMcnlgj5s;
		}
		set
		{
			Set(ref EWZMcnlgj5s, value, "Selected2DAnnotationText");
		}
	}

	public List<string> ConnectionCategories
	{
		[CompilerGenerated]
		get
		{
			return eEnMcxKgB6T;
		}
		[CompilerGenerated]
		private set
		{
			eEnMcxKgB6T = value;
		}
	}

	public ObservableCollection<ConnectionSample> FilteredConnections
	{
		[CompilerGenerated]
		get
		{
			return dxLMcm0DIgj;
		}
	}

	public string SelectedConnectionCategory
	{
		get
		{
			return gN6MclTa5iy;
		}
		set
		{
			if (Set(ref gN6MclTa5iy, value, "SelectedConnectionCategory"))
			{
				HtwMCNRVwJc();
			}
		}
	}

	public string ConnectionSearchText
	{
		get
		{
			return PIgMcMfsZ4D;
		}
		set
		{
			if (Set(ref PIgMcMfsZ4D, value, "ConnectionSearchText"))
			{
				HtwMCNRVwJc();
			}
		}
	}

	public ConnectionSample? SelectedConnectionSample
	{
		get
		{
			return ABTMc9viGWe;
		}
		set
		{
			Set(ref ABTMc9viGWe, value, "SelectedConnectionSample");
		}
	}

	public IHtSteelWorkspaceHost? Host
	{
		[CompilerGenerated]
		get
		{
			return wrQMcjQ6hin;
		}
		[CompilerGenerated]
		set
		{
			wrQMcjQ6hin = value;
		}
	}

	public ObservableCollection<PartListItem> PartRows
	{
		[CompilerGenerated]
		get
		{
			return lmnMcNu4jWv;
		}
	}

	public string ViewName
	{
		get
		{
			return UyYMccaby4T;
		}
		set
		{
			if (Set(ref UyYMccaby4T, value, "ViewName"))
			{
				Dc1Mif1UTfq("IsViewIso");
				Dc1Mif1UTfq("IsViewTop");
				Dc1Mif1UTfq("IsViewFront");
				Dc1Mif1UTfq("IsViewSide");
			}
		}
	}

	public bool IsViewIso
	{
		get
		{
			return UyYMccaby4T == "Phối cảnh 3D";
		}
		set
		{
			if (value)
			{
				Host?.n1IhG5Joncu("iso");
			}
		}
	}

	public bool IsViewTop
	{
		get
		{
			return UyYMccaby4T == "Mặt bằng";
		}
		set
		{
			if (value)
			{
				Host?.n1IhG5Joncu("top");
			}
		}
	}

	public bool IsViewFront
	{
		get
		{
			return UyYMccaby4T == "Mặt đứng trước";
		}
		set
		{
			if (value)
			{
				Host?.n1IhG5Joncu("front");
			}
		}
	}

	public bool IsViewSide
	{
		get
		{
			return UyYMccaby4T == "Mặt bên phải";
		}
		set
		{
			if (value)
			{
				Host?.n1IhG5Joncu("side");
			}
		}
	}

	public bool SnapEnd
	{
		get
		{
			return gVKMcTjfO1q;
		}
		set
		{
			Set(ref gVKMcTjfO1q, value, "SnapEnd");
		}
	}

	public bool SnapMid
	{
		get
		{
			return V0FMc3ybsWt;
		}
		set
		{
			Set(ref V0FMc3ybsWt, value, "SnapMid");
		}
	}

	public bool SnapGrid
	{
		get
		{
			return L4FMcZNAe7R;
		}
		set
		{
			Set(ref L4FMcZNAe7R, value, "SnapGrid");
		}
	}

	public bool SnapIntersection
	{
		get
		{
			return f1lMcRSTAhH;
		}
		set
		{
			Set(ref f1lMcRSTAhH, value, "SnapIntersection");
		}
	}

	public bool SnapPerpendicular
	{
		get
		{
			return BD0McJZ3Hjd;
		}
		set
		{
			Set(ref BD0McJZ3Hjd, value, "SnapPerpendicular");
		}
	}

	public bool SnapNearest
	{
		get
		{
			return ejLMcDufmBA;
		}
		set
		{
			Set(ref ejLMcDufmBA, value, "SnapNearest");
		}
	}

	public bool SnapCenter
	{
		get
		{
			return epkMcbPWIWk;
		}
		set
		{
			Set(ref epkMcbPWIWk, value, "SnapCenter");
		}
	}

	public bool OrthoMode
	{
		get
		{
			return qxrMcvrGHZj;
		}
		set
		{
			Set(ref qxrMcvrGHZj, value, "OrthoMode");
		}
	}

	public bool ShowPartList
	{
		get
		{
			return DwbMcPgmOlZ;
		}
		set
		{
			Set(ref DwbMcPgmOlZ, value, "ShowPartList");
		}
	}

	public string SelectionMode
	{
		get
		{
			return LhwMcB9L2mX;
		}
		set
		{
			string text = (string.IsNullOrWhiteSpace(value) ? "component" : value.Trim().ToLowerInvariant());
			if (Set(ref LhwMcB9L2mX, text, "SelectionMode"))
			{
				Dc1Mif1UTfq("IsSelectSingle");
				Dc1Mif1UTfq("IsSelectComponent");
				Dc1Mif1UTfq("IsSelectAssembly");
				Dc1Mif1UTfq("IsSelectFrame");
				StatusText = text switch
				{
					"frame" => "Chế độ chọn Tekla: KHUNG TRỤC (Select Frame by Axis) · Click chọn toàn bộ Khung ngang theo trục Y (Cột + Kèo + Liên kết).", 
					"single" => "Chế độ chọn Tekla: ĐƠN (Select Single Objects) · Click chọn từng thanh / bản mã / đường hàn / bu lông riêng lẻ.", 
					"assembly" => "Chế độ chọn Tekla: TỔ HỢP HÀN (Select Assemblies) · Click chọn nguyên cụm Cột / Kèo kèm bản mã, sườn, con bọ & đường hàn xưởng.", 
					_ => "Chế độ chọn Tekla: LIÊN KẾT (Select Components) · Click chọn nguyên cụm Component liên kết hoặc cấu kiện chính.", 
				};
			}
		}
	}

	public bool IsSelectSingle
	{
		get
		{
			return LhwMcB9L2mX == "single";
		}
		set
		{
			if (value)
			{
				SelectionMode = "single";
			}
		}
	}

	public bool IsSelectComponent
	{
		get
		{
			return LhwMcB9L2mX == "component";
		}
		set
		{
			if (value)
			{
				SelectionMode = "component";
			}
		}
	}

	public bool IsSelectAssembly
	{
		get
		{
			return LhwMcB9L2mX == "assembly";
		}
		set
		{
			if (value)
			{
				SelectionMode = "assembly";
			}
		}
	}

	public bool IsSelectFrame
	{
		get
		{
			return LhwMcB9L2mX == "frame";
		}
		set
		{
			if (value)
			{
				SelectionMode = "frame";
			}
		}
	}

	public string SelectionText
	{
		get
		{
			if (g0hMmTPaRrn.Count != 0)
			{
				return g0hMmTPaRrn.Count + " đã chọn";
			}
			return "Chưa chọn";
		}
	}

	public ICommand RedoCommand
	{
		[CompilerGenerated]
		get
		{
			return ssKMcGwmj8y;
		}
	}

	public ICommand DeleteCommand
	{
		[CompilerGenerated]
		get
		{
			return mhsMchTPgpI;
		}
	}

	public ICommand ApplyPropertiesCommand
	{
		[CompilerGenerated]
		get
		{
			return qRPMcwVAsBl;
		}
	}

	public ICommand ResetPropertiesCommand
	{
		[CompilerGenerated]
		get
		{
			return YdvMcQbiULn;
		}
	}

	public ICommand ApplyComponentCommand
	{
		[CompilerGenerated]
		get
		{
			return RD5Mc6pexfG;
		}
	}

	public ICommand MatchComponentCommand
	{
		[CompilerGenerated]
		get
		{
			return pqYMcrs98Pe;
		}
	}

	public ICommand SyncComponentAllCommand
	{
		[CompilerGenerated]
		get
		{
			return tZRMcXB0M6W;
		}
	}

	public ICommand DeleteComponentCommand
	{
		[CompilerGenerated]
		get
		{
			return PM3Mc0BwPt5;
		}
	}

	public ICommand SelectionModeCommand
	{
		[CompilerGenerated]
		get
		{
			return NwsMc2j8Nki;
		}
	}

	public ICommand AddCompStiffenerCommand
	{
		[CompilerGenerated]
		get
		{
			return aQFMcf0Y4cF;
		}
	}

	public ICommand AddCompPlateCommand
	{
		[CompilerGenerated]
		get
		{
			return P07McIZL39v;
		}
	}

	public ICommand AddCompBoltRowCommand
	{
		[CompilerGenerated]
		get
		{
			return fTUMcyUKdvv;
		}
	}

	public ICommand ResetCompExtrasCommand
	{
		[CompilerGenerated]
		get
		{
			return cnYMcSXvPmR;
		}
	}

	public ICommand MoveNumericCommand
	{
		[CompilerGenerated]
		get
		{
			return fk8McWgiDt9;
		}
	}

	public ICommand CopyNumericCommand
	{
		[CompilerGenerated]
		get
		{
			return jeYMc8yehXO;
		}
	}

	public HtConnectionComponent? SelectedComponent => vJ1Mc5omvME;

	public bool HasSelectedComponent => vJ1Mc5omvME != null;

	public string SelectedComponentTitle
	{
		get
		{
			HtConnectionComponent? htConnectionComponent = vJ1Mc5omvME;
			object obj;
			if (htConnectionComponent == null)
			{
				obj = null;
			}
			else
			{
				obj = htConnectionComponent.Name;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public string SelectedComponentCode
	{
		get
		{
			HtConnectionComponent? htConnectionComponent = vJ1Mc5omvME;
			object obj;
			if (htConnectionComponent != null)
			{
				obj = htConnectionComponent.ComponentCode;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}
	}

	public ObservableCollection<CodeDisplayItem> CompVariantOptions => t3rMc1AwQeW;

	public CodeDisplayItem? SelectedCompVariant
	{
		get
		{
			return CctMc7cpUNY;
		}
		set
		{
			if (Set(ref CctMc7cpUNY, value, "SelectedCompVariant") && !ypCMcuDGGSc && value != null && vJ1Mc5omvME != null)
			{
				vJ1Mc5omvME.Variant = value.Code;
				fExMCJgbJUv(bool_83: false);
			}
		}
	}

	public string SelectedComponentInputs
	{
		get
		{
			if (vJ1Mc5omvME == null)
			{
				return "-";
			}
			HtPart htPart = Model.Parts.FirstOrDefault((HtPart htPart_0) => htPart_0.Id == vJ1Mc5omvME.PrimaryPartId);
			HtPart htPart2 = (string.IsNullOrEmpty(vJ1Mc5omvME.SecondaryPartId) ? null : Model.Parts.FirstOrDefault((HtPart htPart_0) => htPart_0.Id == vJ1Mc5omvME.SecondaryPartId));
			string text;
			if (htPart == null)
			{
				text = "Chưa gán";
				goto IL_0067;
			}
			string mark = htPart.Mark;
			HtISection? section = htPart.Section;
			object obj;
			if (section == null)
			{
				obj = null;
			}
			else
			{
				obj = section.Name;
				if (obj != null)
				{
					goto IL_00d0;
				}
			}
			obj = "-";
			goto IL_00d0;
			IL_00d0:
			text = mark + " [" + (string?)obj + "]";
			goto IL_0067;
			IL_0067:
			string text2 = text;
			string mark2;
			object obj2;
			if (htPart2 != null)
			{
				mark2 = htPart2.Mark;
				HtISection? section2 = htPart2.Section;
				if (section2 == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = section2.Name;
					if (obj2 != null)
					{
						goto IL_008f;
					}
				}
				obj2 = "-";
				goto IL_008f;
			}
			return "Chính: " + text2;
			IL_008f:
			string text3 = mark2 + " [" + (string?)obj2 + "]";
			return "Chính: " + text2 + "\nPhụ:   " + text3;
		}
	}

	public string CompEndPlateThk
	{
		get
		{
			return BnLMcOhTsOS;
		}
		set
		{
			Set(ref BnLMcOhTsOS, value, "CompEndPlateThk");
		}
	}

	public string CompEndPlateWid
	{
		get
		{
			return wWjMcqDp4BS;
		}
		set
		{
			Set(ref wWjMcqDp4BS, value, "CompEndPlateWid");
		}
	}

	public string CompStiffenerThk
	{
		get
		{
			return naZMcgtUfdg;
		}
		set
		{
			Set(ref naZMcgtUfdg, value, "CompStiffenerThk");
		}
	}

	public string CompStiffenerWid
	{
		get
		{
			return rC3McaGOhF4;
		}
		set
		{
			Set(ref rC3McaGOhF4, value, "CompStiffenerWid");
		}
	}

	public string CompChamferOuter
	{
		get
		{
			return DHCMcK2YEvO;
		}
		set
		{
			Set(ref DHCMcK2YEvO, value, "CompChamferOuter");
		}
	}

	public string CompChamferInner
	{
		get
		{
			return vdGMcEgFkD8;
		}
		set
		{
			Set(ref vdGMcEgFkD8, value, "CompChamferInner");
		}
	}

	public string CompBoltDia
	{
		get
		{
			return M02Mc4t3XWf;
		}
		set
		{
			Set(ref M02Mc4t3XWf, value, "CompBoltDia");
		}
	}

	public string CompBoltRows
	{
		get
		{
			return b2QMcoke7Jf;
		}
		set
		{
			Set(ref b2QMcoke7Jf, value, "CompBoltRows");
		}
	}

	public string CompBoltCols
	{
		get
		{
			return mpHMckwc8Sk;
		}
		set
		{
			Set(ref mpHMckwc8Sk, value, "CompBoltCols");
		}
	}

	public string CompBoltPitch
	{
		get
		{
			return I2nMcADeBYQ;
		}
		set
		{
			Set(ref I2nMcADeBYQ, value, "CompBoltPitch");
		}
	}

	public string CompBoltGauge
	{
		get
		{
			return DlXMcFHf3P1;
		}
		set
		{
			Set(ref DlXMcFHf3P1, value, "CompBoltGauge");
		}
	}

	public string CompBoltGrade
	{
		get
		{
			return UhYMcYwvRQS;
		}
		set
		{
			Set(ref UhYMcYwvRQS, value, "CompBoltGrade");
		}
	}

	public string CompExtensionMm
	{
		get
		{
			return vrcMcd7vaKZ;
		}
		set
		{
			Set(ref vrcMcd7vaKZ, value, "CompExtensionMm");
		}
	}

	public string CompTopExtMm
	{
		get
		{
			return TF9McpRnahu;
		}
		set
		{
			Set(ref TF9McpRnahu, value, "CompTopExtMm");
		}
	}

	public bool CompIncludeCap
	{
		get
		{
			return AyeMctL9IXq;
		}
		set
		{
			Set(ref AyeMctL9IXq, value, "CompIncludeCap");
		}
	}

	public bool CompIncludeHaunch
	{
		get
		{
			return x6fMczl4d7y;
		}
		set
		{
			Set(ref x6fMczl4d7y, value, "CompIncludeHaunch");
		}
	}

	public bool CompIncludeTransStiff
	{
		get
		{
			return sZxMTVV1ktR;
		}
		set
		{
			Set(ref sZxMTVV1ktR, value, "CompIncludeTransStiff");
		}
	}

	public bool CompIncludeDiagStiff
	{
		get
		{
			return fTKMTnES5VM;
		}
		set
		{
			Set(ref fTKMTnES5VM, value, "CompIncludeDiagStiff");
		}
	}

	public bool CompIncludeWebStiff
	{
		get
		{
			return OlgMTs3I6mk;
		}
		set
		{
			Set(ref OlgMTs3I6mk, value, "CompIncludeWebStiff");
		}
	}

	public bool CompIncludeWelds
	{
		get
		{
			return UohMTHr87SV;
		}
		set
		{
			Set(ref UohMTHr87SV, value, "CompIncludeWelds");
		}
	}

	public string CompWeldSize
	{
		get
		{
			return ltpMTUx5ayG;
		}
		set
		{
			Set(ref ltpMTUx5ayG, value, "CompWeldSize");
		}
	}

	public string CompExtraSummary
	{
		get
		{
			if (l2uMTLB5daD != 0 || KRNMTC0BVqq != 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "+{0} cặp sườn · +{1} bản mã phụ", l2uMTLB5daD, KRNMTC0BVqq);
			}
			return "Chưa thêm bản mã / sườn phụ";
		}
	}

	public IReadOnlyList<string> BoltGrades
	{
		[CompilerGenerated]
		get
		{
			return kQmMTiuOn8N;
		}
	}

	public bool CanUndo => iVLMTlKSSlr.CanUndo;

	public bool CanRedo => iVLMTlKSSlr.CanRedo;

	public string UndoTip
	{
		get
		{
			if (iVLMTlKSSlr.CanUndo)
			{
				return "Hoàn tác: " + iVLMTlKSSlr.UndoLabel + " (Ctrl+Z)";
			}
			return "Không có gì để hoàn tác";
		}
	}

	public string RedoTip
	{
		get
		{
			if (!iVLMTlKSSlr.CanRedo)
			{
				return "Không có gì để làm lại";
			}
			return "Làm lại: " + iVLMTlKSSlr.RedoLabel + " (Ctrl+Y)";
		}
	}

	public string DetachedCountText => Model.DetachedPartIds.Count.ToString(CultureInfo.InvariantCulture);

	public string DetachedText
	{
		get
		{
			if (Model.DetachedPartIds.Count != 0)
			{
				return Model.DetachedPartIds.Count + " part đã sửa tay · sinh lại không ghi đè";
			}
			return "Chưa có part sửa tay";
		}
	}

	public string EditMark
	{
		get
		{
			return ILWMTM1yYvS;
		}
		set
		{
			LA1MCc4FEKx(ref ILWMTM1yYvS, value, "EditMark");
		}
	}

	public string EditRole
	{
		get
		{
			return ix1MTZ2eVa7;
		}
		set
		{
			if (LA1MCc4FEKx(ref ix1MTZ2eVa7, value, "EditRole") && !LHCMTX9pn9v && g0hMmTPaRrn.Count > 0 && !string.IsNullOrWhiteSpace(value))
			{
				LDTMChs70BE();
			}
		}
	}

	public string EditMaterial
	{
		get
		{
			return aRQMT9wNNx0;
		}
		set
		{
			LA1MCc4FEKx(ref aRQMT9wNNx0, value, "EditMaterial");
		}
	}

	public string EditDepthStart
	{
		get
		{
			return XG7MTxmSxtH;
		}
		set
		{
			LA1MCc4FEKx(ref XG7MTxmSxtH, value, "EditDepthStart");
		}
	}

	public string EditDepthEnd
	{
		get
		{
			return SCyMTmWrwCv;
		}
		set
		{
			LA1MCc4FEKx(ref SCyMTmWrwCv, value, "EditDepthEnd");
		}
	}

	public string EditFlangeWidth
	{
		get
		{
			return RwvMTjOWnM6;
		}
		set
		{
			LA1MCc4FEKx(ref RwvMTjOWnM6, value, "EditFlangeWidth");
		}
	}

	public string EditWebThickness
	{
		get
		{
			return EelMTNGcpus;
		}
		set
		{
			LA1MCc4FEKx(ref EelMTNGcpus, value, "EditWebThickness");
		}
	}

	public string EditFlangeThickness
	{
		get
		{
			return yH9MTcsSnqW;
		}
		set
		{
			LA1MCc4FEKx(ref yH9MTcsSnqW, value, "EditFlangeThickness");
		}
	}

	public string EditRotation
	{
		get
		{
			return CGPMTTu48dG;
		}
		set
		{
			LA1MCc4FEKx(ref CGPMTTu48dG, value, "EditRotation");
		}
	}

	public string EditAnchor
	{
		get
		{
			return kQXMT3WM3yj;
		}
		set
		{
			if (LA1MCc4FEKx(ref kQXMT3WM3yj, value, "EditAnchor") && !LHCMTX9pn9v && g0hMmTPaRrn.Count > 0 && !string.IsNullOrWhiteSpace(value))
			{
				LDTMChs70BE();
			}
		}
	}

	public string EditStartX
	{
		get
		{
			return PSRMTPggrg0;
		}
		set
		{
			LA1MCc4FEKx(ref PSRMTPggrg0, value, "EditStartX");
		}
	}

	public string EditStartY
	{
		get
		{
			return z4yMTR0N5oK;
		}
		set
		{
			LA1MCc4FEKx(ref z4yMTR0N5oK, value, "EditStartY");
		}
	}

	public string EditStartZ
	{
		get
		{
			return jmpMTJnPoHu;
		}
		set
		{
			LA1MCc4FEKx(ref jmpMTJnPoHu, value, "EditStartZ");
		}
	}

	public string EditEndX
	{
		get
		{
			return EvTMTDmwvud;
		}
		set
		{
			LA1MCc4FEKx(ref EvTMTDmwvud, value, "EditEndX");
		}
	}

	public string EditEndY
	{
		get
		{
			return qSxMTbPoKRk;
		}
		set
		{
			LA1MCc4FEKx(ref qSxMTbPoKRk, value, "EditEndY");
		}
	}

	public string EditEndZ
	{
		get
		{
			return SqoMTvciH2T;
		}
		set
		{
			LA1MCc4FEKx(ref SqoMTvciH2T, value, "EditEndZ");
		}
	}

	public IReadOnlyList<string> AnchorOptions
	{
		[CompilerGenerated]
		get
		{
			return EQ5MT2AvHJu;
		}
	}

	public string MoveDx
	{
		get
		{
			return JGsMTBKVRUh;
		}
		set
		{
			Set(ref JGsMTBKVRUh, value, "MoveDx");
		}
	}

	public string MoveDy
	{
		get
		{
			return fFLMTG6HwpS;
		}
		set
		{
			Set(ref fFLMTG6HwpS, value, "MoveDy");
		}
	}

	public string MoveDz
	{
		get
		{
			return SFbMTh6Wgbp;
		}
		set
		{
			Set(ref SFbMTh6Wgbp, value, "MoveDz");
		}
	}

	public string ExtendStartMm
	{
		get
		{
			return fmxMTwDkAJX;
		}
		set
		{
			Set(ref fmxMTwDkAJX, value, "ExtendStartMm");
		}
	}

	public string ExtendEndMm
	{
		get
		{
			return OI0MTQJ4avQ;
		}
		set
		{
			Set(ref OI0MTQJ4avQ, value, "ExtendEndMm");
		}
	}

	public int CopyCount
	{
		get
		{
			return xF4MT6lwSGN;
		}
		set
		{
			Set(ref xF4MT6lwSGN, Math.Max(1, Math.Min(200, value)), "CopyCount");
		}
	}

	public SectionPreset? SelectedSectionPreset
	{
		get
		{
			return bM7MTrqEZtf;
		}
		set
		{
			if (Set(ref bM7MTrqEZtf, value, "SelectedSectionPreset") && !LHCMTX9pn9v && value != null)
			{
				MUeMT0Ao5NL.Add("SelectedSectionPreset");
				EditDepthStart = value.DepthStart.ToString("0.###", CultureInfo.InvariantCulture);
				EditDepthEnd = value.DepthEnd.ToString("0.###", CultureInfo.InvariantCulture);
				EditFlangeWidth = value.FlangeWidth.ToString("0.###", CultureInfo.InvariantCulture);
				EditWebThickness = value.WebThickness.ToString("0.###", CultureInfo.InvariantCulture);
				EditFlangeThickness = value.FlangeThickness.ToString("0.###", CultureInfo.InvariantCulture);
				if (g0hMmTPaRrn.Count > 0)
				{
					LDTMChs70BE();
				}
			}
		}
	}

	public ICommand SaveCommand
	{
		[CompilerGenerated]
		get
		{
			return XQGMTfe6yiN;
		}
	}

	public ICommand OpenCommand
	{
		[CompilerGenerated]
		get
		{
			return WYlMTID1FuK;
		}
	}

	public FramePresetChoice SelectedPreset
	{
		get
		{
			return (FramePresetChoice)FheMmVrnUn1;
		}
		set
		{
			Set(ref Unsafe.As<object, FramePresetChoice>(ref FheMmVrnUn1), value, "SelectedPreset");
		}
	}

	public CodeDisplayItem SelectedEaveVariant
	{
		get
		{
			return (CodeDisplayItem)cGZMmnZCkKF;
		}
		set
		{
			if (Set(ref Unsafe.As<object, CodeDisplayItem>(ref cGZMmnZCkKF), value, "SelectedEaveVariant") && value != null)
			{
				HtConnectionComponent htConnectionComponent = Model.Components.FirstOrDefault((HtConnectionComponent c) => string.Equals(c.Kind, "EaveMoment", StringComparison.OrdinalIgnoreCase) || string.Equals(c.ComponentCode, "PEB_EAVE_MOMENT", StringComparison.OrdinalIgnoreCase));
				if (htConnectionComponent != null && !string.Equals(htConnectionComponent.Variant, value.Code, StringComparison.Ordinal))
				{
					htConnectionComponent.Variant = value.Code;
					iVLMTlKSSlr.ldvMhkZjyqZ("Đổi kiểu liên kết nách sang " + value.DisplayName, Model);
					int num = SteelModelConnectionGenerator.MKkMQx8AAjG(Model, htConnectionComponent, bool_0: true);
					wJCMCubNP9D();
					rIZMi2D4pto(bool_83: false);
					StatusText = string.Format(CultureInfo.InvariantCulture, "Đã đổi phương án liên kết đỉnh cột & kèo mái sang [{0}] ({1} chi tiết 3D).", value.DisplayName, num);
				}
			}
		}
	}

	public double SpanMm
	{
		get
		{
			return R5DMmsvfaMg;
		}
		set
		{
			Set(ref R5DMmsvfaMg, value, "SpanMm");
		}
	}

	public double EaveHeightMm
	{
		get
		{
			return yyGMmH21u6n;
		}
		set
		{
			Set(ref yyGMmH21u6n, value, "EaveHeightMm");
		}
	}

	public double RoofPitchPercent
	{
		get
		{
			return eqnMmUIGytV;
		}
		set
		{
			Set(ref eqnMmUIGytV, value, "RoofPitchPercent");
		}
	}

	public double FrameSpacingMm
	{
		get
		{
			return apPMmLFeZ8S;
		}
		set
		{
			Set(ref apPMmLFeZ8S, value, "FrameSpacingMm");
		}
	}

	public int FrameCount
	{
		get
		{
			return Px2MmCkNRwR;
		}
		set
		{
			Set(ref Px2MmCkNRwR, value, "FrameCount");
		}
	}

	public bool IncludeSecondary
	{
		get
		{
			return yK1MmiVMNOo;
		}
		set
		{
			Set(ref yK1MmiVMNOo, value, "IncludeSecondary");
		}
	}

	public bool IncludeConnections
	{
		get
		{
			return HXBMmeru27E;
		}
		set
		{
			Set(ref HXBMmeru27E, value, "IncludeConnections");
		}
	}

	public bool IncludeCrane
	{
		get
		{
			return YBwMmlQSfdK;
		}
		set
		{
			Set(ref YBwMmlQSfdK, value, "IncludeCrane");
		}
	}

	public bool IncludeMezzanine
	{
		get
		{
			return GagMmMlIdYh;
		}
		set
		{
			Set(ref GagMmMlIdYh, value, "IncludeMezzanine");
		}
	}

	public bool IncludeLeanTo
	{
		get
		{
			return HkZMm954pDc;
		}
		set
		{
			Set(ref HkZMm954pDc, value, "IncludeLeanTo");
		}
	}

	public bool IncludeSkylight
	{
		get
		{
			return MwsMmxhWUvl;
		}
		set
		{
			Set(ref MwsMmxhWUvl, value, "IncludeSkylight");
		}
	}

	public bool ShowEdges
	{
		get
		{
			return forMmmU7D1B;
		}
		set
		{
			Set(ref forMmmU7D1B, value, "ShowEdges");
		}
	}

	public bool ShowGrids
	{
		get
		{
			return n9ZMmj3SFIj;
		}
		set
		{
			Set(ref n9ZMmj3SFIj, value, "ShowGrids");
		}
	}

	public bool ShowMarks
	{
		get
		{
			return LG9MTyMBgJ0;
		}
		set
		{
			Set(ref LG9MTyMBgJ0, value, "ShowMarks");
		}
	}

	public bool ShowComponentCones
	{
		get
		{
			return sfFMTSyLmdL;
		}
		set
		{
			Set(ref sfFMTSyLmdL, value, "ShowComponentCones");
		}
	}

	public string StatusText
	{
		get
		{
			return IL1MmNR3Udi;
		}
		set
		{
			Set(ref IL1MmNR3Udi, value, "StatusText");
		}
	}

	public string ErrorText
	{
		get
		{
			return FmGMmcLM8OP;
		}
		private set
		{
			if (Set(ref FmGMmcLM8OP, value, "ErrorText"))
			{
				Dc1Mif1UTfq("HasError");
			}
		}
	}

	public bool HasError => !string.IsNullOrEmpty(FmGMmcLM8OP);

	public string ModelTitle
	{
		get
		{
			if (string.IsNullOrEmpty(RUuMm3E7k0y))
			{
				return Model.Name;
			}
			return Path.GetFileName(RUuMm3E7k0y);
		}
	}

	public string PartCountText => Model.Parts.Count.ToString(CultureInfo.InvariantCulture);

	public string AssemblyCountText => Model.Assemblies.Count.ToString(CultureInfo.InvariantCulture);

	public string TotalWeightText => (Model.Parts.Sum((HtPart p) => p.WeightKg) / 1000.0).ToString("0.00", CultureInfo.InvariantCulture);

	public bool HasSelection => g0hMmTPaRrn.Count > 0;

	public string SelectedRoleDisplay
	{
		get
		{
			if (g0hMmTPaRrn.Count != 0)
			{
				return PartRoleDisplay.Display(SelectedRole);
			}
			return string.Empty;
		}
	}

	public Brush SelectedRoleBrush
	{
		get
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(HtSteelViewport3D.f66MbUKDRqN(SelectedRole));
			((Freezable)solidColorBrush).Freeze();
			return solidColorBrush;
		}
	}

	public string EdgeInfo
	{
		get
		{
			return U1kMTWKTn3h;
		}
		set
		{
			Set(ref U1kMTWKTn3h, value, "EdgeInfo");
		}
	}

	public string ModelStats => string.Format(CultureInfo.InvariantCulture, "{0} part · {1} assembly · {2:N0} kg", Model.Parts.Count, Model.Assemblies.Count, Model.Parts.Sum((HtPart p) => p.WeightKg));

	public string SelectedTitle
	{
		get
		{
			if (g0hMmTPaRrn.Count == 0)
			{
				return "Chưa chọn cấu kiện";
			}
			if (g0hMmTPaRrn.Count > 1)
			{
				List<string> gc7JqIQbi1D = (from p in SelectedParts
					select p.AssemblyId into a
					where !string.IsNullOrEmpty(a) && a != "SITE:BOLTS"
					select a).Distinct().ToList();
				if (gc7JqIQbi1D.Count == 1)
				{
					HtAssembly htAssembly = Model.Assemblies.FirstOrDefault((HtAssembly a) => a.Id == gc7JqIQbi1D[0]);
					if (htAssembly != null)
					{
						return string.Format(CultureInfo.InvariantCulture, "Tổ hợp {0} ({1} chi tiết)", htAssembly.Mark, g0hMmTPaRrn.Count);
					}
				}
				return g0hMmTPaRrn.Count + " cấu kiện";
			}
			HtPart? selectedPart = SelectedPart;
			object obj;
			if (selectedPart == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedPart.Mark;
				if (obj != null)
				{
					goto IL_0125;
				}
			}
			obj = "-";
			goto IL_0125;
			IL_0125:
			return (string)obj;
		}
	}

	public string SelectedRole => Single((HtPart p) => p.Role);

	public string SelectedProfile => Single((HtPart p) =>
	{
		HtISection? section = p.Section;
		object obj;
		if (section != null)
		{
			obj = section.Name;
			if (obj != null)
			{
				goto IL_001c;
			}
		}
		else
		{
			obj = null;
		}
		obj = "-";
		goto IL_001c;
		IL_001c:
		return (string)obj;
	});

	public string SelectedMaterial => Single((HtPart p) =>
	{
		HtISection? section = p.Section;
		object obj;
		if (section != null)
		{
			obj = section.Material;
			if (obj != null)
			{
				goto IL_001e;
			}
		}
		else
		{
			obj = null;
		}
		obj = "-";
		goto IL_001e;
		IL_001e:
		return (string)obj;
	});

	public string SelectedLength => Single((HtPart p) => p.LengthMm.ToString("N0", CultureInfo.InvariantCulture) + " mm");

	public string SelectedId => Single((HtPart p) => p.Id);

	public string SelectedAssembly => Single((HtPart p) => p.AssemblyId);

	public string SelectedPoints => Single((HtPart p) => "(" + p.Start?.ToString() + ") → (" + p.End?.ToString() + ")");

	public string SelectedWeight
	{
		get
		{
			if (g0hMmTPaRrn.Count != 0)
			{
				return SelectedParts.Sum((HtPart p) => p.WeightKg).ToString("N1", CultureInfo.InvariantCulture) + " kg";
			}
			return "-";
		}
	}

	private IEnumerable<HtPart> SelectedParts => Model.Parts.Where((HtPart htPart_0) => g0hMmTPaRrn.Contains(htPart_0.Id));

	private HtPart? SelectedPart
	{
		get
		{
			if (g0hMmTPaRrn.Count == 1)
			{
				return Model.Parts.FirstOrDefault((HtPart htPart_0) => htPart_0.Id == g0hMmTPaRrn.First());
			}
			return null;
		}
	}

	public IReadOnlyCollection<string> Selection => g0hMmTPaRrn;

	public ObservableCollection<CodeDisplayItem> FamilyRoleOptions
	{
		[CompilerGenerated]
		get
		{
			return lCTM3V4ymTm;
		}
	}

	public ObservableCollection<SectionPreset> FamilySections
	{
		[CompilerGenerated]
		get
		{
			return WdOM3n7wiJN;
		}
	}

	public ObservableCollection<string> GridXNames
	{
		[CompilerGenerated]
		get
		{
			return Fd2M3sq0Mst;
		}
	}

	public ObservableCollection<string> GridYNames
	{
		[CompilerGenerated]
		get
		{
			return LCPM3HNQkuo;
		}
	}

	public ObservableCollection<LevelOption> LevelOptions
	{
		[CompilerGenerated]
		get
		{
			return cCQM3U6oqpj;
		}
	}

	public IReadOnlyList<CodeDisplayItem> SectionKindOptions
	{
		[CompilerGenerated]
		get
		{
			return IUQM3LrqkLJ;
		}
	}

	public IReadOnlyList<string> RotationPresets
	{
		[CompilerGenerated]
		get
		{
			return U9qM3CWVE2U;
		}
	}

	public ICommand SetManualFamilyCommand
	{
		[CompilerGenerated]
		get
		{
			return MBWM3iyqNJe;
		}
		[CompilerGenerated]
		private set
		{
			MBWM3iyqNJe = value;
		}
	}

	public ICommand PlaceColumnAtGridCommand
	{
		[CompilerGenerated]
		get
		{
			return tmuM3eawd0Y;
		}
		[CompilerGenerated]
		private set
		{
			tmuM3eawd0Y = value;
		}
	}

	public ICommand SaveUserSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return rNWM3lbSOr4;
		}
		[CompilerGenerated]
		private set
		{
			rNWM3lbSOr4 = value;
		}
	}

	public ICommand DeleteUserSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return uwpM3M9nWJZ;
		}
		[CompilerGenerated]
		private set
		{
			uwpM3M9nWJZ = value;
		}
	}

	public ICommand SetRotationPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return cO6M39jfP07;
		}
		[CompilerGenerated]
		private set
		{
			cO6M39jfP07 = value;
		}
	}

	public ICommand SetColumnRefCommand
	{
		[CompilerGenerated]
		get
		{
			return dCGM3xEO5IW;
		}
		[CompilerGenerated]
		private set
		{
			dCGM3xEO5IW = value;
		}
	}

	public ICommand ResetSectionNameCommand
	{
		[CompilerGenerated]
		get
		{
			return NFtM3mwr7ac;
		}
		[CompilerGenerated]
		private set
		{
			NFtM3mwr7ac = value;
		}
	}

	public string ManualFamily
	{
		get
		{
			return PXyMT74qJIK;
		}
		set
		{
			string value2 = (string.IsNullOrWhiteSpace(value) ? "column" : value.Trim().ToLowerInvariant());
			if (Set(ref PXyMT74qJIK, value2, "ManualFamily"))
			{
				Vi1MiW5rDpg(bool_83: false);
			}
		}
	}

	public bool IsFamilyColumn
	{
		get
		{
			return PXyMT74qJIK == "column";
		}
		set
		{
			if (value)
			{
				ManualFamily = "column";
			}
		}
	}

	public bool IsFamilyBeam
	{
		get
		{
			return PXyMT74qJIK == "beam";
		}
		set
		{
			if (value)
			{
				ManualFamily = "beam";
			}
		}
	}

	public bool IsFamilyRafter
	{
		get
		{
			return PXyMT74qJIK == "rafter";
		}
		set
		{
			if (value)
			{
				ManualFamily = "rafter";
			}
		}
	}

	public bool IsFamilyPurlin
	{
		get
		{
			return PXyMT74qJIK == "purlin";
		}
		set
		{
			if (value)
			{
				ManualFamily = "purlin";
			}
		}
	}

	public bool IsFamilyBrace
	{
		get
		{
			return PXyMT74qJIK == "brace";
		}
		set
		{
			if (value)
			{
				ManualFamily = "brace";
			}
		}
	}

	public bool IsFamilyPlate
	{
		get
		{
			return PXyMT74qJIK == "plate";
		}
		set
		{
			if (value)
			{
				ManualFamily = "plate";
			}
		}
	}

	public bool IsFamilyMember => PXyMT74qJIK != "plate";

	public bool IsFamilyLinear
	{
		get
		{
			if (PXyMT74qJIK == "beam" || PXyMT74qJIK == "purlin" || PXyMT74qJIK == "brace")
			{
				return true;
			}
			return PXyMT74qJIK == "rafter";
		}
	}

	public string FamilyHint => PXyMT74qJIK switch
	{
		"column" => "Chọn giao lưới → chọn điểm định vị trên tiết diện (click vào hình) → lệch tâm, góc xoay, cao độ → Đặt cột.", 
		"purlin" => "Rải dãy: chọn 2 kèo (hoặc 2 cột với xà gồ tường), bước rải lấy theo Bước XG.", 
		"rafter" => "Kèo 2 mái: chọn đỉnh cột trái rồi phải. Kèo thẳng: vẽ 2 điểm bất kỳ.", 
		"brace" => "Giằng X: chọn 2 điểm chéo của khoang. Thanh đơn: vẽ 2 điểm.", 
		"beam" => "Vẽ 2 điểm (bắt điểm đầu cột / giao lưới). Neo = mép tiết diện nằm trên đường vẽ; Offset dời toàn thanh.", 
		_ => "Bản mã: vẽ 2 điểm theo chiều dài bản; nhập bề rộng và chiều dày trước khi vẽ.", 
	};

	public bool IsSectionEditorOpen
	{
		get
		{
			return Dc9MT4MSe8D;
		}
		set
		{
			Set(ref Dc9MT4MSe8D, value, "IsSectionEditorOpen");
		}
	}

	public string ManualSectionKind
	{
		get
		{
			return hntMTOo5SMY;
		}
		set
		{
			string text = ((!string.IsNullOrWhiteSpace(value)) ? value.Trim().ToUpperInvariant() : "I");
			if (Set(ref hntMTOo5SMY, text, "ManualSectionKind"))
			{
				Dc1Mif1UTfq("SelectedSectionKindOption");
				Dc1Mif1UTfq("IsSecKindI");
				Dc1Mif1UTfq("IsSecKindTapered");
				Dc1Mif1UTfq("IsSecKindThin");
				Dc1Mif1UTfq("IsSecKindRod");
				if (text != "IT" && !MAMMTEWjv12)
				{
					ManualHEnd = ManualHStart;
				}
			}
		}
	}

	public CodeDisplayItem? SelectedSectionKindOption
	{
		get
		{
			return SectionKindOptions.FirstOrDefault((CodeDisplayItem codeDisplayItem_7) => codeDisplayItem_7.Code == hntMTOo5SMY);
		}
		set
		{
			if (value != null)
			{
				ManualSectionKind = value.Code;
			}
		}
	}

	public bool IsSecKindI
	{
		get
		{
			if (!(hntMTOo5SMY == "I"))
			{
				return hntMTOo5SMY == "IT";
			}
			return true;
		}
	}

	public bool IsSecKindTapered => hntMTOo5SMY == "IT";

	public bool IsSecKindThin
	{
		get
		{
			if (!(hntMTOo5SMY == "C") && !(hntMTOo5SMY == "Z") && !(hntMTOo5SMY == "L"))
			{
				return hntMTOo5SMY == "BOX";
			}
			return true;
		}
	}

	public bool IsSecKindRod => hntMTOo5SMY == "D";

	public string ManualBBottom
	{
		get
		{
			return OENMTq8gLyp;
		}
		set
		{
			Set(ref OENMTq8gLyp, value, "ManualBBottom");
		}
	}

	public string ManualTfBottom
	{
		get
		{
			return W3pMTgklnZG;
		}
		set
		{
			Set(ref W3pMTgklnZG, value, "ManualTfBottom");
		}
	}

	public string ManualSectionName
	{
		get
		{
			return apMMTabNQ3M;
		}
		set
		{
			if (Set(ref apMMTabNQ3M, value ?? string.Empty, "ManualSectionName"))
			{
				if (!MAMMTEWjv12)
				{
					b5ZMTK0iNCM = true;
				}
				Dc1Mif1UTfq("SectionSummary");
			}
		}
	}

	public PointCollection SectionPreviewPoints
	{
		get
		{
			return txJMTzUqhuS;
		}
		private set
		{
			Set(ref txJMTzUqhuS, value, "SectionPreviewPoints");
		}
	}

	public double PreviewH => xE1MiAT3Tyu(ManualHStart, 400.0);

	public double PreviewB => Math.Max(xE1MiAT3Tyu(ManualWidth, 200.0), (hntMTOo5SMY == "I" || hntMTOo5SMY == "IT") ? xE1MiAT3Tyu(ManualBBottom, 0.0) : 0.0);

	public string SectionSummary
	{
		get
		{
			try
			{
				HtISection htISection = YLHMiqvAWj6();
				double num = htISection.AreaAt(0.0);
				double num2 = num * 1E-06 * htISection.DensityKgPerM3;
				CodeDisplayItem? codeDisplayItem2 = SectionKindOptions.FirstOrDefault((CodeDisplayItem codeDisplayItem_7) => codeDisplayItem_7.Code == hntMTOo5SMY);
				object obj;
				if (codeDisplayItem2 == null)
				{
					obj = null;
				}
				else
				{
					obj = codeDisplayItem2.DisplayName;
					if (obj != null)
					{
						goto IL_0058;
					}
				}
				obj = hntMTOo5SMY;
				goto IL_0058;
				IL_0058:
				string text = (string)obj;
				return string.Format(CultureInfo.InvariantCulture, "{0}  ·  A = {1:0} mm²  ·  {2:0.0} kg/m  ·  {3}", htISection.Name, num, num2, text);
			}
			catch (Exception ex)
			{
				return "⚠ " + ex.Message;
			}
		}
	}

	private string UserSectionFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "HtSteel", "user_sections.json");

	public int ColumnRefIndex
	{
		get
		{
			return aMcMToaxRuw;
		}
		set
		{
			int value2 = Math.Max(0, Math.Min(8, value));
			if (Set(ref aMcMToaxRuw, value2, "ColumnRefIndex"))
			{
				Dc1Mif1UTfq("ColumnRefText");
			}
		}
	}

	public string ColumnRefText => "Điểm định vị: " + A4rMT1keiYn[aMcMToaxRuw];

	public bool ManualAutoOrient
	{
		get
		{
			return KuvMTkaBroP;
		}
		set
		{
			Set(ref KuvMTkaBroP, value, "ManualAutoOrient");
		}
	}

	public string? SelectedGridXName
	{
		get
		{
			return YCOMTAca4O3;
		}
		set
		{
			if (Set(ref YCOMTAca4O3, value, "SelectedGridXName"))
			{
				Dc1Mif1UTfq("ColumnLocationText");
			}
		}
	}

	public string? SelectedGridYName
	{
		get
		{
			return V3OMTFA1eAB;
		}
		set
		{
			if (Set(ref V3OMTFA1eAB, value, "SelectedGridYName"))
			{
				Dc1Mif1UTfq("ColumnLocationText");
			}
		}
	}

	public LevelOption? SelectedBaseLevel
	{
		get
		{
			return pAyMTYxeG9F;
		}
		set
		{
			if (Set(ref pAyMTYxeG9F, value, "SelectedBaseLevel") && value != null)
			{
				ManualColBotZ = qf1Mi5FHRjI(value.Elevation);
			}
		}
	}

	public LevelOption? SelectedTopLevel
	{
		get
		{
			return r8MMTdVDY3b;
		}
		set
		{
			if (Set(ref r8MMTdVDY3b, value, "SelectedTopLevel") && value != null)
			{
				ManualColTopZ = qf1Mi5FHRjI(value.Elevation);
			}
		}
	}

	public string ManualPlateWidth
	{
		get
		{
			return P68MTpkIypW;
		}
		set
		{
			Set(ref P68MTpkIypW, value, "ManualPlateWidth");
		}
	}

	public string ManualPlateThickness
	{
		get
		{
			return wDwMTttnLnd;
		}
		set
		{
			Set(ref wDwMTttnLnd, value, "ManualPlateThickness");
		}
	}

	public double PreviewEx => xE1MiAT3Tyu(ManualOffsetX, 0.0);

	public double PreviewEy => xE1MiAT3Tyu(ManualOffsetY, 0.0);

	public double PreviewRot => xE1MiAT3Tyu(ManualRotDeg, 0.0);

	public string ColumnHeightText
	{
		get
		{
			double num = xE1MiAT3Tyu(ManualColBotZ, double.NaN);
			double num2 = xE1MiAT3Tyu(ManualColTopZ, double.NaN);
			if (double.IsNaN(num) || double.IsNaN(num2))
			{
				return "Cao độ chưa hợp lệ";
			}
			if (!(num2 - num >= 200.0))
			{
				return "⚠ Z đỉnh phải lớn hơn Z chân ít nhất 200 mm";
			}
			return string.Format(CultureInfo.InvariantCulture, "Chiều cao cột L = {0:N0} mm", num2 - num);
		}
	}

	public string ColumnLocationText
	{
		get
		{
			if (c1YMidG4mOG(out var double_, out var double_2, out var string_))
			{
				return string.Format(CultureInfo.InvariantCulture, "Giao {0}: X = {1:0}, Y = {2:0} mm", string_, double_, double_2);
			}
			return "Chưa có hệ lưới - hãy Cập nhật Lưới hoặc click trên 3D.";
		}
	}

	public string CompTab
	{
		get
		{
			return VAXM3jrTkET;
		}
		set
		{
			if (Set(ref VAXM3jrTkET, value ?? "plate", "CompTab"))
			{
				Dc1Mif1UTfq("IsCompTabPlate");
				Dc1Mif1UTfq("IsCompTabBolt");
				Dc1Mif1UTfq("IsCompTabStiff");
				Dc1Mif1UTfq("IsCompTabWeld");
			}
		}
	}

	public bool IsCompTabPlate
	{
		get
		{
			return VAXM3jrTkET == "plate";
		}
		set
		{
			if (value)
			{
				CompTab = "plate";
			}
		}
	}

	public bool IsCompTabBolt
	{
		get
		{
			return VAXM3jrTkET == "bolt";
		}
		set
		{
			if (value)
			{
				CompTab = "bolt";
			}
		}
	}

	public bool IsCompTabStiff
	{
		get
		{
			return VAXM3jrTkET == "stiff";
		}
		set
		{
			if (value)
			{
				CompTab = "stiff";
			}
		}
	}

	public bool IsCompTabWeld
	{
		get
		{
			return VAXM3jrTkET == "weld";
		}
		set
		{
			if (value)
			{
				CompTab = "weld";
			}
		}
	}

	public string CompBoltEdgeStart
	{
		get
		{
			return WqmM3NEfBA4;
		}
		set
		{
			Set(ref WqmM3NEfBA4, value, "CompBoltEdgeStart");
		}
	}

	public string CompBoltEdgeEnd
	{
		get
		{
			return wMVM3c3TXnI;
		}
		set
		{
			Set(ref wMVM3c3TXnI, value, "CompBoltEdgeEnd");
		}
	}

	public string CompBoltRowSpacing
	{
		get
		{
			return S8PM3Tpw1OD;
		}
		set
		{
			Set(ref S8PM3Tpw1OD, value, "CompBoltRowSpacing");
		}
	}

	public string CompHoleTol
	{
		get
		{
			return NPMM33vfX6F;
		}
		set
		{
			Set(ref NPMM33vfX6F, value, "CompHoleTol");
		}
	}

	public string CompCapThk
	{
		get
		{
			return l6aM3ZnTwhv;
		}
		set
		{
			Set(ref l6aM3ZnTwhv, value, "CompCapThk");
		}
	}

	public string CompHaunchLen
	{
		get
		{
			return ya0M3Pgv6Nv;
		}
		set
		{
			Set(ref ya0M3Pgv6Nv, value, "CompHaunchLen");
		}
	}

	public string CompHaunchDepth
	{
		get
		{
			return SYvM3ROvhjO;
		}
		set
		{
			Set(ref SYvM3ROvhjO, value, "CompHaunchDepth");
		}
	}

	public string CompWeldPlate
	{
		get
		{
			return iPDM3JZquwd;
		}
		set
		{
			Set(ref iPDM3JZquwd, value, "CompWeldPlate");
		}
	}

	public string CompWeldStiff
	{
		get
		{
			return MKKM3DLidyT;
		}
		set
		{
			Set(ref MKKM3DLidyT, value, "CompWeldStiff");
		}
	}

	public string CompEdgeStartLabel
	{
		get
		{
			if (IsHorizontalPlateVariant)
			{
				return "e1 ngoài";
			}
			return "e1 trên";
		}
	}

	public string CompEdgeEndLabel
	{
		get
		{
			if (!IsHorizontalPlateVariant)
			{
				return "e2 dưới";
			}
			return "e2 trong";
		}
	}

	private bool IsHorizontalPlateVariant => string.Equals(SelectedCompVariant?.Code, "HorizontalCap", StringComparison.OrdinalIgnoreCase);

	public ConnectionSideViewData? CompPreview
	{
		get
		{
			return wrxM3bqVt4L;
		}
		private set
		{
			Set(ref wrxM3bqVt4L, value, "CompPreview");
		}
	}

	public IReadOnlyList<string> RoofSideOptions
	{
		[CompilerGenerated]
		get
		{
			return RKwM3zTS4Pg;
		}
	}

	public IReadOnlyList<string> RoofSagOptions
	{
		[CompilerGenerated]
		get
		{
			return y1CMZVbYWZ0;
		}
	}

	public ObservableCollection<SectionPreset> RoofPurlinSections
	{
		[CompilerGenerated]
		get
		{
			return twGMZnU97qw;
		}
	}

	public ObservableCollection<SectionPreset> RoofFrameSections
	{
		[CompilerGenerated]
		get
		{
			return EHEMZs4dA3D;
		}
	}

	public ICommand ApplyRoofSystemCommand
	{
		[CompilerGenerated]
		get
		{
			return hFVMZHGXYJA;
		}
		[CompilerGenerated]
		private set
		{
			hFVMZHGXYJA = value;
		}
	}

	public ICommand DeleteRoofSystemCommand
	{
		[CompilerGenerated]
		get
		{
			return JRZMZUTeYxe;
		}
		[CompilerGenerated]
		private set
		{
			JRZMZUTeYxe = value;
		}
	}

	public ICommand ApplyRoofRowShiftCommand
	{
		[CompilerGenerated]
		get
		{
			return BaMMZLvp6Ik;
		}
		[CompilerGenerated]
		private set
		{
			BaMMZLvp6Ik = value;
		}
	}

	public ICommand ClearRoofRowShiftsCommand
	{
		[CompilerGenerated]
		get
		{
			return yADMZCxEtlP;
		}
		[CompilerGenerated]
		private set
		{
			yADMZCxEtlP = value;
		}
	}

	public ICommand ApplyMonitorCommand
	{
		[CompilerGenerated]
		get
		{
			return YZsMZiT2XCm;
		}
		[CompilerGenerated]
		private set
		{
			YZsMZiT2XCm = value;
		}
	}

	public ICommand DeleteMonitorCommand
	{
		[CompilerGenerated]
		get
		{
			return kuSMZetiwT1;
		}
		[CompilerGenerated]
		private set
		{
			kuSMZetiwT1 = value;
		}
	}

	public string RoofSide
	{
		get
		{
			return KYLM3GRfnfl;
		}
		set
		{
			Set(ref KYLM3GRfnfl, value ?? "Cả 2 mái", "RoofSide");
		}
	}

	public string? RoofGridFrom
	{
		get
		{
			return bswM3hWw5ZL;
		}
		set
		{
			Set(ref bswM3hWw5ZL, value, "RoofGridFrom");
		}
	}

	public string? RoofGridTo
	{
		get
		{
			return H8rM3wdUydd;
		}
		set
		{
			Set(ref H8rM3wdUydd, value, "RoofGridTo");
		}
	}

	public string RoofE1
	{
		get
		{
			return B3VM3Qc1Vxo;
		}
		set
		{
			Set(ref B3VM3Qc1Vxo, value, "RoofE1");
		}
	}

	public string RoofE2
	{
		get
		{
			return HPdM36KV19k;
		}
		set
		{
			Set(ref HPdM36KV19k, value, "RoofE2");
		}
	}

	public string RoofMaxSpacing
	{
		get
		{
			return dhjM3rvQxFB;
		}
		set
		{
			Set(ref dhjM3rvQxFB, value, "RoofMaxSpacing");
		}
	}

	public string RoofSpacingList
	{
		get
		{
			return RDcM3XrsFVR;
		}
		set
		{
			Set(ref RDcM3XrsFVR, value, "RoofSpacingList");
		}
	}

	public SectionPreset? RoofSectionOption
	{
		get
		{
			return GdwM30AK5nG;
		}
		set
		{
			Set(ref GdwM30AK5nG, value, "RoofSectionOption");
		}
	}

	public bool RoofFlipLip
	{
		get
		{
			return BlSM32B3CuP;
		}
		set
		{
			Set(ref BlSM32B3CuP, value, "RoofFlipLip");
		}
	}

	public bool RoofLapped
	{
		get
		{
			return zyMM3frJ6oy;
		}
		set
		{
			Set(ref zyMM3frJ6oy, value, "RoofLapped");
		}
	}

	public string RoofLapPct
	{
		get
		{
			return zVCM3S8YuTN;
		}
		set
		{
			Set(ref zVCM3S8YuTN, value, "RoofLapPct");
		}
	}

	public string RoofOverStart
	{
		get
		{
			return LRCM3WLv7o5;
		}
		set
		{
			Set(ref LRCM3WLv7o5, value, "RoofOverStart");
		}
	}

	public string RoofOverEnd
	{
		get
		{
			return U0lM38lev5Y;
		}
		set
		{
			Set(ref U0lM38lev5Y, value, "RoofOverEnd");
		}
	}

	public bool RoofCleats
	{
		get
		{
			return CtVM3IaRwxS;
		}
		set
		{
			Set(ref CtVM3IaRwxS, value, "RoofCleats");
		}
	}

	public string RoofSag
	{
		get
		{
			return MN1M35JrIUd;
		}
		set
		{
			Set(ref MN1M35JrIUd, value ?? "Tự động", "RoofSag");
		}
	}

	public string RoofSagDia
	{
		get
		{
			return HM8M3uNUerr;
		}
		set
		{
			Set(ref HM8M3uNUerr, value, "RoofSagDia");
		}
	}

	public bool RoofReplaceOld
	{
		get
		{
			return wDgM3yv5O9J;
		}
		set
		{
			Set(ref wDgM3yv5O9J, value, "RoofReplaceOld");
		}
	}

	public RoofPurlinPreviewData? RoofPreview
	{
		get
		{
			return ysWM31tihyZ;
		}
		private set
		{
			Set(ref ysWM31tihyZ, value, "RoofPreview");
		}
	}

	public string RoofStatus
	{
		get
		{
			return b5VM3qvnICc;
		}
		private set
		{
			Set(ref b5VM3qvnICc, value, "RoofStatus");
		}
	}

	public string RoofRowShift
	{
		get
		{
			return SLQM3OHg2TU;
		}
		set
		{
			Set(ref SLQM3OHg2TU, value, "RoofRowShift");
		}
	}

	public int RoofSelectedRow
	{
		get
		{
			return NpDM37nQUyi;
		}
		set
		{
			if (Set(ref NpDM37nQUyi, value, "RoofSelectedRow"))
			{
				RoofRowShift = (V0OM3gvcORx.FirstOrDefault((HtRowOverride o) => o.Index == value)?.ShiftMm ?? 0.0).ToString("0", CultureInfo.InvariantCulture);
				Dc1Mif1UTfq("RoofSelectedRowText");
				lelMemm7Rsf();
			}
		}
	}

	public string RoofSelectedRowText
	{
		get
		{
			if (NpDM37nQUyi >= 0)
			{
				return "Hàng " + (NpDM37nQUyi + 1).ToString(CultureInfo.InvariantCulture) + " (tính từ nách)";
			}
			return "Click 1 hàng trên hình để dịch riêng hàng đó";
		}
	}

	public string? MonGridFrom
	{
		get
		{
			return FM6M3KdsXB8;
		}
		set
		{
			Set(ref FM6M3KdsXB8, value, "MonGridFrom");
		}
	}

	public string? MonGridTo
	{
		get
		{
			return zs9M3EPIW0b;
		}
		set
		{
			Set(ref zs9M3EPIW0b, value, "MonGridTo");
		}
	}

	public string MonThroat
	{
		get
		{
			return UcXM3499qws;
		}
		set
		{
			Set(ref UcXM3499qws, value, "MonThroat");
		}
	}

	public string MonNeck
	{
		get
		{
			return plnM3o90PDh;
		}
		set
		{
			Set(ref plnM3o90PDh, value, "MonNeck");
		}
	}

	public string MonOverhang
	{
		get
		{
			return D7gM3kWZxSl;
		}
		set
		{
			Set(ref D7gM3kWZxSl, value, "MonOverhang");
		}
	}

	public string MonSlope
	{
		get
		{
			return gqrM3AMWWyp;
		}
		set
		{
			Set(ref gqrM3AMWWyp, value, "MonSlope");
		}
	}

	public string MonPurlinRows
	{
		get
		{
			return vbCM3F2A4r6;
		}
		set
		{
			Set(ref vbCM3F2A4r6, value, "MonPurlinRows");
		}
	}

	public string MonGirtRows
	{
		get
		{
			return Jr4M3YZJbOA;
		}
		set
		{
			Set(ref Jr4M3YZJbOA, value, "MonGirtRows");
		}
	}

	public SectionPreset? MonPostSection
	{
		get
		{
			return KJ5M3dZJl3A;
		}
		set
		{
			Set(ref KJ5M3dZJl3A, value, "MonPostSection");
		}
	}

	public SectionPreset? MonRafterSection
	{
		get
		{
			return wvPM3p5rrWP;
		}
		set
		{
			Set(ref wvPM3p5rrWP, value, "MonRafterSection");
		}
	}

	public SectionPreset? MonPurlinSection
	{
		get
		{
			return pO8M3tZPNsW;
		}
		set
		{
			Set(ref pO8M3tZPNsW, value, "MonPurlinSection");
		}
	}

	public bool HasMonitor => Model?.RoofSystems.Any((HtRoofSystem s) => s.Kind == "Monitor") ?? false;

	public bool HasRoofSystem => Model?.RoofSystems.Any((HtRoofSystem s) => s.Kind == "RoofPurlin") ?? false;

	public IReadOnlyList<string> WallChoiceOptions
	{
		[CompilerGenerated]
		get
		{
			return qZNMZ5cIw9B;
		}
	}

	public IReadOnlyList<string> OpKindOptions
	{
		[CompilerGenerated]
		get
		{
			return J41MZuyIdl8;
		}
	}

	public ObservableCollection<string> WallGridNames
	{
		[CompilerGenerated]
		get
		{
			return kbpMZ1lhfT3;
		}
	}

	public ObservableCollection<string> WallOpeningNames
	{
		[CompilerGenerated]
		get
		{
			return xN1MZ7hIhGc;
		}
	}

	public ObservableCollection<SectionPreset> WallMemberSections
	{
		[CompilerGenerated]
		get
		{
			return USfMZOISd0B;
		}
	}

	public ICommand ApplyWallSystemCommand
	{
		[CompilerGenerated]
		get
		{
			return zt4MZqw8sU3;
		}
		[CompilerGenerated]
		private set
		{
			zt4MZqw8sU3 = value;
		}
	}

	public ICommand DeleteWallSystemCommand
	{
		[CompilerGenerated]
		get
		{
			return L46MZggTTo6;
		}
		[CompilerGenerated]
		private set
		{
			L46MZggTTo6 = value;
		}
	}

	public ICommand AddOpeningCommand
	{
		[CompilerGenerated]
		get
		{
			return dbvMZaf9ZIJ;
		}
		[CompilerGenerated]
		private set
		{
			dbvMZaf9ZIJ = value;
		}
	}

	public ICommand DeleteOpeningCommand
	{
		[CompilerGenerated]
		get
		{
			return dOsMZKh66IK;
		}
		[CompilerGenerated]
		private set
		{
			dOsMZKh66IK = value;
		}
	}

	public ICommand ApplyWallRowShiftCommand
	{
		[CompilerGenerated]
		get
		{
			return MXuMZES5a0C;
		}
		[CompilerGenerated]
		private set
		{
			MXuMZES5a0C = value;
		}
	}

	public ICommand ClearWallRowShiftsCommand
	{
		[CompilerGenerated]
		get
		{
			return MjqMZ4Suj0Z;
		}
		[CompilerGenerated]
		private set
		{
			MjqMZ4Suj0Z = value;
		}
	}

	public string WallChoice
	{
		get
		{
			return nFXMZ97YF3k;
		}
		set
		{
			if (Set(ref nFXMZ97YF3k, value ?? "Tường dọc trái", "WallChoice"))
			{
				if (!YyQMZQPpkfg)
				{
					Vm1MeSQwAYd();
				}
				Dc1Mif1UTfq("CanEditOpenings");
			}
		}
	}

	public string WallBaseZ
	{
		get
		{
			return niGMZxDYavv;
		}
		set
		{
			Set(ref niGMZxDYavv, value, "WallBaseZ");
		}
	}

	public string WallE1
	{
		get
		{
			return F49MZmkeeAH;
		}
		set
		{
			Set(ref F49MZmkeeAH, value, "WallE1");
		}
	}

	public string WallE2
	{
		get
		{
			return ALbMZjGBmiD;
		}
		set
		{
			Set(ref ALbMZjGBmiD, value, "WallE2");
		}
	}

	public string WallMaxSpacing
	{
		get
		{
			return He2MZN5d873;
		}
		set
		{
			Set(ref He2MZN5d873, value, "WallMaxSpacing");
		}
	}

	public string WallSpacingList
	{
		get
		{
			return znGMZccmc7s;
		}
		set
		{
			Set(ref znGMZccmc7s, value, "WallSpacingList");
		}
	}

	public SectionPreset? WallSectionOption
	{
		get
		{
			return IjjMZTAblZ1;
		}
		set
		{
			Set(ref IjjMZTAblZ1, value, "WallSectionOption");
		}
	}

	public bool WallFlipLip
	{
		get
		{
			return iKgMZ3KOPYX;
		}
		set
		{
			Set(ref iKgMZ3KOPYX, value, "WallFlipLip");
		}
	}

	public bool WallCleats
	{
		get
		{
			return TjqMZZOU70l;
		}
		set
		{
			Set(ref TjqMZZOU70l, value, "WallCleats");
		}
	}

	public bool WallReplaceOld
	{
		get
		{
			return DHKMZPVojMl;
		}
		set
		{
			Set(ref DHKMZPVojMl, value, "WallReplaceOld");
		}
	}

	public string WallSag
	{
		get
		{
			return fg9MZRvJchp;
		}
		set
		{
			Set(ref fg9MZRvJchp, value ?? "Tự động", "WallSag");
		}
	}

	public string WallSagDia
	{
		get
		{
			return J5qMZJb3Uhb;
		}
		set
		{
			Set(ref J5qMZJb3Uhb, value, "WallSagDia");
		}
	}

	public WallGirtPreviewData? WallPreview
	{
		get
		{
			return xA9MZDrWGfx;
		}
		private set
		{
			Set(ref xA9MZDrWGfx, value, "WallPreview");
		}
	}

	public string WallStatus
	{
		get
		{
			return grjMZGUJjOC;
		}
		private set
		{
			Set(ref grjMZGUJjOC, value, "WallStatus");
		}
	}

	public string WallRowShift
	{
		get
		{
			return maSMZBtnik5;
		}
		set
		{
			Set(ref maSMZBtnik5, value, "WallRowShift");
		}
	}

	public bool CanEditOpenings => nFXMZ97YF3k != "Cả 2 tường dọc";

	public bool HasSelectedOpening
	{
		get
		{
			if (RpnMZvEYiJn < 0)
			{
				return false;
			}
			return RpnMZvEYiJn < MdkMZwtupPF.Count;
		}
	}

	public int WallSelectedRow
	{
		get
		{
			return Yn8MZbeTTXf;
		}
		set
		{
			if (Set(ref Yn8MZbeTTXf, value, "WallSelectedRow"))
			{
				WallRowShift = (OBnMZh3OOeN.FirstOrDefault((HtRowOverride o) => o.Index == value)?.ShiftMm ?? 0.0).ToString("0", CultureInfo.InvariantCulture);
				Dc1Mif1UTfq("WallSelectedRowText");
				siZMe2m5TR1();
			}
		}
	}

	public string WallSelectedRowText
	{
		get
		{
			if (Yn8MZbeTTXf >= 0)
			{
				return "Hàng " + (Yn8MZbeTTXf + 1).ToString(CultureInfo.InvariantCulture) + " (tính từ dưới)";
			}
			return "Click 1 hàng trên hình để dịch riêng";
		}
	}

	public int SelectedOpeningIndex
	{
		get
		{
			return RpnMZvEYiJn;
		}
		set
		{
			if (!aIMMZrIy3eG)
			{
				int value2 = ((value >= MdkMZwtupPF.Count) ? (MdkMZwtupPF.Count - 1) : value);
				if (Set(ref RpnMZvEYiJn, value2, "SelectedOpeningIndex"))
				{
					eFCMehH5iTL();
					Dc1Mif1UTfq("HasSelectedOpening");
					siZMe2m5TR1();
				}
			}
		}
	}

	public string OpKind
	{
		get
		{
			return LXrMZXMyCiD;
		}
		set
		{
			if (Set(ref LXrMZXMyCiD, value ?? "Cửa cuốn", "OpKind") && !vJ9MZ64nonu)
			{
				gYZMeGlcw40();
			}
		}
	}

	public string? OpGrid
	{
		get
		{
			return fxJMZSebFQO;
		}
		set
		{
			Set(ref fxJMZSebFQO, value, "OpGrid");
		}
	}

	public string OpOffset
	{
		get
		{
			return GHFMZ0xwiKK;
		}
		set
		{
			Set(ref GHFMZ0xwiKK, value, "OpOffset");
		}
	}

	public string OpWidth
	{
		get
		{
			return zIIMZ2RZRZU;
		}
		set
		{
			Set(ref zIIMZ2RZRZU, value, "OpWidth");
		}
	}

	public string OpHeight
	{
		get
		{
			return NkJMZf2T0IT;
		}
		set
		{
			Set(ref NkJMZf2T0IT, value, "OpHeight");
		}
	}

	public string OpSill
	{
		get
		{
			return iPMMZIW1oGt;
		}
		set
		{
			Set(ref iPMMZIW1oGt, value, "OpSill");
		}
	}

	public string OpHood
	{
		get
		{
			return iTjMZyU4ofR;
		}
		set
		{
			Set(ref iTjMZyU4ofR, value, "OpHood");
		}
	}

	public SectionPreset? OpJambSection
	{
		get
		{
			return mCOMZWLGvnE;
		}
		set
		{
			Set(ref mCOMZWLGvnE, value, "OpJambSection");
		}
	}

	public SectionPreset? OpHeaderSection
	{
		get
		{
			return M6JMZ8iT4OX;
		}
		set
		{
			Set(ref M6JMZ8iT4OX, value, "OpHeaderSection");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public event Action<bool>? ModelChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = xuSMmZafwlJ;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref xuSMmZafwlJ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = xuSMmZafwlJ;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref xuSMmZafwlJ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ModelSliceFilter>? ViewFilterChanged
	{
		[CompilerGenerated]
		add
		{
			Action<ModelSliceFilter> action = tpDMmPQsj0q;
			Action<ModelSliceFilter> action2;
			do
			{
				action2 = action;
				Action<ModelSliceFilter> value2 = (Action<ModelSliceFilter>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref tpDMmPQsj0q, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ModelSliceFilter> action = tpDMmPQsj0q;
			Action<ModelSliceFilter> action2;
			do
			{
				action2 = action;
				Action<ModelSliceFilter> value2 = (Action<ModelSliceFilter>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref tpDMmPQsj0q, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ShopDrawingSheet?>? DrawingSheetChanged
	{
		[CompilerGenerated]
		add
		{
			Action<ShopDrawingSheet> action = b3KMmRmBBKx;
			Action<ShopDrawingSheet> action2;
			do
			{
				action2 = action;
				Action<ShopDrawingSheet> value2 = (Action<ShopDrawingSheet>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref b3KMmRmBBKx, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ShopDrawingSheet> action = b3KMmRmBBKx;
			Action<ShopDrawingSheet> action2;
			do
			{
				action2 = action;
				Action<ShopDrawingSheet> value2 = (Action<ShopDrawingSheet>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref b3KMmRmBBKx, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IReadOnlyCollection<string>>? SelectionRequested
	{
		[CompilerGenerated]
		add
		{
			Action<IReadOnlyCollection<string>> action = d4yMTedY9qL;
			Action<IReadOnlyCollection<string>> action2;
			do
			{
				action2 = action;
				Action<IReadOnlyCollection<string>> value2 = (Action<IReadOnlyCollection<string>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref d4yMTedY9qL, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IReadOnlyCollection<string>> action = d4yMTedY9qL;
			Action<IReadOnlyCollection<string>> action2;
			do
			{
				action2 = action;
				Action<IReadOnlyCollection<string>> value2 = (Action<IReadOnlyCollection<string>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref d4yMTedY9qL, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private void LpoML83DGUI()
	{
		ApplyBracingCommand = new RelayCommand((object object_2) =>
		{
			x82MLKxGnSi();
		});
		DeleteBracingCommand = new RelayCommand((object object_2) =>
		{
			VFmMLEmKdSD();
		});
		ToggleBraceBayCommand = new RelayCommand((object object_2) =>
		{
			zvnMLOgwuyM((object_2 is int num) ? num : (-1));
		});
		RebuildAllSystemsCommand = new RelayCommand((object object_2) =>
		{
			Edit("Cập nhật tất cả hệ phụ", () =>
			{
				string text = SteelSystemsRebuildHelper.kPmM2ipRp1Z(Model);
				return (text.Length > 0) ? text : "Mô hình chưa có hệ phụ có thông số nào.";
			}, Array.Empty<string>());
		});
		w8kML509ih2();
		PresetSections.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			w8kML509ih2();
		};
		PropertyChanged += pHbMLuWjJ31;
		fNlMLkBvYyD();
	}

	private void w8kML509ih2()
	{
		SectionPreset v = eM0M9k83cbw;
		SectionPreset v2 = veYM9A5PjlB;
		SectionPreset kqZM9F5wEoX = KqZM9F5wEoX;
		SectionPreset v3 = aToM9YDoQX3;
		BrcBraceSections.Clear();
		BrcStrutSections.Clear();
		BrcBraceSections.Add(iqnMxx6LgOU);
		BrcStrutSections.Add(iqnMxx6LgOU);
		foreach (SectionPreset presetSection in PresetSections)
		{
			string text = D4lMi7188Qr(presetSection);
			switch (text)
			{
			case "L":
			case "D":
			case "BOX":
				BrcBraceSections.Add(presetSection);
				break;
			}
			if (text == "I" || text == "BOX")
			{
				BrcStrutSections.Add(presetSection);
			}
		}
		eM0M9k83cbw = ssLMeagp88Y(v, BrcBraceSections);
		veYM9A5PjlB = ssLMeagp88Y(v2, BrcBraceSections);
		KqZM9F5wEoX = ssLMeagp88Y(kqZM9F5wEoX, BrcStrutSections);
		aToM9YDoQX3 = ssLMeagp88Y(v3, BrcStrutSections);
		Dc1Mif1UTfq("BrcRoofSection");
		Dc1Mif1UTfq("BrcWallSection");
		Dc1Mif1UTfq("BrcStrutSection");
		Dc1Mif1UTfq("BrcEaveSection");
	}

	private void pHbMLuWjJ31(object? sender, PropertyChangedEventArgs e)
	{
		if (aQwM9t8Xs1d)
		{
			return;
		}
		if (!(e.PropertyName == "SelectedComponentInputs"))
		{
			if (Array.IndexOf(JiaM9IbS3YC, e.PropertyName) >= 0)
			{
				q3VMLarrNRU();
			}
		}
		else
		{
			GfiMLoHOOri();
		}
	}

	private static string Code((string label, string code)[] map, string label)
	{
		return map.FirstOrDefault(((string label, string code) t) => t.label == label).code ?? map[0].code;
	}

	private static string Label((string label, string code)[] map, string code)
	{
		return map.FirstOrDefault(((string label, string code) t) => t.code == code).label ?? map[0].label;
	}

	private List<string> XQiML1LRaXB()
	{
		if (Model != null)
		{
			List<RoofFrameSlope> list = RoofPurlinGenerator.ai5MrxqZAUY(Model, "L");
			return (from f in list.Take(Math.Max(0, list.Count - 1))
				select f.Name).ToList();
		}
		return new List<string>();
	}

	private List<string> cNNML72J3Ha()
	{
		return (from s in (vprM9O4a3uG ?? string.Empty).Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
			select s.Trim() into s
			where s.Length > 0
			select s).Distinct().ToList();
	}

	private void zvnMLOgwuyM(int int_10)
	{
		List<string> da2JqrAnC4c = XQiML1LRaXB();
		if (int_10 >= 0 && int_10 < da2JqrAnC4c.Count)
		{
			List<string> list = cNNML72J3Ha();
			string item = da2JqrAnC4c[int_10];
			if (!list.Contains(item))
			{
				list.Add(item);
			}
			else
			{
				list.Remove(item);
			}
			BrcBaysText = string.Join(", ", da2JqrAnC4c.Where(list.Contains).Concat(list.Where((string c) => !da2JqrAnC4c.Contains(c))));
		}
	}

	private HtISection? XdBMLqqiwNV(SectionPreset? sectionPreset_17)
	{
		if (sectionPreset_17 == null || sectionPreset_17 == iqnMxx6LgOU)
		{
			return null;
		}
		return J7IMeMOVBed(sectionPreset_17, ManualMaterial);
	}

	private void MQVMLgGDgda(HtRoofSystem htRoofSystem_0)
	{
		htRoofSystem_0.Kind = "Bracing";
		htRoofSystem_0.BraceBays = cNNML72J3Ha();
		htRoofSystem_0.RoofBraceType = Code(r5kM9QK8JlA, WHRM9q4y7bM);
		htRoofSystem_0.RoofBracePanels = ((!(LYiM9gpCElQ == "Tự động")) ? ((int)xE1MiAT3Tyu(LYiM9gpCElQ, 0.0)) : 0);
		htRoofSystem_0.WallBraceType = Code(tM1M96P7yCn, jGFM9a8GXAs);
		htRoofSystem_0.WallBraceTiers = ((!(jBOM9KeLLbX == "Tự động")) ? ((int)xE1MiAT3Tyu(jBOM9KeLLbX, 0.0)) : 0);
		htRoofSystem_0.WallBraceSides = Code(gd6M9rjlS0S, louM9EuHUp9);
		htRoofSystem_0.StrutMode = Code(nv6M9XaHJhC, F1ZM94gVuSe);
		htRoofSystem_0.RoofBraceSection = XdBMLqqiwNV(eM0M9k83cbw);
		htRoofSystem_0.WallBraceSection = XdBMLqqiwNV(veYM9A5PjlB);
		htRoofSystem_0.StrutSection = XdBMLqqiwNV(KqZM9F5wEoX);
		htRoofSystem_0.EaveStrutSection = XdBMLqqiwNV(aToM9YDoQX3);
		htRoofSystem_0.BraceConnections = rZCM9dTOujM;
		htRoofSystem_0.GableBraceType = Code(ICfM90drMjL, y56M9yVIH6J);
		htRoofSystem_0.GableBraceSides = Code(nNGM9214KAF, LWUM9SOOnDk);
		htRoofSystem_0.GableBracePanels = Code(iseM9fUrGFe, TOLM9Wj7cB6);
	}

	private void q3VMLarrNRU()
	{
		if (Model == null || ApplyBracingCommand == null)
		{
			BrcPreview = null;
			return;
		}
		try
		{
			HtRoofSystem htRoofSystem = new HtRoofSystem();
			MQVMLgGDgda(htRoofSystem);
			BracingPreviewData bracingPreviewData2 = (BrcPreview = BracingSystemGenerator.Preview(Model, htRoofSystem, out var error));
			HtSteelWorkspaceViewModel htSteelWorkspaceViewModel2 = this;
			string brcStatus;
			if (bracingPreviewData2 == null)
			{
				brcStatus = error;
			}
			else
			{
				brcStatus = ((bracingPreviewData2.Warning.Length > 0) ? bracingPreviewData2.Warning : bracingPreviewData2.Summary);
			}
			htSteelWorkspaceViewModel2.BrcStatus = brcStatus;
		}
		catch (Exception ex)
		{
			BrcPreview = null;
			BrcStatus = "⚠ " + ex.Message;
		}
	}

	private void x82MLKxGnSi()
	{
		string report = string.Empty;
		Edit("Hệ giằng theo khoảng", () =>
		{
			HtRoofSystem htRoofSystem_ = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "Bracing") ?? new HtRoofSystem
			{
				Kind = "Bracing"
			};
			MQVMLgGDgda(htRoofSystem_);
			BracingSystemGenerator.nuSM2nwxFkv(Model, htRoofSystem_, UwMM9pbjJeG);
			report = BracingSystemGenerator.LastReport;
			return report;
		}, Array.Empty<string>());
		if (report.Length > 0)
		{
			BrcStatus = report;
		}
	}

	private void VFmMLEmKdSD()
	{
		Edit("Xoá hệ giằng", () =>
		{
			HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "Bracing");
			if (htRoofSystem != null)
			{
				RoofPurlinGenerator.pMHMrR3wfCi(Model, htRoofSystem);
				return "Đã xoá hệ giằng (giằng mái, giằng cột, thanh chống, bản mã).";
			}
			return "Chưa có hệ giằng theo khoảng.";
		}, Array.Empty<string>());
		q3VMLarrNRU();
	}

	private void OS7ML4HI3SQ(HtRoofSystem htRoofSystem_0)
	{
		aQwM9t8Xs1d = true;
		try
		{
			BrcBaysText = string.Join(", ", htRoofSystem_0.BraceBays);
			BrcRoofType = Label(r5kM9QK8JlA, htRoofSystem_0.RoofBraceType);
			BrcRoofPanels = ((htRoofSystem_0.RoofBracePanels > 0) ? htRoofSystem_0.RoofBracePanels.ToString(CultureInfo.InvariantCulture) : "Tự động");
			BrcWallType = Label(tM1M96P7yCn, htRoofSystem_0.WallBraceType);
			BrcWallTiers = ((htRoofSystem_0.WallBraceTiers <= 0) ? "Tự động" : htRoofSystem_0.WallBraceTiers.ToString(CultureInfo.InvariantCulture));
			BrcWallSides = Label(gd6M9rjlS0S, htRoofSystem_0.WallBraceSides);
			BrcStrutMode = Label(nv6M9XaHJhC, htRoofSystem_0.StrutMode);
			BrcRoofSection = VNNMeEcQiIQ(htRoofSystem_0.RoofBraceSection, BrcBraceSections);
			BrcWallSection = VNNMeEcQiIQ(htRoofSystem_0.WallBraceSection, BrcBraceSections);
			BrcStrutSection = VNNMeEcQiIQ(htRoofSystem_0.StrutSection, BrcStrutSections);
			BrcEaveSection = VNNMeEcQiIQ(htRoofSystem_0.EaveStrutSection, BrcStrutSections);
			BrcConnections = htRoofSystem_0.BraceConnections;
			BrcGableType = Label(ICfM90drMjL, htRoofSystem_0.GableBraceType);
			BrcGableSides = Label(nNGM9214KAF, htRoofSystem_0.GableBraceSides);
			BrcGablePanels = Label(iseM9fUrGFe, htRoofSystem_0.GableBracePanels);
		}
		finally
		{
			aQwM9t8Xs1d = false;
		}
	}

	private void GfiMLoHOOri()
	{
		if (Model == null || g0hMmTPaRrn.Count == 0)
		{
			return;
		}
		HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem htRoofSystem_0) => htRoofSystem_0.Kind == "Bracing" && htRoofSystem_0.PartIds.Any((string string_179) => g0hMmTPaRrn.Contains(string_179)));
		if (htRoofSystem != null)
		{
			OS7ML4HI3SQ(htRoofSystem);
			StatusText = "Đang sửa hệ giằng theo khoảng. Click khoảng trên mặt bằng để bật/tắt rồi bấm 'Tạo / Cập nhật hệ giằng'.";
			q3VMLarrNRU();
		}
	}

	private void fNlMLkBvYyD()
	{
		if (BrcBraceSections.Count <= 1 && PresetSections.Count > 0)
		{
			w8kML509ih2();
		}
		if (!UdIM9zfgDBv && Model != null)
		{
			HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "Bracing");
			if (htRoofSystem != null)
			{
				OS7ML4HI3SQ(htRoofSystem);
			}
			else
			{
				List<string> list = XQiML1LRaXB();
				if (list.Count > 0)
				{
					aQwM9t8Xs1d = true;
					try
					{
						BrcBaysText = ((list.Count <= 1) ? list.First() : (list.First() + ", " + list.Last()));
					}
					finally
					{
						aQwM9t8Xs1d = false;
					}
				}
			}
			UdIM9zfgDBv = bkHMekjhlcg();
		}
		q3VMLarrNRU();
	}

	private void DCTMLAKqewZ()
	{
		ApplyCanopyCommand = new RelayCommand((object object_2) =>
		{
			nhRMCHKbUu3();
		});
		DeleteCanopyCommand = new RelayCommand((object object_2) =>
		{
			VJKMCUoYgMo();
		});
		NewCanopyCommand = new RelayCommand((object object_2) =>
		{
			fEHMxPPfxfN = null;
			Dc1Mif1UTfq("CnpEditingText");
			StatusText = "Lần bấm 'Tạo / Cập nhật' tới sẽ tạo thêm 1 hệ mới với thông số hiện tại.";
		});
		ApplyCnpRowShiftCommand = new RelayCommand((object object_2) =>
		{
			if (MNnMxqLnemT >= 0)
			{
				double num = xE1MiAT3Tyu(giZMx2Ypi7i, 0.0);
				TRCMxa8Xyjh.RemoveAll((HtRowOverride htRowOverride_0) => htRowOverride_0.Index == MNnMxqLnemT);
				if (!(Math.Abs(num) <= 0.5))
				{
					TRCMxa8Xyjh.Add(new HtRowOverride
					{
						Index = MNnMxqLnemT,
						ShiftMm = num
					});
				}
				BCtMCsmPETG();
			}
			else
			{
				ErrorText = "Hãy click chọn 1 xà gồ trên mặt cắt trước.";
			}
		});
		ClearCnpRowShiftsCommand = new RelayCommand((object object_2) =>
		{
			TRCMxa8Xyjh.Clear();
			CnpRowShift = "0";
			BCtMCsmPETG();
		});
		GZvMLFsPKyA();
		PresetSections.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			GZvMLFsPKyA();
		};
		PropertyChanged += tifMLzyRmcC;
		PlSMClmRo6A();
	}

	private void GZvMLFsPKyA()
	{
		SectionPreset sectionPreset = lAJMxIgCXTN;
		SectionPreset n3YMxyX5GMm = N3YMxyX5GMm;
		SectionPreset sectionPreset2 = wenMxSR06ZM;
		CnpFrameSections.Clear();
		CnpPurlinSections.Clear();
		CnpFrameSections.Add(iqnMxx6LgOU);
		foreach (SectionPreset presetSection in PresetSections)
		{
			string text = D4lMi7188Qr(presetSection);
			switch (text)
			{
			case "I":
			case "IT":
			case "BOX":
				CnpFrameSections.Add(presetSection);
				break;
			}
			if (text == "C" || text == "Z")
			{
				CnpPurlinSections.Add(presetSection);
			}
		}
		lAJMxIgCXTN = ((sectionPreset != null && CnpFrameSections.Contains(sectionPreset)) ? sectionPreset : iqnMxx6LgOU);
		N3YMxyX5GMm = ((n3YMxyX5GMm != null && CnpFrameSections.Contains(n3YMxyX5GMm)) ? n3YMxyX5GMm : iqnMxx6LgOU);
		wenMxSR06ZM = ((sectionPreset2 != null && CnpPurlinSections.Contains(sectionPreset2)) ? sectionPreset2 : rrGMLYumji6());
		Dc1Mif1UTfq("CnpMemberSection");
		Dc1Mif1UTfq("CnpColumnSection");
		Dc1Mif1UTfq("CnpPurlinSection");
	}

	private SectionPreset? rrGMLYumji6()
	{
		string e7iJEJtjL08 = (CnpIsLean ? "XG-Z200" : "XG-C1");
		return CnpPurlinSections.FirstOrDefault((SectionPreset o) => o.Label.StartsWith(e7iJEJtjL08, StringComparison.OrdinalIgnoreCase)) ?? CnpPurlinSections.FirstOrDefault((SectionPreset o) => o.Label.StartsWith((!CnpIsLean) ? "XG-C" : "XG-Z", StringComparison.OrdinalIgnoreCase)) ?? CnpPurlinSections.FirstOrDefault();
	}

	private string IphMLd3rxAr()
	{
		if (CnpIsLean)
		{
			if (jOCMxTagMVa == G37MxmCqHRL[1])
			{
				return "B";
			}
			return "A";
		}
		return Array.IndexOf(QM3MxjufgN2, jOCMxTagMVa) switch
		{
			3 => "G2", 
			2 => "G1", 
			1 => "B", 
			_ => "A", 
		};
	}

	private string VssMLp6b6Jp(string string_179, string string_180)
	{
		if (!(string_179 == "LeanTo"))
		{
			return string_180 switch
			{
				"G1" => QM3MxjufgN2[2], 
				"B" => QM3MxjufgN2[1], 
				"G2" => QM3MxjufgN2[3], 
				_ => QM3MxjufgN2[0], 
			};
		}
		if (string_180 == "B")
		{
			return G37MxmCqHRL[1];
		}
		return G37MxmCqHRL[0];
	}

	private HtRoofSystem? AVvMLtdlwsI()
	{
		if (fEHMxPPfxfN == null || Model == null)
		{
			return null;
		}
		return Model.RoofSystems.FirstOrDefault((HtRoofSystem htRoofSystem_0) =>
		{
			if (!(htRoofSystem_0.Id == fEHMxPPfxfN))
			{
				return false;
			}
			return htRoofSystem_0.Kind == "LeanTo" || htRoofSystem_0.Kind == "Canopy";
		});
	}

	private void tifMLzyRmcC(object? sender, PropertyChangedEventArgs e)
	{
		if (!l5sMxgMkKHG)
		{
			string text = e.PropertyName ?? string.Empty;
			if (text == "SelectedComponentInputs")
			{
				tOWMCiyA6IL();
			}
			else if (text.StartsWith("Cnp", StringComparison.Ordinal) && !MotMxNDjfPU.Contains(text))
			{
				BCtMCsmPETG();
			}
		}
	}

	private void VZmMCV06MTl()
	{
		bool cnpIsLean = CnpIsLean;
		CnpWidth = (cnpIsLean ? "6000" : "1500");
		CnpHeight = ((!cnpIsLean) ? "0" : "5000");
		CnpSlope = ((!cnpIsLean) ? "5" : "10");
		CnpOverhang = "0";
		CnpE1 = "0";
		CnpE2 = (cnpIsLean ? "200" : "150");
		CnpMaxSpacing = (cnpIsLean ? "1500" : "1200");
		CnpSpacingList = string.Empty;
		CnpSag = "Tự động";
		CnpMemberSection = iqnMxx6LgOU;
		CnpColumnSection = iqnMxx6LgOU;
		CnpPurlinSection = rrGMLYumji6();
		TRCMxa8Xyjh.Clear();
	}

	private void c5dMCnTNqQL(HtRoofSystem htRoofSystem_0, bool bool_83)
	{
		bool cnpIsLean = CnpIsLean;
		htRoofSystem_0.Kind = CnpKindCode;
		htRoofSystem_0.Wall = IphMLd3rxAr();
		htRoofSystem_0.GridFrom = sQGMx3Uvr4j ?? string.Empty;
		htRoofSystem_0.GridTo = p7gMxZdnivA ?? string.Empty;
		double num = uGbMlnSW06M(yqVMxRYim0M, (!cnpIsLean) ? "Vươn console" : "Bề rộng mái phụ", cnpIsLean ? 6000.0 : 1500.0);
		double num2 = uGbMlnSW06M(Pu9MxJnFN4p, cnpIsLean ? "Cao độ diềm" : "Cao độ console", cnpIsLean ? 5000.0 : 0.0);
		double num3 = uGbMlnSW06M(taMMxDFc9DK, "Độ dốc", (!cnpIsLean) ? 5.0 : 10.0);
		if (!(bool_83 & cnpIsLean) || (!(num < 1500.0) && !(num > 30000.0)))
		{
			if (!bool_83 || cnpIsLean || (num >= 500.0 && !(num > 8000.0)))
			{
				if (!bool_83 || (num3 >= 0.0 && !(num3 > 100.0)))
				{
					if (!cnpIsLean)
					{
						htRoofSystem_0.CanopyProjectionMm = num;
						htRoofSystem_0.CanopyHeightMm = Math.Max(0.0, num2);
						htRoofSystem_0.CanopySlopePercent = num3;
						htRoofSystem_0.CanopyBracketSection = ((lAJMxIgCXTN != null && lAJMxIgCXTN != iqnMxx6LgOU) ? J7IMeMOVBed(lAJMxIgCXTN, ManualMaterial) : null);
						htRoofSystem_0.CanopyEdgeBeam = RdTMx1DPxlX;
						htRoofSystem_0.CanopyTieRod = CXwMx7gx9WV;
						htRoofSystem_0.CanopyTieHeightMm = Math.Max(300.0, uGbMlnSW06M(t0XMxXdB23J, "Cao điểm treo ty", 1500.0));
						htRoofSystem_0.CanopyTieDiameterMm = Math.Max(10.0, uGbMlnSW06M(zlJMx0cwxGb, "ĐK ty treo", 20.0));
					}
					else
					{
						htRoofSystem_0.LeanWidthMm = num;
						htRoofSystem_0.LeanEaveHeightMm = num2;
						htRoofSystem_0.LeanSlopePercent = num3;
						htRoofSystem_0.LeanOverhangMm = Math.Max(0.0, uGbMlnSW06M(MBrMxbVncIk, "Vươn diềm", 0.0));
						htRoofSystem_0.LeanRafterSection = ((lAJMxIgCXTN != null && lAJMxIgCXTN != iqnMxx6LgOU) ? J7IMeMOVBed(lAJMxIgCXTN, ManualMaterial) : null);
						htRoofSystem_0.LeanColumnSection = ((N3YMxyX5GMm != null && N3YMxyX5GMm != iqnMxx6LgOU) ? J7IMeMOVBed(N3YMxyX5GMm, ManualMaterial) : null);
						htRoofSystem_0.LeanConnections = XUgMx5hnIAe;
					}
					htRoofSystem_0.EdgeStartMm = Math.Max(0.0, uGbMlnSW06M(DLiMxventdc, "e1", 0.0));
					htRoofSystem_0.EdgeEndMm = Math.Max(0.0, uGbMlnSW06M(mYNMxBwFxL8, "e2", 200.0));
					htRoofSystem_0.MaxSpacingMm = Math.Max(300.0, uGbMlnSW06M(y4KMxGhSSQg, "Bước tối đa", 1500.0));
					string text = (rVmMxhZkaCi ?? string.Empty).Trim();
					if (!bool_83 || text.Length <= 0 || SteelModelConnectionGenerator.ybFMQyWSEND(text).Count != 0)
					{
						htRoofSystem_0.SpacingList = text;
						htRoofSystem_0.RowOverrides = TRCMxa8Xyjh.Select((HtRowOverride o) => new HtRowOverride
						{
							Index = o.Index,
							ShiftMm = o.ShiftMm
						}).ToList();
						htRoofSystem_0.Section = ((wenMxSR06ZM == null) ? null : J7IMeMOVBed(wenMxSR06ZM, ManualMaterial));
						htRoofSystem_0.FlipLip = D7ZMx8GWRKQ;
						htRoofSystem_0.Cleats = RubMxWpCn0n;
						htRoofSystem_0.SagRodLines = ((WriMxwltO1Y == "Tự động") ? (-1) : ((int)xE1MiAT3Tyu(WriMxwltO1Y, -1.0)));
						htRoofSystem_0.SagRodDiameterMm = Math.Max(8.0, uGbMlnSW06M(YEIMxQnl7Cl, "ĐK ty giằng", 12.0));
						htRoofSystem_0.OverhangStartMm = Math.Max(0.0, uGbMlnSW06M(pfaMx6TTfiq, "Vươn đầu", 0.0));
						htRoofSystem_0.OverhangEndMm = Math.Max(0.0, uGbMlnSW06M(OFFMxrlVS97, "Vươn cuối", 0.0));
						return;
					}
					throw new FormatException("Danh sách bước \"" + text + "\" không đúng cú pháp (vd: 1200 3*1400).");
				}
				throw new FormatException("Độ dốc phải trong khoảng 0 - 100 %.");
			}
			throw new FormatException("Vươn console canopy phải trong khoảng 500 - 8000 mm.");
		}
		throw new FormatException("Bề rộng mái phụ phải trong khoảng 1500 - 30000 mm.");
		double uGbMlnSW06M(string string_179, string string_180, double double_7)
		{
			if (bool_83)
			{
				return NwjMCWmaH5Z(string_179, string_180);
			}
			return xE1MiAT3Tyu(string_179, double_7);
		}
	}

	private void BCtMCsmPETG()
	{
		if (Model == null || ApplyCanopyCommand == null)
		{
			CnpPreview = null;
			return;
		}
		try
		{
			HtRoofSystem htRoofSystem = new HtRoofSystem();
			c5dMCnTNqQL(htRoofSystem, bool_83: false);
			LeanToPreviewData leanToPreviewData = LeanToCanopyGenerator.Preview(Model, htRoofSystem, out var error);
			if (leanToPreviewData != null)
			{
				leanToPreviewData.SelectedRow = MNnMxqLnemT;
			}
			CnpPreview = leanToPreviewData;
			HtSteelWorkspaceViewModel htSteelWorkspaceViewModel2 = this;
			string cnpStatus;
			if (leanToPreviewData == null)
			{
				cnpStatus = error;
			}
			else
			{
				cnpStatus = ((leanToPreviewData.Warning.Length <= 0) ? string.Format(CultureInfo.InvariantCulture, "{0} · {1} khoảng · {2} hàng xà gồ", leanToPreviewData.Title, leanToPreviewData.BayCount, leanToPreviewData.RowH.Count) : leanToPreviewData.Warning);
			}
			htSteelWorkspaceViewModel2.CnpStatus = cnpStatus;
		}
		catch (Exception ex)
		{
			CnpPreview = null;
			CnpStatus = "⚠ " + ex.Message;
		}
	}

	private void nhRMCHKbUu3()
	{
		string report = string.Empty;
		string aCoJEGMTnwn = null;
		Edit(CnpIsLean ? "Mái phụ theo mặt" : "Mái che canopy", () =>
		{
			HtRoofSystem htRoofSystem = AVvMLtdlwsI();
			if (htRoofSystem == null || htRoofSystem.Kind != CnpKindCode)
			{
				htRoofSystem = new HtRoofSystem
				{
					Kind = CnpKindCode
				};
			}
			c5dMCnTNqQL(htRoofSystem, bool_83: true);
			LeanToCanopyGenerator.qSkM0v3GvM4(Model, htRoofSystem, vxkMxuVDxXV);
			aCoJEGMTnwn = htRoofSystem.Id;
			report = LeanToCanopyGenerator.LastReport;
			return report;
		}, Array.Empty<string>());
		if (aCoJEGMTnwn != null)
		{
			fEHMxPPfxfN = aCoJEGMTnwn;
		}
		Dc1Mif1UTfq("CnpEditingText");
		if (report.Length > 0)
		{
			CnpStatus = report;
		}
	}

	private void VJKMCUoYgMo()
	{
		Edit("Xoá mái phụ / canopy", () =>
		{
			HtRoofSystem htRoofSystem = AVvMLtdlwsI();
			if (htRoofSystem == null)
			{
				return "Chưa chọn hệ mái phụ / canopy nào để xoá (chọn 1 cấu kiện của hệ trên 3D).";
			}
			RoofPurlinGenerator.pMHMrR3wfCi(Model, htRoofSystem);
			return "Đã xoá " + LeanToCanopyGenerator.Title(htRoofSystem) + " (khung, xà gồ, ty, con bọ, liên kết).";
		}, Array.Empty<string>());
		fEHMxPPfxfN = null;
		Dc1Mif1UTfq("CnpEditingText");
		BCtMCsmPETG();
	}

	private void cxqMCL0sIfA(HtRoofSystem htRoofSystem_0)
	{
		_003C_003Ec__DisplayClass344_0 CS_0024_003C_003E8__locals37 = new _003C_003Ec__DisplayClass344_0();
		CS_0024_003C_003E8__locals37.naRJEQEPyV7 = this;
		CS_0024_003C_003E8__locals37.LkvJE6tFiyQ = htRoofSystem_0;
		bool flag = CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.Kind == "LeanTo";
		CnpGridFrom = (CnpGridNames.Contains(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.GridFrom) ? CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.GridFrom : CnpGridNames.FirstOrDefault());
		CnpGridTo = (CnpGridNames.Contains(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.GridTo) ? CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.GridTo : CnpGridNames.LastOrDefault());
		CnpWidth = cmgMlHWRJLB(flag ? CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.LeanWidthMm : CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.CanopyProjectionMm);
		CnpHeight = cmgMlHWRJLB(flag ? CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.LeanEaveHeightMm : CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.CanopyHeightMm);
		CnpSlope = cmgMlHWRJLB((!flag) ? CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.CanopySlopePercent : CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.LeanSlopePercent);
		CnpOverhang = cmgMlHWRJLB(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.LeanOverhangMm);
		CnpMemberSection = CS_0024_003C_003E8__locals37.IfEJEhA8pKc((!flag) ? CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.CanopyBracketSection : CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.LeanRafterSection);
		CnpColumnSection = CS_0024_003C_003E8__locals37.IfEJEhA8pKc(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.LeanColumnSection);
		CnpConnections = CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.LeanConnections;
		CnpEdgeBeam = CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.CanopyEdgeBeam;
		CnpTie = CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.CanopyTieRod;
		CnpTieHeight = cmgMlHWRJLB(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.CanopyTieHeightMm);
		CnpTieDia = cmgMlHWRJLB(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.CanopyTieDiameterMm);
		CnpE1 = cmgMlHWRJLB(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.EdgeStartMm);
		CnpE2 = cmgMlHWRJLB(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.EdgeEndMm);
		CnpMaxSpacing = cmgMlHWRJLB(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.MaxSpacingMm);
		CnpSpacingList = CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.SpacingList ?? string.Empty;
		CnpPurlinSection = CnpPurlinSections.FirstOrDefault((SectionPreset o) => o.Label == CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.Section?.Name) ?? CnpPurlinSection;
		CnpFlipLip = CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.FlipLip;
		CnpCleats = CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.Cleats;
		CnpSag = ((CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.SagRodLines >= 0) ? CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.SagRodLines.ToString(CultureInfo.InvariantCulture) : "Tự động");
		CnpSagDia = cmgMlHWRJLB(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.SagRodDiameterMm);
		CnpExtStart = cmgMlHWRJLB(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.OverhangStartMm);
		CnpExtEnd = cmgMlHWRJLB(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.OverhangEndMm);
		TRCMxa8Xyjh.Clear();
		TRCMxa8Xyjh.AddRange(CS_0024_003C_003E8__locals37.LkvJE6tFiyQ.RowOverrides.Select((HtRowOverride o) => new HtRowOverride
		{
			Index = o.Index,
			ShiftMm = o.ShiftMm
		}));
	}

	private void NmTMCC0ak3P(bool bool_83)
	{
		NKlMCesxQPu(bool_83: true);
		HtRoofSystem htRoofSystem = Model?.RoofSystems.FirstOrDefault((HtRoofSystem htRoofSystem_0) => htRoofSystem_0.Kind == CnpKindCode && htRoofSystem_0.Wall == IphMLd3rxAr());
		l5sMxgMkKHG = true;
		try
		{
			if (htRoofSystem != null)
			{
				cxqMCL0sIfA(htRoofSystem);
			}
			else if (!bool_83)
			{
				TRCMxa8Xyjh.Clear();
			}
			else
			{
				VZmMCV06MTl();
			}
		}
		finally
		{
			l5sMxgMkKHG = false;
		}
		fEHMxPPfxfN = htRoofSystem?.Id;
		MNnMxqLnemT = -1;
		Dc1Mif1UTfq("CnpSelectedRow");
		Dc1Mif1UTfq("CnpSelectedRowText");
		Dc1Mif1UTfq("CnpEditingText");
		BCtMCsmPETG();
	}

	private void tOWMCiyA6IL()
	{
		if (Model == null || g0hMmTPaRrn.Count == 0)
		{
			return;
		}
		HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem htRoofSystem_0) => (htRoofSystem_0.Kind == "LeanTo" || htRoofSystem_0.Kind == "Canopy") && htRoofSystem_0.PartIds.Any((string string_179) => g0hMmTPaRrn.Contains(string_179)));
		if (htRoofSystem == null)
		{
			return;
		}
		l5sMxgMkKHG = true;
		try
		{
			CnpKind = ((htRoofSystem.Kind == "LeanTo") ? "Mái phụ (lean-to)" : "Mái che canopy");
			CnpWallOptions.Clear();
			string[] array = ((!(htRoofSystem.Kind == "LeanTo")) ? QM3MxjufgN2 : G37MxmCqHRL);
			foreach (string item in array)
			{
				CnpWallOptions.Add(item);
			}
			CnpWall = VssMLp6b6Jp(htRoofSystem.Kind, htRoofSystem.Wall);
			NKlMCesxQPu(bool_83: true);
			cxqMCL0sIfA(htRoofSystem);
		}
		finally
		{
			l5sMxgMkKHG = false;
		}
		fEHMxPPfxfN = htRoofSystem.Id;
		Dc1Mif1UTfq("CnpIsLean");
		Dc1Mif1UTfq("CnpIsCanopy");
		Dc1Mif1UTfq("CnpEditingText");
		StatusText = "Đang sửa " + LeanToCanopyGenerator.Title(htRoofSystem) + ". Sửa thông số rồi bấm 'Tạo / Cập nhật'.";
		BCtMCsmPETG();
	}

	private void NKlMCesxQPu(bool bool_83)
	{
		if (Model == null)
		{
			return;
		}
		List<string> list = WallGirtGenerator.HdiMXwisrbf(Model, IphMLd3rxAr());
		bool flag;
		if (flag = !CnpGridNames.SequenceEqual(list))
		{
			CnpGridNames.Clear();
			foreach (string item in list)
			{
				CnpGridNames.Add(item);
			}
		}
		if ((flag | bool_83) || sQGMx3Uvr4j == null || !CnpGridNames.Contains(sQGMx3Uvr4j))
		{
			sQGMx3Uvr4j = CnpGridNames.FirstOrDefault();
			Dc1Mif1UTfq("CnpGridFrom");
		}
		if ((flag | bool_83) || p7gMxZdnivA == null || !CnpGridNames.Contains(p7gMxZdnivA))
		{
			p7gMxZdnivA = CnpGridNames.LastOrDefault();
			Dc1Mif1UTfq("CnpGridTo");
		}
	}

	private void PlSMClmRo6A()
	{
		NKlMCesxQPu(bool_83: false);
		if (CnpPurlinSections.Count == 0 && PresetSections.Count > 0)
		{
			GZvMLFsPKyA();
		}
		if (fEHMxPPfxfN != null && AVvMLtdlwsI() == null)
		{
			fEHMxPPfxfN = null;
			Dc1Mif1UTfq("CnpEditingText");
		}
		BCtMCsmPETG();
	}

	public HtSteelWorkspaceViewModel(HtSteelRevitBridge? htSteelRevitBridge_1 = null)
	{
		nJKMxzSsppK = htSteelRevitBridge_1;
		bScMmJuEI5F = new List<FramePresetChoice>
		{
			new FramePresetChoice(FramePresetType.K01PortalHaiMai, "K01 · Không cột giữa 2 mái"),
			new FramePresetChoice(FramePresetType.K02HaiMaiLech, "K02 · Một cột giữa 2 mái"),
			new FramePresetChoice(FramePresetType.K03MotMaiDoc, "K03 · Không cột giữa 1 mái"),
			new FramePresetChoice(FramePresetType.K04NhieuNhip, "K04 · Hai cột giữa 2 mái"),
			new FramePresetChoice(FramePresetType.K05PortalMaiPhu, "K05 · Khung 2 mái + Mái phụ"),
			new FramePresetChoice(FramePresetType.K06KeoDan, "K06 · Kèo mái cong không cột giữa"),
			new FramePresetChoice(FramePresetType.K07CoCauTruc, "K07 · Nhà xưởng có Cầu trục"),
			new FramePresetChoice(FramePresetType.K08CoSanLung, "K08 · Nhà xưởng có Sàn lửng")
		};
		iujMmDm22dB = new List<CodeDisplayItem>
		{
			new CodeDisplayItem("VerticalInner", "PA1 · Bích đứng trong cột"),
			new CodeDisplayItem("HorizontalCap", "PA2 · Bích ngang đỉnh cột"),
			new CodeDisplayItem("DiagonalMiter", "PA3 · Bích chéo phân giác"),
			new CodeDisplayItem("PinnedSeat", "PA4 · Đỉnh cột liên kết khớp")
		};
		cGZMmnZCkKF = EaveVariants[0];
		RE3MmbHBcfk = new ObservableCollection<SectionPreset>
		{
			new SectionPreset("CT-I-(400-750)x250x8x14", 400.0, 750.0, 250.0, 8.0, 14.0),
			new SectionPreset("CT-I-(450-850)x250x8x14", 450.0, 850.0, 250.0, 8.0, 14.0),
			new SectionPreset("K1-I-(750-450)x250x8x12", 750.0, 450.0, 250.0, 8.0, 12.0),
			new SectionPreset("K2-I-(450-600)x240x8x12", 450.0, 600.0, 240.0, 8.0, 12.0),
			new SectionPreset("CDH-H250x175x7x11", 250.0, 250.0, 175.0, 7.0, 11.0),
			new SectionPreset("TC-H200x100x5.5x8", 200.0, 200.0, 100.0, 5.5, 8.0),
			new SectionPreset("I-300x150x6x8", 300.0, 300.0, 150.0, 6.0, 8.0),
			new SectionPreset("I-400x200x8x10", 400.0, 400.0, 200.0, 8.0, 10.0),
			new SectionPreset("I-500x200x8x12", 500.0, 500.0, 200.0, 8.0, 12.0),
			new SectionPreset("I-600x250x8x12", 600.0, 600.0, 250.0, 8.0, 12.0),
			new SectionPreset("XG-Z200x68x20x2.2", 200.0, 200.0, 68.0, 2.2, 2.5),
			new SectionPreset("XG-Z250x72x20x2.5", 250.0, 250.0, 72.0, 2.5, 2.5),
			new SectionPreset("XG-C200x65x20x2.0", 200.0, 200.0, 65.0, 2.0, 2.5),
			new SectionPreset("XG-C250x75x20x2.5", 250.0, 250.0, 75.0, 2.5, 2.5),
			new SectionPreset("GM-L75x75x6", 75.0, 75.0, 75.0, 6.0, 6.0),
			new SectionPreset("GC-L90x90x8", 90.0, 90.0, 90.0, 8.0, 8.0),
			new SectionPreset("TG-D12", 16.0, 16.0, 16.0, 12.0, 4.0),
			new SectionPreset("TG-D16", 20.0, 20.0, 20.0, 16.0, 4.0)
		};
		FheMmVrnUn1 = Presets[0];
		Model = new HtSteelModel
		{
			ProjectId = "HTSTEEL-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture),
			Name = "Nhà xưởng"
		};
		OYaMmQhHSsD = new RelayCommand((object object_2) =>
		{
			Generate(fit: true);
		});
		iYxMm6E9IQ1 = new RelayCommand((object object_2) =>
		{
			Undo();
		});
		ssKMcGwmj8y = new RelayCommand((object object_2) =>
		{
			Redo();
		});
		mhsMchTPgpI = new RelayCommand((object object_2) =>
		{
			cxkMCrMG9yK();
		});
		qRPMcwVAsBl = new RelayCommand((object object_2) =>
		{
			LDTMChs70BE();
		});
		YdvMcQbiULn = new RelayCommand((object object_2) =>
		{
			VpCMCGrtk2b();
		});
		RD5Mc6pexfG = new RelayCommand((object object_2) =>
		{
			fExMCJgbJUv(bool_83: false);
		});
		pqYMcrs98Pe = new RelayCommand((object object_2) =>
		{
			Host?.sjAhGp3iPbY();
		});
		tZRMcXB0M6W = new RelayCommand((object object_2) =>
		{
			fExMCJgbJUv(bool_83: true);
		});
		PM3Mc0BwPt5 = new RelayCommand((object object_2) =>
		{
			uvTMCbSGuQ9();
		});
		NwsMc2j8Nki = new RelayCommand((object object_2) =>
		{
			SelectionMode = (object_2 as string) ?? "component";
		});
		aQFMcf0Y4cF = new RelayCommand((object object_2) =>
		{
			PhGMCPmE7Fu(1, 0, 0);
		});
		P07McIZL39v = new RelayCommand((object object_2) =>
		{
			PhGMCPmE7Fu(0, 1, 0);
		});
		fTUMcyUKdvv = new RelayCommand((object object_2) =>
		{
			PhGMCPmE7Fu(0, 0, 1);
		});
		cnYMcSXvPmR = new RelayCommand((object object_2) =>
		{
			PhGMCPmE7Fu(-99, -99, 0);
		});
		fk8McWgiDt9 = new RelayCommand((object object_2) =>
		{
			Br7MCSvJEoM(bool_83: false);
		});
		jeYMc8yehXO = new RelayCommand((object object_2) =>
		{
			Br7MCSvJEoM(bool_83: true);
		});
		kBsMmIn8Klh = new RelayCommand((object object_2) =>
		{
			FuEMCy8ZVXf();
		});
		vcuMm2rqPxt = new RelayCommand((object object_2) =>
		{
			Host?.O2bhG1D376Y();
		});
		wLGMmfSC4IQ = new RelayCommand((object object_2) =>
		{
			Host?.dHGhG7yoOd5();
		});
		RoIMmyR7QEm = new RelayCommand((object object_2) =>
		{
			XkPMCImeAPD();
		});
		owHMmSyagbW = new RelayCommand((object object_2) =>
		{
			Host?.cmyhGO3MLSl();
		});
		ss7MmW1Jmbd = new RelayCommand((object object_2) =>
		{
			ManualAnchor = "Mép trên";
			Host?.ApKhGqrN6k6();
		});
		tw7Mm8qwxyN = new RelayCommand((object object_2) =>
		{
			ManualAnchor = "Mép trên";
			Host?.f36hGgEJaWe();
		});
		VJdMm5TL4MS = new RelayCommand((object object_2) =>
		{
			Host?.cTPhGaXjpjV();
		});
		gjRMmukdc8r = new RelayCommand((object object_2) =>
		{
			Host?.fd6hGKXiKVU();
		});
		aSLMm18dUZ0 = new RelayCommand((object object_2) =>
		{
			Host?.upAhGE8AHub();
		});
		iDOMm7TkDqd = new RelayCommand((object object_2) =>
		{
			Host?.IA8hG4SRJyI();
		});
		v2lMmOxNtSg = new RelayCommand((object object_2) =>
		{
			Host?.nGDhGoCJkED();
		});
		hCHMmql35bC = new RelayCommand((object object_2) =>
		{
			Host?.V36hGkhVaU3();
		});
		rtWMmgeS9Hu = new RelayCommand((object object_2) =>
		{
			Host?.WXahGApvX8D();
		});
		CLcMma6OSlM = new RelayCommand((object object_2) =>
		{
			Host?.FIBhGFSqqJF();
		});
		NMbMmKDKxcC = new RelayCommand((object object_2) =>
		{
			Host?.XMChGYyMxyg();
		});
		qjhMmEXYZEO = new RelayCommand((object object_2) =>
		{
			Host?.yDuhGdrTCRF();
		});
		lCFMm4Ji3uS = new RelayCommand((object object_2) =>
		{
			o3AMiL9MJL9();
		});
		ghvMmow1ABa = new RelayCommand((object object_2) =>
		{
			TUPMCk4Nc7L();
		});
		ztVMmkRQiot = new RelayCommand((object object_2) =>
		{
			Y7LMCANqOu8();
		});
		BHbMmA6xwtg = new RelayCommand((object object_2) =>
		{
			hQMMCFfWche();
		});
		yMlMmF15Anm = new RelayCommand((object object_2) =>
		{
			SIwMCYM7K05();
		});
		V4FMmYv0qSC = new RelayCommand((object object_2) =>
		{
			BX7MCp63gIT();
		});
		wyYMmdQr8v6 = new RelayCommand((object object_2) =>
		{
			CWNMCwsWkWe();
		});
		acqMmpfTUMN = new RelayCommand((object object_2) =>
		{
			tEjMCQsteL7();
		});
		RnTMmtvlkem = new RelayCommand((object object_2) =>
		{
			FxUMC632weJ();
		});
		mhYMmzWa6g3 = new RelayCommand((object object_2) =>
		{
			sNWMCtgXuqD();
		});
		plAMjVvI0OD = new RelayCommand((object object_2) =>
		{
			Kh8MCz710Is();
		});
		DDUMjn7UYXt = new RelayCommand((object object_2) =>
		{
			xQfMiVcFnor(-1);
		});
		P4iMjsbCet4 = new RelayCommand((object object_2) =>
		{
			xQfMiVcFnor(1);
		});
		GF7MjH8FMKR = new RelayCommand((object object_2) =>
		{
			FrameSubMode = (object_2 as string) ?? "template";
		});
		kupMjULpe7V = new RelayCommand((object object_2) =>
		{
			GQpMC7FCOiO(bool_83: false);
		});
		fJGMjLgSZfD = new RelayCommand((object object_2) =>
		{
			GQpMC7FCOiO(bool_83: true);
		});
		RSmMjC4rdpT = new RelayCommand((object object_2) =>
		{
			ruUMiCHFQlh();
		});
		NPJMjiTNV6S = new RelayCommand((object object_2) =>
		{
			Host?.nEGhhnI9XbY((object_2 as string) ?? "eave");
		});
		XJFMje3tK4V = new RelayCommand((object object_2) =>
		{
			KFTMCBLWkZ2(object_2 as string);
		});
		w13Mjl2K5TP = new RelayCommand((object object_2) =>
		{
			WorkspaceMode = (object_2 as string) ?? "frame";
		});
		F4FMjMZlLvx = new RelayCommand((object object_2) =>
		{
			NWoMimL5mq2();
		});
		WqqMj9rKdx1 = new RelayCommand((object object_2) =>
		{
			WsRMijw6daM();
		});
		Y2hMjx1F4Jg = new RelayCommand((object object_2) =>
		{
			At0MiNpGrYq();
		});
		YAiMjmAxKPy = new RelayCommand((object object_2) =>
		{
			YG4MiJDRTds();
		});
		QMQMjjfri7s = new RelayCommand((object object_2) =>
		{
			Vi5MiD643es();
		});
		tsnMjNV5qSn = new RelayCommand((object object_2) =>
		{
			q7OMibcMp85();
		});
		qgQMjcGkTAN = new RelayCommand((object object_2) =>
		{
			DrawingCategoryFilter = (object_2 as string) ?? "ALL";
		});
		rhoMjT4lYqg = new RelayCommand((object object_2) =>
		{
			pDgMivam06l();
		});
		EREMj36i9V1 = new RelayCommand((object object_2) =>
		{
			KlTMiBRT73v();
		});
		PvvMjZ42INs = new RelayCommand((object object_2) =>
		{
			picMiGgKbq8();
		});
		xQpMjPkE6mk = new RelayCommand((object object_2) =>
		{
			JdGMihtmVGo();
		});
		wWAMjRveCdm = new RelayCommand((object object_2) =>
		{
			yBnMiwBdAHf();
		});
		W4nMjJXvpK9 = new RelayCommand((object object_2) =>
		{
			JSSMiQIeygW();
		});
		KUsMjDW1yT7 = new RelayCommand((object object_2) =>
		{
			IumMi6hm2Vj();
		});
		Cq8MmrZ1Epv = new RelayCommand((object object_2) =>
		{
			Host?.n1IhG5Joncu((object_2 as string) ?? "iso");
		});
		BjgMmXStlIq = new RelayCommand((object object_2) =>
		{
			Host?.yIJhGuiKTge(bool_0: false);
		});
		GSNMm0V0RDn = new RelayCommand((object object_2) =>
		{
			Host?.yIJhGuiKTge(bool_0: true);
		});
		AlYMjb2sVY9 = new RelayCommand((object object_2) =>
		{
			Host?.esKhhsykV9X();
		});
		Nm6Mjvij703 = new RelayCommand((object object_2) =>
		{
			Host?.oCLhhH4TIo7();
		});
		hKEMjBBxPiP = new RelayCommand((object object_2) =>
		{
			Host?.dl9hhUqvsXd();
		});
		g2dMjGJsaiq = new RelayCommand((object object_2) =>
		{
			Host?.w6yhhLv3RkF();
		});
		n5AMjhefNyU = new RelayCommand((object object_2) =>
		{
			Host?.IjUhhC1jIic();
		});
		isqMjwIGSbD = new RelayCommand((object object_2) =>
		{
			SrTMiZ390D0();
		});
		IxtMjQ0pD98 = new RelayCommand((object object_2) =>
		{
			UfvMiPgNHki();
		});
		ReMMj6kPZLq = new RelayCommand((object object_2) =>
		{
			Host?.zMChhmwWfjt();
		});
		nyUMjrGxmb3 = new RelayCommand((object object_2) =>
		{
			Active2DTool = "select";
			Host?.eJuhhiRuQTQ("select");
		});
		DpfMjXKqThT = new RelayCommand((object object_2) =>
		{
			Active2DTool = "dimh";
			Host?.eJuhhiRuQTQ("dimH");
		});
		llqMj00Ijug = new RelayCommand((object object_2) =>
		{
			Active2DTool = "dimv";
			Host?.eJuhhiRuQTQ("dimV");
		});
		MwhMj2dMScb = new RelayCommand((object object_2) =>
		{
			Active2DTool = "dima";
			Host?.eJuhhiRuQTQ("dimA");
		});
		o8YMjfioRsr = new RelayCommand((object object_2) =>
		{
			Active2DTool = "tagpart";
			Host?.eJuhhiRuQTQ("tagPart");
		});
		FjeMjIncf8j = new RelayCommand((object object_2) =>
		{
			Active2DTool = "tagweld";
			Host?.eJuhhiRuQTQ("tagWeld");
		});
		r8HMjyQWIlv = new RelayCommand((object object_2) =>
		{
			Active2DTool = "section";
			Host?.eJuhhiRuQTQ("section");
		});
		ckYMjStdqgr = new RelayCommand((object object_2) =>
		{
			Active2DTool = "detail";
			Host?.eJuhhiRuQTQ("detail");
		});
		BNhMjW9ToKO = new RelayCommand((object object_2) =>
		{
			Active2DTool = "level";
			Host?.eJuhhiRuQTQ("level");
		});
		WDMMj8jDlem = new RelayCommand((object object_2) =>
		{
			Active2DTool = "text";
			Host?.eJuhhiRuQTQ("text");
		});
		B0AMj5lCITg = new RelayCommand((object object_2) =>
		{
			Host?.LTAhhetewYZ((object_2 as string) ?? "left");
		});
		af8MjuduLTk = new RelayCommand((object object_2) =>
		{
			Host?.EUehhMsKux5(Selected2DAnnotationText);
		});
		TYYMj1EZBOU = new RelayCommand((object object_2) =>
		{
			Host?.c0shh98BLIb();
		});
		qZQMj7bvTuh = new RelayCommand((object object_2) =>
		{
			Host?.idBhhxr8874();
		});
		XQGMTfe6yiN = new RelayCommand((object object_2) =>
		{
			Save();
		});
		WYlMTID1FuK = new RelayCommand((object object_2) =>
		{
			Open();
		});
		gtAMCxhh10q();
		ssXMCjhEvrI();
		hj9MCM3Oi66();
		UgvMiIefSTt();
		vqqMenTMVXP();
		cq9MeiGfAaB();
		lvNMeROIPeQ();
		DCTMLAKqewZ();
		LpoML83DGUI();
		if (!gPnMi0Ulrhc())
		{
			Generate(fit: false);
		}
	}

	private void hj9MCM3Oi66()
	{
		ManualRoleOptions = new List<CodeDisplayItem>
		{
			new CodeDisplayItem("Column", "Cột chính (Column)"),
			new CodeDisplayItem("GableColumn", "Cột đầu hồi (Gable Column)"),
			new CodeDisplayItem("Rafter", "Kèo mái (Rafter)"),
			new CodeDisplayItem("Beam", "Dầm chính / Dầm khung (Beam)"),
			new CodeDisplayItem("CraneBeam", "Dầm cầu trục (Crane Beam)"),
			new CodeDisplayItem("MezzanineBeam", "Dầm sàn lửng (Mezzanine Beam)"),
			new CodeDisplayItem("MezzanineColumn", "Cột sàn lửng (Mezzanine Col)"),
			new CodeDisplayItem("Purlin", "Xà gồ mái Z (Purlin)"),
			new CodeDisplayItem("Girt", "Xà gồ tường C (Girt)"),
			new CodeDisplayItem("TieStrut", "Thanh chống dọc nhà (Tie Strut)"),
			new CodeDisplayItem("Bracing", "Giằng mái / Giằng cột (Bracing)"),
			new CodeDisplayItem("SagRod", "Ty giằng xà gồ (Sag Rod)")
		};
		XaIMNmswJFK = ManualRoleOptions[0];
		CjnMNjQ8Kfj = PresetSections.FirstOrDefault();
		ManualRafterStyleOptions = new List<CodeDisplayItem>
		{
			new CodeDisplayItem("Tapered3", "Vát nách K1 + Vát đỉnh K2 (PEB chuẩn)"),
			new CodeDisplayItem("HaunchOnly", "Vát nách K1 + Đều K2 (Haunch + Uniform)"),
			new CodeDisplayItem("UniformI", "Kèo I đều suốt nhịp (Hot-rolled / I đều)"),
			new CodeDisplayItem("SingleSlope", "Kèo 1 mái dốc (Mono-pitch / Lean-to)"),
			new CodeDisplayItem("Direct2Pt", "Kèo thẳng qua 2 điểm (Direct 2-Point)")
		};
		fpHMN0LoRuV = ManualRafterStyleOptions[0];
		ManualConnectionOptions = new List<CodeDisplayItem>
		{
			new CodeDisplayItem("AUTO", "Tự động theo 2 cấu kiện (Auto)"),
			new CodeDisplayItem("PEB_EAVE_MOMENT", "Nách khung Cột – Kèo (PEB Eave Moment + Cutback)"),
			new CodeDisplayItem("PEB_APEX_SPLICE", "Đỉnh kèo 2 mái (PEB Apex Splice + Sườn)"),
			new CodeDisplayItem("PEB_RAFTER_SPLICE", "Nối kèo / dầm I bằng bích (PEB Rafter Splice)"),
			new CodeDisplayItem("PEB_BASE_PLATE", "Bản đế chân cột + Bu lông neo (PEB Base Plate)"),
			new CodeDisplayItem("PEB_GABLE_PIN", "Đỉnh cột đầu hồi liên kết khớp (PEB Gable Pin)"),
			new CodeDisplayItem("PEB_BRACE_GUSSET", "Bản mã giằng chữ X / Giằng cột (PEB Gusset)"),
			new CodeDisplayItem("PEB_PURLIN_CLEAT", "Con bọ xà gồ mái + Bản mã (PEB Purlin Cleat)"),
			new CodeDisplayItem("PEB_GIRT_CLEAT", "Con bọ xà gồ tường + Bản mã (PEB Girt Cleat)"),
			new CodeDisplayItem("PEB_TIESTRUT_CONN", "Liên kết thanh chống dọc nhà (PEB Tie Strut)"),
			new CodeDisplayItem("GenericSample", "Mẫu đang chọn trong Thư viện 85 Liên kết")
		};
		KSVMNImFZ4R = ManualConnectionOptions[0];
	}

	private void A0NMC9jK5Dl(string string_179)
	{
		string GpPJE0OTv3o = "CT-I-(400-750)x250x8x14";
		if (string_179 != null)
		{
			switch (string_179.Length)
			{
			case 6:
				switch (string_179[0])
				{
				case 'S':
					if (string_179 == "SagRod")
					{
						ManualMark = "SR";
						GpPJE0OTv3o = "TG-D12";
						ManualAnchor = "Tâm";
						ManualRotDeg = "0";
					}
					break;
				case 'R':
					if (string_179 == "Rafter")
					{
						ManualMark = "R";
						GpPJE0OTv3o = "K1-I-(750-450)x250x8x12";
						ManualAnchor = "Mép trên";
						ManualRotDeg = "0";
					}
					break;
				case 'C':
					if (string_179 == "Column")
					{
						ManualMark = "C";
						GpPJE0OTv3o = "CT-I-(400-750)x250x8x14";
						ManualAnchor = "Mép dưới";
						ManualRotDeg = "-90";
					}
					break;
				case 'P':
					if (string_179 == "Purlin")
					{
						ManualMark = "P";
						GpPJE0OTv3o = "XG-Z200x68x20x2.2";
						ManualAnchor = "Mép dưới";
						ManualRotDeg = "0";
					}
					break;
				}
				break;
			case 4:
			{
				char c = string_179[0];
				if (c == 'B')
				{
					if (string_179 == "Beam")
					{
						ManualMark = "B";
						GpPJE0OTv3o = "I-400x200x8x10";
						ManualAnchor = "Mép trên";
						ManualRotDeg = "0";
					}
				}
				else if (c == 'G' && string_179 == "Girt")
				{
					ManualMark = "G";
					GpPJE0OTv3o = "XG-C200x65x20x2.0";
					ManualAnchor = "Tâm";
					ManualRotDeg = "0";
				}
				break;
			}
			case 9:
				if (string_179 == "CraneBeam")
				{
					ManualMark = "CB";
					GpPJE0OTv3o = "I-500x200x8x12";
					ManualAnchor = "Mép trên";
					ManualRotDeg = "0";
				}
				break;
			case 8:
				if (string_179 == "TieStrut")
				{
					ManualMark = "TS";
					GpPJE0OTv3o = "TC-H200x100x5.5x8";
					ManualAnchor = "Tâm";
					ManualRotDeg = "0";
				}
				break;
			case 7:
				if (string_179 == "Bracing")
				{
					ManualMark = "BR";
					GpPJE0OTv3o = "GM-L75x75x6";
					ManualAnchor = "Tâm";
					ManualRotDeg = "0";
				}
				break;
			case 15:
				if (string_179 == "MezzanineColumn")
				{
					ManualMark = "MC";
					GpPJE0OTv3o = "CDH-H250x175x7x11";
					ManualAnchor = "Tâm";
					ManualRotDeg = "0";
				}
				break;
			case 11:
				if (string_179 == "GableColumn")
				{
					ManualMark = "GC";
					GpPJE0OTv3o = "CDH-H250x175x7x11";
					ManualAnchor = "Tâm";
					ManualRotDeg = "0";
				}
				break;
			case 13:
				if (string_179 == "MezzanineBeam")
				{
					ManualMark = "MB";
					GpPJE0OTv3o = "I-400x200x8x10";
					ManualAnchor = "Mép trên";
					ManualRotDeg = "0";
				}
				break;
			}
		}
		SectionPreset sectionPreset = PresetSections.FirstOrDefault((SectionPreset s) => string.Equals(s.Label, GpPJE0OTv3o, StringComparison.OrdinalIgnoreCase));
		if (sectionPreset != null)
		{
			SelectedManualSectionPreset = sectionPreset;
		}
	}

	private void gtAMCxhh10q()
	{
		BoltSymbolStyleOptions = new List<CodeDisplayItem>
		{
			new CodeDisplayItem("CrossCircle", "Vòng tròn + Chữ thập (+) Tekla"),
			new CodeDisplayItem("DoubleCircle", "2 Vòng đồng tâm + Chữ thập (+)"),
			new CodeDisplayItem("CrossOnly", "Chỉ tâm Chữ thập (+) mảnh")
		};
		exPMcHmBspZ = BoltSymbolStyleOptions[0];
		DimTickStyleOptions = new List<CodeDisplayItem>
		{
			new CodeDisplayItem("Slash", "Gạch chéo 45° (Tekla / ISO)"),
			new CodeDisplayItem("Arrow", "Mũi tên tam giác (CAD)"),
			new CodeDisplayItem("Dot", "Chấm tròn tâm (Dot)")
		};
		FGOMcU0nAlB = DimTickStyleOptions[0];
		TagFrameStyleOptions = new List<CodeDisplayItem>
		{
			new CodeDisplayItem("Underline", "Gạch chân nhánh ngang Leader"),
			new CodeDisplayItem("Box", "Khung chữ nhật bao nhãn (Box)"),
			new CodeDisplayItem("Capsule", "Khung bo tròn hai đầu (Capsule)")
		};
		jXtMcLxBA1d = TagFrameStyleOptions[0];
	}

	public void AreMCmWtEyk()
	{
		ShopDrawingSheet yxWMjtOKuee = YxWMjtOKuee;
		FilteredDrawingSheets.Clear();
		string text = (tCwMN1w633U ?? string.Empty).Trim();
		foreach (ShopDrawingSheet drawingSheet in DrawingSheets)
		{
			if ((!(K3IMNui1kYQ != "ALL") || string.Equals(drawingSheet.DrawingCategory, K3IMNui1kYQ, StringComparison.OrdinalIgnoreCase)) && (text.Length <= 0 || drawingSheet.DisplayLabel.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || drawingSheet.SheetTitle.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || drawingSheet.Mark.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				FilteredDrawingSheets.Add(drawingSheet);
			}
		}
		if (yxWMjtOKuee != null && FilteredDrawingSheets.Contains(yxWMjtOKuee))
		{
			SelectedDrawingSheet = yxWMjtOKuee;
		}
		else if (FilteredDrawingSheets.Count > 0)
		{
			SelectedDrawingSheet = FilteredDrawingSheets[0];
		}
	}

	private void ssXMCjhEvrI()
	{
		List<string> list = new List<string> { "Tất cả" };
		list.AddRange(ConnectionSampleCatalog.Catalog.Select((ConnectionSample c) => c.Category).Distinct());
		ConnectionCategories = list;
		HtwMCNRVwJc();
	}

	private void HtwMCNRVwJc()
	{
		FilteredConnections.Clear();
		string text = (PIgMcMfsZ4D ?? string.Empty).Trim();
		foreach (ConnectionSample item in ConnectionSampleCatalog.Catalog)
		{
			if ((!(gN6MclTa5iy != "Tất cả") || string.Equals(item.Category, gN6MclTa5iy, StringComparison.Ordinal)) && (text.Length <= 0 || item.DisplayText.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || item.Category.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				FilteredConnections.Add(item);
			}
		}
		if (ABTMc9viGWe == null || !FilteredConnections.Contains(ABTMc9viGWe))
		{
			SelectedConnectionSample = FilteredConnections.FirstOrDefault();
		}
	}

	private bool LA1MCc4FEKx(ref string string_179, string string_180, [CallerMemberName] string? name = null)
	{
		if (!LHCMTX9pn9v && !string.IsNullOrEmpty(name))
		{
			MUeMT0Ao5NL.Add(name);
		}
		return Set(ref string_179, string_180, name);
	}

	private List<HtPart> pbBMCT2prog()
	{
		List<HtPart> list = SelectedParts.ToList();
		if (list.Count > 1)
		{
			HashSet<string> FL4JqWMiyY7 = new HashSet<string>(Model.Components.SelectMany((HtConnectionComponent c) => c.PartIds), StringComparer.Ordinal);
			List<HtPart> list2 = list.Where((HtPart p) => (p.Kind == HtPartKind.Column || p.Kind == HtPartKind.Beam) && !FL4JqWMiyY7.Contains(p.Id)).ToList();
			if (list2.Count <= 0)
			{
				List<HtPart> list3 = list.Where((HtPart p) => !FL4JqWMiyY7.Contains(p.Id)).ToList();
				if (list3.Count > 0)
				{
					return list3;
				}
				return list;
			}
			return list2;
		}
		return list;
	}

	private string Single(Func<HtPart, string> pick)
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			List<HtPart> list = pbBMCT2prog();
			if (list.Count != 1)
			{
				List<string> list2 = list.Select(pick).Distinct().ToList();
				if (list2.Count == 1)
				{
					return list2[0];
				}
				return "<nhiều giá trị>";
			}
			return pick(list[0]);
		}
		return "-";
	}

	public void C6RMC3gLnb8(IReadOnlyCollection<string> ireadOnlyCollection_1)
	{
		g0hMmTPaRrn = ireadOnlyCollection_1 ?? Array.Empty<string>();
		k40MCZpn7Ht();
		string[] array = new string[16]
		{
			"SelectedTitle", "SelectedRole", "SelectedProfile", "SelectedMaterial", "SelectedLength", "SelectedWeight", "SelectedId", "SelectedAssembly", "SelectedPoints", "HasSelection",
			"SelectedRoleDisplay", "SelectedRoleBrush", "HasSelectedComponent", "SelectedComponentTitle", "SelectedComponentCode", "SelectedComponentInputs"
		};
		foreach (string name in array)
		{
			Dc1Mif1UTfq(name);
		}
		VpCMCGrtk2b();
		Dc1Mif1UTfq("Selection");
		Dc1Mif1UTfq("SelectionText");
		if (g0hMmTPaRrn.Count <= 1)
		{
			return;
		}
		List<HtPart> list = SelectedParts.ToList();
		double num = list.Sum((HtPart p) => p.WeightKg);
		if (!(LhwMcB9L2mX == "assembly"))
		{
			if (LhwMcB9L2mX == "frame" && list.Count > 0)
			{
				double tnQJq1TsewQ = list.Average((HtPart p) => 0.5 * (p.Start.Y + p.End.Y));
				HtGridLine htGridLine = Model.Grids.FirstOrDefault((HtGridLine g) => !(Math.Abs(g.Start.Y - g.End.Y) >= 10.0) && Math.Abs(g.Start.Y - tnQJq1TsewQ) < 600.0);
				string arg = ((htGridLine == null) ? string.Format(CultureInfo.InvariantCulture, "Y={0:0}mm", tnQJq1TsewQ) : ("Trục " + htGridLine.Label));
				StatusText = string.Format(CultureInfo.InvariantCulture, "Đã chọn Khung ngang [{0}] · {1} chi tiết (Cột + Kèo + Bản mã + Bu lông + Đường hàn) · Tổng KL: {2:N1} kg.", arg, list.Count, num);
			}
			return;
		}
		List<string> WWwJq5ArU8y = (from p in list
			select p.AssemblyId into a
			where !string.IsNullOrEmpty(a) && a != "SITE:BOLTS"
			select a).Distinct().ToList();
		if (WWwJq5ArU8y.Count != 1)
		{
			return;
		}
		HtAssembly htAssembly = Model.Assemblies.FirstOrDefault((HtAssembly a) => a.Id == WWwJq5ArU8y[0]);
		HtPart htPart = ((htAssembly == null) ? null : Model.FindPart(htAssembly.MainPartId));
		int num2 = Enumerable.Count(list, (HtPart p) => p.Role == "Plate");
		int num3 = Enumerable.Count(list, (HtPart p) => p.Role == "Weld");
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		object[] array2 = new object[6];
		object obj;
		if (htAssembly != null)
		{
			obj = htAssembly.Mark;
			if (obj != null)
			{
				goto IL_02cd;
			}
		}
		else
		{
			obj = null;
		}
		obj = WWwJq5ArU8y[0];
		goto IL_02cd;
		IL_02e4:
		object obj2;
		array2[1] = obj2;
		object obj3;
		if (htPart != null)
		{
			HtISection? section = htPart.Section;
			if (section != null)
			{
				obj3 = section.Name;
				if (obj3 != null)
				{
					goto IL_03ed;
				}
			}
			else
			{
				obj3 = null;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "-";
		goto IL_03ed;
		IL_02cd:
		array2[0] = obj;
		if (htPart != null)
		{
			obj2 = htPart.Mark;
			if (obj2 != null)
			{
				goto IL_02e4;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "-";
		goto IL_02e4;
		IL_03ed:
		array2[2] = obj3;
		array2[3] = num2;
		array2[4] = num3;
		array2[5] = num;
		StatusText = string.Format(invariantCulture, "Đã chọn Tổ hợp hàn [{0}] · Thanh chính: {1} ({2}) + {3} bản mã/con bọ + {4} đường hàn · Tổng KL: {5:N1} kg.", array2);
	}

	private void k40MCZpn7Ht()
	{
		vJ1Mc5omvME = null;
		if (g0hMmTPaRrn.Count > 0 && Model.Components.Count > 0)
		{
			HashSet<string> J9RJqaCR7dC = new HashSet<string>(g0hMmTPaRrn, StringComparer.Ordinal);
			HashSet<string> LWCJqgT8k7I = new HashSet<string>(Model.Components.SelectMany((HtConnectionComponent c) => c.PartIds), StringComparer.Ordinal);
			if (!SelectedParts.Any((HtPart p) => (p.Kind == HtPartKind.Column || p.Kind == HtPartKind.Beam) && !LWCJqgT8k7I.Contains(p.Id)) || LhwMcB9L2mX == "component")
			{
				vJ1Mc5omvME = Model.Components.FirstOrDefault((HtConnectionComponent c) => c.PartIds.Any((string pid) => J9RJqaCR7dC.Contains(pid)));
			}
		}
		if (vJ1Mc5omvME == null)
		{
			return;
		}
		ypCMcuDGGSc = true;
		try
		{
			t3rMc1AwQeW.Clear();
			if (vJ1Mc5omvME.Kind == "EaveMoment")
			{
				foreach (CodeDisplayItem eaveVariant in EaveVariants)
				{
					t3rMc1AwQeW.Add(eaveVariant);
				}
			}
			else if (vJ1Mc5omvME.Kind == "BasePlate")
			{
				t3rMc1AwQeW.Add(new CodeDisplayItem("MomentStiffened", "PA1 · Chân cột ngàm 4 sườn"));
				t3rMc1AwQeW.Add(new CodeDisplayItem("FlangeStiffened", "PA2 · Chân cột 2 sườn cánh"));
				t3rMc1AwQeW.Add(new CodeDisplayItem("PinnedBase", "PA3 · Chân cột liên kết khớp"));
			}
			else if (vJ1Mc5omvME.Kind == "GirtCleat" || vJ1Mc5omvME.ComponentCode == "PEB_GIRT_CLEAT")
			{
				t3rMc1AwQeW.Add(new CodeDisplayItem("AutoCZ", "PA1 · Tự động theo hướng C/Z (Có sườn)"));
				t3rMc1AwQeW.Add(new CodeDisplayItem("AutoCZNoStiff", "PA2 · Tự động theo hướng C/Z (Không sườn)"));
				t3rMc1AwQeW.Add(new CodeDisplayItem("TopSide", "PA3 · Đặt con bọ phía Trên (+Z) · Xà gồ úp"));
				t3rMc1AwQeW.Add(new CodeDisplayItem("BottomSide", "PA4 · Đặt con bọ phía Dưới (-Z) · Xà gồ ngửa"));
				t3rMc1AwQeW.Add(new CodeDisplayItem("OppositeSide", "PA5 · Đặt bản mã mặt trong (Không sườn)"));
			}
			else if (vJ1Mc5omvME.Kind == "PurlinCleat" || vJ1Mc5omvME.ComponentCode == "PEB_PURLIN_CLEAT")
			{
				t3rMc1AwQeW.Add(new CodeDisplayItem("AutoCZ", "PA1 · Tự động theo hướng C/Z (Có sườn)"));
				t3rMc1AwQeW.Add(new CodeDisplayItem("AutoCZNoStiff", "PA2 · Tự động theo hướng C/Z (Không sườn)"));
				t3rMc1AwQeW.Add(new CodeDisplayItem("UpslopeSide", "PA3 · Đặt con bọ phía Đỉnh mái"));
				t3rMc1AwQeW.Add(new CodeDisplayItem("DownslopeSide", "PA4 · Đặt con bọ phía Máng xối"));
			}
			else if (!(vJ1Mc5omvME.Kind == "TieStrutConn") && !(vJ1Mc5omvME.ComponentCode == "PEB_TIESTRUT_CONN"))
			{
				if (vJ1Mc5omvME.Kind == "GenericSample" || vJ1Mc5omvME.ComponentCode.StartsWith("LK", StringComparison.OrdinalIgnoreCase))
				{
					t3rMc1AwQeW.Add(new CodeDisplayItem("Standard", "PA1 · Chuẩn theo mẫu thư viện"));
					t3rMc1AwQeW.Add(new CodeDisplayItem("FlipX", "PA2 · Đảo hướng liên kết đối xứng"));
					t3rMc1AwQeW.Add(new CodeDisplayItem("FlipZ", "PA3 · Lật mặt Trên / Dưới"));
					t3rMc1AwQeW.Add(new CodeDisplayItem("NoStiffener", "PA4 · Lược bỏ sườn phụ"));
				}
				else
				{
					t3rMc1AwQeW.Add(new CodeDisplayItem("Standard", "PA1 · Liên kết tiêu chuẩn"));
				}
			}
			else
			{
				t3rMc1AwQeW.Add(new CodeDisplayItem("Standard", "PA1 · Bản mã đầu thanh tiêu chuẩn"));
				t3rMc1AwQeW.Add(new CodeDisplayItem("Stiffened", "PA2 · Có sườn tăng cứng"));
			}
			string C5yJq45EdIF = ((!string.IsNullOrWhiteSpace(vJ1Mc5omvME.Variant)) ? vJ1Mc5omvME.Variant : t3rMc1AwQeW[0].Code);
			CctMc7cpUNY = t3rMc1AwQeW.FirstOrDefault((CodeDisplayItem o) => string.Equals(o.Code, C5yJq45EdIF, StringComparison.Ordinal)) ?? t3rMc1AwQeW[0];
			Dc1Mif1UTfq("SelectedCompVariant");
			CompEndPlateThk = vJ1Mc5omvME.EndPlateThicknessMm.ToString("0.#", CultureInfo.InvariantCulture);
			CompEndPlateWid = vJ1Mc5omvME.EndPlateWidthMm.ToString("0", CultureInfo.InvariantCulture);
			CompStiffenerThk = vJ1Mc5omvME.StiffenerThicknessMm.ToString("0.#", CultureInfo.InvariantCulture);
			CompStiffenerWid = vJ1Mc5omvME.StiffenerWidthMm.ToString("0", CultureInfo.InvariantCulture);
			CompChamferOuter = vJ1Mc5omvME.ChamferOuterMm.ToString("0", CultureInfo.InvariantCulture);
			CompChamferInner = vJ1Mc5omvME.ChamferInnerMm.ToString("0", CultureInfo.InvariantCulture);
			CompBoltDia = vJ1Mc5omvME.BoltDiameterMm.ToString("0", CultureInfo.InvariantCulture);
			CompBoltRows = vJ1Mc5omvME.BoltRows.ToString(CultureInfo.InvariantCulture);
			CompBoltCols = vJ1Mc5omvME.BoltCols.ToString(CultureInfo.InvariantCulture);
			CompBoltPitch = vJ1Mc5omvME.BoltPitchMm.ToString("0", CultureInfo.InvariantCulture);
			CompBoltGauge = vJ1Mc5omvME.BoltGaugeMm.ToString("0", CultureInfo.InvariantCulture);
			CompBoltGrade = ((!string.IsNullOrWhiteSpace(vJ1Mc5omvME.BoltGrade)) ? vJ1Mc5omvME.BoltGrade : "10.9");
			CompExtensionMm = vJ1Mc5omvME.ExtensionMm.ToString("0", CultureInfo.InvariantCulture);
			CompTopExtMm = vJ1Mc5omvME.TopExtensionMm.ToString("0", CultureInfo.InvariantCulture);
			CompIncludeCap = vJ1Mc5omvME.IncludeCapPlate;
			CompIncludeHaunch = vJ1Mc5omvME.IncludeHaunch;
			CompIncludeTransStiff = vJ1Mc5omvME.IncludeTransverseStiffener;
			CompIncludeDiagStiff = vJ1Mc5omvME.IncludeDiagonalStiffener;
			CompIncludeWebStiff = vJ1Mc5omvME.IncludeWebStiffener;
			CompIncludeWelds = vJ1Mc5omvME.IncludeWelds;
			CompWeldSize = ((vJ1Mc5omvME.WeldSizeMm <= 0.5) ? 6.0 : vJ1Mc5omvME.WeldSizeMm).ToString("0.#", CultureInfo.InvariantCulture);
			l2uMTLB5daD = vJ1Mc5omvME.ExtraStiffenerPairs;
			KRNMTC0BVqq = vJ1Mc5omvME.ExtraPlateCount;
			Dc1Mif1UTfq("CompExtraSummary");
		}
		finally
		{
			ypCMcuDGGSc = false;
		}
	}

	private void PhGMCPmE7Fu(int int_10, int int_11, int int_12)
	{
		if (vJ1Mc5omvME != null)
		{
			if (int_10 > -50)
			{
				l2uMTLB5daD = Math.Max(0, Math.Min(6, l2uMTLB5daD + int_10));
			}
			else
			{
				l2uMTLB5daD = 0;
			}
			if (int_11 > -50)
			{
				KRNMTC0BVqq = Math.Max(0, Math.Min(6, KRNMTC0BVqq + int_11));
			}
			else
			{
				KRNMTC0BVqq = 0;
			}
			if (int_12 != 0)
			{
				int num = Math.Max(1, (int)Math.Round(NwjMCWmaH5Z(CompBoltRows, "Số hàng BL")));
				CompBoltRows = Math.Max(1, Math.Min(12, num + int_12)).ToString(CultureInfo.InvariantCulture);
			}
			Dc1Mif1UTfq("CompExtraSummary");
			fExMCJgbJUv(bool_83: false);
		}
	}

	public void WBXMCRtuN87(HtConnectionComponent htConnectionComponent_1)
	{
		if (htConnectionComponent_1 != null)
		{
			if (CctMc7cpUNY != null)
			{
				htConnectionComponent_1.Variant = CctMc7cpUNY.Code;
			}
			htConnectionComponent_1.EndPlateThicknessMm = Math.Max(4.0, NwjMCWmaH5Z(CompEndPlateThk, "Dày bản bích"));
			htConnectionComponent_1.EndPlateWidthMm = Math.Max(0.0, NwjMCWmaH5Z(CompEndPlateWid, "Rộng bản bích"));
			htConnectionComponent_1.StiffenerThicknessMm = Math.Max(4.0, NwjMCWmaH5Z(CompStiffenerThk, "Dày sườn"));
			htConnectionComponent_1.StiffenerWidthMm = Math.Max(0.0, NwjMCWmaH5Z(CompStiffenerWid, "Rộng sườn"));
			htConnectionComponent_1.ChamferOuterMm = Math.Max(0.0, NwjMCWmaH5Z(CompChamferOuter, "Vát ngoài"));
			htConnectionComponent_1.ChamferInnerMm = Math.Max(0.0, NwjMCWmaH5Z(CompChamferInner, "Vát trong"));
			htConnectionComponent_1.BoltDiameterMm = Math.Max(10.0, NwjMCWmaH5Z(CompBoltDia, "ĐK Bu lông"));
			htConnectionComponent_1.BoltRows = Math.Max(1, Math.Min(12, (int)Math.Round(NwjMCWmaH5Z(CompBoltRows, "Số hàng BL"))));
			htConnectionComponent_1.BoltCols = Math.Max(1, Math.Min(6, (int)Math.Round(NwjMCWmaH5Z(CompBoltCols, "Số cột BL"))));
			htConnectionComponent_1.BoltPitchMm = Math.Max(0.0, NwjMCWmaH5Z(CompBoltPitch, "Bước BL p"));
			htConnectionComponent_1.BoltGaugeMm = Math.Max(0.0, NwjMCWmaH5Z(CompBoltGauge, "Khoảng BL g"));
			htConnectionComponent_1.BoltGrade = (string.IsNullOrWhiteSpace(CompBoltGrade) ? "10.9" : CompBoltGrade.Trim());
			htConnectionComponent_1.ExtensionMm = Math.Max(20.0, NwjMCWmaH5Z(CompExtensionMm, "Độ vươn dưới"));
			htConnectionComponent_1.TopExtensionMm = Math.Max(10.0, NwjMCWmaH5Z(CompTopExtMm, "Độ vươn trên"));
			htConnectionComponent_1.IncludeCapPlate = CompIncludeCap;
			htConnectionComponent_1.IncludeHaunch = CompIncludeHaunch;
			htConnectionComponent_1.IncludeTransverseStiffener = CompIncludeTransStiff;
			htConnectionComponent_1.IncludeDiagonalStiffener = CompIncludeDiagStiff;
			htConnectionComponent_1.IncludeWebStiffener = CompIncludeWebStiff;
			htConnectionComponent_1.IncludeWelds = CompIncludeWelds;
			htConnectionComponent_1.WeldSizeMm = Math.Max(0.0, NwjMCWmaH5Z(CompWeldSize, "Cao đường hàn z"));
			htConnectionComponent_1.ExtraStiffenerPairs = l2uMTLB5daD;
			htConnectionComponent_1.ExtraPlateCount = KRNMTC0BVqq;
			SecMeUND9tW(htConnectionComponent_1);
		}
	}

	private void fExMCJgbJUv(bool bool_83)
	{
		if (vJ1Mc5omvME == null)
		{
			return;
		}
		try
		{
			HtConnectionComponent htConnectionComponent = vJ1Mc5omvME;
			WBXMCRtuN87(htConnectionComponent);
			string kItJqki5cSy = htConnectionComponent.Id;
			iVLMTlKSSlr.ldvMhkZjyqZ(bool_83 ? ("Đồng bộ Component " + htConnectionComponent.ComponentCode) : ("Cập nhật Component " + htConnectionComponent.Name), Model);
			r1gMeLS8DwB();
			int num = SteelModelConnectionGenerator.MKkMQx8AAjG(Model, htConnectionComponent, bool_83);
			wJCMCubNP9D();
			ErrorText = r1gMeLS8DwB();
			HtConnectionComponent? htConnectionComponent2 = Model.Components.FirstOrDefault((HtConnectionComponent c) => c.Id == kItJqki5cSy);
			object obj;
			if (htConnectionComponent2 != null)
			{
				obj = htConnectionComponent2.PartIds.ToList();
				if (obj != null)
				{
					goto IL_00a5;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<string>();
			goto IL_00a5;
			IL_00a5:
			List<string> obj2 = (List<string>)obj;
			rIZMi2D4pto(bool_83: false);
			d4yMTedY9qL?.Invoke(obj2);
			StatusText = (bool_83 ? string.Format(CultureInfo.InvariantCulture, "Đã đồng bộ tất cả Component [{0}] ({1} chi tiết 3D).", htConnectionComponent.Name, num) : string.Format(CultureInfo.InvariantCulture, "Đã cập nhật Component [{0}] theo cấu kiện đầu vào.", htConnectionComponent.Name));
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
		}
	}

	public void lm8MCDy1aK4(IReadOnlyCollection<string> ireadOnlyCollection_1)
	{
		if (vJ1Mc5omvME == null || ireadOnlyCollection_1 == null || ireadOnlyCollection_1.Count == 0)
		{
			return;
		}
		try
		{
			HtConnectionComponent htConnectionComponent = vJ1Mc5omvME;
			WBXMCRtuN87(htConnectionComponent);
			string YeyJqFEsUsv = htConnectionComponent.Id;
			iVLMTlKSSlr.ldvMhkZjyqZ("MA Sao chép liên kết " + htConnectionComponent.Name, Model);
			int num = SteelModelConnectionGenerator.mH6MQmoaRxe(Model, htConnectionComponent, ireadOnlyCollection_1);
			wJCMCubNP9D();
			ErrorText = string.Empty;
			HtConnectionComponent? htConnectionComponent2 = Model.Components.FirstOrDefault((HtConnectionComponent c) => c.Id == YeyJqFEsUsv);
			object obj;
			if (htConnectionComponent2 != null)
			{
				obj = htConnectionComponent2.PartIds.ToList();
				if (obj != null)
				{
					goto IL_00a2;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<string>();
			goto IL_00a2;
			IL_00a2:
			List<string> list = (List<string>)obj;
			rIZMi2D4pto(bool_83: false);
			if (list.Count > 0)
			{
				d4yMTedY9qL?.Invoke(list);
			}
			StatusText = string.Format(CultureInfo.InvariantCulture, "MA Sao chép [{0}] -> Đã áp dụng sang {1} liên kết đích ({2} chi tiết 3D). Click/quét tiếp hoặc Esc để hoàn tất.", htConnectionComponent.Name, ireadOnlyCollection_1.Count, num);
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
		}
	}

	private void uvTMCbSGuQ9()
	{
		if (vJ1Mc5omvME != null)
		{
			string name = vJ1Mc5omvME.Name;
			iVLMTlKSSlr.ldvMhkZjyqZ("Xoá Component " + name, Model);
			SteelModelConnectionGenerator.BDUMQ3vEMBd(Model, vJ1Mc5omvME);
			vJ1Mc5omvME = null;
			wJCMCubNP9D();
			ErrorText = string.Empty;
			rIZMi2D4pto(bool_83: false);
			d4yMTedY9qL?.Invoke(Array.Empty<string>());
			StatusText = "Đã xoá Component liên kết [" + name + "].";
		}
	}

	public void S2HMCvswLBs(IReadOnlyCollection<string> ireadOnlyCollection_1)
	{
		d4yMTedY9qL?.Invoke(ireadOnlyCollection_1);
	}

	public void KFTMCBLWkZ2(string? string_179)
	{
		if (!string.IsNullOrEmpty(string_179))
		{
			List<string> list = (from p in Model.Parts
				where string.Equals(p.Role, string_179, StringComparison.Ordinal)
				select p.Id).ToList();
			d4yMTedY9qL?.Invoke(list);
			StatusText = "Đã chọn " + list.Count + " cấu kiện (" + PartRoleDisplay.Display(string_179) + ")";
		}
	}

	private void VpCMCGrtk2b()
	{
		LHCMTX9pn9v = true;
		MUeMT0Ao5NL.Clear();
		try
		{
			_003C_003Ec__DisplayClass1530_0 CS_0024_003C_003E8__locals20 = new _003C_003Ec__DisplayClass1530_0();
			CS_0024_003C_003E8__locals20.RwTJqz3uPyo = pbBMCT2prog();
			EditMark = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => p.Mark);
			EditRole = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => p.Role);
			EditMaterial = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) =>
			{
				HtISection? section = p.Section;
				object obj;
				if (section != null)
				{
					obj = section.Material;
					if (obj != null)
					{
						goto IL_001d;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
				goto IL_001d;
				IL_001d:
				return (string)obj;
			});
			EditDepthStart = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => (p.Section == null) ? string.Empty : kixMM1YHirS(p.Section.DepthStart));
			EditDepthEnd = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => (p.Section != null) ? kixMM1YHirS(p.Section.DepthEnd) : string.Empty);
			EditFlangeWidth = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => (p.Section == null) ? string.Empty : kixMM1YHirS(p.Section.TopFlangeWidthStart));
			EditWebThickness = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => (p.Section == null) ? string.Empty : kixMM1YHirS(p.Section.WebThickness));
			EditFlangeThickness = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => (p.Section != null) ? kixMM1YHirS(p.Section.TopFlangeThickness) : string.Empty);
			EditRotation = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => kixMM1YHirS(p.RotationDegrees));
			EditAnchor = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart htPart_0) => AnchorOptions[(int)htPart_0.Anchor]);
			EditStartX = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => Math.Round(p.Start.X, 0).ToString("0", CultureInfo.InvariantCulture));
			EditStartY = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => Math.Round(p.Start.Y, 0).ToString("0", CultureInfo.InvariantCulture));
			EditStartZ = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => Math.Round(p.Start.Z, 0).ToString("0", CultureInfo.InvariantCulture));
			EditEndX = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => Math.Round(p.End.X, 0).ToString("0", CultureInfo.InvariantCulture));
			EditEndY = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => Math.Round(p.End.Y, 0).ToString("0", CultureInfo.InvariantCulture));
			EditEndZ = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) => Math.Round(p.End.Z, 0).ToString("0", CultureInfo.InvariantCulture));
			CS_0024_003C_003E8__locals20.y2LJgVjSOtk = CS_0024_003C_003E8__locals20.exuJqpd0O7T((HtPart p) =>
			{
				HtISection? section = p.Section;
				object obj;
				if (section != null)
				{
					obj = section.Name;
					if (obj != null)
					{
						goto IL_001d;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
				goto IL_001d;
				IL_001d:
				return (string)obj;
			});
			SelectedSectionPreset = PresetSections.FirstOrDefault((SectionPreset s) => string.Equals(s.Label, CS_0024_003C_003E8__locals20.y2LJgVjSOtk, StringComparison.Ordinal));
		}
		finally
		{
			LHCMTX9pn9v = false;
		}
	}

	private void LDTMChs70BE()
	{
		_003C_003Ec__DisplayClass1531_0 CS_0024_003C_003E8__locals49 = new _003C_003Ec__DisplayClass1531_0();
		CS_0024_003C_003E8__locals49.JO3JgC1WWpU = this;
		if (g0hMmTPaRrn.Count == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals49.qAGJgL2yScI = pbBMCT2prog();
		if (CS_0024_003C_003E8__locals49.qAGJgL2yScI.Count == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals49.GwcJgiM16EM = CS_0024_003C_003E8__locals49.qAGJgL2yScI.Select((HtPart p) => p.Id).ToList();
		CS_0024_003C_003E8__locals49.LQcJgeujJs0 = new PartEditRequest();
		try
		{
			if (!string.IsNullOrWhiteSpace(EditMark) && (MUeMT0Ao5NL.Contains("EditMark") || EditMark.Trim() != CS_0024_003C_003E8__locals49.P0AJgnDJBV0((HtPart p) => p.Mark)))
			{
				CS_0024_003C_003E8__locals49.LQcJgeujJs0.Mark = EditMark;
			}
			if (!string.IsNullOrWhiteSpace(EditRole) && (MUeMT0Ao5NL.Contains("EditRole") || EditRole.Trim() != CS_0024_003C_003E8__locals49.P0AJgnDJBV0((HtPart p) => p.Role)))
			{
				CS_0024_003C_003E8__locals49.LQcJgeujJs0.Role = EditRole;
			}
			if (!string.IsNullOrWhiteSpace(EditMaterial) && (MUeMT0Ao5NL.Contains("EditMaterial") || EditMaterial.Trim() != CS_0024_003C_003E8__locals49.P0AJgnDJBV0((HtPart p) =>
			{
				HtISection? section = p.Section;
				object obj;
				if (section == null)
				{
					obj = null;
				}
				else
				{
					obj = section.Material;
					if (obj != null)
					{
						goto IL_001b;
					}
				}
				obj = string.Empty;
				goto IL_001b;
				IL_001b:
				return (string)obj;
			})))
			{
				CS_0024_003C_003E8__locals49.LQcJgeujJs0.Material = EditMaterial;
			}
			if (SelectedSectionPreset != null && (MUeMT0Ao5NL.Contains("SelectedSectionPreset") || SelectedSectionPreset.Label != CS_0024_003C_003E8__locals49.P0AJgnDJBV0((HtPart p) =>
			{
				HtISection? section = p.Section;
				object obj;
				if (section == null)
				{
					obj = null;
				}
				else
				{
					obj = section.Name;
					if (obj != null)
					{
						goto IL_001b;
					}
				}
				obj = string.Empty;
				goto IL_001b;
				IL_001b:
				return (string)obj;
			})))
			{
				CS_0024_003C_003E8__locals49.LQcJgeujJs0.ProfileName = SelectedSectionPreset.Label;
			}
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.DepthStart = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditDepthStart, "EditDepthStart", (HtPart p) => (p.Section == null) ? string.Empty : eShMMOa3spg(p.Section.DepthStart), "H đầu");
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.DepthEnd = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditDepthEnd, "EditDepthEnd", (HtPart p) => (p.Section == null) ? string.Empty : eShMMOa3spg(p.Section.DepthEnd), "H cuối");
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.FlangeWidth = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditFlangeWidth, "EditFlangeWidth", (HtPart p) => (p.Section != null) ? eShMMOa3spg(p.Section.TopFlangeWidthStart) : string.Empty, "B cánh");
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.WebThickness = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditWebThickness, "EditWebThickness", (HtPart p) => (p.Section != null) ? eShMMOa3spg(p.Section.WebThickness) : string.Empty, "tw");
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.FlangeThickness = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditFlangeThickness, "EditFlangeThickness", (HtPart p) => (p.Section != null) ? eShMMOa3spg(p.Section.TopFlangeThickness) : string.Empty, "tf");
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.RotationDegrees = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditRotation, "EditRotation", (HtPart p) => eShMMOa3spg(p.RotationDegrees), "Góc xoay");
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.StartX = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditStartX, "EditStartX", (HtPart p) => Math.Round(p.Start.X, 0).ToString("0", CultureInfo.InvariantCulture), "X đầu");
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.StartY = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditStartY, "EditStartY", (HtPart p) => Math.Round(p.Start.Y, 0).ToString("0", CultureInfo.InvariantCulture), "Y đầu");
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.StartZ = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditStartZ, "EditStartZ", (HtPart p) => Math.Round(p.Start.Z, 0).ToString("0", CultureInfo.InvariantCulture), "Z đầu");
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.EndX = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditEndX, "EditEndX", (HtPart p) => Math.Round(p.End.X, 0).ToString("0", CultureInfo.InvariantCulture), "X cuối");
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.EndY = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditEndY, "EditEndY", (HtPart p) => Math.Round(p.End.Y, 0).ToString("0", CultureInfo.InvariantCulture), "Y cuối");
			CS_0024_003C_003E8__locals49.LQcJgeujJs0.EndZ = CS_0024_003C_003E8__locals49.bkDJgsWGDp3(EditEndZ, "EditEndZ", (HtPart p) => Math.Round(p.End.Z, 0).ToString("0", CultureInfo.InvariantCulture), "Z cuối");
			int num = AnchorOptions.ToList().IndexOf(EditAnchor);
			if (num >= 0 && (MUeMT0Ao5NL.Contains("EditAnchor") || EditAnchor != CS_0024_003C_003E8__locals49.P0AJgnDJBV0((HtPart p) => CS_0024_003C_003E8__locals49.JO3JgC1WWpU.AnchorOptions[(int)p.Anchor])))
			{
				CS_0024_003C_003E8__locals49.LQcJgeujJs0.Anchor = (HtSectionAnchor)num;
			}
			if (!CS_0024_003C_003E8__locals49.LQcJgeujJs0.IsEmpty)
			{
				Edit("Sửa thuộc tính " + CS_0024_003C_003E8__locals49.GwcJgiM16EM.Count + " cấu kiện", () =>
				{
					int num2 = PartEditOperations.GwtMhMUTpkr(CS_0024_003C_003E8__locals49.JO3JgC1WWpU.Model, CS_0024_003C_003E8__locals49.GwcJgiM16EM, CS_0024_003C_003E8__locals49.LQcJgeujJs0);
					int num3 = SteelModelConnectionGenerator.vp6MQTr8koW(CS_0024_003C_003E8__locals49.JO3JgC1WWpU.Model, CS_0024_003C_003E8__locals49.GwcJgiM16EM);
					return (num3 <= 0) ? string.Format(CultureInfo.InvariantCulture, "Đã sửa thuộc tính cho {0} cấu kiện đang chọn", num2) : string.Format(CultureInfo.InvariantCulture, "Đã sửa {0} cấu kiện và tự động cập nhật {1} chi tiết liên kết theo thông số mới", num2, num3);
				}, CS_0024_003C_003E8__locals49.GwcJgiM16EM);
			}
			else
			{
				StatusText = "Không có thuộc tính nào thay đổi";
			}
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
		}
	}

	public void CWNMCwsWkWe()
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			List<HtPart> source = pbBMCT2prog();
			List<string> UmQJg9osegu = source.Select((HtPart p) => p.Id).ToList();
			Edit("Xoay +90° " + UmQJg9osegu.Count + " cấu kiện", () =>
			{
				int num = PartEditOperations.wdfMhDAxgIf(Model, UmQJg9osegu);
				int num2 = SteelModelConnectionGenerator.vp6MQTr8koW(Model, UmQJg9osegu);
				return (num2 <= 0) ? string.Format(CultureInfo.InvariantCulture, "Đã xoay +90° cho {0} cấu kiện đang chọn.", num) : string.Format(CultureInfo.InvariantCulture, "Đã xoay +90° cho {0} cấu kiện và cập nhật {1} chi tiết liên kết.", num, num2);
			}, UmQJg9osegu);
		}
		else
		{
			StatusText = "Hãy chọn 1 hoặc nhiều Cột / Dầm cần xoay +90°.";
		}
	}

	public void tEjMCQsteL7()
	{
		List<HtPart> list = ((g0hMmTPaRrn.Count > 0) ? (from p in pbBMCT2prog()
			where p.Kind == HtPartKind.Column
			select p).ToList() : Model.Parts.Where((HtPart p) => p.Kind == HtPartKind.Column).ToList());
		if (list.Count != 0)
		{
			List<string> RKYJgjWvf6s = list.Select((HtPart p) => p.Id).ToList();
			Edit("Chuẩn phương chịu lực " + RKYJgjWvf6s.Count + " cột", () =>
			{
				int num = PartEditOperations.huUMhbKMxY9(Model, RKYJgjWvf6s);
				int num2 = SteelModelConnectionGenerator.vp6MQTr8koW(Model, RKYJgjWvf6s);
				return string.Format(CultureInfo.InvariantCulture, "Đã chuẩn hoá phương chịu lực chính (bụng I song song mặt phẳng khung X-Z, cánh ngoài bám trục lưới) cho {0} cột{1}.", num, (num2 <= 0) ? string.Empty : (" · cập nhật " + num2 + " chi tiết liên kết"));
			}, RKYJgjWvf6s);
		}
		else
		{
			StatusText = "Không có Cột nào trong danh sách chọn để chuẩn hoá phương chịu lực.";
		}
	}

	public void FxUMC632weJ()
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			List<HtPart> list = pbBMCT2prog();
			if (list.Count == 0)
			{
				return;
			}
			List<string> xF8JgTkQSJU = list.Select((HtPart p) => p.Id).ToList();
			try
			{
				PartEditRequest j7QJg3fZZIN = new PartEditRequest
				{
					Mark = ((!string.IsNullOrWhiteSpace(ManualMark)) ? ManualMark.Trim() : null),
					Role = XaIMNmswJFK?.Code,
					Material = (string.IsNullOrWhiteSpace(ManualMaterial) ? null : ManualMaterial.Trim()),
					ProfileName = CjnMNjQ8Kfj?.Label,
					DepthStart = NwjMCWmaH5Z(ManualHStart, "H đầu"),
					DepthEnd = NwjMCWmaH5Z(ManualHEnd, "H cuối"),
					FlangeWidth = NwjMCWmaH5Z(ManualWidth, "B cánh"),
					WebThickness = NwjMCWmaH5Z(ManualTw, "tw"),
					FlangeThickness = NwjMCWmaH5Z(ManualTf, "tf"),
					RotationDegrees = NwjMCWmaH5Z(ManualRotDeg, "Góc xoay"),
					Anchor = LCmMCOn6U8p()
				};
				Edit("Cập nhật " + xF8JgTkQSJU.Count + " cấu kiện từ bảng Thủ công", () =>
				{
					int num = PartEditOperations.GwtMhMUTpkr(Model, xF8JgTkQSJU, j7QJg3fZZIN);
					int num2 = SteelModelConnectionGenerator.vp6MQTr8koW(Model, xF8JgTkQSJU);
					return string.Format(CultureInfo.InvariantCulture, "Đã áp dụng thông số & góc xoay ({0:0.#}°) cho {1} cấu kiện đang chọn{2}.", j7QJg3fZZIN.RotationDegrees.GetValueOrDefault(), num, (num2 <= 0) ? string.Empty : (" · cập nhật " + num2 + " chi tiết liên kết"));
				}, xF8JgTkQSJU);
				return;
			}
			catch (Exception ex)
			{
				ErrorText = ex.Message;
				return;
			}
		}
		StatusText = "Hãy quét chọn các Cột / Dầm trên màn hình trước khi bấm Cập nhật CK chọn.";
	}

	public void cxkMCrMG9yK()
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			List<string> k3dJgRxMIFF = g0hMmTPaRrn.ToList();
			Edit("Xoá " + k3dJgRxMIFF.Count + " part", () => "Đã xoá " + PartEditOperations.Delete(Model, k3dJgRxMIFF) + " part", Array.Empty<string>());
		}
	}

	public void r7rMCXhVnTr(double double_7, double double_8, double double_9)
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			List<string> eiaJgbKBRpT = g0hMmTPaRrn.ToList();
			Edit("Di chuyển " + eiaJgbKBRpT.Count + " part", () => string.Format(CultureInfo.InvariantCulture, "Đã di chuyển {0} part ({1:0}, {2:0}, {3:0}) mm", PartEditOperations.Move(Model, eiaJgbKBRpT, double_7, double_8, double_9), double_7, double_8, double_9), eiaJgbKBRpT);
		}
	}

	public void LKqMC0m9F1e(double double_7, double double_8, double double_9, int int_10)
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			List<string> DcJJgwCtQKX = g0hMmTPaRrn.ToList();
			List<string> slWJgGOFZIZ = new List<string>();
			Edit("Sao chép " + DcJJgwCtQKX.Count + " part", () =>
			{
				slWJgGOFZIZ.AddRange(PartEditOperations.Copy(Model, DcJJgwCtQKX, double_7, double_8, double_9, int_10));
				return string.Format(CultureInfo.InvariantCulture, "Đã tạo {0} bản sao ({1:0}, {2:0}, {3:0}) mm", slWJgGOFZIZ.Count, double_7, double_8, double_9);
			}, slWJgGOFZIZ);
		}
	}

	public void Si7MC2MrO4q(double double_7, double double_8)
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			List<string> Tt4Jg0aaePV = g0hMmTPaRrn.ToList();
			Edit("Kéo đầu " + Tt4Jg0aaePV.Count + " part", () =>
			{
				int num = PartEditOperations.Extend(Model, Tt4Jg0aaePV, double_7, double_8);
				return string.Format(CultureInfo.InvariantCulture, "Đã kéo/thu {0} part (đầu {1:0}, cuối {2:0} mm)", num, double_7, double_8);
			}, Tt4Jg0aaePV);
		}
	}

	public void CtxMCfjuBcu(HtPoint3 htPoint3_0)
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			List<string> kddJgSsqYYk = g0hMmTPaRrn.ToList();
			Edit("Kéo đầu " + kddJgSsqYYk.Count + " part tới điểm", () => "Đã kéo đầu " + PartEditOperations.uTSMhL3YQtX(Model, kddJgSsqYYk, htPoint3_0) + " part tới điểm chọn", kddJgSsqYYk);
		}
	}

	public void XkPMCImeAPD()
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			List<string> YMMJgu3SxHS = g0hMmTPaRrn.ToList();
			List<string> h0bJg1tknUK = new List<string>(YMMJgu3SxHS);
			Edit("Cắt đôi " + YMMJgu3SxHS.Count + " part", () =>
			{
				List<string> list = PartEditOperations.SgVMhCDeVpl(Model, YMMJgu3SxHS, 0.5);
				h0bJg1tknUK.AddRange(list);
				return "Đã cắt đôi " + list.Count + " thanh";
			}, h0bJg1tknUK);
		}
	}

	public void SplitAtPoint(HtPoint3 point)
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			List<string> SP2JgqKQTy2 = g0hMmTPaRrn.ToList();
			List<string> lLGJgakTv9g = new List<string>(SP2JgqKQTy2);
			Edit("Cắt thanh tại điểm", () =>
			{
				List<string> list = PartEditOperations.SplitAtPoint(Model, SP2JgqKQTy2, point);
				lLGJgakTv9g.AddRange(list);
				return "Đã cắt " + list.Count + " thanh tại điểm chọn";
			}, lLGJgakTv9g);
		}
	}

	private void FuEMCy8ZVXf()
	{
		try
		{
			double num = NwjMCWmaH5Z(ExtendStartMm, "dĐầu");
			double num2 = NwjMCWmaH5Z(ExtendEndMm, "dCuối");
			if (Math.Abs(num) + Math.Abs(num2) >= 1E-06)
			{
				Si7MC2MrO4q(num, num2);
			}
			else
			{
				StatusText = "Nhập dĐầu hoặc dCuối khác 0";
			}
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
		}
	}

	private void Br7MCSvJEoM(bool bool_83)
	{
		try
		{
			double num = NwjMCWmaH5Z(MoveDx, "dX");
			double num2 = NwjMCWmaH5Z(MoveDy, "dY");
			double num3 = NwjMCWmaH5Z(MoveDz, "dZ");
			if (Math.Abs(num) + Math.Abs(num2) + Math.Abs(num3) >= 1E-06)
			{
				if (!bool_83)
				{
					r7rMCXhVnTr(num, num2, num3);
				}
				else
				{
					LKqMC0m9F1e(num, num2, num3, CopyCount);
				}
			}
			else
			{
				StatusText = "Nhập dX / dY / dZ khác 0";
			}
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
		}
	}

	private static double NwjMCWmaH5Z(string string_179, string string_180)
	{
		if (!string.IsNullOrWhiteSpace(string_179))
		{
			if (double.TryParse(string_179.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			throw new FormatException(string_180 + ": \"" + string_179 + "\" không phải số.");
		}
		return 0.0;
	}

	private void Edit(string label, Func<string> action, IReadOnlyCollection<string> selectAfter)
	{
		HtSteelModel model = Model.DeepClone();
		iVLMTlKSSlr.ldvMhkZjyqZ(label, Model);
		try
		{
			ErrorText = string.Empty;
			string text = ((AutoRebuildSystems && Model.RoofSystems.Count > 0) ? SteelSystemsRebuildHelper.TItM2CefgJV(Model) : null);
			string text2 = action();
			if (text != null && Model.RoofSystems.Count > 0 && SteelSystemsRebuildHelper.TItM2CefgJV(Model) != text)
			{
				text2 = text2 + "  ·  " + SteelSystemsRebuildHelper.kPmM2ipRp1Z(Model);
			}
			StatusText = text2;
		}
		catch (Exception ex)
		{
			Model = model;
			iVLMTlKSSlr.deeMhAEqMre();
			ErrorText = ex.Message;
		}
		rIZMi2D4pto(bool_83: false);
		d4yMTedY9qL?.Invoke(selectAfter.Where((string string_179) => Model.Parts.Any((HtPart p) => p.Id == string_179)).ToList());
		wJCMCubNP9D();
	}

	private void Undo()
	{
		HtSteelModel htSteelModel = iVLMTlKSSlr.Undo(Model, out var label);
		if (htSteelModel != null)
		{
			Model = htSteelModel;
			rIZMi2D4pto(bool_83: false);
			StatusText = "Đã hoàn tác: " + label;
			wJCMCubNP9D();
		}
	}

	private void Redo()
	{
		HtSteelModel htSteelModel = iVLMTlKSSlr.Redo(Model, out var label);
		if (htSteelModel != null)
		{
			Model = htSteelModel;
			rIZMi2D4pto(bool_83: false);
			StatusText = "Đã làm lại: " + label;
			wJCMCubNP9D();
		}
	}

	public void XtgMC8bf7jh()
	{
		Undo();
	}

	public void E2gMC5E3sGq()
	{
		Redo();
	}

	private void wJCMCubNP9D()
	{
		Dc1Mif1UTfq("CanUndo");
		Dc1Mif1UTfq("CanRedo");
		Dc1Mif1UTfq("UndoTip");
		Dc1Mif1UTfq("RedoTip");
		Dc1Mif1UTfq("DetachedText");
	}

	public void Generate(bool fit)
	{
		try
		{
			lo1MNHIt0qB = false;
			ErrorText = string.Empty;
			HtWarehouseParameters htWarehouseParameters = new HtWarehouseParameters
			{
				Preset = SelectedPreset.Value.ToString(),
				SpanMm = SpanMm,
				EaveHeightMm = EaveHeightMm,
				RoofPitchPercent = RoofPitchPercent,
				FrameSpacingMm = FrameSpacingMm,
				FrameCount = FrameCount,
				IncludeSecondary = IncludeSecondary,
				IncludeCrane = IncludeCrane,
				IncludeMezzanine = IncludeMezzanine,
				IncludeLeanTo = IncludeLeanTo,
				IncludeSkylight = IncludeSkylight
			};
			CodeDisplayItem selectedEaveVariant = SelectedEaveVariant;
			object obj;
			if (selectedEaveVariant != null)
			{
				obj = selectedEaveVariant.Code;
				if (obj != null)
				{
					goto IL_00cb;
				}
			}
			else
			{
				obj = null;
			}
			obj = "VerticalInner";
			goto IL_00cb;
			IL_0206:
			HtSteelModel model;
			object obj2;
			int num = SteelModelConnectionGenerator.cvjMQM5n5E7(model, (string?)obj2);
			goto IL_0119;
			IL_0119:
			string text = (AutoRebuildSystems ? SteelSystemsRebuildHelper.kPmM2ipRp1Z(Model) : string.Empty);
			wJCMCubNP9D();
			IReadOnlyList<string> readOnlyList = Model.Validate();
			Stopwatch stopwatch;
			stopwatch.Stop();
			if (readOnlyList.Count > 0)
			{
				ErrorText = string.Join(Environment.NewLine, readOnlyList.Take(5));
			}
			rIZMi2D4pto(fit);
			StatusText = ((num <= 0) ? string.Format(CultureInfo.InvariantCulture, "Đã sinh {0} cấu kiện từ {1} · {2} ms", Model.Parts.Count, SelectedPreset.DisplayName, stopwatch.ElapsedMilliseconds) : string.Format(CultureInfo.InvariantCulture, "Đã sinh {0} cấu kiện (gồm {1} chi tiết liên kết 3D) · {2} ms", Model.Parts.Count, num, stopwatch.ElapsedMilliseconds));
			if (text.Length > 0)
			{
				StatusText = StatusText + "  ·  " + text;
			}
			return;
			IL_00cb:
			htWarehouseParameters.EaveVariant = (string)obj;
			HtWarehouseParameters parameters = htWarehouseParameters;
			stopwatch = Stopwatch.StartNew();
			if (Model.Parts.Count > 0)
			{
				iVLMTlKSSlr.ldvMhkZjyqZ("Sinh lại mô hình", Model);
			}
			WarehouseSteelModelGenerator.Apply(Model, "GEN-WAREHOUSE-1", parameters);
			num = 0;
			if (!IncludeConnections)
			{
				SteelModelConnectionGenerator.PBRM63s4hke(Model);
				goto IL_0119;
			}
			model = Model;
			CodeDisplayItem selectedEaveVariant2 = SelectedEaveVariant;
			if (selectedEaveVariant2 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedEaveVariant2.Code;
				if (obj2 != null)
				{
					goto IL_0206;
				}
			}
			obj2 = "VerticalInner";
			goto IL_0206;
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
			StatusText = "Lỗi sinh mô hình";
		}
	}

	private void jKmMC1dVHah()
	{
		if (PIQMNUDTgnf || Model.Grids.Count == 0)
		{
			return;
		}
		PIQMNUDTgnf = true;
		try
		{
			PartEditOperations.FUIMhZu4ZTW(Model, out var string_, out var string_2, out var string_3, out var string_4, out var string_5, out var string_6);
			if (!string.IsNullOrWhiteSpace(string_))
			{
				GridXSpacings = string_;
			}
			if (!string.IsNullOrWhiteSpace(string_2))
			{
				GridXLabels = string_2;
			}
			if (!string.IsNullOrWhiteSpace(string_3))
			{
				GridYSpacings = string_3;
			}
			if (!string.IsNullOrWhiteSpace(string_4))
			{
				GridYLabels = string_4;
			}
			if (!string.IsNullOrWhiteSpace(string_5))
			{
				LevelElevations = string_5;
			}
			if (!string.IsNullOrWhiteSpace(string_6))
			{
				LevelTitles = string_6;
			}
		}
		finally
		{
			PIQMNUDTgnf = false;
		}
	}

	public void GQpMC7FCOiO(bool bool_83)
	{
		try
		{
			ErrorText = string.Empty;
			iVLMTlKSSlr.ldvMhkZjyqZ(bool_83 ? "Khởi tạo mô hình rỗng + Hệ lưới Tekla" : "Cập nhật Hệ lưới & Cao trình Tekla", Model);
			PIQMNUDTgnf = true;
			try
			{
				PartEditOperations.ucqMhc2K9l6(Model, GridXSpacings, GridXLabels, GridYSpacings, GridYLabels, LevelElevations, LevelTitles, bool_83);
			}
			finally
			{
				PIQMNUDTgnf = false;
			}
			string text = string.Format(CultureInfo.InvariantCulture, "Hệ lưới ({0} trục lưới, {1} cao trình)", Model.Grids.Count, Model.Levels.Count);
			if (bool_83)
			{
				lo1MNHIt0qB = true;
				DrawingSheets.Clear();
				FilteredDrawingSheets.Clear();
				SelectedDrawingSheet = null;
			}
			wJCMCubNP9D();
			rIZMi2D4pto(bool_83: true);
			StatusText = (bool_83 ? ("Đã khởi tạo Mô hình Thủ công Rỗng · " + text + " · Hãy chọn công cụ Cột / Dầm / Kèo / Xà gồ / Giằng để bắt điểm dựng 3D.") : ("Đã cập nhật " + text));
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
		}
	}

	private HtSectionAnchor LCmMCOn6U8p()
	{
		int num = AnchorOptions.ToList().IndexOf(ManualAnchor ?? "Tâm");
		if (num < 0)
		{
			return HtSectionAnchor.Center;
		}
		return (HtSectionAnchor)num;
	}

	private static double zsgMCqe9UtA(double double_7, double double_8)
	{
		return Math.Sqrt(double_7 * double_7 + double_8 * double_8);
	}

	public void uX7MCg2vhEP(HtPoint3 htPoint3_0)
	{
		SsPMizHRmWo(htPoint3_0.X, htPoint3_0.Y, null);
	}

	public void qJZMCaBo2CA(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1)
	{
		List<string> E87JgkwhX7j = new List<string>();
		Edit("Vẽ thanh thép 2 điểm", () =>
		{
			double double_ = NwjMCWmaH5Z(ManualOffsetX, "eX");
			double double_2 = NwjMCWmaH5Z(ManualOffsetY, "eY");
			double double_3 = NwjMCWmaH5Z(ManualOffsetZ, "eZ");
			double double_4 = NwjMCWmaH5Z(ManualRotDeg, "Góc xoay");
			CodeDisplayItem? xaIMNmswJFK = XaIMNmswJFK;
			object obj;
			if (xaIMNmswJFK == null)
			{
				obj = null;
			}
			else
			{
				obj = xaIMNmswJFK.Code;
				if (obj != null)
				{
					goto IL_0073;
				}
			}
			obj = "Beam";
			goto IL_0073;
			IL_0073:
			string text = (string)obj;
			switch (text)
			{
			case "Column":
			case "GableColumn":
			case "MezzanineColumn":
				text = "Beam";
				break;
			}
			string item = PartEditOperations.rC4MhBLd3SS(Model, htPoint3_0, htPoint3_1, uVmMieK60nN(), text, ManualMark, double_4, LCmMCOn6U8p(), double_, double_2, double_3);
			E87JgkwhX7j.Add(item);
			return string.Format(CultureInfo.InvariantCulture, "Đã dựng {0} dài {1:N0} mm từ ({2:0},{3:0},{4:0}) đến ({5:0},{6:0},{7:0}) · Click tiếp hoặc nhấn Esc.", PartRoleDisplay.Display(text), htPoint3_0.DistanceTo(htPoint3_1), htPoint3_0.X, htPoint3_0.Y, htPoint3_0.Z, htPoint3_1.X, htPoint3_1.Y, htPoint3_1.Z);
		}, E87JgkwhX7j);
	}

	public void Q5kMCKktVLQ(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1)
	{
		List<string> saFJgpIEfGf = new List<string>();
		string RnTJgts7ZSc = string.Empty;
		Edit("Dựng kèo 2 mái qua 2 cột", () =>
		{
			SectionPreset sectionPreset = PresetSections.FirstOrDefault((SectionPreset s) => s.Label.StartsWith("K1-", StringComparison.OrdinalIgnoreCase));
			HtISection htISection_ = ((XaIMNmswJFK?.Code == "Rafter") ? uVmMieK60nN() : ((sectionPreset == null) ? uVmMieK60nN() : PartEditOperations.BroMh78v835(sectionPreset.Label, ManualMaterial, sectionPreset.DepthStart, sectionPreset.DepthEnd, sectionPreset.FlangeWidth, sectionPreset.WebThickness, sectionPreset.FlangeThickness)));
			HtPart htPart = Model.Parts.FirstOrDefault((HtPart p) =>
			{
				if (!(p.Role == "Column") && !(p.Role == "GableColumn"))
				{
					return false;
				}
				return !(zsgMCqe9UtA(p.End.X - htPoint3_0.X, p.End.Y - htPoint3_0.Y) >= 950.0) || zsgMCqe9UtA(p.Start.X - htPoint3_0.X, p.Start.Y - htPoint3_0.Y) < 950.0;
			});
			HtPart htPart2 = Model.Parts.FirstOrDefault((HtPart p) =>
			{
				if (!(p.Role == "Column") && !(p.Role == "GableColumn"))
				{
					return false;
				}
				return !(zsgMCqe9UtA(p.End.X - htPoint3_1.X, p.End.Y - htPoint3_1.Y) >= 950.0) || zsgMCqe9UtA(p.Start.X - htPoint3_1.X, p.Start.Y - htPoint3_1.Y) < 950.0;
			});
			CodeDisplayItem? selectedManualRafterStyle = SelectedManualRafterStyle;
			object obj;
			if (selectedManualRafterStyle != null)
			{
				obj = selectedManualRafterStyle.Code;
				if (obj != null)
				{
					goto IL_00c2;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Tapered3";
			goto IL_00c2;
			IL_01ae:
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			object[] array = new object[4];
			CodeDisplayItem? selectedManualRafterStyle2 = SelectedManualRafterStyle;
			object obj2;
			if (selectedManualRafterStyle2 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedManualRafterStyle2.DisplayName;
				if (obj2 != null)
				{
					goto IL_01d7;
				}
			}
			string text;
			obj2 = text;
			goto IL_01d7;
			IL_01d7:
			array[0] = obj2;
			array[1] = saFJgpIEfGf.Count;
			array[2] = RoofPitchPercent;
			int num;
			array[3] = ((num <= 0) ? string.Empty : ", tự động gắn liên kết Nách & Đỉnh kèo");
			return string.Format(invariantCulture, "Đã dựng Kèo mái [{0}] ({1} đoạn kèo, căn Mép trên chuẩn mặt trong cột, dốc {2:0.#}%{3}).", array);
			IL_0232:
			object obj3;
			string string_ = (string)obj3;
			if (!string.Equals(text, "SingleSlope", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "Direct2Pt", StringComparison.OrdinalIgnoreCase))
			{
				if (saFJgpIEfGf.Count >= 2)
				{
					int num2 = saFJgpIEfGf.Count / 2;
					for (int num3 = 0; num3 < num2 - 1; num3++)
					{
						num += SteelModelConnectionGenerator.DycM6CWynwX(Model, "PEB_RAFTER_SPLICE", saFJgpIEfGf[num3], saFJgpIEfGf[num3 + 1], "Standard", null);
					}
					for (int num4 = num2; num4 < saFJgpIEfGf.Count - 1; num4++)
					{
						num += SteelModelConnectionGenerator.DycM6CWynwX(Model, "PEB_RAFTER_SPLICE", saFJgpIEfGf[num4], saFJgpIEfGf[num4 + 1], "Standard", null);
					}
					num += SteelModelConnectionGenerator.DycM6CWynwX(Model, "PEB_APEX_SPLICE", saFJgpIEfGf[num2 - 1], saFJgpIEfGf[num2], "VerticalStiffened", null);
				}
			}
			else
			{
				for (int num5 = 0; num5 < saFJgpIEfGf.Count - 1; num5++)
				{
					num += SteelModelConnectionGenerator.DycM6CWynwX(Model, "PEB_RAFTER_SPLICE", saFJgpIEfGf[num5], saFJgpIEfGf[num5 + 1], "Standard", null);
				}
			}
			if (htPart != null)
			{
				HtPart htPart3 = Model.FindPart(saFJgpIEfGf[0]);
				if (htPart3 != null && !SteelModelConnectionGenerator.nQ0MQfekwOf(htPart, htPart3))
				{
					RnTJgts7ZSc = string.Format(CultureInfo.InvariantCulture, "Cột [{0}] đang xoay sai phương chịu lực chính (Xoay={1:0}°). Đã chặn tạo liên kết nách khung tại [{0}] — hãy chọn cột và bấm [Chuẩn phương] hoặc [Xoay 90°].", htPart.Mark, htPart.RotationDegrees);
				}
				else
				{
					num += SteelModelConnectionGenerator.DycM6CWynwX(Model, "PEB_EAVE_MOMENT", htPart.Id, saFJgpIEfGf[0], string_, null);
				}
			}
			if (htPart2 != null)
			{
				string text2 = saFJgpIEfGf[saFJgpIEfGf.Count - 1];
				HtPart htPart4 = Model.FindPart(text2);
				if (htPart4 != null && !SteelModelConnectionGenerator.nQ0MQfekwOf(htPart2, htPart4))
				{
					RnTJgts7ZSc = string.Format(CultureInfo.InvariantCulture, "Cột [{0}] đang xoay sai phương chịu lực chính (Xoay={1:0}°). Đã chặn tạo liên kết nách khung tại [{0}] — hãy chọn cột và bấm [Chuẩn phương] hoặc [Xoay 90°].", htPart2.Mark, htPart2.RotationDegrees);
				}
				else
				{
					num += SteelModelConnectionGenerator.DycM6CWynwX(Model, "PEB_EAVE_MOMENT", htPart2.Id, text2, string_, null);
				}
			}
			goto IL_01ae;
			IL_00c2:
			text = (string)obj;
			int int_ = Math.Max(1, Math.Min(3, ManualRafterSegments));
			double double_ = Math.Max(15.0, Math.Min(65.0, NwjMCWmaH5Z(ManualSpliceRatioPercent, "Tỷ lệ K1"))) / 100.0;
			double double_2 = Math.Max(150.0, NwjMCWmaH5Z(ManualHApex, "H đỉnh"));
			saFJgpIEfGf.AddRange(PartEditOperations.p3NMhGccvQ2(Model, htPoint3_0, htPoint3_1, RoofPitchPercent, ManualSplitRafter, htISection_, "K", text, int_, double_, double_2, htPart, htPart2));
			num = 0;
			if (!IncludeConnections || saFJgpIEfGf.Count < 1)
			{
				goto IL_01ae;
			}
			CodeDisplayItem selectedEaveVariant = SelectedEaveVariant;
			if (selectedEaveVariant != null)
			{
				obj3 = selectedEaveVariant.Code;
				if (obj3 != null)
				{
					goto IL_0232;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "VerticalInner";
			goto IL_0232;
		}, saFJgpIEfGf);
		if (!string.IsNullOrEmpty(RnTJgts7ZSc))
		{
			ErrorText = RnTJgts7ZSc;
		}
	}

	public void EqUMCEpKVue(string string_179, string string_180)
	{
		HtPart dVOJaskBXmi = Model.FindPart(string_179);
		HtPart a1eJaLB3bkw = Model.FindPart(string_180);
		if (dVOJaskBXmi == null || a1eJaLB3bkw == null)
		{
			return;
		}
		List<string> wbhJaUTGblP = new List<string>();
		Edit("Rải dãy Xà gồ giữa 2 thanh", () =>
		{
			bool RpGJaiyPVR6 = Math.Abs(dVOJaskBXmi.End.Z - dVOJaskBXmi.Start.Z) > zsgMCqe9UtA(dVOJaskBXmi.End.X - dVOJaskBXmi.Start.X, dVOJaskBXmi.End.Y - dVOJaskBXmi.Start.Y) * 1.5;
			string text = (RpGJaiyPVR6 ? "Girt" : "Purlin");
			string string_181 = ((!RpGJaiyPVR6) ? "XG-M" : "XG-V");
			SectionPreset sectionPreset = PresetSections.FirstOrDefault((SectionPreset s) => s.Label.StartsWith(RpGJaiyPVR6 ? "XG-C" : "XG-Z", StringComparison.OrdinalIgnoreCase));
			HtISection htISection_ = ((!(XaIMNmswJFK?.Code == "Purlin") && !(XaIMNmswJFK?.Code == "Girt")) ? ((sectionPreset != null) ? PartEditOperations.BroMh78v835(sectionPreset.Label, ManualMaterial, sectionPreset.DepthStart, sectionPreset.DepthEnd, sectionPreset.FlangeWidth, sectionPreset.WebThickness, sectionPreset.FlangeThickness) : uVmMieK60nN()) : uVmMieK60nN());
			double num = Math.Max(300.0, NwjMCWmaH5Z(ManualPurlinSpacing, "Bước xà gồ"));
			wbhJaUTGblP.AddRange(PartEditOperations.wm4MhhvZT9T(Model, dVOJaskBXmi, a1eJaLB3bkw, num, 250.0, 250.0, htISection_, text, string_181));
			return string.Format(CultureInfo.InvariantCulture, "Đã rải tự động {0} thanh {1} (bước {2:0} mm) giữa [{3}] và [{4}].", wbhJaUTGblP.Count, PartRoleDisplay.Display(text), num, dVOJaskBXmi.Mark, a1eJaLB3bkw.Mark);
		}, wbhJaUTGblP);
	}

	public void yilMC4Dk9Uy(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1)
	{
		List<string> qOIJaMU5Hyc = new List<string>();
		Edit("Dựng hệ giằng chữ X", () =>
		{
			SectionPreset sectionPreset = PresetSections.FirstOrDefault((SectionPreset s) => s.Label.StartsWith("GM-L", StringComparison.OrdinalIgnoreCase));
			HtISection htISection_ = ((XaIMNmswJFK?.Code == "Bracing") ? uVmMieK60nN() : ((sectionPreset == null) ? uVmMieK60nN() : PartEditOperations.BroMh78v835(sectionPreset.Label, ManualMaterial, sectionPreset.DepthStart, sectionPreset.DepthEnd, sectionPreset.FlangeWidth, sectionPreset.WebThickness, sectionPreset.FlangeThickness)));
			qOIJaMU5Hyc.AddRange(PartEditOperations.pkJMhwNe8Is(Model, htPoint3_0, htPoint3_1, htISection_, "Bracing", "GM1", IncludeConnections));
			return string.Format(CultureInfo.InvariantCulture, "Đã dựng 2 thanh Giằng chữ X trong ô ({0:0},{1:0},{2:0}) -> ({3:0},{4:0},{5:0}).", htPoint3_0.X, htPoint3_0.Y, htPoint3_0.Z, htPoint3_1.X, htPoint3_1.Y, htPoint3_1.Z);
		}, qOIJaMU5Hyc);
	}

	public void D4vMCoh5Isr(string string_179, string? secondaryPartId)
	{
		try
		{
			HtPart htPart = Model.FindPart(string_179);
			HtPart htPart2 = (string.IsNullOrEmpty(secondaryPartId) ? null : Model.FindPart(secondaryPartId));
			if (htPart == null)
			{
				return;
			}
			CodeDisplayItem? selectedManualConnectionOption = SelectedManualConnectionOption;
			object obj;
			if (selectedManualConnectionOption == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedManualConnectionOption.Code;
				if (obj != null)
				{
					goto IL_0042;
				}
			}
			obj = "AUTO";
			goto IL_0042;
			IL_005a:
			object obj2;
			string string_180 = (string)obj2;
			HtPart htPart3;
			if (htPart.Kind == HtPartKind.Column)
			{
				htPart3 = htPart;
			}
			else
			{
				htPart3 = ((htPart2 != null && htPart2.Kind == HtPartKind.Column) ? htPart2 : null);
			}
			HtPart htPart4;
			if (htPart.Kind != HtPartKind.Beam)
			{
				htPart4 = ((htPart2 != null && htPart2.Kind == HtPartKind.Beam) ? htPart2 : null);
			}
			else
			{
				htPart4 = htPart;
			}
			string text;
			if (htPart3 == null || htPart4 == null || (!(text == "AUTO") && !(text == "PEB_EAVE_MOMENT")) || (!(htPart4.Role == "Rafter") && !(htPart4.Role == "Beam")) || SteelModelConnectionGenerator.nQ0MQfekwOf(htPart3, htPart4))
			{
				iVLMTlKSSlr.ldvMhkZjyqZ("Gắn liên kết thủ công " + text, Model);
				int num = SteelModelConnectionGenerator.DycM6CWynwX(Model, text, string_179, secondaryPartId, string_180, SelectedConnectionSample);
				HtConnectionComponent htConnectionComponent = Model.Components.LastOrDefault();
				if (num <= 0 || htConnectionComponent == null)
				{
					iVLMTlKSSlr.deeMhAEqMre();
					ErrorText = "Không thể tạo liên kết giữa 2 cấu kiện đã chọn (hãy kiểm tra vị trí giao nhau, phương xoay cột hoặc chọn loại liên kết phù hợp).";
					return;
				}
				wJCMCubNP9D();
				ErrorText = string.Empty;
				rIZMi2D4pto(bool_83: false);
				d4yMTedY9qL?.Invoke(htConnectionComponent.PartIds.ToList());
				StatusText = string.Format(CultureInfo.InvariantCulture, "Đã gắn Component [{0}] ({1} chi tiết 3D, tự động Cutback đầu thanh) cho [{2}]{3}.", htConnectionComponent.Name, num, htPart.Mark, (htPart2 != null) ? (" -> [" + htPart2.Mark + "]") : string.Empty);
			}
			else
			{
				ErrorText = string.Format(CultureInfo.InvariantCulture, "Không thể tạo liên kết nách khung: Cột [{0}] đang xoay sai phương chịu lực chính (Xoay={1:0}°, cánh cột không hướng vào kèo/dầm [{2}]). Hãy chọn cột và bấm [Chuẩn phương] hoặc [Xoay 90°] trước!", htPart3.Mark, htPart3.RotationDegrees, htPart4.Mark);
			}
			return;
			IL_0042:
			text = (string)obj;
			CodeDisplayItem selectedEaveVariant = SelectedEaveVariant;
			if (selectedEaveVariant != null)
			{
				obj2 = selectedEaveVariant.Code;
				if (obj2 != null)
				{
					goto IL_005a;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "VerticalInner";
			goto IL_005a;
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
		}
	}

	public void TUPMCk4Nc7L()
	{
		List<string> fqJJamAyKBU = new List<string>();
		Edit("Rải Cột hàng loạt theo giao lưới", () =>
		{
			double num = NwjMCWmaH5Z(ManualColBotZ, "Z đáy cột");
			double num2 = NwjMCWmaH5Z(ManualColTopZ, "Z đỉnh cột");
			if (!(num2 > num + 100.0))
			{
				num2 = num + Math.Max(1000.0, EaveHeightMm);
			}
			SectionPreset sectionPreset = PresetSections.FirstOrDefault((SectionPreset s) => s.Label.StartsWith("CT-I", StringComparison.OrdinalIgnoreCase));
			HtISection htISection_ = ((XaIMNmswJFK?.Code == "Column") ? uVmMieK60nN() : ((sectionPreset == null) ? uVmMieK60nN() : PartEditOperations.BroMh78v835(sectionPreset.Label, ManualMaterial, sectionPreset.DepthStart, sectionPreset.DepthEnd, sectionPreset.FlangeWidth, sectionPreset.WebThickness, sectionPreset.FlangeThickness)));
			List<string> list = fqJJamAyKBU;
			HtSteelModel model = Model;
			double double_ = num2;
			bool includeConnections = IncludeConnections;
			CodeDisplayItem selectedEaveVariant = SelectedEaveVariant;
			object obj;
			if (selectedEaveVariant != null)
			{
				obj = selectedEaveVariant.Code;
				if (obj != null)
				{
					goto IL_00c6;
				}
			}
			else
			{
				obj = null;
			}
			obj = "VerticalInner";
			goto IL_00c6;
			IL_00c6:
			list.AddRange(PartEditOperations.MKlMhQEHgWj(model, num, double_, htISection_, bool_0: true, includeConnections, (string)obj, "C1"));
			if (fqJJamAyKBU.Count != 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "Đã rải tự động {0} Cột chính (Z = {1:0} -> {2:0} mm{3}) tại các giao điểm lưới biên.", fqJJamAyKBU.Count, num, num2, IncludeConnections ? ", tự gắn Bản đế BP1" : string.Empty);
			}
			return "Tất cả giao điểm lưới biên đã có sẵn Cột chính.";
		}, fqJJamAyKBU);
	}

	public void Y7LMCANqOu8()
	{
		List<string> xSdJacqVCTb = new List<string>();
		Edit("Dựng Cột đầu hồi tự động", () =>
		{
			double num = NwjMCWmaH5Z(ManualColBotZ, "Z đáy cột");
			double num2 = NwjMCWmaH5Z(ManualColTopZ, "Z đỉnh cột");
			if (!(num2 > num + 100.0))
			{
				num2 = num + Math.Max(1000.0, EaveHeightMm);
			}
			SectionPreset sectionPreset = PresetSections.FirstOrDefault((SectionPreset s) => s.Label.StartsWith("CDH-H", StringComparison.OrdinalIgnoreCase));
			HtISection htISection_ = ((XaIMNmswJFK?.Code == "GableColumn") ? uVmMieK60nN() : ((sectionPreset == null) ? uVmMieK60nN() : PartEditOperations.BroMh78v835(sectionPreset.Label, ManualMaterial, sectionPreset.DepthStart, sectionPreset.DepthEnd, sectionPreset.FlangeWidth, sectionPreset.WebThickness, sectionPreset.FlangeThickness)));
			xSdJacqVCTb.AddRange(PartEditOperations.scAMh687vxb(Model, num, num2, RoofPitchPercent, htISection_, IncludeConnections));
			return (xSdJacqVCTb.Count == 0) ? "Hai trục đầu hồi đã có đủ Cột đầu hồi." : string.Format(CultureInfo.InvariantCulture, "Đã chia và dựng {0} Cột đầu hồi [CDH1] tại 2 trục biên (tự chạm đáy kèo dốc{1}).", xSdJacqVCTb.Count, IncludeConnections ? " & gắn liên kết Đỉnh + Chân cột" : string.Empty);
		}, xSdJacqVCTb);
	}

	public void hQMMCFfWche()
	{
		List<string> S7lJa3LnBKV = new List<string>();
		Edit("Rải nhân bản Khung kèm Liên kết theo trục Y", () =>
		{
			S7lJa3LnBKV.AddRange(PartEditOperations.VktMhrf6WPR(Model, g0hMmTPaRrn, out var int_));
			return (S7lJa3LnBKV.Count != 0) ? string.Format(CultureInfo.InvariantCulture, "Đã nhân bản Khung ngang kèm 100% Liên kết 3D sang {0} trục Y ({1} đối tượng mới).", int_, S7lJa3LnBKV.Count) : "Tất cả các trục lưới Y đã có đủ khung ngang.";
		}, S7lJa3LnBKV);
	}

	public void SIwMCYM7K05()
	{
		List<string> o7LJaRMbBvQ = new List<string>();
		Edit("Đối xứng cấu kiện qua trục giữa", () =>
		{
			o7LJaRMbBvQ.AddRange(PartEditOperations.TUwMhX7VJRl(Model, g0hMmTPaRrn, bool_0: true, IncludeConnections));
			return string.Format(CultureInfo.InvariantCulture, "Đã lấy đối xứng qua trục giữa nhà ({0} đối tượng mới kèm Liên kết 3D).", o7LJaRMbBvQ.Count);
		}, o7LJaRMbBvQ);
	}

	public void q5GMCd0G31M(string string_179, string? boundaryPartId)
	{
		if (!string.IsNullOrEmpty(string_179) && !string.IsNullOrEmpty(boundaryPartId))
		{
			Edit("Cắt/Kéo khớp thanh tới thanh đỡ", () => PartEditOperations.iemMh0MglTY(Model, string_179, boundaryPartId), new string[1] { string_179 });
		}
	}

	public void BX7MCp63gIT()
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			List<string> hLAJawiVJsP = g0hMmTPaRrn.ToList();
			Edit("Đảo chiều đầu-cuối thanh", () =>
			{
				int num = PartEditOperations.E0DMh26XJ9o(Model, hLAJawiVJsP);
				return string.Format(CultureInfo.InvariantCulture, "Đã đảo đầu-cuối tiết diện ({0} thanh) và tự động cập nhật liên kết.", num);
			}, hLAJawiVJsP);
			VpCMCGrtk2b();
		}
		else
		{
			ErrorText = "Hãy chọn ít nhất 1 thanh (Cột / Kèo / Dầm) để đảo đầu-cuối tiết diện.";
		}
	}

	public void sNWMCtgXuqD()
	{
		List<string> IDWJarZCotc = new List<string>();
		Edit("Rải Thanh chống dọc & Ty giằng xà gồ", () =>
		{
			SectionPreset sectionPreset = PresetSections.FirstOrDefault((SectionPreset s) => s.Label.StartsWith("TC-H", StringComparison.OrdinalIgnoreCase));
			SectionPreset sectionPreset2 = PresetSections.FirstOrDefault((SectionPreset s) => s.Label.StartsWith("TG-D", StringComparison.OrdinalIgnoreCase));
			HtISection htISection_ = ((sectionPreset == null) ? PartEditOperations.BroMh78v835("TC-H200x100x5.5x8", ManualMaterial, 200.0, 200.0, 100.0, 5.5, 8.0) : PartEditOperations.BroMh78v835(sectionPreset.Label, ManualMaterial, sectionPreset.DepthStart, sectionPreset.DepthEnd, sectionPreset.FlangeWidth, sectionPreset.WebThickness, sectionPreset.FlangeThickness));
			HtISection htISection_2 = ((sectionPreset2 != null) ? PartEditOperations.BroMh78v835(sectionPreset2.Label, ManualMaterial, sectionPreset2.DepthStart, sectionPreset2.DepthEnd, sectionPreset2.FlangeWidth, sectionPreset2.WebThickness, sectionPreset2.FlangeThickness) : PartEditOperations.BroMh78v835("TG-D12", ManualMaterial, 16.0, 16.0, 16.0, 12.0, 4.0));
			IDWJarZCotc.AddRange(PartEditOperations.r8wMhfVYI25(Model, htISection_, htISection_2, IncludeConnections, out var int_, out var int_2));
			return (IDWJarZCotc.Count != 0) ? string.Format(CultureInfo.InvariantCulture, "Đã rải tự động {0} Thanh chống dọc [TC] và {1} Ty giằng xà gồ [TG-D12].", int_, int_2) : "Đã có đủ Thanh chống dọc nhà và Ty giằng xà gồ.";
		}, IDWJarZCotc);
	}

	public void Kh8MCz710Is()
	{
		List<string> JJyJafU9P9m = new List<string>();
		Edit("Gắn Vai cẩu & Dầm cầu trục", () =>
		{
			double num = 5200.0;
			HtLevel htLevel = (from l in Model.Levels
				where !(l.ElevationMm < 2500.0) && l.ElevationMm <= EaveHeightMm - 1000.0
				orderby Math.Abs(l.ElevationMm - 5000.0)
				select l).FirstOrDefault();
			if (htLevel != null)
			{
				num = htLevel.ElevationMm;
			}
			else if (WorkPlaneZ >= 2500.0 && WorkPlaneZ <= EaveHeightMm - 1000.0)
			{
				num = WorkPlaneZ;
			}
			HtISection htISection_ = PartEditOperations.BroMh78v835("VC-I-(450-260)x220x8x12", ManualMaterial, 450.0, 260.0, 220.0, 8.0, 12.0);
			HtISection htISection_2 = PartEditOperations.BroMh78v835("DCT-I-500x200x8x12", ManualMaterial, 500.0, 500.0, 200.0, 8.0, 12.0);
			JJyJafU9P9m.AddRange(PartEditOperations.i84MhIwHarL(Model, g0hMmTPaRrn, num, 600.0, htISection_, htISection_2));
			return (JJyJafU9P9m.Count == 0) ? "Các cột đã được gắn Vai cẩu và Dầm cầu trục." : string.Format(CultureInfo.InvariantCulture, "Đã gắn tự động Vai cột cầu trục [VC1] & Dầm cầu trục [DCT1] tại cao trình Z = {0:0} mm ({1} cấu kiện).", num, JJyJafU9P9m.Count);
		}, JJyJafU9P9m);
	}

	public void xQfMiVcFnor(int int_10)
	{
		if (ViewSlices.Count != 0)
		{
			int num = ((SuIMjq8DN8K != null) ? ViewSlices.IndexOf(SuIMjq8DN8K) : 0);
			if (num < 0)
			{
				num = 0;
			}
			int index = (num + int_10 + ViewSlices.Count) % ViewSlices.Count;
			SelectedViewSlice = ViewSlices[index];
		}
	}

	public void gmjMin9iv76(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1)
	{
		Edit("Vẽ đường tham chiếu tạm", () =>
		{
			HtConstructionLine htConstructionLine = PartEditOperations.qqAMhy72GAm(Model, htPoint3_0, htPoint3_1);
			return string.Format(CultureInfo.InvariantCulture, "Đã tạo Đường tham chiếu vẽ tạm [{0}] từ ({1:0},{2:0},{3:0}) đến ({4:0},{5:0},{6:0}) · Click tiếp hoặc Esc để kết thúc.", htConstructionLine.Label, htPoint3_0.X, htPoint3_0.Y, htPoint3_0.Z, htPoint3_1.X, htPoint3_1.Y, htPoint3_1.Z);
		}, g0hMmTPaRrn.ToList());
	}

	public void ao8MisvuZmi(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, HtPoint3 htPoint3_2)
	{
		Edit("Tạo đường tham chiếu song song (Offset)", () =>
		{
			double num = Math.Max(0.0, NwjMCWmaH5Z(ConstructionOffsetMm, "Offset đường tham chiếu"));
			HtConstructionLine htConstructionLine = PartEditOperations.MnbMhSPxD33(Model, htPoint3_0, htPoint3_1, htPoint3_2, num);
			return string.Format(CultureInfo.InvariantCulture, "Đã tạo Đường tham chiếu song song [{0}] (Offset = {1:0} mm) · Click tiếp hoặc Esc để kết thúc.", htConstructionLine.Label, (num <= 0.5) ? htConstructionLine.Start.DistanceTo(htPoint3_0) : num);
		}, g0hMmTPaRrn.ToList());
	}

	public void MRWMiH7lDrM(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1, HtPoint3 htPoint3_2)
	{
		Edit("Vẽ vòng tròn tham chiếu tạm", () =>
		{
			double num = htPoint3_0.DistanceTo(htPoint3_1);
			if (num < 50.0)
			{
				double num2 = Math.Abs(NwjMCWmaH5Z(ConstructionOffsetMm, "Bán kính"));
				num = ((!(num2 <= 50.0)) ? num2 : 1500.0);
			}
			HtConstructionLine htConstructionLine = PartEditOperations.jP3MhWV49wy(Model, htPoint3_0, num, htPoint3_2);
			return string.Format(CultureInfo.InvariantCulture, "Đã tạo Vòng tròn tham chiếu [{0}] tại tâm ({1:0},{2:0},{3:0}) · Bán kính R = {4:0} mm.", htConstructionLine.Label, htPoint3_0.X, htPoint3_0.Y, htPoint3_0.Z, htConstructionLine.RadiusMm);
		}, g0hMmTPaRrn.ToList());
	}

	public void UtqMiUKdMpj(string string_179)
	{
		if (!string.IsNullOrEmpty(string_179))
		{
			Edit("Xoá đường tham chiếu tạm", () => (!PartEditOperations.qIgMh85fcn2(Model, string_179)) ? "Không tìm thấy đường tham chiếu cần xoá." : string.Format(CultureInfo.InvariantCulture, "Đã xoá 1 đường tham chiếu tạm (còn {0} đường) · Click tiếp hoặc Esc.", Model.ConstructionLines.Count), g0hMmTPaRrn.ToList());
		}
	}

	public void o3AMiL9MJL9()
	{
		if (Model.ConstructionLines.Count != 0)
		{
			Edit("Xoá tất cả đường tham chiếu tạm", () =>
			{
				int num = PartEditOperations.XU8Mh5u2EYy(Model);
				return string.Format(CultureInfo.InvariantCulture, "Đã xoá sạch toàn bộ {0} đường & vòng tròn tham chiếu vẽ tạm.", num);
			}, g0hMmTPaRrn.ToList());
		}
		else
		{
			StatusText = "Hiện không có đường tham chiếu vẽ tạm nào trên mô hình.";
		}
	}

	private void ruUMiCHFQlh()
	{
		try
		{
			ErrorText = string.Empty;
			string text = (CoordInputText ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(text) || (text.IndexOf(',') < 0 && text.IndexOf(' ') < 0 && text.IndexOf(';') < 0 && double.TryParse(text.TrimStart('@').Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && Math.Abs(result) > 1.0 && Host != null && Host.mAKhGzMNWGy(result)))
			{
				return;
			}
			string[] array = text.Split(new string[2] { "->", ";" }, StringSplitOptions.RemoveEmptyEntries);
			HtPoint3 htPoint3_3;
			object obj;
			if (array.Length != 2 || !XNEMiiayEnl(array[0], WorkPlaneZ, out var htPoint3_, out var _) || !XNEMiiayEnl(array[1], WorkPlaneZ, out var htPoint3_2, out var bool_2))
			{
				if (!XNEMiiayEnl(text, WorkPlaneZ, out htPoint3_3, out var bool_3))
				{
					ErrorText = "Cú pháp tọa độ không hợp lệ. Ví dụ: 0,0,0 hoặc @6000,0,0 hoặc 0,0,8000 -> 12000,0,9200.";
					return;
				}
				if (Host != null && Host.h6qhGtSIFiU(htPoint3_3.X, htPoint3_3.Y, htPoint3_3.Z, bool_3))
				{
					return;
				}
				CodeDisplayItem? xaIMNmswJFK = XaIMNmswJFK;
				if (xaIMNmswJFK != null)
				{
					obj = xaIMNmswJFK.Code;
					if (obj != null)
					{
						goto IL_00a5;
					}
				}
				else
				{
					obj = null;
				}
				obj = "Column";
				goto IL_00a5;
			}
			if (bool_2)
			{
				htPoint3_2 = new HtPoint3(htPoint3_.X + htPoint3_2.X, htPoint3_.Y + htPoint3_2.Y, htPoint3_.Z + htPoint3_2.Z);
			}
			qJZMCaBo2CA(htPoint3_, htPoint3_2);
			return;
			IL_00a5:
			switch ((string)obj)
			{
			case "Column":
			case "GableColumn":
			case "MezzanineColumn":
				uX7MCg2vhEP(htPoint3_3);
				break;
			default:
				StatusText = string.Format(CultureInfo.InvariantCulture, "Đã nhận tọa độ ({0:0}, {1:0}, {2:0}) mm. Hãy kích hoạt công cụ Vẽ Dầm/Kèo hoặc nhập 2 điểm 'X1,Y1,Z1 -> X2,Y2,Z2'.", htPoint3_3.X, htPoint3_3.Y, htPoint3_3.Z);
				break;
			}
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
		}
	}

	private static bool XNEMiiayEnl(string string_179, double double_7, out HtPoint3 htPoint3_0, out bool bool_83)
	{
		htPoint3_0 = new HtPoint3(0.0, 0.0, double_7);
		bool_83 = false;
		if (string.IsNullOrWhiteSpace(string_179))
		{
			return false;
		}
		string text = string_179.Trim();
		if (text.StartsWith("@", StringComparison.Ordinal))
		{
			bool_83 = true;
			text = text.Substring(1).Trim();
		}
		string[] array = text.Split(new char[2] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 2)
		{
			return false;
		}
		if (double.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			if (double.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
			{
				double result3 = (bool_83 ? 0.0 : double_7);
				if (array.Length < 3 || double.TryParse(array[2], NumberStyles.Float, CultureInfo.InvariantCulture, out result3))
				{
					htPoint3_0 = new HtPoint3(result, result2, result3);
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private HtISection uVmMieK60nN()
	{
		return YLHMiqvAWj6();
	}

	public void fQMMilW8Pfs(HtPoint3 htPoint3_0, HtPoint3 htPoint3_1)
	{
		List<string> weYJak7DFqw = new List<string>();
		Edit("Vẽ bản mã 3D mới", () =>
		{
			weYJak7DFqw.Add(PartEditOperations.mx3Mhmmnjc6(Model, htPoint3_0, htPoint3_1, Math.Max(20.0, NwjMCWmaH5Z(ManualPlateWidth, "Rộng bản mã")), Math.Max(2.0, NwjMCWmaH5Z(ManualPlateThickness, "Dày bản mã"))));
			return string.Format(CultureInfo.InvariantCulture, "Đã vẽ bản mã 3D dài {0:N0} mm", htPoint3_0.DistanceTo(htPoint3_1));
		}, weYJak7DFqw);
	}

	public void EZpMiMkvCtY(HtPoint3 htPoint3_0)
	{
		ConnectionSample GOxJaYfexGO = SelectedConnectionSample ?? FilteredConnections.FirstOrDefault();
		if (GOxJaYfexGO != null)
		{
			iVLMTlKSSlr.ldvMhkZjyqZ("Gắn liên kết " + GOxJaYfexGO.Code + " tại điểm", Model);
			int num = SteelModelConnectionGenerator.E71M6MtwtZK(Model, htPoint3_0, GOxJaYfexGO);
			wJCMCubNP9D();
			ErrorText = string.Empty;
			HtConnectionComponent htConnectionComponent = Model.Components.LastOrDefault((HtConnectionComponent c) => string.Equals(c.ComponentCode, "LK" + GOxJaYfexGO.Code, StringComparison.OrdinalIgnoreCase));
			rIZMi2D4pto(bool_83: false);
			if (htConnectionComponent != null && htConnectionComponent.PartIds.Count > 0)
			{
				d4yMTedY9qL?.Invoke(htConnectionComponent.PartIds.ToList());
			}
			StatusText = string.Format(CultureInfo.InvariantCulture, "Đã gắn Component liên kết [{0}] ({1} chi tiết 3D) tại nút ({2:0}, {3:0}, {4:0}).", GOxJaYfexGO.DisplayText, num, htPoint3_0.X, htPoint3_0.Y, htPoint3_0.Z);
		}
		else
		{
			ErrorText = "Hãy chọn 1 mẫu liên kết trong danh sách.";
		}
	}

	private HtISection? rwDMi9sF5H3()
	{
		return uVmMieK60nN();
	}

	private void Save()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "Mô hình HT Steel (*.htsteel)|*.htsteel",
			FileName = ((!string.IsNullOrEmpty(RUuMm3E7k0y)) ? Path.GetFileName(RUuMm3E7k0y) : "NhaXuong.htsteel"),
			AddExtension = true
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			Model.ModifiedUtc = DateTime.UtcNow;
			File.WriteAllText(saveFileDialog.FileName, Model.ToJson(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			RUuMm3E7k0y = saveFileDialog.FileName;
			Dc1Mif1UTfq("ModelTitle");
			StatusText = "Đã lưu " + saveFileDialog.FileName;
		}
		catch (Exception ex)
		{
			ErrorText = "Không lưu được file: " + ex.Message;
		}
	}

	private void Open()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Mô hình HT Steel (*.htsteel)|*.htsteel"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			Model = HtSteelModel.FromJson(File.ReadAllText(openFileDialog.FileName, Encoding.UTF8));
			iVLMTlKSSlr.Clear();
			wJCMCubNP9D();
			RUuMm3E7k0y = openFileDialog.FileName;
			FTMMixRu7MY();
			ErrorText = string.Empty;
			rIZMi2D4pto(bool_83: true);
			StatusText = "Đã mở " + openFileDialog.FileName;
		}
		catch (Exception ex)
		{
			ErrorText = "Không mở được file: " + ex.Message;
		}
	}

	private void FTMMixRu7MY()
	{
		HtGeneratorRecord htGeneratorRecord = Model.Generators.FirstOrDefault((HtGeneratorRecord g) => g.Kind == "Warehouse");
		if (htGeneratorRecord == null)
		{
			return;
		}
		HtWarehouseParameters p = JsonConvert.DeserializeObject<HtWarehouseParameters>(htGeneratorRecord.ParametersJson);
		if (p != null)
		{
			FramePresetChoice framePresetChoice = Presets.FirstOrDefault((FramePresetChoice item) => item.Value.ToString() == p.Preset);
			if (framePresetChoice != null)
			{
				SelectedPreset = framePresetChoice;
			}
			SpanMm = p.SpanMm;
			EaveHeightMm = p.EaveHeightMm;
			RoofPitchPercent = p.RoofPitchPercent;
			FrameSpacingMm = p.FrameSpacingMm;
			FrameCount = p.FrameCount;
			IncludeSecondary = p.IncludeSecondary;
			IncludeCrane = p.IncludeCrane;
			IncludeMezzanine = p.IncludeMezzanine;
			IncludeLeanTo = p.IncludeLeanTo;
			IncludeSkylight = p.IncludeSkylight;
		}
	}

	private void NWoMimL5mq2()
	{
		if (Model.Parts.Count == 0 && Model.Grids.Count == 0 && !lo1MNHIt0qB)
		{
			Generate(fit: false);
		}
		iVLMTlKSSlr.ldvMhkZjyqZ("Gắn liên kết khung 2 mái", Model);
		HtSteelModel model = Model;
		CodeDisplayItem selectedEaveVariant = SelectedEaveVariant;
		object obj;
		if (selectedEaveVariant == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedEaveVariant.Code;
			if (obj != null)
			{
				goto IL_0070;
			}
		}
		obj = "VerticalInner";
		goto IL_0070;
		IL_0070:
		int num = SteelModelConnectionGenerator.cvjMQM5n5E7(model, (string?)obj);
		wJCMCubNP9D();
		ErrorText = string.Empty;
		rIZMi2D4pto(bool_83: false);
		StatusText = string.Format(CultureInfo.InvariantCulture, "Đã tự động gắn {0} chi tiết liên kết (Chân cột + Nách khung + Đỉnh kèo) cho toàn bộ khung.", num);
	}

	private void WsRMijw6daM()
	{
		if (g0hMmTPaRrn.Count != 0)
		{
			if (SelectedConnectionSample != null)
			{
				iVLMTlKSSlr.ldvMhkZjyqZ("Gắn liên kết " + SelectedConnectionSample.Code, Model);
				int num = SteelModelConnectionGenerator.wLUM6lR9f2F(Model, g0hMmTPaRrn, SelectedConnectionSample);
				wJCMCubNP9D();
				ErrorText = string.Empty;
				HtConnectionComponent htConnectionComponent = Model.Components.LastOrDefault((HtConnectionComponent htConnectionComponent_1) => string.Equals(htConnectionComponent_1.ComponentCode, "LK" + SelectedConnectionSample.Code, StringComparison.OrdinalIgnoreCase));
				rIZMi2D4pto(bool_83: false);
				if (htConnectionComponent != null && htConnectionComponent.PartIds.Count > 0)
				{
					d4yMTedY9qL?.Invoke(htConnectionComponent.PartIds.ToList());
				}
				StatusText = string.Format(CultureInfo.InvariantCulture, "Đã gắn Component liên kết [{0}] ({1} chi tiết) vào cấu kiện đang chọn.", SelectedConnectionSample.DisplayText, num);
			}
			else
			{
				ErrorText = "Hãy chọn 1 mẫu liên kết trong danh sách.";
			}
		}
		else
		{
			ErrorText = "Hãy chọn ít nhất 1 cột hoặc kèo trên Canvas trước khi gắn mẫu liên kết.";
		}
	}

	private void At0MiNpGrYq()
	{
		iVLMTlKSSlr.ldvMhkZjyqZ("Xoá liên kết", Model);
		int num = SteelModelConnectionGenerator.PBRM63s4hke(Model);
		wJCMCubNP9D();
		ErrorText = string.Empty;
		rIZMi2D4pto(bool_83: false);
		StatusText = ((num <= 0) ? "Chưa có chi tiết liên kết nào trong mô hình." : ("Đã xoá " + num + " chi tiết liên kết (Bản mã / Bu lông)."));
	}

	public ModelSliceFilter cpSMiccbyAV()
	{
		SlicePreset selectedViewSlice = SelectedViewSlice;
		double rangeNegMm = (double.TryParse((FM9MjgiotRt ?? string.Empty).Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) ? result : (selectedViewSlice?.DefaultNegMm ?? (-1200.0)));
		double rangePosMm = (double.TryParse((S3fMjad0Z5K ?? string.Empty).Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) ? result2 : (selectedViewSlice?.DefaultPosMm ?? 1500.0));
		ModelSliceFilter modelSliceFilter2 = new ModelSliceFilter();
		object obj;
		if (selectedViewSlice == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedViewSlice.Mode;
			if (obj != null)
			{
				goto IL_008c;
			}
		}
		obj = "All";
		goto IL_008c;
		IL_009f:
		object obj2;
		modelSliceFilter2.SliceName = (string)obj2;
		modelSliceFilter2.SliceCoordMm = selectedViewSlice?.CoordMm ?? 0.0;
		modelSliceFilter2.RangeNegMm = rangeNegMm;
		modelSliceFilter2.RangePosMm = rangePosMm;
		modelSliceFilter2.CustomOriginX = selectedViewSlice?.CustomOriginX ?? 0.0;
		modelSliceFilter2.CustomOriginY = selectedViewSlice?.CustomOriginY ?? 0.0;
		modelSliceFilter2.CustomNormalX = selectedViewSlice?.CustomNormalX ?? 0.0;
		modelSliceFilter2.CustomNormalY = selectedViewSlice?.CustomNormalY ?? 1.0;
		modelSliceFilter2.ShowColumns = h8fMjKH8jlk;
		modelSliceFilter2.ShowRaftersAndBeams = cDeMjETsLsK;
		modelSliceFilter2.ShowPurlinsAndGirts = pM6Mj41iEGO;
		modelSliceFilter2.ShowBracingAndStruts = LdaMjo7Xgu4;
		modelSliceFilter2.ShowPlatesAndStiffeners = NttMjkYYQ9T;
		modelSliceFilter2.ShowBoltsAndAnchors = EU0MjApxCIf;
		modelSliceFilter2.ShowWelds = w54MjFOrM0C;
		modelSliceFilter2.ShowDimensionsAndTags = UDOMjYkaXbH;
		return modelSliceFilter2;
		IL_008c:
		modelSliceFilter2.SliceMode = (string)obj;
		if (selectedViewSlice == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedViewSlice.Name;
			if (obj2 != null)
			{
				goto IL_009f;
			}
		}
		obj2 = string.Empty;
		goto IL_009f;
	}

	private void h1HMiT58pUh()
	{
		vKqMjOYFdoN = true;
		try
		{
			SlicePreset? suIMjq8DN8K = SuIMjq8DN8K;
			object obj;
			if (suIMjq8DN8K != null)
			{
				obj = suIMjq8DN8K.DisplayLabel;
				if (obj != null)
				{
					goto IL_0028;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_0028;
			IL_0028:
			string f92Jat3FTVO = (string)obj;
			ViewSlices.Clear();
			ViewSlices.Add(new SlicePreset("All", "All", "Toàn bộ mô hình 3D", 0.0, -50000.0, 50000.0));
			foreach (HtLevel item in Model.Levels.OrderBy((HtLevel l) => l.ElevationMm))
			{
				int int_ = ((item.ElevationMm >= 500.0) ? ((item.Title.IndexOf("Xà gồ", StringComparison.OrdinalIgnoreCase) < 0) ? 1 : 2) : 0);
				ViewSlices.Add(new SlicePreset("PlanLevel", item.Name, string.Format(CultureInfo.InvariantCulture, "{0} · {1}", item.Name, item.Title), item.ElevationMm, item.BottomOffsetMm, item.TopOffsetMm, "top", int_));
			}
			foreach (HtGridLine item2 in Model.Grids.Where((HtGridLine g) => Math.Abs(g.End.X - g.Start.X) > Math.Abs(g.End.Y - g.Start.Y)))
			{
				double num = Math.Round(item2.Start.Y, 0);
				string arg = ((Math.Abs(num) >= 100.0) ? "Mặt đứng Khung ngang" : "Mặt đứng Khung đầu hồi");
				ViewSlices.Add(new SlicePreset("GridY", "Trục " + item2.Label, string.Format(CultureInfo.InvariantCulture, "Trục {0} (Y={1:0}mm) · {2}", item2.Label, num, arg), num, -900.0, 900.0, "front", 3));
			}
			foreach (HtGridLine item3 in Model.Grids.Where((HtGridLine g) => Math.Abs(g.End.Y - g.Start.Y) >= Math.Abs(g.End.X - g.Start.X)))
			{
				double num2 = Math.Round(item3.Start.X, 0);
				ViewSlices.Add(new SlicePreset("GridX", "Trục " + item3.Label, string.Format(CultureInfo.InvariantCulture, "Trục {0} (X={1:0}mm) · Mặt đứng Dọc nhà", item3.Label, num2), num2, -1200.0, 1200.0, "side", 4));
			}
			SuIMjq8DN8K = ViewSlices.FirstOrDefault((SlicePreset s) => s.DisplayLabel == f92Jat3FTVO) ?? ViewSlices.FirstOrDefault();
			Dc1Mif1UTfq("SelectedViewSlice");
		}
		finally
		{
			vKqMjOYFdoN = false;
		}
	}

	public void Fk9Mi3GBJST(double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, string string_179 = "MC 2 Điểm")
	{
		vKqMjOYFdoN = true;
		try
		{
			SlicePreset slicePreset = ViewSlices.FirstOrDefault((SlicePreset s) => s.Mode == "Custom2Pt");
			if (slicePreset != null)
			{
				ViewSlices.Remove(slicePreset);
			}
			double customOriginX = 0.5 * (double_7 + double_9);
			double customOriginY = 0.5 * (double_8 + double_10);
			SlicePreset slicePreset2 = new SlicePreset("Custom2Pt", string_179, string.Format(CultureInfo.InvariantCulture, "{0} ({1:0},{2:0} -> {3:0},{4:0})", string_179, double_7, double_8, double_9, double_10), 0.0, double_13, double_14, "front", 3)
			{
				CustomOriginX = customOriginX,
				CustomOriginY = customOriginY,
				CustomNormalX = double_11,
				CustomNormalY = double_12
			};
			ViewSlices.Add(slicePreset2);
			SuIMjq8DN8K = slicePreset2;
			FM9MjgiotRt = double_13.ToString("0", CultureInfo.InvariantCulture);
			S3fMjad0Z5K = double_14.ToString("0", CultureInfo.InvariantCulture);
			Dc1Mif1UTfq("SelectedViewSlice");
			Dc1Mif1UTfq("ViewRangeNegMm");
			Dc1Mif1UTfq("ViewRangePosMm");
		}
		finally
		{
			vKqMjOYFdoN = false;
		}
		ModelSliceFilter obj = cpSMiccbyAV();
		tpDMmPQsj0q?.Invoke(obj);
		StatusText = string.Format(CultureInfo.InvariantCulture, "Đã cắt mặt cắt 2 điểm [{0}] (Dải sâu từ {1:0} đến +{2:0} mm theo hướng nhìn).", string_179, double_13, double_14);
	}

	private void SrTMiZ390D0(bool bool_83 = false)
	{
		ModelSliceFilter modelSliceFilter2 = cpSMiccbyAV();
		tpDMmPQsj0q?.Invoke(modelSliceFilter2);
		if (bool_83 && SuIMjq8DN8K != null && !IsModeDraw)
		{
			Host?.n1IhG5Joncu(SuIMjq8DN8K.AutoView);
		}
		if (IsModeDraw || DrawingSheets.Count > 0)
		{
			YG4MiJDRTds(SuIMjq8DN8K?.TargetSheetIdx);
		}
		if (SuIMjq8DN8K != null)
		{
			StatusText = ((SuIMjq8DN8K.Mode == "All") ? string.Format(CultureInfo.InvariantCulture, "Đang hiển thị toàn bộ mô hình 3D & Bộ {0} bản vẽ kỹ thuật.", Math.Max(6, DrawingSheets.Count)) : string.Format(CultureInfo.InvariantCulture, "Đã áp dụng View Range [{0}] (Từ {1:0} đến +{2:0} mm).", SuIMjq8DN8K.DisplayLabel, modelSliceFilter2.RangeNegMm, modelSliceFilter2.RangePosMm));
		}
	}

	private void UfvMiPgNHki()
	{
		vKqMjOYFdoN = true;
		try
		{
			SuIMjq8DN8K = ViewSlices.FirstOrDefault();
			FM9MjgiotRt = "-50000";
			S3fMjad0Z5K = "50000";
			UDOMjYkaXbH = true;
			w54MjFOrM0C = true;
			EU0MjApxCIf = true;
			NttMjkYYQ9T = true;
			LdaMjo7Xgu4 = true;
			pM6Mj41iEGO = true;
			cDeMjETsLsK = true;
			h8fMjKH8jlk = true;
			Dc1Mif1UTfq("SelectedViewSlice");
			Dc1Mif1UTfq("ViewRangeNegMm");
			Dc1Mif1UTfq("ViewRangePosMm");
			Dc1Mif1UTfq("FilterColumns");
			Dc1Mif1UTfq("FilterRafters");
			Dc1Mif1UTfq("FilterPurlins");
			Dc1Mif1UTfq("FilterBracing");
			Dc1Mif1UTfq("FilterPlates");
			Dc1Mif1UTfq("FilterBolts");
			Dc1Mif1UTfq("FilterWelds");
			Dc1Mif1UTfq("ShowWelds");
			Dc1Mif1UTfq("FilterDims");
		}
		finally
		{
			vKqMjOYFdoN = false;
		}
		liQMiReuKZq();
		Host?.dl9hhUqvsXd();
		StatusText = "Đã khôi phục hiển thị toàn bộ Cao độ, Lưới trục và Bộ lọc đối tượng.";
	}

	private void liQMiReuKZq()
	{
		if (!vKqMjOYFdoN)
		{
			ModelSliceFilter obj = cpSMiccbyAV();
			tpDMmPQsj0q?.Invoke(obj);
			if (IsModeDraw || DrawingSheets.Count > 0)
			{
				YG4MiJDRTds();
			}
		}
	}

	private void YG4MiJDRTds(int? nullable_0 = null)
	{
		if (Model.Parts.Count == 0 && Model.Grids.Count == 0 && !lo1MNHIt0qB)
		{
			Generate(fit: false);
		}
		try
		{
			int TrIJKndbg7P = nullable_0 ?? ((SelectedDrawingSheet != null) ? SelectedDrawingSheet.Index : 0);
			Dictionary<string, ShopDrawingSheet> dictionary = DrawingSheets.Where((ShopDrawingSheet s) => s.IsFrozen).ToDictionary((ShopDrawingSheet s) => s.SheetNumber, (ShopDrawingSheet s) => s, StringComparer.OrdinalIgnoreCase);
			ModelSliceFilter filter = cpSMiccbyAV();
			List<ShopDrawingSheet> list = SteelLayoutDrawingGenerator.viUMUCWYkua(Model, filter);
			DrawingSheets.Clear();
			foreach (ShopDrawingSheet item in list)
			{
				if (!dictionary.TryGetValue(item.SheetNumber, out var value))
				{
					DrawingSheets.Add(item);
					continue;
				}
				value.Index = item.Index;
				DrawingSheets.Add(value);
			}
			AreMCmWtEyk();
			SelectedDrawingSheet = FilteredDrawingSheets.FirstOrDefault((ShopDrawingSheet s) => s.Index == TrIJKndbg7P) ?? DrawingSheets.FirstOrDefault((ShopDrawingSheet s) => s.Index == TrIJKndbg7P) ?? FilteredDrawingSheets.FirstOrDefault() ?? DrawingSheets.FirstOrDefault();
			IsPreviewingDrawing2D = true;
			ErrorText = string.Empty;
			StatusText = string.Format(CultureInfo.InvariantCulture, "Đã dựng trọn bộ {0} tờ bản vẽ kỹ thuật A3 ([G] Lắp dựng · [A] Tổ hợp hàn · [W] Tách phôi CNC · Bảng BOM).", DrawingSheets.Count);
		}
		catch (Exception ex)
		{
			ErrorText = "Không dựng được bản vẽ: " + ex.Message;
		}
	}

	private void Vi5MiD643es()
	{
		if (Model.Parts.Count == 0 && Model.Grids.Count == 0 && !lo1MNHIt0qB)
		{
			Generate(fit: false);
		}
		if (DrawingSheets.Count == 0 && Model.Parts.Count > 0)
		{
			YG4MiJDRTds();
		}
		try
		{
			List<HtPart> source = SelectedParts.ToList();
			HtPart htPart = source.FirstOrDefault((HtPart p) => string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase) || string.Equals(p.Role, "Rafter", StringComparison.OrdinalIgnoreCase) || string.Equals(p.Role, "GableColumn", StringComparison.OrdinalIgnoreCase) || string.Equals(p.Role, "EaveStrut", StringComparison.OrdinalIgnoreCase)) ?? source.FirstOrDefault() ?? Model.Parts.FirstOrDefault((HtPart p) => string.Equals(p.Role, "Column", StringComparison.OrdinalIgnoreCase)) ?? Model.Parts.FirstOrDefault();
			if (htPart == null)
			{
				return;
			}
			ShopDrawingSheet be0JKHgSQLL = ShopDrawingGenerator.ln0MU4Fcixt(Model, htPart, DrawingSheets.Count);
			if (be0JKHgSQLL == null)
			{
				return;
			}
			ShopDrawingSheet shopDrawingSheet2 = DrawingSheets.FirstOrDefault((ShopDrawingSheet s) => string.Equals(s.ViewName, be0JKHgSQLL.ViewName, StringComparison.OrdinalIgnoreCase) || string.Equals(s.SheetTitle, be0JKHgSQLL.SheetTitle, StringComparison.OrdinalIgnoreCase));
			if (shopDrawingSheet2 == null)
			{
				int index = Math.Max(0, DrawingSheets.Count - 1);
				be0JKHgSQLL.Index = index;
				DrawingSheets.Insert(index, be0JKHgSQLL);
				for (int num = 0; num < DrawingSheets.Count; num++)
				{
					DrawingSheets[num].Index = num;
				}
			}
			else
			{
				int index2 = DrawingSheets.IndexOf(shopDrawingSheet2);
				be0JKHgSQLL.Index = shopDrawingSheet2.Index;
				be0JKHgSQLL.SheetNumber = shopDrawingSheet2.SheetNumber;
				DrawingSheets[index2] = be0JKHgSQLL;
			}
			if (K3IMNui1kYQ != "ALL" && K3IMNui1kYQ != "A")
			{
				K3IMNui1kYQ = "ALL";
			}
			AreMCmWtEyk();
			WorkspaceMode = "draw";
			IsPreviewingDrawing2D = true;
			SelectedDrawingSheet = be0JKHgSQLL;
			ErrorText = string.Empty;
			StatusText = string.Format(CultureInfo.InvariantCulture, "Đã xuất Bản vẽ chế tạo Tổ hợp hàn [{0}] ({1}) chuẩn Tekla (MĐ + MB + 3 Mặt cắt A-A, B-B, C-C + 2 Chi tiết phóng đại D1, D2 + BOM Tổ hợp).", be0JKHgSQLL.SheetNumber, be0JKHgSQLL.DisplayLabel);
		}
		catch (Exception ex)
		{
			ErrorText = "Không dựng được bản vẽ tổ hợp: " + ex.Message;
		}
	}

	private void q7OMibcMp85()
	{
		if (Model.Parts.Count == 0 && Model.Grids.Count == 0 && !lo1MNHIt0qB)
		{
			Generate(fit: false);
		}
		if (DrawingSheets.Count == 0 && Model.Parts.Count > 0)
		{
			YG4MiJDRTds();
		}
		try
		{
			HtPart htPart = SelectedParts.ToList().FirstOrDefault((HtPart p) => p.Kind == HtPartKind.Plate) ?? Model.Parts.FirstOrDefault((HtPart p) => p.Kind == HtPartKind.Plate);
			if (htPart == null)
			{
				return;
			}
			ShopDrawingSheet VDrJKL3NSgn = ShopDrawingGenerator.AxZMUkiQjEX(Model, htPart, DrawingSheets.Count);
			if (VDrJKL3NSgn == null)
			{
				return;
			}
			ShopDrawingSheet shopDrawingSheet2 = DrawingSheets.FirstOrDefault((ShopDrawingSheet s) => string.Equals(s.SheetNumber, VDrJKL3NSgn.SheetNumber, StringComparison.OrdinalIgnoreCase));
			if (shopDrawingSheet2 == null)
			{
				int index = Math.Max(0, DrawingSheets.Count - 1);
				VDrJKL3NSgn.Index = index;
				DrawingSheets.Insert(index, VDrJKL3NSgn);
				for (int num = 0; num < DrawingSheets.Count; num++)
				{
					DrawingSheets[num].Index = num;
				}
			}
			else
			{
				int index2 = DrawingSheets.IndexOf(shopDrawingSheet2);
				VDrJKL3NSgn.Index = shopDrawingSheet2.Index;
				DrawingSheets[index2] = VDrJKL3NSgn;
			}
			if (K3IMNui1kYQ != "ALL" && K3IMNui1kYQ != "W")
			{
				K3IMNui1kYQ = "ALL";
			}
			AreMCmWtEyk();
			WorkspaceMode = "draw";
			IsPreviewingDrawing2D = true;
			SelectedDrawingSheet = VDrJKL3NSgn;
			ErrorText = string.Empty;
			StatusText = string.Format(CultureInfo.InvariantCulture, "Đã xuất Bản vẽ tách phôi [W] [{0}] ({1}) chuẩn Tekla Single-Part.", VDrJKL3NSgn.SheetNumber, VDrJKL3NSgn.DisplayLabel);
		}
		catch (Exception ex)
		{
			ErrorText = "Không dựng được bản vẽ tách phôi: " + ex.Message;
		}
	}

	private void pDgMivam06l()
	{
		if (YxWMjtOKuee == null)
		{
			return;
		}
		List<string> list = YxWMjtOKuee.RelatedPartIds;
		if (list == null || list.Count == 0)
		{
			list = (from h in YxWMjtOKuee.Page.PartHits
				select h.mKbT3Jxyt5U into id
				where !string.IsNullOrWhiteSpace(id)
				select id).Distinct(StringComparer.Ordinal).ToList();
		}
		if (list.Count != 0)
		{
			IsPreviewingDrawing2D = false;
			d4yMTedY9qL?.Invoke(list);
			Host?.IjUhhC1jIic();
			StatusText = string.Format(CultureInfo.InvariantCulture, "Đã chọn & zoom tới {0} cấu kiện trên 3D thuộc bản vẽ [{1}].", list.Count, YxWMjtOKuee.SheetNumber);
		}
		else
		{
			StatusText = "Bản vẽ hiện tại là bản vẽ tổng thể (GA / BOM), không gắn riêng một cụm cấu kiện.";
		}
	}

	private void KlTMiBRT73v()
	{
		if (YxWMjtOKuee != null)
		{
			YxWMjtOKuee.IsFrozen = !YxWMjtOKuee.IsFrozen;
			Dc1Mif1UTfq("SelectedSheetStatusSummary");
			int num = FilteredDrawingSheets.IndexOf(YxWMjtOKuee);
			if (num >= 0)
			{
				ShopDrawingSheet yxWMjtOKuee = YxWMjtOKuee;
				FilteredDrawingSheets[num] = yxWMjtOKuee;
				SelectedDrawingSheet = yxWMjtOKuee;
			}
			StatusText = (YxWMjtOKuee.IsFrozen ? string.Format(CultureInfo.InvariantCulture, "Đã KHÓA (Freeze) bản vẽ [{0}] — giữ nguyên mọi chỉnh sửa tay 2D khi cập nhật mô hình.", YxWMjtOKuee.SheetNumber) : string.Format(CultureInfo.InvariantCulture, "Đã MỞ KHÓA (Unfreeze) bản vẽ [{0}].", YxWMjtOKuee.SheetNumber));
		}
	}

	private void picMiGgKbq8()
	{
		if (DrawingSheets.Count == 0)
		{
			YG4MiJDRTds();
		}
		if (nJKMxzSsppK == null)
		{
			ErrorText = "Chưa có cầu nối Revit.";
			return;
		}
		List<ShopDrawingSheet> YwSJKeUUjgs = DrawingSheets.ToList();
		bool W0bJKlvEo6g = CreateRevitSheets;
		nJKMxzSsppK.a5bML6CfNnS((UIApplication app) =>
		{
			string statusText = HtSteelRevitBridge.rJpML0tg4ZR(app.ActiveUIDocument.Document, YwSJKeUUjgs, W0bJKlvEo6g);
			ErrorText = string.Empty;
			StatusText = statusText;
		}, (string err) =>
		{
			ErrorText = "Lỗi xuất bản vẽ Revit: " + err;
		});
	}

	private void JdGMihtmVGo()
	{
		if (DrawingSheets.Count == 0)
		{
			YG4MiJDRTds();
		}
		if (DrawingSheets.Count != 0)
		{
			try
			{
				List<DrawingSheetPage> pages = ((!EVWMNngWSco && SelectedDrawingSheet?.Page != null) ? new List<DrawingSheetPage> { SelectedDrawingSheet.Page } : DrawingSheets.Select((ShopDrawingSheet s) => s.Page).ToList());
				int frameScale = (int)Math.Round(SelectedDrawingSheet?.Page.FrameScale ?? 100.0);
				string connectionName = ((!EVWMNngWSco && SelectedDrawingSheet != null) ? SelectedDrawingSheet.SheetNumber : Model.Name);
				string statusText = AutoCadComInterop.Export(pages, frameScale, connectionName);
				ErrorText = string.Empty;
				StatusText = statusText;
				return;
			}
			catch (Exception ex)
			{
				ErrorText = "Lỗi xuất AutoCAD: " + ex.Message;
				return;
			}
		}
		ErrorText = "Chưa có tờ bản vẽ nào để xuất.";
	}

	private void yBnMiwBdAHf()
	{
		if (Model.Parts.Count == 0 && Model.Grids.Count == 0 && !lo1MNHIt0qB)
		{
			Generate(fit: false);
		}
		if (nJKMxzSsppK != null)
		{
			HtSteelModel XR7JKmhwvu7 = Model;
			bool igeJKjIdiEt = CreateRevitSchedule;
			nJKMxzSsppK.a5bML6CfNnS((UIApplication app) =>
			{
				string statusText = HtSteelRevitBridge.fCRMLrJeMbO(app.ActiveUIDocument.Document, XR7JKmhwvu7, igeJKjIdiEt);
				ErrorText = string.Empty;
				StatusText = statusText;
			}, (string err) =>
			{
				ErrorText = "Lỗi đồng bộ Revit: " + err;
			});
		}
		else
		{
			ErrorText = "Chưa có cầu nối Revit.";
		}
	}

	private void JSSMiQIeygW()
	{
		if (nJKMxzSsppK != null)
		{
			nJKMxzSsppK.a5bML6CfNnS((UIApplication uiapplication_0) =>
			{
				HtSteelModel htSteelModel = HtSteelModelStore.RTsMH9mqlGF(uiapplication_0.ActiveUIDocument.Document, Model.ProjectId);
				if (htSteelModel == null)
				{
					ErrorText = "Chưa có mô hình HT Steel nào được lưu trong file Revit này.";
				}
				else
				{
					Model = htSteelModel;
					iVLMTlKSSlr.Clear();
					wJCMCubNP9D();
					FTMMixRu7MY();
					ErrorText = string.Empty;
					rIZMi2D4pto(bool_83: true);
					StatusText = string.Format(CultureInfo.InvariantCulture, "Đã nạp mô hình '{0}' ({1} cấu kiện) từ DataStorage của Revit.", Model.Name, Model.Parts.Count);
				}
			}, (string string_179) =>
			{
				ErrorText = "Lỗi nạp từ Revit: " + string_179;
			});
		}
		else
		{
			ErrorText = "Chưa có cầu nối Revit.";
		}
	}

	private void IumMi6hm2Vj()
	{
		if (nJKMxzSsppK == null)
		{
			ErrorText = "Chưa có cầu nối Revit.";
			return;
		}
		string oc4JK3cTeV9 = Model.ProjectId;
		nJKMxzSsppK.a5bML6CfNnS((UIApplication app) =>
		{
			string statusText = HtSteelRevitBridge.DZBMLXPSBQ0(app.ActiveUIDocument.Document, oc4JK3cTeV9);
			ErrorText = string.Empty;
			StatusText = statusText;
		}, (string err) =>
		{
			ErrorText = "Lỗi xoá khỏi Revit: " + err;
		});
	}

	private static string mAZMiroH9t0()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "HtSteel_LastSession.json");
	}

	public void t2qMiXaonOe()
	{
		if (b9kMT84uPeq)
		{
			return;
		}
		try
		{
			Model.ModifiedUtc = DateTime.UtcNow;
			HtSteelSessionSnapshot htSteelSessionSnapshot = new HtSteelSessionSnapshot
			{
				ModelJson = Model.ToJson(),
				CurrentFile = RUuMm3E7k0y,
				FrameSubMode = EL7MNsSpsWE,
				IsManualBlankModel = lo1MNHIt0qB,
				GridXSpacings = My5MNLb6Ha3,
				GridXLabels = yM4MNCDUXiC,
				GridYSpacings = wxVMNihM6ec,
				GridYLabels = JcwMNeCdQij,
				LevelElevations = PpMMNlhddpE,
				LevelTitles = ce4MNMNZ0bc,
				WorkPlaneZ = TFTMNxwxik2
			};
			CodeDisplayItem? xaIMNmswJFK = XaIMNmswJFK;
			object obj;
			if (xaIMNmswJFK == null)
			{
				obj = null;
			}
			else
			{
				obj = xaIMNmswJFK.Code;
				if (obj != null)
				{
					goto IL_00bd;
				}
			}
			obj = "Column";
			goto IL_00bd;
			IL_00d4:
			object obj2;
			htSteelSessionSnapshot.ManualSectionLabel = (string)obj2;
			CodeDisplayItem? codeDisplayItem2 = fpHMN0LoRuV;
			object obj3;
			if (codeDisplayItem2 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = codeDisplayItem2.Code;
				if (obj3 != null)
				{
					goto IL_010a;
				}
			}
			obj3 = "Tapered3";
			goto IL_010a;
			IL_010a:
			htSteelSessionSnapshot.ManualRafterStyleCode = (string)obj3;
			htSteelSessionSnapshot.ManualRafterSegments = sQNMN6OxfIc;
			htSteelSessionSnapshot.ManualSpliceRatioPercent = AqcMNruIerl;
			htSteelSessionSnapshot.ManualHApex = YHTMNX9YXoJ;
			htSteelSessionSnapshot.ManualMark = WRyMNNXGkBD;
			htSteelSessionSnapshot.ManualMaterial = kg8MNcePHS6;
			htSteelSessionSnapshot.ManualHStart = xWvMNTKV3WR;
			htSteelSessionSnapshot.ManualHEnd = csBMN3Z5kO9;
			htSteelSessionSnapshot.ManualWidth = glIMNZN06ti;
			htSteelSessionSnapshot.ManualTw = A87MNP54cB5;
			htSteelSessionSnapshot.ManualTf = kCvMNRKPvuI;
			htSteelSessionSnapshot.ManualRotDeg = wTFMNJpn6nr;
			htSteelSessionSnapshot.ManualAnchor = JefMNDvYRrb;
			htSteelSessionSnapshot.ManualColBotZ = xqEMNbjkQ9B;
			htSteelSessionSnapshot.ManualColTopZ = IBXMNvZvDwj;
			htSteelSessionSnapshot.RoofPitchPercent = eqnMmUIGytV;
			string contents = JsonConvert.SerializeObject(htSteelSessionSnapshot, Formatting.Indented);
			File.WriteAllText(mAZMiroH9t0(), contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return;
			IL_00bd:
			htSteelSessionSnapshot.ManualRoleCode = (string)obj;
			SectionPreset? cjnMNjQ8Kfj = CjnMNjQ8Kfj;
			if (cjnMNjQ8Kfj == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = cjnMNjQ8Kfj.Label;
				if (obj2 != null)
				{
					goto IL_00d4;
				}
			}
			obj2 = string.Empty;
			goto IL_00d4;
		}
		catch
		{
		}
	}

	public bool gPnMi0Ulrhc()
	{
		try
		{
			string path = mAZMiroH9t0();
			if (!File.Exists(path))
			{
				return false;
			}
			string value = File.ReadAllText(path, Encoding.UTF8);
			if (string.IsNullOrWhiteSpace(value))
			{
				return false;
			}
			HtSteelSessionSnapshot IBTJKDMHQ6N = JsonConvert.DeserializeObject<HtSteelSessionSnapshot>(value);
			if (IBTJKDMHQ6N == null || string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ModelJson))
			{
				return false;
			}
			HtSteelModel htSteelModel = HtSteelModel.FromJson(IBTJKDMHQ6N.ModelJson);
			if (htSteelModel != null && (htSteelModel.Parts.Count != 0 || htSteelModel.Grids.Count != 0))
			{
				b9kMT84uPeq = true;
				try
				{
					Model = htSteelModel;
					RUuMm3E7k0y = IBTJKDMHQ6N.CurrentFile ?? string.Empty;
					lo1MNHIt0qB = IBTJKDMHQ6N.IsManualBlankModel;
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.FrameSubMode))
					{
						FrameSubMode = IBTJKDMHQ6N.FrameSubMode;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.GridXSpacings))
					{
						My5MNLb6Ha3 = IBTJKDMHQ6N.GridXSpacings;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.GridXLabels))
					{
						yM4MNCDUXiC = IBTJKDMHQ6N.GridXLabels;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.GridYSpacings))
					{
						wxVMNihM6ec = IBTJKDMHQ6N.GridYSpacings;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.GridYLabels))
					{
						JcwMNeCdQij = IBTJKDMHQ6N.GridYLabels;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.LevelElevations))
					{
						PpMMNlhddpE = IBTJKDMHQ6N.LevelElevations;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.LevelTitles))
					{
						ce4MNMNZ0bc = IBTJKDMHQ6N.LevelTitles;
					}
					WorkPlaneZ = IBTJKDMHQ6N.WorkPlaneZ;
					CodeDisplayItem codeDisplayItem2 = ManualRoleOptions.FirstOrDefault((CodeDisplayItem r) => string.Equals(r.Code, IBTJKDMHQ6N.ManualRoleCode, StringComparison.OrdinalIgnoreCase));
					if (codeDisplayItem2 != null)
					{
						XaIMNmswJFK = codeDisplayItem2;
					}
					SectionPreset sectionPreset = PresetSections.FirstOrDefault((SectionPreset s) => string.Equals(s.Label, IBTJKDMHQ6N.ManualSectionLabel, StringComparison.OrdinalIgnoreCase));
					if (sectionPreset != null)
					{
						CjnMNjQ8Kfj = sectionPreset;
					}
					CodeDisplayItem codeDisplayItem3 = ManualRafterStyleOptions.FirstOrDefault((CodeDisplayItem r) => string.Equals(r.Code, IBTJKDMHQ6N.ManualRafterStyleCode, StringComparison.OrdinalIgnoreCase));
					if (codeDisplayItem3 != null)
					{
						fpHMN0LoRuV = codeDisplayItem3;
					}
					ManualRafterSegments = ((IBTJKDMHQ6N.ManualRafterSegments <= 0) ? 2 : IBTJKDMHQ6N.ManualRafterSegments);
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualSpliceRatioPercent))
					{
						ManualSpliceRatioPercent = IBTJKDMHQ6N.ManualSpliceRatioPercent;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualHApex))
					{
						ManualHApex = IBTJKDMHQ6N.ManualHApex;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualMark))
					{
						ManualMark = IBTJKDMHQ6N.ManualMark;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualMaterial))
					{
						ManualMaterial = IBTJKDMHQ6N.ManualMaterial;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualHStart))
					{
						ManualHStart = IBTJKDMHQ6N.ManualHStart;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualHEnd))
					{
						ManualHEnd = IBTJKDMHQ6N.ManualHEnd;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualWidth))
					{
						ManualWidth = IBTJKDMHQ6N.ManualWidth;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualTw))
					{
						ManualTw = IBTJKDMHQ6N.ManualTw;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualTf))
					{
						ManualTf = IBTJKDMHQ6N.ManualTf;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualRotDeg))
					{
						ManualRotDeg = IBTJKDMHQ6N.ManualRotDeg;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualAnchor))
					{
						ManualAnchor = IBTJKDMHQ6N.ManualAnchor;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualColBotZ))
					{
						ManualColBotZ = IBTJKDMHQ6N.ManualColBotZ;
					}
					if (!string.IsNullOrWhiteSpace(IBTJKDMHQ6N.ManualColTopZ))
					{
						ManualColTopZ = IBTJKDMHQ6N.ManualColTopZ;
					}
					if (IBTJKDMHQ6N.RoofPitchPercent > 0.1)
					{
						RoofPitchPercent = IBTJKDMHQ6N.RoofPitchPercent;
					}
					FTMMixRu7MY();
					rIZMi2D4pto(bool_83: true);
					StatusText = string.Format(CultureInfo.InvariantCulture, "Đã tự động khôi phục phiên làm việc gần nhất ({0} cấu kiện, {1} liên kết).", Model.Parts.Count, Model.Components.Count);
					return true;
				}
				finally
				{
					b9kMT84uPeq = false;
				}
			}
			return false;
		}
		catch
		{
			b9kMT84uPeq = false;
			return false;
		}
	}

	private void rIZMi2D4pto(bool bool_83)
	{
		jKmMC1dVHah();
		RKhMiFV086f();
		h1HMiT58pUh();
		RoleSummaries.Clear();
		foreach (IGrouping<string, HtPart> item in (from p in Model.Parts
			group p by p.Role).OrderBy((IGrouping<string, HtPart> g) => g.Key, StringComparer.Ordinal))
		{
			RoleSummaries.Add(new RoleSummaryItem(item.Key, item.Count(), item.Sum((HtPart p) => p.WeightKg)));
		}
		PartRows.Clear();
		foreach (HtPart item2 in Model.Parts.OrderBy((HtPart p) => p.Role, StringComparer.Ordinal).ThenBy((HtPart p) => p.Mark, StringComparer.Ordinal))
		{
			PartRows.Add(new PartListItem(item2));
		}
		if ((IsModeDraw || DrawingSheets.Count > 0) && Model.Parts.Count > 0)
		{
			YG4MiJDRTds();
		}
		Dc1Mif1UTfq("ModelStats");
		Dc1Mif1UTfq("DetachedCountText");
		Dc1Mif1UTfq("PartCountText");
		Dc1Mif1UTfq("AssemblyCountText");
		Dc1Mif1UTfq("TotalWeightText");
		Dc1Mif1UTfq("ModelTitle");
		xuSMmZafwlJ?.Invoke(bool_83);
		C6RMC3gLnb8(g0hMmTPaRrn.Where((string string_179) => Model.Parts.Any((HtPart p) => p.Id == string_179)).ToList());
		t2qMiXaonOe();
	}

	private bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			Dc1Mif1UTfq(name);
			return true;
		}
		return false;
	}

	private void Dc1Mif1UTfq([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	private void UgvMiIefSTt()
	{
		SetManualFamilyCommand = new RelayCommand((object object_2) =>
		{
			ManualFamily = (object_2 as string) ?? "column";
		});
		PlaceColumnAtGridCommand = new RelayCommand((object object_2) =>
		{
			W5UMipdN3JG();
		});
		SaveUserSectionCommand = new RelayCommand((object object_2) =>
		{
			E9yMioKCU3P();
		});
		DeleteUserSectionCommand = new RelayCommand((object object_2) =>
		{
			N9TMikfodud();
		});
		SetRotationPresetCommand = new RelayCommand((object object_2) =>
		{
			ManualRotDeg = (object_2 as string) ?? "0";
		});
		SetColumnRefCommand = new RelayCommand((object object_2) =>
		{
			if (int.TryParse(object_2 as string, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				ColumnRefIndex = result;
			}
		});
		ResetSectionNameCommand = new RelayCommand((object object_2) =>
		{
			b5ZMTK0iNCM = false;
			mPKMiKYjwPC();
		});
		zpwMiEjcWMt();
		PropertyChanged += YnvMeV8RK5e;
		KuvMTkaBroP = false;
		Vi1MiW5rDpg(bool_83: true);
		OssMigWDH9d(CjnMNjQ8Kfj);
		RKhMiFV086f();
	}

	internal static string dbYMiynhVYf(string? role)
	{
		switch (role ?? string.Empty)
		{
		case "MezzanineColumn":
		case "GableColumn":
		case "Column":
			return "column";
		default:
			return "beam";
		case "Girt":
		case "Purlin":
			return "purlin";
		case "Bracing":
		case "SagRod":
		case "TieStrut":
			return "brace";
		case "Rafter":
			return "rafter";
		case "Plate":
			return "plate";
		}
	}

	private static bool KKlMiSvHKSp(string string_179, string string_180)
	{
		switch (string_180)
		{
		case "column":
			if (!(string_179 == "I") && !(string_179 == "IT"))
			{
				return string_179 == "BOX";
			}
			return true;
		case "rafter":
			if (!(string_179 == "I"))
			{
				return string_179 == "IT";
			}
			return true;
		default:
			return false;
		case "purlin":
			if (!(string_179 == "C"))
			{
				return string_179 == "Z";
			}
			return true;
		case "brace":
			switch (string_179)
			{
			default:
				return string_179 == "I";
			case "L":
			case "D":
			case "BOX":
			case "C":
				return true;
			}
		case "beam":
			switch (string_179)
			{
			default:
				return string_179 == "C";
			case "I":
			case "IT":
			case "BOX":
				return true;
			}
		}
	}

	private void Vi1MiW5rDpg(bool bool_83)
	{
		FamilyRoleOptions.Clear();
		foreach (CodeDisplayItem item in ManualRoleOptions.Where((CodeDisplayItem codeDisplayItem_7) => dbYMiynhVYf(codeDisplayItem_7.Code) == PXyMT74qJIK))
		{
			FamilyRoleOptions.Add(item);
		}
		if (PXyMT74qJIK != "plate" && (SelectedManualRoleOption == null || dbYMiynhVYf(SelectedManualRoleOption.Code) != PXyMT74qJIK) && FamilyRoleOptions.Count > 0)
		{
			SelectedManualRoleOption = FamilyRoleOptions[0];
		}
		else if (bool_83 && SelectedManualRoleOption != null)
		{
			Dc1Mif1UTfq("SelectedManualRoleOption");
		}
		EN2Mi8UCIrV();
		string[] array = new string[9] { "IsFamilyColumn", "IsFamilyBeam", "IsFamilyRafter", "IsFamilyPurlin", "IsFamilyBrace", "IsFamilyPlate", "IsFamilyMember", "IsFamilyLinear", "FamilyHint" };
		foreach (string name in array)
		{
			Dc1Mif1UTfq(name);
		}
		if (!bool_83)
		{
			StatusText = "Dựng thủ công · " + FamilyHint;
		}
	}

	private void EN2Mi8UCIrV()
	{
		SectionPreset cjnMNjQ8Kfj = CjnMNjQ8Kfj;
		FamilySections.Clear();
		foreach (SectionPreset item in PresetSections.Where((SectionPreset sectionPreset_17) => KKlMiSvHKSp(D4lMi7188Qr(sectionPreset_17), PXyMT74qJIK)))
		{
			FamilySections.Add(item);
		}
		if (cjnMNjQ8Kfj != null && !FamilySections.Contains(cjnMNjQ8Kfj) && FamilySections.Count > 0 && PXyMT74qJIK != "plate")
		{
			SelectedManualSectionPreset = FamilySections[0];
		}
	}

	private static string qf1Mi5FHRjI(double double_7)
	{
		return double_7.ToString("0.##", CultureInfo.InvariantCulture);
	}

	private string KOaMiuZtiVS()
	{
		double num = xE1MiAT3Tyu(ManualHStart, 0.0);
		double num2 = xE1MiAT3Tyu(ManualHEnd, num);
		double num3 = xE1MiAT3Tyu(ManualWidth, 0.0);
		double double_ = xE1MiAT3Tyu(ManualTw, 0.0);
		double num4 = xE1MiAT3Tyu(ManualTf, 0.0);
		double num5 = xE1MiAT3Tyu(ManualBBottom, num3);
		double num6 = xE1MiAT3Tyu(ManualTfBottom, num4);
		int num7;
		string text;
		string text2;
		string text3;
		string text4;
		switch (hntMTOo5SMY)
		{
		case "C":
			return "C" + qf1Mi5FHRjI(num) + "x" + qf1Mi5FHRjI(num3) + "x" + qf1Mi5FHRjI(double_);
		case "Z":
			return "Z" + qf1Mi5FHRjI(num) + "x" + qf1Mi5FHRjI(num3) + "x" + qf1Mi5FHRjI(double_);
		case "L":
			return "L" + qf1Mi5FHRjI(num) + "x" + qf1Mi5FHRjI(num3) + "x" + qf1Mi5FHRjI(double_);
		default:
			if (!(Math.Abs(num5 - num3) >= 0.01))
			{
				num7 = ((Math.Abs(num6 - num4) < 0.01) ? 1 : 0);
				if (num7 != 0)
				{
					text = qf1Mi5FHRjI(num3);
					goto IL_013e;
				}
			}
			else
			{
				num7 = 0;
			}
			text = qf1Mi5FHRjI(num3) + "/" + qf1Mi5FHRjI(num5);
			goto IL_013e;
		case "BOX":
			return "BOX-" + qf1Mi5FHRjI(num) + "x" + qf1Mi5FHRjI(num3) + "x" + qf1Mi5FHRjI(double_);
		case "D":
			{
				return "D" + qf1Mi5FHRjI(num);
			}
			IL_013e:
			text2 = text;
			text3 = ((num7 != 0) ? qf1Mi5FHRjI(num4) : (qf1Mi5FHRjI(num4) + "/" + qf1Mi5FHRjI(num6)));
			text4 = ((!(hntMTOo5SMY == "IT") || Math.Abs(num - num2) <= 0.01) ? qf1Mi5FHRjI(num) : ("(" + qf1Mi5FHRjI(num) + "-" + qf1Mi5FHRjI(num2) + ")"));
			return "I-" + text4 + "x" + text2 + "x" + qf1Mi5FHRjI(double_) + "x" + text3;
		}
	}

	internal static string KRcMi1gPjPm(string? name, double double_7, double double_8)
	{
		string text = (name ?? string.Empty).Trim().ToUpperInvariant();
		if (text.StartsWith("TG-D", StringComparison.Ordinal) || text.StartsWith("ROD", StringComparison.Ordinal) || (text.Length >= 2 && text[0] == 'D' && char.IsDigit(text[1])))
		{
			return "D";
		}
		if (text.Contains("-Z") || (text.Length >= 2 && text[0] == 'Z' && char.IsDigit(text[1])))
		{
			return "Z";
		}
		if (text.Contains("-C") && !text.StartsWith("CT-", StringComparison.Ordinal) && !text.StartsWith("CSL-", StringComparison.Ordinal) && !text.StartsWith("CMP-", StringComparison.Ordinal))
		{
			return "C";
		}
		if (text.Length < 2 || (text[0] != 'C' && text[0] != 'U') || !char.IsDigit(text[1]))
		{
			if (text.Contains("-L") || (text.Length >= 2 && text[0] == 'L' && char.IsDigit(text[1])))
			{
				return "L";
			}
			if (text.StartsWith("RHS", StringComparison.Ordinal) || text.StartsWith("SHS", StringComparison.Ordinal) || text.StartsWith("BOX", StringComparison.Ordinal))
			{
				return "BOX";
			}
			if (!(Math.Abs(double_7 - double_8) > 0.01))
			{
				return "I";
			}
			return "IT";
		}
		return "C";
	}

	private static string D4lMi7188Qr(SectionPreset sectionPreset_17)
	{
		if (string.IsNullOrEmpty(sectionPreset_17.Kind))
		{
			return KRcMi1gPjPm(sectionPreset_17.Label, sectionPreset_17.DepthStart, sectionPreset_17.DepthEnd);
		}
		return sectionPreset_17.Kind;
	}

	private static string odVMiOEMBTn(string string_179)
	{
		if (string_179 == "IT")
		{
			return "I";
		}
		return string_179;
	}

	internal HtISection YLHMiqvAWj6()
	{
		string text = hntMTOo5SMY;
		string string_ = (string.IsNullOrWhiteSpace(ManualMaterial) ? "Q355" : ManualMaterial.Trim());
		double num = Math.Max(6.0, NwjMCWmaH5Z(ManualHStart, (text == "D") ? "Đường kính d" : "H"));
		double num2 = ((text == "IT") ? Math.Max(12.0, NwjMCWmaH5Z(ManualHEnd, "H cuối")) : num);
		double num3 = ((text == "D") ? num : Math.Max(6.0, NwjMCWmaH5Z(ManualWidth, "B")));
		double num4 = ((!(text == "D")) ? Math.Max(1.0, NwjMCWmaH5Z(ManualTw, (!(text == "I") && !(text == "IT")) ? "t" : "tw")) : num);
		double num5;
		switch (text)
		{
		case "D":
			num5 = num * 0.5;
			break;
		default:
			num5 = num4;
			break;
		case "I":
		case "IT":
			num5 = Math.Max(1.5, NwjMCWmaH5Z(ManualTf, "tf"));
			break;
		}
		double num6 = num5;
		double num7 = ((!(text == "I") && !(text == "IT")) ? num3 : Math.Max(0.0, xE1MiAT3Tyu(ManualBBottom, num3)));
		double num8 = ((!(text == "I") && !(text == "IT")) ? num6 : Math.Max(0.0, xE1MiAT3Tyu(ManualTfBottom, num6)));
		if (!(num7 >= 1.0))
		{
			num7 = num3;
		}
		if (!(num8 >= 0.5))
		{
			num8 = num6;
		}
		if (text == "I" || text == "IT")
		{
			if (!(num4 < num3))
			{
				throw new InvalidOperationException("tw phải nhỏ hơn B cánh.");
			}
			if (!(num6 + num8 < Math.Min(num, num2)))
			{
				throw new InvalidOperationException("tf trên + tf dưới phải nhỏ hơn H.");
			}
		}
		else if (text != "D" && 2.0 * num4 >= Math.Min(num, num3))
		{
			throw new InvalidOperationException("Chiều dày t quá lớn so với kích thước tiết diện.");
		}
		string text2 = (apMMTabNQ3M ?? string.Empty).Trim();
		if (text2.Length == 0 || odVMiOEMBTn(KRcMi1gPjPm(text2, num, num2)) != odVMiOEMBTn(text))
		{
			text2 = KOaMiuZtiVS();
		}
		HtISection htISection = PartEditOperations.BroMh78v835(text2, string_, num, num2, num3, num4, num6);
		htISection.BottomFlangeWidthStart = num7;
		htISection.BottomFlangeWidthEnd = num7;
		htISection.BottomFlangeThickness = num8;
		return htISection;
	}

	private void OssMigWDH9d(SectionPreset? sectionPreset_17)
	{
		if (sectionPreset_17 != null)
		{
			MAMMTEWjv12 = true;
			try
			{
				ManualSectionKind = D4lMi7188Qr(sectionPreset_17);
				ManualHStart = qf1Mi5FHRjI(sectionPreset_17.DepthStart);
				ManualHEnd = qf1Mi5FHRjI(sectionPreset_17.DepthEnd);
				ManualWidth = qf1Mi5FHRjI(sectionPreset_17.FlangeWidth);
				ManualTw = qf1Mi5FHRjI(sectionPreset_17.WebThickness);
				ManualTf = qf1Mi5FHRjI(sectionPreset_17.FlangeThickness);
				ManualBBottom = qf1Mi5FHRjI((sectionPreset_17.BottomWidth <= 0.0) ? sectionPreset_17.FlangeWidth : sectionPreset_17.BottomWidth);
				ManualTfBottom = qf1Mi5FHRjI((sectionPreset_17.BottomFlangeThickness <= 0.0) ? sectionPreset_17.FlangeThickness : sectionPreset_17.BottomFlangeThickness);
				ManualSectionName = sectionPreset_17.Label;
				b5ZMTK0iNCM = false;
			}
			finally
			{
				MAMMTEWjv12 = false;
			}
			mPKMiKYjwPC();
		}
	}

	private bool TE7MiawamyS(SectionPreset sectionPreset_17)
	{
		if (!(odVMiOEMBTn(D4lMi7188Qr(sectionPreset_17)) == odVMiOEMBTn(hntMTOo5SMY)) || !(Math.Abs(sectionPreset_17.DepthStart - xE1MiAT3Tyu(ManualHStart, -1.0)) < 0.05) || !(Math.Abs(sectionPreset_17.DepthEnd - xE1MiAT3Tyu(ManualHEnd, -1.0)) < 0.05) || !(Math.Abs(sectionPreset_17.FlangeWidth - xE1MiAT3Tyu(ManualWidth, -1.0)) < 0.05) || !(Math.Abs(sectionPreset_17.WebThickness - xE1MiAT3Tyu(ManualTw, -1.0)) < 0.05))
		{
			return false;
		}
		if (IsSecKindI)
		{
			return Math.Abs(sectionPreset_17.FlangeThickness - xE1MiAT3Tyu(ManualTf, -1.0)) < 0.05;
		}
		return true;
	}

	private void mPKMiKYjwPC()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (MAMMTEWjv12)
		{
			return;
		}
		if (!b5ZMTK0iNCM)
		{
			MAMMTEWjv12 = true;
			try
			{
				SectionPreset cjnMNjQ8Kfj = CjnMNjQ8Kfj;
				ManualSectionName = ((cjnMNjQ8Kfj != null && TE7MiawamyS(cjnMNjQ8Kfj)) ? cjnMNjQ8Kfj.Label : KOaMiuZtiVS());
			}
			finally
			{
				MAMMTEWjv12 = false;
			}
		}
		PointCollection pointCollection = new PointCollection();
		try
		{
			foreach (V2 item in HtPartSolidBuilder.KthMwTYXbaf(YLHMiqvAWj6(), SelectedManualRoleOption?.Code))
			{
				pointCollection.Add(new Point(item.X, item.Y));
			}
		}
		catch
		{
		}
		((Freezable)pointCollection).Freeze();
		SectionPreviewPoints = pointCollection;
		Dc1Mif1UTfq("SectionSummary");
		Dc1Mif1UTfq("PreviewH");
		Dc1Mif1UTfq("PreviewB");
	}

	private void zpwMiEjcWMt()
	{
		try
		{
			if (!File.Exists(UserSectionFile))
			{
				return;
			}
			List<V6ZCNwJqcOM1JbYT9Vg1> list = JsonConvert.DeserializeObject<List<V6ZCNwJqcOM1JbYT9Vg1>>(File.ReadAllText(UserSectionFile));
			if (list == null)
			{
				return;
			}
			foreach (V6ZCNwJqcOM1JbYT9Vg1 d in list.Where((V6ZCNwJqcOM1JbYT9Vg1 v6ZCNwJqcOM1JbYT9Vg) => !string.IsNullOrWhiteSpace(v6ZCNwJqcOM1JbYT9Vg.Label)))
			{
				if (!PresetSections.Any((SectionPreset p) => string.Equals(p.Label, d.Label, StringComparison.OrdinalIgnoreCase)))
				{
					PresetSections.Add(new SectionPreset(d.Label, d.Kind, d.H1, d.H2, d.B, d.Tw, d.Tf, d.Bb, d.Tfb, bool_1: true));
				}
			}
		}
		catch
		{
		}
	}

	private void rGVMi4u7fMV()
	{
		List<V6ZCNwJqcOM1JbYT9Vg1> value = (from p in PresetSections
			where p.IsUser
			select new V6ZCNwJqcOM1JbYT9Vg1
			{
				Label = p.Label,
				Kind = D4lMi7188Qr(p),
				H1 = p.DepthStart,
				H2 = p.DepthEnd,
				B = p.FlangeWidth,
				Tw = p.WebThickness,
				Tf = p.FlangeThickness,
				Bb = p.BottomWidth,
				Tfb = p.BottomFlangeThickness
			}).ToList();
		Directory.CreateDirectory(Path.GetDirectoryName(UserSectionFile));
		File.WriteAllText(UserSectionFile, JsonConvert.SerializeObject(value, Formatting.Indented));
	}

	private void E9yMioKCU3P()
	{
		try
		{
			ErrorText = string.Empty;
			HtISection cIHJKwcCKS3 = YLHMiqvAWj6();
			if (PresetSections.FirstOrDefault((SectionPreset p) => !p.IsUser && string.Equals(p.Label, cIHJKwcCKS3.Name, StringComparison.OrdinalIgnoreCase)) != null)
			{
				throw new InvalidOperationException("Tên \"" + cIHJKwcCKS3.Name + "\" trùng tiết diện mẫu có sẵn. Hãy đặt tên khác.");
			}
			SectionPreset sectionPreset = new SectionPreset(cIHJKwcCKS3.Name, hntMTOo5SMY, cIHJKwcCKS3.DepthStart, cIHJKwcCKS3.DepthEnd, cIHJKwcCKS3.TopFlangeWidthStart, cIHJKwcCKS3.WebThickness, cIHJKwcCKS3.TopFlangeThickness, cIHJKwcCKS3.BottomFlangeWidthStart, cIHJKwcCKS3.BottomFlangeThickness, bool_1: true);
			SectionPreset sectionPreset2 = PresetSections.FirstOrDefault((SectionPreset p) => p.IsUser && string.Equals(p.Label, cIHJKwcCKS3.Name, StringComparison.OrdinalIgnoreCase));
			if (sectionPreset2 != null)
			{
				PresetSections[PresetSections.IndexOf(sectionPreset2)] = sectionPreset;
			}
			else
			{
				PresetSections.Add(sectionPreset);
			}
			rGVMi4u7fMV();
			EN2Mi8UCIrV();
			SelectedManualSectionPreset = sectionPreset;
			StatusText = "Đã lưu tiết diện \"" + cIHJKwcCKS3.Name + "\" vào thư viện (" + UserSectionFile + ").";
		}
		catch (Exception ex)
		{
			ErrorText = "Lưu tiết diện: " + ex.Message;
		}
	}

	private void N9TMikfodud()
	{
		SectionPreset cjnMNjQ8Kfj = CjnMNjQ8Kfj;
		if (cjnMNjQ8Kfj == null || !cjnMNjQ8Kfj.IsUser)
		{
			ErrorText = "Chỉ xoá được tiết diện do người dùng định nghĩa (đánh dấu ★).";
			return;
		}
		PresetSections.Remove(cjnMNjQ8Kfj);
		try
		{
			rGVMi4u7fMV();
		}
		catch (Exception ex)
		{
			ErrorText = ex.Message;
		}
		EN2Mi8UCIrV();
		if (FamilySections.Count > 0)
		{
			SelectedManualSectionPreset = FamilySections[0];
		}
		StatusText = "Đã xoá tiết diện \"" + cjnMNjQ8Kfj.Label + "\" khỏi thư viện.";
	}

	private static double xE1MiAT3Tyu(string? string_179, double double_7)
	{
		if (!string.IsNullOrWhiteSpace(string_179))
		{
			if (double.TryParse(string_179.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			return double_7;
		}
		return double_7;
	}

	private void RKhMiFV086f()
	{
		if (Model == null)
		{
			return;
		}
		List<HtGridLine> source = (from g in Model.Grids
			where !(Math.Abs(g.End.X - g.Start.X) >= 10.0) && Math.Abs(g.End.Y - g.Start.Y) > 100.0
			orderby g.Start.X
			select g).ToList();
		List<HtGridLine> source2 = (from g in Model.Grids
			where !(Math.Abs(g.End.Y - g.Start.Y) >= 10.0) && Math.Abs(g.End.X - g.Start.X) > 100.0
			orderby g.Start.Y
			select g).ToList();
		t6cMiYP9lJn(GridXNames, source.Select((HtGridLine g) => GridName(g)).Distinct().ToList());
		t6cMiYP9lJn(GridYNames, source2.Select((HtGridLine g) => GridName(g)).Distinct().ToList());
		if (YCOMTAca4O3 == null || !GridXNames.Contains(YCOMTAca4O3))
		{
			SelectedGridXName = GridXNames.FirstOrDefault();
		}
		if (V3OMTFA1eAB == null || !GridYNames.Contains(V3OMTFA1eAB))
		{
			SelectedGridYName = GridYNames.FirstOrDefault();
		}
		List<LevelOption> list = (from l in Model.Levels
			orderby l.ElevationMm
			select new LevelOption(string.IsNullOrWhiteSpace(l.Title) ? l.Name : l.Title, l.ElevationMm)).ToList();
		if (list.Count != LevelOptions.Count || !list.Zip(LevelOptions, (LevelOption a, LevelOption b) => a.DisplayName == b.DisplayName).All((bool t) => t))
		{
			LevelOptions.Clear();
			foreach (LevelOption item in list)
			{
				LevelOptions.Add(item);
			}
		}
		Dc1Mif1UTfq("ColumnLocationText");
		if (ApplyRoofSystemCommand != null)
		{
			wUhMeP5GgSt();
		}
		if (ApplyWallSystemCommand != null)
		{
			eO8Me5c0gVL();
		}
		if (ApplyCanopyCommand != null)
		{
			PlSMClmRo6A();
		}
		if (ApplyBracingCommand != null)
		{
			fNlMLkBvYyD();
		}
	}

	private static string GridName(HtGridLine g)
	{
		if (!string.IsNullOrWhiteSpace(g.Name))
		{
			return g.Name.Trim();
		}
		return "?";
	}

	private static void t6cMiYP9lJn(ObservableCollection<string> observableCollection_24, List<string> list_5)
	{
		if (observableCollection_24.SequenceEqual(list_5))
		{
			return;
		}
		observableCollection_24.Clear();
		foreach (string item in list_5)
		{
			observableCollection_24.Add(item);
		}
	}

	private bool c1YMidG4mOG(out double double_7, out double double_8, out string string_179)
	{
		double num = 0.0;
		double_8 = 0.0;
		double_7 = num;
		string_179 = string.Empty;
		HtGridLine htGridLine = Model?.Grids.FirstOrDefault((HtGridLine htGridLine_0) => !(Math.Abs(htGridLine_0.End.X - htGridLine_0.Start.X) >= 10.0) && Math.Abs(htGridLine_0.End.Y - htGridLine_0.Start.Y) > 100.0 && string.Equals(GridName(htGridLine_0), YCOMTAca4O3, StringComparison.Ordinal));
		HtGridLine htGridLine2 = Model?.Grids.FirstOrDefault((HtGridLine htGridLine_0) => !(Math.Abs(htGridLine_0.End.Y - htGridLine_0.Start.Y) >= 10.0) && Math.Abs(htGridLine_0.End.X - htGridLine_0.Start.X) > 100.0 && string.Equals(GridName(htGridLine_0), V3OMTFA1eAB, StringComparison.Ordinal));
		if (htGridLine == null || htGridLine2 == null)
		{
			return false;
		}
		double_7 = htGridLine.Start.X;
		double_8 = htGridLine2.Start.Y;
		string_179 = GridName(htGridLine) + "-" + GridName(htGridLine2);
		return true;
	}

	private void W5UMipdN3JG()
	{
		if (!c1YMidG4mOG(out var double_, out var double_2, out var string_))
		{
			ErrorText = "Chưa chọn được giao lưới (trục X và trục Y). Hãy 'Cập nhật Lưới' trước.";
		}
		else
		{
			SsPMizHRmWo(double_, double_2, string_);
		}
	}

	internal static void B3rMitbVsuL(int int_10, double double_7, double double_8, double double_9, out double double_10, out double double_11)
	{
		int num = int_10 / 3;
		double num2 = (double)(int_10 % 3 - 1) * double_8 * 0.5;
		double num3 = (double)(1 - num) * double_9 * 0.5;
		double num4 = double_7 * Math.PI / 180.0;
		double num5 = Math.Cos(num4);
		double num6 = Math.Sin(num4);
		double num7 = 0.0 - Math.Sin(num4);
		double num8 = Math.Cos(num4);
		double_10 = 0.0 - (num2 * num5 + num3 * num7);
		double_11 = 0.0 - (num2 * num6 + num3 * num8);
	}

	private void SsPMizHRmWo(double double_7, double double_8, string? string_179)
	{
		List<string> BjdJK0rCYSc = new List<string>();
		Edit("Dựng cột thép", () =>
		{
			double num = NwjMCWmaH5Z(ManualColBotZ, "Z chân cột");
			double num2 = NwjMCWmaH5Z(ManualColTopZ, "Z đỉnh cột");
			if (!(num2 - num >= 200.0))
			{
				throw new InvalidOperationException("Z đỉnh cột phải lớn hơn Z chân ít nhất 200 mm (đang: " + qf1Mi5FHRjI(num) + " → " + qf1Mi5FHRjI(num2) + ").");
			}
			double num3 = NwjMCWmaH5Z(ManualOffsetX, "eX");
			double num4 = NwjMCWmaH5Z(ManualOffsetY, "eY");
			double num5 = NwjMCWmaH5Z(ManualRotDeg, "Góc xoay");
			CodeDisplayItem? xaIMNmswJFK = XaIMNmswJFK;
			object obj;
			if (xaIMNmswJFK != null)
			{
				obj = xaIMNmswJFK.Code;
				if (obj != null)
				{
					goto IL_00a8;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Column";
			goto IL_00a8;
			IL_00a8:
			string text = (string)obj;
			if (dbYMiynhVYf(text) != "column")
			{
				text = "Column";
			}
			HtISection htISection = uVmMieK60nN();
			double double_9 = Math.Max(htISection.TopFlangeWidthStart, htISection.BottomFlangeWidthStart);
			double double_10 = 0.0;
			double double_11 = 0.0;
			if (!KuvMTkaBroP)
			{
				B3rMitbVsuL(aMcMToaxRuw, num5, double_9, htISection.DepthStart, out double_10, out double_11);
			}
			string GaTJKI8Ott5 = PartEditOperations.ECDMhvB5PJQ(Model, double_7, double_8, num, num2, htISection, text, ManualMark, num5, KuvMTkaBroP ? LCmMCOn6U8p() : HtSectionAnchor.Center, num3 + double_10, num4 + double_11, KuvMTkaBroP);
			BjdJK0rCYSc.Add(GaTJKI8Ott5);
			if (!IncludeConnections || (!(text == "Column") && !(text == "GableColumn")))
			{
				goto IL_0184;
			}
			HtSteelModel model = Model;
			string primaryPartId = GaTJKI8Ott5;
			CodeDisplayItem selectedEaveVariant = SelectedEaveVariant;
			object obj2;
			if (selectedEaveVariant == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedEaveVariant.Code;
				if (obj2 != null)
				{
					goto IL_032a;
				}
			}
			obj2 = "VerticalInner";
			goto IL_032a;
			IL_032a:
			SteelModelConnectionGenerator.DycM6CWynwX(model, "PEB_BASE_PLATE", primaryPartId, null, (string?)obj2, null);
			goto IL_0184;
			IL_0184:
			HtPart htPart = Model.Parts.FirstOrDefault((HtPart p) => p.Id == GaTJKI8Ott5);
			string text2 = ((string_179 == null) ? string.Format(CultureInfo.InvariantCulture, "điểm ({0:0}, {1:0})", double_7, double_8) : ("giao " + string_179));
			return string.Format(CultureInfo.InvariantCulture, "Đã dựng {0} [{1}] {2} tại {3} · {4} tại eX={5:0}, eY={6:0} · xoay {7:0.#}° · Z {8:0} → {9:0} · tim cột ({10:0}, {11:0})", PartRoleDisplay.Display(text), ManualMark, htISection.Name, text2, KuvMTkaBroP ? "tự chỉnh trục khoẻ" : A4rMT1keiYn[aMcMToaxRuw], num3, num4, htPart?.RotationDegrees ?? num5, num, num2, htPart?.Start.X ?? double_7, htPart?.Start.Y ?? double_8);
		}, BjdJK0rCYSc);
	}

	private void YnvMeV8RK5e(object? sender, PropertyChangedEventArgs e)
	{
		string text = e.PropertyName ?? string.Empty;
		if (text == "SelectedManualSectionPreset")
		{
			OssMigWDH9d(CjnMNjQ8Kfj);
		}
		else if (text == "SelectedManualRoleOption")
		{
			string text2 = dbYMiynhVYf(XaIMNmswJFK?.Code);
			if (text2 != PXyMT74qJIK)
			{
				ManualFamily = text2;
			}
		}
		else if (Array.IndexOf(mxXMT5OrvpD, text) >= 0)
		{
			mPKMiKYjwPC();
		}
		else if (Array.IndexOf(Fe0MTuhxm5u, text) >= 0)
		{
			Dc1Mif1UTfq("PreviewEx");
			Dc1Mif1UTfq("PreviewEy");
			Dc1Mif1UTfq("PreviewRot");
			Dc1Mif1UTfq("ColumnHeightText");
		}
	}

	private void vqqMenTMVXP()
	{
		if (!a9VM3vsfBKA)
		{
			a9VM3vsfBKA = true;
			PropertyChanged += XyTMesfgY9Q;
		}
	}

	private void XyTMesfgY9Q(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedComponentInputs")
		{
			OXHMeHJeTKW();
			VDnMeChtHis();
		}
		else if (e.PropertyName == "SelectedCompVariant")
		{
			Dc1Mif1UTfq("CompEdgeStartLabel");
			Dc1Mif1UTfq("CompEdgeEndLabel");
		}
	}

	private static string F(double v)
	{
		return v.ToString("0.#", CultureInfo.InvariantCulture);
	}

	private void OXHMeHJeTKW()
	{
		HtConnectionComponent htConnectionComponent = vJ1Mc5omvME;
		if (htConnectionComponent != null)
		{
			CompBoltEdgeStart = F(htConnectionComponent.BoltEdgeStartMm);
			CompBoltEdgeEnd = F(htConnectionComponent.BoltEdgeEndMm);
			CompBoltRowSpacing = htConnectionComponent.BoltRowSpacing ?? string.Empty;
			CompHoleTol = F(htConnectionComponent.BoltHoleToleranceMm);
			CompCapThk = F(htConnectionComponent.CapPlateThicknessMm);
			CompHaunchLen = F(htConnectionComponent.HaunchLengthMm);
			CompHaunchDepth = F(htConnectionComponent.HaunchDepthMm);
			CompWeldPlate = F(htConnectionComponent.WeldPlateMm);
			CompWeldStiff = F(htConnectionComponent.WeldStiffenerMm);
			Dc1Mif1UTfq("CompEdgeStartLabel");
			Dc1Mif1UTfq("CompEdgeEndLabel");
		}
		else
		{
			CompPreview = null;
		}
	}

	private void SecMeUND9tW(HtConnectionComponent htConnectionComponent_1)
	{
		htConnectionComponent_1.BoltEdgeStartMm = Math.Max(0.0, NwjMCWmaH5Z(CompBoltEdgeStart, "e1"));
		htConnectionComponent_1.BoltEdgeEndMm = Math.Max(0.0, NwjMCWmaH5Z(CompBoltEdgeEnd, "e2"));
		string text = (CompBoltRowSpacing ?? string.Empty).Trim();
		if (text.Length > 0 && SteelModelConnectionGenerator.ybFMQyWSEND(text).Count == 0)
		{
			throw new FormatException("Danh sách bước hàng bu lông \"" + text + "\" không đúng cú pháp (vd: 100 2*120 90).");
		}
		htConnectionComponent_1.BoltRowSpacing = text;
		htConnectionComponent_1.BoltHoleToleranceMm = Math.Max(0.0, NwjMCWmaH5Z(CompHoleTol, "Dung sai lỗ"));
		htConnectionComponent_1.CapPlateThicknessMm = Math.Max(0.0, NwjMCWmaH5Z(CompCapThk, "Dày bản nắp"));
		htConnectionComponent_1.HaunchLengthMm = Math.Max(0.0, NwjMCWmaH5Z(CompHaunchLen, "Dài nách"));
		htConnectionComponent_1.HaunchDepthMm = Math.Max(0.0, NwjMCWmaH5Z(CompHaunchDepth, "Cao nách"));
		htConnectionComponent_1.WeldPlateMm = Math.Max(0.0, NwjMCWmaH5Z(CompWeldPlate, "Hàn bản bích"));
		htConnectionComponent_1.WeldStiffenerMm = Math.Max(0.0, NwjMCWmaH5Z(CompWeldStiff, "Hàn sườn"));
	}

	private static string r1gMeLS8DwB()
	{
		string result = SteelModelConnectionGenerator.LastLayoutWarning ?? string.Empty;
		SteelModelConnectionGenerator.LastLayoutWarning = string.Empty;
		return result;
	}

	private void VDnMeChtHis()
	{
		HtConnectionComponent htConnectionComponent = vJ1Mc5omvME;
		if (htConnectionComponent == null || Model == null)
		{
			CompPreview = null;
			return;
		}
		try
		{
			CompPreview = ConnectionSideViewBuilder.biBMP485Ybe(Model, htConnectionComponent);
		}
		catch
		{
			CompPreview = null;
		}
	}

	private void cq9MeiGfAaB()
	{
		ApplyRoofSystemCommand = new RelayCommand((object object_2) =>
		{
			UStMeNivXYa();
		});
		DeleteRoofSystemCommand = new RelayCommand((object object_2) =>
		{
			BACMecPntVv();
		});
		ApplyRoofRowShiftCommand = new RelayCommand((object object_2) =>
		{
			oAyMejdaa8H();
		});
		ClearRoofRowShiftsCommand = new RelayCommand((object object_2) =>
		{
			V0OM3gvcORx.Clear();
			RoofRowShift = "0";
			lelMemm7Rsf();
		});
		ApplyMonitorCommand = new RelayCommand((object object_2) =>
		{
			nwUMeTxoxRu();
		});
		DeleteMonitorCommand = new RelayCommand((object object_2) =>
		{
			MBLMe3axt7h();
		});
		Of7Meexjx3k();
		PresetSections.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			Of7Meexjx3k();
		};
		PropertyChanged += XHnMelRyjcu;
		wUhMeP5GgSt();
	}

	private void Of7Meexjx3k()
	{
		SectionPreset gdwM30AK5nG = GdwM30AK5nG;
		SectionPreset sectionPreset = pO8M3tZPNsW;
		SectionPreset kJ5M3dZJl3A = KJ5M3dZJl3A;
		SectionPreset sectionPreset2 = wvPM3p5rrWP;
		RoofPurlinSections.Clear();
		RoofFrameSections.Clear();
		foreach (SectionPreset presetSection in PresetSections)
		{
			string text = D4lMi7188Qr(presetSection);
			if (text == "C" || text == "Z")
			{
				RoofPurlinSections.Add(presetSection);
			}
			if (text == "I" || text == "BOX")
			{
				RoofFrameSections.Add(presetSection);
			}
		}
		RoofSectionOption = ((gdwM30AK5nG != null && RoofPurlinSections.Contains(gdwM30AK5nG)) ? gdwM30AK5nG : (RoofPurlinSections.FirstOrDefault((SectionPreset o) => o.Label.StartsWith("XG-Z200", StringComparison.OrdinalIgnoreCase)) ?? RoofPurlinSections.FirstOrDefault()));
		MonPurlinSection = ((sectionPreset != null && RoofPurlinSections.Contains(sectionPreset)) ? sectionPreset : (RoofPurlinSections.FirstOrDefault((SectionPreset o) => o.Label.StartsWith("XG-C", StringComparison.OrdinalIgnoreCase)) ?? RoofPurlinSections.FirstOrDefault()));
		SectionPreset sectionPreset3 = RoofFrameSections.FirstOrDefault((SectionPreset o) => o.Label.StartsWith("TC-H", StringComparison.OrdinalIgnoreCase)) ?? RoofFrameSections.FirstOrDefault();
		MonPostSection = ((kJ5M3dZJl3A != null && RoofFrameSections.Contains(kJ5M3dZJl3A)) ? kJ5M3dZJl3A : sectionPreset3);
		MonRafterSection = ((sectionPreset2 == null || !RoofFrameSections.Contains(sectionPreset2)) ? sectionPreset3 : sectionPreset2);
	}

	private void XHnMelRyjcu(object? sender, PropertyChangedEventArgs e)
	{
		if (DreM3a30pJF)
		{
			return;
		}
		if (Array.IndexOf(YH5M3BeBA9s, e.PropertyName) < 0)
		{
			if (e.PropertyName == "SelectedComponentInputs")
			{
				knxMeZs2FRx();
			}
		}
		else
		{
			lelMemm7Rsf();
		}
	}

	private static HtISection J7IMeMOVBed(SectionPreset sectionPreset_17, string string_179)
	{
		HtISection htISection = PartEditOperations.BroMh78v835(sectionPreset_17.Label, (!string.IsNullOrWhiteSpace(string_179)) ? string_179.Trim() : "Q355", sectionPreset_17.DepthStart, sectionPreset_17.DepthEnd, sectionPreset_17.FlangeWidth, sectionPreset_17.WebThickness, sectionPreset_17.FlangeThickness);
		if (!(sectionPreset_17.BottomWidth <= 0.0))
		{
			htISection.BottomFlangeWidthStart = sectionPreset_17.BottomWidth;
			htISection.BottomFlangeWidthEnd = sectionPreset_17.BottomWidth;
		}
		if (sectionPreset_17.BottomFlangeThickness > 0.0)
		{
			htISection.BottomFlangeThickness = sectionPreset_17.BottomFlangeThickness;
		}
		return htISection;
	}

	private IEnumerable<string> bHJMe9219n1()
	{
		if (!(KYLM3GRfnfl == "Mái trái"))
		{
			if (KYLM3GRfnfl == "Mái phải")
			{
				return new string[1] { "R" };
			}
			return new string[2] { "L", "R" };
		}
		return new string[1] { "L" };
	}

	private void jWUMexxkhZe(HtRoofSystem htRoofSystem_0, bool bool_83)
	{
		htRoofSystem_0.GridFrom = bswM3hWw5ZL ?? string.Empty;
		htRoofSystem_0.GridTo = H8rM3wdUydd ?? string.Empty;
		htRoofSystem_0.EdgeStartMm = Math.Max(0.0, VJ3M99XAPZn(B3VM3Qc1Vxo, "e1 nách", 0.0));
		htRoofSystem_0.EdgeEndMm = Math.Max(0.0, VJ3M99XAPZn(HPdM36KV19k, "e2 đỉnh", 200.0));
		htRoofSystem_0.MaxSpacingMm = Math.Max(300.0, VJ3M99XAPZn(dhjM3rvQxFB, "Bước tối đa", 1500.0));
		string text = (RDcM3XrsFVR ?? string.Empty).Trim();
		if (!bool_83 || text.Length <= 0 || SteelModelConnectionGenerator.ybFMQyWSEND(text).Count != 0)
		{
			htRoofSystem_0.SpacingList = text;
			htRoofSystem_0.RowOverrides = V0OM3gvcORx.Select((HtRowOverride o) => new HtRowOverride
			{
				Index = o.Index,
				ShiftMm = o.ShiftMm
			}).ToList();
			if (GdwM30AK5nG != null)
			{
				htRoofSystem_0.Section = J7IMeMOVBed(GdwM30AK5nG, ManualMaterial);
			}
			htRoofSystem_0.FlipLip = BlSM32B3CuP;
			htRoofSystem_0.Lapped = zyMM3frJ6oy;
			htRoofSystem_0.LapPercent = Math.Max(0.0, Math.Min(30.0, VJ3M99XAPZn(zVCM3S8YuTN, "% nối chồng", 10.0)));
			htRoofSystem_0.OverhangStartMm = Math.Max(0.0, VJ3M99XAPZn(LRCM3WLv7o5, "Console đầu", 0.0));
			htRoofSystem_0.OverhangEndMm = Math.Max(0.0, VJ3M99XAPZn(U0lM38lev5Y, "Console cuối", 0.0));
			htRoofSystem_0.Cleats = CtVM3IaRwxS;
			htRoofSystem_0.SagRodLines = ((!(MN1M35JrIUd == "Tự động")) ? ((int)xE1MiAT3Tyu(MN1M35JrIUd, -1.0)) : (-1));
			htRoofSystem_0.SagRodDiameterMm = Math.Max(8.0, VJ3M99XAPZn(HM8M3uNUerr, "ĐK ty giằng", 12.0));
			return;
		}
		throw new FormatException("Danh sách bước \"" + text + "\" không đúng cú pháp (vd: 1350 6*1400).");
		double VJ3M99XAPZn(string string_179, string string_180, double double_7)
		{
			if (!bool_83)
			{
				return xE1MiAT3Tyu(string_179, double_7);
			}
			return NwjMCWmaH5Z(string_179, string_180);
		}
	}

	private void lelMemm7Rsf()
	{
		if (Model != null)
		{
			try
			{
				string side = bHJMe9219n1().First();
				HtRoofSystem htRoofSystem = new HtRoofSystem
				{
					Side = side
				};
				jWUMexxkhZe(htRoofSystem, bool_83: false);
				RoofPurlinPreviewData roofPurlinPreviewData2 = RoofPurlinGenerator.Preview(Model, htRoofSystem);
				if (roofPurlinPreviewData2 != null)
				{
					roofPurlinPreviewData2.SelectedRow = NpDM37nQUyi;
				}
				RoofPreview = roofPurlinPreviewData2;
				if (roofPurlinPreviewData2 == null)
				{
					RoofStatus = "Chưa nhận ra khung kèo 2 mái (cần ít nhất 2 khung có kèo).";
				}
				else if (roofPurlinPreviewData2.Warning.Length <= 0)
				{
					RoofStatus = ((roofPurlinPreviewData2.Bays.Count <= 0) ? string.Empty : string.Format(CultureInfo.InvariantCulture, "{0} nhịp · {1} hàng/nhịp · L = {2:0} mm · dốc {3:0.##}°", roofPurlinPreviewData2.Bays.Count, roofPurlinPreviewData2.Bays[0].Rows.Count, roofPurlinPreviewData2.Bays[0].FullLength, roofPurlinPreviewData2.SlopeDeg));
				}
				else
				{
					RoofStatus = roofPurlinPreviewData2.Warning;
				}
				return;
			}
			catch (Exception ex)
			{
				RoofPreview = null;
				RoofStatus = "⚠ " + ex.Message;
				return;
			}
		}
		RoofPreview = null;
	}

	private void oAyMejdaa8H()
	{
		if (NpDM37nQUyi >= 0)
		{
			double num = xE1MiAT3Tyu(SLQM3OHg2TU, 0.0);
			V0OM3gvcORx.RemoveAll((HtRowOverride htRowOverride_0) => htRowOverride_0.Index == NpDM37nQUyi);
			if (!(Math.Abs(num) <= 0.5))
			{
				V0OM3gvcORx.Add(new HtRowOverride
				{
					Index = NpDM37nQUyi,
					ShiftMm = num
				});
			}
			lelMemm7Rsf();
			StatusText = "Đã ghi đè hàng " + (NpDM37nQUyi + 1) + " (" + ((num < 0.0) ? string.Empty : "+") + num.ToString("0", CultureInfo.InvariantCulture) + " mm). Bấm 'Tạo / Cập nhật' để dựng lại.";
		}
		else
		{
			ErrorText = "Hãy click chọn 1 hàng xà gồ trên hình trước.";
		}
	}

	private void UStMeNivXYa()
	{
		List<string> LYNJKul0h3Z = new List<string>();
		Edit("Hệ xà gồ mái theo mặt", () =>
		{
			foreach (string side in bHJMe9219n1())
			{
				HtRoofSystem htRoofSystem_ = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "RoofPurlin" && s.Side == side) ?? new HtRoofSystem
				{
					Kind = "RoofPurlin",
					Side = side
				};
				jWUMexxkhZe(htRoofSystem_, bool_83: true);
				RoofPurlinGenerator.fuiMrJmeWyc(Model, htRoofSystem_, wDgM3yv5O9J);
				LYNJKul0h3Z.Add(RoofPurlinGenerator.LastReport);
			}
			return string.Join("  |  ", LYNJKul0h3Z);
		}, Array.Empty<string>());
		RoofStatus = string.Join("  |  ", LYNJKul0h3Z);
		Dc1Mif1UTfq("HasRoofSystem");
	}

	private void BACMecPntVv()
	{
		Edit("Xoá hệ xà gồ mái", () =>
		{
			int num = 0;
			foreach (string side in bHJMe9219n1())
			{
				HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "RoofPurlin" && s.Side == side);
				if (htRoofSystem != null)
				{
					RoofPurlinGenerator.pMHMrR3wfCi(Model, htRoofSystem);
					num++;
				}
			}
			return (num != 0) ? ("Đã xoá " + num + " hệ xà gồ mái (xà gồ, ty giằng, con bọ của hệ).") : "Chưa có hệ xà gồ mái để xoá.";
		}, Array.Empty<string>());
		Dc1Mif1UTfq("HasRoofSystem");
	}

	private void nwUMeTxoxRu()
	{
		string report = string.Empty;
		Edit("Khung nóc gió", () =>
		{
			HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "Monitor") ?? new HtRoofSystem
			{
				Kind = "Monitor",
				Side = "C"
			};
			htRoofSystem.GridFrom = FM6M3KdsXB8 ?? string.Empty;
			htRoofSystem.GridTo = zs9M3EPIW0b ?? string.Empty;
			htRoofSystem.ThroatWidthMm = Math.Max(600.0, NwjMCWmaH5Z(UcXM3499qws, "Bề rộng họng"));
			htRoofSystem.NeckHeightMm = Math.Max(200.0, NwjMCWmaH5Z(plnM3o90PDh, "Cao cổ"));
			htRoofSystem.MonitorOverhangMm = Math.Max(0.0, NwjMCWmaH5Z(D7gM3kWZxSl, "Vươn mái nóc"));
			htRoofSystem.MonitorSlopePercent = (string.IsNullOrWhiteSpace(gqrM3AMWWyp) ? (-1.0) : Math.Max(0.0, NwjMCWmaH5Z(gqrM3AMWWyp, "Dốc mái nóc")));
			htRoofSystem.MonitorPurlinRows = Math.Max(1, (int)NwjMCWmaH5Z(vbCM3F2A4r6, "Số hàng xà gồ nóc"));
			htRoofSystem.NeckGirtRows = Math.Max(0, (int)NwjMCWmaH5Z(Jr4M3YZJbOA, "Số hàng đố cổ"));
			if (KJ5M3dZJl3A != null)
			{
				htRoofSystem.PostSection = J7IMeMOVBed(KJ5M3dZJl3A, ManualMaterial);
			}
			if (wvPM3p5rrWP != null)
			{
				htRoofSystem.MonitorRafterSection = J7IMeMOVBed(wvPM3p5rrWP, ManualMaterial);
			}
			if (pO8M3tZPNsW != null)
			{
				htRoofSystem.Section = J7IMeMOVBed(pO8M3tZPNsW, ManualMaterial);
			}
			htRoofSystem.Cleats = CtVM3IaRwxS;
			if (htRoofSystem.ThroatWidthMm * 0.5 + htRoofSystem.MonitorOverhangMm < 400.0)
			{
				throw new InvalidOperationException("Họng nóc gió quá hẹp.");
			}
			RoofPurlinGenerator.fuiMrJmeWyc(Model, htRoofSystem, bool_0: false);
			report = RoofPurlinGenerator.LastReport;
			return report;
		}, Array.Empty<string>());
		if (report.Length > 0)
		{
			RoofStatus = report;
		}
		Dc1Mif1UTfq("HasMonitor");
		lelMemm7Rsf();
	}

	private void MBLMe3axt7h()
	{
		Edit("Xoá khung nóc gió", () =>
		{
			HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "Monitor");
			if (htRoofSystem != null)
			{
				RoofPurlinGenerator.pMHMrR3wfCi(Model, htRoofSystem);
				return "Đã xoá khung nóc gió; xà gồ mái chính đã rải lại tới đỉnh.";
			}
			return "Chưa có khung nóc gió.";
		}, Array.Empty<string>());
		Dc1Mif1UTfq("HasMonitor");
		lelMemm7Rsf();
	}

	private void knxMeZs2FRx()
	{
		if (Model == null || g0hMmTPaRrn.Count == 0)
		{
			return;
		}
		HtRoofSystem cgFJKo4LbXs = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.PartIds.Any((string id) => g0hMmTPaRrn.Contains(id)));
		if (cgFJKo4LbXs == null)
		{
			return;
		}
		DreM3a30pJF = true;
		try
		{
			if (cgFJKo4LbXs.Kind == "Monitor")
			{
				MonGridFrom = ((cgFJKo4LbXs.GridFrom.Length <= 0) ? GridYNames.FirstOrDefault() : cgFJKo4LbXs.GridFrom);
				MonGridTo = ((cgFJKo4LbXs.GridTo.Length <= 0) ? GridYNames.LastOrDefault() : cgFJKo4LbXs.GridTo);
				MonThroat = OQ7M9NT4FM0(cgFJKo4LbXs.ThroatWidthMm);
				MonNeck = OQ7M9NT4FM0(cgFJKo4LbXs.NeckHeightMm);
				MonOverhang = OQ7M9NT4FM0(cgFJKo4LbXs.MonitorOverhangMm);
				MonSlope = ((cgFJKo4LbXs.MonitorSlopePercent < 0.0) ? string.Empty : OQ7M9NT4FM0(cgFJKo4LbXs.MonitorSlopePercent));
				MonPurlinRows = cgFJKo4LbXs.MonitorPurlinRows.ToString(CultureInfo.InvariantCulture);
				MonGirtRows = cgFJKo4LbXs.NeckGirtRows.ToString(CultureInfo.InvariantCulture);
				StatusText = "Đang sửa Khung nóc gió (" + cgFJKo4LbXs.Id + "). Sửa thông số rồi bấm 'Tạo / Cập nhật nóc gió'.";
				return;
			}
			bool flag = Model.RoofSystems.Any((HtRoofSystem s) => s.Kind == "RoofPurlin" && s.Side != cgFJKo4LbXs.Side);
			HtSteelWorkspaceViewModel htSteelWorkspaceViewModel2 = this;
			string roofSide;
			if (flag)
			{
				roofSide = "Cả 2 mái";
			}
			else
			{
				roofSide = ((cgFJKo4LbXs.Side == "R") ? "Mái phải" : "Mái trái");
			}
			htSteelWorkspaceViewModel2.RoofSide = roofSide;
			RoofGridFrom = ((cgFJKo4LbXs.GridFrom.Length <= 0) ? GridYNames.FirstOrDefault() : cgFJKo4LbXs.GridFrom);
			RoofGridTo = ((cgFJKo4LbXs.GridTo.Length <= 0) ? GridYNames.LastOrDefault() : cgFJKo4LbXs.GridTo);
			RoofE1 = OQ7M9NT4FM0(cgFJKo4LbXs.EdgeStartMm);
			RoofE2 = OQ7M9NT4FM0(cgFJKo4LbXs.EdgeEndMm);
			RoofMaxSpacing = OQ7M9NT4FM0(cgFJKo4LbXs.MaxSpacingMm);
			RoofSpacingList = cgFJKo4LbXs.SpacingList ?? string.Empty;
			RoofSectionOption = RoofPurlinSections.FirstOrDefault((SectionPreset o) => string.Equals(o.Label, cgFJKo4LbXs.Section?.Name, StringComparison.OrdinalIgnoreCase)) ?? RoofSectionOption;
			RoofFlipLip = cgFJKo4LbXs.FlipLip;
			RoofLapped = cgFJKo4LbXs.Lapped;
			RoofLapPct = OQ7M9NT4FM0(cgFJKo4LbXs.LapPercent);
			RoofOverStart = OQ7M9NT4FM0(cgFJKo4LbXs.OverhangStartMm);
			RoofOverEnd = OQ7M9NT4FM0(cgFJKo4LbXs.OverhangEndMm);
			RoofCleats = cgFJKo4LbXs.Cleats;
			RoofSag = ((cgFJKo4LbXs.SagRodLines >= 0) ? cgFJKo4LbXs.SagRodLines.ToString(CultureInfo.InvariantCulture) : "Tự động");
			RoofSagDia = OQ7M9NT4FM0(cgFJKo4LbXs.SagRodDiameterMm);
			V0OM3gvcORx.Clear();
			V0OM3gvcORx.AddRange(cgFJKo4LbXs.RowOverrides.Select((HtRowOverride o) => new HtRowOverride
			{
				Index = o.Index,
				ShiftMm = o.ShiftMm
			}));
			StatusText = "Đang sửa Hệ xà gồ mái " + ((cgFJKo4LbXs.Side == "R") ? "phải" : "trái") + ". Sửa thông số / click hàng trên hình rồi bấm 'Tạo / Cập nhật'.";
		}
		finally
		{
			DreM3a30pJF = false;
		}
		lelMemm7Rsf();
	}

	private void wUhMeP5GgSt()
	{
		if (bswM3hWw5ZL == null || !GridYNames.Contains(bswM3hWw5ZL))
		{
			bswM3hWw5ZL = GridYNames.FirstOrDefault();
		}
		if (H8rM3wdUydd == null || !GridYNames.Contains(H8rM3wdUydd))
		{
			H8rM3wdUydd = GridYNames.LastOrDefault();
		}
		if (FM6M3KdsXB8 == null || !GridYNames.Contains(FM6M3KdsXB8))
		{
			FM6M3KdsXB8 = ((GridYNames.Count > 2) ? GridYNames[1] : GridYNames.FirstOrDefault());
		}
		if (zs9M3EPIW0b == null || !GridYNames.Contains(zs9M3EPIW0b))
		{
			zs9M3EPIW0b = ((GridYNames.Count <= 2) ? GridYNames.LastOrDefault() : GridYNames[GridYNames.Count - 2]);
		}
		Dc1Mif1UTfq("RoofGridFrom");
		Dc1Mif1UTfq("RoofGridTo");
		Dc1Mif1UTfq("MonGridFrom");
		Dc1Mif1UTfq("MonGridTo");
		Dc1Mif1UTfq("HasMonitor");
		Dc1Mif1UTfq("HasRoofSystem");
		if (RoofPurlinSections.Count == 0 && PresetSections.Count > 0)
		{
			Of7Meexjx3k();
		}
		lelMemm7Rsf();
	}

	private void lvNMeROIPeQ()
	{
		ApplyWallSystemCommand = new RelayCommand((object object_2) =>
		{
			dpQMefPamoO();
		});
		DeleteWallSystemCommand = new RelayCommand((object object_2) =>
		{
			V5JMeIxVMng();
		});
		AddOpeningCommand = new RelayCommand((object object_2) =>
		{
			kkUMe60kfTl();
		});
		DeleteOpeningCommand = new RelayCommand((object object_2) =>
		{
			YhYMerudbA2();
		});
		ApplyWallRowShiftCommand = new RelayCommand((object object_2) =>
		{
			if (Yn8MZbeTTXf >= 0)
			{
				double num = xE1MiAT3Tyu(maSMZBtnik5, 0.0);
				OBnMZh3OOeN.RemoveAll((HtRowOverride htRowOverride_0) => htRowOverride_0.Index == Yn8MZbeTTXf);
				if (!(Math.Abs(num) <= 0.5))
				{
					OBnMZh3OOeN.Add(new HtRowOverride
					{
						Index = Yn8MZbeTTXf,
						ShiftMm = num
					});
				}
				siZMe2m5TR1();
			}
			else
			{
				ErrorText = "Hãy click chọn 1 hàng xà gồ tường trên hình trước.";
			}
		});
		ClearWallRowShiftsCommand = new RelayCommand((object object_2) =>
		{
			OBnMZh3OOeN.Clear();
			WallRowShift = "0";
			siZMe2m5TR1();
		});
		xYsMeJi2JIp();
		PresetSections.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			xYsMeJi2JIp();
		};
		PropertyChanged += PZLMevGNEG8;
		eO8Me5c0gVL();
	}

	private void xYsMeJi2JIp()
	{
		SectionPreset ijjMZTAblZ = IjjMZTAblZ1;
		SectionPreset sectionPreset = mCOMZWLGvnE;
		SectionPreset m6JMZ8iT4OX = M6JMZ8iT4OX;
		WallMemberSections.Clear();
		foreach (SectionPreset item in PresetSections.Where((SectionPreset o) => D4lMi7188Qr(o) != "D"))
		{
			WallMemberSections.Add(item);
		}
		SectionPreset sectionPreset2 = PresetSections.FirstOrDefault((SectionPreset o) => o.Label.StartsWith("XG-C2", StringComparison.OrdinalIgnoreCase));
		IjjMZTAblZ1 = ((ijjMZTAblZ == null || !PresetSections.Contains(ijjMZTAblZ)) ? sectionPreset2 : ijjMZTAblZ);
		mCOMZWLGvnE = ((sectionPreset != null && PresetSections.Contains(sectionPreset)) ? sectionPreset : sectionPreset2);
		M6JMZ8iT4OX = ((m6JMZ8iT4OX != null && PresetSections.Contains(m6JMZ8iT4OX)) ? m6JMZ8iT4OX : sectionPreset2);
		Dc1Mif1UTfq("WallSectionOption");
		Dc1Mif1UTfq("OpJambSection");
		Dc1Mif1UTfq("OpHeaderSection");
	}

	private string? XO1MeDeUk3R()
	{
		return nFXMZ97YF3k switch
		{
			"Đầu hồi cuối" => "G2", 
			"Đầu hồi đầu" => "G1", 
			"Tường dọc phải" => "B", 
			"Tường dọc trái" => "A", 
			_ => null, 
		};
	}

	private IEnumerable<string> nE3MebctQ8c()
	{
		if (!(nFXMZ97YF3k == "Cả 2 tường dọc"))
		{
			return new string[1] { XO1MeDeUk3R() ?? "A" };
		}
		return new string[2] { "A", "B" };
	}

	private void PZLMevGNEG8(object? sender, PropertyChangedEventArgs e)
	{
		if (YyQMZQPpkfg)
		{
			return;
		}
		string text = e.PropertyName ?? string.Empty;
		if (text == "SelectedComponentInputs")
		{
			A3DMeWlZe9Z();
		}
		else if (Array.IndexOf(Y98MZlOdEF2, text) >= 0)
		{
			if (text.StartsWith("Op", StringComparison.Ordinal) && !vJ9MZ64nonu)
			{
				eZ0MewVPuKx();
			}
			siZMe2m5TR1();
		}
	}

	private string KjrMeBrHVhy(string string_179)
	{
		return E46MZMWjqRn.FirstOrDefault(((string label, string kind) k) => k.label == string_179).Item2 ?? "RollerShutter";
	}

	private string KindLabel(string code)
	{
		return E46MZMWjqRn.FirstOrDefault(((string label, string kind) k) => k.kind == code).Item1 ?? "Cửa cuốn";
	}

	private void gYZMeGlcw40()
	{
		switch (KjrMeBrHVhy(LXrMZXMyCiD))
		{
		case "Door":
			OpHood = "0";
			OpSill = "0";
			OpWidth = "1000";
			OpHeight = "2200";
			break;
		case "Sliding":
			OpHood = "300";
			OpSill = "0";
			break;
		case "Window":
			OpHood = "0";
			OpSill = "1200";
			OpWidth = "2000";
			OpHeight = "1200";
			break;
		case "RollerShutter":
			OpHood = "600";
			OpSill = "0";
			break;
		}
	}

	private void eFCMehH5iTL()
	{
		if (!HasSelectedOpening)
		{
			return;
		}
		HtWallOpening P9jJEnQqk7n = MdkMZwtupPF[RpnMZvEYiJn];
		vJ9MZ64nonu = true;
		try
		{
			OpKind = KindLabel(P9jJEnQqk7n.Kind);
			OpGrid = ((!WallGridNames.Contains(P9jJEnQqk7n.GridRef)) ? WallGridNames.FirstOrDefault() : P9jJEnQqk7n.GridRef);
			OpOffset = PuqM9bQIQ2B(P9jJEnQqk7n.OffsetMm);
			OpWidth = PuqM9bQIQ2B(P9jJEnQqk7n.WidthMm);
			OpHeight = PuqM9bQIQ2B(P9jJEnQqk7n.HeightMm);
			OpSill = PuqM9bQIQ2B(P9jJEnQqk7n.SillMm);
			OpHood = PuqM9bQIQ2B(P9jJEnQqk7n.HoodMm);
			OpJambSection = WallMemberSections.FirstOrDefault((SectionPreset s) => s.Label == P9jJEnQqk7n.JambSection?.Name) ?? OpJambSection;
			OpHeaderSection = WallMemberSections.FirstOrDefault((SectionPreset s) => s.Label == P9jJEnQqk7n.HeaderSection?.Name) ?? OpHeaderSection;
		}
		finally
		{
			vJ9MZ64nonu = false;
		}
	}

	private void eZ0MewVPuKx()
	{
		if (HasSelectedOpening)
		{
			HtWallOpening htWallOpening = MdkMZwtupPF[RpnMZvEYiJn];
			htWallOpening.Kind = KjrMeBrHVhy(LXrMZXMyCiD);
			htWallOpening.GridRef = fxJMZSebFQO ?? string.Empty;
			htWallOpening.OffsetMm = xE1MiAT3Tyu(GHFMZ0xwiKK, htWallOpening.OffsetMm);
			htWallOpening.WidthMm = xE1MiAT3Tyu(zIIMZ2RZRZU, htWallOpening.WidthMm);
			htWallOpening.HeightMm = xE1MiAT3Tyu(NkJMZf2T0IT, htWallOpening.HeightMm);
			htWallOpening.SillMm = Math.Max(0.0, xE1MiAT3Tyu(iPMMZIW1oGt, htWallOpening.SillMm));
			htWallOpening.HoodMm = Math.Max(0.0, xE1MiAT3Tyu(iTjMZyU4ofR, htWallOpening.HoodMm));
			if (mCOMZWLGvnE != null)
			{
				htWallOpening.JambSection = J7IMeMOVBed(mCOMZWLGvnE, ManualMaterial);
			}
			if (M6JMZ8iT4OX != null)
			{
				htWallOpening.HeaderSection = J7IMeMOVBed(M6JMZ8iT4OX, ManualMaterial);
			}
			ubQMeQ5hRTI();
		}
	}

	private void ubQMeQ5hRTI()
	{
		int rpnMZvEYiJn = RpnMZvEYiJn;
		List<string> list = MdkMZwtupPF.Select((HtWallOpening htWallOpening_0, int int_10) => string.Format(CultureInfo.InvariantCulture, "Cửa {0} · {1} {2:0}×{3:0} · trục {4} +{5:0}", int_10 + 1, KindLabel(htWallOpening_0.Kind), htWallOpening_0.WidthMm, htWallOpening_0.HeightMm, htWallOpening_0.GridRef, htWallOpening_0.OffsetMm)).ToList();
		if (WallOpeningNames.SequenceEqual(list))
		{
			return;
		}
		aIMMZrIy3eG = true;
		try
		{
			WallOpeningNames.Clear();
			foreach (string item in list)
			{
				WallOpeningNames.Add(item);
			}
		}
		finally
		{
			aIMMZrIy3eG = false;
		}
		RpnMZvEYiJn = ((rpnMZvEYiJn < MdkMZwtupPF.Count) ? rpnMZvEYiJn : (MdkMZwtupPF.Count - 1));
		Dc1Mif1UTfq("SelectedOpeningIndex");
		Dc1Mif1UTfq("HasSelectedOpening");
	}

	private void kkUMe60kfTl()
	{
		if (!CanEditOpenings)
		{
			ErrorText = "Hãy chọn 1 mặt tường cụ thể để thêm cửa.";
			return;
		}
		string text = WallGridNames.FirstOrDefault() ?? string.Empty;
		HtWallOpening htWallOpening = new HtWallOpening
		{
			Id = "OP-" + Guid.NewGuid().ToString("N").Substring(0, 6),
			Kind = "RollerShutter",
			GridRef = ((RpnMZvEYiJn < 0) ? text : MdkMZwtupPF[RpnMZvEYiJn].GridRef),
			OffsetMm = 1000.0,
			WidthMm = 4000.0,
			HeightMm = 4500.0,
			HoodMm = 600.0
		};
		if (IjjMZTAblZ1 != null)
		{
			htWallOpening.JambSection = J7IMeMOVBed(mCOMZWLGvnE ?? IjjMZTAblZ1, ManualMaterial);
			htWallOpening.HeaderSection = J7IMeMOVBed(M6JMZ8iT4OX ?? IjjMZTAblZ1, ManualMaterial);
		}
		MdkMZwtupPF.Add(htWallOpening);
		ubQMeQ5hRTI();
		SelectedOpeningIndex = MdkMZwtupPF.Count - 1;
		StatusText = "Đã thêm cửa cuốn 4000×4500. Chỉnh trục mốc / lệch / kích thước, xem trên hình rồi bấm 'Tạo / Cập nhật hệ tường'.";
	}

	private void YhYMerudbA2()
	{
		if (HasSelectedOpening)
		{
			MdkMZwtupPF.RemoveAt(RpnMZvEYiJn);
			RpnMZvEYiJn = -1;
			ubQMeQ5hRTI();
			SelectedOpeningIndex = MdkMZwtupPF.Count - 1;
			siZMe2m5TR1();
		}
	}

	private void PibMeXmjWdm(HtRoofSystem htRoofSystem_0, bool bool_83, bool bool_84)
	{
		htRoofSystem_0.Kind = "WallGirt";
		htRoofSystem_0.BaseElevationMm = dCKM9BHLhca(niGMZxDYavv, "Cao độ nền", 0.0);
		htRoofSystem_0.EdgeStartMm = Math.Max(0.0, dCKM9BHLhca(F49MZmkeeAH, "e1 từ nền", 0.0));
		htRoofSystem_0.EdgeEndMm = Math.Max(0.0, dCKM9BHLhca(ALbMZjGBmiD, "e2 dưới đỉnh", 200.0));
		htRoofSystem_0.MaxSpacingMm = Math.Max(300.0, dCKM9BHLhca(He2MZN5d873, "Bước tối đa", 1500.0));
		string text = (znGMZccmc7s ?? string.Empty).Trim();
		if (!bool_83 || text.Length <= 0 || SteelModelConnectionGenerator.ybFMQyWSEND(text).Count != 0)
		{
			htRoofSystem_0.SpacingList = text;
			htRoofSystem_0.RowOverrides = OBnMZh3OOeN.Select((HtRowOverride o) => new HtRowOverride
			{
				Index = o.Index,
				ShiftMm = o.ShiftMm
			}).ToList();
			if (IjjMZTAblZ1 != null)
			{
				htRoofSystem_0.Section = J7IMeMOVBed(IjjMZTAblZ1, ManualMaterial);
			}
			htRoofSystem_0.FlipLip = iKgMZ3KOPYX;
			htRoofSystem_0.Cleats = TjqMZZOU70l;
			htRoofSystem_0.SagRodLines = ((fg9MZRvJchp == "Tự động") ? (-1) : ((int)xE1MiAT3Tyu(fg9MZRvJchp, -1.0)));
			htRoofSystem_0.SagRodDiameterMm = Math.Max(8.0, dCKM9BHLhca(J5qMZJb3Uhb, "ĐK ty giằng", 12.0));
			if (bool_84)
			{
				htRoofSystem_0.Openings = MdkMZwtupPF.Select(HT0Me048RIA).ToList();
			}
			return;
		}
		throw new FormatException("Danh sách bước \"" + text + "\" không đúng cú pháp (vd: 1300 4*1500).");
		double dCKM9BHLhca(string string_179, string string_180, double double_7)
		{
			if (bool_83)
			{
				return NwjMCWmaH5Z(string_179, string_180);
			}
			return xE1MiAT3Tyu(string_179, double_7);
		}
	}

	private static HtWallOpening HT0Me048RIA(HtWallOpening htWallOpening_0)
	{
		return new HtWallOpening
		{
			Id = htWallOpening_0.Id,
			Kind = htWallOpening_0.Kind,
			GridRef = htWallOpening_0.GridRef,
			OffsetMm = htWallOpening_0.OffsetMm,
			WidthMm = htWallOpening_0.WidthMm,
			HeightMm = htWallOpening_0.HeightMm,
			SillMm = htWallOpening_0.SillMm,
			HoodMm = htWallOpening_0.HoodMm,
			JambSection = ((htWallOpening_0.JambSection == null) ? null : RoofPurlinGenerator.eKbMrblIk3d(htWallOpening_0.JambSection)),
			HeaderSection = ((htWallOpening_0.HeaderSection == null) ? null : RoofPurlinGenerator.eKbMrblIk3d(htWallOpening_0.HeaderSection))
		};
	}

	private void siZMe2m5TR1()
	{
		if (Model == null || ApplyWallSystemCommand == null)
		{
			WallPreview = null;
			return;
		}
		try
		{
			string wall = nE3MebctQ8c().First();
			HtRoofSystem htRoofSystem = new HtRoofSystem
			{
				Kind = "WallGirt",
				Wall = wall
			};
			PibMeXmjWdm(htRoofSystem, bool_83: false, CanEditOpenings);
			WallGirtPreviewData wallGirtPreviewData = WallGirtGenerator.Preview(Model, htRoofSystem);
			if (wallGirtPreviewData != null)
			{
				wallGirtPreviewData.SelectedRow = Yn8MZbeTTXf;
				wallGirtPreviewData.SelectedOpening = RpnMZvEYiJn;
			}
			WallPreview = wallGirtPreviewData;
			HtSteelWorkspaceViewModel htSteelWorkspaceViewModel2 = this;
			string wallStatus;
			if (wallGirtPreviewData == null)
			{
				wallStatus = "Chưa nhận ra mặt tường này (cần ít nhất 2 cột / khung).";
			}
			else
			{
				wallStatus = ((wallGirtPreviewData.Warning.Length <= 0) ? string.Format(CultureInfo.InvariantCulture, "{0} · {1} hàng · {2} cửa", wallGirtPreviewData.Title, wallGirtPreviewData.RowZ.Count, wallGirtPreviewData.Openings.Count) : wallGirtPreviewData.Warning);
			}
			htSteelWorkspaceViewModel2.WallStatus = wallStatus;
		}
		catch (Exception ex)
		{
			WallPreview = null;
			WallStatus = "⚠ " + ex.Message;
		}
	}

	private void dpQMefPamoO()
	{
		List<string> oHaJELdN6Op = new List<string>();
		Edit("Hệ xà gồ tường theo mặt", () =>
		{
			foreach (string qEjJEiSxhjQ in nE3MebctQ8c())
			{
				HtRoofSystem htRoofSystem_ = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "WallGirt" && s.Wall == qEjJEiSxhjQ) ?? new HtRoofSystem
				{
					Kind = "WallGirt",
					Wall = qEjJEiSxhjQ
				};
				PibMeXmjWdm(htRoofSystem_, bool_83: true, CanEditOpenings);
				WallGirtGenerator.loiMXfxSNqK(Model, htRoofSystem_, DHKMZPVojMl);
				oHaJELdN6Op.Add(WallGirtGenerator.LastReport);
			}
			return string.Join("  |  ", oHaJELdN6Op);
		}, Array.Empty<string>());
		WallStatus = string.Join("  |  ", oHaJELdN6Op);
	}

	private void V5JMeIxVMng()
	{
		Edit("Xoá hệ xà gồ tường", () =>
		{
			int num = 0;
			foreach (string QnuJElByLqc in nE3MebctQ8c())
			{
				HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "WallGirt" && s.Wall == QnuJElByLqc);
				if (htRoofSystem != null)
				{
					RoofPurlinGenerator.pMHMrR3wfCi(Model, htRoofSystem);
					num++;
				}
			}
			return (num != 0) ? ("Đã xoá " + num + " hệ xà gồ tường (xà gồ, cửa, ty giằng, con bọ).") : "Mặt tường này chưa có hệ xà gồ.";
		}, Array.Empty<string>());
	}

	private void zqtMeyGZMGo(HtRoofSystem htRoofSystem_0)
	{
		WallBaseZ = T8cM9hidFsY(htRoofSystem_0.BaseElevationMm);
		WallE1 = T8cM9hidFsY(htRoofSystem_0.EdgeStartMm);
		WallE2 = T8cM9hidFsY(htRoofSystem_0.EdgeEndMm);
		WallMaxSpacing = T8cM9hidFsY(htRoofSystem_0.MaxSpacingMm);
		WallSpacingList = htRoofSystem_0.SpacingList ?? string.Empty;
		WallSectionOption = PresetSections.FirstOrDefault((SectionPreset o) => o.Label == htRoofSystem_0.Section?.Name) ?? WallSectionOption;
		WallFlipLip = htRoofSystem_0.FlipLip;
		WallCleats = htRoofSystem_0.Cleats;
		WallSag = ((htRoofSystem_0.SagRodLines >= 0) ? htRoofSystem_0.SagRodLines.ToString(CultureInfo.InvariantCulture) : "Tự động");
		WallSagDia = T8cM9hidFsY(htRoofSystem_0.SagRodDiameterMm);
		OBnMZh3OOeN.Clear();
		OBnMZh3OOeN.AddRange(htRoofSystem_0.RowOverrides.Select((HtRowOverride o) => new HtRowOverride
		{
			Index = o.Index,
			ShiftMm = o.ShiftMm
		}));
		MdkMZwtupPF.Clear();
		MdkMZwtupPF.AddRange(htRoofSystem_0.Openings.Select(HT0Me048RIA));
	}

	private void Vm1MeSQwAYd()
	{
		lO5Me8VWLJp();
		HtRoofSystem htRoofSystem = Model?.RoofSystems.FirstOrDefault((HtRoofSystem htRoofSystem_0) => htRoofSystem_0.Kind == "WallGirt" && htRoofSystem_0.Wall == nE3MebctQ8c().First());
		YyQMZQPpkfg = true;
		try
		{
			if (htRoofSystem != null)
			{
				zqtMeyGZMGo(htRoofSystem);
			}
			else
			{
				MdkMZwtupPF.Clear();
				OBnMZh3OOeN.Clear();
			}
		}
		finally
		{
			YyQMZQPpkfg = false;
		}
		RpnMZvEYiJn = -1;
		ubQMeQ5hRTI();
		SelectedOpeningIndex = ((MdkMZwtupPF.Count <= 0) ? (-1) : 0);
		siZMe2m5TR1();
	}

	private void A3DMeWlZe9Z()
	{
		if (Model == null || g0hMmTPaRrn.Count == 0)
		{
			return;
		}
		HtRoofSystem LEbJEcyu5hA = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "WallGirt" && s.PartIds.Any((string id) => g0hMmTPaRrn.Contains(id)));
		if (LEbJEcyu5hA == null)
		{
			return;
		}
		YyQMZQPpkfg = true;
		try
		{
			WallChoice = LEbJEcyu5hA.Wall switch
			{
				"B" => "Tường dọc phải", 
				"G1" => "Đầu hồi đầu", 
				"A" => "Tường dọc trái", 
				_ => "Đầu hồi cuối", 
			};
			zqtMeyGZMGo(LEbJEcyu5hA);
		}
		finally
		{
			YyQMZQPpkfg = false;
		}
		lO5Me8VWLJp();
		RpnMZvEYiJn = -1;
		ubQMeQ5hRTI();
		string text = g0hMmTPaRrn.FirstOrDefault((string id) => LEbJEcyu5hA.PartIds.Contains(id));
		int num = -1;
		if (text != null)
		{
			Match match = Regex.Match(text, ":D(\\d+):");
			if (match.Success)
			{
				num = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) - 1;
			}
		}
		SelectedOpeningIndex = ((num >= 0) ? num : ((MdkMZwtupPF.Count <= 0) ? (-1) : 0));
		Dc1Mif1UTfq("CanEditOpenings");
		StatusText = "Đang sửa " + WallGirtGenerator.BDqMXvX3X0L(LEbJEcyu5hA.Wall) + ". Sửa thông số / cửa rồi bấm 'Tạo / Cập nhật hệ tường'.";
		siZMe2m5TR1();
	}

	private void lO5Me8VWLJp()
	{
		if (Model == null)
		{
			return;
		}
		List<string> list = WallGirtGenerator.HdiMXwisrbf(Model, nE3MebctQ8c().First());
		if (WallGridNames.SequenceEqual(list))
		{
			return;
		}
		string text = fxJMZSebFQO;
		WallGridNames.Clear();
		foreach (string item in list)
		{
			WallGridNames.Add(item);
		}
		fxJMZSebFQO = ((text != null && WallGridNames.Contains(text)) ? text : WallGridNames.FirstOrDefault());
		Dc1Mif1UTfq("OpGrid");
	}

	private void eO8Me5c0gVL()
	{
		lO5Me8VWLJp();
		if (WallMemberSections.Count == 0 && PresetSections.Count > 0)
		{
			xYsMeJi2JIp();
		}
		siZMe2m5TR1();
	}

	static HtSteelWorkspaceViewModel()
	{
		r5kM9QK8JlA = new (string, string)[3]
		{
			("Chữ X", "X"),
			("Đơn (zigzag)", "Single"),
			("Không", "None")
		};
		tM1M96P7yCn = new (string, string)[4]
		{
			("Chữ X", "X"),
			("Chữ Λ (khoang cửa)", "Chevron"),
			("Đơn", "Single"),
			("Không", "None")
		};
		gd6M9rjlS0S = new (string, string)[3]
		{
			("Cả 2 tường dọc", "AB"),
			("Tường dọc trái", "A"),
			("Tường dọc phải", "B")
		};
		nv6M9XaHJhC = new (string, string)[3]
		{
			("Tại nút giằng + vai cột", "Nodes"),
			("Chỉ vai cột", "Eave"),
			("Không", "None")
		};
		ICfM90drMjL = new (string, string)[3]
		{
			("Không", "None"),
			("Chữ X", "X"),
			("Đơn", "Single")
		};
		nNGM9214KAF = new (string, string)[3]
		{
			("Cả 2 đầu hồi", "G1G2"),
			("Đầu hồi đầu", "G1"),
			("Đầu hồi cuối", "G2")
		};
		iseM9fUrGFe = new (string, string)[2]
		{
			("2 ô biên", "Ends"),
			("Mọi ô", "All")
		};
		JiaM9IbS3YC = new string[14]
		{
			"BrcBaysText", "BrcRoofType", "BrcRoofPanels", "BrcWallType", "BrcWallTiers", "BrcWallSides", "BrcStrutMode", "BrcRoofSection", "BrcWallSection", "BrcStrutSection",
			"BrcEaveSection", "BrcGableType", "BrcGableSides", "BrcGablePanels"
		};
		iqnMxx6LgOU = new SectionPreset("(Tự động theo nhịp)", 0.0, 0.0, 0.0, 0.0, 0.0);
		G37MxmCqHRL = new string[2] { "Bên trái (trục A)", "Bên phải" };
		QM3MxjufgN2 = new string[4] { "Tường dọc trái", "Tường dọc phải", "Đầu hồi đầu", "Đầu hồi cuối" };
		MotMxNDjfPU = new HashSet<string>(StringComparer.Ordinal) { "CnpPreview", "CnpStatus", "CnpEditingText", "CnpSelectedRowText", "CnpIsLean", "CnpIsCanopy", "CnpRowShift", "CnpSelectedRow", "CnpKind", "CnpWall" };
		mxXMT5OrvpD = new string[9] { "ManualHStart", "ManualHEnd", "ManualWidth", "ManualTw", "ManualTf", "ManualBBottom", "ManualTfBottom", "ManualSectionKind", "ManualMaterial" };
		Fe0MTuhxm5u = new string[5] { "ManualOffsetX", "ManualOffsetY", "ManualRotDeg", "ManualColBotZ", "ManualColTopZ" };
		A4rMT1keiYn = new string[9] { "Góc cánh trên · trái", "Giữa cánh trên", "Góc cánh trên · phải", "Đầu cánh trái (giữa cao)", "Tâm tiết diện", "Đầu cánh phải (giữa cao)", "Góc cánh dưới · trái", "Giữa cánh dưới", "Góc cánh dưới · phải" };
		YH5M3BeBA9s = new string[13]
		{
			"RoofSide", "RoofGridFrom", "RoofGridTo", "RoofE1", "RoofE2", "RoofMaxSpacing", "RoofSpacingList", "RoofSectionOption", "RoofLapped", "RoofLapPct",
			"RoofOverStart", "RoofOverEnd", "RoofSag"
		};
		Y98MZlOdEF2 = new string[17]
		{
			"WallChoice", "WallBaseZ", "WallE1", "WallE2", "WallMaxSpacing", "WallSpacingList", "WallSectionOption", "WallSag", "OpKind", "OpGrid",
			"OpOffset", "OpWidth", "OpHeight", "OpSill", "OpHood", "OpJambSection", "OpHeaderSection"
		};
		E46MZMWjqRn = new (string, string)[4]
		{
			("Cửa cuốn", "RollerShutter"),
			("Cửa trượt", "Sliding"),
			("Cửa đi", "Door"),
			("Cửa sổ", "Window")
		};
	}

	[CompilerGenerated]
	private void l2fMeuR6MSZ(object object_2)
	{
		x82MLKxGnSi();
	}

	[CompilerGenerated]
	private void xP3Me1HhS4D(object object_2)
	{
		VFmMLEmKdSD();
	}

	[CompilerGenerated]
	private void d8bMe7WOQn5(object object_2)
	{
		zvnMLOgwuyM((object_2 is int num) ? num : (-1));
	}

	[CompilerGenerated]
	private void tgbMeOdyKaO(object object_2)
	{
		Edit("Cập nhật tất cả hệ phụ", () =>
		{
			string text = SteelSystemsRebuildHelper.kPmM2ipRp1Z(Model);
			return (text.Length > 0) ? text : "Mô hình chưa có hệ phụ có thông số nào.";
		}, Array.Empty<string>());
	}

	[CompilerGenerated]
	private string CayMeq6MGEF()
	{
		string text = SteelSystemsRebuildHelper.kPmM2ipRp1Z(Model);
		if (text.Length > 0)
		{
			return text;
		}
		return "Mô hình chưa có hệ phụ có thông số nào.";
	}

	[CompilerGenerated]
	private void bKiMegiajIv(object? sender, NotifyCollectionChangedEventArgs e)
	{
		w8kML509ih2();
	}

	[CompilerGenerated]
	internal static SectionPreset ssLMeagp88Y(SectionPreset? v, ObservableCollection<SectionPreset> observableCollection_24)
	{
		if (v == null || !observableCollection_24.Contains(v))
		{
			return iqnMxx6LgOU;
		}
		return v;
	}

	[CompilerGenerated]
	private string OdLMeKNhcTc()
	{
		HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "Bracing");
		if (htRoofSystem != null)
		{
			RoofPurlinGenerator.pMHMrR3wfCi(Model, htRoofSystem);
			return "Đã xoá hệ giằng (giằng mái, giằng cột, thanh chống, bản mã).";
		}
		return "Chưa có hệ giằng theo khoảng.";
	}

	[CompilerGenerated]
	internal static SectionPreset VNNMeEcQiIQ(HtISection? s, ObservableCollection<SectionPreset> observableCollection_24)
	{
		SectionPreset sectionPreset;
		if (s != null)
		{
			sectionPreset = observableCollection_24.FirstOrDefault((SectionPreset o) => o.Label == s.Name);
			if (sectionPreset == null)
			{
				return iqnMxx6LgOU;
			}
		}
		else
		{
			sectionPreset = iqnMxx6LgOU;
		}
		return sectionPreset;
	}

	[CompilerGenerated]
	private bool GRjMe491QH9(HtRoofSystem htRoofSystem_0)
	{
		if (!(htRoofSystem_0.Kind == "Bracing"))
		{
			return false;
		}
		return htRoofSystem_0.PartIds.Any((string string_179) => g0hMmTPaRrn.Contains(string_179));
	}

	[CompilerGenerated]
	private bool kfuMeotqoaa(string string_179)
	{
		return g0hMmTPaRrn.Contains(string_179);
	}

	[CompilerGenerated]
	private bool bkHMekjhlcg()
	{
		return XQiML1LRaXB().Count > 0;
	}

	[CompilerGenerated]
	private void aLrMeAVOvem(object object_2)
	{
		nhRMCHKbUu3();
	}

	[CompilerGenerated]
	private void Cb5MeF9UKGE(object object_2)
	{
		VJKMCUoYgMo();
	}

	[CompilerGenerated]
	private void iIkMeYMCg4Y(object object_2)
	{
		fEHMxPPfxfN = null;
		Dc1Mif1UTfq("CnpEditingText");
		StatusText = "Lần bấm 'Tạo / Cập nhật' tới sẽ tạo thêm 1 hệ mới với thông số hiện tại.";
	}

	[CompilerGenerated]
	private void RJ5MedHZPLX(object object_2)
	{
		if (MNnMxqLnemT >= 0)
		{
			double num = xE1MiAT3Tyu(giZMx2Ypi7i, 0.0);
			TRCMxa8Xyjh.RemoveAll((HtRowOverride htRowOverride_0) => htRowOverride_0.Index == MNnMxqLnemT);
			if (!(Math.Abs(num) <= 0.5))
			{
				TRCMxa8Xyjh.Add(new HtRowOverride
				{
					Index = MNnMxqLnemT,
					ShiftMm = num
				});
			}
			BCtMCsmPETG();
		}
		else
		{
			ErrorText = "Hãy click chọn 1 xà gồ trên mặt cắt trước.";
		}
	}

	[CompilerGenerated]
	private bool X3KMepYKNtD(HtRowOverride htRowOverride_0)
	{
		return htRowOverride_0.Index == MNnMxqLnemT;
	}

	[CompilerGenerated]
	private void EFSMetKUqLV(object object_2)
	{
		TRCMxa8Xyjh.Clear();
		CnpRowShift = "0";
		BCtMCsmPETG();
	}

	[CompilerGenerated]
	private void st2MezAHPZa(object? sender, NotifyCollectionChangedEventArgs e)
	{
		GZvMLFsPKyA();
	}

	[CompilerGenerated]
	private bool nFKMlVXQxdP(HtRoofSystem htRoofSystem_0)
	{
		if (!(htRoofSystem_0.Id == fEHMxPPfxfN))
		{
			return false;
		}
		if (!(htRoofSystem_0.Kind == "LeanTo"))
		{
			return htRoofSystem_0.Kind == "Canopy";
		}
		return true;
	}

	[CompilerGenerated]
	private string x70Mlsss4wN()
	{
		HtRoofSystem htRoofSystem = AVvMLtdlwsI();
		if (htRoofSystem == null)
		{
			return "Chưa chọn hệ mái phụ / canopy nào để xoá (chọn 1 cấu kiện của hệ trên 3D).";
		}
		RoofPurlinGenerator.pMHMrR3wfCi(Model, htRoofSystem);
		return "Đã xoá " + LeanToCanopyGenerator.Title(htRoofSystem) + " (khung, xà gồ, ty, con bọ, liên kết).";
	}

	[CompilerGenerated]
	internal static string cmgMlHWRJLB(double double_7)
	{
		return double_7.ToString("0.##", CultureInfo.InvariantCulture);
	}

	[CompilerGenerated]
	private bool c16MlUOPTYG(HtRoofSystem htRoofSystem_0)
	{
		if (htRoofSystem_0.Kind == CnpKindCode)
		{
			return htRoofSystem_0.Wall == IphMLd3rxAr();
		}
		return false;
	}

	[CompilerGenerated]
	private bool QTkMlL9KfRN(HtRoofSystem htRoofSystem_0)
	{
		if (htRoofSystem_0.Kind == "LeanTo" || htRoofSystem_0.Kind == "Canopy")
		{
			return htRoofSystem_0.PartIds.Any((string string_179) => g0hMmTPaRrn.Contains(string_179));
		}
		return false;
	}

	[CompilerGenerated]
	private bool S37MlCkIMVS(string string_179)
	{
		return g0hMmTPaRrn.Contains(string_179);
	}

	[CompilerGenerated]
	private void WEEMliqr4X4(object object_2)
	{
		Generate(fit: true);
	}

	[CompilerGenerated]
	private void hVnMleeXNns(object object_2)
	{
		Undo();
	}

	[CompilerGenerated]
	private void de5MllPoKVc(object object_2)
	{
		Redo();
	}

	[CompilerGenerated]
	private void CRmMlMYgnTw(object object_2)
	{
		cxkMCrMG9yK();
	}

	[CompilerGenerated]
	private void xXqMl9mVSns(object object_2)
	{
		LDTMChs70BE();
	}

	[CompilerGenerated]
	private void P6oMlxmIXav(object object_2)
	{
		VpCMCGrtk2b();
	}

	[CompilerGenerated]
	private void dWaMlmZJn9M(object object_2)
	{
		fExMCJgbJUv(bool_83: false);
	}

	[CompilerGenerated]
	private void fl6MljGjqOR(object object_2)
	{
		Host?.sjAhGp3iPbY();
	}

	[CompilerGenerated]
	private void BEMMlN0oos9(object object_2)
	{
		fExMCJgbJUv(bool_83: true);
	}

	[CompilerGenerated]
	private void fuFMlcJmwHP(object object_2)
	{
		uvTMCbSGuQ9();
	}

	[CompilerGenerated]
	private void EKSMlTan8yT(object object_2)
	{
		SelectionMode = (object_2 as string) ?? "component";
	}

	[CompilerGenerated]
	private void qi1Ml3pRKdG(object object_2)
	{
		PhGMCPmE7Fu(1, 0, 0);
	}

	[CompilerGenerated]
	private void gyGMlZZXEHI(object object_2)
	{
		PhGMCPmE7Fu(0, 1, 0);
	}

	[CompilerGenerated]
	private void AZnMlPFH8Gt(object object_2)
	{
		PhGMCPmE7Fu(0, 0, 1);
	}

	[CompilerGenerated]
	private void RZiMlRlfs4N(object object_2)
	{
		PhGMCPmE7Fu(-99, -99, 0);
	}

	[CompilerGenerated]
	private void bluMlJAGcvo(object object_2)
	{
		Br7MCSvJEoM(bool_83: false);
	}

	[CompilerGenerated]
	private void Gh9MlDfHCTE(object object_2)
	{
		Br7MCSvJEoM(bool_83: true);
	}

	[CompilerGenerated]
	private void aKNMlbGOE16(object object_2)
	{
		FuEMCy8ZVXf();
	}

	[CompilerGenerated]
	private void LeOMlvffK0o(object object_2)
	{
		Host?.O2bhG1D376Y();
	}

	[CompilerGenerated]
	private void O5TMlBhJP3Q(object object_2)
	{
		Host?.dHGhG7yoOd5();
	}

	[CompilerGenerated]
	private void DToMlG8SPRG(object object_2)
	{
		XkPMCImeAPD();
	}

	[CompilerGenerated]
	private void zEwMlhJXV7V(object object_2)
	{
		Host?.cmyhGO3MLSl();
	}

	[CompilerGenerated]
	private void LL9MlwBymtQ(object object_2)
	{
		ManualAnchor = "Mép trên";
		Host?.ApKhGqrN6k6();
	}

	[CompilerGenerated]
	private void SkBMlQU5Gra(object object_2)
	{
		ManualAnchor = "Mép trên";
		Host?.f36hGgEJaWe();
	}

	[CompilerGenerated]
	private void aOGMl6VWh86(object object_2)
	{
		Host?.cTPhGaXjpjV();
	}

	[CompilerGenerated]
	private void kmnMlrHPhRQ(object object_2)
	{
		Host?.fd6hGKXiKVU();
	}

	[CompilerGenerated]
	private void aLKMlXfZ5Gf(object object_2)
	{
		Host?.upAhGE8AHub();
	}

	[CompilerGenerated]
	private void VdRMl0ICcEl(object object_2)
	{
		Host?.IA8hG4SRJyI();
	}

	[CompilerGenerated]
	private void r6QMl2PXBbT(object object_2)
	{
		Host?.nGDhGoCJkED();
	}

	[CompilerGenerated]
	private void rBKMlf2Pnxk(object object_2)
	{
		Host?.V36hGkhVaU3();
	}

	[CompilerGenerated]
	private void X94MlIvR3wI(object object_2)
	{
		Host?.WXahGApvX8D();
	}

	[CompilerGenerated]
	private void qEcMlyRHBys(object object_2)
	{
		Host?.FIBhGFSqqJF();
	}

	[CompilerGenerated]
	private void c3bMlScatwy(object object_2)
	{
		Host?.XMChGYyMxyg();
	}

	[CompilerGenerated]
	private void itBMlWrBb5H(object object_2)
	{
		Host?.yDuhGdrTCRF();
	}

	[CompilerGenerated]
	private void bLsMl8mjubu(object object_2)
	{
		o3AMiL9MJL9();
	}

	[CompilerGenerated]
	private void S8HMl5ujGha(object object_2)
	{
		TUPMCk4Nc7L();
	}

	[CompilerGenerated]
	private void MQ4MluADP8s(object object_2)
	{
		Y7LMCANqOu8();
	}

	[CompilerGenerated]
	private void KtyMl1vhTLT(object object_2)
	{
		hQMMCFfWche();
	}

	[CompilerGenerated]
	private void dD3Ml7BwuSa(object object_2)
	{
		SIwMCYM7K05();
	}

	[CompilerGenerated]
	private void jkUMlO7ENpg(object object_2)
	{
		BX7MCp63gIT();
	}

	[CompilerGenerated]
	private void j6FMlqpLIFp(object object_2)
	{
		CWNMCwsWkWe();
	}

	[CompilerGenerated]
	private void cmbMlgMlO3s(object object_2)
	{
		tEjMCQsteL7();
	}

	[CompilerGenerated]
	private void lj1Mla3YthA(object object_2)
	{
		FxUMC632weJ();
	}

	[CompilerGenerated]
	private void FnYMlKWI2EW(object object_2)
	{
		sNWMCtgXuqD();
	}

	[CompilerGenerated]
	private void EnFMlEWVKKj(object object_2)
	{
		Kh8MCz710Is();
	}

	[CompilerGenerated]
	private void G59Ml4G5o8J(object object_2)
	{
		xQfMiVcFnor(-1);
	}

	[CompilerGenerated]
	private void XEZMloiKMkg(object object_2)
	{
		xQfMiVcFnor(1);
	}

	[CompilerGenerated]
	private void aMcMlk1Pk6R(object object_2)
	{
		FrameSubMode = (object_2 as string) ?? "template";
	}

	[CompilerGenerated]
	private void EB7MlAF2D4B(object object_2)
	{
		GQpMC7FCOiO(bool_83: false);
	}

	[CompilerGenerated]
	private void fwmMlFqe3q2(object object_2)
	{
		GQpMC7FCOiO(bool_83: true);
	}

	[CompilerGenerated]
	private void DtjMlYaoVOx(object object_2)
	{
		ruUMiCHFQlh();
	}

	[CompilerGenerated]
	private void pqMMldWxBTJ(object object_2)
	{
		Host?.nEGhhnI9XbY((object_2 as string) ?? "eave");
	}

	[CompilerGenerated]
	private void DBtMlp3KSNX(object object_2)
	{
		KFTMCBLWkZ2(object_2 as string);
	}

	[CompilerGenerated]
	private void T3hMlthctV8(object object_2)
	{
		WorkspaceMode = (object_2 as string) ?? "frame";
	}

	[CompilerGenerated]
	private void srHMlzjkvvC(object object_2)
	{
		NWoMimL5mq2();
	}

	[CompilerGenerated]
	private void GPQMMVvuBHC(object object_2)
	{
		WsRMijw6daM();
	}

	[CompilerGenerated]
	private void taLMMnSWSwI(object object_2)
	{
		At0MiNpGrYq();
	}

	[CompilerGenerated]
	private void yqIMMslLIYn(object object_2)
	{
		YG4MiJDRTds();
	}

	[CompilerGenerated]
	private void IoIMMHPfZhr(object object_2)
	{
		Vi5MiD643es();
	}

	[CompilerGenerated]
	private void W3ZMMU9VTot(object object_2)
	{
		q7OMibcMp85();
	}

	[CompilerGenerated]
	private void b86MML3wPpS(object object_2)
	{
		DrawingCategoryFilter = (object_2 as string) ?? "ALL";
	}

	[CompilerGenerated]
	private void J9uMMCW8xbE(object object_2)
	{
		pDgMivam06l();
	}

	[CompilerGenerated]
	private void xFeMMiGotC3(object object_2)
	{
		KlTMiBRT73v();
	}

	[CompilerGenerated]
	private void eJPMMeienXg(object object_2)
	{
		picMiGgKbq8();
	}

	[CompilerGenerated]
	private void rt4MMld9ioN(object object_2)
	{
		JdGMihtmVGo();
	}

	[CompilerGenerated]
	private void LSLMMMt509b(object object_2)
	{
		yBnMiwBdAHf();
	}

	[CompilerGenerated]
	private void EQnMM9SV1y5(object object_2)
	{
		JSSMiQIeygW();
	}

	[CompilerGenerated]
	private void xOtMMxuIEBV(object object_2)
	{
		IumMi6hm2Vj();
	}

	[CompilerGenerated]
	private void rf0MMmjF5L0(object object_2)
	{
		Host?.n1IhG5Joncu((object_2 as string) ?? "iso");
	}

	[CompilerGenerated]
	private void oJWMMjqc7mE(object object_2)
	{
		Host?.yIJhGuiKTge(bool_0: false);
	}

	[CompilerGenerated]
	private void SRxMMNoHmHS(object object_2)
	{
		Host?.yIJhGuiKTge(bool_0: true);
	}

	[CompilerGenerated]
	private void ChyMMcXhNnk(object object_2)
	{
		Host?.esKhhsykV9X();
	}

	[CompilerGenerated]
	private void CsPMMTbY7Gr(object object_2)
	{
		Host?.oCLhhH4TIo7();
	}

	[CompilerGenerated]
	private void qc7MM3eOaML(object object_2)
	{
		Host?.dl9hhUqvsXd();
	}

	[CompilerGenerated]
	private void KCtMMZ4dJou(object object_2)
	{
		Host?.w6yhhLv3RkF();
	}

	[CompilerGenerated]
	private void otAMMP1kffR(object object_2)
	{
		Host?.IjUhhC1jIic();
	}

	[CompilerGenerated]
	private void O43MMRHFeiH(object object_2)
	{
		SrTMiZ390D0();
	}

	[CompilerGenerated]
	private void NVYMMJeHWsF(object object_2)
	{
		UfvMiPgNHki();
	}

	[CompilerGenerated]
	private void VQPMMDiTRjS(object object_2)
	{
		Host?.zMChhmwWfjt();
	}

	[CompilerGenerated]
	private void rFMMMbVBgpo(object object_2)
	{
		Active2DTool = "select";
		Host?.eJuhhiRuQTQ("select");
	}

	[CompilerGenerated]
	private void iq7MMvjdcYw(object object_2)
	{
		Active2DTool = "dimh";
		Host?.eJuhhiRuQTQ("dimH");
	}

	[CompilerGenerated]
	private void mEgMMBPS6lG(object object_2)
	{
		Active2DTool = "dimv";
		Host?.eJuhhiRuQTQ("dimV");
	}

	[CompilerGenerated]
	private void iMrMMG3MG70(object object_2)
	{
		Active2DTool = "dima";
		Host?.eJuhhiRuQTQ("dimA");
	}

	[CompilerGenerated]
	private void C2KMMhrexB2(object object_2)
	{
		Active2DTool = "tagpart";
		Host?.eJuhhiRuQTQ("tagPart");
	}

	[CompilerGenerated]
	private void GaVMMwUdjfr(object object_2)
	{
		Active2DTool = "tagweld";
		Host?.eJuhhiRuQTQ("tagWeld");
	}

	[CompilerGenerated]
	private void b8KMMQ1IQwo(object object_2)
	{
		Active2DTool = "section";
		Host?.eJuhhiRuQTQ("section");
	}

	[CompilerGenerated]
	private void WjiMM6RRasC(object object_2)
	{
		Active2DTool = "detail";
		Host?.eJuhhiRuQTQ("detail");
	}

	[CompilerGenerated]
	private void BxcMMr4m9pY(object object_2)
	{
		Active2DTool = "level";
		Host?.eJuhhiRuQTQ("level");
	}

	[CompilerGenerated]
	private void SVGMMXgodor(object object_2)
	{
		Active2DTool = "text";
		Host?.eJuhhiRuQTQ("text");
	}

	[CompilerGenerated]
	private void vmwMM07ZYGQ(object object_2)
	{
		Host?.LTAhhetewYZ((object_2 as string) ?? "left");
	}

	[CompilerGenerated]
	private void zJ1MM2lkQRB(object object_2)
	{
		Host?.EUehhMsKux5(Selected2DAnnotationText);
	}

	[CompilerGenerated]
	private void jTZMMfVnthm(object object_2)
	{
		Host?.c0shh98BLIb();
	}

	[CompilerGenerated]
	private void zchMMIoVUSg(object object_2)
	{
		Host?.idBhhxr8874();
	}

	[CompilerGenerated]
	private void Hc1MMyqUBEe(object object_2)
	{
		Save();
	}

	[CompilerGenerated]
	private void m3eMMSNRmuQ(object object_2)
	{
		Open();
	}

	[CompilerGenerated]
	private bool l9oMMWwGL88(HtPart htPart_0)
	{
		return htPart_0.Id == vJ1Mc5omvME.PrimaryPartId;
	}

	[CompilerGenerated]
	private bool LGIMM8CSpuT(HtPart htPart_0)
	{
		return htPart_0.Id == vJ1Mc5omvME.SecondaryPartId;
	}

	[CompilerGenerated]
	private bool qi8MM5R6Vke(HtPart htPart_0)
	{
		return g0hMmTPaRrn.Contains(htPart_0.Id);
	}

	[CompilerGenerated]
	private bool CdvMMu5BXh2(HtPart htPart_0)
	{
		return htPart_0.Id == g0hMmTPaRrn.First();
	}

	[CompilerGenerated]
	internal static string kixMM1YHirS(double double_7)
	{
		return double_7.ToString("0.###", CultureInfo.InvariantCulture);
	}

	[CompilerGenerated]
	private string xj2MM7ht9lg(HtPart htPart_0)
	{
		return AnchorOptions[(int)htPart_0.Anchor];
	}

	[CompilerGenerated]
	internal static string eShMMOa3spg(double double_7)
	{
		return double_7.ToString("0.###", CultureInfo.InvariantCulture);
	}

	[CompilerGenerated]
	private bool xARMMq5vUxp(string string_179)
	{
		return Model.Parts.Any((HtPart p) => p.Id == string_179);
	}

	[CompilerGenerated]
	private string jeVMMgmR9LV()
	{
		int num = PartEditOperations.XU8Mh5u2EYy(Model);
		return string.Format(CultureInfo.InvariantCulture, "Đã xoá sạch toàn bộ {0} đường & vòng tròn tham chiếu vẽ tạm.", num);
	}

	[CompilerGenerated]
	private bool o1ZMMavmjZE(HtConnectionComponent htConnectionComponent_1)
	{
		return string.Equals(htConnectionComponent_1.ComponentCode, "LK" + SelectedConnectionSample.Code, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private void xX4MMK9wMas(UIApplication uiapplication_0)
	{
		HtSteelModel htSteelModel = HtSteelModelStore.RTsMH9mqlGF(uiapplication_0.ActiveUIDocument.Document, Model.ProjectId);
		if (htSteelModel == null)
		{
			ErrorText = "Chưa có mô hình HT Steel nào được lưu trong file Revit này.";
			return;
		}
		Model = htSteelModel;
		iVLMTlKSSlr.Clear();
		wJCMCubNP9D();
		FTMMixRu7MY();
		ErrorText = string.Empty;
		rIZMi2D4pto(bool_83: true);
		StatusText = string.Format(CultureInfo.InvariantCulture, "Đã nạp mô hình '{0}' ({1} cấu kiện) từ DataStorage của Revit.", Model.Name, Model.Parts.Count);
	}

	[CompilerGenerated]
	private void hrnMME5qfOE(string string_179)
	{
		ErrorText = "Lỗi nạp từ Revit: " + string_179;
	}

	[CompilerGenerated]
	private bool Y6AMM4gI5v1(string string_179)
	{
		return Model.Parts.Any((HtPart p) => p.Id == string_179);
	}

	[CompilerGenerated]
	private void zl2MMonTirE(object object_2)
	{
		ManualFamily = (object_2 as string) ?? "column";
	}

	[CompilerGenerated]
	private void Hj3MMkyuBI0(object object_2)
	{
		W5UMipdN3JG();
	}

	[CompilerGenerated]
	private void utEMMAN6r5c(object object_2)
	{
		E9yMioKCU3P();
	}

	[CompilerGenerated]
	private void EQiMMFU4kVi(object object_2)
	{
		N9TMikfodud();
	}

	[CompilerGenerated]
	private void KMJMMYRlBgO(object object_2)
	{
		ManualRotDeg = (object_2 as string) ?? "0";
	}

	[CompilerGenerated]
	private void RF9MMd6neXf(object object_2)
	{
		if (int.TryParse(object_2 as string, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			ColumnRefIndex = result;
		}
	}

	[CompilerGenerated]
	private void ycVMMphwe5R(object object_2)
	{
		b5ZMTK0iNCM = false;
		mPKMiKYjwPC();
	}

	[CompilerGenerated]
	private bool V46MMtYL21X(CodeDisplayItem codeDisplayItem_7)
	{
		return dbYMiynhVYf(codeDisplayItem_7.Code) == PXyMT74qJIK;
	}

	[CompilerGenerated]
	private bool QrDMMzNDBZb(SectionPreset sectionPreset_17)
	{
		return KKlMiSvHKSp(D4lMi7188Qr(sectionPreset_17), PXyMT74qJIK);
	}

	[CompilerGenerated]
	private bool X5YM9Vs3nJk(CodeDisplayItem codeDisplayItem_7)
	{
		return codeDisplayItem_7.Code == hntMTOo5SMY;
	}

	[CompilerGenerated]
	private bool nOTM9nMS96t(CodeDisplayItem codeDisplayItem_7)
	{
		return codeDisplayItem_7.Code == hntMTOo5SMY;
	}

	[CompilerGenerated]
	private bool X1xM9srH4q1(HtGridLine htGridLine_0)
	{
		if (Math.Abs(htGridLine_0.End.X - htGridLine_0.Start.X) >= 10.0 || !(Math.Abs(htGridLine_0.End.Y - htGridLine_0.Start.Y) > 100.0))
		{
			return false;
		}
		return string.Equals(GridName(htGridLine_0), YCOMTAca4O3, StringComparison.Ordinal);
	}

	[CompilerGenerated]
	private bool ENPM9HFFCr2(HtGridLine htGridLine_0)
	{
		if (Math.Abs(htGridLine_0.End.Y - htGridLine_0.Start.Y) >= 10.0 || !(Math.Abs(htGridLine_0.End.X - htGridLine_0.Start.X) > 100.0))
		{
			return false;
		}
		return string.Equals(GridName(htGridLine_0), V3OMTFA1eAB, StringComparison.Ordinal);
	}

	[CompilerGenerated]
	private void lLwM9UxYtHO(object object_2)
	{
		UStMeNivXYa();
	}

	[CompilerGenerated]
	private void N9AM9Lq17dD(object object_2)
	{
		BACMecPntVv();
	}

	[CompilerGenerated]
	private void K3MM9CpSFWL(object object_2)
	{
		oAyMejdaa8H();
	}

	[CompilerGenerated]
	private void EMpM9i5u9Fr(object object_2)
	{
		V0OM3gvcORx.Clear();
		RoofRowShift = "0";
		lelMemm7Rsf();
	}

	[CompilerGenerated]
	private void SnhM9eJNYNG(object object_2)
	{
		nwUMeTxoxRu();
	}

	[CompilerGenerated]
	private void h9MM9lXRsxo(object object_2)
	{
		MBLMe3axt7h();
	}

	[CompilerGenerated]
	private void GaKM9M75BIL(object? sender, NotifyCollectionChangedEventArgs e)
	{
		Of7Meexjx3k();
	}

	[CompilerGenerated]
	private bool JCsM9xN2pvG(HtRowOverride htRowOverride_0)
	{
		return htRowOverride_0.Index == NpDM37nQUyi;
	}

	[CompilerGenerated]
	private string Y6EM9mZqwTq()
	{
		int num = 0;
		foreach (string side in bHJMe9219n1())
		{
			HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "RoofPurlin" && s.Side == side);
			if (htRoofSystem != null)
			{
				RoofPurlinGenerator.pMHMrR3wfCi(Model, htRoofSystem);
				num++;
			}
		}
		if (num != 0)
		{
			return "Đã xoá " + num + " hệ xà gồ mái (xà gồ, ty giằng, con bọ của hệ).";
		}
		return "Chưa có hệ xà gồ mái để xoá.";
	}

	[CompilerGenerated]
	private string v1IM9jNTCk1()
	{
		HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "Monitor");
		if (htRoofSystem != null)
		{
			RoofPurlinGenerator.pMHMrR3wfCi(Model, htRoofSystem);
			return "Đã xoá khung nóc gió; xà gồ mái chính đã rải lại tới đỉnh.";
		}
		return "Chưa có khung nóc gió.";
	}

	[CompilerGenerated]
	internal static string OQ7M9NT4FM0(double double_7)
	{
		return double_7.ToString("0.##", CultureInfo.InvariantCulture);
	}

	[CompilerGenerated]
	private void JKEM9c6vL6l(object object_2)
	{
		dpQMefPamoO();
	}

	[CompilerGenerated]
	private void Fe2M9TRtxBv(object object_2)
	{
		V5JMeIxVMng();
	}

	[CompilerGenerated]
	private void dvOM93xIKTk(object object_2)
	{
		kkUMe60kfTl();
	}

	[CompilerGenerated]
	private void YBjM9Z1d9kV(object object_2)
	{
		YhYMerudbA2();
	}

	[CompilerGenerated]
	private void G9pM9P3XR3o(object object_2)
	{
		if (Yn8MZbeTTXf >= 0)
		{
			double num = xE1MiAT3Tyu(maSMZBtnik5, 0.0);
			OBnMZh3OOeN.RemoveAll((HtRowOverride htRowOverride_0) => htRowOverride_0.Index == Yn8MZbeTTXf);
			if (!(Math.Abs(num) <= 0.5))
			{
				OBnMZh3OOeN.Add(new HtRowOverride
				{
					Index = Yn8MZbeTTXf,
					ShiftMm = num
				});
			}
			siZMe2m5TR1();
		}
		else
		{
			ErrorText = "Hãy click chọn 1 hàng xà gồ tường trên hình trước.";
		}
	}

	[CompilerGenerated]
	private bool faLM9RZ6h08(HtRowOverride htRowOverride_0)
	{
		return htRowOverride_0.Index == Yn8MZbeTTXf;
	}

	[CompilerGenerated]
	private void V65M9JnjTIo(object object_2)
	{
		OBnMZh3OOeN.Clear();
		WallRowShift = "0";
		siZMe2m5TR1();
	}

	[CompilerGenerated]
	private void W5lM9DxRUMB(object? sender, NotifyCollectionChangedEventArgs e)
	{
		xYsMeJi2JIp();
	}

	[CompilerGenerated]
	internal static string PuqM9bQIQ2B(double double_7)
	{
		return double_7.ToString("0.##", CultureInfo.InvariantCulture);
	}

	[CompilerGenerated]
	private string m7wM9vZyZty(HtWallOpening htWallOpening_0, int int_10)
	{
		return string.Format(CultureInfo.InvariantCulture, "Cửa {0} · {1} {2:0}×{3:0} · trục {4} +{5:0}", int_10 + 1, KindLabel(htWallOpening_0.Kind), htWallOpening_0.WidthMm, htWallOpening_0.HeightMm, htWallOpening_0.GridRef, htWallOpening_0.OffsetMm);
	}

	[CompilerGenerated]
	private string VsHM9GjeUCU()
	{
		int num = 0;
		foreach (string QnuJElByLqc in nE3MebctQ8c())
		{
			HtRoofSystem htRoofSystem = Model.RoofSystems.FirstOrDefault((HtRoofSystem s) => s.Kind == "WallGirt" && s.Wall == QnuJElByLqc);
			if (htRoofSystem != null)
			{
				RoofPurlinGenerator.pMHMrR3wfCi(Model, htRoofSystem);
				num++;
			}
		}
		if (num != 0)
		{
			return "Đã xoá " + num + " hệ xà gồ tường (xà gồ, cửa, ty giằng, con bọ).";
		}
		return "Mặt tường này chưa có hệ xà gồ.";
	}

	[CompilerGenerated]
	internal static string T8cM9hidFsY(double double_7)
	{
		return double_7.ToString("0.##", CultureInfo.InvariantCulture);
	}

	[CompilerGenerated]
	private bool PTOM9wxGD6y(HtRoofSystem htRoofSystem_0)
	{
		if (htRoofSystem_0.Kind == "WallGirt")
		{
			return htRoofSystem_0.Wall == nE3MebctQ8c().First();
		}
		return false;
	}

	internal static bool VUGZEuQWvKuyFiKVQcgW()
	{
		return VQk1nyQWb7pGV87uLD8I == null;
	}
}

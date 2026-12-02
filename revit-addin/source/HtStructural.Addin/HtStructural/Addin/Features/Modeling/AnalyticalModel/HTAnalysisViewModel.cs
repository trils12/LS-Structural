using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhGio;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Dialogs;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;
using Microsoft.Win32;
using HtStructural.Addin.Features.Setup.HtMCP.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class HTAnalysisViewModel : ObservableObject, IMaterialDefinitionHost, ILoadCaseDisplayHost, ILoadComboHost
{
	private sealed class S9SBStGIEFA7CmjteGfI
	{
		[CompilerGenerated]
		private int tMPGI4fA2Rr;

		[CompilerGenerated]
		private int YOoGIowJANx;

		[CompilerGenerated]
		private int PwwGIkD7N0s;

		[CompilerGenerated]
		private int lJuGIAZuZma;

		[CompilerGenerated]
		private double yxLGIFo197m;

		[CompilerGenerated]
		private double dqvGIYLtGrt;

		[CompilerGenerated]
		private string cTMGIdmyb21 = string.Empty;

		internal static object Na7hQQyV7Kh6gOQQviZM;

		public int Diameter
		{
			[CompilerGenerated]
			get
			{
				return tMPGI4fA2Rr;
			}
			[CompilerGenerated]
			set
			{
				tMPGI4fA2Rr = value;
			}
		}

		public int Nx
		{
			[CompilerGenerated]
			get
			{
				return YOoGIowJANx;
			}
			[CompilerGenerated]
			set
			{
				YOoGIowJANx = value;
			}
		}

		public int Ny
		{
			[CompilerGenerated]
			get
			{
				return PwwGIkD7N0s;
			}
			[CompilerGenerated]
			set
			{
				PwwGIkD7N0s = value;
			}
		}

		public int TotalBars
		{
			[CompilerGenerated]
			get
			{
				return lJuGIAZuZma;
			}
			[CompilerGenerated]
			set
			{
				lJuGIAZuZma = value;
			}
		}

		public double AstCm2
		{
			[CompilerGenerated]
			get
			{
				return yxLGIFo197m;
			}
			[CompilerGenerated]
			set
			{
				yxLGIFo197m = value;
			}
		}

		public double RatioMu
		{
			[CompilerGenerated]
			get
			{
				return dqvGIYLtGrt;
			}
			[CompilerGenerated]
			set
			{
				dqvGIYLtGrt = value;
			}
		}

		public string OptionLabel
		{
			[CompilerGenerated]
			get
			{
				return cTMGIdmyb21;
			}
			[CompilerGenerated]
			set
			{
				cTMGIdmyb21 = value;
			}
		}

		internal static bool zFsR7EyVO3XUUck2a8jl()
		{
			return Na7hQQyV7Kh6gOQQviZM == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2468_0
	{
		public CancellationToken BlQG8UoNnXD;

		public HTAnalysisViewModel P0NG8LmKJyI;

		internal static _003C_003Ec__DisplayClass2468_0 qHteYDyUUT6KG58xPSVk;

		internal void zi1G8HNGwyV(double pct, string text)
		{
			P0NG8LmKJyI.CalculationProgressPercent = pct;
			P0NG8LmKJyI.CalculationStatusText = text;
			P0NG8LmKJyI.oi7NF5eHLAc();
		}

		internal static bool LBbVJ8yULo2XjxFPfXl9()
		{
			return qHteYDyUUT6KG58xPSVk == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2468_1
	{
		public List<(string, string)> yiUG8iQJUNH;

		public int He3G8eYgk7K;

		public int NJ9G8lK8wYT;

		public List<string> q3PG8MkDjwU;

		public _003C_003Ec__DisplayClass2468_0 Id2G89bFhpK;

		internal static _003C_003Ec__DisplayClass2468_1 QGyo5syUirUCtFfgA7YG;

		internal void mcuG8CSpm4T(Action<double, string> report)
		{
			string text = null;
			foreach (var item in yiUG8iQJUNH)
			{
				Id2G89bFhpK.BlQG8UoNnXD.ThrowIfCancellationRequested();
				He3G8eYgk7K++;
				report(Math.Round((double)He3G8eYgk7K / (double)Math.Max(1, NJ9G8lK8wYT) * 100.0, 0), $"{item.Item2} [{He3G8eYgk7K}/{NJ9G8lK8wYT}]...");
				try
				{
					HtFemAnalysisRunner.tpmN8YRlftp(Id2G89bFhpK.P0NG8LmKJyI.Engine, item.Item1);
					text = null;
				}
				catch (Exception ex)
				{
					lock (q3PG8MkDjwU)
					{
						q3PG8MkDjwU.Add(item.Item1 + ": " + ex.Message);
					}
					HtFemLogger.Warn("Loi giai " + item.Item1, ex);
					if (ex is InvalidOperationException && ex.Message == text)
					{
						throw new InvalidOperationException(ex.Message, ex);
					}
					text = ex.Message;
				}
			}
		}

		internal static bool RKb6OxyUewn9eMmwlgUQ()
		{
			return QGyo5syUirUCtFfgA7YG == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2564_0
	{
		public HTAnalysisViewModel gNDG8r39Wqd;

		public List<BeamChainMatchRow> KU4G8XCvbyo;

		private static _003C_003Ec__DisplayClass2564_0 G1s9UyyUhsx466fryvLJ;

		internal void S0LG86vVtSN()
		{
			gNDG8r39Wqd.BeamChainMappingGroups.Clear();
			gNDG8r39Wqd.BeamSpanMappingResults.Clear();
			foreach (BeamChainMatchRow item in KU4G8XCvbyo)
			{
				gNDG8r39Wqd.BeamChainMappingGroups.Add(item);
				foreach (BeamSpanMatchRow span in item.Spans)
				{
					gNDG8r39Wqd.BeamSpanMappingResults.Add(span);
				}
			}
			if (gNDG8r39Wqd.BeamChainMappingGroups.Count > 0)
			{
				gNDG8r39Wqd.SelectedBeamChainMappingGroup = gNDG8r39Wqd.BeamChainMappingGroups[0];
			}
			ICollectionView? o6bcicLNiOy = gNDG8r39Wqd.O6bcicLNiOy;
			if (o6bcicLNiOy != null)
			{
				o6bcicLNiOy.Refresh();
			}
			gNDG8r39Wqd.OnPropertyChanged("BeamChainMappingGroups");
			gNDG8r39Wqd.OnPropertyChanged("BeamSpanMappingResults");
			gNDG8r39Wqd.OnPropertyChanged("BeamSpanMappingView");
		}

		internal static bool P7HBLLyUwHtpbnW39MlW()
		{
			return G1s9UyyUhsx466fryvLJ == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3468_0
	{
		public bool zSkG5s0u949;

		public HTAnalysisViewModel SoQG5H0effX;

		public Func<HtBeam, double> U4AG5UuKQYp;

		public Func<HtBeam, double> pmQG5LYGGBi;

		internal static _003C_003Ec__DisplayClass3468_0 pH1mS1yLeLDYtKdrsMnL;

		internal void JK5G8FGExYK(HtBeam bm, out (double X, double Y) minPt, out (double X, double Y) maxPt, out (double X, double Y) unitDir)
		{
			double num = bm.N1?.X ?? 0.0;
			double num2 = bm.N1?.Y ?? 0.0;
			double num3 = bm.N2?.X ?? 0.0;
			double num4 = bm.N2?.Y ?? 0.0;
			if (zSkG5s0u949)
			{
				if (num > num3)
				{
					minPt = (X: num3, Y: num4);
					maxPt = (X: num, Y: num2);
				}
				else
				{
					minPt = (X: num, Y: num2);
					maxPt = (X: num3, Y: num4);
				}
			}
			else if (num2 <= num4)
			{
				minPt = (X: num, Y: num2);
				maxPt = (X: num3, Y: num4);
			}
			else
			{
				minPt = (X: num3, Y: num4);
				maxPt = (X: num, Y: num2);
			}
			double num5 = maxPt.X - minPt.X;
			double num6 = maxPt.Y - minPt.Y;
			double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
			unitDir = default;
			unitDir = default;
			ref(double X, double Y) reference = ref unitDir;
			(double, double) tuple;
			if (num7 <= 1E-06)
			{
				tuple = ((!zSkG5s0u949) ? (0.0, 1.0) : (1.0, 0.0));
			}
			else
			{
				tuple = (num5 / num7, num6 / num7);
			}
			reference = tuple;
		}

		internal bool k3RG8YshexB(HtBeam anchor, (double X, double Y) anchorJoinPt, (double X, double Y) anchorUnitDir, HtBeam cand, (double X, double Y) candJoinPt, (double X, double Y) candUnitDir, bool extendingRight, out double signedGap)
		{
			signedGap = double.MaxValue;
			if (anchor.Story == cand.Story)
			{
				if (anchor.IsNullSection == cand.IsNullSection)
				{
					double num = ((anchor.N1?.Z ?? 0.0) + (anchor.N2?.Z ?? 0.0)) * 0.5;
					double num2 = ((cand.N1?.Z ?? 0.0) + (cand.N2?.Z ?? 0.0)) * 0.5;
					if (Math.Abs(num - num2) <= 0.25)
					{
						if (!(Math.Abs(anchor.Width - cand.Width) <= 0.055) || !(Math.Abs(anchor.Height - cand.Height) <= 0.105))
						{
							return false;
						}
						if (Math.Abs(anchorUnitDir.X * candUnitDir.X + anchorUnitDir.Y * candUnitDir.Y) >= 0.985)
						{
							double num3 = 0.0 - anchorUnitDir.Y;
							var (num4, _) = anchorUnitDir;
							if (Math.Abs((candJoinPt.X - anchorJoinPt.X) * num3 + (candJoinPt.Y - anchorJoinPt.Y) * num4) <= 0.12)
							{
								double num5 = ((cand.N1?.X ?? 0.0) + (cand.N2?.X ?? 0.0)) * 0.5;
								double num6 = ((cand.N1?.Y ?? 0.0) + (cand.N2?.Y ?? 0.0)) * 0.5;
								if (Math.Abs((num5 - anchorJoinPt.X) * num3 + (num6 - anchorJoinPt.Y) * num4) <= 0.15)
								{
									double num7 = ((!extendingRight) ? (-1.0) : 1.0);
									signedGap = ((candJoinPt.X - anchorJoinPt.X) * anchorUnitDir.X + (candJoinPt.Y - anchorJoinPt.Y) * anchorUnitDir.Y) * num7;
									if (signedGap >= -0.15)
									{
										double num8 = Math.Sqrt((candJoinPt.X - anchorJoinPt.X) * (candJoinPt.X - anchorJoinPt.X) + (candJoinPt.Y - anchorJoinPt.Y) * (candJoinPt.Y - anchorJoinPt.Y));
										if (num8 > 0.15)
										{
											if (num8 <= 0.85)
											{
												double double_ = (anchorJoinPt.X + candJoinPt.X) * 0.5;
												double double_2 = (anchorJoinPt.Y + candJoinPt.Y) * 0.5;
												return SoQG5H0effX.jfDNts9Tx5Z(double_, double_2, num, anchor.Story, anchorUnitDir.X, anchorUnitDir.Y, num8);
											}
											return false;
										}
										return true;
									}
									return false;
								}
								return false;
							}
							return false;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			return false;
		}

		internal double jYOG8dIVoKF(HtBeam b)
		{
			JK5G8FGExYK(b, out (double, double) minPt, out (double, double) _, out (double, double) _);
			return Math.Round(minPt.Item2, 2);
		}

		internal double xWsG8p66E9i(HtBeam b)
		{
			JK5G8FGExYK(b, out (double, double) minPt, out (double, double) _, out (double, double) _);
			return Math.Round(minPt.Item1, 2);
		}

		internal double VqvG8tpHQ5M(HtBeam b)
		{
			JK5G8FGExYK(b, out (double, double) minPt, out (double, double) _, out (double, double) _);
			return Math.Round(minPt.Item1, 2);
		}

		internal double lFLG8zLcNxa(HtBeam b)
		{
			JK5G8FGExYK(b, out (double, double) minPt, out (double, double) _, out (double, double) _);
			return Math.Round(minPt.Item2, 2);
		}

		internal double ipHG5VcBcxu(HtBeam b)
		{
			JK5G8FGExYK(b, out (double, double) minPt, out (double, double) _, out (double, double) _);
			return Math.Round(minPt.Item1, 2);
		}

		internal double RsdG5n9PsYi(HtBeam b)
		{
			JK5G8FGExYK(b, out (double, double) minPt, out (double, double) _, out (double, double) _);
			return Math.Round(minPt.Item2, 2);
		}

		internal static bool h8r8RwyLlCwCdPe22ESy()
		{
			return pH1mS1yLeLDYtKdrsMnL == null;
		}
	}

	[CompilerGenerated]
	private static HTAnalysisViewModel? zP9cHk6hG75;

	[CompilerGenerated]
	private UIDocument? a3HcHAbWB71;

	[CompilerGenerated]
	private readonly HtFemEngine sQ4cHFCy9fw = new HtFemEngine();

	[CompilerGenerated]
	private readonly RevitFemModelReader gZ4cHYyuvxs = new RevitFemModelReader();

	[CompilerGenerated]
	private readonly HtAnalysisHandler fmIcHdgQP4m;

	[CompilerGenerated]
	private readonly ExternalEvent KQrcHpLc5XL;

	[CompilerGenerated]
	private Action? DCkcHtDjxdb;

	[CompilerGenerated]
	private Action<double, double, double>? mHbcHzHh3jX;

	private string YgncUVQCaGd = "fem";

	private string cM1cUnBUdZ9 = "blank";

	private bool dd4cUsuiNhM;

	private double ofTcUHddoJH = 0.55;

	private bool HW9cUUYn0PV = true;

	private bool qRNcUL84XqZ = true;

	private bool e1BcUCr61FI = true;

	private double bBdcUiA1YDw = 1.0;

	private bool uyZcUeHB5ae = true;

	private string pumcUl8JSgp = "split";

	private bool A8GcUMBUWeJ = true;

	private bool cOHcU9BG57m = true;

	private string BNmcUxZFAKS = "Ready. Model loaded.";

	public static readonly string LogFilePath;

	private bool QCbcUmhOeW3;

	private static readonly System.Windows.Media.Color[] i9fcUjMCB57;

	private string BorcUNtulpE = "14";

	private string pm8cUclCr0U = "14";

	private bool aOQcUTneN7G;

	private HtFemDetachedSpreadsheetWindow? zy8cU316Om5;

	[CompilerGenerated]
	private readonly ObservableCollection<string> VnJcUZbIArh = new ObservableCollection<string> { "Tất cả trạng thái", "PASS", "CHƯA ĐẠT (CHECK/TĂNG TIẾT DIỆN)" };

	private string u0ZcUPH6cyJ = "ULS";

	[CompilerGenerated]
	private ICommand Vd2cURlJqvF;

	[CompilerGenerated]
	private readonly ICommand fu1cUJjbBBN;

	[CompilerGenerated]
	private readonly ICommand FvtcUDR2uRw;

	[CompilerGenerated]
	private readonly ICommand pA2cUbuBMFR;

	[CompilerGenerated]
	private readonly ICommand HfvcUvlcDlM;

	[CompilerGenerated]
	private readonly ICommand mcFcUBHL1oq;

	[CompilerGenerated]
	private string? JXacUGrggCA;

	[CompilerGenerated]
	private (double, double, double, double)? PqIcUhG0JDP;

	[CompilerGenerated]
	private readonly ICommand xEncUwKZ4Dp;

	[CompilerGenerated]
	private readonly ICommand zv6cUQaDCDF;

	[CompilerGenerated]
	private readonly ICommand tG2cU6cBOv5;

	[CompilerGenerated]
	private readonly ICommand w52cUrC0xaO;

	[CompilerGenerated]
	private readonly ICommand dbWcUXF9qHD;

	[CompilerGenerated]
	private readonly ICommand FI6cU0QYbpO;

	[CompilerGenerated]
	private readonly ICommand WnFcU23BQgT;

	[CompilerGenerated]
	private readonly ICommand pQ0cUfo9BBG;

	[CompilerGenerated]
	private readonly List<SlabDistributionModeOption> BOccUIxsVVn = new List<SlabDistributionModeOption>
	{
		new SlabDistributionModeOption
		{
			Mode = HtSlabDistributionMode.FemShell,
			DisplayName = "Shell (Phần tử vỏ)",
			ToolTip = "Chia lưới FEM vỏ MITC4 truyền lực qua nút"
		},
		new SlabDistributionModeOption
		{
			Mode = HtSlabDistributionMode.Tributary,
			DisplayName = "Tributary (Diện 45°)",
			ToolTip = "Truyền tải hình thang / tam giác 45 độ tĩnh học về dầm (chuẩn ETABS Membrane)"
		}
	};

	private bool dGtcUyIYoqT;

	[CompilerGenerated]
	private bool LKCcUSNyCFT = true;

	[CompilerGenerated]
	private bool PKScUWOnH1T = true;

	[CompilerGenerated]
	private bool RhMcU8bbE1k = true;

	[CompilerGenerated]
	private bool acmcU5Jdgve = true;

	[CompilerGenerated]
	private bool dLjcUuWGSh0 = true;

	[CompilerGenerated]
	private bool T79cU1e4beQ = true;

	private readonly Stack<FemUndoSnapshot> GS7cU7I62sX = new Stack<FemUndoSnapshot>();

	private readonly Stack<FemUndoSnapshot> nw5cUOL1gbA = new Stack<FemUndoSnapshot>();

	[CompilerGenerated]
	private ICommand nNPcUq0WWqG;

	[CompilerGenerated]
	private ICommand m1fcUgT7m54;

	private static readonly int[] ScDcUawIIjo;

	private static readonly object pT1cUKq2VYU;

	[CompilerGenerated]
	private QuickModelSettings jVTcUEOe4II = QuickModelSettings.ABxN1HRrI2o(2);

	private bool siVcU4aq75F;

	private string BAhcUoyoQF2 = "DM";

	private bool LjUcUkOrMqy;

	private bool y8VcUAECx5a;

	private string QXhcUFSCo0S = "All";

	private bool LoucUY17t5P = true;

	private bool aMpcUdjXXDf = true;

	private bool SBvcUpJ2bny = true;

	private bool IlXcUtPADWH = true;

	private bool Kq1cUzRxv3T = true;

	private bool a4XcLVvnHdT;

	private bool itecLnuJQd3 = true;

	private bool PJscLshGBOv;

	private bool J5KcLHxUGxw;

	private string f5ecLU1OKOu = "reactions";

	[CompilerGenerated]
	private readonly BulkObservableCollection<BaseReactionRow> cRkcLLP18XB = new BulkObservableCollection<BaseReactionRow>();

	private SlabDesignStrip? TjRcLChGi5D;

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> cUpcLigoZXV = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> GAicLeS7WGv = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> qYNcLly0iLq = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> BjYcLMIxjhu = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> NTScL943mJ8 = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> wbWcLxx8h4A = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> uJxcLmai7UV = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> MuAcLjk7l2g = new ObservableCollection<LoadComboItem>();

	private string tnxcLN4R1kF = "TTTX_TTTT";

	private string RoXcLcOanx5 = "TTTX_TTDH";

	private string OtMcLTCZL65 = "TTTX_TTTT";

	private string jF6cL3rPAsK = "TTTX_TTDH";

	private string tWXcLZKP8cX = "TTTX_TTTT";

	private string eaVcLPbCLQo = "TTTX_TTDH";

	private FoundationWorkspace? Ec9cLRT2M1M;

	private bool R70cLJ7VWxb;

	private ICommand? SnncLDW3RRO;

	[CompilerGenerated]
	private FoundationWorkspace sk8cLbZOktl = new FoundationWorkspace
	{
		WorkspaceKind = "PILE"
	};

	[CompilerGenerated]
	private FoundationWorkspace qULcLvL4bAF = new FoundationWorkspace
	{
		WorkspaceKind = "STRIP"
	};

	[CompilerGenerated]
	private FoundationWorkspace okYcLBxHdH0 = new FoundationWorkspace
	{
		WorkspaceKind = "SINGLE"
	};

	[CompilerGenerated]
	private ICommand o5qcLGC7h6Z;

	[CompilerGenerated]
	private ICommand vDGcLh81a4m;

	[CompilerGenerated]
	private ICommand AMFcLw66pub;

	[CompilerGenerated]
	private ICommand kJPcLQnAAFr;

	[CompilerGenerated]
	private ICommand mkicL6ljnkM;

	[CompilerGenerated]
	private ICommand nQtcLrWLDN6;

	[CompilerGenerated]
	private ICommand x43cLXELGa6;

	[CompilerGenerated]
	private ICommand M9JcL0F4bNr;

	[CompilerGenerated]
	private ICommand fs3cL2n4YjF;

	[CompilerGenerated]
	private ICommand ME1cLf93xZ4;

	[CompilerGenerated]
	private ICommand arucLI2JYEu;

	[CompilerGenerated]
	private ICommand S9HcLy8fQAs;

	[CompilerGenerated]
	private ICommand n4UcLSea9Qq;

	[CompilerGenerated]
	private ICommand V8EcLWCwEyZ;

	[CompilerGenerated]
	private ICommand gTjcL8XMeVI;

	[CompilerGenerated]
	private ICommand nfDcL5ObivN;

	[CompilerGenerated]
	private ICommand qVhcLuFHiI6;

	[CompilerGenerated]
	private ICommand SqncL1hLihE;

	[CompilerGenerated]
	private ICommand a0YcL7g6mo5;

	[CompilerGenerated]
	private ICommand UWkcLOP0fyv;

	[CompilerGenerated]
	private ICommand VJxcLqwXio8;

	[CompilerGenerated]
	private ICommand EApcLg29CdD;

	[CompilerGenerated]
	private ICommand DLUcLaVL3Ey;

	[CompilerGenerated]
	private ICommand JQLcLKGektk;

	[CompilerGenerated]
	private ICommand e3scLEo0BHF;

	[CompilerGenerated]
	private ICommand wG2cL4yBawM;

	[CompilerGenerated]
	private ICommand VLecLonsxbP;

	[CompilerGenerated]
	private ICommand IrKcLktSMIv;

	[CompilerGenerated]
	private ICommand xXmcLAU0DtQ;

	[CompilerGenerated]
	private ICommand BtLcLFeXH4m;

	[CompilerGenerated]
	private ICommand xVPcLYtJiJQ;

	[CompilerGenerated]
	private ICommand il0cLdykKuR;

	[CompilerGenerated]
	private ICommand w4GcLpOAIP0;

	[CompilerGenerated]
	private ICommand wlgcLt5NA5F;

	[CompilerGenerated]
	private ICommand QgtcLzKnP4U;

	[CompilerGenerated]
	private ICommand ddWcCVqXlXw;

	[CompilerGenerated]
	private ICommand dTLcCn1NfKR;

	[CompilerGenerated]
	private ICommand xSecCsrl47W;

	[CompilerGenerated]
	private ICommand xIEcCHie7Dh;

	[CompilerGenerated]
	private ICommand cvdcCUy6UYH;

	[CompilerGenerated]
	private ICommand b2VcCLIrrim;

	[CompilerGenerated]
	private ICommand NIvcCCaPkke;

	[CompilerGenerated]
	private ICommand nTOcCiIQbDQ;

	[CompilerGenerated]
	private ICommand O5pcCeNY3lc;

	[CompilerGenerated]
	private ICommand CqFcClBL5i7;

	[CompilerGenerated]
	private ICommand jujcCMW3bL1;

	[CompilerGenerated]
	private ICommand W6RcC99EoyR;

	[CompilerGenerated]
	private ICommand hyecCxqWwuH;

	[CompilerGenerated]
	private ICommand YeMcCmUxYCG;

	[CompilerGenerated]
	private ICommand tBTcCjUYJiK;

	[CompilerGenerated]
	private ICommand MrtcCNdaEmT;

	[CompilerGenerated]
	private ICommand eJWcCcmsDQ4;

	private bool SlpcCT5wHVo;

	private bool IhwcC3Vyema;

	private HtPileCapModel? XpCcCZtmPJ7;

	private string HkxcCP7nQtV = "design";

	[CompilerGenerated]
	private ICommand W7ScCRhwiC4;

	private bool ju6cCJUHsD5;

	private int m0kcCDXJKmP;

	[CompilerGenerated]
	private HtPileCapModel? faqcCbdYAVE;

	[CompilerGenerated]
	private ICommand iRxcCvqsaEi;

	[CompilerGenerated]
	private ICommand v9rcCBuqwT9;

	[CompilerGenerated]
	private readonly ICommand KsqcCG3YOWy;

	[CompilerGenerated]
	private readonly ICommand YTDcChqBpwV;

	[CompilerGenerated]
	private readonly ICommand c36cCwyTdaF;

	[CompilerGenerated]
	private readonly ICommand zwjcCQFXqB9;

	[CompilerGenerated]
	private readonly ICommand TLtcC64DdyF;

	[CompilerGenerated]
	private string iDxcCrUUe6Q = "Layer A";

	[CompilerGenerated]
	private string MVUcCXkchdL = "Column Strip";

	[CompilerGenerated]
	private double WorcC0JqheC = 1.0;

	[CompilerGenerated]
	private double Kp6cC2eyU86 = 1.0;

	[CompilerGenerated]
	private double cxEcCfBxqP0;

	[CompilerGenerated]
	private ICommand LfEcCIXFoy5;

	private HtsinglefootingAuditWindow? HdVcCy4WV95;

	[CompilerGenerated]
	private readonly ICommand MgBcCSLZ4Ap;

	[CompilerGenerated]
	private readonly ICommand G9icCW9G6io;

	[CompilerGenerated]
	private readonly ICommand GHhcC8M3fCk;

	[CompilerGenerated]
	private readonly ICommand jM3cC5Noo1j;

	[CompilerGenerated]
	private readonly ICommand aPecCun8CoU;

	private bool XGNcC18pq2e;

	private ICommand? X83cC7ciwpy;

	private ICommand? ghFcCObBEhf;

	private ICommand? MSIcCqEg7rP;

	private readonly List<ColumnDesignRow> RsocCgxFrgp = new List<ColumnDesignRow>();

	private readonly Dictionary<int, List<ColumnComboForce>> KikcCaBGrhW = new Dictionary<int, List<ColumnComboForce>>();

	private bool xcxcCKdX2ba;

	[CompilerGenerated]
	private readonly ObservableCollection<HtMaterialDefinition> zuwcCEgjMph = new ObservableCollection<HtMaterialDefinition>();

	private HtMaterialDefinition? mu6cC4Etiwm;

	[CompilerGenerated]
	private Action<object>? wekcCou6bdY;

	private DesignSummaryRow? K7xcCk2P16o;

	private bool uDncCAkbIup = true;

	private bool V2FcCFmm7Xm;

	private bool zdocCY6Jr5k = true;

	private bool VhhcCdgE8pF = true;

	private bool D8XcCp57l2a = true;

	private bool p77cCtqRfq1 = true;

	private bool BrtcCzbiXro = true;

	private bool ICSciVTaH8y = true;

	private bool aM9cinZM9iH;

	private string lWtcisX8PPA = "beam";

	[CompilerGenerated]
	private readonly ObservableCollection<DesignSummaryRow> BKpciHV0L4n = new ObservableCollection<DesignSummaryRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamDesignRow> UvuciUTJwhw = new ObservableCollection<BeamDesignRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<ColumnDesignRow> k8AciLx2fVf = new ObservableCollection<ColumnDesignRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<SlabStripDesignResult> Pd2ciCWpQtT = new ObservableCollection<SlabStripDesignResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSpanMatchRow> kESciiIDyQE = new ObservableCollection<BeamSpanMatchRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamChainMatchRow> Kclcie2B9HK = new ObservableCollection<BeamChainMatchRow>();

	private BeamChainMatchRow? aNUcilYxnQV;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSupportNode> MOOciM9GiRo = new ObservableCollection<BeamSupportNode>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSpanMatchRow> xGZci9YLPrQ = new ObservableCollection<BeamSpanMatchRow>();

	private string uFncixtyVUA = "nodes";

	private ICommand? DbKcimaRxVp;

	private ICommand? PT7cijO7H2a;

	private ICommand? PmdciN5sR8M;

	private ICollectionView? O6bcicLNiOy;

	private BeamDesignRow? v9LciTXrTOB;

	private ColumnDesignRow? qYdci33hT7T;

	private SlabStripDesignResult? eH9ciZoKAot;

	private BeamSpanMatchRow? R6NciPKqGEY;

	private bool CMZciRNQTmy;

	private string IjyciJ06QpC = "All";

	private string x4dciDEG4Mm = "Tất cả tầng";

	private string xOvcibgKorn = string.Empty;

	private string I9ocivRqj6y = "Tất cả trạng thái";

	[CompilerGenerated]
	private readonly ObservableCollection<string> xfDciBeXApu = new ObservableCollection<string>();

	private string eohciGbP6F9 = "TTTX_TTDH";

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> FiGcihjN101 = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> nMxciwY5U9x = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> iHmciQluTFg = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly CoverConfig jhyci6qs4bm = new CoverConfig();

	[CompilerGenerated]
	private readonly RebarSpecConfig PGAcirXuYxq = new RebarSpecConfig();

	private string hUSciX7AlJX = "BEAM";

	[CompilerGenerated]
	private ICommand H35ci0Tbdnt;

	[CompilerGenerated]
	private ICommand fPbci21mskU;

	private bool ofwcifAcxeB = true;

	private bool WVRciIOU9Ot = true;

	[CompilerGenerated]
	private readonly ICommand SPcciyK5kSg;

	[CompilerGenerated]
	private readonly ICommand vcRciSkofiQ;

	[CompilerGenerated]
	private readonly ICommand IdVciWdhdN1;

	[CompilerGenerated]
	private readonly ICommand LRQci82cm05;

	[CompilerGenerated]
	private readonly ICommand Pkuci5CwwDq;

	[CompilerGenerated]
	private readonly ICommand tuQciuC0hgg;

	[CompilerGenerated]
	private readonly ICommand Mckci13IVXC;

	[CompilerGenerated]
	private readonly ICommand NCtci7oBvag;

	[CompilerGenerated]
	private readonly ICommand zTbciO32g6w;

	[CompilerGenerated]
	private readonly ICommand auHciqCj8mJ;

	[CompilerGenerated]
	private readonly ICommand NeJcigj98cI;

	[CompilerGenerated]
	private readonly ICommand cqVciam2LsH;

	[CompilerGenerated]
	private readonly ICommand cwHciK12kLR;

	[CompilerGenerated]
	private readonly ICommand gEQciEy3VYd;

	[CompilerGenerated]
	private readonly ICommand FMmci4dJGK3;

	[CompilerGenerated]
	private ICommand B2jciowRmiJ;

	[CompilerGenerated]
	private ICommand sB6cikZFHsF;

	[CompilerGenerated]
	private ICommand UGnciATRJUH;

	[CompilerGenerated]
	private ICommand UqVciF25qcY;

	[CompilerGenerated]
	private ICommand FxGciYLv9Nw;

	[CompilerGenerated]
	private ICommand tTEcidIQi4v;

	[CompilerGenerated]
	private readonly ICommand Y4Dcip0WKtp;

	[CompilerGenerated]
	private readonly ICommand cd2citxDSYH;

	[CompilerGenerated]
	private readonly ICommand dMDciz7pyV6;

	[CompilerGenerated]
	private readonly ICommand hAPceVboTYk;

	[CompilerGenerated]
	private readonly ICommand cgocenH15ZT;

	[CompilerGenerated]
	private readonly ICommand efIcesv2Lar;

	[CompilerGenerated]
	private readonly ICommand iL5ceHvAqAP;

	[CompilerGenerated]
	private readonly ICommand xrvceU3Ek2b;

	[CompilerGenerated]
	private bool FYgceLUgC5S = true;

	private BeamManualRebarWindow? i08ceCSJyTJ;

	private HtBeamAuditWindow? Hn5ceigiybW;

	private HtColumnInteraction3DWindow? ifncee0AgcV;

	private HtSlabAuditWindow? BDwcelFMZry;

	[CompilerGenerated]
	private readonly ObservableCollection<HtMaterialDefinition> LiuceMGjkKm = new ObservableCollection<HtMaterialDefinition>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtMaterialDefinition> TsIce9m9tGC = new ObservableCollection<HtMaterialDefinition>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtMaterialDefinition> kJVcexe11TJ = new ObservableCollection<HtMaterialDefinition>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtMaterialDefinition> dWvcemfQk6Y = new ObservableCollection<HtMaterialDefinition>();

	private HtMaterialDefinition? qEfcejCkv5f;

	private HtMaterialDefinition? v9ZceNGxwaj;

	private HtMaterialDefinition? XBtcec4dACb;

	private readonly HashSet<HtMaterialDefinition> qMPceTeOEVD = new HashSet<HtMaterialDefinition>();

	private bool zPfce3NhqPa = true;

	private bool g0YceZNwS4u = true;

	private bool eaVcePOEcOS = true;

	private bool crTceRFFqkb = true;

	private bool a6EceJaNgdQ = true;

	private ICommand? LQTceD6nrNA;

	[CompilerGenerated]
	private readonly BulkObservableCollection<HtSectionCatalogItem> TjpcebIrxot = new BulkObservableCollection<HtSectionCatalogItem>();

	private HtSectionCatalogItem? kTjcevyOh00;

	private string XqYceBnd61V = "sections";

	[CompilerGenerated]
	private ICommand? XPyceGtkswQ;

	[CompilerGenerated]
	private readonly ICommand z6bcehXstFk;

	[CompilerGenerated]
	private readonly ICommand tjccewPmiQU;

	[CompilerGenerated]
	private readonly ICommand IYjceQNHvUk;

	[CompilerGenerated]
	private readonly ICommand gxTce6yuXIm;

	[CompilerGenerated]
	private readonly ICommand HTlcerpvCO2;

	[CompilerGenerated]
	private readonly ICommand qhpceXfa8pd;

	private string Y8Hce0ex1uc = "B20";

	[CompilerGenerated]
	private readonly ObservableCollection<string> fTCce2ovA1g = new ObservableCollection<string>
	{
		"200x300", "220x350", "220x400", "220x500", "250x400", "250x500", "250x600", "300x500", "300x600", "300x700",
		"400x600", "400x800"
	};

	[CompilerGenerated]
	private readonly ObservableCollection<string> JxZcefnuUrb = new ObservableCollection<string> { "200x300", "220x350", "220x400", "220x500", "250x400", "250x500", "250x600", "300x500", "300x600", "300x700" };

	private string s1pceI3HdH2 = "D220x400";

	[CompilerGenerated]
	private readonly ObservableCollection<string> kGKceyuqlO6 = new ObservableCollection<string> { "200x200", "220x220", "250x250", "250x300", "250x350", "300x300", "300x400", "400x400", "400x500", "500x500" };

	private string ToAceSpMoJJ = "C220x300";

	[CompilerGenerated]
	private string MT5ceW4GXmj = "2-Corner Rectangle";

	[CompilerGenerated]
	private Action? SOwce8cCwRt;

	private bool W2ece5gt9U6;

	private string WCpceuYgCDu = "add";

	private string tEUce17int7 = "beam";

	private HtSectionCatalogItem? jLEce7spffu;

	private HtSectionShapeType NExceO3dWWT;

	private HtMaterialKind rwBceqrxNWL;

	private HtMaterialDefinition? l0EcegqINcM;

	private string ACWceaQrnqu = "220x450";

	private double vfAceKILp7L = 220.0;

	private double wQvceEDMvPs = 450.0;

	private double VvSce4aBQZ4 = 9.0;

	private double oaxceoMa77w = 6.5;

	private double JGZcekSTSSV = 114.0;

	private double h6oceACD4CX = 4.5;

	private double uM0ceFnBV2G = 10.0;

	private string G5uceYwGJ6c = "Beam";

	[CompilerGenerated]
	private readonly ObservableCollection<string> kR5cedKIRsw = new ObservableCollection<string>();

	private string hy1cepejcKE = string.Empty;

	[CompilerGenerated]
	private ICommand KoZcetmEryK;

	[CompilerGenerated]
	private ICommand ewncezIt7uu;

	[CompilerGenerated]
	private ICommand uU4clVpZYmJ;

	[CompilerGenerated]
	private ICommand RcrclnImMqB;

	[CompilerGenerated]
	private ICommand wvjclsCGw5H;

	[CompilerGenerated]
	private ICommand RwLclHfC0y5;

	[CompilerGenerated]
	private ICommand zD8clUS4HpB;

	[CompilerGenerated]
	private ICommand s2GclL5tN7G;

	[CompilerGenerated]
	private ICommand nPhclC2oucr;

	[CompilerGenerated]
	private ICommand aO6cliOvogP;

	[CompilerGenerated]
	private ICommand Yqsclermbse;

	[CompilerGenerated]
	private ICommand RkNcllpRRsM;

	[CompilerGenerated]
	private ICommand qKJclMfdDbU;

	private HtMaterialDefinition? bwfcl966NGo;

	[CompilerGenerated]
	private readonly ObservableCollection<ModalModeItem> Rugclx29l9M = new ObservableCollection<ModalModeItem>();

	private double J0Pclm7xnWs;

	private double Hc2cljCdcyg;

	private double Cb0clNdZmrm;

	private double faxclcLfqxi;

	private double MDSclTZdAJx;

	private double P97cl3Wxb21;

	private double CIIclZv9N3m;

	private string A2oclPX9UJK = "UCOMBO1";

	private string MnUclR3HbuP = "combo";

	[CompilerGenerated]
	private readonly ObservableCollection<string> DshclJBuYaP = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> BqXclDZGOvB = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtRevitLoadCase> ahfclbKgVmc = new ObservableCollection<HtRevitLoadCase>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtRevitLoadCombination> pPeclvqn5Xq = new ObservableCollection<HtRevitLoadCombination>();

	private HtRevitLoadCombination? pU2clBdCikE;

	private bool? ipAclGNJ9kl = true;

	private bool dhuclhTQp4x = true;

	private bool ksmclwXamWD;

	private bool buoclQxLFP1;

	private bool eOIcl6eJrlu = true;

	private bool bl9clr3XhaI = true;

	private bool CElclXa6mbY = true;

	private bool Cxdcl0SCEnG = true;

	[CompilerGenerated]
	private readonly ObservableCollection<string> jOGcl2dllf4 = new ObservableCollection<string>();

	private string jC6clfsJAV6 = "Tất cả tổ hợp";

	[CompilerGenerated]
	private readonly ObservableCollection<string> AXuclIZJO3B = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> mBwclynUDry = new ObservableCollection<string>();

	private string T30clSgVOx9 = "BAO_ULS";

	private string RL7clW2uCZ7 = "TTTX_TTTT";

	private string d4Pcl8M6hfm = "UCOMBO1";

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> SCIcl50Qg2x = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> OFQcluPdpwg = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboItem> CjEcl1B4icX = new ObservableCollection<LoadComboItem>();

	[CompilerGenerated]
	private ICommand w0Qcl76dmnb;

	[CompilerGenerated]
	private ICommand eWAclOA2sEp;

	[CompilerGenerated]
	private ICommand oKBclq4ZL0H;

	[CompilerGenerated]
	private ICommand vnVclg5Cvm4;

	private string IDccla4R1HM = "TTTX_TTDH";

	private string XTbclKOQ59D = "BAO_ULS";

	private string yO9clE03SM2 = "TTTX_TTTT";

	private string CKScl4MynYr = "TTTX_TTDH";

	private string GRucloHU1m9 = "TTTX_TTTT";

	private string JbAclkcHCQO = "TTTX_TTTT";

	[CompilerGenerated]
	private readonly ICommand uNCclAFoW3e;

	[CompilerGenerated]
	private readonly ICommand FdvclFtiTVM;

	[CompilerGenerated]
	private ICommand g97clY0SMeZ;

	[CompilerGenerated]
	private readonly ICommand sARcldODw9s;

	[CompilerGenerated]
	private readonly ICommand MuoclpAKWjJ;

	[CompilerGenerated]
	private readonly ICommand B7bcltaaF8k;

	[CompilerGenerated]
	private readonly ICommand fX3clz8HvN3;

	[CompilerGenerated]
	private readonly ICommand pOscMVaDZeH;

	[CompilerGenerated]
	private readonly ICommand nvkcMno62Ff;

	[CompilerGenerated]
	private readonly ICommand GhGcMsSqevm;

	[CompilerGenerated]
	private readonly ICommand raScMHinXH7;

	[CompilerGenerated]
	private readonly ICommand o86cMUNQklu;

	[CompilerGenerated]
	private readonly ICommand p0ScMLkGZW3;

	[CompilerGenerated]
	private readonly ICommand sKKcMCImcws;

	[CompilerGenerated]
	private readonly ICommand JfhcMifWblx;

	[CompilerGenerated]
	private readonly ICommand gh8cMer48ms;

	[CompilerGenerated]
	private readonly ICommand QHocMlU5NPQ;

	[CompilerGenerated]
	private readonly ICommand LXccMMQX6br;

	[CompilerGenerated]
	private readonly ICommand ceTcM9iFu0g;

	[CompilerGenerated]
	private readonly ICommand pZdcMxwEUq1;

	[CompilerGenerated]
	private readonly ICommand JXxcMmw5qTT;

	[CompilerGenerated]
	private readonly ICommand YE1cMjL7Pb0;

	[CompilerGenerated]
	private readonly ICommand ps6cMNSE1Bk;

	[CompilerGenerated]
	private readonly ICommand xobcMcKlufv;

	[CompilerGenerated]
	private readonly ICommand wZQcMTyvNKX;

	[CompilerGenerated]
	private readonly ICommand YSdcM3EpI6o;

	[CompilerGenerated]
	private readonly ICommand HEbcMZ1W6GY;

	[CompilerGenerated]
	private readonly ICommand mbAcMPpoCOL;

	[CompilerGenerated]
	private readonly ICommand KOScMR33gsx;

	[CompilerGenerated]
	private readonly ICommand ROscMJwHl8H;

	[CompilerGenerated]
	private readonly ICommand EoccMDV733p;

	[CompilerGenerated]
	private readonly ICommand HjWcMb8LVf1;

	[CompilerGenerated]
	private readonly ICommand NcmcMvQMt1J;

	private string a5JcMB0oelb = "Frame";

	[CompilerGenerated]
	private string IaBcMGXRk71 = "200 mm";

	[CompilerGenerated]
	private string EtMcMhP8hev = "P1";

	[CompilerGenerated]
	private string uAscMwDedfQ = "B30";

	private string eRAcMQcakT6 = "WALL";

	[CompilerGenerated]
	private string EbAcM6rKRU7 = "Gravity (-Z)";

	[CompilerGenerated]
	private double irQcMrekkHE = 14.5;

	[CompilerGenerated]
	private string EZZcMX94FQj = "Replace";

	private string CK4cM0CySCq = "LIVE";

	[CompilerGenerated]
	private double dZ6cM2gRYV7 = 2.4;

	[CompilerGenerated]
	private readonly ObservableCollection<string> wR4cMfTbyQm = new ObservableCollection<string>();

	private ObservableCollection<AnalyticalWallLoadConfig> jmncMIsfdMV = new ObservableCollection<AnalyticalWallLoadConfig>();

	private AnalyticalWallLoadConfig? GrDcMy96Wm3;

	private double LFvcMSFYyw1 = 3.42;

	private double HRjcMWo0VFe = 0.4;

	private double iEccM8tDXle = 1.0;

	private bool DjXcM5OuIwh;

	private double UuGcMuQOXuA;

	private double Uh2cM1UGWll = 2.0;

	private ObservableCollection<DeadLoadConfig> JG5cM7VK9rZ = new ObservableCollection<DeadLoadConfig>();

	private DeadLoadConfig? CRscMOQpMlH;

	private bool P0jcMqNOZnA = true;

	[CompilerGenerated]
	private ICommand uXLcMgpGWuP;

	[CompilerGenerated]
	private ICommand FxdcMaEp1kl;

	[CompilerGenerated]
	private ICommand il0cMKoo4gQ;

	[CompilerGenerated]
	private ICommand MZccMEfGR9a;

	[CompilerGenerated]
	private ICommand ukVcM4fN3pN;

	[CompilerGenerated]
	private readonly ObservableCollection<HtStoryMass> MpUcMojSVbq = new ObservableCollection<HtStoryMass>();

	[CompilerGenerated]
	private readonly ObservableCollection<WindProvince> W1ocMk39vua = new ObservableCollection<WindProvince>();

	[CompilerGenerated]
	private readonly ObservableCollection<WindLocationInfo> eOJcMAiISE5 = new ObservableCollection<WindLocationInfo>();

	[CompilerGenerated]
	private readonly ObservableCollection<WindTerrainCategory> BdwcMFKIgQB = new ObservableCollection<WindTerrainCategory>();

	private WindProvince? VJUcMYg4RGS;

	private WindLocationInfo? x4YcMdZQcVr;

	private WindTerrainCategory? nKqcMphv5XB;

	[CompilerGenerated]
	private readonly ObservableCollection<string> HeKcMtXP6HF = new ObservableCollection<string>();

	private string? kdvcMzGo3sW;

	private string? lO2c9Va9Nhe;

	private string? ueBc9na4gO6;

	private string? xc1c9svOtlw;

	private string? V3Fc9HOwTCs;

	private string? IrQc9Uj4OCT;

	private string MZuc9LpJt8X = "II";

	private double bZqc9CUmOAq = 0.95;

	private double TNIc9iIwiS7 = 44.0;

	private double HaTc9eXbvJZ;

	private double s0oc9le27sb;

	private string HKQc9MvnbaN = "Modal: Not run | Wind: Not calculated";

	private int CU9c99Rrebu;

	private string loAc9xjygQo = "1.0";

	private string FIyc9mMdafL = "1.0";

	private HtLevel? J4kc9jq0ysA;

	private HtRevitLoadCase? Ha6c9NCBcP4;

	private bool mtTc9cnjyMI;

	private double zDTc9TMJu5c = 1.2;

	private double iBic93H75qG = 2.8;

	private double syAc9ZKGOS5 = 3.6;

	private double HJ1c9PLhEQy = 0.12;

	private double vpTc9RmbTbA = 0.15;

	private double Cobc9JUnGag = 1.2;

	private double KFZc9DXkMDu = 3.0;

	private string Iddc9bOnNUs = "DEAD";

	private readonly List<FemModelIssue> oe5c9voN0oG = new List<FemModelIssue>();

	private bool vvxc9BNd7Pn;

	private string LWFc9GCHkbe = "";

	private FemModelIssue? ghNc9hfD7vW;

	[CompilerGenerated]
	private readonly ICommand sVwc9wK4lu0;

	[CompilerGenerated]
	private readonly ICommand Vl8c9QaSU1I;

	[CompilerGenerated]
	private readonly ICommand raIc96bDGVE;

	[CompilerGenerated]
	private readonly ICommand SBjc9r8BUuK;

	[CompilerGenerated]
	private readonly ICommand RHSc9XYhHX4;

	[CompilerGenerated]
	private readonly ICommand e6fc90JDMXL;

	private bool VKoc92YIPIY;

	[CompilerGenerated]
	private ICommand D2Hc9fHKeZq;

	private string kHWc9IeuZlc = "M3";

	private double Uigc9yUALnR = 0.55;

	private bool zKmc9SqNtAW = true;

	private string PMYc9WYIdVI = "Chưa có kết quả kiểm chứng";

	[CompilerGenerated]
	private readonly ObservableCollection<BeamMomentComparisonRow> tlKc98Al1oQ = new ObservableCollection<BeamMomentComparisonRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<AxialForceComparisonRow> KM7c95ht5oH = new ObservableCollection<AxialForceComparisonRow>();

	private bool Bn6c9uKPWBv;

	private bool JYWc91qquaK;

	private bool IiLc97Vj06Z;

	[CompilerGenerated]
	private readonly BulkObservableCollection<JointDisplacementRow> jRRc9OyL39W = new BulkObservableCollection<JointDisplacementRow>();

	private string fpGc9qfFaHg = "beams";

	[CompilerGenerated]
	private ICommand? sZ7c9gikKsj;

	[CompilerGenerated]
	private readonly BulkObservableCollection<BeamForceResultRow> SgRc9aPEvD8 = new BulkObservableCollection<BeamForceResultRow>();

	[CompilerGenerated]
	private readonly BulkObservableCollection<ColumnForceResultRow> e6pc9KV3fDB = new BulkObservableCollection<ColumnForceResultRow>();

	[CompilerGenerated]
	private readonly BulkObservableCollection<SlabForceResultRow> mpTc9EI5544 = new BulkObservableCollection<SlabForceResultRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> AsLc943ogDs = new ObservableCollection<string>();

	private string zjec9oLCqTU = "THIẾT KẾ CỐT THÉP TCVN 5574:2018";

	private string UvLc9kkGfcm = string.Empty;

	private double oHjc9AeXNvV;

	[CompilerGenerated]
	private readonly ICommand zKfc9Frryq9;

	[CompilerGenerated]
	private readonly ICommand sZvc9YeIXWR;

	[CompilerGenerated]
	private readonly ICommand Jrlc9daXOJG;

	[CompilerGenerated]
	private readonly ICommand kj6c9pMQNdU;

	[CompilerGenerated]
	private readonly ICommand k4kc9tQOgD4;

	[CompilerGenerated]
	private readonly ICommand NuSc9zu94Bl;

	[CompilerGenerated]
	private readonly ICommand oabcxVbd1MD;

	[CompilerGenerated]
	private readonly ICommand eaucxntuCid;

	[CompilerGenerated]
	private ICommand sd9cxsEsC8U;

	[CompilerGenerated]
	private readonly ICommand yXfcxH0UMxX;

	[CompilerGenerated]
	private readonly ICommand mskcxUZBcjS;

	[CompilerGenerated]
	private readonly ICommand bkgcxL5donG;

	[CompilerGenerated]
	private readonly ICommand JmXcxCR3c3w;

	[CompilerGenerated]
	private readonly double[] YsvcxiDOQ39 = new double[6] { 0.5, 0.8, 1.0, 1.2, 1.5, 2.0 };

	[CompilerGenerated]
	private readonly ObservableCollection<string> EqDcxeFQyfc = new ObservableCollection<string> { "Auto", "Gmsh" };

	[CompilerGenerated]
	private bool QhScxlwQotg = true;

	private bool F3QcxMnYr8M;

	private CancellationTokenSource? ltmcx9bcIJb;

	private bool ipkcxxSvfw8;

	[CompilerGenerated]
	private ICommand SULcxmAr1UO;

	[CompilerGenerated]
	private readonly ICommand lh4cxj8HwYN;

	private bool ldtcxNH6BKD = true;

	private string y91cxc7PWKw = "";

	[CompilerGenerated]
	private readonly ICommand xqkcxTrnDyG;

	[CompilerGenerated]
	private readonly ICommand qe8cx3leBNQ;

	[CompilerGenerated]
	private readonly ICommand cLbcxZhknqk;

	[CompilerGenerated]
	private readonly ICommand CT5cxPUeENs;

	[CompilerGenerated]
	private readonly ICommand UE7cxRo3oxF;

	[CompilerGenerated]
	private readonly ICommand XVYcxJZtfsN;

	[CompilerGenerated]
	private readonly ICommand mPbcxDbor42;

	[CompilerGenerated]
	private readonly ICommand CxocxbV4Myk;

	[CompilerGenerated]
	private readonly ICommand O6acxvXQNT1;

	[CompilerGenerated]
	private readonly ICommand XYMcxBpGY8N;

	[CompilerGenerated]
	private readonly ICommand JawcxG69m5Y;

	private string GJtcxhv7k1f = "Select Object";

	[CompilerGenerated]
	private ICommand K0wcxwROLyp;

	[CompilerGenerated]
	private ICommand XHFcxQMetDS;

	[CompilerGenerated]
	private ICommand aVmcx6j6lD0;

	[CompilerGenerated]
	private ICommand UbPcxrdIjWE;

	[CompilerGenerated]
	private readonly List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW> h66cxX6PmLG = new List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW>();

	[CompilerGenerated]
	private readonly ICommand I1Ecx0AYCXH;

	[CompilerGenerated]
	private readonly ICommand asKcx2DqeIY;

	[CompilerGenerated]
	private Action? d4Scxflm2iF;

	[CompilerGenerated]
	private Action? cCmcxInVGUK;

	private string NkpcxyH9uFR = "COMBINE";

	private int xEScxSYyluw = 1;

	private string dOacxWLqCup = "M3";

	private string mXIcx8CUQBc = "pl";

	private string FG6cx5ZwkYx = "frame";

	private string JZjcxuubXlS = "elements";

	private bool fYScx1R4uWP = true;

	[CompilerGenerated]
	private ICommand fYccx7QDUw3;

	[CompilerGenerated]
	private ICommand S7QcxOV5rqC;

	private int l7ocxq0nqTW;

	private string GyGcxgICA8i = "A";

	private bool n2scxaaGMaL;

	private double Uv8cxKQObEE = 1.0;

	private bool UkScxEsIsZ3 = true;

	private bool EeTcx4BCqk8 = true;

	private bool OtbcxoQxv8u = true;

	private bool B5QcxkUenVr = true;

	private bool eflcxA0Idx0 = true;

	[CompilerGenerated]
	private readonly BulkObservableCollection<HtBeam> cCVcxFR46Ek = new BulkObservableCollection<HtBeam>();

	[CompilerGenerated]
	private readonly BulkObservableCollection<HtColumn> TLAcxY7LLn3 = new BulkObservableCollection<HtColumn>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtLevel> R76cxdZLQEU = new ObservableCollection<HtLevel>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtLevel> VJtcxpLtf6F = new ObservableCollection<HtLevel>();

	private int L1tcxtW7hPZ = -1;

	private HtBeam? yiTcxzOangB;

	private HtColumn? JS0cmVKROx6;

	private HtSlab? CLHcmnJSP6J;

	private int FaTcms6mnof = 2;

	private string r86cmHYN07j = "plan";

	[CompilerGenerated]
	private readonly ObservableCollection<HtGridLine> zVycmUVGaak = new ObservableCollection<HtGridLine>();

	private HtGridLine? JyccmL3UGFG;

	private bool VYHcmCK6Ugs;

	private bool HbbcmisXhMW;

	private bool g7YcmeBFDNN;

	private bool elqcmlH7EQL = true;

	private bool o7vcmMK7g8U;

	private bool lWTcm9sVI78 = true;

	private bool lTCcmxSIH6T = true;

	private string JrUcmm56ekf = "GC";

	private double KL5cmjc0rDo = 0.2;

	private bool wsVcmNs3Cv5 = true;

	private int tUOcmcmCq0g;

	private bool xfecmTDtkrd = true;

	private string YxFcm3k55Zm = "BX";

	private string SwTcmZXrtYu = "BY";

	private int rPjcmPriQWR;

	private ColumnColorMode omrcmRUCJy0 = ColumnColorMode.FS;

	private bool aENcmJKK5Ca;

	private bool nZPcmD1OTLa = true;

	private bool WetcmbH4MYh = true;

	private bool VOvcmvTn9l1;

	private bool syHcmBL2xHZ = true;

	private double SFLcmGNnBHj = 0.4;

	private int AjhcmhZW01g = 1;

	private bool mxocmwbIJ2s;

	private int j1hcmQtUFji;

	private bool AdHcm6t9tTR = true;

	private bool E7McmrgYpP2 = true;

	private string CyLcmXFKf6D = "8.5";

	private bool nLxcm065EcK;

	private GridLength xcwcm2dHTVi = new GridLength(380.0, GridUnitType.Pixel);

	private double wFkcmfQmCbP = 380.0;

	private string HlLcmIa7CI4 = "sections";

	private string khfcmy5NiRg = "200";

	private string SJocmSTqp0a = "500";

	[CompilerGenerated]
	private readonly ObservableCollection<StorySummary> PfUcmWpCUaV = new ObservableCollection<StorySummary>();

	private ICommand? sGlcm8IfGG9;

	private bool PtJcm5n2Myw;

	[CompilerGenerated]
	private readonly ColumnRebarConfigViewModel fh0cmuhtIfA = new ColumnRebarConfigViewModel();

	private string xXdcm1PWDuy = "TẤT CẢ";

	[CompilerGenerated]
	private readonly ObservableCollection<string> jMucm7PyXHo = new ObservableCollection<string> { "Tất cả tầng" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> Ct2cmO0gYmQ = new ObservableCollection<string> { "TẤT CẢ", "DẦM KHUNG", "DẦM MÓNG" };

	private double nJfcmqntocp = 1.0;

	private string dGFcmgkNkJi = "ALL_ULS";

	private string iuTcmaN046S = "AUTO";

	[CompilerGenerated]
	private readonly ObservableCollection<int> bxpcmK2xrCr = new ObservableCollection<int> { 8, 10, 12, 14, 16 };

	[CompilerGenerated]
	private readonly ObservableCollection<int> FRscmEHTBu9 = new ObservableCollection<int> { 100, 120, 150, 180, 200 };

	private int q8xcm42Tuqg = 10;

	private int yyWcmoF8aR2 = 150;

	private int nj6cmk251BZ = 10;

	private int J4NcmArMGhA = 150;

	[CompilerGenerated]
	private readonly ICommand siWcmFDEnKx;

	[CompilerGenerated]
	private readonly ICommand NPRcmY1kocu;

	[CompilerGenerated]
	private readonly ICommand sj1cmdnerO8;

	[CompilerGenerated]
	private readonly ICommand BhDcmpwSonY;

	[CompilerGenerated]
	private readonly ICommand msdcmted1UV;

	[CompilerGenerated]
	private readonly ICommand kqBcmzKSOj7;

	[CompilerGenerated]
	private readonly ICommand YdlcjVtS1kR;

	[CompilerGenerated]
	private readonly ICommand yCjcjnrtOl5;

	[CompilerGenerated]
	private readonly ICommand GuQcjswWr9v;

	[CompilerGenerated]
	private readonly ICommand WOjcjHWowVF;

	[CompilerGenerated]
	private readonly ICommand eyTcjUfR3Q3;

	[CompilerGenerated]
	private readonly ICommand PCEcjLLdYVI;

	[CompilerGenerated]
	private readonly ICommand XJvcjCOH87F;

	[CompilerGenerated]
	private readonly ICommand xbMcjiCpZub;

	[CompilerGenerated]
	private readonly ICommand c6fcjeyjjZ6;

	[CompilerGenerated]
	private readonly ICommand eTFcjlyhySr;

	[CompilerGenerated]
	private readonly ICommand nEMcjMucMO8;

	[CompilerGenerated]
	private readonly ICommand BRMcj95GEIe;

	[CompilerGenerated]
	private readonly ICommand DjCcjxVDgHU;

	[CompilerGenerated]
	private readonly ICommand QsQcjmnqct8;

	[CompilerGenerated]
	private readonly ICommand sbdcjjhMvki;

	[CompilerGenerated]
	private readonly ICommand i8HcjNKiqg6;

	[CompilerGenerated]
	private readonly ICommand qOZcjcH17OM;

	[CompilerGenerated]
	private readonly ICommand TFmcjTSEBhm;

	[CompilerGenerated]
	private readonly ICommand Ku6cj3xcqtj;

	[CompilerGenerated]
	private readonly ICommand Sg2cjZI4MtC;

	[CompilerGenerated]
	private readonly ICommand PAucjPixFmm;

	[CompilerGenerated]
	private readonly ICommand bkicjRTbPsg;

	[CompilerGenerated]
	private readonly ICommand FL0cjJ2Z3gf;

	[CompilerGenerated]
	private readonly ICommand S5HcjDkK360;

	[CompilerGenerated]
	private readonly ICommand GB0cjbipctt;

	[CompilerGenerated]
	private readonly ICommand nMCcjv7ZCT1;

	[CompilerGenerated]
	private readonly ICommand MaycjBbN8WG;

	[CompilerGenerated]
	private readonly ICommand oTucjGimQGr;

	[CompilerGenerated]
	private readonly ICommand Yp1cjhh7UZa;

	[CompilerGenerated]
	private readonly ICommand qupcjwZlLv9;

	private string vNTcjQnOxPq = "select";

	private bool cJgcj62yk9M = true;

	private string M0Zcjr5HGnr = "ClickPoint";

	private string mUGcjX38TYx = "2Point";

	private int SVYcj0Ai6pu = 8;

	private string jArcj2Y43Uf = "2CornerRect";

	private int lfJcjfRp4Um = 16;

	private bool EJZcjIo59dd = true;

	private bool N8ZcjyB9Gr7 = true;

	private bool bYCcjSHDPM3 = true;

	private bool SBLcjWPZQpv;

	[CompilerGenerated]
	private readonly ObservableCollection<HtColumn> r4Qcj8Vuhlp = new ObservableCollection<HtColumn>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtBeam> cqjcj5ZIWGj = new ObservableCollection<HtBeam>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtSlab> FmXcjudgb5j = new ObservableCollection<HtSlab>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtNode> M6bcj1yFywR = new ObservableCollection<HtNode>();

	private double CLEcj7C0nv2;

	private bool yQpcjOU8EA9 = true;

	private bool lhHcjqTM2XE = true;

	private bool pUBcjgn6MoI = true;

	private bool rmWcjaAfGYp = true;

	private bool LQUcjKSwD0g = true;

	private bool nL3cjEHCQSA = true;

	private bool VUjcj4xtGDn;

	private bool Ra2cjoXQphF;

	private string NLdcjkrochB = "2Point";

	private double uCWcjAbaH3H = 1.0;

	private string YfZcjFoIlDk = "Continuous";

	private string iU9cjYjkPfx = "Both";

	[CompilerGenerated]
	private bool UDQcjdsqEQ2 = true;

	[CompilerGenerated]
	private bool PPDcjp0ABcX = true;

	private double AN1cjti9gCA;

	[CompilerGenerated]
	private readonly ObservableCollection<string> EB5cjzyKDEo = new ObservableCollection<string> { "Current Story", "Base to Top (All Stories)" };

	private string aQEcNV7GqZx = "Current Story";

	[CompilerGenerated]
	private string ckYcNnb1oRi = "CENTER";

	[CompilerGenerated]
	private readonly ObservableCollection<string> CsacNsegIMl = new ObservableCollection<string> { "100", "120", "150", "180", "200", "250" };

	private string XIJcNH1VqrJ = "120";

	[CompilerGenerated]
	private string PxmcNUncjJS = "Rigid (D1)";

	[CompilerGenerated]
	private string Kq0cNLvN9rh = "Polygon";

	private string p7NcNCnvPOD = "Floor Slab";

	private double zEkcNiVO1Gh = 800.0;

	private double LH3cNemjFjj = 800.0;

	private bool r66cNlFAFbc = true;

	[CompilerGenerated]
	private ICommand u7mcNMGPjJH;

	[CompilerGenerated]
	private ICommand Ii8cN9QGwTw;

	[CompilerGenerated]
	private ICommand iFycNxS6FSh;

	[CompilerGenerated]
	private ICommand CMmcNmuqKb4;

	[CompilerGenerated]
	private ICommand HrbcNjShGGL;

	[CompilerGenerated]
	private ICommand bZ0cNNSctlF;

	[CompilerGenerated]
	private ICommand xBmcNcTMM5X;

	[CompilerGenerated]
	private ICommand tX5cNT6eV7U;

	[CompilerGenerated]
	private ICommand sXRcN3aMTvp;

	[CompilerGenerated]
	private ICommand ewQcNZ8IsEY;

	[CompilerGenerated]
	private ICommand yy4cNPZxoML;

	[CompilerGenerated]
	private ICommand UXxcNRNjGVv;

	[CompilerGenerated]
	private ICommand dW1cNJ4rnUW;

	[CompilerGenerated]
	private ICommand F4BcNDt9kmO;

	[CompilerGenerated]
	private ICommand qgQcNbIBOhg;

	private double BdKcNvbeNFL = 1.0;

	[CompilerGenerated]
	private readonly ObservableCollection<HtSectionCatalogItem> N58cNBX8bNI = new ObservableCollection<HtSectionCatalogItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<HtSectionCatalogItem> Od5cNG6fQ4I = new ObservableCollection<HtSectionCatalogItem>();

	private string GMYcNhVbpbB = string.Empty;

	private string Oi3cNwYaGxC = string.Empty;

	private ICommand? lincNQFe2NS;

	private ICommand? u79cN61VF0W;

	private ICommand? Kx4cNrDZkJ8;

	[CompilerGenerated]
	private readonly ObservableCollection<string> MxecNXQdZto = new ObservableCollection<string>();

	private readonly List<string> IEXcN0k7eIu = new List<string>();

	private ICommand? Ni7cN2HlD7u;

	internal static object ExW56w6tiqZC2YT1UQDY;

	public static HTAnalysisViewModel? ActiveInstance
	{
		[CompilerGenerated]
		get
		{
			return zP9cHk6hG75;
		}
		[CompilerGenerated]
		set
		{
			zP9cHk6hG75 = value;
		}
	}

	public UIDocument? UIDoc
	{
		[CompilerGenerated]
		get
		{
			return a3HcHAbWB71;
		}
		[CompilerGenerated]
		set
		{
			a3HcHAbWB71 = value;
		}
	}

	public HtFemEngine Engine
	{
		[CompilerGenerated]
		get
		{
			return sQ4cHFCy9fw;
		}
	}

	public RevitFemModelReader ModelReader
	{
		[CompilerGenerated]
		get
		{
			return gZ4cHYyuvxs;
		}
	}

	public HtAnalysisHandler Handler
	{
		[CompilerGenerated]
		get
		{
			return fmIcHdgQP4m;
		}
	}

	public ExternalEvent ExtEvent
	{
		[CompilerGenerated]
		get
		{
			return KQrcHpLc5XL;
		}
	}

	public string DataSource
	{
		get
		{
			return YgncUVQCaGd;
		}
		set
		{
			if (YgncUVQCaGd != value)
			{
				YgncUVQCaGd = value;
				OnPropertyChanged("DataSource");
				OnPropertyChanged("IsEtabsSource");
				OnPropertyChanged("IsFemSource");
				if (HasValidResults)
				{
					RunAnalysis();
				}
				else
				{
					DCkcHtDjxdb?.Invoke();
				}
			}
		}
	}

	public bool IsFemSource => YgncUVQCaGd == "fem";

	public string ModelMode
	{
		get
		{
			return cM1cUnBUdZ9;
		}
		set
		{
			if (!(cM1cUnBUdZ9 != value))
			{
				return;
			}
			cM1cUnBUdZ9 = value;
			OnPropertyChanged("ModelMode");
			OnPropertyChanged("IsRevitModel");
			OnPropertyChanged("IsBenchmarkModel");
			if (cM1cUnBUdZ9 == "revit")
			{
				PfTNpfw5E8T();
			}
			else if (!(cM1cUnBUdZ9 == "custom"))
			{
				if (!(cM1cUnBUdZ9 == "blank"))
				{
					int num = ((cM1cUnBUdZ9 == "full" || cM1cUnBUdZ9 == "4story") ? 4 : ((!(cM1cUnBUdZ9 == "2story")) ? 1 : 2));
					Engine.WEvN5wLwsl7(num);
					AvailableStories.Clear();
					foreach (HtLevel item in Engine.Levels.OrderBy((HtLevel l) => l.Elevation))
					{
						AvailableStories.Add(item);
					}
					if (AvailableStories.Count > 0)
					{
						xEScxSYyluw = AvailableStories.FirstOrDefault((HtLevel l) => l.StoryIndex >= 1)?.StoryIndex ?? AvailableStories[0].StoryIndex;
						OnPropertyChanged("ActiveStory");
						OnPropertyChanged("ActiveStoryTitle");
					}
					AvailableGrids.Clear();
					foreach (HtGridLine grid in Engine.Grids)
					{
						AvailableGrids.Add(grid);
					}
					if (AvailableGrids.Count > 0)
					{
						SelectedElevationGrid = AvailableGrids[0];
					}
					HasValidResults = false;
					AccuracySummary = "Sẵn sàng phân tích FEM";
					StatusMessage = $"Đã nạp mô hình mẫu ({Engine.Beams.Count} dầm, {Engine.Columns.Count} cột, {num} tầng). Bấm 'Chạy Phân Tích' để giải FEM.";
					EyCNtCqNuDr();
				}
				else
				{
					FMQNFORegLw();
				}
			}
			else
			{
				lIoNFFFu6QE();
			}
		}
	}

	public string ThreeDWindowTitle
	{
		get
		{
			if (!HasValidResults)
			{
				return "3D STRUCTURAL MODEL (GEOMETRY - READY TO SOLVE)";
			}
			return "3D STRUCTURAL MODEL — " + DisplayModeTitle + " (FEM)";
		}
	}

	public bool IsCompareTableVisible
	{
		get
		{
			return dd4cUsuiNhM;
		}
		set
		{
			if (dd4cUsuiNhM != value)
			{
				dd4cUsuiNhM = value;
				OnPropertyChanged("IsCompareTableVisible");
			}
		}
	}

	public double DlgScale
	{
		get
		{
			return ofTcUHddoJH;
		}
		set
		{
			if (Math.Abs(ofTcUHddoJH - value) > 0.001)
			{
				ofTcUHddoJH = value;
				OnPropertyChanged("DlgScale");
				OnPropertyChanged("DlgScaleDisplay");
			}
		}
	}

	public bool DlgFill
	{
		get
		{
			return HW9cUUYn0PV;
		}
		set
		{
			if (HW9cUUYn0PV != value)
			{
				HW9cUUYn0PV = value;
				OnPropertyChanged("DlgFill");
			}
		}
	}

	public bool DlgValues
	{
		get
		{
			return qRNcUL84XqZ;
		}
		set
		{
			if (qRNcUL84XqZ != value)
			{
				qRNcUL84XqZ = value;
				OnPropertyChanged("DlgValues");
			}
		}
	}

	public bool DlgFilterSmallValues
	{
		get
		{
			return e1BcUCr61FI;
		}
		set
		{
			if (e1BcUCr61FI != value)
			{
				e1BcUCr61FI = value;
				OnPropertyChanged("DlgFilterSmallValues");
			}
		}
	}

	public double DlgMinThreshold
	{
		get
		{
			return bBdcUiA1YDw;
		}
		set
		{
			if (Math.Abs(bBdcUiA1YDw - value) > 0.001)
			{
				bBdcUiA1YDw = Math.Max(0.0, value);
				OnPropertyChanged("DlgMinThreshold");
			}
		}
	}

	public bool DlgDistinguishSigns
	{
		get
		{
			return uyZcUeHB5ae;
		}
		set
		{
			if (uyZcUeHB5ae != value)
			{
				uyZcUeHB5ae = value;
				OnPropertyChanged("DlgDistinguishSigns");
			}
		}
	}

	public string WindowLayout
	{
		get
		{
			return pumcUl8JSgp;
		}
		set
		{
			if (pumcUl8JSgp != value)
			{
				pumcUl8JSgp = value;
				OnPropertyChanged("WindowLayout");
				OnPropertyChanged("IsSplitLayout");
				OnPropertyChanged("Is3DOnlyLayout");
				OnPropertyChanged("IsPlanOnlyLayout");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool Is3DOnlyLayout => pumcUl8JSgp == "3d";

	public bool IsFilterSmallValues
	{
		get
		{
			return A8GcUMBUWeJ;
		}
		set
		{
			if (A8GcUMBUWeJ != value)
			{
				A8GcUMBUWeJ = value;
				OnPropertyChanged("IsFilterSmallValues");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsDistinguishSigns
	{
		get
		{
			return cOHcU9BG57m;
		}
		set
		{
			if (cOHcU9BG57m != value)
			{
				cOHcU9BG57m = value;
				OnPropertyChanged("IsDistinguishSigns");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string StatusMessage
	{
		get
		{
			return BNmcUxZFAKS;
		}
		set
		{
			if (BNmcUxZFAKS != value)
			{
				BNmcUxZFAKS = value;
				OnPropertyChanged("StatusMessage");
			}
		}
	}

	public bool IsModule1Geometry => FaTcms6mnof == 1;

	public bool IsModule2Properties => FaTcms6mnof == 2;

	public bool GroupByAngle
	{
		get
		{
			return QCbcUmhOeW3;
		}
		set
		{
			QCbcUmhOeW3 = value;
			OnPropertyChanged("GroupByAngle");
		}
	}

	public bool IsColGroupStackAndSec
	{
		get
		{
			return tUOcmcmCq0g == 0;
		}
		set
		{
			if (value)
			{
				ColumnGroupingMode = 0;
			}
		}
	}

	public bool IsColGroupStackFull
	{
		get
		{
			return tUOcmcmCq0g == 1;
		}
		set
		{
			if (value)
			{
				ColumnGroupingMode = 1;
			}
		}
	}

	public bool IsColGroupIndependent
	{
		get
		{
			return tUOcmcmCq0g == 2;
		}
		set
		{
			if (value)
			{
				ColumnGroupingMode = 2;
			}
		}
	}

	public string TextOffsetTop
	{
		get
		{
			return BorcUNtulpE;
		}
		set
		{
			if (BorcUNtulpE != value)
			{
				BorcUNtulpE = value;
				OnPropertyChanged("TextOffsetTop");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string TextOffsetBot
	{
		get
		{
			return pm8cUclCr0U;
		}
		set
		{
			if (pm8cUclCr0U != value)
			{
				pm8cUclCr0U = value;
				OnPropertyChanged("TextOffsetBot");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsSpreadsheetDetached
	{
		get
		{
			return aOQcUTneN7G;
		}
		set
		{
			if (aOQcUTneN7G != value)
			{
				aOQcUTneN7G = value;
				OnPropertyChanged("IsSpreadsheetDetached");
				OnPropertyChanged("IsSpreadsheetDockedVisible");
			}
		}
	}

	public bool IsSpreadsheetDockedVisible => !aOQcUTneN7G;

	public string ProjectTitle
	{
		get
		{
			UIDocument? uIDoc = UIDoc;
			object obj;
			if (uIDoc == null)
			{
				obj = null;
			}
			else
			{
				Document document = uIDoc.Document;
				if (document != null)
				{
					obj = document.Title;
					if (obj != null)
					{
						goto IL_002a;
					}
				}
				else
				{
					obj = null;
				}
			}
			obj = "ChungCu_ThapB_R2.rvt";
			goto IL_002a;
			IL_002a:
			return (string)obj;
		}
	}

	public ObservableCollection<string> AvailableFilterStatuses
	{
		[CompilerGenerated]
		get
		{
			return VnJcUZbIArh;
		}
	}

	public string CurrentLimitState
	{
		get
		{
			return u0ZcUPH6cyJ;
		}
		set
		{
			if (u0ZcUPH6cyJ != value)
			{
				u0ZcUPH6cyJ = value;
				OnPropertyChanged("CurrentLimitState");
				OnPropertyChanged("CurrentCombos");
				OnPropertyChanged("CurrentSelectedComboCount");
				OnPropertyChanged("CurrentTotalComboCount");
				OnPropertyChanged("IsUlsSelected");
				OnPropertyChanged("IsSlsSelected");
				OnPropertyChanged("IsColumnSls");
				OnPropertyChanged("CurrentSlsShortTermCombo");
				OnPropertyChanged("CurrentSlsLongTermCombo");
				OnPropertyChanged("CurrentSlsShortTermPurpose");
				OnPropertyChanged("CurrentSlsLongTermPurpose");
				OnPropertyChanged("AvailableCurrentSlsCombos");
			}
		}
	}

	public ICommand SwitchLimitStateCommand
	{
		[CompilerGenerated]
		get
		{
			return Vd2cURlJqvF;
		}
		[CompilerGenerated]
		set
		{
			Vd2cURlJqvF = value;
		}
	}

	public string CurrentSlsShortTermPurpose
	{
		get
		{
			string currentDesignElement = CurrentDesignElement;
			if (currentDesignElement != null)
			{
				switch (currentDesignElement.Length)
				{
				case 11:
					if (!(currentDesignElement == "COLUMN_WALL"))
					{
						break;
					}
					goto IL_0030;
				case 10:
				{
					char c = currentDesignElement[0];
					if (c == 'F')
					{
						if (!(currentDesignElement == "FOUNDATION"))
						{
							break;
						}
						goto IL_0016;
					}
					if (c == 'S' && currentDesignElement == "STRIP_SLAB")
					{
						return "Nứt ngắn hạn bản cánh móng & Ứng suất đáy móng Pmax ≤ 1.2 Rtc";
					}
					break;
				}
				case 4:
					if (currentDesignElement == "SLAB")
					{
						return "Nứt ngắn hạn sàn (acrc,short ≤ 0.40mm) & Võng đàn hồi tức thời";
					}
					break;
				case 15:
					if (currentDesignElement == "FOUNDATION_BEAM")
					{
						return "Nứt ngắn hạn dầm móng (acrc ≤ 0.40mm) & Phản lực đầu cọc Pmax";
					}
					break;
				case 6:
					if (!(currentDesignElement == "COLUMN"))
					{
						break;
					}
					goto IL_0030;
				case 8:
					{
						if (!(currentDesignElement == "PILE_CAP"))
						{
							break;
						}
						goto IL_0016;
					}
					IL_0030:
					return "Chuyển vị đỉnh nhà (Δ/H ≤ 1/500) & Chuyển vị lệch tầng (Δi/hi ≤ 1/350)";
					IL_0016:
					return "Tải trọng tức thời cọc Pmax ≤ 1.2 Rtc, Ứng suất đáy móng";
				}
			}
			return "Nứt ngắn hạn dầm (acrc,short ≤ 0.40mm) & Võng đàn hồi tức thời";
		}
	}

	public string CurrentSlsLongTermPurpose
	{
		get
		{
			string currentDesignElement = CurrentDesignElement;
			if (currentDesignElement != null)
			{
				switch (currentDesignElement.Length)
				{
				case 6:
					if (!(currentDesignElement == "COLUMN"))
					{
						break;
					}
					goto IL_0027;
				case 11:
					if (!(currentDesignElement == "COLUMN_WALL"))
					{
						break;
					}
					goto IL_0027;
				case 4:
					if (currentDesignElement == "SLAB")
					{
						return "Nứt dài hạn sàn (acrc,long ≤ 0.30mm) & Võng dài hạn từ biến (f ≤ L/200)";
					}
					break;
				case 8:
					if (!(currentDesignElement == "PILE_CAP"))
					{
						break;
					}
					goto IL_006b;
				case 15:
					if (currentDesignElement == "FOUNDATION_BEAM")
					{
						return "Nứt dài hạn dầm móng (acrc ≤ 0.30mm) & Võng dài hạn dầm móng";
					}
					break;
				case 10:
					{
						char c = currentDesignElement[0];
						if (c == 'F')
						{
							if (!(currentDesignElement == "FOUNDATION"))
							{
								break;
							}
							goto IL_006b;
						}
						if (c == 'S' && currentDesignElement == "STRIP_SLAB")
						{
							return "Nứt dài hạn bản cánh móng & Tính độ lún dài hạn S ≤ 8.0cm";
						}
						break;
					}
					IL_006b:
					return "Độ lún dài hạn đài móng (S ≤ 8.0cm) & Tải cọc trung bình Ptb ≤ Rtc";
					IL_0027:
					return "Lực nén dài hạn Ndh xác định hệ số uốn dọc η (φl = Ndh/N)";
				}
			}
			return "Nứt dài hạn dầm (acrc,long ≤ 0.30mm) & Võng dài hạn từ biến (f ≤ L/200)";
		}
	}

	public ICommand ToggleDataSourceCommand
	{
		[CompilerGenerated]
		get
		{
			return fu1cUJjbBBN;
		}
	}

	public ICommand ToggleCompareTableCommand
	{
		[CompilerGenerated]
		get
		{
			return FvtcUDR2uRw;
		}
	}

	public ICommand SetDataSourceCommand
	{
		[CompilerGenerated]
		get
		{
			return pA2cUbuBMFR;
		}
	}

	public ICommand Story3DUpCommand
	{
		[CompilerGenerated]
		get
		{
			return HfvcUvlcDlM;
		}
	}

	public ICommand Story3DDownCommand
	{
		[CompilerGenerated]
		get
		{
			return mcFcUBHL1oq;
		}
	}

	public string? AlignPickedEdge
	{
		[CompilerGenerated]
		get
		{
			return JXacUGrggCA;
		}
		[CompilerGenerated]
		set
		{
			JXacUGrggCA = value;
		}
	}

	public (double X1, double Y1, double X2, double Y2)? AlignPickedEdgeLine
	{
		[CompilerGenerated]
		get
		{
			return PqIcUhG0JDP;
		}
		[CompilerGenerated]
		set
		{
			PqIcUhG0JDP = value;
		}
	}

	public ICommand CheckModelCommand
	{
		[CompilerGenerated]
		get
		{
			return xEncUwKZ4Dp;
		}
	}

	public ICommand RunAndInspectCommand
	{
		[CompilerGenerated]
		get
		{
			return zv6cUQaDCDF;
		}
	}

	public ICommand OpenGroupingSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return tG2cU6cBOv5;
		}
	}

	public ICommand CreateBlankManualModelCommand
	{
		[CompilerGenerated]
		get
		{
			return w52cUrC0xaO;
		}
	}

	public ICommand OpenQuickModelGeneratorCommand
	{
		[CompilerGenerated]
		get
		{
			return dbWcUXF9qHD;
		}
	}

	public ICommand UndoCommand
	{
		[CompilerGenerated]
		get
		{
			return FI6cU0QYbpO;
		}
	}

	public ICommand RedoCommand
	{
		[CompilerGenerated]
		get
		{
			return WnFcU23BQgT;
		}
	}

	public ICommand UnlockModelCommand
	{
		[CompilerGenerated]
		get
		{
			return pQ0cUfo9BBG;
		}
	}

	public List<SlabDistributionModeOption> AvailableDistributionModes
	{
		[CompilerGenerated]
		get
		{
			return BOccUIxsVVn;
		}
	}

	public bool IsTributaryMode
	{
		get
		{
			return Engine.SlabDistributionMode == HtSlabDistributionMode.Tributary;
		}
		set
		{
			if (value)
			{
				SelectedDistributionMode = AvailableDistributionModes.FirstOrDefault((SlabDistributionModeOption m) => m.Mode == HtSlabDistributionMode.Tributary);
			}
			else
			{
				SelectedDistributionMode = AvailableDistributionModes.FirstOrDefault((SlabDistributionModeOption m) => m.Mode == HtSlabDistributionMode.FemShell);
			}
		}
	}

	public bool IsShellMode
	{
		get
		{
			return Engine.SlabDistributionMode == HtSlabDistributionMode.FemShell;
		}
		set
		{
			if (!value)
			{
				SelectedDistributionMode = AvailableDistributionModes.FirstOrDefault((SlabDistributionModeOption m) => m.Mode == HtSlabDistributionMode.Tributary);
			}
			else
			{
				SelectedDistributionMode = AvailableDistributionModes.FirstOrDefault((SlabDistributionModeOption m) => m.Mode == HtSlabDistributionMode.FemShell);
			}
		}
	}

	public bool IsSupportActive => vNTcjQnOxPq == "support";

	public bool IsReshapeActive => vNTcjQnOxPq == "reshape";

	public bool IsReleaseActive => vNTcjQnOxPq == "release";

	public bool IsBeam2PointMode => mUGcjX38TYx == "2Point";

	public bool IsSlab2CornerRectMode => jArcj2Y43Uf == "2CornerRect";

	public bool Is3DFreeSnapping
	{
		get
		{
			return dGtcUyIYoqT;
		}
		set
		{
			if (dGtcUyIYoqT != value)
			{
				dGtcUyIYoqT = value;
				OnPropertyChanged("Is3DFreeSnapping");
				OnPropertyChanged("IsPlanZOffsetEnabled");
			}
		}
	}

	public bool SupportUx
	{
		[CompilerGenerated]
		get
		{
			return LKCcUSNyCFT;
		}
		[CompilerGenerated]
		set
		{
			LKCcUSNyCFT = value;
		}
	}

	public bool SupportUy
	{
		[CompilerGenerated]
		get
		{
			return PKScUWOnH1T;
		}
		[CompilerGenerated]
		set
		{
			PKScUWOnH1T = value;
		}
	}

	public bool SupportUz
	{
		[CompilerGenerated]
		get
		{
			return RhMcU8bbE1k;
		}
		[CompilerGenerated]
		set
		{
			RhMcU8bbE1k = value;
		}
	}

	public bool SupportRx
	{
		[CompilerGenerated]
		get
		{
			return acmcU5Jdgve;
		}
		[CompilerGenerated]
		set
		{
			acmcU5Jdgve = value;
		}
	}

	public bool SupportRy
	{
		[CompilerGenerated]
		get
		{
			return dLjcUuWGSh0;
		}
		[CompilerGenerated]
		set
		{
			dLjcUuWGSh0 = value;
		}
	}

	public bool SupportRz
	{
		[CompilerGenerated]
		get
		{
			return T79cU1e4beQ;
		}
		[CompilerGenerated]
		set
		{
			T79cU1e4beQ = value;
		}
	}

	public bool CanUndo => GS7cU7I62sX.Count > 0;

	public bool CanRedo => nw5cUOL1gbA.Count > 0;

	public bool IsConcreteCategoryActive => SelectedModalMaterialKind == HtMaterialKind.Concrete;

	public bool IsSteelCategoryActive => SelectedModalMaterialKind == HtMaterialKind.Steel;

	public bool IsWidthBVisible
	{
		get
		{
			if (SelectedModalShapeType == HtSectionShapeType.ConcreteCircle)
			{
				return false;
			}
			return SelectedModalShapeType != HtSectionShapeType.SteelPipe;
		}
	}

	public bool IsDepthHVisible
	{
		get
		{
			if (SelectedModalShapeType == HtSectionShapeType.ConcreteCircle)
			{
				return false;
			}
			return SelectedModalShapeType != HtSectionShapeType.SteelPipe;
		}
	}

	public bool IsFlangeTfVisible
	{
		get
		{
			if (SelectedModalShapeType == HtSectionShapeType.SteelI || SelectedModalShapeType == HtSectionShapeType.SteelBox || SelectedModalShapeType == HtSectionShapeType.SteelChannel || SelectedModalShapeType == HtSectionShapeType.SteelTee || SelectedModalShapeType == HtSectionShapeType.SteelDoubleChannel || SelectedModalShapeType == HtSectionShapeType.ConcreteTee)
			{
				return true;
			}
			return SelectedModalShapeType == HtSectionShapeType.ConcreteI;
		}
	}

	public bool IsWebTwVisible
	{
		get
		{
			if (SelectedModalShapeType == HtSectionShapeType.SteelI || SelectedModalShapeType == HtSectionShapeType.SteelBox || SelectedModalShapeType == HtSectionShapeType.SteelChannel || SelectedModalShapeType == HtSectionShapeType.SteelTee || SelectedModalShapeType == HtSectionShapeType.SteelDoubleChannel || SelectedModalShapeType == HtSectionShapeType.ConcreteTee)
			{
				return true;
			}
			return SelectedModalShapeType == HtSectionShapeType.ConcreteI;
		}
	}

	public bool IsDiameterDVisible
	{
		get
		{
			if (SelectedModalShapeType == HtSectionShapeType.ConcreteCircle)
			{
				return true;
			}
			return SelectedModalShapeType == HtSectionShapeType.SteelPipe;
		}
	}

	public bool IsSeparationSVisible
	{
		get
		{
			if (SelectedModalShapeType == HtSectionShapeType.SteelDoubleAngle)
			{
				return true;
			}
			return SelectedModalShapeType == HtSectionShapeType.SteelDoubleChannel;
		}
	}

	public ICommand SetSupportPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return nNPcUq0WWqG;
		}
		[CompilerGenerated]
		private set
		{
			nNPcUq0WWqG = value;
		}
	}

	public ICommand OpenDetachedSpreadsheetCommand
	{
		[CompilerGenerated]
		get
		{
			return m1fcUgT7m54;
		}
		[CompilerGenerated]
		private set
		{
			m1fcUgT7m54 = value;
		}
	}

	public QuickModelSettings CurrentQuickModelParams
	{
		[CompilerGenerated]
		get
		{
			return jVTcUEOe4II;
		}
		[CompilerGenerated]
		set
		{
			jVTcUEOe4II = value;
		}
	}

	public bool IsModule8Foundation => FaTcms6mnof == 8;

	public bool IsModule9StripFooting => FaTcms6mnof == 9;

	public bool IsModule10SingleFooting => FaTcms6mnof == 10;

	public bool IsFoundationPileCapSectionVisible
	{
		get
		{
			if (!IsModule8Foundation)
			{
				return false;
			}
			return FoundationEngine.HasNoSelection;
		}
	}

	public bool IsFoundationStripConfigSectionVisible
	{
		get
		{
			if (!IsModule9StripFooting)
			{
				return false;
			}
			return !FoundationEngine.HasSelectedStripFooting;
		}
	}

	public bool IsFoundationStripSelectedVisible
	{
		get
		{
			if (IsModule9StripFooting)
			{
				return FoundationEngine.HasSelectedStripFooting;
			}
			return false;
		}
	}

	public bool IsFoundationSingleFootingSectionVisible
	{
		get
		{
			if (!IsModule10SingleFooting)
			{
				return false;
			}
			return !FoundationEngine.HasSelectedSingleFooting;
		}
	}

	public bool IsFoundationSingleFootingSelectedVisible
	{
		get
		{
			if (IsModule10SingleFooting)
			{
				return FoundationEngine.HasSelectedSingleFooting;
			}
			return false;
		}
	}

	public bool IsStripDirBothActive
	{
		get
		{
			FoundationWorkspace foundationEngine = FoundationEngine;
			object obj;
			if (foundationEngine == null)
			{
				obj = null;
			}
			else
			{
				obj = foundationEngine.StripDirectionMode;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "both";
			goto IL_001c;
			IL_001c:
			return (string?)obj == "both";
		}
	}

	public bool IsStripDirYActive
	{
		get
		{
			FoundationWorkspace foundationEngine = FoundationEngine;
			object obj;
			if (foundationEngine == null)
			{
				obj = null;
			}
			else
			{
				obj = foundationEngine.StripDirectionMode;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = "";
			goto IL_001b;
			IL_001b:
			return (string?)obj == "Y";
		}
	}

	public bool IsStripDirXActive
	{
		get
		{
			FoundationWorkspace foundationEngine = FoundationEngine;
			object obj;
			if (foundationEngine == null)
			{
				obj = null;
			}
			else
			{
				obj = foundationEngine.StripDirectionMode;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = "";
			goto IL_001b;
			IL_001b:
			return (string?)obj == "X";
		}
	}

	public bool IsStripOuterWingActive => FoundationEngine?.StripOuterWingMode ?? true;

	public bool IsStripBoundaryFlushActive => !(FoundationEngine?.StripOuterWingMode ?? true);

	public string FoundationWorkspaceSummary => $"Coc: {PileFoundationEngine.PileCaps.Count} dai | Bang: {StripFoundationEngine.StripFootings.Count} dai | Don: {SingleFootingEngine.SingleFootings.Count} mong | {FoundationEngine.SyncStatusDisplay}";

	public bool IsIncludeFoundationBeams
	{
		get
		{
			return siVcU4aq75F;
		}
		set
		{
			siVcU4aq75F = value;
			OnPropertyChanged("IsIncludeFoundationBeams");
		}
	}

	public string BeamGroupNameFoundation
	{
		get
		{
			return BAhcUoyoQF2;
		}
		set
		{
			BAhcUoyoQF2 = ((!string.IsNullOrWhiteSpace(value)) ? value.Trim() : "DM");
			OnPropertyChanged("BeamGroupNameFoundation");
		}
	}

	public bool IsShowDesignStrips
	{
		get
		{
			return LjUcUkOrMqy;
		}
		set
		{
			if (LjUcUkOrMqy != value)
			{
				LjUcUkOrMqy = value;
				OnPropertyChanged("IsShowDesignStrips");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowStripForces
	{
		get
		{
			return y8VcUAECx5a;
		}
		set
		{
			if (y8VcUAECx5a != value)
			{
				y8VcUAECx5a = value;
				OnPropertyChanged("IsShowStripForces");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string SelectedStripLayer
	{
		get
		{
			return QXhcUFSCo0S;
		}
		set
		{
			if (QXhcUFSCo0S != value)
			{
				QXhcUFSCo0S = value;
				OnPropertyChanged("SelectedStripLayer");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowStripName
	{
		get
		{
			return LoucUY17t5P;
		}
		set
		{
			if (LoucUY17t5P != value)
			{
				LoucUY17t5P = value;
				OnPropertyChanged("ShowStripName");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowStripPX
	{
		get
		{
			return aMpcUdjXXDf;
		}
		set
		{
			if (aMpcUdjXXDf != value)
			{
				aMpcUdjXXDf = value;
				OnPropertyChanged("ShowStripPX");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowStripPY
	{
		get
		{
			return SBvcUpJ2bny;
		}
		set
		{
			if (SBvcUpJ2bny != value)
			{
				SBvcUpJ2bny = value;
				OnPropertyChanged("ShowStripPY");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowStripTopRebar
	{
		get
		{
			return IlXcUtPADWH;
		}
		set
		{
			if (IlXcUtPADWH != value)
			{
				IlXcUtPADWH = value;
				OnPropertyChanged("ShowStripTopRebar");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowStripBotRebar
	{
		get
		{
			return Kq1cUzRxv3T;
		}
		set
		{
			if (Kq1cUzRxv3T != value)
			{
				Kq1cUzRxv3T = value;
				OnPropertyChanged("ShowStripBotRebar");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowStripAddRebar
	{
		get
		{
			return a4XcLVvnHdT;
		}
		set
		{
			if (a4XcLVvnHdT != value)
			{
				a4XcLVvnHdT = value;
				OnPropertyChanged("ShowStripAddRebar");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowStripFs
	{
		get
		{
			return itecLnuJQd3;
		}
		set
		{
			if (itecLnuJQd3 != value)
			{
				itecLnuJQd3 = value;
				OnPropertyChanged("ShowStripFs");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowStripCrack
	{
		get
		{
			return PJscLshGBOv;
		}
		set
		{
			if (PJscLshGBOv != value)
			{
				PJscLshGBOv = value;
				OnPropertyChanged("ShowStripCrack");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowStripAllStations
	{
		get
		{
			return J5KcLHxUGxw;
		}
		set
		{
			if (J5KcLHxUGxw != value)
			{
				J5KcLHxUGxw = value;
				OnPropertyChanged("ShowStripAllStations");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsDockTabFoundationActive => HlLcmIa7CI4 == "foundation";

	public string ActiveFoundationSubTab
	{
		get
		{
			return f5ecLU1OKOu;
		}
		set
		{
			if (f5ecLU1OKOu != value)
			{
				f5ecLU1OKOu = value;
				OnPropertyChanged("ActiveFoundationSubTab");
				OnPropertyChanged("IsFoundationSubTabCombosActive");
				OnPropertyChanged("IsFoundationSubTabReactionsActive");
				OnPropertyChanged("IsFoundationSubTabPileCapsActive");
				OnPropertyChanged("IsFoundationSubTabStripsActive");
				OnPropertyChanged("IsFoundationSubTabRebarActive");
				OnPropertyChanged("IsFoundationSubTabBeamForcesActive");
				OnPropertyChanged("IsFoundationSubTabSlabForcesActive");
				OnPropertyChanged("IsFoundationSubTabSingleFootingActive");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsFoundationSubTabCombosActive => f5ecLU1OKOu == "combos";

	public bool IsFoundationSubTabReactionsActive => f5ecLU1OKOu == "reactions";

	public bool IsFoundationSubTabPileCapsActive => f5ecLU1OKOu == "pilecaps";

	public bool IsFoundationSubTabStripsActive => f5ecLU1OKOu == "strips";

	public bool IsFoundationSubTabRebarActive => f5ecLU1OKOu == "rebar";

	public bool IsFoundationSubTabBeamForcesActive => f5ecLU1OKOu == "beamforces";

	public bool IsFoundationSubTabSlabForcesActive => f5ecLU1OKOu == "slabforces";

	public bool IsFoundationSubTabSingleFootingActive => f5ecLU1OKOu == "singlefooting";

	public BulkObservableCollection<BaseReactionRow> BaseReactions
	{
		[CompilerGenerated]
		get
		{
			return cRkcLLP18XB;
		}
	}

	public bool IsResultsSubTabReactionsActive => fpGc9qfFaHg == "reactions";

	public SlabDesignStrip? SelectedDesignStrip
	{
		get
		{
			return TjRcLChGi5D;
		}
		set
		{
			if (TjRcLChGi5D == value)
			{
				return;
			}
			TjRcLChGi5D = value;
			OnPropertyChanged("SelectedDesignStrip");
			if (value != null)
			{
				SlabStripDesignResult slabStripDesignResult = SlabRebarResults.FirstOrDefault((SlabStripDesignResult r) => r.StripName.Equals(value.Name, StringComparison.OrdinalIgnoreCase));
				if (slabStripDesignResult != null)
				{
					SelectedSlabRebarResult = slabStripDesignResult;
				}
			}
			DCkcHtDjxdb?.Invoke();
		}
	}

	public ObservableCollection<LoadComboItem> FoundationDesignCombos
	{
		[CompilerGenerated]
		get
		{
			return cUpcLigoZXV;
		}
	}

	public ObservableCollection<LoadComboItem> FoundationSlsCombos
	{
		[CompilerGenerated]
		get
		{
			return GAicLeS7WGv;
		}
	}

	public ObservableCollection<LoadComboItem> FoundationBeamDesignCombos
	{
		[CompilerGenerated]
		get
		{
			return qYNcLly0iLq;
		}
	}

	public ObservableCollection<LoadComboItem> FoundationBeamSlsCombos
	{
		[CompilerGenerated]
		get
		{
			return BjYcLMIxjhu;
		}
	}

	public ObservableCollection<LoadComboItem> StripSlabDesignCombos
	{
		[CompilerGenerated]
		get
		{
			return NTScL943mJ8;
		}
	}

	public ObservableCollection<LoadComboItem> StripSlabSlsCombos
	{
		[CompilerGenerated]
		get
		{
			return wbWcLxx8h4A;
		}
	}

	public ObservableCollection<LoadComboItem> PileCapDesignCombos
	{
		[CompilerGenerated]
		get
		{
			return uJxcLmai7UV;
		}
	}

	public ObservableCollection<LoadComboItem> PileCapSlsCombos
	{
		[CompilerGenerated]
		get
		{
			return MuAcLjk7l2g;
		}
	}

	public bool IsFoundationSelected
	{
		get
		{
			if (!(CurrentDesignElement == "FOUNDATION"))
			{
				return CurrentDesignElement == "PILE_CAP";
			}
			return true;
		}
	}

	public bool IsFoundationBeamSelected => CurrentDesignElement == "FOUNDATION_BEAM";

	public bool IsStripSlabSelected => CurrentDesignElement == "STRIP_SLAB";

	public bool IsPileCapSelected
	{
		get
		{
			if (!(CurrentDesignElement == "PILE_CAP"))
			{
				return CurrentDesignElement == "FOUNDATION";
			}
			return true;
		}
	}

	public string SelectedFoundationShortTermCombo
	{
		get
		{
			return tnxcLN4R1kF;
		}
		set
		{
			if (tnxcLN4R1kF != value)
			{
				tnxcLN4R1kF = value;
				OnPropertyChanged("SelectedFoundationShortTermCombo");
				OnPropertyChanged("CurrentSlsShortTermCombo");
			}
		}
	}

	public string SelectedFoundationLongTermCombo
	{
		get
		{
			return RoXcLcOanx5;
		}
		set
		{
			if (RoXcLcOanx5 != value)
			{
				RoXcLcOanx5 = value;
				OnPropertyChanged("SelectedFoundationLongTermCombo");
				OnPropertyChanged("CurrentSlsLongTermCombo");
			}
		}
	}

	public string SelectedFoundationBeamShortTermCombo
	{
		get
		{
			return OtMcLTCZL65;
		}
		set
		{
			if (OtMcLTCZL65 != value)
			{
				OtMcLTCZL65 = value;
				OnPropertyChanged("SelectedFoundationBeamShortTermCombo");
				OnPropertyChanged("CurrentSlsShortTermCombo");
			}
		}
	}

	public string SelectedFoundationBeamLongTermCombo
	{
		get
		{
			return jF6cL3rPAsK;
		}
		set
		{
			if (jF6cL3rPAsK != value)
			{
				jF6cL3rPAsK = value;
				OnPropertyChanged("SelectedFoundationBeamLongTermCombo");
				OnPropertyChanged("CurrentSlsLongTermCombo");
			}
		}
	}

	public string SelectedStripSlabShortTermCombo
	{
		get
		{
			return tWXcLZKP8cX;
		}
		set
		{
			if (tWXcLZKP8cX != value)
			{
				tWXcLZKP8cX = value;
				OnPropertyChanged("SelectedStripSlabShortTermCombo");
				OnPropertyChanged("CurrentSlsShortTermCombo");
			}
		}
	}

	public string SelectedStripSlabLongTermCombo
	{
		get
		{
			return eaVcLPbCLQo;
		}
		set
		{
			if (eaVcLPbCLQo != value)
			{
				eaVcLPbCLQo = value;
				OnPropertyChanged("SelectedStripSlabLongTermCombo");
				OnPropertyChanged("CurrentSlsLongTermCombo");
			}
		}
	}

	public FoundationWorkspace PileFoundationEngine
	{
		[CompilerGenerated]
		get
		{
			return sk8cLbZOktl;
		}
		[CompilerGenerated]
		private set
		{
			sk8cLbZOktl = value;
		}
	}

	public FoundationWorkspace StripFoundationEngine
	{
		[CompilerGenerated]
		get
		{
			return qULcLvL4bAF;
		}
		[CompilerGenerated]
		private set
		{
			qULcLvL4bAF = value;
		}
	}

	public FoundationWorkspace SingleFootingEngine
	{
		[CompilerGenerated]
		get
		{
			return okYcLBxHdH0;
		}
		[CompilerGenerated]
		private set
		{
			okYcLBxHdH0 = value;
		}
	}

	public IEnumerable<FoundationWorkspace> AllFoundationEngines => new FoundationWorkspace[3] { PileFoundationEngine, StripFoundationEngine, SingleFootingEngine };

	public int SelectedSystemModuleIndex
	{
		get
		{
			return ActiveModule;
		}
		set
		{
			ActiveModule = value;
		}
	}

	public FoundationWorkspace FoundationEngine
	{
		get
		{
			J4NNYHL9NTq();
			FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2 = FaTcms6mnof switch
			{
				10 => SingleFootingEngine, 
				9 => StripFoundationEngine, 
				8 => PileFoundationEngine, 
				_ => Ec9cLRT2M1M ?? PileFoundationEngine, 
			};
			if (FaTcms6mnof == 8 || FaTcms6mnof == 9 || FaTcms6mnof == 10)
			{
				Ec9cLRT2M1M = tJ0Ku2NvcgRpSI7lxVT2;
			}
			return tJ0Ku2NvcgRpSI7lxVT2;
		}
	}

	public ICommand RefreshFoundationReactionsCommand => SnncLDW3RRO ?? (SnncLDW3RRO = new RelayCommand((object object_3) =>
	{
		CWdNYlU1hYQ();
	}));

	public ICommand OpenFoundationSettingsDialogCommand
	{
		[CompilerGenerated]
		get
		{
			return o5qcLGC7h6Z;
		}
		[CompilerGenerated]
		private set
		{
			o5qcLGC7h6Z = value;
		}
	}

	public ICommand ImportBaseReactionsCommand
	{
		[CompilerGenerated]
		get
		{
			return vDGcLh81a4m;
		}
		[CompilerGenerated]
		private set
		{
			vDGcLh81a4m = value;
		}
	}

	public ICommand AutoLayoutPileCapsCommand
	{
		[CompilerGenerated]
		get
		{
			return AMFcLw66pub;
		}
		[CompilerGenerated]
		private set
		{
			AMFcLw66pub = value;
		}
	}

	public ICommand AutoLayoutStripFootingsCommand
	{
		[CompilerGenerated]
		get
		{
			return kJPcLQnAAFr;
		}
		[CompilerGenerated]
		private set
		{
			kJPcLQnAAFr = value;
		}
	}

	public ICommand StartDrawStripFootingCommand
	{
		[CompilerGenerated]
		get
		{
			return mkicL6ljnkM;
		}
		[CompilerGenerated]
		private set
		{
			mkicL6ljnkM = value;
		}
	}

	public ICommand AutoLayoutSingleFootingsCommand
	{
		[CompilerGenerated]
		get
		{
			return nQtcLrWLDN6;
		}
		[CompilerGenerated]
		private set
		{
			nQtcLrWLDN6 = value;
		}
	}

	public ICommand RunSingleFootingDesignCommand
	{
		[CompilerGenerated]
		get
		{
			return x43cLXELGa6;
		}
		[CompilerGenerated]
		private set
		{
			x43cLXELGa6 = value;
		}
	}

	public ICommand ClearSingleFootingsCommand
	{
		[CompilerGenerated]
		get
		{
			return M9JcL0F4bNr;
		}
		[CompilerGenerated]
		private set
		{
			M9JcL0F4bNr = value;
		}
	}

	public ICommand ApplyGlobalSingleFootingSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return fs3cL2n4YjF;
		}
		[CompilerGenerated]
		private set
		{
			fs3cL2n4YjF = value;
		}
	}

	public ICommand OpenSingleFootingAuditWindowCommand
	{
		[CompilerGenerated]
		get
		{
			return ME1cLf93xZ4;
		}
		[CompilerGenerated]
		private set
		{
			ME1cLf93xZ4 = value;
		}
	}

	public ICommand SetStripDirectionModeCommand
	{
		[CompilerGenerated]
		get
		{
			return arucLI2JYEu;
		}
		[CompilerGenerated]
		private set
		{
			arucLI2JYEu = value;
		}
	}

	public ICommand SetStripBoundaryModeCommand
	{
		[CompilerGenerated]
		get
		{
			return S9HcLy8fQAs;
		}
		[CompilerGenerated]
		private set
		{
			S9HcLy8fQAs = value;
		}
	}

	public ICommand RunStripFootingFemCommand
	{
		[CompilerGenerated]
		get
		{
			return n4UcLSea9Qq;
		}
		[CompilerGenerated]
		private set
		{
			n4UcLSea9Qq = value;
		}
	}

	public ICommand IterateStripFootingSettlementCommand
	{
		[CompilerGenerated]
		get
		{
			return V8EcLWCwEyZ;
		}
		[CompilerGenerated]
		private set
		{
			V8EcLWCwEyZ = value;
		}
	}

	public ICommand ApplyStripSettingsToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return gTjcL8XMeVI;
		}
		[CompilerGenerated]
		private set
		{
			gTjcL8XMeVI = value;
		}
	}

	public ICommand ToggleStripCentricCommand
	{
		[CompilerGenerated]
		get
		{
			return nfDcL5ObivN;
		}
		[CompilerGenerated]
		private set
		{
			nfDcL5ObivN = value;
		}
	}

	public ICommand ApplySelectedStripDimensionsCommand
	{
		[CompilerGenerated]
		get
		{
			return qVhcLuFHiI6;
		}
		[CompilerGenerated]
		private set
		{
			qVhcLuFHiI6 = value;
		}
	}

	public ICommand FlipSelectedStripWingsCommand
	{
		[CompilerGenerated]
		get
		{
			return SqncL1hLihE;
		}
		[CompilerGenerated]
		private set
		{
			SqncL1hLihE = value;
		}
	}

	public ICommand AutoLayoutTieBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return a0YcL7g6mo5;
		}
		[CompilerGenerated]
		private set
		{
			a0YcL7g6mo5 = value;
		}
	}

	public ICommand StartDrawTieBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return UWkcLOP0fyv;
		}
		[CompilerGenerated]
		private set
		{
			UWkcLOP0fyv = value;
		}
	}

	public ICommand ChangeCapPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return VJxcLqwXio8;
		}
		[CompilerGenerated]
		private set
		{
			VJxcLqwXio8 = value;
		}
	}

	public ICommand ChangeCapEccentricityCommand
	{
		[CompilerGenerated]
		get
		{
			return EApcLg29CdD;
		}
		[CompilerGenerated]
		private set
		{
			EApcLg29CdD = value;
		}
	}

	public ICommand FlipCapXCommand
	{
		[CompilerGenerated]
		get
		{
			return DLUcLaVL3Ey;
		}
		[CompilerGenerated]
		private set
		{
			DLUcLaVL3Ey = value;
		}
	}

	public ICommand FlipCapYCommand
	{
		[CompilerGenerated]
		get
		{
			return JQLcLKGektk;
		}
		[CompilerGenerated]
		private set
		{
			JQLcLKGektk = value;
		}
	}

	public ICommand RotateCapCommand
	{
		[CompilerGenerated]
		get
		{
			return e3scLEo0BHF;
		}
		[CompilerGenerated]
		private set
		{
			e3scLEo0BHF = value;
		}
	}

	public ICommand ChangeCapShapeTypeCommand
	{
		[CompilerGenerated]
		get
		{
			return wG2cL4yBawM;
		}
		[CompilerGenerated]
		private set
		{
			wG2cL4yBawM = value;
		}
	}

	public ICommand ClearFoundationSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return VLecLonsxbP;
		}
		[CompilerGenerated]
		private set
		{
			VLecLonsxbP = value;
		}
	}

	public ICommand ApplyGlobalFoundationSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return IrKcLktSMIv;
		}
		[CompilerGenerated]
		private set
		{
			IrKcLktSMIv = value;
		}
	}

	public ICommand DeleteSelectedFoundationElementCommand
	{
		[CompilerGenerated]
		get
		{
			return xXmcLAU0DtQ;
		}
		[CompilerGenerated]
		private set
		{
			xXmcLAU0DtQ = value;
		}
	}

	public ICommand RunFoundationFemCommand
	{
		[CompilerGenerated]
		get
		{
			return BtLcLFeXH4m;
		}
		[CompilerGenerated]
		private set
		{
			BtLcLFeXH4m = value;
		}
	}

	public ICommand PreviewFoundationMeshCommand
	{
		[CompilerGenerated]
		get
		{
			return xVPcLYtJiJQ;
		}
		[CompilerGenerated]
		private set
		{
			xVPcLYtJiJQ = value;
		}
	}

	public ICommand SyncFoundationSpringsTo3DModelCommand
	{
		[CompilerGenerated]
		get
		{
			return il0cLdykKuR;
		}
		[CompilerGenerated]
		private set
		{
			il0cLdykKuR = value;
		}
	}

	public ICommand SelectFoundationSubTabCommand
	{
		[CompilerGenerated]
		get
		{
			return w4GcLpOAIP0;
		}
		[CompilerGenerated]
		private set
		{
			w4GcLpOAIP0 = value;
		}
	}

	public ICommand SelectFoundationDisplayModeCommand
	{
		[CompilerGenerated]
		get
		{
			return wlgcLt5NA5F;
		}
		[CompilerGenerated]
		private set
		{
			wlgcLt5NA5F = value;
		}
	}

	public ICommand SelectAllFoundationCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return QgtcLzKnP4U;
		}
		[CompilerGenerated]
		private set
		{
			QgtcLzKnP4U = value;
		}
	}

	public ICommand DeselectAllFoundationCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return ddWcCVqXlXw;
		}
		[CompilerGenerated]
		private set
		{
			ddWcCVqXlXw = value;
		}
	}

	public ICommand SelectUlsFoundationCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return dTLcCn1NfKR;
		}
		[CompilerGenerated]
		private set
		{
			dTLcCn1NfKR = value;
		}
	}

	public ICommand SelectSlsFoundationCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return xSecCsrl47W;
		}
		[CompilerGenerated]
		private set
		{
			xSecCsrl47W = value;
		}
	}

	public ICommand SelectAllUlsFoundationCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return xIEcCHie7Dh;
		}
		[CompilerGenerated]
		private set
		{
			xIEcCHie7Dh = value;
		}
	}

	public ICommand DeselectAllUlsFoundationCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return cvdcCUy6UYH;
		}
		[CompilerGenerated]
		private set
		{
			cvdcCUy6UYH = value;
		}
	}

	public ICommand SelectAllSlsFoundationCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return b2VcCLIrrim;
		}
		[CompilerGenerated]
		private set
		{
			b2VcCLIrrim = value;
		}
	}

	public ICommand DeselectAllSlsFoundationCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return NIvcCCaPkke;
		}
		[CompilerGenerated]
		private set
		{
			NIvcCCaPkke = value;
		}
	}

	public ICommand RecalculateSelectedSingleFootingCommand
	{
		[CompilerGenerated]
		get
		{
			return nTOcCiIQbDQ;
		}
		[CompilerGenerated]
		private set
		{
			nTOcCiIQbDQ = value;
		}
	}

	public ICommand SelectAllBaseReactionsCommand
	{
		[CompilerGenerated]
		get
		{
			return O5pcCeNY3lc;
		}
		[CompilerGenerated]
		private set
		{
			O5pcCeNY3lc = value;
		}
	}

	public ICommand DeselectAllBaseReactionsCommand
	{
		[CompilerGenerated]
		get
		{
			return CqFcClBL5i7;
		}
		[CompilerGenerated]
		private set
		{
			CqFcClBL5i7 = value;
		}
	}

	public ICommand ToggleFoundationDisplayCommand
	{
		[CompilerGenerated]
		get
		{
			return jujcCMW3bL1;
		}
		[CompilerGenerated]
		private set
		{
			jujcCMW3bL1 = value;
		}
	}

	public ICommand ShowAllFoundationElementsCommand
	{
		[CompilerGenerated]
		get
		{
			return W6RcC99EoyR;
		}
		[CompilerGenerated]
		private set
		{
			W6RcC99EoyR = value;
		}
	}

	public ICommand HideAllFoundationElementsCommand
	{
		[CompilerGenerated]
		get
		{
			return hyecCxqWwuH;
		}
		[CompilerGenerated]
		private set
		{
			hyecCxqWwuH = value;
		}
	}

	public ICommand ResetFoundationMomentScaleCommand
	{
		[CompilerGenerated]
		get
		{
			return YeMcCmUxYCG;
		}
		[CompilerGenerated]
		private set
		{
			YeMcCmUxYCG = value;
		}
	}

	public ICommand ExportFoundationToSafeCommand
	{
		[CompilerGenerated]
		get
		{
			return tBTcCjUYJiK;
		}
		[CompilerGenerated]
		private set
		{
			tBTcCjUYJiK = value;
		}
	}

	public ICommand ClearAllFoundationOverlaysCommand
	{
		[CompilerGenerated]
		get
		{
			return MrtcCNdaEmT;
		}
		[CompilerGenerated]
		private set
		{
			MrtcCNdaEmT = value;
		}
	}

	public ICommand RefreshFoundationViewCommand
	{
		[CompilerGenerated]
		get
		{
			return eJWcCcmsDQ4;
		}
		[CompilerGenerated]
		private set
		{
			eJWcCcmsDQ4 = value;
		}
	}

	public bool IsDrawingTieBeam
	{
		get
		{
			return SlpcCT5wHVo;
		}
		set
		{
			if (SlpcCT5wHVo != value)
			{
				SlpcCT5wHVo = value;
				OnPropertyChanged("IsDrawingTieBeam");
			}
		}
	}

	public bool IsDrawingStripFooting
	{
		get
		{
			return IhwcC3Vyema;
		}
		set
		{
			if (IhwcC3Vyema != value)
			{
				IhwcC3Vyema = value;
				OnPropertyChanged("IsDrawingStripFooting");
			}
		}
	}

	public HtPileCapModel? FirstCapForTieBeam
	{
		get
		{
			return XpCcCZtmPJ7;
		}
		set
		{
			if (XpCcCZtmPJ7 != value)
			{
				XpCcCZtmPJ7 = value;
				OnPropertyChanged("FirstCapForTieBeam");
			}
		}
	}

	public string FoundationInspectorTab
	{
		get
		{
			return HkxcCP7nQtV;
		}
		set
		{
			if (HkxcCP7nQtV != value)
			{
				HkxcCP7nQtV = value;
				OnPropertyChanged("FoundationInspectorTab");
				OnPropertyChanged("IsFoundationInspectorTabDesign");
				OnPropertyChanged("IsFoundationInspectorTabDisplay");
				OnPropertyChanged("IsFoundationInspectorTabForces");
			}
		}
	}

	public bool IsFoundationInspectorTabDesign => HkxcCP7nQtV == "design";

	public bool IsFoundationInspectorTabDisplay => HkxcCP7nQtV == "display";

	public bool IsFoundationInspectorTabForces => HkxcCP7nQtV == "forces";

	public ICommand SelectFoundationInspectorTabCommand
	{
		[CompilerGenerated]
		get
		{
			return W7ScCRhwiC4;
		}
		[CompilerGenerated]
		private set
		{
			W7ScCRhwiC4 = value;
		}
	}

	public bool IsAligningCapEdge
	{
		get
		{
			return ju6cCJUHsD5;
		}
		set
		{
			if (ju6cCJUHsD5 != value)
			{
				ju6cCJUHsD5 = value;
				OnPropertyChanged("IsAligningCapEdge");
			}
		}
	}

	public int AlignCapEdgeStep
	{
		get
		{
			return m0kcCDXJKmP;
		}
		set
		{
			if (m0kcCDXJKmP != value)
			{
				m0kcCDXJKmP = value;
				OnPropertyChanged("AlignCapEdgeStep");
			}
		}
	}

	public HtPileCapModel? AlignSelectedCap
	{
		[CompilerGenerated]
		get
		{
			return faqcCbdYAVE;
		}
		[CompilerGenerated]
		set
		{
			faqcCbdYAVE = value;
		}
	}

	public ICommand StartAlignCapEdgeCommand
	{
		[CompilerGenerated]
		get
		{
			return iRxcCvqsaEi;
		}
		[CompilerGenerated]
		private set
		{
			iRxcCvqsaEi = value;
		}
	}

	public ICommand CancelAlignCapEdgeCommand
	{
		[CompilerGenerated]
		get
		{
			return v9rcCBuqwT9;
		}
		[CompilerGenerated]
		private set
		{
			v9rcCBuqwT9 = value;
		}
	}

	public ICommand AutoGenerateStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return KsqcCG3YOWy;
		}
	}

	public ICommand StartManualStripDrawCommand
	{
		[CompilerGenerated]
		get
		{
			return YTDcChqBpwV;
		}
	}

	public ICommand ClearDesignStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return c36cCwyTdaF;
		}
	}

	public ICommand ToggleShowDesignStripsCommand
	{
		[CompilerGenerated]
		get
		{
			return zwjcCQFXqB9;
		}
	}

	public ICommand ToggleShowStripForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return TLtcC64DdyF;
		}
	}

	public bool IsDrawStripActive
	{
		get
		{
			if (!(vNTcjQnOxPq == "drawStrip") && !(vNTcjQnOxPq == "drawStripFooting"))
			{
				return IhwcC3Vyema;
			}
			return true;
		}
	}

	public string StripLayer
	{
		[CompilerGenerated]
		get
		{
			return iDxcCrUUe6Q;
		}
		[CompilerGenerated]
		set
		{
			iDxcCrUUe6Q = value;
		}
	}

	public string StripType
	{
		[CompilerGenerated]
		get
		{
			return MVUcCXkchdL;
		}
		[CompilerGenerated]
		set
		{
			MVUcCXkchdL = value;
		}
	}

	public double StripWidthLeft
	{
		[CompilerGenerated]
		get
		{
			return WorcC0JqheC;
		}
		[CompilerGenerated]
		set
		{
			WorcC0JqheC = value;
		}
	}

	public double StripWidthRight
	{
		[CompilerGenerated]
		get
		{
			return Kp6cC2eyU86;
		}
		[CompilerGenerated]
		set
		{
			Kp6cC2eyU86 = value;
		}
	}

	public double SupportSpringKz
	{
		[CompilerGenerated]
		get
		{
			return cxEcCfBxqP0;
		}
		[CompilerGenerated]
		set
		{
			cxEcCfBxqP0 = value;
		}
	}

	public ICommand UpdateBaseReactionsKeepLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return LfEcCIXFoy5;
		}
		[CompilerGenerated]
		private set
		{
			LfEcCIXFoy5 = value;
		}
	}

	public double StairTotalReaction => Math.Round(StairEquivalentBeamLoad * zDTc9TMJu5c, 2);

	public ICommand PushBeamRebarToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return MgBcCSLZ4Ap;
		}
	}

	public ICommand PushColumnRebarToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return G9icCW9G6io;
		}
	}

	public ICommand PushAllRebarToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return GHhcC8M3fCk;
		}
	}

	public ICommand PushMappedRebarToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return jM3cC5Noo1j;
		}
	}

	public ICommand ResetBeamRebarLockCommand
	{
		[CompilerGenerated]
		get
		{
			return aPecCun8CoU;
		}
	}

	public bool IsColumnShowBothStations
	{
		get
		{
			return XGNcC18pq2e;
		}
		set
		{
			if (XGNcC18pq2e != value)
			{
				XGNcC18pq2e = value;
				OnPropertyChanged("IsColumnShowBothStations");
				OnPropertyChanged("ColumnStationModeDisplay");
				zoMNYY5jEf2();
			}
		}
	}

	public string ColumnStationModeDisplay
	{
		get
		{
			if (!IsColumnShowBothStations)
			{
				return "Gộp cột-tầng";
			}
			return "Đủ 2 đầu";
		}
	}

	public ICommand ToggleColumnStationModeCommand => X83cC7ciwpy ?? (X83cC7ciwpy = new RelayCommand((object object_3) =>
	{
		IsColumnShowBothStations = !IsColumnShowBothStations;
	}));

	public ICommand UnlockAllColumnsRebarCommand => ghFcCObBEhf ?? (ghFcCObBEhf = new RelayCommand((object object_3) =>
	{
		NTBNYpWn6SB();
	}));

	public ICommand ApplyStandardDesignCombosCommand => MSIcCqEg7rP ?? (MSIcCqEg7rP = new RelayCommand((object object_3) =>
	{
		QKhNYXlNFYa();
	}));

	public bool IsInspectorTabRebarActive => JZjcxuubXlS == "rebar";

	public ObservableCollection<HtMaterialDefinition> RebarMaterials
	{
		[CompilerGenerated]
		get
		{
			return zuwcCEgjMph;
		}
	}

	public HtMaterialDefinition? SelectedRebarMaterial
	{
		get
		{
			return mu6cC4Etiwm;
		}
		set
		{
			if (mu6cC4Etiwm != value)
			{
				mu6cC4Etiwm = value;
				OnPropertyChanged("SelectedRebarMaterial");
				LN4NdSqkkwx();
			}
		}
	}

	public Action<object>? RequestScrollRebarItem
	{
		[CompilerGenerated]
		get
		{
			return wekcCou6bdY;
		}
		[CompilerGenerated]
		set
		{
			wekcCou6bdY = value;
		}
	}

	public DesignSummaryRow? SelectedRebarDemand
	{
		get
		{
			return K7xcCk2P16o;
		}
		set
		{
			if (K7xcCk2P16o == value)
			{
				return;
			}
			K7xcCk2P16o = value;
			OnPropertyChanged("SelectedRebarDemand");
			if (value == null)
			{
				return;
			}
			if (!(value.ElementType == "COLUMN"))
			{
				HtBeam htBeam = Engine.Beams.FirstOrDefault((HtBeam b) => b.Name == value.ElementName && b.Story == value.Story);
				if (htBeam != null && htBeam != yiTcxzOangB)
				{
					yiTcxzOangB = htBeam;
					JS0cmVKROx6 = null;
					CLHcmnJSP6J = null;
					OnPropertyChanged("SelectedBeam");
					OnPropertyChanged("SelectedColumn");
					OnPropertyChanged("SelectedSlab");
					LPHNp4Sdfqc();
					DCkcHtDjxdb?.Invoke();
				}
			}
			else
			{
				HtColumn htColumn = Engine.Columns.FirstOrDefault((HtColumn c) => c.Name == value.ElementName && c.Story == value.Story);
				if (htColumn != null && htColumn != JS0cmVKROx6)
				{
					JS0cmVKROx6 = htColumn;
					yiTcxzOangB = null;
					CLHcmnJSP6J = null;
					OnPropertyChanged("SelectedColumn");
					OnPropertyChanged("SelectedBeam");
					OnPropertyChanged("SelectedSlab");
					LPHNp4Sdfqc();
					DCkcHtDjxdb?.Invoke();
				}
			}
		}
	}

	public bool IsModule6Rebar => FaTcms6mnof == 6;

	public bool IsBeamGroupChain
	{
		get
		{
			return rPjcmPriQWR == 0;
		}
		set
		{
			if (value)
			{
				BeamGroupingMode = 0;
			}
		}
	}

	public bool IsShowColumnRebar
	{
		get
		{
			return uDncCAkbIup;
		}
		set
		{
			uDncCAkbIup = value;
			OnPropertyChanged("IsShowColumnRebar");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsShowColumnAs
	{
		get
		{
			return V2FcCFmm7Xm;
		}
		set
		{
			V2FcCFmm7Xm = value;
			OnPropertyChanged("IsShowColumnAs");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsShowColumnFs
	{
		get
		{
			return zdocCY6Jr5k;
		}
		set
		{
			zdocCY6Jr5k = value;
			if (!value || omrcmRUCJy0 == ColumnColorMode.FS)
			{
				if (!value && omrcmRUCJy0 == ColumnColorMode.FS)
				{
					omrcmRUCJy0 = ColumnColorMode.Default;
					OnPropertyChanged("SelectedColumnColorMode");
					OnPropertyChanged("SelectedColumnColorModeIndex");
				}
			}
			else
			{
				omrcmRUCJy0 = ColumnColorMode.FS;
				OnPropertyChanged("SelectedColumnColorMode");
				OnPropertyChanged("SelectedColumnColorModeIndex");
			}
			OnPropertyChanged("IsShowColumnFs");
			if (value && HasValidResults && Engine.Columns.Any((HtColumn c) => !c.IsDesigned))
			{
				try
				{
					bV2NYzNihGQ(bool_110: false);
				}
				catch
				{
				}
			}
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool ShowColLabelRebar
	{
		get
		{
			return VhhcCdgE8pF;
		}
		set
		{
			if (VhhcCdgE8pF != value)
			{
				VhhcCdgE8pF = value;
				OnPropertyChanged("ShowColLabelRebar");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowBeamRebar
	{
		get
		{
			return D8XcCp57l2a;
		}
		set
		{
			D8XcCp57l2a = value;
			OnPropertyChanged("IsShowBeamRebar");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsDisplayTabRebar => IsInspectorTabRebarActive;

	public bool ShowTopRebar
	{
		get
		{
			return p77cCtqRfq1;
		}
		set
		{
			if (p77cCtqRfq1 != value)
			{
				p77cCtqRfq1 = value;
				OnPropertyChanged("ShowTopRebar");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowBotRebar
	{
		get
		{
			return BrtcCzbiXro;
		}
		set
		{
			if (BrtcCzbiXro != value)
			{
				BrtcCzbiXro = value;
				OnPropertyChanged("ShowBotRebar");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowStirrup
	{
		get
		{
			return ICSciVTaH8y;
		}
		set
		{
			if (ICSciVTaH8y != value)
			{
				ICSciVTaH8y = value;
				OnPropertyChanged("ShowStirrup");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowTopRebar => ShowTopRebar;

	public bool IsShowBotRebar => ShowBotRebar;

	public bool IsShowStirrup => ShowStirrup;

	public bool ShowRebarArea
	{
		get
		{
			return aM9cinZM9iH;
		}
		set
		{
			if (aM9cinZM9iH != value)
			{
				aM9cinZM9iH = value;
				OnPropertyChanged("ShowRebarArea");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsDockTabRebarActive
	{
		get
		{
			if (HlLcmIa7CI4 == "rebar" || HlLcmIa7CI4 == "rebar_design" || HlLcmIa7CI4 == "beam_rebar" || HlLcmIa7CI4 == "column_rebar")
			{
				return true;
			}
			return HlLcmIa7CI4 == "slab_rebar";
		}
	}

	public bool IsDockTabBeamRebarActive
	{
		get
		{
			if (!(HlLcmIa7CI4 == "beam_rebar"))
			{
				if (HlLcmIa7CI4 == "rebar")
				{
					return IsRebarSubTabBeamActive;
				}
				return false;
			}
			return true;
		}
	}

	public bool IsDockTabColumnRebarActive
	{
		get
		{
			if (HlLcmIa7CI4 == "column_rebar")
			{
				return true;
			}
			if (HlLcmIa7CI4 == "rebar")
			{
				return IsRebarSubTabColumnActive;
			}
			return false;
		}
	}

	public bool IsDockTabSlabRebarActive
	{
		get
		{
			if (!(HlLcmIa7CI4 == "slab_rebar"))
			{
				if (!(HlLcmIa7CI4 == "rebar"))
				{
					return false;
				}
				return IsRebarSubTabSlabActive;
			}
			return true;
		}
	}

	public string ActiveRebarSubTab
	{
		get
		{
			return lWtcisX8PPA;
		}
		set
		{
			if (lWtcisX8PPA != value)
			{
				lWtcisX8PPA = value;
				OnPropertyChanged("ActiveRebarSubTab");
				OnPropertyChanged("IsRebarSubTabBeamActive");
				OnPropertyChanged("IsRebarSubTabColumnActive");
				OnPropertyChanged("IsRebarSubTabSlabActive");
				OnPropertyChanged("IsRebarSubTabMappingActive");
				OnPropertyChanged("IsDockTabBeamRebarActive");
				OnPropertyChanged("IsDockTabColumnRebarActive");
				OnPropertyChanged("IsDockTabSlabRebarActive");
				OnPropertyChanged("IsRebarFilterBarActive");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsRebarSubTabBeamActive => lWtcisX8PPA == "beam";

	public bool IsRebarSubTabColumnActive => lWtcisX8PPA == "column";

	public bool IsRebarSubTabSlabActive => lWtcisX8PPA == "slab";

	public bool IsRebarSubTabMappingActive => lWtcisX8PPA == "mapping";

	public bool IsRebarFilterBarActive => lWtcisX8PPA != "mapping";

	public string SelectedElementRebarCardTitle
	{
		get
		{
			if (JS0cmVKROx6 != null || SelectedColumns.Count > 0)
			{
				return "Cốt Thép Cột (TCVN 5574)";
			}
			if (yiTcxzOangB != null || SelectedBeams.Count > 0)
			{
				return "Cốt Thép Dầm (TCVN 5574)";
			}
			if (CLHcmnJSP6J != null || SelectedSlabs.Count > 0)
			{
				return "Cốt Thép Sàn (TCVN 5574)";
			}
			return "Cốt Thép Yêu Cầu";
		}
	}

	public string SelectedElementAsSuppLabel
	{
		get
		{
			if (JS0cmVKROx6 == null && SelectedColumns.Count <= 0)
			{
				if (CLHcmnJSP6J != null || SelectedSlabs.Count > 0)
				{
					return "As_gối max (cm²/m):";
				}
				return "As_gối max:";
			}
			return "Ast tổng (cm²):";
		}
	}

	public string SelectedElementAsMidLabel
	{
		get
		{
			if (JS0cmVKROx6 != null || SelectedColumns.Count > 0)
			{
				return "Hàm lượng μ (%):";
			}
			if (CLHcmnJSP6J != null || SelectedSlabs.Count > 0)
			{
				return "As_nhịp (cm²/m):";
			}
			return "As_nhịp:";
		}
	}

	public string SelectedElementStirrupLabel
	{
		get
		{
			if (JS0cmVKROx6 != null || SelectedColumns.Count > 0)
			{
				return "Đai cột:";
			}
			if (CLHcmnJSP6J != null || SelectedSlabs.Count > 0)
			{
				return "Thép cấu tạo:";
			}
			return "Đai Asw:";
		}
	}

	public string SelectedElementAsSupp
	{
		get
		{
			if (HasValidResults)
			{
				if (yiTcxzOangB != null)
				{
					if (string.IsNullOrEmpty(yiTcxzOangB.RebarTopLeft))
					{
						double momentM = Math.Max(Math.Abs(yiTcxzOangB.Mleft), Math.Abs(yiTcxzOangB.Mright));
						LCBNY5El4n7(out var concreteGrade_, out var rebarGrade_);
						BeamFlexureResult beamFlexureResult2 = BeamFlexureCalculator.Calculate(new BeamDesignInput
						{
							Width = Math.Max(100.0, yiTcxzOangB.Width * 1000.0),
							Height = Math.Max(150.0, yiTcxzOangB.Height * 1000.0),
							Cover = 35.0,
							MomentM = momentM,
							ConcreteGrade = concreteGrade_,
							LongitudinalRebarGrade = rebarGrade_,
							UseAhLimit = BeamUseAhLimit,
							AhLimit = BeamAhLimit
						});
						return $"{beamFlexureResult2.AsRequired:F2} cm²";
					}
					double value = Math.Max(yiTcxzOangB.AsReqLeft, yiTcxzOangB.AsReqRight);
					return $"{value:F2} cm² ({yiTcxzOangB.RebarTopLeft})";
				}
				if (JS0cmVKROx6 != null)
				{
					return $"{JS0cmVKROx6.RebarDisplay} ({JS0cmVKROx6.AstTotalCm2:F2} cm²)";
				}
				if (CLHcmnJSP6J != null)
				{
					List<HtShellQuad> list = hdpNpELqZsZ(CLHcmnJSP6J);
					double num = ((list.Count > 0) ? list.Max((HtShellQuad q) => Math.Abs(q.Myy)) : 0.0);
					double num2 = Math.Max(CLHcmnJSP6J.Thickness - 0.025, 0.05);
					double value2 = Math.Max(num * 10000.0 / (0.9 * num2 * 350000.0), 0.001 * num2 * 10000.0);
					return $"{value2:F2} cm²/m";
				}
				return "0.00 cm²";
			}
			return "--";
		}
	}

	public string SelectedElementAsMid
	{
		get
		{
			if (!HasValidResults)
			{
				return "--";
			}
			if (yiTcxzOangB == null)
			{
				if (JS0cmVKROx6 == null)
				{
					if (CLHcmnJSP6J == null)
					{
						return "0.00 cm²";
					}
					List<HtShellQuad> list = hdpNpELqZsZ(CLHcmnJSP6J);
					double num = ((list.Count <= 0) ? 0.0 : list.Max((HtShellQuad q) => Math.Max(q.Mxx, 0.0)));
					double num2 = Math.Max(CLHcmnJSP6J.Thickness - 0.025, 0.05);
					double value = Math.Max(num * 10000.0 / (0.9 * num2 * 350000.0), 0.001 * num2 * 10000.0);
					return $"{value:F2} cm²/m";
				}
				return $"μ = {JS0cmVKROx6.SteelRatio:F2}%";
			}
			if (string.IsNullOrEmpty(yiTcxzOangB.RebarBottomMid))
			{
				double momentM = Math.Max(yiTcxzOangB.Mmid, 0.0);
				LCBNY5El4n7(out var concreteGrade_, out var rebarGrade_);
				BeamFlexureResult beamFlexureResult2 = BeamFlexureCalculator.Calculate(new BeamDesignInput
				{
					Width = Math.Max(100.0, yiTcxzOangB.Width * 1000.0),
					Height = Math.Max(150.0, yiTcxzOangB.Height * 1000.0),
					Cover = 35.0,
					MomentM = momentM,
					ConcreteGrade = concreteGrade_,
					LongitudinalRebarGrade = rebarGrade_,
					UseAhLimit = BeamUseAhLimit,
					AhLimit = BeamAhLimit
				});
				return $"{beamFlexureResult2.AsRequired:F2} cm²";
			}
			return $"{yiTcxzOangB.AsReqMid:F2} cm² ({yiTcxzOangB.RebarBottomMid})";
		}
	}

	public string SelectedElementStirrup
	{
		get
		{
			if (!HasValidResults)
			{
				return "--";
			}
			if (yiTcxzOangB == null)
			{
				if (JS0cmVKROx6 != null)
				{
					return "φ8 a100/150";
				}
				if (CLHcmnJSP6J != null)
				{
					return "φ8 a150/200 (2 lớp)";
				}
				return "φ8 a150";
			}
			if (!string.IsNullOrEmpty(yiTcxzOangB.RebarStirrup))
			{
				return yiTcxzOangB.RebarStirrup;
			}
			if (!(Math.Max(Math.Abs(yiTcxzOangB.Vleft), Math.Abs(yiTcxzOangB.Vright)) > 50.0))
			{
				return "φ8 a150/200";
			}
			return "φ8 a100/150";
		}
	}

	public ObservableCollection<DesignSummaryRow> RebarDemands
	{
		[CompilerGenerated]
		get
		{
			return BKpciHV0L4n;
		}
	}

	public ObservableCollection<BeamDesignRow> BeamRebarResults
	{
		[CompilerGenerated]
		get
		{
			return UvuciUTJwhw;
		}
	}

	public ObservableCollection<ColumnDesignRow> ColumnRebarResults
	{
		[CompilerGenerated]
		get
		{
			return k8AciLx2fVf;
		}
	}

	public ObservableCollection<SlabStripDesignResult> SlabRebarResults
	{
		[CompilerGenerated]
		get
		{
			return Pd2ciCWpQtT;
		}
	}

	public ObservableCollection<BeamSpanMatchRow> BeamSpanMappingResults
	{
		[CompilerGenerated]
		get
		{
			return kESciiIDyQE;
		}
	}

	public ObservableCollection<BeamChainMatchRow> BeamChainMappingGroups
	{
		[CompilerGenerated]
		get
		{
			return Kclcie2B9HK;
		}
	}

	public BeamChainMatchRow? SelectedBeamChainMappingGroup
	{
		get
		{
			return aNUcilYxnQV;
		}
		set
		{
			if (aNUcilYxnQV == value)
			{
				return;
			}
			aNUcilYxnQV = value;
			OnPropertyChanged("SelectedBeamChainMappingGroup");
			SelectedChainNodes.Clear();
			SelectedChainSpans.Clear();
			if (value != null)
			{
				foreach (BeamSupportNode node in value.Nodes)
				{
					SelectedChainNodes.Add(node);
				}
				foreach (BeamSpanMatchRow span in value.Spans)
				{
					SelectedChainSpans.Add(span);
				}
				if (value.Spans.Count > 0)
				{
					SelectedBeamSpanMappingResult = value.Spans[0];
				}
			}
			DCkcHtDjxdb?.Invoke();
		}
	}

	public ObservableCollection<BeamSupportNode> SelectedChainNodes
	{
		[CompilerGenerated]
		get
		{
			return MOOciM9GiRo;
		}
	}

	public ObservableCollection<BeamSpanMatchRow> SelectedChainSpans
	{
		[CompilerGenerated]
		get
		{
			return xGZci9YLPrQ;
		}
	}

	public string MappingDetailTab
	{
		get
		{
			return uFncixtyVUA;
		}
		set
		{
			if (uFncixtyVUA != value)
			{
				uFncixtyVUA = value;
				OnPropertyChanged("MappingDetailTab");
				OnPropertyChanged("IsMappingDetailNodesActive");
				OnPropertyChanged("IsMappingDetailSpansActive");
			}
		}
	}

	public bool IsMappingDetailNodesActive => MappingDetailTab == "nodes";

	public bool IsMappingDetailSpansActive => MappingDetailTab == "spans";

	public ICommand SelectMappingDetailTabCommand => DbKcimaRxVp ?? (DbKcimaRxVp = new RelayCommand((object object_3) =>
	{
		if (object_3 is string text && !string.IsNullOrEmpty(text))
		{
			MappingDetailTab = text;
		}
	}));

	public ICommand ResetChainTopologyCommand => PT7cijO7H2a ?? (PT7cijO7H2a = new RelayCommand((object object_3) =>
	{
		Ef5NdedNF39();
	}));

	public ICommand SyncTopologyAndPushRebarCommand => PmdciN5sR8M ?? (PmdciN5sR8M = new RelayCommand((object object_3) =>
	{
		NONNdMXFJj9();
	}));

	public ICollectionView BeamSpanMappingView
	{
		get
		{
			if (O6bcicLNiOy == null)
			{
				O6bcicLNiOy = CollectionViewSource.GetDefaultView(BeamSpanMappingResults);
				O6bcicLNiOy.GroupDescriptions.Clear();
				O6bcicLNiOy.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription("ChainName"));
			}
			return O6bcicLNiOy;
		}
	}

	public BeamDesignRow? SelectedBeamRebarResult
	{
		get
		{
			return v9LciTXrTOB;
		}
		set
		{
			if (v9LciTXrTOB != value)
			{
				v9LciTXrTOB = value;
				OnPropertyChanged("SelectedBeamRebarResult");
				if (value != null && value.Checklist.Count == 0)
				{
					LCBNY5El4n7(out var concreteGrade_, out var rebarGrade_);
					ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
					RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
					BeamStrengthChecker.gf0NK26ET7T(value, concrete.Rb, b05F6bjIu0jYBC0XB7u3.Rs, concrete.Rbt);
				}
			}
		}
	}

	public ColumnDesignRow? SelectedColumnRebarResult
	{
		get
		{
			return qYdci33hT7T;
		}
		set
		{
			if (qYdci33hT7T != value)
			{
				qYdci33hT7T = value;
				OnPropertyChanged("SelectedColumnRebarResult");
				if (value != null && value.Checklist.Count == 0)
				{
					h9bNYu7vebv(out var concreteGrade_, out var rebarGrade_);
					ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
					RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
					ColumnCheckReportBuilder.M4kNK5HU9dm(value, null, concrete.Rb, b05F6bjIu0jYBC0XB7u3.Rs, concrete.Rbt);
				}
			}
		}
	}

	public SlabStripDesignResult? SelectedSlabRebarResult
	{
		get
		{
			return eH9ciZoKAot;
		}
		set
		{
			if (eH9ciZoKAot != value)
			{
				eH9ciZoKAot = value;
				OnPropertyChanged("SelectedSlabRebarResult");
				if (value != null && value.Checklist.Count == 0)
				{
					LCBNY5El4n7(out var concreteGrade_, out var rebarGrade_);
					ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
					RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
					SlabStripStrengthChecker.jDXNKS0vfmv(value, concrete.Rb, b05F6bjIu0jYBC0XB7u3.Rs, concrete.Rbt);
				}
			}
		}
	}

	public BeamSpanMatchRow? SelectedBeamSpanMappingResult
	{
		get
		{
			return R6NciPKqGEY;
		}
		set
		{
			R6NciPKqGEY = value;
			OnPropertyChanged("SelectedBeamSpanMappingResult");
			if (value != null && value.RevitElementId > 0 && UIDoc != null)
			{
				Cn6NtlGfTts(UIDoc, value.RevitElementId);
			}
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsCalculatingRebar
	{
		get
		{
			return CMZciRNQTmy;
		}
		set
		{
			CMZciRNQTmy = value;
			OnPropertyChanged("IsCalculatingRebar");
		}
	}

	public string RebarFilter
	{
		get
		{
			return IjyciJ06QpC;
		}
		set
		{
			if (IjyciJ06QpC != value)
			{
				IjyciJ06QpC = value;
				OnPropertyChanged("RebarFilter");
				lfrNYwu8I65();
			}
		}
	}

	public string FilterRebarStory
	{
		get
		{
			return x4dciDEG4Mm;
		}
		set
		{
			if (x4dciDEG4Mm != value)
			{
				x4dciDEG4Mm = value;
				OnPropertyChanged("FilterRebarStory");
				vR1NY6jf9sT();
			}
		}
	}

	public string FilterRebarSearchText
	{
		get
		{
			return xOvcibgKorn;
		}
		set
		{
			if (xOvcibgKorn != value)
			{
				xOvcibgKorn = value;
				OnPropertyChanged("FilterRebarSearchText");
				vR1NY6jf9sT();
			}
		}
	}

	public string FilterRebarStatus
	{
		get
		{
			return I9ocivRqj6y;
		}
		set
		{
			if (I9ocivRqj6y != value)
			{
				I9ocivRqj6y = value;
				OnPropertyChanged("FilterRebarStatus");
				vR1NY6jf9sT();
			}
		}
	}

	public ObservableCollection<string> AvailableBeamCrackCombos
	{
		[CompilerGenerated]
		get
		{
			return xfDciBeXApu;
		}
	}

	public string SelectedBeamCrackCombo
	{
		get
		{
			return eohciGbP6F9;
		}
		set
		{
			if (eohciGbP6F9 != value)
			{
				eohciGbP6F9 = value;
				OnPropertyChanged("SelectedBeamCrackCombo");
			}
		}
	}

	public ObservableCollection<LoadComboItem> BeamDesignCombos
	{
		[CompilerGenerated]
		get
		{
			return FiGcihjN101;
		}
	}

	public ObservableCollection<LoadComboItem> ColumnDesignCombos
	{
		[CompilerGenerated]
		get
		{
			return nMxciwY5U9x;
		}
	}

	public ObservableCollection<LoadComboItem> SlabDesignCombos
	{
		[CompilerGenerated]
		get
		{
			return iHmciQluTFg;
		}
	}

	public CoverConfig UnifiedCoverConfig
	{
		[CompilerGenerated]
		get
		{
			return jhyci6qs4bm;
		}
	}

	public RebarSpecConfig UnifiedRebarSpecConfig
	{
		[CompilerGenerated]
		get
		{
			return PGAcirXuYxq;
		}
	}

	public string CurrentDesignElement
	{
		get
		{
			return hUSciX7AlJX;
		}
		set
		{
			if (hUSciX7AlJX != value)
			{
				hUSciX7AlJX = value;
				OnPropertyChanged("CurrentDesignElement");
				OnPropertyChanged("CurrentCombos");
				OnPropertyChanged("CurrentSelectedComboCount");
				OnPropertyChanged("CurrentTotalComboCount");
				OnPropertyChanged("IsBeamSelected");
				OnPropertyChanged("IsColumnSelected");
				OnPropertyChanged("IsSlabSelected");
				OnPropertyChanged("IsFoundationSelected");
				OnPropertyChanged("IsFoundationBeamSelected");
				OnPropertyChanged("IsStripSlabSelected");
				OnPropertyChanged("IsPileCapSelected");
				OnPropertyChanged("IsColumnSls");
				OnPropertyChanged("CurrentSlsShortTermCombo");
				OnPropertyChanged("CurrentSlsLongTermCombo");
				OnPropertyChanged("CurrentSlsShortTermPurpose");
				OnPropertyChanged("CurrentSlsLongTermPurpose");
				OnPropertyChanged("AvailableCurrentSlsCombos");
			}
		}
	}

	public ICommand SelectDesignElementCommand
	{
		[CompilerGenerated]
		get
		{
			return H35ci0Tbdnt;
		}
		[CompilerGenerated]
		set
		{
			H35ci0Tbdnt = value;
		}
	}

	public ICommand OpenSlabRebarConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return fPbci21mskU;
		}
		[CompilerGenerated]
		set
		{
			fPbci21mskU = value;
		}
	}

	public bool IsSlabAutoBotRebar
	{
		get
		{
			return ofwcifAcxeB;
		}
		set
		{
			if (ofwcifAcxeB != value)
			{
				ofwcifAcxeB = value;
				OnPropertyChanged("IsSlabAutoBotRebar");
				if (Engine?.SlabRebarConfig != null)
				{
					Engine.SlabRebarConfig.AutoBotRebar = value;
				}
			}
		}
	}

	public bool IsSlabAutoTopRebar
	{
		get
		{
			return WVRciIOU9Ot;
		}
		set
		{
			if (WVRciIOU9Ot != value)
			{
				WVRciIOU9Ot = value;
				OnPropertyChanged("IsSlabAutoTopRebar");
				if (Engine?.SlabRebarConfig != null)
				{
					Engine.SlabRebarConfig.AutoTopRebar = value;
				}
			}
		}
	}

	public ICommand OpenDesignCombosDialogCommand
	{
		[CompilerGenerated]
		get
		{
			return SPcciyK5kSg;
		}
	}

	public ICommand OpenCoverConfigDialogCommand
	{
		[CompilerGenerated]
		get
		{
			return vcRciSkofiQ;
		}
	}

	public ICommand OpenRebarSpecConfigDialogCommand
	{
		[CompilerGenerated]
		get
		{
			return IdVciWdhdN1;
		}
	}

	public ICommand SelectRebarSubTabCommand
	{
		[CompilerGenerated]
		get
		{
			return LRQci82cm05;
		}
	}

	public ICommand CalculateRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return Pkuci5CwwDq;
		}
	}

	public ICommand CalculateBeamRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return tuQciuC0hgg;
		}
	}

	public ICommand CalculateColumnRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return Mckci13IVXC;
		}
	}

	public ICommand CalculateSlabRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return NCtci7oBvag;
		}
	}

	public ICommand CalculateAllRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return zTbciO32g6w;
		}
	}

	public ICommand OpenRebarConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return auHciqCj8mJ;
		}
	}

	public ICommand OpenBeamRebarConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return NeJcigj98cI;
		}
	}

	public ICommand OpenBeamManualRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return cqVciam2LsH;
		}
	}

	public ICommand OpenColumnRebarConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return cwHciK12kLR;
		}
	}

	public ICommand TransferDetailingCommand
	{
		[CompilerGenerated]
		get
		{
			return gEQciEy3VYd;
		}
	}

	public ICommand ResetRebarFilterCommand
	{
		[CompilerGenerated]
		get
		{
			return FMmci4dJGK3;
		}
	}

	public ICommand OpenBeamAuditCommand
	{
		[CompilerGenerated]
		get
		{
			return B2jciowRmiJ;
		}
		[CompilerGenerated]
		private set
		{
			B2jciowRmiJ = value;
		}
	}

	public ICommand RecalculateSelectedBeamAuditCommand
	{
		[CompilerGenerated]
		get
		{
			return sB6cikZFHsF;
		}
		[CompilerGenerated]
		private set
		{
			sB6cikZFHsF = value;
		}
	}

	public ICommand OpenColumnAuditCommand
	{
		[CompilerGenerated]
		get
		{
			return UGnciATRJUH;
		}
		[CompilerGenerated]
		private set
		{
			UGnciATRJUH = value;
		}
	}

	public ICommand RecalculateSelectedColumnAuditCommand
	{
		[CompilerGenerated]
		get
		{
			return UqVciF25qcY;
		}
		[CompilerGenerated]
		private set
		{
			UqVciF25qcY = value;
		}
	}

	public ICommand OpenSlabAuditCommand
	{
		[CompilerGenerated]
		get
		{
			return FxGciYLv9Nw;
		}
		[CompilerGenerated]
		private set
		{
			FxGciYLv9Nw = value;
		}
	}

	public ICommand RecalculateSelectedSlabAuditCommand
	{
		[CompilerGenerated]
		get
		{
			return tTEcidIQi4v;
		}
		[CompilerGenerated]
		private set
		{
			tTEcidIQi4v = value;
		}
	}

	public ICommand ToggleShowColumnRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return Y4Dcip0WKtp;
		}
	}

	public ICommand ToggleShowColumnAsCommand
	{
		[CompilerGenerated]
		get
		{
			return cd2citxDSYH;
		}
	}

	public ICommand ToggleShowColumnFsCommand
	{
		[CompilerGenerated]
		get
		{
			return dMDciz7pyV6;
		}
	}

	public ICommand ToggleShowBeamRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return hAPceVboTYk;
		}
	}

	public ICommand ToggleShowTopRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return cgocenH15ZT;
		}
	}

	public ICommand ToggleShowBotRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return efIcesv2Lar;
		}
	}

	public ICommand ToggleShowStirrupCommand
	{
		[CompilerGenerated]
		get
		{
			return iL5ceHvAqAP;
		}
	}

	public ICommand ToggleShowRebarAreaCommand
	{
		[CompilerGenerated]
		get
		{
			return xrvceU3Ek2b;
		}
	}

	public bool AddOpeningEdgeRebar
	{
		[CompilerGenerated]
		get
		{
			return FYgceLUgC5S;
		}
		[CompilerGenerated]
		set
		{
			FYgceLUgC5S = value;
		}
	}

	public ObservableCollection<HtMaterialDefinition> DefinedMaterials
	{
		[CompilerGenerated]
		get
		{
			return LiuceMGjkKm;
		}
	}

	public ObservableCollection<HtMaterialDefinition> ConcreteMaterials
	{
		[CompilerGenerated]
		get
		{
			return TsIce9m9tGC;
		}
	}

	public ObservableCollection<HtMaterialDefinition> SteelMaterials
	{
		[CompilerGenerated]
		get
		{
			return kJVcexe11TJ;
		}
	}

	public ObservableCollection<HtMaterialDefinition> AllStructuralMaterials
	{
		[CompilerGenerated]
		get
		{
			return dWvcemfQk6Y;
		}
	}

	public HtMaterialDefinition? SelectedBeamMaterial
	{
		get
		{
			return qEfcejCkv5f;
		}
		set
		{
			if (qEfcejCkv5f != value)
			{
				qEfcejCkv5f = value;
				OnPropertyChanged("SelectedBeamMaterial");
				F6TNpXbH95a();
			}
		}
	}

	public HtMaterialDefinition? SelectedColumnMaterial
	{
		get
		{
			return v9ZceNGxwaj;
		}
		set
		{
			if (v9ZceNGxwaj != value)
			{
				v9ZceNGxwaj = value;
				OnPropertyChanged("SelectedColumnMaterial");
				F6TNpXbH95a();
			}
		}
	}

	public HtMaterialDefinition? SelectedSlabMaterial
	{
		get
		{
			return XBtcec4dACb;
		}
		set
		{
			if (XBtcec4dACb != value)
			{
				XBtcec4dACb = value;
				OnPropertyChanged("SelectedSlabMaterial");
				F6TNpXbH95a();
			}
		}
	}

	public bool IsShowBeamSections
	{
		get
		{
			return zPfce3NhqPa;
		}
		set
		{
			zPfce3NhqPa = value;
			OnPropertyChanged("IsShowBeamSections");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsShowColumnSections
	{
		get
		{
			return g0YceZNwS4u;
		}
		set
		{
			if (g0YceZNwS4u != value)
			{
				g0YceZNwS4u = value;
				a6EceJaNgdQ = value;
				OnPropertyChanged("IsShowColumnSections");
				OnPropertyChanged("ShowColLabelSection");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowSlabSections
	{
		get
		{
			return eaVcePOEcOS;
		}
		set
		{
			eaVcePOEcOS = value;
			OnPropertyChanged("IsShowSlabSections");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsColumnColorModeSection => omrcmRUCJy0 == ColumnColorMode.Section;

	public bool IsShowSectionSymbols
	{
		get
		{
			return crTceRFFqkb;
		}
		set
		{
			if (crTceRFFqkb != value)
			{
				crTceRFFqkb = value;
				OnPropertyChanged("IsShowSectionSymbols");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowColLabelSection
	{
		get
		{
			return a6EceJaNgdQ;
		}
		set
		{
			if (a6EceJaNgdQ != value)
			{
				a6EceJaNgdQ = value;
				g0YceZNwS4u = value;
				OnPropertyChanged("ShowColLabelSection");
				OnPropertyChanged("IsShowColumnSections");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsDockTabSectionsActive => HlLcmIa7CI4 == "sections";

	public bool IsDockTabWindModalActive => HlLcmIa7CI4 == "wind_modal";

	public string ApplySectionButtonText
	{
		get
		{
			if (SelectedBeams.Count > 1)
			{
				return $"Gán cho {SelectedBeams.Count} Dầm";
			}
			if (SelectedColumns.Count > 1)
			{
				return $"Gán cho {SelectedColumns.Count} Cột";
			}
			if (SelectedSlabs.Count > 1)
			{
				return $"Gán cho {SelectedSlabs.Count} Sàn";
			}
			if (yiTcxzOangB != null || SelectedBeams.Count == 1)
			{
				return "Gán tiết diện Dầm";
			}
			if (JS0cmVKROx6 != null || SelectedColumns.Count == 1)
			{
				return "Gán tiết diện Cột";
			}
			if (CLHcmnJSP6J != null || SelectedSlabs.Count == 1)
			{
				return "Gán chiều dày Sàn";
			}
			return "Gán tiết diện";
		}
	}

	public string SelectedElementSection
	{
		get
		{
			if (SelectedBeams.Count <= 1)
			{
				if (SelectedColumns.Count <= 1)
				{
					if (SelectedSlabs.Count <= 1)
					{
						if (yiTcxzOangB == null)
						{
							if (SelectedBeams.Count != 1)
							{
								if (JS0cmVKROx6 == null)
								{
									if (SelectedColumns.Count != 1)
									{
										if (CLHcmnJSP6J == null)
										{
											if (SelectedSlabs.Count == 1)
											{
												return $"Slab h={Math.Round(SelectedSlabs[0].Thickness * 1000.0)}mm";
											}
											return "--";
										}
										return $"Slab h={Math.Round(CLHcmnJSP6J.Thickness * 1000.0)}mm";
									}
									return SelectedColumns[0].SectionDisplay;
								}
								return JS0cmVKROx6.SectionDisplay;
							}
							return SelectedBeams[0].SectionDisplay;
						}
						return yiTcxzOangB.SectionDisplay;
					}
					List<string> list = SelectedSlabs.Select((HtSlab s) => $"h={Math.Round(s.Thickness * 1000.0)}mm").Distinct().ToList();
					if (list.Count != 1)
					{
						return $"{list.Count} loại";
					}
					return list[0];
				}
				List<string> list2 = SelectedColumns.Select((HtColumn c) => c.SectionDisplay).Distinct().ToList();
				if (list2.Count != 1)
				{
					return $"{list2.Count} loại";
				}
				return list2[0];
			}
			List<string> list3 = SelectedBeams.Select((HtBeam b) => b.SectionDisplay).Distinct().ToList();
			if (list3.Count != 1)
			{
				return $"{list3.Count} loại";
			}
			return list3[0];
		}
	}

	public IEnumerable<string> SelectedElementAvailableSections
	{
		get
		{
			object obj;
			if (SelectedBeams.Count > 0 || yiTcxzOangB != null)
			{
				HtFemEngine engine = Engine;
				if (engine != null)
				{
					List<HtBeam> beams = engine.Beams;
					if (beams != null)
					{
						obj = from b in beams
							select b.SectionDisplay into s
							where !string.IsNullOrEmpty(s)
							select s;
						if (obj != null)
						{
							goto IL_0048;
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
				obj = Enumerable.Empty<string>();
				goto IL_0048;
			}
			object obj2;
			if (SelectedColumns.Count > 0 || JS0cmVKROx6 != null)
			{
				HtFemEngine engine2 = Engine;
				if (engine2 != null)
				{
					List<HtColumn> columns = engine2.Columns;
					if (columns != null)
					{
						obj2 = from c in columns
							select c.SectionDisplay into s
							where !string.IsNullOrEmpty(s)
							select s;
						if (obj2 != null)
						{
							goto IL_00ae;
						}
					}
					else
					{
						obj2 = null;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = Enumerable.Empty<string>();
				goto IL_00ae;
			}
			if (SelectedSlabs.Count > 0 || CLHcmnJSP6J != null)
			{
				return AvailableSlabThicknesses;
			}
			return Enumerable.Empty<string>();
			IL_0048:
			IEnumerable<string> second = (IEnumerable<string>)obj;
			return AvailableBeamSections.Concat(second).Distinct();
			IL_00ae:
			IEnumerable<string> second2 = (IEnumerable<string>)obj2;
			return AvailableColumnSections.Concat(second2).Distinct();
		}
	}

	public string SectionEditCardTitle
	{
		get
		{
			if (SelectedBeams.Count > 0 || yiTcxzOangB != null)
			{
				return "ĐỔI TIẾT DIỆN DẦM";
			}
			if (SelectedColumns.Count <= 0 && JS0cmVKROx6 == null)
			{
				if (SelectedSlabs.Count <= 0 && CLHcmnJSP6J == null)
				{
					return "ĐỔI TIẾT DIỆN";
				}
				return "ĐỔI CHIỀU DÀY SÀN";
			}
			return "ĐỔI TIẾT DIỆN CỘT";
		}
	}

	public string SectionDimensionBLabel
	{
		get
		{
			if (SelectedBeams.Count > 0 || yiTcxzOangB != null)
			{
				return "b dầm (mm):";
			}
			if (SelectedColumns.Count > 0 || JS0cmVKROx6 != null)
			{
				return "b cột (mm):";
			}
			return "B (mm):";
		}
	}

	public string SectionDimensionHLabel
	{
		get
		{
			if (SelectedBeams.Count > 0 || yiTcxzOangB != null)
			{
				return "h dầm (mm):";
			}
			if (SelectedColumns.Count > 0 || JS0cmVKROx6 != null)
			{
				return "h cột (mm):";
			}
			return "H (mm):";
		}
	}

	public string SelectedElementSectionItem
	{
		get
		{
			if (SelectedBeams.Count <= 1)
			{
				if (SelectedColumns.Count <= 1)
				{
					if (SelectedSlabs.Count <= 1)
					{
						if (yiTcxzOangB != null)
						{
							return yiTcxzOangB.SectionName ?? yiTcxzOangB.SectionDisplay;
						}
						if (SelectedBeams.Count != 1)
						{
							if (JS0cmVKROx6 == null)
							{
								if (SelectedColumns.Count != 1)
								{
									if (CLHcmnJSP6J == null)
									{
										if (SelectedSlabs.Count != 1)
										{
											return "";
										}
										return Math.Round(SelectedSlabs[0].Thickness * 1000.0).ToString();
									}
									return Math.Round(CLHcmnJSP6J.Thickness * 1000.0).ToString();
								}
								return SelectedColumns[0].SectionName ?? SelectedColumns[0].SectionDisplay;
							}
							return JS0cmVKROx6.SectionName ?? JS0cmVKROx6.SectionDisplay;
						}
						return SelectedBeams[0].SectionName ?? SelectedBeams[0].SectionDisplay;
					}
					List<string> list = SelectedSlabs.Select((HtSlab s) => Math.Round(s.Thickness * 1000.0).ToString()).Distinct().ToList();
					if (list.Count == 1)
					{
						return list[0];
					}
					return "";
				}
				List<string> list2 = SelectedColumns.Select((HtColumn c) => c.SectionName ?? c.SectionDisplay).Distinct().ToList();
				if (list2.Count == 1)
				{
					return list2[0];
				}
				return "";
			}
			List<string> list3 = SelectedBeams.Select((HtBeam b) => b.SectionName ?? b.SectionDisplay).Distinct().ToList();
			if (list3.Count != 1)
			{
				return "";
			}
			return list3[0];
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				a3bNdbleOZl(value);
			}
		}
	}

	public ICommand ApplySectionToSelectionCommand => LQTceD6nrNA ?? (LQTceD6nrNA = new RelayCommand((object object_3) =>
	{
		a3bNdbleOZl();
	}));

	public HtMaterialDefinition? SelectedElementConcreteMaterial
	{
		get
		{
			if (yiTcxzOangB == null)
			{
				if (JS0cmVKROx6 == null)
				{
					if (CLHcmnJSP6J != null)
					{
						return YeKNdJUMYBQ(CLHcmnJSP6J.SectionItem, CLHcmnJSP6J.E) ?? SelectedSlabMaterial ?? AllStructuralMaterials.FirstOrDefault();
					}
					return SelectedBeamMaterial ?? AllStructuralMaterials.FirstOrDefault();
				}
				return YeKNdJUMYBQ(JS0cmVKROx6.SectionItem, JS0cmVKROx6.E) ?? SelectedColumnMaterial ?? AllStructuralMaterials.FirstOrDefault();
			}
			return YeKNdJUMYBQ(yiTcxzOangB.SectionItem, yiTcxzOangB.E) ?? SelectedBeamMaterial ?? AllStructuralMaterials.FirstOrDefault();
		}
		set
		{
			if (value == null)
			{
				return;
			}
			if (yiTcxzOangB != null)
			{
				FemMaterialLibrary.D6mNIgOuPbF(Engine, yiTcxzOangB, value);
				if (Engine.FemModel != null)
				{
					FemMember femMember = Engine.FemModel.Members.FirstOrDefault((FemMember femMember_0) => femMember_0.Beam == yiTcxzOangB);
					if (femMember != null)
					{
						femMember.Section.E = value.E;
					}
				}
			}
			if (JS0cmVKROx6 != null)
			{
				FemMaterialLibrary.hNHNIaUTHOP(Engine, JS0cmVKROx6, value);
				if (Engine.FemModel != null)
				{
					FemMember femMember2 = Engine.FemModel.Members.FirstOrDefault((FemMember femMember_0) => femMember_0.Column == JS0cmVKROx6);
					if (femMember2 != null)
					{
						femMember2.Section.E = value.E;
					}
				}
			}
			if (CLHcmnJSP6J != null)
			{
				FemMaterialLibrary.hKjNIK8iULA(Engine, CLHcmnJSP6J, value);
				if (Engine.FemModel != null)
				{
					FemPanel femPanel2 = Engine.FemModel.Panels.FirstOrDefault((FemPanel femPanel_0) => femPanel_0.Id == CLHcmnJSP6J.Id);
					if (femPanel2 != null)
					{
						femPanel2.E = value.E;
					}
				}
			}
			OnPropertyChanged("SelectedElementConcreteMaterial");
			OnPropertyChanged("SelectedElementMaterialDisplay");
			LN4NdSqkkwx();
			DCkcHtDjxdb?.Invoke();
		}
	}

	public string SelectedElementMaterialDisplay
	{
		get
		{
			HtMaterialDefinition? selectedElementConcreteMaterial = SelectedElementConcreteMaterial;
			object obj;
			if (selectedElementConcreteMaterial != null)
			{
				obj = selectedElementConcreteMaterial.DisplayName;
				if (obj != null)
				{
					goto IL_0032;
				}
			}
			else
			{
				obj = null;
			}
			if (yiTcxzOangB != null)
			{
				HtMaterialDefinition? htMaterialDefinition2 = qEfcejCkv5f;
				if (htMaterialDefinition2 != null)
				{
					obj = htMaterialDefinition2.DisplayName;
					if (obj != null)
					{
						goto IL_0032;
					}
				}
				else
				{
					obj = null;
				}
				obj = "B25 (E = 30.0 GPa)";
				goto IL_0032;
			}
			if (JS0cmVKROx6 == null)
			{
				if (CLHcmnJSP6J == null)
				{
					return "B25 (E = 30.0 GPa)";
				}
				HtMaterialDefinition? xBtcec4dACb = XBtcec4dACb;
				if (xBtcec4dACb == null)
				{
					obj = null;
				}
				else
				{
					obj = xBtcec4dACb.DisplayName;
					if (obj != null)
					{
						goto IL_0032;
					}
				}
				return "B25 (E = 30.0 GPa)";
			}
			HtMaterialDefinition? htMaterialDefinition3 = v9ZceNGxwaj;
			if (htMaterialDefinition3 == null)
			{
				obj = null;
			}
			else
			{
				obj = htMaterialDefinition3.DisplayName;
				if (obj != null)
				{
					goto IL_0032;
				}
			}
			return "B30 (E = 32.5 GPa)";
			IL_0032:
			return (string)obj;
		}
	}

	public BulkObservableCollection<HtSectionCatalogItem> CatalogSections
	{
		[CompilerGenerated]
		get
		{
			return TjpcebIrxot;
		}
	}

	public HtSectionCatalogItem? SelectedCatalogSection
	{
		get
		{
			return kTjcevyOh00;
		}
		set
		{
			if (kTjcevyOh00 != value)
			{
				kTjcevyOh00 = value;
				OnPropertyChanged("SelectedCatalogSection");
			}
		}
	}

	public string SectionsSubTab
	{
		get
		{
			return XqYceBnd61V;
		}
		set
		{
			if (XqYceBnd61V != value)
			{
				XqYceBnd61V = value;
				OnPropertyChanged("SectionsSubTab");
				OnPropertyChanged("IsSectionsSubTabSectionsActive");
				OnPropertyChanged("IsSectionsSubTabStoriesActive");
			}
		}
	}

	public bool IsSectionsSubTabSectionsActive => XqYceBnd61V == "sections";

	public bool IsSectionsSubTabStoriesActive => XqYceBnd61V == "stories";

	public ICommand? SelectSectionsSubTabCommand
	{
		[CompilerGenerated]
		get
		{
			return XPyceGtkswQ;
		}
		[CompilerGenerated]
		private set
		{
			XPyceGtkswQ = value;
		}
	}

	public ICommand DefineMaterialsCommand
	{
		[CompilerGenerated]
		get
		{
			return z6bcehXstFk;
		}
	}

	public ICommand ApplyMaterialsCommand
	{
		[CompilerGenerated]
		get
		{
			return tjccewPmiQU;
		}
	}

	public ICommand ToggleShowBeamSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return IYjceQNHvUk;
		}
	}

	public ICommand ToggleShowColumnSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return gxTce6yuXIm;
		}
	}

	public ICommand ToggleShowSlabSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return HTlcerpvCO2;
		}
	}

	public ICommand RunModalCommand
	{
		[CompilerGenerated]
		get
		{
			return qhpceXfa8pd;
		}
	}

	public string CatalogCountDisplay => $"{CatalogSections.Count} types";

	public string BeamConcreteMaterial
	{
		get
		{
			return Y8Hce0ex1uc;
		}
		set
		{
			Y8Hce0ex1uc = value;
			OnPropertyChanged("BeamConcreteMaterial");
		}
	}

	public ObservableCollection<string> FoundationBeamSections
	{
		[CompilerGenerated]
		get
		{
			return fTCce2ovA1g;
		}
	}

	public ObservableCollection<string> AvailableBeamSections
	{
		[CompilerGenerated]
		get
		{
			return JxZcefnuUrb;
		}
	}

	public string SelectedBeamSection
	{
		get
		{
			return s1pceI3HdH2;
		}
		set
		{
			s1pceI3HdH2 = value;
			OnPropertyChanged("SelectedBeamSection");
			OaeNtJ3ZO27();
			F6TNpXbH95a();
		}
	}

	public ObservableCollection<string> AvailableColumnSections
	{
		[CompilerGenerated]
		get
		{
			return kGKceyuqlO6;
		}
	}

	public string SelectedColumnSection
	{
		get
		{
			return ToAceSpMoJJ;
		}
		set
		{
			ToAceSpMoJJ = value;
			OnPropertyChanged("SelectedColumnSection");
			OaeNtJ3ZO27();
			F6TNpXbH95a();
		}
	}

	public string OpeningShapeMethod
	{
		[CompilerGenerated]
		get
		{
			return MT5ceW4GXmj;
		}
		[CompilerGenerated]
		set
		{
			MT5ceW4GXmj = value;
		}
	}

	public bool IsSectionModalOpen
	{
		get
		{
			return W2ece5gt9U6;
		}
		set
		{
			W2ece5gt9U6 = value;
			OnPropertyChanged("IsSectionModalOpen");
		}
	}

	public string ModalDialogTitle
	{
		get
		{
			if (!(WCpceuYgCDu == "add"))
			{
				return "Edit Section Property";
			}
			return "Define Frame Section Property";
		}
	}

	public HtSectionShapeType SelectedModalShapeType
	{
		get
		{
			return NExceO3dWWT;
		}
		set
		{
			if (NExceO3dWWT != value)
			{
				NExceO3dWWT = value;
				OnPropertyChanged("SelectedModalShapeType");
				OnPropertyChanged("IsConcreteRectSelected");
				OnPropertyChanged("IsConcreteCircleSelected");
				OnPropertyChanged("IsConcreteTeeSelected");
				OnPropertyChanged("IsConcreteISelected");
				OnPropertyChanged("IsSteelISelected");
				OnPropertyChanged("IsSteelBoxSelected");
				OnPropertyChanged("IsSteelPipeSelected");
				OnPropertyChanged("IsSteelChannelSelected");
				OnPropertyChanged("IsSteelAngleSelected");
				OnPropertyChanged("IsSteelTeeSelected");
				OnPropertyChanged("IsSteelDoubleAngleSelected");
				OnPropertyChanged("IsSteelDoubleChannelSelected");
				BdNNdGHnMIR();
			}
		}
	}

	public HtMaterialKind SelectedModalMaterialKind
	{
		get
		{
			return rwBceqrxNWL;
		}
		set
		{
			if (rwBceqrxNWL != value)
			{
				rwBceqrxNWL = value;
				OnPropertyChanged("SelectedModalMaterialKind");
				OnPropertyChanged("IsConcreteCategoryActive");
				OnPropertyChanged("IsSteelCategoryActive");
				OnPropertyChanged("ModalMaterialOptions");
				if (value != HtMaterialKind.Steel)
				{
					SelectedModalMaterial = ConcreteMaterials.FirstOrDefault();
				}
				else
				{
					SelectedModalMaterial = SteelMaterials.FirstOrDefault();
				}
				SJcNF1KtC0H();
			}
		}
	}

	public IEnumerable<HtMaterialDefinition> ModalMaterialOptions
	{
		get
		{
			if (SelectedModalMaterialKind == HtMaterialKind.Steel)
			{
				return SteelMaterials;
			}
			return ConcreteMaterials;
		}
	}

	public HtMaterialDefinition? SelectedModalMaterial
	{
		get
		{
			return l0EcegqINcM;
		}
		set
		{
			if (l0EcegqINcM != value)
			{
				l0EcegqINcM = value;
				OnPropertyChanged("SelectedModalMaterial");
				SJcNF1KtC0H();
			}
		}
	}

	public string ModalSectionName
	{
		get
		{
			return ACWceaQrnqu;
		}
		set
		{
			ACWceaQrnqu = value;
			OnPropertyChanged("ModalSectionName");
		}
	}

	public double ModalSectionB
	{
		get
		{
			return vfAceKILp7L;
		}
		set
		{
			vfAceKILp7L = value;
			OnPropertyChanged("ModalSectionB");
			SJcNF1KtC0H();
		}
	}

	public double ModalSectionH
	{
		get
		{
			return wQvceEDMvPs;
		}
		set
		{
			wQvceEDMvPs = value;
			OnPropertyChanged("ModalSectionH");
			SJcNF1KtC0H();
		}
	}

	public double ModalSectionTf
	{
		get
		{
			return VvSce4aBQZ4;
		}
		set
		{
			VvSce4aBQZ4 = value;
			OnPropertyChanged("ModalSectionTf");
			SJcNF1KtC0H();
		}
	}

	public double ModalSectionTw
	{
		get
		{
			return oaxceoMa77w;
		}
		set
		{
			oaxceoMa77w = value;
			OnPropertyChanged("ModalSectionTw");
			SJcNF1KtC0H();
		}
	}

	public double ModalSectionD
	{
		get
		{
			return JGZcekSTSSV;
		}
		set
		{
			JGZcekSTSSV = value;
			OnPropertyChanged("ModalSectionD");
			SJcNF1KtC0H();
		}
	}

	public double ModalSectionT
	{
		get
		{
			return h6oceACD4CX;
		}
		set
		{
			h6oceACD4CX = value;
			OnPropertyChanged("ModalSectionT");
			SJcNF1KtC0H();
		}
	}

	public double ModalSectionS
	{
		get
		{
			return uM0ceFnBV2G;
		}
		set
		{
			uM0ceFnBV2G = value;
			OnPropertyChanged("ModalSectionS");
			SJcNF1KtC0H();
		}
	}

	public string ModalSectionType
	{
		get
		{
			return G5uceYwGJ6c;
		}
		set
		{
			G5uceYwGJ6c = value;
			OnPropertyChanged("ModalSectionType");
		}
	}

	public ObservableCollection<string> AvailableSectionPresets
	{
		[CompilerGenerated]
		get
		{
			return kR5cedKIRsw;
		}
	}

	public string SelectedSectionPreset
	{
		get
		{
			return hy1cepejcKE;
		}
		set
		{
			if (hy1cepejcKE != value)
			{
				hy1cepejcKE = value;
				OnPropertyChanged("SelectedSectionPreset");
				if (!string.IsNullOrWhiteSpace(value))
				{
					wBbNF7sXjv1(value);
				}
			}
		}
	}

	public string ModalSectionAreaDisplay => $"{UDYNFujOkH1().AreaA:F4} m² ({UDYNFujOkH1().AreaA * 10000.0:F1} cm²)";

	public string ModalSectionI3Display => $"{UDYNFujOkH1().InertiaI3:E2} m⁴";

	public string ModalSectionI2Display => $"{UDYNFujOkH1().InertiaI2:E2} m⁴";

	public string ModalSectionJDisplay => $"{UDYNFujOkH1().TorsionJ:E2} m⁴";

	public string ModalSectionW3Display => $"{UDYNFujOkH1().SectionModulusW3:F1} cm³";

	public string ModalSectionW2Display => $"{UDYNFujOkH1().SectionModulusW2:F1} cm³";

	public string ModalSectionWeightDisplay => $"{UDYNFujOkH1().WeightPerMeter:F1} kg/m";

	public ICommand OpenSectionModalCommand
	{
		[CompilerGenerated]
		get
		{
			return KoZcetmEryK;
		}
		[CompilerGenerated]
		private set
		{
			KoZcetmEryK = value;
		}
	}

	public ICommand CloseSectionModalCommand
	{
		[CompilerGenerated]
		get
		{
			return ewncezIt7uu;
		}
		[CompilerGenerated]
		private set
		{
			ewncezIt7uu = value;
		}
	}

	public ICommand SaveSectionModalCommand
	{
		[CompilerGenerated]
		get
		{
			return uU4clVpZYmJ;
		}
		[CompilerGenerated]
		private set
		{
			uU4clVpZYmJ = value;
		}
	}

	public ICommand SelectShapeTypeCommand
	{
		[CompilerGenerated]
		get
		{
			return RcrclnImMqB;
		}
		[CompilerGenerated]
		private set
		{
			RcrclnImMqB = value;
		}
	}

	public ICommand SelectMaterialKindCommand
	{
		[CompilerGenerated]
		get
		{
			return wvjclsCGw5H;
		}
		[CompilerGenerated]
		private set
		{
			wvjclsCGw5H = value;
		}
	}

	public ICommand AutoSuggestSectionNameCommand
	{
		[CompilerGenerated]
		get
		{
			return RwLclHfC0y5;
		}
		[CompilerGenerated]
		private set
		{
			RwLclHfC0y5 = value;
		}
	}

	public ICommand AddSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return zD8clUS4HpB;
		}
		[CompilerGenerated]
		private set
		{
			zD8clUS4HpB = value;
		}
	}

	public ICommand EditSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return s2GclL5tN7G;
		}
		[CompilerGenerated]
		private set
		{
			s2GclL5tN7G = value;
		}
	}

	public ICommand DeleteSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return nPhclC2oucr;
		}
		[CompilerGenerated]
		private set
		{
			nPhclC2oucr = value;
		}
	}

	public ICommand UpdateSectionToModelCommand
	{
		[CompilerGenerated]
		get
		{
			return aO6cliOvogP;
		}
		[CompilerGenerated]
		private set
		{
			aO6cliOvogP = value;
		}
	}

	public ICommand AddMaterialCommand
	{
		[CompilerGenerated]
		get
		{
			return Yqsclermbse;
		}
		[CompilerGenerated]
		private set
		{
			Yqsclermbse = value;
		}
	}

	public ICommand DeleteMaterialCommand
	{
		[CompilerGenerated]
		get
		{
			return RkNcllpRRsM;
		}
		[CompilerGenerated]
		private set
		{
			RkNcllpRRsM = value;
		}
	}

	public ICommand UpdateMaterialToModelCommand
	{
		[CompilerGenerated]
		get
		{
			return qKJclMfdDbU;
		}
		[CompilerGenerated]
		private set
		{
			qKJclMfdDbU = value;
		}
	}

	public HtMaterialDefinition? SelectedDefinedMaterial
	{
		get
		{
			return bwfcl966NGo;
		}
		set
		{
			bwfcl966NGo = value;
			OnPropertyChanged("SelectedDefinedMaterial");
		}
	}

	public ObservableCollection<ModalModeItem> ModalModes
	{
		[CompilerGenerated]
		get
		{
			return Rugclx29l9M;
		}
	}

	public double ModalT1X
	{
		get
		{
			return J0Pclm7xnWs;
		}
		set
		{
			J0Pclm7xnWs = value;
			OnPropertyChanged("ModalT1X");
		}
	}

	public double ModalT1Y
	{
		get
		{
			return Hc2cljCdcyg;
		}
		set
		{
			Hc2cljCdcyg = value;
			OnPropertyChanged("ModalT1Y");
		}
	}

	public double ModalFreq1X
	{
		get
		{
			return Cb0clNdZmrm;
		}
		set
		{
			Cb0clNdZmrm = value;
			OnPropertyChanged("ModalFreq1X");
		}
	}

	public double ModalFreq1Y
	{
		get
		{
			return faxclcLfqxi;
		}
		set
		{
			faxclcLfqxi = value;
			OnPropertyChanged("ModalFreq1Y");
		}
	}

	public double ModalMassRatioX
	{
		get
		{
			return MDSclTZdAJx;
		}
		set
		{
			MDSclTZdAJx = value;
			OnPropertyChanged("ModalMassRatioX");
		}
	}

	public double ModalMassRatioY
	{
		get
		{
			return P97cl3Wxb21;
		}
		set
		{
			P97cl3Wxb21 = value;
			OnPropertyChanged("ModalMassRatioY");
		}
	}

	public double ModalTotalBuildingMass
	{
		get
		{
			return CIIclZv9N3m;
		}
		set
		{
			CIIclZv9N3m = value;
			OnPropertyChanged("ModalTotalBuildingMass");
		}
	}

	public string ActiveCase
	{
		get
		{
			return A2oclPX9UJK;
		}
		set
		{
			if (!(A2oclPX9UJK != value))
			{
				return;
			}
			A2oclPX9UJK = value;
			OnPropertyChanged("ActiveCase");
			OnPropertyChanged("PlanWindowTitle");
			OnPropertyChanged("ThreeDWindowTitle");
			if (!HasValidResults)
			{
				if (FoundationEngine != null && FoundationEngine.IsSolved)
				{
					FoundationEngine.LM4Nvf63GYN(A2oclPX9UJK);
				}
				DCkcHtDjxdb?.Invoke();
			}
			else
			{
				MtHNdAdnQc8(A2oclPX9UJK);
			}
		}
	}

	public bool IsInspectorTabLoadsActive => JZjcxuubXlS == "loads";

	public bool IsForceWindX
	{
		get
		{
			return kHWc9IeuZlc == "windX";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "windX";
			}
			else
			{
				selectedForceComponent = ((!(kHWc9IeuZlc == "windX")) ? kHWc9IeuZlc : "none");
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceWindY
	{
		get
		{
			return kHWc9IeuZlc == "windY";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "windY";
			}
			else
			{
				selectedForceComponent = ((kHWc9IeuZlc == "windY") ? "none" : kHWc9IeuZlc);
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public string CaseType
	{
		get
		{
			return MnUclR3HbuP;
		}
		set
		{
			if (MnUclR3HbuP != value)
			{
				MnUclR3HbuP = value;
				OnPropertyChanged("CaseType");
				OnPropertyChanged("IsComboCaseType");
				OnPropertyChanged("IsSingleLoadCaseType");
				mlVhwXq74Hw();
			}
		}
	}

	public bool IsComboCaseType
	{
		get
		{
			return MnUclR3HbuP == "combo";
		}
		set
		{
			if (value)
			{
				CaseType = "combo";
			}
		}
	}

	public bool IsSingleLoadCaseType
	{
		get
		{
			return MnUclR3HbuP == "load";
		}
		set
		{
			if (value)
			{
				CaseType = "load";
			}
		}
	}

	public ObservableCollection<string> AvailableCaseItems
	{
		[CompilerGenerated]
		get
		{
			return DshclJBuYaP;
		}
	}

	public ObservableCollection<string> AvailableCombos
	{
		[CompilerGenerated]
		get
		{
			return BqXclDZGOvB;
		}
	}

	public ObservableCollection<HtRevitLoadCase> DisplayLoadCases
	{
		[CompilerGenerated]
		get
		{
			return ahfclbKgVmc;
		}
	}

	public ObservableCollection<HtRevitLoadCombination> DisplayLoadCombos
	{
		[CompilerGenerated]
		get
		{
			return pPeclvqn5Xq;
		}
	}

	public HtRevitLoadCombination? SelectedCombo
	{
		get
		{
			return pU2clBdCikE;
		}
		set
		{
			if (pU2clBdCikE != value)
			{
				pU2clBdCikE = value;
				OnPropertyChanged("SelectedCombo");
			}
		}
	}

	public bool? IsAllCombosRunSelected
	{
		get
		{
			return ipAclGNJ9kl;
		}
		set
		{
			bool valueOrDefault = value == true;
			if (ipAclGNJ9kl == valueOrDefault)
			{
				return;
			}
			ipAclGNJ9kl = valueOrDefault;
			OnPropertyChanged("IsAllCombosRunSelected");
			foreach (HtRevitLoadCombination displayLoadCombo in DisplayLoadCombos)
			{
				displayLoadCombo.IsRun = valueOrDefault;
			}
		}
	}

	public bool IsShowLoads
	{
		get
		{
			return dhuclhTQp4x;
		}
		set
		{
			if (dhuclhTQp4x != value)
			{
				dhuclhTQp4x = value;
				OnPropertyChanged("IsShowLoads");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowLoadValues
	{
		get
		{
			return ksmclwXamWD;
		}
		set
		{
			if (ksmclwXamWD != value)
			{
				ksmclwXamWD = value;
				OnPropertyChanged("IsShowLoadValues");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsModule3Loads => FaTcms6mnof == 3;

	public bool IsShowWallLocalAxes
	{
		get
		{
			return buoclQxLFP1;
		}
		set
		{
			buoclQxLFP1 = value;
			OnPropertyChanged("IsShowWallLocalAxes");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsDisplayTabLoads => IsInspectorTabLoadsActive;

	public bool IsShowLineLoads
	{
		get
		{
			return eOIcl6eJrlu;
		}
		set
		{
			if (eOIcl6eJrlu != value)
			{
				eOIcl6eJrlu = value;
				OnPropertyChanged("IsShowLineLoads");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowAreaLoads
	{
		get
		{
			return bl9clr3XhaI;
		}
		set
		{
			if (bl9clr3XhaI != value)
			{
				bl9clr3XhaI = value;
				OnPropertyChanged("IsShowAreaLoads");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowPointLoads
	{
		get
		{
			return CElclXa6mbY;
		}
		set
		{
			if (CElclXa6mbY != value)
			{
				CElclXa6mbY = value;
				OnPropertyChanged("IsShowPointLoads");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowWindLoads
	{
		get
		{
			return Cxdcl0SCEnG;
		}
		set
		{
			if (Cxdcl0SCEnG != value)
			{
				Cxdcl0SCEnG = value;
				OnPropertyChanged("IsShowWindLoads");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsDockTabCasesCombosActive => HlLcmIa7CI4 == "cases_combos";

	public ObservableCollection<string> MemberForcesComboFilterOptions
	{
		[CompilerGenerated]
		get
		{
			return jOGcl2dllf4;
		}
	}

	public string SelectedMemberForcesComboFilter
	{
		get
		{
			return jC6clfsJAV6;
		}
		set
		{
			if (jC6clfsJAV6 != value)
			{
				jC6clfsJAV6 = value;
				OnPropertyChanged("SelectedMemberForcesComboFilter");
				cm8NpvJiIjI();
			}
		}
	}

	public ObservableCollection<string> AvailableBeamUlsCombos
	{
		[CompilerGenerated]
		get
		{
			return AXuclIZJO3B;
		}
	}

	public ObservableCollection<string> AvailableBeamDeflectionCombos
	{
		[CompilerGenerated]
		get
		{
			return mBwclynUDry;
		}
	}

	public string SelectedBeamUlsCombo
	{
		get
		{
			return T30clSgVOx9;
		}
		set
		{
			if (T30clSgVOx9 != value)
			{
				T30clSgVOx9 = value;
				OnPropertyChanged("SelectedBeamUlsCombo");
			}
		}
	}

	public string SelectedBeamDeflectionCombo
	{
		get
		{
			return RL7clW2uCZ7;
		}
		set
		{
			if (RL7clW2uCZ7 != value)
			{
				RL7clW2uCZ7 = value;
				OnPropertyChanged("SelectedBeamDeflectionCombo");
			}
		}
	}

	public string SelectedColumnCustomCombo
	{
		get
		{
			return d4Pcl8M6hfm;
		}
		set
		{
			if (d4Pcl8M6hfm != value)
			{
				d4Pcl8M6hfm = value;
				OnPropertyChanged("SelectedColumnCustomCombo");
				OnPropertyChanged("SelectedColumnUlsModeDisplay");
			}
		}
	}

	public ObservableCollection<LoadComboItem> BeamSlsCombos
	{
		[CompilerGenerated]
		get
		{
			return SCIcl50Qg2x;
		}
	}

	public ObservableCollection<LoadComboItem> ColumnSlsCombos
	{
		[CompilerGenerated]
		get
		{
			return OFQcluPdpwg;
		}
	}

	public ObservableCollection<LoadComboItem> SlabSlsCombos
	{
		[CompilerGenerated]
		get
		{
			return CjEcl1B4icX;
		}
	}

	public ObservableCollection<LoadComboItem> CurrentCombos
	{
		get
		{
			string currentDesignElement;
			if (!(CurrentLimitState == "SLS"))
			{
				currentDesignElement = CurrentDesignElement;
				if (currentDesignElement != null)
				{
					switch (currentDesignElement.Length)
					{
					case 11:
						if (!(currentDesignElement == "COLUMN_WALL"))
						{
							break;
						}
						goto IL_0166;
					case 15:
						if (currentDesignElement == "FOUNDATION_BEAM")
						{
							return FoundationBeamDesignCombos;
						}
						break;
					case 10:
					{
						char c = currentDesignElement[0];
						if (c == 'F')
						{
							if (!(currentDesignElement == "FOUNDATION"))
							{
								break;
							}
							goto IL_01af;
						}
						if (c != 'S' || !(currentDesignElement == "STRIP_SLAB"))
						{
							break;
						}
						return StripSlabDesignCombos;
					}
					case 6:
						if (!(currentDesignElement == "COLUMN"))
						{
							break;
						}
						goto IL_0166;
					case 4:
						if (!(currentDesignElement == "SLAB"))
						{
							break;
						}
						return SlabDesignCombos;
					case 8:
						{
							if (!(currentDesignElement == "PILE_CAP"))
							{
								break;
							}
							goto IL_01af;
						}
						IL_01af:
						return PileCapDesignCombos;
						IL_0166:
						return ColumnDesignCombos;
					}
				}
				return BeamDesignCombos;
			}
			currentDesignElement = CurrentDesignElement;
			if (currentDesignElement != null)
			{
				switch (currentDesignElement.Length)
				{
				case 11:
					if (!(currentDesignElement == "COLUMN_WALL"))
					{
						break;
					}
					goto IL_0077;
				case 15:
					if (currentDesignElement == "FOUNDATION_BEAM")
					{
						return FoundationBeamSlsCombos;
					}
					break;
				case 10:
				{
					char c = currentDesignElement[0];
					if (c == 'F')
					{
						if (!(currentDesignElement == "FOUNDATION"))
						{
							break;
						}
						goto IL_00ba;
					}
					if (c != 'S' || !(currentDesignElement == "STRIP_SLAB"))
					{
						break;
					}
					return StripSlabSlsCombos;
				}
				case 6:
					if (!(currentDesignElement == "COLUMN"))
					{
						break;
					}
					goto IL_0077;
				case 4:
					if (currentDesignElement == "SLAB")
					{
						return SlabSlsCombos;
					}
					break;
				case 8:
					{
						if (!(currentDesignElement == "PILE_CAP"))
						{
							break;
						}
						goto IL_00ba;
					}
					IL_00ba:
					return PileCapSlsCombos;
					IL_0077:
					return ColumnSlsCombos;
				}
			}
			return BeamSlsCombos;
		}
	}

	public int CurrentSelectedComboCount
	{
		get
		{
			ObservableCollection<LoadComboItem> currentCombos = CurrentCombos;
			if (currentCombos != null)
			{
				return Enumerable.Count(currentCombos, (LoadComboItem c) => c.IsSelected);
			}
			return 0;
		}
	}

	public int CurrentTotalComboCount => CurrentCombos?.Count ?? 0;

	public ICommand SelectAllCurrentCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return w0Qcl76dmnb;
		}
		[CompilerGenerated]
		set
		{
			w0Qcl76dmnb = value;
		}
	}

	public ICommand DeselectAllCurrentCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return eWAclOA2sEp;
		}
		[CompilerGenerated]
		set
		{
			eWAclOA2sEp = value;
		}
	}

	public ICommand SelectAllColumnCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return oKBclq4ZL0H;
		}
		[CompilerGenerated]
		set
		{
			oKBclq4ZL0H = value;
		}
	}

	public ICommand DeselectAllColumnCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return vnVclg5Cvm4;
		}
		[CompilerGenerated]
		set
		{
			vnVclg5Cvm4 = value;
		}
	}

	public string SelectedColumnLongTermCombo
	{
		get
		{
			return IDccla4R1HM;
		}
		set
		{
			if (IDccla4R1HM != value)
			{
				IDccla4R1HM = value;
				OnPropertyChanged("SelectedColumnLongTermCombo");
			}
		}
	}

	public bool IsColumnLongTermCombo
	{
		get
		{
			return iuTcmaN046S == "COMBO";
		}
		set
		{
			if (value)
			{
				ColumnLongTermMode = "COMBO";
			}
		}
	}

	public string SelectedSlabUlsCombo
	{
		get
		{
			return XTbclKOQ59D;
		}
		set
		{
			if (XTbclKOQ59D != value)
			{
				XTbclKOQ59D = value;
				OnPropertyChanged("SelectedSlabUlsCombo");
			}
		}
	}

	public string SelectedSlabShortTermCombo
	{
		get
		{
			return yO9clE03SM2;
		}
		set
		{
			if (yO9clE03SM2 != value)
			{
				yO9clE03SM2 = value;
				GRucloHU1m9 = value;
				OnPropertyChanged("SelectedSlabShortTermCombo");
				OnPropertyChanged("SelectedSlabSlsCombo");
				OnPropertyChanged("CurrentSlsShortTermCombo");
			}
		}
	}

	public string SelectedSlabLongTermCombo
	{
		get
		{
			return CKScl4MynYr;
		}
		set
		{
			if (CKScl4MynYr != value)
			{
				CKScl4MynYr = value;
				OnPropertyChanged("SelectedSlabLongTermCombo");
				OnPropertyChanged("CurrentSlsLongTermCombo");
			}
		}
	}

	public string SelectedSlabSlsCombo
	{
		get
		{
			return yO9clE03SM2;
		}
		set
		{
			SelectedSlabShortTermCombo = value;
		}
	}

	public string SelectedColumnShortTermCombo
	{
		get
		{
			return JbAclkcHCQO;
		}
		set
		{
			if (JbAclkcHCQO != value)
			{
				JbAclkcHCQO = value;
				OnPropertyChanged("SelectedColumnShortTermCombo");
				OnPropertyChanged("CurrentSlsShortTermCombo");
			}
		}
	}

	public ObservableCollection<string> AvailableCurrentSlsCombos
	{
		get
		{
			ObservableCollection<string> observableCollection = new ObservableCollection<string>();
			List<string> list = new List<string>();
			if (CurrentCombos == null || !(CurrentLimitState == "SLS"))
			{
				foreach (LoadComboItem beamSlsCombo in BeamSlsCombos)
				{
					list.Add(beamSlsCombo.Name);
				}
			}
			else
			{
				foreach (LoadComboItem currentCombo in CurrentCombos)
				{
					list.Add(currentCombo.Name);
				}
			}
			if (list.Count == 0)
			{
				list = (from c in Engine.RevitCombinations.Where((HtRevitLoadCombination c) =>
					{
						if (c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
						return c.Type != null && c.Type.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0;
					})
					select c.Name).ToList();
			}
			if (list.Count == 0)
			{
				FemSolverModel? femModel = Engine.FemModel;
				if (femModel != null && femModel.Combinations.Count > 0)
				{
					list = Engine.FemModel.Combinations.Keys.Where((string k) => k.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || k.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase)).ToList();
				}
			}
			if (list.Count == 0)
			{
				list.Add("TTTX_TTTT");
				list.Add("TTTX_TTDH");
			}
			foreach (string item in list.Distinct(StringComparer.OrdinalIgnoreCase))
			{
				observableCollection.Add(item);
			}
			return observableCollection;
		}
	}

	public string CurrentSlsShortTermCombo
	{
		get
		{
			string currentDesignElement = CurrentDesignElement;
			if (currentDesignElement != null)
			{
				switch (currentDesignElement.Length)
				{
				case 11:
					if (!(currentDesignElement == "COLUMN_WALL"))
					{
						break;
					}
					goto IL_0024;
				case 10:
				{
					char c = currentDesignElement[0];
					if (c == 'F')
					{
						if (!(currentDesignElement == "FOUNDATION"))
						{
							break;
						}
						goto IL_0050;
					}
					if (c == 'S' && currentDesignElement == "STRIP_SLAB")
					{
						return SelectedStripSlabShortTermCombo;
					}
					break;
				}
				case 8:
					if (!(currentDesignElement == "PILE_CAP"))
					{
						break;
					}
					goto IL_0050;
				case 15:
					if (currentDesignElement == "FOUNDATION_BEAM")
					{
						return SelectedFoundationBeamShortTermCombo;
					}
					break;
				case 4:
					if (currentDesignElement == "SLAB")
					{
						return SelectedSlabShortTermCombo;
					}
					break;
				case 6:
					{
						if (!(currentDesignElement == "COLUMN"))
						{
							break;
						}
						goto IL_0024;
					}
					IL_0024:
					return SelectedColumnShortTermCombo;
					IL_0050:
					return SelectedFoundationShortTermCombo;
				}
			}
			return SelectedBeamDeflectionCombo;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				switch (CurrentDesignElement)
				{
				case "SLAB":
					SelectedSlabShortTermCombo = value;
					break;
				default:
					SelectedBeamDeflectionCombo = value;
					break;
				case "STRIP_SLAB":
					SelectedStripSlabShortTermCombo = value;
					break;
				case "PILE_CAP":
				case "FOUNDATION":
					SelectedFoundationShortTermCombo = value;
					break;
				case "COLUMN_WALL":
				case "COLUMN":
					SelectedColumnShortTermCombo = value;
					break;
				case "FOUNDATION_BEAM":
					SelectedFoundationBeamShortTermCombo = value;
					break;
				}
				OnPropertyChanged("CurrentSlsShortTermCombo");
			}
		}
	}

	public string CurrentSlsLongTermCombo
	{
		get
		{
			string currentDesignElement = CurrentDesignElement;
			if (currentDesignElement != null)
			{
				switch (currentDesignElement.Length)
				{
				case 8:
					if (!(currentDesignElement == "PILE_CAP"))
					{
						break;
					}
					goto IL_0024;
				case 11:
					if (!(currentDesignElement == "COLUMN_WALL"))
					{
						break;
					}
					goto IL_0030;
				case 10:
				{
					char c = currentDesignElement[0];
					if (c == 'F')
					{
						if (!(currentDesignElement == "FOUNDATION"))
						{
							break;
						}
						goto IL_0024;
					}
					if (c != 'S' || !(currentDesignElement == "STRIP_SLAB"))
					{
						break;
					}
					return SelectedStripSlabLongTermCombo;
				}
				case 6:
					if (!(currentDesignElement == "COLUMN"))
					{
						break;
					}
					goto IL_0030;
				case 15:
					if (currentDesignElement == "FOUNDATION_BEAM")
					{
						return SelectedFoundationBeamLongTermCombo;
					}
					break;
				case 4:
					{
						if (currentDesignElement == "SLAB")
						{
							return SelectedSlabLongTermCombo;
						}
						break;
					}
					IL_0024:
					return SelectedFoundationLongTermCombo;
					IL_0030:
					return SelectedColumnLongTermCombo;
				}
			}
			return SelectedBeamCrackCombo;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				switch (CurrentDesignElement)
				{
				default:
					SelectedBeamCrackCombo = value;
					break;
				case "FOUNDATION_BEAM":
					SelectedFoundationBeamLongTermCombo = value;
					break;
				case "PILE_CAP":
				case "FOUNDATION":
					SelectedFoundationLongTermCombo = value;
					break;
				case "STRIP_SLAB":
					SelectedStripSlabLongTermCombo = value;
					break;
				case "SLAB":
					SelectedSlabLongTermCombo = value;
					break;
				case "COLUMN_WALL":
				case "COLUMN":
					SelectedColumnLongTermCombo = value;
					break;
				}
				OnPropertyChanged("CurrentSlsLongTermCombo");
			}
		}
	}

	public ICommand DefineLoadCasesCommand
	{
		[CompilerGenerated]
		get
		{
			return uNCclAFoW3e;
		}
	}

	public ICommand DefineLoadCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return FdvclFtiTVM;
		}
	}

	public ICommand SelectDefaultTcvnCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return g97clY0SMeZ;
		}
		[CompilerGenerated]
		private set
		{
			g97clY0SMeZ = value;
		}
	}

	public ICommand ToggleShowLoadsCommand
	{
		[CompilerGenerated]
		get
		{
			return sARcldODw9s;
		}
	}

	public ICommand ToggleShowLoadValuesCommand
	{
		[CompilerGenerated]
		get
		{
			return MuoclpAKWjJ;
		}
	}

	public ICommand GenerateTcvnCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return B7bcltaaF8k;
		}
	}

	public ICommand OpenLoadCombosDialogCommand
	{
		[CompilerGenerated]
		get
		{
			return fX3clz8HvN3;
		}
	}

	public ICommand AddComboCommand
	{
		[CompilerGenerated]
		get
		{
			return pOscMVaDZeH;
		}
	}

	public ICommand DeleteComboCommand
	{
		[CompilerGenerated]
		get
		{
			return nvkcMno62Ff;
		}
	}

	public ICommand ToggleCaseTypeCommand
	{
		[CompilerGenerated]
		get
		{
			return GhGcMsSqevm;
		}
	}

	public ICommand SetSelfWeightCaseCommand
	{
		[CompilerGenerated]
		get
		{
			return raScMHinXH7;
		}
	}

	public ICommand CalculateWindCommand
	{
		[CompilerGenerated]
		get
		{
			return o86cMUNQklu;
		}
	}

	public ICommand ApplyWindCommand
	{
		[CompilerGenerated]
		get
		{
			return p0ScMLkGZW3;
		}
	}

	public ICommand RunAutoWindPipelineCommand
	{
		[CompilerGenerated]
		get
		{
			return sKKcMCImcws;
		}
	}

	public ICommand ExportWindToEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return JfhcMifWblx;
		}
	}

	public ICommand CopyWindTableForEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return gh8cMer48ms;
		}
	}

	public ICommand OpenWindLoadToolCommand
	{
		[CompilerGenerated]
		get
		{
			return QHocMlU5NPQ;
		}
	}

	public ICommand ExportWindExcelReportCommand
	{
		[CompilerGenerated]
		get
		{
			return LXccMMQX6br;
		}
	}

	public ICommand AssignSelectedBeamsToWindGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return ceTcM9iFu0g;
		}
	}

	public ICommand AutoDetectWindBoundaryBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return pZdcMxwEUq1;
		}
	}

	public ICommand ClearWindBoundaryGroupsCommand
	{
		[CompilerGenerated]
		get
		{
			return JXxcMmw5qTT;
		}
	}

	public ICommand SelectWindBoundaryBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return YE1cMjL7Pb0;
		}
	}

	public ICommand ApplyWindToPerimeterBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return ps6cMNSE1Bk;
		}
	}

	public ICommand CreateFourWindCasesCommand
	{
		[CompilerGenerated]
		get
		{
			return xobcMcKlufv;
		}
	}

	public ICommand AssignWindLoadsToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return wZQcMTyvNKX;
		}
	}

	public ICommand AddLoadCaseCommand
	{
		[CompilerGenerated]
		get
		{
			return YSdcM3EpI6o;
		}
	}

	public ICommand DeleteLoadCaseCommand
	{
		[CompilerGenerated]
		get
		{
			return HEbcMZ1W6GY;
		}
	}

	public ICommand ReloadRevitLoadCasesCommand
	{
		[CompilerGenerated]
		get
		{
			return mbAcMPpoCOL;
		}
	}

	public ICommand ToggleStairLoadCalculatorCommand
	{
		[CompilerGenerated]
		get
		{
			return KOScMR33gsx;
		}
	}

	public ICommand ApplyStairLoadToSelectedBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return ROscMJwHl8H;
		}
	}

	public ICommand ApplyBeamLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return EoccMDV733p;
		}
	}

	public ICommand ApplyFloorLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return HjWcMb8LVf1;
		}
	}

	public ICommand ApplyFloorComboLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return NcmcMvQMt1J;
		}
	}

	public bool IsLoadToolActive
	{
		get
		{
			if (vNTcjQnOxPq == "load" || vNTcjQnOxPq == "loadFrame")
			{
				return true;
			}
			return vNTcjQnOxPq == "loadShell";
		}
	}

	public bool IsDrawWallActive => vNTcjQnOxPq == "drawWall";

	public bool IsLoadFrameActive
	{
		get
		{
			if (IsLoadToolActive)
			{
				if (!(LoadPlacementMode == "Frame"))
				{
					return vNTcjQnOxPq == "loadFrame";
				}
				return true;
			}
			return false;
		}
	}

	public bool IsLoadShellActive
	{
		get
		{
			if (IsLoadToolActive)
			{
				if (LoadPlacementMode == "Shell")
				{
					return true;
				}
				return vNTcjQnOxPq == "loadShell";
			}
			return false;
		}
	}

	public string LoadPlacementMode
	{
		get
		{
			return a5JcMB0oelb;
		}
		set
		{
			if (a5JcMB0oelb != value)
			{
				a5JcMB0oelb = value ?? "Frame";
				OnPropertyChanged("LoadPlacementMode");
				OnPropertyChanged("IsLoadFrameMode");
				OnPropertyChanged("IsLoadShellMode");
				F6TNpXbH95a();
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsLoadFrameMode => a5JcMB0oelb == "Frame";

	public bool IsLoadShellMode => a5JcMB0oelb == "Shell";

	public string WallThickness
	{
		[CompilerGenerated]
		get
		{
			return IaBcMGXRk71;
		}
		[CompilerGenerated]
		set
		{
			IaBcMGXRk71 = value;
		}
	}

	public string WallPierLabel
	{
		[CompilerGenerated]
		get
		{
			return EtMcMhP8hev;
		}
		[CompilerGenerated]
		set
		{
			EtMcMhP8hev = value;
		}
	}

	public string WallConcreteGrade
	{
		[CompilerGenerated]
		get
		{
			return uAscMwDedfQ;
		}
		[CompilerGenerated]
		set
		{
			uAscMwDedfQ = value;
		}
	}

	public string FrameLoadCase
	{
		get
		{
			return eRAcMQcakT6;
		}
		set
		{
			if (eRAcMQcakT6 != value)
			{
				eRAcMQcakT6 = value;
				OnPropertyChanged("FrameLoadCase");
			}
		}
	}

	public string FrameLoadDirection
	{
		[CompilerGenerated]
		get
		{
			return EbAcM6rKRU7;
		}
		[CompilerGenerated]
		set
		{
			EbAcM6rKRU7 = value;
		}
	}

	public double FrameLoadUniformQ
	{
		[CompilerGenerated]
		get
		{
			return irQcMrekkHE;
		}
		[CompilerGenerated]
		set
		{
			irQcMrekkHE = value;
		}
	}

	public string FrameLoadMode
	{
		[CompilerGenerated]
		get
		{
			return EZZcMX94FQj;
		}
		[CompilerGenerated]
		set
		{
			EZZcMX94FQj = value;
		}
	}

	public string ShellLoadCase
	{
		get
		{
			return CK4cM0CySCq;
		}
		set
		{
			if (CK4cM0CySCq != value)
			{
				CK4cM0CySCq = value;
				OnPropertyChanged("ShellLoadCase");
			}
		}
	}

	public double ShellLoadPressureP
	{
		[CompilerGenerated]
		get
		{
			return dZ6cM2gRYV7;
		}
		[CompilerGenerated]
		set
		{
			dZ6cM2gRYV7 = value;
		}
	}

	public double FrameLoadValue => FrameLoadUniformQ;

	public double ShellAreaLoadValue => ShellLoadPressureP;

	public ObservableCollection<string> AvailableLoadCaseNames
	{
		[CompilerGenerated]
		get
		{
			return wR4cMfTbyQm;
		}
	}

	public ObservableCollection<AnalyticalWallLoadConfig> WallConfigs
	{
		get
		{
			return jmncMIsfdMV;
		}
		set
		{
			jmncMIsfdMV = value;
			OnPropertyChanged("WallConfigs");
		}
	}

	public AnalyticalWallLoadConfig? SelectedWallConfig
	{
		get
		{
			return GrDcMy96Wm3;
		}
		set
		{
			if (GrDcMy96Wm3 != value)
			{
				GrDcMy96Wm3 = value;
				OnPropertyChanged("SelectedWallConfig");
				kqaNdubsP1y();
			}
		}
	}

	public double WallHeight
	{
		get
		{
			return LFvcMSFYyw1;
		}
		set
		{
			LFvcMSFYyw1 = value;
			OnPropertyChanged("WallHeight");
			kqaNdubsP1y();
		}
	}

	public double WallBeamSubHeight
	{
		get
		{
			return HRjcMWo0VFe;
		}
		set
		{
			HRjcMWo0VFe = value;
			OnPropertyChanged("WallBeamSubHeight");
			kqaNdubsP1y();
		}
	}

	public double WallDoorRatio
	{
		get
		{
			return iEccM8tDXle;
		}
		set
		{
			iEccM8tDXle = value;
			OnPropertyChanged("WallDoorRatio");
			kqaNdubsP1y();
		}
	}

	public bool IsPartialBeamLoad
	{
		get
		{
			return DjXcM5OuIwh;
		}
		set
		{
			DjXcM5OuIwh = value;
			OnPropertyChanged("IsPartialBeamLoad");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public double PartialLoadStartOffset
	{
		get
		{
			return UuGcMuQOXuA;
		}
		set
		{
			UuGcMuQOXuA = value;
			OnPropertyChanged("PartialLoadStartOffset");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public double PartialLoadLength
	{
		get
		{
			return Uh2cM1UGWll;
		}
		set
		{
			Uh2cM1UGWll = value;
			OnPropertyChanged("PartialLoadLength");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public ObservableCollection<DeadLoadConfig> FloorConfigs
	{
		get
		{
			return JG5cM7VK9rZ;
		}
		set
		{
			JG5cM7VK9rZ = value;
			OnPropertyChanged("FloorConfigs");
		}
	}

	public DeadLoadConfig? SelectedFloorConfig
	{
		get
		{
			return CRscMOQpMlH;
		}
		set
		{
			if (CRscMOQpMlH != value)
			{
				CRscMOQpMlH = value;
				OnPropertyChanged("SelectedFloorConfig");
				OnPropertyChanged("FloorDeadLoadValue");
				OnPropertyChanged("FloorLiveLoadValue");
				OnPropertyChanged("FloorTotalLoadValue");
				if (CRscMOQpMlH != null)
				{
					ShellLoadPressureP = Math.Round((CRscMOQpMlH.TongHoatTaiTT <= 0.0) ? 2.4 : CRscMOQpMlH.TongHoatTaiTT, 2);
					OnPropertyChanged("ShellLoadPressureP");
				}
			}
		}
	}

	public double FloorDeadLoadValue
	{
		get
		{
			if (SelectedFloorConfig == null)
			{
				return 1.5;
			}
			return Math.Round(SelectedFloorConfig.TongTinhTaiTT, 2);
		}
	}

	public double FloorLiveLoadValue
	{
		get
		{
			if (SelectedFloorConfig == null)
			{
				return 2.0;
			}
			return Math.Round(SelectedFloorConfig.TongHoatTaiTT, 2);
		}
	}

	public double FloorTotalLoadValue
	{
		get
		{
			if (SelectedFloorConfig == null)
			{
				return 3.5;
			}
			return Math.Round(SelectedFloorConfig.TongTaiTT, 2);
		}
	}

	public bool IsFloorComboMode
	{
		get
		{
			return P0jcMqNOZnA;
		}
		set
		{
			if (P0jcMqNOZnA != value)
			{
				P0jcMqNOZnA = value;
				OnPropertyChanged("IsFloorComboMode");
				OnPropertyChanged("IsFloorSingleMode");
			}
		}
	}

	public bool IsFloorSingleMode => !P0jcMqNOZnA;

	public bool IsWallThicknessTVisible
	{
		get
		{
			if (SelectedModalShapeType == HtSectionShapeType.SteelPipe || SelectedModalShapeType == HtSectionShapeType.SteelAngle)
			{
				return true;
			}
			return SelectedModalShapeType == HtSectionShapeType.SteelDoubleAngle;
		}
	}

	public ICommand SetLoadPlacementModeCommand
	{
		[CompilerGenerated]
		get
		{
			return uXLcMgpGWuP;
		}
		[CompilerGenerated]
		private set
		{
			uXLcMgpGWuP = value;
		}
	}

	public ICommand SetBeamLoadModeCommand
	{
		[CompilerGenerated]
		get
		{
			return FxdcMaEp1kl;
		}
		[CompilerGenerated]
		private set
		{
			FxdcMaEp1kl = value;
		}
	}

	public ICommand SetFloorLoadModeCommand
	{
		[CompilerGenerated]
		get
		{
			return il0cMKoo4gQ;
		}
		[CompilerGenerated]
		private set
		{
			il0cMKoo4gQ = value;
		}
	}

	public ICommand SetShellLoadPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return MZccMEfGR9a;
		}
		[CompilerGenerated]
		private set
		{
			MZccMEfGR9a = value;
		}
	}

	public ICommand LoadSessionFromRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return ukVcM4fN3pN;
		}
		[CompilerGenerated]
		private set
		{
			ukVcM4fN3pN = value;
		}
	}

	public List<string> FemLoadCases
	{
		get
		{
			FemSolverModel? femModel = Engine.FemModel;
			object obj;
			if (femModel != null)
			{
				obj = (from l in femModel.Loads
					select l.Case into c
					where !string.IsNullOrEmpty(c)
					select c).Distinct().ToList();
				if (obj != null)
				{
					goto IL_0078;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<string>();
			goto IL_0078;
			IL_0078:
			return (List<string>)obj;
		}
	}

	public ObservableCollection<HtStoryMass> StoryMassItems
	{
		[CompilerGenerated]
		get
		{
			return MpUcMojSVbq;
		}
	}

	public ObservableCollection<WindProvince> WindProvinces
	{
		[CompilerGenerated]
		get
		{
			return W1ocMk39vua;
		}
	}

	public ObservableCollection<WindLocationInfo> WindLocations
	{
		[CompilerGenerated]
		get
		{
			return eOJcMAiISE5;
		}
	}

	public ObservableCollection<WindTerrainCategory> WindTerrains
	{
		[CompilerGenerated]
		get
		{
			return BdwcMFKIgQB;
		}
	}

	public WindProvince? SelectedWindProvince
	{
		get
		{
			return VJUcMYg4RGS;
		}
		set
		{
			if (VJUcMYg4RGS == value)
			{
				return;
			}
			VJUcMYg4RGS = value;
			OnPropertyChanged("SelectedWindProvince");
			WindLocations.Clear();
			if (VJUcMYg4RGS == null)
			{
				return;
			}
			foreach (WindLocationInfo location in VJUcMYg4RGS.Locations)
			{
				WindLocations.Add(location);
			}
			SelectedWindLocation = WindLocations.FirstOrDefault();
		}
	}

	public WindLocationInfo? SelectedWindLocation
	{
		get
		{
			return x4YcMdZQcVr;
		}
		set
		{
			if (x4YcMdZQcVr != value)
			{
				x4YcMdZQcVr = value;
				OnPropertyChanged("SelectedWindLocation");
				if (x4YcMdZQcVr != null)
				{
					WindZone = x4YcMdZQcVr.Zone;
					WindW0 = (double)x4YcMdZQcVr.Wo / 100.0;
					WindV3s50 = x4YcMdZQcVr.V3s50;
				}
			}
		}
	}

	public WindTerrainCategory? SelectedWindTerrain
	{
		get
		{
			return nKqcMphv5XB;
		}
		set
		{
			if (nKqcMphv5XB != value)
			{
				nKqcMphv5XB = value;
				OnPropertyChanged("SelectedWindTerrain");
			}
		}
	}

	public ObservableCollection<string> AvailableWindLoadCases
	{
		[CompilerGenerated]
		get
		{
			return HeKcMtXP6HF;
		}
	}

	public string? SelectedWindCaseX
	{
		get
		{
			return kdvcMzGo3sW;
		}
		set
		{
			if (kdvcMzGo3sW != value)
			{
				kdvcMzGo3sW = value;
				OnPropertyChanged("SelectedWindCaseX");
			}
		}
	}

	public string? SelectedWindCaseY
	{
		get
		{
			return lO2c9Va9Nhe;
		}
		set
		{
			if (lO2c9Va9Nhe != value)
			{
				lO2c9Va9Nhe = value;
				OnPropertyChanged("SelectedWindCaseY");
			}
		}
	}

	public string? SelectedWindCaseXPlus
	{
		get
		{
			return ueBc9na4gO6;
		}
		set
		{
			if (ueBc9na4gO6 != value)
			{
				ueBc9na4gO6 = value;
				OnPropertyChanged("SelectedWindCaseXPlus");
			}
		}
	}

	public string? SelectedWindCaseXMinus
	{
		get
		{
			return xc1c9svOtlw;
		}
		set
		{
			if (xc1c9svOtlw != value)
			{
				xc1c9svOtlw = value;
				OnPropertyChanged("SelectedWindCaseXMinus");
			}
		}
	}

	public string? SelectedWindCaseYPlus
	{
		get
		{
			return V3Fc9HOwTCs;
		}
		set
		{
			if (V3Fc9HOwTCs != value)
			{
				V3Fc9HOwTCs = value;
				OnPropertyChanged("SelectedWindCaseYPlus");
			}
		}
	}

	public string? SelectedWindCaseYMinus
	{
		get
		{
			return IrQc9Uj4OCT;
		}
		set
		{
			if (IrQc9Uj4OCT != value)
			{
				IrQc9Uj4OCT = value;
				OnPropertyChanged("SelectedWindCaseYMinus");
			}
		}
	}

	public string WindZone
	{
		get
		{
			return MZuc9LpJt8X;
		}
		set
		{
			MZuc9LpJt8X = value;
			OnPropertyChanged("WindZone");
		}
	}

	public double WindW0
	{
		get
		{
			return bZqc9CUmOAq;
		}
		set
		{
			bZqc9CUmOAq = value;
			OnPropertyChanged("WindW0");
		}
	}

	public double WindV3s50
	{
		get
		{
			return TNIc9iIwiS7;
		}
		set
		{
			TNIc9iIwiS7 = value;
			OnPropertyChanged("WindV3s50");
		}
	}

	public double WindTotalFx
	{
		get
		{
			return HaTc9eXbvJZ;
		}
		set
		{
			HaTc9eXbvJZ = value;
			OnPropertyChanged("WindTotalFx");
		}
	}

	public double WindTotalFy
	{
		get
		{
			return s0oc9le27sb;
		}
		set
		{
			s0oc9le27sb = value;
			OnPropertyChanged("WindTotalFy");
		}
	}

	public string WindStatusSummary
	{
		get
		{
			return HKQc9MvnbaN;
		}
		set
		{
			HKQc9MvnbaN = value;
			OnPropertyChanged("WindStatusSummary");
		}
	}

	public int WindAssignMode
	{
		get
		{
			return CU9c99Rrebu;
		}
		set
		{
			if (CU9c99Rrebu != value)
			{
				CU9c99Rrebu = value;
				OnPropertyChanged("WindAssignMode");
				OnPropertyChanged("IsAssignWindToPerimeterBeams");
				OnPropertyChanged("IsAssignWindToCenter");
				OnPropertyChanged("WindAssignModeText");
			}
		}
	}

	public bool IsAssignWindToPerimeterBeams
	{
		get
		{
			return CU9c99Rrebu == 0;
		}
		set
		{
			if (value)
			{
				WindAssignMode = 0;
			}
		}
	}

	public bool IsAssignWindToCenter
	{
		get
		{
			return CU9c99Rrebu == 1;
		}
		set
		{
			if (value)
			{
				WindAssignMode = 1;
			}
		}
	}

	public string WindAssignModeText
	{
		get
		{
			if (CU9c99Rrebu != 0)
			{
				return "Vào tâm CM";
			}
			return "Dầm biên";
		}
	}

	public string WindReductionFactorX
	{
		get
		{
			return loAc9xjygQo;
		}
		set
		{
			if (loAc9xjygQo != value)
			{
				loAc9xjygQo = value;
				OnPropertyChanged("WindReductionFactorX");
				OnPropertyChanged("WindReductionFactorXValue");
			}
		}
	}

	public string WindReductionFactorY
	{
		get
		{
			return FIyc9mMdafL;
		}
		set
		{
			if (FIyc9mMdafL != value)
			{
				FIyc9mMdafL = value;
				OnPropertyChanged("WindReductionFactorY");
				OnPropertyChanged("WindReductionFactorYValue");
			}
		}
	}

	public double WindReductionFactorXValue => LbCNFth6ERj(WindReductionFactorX);

	public double WindReductionFactorYValue => LbCNFth6ERj(WindReductionFactorY);

	public int WindGroupXMinusCount
	{
		get
		{
			HtFemEngine engine = Engine;
			int? num;
			if (engine != null)
			{
				List<HtBeam> beams = engine.Beams;
				num = ((beams != null) ? new int?(Enumerable.Count(beams, (HtBeam b) => b.WindBoundaryGroup == "X_Minus" || b.WindBoundaryGroup == "X_Windward")) : ((int?)null));
			}
			else
			{
				num = null;
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public int WindGroupXPlusCount
	{
		get
		{
			HtFemEngine engine = Engine;
			int? num;
			if (engine != null)
			{
				List<HtBeam> beams = engine.Beams;
				num = ((beams == null) ? ((int?)null) : new int?(Enumerable.Count(beams, (HtBeam b) => b.WindBoundaryGroup == "X_Plus" || b.WindBoundaryGroup == "X_Leeward")));
			}
			else
			{
				num = null;
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public int WindGroupYMinusCount
	{
		get
		{
			HtFemEngine engine = Engine;
			int? num;
			if (engine != null)
			{
				List<HtBeam> beams = engine.Beams;
				num = ((beams == null) ? ((int?)null) : new int?(Enumerable.Count(beams, (HtBeam b) => b.WindBoundaryGroup == "Y_Minus" || b.WindBoundaryGroup == "Y_Windward")));
			}
			else
			{
				num = null;
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public int WindGroupYPlusCount
	{
		get
		{
			HtFemEngine engine = Engine;
			int? num;
			if (engine != null)
			{
				List<HtBeam> beams = engine.Beams;
				num = ((beams != null) ? new int?(Enumerable.Count(beams, (HtBeam b) => b.WindBoundaryGroup == "Y_Plus" || b.WindBoundaryGroup == "Y_Leeward")) : ((int?)null));
			}
			else
			{
				num = null;
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public int WindGroupTotalCount => WindGroupXMinusCount + WindGroupXPlusCount + WindGroupYMinusCount + WindGroupYPlusCount;

	public int WindGroupXWindwardCount => WindGroupXMinusCount;

	public int WindGroupXLeewardCount => WindGroupXPlusCount;

	public int WindGroupYWindwardCount => WindGroupYMinusCount;

	public int WindGroupYLeewardCount => WindGroupYPlusCount;

	public string WindBoundaryGroupSummary => $"Biên: X-({WindGroupXMinusCount}), X+({WindGroupXPlusCount}), Y-({WindGroupYMinusCount}), Y+({WindGroupYPlusCount})";

	public HtLevel? SelectedWindBaseLevel
	{
		get
		{
			return J4kc9jq0ysA ?? AvailableStories.FirstOrDefault((HtLevel l) => l.Elevation >= 0.0) ?? AvailableStories.FirstOrDefault();
		}
		set
		{
			if (J4kc9jq0ysA != value)
			{
				J4kc9jq0ysA = value;
				OnPropertyChanged("SelectedWindBaseLevel");
				OnPropertyChanged("SelectedWindBaseElevation");
				CbdNpnYJ4E8();
			}
		}
	}

	public double SelectedWindBaseElevation => SelectedWindBaseLevel?.Elevation ?? 0.0;

	public HtRevitLoadCase? SelectedDisplayLoadCase
	{
		get
		{
			return Ha6c9NCBcP4;
		}
		set
		{
			if (Ha6c9NCBcP4 != value)
			{
				Ha6c9NCBcP4 = value;
				OnPropertyChanged("SelectedDisplayLoadCase");
			}
		}
	}

	public bool IsStairLoadCalculatorVisible
	{
		get
		{
			return mtTc9cnjyMI;
		}
		set
		{
			if (mtTc9cnjyMI != value)
			{
				mtTc9cnjyMI = value;
				OnPropertyChanged("IsStairLoadCalculatorVisible");
			}
		}
	}

	public double StairWidth
	{
		get
		{
			return zDTc9TMJu5c;
		}
		set
		{
			double num = Math.Max(0.5, value);
			if (Math.Abs(zDTc9TMJu5c - num) > 0.0001)
			{
				zDTc9TMJu5c = num;
				OnPropertyChanged("StairWidth");
				OnPropertyChanged("StairEquivalentBeamLoad");
				OnPropertyChanged("StairTotalReaction");
				OnPropertyChanged("StairCalculationSummary");
			}
		}
	}

	public double StairSpanLength
	{
		get
		{
			return iBic93H75qG;
		}
		set
		{
			double num = Math.Max(0.5, value);
			if (Math.Abs(iBic93H75qG - num) > 0.0001)
			{
				iBic93H75qG = num;
				OnPropertyChanged("StairSpanLength");
				OnPropertyChanged("StairEquivalentBeamLoad");
				OnPropertyChanged("StairTotalReaction");
				OnPropertyChanged("StairCalculationSummary");
			}
		}
	}

	public double StairFloorHeight
	{
		get
		{
			return syAc9ZKGOS5;
		}
		set
		{
			double num = Math.Max(1.0, value);
			if (Math.Abs(syAc9ZKGOS5 - num) > 0.0001)
			{
				syAc9ZKGOS5 = num;
				OnPropertyChanged("StairFloorHeight");
				OnPropertyChanged("StairEquivalentBeamLoad");
				OnPropertyChanged("StairTotalReaction");
				OnPropertyChanged("StairCalculationSummary");
			}
		}
	}

	public double StairSlabThickness
	{
		get
		{
			return HJ1c9PLhEQy;
		}
		set
		{
			double num = Math.Max(0.06, value);
			if (Math.Abs(HJ1c9PLhEQy - num) > 0.0001)
			{
				HJ1c9PLhEQy = num;
				OnPropertyChanged("StairSlabThickness");
				OnPropertyChanged("StairEquivalentBeamLoad");
				OnPropertyChanged("StairTotalReaction");
				OnPropertyChanged("StairCalculationSummary");
			}
		}
	}

	public double StairStepRise
	{
		get
		{
			return vpTc9RmbTbA;
		}
		set
		{
			double num = Math.Max(0.08, value);
			if (Math.Abs(vpTc9RmbTbA - num) > 0.0001)
			{
				vpTc9RmbTbA = num;
				OnPropertyChanged("StairStepRise");
				OnPropertyChanged("StairEquivalentBeamLoad");
				OnPropertyChanged("StairTotalReaction");
				OnPropertyChanged("StairCalculationSummary");
			}
		}
	}

	public double StairFinishLoad
	{
		get
		{
			return Cobc9JUnGag;
		}
		set
		{
			double num = Math.Max(0.0, value);
			if (Math.Abs(Cobc9JUnGag - num) > 0.0001)
			{
				Cobc9JUnGag = num;
				OnPropertyChanged("StairFinishLoad");
				OnPropertyChanged("StairEquivalentBeamLoad");
				OnPropertyChanged("StairTotalReaction");
				OnPropertyChanged("StairCalculationSummary");
			}
		}
	}

	public double StairLiveLoad
	{
		get
		{
			return KFZc9DXkMDu;
		}
		set
		{
			double num = Math.Max(0.0, value);
			if (Math.Abs(KFZc9DXkMDu - num) > 0.0001)
			{
				KFZc9DXkMDu = num;
				OnPropertyChanged("StairLiveLoad");
				OnPropertyChanged("StairEquivalentBeamLoad");
				OnPropertyChanged("StairTotalReaction");
				OnPropertyChanged("StairCalculationSummary");
			}
		}
	}

	public string StairTargetCase
	{
		get
		{
			return Iddc9bOnNUs;
		}
		set
		{
			if (Iddc9bOnNUs != value)
			{
				Iddc9bOnNUs = value;
				OnPropertyChanged("StairTargetCase");
			}
		}
	}

	public double StairEquivalentBeamLoad
	{
		get
		{
			double d = Math.Atan2(syAc9ZKGOS5 / 2.0, Math.Max(iBic93H75qG, 0.1));
			double num = Math.Max(0.1, Math.Cos(d));
			double num2 = 25.0 * HJ1c9PLhEQy / num * 1.1;
			double num3 = 0.5 * vpTc9RmbTbA * 18.0 * 1.1;
			double num4 = Cobc9JUnGag * 1.2;
			double num5 = KFZc9DXkMDu * 1.2;
			double num6 = num2 + num3 + num4 + num5;
			return Math.Round(0.5 * num6 * iBic93H75qG, 2);
		}
	}

	public string StairCalculationSummary
	{
		get
		{
			double num = syAc9ZKGOS5 / 2.0;
			double value = Math.Atan2(num, Math.Max(iBic93H75qG, 0.1)) * 180.0 / Math.PI;
			return $"Doc ve thang: {value:F1}° (hv={num:F2}m, L={iBic93H75qG:F2}m)\nTai tuong duong tren dam do: q = {StairEquivalentBeamLoad:F2} kN/m\nTong phan luc 1 dau ve (B={zDTc9TMJu5c:F2}m): R = {StairTotalReaction:F2} kN";
		}
	}

	public bool IsFinderOpen
	{
		get
		{
			return vvxc9BNd7Pn;
		}
		set
		{
			vvxc9BNd7Pn = value;
			OnPropertyChanged("IsFinderOpen");
		}
	}

	public string FinderSearch
	{
		get
		{
			return LWFc9GCHkbe;
		}
		set
		{
			LWFc9GCHkbe = value ?? "";
			OnPropertyChanged("FinderSearch");
			OnPropertyChanged("FinderItems");
		}
	}

	public IEnumerable<FemModelIssue> FinderItems => oe5c9voN0oG.Where((FemModelIssue femModelIssue_1) => string.IsNullOrWhiteSpace(FinderSearch) || $"{femModelIssue_1.ElementId} {femModelIssue_1.Name} {femModelIssue_1.Kind} {femModelIssue_1.Story} {femModelIssue_1.NodeNumber} {femModelIssue_1.Issue}".IndexOf(FinderSearch.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);

	public FemModelIssue? SelectedFinderItem
	{
		get
		{
			return ghNc9hfD7vW;
		}
		set
		{
			if (ghNc9hfD7vW != value)
			{
				ghNc9hfD7vW = value;
				OnPropertyChanged("SelectedFinderItem");
				if (value != null)
				{
					qQINpPtn7bP(value);
				}
			}
		}
	}

	public ICommand OpenFinderCommand
	{
		[CompilerGenerated]
		get
		{
			return sVwc9wK4lu0;
		}
	}

	public ICommand CloseFinderCommand
	{
		[CompilerGenerated]
		get
		{
			return Vl8c9QaSU1I;
		}
	}

	public ICommand SelectFinderCommand
	{
		[CompilerGenerated]
		get
		{
			return raIc96bDGVE;
		}
	}

	public ICommand CopyFinderIdCommand
	{
		[CompilerGenerated]
		get
		{
			return SBjc9r8BUuK;
		}
	}

	public ICommand CopyAllFinderIdsCommand
	{
		[CompilerGenerated]
		get
		{
			return RHSc9XYhHX4;
		}
	}

	public ICommand ShowFinderItemIn3DCommand
	{
		[CompilerGenerated]
		get
		{
			return e6fc90JDMXL;
		}
	}

	public bool HasDiagnostics
	{
		get
		{
			FemSolverModel? femModel = Engine.FemModel;
			if (femModel != null)
			{
				return femModel.I16NWZjLyMo.Count > 0;
			}
			return false;
		}
	}

	public string DiagnosticsBadgeDisplay
	{
		get
		{
			if (Engine.FemModel != null && Engine.FemModel.I16NWZjLyMo.Count > 0)
			{
				return Engine.FemModel.I16NWZjLyMo.Count.ToString();
			}
			return "";
		}
	}

	public string FinderSummaryDisplay
	{
		get
		{
			if (Engine.FemModel == null)
			{
				return "Chưa có dữ liệu mô hình.";
			}
			if (Engine.FemModel.I16NWZjLyMo.Count > 0)
			{
				return $"Có {Engine.FemModel.I16NWZjLyMo.Count} phần tử cảnh báo liên kết / gối tựa (Tổng {oe5c9voN0oG.Count} phần tử).";
			}
			return $"Mô hình liên kết tốt (0 lỗi). Tổng {oe5c9voN0oG.Count} dầm, cột, sàn.";
		}
	}

	public bool IsBenchmarkModel => cM1cUnBUdZ9 != "revit";

	public bool IsForceSettingsOpen
	{
		get
		{
			return VKoc92YIPIY;
		}
		set
		{
			if (VKoc92YIPIY != value)
			{
				VKoc92YIPIY = value;
				OnPropertyChanged("IsForceSettingsOpen");
			}
		}
	}

	public bool IsInspectorTabForcesActive => JZjcxuubXlS == "forces";

	public bool IsRightTabForces => IsInspectorTabForcesActive;

	public ICommand ResetDiagramScaleCommand
	{
		[CompilerGenerated]
		get
		{
			return D2Hc9fHKeZq;
		}
		[CompilerGenerated]
		set
		{
			D2Hc9fHKeZq = value;
		}
	}

	public string SelectedForceComponent
	{
		get
		{
			return kHWc9IeuZlc;
		}
		set
		{
			if (!(kHWc9IeuZlc != value))
			{
				return;
			}
			kHWc9IeuZlc = value;
			dOacxWLqCup = value;
			if (!Bn6c9uKPWBv)
			{
				Bn6c9uKPWBv = true;
				OnPropertyChanged("IsShowForces");
			}
			if ((value == "deform" || value == "def3D") && !HasValidResults)
			{
				StatusMessage = "Chua co ket qua phan tich. Vui long bam 'RUN SOLVER (F5)' de tinh chuyen vi va noi luc.";
			}
			if (FoundationEngine != null)
			{
				switch (value)
				{
				case "M3":
				case "colM3":
					FoundationEngine.ShowBeamMoments = true;
					FoundationEngine.ShowBeamShears = false;
					FoundationEngine.ShowCapStressContour = false;
					FoundationEngine.DisplayMode = "Moments";
					break;
				default:
					if (value.StartsWith("shell", StringComparison.OrdinalIgnoreCase))
					{
						FoundationEngine.DisplayMode = value;
						FoundationEngine.ShowCapStressContour = false;
						FoundationEngine.ShowBeamMoments = false;
						FoundationEngine.ShowBeamShears = false;
					}
					else if (value == "Soil")
					{
						FoundationEngine.ShowCapStressContour = true;
						FoundationEngine.DisplayMode = "Soil";
					}
					break;
				case "V2":
					FoundationEngine.ShowBeamShears = true;
					FoundationEngine.ShowBeamMoments = false;
					FoundationEngine.ShowCapStressContour = false;
					FoundationEngine.DisplayMode = "Shears";
					break;
				}
			}
			OnPropertyChanged("SelectedForceComponent");
			OnPropertyChanged("DisplayMode");
			OnPropertyChanged("DisplayModeTitle");
			OnPropertyChanged("PlanWindowTitle");
			OnPropertyChanged("ThreeDWindowTitle");
			V7xNpDrBy8J();
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsForceM3
	{
		get
		{
			return kHWc9IeuZlc == "M3";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "M3";
			}
			else
			{
				selectedForceComponent = ((!(kHWc9IeuZlc == "M3")) ? kHWc9IeuZlc : "none");
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceV2
	{
		get
		{
			return kHWc9IeuZlc == "V2";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "V2";
			}
			else
			{
				selectedForceComponent = ((!(kHWc9IeuZlc == "V2")) ? kHWc9IeuZlc : "none");
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceN
	{
		get
		{
			return kHWc9IeuZlc == "N";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "N";
			}
			else
			{
				selectedForceComponent = ((!(kHWc9IeuZlc == "N")) ? kHWc9IeuZlc : "none");
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceColM3
	{
		get
		{
			return kHWc9IeuZlc == "colM3";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "colM3";
			}
			else
			{
				selectedForceComponent = ((kHWc9IeuZlc == "colM3") ? "none" : kHWc9IeuZlc);
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceColM2
	{
		get
		{
			return kHWc9IeuZlc == "colM2";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "colM2";
			}
			else
			{
				selectedForceComponent = ((kHWc9IeuZlc == "colM2") ? "none" : kHWc9IeuZlc);
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceT
	{
		get
		{
			return kHWc9IeuZlc == "T";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "T";
			}
			else
			{
				selectedForceComponent = ((kHWc9IeuZlc == "T") ? "none" : kHWc9IeuZlc);
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceShellMxx
	{
		get
		{
			return kHWc9IeuZlc == "shellMxx";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "shellMxx";
			}
			else
			{
				selectedForceComponent = ((kHWc9IeuZlc == "shellMxx") ? "none" : kHWc9IeuZlc);
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceShellMyy
	{
		get
		{
			return kHWc9IeuZlc == "shellMyy";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "shellMyy";
			}
			else
			{
				selectedForceComponent = ((!(kHWc9IeuZlc == "shellMyy")) ? kHWc9IeuZlc : "none");
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceShellMxy
	{
		get
		{
			return kHWc9IeuZlc == "shellMxy";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "shellMxy";
			}
			else
			{
				selectedForceComponent = ((kHWc9IeuZlc == "shellMxy") ? "none" : kHWc9IeuZlc);
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceShellUz
	{
		get
		{
			return kHWc9IeuZlc == "shellUz";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "shellUz";
			}
			else
			{
				selectedForceComponent = ((kHWc9IeuZlc == "shellUz") ? "none" : kHWc9IeuZlc);
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceDef3D
	{
		get
		{
			return kHWc9IeuZlc == "def3D";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "def3D";
			}
			else
			{
				selectedForceComponent = ((kHWc9IeuZlc == "def3D") ? "none" : kHWc9IeuZlc);
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public bool IsForceDeform
	{
		get
		{
			return kHWc9IeuZlc == "deform";
		}
		set
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string selectedForceComponent;
			if (value)
			{
				selectedForceComponent = "deform";
			}
			else
			{
				selectedForceComponent = ((!(kHWc9IeuZlc == "deform")) ? kHWc9IeuZlc : "none");
			}
			hTAnalysisViewModel.SelectedForceComponent = selectedForceComponent;
		}
	}

	public double DiagramScale
	{
		get
		{
			return Uigc9yUALnR;
		}
		set
		{
			if (!(Math.Abs(Uigc9yUALnR - value) <= 0.001))
			{
				Uigc9yUALnR = value;
				OnPropertyChanged("DiagramScale");
				OnPropertyChanged("DiagramScaleDisplay");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string DiagramScaleDisplay => $"{Uigc9yUALnR:F2}x";

	public bool IsFillDiagram
	{
		get
		{
			return zKmc9SqNtAW;
		}
		set
		{
			if (zKmc9SqNtAW != value)
			{
				zKmc9SqNtAW = value;
				OnPropertyChanged("IsFillDiagram");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string AccuracySummary
	{
		get
		{
			return PMYc9WYIdVI;
		}
		set
		{
			if (PMYc9WYIdVI != value)
			{
				PMYc9WYIdVI = value;
				OnPropertyChanged("AccuracySummary");
			}
		}
	}

	public ObservableCollection<BeamMomentComparisonRow> BeamComparisons
	{
		[CompilerGenerated]
		get
		{
			return tlKc98Al1oQ;
		}
	}

	public ObservableCollection<AxialForceComparisonRow> ColumnComparisons
	{
		[CompilerGenerated]
		get
		{
			return KM7c95ht5oH;
		}
	}

	public bool IsModule4Solver => FaTcms6mnof == 4;

	public bool IsModule5Forces => FaTcms6mnof == 5;

	public bool IsDisplayTabForces => IsInspectorTabForcesActive;

	public bool IsShowForces
	{
		get
		{
			return Bn6c9uKPWBv;
		}
		set
		{
			if (Bn6c9uKPWBv != value)
			{
				Bn6c9uKPWBv = value;
				OnPropertyChanged("IsShowForces");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowFemMesh
	{
		get
		{
			return JYWc91qquaK;
		}
		set
		{
			if (JYWc91qquaK != value)
			{
				JYWc91qquaK = value;
				OnPropertyChanged("IsShowFemMesh");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsDockTabForcesActive => HlLcmIa7CI4 == "forces";

	public bool IsDockTabFinderActive => HlLcmIa7CI4 == "finder";

	public bool HasValidResults
	{
		get
		{
			return IiLc97Vj06Z;
		}
		set
		{
			if (IiLc97Vj06Z != value)
			{
				IiLc97Vj06Z = value;
				OnPropertyChanged("HasValidResults");
				OnPropertyChanged("SolverStateDisplay");
				OnPropertyChanged("MaxSpanM3Display");
				OnPropertyChanged("MaxSupportM3Display");
			}
		}
	}

	public string SolverStateDisplay
	{
		get
		{
			if (HasValidResults)
			{
				return "SOLVED";
			}
			return "UNSOLVED";
		}
	}

	public BulkObservableCollection<JointDisplacementRow> JointDisplacements
	{
		[CompilerGenerated]
		get
		{
			return jRRc9OyL39W;
		}
	}

	public string ResultsSubTab
	{
		get
		{
			return fpGc9qfFaHg;
		}
		set
		{
			if (fpGc9qfFaHg != value)
			{
				fpGc9qfFaHg = value;
				OnPropertyChanged("ResultsSubTab");
				OnPropertyChanged("IsResultsSubTabBeamsActive");
				OnPropertyChanged("IsResultsSubTabColumnsActive");
				OnPropertyChanged("IsResultsSubTabReactionsActive");
				OnPropertyChanged("IsResultsSubTabDisplacementsActive");
				OnPropertyChanged("IsResultsSubTabForcesActive");
			}
		}
	}

	public bool IsResultsSubTabBeamsActive
	{
		get
		{
			if (!(fpGc9qfFaHg == "beams"))
			{
				return fpGc9qfFaHg == "forces";
			}
			return true;
		}
	}

	public bool IsResultsSubTabColumnsActive => fpGc9qfFaHg == "columns";

	public bool IsResultsSubTabDisplacementsActive => fpGc9qfFaHg == "displacements";

	public bool IsResultsSubTabForcesActive => IsResultsSubTabBeamsActive;

	public ICommand? SelectResultsSubTabCommand
	{
		[CompilerGenerated]
		get
		{
			return sZ7c9gikKsj;
		}
		[CompilerGenerated]
		private set
		{
			sZ7c9gikKsj = value;
		}
	}

	public BulkObservableCollection<BeamForceResultRow> BeamForces
	{
		[CompilerGenerated]
		get
		{
			return SgRc9aPEvD8;
		}
	}

	public BulkObservableCollection<ColumnForceResultRow> ColumnForces
	{
		[CompilerGenerated]
		get
		{
			return e6pc9KV3fDB;
		}
	}

	public BulkObservableCollection<SlabForceResultRow> ForceEnvelopes
	{
		[CompilerGenerated]
		get
		{
			return mpTc9EI5544;
		}
	}

	public ObservableCollection<string> SolverLogs
	{
		[CompilerGenerated]
		get
		{
			return AsLc943ogDs;
		}
	}

	public string CalculationTitle
	{
		get
		{
			return zjec9oLCqTU;
		}
		set
		{
			zjec9oLCqTU = value;
			OnPropertyChanged("CalculationTitle");
		}
	}

	public string CalculationStatusText
	{
		get
		{
			return UvLc9kkGfcm;
		}
		set
		{
			UvLc9kkGfcm = value;
			OnPropertyChanged("CalculationStatusText");
		}
	}

	public double CalculationProgressPercent
	{
		get
		{
			return oHjc9AeXNvV;
		}
		set
		{
			oHjc9AeXNvV = value;
			OnPropertyChanged("CalculationProgressPercent");
		}
	}

	public ICommand RunAnalysisCommand
	{
		[CompilerGenerated]
		get
		{
			return zKfc9Frryq9;
		}
	}

	public ICommand ToggleForceSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return sZvc9YeIXWR;
		}
	}

	public ICommand OpenForceSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return Jrlc9daXOJG;
		}
	}

	public ICommand CloseForceSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return kj6c9pMQNdU;
		}
	}

	public ICommand ApplyForceSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return k4kc9tQOgD4;
		}
	}

	public ICommand ConfirmForceSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return NuSc9zu94Bl;
		}
	}

	public ICommand SetForceComponentCommand
	{
		[CompilerGenerated]
		get
		{
			return oabcxVbd1MD;
		}
	}

	public ICommand GenerateMeshCommand
	{
		[CompilerGenerated]
		get
		{
			return eaucxntuCid;
		}
	}

	public ICommand ExportFullCalculationReportCommand
	{
		[CompilerGenerated]
		get
		{
			return sd9cxsEsC8U;
		}
		[CompilerGenerated]
		private set
		{
			sd9cxsEsC8U = value;
		}
	}

	public ICommand ToggleShowForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return yXfcxH0UMxX;
		}
	}

	public ICommand ToggleShowFemMeshCommand
	{
		[CompilerGenerated]
		get
		{
			return mskcxUZBcjS;
		}
	}

	public ICommand PreviewMeshCommand
	{
		[CompilerGenerated]
		get
		{
			return bkgcxL5donG;
		}
	}

	public ICommand ResetMeshDefaultsCommand
	{
		[CompilerGenerated]
		get
		{
			return JmXcxCR3c3w;
		}
	}

	public double[] AvailableMeshSizes
	{
		[CompilerGenerated]
		get
		{
			return YsvcxiDOQ39;
		}
	}

	public double MeshSize
	{
		get
		{
			return Engine.MeshSize;
		}
		set
		{
			if (!(Math.Abs(Engine.MeshSize - value) <= 0.0001))
			{
				Engine.MeshSize = value;
				if (Engine.FemModel != null)
				{
					Engine.FemModel.MeshSize = value;
				}
				Engine.WyaN5hvxMNv();
				HasValidResults = false;
				AccuracySummary = $"Đã đổi cỡ lưới ({value:F1}m). Bấm 'RUN SOLVER (F5)' để phân tích lại.";
				OnPropertyChanged("MeshSize");
				OnPropertyChanged("FemMeshSize");
				if (IsShowFemMesh)
				{
					nZENpGydBg5();
				}
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public ObservableCollection<string> AvailableMeshMethods
	{
		[CompilerGenerated]
		get
		{
			return EqDcxeFQyfc;
		}
	}

	public string MeshMethod
	{
		get
		{
			if (string.Equals(Engine?.MeshMethod, "Gmsh", StringComparison.OrdinalIgnoreCase))
			{
				return "Gmsh";
			}
			return "Auto";
		}
		set
		{
			value = (string.Equals(value, "Gmsh", StringComparison.OrdinalIgnoreCase) ? "Gmsh" : "Auto");
			if (Engine != null && Engine.MeshMethod != value)
			{
				Engine.MeshMethod = value;
				if (FoundationEngine != null)
				{
					FoundationEngine.MeshMethod = value;
				}
				if (Engine.FemModel != null)
				{
					Engine.FemModel.MeshMethod = value;
				}
				OnPropertyChanged("MeshMethod");
				if (IsShowFemMesh)
				{
					nZENpGydBg5();
				}
			}
		}
	}

	public double MeshElementSize
	{
		get
		{
			return FoundationEngine?.MeshElementSize ?? 0.25;
		}
		set
		{
			if (FoundationEngine != null && Math.Abs(FoundationEngine.MeshElementSize - value) > 0.0001)
			{
				FoundationEngine.MeshElementSize = value;
				OnPropertyChanged("MeshElementSize");
				if (IsShowFemMesh && FoundationEngine.ShowCapMesh)
				{
					vBGNYvxp3mG();
				}
			}
		}
	}

	public bool MeshUseEmitters
	{
		get
		{
			return Engine?.MeshUseEmitters ?? true;
		}
		set
		{
			if (Engine != null && Engine.MeshUseEmitters != value)
			{
				Engine.MeshUseEmitters = value;
				if (FoundationEngine != null)
				{
					FoundationEngine.MeshUseEmitters = value;
				}
				if (Engine.FemModel != null)
				{
					Engine.FemModel.VIDNWDrFbFJ = value;
				}
				OnPropertyChanged("MeshUseEmitters");
				if (IsShowFemMesh)
				{
					nZENpGydBg5();
				}
			}
		}
	}

	public double MeshEmitterH0
	{
		get
		{
			return Engine?.MeshEmitterH0 ?? 0.1;
		}
		set
		{
			if (Engine != null && !(Math.Abs(Engine.MeshEmitterH0 - value) <= 0.0001))
			{
				Engine.MeshEmitterH0 = value;
				if (FoundationEngine != null)
				{
					FoundationEngine.MeshEmitterH0 = value;
				}
				if (Engine.FemModel != null)
				{
					Engine.FemModel.C6BNWbObYBs = value;
				}
				OnPropertyChanged("MeshEmitterH0");
				if (IsShowFemMesh)
				{
					nZENpGydBg5();
				}
			}
		}
	}

	public double MeshGrowthQ
	{
		get
		{
			return Engine?.MeshGrowthQ ?? 1.2;
		}
		set
		{
			if (Engine != null && Math.Abs(Engine.MeshGrowthQ - value) > 0.0001)
			{
				Engine.MeshGrowthQ = value;
				if (FoundationEngine != null)
				{
					FoundationEngine.MeshGrowthQ = value;
				}
				if (Engine.FemModel != null)
				{
					Engine.FemModel.T0rNWvLPVbP = value;
				}
				OnPropertyChanged("MeshGrowthQ");
				if (IsShowFemMesh)
				{
					nZENpGydBg5();
				}
			}
		}
	}

	public bool MeshPreferQuad
	{
		get
		{
			return Engine?.MeshPreferQuad ?? true;
		}
		set
		{
			if (Engine != null && Engine.MeshPreferQuad != value)
			{
				Engine.MeshPreferQuad = value;
				if (FoundationEngine != null)
				{
					FoundationEngine.MeshPreferQuad = value;
				}
				if (Engine.FemModel != null)
				{
					Engine.FemModel.EbvNWBpT1N8 = value;
				}
				OnPropertyChanged("MeshPreferQuad");
				if (IsShowFemMesh)
				{
					nZENpGydBg5();
				}
			}
		}
	}

	public bool MeshConforming
	{
		get
		{
			return Engine?.MeshConforming ?? true;
		}
		set
		{
			if (Engine != null && Engine.MeshConforming != value)
			{
				Engine.MeshConforming = value;
				if (FoundationEngine != null)
				{
					FoundationEngine.MeshConforming = value;
				}
				if (Engine.FemModel != null)
				{
					Engine.FemModel.JcoNWGHutyX = value;
				}
				OnPropertyChanged("MeshConforming");
				if (IsShowFemMesh)
				{
					nZENpGydBg5();
				}
			}
		}
	}

	public bool MeshSmoothing
	{
		get
		{
			return Engine?.MeshSmoothing ?? true;
		}
		set
		{
			if (Engine != null && Engine.MeshSmoothing != value)
			{
				Engine.MeshSmoothing = value;
				if (FoundationEngine != null)
				{
					FoundationEngine.MeshSmoothing = value;
				}
				if (Engine.FemModel != null)
				{
					Engine.FemModel.foFNWhv6yxI = value;
				}
				OnPropertyChanged("MeshSmoothing");
				if (IsShowFemMesh)
				{
					nZENpGydBg5();
				}
			}
		}
	}

	public bool MeshOrthogonalBay
	{
		get
		{
			return Engine?.MeshOrthogonalBay ?? true;
		}
		set
		{
			if (Engine != null && Engine.MeshOrthogonalBay != value)
			{
				Engine.MeshOrthogonalBay = value;
				if (FoundationEngine != null)
				{
					FoundationEngine.MeshOrthogonalBay = value;
				}
				if (Engine.FemModel != null)
				{
					Engine.FemModel.xOtNWJtpdEW = value;
				}
				OnPropertyChanged("MeshOrthogonalBay");
				if (IsShowFemMesh)
				{
					nZENpGydBg5();
				}
			}
		}
	}

	public bool IsMeshActive => vNTcjQnOxPq == "mesh";

	public bool AutoTrimMesh
	{
		[CompilerGenerated]
		get
		{
			return QhScxlwQotg;
		}
		[CompilerGenerated]
		set
		{
			QhScxlwQotg = value;
		}
	}

	public double FemMeshSize
	{
		get
		{
			return Engine.FemModel?.MeshSize ?? 1.0;
		}
		set
		{
			if (Engine.FemModel != null)
			{
				Engine.FemModel.MeshSize = value;
			}
			OnPropertyChanged("FemMeshSize");
		}
	}

	public bool IsAnalysisRunning => F3QcxMnYr8M;

	public bool IsAnalysisCancellable
	{
		get
		{
			return ipkcxxSvfw8;
		}
		private set
		{
			if (ipkcxxSvfw8 != value)
			{
				ipkcxxSvfw8 = value;
				OnPropertyChanged("IsAnalysisCancellable");
			}
		}
	}

	public ICommand CancelAnalysisCommand
	{
		[CompilerGenerated]
		get
		{
			return SULcxmAr1UO;
		}
		[CompilerGenerated]
		private set
		{
			SULcxmAr1UO = value;
		}
	}

	public ICommand ScanRevitBeamSpansCommand
	{
		[CompilerGenerated]
		get
		{
			return lh4cxj8HwYN;
		}
	}

	public string LogConsoleOutput
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("=== HT-ANALYSIS SOLVER LOG & DIAGNOSTICS CONSOLE ===");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
			handler.AppendLiteral("Tài liệu: ");
			handler.AppendFormatted(ProjectTitle);
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
			handler.AppendLiteral("Trạng thái: ");
			handler.AppendFormatted(StatusMessage);
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
			handler.AppendLiteral("Đối chiếu: ");
			handler.AppendFormatted(AccuracySummary);
			stringBuilder5.AppendLine(ref handler);
			if (!string.IsNullOrEmpty(ImportErrorDetails))
			{
				stringBuilder.AppendLine("\n--- CHI TIẾT CẢNH BÁO IMPORT REVIT ---");
				stringBuilder.AppendLine(ImportErrorDetails);
			}
			FemSolverModel femModel = Engine.FemModel;
			if (femModel != null)
			{
				stringBuilder.AppendLine("\n--- TỔNG QUAN MÔ HÌNH PHẦN TỬ HỮU HẠN (FEM) ---");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(77, 4, stringBuilder2);
				handler.AppendLiteral("Số nút (Nodes): ");
				handler.AppendFormatted(femModel.Nodes.Count);
				handler.AppendLiteral(", Thanh (Members): ");
				handler.AppendFormatted(femModel.Members.Count);
				handler.AppendLiteral(", Bản sàn (Panels): ");
				handler.AppendFormatted(femModel.Panels.Count);
				handler.AppendLiteral(", Gối tựa (Supports): ");
				handler.AppendFormatted(femModel.Supports.Count);
				stringBuilder6.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
				handler.AppendLiteral("Tải thanh/điểm (Loads): ");
				handler.AppendFormatted(femModel.Loads.Count);
				handler.AppendLiteral(", Tải diện sàn (AreaLoads): ");
				handler.AppendFormatted(femModel.matNWcob2df.Count);
				stringBuilder7.AppendLine(ref handler);
				if (femModel.Warnings.Count > 0)
				{
					stringBuilder.AppendLine("\n--- CẢNH BÁO TỪ BỘ GIẢI ---");
					foreach (string warning in femModel.Warnings)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder8 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
						handler.AppendLiteral("• ");
						handler.AppendFormatted(warning);
						stringBuilder8.AppendLine(ref handler);
					}
				}
				if (femModel.I16NWZjLyMo.Count > 0)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
					handler.AppendLiteral("\n--- CẢNH BÁO LIÊN KẾT NÚT (");
					handler.AppendFormatted(femModel.I16NWZjLyMo.Count);
					handler.AppendLiteral(" phần tử) ---");
					stringBuilder9.AppendLine(ref handler);
					foreach (FemModelIssue item in femModel.I16NWZjLyMo.Take(30))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder10 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(30, 8, stringBuilder2);
						handler.AppendLiteral("• [");
						handler.AppendFormatted(item.Kind);
						handler.AppendLiteral("] ");
						handler.AppendFormatted(item.Name);
						handler.AppendLiteral(" (ID ");
						handler.AppendFormatted(item.ElementId);
						handler.AppendLiteral(") tại Node ");
						handler.AppendFormatted(item.NodeNumber);
						handler.AppendLiteral(" (");
						handler.AppendFormatted(item.X, "F2");
						handler.AppendLiteral(", ");
						handler.AppendFormatted(item.Y, "F2");
						handler.AppendLiteral(", ");
						handler.AppendFormatted(item.Z, "F2");
						handler.AppendLiteral("): ");
						handler.AppendFormatted(item.Issue);
						stringBuilder10.AppendLine(ref handler);
					}
					if (femModel.I16NWZjLyMo.Count > 30)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder11 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder2);
						handler.AppendLiteral("... và ");
						handler.AppendFormatted(femModel.I16NWZjLyMo.Count - 30);
						handler.AppendLiteral(" cảnh báo khác (xem chi tiết tại tab 'Kiểm Tra & Tìm Phần Tử').");
						stringBuilder11.AppendLine(ref handler);
					}
				}
			}
			return stringBuilder.ToString();
		}
	}

	public bool IsEtabsSource => YgncUVQCaGd == "etabs";

	public bool IsPlanModeRevit
	{
		get
		{
			return NkpcxyH9uFR == "REVIT";
		}
		set
		{
			if (value)
			{
				PlanViewMode = "REVIT";
			}
		}
	}

	public bool IsRevitModel => cM1cUnBUdZ9 == "revit";

	public bool IsShowRevitColumns
	{
		get
		{
			return ldtcxNH6BKD;
		}
		set
		{
			if (ldtcxNH6BKD != value)
			{
				ldtcxNH6BKD = value;
				OnPropertyChanged("IsShowRevitColumns");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string ImportErrorDetails
	{
		get
		{
			return y91cxc7PWKw;
		}
		set
		{
			y91cxc7PWKw = value ?? "";
			OnPropertyChanged("ImportErrorDetails");
			OnPropertyChanged("HasImportError");
		}
	}

	public bool HasImportError => !string.IsNullOrWhiteSpace(y91cxc7PWKw);

	public bool IsModule7Report => FaTcms6mnof == 7;

	public string SelectedElementRevitId => SelectedElementId;

	public ICommand RefreshFromRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return xqkcxTrnDyG;
		}
	}

	public ICommand OpenLogFileCommand
	{
		[CompilerGenerated]
		get
		{
			return qe8cx3leBNQ;
		}
	}

	public ICommand CloseImportErrorCommand
	{
		[CompilerGenerated]
		get
		{
			return cLbcxZhknqk;
		}
	}

	public ICommand OpenImportErrorCommand
	{
		[CompilerGenerated]
		get
		{
			return CT5cxPUeENs;
		}
	}

	public ICommand CopyImportErrorCommand
	{
		[CompilerGenerated]
		get
		{
			return UE7cxRo3oxF;
		}
	}

	public ICommand ExportHtmlReportCommand
	{
		[CompilerGenerated]
		get
		{
			return XVYcxJZtfsN;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return mPbcxDbor42;
		}
	}

	public ICommand ExportE2kCommand
	{
		[CompilerGenerated]
		get
		{
			return CxocxbV4Myk;
		}
	}

	public ICommand ExportEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return O6acxvXQNT1;
		}
	}

	public ICommand ExportRobotCommand
	{
		[CompilerGenerated]
		get
		{
			return XYMcxBpGY8N;
		}
	}

	public ICommand CopyAiSeedPromptCommand
	{
		[CompilerGenerated]
		get
		{
			return JawcxG69m5Y;
		}
	}

	public string ToolPrompt
	{
		get
		{
			return GJtcxhv7k1f;
		}
		set
		{
			GJtcxhv7k1f = value;
			OnPropertyChanged("ToolPrompt");
		}
	}

	public ICommand SaveSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return K0wcxwROLyp;
		}
		[CompilerGenerated]
		private set
		{
			K0wcxwROLyp = value;
		}
	}

	public ICommand ExportSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return XHFcxQMetDS;
		}
		[CompilerGenerated]
		private set
		{
			XHFcxQMetDS = value;
		}
	}

	public ICommand ImportSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return aVmcx6j6lD0;
		}
		[CompilerGenerated]
		private set
		{
			aVmcx6j6lD0 = value;
		}
	}

	public ICommand ExportBeamHtmlReportCommand
	{
		[CompilerGenerated]
		get
		{
			return UbPcxrdIjWE;
		}
		[CompilerGenerated]
		private set
		{
			UbPcxrdIjWE = value;
		}
	}

	public List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW> MappedRevitChains
	{
		[CompilerGenerated]
		get
		{
			return h66cxX6PmLG;
		}
	}

	public ICommand SelectIssueGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return I1Ecx0AYCXH;
		}
	}

	public ICommand ToggleCanvasThemeCommand
	{
		[CompilerGenerated]
		get
		{
			return asKcx2DqeIY;
		}
	}

	public string PlanViewMode
	{
		get
		{
			return NkpcxyH9uFR;
		}
		set
		{
			if (NkpcxyH9uFR != value)
			{
				NkpcxyH9uFR = value;
				OnPropertyChanged("PlanViewMode");
				OnPropertyChanged("IsPlanModeFem");
				OnPropertyChanged("IsPlanModeRevit");
				OnPropertyChanged("IsPlanModeCombine");
				if ((NkpcxyH9uFR == "REVIT" || NkpcxyH9uFR == "COMBINE") && BeamChainMappingGroups.Count == 0 && UIDoc != null)
				{
					pgaNp5nXTTv();
				}
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsPlanModeFem
	{
		get
		{
			return NkpcxyH9uFR == "FEM";
		}
		set
		{
			if (value)
			{
				PlanViewMode = "FEM";
			}
		}
	}

	public bool IsPlanModeCombine
	{
		get
		{
			return NkpcxyH9uFR == "COMBINE";
		}
		set
		{
			if (value)
			{
				PlanViewMode = "COMBINE";
			}
		}
	}

	public int ActiveStory
	{
		get
		{
			return xEScxSYyluw;
		}
		set
		{
			if (xEScxSYyluw != value)
			{
				xEScxSYyluw = value;
				OnPropertyChanged("ActiveStory");
				OnPropertyChanged("ActiveStoryTitle");
				OnPropertyChanged("ActiveStoryPlanTitle");
				OnPropertyChanged("PlanTabTitle");
				OnPropertyChanged("PlanWindowTitle");
				OnPropertyChanged("ThreeDWindowTitle");
				if (UIDoc != null && (NkpcxyH9uFR == "REVIT" || NkpcxyH9uFR == "COMBINE" || IsRebarSubTabMappingActive))
				{
					pgaNp5nXTTv();
				}
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string ActiveStoryTitle
	{
		get
		{
			HtLevel htLevel = AvailableStories.FirstOrDefault((HtLevel htLevel_1) => htLevel_1.StoryIndex == xEScxSYyluw);
			if (htLevel != null)
			{
				return htLevel.DisplayName;
			}
			if (xEScxSYyluw != 1)
			{
				if (xEScxSYyluw == 0)
				{
					return "F01 (±0.000)";
				}
				return $"Story {xEScxSYyluw}";
			}
			return "F02 (+3.420)";
		}
	}

	public string ActiveStoryPlanTitle => "Plan: " + ActiveStoryTitle;

	public string PlanTabTitle => "Plan — " + ActiveStoryTitle;

	public string DisplayMode
	{
		get
		{
			return dOacxWLqCup;
		}
		set
		{
			if (dOacxWLqCup != value)
			{
				dOacxWLqCup = value;
				kHWc9IeuZlc = value;
				OnPropertyChanged("DisplayMode");
				OnPropertyChanged("DisplayModeTitle");
				OnPropertyChanged("SelectedForceComponent");
				V7xNpDrBy8J();
				OnPropertyChanged("PlanWindowTitle");
				OnPropertyChanged("ThreeDWindowTitle");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string DisplayModeTitle
	{
		get
		{
			string text = dOacxWLqCup;
			if (text != null)
			{
				switch (text.Length)
				{
				case 5:
				{
					char c = text[4];
					if ((uint)c <= 51u)
					{
						if (c == '2')
						{
							if (text == "colM2")
							{
								return "Col M2 (Column 2-Axis)";
							}
						}
						else if (c == '3' && text == "colM3")
						{
							return "Col M3 (Column 3-Axis)";
						}
					}
					else if (c == 'D')
					{
						if (text == "def3D")
						{
							return "Deformed Shape (3D)";
						}
					}
					else if (c == 'X')
					{
						if (text == "windX")
						{
							return "Wind X (Ux)";
						}
					}
					else if (c == 'Y' && text == "windY")
					{
						return "Wind Y (Uy)";
					}
					break;
				}
				case 2:
				{
					char c = text[0];
					if (c != 'M')
					{
						if (c == 'V' && text == "V2")
						{
							return "V2 (Beam Shear)";
						}
					}
					else if (text == "M3")
					{
						return "M3 (Beam Moment)";
					}
					break;
				}
				case 6:
					if (text == "deform")
					{
						return "Deformed Shape (3D)";
					}
					break;
				case 8:
				{
					char c = text[6];
					if (c != 'x')
					{
						if (c != 'y' || !(text == "shellMyy"))
						{
							break;
						}
						return "Shell Myy (Bending Y)";
					}
					if (text == "shellMxx")
					{
						return "Shell Mxx (Bending X)";
					}
					if (!(text == "shellMxy"))
					{
						break;
					}
					return "Shell Mxy (Torsion)";
				}
				case 7:
					if (text == "shellUz")
					{
						return "Shell Uz (Deflection)";
					}
					break;
				case 1:
					switch (text[0])
					{
					case 'T':
						return "T (Beam Torsion)";
					case 'N':
						return "P (Axial Force)";
					}
					break;
				}
			}
			return dOacxWLqCup;
		}
	}

	public string PlanWindowTitle
	{
		get
		{
			if (!HasValidResults)
			{
				return "PLAN: " + ActiveStoryTitle.ToUpper() + " (GEOMETRY - READY TO SOLVE)";
			}
			return $"PLAN: {ActiveStoryTitle.ToUpper()} - {DisplayModeTitle} - {ActiveCase}";
		}
	}

	public string ViewType
	{
		get
		{
			return mXIcx8CUQBc;
		}
		set
		{
			if (mXIcx8CUQBc != value)
			{
				mXIcx8CUQBc = value;
				OnPropertyChanged("ViewType");
				OnPropertyChanged("IsPlanViewActive");
				OnPropertyChanged("Is3DViewActive");
				OnPropertyChanged("IsElevViewActive");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsPlanViewActive => mXIcx8CUQBc == "pl";

	public bool Is3DViewActive => mXIcx8CUQBc == "3d";

	public bool IsElevViewActive => mXIcx8CUQBc == "el";

	public string DialogTab
	{
		get
		{
			return FG6cx5ZwkYx;
		}
		set
		{
			if (FG6cx5ZwkYx != value)
			{
				FG6cx5ZwkYx = value;
				OnPropertyChanged("DialogTab");
				OnPropertyChanged("IsFrameTabActive");
				OnPropertyChanged("IsShellTabActive");
				OnPropertyChanged("IsDeformTabActive");
			}
		}
	}

	public bool IsFrameTabActive => FG6cx5ZwkYx == "frame";

	public bool IsShellTabActive => FG6cx5ZwkYx == "shell";

	public bool IsDeformTabActive => FG6cx5ZwkYx == "deform";

	public string SelectedRightTab
	{
		get
		{
			return JZjcxuubXlS;
		}
		set
		{
			string text = ((!string.IsNullOrWhiteSpace(value)) ? value.Trim().ToLowerInvariant() : "elements");
			if (JZjcxuubXlS != text)
			{
				JZjcxuubXlS = text;
				OnPropertyChanged("SelectedRightTab");
				OnPropertyChanged("IsInspectorTabPropertiesActive");
				OnPropertyChanged("IsInspectorTabElementsActive");
				OnPropertyChanged("IsInspectorTabLoadsActive");
				OnPropertyChanged("IsInspectorTabForcesActive");
				OnPropertyChanged("IsInspectorTabRebarActive");
				OnPropertyChanged("IsDisplayFooterVisible");
				switch (text)
				{
				case "elements":
					j1hcmQtUFji = 0;
					break;
				case "loads":
					j1hcmQtUFji = 1;
					break;
				case "forces":
					j1hcmQtUFji = 2;
					break;
				case "rebar":
					j1hcmQtUFji = 3;
					break;
				}
				OnPropertyChanged("DisplayOptionsTabIndex");
				OnPropertyChanged("IsDisplayTabElements");
				OnPropertyChanged("IsDisplayTabLoads");
				OnPropertyChanged("IsDisplayTabForces");
				OnPropertyChanged("IsDisplayTabRebar");
				OnPropertyChanged("IsRightTabProperties");
				OnPropertyChanged("IsRightTabDisplay");
				OnPropertyChanged("IsRightTabForces");
			}
		}
	}

	public bool IsInspectorTabPropertiesActive
	{
		get
		{
			if (!(JZjcxuubXlS == "properties"))
			{
				return false;
			}
			return HasAnySelection;
		}
	}

	public bool IsInspectorTabElementsActive
	{
		get
		{
			if (JZjcxuubXlS == "elements")
			{
				return true;
			}
			if (!HasAnySelection)
			{
				return JZjcxuubXlS == "properties";
			}
			return false;
		}
	}

	public bool IsDisplayFooterVisible => !IsInspectorTabPropertiesActive;

	public int InspectorTabColumns
	{
		get
		{
			if (!HasAnySelection)
			{
				return 4;
			}
			return 5;
		}
	}

	public bool IsRightTabProperties => IsInspectorTabPropertiesActive;

	public bool IsRightTabDisplay => !IsInspectorTabPropertiesActive;

	public bool IsRightInspectorOpen
	{
		get
		{
			return fYScx1R4uWP;
		}
		set
		{
			if (fYScx1R4uWP != value)
			{
				fYScx1R4uWP = value;
				OnPropertyChanged("IsRightInspectorOpen");
			}
		}
	}

	public ICommand ToggleRightInspectorCommand
	{
		[CompilerGenerated]
		get
		{
			return fYccx7QDUw3;
		}
		[CompilerGenerated]
		set
		{
			fYccx7QDUw3 = value;
		}
	}

	public ICommand SelectRightTabCommand
	{
		[CompilerGenerated]
		get
		{
			return S7QcxOV5rqC;
		}
		[CompilerGenerated]
		set
		{
			S7QcxOV5rqC = value;
		}
	}

	public string DlgScaleDisplay => $"{ofTcUHddoJH:F2}x";

	public bool IsSplitLayout => pumcUl8JSgp == "split";

	public bool IsPlanOnlyLayout => pumcUl8JSgp == "pl";

	public int SelectedTabIndex
	{
		get
		{
			return l7ocxq0nqTW;
		}
		set
		{
			if (l7ocxq0nqTW != value)
			{
				l7ocxq0nqTW = value;
				OnPropertyChanged("SelectedTabIndex");
			}
		}
	}

	public string ElevationAxis
	{
		get
		{
			return GyGcxgICA8i;
		}
		set
		{
			if (GyGcxgICA8i != value)
			{
				GyGcxgICA8i = value;
				OnPropertyChanged("ElevationAxis");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowValues
	{
		get
		{
			return n2scxaaGMaL;
		}
		set
		{
			if (n2scxaaGMaL != value)
			{
				n2scxaaGMaL = value;
				if (FoundationEngine != null)
				{
					FoundationEngine.ShowBeamMomentBadges = value;
					FoundationEngine.ShowBeamShearBadges = value;
				}
				OnPropertyChanged("IsShowValues");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public double MinDisplayThreshold
	{
		get
		{
			return Uv8cxKQObEE;
		}
		set
		{
			if (!(Math.Abs(Uv8cxKQObEE - value) <= 0.001))
			{
				Uv8cxKQObEE = Math.Max(0.0, value);
				OnPropertyChanged("MinDisplayThreshold");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowFemColumns
	{
		get
		{
			return UkScxEsIsZ3;
		}
		set
		{
			if (UkScxEsIsZ3 != value)
			{
				UkScxEsIsZ3 = value;
				EeTcx4BCqk8 = value;
				OnPropertyChanged("IsShowFemColumns");
				OnPropertyChanged("IsShowColumns");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowColumns
	{
		get
		{
			return EeTcx4BCqk8;
		}
		set
		{
			if (EeTcx4BCqk8 != value)
			{
				EeTcx4BCqk8 = value;
				UkScxEsIsZ3 = value;
				OnPropertyChanged("IsShowColumns");
				OnPropertyChanged("IsShowFemColumns");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowBeams
	{
		get
		{
			return OtbcxoQxv8u;
		}
		set
		{
			if (OtbcxoQxv8u != value)
			{
				OtbcxoQxv8u = value;
				OnPropertyChanged("IsShowBeams");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowSlabs
	{
		get
		{
			return B5QcxkUenVr;
		}
		set
		{
			if (B5QcxkUenVr != value)
			{
				B5QcxkUenVr = value;
				OnPropertyChanged("IsShowSlabs");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowGrids
	{
		get
		{
			return eflcxA0Idx0;
		}
		set
		{
			if (eflcxA0Idx0 != value)
			{
				eflcxA0Idx0 = value;
				OnPropertyChanged("IsShowGrids");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public BulkObservableCollection<HtBeam> Beams
	{
		[CompilerGenerated]
		get
		{
			return cCVcxFR46Ek;
		}
	}

	public BulkObservableCollection<HtColumn> Columns
	{
		[CompilerGenerated]
		get
		{
			return TLAcxY7LLn3;
		}
	}

	public ObservableCollection<HtLevel> AvailableStories
	{
		[CompilerGenerated]
		get
		{
			return R76cxdZLQEU;
		}
	}

	public ObservableCollection<HtLevel> Available3DStories
	{
		[CompilerGenerated]
		get
		{
			return VJtcxpLtf6F;
		}
	}

	public int Selected3DStory
	{
		get
		{
			return L1tcxtW7hPZ;
		}
		set
		{
			if (L1tcxtW7hPZ != value)
			{
				L1tcxtW7hPZ = value;
				OnPropertyChanged("Selected3DStory");
				OnPropertyChanged("Selected3DStoryTitle");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string Selected3DStoryTitle
	{
		get
		{
			object obj;
			if (L1tcxtW7hPZ == -1)
			{
				obj = "Tất cả các tầng";
				goto IL_0011;
			}
			HtLevel? htLevel = Available3DStories.FirstOrDefault((HtLevel htLevel_1) => htLevel_1.StoryIndex == L1tcxtW7hPZ);
			if (htLevel != null)
			{
				obj = htLevel.DisplayName;
				if (obj != null)
				{
					goto IL_0011;
				}
			}
			else
			{
				obj = null;
			}
			return $"Tầng {L1tcxtW7hPZ}";
			IL_0011:
			return (string)obj;
		}
	}

	public HtBeam? SelectedBeam
	{
		get
		{
			return yiTcxzOangB;
		}
		set
		{
			if (yiTcxzOangB == value)
			{
				return;
			}
			yiTcxzOangB = value;
			if (value != null)
			{
				JS0cmVKROx6 = null;
				CLHcmnJSP6J = null;
				OnPropertyChanged("SelectedColumn");
				OnPropertyChanged("SelectedSlab");
				if (RebarDemands.Count > 0)
				{
					DesignSummaryRow hmldOwNhgl5JNO9UZu59 = RebarDemands.FirstOrDefault((DesignSummaryRow r) => r.ElementType == "BEAM" && r.ElementName == value.Name && r.Story == value.Story);
					if (hmldOwNhgl5JNO9UZu59 != null && K7xcCk2P16o != hmldOwNhgl5JNO9UZu59)
					{
						K7xcCk2P16o = hmldOwNhgl5JNO9UZu59;
						OnPropertyChanged("SelectedRebarDemand");
						RequestScrollRebarItem?.Invoke(hmldOwNhgl5JNO9UZu59);
					}
				}
			}
			OnPropertyChanged("SelectedBeam");
			LPHNp4Sdfqc();
			Tn0NpAopxoj();
			DCkcHtDjxdb?.Invoke();
		}
	}

	public HtColumn? SelectedColumn
	{
		get
		{
			return JS0cmVKROx6;
		}
		set
		{
			if (JS0cmVKROx6 == value)
			{
				return;
			}
			JS0cmVKROx6 = value;
			if (value != null)
			{
				yiTcxzOangB = null;
				CLHcmnJSP6J = null;
				OnPropertyChanged("SelectedBeam");
				OnPropertyChanged("SelectedSlab");
				if (RebarDemands.Count > 0)
				{
					DesignSummaryRow hmldOwNhgl5JNO9UZu59 = RebarDemands.FirstOrDefault((DesignSummaryRow r) => r.ElementType == "COLUMN" && r.ElementName == value.Name && r.Story == value.Story);
					if (hmldOwNhgl5JNO9UZu59 != null && K7xcCk2P16o != hmldOwNhgl5JNO9UZu59)
					{
						K7xcCk2P16o = hmldOwNhgl5JNO9UZu59;
						OnPropertyChanged("SelectedRebarDemand");
						RequestScrollRebarItem?.Invoke(hmldOwNhgl5JNO9UZu59);
					}
				}
			}
			OnPropertyChanged("SelectedColumn");
			LPHNp4Sdfqc();
			Tn0NpAopxoj();
			DCkcHtDjxdb?.Invoke();
		}
	}

	public HtSlab? SelectedSlab
	{
		get
		{
			return CLHcmnJSP6J;
		}
		set
		{
			if (CLHcmnJSP6J != value)
			{
				CLHcmnJSP6J = value;
				if (value != null)
				{
					yiTcxzOangB = null;
					JS0cmVKROx6 = null;
					OnPropertyChanged("SelectedBeam");
					OnPropertyChanged("SelectedColumn");
				}
				OnPropertyChanged("SelectedSlab");
				LPHNp4Sdfqc();
				Tn0NpAopxoj();
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public int ActiveModule
	{
		get
		{
			return FaTcms6mnof;
		}
		set
		{
			if (FaTcms6mnof == value)
			{
				return;
			}
			FaTcms6mnof = value;
			g0TNYssnUx6();
			if (vNTcjQnOxPq != "select" || SlpcCT5wHVo || IhwcC3Vyema)
			{
				HRcNpYRu5AL();
			}
			OnPropertyChanged("ActiveModule");
			OnPropertyChanged("IsModule1Geometry");
			OnPropertyChanged("IsModule2Properties");
			OnPropertyChanged("IsModule3Loads");
			OnPropertyChanged("IsModule4Solver");
			OnPropertyChanged("IsModule5Forces");
			OnPropertyChanged("IsModule6Rebar");
			OnPropertyChanged("IsModule7Report");
			OnPropertyChanged("IsModule8Foundation");
			OnPropertyChanged("IsModule9StripFooting");
			OnPropertyChanged("IsModule10SingleFooting");
			OnPropertyChanged("IsFoundationStripConfigSectionVisible");
			OnPropertyChanged("IsFoundationStripSelectedVisible");
			if (FaTcms6mnof != 2)
			{
				if (FaTcms6mnof != 3)
				{
					if (FaTcms6mnof != 5)
					{
						if (FaTcms6mnof != 6)
						{
							if (FaTcms6mnof != 8)
							{
								if (FaTcms6mnof != 9)
								{
									if (FaTcms6mnof == 10)
									{
										ActiveDockTab = "foundation";
										ActiveFoundationSubTab = "singlefooting";
										IsBottomDockExpanded = true;
										IsToolOptionsOpen = true;
										if (FoundationEngine.BaseReactions.Count == 0 && FoundationEngine.AllBaseReactions.Count == 0)
										{
											fkKNYiWquOw();
										}
										else if (FoundationEngine.BaseReactions.Count == 0 && FoundationEngine.AllBaseReactions.Count > 0)
										{
											FoundationEngine.e5YNvhfw7mI();
										}
									}
								}
								else
								{
									ActiveDockTab = "foundation";
									ActiveFoundationSubTab = "strips";
									IsBottomDockExpanded = true;
									IsToolOptionsOpen = true;
									M10NYnhWY27();
									if (FoundationEngine.BaseReactions.Count == 0 && FoundationEngine.AllBaseReactions.Count == 0)
									{
										fkKNYiWquOw();
									}
									else if (FoundationEngine.BaseReactions.Count == 0 && FoundationEngine.AllBaseReactions.Count > 0)
									{
										FoundationEngine.e5YNvhfw7mI();
									}
								}
							}
							else
							{
								ActiveDockTab = "foundation";
								ActiveFoundationSubTab = "pilecaps";
								IsBottomDockExpanded = true;
								if (FoundationEngine.BaseReactions.Count == 0 && FoundationEngine.AllBaseReactions.Count == 0)
								{
									fkKNYiWquOw();
								}
								else if (FoundationEngine.BaseReactions.Count == 0 && FoundationEngine.AllBaseReactions.Count > 0)
								{
									FoundationEngine.e5YNvhfw7mI();
								}
							}
						}
						else
						{
							ActiveDockTab = "rebar";
							IsBottomDockExpanded = true;
						}
					}
					else
					{
						ActiveDockTab = "forces";
						IsBottomDockExpanded = true;
					}
				}
				else
				{
					ActiveDockTab = "cases_combos";
					IsBottomDockExpanded = true;
				}
			}
			else
			{
				ActiveDockTab = "sections";
				IsBottomDockExpanded = true;
			}
		}
	}

	public string ActiveViewTab
	{
		get
		{
			return r86cmHYN07j;
		}
		set
		{
			if (!(r86cmHYN07j != value))
			{
				return;
			}
			r86cmHYN07j = value;
			OnPropertyChanged("ActiveViewTab");
			OnPropertyChanged("IsViewTabPlanActive");
			OnPropertyChanged("IsViewTabElevActive");
			OnPropertyChanged("IsViewTab3DActive");
			if (!(r86cmHYN07j == "3d"))
			{
				if (!(r86cmHYN07j == "elev"))
				{
					ViewType = "pl";
				}
				else
				{
					ViewType = "el";
				}
			}
			else
			{
				ViewType = "3d";
			}
		}
	}

	public bool IsViewTabPlanActive => r86cmHYN07j == "plan";

	public bool IsViewTabElevActive => r86cmHYN07j == "elev";

	public bool IsViewTab3DActive => r86cmHYN07j == "3d";

	public ObservableCollection<HtGridLine> AvailableGrids
	{
		[CompilerGenerated]
		get
		{
			return zVycmUVGaak;
		}
	}

	public HtGridLine? SelectedElevationGrid
	{
		get
		{
			return JyccmL3UGFG;
		}
		set
		{
			if (JyccmL3UGFG != value)
			{
				JyccmL3UGFG = value;
				OnPropertyChanged("SelectedElevationGrid");
				OnPropertyChanged("ActiveElevationTitle");
				OnPropertyChanged("ElevTabTitle");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string ActiveElevationTitle
	{
		get
		{
			if (SelectedElevationGrid == null)
			{
				return "Elevation";
			}
			return "Elevation — Grid " + SelectedElevationGrid.Name;
		}
	}

	public string ElevTabTitle => ActiveElevationTitle;

	public bool IsShowBeamLocalAxes
	{
		get
		{
			return VYHcmCK6Ugs;
		}
		set
		{
			VYHcmCK6Ugs = value;
			OnPropertyChanged("IsShowBeamLocalAxes");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsShowColumnLocalAxes
	{
		get
		{
			return HbbcmisXhMW;
		}
		set
		{
			HbbcmisXhMW = value;
			OnPropertyChanged("IsShowColumnLocalAxes");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsShowSlabLocalAxes
	{
		get
		{
			return g7YcmeBFDNN;
		}
		set
		{
			g7YcmeBFDNN = value;
			OnPropertyChanged("IsShowSlabLocalAxes");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsShow3DLevels
	{
		get
		{
			return elqcmlH7EQL;
		}
		set
		{
			elqcmlH7EQL = value;
			OnPropertyChanged("IsShow3DLevels");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsShowBeamLabels
	{
		get
		{
			return o7vcmMK7g8U;
		}
		set
		{
			o7vcmMK7g8U = value;
			OnPropertyChanged("IsShowBeamLabels");
			DCkcHtDjxdb?.Invoke();
		}
	}

	public bool IsShowColumnLabels
	{
		get
		{
			return lWTcm9sVI78;
		}
		set
		{
			if (lWTcm9sVI78 != value)
			{
				lWTcm9sVI78 = value;
				nZPcmD1OTLa = value;
				OnPropertyChanged("IsShowColumnLabels");
				OnPropertyChanged("ShowColLabelGroup");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool EnableAutoGroupColumn
	{
		get
		{
			return lTCcmxSIH6T;
		}
		set
		{
			if (lTCcmxSIH6T != value)
			{
				lTCcmxSIH6T = value;
				wsVcmNs3Cv5 = value;
				OnPropertyChanged("EnableAutoGroupColumn");
				OnPropertyChanged("IsGroupColumnsByElevation");
			}
		}
	}

	public string ColumnGroupPrefix
	{
		get
		{
			return JrUcmm56ekf;
		}
		set
		{
			JrUcmm56ekf = ((!string.IsNullOrWhiteSpace(value)) ? value.Trim() : "GC");
			OnPropertyChanged("ColumnGroupPrefix");
		}
	}

	public double ColumnGroupToleranceM
	{
		get
		{
			return KL5cmjc0rDo;
		}
		set
		{
			KL5cmjc0rDo = Math.Max(0.01, Math.Min(1.0, value));
			OnPropertyChanged("ColumnGroupToleranceM");
		}
	}

	public bool IsGroupColumnsByElevation
	{
		get
		{
			return lTCcmxSIH6T;
		}
		set
		{
			EnableAutoGroupColumn = value;
		}
	}

	public int ColumnGroupingMode
	{
		get
		{
			return tUOcmcmCq0g;
		}
		set
		{
			tUOcmcmCq0g = value;
			OnPropertyChanged("ColumnGroupingMode");
		}
	}

	public bool EnableAutoGroupBeam
	{
		get
		{
			return xfecmTDtkrd;
		}
		set
		{
			xfecmTDtkrd = value;
			OnPropertyChanged("EnableAutoGroupBeam");
		}
	}

	public string BeamGroupNameX
	{
		get
		{
			return YxFcm3k55Zm;
		}
		set
		{
			YxFcm3k55Zm = (string.IsNullOrWhiteSpace(value) ? "BX" : value.Trim());
			OnPropertyChanged("BeamGroupNameX");
		}
	}

	public string BeamGroupNameY
	{
		get
		{
			return SwTcmZXrtYu;
		}
		set
		{
			SwTcmZXrtYu = ((!string.IsNullOrWhiteSpace(value)) ? value.Trim() : "BY");
			OnPropertyChanged("BeamGroupNameY");
		}
	}

	public string BeamGroupPrefix
	{
		get
		{
			return YxFcm3k55Zm;
		}
		set
		{
			BeamGroupNameX = value;
		}
	}

	public int BeamGroupingMode
	{
		get
		{
			return rPjcmPriQWR;
		}
		set
		{
			rPjcmPriQWR = value;
			OnPropertyChanged("BeamGroupingMode");
		}
	}

	public bool IsBeamGroupAxis
	{
		get
		{
			return rPjcmPriQWR == 1;
		}
		set
		{
			if (value)
			{
				BeamGroupingMode = 1;
			}
		}
	}

	public bool IsBeamGroupStory
	{
		get
		{
			return rPjcmPriQWR == 2;
		}
		set
		{
			if (value)
			{
				BeamGroupingMode = 2;
			}
		}
	}

	public ColumnColorMode SelectedColumnColorMode
	{
		get
		{
			return omrcmRUCJy0;
		}
		set
		{
			if (omrcmRUCJy0 == value)
			{
				return;
			}
			omrcmRUCJy0 = value;
			zdocCY6Jr5k = value == ColumnColorMode.FS;
			OnPropertyChanged("SelectedColumnColorMode");
			OnPropertyChanged("SelectedColumnColorModeIndex");
			OnPropertyChanged("IsShowColumnFs");
			OnPropertyChanged("IsColumnColorModeDefault");
			OnPropertyChanged("IsColumnColorModeFS");
			OnPropertyChanged("IsColumnColorModeGroup");
			OnPropertyChanged("IsColumnColorModeSection");
			OnPropertyChanged("IsColumnColorModeMaterial");
			OnPropertyChanged("SectionColorLegendTitle");
			if (value == ColumnColorMode.FS && HasValidResults && Engine.Columns.Any((HtColumn c) => !c.IsDesigned))
			{
				try
				{
					bV2NYzNihGQ(bool_110: false);
				}
				catch
				{
				}
			}
			DCkcHtDjxdb?.Invoke();
		}
	}

	public int SelectedColumnColorModeIndex
	{
		get
		{
			return (int)omrcmRUCJy0;
		}
		set
		{
			if (value >= 0 && value <= 4 && omrcmRUCJy0 != (ColumnColorMode)value)
			{
				SelectedColumnColorMode = (ColumnColorMode)value;
			}
		}
	}

	public bool IsColumnColorModeDefault => omrcmRUCJy0 == ColumnColorMode.Default;

	public bool IsColumnColorModeFS => omrcmRUCJy0 == ColumnColorMode.FS;

	public bool IsColumnColorModeGroup => omrcmRUCJy0 == ColumnColorMode.Group;

	public bool IsShow3DColumnsSolid
	{
		get
		{
			return aENcmJKK5Ca;
		}
		set
		{
			if (aENcmJKK5Ca != value)
			{
				aENcmJKK5Ca = value;
				OnPropertyChanged("IsShow3DColumnsSolid");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowColLabelGroup
	{
		get
		{
			return nZPcmD1OTLa;
		}
		set
		{
			if (nZPcmD1OTLa != value)
			{
				nZPcmD1OTLa = value;
				lWTcm9sVI78 = value;
				OnPropertyChanged("ShowColLabelGroup");
				OnPropertyChanged("IsShowColumnLabels");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowColLabelFS
	{
		get
		{
			return WetcmbH4MYh;
		}
		set
		{
			if (WetcmbH4MYh != value)
			{
				WetcmbH4MYh = value;
				OnPropertyChanged("ShowColLabelFS");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool ShowColLabelMu
	{
		get
		{
			return VOvcmvTn9l1;
		}
		set
		{
			if (VOvcmvTn9l1 != value)
			{
				VOvcmvTn9l1 = value;
				OnPropertyChanged("ShowColLabelMu");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool BeamUseAhLimit
	{
		get
		{
			return syHcmBL2xHZ;
		}
		set
		{
			syHcmBL2xHZ = value;
			OnPropertyChanged("BeamUseAhLimit");
		}
	}

	public double BeamAhLimit
	{
		get
		{
			return SFLcmGNnBHj;
		}
		set
		{
			SFLcmGNnBHj = value;
			OnPropertyChanged("BeamAhLimit");
		}
	}

	public int BeamH0Mode
	{
		get
		{
			return AjhcmhZW01g;
		}
		set
		{
			AjhcmhZW01g = value;
			OnPropertyChanged("BeamH0Mode");
		}
	}

	public bool IsDisplayOptionsOpen
	{
		get
		{
			return IsRightInspectorOpen;
		}
		set
		{
			IsRightInspectorOpen = value;
		}
	}

	public int DisplayOptionsTabIndex
	{
		get
		{
			return j1hcmQtUFji;
		}
		set
		{
			if (j1hcmQtUFji == value)
			{
				return;
			}
			j1hcmQtUFji = value;
			if (value == 0)
			{
				SelectedRightTab = "elements";
			}
			else if (value == 1)
			{
				SelectedRightTab = "loads";
			}
			else if (value != 2)
			{
				if (value == 3)
				{
					SelectedRightTab = "rebar";
				}
			}
			else
			{
				SelectedRightTab = "forces";
			}
			OnPropertyChanged("DisplayOptionsTabIndex");
			OnPropertyChanged("IsDisplayTabElements");
			OnPropertyChanged("IsDisplayTabLoads");
			OnPropertyChanged("IsDisplayTabForces");
			OnPropertyChanged("IsDisplayTabRebar");
		}
	}

	public bool IsDisplayTabElements => IsInspectorTabElementsActive;

	public bool IsShowSupports
	{
		get
		{
			return AdHcm6t9tTR;
		}
		set
		{
			if (AdHcm6t9tTR != value)
			{
				AdHcm6t9tTR = value;
				OnPropertyChanged("IsShowSupports");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsShowNodes
	{
		get
		{
			return E7McmrgYpP2;
		}
		set
		{
			if (E7McmrgYpP2 != value)
			{
				E7McmrgYpP2 = value;
				OnPropertyChanged("IsShowNodes");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string PlanFontSize
	{
		get
		{
			return CyLcmXFKf6D;
		}
		set
		{
			if (CyLcmXFKf6D != value)
			{
				CyLcmXFKf6D = value;
				OnPropertyChanged("PlanFontSize");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsBottomDockExpanded
	{
		get
		{
			return nLxcm065EcK;
		}
		set
		{
			if (nLxcm065EcK != value)
			{
				nLxcm065EcK = value;
				if (nLxcm065EcK)
				{
					xcwcm2dHTVi = new GridLength(Math.Max(wFkcmfQmCbP, 140.0), GridUnitType.Pixel);
				}
				OnPropertyChanged("IsBottomDockExpanded");
				OnPropertyChanged("BottomDrawerRowHeight");
				OnPropertyChanged("BottomDockHeight");
				OnPropertyChanged("BottomDockToggleText");
			}
		}
	}

	public GridLength BottomDrawerRowHeight
	{
		get
		{
			if (!nLxcm065EcK)
			{
				return new GridLength(26.0, GridUnitType.Pixel);
			}
			return xcwcm2dHTVi;
		}
		set
		{
			xcwcm2dHTVi = value;
			if (value.IsAbsolute && value.Value > 35.0)
			{
				wFkcmfQmCbP = value.Value;
			}
			OnPropertyChanged("BottomDrawerRowHeight");
			OnPropertyChanged("BottomDockHeight");
		}
	}

	public double BottomDockHeight
	{
		get
		{
			if (!nLxcm065EcK)
			{
				return 26.0;
			}
			return Math.Max(wFkcmfQmCbP, 140.0);
		}
	}

	public string BottomDockToggleText
	{
		get
		{
			if (!nLxcm065EcK)
			{
				return "Click to expand data spreadsheet ▲";
			}
			return "Click to collapse data spreadsheet ▼";
		}
	}

	public string ActiveDockTab
	{
		get
		{
			return HlLcmIa7CI4;
		}
		set
		{
			if (HlLcmIa7CI4 != value)
			{
				HlLcmIa7CI4 = value;
				OnPropertyChanged("ActiveDockTab");
				OnPropertyChanged("IsDockTabSectionsActive");
				OnPropertyChanged("IsDockTabCasesCombosActive");
				OnPropertyChanged("IsDockTabForcesActive");
				OnPropertyChanged("IsDockTabRebarActive");
				OnPropertyChanged("IsDockTabBeamRebarActive");
				OnPropertyChanged("IsDockTabColumnRebarActive");
				OnPropertyChanged("IsDockTabSlabRebarActive");
				OnPropertyChanged("IsDockTabConsoleActive");
				OnPropertyChanged("IsDockTabFinderActive");
				OnPropertyChanged("IsDockTabWindModalActive");
				OnPropertyChanged("IsDockTabFoundationActive");
			}
		}
	}

	public bool IsDockTabConsoleActive => HlLcmIa7CI4 == "console";

	public string MaxSpanM3Display
	{
		get
		{
			if (!HasValidResults)
			{
				return "--";
			}
			return $"{(from v in Engine.Beams.SelectMany((HtBeam b) => b.Stations)
				select v.M3).DefaultIfEmpty(0.0).Max():F2} kNm";
		}
	}

	public string MaxSupportM3Display
	{
		get
		{
			if (!HasValidResults)
			{
				return "--";
			}
			return $"{Engine.Beams.SelectMany((HtBeam b) => new double[2] { b.Mleft, b.Mright }).DefaultIfEmpty(0.0).Min():F2} kNm";
		}
	}

	public string SelectedElementTypeDisplay
	{
		get
		{
			if (SelectedBeams.Count <= 1)
			{
				if (SelectedColumns.Count > 1)
				{
					return $"{SelectedColumns.Count} CỘT ĐANG CHỌN";
				}
				if (SelectedSlabs.Count > 1)
				{
					return $"{SelectedSlabs.Count} SÀN ĐANG CHỌN";
				}
				if (yiTcxzOangB == null && SelectedBeams.Count != 1)
				{
					if (JS0cmVKROx6 != null || SelectedColumns.Count == 1)
					{
						return "COLUMN ELEMENT";
					}
					if (CLHcmnJSP6J != null || SelectedSlabs.Count == 1)
					{
						return "SLAB PANEL";
					}
					return "NO SELECTION";
				}
				return "BEAM ELEMENT";
			}
			return $"{SelectedBeams.Count} DẦM ĐANG CHỌN";
		}
	}

	public string SelectedElementType => SelectedElementTypeDisplay;

	public string SelectedElementName
	{
		get
		{
			if (SelectedBeams.Count > 1)
			{
				return $"Đang chọn: {SelectedBeams.Count} Dầm";
			}
			if (SelectedColumns.Count <= 1)
			{
				if (SelectedSlabs.Count > 1)
				{
					return $"Đang chọn: {SelectedSlabs.Count} Sàn";
				}
				if (yiTcxzOangB != null)
				{
					return yiTcxzOangB.Name;
				}
				if (SelectedBeams.Count != 1)
				{
					if (JS0cmVKROx6 != null)
					{
						return JS0cmVKROx6.Name;
					}
					if (SelectedColumns.Count != 1)
					{
						if (CLHcmnJSP6J != null)
						{
							if (string.IsNullOrEmpty(CLHcmnJSP6J.Name))
							{
								return $"Slab S{CLHcmnJSP6J.Story}-B{CLHcmnJSP6J.Bay}";
							}
							return CLHcmnJSP6J.Name;
						}
						if (SelectedSlabs.Count != 1)
						{
							return "No Selection";
						}
						if (!string.IsNullOrEmpty(SelectedSlabs[0].Name))
						{
							return SelectedSlabs[0].Name;
						}
						return $"Slab S{SelectedSlabs[0].Story}-B{SelectedSlabs[0].Bay}";
					}
					return SelectedColumns[0].Name;
				}
				return SelectedBeams[0].Name;
			}
			return $"Đang chọn: {SelectedColumns.Count} Cột";
		}
	}

	public string SelectedElementHeader => SelectedElementName;

	public string SelectedElementId
	{
		get
		{
			if (SelectedBeams.Count > 1)
			{
				return string.Join(", ", from b in SelectedBeams.Take(3)
					select (b.RevitId <= 0) ? b.Id.ToString() : b.RevitId.ToString()) + ((SelectedBeams.Count <= 3) ? "" : "...");
			}
			if (SelectedColumns.Count <= 1)
			{
				if (SelectedSlabs.Count <= 1)
				{
					if (yiTcxzOangB != null)
					{
						if (yiTcxzOangB.RevitId > 0)
						{
							return $"{yiTcxzOangB.RevitId}";
						}
						return $"{yiTcxzOangB.Id}";
					}
					if (JS0cmVKROx6 != null)
					{
						if (JS0cmVKROx6.RevitId <= 0)
						{
							return $"{JS0cmVKROx6.Id}";
						}
						return $"{JS0cmVKROx6.RevitId}";
					}
					if (CLHcmnJSP6J == null)
					{
						return "--";
					}
					if (CLHcmnJSP6J.RevitId <= 0)
					{
						return $"{CLHcmnJSP6J.Id}";
					}
					return $"{CLHcmnJSP6J.RevitId}";
				}
				return string.Join(", ", from s in SelectedSlabs.Take(3)
					select (s.RevitId <= 0) ? s.Id.ToString() : s.RevitId.ToString()) + ((SelectedSlabs.Count > 3) ? "..." : "");
			}
			return string.Join(", ", from c in SelectedColumns.Take(3)
				select (c.RevitId > 0) ? c.RevitId.ToString() : c.Id.ToString()) + ((SelectedColumns.Count > 3) ? "..." : "");
		}
	}

	public string SelectedElementConcreteGrade => SelectedElementMaterialDisplay;

	public string SelectedElementStory
	{
		get
		{
			if (SelectedBeams.Count <= 0)
			{
				if (SelectedColumns.Count <= 0)
				{
					if (SelectedSlabs.Count <= 0)
					{
						if (yiTcxzOangB == null)
						{
							if (JS0cmVKROx6 == null)
							{
								if (CLHcmnJSP6J != null)
								{
									return $"Story {CLHcmnJSP6J.Story}";
								}
								return $"Story {xEScxSYyluw}";
							}
							return $"Story {JS0cmVKROx6.Story}";
						}
						return $"Story {yiTcxzOangB.Story}";
					}
					return $"Story {SelectedSlabs[0].Story}";
				}
				return $"Story {SelectedColumns[0].Story}";
			}
			return $"Story {SelectedBeams[0].Story}";
		}
	}

	public string SelectedElementLength
	{
		get
		{
			if (yiTcxzOangB == null)
			{
				if (SelectedBeams.Count == 1)
				{
					return $"{SelectedBeams[0].L:F3} m";
				}
				if (SelectedBeams.Count <= 1)
				{
					if (JS0cmVKROx6 == null)
					{
						if (SelectedColumns.Count == 1)
						{
							return $"{SelectedColumns[0].L:F3} m";
						}
						if (CLHcmnJSP6J == null)
						{
							if (SelectedSlabs.Count == 1)
							{
								return $"{Math.Abs(SelectedSlabs[0].X2 - SelectedSlabs[0].X1):F2} x {Math.Abs(SelectedSlabs[0].Y2 - SelectedSlabs[0].Y1):F2} m";
							}
							return "0.000 m";
						}
						return $"{Math.Abs(CLHcmnJSP6J.X2 - CLHcmnJSP6J.X1):F2} x {Math.Abs(CLHcmnJSP6J.Y2 - CLHcmnJSP6J.Y1):F2} m";
					}
					return $"{JS0cmVKROx6.L:F3} m";
				}
				return $"{SelectedBeams.Sum((HtBeam b) => b.L):F2} m (tổng)";
			}
			return $"{yiTcxzOangB.L:F3} m";
		}
	}

	public string SelectedElementAngle
	{
		get
		{
			if (JS0cmVKROx6 != null)
			{
				return $"{JS0cmVKROx6.RotationDeg:F1}°";
			}
			if (SelectedColumns.Count > 0)
			{
				return $"{SelectedColumns[0].RotationDeg:F1}°";
			}
			return "0.0°";
		}
	}

	public bool IsElementSelected
	{
		get
		{
			if (yiTcxzOangB != null || JS0cmVKROx6 != null || CLHcmnJSP6J != null || SelectedBeams.Count > 0 || SelectedColumns.Count > 0)
			{
				return true;
			}
			return SelectedSlabs.Count > 0;
		}
	}

	public bool IsSelectedElementSingle
	{
		get
		{
			if (SelectedBeams.Count <= 1 && SelectedColumns.Count <= 1)
			{
				return SelectedSlabs.Count <= 1;
			}
			return false;
		}
	}

	public bool IsSelectedElementSlab
	{
		get
		{
			if ((SelectedSlabs.Count <= 0 && CLHcmnJSP6J == null) || SelectedBeams.Count != 0 || yiTcxzOangB != null || SelectedColumns.Count != 0)
			{
				return false;
			}
			return JS0cmVKROx6 == null;
		}
	}

	public bool IsSelectedElementBeamOrColumn
	{
		get
		{
			if (IsSelectedElementSlab)
			{
				return false;
			}
			return IsElementSelected;
		}
	}

	public string SelectedElementB
	{
		get
		{
			if (yiTcxzOangB != null)
			{
				return (yiTcxzOangB.Width * 1000.0).ToString("F0");
			}
			if (SelectedBeams.Count <= 0)
			{
				if (JS0cmVKROx6 != null)
				{
					return (JS0cmVKROx6.Width * 1000.0).ToString("F0");
				}
				if (SelectedColumns.Count > 0)
				{
					return (SelectedColumns[0].Width * 1000.0).ToString("F0");
				}
				if (CLHcmnJSP6J == null)
				{
					return khfcmy5NiRg;
				}
				return (Math.Abs(CLHcmnJSP6J.X2 - CLHcmnJSP6J.X1) * 1000.0).ToString("F0");
			}
			return (SelectedBeams[0].Width * 1000.0).ToString("F0");
		}
		set
		{
			if (khfcmy5NiRg != value)
			{
				khfcmy5NiRg = value;
				OnPropertyChanged("SelectedElementB");
			}
		}
	}

	public string SelectedElementH
	{
		get
		{
			if (yiTcxzOangB == null)
			{
				if (SelectedBeams.Count <= 0)
				{
					if (JS0cmVKROx6 != null)
					{
						return (JS0cmVKROx6.Height * 1000.0).ToString("F0");
					}
					if (SelectedColumns.Count <= 0)
					{
						if (CLHcmnJSP6J != null)
						{
							return (CLHcmnJSP6J.Thickness * 1000.0).ToString("F0");
						}
						if (SelectedSlabs.Count <= 0)
						{
							return SJocmSTqp0a;
						}
						return (SelectedSlabs[0].Thickness * 1000.0).ToString("F0");
					}
					return (SelectedColumns[0].Height * 1000.0).ToString("F0");
				}
				return (SelectedBeams[0].Height * 1000.0).ToString("F0");
			}
			return (yiTcxzOangB.Height * 1000.0).ToString("F0");
		}
		set
		{
			if (SJocmSTqp0a != value)
			{
				SJocmSTqp0a = value;
				OnPropertyChanged("SelectedElementH");
			}
		}
	}

	public string SelectedElementArea
	{
		get
		{
			if (yiTcxzOangB == null)
			{
				if (JS0cmVKROx6 != null)
				{
					return $"{JS0cmVKROx6.Width * JS0cmVKROx6.Height:F3} m²";
				}
				if (CLHcmnJSP6J != null)
				{
					return $"{Math.Abs((CLHcmnJSP6J.X2 - CLHcmnJSP6J.X1) * (CLHcmnJSP6J.Y2 - CLHcmnJSP6J.Y1)):F2} m²";
				}
				return "0.000 m²";
			}
			return $"{yiTcxzOangB.Width * yiTcxzOangB.Height:F3} m²";
		}
	}

	public string SelectedElementInertia
	{
		get
		{
			if (yiTcxzOangB == null)
			{
				if (JS0cmVKROx6 != null)
				{
					return $"{JS0cmVKROx6.I_strong:E2} m⁴";
				}
				if (CLHcmnJSP6J != null)
				{
					return $"{1.0 * Math.Pow(CLHcmnJSP6J.Thickness, 3.0) / 12.0:E2} m⁴/m";
				}
				return "0.00e0 m⁴";
			}
			return $"{yiTcxzOangB.Width * Math.Pow(yiTcxzOangB.Height, 3.0) / 12.0:E2} m⁴";
		}
	}

	public string SelectedElementTorsion
	{
		get
		{
			double val = yiTcxzOangB?.Width ?? JS0cmVKROx6?.Width ?? ((CLHcmnJSP6J != null) ? 1.0 : 0.2);
			double val2 = yiTcxzOangB?.Height ?? JS0cmVKROx6?.Height ?? CLHcmnJSP6J?.Thickness ?? 0.5;
			double x = Math.Min(val, val2);
			double num = Math.Max(val, val2);
			double value = 0.229 * Math.Pow(x, 3.0) * num;
			return $"{value:E2} m⁴";
		}
	}

	public string SelectedElementMmid
	{
		get
		{
			if (!HasValidResults)
			{
				return "--";
			}
			if (yiTcxzOangB == null)
			{
				if (JS0cmVKROx6 == null)
				{
					if (CLHcmnJSP6J == null)
					{
						return "0.00";
					}
					List<HtShellQuad> list = hdpNpELqZsZ(CLHcmnJSP6J);
					if (list.Count > 0)
					{
						return $"{list.Max((HtShellQuad q) => q.Mxx):F2}";
					}
					return "0.00";
				}
				return $"{JS0cmVKROx6.M3_bot:F2}";
			}
			return ((!(yiTcxzOangB.Mmid <= 0.0)) ? "+" : "") + $"{yiTcxzOangB.Mmid:F2}";
		}
	}

	public string SelectedElementMsuppMax
	{
		get
		{
			if (!HasValidResults)
			{
				return "--";
			}
			if (yiTcxzOangB != null)
			{
				return $"{Math.Min(yiTcxzOangB.Mleft, yiTcxzOangB.Mright):F2}";
			}
			if (JS0cmVKROx6 == null)
			{
				if (CLHcmnJSP6J != null)
				{
					List<HtShellQuad> list = hdpNpELqZsZ(CLHcmnJSP6J);
					if (list.Count > 0)
					{
						return $"{list.Min((HtShellQuad q) => q.Myy):F2}";
					}
					return "0.00";
				}
				return "0.00";
			}
			return $"{JS0cmVKROx6.M3_top:F2}";
		}
	}

	public string SelectedElementVmax
	{
		get
		{
			if (!HasValidResults)
			{
				return "--";
			}
			if (yiTcxzOangB == null)
			{
				if (JS0cmVKROx6 != null)
				{
					return $"{Math.Abs(JS0cmVKROx6.M3_top - JS0cmVKROx6.M3_bot) / Math.Max(JS0cmVKROx6.L, 0.1):F2}";
				}
				if (CLHcmnJSP6J != null)
				{
					List<HtShellQuad> list = hdpNpELqZsZ(CLHcmnJSP6J);
					if (list.Count > 0)
					{
						return $"{list.Max((HtShellQuad q) => Math.Abs(q.Mxy)):F2}";
					}
					return "0.00";
				}
				return "0.00";
			}
			return $"{Math.Max(Math.Abs(yiTcxzOangB.Vleft), Math.Abs(yiTcxzOangB.Vright)):F2}";
		}
	}

	public string SelectedElementN
	{
		get
		{
			if (HasValidResults)
			{
				if (JS0cmVKROx6 != null)
				{
					return $"{JS0cmVKROx6.N:F1}";
				}
				if (yiTcxzOangB != null)
				{
					return $"{yiTcxzOangB.Stations.OrderByDescending((HtStationForce v) => Math.Abs(v.N)).FirstOrDefault()?.N ?? 0.0:F2}";
				}
				if (CLHcmnJSP6J != null)
				{
					List<HtShellQuad> list = hdpNpELqZsZ(CLHcmnJSP6J);
					if (list.Count > 0)
					{
						return $"{list.Max((HtShellQuad q) => Math.Abs(q.Uz)):F2}";
					}
					return "0.00";
				}
				return "--";
			}
			return "--";
		}
	}

	public ObservableCollection<StorySummary> StoryDisplayItems
	{
		[CompilerGenerated]
		get
		{
			return PfUcmWpCUaV;
		}
	}

	public ICommand ToggleNodeRoleCommand => sGlcm8IfGG9 ?? (sGlcm8IfGG9 = new RelayCommand((object object_3) =>
	{
		if (object_3 is BeamSupportNode qqCADBNrj9Pt9cMUDLPS_)
		{
			qsjNtiOL6Pt(qqCADBNrj9Pt9cMUDLPS_);
		}
	}));

	public bool IsCanvasLightMode
	{
		get
		{
			return PtJcm5n2Myw;
		}
		set
		{
			if (PtJcm5n2Myw != value)
			{
				PtJcm5n2Myw = value;
				OnPropertyChanged("IsCanvasLightMode");
				OnPropertyChanged("CanvasThemeToolTip");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string CanvasThemeToolTip
	{
		get
		{
			if (IsCanvasLightMode)
			{
				return "Chuyển sang nền Tối (Dark Space CAD)";
			}
			return "Chuyển sang nền Sáng (CAD Paper White)";
		}
	}

	public ColumnRebarConfigViewModel ColumnConfigContext
	{
		[CompilerGenerated]
		get
		{
			return fh0cmuhtIfA;
		}
	}

	public string FilterBeamType
	{
		get
		{
			return xXdcm1PWDuy;
		}
		set
		{
			if (xXdcm1PWDuy != value)
			{
				xXdcm1PWDuy = value;
				OnPropertyChanged("FilterBeamType");
				vR1NY6jf9sT();
			}
		}
	}

	public ObservableCollection<string> AvailableFilterStories
	{
		[CompilerGenerated]
		get
		{
			return jMucm7PyXHo;
		}
	}

	public ObservableCollection<string> AvailableFilterBeamTypes
	{
		[CompilerGenerated]
		get
		{
			return Ct2cmO0gYmQ;
		}
	}

	public double ColumnGammaB
	{
		get
		{
			return ColumnConfigContext?.GammaB ?? 0.85;
		}
		set
		{
			if (ColumnConfigContext != null && Math.Abs(ColumnConfigContext.GammaB - value) > 0.0001)
			{
				ColumnConfigContext.GammaB = Math.Round(Math.Max(0.5, Math.Min(1.2, value)), 3);
				OnPropertyChanged("ColumnGammaB");
			}
		}
	}

	public double BeamGammaB
	{
		get
		{
			return nJfcmqntocp;
		}
		set
		{
			if (Math.Abs(nJfcmqntocp - value) > 0.0001)
			{
				nJfcmqntocp = Math.Round(Math.Max(0.5, Math.Min(1.2, value)), 3);
				OnPropertyChanged("BeamGammaB");
			}
		}
	}

	public string SelectedColumnUlsMode
	{
		get
		{
			return dGFcmgkNkJi;
		}
		set
		{
			if (dGFcmgkNkJi != value)
			{
				dGFcmgkNkJi = value;
				OnPropertyChanged("SelectedColumnUlsMode");
				OnPropertyChanged("SelectedColumnUlsModeDisplay");
			}
		}
	}

	public string SelectedColumnUlsModeDisplay => SelectedColumnUlsMode switch
	{
		"GRAVITY_WIND" => "Tải đứng + Gió", 
		"CUSTOM" => SelectedColumnCustomCombo, 
		"GRAVITY" => "Tải đứng (TT+HT)", 
		_ => "Tất cả ULS", 
	};

	public bool IsBeamSelected => CurrentDesignElement == "BEAM";

	public bool IsColumnSelected
	{
		get
		{
			if (!(CurrentDesignElement == "COLUMN"))
			{
				return CurrentDesignElement == "COLUMN_WALL";
			}
			return true;
		}
	}

	public bool IsSlabSelected => CurrentDesignElement == "SLAB";

	public bool IsUlsSelected => CurrentLimitState == "ULS";

	public bool IsSlsSelected => CurrentLimitState == "SLS";

	public bool IsColumnSls
	{
		get
		{
			if (CurrentDesignElement == "COLUMN" || CurrentDesignElement == "COLUMN_WALL")
			{
				return CurrentLimitState == "SLS";
			}
			return false;
		}
	}

	public string ColumnLongTermMode
	{
		get
		{
			return iuTcmaN046S;
		}
		set
		{
			if (iuTcmaN046S != value)
			{
				iuTcmaN046S = value;
				OnPropertyChanged("ColumnLongTermMode");
				OnPropertyChanged("IsColumnLongTermAuto");
				OnPropertyChanged("IsColumnLongTermCombo");
				OnPropertyChanged("IsColumnLongTermIgnore");
			}
		}
	}

	public bool IsColumnLongTermAuto
	{
		get
		{
			return iuTcmaN046S == "AUTO";
		}
		set
		{
			if (value)
			{
				ColumnLongTermMode = "AUTO";
			}
		}
	}

	public bool IsColumnLongTermIgnore
	{
		get
		{
			return iuTcmaN046S == "IGNORE";
		}
		set
		{
			if (value)
			{
				ColumnLongTermMode = "IGNORE";
			}
		}
	}

	public ObservableCollection<int> AvailableSlabDiameters
	{
		[CompilerGenerated]
		get
		{
			return bxpcmK2xrCr;
		}
	}

	public ObservableCollection<int> AvailableSlabSpacings
	{
		[CompilerGenerated]
		get
		{
			return FRscmEHTBu9;
		}
	}

	public int SlabBotDiameter
	{
		get
		{
			return q8xcm42Tuqg;
		}
		set
		{
			if (q8xcm42Tuqg != value)
			{
				q8xcm42Tuqg = value;
				OnPropertyChanged("SlabBotDiameter");
				if (Engine?.SlabRebarConfig != null)
				{
					Engine.SlabRebarConfig.BotDiameter = value;
				}
			}
		}
	}

	public int SlabBotSpacing
	{
		get
		{
			return yyWcmoF8aR2;
		}
		set
		{
			if (yyWcmoF8aR2 != value)
			{
				yyWcmoF8aR2 = value;
				OnPropertyChanged("SlabBotSpacing");
				if (Engine?.SlabRebarConfig != null)
				{
					Engine.SlabRebarConfig.BotSpacing = value;
				}
			}
		}
	}

	public int SlabTopDiameter
	{
		get
		{
			return nj6cmk251BZ;
		}
		set
		{
			if (nj6cmk251BZ != value)
			{
				nj6cmk251BZ = value;
				OnPropertyChanged("SlabTopDiameter");
				if (Engine?.SlabRebarConfig != null)
				{
					Engine.SlabRebarConfig.TopDiameter = value;
				}
			}
		}
	}

	public int SlabTopSpacing
	{
		get
		{
			return J4NcmArMGhA;
		}
		set
		{
			if (J4NcmArMGhA != value)
			{
				J4NcmArMGhA = value;
				OnPropertyChanged("SlabTopSpacing");
				if (Engine?.SlabRebarConfig != null)
				{
					Engine.SlabRebarConfig.TopSpacing = value;
				}
			}
		}
	}

	public ICommand Reset3DViewCommand
	{
		[CompilerGenerated]
		get
		{
			return siWcmFDEnKx;
		}
	}

	public ICommand SetDialogTabCommand
	{
		[CompilerGenerated]
		get
		{
			return NPRcmY1kocu;
		}
	}

	public ICommand SetViewTypeCommand
	{
		[CompilerGenerated]
		get
		{
			return sj1cmdnerO8;
		}
	}

	public ICommand NavigateStoryCommand
	{
		[CompilerGenerated]
		get
		{
			return BhDcmpwSonY;
		}
	}

	public ICommand StoryUpCommand
	{
		[CompilerGenerated]
		get
		{
			return msdcmted1UV;
		}
	}

	public ICommand StoryDownCommand
	{
		[CompilerGenerated]
		get
		{
			return kqBcmzKSOj7;
		}
	}

	public ICommand GridNextCommand
	{
		[CompilerGenerated]
		get
		{
			return YdlcjVtS1kR;
		}
	}

	public ICommand GridPrevCommand
	{
		[CompilerGenerated]
		get
		{
			return yCjcjnrtOl5;
		}
	}

	public ICommand ToggleShowColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return GuQcjswWr9v;
		}
	}

	public ICommand ToggleShowBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return WOjcjHWowVF;
		}
	}

	public ICommand ToggleShowSlabsCommand
	{
		[CompilerGenerated]
		get
		{
			return eyTcjUfR3Q3;
		}
	}

	public ICommand ToggleShowGridsCommand
	{
		[CompilerGenerated]
		get
		{
			return PCEcjLLdYVI;
		}
	}

	public ICommand ToggleShowValuesCommand
	{
		[CompilerGenerated]
		get
		{
			return XJvcjCOH87F;
		}
	}

	public ICommand SelectModuleCommand
	{
		[CompilerGenerated]
		get
		{
			return xbMcjiCpZub;
		}
	}

	public ICommand SelectViewTabCommand
	{
		[CompilerGenerated]
		get
		{
			return c6fcjeyjjZ6;
		}
	}

	public ICommand SelectDockTabCommand
	{
		[CompilerGenerated]
		get
		{
			return eTFcjlyhySr;
		}
	}

	public ICommand ToggleBottomDockCommand
	{
		[CompilerGenerated]
		get
		{
			return nEMcjMucMO8;
		}
	}

	public ICommand FitViewCommand
	{
		[CompilerGenerated]
		get
		{
			return BRMcj95GEIe;
		}
	}

	public ICommand ToggleDisplayOptionsCommand
	{
		[CompilerGenerated]
		get
		{
			return DjCcjxVDgHU;
		}
	}

	public ICommand OpenDisplayOptionsCommand
	{
		[CompilerGenerated]
		get
		{
			return QsQcjmnqct8;
		}
	}

	public ICommand CloseDisplayOptionsCommand
	{
		[CompilerGenerated]
		get
		{
			return sbdcjjhMvki;
		}
	}

	public ICommand SelectDisplayOptionsTabCommand
	{
		[CompilerGenerated]
		get
		{
			return i8HcjNKiqg6;
		}
	}

	public ICommand SetDisplayAllOnCommand
	{
		[CompilerGenerated]
		get
		{
			return qOZcjcH17OM;
		}
	}

	public ICommand SetDisplayAllOffCommand
	{
		[CompilerGenerated]
		get
		{
			return TFmcjTSEBhm;
		}
	}

	public ICommand ResetDisplayDefaultsCommand
	{
		[CompilerGenerated]
		get
		{
			return Ku6cj3xcqtj;
		}
	}

	public ICommand ToggleShowBeamLabelsCommand
	{
		[CompilerGenerated]
		get
		{
			return Sg2cjZI4MtC;
		}
	}

	public ICommand ToggleShowColumnLabelsCommand
	{
		[CompilerGenerated]
		get
		{
			return PAucjPixFmm;
		}
	}

	public ICommand ToggleGroupColumnsByElevationCommand
	{
		[CompilerGenerated]
		get
		{
			return bkicjRTbPsg;
		}
	}

	public ICommand DeleteSelectedElementCommand
	{
		[CompilerGenerated]
		get
		{
			return FL0cjJ2Z3gf;
		}
	}

	public ICommand AddStoryCommand
	{
		[CompilerGenerated]
		get
		{
			return S5HcjDkK360;
		}
	}

	public ICommand ToggleShowNodesCommand
	{
		[CompilerGenerated]
		get
		{
			return GB0cjbipctt;
		}
	}

	public ICommand ToggleShowSupportsCommand
	{
		[CompilerGenerated]
		get
		{
			return nMCcjv7ZCT1;
		}
	}

	public ICommand AutoRestrainBaseColumnsCommand
	{
		[CompilerGenerated]
		get
		{
			return MaycjBbN8WG;
		}
	}

	public ICommand SplitSelectedBeamsAtIntersectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return oTucjGimQGr;
		}
	}

	public ICommand SplitSelectedBeamsByDistanceCommand
	{
		[CompilerGenerated]
		get
		{
			return Yp1cjhh7UZa;
		}
	}

	public ICommand JoinSelectedBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return qupcjwZlLv9;
		}
	}

	public SlabDistributionModeOption SelectedDistributionMode
	{
		get
		{
			return AvailableDistributionModes.FirstOrDefault((SlabDistributionModeOption slabDistributionModeOption_0) => slabDistributionModeOption_0.Mode == Engine.SlabDistributionMode) ?? AvailableDistributionModes[0];
		}
		set
		{
			if (value != null && Engine.SlabDistributionMode != value.Mode)
			{
				Engine.SlabDistributionMode = value.Mode;
				Engine.WyaN5hvxMNv();
				HasValidResults = false;
				AccuracySummary = "Đã đổi chế độ truyền tải (" + value.DisplayName + "). Bấm 'RUN SOLVER (F5)' để phân tích lại.";
				OnPropertyChanged("SelectedDistributionMode");
				OnPropertyChanged("IsTributaryMode");
				OnPropertyChanged("IsShellMode");
				if (IsShowFemMesh)
				{
					nZENpGydBg5();
				}
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public string ActiveTool
	{
		get
		{
			return vNTcjQnOxPq;
		}
		set
		{
			if (vNTcjQnOxPq != value)
			{
				vNTcjQnOxPq = value ?? "select";
				if (vNTcjQnOxPq != "drawTieBeam" && SlpcCT5wHVo)
				{
					SlpcCT5wHVo = false;
					OnPropertyChanged("IsDrawingTieBeam");
				}
				if (vNTcjQnOxPq != "drawStripFooting" && IhwcC3Vyema)
				{
					IhwcC3Vyema = false;
					OnPropertyChanged("IsDrawingStripFooting");
				}
				if (vNTcjQnOxPq != "slab" && vNTcjQnOxPq != "drawSlab" && vNTcjQnOxPq != "quickSlab" && vNTcjQnOxPq != "drawOpening")
				{
					jArcj2Y43Uf = "2CornerRect";
					OnPropertyChanged("SlabDrawMode");
					OnPropertyChanged("IsSlabOpeningMode");
					OnPropertyChanged("IsSlab2CornerRectMode");
					OnPropertyChanged("IsSlabPolygonMode");
					OnPropertyChanged("IsSlabCircleMode");
					OnPropertyChanged("IsSlabArcMode");
				}
				OnPropertyChanged("ActiveTool");
				OnPropertyChanged("IsToolOptionsOpen");
				OnPropertyChanged("IsSelectActive");
				OnPropertyChanged("IsReshapeActive");
				OnPropertyChanged("IsDrawBeamActive");
				OnPropertyChanged("IsQuickBeamActive");
				OnPropertyChanged("IsQuickColumnActive");
				OnPropertyChanged("IsDrawSlabActive");
				OnPropertyChanged("IsQuickSlabActive");
				OnPropertyChanged("IsDrawOpeningActive");
				OnPropertyChanged("IsDrawWallActive");
				OnPropertyChanged("IsDrawStripActive");
				OnPropertyChanged("IsSupportActive");
				OnPropertyChanged("IsLoadFrameActive");
				OnPropertyChanged("IsLoadShellActive");
				OnPropertyChanged("IsReleaseActive");
				OnPropertyChanged("IsMeshActive");
				OnPropertyChanged("IsColumnToolActive");
				OnPropertyChanged("IsBeamToolActive");
				OnPropertyChanged("IsSlabToolActive");
				OnPropertyChanged("IsLoadToolActive");
				cCmcxInVGUK?.Invoke();
				F6TNpXbH95a();
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsToolOptionsOpen
	{
		get
		{
			if (!cJgcj62yk9M)
			{
				return false;
			}
			return !string.IsNullOrEmpty(vNTcjQnOxPq);
		}
		set
		{
			if (cJgcj62yk9M != value)
			{
				cJgcj62yk9M = value;
				OnPropertyChanged("IsToolOptionsOpen");
			}
		}
	}

	public bool IsSelectActive => vNTcjQnOxPq == "select";

	public bool IsColumnToolActive
	{
		get
		{
			if (vNTcjQnOxPq == "column")
			{
				return true;
			}
			return vNTcjQnOxPq == "quickColumn";
		}
	}

	public bool IsBeamToolActive
	{
		get
		{
			if (vNTcjQnOxPq == "beam" || vNTcjQnOxPq == "drawBeam" || vNTcjQnOxPq == "quickBeam" || vNTcjQnOxPq == "drawTieBeam")
			{
				return true;
			}
			return vNTcjQnOxPq == "drawStripFooting";
		}
	}

	public bool IsSlabToolActive
	{
		get
		{
			if (vNTcjQnOxPq == "slab" || vNTcjQnOxPq == "drawSlab" || vNTcjQnOxPq == "quickSlab")
			{
				return true;
			}
			return vNTcjQnOxPq == "drawOpening";
		}
	}

	public bool IsQuickColumnActive => IsColumnToolActive;

	public bool IsDrawBeamActive
	{
		get
		{
			if (IsBeamToolActive)
			{
				if (!(BeamPlacementMode == "2Point") && !(BeamPlacementMode == "3PointArc"))
				{
					return vNTcjQnOxPq == "drawBeam";
				}
				return true;
			}
			return false;
		}
	}

	public bool IsQuickBeamActive
	{
		get
		{
			if (IsBeamToolActive)
			{
				if (!(BeamPlacementMode == "QuickBay") && !(BeamPlacementMode == "SweepGrids"))
				{
					return vNTcjQnOxPq == "quickBeam";
				}
				return true;
			}
			return false;
		}
	}

	public bool IsDrawSlabActive
	{
		get
		{
			if (!IsSlabToolActive)
			{
				return false;
			}
			if (!(SlabDrawMode == "Polygon") && !(SlabDrawMode == "2CornerRect") && !(SlabDrawMode == "Arc") && !(SlabDrawMode == "Circle"))
			{
				return vNTcjQnOxPq == "drawSlab";
			}
			return true;
		}
	}

	public bool IsQuickSlabActive
	{
		get
		{
			if (!IsSlabToolActive)
			{
				return false;
			}
			if (SlabDrawMode == "QuickBay")
			{
				return true;
			}
			return vNTcjQnOxPq == "quickSlab";
		}
	}

	public bool IsDrawOpeningActive
	{
		get
		{
			if (!IsSlabToolActive)
			{
				return false;
			}
			if (SlabDrawMode == "Opening")
			{
				return true;
			}
			return vNTcjQnOxPq == "drawOpening";
		}
	}

	public string ColumnPlacementMode
	{
		get
		{
			return M0Zcjr5HGnr;
		}
		set
		{
			if (M0Zcjr5HGnr != value)
			{
				M0Zcjr5HGnr = value ?? "ClickPoint";
				OnPropertyChanged("ColumnPlacementMode");
				OnPropertyChanged("IsColumnClickPointMode");
				OnPropertyChanged("IsColumnSweepGridsMode");
				F6TNpXbH95a();
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsColumnClickPointMode => M0Zcjr5HGnr == "ClickPoint";

	public bool IsColumnSweepGridsMode => M0Zcjr5HGnr == "SweepGrids";

	public string BeamPlacementMode
	{
		get
		{
			return mUGcjX38TYx;
		}
		set
		{
			if (mUGcjX38TYx != value)
			{
				mUGcjX38TYx = value ?? "2Point";
				OnPropertyChanged("BeamPlacementMode");
				OnPropertyChanged("IsBeam2PointMode");
				OnPropertyChanged("IsBeamArcMode");
				OnPropertyChanged("IsBeamQuickBayMode");
				OnPropertyChanged("IsBeamSweepGridsMode");
				F6TNpXbH95a();
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsBeamArcMode => mUGcjX38TYx == "3PointArc";

	public bool IsBeamQuickBayMode => mUGcjX38TYx == "QuickBay";

	public bool IsBeamSweepGridsMode => mUGcjX38TYx == "SweepGrids";

	public int ArcBeamSegments
	{
		get
		{
			return SVYcj0Ai6pu;
		}
		set
		{
			if (value >= 3 && value <= 36 && SVYcj0Ai6pu != value)
			{
				SVYcj0Ai6pu = value;
				OnPropertyChanged("ArcBeamSegments");
				F6TNpXbH95a();
			}
		}
	}

	public string SlabDrawMode
	{
		get
		{
			return jArcj2Y43Uf;
		}
		set
		{
			if (jArcj2Y43Uf != value)
			{
				jArcj2Y43Uf = value ?? "2CornerRect";
				OnPropertyChanged("SlabDrawMode");
				OnPropertyChanged("IsSlab2CornerRectMode");
				OnPropertyChanged("IsSlabPolygonMode");
				OnPropertyChanged("IsSlabArcMode");
				OnPropertyChanged("IsSlabCircleMode");
				OnPropertyChanged("IsSlabQuickBayMode");
				OnPropertyChanged("IsSlabOpeningMode");
				OnPropertyChanged("IsSlabStandardMode");
				F6TNpXbH95a();
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public bool IsSlabPolygonMode => jArcj2Y43Uf == "Polygon";

	public bool IsSlabArcMode => jArcj2Y43Uf == "Arc";

	public bool IsSlabCircleMode => jArcj2Y43Uf == "Circle";

	public bool IsSlabQuickBayMode => jArcj2Y43Uf == "QuickBay";

	public bool IsSlabOpeningMode => jArcj2Y43Uf == "Opening";

	public bool IsSlabStandardMode => jArcj2Y43Uf != "Opening";

	public int ArcSlabSegments
	{
		get
		{
			return lfJcjfRp4Um;
		}
		set
		{
			if (value >= 6 && value <= 48 && lfJcjfRp4Um != value)
			{
				lfJcjfRp4Um = value;
				OnPropertyChanged("ArcSlabSegments");
				F6TNpXbH95a();
			}
		}
	}

	public bool SelectFilterColumns
	{
		get
		{
			return EJZcjIo59dd;
		}
		set
		{
			if (EJZcjIo59dd != value)
			{
				EJZcjIo59dd = value;
				OnPropertyChanged("SelectFilterColumns");
			}
		}
	}

	public bool SelectFilterBeams
	{
		get
		{
			return N8ZcjyB9Gr7;
		}
		set
		{
			if (N8ZcjyB9Gr7 != value)
			{
				N8ZcjyB9Gr7 = value;
				OnPropertyChanged("SelectFilterBeams");
			}
		}
	}

	public bool SelectFilterSlabs
	{
		get
		{
			return bYCcjSHDPM3;
		}
		set
		{
			if (bYCcjSHDPM3 != value)
			{
				bYCcjSHDPM3 = value;
				OnPropertyChanged("SelectFilterSlabs");
			}
		}
	}

	public bool SelectFilterNodes
	{
		get
		{
			return SBLcjWPZQpv;
		}
		set
		{
			if (SBLcjWPZQpv != value)
			{
				SBLcjWPZQpv = value;
				OnPropertyChanged("SelectFilterNodes");
			}
		}
	}

	public ObservableCollection<HtColumn> SelectedColumns
	{
		[CompilerGenerated]
		get
		{
			return r4Qcj8Vuhlp;
		}
	}

	public ObservableCollection<HtBeam> SelectedBeams
	{
		[CompilerGenerated]
		get
		{
			return cqjcj5ZIWGj;
		}
	}

	public ObservableCollection<HtSlab> SelectedSlabs
	{
		[CompilerGenerated]
		get
		{
			return FmXcjudgb5j;
		}
	}

	public ObservableCollection<HtNode> SelectedNodes
	{
		[CompilerGenerated]
		get
		{
			return M6bcj1yFywR;
		}
	}

	public bool HasAnySelection
	{
		get
		{
			if (!IsElementSelected && SelectedBeams.Count + SelectedColumns.Count + SelectedSlabs.Count + SelectedNodes.Count <= 0)
			{
				if (FoundationEngine == null)
				{
					return false;
				}
				if (FoundationEngine.SelectedPileCap != null || FoundationEngine.SelectedPileCaps.Count > 0 || FoundationEngine.SelectedTieBeam != null || FoundationEngine.SelectedStripFooting != null || FoundationEngine.SelectedStripFootings.Count > 0)
				{
					return true;
				}
				return FoundationEngine.HasSelectedSingleFooting;
			}
			return true;
		}
	}

	public string SelectionCountSummary
	{
		get
		{
			int num = SelectedBeams.Count + ((yiTcxzOangB != null && !SelectedBeams.Contains(yiTcxzOangB)) ? 1 : 0);
			int num2 = SelectedColumns.Count + ((JS0cmVKROx6 != null && !SelectedColumns.Contains(JS0cmVKROx6)) ? 1 : 0);
			int num3 = SelectedSlabs.Count + ((CLHcmnJSP6J != null && !SelectedSlabs.Contains(CLHcmnJSP6J)) ? 1 : 0);
			int count = SelectedNodes.Count;
			int num4 = ((FoundationEngine != null) ? (FoundationEngine.SelectedPileCaps.Count + ((FoundationEngine.SelectedPileCap != null && !FoundationEngine.SelectedPileCaps.Contains(FoundationEngine.SelectedPileCap)) ? 1 : 0)) : 0);
			int num5 = ((FoundationEngine?.SelectedTieBeam != null) ? 1 : 0);
			int num6 = ((FoundationEngine != null) ? (FoundationEngine.SelectedStripFootings.Count + ((FoundationEngine.SelectedStripFooting != null && !FoundationEngine.SelectedStripFootings.Contains(FoundationEngine.SelectedStripFooting)) ? 1 : 0)) : 0);
			int num7 = ((FoundationEngine?.SelectedSingleFooting != null) ? 1 : 0);
			int num8 = num + num2 + num3 + count + num4 + num5 + num6 + num7;
			if (num8 == 0)
			{
				return "Chưa chọn phần tử nào";
			}
			List<string> list = new List<string>();
			if (num > 0)
			{
				list.Add($"{num} Dầm");
			}
			if (num2 > 0)
			{
				list.Add($"{num2} Cột");
			}
			if (num5 > 0)
			{
				list.Add($"{num5} Dầm giằng");
			}
			if (num6 > 0)
			{
				list.Add($"{num6} Dải móng băng");
			}
			if (num7 > 0)
			{
				list.Add("1 Móng đơn (" + FoundationEngine.SelectedSingleFooting.Name + ")");
			}
			if (num4 > 0)
			{
				list.Add($"{num4} Đài cọc");
			}
			if (num3 > 0)
			{
				list.Add($"{num3} Sàn");
			}
			if (count > 0)
			{
				list.Add($"{count} Nút");
			}
			return $"Đang chọn ({num8}): {string.Join(", ", list)}";
		}
	}

	public bool IsPlanZOffsetEnabled => !dGtcUyIYoqT;

	public double PlanZOffset
	{
		get
		{
			return CLEcj7C0nv2;
		}
		set
		{
			CLEcj7C0nv2 = value;
			OnPropertyChanged("PlanZOffset");
		}
	}

	public bool EnableSnapGrid
	{
		get
		{
			return yQpcjOU8EA9;
		}
		set
		{
			yQpcjOU8EA9 = value;
			OnPropertyChanged("EnableSnapGrid");
		}
	}

	public bool EnableSnapEndpoint
	{
		get
		{
			return lhHcjqTM2XE;
		}
		set
		{
			lhHcjqTM2XE = value;
			OnPropertyChanged("EnableSnapEndpoint");
		}
	}

	public bool EnableSnapMidpoint
	{
		get
		{
			return pUBcjgn6MoI;
		}
		set
		{
			pUBcjgn6MoI = value;
			OnPropertyChanged("EnableSnapMidpoint");
		}
	}

	public bool EnableSnapIntersection
	{
		get
		{
			return rmWcjaAfGYp;
		}
		set
		{
			rmWcjaAfGYp = value;
			OnPropertyChanged("EnableSnapIntersection");
		}
	}

	public bool EnableSnapCenter
	{
		get
		{
			return LQUcjKSwD0g;
		}
		set
		{
			LQUcjKSwD0g = value;
			OnPropertyChanged("EnableSnapCenter");
		}
	}

	public bool EnableSnapPerpendicular
	{
		get
		{
			return nL3cjEHCQSA;
		}
		set
		{
			nL3cjEHCQSA = value;
			OnPropertyChanged("EnableSnapPerpendicular");
		}
	}

	public bool EnableSnapNearest
	{
		get
		{
			return VUjcj4xtGDn;
		}
		set
		{
			VUjcj4xtGDn = value;
			OnPropertyChanged("EnableSnapNearest");
		}
	}

	public bool EnableSnapOrtho
	{
		get
		{
			return Ra2cjoXQphF;
		}
		set
		{
			Ra2cjoXQphF = value;
			OnPropertyChanged("EnableSnapOrtho");
		}
	}

	public string BeamDrawSubMode
	{
		get
		{
			return NLdcjkrochB;
		}
		set
		{
			if (NLdcjkrochB != value)
			{
				NLdcjkrochB = value ?? "2Point";
				OnPropertyChanged("BeamDrawSubMode");
				OnPropertyChanged("IsBeamOffsetMode");
			}
		}
	}

	public bool IsBeamOffsetMode => NLdcjkrochB == "Offset";

	public double BeamOffsetDistance
	{
		get
		{
			return uCWcjAbaH3H;
		}
		set
		{
			uCWcjAbaH3H = value;
			OnPropertyChanged("BeamOffsetDistance");
		}
	}

	public string BeamReleaseType
	{
		get
		{
			return YfZcjFoIlDk;
		}
		set
		{
			YfZcjFoIlDk = value;
			OnPropertyChanged("BeamReleaseType");
		}
	}

	public string QuickBeamOrientation
	{
		get
		{
			return iU9cjYjkPfx;
		}
		set
		{
			iU9cjYjkPfx = value;
			OnPropertyChanged("QuickBeamOrientation");
		}
	}

	public bool QuickBeamAutoSplit
	{
		[CompilerGenerated]
		get
		{
			return UDQcjdsqEQ2;
		}
		[CompilerGenerated]
		set
		{
			UDQcjdsqEQ2 = value;
		}
	}

	public bool QuickBeamSkipExisting
	{
		[CompilerGenerated]
		get
		{
			return PPDcjp0ABcX;
		}
		[CompilerGenerated]
		set
		{
			PPDcjp0ABcX = value;
		}
	}

	public double QuickColumnRotation
	{
		get
		{
			return AN1cjti9gCA;
		}
		set
		{
			if (!(Math.Abs(AN1cjti9gCA - value) <= 0.0001))
			{
				AN1cjti9gCA = value;
				OnPropertyChanged("QuickColumnRotation");
				DCkcHtDjxdb?.Invoke();
			}
		}
	}

	public ObservableCollection<string> AvailableColumnStoryRanges
	{
		[CompilerGenerated]
		get
		{
			return EB5cjzyKDEo;
		}
	}

	public string QuickColumnStoryRange
	{
		get
		{
			return aQEcNV7GqZx;
		}
		set
		{
			if (aQEcNV7GqZx != value)
			{
				aQEcNV7GqZx = value;
				OnPropertyChanged("QuickColumnStoryRange");
			}
		}
	}

	public string QuickColumnJustification
	{
		[CompilerGenerated]
		get
		{
			return ckYcNnb1oRi;
		}
		[CompilerGenerated]
		set
		{
			ckYcNnb1oRi = value;
		}
	}

	public ObservableCollection<string> AvailableSlabThicknesses
	{
		[CompilerGenerated]
		get
		{
			return CsacNsegIMl;
		}
	}

	public string SelectedSlabThickness
	{
		get
		{
			return XIJcNH1VqrJ;
		}
		set
		{
			XIJcNH1VqrJ = value;
			OnPropertyChanged("SelectedSlabThickness");
			OnPropertyChanged("SlabThickness");
		}
	}

	public double SlabThickness
	{
		get
		{
			if (double.TryParse(XIJcNH1VqrJ, out var result))
			{
				return result / 1000.0;
			}
			return 0.12;
		}
	}

	public string SlabDiaphragm
	{
		[CompilerGenerated]
		get
		{
			return PxmcNUncjJS;
		}
		[CompilerGenerated]
		set
		{
			PxmcNUncjJS = value;
		}
	}

	public string SlabDrawMethod
	{
		[CompilerGenerated]
		get
		{
			return Kq0cNLvN9rh;
		}
		[CompilerGenerated]
		set
		{
			Kq0cNLvN9rh = value;
		}
	}

	public string OpeningHostType
	{
		get
		{
			return p7NcNCnvPOD;
		}
		set
		{
			p7NcNCnvPOD = value;
			OnPropertyChanged("OpeningHostType");
		}
	}

	public double OpeningWidth
	{
		get
		{
			return zEkcNiVO1Gh;
		}
		set
		{
			zEkcNiVO1Gh = value;
			OnPropertyChanged("OpeningWidth");
		}
	}

	public double OpeningLength
	{
		get
		{
			return LH3cNemjFjj;
		}
		set
		{
			LH3cNemjFjj = value;
			OnPropertyChanged("OpeningLength");
		}
	}

	public bool IsBeamQuickInputMode
	{
		get
		{
			return r66cNlFAFbc;
		}
		set
		{
			if (r66cNlFAFbc != value)
			{
				r66cNlFAFbc = value;
				OnPropertyChanged("IsBeamQuickInputMode");
				OnPropertyChanged("IsBeamLibraryMode");
			}
		}
	}

	public bool IsBeamLibraryMode
	{
		get
		{
			return !r66cNlFAFbc;
		}
		set
		{
			if (r66cNlFAFbc == value)
			{
				r66cNlFAFbc = !value;
				OnPropertyChanged("IsBeamLibraryMode");
				OnPropertyChanged("IsBeamQuickInputMode");
			}
		}
	}

	public bool IsConcreteRectSelected => SelectedModalShapeType == HtSectionShapeType.ConcreteRect;

	public bool IsConcreteCircleSelected => SelectedModalShapeType == HtSectionShapeType.ConcreteCircle;

	public bool IsConcreteTeeSelected => SelectedModalShapeType == HtSectionShapeType.ConcreteTee;

	public bool IsConcreteISelected => SelectedModalShapeType == HtSectionShapeType.ConcreteI;

	public bool IsSteelISelected => SelectedModalShapeType == HtSectionShapeType.SteelI;

	public bool IsSteelBoxSelected => SelectedModalShapeType == HtSectionShapeType.SteelBox;

	public bool IsSteelPipeSelected => SelectedModalShapeType == HtSectionShapeType.SteelPipe;

	public bool IsSteelChannelSelected => SelectedModalShapeType == HtSectionShapeType.SteelChannel;

	public bool IsSteelAngleSelected => SelectedModalShapeType == HtSectionShapeType.SteelAngle;

	public bool IsSteelTeeSelected => SelectedModalShapeType == HtSectionShapeType.SteelTee;

	public bool IsSteelDoubleAngleSelected => SelectedModalShapeType == HtSectionShapeType.SteelDoubleAngle;

	public bool IsSteelDoubleChannelSelected => SelectedModalShapeType == HtSectionShapeType.SteelDoubleChannel;

	public ICommand CancelCurrentDrawingCommand
	{
		[CompilerGenerated]
		get
		{
			return u7mcNMGPjJH;
		}
		[CompilerGenerated]
		private set
		{
			u7mcNMGPjJH = value;
		}
	}

	public ICommand SelectToolCommand
	{
		[CompilerGenerated]
		get
		{
			return Ii8cN9QGwTw;
		}
		[CompilerGenerated]
		private set
		{
			Ii8cN9QGwTw = value;
		}
	}

	public ICommand CloseToolOptionsCommand
	{
		[CompilerGenerated]
		get
		{
			return iFycNxS6FSh;
		}
		[CompilerGenerated]
		private set
		{
			iFycNxS6FSh = value;
		}
	}

	public ICommand ToggleToolOptionsCommand
	{
		[CompilerGenerated]
		get
		{
			return CMmcNmuqKb4;
		}
		[CompilerGenerated]
		private set
		{
			CMmcNmuqKb4 = value;
		}
	}

	public ICommand SetBeamDrawSubModeCommand
	{
		[CompilerGenerated]
		get
		{
			return HrbcNjShGGL;
		}
		[CompilerGenerated]
		private set
		{
			HrbcNjShGGL = value;
		}
	}

	public ICommand SetColumnPlacementModeCommand
	{
		[CompilerGenerated]
		get
		{
			return bZ0cNNSctlF;
		}
		[CompilerGenerated]
		private set
		{
			bZ0cNNSctlF = value;
		}
	}

	public ICommand SetBeamPlacementModeCommand
	{
		[CompilerGenerated]
		get
		{
			return xBmcNcTMM5X;
		}
		[CompilerGenerated]
		private set
		{
			xBmcNcTMM5X = value;
		}
	}

	public ICommand SetSlabDrawModeCommand
	{
		[CompilerGenerated]
		get
		{
			return tX5cNT6eV7U;
		}
		[CompilerGenerated]
		private set
		{
			tX5cNT6eV7U = value;
		}
	}

	public ICommand ClearSelectionCommand
	{
		[CompilerGenerated]
		get
		{
			return sXRcN3aMTvp;
		}
		[CompilerGenerated]
		private set
		{
			sXRcN3aMTvp = value;
		}
	}

	public ICommand ToggleAllSnapsCommand
	{
		[CompilerGenerated]
		get
		{
			return ewQcNZ8IsEY;
		}
		[CompilerGenerated]
		private set
		{
			ewQcNZ8IsEY = value;
		}
	}

	public ICommand ApplyToolActionCommand
	{
		[CompilerGenerated]
		get
		{
			return yy4cNPZxoML;
		}
		[CompilerGenerated]
		private set
		{
			yy4cNPZxoML = value;
		}
	}

	public ICommand SetOpeningPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return UXxcNRNjGVv;
		}
		[CompilerGenerated]
		private set
		{
			UXxcNRNjGVv = value;
		}
	}

	public ICommand SetColumnRotationCommand
	{
		[CompilerGenerated]
		get
		{
			return dW1cNJ4rnUW;
		}
		[CompilerGenerated]
		private set
		{
			dW1cNJ4rnUW = value;
		}
	}

	public ICommand DockSpreadsheetCommand
	{
		[CompilerGenerated]
		get
		{
			return F4BcNDt9kmO;
		}
		[CompilerGenerated]
		private set
		{
			F4BcNDt9kmO = value;
		}
	}

	public ICommand SetDrawerHeightCommand
	{
		[CompilerGenerated]
		get
		{
			return qgQcNbIBOhg;
		}
		[CompilerGenerated]
		private set
		{
			qgQcNbIBOhg = value;
		}
	}

	public double SplitDistanceInput
	{
		get
		{
			return BdKcNvbeNFL;
		}
		set
		{
			double num = Math.Max(0.1, value);
			if (Math.Abs(BdKcNvbeNFL - num) > 0.0001)
			{
				BdKcNvbeNFL = num;
				OnPropertyChanged("SplitDistanceInput");
			}
		}
	}

	IEnumerable<HtSectionCatalogItem> IMaterialDefinitionHost.CatalogSections => CatalogSections;

	IList<string> ILoadCaseDisplayHost.AvailableCaseItems => AvailableCaseItems;

	IList<string> ILoadComboHost.AvailableCaseItems => AvailableCaseItems;

	public ObservableCollection<HtSectionCatalogItem> BeamSectionOptions
	{
		[CompilerGenerated]
		get
		{
			return N58cNBX8bNI;
		}
	}

	public ObservableCollection<HtSectionCatalogItem> ColumnSectionOptions
	{
		[CompilerGenerated]
		get
		{
			return Od5cNG6fQ4I;
		}
	}

	public HtSectionCatalogItem? SelectedBeamSectionItem
	{
		get
		{
			return FemMaterialLibrary.Find(Engine, SelectedBeamSection);
		}
		set
		{
			if (value != null && !string.Equals(value.SectionName, SelectedBeamSection, StringComparison.OrdinalIgnoreCase))
			{
				SelectedBeamSection = value.SectionName;
			}
		}
	}

	public HtSectionCatalogItem? SelectedColumnSectionItem
	{
		get
		{
			return FemMaterialLibrary.Find(Engine, SelectedColumnSection);
		}
		set
		{
			if (value != null && !string.Equals(value.SectionName, SelectedColumnSection, StringComparison.OrdinalIgnoreCase))
			{
				SelectedColumnSection = value.SectionName;
			}
		}
	}

	public string CurrentBeamSectionDisplay
	{
		get
		{
			HtSectionCatalogItem? selectedBeamSectionItem = SelectedBeamSectionItem;
			object obj;
			if (selectedBeamSectionItem != null)
			{
				obj = selectedBeamSectionItem.DisplayWithMaterial;
				if (obj != null)
				{
					goto IL_0025;
				}
			}
			else
			{
				obj = null;
			}
			obj = SelectedBeamSection ?? string.Empty;
			goto IL_0025;
			IL_0025:
			return (string)obj;
		}
	}

	public string CurrentColumnSectionDisplay
	{
		get
		{
			HtSectionCatalogItem? selectedColumnSectionItem = SelectedColumnSectionItem;
			object obj;
			if (selectedColumnSectionItem != null)
			{
				obj = selectedColumnSectionItem.DisplayWithMaterial;
				if (obj != null)
				{
					goto IL_0027;
				}
			}
			else
			{
				obj = null;
			}
			obj = SelectedColumnSection ?? string.Empty;
			goto IL_0027;
			IL_0027:
			return (string)obj;
		}
	}

	public string QuickBeamSectionText
	{
		get
		{
			return GMYcNhVbpbB;
		}
		set
		{
			GMYcNhVbpbB = value ?? string.Empty;
			OnPropertyChanged("QuickBeamSectionText");
		}
	}

	public string QuickColumnSectionText
	{
		get
		{
			return Oi3cNwYaGxC;
		}
		set
		{
			Oi3cNwYaGxC = value ?? string.Empty;
			OnPropertyChanged("QuickColumnSectionText");
		}
	}

	public ICommand ApplyQuickSectionCommand => lincNQFe2NS ?? (lincNQFe2NS = new RelayCommand((object object_3) =>
	{
		s3ANtvoNKOo(object_3 as string);
	}));

	public ICommand PickSectionFromSelectionCommand => u79cN61VF0W ?? (u79cN61VF0W = new RelayCommand((object object_3) =>
	{
		FI2NtBUpujp();
	}));

	public ICommand SelectSameSectionCommand => Kx4cNrDZkJ8 ?? (Kx4cNrDZkJ8 = new RelayCommand((object object_3) =>
	{
		eRRNtGLcI83();
	}));

	public bool IsColumnColorModeMaterial => SelectedColumnColorMode == ColumnColorMode.Material;

	public string SectionColorLegendTitle
	{
		get
		{
			if (SelectedColumnColorMode == ColumnColorMode.Material)
			{
				return "MÀU THEO VẬT LIỆU";
			}
			return "MÀU THEO TIẾT DIỆN";
		}
	}

	public ObservableCollection<string> SectionWarnings
	{
		[CompilerGenerated]
		get
		{
			return MxecNXQdZto;
		}
	}

	public bool HasSectionWarnings => SectionWarnings.Count > 0;

	public string SectionWarningSummary
	{
		get
		{
			if (SectionWarnings.Count != 0)
			{
				return $"⚠ {SectionWarnings.Count} cảnh báo tiết diện";
			}
			return string.Empty;
		}
	}

	public string SectionWarningDetail => string.Join(Environment.NewLine, SectionWarnings.Take(25));

	public ICommand ClearSectionWarningsCommand => Ni7cN2HlD7u ?? (Ni7cN2HlD7u = new RelayCommand((object object_3) =>
	{
		IEXcN0k7eIu.Clear();
		JK4Nt650gZF(FemMaterialLibrary.SSBNItimGwo(Engine));
	}));

	public event Action? RequestRedraw
	{
		[CompilerGenerated]
		add
		{
			Action action = DCkcHtDjxdb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref DCkcHtDjxdb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = DCkcHtDjxdb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref DCkcHtDjxdb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<double, double, double>? RequestFocus3DPoint
	{
		[CompilerGenerated]
		add
		{
			Action<double, double, double> action = mHbcHzHh3jX;
			Action<double, double, double> action2;
			do
			{
				action2 = action;
				Action<double, double, double> value2 = (Action<double, double, double>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref mHbcHzHh3jX, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<double, double, double> action = mHbcHzHh3jX;
			Action<double, double, double> action2;
			do
			{
				action2 = action;
				Action<double, double, double> value2 = (Action<double, double, double>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref mHbcHzHh3jX, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? RequestSectionPreviewRedraw
	{
		[CompilerGenerated]
		add
		{
			Action action = SOwce8cCwRt;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref SOwce8cCwRt, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = SOwce8cCwRt;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref SOwce8cCwRt, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? RequestReset3DView
	{
		[CompilerGenerated]
		add
		{
			Action action = d4Scxflm2iF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref d4Scxflm2iF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = d4Scxflm2iF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref d4Scxflm2iF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? RequestCancelDrawing
	{
		[CompilerGenerated]
		add
		{
			Action action = cCmcxInVGUK;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref cCmcxInVGUK, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = cCmcxInVGUK;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref cCmcxInVGUK, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void zfYNFI1M0Ok()
	{
		DCkcHtDjxdb?.Invoke();
	}

	public static System.Windows.Media.Color iPeNFyJx2QA(string? string_104)
	{
		if (!string.IsNullOrEmpty(string_104))
		{
			int num = Math.Abs(string_104.GetHashCode());
			return i9fcUjMCB57[num % i9fcUjMCB57.Length];
		}
		return System.Windows.Media.Color.FromRgb(148, 163, 184);
	}

	public static System.Windows.Media.Color HKWNFSpmuEF(string? string_104)
	{
		if (!string.IsNullOrEmpty(string_104))
		{
			int num = Math.Abs(string_104.GetHashCode());
			return i9fcUjMCB57[(num + 3) % i9fcUjMCB57.Length];
		}
		return System.Windows.Media.Color.FromRgb(148, 163, 184);
	}

	public static SolidColorBrush rxkNFWcwX3n(double double_48)
	{
		return new SolidColorBrush(XsuNF84p7Fs(double_48));
	}

	public static System.Windows.Media.Color XsuNF84p7Fs(double double_48)
	{
		if (double_48 > 0.001)
		{
			if (double_48 >= 1.0)
			{
				if (double_48 >= 1.2)
				{
					if (double_48 >= 2.0)
					{
						return System.Windows.Media.Color.FromRgb(59, 130, 246);
					}
					return System.Windows.Media.Color.FromRgb(34, 197, 94);
				}
				return System.Windows.Media.Color.FromRgb(249, 115, 22);
			}
			return System.Windows.Media.Color.FromRgb(239, 68, 68);
		}
		return System.Windows.Media.Color.FromRgb(148, 163, 184);
	}

	private void oi7NF5eHLAc()
	{
		try
		{
			Application current = Application.Current;
			if (current != null)
			{
				Dispatcher dispatcher = ((DispatcherObject)current).Dispatcher;
				if (dispatcher != null)
				{
					dispatcher.Invoke((Action)(() =>
					{
					}), (DispatcherPriority)7);
				}
			}
		}
		catch
		{
		}
	}

	public void y1dhwPJkOZZ(string string_104)
	{
		try
		{
			if (GS7cU7I62sX.Count >= 50)
			{
				List<FemUndoSnapshot> list = GS7cU7I62sX.Reverse().Skip(1).Reverse()
					.ToList();
				GS7cU7I62sX.Clear();
				foreach (FemUndoSnapshot item in list)
				{
					GS7cU7I62sX.Push(item);
				}
			}
			GS7cU7I62sX.Push(new FemUndoSnapshot(string_104, Engine, FoundationEngine));
			nw5cUOL1gbA.Clear();
			OnPropertyChanged("CanUndo");
			OnPropertyChanged("CanRedo");
		}
		catch
		{
		}
	}

	public void Undo()
	{
		if (GS7cU7I62sX.Count == 0)
		{
			return;
		}
		try
		{
			FemUndoSnapshot item = new FemUndoSnapshot("HienTai", Engine, FoundationEngine);
			nw5cUOL1gbA.Push(item);
			FemUndoSnapshot femUndoSnapshot = GS7cU7I62sX.Pop();
			femUndoSnapshot.dCsNFhhxymD(Engine, FoundationEngine);
			X2KNpkhD3iF();
			Tn0NpAopxoj();
			OnPropertyChanged("CanUndo");
			OnPropertyChanged("CanRedo");
			StatusMessage = "Da hoan tac (Undo): " + femUndoSnapshot.ActionName;
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi hoan tac: " + ex.Message;
		}
	}

	public void Redo()
	{
		if (nw5cUOL1gbA.Count == 0)
		{
			return;
		}
		try
		{
			FemUndoSnapshot item = new FemUndoSnapshot("HienTai", Engine, FoundationEngine);
			GS7cU7I62sX.Push(item);
			FemUndoSnapshot femUndoSnapshot = nw5cUOL1gbA.Pop();
			femUndoSnapshot.dCsNFhhxymD(Engine, FoundationEngine);
			X2KNpkhD3iF();
			Tn0NpAopxoj();
			OnPropertyChanged("CanUndo");
			OnPropertyChanged("CanRedo");
			StatusMessage = "Da lam lai (Redo): " + femUndoSnapshot.ActionName;
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi lam lai: " + ex.Message;
		}
	}

	public HtSectionCatalogItem UDYNFujOkH1()
	{
		HtSectionCatalogItem htSectionCatalogItem = new HtSectionCatalogItem
		{
			SectionName = ModalSectionName,
			Type = ModalSectionType,
			ShapeType = SelectedModalShapeType,
			MaterialKind = SelectedModalMaterialKind
		};
		HtMaterialDefinition? selectedModalMaterial = SelectedModalMaterial;
		object obj;
		if (selectedModalMaterial == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedModalMaterial.Name;
			if (obj != null)
			{
				goto IL_0053;
			}
		}
		obj = ((SelectedModalMaterialKind != HtMaterialKind.Steel) ? "B25" : "SS400");
		goto IL_0053;
		IL_0053:
		htSectionCatalogItem.MaterialName = (string)obj;
		HtMaterialDefinition? selectedModalMaterial2 = SelectedModalMaterial;
		object obj2;
		if (selectedModalMaterial2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedModalMaterial2.DisplayName;
			if (obj2 != null)
			{
				goto IL_009a;
			}
		}
		obj2 = ((SelectedModalMaterialKind != HtMaterialKind.Steel) ? "B25" : "SS400");
		goto IL_009a;
		IL_009a:
		htSectionCatalogItem.ConcreteMaterial = (string)obj2;
		htSectionCatalogItem.WidthB = ModalSectionB;
		htSectionCatalogItem.DepthH = ModalSectionH;
		htSectionCatalogItem.FlangeTf = ModalSectionTf;
		htSectionCatalogItem.WebTw = ModalSectionTw;
		htSectionCatalogItem.DiameterD = ModalSectionD;
		htSectionCatalogItem.WallThicknessT = ModalSectionT;
		htSectionCatalogItem.SeparationS = ModalSectionS;
		return htSectionCatalogItem;
	}

	public void SJcNF1KtC0H()
	{
		OnPropertyChanged("ModalSectionAreaDisplay");
		OnPropertyChanged("ModalSectionI3Display");
		OnPropertyChanged("ModalSectionI2Display");
		OnPropertyChanged("ModalSectionJDisplay");
		OnPropertyChanged("ModalSectionW3Display");
		OnPropertyChanged("ModalSectionW2Display");
		OnPropertyChanged("ModalSectionWeightDisplay");
		YGbNdBNQTSp();
	}

	public void wBbNF7sXjv1(string string_104)
	{
		if (string.IsNullOrWhiteSpace(string_104))
		{
			return;
		}
		string text = (ModalSectionName = string_104.Trim());
		if (!text.StartsWith("H", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("I", StringComparison.OrdinalIgnoreCase))
		{
			if (text.StartsWith("BOX", StringComparison.OrdinalIgnoreCase))
			{
				string[] array = text.Substring(3).Trim().Split('x');
				if (array.Length >= 3 && double.TryParse(array[0], out var result) && double.TryParse(array[1], out var result2) && double.TryParse(array[2], out var result3))
				{
					wQvceEDMvPs = result;
					vfAceKILp7L = result2;
					VvSce4aBQZ4 = result3;
					oaxceoMa77w = result3;
				}
			}
			else if (text.StartsWith("D", StringComparison.OrdinalIgnoreCase))
			{
				string[] array2 = text.Substring(1).Trim().Split('x');
				if (array2.Length < 2 || !double.TryParse(array2[0], out var result4) || !double.TryParse(array2[1], out var result5))
				{
					if (array2.Length == 1 && double.TryParse(array2[0], out var result6))
					{
						JGZcekSTSSV = result6;
					}
				}
				else
				{
					JGZcekSTSSV = result4;
					h6oceACD4CX = result5;
				}
			}
			else if (!text.StartsWith("C", StringComparison.OrdinalIgnoreCase))
			{
				if (!text.StartsWith("L", StringComparison.OrdinalIgnoreCase))
				{
					if (text.StartsWith("T", StringComparison.OrdinalIgnoreCase))
					{
						string[] array3 = text.TrimStart('T', 't', ' ').Split('x');
						if (array3.Length >= 4 && double.TryParse(array3[0], out var result7) && double.TryParse(array3[1], out var result8) && double.TryParse(array3[2], out var result9) && double.TryParse(array3[3], out var result10))
						{
							wQvceEDMvPs = result7;
							vfAceKILp7L = result8;
							oaxceoMa77w = result9;
							VvSce4aBQZ4 = result10;
						}
					}
					else if (text.StartsWith("2L", StringComparison.OrdinalIgnoreCase))
					{
						string[] array4 = text.Substring(2).Trim().Split('+');
						if (array4.Length == 2 && double.TryParse(array4[1], out var result11))
						{
							uM0ceFnBV2G = result11;
						}
						string[] array5 = array4[0].Split('x');
						if (array5.Length >= 3 && double.TryParse(array5[0], out var result12) && double.TryParse(array5[1], out var result13) && double.TryParse(array5[2], out var result14))
						{
							wQvceEDMvPs = result12;
							vfAceKILp7L = result13;
							h6oceACD4CX = result14;
						}
					}
					else if (text.StartsWith("2C", StringComparison.OrdinalIgnoreCase))
					{
						string[] array6 = text.Substring(2).Trim().Split('+');
						if (array6.Length == 2 && double.TryParse(array6[1], out var result15))
						{
							uM0ceFnBV2G = result15;
						}
						string[] array7 = array6[0].Split('x');
						if (array7.Length >= 4 && double.TryParse(array7[0], out var result16) && double.TryParse(array7[1], out var result17) && double.TryParse(array7[2], out var result18) && double.TryParse(array7[3], out var result19))
						{
							wQvceEDMvPs = result16;
							vfAceKILp7L = result17;
							oaxceoMa77w = result18;
							VvSce4aBQZ4 = result19;
						}
					}
					else
					{
						string[] array8 = text.Split('x');
						if (array8.Length == 2 && double.TryParse(array8[0], out var result20) && double.TryParse(array8[1], out var result21))
						{
							vfAceKILp7L = result20;
							wQvceEDMvPs = result21;
						}
					}
				}
				else
				{
					string[] array9 = text.TrimStart('L', 'l', ' ').Split('x');
					if (array9.Length >= 3 && double.TryParse(array9[0], out var result22) && double.TryParse(array9[1], out var result23) && double.TryParse(array9[2], out var result24))
					{
						wQvceEDMvPs = result22;
						vfAceKILp7L = result23;
						h6oceACD4CX = result24;
					}
				}
			}
			else
			{
				string[] array10 = text.TrimStart('C', 'c', ' ').Split('x');
				if (array10.Length >= 4 && double.TryParse(array10[0], out var result25) && double.TryParse(array10[1], out var result26) && double.TryParse(array10[2], out var result27) && double.TryParse(array10[3], out var result28))
				{
					wQvceEDMvPs = result25;
					vfAceKILp7L = result26;
					oaxceoMa77w = result27;
					VvSce4aBQZ4 = result28;
				}
			}
		}
		else
		{
			string[] array11 = text.TrimStart('H', 'h', 'I', 'i', ' ').Split('x');
			if (array11.Length >= 4 && double.TryParse(array11[0], out var result29) && double.TryParse(array11[1], out var result30) && double.TryParse(array11[2], out var result31) && double.TryParse(array11[3], out var result32))
			{
				wQvceEDMvPs = result29;
				vfAceKILp7L = result30;
				oaxceoMa77w = result31;
				VvSce4aBQZ4 = result32;
			}
		}
		OnPropertyChanged("ModalSectionB");
		OnPropertyChanged("ModalSectionH");
		OnPropertyChanged("ModalSectionTf");
		OnPropertyChanged("ModalSectionTw");
		OnPropertyChanged("ModalSectionD");
		OnPropertyChanged("ModalSectionT");
		OnPropertyChanged("ModalSectionS");
		SJcNF1KtC0H();
	}

	public HTAnalysisViewModel(UIDocument? uidocument_1)
	{
		ActiveInstance = this;
		UIDoc = uidocument_1;
		fmIcHdgQP4m = new HtAnalysisHandler(this);
		KQrcHpLc5XL = ExternalEvent.Create(Handler);
		Engine.FoundationEngine = FoundationEngine;
		SaveSessionCommand = new RelayCommand((object object_3) =>
		{
			CQkNpI2vGGu();
		});
		ExportSessionCommand = new RelayCommand((object object_3) =>
		{
			mgKNpSysMoJ();
		});
		ImportSessionCommand = new RelayCommand((object object_3) =>
		{
			SagNpWSAVI1();
		});
		LoadSessionFromRevitCommand = new RelayCommand((object object_3) =>
		{
			IMqNdYFXLNi();
		});
		MgBcCSLZ4Ap = new RelayCommand((object object_3) =>
		{
			a0BNdCeqR13(1);
		});
		G9icCW9G6io = new RelayCommand((object object_3) =>
		{
			a0BNdCeqR13(2);
		});
		GHhcC8M3fCk = new RelayCommand((object object_3) =>
		{
			a0BNdCeqR13();
		});
		lh4cxj8HwYN = new RelayCommand((object object_3) =>
		{
			pgaNp5nXTTv();
		});
		jM3cC5Noo1j = new RelayCommand((object object_3) =>
		{
			vpaNdxcjeAK();
		});
		asKcx2DqeIY = new RelayCommand((object object_3) =>
		{
			IsCanvasLightMode = !IsCanvasLightMode;
		});
		ExportBeamHtmlReportCommand = new RelayCommand((object object_3) =>
		{
			StructuralCalcReportExporter.rweNOB3rPGn(this, "BEAM");
		});
		XVYcxJZtfsN = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 != null)
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_0018;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "ALL";
			goto IL_0018;
			IL_0018:
			string string_ = (string)obj3;
			StructuralCalcReportExporter.rweNOB3rPGn(this, string_);
		});
		ExportFullCalculationReportCommand = new RelayCommand((object object_3) =>
		{
			FemCalcReportExporter.w6PNOMDo61W(this);
		});
		SelectToolCommand = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 != null)
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_000c;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "select";
			goto IL_000c;
			IL_000c:
			string text = (string)obj3;
			if (!(ActiveTool == text) || !IsToolOptionsOpen)
			{
				ActiveTool = text;
				IsToolOptionsOpen = text != "select";
			}
			else
			{
				HRcNpYRu5AL();
			}
		});
		SetColumnPlacementModeCommand = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 != null)
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_0017;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "ClickPoint";
			goto IL_0017;
			IL_0017:
			ColumnPlacementMode = (string)obj3;
		});
		SetBeamPlacementModeCommand = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 != null)
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_0017;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "2Point";
			goto IL_0017;
			IL_0017:
			BeamPlacementMode = (string)obj3;
		});
		SetSlabDrawModeCommand = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 != null)
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_0017;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "2CornerRect";
			goto IL_0017;
			IL_0017:
			SlabDrawMode = (string)obj3;
		});
		SetLoadPlacementModeCommand = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 != null)
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_0019;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "Frame";
			goto IL_0019;
			IL_0019:
			LoadPlacementMode = (string)obj3;
		});
		SetBeamLoadModeCommand = new RelayCommand((object object_3) =>
		{
			IsBeamQuickInputMode = object_3?.ToString() == "Quick";
		});
		SetFloorLoadModeCommand = new RelayCommand((object object_3) =>
		{
			IsFloorComboMode = object_3?.ToString() == "Combo";
		});
		ClearSelectionCommand = new RelayCommand((object object_3) =>
		{
			X2KNpkhD3iF();
		});
		CancelCurrentDrawingCommand = new RelayCommand((object object_3) =>
		{
			HRcNpYRu5AL();
		});
		CloseToolOptionsCommand = new RelayCommand((object object_3) =>
		{
			HRcNpYRu5AL();
		});
		ToggleToolOptionsCommand = new RelayCommand((object object_3) =>
		{
			IsToolOptionsOpen = !IsToolOptionsOpen;
		});
		SetBeamDrawSubModeCommand = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_0017;
				}
			}
			obj3 = "2Point";
			goto IL_0017;
			IL_0017:
			BeamDrawSubMode = (string)obj3;
		});
		ToggleAllSnapsCommand = new RelayCommand((object object_3) =>
		{
			aETNpFs8DX9(object_3?.ToString() == "all" || object_3 as bool? == true);
		});
		OpenSectionModalCommand = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_000b;
				}
			}
			obj3 = "add_beam";
			goto IL_000b;
			IL_000b:
			string[] array = ((string)obj3).Split('_', StringSplitOptions.None);
			string string_ = ((array.Length == 0) ? "add" : array[0]);
			string string_2 = ((array.Length > 1) ? array[1] : "beam");
			JT5Ndh0cyiE(string_, string_2);
		});
		CloseSectionModalCommand = new RelayCommand((object object_3) =>
		{
			IsSectionModalOpen = false;
		});
		SaveSectionModalCommand = new RelayCommand((object object_3) =>
		{
			c1mNdwBQZoy();
		});
		SelectShapeTypeCommand = new RelayCommand((object object_3) =>
		{
			if (!(object_3 is HtSectionShapeType selectedModalShapeType))
			{
				if (object_3 is string value && Enum.TryParse<HtSectionShapeType>(value, out var result))
				{
					SelectedModalShapeType = result;
				}
			}
			else
			{
				SelectedModalShapeType = selectedModalShapeType;
			}
		});
		SelectMaterialKindCommand = new RelayCommand((object object_3) =>
		{
			if (!(object_3 is HtMaterialKind selectedModalMaterialKind))
			{
				if (object_3 is string value && Enum.TryParse<HtMaterialKind>(value, out var result))
				{
					SelectedModalMaterialKind = result;
				}
			}
			else
			{
				SelectedModalMaterialKind = selectedModalMaterialKind;
			}
		});
		AutoSuggestSectionNameCommand = new RelayCommand((object object_3) =>
		{
			ModalSectionName = UDYNFujOkH1().DimensionsDisplay;
		});
		AddSectionCommand = new RelayCommand((object object_3) =>
		{
			JT5Ndh0cyiE("add", "beam");
		});
		EditSectionCommand = new RelayCommand((object object_3) =>
		{
			if (SelectedCatalogSection != null)
			{
				JT5Ndh0cyiE("edit", SelectedCatalogSection.Type.ToLower(), SelectedCatalogSection);
			}
			else
			{
				StatusMessage = "Vui long chon tiet dien can sua trong danh sach.";
			}
		});
		DeleteSectionCommand = new RelayCommand((object object_3) =>
		{
			CfQNdQ5KFD1();
		});
		UpdateSectionToModelCommand = new RelayCommand((object object_3) =>
		{
			R9mNd6JXWkX();
		});
		AddMaterialCommand = new RelayCommand((object object_3) =>
		{
			hh7Ndr5bDFs();
		});
		DeleteMaterialCommand = new RelayCommand((object object_3) =>
		{
			qDsNdXufiJm();
		});
		UpdateMaterialToModelCommand = new RelayCommand((object object_3) =>
		{
			r6HNd0IicUa();
		});
		UpdateBaseReactionsKeepLayoutCommand = new RelayCommand((object object_3) =>
		{
			LVDNYeN0Xk2();
		});
		ApplyToolActionCommand = new RelayCommand((object object_3) =>
		{
			y1dhwPJkOZZ("Gan lai tiet dien");
			int num = 0;
			List<HtBeam> list3 = ((SelectedBeams.Count > 0) ? SelectedBeams.ToList() : ((yiTcxzOangB != null) ? new List<HtBeam> { yiTcxzOangB } : new List<HtBeam>()));
			if (list3.Count > 0 && !string.IsNullOrEmpty(SelectedBeamSection))
			{
				HtSectionCatalogItem htSectionCatalogItem = Is8NdyUSihO("Beam");
				if (htSectionCatalogItem == null)
				{
					return;
				}
				foreach (HtBeam item in list3)
				{
					if (!item.IsNullSection)
					{
						FemMaterialLibrary.Assign(Engine, item, htSectionCatalogItem);
						num++;
					}
				}
			}
			if (FoundationEngine != null && FoundationEngine.SelectedTieBeam != null && !string.IsNullOrEmpty(SelectedBeamSection))
			{
				string[] array = FemMaterialLibrary.UmJNI1r88vu(SelectedBeamSection);
				if (array.Length >= 2 && double.TryParse(array[0], out var result) && double.TryParse(array[1], out var result2))
				{
					HtTieBeamModel? selectedTieBeam = FoundationEngine.SelectedTieBeam;
					selectedTieBeam.Width = result / 1000.0;
					selectedTieBeam.Height = result2 / 1000.0;
					num++;
				}
			}
			if (FoundationEngine != null)
			{
				List<HtStripFootingModel> list4 = ((FoundationEngine.SelectedStripFootings.Count <= 0) ? ((FoundationEngine.SelectedStripFooting != null) ? new List<HtStripFootingModel> { FoundationEngine.SelectedStripFooting } : new List<HtStripFootingModel>()) : FoundationEngine.SelectedStripFootings.ToList());
				if (list4.Count > 0)
				{
					double beamWidth = FoundationEngine.DefaultStripBeamWidth;
					double beamHeight = FoundationEngine.DefaultStripBeamHeight;
					if (!string.IsNullOrEmpty(SelectedBeamSection))
					{
						string[] array2 = FemMaterialLibrary.UmJNI1r88vu(SelectedBeamSection);
						if (array2.Length >= 2 && double.TryParse(array2[0], out var result3) && double.TryParse(array2[1], out var result4))
						{
							beamWidth = result3 / 1000.0;
							beamHeight = result4 / 1000.0;
						}
					}
					foreach (HtStripFootingModel item2 in list4)
					{
						item2.BeamWidth = beamWidth;
						item2.BeamHeight = beamHeight;
						item2.FlangeWidth = FoundationEngine.DefaultStripFlangeWidth;
						item2.FlangeThickness = FoundationEngine.DefaultStripFlangeThickness;
						num++;
					}
				}
			}
			List<HtColumn> list5 = ((SelectedColumns.Count > 0) ? SelectedColumns.ToList() : ((JS0cmVKROx6 == null) ? new List<HtColumn>() : new List<HtColumn> { JS0cmVKROx6 }));
			if (list5.Count > 0 && !string.IsNullOrEmpty(SelectedColumnSection))
			{
				HtSectionCatalogItem htSectionCatalogItem2 = Is8NdyUSihO("Column");
				if (htSectionCatalogItem2 == null)
				{
					return;
				}
				foreach (HtColumn item3 in list5)
				{
					FemMaterialLibrary.Assign(Engine, item3, htSectionCatalogItem2);
					num++;
				}
			}
			List<HtSlab> list6 = ((SelectedSlabs.Count > 0) ? SelectedSlabs.ToList() : ((CLHcmnJSP6J != null) ? new List<HtSlab> { CLHcmnJSP6J } : new List<HtSlab>()));
			if (list6.Count > 0)
			{
				double slabThickness = SlabThickness;
				foreach (HtSlab s in list6)
				{
					s.SectionItem = null;
					s.Thickness = slabThickness;
					if (Engine.FemModel != null)
					{
						FemPanel femPanel2 = Engine.FemModel.Panels.FirstOrDefault((FemPanel x) => x.Id == s.Id);
						if (femPanel2 != null)
						{
							femPanel2.Thickness = slabThickness;
						}
					}
					num++;
				}
			}
			if (num <= 0)
			{
				StatusMessage = "Vui long chon cau kien tren Canvas truoc khi bam Apply.";
			}
			else
			{
				LN4NdSqkkwx();
				StatusMessage = $"Da gan tiet dien thanh cong cho {num} cau kien.";
				Tn0NpAopxoj();
				DCkcHtDjxdb?.Invoke();
			}
		});
		SetOpeningPresetCommand = new RelayCommand((object object_3) =>
		{
			if (object_3 is string text)
			{
				string[] array = text.ToLower().Split('x');
				if (array.Length != 2 || !double.TryParse(array[0], out var result) || !double.TryParse(array[1], out var result2))
				{
					if (text.StartsWith("d") && double.TryParse(text.Substring(1), out var result3))
					{
						OpeningShapeMethod = "Circle / Duct (Dia)";
						OpeningWidth = result3;
						OpeningLength = result3;
						OnPropertyChanged("OpeningShapeMethod");
					}
				}
				else
				{
					OpeningWidth = result;
					OpeningLength = result2;
				}
			}
		});
		SetSupportPresetCommand = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 != null)
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_0012;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "Fixed";
			goto IL_0012;
			IL_0012:
			switch ((string)obj3)
			{
			case "Fixed":
				SupportRz = true;
				SupportRy = true;
				SupportRx = true;
				SupportUz = true;
				SupportUy = true;
				SupportUx = true;
				break;
			case "Roller":
				SupportUz = true;
				SupportRz = false;
				SupportRy = false;
				SupportRx = false;
				SupportUy = false;
				SupportUx = false;
				break;
			case "Free":
				SupportRz = false;
				SupportRy = false;
				SupportRx = false;
				SupportUz = false;
				SupportUy = false;
				SupportUx = false;
				break;
			case "Pinned":
				SupportUz = true;
				SupportUy = true;
				SupportUx = true;
				SupportRz = false;
				SupportRy = false;
				SupportRx = false;
				break;
			}
			OnPropertyChanged("SupportUx");
			OnPropertyChanged("SupportUy");
			OnPropertyChanged("SupportUz");
			OnPropertyChanged("SupportRx");
			OnPropertyChanged("SupportRy");
			OnPropertyChanged("SupportRz");
		});
		SetShellLoadPresetCommand = new RelayCommand((object object_3) =>
		{
			if (object_3 != null && double.TryParse(object_3.ToString(), out var result))
			{
				ShellLoadPressureP = result;
				OnPropertyChanged("ShellLoadPressureP");
			}
		});
		SetColumnRotationCommand = new RelayCommand((object object_3) =>
		{
			if (object_3 != null && double.TryParse(object_3.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				QuickColumnRotation = result;
			}
		});
		zKfc9Frryq9 = new RelayCommand((object object_3) =>
		{
			crFNphwmtcB();
		}, (object object_3) => !F3QcxMnYr8M);
		CancelAnalysisCommand = new RelayCommand((object object_3) =>
		{
			ltmcx9bcIJb?.Cancel();
		}, (object object_3) => F3QcxMnYr8M && IsAnalysisCancellable);
		sVwc9wK4lu0 = new RelayCommand((object object_3) =>
		{
			m8GNp3ucHae();
		});
		Vl8c9QaSU1I = new RelayCommand((object object_3) =>
		{
			IsFinderOpen = false;
		});
		raIc96bDGVE = new RelayCommand((object object_3) =>
		{
			LcFNpZhvWeB(bool_110: false);
		});
		I1Ecx0AYCXH = new RelayCommand((object object_3) =>
		{
			LcFNpZhvWeB(bool_110: true);
		});
		SBjc9r8BUuK = new RelayCommand((object object_3) =>
		{
			mtBNpRRcL0W();
		});
		RHSc9XYhHX4 = new RelayCommand((object object_3) =>
		{
			kGRNpJ8fxso();
		});
		e6fc90JDMXL = new RelayCommand((object object_3) =>
		{
			qQINpPtn7bP(SelectedFinderItem);
		});
		xqkcxTrnDyG = new RelayCommand((object object_3) =>
		{
			PfTNpfw5E8T();
		});
		SelectSectionsSubTabCommand = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_0017;
				}
			}
			obj3 = "sections";
			goto IL_0017;
			IL_0017:
			SectionsSubTab = (string)obj3;
		});
		SelectResultsSubTabCommand = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 != null)
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_0017;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "beams";
			goto IL_0017;
			IL_0017:
			ResultsSubTab = (string)obj3;
		});
		qe8cx3leBNQ = new RelayCommand((object object_3) =>
		{
			string text = LogFilePath;
			if (!File.Exists(text))
			{
				text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Logs", "revit_import_error.log");
			}
			if (!File.Exists(text))
			{
				StatusMessage = "Chua co file log: " + text;
				return;
			}
			try
			{
				Process.Start(new ProcessStartInfo(text)
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				StatusMessage = "Khong the mo file log: " + ex.Message;
			}
		});
		cLbcxZhknqk = new RelayCommand((object object_3) =>
		{
			ImportErrorDetails = "";
		});
		CT5cxPUeENs = OpenLogFileCommand;
		UE7cxRo3oxF = OpenLogFileCommand;
		fu1cUJjbBBN = new RelayCommand((object object_3) =>
		{
			YCUNFdLHPjJ();
		});
		siWcmFDEnKx = new RelayCommand((object object_3) =>
		{
			DCkcHtDjxdb?.Invoke();
		});
		FvtcUDR2uRw = new RelayCommand((object object_3) =>
		{
			IsCompareTableVisible = !IsCompareTableVisible;
		});
		sZvc9YeIXWR = new RelayCommand((object object_3) =>
		{
			IsForceSettingsOpen = !IsForceSettingsOpen;
		});
		Jrlc9daXOJG = new RelayCommand((object object_3) =>
		{
			SelectedForceComponent = DisplayMode;
			DlgScale = DiagramScale;
			DlgFill = IsFillDiagram;
			DlgValues = IsShowValues;
			DlgFilterSmallValues = IsFilterSmallValues;
			DlgMinThreshold = MinDisplayThreshold;
			DlgDistinguishSigns = IsDistinguishSigns;
			IsForceSettingsOpen = true;
		});
		kj6c9pMQNdU = new RelayCommand((object object_3) =>
		{
			IsForceSettingsOpen = false;
		});
		k4kc9tQOgD4 = new RelayCommand((object object_3) =>
		{
			DisplayMode = SelectedForceComponent;
			DiagramScale = DlgScale;
			IsFillDiagram = DlgFill;
			IsShowValues = DlgValues;
			IsFilterSmallValues = DlgFilterSmallValues;
			MinDisplayThreshold = DlgMinThreshold;
			IsDistinguishSigns = DlgDistinguishSigns;
			IsForceSettingsOpen = false;
			if (HasValidResults)
			{
				RunAnalysis();
			}
			else
			{
				DCkcHtDjxdb?.Invoke();
			}
		});
		NuSc9zu94Bl = ApplyForceSettingsCommand;
		NPRcmY1kocu = new RelayCommand((object object_3) =>
		{
			if (object_3 is string dialogTab)
			{
				DialogTab = dialogTab;
			}
		});
		sj1cmdnerO8 = new RelayCommand((object object_3) =>
		{
			if (object_3 is string viewType)
			{
				ViewType = viewType;
			}
		});
		pA2cUbuBMFR = new RelayCommand((object object_3) =>
		{
			if (object_3 is string dataSource)
			{
				DataSource = dataSource;
			}
		});
		oabcxVbd1MD = new RelayCommand((object object_3) =>
		{
			if (object_3 is string text)
			{
				SelectedForceComponent = text;
				if (!IsShowForces)
				{
					IsShowForces = true;
				}
				switch (text)
				{
				case "shellMxx":
				case "shellMyy":
				case "shellMxy":
				case "shellUz":
					FoundationEngine.DisplayMode = text;
					FoundationEngine.ShowCapStressContour = true;
					FoundationEngine.ShowBeamMoments = false;
					FoundationEngine.ShowBeamShears = false;
					break;
				case "V2":
					FoundationEngine.ShowBeamShears = true;
					FoundationEngine.ShowBeamMoments = false;
					break;
				case "M3":
					FoundationEngine.ShowBeamMoments = true;
					FoundationEngine.ShowBeamShears = false;
					break;
				default:
					FoundationEngine.ShowBeamMoments = false;
					FoundationEngine.ShowBeamShears = false;
					break;
				}
				DCkcHtDjxdb?.Invoke();
			}
		});
		SelectRightTabCommand = new RelayCommand((object object_3) =>
		{
			object obj3;
			if (object_3 != null)
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_000c;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "properties";
			goto IL_000c;
			IL_000c:
			string text = (SelectedRightTab = (string)obj3);
			FoundationInspectorTab = ((!(text == "properties")) ? text : "design");
			DCkcHtDjxdb?.Invoke();
		});
		ToggleRightInspectorCommand = new RelayCommand((object object_3) =>
		{
			IsRightInspectorOpen = !IsRightInspectorOpen;
		});
		ResetDiagramScaleCommand = new RelayCommand((object object_3) =>
		{
			DiagramScale = 1.0;
		});
		BhDcmpwSonY = new RelayCommand((object object_3) =>
		{
			if (int.TryParse(object_3?.ToString(), out var result))
			{
				GALNpp7VV7V(result);
			}
		});
		msdcmted1UV = new RelayCommand((object object_3) =>
		{
			GALNpp7VV7V(1);
		});
		kqBcmzKSOj7 = new RelayCommand((object object_3) =>
		{
			GALNpp7VV7V(-1);
		});
		HfvcUvlcDlM = new RelayCommand((object object_3) =>
		{
			rM2Npg5rFe9(1);
		});
		mcFcUBHL1oq = new RelayCommand((object object_3) =>
		{
			rM2Npg5rFe9(-1);
		});
		YdlcjVtS1kR = new RelayCommand((object object_3) =>
		{
			NGeNpzv3wmO(1);
		});
		yCjcjnrtOl5 = new RelayCommand((object object_3) =>
		{
			NGeNpzv3wmO(-1);
		});
		GuQcjswWr9v = new RelayCommand((object object_3) =>
		{
			IsShowColumns = !IsShowColumns;
			FoundationEngine.ShowColumns = IsShowColumns;
			DCkcHtDjxdb?.Invoke();
		});
		WOjcjHWowVF = new RelayCommand((object object_3) =>
		{
			IsShowBeams = !IsShowBeams;
			FoundationEngine.ShowTieBeams = IsShowBeams;
			DCkcHtDjxdb?.Invoke();
		});
		eyTcjUfR3Q3 = new RelayCommand((object object_3) =>
		{
			IsShowSlabs = !IsShowSlabs;
			FoundationEngine.ShowPileCaps = IsShowSlabs;
			DCkcHtDjxdb?.Invoke();
		});
		PCEcjLLdYVI = new RelayCommand((object object_3) =>
		{
			IsShowGrids = !IsShowGrids;
			FoundationEngine.ShowGrids = IsShowGrids;
			DCkcHtDjxdb?.Invoke();
		});
		XJvcjCOH87F = new RelayCommand((object object_3) =>
		{
			IsShowValues = !IsShowValues;
			DCkcHtDjxdb?.Invoke();
		});
		xbMcjiCpZub = new RelayCommand((object object_3) =>
		{
			if (int.TryParse(object_3?.ToString(), out var result))
			{
				ActiveModule = result;
			}
		});
		c6fcjeyjjZ6 = new RelayCommand((object object_3) =>
		{
			if (object_3 is string activeViewTab)
			{
				ActiveViewTab = activeViewTab;
			}
		});
		eTFcjlyhySr = new RelayCommand((object object_3) =>
		{
			if (object_3 is string activeDockTab)
			{
				ActiveDockTab = activeDockTab;
				IsBottomDockExpanded = true;
			}
		});
		LRQci82cm05 = new RelayCommand((object object_3) =>
		{
			if (object_3 is string text)
			{
				ActiveRebarSubTab = text;
				ActiveDockTab = "rebar";
				IsBottomDockExpanded = true;
				if (text == "mapping" && BeamSpanMappingResults.Count == 0 && UIDoc != null)
				{
					pgaNp5nXTTv();
				}
			}
		});
		nEMcjMucMO8 = new RelayCommand((object object_3) =>
		{
			IsBottomDockExpanded = !IsBottomDockExpanded;
		});
		OpenDetachedSpreadsheetCommand = new RelayCommand((object object_3) =>
		{
			k3nNFzArRlq();
		});
		DockSpreadsheetCommand = new RelayCommand((object object_3) =>
		{
			L43Nt9WW3Yx();
		});
		SetDrawerHeightCommand = new RelayCommand((object object_3) =>
		{
			rPhNtxTEpMV(object_3);
		});
		FoundationEngine.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			OnPropertyChanged("SelectionCountSummary");
			OnPropertyChanged("IsFoundationPileCapSectionVisible");
			OnPropertyChanged("IsFoundationStripConfigSectionVisible");
			OnPropertyChanged("IsFoundationStripSelectedVisible");
			OnPropertyChanged("FoundationEngine");
			DCkcHtDjxdb?.Invoke();
		};
		OpenFoundationSettingsDialogCommand = new RelayCommand((object object_3) =>
		{
			YlPNYC0eWc8();
		});
		ImportBaseReactionsCommand = new RelayCommand((object object_3) =>
		{
			fkKNYiWquOw();
		});
		AutoLayoutPileCapsCommand = new RelayCommand((object object_3) =>
		{
			oblNYcxFtd0();
		});
		AutoLayoutStripFootingsCommand = new RelayCommand((object object_3) =>
		{
			POHNYTFYJO5();
		});
		StartDrawStripFootingCommand = new RelayCommand((object object_3) =>
		{
			IsDrawingStripFooting = !IsDrawingStripFooting;
			if (IsDrawingStripFooting)
			{
				IsDrawingTieBeam = false;
				ActiveTool = "drawStripFooting";
				StatusMessage = "Che do ve mong bang thu cong: Click 2 diem (hoac 2 cot) tren Canvas de tao dai mong bang (ho tro phuong xien bat ky)...";
			}
			else
			{
				ActiveTool = "select";
				StatusMessage = "Da tat che do ve mong bang.";
			}
			DCkcHtDjxdb?.Invoke();
		});
		AutoLayoutSingleFootingsCommand = new RelayCommand((object object_3) =>
		{
			AsrNY3XGBh0();
		});
		RunSingleFootingDesignCommand = new RelayCommand((object object_3) =>
		{
			spQNYZGtd2P();
		});
		ClearSingleFootingsCommand = new RelayCommand((object object_3) =>
		{
			axcNYPwMCYP();
		});
		OpenSingleFootingAuditWindowCommand = new RelayCommand((object object_3) =>
		{
			RQwNYh8r6Yd();
		});
		SetStripDirectionModeCommand = new RelayCommand((object object_3) =>
		{
			y1dhwPJkOZZ($"Doi phuong mong bang {object_3}");
			FoundationWorkspace foundationEngine = FoundationEngine;
			object obj3;
			if (object_3 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = object_3.ToString();
				if (obj3 != null)
				{
					goto IL_0048;
				}
			}
			obj3 = "both";
			goto IL_0048;
			IL_0048:
			foundationEngine.StripDirectionMode = (string)obj3;
			M10NYnhWY27();
			POHNYTFYJO5();
		});
		SetStripBoundaryModeCommand = new RelayCommand((object object_3) =>
		{
			if (bool.TryParse(object_3?.ToString(), out var result))
			{
				y1dhwPJkOZZ("Doi che do bien mong bang");
				FoundationEngine.StripOuterWingMode = result;
				M10NYnhWY27();
				POHNYTFYJO5();
			}
		});
		RunStripFootingFemCommand = new RelayCommand((object object_3) =>
		{
			PxwNYDkDuBA();
		});
		IterateStripFootingSettlementCommand = new RelayCommand((object object_3) =>
		{
			NVYNYbSc7CC();
		});
		ApplyStripSettingsToAllCommand = new RelayCommand((object object_3) =>
		{
			y1dhwPJkOZZ("Ap dung tiet dien cho toan bo dam mong bang");
			FoundationEngine.YL8Nvbakg8G();
			StatusMessage = "Da ap dung thiet lap tiet dien cho toan bo dam mong bang.";
			DCkcHtDjxdb?.Invoke();
		});
		ToggleStripCentricCommand = new RelayCommand((object object_3) =>
		{
			List<HtStripFootingModel> list3 = ((FoundationEngine.SelectedStripFootings.Count > 0) ? FoundationEngine.SelectedStripFootings.ToList() : ((FoundationEngine.SelectedStripFooting == null) ? new List<HtStripFootingModel>() : new List<HtStripFootingModel> { FoundationEngine.SelectedStripFooting }));
			if (list3.Count > 0)
			{
				y1dhwPJkOZZ($"Chuyen doi dung tam/lech tam {list3.Count} mong bang");
				foreach (HtStripFootingModel item4 in list3)
				{
					item4.IsCentric = !item4.IsCentric;
				}
				foreach (HtStripFootingModel stripFooting in FoundationEngine.StripFootings)
				{
					stripFooting.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting, FoundationEngine);
				}
				FoundationDesignCalculator.UdJNqV9W2Qp(FoundationEngine);
				StatusMessage = $"Da doi che do {list3.Count} mong bang.";
				DCkcHtDjxdb?.Invoke();
			}
		});
		ApplySelectedStripDimensionsCommand = new RelayCommand((object object_3) =>
		{
			List<HtStripFootingModel> list3 = ((FoundationEngine.SelectedStripFootings.Count > 0) ? FoundationEngine.SelectedStripFootings.ToList() : ((FoundationEngine.SelectedStripFooting == null) ? new List<HtStripFootingModel>() : new List<HtStripFootingModel> { FoundationEngine.SelectedStripFooting }));
			if (list3.Count > 0)
			{
				y1dhwPJkOZZ($"Cap nhat tiet dien cho {list3.Count} mong bang");
				HtStripFootingModel htStripFootingModel = FoundationEngine.SelectedStripFooting ?? list3[0];
				foreach (HtStripFootingModel item5 in list3)
				{
					if (item5 != htStripFootingModel)
					{
						item5.BeamWidth = htStripFootingModel.BeamWidth;
						item5.BeamHeight = htStripFootingModel.BeamHeight;
						item5.FlangeWidth = htStripFootingModel.FlangeWidth;
						item5.FlangeThickness = htStripFootingModel.FlangeThickness;
						item5.IsCentric = htStripFootingModel.IsCentric;
						item5.WingLeft = htStripFootingModel.WingLeft;
						item5.WingRight = htStripFootingModel.WingRight;
						item5.OverhangStart = htStripFootingModel.OverhangStart;
						item5.OverhangEnd = htStripFootingModel.OverhangEnd;
					}
				}
				foreach (HtStripFootingModel stripFooting2 in FoundationEngine.StripFootings)
				{
					stripFooting2.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting2, FoundationEngine);
				}
				FoundationDesignCalculator.UdJNqV9W2Qp(FoundationEngine);
				if (FoundationEngine.IsSolved)
				{
					FoundationDesignCalculator.pEuNqReugwy(FoundationEngine, FoundationEngine.MeshElementSize);
				}
				StatusMessage = $"Da cap nhat tiet dien cho {list3.Count} mong bang: B={htStripFootingModel.BeamSectionDisplay}, Canh={htStripFootingModel.FlangeDimensionsDisplay}.";
				DCkcHtDjxdb?.Invoke();
			}
		});
		FlipSelectedStripWingsCommand = new RelayCommand((object object_3) =>
		{
			List<HtStripFootingModel> list3 = ((FoundationEngine.SelectedStripFootings.Count > 0) ? FoundationEngine.SelectedStripFootings.ToList() : ((FoundationEngine.SelectedStripFooting != null) ? new List<HtStripFootingModel> { FoundationEngine.SelectedStripFooting } : new List<HtStripFootingModel>()));
			if (list3.Count > 0)
			{
				y1dhwPJkOZZ($"Lat canh {list3.Count} mong bang");
				foreach (HtStripFootingModel item6 in list3)
				{
					item6.FlipWings();
				}
				foreach (HtStripFootingModel stripFooting3 in FoundationEngine.StripFootings)
				{
					stripFooting3.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting3, FoundationEngine);
				}
				FoundationDesignCalculator.UdJNqV9W2Qp(FoundationEngine);
				if (FoundationEngine.IsSolved)
				{
					FoundationDesignCalculator.pEuNqReugwy(FoundationEngine, FoundationEngine.MeshElementSize);
				}
				StatusMessage = $"Da lat canh {list3.Count} mong bang.";
				DCkcHtDjxdb?.Invoke();
			}
		});
		AutoLayoutTieBeamsCommand = new RelayCommand((object object_3) =>
		{
			y1dhwPJkOZZ("Tu dong bo tri dam giang mong");
			int value = FoundationDesignCalculator.NrKNOkwvYYm(FoundationEngine, FoundationEngine.DefaultBeamWidth, FoundationEngine.DefaultBeamHeight);
			StatusMessage = $"Da tu dong tao {value} dam giang mong.";
			DCkcHtDjxdb?.Invoke();
		});
		StartDrawTieBeamCommand = new RelayCommand((object object_3) =>
		{
			IsDrawingTieBeam = !IsDrawingTieBeam;
			if (IsDrawingTieBeam)
			{
				IsDrawingStripFooting = false;
				ActiveTool = "drawTieBeam";
				StatusMessage = "Che do ve dam giang mong: Click diem thu nhat roi click diem thu hai tren Canvas (Ho tro bat diem tam dai, tam coc, giao luoi, Shift de khoa truc)...";
			}
			else
			{
				ActiveTool = "select";
				StatusMessage = "Da tat che do ve dam giang mong.";
			}
			FirstCapForTieBeam = null;
			DCkcHtDjxdb?.Invoke();
		});
		ChangeCapPresetCommand = new RelayCommand((object object_3) =>
		{
			if (object_3 is string text)
			{
				List<HtPileCapModel> list3 = ((FoundationEngine.SelectedPileCaps.Count > 0) ? FoundationEngine.SelectedPileCaps.ToList() : ((FoundationEngine.SelectedPileCap == null) ? new List<HtPileCapModel>() : new List<HtPileCapModel> { FoundationEngine.SelectedPileCap }));
				if (list3.Count > 0)
				{
					y1dhwPJkOZZ("Doi mau bo tri coc " + text);
					foreach (HtPileCapModel item7 in list3)
					{
						item7.PresetType = text;
					}
					DCkcHtDjxdb?.Invoke();
				}
			}
		});
		ChangeCapEccentricityCommand = new RelayCommand((object object_3) =>
		{
			if (object_3 is string text)
			{
				List<HtPileCapModel> list3 = ((FoundationEngine.SelectedPileCaps.Count > 0) ? FoundationEngine.SelectedPileCaps.ToList() : ((FoundationEngine.SelectedPileCap != null) ? new List<HtPileCapModel> { FoundationEngine.SelectedPileCap } : new List<HtPileCapModel>()));
				if (list3.Count > 0)
				{
					y1dhwPJkOZZ("Doi lech tam dai " + text);
					foreach (HtPileCapModel item8 in list3)
					{
						item8.EccentricityType = text;
					}
					DCkcHtDjxdb?.Invoke();
				}
			}
		});
		FlipCapXCommand = new RelayCommand((object object_3) =>
		{
			List<HtPileCapModel> list3 = ((FoundationEngine.SelectedPileCaps.Count > 0) ? FoundationEngine.SelectedPileCaps.ToList() : ((FoundationEngine.SelectedPileCap == null) ? new List<HtPileCapModel>() : new List<HtPileCapModel> { FoundationEngine.SelectedPileCap }));
			if (list3.Count > 0)
			{
				y1dhwPJkOZZ("Lat dai coc theo truc X");
				foreach (HtPileCapModel item9 in list3)
				{
					item9.FlipX();
				}
				DCkcHtDjxdb?.Invoke();
			}
		});
		FlipCapYCommand = new RelayCommand((object object_3) =>
		{
			List<HtPileCapModel> list3 = ((FoundationEngine.SelectedPileCaps.Count > 0) ? FoundationEngine.SelectedPileCaps.ToList() : ((FoundationEngine.SelectedPileCap != null) ? new List<HtPileCapModel> { FoundationEngine.SelectedPileCap } : new List<HtPileCapModel>()));
			if (list3.Count > 0)
			{
				y1dhwPJkOZZ("Lat dai coc theo truc Y");
				foreach (HtPileCapModel item10 in list3)
				{
					item10.FlipY();
				}
				DCkcHtDjxdb?.Invoke();
			}
		});
		RotateCapCommand = new RelayCommand((object object_3) =>
		{
			List<HtPileCapModel> list3 = ((FoundationEngine.SelectedPileCaps.Count > 0) ? FoundationEngine.SelectedPileCaps.ToList() : ((FoundationEngine.SelectedPileCap == null) ? new List<HtPileCapModel>() : new List<HtPileCapModel> { FoundationEngine.SelectedPileCap }));
			if (list3.Count > 0)
			{
				y1dhwPJkOZZ("Xoay dai coc");
				double result = 0.0;
				bool flag = object_3 != null && double.TryParse(object_3.ToString(), out result);
				foreach (HtPileCapModel item11 in list3)
				{
					if (flag)
					{
						item11.SetAngle(result);
					}
					else
					{
						item11.Rotate90();
					}
				}
				DCkcHtDjxdb?.Invoke();
			}
		});
		ChangeCapShapeTypeCommand = new RelayCommand((object object_3) =>
		{
			if (object_3 is string text)
			{
				List<HtPileCapModel> list3 = ((FoundationEngine.SelectedPileCaps.Count > 0) ? FoundationEngine.SelectedPileCaps.ToList() : ((FoundationEngine.SelectedPileCap == null) ? new List<HtPileCapModel>() : new List<HtPileCapModel> { FoundationEngine.SelectedPileCap }));
				if (list3.Count > 0)
				{
					y1dhwPJkOZZ("Doi kieu dang dai " + text);
					foreach (HtPileCapModel item12 in list3)
					{
						item12.CapShapeType = text;
					}
					DCkcHtDjxdb?.Invoke();
				}
			}
		});
		ClearFoundationSelectionCommand = new RelayCommand((object object_3) =>
		{
			FoundationEngine.znoNvDXXobd();
			DCkcHtDjxdb?.Invoke();
		});
		ApplyGlobalFoundationSettingsCommand = new RelayCommand((object object_3) =>
		{
			y1dhwPJkOZZ("Ap dung thiet lap chung cho toan bo dai mong");
			FoundationEngine.mqXNvvcJSpa();
			StatusMessage = "Da ap dung thiet lap chung cho toan bo dai mong.";
			DCkcHtDjxdb?.Invoke();
		});
		DeleteSelectedFoundationElementCommand = new RelayCommand((object object_3) =>
		{
			List<HtStripFootingModel> list3 = ((FoundationEngine.SelectedStripFootings.Count > 0) ? FoundationEngine.SelectedStripFootings.ToList() : ((FoundationEngine.SelectedStripFooting == null) ? new List<HtStripFootingModel>() : new List<HtStripFootingModel> { FoundationEngine.SelectedStripFooting }));
			if (list3.Count <= 0)
			{
				List<HtPileCapModel> list4 = ((FoundationEngine.SelectedPileCaps.Count > 0) ? FoundationEngine.SelectedPileCaps.ToList() : ((FoundationEngine.SelectedPileCap != null) ? new List<HtPileCapModel> { FoundationEngine.SelectedPileCap } : new List<HtPileCapModel>()));
				if (list4.Count <= 0)
				{
					if (FoundationEngine.SelectedTieBeam != null)
					{
						HtTieBeamModel selectedTieBeam = FoundationEngine.SelectedTieBeam;
						y1dhwPJkOZZ("Xoa dam giang mong " + selectedTieBeam.Name);
						FoundationEngine.TieBeams.Remove(selectedTieBeam);
						FoundationEngine.SelectedTieBeam = null;
						StatusMessage = "Da xoa dam giang mong " + selectedTieBeam.Name + ".";
						DCkcHtDjxdb?.Invoke();
					}
				}
				else
				{
					y1dhwPJkOZZ($"Xoa {list4.Count} dai mong");
					foreach (HtPileCapModel mgvG85Gl9ZK in list4)
					{
						FoundationEngine.PileCaps.Remove(mgvG85Gl9ZK);
						foreach (HtPileModel item13 in mgvG85Gl9ZK.Piles.ToList())
						{
							FoundationEngine.AllPiles.Remove(item13);
						}
						foreach (HtTieBeamModel item14 in FoundationEngine.TieBeams.Where((HtTieBeamModel tb) => tb.StartCapId == mgvG85Gl9ZK.Id || tb.EndCapId == mgvG85Gl9ZK.Id).ToList())
						{
							FoundationEngine.TieBeams.Remove(item14);
						}
					}
					FoundationEngine.znoNvDXXobd();
					StatusMessage = $"Da xoa {list4.Count} dai mong.";
					DCkcHtDjxdb?.Invoke();
				}
			}
			else
			{
				y1dhwPJkOZZ($"Xoa {list3.Count} dam mong bang");
				foreach (HtStripFootingModel item15 in list3)
				{
					FoundationEngine.StripFootings.Remove(item15);
				}
				FoundationEngine.SelectedStripFootings.Clear();
				FoundationEngine.SelectedStripFooting = null;
				foreach (HtStripFootingModel stripFooting4 in FoundationEngine.StripFootings)
				{
					stripFooting4.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting4, FoundationEngine);
				}
				FoundationDesignCalculator.UdJNqV9W2Qp(FoundationEngine);
				if (FoundationEngine.IsSolved)
				{
					FoundationDesignCalculator.pEuNqReugwy(FoundationEngine, FoundationEngine.MeshElementSize);
				}
				StatusMessage = $"Da xoa {list3.Count} dam mong bang.";
				DCkcHtDjxdb?.Invoke();
			}
		});
		RunFoundationFemCommand = new RelayCommand((object object_3) =>
		{
			PxwNYDkDuBA();
		});
		PreviewFoundationMeshCommand = new RelayCommand((object object_3) =>
		{
			vBGNYvxp3mG();
		});
		SyncFoundationSpringsTo3DModelCommand = new RelayCommand((object object_3) =>
		{
			nLsNYBZVZcD();
		});
		ExportFoundationToSafeCommand = new RelayCommand((object object_3) =>
		{
			qtZNYGtudJ6();
		});
		SelectFoundationSubTabCommand = new RelayCommand((object object_3) =>
		{
			if (object_3 is string activeFoundationSubTab)
			{
				ActiveFoundationSubTab = activeFoundationSubTab;
			}
		});
		SelectFoundationDisplayModeCommand = new RelayCommand((object object_3) =>
		{
			if (object_3 is string text)
			{
				bool flag = FoundationEngine.DisplayMode == text;
				switch (text)
				{
				case "Rebar":
					FoundationEngine.DisplayMode = ((!flag) ? "Rebar" : "Standard");
					break;
				case "Shears":
				case "BeamShears":
					if (flag && FoundationEngine.ShowBeamShears)
					{
						FoundationEngine.ShowBeamShears = false;
						FoundationEngine.DisplayMode = "Standard";
					}
					else
					{
						FoundationEngine.DisplayMode = text;
						FoundationEngine.ShowBeamShears = true;
						FoundationEngine.ShowBeamMoments = false;
					}
					break;
				case "Soil":
					FoundationEngine.DisplayMode = (flag ? "Standard" : "Soil");
					if (FoundationEngine.DisplayMode == "Soil")
					{
						FoundationEngine.ShowCapStressContour = true;
						FoundationEngine.ShowBeamMoments = false;
						FoundationEngine.ShowBeamShears = false;
					}
					break;
				case "Moments":
					if (!flag || !FoundationEngine.ShowBeamMoments)
					{
						FoundationEngine.DisplayMode = text;
						FoundationEngine.ShowBeamMoments = true;
						FoundationEngine.ShowBeamShears = false;
					}
					else
					{
						FoundationEngine.ShowBeamMoments = false;
						FoundationEngine.DisplayMode = "Standard";
					}
					break;
				case "shellMxx":
				case "shellMyy":
				case "shellMxy":
				case "shellUz":
					if (!flag || !FoundationEngine.ShowCapStressContour)
					{
						FoundationEngine.DisplayMode = text;
						FoundationEngine.ShowCapStressContour = true;
					}
					else
					{
						FoundationEngine.ShowCapStressContour = false;
						FoundationEngine.DisplayMode = "Standard";
					}
					break;
				default:
					FoundationEngine.DisplayMode = (flag ? "Standard" : text);
					break;
				case "Piles":
					if (!flag || !FoundationEngine.ShowPileForces)
					{
						FoundationEngine.DisplayMode = text;
						FoundationEngine.ShowPileForces = true;
					}
					else
					{
						FoundationEngine.ShowPileForces = false;
						FoundationEngine.DisplayMode = "Standard";
					}
					break;
				}
				DCkcHtDjxdb?.Invoke();
			}
		});
		SelectFoundationInspectorTabCommand = new RelayCommand((object object_3) =>
		{
			if (object_3 is string foundationInspectorTab)
			{
				FoundationInspectorTab = foundationInspectorTab;
				DCkcHtDjxdb?.Invoke();
			}
		});
		ToggleFoundationDisplayCommand = new RelayCommand((object object_3) =>
		{
			switch (object_3 as string)
			{
			case "AutoRelease1P":
				FoundationEngine.AutoRelease1PPileCapMoments = !FoundationEngine.AutoRelease1PPileCapMoments;
				break;
			case "BeamBadges":
				FoundationEngine.ShowBeamMomentBadges = !FoundationEngine.ShowBeamMomentBadges;
				FoundationEngine.ShowBeamShearBadges = FoundationEngine.ShowBeamMomentBadges;
				break;
			case "Reactions":
				FoundationEngine.ShowColumnReactions = !FoundationEngine.ShowColumnReactions;
				break;
			case "BeamMoments":
				FoundationEngine.ShowBeamMoments = !FoundationEngine.ShowBeamMoments;
				if (!FoundationEngine.ShowBeamMoments)
				{
					if (FoundationEngine.DisplayMode == "Moments")
					{
						FoundationEngine.DisplayMode = "Standard";
					}
				}
				else
				{
					FoundationEngine.DisplayMode = "Moments";
					FoundationEngine.ShowBeamShears = false;
				}
				break;
			case "CapMoments":
				FoundationEngine.ShowCapMoments = !FoundationEngine.ShowCapMoments;
				break;
			case "PileCaps":
				FoundationEngine.ShowPileCaps = !FoundationEngine.ShowPileCaps;
				break;
			case "CapMesh":
				FoundationEngine.ShowCapMesh = !FoundationEngine.ShowCapMesh;
				break;
			case "TieBeams":
				FoundationEngine.ShowTieBeams = !FoundationEngine.ShowTieBeams;
				break;
			case "Piles":
				FoundationEngine.ShowPiles = !FoundationEngine.ShowPiles;
				break;
			case "Names":
				FoundationEngine.ShowNames = !FoundationEngine.ShowNames;
				break;
			case "CapStress":
				FoundationEngine.ShowCapStressContour = !FoundationEngine.ShowCapStressContour;
				break;
			case "Columns":
				FoundationEngine.ShowColumns = !FoundationEngine.ShowColumns;
				break;
			case "Grids":
				FoundationEngine.ShowGrids = !FoundationEngine.ShowGrids;
				break;
			case "BeamShears":
				FoundationEngine.ShowBeamShears = !FoundationEngine.ShowBeamShears;
				if (FoundationEngine.ShowBeamShears)
				{
					FoundationEngine.DisplayMode = "Shears";
					FoundationEngine.ShowBeamMoments = false;
				}
				else if (FoundationEngine.DisplayMode == "Shears" || FoundationEngine.DisplayMode == "BeamShears")
				{
					FoundationEngine.DisplayMode = "Standard";
				}
				break;
			case "PileForces":
				FoundationEngine.ShowPileForces = !FoundationEngine.ShowPileForces;
				break;
			}
			DCkcHtDjxdb?.Invoke();
		});
		ShowAllFoundationElementsCommand = new RelayCommand((object object_3) =>
		{
			FoundationEngine.ShowPileCaps = true;
			FoundationEngine.ShowPiles = true;
			FoundationEngine.ShowTieBeams = true;
			FoundationEngine.ShowColumns = true;
			FoundationEngine.ShowGrids = true;
			FoundationEngine.ShowCapMesh = true;
			DCkcHtDjxdb?.Invoke();
		});
		HideAllFoundationElementsCommand = new RelayCommand((object object_3) =>
		{
			FoundationEngine.ShowPileCaps = false;
			FoundationEngine.ShowPiles = false;
			FoundationEngine.ShowTieBeams = false;
			FoundationEngine.ShowColumns = false;
			FoundationEngine.ShowGrids = false;
			FoundationEngine.ShowCapMesh = false;
			DCkcHtDjxdb?.Invoke();
		});
		ResetFoundationMomentScaleCommand = new RelayCommand((object object_3) =>
		{
			FoundationEngine.BeamMomentScale = 1.0;
			FoundationEngine.BeamShearScale = 1.0;
			DCkcHtDjxdb?.Invoke();
		});
		ClearAllFoundationOverlaysCommand = new RelayCommand((object object_3) =>
		{
			FoundationEngine.ShowCapStressContour = false;
			FoundationEngine.ShowBeamMoments = false;
			FoundationEngine.ShowBeamShears = false;
			FoundationEngine.ShowBeamMomentBadges = false;
			FoundationEngine.ShowBeamShearBadges = false;
			FoundationEngine.ShowPileForces = false;
			FoundationEngine.ShowCapMoments = false;
			FoundationEngine.ShowColumnReactions = false;
			FoundationEngine.ShowCapMesh = false;
			FoundationEngine.DisplayMode = "Standard";
			DCkcHtDjxdb?.Invoke();
		});
		RefreshFoundationViewCommand = new RelayCommand((object object_3) =>
		{
			if (FoundationEngine.IsSolved)
			{
				FoundationDesignCalculator.pEuNqReugwy(FoundationEngine);
			}
			DCkcHtDjxdb?.Invoke();
		});
		StartAlignCapEdgeCommand = new RelayCommand((object object_3) =>
		{
			FoundationEngine.XdXNvGO2aal();
			if (FoundationEngine.SelectedPileCap != null)
			{
				IsAligningCapEdge = true;
				AlignSelectedCap = FoundationEngine.SelectedPileCap;
				AlignCapEdgeStep = 1;
				AlignPickedEdge = null;
				AlignPickedEdgeLine = null;
				StatusMessage = "Can mep dai: Buoc 1 - Click vao CANH DAI MONG can can chinh tren Canvas.";
			}
			else
			{
				StatusMessage = "Vui long click chon 1 dai mong truoc khi bam Can mep.";
			}
			DCkcHtDjxdb?.Invoke();
		});
		CancelAlignCapEdgeCommand = new RelayCommand((object object_3) =>
		{
			IsAligningCapEdge = false;
			AlignCapEdgeStep = 0;
			AlignSelectedCap = null;
			AlignPickedEdge = null;
			AlignPickedEdgeLine = null;
			StatusMessage = "Da huy lenh can mep dai.";
			DCkcHtDjxdb?.Invoke();
		});
		SelectAllFoundationCombosCommand = new RelayCommand((object object_3) =>
		{
			try
			{
				FoundationEngine.A6oNvwSixJF(bool_36: true);
				if (FoundationEngine.AllBaseReactions.Count > 0)
				{
					FoundationDesignCalculator.ExENO4JcMCk(Engine, FoundationEngine);
					DCkcHtDjxdb?.Invoke();
				}
			}
			catch (Exception ex)
			{
				FoundationEngine.SummaryText = "Loi chon tat ca to hop: " + ex.Message;
			}
		});
		DeselectAllFoundationCombosCommand = new RelayCommand((object object_3) =>
		{
			try
			{
				FoundationEngine.A6oNvwSixJF(bool_36: false);
				if (FoundationEngine.AllBaseReactions.Count > 0)
				{
					FoundationDesignCalculator.ExENO4JcMCk(Engine, FoundationEngine);
					DCkcHtDjxdb?.Invoke();
				}
			}
			catch (Exception ex)
			{
				FoundationEngine.SummaryText = "Loi bo chon to hop: " + ex.Message;
			}
		});
		SelectUlsFoundationCombosCommand = new RelayCommand((object object_3) =>
		{
			try
			{
				FoundationEngine.E3YNvQ4fmg5("ULS");
				if (FoundationEngine.AllBaseReactions.Count > 0)
				{
					FoundationDesignCalculator.ExENO4JcMCk(Engine, FoundationEngine);
					DCkcHtDjxdb?.Invoke();
				}
			}
			catch (Exception ex)
			{
				FoundationEngine.SummaryText = "Loi chon to hop ULS: " + ex.Message;
			}
		});
		SelectSlsFoundationCombosCommand = new RelayCommand((object object_3) =>
		{
			try
			{
				FoundationEngine.E3YNvQ4fmg5("SLS");
				if (FoundationEngine.AllBaseReactions.Count > 0)
				{
					FoundationDesignCalculator.ExENO4JcMCk(Engine, FoundationEngine);
					DCkcHtDjxdb?.Invoke();
				}
			}
			catch (Exception ex)
			{
				FoundationEngine.SummaryText = "Loi chon to hop SLS: " + ex.Message;
			}
		});
		SelectDefaultTcvnCombosCommand = new RelayCommand((object object_3) =>
		{
			try
			{
				FoundationEngine.oeiNv6k6lKc();
				StatusMessage = "Da chon to hop mac dinh theo TCVN: ULS (thep/choc thung/truot/lat) va SLS (ap luc dat/do lun).";
			}
			catch (Exception ex)
			{
				FoundationEngine.SummaryText = "Loi chon to hop mac dinh TCVN: " + ex.Message;
			}
		});
		SelectAllUlsFoundationCombosCommand = new RelayCommand((object object_3) =>
		{
			try
			{
				FoundationEngine.KHBNvrETHN5(bool_36: true);
			}
			catch (Exception ex)
			{
				FoundationEngine.SummaryText = "Loi chon toan bo ULS: " + ex.Message;
			}
		});
		DeselectAllUlsFoundationCombosCommand = new RelayCommand((object object_3) =>
		{
			try
			{
				FoundationEngine.KHBNvrETHN5(bool_36: false);
			}
			catch (Exception ex)
			{
				FoundationEngine.SummaryText = "Loi bo chon toan bo ULS: " + ex.Message;
			}
		});
		SelectAllSlsFoundationCombosCommand = new RelayCommand((object object_3) =>
		{
			try
			{
				FoundationEngine.GNWNvXuW5We(bool_36: true);
			}
			catch (Exception ex)
			{
				FoundationEngine.SummaryText = "Loi chon toan bo SLS: " + ex.Message;
			}
		});
		DeselectAllSlsFoundationCombosCommand = new RelayCommand((object object_3) =>
		{
			try
			{
				FoundationEngine.GNWNvXuW5We(bool_36: false);
			}
			catch (Exception ex)
			{
				FoundationEngine.SummaryText = "Loi bo chon toan bo SLS: " + ex.Message;
			}
		});
		RecalculateSelectedSingleFootingCommand = new RelayCommand((object object_3) =>
		{
			YBZNYJ6Ib1v();
		});
		ApplyGlobalSingleFootingSettingsCommand = new RelayCommand((object object_3) =>
		{
			E2jNYREDjCa();
		});
		FoundationEngine.RequestRedraw += () =>
		{
			DCkcHtDjxdb?.Invoke();
		};
		SelectAllBaseReactionsCommand = new RelayCommand((object object_3) =>
		{
			FoundationEngine.TWINv0B3XJc(bool_36: true);
		});
		DeselectAllBaseReactionsCommand = new RelayCommand((object object_3) =>
		{
			FoundationEngine.TWINv0B3XJc(bool_36: false);
		});
		BRMcj95GEIe = new RelayCommand((object object_3) =>
		{
			HTAnalysisWindow? activeInstance = HTAnalysisWindow.ActiveInstance;
			if (activeInstance != null)
			{
				HtFemCanvas? canvas2D = activeInstance.Canvas2D;
				if (canvas2D == null)
				{
					if (activeInstance != null)
					{
						goto IL_0015;
					}
				}
				else
				{
					canvas2D.f0ncZbbjWlP();
					if (activeInstance != null)
					{
						goto IL_0015;
					}
				}
			}
			else if (activeInstance != null)
			{
				goto IL_0015;
			}
			goto IL_0022;
			IL_0015:
			activeInstance.Canvas3D?.BUFcJcqCXXq();
			goto IL_0022;
			IL_0022:
			DCkcHtDjxdb?.Invoke();
		});
		z6bcehXstFk = new RelayCommand((object object_3) =>
		{
			HtMaterialDefinitionDialog.PwncGqZntLm(this);
		});
		uNCclAFoW3e = new RelayCommand((object object_3) =>
		{
			HtLoadCaseDefinitionDialog.MXOcBZNEgLj(this);
		});
		FdvclFtiTVM = new RelayCommand((object object_3) =>
		{
			HtLoadComboDefinitionDialog.yr0cGVSh5qT(this);
		});
		tjccewPmiQU = new RelayCommand((object object_3) =>
		{
			UjlNdDqALXr();
		});
		eaucxntuCid = new RelayCommand((object object_3) =>
		{
			RunAnalysis();
		});
		tuQciuC0hgg = new RelayCommand((object object_3) =>
		{
			Md9NYt60s7u();
		});
		aPecCun8CoU = new RelayCommand((object object_3) =>
		{
			MnxNY1GcOK6();
		});
		Mckci13IVXC = new RelayCommand((object object_3) =>
		{
			bV2NYzNihGQ();
		});
		NCtci7oBvag = new RelayCommand((object object_3) =>
		{
			ogRNdHUVnIw();
		});
		zTbciO32g6w = new RelayCommand((object object_3) =>
		{
			ixENdUG0QCb();
		});
		Pkuci5CwwDq = new RelayCommand((object object_3) =>
		{
			ixENdUG0QCb();
		});
		auHciqCj8mJ = new RelayCommand((object object_3) =>
		{
			hKkNY8R2qxd();
		});
		SPcciyK5kSg = new RelayCommand((object object_3) =>
		{
			zmGNY0vWJMd();
		});
		vcRciSkofiQ = new RelayCommand((object object_3) =>
		{
			PvMNY2WwRrl(object_3?.ToString());
		});
		IdVciWdhdN1 = new RelayCommand((object object_3) =>
		{
			o0jNYf6TTLO(object_3?.ToString());
		});
		SelectAllCurrentCombosCommand = new RelayCommand((object object_3) =>
		{
			if (CurrentCombos != null)
			{
				foreach (LoadComboItem currentCombo in CurrentCombos)
				{
					currentCombo.IsSelected = true;
				}
				OnPropertyChanged("CurrentSelectedComboCount");
			}
		});
		DeselectAllCurrentCombosCommand = new RelayCommand((object object_3) =>
		{
			if (CurrentCombos != null)
			{
				foreach (LoadComboItem currentCombo2 in CurrentCombos)
				{
					currentCombo2.IsSelected = false;
				}
				OnPropertyChanged("CurrentSelectedComboCount");
			}
		});
		SelectDesignElementCommand = new RelayCommand((object object_3) =>
		{
			if (object_3 is string text && !string.IsNullOrEmpty(text))
			{
				CurrentDesignElement = text;
			}
		});
		SwitchLimitStateCommand = new RelayCommand((object object_3) =>
		{
			if (object_3 is string text && !string.IsNullOrEmpty(text))
			{
				CurrentLimitState = text;
			}
		});
		OpenSlabRebarConfigCommand = new RelayCommand((object object_3) =>
		{
			g29NYIBr4xc();
		});
		SelectAllColumnCombosCommand = new RelayCommand((object object_3) =>
		{
			foreach (LoadComboItem columnDesignCombo in ColumnDesignCombos)
			{
				columnDesignCombo.IsSelected = true;
			}
		});
		DeselectAllColumnCombosCommand = new RelayCommand((object object_3) =>
		{
			foreach (LoadComboItem columnDesignCombo2 in ColumnDesignCombos)
			{
				columnDesignCombo2.IsSelected = false;
			}
		});
		NeJcigj98cI = new RelayCommand((object object_3) =>
		{
			sFSNYyS2oam();
		});
		cqVciam2LsH = new RelayCommand((object object_3) =>
		{
			tNFNYSIVRNX();
		});
		OpenBeamAuditCommand = new RelayCommand((object object_3) =>
		{
			JfVNdjcGoVL();
		});
		RecalculateSelectedBeamAuditCommand = new RelayCommand((object object_3) =>
		{
			pT3NdNHxvAP();
		});
		ExportBeamHtmlReportCommand = new RelayCommand((object object_3) =>
		{
			bVCNp7TbXP8();
		});
		cwHciK12kLR = new RelayCommand((object object_3) =>
		{
			ImdNYWotlnj();
		});
		OpenColumnAuditCommand = new RelayCommand((object object_3) =>
		{
			bGeNdcEGg2s();
		});
		RecalculateSelectedColumnAuditCommand = new RelayCommand((object object_3) =>
		{
			CZsNdT5LIaM();
		});
		OpenSlabAuditCommand = new RelayCommand((object object_3) =>
		{
			pbnNd3CEjmU(object_3 as SlabStripDesignResult);
		});
		RecalculateSelectedSlabAuditCommand = new RelayCommand((object object_3) =>
		{
			s1wNdZ6R8Fm();
		});
		FMmci4dJGK3 = new RelayCommand((object object_3) =>
		{
			YAvNYQGuKvv();
		});
		gEQciEy3VYd = new RelayCommand((object object_3) =>
		{
			StatusMessage = "Da chuyen du lieu thep sang module Detailing.";
		});
		mPbcxDbor42 = new RelayCommand((object object_3) =>
		{
			cHCNpQt87XD();
		});
		CxocxbV4Myk = new RelayCommand((object object_3) =>
		{
			StatusMessage = "Chuc nang xuat .e2k da ngung ho tro de tranh sai lech mo hinh. Vui long dung nut 'Exp ETABS' de day truc tiep sang ETABS OAPI.";
		});
		O6acxvXQNT1 = new RelayCommand((object object_3) =>
		{
			Cursor overrideCursor = Mouse.OverrideCursor;
			try
			{
				Mouse.OverrideCursor = Cursors.Wait;
				StatusMessage = "Dang day mo hinh sang ETABS...";
				HtMaterialDefinition? selectedBeamMaterial = SelectedBeamMaterial;
				object obj3;
				if (selectedBeamMaterial == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = selectedBeamMaterial.Name;
					if (obj3 != null)
					{
						goto IL_002e;
					}
				}
				obj3 = "B25";
				goto IL_002e;
				IL_002e:
				string string_ = (string)obj3;
				if (EtabsE2kExporter.UVCNEaeVjx1(Engine, out var string_2, string_))
				{
					StatusMessage = string_2;
				}
				else
				{
					StatusMessage = string_2;
				}
			}
			catch (Exception ex)
			{
				StatusMessage = "Loi xuat ETABS: " + ex.Message;
			}
			finally
			{
				Mouse.OverrideCursor = overrideCursor;
			}
		});
		XYMcxBpGY8N = new RelayCommand((object object_3) =>
		{
			Cursor overrideCursor = Mouse.OverrideCursor;
			try
			{
				Mouse.OverrideCursor = Cursors.Wait;
				StatusMessage = "Dang day mo hinh sang Autodesk Robot...";
				if (!HTAnalysisRobotModelExporter.X6dN437p0Yy(Engine, out var string_))
				{
					StatusMessage = string_;
				}
				else
				{
					StatusMessage = string_;
				}
			}
			catch (Exception ex)
			{
				StatusMessage = "Loi xuat Robot: " + ex.Message;
			}
			finally
			{
				Mouse.OverrideCursor = overrideCursor;
			}
		});
		JawcxG69m5Y = new RelayCommand((object object_3) =>
		{
			k4oNp0aiXg5();
		});
		DjCcjxVDgHU = new RelayCommand((object object_3) =>
		{
			if (!IsRightInspectorOpen)
			{
				IsRightInspectorOpen = true;
				if (SelectedRightTab == "properties")
				{
					SelectedRightTab = "elements";
				}
			}
			else if (!(SelectedRightTab == "properties"))
			{
				IsRightInspectorOpen = false;
			}
			else
			{
				SelectedRightTab = "elements";
			}
		});
		QsQcjmnqct8 = new RelayCommand((object object_3) =>
		{
			IsRightInspectorOpen = true;
			if (SelectedRightTab == "properties")
			{
				SelectedRightTab = "elements";
			}
		});
		sbdcjjhMvki = new RelayCommand((object object_3) =>
		{
			IsRightInspectorOpen = false;
		});
		i8HcjNKiqg6 = new RelayCommand((object object_3) =>
		{
			IsRightInspectorOpen = true;
			if (int.TryParse(object_3?.ToString(), out var result))
			{
				DisplayOptionsTabIndex = result;
			}
			else if (object_3 is string text)
			{
				if (!text.Equals("elements", StringComparison.OrdinalIgnoreCase))
				{
					if (!text.Equals("loads", StringComparison.OrdinalIgnoreCase))
					{
						if (text.Equals("forces", StringComparison.OrdinalIgnoreCase))
						{
							DisplayOptionsTabIndex = 2;
						}
						else if (text.Equals("rebar", StringComparison.OrdinalIgnoreCase))
						{
							DisplayOptionsTabIndex = 3;
						}
					}
					else
					{
						DisplayOptionsTabIndex = 1;
					}
				}
				else
				{
					DisplayOptionsTabIndex = 0;
				}
			}
		});
		KsqcCG3YOWy = new RelayCommand((object object_3) =>
		{
			IsShowDesignStrips = true;
			Engine.q4LN5f4Cs1Y(ActiveStory);
			DCkcHtDjxdb?.Invoke();
			StatusMessage = $"Da tu dong sinh {Enumerable.Count(Engine.DesignStrips, (SlabDesignStrip slabDesignStrip_1) => slabDesignStrip_1.Story == ActiveStory)} dai Design Strip (rong 1m o giua moi o san) cho tang.";
		});
		YTDcChqBpwV = new RelayCommand((object object_3) =>
		{
			ActiveTool = "drawStrip";
			IsShowDesignStrips = true;
			StatusMessage = "Che do ve Strip thu cong: Click 2 diem tren mat bang de tao dai Strip (Chuot phai de thoat).";
			DCkcHtDjxdb?.Invoke();
		});
		c36cCwyTdaF = new RelayCommand((object object_3) =>
		{
			Engine.DesignStrips.RemoveAll((SlabDesignStrip slabDesignStrip_1) => slabDesignStrip_1.Story == ActiveStory);
			DCkcHtDjxdb?.Invoke();
			StatusMessage = "Da xoa tat ca dai Design Strip cua tang.";
		});
		zwjcCQFXqB9 = new RelayCommand((object object_3) =>
		{
			IsShowDesignStrips = !IsShowDesignStrips;
			DCkcHtDjxdb?.Invoke();
		});
		TLtcC64DdyF = new RelayCommand((object object_3) =>
		{
			IsShowStripForces = !IsShowStripForces;
			DCkcHtDjxdb?.Invoke();
		});
		cgocenH15ZT = new RelayCommand((object object_3) =>
		{
			ShowTopRebar = !ShowTopRebar;
			DCkcHtDjxdb?.Invoke();
		});
		efIcesv2Lar = new RelayCommand((object object_3) =>
		{
			ShowBotRebar = !ShowBotRebar;
			DCkcHtDjxdb?.Invoke();
		});
		iL5ceHvAqAP = new RelayCommand((object object_3) =>
		{
			ShowStirrup = !ShowStirrup;
			DCkcHtDjxdb?.Invoke();
		});
		xrvceU3Ek2b = new RelayCommand((object object_3) =>
		{
			ShowRebarArea = !ShowRebarArea;
			DCkcHtDjxdb?.Invoke();
		});
		qOZcjcH17OM = new RelayCommand((object object_3) =>
		{
			EeTcx4BCqk8 = true;
			g0YceZNwS4u = true;
			lWTcm9sVI78 = true;
			OtbcxoQxv8u = true;
			zPfce3NhqPa = true;
			o7vcmMK7g8U = true;
			B5QcxkUenVr = true;
			eaVcePOEcOS = true;
			eflcxA0Idx0 = true;
			AdHcm6t9tTR = true;
			E7McmrgYpP2 = true;
			JYWc91qquaK = true;
			dhuclhTQp4x = true;
			ksmclwXamWD = true;
			eOIcl6eJrlu = true;
			bl9clr3XhaI = true;
			CElclXa6mbY = true;
			Cxdcl0SCEnG = true;
			Bn6c9uKPWBv = true;
			n2scxaaGMaL = true;
			zKmc9SqNtAW = true;
			FoundationEngine.ShowPileCaps = true;
			FoundationEngine.ShowPiles = true;
			FoundationEngine.ShowTieBeams = true;
			FoundationEngine.ShowColumns = true;
			FoundationEngine.ShowGrids = true;
			FoundationEngine.ShowCapMesh = true;
			OnPropertyChanged("IsShowColumns");
			OnPropertyChanged("IsShowColumnSections");
			OnPropertyChanged("IsShowColumnLabels");
			OnPropertyChanged("IsShowBeams");
			OnPropertyChanged("IsShowBeamSections");
			OnPropertyChanged("IsShowBeamLabels");
			OnPropertyChanged("IsShowSlabs");
			OnPropertyChanged("IsShowSlabSections");
			OnPropertyChanged("IsShowGrids");
			OnPropertyChanged("IsShowSupports");
			OnPropertyChanged("IsShowNodes");
			OnPropertyChanged("IsShowFemMesh");
			OnPropertyChanged("IsShowLoads");
			OnPropertyChanged("IsShowLoadValues");
			OnPropertyChanged("IsShowLineLoads");
			OnPropertyChanged("IsShowAreaLoads");
			OnPropertyChanged("IsShowPointLoads");
			OnPropertyChanged("IsShowWindLoads");
			OnPropertyChanged("IsShowForces");
			OnPropertyChanged("IsShowValues");
			OnPropertyChanged("IsFillDiagram");
			DCkcHtDjxdb?.Invoke();
		});
		TFmcjTSEBhm = new RelayCommand((object object_3) =>
		{
			FoundationEngine.ShowPileCaps = false;
			FoundationEngine.ShowPiles = false;
			FoundationEngine.ShowTieBeams = false;
			FoundationEngine.ShowColumns = false;
			FoundationEngine.ShowGrids = false;
			FoundationEngine.ShowCapMesh = false;
			g0YceZNwS4u = false;
			lWTcm9sVI78 = false;
			zPfce3NhqPa = false;
			o7vcmMK7g8U = false;
			eaVcePOEcOS = false;
			E7McmrgYpP2 = false;
			JYWc91qquaK = false;
			ksmclwXamWD = false;
			n2scxaaGMaL = false;
			VYHcmCK6Ugs = false;
			HbbcmisXhMW = false;
			g7YcmeBFDNN = false;
			buoclQxLFP1 = false;
			OnPropertyChanged("IsShowColumnSections");
			OnPropertyChanged("IsShowColumnLabels");
			OnPropertyChanged("IsShowBeamSections");
			OnPropertyChanged("IsShowBeamLabels");
			OnPropertyChanged("IsShowSlabSections");
			OnPropertyChanged("IsShowNodes");
			OnPropertyChanged("IsShowFemMesh");
			OnPropertyChanged("IsShowLoadValues");
			OnPropertyChanged("IsShowValues");
			OnPropertyChanged("IsShowBeamLocalAxes");
			OnPropertyChanged("IsShowColumnLocalAxes");
			OnPropertyChanged("IsShowSlabLocalAxes");
			OnPropertyChanged("IsShowWallLocalAxes");
			DCkcHtDjxdb?.Invoke();
		});
		Ku6cj3xcqtj = new RelayCommand((object object_3) =>
		{
			EeTcx4BCqk8 = true;
			g0YceZNwS4u = true;
			lWTcm9sVI78 = false;
			OtbcxoQxv8u = true;
			zPfce3NhqPa = true;
			o7vcmMK7g8U = false;
			B5QcxkUenVr = true;
			eaVcePOEcOS = true;
			eflcxA0Idx0 = true;
			AdHcm6t9tTR = true;
			E7McmrgYpP2 = true;
			JYWc91qquaK = false;
			dhuclhTQp4x = true;
			ksmclwXamWD = false;
			eOIcl6eJrlu = true;
			bl9clr3XhaI = true;
			CElclXa6mbY = true;
			Cxdcl0SCEnG = true;
			Bn6c9uKPWBv = false;
			zKmc9SqNtAW = true;
			n2scxaaGMaL = false;
			cOHcU9BG57m = true;
			A8GcUMBUWeJ = true;
			Uv8cxKQObEE = 1.0;
			Uigc9yUALnR = 0.55;
			OnPropertyChanged("IsShowColumns");
			OnPropertyChanged("IsShowColumnSections");
			OnPropertyChanged("IsShowColumnLabels");
			OnPropertyChanged("IsShowBeams");
			OnPropertyChanged("IsShowBeamSections");
			OnPropertyChanged("IsShowBeamLabels");
			OnPropertyChanged("IsShowSlabs");
			OnPropertyChanged("IsShowSlabSections");
			OnPropertyChanged("IsShowGrids");
			OnPropertyChanged("IsShowSupports");
			OnPropertyChanged("IsShowNodes");
			OnPropertyChanged("IsShowFemMesh");
			OnPropertyChanged("IsShowLoads");
			OnPropertyChanged("IsShowLoadValues");
			OnPropertyChanged("IsShowLineLoads");
			OnPropertyChanged("IsShowAreaLoads");
			OnPropertyChanged("IsShowPointLoads");
			OnPropertyChanged("IsShowWindLoads");
			OnPropertyChanged("IsShowForces");
			OnPropertyChanged("IsFillDiagram");
			OnPropertyChanged("IsShowValues");
			OnPropertyChanged("IsDistinguishSigns");
			OnPropertyChanged("IsFilterSmallValues");
			OnPropertyChanged("MinDisplayThreshold");
			OnPropertyChanged("DiagramScale");
			OnPropertyChanged("DiagramScaleDisplay");
			DCkcHtDjxdb?.Invoke();
		});
		xEncUwKZ4Dp = new RelayCommand((object object_3) =>
		{
			try
			{
				if (Engine == null)
				{
					StatusMessage = "Mo hinh chua duoc khoi tao.";
				}
				else
				{
					if (Engine.FemModel == null)
					{
						HtFemAnalysisRunner.AwFN5nfovyq(Engine);
					}
					int value = HtFemAnalysisRunner.oQtN5eTGKyn(Engine);
					List<HtBeam> list3 = Engine.Beams.Where((HtBeam b) => b.N1 != null && b.N2 != null && new HtVec(b.N2.X - b.N1.X, b.N2.Y - b.N1.Y, b.N2.Z - b.N1.Z).Length < 0.1).ToList();
					List<HtColumn> list4 = Engine.Columns.Where((HtColumn c) => c.NBot != null && c.NTop != null && new HtVec(c.NTop.X - c.NBot.X, c.NTop.Y - c.NBot.Y, c.NTop.Z - c.NBot.Z).Length < 0.1).ToList();
					int num = 0;
					for (int num2 = 0; num2 < Engine.Beams.Count; num2++)
					{
						HtBeam htBeam = Engine.Beams[num2];
						if (htBeam.N1 != null && htBeam.N2 != null)
						{
							for (int num3 = num2 + 1; num3 < Engine.Beams.Count; num3++)
							{
								HtBeam htBeam2 = Engine.Beams[num3];
								if (htBeam2.N1 != null && htBeam2.N2 != null && htBeam.Story == htBeam2.Story && ((Math.Abs(htBeam.N1.X - htBeam2.N1.X) < 0.05 && Math.Abs(htBeam.N1.Y - htBeam2.N1.Y) < 0.05 && Math.Abs(htBeam.N2.X - htBeam2.N2.X) < 0.05 && !(Math.Abs(htBeam.N2.Y - htBeam2.N2.Y) >= 0.05)) || (Math.Abs(htBeam.N1.X - htBeam2.N2.X) < 0.05 && Math.Abs(htBeam.N1.Y - htBeam2.N2.Y) < 0.05 && Math.Abs(htBeam.N2.X - htBeam2.N1.X) < 0.05 && Math.Abs(htBeam.N2.Y - htBeam2.N1.Y) < 0.05)))
								{
									num++;
								}
							}
						}
					}
					List<string> list5 = new List<string>();
					if (list3.Count > 0)
					{
						list5.Add($"{list3.Count} dam ngan <0.1m");
					}
					if (list4.Count > 0)
					{
						list5.Add($"{list4.Count} cot ngan <0.1m");
					}
					if (num > 0)
					{
						list5.Add($"{num} cap dam trung vi tri");
					}
					if (list5.Count <= 0)
					{
						StatusMessage = $"Kiem tra mo hinh HOAN TAT: {Engine.Columns.Count} cot, {Engine.Beams.Count} dam, {Engine.Slabs.Count} san. 100% ({value}) chan cot day da ngam cung 6 DOF. Mo hinh hop le san sang giai!";
					}
					else
					{
						StatusMessage = $"Kiem tra mo hinh: {Engine.Columns.Count} cot, {Engine.Beams.Count} dam, {Engine.Slabs.Count} san. Da ngam {value} chan cot. CANH BAO: {string.Join(", ", list5)}.";
					}
					DCkcHtDjxdb?.Invoke();
				}
			}
			catch (Exception ex)
			{
				StatusMessage = "Loi kiem tra mo hinh: " + ex.Message;
			}
		});
		zv6cUQaDCDF = new RelayCommand((object object_3) =>
		{
			RunAnalysis();
			ActiveModule = 5;
			DisplayMode = "M3";
			if (Engine.FemModel != null && !AccuracySummary.Contains("Chưa có kết quả FEM"))
			{
				StatusMessage = "Da giai FEM thanh cong cho to hop '" + A2oclPX9UJK + "'. Chuyen sang Module 5: Xem bieu do noi luc.";
			}
		});
		IYjceQNHvUk = new RelayCommand((object object_3) =>
		{
			IsShowBeamSections = !IsShowBeamSections;
		});
		Sg2cjZI4MtC = new RelayCommand((object object_3) =>
		{
			IsShowBeamLabels = !IsShowBeamLabels;
		});
		gxTce6yuXIm = new RelayCommand((object object_3) =>
		{
			IsShowColumnSections = !IsShowColumnSections;
		});
		PAucjPixFmm = new RelayCommand((object object_3) =>
		{
			IsShowColumnLabels = !IsShowColumnLabels;
		});
		HTlcerpvCO2 = new RelayCommand((object object_3) =>
		{
			IsShowSlabSections = !IsShowSlabSections;
		});
		bkicjRTbPsg = new RelayCommand((object object_3) =>
		{
			IsGroupColumnsByElevation = !IsGroupColumnsByElevation;
		});
		tG2cU6cBOv5 = new RelayCommand((object object_3) =>
		{
			x6FNFqhOBFo();
		});
		Y4Dcip0WKtp = new RelayCommand((object object_3) =>
		{
			IsShowColumnRebar = !IsShowColumnRebar;
		});
		cd2citxDSYH = new RelayCommand((object object_3) =>
		{
			IsShowColumnAs = !IsShowColumnAs;
		});
		dMDciz7pyV6 = new RelayCommand((object object_3) =>
		{
			IsShowColumnFs = !IsShowColumnFs;
		});
		hAPceVboTYk = new RelayCommand((object object_3) =>
		{
			IsShowBeamRebar = !IsShowBeamRebar;
			if (IsModule8Foundation || IsModule9StripFooting)
			{
				FoundationEngine.DisplayMode = ((!IsShowBeamRebar) ? "Standard" : "Rebar");
			}
			DCkcHtDjxdb?.Invoke();
		});
		sARcldODw9s = new RelayCommand((object object_3) =>
		{
			IsShowLoads = !IsShowLoads;
		});
		MuoclpAKWjJ = new RelayCommand((object object_3) =>
		{
			IsShowLoadValues = !IsShowLoadValues;
		});
		yXfcxH0UMxX = new RelayCommand((object object_3) =>
		{
			IsShowForces = !IsShowForces;
		});
		B7bcltaaF8k = new RelayCommand((object object_3) =>
		{
			h31hwyQkiks();
		});
		fX3clz8HvN3 = new RelayCommand((object object_3) =>
		{
			ee7NdqKXADn();
		});
		pOscMVaDZeH = new RelayCommand((object object_3) =>
		{
			jMoNdKeVjjx();
		});
		nvkcMno62Ff = new RelayCommand((object object_3) =>
		{
			rTxNdEZmZAC((object_3 as HtRevitLoadCombination) ?? SelectedCombo);
		});
		FL0cjJ2Z3gf = new RelayCommand((object object_3) =>
		{
			tlTNpd9FtkS();
		}, (object object_3) => HasAnySelection);
		w52cUrC0xaO = new RelayCommand((object object_3) =>
		{
			ModelMode = "blank";
			FMQNFORegLw();
		});
		S5HcjDkK360 = new RelayCommand((object object_3) =>
		{
			jsxNptdmIPt();
		});
		GhGcMsSqevm = new RelayCommand((object object_3) =>
		{
			CaseType = ((!(CaseType == "combo")) ? "combo" : "load");
		});
		raScMHinXH7 = new RelayCommand((object object_3) =>
		{
			if (object_3 is HtRevitLoadCase htRevitLoadCase_)
			{
				pvNNdFX02Kc(htRevitLoadCase_);
			}
		});
		GB0cjbipctt = new RelayCommand((object object_3) =>
		{
			IsShowNodes = !IsShowNodes;
			DCkcHtDjxdb?.Invoke();
		});
		mskcxUZBcjS = new RelayCommand((object object_3) =>
		{
			IsShowFemMesh = !IsShowFemMesh;
			FoundationEngine.ShowCapMesh = IsShowFemMesh;
			DCkcHtDjxdb?.Invoke();
		});
		nMCcjv7ZCT1 = new RelayCommand((object object_3) =>
		{
			IsShowSupports = !IsShowSupports;
			DCkcHtDjxdb?.Invoke();
		});
		bkgcxL5donG = new RelayCommand((object object_3) =>
		{
			nZENpGydBg5();
		});
		eaucxntuCid = PreviewMeshCommand;
		JmXcxCR3c3w = new RelayCommand((object object_3) =>
		{
			QLZNpbMN2Jd();
		});
		MaycjBbN8WG = new RelayCommand((object object_3) =>
		{
			DXgNtLYZCos();
		});
		dbWcUXF9qHD = new RelayCommand((object object_3) =>
		{
			lIoNFFFu6QE();
		});
		qhpceXfa8pd = new RelayCommand((object object_3) =>
		{
			OQFNdWhaJ4J();
		});
		o86cMUNQklu = new RelayCommand((object object_3) =>
		{
			AAxNpHxYSMJ();
		});
		p0ScMLkGZW3 = new RelayCommand((object object_3) =>
		{
			F1XNpMQx4CC();
		});
		sKKcMCImcws = new RelayCommand((object object_3) =>
		{
			xqwNp9npV6D();
		});
		JfhcMifWblx = new RelayCommand((object object_3) =>
		{
			GSVNpx96SJx();
		});
		gh8cMer48ms = new RelayCommand((object object_3) =>
		{
			mVUNpmT3OcX();
		});
		QHocMlU5NPQ = new RelayCommand((object object_3) =>
		{
			KaONpjHrcnm();
		});
		LXccMMQX6br = new RelayCommand((object object_3) =>
		{
			kAANpNmy0Vx();
		});
		ceTcM9iFu0g = new RelayCommand((object object_3) =>
		{
			twXNpLgfpSM(object_3 as string);
		});
		pZdcMxwEUq1 = new RelayCommand((object object_3) =>
		{
			vT0NpCR6Gg4();
		});
		JXxcMmw5qTT = new RelayCommand((object object_3) =>
		{
			rIINpi8m7bF();
		});
		YE1cMjL7Pb0 = new RelayCommand((object object_3) =>
		{
			uX5NpepRwVu(object_3 as string);
		});
		ps6cMNSE1Bk = new RelayCommand((object object_3) =>
		{
			JB3Nplg2Lu4();
		});
		xobcMcKlufv = new RelayCommand((object object_3) =>
		{
			i1fNpUKsrVh();
		});
		wZQcMTyvNKX = new RelayCommand((object object_3) =>
		{
			pTsNdpoJiSZ();
		});
		YSdcM3EpI6o = new RelayCommand((object object_3) =>
		{
			tCqhw5ShKHH();
		});
		HEbcMZ1W6GY = new RelayCommand((object object_3) =>
		{
			RHThwuH2nq0();
		}, (object object_3) => SelectedDisplayLoadCase != null);
		mbAcMPpoCOL = new RelayCommand((object object_3) =>
		{
			eB6Nda9RZne();
		});
		oTucjGimQGr = new RelayCommand((object object_3) =>
		{
			gtjNtmOGkb2();
		});
		Yp1cjhh7UZa = new RelayCommand((object object_3) =>
		{
			PAlNtjCuU8J();
		});
		qupcjwZlLv9 = new RelayCommand((object object_3) =>
		{
			SjmNtNxa8oX();
		});
		KOScMR33gsx = new RelayCommand((object object_3) =>
		{
			IsStairLoadCalculatorVisible = !IsStairLoadCalculatorVisible;
		});
		ROscMJwHl8H = new RelayCommand((object object_3) =>
		{
			Ci9Npc7PkvC();
		});
		FI6cU0QYbpO = new RelayCommand((object object_3) =>
		{
			Undo();
		}, (object object_3) => CanUndo);
		WnFcU23BQgT = new RelayCommand((object object_3) =>
		{
			Redo();
		}, (object object_3) => CanRedo);
		pQ0cUfo9BBG = new RelayCommand((object object_3) =>
		{
			DjXNFAmUYbi();
		});
		EoccMDV733p = new RelayCommand((object object_3) =>
		{
			rmgNd1XEyT9();
		});
		HjWcMb8LVf1 = new RelayCommand((object object_3) =>
		{
			wgeNdOQeH1M();
		});
		NcmcMvQMt1J = new RelayCommand((object object_3) =>
		{
			hS9Nd7GppS2();
		});
		try
		{
			List<AnalyticalWallLoadConfig> list = AnalyticalWallLoadConfig.LoadAllConfigs();
			WallConfigs.Clear();
			if (list != null)
			{
				foreach (AnalyticalWallLoadConfig item16 in list)
				{
					WallConfigs.Add(item16);
				}
			}
			if (WallConfigs.Count > 0)
			{
				SelectedWallConfig = WallConfigs[0];
			}
		}
		catch
		{
		}
		try
		{
			List<DeadLoadConfig> list2 = DeadLoadConfig.cHojNRlnJLg();
			FloorConfigs.Clear();
			if (list2 != null)
			{
				foreach (DeadLoadConfig item17 in list2)
				{
					FloorConfigs.Add(item17);
				}
			}
			if (FloorConfigs.Count > 0)
			{
				SelectedFloorConfig = FloorConfigs[0];
			}
		}
		catch
		{
		}
		ut3NpsqpkMW();
		qQcNd2omkJH();
		cM1cUnBUdZ9 = "blank";
		OnPropertyChanged("ModelMode");
		OnPropertyChanged("IsRevitModel");
		OnPropertyChanged("IsBenchmarkModel");
		Engine.Nodes.Clear();
		Engine.Columns.Clear();
		Engine.Beams.Clear();
		Engine.Slabs.Clear();
		Engine.Levels.Clear();
		Engine.Grids.Clear();
		Engine.RevitLoadCases.Clear();
		Engine.RevitCombinations.Clear();
		Engine.PhysicalBeams.Clear();
		Engine.PhysicalColumns.Clear();
		Beams.Clear();
		Columns.Clear();
		AvailableStories.Clear();
		AvailableGrids.Clear();
		DisplayLoadCases.Clear();
		DisplayLoadCombos.Clear();
		AvailableCombos.Clear();
		StoryMassItems.Clear();
		HasValidResults = false;
		AccuracySummary = "Mô hình trống";
		StatusMessage = "Mô hình trống. Bấm 'Sync Revit' để đọc mô hình từ Revit, bấm 'Nạp từ Revit' để mở phiên đã lưu, hoặc bấm 'Nạp File' để mở tệp .htfem.";
		EyCNtCqNuDr();
	}

	public void FMQNFORegLw(int int_17 = 2)
	{
		Engine.I6yN56wk26Q(int_17);
		AvailableStories.Clear();
		foreach (HtLevel item in Engine.Levels.OrderBy((HtLevel l) => l.Elevation))
		{
			AvailableStories.Add(item);
		}
		if (AvailableStories.Count > 0)
		{
			xEScxSYyluw = AvailableStories.FirstOrDefault((HtLevel l) => l.StoryIndex >= 1)?.StoryIndex ?? AvailableStories[0].StoryIndex;
			OnPropertyChanged("ActiveStory");
			OnPropertyChanged("ActiveStoryTitle");
		}
		AvailableGrids.Clear();
		foreach (HtGridLine grid in Engine.Grids)
		{
			AvailableGrids.Add(grid);
		}
		if (AvailableGrids.Count > 0)
		{
			SelectedElevationGrid = AvailableGrids[0];
		}
		SelectedBeam = null;
		SelectedColumn = null;
		SelectedSlab = null;
		RebarDemands.Clear();
		BeamRebarResults.Clear();
		ColumnRebarResults.Clear();
		SlabRebarResults.Clear();
		ForceEnvelopes.Clear();
		CatalogSections.Clear();
		Engine.Sections.Clear();
		kWsNpq5ljZG();
		HasValidResults = false;
		AccuracySummary = "Mo hinh trong (San sang ve thu cong)";
		StatusMessage = "Da khoi tao mo hinh trong voi Luoi truc va Cao trinh. Ban co the bat dau ve Dam, Cot, San, Lo mo.";
		DCkcHtDjxdb?.Invoke();
	}

	public void x6FNFqhOBFo()
	{
		StatusMessage = "Quy tac phan nhom da duoc tich hop truc tiep tren thanh cong cu Thiet ke Thep.";
	}

	private static void mZQNFghx9lj(List<RebarLayoutOption> list_4, string string_104, double double_48, double double_49, double double_50)
	{
		if (!string.IsNullOrWhiteSpace(string_104) && !list_4.Any((RebarLayoutOption o) => string.Equals(o.RebarPattern, string_104, StringComparison.OrdinalIgnoreCase)))
		{
			double num = BeamBatchItem.ParseRebarArea(string_104);
			double value = ((!(double_49 <= 0.0) && !(num <= 0.0)) ? (double_49 / num) : 0.0);
			bool flag = string_104.Contains("+");
			list_4.Insert(0, new RebarLayoutOption
			{
				DisplayText = $"{string_104} ({num:F2} cm²)" + ((!flag) ? " [1 lớp]" : " [2 lớp]"),
				RebarPattern = string_104,
				Area = Math.Round(num, 2),
				IsLayer2 = flag,
				DcRatio = Math.Round(value, 2),
				WarningMessage = ((!(double_49 <= 0.0) && !(num >= double_49)) ? "Thiếu thép so với tính toán" : string.Empty),
				IsSpacingWarning = false
			});
		}
	}

	public static string GGtNFabcLuX(double double_48, double double_49)
	{
		double num = Math.Max(0.0, double_48);
		double num2 = ((double_49 <= 0.0) ? 12.0 : double_49);
		if (!(num > num2))
		{
			return $"{num:F1}mm (≤[f]={num2:F1}mm)";
		}
		return $"{num:F1}mm (>[f]={num2:F1}mm)";
	}

	public static string vJHNFK6ERjo(string string_104)
	{
		if (string.IsNullOrWhiteSpace(string_104))
		{
			return string_104;
		}
		return string_104.Split('+')[0].Trim();
	}

	public static int ASaNFEGXjgc(string string_104)
	{
		if (string.IsNullOrWhiteSpace(string_104))
		{
			return 16;
		}
		Match match = Regex.Match(vJHNFK6ERjo(string_104), "(\\d+)[dD](\\d+)");
		if (match.Success && int.TryParse(match.Groups[2].Value, out var result))
		{
			return result;
		}
		return 16;
	}

	private static double IdWNF4Hw9wE(string string_104, double double_48 = 30.0, double double_49 = 8.0)
	{
		double result = double_48 + double_49 + 10.0;
		if (string.IsNullOrWhiteSpace(string_104))
		{
			return result;
		}
		try
		{
			string[] array = string_104.ToLower().Split(new char[1] { '+' }, StringSplitOptions.RemoveEmptyEntries);
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			if (array.Length != 0)
			{
				string[] array2 = array[0].Trim().Split('d');
				if (array2.Length == 2 && int.TryParse(array2[0], out var result2) && int.TryParse(array2[1], out var result3))
				{
					num3 = (double)result2 * Math.PI * Math.Pow(result3, 2.0) / 4.0;
					num = double_48 + double_49 + (double)result3 / 2.0;
				}
			}
			if (array.Length > 1)
			{
				string[] array3 = array[1].Trim().Split('d');
				if (array3.Length == 2 && int.TryParse(array3[0], out var result4) && int.TryParse(array3[1], out var result5))
				{
					num4 = (double)result4 * Math.PI * Math.Pow(result5, 2.0) / 4.0;
					double num5 = 0.0;
					if (!(num3 <= 0.0))
					{
						int.TryParse(array[0].Trim().Split('d')[1], out var result6);
						num5 = result6;
					}
					double val = Math.Max(num5, result5);
					double num6 = Math.Max(30.0, val);
					num2 = num + num5 / 2.0 + num6 + (double)result5 / 2.0;
				}
			}
			if (!(num3 + num4 <= 0.0))
			{
				return Math.Round((num3 * num + num4 * num2) / (num3 + num4), 1);
			}
		}
		catch
		{
		}
		return result;
	}

	private static int JDrNFo1f1ag(double double_48)
	{
		foreach (var item in ((IEnumerable<(double, int)>)pT1cUKq2VYU).OrderBy(((double EdgeLimit, int MaxBars) x) => x.EdgeLimit))
		{
			if (!(double_48 > item.Item1))
			{
				return item.Item2;
			}
		}
		return 99;
	}

	public static double Xg4NFkB36cZ(string string_104, double double_48 = 20.0)
	{
		if (string.IsNullOrWhiteSpace(string_104))
		{
			return double_48;
		}
		try
		{
			MatchCollection matchCollection = Regex.Matches(string_104.ToLower(), "(?:\\d+)?\\s*(?:d|ø|phi|a)\\s*(\\d+)");
			double num = 0.0;
			foreach (Match item in matchCollection)
			{
				if (double.TryParse(item.Groups[1].Value, out var result) && result > num)
				{
					num = result;
				}
			}
			if (!(num < 6.0))
			{
				return num;
			}
		}
		catch
		{
		}
		return double_48;
	}

	public void DjXNFAmUYbi()
	{
		try
		{
			y1dhwPJkOZZ("Mo khoa / Reset mat bang mong");
			FoundationEngine.PileCaps.Clear();
			FoundationEngine.AllPiles.Clear();
			FoundationEngine.StripFootings.Clear();
			FoundationEngine.SingleFootings.Clear();
			FoundationEngine.SoilBays.Clear();
			FoundationEngine.OuterPolygon.Clear();
			FoundationEngine.TieBeams.Clear();
			FoundationEngine.CapMeshQuads.Clear();
			FoundationEngine.znoNvDXXobd();
			FoundationEngine.IsSolved = false;
			StatusMessage = "Da mo khoa & reset sach mat bang mong (San sang bo tri moi).";
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo khoa mat bang mong: " + ex.Message;
		}
	}

	public void lIoNFFFu6QE()
	{
		try
		{
			HtQuickModelDialog wKHYL8cTN15oyLa0v1G8 = new HtQuickModelDialog(CurrentQuickModelParams);
			try
			{
				Application current = Application.Current;
				object obj;
				if (current != null)
				{
					obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
					if (obj != null)
					{
						goto IL_0032;
					}
				}
				else
				{
					obj = null;
				}
				obj = Application.Current?.MainWindow;
				goto IL_0032;
				IL_0032:
				Window window = (Window)obj;
				if (window != null && window.IsLoaded)
				{
					wKHYL8cTN15oyLa0v1G8.Owner = window;
				}
				else
				{
					wKHYL8cTN15oyLa0v1G8.WindowStartupLocation = WindowStartupLocation.CenterScreen;
				}
			}
			catch
			{
				wKHYL8cTN15oyLa0v1G8.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			}
			if (wKHYL8cTN15oyLa0v1G8.ShowDialog() == true)
			{
				CurrentQuickModelParams = wKHYL8cTN15oyLa0v1G8.ModelParams;
				GQ0NFYwhaYh(wKHYL8cTN15oyLa0v1G8.ModelParams);
			}
			else if (cM1cUnBUdZ9 == "custom" && Engine.Levels.Count <= 1)
			{
				cM1cUnBUdZ9 = "1story";
				OnPropertyChanged("ModelMode");
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi tao mo hinh nhanh: " + ex.Message;
		}
	}

	public void GQ0NFYwhaYh(QuickModelSettings quickModelSettings_1)
	{
		if (quickModelSettings_1.BlankModelOnly)
		{
			cM1cUnBUdZ9 = "blank";
		}
		else
		{
			cM1cUnBUdZ9 = "custom";
		}
		OnPropertyChanged("ModelMode");
		OnPropertyChanged("IsRevitModel");
		OnPropertyChanged("IsBenchmarkModel");
		Engine.zsWN5rFgs8X(quickModelSettings_1);
		AvailableStories.Clear();
		foreach (HtLevel item in Engine.Levels.OrderBy((HtLevel l) => l.Elevation))
		{
			AvailableStories.Add(item);
		}
		if (AvailableStories.Count > 0)
		{
			xEScxSYyluw = AvailableStories.FirstOrDefault((HtLevel l) => l.StoryIndex >= 1)?.StoryIndex ?? AvailableStories[0].StoryIndex;
			OnPropertyChanged("ActiveStory");
			OnPropertyChanged("ActiveStoryTitle");
		}
		kWsNpq5ljZG();
		AvailableGrids.Clear();
		foreach (HtGridLine grid in Engine.Grids)
		{
			AvailableGrids.Add(grid);
		}
		if (AvailableGrids.Count > 0)
		{
			SelectedElevationGrid = AvailableGrids[0];
		}
		DisplayLoadCases.Clear();
		foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
		{
			KSKNd52bagH(revitLoadCase);
			DisplayLoadCases.Add(revitLoadCase);
		}
		DisplayLoadCombos.Clear();
		foreach (HtRevitLoadCombination revitCombination in Engine.RevitCombinations)
		{
			DisplayLoadCombos.Add(revitCombination);
		}
		CkThwIcNTNH();
		EVANd8nXxqR();
		CaseType = "combo";
		mlVhwXq74Hw();
		if (AvailableCaseItems.Contains("UCOMBO2"))
		{
			ActiveCase = "UCOMBO2";
		}
		else if (!AvailableCaseItems.Contains("UCOMBO1"))
		{
			if (AvailableCaseItems.Count > 0)
			{
				ActiveCase = AvailableCaseItems[0];
			}
		}
		else
		{
			ActiveCase = "UCOMBO1";
		}
		QB0NpTy0LT1();
		HasValidResults = false;
		if (quickModelSettings_1.BlankModelOnly)
		{
			AccuracySummary = "Mo hinh trong (San sang ve thu cong)";
			StatusMessage = $"Da tao mo hinh trong: {Engine.Grids.Count} truc luoi, {Engine.Levels.Count - 1} tang. Ban co the bat dau ve dam, cot, san, lo mo.";
		}
		else
		{
			AccuracySummary = "San sang phan tich FEM";
			StatusMessage = $"Da tao mo hinh nhanh: {Engine.Beams.Count} dam, {Engine.Columns.Count} cot, {Engine.Slabs.Count} san, {Engine.Levels.Count - 1} tang. Bam 'RUN FEM SOLVER' de giai.";
		}
		EyCNtCqNuDr();
	}

	public void YCUNFdLHPjJ()
	{
		DataSource = ((!(DataSource == "etabs")) ? "etabs" : "fem");
	}

	private static bool GGVNFpmRc6u(string string_104, string string_105, string string_106)
	{
		if (string.IsNullOrWhiteSpace(string_104))
		{
			return false;
		}
		string text = string_104.ToUpperInvariant().Replace(" ", "").Replace("_", "")
			.Replace("-", "")
			.Replace("+", "");
		bool flag = !string.IsNullOrEmpty(string_105) && (string_105.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || string_105.IndexOf("Gio", StringComparison.OrdinalIgnoreCase) >= 0);
		return ((text.Contains("WIND") || text.Contains("GIO") || text.Contains("W") || text.Contains("G")) | flag) & (text.EndsWith(string_106) || text.Contains(string_106));
	}

	private static double LbCNFth6ERj(string string_104)
	{
		if (!string.IsNullOrWhiteSpace(string_104))
		{
			if (!double.TryParse(string_104.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return 1.0;
			}
			if (result > 0.0)
			{
				return result;
			}
			return 1.0;
		}
		return 1.0;
	}

	public void k3nNFzArRlq()
	{
		try
		{
			object obj;
			if (zy8cU316Om5 == null || !zy8cU316Om5.IsLoaded)
			{
				zy8cU316Om5 = new HtFemDetachedSpreadsheetWindow(this);
				Application current = Application.Current;
				if (current == null)
				{
					obj = null;
				}
				else
				{
					obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
					if (obj != null)
					{
						goto IL_005f;
					}
				}
				Application current2 = Application.Current;
				obj = ((current2 == null) ? null : current2.Windows.OfType<Window>().FirstOrDefault((Window w) => w.IsLoaded));
				goto IL_005f;
			}
			zy8cU316Om5.Activate();
			if (zy8cU316Om5.WindowState == WindowState.Minimized)
			{
				zy8cU316Om5.WindowState = WindowState.Normal;
			}
			return;
			IL_005f:
			Window window = (Window)obj;
			if (window != null && window.IsLoaded)
			{
				zy8cU316Om5.Owner = window;
			}
			IsSpreadsheetDetached = true;
			zy8cU316Om5.Closed += (object? sender, EventArgs e) =>
			{
				zy8cU316Om5 = null;
				IsSpreadsheetDetached = false;
			};
			zy8cU316Om5.Show();
			StatusMessage = "Da tach bang tinh thanh cua so noi doc lap.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo cua so noi: " + ex.Message;
		}
	}

	private static bool bUZNYVst7PK(double double_48, double double_49, double double_50, double double_51, double double_52, double double_53, double double_54, double double_55, out double double_56, out double double_57)
	{
		double_56 = 0.0;
		double_57 = 0.0;
		double num = (double_48 - double_50) * (double_53 - double_55) - (double_49 - double_51) * (double_52 - double_54);
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = ((double_48 - double_52) * (double_53 - double_55) - (double_49 - double_53) * (double_52 - double_54)) / num;
			double num3 = (0.0 - ((double_48 - double_50) * (double_49 - double_53) - (double_49 - double_51) * (double_48 - double_52))) / num;
			if (num2 < 0.001 || !(num2 <= 0.999) || !(num3 >= 0.001) || !(num3 <= 0.999))
			{
				return false;
			}
			double_56 = double_48 + num2 * (double_50 - double_48);
			double_57 = double_49 + num2 * (double_51 - double_49);
			return true;
		}
		return false;
	}

	public void M10NYnhWY27()
	{
		OnPropertyChanged("IsStripDirBothActive");
		OnPropertyChanged("IsStripDirYActive");
		OnPropertyChanged("IsStripDirXActive");
		OnPropertyChanged("IsStripOuterWingActive");
		OnPropertyChanged("IsStripBoundaryFlushActive");
	}

	public void g0TNYssnUx6()
	{
		J4NNYHL9NTq();
		FoundationWorkspace foundationEngine = FoundationEngine;
		if (Engine != null)
		{
			Engine.FoundationEngine = foundationEngine;
		}
		OnPropertyChanged("SelectedSystemModuleIndex");
		OnPropertyChanged("FoundationEngine");
		OnPropertyChanged("IsModule8Foundation");
		OnPropertyChanged("IsModule9StripFooting");
		OnPropertyChanged("IsModule10SingleFooting");
		OnPropertyChanged("IsFoundationPileCapSectionVisible");
		OnPropertyChanged("IsFoundationStripConfigSectionVisible");
		OnPropertyChanged("IsFoundationStripSelectedVisible");
		OnPropertyChanged("IsFoundationSingleFootingSectionVisible");
		OnPropertyChanged("IsFoundationSingleFootingSelectedVisible");
		OnPropertyChanged("FoundationWorkspaceSummary");
		M10NYnhWY27();
	}

	private void J4NNYHL9NTq()
	{
		if (!R70cLJ7VWxb)
		{
			R70cLJ7VWxb = true;
			PileFoundationEngine.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				OnPropertyChanged("IsFoundationSingleFootingSectionVisible");
				OnPropertyChanged("IsFoundationSingleFootingSelectedVisible");
				OnPropertyChanged("FoundationWorkspaceSummary");
			};
			HsmcHnxIEb9(StripFoundationEngine);
			HsmcHnxIEb9(SingleFootingEngine);
		}
	}

	public void xuwNYUXLXOl()
	{
		if (Engine.Columns.Count != 0)
		{
			double lKkG52Qm5Q3 = Engine.Columns.Min((HtColumn c) => c.NBot?.Z ?? 0.0);
			List<HtColumn> list = (from c in Engine.Columns
				where c.NBot != null && Math.Abs(c.NBot.Z - lKkG52Qm5Q3) < 0.2
				orderby c.NBot.X, c.NBot.Y
				select c).ToList();
			if (list.Count == 0)
			{
				BaseReactions.Clear();
				return;
			}
			List<BaseReactionRow> list2 = new List<BaseReactionRow>();
			FemSolverModel femModel = Engine.FemModel;
			string IZrG5fpBSNf = ((!string.IsNullOrEmpty(A2oclPX9UJK)) ? A2oclPX9UJK : "UCOMBO1");
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			using (List<HtColumn>.Enumerator enumerator = list.GetEnumerator())
			{
				string text2;
				object obj2;
				string gridLocation;
				string text;
				double num4;
				double num5;
				double num6;
				HtColumn HQrG58BQxxk;
				double value;
				double value2;
				double value3;
				HtNode joZG557Fyfr;
				for (; enumerator.MoveNext(); text2 = (string)obj2, gridLocation = ((!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2)) ? (text + "-" + text2) : ((!string.IsNullOrEmpty(text)) ? text : text2)), num += num4, num2 += num5, num3 += num6, list2.Add(new BaseReactionRow
				{
					JointId = HQrG58BQxxk.Id,
					ColumnName = HQrG58BQxxk.Name,
					GridLocation = gridLocation,
					Story = "Base (0.00m)",
					ComboName = IZrG5fpBSNf,
					Fz = Math.Round(num4, 2),
					Fx = Math.Round(num5, 2),
					Fy = Math.Round(num6, 2),
					Mx = Math.Round(value, 2),
					My = Math.Round(value2, 2),
					Mz = Math.Round(value3, 2),
					X = joZG557Fyfr.X,
					Y = joZG557Fyfr.Y,
					Z = joZG557Fyfr.Z
				}))
				{
					HQrG58BQxxk = enumerator.Current;
					joZG557Fyfr = HQrG58BQxxk.NBot;
					num4 = Math.Abs(HQrG58BQxxk.N);
					num5 = 0.0;
					num6 = 0.0;
					value = 0.0;
					value2 = 0.0;
					value3 = 0.0;
					if (FoundationEngine != null && FoundationEngine.AllBaseReactions.Count > 0)
					{
						HtColumnBaseReaction htColumnBaseReaction = FoundationEngine.AllBaseReactions.FirstOrDefault((HtColumnBaseReaction r) =>
						{
							if (r.ColumnId != HQrG58BQxxk.Id && (Math.Abs(r.X - joZG557Fyfr.X) >= 0.05 || !(Math.Abs(r.Y - joZG557Fyfr.Y) < 0.05)))
							{
								return false;
							}
							return string.IsNullOrEmpty(IZrG5fpBSNf) || r.ComboName.Equals(IZrG5fpBSNf, StringComparison.OrdinalIgnoreCase);
						});
						if (htColumnBaseReaction != null)
						{
							num4 = Math.Abs(htColumnBaseReaction.N);
							num5 = htColumnBaseReaction.Vx;
							num6 = htColumnBaseReaction.Vy;
							value = htColumnBaseReaction.Mx;
							value2 = htColumnBaseReaction.My;
						}
					}
					if (femModel != null)
					{
						int num7 = femModel.Nodes.FindIndex((FemNode n) => !(Math.Abs(n.P.X - joZG557Fyfr.X) >= 0.05) && Math.Abs(n.P.Y - joZG557Fyfr.Y) < 0.05 && Math.Abs(n.P.Z - joZG557Fyfr.Z) < 0.05);
						if (num7 >= 0 && num7 < femModel.Nodes.Count)
						{
							double[] svaNScdluyq = femModel.Nodes[num7].svaNScdluyq;
							if (svaNScdluyq != null && svaNScdluyq.Length >= 6)
							{
								num5 = svaNScdluyq[0];
								num6 = svaNScdluyq[1];
								if (!(Math.Abs(svaNScdluyq[2]) <= 0.0001))
								{
									num4 = Math.Abs(svaNScdluyq[2]);
								}
								value = svaNScdluyq[3];
								value2 = svaNScdluyq[4];
								value3 = svaNScdluyq[5];
							}
						}
					}
					HtGridLine? htGridLine = Engine.Grids.FirstOrDefault((HtGridLine g) => g.Direction == "Y" && Math.Abs(g.X1 - joZG557Fyfr.X) < 0.25);
					object obj;
					if (htGridLine == null)
					{
						obj = null;
					}
					else
					{
						obj = htGridLine.Name;
						if (obj != null)
						{
							goto IL_0309;
						}
					}
					obj = "";
					goto IL_0309;
					IL_0309:
					text = (string)obj;
					HtGridLine? htGridLine2 = Engine.Grids.FirstOrDefault((HtGridLine g) => g.Direction == "X" && Math.Abs(g.Y1 - joZG557Fyfr.Y) < 0.25);
					if (htGridLine2 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = htGridLine2.Name;
						if (obj2 != null)
						{
							continue;
						}
					}
					obj2 = "";
				}
			}
			if (list2.Count > 0)
			{
				list2.Add(new BaseReactionRow
				{
					JointId = 9999,
					ColumnName = "TỔNG CỘNG",
					GridLocation = $"{list.Count} chân cột",
					Story = "Base (0.00m)",
					ComboName = IZrG5fpBSNf,
					Fz = Math.Round(num, 2),
					Fx = Math.Round(num2, 2),
					Fy = Math.Round(num3, 2),
					Mx = 0.0,
					My = 0.0,
					Mz = 0.0
				});
			}
			BaseReactions.Ph6NFmIXEFS(list2);
			OnPropertyChanged("BaseReactions");
		}
		else
		{
			BaseReactions.Clear();
		}
	}

	public bool iyyNYL8vejQ(int int_17)
	{
		HtLevel htLevel = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == int_17);
		if (htLevel != null)
		{
			string text = (htLevel.Name ?? string.Empty).ToLowerInvariant();
			if (text.Contains("móng") || text.Contains("mong") || text.Contains("base") || text.Contains("found") || text.Contains("fnd") || text.Contains("trệt") || text.Contains("tret") || text.Contains("ground") || text.Contains("hầm") || text.Contains("ham") || text.Contains("b1") || text.Contains("b2"))
			{
				return true;
			}
		}
		int num = ((Engine.Levels.Count > 0) ? Engine.Levels.Min((HtLevel l) => l.StoryIndex) : 0);
		if (int_17 > 0 || !Engine.Levels.Any((HtLevel l) => l.StoryIndex > int_17))
		{
			if (int_17 != num || Engine.Levels.Count <= 1)
			{
				return false;
			}
			return int_17 <= 0;
		}
		return true;
	}

	public void YlPNYC0eWc8()
	{
		try
		{
			HtFoundationSettingsDialog htFoundationSettingsDialog = new HtFoundationSettingsDialog(this);
			Application current = Application.Current;
			object obj;
			if (current == null)
			{
				obj = null;
			}
			else
			{
				obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
				if (obj != null)
				{
					goto IL_001d;
				}
			}
			obj = Application.Current?.MainWindow;
			goto IL_001d;
			IL_001d:
			Window window = (Window)obj;
			if (window != null)
			{
				htFoundationSettingsDialog.Owner = window;
			}
			htFoundationSettingsDialog.ShowDialog();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo thiet lap mong: " + ex.Message;
		}
	}

	public void fkKNYiWquOw()
	{
		try
		{
			if (Engine.CaseResultsCache.Count > 0)
			{
				int num = CWdNYlU1hYQ("active", bool_110: false);
				ActiveFoundationSubTab = "reactions";
				if (num > 0)
				{
					return;
				}
			}
			int num2 = FoundationDesignCalculator.ExENO4JcMCk(Engine, FoundationEngine);
			ActiveFoundationSubTab = "reactions";
			StatusMessage = ((num2 > 0) ? $"Da trich xuat phan luc chan cot cho {num2} vi tri tai day mong." : "Chua tim thay phan luc chan cot. Hay chay giai khung (F5) truoc.");
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi trich xuat phan luc chan cot: " + ex.Message;
		}
	}

	public void LVDNYeN0Xk2()
	{
		try
		{
			if (Engine.CaseResultsCache.Count <= 0 || CWdNYlU1hYQ("active", bool_110: false) <= 0)
			{
				int num = FoundationDesignCalculator.ExENO4JcMCk(Engine, FoundationEngine);
				StatusMessage = ((num <= 0) ? "Chua tim thay phan luc chan cot moi. Hay chay giai khung (F5) truoc." : $"Da cap nhat tai trong chan cot moi ({num} cot) - Giu nguyen 100% mat bang mong.");
				DCkcHtDjxdb?.Invoke();
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi cap nhat phan luc chan cot: " + ex.Message;
		}
	}

	public int CWdNYlU1hYQ(string string_104 = "active", bool bool_110 = true)
	{
		try
		{
			J4NNYHL9NTq();
			PileFoundationEngine.WorkspaceKind = "PILE";
			StripFoundationEngine.WorkspaceKind = "STRIP";
			SingleFootingEngine.WorkspaceKind = "SINGLE";
			if (Engine == null || Engine.Columns.Count == 0)
			{
				StatusMessage = "Mo hinh khung 3D chua co cot chan mong de trich xuat phan luc.";
				return 0;
			}
			if (Engine.CaseResultsCache.Count != 0)
			{
				List<FoundationWorkspace> list = PXtNYM8esHt(string_104);
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				foreach (FoundationWorkspace item in list)
				{
					List<ColumnReactionRow> list2 = iOmNYmAxpLD(item, out var int_);
					if (list2.Count != 0)
					{
						int num4 = item.gb9NvyPU8VV(list2);
						num2 = Math.Max(num2, int_);
						if (num == 0)
						{
							num = num4;
						}
						XWUNYjKSiry(item);
						if (bool_110 && JLJNYNT0wX6(item))
						{
							num3++;
						}
					}
				}
				OnPropertyChanged("FoundationWorkspaceSummary");
				OnPropertyChanged("FoundationEngine");
				DCkcHtDjxdb?.Invoke();
				if (num > 0)
				{
					string value = ((bool_110 && num3 > 0) ? $" Va da tinh lai {num3} workspace co san mong." : " (Giu nguyen 100% hinh hoc mong).");
					StatusMessage = $"Da cap nhat 1 chieu phan luc cho {num} chan cot x {num2} to hop ULS/SLS.{value}";
				}
				else
				{
					StatusMessage = "Khong tim thay ban ghi phan luc ULS/SLS hop le trong CaseResultsCache (ngoai tru BAO_ULS).";
				}
				return num;
			}
			StatusMessage = "Chua co ket qua giai khung 3D. Hay bam Giai khung (F5) truoc khi cap nhat phan luc mong.";
			return 0;
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi cap nhat phan luc 1 chieu: " + ex.Message;
			return 0;
		}
	}

	private List<FoundationWorkspace> PXtNYM8esHt(string string_104)
	{
		switch ((string_104 ?? "active").Trim().ToLowerInvariant())
		{
		case "pile":
		case "pilecap":
		case "8":
			return new List<FoundationWorkspace> { PileFoundationEngine };
		case "all":
			return new List<FoundationWorkspace> { PileFoundationEngine, StripFoundationEngine, SingleFootingEngine };
		case "strip":
		case "band":
		case "9":
			return new List<FoundationWorkspace> { StripFoundationEngine };
		case "single":
		case "pad":
		case "isolated":
		case "10":
			return new List<FoundationWorkspace> { SingleFootingEngine };
		default:
			if (FaTcms6mnof != 8)
			{
				if (FaTcms6mnof != 9)
				{
					if (FaTcms6mnof != 10)
					{
						return new List<FoundationWorkspace> { FoundationEngine };
					}
					return new List<FoundationWorkspace> { SingleFootingEngine };
				}
				return new List<FoundationWorkspace> { StripFoundationEngine };
			}
			return new List<FoundationWorkspace> { PileFoundationEngine };
		}
	}

	private static bool RTTNY9FNBWR(string string_104, HtRevitLoadCombination? comboDef)
	{
		if (!string.IsNullOrWhiteSpace(string_104))
		{
			if (string.Equals(string_104, "BAO_ULS", StringComparison.OrdinalIgnoreCase) || string.Equals(string_104, "BAO", StringComparison.OrdinalIgnoreCase) || string_104.StartsWith("BAO_", StringComparison.OrdinalIgnoreCase) || string_104.IndexOf("ENVELOPE", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			if (comboDef != null && (string.Equals(comboDef.Type, "Envelope", StringComparison.OrdinalIgnoreCase) || comboDef.Type.IndexOf("Env", StringComparison.OrdinalIgnoreCase) >= 0 || comboDef.State.IndexOf("ENV", StringComparison.OrdinalIgnoreCase) >= 0 || comboDef.State.IndexOf("BAO", StringComparison.OrdinalIgnoreCase) >= 0 || comboDef.Name.StartsWith("BAO", StringComparison.OrdinalIgnoreCase)))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private static bool UkQNYxDdHEf(string comboName, HtRevitLoadCombination? htRevitLoadCombination_1, HtFoundationComboItem? htFoundationComboItem_0)
	{
		if (comboName.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || comboName.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || comboName.StartsWith("SERV", StringComparison.OrdinalIgnoreCase) || comboName.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0 || comboName.IndexOf("LUN", StringComparison.OrdinalIgnoreCase) >= 0 || comboName.IndexOf("TIEUCHUAN", StringComparison.OrdinalIgnoreCase) >= 0 || comboName.IndexOf("TC_", StringComparison.OrdinalIgnoreCase) >= 0 || comboName.EndsWith("_TC", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (htRevitLoadCombination_1 != null && string.Equals(htRevitLoadCombination_1.State, "SLS", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (htFoundationComboItem_0 != null)
		{
			if (htFoundationComboItem_0.IsSelectedSLS && !htFoundationComboItem_0.IsSelectedULS)
			{
				return true;
			}
			if (string.Equals(htFoundationComboItem_0.Type, "SLS", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private List<ColumnReactionRow> iOmNYmAxpLD(FoundationWorkspace foundationWorkspace_4, out int int_17)
	{
		List<ColumnReactionRow> list = new List<ColumnReactionRow>();
		int_17 = 0;
		List<HtColumn> list2 = Engine.Columns.Where((HtColumn c) => c.NBot != null).ToList();
		if (list2.Count != 0)
		{
			double LMaG5gr0TMj = list2.Select((HtColumn c) => c.NBot.Z).DefaultIfEmpty(0.0).Min();
			list2 = list2.Where((HtColumn c) => Math.Abs(c.NBot.Z - LMaG5gr0TMj) < 0.2).ToList();
			if (list2.Count != 0)
			{
				Dictionary<string, HtRevitLoadCombination> dictionary = new Dictionary<string, HtRevitLoadCombination>(StringComparer.OrdinalIgnoreCase);
				if (Engine.RevitCombinations != null)
				{
					foreach (HtRevitLoadCombination revitCombination in Engine.RevitCombinations)
					{
						if (!string.IsNullOrWhiteSpace(revitCombination.Name) && !dictionary.ContainsKey(revitCombination.Name))
						{
							dictionary[revitCombination.Name] = revitCombination;
						}
					}
				}
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				if (Engine.RevitLoadCases != null)
				{
					foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
					{
						if (!string.IsNullOrWhiteSpace(revitLoadCase.Name))
						{
							hashSet.Add(revitLoadCase.Name);
						}
					}
				}
				Dictionary<string, HtFoundationComboItem> dictionary2 = new Dictionary<string, HtFoundationComboItem>(StringComparer.OrdinalIgnoreCase);
				foreach (HtFoundationComboItem foundationCombo in foundationWorkspace_4.FoundationCombos)
				{
					if (!string.IsNullOrWhiteSpace(foundationCombo.Name) && !dictionary2.ContainsKey(foundationCombo.Name))
					{
						dictionary2[foundationCombo.Name] = foundationCombo;
					}
				}
				List<(string, bool, HtFoundationComboItem)> list3 = new List<(string, bool, HtFoundationComboItem)>();
				List<(string, bool, HtFoundationComboItem)> list4 = new List<(string, bool, HtFoundationComboItem)>();
				foreach (KeyValuePair<string, HtCaseResultSnapshot> item2 in Engine.CaseResultsCache)
				{
					string key = item2.Key;
					dictionary.TryGetValue(key, out var value);
					if (RTTNY9FNBWR(key, value))
					{
						continue;
					}
					dictionary2.TryGetValue(key, out var value2);
					bool item = UkQNYxDdHEf(key, value, value2);
					if (value == null && value2 == null && !key.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase) && !key.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) && !key.StartsWith("COMBO", StringComparison.OrdinalIgnoreCase) && !key.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) && !key.StartsWith("SERV", StringComparison.OrdinalIgnoreCase) && !key.StartsWith("ULS", StringComparison.OrdinalIgnoreCase) && !key.StartsWith("SLS", StringComparison.OrdinalIgnoreCase))
					{
						if (hashSet.Contains(key))
						{
							list4.Add((key, item, value2));
						}
						else
						{
							list3.Add((key, item, value2));
						}
					}
					else
					{
						list3.Add((key, item, value2));
					}
				}
				List<(string, bool, HtFoundationComboItem)> list5 = ((list3.Count <= 0) ? list4 : list3);
				if (list5.Count != 0)
				{
					int_17 = list5.Count;
					List<FemNode> list6 = Engine.FemModel?.Nodes;
					{
						foreach (HtColumn GfLG5KRDBrd in list2)
						{
							HtNode nBot = GfLG5KRDBrd.NBot;
							foreach (var item3 in list5)
							{
								if (!Engine.CaseResultsCache.TryGetValue(item3.Item1, out var value3))
								{
									continue;
								}
								int num = nBot.Id;
								double fx = 0.0;
								double fy = 0.0;
								double fz = 0.0;
								double mx = 0.0;
								double my = 0.0;
								double mz = 0.0;
								bool flag = false;
								if (value3.Nodes != null && list6 != null)
								{
									double num2 = 0.0225;
									(int, double[], double[]) tuple = default;
									foreach (var node in value3.Nodes)
									{
										if (node.NodeId < 0 || node.NodeId >= list6.Count)
										{
											continue;
										}
										HtVec p = list6[node.NodeId].P;
										if (Math.Abs(p.Z - nBot.Z) > 0.2)
										{
											continue;
										}
										double num3 = p.X - nBot.X;
										double num4 = p.Y - nBot.Y;
										double num5 = num3 * num3 + num4 * num4;
										if (num5 <= num2 && node.Reaction != null && node.Reaction.Length >= 6)
										{
											num2 = num5;
											tuple = node;
											flag = Math.Abs(node.Reaction[0]) > 1E-05 || Math.Abs(node.Reaction[1]) > 1E-05 || Math.Abs(node.Reaction[2]) > 1E-05 || Math.Abs(node.Reaction[3]) > 1E-05 || Math.Abs(node.Reaction[4]) > 1E-05 || Math.Abs(node.Reaction[5]) > 1E-05;
											int num6;
											if (node.NodeId > 0)
											{
												(num6, _, _) = node;
											}
											else
											{
												num6 = num;
											}
											num = num6;
										}
									}
									if (flag && tuple.Item3 != null)
									{
										fx = tuple.Item3[0];
										fy = tuple.Item3[1];
										fz = tuple.Item3[2];
										mx = tuple.Item3[3];
										my = tuple.Item3[4];
										mz = tuple.Item3[5];
									}
								}
								if (!flag)
								{
									(int, double, double, double, double, double, double, double, double) tuple3 = ((value3.Columns == null) ? default((int, double, double, double, double, double, double, double, double)) : value3.Columns.FirstOrDefault(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) cf) => cf.ColId == GfLG5KRDBrd.Id));
									if (tuple3.Item1 != GfLG5KRDBrd.Id || (Math.Abs(tuple3.Item2) <= 1E-05 && !(Math.Abs(tuple3.Item4) > 1E-05)))
									{
										fz = Math.Abs(GfLG5KRDBrd.N);
										fx = 0.0 - GfLG5KRDBrd.V;
										fy = 0.0;
										mx = GfLG5KRDBrd.Mbot;
										my = GfLG5KRDBrd.M2_bot;
										mz = 0.0;
									}
									else
									{
										fz = Math.Abs(tuple3.Item2);
										fx = 0.0 - tuple3.Item5;
										fy = 0.0;
										mx = tuple3.Item4;
										my = tuple3.Item9;
										mz = 0.0;
									}
								}
								bool isSelected = item3.Item3 == null || item3.Item3.IsSelected || item3.Item3.IsSelectedULS || item3.Item3.IsSelectedSLS;
								list.Add(new ColumnReactionRow
								{
									NodeId = num,
									ColumnId = GfLG5KRDBrd.Id,
									ColumnName = (string.IsNullOrEmpty(GfLG5KRDBrd.Name) ? $"C{GfLG5KRDBrd.Id}" : GfLG5KRDBrd.Name),
									ComboName = item3.Item1,
									IsServiceability = item3.Item2,
									IsSelected = isSelected,
									X = nBot.X,
									Y = nBot.Y,
									Z = nBot.Z,
									Width = ((GfLG5KRDBrd.Width <= 0.0) ? 0.22 : GfLG5KRDBrd.Width),
									Height = ((GfLG5KRDBrd.Height <= 0.0) ? 0.35 : GfLG5KRDBrd.Height),
									RotationDeg = GfLG5KRDBrd.RotationDeg,
									Fx = fx,
									Fy = fy,
									Fz = fz,
									Mx = mx,
									My = my,
									Mz = mz
								});
							}
						}
						return list;
					}
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private void XWUNYjKSiry(FoundationWorkspace foundationWorkspace_4)
	{
		if (Engine?.RevitCombinations == null || Engine.RevitCombinations.Count == 0)
		{
			return;
		}
		foreach (HtFoundationComboItem jYYG5oLAT3r in foundationWorkspace_4.FoundationCombos)
		{
			HtRevitLoadCombination htRevitLoadCombination = Engine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination r) => string.Equals(r.Name, jYYG5oLAT3r.Name, StringComparison.OrdinalIgnoreCase));
			if (htRevitLoadCombination == null)
			{
				continue;
			}
			if ((string.IsNullOrEmpty(jYYG5oLAT3r.FormulaDisplay) || string.Equals(jYYG5oLAT3r.FormulaDisplay, jYYG5oLAT3r.Name, StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrEmpty(htRevitLoadCombination.FormulaDisplay))
			{
				jYYG5oLAT3r.FormulaDisplay = htRevitLoadCombination.FormulaDisplay;
			}
			if (htRevitLoadCombination.Components == null || htRevitLoadCombination.Components.Count <= 0 || jYYG5oLAT3r.Components.Count != 0)
			{
				continue;
			}
			foreach (KeyValuePair<string, double> component in htRevitLoadCombination.Components)
			{
				jYYG5oLAT3r.Components[component.Key] = component.Value;
			}
		}
	}

	private bool JLJNYNT0wX6(FoundationWorkspace foundationWorkspace_4)
	{
		if (foundationWorkspace_4 != SingleFootingEngine)
		{
			string string_;
			if (foundationWorkspace_4 != StripFoundationEngine)
			{
				if (foundationWorkspace_4 != PileFoundationEngine)
				{
					return false;
				}
				if (foundationWorkspace_4.PileCaps.Count != 0)
				{
					if (FoundationDesignCalculator.XptNqecJgIJ(foundationWorkspace_4, out string_))
					{
						foundationWorkspace_4.LM4Nvf63GYN(ActiveCase ?? "BAO_ULS");
					}
					return true;
				}
				return false;
			}
			if (foundationWorkspace_4.StripFootings.Count == 0)
			{
				return false;
			}
			if (FoundationDesignCalculator.XptNqecJgIJ(foundationWorkspace_4, out string_))
			{
				FoundationDesignCalculator.rOPNqQQ7iZj(foundationWorkspace_4);
			}
			return true;
		}
		if (foundationWorkspace_4.SingleFootings.Count == 0)
		{
			return false;
		}
		FoundationDesignCalculator.CZ8Nqr7732b(foundationWorkspace_4);
		return true;
	}

	public void oblNYcxFtd0()
	{
		try
		{
			y1dhwPJkOZZ("Tu dong bo tri dai mong coc");
			if (FoundationEngine.BaseReactions.Count != 0 || FoundationEngine.AllBaseReactions.Count != 0)
			{
				if (FoundationEngine.BaseReactions.Count == 0 && FoundationEngine.AllBaseReactions.Count > 0)
				{
					FoundationEngine.e5YNvhfw7mI();
				}
			}
			else
			{
				fkKNYiWquOw();
			}
			int value = FoundationDesignCalculator.cVhNOok2dEe(FoundationEngine, FoundationEngine.DefaultRallow, FoundationEngine.DefaultPileKz);
			ActiveFoundationSubTab = "pilecaps";
			StatusMessage = $"Da tu dong bo tri {value} dai mong coc.";
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi bo tri dai coc: " + ex.Message;
		}
	}

	public void POHNYTFYJO5()
	{
		try
		{
			y1dhwPJkOZZ("Tu dong bo tri mong bang");
			if (FoundationEngine.BaseReactions.Count != 0 || FoundationEngine.AllBaseReactions.Count != 0)
			{
				if (FoundationEngine.BaseReactions.Count == 0 && FoundationEngine.AllBaseReactions.Count > 0)
				{
					FoundationEngine.e5YNvhfw7mI();
				}
			}
			else
			{
				fkKNYiWquOw();
			}
			int value = FoundationDesignCalculator.dBQNOzGVCxX(FoundationEngine, FoundationEngine.DefaultStripBeamWidth, FoundationEngine.DefaultStripBeamHeight, FoundationEngine.DefaultStripFlangeWidth, FoundationEngine.DefaultStripFlangeThickness, FoundationEngine.DefaultSoilCz, FoundationEngine.DefaultStripRtc, FoundationEngine.StripDirectionMode, FoundationEngine.StripOuterWingMode);
			ActiveFoundationSubTab = "strips";
			StatusMessage = $"Da tu dong tao {value} doan dam mong bang ({FoundationEngine.SoilBays.Count} o dat).";
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi tao mong bang: " + ex.Message;
		}
	}

	public void AsrNY3XGBh0()
	{
		try
		{
			y1dhwPJkOZZ("Tu dong bo tri mong don");
			if (FoundationEngine.BaseReactions.Count == 0 && FoundationEngine.AllBaseReactions.Count == 0)
			{
				fkKNYiWquOw();
			}
			else if (FoundationEngine.BaseReactions.Count == 0 && FoundationEngine.AllBaseReactions.Count > 0)
			{
				FoundationEngine.e5YNvhfw7mI();
			}
			int value = FoundationDesignCalculator.e3CNq6qyjKy(FoundationEngine, Engine, FoundationEngine.DefaultSingleFootingHeight, FoundationEngine.DefaultSingleFootingDepth, FoundationEngine.DefaultSingleFootingRtc);
			ActiveFoundationSubTab = "singlefooting";
			if (FoundationEngine.SelectedSingleFooting == null && FoundationEngine.SingleFootings.Count > 0)
			{
				FoundationEngine.SelectedSingleFooting = FoundationEngine.SingleFootings[0];
			}
			StatusMessage = $"Da tu dong tinh so bo kich thuoc {value} mong don.";
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi bo tri mong don: " + ex.Message;
		}
	}

	public void spQNYZGtd2P()
	{
		try
		{
			y1dhwPJkOZZ("Kiem toan mong don TCVN");
			if (FoundationEngine.SingleFootings.Count == 0)
			{
				AsrNY3XGBh0();
			}
			int value = FoundationDesignCalculator.CZ8Nqr7732b(FoundationEngine);
			ActiveFoundationSubTab = "singlefooting";
			if (FoundationEngine.SelectedSingleFooting == null && FoundationEngine.SingleFootings.Count > 0)
			{
				FoundationEngine.SelectedSingleFooting = FoundationEngine.SingleFootings[0];
			}
			StatusMessage = $"Da kiem toan {value}/{FoundationEngine.SingleFootings.Count} mong don TCVN.";
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi kiem toan mong don: " + ex.Message;
		}
	}

	public void axcNYPwMCYP()
	{
		try
		{
			y1dhwPJkOZZ("Xoa mong don");
			FoundationEngine.SingleFootings.Clear();
			FoundationEngine.SelectedSingleFooting = null;
			StatusMessage = "Da xoa toan bo mong don.";
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi xoa mong don: " + ex.Message;
		}
	}

	public void E2jNYREDjCa()
	{
		try
		{
			y1dhwPJkOZZ("Ap dung thong so mac dinh cho toan bo mong don");
			FoundationEngine.P2aNvJV42BL();
			int count = FoundationEngine.SingleFootings.Count;
			if (count <= 0)
			{
				StatusMessage = $"Da luu thong so dau vao mac dinh (Df={FoundationEngine.DefaultSingleFootingDepth:F2}m, Rtc={FoundationEngine.DefaultSingleFootingRtc:F0}kPa, {FoundationEngine.DefaultSingleFootingConcrete}, {FoundationEngine.DefaultSingleFootingSteel}). Bam 'So bo (Auto-Size)' hoac 'Kiem toan TCVN' de bat dau tinh.";
			}
			else
			{
				FoundationDesignCalculator.CZ8Nqr7732b(FoundationEngine);
				StatusMessage = $"Da ap dung thong so va tinh toan lai cho {count} mong don (Df={FoundationEngine.DefaultSingleFootingDepth:F2}m, Rtc={FoundationEngine.DefaultSingleFootingRtc:F0}kPa, {FoundationEngine.DefaultSingleFootingConcrete}, {FoundationEngine.DefaultSingleFootingSteel}).";
			}
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi ap dung thong so mong don: " + ex.Message;
		}
	}

	public void YBZNYJ6Ib1v()
	{
		try
		{
			IsolatedFootingDesignRow selectedSingleFooting = FoundationEngine.SelectedSingleFooting;
			if (selectedSingleFooting != null)
			{
				y1dhwPJkOZZ("Tinh lai mong " + selectedSingleFooting.Name);
				if (!FoundationDesignCalculator.dgoNqXbJB6N(selectedSingleFooting, FoundationEngine))
				{
					StatusMessage = "Khong the kiem toan mong " + selectedSingleFooting.Name + ", vui long kiem tra phan luc cot.";
				}
				else
				{
					StatusMessage = $"Da kiem toan lai mong {selectedSingleFooting.Name} ({selectedSingleFooting.DimensionDisplay}): {(selectedSingleFooting.IsPass ? "DAT (PASS)" : "CHUA DAT (FAIL)")}.";
				}
				DCkcHtDjxdb?.Invoke();
			}
			else
			{
				StatusMessage = "Vui long chon mot mong don trong bang de kiem toan.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi tinh lai mong don: " + ex.Message;
		}
	}

	public void PxwNYDkDuBA()
	{
		try
		{
			if (FoundationEngine.BaseReactions.Count == 0 && FoundationEngine.AllBaseReactions.Count > 0)
			{
				FoundationEngine.e5YNvhfw7mI();
			}
			if (FoundationEngine.BaseReactions.Count == 0 || FoundationEngine.AutoUpdateReactionsBeforeFemSolve)
			{
				LVDNYeN0Xk2();
			}
			if (FoundationEngine.PileCaps.Count == 0 && FoundationEngine.StripFootings.Count == 0)
			{
				StatusMessage = "Chua co dai mong coc hoac dam mong bang nao de giai FEM. Vui long bo tri mong truoc.";
				return;
			}
			bool flag = FoundationDesignCalculator.XptNqecJgIJ(FoundationEngine, out var string_);
			StatusMessage = string_;
			ActiveFoundationSubTab = ((FoundationEngine.PileCaps.Count <= 0) ? "strips" : "pilecaps");
			if (flag)
			{
				FoundationEngine.DisplayMode = "Moments";
				FoundationEngine.ShowBeamMoments = true;
				FoundationEngine.ShowBeamShears = false;
				FoundationEngine.LM4Nvf63GYN(ActiveCase ?? "UCOMBO1");
			}
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi giai FEM mong: " + ex.Message;
		}
	}

	public void NVYNYbSc7CC()
	{
		try
		{
			if (FoundationEngine.BaseReactions.Count == 0 || FoundationEngine.AutoUpdateReactionsBeforeFemSolve)
			{
				LVDNYeN0Xk2();
			}
			if (FoundationEngine.StripFootings.Count != 0)
			{
				bool flag = FoundationDesignCalculator.uTENqlUowqU(FoundationEngine, out var string_);
				StatusMessage = string_;
				ActiveFoundationSubTab = "strips";
				if (flag)
				{
					FoundationEngine.DisplayMode = "Moments";
					FoundationEngine.ShowBeamMoments = true;
					FoundationEngine.ShowBeamShears = false;
					FoundationEngine.LM4Nvf63GYN(ActiveCase ?? "UCOMBO1");
				}
				DCkcHtDjxdb?.Invoke();
			}
			else
			{
				StatusMessage = "Chua co dam mong bang nao de tinh lap do lun. Vui long bam 'Tu dong bo tri mong bang' truoc.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi tinh lap do lun mong bang: " + ex.Message;
		}
	}

	public void vBGNYvxp3mG()
	{
		try
		{
			if (!IsModule9StripFooting || FoundationEngine.StripFootings.Count != 0)
			{
				if (FoundationEngine.PileCaps.Count != 0 || FoundationEngine.StripFootings.Count != 0)
				{
					int value = FoundationDesignCalculator.U74NqPM8q1K(FoundationEngine, MeshElementSize);
					FoundationEngine.ShowCapMesh = true;
					FoundationEngine.ShowCapStressContour = false;
					StatusMessage = $"Da chia luoi xem truoc mat bang mong: {value} phan tu Quad (Co luoi ~{MeshElementSize:F2}m, {MeshMethod}).";
					DCkcHtDjxdb?.Invoke();
				}
				else
				{
					StatusMessage = "Chua co dai mong hoac dam mong nao de chia luoi. Vui long sinh mong truoc.";
				}
			}
			else
			{
				StatusMessage = "Chua co doan dam mong bang nao de chia luoi. Vui long bam 'Tu dong bo tri mong bang'.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi chia luoi mong: " + ex.Message;
		}
	}

	public void nLsNYBZVZcD()
	{
		try
		{
			if (FoundationEngine.PileCaps.Count != 0 || FoundationEngine.StripFootings.Count != 0)
			{
				int num = 0;
				FemSolverModel femModel = Engine.FemModel;
				if (femModel != null)
				{
					foreach (HtPileCapModel BVeG5Ap7oq8 in FoundationEngine.PileCaps)
					{
						HtColumn htColumn = Engine.Columns.FirstOrDefault((HtColumn c) => c.Id == BVeG5Ap7oq8.ColumnId);
						if (htColumn == null || htColumn.NBot == null)
						{
							continue;
						}
						HtVec IMgG5pNGRoo = new HtVec(htColumn.NBot.X, htColumn.NBot.Y, htColumn.NBot.Z);
						femModel.Supports.RemoveAll((FemSupport s) => s.Kind == 0 && s.S16NStV6GDI.Any((HtVec b) => (b - IMgG5pNGRoo).Length < 0.1));
						FemSupport femSupport2 = new FemSupport
						{
							Kind = 0,
							S16NStV6GDI = new List<HtVec> { IMgG5pNGRoo },
							Fixed = new bool[6],
							JaTNSzI5tB3 = new double[6]
						};
						femModel.Supports.Add(femSupport2);
						double num2 = BVeG5Ap7oq8.Piles.Sum((HtPileModel htPileModel) => htPileModel.Kz);
						if (!(num2 >= 1000.0))
						{
							num2 = (double)Math.Max(1, BVeG5Ap7oq8.Piles.Count) * 25000.0;
						}
						femSupport2.Fixed[0] = true;
						femSupport2.Fixed[1] = true;
						femSupport2.Fixed[2] = false;
						femSupport2.JaTNSzI5tB3[2] = num2;
						double num3 = 0.0;
						double num4 = 0.0;
						foreach (HtPileModel pile in BVeG5Ap7oq8.Piles)
						{
							double num5 = pile.X - BVeG5Ap7oq8.ColumnCenterX;
							double num6 = pile.Y - BVeG5Ap7oq8.ColumnCenterY;
							num3 += pile.Kz * (num6 * num6);
							num4 += pile.Kz * (num5 * num5);
						}
						if (!(BVeG5Ap7oq8.PresetType == "1P") && BVeG5Ap7oq8.Piles.Count != 1)
						{
							if (!(num3 <= 10.0))
							{
								femSupport2.Fixed[3] = false;
								femSupport2.JaTNSzI5tB3[3] = num3;
							}
							if (!(num4 <= 10.0))
							{
								femSupport2.Fixed[4] = false;
								femSupport2.JaTNSzI5tB3[4] = num4;
							}
							femSupport2.Fixed[5] = true;
						}
						else
						{
							femSupport2.Fixed[3] = false;
							femSupport2.Fixed[4] = false;
							femSupport2.Fixed[5] = false;
						}
						int num7 = femModel.Nodes.FindIndex((FemNode n) => (n.P - IMgG5pNGRoo).Length < 0.05);
						if (num7 >= 0)
						{
							femModel.Nodes[num7].Fixed = (bool[])femSupport2.Fixed.Clone();
							femModel.Nodes[num7].hpTNSjIAPIk = (double[])femSupport2.JaTNSzI5tB3.Clone();
						}
						num++;
					}
					int num8 = 0;
					foreach (HtTieBeamModel NVtGusf7JJ1 in FoundationEngine.TieBeams)
					{
						HtPileCapModel KuUGuLr9YP7 = FoundationEngine.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == NVtGusf7JJ1.StartCapId);
						HtPileCapModel XbJGuCII1pl = FoundationEngine.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == NVtGusf7JJ1.EndCapId);
						if (KuUGuLr9YP7 == null || XbJGuCII1pl == null)
						{
							continue;
						}
						HtColumn htColumn2 = Engine.Columns.FirstOrDefault((HtColumn c) => c.Id == KuUGuLr9YP7.ColumnId);
						HtColumn htColumn3 = Engine.Columns.FirstOrDefault((HtColumn c) => c.Id == XbJGuCII1pl.ColumnId);
						if (htColumn2 != null && htColumn3 != null && htColumn2.NBot != null && htColumn3.NBot != null)
						{
							HtVec p = new HtVec(htColumn2.NBot.X, htColumn2.NBot.Y, htColumn2.NBot.Z);
							HtVec p2 = new HtVec(htColumn3.NBot.X, htColumn3.NBot.Y, htColumn3.NBot.Z);
							if (!femModel.Members.Any((FemMember m) => m.Id == 5000 + NVtGusf7JJ1.Id))
							{
								int p8INSwraEM = femModel.AddNode(p);
								int end = femModel.AddNode(p2);
								FemSectionProperties section = FemSectionProperties.Rectangle(NVtGusf7JJ1.Width, NVtGusf7JJ1.Height, 30000000.0, 0.2, 25.0);
								femModel.Members.Add(new FemMember
								{
									Id = 5000 + NVtGusf7JJ1.Id,
									Name = NVtGusf7JJ1.Name,
									p8INSwraEM3 = p8INSwraEM,
									End = end,
									Section = section
								});
								num8++;
							}
						}
					}
					StatusMessage = $"Da dong bo lo xo cho {num} chan cot va {num8} dam giang vao mo hinh khung 3D (SSI). Chuyen sang Tab 4 va bam RUN SOLVER (F5) de kiem tra chuyen vi khung.";
					DCkcHtDjxdb?.Invoke();
				}
				else
				{
					StatusMessage = "Chua khoi tao mo hinh FEM khung 3D.";
				}
			}
			else
			{
				StatusMessage = "Chua co dai coc hoac mong bang nao duoc tao de dong bo sang khung 3D.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi dong bo lo xo mong vao khung 3D: " + ex.Message;
		}
	}

	public void qtZNYGtudJ6()
	{
		Cursor overrideCursor = Mouse.OverrideCursor;
		try
		{
			if (!IsModule9StripFooting)
			{
				if (FoundationEngine.PileCaps.Count == 0)
				{
					StatusMessage = "Chua co dai mong coc nao de xuat SAFE. Vui long bo tri dai coc truoc.";
					return;
				}
			}
			else if (FoundationEngine.StripFootings.Count == 0)
			{
				StatusMessage = "Chua co dam mong bang nao de xuat SAFE. Vui long bo tri mong bang truoc.";
				return;
			}
			Mouse.OverrideCursor = Cursors.Wait;
			StatusMessage = "Dang ket noi va day truc tiep mo hinh mong sang CSI SAFE...";
			bool flag = SafeFoundationExporter.vwTNqqHKyak(FoundationEngine, Engine, out var string_, IsModule9StripFooting);
			StatusMessage = string_;
			try
			{
				MessageBox.Show(string_, "Xuat sang CSI SAFE", MessageBoxButton.OK, (!flag) ? MessageBoxImage.Exclamation : MessageBoxImage.Asterisk);
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi khi day sang CSI SAFE: " + ex.Message;
			try
			{
				MessageBox.Show(StatusMessage, "Loi Xuat sang CSI SAFE", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			catch
			{
			}
		}
		finally
		{
			Mouse.OverrideCursor = overrideCursor;
		}
	}

	public void RQwNYh8r6Yd()
	{
		try
		{
			object obj;
			if (HdVcCy4WV95 == null || !HdVcCy4WV95.IsLoaded)
			{
				HdVcCy4WV95 = new HtsinglefootingAuditWindow(this);
				Application current = Application.Current;
				if (current != null)
				{
					obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
					if (obj != null)
					{
						goto IL_003f;
					}
				}
				else
				{
					obj = null;
				}
				Application current2 = Application.Current;
				obj = ((current2 != null) ? current2.Windows.OfType<Window>().FirstOrDefault((Window w) => w.IsLoaded) : null);
				goto IL_003f;
			}
			HdVcCy4WV95.Activate();
			if (HdVcCy4WV95.WindowState == WindowState.Minimized)
			{
				HdVcCy4WV95.WindowState = WindowState.Normal;
			}
			return;
			IL_003f:
			Window window = (Window)obj;
			if (window != null && window.IsLoaded)
			{
				HdVcCy4WV95.Owner = window;
			}
			HdVcCy4WV95.Closed += (object? sender, EventArgs e) =>
			{
				HdVcCy4WV95 = null;
			};
			HdVcCy4WV95.Show();
			StatusMessage = "Da mo cua so noi Bang kiem toan mong don 8 cot chuan vang Gold.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo cua so kiem toan mong don: " + ex.Message;
		}
	}

	public void lfrNYwu8I65()
	{
		try
		{
			ICollectionView defaultView = CollectionViewSource.GetDefaultView(RebarDemands);
			if (defaultView == null)
			{
				return;
			}
			if (string.IsNullOrEmpty(IjyciJ06QpC) || IjyciJ06QpC.Equals("All", StringComparison.OrdinalIgnoreCase))
			{
				defaultView.Filter = null;
			}
			else
			{
				defaultView.Filter = (object object_3) => (object_3 as DesignSummaryRow)?.ElementType.Equals(IjyciJ06QpC, StringComparison.OrdinalIgnoreCase) ?? false;
			}
			defaultView.Refresh();
		}
		catch
		{
		}
	}

	public void YAvNYQGuKvv()
	{
		x4dciDEG4Mm = "Tất cả tầng";
		xOvcibgKorn = string.Empty;
		I9ocivRqj6y = "Tất cả trạng thái";
		xXdcm1PWDuy = "TẤT CẢ";
		OnPropertyChanged("FilterRebarStory");
		OnPropertyChanged("FilterRebarSearchText");
		OnPropertyChanged("FilterRebarStatus");
		OnPropertyChanged("FilterBeamType");
		vR1NY6jf9sT();
	}

	public void vR1NY6jf9sT()
	{
		try
		{
			ICollectionView defaultView = CollectionViewSource.GetDefaultView(ColumnRebarResults);
			if (defaultView != null)
			{
				defaultView.Filter = (object object_3) =>
				{
					ColumnDesignRow Ua2GIzVM1jk = object_3 as ColumnDesignRow;
					if (Ua2GIzVM1jk == null)
					{
						return false;
					}
					if (string.IsNullOrEmpty(FilterRebarStory) || !(FilterRebarStory != "Tất cả tầng"))
					{
						goto IL_0040;
					}
					string value = $"Tầng {Ua2GIzVM1jk.Story}";
					HtLevel? htLevel = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == Ua2GIzVM1jk.Story);
					object obj2;
					if (htLevel == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = htLevel.Name;
						if (obj2 != null)
						{
							goto IL_020a;
						}
					}
					obj2 = "";
					goto IL_020a;
					IL_020a:
					string value2 = (string)obj2;
					if (!FilterRebarStory.Equals(value, StringComparison.OrdinalIgnoreCase) && !FilterRebarStory.Equals(Ua2GIzVM1jk.Story.ToString(), StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(value2) || !FilterRebarStory.Equals(value2, StringComparison.OrdinalIgnoreCase)))
					{
						return false;
					}
					goto IL_0040;
					IL_0040:
					if (!string.IsNullOrEmpty(FilterRebarStatus) && FilterRebarStatus != "Tất cả trạng thái")
					{
						if (FilterRebarStatus == "PASS" && Ua2GIzVM1jk.Status != "PASS")
						{
							return false;
						}
						if (FilterRebarStatus.Contains("CHƯA ĐẠT") && Ua2GIzVM1jk.Status == "PASS")
						{
							return false;
						}
					}
					if (!string.IsNullOrWhiteSpace(FilterRebarSearchText))
					{
						string value3 = FilterRebarSearchText.Trim();
						if ((string.IsNullOrEmpty(Ua2GIzVM1jk.GroupName) || Ua2GIzVM1jk.GroupName.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(Ua2GIzVM1jk.ElementName) || Ua2GIzVM1jk.ElementName.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(Ua2GIzVM1jk.Section) || Ua2GIzVM1jk.Section.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(Ua2GIzVM1jk.GoverningCombo) || Ua2GIzVM1jk.GoverningCombo.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(Ua2GIzVM1jk.RebarChosenCol) || Ua2GIzVM1jk.RebarChosenCol.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0))
						{
							return false;
						}
					}
					return true;
				};
				defaultView.Refresh();
			}
			ICollectionView defaultView2 = CollectionViewSource.GetDefaultView(BeamRebarResults);
			if (defaultView2 != null)
			{
				defaultView2.Filter = (object object_3) =>
				{
					BeamDesignRow bhfGynTJ3U2 = object_3 as BeamDesignRow;
					if (bhfGynTJ3U2 == null)
					{
						return false;
					}
					if (!string.IsNullOrEmpty(FilterBeamType) && FilterBeamType != "TẤT CẢ")
					{
						if (FilterBeamType.Equals("DẦM KHUNG", StringComparison.OrdinalIgnoreCase) && bhfGynTJ3U2.BeamType != "DẦM KHUNG")
						{
							return false;
						}
						if (FilterBeamType.Equals("DẦM MÓNG", StringComparison.OrdinalIgnoreCase) && bhfGynTJ3U2.BeamType != "DẦM MÓNG" && bhfGynTJ3U2.BeamType != "MÓNG BĂNG")
						{
							return false;
						}
					}
					if (string.IsNullOrEmpty(FilterRebarStory) || !(FilterRebarStory != "Tất cả tầng"))
					{
						goto IL_0059;
					}
					string value = $"Tầng {bhfGynTJ3U2.Story}";
					HtLevel? htLevel = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == bhfGynTJ3U2.Story);
					object obj2;
					if (htLevel == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = htLevel.Name;
						if (obj2 != null)
						{
							goto IL_031c;
						}
					}
					obj2 = "";
					goto IL_031c;
					IL_0059:
					if (!string.IsNullOrEmpty(FilterRebarStatus) && FilterRebarStatus != "Tất cả trạng thái")
					{
						if (FilterRebarStatus == "PASS" && bhfGynTJ3U2.Status != "PASS")
						{
							return false;
						}
						if (FilterRebarStatus.Contains("CHƯA ĐẠT") && bhfGynTJ3U2.Status == "PASS")
						{
							return false;
						}
					}
					if (!string.IsNullOrWhiteSpace(FilterRebarSearchText))
					{
						string value2 = FilterRebarSearchText.Trim();
						if ((string.IsNullOrEmpty(bhfGynTJ3U2.GroupName) || bhfGynTJ3U2.GroupName.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.ElementName) || bhfGynTJ3U2.ElementName.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.Section) || bhfGynTJ3U2.Section.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.BeamType) || bhfGynTJ3U2.BeamType.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.GoverningCombo) || bhfGynTJ3U2.GoverningCombo.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.TopRebarDisplay) || bhfGynTJ3U2.TopRebarDisplay.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.BotRebarDisplay) || bhfGynTJ3U2.BotRebarDisplay.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0))
						{
							return false;
						}
					}
					return true;
					IL_031c:
					string value3 = (string)obj2;
					if (!FilterRebarStory.Equals(value, StringComparison.OrdinalIgnoreCase) && !FilterRebarStory.Equals(bhfGynTJ3U2.Story.ToString(), StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(value3) || !FilterRebarStory.Equals(value3, StringComparison.OrdinalIgnoreCase)))
					{
						return false;
					}
					goto IL_0059;
				};
				defaultView2.Refresh();
			}
			ICollectionView defaultView3 = CollectionViewSource.GetDefaultView(SlabRebarResults);
			if (defaultView3 == null)
			{
				return;
			}
			defaultView3.Filter = (object object_3) =>
			{
				SlabStripDesignResult lXFGyH8cDYj = object_3 as SlabStripDesignResult;
				if (lXFGyH8cDYj == null)
				{
					return false;
				}
				if (string.IsNullOrEmpty(FilterRebarStory) || !(FilterRebarStory != "Tất cả tầng"))
				{
					goto IL_002d;
				}
				string value = $"Tầng {lXFGyH8cDYj.Story}";
				HtLevel? htLevel = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == lXFGyH8cDYj.Story);
				object obj2;
				if (htLevel == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = htLevel.Name;
					if (obj2 != null)
					{
						goto IL_01ef;
					}
				}
				obj2 = "";
				goto IL_01ef;
				IL_01ef:
				string value2 = (string)obj2;
				if (!FilterRebarStory.Equals(value, StringComparison.OrdinalIgnoreCase) && !FilterRebarStory.Equals(lXFGyH8cDYj.Story.ToString(), StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(value2) || !FilterRebarStory.Equals(value2, StringComparison.OrdinalIgnoreCase)))
				{
					return false;
				}
				goto IL_002d;
				IL_002d:
				if (!string.IsNullOrEmpty(FilterRebarStatus) && FilterRebarStatus != "Tất cả trạng thái")
				{
					if (FilterRebarStatus == "PASS" && lXFGyH8cDYj.Status != "PASS")
					{
						return false;
					}
					if (FilterRebarStatus.IndexOf("CHƯA ĐẠT", StringComparison.OrdinalIgnoreCase) >= 0 && lXFGyH8cDYj.Status == "PASS")
					{
						return false;
					}
				}
				if (!string.IsNullOrWhiteSpace(FilterRebarSearchText))
				{
					string value3 = FilterRebarSearchText.Trim();
					if ((string.IsNullOrEmpty(lXFGyH8cDYj.StripName) || lXFGyH8cDYj.StripName.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(lXFGyH8cDYj.Direction) || lXFGyH8cDYj.Direction.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(lXFGyH8cDYj.RebarChosenTop) || lXFGyH8cDYj.RebarChosenTop.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(lXFGyH8cDYj.RebarChosenBot) || lXFGyH8cDYj.RebarChosenBot.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(lXFGyH8cDYj.GoverningCombo) || lXFGyH8cDYj.GoverningCombo.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(lXFGyH8cDYj.Status) || lXFGyH8cDYj.Status.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0))
					{
						return false;
					}
				}
				return true;
			};
			defaultView3.Refresh();
		}
		catch
		{
		}
	}

	public void nOsNYrFtduZ()
	{
		List<string> list = Engine.RevitCombinations.Select((HtRevitLoadCombination c) => c.Name).ToList();
		if (list.Count == 0)
		{
			FemSolverModel? femModel = Engine.FemModel;
			if (femModel != null && femModel.Combinations.Count > 0)
			{
				list = Engine.FemModel.Combinations.Keys.ToList();
			}
		}
		AvailableBeamUlsCombos.Clear();
		foreach (string item in list.Where((string string_104) => string_104.Equals("BAO_ULS", StringComparison.OrdinalIgnoreCase) || string_104.StartsWith("BAO", StringComparison.OrdinalIgnoreCase) || string_104.IndexOf("ENV", StringComparison.OrdinalIgnoreCase) >= 0 || Engine.RevitCombinations.Any((HtRevitLoadCombination rc) => rc.Name.Equals(string_104, StringComparison.OrdinalIgnoreCase) && rc.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase))).Distinct(StringComparer.OrdinalIgnoreCase).ToList())
		{
			AvailableBeamUlsCombos.Add(item);
		}
		foreach (string item2 in list.Where((string c) => c.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase)))
		{
			if (!AvailableBeamUlsCombos.Contains(item2))
			{
				AvailableBeamUlsCombos.Add(item2);
			}
		}
		if (AvailableBeamUlsCombos.Count == 0)
		{
			foreach (string item3 in list)
			{
				AvailableBeamUlsCombos.Add(item3);
			}
			if (AvailableBeamUlsCombos.Count == 0)
			{
				AvailableBeamUlsCombos.Add("BAO_ULS");
			}
		}
		if (!AvailableBeamUlsCombos.Contains(SelectedBeamUlsCombo))
		{
			SelectedBeamUlsCombo = AvailableBeamUlsCombos.FirstOrDefault((string c) => c == "BAO_ULS") ?? AvailableBeamUlsCombos.FirstOrDefault((string c) => c.StartsWith("BAO", StringComparison.OrdinalIgnoreCase)) ?? AvailableBeamUlsCombos[0];
		}
		AvailableBeamDeflectionCombos.Clear();
		string text = list.FirstOrDefault((string c) => c.Equals("TTTX_TTTT", StringComparison.OrdinalIgnoreCase)) ?? list.FirstOrDefault((string c) => c.ToUpper().Contains("TTTT") || c.ToUpper().Contains("SLS1") || c.ToUpper().Contains("TP"));
		if (!string.IsNullOrEmpty(text))
		{
			AvailableBeamDeflectionCombos.Add(text);
		}
		foreach (string item4 in list.Where((string c) => c.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || c.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || c.StartsWith("SLS", StringComparison.OrdinalIgnoreCase)))
		{
			if (!AvailableBeamDeflectionCombos.Contains(item4))
			{
				AvailableBeamDeflectionCombos.Add(item4);
			}
		}
		if (AvailableBeamDeflectionCombos.Count == 0)
		{
			foreach (string item5 in list)
			{
				AvailableBeamDeflectionCombos.Add(item5);
			}
			if (AvailableBeamDeflectionCombos.Count == 0)
			{
				AvailableBeamDeflectionCombos.Add("TTTX_TTTT");
			}
		}
		if (!AvailableBeamDeflectionCombos.Contains(SelectedBeamDeflectionCombo))
		{
			SelectedBeamDeflectionCombo = AvailableBeamDeflectionCombos.FirstOrDefault((string c) => c.Contains("TTTX_TTTT") || c.ToUpper().Contains("SLS1") || c.ToUpper().Contains("TP")) ?? AvailableBeamDeflectionCombos[0];
		}
		AvailableBeamCrackCombos.Clear();
		string text2 = list.FirstOrDefault((string c) => c.Equals("TTTX_TTDH", StringComparison.OrdinalIgnoreCase)) ?? list.FirstOrDefault((string c) => c.ToUpper().Contains("TTDH") || c.ToUpper().Contains("SLS2") || c.ToUpper().Contains("LONG") || c.ToUpper().Contains("DH"));
		if (!string.IsNullOrEmpty(text2))
		{
			AvailableBeamCrackCombos.Add(text2);
		}
		foreach (string item6 in list.Where((string c) => c.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || c.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || c.StartsWith("SLS", StringComparison.OrdinalIgnoreCase)))
		{
			if (!AvailableBeamCrackCombos.Contains(item6))
			{
				AvailableBeamCrackCombos.Add(item6);
			}
		}
		if (AvailableBeamCrackCombos.Count == 0)
		{
			foreach (string item7 in list)
			{
				AvailableBeamCrackCombos.Add(item7);
			}
			if (AvailableBeamCrackCombos.Count == 0)
			{
				AvailableBeamCrackCombos.Add("TTTX_TTDH");
			}
		}
		if (!AvailableBeamCrackCombos.Contains(SelectedBeamCrackCombo))
		{
			SelectedBeamCrackCombo = AvailableBeamCrackCombos.FirstOrDefault((string c) => c.Contains("TTTX_TTDH") || c.ToUpper().Contains("SLS2") || c.ToUpper().Contains("DH") || c.ToUpper().Contains("LONG")) ?? AvailableBeamCrackCombos[0];
		}
		if (!AvailableBeamCrackCombos.Contains(SelectedColumnLongTermCombo))
		{
			SelectedColumnLongTermCombo = SelectedBeamCrackCombo;
		}
		if (!AvailableBeamUlsCombos.Contains(SelectedColumnCustomCombo) || LoadCombinationHelper.YhDNqdawkxU(SelectedColumnCustomCombo))
		{
			SelectedColumnCustomCombo = AvailableBeamUlsCombos.FirstOrDefault((string c) => c.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase) && !LoadCombinationHelper.YhDNqdawkxU(c)) ?? AvailableBeamUlsCombos.FirstOrDefault((string c) => !LoadCombinationHelper.YhDNqdawkxU(c)) ?? AvailableBeamUlsCombos[0];
		}
		if (!AvailableBeamUlsCombos.Contains(SelectedSlabUlsCombo))
		{
			SelectedSlabUlsCombo = AvailableBeamUlsCombos.FirstOrDefault((string c) => c == "BAO_ULS") ?? AvailableBeamUlsCombos[0];
		}
		if (!AvailableBeamDeflectionCombos.Contains(SelectedSlabSlsCombo))
		{
			SelectedSlabSlsCombo = AvailableBeamDeflectionCombos.FirstOrDefault() ?? "TTTX_TTTT";
		}
		List<HtRevitLoadCombination> list2 = Engine.RevitCombinations.Where((HtRevitLoadCombination c) => !c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) && !c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) && !c.Name.Equals("BAO_SLS", StringComparison.OrdinalIgnoreCase) && (!string.Equals(c.Type, "Envelope", StringComparison.OrdinalIgnoreCase) || !c.Name.ToUpperInvariant().Contains("SLS")) && !string.Equals(c.Type, "SLS", StringComparison.OrdinalIgnoreCase)).ToList();
		if (list2.Count == 0)
		{
			FemSolverModel? femModel2 = Engine.FemModel;
			if (femModel2 != null && femModel2.Combinations.Count > 0)
			{
				foreach (KeyValuePair<string, HtRevitLoadCombination> combination in Engine.FemModel.Combinations)
				{
					if (!combination.Key.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) && !combination.Key.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) && !combination.Key.Equals("BAO_SLS", StringComparison.OrdinalIgnoreCase) && (!string.Equals(combination.Value.Type, "Envelope", StringComparison.OrdinalIgnoreCase) || !combination.Key.ToUpperInvariant().Contains("SLS")) && !string.Equals(combination.Value.Type, "SLS", StringComparison.OrdinalIgnoreCase))
					{
						list2.Add(new HtRevitLoadCombination
						{
							Name = combination.Key,
							Type = combination.Value.Type
						});
					}
				}
			}
		}
		if (list2.Count == 0)
		{
			foreach (string item8 in list)
			{
				list2.Add(new HtRevitLoadCombination
				{
					Name = item8,
					Type = "ULS",
					FormulaDisplay = item8
				});
			}
		}
		List<HtRevitLoadCombination> list3 = Engine.RevitCombinations.Where((HtRevitLoadCombination c) =>
		{
			if (c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("SLS", StringComparison.OrdinalIgnoreCase) || c.Name.Equals("BAO_SLS", StringComparison.OrdinalIgnoreCase) || string.Equals(c.Type, "SLS", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return string.Equals(c.Type, "Envelope", StringComparison.OrdinalIgnoreCase) && c.Name.ToUpperInvariant().Contains("SLS");
		}).ToList();
		if (list3.Count == 0)
		{
			FemSolverModel? femModel3 = Engine.FemModel;
			if (femModel3 != null && femModel3.Combinations.Count > 0)
			{
				foreach (KeyValuePair<string, HtRevitLoadCombination> combination2 in Engine.FemModel.Combinations)
				{
					if (combination2.Key.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || combination2.Key.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || combination2.Key.StartsWith("SLS", StringComparison.OrdinalIgnoreCase) || combination2.Key.Equals("BAO_SLS", StringComparison.OrdinalIgnoreCase) || string.Equals(combination2.Value.Type, "SLS", StringComparison.OrdinalIgnoreCase) || (string.Equals(combination2.Value.Type, "Envelope", StringComparison.OrdinalIgnoreCase) && combination2.Key.ToUpperInvariant().Contains("SLS")))
					{
						list3.Add(new HtRevitLoadCombination
						{
							Name = combination2.Key,
							Type = "SLS"
						});
					}
				}
			}
		}
		if (list3.Count == 0)
		{
			foreach (string item9 in list.Where((string c) => c.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || c.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || c.StartsWith("SLS", StringComparison.OrdinalIgnoreCase)))
			{
				list3.Add(new HtRevitLoadCombination
				{
					Name = item9,
					Type = "SLS",
					FormulaDisplay = item9
				});
			}
			if (list3.Count == 0)
			{
				foreach (string item10 in list)
				{
					list3.Add(new HtRevitLoadCombination
					{
						Name = item10,
						Type = "SLS",
						FormulaDisplay = item10
					});
				}
			}
		}
		bool bool_ = zErcHcypBIK(BeamDesignCombos, list2, bool_110: false) | zErcHcypBIK(BeamSlsCombos, list3, bool_110: true);
		bool bool_2 = zErcHcypBIK(ColumnDesignCombos, list2, bool_110: false) | zErcHcypBIK(ColumnSlsCombos, list3, bool_110: true);
		bool bool_3 = zErcHcypBIK(SlabDesignCombos, list2, bool_110: false) | zErcHcypBIK(SlabSlsCombos, list3, bool_110: true);
		bool bool_4 = zErcHcypBIK(FoundationDesignCombos, list2, bool_110: false) | zErcHcypBIK(FoundationSlsCombos, list3, bool_110: true);
		bool bool_5 = zErcHcypBIK(FoundationBeamDesignCombos, list2, bool_110: false) | zErcHcypBIK(FoundationBeamSlsCombos, list3, bool_110: true);
		bool bool_6 = zErcHcypBIK(StripSlabDesignCombos, list2, bool_110: false) | zErcHcypBIK(StripSlabSlsCombos, list3, bool_110: true);
		bool bool_7 = zErcHcypBIK(PileCapDesignCombos, list2, bool_110: false) | zErcHcypBIK(PileCapSlsCombos, list3, bool_110: true);
		LoadCombinationHelper.MLiNgVWUq4y("BEAM", BeamDesignCombos, BeamSlsCombos, Engine.RevitCombinations, bool_);
		LoadCombinationHelper.MLiNgVWUq4y("COLUMN_WALL", ColumnDesignCombos, ColumnSlsCombos, Engine.RevitCombinations, bool_2);
		LoadCombinationHelper.MLiNgVWUq4y("SLAB", SlabDesignCombos, SlabSlsCombos, Engine.RevitCombinations, bool_3);
		LoadCombinationHelper.MLiNgVWUq4y("SINGLE_FOOTING", FoundationDesignCombos, FoundationSlsCombos, Engine.RevitCombinations, bool_4);
		LoadCombinationHelper.MLiNgVWUq4y("FOUNDATION_BEAM", FoundationBeamDesignCombos, FoundationBeamSlsCombos, Engine.RevitCombinations, bool_5);
		LoadCombinationHelper.MLiNgVWUq4y("STRIP_FOOTING", StripSlabDesignCombos, StripSlabSlsCombos, Engine.RevitCombinations, bool_6);
		LoadCombinationHelper.MLiNgVWUq4y("PILE_CAP", PileCapDesignCombos, PileCapSlsCombos, Engine.RevitCombinations, bool_7);
		OnPropertyChanged("CurrentCombos");
		OnPropertyChanged("CurrentSelectedComboCount");
		OnPropertyChanged("CurrentTotalComboCount");
		OnPropertyChanged("AvailableCurrentSlsCombos");
		OnPropertyChanged("CurrentSlsShortTermCombo");
		OnPropertyChanged("CurrentSlsLongTermCombo");
		OnPropertyChanged("CurrentSlsShortTermPurpose");
		OnPropertyChanged("CurrentSlsLongTermPurpose");
	}

	public void QKhNYXlNFYa()
	{
		LoadCombinationHelper.L2RNgneymhi(this);
		OnPropertyChanged("CurrentCombos");
		OnPropertyChanged("CurrentSelectedComboCount");
		OnPropertyChanged("CurrentTotalComboCount");
		OnPropertyChanged("AvailableCurrentSlsCombos");
		OnPropertyChanged("CurrentSlsShortTermCombo");
		OnPropertyChanged("CurrentSlsLongTermCombo");
		OnPropertyChanged("CurrentSlsShortTermPurpose");
		OnPropertyChanged("CurrentSlsLongTermPurpose");
		StatusMessage = "Da ap dung bo chon to hop ULS & SLS chuan TCVN cho toan bo 7 nhom cau kien.";
	}

	private void zmGNY0vWJMd()
	{
		ExecuteOpenDesignSettings(null, 0);
	}

	private void PvMNY2WwRrl(string? string_104 = null)
	{
		ExecuteOpenDesignSettings(string_104, 1);
	}

	private void o0jNYf6TTLO(string? string_104 = null)
	{
		ExecuteOpenDesignSettings(string_104, 2);
	}

	private void g29NYIBr4xc()
	{
		try
		{
			if (Engine.SlabRebarConfig == null)
			{
				Engine.SlabRebarConfig = new HtSlabRebarDesignConfig();
			}
			HtSlabRebarConfigWindow htSlabRebarConfigWindow = new HtSlabRebarConfigWindow(Engine.SlabRebarConfig);
			Application current = Application.Current;
			object obj;
			if (current != null)
			{
				obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
				if (obj != null)
				{
					goto IL_004c;
				}
			}
			else
			{
				obj = null;
			}
			obj = Application.Current?.MainWindow;
			goto IL_004c;
			IL_004c:
			Window window = (Window)obj;
			if (window != null)
			{
				htSlabRebarConfigWindow.Owner = window;
			}
			if (htSlabRebarConfigWindow.ShowDialog() == true)
			{
				if (Engine.DesignStrips.Count > 0 && (SlabRebarResults.Count > 0 || RebarDemands.Any((DesignSummaryRow r) => r.ElementType == "SLAB")))
				{
					ogRNdHUVnIw();
				}
				StatusMessage = "Đã cập nhật cấu hình quy cách thép sàn.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi mở cấu hình cốt thép sàn: " + ex.Message;
		}
	}

	private void sFSNYyS2oam()
	{
		try
		{
			TinhDamTCVN.RebarConfigWindow rebarConfigWindow2 = new TinhDamTCVN.RebarConfigWindow();
			Application current = Application.Current;
			object obj;
			if (current != null)
			{
				obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
				if (obj != null)
				{
					goto IL_002f;
				}
			}
			else
			{
				obj = null;
			}
			obj = Application.Current?.MainWindow;
			goto IL_002f;
			IL_002f:
			Window window = (Window)obj;
			if (window != null)
			{
				rebarConfigWindow2.Owner = window;
			}
			rebarConfigWindow2.ShowDialog();
			if (BeamRebarResults.Count > 0 || RebarDemands.Any((DesignSummaryRow r) => r.ElementType == "BEAM"))
			{
				Md9NYt60s7u();
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo cau hinh cot thep dam: " + ex.Message;
		}
	}

	public void tNFNYSIVRNX(List<HtBeam>? beams = null)
	{
		try
		{
			List<HtBeam> list;
			if (beams != null && beams.Count > 0)
			{
				list = beams;
			}
			else if (SelectedBeams.Count > 0)
			{
				list = SelectedBeams.ToList();
			}
			else
			{
				list = ((SelectedBeam == null) ? new List<HtBeam>() : new List<HtBeam> { SelectedBeam });
			}
			object obj;
			if (list.Count != 0)
			{
				if (i08ceCSJyTJ == null || !i08ceCSJyTJ.IsLoaded)
				{
					i08ceCSJyTJ = new BeamManualRebarWindow(this, list);
					Application current = Application.Current;
					if (current != null)
					{
						obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
						if (obj != null)
						{
							goto IL_0066;
						}
					}
					else
					{
						obj = null;
					}
					obj = Application.Current?.MainWindow;
					goto IL_0066;
				}
				i08ceCSJyTJ.FRwcNOCjyA3(list);
				if (i08ceCSJyTJ.WindowState == WindowState.Minimized)
				{
					i08ceCSJyTJ.WindowState = WindowState.Normal;
				}
				i08ceCSJyTJ.Activate();
				return;
			}
			StatusMessage = "Vui long click chon 1 dam hoac quet chon cac doan dam tren mat bang de bo tri thep thu cong.";
			return;
			IL_0066:
			Window window = (Window)obj;
			if (window != null)
			{
				i08ceCSJyTJ.Owner = window;
			}
			i08ceCSJyTJ.Closed += (object? sender, EventArgs e) =>
			{
				i08ceCSJyTJ = null;
			};
			i08ceCSJyTJ.Show();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo cua so bo tri thep dam: " + ex.Message;
		}
	}

	private void ImdNYWotlnj()
	{
		try
		{
			TinhCotTCVN.RebarConfigWindow rebarConfigWindow2 = new TinhCotTCVN.RebarConfigWindow(ColumnConfigContext);
			Application current = Application.Current;
			object obj;
			if (current != null)
			{
				obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
				if (obj != null)
				{
					goto IL_0027;
				}
			}
			else
			{
				obj = null;
			}
			obj = Application.Current?.MainWindow;
			goto IL_0027;
			IL_0027:
			Window window = (Window)obj;
			if (window != null)
			{
				rebarConfigWindow2.Owner = window;
			}
			rebarConfigWindow2.ShowDialog();
			if (ColumnRebarResults.Count > 0 || RebarDemands.Any((DesignSummaryRow r) => r.ElementType == "COLUMN"))
			{
				bV2NYzNihGQ();
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo cau hinh cot thep cot: " + ex.Message;
		}
	}

	private void hKkNY8R2qxd()
	{
		if (!(HlLcmIa7CI4 == "column_rebar"))
		{
			sFSNYyS2oam();
		}
		else
		{
			ImdNYWotlnj();
		}
	}

	public void LCBNY5El4n7(out ConcreteGrade concreteGrade_0, out RebarGrade rebarGrade_0)
	{
		concreteGrade_0 = ConcreteGrade.B25;
		HtMaterialDefinition? selectedBeamMaterial = SelectedBeamMaterial;
		object obj;
		if (selectedBeamMaterial == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedBeamMaterial.Name;
			if (obj != null)
			{
				goto IL_0018;
			}
		}
		obj = "B25";
		goto IL_0018;
		IL_0047:
		object obj2;
		string text = (string)obj2;
		if (text.IndexOf("CB500", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (text.IndexOf("CB300", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				rebarGrade_0 = RebarGrade.CB300V;
			}
			else if (text.IndexOf("CB240", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				rebarGrade_0 = RebarGrade.CB240T;
			}
		}
		else
		{
			rebarGrade_0 = RebarGrade.CB500V;
		}
		return;
		IL_0018:
		string text2 = (string)obj;
		if (text2.IndexOf("B30", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			concreteGrade_0 = ConcreteGrade.B30;
		}
		else if (text2.IndexOf("B35", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (text2.IndexOf("B20", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (text2.IndexOf("B15", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					concreteGrade_0 = ConcreteGrade.B15;
				}
			}
			else
			{
				concreteGrade_0 = ConcreteGrade.B20;
			}
		}
		else
		{
			concreteGrade_0 = ConcreteGrade.B35;
		}
		rebarGrade_0 = RebarGrade.CB400V;
		HtMaterialDefinition? selectedRebarMaterial = SelectedRebarMaterial;
		if (selectedRebarMaterial == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedRebarMaterial.Name;
			if (obj2 != null)
			{
				goto IL_0047;
			}
		}
		obj2 = "CB400V";
		goto IL_0047;
	}

	public void h9bNYu7vebv(out ConcreteGrade concreteGrade_0, out RebarGrade rebarGrade_0)
	{
		concreteGrade_0 = ConcreteGrade.B25;
		HtMaterialDefinition? selectedColumnMaterial = SelectedColumnMaterial;
		object obj;
		if (selectedColumnMaterial != null)
		{
			obj = selectedColumnMaterial.Name;
			if (obj != null)
			{
				goto IL_002f;
			}
		}
		else
		{
			obj = null;
		}
		HtMaterialDefinition? selectedBeamMaterial = SelectedBeamMaterial;
		if (selectedBeamMaterial != null)
		{
			obj = selectedBeamMaterial.Name;
			if (obj != null)
			{
				goto IL_002f;
			}
		}
		else
		{
			obj = null;
		}
		obj = "B25";
		goto IL_002f;
		IL_002f:
		string text = (string)obj;
		if (text.IndexOf("B30", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			concreteGrade_0 = ConcreteGrade.B30;
		}
		else if (text.IndexOf("B35", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (text.IndexOf("B20", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				concreteGrade_0 = ConcreteGrade.B20;
			}
			else if (text.IndexOf("B15", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				concreteGrade_0 = ConcreteGrade.B15;
			}
		}
		else
		{
			concreteGrade_0 = ConcreteGrade.B35;
		}
		rebarGrade_0 = RebarGrade.CB400V;
		HtMaterialDefinition? selectedRebarMaterial = SelectedRebarMaterial;
		object obj2;
		if (selectedRebarMaterial != null)
		{
			obj2 = selectedRebarMaterial.Name;
			if (obj2 != null)
			{
				goto IL_0064;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "CB400V";
		goto IL_0064;
		IL_0064:
		string text2 = (string)obj2;
		if (text2.IndexOf("CB500", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			rebarGrade_0 = RebarGrade.CB500V;
		}
		else if (text2.IndexOf("CB300", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			rebarGrade_0 = RebarGrade.CB300V;
		}
		else if (text2.IndexOf("CB240", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			rebarGrade_0 = RebarGrade.CB240T;
		}
	}

	public void MnxNY1GcOK6()
	{
		y1dhwPJkOZZ("Mo khoa thep dam");
		int num = 0;
		foreach (HtBeam beam in Engine.Beams)
		{
			if (beam.IsManualOverride)
			{
				beam.IsManualOverride = false;
				num++;
			}
		}
		if (FoundationEngine != null)
		{
			foreach (HtTieBeamModel tieBeam in FoundationEngine.TieBeams)
			{
				if (tieBeam.IsManualOverride)
				{
					tieBeam.IsManualOverride = false;
					num++;
				}
			}
			foreach (HtStripFootingModel stripFooting in FoundationEngine.StripFootings)
			{
				if (stripFooting.IsManualOverride)
				{
					stripFooting.IsManualOverride = false;
					num++;
				}
			}
		}
		foreach (BeamDesignRow beamRebarResult in BeamRebarResults)
		{
			beamRebarResult.IsManualOverride = false;
		}
		StatusMessage = $"Da mo khoa {num} dam. Dang tinh toan lai tu dong...";
		Md9NYt60s7u();
	}

	private void BHaNY7T3Nb2(BeamDesignRow beamDesignRow_1, string string_104, string string_105)
	{
		if (beamDesignRow_1 == null || string.IsNullOrWhiteSpace(string_105))
		{
			return;
		}
		beamDesignRow_1.IsManualOverride = true;
		HtBeam htBeam = Engine.Beams.FirstOrDefault((HtBeam x) => (beamDesignRow_1.BeamId > 0 && x.Id == beamDesignRow_1.BeamId) || (x.RevitId > 0 && x.RevitId == beamDesignRow_1.RevitId) || x.Name == beamDesignRow_1.ElementName);
		if (htBeam != null)
		{
			htBeam.IsManualOverride = true;
			switch (string_104)
			{
			case "Right":
				htBeam.RebarTopRight = string_105;
				break;
			case "Stirrup":
				htBeam.RebarStirrup = string_105;
				htBeam.RebarStirrupLeft = string_105;
				htBeam.RebarStirrupMid = string_105;
				htBeam.RebarStirrupRight = string_105;
				break;
			case "Mid":
			{
				htBeam.RebarBottomMid = string_105;
				string rebarBottomRight = (htBeam.RebarBottomLeft = vJHNFK6ERjo(string_105));
				htBeam.RebarBottomRight = rebarBottomRight;
				break;
			}
			case "Left":
			{
				htBeam.RebarTopLeft = string_105;
				string rebarTopMid = vJHNFK6ERjo(string_105);
				if (string.IsNullOrWhiteSpace(htBeam.RebarTopMid))
				{
					htBeam.RebarTopMid = rebarTopMid;
				}
				break;
			}
			}
		}
		if (FoundationEngine != null)
		{
			HtTieBeamModel htTieBeamModel = FoundationEngine.TieBeams.FirstOrDefault((HtTieBeamModel x) => x.Name == beamDesignRow_1.ElementName);
			if (htTieBeamModel != null)
			{
				htTieBeamModel.IsManualOverride = true;
				switch (string_104)
				{
				case "Left":
					htTieBeamModel.RebarTopStart = string_105;
					break;
				case "Right":
					htTieBeamModel.RebarTopEnd = string_105;
					break;
				case "Mid":
					htTieBeamModel.RebarBottomMid = string_105;
					break;
				case "Stirrup":
					htTieBeamModel.RebarStirrup = string_105;
					break;
				}
			}
			HtStripFootingModel htStripFootingModel = FoundationEngine.StripFootings.FirstOrDefault((HtStripFootingModel x) => x.Name == beamDesignRow_1.ElementName);
			if (htStripFootingModel != null)
			{
				htStripFootingModel.IsManualOverride = true;
				switch (string_104)
				{
				case "Left":
					htStripFootingModel.RebarTopLeft = string_105;
					break;
				case "Stirrup":
					htStripFootingModel.RebarStirrup = string_105;
					break;
				case "Right":
					htStripFootingModel.RebarTopRight = string_105;
					break;
				case "Mid":
					htStripFootingModel.RebarBottomMid = string_105;
					break;
				}
			}
		}
		LCBNY5El4n7(out var concreteGrade_, out var rebarGrade_);
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
		BeamStrengthChecker.gf0NK26ET7T(beamDesignRow_1, concrete.Rb, b05F6bjIu0jYBC0XB7u3.Rs, concrete.Rbt);
		DesignSummaryRow hmldOwNhgl5JNO9UZu59 = RebarDemands.FirstOrDefault((DesignSummaryRow d) => d.ElementName == beamDesignRow_1.ElementName && d.Story == beamDesignRow_1.Story);
		if (hmldOwNhgl5JNO9UZu59 != null)
		{
			switch (string_104)
			{
			case "Left":
				hmldOwNhgl5JNO9UZu59.RebarChosenLeft = string_105;
				break;
			case "Stirrup":
				hmldOwNhgl5JNO9UZu59.StirrupAsw = string_105;
				break;
			case "Mid":
				hmldOwNhgl5JNO9UZu59.RebarChosenMid = string_105;
				break;
			case "Right":
				hmldOwNhgl5JNO9UZu59.RebarChosenRight = string_105;
				break;
			}
			hmldOwNhgl5JNO9UZu59.CrackDisplay = beamDesignRow_1.CrackDisplay;
			hmldOwNhgl5JNO9UZu59.DeflectionDisplay = beamDesignRow_1.DeflectionDisplay;
			hmldOwNhgl5JNO9UZu59.Status = beamDesignRow_1.Status;
		}
		OnPropertyChanged("BeamRebarResults");
		OnPropertyChanged("RebarDemands");
		DCkcHtDjxdb?.Invoke();
	}

	private List<S9SBStGIEFA7CmjteGfI> U9nNYOWoNCM(double double_48, double double_49, double double_50, bool bool_110 = true)
	{
		List<S9SBStGIEFA7CmjteGfI> list = new List<S9SBStGIEFA7CmjteGfI>();
		double num = Math.Max(100.0, double_48);
		double num2 = Math.Max(100.0, double_49);
		double num3 = ((double_50 <= 0.0) ? 30.0 : double_50);
		int[] array = ColumnConfigContext.RQIN6NlOotF();
		double num4 = ((ColumnConfigContext.MinSteelRatio <= 0.0) ? 0.4 : ColumnConfigContext.MinSteelRatio);
		double num5 = ((ColumnConfigContext.MaxSteelRatio <= 0.0) ? 4.0 : ColumnConfigContext.MaxSteelRatio);
		int val = ColumnConfigContext.GE9N6cGHGGE(num);
		int val2 = ColumnConfigContext.GE9N6cGHGGE(num2);
		double ck1Gy9V1rW3 = ((num2 <= 1E-06) ? 1.0 : (num / num2));
		int[] array2 = array;
		foreach (int num6 in array2)
		{
			int val3 = Math.Max(2, (int)((num - 2.0 * num3) / ((double)num6 + 50.0)) + 1);
			int val4 = Math.Max(2, (int)((num2 - 2.0 * num3) / ((double)num6 + 50.0)) + 1);
			val3 = Math.Min(10, Math.Min(val3, val));
			val4 = Math.Min(10, Math.Min(val4, val2));
			for (int j = 2; j <= val3; j++)
			{
				for (int k = 2; k <= val4; k++)
				{
					int num7 = 2 * (j + k) - 4;
					double num8 = (double)num7 * (Math.PI * (double)num6 * (double)num6 / 400.0);
					double num9 = num8 * 100.0 / (num * num2) * 100.0;
					if (!bool_110 || (!(num9 < num4) && !(num9 > num5)))
					{
						list.Add(new S9SBStGIEFA7CmjteGfI
						{
							Diameter = num6,
							Nx = j,
							Ny = k,
							TotalBars = num7,
							AstCm2 = num8,
							RatioMu = num9,
							OptionLabel = $"{num7}d{num6} ({j}x{k})"
						});
					}
				}
			}
		}
		return (from c in list
			orderby Math.Round(c.AstCm2, 4), c.TotalBars, c.Diameter, Math.Abs((double)c.Nx / (double)c.Ny - ck1Gy9V1rW3)
			select c).ToList();
	}

	private List<string> u7rNYqIsihO(double double_48, double double_49, double double_50, string string_104)
	{
		List<S9SBStGIEFA7CmjteGfI> list = U9nNYOWoNCM(double_48, double_49, double_50);
		if (list.Count == 0)
		{
			list = U9nNYOWoNCM(double_48, double_49, double_50, bool_110: false);
		}
		List<string> list2 = list.Select((S9SBStGIEFA7CmjteGfI c) => c.OptionLabel).ToList();
		if (!string.IsNullOrWhiteSpace(string_104) && !list2.Any((string o) => string.Equals(o, string_104, StringComparison.OrdinalIgnoreCase)))
		{
			list2.Insert(0, string_104);
		}
		return list2;
	}

	private static bool NCbNYg1SRWJ(string string_104, double double_48, double double_49, out int int_17, out int int_18, out int int_19)
	{
		int_17 = 0;
		int_18 = 2;
		int_19 = 2;
		if (string.IsNullOrWhiteSpace(string_104))
		{
			return false;
		}
		Match match = Regex.Match(string_104, "\\(\\s*(\\d+)\\s*[xX\\*]\\s*(\\d+)\\s*\\)");
		bool flag = match.Success && int.TryParse(match.Groups[1].Value, out int_18) && int.TryParse(match.Groups[2].Value, out int_19) && int_18 >= 2 && int_19 >= 2;
		Match match2 = Regex.Match(string_104, "(\\d+)\\s*[dD\\u00F8\\u00D8\\u03A6\\u03C6]\\s*(\\d+)");
		if (!match2.Success)
		{
			return false;
		}
		if (!int.TryParse(match2.Groups[1].Value, out var result) || !int.TryParse(match2.Groups[2].Value, out int_17) || result < 4 || int_17 < 10)
		{
			return false;
		}
		if (!flag)
		{
			int num = Math.Max(4, (result + 4) / 2);
			double num2 = ((double_49 <= 1E-06) ? 1.0 : (double_48 / double_49));
			int num3 = 2;
			int num4 = Math.Max(2, num - 2);
			double num5 = double.MaxValue;
			for (int i = 2; i <= num - 2; i++)
			{
				int num6 = num - i;
				double num7 = Math.Abs((double)i / (double)num6 - num2);
				if (!(num7 >= num5))
				{
					num5 = num7;
					num3 = i;
					num4 = num6;
				}
			}
			int_18 = num3;
			int_19 = num4;
		}
		return true;
	}

	private bool W8WNYa8R1qB(RectColumnSection rectColumnSection_0, List<ColumnComboForce> list_4, out int int_17, out int int_18, out int int_19, out double double_48, bool bool_110 = false)
	{
		double double_49 = ((ColumnConfigContext.FsThreshold <= 0.0) ? 1.0 : ColumnConfigContext.FsThreshold);
		return yHoNYKHy5Gs(rectColumnSection_0, list_4, double_49, null, null, bool_110, out int_17, out int_18, out int_19, out double_48);
	}

	private bool yHoNYKHy5Gs(RectColumnSection rectColumnSection_0, List<ColumnComboForce> list_4, double double_48, int? nullable_2, int? nullable_3, bool bool_110, out int int_17, out int int_18, out int int_19, out double double_49)
	{
		int_17 = 0;
		int_18 = 0;
		int_19 = 0;
		double_49 = 0.0;
		if (list_4 == null || list_4.Count == 0)
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		double num4 = -1.0;
		double barDiameter = rectColumnSection_0.BarDiameter;
		int nx = rectColumnSection_0.Nx;
		int ny = rectColumnSection_0.Ny;
		foreach (S9SBStGIEFA7CmjteGfI item in U9nNYOWoNCM(rectColumnSection_0.Cx, rectColumnSection_0.Cy, rectColumnSection_0.Cover, !bool_110))
		{
			if ((nullable_2.HasValue && item.TotalBars > nullable_2.Value) || (nullable_3.HasValue && item.Diameter > nullable_3.Value))
			{
				continue;
			}
			rectColumnSection_0.BarDiameter = item.Diameter;
			rectColumnSection_0.Nx = item.Nx;
			rectColumnSection_0.Ny = item.Ny;
			List<InteractionCurvePoint> list_5 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection_0, bool_0: true);
			List<InteractionCurvePoint> list_6 = ColumnCapacityCalculator.wG6mjfblYxh(rectColumnSection_0, bool_0: false);
			bool flag = true;
			double num5 = double.MaxValue;
			foreach (ColumnComboForce item2 in list_4)
			{
				ColumnCheckResult columnCheckResult = ColumnCapacityCalculator.d5umj5y594B(rectColumnSection_0, item2, list_5, list_6);
				if (!(columnCheckResult.FS >= num5))
				{
					num5 = columnCheckResult.FS;
				}
				if (!columnCheckResult.IsPass || columnCheckResult.FS < double_48)
				{
					flag = false;
				}
			}
			if (!flag)
			{
				if (num5 > num4)
				{
					num4 = num5;
					num = item.Diameter;
					num2 = item.Nx;
					num3 = item.Ny;
				}
				continue;
			}
			int_17 = item.Diameter;
			int_18 = item.Nx;
			int_19 = item.Ny;
			double_49 = num5;
			rectColumnSection_0.BarDiameter = barDiameter;
			rectColumnSection_0.Nx = nx;
			rectColumnSection_0.Ny = ny;
			return true;
		}
		if (num4 > 0.0)
		{
			int_17 = num;
			int_18 = num2;
			int_19 = num3;
			double_49 = num4;
		}
		rectColumnSection_0.BarDiameter = barDiameter;
		rectColumnSection_0.Nx = nx;
		rectColumnSection_0.Ny = ny;
		return false;
	}

	private void oOqNYEUXGrj(RectColumnSection rectColumnSection_0, List<ColumnComboForce> list_4, out double double_48, out bool bool_110, int? nullable_2 = null, int? nullable_3 = null)
	{
		double double_49 = ((ColumnConfigContext.FsThreshold <= 0.0) ? 1.0 : ColumnConfigContext.FsThreshold);
		if ((!nullable_2.HasValue && !nullable_3.HasValue) || !yHoNYKHy5Gs(rectColumnSection_0, list_4, double_49, nullable_2, nullable_3, bool_110: false, out var int_, out var int_2, out var int_3, out var double_50))
		{
			if (!yHoNYKHy5Gs(rectColumnSection_0, list_4, double_49, null, null, bool_110: false, out var int_4, out var int_5, out var int_6, out double_48))
			{
				bool_110 = false;
				if (int_4 <= 0 || int_5 <= 0 || int_6 <= 0)
				{
					int[] array = ColumnConfigContext.RQIN6NlOotF();
					int num = ((array.Length == 0) ? 25 : array.Max());
					int val = Math.Min(ColumnConfigContext.GE9N6cGHGGE(rectColumnSection_0.Cx), 2);
					int val2 = Math.Min(ColumnConfigContext.GE9N6cGHGGE(rectColumnSection_0.Cy), 2);
					rectColumnSection_0.BarDiameter = num;
					rectColumnSection_0.Nx = Math.Max(2, val);
					rectColumnSection_0.Ny = Math.Max(2, val2);
					double_48 = 0.0;
				}
				else
				{
					rectColumnSection_0.BarDiameter = int_4;
					rectColumnSection_0.Nx = int_5;
					rectColumnSection_0.Ny = int_6;
				}
			}
			else
			{
				rectColumnSection_0.BarDiameter = int_4;
				rectColumnSection_0.Nx = int_5;
				rectColumnSection_0.Ny = int_6;
				bool_110 = true;
			}
		}
		else
		{
			rectColumnSection_0.BarDiameter = int_;
			rectColumnSection_0.Nx = int_2;
			rectColumnSection_0.Ny = int_3;
			double_48 = double_50;
			bool_110 = true;
		}
	}

	private static double O6CNY48BJ46(double double_48, double double_49, double double_50, double double_51, double double_52, double double_53)
	{
		double num = double_52 - double_50;
		double num2 = double_53 - double_51;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-10)
		{
			double val = ((double_48 - double_50) * num + (double_49 - double_51) * num2) / num3;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num4 = double_50 + val * num;
			double num5 = double_51 + val * num2;
			return Math.Sqrt((double_48 - num4) * (double_48 - num4) + (double_49 - num5) * (double_49 - num5));
		}
		return Math.Sqrt((double_48 - double_50) * (double_48 - double_50) + (double_49 - double_51) * (double_49 - double_51));
	}

	private static bool HFFNYoyvPeb(double double_48, double double_49, HtSlab htSlab_1, double double_50)
	{
		if (htSlab_1 == null)
		{
			return false;
		}
		if (htSlab_1.Boundary != null && htSlab_1.Boundary.Count >= 3)
		{
			double num = htSlab_1.Boundary.Min((HtVec p) => p.X) - double_50;
			double num2 = htSlab_1.Boundary.Max((HtVec p) => p.X) + double_50;
			double num3 = htSlab_1.Boundary.Min((HtVec p) => p.Y) - double_50;
			double num4 = htSlab_1.Boundary.Max((HtVec p) => p.Y) + double_50;
			if (double_48 < num || !(double_48 <= num2) || double_49 < num3 || !(double_49 <= num4))
			{
				return false;
			}
			bool flag = false;
			int num5 = 0;
			int index = htSlab_1.Boundary.Count - 1;
			while (true)
			{
				if (num5 < htSlab_1.Boundary.Count)
				{
					HtVec htVec = htSlab_1.Boundary[num5];
					HtVec htVec2 = htSlab_1.Boundary[index];
					if (htVec.Y > double_49 != htVec2.Y > double_49 && double_48 < (htVec2.X - htVec.X) * (double_49 - htVec.Y) / (htVec2.Y - htVec.Y + 1E-12) + htVec.X)
					{
						flag = !flag;
					}
					if (!(O6CNY48BJ46(double_48, double_49, htVec2.X, htVec2.Y, htVec.X, htVec.Y) <= double_50))
					{
						index = num5++;
						continue;
					}
					break;
				}
				return flag;
			}
			return true;
		}
		double num6 = Math.Min(htSlab_1.X1, htSlab_1.X2) - double_50;
		double num7 = Math.Max(htSlab_1.X1, htSlab_1.X2) + double_50;
		double num8 = Math.Min(htSlab_1.Y1, htSlab_1.Y2) - double_50;
		double num9 = Math.Max(htSlab_1.Y1, htSlab_1.Y2) + double_50;
		if (double_48 < num6 || !(double_48 <= num7) || !(double_49 >= num8))
		{
			return false;
		}
		return double_49 <= num9;
	}

	private int GerNYkP1i7f(double double_48, double double_49, double double_50)
	{
		double num = (double_48 % 180.0 + 180.0) % 180.0;
		if (!(Math.Abs(num - 180.0) >= 0.5) || num < 0.5)
		{
			num = 0.0;
		}
		if (Math.Abs(double_49 - double_50) <= 5.0)
		{
			num = (num % 90.0 + 90.0) % 90.0;
			if (Math.Abs(num - 90.0) < 0.5 || num < 0.5)
			{
				num = 0.0;
			}
		}
		return (int)Math.Round(num, 0);
	}

	private bool barNYAid0ke(List<HtColumn> list_4, List<HtColumn> list_5, List<HtBeam> list_6, List<HtSlab> list_7, double double_48, double double_49)
	{
		if (list_4 == null || list_4.Count == 0)
		{
			return false;
		}
		HtColumn nYVGyT1KpYB = list_4[0];
		double JKqGyJmqHCs = Math.Min(nYVGyT1KpYB.NBot?.Z ?? 0.0, nYVGyT1KpYB.NTop?.Z ?? 0.0);
		if (JKqGyJmqHCs > double_49 + 0.15)
		{
			double jXlGyZnJ7hv = nYVGyT1KpYB.NBot?.X ?? nYVGyT1KpYB.NTop?.X ?? 0.0;
			double PuZGyPyIK8m = nYVGyT1KpYB.NBot?.Y ?? nYVGyT1KpYB.NTop?.Y ?? 0.0;
			if (!list_5.Any((HtColumn other) =>
			{
				if (other == nYVGyT1KpYB || list_4.Contains(other))
				{
					return false;
				}
				double num = other.NTop?.X ?? other.NBot?.X ?? 0.0;
				double num2 = other.NTop?.Y ?? other.NBot?.Y ?? 0.0;
				double num3 = Math.Max(other.NBot?.Z ?? 0.0, other.NTop?.Z ?? 0.0);
				return Math.Sqrt((jXlGyZnJ7hv - num) * (jXlGyZnJ7hv - num) + (PuZGyPyIK8m - num2) * (PuZGyPyIK8m - num2)) <= double_48 + 0.05 && Math.Abs(num3 - JKqGyJmqHCs) <= 0.35;
			}))
			{
				double vxCGyDuhmJJ = Math.Max(0.45, Math.Max(nYVGyT1KpYB.Width, nYVGyT1KpYB.Height) * 0.6 + 0.25);
				if (!list_6.Any((HtBeam b) =>
				{
					if (b.N1 == null || b.N2 == null)
					{
						return false;
					}
					return (Math.Abs(0.5 * (b.N1.Z + b.N2.Z) - JKqGyJmqHCs) <= 0.35 || b.Story == nYVGyT1KpYB.Story - 1 || b.Story == nYVGyT1KpYB.Story) && O6CNY48BJ46(jXlGyZnJ7hv, PuZGyPyIK8m, b.N1.X, b.N1.Y, b.N2.X, b.N2.Y) <= vxCGyDuhmJJ;
				}))
				{
					if (list_7.Any((HtSlab s) => (Math.Abs((Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == s.Story)?.Elevation ?? JKqGyJmqHCs) - JKqGyJmqHCs) <= 0.35 || s.Story == nYVGyT1KpYB.Story - 1 || s.Story == nYVGyT1KpYB.Story) && HFFNYoyvPeb(jXlGyZnJ7hv, PuZGyPyIK8m, s, 0.3)))
					{
						return true;
					}
					return JKqGyJmqHCs > double_49 + 0.35;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private string skaNYF3EsGe(List<HtColumn> list_4, bool bool_110, List<HtBeam> list_5)
	{
		if (!bool_110)
		{
			if (list_4 == null || list_4.Count == 0)
			{
				return "Cột giữa";
			}
			if (list_5 == null || list_5.Count == 0)
			{
				return "Cột giữa";
			}
			bool NFDGyB3xKUs = false;
			bool UDcGyGTKxrq = false;
			bool SdUGyhGaSt8 = false;
			bool gckGyw04VEU = false;
			foreach (HtColumn item in list_4)
			{
				double num = item.NTop?.X ?? item.NBot?.X ?? 0.0;
				double num2 = item.NTop?.Y ?? item.NBot?.Y ?? 0.0;
				double num3 = Math.Max(item.NBot?.Z ?? 0.0, item.NTop?.Z ?? 0.0);
				double num4 = item.RotationDeg * Math.PI / 180.0;
				double aWZGyQFsucB = Math.Cos(0.0 - num4);
				double ossGy64bcOP = Math.Sin(0.0 - num4);
				double num5 = Math.Max(0.4, Math.Max(item.Width, item.Height) * 0.65 + 0.15);
				foreach (HtBeam item2 in list_5)
				{
					if (item2.N1 == null || item2.N2 == null)
					{
						continue;
					}
					double num6 = 0.5 * (item2.N1.Z + item2.N2.Z);
					if ((item2.Story != item.Story && Math.Abs(num6 - num3) > 0.35) || O6CNY48BJ46(num, num2, item2.N1.X, item2.N1.Y, item2.N2.X, item2.N2.Y) > num5)
					{
						continue;
					}
					double num7 = Math.Sqrt((num - item2.N1.X) * (num - item2.N1.X) + (num2 - item2.N1.Y) * (num2 - item2.N1.Y));
					double num8 = Math.Sqrt((num - item2.N2.X) * (num - item2.N2.X) + (num2 - item2.N2.Y) * (num2 - item2.N2.Y));
					if (num7 > num5 || !(num8 > num5))
					{
						if (num8 > num5 || !(num7 > num5))
						{
							if (num7 > num5 && num8 > num5)
							{
								fdccH3jvD8L(item2.N2.X - item2.N1.X, item2.N2.Y - item2.N1.Y);
								fdccH3jvD8L(item2.N1.X - item2.N2.X, item2.N1.Y - item2.N2.Y);
							}
						}
						else
						{
							fdccH3jvD8L(item2.N1.X - item2.N2.X, item2.N1.Y - item2.N2.Y);
						}
					}
					else
					{
						fdccH3jvD8L(item2.N2.X - item2.N1.X, item2.N2.Y - item2.N1.Y);
					}
				}
				void fdccH3jvD8L(double double_48, double double_49)
				{
					double num10 = Math.Sqrt(double_48 * double_48 + double_49 * double_49);
					if (num10 >= 0.05)
					{
						double num11 = double_48 / num10;
						double num12 = double_49 / num10;
						double num13 = num11 * aWZGyQFsucB - num12 * ossGy64bcOP;
						double num14 = num11 * ossGy64bcOP + num12 * aWZGyQFsucB;
						if (Math.Abs(num13) < Math.Abs(num14))
						{
							if (num14 < 0.0)
							{
								gckGyw04VEU = true;
							}
							else
							{
								SdUGyhGaSt8 = true;
							}
						}
						else if (!(num13 < 0.0))
						{
							NFDGyB3xKUs = true;
						}
						else
						{
							UDcGyGTKxrq = true;
						}
					}
				}
			}
			int num9 = (NFDGyB3xKUs ? 1 : 0) + (UDcGyGTKxrq ? 1 : 0) + (SdUGyhGaSt8 ? 1 : 0) + (gckGyw04VEU ? 1 : 0);
			if (num9 != 4)
			{
				if (num9 != 3)
				{
					if (num9 != 2 || (!(NFDGyB3xKUs & UDcGyGTKxrq) && !(SdUGyhGaSt8 & gckGyw04VEU)))
					{
						return "Cột góc";
					}
					return "Cột biên";
				}
				return "Cột biên";
			}
			return "Cột giữa";
		}
		return "Cột cấy";
	}

	private void zoMNYY5jEf2()
	{
		SelectedColumnRebarResult = null;
		ColumnRebarResults.Clear();
		if (RsocCgxFrgp.Count == 0)
		{
			OnPropertyChanged("ColumnRebarResults");
			return;
		}
		if (IsColumnShowBothStations)
		{
			foreach (ColumnDesignRow item in RsocCgxFrgp)
			{
				ColumnRebarResults.Add(item);
			}
		}
		else
		{
			Dictionary<string, ColumnDesignRow> dictionary = new Dictionary<string, ColumnDesignRow>(StringComparer.Ordinal);
			List<string> list = new List<string>();
			foreach (ColumnDesignRow item2 in RsocCgxFrgp)
			{
				string text = ((item2.ColumnId <= 0) ? $"N_{item2.ElementName}_S{item2.Story}" : $"ID_{item2.ColumnId}_S{item2.Story}");
				if (!dictionary.TryGetValue(text, out var value))
				{
					dictionary[text] = item2;
					list.Add(text);
					continue;
				}
				bool flag;
				if (!(flag = item2.SafetyFactorFS < value.SafetyFactorFS - 1E-06) && Math.Abs(item2.SafetyFactorFS - value.SafetyFactorFS) <= 1E-06)
				{
					double num = Math.Max(Math.Abs(item2.MomentMx), Math.Abs(item2.MomentMy));
					double num2 = Math.Max(Math.Abs(value.MomentMx), Math.Abs(value.MomentMy));
					if (!(num <= num2))
					{
						flag = true;
					}
				}
				if (flag)
				{
					dictionary[text] = item2;
				}
			}
			foreach (string item3 in list)
			{
				ColumnRebarResults.Add(dictionary[item3]);
			}
		}
		vR1NY6jf9sT();
		OnPropertyChanged("ColumnRebarResults");
	}

	private void HHgNYdKem7M(ColumnDesignRow columnDesignRow_1, string string_104)
	{
		if (xcxcCKdX2ba || columnDesignRow_1 == null || string.IsNullOrWhiteSpace(string_104))
		{
			return;
		}
		xcxcCKdX2ba = true;
		try
		{
			double double_ = ((columnDesignRow_1.WidthMm <= 0.0) ? 300.0 : columnDesignRow_1.WidthMm);
			double double_2 = ((columnDesignRow_1.DepthMm <= 0.0) ? 300.0 : columnDesignRow_1.DepthMm);
			if (!NCbNYg1SRWJ(string_104, double_, double_2, out var int_, out var int_2, out var int_3))
			{
				return;
			}
			h9bNYu7vebv(out var concreteGrade_, out var rebarGrade_);
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
			double rb = concrete.Rb;
			double rs = b05F6bjIu0jYBC0XB7u3.Rs;
			double rbt = concrete.Rbt;
			double num;
			if (ColumnConfigContext.Cover <= 0.0)
			{
				num = ((!(UnifiedCoverConfig.ColumnCover <= 0.0)) ? UnifiedCoverConfig.ColumnCover : 30.0);
			}
			else
			{
				num = ColumnConfigContext.Cover;
			}
			double num2 = ((ColumnConfigContext.FsThreshold <= 0.0) ? 1.0 : ColumnConfigContext.FsThreshold);
			double num3 = ((ColumnConfigContext.MaxSteelRatio <= 0.0) ? 4.0 : ColumnConfigContext.MaxSteelRatio);
			List<HtColumn> list = Engine.Columns.Where((HtColumn c) =>
			{
				if ((!string.IsNullOrEmpty(columnDesignRow_1.GroupName) && string.Equals(c.GroupName, columnDesignRow_1.GroupName, StringComparison.OrdinalIgnoreCase) && c.Story == columnDesignRow_1.Story) || (columnDesignRow_1.ColumnId > 0 && c.Id == columnDesignRow_1.ColumnId))
				{
					return true;
				}
				return columnDesignRow_1.ColumnId <= 0 && string.Equals(c.Name, columnDesignRow_1.ElementName, StringComparison.OrdinalIgnoreCase) && c.Story == columnDesignRow_1.Story;
			}).ToList();
			List<HtRevitLoadCombination> list2 = null;
			string string_105 = ((!string.IsNullOrEmpty(SelectedColumnLongTermCombo)) ? SelectedColumnLongTermCombo : SelectedBeamCrackCombo);
			int num4 = 2 * (int_2 + int_3) - 4;
			string text = $"{num4}d{int_}";
			string text2 = $"{int_2}x{int_3}";
			string text3 = text + " (" + text2 + ")";
			foreach (HtColumn mQUGyfrJ2n3 in list)
			{
				double num5 = Math.Max(150.0, mQUGyfrJ2n3.Width * 1000.0);
				double num6 = Math.Max(150.0, mQUGyfrJ2n3.Height * 1000.0);
				double columnHeight = Math.Max(1000.0, mQUGyfrJ2n3.L * 1000.0);
				mQUGyfrJ2n3.RebarDiameter = int_;
				mQUGyfrJ2n3.RebarNx = int_2;
				mQUGyfrJ2n3.RebarNy = int_3;
				mQUGyfrJ2n3.IsManualOverride = true;
				double num7 = (double)num4 * (Math.PI * (double)int_ * (double)int_ / 400.0);
				double num8 = num7 * 100.0 / (num5 * num6) * 100.0;
				bool flag = num8 <= num3;
				if (!KikcCaBGrhW.TryGetValue(mQUGyfrJ2n3.Id, out var value) || value == null || value.Count == 0)
				{
					if (list2 == null)
					{
						list2 = new List<HtRevitLoadCombination>();
						foreach (LoadComboItem item in ColumnDesignCombos.Where((LoadComboItem c) => c.IsSelected))
						{
							if (!LoadCombinationHelper.YhDNqdawkxU(item.Name) && !string.Equals(item.Type, "Envelope", StringComparison.OrdinalIgnoreCase))
							{
								list2.Add(new HtRevitLoadCombination
								{
									Name = item.Name,
									Type = (item.Type ?? "Linear")
								});
							}
						}
					}
					value = mQlNdk2tBYB(mQUGyfrJ2n3, list2, string_105);
					KikcCaBGrhW[mQUGyfrJ2n3.Id] = value;
				}
				RectColumnSection lH0bRJmNir0TehZsfJSF_ = new RectColumnSection
				{
					Cx = num5,
					Cy = num6,
					Cover = num,
					ColumnHeight = columnHeight,
					ConcreteGrade = concreteGrade_,
					RebarGrade = rebarGrade_,
					PsiX = 0.8,
					PsiY = 0.8,
					GammaB = ColumnGammaB,
					BarDiameter = int_,
					Nx = int_2,
					Ny = int_3
				};
				List<InteractionCurvePoint> list_ = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: true);
				List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: false);
				List<ColumnComboForce> list3 = value.Where((ColumnComboForce c) => !(c.Station <= 0.01) || c.Combo.IndexOf("(Top", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
				List<ColumnComboForce> list4 = value.Where((ColumnComboForce c) => !(c.Station > 0.01) || c.Combo.IndexOf("(Bot", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
				if (list3.Count == 0)
				{
					list3 = value;
				}
				if (list4.Count == 0)
				{
					list4 = value;
				}
				ColumnComboForce columnComboForce = null;
				double num9 = double.MaxValue;
				foreach (ColumnComboForce item2 in list3)
				{
					ColumnCheckResult columnCheckResult = ColumnCapacityCalculator.d5umj5y594B(lH0bRJmNir0TehZsfJSF_, item2, list_, list_2);
					if (columnCheckResult.FS < num9)
					{
						num9 = columnCheckResult.FS;
						columnComboForce = item2;
					}
				}
				ColumnComboForce columnComboForce2 = null;
				double num10 = double.MaxValue;
				foreach (ColumnComboForce item3 in list4)
				{
					ColumnCheckResult columnCheckResult2 = ColumnCapacityCalculator.d5umj5y594B(lH0bRJmNir0TehZsfJSF_, item3, list_, list_2);
					if (columnCheckResult2.FS < num10)
					{
						num10 = columnCheckResult2.FS;
						columnComboForce2 = item3;
					}
				}
				if (num9 == double.MaxValue)
				{
					num9 = 1.0;
				}
				if (num10 == double.MaxValue)
				{
					num10 = 1.0;
				}
				num9 = Math.Round(num9, 2);
				num10 = Math.Round(num10, 2);
				double num11 = Math.Min(num9, num10);
				mQUGyfrJ2n3.SafetyFactor = num11;
				mQUGyfrJ2n3.AsRequiredCm2 = num7;
				mQUGyfrJ2n3.IsDesigned = true;
				foreach (ColumnDesignRow item4 in RsocCgxFrgp.Where((ColumnDesignRow r) =>
				{
					if (r.ColumnId == mQUGyfrJ2n3.Id)
					{
						return true;
					}
					return r.ColumnId <= 0 && string.Equals(r.ElementName, mQUGyfrJ2n3.Name, StringComparison.OrdinalIgnoreCase) && r.Story == mQUGyfrJ2n3.Story;
				}).ToList())
				{
					bool flag2 = string.Equals(item4.StationName, "Top", StringComparison.OrdinalIgnoreCase);
					ColumnComboForce columnComboForce3 = (flag2 ? columnComboForce : columnComboForce2);
					double num12 = (flag2 ? num9 : num10);
					bool flag3 = (num12 >= num2) & flag;
					item4.RebarChosenCol = text;
					item4.PatternNxNy = text2;
					item4.BarDiameter = int_;
					item4.TotalSteelArea = Math.Round(num7, 2);
					item4.RatioMu = $"{num8:F2}%";
					item4.SafetyFactorFS = num12;
					item4.IsManualOverride = true;
					item4.AvailableRebarOptions = u7rNYqIsihO(num5, num6, num, text3);
					item4.LO3NQ2KfCZS(text3);
					if (columnComboForce3 != null)
					{
						item4.GoverningCombo = columnComboForce3.Combo;
						item4.AxialN = Math.Round(0.0 - columnComboForce3.P_kN, 1);
						item4.MomentMx = Math.Round(Math.Abs(columnComboForce3.M22_kNm), 1);
						item4.MomentMy = Math.Round(Math.Abs(columnComboForce3.M33_kNm), 1);
						item4.ShearVx = Math.Round(Math.Abs(columnComboForce3.V2_kN), 1);
						item4.ShearVy = Math.Round(Math.Abs(columnComboForce3.V3_kN), 1);
						item4.Vmax = Math.Round(Math.Max(Math.Abs(columnComboForce3.V2_kN), Math.Abs(columnComboForce3.V3_kN)), 1);
					}
					item4.Status = ((!flag3) ? "TĂNG TIẾT DIỆN" : "PASS");
					ColumnDesignRow columnDesignRow2 = item4;
					string note;
					if (flag3)
					{
						note = "Đạt khả năng chịu lực (Khóa tay)";
					}
					else
					{
						note = (flag ? $"FS={num12:F2} < {num2:F2}. Cần tăng kích thước cột." : $"Hàm lượng μ={num8:F2}% > {num3:F1}%. Cần tăng kích thước cột.");
					}
					columnDesignRow2.Note = note;
					ColumnCheckReportBuilder.M4kNK5HU9dm(item4, null, rb, rs, rbt);
					item4.SafetyFactorFS = num12;
					item4.Status = ((!flag3) ? "TĂNG TIẾT DIỆN" : "PASS");
				}
				ColumnComboForce columnComboForce4 = ((num9 > num10) ? columnComboForce2 : columnComboForce);
				bool flag4 = (num11 >= num2) & flag;
				DesignSummaryRow hmldOwNhgl5JNO9UZu59 = RebarDemands.FirstOrDefault((DesignSummaryRow r) => r.ElementType == "COLUMN" && r.ElementName == mQUGyfrJ2n3.Name && r.Story == mQUGyfrJ2n3.Story);
				if (hmldOwNhgl5JNO9UZu59 != null)
				{
					hmldOwNhgl5JNO9UZu59.RebarChosenCol = text;
					hmldOwNhgl5JNO9UZu59.TotalSteelArea = Math.Round(num7, 2);
					hmldOwNhgl5JNO9UZu59.RatioMu = $"{num8:F2}%";
					hmldOwNhgl5JNO9UZu59.SafetyFactorFS = num11;
					if (columnComboForce4 != null)
					{
						hmldOwNhgl5JNO9UZu59.AxialN = Math.Round(0.0 - columnComboForce4.P_kN, 1);
						hmldOwNhgl5JNO9UZu59.MomentM3 = Math.Abs(columnComboForce4.M33_kNm);
						hmldOwNhgl5JNO9UZu59.MomentM2 = Math.Abs(columnComboForce4.M22_kNm);
						hmldOwNhgl5JNO9UZu59.GoverningCombo = $"{columnComboForce4.Combo} (FS={num11:F2})";
					}
					hmldOwNhgl5JNO9UZu59.Status = (flag4 ? "PASS" : "TĂNG TIẾT DIỆN");
				}
			}
			StatusMessage = $"Da cap nhat thu cong {text3} cho {list.Count} cot thuoc {columnDesignRow_1.GroupName} - T{columnDesignRow_1.Story}.";
			OnPropertyChanged("ColumnRebarResults");
			OnPropertyChanged("RebarDemands");
			vR1NY6jf9sT();
			DCkcHtDjxdb?.Invoke();
		}
		finally
		{
			xcxcCKdX2ba = false;
		}
	}

	public void NTBNYpWn6SB()
	{
		int num = 0;
		foreach (HtColumn column in Engine.Columns)
		{
			if (column.IsManualOverride)
			{
				column.IsManualOverride = false;
				num++;
			}
		}
		foreach (ColumnDesignRow item in RsocCgxFrgp)
		{
			item.IsManualOverride = false;
		}
		foreach (ColumnDesignRow columnRebarResult in ColumnRebarResults)
		{
			columnRebarResult.IsManualOverride = false;
		}
		StatusMessage = $"Da mo khoa {num} cot. Dang tinh toan toi uu lai cot thep...";
		bV2NYzNihGQ();
	}

	public void Md9NYt60s7u(bool bool_110 = true)
	{
		if (!HasValidResults && Engine.CaseResultsCache.Count > 0)
		{
			HasValidResults = true;
		}
		List<HtBeam> list = Engine.Beams.Where((HtBeam htBeam) =>
		{
			if (htBeam.IsNullSection || htBeam.Story <= 0 || htBeam.Id >= 5000)
			{
				return false;
			}
			return string.IsNullOrEmpty(htBeam.BeamType) || htBeam.BeamType.IndexOf("MONG", StringComparison.OrdinalIgnoreCase) < 0;
		}).ToList();
		if (!HasValidResults || list.Count == 0)
		{
			StatusMessage = "Chua co ket qua FEM hop le hoac khong co dam khung de tinh toan thep.";
			return;
		}
		if (bool_110)
		{
			CalculationTitle = "THIẾT KẾ CỐT THÉP DẦM (TCVN 5574:2018)";
			IsCalculatingRebar = true;
			CalculationProgressPercent = 0.0;
			CalculationStatusText = "Đang chuẩn bị dữ liệu nội lực Dầm...";
			oi7NF5eHLAc();
		}
		try
		{
			EYNNd4axmhA(bool_110: true);
			LCBNY5El4n7(out var concreteGrade_, out var rebarGrade_);
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
			double rb = concrete.Rb;
			double rs = b05F6bjIu0jYBC0XB7u3.Rs;
			double rbt = concrete.Rbt;
			BeamRebarConfig beamRebarConfig2 = new BeamRebarConfigViewModel().Config ?? BeamRebarConfigViewModel.M3cjSs89Ujv();
			if (beamRebarConfig2.AvailableLongRebars == null || beamRebarConfig2.AvailableLongRebars.Count == 0)
			{
				beamRebarConfig2.AvailableLongRebars = new List<int> { 14, 16, 18, 20, 22, 25 };
			}
			if (beamRebarConfig2.AvailableStirrupRebars == null || beamRebarConfig2.AvailableStirrupRebars.Count == 0)
			{
				beamRebarConfig2.AvailableStirrupRebars = new List<int> { 8, 10 };
			}
			List<LoadComboItem> list2 = BeamDesignCombos.Where((LoadComboItem c) => c.IsSelected).ToList();
			if (list2.Count == 0 && BeamDesignCombos.Count > 0)
			{
				foreach (LoadComboItem beamDesignCombo in BeamDesignCombos)
				{
					beamDesignCombo.IsSelected = true;
				}
				list2 = BeamDesignCombos.ToList();
			}
			List<HtRevitLoadCombination> list3 = new List<HtRevitLoadCombination>();
			foreach (LoadComboItem kc1GyyhDRpk in list2)
			{
				HtRevitLoadCombination htRevitLoadCombination = Engine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination rc) => rc.Name.Equals(kc1GyyhDRpk.Name, StringComparison.OrdinalIgnoreCase));
				if (htRevitLoadCombination == null)
				{
					list3.Add(new HtRevitLoadCombination
					{
						Name = kc1GyyhDRpk.Name,
						Type = (kc1GyyhDRpk.Type ?? "ULS"),
						FormulaDisplay = (kc1GyyhDRpk.FormulaDisplay ?? kc1GyyhDRpk.Name)
					});
				}
				else
				{
					list3.Add(htRevitLoadCombination);
				}
			}
			if (list3.Count == 0)
			{
				list3 = Engine.RevitCombinations.Where((HtRevitLoadCombination c) => !c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) && !c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase)).ToList();
			}
			foreach (HtRevitLoadCombination item in list3)
			{
				if (!Engine.CaseResultsCache.ContainsKey(item.Name))
				{
					try
					{
						HtFemAnalysisRunner.tpmN8YRlftp(Engine, item.Name);
					}
					catch
					{
					}
				}
			}
			bool flag = string.IsNullOrEmpty(SelectedBeamUlsCombo) || SelectedBeamUlsCombo.Equals("BAO_ULS", StringComparison.OrdinalIgnoreCase) || SelectedBeamUlsCombo.StartsWith("BAO", StringComparison.OrdinalIgnoreCase) || Engine.RevitCombinations.Any((HtRevitLoadCombination htRevitLoadCombination_1) => htRevitLoadCombination_1.Name.Equals(SelectedBeamUlsCombo, StringComparison.OrdinalIgnoreCase) && htRevitLoadCombination_1.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)) || list2.Count > 1 || list3.Any((HtRevitLoadCombination c) => c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("BAO", StringComparison.OrdinalIgnoreCase));
			string selectedBeamDeflectionCombo = SelectedBeamDeflectionCombo;
			string selectedBeamCrackCombo = SelectedBeamCrackCombo;
			SelectedRebarDemand = null;
			foreach (DesignSummaryRow item2 in RebarDemands.Where((DesignSummaryRow r) => r.ElementType == "BEAM").ToList())
			{
				RebarDemands.Remove(item2);
			}
			BeamRebarResults.Clear();
			foreach (HtBeam item3 in list)
			{
				if (string.IsNullOrEmpty(item3.OriginalName) && !string.IsNullOrEmpty(item3.Name))
				{
					item3.OriginalName = item3.Name;
				}
			}
			int count = list.Count;
			int num = 0;
			string string_ = ((!string.IsNullOrWhiteSpace(BeamGroupNameX)) ? BeamGroupNameX.Trim() : "BX");
			string string_2 = (string.IsNullOrWhiteSpace(BeamGroupNameY) ? "BY" : BeamGroupNameY.Trim());
			foreach (IGrouping<int, HtBeam> item4 in from htBeam in list
				group htBeam by htBeam.Story into g
				orderby g.Key
				select g)
			{
				List<HtBeam> source = item4.ToList();
				List<HtBeam> list_ = source.Where((HtBeam htBeam_0) => vqNNtVpIF3h(htBeam_0)).ToList();
				List<HtBeam> list_2 = source.Where((HtBeam htBeam_0) => !vqNNtVpIF3h(htBeam_0)).ToList();
				if (EnableAutoGroupBeam)
				{
					OoXNtHZsxVw(list_, string_, bool_110: true);
					OoXNtHZsxVw(list_2, string_2, bool_110: false);
				}
				else
				{
					CvCNtUtdDNH(list_, string_, bool_110: true);
					CvCNtUtdDNH(list_2, string_2, bool_110: false);
				}
			}
			double num2 = ((UnifiedCoverConfig.BeamTopCover <= 0.0) ? 30.0 : UnifiedCoverConfig.BeamTopCover);
			double num3 = ((UnifiedCoverConfig.BeamBotCover <= 0.0) ? 30.0 : UnifiedCoverConfig.BeamBotCover);
			foreach (HtBeam b in list)
			{
				num++;
				CalculationProgressPercent = Math.Round((double)num / (double)Math.Max(1, count) * 100.0, 0);
				CalculationStatusText = $"Đang tính Dầm {b.Name} ({b.Story}) [{num}/{count}]...";
				if (num % 2 == 0 || num == count)
				{
					oi7NF5eHLAc();
				}
				b.BeamType = "DẦM KHUNG";
				double num4 = Math.Max(100.0, b.Width * 1000.0);
				double num5 = Math.Max(150.0, b.Height * 1000.0);
				double num6 = Math.Max(1000.0, b.L * 1000.0);
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				double num10 = 0.0;
				double num11 = 0.0;
				string text = SelectedBeamUlsCombo;
				double num12 = 0.0;
				object obj2;
				if (!flag || list3.Count <= 0)
				{
					if (string.IsNullOrEmpty(SelectedBeamUlsCombo))
					{
						HtRevitLoadCombination? htRevitLoadCombination2 = list3.FirstOrDefault();
						if (htRevitLoadCombination2 == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = htRevitLoadCombination2.Name;
							if (obj2 != null)
							{
								goto IL_06d9;
							}
						}
						obj2 = "UCOMBO1";
					}
					else
					{
						obj2 = SelectedBeamUlsCombo;
					}
					goto IL_06d9;
				}
				foreach (HtRevitLoadCombination item5 in list3)
				{
					if (!Engine.CaseResultsCache.TryGetValue(item5.Name, out var value))
					{
						continue;
					}
					(int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double) tuple = value.Beams.FirstOrDefault(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) x) => x.BeamId == b.Id);
					if (tuple.Item1 == b.Id)
					{
						double num13 = Math.Abs(tuple.Item3);
						double num14 = Math.Max(0.0, tuple.Item5);
						double num15 = Math.Abs(tuple.Item4);
						double num16 = Math.Abs(tuple.Item6);
						double num17 = Math.Abs(tuple.Item7);
						if (!(num13 <= num7))
						{
							num7 = num13;
						}
						if (!(num14 <= num8))
						{
							num8 = num14;
						}
						if (!(num15 <= num9))
						{
							num9 = num15;
						}
						if (!(num16 <= num10))
						{
							num10 = num16;
						}
						if (!(num17 <= num11))
						{
							num11 = num17;
						}
						double num18 = Math.Max(num13, Math.Max(num14, num15));
						if (num18 > num12)
						{
							num12 = num18;
							text = item5.Name;
						}
					}
				}
				goto IL_0753;
				IL_0753:
				b.Mleft = num7;
				b.Mmid = num8;
				b.Mright = num9;
				b.Vleft = num10;
				b.Vright = num11;
				double mmax = Math.Max(num7, Math.Max(num8, num9));
				double num19 = Math.Max(num10, num11);
				b.DesignMleft = num7;
				b.DesignMmid = num8;
				b.DesignMright = num9;
				b.DesignVleft = num10;
				b.DesignVright = num11;
				b.DesignVmax = num19;
				b.DesignGoverningCombo = (flag ? ("BAO (" + text + ")") : text);
				BeamDesignInput beamDesignInput = new BeamDesignInput
				{
					Width = num4,
					Height = num5,
					Cover = num2,
					MomentM = num7,
					ConcreteGrade = concreteGrade_,
					LongitudinalRebarGrade = rebarGrade_,
					UseAhLimit = BeamUseAhLimit,
					AhLimit = BeamAhLimit
				};
				BeamDesignInput beamDesignInput2 = new BeamDesignInput
				{
					Width = num4,
					Height = num5,
					Cover = num3,
					MomentM = num8,
					ConcreteGrade = concreteGrade_,
					LongitudinalRebarGrade = rebarGrade_,
					UseAhLimit = BeamUseAhLimit,
					AhLimit = BeamAhLimit
				};
				BeamDesignInput beamDesignInput3 = new BeamDesignInput
				{
					Width = num4,
					Height = num5,
					Cover = num2,
					MomentM = num9,
					ConcreteGrade = concreteGrade_,
					LongitudinalRebarGrade = rebarGrade_,
					UseAhLimit = BeamUseAhLimit,
					AhLimit = BeamAhLimit
				};
				BeamFlexureResult beamFlexureResult2 = BeamFlexureCalculator.Calculate(beamDesignInput);
				BeamFlexureResult beamFlexureResult3 = BeamFlexureCalculator.Calculate(beamDesignInput2);
				BeamFlexureResult beamFlexureResult4 = BeamFlexureCalculator.Calculate(beamDesignInput3);
				int num20 = 16;
				if (!b.IsManualOverride || string.IsNullOrEmpty(b.RebarBottomMid))
				{
					num20 = ASaNFEGXjgc(BeamRebarArranger.TKhjwy4WyQH(num4, beamFlexureResult3.AsRequired, beamRebarConfig2));
					if (num20 <= 0)
					{
						num20 = 16;
					}
				}
				else
				{
					num20 = ASaNFEGXjgc(b.RebarBottomMid);
				}
				string text2 = BeamRebarArranger.TKhjwy4WyQH(num4, beamFlexureResult2.AsRequired, beamRebarConfig2, num20);
				string text3 = BeamRebarArranger.TKhjwy4WyQH(num4, beamFlexureResult3.AsRequired, beamRebarConfig2, num20);
				string text4 = BeamRebarArranger.TKhjwy4WyQH(num4, beamFlexureResult4.AsRequired, beamRebarConfig2, num20);
				double double_ = ((beamRebarConfig2.AvailableStirrupRebars == null || beamRebarConfig2.AvailableStirrupRebars.Count <= 0) ? 8.0 : ((double)beamRebarConfig2.AvailableStirrupRebars[0]));
				string string_3 = ((b.IsManualOverride && !string.IsNullOrEmpty(b.RebarTopLeft)) ? b.RebarTopLeft : text2);
				string string_4 = ((b.IsManualOverride && !string.IsNullOrEmpty(b.RebarBottomMid)) ? b.RebarBottomMid : text3);
				string string_5 = ((b.IsManualOverride && !string.IsNullOrEmpty(b.RebarTopRight)) ? b.RebarTopRight : text4);
				double num21 = IdWNF4Hw9wE(string_3, num2, double_);
				double num22 = IdWNF4Hw9wE(string_4, num3, double_);
				double num23 = IdWNF4Hw9wE(string_5, num2, double_);
				beamDesignInput.Cover = num21;
				beamDesignInput2.Cover = num22;
				beamDesignInput3.Cover = num23;
				beamDesignInput.UseAhLimit = BeamUseAhLimit;
				beamDesignInput.AhLimit = BeamAhLimit;
				beamDesignInput2.UseAhLimit = BeamUseAhLimit;
				beamDesignInput2.AhLimit = BeamAhLimit;
				beamDesignInput3.UseAhLimit = BeamUseAhLimit;
				beamDesignInput3.AhLimit = BeamAhLimit;
				beamFlexureResult2 = BeamFlexureCalculator.Calculate(beamDesignInput);
				beamFlexureResult3 = BeamFlexureCalculator.Calculate(beamDesignInput2);
				beamFlexureResult4 = BeamFlexureCalculator.Calculate(beamDesignInput3);
				string text5 = ((b.IsManualOverride && !string.IsNullOrEmpty(b.RebarTopLeft)) ? b.RebarTopLeft : BeamRebarArranger.TKhjwy4WyQH(num4, beamFlexureResult2.AsRequired, beamRebarConfig2, num20));
				string text6 = ((b.IsManualOverride && !string.IsNullOrEmpty(b.RebarBottomMid)) ? b.RebarBottomMid : BeamRebarArranger.TKhjwy4WyQH(num4, beamFlexureResult3.AsRequired, beamRebarConfig2, num20));
				string text7 = ((b.IsManualOverride && !string.IsNullOrEmpty(b.RebarTopRight)) ? b.RebarTopRight : BeamRebarArranger.TKhjwy4WyQH(num4, beamFlexureResult4.AsRequired, beamRebarConfig2, num20));
				LongitudinalRebarRule longitudinalRebarRule2 = beamRebarConfig2.cuJjSgQwqRd(num4);
				int value2 = ((!(num4 >= 150.0)) ? 1 : Math.Max(2, longitudinalRebarRule2.CS_Count));
				string text8 = $"{value2}d{num20}";
				string text9 = vJHNFK6ERjo(text6);
				if (string.IsNullOrWhiteSpace(text9))
				{
					text9 = text8;
				}
				string rebarTopMid = text8;
				double num24 = num10;
				double num25 = num11;
				double double_2 = Math.Max(0.0, Math.Abs(num24 - num25) / 2.0);
				BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH = BeamRebarArranger.u5bjwWiO0qa(num4, num5, num24, beamRebarConfig2, "Start");
				BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH2 = BeamRebarArranger.u5bjwWiO0qa(num4, num5, double_2, beamRebarConfig2);
				BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH3 = BeamRebarArranger.u5bjwWiO0qa(num4, num5, num25, beamRebarConfig2, "End");
				string rebarStirrupLeft;
				if (b.IsManualOverride && !string.IsNullOrEmpty(b.RebarStirrupLeft))
				{
					rebarStirrupLeft = b.RebarStirrupLeft;
				}
				else
				{
					rebarStirrupLeft = ((b.IsManualOverride && !string.IsNullOrEmpty(b.RebarStirrup)) ? b.RebarStirrup : $"φ{ihEFFOBcapKuAA1X8AH.Diameter} a{ihEFFOBcapKuAA1X8AH.Spacing}");
				}
				string rebarStirrupMid;
				if (b.IsManualOverride && !string.IsNullOrEmpty(b.RebarStirrupMid))
				{
					rebarStirrupMid = b.RebarStirrupMid;
				}
				else
				{
					rebarStirrupMid = ((!b.IsManualOverride || string.IsNullOrEmpty(b.RebarStirrup)) ? $"φ{ihEFFOBcapKuAA1X8AH2.Diameter} a{ihEFFOBcapKuAA1X8AH2.Spacing}" : b.RebarStirrup);
				}
				string rebarStirrupRight;
				if (b.IsManualOverride && !string.IsNullOrEmpty(b.RebarStirrupRight))
				{
					rebarStirrupRight = b.RebarStirrupRight;
				}
				else
				{
					rebarStirrupRight = ((!b.IsManualOverride || string.IsNullOrEmpty(b.RebarStirrup)) ? $"φ{ihEFFOBcapKuAA1X8AH3.Diameter} a{ihEFFOBcapKuAA1X8AH3.Spacing}" : b.RebarStirrup);
				}
				b.AsReqLeft = beamFlexureResult2.AsRequired;
				b.AsReqMid = beamFlexureResult3.AsRequired;
				b.AsReqRight = beamFlexureResult4.AsRequired;
				b.RebarTopLeft = text5;
				b.RebarTopMid = rebarTopMid;
				b.RebarTopRight = text7;
				b.RebarBottomLeft = text9;
				b.RebarBottomMid = text6;
				b.RebarBottomRight = text9;
				b.RebarStirrupLeft = rebarStirrupLeft;
				b.RebarStirrupMid = rebarStirrupMid;
				b.RebarStirrupRight = rebarStirrupRight;
				string text10 = ((ihEFFOBcapKuAA1X8AH.Spacing != ihEFFOBcapKuAA1X8AH3.Spacing) ? $"φ{ihEFFOBcapKuAA1X8AH.Diameter} a{ihEFFOBcapKuAA1X8AH.Spacing}/{ihEFFOBcapKuAA1X8AH2.Spacing}/{ihEFFOBcapKuAA1X8AH3.Spacing}" : $"φ{ihEFFOBcapKuAA1X8AH.Diameter} a{ihEFFOBcapKuAA1X8AH.Spacing}/{ihEFFOBcapKuAA1X8AH2.Spacing}");
				b.RebarStirrup = text10;
				double stirrupDiameter = ((ihEFFOBcapKuAA1X8AH.Diameter <= 0) ? 8.0 : ((double)ihEFFOBcapKuAA1X8AH.Diameter));
				double stirrupSpacing = ((ihEFFOBcapKuAA1X8AH.Spacing <= 0) ? 150.0 : ((double)ihEFFOBcapKuAA1X8AH.Spacing));
				BeamShearResult beamShearResult = BeamShearCalculator.Calculate(new BeamDesignInput
				{
					Width = num4,
					Height = num5,
					Cover = num21,
					ShearQ = Math.Abs(num24),
					StirrupDiameter = stirrupDiameter,
					StirrupSpacing = stirrupSpacing,
					StirrupLegs = 2,
					ConcreteGrade = concreteGrade_,
					StirrupRebarGrade = RebarGrade.CB240T
				});
				double stirrupDiameter2 = ((ihEFFOBcapKuAA1X8AH3.Diameter <= 0) ? 8.0 : ((double)ihEFFOBcapKuAA1X8AH3.Diameter));
				double stirrupSpacing2 = ((ihEFFOBcapKuAA1X8AH3.Spacing <= 0) ? 150.0 : ((double)ihEFFOBcapKuAA1X8AH3.Spacing));
				BeamShearResult beamShearResult2 = BeamShearCalculator.Calculate(new BeamDesignInput
				{
					Width = num4,
					Height = num5,
					Cover = num23,
					ShearQ = Math.Abs(num25),
					StirrupDiameter = stirrupDiameter2,
					StirrupSpacing = stirrupSpacing2,
					StirrupLegs = 2,
					ConcreteGrade = concreteGrade_,
					StirrupRebarGrade = RebarGrade.CB240T
				});
				BeamShearResult beamShearResult3 = ((num24 < num25) ? beamShearResult2 : beamShearResult);
				bool flag2 = beamShearResult.IsPass && beamShearResult2.IsPass;
				double num26 = Math.Max(beamFlexureResult2.AsRequired, Math.Max(beamFlexureResult3.AsRequired, beamFlexureResult4.AsRequired)) * 100.0 / (num4 * Math.Max(50.0, num5 - num22)) * 100.0;
				List<RebarLayoutOption> list4 = BeamRebarSelector.tiVNK6bVXrI(num4, num5, beamFlexureResult2.AsRequired, beamRebarConfig2, bool_0: true, Math.Abs(num7));
				List<RebarLayoutOption> list5 = BeamRebarSelector.tiVNK6bVXrI(num4, num5, beamFlexureResult3.AsRequired, beamRebarConfig2, bool_0: false, Math.Abs(num8));
				List<RebarLayoutOption> list6 = BeamRebarSelector.tiVNK6bVXrI(num4, num5, beamFlexureResult4.AsRequired, beamRebarConfig2, bool_0: true, Math.Abs(num9));
				mZQNFghx9lj(list4, text5, num4, beamFlexureResult2.AsRequired, Math.Abs(num7));
				mZQNFghx9lj(list5, text6, num4, beamFlexureResult3.AsRequired, Math.Abs(num8));
				mZQNFghx9lj(list6, text7, num4, beamFlexureResult4.AsRequired, Math.Abs(num9));
				double num27 = BeamBatchItem.ParseRebarArea(text5);
				double num28 = BeamBatchItem.ParseRebarArea(text6);
				double num29 = BeamBatchItem.ParseRebarArea(text7);
				if (!(num27 > 0.0))
				{
					num27 = Math.Max(beamFlexureResult2.AsRequired, (num4 >= 150.0) ? 4.0 : 1.5);
				}
				if (!(num28 > 0.0))
				{
					num28 = Math.Max(beamFlexureResult3.AsRequired, (num4 >= 150.0) ? 4.0 : 1.5);
				}
				if (!(num29 > 0.0))
				{
					num29 = Math.Max(beamFlexureResult4.AsRequired, (num4 >= 150.0) ? 4.0 : 1.5);
				}
				double longitudinalBarDiameter = Xg4NFkB36cZ(text5);
				double longitudinalBarDiameter2 = Xg4NFkB36cZ(text6);
				double longitudinalBarDiameter3 = Xg4NFkB36cZ(text7);
				double num30 = 0.0;
				double num31 = 0.0;
				double num32 = 0.0;
				if (!string.IsNullOrEmpty(selectedBeamDeflectionCombo) && Engine.CaseResultsCache.TryGetValue(selectedBeamDeflectionCombo, out var value3))
				{
					(int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double) tuple2 = value3.Beams.FirstOrDefault(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) x) => x.BeamId == b.Id);
					if (tuple2.Item1 == b.Id)
					{
						num30 = Math.Abs(tuple2.Item3);
						num31 = Math.Max(0.1, tuple2.Item5);
						num32 = Math.Abs(tuple2.Item4);
					}
				}
				if (!(num31 > 0.0))
				{
					num31 = Math.Max(0.1, num8 * 0.7);
				}
				if (!(num30 > 0.0))
				{
					num30 = Math.Max(0.1, Math.Abs(num7) * 0.7);
				}
				if (!(num32 > 0.0))
				{
					num32 = Math.Max(0.1, Math.Abs(num9) * 0.7);
				}
				double num33 = 0.0;
				double num34 = 0.0;
				double num35 = 0.0;
				if (!string.IsNullOrEmpty(selectedBeamCrackCombo) && Engine.CaseResultsCache.TryGetValue(selectedBeamCrackCombo, out var value4))
				{
					(int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double) tuple3 = value4.Beams.FirstOrDefault(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) x) => x.BeamId == b.Id);
					if (tuple3.Item1 == b.Id)
					{
						num33 = Math.Abs(tuple3.Item3);
						num34 = Math.Max(0.1, tuple3.Item5);
						num35 = Math.Abs(tuple3.Item4);
					}
				}
				if (!(num34 > 0.0))
				{
					num34 = Math.Max(0.1, num31 * 0.65);
				}
				if (!(num33 > 0.0))
				{
					num33 = Math.Max(0.1, num30 * 0.65);
				}
				if (!(num35 > 0.0))
				{
					num35 = Math.Max(0.1, num32 * 0.65);
				}
				CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(new BeamDesignInput
				{
					Width = num4,
					Height = num5,
					Cover = num21,
					SpanLength = num6,
					MomentServiceS = num30,
					MomentServiceL = num33,
					ConcreteGrade = concreteGrade_,
					LongitudinalRebarGrade = rebarGrade_,
					LongitudinalBarDiameter = longitudinalBarDiameter,
					CrackLimitShort = 0.3,
					CrackLimitLong = 0.2
				}, num27, Math.Max(num28 * 0.35, 1.0), num21, num22);
				CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(new BeamDesignInput
				{
					Width = num4,
					Height = num5,
					Cover = num22,
					SpanLength = num6,
					MomentServiceS = num31,
					MomentServiceL = num34,
					ConcreteGrade = concreteGrade_,
					LongitudinalRebarGrade = rebarGrade_,
					LongitudinalBarDiameter = longitudinalBarDiameter2,
					CrackLimitShort = 0.3,
					CrackLimitLong = 0.2
				}, num28, Math.Max(Math.Max(num27, num29) * 0.35, 1.0), num22, num21);
				CrackCheckResult crackCheckResult3 = BeamCrackCalculator.Calculate(new BeamDesignInput
				{
					Width = num4,
					Height = num5,
					Cover = num23,
					SpanLength = num6,
					MomentServiceS = num32,
					MomentServiceL = num35,
					ConcreteGrade = concreteGrade_,
					LongitudinalRebarGrade = rebarGrade_,
					LongitudinalBarDiameter = longitudinalBarDiameter3,
					CrackLimitShort = 0.3,
					CrackLimitLong = 0.2
				}, num29, Math.Max(num28 * 0.35, 1.0), num23, num22);
				double num36 = Math.Max(crackCheckResult2.AcrcShort, Math.Max(crackCheckResult.AcrcShort, crackCheckResult3.AcrcShort));
				double num37 = Math.Max(crackCheckResult2.AcrcLong, Math.Max(crackCheckResult.AcrcLong, crackCheckResult3.AcrcLong));
				string value5 = "Bụng";
				if (crackCheckResult.AcrcShort < crackCheckResult2.AcrcShort || !(crackCheckResult.AcrcShort >= crackCheckResult3.AcrcShort))
				{
					if (!(crackCheckResult3.AcrcShort < crackCheckResult2.AcrcShort) && crackCheckResult3.AcrcShort >= crackCheckResult.AcrcShort)
					{
						value5 = "Gối P";
					}
				}
				else
				{
					value5 = "Gối T";
				}
				bool flag3 = crackCheckResult.IsPass && crackCheckResult2.IsPass && crackCheckResult3.IsPass && num37 <= 0.205;
				string crackDisplay = $"{num36:F2}mm ({value5}, ≤0.3)";
				double num38 = 0.0;
				double num39 = TinhDamTCVNBeamDeflectionCalculator.aXijw0Hm6Ti(num6);
				bool flag4 = true;
				try
				{
					ConcreteProperties concrete2 = MaterialPropertyTables.GetConcrete(concreteGrade_);
					RebarProperties b05F6bjIu0jYBC0XB7u4 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
					int num40 = 6;
					double num41 = num6 / 6.0;
					double[] array = new double[7];
					double[] array2 = new double[7];
					double[] array3 = new double[7];
					SectionRebarArea[] array4 = new SectionRebarArea[7];
					double num42 = num31 - 0.5 * (num30 + num32);
					double num43 = num34 - 0.5 * (num33 + num35);
					for (int num44 = 0; num44 <= num40; num44++)
					{
						double num45 = (array3[num44] = (double)num44 * num41);
						double num46 = ((num6 <= 0.0) ? 0.0 : (num45 / num6));
						double num47 = (0.0 - num30) * (1.0 - num46) - num32 * num46 + 4.0 * num42 * num46 * (1.0 - num46);
						double num48 = (0.0 - num33) * (1.0 - num46) - num35 * num46 + 4.0 * num43 * num46 * (1.0 - num46);
						array[num44] = num47;
						array2[num44] = num48;
						if (num46 > 0.25)
						{
							if (num46 < 0.75)
							{
								array4[num44] = new SectionRebarArea
								{
									As_tension = num28 * 100.0,
									As_compress = Math.Max(Math.Max(num27, num29) * 0.4, 1.5) * 100.0,
									a = num22,
									a_prime = num21
								};
							}
							else
							{
								array4[num44] = new SectionRebarArea
								{
									As_tension = num29 * 100.0,
									As_compress = Math.Max(num28 * 0.4, 1.5) * 100.0,
									a = num23,
									a_prime = num22
								};
							}
						}
						else
						{
							array4[num44] = new SectionRebarArea
							{
								As_tension = num27 * 100.0,
								As_compress = Math.Max(num28 * 0.4, 1.5) * 100.0,
								a = num21,
								a_prime = num22
							};
						}
					}
					DeflectionResult rX5HZKjhddnLFD5y5nb3 = TinhDamTCVNBeamDeflectionCalculator.Calculate(new DeflectionInput
					{
						Rb = concrete2.Rb,
						Rbt_ser = concrete2.RbtSer,
						Eb = concrete2.Eb,
						Rb_ser = concrete2.Rbn,
						PhiB = concrete2.PhiCreep,
						Es = b05F6bjIu0jYBC0XB7u4.Es,
						b = num4,
						h = num5,
						L = num6,
						NSections = num40,
						M_nh = array,
						M_dh = array2,
						X_pos = array3,
						Rebar = array4
					});
					if (!rX5HZKjhddnLFD5y5nb3.IsOk || rX5HZKjhddnLFD5y5nb3.Deflection <= 0.0)
					{
						BeamDeflectionResult beamDeflectionResult2 = BeamDeflectionCalculator.Calculate(new BeamDesignInput
						{
							Width = num4,
							Height = num5,
							Cover = num22,
							SpanLength = num6,
							MomentServiceS = num31,
							MomentServiceL = num34,
							ConcreteGrade = concreteGrade_,
							LongitudinalRebarGrade = rebarGrade_,
							BoundaryCondition = BeamBoundaryCondition.ContinuousBeam
						}, num28);
						num38 = beamDeflectionResult2.FTotal;
						num39 = beamDeflectionResult2.FLimit;
						flag4 = beamDeflectionResult2.IsPass;
					}
					else
					{
						num38 = rX5HZKjhddnLFD5y5nb3.Deflection;
						num39 = rX5HZKjhddnLFD5y5nb3.DeflectionLimit;
						flag4 = rX5HZKjhddnLFD5y5nb3.IsOk;
					}
				}
				catch
				{
					BeamDeflectionResult beamDeflectionResult3 = BeamDeflectionCalculator.Calculate(new BeamDesignInput
					{
						Width = num4,
						Height = num5,
						Cover = num22,
						SpanLength = num6,
						MomentServiceS = num31,
						MomentServiceL = num34,
						ConcreteGrade = concreteGrade_,
						LongitudinalRebarGrade = rebarGrade_,
						BoundaryCondition = BeamBoundaryCondition.ContinuousBeam
					}, num28);
					num38 = beamDeflectionResult3.FTotal;
					num39 = beamDeflectionResult3.FLimit;
					flag4 = beamDeflectionResult3.IsPass;
				}
				string deflectionDisplay = GGtNFabcLuX(num38, num39);
				bool flag5 = (!(beamFlexureResult2.AsRequired > 0.0) || !(num27 < beamFlexureResult2.AsRequired * 0.98)) && (!(beamFlexureResult3.AsRequired > 0.0) || num28 >= beamFlexureResult3.AsRequired * 0.98) && (!(beamFlexureResult4.AsRequired > 0.0) || num29 >= beamFlexureResult4.AsRequired * 0.98);
				bool flag7;
				bool flag6 = (((flag7 = beamFlexureResult2.IsPass && beamFlexureResult3.IsPass && beamFlexureResult4.IsPass) & flag2 & flag4 & flag3) && num26 <= 2.5) & flag5;
				string status;
				if (num26 <= 2.5)
				{
					if (flag5 && flag7)
					{
						if (flag2)
						{
							if (flag3)
							{
								if (flag4)
								{
									status = ((!flag6) ? "CHECK" : "PASS");
								}
								else
								{
									status = "VƯỢT [f]";
								}
							}
							else
							{
								status = "VƯỢT [a_crc]";
							}
						}
						else
						{
							status = ((!(num19 <= beamShearResult3.QMaxCrushing)) ? "VỠ DẢI BÊ TÔNG (V > Qmax)" : "KHÔNG ĐẠT CẮT (V > Qb+Qsw)");
						}
					}
					else
					{
						status = "THIẾU THÉP UỐN";
					}
				}
				else
				{
					status = $"CẦN TĂNG TIẾT DIỆN (μ={num26:F2}% > 2.5%)";
				}
				RebarDemands.Add(new DesignSummaryRow
				{
					ElementType = "BEAM",
					SubType = b.BeamType,
					ElementName = b.Name,
					Story = b.Story,
					Section = b.SectionDisplay,
					RevitId = b.RevitId,
					Mmax = mmax,
					AsLeft = beamFlexureResult2.AsRequired,
					AsMid = beamFlexureResult3.AsRequired,
					AsRight = beamFlexureResult4.AsRequired,
					RebarChosenLeft = text5,
					RebarChosenMid = text6,
					RebarChosenRight = text7,
					StirrupAsw = text10,
					RatioMu = $"{num26:F2}%",
					DeflectionVal = num38,
					DeflectionLimit = num39,
					DeflectionDisplay = deflectionDisplay,
					CrackWidthVal = num36,
					CrackLimit = 0.3,
					CrackDisplay = crackDisplay,
					GoverningCombo = ((!flag) ? text : ("BAO (" + text + ")")),
					Status = status
				});
				string groupName;
				if (string.IsNullOrEmpty(b.GroupName))
				{
					groupName = (string.IsNullOrEmpty(b.AxisName) ? ("Dầm " + b.Dir) : ("Trục " + b.AxisName));
				}
				else
				{
					groupName = b.GroupName;
				}
				b.GroupName = groupName;
				BeamDesignRow beamDesignRow2 = new BeamDesignRow
				{
					BeamId = b.Id,
					WidthMm = num4,
					HeightMm = num5,
					BeamType = b.BeamType,
					GroupName = groupName,
					ElementName = b.Name,
					Story = b.Story,
					Section = b.SectionDisplay,
					Length = Math.Round(b.L, 2),
					RevitId = b.RevitId,
					Mleft = Math.Round(num7, 1),
					Mmid = Math.Round(num8, 1),
					Mright = Math.Round(num9, 1),
					Vmax = Math.Round(num19, 1),
					AsLeft = Math.Round(beamFlexureResult2.AsRequired, 2),
					AsMid = Math.Round(beamFlexureResult3.AsRequired, 2),
					AsRight = Math.Round(beamFlexureResult4.AsRequired, 2),
					RebarChosenLeft = text5,
					RebarChosenMid = text6,
					RebarChosenRight = text7,
					TopRebarDisplay = text5 + " | " + text7,
					BotRebarDisplay = text6,
					StirrupAsw = text10,
					DeflectionVal = num38,
					DeflectionLimit = num39,
					DeflectionDisplay = deflectionDisplay,
					CrackWidthVal = num36,
					CrackLimit = 0.3,
					CrackDisplay = crackDisplay,
					GoverningCombo = ((!flag) ? text : ("BAO (" + text + ")")),
					Status = status,
					SuggestedOptionsLeft = list4,
					SuggestedOptionsMid = list5,
					SuggestedOptionsRight = list6,
					IsManualOverride = b.IsManualOverride,
					PrXNwpAK93f = BHaNY7T3Nb2,
					UseAhLimit = BeamUseAhLimit,
					AhLimit = BeamAhLimit,
					AsPrimeLeft = beamFlexureResult2.AsPrimeRequired,
					AsPrimeMid = beamFlexureResult3.AsPrimeRequired,
					AsPrimeRight = beamFlexureResult4.AsPrimeRequired,
					Qmax = Math.Round(beamShearResult3.QMaxCrushing, 2),
					Qb = Math.Round(beamShearResult3.Qb, 2),
					Qsw = Math.Round(beamShearResult3.QswProvided, 2),
					ShearRatio = Math.Round(Math.Abs(num19) / Math.Max(0.1, beamShearResult3.Qb + beamShearResult3.QswProvided), 2),
					ShearStatus = (flag2 ? "PASS" : "FAIL"),
					ShearDisplay = $"Q={num19:F1} kN ≤ Qb+Qsw={beamShearResult3.Qb + beamShearResult3.QswProvided:F1} kN",
					FlexureStatus = ((!flag7) ? "FAIL" : "PASS"),
					CrackStatus = (flag3 ? "PASS" : "FAIL"),
					DeflectionStatus = ((!flag4) ? "FAIL" : "PASS")
				};
				BeamStrengthChecker.gf0NK26ET7T(beamDesignRow2, rb, rs, rbt);
				BeamRebarResults.Add(beamDesignRow2);
				continue;
				IL_06d9:
				string text11 = (string)obj2;
				if (list2.Count == 1)
				{
					text11 = list3[0].Name;
				}
				if (!Engine.CaseResultsCache.ContainsKey(text11))
				{
					try
					{
						HtFemAnalysisRunner.tpmN8YRlftp(Engine, text11);
					}
					catch
					{
					}
				}
				if (Engine.CaseResultsCache.TryGetValue(text11, out var value6))
				{
					(int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double) tuple4 = value6.Beams.FirstOrDefault(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) x) => x.BeamId == b.Id);
					if (tuple4.Item1 == b.Id)
					{
						num7 = Math.Abs(tuple4.Item3);
						num8 = Math.Max(0.0, tuple4.Item5);
						num9 = Math.Abs(tuple4.Item4);
						num10 = Math.Abs(tuple4.Item6);
						num11 = Math.Abs(tuple4.Item7);
					}
					text = text11;
				}
				else
				{
					num7 = Math.Abs(b.Mleft);
					num8 = Math.Max(0.0, b.Mmid);
					num9 = Math.Abs(b.Mright);
					num10 = Math.Abs(b.Vleft);
					num11 = Math.Abs(b.Vright);
					text = text11;
				}
				goto IL_0753;
			}
			wrTNdo3OIUs();
			lfrNYwu8I65();
			jKFNpoBPqpK();
			vR1NY6jf9sT();
			int count2 = BeamRebarResults.Count;
			StatusMessage = $"Da tinh toan cot thep TCVN 5574:2018 cho {count2} dam khung.";
			ActiveDockTab = "rebar";
			ActiveRebarSubTab = "beam";
			IsBottomDockExpanded = true;
			foreach (BeamChainMatchRow beamChainMappingGroup in BeamChainMappingGroups)
			{
				if (!(beamChainMappingGroup.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW))
				{
					continue;
				}
				foreach (RevitDesignDataPusher.fgcbYdGbRSuMprIevHQI span in tEVBk5Gb89e7Wet6HiBW.Spans)
				{
					RevitDesignDataPusher.wKAN7G87Jh6(span);
				}
			}
			if (SelectedBeamChainMappingGroup != null)
			{
				ga8NdldF7ab(SelectedBeamChainMappingGroup);
			}
			OnPropertyChanged("BeamRebarResults");
			OnPropertyChanged("RebarDemands");
			DCkcHtDjxdb?.Invoke();
		}
		finally
		{
			if (bool_110)
			{
				IsCalculatingRebar = false;
				oi7NF5eHLAc();
			}
		}
	}

	public void bV2NYzNihGQ(bool bool_110 = true)
	{
		if (!HasValidResults && Engine.CaseResultsCache.Count > 0)
		{
			HasValidResults = true;
		}
		if (HasValidResults && Engine.Columns.Count != 0)
		{
			if (bool_110)
			{
				CalculationTitle = "THIẾT KẾ & KIỂM TRA CỐT THÉP CỘT (TCVN 5574:2018)";
				IsCalculatingRebar = true;
				CalculationProgressPercent = 0.0;
				CalculationStatusText = "Đang chuẩn bị dữ liệu tổ hợp Cột...";
				oi7NF5eHLAc();
			}
			try
			{
				EYNNd4axmhA(bool_110: true);
				h9bNYu7vebv(out var concreteGrade_, out var rebarGrade_);
				ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
				RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
				double rb = concrete.Rb;
				double rs = b05F6bjIu0jYBC0XB7u3.Rs;
				double rbt = concrete.Rbt;
				double num;
				if (ColumnConfigContext.Cover <= 0.0)
				{
					num = ((!(UnifiedCoverConfig.ColumnCover <= 0.0)) ? UnifiedCoverConfig.ColumnCover : 30.0);
				}
				else
				{
					num = ColumnConfigContext.Cover;
				}
				double num2 = ((ColumnConfigContext.FsThreshold <= 0.0) ? 1.0 : ColumnConfigContext.FsThreshold);
				double num3 = ((ColumnConfigContext.MaxSteelRatio <= 0.0) ? 4.0 : ColumnConfigContext.MaxSteelRatio);
				List<LoadComboItem> list = ColumnDesignCombos.Where((LoadComboItem c) => c.IsSelected && !LoadCombinationHelper.YhDNqdawkxU(c.Name) && !string.Equals(c.Type, "Envelope", StringComparison.OrdinalIgnoreCase)).ToList();
				if (list.Count == 0)
				{
					foreach (LoadComboItem columnDesignCombo in ColumnDesignCombos)
					{
						columnDesignCombo.IsSelected = !LoadCombinationHelper.YhDNqdawkxU(columnDesignCombo.Name) && !string.Equals(columnDesignCombo.Type, "Envelope", StringComparison.OrdinalIgnoreCase);
					}
					list = ColumnDesignCombos.Where((LoadComboItem c) => c.IsSelected && !LoadCombinationHelper.YhDNqdawkxU(c.Name) && !string.Equals(c.Type, "Envelope", StringComparison.OrdinalIgnoreCase)).ToList();
				}
				List<HtRevitLoadCombination> list2 = new List<HtRevitLoadCombination>();
				foreach (LoadComboItem MqAGyOUqNKS in list)
				{
					if (!LoadCombinationHelper.YhDNqdawkxU(MqAGyOUqNKS.Name) && !string.Equals(MqAGyOUqNKS.Type, "Envelope", StringComparison.OrdinalIgnoreCase))
					{
						HtRevitLoadCombination htRevitLoadCombination = Engine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination rc) => rc.Name.Equals(MqAGyOUqNKS.Name, StringComparison.OrdinalIgnoreCase));
						if (htRevitLoadCombination == null)
						{
							list2.Add(new HtRevitLoadCombination
							{
								Name = MqAGyOUqNKS.Name,
								Type = (MqAGyOUqNKS.Type ?? "Linear"),
								FormulaDisplay = (MqAGyOUqNKS.FormulaDisplay ?? MqAGyOUqNKS.Name)
							});
						}
						else if (!LoadCombinationHelper.YhDNqdawkxU(htRevitLoadCombination.Name, htRevitLoadCombination))
						{
							list2.Add(htRevitLoadCombination);
						}
					}
				}
				if (list2.Count == 0)
				{
					list2 = Engine.RevitCombinations.Where((HtRevitLoadCombination c) => !c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) && !c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) && !LoadCombinationHelper.YhDNqdawkxU(c.Name, c)).ToList();
				}
				foreach (HtRevitLoadCombination item in list2)
				{
					if (!Engine.CaseResultsCache.ContainsKey(item.Name))
					{
						try
						{
							HtFemAnalysisRunner.tpmN8YRlftp(Engine, item.Name);
						}
						catch
						{
						}
					}
				}
				string text = (string.IsNullOrEmpty(SelectedColumnLongTermCombo) ? SelectedBeamCrackCombo : SelectedColumnLongTermCombo);
				if (ColumnLongTermMode == "COMBO" && !string.IsNullOrEmpty(text) && !Engine.CaseResultsCache.ContainsKey(text))
				{
					try
					{
						HtFemAnalysisRunner.tpmN8YRlftp(Engine, text);
					}
					catch
					{
					}
				}
				SelectedRebarDemand = null;
				foreach (DesignSummaryRow item2 in RebarDemands.Where((DesignSummaryRow r) => r.ElementType == "COLUMN").ToList())
				{
					RebarDemands.Remove(item2);
				}
				SelectedColumnRebarResult = null;
				ColumnRebarResults.Clear();
				RsocCgxFrgp.Clear();
				KikcCaBGrhW.Clear();
				List<HtColumn> list3 = Engine.Columns.Where((HtColumn c) => !(c.Width <= 0.0) && c.Height > 0.0).ToList();
				if (list3.Count == 0)
				{
					StatusMessage = "Khong co cot hop le de tinh toan thep.";
					return;
				}
				int num4 = 0;
				double q9pGy1CJHj6 = ((ColumnGroupToleranceM <= 0.0) ? 0.2 : ColumnGroupToleranceM);
				List<List<HtColumn>> list4 = new List<List<HtColumn>>();
				foreach (HtColumn item3 in list3)
				{
					double sk0GygAujdk = item3.NBot?.X ?? item3.NTop?.X ?? 0.0;
					double ItGGyadLHY9 = item3.NBot?.Y ?? item3.NTop?.Y ?? 0.0;
					List<HtColumn> list5 = list4.FirstOrDefault((List<HtColumn> stk) =>
					{
						HtColumn htColumn = stk[0];
						double num37 = htColumn.NBot?.X ?? htColumn.NTop?.X ?? 0.0;
						double num38 = htColumn.NBot?.Y ?? htColumn.NTop?.Y ?? 0.0;
						return Math.Sqrt((sk0GygAujdk - num37) * (sk0GygAujdk - num37) + (ItGGyadLHY9 - num38) * (ItGGyadLHY9 - num38)) <= q9pGy1CJHj6;
					});
					if (list5 != null)
					{
						list5.Add(item3);
						continue;
					}
					list4.Add(new List<HtColumn> { item3 });
				}
				list4.Sort((List<HtColumn> s1, List<HtColumn> s2) =>
				{
					HtColumn htColumn = s1[0];
					HtColumn htColumn2 = s2[0];
					double num37 = htColumn.NBot?.X ?? htColumn.NTop?.X ?? 0.0;
					double num38 = htColumn.NBot?.Y ?? htColumn.NTop?.Y ?? 0.0;
					double value6 = htColumn2.NBot?.X ?? htColumn2.NTop?.X ?? 0.0;
					double num39 = htColumn2.NBot?.Y ?? htColumn2.NTop?.Y ?? 0.0;
					return (Math.Abs(num38 - num39) <= 0.1) ? num37.CompareTo(value6) : num38.CompareTo(num39);
				});
				for (int num5 = 0; num5 < list4.Count; num5++)
				{
					List<HtColumn> list6 = list4[num5];
					list6.Sort((HtColumn c1, HtColumn c2) =>
					{
						int num37 = c1.Story.CompareTo(c2.Story);
						if (num37 == 0)
						{
							double num38 = Math.Min(c1.NBot?.Z ?? 0.0, c1.NTop?.Z ?? 0.0);
							double value6 = Math.Min(c2.NBot?.Z ?? 0.0, c2.NTop?.Z ?? 0.0);
							return num38.CompareTo(value6);
						}
						return num37;
					});
					string text2 = $"C{num5 + 1}";
					foreach (HtColumn item4 in list6)
					{
						item4.Name = ((list6.Count <= 1) ? text2 : $"{text2}-T{item4.Story}");
						KikcCaBGrhW[item4.Id] = mQlNdk2tBYB(item4, list2, text);
					}
				}
				double double_ = list3.Min((HtColumn c) => Math.Min(c.NBot?.Z ?? 0.0, c.NTop?.Z ?? 0.0));
				List<HtBeam> list7 = Engine.Beams.Where((HtBeam b) =>
				{
					if (b.IsNullSection || b.Story <= 0 || b.Id >= 5000)
					{
						return false;
					}
					return string.IsNullOrEmpty(b.BeamType) || b.BeamType.IndexOf("MONG", StringComparison.OrdinalIgnoreCase) < 0;
				}).ToList();
				List<HtSlab> list_ = Engine.Slabs.Where(L5ONdVhh1Sg).ToList();
				List<(int, List<HtColumn>, bool, string, string, string, double)> list8 = new List<(int, List<HtColumn>, bool, string, string, string, double)>();
				for (int num6 = 0; num6 < list4.Count; num6++)
				{
					List<HtColumn> list9 = list4[num6];
					bool flag = barNYAid0ke(list9, list3, list7, list_, q9pGy1CJHj6, double_);
					string text3 = skaNYF3EsGe(list9, flag, list7);
					double num7 = 0.0;
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					foreach (HtColumn item5 in list9)
					{
						item5.ColumnRole = text3;
						int num8 = (int)Math.Round(item5.Width * 1000.0);
						int num9 = (int)Math.Round(item5.Height * 1000.0);
						int value = GerNYkP1i7f(item5.RotationDeg, num8, num9);
						StringBuilder stringBuilder3 = stringBuilder2;
						StringBuilder stringBuilder4 = stringBuilder3;
						StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(4, 3, stringBuilder3);
						handler.AppendLiteral("T");
						handler.AppendFormatted(item5.Story);
						handler.AppendLiteral("_");
						handler.AppendFormatted(num8);
						handler.AppendLiteral("x");
						handler.AppendFormatted(num9);
						handler.AppendLiteral("|");
						stringBuilder4.Append(ref handler);
						stringBuilder3 = stringBuilder;
						StringBuilder stringBuilder5 = stringBuilder3;
						handler = new StringBuilder.AppendInterpolatedStringHandler(3, 3, stringBuilder3);
						handler.AppendLiteral("T");
						handler.AppendFormatted(item5.Story);
						handler.AppendLiteral("_");
						handler.AppendFormatted(num8);
						handler.AppendLiteral("x");
						handler.AppendFormatted(num9);
						stringBuilder5.Append(ref handler);
						if (GroupByAngle)
						{
							stringBuilder3 = stringBuilder;
							StringBuilder stringBuilder6 = stringBuilder3;
							handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder3);
							handler.AppendLiteral("_a");
							handler.AppendFormatted(value);
							stringBuilder6.Append(ref handler);
						}
						stringBuilder.Append('|');
						if (KikcCaBGrhW.TryGetValue(item5.Id, out var value2))
						{
							foreach (ColumnComboForce item6 in value2)
							{
								double num10 = Math.Abs(item6.P_kN);
								if (num10 > num7)
								{
									num7 = num10;
								}
							}
						}
						num7 = Math.Max(num7, Math.Max(Math.Abs(item5.N), Math.Abs(item5.N_bot)));
					}
					list8.Add((num6 + 1, list9, flag, text3, stringBuilder.ToString(), stringBuilder2.ToString(), num7));
				}
				List<List<HtColumn>> list10 = new List<List<HtColumn>>();
				if (!EnableAutoGroupColumn || ColumnGroupingMode == 2)
				{
					for (int num11 = 0; num11 < list8.Count; num11++)
					{
						(int, List<HtColumn>, bool, string, string, string, double) tuple = list8[num11];
						string groupName = $"C{tuple.Item1}";
						foreach (HtColumn item7 in tuple.Item2)
						{
							item7.GroupName = groupName;
						}
						list10.Add(tuple.Item2);
					}
				}
				else
				{
					string text4 = (string.IsNullOrWhiteSpace(ColumnGroupPrefix) ? "GC" : ColumnGroupPrefix.Trim());
					string value3 = (text4.EndsWith("c", StringComparison.OrdinalIgnoreCase) ? text4 : (text4 + "c"));
					List<(int, bool, List<List<HtColumn>>)> list11 = new List<(int, bool, List<List<HtColumn>>)>();
					if (ColumnGroupingMode != 1)
					{
						foreach (IGrouping<(bool, string, string), (int, List<HtColumn>, bool, string, string, string, double)> item8 in list8.GroupBy(((int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN) x) => (IsPlanted: x.IsPlanted, SigWithAngle: x.SigWithAngle, Role: x.Role)).OrderBy((IGrouping<(bool IsPlanted, string SigWithAngle, string Role), (int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN)> g) => g.Min(((int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN) x) => x.StackIndex)))
						{
							List<(int, List<HtColumn>, bool, string, string, string, double)> list12 = item8.OrderBy(((int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN) x) => x.MaxAbsN).ThenBy(((int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN) x) => x.StackIndex).ToList();
							List<List<(int, List<HtColumn>, bool, string, string, string, double)>> list13 = new List<List<(int, List<HtColumn>, bool, string, string, string, double)>>();
							List<(int, List<HtColumn>, bool, string, string, string, double)> list14 = new List<(int, List<HtColumn>, bool, string, string, string, double)>();
							double num12 = 0.0;
							foreach (var item9 in list12)
							{
								if (list14.Count != 0)
								{
									double num13 = item9.Item7 - num12;
									double num14 = num13 / Math.Max(1.0, num12);
									if (num13 <= 350.0 || !(num14 > 0.45))
									{
										list14.Add(item9);
										continue;
									}
									list13.Add(list14);
									list14 = new List<(int, List<HtColumn>, bool, string, string, string, double)> { item9 };
									num12 = item9.Item7;
								}
								else
								{
									list14.Add(item9);
									num12 = item9.Item7;
								}
							}
							if (list14.Count > 0)
							{
								list13.Add(list14);
							}
							foreach (List<(int, List<HtColumn>, bool, string, string, string, double)> item10 in list13)
							{
								list11.Add((item10.Min(((int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN) x) => x.StackIndex), item8.Key.Item1, item10.Select(((int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN) x) => x.Stack).ToList()));
							}
						}
					}
					else
					{
						foreach (IGrouping<(bool, string), (int, List<HtColumn>, bool, string, string, string, double)> item11 in list8.GroupBy(((int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN) x) => (IsPlanted: x.IsPlanted, SigSectionOnly: x.SigSectionOnly)).OrderBy((IGrouping<(bool IsPlanted, string SigSectionOnly), (int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN)> g) => g.Min(((int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN) x) => x.StackIndex)))
						{
							list11.Add((item11.Min(((int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN) x) => x.StackIndex), item11.Key.Item1, item11.Select(((int StackIndex, List<HtColumn> Stack, bool IsPlanted, string Role, string SigWithAngle, string SigSectionOnly, double MaxAbsN) x) => x.Stack).ToList()));
						}
					}
					int num15 = 1;
					int num16 = 1;
					foreach (var item12 in list11.OrderBy(((int FirstStackIdx, bool IsPlanted, List<List<HtColumn>> BucketStacks) b) => b.FirstStackIdx))
					{
						string groupName2 = ((!item12.Item2) ? $"{text4}{num15++}" : $"{value3}{num16++}");
						List<HtColumn> list15 = new List<HtColumn>();
						foreach (List<HtColumn> item13 in item12.Item3)
						{
							foreach (HtColumn item14 in item13)
							{
								item14.GroupName = groupName2;
								list15.Add(item14);
							}
						}
						list10.Add(list15);
					}
				}
				int count = list10.Count;
				int num17 = 0;
				foreach (List<HtColumn> item15 in list10)
				{
					num17++;
					CalculationProgressPercent = Math.Round((double)num17 / (double)Math.Max(1, count) * 100.0, 0);
					CalculationStatusText = $"Đang tính Group {item15[0].GroupName} ({item15.Count} cột) [{num17}/{count}]...";
					if (num17 % 2 == 0 || num17 == count)
					{
						oi7NF5eHLAc();
					}
					bool flag2 = false;
					int num18 = 0;
					int num19 = 0;
					double num20 = 0.0;
					double num21 = 0.0;
					foreach (IGrouping<int, HtColumn> item16 in from c in item15
						group c by c.Story into g
						orderby g.Key
						select g)
					{
						foreach (IGrouping<(int, int), HtColumn> item17 in (from c in item16
							group c by (W: (int)Math.Round(c.Width * 1000.0), H: (int)Math.Round(c.Height * 1000.0))).ToList())
						{
							List<HtColumn> list16 = item17.ToList();
							double num22 = Math.Max(150.0, item17.Key.Item1);
							double num23 = Math.Max(150.0, item17.Key.Item2);
							double num24 = list16.Max((HtColumn c) => c.L);
							double columnHeight = Math.Max(1000.0, num24 * 1000.0);
							list16.Where((HtColumn c) => c.IsManualOverride).ToList();
							List<HtColumn> list17 = list16.Where((HtColumn c) => !c.IsManualOverride).ToList();
							int num25 = 0;
							int num26 = 0;
							if (list17.Count > 0)
							{
								RectColumnSection rectColumnSection2 = new RectColumnSection
								{
									Cx = num22,
									Cy = num23,
									Cover = num,
									ColumnHeight = columnHeight,
									ConcreteGrade = concreteGrade_,
									RebarGrade = rebarGrade_,
									PsiX = 0.8,
									PsiY = 0.8,
									GammaB = ColumnGammaB,
									BarDiameter = 18.0,
									Nx = 2,
									Ny = 2
								};
								List<ColumnComboForce> list18 = new List<ColumnComboForce>();
								foreach (HtColumn item18 in list17)
								{
									if (KikcCaBGrhW.TryGetValue(item18.Id, out var value4))
									{
										list18.AddRange(value4);
									}
								}
								bool flag3 = flag2 && (!(num22 <= num20 + 5.0) || num23 > num21 + 5.0);
								int? nullable_ = ((!flag2 || flag3 || num18 < 4) ? ((int?)null) : new int?(num18));
								int? nullable_2 = ((flag2 && !flag3 && num19 >= 10) ? new int?(num19) : ((int?)null));
								oOqNYEUXGrj(rectColumnSection2, list18, out var _, out var _, nullable_, nullable_2);
								int nx = rectColumnSection2.Nx;
								int ny = rectColumnSection2.Ny;
								int num27 = (int)rectColumnSection2.BarDiameter;
								num25 = 2 * (nx + ny) - 4;
								num26 = num27;
								foreach (HtColumn item19 in list17)
								{
									item19.RebarNx = nx;
									item19.RebarNy = ny;
									item19.RebarDiameter = num27;
									item19.IsDesigned = true;
								}
							}
							foreach (HtColumn item20 in list16)
							{
								int num28 = ((item20.RebarDiameter < 10) ? 18 : item20.RebarDiameter);
								int num29 = ((item20.RebarNx < 2) ? 2 : item20.RebarNx);
								int num30 = ((item20.RebarNy < 2) ? 2 : item20.RebarNy);
								int num31 = 2 * (num29 + num30) - 4;
								if (num31 > num25)
								{
									num25 = num31;
								}
								if (num28 > num26)
								{
									num26 = num28;
								}
								double columnHeight2 = Math.Max(1000.0, item20.L * 1000.0);
								RectColumnSection lH0bRJmNir0TehZsfJSF_ = new RectColumnSection
								{
									Cx = num22,
									Cy = num23,
									Cover = num,
									ColumnHeight = columnHeight2,
									ConcreteGrade = concreteGrade_,
									RebarGrade = rebarGrade_,
									PsiX = 0.8,
									PsiY = 0.8,
									GammaB = ColumnGammaB,
									BarDiameter = num28,
									Nx = num29,
									Ny = num30
								};
								List<InteractionCurvePoint> list_2 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: true);
								List<InteractionCurvePoint> list_3 = ColumnCapacityCalculator.wG6mjfblYxh(lH0bRJmNir0TehZsfJSF_, bool_0: false);
								List<ColumnComboForce> list19 = (KikcCaBGrhW.TryGetValue(item20.Id, out var value5) ? value5 : new List<ColumnComboForce>());
								List<ColumnComboForce> list20 = list19.Where((ColumnComboForce c) => !(c.Station <= 0.01) || c.Combo.IndexOf("(Top", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
								List<ColumnComboForce> list21 = list19.Where((ColumnComboForce c) => !(c.Station > 0.01) || c.Combo.IndexOf("(Bot", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
								if (list20.Count == 0)
								{
									list20 = list19;
								}
								if (list21.Count == 0)
								{
									list21 = list19;
								}
								ColumnComboForce columnComboForce = null;
								double num32 = double.MaxValue;
								foreach (ColumnComboForce item21 in list20)
								{
									ColumnCheckResult columnCheckResult = ColumnCapacityCalculator.d5umj5y594B(lH0bRJmNir0TehZsfJSF_, item21, list_2, list_3);
									if (columnCheckResult.FS < num32)
									{
										num32 = columnCheckResult.FS;
										columnComboForce = item21;
									}
								}
								ColumnComboForce columnComboForce2 = null;
								double num33 = double.MaxValue;
								foreach (ColumnComboForce item22 in list21)
								{
									ColumnCheckResult columnCheckResult2 = ColumnCapacityCalculator.d5umj5y594B(lH0bRJmNir0TehZsfJSF_, item22, list_2, list_3);
									if (columnCheckResult2.FS < num33)
									{
										num33 = columnCheckResult2.FS;
										columnComboForce2 = item22;
									}
								}
								if (num32 == double.MaxValue)
								{
									num32 = 1.0;
								}
								if (num33 == double.MaxValue)
								{
									num33 = 1.0;
								}
								num32 = Math.Round(num32, 2);
								num33 = Math.Round(num33, 2);
								double num34 = Math.Min(num32, num33);
								double num35 = (double)num31 * (Math.PI * (double)num28 * (double)num28 / 400.0);
								double num36 = num35 * 100.0 / (num22 * num23) * 100.0;
								bool flag4 = num36 <= num3;
								string text5 = $"{num31}d{num28}";
								string text6 = $"{num29}x{num30}";
								string text7 = text5 + " (" + text6 + ")";
								List<string> availableRebarOptions = u7rNYqIsihO(num22, num23, num, text7);
								item20.SafetyFactor = num34;
								item20.AsRequiredCm2 = num35;
								item20.IsDesigned = true;
								ColumnComboForce columnComboForce3 = ((num32 > num33) ? columnComboForce2 : columnComboForce);
								bool flag5 = (num32 >= num2) & flag4;
								bool flag6 = (num33 >= num2) & flag4;
								bool flag7 = flag5 & flag6;
								string governingCombo = ((columnComboForce == null) ? "-" : columnComboForce.Combo);
								double axialN = ((columnComboForce == null) ? 0.0 : Math.Round(0.0 - columnComboForce.P_kN, 1));
								double momentMx = ((columnComboForce == null) ? 0.0 : Math.Round(Math.Abs(columnComboForce.M22_kNm), 1));
								double momentMy = ((columnComboForce == null) ? 0.0 : Math.Round(Math.Abs(columnComboForce.M33_kNm), 1));
								string governingCombo2 = ((columnComboForce2 != null) ? columnComboForce2.Combo : "-");
								double axialN2 = ((columnComboForce2 != null) ? Math.Round(0.0 - columnComboForce2.P_kN, 1) : 0.0);
								double momentMx2 = ((columnComboForce2 == null) ? 0.0 : Math.Round(Math.Abs(columnComboForce2.M22_kNm), 1));
								double momentMy2 = ((columnComboForce2 != null) ? Math.Round(Math.Abs(columnComboForce2.M33_kNm), 1) : 0.0);
								ColumnDesignRow columnDesignRow2 = new ColumnDesignRow
								{
									GroupName = item20.GroupName,
									ElementName = item20.Name,
									Story = item20.Story,
									Section = item20.SectionDisplay,
									ColumnRole = item20.ColumnRole,
									WidthMm = num22,
									DepthMm = num23,
									Height = Math.Round(item20.L, 2),
									RevitId = item20.RevitId,
									ColumnId = item20.Id,
									StationName = "Top",
									GoverningCombo = governingCombo,
									AxialN = axialN,
									MomentMx = momentMx,
									MomentMy = momentMy,
									ShearVx = ((columnComboForce == null) ? 0.0 : Math.Round(Math.Abs(columnComboForce.V2_kN), 1)),
									ShearVy = ((columnComboForce != null) ? Math.Round(Math.Abs(columnComboForce.V3_kN), 1) : 0.0),
									Vmax = ((columnComboForce == null) ? 0.0 : Math.Round(Math.Max(Math.Abs(columnComboForce.V2_kN), Math.Abs(columnComboForce.V3_kN)), 1)),
									StirrupAsw = "d8 a100/200",
									RebarChosenCol = text5,
									PatternNxNy = text6,
									BarDiameter = num28,
									TotalSteelArea = Math.Round(num35, 2),
									RatioMu = $"{num36:F2}%",
									SafetyFactorFS = num32,
									IsManualOverride = item20.IsManualOverride,
									AvailableRebarOptions = availableRebarOptions,
									Status = (flag5 ? "PASS" : "TĂNG TIẾT DIỆN"),
									Note = (flag5 ? ((!item20.IsManualOverride) ? "Đạt khả năng chịu lực" : "Đạt khả năng chịu lực (Khóa tay)") : (flag4 ? $"FS={num32:F2} < {num2:F2}. Cần tăng kích thước cột." : $"Hàm lượng μ={num36:F2}% > {num3:F1}%. Cần tăng kích thước cột."))
								};
								columnDesignRow2.LO3NQ2KfCZS(text7);
								columnDesignRow2.OnManualRebarSelected = HHgNYdKem7M;
								ColumnCheckReportBuilder.M4kNK5HU9dm(columnDesignRow2, null, rb, rs, rbt);
								columnDesignRow2.SafetyFactorFS = num32;
								columnDesignRow2.Status = (flag5 ? "PASS" : "TĂNG TIẾT DIỆN");
								RsocCgxFrgp.Add(columnDesignRow2);
								ColumnDesignRow columnDesignRow3 = new ColumnDesignRow
								{
									GroupName = item20.GroupName,
									ElementName = item20.Name,
									Story = item20.Story,
									Section = item20.SectionDisplay,
									ColumnRole = item20.ColumnRole,
									WidthMm = num22,
									DepthMm = num23,
									Height = Math.Round(item20.L, 2),
									RevitId = item20.RevitId,
									ColumnId = item20.Id,
									StationName = "Bot",
									GoverningCombo = governingCombo2,
									AxialN = axialN2,
									MomentMx = momentMx2,
									MomentMy = momentMy2,
									ShearVx = ((columnComboForce2 != null) ? Math.Round(Math.Abs(columnComboForce2.V2_kN), 1) : 0.0),
									ShearVy = ((columnComboForce2 != null) ? Math.Round(Math.Abs(columnComboForce2.V3_kN), 1) : 0.0),
									Vmax = ((columnComboForce2 == null) ? 0.0 : Math.Round(Math.Max(Math.Abs(columnComboForce2.V2_kN), Math.Abs(columnComboForce2.V3_kN)), 1)),
									StirrupAsw = "d8 a100/200",
									RebarChosenCol = text5,
									PatternNxNy = text6,
									BarDiameter = num28,
									TotalSteelArea = Math.Round(num35, 2),
									RatioMu = $"{num36:F2}%",
									SafetyFactorFS = num33,
									IsManualOverride = item20.IsManualOverride,
									AvailableRebarOptions = availableRebarOptions,
									Status = (flag6 ? "PASS" : "TĂNG TIẾT DIỆN"),
									Note = ((!flag6) ? ((!flag4) ? $"Hàm lượng μ={num36:F2}% > {num3:F1}%. Cần tăng kích thước cột." : $"FS={num33:F2} < {num2:F2}. Cần tăng kích thước cột.") : (item20.IsManualOverride ? "Đạt khả năng chịu lực (Khóa tay)" : "Đạt khả năng chịu lực"))
								};
								columnDesignRow3.LO3NQ2KfCZS(text7);
								columnDesignRow3.OnManualRebarSelected = HHgNYdKem7M;
								ColumnCheckReportBuilder.M4kNK5HU9dm(columnDesignRow3, null, rb, rs, rbt);
								columnDesignRow3.SafetyFactorFS = num33;
								columnDesignRow3.Status = ((!flag6) ? "TĂNG TIẾT DIỆN" : "PASS");
								RsocCgxFrgp.Add(columnDesignRow3);
								ColumnDesignRow columnDesignRow4 = ((columnDesignRow2.StirrupBranches < columnDesignRow3.StirrupBranches) ? columnDesignRow3 : columnDesignRow2);
								item20.StirrupAsw = columnDesignRow4.StirrupAsw;
								item20.StirrupBranches = columnDesignRow4.StirrupBranches;
								item20.StirrupDiameter = (int)columnDesignRow4.StirrupDiameter;
								item20.StirrupSpacingSupport = columnDesignRow4.StirrupSpacingSupport;
								item20.StirrupSpacingSpan = columnDesignRow4.StirrupSpacingSpan;
								item20.StirrupRecommendation = columnDesignRow4.StirrupRecommendation;
								double axialN3 = ((columnComboForce3 != null) ? Math.Round(0.0 - columnComboForce3.P_kN, 1) : 0.0);
								double momentM = ((columnComboForce3 == null) ? 0.0 : Math.Abs(columnComboForce3.M33_kNm));
								double momentM2 = ((columnComboForce3 != null) ? Math.Abs(columnComboForce3.M22_kNm) : 0.0);
								string governingCombo3 = ((columnComboForce3 != null) ? $"{columnComboForce3.Combo} (FS={num34:F2})" : $"FS={num34:F2}");
								RebarDemands.Add(new DesignSummaryRow
								{
									ElementType = "COLUMN",
									ElementName = item20.Name,
									Story = item20.Story,
									Section = item20.SectionDisplay,
									RevitId = item20.RevitId,
									AxialN = axialN3,
									MomentM3 = momentM,
									MomentM2 = momentM2,
									RebarChosenCol = text5,
									TotalSteelArea = Math.Round(num35, 2),
									RatioMu = $"{num36:F2}%",
									SafetyFactorFS = num34,
									GoverningCombo = governingCombo3,
									DeflectionDisplay = "-",
									CrackDisplay = "-",
									Status = ((!flag7) ? "TĂNG TIẾT DIỆN" : "PASS"),
									StirrupAsw = columnDesignRow4.StirrupAsw
								});
								num4++;
							}
							if (num25 >= 4 && num26 >= 10)
							{
								flag2 = true;
								num18 = num25;
								num19 = num26;
								num20 = num22;
								num21 = num23;
							}
						}
					}
				}
				wrTNdo3OIUs();
				zoMNYY5jEf2();
				lfrNYwu8I65();
				jKFNpoBPqpK();
				vR1NY6jf9sT();
				StatusMessage = $"Da kiem toan cot thep cho {num4} cot ({list10.Count} nhom, kiem tra 100% to hop ULS thanh phan).";
				ActiveDockTab = "rebar";
				ActiveRebarSubTab = "column";
				IsBottomDockExpanded = true;
				OnPropertyChanged("ColumnRebarResults");
				OnPropertyChanged("RebarDemands");
				DCkcHtDjxdb?.Invoke();
				return;
			}
			finally
			{
				if (bool_110)
				{
					IsCalculatingRebar = false;
					oi7NF5eHLAc();
				}
			}
		}
		StatusMessage = "Chua co ket qua FEM hop le hoac khong co cot de tinh toan thep.";
	}

	private static bool L5ONdVhh1Sg(HtSlab? htSlab_1)
	{
		if (htSlab_1 == null || htSlab_1.IsPureOpening || !(htSlab_1.Thickness > 0.001))
		{
			return false;
		}
		if (string.IsNullOrWhiteSpace(htSlab_1.Name) || !htSlab_1.Name.Trim().StartsWith("OP", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public int rowNdnPTXjd(bool bool_110 = false)
	{
		List<HtSlab> list = Engine.Slabs.Where(L5ONdVhh1Sg).ToList();
		if (list.Count == 0)
		{
			return 0;
		}
		if (bool_110)
		{
			Engine.DesignStrips.Clear();
		}
		int num = ((Engine.DesignStrips.Count <= 0) ? 1 : (Engine.DesignStrips.Max((SlabDesignStrip s) => s.Id) + 1));
		int num2 = 0;
		foreach (IGrouping<int, HtSlab> item in from s in list
			group s by s.Story into g
			orderby g.Key
			select g)
		{
			int lDKGyoalvTy = item.Key;
			if (!bool_110 && Engine.DesignStrips.Any((SlabDesignStrip d) => d.Story == lDKGyoalvTy))
			{
				continue;
			}
			if (bool_110)
			{
				Engine.DesignStrips.RemoveAll((SlabDesignStrip d) => d.Story == lDKGyoalvTy);
			}
			List<HtSlab> list2 = item.ToList();
			for (int num3 = 0; num3 < list2.Count; num3++)
			{
				HtSlab htSlab = list2[num3];
				double num4;
				double num5;
				double num6;
				double num7;
				if (htSlab.Boundary == null || htSlab.Boundary.Count < 3)
				{
					num4 = Math.Min(htSlab.X1, htSlab.X2);
					num5 = Math.Max(htSlab.X1, htSlab.X2);
					num6 = Math.Min(htSlab.Y1, htSlab.Y2);
					num7 = Math.Max(htSlab.Y1, htSlab.Y2);
				}
				else
				{
					num4 = htSlab.Boundary.Min((HtVec p) => p.X);
					num5 = htSlab.Boundary.Max((HtVec p) => p.X);
					num6 = htSlab.Boundary.Min((HtVec p) => p.Y);
					num7 = htSlab.Boundary.Max((HtVec p) => p.Y);
				}
				if (Math.Abs(num5 - num4) >= 0.1 && !(Math.Abs(num7 - num6) < 0.1))
				{
					double num8 = (num4 + num5) * 0.5;
					double num9 = (num6 + num7) * 0.5;
					string text = ((!string.IsNullOrEmpty(htSlab.Name)) ? htSlab.Name : $"T{lDKGyoalvTy}_S{num3 + 1}");
					double thickness = Math.Round(((!(htSlab.Thickness <= 0.001)) ? htSlab.Thickness : 0.12) * 1000.0, 1);
					Engine.DesignStrips.Add(new SlabDesignStrip
					{
						Id = num++,
						Name = "MSA_" + text,
						Story = lDKGyoalvTy,
						Layer = "A",
						StripType = "Middle",
						StartX = num4,
						StartY = num9,
						EndX = num5,
						EndY = num9,
						WidthLeft = 0.5,
						WidthRight = 0.5,
						Thickness = thickness
					});
					Engine.DesignStrips.Add(new SlabDesignStrip
					{
						Id = num++,
						Name = "MSB_" + text,
						Story = lDKGyoalvTy,
						Layer = "B",
						StripType = "Middle",
						StartX = num8,
						StartY = num6,
						EndX = num8,
						EndY = num7,
						WidthLeft = 0.5,
						WidthRight = 0.5,
						Thickness = thickness
					});
					num2 += 2;
				}
			}
		}
		foreach (SlabDesignStrip FLmGyACASav in Engine.DesignStrips)
		{
			if (FLmGyACASav.Thickness <= 30.0)
			{
				double mK5GyYUC3Zl = (FLmGyACASav.StartX + FLmGyACASav.EndX) * 0.5;
				double V6IGydZ8KdK = (FLmGyACASav.StartY + FLmGyACASav.EndY) * 0.5;
				HtSlab htSlab2 = list.FirstOrDefault((HtSlab s) => s.Story == FLmGyACASav.Story && HFFNYoyvPeb(mK5GyYUC3Zl, V6IGydZ8KdK, s, 0.25)) ?? list.FirstOrDefault((HtSlab s) => s.Story == FLmGyACASav.Story);
				if (htSlab2 != null && htSlab2.Thickness > 0.001)
				{
					FLmGyACASav.Thickness = Math.Round(htSlab2.Thickness * 1000.0, 1);
				}
			}
		}
		if (num2 > 0 && Engine.ShellMesh.Any((HtShellQuad q) => !q.IsWall))
		{
			Engine.F6JN55VFkam();
		}
		return num2;
	}

	private HtFemEngine BXlNdsElkWk()
	{
		HtFemEngine htFemEngine = new HtFemEngine();
		htFemEngine.MeshSize = Engine.MeshSize;
		htFemEngine.MeshMethod = Engine.MeshMethod;
		htFemEngine.MeshOrthogonalBay = Engine.MeshOrthogonalBay;
		htFemEngine.MeshUseEmitters = Engine.MeshUseEmitters;
		htFemEngine.MeshEmitterH0 = Engine.MeshEmitterH0;
		htFemEngine.MeshGrowthQ = Engine.MeshGrowthQ;
		htFemEngine.MeshPreferQuad = Engine.MeshPreferQuad;
		htFemEngine.MeshConforming = Engine.MeshConforming;
		htFemEngine.MeshSmoothing = Engine.MeshSmoothing;
		htFemEngine.SlabDistributionMode = HtSlabDistributionMode.FemShell;
		htFemEngine.SlabRebarConfig = Engine.SlabRebarConfig;
		htFemEngine.Nodes.AddRange(Engine.Nodes);
		htFemEngine.Columns.AddRange(Engine.Columns);
		htFemEngine.Beams.AddRange(Engine.Beams);
		htFemEngine.Slabs.AddRange(Engine.Slabs);
		htFemEngine.Walls.AddRange(Engine.Walls);
		htFemEngine.Diaphragms.AddRange(Engine.Diaphragms);
		htFemEngine.StoryDiaphragmLoads.AddRange(Engine.StoryDiaphragmLoads);
		htFemEngine.NoneAreas.AddRange(Engine.NoneAreas);
		htFemEngine.PortalFrames.AddRange(Engine.PortalFrames);
		htFemEngine.Levels.AddRange(Engine.Levels);
		htFemEngine.Grids.AddRange(Engine.Grids);
		htFemEngine.Sections.AddRange(Engine.Sections);
		htFemEngine.Materials.AddRange(Engine.Materials);
		htFemEngine.RevitLoadCases.AddRange(Engine.RevitLoadCases);
		htFemEngine.RevitCombinations.AddRange(Engine.RevitCombinations);
		htFemEngine.DesignStrips.AddRange(Engine.DesignStrips);
		return htFemEngine;
	}

	public void ogRNdHUVnIw()
	{
		if (!HasValidResults && Engine.CaseResultsCache.Count > 0)
		{
			HasValidResults = true;
		}
		if (!HasValidResults)
		{
			StatusMessage = "Chua co ket qua FEM hop le de tinh toan thep san.";
			return;
		}
		SelectedRebarDemand = null;
		foreach (DesignSummaryRow item13 in RebarDemands.Where((DesignSummaryRow r) => r.ElementType == "SLAB").ToList())
		{
			RebarDemands.Remove(item13);
		}
		SlabRebarResults.Clear();
		if (Engine.SlabRebarConfig != null)
		{
			Engine.SlabRebarConfig.BotDiameter = SlabBotDiameter;
			Engine.SlabRebarConfig.BotSpacing = SlabBotSpacing;
			Engine.SlabRebarConfig.AutoBotRebar = IsSlabAutoBotRebar;
			Engine.SlabRebarConfig.TopDiameter = SlabTopDiameter;
			Engine.SlabRebarConfig.TopSpacing = SlabTopSpacing;
			Engine.SlabRebarConfig.AutoTopRebar = IsSlabAutoTopRebar;
			if (Engine.SlabRebarConfig.CoverTop <= 0.0 && !(UnifiedCoverConfig.SlabTopCover <= 0.0))
			{
				Engine.SlabRebarConfig.CoverTop = UnifiedCoverConfig.SlabTopCover;
			}
			if (!(Engine.SlabRebarConfig.CoverBot > 0.0) && UnifiedCoverConfig.SlabBotCover > 0.0)
			{
				Engine.SlabRebarConfig.CoverBot = UnifiedCoverConfig.SlabBotCover;
			}
		}
		rowNdnPTXjd();
		List<string> list = (from c in SlabDesignCombos
			where c.IsSelected
			select c.Name).ToList();
		if (list.Count == 0)
		{
			string text = ((!string.IsNullOrEmpty(SelectedSlabUlsCombo)) ? SelectedSlabUlsCombo : A2oclPX9UJK);
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
			else
			{
				list.Add("UCOMBO1");
			}
		}
		foreach (string IikGyzYU17D in list)
		{
			if (!Engine.CaseResultsCache.ContainsKey(IikGyzYU17D) && (Engine.RevitCombinations.Any((HtRevitLoadCombination c) => c.Name.Equals(IikGyzYU17D, StringComparison.OrdinalIgnoreCase)) || (Engine.FemModel != null && Engine.FemModel.Combinations.ContainsKey(IikGyzYU17D))))
			{
				try
				{
					HtFemAnalysisRunner.tpmN8YRlftp(Engine, IikGyzYU17D);
				}
				catch
				{
				}
			}
		}
		List<string> list2 = (from c in SlabSlsCombos
			where c.IsSelected
			select c.Name).ToList();
		if (list2.Count == 0 && !string.IsNullOrEmpty(SelectedSlabSlsCombo))
		{
			list2.Add(SelectedSlabSlsCombo);
		}
		if (list2.Count == 0)
		{
			HtRevitLoadCombination htRevitLoadCombination = Engine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase));
			if (htRevitLoadCombination != null)
			{
				list2.Add(htRevitLoadCombination.Name);
			}
		}
		foreach (string NDNGSnbQfex in list2)
		{
			if (!Engine.CaseResultsCache.ContainsKey(NDNGSnbQfex) && (Engine.RevitCombinations.Any((HtRevitLoadCombination c) => c.Name.Equals(NDNGSnbQfex, StringComparison.OrdinalIgnoreCase)) || (Engine.FemModel != null && Engine.FemModel.Combinations.ContainsKey(NDNGSnbQfex))))
			{
				try
				{
					HtFemAnalysisRunner.tpmN8YRlftp(Engine, NDNGSnbQfex);
				}
				catch
				{
				}
			}
		}
		string text2 = ((!string.IsNullOrEmpty(SelectedSlabShortTermCombo)) ? SelectedSlabShortTermCombo : null);
		string text3 = (string.IsNullOrEmpty(SelectedSlabLongTermCombo) ? null : SelectedSlabLongTermCombo);
		if (string.IsNullOrEmpty(text2))
		{
			text2 = list2.FirstOrDefault((string c) => c.IndexOf("DH", StringComparison.OrdinalIgnoreCase) < 0 && c.IndexOf("LONG", StringComparison.OrdinalIgnoreCase) < 0) ?? list2.FirstOrDefault() ?? SelectedSlabSlsCombo ?? "TTTX_TTTT";
		}
		if (!string.IsNullOrEmpty(text3))
		{
			goto IL_0326;
		}
		object obj3 = list2.FirstOrDefault((string c) => c.IndexOf("DH", StringComparison.OrdinalIgnoreCase) >= 0 || c.IndexOf("LONG", StringComparison.OrdinalIgnoreCase) >= 0);
		if (obj3 == null)
		{
			HtRevitLoadCombination? htRevitLoadCombination2 = Engine.RevitCombinations.FirstOrDefault((HtRevitLoadCombination c) => c.Name.IndexOf("DH", StringComparison.OrdinalIgnoreCase) >= 0 || c.Name.IndexOf("LONG", StringComparison.OrdinalIgnoreCase) >= 0);
			if (htRevitLoadCombination2 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = htRevitLoadCombination2.Name;
				if (obj3 != null)
				{
					goto IL_1fff;
				}
			}
			obj3 = "TTTX_TTDH";
		}
		goto IL_1fff;
		IL_1fff:
		text3 = (string)obj3;
		goto IL_0326;
		IL_0503:
		object obj4;
		string text4 = (string)obj4;
		ConcreteGrade concreteGrade_;
		if (text4.IndexOf("B30", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (text4.IndexOf("B35", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (text4.IndexOf("B20", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text4.IndexOf("B15", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						concreteGrade_ = ConcreteGrade.B15;
					}
				}
				else
				{
					concreteGrade_ = ConcreteGrade.B20;
				}
			}
			else
			{
				concreteGrade_ = ConcreteGrade.B35;
			}
		}
		else
		{
			concreteGrade_ = ConcreteGrade.B30;
		}
		int num = 0;
		Dictionary<int, (double, double, double, double, double, double, string, string, string, string, double, double, double, List<StripSpanResult>, List<StripStationResult>)> dictionary;
		Dictionary<int, (double, double, double)> dictionary2;
		Dictionary<int, (double, double, double)> dictionary3;
		RebarGrade rebarGrade_;
		foreach (SlabDesignStrip designStrip in Engine.DesignStrips)
		{
			if (!dictionary.TryGetValue(designStrip.Id, out var value))
			{
				continue;
			}
			designStrip.MnegStart = value.Item1;
			designStrip.MposMid = value.Item2;
			designStrip.MnegEnd = value.Item3;
			designStrip.AsTopStart = value.Item4;
			designStrip.AsBotMid = value.Item5;
			designStrip.AsTopEnd = value.Item6;
			designStrip.RebarTopStart = value.Item7;
			designStrip.RebarBotMid = value.Item8;
			designStrip.RebarTopEnd = value.Item9;
			designStrip.FsTopStart = value.Item11;
			designStrip.FsBotMid = value.Item12;
			designStrip.FsTopEnd = value.Item13;
			designStrip.Spans = value.Item14;
			designStrip.Extrema = value.Item15;
			double mmax = Math.Max(Math.Abs(designStrip.MnegStart), Math.Max(designStrip.MposMid, Math.Abs(designStrip.MnegEnd)));
			double num2 = Math.Max(80.0, (designStrip.Thickness <= 30.0) ? 120.0 : designStrip.Thickness);
			double num3 = Math.Max(200.0, designStrip.TotalWidth * 1000.0);
			double val = 3000.0;
			if (designStrip.Spans == null || designStrip.Spans.Count <= 0)
			{
				double num4 = designStrip.EndX - designStrip.StartX;
				double num5 = designStrip.EndY - designStrip.StartY;
				double num6 = Math.Sqrt(num4 * num4 + num5 * num5) * 1000.0;
				if (!(num6 <= 500.0))
				{
					val = num6;
				}
			}
			else
			{
				double num7 = designStrip.Spans.Max((StripSpanResult s) => s.Length) * 1000.0;
				if (num7 > 500.0)
				{
					val = num7;
				}
			}
			val = Math.Max(1000.0, Math.Min(15000.0, val));
			double num8 = Engine.SlabRebarConfig?.CoverTop ?? 20.0;
			double num9 = Engine.SlabRebarConfig?.CoverBot ?? 20.0;
			double double_ = Math.Max(0.5, designStrip.TotalWidth);
			double num10 = SlabStripStrengthChecker.fR2NKy8wU38(designStrip.RebarTopStart, double_);
			if (!(num10 > 0.0))
			{
				num10 = Math.Max(designStrip.AsTopStart, designStrip.AsTopEnd);
			}
			if (!(num10 > 0.0))
			{
				num10 = Math.Max(0.5, num3 * num2 * 0.001 / 100.0);
			}
			double num11 = SlabStripStrengthChecker.fR2NKy8wU38(designStrip.RebarBotMid, double_);
			if (!(num11 > 0.0))
			{
				num11 = designStrip.AsBotMid;
			}
			if (!(num11 > 0.0))
			{
				num11 = Math.Max(0.5, num3 * num2 * 0.001 / 100.0);
			}
			double longitudinalBarDiameter = Xg4NFkB36cZ(designStrip.RebarTopStart, 10.0);
			double longitudinalBarDiameter2 = Xg4NFkB36cZ(designStrip.RebarBotMid, 10.0);
			double num12 = 0.0;
			double num13 = 0.0;
			if (dictionary2.TryGetValue(designStrip.Id, out var value2))
			{
				num12 = Math.Max(value2.Item1, value2.Item3);
				num13 = value2.Item2;
			}
			if (!(num12 > 0.0))
			{
				num12 = Math.Max(0.1, Math.Max(Math.Abs(designStrip.MnegStart), Math.Abs(designStrip.MnegEnd)) * 0.75);
			}
			if (!(num13 > 0.0))
			{
				num13 = Math.Max(0.1, designStrip.MposMid * 0.75);
			}
			double num14 = 0.0;
			double num15 = 0.0;
			if (dictionary3.TryGetValue(designStrip.Id, out var value3))
			{
				num14 = Math.Max(value3.Item1, value3.Item3);
				num15 = value3.Item2;
			}
			if (!(num14 > 0.0))
			{
				num14 = Math.Max(0.1, num12 * 0.65);
			}
			if (!(num15 > 0.0))
			{
				num15 = Math.Max(0.1, num13 * 0.65);
			}
			CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(new BeamDesignInput
			{
				Width = num3,
				Height = num2,
				Cover = num8,
				SpanLength = val,
				MomentServiceS = num12,
				MomentServiceL = num14,
				ConcreteGrade = concreteGrade_,
				LongitudinalRebarGrade = rebarGrade_,
				LongitudinalBarDiameter = longitudinalBarDiameter,
				CrackLimitShort = 0.4,
				CrackLimitLong = 0.3
			}, num10, Math.Max(num11 * 0.35, 0.5), num8, num9);
			CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(new BeamDesignInput
			{
				Width = num3,
				Height = num2,
				Cover = num9,
				SpanLength = val,
				MomentServiceS = num13,
				MomentServiceL = num15,
				ConcreteGrade = concreteGrade_,
				LongitudinalRebarGrade = rebarGrade_,
				LongitudinalBarDiameter = longitudinalBarDiameter2,
				CrackLimitShort = 0.4,
				CrackLimitLong = 0.3
			}, num11, Math.Max(num10 * 0.35, 0.5), num9, num8);
			double value4 = Math.Max(crackCheckResult.AcrcShort, crackCheckResult2.AcrcShort);
			double value5 = Math.Max(crackCheckResult.AcrcLong, crackCheckResult2.AcrcLong);
			bool flag = (!(crackCheckResult.AcrcShort > 0.405) && crackCheckResult.AcrcLong <= 0.305) & (!(crackCheckResult2.AcrcShort > 0.405) && crackCheckResult2.AcrcLong <= 0.305);
			string crackTopDisplay = $"{crackCheckResult.AcrcShort:F2} / {crackCheckResult.AcrcLong:F2}";
			string crackBotDisplay = $"{crackCheckResult2.AcrcShort:F2} / {crackCheckResult2.AcrcLong:F2}";
			string crackDisplay = $"{value4:F2}/{value5:F2} mm (≤0.4/0.3)";
			double num16 = 0.0;
			double num17 = val / 200.0;
			bool flag2 = true;
			try
			{
				ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
				RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
				int num18 = 6;
				double num19 = val / 6.0;
				double[] array = new double[7];
				double[] array2 = new double[7];
				double[] array3 = new double[7];
				SectionRebarArea[] array4 = new SectionRebarArea[7];
				double num20 = Math.Abs(designStrip.MnegStart) * 0.75;
				double num21 = Math.Abs(designStrip.MnegEnd) * 0.75;
				if (!(num20 > 0.0))
				{
					num20 = num12;
				}
				if (!(num21 > 0.0))
				{
					num21 = num12;
				}
				double num22 = num20 * 0.65;
				double num23 = num21 * 0.65;
				double num24 = num13 + 0.5 * (num20 + num21);
				double num25 = num15 + 0.5 * (num22 + num23);
				for (int num26 = 0; num26 <= num18; num26++)
				{
					double num27 = (array[num26] = (double)num26 * num19);
					double num28 = ((val <= 0.0) ? 0.0 : (num27 / val));
					double num29 = (0.0 - num20) * (1.0 - num28) - num21 * num28 + 4.0 * num24 * num28 * (1.0 - num28);
					double num30 = (0.0 - num22) * (1.0 - num28) - num23 * num28 + 4.0 * num25 * num28 * (1.0 - num28);
					array2[num26] = num29;
					array3[num26] = num30;
					bool flag3 = num26 == 0 || num26 == num18 || num28 <= 0.2 || num28 >= 0.8;
					array4[num26] = new SectionRebarArea
					{
						As_tension = ((!flag3) ? num11 : num10) * 100.0,
						As_compress = ((!flag3) ? num10 : num11) * 100.0,
						a = (flag3 ? num8 : num9),
						a_prime = (flag3 ? num9 : num8)
					};
				}
				DeflectionResult rX5HZKjhddnLFD5y5nb3 = TinhDamTCVNBeamDeflectionCalculator.Calculate(new DeflectionInput
				{
					Rb = concrete.Rb,
					Rbt_ser = concrete.RbtSer,
					Eb = concrete.Eb,
					Rb_ser = concrete.Rbn,
					PhiB = concrete.PhiCreep,
					Es = b05F6bjIu0jYBC0XB7u3.Es,
					b = num3,
					h = num2,
					L = val,
					NSections = num18,
					M_nh = array2,
					M_dh = array3,
					X_pos = array,
					Rebar = array4
				});
				if (rX5HZKjhddnLFD5y5nb3.IsOk && !(rX5HZKjhddnLFD5y5nb3.Deflection <= 0.0))
				{
					num16 = rX5HZKjhddnLFD5y5nb3.Deflection;
					num17 = rX5HZKjhddnLFD5y5nb3.DeflectionLimit;
					flag2 = rX5HZKjhddnLFD5y5nb3.IsOk;
				}
				else
				{
					BeamDeflectionResult beamDeflectionResult2 = BeamDeflectionCalculator.Calculate(new BeamDesignInput
					{
						Width = num3,
						Height = num2,
						Cover = num9,
						SpanLength = val,
						MomentServiceS = num13,
						MomentServiceL = num15,
						ConcreteGrade = concreteGrade_,
						LongitudinalRebarGrade = rebarGrade_,
						BoundaryCondition = BeamBoundaryCondition.ContinuousBeam
					}, num11);
					num16 = beamDeflectionResult2.FTotal;
					num17 = beamDeflectionResult2.FLimit;
					flag2 = beamDeflectionResult2.IsPass;
				}
			}
			catch
			{
				BeamDeflectionResult beamDeflectionResult3 = BeamDeflectionCalculator.Calculate(new BeamDesignInput
				{
					Width = num3,
					Height = num2,
					Cover = num9,
					SpanLength = val,
					MomentServiceS = num13,
					MomentServiceL = num15,
					ConcreteGrade = concreteGrade_,
					LongitudinalRebarGrade = rebarGrade_,
					BoundaryCondition = BeamBoundaryCondition.ContinuousBeam
				}, num11);
				num16 = beamDeflectionResult3.FTotal;
				num17 = beamDeflectionResult3.FLimit;
				flag2 = beamDeflectionResult3.IsPass;
			}
			string deflectionDisplay = GGtNFabcLuX(num16, num17);
			string status;
			if (!(designStrip.FsTopStart < 1.0) && designStrip.FsBotMid >= 1.0 && designStrip.FsTopEnd >= 1.0)
			{
				if (flag)
				{
					status = ((!flag2) ? "VƯỢT [f]" : "PASS");
				}
				else
				{
					status = "VƯỢT [a_crc]";
				}
			}
			else
			{
				status = "THIẾU THÉP UỐN";
			}
			designStrip.DeflectionVal = num16;
			designStrip.DeflectionLimit = num17;
			designStrip.DeflectionDisplay = deflectionDisplay;
			designStrip.CrackTopVal = crackCheckResult.AcrcShort;
			designStrip.CrackBotVal = crackCheckResult2.AcrcShort;
			designStrip.CrackTopShortVal = crackCheckResult.AcrcShort;
			designStrip.CrackTopLongVal = crackCheckResult.AcrcLong;
			designStrip.CrackBotShortVal = crackCheckResult2.AcrcShort;
			designStrip.CrackBotLongVal = crackCheckResult2.AcrcLong;
			designStrip.CrackLimitShort = 0.4;
			designStrip.CrackLimitLong = 0.3;
			designStrip.CrackTopDisplay = crackTopDisplay;
			designStrip.CrackBotDisplay = crackBotDisplay;
			designStrip.CrackDisplay = crackDisplay;
			designStrip.CrackStatus = ((!flag) ? "CHECK" : "PASS");
			designStrip.CrackShort = $"{value4:F2}mm";
			designStrip.CrackLong = $"{value5:F2}mm";
			designStrip.SpanLengthM = val / 1000.0;
			designStrip.Thickness = num2;
			RebarDemands.Add(new DesignSummaryRow
			{
				ElementType = "SLAB",
				ElementName = designStrip.Name,
				Story = designStrip.Story,
				Section = $"Strip {designStrip.Layer} (W={designStrip.TotalWidth:F2}m)",
				RevitId = designStrip.Id,
				Mmax = mmax,
				AsLeft = designStrip.AsTopStart,
				AsMid = designStrip.AsBotMid,
				AsRight = designStrip.AsTopEnd,
				RebarChosenLeft = ((!string.IsNullOrEmpty(designStrip.RebarTopStart)) ? designStrip.RebarTopStart : "-"),
				RebarChosenMid = ((!string.IsNullOrEmpty(designStrip.RebarBotMid)) ? designStrip.RebarBotMid : "-"),
				RebarChosenRight = ((!string.IsNullOrEmpty(designStrip.RebarTopEnd)) ? designStrip.RebarTopEnd : "-"),
				GoverningCombo = value.Item10,
				DeflectionDisplay = deflectionDisplay,
				CrackDisplay = crackDisplay,
				Status = status,
				StirrupAsw = "-"
			});
			SlabStripDesignResult slabStripDesignResult = new SlabStripDesignResult
			{
				StripName = designStrip.Name,
				Story = designStrip.Story,
				Direction = ((designStrip.Layer == "A") ? "X" : "Y"),
				Width = Math.Round(designStrip.TotalWidth, 2),
				Thickness = num2,
				RevitId = designStrip.Id,
				Mtop = Math.Round(Math.Min(designStrip.MnegStart, designStrip.MnegEnd), 1),
				Mbot = Math.Round(designStrip.MposMid, 1),
				AsTop = Math.Round(Math.Max(designStrip.AsTopStart, designStrip.AsTopEnd), 2),
				AsBot = Math.Round(designStrip.AsBotMid, 2),
				RebarChosenTop = (string.IsNullOrEmpty(designStrip.RebarTopStart) ? "-" : designStrip.RebarTopStart),
				RebarChosenBot = (string.IsNullOrEmpty(designStrip.RebarBotMid) ? "-" : designStrip.RebarBotMid),
				FsTop = Math.Min(designStrip.FsTopStart, designStrip.FsTopEnd),
				FsBot = designStrip.FsBotMid,
				DeflectionVal = num16,
				DeflectionLimit = num17,
				DeflectionDisplay = deflectionDisplay,
				DeflectionStatus = (flag2 ? "PASS" : "CHECK"),
				CrackTopVal = crackCheckResult.AcrcShort,
				CrackBotVal = crackCheckResult2.AcrcShort,
				CrackTopShortVal = crackCheckResult.AcrcShort,
				CrackTopLongVal = crackCheckResult.AcrcLong,
				CrackBotShortVal = crackCheckResult2.AcrcShort,
				CrackBotLongVal = crackCheckResult2.AcrcLong,
				CrackLimitShort = 0.4,
				CrackLimitLong = 0.3,
				CrackTopDisplay = crackTopDisplay,
				CrackBotDisplay = crackBotDisplay,
				CrackDisplay = crackDisplay,
				CrackStatus = (flag ? "PASS" : "CHECK"),
				CrackShort = $"{value4:F2}mm",
				CrackLong = $"{value5:F2}mm",
				SpanLengthM = val / 1000.0,
				AsProvTop = num10,
				AsProvBot = num11,
				GoverningCombo = value.Item10,
				SlsShortTermCombo = text2,
				SlsLongTermCombo = text3,
				Status = status
			};
			ConcreteProperties concrete2 = MaterialPropertyTables.GetConcrete(concreteGrade_);
			RebarProperties b05F6bjIu0jYBC0XB7u4 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
			SlabStripStrengthChecker.jDXNKS0vfmv(slabStripDesignResult, concrete2.Rb, b05F6bjIu0jYBC0XB7u4.Rs, concrete2.RbtSer);
			designStrip.Checklist.Clear();
			foreach (CheckResult item14 in slabStripDesignResult.Checklist)
			{
				designStrip.Checklist.Add(item14);
			}
			SlabRebarResults.Add(slabStripDesignResult);
			num++;
		}
		bool flag4;
		if (!flag4 || num == 0)
		{
			StatusMessage = "Chua co du lieu noi luc phan tu vo san (ShellMesh) de tinh toan dai Strip. Vui long kiem tra tai trong/chieu day san va chay lai RUN FEM SOLVER (F5).";
		}
		else
		{
			StatusMessage = $"Da tinh toan bao cot thep cho {num} dai Design Strip san (ULS + SLS Vong & Nut TCVN 5574:2018).";
		}
		goto IL_0042;
		IL_0042:
		wrTNdo3OIUs();
		lfrNYwu8I65();
		jKFNpoBPqpK();
		vR1NY6jf9sT();
		ActiveDockTab = "rebar";
		ActiveRebarSubTab = "slab";
		IsBottomDockExpanded = true;
		OnPropertyChanged("SlabRebarResults");
		OnPropertyChanged("RebarDemands");
		DCkcHtDjxdb?.Invoke();
		return;
		IL_0326:
		HashSet<string> hashSet = new HashSet<string>(list2, StringComparer.OrdinalIgnoreCase);
		if (!string.IsNullOrEmpty(text2))
		{
			hashSet.Add(text2);
		}
		if (!string.IsNullOrEmpty(text3))
		{
			hashSet.Add(text3);
		}
		foreach (string k3UGSH7wPVW in hashSet)
		{
			if (!Engine.CaseResultsCache.ContainsKey(k3UGSH7wPVW) && (Engine.RevitCombinations.Any((HtRevitLoadCombination c) => c.Name.Equals(k3UGSH7wPVW, StringComparison.OrdinalIgnoreCase)) || (Engine.FemModel != null && Engine.FemModel.Combinations.ContainsKey(k3UGSH7wPVW))))
			{
				try
				{
					HtFemAnalysisRunner.tpmN8YRlftp(Engine, k3UGSH7wPVW);
				}
				catch
				{
				}
			}
		}
		if (Engine.DesignStrips.Count <= 0)
		{
			StatusMessage = "Mo hinh chua co o ban san hoac dai Design Strip de tinh toan thep san.";
			goto IL_0042;
		}
		List<string> list3 = list.Concat(hashSet).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		bool num31 = Engine.Slabs.Any(L5ONdVhh1Sg) && (Engine.SlabDistributionMode == HtSlabDistributionMode.Tributary || list3.Any((string string_104) => !Engine.CaseResultsCache.TryGetValue(string_104, out var value7) || !value7.ShellMesh.Any((HtShellQuad q) => !q.IsWall)));
		HtFemEngine NK7GSUtjuOk = null;
		if (num31)
		{
			try
			{
				NK7GSUtjuOk = BXlNdsElkWk();
				HtFemAnalysisRunner.AwFN5nfovyq(NK7GSUtjuOk);
				foreach (string item15 in list3)
				{
					try
					{
						HtFemAnalysisRunner.tpmN8YRlftp(NK7GSUtjuOk, item15);
					}
					catch
					{
					}
				}
			}
			catch
			{
				NK7GSUtjuOk = null;
			}
		}
		flag4 = false;
		dictionary = new Dictionary<int, (double, double, double, double, double, double, string, string, string, string, double, double, double, List<StripSpanResult>, List<StripStationResult>)>();
		foreach (string item16 in list)
		{
			List<HtShellQuad> list4 = G4McHDMZhC9(item16);
			if (list4 == null || !list4.Any((HtShellQuad q) => !q.IsWall))
			{
				continue;
			}
			flag4 = true;
			Engine.ShellMesh.Clear();
			Engine.ShellMesh.AddRange(list4);
			Engine.F6JN55VFkam();
			foreach (SlabDesignStrip designStrip2 in Engine.DesignStrips)
			{
				if (!dictionary.TryGetValue(designStrip2.Id, out var value6))
				{
					dictionary[designStrip2.Id] = (designStrip2.MnegStart, designStrip2.MposMid, designStrip2.MnegEnd, designStrip2.AsTopStart, designStrip2.AsBotMid, designStrip2.AsTopEnd, designStrip2.RebarTopStart, designStrip2.RebarBotMid, designStrip2.RebarTopEnd, item16, designStrip2.FsTopStart, designStrip2.FsBotMid, designStrip2.FsTopEnd, new List<StripSpanResult>(designStrip2.Spans), new List<StripStationResult>(designStrip2.Extrema));
					continue;
				}
				double item = Math.Min(value6.Item1, designStrip2.MnegStart);
				double item2 = Math.Max(value6.Item2, designStrip2.MposMid);
				double item3 = Math.Min(value6.Item3, designStrip2.MnegEnd);
				double num32 = Math.Max(value6.Item4, designStrip2.AsTopStart);
				double num33 = Math.Max(value6.Item5, designStrip2.AsBotMid);
				double num34 = Math.Max(value6.Item6, designStrip2.AsTopEnd);
				string item4 = ((num32 != designStrip2.AsTopStart) ? value6.Item7 : designStrip2.RebarTopStart);
				string item5 = ((num33 != designStrip2.AsBotMid) ? value6.Item8 : designStrip2.RebarBotMid);
				string item6 = ((num34 != designStrip2.AsTopEnd) ? value6.Item9 : designStrip2.RebarTopEnd);
				double item7 = ((num32 == designStrip2.AsTopStart) ? designStrip2.FsTopStart : value6.Item11);
				double item8 = ((num33 != designStrip2.AsBotMid) ? value6.Item12 : designStrip2.FsBotMid);
				double item9 = ((num34 == designStrip2.AsTopEnd) ? designStrip2.FsTopEnd : value6.Item13);
				double num35 = Math.Max(Math.Abs(value6.Item1), Math.Max(value6.Item2, Math.Abs(value6.Item3)));
				double num36 = Math.Max(Math.Abs(designStrip2.MnegStart), Math.Max(designStrip2.MposMid, Math.Abs(designStrip2.MnegEnd)));
				string item10 = ((num36 <= num35) ? value6.Item10 : item16);
				List<StripSpanResult> item11 = ((num36 <= num35) ? value6.Item14 : new List<StripSpanResult>(designStrip2.Spans));
				List<StripStationResult> item12 = ((num36 <= num35) ? value6.Item15 : new List<StripStationResult>(designStrip2.Extrema));
				dictionary[designStrip2.Id] = (item, item2, item3, num32, num33, num34, item4, item5, item6, item10, item7, item8, item9, item11, item12);
			}

		

	

	
	}
		List<HtShellQuad>? G4McHDMZhC9(string string_104)
		{
			if (Engine.CaseResultsCache.TryGetValue(string_104, out var value7) && value7.ShellMesh.Any((HtShellQuad q) => !q.IsWall))
			{
				return value7.ShellMesh;
			}
			if (NK7GSUtjuOk == null || !NK7GSUtjuOk.CaseResultsCache.TryGetValue(string_104, out var value8) || !value8.ShellMesh.Any((HtShellQuad q) => !q.IsWall))
			{
				return null;
			}
			return value8.ShellMesh;
		}
		dictionary2 = new Dictionary<int, (double, double, double)>();
		dictionary3 = new Dictionary<int, (double, double, double)>();
		List<HtShellQuad> list5 = (string.IsNullOrEmpty(text2) ? null : G4McHDMZhC9(text2));
		if (list5 != null && list5.Count > 0)
		{
			Engine.ShellMesh.Clear();
			Engine.ShellMesh.AddRange(list5);
			Engine.F6JN55VFkam();
			foreach (SlabDesignStrip designStrip3 in Engine.DesignStrips)
			{
				dictionary2[designStrip3.Id] = (Math.Abs(designStrip3.MnegStart), Math.Max(0.05, designStrip3.MposMid), Math.Abs(designStrip3.MnegEnd));
			}
		}
		List<HtShellQuad> list6 = ((!string.IsNullOrEmpty(text3)) ? G4McHDMZhC9(text3) : null);
		if (list6 != null && list6.Count > 0)
		{
			Engine.ShellMesh.Clear();
			Engine.ShellMesh.AddRange(list6);
			Engine.F6JN55VFkam();
			foreach (SlabDesignStrip designStrip4 in Engine.DesignStrips)
			{
				dictionary3[designStrip4.Id] = (Math.Abs(designStrip4.MnegStart), Math.Max(0.05, designStrip4.MposMid), Math.Abs(designStrip4.MnegEnd));
			}
		}
		LCBNY5El4n7(out concreteGrade_, out rebarGrade_);
		HtMaterialDefinition? selectedSlabMaterial = SelectedSlabMaterial;
		if (selectedSlabMaterial != null)
		{
			obj4 = selectedSlabMaterial.Name;
			if (obj4 != null)
			{
				goto IL_0503;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "B25";
		goto IL_0503;
	}

	public void ixENdUG0QCb()
	{
		CalculationTitle = "THIẾT KẾ TOÀN BỘ CỐT THÉP (TCVN 5574:2018)";
		IsCalculatingRebar = true;
		CalculationProgressPercent = 0.0;
		CalculationStatusText = "Bắt đầu tính toán...";
		oi7NF5eHLAc();
		try
		{
			Md9NYt60s7u(bool_110: false);
			bV2NYzNihGQ(bool_110: false);
			if (Engine.DesignStrips.Count > 0 || Engine.Slabs.Any(L5ONdVhh1Sg))
			{
				CalculationStatusText = "Đang thiết kế cốt thép Dải sàn...";
				ogRNdHUVnIw();
			}
			int value = Enumerable.Count(RebarDemands, (DesignSummaryRow r) => r.ElementType == "BEAM");
			int value2 = Enumerable.Count(RebarDemands, (DesignSummaryRow r) => r.ElementType == "COLUMN");
			int value3 = Enumerable.Count(RebarDemands, (DesignSummaryRow r) => r.ElementType == "SLAB");
			StatusMessage = $"Da tinh toan cot thep TCVN 5574:2018 cho {value} dam, {value2} cot, {value3} dai san.";
		}
		finally
		{
			IsCalculatingRebar = false;
			oi7NF5eHLAc();
		}
	}

	public void zOQNdLlfkJE()
	{
		ixENdUG0QCb();
	}

	public void a0BNdCeqR13(int int_17 = 0)
	{
		if (UIDoc != null)
		{
			if (!HasValidResults && Engine.Beams.All((HtBeam b) => string.IsNullOrEmpty(b.RebarTopLeft)) && Engine.Columns.All((HtColumn c) => c.RebarNx <= 2 && c.TotalRebarBars <= 4))
			{
				Md9NYt60s7u(bool_110: false);
				bV2NYzNihGQ(bool_110: false);
			}
			Handler.PushMode = int_17;
			Handler.Request = HtAnalysisRequestId.PushRebarToRevit;
			ExtEvent.Raise();
		}
		else
		{
			StatusMessage = "Không tìm thấy kết nối tài liệu Revit đang mở.";
		}
	}

	public void QUBNdix7Eyd(UIDocument uidocument_1, int int_17)
	{
		if (uidocument_1 == null || uidocument_1.Document == null)
		{
			StatusMessage = "Tài liệu Revit không hợp lệ.";
			return;
		}
		Document document = uidocument_1.Document;
		using Transaction transaction = new Transaction(document, "HT-Analysis Day Thep Vao Revit");
		transaction.Start();
		if (RevitDesignDataPusher.AsJN7emfK5q(document, Engine, int_17, out var string_))
		{
			transaction.Commit();
			StatusMessage = string_;
		}
		else
		{
			transaction.RollBack();
			StatusMessage = string_;
		}
	}

	public void Ef5NdedNF39()
	{
		if (SelectedBeamChainMappingGroup == null || !(SelectedBeamChainMappingGroup.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW))
		{
			return;
		}
		bool flag = false;
		foreach (BeamSupportNode node in tEVBk5Gb89e7Wet6HiBW.Nodes)
		{
			if (!node.IsLocked && node.Role != node.DefaultRole)
			{
				node.Role = node.DefaultRole;
				flag = true;
			}
		}
		if (flag)
		{
			RevitDesignDataPusher.GnoN7PxG87x(tEVBk5Gb89e7Wet6HiBW);
			ga8NdldF7ab(SelectedBeamChainMappingGroup);
			StatusMessage = "Đã đặt lại gối/dầm phụ mặc định cho chuỗi " + tEVBk5Gb89e7Wet6HiBW.Name + ".";
		}
	}

	private void ga8NdldF7ab(BeamChainMatchRow beamChainMatchRow_1)
	{
		RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW mE6GSeYDp0s = beamChainMatchRow_1.Chain as RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW;
		if (mE6GSeYDp0s == null)
		{
			return;
		}
		List<HtBeam> list_ = Engine.Beams.Where((HtBeam b) => b.Story == xEScxSYyluw).ToList();
		RevitDesignDataPusher.iVSN7BMVGle(new List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW> { mE6GSeYDp0s }, list_);
		beamChainMatchRow_1.Spans.Clear();
		SelectedChainSpans.Clear();
		for (int num = 0; num < mE6GSeYDp0s.Spans.Count; num++)
		{
			RevitDesignDataPusher.fgcbYdGbRSuMprIevHQI s = mE6GSeYDp0s.Spans[num];
			RevitDesignDataPusher.wKAN7G87Jh6(s);
			BeamSpanMatchRow beamSpanMatchRow2 = new BeamSpanMatchRow
			{
				ChainId = mE6GSeYDp0s.Id,
				ChainName = mE6GSeYDp0s.Name,
				Story = ((!string.IsNullOrEmpty(mE6GSeYDp0s.LevelName)) ? mE6GSeYDp0s.LevelName : ((mE6GSeYDp0s.Story == 0) ? "MÓNG" : $"Tầng {mE6GSeYDp0s.Story + 1}")),
				StoryIndex = mE6GSeYDp0s.Story,
				SpanIndex = num,
				TotalSpansInChain = mE6GSeYDp0s.Spans.Count,
				SpanLengthM = Math.Round(s.LengthMm / 1000.0, 2),
				RevitElementId = ((s.HostElement != null) ? s.HostElement.Id.bqynAg4Pog4() : 0)
			};
			Element hostElement = s.HostElement;
			object obj;
			if (hostElement != null)
			{
				obj = hostElement.Name;
				if (obj != null)
				{
					goto IL_01ca;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_01ca;
			IL_01ca:
			beamSpanMatchRow2.RevitElementName = (string)obj;
			beamSpanMatchRow2.Section = $"{s.WidthMm:F0}x{s.HeightMm:F0}";
			beamSpanMatchRow2.BeamWidthM = s.WidthMm / 1000.0;
			beamSpanMatchRow2.BeamHeightM = s.HeightMm / 1000.0;
			beamSpanMatchRow2.FemSegmentsCount = s.FemSegments.Count;
			beamSpanMatchRow2.FemNames = string.Join(", ", s.FemSegments.Select((HtBeam b) => b.Name));
			beamSpanMatchRow2.TopRebar = s.TopRebarText ?? "";
			beamSpanMatchRow2.BotRebar = s.BotRebarText ?? "";
			beamSpanMatchRow2.Stirrup = s.StirrupText ?? "";
			BeamSpanMatchRow beamSpanMatchRow3 = beamSpanMatchRow2;
			string matchStatus;
			if (s.FemSegments.Count != 0)
			{
				matchStatus = ((s.FemSegments.Count != 1) ? "MATCHED_MERGED" : "MATCHED_1TO1");
			}
			else
			{
				matchStatus = "UNMATCHED";
			}
			beamSpanMatchRow3.MatchStatus = matchStatus;
			beamSpanMatchRow2.X1 = s.StartPointFeet.X * 0.3048;
			beamSpanMatchRow2.Y1 = s.StartPointFeet.Y * 0.3048;
			beamSpanMatchRow2.X2 = s.EndPointFeet.X * 0.3048;
			beamSpanMatchRow2.Y2 = s.EndPointFeet.Y * 0.3048;
			beamSpanMatchRow2.InnerFemDivisions = new List<double>(s.InnerDivisions);
			BeamSpanMatchRow beamSpanMatchRow4 = beamSpanMatchRow2;
			if (s.FemSegments.Count > 0)
			{
				List<string> values = s.FemSegments.Select((HtBeam b) => $"{Math.Round(b.Width * 1000.0):F0}x{Math.Round(b.Height * 1000.0):F0}").Distinct().ToList();
				beamSpanMatchRow4.FemSection = string.Join(", ", values);
				if (s.FemSegments.Any((HtBeam b) => !(Math.Abs(Math.Round(b.Width * 1000.0) - s.WidthMm) <= 10.0) || Math.Abs(Math.Round(b.Height * 1000.0) - s.HeightMm) > 10.0))
				{
					beamSpanMatchRow4.HasSectionMismatch = true;
					beamSpanMatchRow4.Note = $"Khác tiết diện: Revit {s.WidthMm:F0}x{s.HeightMm:F0} ≠ ETABS {beamSpanMatchRow4.FemSection}";
				}
			}
			beamChainMatchRow_1.Spans.Add(beamSpanMatchRow4);
			SelectedChainSpans.Add(beamSpanMatchRow4);
		}
		beamChainMatchRow_1.RevitSpansCount = mE6GSeYDp0s.Spans.Count;
		if (beamChainMatchRow_1.FemSpansCount > 0)
		{
			if (beamChainMatchRow_1.RevitSpansCount == beamChainMatchRow_1.FemSpansCount)
			{
				beamChainMatchRow_1.MatchStatus = "MATCHED";
				beamChainMatchRow_1.Reason = $"Khớp hoàn hảo ({beamChainMatchRow_1.RevitSpansCount}/{beamChainMatchRow_1.RevitSpansCount} nhịp)";
			}
			else
			{
				beamChainMatchRow_1.MatchStatus = "MISMATCH_SPANS";
				beamChainMatchRow_1.Reason = $"Lệch nhịp: Revit {beamChainMatchRow_1.RevitSpansCount} ≠ FEM {beamChainMatchRow_1.FemSpansCount}";
			}
		}
		List<BeamSpanMatchRow> list = beamChainMatchRow_1.Spans.Where((BeamSpanMatchRow sp) => sp.HasSectionMismatch).ToList();
		if (list.Count > 0)
		{
			beamChainMatchRow_1.HasSectionMismatch = true;
			if (beamChainMatchRow_1.MatchStatus == "MATCHED")
			{
				string value = string.Join(", ", list.Select((BeamSpanMatchRow sp) => $"N{sp.SpanIndex + 1} ({sp.Section} ≠ E:{sp.FemSection})"));
				beamChainMatchRow_1.Reason = $"Khớp {beamChainMatchRow_1.RevitSpansCount} nhịp nhưng khác tiết diện tại: {value}";
			}
		}
		foreach (BeamSpanMatchRow item in BeamSpanMappingResults.Where((BeamSpanMatchRow x) => x.ChainName == mE6GSeYDp0s.Name || x.ChainId == mE6GSeYDp0s.Id).ToList())
		{
			BeamSpanMappingResults.Remove(item);
		}
		foreach (BeamSpanMatchRow span in beamChainMatchRow_1.Spans)
		{
			BeamSpanMappingResults.Add(span);
		}
		ICollectionView? o6bcicLNiOy = O6bcicLNiOy;
		if (o6bcicLNiOy != null)
		{
			o6bcicLNiOy.Refresh();
		}
		OnPropertyChanged("SelectedChainSpans");
		OnPropertyChanged("BeamSpanMappingResults");
		DCkcHtDjxdb?.Invoke();
	}

	public void NONNdMXFJj9()
	{
		if (UIDoc != null)
		{
			Handler.Request = HtAnalysisRequestId.SyncTopologyAndPushRebar;
			ExtEvent.Raise();
		}
		else
		{
			StatusMessage = "Không tìm thấy kết nối tài liệu Revit đang mở.";
		}
	}

	public void CjsNd9u8IEo(UIDocument uidocument_1)
	{
		if (uidocument_1 == null || uidocument_1.Document == null)
		{
			StatusMessage = "Tài liệu Revit không hợp lệ.";
		}
		else if (SelectedBeamChainMappingGroup != null)
		{
			if (SelectedBeamChainMappingGroup.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_)
			{
				Document document = uidocument_1.Document;
				using Transaction transaction = new Transaction(document, "HT-Analysis Cap Nhat Goi Nhip & Thep");
				transaction.Start();
				if (RevitDesignDataPusher.GkuN7DNDUCe(tEVBk5Gb89e7Wet6HiBW_, document, Engine, out var string_))
				{
					transaction.Commit();
					StatusMessage = string_;
				}
				else
				{
					transaction.RollBack();
					StatusMessage = string_;
				}
				return;
			}
			StatusMessage = "Dữ liệu chuỗi dầm không hợp lệ.";
		}
		else
		{
			StatusMessage = "Chưa chọn chuỗi dầm nào để cập nhật.";
		}
	}

	public void vpaNdxcjeAK()
	{
		if (UIDoc == null)
		{
			StatusMessage = "Không tìm thấy kết nối tài liệu Revit đang mở.";
			return;
		}
		Handler.Request = HtAnalysisRequestId.PushMappedRebarToRevit;
		ExtEvent.Raise();
	}

	public void Qd7Ndm3q6Ol(UIDocument uidocument_1)
	{
		if (uidocument_1 == null || uidocument_1.Document == null)
		{
			StatusMessage = "Tài liệu Revit không hợp lệ.";
			return;
		}
		Document document = uidocument_1.Document;
		using Transaction transaction = new Transaction(document, "HT-Analysis Day Thep Da Map Vao Revit");
		transaction.Start();
		if (!RevitDesignDataPusher.AsJN7emfK5q(document, Engine, 1, out var string_))
		{
			transaction.RollBack();
			StatusMessage = string_;
		}
		else
		{
			transaction.Commit();
			StatusMessage = string_;
			nK1NpuwJXTB(uidocument_1);
		}
	}

	public void JfVNdjcGoVL()
	{
		try
		{
			if (SelectedBeamRebarResult == null && BeamRebarResults.Count > 0)
			{
				SelectedBeamRebarResult = BeamRebarResults[0];
			}
			object obj;
			if (SelectedBeamRebarResult != null)
			{
				LCBNY5El4n7(out var concreteGrade_, out var rebarGrade_);
				ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
				RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
				BeamStrengthChecker.gf0NK26ET7T(SelectedBeamRebarResult, concrete.Rb, b05F6bjIu0jYBC0XB7u3.Rs, concrete.Rbt);
				if (Hn5ceigiybW == null || !Hn5ceigiybW.IsLoaded)
				{
					Hn5ceigiybW = new HtBeamAuditWindow(this);
					Application current = Application.Current;
					if (current == null)
					{
						obj = null;
					}
					else
					{
						obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
						if (obj != null)
						{
							goto IL_00ac;
						}
					}
					Application current2 = Application.Current;
					obj = ((current2 == null) ? null : current2.Windows.OfType<Window>().FirstOrDefault((Window w) => w.IsLoaded));
					goto IL_00ac;
				}
				Hn5ceigiybW.Activate();
				if (Hn5ceigiybW.WindowState == WindowState.Minimized)
				{
					Hn5ceigiybW.WindowState = WindowState.Normal;
				}
				return;
			}
			StatusMessage = "Chua co ket qua thep Dam de kiem toan.";
			return;
			IL_00ac:
			Window window = (Window)obj;
			if (window != null && window.IsLoaded)
			{
				Hn5ceigiybW.Owner = window;
			}
			Hn5ceigiybW.Closed += (object? sender, EventArgs e) =>
			{
				Hn5ceigiybW = null;
			};
			Hn5ceigiybW.Show();
			StatusMessage = "Da mo cua so Bang kiem toan Dam 8 cot chuan vang Gold.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo cua so kiem toan Dam: " + ex.Message;
		}
	}

	public void pT3NdNHxvAP()
	{
		if (SelectedBeamRebarResult != null)
		{
			LCBNY5El4n7(out var concreteGrade_, out var rebarGrade_);
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
			BeamStrengthChecker.gf0NK26ET7T(SelectedBeamRebarResult, concrete.Rb, b05F6bjIu0jYBC0XB7u3.Rs, concrete.Rbt);
			DesignSummaryRow hmldOwNhgl5JNO9UZu59 = RebarDemands.FirstOrDefault((DesignSummaryRow designSummaryRow_1) => designSummaryRow_1.ElementName == SelectedBeamRebarResult.ElementName && designSummaryRow_1.Story == SelectedBeamRebarResult.Story);
			if (hmldOwNhgl5JNO9UZu59 != null)
			{
				hmldOwNhgl5JNO9UZu59.RebarChosenLeft = SelectedBeamRebarResult.RebarChosenLeft;
				hmldOwNhgl5JNO9UZu59.RebarChosenMid = SelectedBeamRebarResult.RebarChosenMid;
				hmldOwNhgl5JNO9UZu59.RebarChosenRight = SelectedBeamRebarResult.RebarChosenRight;
				hmldOwNhgl5JNO9UZu59.StirrupAsw = SelectedBeamRebarResult.StirrupAsw;
				hmldOwNhgl5JNO9UZu59.CrackDisplay = SelectedBeamRebarResult.CrackDisplay;
				hmldOwNhgl5JNO9UZu59.DeflectionDisplay = SelectedBeamRebarResult.DeflectionDisplay;
				hmldOwNhgl5JNO9UZu59.Status = SelectedBeamRebarResult.Status;
			}
			OnPropertyChanged("SelectedBeamRebarResult");
			OnPropertyChanged("BeamRebarResults");
			OnPropertyChanged("RebarDemands");
			DCkcHtDjxdb?.Invoke();
			StatusMessage = $"Da kiem toan lai cho dam {SelectedBeamRebarResult.ElementName}: {SelectedBeamRebarResult.Status}.";
		}
	}

	public void bGeNdcEGg2s()
	{
		try
		{
			if (SelectedColumnRebarResult == null && ColumnRebarResults.Count > 0)
			{
				SelectedColumnRebarResult = ColumnRebarResults[0];
			}
			object obj;
			if (SelectedColumnRebarResult != null)
			{
				h9bNYu7vebv(out var concreteGrade_, out var rebarGrade_);
				ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
				RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
				ColumnCheckReportBuilder.M4kNK5HU9dm(SelectedColumnRebarResult, null, concrete.Rb, b05F6bjIu0jYBC0XB7u3.Rs, concrete.Rbt);
				if (ifncee0AgcV != null && ifncee0AgcV.IsLoaded)
				{
					ifncee0AgcV.Activate();
					if (ifncee0AgcV.WindowState == WindowState.Minimized)
					{
						ifncee0AgcV.WindowState = WindowState.Normal;
					}
					ifncee0AgcV.mbgNkEVIcVv();
					return;
				}
				ifncee0AgcV = new HtColumnInteraction3DWindow(this);
				Application current = Application.Current;
				if (current == null)
				{
					obj = null;
				}
				else
				{
					obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
					if (obj != null)
					{
						goto IL_00f1;
					}
				}
				Application current2 = Application.Current;
				obj = ((current2 == null) ? null : current2.Windows.OfType<Window>().FirstOrDefault((Window w) => w.IsLoaded));
				goto IL_00f1;
			}
			StatusMessage = "Chua co ket qua thep Cot de kiem toan.";
			return;
			IL_00f1:
			Window window = (Window)obj;
			if (window != null && window.IsLoaded)
			{
				ifncee0AgcV.Owner = window;
			}
			ifncee0AgcV.Closed += (object? sender, EventArgs e) =>
			{
				ifncee0AgcV = null;
			};
			ifncee0AgcV.Show();
			StatusMessage = "Da mo cua so Bang kiem toan Cot & Bieu do tuong tac 3D.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo cua so kiem toan Cot: " + ex.Message;
		}
	}

	public void CZsNdT5LIaM()
	{
		if (SelectedColumnRebarResult != null)
		{
			h9bNYu7vebv(out var concreteGrade_, out var rebarGrade_);
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
			ColumnCheckReportBuilder.M4kNK5HU9dm(SelectedColumnRebarResult, null, concrete.Rb, b05F6bjIu0jYBC0XB7u3.Rs, concrete.Rbt);
			ifncee0AgcV?.mbgNkEVIcVv();
			StatusMessage = "Da kiem toan lai cho cot " + SelectedColumnRebarResult.ElementName + ".";
		}
	}

	public void pbnNd3CEjmU(SlabStripDesignResult? slabStripDesignResult_1 = null)
	{
		try
		{
			if (slabStripDesignResult_1 != null)
			{
				SelectedSlabRebarResult = slabStripDesignResult_1;
			}
			else if (SelectedSlabRebarResult == null && SlabRebarResults.Count > 0)
			{
				SelectedSlabRebarResult = SlabRebarResults[0];
			}
			object obj;
			if (SelectedSlabRebarResult != null)
			{
				LCBNY5El4n7(out var concreteGrade_, out var rebarGrade_);
				ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
				RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
				SlabStripStrengthChecker.jDXNKS0vfmv(SelectedSlabRebarResult, concrete.Rb, b05F6bjIu0jYBC0XB7u3.Rs, concrete.Rbt);
				if (BDwcelFMZry == null || !BDwcelFMZry.IsLoaded)
				{
					BDwcelFMZry = new HtSlabAuditWindow(this);
					Application current = Application.Current;
					if (current != null)
					{
						obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
						if (obj != null)
						{
							goto IL_00a8;
						}
					}
					else
					{
						obj = null;
					}
					Application current2 = Application.Current;
					obj = ((current2 == null) ? null : current2.Windows.OfType<Window>().FirstOrDefault((Window w) => w.IsLoaded));
					goto IL_00a8;
				}
				BDwcelFMZry.Activate();
				if (BDwcelFMZry.WindowState == WindowState.Minimized)
				{
					BDwcelFMZry.WindowState = WindowState.Normal;
				}
				return;
			}
			StatusMessage = "Chua co ket qua thep San de kiem toan.";
			return;
			IL_00a8:
			Window window = (Window)obj;
			if (window != null && window.IsLoaded)
			{
				BDwcelFMZry.Owner = window;
			}
			BDwcelFMZry.Closed += (object? sender, EventArgs e) =>
			{
				BDwcelFMZry = null;
			};
			BDwcelFMZry.Show();
			StatusMessage = "Da mo cua so Bang kiem toan Dai Ban San 8 cot chuan vang Gold.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo cua so kiem toan San: " + ex.Message;
		}
	}

	public void s1wNdZ6R8Fm()
	{
		if (SelectedSlabRebarResult != null)
		{
			LCBNY5El4n7(out var concreteGrade_, out var rebarGrade_);
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade_);
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_);
			SlabStripStrengthChecker.jDXNKS0vfmv(SelectedSlabRebarResult, concrete.Rb, b05F6bjIu0jYBC0XB7u3.Rs, concrete.Rbt);
			StatusMessage = "Da kiem toan lai cho dai san " + SelectedSlabRebarResult.StripName + ".";
		}
	}

	private void RtpNdPSGsCg()
	{
		if (DefinedMaterials.Count == 0)
		{
			return;
		}
		foreach (HtMaterialDefinition item in Engine.Materials.ToList())
		{
			if (!DefinedMaterials.Contains(item) && !qMPceTeOEVD.Contains(item))
			{
				DefinedMaterials.Add(item);
				if (item.Type == "Concrete")
				{
					ConcreteMaterials.Add(item);
					AllStructuralMaterials.Add(item);
				}
				else if (item.Type == "Steel")
				{
					SteelMaterials.Add(item);
					AllStructuralMaterials.Add(item);
				}
				else
				{
					RebarMaterials.Add(item);
				}
			}
		}
		Engine.Materials.Clear();
		Engine.Materials.AddRange(DefinedMaterials);
		qMPceTeOEVD.Clear();
		foreach (HtMaterialDefinition definedMaterial in DefinedMaterials)
		{
			qMPceTeOEVD.Add(definedMaterial);
		}
	}

	private void uLkNdRfamn4()
	{
		foreach (HtMaterialDefinition item in Engine.Materials.ToList())
		{
			if (!DefinedMaterials.Contains(item))
			{
				DefinedMaterials.Add(item);
				if (item.Type == "Concrete")
				{
					ConcreteMaterials.Add(item);
					AllStructuralMaterials.Add(item);
				}
				else if (!(item.Type == "Steel"))
				{
					RebarMaterials.Add(item);
				}
				else
				{
					SteelMaterials.Add(item);
					AllStructuralMaterials.Add(item);
				}
			}
		}
	}

	private HtMaterialDefinition? YeKNdJUMYBQ(HtSectionCatalogItem? htSectionCatalogItem_2, double double_48)
	{
		if (htSectionCatalogItem_2 != null)
		{
			HtMaterialDefinition htMaterialDefinition2 = FemMaterialLibrary.DMNNIvv6F6B(Engine, htSectionCatalogItem_2);
			if (AllStructuralMaterials.Contains(htMaterialDefinition2))
			{
				return htMaterialDefinition2;
			}
		}
		return AllStructuralMaterials.FirstOrDefault((HtMaterialDefinition m) => Math.Abs(m.E - double_48) < 100000.0);
	}

	public void VoshwQOq6hx()
	{
		RtpNdPSGsCg();
		FemMaterialLibrary.SSBNItimGwo(Engine);
		if (Engine.FemModel != null)
		{
			foreach (FemMember member in Engine.FemModel.Members)
			{
				if (member.Beam != null && member.Beam.E > 0.0)
				{
					member.Section.E = member.Beam.E;
				}
				if (member.Column != null && member.Column.E > 0.0)
				{
					member.Section.E = member.Column.E;
				}
			}
			foreach (FemPanel p in Engine.FemModel.Panels)
			{
				HtSlab htSlab = Engine.Slabs.FirstOrDefault((HtSlab x) => x.Id == p.Id);
				if (htSlab != null && htSlab.E > 0.0)
				{
					p.E = htSlab.E;
				}
			}
		}
		LPHNp4Sdfqc();
		OnPropertyChanged("HasValidResults");
		OnPropertyChanged("SolverStateDisplay");
		OnPropertyChanged("MaxSpanM3Display");
		OnPropertyChanged("MaxSupportM3Display");
		LN4NdSqkkwx();
		DCkcHtDjxdb?.Invoke();
	}

	public void UjlNdDqALXr()
	{
		y1dhwPJkOZZ("Ap vat lieu cho toan bo cau kien");
		RtpNdPSGsCg();
		FemMaterialLibrary.SSBNItimGwo(Engine);
		int num = 0;
		HtMaterialDefinition KSDGScQ1v1A = SelectedBeamMaterial;
		HtMaterialDefinition zIEGSTAnoFQ = SelectedColumnMaterial;
		HtMaterialDefinition selectedSlabMaterial = SelectedSlabMaterial;
		if (KSDGScQ1v1A != null)
		{
			foreach (HtBeam item in Engine.Beams.Where((HtBeam x) => !x.IsNullSection && FemMaterialLibrary.eZ4NI4fVOeB(Engine, x.SectionItem, KSDGScQ1v1A)).ToList())
			{
				FemMaterialLibrary.D6mNIgOuPbF(Engine, item, KSDGScQ1v1A);
				num++;
			}
		}
		if (zIEGSTAnoFQ != null)
		{
			foreach (HtColumn item2 in Engine.Columns.Where((HtColumn x) => FemMaterialLibrary.eZ4NI4fVOeB(Engine, x.SectionItem, zIEGSTAnoFQ)).ToList())
			{
				FemMaterialLibrary.hNHNIaUTHOP(Engine, item2, zIEGSTAnoFQ);
				num++;
			}
		}
		if (selectedSlabMaterial != null)
		{
			foreach (HtSlab item3 in Engine.Slabs.ToList())
			{
				FemMaterialLibrary.hKjNIK8iULA(Engine, item3, selectedSlabMaterial);
				num++;
			}
		}
		VoshwQOq6hx();
		StatusMessage = $"Da ap vat lieu hien hanh cho {num} cau kien (dam: {KSDGScQ1v1A?.Name}, cot: {zIEGSTAnoFQ?.Name}, san: {selectedSlabMaterial?.Name}).";
	}

	public void a3bNdbleOZl(string? string_104 = null, double? nullable_2 = null, double? nullable_3 = null)
	{
		y1dhwPJkOZZ("Doi tiet dien cau kien");
		HashSet<HtBeam> hashSet = new HashSet<HtBeam>();
		foreach (HtBeam selectedBeam in SelectedBeams)
		{
			hashSet.Add(selectedBeam);
		}
		if (yiTcxzOangB != null)
		{
			hashSet.Add(yiTcxzOangB);
		}
		HashSet<HtColumn> hashSet2 = new HashSet<HtColumn>();
		foreach (HtColumn selectedColumn in SelectedColumns)
		{
			hashSet2.Add(selectedColumn);
		}
		if (JS0cmVKROx6 != null)
		{
			hashSet2.Add(JS0cmVKROx6);
		}
		HashSet<HtSlab> hashSet3 = new HashSet<HtSlab>();
		foreach (HtSlab selectedSlab in SelectedSlabs)
		{
			hashSet3.Add(selectedSlab);
		}
		if (CLHcmnJSP6J != null)
		{
			hashSet3.Add(CLHcmnJSP6J);
		}
		if (hashSet.Count > 0)
		{
			double double_ = 0.0;
			double double_2 = 0.0;
			string text = "";
			if (!nullable_2.HasValue || !nullable_3.HasValue || !(nullable_2.Value > 0.0) || !(nullable_3.Value > 0.0))
			{
				if (string.IsNullOrEmpty(string_104))
				{
					if (double.TryParse(SelectedElementB, out var result) && double.TryParse(SelectedElementH, out var result2) && result > 0.0 && result2 > 0.0)
					{
						double_ = result;
						double_2 = result2;
						text = $"{double_:F0}x{double_2:F0}";
					}
				}
				else
				{
					text = string_104;
					eJMNdvRQRvj(text, out double_, out double_2);
				}
			}
			else
			{
				double_ = nullable_2.Value;
				double_2 = nullable_3.Value;
				text = $"{double_:F0}x{double_2:F0}";
			}
			if (double_ > 0.0 && double_2 > 0.0)
			{
				double num = double_ / 1000.0;
				double num2 = double_2 / 1000.0;
				foreach (HtBeam beam in hashSet)
				{
					HtSectionCatalogItem htSectionCatalogItem = FemMaterialLibrary.Find(Engine, text);
					if (htSectionCatalogItem == null || FemMaterialLibrary.IsSlab(htSectionCatalogItem))
					{
						beam.SectionItem = null;
						beam.SectionName = text;
						beam.Width = num;
						beam.Height = num2;
					}
					else
					{
						FemMaterialLibrary.Assign(Engine, beam, htSectionCatalogItem);
					}
					if (Engine.FemModel != null)
					{
						FemMember femMember = Engine.FemModel.Members.FirstOrDefault((FemMember x) => x.Beam == beam);
						if (femMember != null && femMember.Section != null)
						{
							femMember.Section = FemSectionProperties.Rectangle(num, num2, femMember.Section.E, femMember.Section.Nu, femMember.Section.J8oNSb60Vdb);
						}
					}
				}
				if (!AvailableBeamSections.Contains(text))
				{
					AvailableBeamSections.Add(text);
				}
			}
		}
		if (hashSet2.Count > 0)
		{
			double double_3 = 0.0;
			double double_4 = 0.0;
			string text2 = "";
			if (!nullable_2.HasValue || !nullable_3.HasValue || !(nullable_2.Value > 0.0) || !(nullable_3.Value > 0.0))
			{
				if (string.IsNullOrEmpty(string_104))
				{
					if (double.TryParse(SelectedElementB, out var result3) && double.TryParse(SelectedElementH, out var result4) && result3 > 0.0 && result4 > 0.0)
					{
						double_3 = result3;
						double_4 = result4;
						text2 = $"{double_3:F0}x{double_4:F0}";
					}
				}
				else
				{
					text2 = string_104;
					eJMNdvRQRvj(text2, out double_3, out double_4);
				}
			}
			else
			{
				double_3 = nullable_2.Value;
				double_4 = nullable_3.Value;
				text2 = $"{double_3:F0}x{double_4:F0}";
			}
			if (double_3 > 0.0 && double_4 > 0.0)
			{
				double num3 = double_3 / 1000.0;
				double num4 = double_4 / 1000.0;
				foreach (HtColumn UC9GSJCVrdB in hashSet2)
				{
					HtSectionCatalogItem htSectionCatalogItem2 = FemMaterialLibrary.Find(Engine, text2);
					if (htSectionCatalogItem2 == null || FemMaterialLibrary.IsSlab(htSectionCatalogItem2))
					{
						UC9GSJCVrdB.SectionItem = null;
						UC9GSJCVrdB.SectionName = text2;
						UC9GSJCVrdB.Width = num3;
						UC9GSJCVrdB.Height = num4;
					}
					else
					{
						FemMaterialLibrary.Assign(Engine, UC9GSJCVrdB, htSectionCatalogItem2);
					}
					if (Engine.FemModel != null)
					{
						FemMember femMember2 = Engine.FemModel.Members.FirstOrDefault((FemMember x) => x.Column == UC9GSJCVrdB);
						if (femMember2 != null && femMember2.Section != null)
						{
							femMember2.Section = FemSectionProperties.nAxNSZMl7dp(num3, num4, femMember2.Section.E, femMember2.Section.Nu, femMember2.Section.J8oNSb60Vdb);
						}
					}
				}
				if (!AvailableColumnSections.Contains(text2))
				{
					AvailableColumnSections.Add(text2);
				}
			}
		}
		if (hashSet3.Count > 0)
		{
			double result5 = 0.0;
			if (!nullable_3.HasValue || !(nullable_3.Value > 0.0))
			{
				if (string.IsNullOrEmpty(string_104))
				{
					if (double.TryParse(SelectedElementH, out var result6) && result6 > 0.0)
					{
						result5 = result6;
					}
				}
				else
				{
					double.TryParse(Regex.Replace(string_104, "[^\\d.]", ""), out result5);
				}
			}
			else
			{
				result5 = nullable_3.Value;
			}
			if (result5 > 0.0)
			{
				double thickness = result5 / 1000.0;
				foreach (HtSlab slab in hashSet3)
				{
					slab.SectionItem = null;
					slab.Thickness = thickness;
					if (Engine.FemModel != null)
					{
						FemPanel femPanel2 = Engine.FemModel.Panels.FirstOrDefault((FemPanel x) => x.Id == slab.Id);
						if (femPanel2 != null)
						{
							femPanel2.Thickness = thickness;
						}
					}
				}
				string item = result5.ToString("F0");
				if (!AvailableSlabThicknesses.Contains(item))
				{
					AvailableSlabThicknesses.Add(item);
				}
			}
		}
		LN4NdSqkkwx();
		LPHNp4Sdfqc();
		DCkcHtDjxdb?.Invoke();
	}

	private void eJMNdvRQRvj(string string_104, out double double_48, out double double_49)
	{
		double_48 = 0.0;
		double_49 = 0.0;
		HtSectionCatalogItem htSectionCatalogItem = CatalogSections.FirstOrDefault((HtSectionCatalogItem x) => string.Equals(x.SectionName, string_104, StringComparison.OrdinalIgnoreCase));
		if (htSectionCatalogItem == null || htSectionCatalogItem.WidthB <= 0.0 || !(htSectionCatalogItem.DepthH > 0.0))
		{
			string[] array = string_104.Split(new char[3] { 'x', 'X', '*' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 2)
			{
				string s = Regex.Replace(array[0], "[^\\d.]", "");
				string s2 = Regex.Replace(array[1], "[^\\d.]", "");
				if (double.TryParse(s, out var result) && double.TryParse(s2, out var result2))
				{
					double_48 = result;
					double_49 = result2;
				}
			}
		}
		else
		{
			double_48 = htSectionCatalogItem.WidthB;
			double_49 = htSectionCatalogItem.DepthH;
		}
	}

	public void YGbNdBNQTSp()
	{
		SOwce8cCwRt?.Invoke();
	}

	public void BdNNdGHnMIR()
	{
		OnPropertyChanged("IsWidthBVisible");
		OnPropertyChanged("IsDepthHVisible");
		OnPropertyChanged("IsFlangeTfVisible");
		OnPropertyChanged("IsWebTwVisible");
		OnPropertyChanged("IsDiameterDVisible");
		OnPropertyChanged("IsWallThicknessTVisible");
		OnPropertyChanged("IsSeparationSVisible");
		AvailableSectionPresets.Clear();
		switch (SelectedModalShapeType)
		{
		case HtSectionShapeType.SteelDoubleChannel:
		{
			SelectedModalMaterialKind = HtMaterialKind.Steel;
			string[] array = new string[3] { "2C 100x50x5x7.5+10", "2C 150x75x6.5x10+10", "2C 200x80x7.5x11+10" };
			foreach (string item8 in array)
			{
				AvailableSectionPresets.Add(item8);
			}
			break;
		}
		case HtSectionShapeType.SteelTee:
		{
			SelectedModalMaterialKind = HtMaterialKind.Steel;
			string[] array = new string[3] { "T100x100x6x8", "T150x150x7x10", "T200x200x8x12" };
			foreach (string item12 in array)
			{
				AvailableSectionPresets.Add(item12);
			}
			break;
		}
		case HtSectionShapeType.ConcreteTee:
		{
			SelectedModalMaterialKind = HtMaterialKind.Concrete;
			string[] array = new string[2] { "T 400x200x100x150", "T 600x300x120x200" };
			foreach (string item4 in array)
			{
				AvailableSectionPresets.Add(item4);
			}
			break;
		}
		case HtSectionShapeType.SteelBox:
		{
			SelectedModalMaterialKind = HtMaterialKind.Steel;
			string[] array = new string[7] { "BOX 50x50x2.5", "BOX 80x80x3.2", "BOX 100x100x4", "BOX 150x150x5", "BOX 200x200x6", "BOX 150x100x4", "BOX 200x100x5" };
			foreach (string item10 in array)
			{
				AvailableSectionPresets.Add(item10);
			}
			break;
		}
		case HtSectionShapeType.ConcreteCircle:
		{
			SelectedModalMaterialKind = HtMaterialKind.Concrete;
			string[] array = new string[5] { "D300", "D400", "D500", "D600", "D800" };
			foreach (string item6 in array)
			{
				AvailableSectionPresets.Add(item6);
			}
			break;
		}
		case HtSectionShapeType.SteelAngle:
		{
			SelectedModalMaterialKind = HtMaterialKind.Steel;
			string[] array = new string[7] { "L50x50x5", "L65x65x6", "L75x75x7", "L90x90x8", "L100x100x10", "L125x125x12", "L150x150x15" };
			foreach (string item2 in array)
			{
				AvailableSectionPresets.Add(item2);
			}
			break;
		}
		case HtSectionShapeType.ConcreteI:
		{
			SelectedModalMaterialKind = HtMaterialKind.Concrete;
			string[] array = new string[2] { "I 400x300x100x150", "I 600x400x120x200" };
			foreach (string item11 in array)
			{
				AvailableSectionPresets.Add(item11);
			}
			break;
		}
		case HtSectionShapeType.SteelDoubleAngle:
		{
			SelectedModalMaterialKind = HtMaterialKind.Steel;
			string[] array = new string[3] { "2L 50x50x5+10", "2L 75x75x7+10", "2L 100x100x10+10" };
			foreach (string item9 in array)
			{
				AvailableSectionPresets.Add(item9);
			}
			break;
		}
		case HtSectionShapeType.ConcreteRect:
		{
			SelectedModalMaterialKind = HtMaterialKind.Concrete;
			string[] array = new string[8] { "200x300", "200x400", "220x450", "250x500", "300x300", "300x500", "300x600", "400x400" };
			foreach (string item7 in array)
			{
				AvailableSectionPresets.Add(item7);
			}
			break;
		}
		default:
			SelectedModalMaterialKind = HtMaterialKind.Concrete;
			break;
		case HtSectionShapeType.SteelPipe:
		{
			SelectedModalMaterialKind = HtMaterialKind.Steel;
			string[] array = new string[7] { "D60x3.2", "D76x3.6", "D89x4", "D114x4.5", "D140x4.5", "D168x5", "D219x6" };
			foreach (string item5 in array)
			{
				AvailableSectionPresets.Add(item5);
			}
			break;
		}
		case HtSectionShapeType.SteelI:
		{
			SelectedModalMaterialKind = HtMaterialKind.Steel;
			string[] array = new string[10] { "H100x100x6x8", "H150x150x7x10", "H200x100x5.5x8", "H200x200x8x12", "H250x125x6x9", "H300x150x6.5x9", "H300x300x10x15", "H350x175x7x11", "H400x200x8x13", "H500x200x10x16" };
			foreach (string item3 in array)
			{
				AvailableSectionPresets.Add(item3);
			}
			break;
		}
		case HtSectionShapeType.SteelChannel:
		{
			SelectedModalMaterialKind = HtMaterialKind.Steel;
			string[] array = new string[5] { "C75x40x5x7", "C100x50x5x7.5", "C150x75x6.5x10", "C200x80x7.5x11", "C250x90x9x13" };
			foreach (string item in array)
			{
				AvailableSectionPresets.Add(item);
			}
			break;
		}
		}
		if (AvailableSectionPresets.Count <= 0)
		{
			SJcNF1KtC0H();
		}
		else
		{
			wBbNF7sXjv1(AvailableSectionPresets[0]);
		}
	}

	public void JT5Ndh0cyiE(string string_104, string string_105, HtSectionCatalogItem? existingItem = null)
	{
		WCpceuYgCDu = string_104 ?? "add";
		tEUce17int7 = string_105 ?? "beam";
		jLEce7spffu = existingItem;
		if (!(WCpceuYgCDu == "edit"))
		{
			jLEce7spffu = null;
			NExceO3dWWT = HtSectionShapeType.SteelI;
			rwBceqrxNWL = HtMaterialKind.Steel;
			SelectedModalMaterial = SteelMaterials.FirstOrDefault();
			BdNNdGHnMIR();
		}
		else if (jLEce7spffu == null)
		{
			string[] array = (ACWceaQrnqu = ((tEUce17int7 == "column") ? SelectedColumnSection : SelectedBeamSection)).Split('x');
			if (array.Length == 2 && double.TryParse(array[0], out var result) && double.TryParse(array[1], out var result2))
			{
				vfAceKILp7L = result;
				wQvceEDMvPs = result2;
			}
			NExceO3dWWT = HtSectionShapeType.ConcreteRect;
			rwBceqrxNWL = HtMaterialKind.Concrete;
			SelectedModalMaterial = ConcreteMaterials.FirstOrDefault();
		}
		else
		{
			ACWceaQrnqu = jLEce7spffu.SectionName;
			G5uceYwGJ6c = jLEce7spffu.Type;
			NExceO3dWWT = jLEce7spffu.ShapeType;
			rwBceqrxNWL = jLEce7spffu.MaterialKind;
			vfAceKILp7L = jLEce7spffu.WidthB;
			wQvceEDMvPs = jLEce7spffu.DepthH;
			VvSce4aBQZ4 = jLEce7spffu.FlangeTf;
			oaxceoMa77w = jLEce7spffu.WebTw;
			JGZcekSTSSV = ((jLEce7spffu.DiameterD <= 0.0) ? jLEce7spffu.WidthB : jLEce7spffu.DiameterD);
			h6oceACD4CX = jLEce7spffu.WallThicknessT;
			uM0ceFnBV2G = jLEce7spffu.SeparationS;
			SelectedModalMaterial = DefinedMaterials.FirstOrDefault((HtMaterialDefinition htMaterialDefinition_6) => htMaterialDefinition_6.Name == jLEce7spffu.MaterialName) ?? ((rwBceqrxNWL != HtMaterialKind.Steel) ? ConcreteMaterials.FirstOrDefault() : SteelMaterials.FirstOrDefault());
		}
		OnPropertyChanged("ModalDialogTitle");
		OnPropertyChanged("ModalSectionName");
		OnPropertyChanged("ModalSectionType");
		OnPropertyChanged("SelectedModalShapeType");
		OnPropertyChanged("SelectedModalMaterialKind");
		OnPropertyChanged("IsConcreteCategoryActive");
		OnPropertyChanged("IsSteelCategoryActive");
		OnPropertyChanged("ModalMaterialOptions");
		OnPropertyChanged("SelectedModalMaterial");
		OnPropertyChanged("ModalSectionB");
		OnPropertyChanged("ModalSectionH");
		OnPropertyChanged("ModalSectionTf");
		OnPropertyChanged("ModalSectionTw");
		OnPropertyChanged("ModalSectionD");
		OnPropertyChanged("ModalSectionT");
		OnPropertyChanged("ModalSectionS");
		SJcNF1KtC0H();
		IsSectionModalOpen = true;
	}

	public void c1mNdwBQZoy()
	{
		string LS3GShTrqec = (string.IsNullOrWhiteSpace(ModalSectionName) ? UDYNFujOkH1().DimensionsDisplay : ModalSectionName.Trim());
		HtSectionCatalogItem QDFGSGt9bE1 = jLEce7spffu ?? new HtSectionCatalogItem();
		HtSectionCatalogItem htSectionCatalogItem;
		object obj;
		if (!(WCpceuYgCDu != "add") || !Engine.Sections.Any((HtSectionCatalogItem x) => x != QDFGSGt9bE1 && string.Equals(x.SectionName, LS3GShTrqec, StringComparison.OrdinalIgnoreCase)))
		{
			QDFGSGt9bE1.SectionName = LS3GShTrqec;
			QDFGSGt9bE1.Type = ModalSectionType;
			QDFGSGt9bE1.ShapeType = SelectedModalShapeType;
			QDFGSGt9bE1.MaterialKind = SelectedModalMaterialKind;
			htSectionCatalogItem = QDFGSGt9bE1;
			HtMaterialDefinition? selectedModalMaterial = SelectedModalMaterial;
			if (selectedModalMaterial == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedModalMaterial.Name;
				if (obj != null)
				{
					goto IL_00bf;
				}
			}
			obj = ((SelectedModalMaterialKind != HtMaterialKind.Steel) ? "B25" : "SS400");
			goto IL_00bf;
		}
		StatusMessage = "Ten tiet dien '" + LS3GShTrqec + "' da ton tai. Hay dat ten khac.";
		return;
		IL_00bf:
		htSectionCatalogItem.MaterialName = (string)obj;
		HtSectionCatalogItem htSectionCatalogItem2 = QDFGSGt9bE1;
		HtMaterialDefinition? selectedModalMaterial2 = SelectedModalMaterial;
		object obj2;
		if (selectedModalMaterial2 != null)
		{
			obj2 = selectedModalMaterial2.DisplayName;
			if (obj2 != null)
			{
				goto IL_00ea;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = QDFGSGt9bE1.MaterialName;
		goto IL_00ea;
		IL_00ea:
		htSectionCatalogItem2.ConcreteMaterial = (string)obj2;
		QDFGSGt9bE1.WidthB = ModalSectionB;
		QDFGSGt9bE1.DepthH = ModalSectionH;
		QDFGSGt9bE1.FlangeTf = ModalSectionTf;
		QDFGSGt9bE1.WebTw = ModalSectionTw;
		QDFGSGt9bE1.DiameterD = ModalSectionD;
		QDFGSGt9bE1.WallThicknessT = ModalSectionT;
		QDFGSGt9bE1.SeparationS = ModalSectionS;
		if (!(WCpceuYgCDu == "add"))
		{
			if (!Engine.Sections.Contains(QDFGSGt9bE1))
			{
				QDFGSGt9bE1 = FemMaterialLibrary.rmiNIfyS0m7(Engine, QDFGSGt9bE1);
			}
		}
		else
		{
			HtSectionCatalogItem htSectionCatalogItem3 = FemMaterialLibrary.Find(Engine, LS3GShTrqec);
			if (htSectionCatalogItem3 == null || htSectionCatalogItem3 == QDFGSGt9bE1)
			{
				QDFGSGt9bE1 = FemMaterialLibrary.rmiNIfyS0m7(Engine, QDFGSGt9bE1);
			}
			else
			{
				htSectionCatalogItem3.Type = QDFGSGt9bE1.Type;
				htSectionCatalogItem3.ShapeType = QDFGSGt9bE1.ShapeType;
				htSectionCatalogItem3.MaterialKind = QDFGSGt9bE1.MaterialKind;
				htSectionCatalogItem3.MaterialName = QDFGSGt9bE1.MaterialName;
				htSectionCatalogItem3.ConcreteMaterial = QDFGSGt9bE1.ConcreteMaterial;
				htSectionCatalogItem3.WidthB = QDFGSGt9bE1.WidthB;
				htSectionCatalogItem3.DepthH = QDFGSGt9bE1.DepthH;
				htSectionCatalogItem3.FlangeTf = QDFGSGt9bE1.FlangeTf;
				htSectionCatalogItem3.WebTw = QDFGSGt9bE1.WebTw;
				htSectionCatalogItem3.DiameterD = QDFGSGt9bE1.DiameterD;
				htSectionCatalogItem3.WallThicknessT = QDFGSGt9bE1.WallThicknessT;
				htSectionCatalogItem3.SeparationS = QDFGSGt9bE1.SeparationS;
				QDFGSGt9bE1 = htSectionCatalogItem3;
			}
		}
		LS3GShTrqec = QDFGSGt9bE1.SectionName;
		FemMaterialLibrary.hUBNIofbGs0(Engine, QDFGSGt9bE1);
		FemMaterialLibrary.SSBNItimGwo(Engine);
		eOoNdfI3QSd();
		SelectedCatalogSection = QDFGSGt9bE1;
		if (tEUce17int7 == "column" || QDFGSGt9bE1.Type == "Column")
		{
			SelectedColumnSection = LS3GShTrqec;
		}
		else if (!FemMaterialLibrary.IsSlab(QDFGSGt9bE1))
		{
			SelectedBeamSection = LS3GShTrqec;
		}
		OnPropertyChanged("CatalogCountDisplay");
		IsSectionModalOpen = false;
		DCkcHtDjxdb?.Invoke();
	}

	public void CfQNdQ5KFD1()
	{
		if (SelectedCatalogSection == null)
		{
			StatusMessage = "Vui long chon tiet dien can xoa.";
			return;
		}
		HtSectionCatalogItem selectedCatalogSection = SelectedCatalogSection;
		FemMaterialLibrary.SSBNItimGwo(Engine);
		if (!FemMaterialLibrary.TsxNIAtNquo(Engine, selectedCatalogSection, out var string_))
		{
			StatusMessage = string_;
			return;
		}
		eOoNdfI3QSd();
		OnPropertyChanged("CatalogCountDisplay");
		StatusMessage = "Da xoa tiet dien " + selectedCatalogSection.SectionName + ".";
	}

	public void R9mNd6JXWkX()
	{
		try
		{
			y1dhwPJkOZZ("Cap nhat tiet dien vao mo hinh");
			int num = 0;
			foreach (HtSectionCatalogItem catalogSection in CatalogSections)
			{
				if (string.IsNullOrWhiteSpace(catalogSection.SectionName))
				{
					continue;
				}
				string item = catalogSection.SectionName.Trim();
				string type = catalogSection.Type;
				if (type == null || !type.Equals("Column", StringComparison.OrdinalIgnoreCase))
				{
					if (!AvailableBeamSections.Contains(item))
					{
						AvailableBeamSections.Add(item);
					}
				}
				else if (!AvailableColumnSections.Contains(item))
				{
					AvailableColumnSections.Add(item);
				}
			}
			foreach (HtSectionCatalogItem pVYGSXlPteq in (SelectedCatalogSection == null) ? CatalogSections.ToList() : new List<HtSectionCatalogItem> { SelectedCatalogSection })
			{
				if (string.IsNullOrWhiteSpace(pVYGSXlPteq.SectionName))
				{
					continue;
				}
				double num2 = pVYGSXlPteq.WidthB / 1000.0;
				double num3 = pVYGSXlPteq.DepthH / 1000.0;
				if (num2 <= 0.0 || num3 <= 0.0)
				{
					continue;
				}
				foreach (HtBeam item2 in Engine.Beams.Where((HtBeam x) => string.Equals(x.SectionName, pVYGSXlPteq.SectionName, StringComparison.OrdinalIgnoreCase)))
				{
					item2.Width = num2;
					item2.Height = num3;
					item2.SectionItem = pVYGSXlPteq;
					num++;
				}
				foreach (HtColumn item3 in Engine.Columns.Where((HtColumn x) => string.Equals(x.SectionName, pVYGSXlPteq.SectionName, StringComparison.OrdinalIgnoreCase)))
				{
					item3.Width = num2;
					item3.Height = num3;
					item3.SectionItem = pVYGSXlPteq;
					num++;
				}
				if (FoundationEngine == null)
				{
					continue;
				}
				foreach (HtTieBeamModel item4 in FoundationEngine.TieBeams.Where((HtTieBeamModel x) => string.Equals(x.SelectedSection, pVYGSXlPteq.SectionName, StringComparison.OrdinalIgnoreCase) || string.Equals(x.SectionDisplay, pVYGSXlPteq.SectionName, StringComparison.OrdinalIgnoreCase)))
				{
					item4.Width = num2;
					item4.Height = num3;
					num++;
				}
				foreach (HtStripFootingModel item5 in FoundationEngine.StripFootings.Where((HtStripFootingModel x) => string.Equals(x.SelectedSection, pVYGSXlPteq.SectionName, StringComparison.OrdinalIgnoreCase) || string.Equals(x.BeamSectionDisplay, pVYGSXlPteq.SectionName, StringComparison.OrdinalIgnoreCase)))
				{
					item5.BeamWidth = num2;
					item5.BeamHeight = num3;
					num++;
				}
			}
			StatusMessage = $"Da dong bo tiet dien vao danh muc & cap nhat {num} cau kien trong mo hinh.";
			LPHNp4Sdfqc();
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi cap nhat tiet dien: " + ex.Message;
		}
	}

	public void hh7Ndr5bDFs()
	{
		try
		{
			y1dhwPJkOZZ("Them vat lieu moi");
			int value = DefinedMaterials.Count + 1;
			HtMaterialDefinition htMaterialDefinition2 = new HtMaterialDefinition
			{
				Name = $"CustomMat_{value}",
				Type = "Concrete",
				E = 30000000.0,
				Nu = 0.2,
				Density = 25.0,
				Rb = 14.5,
				Rbt = 1.05
			};
			DefinedMaterials.Add(htMaterialDefinition2);
			ConcreteMaterials.Add(htMaterialDefinition2);
			AllStructuralMaterials.Add(htMaterialDefinition2);
			SelectedDefinedMaterial = htMaterialDefinition2;
			StatusMessage = "Da them vat lieu " + htMaterialDefinition2.Name + " vao thu vien. Ban co the sua truc tiep tren bang.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi them vat lieu: " + ex.Message;
		}
	}

	public void qDsNdXufiJm()
	{
		if (SelectedDefinedMaterial != null)
		{
			try
			{
				y1dhwPJkOZZ("Xoa vat lieu " + SelectedDefinedMaterial.Name);
				HtMaterialDefinition selectedDefinedMaterial = SelectedDefinedMaterial;
				DefinedMaterials.Remove(selectedDefinedMaterial);
				if (ConcreteMaterials.Contains(selectedDefinedMaterial))
				{
					ConcreteMaterials.Remove(selectedDefinedMaterial);
				}
				if (SteelMaterials.Contains(selectedDefinedMaterial))
				{
					SteelMaterials.Remove(selectedDefinedMaterial);
				}
				if (RebarMaterials.Contains(selectedDefinedMaterial))
				{
					RebarMaterials.Remove(selectedDefinedMaterial);
				}
				if (AllStructuralMaterials.Contains(selectedDefinedMaterial))
				{
					AllStructuralMaterials.Remove(selectedDefinedMaterial);
				}
				SelectedDefinedMaterial = DefinedMaterials.FirstOrDefault();
				StatusMessage = "Da xoa vat lieu " + selectedDefinedMaterial.Name + " khoi thu vien.";
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Loi xoa vat lieu: " + ex.Message;
				return;
			}
		}
		StatusMessage = "Vui long chon vat lieu can xoa trong bang.";
	}

	public void r6HNd0IicUa()
	{
		if (SelectedDefinedMaterial == null)
		{
			StatusMessage = "Vui long chon vat lieu trong thu vien de cap nhat vao mo hinh.";
			return;
		}
		try
		{
			y1dhwPJkOZZ("Cap nhat vat lieu " + SelectedDefinedMaterial.Name + " vao mo hinh");
			HtMaterialDefinition selectedDefinedMaterial = SelectedDefinedMaterial;
			int num = 0;
			if (!(selectedDefinedMaterial.Type == "Concrete"))
			{
				if (!(selectedDefinedMaterial.Type == "Steel"))
				{
					if (selectedDefinedMaterial.Type == "Rebar")
					{
						SelectedRebarMaterial = selectedDefinedMaterial;
					}
				}
				else
				{
					List<HtBeam> list;
					if (SelectedBeams.Count > 0)
					{
						list = SelectedBeams.ToList();
					}
					else
					{
						list = ((yiTcxzOangB != null) ? new List<HtBeam> { yiTcxzOangB } : Engine.Beams.ToList());
					}
					List<HtColumn> list2;
					if (SelectedColumns.Count > 0)
					{
						list2 = SelectedColumns.ToList();
					}
					else
					{
						list2 = ((JS0cmVKROx6 != null) ? new List<HtColumn> { JS0cmVKROx6 } : Engine.Columns.ToList());
					}
					foreach (HtBeam item in list)
					{
						if (FemMaterialLibrary.eZ4NI4fVOeB(Engine, item.SectionItem, selectedDefinedMaterial))
						{
							FemMaterialLibrary.D6mNIgOuPbF(Engine, item, selectedDefinedMaterial);
							num++;
						}
					}
					foreach (HtColumn item2 in list2)
					{
						if (FemMaterialLibrary.eZ4NI4fVOeB(Engine, item2.SectionItem, selectedDefinedMaterial))
						{
							FemMaterialLibrary.hNHNIaUTHOP(Engine, item2, selectedDefinedMaterial);
							num++;
						}
					}
					if (Engine.FemModel != null)
					{
						foreach (FemMember member in Engine.FemModel.Members)
						{
							if (member.Beam != null && list.Contains(member.Beam))
							{
								member.Section.E = member.Beam.E;
							}
							if (member.Column != null && list2.Contains(member.Column))
							{
								member.Section.E = member.Column.E;
							}
						}
					}
				}
			}
			else
			{
				List<HtBeam> list3;
				if (SelectedBeams.Count > 0)
				{
					list3 = SelectedBeams.ToList();
				}
				else
				{
					list3 = ((yiTcxzOangB != null) ? new List<HtBeam> { yiTcxzOangB } : Engine.Beams.ToList());
				}
				List<HtColumn> list4;
				if (SelectedColumns.Count <= 0)
				{
					list4 = ((JS0cmVKROx6 != null) ? new List<HtColumn> { JS0cmVKROx6 } : Engine.Columns.ToList());
				}
				else
				{
					list4 = SelectedColumns.ToList();
				}
				List<HtSlab> list5;
				if (SelectedSlabs.Count <= 0)
				{
					list5 = ((CLHcmnJSP6J != null) ? new List<HtSlab> { CLHcmnJSP6J } : Engine.Slabs.ToList());
				}
				else
				{
					list5 = SelectedSlabs.ToList();
				}
				foreach (HtBeam item3 in list3)
				{
					if (FemMaterialLibrary.eZ4NI4fVOeB(Engine, item3.SectionItem, selectedDefinedMaterial))
					{
						FemMaterialLibrary.D6mNIgOuPbF(Engine, item3, selectedDefinedMaterial);
						num++;
					}
				}
				foreach (HtColumn item4 in list4)
				{
					if (FemMaterialLibrary.eZ4NI4fVOeB(Engine, item4.SectionItem, selectedDefinedMaterial))
					{
						FemMaterialLibrary.hNHNIaUTHOP(Engine, item4, selectedDefinedMaterial);
						num++;
					}
				}
				foreach (HtSlab item5 in list5)
				{
					FemMaterialLibrary.hKjNIK8iULA(Engine, item5, selectedDefinedMaterial);
					num++;
				}
				if (Engine.FemModel != null)
				{
					foreach (FemMember member2 in Engine.FemModel.Members)
					{
						if (member2.Beam != null && list3.Contains(member2.Beam))
						{
							member2.Section.E = member2.Beam.E;
						}
						if (member2.Column != null && list4.Contains(member2.Column))
						{
							member2.Section.E = member2.Column.E;
						}
					}
					foreach (FemPanel panel in Engine.FemModel.Panels)
					{
						panel.E = selectedDefinedMaterial.E;
						panel.Nu = selectedDefinedMaterial.Nu;
						panel.B0yNSI3XRve = selectedDefinedMaterial.Density;
					}
				}
				if (FoundationEngine != null)
				{
					foreach (HtStripFootingModel stripFooting in FoundationEngine.StripFootings)
					{
						stripFooting.ConcreteGrade = selectedDefinedMaterial.Name;
					}
					foreach (HtTieBeamModel tieBeam in FoundationEngine.TieBeams)
					{
						tieBeam.ConcreteGrade = selectedDefinedMaterial.Name;
					}
				}
				SelectedBeamMaterial = selectedDefinedMaterial;
				SelectedColumnMaterial = selectedDefinedMaterial;
				SelectedSlabMaterial = selectedDefinedMaterial;
			}
			eOoNdfI3QSd();
			StatusMessage = $"Da cap nhat vat lieu '{selectedDefinedMaterial.Name}' (E={selectedDefinedMaterial.EDisplay}) cho {num} cau kien trong mo hinh.";
			LPHNp4Sdfqc();
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi cap nhat vat lieu: " + ex.Message;
		}
	}

	private void qQcNd2omkJH()
	{
		DefinedMaterials.Clear();
		ConcreteMaterials.Clear();
		SteelMaterials.Clear();
		RebarMaterials.Clear();
		AllStructuralMaterials.Clear();
		HtMaterialDefinition htMaterialDefinition2 = new HtMaterialDefinition
		{
			Name = "B15",
			Type = "Concrete",
			E = 24000000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 8.5,
			Rbt = 0.75
		};
		HtMaterialDefinition htMaterialDefinition3 = new HtMaterialDefinition
		{
			Name = "B20",
			Type = "Concrete",
			E = 27500000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 11.5,
			Rbt = 0.9
		};
		HtMaterialDefinition htMaterialDefinition4 = new HtMaterialDefinition
		{
			Name = "B22.5 (M300)",
			Type = "Concrete",
			E = 29000000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 13.0,
			Rbt = 0.98
		};
		HtMaterialDefinition htMaterialDefinition5 = new HtMaterialDefinition
		{
			Name = "B25",
			Type = "Concrete",
			E = 30000000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 14.5,
			Rbt = 1.05
		};
		HtMaterialDefinition htMaterialDefinition6 = new HtMaterialDefinition
		{
			Name = "B30",
			Type = "Concrete",
			E = 32500000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 17.0,
			Rbt = 1.15
		};
		HtMaterialDefinition htMaterialDefinition7 = new HtMaterialDefinition
		{
			Name = "B35",
			Type = "Concrete",
			E = 34500000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 19.5,
			Rbt = 1.3
		};
		HtMaterialDefinition htMaterialDefinition8 = new HtMaterialDefinition
		{
			Name = "B40",
			Type = "Concrete",
			E = 36000000.0,
			Nu = 0.2,
			Density = 25.0,
			Rb = 22.0,
			Rbt = 1.4
		};
		HtMaterialDefinition htMaterialDefinition9 = new HtMaterialDefinition
		{
			Name = "CB240-T",
			Type = "Rebar",
			E = 200000000.0,
			Rs = 210.0
		};
		HtMaterialDefinition htMaterialDefinition10 = new HtMaterialDefinition
		{
			Name = "CB300-V",
			Type = "Rebar",
			E = 200000000.0,
			Rs = 260.0
		};
		HtMaterialDefinition htMaterialDefinition11 = new HtMaterialDefinition
		{
			Name = "CB400-V",
			Type = "Rebar",
			E = 200000000.0,
			Rs = 350.0
		};
		HtMaterialDefinition htMaterialDefinition12 = new HtMaterialDefinition
		{
			Name = "CB500-V",
			Type = "Rebar",
			E = 200000000.0,
			Rs = 435.0
		};
		HtMaterialDefinition htMaterialDefinition13 = new HtMaterialDefinition
		{
			Name = "SS400",
			Type = "Steel",
			E = 206000000.0,
			Nu = 0.3,
			Density = 78.5,
			Fy = 235.0,
			Fu = 400.0
		};
		HtMaterialDefinition htMaterialDefinition14 = new HtMaterialDefinition
		{
			Name = "Q235",
			Type = "Steel",
			E = 206000000.0,
			Nu = 0.3,
			Density = 78.5,
			Fy = 235.0,
			Fu = 370.0
		};
		HtMaterialDefinition htMaterialDefinition15 = new HtMaterialDefinition
		{
			Name = "Q345",
			Type = "Steel",
			E = 206000000.0,
			Nu = 0.3,
			Density = 78.5,
			Fy = 345.0,
			Fu = 490.0
		};
		HtMaterialDefinition htMaterialDefinition16 = new HtMaterialDefinition
		{
			Name = "A36",
			Type = "Steel",
			E = 200000000.0,
			Nu = 0.3,
			Density = 78.5,
			Fy = 250.0,
			Fu = 400.0
		};
		HtMaterialDefinition htMaterialDefinition17 = new HtMaterialDefinition
		{
			Name = "A572 Gr50",
			Type = "Steel",
			E = 200000000.0,
			Nu = 0.3,
			Density = 78.5,
			Fy = 345.0,
			Fu = 450.0
		};
		HtMaterialDefinition[] array = new HtMaterialDefinition[16]
		{
			htMaterialDefinition2, htMaterialDefinition3, htMaterialDefinition4, htMaterialDefinition5, htMaterialDefinition6, htMaterialDefinition7, htMaterialDefinition8, htMaterialDefinition9, htMaterialDefinition10, htMaterialDefinition11,
			htMaterialDefinition12, htMaterialDefinition13, htMaterialDefinition14, htMaterialDefinition15, htMaterialDefinition16, htMaterialDefinition17
		};
		foreach (HtMaterialDefinition htMaterialDefinition18 in array)
		{
			DefinedMaterials.Add(htMaterialDefinition18);
			if (htMaterialDefinition18.Type == "Concrete")
			{
				ConcreteMaterials.Add(htMaterialDefinition18);
				AllStructuralMaterials.Add(htMaterialDefinition18);
			}
			else if (!(htMaterialDefinition18.Type == "Steel"))
			{
				RebarMaterials.Add(htMaterialDefinition18);
			}
			else
			{
				SteelMaterials.Add(htMaterialDefinition18);
				AllStructuralMaterials.Add(htMaterialDefinition18);
			}
		}
		qEfcejCkv5f = htMaterialDefinition3;
		v9ZceNGxwaj = htMaterialDefinition3;
		XBtcec4dACb = htMaterialDefinition3;
		mu6cC4Etiwm = htMaterialDefinition11;
		RtpNdPSGsCg();
	}

	public void eOoNdfI3QSd()
	{
		FemMaterialLibrary.HZHNIFNvIjl(Engine, SelectedBeamMaterial?.Name);
		List<HtSectionCatalogItem> list = Engine.Sections.OrderBy((HtSectionCatalogItem x) => (!FemMaterialLibrary.IsSlab(x)) ? (string.Equals(x.Type, "Column", StringComparison.OrdinalIgnoreCase) ? 1 : 0) : 2).ThenBy((HtSectionCatalogItem x) => x.SectionName, StringComparer.OrdinalIgnoreCase).ToList();
		bool flag = !CatalogSections.SequenceEqual(list);
		foreach (HtSectionCatalogItem item in list)
		{
			int num = FemMaterialLibrary.GqpNIk74wRF(Engine, item);
			if (item.Count != num)
			{
				item.Count = num;
				flag = true;
			}
		}
		if (flag)
		{
			HtSectionCatalogItem htSectionCatalogItem = kTjcevyOh00;
			CatalogSections.Clear();
			foreach (HtSectionCatalogItem item2 in list)
			{
				CatalogSections.Add(item2);
			}
			if (htSectionCatalogItem != null && list.Contains(htSectionCatalogItem))
			{
				SelectedCatalogSection = htSectionCatalogItem;
			}
		}
		List<HtSectionCatalogItem> list2 = list.Where((HtSectionCatalogItem x) => !FemMaterialLibrary.IsSlab(x)).ToList();
		P1bNtDoUO0T(list2);
		ENKNdI3BmUB(AvailableColumnSections, from x in list2
			where string.Equals(x.Type, "Column", StringComparison.OrdinalIgnoreCase)
			select x.SectionName);
		ENKNdI3BmUB(AvailableBeamSections, from x in list2
			where !string.Equals(x.Type, "Column", StringComparison.OrdinalIgnoreCase)
			select x.SectionName);
		if (!AvailableBeamSections.Contains(s1pceI3HdH2) && !FemMaterialLibrary.AniNIuOVB1x(s1pceI3HdH2, out var double_, out var double_2) && AvailableBeamSections.Count > 0)
		{
			SelectedBeamSection = (AvailableBeamSections.Contains("D220x400") ? "D220x400" : AvailableBeamSections[0]);
		}
		if (!AvailableColumnSections.Contains(ToAceSpMoJJ) && !FemMaterialLibrary.AniNIuOVB1x(ToAceSpMoJJ, out double_2, out double_) && AvailableColumnSections.Count > 0)
		{
			SelectedColumnSection = (AvailableColumnSections.Contains("C220x300") ? "C220x300" : AvailableColumnSections[0]);
		}
		OnPropertyChanged("CatalogCountDisplay");
	}

	private static void ENKNdI3BmUB(ObservableCollection<string> observableCollection_68, IEnumerable<string> ienumerable_0)
	{
		List<string> list = ienumerable_0.Where((string n) => !string.IsNullOrWhiteSpace(n)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		for (int num = observableCollection_68.Count - 1; num >= 0; num--)
		{
			if (!list.Contains(observableCollection_68[num], StringComparer.OrdinalIgnoreCase))
			{
				observableCollection_68.RemoveAt(num);
			}
		}
		foreach (string item in list)
		{
			if (!observableCollection_68.Contains(item, StringComparer.OrdinalIgnoreCase))
			{
				observableCollection_68.Add(item);
			}
		}
	}

	public HtSectionCatalogItem? Is8NdyUSihO(string string_104)
	{
		bool flag = string.Equals(string_104, "Column", StringComparison.OrdinalIgnoreCase);
		string input = ((!flag) ? SelectedBeamSection : SelectedColumnSection);
		HtMaterialDefinition? htMaterialDefinition2;
		if (!flag)
		{
			htMaterialDefinition2 = SelectedBeamMaterial;
			if (htMaterialDefinition2 == null)
			{
				goto IL_0022;
			}
		}
		else
		{
			htMaterialDefinition2 = SelectedColumnMaterial;
			if (htMaterialDefinition2 == null)
			{
				goto IL_0022;
			}
		}
		object obj = htMaterialDefinition2.Name;
		goto IL_0024;
		IL_0022:
		obj = null;
		goto IL_0024;
		IL_0024:
		string currentMaterialName = (string)obj;
		HtSectionCatalogItem htSectionCatalogItem = FemMaterialLibrary.Ed0NIOtk6c0(Engine, string_104, input, currentMaterialName, out var string_105);
		if (htSectionCatalogItem != null)
		{
			if (!CatalogSections.Contains(htSectionCatalogItem))
			{
				eOoNdfI3QSd();
			}
			return htSectionCatalogItem;
		}
		StatusMessage = string_105;
		return null;
	}

	public void LN4NdSqkkwx()
	{
		RtpNdPSGsCg();
		LoadAssignmentResult loadAssignmentResult = FemMaterialLibrary.SSBNItimGwo(Engine);
		uLkNdRfamn4();
		eOoNdfI3QSd();
		JK4Nt650gZF(loadAssignmentResult);
		if (loadAssignmentResult.Assigned > 0 && loadAssignmentResult.Warnings.Count > 0)
		{
			StatusMessage = $"Canh bao tiet dien ({loadAssignmentResult.Warnings.Count}): {loadAssignmentResult.Warnings[0]}";
		}
		List<SlabForceResultRow> list = new List<SlabForceResultRow>();
		if (HasValidResults)
		{
			if (Engine.Beams.Count > 0)
			{
				foreach (HtBeam b in Engine.Beams.Where((HtBeam htBeam) => !htBeam.IsNullSection))
				{
					HtLevel htLevel = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == b.Story);
					string story = ((htLevel == null) ? $"Story {b.Story}" : htLevel.Name);
					list.Add(new SlabForceResultRow
					{
						ElementName = b.Name,
						Section = b.SectionDisplay,
						Story = story,
						Mleft = b.Mleft,
						Mmid = b.Mmid,
						Mright = b.Mright,
						Vmax = Math.Max(Math.Abs(b.Vleft), Math.Abs(b.Vright)),
						N = (b.Stations.OrderByDescending((HtStationForce v) => Math.Abs(v.N)).FirstOrDefault()?.N ?? 0.0),
						GoverningCombo = A2oclPX9UJK
					});
				}
			}
			if (Engine.Columns.Count > 0)
			{
				foreach (HtColumn c in Engine.Columns)
				{
					HtLevel htLevel2 = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == c.Story);
					string story2 = ((htLevel2 != null) ? htLevel2.Name : $"Story {c.Story}");
					list.Add(new SlabForceResultRow
					{
						ElementName = c.Name,
						Section = c.SectionDisplay,
						Story = story2,
						Mleft = c.M3_bot,
						Mmid = (c.M3_top + c.M3_bot) / 2.0,
						Mright = c.M3_top,
						Vmax = Math.Abs(c.M3_top - c.M3_bot) / Math.Max(c.L, 0.1),
						N = c.N,
						GoverningCombo = A2oclPX9UJK
					});
				}
			}
			if (Engine.Slabs.Count > 0 && Engine.ShellMesh.Count > 0)
			{
				foreach (HtSlab LCnGS8h75kW in Engine.Slabs)
				{
					HtLevel htLevel3 = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == LCnGS8h75kW.Story);
					string story3 = ((htLevel3 == null) ? $"Story {LCnGS8h75kW.Story}" : htLevel3.Name);
					List<HtShellQuad> list2 = hdpNpELqZsZ(LCnGS8h75kW);
					if (list2.Count > 0)
					{
						list.Add(new SlabForceResultRow
						{
							ElementName = (string.IsNullOrEmpty(LCnGS8h75kW.Name) ? $"Slab S{LCnGS8h75kW.Story}-B{LCnGS8h75kW.Bay}" : LCnGS8h75kW.Name),
							Section = $"h={Math.Round(LCnGS8h75kW.Thickness * 1000.0)}mm",
							Story = story3,
							Mleft = list2.Max((HtShellQuad q) => q.Mxx),
							Mmid = list2.Min((HtShellQuad q) => q.Myy),
							Mright = list2.Max((HtShellQuad q) => Math.Abs(q.Mxy)),
							Vmax = list2.Max((HtShellQuad q) => Math.Max(Math.Abs(q.Vxz), Math.Abs(q.Vyz))),
							N = list2.Max((HtShellQuad q) => Math.Abs(q.Uz)),
							GoverningCombo = A2oclPX9UJK
						});
					}
				}
			}
		}
		ForceEnvelopes.Ph6NFmIXEFS(list);
		OnPropertyChanged("BeamForces");
		OnPropertyChanged("ColumnForces");
		OnPropertyChanged("ForceEnvelopes");
		SolverLogs.Clear();
		string text = DateTime.Now.ToString("HH:mm:ss");
		SolverLogs.Add($"[{text}] Nguon mo hinh: {cM1cUnBUdZ9.ToUpper()} ({ProjectTitle}).");
		SolverLogs.Add($"[{text}] So luong cau kien: {Engine.Beams.Count} dam, {Engine.Columns.Count} cot, {Engine.Slabs.Count} san, {Engine.Nodes.Count} nut.");
		SolverLogs.Add($"[{text}] Thu vien tiet dien: Da nhan dien {CatalogSections.Count} loai tiet dien.");
		if (HasValidResults && Engine.FemModel != null)
		{
			SolverLogs.Add($"[{text}] Loi FEM: Da giai cho to hop '{A2oclPX9UJK}'. Sai so can bang: {Engine.FemModel.y8KNWwmDgQF:E2}.");
			SolverLogs.Add($"[{text}] Tong tai trong Fz = {Engine.FemModel.ydvNWQTuM4l.Z:F2} kN, Tong phan luc Rz = {Engine.FemModel.jOcNW6uEPre.Z:F2} kN.");
			if (Engine.DesignStrips.Count > 0)
			{
				Engine.F6JN55VFkam();
			}
			if (Engine.FemModel.I16NWZjLyMo.Count > 0)
			{
				SolverLogs.Add($"[{text}] Canh bao luoi/lien ket: Co {Engine.FemModel.I16NWZjLyMo.Count} phan tu can kiem tra tai tab 'Diagnostics & Finder' (Revit ID, toa do 3D).");
			}
		}
		else
		{
			SolverLogs.Add("[" + text + "] Chua co ket qua hop le: " + StatusMessage);
			FemSolverModel? femModel = Engine.FemModel;
			if (femModel != null && femModel.I16NWZjLyMo.Count > 0)
			{
				SolverLogs.Add($"[{text}] Co {Engine.FemModel.I16NWZjLyMo.Count} phan tu loi duoc ghi nhan. Xem tab 'Diagnostics & Finder' de chon truc tiep trong Revit.");
			}
		}
		if (RebarDemands.Count > 0)
		{
			SolverLogs.Add($"[{text}] Tinh cot thep TCVN 5574:2018: Da tinh toan cho {RebarDemands.Count} phan tu dam.");
		}
		xuwNYUXLXOl();
		Gg2NpBbOYlk();
		cm8NpvJiIjI();
	}

	public void OQFNdWhaJ4J()
	{
		try
		{
			List<HtStoryMass> list = ModalAnalysisCalculator.vy7NuWTQ0GL(Engine);
			if (list.Count == 0)
			{
				StatusMessage = "Khong tim thay tang hop le de phan tich dao dong.";
				return;
			}
			List<HtStoryMass> source = StoryMassItems.ToList();
			ModalAnalysisResult modalAnalysisResult = ModalAnalysisCalculator.WStNu8M1nbE(list, Engine);
			Engine.ModalResult = modalAnalysisResult;
			foreach (HtStoryMass s in list)
			{
				HtStoryMass htStoryMass = source.FirstOrDefault((HtStoryMass p) => p.StoryIndex == s.StoryIndex || Math.Abs(p.Elevation - s.Elevation) < 0.1);
				if (htStoryMass != null)
				{
					s.IsWindActive = htStoryMass.IsWindActive;
					s.Fx = htStoryMass.Fx;
					s.Fy = htStoryMass.Fy;
					s.FkX = htStoryMass.FkX;
					s.FttX = htStoryMass.FttX;
					s.FkY = htStoryMass.FkY;
					s.FttY = htStoryMass.FttY;
					s.Kze = htStoryMass.Kze;
					if (!(htStoryMass.Bx <= 0.0))
					{
						s.Bx = htStoryMass.Bx;
					}
					if (!(htStoryMass.By <= 0.0))
					{
						s.By = htStoryMass.By;
					}
					if (htStoryMass.StoryHeight > 0.0)
					{
						s.StoryHeight = htStoryMass.StoryHeight;
					}
				}
			}
			StoryMassItems.Clear();
			foreach (HtStoryMass item in list)
			{
				StoryMassItems.Add(item);
			}
			Engine.StoryMasses = StoryMassItems.ToList();
			CbdNpnYJ4E8();
			ModalModes.Clear();
			if (modalAnalysisResult.Modes != null)
			{
				foreach (ModalModeItem mode in modalAnalysisResult.Modes)
				{
					ModalModes.Add(mode);
				}
			}
			ModalT1X = modalAnalysisResult.T1X;
			ModalT1Y = modalAnalysisResult.T1Y;
			ModalFreq1X = modalAnalysisResult.Freq1X;
			ModalFreq1Y = modalAnalysisResult.Freq1Y;
			ModalMassRatioX = modalAnalysisResult.MassRatioX;
			ModalMassRatioY = modalAnalysisResult.MassRatioY;
			ModalTotalBuildingMass = modalAnalysisResult.TotalBuildingMass;
			WindStatusSummary = $"Modal: T1x={ModalT1X:F3}s ({ModalMassRatioX:F0}%), T1y={ModalT1Y:F3}s ({ModalMassRatioY:F0}%), M={ModalTotalBuildingMass:F1}T";
			StatusMessage = $"Phan tich modal hoan tat: T1X = {ModalT1X:F3}s, T1Y = {ModalT1Y:F3}s, Tong khoi luong = {ModalTotalBuildingMass:F1} tan ({ModalModes.Count} modes).";
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi phan tich modal: " + ex.Message;
		}
	}

	public void mlVhwXq74Hw()
	{
		AvailableCaseItems.Clear();
		if (!(MnUclR3HbuP == "combo"))
		{
			if (Engine.RevitLoadCases.Count > 0)
			{
				foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
				{
					AvailableCaseItems.Add(revitLoadCase.Name);
				}
			}
			else
			{
				AvailableCaseItems.Add("Dead");
				AvailableCaseItems.Add("WALL");
				AvailableCaseItems.Add("SDL");
				AvailableCaseItems.Add("LL");
			}
		}
		else if (Engine.RevitCombinations.Count <= 0)
		{
			if (!IsRevitModel || Engine.RevitLoadCases.Count <= 0)
			{
				AvailableCaseItems.Add("UCOMBO1");
			}
			else
			{
				foreach (HtRevitLoadCase revitLoadCase2 in Engine.RevitLoadCases)
				{
					AvailableCaseItems.Add(revitLoadCase2.Name);
				}
			}
		}
		else
		{
			foreach (HtRevitLoadCombination revitCombination in Engine.RevitCombinations)
			{
				AvailableCaseItems.Add(revitCombination.Name);
			}
		}
		AvailableCombos.Clear();
		foreach (string availableCaseItem in AvailableCaseItems)
		{
			AvailableCombos.Add(availableCaseItem);
		}
		if (!AvailableCaseItems.Contains(A2oclPX9UJK) && AvailableCaseItems.Count > 0)
		{
			A2oclPX9UJK = AvailableCaseItems[0];
			OnPropertyChanged("ActiveCase");
		}
		nOsNYrFtduZ();
	}

	public void EVANd8nXxqR()
	{
		List<string> list = new List<string>();
		foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
		{
			if (!string.IsNullOrWhiteSpace(revitLoadCase.Name) && !list.Contains(revitLoadCase.Name, StringComparer.OrdinalIgnoreCase))
			{
				list.Add(revitLoadCase.Name);
			}
		}
		if (list.Count == 0)
		{
			list = new List<string> { "WALL", "SDL", "LIVE", "Dead", "WINDX", "WINDY" };
		}
		if (!list.Contains("WALL", StringComparer.OrdinalIgnoreCase))
		{
			list.Insert(0, "WALL");
		}
		if (!list.Contains("SDL", StringComparer.OrdinalIgnoreCase))
		{
			list.Add("SDL");
		}
		if (!list.Contains("LIVE", StringComparer.OrdinalIgnoreCase))
		{
			list.Add("LIVE");
		}
		if (AvailableLoadCaseNames.SequenceEqual(list))
		{
			return;
		}
		AvailableLoadCaseNames.Clear();
		foreach (string item in list)
		{
			AvailableLoadCaseNames.Add(item);
		}
	}

	private void KSKNd52bagH(HtRevitLoadCase htRevitLoadCase_1)
	{
		htRevitLoadCase_1.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "IsSelfWeight" && sender is HtRevitLoadCase { IsSelfWeight: not false } htRevitLoadCase)
			{
				foreach (HtRevitLoadCase displayLoadCase in DisplayLoadCases)
				{
					if (displayLoadCase != htRevitLoadCase && displayLoadCase.IsSelfWeight)
					{
						displayLoadCase.IsSelfWeight = false;
					}
				}
				foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
				{
					if (revitLoadCase != htRevitLoadCase && revitLoadCase.IsSelfWeight)
					{
						revitLoadCase.IsSelfWeight = false;
					}
				}
				mTbNp2tpDPX();
			}
		};
	}

	public void CkThwIcNTNH()
	{
		if (Engine.FemModel == null)
		{
			HtFemAnalysisRunner.AwFN5nfovyq(Engine);
		}
		if (Engine.FemModel == null)
		{
			return;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (FemFrameLoad load in Engine.FemModel.Loads)
		{
			if (!load.lNJNSK8uVjR && !string.IsNullOrEmpty(load.Case))
			{
				dictionary[load.Case] = ((!dictionary.TryGetValue(load.Case, out var value)) ? 1 : (value + 1));
			}
		}
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (FemPanelLoad item in Engine.FemModel.matNWcob2df)
		{
			if (!string.IsNullOrEmpty(item.Case))
			{
				dictionary2[item.Case] = ((!dictionary2.TryGetValue(item.Case, out var value2)) ? 1 : (value2 + 1));
			}
		}
		foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
		{
			revitLoadCase.LineLoadsCount = (dictionary.TryGetValue(revitLoadCase.Name, out var value3) ? value3 : 0);
			revitLoadCase.AreaLoadsCount = (dictionary2.TryGetValue(revitLoadCase.Name, out var value4) ? value4 : 0);
		}
		if (DisplayLoadCases.Count == Engine.RevitLoadCases.Count)
		{
			for (int i = 0; i < DisplayLoadCases.Count; i++)
			{
				HtRevitLoadCase htRevitLoadCase = DisplayLoadCases[i];
				htRevitLoadCase.LineLoadsCount = (dictionary.TryGetValue(htRevitLoadCase.Name, out var value5) ? value5 : 0);
				htRevitLoadCase.AreaLoadsCount = (dictionary2.TryGetValue(htRevitLoadCase.Name, out var value6) ? value6 : 0);
			}
		}
		else
		{
			DisplayLoadCases.Clear();
			foreach (HtRevitLoadCase revitLoadCase2 in Engine.RevitLoadCases)
			{
				KSKNd52bagH(revitLoadCase2);
				DisplayLoadCases.Add(revitLoadCase2);
			}
		}
		EVANd8nXxqR();
	}

	public void kqaNdubsP1y()
	{
		if (SelectedWallConfig != null)
		{
			double areaLoadTC = SelectedWallConfig.GetAreaLoadTC();
			double num = Math.Max(0.0, WallHeight - WallBeamSubHeight);
			double value = areaLoadTC * num * WallDoorRatio;
			FrameLoadUniformQ = Math.Round(value, 2);
			OnPropertyChanged("FrameLoadUniformQ");
		}
	}

	public void rmgNd1XEyT9()
	{
		List<HtBeam> list;
		if (SelectedBeams.Count > 0)
		{
			list = SelectedBeams.ToList();
		}
		else
		{
			list = ((yiTcxzOangB != null) ? new List<HtBeam> { yiTcxzOangB } : new List<HtBeam>());
		}
		if (list.Count != 0)
		{
			y1dhwPJkOZZ("Gan tai trong dam");
			int i = 0;
			string fV8GS7WtJIA = (string.IsNullOrWhiteSpace(FrameLoadCase) ? "WALL" : FrameLoadCase.Trim());
			using (List<HtBeam>.Enumerator enumerator = list.GetEnumerator())
			{
				HtBeam current;
				for (; enumerator.MoveNext(); current.QWall = (current.CaseLineLoads.ContainsKey("WALL") ? current.CaseLineLoads["WALL"] : 0.0), current.QTotal = current.QSelfWeight + current.QWall + current.QSlab, i++)
				{
					current = enumerator.Current;
					if (!IsPartialBeamLoad)
					{
						current.PartialLoads.RemoveAll((HtBeamPartialLoad p) => p.LoadCase.Equals(fV8GS7WtJIA, StringComparison.OrdinalIgnoreCase));
						current.CaseLineLoads[fV8GS7WtJIA] = FrameLoadUniformQ;
						continue;
					}
					double num = Math.Max(0.0, PartialLoadStartOffset);
					double num2 = Math.Min(current.L - num, Math.Max(0.1, PartialLoadLength));
					if (num2 <= 0.0)
					{
						num2 = Math.Min(current.L, 2.0);
					}
					current.PartialLoads.RemoveAll((HtBeamPartialLoad p) => p.LoadCase.Equals(fV8GS7WtJIA, StringComparison.OrdinalIgnoreCase));
					List<HtBeamPartialLoad> partialLoads = current.PartialLoads;
					HtBeamPartialLoad htBeamPartialLoad = new HtBeamPartialLoad
					{
						LoadCase = fV8GS7WtJIA,
						Q = FrameLoadUniformQ,
						StartOffset = num,
						Length = num2
					};
					AnalyticalWallLoadConfig? selectedWallConfig = SelectedWallConfig;
					object obj;
					if (selectedWallConfig != null)
					{
						obj = selectedWallConfig.TenCauTao;
						if (obj != null)
						{
							goto IL_0196;
						}
					}
					else
					{
						obj = null;
					}
					obj = "Tai tuong";
					goto IL_0196;
					IL_0196:
					htBeamPartialLoad.Description = (string)obj;
					partialLoads.Add(htBeamPartialLoad);
					double value = FrameLoadUniformQ * num2 / current.L;
					current.CaseLineLoads[fV8GS7WtJIA] = Math.Round(value, 3);
				}
			}
			StatusMessage = (IsPartialBeamLoad ? $"Da gan tai mot phan (case={fV8GS7WtJIA}, q={FrameLoadUniformQ} kN/m, d1={PartialLoadStartOffset}m, L={PartialLoadLength}m) cho {i} dam." : $"Da gan tai toan bo dam (case={fV8GS7WtJIA}, q={FrameLoadUniformQ} kN/m) cho {i} dam.");
			HtFemAnalysisRunner.AwFN5nfovyq(Engine);
			CkThwIcNTNH();
			DCkcHtDjxdb?.Invoke();
		}
		else
		{
			StatusMessage = "Vui long chon it nhat 1 dam de gan tai trong.";
		}
	}

	public void hS9Nd7GppS2()
	{
		List<HtSlab> list;
		if (SelectedSlabs.Count > 0)
		{
			list = SelectedSlabs.ToList();
		}
		else
		{
			list = ((CLHcmnJSP6J == null) ? new List<HtSlab>() : new List<HtSlab> { CLHcmnJSP6J });
		}
		if (list.Count != 0)
		{
			y1dhwPJkOZZ("Gan tai san combo TT+HT");
			double floorDeadLoadValue = FloorDeadLoadValue;
			double floorLiveLoadValue = FloorLiveLoadValue;
			int num = 0;
			foreach (HtSlab item in list)
			{
				item.QDead = floorDeadLoadValue;
				item.QLive = floorLiveLoadValue;
				item.CaseLoads["SDL"] = floorDeadLoadValue;
				item.CaseLoads["DEAD"] = floorDeadLoadValue;
				item.CaseLoads["LIVE"] = floorLiveLoadValue;
				num++;
			}
			StatusMessage = $"Da gan Combo 1-Click: Tinh tai TT={floorDeadLoadValue:F2} kN/m2 (SDL) va Hoat tai HT={floorLiveLoadValue:F2} kN/m2 (LIVE) cho {num} o san.";
			HtFemAnalysisRunner.AwFN5nfovyq(Engine);
			CkThwIcNTNH();
			DCkcHtDjxdb?.Invoke();
		}
		else
		{
			StatusMessage = "Vui long chon it nhat 1 o san de gan tai trong.";
		}
	}

	public void wgeNdOQeH1M()
	{
		List<HtSlab> list;
		if (SelectedSlabs.Count > 0)
		{
			list = SelectedSlabs.ToList();
		}
		else
		{
			list = ((CLHcmnJSP6J == null) ? new List<HtSlab>() : new List<HtSlab> { CLHcmnJSP6J });
		}
		if (list.Count == 0)
		{
			StatusMessage = "Vui long chon it nhat 1 o san de gan tai trong.";
			return;
		}
		string text = (string.IsNullOrWhiteSpace(ShellLoadCase) ? "LIVE" : ShellLoadCase.Trim());
		y1dhwPJkOZZ("Gan tai san " + text);
		int num = 0;
		foreach (HtSlab item in list)
		{
			item.CaseLoads[text] = ShellLoadPressureP;
			if (text.Equals("LIVE", StringComparison.OrdinalIgnoreCase) || text.Equals("LL", StringComparison.OrdinalIgnoreCase))
			{
				item.QLive = ShellLoadPressureP;
			}
			else
			{
				item.QDead = ShellLoadPressureP;
			}
			num++;
		}
		StatusMessage = $"Da gan tai {text}={ShellLoadPressureP:F2} kN/m2 cho {num} o san.";
		HtFemAnalysisRunner.AwFN5nfovyq(Engine);
		CkThwIcNTNH();
		DCkcHtDjxdb?.Invoke();
	}

	public void h31hwyQkiks()
	{
		List<HtRevitLoadCase> revitLoadCases = Engine.RevitLoadCases;
		if (revitLoadCases.Count != 0)
		{
			TcvnLoadCombinationStandard tcvnLoadCombinationStandard2 = new TcvnLoadCombinationStandard();
			List<LoadCaseMapping> list = new List<LoadCaseMapping>();
			using (List<HtRevitLoadCase>.Enumerator enumerator = revitLoadCases.GetEnumerator())
			{
				LoadCategoryDefinition categoryDef;
				string r9cGSaFf1fs;
				HtRevitLoadCase current;
				for (; enumerator.MoveNext(); categoryDef = tcvnLoadCombinationStandard2.Categories.FirstOrDefault((LoadCategoryDefinition cat) => cat.Key == r9cGSaFf1fs) ?? tcvnLoadCombinationStandard2.Categories.FirstOrDefault((LoadCategoryDefinition cat) => cat.Key == "SW") ?? tcvnLoadCombinationStandard2.Categories[0], list.Add(new LoadCaseMapping
				{
					Name = current.Name,
					Nature = current.Nature,
					CategoryDef = categoryDef
				}))
				{
					current = enumerator.Current;
					r9cGSaFf1fs = tcvnLoadCombinationStandard2.TvThhuZ2Us5(current.Name, current.Nature);
					if (!string.IsNullOrEmpty(SelectedWindCaseXMinus) && current.Name.Equals(SelectedWindCaseXMinus, StringComparison.OrdinalIgnoreCase))
					{
						r9cGSaFf1fs = "W_XX";
						continue;
					}
					if (!string.IsNullOrEmpty(SelectedWindCaseXPlus) && current.Name.Equals(SelectedWindCaseXPlus, StringComparison.OrdinalIgnoreCase))
					{
						r9cGSaFf1fs = "W_X";
						continue;
					}
					string text;
					object obj;
					if (string.IsNullOrEmpty(SelectedWindCaseYMinus) || !current.Name.Equals(SelectedWindCaseYMinus, StringComparison.OrdinalIgnoreCase))
					{
						if (string.IsNullOrEmpty(SelectedWindCaseYPlus) || !current.Name.Equals(SelectedWindCaseYPlus, StringComparison.OrdinalIgnoreCase))
						{
							if (current.IsSelfWeight || current.Name.Equals("Dead", StringComparison.OrdinalIgnoreCase) || current.Name.Equals("SW", StringComparison.OrdinalIgnoreCase))
							{
								r9cGSaFf1fs = "SW";
								continue;
							}
							if (!current.Name.Equals("WALL", StringComparison.OrdinalIgnoreCase) && !current.Name.Equals("SDL", StringComparison.OrdinalIgnoreCase) && current.Name.IndexOf("TUONG", StringComparison.OrdinalIgnoreCase) < 0 && current.Name.IndexOf("HOANTHIEN", StringComparison.OrdinalIgnoreCase) < 0 && current.Name.IndexOf("TTS", StringComparison.OrdinalIgnoreCase) < 0)
							{
								if (!(r9cGSaFf1fs == "NONE"))
								{
									continue;
								}
								text = current.Name.ToUpperInvariant().Replace(" ", "").Replace("_", "");
								string nature = current.Nature;
								if (nature == null)
								{
									obj = null;
								}
								else
								{
									obj = nature.ToUpperInvariant();
									if (obj != null)
									{
										goto IL_023b;
									}
								}
								obj = string.Empty;
								goto IL_023b;
							}
							r9cGSaFf1fs = "TTG";
							continue;
						}
						r9cGSaFf1fs = "W_Y";
						continue;
					}
					r9cGSaFf1fs = "W_YY";
					continue;
					IL_023b:
					string text2 = (string)obj;
					if (text2.Contains("WIND") || text2.Contains("GIO") || text.Contains("WIND") || text.Contains("GIO") || text.StartsWith("WIN") || text.StartsWith("W"))
					{
						if (text.Contains("XX") || text.Contains("-X") || text.Contains("X-") || text.Contains("XNEG") || text.Contains("XMINUS"))
						{
							r9cGSaFf1fs = "W_XX";
						}
						else if (text.Contains("YY") || text.Contains("-Y") || text.Contains("Y-") || text.Contains("YNEG") || text.Contains("YMINUS"))
						{
							r9cGSaFf1fs = "W_YY";
						}
						else if (!text.Contains("X"))
						{
							if (text.Contains("Y"))
							{
								r9cGSaFf1fs = "W_Y";
							}
							else
							{
								r9cGSaFf1fs = "W_X";
							}
						}
						else
						{
							r9cGSaFf1fs = "W_X";
						}
					}
					else if (text2.Contains("LIVE") || text2.Contains("HT") || text.Contains("LIVE") || text.Contains("LL") || text.Contains("HT"))
					{
						r9cGSaFf1fs = "HT_AL";
					}
					else if (!current.IsSelfWeight)
					{
						r9cGSaFf1fs = "TTG";
					}
					else
					{
						r9cGSaFf1fs = "SW";
					}
				}
			}
			ComboGroupSelection comboGroupSelection = new ComboGroupSelection();
			comboGroupSelection.EnabledGroups.Add("UCOMBO");
			comboGroupSelection.EnabledGroups.Add("SCOMBO");
			comboGroupSelection.EnabledGroups.Add("SERV");
			List<LoadCombinationDefinition> list2 = tcvnLoadCombinationStandard2.Generate(list, "C2", comboGroupSelection).ToList();
			List<HtRevitLoadCombination> list3 = new List<HtRevitLoadCombination>();
			int num = 1;
			foreach (LoadCombinationDefinition item in list2)
			{
				bool flag = item.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || item.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase) || item.Name.StartsWith("SERV", StringComparison.OrdinalIgnoreCase) || item.Name.IndexOf("SLS", StringComparison.OrdinalIgnoreCase) >= 0;
				HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
				{
					Id = num++,
					Name = item.Name,
					Type = ((item.Type != LoadCombinationType.Envelope) ? "Combination" : "Envelope"),
					State = (flag ? "SLS" : "ULS")
				};
				foreach (LoadCombinationComponent component in item.Components)
				{
					if (!htRevitLoadCombination.Components.ContainsKey(component.LoadCaseName))
					{
						htRevitLoadCombination.Components[component.LoadCaseName] = component.Factor;
					}
					else
					{
						htRevitLoadCombination.Components[component.LoadCaseName] += component.Factor;
					}
				}
				list3.Add(htRevitLoadCombination);
			}
			List<HtRevitLoadCombination> list4 = list3.Where((HtRevitLoadCombination c) => c.Name.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase) && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)).ToList();
			List<HtRevitLoadCombination> list5 = list3.Where((HtRevitLoadCombination c) => (c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase)) && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)).ToList();
			if (list4.Count > 0)
			{
				HtRevitLoadCombination htRevitLoadCombination2 = new HtRevitLoadCombination
				{
					Id = num++,
					Name = "BAO_ULS",
					Type = "Envelope",
					State = "ULS"
				};
				foreach (HtRevitLoadCombination item2 in list4)
				{
					htRevitLoadCombination2.Components[item2.Name] = 1.0;
				}
				list3.Add(htRevitLoadCombination2);
			}
			if (list5.Count > 0)
			{
				HtRevitLoadCombination htRevitLoadCombination3 = new HtRevitLoadCombination
				{
					Id = num++,
					Name = "BAO_SLS",
					Type = "Envelope",
					State = "SLS"
				};
				foreach (HtRevitLoadCombination item3 in list5)
				{
					htRevitLoadCombination3.Components[item3.Name] = 1.0;
				}
				list3.Add(htRevitLoadCombination3);
			}
			Engine.RevitCombinations.Clear();
			Engine.RevitCombinations.AddRange(list3);
			if (Engine.FemModel != null)
			{
				Engine.FemModel.Combinations.Clear();
				foreach (HtRevitLoadCombination item4 in list3)
				{
					Engine.FemModel.Combinations[item4.Name] = item4;
				}
			}
			DisplayLoadCombos.Clear();
			foreach (HtRevitLoadCombination item5 in list3)
			{
				DisplayLoadCombos.Add(item5);
			}
			CaseType = "combo";
			mlVhwXq74Hw();
			if (AvailableCaseItems.Count > 0)
			{
				string a2oclPX9UJK = AvailableCaseItems.FirstOrDefault((string x) => x == "UCOMBO2") ?? AvailableCaseItems.FirstOrDefault((string x) => x == "UCOMBO1") ?? AvailableCaseItems[0];
				A2oclPX9UJK = a2oclPX9UJK;
				OnPropertyChanged("ActiveCase");
				OnPropertyChanged("PlanWindowTitle");
				OnPropertyChanged("ThreeDWindowTitle");
			}
			nOsNYrFtduZ();
			int value = Enumerable.Count(list3, (HtRevitLoadCombination c) => c.Name.StartsWith("UCOMBO"));
			int value2 = Enumerable.Count(list3, (HtRevitLoadCombination c) => c.Name.StartsWith("SCOMBO"));
			int value3 = Enumerable.Count(list3, (HtRevitLoadCombination c) => c.Name.StartsWith("TTTX"));
			StatusMessage = $"Da sinh {list3.Count} to hop TCVN 2737:2023 chuan ({value} UCOMBO, {value2} SCOMBO, {value3} TTTX, BAO_ULS, BAO_SLS).";
			DCkcHtDjxdb?.Invoke();
		}
		else
		{
			StatusMessage = "Khong co truong hop tai nao de tao to hop.";
		}
	}

	public void ee7NdqKXADn()
	{
		try
		{
			Document document = UIDoc?.Document;
			LoadCombinationsWindow loadCombinationsWindow2 = new LoadCombinationsWindow(document, this);
			Application current = Application.Current;
			object obj;
			if (current == null)
			{
				obj = null;
			}
			else
			{
				obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
				if (obj != null)
				{
					goto IL_0041;
				}
			}
			Application current2 = Application.Current;
			obj = ((current2 == null) ? null : current2.Windows.OfType<Window>().FirstOrDefault((Window w) => w.IsLoaded));
			goto IL_0041;
			IL_0041:
			Window window = (Window)obj;
			if (window == null || !window.IsLoaded)
			{
				loadCombinationsWindow2.WindowStartupLocation = WindowStartupLocation.CenterScreen;
			}
			else
			{
				loadCombinationsWindow2.Owner = window;
			}
			loadCombinationsWindow2.ShowDialog();
			if (document != null)
			{
				eB6Nda9RZne();
				J4tNdgmvxT5();
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo Tool To Hop: " + ex.Message;
		}
	}

	public void J4tNdgmvxT5()
	{
		try
		{
			Document document = UIDoc?.Document;
			if (document == null)
			{
				return;
			}
			List<LoadCombination> list = new FilteredElementCollector(document).OfClass(typeof(LoadCombination)).Cast<LoadCombination>().ToList();
			if (list.Count == 0)
			{
				return;
			}
			List<HtRevitLoadCombination> list2 = new List<HtRevitLoadCombination>();
			int num = 1;
			foreach (LoadCombination item in list)
			{
				HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
				{
					Id = num++,
					Name = item.Name,
					Type = ((item.Type != LoadCombinationType.Envelope) ? "Combination" : "Envelope")
				};
				foreach (LoadComponent component in item.GetComponents())
				{
					Element element = document.GetElement(component.LoadCaseOrCombinationId);
					if (element != null)
					{
						htRevitLoadCombination.Components[element.Name] = component.Factor;
					}
				}
				list2.Add(htRevitLoadCombination);
			}
			if (list2.Count <= 0)
			{
				return;
			}
			Engine.RevitCombinations.Clear();
			Engine.RevitCombinations.AddRange(list2);
			if (Engine.FemModel != null)
			{
				Engine.FemModel.Combinations.Clear();
				foreach (HtRevitLoadCombination item2 in list2)
				{
					Engine.FemModel.Combinations[item2.Name] = item2;
				}
			}
			DisplayLoadCombos.Clear();
			foreach (HtRevitLoadCombination item3 in list2)
			{
				DisplayLoadCombos.Add(item3);
			}
			CaseType = "combo";
			mlVhwXq74Hw();
			if (AvailableCaseItems.Count > 0)
			{
				ActiveCase = AvailableCaseItems[0];
			}
			nOsNYrFtduZ();
			StatusMessage = $"Da dong bo {list2.Count} to hop tu Revit sau khi dung Tool To Hop.";
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi nap to hop: " + ex.Message;
		}
	}

	public void eB6Nda9RZne()
	{
		try
		{
			Document document = UIDoc?.Document;
			if (document == null)
			{
				StatusMessage = "Khong tim thay tai lieu Revit de nap Load Cases.";
				return;
			}
			List<LoadCase> list = new FilteredElementCollector(document).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList();
			if (list.Count != 0)
			{
				int num = 0;
				int num2 = 0;
				int num3 = ((Engine.RevitLoadCases.Count > 0) ? Engine.RevitLoadCases.Max((HtRevitLoadCase c) => c.Id) : 0);
				foreach (LoadCase item in list)
				{
					string hZSGSE7PRDv = item.Name;
					if (string.IsNullOrWhiteSpace(hZSGSE7PRDv))
					{
						continue;
					}
					LoadNature obj = document.GetElement(item.NatureId) as LoadNature;
					object obj2;
					if (obj == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = obj.Name;
						if (obj2 != null)
						{
							goto IL_0118;
						}
					}
					obj2 = "Other";
					goto IL_0118;
					IL_0118:
					string text = (string)obj2;
					HtRevitLoadCase htRevitLoadCase = Engine.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Name.Equals(hZSGSE7PRDv, StringComparison.OrdinalIgnoreCase));
					if (htRevitLoadCase == null)
					{
						num3++;
						HtRevitLoadCase htRevitLoadCase2 = new HtRevitLoadCase
						{
							Id = num3,
							Name = hZSGSE7PRDv,
							Nature = ((!string.IsNullOrEmpty(text)) ? text : "Other"),
							SelfWeightMultiplier = ((!hZSGSE7PRDv.Equals("DEAD", StringComparison.OrdinalIgnoreCase) && !hZSGSE7PRDv.Equals("SW", StringComparison.OrdinalIgnoreCase) && !hZSGSE7PRDv.Equals("TLBT", StringComparison.OrdinalIgnoreCase)) ? 0.0 : 1.0),
							IsSelfWeight = (hZSGSE7PRDv.Equals("DEAD", StringComparison.OrdinalIgnoreCase) || hZSGSE7PRDv.Equals("SW", StringComparison.OrdinalIgnoreCase) || hZSGSE7PRDv.Equals("TLBT", StringComparison.OrdinalIgnoreCase))
						};
						Engine.RevitLoadCases.Add(htRevitLoadCase2);
						DisplayLoadCases.Add(htRevitLoadCase2);
						KSKNd52bagH(htRevitLoadCase2);
						if (!AvailableCaseItems.Contains(hZSGSE7PRDv))
						{
							AvailableCaseItems.Add(hZSGSE7PRDv);
						}
						num++;
					}
					else
					{
						if (!string.IsNullOrEmpty(text) && text != "Other" && htRevitLoadCase.Nature != text)
						{
							htRevitLoadCase.Nature = text;
						}
						num2++;
					}
				}
				CkThwIcNTNH();
				EVANd8nXxqR();
				udVNdzdu0FF();
				OnPropertyChanged("DisplayLoadCases");
				OnPropertyChanged("AvailableCaseItems");
				StatusMessage = $"Da dong bo Load Cases tu Revit: Them moi {num} case, giu nguyen {num2} case cu va toan bo tai trong.";
				DCkcHtDjxdb?.Invoke();
			}
			else
			{
				StatusMessage = "Revit hien tai chua co truong hop tai (LoadCase) nao.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi nap Load Cases tu Revit: " + ex.Message;
		}
	}

	public void jMoNdKeVjjx()
	{
		int num = Engine.RevitCombinations.Count + 1;
		string text = $"COMB{num}";
		HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
		{
			Id = num,
			Name = text,
			Type = "Combination"
		};
		foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
		{
			htRevitLoadCombination.Components[revitLoadCase.Name] = ((!revitLoadCase.IsSelfWeight) ? 1.0 : 1.1);
		}
		Engine.RevitCombinations.Add(htRevitLoadCombination);
		if (Engine.FemModel != null)
		{
			Engine.FemModel.Combinations[text] = htRevitLoadCombination;
		}
		DisplayLoadCombos.Add(htRevitLoadCombination);
		CaseType = "combo";
		mlVhwXq74Hw();
		ActiveCase = text;
		StatusMessage = "Da them to hop moi '" + text + "'.";
	}

	public void rTxNdEZmZAC(HtRevitLoadCombination? htRevitLoadCombination_1 = null)
	{
		if (htRevitLoadCombination_1 == null)
		{
			htRevitLoadCombination_1 = SelectedCombo;
		}
		if (htRevitLoadCombination_1 == null)
		{
			StatusMessage = "Vui long chon mot to hop can xoa.";
			return;
		}
		Engine.RevitCombinations.Remove(htRevitLoadCombination_1);
		if (Engine.FemModel != null)
		{
			Engine.FemModel.Combinations.Remove(htRevitLoadCombination_1.Name);
		}
		DisplayLoadCombos.Remove(htRevitLoadCombination_1);
		if (SelectedCombo == htRevitLoadCombination_1)
		{
			SelectedCombo = DisplayLoadCombos.FirstOrDefault();
		}
		mlVhwXq74Hw();
		if (ActiveCase == htRevitLoadCombination_1.Name && AvailableCaseItems.Count > 0)
		{
			ActiveCase = AvailableCaseItems[0];
		}
		StatusMessage = "Da xoa to hop '" + htRevitLoadCombination_1.Name + "'.";
	}

	private void EYNNd4axmhA(bool bool_110)
	{
		HashSet<string> XiSGSo0PJlA = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (LoadComboItem item in ColumnDesignCombos.Where((LoadComboItem c) => c.IsSelected))
		{
			XiSGSo0PJlA.Add(item.Name);
		}
		foreach (LoadComboItem item2 in BeamDesignCombos.Where((LoadComboItem c) => c.IsSelected))
		{
			XiSGSo0PJlA.Add(item2.Name);
		}
		if (!string.IsNullOrEmpty(SelectedBeamUlsCombo))
		{
			XiSGSo0PJlA.Add(SelectedBeamUlsCombo);
		}
		List<HtRevitLoadCombination> list;
		if (XiSGSo0PJlA.Count > 0)
		{
			list = Engine.RevitCombinations.Where((HtRevitLoadCombination c) => XiSGSo0PJlA.Contains(c.Name)).ToList();
			foreach (string JPTGSADRNfj in XiSGSo0PJlA)
			{
				if (!list.Any((HtRevitLoadCombination c) => c.Name.Equals(JPTGSADRNfj, StringComparison.OrdinalIgnoreCase)))
				{
					list.Add(new HtRevitLoadCombination
					{
						Name = JPTGSADRNfj,
						Type = "ULS"
					});
				}
			}
		}
		else
		{
			list = Engine.RevitCombinations.Where((HtRevitLoadCombination c) => !c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) && !c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase)).ToList();
		}
		foreach (HtRevitLoadCombination item3 in list)
		{
			if (!Engine.CaseResultsCache.ContainsKey(item3.Name))
			{
				try
				{
					HtFemAnalysisRunner.tpmN8YRlftp(Engine, item3.Name);
				}
				catch
				{
				}
			}
		}
		if (!bool_110)
		{
			return;
		}
		string selectedBeamDeflectionCombo = SelectedBeamDeflectionCombo;
		if (!string.IsNullOrEmpty(selectedBeamDeflectionCombo) && !Engine.CaseResultsCache.ContainsKey(selectedBeamDeflectionCombo))
		{
			try
			{
				HtFemAnalysisRunner.tpmN8YRlftp(Engine, selectedBeamDeflectionCombo);
			}
			catch
			{
			}
		}
		string selectedBeamCrackCombo = SelectedBeamCrackCombo;
		if (!string.IsNullOrEmpty(selectedBeamCrackCombo) && !Engine.CaseResultsCache.ContainsKey(selectedBeamCrackCombo))
		{
			try
			{
				HtFemAnalysisRunner.tpmN8YRlftp(Engine, selectedBeamCrackCombo);
			}
			catch
			{
			}
		}
		string text = ((!string.IsNullOrEmpty(SelectedColumnLongTermCombo)) ? SelectedColumnLongTermCombo : SelectedBeamCrackCombo);
		if (ColumnLongTermMode == "COMBO" && !string.IsNullOrEmpty(text) && !Engine.CaseResultsCache.ContainsKey(text))
		{
			try
			{
				HtFemAnalysisRunner.tpmN8YRlftp(Engine, text);
			}
			catch
			{
			}
		}
	}

	private void wrTNdo3OIUs()
	{
		if (!string.IsNullOrEmpty(A2oclPX9UJK) && Engine.CaseResultsCache.ContainsKey(A2oclPX9UJK))
		{
			try
			{
				HtFemAnalysisRunner.tpmN8YRlftp(Engine, A2oclPX9UJK);
			}
			catch
			{
			}
		}
	}

	internal List<ColumnComboForce> mQlNdk2tBYB(HtColumn htColumn_1, List<HtRevitLoadCombination> list_4, string string_104)
	{
		bool flag = ColumnLongTermMode == "AUTO";
		bool flag2 = ColumnLongTermMode == "IGNORE";
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		if (!flag && !flag2 && !string.IsNullOrEmpty(string_104) && Engine.CaseResultsCache.TryGetValue(string_104, out var value))
		{
			(int, double, double, double, double, double, double, double, double) tuple = value.Columns.FirstOrDefault(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) x) => x.ColId == htColumn_1.Id);
			if (tuple.Item1 == htColumn_1.Id)
			{
				num = Math.Abs(tuple.Item8);
				num2 = Math.Abs(tuple.Item6);
				num3 = Math.Abs(tuple.Item9);
				num4 = Math.Abs(tuple.Item7);
			}
		}
		List<ColumnComboForce> list = new List<ColumnComboForce>();
		foreach (HtRevitLoadCombination item in list_4)
		{
			if (item == null || string.Equals(item.Type, "Envelope", StringComparison.OrdinalIgnoreCase) || item.Name.StartsWith("BAO", StringComparison.OrdinalIgnoreCase) || item.Name.IndexOf("ENV", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				continue;
			}
			if (!Engine.CaseResultsCache.TryGetValue(item.Name, out var value2))
			{
				try
				{
					HtFemAnalysisRunner.tpmN8YRlftp(Engine, item.Name);
					Engine.CaseResultsCache.TryGetValue(item.Name, out value2);
				}
				catch
				{
				}
			}
			if (value2 == null)
			{
				continue;
			}
			(int, double, double, double, double, double, double, double, double) tuple2 = value2.Columns.FirstOrDefault(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) x) => x.ColId == htColumn_1.Id);
			if (tuple2.Item1 != htColumn_1.Id)
			{
				continue;
			}
			double num5 = tuple2.Item2;
			double num6 = tuple2.Item2;
			double num7 = 0.0;
			double num8 = 0.0;
			if (value2.ColumnEndForces != null && value2.ColumnEndForces.TryGetValue(htColumn_1.Id, out (double, double, double, double) value3))
			{
				double num9;
				if (!(Math.Abs(value3.Item1) <= 1E-09))
				{
					(num9, _, _, _) = value3;
				}
				else
				{
					num9 = tuple2.Item2;
				}
				num5 = num9;
				num6 = ((Math.Abs(value3.Item2) <= 1E-09) ? tuple2.Item2 : value3.Item2);
				num7 = value3.Item3;
				num8 = value3.Item4;
			}
			if (value2.ColumnStations != null && value2.ColumnStations.TryGetValue(htColumn_1.Id, out var value4) && value4 != null && value4.Count > 0)
			{
				if (!(Math.Abs(num5) >= 1E-09))
				{
					num5 = value4[value4.Count - 1].N;
				}
				if (!(Math.Abs(num6) >= 1E-09))
				{
					num6 = value4[0].N;
				}
				if (!(Math.Abs(num7) >= 1E-09))
				{
					num7 = value4.Max((HtStationForce st) => Math.Abs(st.V2));
				}
				if (Math.Abs(num8) < 1E-09)
				{
					num8 = value4.Max((HtStationForce st) => Math.Abs(st.V3));
				}
			}
			if (Math.Abs(num7) < 1E-09 && Math.Abs(num8) < 1E-09)
			{
				double num10 = Math.Max(0.2, htColumn_1.L - htColumn_1.TopBeamH);
				if (!(num10 <= 0.0001))
				{
					num7 = (tuple2.Item6 - tuple2.Item7) / num10;
					num8 = (tuple2.Item8 - tuple2.Item9) / num10;
				}
				if (Math.Abs(num7) < 1E-09 && Math.Abs(num8) < 1E-09)
				{
					num7 = ((Math.Abs(htColumn_1.V2) <= 1E-09) ? tuple2.Item5 : htColumn_1.V2);
					num8 = htColumn_1.V3;
				}
			}
			double num11 = num;
			double num12 = num2;
			double num13 = num3;
			double num14 = num4;
			if (flag && Engine.FemModel != null)
			{
				string text = item.Name + "_AUTO_LONGTERM";
				if (!Engine.CaseResultsCache.TryGetValue(text, out var value5))
				{
					try
					{
						Dictionary<string, double> dictionary = Engine.FemModel.JbBNWj5qtRG(item.Name);
						Dictionary<string, double> dictionary2 = new Dictionary<string, double>();
						foreach (KeyValuePair<string, double> item2 in dictionary)
						{
							string text2 = item2.Key.ToLower();
							if (!text2.Contains("win") && !text2.Contains("gio") && !text2.Contains("eq") && !text2.Contains("spec"))
							{
								if (text2.Contains("ht") || text2.Contains("live") || text2.Contains("ll"))
								{
									dictionary2[item2.Key] = item2.Value * 0.5;
								}
								else
								{
									dictionary2[item2.Key] = item2.Value;
								}
							}
						}
						if (dictionary2.Count > 0)
						{
							value5 = HtFemAnalysisRunner.joqN5LwOFFx(Engine, Engine.FemModel, text, dictionary2);
							Engine.CaseResultsCache[text] = value5;
						}
					}
					catch
					{
					}
				}
				if (value5 != null)
				{
					(int, double, double, double, double, double, double, double, double) tuple4 = value5.Columns.FirstOrDefault(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) x) => x.ColId == htColumn_1.Id);
					if (tuple4.Item1 == htColumn_1.Id)
					{
						num11 = Math.Abs(tuple4.Item8);
						num12 = Math.Abs(tuple4.Item6);
						num13 = Math.Abs(tuple4.Item9);
						num14 = Math.Abs(tuple4.Item7);
					}
				}
			}
			double num15 = Math.Abs(tuple2.Item8);
			double num16 = Math.Abs(tuple2.Item6);
			double ratio_ML_X;
			if (flag2)
			{
				ratio_ML_X = 0.0;
			}
			else if (!(num15 <= 1E-06) && !(num11 <= 0.0))
			{
				ratio_ML_X = Math.Min(1.0, num11 / num15);
			}
			else
			{
				ratio_ML_X = ((!flag) ? 0.0 : 0.85);
			}
			double ratio_ML_Y;
			if (flag2)
			{
				ratio_ML_Y = 0.0;
			}
			else if (!(num16 <= 1E-06) && !(num12 <= 0.0))
			{
				ratio_ML_Y = Math.Min(1.0, num12 / num16);
			}
			else
			{
				ratio_ML_Y = ((!flag) ? 0.0 : 0.85);
			}
			double num17 = Math.Abs(tuple2.Item9);
			double num18 = Math.Abs(tuple2.Item7);
			double ratio_ML_X2;
			if (flag2)
			{
				ratio_ML_X2 = 0.0;
			}
			else if (!(num17 <= 1E-06) && !(num13 <= 0.0))
			{
				ratio_ML_X2 = Math.Min(1.0, num13 / num17);
			}
			else
			{
				ratio_ML_X2 = ((!flag) ? 0.0 : 0.85);
			}
			double ratio_ML_Y2;
			if (flag2)
			{
				ratio_ML_Y2 = 0.0;
			}
			else if (!(num18 <= 1E-06) && !(num14 <= 0.0))
			{
				ratio_ML_Y2 = Math.Min(1.0, num14 / num18);
			}
			else
			{
				ratio_ML_Y2 = ((!flag) ? 0.0 : 0.85);
			}
			list.Add(new ColumnComboForce
			{
				Combo = $"{item.Name} (Top - T{htColumn_1.Story})",
				Station = htColumn_1.L,
				P_kN = num5,
				V2_kN = num7,
				V3_kN = num8,
				M22_kNm = tuple2.Item8,
				M33_kNm = tuple2.Item6,
				Ratio_ML_X = ratio_ML_X,
				Ratio_ML_Y = ratio_ML_Y
			});
			list.Add(new ColumnComboForce
			{
				Combo = $"{item.Name} (Bot - T{htColumn_1.Story})",
				Station = 0.0,
				P_kN = num6,
				V2_kN = num7,
				V3_kN = num8,
				M22_kNm = tuple2.Item9,
				M33_kNm = tuple2.Item7,
				Ratio_ML_X = ratio_ML_X2,
				Ratio_ML_Y = ratio_ML_Y2
			});
		}
		if (list.Count == 0)
		{
			double p_kN = ((Math.Abs(htColumn_1.N_top) <= 1E-09) ? htColumn_1.N : htColumn_1.N_top);
			double p_kN2 = ((Math.Abs(htColumn_1.N_bot) <= 1E-09) ? htColumn_1.N : htColumn_1.N_bot);
			double v2_kN = ((Math.Abs(htColumn_1.V2) <= 1E-09) ? htColumn_1.V : htColumn_1.V2);
			double v = htColumn_1.V3;
			list.Add(new ColumnComboForce
			{
				Combo = $"{A2oclPX9UJK} (Top - T{htColumn_1.Story})",
				Station = htColumn_1.L,
				P_kN = p_kN,
				V2_kN = v2_kN,
				V3_kN = v,
				M22_kNm = htColumn_1.M2_top,
				M33_kNm = htColumn_1.M3_top
			});
			list.Add(new ColumnComboForce
			{
				Combo = $"{A2oclPX9UJK} (Bot - T{htColumn_1.Story})",
				Station = 0.0,
				P_kN = p_kN2,
				V2_kN = v2_kN,
				V3_kN = v,
				M22_kNm = htColumn_1.M2_bot,
				M33_kNm = htColumn_1.M3_bot
			});
		}
		return list;
	}

	public void lxfhwSHmRO6()
	{
		Engine?.CaseResultsCache?.Clear();
	}

	public void MtHNdAdnQc8(string string_104)
	{
		if (string.IsNullOrEmpty(string_104))
		{
			return;
		}
		Cursor overrideCursor = Mouse.OverrideCursor;
		try
		{
			Mouse.OverrideCursor = Cursors.Wait;
			HtFemAnalysisRunner.tpmN8YRlftp(Engine, string_104);
			HasValidResults = true;
			if (YgncUVQCaGd == "etabs")
			{
				try
				{
					BeamComparisons.Clear();
					ColumnComparisons.Clear();
					(List<BeamMomentComparisonRow>, List<AxialForceComparisonRow>) tuple = EtabsFemResultReader.bBONE8Z8xKx(Engine.Beams, Engine.Columns, string_104);
					foreach (BeamMomentComparisonRow item in tuple.Item1)
					{
						BeamComparisons.Add(item);
					}
					foreach (AxialForceComparisonRow item2 in tuple.Item2)
					{
						ColumnComparisons.Add(item2);
					}
				}
				catch
				{
				}
			}
			if (Engine.FemModel != null)
			{
				StatusMessage = "To hop '" + string_104 + "': Da cap nhat bieu do noi luc va bang to hop bao.";
			}
			if (FoundationEngine != null && FoundationEngine.IsSolved)
			{
				FoundationEngine.LM4Nvf63GYN(string_104);
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi chuyen to hop: " + ex.Message;
		}
		finally
		{
			Mouse.OverrideCursor = overrideCursor;
		}
		EyCNtCqNuDr();
	}

	public void pvNNdFX02Kc(HtRevitLoadCase htRevitLoadCase_1)
	{
		if (htRevitLoadCase_1 == null)
		{
			return;
		}
		foreach (HtRevitLoadCase displayLoadCase in DisplayLoadCases)
		{
			displayLoadCase.IsSelfWeight = displayLoadCase.Id == htRevitLoadCase_1.Id;
			displayLoadCase.SelfWeightMultiplier = ((!displayLoadCase.IsSelfWeight) ? 0.0 : 1.0);
		}
		foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
		{
			revitLoadCase.IsSelfWeight = revitLoadCase.Id == htRevitLoadCase_1.Id;
			revitLoadCase.SelfWeightMultiplier = (revitLoadCase.IsSelfWeight ? 1.0 : 0.0);
		}
		mTbNp2tpDPX();
	}

	public void IMqNdYFXLNi()
	{
		if (UIDoc != null && UIDoc.Document != null)
		{
			Handler.Request = HtAnalysisRequestId.LoadSessionFromRevit;
			ExtEvent.Raise();
		}
	}

	public void XBjNddBFrSb(UIDocument uidocument_1)
	{
		if (uidocument_1?.Document == null)
		{
			return;
		}
		try
		{
			if (HtStorageService.VQOvob3h43M3bPjUrqNN.bcw3hklBXIF(uidocument_1.Document, out var string_, out var string_2))
			{
				HtFemSessionData htFemSessionData = FemSessionSerializer.msONKHkcKWp(string_);
				if (htFemSessionData != null)
				{
					FemSessionSerializer.F3XNKn9rNMN(this, htFemSessionData);
					StatusMessage = $"Đã khôi phục phiên làm việc '{string_2}' ({htFemSessionData.Foundation.StripFootings.Count} dải móng băng, {htFemSessionData.Geometry.Columns.Count} cột, {htFemSessionData.Geometry.RevitCombinations.Count} tổ hợp).";
				}
			}
			else
			{
				StatusMessage = "Tài liệu Revit chưa có phiên làm việc HT-Analysis nào được lưu.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi khi nạp phiên từ Revit: " + ex.Message;
		}
	}

	public void pTsNdpoJiSZ()
	{
		if (UIDoc != null)
		{
			if (Engine?.Beams == null || Engine.Beams.Count == 0)
			{
				StatusMessage = "Chưa có dữ liệu mô hình sơ đồ tính.";
				return;
			}
			if (!Engine.Beams.Any((HtBeam b) => b.CaseLineLoads != null && b.CaseLineLoads.Any((KeyValuePair<string, double> kvp) => kvp.Key.StartsWith("Wind", StringComparison.OrdinalIgnoreCase) && Math.Abs(kvp.Value) > 0.0001)))
			{
				JB3Nplg2Lu4();
			}
			Handler.Request = HtAnalysisRequestId.AssignWindLoadsToRevit;
			ExtEvent?.Raise();
		}
		else
		{
			StatusMessage = "Không tìm thấy kết nối tài liệu Revit đang mở.";
		}
	}

	public void GyaNdtxcDpA(UIDocument uidocument_1)
	{
		if (uidocument_1 == null || uidocument_1.Document == null)
		{
			StatusMessage = "Tài liệu Revit không hợp lệ.";
			return;
		}
		Document document = uidocument_1.Document;
		if (!document.IsReadOnly)
		{
			try
			{
				using Transaction transaction = new Transaction(document, "HT - Gan tai gio dam bien vao Revit");
				transaction.Start();
				if (RevitWindLoadWriter.AVVNEb7TtnB(document, Engine, this, out var string_))
				{
					transaction.Commit();
					StatusMessage = string_;
					WindStatusSummary = string_;
				}
				else
				{
					transaction.RollBack();
					StatusMessage = string_;
				}
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Lỗi khi gán tải gió vào Revit: " + ex.Message;
				return;
			}
		}
		StatusMessage = "Tài liệu Revit đang ở chế độ Read-Only.";
	}

	public void udVNdzdu0FF()
	{
		AvailableWindLoadCases.Clear();
		List<string> source = (from c in Engine.RevitLoadCases
			select c.Name into n
			where !string.IsNullOrWhiteSpace(n)
			select n).Distinct().ToList();
		List<string> UbbGWH3RWc6 = source.Where((string n) =>
		{
			HtRevitLoadCase htRevitLoadCase = Engine.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => c.Name.Equals(n, StringComparison.OrdinalIgnoreCase));
			if (htRevitLoadCase == null)
			{
				return false;
			}
			return htRevitLoadCase.Nature == "Wind" || GGVNFpmRc6u(htRevitLoadCase.Name, htRevitLoadCase.Nature, "X") || GGVNFpmRc6u(htRevitLoadCase.Name, htRevitLoadCase.Nature, "Y");
		}).ToList();
		foreach (string item in UbbGWH3RWc6)
		{
			AvailableWindLoadCases.Add(item);
		}
		foreach (string item2 in source.Where((string n) => !UbbGWH3RWc6.Contains(n)))
		{
			AvailableWindLoadCases.Add(item2);
		}
		string text = Engine.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => GGVNFpmRc6u(c.Name, c.Nature, "X"))?.Name;
		if (string.IsNullOrEmpty(text))
		{
			text = source.FirstOrDefault((string n) => n.Equals("WINDX", StringComparison.OrdinalIgnoreCase) || n.Equals("WindX", StringComparison.OrdinalIgnoreCase)) ?? "WindX";
			if (!AvailableWindLoadCases.Contains(text))
			{
				AvailableWindLoadCases.Add(text);
			}
		}
		SelectedWindCaseX = text;
		string text2 = Engine.RevitLoadCases.FirstOrDefault((HtRevitLoadCase c) => GGVNFpmRc6u(c.Name, c.Nature, "Y"))?.Name;
		if (string.IsNullOrEmpty(text2))
		{
			text2 = source.FirstOrDefault((string n) => n.Equals("WINDY", StringComparison.OrdinalIgnoreCase) || n.Equals("WindY", StringComparison.OrdinalIgnoreCase)) ?? "WindY";
			if (!AvailableWindLoadCases.Contains(text2))
			{
				AvailableWindLoadCases.Add(text2);
			}
		}
		SelectedWindCaseY = text2;
		string text3 = source.FirstOrDefault((string n) =>
		{
			string text7 = n.ToUpperInvariant().Replace(" ", "").Replace("_", "");
			return text7.Contains("X+") || text7.Contains("+X") || text7.Contains("X1") || text7.Contains("XP") || text7.Contains("XTHUAN") || text7 == "WX" || text7 == "WINDX";
		}) ?? text ?? "WindX+";
		if (!AvailableWindLoadCases.Contains(text3))
		{
			AvailableWindLoadCases.Add(text3);
		}
		SelectedWindCaseXPlus = text3;
		string text4 = source.FirstOrDefault((string n) =>
		{
			string text7 = n.ToUpperInvariant().Replace(" ", "").Replace("_", "");
			return text7.Contains("X-") || text7.Contains("-X") || text7.Contains("X2") || text7.Contains("XM") || text7.Contains("XNGHICH") || text7.Contains("XX");
		}) ?? "WindX-";
		if (!AvailableWindLoadCases.Contains(text4))
		{
			AvailableWindLoadCases.Add(text4);
		}
		SelectedWindCaseXMinus = text4;
		string text5 = source.FirstOrDefault((string n) =>
		{
			string text7 = n.ToUpperInvariant().Replace(" ", "").Replace("_", "");
			return text7.Contains("Y+") || text7.Contains("+Y") || text7.Contains("Y1") || text7.Contains("YP") || text7.Contains("YTHUAN") || text7 == "WY" || text7 == "WINDY";
		}) ?? text2 ?? "WindY+";
		if (!AvailableWindLoadCases.Contains(text5))
		{
			AvailableWindLoadCases.Add(text5);
		}
		SelectedWindCaseYPlus = text5;
		string text6 = source.FirstOrDefault((string n) =>
		{
			string text7 = n.ToUpperInvariant().Replace(" ", "").Replace("_", "");
			return text7.Contains("Y-") || text7.Contains("-Y") || text7.Contains("Y2") || text7.Contains("YM") || text7.Contains("YNGHICH") || text7.Contains("YY");
		}) ?? "WindY-";
		if (!AvailableWindLoadCases.Contains(text6))
		{
			AvailableWindLoadCases.Add(text6);
		}
		SelectedWindCaseYMinus = text6;
		OnPropertyChanged("AvailableWindLoadCases");
		OnPropertyChanged("SelectedWindCaseX");
		OnPropertyChanged("SelectedWindCaseY");
		OnPropertyChanged("SelectedWindCaseXPlus");
		OnPropertyChanged("SelectedWindCaseXMinus");
		OnPropertyChanged("SelectedWindCaseYPlus");
		OnPropertyChanged("SelectedWindCaseYMinus");
	}

	public void jIuNpVTVa3L()
	{
		OnPropertyChanged("WindGroupXMinusCount");
		OnPropertyChanged("WindGroupXPlusCount");
		OnPropertyChanged("WindGroupYMinusCount");
		OnPropertyChanged("WindGroupYPlusCount");
		OnPropertyChanged("WindGroupXWindwardCount");
		OnPropertyChanged("WindGroupXLeewardCount");
		OnPropertyChanged("WindGroupYWindwardCount");
		OnPropertyChanged("WindGroupYLeewardCount");
		OnPropertyChanged("WindGroupTotalCount");
		OnPropertyChanged("WindBoundaryGroupSummary");
	}

	public void CbdNpnYJ4E8()
	{
		double selectedWindBaseElevation = SelectedWindBaseElevation;
		foreach (HtStoryMass storyMassItem in StoryMassItems)
		{
			if (storyMassItem.Elevation > selectedWindBaseElevation + 0.0001)
			{
				storyMassItem.IsWindActive = true;
				continue;
			}
			storyMassItem.IsWindActive = false;
			storyMassItem.Fx = 0.0;
			storyMassItem.Fy = 0.0;
			storyMassItem.FkX = 0.0;
			storyMassItem.FkY = 0.0;
			storyMassItem.FttX = 0.0;
			storyMassItem.FttY = 0.0;
			storyMassItem.Kze = 0.0;
		}
		OnPropertyChanged("StoryMassItems");
	}

	private void ut3NpsqpkMW()
	{
		WindProvinces.Clear();
		foreach (WindProvince province in WindZoneDatabase.Provinces)
		{
			WindProvinces.Add(province);
		}
		SelectedWindProvince = WindProvinces.FirstOrDefault();
		WindTerrains.Clear();
		WindTerrainCategory[] terrains = WindTerrainCalculator.Terrains;
		foreach (WindTerrainCategory item in terrains)
		{
			WindTerrains.Add(item);
		}
		SelectedWindTerrain = ((WindTerrains.Count > 1) ? WindTerrains[1] : WindTerrains.FirstOrDefault());
		udVNdzdu0FF();
	}

	public void AAxNpHxYSMJ()
	{
		try
		{
			if (Engine.ModalResult == null || StoryMassItems.Count == 0)
			{
				OQFNdWhaJ4J();
			}
			if (StoryMassItems.Count != 0)
			{
				WindPressureZone eRSxH9NPZ4RrclHMwmk9_ = WindTerrainCalculator.WindZones.FirstOrDefault((WindPressureZone eRSxH9NPZ4RrclHMwmk10) => eRSxH9NPZ4RrclHMwmk10.ZoneName.Equals(WindZone, StringComparison.OrdinalIgnoreCase)) ?? new WindPressureZone
				{
					ZoneName = WindZone,
					W0 = WindW0,
					W3s10 = 0.852 * WindW0
				};
				WindTerrainCategory windTerrainCategory = SelectedWindTerrain ?? WindTerrainCalculator.Terrains[1];
				double selectedWindBaseElevation = SelectedWindBaseElevation;
				List<WindStoryItem> list = new List<WindStoryItem>();
				foreach (HtStoryMass storyMassItem in StoryMassItems)
				{
					double num = storyMassItem.Elevation - selectedWindBaseElevation;
					bool isIncluded = storyMassItem.IsWindActive && num > 0.0001;
					list.Add(new WindStoryItem
					{
						StoryName = storyMassItem.StoryName,
						Elevation = Math.Max(0.0, num),
						StoryHeight = storyMassItem.StoryHeight,
						Bx = storyMassItem.Bx,
						By = storyMassItem.By,
						CenterX = storyMassItem.Xcm,
						CenterY = storyMassItem.Ycm,
						IsIncluded = isIncluded
					});
				}
				double num2 = ModalT1X;
				double num3 = ModalT1Y;
				ModalModeItem modalModeItem2 = ModalModes.FirstOrDefault((ModalModeItem m) => m.IsSelectedX);
				if (modalModeItem2 != null && modalModeItem2.Period > 0.0)
				{
					num2 = modalModeItem2.Period;
				}
				ModalModeItem modalModeItem3 = ModalModes.FirstOrDefault((ModalModeItem m) => m.IsSelectedY);
				if (modalModeItem3 != null && !(modalModeItem3.Period <= 0.0))
				{
					num3 = modalModeItem3.Period;
				}
				WindLoadCalculator windLoadCalculator2 = new WindLoadCalculator();
				bool bool_ = !(num2 > 1.0) && num3 <= 1.0;
				(WindDirectionResult, WindDirectionResult, WindTurbulenceParameters, WindTurbulenceParameters, AerodynamicCoefficientResult, AerodynamicCoefficientResult) value = windLoadCalculator2.qsfNPCuZURj(eRSxH9NPZ4RrclHMwmk9_, windTerrainCategory, list, bool_0: false, bool_, num2, num3, 1.0, 1.0, WindV3s50);
				Engine.WindResult = value;
				double num4 = 0.0;
				double num5 = 0.0;
				for (int num6 = 0; num6 < StoryMassItems.Count; num6++)
				{
					HtStoryMass htStoryMass = StoryMassItems[num6];
					double num7 = htStoryMass.Elevation - selectedWindBaseElevation;
					if (!htStoryMass.IsWindActive || num7 <= 0.0001)
					{
						htStoryMass.FkX = 0.0;
						htStoryMass.FttX = 0.0;
						htStoryMass.FkY = 0.0;
						htStoryMass.FttY = 0.0;
						htStoryMass.Fx = 0.0;
						htStoryMass.Fy = 0.0;
						htStoryMass.Kze = 0.0;
						continue;
					}
					if (num6 < value.Item1.FloorResults.Count)
					{
						htStoryMass.FkX = Math.Round(value.Item1.FloorResults[num6].Fk, 2);
						htStoryMass.FttX = Math.Round(value.Item1.FloorResults[num6].Ftt, 2);
						htStoryMass.Kze = Math.Round(value.Item1.FloorResults[num6].Kze, 3);
						htStoryMass.Fx = htStoryMass.FkX;
						num4 += htStoryMass.Fx;
					}
					if (num6 < value.Item2.FloorResults.Count)
					{
						htStoryMass.FkY = Math.Round(value.Item2.FloorResults[num6].Fk, 2);
						htStoryMass.FttY = Math.Round(value.Item2.FloorResults[num6].Ftt, 2);
						htStoryMass.Fy = htStoryMass.FkY;
						num5 += htStoryMass.Fy;
					}
				}
				WindTotalFx = Math.Round(num4, 1);
				WindTotalFy = Math.Round(num5, 1);
				List<HtStoryMass> list2 = StoryMassItems.ToList();
				StoryMassItems.Clear();
				foreach (HtStoryMass item in list2)
				{
					StoryMassItems.Add(item);
				}
				Engine.StoryMasses = StoryMassItems.ToList();
				WindStatusSummary = $"Wind: ΣFx={WindTotalFx:F1}kN, ΣFy={WindTotalFy:F1}kN ({WindZone}, {windTerrainCategory.TerrainName})";
				StatusMessage = $"Tinh tai trong gio TCVN 2737:2023 hoan tat: V_baseX = {WindTotalFx:F1} kN, V_baseY = {WindTotalFy:F1} kN.";
			}
			else
			{
				StatusMessage = "Chua co du lieu tang de tinh gio.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi tinh gio: " + ex.Message;
		}
	}

	public void i1fNpUKsrVh(bool bool_110 = false)
	{
		if (Engine?.RevitLoadCases == null)
		{
			return;
		}
		udVNdzdu0FF();
		string text = ((!string.IsNullOrWhiteSpace(SelectedWindCaseXPlus)) ? SelectedWindCaseXPlus : "WindX+");
		string text2 = ((!string.IsNullOrWhiteSpace(SelectedWindCaseXMinus)) ? SelectedWindCaseXMinus : "WindX-");
		string text3 = ((!string.IsNullOrWhiteSpace(SelectedWindCaseYPlus)) ? SelectedWindCaseYPlus : "WindY+");
		string text4 = (string.IsNullOrWhiteSpace(SelectedWindCaseYMinus) ? "WindY-" : SelectedWindCaseYMinus);
		string[] array = new string[4] { text, text2, text3, text4 };
		bool flag = false;
		string[] array2 = array;
		foreach (string fhBGWiUfJw1 in array2)
		{
			if (!Engine.RevitLoadCases.Any((HtRevitLoadCase c) => c.Name.Equals(fhBGWiUfJw1, StringComparison.OrdinalIgnoreCase)))
			{
				Engine.RevitLoadCases.Add(new HtRevitLoadCase
				{
					Id = Engine.RevitLoadCases.Count + 1,
					Name = fhBGWiUfJw1,
					Nature = "Wind",
					SelfWeightMultiplier = 0.0
				});
				flag = true;
			}
		}
		if (flag || DisplayLoadCases.Count != Engine.RevitLoadCases.Count)
		{
			DisplayLoadCases.Clear();
			foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
			{
				KSKNd52bagH(revitLoadCase);
				DisplayLoadCases.Add(revitLoadCase);
			}
			CkThwIcNTNH();
			udVNdzdu0FF();
			if (bool_110 && Engine.RevitCombinations.Count == 0 && DisplayLoadCombos.Count == 0)
			{
				h31hwyQkiks();
			}
			StatusMessage = $"Da dong bo du 4 case gio ({text}, {text2}, {text3}, {text4}) vao bang Load Cases.";
			DCkcHtDjxdb?.Invoke();
		}
		else
		{
			StatusMessage = $"Bang Load Cases da co san 4 case gio: {text}, {text2}, {text3}, {text4}.";
		}
	}

	public void twXNpLgfpSM(string? string_104)
	{
		List<HtBeam> list;
		if (SelectedBeams.Count > 0)
		{
			list = SelectedBeams.ToList();
		}
		else
		{
			list = ((yiTcxzOangB != null) ? new List<HtBeam> { yiTcxzOangB } : new List<HtBeam>());
		}
		if (list.Count != 0)
		{
			string text = ((!string.IsNullOrWhiteSpace(string_104)) ? string_104.Trim() : "X_Minus");
			string text2;
			if (!text.Equals("X_Minus", StringComparison.OrdinalIgnoreCase) && !text.Equals("X_Windward", StringComparison.OrdinalIgnoreCase) && text.IndexOf("X-", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Tây", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Tay", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (!text.Equals("X_Plus", StringComparison.OrdinalIgnoreCase) && !text.Equals("X_Leeward", StringComparison.OrdinalIgnoreCase) && text.IndexOf("X+", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Đông", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Dong", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (!text.Equals("Y_Minus", StringComparison.OrdinalIgnoreCase) && !text.Equals("Y_Windward", StringComparison.OrdinalIgnoreCase) && text.IndexOf("Y-", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Nam", StringComparison.OrdinalIgnoreCase) < 0)
					{
						text2 = ((text.Equals("Y_Plus", StringComparison.OrdinalIgnoreCase) || text.Equals("Y_Leeward", StringComparison.OrdinalIgnoreCase) || text.IndexOf("Y+", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Bắc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Bac", StringComparison.OrdinalIgnoreCase) >= 0) ? "Y_Plus" : text);
					}
					else
					{
						text2 = "Y_Minus";
					}
				}
				else
				{
					text2 = "X_Plus";
				}
			}
			else
			{
				text2 = "X_Minus";
			}
			y1dhwPJkOZZ("Gan nhom dam bien gio");
			foreach (HtBeam item in list)
			{
				item.WindBoundaryGroup = text2;
			}
			jIuNpVTVa3L();
			StatusMessage = $"Da gan {list.Count} dam vao nhom gio '{text2}'.";
			DCkcHtDjxdb?.Invoke();
		}
		else
		{
			StatusMessage = "Vui long chon it nhat 1 dam tren Canvas/Model de gan vao nhom gio.";
		}
	}

	public void vT0NpCR6Gg4()
	{
		if (Engine?.Beams == null || Engine.Beams.Count == 0)
		{
			StatusMessage = "Mo hinh chua co dam de nhan dien.";
			return;
		}
		y1dhwPJkOZZ("Tu dong nhan dien dam bien gio");
		List<IGrouping<int, HtBeam>> list = (from b in Engine.Beams
			group b by b.Story).ToList();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (IGrouping<int, HtBeam> item in list)
		{
			List<HtBeam> list2 = item.ToList();
			if (list2.Count == 0)
			{
				continue;
			}
			double num5 = double.MaxValue;
			double num6 = double.MinValue;
			double num7 = double.MaxValue;
			double num8 = double.MinValue;
			foreach (HtBeam item2 in list2)
			{
				double val = item2.N1?.X ?? 0.0;
				double val2 = item2.N2?.X ?? 0.0;
				double val3 = item2.N1?.Y ?? 0.0;
				double val4 = item2.N2?.Y ?? 0.0;
				num5 = Math.Min(num5, Math.Min(val, val2));
				num6 = Math.Max(num6, Math.Max(val, val2));
				num7 = Math.Min(num7, Math.Min(val3, val4));
				num8 = Math.Max(num8, Math.Max(val3, val4));
			}
			double num9 = 0.6;
			foreach (HtBeam item3 in list2)
			{
				double num10 = ((item3.N1?.X ?? 0.0) + (item3.N2?.X ?? 0.0)) / 2.0;
				double num11 = ((item3.N1?.Y ?? 0.0) + (item3.N2?.Y ?? 0.0)) / 2.0;
				double num12 = Math.Abs((item3.N2?.X ?? 0.0) - (item3.N1?.X ?? 0.0));
				if (Math.Abs((item3.N2?.Y ?? 0.0) - (item3.N1?.Y ?? 0.0)) < num12)
				{
					if (Math.Abs(num11 - num7) > num9)
					{
						if (Math.Abs(num11 - num8) <= num9)
						{
							item3.WindBoundaryGroup = "Y_Plus";
							num4++;
						}
					}
					else
					{
						item3.WindBoundaryGroup = "Y_Minus";
						num3++;
					}
				}
				else if (Math.Abs(num10 - num5) <= num9)
				{
					item3.WindBoundaryGroup = "X_Minus";
					num++;
				}
				else if (Math.Abs(num10 - num6) <= num9)
				{
					item3.WindBoundaryGroup = "X_Plus";
					num2++;
				}
			}
		}
		jIuNpVTVa3L();
		int value = num + num2 + num3 + num4;
		StatusMessage = $"Tu dong nhan dien {value} dam bien 4 phia (Bien X-: {num}, Bien X+: {num2}, Bien Y-: {num3}, Bien Y+: {num4}).";
		DCkcHtDjxdb?.Invoke();
	}

	public void rIINpi8m7bF()
	{
		y1dhwPJkOZZ("Xoa nhom dam bien gio");
		List<HtBeam> obj = ((SelectedBeams.Count <= 0) ? Engine.Beams : SelectedBeams.ToList());
		int num = 0;
		HashSet<string> IWXGWlMNKoK = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"WindX+", "WindX-", "WindY+", "WindY-", "WindX", "WindY", "W_X", "W_Y", "W_XX", "W_YY",
			"WINX", "WINY"
		};
		if (!string.IsNullOrWhiteSpace(SelectedWindCaseXPlus))
		{
			IWXGWlMNKoK.Add(SelectedWindCaseXPlus.Trim());
		}
		if (!string.IsNullOrWhiteSpace(SelectedWindCaseXMinus))
		{
			IWXGWlMNKoK.Add(SelectedWindCaseXMinus.Trim());
		}
		if (!string.IsNullOrWhiteSpace(SelectedWindCaseYPlus))
		{
			IWXGWlMNKoK.Add(SelectedWindCaseYPlus.Trim());
		}
		if (!string.IsNullOrWhiteSpace(SelectedWindCaseYMinus))
		{
			IWXGWlMNKoK.Add(SelectedWindCaseYMinus.Trim());
		}
		if (!string.IsNullOrWhiteSpace(SelectedWindCaseX))
		{
			IWXGWlMNKoK.Add(SelectedWindCaseX.Trim());
		}
		if (!string.IsNullOrWhiteSpace(SelectedWindCaseY))
		{
			IWXGWlMNKoK.Add(SelectedWindCaseY.Trim());
		}
		foreach (HtBeam item in obj)
		{
			bool flag = false;
			foreach (string item2 in IWXGWlMNKoK)
			{
				if (item.CaseLineLoads.Remove(item2))
				{
					flag = true;
				}
			}
			if (!string.IsNullOrEmpty(item.WindBoundaryGroup) | flag)
			{
				item.WindBoundaryGroup = string.Empty;
				item.QTotal = item.QSelfWeight + item.QWall + item.QSlab;
				num++;
			}
		}
		if (Engine.FemModel != null)
		{
			Engine.FemModel.Loads.RemoveAll((FemFrameLoad l) => IWXGWlMNKoK.Contains(l.Case));
		}
		HtFemAnalysisRunner.AwFN5nfovyq(Engine);
		jIuNpVTVa3L();
		CkThwIcNTNH();
		WindStatusSummary = $"Da xoa sach tai gio va nhom bien cua {num} dam.";
		StatusMessage = $"Da xoa sach tai gio va nhom bien cua {num} dam.";
		DCkcHtDjxdb?.Invoke();
	}

	public void uX5NpepRwVu(string? string_104)
	{
		if (Engine?.Beams == null)
		{
			return;
		}
		SelectedBeams.Clear();
		List<HtBeam> list;
		if (!string.IsNullOrWhiteSpace(string_104))
		{
			string TwsGW9cVOuE = string_104.Trim();
			list = Engine.Beams.Where((HtBeam b) =>
			{
				if (string.IsNullOrEmpty(b.WindBoundaryGroup))
				{
					return false;
				}
				if (!b.WindBoundaryGroup.Equals(TwsGW9cVOuE, StringComparison.OrdinalIgnoreCase))
				{
					if (TwsGW9cVOuE == "X_Minus" && b.WindBoundaryGroup == "X_Windward")
					{
						return true;
					}
					if (TwsGW9cVOuE == "X_Plus" && b.WindBoundaryGroup == "X_Leeward")
					{
						return true;
					}
					if (TwsGW9cVOuE == "Y_Minus" && b.WindBoundaryGroup == "Y_Windward")
					{
						return true;
					}
					if (!(TwsGW9cVOuE == "Y_Plus") || !(b.WindBoundaryGroup == "Y_Leeward"))
					{
						return false;
					}
					return true;
				}
				return true;
			}).ToList();
		}
		else
		{
			list = Engine.Beams.Where((HtBeam b) => !string.IsNullOrEmpty(b.WindBoundaryGroup)).ToList();
		}
		foreach (HtBeam item in list)
		{
			SelectedBeams.Add(item);
		}
		StatusMessage = $"Da chon {list.Count} dam thuoc nhom gio '{string_104 ?? "Tat ca"}'.";
		DCkcHtDjxdb?.Invoke();
	}

	public void JB3Nplg2Lu4()
	{
		try
		{
			if (!Engine.WindResult.HasValue)
			{
				AAxNpHxYSMJ();
			}
			if (Engine.WindResult.HasValue && StoryMassItems.Count != 0)
			{
				if (WindGroupTotalCount == 0)
				{
					vT0NpCR6Gg4();
				}
				if (string.IsNullOrWhiteSpace(SelectedWindCaseXPlus) || string.IsNullOrWhiteSpace(SelectedWindCaseXMinus) || string.IsNullOrWhiteSpace(SelectedWindCaseYPlus) || string.IsNullOrWhiteSpace(SelectedWindCaseYMinus))
				{
					udVNdzdu0FF();
				}
				string text = ((!string.IsNullOrWhiteSpace(SelectedWindCaseXPlus)) ? SelectedWindCaseXPlus : "WindX+");
				string text2 = (string.IsNullOrWhiteSpace(SelectedWindCaseXMinus) ? "WindX-" : SelectedWindCaseXMinus);
				string text3 = (string.IsNullOrWhiteSpace(SelectedWindCaseYPlus) ? "WindY+" : SelectedWindCaseYPlus);
				string text4 = ((!string.IsNullOrWhiteSpace(SelectedWindCaseYMinus)) ? SelectedWindCaseYMinus : "WindY-");
				string[] xFDGW3C3yLB = new string[4] { text, text2, text3, text4 };
				bool flag = false;
				string[] array = xFDGW3C3yLB;
				foreach (string nZmGWJq2gJD in array)
				{
					if (!Engine.RevitLoadCases.Any((HtRevitLoadCase c) => c.Name.Equals(nZmGWJq2gJD, StringComparison.OrdinalIgnoreCase)))
					{
						Engine.RevitLoadCases.Add(new HtRevitLoadCase
						{
							Id = Engine.RevitLoadCases.Count + 1,
							Name = nZmGWJq2gJD,
							Nature = "Wind",
							SelfWeightMultiplier = 0.0
						});
						flag = true;
					}
				}
				if (flag)
				{
					DisplayLoadCases.Clear();
					foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
					{
						KSKNd52bagH(revitLoadCase);
						DisplayLoadCases.Add(revitLoadCase);
					}
				}
				y1dhwPJkOZZ("Gan gio len dam bien (4 Cases)");
				HashSet<string> Dp9GWT5meU4 = new HashSet<string>(xFDGW3C3yLB, StringComparer.OrdinalIgnoreCase)
				{
					"WindX+", "WindX-", "WindY+", "WindY-", "WindX", "WindY", "W_X", "W_XX", "W_Y", "W_YY",
					"WX", "WXX", "WY", "WYY"
				};
				foreach (HtBeam beam in Engine.Beams)
				{
					foreach (string item in Dp9GWT5meU4)
					{
						beam.CaseLineLoads.Remove(item);
					}
				}
				if (Engine.FemModel != null)
				{
					Engine.FemModel.Loads.RemoveAll((FemFrameLoad l) => Dp9GWT5meU4.Contains(l.Case));
				}
				int num = 0;
				(WindDirectionResult, WindDirectionResult, WindTurbulenceParameters, WindTurbulenceParameters, AerodynamicCoefficientResult, AerodynamicCoefficientResult) value = Engine.WindResult.Value;
				for (int num2 = 0; num2 < StoryMassItems.Count; num2++)
				{
					HtStoryMass MIlGWvYm90h = StoryMassItems[num2];
					if (!MIlGWvYm90h.IsWindActive)
					{
						continue;
					}
					double num3 = ((num2 >= value.Item1.FloorResults.Count) ? 0.0 : value.Item1.FloorResults[num2].Fk);
					double num4 = ((num2 >= value.Item2.FloorResults.Count) ? 0.0 : value.Item2.FloorResults[num2].Fk);
					if (!(MIlGWvYm90h.FkX <= 0.0))
					{
						num3 = MIlGWvYm90h.FkX;
					}
					if (!(MIlGWvYm90h.FkY <= 0.0))
					{
						num4 = MIlGWvYm90h.FkY;
					}
					double windReductionFactorXValue = WindReductionFactorXValue;
					double windReductionFactorYValue = WindReductionFactorYValue;
					double num5 = num3 * windReductionFactorXValue;
					double num6 = num4 * windReductionFactorYValue;
					MIlGWvYm90h.Fx = Math.Round(num5, 2);
					MIlGWvYm90h.Fy = Math.Round(num6, 2);
					int zuIGWbfTF3G = num2 + 1;
					List<HtBeam> source = Engine.Beams.Where((HtBeam b) =>
					{
						if (b.Story == zuIGWbfTF3G)
						{
							return true;
						}
						return b.N1 != null && Math.Abs(b.N1.Z - MIlGWvYm90h.Elevation) < 0.8;
					}).ToList();
					List<HtBeam> list = source.Where((HtBeam b) => b.WindBoundaryGroup == "X_Minus" || b.WindBoundaryGroup == "X_Windward").ToList();
					List<HtBeam> list2 = source.Where((HtBeam b) => b.WindBoundaryGroup == "X_Plus" || b.WindBoundaryGroup == "X_Leeward").ToList();
					List<HtBeam> list3 = source.Where((HtBeam b) => b.WindBoundaryGroup == "Y_Minus" || b.WindBoundaryGroup == "Y_Windward").ToList();
					List<HtBeam> list4 = source.Where((HtBeam b) => b.WindBoundaryGroup == "Y_Plus" || b.WindBoundaryGroup == "Y_Leeward").ToList();
					double num7 = list.Sum((HtBeam b) => Math.Max(0.1, b.L));
					double num8 = list2.Sum((HtBeam b) => Math.Max(0.1, b.L));
					double num9 = list3.Sum((HtBeam b) => Math.Max(0.1, b.L));
					double num10 = list4.Sum((HtBeam b) => Math.Max(0.1, b.L));
					if (Math.Abs(num5) > 0.0001)
					{
						if (num7 > 0.1)
						{
							double value2 = num5 * (2520.0 / 4095.0) / num7;
							foreach (HtBeam item2 in list)
							{
								item2.CaseLineLoads[text] = Math.Round(value2, 3);
								item2.QTotal = item2.QSelfWeight + item2.QWall + item2.QSlab;
								num++;
							}
						}
						if (num8 > 0.1)
						{
							double value3 = num5 * 0.3846153846153846 / num8;
							foreach (HtBeam item3 in list2)
							{
								item3.CaseLineLoads[text] = Math.Round(value3, 3);
								item3.QTotal = item3.QSelfWeight + item3.QWall + item3.QSlab;
								num++;
							}
						}
						if (!(num8 <= 0.1))
						{
							double value4 = (0.0 - num5 * (2520.0 / 4095.0)) / num8;
							foreach (HtBeam item4 in list2)
							{
								item4.CaseLineLoads[text2] = Math.Round(value4, 3);
								item4.QTotal = item4.QSelfWeight + item4.QWall + item4.QSlab;
								num++;
							}
						}
						if (num7 > 0.1)
						{
							double value5 = (0.0 - num5 * 0.3846153846153846) / num7;
							foreach (HtBeam item5 in list)
							{
								item5.CaseLineLoads[text2] = Math.Round(value5, 3);
								item5.QTotal = item5.QSelfWeight + item5.QWall + item5.QSlab;
								num++;
							}
						}
					}
					if (!(Math.Abs(num6) > 0.0001))
					{
						continue;
					}
					if (!(num9 <= 0.1))
					{
						double value6 = num6 * (2520.0 / 4095.0) / num9;
						foreach (HtBeam item6 in list3)
						{
							item6.CaseLineLoads[text3] = Math.Round(value6, 3);
							item6.QTotal = item6.QSelfWeight + item6.QWall + item6.QSlab;
							num++;
						}
					}
					if (!(num10 <= 0.1))
					{
						double value7 = num6 * 0.3846153846153846 / num10;
						foreach (HtBeam item7 in list4)
						{
							item7.CaseLineLoads[text3] = Math.Round(value7, 3);
							item7.QTotal = item7.QSelfWeight + item7.QWall + item7.QSlab;
							num++;
						}
					}
					if (!(num10 <= 0.1))
					{
						double value8 = (0.0 - num6 * (2520.0 / 4095.0)) / num10;
						foreach (HtBeam item8 in list4)
						{
							item8.CaseLineLoads[text4] = Math.Round(value8, 3);
							item8.QTotal = item8.QSelfWeight + item8.QWall + item8.QSlab;
							num++;
						}
					}
					if (!(num9 > 0.1))
					{
						continue;
					}
					double value9 = (0.0 - num6 * 0.3846153846153846) / num9;
					foreach (HtBeam item9 in list3)
					{
						item9.CaseLineLoads[text4] = Math.Round(value9, 3);
						item9.QTotal = item9.QSelfWeight + item9.QWall + item9.QSlab;
						num++;
					}
				}
				HtFemAnalysisRunner.AwFN5nfovyq(Engine);
				DisplayLoadCases.Clear();
				foreach (HtRevitLoadCase revitLoadCase2 in Engine.RevitLoadCases)
				{
					KSKNd52bagH(revitLoadCase2);
					DisplayLoadCases.Add(revitLoadCase2);
				}
				CkThwIcNTNH();
				EVANd8nXxqR();
				int value10 = Enumerable.Count(DisplayLoadCombos, (HtRevitLoadCombination c) => c.Components.Keys.Any((string k) => xFDGW3C3yLB.Contains(k, StringComparer.OrdinalIgnoreCase) || k.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || k.IndexOf("W_", StringComparison.OrdinalIgnoreCase) >= 0));
				HtRevitLoadCombination htRevitLoadCombination = DisplayLoadCombos.FirstOrDefault((HtRevitLoadCombination c) => c.Components.Keys.Any((string k) => xFDGW3C3yLB.Contains(k, StringComparer.OrdinalIgnoreCase) || k.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || k.IndexOf("W_", StringComparison.OrdinalIgnoreCase) >= 0 || k.IndexOf("GIO", StringComparison.OrdinalIgnoreCase) >= 0));
				if (htRevitLoadCombination != null)
				{
					SelectedCombo = htRevitLoadCombination;
				}
				WindStatusSummary = $"Perimeter Beams: {num} luot gan dam bien (PX={WindReductionFactorXValue:0.##}, PY={WindReductionFactorYValue:0.##}) -> 4 Case: '{text}', '{text2}', '{text3}', '{text4}' (Tai tieu chuan Fk, {value10} to hop gio).";
				StatusMessage = $"Da gan tai gio TIEU CHUAN (Fk) len dam bien 4 huong (PX={WindReductionFactorXValue:0.##}, PY={WindReductionFactorYValue:0.##}, {num} luot dam). Cac to hop hien huu va tai tuong/san duoc bao toan 100%.";
				DCkcHtDjxdb?.Invoke();
			}
			else
			{
				StatusMessage = "Chua co ket qua tinh gio de gan.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi gan gio dam bien: " + ex.Message;
		}
	}

	public void F1XNpMQx4CC()
	{
		if (WindAssignMode == 0)
		{
			JB3Nplg2Lu4();
			return;
		}
		try
		{
			if (!Engine.WindResult.HasValue)
			{
				AAxNpHxYSMJ();
			}
			if (Engine.WindResult.HasValue && StoryMassItems.Count != 0)
			{
				string YVlGWQJSYUQ = ((!string.IsNullOrWhiteSpace(SelectedWindCaseX)) ? SelectedWindCaseX : "WindX");
				string IIkGW6poqEQ = (string.IsNullOrWhiteSpace(SelectedWindCaseY) ? "WindY" : SelectedWindCaseY);
				(WindDirectionResult, WindDirectionResult, WindTurbulenceParameters, WindTurbulenceParameters, AerodynamicCoefficientResult, AerodynamicCoefficientResult) value = Engine.WindResult.Value;
				double windReductionFactorXValue = WindReductionFactorXValue;
				double windReductionFactorYValue = WindReductionFactorYValue;
				Engine.ijiN51YMahx(value.Item1, value.Item2, StoryMassItems.ToList(), YVlGWQJSYUQ, IIkGW6poqEQ, windReductionFactorXValue, windReductionFactorYValue);
				DisplayLoadCases.Clear();
				foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
				{
					KSKNd52bagH(revitLoadCase);
					DisplayLoadCases.Add(revitLoadCase);
				}
				CkThwIcNTNH();
				EVANd8nXxqR();
				HtRevitLoadCombination htRevitLoadCombination = DisplayLoadCombos.FirstOrDefault((HtRevitLoadCombination c) => c.Components.Keys.Any((string k) => k.Equals(YVlGWQJSYUQ, StringComparison.OrdinalIgnoreCase) || k.Equals(IIkGW6poqEQ, StringComparison.OrdinalIgnoreCase) || k.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || k.IndexOf("W_", StringComparison.OrdinalIgnoreCase) >= 0 || k.IndexOf("GIO", StringComparison.OrdinalIgnoreCase) >= 0)) ?? DisplayLoadCombos.FirstOrDefault();
				if (htRevitLoadCombination != null)
				{
					SelectedCombo = htRevitLoadCombination;
				}
				int value2 = Enumerable.Count(DisplayLoadCombos, (HtRevitLoadCombination c) => c.Components.Keys.Any((string k) => k.Equals(YVlGWQJSYUQ, StringComparison.OrdinalIgnoreCase) || k.Equals(IIkGW6poqEQ, StringComparison.OrdinalIgnoreCase) || k.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || k.IndexOf("W_", StringComparison.OrdinalIgnoreCase) >= 0));
				WindStatusSummary = $"Applied: {StoryMassItems.Count} stories (PX={windReductionFactorXValue:0.##}, PY={windReductionFactorYValue:0.##}) -> Case X: '{YVlGWQJSYUQ}', Case Y: '{IIkGW6poqEQ}' (Tai tieu chuan Fk, {value2} to hop gio).";
				StatusMessage = $"Da gan tai gio TIEU CHUAN (Fk) vao tam CM cua {StoryMassItems.Count} tang (PX={windReductionFactorXValue:0.##}, PY={windReductionFactorYValue:0.##}, Case X: '{YVlGWQJSYUQ}', Case Y: '{IIkGW6poqEQ}'). To hop cu duoc giu nguyen.";
				DCkcHtDjxdb?.Invoke();
			}
			else
			{
				StatusMessage = "Chua co ket qua tinh gio de gan.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi gan gio vao CM: " + ex.Message;
		}
	}

	public void xqwNp9npV6D()
	{
		OQFNdWhaJ4J();
		AAxNpHxYSMJ();
		F1XNpMQx4CC();
	}

	public void GSVNpx96SJx()
	{
		Cursor overrideCursor = Mouse.OverrideCursor;
		try
		{
			if (StoryMassItems.Count == 0 || !StoryMassItems.Any((HtStoryMass s) => !(s.Fx <= 0.01) || s.Fy > 0.01))
			{
				AAxNpHxYSMJ();
			}
			if (StoryMassItems.Count == 0 || !StoryMassItems.Any((HtStoryMass s) => !(s.Fx <= 0.01) || s.Fy > 0.01))
			{
				StatusMessage = "Chua co ket qua luc gio de day sang ETABS. Vui long kiem tra tinh gio truoc.";
				return;
			}
			Mouse.OverrideCursor = Cursors.Wait;
			StatusMessage = "Dang day tai trong gio TCVN 2737:2023 sang ETABS...";
			string string_ = (string.IsNullOrWhiteSpace(SelectedWindCaseX) ? "W_X" : SelectedWindCaseX);
			string string_2 = (string.IsNullOrWhiteSpace(SelectedWindCaseY) ? "W_Y" : SelectedWindCaseY);
			if (EtabsE2kExporter.CPiNEKCldOX(Engine, StoryMassItems.ToList(), string_, string_2, DisplayLoadCombos.ToList(), out var string_3))
			{
				StatusMessage = string_3;
			}
			else
			{
				StatusMessage = string_3;
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi day tai gio sang ETABS: " + ex.Message;
		}
		finally
		{
			Mouse.OverrideCursor = overrideCursor;
		}
	}

	public void mVUNpmT3OcX()
	{
		try
		{
			if (StoryMassItems.Count == 0)
			{
				AAxNpHxYSMJ();
			}
			if (StoryMassItems.Count != 0)
			{
				List<HtStoryMass> list = StoryMassItems.OrderByDescending((HtStoryMass s) => s.Elevation).ToList();
				StringBuilder stringBuilder = new StringBuilder();
				foreach (HtStoryMass item in list)
				{
					string value = $"D_Story{item.StoryIndex}";
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(7, 6, stringBuilder2);
					handler.AppendFormatted(item.StoryName);
					handler.AppendLiteral("\t");
					handler.AppendFormatted(value);
					handler.AppendLiteral("\t");
					handler.AppendFormatted(item.Fx, "F2");
					handler.AppendLiteral("\t");
					handler.AppendFormatted(item.Fy, "F2");
					handler.AppendLiteral("\t0\t");
					handler.AppendFormatted(item.Xcm, "F3");
					handler.AppendLiteral("\t");
					handler.AppendFormatted(item.Ycm, "F3");
					stringBuilder2.AppendLine(ref handler);
				}
				Clipboard.SetText(stringBuilder.ToString().TrimEnd('\r', '\n'));
				StatusMessage = $"Da copy bang tai gio {list.Count} tang (Top-to-Bottom, 7 cot ETABS) vao Clipboard. Click vao o dau tien trong ETABS va nhan Ctrl+V de dan.";
			}
			else
			{
				StatusMessage = "Chua co du lieu gio de copy.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi copy bang tai gio: " + ex.Message;
		}
	}

	public void KaONpjHrcnm()
	{
		try
		{
			WindLoadViewModel windLoadViewModel = new WindLoadViewModel();
			windLoadViewModel.SelectedSoftware = "Mô hình FEM (HT-Analysis)";
			windLoadViewModel.ReadFromEtabsCommand.Execute(null);
			WindLoadWindow windLoadWindow2 = new WindLoadWindow();
			windLoadWindow2.DataContext = windLoadViewModel;
			new WindowInteropHelper(windLoadWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
			windLoadWindow2.Show();
			StatusMessage = "Da mo cua so Tinh Tai Trong Gio TCVN 2737:2023.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi mo Tool Gio TCVN: " + ex.Message;
		}
	}

	public void kAANpNmy0Vx()
	{
		try
		{
			if (StoryMassItems.Count == 0 || !StoryMassItems.Any((HtStoryMass s) => !(s.Fx <= 0.01) || s.Fy > 0.01))
			{
				AAxNpHxYSMJ();
			}
			if (StoryMassItems.Count == 0)
			{
				MessageBox.Show("Chưa có dữ liệu tầng để xuất thuyết minh.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Excel Workbook (*.xlsx)|*.xlsx",
				FileName = $"HT_TinhGio_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
				Title = "Xuất Thuyết minh tính toán tải gió TCVN 2737:2023"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			WindLoadViewModel windLoadViewModel = new WindLoadViewModel();
			int num = Array.FindIndex(WindTerrainCalculator.WindZones, (WindPressureZone windPressureZone_0) => windPressureZone_0.ZoneName.Equals(WindZone, StringComparison.OrdinalIgnoreCase));
			if (num >= 0)
			{
				windLoadViewModel.SelectedWindZoneIndex = num;
			}
			int num2 = WindTerrains.IndexOf(SelectedWindTerrain);
			if (num2 >= 0)
			{
				windLoadViewModel.SelectedTerrainIndex = num2;
			}
			if (SelectedWindProvince != null)
			{
				windLoadViewModel.SelectedProvince = SelectedWindProvince;
			}
			if (SelectedWindLocation != null)
			{
				windLoadViewModel.SelectedLocation = SelectedWindLocation;
			}
			windLoadViewModel.Stories.Clear();
			foreach (HtStoryMass storyMassItem in StoryMassItems)
			{
				windLoadViewModel.Stories.Add(new WindStoryItem
				{
					StoryName = storyMassItem.StoryName,
					Elevation = storyMassItem.Elevation,
					StoryHeight = ((storyMassItem.StoryHeight <= 0.0) ? 3.3 : storyMassItem.StoryHeight),
					Bx = ((storyMassItem.Bx <= 0.0) ? 15.0 : storyMassItem.Bx),
					By = ((storyMassItem.By <= 0.0) ? 15.0 : storyMassItem.By),
					CenterX = storyMassItem.Xcm,
					CenterY = storyMassItem.Ycm,
					IsIncluded = storyMassItem.IsWindActive
				});
			}
			windLoadViewModel.T1XDisplay = ((ModalT1X <= 0.0) ? 0.5 : ModalT1X);
			windLoadViewModel.T1YDisplay = ((ModalT1Y <= 0.0) ? 0.5 : ModalT1Y);
			windLoadViewModel.CalculateCommand.Execute(null);
			WindLoadExcelExporter.Export(saveFileDialog.FileName, windLoadViewModel);
			StatusMessage = "Đã xuất thuyết minh tính gió thành công: " + Path.GetFileName(saveFileDialog.FileName);
			MessageBox.Show("Đã xuất file Excel thuyết minh tính gió thành công!", "Hoàn tất", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi xuất thuyết minh gió: " + ex.Message;
			MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public void tCqhw5ShKHH()
	{
		if (Engine?.RevitLoadCases != null)
		{
			y1dhwPJkOZZ("Them truong hop tai moi");
			int num = 1;
			string bc5GW2Ft05Z = $"CASE_{1}";
			while (Engine.RevitLoadCases.Any((HtRevitLoadCase c) => c.Name.Equals(bc5GW2Ft05Z, StringComparison.OrdinalIgnoreCase)))
			{
				num++;
				bc5GW2Ft05Z = $"CASE_{num}";
			}
			int id = ((Engine.RevitLoadCases.Count <= 0) ? 1 : (Engine.RevitLoadCases.Max((HtRevitLoadCase c) => c.Id) + 1));
			HtRevitLoadCase htRevitLoadCase = new HtRevitLoadCase
			{
				Id = id,
				Name = bc5GW2Ft05Z,
				Nature = "Other",
				SelfWeightMultiplier = 0.0
			};
			Engine.RevitLoadCases.Add(htRevitLoadCase);
			DisplayLoadCases.Add(htRevitLoadCase);
			KSKNd52bagH(htRevitLoadCase);
			if (!AvailableCaseItems.Contains(bc5GW2Ft05Z))
			{
				AvailableCaseItems.Add(bc5GW2Ft05Z);
			}
			SelectedDisplayLoadCase = htRevitLoadCase;
			StatusMessage = "Da tao truong hop tai moi '" + bc5GW2Ft05Z + "'.";
			DCkcHtDjxdb?.Invoke();
		}
	}

	public void RHThwuH2nq0()
	{
		if (SelectedDisplayLoadCase == null || Engine?.RevitLoadCases == null)
		{
			StatusMessage = "Vui long chon 1 truong hop tai trong bang LOAD CASES de xoa.";
			return;
		}
		HtRevitLoadCase selectedDisplayLoadCase = SelectedDisplayLoadCase;
		if (!selectedDisplayLoadCase.IsSelfWeight && !selectedDisplayLoadCase.Name.Equals("DEAD", StringComparison.OrdinalIgnoreCase) && !selectedDisplayLoadCase.Name.Equals("SW", StringComparison.OrdinalIgnoreCase))
		{
			y1dhwPJkOZZ("Xoa truong hop tai " + selectedDisplayLoadCase.Name);
			string sikGWIaSuPi = selectedDisplayLoadCase.Name;
			Engine.RevitLoadCases.Remove(selectedDisplayLoadCase);
			DisplayLoadCases.Remove(selectedDisplayLoadCase);
			foreach (HtBeam beam in Engine.Beams)
			{
				beam.CaseLineLoads.Remove(sikGWIaSuPi);
				beam.PartialLoads.RemoveAll((HtBeamPartialLoad pl) => pl.LoadCase.Equals(sikGWIaSuPi, StringComparison.OrdinalIgnoreCase));
			}
			foreach (HtSlab slab in Engine.Slabs)
			{
				slab.CaseLoads.Remove(sikGWIaSuPi);
			}
			AvailableCaseItems.Remove(sikGWIaSuPi);
			if (string.Equals(A2oclPX9UJK, sikGWIaSuPi, StringComparison.OrdinalIgnoreCase))
			{
				A2oclPX9UJK = AvailableCaseItems.FirstOrDefault() ?? "DEAD";
				OnPropertyChanged("ActiveCase");
			}
			SelectedDisplayLoadCase = DisplayLoadCases.FirstOrDefault();
			CkThwIcNTNH();
			lxfhwSHmRO6();
			HasValidResults = false;
			StatusMessage = "Da xoa truong hop tai '" + sikGWIaSuPi + "'.";
			DCkcHtDjxdb?.Invoke();
		}
		else
		{
			StatusMessage = "Khong the xoa truong hop trong luong ban than '" + selectedDisplayLoadCase.Name + "'.";
		}
	}

	public void Ci9Npc7PkvC()
	{
		List<HtBeam> list;
		if (SelectedBeams.Count > 0)
		{
			list = SelectedBeams.ToList();
		}
		else
		{
			list = ((yiTcxzOangB != null) ? new List<HtBeam> { yiTcxzOangB } : new List<HtBeam>());
		}
		if (list.Count != 0)
		{
			y1dhwPJkOZZ("Gan tai cau thang len dam");
			double stairEquivalentBeamLoad = StairEquivalentBeamLoad;
			string text = (string.IsNullOrWhiteSpace(StairTargetCase) ? "DEAD" : StairTargetCase.Trim());
			foreach (HtBeam item in list)
			{
				item.CaseLineLoads[text] = stairEquivalentBeamLoad;
				if (text.Equals("DEAD", StringComparison.OrdinalIgnoreCase) || text.Equals("SDL", StringComparison.OrdinalIgnoreCase) || text.Equals("WALL", StringComparison.OrdinalIgnoreCase))
				{
					item.QWall = stairEquivalentBeamLoad;
				}
			}
			lxfhwSHmRO6();
			HasValidResults = false;
			StatusMessage = $"Da gan tai cau thang q={stairEquivalentBeamLoad:F2} kN/m (Case '{text}') vao {list.Count} dam dang chon.";
			DCkcHtDjxdb?.Invoke();
		}
		else
		{
			StatusMessage = "Vui long chon it nhat 1 dam tren Canvas de gan tai cau thang.";
		}
	}

	public void QB0NpTy0LT1()
	{
		oe5c9voN0oG.Clear();
		FemSolverModel femModel = Engine.FemModel;
		if (femModel != null)
		{
			oe5c9voN0oG.AddRange(femModel.I16NWZjLyMo);
			HashSet<int> UQAGW8mJnLM = new HashSet<int>(femModel.I16NWZjLyMo.Select((FemModelIssue r) => r.ElementId));
			foreach (FemMember item in femModel.Members.Where((FemMember v) => !UQAGW8mJnLM.Contains(v.Id)))
			{
				HtVec p = femModel.Nodes[item.p8INSwraEM3].P;
				oe5c9voN0oG.Add(new FemModelIssue
				{
					ElementId = item.Id,
					Name = item.Name,
					Kind = ((item.Column != null) ? "Cột" : (item.DFFNSQLGvUO ? "Dầm None" : "Dầm")),
					NodeNumber = item.p8INSwraEM3 + 1,
					X = p.X,
					Y = p.Y,
					Z = p.Z
				});
			}
			foreach (FemPanel item2 in femModel.Panels.Where((FemPanel v) => !UQAGW8mJnLM.Contains(v.Id)))
			{
				HtVec htVec = item2.Uq3NS2pXvGq[0];
				oe5c9voN0oG.Add(new FemModelIssue
				{
					ElementId = item2.Id,
					Name = item2.Name,
					Kind = "Sàn/tấm",
					X = htVec.X,
					Y = htVec.Y,
					Z = htVec.Z
				});
			}
			using List<FemModelIssue>.Enumerator enumerator3 = oe5c9voN0oG.GetEnumerator();
			FemModelIssue femModelIssue;
			object obj;
			for (; enumerator3.MoveNext(); femModelIssue.Story = (string)obj)
			{
				FemModelIssue gG2GWqi1kVn = enumerator3.Current;
				int cpkGWapgq53 = femModel.Members.FirstOrDefault((FemMember v) => v.Id == gG2GWqi1kVn.ElementId)?.Beam?.Story ?? femModel.Members.FirstOrDefault((FemMember v) => v.Id == gG2GWqi1kVn.ElementId)?.Column?.Story ?? femModel.Panels.FirstOrDefault((FemPanel v) => v.Id == gG2GWqi1kVn.ElementId)?.Story ?? (-1);
				femModelIssue = gG2GWqi1kVn;
				HtLevel? htLevel = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == cpkGWapgq53);
				if (htLevel == null)
				{
					obj = null;
				}
				else
				{
					obj = htLevel.Name;
					if (obj != null)
					{
						continue;
					}
				}
				obj = "--";
			}
		}
		OnPropertyChanged("FinderItems");
		OnPropertyChanged("HasDiagnostics");
		OnPropertyChanged("DiagnosticsBadgeDisplay");
		OnPropertyChanged("FinderSummaryDisplay");
	}

	private void m8GNp3ucHae()
	{
		QB0NpTy0LT1();
		FinderSearch = "";
		SelectedFinderItem = null;
		OnPropertyChanged("SelectedFinderItem");
		ActiveDockTab = "finder";
		IsBottomDockExpanded = true;
		SelectedTabIndex = 5;
		IsCompareTableVisible = true;
	}

	private void LcFNpZhvWeB(bool bool_110)
	{
		if (!Engine.IsBenchmarkModel)
		{
			FemModelIssue row = SelectedFinderItem;
			if (row == null)
			{
				StatusMessage = "Chọn một dòng trong bảng Tìm phần tử trước.";
				return;
			}
			Handler.SelectedRevitIds = ((bool_110 && !string.IsNullOrEmpty(row.Issue)) ? (from v in oe5c9voN0oG
				where v.Issue == row.Issue
				select v.ElementId).Distinct().ToArray() : new int[1] { row.ElementId });
			Handler.Request = HtAnalysisRequestId.SelectElements;
			ExtEvent.Raise();
		}
		else
		{
			StatusMessage = "Mô hình ví dụ không có ID Revit để chọn.";
		}
	}

	public void qQINpPtn7bP(FemModelIssue? femModelIssue_1)
	{
		if (femModelIssue_1 == null)
		{
			return;
		}
		ActiveViewTab = "3d";
		X2KNpkhD3iF();
		int elementId = femModelIssue_1.ElementId;
		List<int> list = new List<int> { elementId };
		if (!string.IsNullOrEmpty(femModelIssue_1.Issue))
		{
			foreach (Match item in Regex.Matches(femModelIssue_1.Issue, "\\b\\d{6,9}\\b"))
			{
				if (int.TryParse(item.Value, out var result) && !list.Contains(result))
				{
					list.Add(result);
				}
			}
		}
		foreach (int HZOGWkgST6f in list)
		{
			HtBeam htBeam = Engine.Beams.FirstOrDefault((HtBeam b) => b.RevitId == HZOGWkgST6f);
			if (htBeam != null)
			{
				if (!SelectedBeams.Contains(htBeam))
				{
					SelectedBeams.Add(htBeam);
				}
				if (yiTcxzOangB == null)
				{
					yiTcxzOangB = htBeam;
				}
			}
			HtColumn htColumn = Engine.Columns.FirstOrDefault((HtColumn c) => c.RevitId == HZOGWkgST6f);
			if (htColumn != null)
			{
				if (!SelectedColumns.Contains(htColumn))
				{
					SelectedColumns.Add(htColumn);
				}
				if (JS0cmVKROx6 == null)
				{
					JS0cmVKROx6 = htColumn;
				}
			}
			HtSlab htSlab = Engine.Slabs.FirstOrDefault((HtSlab s) => s.RevitId == HZOGWkgST6f);
			if (htSlab != null)
			{
				if (!SelectedSlabs.Contains(htSlab))
				{
					SelectedSlabs.Add(htSlab);
				}
				if (CLHcmnJSP6J == null)
				{
					CLHcmnJSP6J = htSlab;
				}
			}
		}
		OnPropertyChanged("SelectedBeam");
		OnPropertyChanged("SelectedColumn");
		OnPropertyChanged("SelectedSlab");
		Tn0NpAopxoj();
		mHbcHzHh3jX?.Invoke(femModelIssue_1.X, femModelIssue_1.Y, femModelIssue_1.Z);
		DCkcHtDjxdb?.Invoke();
	}

	public void mtBNpRRcL0W()
	{
		FemModelIssue selectedFinderItem = SelectedFinderItem;
		if (selectedFinderItem != null)
		{
			List<int> list = new List<int> { selectedFinderItem.ElementId };
			if (!string.IsNullOrEmpty(selectedFinderItem.Issue))
			{
				foreach (Match item in Regex.Matches(selectedFinderItem.Issue, "\\b\\d{6,9}\\b"))
				{
					if (int.TryParse(item.Value, out var result) && !list.Contains(result))
					{
						list.Add(result);
					}
				}
			}
			string text = string.Join("; ", list);
			try
			{
				Clipboard.SetText(text);
				StatusMessage = "Da sao chep Revit ID (" + text + ") vao Clipboard (dan vao Select by ID).";
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Loi sao chep Clipboard: " + ex.Message;
				return;
			}
		}
		StatusMessage = "Chua chon phan tu nao trong bang Finder de sao chep ID.";
	}

	public void kGRNpJ8fxso()
	{
		List<int> list = (from r in oe5c9voN0oG
			where !string.IsNullOrEmpty(r.Issue)
			select r.ElementId).Distinct().ToList();
		if (list.Count == 0)
		{
			list = oe5c9voN0oG.Select((FemModelIssue r) => r.ElementId).Distinct().ToList();
		}
		if (list.Count != 0)
		{
			string text = string.Join("; ", list);
			try
			{
				Clipboard.SetText(text);
				StatusMessage = $"Da sao chep {list.Count} Revit ID vao Clipboard: {text}";
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Loi sao chep Clipboard: " + ex.Message;
				return;
			}
		}
		StatusMessage = "Khong co phan tu nao de sao chep ID.";
	}

	private void V7xNpDrBy8J()
	{
		OnPropertyChanged("IsForceM3");
		OnPropertyChanged("IsForceV2");
		OnPropertyChanged("IsForceN");
		OnPropertyChanged("IsForceColM3");
		OnPropertyChanged("IsForceColM2");
		OnPropertyChanged("IsForceT");
		OnPropertyChanged("IsForceShellMxx");
		OnPropertyChanged("IsForceShellMyy");
		OnPropertyChanged("IsForceShellMxy");
		OnPropertyChanged("IsForceShellUz");
		OnPropertyChanged("IsForceWindX");
		OnPropertyChanged("IsForceWindY");
		OnPropertyChanged("IsForceDef3D");
		OnPropertyChanged("IsForceDeform");
	}

	public void QLZNpbMN2Jd()
	{
		MeshMethod = "Auto";
		MeshElementSize = 0.25;
		MeshSize = 0.5;
		MeshUseEmitters = true;
		MeshEmitterH0 = 0.1;
		MeshGrowthQ = 1.2;
		MeshPreferQuad = true;
		MeshConforming = true;
		MeshSmoothing = true;
		MeshOrthogonalBay = true;
		StatusMessage = "Đã khôi phục thiết lập lưới mặc định (Auto, sàn 0,5 m, móng 0,25 m).";
		DCkcHtDjxdb?.Invoke();
	}

	public void cm8NpvJiIjI()
	{
		List<string> list = new List<string>();
		if (Engine.CaseResultsCache.ContainsKey("BAO_ULS"))
		{
			list.Add("BAO_ULS");
		}
		foreach (string item in from k in Engine.CaseResultsCache.Keys
			where k.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase)
			orderby k
			select k)
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		if (Engine.CaseResultsCache.ContainsKey("BAO_SLS") && !list.Contains("BAO_SLS"))
		{
			list.Add("BAO_SLS");
		}
		foreach (string item2 in Engine.CaseResultsCache.Keys.OrderBy((string k) => k))
		{
			if (!list.Contains(item2) && !item2.EndsWith("_LONGTERM"))
			{
				list.Add(item2);
			}
		}
		if (list.Count == 0 && !string.IsNullOrEmpty(A2oclPX9UJK))
		{
			list.Add(A2oclPX9UJK);
		}
		List<string> list2 = new List<string> { "Tất cả tổ hợp" };
		list2.AddRange(list);
		if (MemberForcesComboFilterOptions.Count != list2.Count || !MemberForcesComboFilterOptions.SequenceEqual(list2))
		{
			MemberForcesComboFilterOptions.Clear();
			foreach (string item3 in list2)
			{
				MemberForcesComboFilterOptions.Add(item3);
			}
			if (!MemberForcesComboFilterOptions.Contains(jC6clfsJAV6))
			{
				jC6clfsJAV6 = "Tất cả tổ hợp";
				OnPropertyChanged("SelectedMemberForcesComboFilter");
			}
		}
		List<string> list3 = ((jC6clfsJAV6 == "Tất cả tổ hợp" || string.IsNullOrEmpty(jC6clfsJAV6)) ? list : new List<string> { jC6clfsJAV6 });
		if (!HasValidResults)
		{
			BeamForces.Clear();
			ColumnForces.Clear();
			return;
		}
		List<BeamForceResultRow> list4 = new List<BeamForceResultRow>();
		List<ColumnForceResultRow> list5 = new List<ColumnForceResultRow>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		Dictionary<string, int> VI3GWY4tDYY = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (HtLevel level in Engine.Levels)
		{
			dictionary[level.StoryIndex] = level.Name;
			VI3GWY4tDYY[level.Name] = level.StoryIndex;
		}
		if (Engine.Beams.Count > 0)
		{
			List<HtBeam> list6 = (from b in Engine.Beams
				where !b.IsNullSection
				orderby b.Story, b.Name
				select b).ToList();
			foreach (string item4 in list3)
			{
				if (!Engine.CaseResultsCache.TryGetValue(item4, out var value))
				{
					if (!(item4 == A2oclPX9UJK) && list3.Count != 1)
					{
						continue;
					}
					foreach (HtBeam item5 in list6)
					{
						string story = (dictionary.TryGetValue(item5.Story, out var value2) ? value2 : $"Story {item5.Story}");
						list4.Add(new BeamForceResultRow
						{
							ElementName = item5.Name,
							Section = item5.SectionDisplay,
							Story = story,
							Mleft = Math.Round(item5.Mleft, 2),
							Mmid = Math.Round(item5.Mmid, 2),
							Mright = Math.Round(item5.Mright, 2),
							Vmax = Math.Round(Math.Max(Math.Abs(item5.Vleft), Math.Abs(item5.Vright)), 2),
							N = Math.Round((item5.Stations?.OrderByDescending((HtStationForce v) => Math.Abs(v.N)).FirstOrDefault()?.N).GetValueOrDefault(), 2),
							GoverningCombo = item4
						});
					}
					continue;
				}
				Dictionary<int, (int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double)> dictionary2 = value.Beams.ToDictionary(((int BeamId, List<HtStationForce> Stations, double Mleft, double Mright, double Mmid, double Vleft, double Vright, double N, double Mmax, double Vmax, double MleftCenter, double MrightCenter) x) => x.BeamId);
				foreach (HtBeam item6 in list6)
				{
					if (dictionary2.TryGetValue(item6.Id, out var value3))
					{
						string story2 = (dictionary.TryGetValue(item6.Story, out var value4) ? value4 : $"Story {item6.Story}");
						list4.Add(new BeamForceResultRow
						{
							ElementName = item6.Name,
							Section = item6.SectionDisplay,
							Story = story2,
							Mleft = Math.Round(value3.Item3, 2),
							Mmid = Math.Round(value3.Item5, 2),
							Mright = Math.Round(value3.Item4, 2),
							Vmax = Math.Round(Math.Max(Math.Abs(value3.Item6), Math.Abs(value3.Item7)), 2),
							N = Math.Round(value3.Item2?.OrderByDescending((HtStationForce v) => Math.Abs(v.N)).FirstOrDefault()?.N ?? value3.Item8, 2),
							GoverningCombo = item4
						});
					}
				}
			}
		}
		if (Engine.Columns.Count > 0)
		{
			List<HtColumn> list7 = (from c in Engine.Columns
				where !(c.Width <= 0.0) && c.Height > 0.0
				orderby c.Story, c.Name
				select c).ToList();
			foreach (string item7 in list3)
			{
				if (Engine.CaseResultsCache.TryGetValue(item7, out var value5))
				{
					Dictionary<int, (int, double, double, double, double, double, double, double, double)> dictionary3 = value5.Columns.ToDictionary(((int ColId, double N, double Mtop, double Mbot, double V, double M3Top, double M3Bot, double M2Top, double M2Bot) x) => x.ColId);
					foreach (HtColumn item8 in list7)
					{
						if (dictionary3.TryGetValue(item8.Id, out var value6))
						{
							string story3 = (dictionary.TryGetValue(item8.Story, out var value7) ? value7 : $"Story {item8.Story}");
							double num = Math.Max(item8.L - item8.TopBeamH, 0.2);
							double value8 = value6.Item2;
							double value9 = value6.Item2;
							double value10 = Math.Abs(value6.Item6 - value6.Item7) / num;
							double value11 = Math.Abs(value6.Item8 - value6.Item9) / num;
							if (value5.ColumnEndForces != null && value5.ColumnEndForces.TryGetValue(item8.Id, out (double, double, double, double) value12))
							{
								(value8, value9, value10, value11) = value12;
							}
							list5.Add(new ColumnForceResultRow
							{
								ElementName = item8.Name,
								Section = item8.SectionDisplay,
								Story = story3,
								Ptop = Math.Round(value8, 1),
								Pbot = Math.Round(value9, 1),
								M2top = Math.Round(value6.Item8, 2),
								M2bot = Math.Round(value6.Item9, 2),
								M3top = Math.Round(value6.Item6, 2),
								M3bot = Math.Round(value6.Item7, 2),
								V2 = Math.Round(value10, 2),
								V3 = Math.Round(value11, 2),
								GoverningCombo = item7
							});
						}
					}
				}
				else
				{
					if (!(item7 == A2oclPX9UJK) && list3.Count != 1)
					{
						continue;
					}
					foreach (HtColumn item9 in list7)
					{
						string story4 = (dictionary.TryGetValue(item9.Story, out var value13) ? value13 : $"Story {item9.Story}");
						double num2 = Math.Max(item9.L - item9.TopBeamH, 0.2);
						double value14 = ((Math.Abs(item9.N_top) <= 1E-06) ? item9.N : item9.N_top);
						double value15 = ((Math.Abs(item9.N_bot) <= 1E-06) ? item9.N : item9.N_bot);
						double value16 = ((Math.Abs(item9.V2) <= 1E-06) ? (Math.Abs(item9.M3_top - item9.M3_bot) / num2) : item9.V2);
						double value17 = ((Math.Abs(item9.V3) <= 1E-06) ? (Math.Abs(item9.M2_top - item9.M2_bot) / num2) : item9.V3);
						list5.Add(new ColumnForceResultRow
						{
							ElementName = item9.Name,
							Section = item9.SectionDisplay,
							Story = story4,
							Ptop = Math.Round(value14, 1),
							Pbot = Math.Round(value15, 1),
							M2top = Math.Round(item9.M2_top, 2),
							M2bot = Math.Round(item9.M2_bot, 2),
							M3top = Math.Round(item9.M3_top, 2),
							M3bot = Math.Round(item9.M3_bot, 2),
							V2 = Math.Round(value16, 2),
							V3 = Math.Round(value17, 2),
							GoverningCombo = item7
						});
					}
				}
			}
		}
		List<BeamForceResultRow> ienumerable_ = (from x in list4
			orderby (!VI3GWY4tDYY.TryGetValue(x.Story, out var value18)) ? 999 : value18, x.ElementName
			select x).ToList();
		BeamForces.Ph6NFmIXEFS(ienumerable_);
		List<ColumnForceResultRow> ienumerable_2 = (from x in list5
			orderby VI3GWY4tDYY.TryGetValue(x.Story, out var value18) ? value18 : 999, x.ElementName
			select x).ToList();
		ColumnForces.Ph6NFmIXEFS(ienumerable_2);
		OnPropertyChanged("BeamForces");
		OnPropertyChanged("ColumnForces");
	}

	public void Gg2NpBbOYlk()
	{
		List<HtLevel> list = Engine.Levels.OrderBy((HtLevel l) => l.Elevation).ToList();
		if (list.Count == 0)
		{
			JointDisplacements.Clear();
			return;
		}
		List<JointDisplacementRow> list2 = new List<JointDisplacementRow>();
		FemSolverModel femModel = Engine.FemModel;
		string comboName = ((!string.IsNullOrEmpty(A2oclPX9UJK)) ? A2oclPX9UJK : "UCOMBO1");
		double num = 0.0;
		double num2 = 0.0;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			HtLevel GvsGWtumysD = list[num3];
			double num4 = ((num3 <= 0) ? 0.0 : (GvsGWtumysD.Elevation - list[num3 - 1].Elevation)) * 1000.0;
			List<HtColumn> list3 = Engine.Columns.Where((HtColumn c) => c.Story == GvsGWtumysD.StoryIndex).ToList();
			if (list3.Count == 0 && num3 > 0)
			{
				list3 = Engine.Columns.Where((HtColumn c) => c.NTop != null && Math.Abs(c.NTop.Z - GvsGWtumysD.Elevation) < 0.2).ToList();
			}
			double num5 = 0.0;
			double num6 = 0.0;
			foreach (HtColumn item in list3.Take(10).ToList())
			{
				HtNode taIG8VCOsMf = item.NTop ?? item.NBot;
				if (taIG8VCOsMf == null)
				{
					continue;
				}
				double num7 = 0.0;
				double num8 = 0.0;
				double value = 0.0;
				if (femModel != null)
				{
					int num9 = femModel.Nodes.FindIndex((FemNode n) => !(Math.Abs(n.P.X - taIG8VCOsMf.X) >= 0.05) && Math.Abs(n.P.Y - taIG8VCOsMf.Y) < 0.05 && Math.Abs(n.P.Z - taIG8VCOsMf.Z) < 0.05);
					if (num9 >= 0 && num9 < femModel.Nodes.Count)
					{
						num7 = femModel.Nodes[num9].U[0] * 1000.0;
						num8 = femModel.Nodes[num9].U[1] * 1000.0;
						value = femModel.Nodes[num9].U[2] * 1000.0;
					}
				}
				if (Math.Abs(num7) > Math.Abs(num5))
				{
					num5 = num7;
				}
				if (!(Math.Abs(num8) <= Math.Abs(num6)))
				{
					num6 = num8;
				}
				double num10 = Math.Abs(num7 - num);
				double num11 = Math.Abs(num8 - num2);
				string driftRatioX = ((!(num4 <= 0.0) && num10 > 0.01) ? $"1/{(int)Math.Round(num4 / num10)}" : "-");
				string driftRatioY = ((!(num4 <= 0.0) && !(num11 <= 0.01)) ? $"1/{(int)Math.Round(num4 / num11)}" : "-");
				bool flag = !(num4 > 0.0) || (num10 <= num4 / 500.0 && num11 <= num4 / 500.0);
				list2.Add(new JointDisplacementRow
				{
					JointId = item.Id,
					StoryName = GvsGWtumysD.Name,
					NodeName = item.Name,
					ComboName = comboName,
					Ux = Math.Round(num7, 2),
					Uy = Math.Round(num8, 2),
					Uz = Math.Round(value, 2),
					DriftX = Math.Round(num10, 2),
					DriftRatioX = driftRatioX,
					DriftY = Math.Round(num11, 2),
					DriftRatioY = driftRatioY,
					Status = (flag ? "OK" : "CHECK"),
					X = taIG8VCOsMf.X,
					Y = taIG8VCOsMf.Y,
					Z = taIG8VCOsMf.Z
				});
			}
			num = num5;
			num2 = num6;
		}
		JointDisplacements.Ph6NFmIXEFS(list2);
		OnPropertyChanged("JointDisplacements");
	}

	public void nZENpGydBg5()
	{
		try
		{
			if (IsBenchmarkModel || Engine.FemModel == null)
			{
				HtFemAnalysisRunner.AwFN5nfovyq(Engine);
			}
			HtFemAnalysisRunner.HQZN5UwQUoU(Engine);
			IsShowFemMesh = true;
			if (FoundationEngine != null && (FoundationEngine.StripFootings.Count > 0 || FoundationEngine.PileCaps.Count > 0))
			{
				FoundationDesignCalculator.U74NqPM8q1K(FoundationEngine, MeshElementSize);
				FoundationEngine.ShowCapMesh = true;
			}
			DCkcHtDjxdb?.Invoke();
			string value = ((FoundationEngine != null && FoundationEngine.CapMeshQuads.Count > 0) ? $", {FoundationEngine.CapMeshQuads.Count} phan tu mong" : "");
			StatusMessage = $"Da chia luoi san: {Engine.ShellMesh.Count} phan tu Quad (Co luoi ~{Engine.MeshSize:F1}m){value}.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi chia lưới sàn: " + ex.Message;
			m8GNp3ucHae();
			FemModelIssue femModelIssue = oe5c9voN0oG.FirstOrDefault((FemModelIssue r) => !string.IsNullOrEmpty(r.Issue));
			if (femModelIssue == null)
			{
				Match match = Regex.Match(ex.Message, "\\b\\d{6,9}\\b");
				if (match.Success && int.TryParse(match.Value, out var cNkG8sOnbfa))
				{
					FemModelIssue femModelIssue2 = oe5c9voN0oG.FirstOrDefault((FemModelIssue r) => r.ElementId == cNkG8sOnbfa);
					if (femModelIssue2 != null)
					{
						SelectedFinderItem = femModelIssue2;
					}
				}
			}
			else
			{
				SelectedFinderItem = femModelIssue;
			}
		}
	}

	public void crFNphwmtcB()
	{
		if (DisplayLoadCombos.Count <= 0)
		{
			RunAnalysisInBackground();
			return;
		}
		HtRunSolverDialog htRunSolverDialog = new HtRunSolverDialog(DisplayLoadCombos);
		Application current = Application.Current;
		object obj;
		if (current != null)
		{
			obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
			if (obj != null)
			{
				goto IL_006c;
			}
		}
		else
		{
			obj = null;
		}
		Application current2 = Application.Current;
		obj = ((current2 != null) ? current2.Windows.OfType<Window>().FirstOrDefault((Window w) => w.IsLoaded) : null);
		goto IL_006c;
		IL_006c:
		Window window = (Window)obj;
		if (window == null || !window.IsLoaded)
		{
			htRunSolverDialog.WindowStartupLocation = WindowStartupLocation.CenterScreen;
		}
		else
		{
			htRunSolverDialog.Owner = window;
		}
		if (htRunSolverDialog.ShowDialog() == true)
		{
			RunAnalysisInBackground();
		}
	}

	public void RunAnalysis()
	{
		MJhNpwCQUDQ(bool_110: false).GetAwaiter().GetResult();
	}

	public async void RunAnalysisInBackground()
	{
		try
		{
			await MJhNpwCQUDQ(bool_110: true);
		}
		catch (Exception ex)
		{
			HtFemLogger.Error("RunAnalysisInBackground", ex);
			StatusMessage = "Lỗi phân tích FEM: " + ex.Message;
		}
	}

	private async Task MJhNpwCQUDQ(bool bool_110)
	{
		_003C_003Ec__DisplayClass2468_0 obj = new _003C_003Ec__DisplayClass2468_0();
		obj.P0NG8LmKJyI = this;
		if (F3QcxMnYr8M)
		{
			StatusMessage = "Bộ giải đang chạy — chờ hoàn tất hoặc bấm Hủy.";
			return;
		}
		F3QcxMnYr8M = true;
		OnPropertyChanged("IsAnalysisRunning");
		ltmcx9bcIJb?.Dispose();
		ltmcx9bcIJb = new CancellationTokenSource();
		obj.BlQG8UoNnXD = ltmcx9bcIJb.Token;
		IsAnalysisCancellable = bool_110;
		Stopwatch analysisClock = Stopwatch.StartNew();
		HtFemLogger.Info($"Bat dau giai FEM ({(bool_110 ? "nen" : "dong bo")}): {Engine.Beams.Count} dam, {Engine.Columns.Count} cot, {Engine.Slabs.Count} san");
		HasValidResults = false;
		Engine.WyaN5hvxMNv();
		Cursor prevCursor = Mouse.OverrideCursor;
		CalculationTitle = "PHÂN TÍCH KẾT CẤU 3D FEM";
		CalculationProgressPercent = 0.0;
		CalculationStatusText = "Đang chuẩn bị mô hình phần tử hữu hạn...";
		IsCalculatingRebar = true;
		oi7NF5eHLAc();
		try
		{
			_003C_003Ec__DisplayClass2468_1 obj2 = new _003C_003Ec__DisplayClass2468_1();
			obj2.Id2G89bFhpK = obj;
			if (!bool_110)
			{
				Mouse.OverrideCursor = Cursors.Wait;
			}
			StatusMessage = "Đang phân tích FEM...";
			HtFemAnalysisRunner.AwFN5nfovyq(Engine);
			IEnumerable<HtRevitLoadCombination> enumerable;
			if (DisplayLoadCombos.Count > 0)
			{
				IEnumerable<HtRevitLoadCombination> displayLoadCombos = DisplayLoadCombos;
				enumerable = displayLoadCombos;
			}
			else
			{
				IEnumerable<HtRevitLoadCombination> displayLoadCombos = Engine.RevitCombinations;
				enumerable = displayLoadCombos;
			}
			IEnumerable<HtRevitLoadCombination> source = enumerable;
			List<HtRevitLoadCombination> list = source.Where((HtRevitLoadCombination c) => c.IsRun).ToList();
			List<string> allTargetCases = new List<string>();
			List<string> envCombos = new List<string>();
			if (list.Count <= 0)
			{
				if (!string.IsNullOrEmpty(A2oclPX9UJK))
				{
					allTargetCases.Add(A2oclPX9UJK);
				}
				else if (Engine.RevitLoadCases.Count > 0)
				{
					allTargetCases.AddRange(Engine.RevitLoadCases.Select((HtRevitLoadCase l) => l.Name));
				}
			}
			else
			{
				foreach (HtRevitLoadCombination item in list)
				{
					if (!item.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase))
					{
						allTargetCases.Add(item.Name);
					}
					else
					{
						envCombos.Add(item.Name);
					}
				}
			}
			foreach (string b6tG8mkfJRm in envCombos)
			{
				HtRevitLoadCombination htRevitLoadCombination = source.FirstOrDefault((HtRevitLoadCombination c) => c.Name.Equals(b6tG8mkfJRm, StringComparison.OrdinalIgnoreCase));
				List<string> list2 = new List<string>();
				if (!b6tG8mkfJRm.Equals("BAO_ULS", StringComparison.OrdinalIgnoreCase))
				{
					if (b6tG8mkfJRm.Equals("BAO_SLS", StringComparison.OrdinalIgnoreCase))
					{
						list2.AddRange(from c in source
							where (c.Name.StartsWith("SCOMBO", StringComparison.OrdinalIgnoreCase) || c.Name.StartsWith("TTTX", StringComparison.OrdinalIgnoreCase)) && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)
							select c.Name);
					}
					else if (htRevitLoadCombination != null && htRevitLoadCombination.Components.Count > 0)
					{
						list2.AddRange(htRevitLoadCombination.Components.Keys);
					}
				}
				else
				{
					list2.AddRange(from c in source
						where c.Name.StartsWith("UCOMBO", StringComparison.OrdinalIgnoreCase) && !c.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase)
						select c.Name);
				}
				foreach (string item2 in list2)
				{
					if (!allTargetCases.Contains(item2))
					{
						allTargetCases.Add(item2);
					}
				}
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (Engine.FemModel != null)
			{
				foreach (string item3 in allTargetCases)
				{
					foreach (string key in Engine.FemModel.JbBNWj5qtRG(item3).Keys)
					{
						hashSet.Add(key);
					}
				}
			}
			if (hashSet.Count == 0 && Engine.RevitLoadCases.Count > 0)
			{
				foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
				{
					hashSet.Add(revitLoadCase.Name);
				}
			}
			obj2.NJ9G8lK8wYT = hashSet.Count + allTargetCases.Count + envCombos.Count + 1;
			obj2.He3G8eYgk7K = 0;
			obj2.q3PG8MkDjwU = new List<string>();
			obj2.yiUG8iQJUNH = new List<(string, string)>();
			foreach (string item4 in hashSet)
			{
				obj2.yiUG8iQJUNH.Add((item4, "Đang giải FEM tải cơ bản " + item4));
			}
			foreach (string item5 in allTargetCases)
			{
				obj2.yiUG8iQJUNH.Add((item5, "Đang tổ hợp tuyến tính " + item5));
			}
			foreach (string item6 in envCombos)
			{
				obj2.yiUG8iQJUNH.Add((item6, "Đang tổng hợp cực trị tổ hợp bao " + item6));
			}
			if (!bool_110)
			{
				obj2.mcuG8CSpm4T((double pct, string calculationStatusText) =>
				{
					obj2.Id2G89bFhpK.P0NG8LmKJyI.CalculationProgressPercent = pct;
					obj2.Id2G89bFhpK.P0NG8LmKJyI.CalculationStatusText = calculationStatusText;
					obj2.Id2G89bFhpK.P0NG8LmKJyI.oi7NF5eHLAc();
				});
			}
			else
			{
				_003C_003Ec__DisplayClass2468_1 SYrG8TIXO3h = obj2;
				Dispatcher P5yG8cxg4jV = Dispatcher.CurrentDispatcher;
				if (SynchronizationContext.Current == null)
				{
					SynchronizationContext.SetSynchronizationContext((SynchronizationContext?)new DispatcherSynchronizationContext(P5yG8cxg4jV));
				}
				await Task.Run(() =>
				{
					SYrG8TIXO3h.mcuG8CSpm4T((double pct, string calculationStatusText) =>
					{
						P5yG8cxg4jV.BeginInvoke((Delegate)(Action)(() =>
						{
							SYrG8TIXO3h.Id2G89bFhpK.P0NG8LmKJyI.CalculationProgressPercent = pct;
							SYrG8TIXO3h.Id2G89bFhpK.P0NG8LmKJyI.CalculationStatusText = calculationStatusText;
						}), Array.Empty<object>());
					});
				}, SYrG8TIXO3h.Id2G89bFhpK.BlQG8UoNnXD);
				SYrG8TIXO3h.Id2G89bFhpK.BlQG8UoNnXD.ThrowIfCancellationRequested();
			}
			obj2.He3G8eYgk7K++;
			CalculationProgressPercent = 100.0;
			string text = ((string.IsNullOrEmpty(A2oclPX9UJK) || (!allTargetCases.Contains(A2oclPX9UJK) && !envCombos.Contains(A2oclPX9UJK))) ? (envCombos.FirstOrDefault() ?? allTargetCases.FirstOrDefault() ?? "UCOMBO1") : A2oclPX9UJK);
			CalculationStatusText = "Đang nạp kết quả hiển thị cho " + text + "...";
			oi7NF5eHLAc();
			HtFemAnalysisRunner.tpmN8YRlftp(Engine, text);
			if (A2oclPX9UJK != text)
			{
				A2oclPX9UJK = text;
				OnPropertyChanged("ActiveCase");
				OnPropertyChanged("PlanWindowTitle");
				OnPropertyChanged("ThreeDWindowTitle");
			}
			HasValidResults = true;
			BeamComparisons.Clear();
			ColumnComparisons.Clear();
			if (YgncUVQCaGd == "etabs")
			{
				try
				{
					(List<BeamMomentComparisonRow>, List<AxialForceComparisonRow>) tuple = EtabsFemResultReader.bBONE8Z8xKx(Engine.Beams, Engine.Columns, text);
					foreach (BeamMomentComparisonRow item7 in tuple.Item1)
					{
						BeamComparisons.Add(item7);
					}
					foreach (AxialForceComparisonRow item8 in tuple.Item2)
					{
						ColumnComparisons.Add(item8);
					}
				}
				catch (Exception ex)
				{
					StatusMessage = "Đã giải FEM; chưa so sánh ETABS: " + ex.Message;
				}
			}
			FemSolverModel femModel = Engine.FemModel;
			AccuracySummary = $"{Enumerable.Count(Engine.Beams, (HtBeam b) => !b.IsNullSection)} dầm | {Engine.Columns.Count} cột | {Engine.ShellMesh.Count} phần tử sàn | Sai số hệ: {femModel.y8KNWwmDgQF:E1}";
			StatusMessage = ((obj2.q3PG8MkDjwU.Count <= 0) ? $"FEM Solver: Đã giải & xuất nội lực cho {Engine.CaseResultsCache.Count} tổ hợp đã chọn. Hiển thị: {text}." : $"FEM Solver: Đã giải {Engine.CaseResultsCache.Count} tổ hợp ({text}). Lưu ý: {obj2.q3PG8MkDjwU[0]}");
			if (femModel.I16NWZjLyMo.Count > 0)
			{
				m8GNp3ucHae();
			}
		}
		catch (OperationCanceledException)
		{
			HasValidResults = false;
			Engine.WyaN5hvxMNv();
			HtFemAnalysisRunner.Clear(Engine);
			BeamComparisons.Clear();
			ColumnComparisons.Clear();
			AccuracySummary = "Chưa có kết quả FEM hợp lệ";
			StatusMessage = "Đã hủy tính toán FEM.";
			HtFemLogger.Info($"Nguoi dung huy giai FEM sau {analysisClock.Elapsed.TotalSeconds:F1}s");
		}
		catch (Exception ex3)
		{
			HtFemLogger.Error("RunAnalysis", ex3);
			HasValidResults = false;
			HtFemAnalysisRunner.Clear(Engine);
			BeamComparisons.Clear();
			ColumnComparisons.Clear();
			AccuracySummary = "Chưa có kết quả FEM hợp lệ";
			StatusMessage = ex3.Message;
			FemSolverModel? femModel2 = Engine.FemModel;
			if (femModel2 != null && femModel2.I16NWZjLyMo.Count > 0)
			{
				m8GNp3ucHae();
			}
		}
		finally
		{
			F3QcxMnYr8M = false;
			IsAnalysisCancellable = false;
			OnPropertyChanged("IsAnalysisRunning");
			IsCalculatingRebar = false;
			oi7NF5eHLAc();
			Mouse.OverrideCursor = prevCursor;
			HtFemLogger.Info($"Ket thuc giai FEM sau {analysisClock.Elapsed.TotalSeconds:F1}s: {StatusMessage}");
		}
		EyCNtCqNuDr();
	}

	public void cHCNpQt87XD()
	{
		try
		{
			bool flag;
			if ((flag = BeamForces.Count + ColumnForces.Count + BaseReactions.Count + JointDisplacements.Count > 0) || DisplayLoadCombos.Count != 0)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Excel Workbook (*.xlsx)|*.xlsx",
					FileName = $"HT_KetQuaFEM_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
					Title = "Xuất bảng kết quả FEM ra Excel"
				};
				if (saveFileDialog.ShowDialog() == true)
				{
					List<SimpleXlsxWriter.Sheet> ienumerable_ = new List<SimpleXlsxWriter.Sheet>
					{
						SimpleXlsxWriter.JtZN7A1dGAj("Tổ hợp tải", DisplayLoadCombos),
						SimpleXlsxWriter.JtZN7A1dGAj("Nội lực dầm", BeamForces),
						SimpleXlsxWriter.JtZN7A1dGAj("Nội lực cột", ColumnForces),
						SimpleXlsxWriter.JtZN7A1dGAj("Phản lực chân cột", BaseReactions),
						SimpleXlsxWriter.JtZN7A1dGAj("Chuyển vị nút", JointDisplacements)
					};
					SimpleXlsxWriter.Jg6N7YCPCjG(saveFileDialog.FileName, ienumerable_);
					StatusMessage = "Đã xuất kết quả FEM ra Excel: " + Path.GetFileName(saveFileDialog.FileName);
					if (!flag)
					{
						StatusMessage += " (chưa có nội lực — chỉ có bảng tổ hợp)";
					}
				}
			}
			else
			{
				MessageBox.Show("Chưa có kết quả để xuất. Hãy chạy tính toán FEM (F5) trước.", "Xuất Excel", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi xuất Excel: " + ex.Message;
			MessageBox.Show("Không xuất được file Excel:\n" + ex.Message, "Xuất Excel", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	public void LuQNp6Z308o()
	{
		cM1cUnBUdZ9 = ((!(cM1cUnBUdZ9 == "blank") && !string.IsNullOrEmpty(cM1cUnBUdZ9)) ? cM1cUnBUdZ9 : "4story");
		YgncUVQCaGd = "fem";
		OnPropertyChanged("ModelMode");
		OnPropertyChanged("DataSource");
		OnPropertyChanged("IsRevitModel");
		OnPropertyChanged("IsBenchmarkModel");
		AvailableStories.Clear();
		foreach (HtLevel item in Engine.Levels.OrderBy((HtLevel l) => l.Elevation))
		{
			AvailableStories.Add(item);
		}
		if (AvailableStories.Count > 0 && (xEScxSYyluw < 0 || !AvailableStories.Any((HtLevel htLevel_1) => htLevel_1.StoryIndex == xEScxSYyluw)))
		{
			xEScxSYyluw = AvailableStories[0].StoryIndex;
		}
		OnPropertyChanged("AvailableStories");
		OnPropertyChanged("ActiveStory");
		OnPropertyChanged("ActiveStoryTitle");
		AvailableGrids.Clear();
		foreach (HtGridLine grid in Engine.Grids)
		{
			AvailableGrids.Add(grid);
		}
		if (AvailableGrids.Count > 0 && SelectedElevationGrid == null)
		{
			SelectedElevationGrid = AvailableGrids[0];
		}
		OnPropertyChanged("AvailableGrids");
		DisplayLoadCases.Clear();
		foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
		{
			KSKNd52bagH(revitLoadCase);
			DisplayLoadCases.Add(revitLoadCase);
		}
		OnPropertyChanged("DisplayLoadCases");
		OnPropertyChanged("FemLoadCases");
		OnPropertyChanged("AvailableLoadCaseNames");
		DisplayLoadCombos.Clear();
		foreach (HtRevitLoadCombination revitCombination in Engine.RevitCombinations)
		{
			DisplayLoadCombos.Add(revitCombination);
		}
		OnPropertyChanged("DisplayLoadCombos");
		mlVhwXq74Hw();
		kWsNpq5ljZG();
		udVNdzdu0FF();
		Fh4NpO5olM6();
		List<HtStoryMass> source = ((Engine.StoryMasses == null || Engine.StoryMasses.Count <= 0) ? StoryMassItems.ToList() : Engine.StoryMasses.ToList());
		StoryMassItems.Clear();
		try
		{
			List<HtStoryMass> list = ModalAnalysisCalculator.vy7NuWTQ0GL(Engine);
			if (list != null && list.Count > 0)
			{
				foreach (HtStoryMass s in list)
				{
					HtStoryMass htStoryMass = source.FirstOrDefault((HtStoryMass p) =>
					{
						if (p.StoryIndex == s.StoryIndex || Math.Abs(p.Elevation - s.Elevation) < 0.1)
						{
							return true;
						}
						return !string.IsNullOrEmpty(p.StoryName) && p.StoryName.Equals(s.StoryName, StringComparison.OrdinalIgnoreCase);
					});
					if (htStoryMass != null)
					{
						s.Fx = htStoryMass.Fx;
						s.Fy = htStoryMass.Fy;
						s.Kze = htStoryMass.Kze;
					}
					if (s.Fx < 0.001 && Engine.FemModel != null)
					{
						FemFrameLoad femFrameLoad2 = Engine.FemModel.Loads.FirstOrDefault((FemFrameLoad l) =>
						{
							if (!l.lNJNSK8uVjR || !(Math.Abs(l.JndNSqJn3ot.Z - s.Elevation) < 0.2))
							{
								return false;
							}
							if (!string.IsNullOrEmpty(SelectedWindCaseX) && l.Case.Equals(SelectedWindCaseX, StringComparison.OrdinalIgnoreCase))
							{
								return true;
							}
							if (!l.Case.EndsWith("X", StringComparison.OrdinalIgnoreCase))
							{
								return false;
							}
							return l.Case.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || l.Case.IndexOf("Gio", StringComparison.OrdinalIgnoreCase) >= 0;
						});
						if (femFrameLoad2 != null)
						{
							s.Fx = Math.Abs(femFrameLoad2.Force.X);
						}
					}
					if (s.Fy < 0.001 && Engine.FemModel != null)
					{
						FemFrameLoad femFrameLoad3 = Engine.FemModel.Loads.FirstOrDefault((FemFrameLoad l) =>
						{
							if (!l.lNJNSK8uVjR || !(Math.Abs(l.JndNSqJn3ot.Z - s.Elevation) < 0.2))
							{
								return false;
							}
							return (!string.IsNullOrEmpty(SelectedWindCaseY) && l.Case.Equals(SelectedWindCaseY, StringComparison.OrdinalIgnoreCase)) || (l.Case.EndsWith("Y", StringComparison.OrdinalIgnoreCase) && (l.Case.IndexOf("Wind", StringComparison.OrdinalIgnoreCase) >= 0 || l.Case.IndexOf("Gio", StringComparison.OrdinalIgnoreCase) >= 0));
						});
						if (femFrameLoad3 != null)
						{
							s.Fy = Math.Abs(femFrameLoad3.Force.Y);
						}
					}
					StoryMassItems.Add(s);
				}
			}
		}
		catch
		{
		}
		if (StoryMassItems.Count == 0)
		{
			foreach (HtLevel M6XG8hPA2VE in Engine.Levels.Where((HtLevel l) => l.StoryIndex >= 1))
			{
				double num = Engine.Levels.FirstOrDefault((HtLevel p) => p.StoryIndex == M6XG8hPA2VE.StoryIndex - 1)?.Elevation ?? 0.0;
				HtStoryMass PpwG8QFht3j = new HtStoryMass
				{
					StoryIndex = M6XG8hPA2VE.StoryIndex,
					StoryName = M6XG8hPA2VE.Name,
					Elevation = M6XG8hPA2VE.Elevation,
					StoryHeight = Math.Max(0.1, M6XG8hPA2VE.Elevation - num)
				};
				HtStoryMass htStoryMass2 = source.FirstOrDefault((HtStoryMass p) => p.StoryIndex == PpwG8QFht3j.StoryIndex || Math.Abs(p.Elevation - PpwG8QFht3j.Elevation) < 0.1);
				if (htStoryMass2 != null)
				{
					PpwG8QFht3j.Fx = htStoryMass2.Fx;
					PpwG8QFht3j.Fy = htStoryMass2.Fy;
					PpwG8QFht3j.Kze = htStoryMass2.Kze;
				}
				StoryMassItems.Add(PpwG8QFht3j);
			}
		}
		Engine.StoryMasses = StoryMassItems.ToList();
		WindTotalFx = Math.Round(StoryMassItems.Sum((HtStoryMass htStoryMass3) => htStoryMass3.Fx), 1);
		WindTotalFy = Math.Round(StoryMassItems.Sum((HtStoryMass htStoryMass3) => htStoryMass3.Fy), 1);
		if (!(WindTotalFx <= 0.0) || WindTotalFy > 0.0)
		{
			WindStatusSummary = $"Wind: ΣFx={WindTotalFx:F1} kN, ΣFy={WindTotalFy:F1} kN ({WindZone})";
		}
		OnPropertyChanged("StoryMassItems");
		Beams.Clear();
		foreach (HtBeam beam in Engine.Beams)
		{
			Beams.Add(beam);
		}
		Columns.Clear();
		foreach (HtColumn column in Engine.Columns)
		{
			Columns.Add(column);
		}
		OnPropertyChanged("Beams");
		OnPropertyChanged("Columns");
		if (Engine.CaseResultsCache.Count <= 0)
		{
			LN4NdSqkkwx();
			xuwNYUXLXOl();
			Gg2NpBbOYlk();
			goto IL_07dd;
		}
		HasValidResults = true;
		object obj2;
		if (string.IsNullOrWhiteSpace(A2oclPX9UJK) || (!Engine.RevitCombinations.Any((HtRevitLoadCombination htRevitLoadCombination_1) => htRevitLoadCombination_1.Name.Equals(A2oclPX9UJK, StringComparison.OrdinalIgnoreCase)) && !Engine.RevitLoadCases.Any((HtRevitLoadCase htRevitLoadCase_1) => htRevitLoadCase_1.Name.Equals(A2oclPX9UJK, StringComparison.OrdinalIgnoreCase))))
		{
			if (Engine.CaseResultsCache.ContainsKey("BAO_ULS"))
			{
				obj2 = "BAO_ULS";
			}
			else
			{
				HtRevitLoadCombination? htRevitLoadCombination = DisplayLoadCombos.FirstOrDefault();
				if (htRevitLoadCombination == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = htRevitLoadCombination.Name;
					if (obj2 != null)
					{
						goto IL_09ba;
					}
				}
				obj2 = "UCOMBO1";
			}
			goto IL_09ba;
		}
		goto IL_09c0;
		IL_09c0:
		try
		{
			HtFemAnalysisRunner.tpmN8YRlftp(Engine, A2oclPX9UJK);
		}
		catch
		{
		}
		OnPropertyChanged("ActiveCase");
		OnPropertyChanged("HasValidResults");
		LN4NdSqkkwx();
		xuwNYUXLXOl();
		Gg2NpBbOYlk();
		goto IL_07dd;
		IL_07dd:
		AccuracySummary = $"{Enumerable.Count(Engine.Beams, (HtBeam b) => !b.IsNullSection)} dầm | {Engine.Columns.Count} cột | {Engine.ShellMesh.Count} phần tử sàn | Sẵn sàng";
		StatusMessage = $"Đã nạp mô hình: {Engine.Levels.Count} tầng, {Engine.Columns.Count} cột, {Engine.Beams.Count} dầm, {Engine.RevitCombinations.Count} tổ hợp.";
		OnPropertyChanged("AccuracySummary");
		OnPropertyChanged("StatusMessage");
		OnPropertyChanged("PlanWindowTitle");
		OnPropertyChanged("ThreeDWindowTitle");
		LPHNp4Sdfqc();
		d4Scxflm2iF?.Invoke();
		DCkcHtDjxdb?.Invoke();
		return;
		IL_09ba:
		A2oclPX9UJK = (string)obj2;
		goto IL_09c0;
	}

	private void mmENprhg8rh(string string_104, string string_105)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("================================================================================");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
			handler.AppendLiteral("[HT-ANALYSIS IMPORT ERROR LOG] THOI GIAN: ");
			handler.AppendFormatted(DateTime.Now, "yyyy-MM-dd HH:mm:ss");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
			handler.AppendLiteral("[FILE REVIT]: ");
			handler.AppendFormatted(string_105);
			stringBuilder4.AppendLine(ref handler);
			stringBuilder.AppendLine("================================================================================");
			stringBuilder.AppendLine("CHI TIET CAC LOI THU THAP DUOC TU MO HINH REVIT:");
			stringBuilder.AppendLine(string_104);
			stringBuilder.AppendLine("================================================================================");
			string logFilePath = LogFilePath;
			try
			{
				File.WriteAllText(logFilePath, stringBuilder.ToString(), Encoding.UTF8);
			}
			catch
			{
				string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Logs");
				Directory.CreateDirectory(text);
				logFilePath = Path.Combine(text, "revit_import_error.log");
				File.WriteAllText(logFilePath, stringBuilder.ToString(), Encoding.UTF8);
			}
		}
		catch (Exception)
		{
		}
	}

	private void F6TNpXbH95a()
	{
		switch (vNTcjQnOxPq)
		{
		default:
			ToolPrompt = "Ready";
			break;
		case "reshape":
			ToolPrompt = "Reshape Object — Drag node handles to modify geometry";
			break;
		case "load":
		case "loadShell":
		case "loadFrame":
			ToolPrompt = (IsLoadFrameMode ? $"Assign Frame Load (q = {FrameLoadUniformQ:F1} kN/m) — Select beams to apply" : $"Assign Shell Area Load (p = {ShellLoadPressureP:F1} kN/m²) — Select slabs to apply");
			break;
		case "support":
			ToolPrompt = "Assign Joint Supports — Select base nodes to apply";
			break;
		case "drawWall":
			ToolPrompt = "Draw Wall [" + WallThickness + "] — Click 2 points along wall baseline";
			break;
		case "mesh":
			ToolPrompt = "Shell Auto Mesh — Click 'Apply' to re-mesh structural panels";
			break;
		case "drawSlab":
		case "slab":
		case "quickSlab":
		{
			HTAnalysisViewModel hTAnalysisViewModel = this;
			string toolPrompt;
			if (IsSlab2CornerRectMode)
			{
				toolPrompt = "Draw Slab Rect [" + SelectedSlabThickness + "mm] — Pick 2 diagonal corners";
			}
			else if (IsSlabQuickBayMode)
			{
				toolPrompt = "Quick Slab [" + SelectedSlabThickness + "mm] — Click inside closed grid bay";
			}
			else if (IsSlabArcMode)
			{
				toolPrompt = $"Draw Arc Slab [{SelectedSlabThickness}mm] — Click 3 points: Start, End, Mid ({ArcSlabSegments} segs)";
			}
			else
			{
				toolPrompt = (IsSlabCircleMode ? ("Draw Circle Slab [" + SelectedSlabThickness + "mm] — Click center then radius edge") : ("Draw Slab Polygon [" + SelectedSlabThickness + "mm] — Click corners (Enter to close)"));
			}
			hTAnalysisViewModel.ToolPrompt = toolPrompt;
			break;
		}
		case "drawBeam":
		case "beam":
		case "quickBeam":
		{
			HTAnalysisViewModel hTAnalysisViewModel2 = this;
			string toolPrompt2;
			if (IsBeamSweepGridsMode)
			{
				toolPrompt2 = "Sweep Grid Beams [" + CurrentBeamSectionDisplay + "] — Drag marquee box across grid lines/bays";
			}
			else if (IsBeamQuickBayMode)
			{
				toolPrompt2 = "Quick Beam [" + CurrentBeamSectionDisplay + "] — Click along grid line or column pair";
			}
			else
			{
				toolPrompt2 = ((!IsBeamArcMode) ? ("Draw Beam [" + CurrentBeamSectionDisplay + "] — Click 2 points") : $"Draw Arc Beam [{CurrentBeamSectionDisplay}] — Click 3 points: Start, End, Mid/Radius ({ArcBeamSegments} segs)");
			}
			hTAnalysisViewModel2.ToolPrompt = toolPrompt2;
			break;
		}
		case "select":
			ToolPrompt = "Select Object (Drag box to window/crossing select)";
			break;
		case "release":
			ToolPrompt = "Assign End Releases — Select beam members to apply hinges";
			break;
		case "quickColumn":
		case "column":
			ToolPrompt = (IsColumnSweepGridsMode ? ("Sweep Grid Columns [" + CurrentColumnSectionDisplay + "] — Drag marquee box across grid intersections") : ("Place Column [" + CurrentColumnSectionDisplay + "] — Click grid intersection or node"));
			break;
		case "drawStrip":
			ToolPrompt = "Draw Design Strip — Drag start to end point across slab";
			break;
		case "drawOpening":
			ToolPrompt = $"Draw Opening [{OpeningWidth:0}x{OpeningLength:0}mm] — Click corner point";
			break;
		}
	}

	public void k4oNp0aiXg5()
	{
		try
		{
			Clipboard.SetText(McpWebSocketServer.evSLKb9OLag(McpWebSocketServer.Instance.RunningPort));
			StatusMessage = "Da copy AI Prompt mau (MCP FEM) vao Clipboard! Co the dan vao Cursor, Claude hoac ChatGPT.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Khong the copy vao Clipboard: " + ex.Message;
		}
	}

	private void mTbNp2tpDPX()
	{
		if (Engine.FemModel != null)
		{
			Engine.FemModel.QBWNWRMVfiI.Clear();
			foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
			{
				if (revitLoadCase.IsSelfWeight)
				{
					Engine.FemModel.QBWNWRMVfiI[revitLoadCase.Name] = 1.0;
				}
			}
		}
		if (HasValidResults)
		{
			RunAnalysis();
		}
		else
		{
			StatusMessage = "Đã cập nhật trường hợp tải trọng bản thân (SW). Bấm 'Chạy Phân Tích' để giải FEM.";
		}
	}

	public void PfTNpfw5E8T()
	{
		ImportErrorDetails = "";
		Handler.Request = HtAnalysisRequestId.ExtractFromRevit;
		ExtEvent.Raise();
	}

	public void CQkNpI2vGGu()
	{
		if (UIDoc == null || UIDoc.Document == null)
		{
			mgKNpSysMoJ();
			return;
		}
		Handler.Request = HtAnalysisRequestId.SaveSessionToRevit;
		ExtEvent.Raise();
	}

	public void Y66Npy8m57G(UIDocument uidocument_1)
	{
		if (uidocument_1?.Document == null)
		{
			StatusMessage = "Không tìm thấy tài liệu Revit để lưu phiên làm việc.";
			return;
		}
		try
		{
			Document document = uidocument_1.Document;
			HtFemSessionData htFemSessionData = FemSessionSerializer.Uu3NKVHFaQX(this);
			string object_ = FemSessionSerializer.awnNKstcxxa(htFemSessionData);
			using (Transaction transaction = new Transaction(document, "HT-Analysis Luu Phien Lam Viec"))
			{
				transaction.Start();
				HtStorageService.VQOvob3h43M3bPjUrqNN.FgC3hAUoeTc(document, ProjectTitle, object_);
				transaction.Commit();
			}
			StatusMessage = $"Đã lưu phiên làm việc vào tài liệu Revit thành công ({htFemSessionData.Foundation.StripFootings.Count} dải móng băng, {htFemSessionData.Geometry.Columns.Count} cột, {htFemSessionData.Geometry.Beams.Count} dầm).";
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi khi lưu phiên vào Revit: " + ex.Message;
		}
	}

	public void mgKNpSysMoJ()
	{
		try
		{
			string value = (ProjectTitle ?? "HT_Fem_Model").Replace('<', '_').Replace('>', '_').Replace(':', '_')
				.Replace('/', '_')
				.Replace('\\', '_');
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Xuất phiên làm việc STRUCTURAL 3D FEM",
				Filter = "HT-Structural FEM Project (*.htfem)|*.htfem|JSON Legacy File (*.json)|*.json",
				FileName = $"{value}_Session_{DateTime.Now:yyyyMMdd_HHmm}.htfem",
				DefaultExt = ".htfem"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				if (Path.GetExtension(saveFileDialog.FileName).ToLowerInvariant() == ".json")
				{
					FemSessionSerializer.KsTNKUgtOdF(FemSessionSerializer.Uu3NKVHFaQX(this), saveFileDialog.FileName);
					StatusMessage = "Đã xuất phiên làm việc ra tệp JSON: " + Path.GetFileName(saveFileDialog.FileName);
					return;
				}
				FemSqliteRepository.XYDNK9lZhpI(saveFileDialog.FileName, this);
				int value2 = Engine.CaseResultsCache?.Count ?? 0;
				StatusMessage = $"Đã lưu dự án CSDL ETABS-Style (*.htfem): {Path.GetFileName(saveFileDialog.FileName)} (Bao gồm {value2} bộ nội lực FEM & toàn bộ cốt thép, móng).";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi khi xuất tệp phiên làm việc: " + ex.Message;
		}
	}

	public void SagNpWSAVI1()
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = "Nạp phiên làm việc STRUCTURAL 3D FEM",
				Filter = "HT-Structural FEM Project (*.htfem)|*.htfem|JSON File (*.json)|*.json|All Files (*.*)|*.*",
				DefaultExt = ".htfem"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			bool flag = false;
			if (!FemSqliteRepository.OlmNKlElMkq(openFileDialog.FileName))
			{
				HtFemSessionData htFemSessionData = FemSessionSerializer.Dv9NKLYPj86(openFileDialog.FileName);
				if (htFemSessionData != null)
				{
					FemSessionSerializer.F3XNKn9rNMN(this, htFemSessionData);
					flag = true;
					StatusMessage = $"Đã nạp phiên làm việc từ tệp JSON: {Path.GetFileName(openFileDialog.FileName)} ({htFemSessionData.Foundation.StripFootings.Count} dải móng băng).";
				}
			}
			else if (flag = FemSqliteRepository.mqeNKb2xCI5(openFileDialog.FileName, this))
			{
				int value = Engine.CaseResultsCache?.Count ?? 0;
				StatusMessage = $"Đã nạp CSDL dự án ETABS-Style (*.htfem): {Path.GetFileName(openFileDialog.FileName)} ({Engine.Levels.Count} tầng, {Engine.Columns.Count} cột, {Engine.Beams.Count} dầm, {value} bộ nội lực sẵn sàng).";
			}
			if (!flag)
			{
				StatusMessage = "Tệp không chứa dữ liệu phiên làm việc hợp lệ.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi khi nạp tệp phiên làm việc: " + ex.Message;
		}
	}

	public void UGMNp8hNakb(int int_17)
	{
		Handler.SelectedRevitId = int_17;
		Handler.Request = HtAnalysisRequestId.SelectElement;
		ExtEvent.Raise();
	}

	public void pgaNp5nXTTv()
	{
		if (UIDoc == null)
		{
			StatusMessage = "Không tìm thấy kết nối tài liệu Revit đang mở.";
			return;
		}
		Handler.Request = HtAnalysisRequestId.ScanRevitBeamSpans;
		ExtEvent.Raise();
	}

	public void nK1NpuwJXTB(UIDocument uidocument_1)
	{
		_003C_003Ec__DisplayClass2564_0 CS_0024_003C_003E8__locals15 = new _003C_003Ec__DisplayClass2564_0();
		CS_0024_003C_003E8__locals15.gNDG8r39Wqd = this;
		if (uidocument_1 != null && uidocument_1.Document != null)
		{
			try
			{
				List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW> list = RevitDesignDataPusher.pSIN7cNkHFE(uidocument_1.Document, Engine, xEScxSYyluw);
				MappedRevitChains.Clear();
				MappedRevitChains.AddRange(list);
				CS_0024_003C_003E8__locals15.KU4G8XCvbyo = RevitDesignDataPusher.dVfN7R7wLeh(list, Engine);
				Application current = Application.Current;
				object obj;
				if (current != null)
				{
					obj = ((DispatcherObject)current).Dispatcher;
					if (obj != null)
					{
						goto IL_007f;
					}
				}
				else
				{
					obj = null;
				}
				obj = Dispatcher.CurrentDispatcher;
				goto IL_007f;
				IL_007f:
				Dispatcher val = (Dispatcher)obj;
				if (!val.CheckAccess())
				{
					val.Invoke((Action)(() =>
					{
						CS_0024_003C_003E8__locals15.gNDG8r39Wqd.BeamChainMappingGroups.Clear();
						CS_0024_003C_003E8__locals15.gNDG8r39Wqd.BeamSpanMappingResults.Clear();
						foreach (BeamChainMatchRow item in CS_0024_003C_003E8__locals15.KU4G8XCvbyo)
						{
							CS_0024_003C_003E8__locals15.gNDG8r39Wqd.BeamChainMappingGroups.Add(item);
							foreach (BeamSpanMatchRow span in item.Spans)
							{
								CS_0024_003C_003E8__locals15.gNDG8r39Wqd.BeamSpanMappingResults.Add(span);
							}
						}
						if (CS_0024_003C_003E8__locals15.gNDG8r39Wqd.BeamChainMappingGroups.Count > 0)
						{
							CS_0024_003C_003E8__locals15.gNDG8r39Wqd.SelectedBeamChainMappingGroup = CS_0024_003C_003E8__locals15.gNDG8r39Wqd.BeamChainMappingGroups[0];
						}
						ICollectionView? o6bcicLNiOy = CS_0024_003C_003E8__locals15.gNDG8r39Wqd.O6bcicLNiOy;
						if (o6bcicLNiOy != null)
						{
							o6bcicLNiOy.Refresh();
						}
						CS_0024_003C_003E8__locals15.gNDG8r39Wqd.OnPropertyChanged("BeamChainMappingGroups");
						CS_0024_003C_003E8__locals15.gNDG8r39Wqd.OnPropertyChanged("BeamSpanMappingResults");
						CS_0024_003C_003E8__locals15.gNDG8r39Wqd.OnPropertyChanged("BeamSpanMappingView");
					}));
				}
				else
				{
					CS_0024_003C_003E8__locals15.S0LG86vVtSN();
				}
				int value = Enumerable.Count(BeamChainMappingGroups, (BeamChainMatchRow g) => g.MatchStatus == "MATCHED");
				StatusMessage = $"Đã quét {list.Count} chuỗi dầm Revit tầng {ActiveStoryTitle}. Khớp: {value}/{list.Count} chuỗi.";
				DCkcHtDjxdb?.Invoke();
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Lỗi quét dầm Revit: " + ex.Message;
				DCkcHtDjxdb?.Invoke();
				return;
			}
		}
		StatusMessage = "Tài liệu Revit không hợp lệ.";
	}

	public void CuFNp1a1V52(UIDocument uidocument_1)
	{
		object obj;
		if (!ModelReader.rrLN4Qq8uRp(uidocument_1, Engine, out var string_))
		{
			ImportErrorDetails = string_;
			if (uidocument_1 != null)
			{
				Document document = uidocument_1.Document;
				if (document != null)
				{
					obj = document.Title;
					if (obj != null)
					{
						goto IL_003d;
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
			obj = "Unknown Document";
			goto IL_003d;
		}
		StatusMessage = string_;
		ImportErrorDetails = "";
		AvailableCombos.Clear();
		if (Engine.RevitCombinations.Count > 0)
		{
			foreach (HtRevitLoadCombination revitCombination in Engine.RevitCombinations)
			{
				AvailableCombos.Add(revitCombination.Name);
			}
			A2oclPX9UJK = AvailableCombos[0];
			OnPropertyChanged("ActiveCase");
		}
		else
		{
			foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
			{
				AvailableCombos.Add(revitLoadCase.Name);
			}
			A2oclPX9UJK = AvailableCombos.FirstOrDefault() ?? "";
			MnUclR3HbuP = "load";
			OnPropertyChanged("ActiveCase");
		}
		DisplayLoadCases.Clear();
		foreach (HtRevitLoadCase revitLoadCase2 in Engine.RevitLoadCases)
		{
			KSKNd52bagH(revitLoadCase2);
			DisplayLoadCases.Add(revitLoadCase2);
		}
		DisplayLoadCombos.Clear();
		foreach (HtRevitLoadCombination revitCombination2 in Engine.RevitCombinations)
		{
			DisplayLoadCombos.Add(revitCombination2);
		}
		CkThwIcNTNH();
		EVANd8nXxqR();
		AvailableStories.Clear();
		foreach (HtLevel item in Engine.Levels.OrderBy((HtLevel l) => l.Elevation))
		{
			AvailableStories.Add(item);
		}
		if (AvailableStories.Count > 0)
		{
			xEScxSYyluw = AvailableStories.FirstOrDefault((HtLevel l) => l.StoryIndex >= 1)?.StoryIndex ?? AvailableStories[0].StoryIndex;
			OnPropertyChanged("ActiveStory");
			OnPropertyChanged("ActiveStoryTitle");
		}
		AvailableGrids.Clear();
		foreach (HtGridLine grid in Engine.Grids)
		{
			AvailableGrids.Add(grid);
		}
		if (AvailableGrids.Count > 0)
		{
			SelectedElevationGrid = AvailableGrids[0];
		}
		YgncUVQCaGd = "fem";
		OnPropertyChanged("DataSource");
		OnPropertyChanged("IsEtabsSource");
		OnPropertyChanged("IsFemSource");
		cM1cUnBUdZ9 = "revit";
		OnPropertyChanged("ModelMode");
		OnPropertyChanged("IsRevitModel");
		OnPropertyChanged("IsBenchmarkModel");
		OnPropertyChanged("CaseType");
		OnPropertyChanged("IsSingleLoadCaseType");
		mlVhwXq74Hw();
		udVNdzdu0FF();
		HasValidResults = false;
		AccuracySummary = "Sẵn sàng phân tích FEM";
		StatusMessage = $"Đã nạp xong mô hình từ Revit ({Engine.Beams.Count} dầm, {Engine.Columns.Count} cột, {Engine.Slabs.Count} sàn). Sẵn sàng phân tích.";
		EyCNtCqNuDr();
		try
		{
			nK1NpuwJXTB(uidocument_1);
		}
		catch
		{
		}
		SelectedTabIndex = 1;
		return;
		IL_003d:
		string string_2 = (string)obj;
		mmENprhg8rh(string_, string_2);
		StatusMessage = "Đọc Revit thất bại (đã ghi log chi tiết vào revit_import_error.log)";
		Engine.FemModel = null;
		HtFemAnalysisRunner.Clear(Engine);
		Engine.Nodes.Clear();
		Engine.Beams.Clear();
		Engine.Columns.Clear();
		Engine.Slabs.Clear();
		Engine.Grids.Clear();
		Engine.Levels.Clear();
		Engine.RevitLoadCases.Clear();
		Engine.RevitCombinations.Clear();
		Beams.Clear();
		Columns.Clear();
		BeamComparisons.Clear();
		ColumnComparisons.Clear();
		AvailableStories.Clear();
		AvailableCombos.Clear();
		DisplayLoadCases.Clear();
		DisplayLoadCombos.Clear();
		A2oclPX9UJK = "";
		OnPropertyChanged("ActiveCase");
		AccuracySummary = "Đọc Revit thất bại — xem file revit_import_error.log";
		OnPropertyChanged("PlanWindowTitle");
		OnPropertyChanged("ThreeDWindowTitle");
		OnPropertyChanged("FemLoadCases");
		OnPropertyChanged("FemMeshSize");
		DCkcHtDjxdb?.Invoke();
	}

	public void bVCNp7TbXP8()
	{
		try
		{
			if (BeamRebarResults == null || BeamRebarResults.Count == 0)
			{
				StatusMessage = "Chua co ket qua thep Dam de xuat thuyet minh.";
				return;
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "HTML Report (*.html)|*.html|All files (*.*)|*.*",
				FileName = $"ThuyetMinhTinhDamTCVN_{DateTime.Now:yyyyMMdd_HHmmss}.html",
				Title = "Xuat thuyet minh tinh toan cot thep Dam (TCVN 5574:2018)"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			List<BeamDesignRow> targetBeams = BeamRebarResults.ToList();
			FoundationHtmlReportExporter.v0JNOaEb9TJ(saveFileDialog.FileName, this, targetBeams);
			StatusMessage = "Da xuat thanh cong thuyet minh Dam ra tep: " + Path.GetFileName(saveFileDialog.FileName);
			try
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = saveFileDialog.FileName,
					UseShellExecute = true
				});
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi xuat thuyet minh dam: " + ex.Message;
		}
	}

	public void Fh4NpO5olM6()
	{
		StoryDisplayItems.Clear();
		List<HtLevel> list = Engine.Levels.OrderBy((HtLevel l) => l.Elevation).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			HtLevel iutG8I6Re12 = list[num];
			double num2 = ((num <= 0) ? 0.0 : list[num - 1].Elevation);
			double height = ((num <= 0) ? 0.0 : Math.Round(iutG8I6Re12.Elevation - num2, 3));
			int columnsCount = Enumerable.Count(Engine.Columns, (HtColumn c) => c.Story == iutG8I6Re12.StoryIndex);
			int beamsCount = Enumerable.Count(Engine.Beams, (HtBeam b) => b.Story == iutG8I6Re12.StoryIndex);
			int slabsCount = Enumerable.Count(Engine.Slabs, (HtSlab s) => s.Story == iutG8I6Re12.StoryIndex);
			StoryDisplayItems.Add(new StorySummary
			{
				StoryIndex = iutG8I6Re12.StoryIndex,
				StoryName = iutG8I6Re12.Name,
				Elevation = iutG8I6Re12.Elevation,
				Height = height,
				ColumnsCount = columnsCount,
				BeamsCount = beamsCount,
				SlabsCount = slabsCount
			});
		}
		OnPropertyChanged("StoryDisplayItems");
	}

	public void kWsNpq5ljZG()
	{
		int sGrG8SZswrD = L1tcxtW7hPZ;
		Available3DStories.Clear();
		Available3DStories.Add(new HtLevel
		{
			StoryIndex = -1,
			Name = "Tất cả các tầng",
			Elevation = 0.0
		});
		foreach (HtLevel availableStory in AvailableStories)
		{
			Available3DStories.Add(availableStory);
		}
		if (!Available3DStories.Any((HtLevel s) => s.StoryIndex == sGrG8SZswrD))
		{
			Selected3DStory = -1;
		}
		else
		{
			Selected3DStory = sGrG8SZswrD;
		}
		OnPropertyChanged("Available3DStories");
		OnPropertyChanged("Selected3DStory");
		OnPropertyChanged("Selected3DStoryTitle");
	}

	public void rM2Npg5rFe9(int int_17)
	{
		if (Available3DStories.Count != 0)
		{
			int num = Available3DStories.IndexOf(Available3DStories.FirstOrDefault((HtLevel htLevel_1) => htLevel_1.StoryIndex == L1tcxtW7hPZ) ?? Available3DStories[0]) + int_17;
			if (num >= 0 && num < Available3DStories.Count)
			{
				Selected3DStory = Available3DStories[num].StoryIndex;
			}
		}
	}

	public System.Windows.Media.Color jOYNpa9OwvG(HtColumn htColumn_1)
	{
		if (htColumn_1 != null)
		{
			switch (SelectedColumnColorMode)
			{
			case ColumnColorMode.Material:
				return ycZNtwqP0xk(htColumn_1.SectionItem?.MaterialName);
			case ColumnColorMode.FS:
				if (htColumn_1.IsDesigned)
				{
					return XsuNF84p7Fs(htColumn_1.SafetyFactor);
				}
				return System.Windows.Media.Color.FromRgb(148, 163, 184);
			case ColumnColorMode.Group:
				return iPeNFyJx2QA(htColumn_1.GroupName ?? htColumn_1.Name);
			case ColumnColorMode.Section:
				return H3TNthlyyFj(htColumn_1.SectionItem);
			default:
				return System.Windows.Media.Color.FromRgb(251, 146, 60);
			}
		}
		return System.Windows.Media.Color.FromRgb(148, 163, 184);
	}

	public System.Windows.Media.Color PnLNpKFbkR2(HtBeam htBeam_0)
	{
		if (htBeam_0 == null)
		{
			return System.Windows.Media.Color.FromRgb(251, 146, 60);
		}
		switch (SelectedColumnColorMode)
		{
		case ColumnColorMode.Material:
			if (htBeam_0.IsNullSection)
			{
				return System.Windows.Media.Color.FromRgb(148, 163, 184);
			}
			return ycZNtwqP0xk(htBeam_0.SectionItem?.MaterialName);
		case ColumnColorMode.Section:
			if (!htBeam_0.IsNullSection)
			{
				return H3TNthlyyFj(htBeam_0.SectionItem);
			}
			return System.Windows.Media.Color.FromRgb(148, 163, 184);
		case ColumnColorMode.Group:
			return iPeNFyJx2QA(htBeam_0.GroupName ?? htBeam_0.Name);
		default:
			return System.Windows.Media.Color.FromRgb(251, 146, 60);
		}
	}

	private List<HtShellQuad> hdpNpELqZsZ(HtSlab htSlab_1)
	{
		if (Engine.ShellMesh == null || Engine.ShellMesh.Count == 0)
		{
			return new List<HtShellQuad>();
		}
		return Engine.ShellMesh.Where((HtShellQuad q) =>
		{
			if (q.Story != htSlab_1.Story)
			{
				return false;
			}
			if (q.Bay == htSlab_1.Bay && htSlab_1.Bay >= 0)
			{
				return true;
			}
			return q.Cx >= Math.Min(htSlab_1.X1, htSlab_1.X2) - 0.15 && q.Cx <= Math.Max(htSlab_1.X1, htSlab_1.X2) + 0.15 && !(q.Cy < Math.Min(htSlab_1.Y1, htSlab_1.Y2) - 0.15) && q.Cy <= Math.Max(htSlab_1.Y1, htSlab_1.Y2) + 0.15;
		}).ToList();
	}

	public void LPHNp4Sdfqc()
	{
		OnPropertyChanged("SelectedElementTypeDisplay");
		OnPropertyChanged("SelectedElementType");
		OnPropertyChanged("SelectedElementName");
		OnPropertyChanged("SelectedElementHeader");
		OnPropertyChanged("SelectedElementId");
		OnPropertyChanged("SelectedElementRevitId");
		OnPropertyChanged("SelectedElementStory");
		OnPropertyChanged("SelectedElementLength");
		OnPropertyChanged("SelectedElementAngle");
		OnPropertyChanged("SelectedElementSection");
		OnPropertyChanged("SelectedElementAvailableSections");
		OnPropertyChanged("SelectedElementSectionItem");
		OnPropertyChanged("IsElementSelected");
		OnPropertyChanged("IsSelectedElementSingle");
		OnPropertyChanged("IsSelectedElementSlab");
		OnPropertyChanged("IsSelectedElementBeamOrColumn");
		OnPropertyChanged("ApplySectionButtonText");
		OnPropertyChanged("SectionEditCardTitle");
		OnPropertyChanged("SectionDimensionBLabel");
		OnPropertyChanged("SectionDimensionHLabel");
		OnPropertyChanged("SelectedElementRebarCardTitle");
		OnPropertyChanged("SelectedElementAsSuppLabel");
		OnPropertyChanged("SelectedElementAsMidLabel");
		OnPropertyChanged("SelectedElementStirrupLabel");
		OnPropertyChanged("SelectedElementB");
		OnPropertyChanged("SelectedElementH");
		OnPropertyChanged("SelectedElementConcreteGrade");
		OnPropertyChanged("SelectedElementMaterialDisplay");
		OnPropertyChanged("SelectedElementConcreteMaterial");
		OnPropertyChanged("SelectedElementArea");
		OnPropertyChanged("SelectedElementInertia");
		OnPropertyChanged("SelectedElementTorsion");
		OnPropertyChanged("SelectedElementMmid");
		OnPropertyChanged("SelectedElementMsuppMax");
		OnPropertyChanged("SelectedElementVmax");
		OnPropertyChanged("SelectedElementN");
		OnPropertyChanged("SelectedElementAsSupp");
		OnPropertyChanged("SelectedElementAsMid");
		OnPropertyChanged("SelectedElementStirrup");
	}

	public void jKFNpoBPqpK()
	{
		try
		{
			string text = ((!string.IsNullOrWhiteSpace(x4dciDEG4Mm)) ? x4dciDEG4Mm : "Tất cả tầng");
			SortedSet<int> sortedSet = new SortedSet<int>();
			foreach (ColumnDesignRow columnRebarResult in ColumnRebarResults)
			{
				sortedSet.Add(columnRebarResult.Story);
			}
			foreach (BeamDesignRow beamRebarResult in BeamRebarResults)
			{
				sortedSet.Add(beamRebarResult.Story);
			}
			foreach (SlabStripDesignResult slabRebarResult in SlabRebarResults)
			{
				sortedSet.Add(slabRebarResult.Story);
			}
			List<string> list = new List<string> { "Tất cả tầng" };
			foreach (int s in sortedSet)
			{
				HtLevel htLevel = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == s);
				string item = ((!string.IsNullOrEmpty(htLevel?.Name)) ? htLevel.Name : $"Tầng {s}");
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			AvailableFilterStories.Clear();
			foreach (string item2 in list)
			{
				AvailableFilterStories.Add(item2);
			}
			string b = ((!AvailableFilterStories.Contains(text)) ? "Tất cả tầng" : text);
			bool flag = !string.Equals(x4dciDEG4Mm, b, StringComparison.Ordinal);
			x4dciDEG4Mm = b;
			OnPropertyChanged("FilterRebarStory");
			if (flag)
			{
				vR1NY6jf9sT();
			}
		}
		catch
		{
		}
	}

	public void X2KNpkhD3iF()
	{
		SelectedBeams.Clear();
		SelectedColumns.Clear();
		SelectedSlabs.Clear();
		SelectedNodes.Clear();
		yiTcxzOangB = null;
		JS0cmVKROx6 = null;
		CLHcmnJSP6J = null;
		if (FoundationEngine != null)
		{
			FoundationEngine.SelectedPileCap = null;
			FoundationEngine.SelectedPileCaps.Clear();
			FoundationEngine.SelectedTieBeam = null;
			FoundationEngine.SelectedStripFooting = null;
			FoundationEngine.SelectedStripFootings.Clear();
			FoundationEngine.SelectedSingleFooting = null;
		}
		OnPropertyChanged("SelectedBeam");
		OnPropertyChanged("SelectedColumn");
		OnPropertyChanged("SelectedSlab");
		LPHNp4Sdfqc();
		Tn0NpAopxoj();
		DCkcHtDjxdb?.Invoke();
		CommandManager.InvalidateRequerySuggested();
	}

	public void Tn0NpAopxoj()
	{
		try
		{
			OnPropertyChanged("HasAnySelection");
			OnPropertyChanged("InspectorTabColumns");
			OnPropertyChanged("SelectionCountSummary");
			OnPropertyChanged("IsFoundationSingleFootingSectionVisible");
			OnPropertyChanged("IsFoundationSingleFootingSelectedVisible");
			if (HasAnySelection)
			{
				SelectedRightTab = "properties";
				IsRightInspectorOpen = true;
			}
			else if (JZjcxuubXlS == "properties")
			{
				SelectedRightTab = "elements";
			}
			OnPropertyChanged("IsInspectorTabPropertiesActive");
			OnPropertyChanged("IsInspectorTabElementsActive");
			OnPropertyChanged("IsDisplayFooterVisible");
			LPHNp4Sdfqc();
			CommandManager.InvalidateRequerySuggested();
		}
		catch
		{
		}
	}

	private void aETNpFs8DX9(bool bool_110)
	{
		EnableSnapGrid = bool_110;
		EnableSnapEndpoint = bool_110;
		EnableSnapMidpoint = bool_110;
		EnableSnapIntersection = bool_110;
		EnableSnapCenter = bool_110;
		EnableSnapPerpendicular = bool_110;
		EnableSnapNearest = bool_110;
		EnableSnapOrtho = bool_110;
		OnPropertyChanged("EnableSnapGrid");
		OnPropertyChanged("EnableSnapEndpoint");
		OnPropertyChanged("EnableSnapMidpoint");
		OnPropertyChanged("EnableSnapIntersection");
		OnPropertyChanged("EnableSnapCenter");
		OnPropertyChanged("EnableSnapPerpendicular");
		OnPropertyChanged("EnableSnapNearest");
		OnPropertyChanged("EnableSnapOrtho");
	}

	public void HRcNpYRu5AL()
	{
		vNTcjQnOxPq = "select";
		SlpcCT5wHVo = false;
		IhwcC3Vyema = false;
		jArcj2Y43Uf = "2CornerRect";
		M0Zcjr5HGnr = "ClickPoint";
		mUGcjX38TYx = "2Point";
		OnPropertyChanged("ActiveTool");
		OnPropertyChanged("IsSelectActive");
		OnPropertyChanged("IsColumnToolActive");
		OnPropertyChanged("IsBeamToolActive");
		OnPropertyChanged("IsSlabToolActive");
		OnPropertyChanged("IsLoadToolActive");
		OnPropertyChanged("IsSupportActive");
		OnPropertyChanged("IsMeshActive");
		OnPropertyChanged("IsReshapeActive");
		OnPropertyChanged("IsDrawBeamActive");
		OnPropertyChanged("IsQuickBeamActive");
		OnPropertyChanged("IsQuickColumnActive");
		OnPropertyChanged("IsDrawSlabActive");
		OnPropertyChanged("IsQuickSlabActive");
		OnPropertyChanged("IsDrawOpeningActive");
		OnPropertyChanged("IsDrawWallActive");
		OnPropertyChanged("IsDrawStripActive");
		OnPropertyChanged("IsLoadFrameActive");
		OnPropertyChanged("IsLoadShellActive");
		OnPropertyChanged("IsReleaseActive");
		OnPropertyChanged("IsDrawingTieBeam");
		OnPropertyChanged("IsDrawingStripFooting");
		OnPropertyChanged("SlabDrawMode");
		OnPropertyChanged("IsSlabOpeningMode");
		OnPropertyChanged("IsSlab2CornerRectMode");
		OnPropertyChanged("IsSlabPolygonMode");
		OnPropertyChanged("IsSlabCircleMode");
		OnPropertyChanged("IsSlabArcMode");
		if (IsModule9StripFooting || IsModule10SingleFooting)
		{
			IsToolOptionsOpen = true;
		}
		else
		{
			IsToolOptionsOpen = false;
		}
		cCmcxInVGUK?.Invoke();
		F6TNpXbH95a();
		StatusMessage = "Da thoat lenh ve (Select mode)";
		DCkcHtDjxdb?.Invoke();
	}

	public void tlTNpd9FtkS()
	{
		y1dhwPJkOZZ("Xoa phan tu");
		int num = 0;
		if (FoundationEngine != null)
		{
			List<HtStripFootingModel> list;
			if (FoundationEngine.SelectedStripFootings.Count > 0)
			{
				list = FoundationEngine.SelectedStripFootings.ToList();
			}
			else
			{
				list = ((FoundationEngine.SelectedStripFooting != null) ? new List<HtStripFootingModel> { FoundationEngine.SelectedStripFooting } : new List<HtStripFootingModel>());
			}
			if (list.Count > 0)
			{
				foreach (HtStripFootingModel item in list)
				{
					FoundationEngine.StripFootings.Remove(item);
				}
				FoundationEngine.SelectedStripFootings.Clear();
				FoundationEngine.SelectedStripFooting = null;
				FoundationDesignCalculator.UdJNqV9W2Qp(FoundationEngine);
				if (FoundationEngine.IsSolved)
				{
					FoundationDesignCalculator.pEuNqReugwy(FoundationEngine, FoundationEngine.MeshElementSize);
				}
				num += list.Count;
				StatusMessage = $"Da xoa {list.Count} dam mong bang.";
			}
			List<HtPileCapModel> list2;
			if (FoundationEngine.SelectedPileCaps.Count > 0)
			{
				list2 = FoundationEngine.SelectedPileCaps.ToList();
			}
			else
			{
				list2 = ((FoundationEngine.SelectedPileCap != null) ? new List<HtPileCapModel> { FoundationEngine.SelectedPileCap } : new List<HtPileCapModel>());
			}
			if (list2.Count <= 0)
			{
				if (FoundationEngine.SelectedTieBeam != null)
				{
					HtTieBeamModel selectedTieBeam = FoundationEngine.SelectedTieBeam;
					FoundationEngine.TieBeams.Remove(selectedTieBeam);
					FoundationEngine.SelectedTieBeam = null;
					num++;
					StatusMessage = "Da xoa dam giang mong " + selectedTieBeam.Name + ".";
				}
				else if (FoundationEngine.SelectedSingleFooting != null)
				{
					IsolatedFootingDesignRow selectedSingleFooting = FoundationEngine.SelectedSingleFooting;
					FoundationEngine.SingleFootings.Remove(selectedSingleFooting);
					FoundationEngine.SelectedSingleFooting = null;
					num++;
					StatusMessage = "Da xoa mong don " + selectedSingleFooting.Name + ".";
				}
			}
			else
			{
				foreach (HtPileCapModel jGoG846D1Wc in list2)
				{
					FoundationEngine.PileCaps.Remove(jGoG846D1Wc);
					foreach (HtPileModel item2 in jGoG846D1Wc.Piles.ToList())
					{
						FoundationEngine.AllPiles.Remove(item2);
					}
					foreach (HtTieBeamModel item3 in FoundationEngine.TieBeams.Where((HtTieBeamModel tb) => tb.StartCapId == jGoG846D1Wc.Id || tb.EndCapId == jGoG846D1Wc.Id).ToList())
					{
						FoundationEngine.TieBeams.Remove(item3);
					}
				}
				FoundationEngine.znoNvDXXobd();
				num += list2.Count;
				StatusMessage = $"Da xoa {list2.Count} dai mong.";
			}
			if (num > 0)
			{
				OnPropertyChanged("HasAnySelection");
				OnPropertyChanged("SelectionCountSummary");
				LPHNp4Sdfqc();
				DCkcHtDjxdb?.Invoke();
				CommandManager.InvalidateRequerySuggested();
				return;
			}
		}
		if (SelectedBeams.Count > 0 || SelectedColumns.Count > 0 || SelectedSlabs.Count > 0 || SelectedNodes.Count > 0)
		{
			foreach (HtBeam b in SelectedBeams.ToList())
			{
				Engine.Beams.Remove(b);
				if (Engine.FemModel != null)
				{
					Engine.FemModel.Members.RemoveAll((FemMember m) => m.Beam == b);
				}
				num++;
			}
			SelectedBeams.Clear();
			foreach (HtColumn c in SelectedColumns.ToList())
			{
				Engine.Columns.Remove(c);
				if (Engine.FemModel != null)
				{
					Engine.FemModel.Members.RemoveAll((FemMember m) => m.Column == c);
				}
				num++;
			}
			SelectedColumns.Clear();
			foreach (HtSlab s in SelectedSlabs.ToList())
			{
				Engine.Slabs.Remove(s);
				if (Engine.FemModel != null)
				{
					Engine.FemModel.Panels.RemoveAll((FemPanel p) => p.Id == s.Id);
				}
				num++;
			}
			SelectedSlabs.Clear();
			SelectedNodes.Clear();
			yiTcxzOangB = null;
			JS0cmVKROx6 = null;
			CLHcmnJSP6J = null;
			StatusMessage = $"Da xoa {num} phan tu da chon.";
		}
		else if (yiTcxzOangB != null)
		{
			string name = yiTcxzOangB.Name;
			Engine.Beams.Remove(yiTcxzOangB);
			if (Engine.FemModel != null)
			{
				Engine.FemModel.Members.RemoveAll((FemMember femMember_0) => femMember_0.Beam == yiTcxzOangB);
			}
			SelectedBeam = null;
			StatusMessage = "Da xoa Dam " + name;
		}
		else if (JS0cmVKROx6 != null)
		{
			string name2 = JS0cmVKROx6.Name;
			Engine.Columns.Remove(JS0cmVKROx6);
			if (Engine.FemModel != null)
			{
				Engine.FemModel.Members.RemoveAll((FemMember femMember_0) => femMember_0.Column == JS0cmVKROx6);
			}
			SelectedColumn = null;
			StatusMessage = "Da xoa Cot " + name2;
		}
		else if (CLHcmnJSP6J != null)
		{
			string name3 = CLHcmnJSP6J.Name;
			Engine.Slabs.Remove(CLHcmnJSP6J);
			if (Engine.FemModel != null)
			{
				Engine.FemModel.Panels.RemoveAll((FemPanel femPanel_0) => femPanel_0.Id == CLHcmnJSP6J.Id);
			}
			SelectedSlab = null;
			StatusMessage = "Da xoa San / Lo mo " + name3;
		}
		OnPropertyChanged("SelectedBeam");
		OnPropertyChanged("SelectedColumn");
		OnPropertyChanged("SelectedSlab");
		OnPropertyChanged("HasAnySelection");
		OnPropertyChanged("SelectionCountSummary");
		LPHNp4Sdfqc();
		LN4NdSqkkwx();
		DCkcHtDjxdb?.Invoke();
		CommandManager.InvalidateRequerySuggested();
	}

	public void GALNpp7VV7V(int int_17)
	{
		if (AvailableStories.Count != 0)
		{
			int num = AvailableStories.IndexOf(AvailableStories.FirstOrDefault((HtLevel htLevel_1) => htLevel_1.StoryIndex == xEScxSYyluw) ?? AvailableStories[0]) + int_17;
			if (num >= 0 && num < AvailableStories.Count)
			{
				ActiveStory = AvailableStories[num].StoryIndex;
			}
		}
	}

	public void jsxNptdmIPt(double double_48 = 3.42)
	{
		try
		{
			int num = ((Engine.Levels.Count <= 0) ? 1 : (Engine.Levels.Max((HtLevel l) => l.StoryIndex) + 1));
			double num2 = ((Engine.Levels.Count <= 0) ? 0.0 : Engine.Levels.Max((HtLevel l) => l.Elevation));
			if (Engine.Levels.Count >= 2)
			{
				List<HtLevel> list = Engine.Levels.OrderBy((HtLevel l) => l.Elevation).ToList();
				double num3 = list[list.Count - 1].Elevation - list[list.Count - 2].Elevation;
				if (num3 > 0.5 && num3 < 20.0)
				{
					double_48 = Math.Round(num3, 3);
				}
			}
			double num4 = Math.Round(num2 + double_48, 3);
			HtLevel htLevel = Engine.Levels.OrderBy((HtLevel l) => l.StoryIndex).LastOrDefault();
			string name = "F" + ((num + 1 >= 10) ? $"{num + 1}" : $"0{num + 1}");
			if (htLevel != null)
			{
				Match match = Regex.Match(htLevel.Name, "^(.*?)(\\d+)$");
				if (match.Success)
				{
					string value = match.Groups[1].Value;
					int num5 = int.Parse(match.Groups[2].Value) + 1;
					int length = match.Groups[2].Value.Length;
					name = value + num5.ToString().PadLeft(length, '0');
				}
			}
			HtLevel htLevel2 = new HtLevel
			{
				Id = num,
				StoryIndex = num,
				Name = name,
				Elevation = num4
			};
			Engine.Levels.Add(htLevel2);
			AvailableStories.Add(htLevel2);
			kWsNpq5ljZG();
			ActiveStory = num;
			StatusMessage = $"Da them Tang {htLevel2.Name} (Cao do Z = +{num4:F2}m, chieu cao h = {double_48:F2}m).";
			OnPropertyChanged("AvailableStories");
			OnPropertyChanged("Available3DStories");
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi them tang: " + ex.Message;
		}
	}

	public void NGeNpzv3wmO(int int_17)
	{
		if (AvailableGrids.Count != 0)
		{
			int num = ((JyccmL3UGFG != null) ? AvailableGrids.IndexOf(JyccmL3UGFG) : 0);
			if (num < 0)
			{
				num = 0;
			}
			int num2 = num + int_17;
			if (num2 >= 0 && num2 < AvailableGrids.Count)
			{
				SelectedElevationGrid = AvailableGrids[num2];
			}
		}
	}

	private bool vqNNtVpIF3h(HtBeam htBeam_0)
	{
		double x = (htBeam_0.N2?.X ?? 0.0) - (htBeam_0.N1?.X ?? 0.0);
		double num = Math.Atan2((htBeam_0.N2?.Y ?? 0.0) - (htBeam_0.N1?.Y ?? 0.0), x) * 180.0 / Math.PI;
		if (!(num >= 0.0))
		{
			num += 180.0;
		}
		if (!(num < 180.0))
		{
			num -= 180.0;
		}
		if (!(num > 45.0))
		{
			return true;
		}
		return num >= 135.0;
	}

	private static bool YR9NtnUIQu6(HtBeam? htBeam_0)
	{
		if (htBeam_0 == null)
		{
			return true;
		}
		if (htBeam_0.Story <= 0 || htBeam_0.Id >= 5000)
		{
			return true;
		}
		if (string.IsNullOrEmpty(htBeam_0.BeamType) || (htBeam_0.BeamType.IndexOf("MONG", StringComparison.OrdinalIgnoreCase) < 0 && htBeam_0.BeamType.IndexOf("MÓNG", StringComparison.OrdinalIgnoreCase) < 0))
		{
			return false;
		}
		return true;
	}

	private bool jfDNts9Tx5Z(double double_48, double double_49, double double_50, int int_17, double double_51, double double_52, double double_53)
	{
		if (double_53 <= 0.85)
		{
			if (Engine?.Columns != null)
			{
				foreach (HtColumn column in Engine.Columns)
				{
					if (column == null)
					{
						continue;
					}
					if (column.NBot != null || column.NTop != null)
					{
						double num = ((column.NBot != null && column.NTop != null) ? Math.Min(column.NBot.Z, column.NTop.Z) : (column.NBot?.Z ?? column.NTop?.Z ?? double_50));
						double num2 = ((column.NBot != null && column.NTop != null) ? Math.Max(column.NBot.Z, column.NTop.Z) : (num + Math.Max(column.L, 1.0)));
						if (double_50 < num - 0.25 || double_50 > num2 + 0.25)
						{
							continue;
						}
					}
					else if (column.Story != int_17 && column.Story != int_17 + 1)
					{
						continue;
					}
					double num3 = ((column.NBot != null && column.NTop != null) ? ((column.NBot.X + column.NTop.X) * 0.5) : (column.NTop?.X ?? column.NBot?.X ?? 0.0));
					double num4 = ((column.NBot != null && column.NTop != null) ? ((column.NBot.Y + column.NTop.Y) * 0.5) : (column.NTop?.Y ?? column.NBot?.Y ?? 0.0));
					double num5 = column.RotationDeg * Math.PI / 180.0;
					double num6 = Math.Cos(num5);
					double num7 = Math.Sin(num5);
					double num8 = column.Width * Math.Abs(double_51 * num6 + double_52 * num7) + column.Height * Math.Abs(double_51 * (0.0 - num7) + double_52 * num6);
					double num9 = column.Width * Math.Abs((0.0 - double_52) * num6 + double_51 * num7) + column.Height * Math.Abs((0.0 - double_52) * (0.0 - num7) + double_51 * num6);
					double num10 = double_48 - num3;
					double num11 = double_49 - num4;
					double num12 = Math.Abs(num10 * double_51 + num11 * double_52);
					double num13 = Math.Abs(num10 * (0.0 - double_52) + num11 * double_51);
					double num14 = Math.Min(0.85, num8 + 0.15);
					if (num12 <= num8 * 0.5 + 0.15 && num13 <= num9 * 0.5 + 0.15 && double_53 <= num14)
					{
						return true;
					}
				}
			}
			if (Engine?.Walls != null)
			{
				foreach (HtWall wall in Engine.Walls)
				{
					if (wall == null)
					{
						continue;
					}
					double num15 = Math.Min(wall.ZBot, wall.ZTop);
					double num16 = Math.Max(wall.ZBot, wall.ZTop);
					if (!(double_50 < num15 - 0.25) && !(double_50 > num16 + 0.25))
					{
						double num17 = wall.X2 - wall.X1;
						double num18 = wall.Y2 - wall.Y1;
						double num19 = num17 * num17 + num18 * num18;
						double num20 = Math.Sqrt(num19);
						double num21 = ((num19 <= 1E-08) ? 0.0 : Math.Max(0.0, Math.Min(1.0, ((double_48 - wall.X1) * num17 + (double_49 - wall.Y1) * num18) / num19)));
						double num22 = wall.X1 + num21 * num17;
						double num23 = wall.Y1 + num21 * num18;
						double num24 = Math.Sqrt((double_48 - num22) * (double_48 - num22) + (double_49 - num23) * (double_49 - num23));
						double num25 = ((num20 <= 1E-06) ? 1.0 : (num17 / num20));
						double num26 = ((num20 <= 1E-06) ? 0.0 : (num18 / num20));
						double num27 = num20 * Math.Abs(double_51 * num25 + double_52 * num26) + wall.Thickness * Math.Abs(double_51 * (0.0 - num26) + double_52 * num25);
						double num28 = Math.Min(0.85, num27 + 0.15);
						if (num24 <= wall.Thickness * 0.5 + 0.18 && !(double_53 > num28))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		return false;
	}

	private void OoXNtHZsxVw(List<HtBeam> list_4, string string_104, bool bool_110)
	{
		_003C_003Ec__DisplayClass3468_0 CS_0024_003C_003E8__locals20 = new _003C_003Ec__DisplayClass3468_0();
		CS_0024_003C_003E8__locals20.zSkG5s0u949 = bool_110;
		CS_0024_003C_003E8__locals20.SoQG5H0effX = this;
		if (list_4 == null || list_4.Count == 0)
		{
			return;
		}
		List<HtBeam> list = list_4.Where((HtBeam b) => b != null && !YR9NtnUIQu6(b) && b.N1 != null && b.N2 != null).ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<HtBeam> list2 = ((!CS_0024_003C_003E8__locals20.zSkG5s0u949) ? list.OrderBy((HtBeam b) =>
		{
			CS_0024_003C_003E8__locals20.JK5G8FGExYK(b, out (double, double) minPt4, out (double, double) _, out (double, double) _);
			return Math.Round(minPt4.Item1, 2);
		}).ThenBy((HtBeam b) =>
		{
			CS_0024_003C_003E8__locals20.JK5G8FGExYK(b, out (double, double) minPt4, out (double, double) _, out (double, double) _);
			return Math.Round(minPt4.Item2, 2);
		}).ToList() : list.OrderBy((HtBeam b) =>
		{
			CS_0024_003C_003E8__locals20.JK5G8FGExYK(b, out (double, double) minPt4, out (double, double) _, out (double, double) _);
			return Math.Round(minPt4.Item2, 2);
		}).ThenBy((HtBeam b) =>
		{
			CS_0024_003C_003E8__locals20.JK5G8FGExYK(b, out (double, double) minPt4, out (double, double) _, out (double, double) _);
			return Math.Round(minPt4.Item1, 2);
		}).ToList());
		int num = 1;
		while (list2.Count > 0)
		{
			HtBeam item = list2[0];
			list2.RemoveAt(0);
			List<HtBeam> list3 = new List<HtBeam> { item };
			bool flag = true;
			while (flag)
			{
				flag = false;
				double num2 = double.MinValue;
				HtBeam htBeam = null;
				(double, double) unitDir;
				(double, double) maxPt2;
				foreach (HtBeam item2 in list3)
				{
					CS_0024_003C_003E8__locals20.JK5G8FGExYK(item2, out unitDir, out (double, double) maxPt, out maxPt2);
					double num3;
					if (CS_0024_003C_003E8__locals20.zSkG5s0u949)
					{
						(num3, _) = maxPt;
					}
					else
					{
						num3 = maxPt.Item2;
					}
					double num4 = num3;
					if (num4 > num2)
					{
						num2 = num4;
						htBeam = item2;
					}
				}
				if (htBeam != null)
				{
					CS_0024_003C_003E8__locals20.JK5G8FGExYK(htBeam, out maxPt2, out (double, double) maxPt3, out (double, double) unitDir2);
					HtBeam htBeam2 = null;
					double num5 = double.MaxValue;
					foreach (HtBeam item3 in list2)
					{
						CS_0024_003C_003E8__locals20.JK5G8FGExYK(item3, out (double, double) minPt, out maxPt2, out (double, double) unitDir3);
						if (CS_0024_003C_003E8__locals20.k3RG8YshexB(htBeam, maxPt3, unitDir2, item3, minPt, unitDir3, extendingRight: true, out var signedGap) && signedGap < num5)
						{
							num5 = signedGap;
							htBeam2 = item3;
						}
					}
					if (htBeam2 != null)
					{
						list3.Add(htBeam2);
						list2.Remove(htBeam2);
						flag = true;
					}
				}
				double num6 = double.MaxValue;
				HtBeam htBeam3 = null;
				foreach (HtBeam item4 in list3)
				{
					CS_0024_003C_003E8__locals20.JK5G8FGExYK(item4, out (double, double) minPt2, out maxPt2, out unitDir);
					double num7;
					if (CS_0024_003C_003E8__locals20.zSkG5s0u949)
					{
						(num7, _) = minPt2;
					}
					else
					{
						num7 = minPt2.Item2;
					}
					double num8 = num7;
					if (num8 < num6)
					{
						num6 = num8;
						htBeam3 = item4;
					}
				}
				if (htBeam3 == null)
				{
					continue;
				}
				CS_0024_003C_003E8__locals20.JK5G8FGExYK(htBeam3, out (double, double) minPt3, out unitDir, out (double, double) unitDir4);
				HtBeam htBeam4 = null;
				double num9 = double.MaxValue;
				foreach (HtBeam item5 in list2)
				{
					CS_0024_003C_003E8__locals20.JK5G8FGExYK(item5, out unitDir, out (double, double) maxPt4, out (double, double) unitDir5);
					if (CS_0024_003C_003E8__locals20.k3RG8YshexB(htBeam3, minPt3, unitDir4, item5, maxPt4, unitDir5, extendingRight: false, out var signedGap2) && signedGap2 < num9)
					{
						num9 = signedGap2;
						htBeam4 = item5;
					}
				}
				if (htBeam4 != null)
				{
					list3.Add(htBeam4);
					list2.Remove(htBeam4);
					flag = true;
				}
			}
			string text = $"{string_104}{num++}";
			List<HtBeam> list4 = ((!CS_0024_003C_003E8__locals20.zSkG5s0u949) ? list3.OrderBy((HtBeam b) =>
			{
				CS_0024_003C_003E8__locals20.JK5G8FGExYK(b, out (double, double) minPt4, out (double, double) _, out (double, double) _);
				return Math.Round(minPt4.Item2, 2);
			}).ToList() : list3.OrderBy((HtBeam b) =>
			{
				CS_0024_003C_003E8__locals20.JK5G8FGExYK(b, out (double, double) minPt4, out (double, double) _, out (double, double) _);
				return Math.Round(minPt4.Item1, 2);
			}).ToList());
			if (list4.Count != 1)
			{
				int num10 = 1;
				foreach (HtBeam item6 in list4)
				{
					if (string.IsNullOrEmpty(item6.OriginalName))
					{
						item6.OriginalName = item6.Name ?? string.Empty;
					}
					item6.GroupName = text;
					item6.Name = $"{text}.{num10++}";
				}
			}
			else
			{
				HtBeam htBeam5 = list4[0];
				if (string.IsNullOrEmpty(htBeam5.OriginalName))
				{
					htBeam5.OriginalName = htBeam5.Name ?? string.Empty;
				}
				htBeam5.GroupName = text;
				htBeam5.Name = text;
			}
		}
	}

	private void CvCNtUtdDNH(List<HtBeam> list_4, string string_104, bool bool_110)
	{
		if (list_4 == null || list_4.Count == 0)
		{
			return;
		}
		List<HtBeam> list = list_4.Where((HtBeam b) => b != null && !YR9NtnUIQu6(b)).ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<HtBeam> list2 = ((!bool_110) ? (from b in list
			orderby Math.Round(Math.Min(b.N1?.X ?? 0.0, b.N2?.X ?? 0.0), 2), Math.Round(Math.Min(b.N1?.Y ?? 0.0, b.N2?.Y ?? 0.0), 2)
			select b).ToList() : (from b in list
			orderby Math.Round(Math.Min(b.N1?.Y ?? 0.0, b.N2?.Y ?? 0.0), 2), Math.Round(Math.Min(b.N1?.X ?? 0.0, b.N2?.X ?? 0.0), 2)
			select b).ToList());
		int num = 1;
		foreach (HtBeam item in list2)
		{
			if (string.IsNullOrEmpty(item.OriginalName))
			{
				item.OriginalName = item.Name ?? string.Empty;
			}
			string name = (item.GroupName = $"{string_104}{num++}");
			item.Name = name;
		}
	}

	public void DXgNtLYZCos()
	{
		try
		{
			if (IsBenchmarkModel || Engine.FemModel == null)
			{
				HtFemAnalysisRunner.AwFN5nfovyq(Engine);
			}
			int num = HtFemAnalysisRunner.oQtN5eTGKyn(Engine);
			IsShowSupports = true;
			QB0NpTy0LT1();
			DCkcHtDjxdb?.Invoke();
			StatusMessage = ((num <= 0) ? "Khong tim thay chan cot nao can gan ngam." : $"Da tu dong gan Ngam cung (Fixed 6 DOF) cho {num} chan cot tang day.");
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi gan ngam chan cot: " + ex.Message;
		}
	}

	public void EyCNtCqNuDr()
	{
		Beams.Ph6NFmIXEFS(Engine.Beams);
		Columns.Ph6NFmIXEFS(Engine.Columns);
		OnPropertyChanged("FemLoadCases");
		OnPropertyChanged("FemMeshSize");
		OnPropertyChanged("PlanWindowTitle");
		OnPropertyChanged("ThreeDWindowTitle");
		LPHNp4Sdfqc();
		OnPropertyChanged("HasValidResults");
		OnPropertyChanged("SolverStateDisplay");
		OnPropertyChanged("MaxSpanM3Display");
		OnPropertyChanged("MaxSupportM3Display");
		LN4NdSqkkwx();
		kWsNpq5ljZG();
		DCkcHtDjxdb?.Invoke();
	}

	public void qsjNtiOL6Pt(BeamSupportNode? beamSupportNode_0)
	{
		if (beamSupportNode_0 != null && !beamSupportNode_0.IsLocked && SelectedBeamChainMappingGroup != null && SelectedBeamChainMappingGroup.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_)
		{
			beamSupportNode_0.Role = ((beamSupportNode_0.Role == "SUPPORT") ? "SECONDARY" : "SUPPORT");
			RevitDesignDataPusher.GnoN7PxG87x(tEVBk5Gb89e7Wet6HiBW_);
			ga8NdldF7ab(SelectedBeamChainMappingGroup);
		}
	}

	public void k1GNteQ14O7(BeamSupportNode? node, string string_104)
	{
		if (node != null && !node.IsLocked && SelectedBeamChainMappingGroup != null && SelectedBeamChainMappingGroup.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_)
		{
			if (string_104 == "DEFAULT")
			{
				node.Role = node.DefaultRole;
			}
			else
			{
				node.Role = string_104;
			}
			RevitDesignDataPusher.GnoN7PxG87x(tEVBk5Gb89e7Wet6HiBW_);
			ga8NdldF7ab(SelectedBeamChainMappingGroup);
			DCkcHtDjxdb?.Invoke();
		}
	}

	public void Cn6NtlGfTts(UIDocument uidocument_1, int int_17)
	{
		if (uidocument_1 != null && int_17 > 0)
		{
			rvwNtM8nnfJ(uidocument_1, new int[1] { int_17 });
		}
	}

	public void rvwNtM8nnfJ(UIDocument uidocument_1, int[] int_17)
	{
		if (uidocument_1 == null || uidocument_1.Document == null)
		{
			StatusMessage = "Không tìm thấy tài liệu Revit đang mở.";
			return;
		}
		UIDoc = uidocument_1;
		Document document = uidocument_1.Document;
		AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(document);
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (int item in int_17.Where((int v) => v > 0).Distinct())
		{
			ElementId elementId = ElementIdCompat.KSInAEUoaV8(item);
			if (document.GetElement(elementId) == null)
			{
				continue;
			}
			hashSet.Add(elementId);
			if (analyticalToPhysicalAssociationManager == null)
			{
				continue;
			}
			ISet<ElementId> associatedElementIds = analyticalToPhysicalAssociationManager.GetAssociatedElementIds(elementId);
			if (associatedElementIds == null)
			{
				continue;
			}
			foreach (ElementId item2 in associatedElementIds)
			{
				if (document.GetElement(item2) != null)
				{
					hashSet.Add(item2);
				}
			}
		}
		if (hashSet.Count != 0)
		{
			try
			{
				List<ElementId> list = hashSet.ToList();
				uidocument_1.Selection.SetElementIds(list);
				try
				{
					uidocument_1.ShowElements(list);
				}
				catch
				{
				}
				StatusMessage = $"Đã chọn {list.Count} đối tượng trong Revit: {string.Join(", ", int_17.Take(8))}{((int_17.Length <= 8) ? "" : "...")}";
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Không chọn được phần tử Revit: " + ex.Message;
				return;
			}
		}
		StatusMessage = "Các ID không còn tồn tại trong tài liệu Revit. Hãy bấm 'Lấy từ Revit' để cập nhật.";
	}

	public void L43Nt9WW3Yx()
	{
		if (zy8cU316Om5 != null)
		{
			zy8cU316Om5.Close();
			zy8cU316Om5 = null;
		}
		IsSpreadsheetDetached = false;
		StatusMessage = "Da gan bang tinh tro lai man hinh chinh.";
	}

	public void rPhNtxTEpMV(object? object_3)
	{
		object obj;
		if (object_3 == null)
		{
			obj = null;
		}
		else
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_000b;
			}
		}
		obj = "default";
		goto IL_000b;
		IL_000b:
		string text = (string)obj;
		double value = 380.0;
		switch (text)
		{
		case "50":
			value = 450.0;
			break;
		case "default":
			value = 380.0;
			break;
		case "280":
		case "compact":
			value = 280.0;
			break;
		case "70":
			value = 620.0;
			break;
		}
		IsBottomDockExpanded = true;
		wFkcmfQmCbP = value;
		xcwcm2dHTVi = new GridLength(value, GridUnitType.Pixel);
		OnPropertyChanged("BottomDrawerRowHeight");
		OnPropertyChanged("BottomDockHeight");
		StatusMessage = $"Da dat chieu cao bang tinh: {value}px.";
	}

	public void gtjNtmOGkb2()
	{
		int oKeG5eDfJ1o = ActiveStory;
		List<HtBeam> list = Engine.Beams.Where((HtBeam htBeam2) => htBeam2.Story == oKeG5eDfJ1o).ToList();
		List<HtColumn> list2 = Engine.Columns.Where((HtColumn c) => c.Story == oKeG5eDfJ1o).ToList();
		List<HtBeam> list3;
		if (SelectedBeams.Count > 0)
		{
			list3 = SelectedBeams.ToList();
		}
		else
		{
			list3 = ((yiTcxzOangB == null) ? new List<HtBeam>() : new List<HtBeam> { yiTcxzOangB });
		}
		if (list3.Count == 0)
		{
			list3 = list.ToList();
		}
		if (list3.Count != 0)
		{
			y1dhwPJkOZZ("Chia dam tai nut giao dam & point");
			int num = 0;
			foreach (HtBeam b in list3)
			{
				if (b.N1 == null || b.N2 == null)
				{
					continue;
				}
				double x = b.N1.X;
				double y = b.N1.Y;
				double x2 = b.N2.X;
				double y2 = b.N2.Y;
				double z = b.N1.Z;
				double num2 = x2 - x;
				double num3 = y2 - y;
				double num4 = num2 * num2 + num3 * num3;
				double num5 = Math.Sqrt(num4);
				if (!(num5 >= 0.2))
				{
					continue;
				}
				List<double> list4 = new List<double>();
				foreach (HtBeam item6 in list)
				{
					if (item6 == b || item6.N1 == null || item6.N2 == null)
					{
						continue;
					}
					double x3 = item6.N1.X;
					double y3 = item6.N1.Y;
					double x4 = item6.N2.X;
					double y4 = item6.N2.Y;
					if (bUZNYVst7PK(x, y, x2, y2, x3, y3, x4, y4, out var double_, out var double_2))
					{
						double num6 = ((double_ - x) * num2 + (double_2 - y) * num3) / num4;
						if (num6 > 0.03 && num6 < 0.97)
						{
							list4.Add(num6);
						}
					}
				}
				foreach (HtColumn item7 in list2)
				{
					double num7 = item7.NBot?.X ?? item7.NTop?.X ?? 0.0;
					double num8 = item7.NBot?.Y ?? item7.NTop?.Y ?? 0.0;
					double num9 = ((num7 - x) * num2 + (num8 - y) * num3) / num4;
					if (num9 > 0.03 && num9 < 0.97)
					{
						double num10 = x + num9 * num2;
						double num11 = y + num9 * num3;
						if (Math.Sqrt((num7 - num10) * (num7 - num10) + (num8 - num11) * (num8 - num11)) < 0.25)
						{
							list4.Add(num9);
						}
					}
				}
				List<HtNode> list5 = Engine.Nodes.Where((HtNode n) => n.Story == oKeG5eDfJ1o && n != b.N1 && n != b.N2).ToList();
				foreach (HtNode item8 in list5)
				{
					double x5 = item8.X;
					double y5 = item8.Y;
					double num12 = ((x5 - x) * num2 + (y5 - y) * num3) / num4;
					if (num12 > 0.03 && num12 < 0.97)
					{
						double num13 = x + num12 * num2;
						double num14 = y + num12 * num3;
						if (Math.Sqrt((x5 - num13) * (x5 - num13) + (y5 - num14) * (y5 - num14)) < 0.2)
						{
							list4.Add(num12);
						}
					}
				}
				list4 = (from t in list4.Distinct()
					orderby t
					select t).ToList();
				List<double> list6 = new List<double>();
				foreach (double item9 in list4)
				{
					if (list6.Count == 0 || (item9 - list6.Last()) * num5 >= 0.15)
					{
						list6.Add(item9);
					}
				}
				if (list6.Count == 0)
				{
					continue;
				}
				List<(double, HtNode)> list7 = new List<(double, HtNode)> { (0.0, b.N1) };
				foreach (double item10 in list6)
				{
					double NRuG5mbvVjx = x + item10 * num2;
					double v8gG5jmwsVX = y + item10 * num3;
					HtNode item = list5.FirstOrDefault((HtNode n) => Math.Sqrt((n.X - NRuG5mbvVjx) * (n.X - NRuG5mbvVjx) + (n.Y - v8gG5jmwsVX) * (n.Y - v8gG5jmwsVX)) < 0.2) ?? TOVNtcsB8dO(NRuG5mbvVjx, v8gG5jmwsVX, z, oKeG5eDfJ1o);
					list7.Add((item10, item));
				}
				list7.Add((1.0, b.N2));
				Engine.Beams.Remove(b);
				if (Engine.FemModel != null)
				{
					Engine.FemModel.Members.RemoveAll((FemMember m) => m.Beam == b);
				}
				for (int num15 = 0; num15 < list7.Count - 1; num15++)
				{
					HtNode item2 = list7[num15].Item2;
					HtNode item3 = list7[num15 + 1].Item2;
					double item4 = list7[num15].Item1;
					double item5 = list7[num15 + 1].Item1;
					double num16 = item4 * num5;
					double num17 = item5 * num5;
					double value = num17 - num16;
					int id = ((Engine.Beams.Count <= 0) ? 1 : (Engine.Beams.Max((HtBeam bm) => bm.Id) + 1));
					HtBeam htBeam = new HtBeam
					{
						Id = id,
						Name = $"{b.Name}_{num15 + 1}",
						Story = b.Story,
						N1 = item2,
						N2 = item3,
						Width = b.Width,
						Height = b.Height,
						L = Math.Round(value, 3),
						E = b.E,
						SectionName = b.SectionName,
						SectionItem = b.SectionItem,
						QWall = b.QWall,
						QSlab = b.QSlab,
						QSelfWeight = b.QSelfWeight,
						BeamType = b.BeamType,
						WindBoundaryGroup = b.WindBoundaryGroup
					};
					foreach (KeyValuePair<string, double> caseLineLoad in b.CaseLineLoads)
					{
						htBeam.CaseLineLoads[caseLineLoad.Key] = caseLineLoad.Value;
					}
					foreach (HtBeamPartialLoad partialLoad in b.PartialLoads)
					{
						double startOffset = partialLoad.StartOffset;
						double val = partialLoad.StartOffset + partialLoad.Length;
						double num18 = Math.Max(startOffset, num16);
						double num19 = Math.Min(val, num17);
						if (num19 - num18 > 0.01)
						{
							htBeam.PartialLoads.Add(new HtBeamPartialLoad
							{
								LoadCase = partialLoad.LoadCase,
								Q = partialLoad.Q,
								StartOffset = Math.Max(0.0, num18 - num16),
								Length = num19 - num18,
								Description = partialLoad.Description
							});
						}
					}
					Engine.Beams.Add(htBeam);
				}
				num++;
			}
			SelectedBeams.Clear();
			lxfhwSHmRO6();
			HasValidResults = false;
			StatusMessage = $"Da chia thanh cong {num} dam tai cac nut giao dam, point va cot.";
			DCkcHtDjxdb?.Invoke();
		}
		else
		{
			StatusMessage = "Khong co dam nao tren tang hien hanh de chia.";
		}
	}

	public void PAlNtjCuU8J()
	{
		List<HtBeam> list;
		if (SelectedBeams.Count > 0)
		{
			list = SelectedBeams.ToList();
		}
		else
		{
			list = ((yiTcxzOangB != null) ? new List<HtBeam> { yiTcxzOangB } : new List<HtBeam>());
		}
		if (list.Count == 0)
		{
			StatusMessage = "Vui long chon it nhat 1 dam de chia theo khoang cach.";
			return;
		}
		y1dhwPJkOZZ("Chia dam theo khoang cach");
		double splitDistanceInput = SplitDistanceInput;
		int num = 0;
		int activeStory = ActiveStory;
		foreach (HtBeam b in list)
		{
			if (b.N1 == null || b.N2 == null)
			{
				continue;
			}
			double l = b.L;
			if (splitDistanceInput <= 0.05 || splitDistanceInput >= l - 0.05)
			{
				continue;
			}
			double num2 = splitDistanceInput / l;
			double x = b.N1.X;
			double y = b.N1.Y;
			double x2 = b.N2.X;
			double y2 = b.N2.Y;
			double z = b.N1.Z;
			double double_ = x + num2 * (x2 - x);
			double double_2 = y + num2 * (y2 - y);
			HtNode htNode = TOVNtcsB8dO(double_, double_2, z, activeStory);
			Engine.Beams.Remove(b);
			if (Engine.FemModel != null)
			{
				Engine.FemModel.Members.RemoveAll((FemMember m) => m.Beam == b);
			}
			int num3 = ((Engine.Beams.Count <= 0) ? 1 : (Engine.Beams.Max((HtBeam bm) => bm.Id) + 1));
			HtBeam htBeam = new HtBeam
			{
				Id = num3,
				Name = b.Name + "_1",
				Story = b.Story,
				N1 = b.N1,
				N2 = htNode,
				Width = b.Width,
				Height = b.Height,
				L = Math.Round(splitDistanceInput, 3),
				E = b.E,
				SectionName = b.SectionName,
				SectionItem = b.SectionItem,
				QWall = b.QWall,
				QSlab = b.QSlab,
				QSelfWeight = b.QSelfWeight,
				BeamType = b.BeamType,
				WindBoundaryGroup = b.WindBoundaryGroup
			};
			int id = num3 + 1;
			HtBeam htBeam2 = new HtBeam
			{
				Id = id,
				Name = b.Name + "_2",
				Story = b.Story,
				N1 = htNode,
				N2 = b.N2,
				Width = b.Width,
				Height = b.Height,
				L = Math.Round(l - splitDistanceInput, 3),
				E = b.E,
				SectionName = b.SectionName,
				SectionItem = b.SectionItem,
				QWall = b.QWall,
				QSlab = b.QSlab,
				QSelfWeight = b.QSelfWeight,
				BeamType = b.BeamType,
				WindBoundaryGroup = b.WindBoundaryGroup
			};
			foreach (KeyValuePair<string, double> caseLineLoad in b.CaseLineLoads)
			{
				htBeam.CaseLineLoads[caseLineLoad.Key] = caseLineLoad.Value;
				htBeam2.CaseLineLoads[caseLineLoad.Key] = caseLineLoad.Value;
			}
			foreach (HtBeamPartialLoad partialLoad in b.PartialLoads)
			{
				double startOffset = partialLoad.StartOffset;
				double val = partialLoad.StartOffset + partialLoad.Length;
				double num4 = Math.Max(startOffset, 0.0);
				double num5 = Math.Min(val, splitDistanceInput);
				if (!(num5 - num4 <= 0.01))
				{
					htBeam.PartialLoads.Add(new HtBeamPartialLoad
					{
						LoadCase = partialLoad.LoadCase,
						Q = partialLoad.Q,
						StartOffset = num4,
						Length = num5 - num4,
						Description = partialLoad.Description
					});
				}
				double num6 = Math.Max(startOffset, splitDistanceInput);
				double num7 = Math.Min(val, l);
				if (num7 - num6 > 0.01)
				{
					htBeam2.PartialLoads.Add(new HtBeamPartialLoad
					{
						LoadCase = partialLoad.LoadCase,
						Q = partialLoad.Q,
						StartOffset = num6 - splitDistanceInput,
						Length = num7 - num6,
						Description = partialLoad.Description
					});
				}
			}
			Engine.Beams.Add(htBeam);
			Engine.Beams.Add(htBeam2);
			num++;
		}
		SelectedBeams.Clear();
		lxfhwSHmRO6();
		HasValidResults = false;
		StatusMessage = $"Da chia thanh cong {num} dam voi khoang cach d={splitDistanceInput:F2}m.";
		DCkcHtDjxdb?.Invoke();
	}

	public void SjmNtNxa8oX()
	{
		List<HtBeam> list = SelectedBeams.ToList();
		if (list.Count >= 2)
		{
			int itUG53MhGYl = list[0].Story;
			if (!list.Any((HtBeam htBeam5) => htBeam5.Story != itUG53MhGYl))
			{
				HtBeam htBeam = list[0];
				if (htBeam.N1 == null || htBeam.N2 == null)
				{
					return;
				}
				double PMNG5ZdcNmf = htBeam.N2.X - htBeam.N1.X;
				double rXQG5P2wNFa = htBeam.N2.Y - htBeam.N1.Y;
				double num = Math.Sqrt(PMNG5ZdcNmf * PMNG5ZdcNmf + rXQG5P2wNFa * rXQG5P2wNFa);
				if (num < 0.0001)
				{
					return;
				}
				PMNG5ZdcNmf /= num;
				rXQG5P2wNFa /= num;
				foreach (HtBeam item in list.Skip(1))
				{
					if (item.N1 == null || item.N2 == null)
					{
						continue;
					}
					double num2 = item.N2.X - item.N1.X;
					double num3 = item.N2.Y - item.N1.Y;
					double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
					if (!(num4 < 0.0001))
					{
						num2 /= num4;
						num3 /= num4;
						if (!(Math.Abs(PMNG5ZdcNmf * num2 + rXQG5P2wNFa * num3) >= 0.98))
						{
							StatusMessage = "Cac dam duoc chon khong thang hang (khong cung phuong truc).";
							return;
						}
					}
				}
				y1dhwPJkOZZ("Gop cac doan dam lien tuc");
				List<HtBeam> list2 = list.OrderBy((HtBeam htBeam5) => ((htBeam5.N1?.X ?? 0.0) + (htBeam5.N2?.X ?? 0.0)) * PMNG5ZdcNmf + ((htBeam5.N1?.Y ?? 0.0) + (htBeam5.N2?.Y ?? 0.0)) * rXQG5P2wNFa).ToList();
				for (int num5 = 0; num5 < list2.Count; num5++)
				{
					HtBeam htBeam2 = list2[num5];
					if (htBeam2.N1 == null || htBeam2.N2 == null)
					{
						continue;
					}
					double num6 = htBeam2.N2.X - htBeam2.N1.X;
					double num7 = htBeam2.N2.Y - htBeam2.N1.Y;
					if (!(num6 * PMNG5ZdcNmf + num7 * rXQG5P2wNFa < 0.0))
					{
						continue;
					}
					HtNode n = htBeam2.N1;
					htBeam2.N1 = htBeam2.N2;
					htBeam2.N2 = n;
					foreach (HtBeamPartialLoad partialLoad in htBeam2.PartialLoads)
					{
						partialLoad.StartOffset = htBeam2.L - (partialLoad.StartOffset + partialLoad.Length);
					}
				}
				HtNode n2 = list2.First().N1;
				HtNode n3 = list2.Last().N2;
				int num8 = ((Engine.Beams.Count <= 0) ? 1 : (Engine.Beams.Max((HtBeam bm) => bm.Id) + 1));
				double value = list2.Sum((HtBeam htBeam5) => htBeam5.L);
				HtBeam htBeam3 = list2[0];
				HtBeam htBeam4 = new HtBeam
				{
					Id = num8,
					Name = $"B{num8}",
					Story = itUG53MhGYl,
					N1 = n2,
					N2 = n3,
					Width = htBeam3.Width,
					Height = htBeam3.Height,
					L = Math.Round(value, 3),
					E = htBeam3.E,
					SectionName = htBeam3.SectionName,
					SectionItem = htBeam3.SectionItem,
					BeamType = htBeam3.BeamType,
					WindBoundaryGroup = htBeam3.WindBoundaryGroup
				};
				List<string> list3 = list2.SelectMany((HtBeam htBeam5) => htBeam5.CaseLineLoads.Keys).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
				if (!list3.Contains("DEAD", StringComparer.OrdinalIgnoreCase) && list2.Any((HtBeam htBeam5) => Math.Abs(htBeam5.QWall) > 0.001))
				{
					list3.Add("WALL");
				}
				double num9 = 0.0;
				foreach (HtBeam item2 in list2)
				{
					double l = item2.L;
					foreach (string soxG5JklEEW in list3)
					{
						item2.CaseLineLoads.TryGetValue(soxG5JklEEW, out var pY8G5Dt1VIK);
						if (!(Math.Abs(pY8G5Dt1VIK) >= 0.0001))
						{
							if (soxG5JklEEW.Equals("WALL", StringComparison.OrdinalIgnoreCase))
							{
								pY8G5Dt1VIK = item2.QWall;
							}
							else if (soxG5JklEEW.Equals("DEAD", StringComparison.OrdinalIgnoreCase))
							{
								pY8G5Dt1VIK = item2.QSelfWeight;
							}
						}
						if (list2.All((HtBeam ob) =>
						{
							ob.CaseLineLoads.TryGetValue(soxG5JklEEW, out var value2);
							if (Math.Abs(value2) < 0.0001)
							{
								if (soxG5JklEEW.Equals("WALL", StringComparison.OrdinalIgnoreCase))
								{
									value2 = ob.QWall;
								}
								else if (soxG5JklEEW.Equals("DEAD", StringComparison.OrdinalIgnoreCase))
								{
									value2 = ob.QSelfWeight;
								}
							}
							return Math.Abs(value2 - pY8G5Dt1VIK) < 0.001;
						}))
						{
							htBeam4.CaseLineLoads[soxG5JklEEW] = pY8G5Dt1VIK;
							if (soxG5JklEEW.Equals("WALL", StringComparison.OrdinalIgnoreCase))
							{
								htBeam4.QWall = pY8G5Dt1VIK;
							}
						}
						else if (Math.Abs(pY8G5Dt1VIK) > 0.001)
						{
							htBeam4.PartialLoads.Add(new HtBeamPartialLoad
							{
								LoadCase = soxG5JklEEW,
								Q = pY8G5Dt1VIK,
								StartOffset = num9,
								Length = l,
								Description = "Tai doan " + item2.Name
							});
						}
					}
					foreach (HtBeamPartialLoad partialLoad2 in item2.PartialLoads)
					{
						htBeam4.PartialLoads.Add(new HtBeamPartialLoad
						{
							LoadCase = partialLoad2.LoadCase,
							Q = partialLoad2.Q,
							StartOffset = num9 + partialLoad2.StartOffset,
							Length = partialLoad2.Length,
							Description = partialLoad2.Description
						});
					}
					num9 += l;
				}
				foreach (HtBeam b in list2)
				{
					Engine.Beams.Remove(b);
					if (Engine.FemModel != null)
					{
						Engine.FemModel.Members.RemoveAll((FemMember m) => m.Beam == b);
					}
				}
				Engine.Beams.Add(htBeam4);
				SelectedBeams.Clear();
				SelectedBeams.Add(htBeam4);
				SelectedBeam = htBeam4;
				lxfhwSHmRO6();
				HasValidResults = false;
				StatusMessage = $"Da gop {list2.Count} doan dam thanh dam {htBeam4.Name} (L={value:F2}m), bao toan 100% tai trong.";
				DCkcHtDjxdb?.Invoke();
			}
			else
			{
				StatusMessage = "Cac dam duoc chon phai nam tren cung 1 tang.";
			}
		}
		else
		{
			StatusMessage = "Vui long chon it nhat 2 dam lien tuc tren cung tang de gop.";
		}
	}

	private HtNode TOVNtcsB8dO(double double_48, double double_49, double double_50, int int_17)
	{
		HtNode htNode = Engine.Nodes.FirstOrDefault((HtNode n) => !(Math.Abs(n.X - double_48) >= 0.01) && Math.Abs(n.Y - double_49) < 0.01 && Math.Abs(n.Z - double_50) < 0.01);
		if (htNode == null)
		{
			HtNode htNode2 = new HtNode((Engine.Nodes.Count <= 0) ? 1 : (Engine.Nodes.Max((HtNode n) => n.Id) + 1), Math.Round(double_48, 3), Math.Round(double_49, 3), Math.Round(double_50, 3), int_17, 0.0, 0.0);
			Engine.Nodes.Add(htNode2);
			return htNode2;
		}
		return htNode;
	}

	void ILoadComboHost.rUShwOQA65r(HtRevitLoadCombination? htRevitLoadCombination_1)
	{
		rTxNdEZmZAC(htRevitLoadCombination_1);
	}

	public ObservableCollection<LoadComboItem> fLtNtT44vQT(string string_104, bool bool_110)
	{
		if (string_104 != null)
		{
			switch (string_104.Length)
			{
			case 11:
				if (!(string_104 == "COLUMN_WALL"))
				{
					break;
				}
				goto IL_004f;
			case 15:
				if (string_104 == "FOUNDATION_BEAM")
				{
					if (bool_110)
					{
						return FoundationBeamSlsCombos;
					}
					return FoundationBeamDesignCombos;
				}
				break;
			case 10:
			{
				char c = string_104[0];
				if (c == 'F')
				{
					if (!(string_104 == "FOUNDATION"))
					{
						break;
					}
					goto IL_009e;
				}
				if (c != 'S' || !(string_104 == "STRIP_SLAB"))
				{
					break;
				}
				if (bool_110)
				{
					return StripSlabSlsCombos;
				}
				return StripSlabDesignCombos;
			}
			case 6:
				if (!(string_104 == "COLUMN"))
				{
					break;
				}
				goto IL_004f;
			case 4:
				if (string_104 == "SLAB")
				{
					if (bool_110)
					{
						return SlabSlsCombos;
					}
					return SlabDesignCombos;
				}
				break;
			case 8:
				{
					if (!(string_104 == "PILE_CAP"))
					{
						break;
					}
					goto IL_009e;
				}
				IL_009e:
				if (bool_110)
				{
					return PileCapSlsCombos;
				}
				return PileCapDesignCombos;
				IL_004f:
				if (bool_110)
				{
					return ColumnSlsCombos;
				}
				return ColumnDesignCombos;
			}
		}
		if (bool_110)
		{
			return BeamSlsCombos;
		}
		return BeamDesignCombos;
	}

	public void iGQNt3Aba1i()
	{
		if (ColumnConfigContext != null)
		{
			ColumnConfigContext.Cover = UnifiedCoverConfig.ColumnCover;
		}
		if (Engine.SlabRebarConfig != null)
		{
			Engine.SlabRebarConfig.CoverBot = UnifiedCoverConfig.SlabBotCover;
			Engine.SlabRebarConfig.CoverTop = UnifiedCoverConfig.SlabTopCover;
		}
		foreach (FoundationWorkspace allFoundationEngine in AllFoundationEngines)
		{
			if (allFoundationEngine == null)
			{
				continue;
			}
			allFoundationEngine.DefaultSingleFootingCover = UnifiedCoverConfig.PileCapBotCover;
			foreach (IsolatedFootingDesignRow singleFooting in allFoundationEngine.SingleFootings)
			{
				singleFooting.CoverMm = UnifiedCoverConfig.PileCapBotCover;
			}
		}
	}

	public void s0jNtZ7Uc7R()
	{
		if (ColumnConfigContext != null)
		{
			if (UnifiedRebarSpecConfig.ColumnLongitudinalDiameters != null && UnifiedRebarSpecConfig.ColumnLongitudinalDiameters.Count > 0)
			{
				HashSet<int> hashSet = new HashSet<int>(UnifiedRebarSpecConfig.ColumnLongitudinalDiameters);
				foreach (FilterOptionItem diameterFilter in ColumnConfigContext.DiameterFilters)
				{
					if (int.TryParse(diameterFilter.Name.Replace("d", ""), out var result))
					{
						diameterFilter.IsSelected = hashSet.Contains(result);
					}
				}
			}
			if (UnifiedRebarSpecConfig.ColumnStirrupDiameters != null && UnifiedRebarSpecConfig.ColumnStirrupDiameters.Count > 0)
			{
				HashSet<int> hashSet2 = new HashSet<int>(UnifiedRebarSpecConfig.ColumnStirrupDiameters);
				foreach (FilterOptionItem stirrupDiameterFilter in ColumnConfigContext.StirrupDiameterFilters)
				{
					if (int.TryParse(stirrupDiameterFilter.Name.Replace("d", ""), out var result2))
					{
						stirrupDiameterFilter.IsSelected = hashSet2.Contains(result2);
					}
				}
			}
			if (UnifiedRebarSpecConfig.ColumnStirrupSpacings != null && UnifiedRebarSpecConfig.ColumnStirrupSpacings.Count > 0)
			{
				List<int> list = (from s in UnifiedRebarSpecConfig.ColumnStirrupSpacings.Where((int s) => s > 0).Distinct()
					orderby s
					select s).ToList();
				if (list.Count > 0)
				{
					foreach (StirrupSpacingOption stirrupSpacingConfig in ColumnConfigContext.StirrupSpacingConfigs)
					{
						stirrupSpacingConfig.IsSelected = list.Contains(stirrupSpacingConfig.StepSupport) || list.Contains(stirrupSpacingConfig.StepSpan);
					}
					if (!ColumnConfigContext.StirrupSpacingConfigs.Any((StirrupSpacingOption c) => c.IsSelected))
					{
						ColumnConfigContext.StirrupSpacingConfigs.Add(new StirrupSpacingOption
						{
							IsSelected = true,
							StepSupport = list[0],
							StepSpan = list[list.Count - 1]
						});
					}
				}
			}
			ColumnConfigContext.MinSteelRatio = UnifiedRebarSpecConfig.ColumnMinMu;
			ColumnConfigContext.MaxSteelRatio = UnifiedRebarSpecConfig.ColumnMaxMu;
		}
		try
		{
			new BeamRebarConfigViewModel().yURjSngouoR(UnifiedRebarSpecConfig.BeamLongitudinalDiameters, UnifiedRebarSpecConfig.BeamStirrupDiameters, UnifiedRebarSpecConfig.BeamStirrupSpacings);
		}
		catch (Exception)
		{
		}
		if (Engine.SlabRebarConfig != null)
		{
			Engine.SlabRebarConfig.SelectedBotDiameters = UnifiedRebarSpecConfig.SlabBotDiameters.ToList();
			Engine.SlabRebarConfig.SelectedBotSpacings = UnifiedRebarSpecConfig.SlabBotSpacings.ToList();
			Engine.SlabRebarConfig.SelectedTopDiameters = UnifiedRebarSpecConfig.SlabTopDiameters.ToList();
			Engine.SlabRebarConfig.SelectedTopSpacings = UnifiedRebarSpecConfig.SlabTopSpacings.ToList();
			Engine.SlabRebarConfig.BotDiameter = UnifiedRebarSpecConfig.SlabDefaultBotDia;
			Engine.SlabRebarConfig.BotSpacing = UnifiedRebarSpecConfig.SlabDefaultBotSpacing;
			Engine.SlabRebarConfig.TopDiameter = UnifiedRebarSpecConfig.SlabDefaultTopDia;
			Engine.SlabRebarConfig.TopSpacing = UnifiedRebarSpecConfig.SlabDefaultTopSpacing;
			Engine.SlabRebarConfig.AutoBotRebar = UnifiedRebarSpecConfig.SlabAutoBotRebar;
			Engine.SlabRebarConfig.AutoTopRebar = UnifiedRebarSpecConfig.SlabAutoTopRebar;
			Engine.SlabRebarConfig.MinSafetyFactor = UnifiedRebarSpecConfig.SlabMinFs;
		}
		SlabBotDiameter = UnifiedRebarSpecConfig.SlabDefaultBotDia;
		SlabBotSpacing = UnifiedRebarSpecConfig.SlabDefaultBotSpacing;
		SlabTopDiameter = UnifiedRebarSpecConfig.SlabDefaultTopDia;
		SlabTopSpacing = UnifiedRebarSpecConfig.SlabDefaultTopSpacing;
		IsSlabAutoBotRebar = UnifiedRebarSpecConfig.SlabAutoBotRebar;
		IsSlabAutoTopRebar = UnifiedRebarSpecConfig.SlabAutoTopRebar;
		foreach (FoundationWorkspace allFoundationEngine in AllFoundationEngines)
		{
			if (allFoundationEngine == null)
			{
				continue;
			}
			allFoundationEngine.DefaultSingleFootingCover = UnifiedCoverConfig.PileCapBotCover;
			foreach (IsolatedFootingDesignRow singleFooting in allFoundationEngine.SingleFootings)
			{
				singleFooting.CoverMm = UnifiedCoverConfig.PileCapBotCover;
			}
		}
	}

	public int xN0NtPcBot7(string string_104)
	{
		try
		{
			switch (string_104)
			{
			case "COLUMN_WALL":
				return Engine.Columns.Count;
			case "PILE_CAP":
				return AllFoundationEngines.Where((FoundationWorkspace e) => e != null).Sum((FoundationWorkspace e) => e.PileCaps.Count);
			case "BEAM":
				return Enumerable.Count(Engine.Beams, (HtBeam b) =>
				{
					if (b.IsNullSection || b.Story <= 0 || b.Id >= 5000)
					{
						return false;
					}
					return string.IsNullOrEmpty(b.BeamType) || b.BeamType.IndexOf("MONG", StringComparison.OrdinalIgnoreCase) < 0;
				});
			case "FOUNDATION_BEAM":
				return AllFoundationEngines.Where((FoundationWorkspace e) => e != null).Sum((FoundationWorkspace e) => e.TieBeams.Count);
			case "SLAB":
				return Enumerable.Count(Engine.Slabs, (HtSlab s) => !s.IsPureOpening && s.Thickness > 0.001);
			case "STRIP_SLAB":
				return AllFoundationEngines.Where((FoundationWorkspace e) => e != null).Sum((FoundationWorkspace e) => e.StripFootings.Count);
			}
		}
		catch
		{
		}
		return 0;
	}

	public void PMQNtRw6c3Y(string string_104)
	{
		switch (string_104)
		{
		case "BEAM":
			Md9NYt60s7u();
			return;
		case "SLAB":
			ogRNdHUVnIw();
			return;
		case "COLUMN_WALL":
			bV2NYzNihGQ();
			return;
		}
		ICommand runFoundationFemCommand = RunFoundationFemCommand;
		if (runFoundationFemCommand != null && runFoundationFemCommand.CanExecute(null))
		{
			RunFoundationFemCommand.Execute(null);
		}
	}

	public void ExecuteOpenDesignSettings(string? initialElement, int tabIndex)
	{
		try
		{
			nOsNYrFtduZ();
			string string_;
			if (string.IsNullOrEmpty(initialElement))
			{
				if (CurrentDesignElement == "COLUMN")
				{
					string_ = "COLUMN_WALL";
				}
				else
				{
					string_ = ((!(CurrentDesignElement == "FOUNDATION")) ? CurrentDesignElement : "PILE_CAP");
				}
			}
			else
			{
				string_ = initialElement;
			}
			HtDesignSettingsDialog htDesignSettingsDialog = new HtDesignSettingsDialog(this, string_, tabIndex);
			if (htDesignSettingsDialog.z6kmDwBupQ(HTAnalysisWindow.ActiveInstance) != true)
			{
				return;
			}
			if (htDesignSettingsDialog.DesignRequested == null)
			{
				if (Engine.DesignStrips.Count > 0 && (SlabRebarResults.Count > 0 || RebarDemands.Any((DesignSummaryRow r) => r.ElementType == "SLAB")))
				{
					ogRNdHUVnIw();
				}
				if (BeamRebarResults.Count > 0)
				{
					Md9NYt60s7u();
				}
				if (ColumnRebarResults.Count > 0)
				{
					bV2NYzNihGQ();
				}
				StatusMessage = "Đã lưu thiết lập thiết kế (tổ hợp, lớp bảo vệ, cốt thép).";
			}
			else
			{
				PMQNtRw6c3Y(htDesignSettingsDialog.DesignRequested);
			}
		}
		catch (Exception ex)
		{
			HtFemLogger.Error("ExecuteOpenDesignSettings", ex);
			StatusMessage = "Lỗi mở thiết lập thiết kế: " + ex.Message;
		}
	}

	private void OaeNtJ3ZO27()
	{
		OnPropertyChanged("SelectedBeamSectionItem");
		OnPropertyChanged("SelectedColumnSectionItem");
		OnPropertyChanged("CurrentBeamSectionDisplay");
		OnPropertyChanged("CurrentColumnSectionDisplay");
	}

	private void P1bNtDoUO0T(IList<HtSectionCatalogItem> ilist_0)
	{
		IGpNtb44vbF(ColumnSectionOptions, ilist_0.Where((HtSectionCatalogItem x) => string.Equals(x.Type, "Column", StringComparison.OrdinalIgnoreCase)).ToList());
		IGpNtb44vbF(BeamSectionOptions, ilist_0.Where((HtSectionCatalogItem x) => !string.Equals(x.Type, "Column", StringComparison.OrdinalIgnoreCase)).ToList());
		OaeNtJ3ZO27();
	}

	private static void IGpNtb44vbF(ObservableCollection<HtSectionCatalogItem> observableCollection_68, List<HtSectionCatalogItem> list_4)
	{
		if (observableCollection_68.SequenceEqual(list_4))
		{
			return;
		}
		for (int num = observableCollection_68.Count - 1; num >= 0; num--)
		{
			if (!list_4.Contains(observableCollection_68[num]))
			{
				observableCollection_68.RemoveAt(num);
			}
		}
		for (int i = 0; i < list_4.Count; i++)
		{
			if (i >= observableCollection_68.Count || observableCollection_68[i] != list_4[i])
			{
				int num2 = observableCollection_68.IndexOf(list_4[i]);
				if (num2 < 0)
				{
					observableCollection_68.Insert(i, list_4[i]);
				}
				else
				{
					observableCollection_68.Move(num2, i);
				}
			}
		}
	}

	public void s3ANtvoNKOo(string? string_104)
	{
		bool flag;
		string text = ((!(flag = string.Equals(string_104, "column", StringComparison.OrdinalIgnoreCase))) ? QuickBeamSectionText : QuickColumnSectionText).Trim();
		if (text.Length == 0)
		{
			StatusMessage = "Nhap kich thuoc dang bxh (mm), vi du 300x600, roi nhan Enter.";
			return;
		}
		string string_105 = (flag ? "Column" : "Beam");
		HtMaterialDefinition? htMaterialDefinition2;
		if (!flag)
		{
			htMaterialDefinition2 = SelectedBeamMaterial;
			if (htMaterialDefinition2 != null)
			{
				goto IL_003e;
			}
		}
		else
		{
			htMaterialDefinition2 = SelectedColumnMaterial;
			if (htMaterialDefinition2 != null)
			{
				goto IL_003e;
			}
		}
		object obj = null;
		goto IL_0043;
		IL_003e:
		obj = htMaterialDefinition2.Name;
		goto IL_0043;
		IL_0043:
		string currentMaterialName = (string)obj;
		HtSectionCatalogItem htSectionCatalogItem = FemMaterialLibrary.Ed0NIOtk6c0(Engine, string_105, text, currentMaterialName, out var string_106);
		if (htSectionCatalogItem == null)
		{
			StatusMessage = string_106;
			return;
		}
		eOoNdfI3QSd();
		if (flag)
		{
			SelectedColumnSection = htSectionCatalogItem.SectionName;
			QuickColumnSectionText = string.Empty;
		}
		else
		{
			SelectedBeamSection = htSectionCatalogItem.SectionName;
			QuickBeamSectionText = string.Empty;
		}
		StatusMessage = "Tiet dien hien hanh: " + htSectionCatalogItem.DisplayWithMaterial;
	}

	public void FI2NtBUpujp()
	{
		HtBeam htBeam = yiTcxzOangB ?? SelectedBeams.FirstOrDefault();
		HtColumn htColumn = JS0cmVKROx6 ?? SelectedColumns.FirstOrDefault();
		if (htBeam?.SectionItem == null || htBeam.IsNullSection)
		{
			if (htColumn?.SectionItem == null)
			{
				StatusMessage = "Chon mot dam hoac cot tren man hinh truoc khi lay tiet dien.";
				return;
			}
			SelectedColumnSection = htColumn.SectionItem.SectionName;
			StatusMessage = $"Da lay tiet dien {htColumn.SectionItem.DisplayWithMaterial} tu cot {htColumn.Name}.";
		}
		else
		{
			SelectedBeamSection = htBeam.SectionItem.SectionName;
			StatusMessage = $"Da lay tiet dien {htBeam.SectionItem.DisplayWithMaterial} tu dam {htBeam.Name}.";
		}
	}

	public void eRRNtGLcI83()
	{
		HtBeam beam = yiTcxzOangB ?? SelectedBeams.FirstOrDefault();
		HtColumn column = JS0cmVKROx6 ?? SelectedColumns.FirstOrDefault();
		if (beam?.SectionItem != null)
		{
			List<HtBeam> list = Engine.Beams.Where((HtBeam b) => b.SectionItem == beam.SectionItem).ToList();
			SelectedBeams.Clear();
			foreach (HtBeam item in list)
			{
				SelectedBeams.Add(item);
			}
			Tn0NpAopxoj();
			DCkcHtDjxdb?.Invoke();
			StatusMessage = $"Da chon {list.Count} dam mang tiet dien {beam.SectionItem.DisplayWithMaterial}.";
			return;
		}
		if (column?.SectionItem == null)
		{
			StatusMessage = "Chon mot dam hoac cot tren man hinh truoc.";
			return;
		}
		List<HtColumn> list2 = Engine.Columns.Where((HtColumn c) => c.SectionItem == column.SectionItem).ToList();
		SelectedColumns.Clear();
		foreach (HtColumn item2 in list2)
		{
			SelectedColumns.Add(item2);
		}
		Tn0NpAopxoj();
		DCkcHtDjxdb?.Invoke();
		StatusMessage = $"Da chon {list2.Count} cot mang tiet dien {column.SectionItem.DisplayWithMaterial}.";
	}

	public System.Windows.Media.Color H3TNthlyyFj(HtSectionCatalogItem? htSectionCatalogItem_2)
	{
		if (htSectionCatalogItem_2 != null)
		{
			int num = Engine.Sections.IndexOf(htSectionCatalogItem_2);
			if (num < 0)
			{
				return HKWNFSpmuEF(htSectionCatalogItem_2.SectionName);
			}
			return i9fcUjMCB57[num % i9fcUjMCB57.Length];
		}
		return System.Windows.Media.Color.FromRgb(239, 68, 68);
	}

	public System.Windows.Media.Color ycZNtwqP0xk(string? string_104)
	{
		if (!string.IsNullOrWhiteSpace(string_104))
		{
			int num = Engine.Materials.FindIndex((HtMaterialDefinition m) => string.Equals(m.Name, string_104, StringComparison.OrdinalIgnoreCase));
			if (num >= 0)
			{
				return i9fcUjMCB57[(num * 3 + 1) % i9fcUjMCB57.Length];
			}
			return iPeNFyJx2QA(string_104);
		}
		return System.Windows.Media.Color.FromRgb(239, 68, 68);
	}

	public List<KeyValuePair<string, System.Windows.Media.Color>> DyNNtQxIQ49()
	{
		List<KeyValuePair<string, System.Windows.Media.Color>> list = new List<KeyValuePair<string, System.Windows.Media.Color>>();
		List<HtSectionCatalogItem> source = (from s in (from b in Engine.Beams
				where !b.IsNullSection
				select b.SectionItem).Concat(Engine.Columns.Select((HtColumn c) => c.SectionItem))
			where s != null
			select (s)).Distinct().ToList();
		if (SelectedColumnColorMode != ColumnColorMode.Section)
		{
			if (SelectedColumnColorMode == ColumnColorMode.Material)
			{
				foreach (string item in (from s in source
					select s.MaterialName into n
					where !string.IsNullOrWhiteSpace(n)
					select n).Distinct(StringComparer.OrdinalIgnoreCase))
				{
					list.Add(new KeyValuePair<string, System.Windows.Media.Color>(item, ycZNtwqP0xk(item)));
				}
			}
		}
		else
		{
			foreach (HtSectionCatalogItem item2 in source.OrderBy((HtSectionCatalogItem htSectionCatalogItem_2) => Engine.Sections.IndexOf(htSectionCatalogItem_2)))
			{
				list.Add(new KeyValuePair<string, System.Windows.Media.Color>(item2.DisplayWithMaterial, H3TNthlyyFj(item2)));
			}
		}
		if (list.Count > 0 && (Engine.Beams.Any((HtBeam b) => !b.IsNullSection && b.SectionItem == null) || Engine.Columns.Any((HtColumn c) => c.SectionItem == null)))
		{
			list.Add(new KeyValuePair<string, System.Windows.Media.Color>("Chưa có tiết diện", System.Windows.Media.Color.FromRgb(239, 68, 68)));
		}
		return list;
	}

	private void JK4Nt650gZF(LoadAssignmentResult loadAssignmentResult_0)
	{
		foreach (string item in loadAssignmentResult_0.Warnings.Where((string w) => !w.StartsWith("Tiết diện '", StringComparison.Ordinal)))
		{
			if (!IEXcN0k7eIu.Contains(item))
			{
				IEXcN0k7eIu.Add(item);
			}
		}
		if (Engine.Beams.Count == 0 && Engine.Columns.Count == 0)
		{
			IEXcN0k7eIu.Clear();
		}
		List<string> list = loadAssignmentResult_0.Warnings.Where((string w) => w.StartsWith("Tiết diện '", StringComparison.Ordinal)).Concat(IEXcN0k7eIu).ToList();
		if (!SectionWarnings.SequenceEqual(list))
		{
			SectionWarnings.Clear();
			foreach (string item2 in list)
			{
				SectionWarnings.Add(item2);
			}
		}
		OnPropertyChanged("HasSectionWarnings");
		OnPropertyChanged("SectionWarningSummary");
		OnPropertyChanged("SectionWarningDetail");
	}

	static HTAnalysisViewModel()
	{
		LogFilePath = Path.Combine("f:\\00_HtCode", "revit_import_error.log");
		i9fcUjMCB57 = new System.Windows.Media.Color[10]
		{
			System.Windows.Media.Color.FromRgb(56, 189, 248),
			System.Windows.Media.Color.FromRgb(52, 211, 153),
			System.Windows.Media.Color.FromRgb(251, 191, 36),
			System.Windows.Media.Color.FromRgb(244, 114, 182),
			System.Windows.Media.Color.FromRgb(167, 139, 250),
			System.Windows.Media.Color.FromRgb(251, 146, 60),
			System.Windows.Media.Color.FromRgb(45, 212, 191),
			System.Windows.Media.Color.FromRgb(232, 121, 249),
			System.Windows.Media.Color.FromRgb(129, 140, 248),
			System.Windows.Media.Color.FromRgb(163, 230, 53)
		};
		ScDcUawIIjo = new int[8] { 14, 16, 18, 20, 22, 25, 28, 32 };
		pT1cUKq2VYU = new (double, int)[11]
		{
			(150.0, 2),
			(240.0, 2),
			(290.0, 2),
			(340.0, 3),
			(390.0, 3),
			(440.0, 3),
			(490.0, 5),
			(540.0, 5),
			(590.0, 5),
			(640.0, 5),
			(690.0, 7)
		};
	}

	[CompilerGenerated]
	private void RRxNtrovHE4(object object_3)
	{
		CQkNpI2vGGu();
	}

	[CompilerGenerated]
	private void iOeNtXky2In(object object_3)
	{
		mgKNpSysMoJ();
	}

	[CompilerGenerated]
	private void XlNNt0LTyxN(object object_3)
	{
		SagNpWSAVI1();
	}

	[CompilerGenerated]
	private void QNGNt2yLaQB(object object_3)
	{
		IMqNdYFXLNi();
	}

	[CompilerGenerated]
	private void xx9NtfeY2iB(object object_3)
	{
		a0BNdCeqR13(1);
	}

	[CompilerGenerated]
	private void t2sNtIX1gHN(object object_3)
	{
		a0BNdCeqR13(2);
	}

	[CompilerGenerated]
	private void E77NtyuBVci(object object_3)
	{
		a0BNdCeqR13();
	}

	[CompilerGenerated]
	private void XKFNtSlVgIW(object object_3)
	{
		pgaNp5nXTTv();
	}

	[CompilerGenerated]
	private void bXVNtWl0vLI(object object_3)
	{
		vpaNdxcjeAK();
	}

	[CompilerGenerated]
	private void MqXNt8rJ0Lr(object object_3)
	{
		IsCanvasLightMode = !IsCanvasLightMode;
	}

	[CompilerGenerated]
	private void SoONt5ldWHv(object object_3)
	{
		StructuralCalcReportExporter.rweNOB3rPGn(this, "BEAM");
	}

	[CompilerGenerated]
	private void wjiNtulVdLX(object object_3)
	{
		object obj;
		if (object_3 != null)
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_0018;
			}
		}
		else
		{
			obj = null;
		}
		obj = "ALL";
		goto IL_0018;
		IL_0018:
		string string_ = (string)obj;
		StructuralCalcReportExporter.rweNOB3rPGn(this, string_);
	}

	[CompilerGenerated]
	private void AFuNt1P21TI(object object_3)
	{
		FemCalcReportExporter.w6PNOMDo61W(this);
	}

	[CompilerGenerated]
	private void PYZNt7P0v5m(object object_3)
	{
		object obj;
		if (object_3 != null)
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_000c;
			}
		}
		else
		{
			obj = null;
		}
		obj = "select";
		goto IL_000c;
		IL_000c:
		string text = (string)obj;
		if (!(ActiveTool == text) || !IsToolOptionsOpen)
		{
			ActiveTool = text;
			IsToolOptionsOpen = text != "select";
		}
		else
		{
			HRcNpYRu5AL();
		}
	}

	[CompilerGenerated]
	private void p3DNtO8cJ52(object object_3)
	{
		object obj;
		if (object_3 != null)
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_0017;
			}
		}
		else
		{
			obj = null;
		}
		obj = "ClickPoint";
		goto IL_0017;
		IL_0017:
		ColumnPlacementMode = (string)obj;
	}

	[CompilerGenerated]
	private void LdoNtqFfj7b(object object_3)
	{
		object obj;
		if (object_3 != null)
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_0017;
			}
		}
		else
		{
			obj = null;
		}
		obj = "2Point";
		goto IL_0017;
		IL_0017:
		BeamPlacementMode = (string)obj;
	}

	[CompilerGenerated]
	private void IwYNtgqKoLu(object object_3)
	{
		object obj;
		if (object_3 != null)
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_0017;
			}
		}
		else
		{
			obj = null;
		}
		obj = "2CornerRect";
		goto IL_0017;
		IL_0017:
		SlabDrawMode = (string)obj;
	}

	[CompilerGenerated]
	private void m1XNtaVXP2W(object object_3)
	{
		object obj;
		if (object_3 != null)
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_0019;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Frame";
		goto IL_0019;
		IL_0019:
		LoadPlacementMode = (string)obj;
	}

	[CompilerGenerated]
	private void pknNtKoGXYb(object object_3)
	{
		IsBeamQuickInputMode = object_3?.ToString() == "Quick";
	}

	[CompilerGenerated]
	private void CSANtE2JvuU(object object_3)
	{
		IsFloorComboMode = object_3?.ToString() == "Combo";
	}

	[CompilerGenerated]
	private void P6wNt4UKrj4(object object_3)
	{
		X2KNpkhD3iF();
	}

	[CompilerGenerated]
	private void D3gNtovcU6p(object object_3)
	{
		HRcNpYRu5AL();
	}

	[CompilerGenerated]
	private void x8lNtka2GXP(object object_3)
	{
		HRcNpYRu5AL();
	}

	[CompilerGenerated]
	private void A6CNtAJyidU(object object_3)
	{
		IsToolOptionsOpen = !IsToolOptionsOpen;
	}

	[CompilerGenerated]
	private void rDdNtFAcwGd(object object_3)
	{
		object obj;
		if (object_3 == null)
		{
			obj = null;
		}
		else
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_0017;
			}
		}
		obj = "2Point";
		goto IL_0017;
		IL_0017:
		BeamDrawSubMode = (string)obj;
	}

	[CompilerGenerated]
	private void RWBNtYkXcSA(object object_3)
	{
		aETNpFs8DX9(object_3?.ToString() == "all" || object_3 as bool? == true);
	}

	[CompilerGenerated]
	private void IRYNtdONdTN(object object_3)
	{
		object obj;
		if (object_3 == null)
		{
			obj = null;
		}
		else
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_000b;
			}
		}
		obj = "add_beam";
		goto IL_000b;
		IL_000b:
		string[] array = ((string)obj).Split('_', StringSplitOptions.None);
		string string_ = ((array.Length == 0) ? "add" : array[0]);
		string string_2 = ((array.Length > 1) ? array[1] : "beam");
		JT5Ndh0cyiE(string_, string_2);
	}

	[CompilerGenerated]
	private void r0HNtp56diL(object object_3)
	{
		IsSectionModalOpen = false;
	}

	[CompilerGenerated]
	private void tiUNttMte9q(object object_3)
	{
		c1mNdwBQZoy();
	}

	[CompilerGenerated]
	private void Er3Ntzsp0Q0(object object_3)
	{
		if (!(object_3 is HtSectionShapeType selectedModalShapeType))
		{
			if (object_3 is string value && Enum.TryParse<HtSectionShapeType>(value, out var result))
			{
				SelectedModalShapeType = result;
			}
		}
		else
		{
			SelectedModalShapeType = selectedModalShapeType;
		}
	}

	[CompilerGenerated]
	private void zkbNzVHYYqA(object object_3)
	{
		if (!(object_3 is HtMaterialKind selectedModalMaterialKind))
		{
			if (object_3 is string value && Enum.TryParse<HtMaterialKind>(value, out var result))
			{
				SelectedModalMaterialKind = result;
			}
		}
		else
		{
			SelectedModalMaterialKind = selectedModalMaterialKind;
		}
	}

	[CompilerGenerated]
	private void v8nNzn2Odc3(object object_3)
	{
		ModalSectionName = UDYNFujOkH1().DimensionsDisplay;
	}

	[CompilerGenerated]
	private void OMyNzs9dyWA(object object_3)
	{
		JT5Ndh0cyiE("add", "beam");
	}

	[CompilerGenerated]
	private void hnMNzHWRrwK(object object_3)
	{
		if (SelectedCatalogSection != null)
		{
			JT5Ndh0cyiE("edit", SelectedCatalogSection.Type.ToLower(), SelectedCatalogSection);
		}
		else
		{
			StatusMessage = "Vui long chon tiet dien can sua trong danh sach.";
		}
	}

	[CompilerGenerated]
	private void VN7NzU3HOE3(object object_3)
	{
		CfQNdQ5KFD1();
	}

	[CompilerGenerated]
	private void AqENzLhgfYl(object object_3)
	{
		R9mNd6JXWkX();
	}

	[CompilerGenerated]
	private void P5BNzCaqs1X(object object_3)
	{
		hh7Ndr5bDFs();
	}

	[CompilerGenerated]
	private void hAMNziAAm5A(object object_3)
	{
		qDsNdXufiJm();
	}

	[CompilerGenerated]
	private void WpkNze9UIMX(object object_3)
	{
		r6HNd0IicUa();
	}

	[CompilerGenerated]
	private void T7INzlIFdLG(object object_3)
	{
		LVDNYeN0Xk2();
	}

	[CompilerGenerated]
	private void S5WNzMtmsvN(object object_3)
	{
		y1dhwPJkOZZ("Gan lai tiet dien");
		int num = 0;
		List<HtBeam> list;
		if (SelectedBeams.Count > 0)
		{
			list = SelectedBeams.ToList();
		}
		else
		{
			list = ((yiTcxzOangB != null) ? new List<HtBeam> { yiTcxzOangB } : new List<HtBeam>());
		}
		if (list.Count > 0 && !string.IsNullOrEmpty(SelectedBeamSection))
		{
			HtSectionCatalogItem htSectionCatalogItem = Is8NdyUSihO("Beam");
			if (htSectionCatalogItem == null)
			{
				return;
			}
			foreach (HtBeam item in list)
			{
				if (!item.IsNullSection)
				{
					FemMaterialLibrary.Assign(Engine, item, htSectionCatalogItem);
					num++;
				}
			}
		}
		if (FoundationEngine != null && FoundationEngine.SelectedTieBeam != null && !string.IsNullOrEmpty(SelectedBeamSection))
		{
			string[] array = FemMaterialLibrary.UmJNI1r88vu(SelectedBeamSection);
			if (array.Length >= 2 && double.TryParse(array[0], out var result) && double.TryParse(array[1], out var result2))
			{
				HtTieBeamModel? selectedTieBeam = FoundationEngine.SelectedTieBeam;
				selectedTieBeam.Width = result / 1000.0;
				selectedTieBeam.Height = result2 / 1000.0;
				num++;
			}
		}
		if (FoundationEngine != null)
		{
			List<HtStripFootingModel> list2;
			if (FoundationEngine.SelectedStripFootings.Count <= 0)
			{
				list2 = ((FoundationEngine.SelectedStripFooting != null) ? new List<HtStripFootingModel> { FoundationEngine.SelectedStripFooting } : new List<HtStripFootingModel>());
			}
			else
			{
				list2 = FoundationEngine.SelectedStripFootings.ToList();
			}
			if (list2.Count > 0)
			{
				double beamWidth = FoundationEngine.DefaultStripBeamWidth;
				double beamHeight = FoundationEngine.DefaultStripBeamHeight;
				if (!string.IsNullOrEmpty(SelectedBeamSection))
				{
					string[] array2 = FemMaterialLibrary.UmJNI1r88vu(SelectedBeamSection);
					if (array2.Length >= 2 && double.TryParse(array2[0], out var result3) && double.TryParse(array2[1], out var result4))
					{
						beamWidth = result3 / 1000.0;
						beamHeight = result4 / 1000.0;
					}
				}
				foreach (HtStripFootingModel item2 in list2)
				{
					item2.BeamWidth = beamWidth;
					item2.BeamHeight = beamHeight;
					item2.FlangeWidth = FoundationEngine.DefaultStripFlangeWidth;
					item2.FlangeThickness = FoundationEngine.DefaultStripFlangeThickness;
					num++;
				}
			}
		}
		List<HtColumn> list3;
		if (SelectedColumns.Count > 0)
		{
			list3 = SelectedColumns.ToList();
		}
		else
		{
			list3 = ((JS0cmVKROx6 == null) ? new List<HtColumn>() : new List<HtColumn> { JS0cmVKROx6 });
		}
		if (list3.Count > 0 && !string.IsNullOrEmpty(SelectedColumnSection))
		{
			HtSectionCatalogItem htSectionCatalogItem2 = Is8NdyUSihO("Column");
			if (htSectionCatalogItem2 == null)
			{
				return;
			}
			foreach (HtColumn item3 in list3)
			{
				FemMaterialLibrary.Assign(Engine, item3, htSectionCatalogItem2);
				num++;
			}
		}
		List<HtSlab> list4;
		if (SelectedSlabs.Count > 0)
		{
			list4 = SelectedSlabs.ToList();
		}
		else
		{
			list4 = ((CLHcmnJSP6J != null) ? new List<HtSlab> { CLHcmnJSP6J } : new List<HtSlab>());
		}
		if (list4.Count > 0)
		{
			double slabThickness = SlabThickness;
			foreach (HtSlab s in list4)
			{
				s.SectionItem = null;
				s.Thickness = slabThickness;
				if (Engine.FemModel != null)
				{
					FemPanel femPanel2 = Engine.FemModel.Panels.FirstOrDefault((FemPanel x) => x.Id == s.Id);
					if (femPanel2 != null)
					{
						femPanel2.Thickness = slabThickness;
					}
				}
				num++;
			}
		}
		if (num <= 0)
		{
			StatusMessage = "Vui long chon cau kien tren Canvas truoc khi bam Apply.";
			return;
		}
		LN4NdSqkkwx();
		StatusMessage = $"Da gan tiet dien thanh cong cho {num} cau kien.";
		Tn0NpAopxoj();
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void oMDNz9yUYxT(object object_3)
	{
		if (!(object_3 is string text))
		{
			return;
		}
		string[] array = text.ToLower().Split('x');
		if (array.Length != 2 || !double.TryParse(array[0], out var result) || !double.TryParse(array[1], out var result2))
		{
			if (text.StartsWith("d") && double.TryParse(text.Substring(1), out var result3))
			{
				OpeningShapeMethod = "Circle / Duct (Dia)";
				OpeningWidth = result3;
				OpeningLength = result3;
				OnPropertyChanged("OpeningShapeMethod");
			}
		}
		else
		{
			OpeningWidth = result;
			OpeningLength = result2;
		}
	}

	[CompilerGenerated]
	private void VcoNzxhj9qZ(object object_3)
	{
		object obj;
		if (object_3 != null)
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_0012;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Fixed";
		goto IL_0012;
		IL_0012:
		switch ((string)obj)
		{
		case "Fixed":
			SupportRz = true;
			SupportRy = true;
			SupportRx = true;
			SupportUz = true;
			SupportUy = true;
			SupportUx = true;
			break;
		case "Roller":
			SupportUz = true;
			SupportRz = false;
			SupportRy = false;
			SupportRx = false;
			SupportUy = false;
			SupportUx = false;
			break;
		case "Free":
			SupportRz = false;
			SupportRy = false;
			SupportRx = false;
			SupportUz = false;
			SupportUy = false;
			SupportUx = false;
			break;
		case "Pinned":
			SupportUz = true;
			SupportUy = true;
			SupportUx = true;
			SupportRz = false;
			SupportRy = false;
			SupportRx = false;
			break;
		}
		OnPropertyChanged("SupportUx");
		OnPropertyChanged("SupportUy");
		OnPropertyChanged("SupportUz");
		OnPropertyChanged("SupportRx");
		OnPropertyChanged("SupportRy");
		OnPropertyChanged("SupportRz");
	}

	[CompilerGenerated]
	private void jtSNzmSunDW(object object_3)
	{
		if (object_3 != null && double.TryParse(object_3.ToString(), out var result))
		{
			ShellLoadPressureP = result;
			OnPropertyChanged("ShellLoadPressureP");
		}
	}

	[CompilerGenerated]
	private void n4hNzj2kPo5(object object_3)
	{
		if (object_3 != null && double.TryParse(object_3.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			QuickColumnRotation = result;
		}
	}

	[CompilerGenerated]
	private void D3PNzNQpk3X(object object_3)
	{
		crFNphwmtcB();
	}

	[CompilerGenerated]
	private bool GZrNzckSQ8h(object object_3)
	{
		return !F3QcxMnYr8M;
	}

	[CompilerGenerated]
	private void A82NzTMNbd7(object object_3)
	{
		ltmcx9bcIJb?.Cancel();
	}

	[CompilerGenerated]
	private bool aa1Nz3uuYwB(object object_3)
	{
		if (F3QcxMnYr8M)
		{
			return IsAnalysisCancellable;
		}
		return false;
	}

	[CompilerGenerated]
	private void yPSNzZ9KZt9(object object_3)
	{
		m8GNp3ucHae();
	}

	[CompilerGenerated]
	private void xwvNzP9paCr(object object_3)
	{
		IsFinderOpen = false;
	}

	[CompilerGenerated]
	private void FFCNzR5mdhT(object object_3)
	{
		LcFNpZhvWeB(bool_110: false);
	}

	[CompilerGenerated]
	private void EfBNzJQoIig(object object_3)
	{
		LcFNpZhvWeB(bool_110: true);
	}

	[CompilerGenerated]
	private void UXUNzDUptuf(object object_3)
	{
		mtBNpRRcL0W();
	}

	[CompilerGenerated]
	private void WSSNzbnPIHw(object object_3)
	{
		kGRNpJ8fxso();
	}

	[CompilerGenerated]
	private void fYYNzvUXB6U(object object_3)
	{
		qQINpPtn7bP(SelectedFinderItem);
	}

	[CompilerGenerated]
	private void AEhNzBFcOIQ(object object_3)
	{
		PfTNpfw5E8T();
	}

	[CompilerGenerated]
	private void A3NNzG7gZg4(object object_3)
	{
		object obj;
		if (object_3 == null)
		{
			obj = null;
		}
		else
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_0017;
			}
		}
		obj = "sections";
		goto IL_0017;
		IL_0017:
		SectionsSubTab = (string)obj;
	}

	[CompilerGenerated]
	private void yZJNzhAW6N2(object object_3)
	{
		object obj;
		if (object_3 != null)
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_0017;
			}
		}
		else
		{
			obj = null;
		}
		obj = "beams";
		goto IL_0017;
		IL_0017:
		ResultsSubTab = (string)obj;
	}

	[CompilerGenerated]
	private void fYpNzwW0806(object object_3)
	{
		string text = LogFilePath;
		if (!File.Exists(text))
		{
			text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Logs", "revit_import_error.log");
		}
		if (!File.Exists(text))
		{
			StatusMessage = "Chua co file log: " + text;
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			StatusMessage = "Khong the mo file log: " + ex.Message;
		}
	}

	[CompilerGenerated]
	private void b1oNzQDITNr(object object_3)
	{
		ImportErrorDetails = "";
	}

	[CompilerGenerated]
	private void D5TNz6vwS9F(object object_3)
	{
		YCUNFdLHPjJ();
	}

	[CompilerGenerated]
	private void B02Nzrpypy4(object object_3)
	{
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void BJCNzXZht0x(object object_3)
	{
		IsCompareTableVisible = !IsCompareTableVisible;
	}

	[CompilerGenerated]
	private void ETwNz0uCV3m(object object_3)
	{
		IsForceSettingsOpen = !IsForceSettingsOpen;
	}

	[CompilerGenerated]
	private void nTNNz2R8N7C(object object_3)
	{
		SelectedForceComponent = DisplayMode;
		DlgScale = DiagramScale;
		DlgFill = IsFillDiagram;
		DlgValues = IsShowValues;
		DlgFilterSmallValues = IsFilterSmallValues;
		DlgMinThreshold = MinDisplayThreshold;
		DlgDistinguishSigns = IsDistinguishSigns;
		IsForceSettingsOpen = true;
	}

	[CompilerGenerated]
	private void oY1Nzft7oKP(object object_3)
	{
		IsForceSettingsOpen = false;
	}

	[CompilerGenerated]
	private void VqKNzI5hbLq(object object_3)
	{
		DisplayMode = SelectedForceComponent;
		DiagramScale = DlgScale;
		IsFillDiagram = DlgFill;
		IsShowValues = DlgValues;
		IsFilterSmallValues = DlgFilterSmallValues;
		MinDisplayThreshold = DlgMinThreshold;
		IsDistinguishSigns = DlgDistinguishSigns;
		IsForceSettingsOpen = false;
		if (HasValidResults)
		{
			RunAnalysis();
		}
		else
		{
			DCkcHtDjxdb?.Invoke();
		}
	}

	[CompilerGenerated]
	private void dXvNzyapUEL(object object_3)
	{
		if (object_3 is string dialogTab)
		{
			DialogTab = dialogTab;
		}
	}

	[CompilerGenerated]
	private void t86NzSispIs(object object_3)
	{
		if (object_3 is string viewType)
		{
			ViewType = viewType;
		}
	}

	[CompilerGenerated]
	private void inGNzWZjOUY(object object_3)
	{
		if (object_3 is string dataSource)
		{
			DataSource = dataSource;
		}
	}

	[CompilerGenerated]
	private void vLtNz8QmcgN(object object_3)
	{
		if (object_3 is string text)
		{
			SelectedForceComponent = text;
			if (!IsShowForces)
			{
				IsShowForces = true;
			}
			switch (text)
			{
			case "shellMxx":
			case "shellMyy":
			case "shellMxy":
			case "shellUz":
				FoundationEngine.DisplayMode = text;
				FoundationEngine.ShowCapStressContour = true;
				FoundationEngine.ShowBeamMoments = false;
				FoundationEngine.ShowBeamShears = false;
				break;
			case "V2":
				FoundationEngine.ShowBeamShears = true;
				FoundationEngine.ShowBeamMoments = false;
				break;
			case "M3":
				FoundationEngine.ShowBeamMoments = true;
				FoundationEngine.ShowBeamShears = false;
				break;
			default:
				FoundationEngine.ShowBeamMoments = false;
				FoundationEngine.ShowBeamShears = false;
				break;
			}
			DCkcHtDjxdb?.Invoke();
		}
	}

	[CompilerGenerated]
	private void bK6Nz5jqmRL(object object_3)
	{
		object obj;
		if (object_3 != null)
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_000c;
			}
		}
		else
		{
			obj = null;
		}
		obj = "properties";
		goto IL_000c;
		IL_000c:
		string text = (SelectedRightTab = (string)obj);
		FoundationInspectorTab = ((!(text == "properties")) ? text : "design");
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void OqUNzuvHR5f(object object_3)
	{
		IsRightInspectorOpen = !IsRightInspectorOpen;
	}

	[CompilerGenerated]
	private void O6jNz1fFRdI(object object_3)
	{
		DiagramScale = 1.0;
	}

	[CompilerGenerated]
	private void gKUNz7rD29g(object object_3)
	{
		if (int.TryParse(object_3?.ToString(), out var result))
		{
			GALNpp7VV7V(result);
		}
	}

	[CompilerGenerated]
	private void PZSNzOoLvKZ(object object_3)
	{
		GALNpp7VV7V(1);
	}

	[CompilerGenerated]
	private void E1lNzqW7HgG(object object_3)
	{
		GALNpp7VV7V(-1);
	}

	[CompilerGenerated]
	private void f0HNzglH2NN(object object_3)
	{
		rM2Npg5rFe9(1);
	}

	[CompilerGenerated]
	private void onyNzaVWKkR(object object_3)
	{
		rM2Npg5rFe9(-1);
	}

	[CompilerGenerated]
	private void RncNzKhovU5(object object_3)
	{
		NGeNpzv3wmO(1);
	}

	[CompilerGenerated]
	private void yGBNzE63FLk(object object_3)
	{
		NGeNpzv3wmO(-1);
	}

	[CompilerGenerated]
	private void ghYNz4Mk6SG(object object_3)
	{
		IsShowColumns = !IsShowColumns;
		FoundationEngine.ShowColumns = IsShowColumns;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void ftpNzoQkT4x(object object_3)
	{
		IsShowBeams = !IsShowBeams;
		FoundationEngine.ShowTieBeams = IsShowBeams;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void bjxNzkZku77(object object_3)
	{
		IsShowSlabs = !IsShowSlabs;
		FoundationEngine.ShowPileCaps = IsShowSlabs;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void zJVNzAgSEZA(object object_3)
	{
		IsShowGrids = !IsShowGrids;
		FoundationEngine.ShowGrids = IsShowGrids;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void vmQNzFApFSZ(object object_3)
	{
		IsShowValues = !IsShowValues;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void A83NzYsFnon(object object_3)
	{
		if (int.TryParse(object_3?.ToString(), out var result))
		{
			ActiveModule = result;
		}
	}

	[CompilerGenerated]
	private void IApNzd5hIdg(object object_3)
	{
		if (object_3 is string activeViewTab)
		{
			ActiveViewTab = activeViewTab;
		}
	}

	[CompilerGenerated]
	private void UcjNzpo1XUl(object object_3)
	{
		if (object_3 is string activeDockTab)
		{
			ActiveDockTab = activeDockTab;
			IsBottomDockExpanded = true;
		}
	}

	[CompilerGenerated]
	private void QnCNztdJ9Ic(object object_3)
	{
		if (object_3 is string text)
		{
			ActiveRebarSubTab = text;
			ActiveDockTab = "rebar";
			IsBottomDockExpanded = true;
			if (text == "mapping" && BeamSpanMappingResults.Count == 0 && UIDoc != null)
			{
				pgaNp5nXTTv();
			}
		}
	}

	[CompilerGenerated]
	private void kCONzzOGFjo(object object_3)
	{
		IsBottomDockExpanded = !IsBottomDockExpanded;
	}

	[CompilerGenerated]
	private void OMjcVVEMwMZ(object object_3)
	{
		k3nNFzArRlq();
	}

	[CompilerGenerated]
	private void PgEcVnNFQLx(object object_3)
	{
		L43Nt9WW3Yx();
	}

	[CompilerGenerated]
	private void s9ecVs670tZ(object object_3)
	{
		rPhNtxTEpMV(object_3);
	}

	[CompilerGenerated]
	private void qkCcVHHMeGr(object? sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged("SelectionCountSummary");
		OnPropertyChanged("IsFoundationPileCapSectionVisible");
		OnPropertyChanged("IsFoundationStripConfigSectionVisible");
		OnPropertyChanged("IsFoundationStripSelectedVisible");
		OnPropertyChanged("FoundationEngine");
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void wi7cVUvgj3H(object object_3)
	{
		YlPNYC0eWc8();
	}

	[CompilerGenerated]
	private void doXcVLZM3sR(object object_3)
	{
		fkKNYiWquOw();
	}

	[CompilerGenerated]
	private void wvUcVC6IAbT(object object_3)
	{
		oblNYcxFtd0();
	}

	[CompilerGenerated]
	private void D1ycViDePBt(object object_3)
	{
		POHNYTFYJO5();
	}

	[CompilerGenerated]
	private void ba9cVei7pyV(object object_3)
	{
		IsDrawingStripFooting = !IsDrawingStripFooting;
		if (IsDrawingStripFooting)
		{
			IsDrawingTieBeam = false;
			ActiveTool = "drawStripFooting";
			StatusMessage = "Che do ve mong bang thu cong: Click 2 diem (hoac 2 cot) tren Canvas de tao dai mong bang (ho tro phuong xien bat ky)...";
		}
		else
		{
			ActiveTool = "select";
			StatusMessage = "Da tat che do ve mong bang.";
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void nencVl4uZoO(object object_3)
	{
		AsrNY3XGBh0();
	}

	[CompilerGenerated]
	private void GCycVMTGTS5(object object_3)
	{
		spQNYZGtd2P();
	}

	[CompilerGenerated]
	private void u2TcV98wIXX(object object_3)
	{
		axcNYPwMCYP();
	}

	[CompilerGenerated]
	private void BmAcVx9bV4b(object object_3)
	{
		RQwNYh8r6Yd();
	}

	[CompilerGenerated]
	private void SeDcVmcoiap(object object_3)
	{
		y1dhwPJkOZZ($"Doi phuong mong bang {object_3}");
		FoundationWorkspace foundationEngine = FoundationEngine;
		object obj;
		if (object_3 == null)
		{
			obj = null;
		}
		else
		{
			obj = object_3.ToString();
			if (obj != null)
			{
				goto IL_0048;
			}
		}
		obj = "both";
		goto IL_0048;
		IL_0048:
		foundationEngine.StripDirectionMode = (string)obj;
		M10NYnhWY27();
		POHNYTFYJO5();
	}

	[CompilerGenerated]
	private void ujucVjRj449(object object_3)
	{
		if (bool.TryParse(object_3?.ToString(), out var result))
		{
			y1dhwPJkOZZ("Doi che do bien mong bang");
			FoundationEngine.StripOuterWingMode = result;
			M10NYnhWY27();
			POHNYTFYJO5();
		}
	}

	[CompilerGenerated]
	private void L91cVN9WjxE(object object_3)
	{
		PxwNYDkDuBA();
	}

	[CompilerGenerated]
	private void Hg6cVcoTBgf(object object_3)
	{
		NVYNYbSc7CC();
	}

	[CompilerGenerated]
	private void BrxcVT8MpPv(object object_3)
	{
		y1dhwPJkOZZ("Ap dung tiet dien cho toan bo dam mong bang");
		FoundationEngine.YL8Nvbakg8G();
		StatusMessage = "Da ap dung thiet lap tiet dien cho toan bo dam mong bang.";
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void jDNcV3TCKpO(object object_3)
	{
		List<HtStripFootingModel> list;
		if (FoundationEngine.SelectedStripFootings.Count > 0)
		{
			list = FoundationEngine.SelectedStripFootings.ToList();
		}
		else
		{
			list = ((FoundationEngine.SelectedStripFooting == null) ? new List<HtStripFootingModel>() : new List<HtStripFootingModel> { FoundationEngine.SelectedStripFooting });
		}
		if (list.Count <= 0)
		{
			return;
		}
		y1dhwPJkOZZ($"Chuyen doi dung tam/lech tam {list.Count} mong bang");
		foreach (HtStripFootingModel item in list)
		{
			item.IsCentric = !item.IsCentric;
		}
		foreach (HtStripFootingModel stripFooting in FoundationEngine.StripFootings)
		{
			stripFooting.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting, FoundationEngine);
		}
		FoundationDesignCalculator.UdJNqV9W2Qp(FoundationEngine);
		StatusMessage = $"Da doi che do {list.Count} mong bang.";
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void akxcVZKf1OP(object object_3)
	{
		List<HtStripFootingModel> list;
		if (FoundationEngine.SelectedStripFootings.Count > 0)
		{
			list = FoundationEngine.SelectedStripFootings.ToList();
		}
		else
		{
			list = ((FoundationEngine.SelectedStripFooting == null) ? new List<HtStripFootingModel>() : new List<HtStripFootingModel> { FoundationEngine.SelectedStripFooting });
		}
		if (list.Count <= 0)
		{
			return;
		}
		y1dhwPJkOZZ($"Cap nhat tiet dien cho {list.Count} mong bang");
		HtStripFootingModel htStripFootingModel = FoundationEngine.SelectedStripFooting ?? list[0];
		foreach (HtStripFootingModel item in list)
		{
			if (item != htStripFootingModel)
			{
				item.BeamWidth = htStripFootingModel.BeamWidth;
				item.BeamHeight = htStripFootingModel.BeamHeight;
				item.FlangeWidth = htStripFootingModel.FlangeWidth;
				item.FlangeThickness = htStripFootingModel.FlangeThickness;
				item.IsCentric = htStripFootingModel.IsCentric;
				item.WingLeft = htStripFootingModel.WingLeft;
				item.WingRight = htStripFootingModel.WingRight;
				item.OverhangStart = htStripFootingModel.OverhangStart;
				item.OverhangEnd = htStripFootingModel.OverhangEnd;
			}
		}
		foreach (HtStripFootingModel stripFooting in FoundationEngine.StripFootings)
		{
			stripFooting.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting, FoundationEngine);
		}
		FoundationDesignCalculator.UdJNqV9W2Qp(FoundationEngine);
		if (FoundationEngine.IsSolved)
		{
			FoundationDesignCalculator.pEuNqReugwy(FoundationEngine, FoundationEngine.MeshElementSize);
		}
		StatusMessage = $"Da cap nhat tiet dien cho {list.Count} mong bang: B={htStripFootingModel.BeamSectionDisplay}, Canh={htStripFootingModel.FlangeDimensionsDisplay}.";
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void pdUcVPWduTG(object object_3)
	{
		List<HtStripFootingModel> list;
		if (FoundationEngine.SelectedStripFootings.Count > 0)
		{
			list = FoundationEngine.SelectedStripFootings.ToList();
		}
		else
		{
			list = ((FoundationEngine.SelectedStripFooting != null) ? new List<HtStripFootingModel> { FoundationEngine.SelectedStripFooting } : new List<HtStripFootingModel>());
		}
		if (list.Count <= 0)
		{
			return;
		}
		y1dhwPJkOZZ($"Lat canh {list.Count} mong bang");
		foreach (HtStripFootingModel item in list)
		{
			item.FlipWings();
		}
		foreach (HtStripFootingModel stripFooting in FoundationEngine.StripFootings)
		{
			stripFooting.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting, FoundationEngine);
		}
		FoundationDesignCalculator.UdJNqV9W2Qp(FoundationEngine);
		if (FoundationEngine.IsSolved)
		{
			FoundationDesignCalculator.pEuNqReugwy(FoundationEngine, FoundationEngine.MeshElementSize);
		}
		StatusMessage = $"Da lat canh {list.Count} mong bang.";
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void HeRcVRQNSxO(object object_3)
	{
		y1dhwPJkOZZ("Tu dong bo tri dam giang mong");
		int value = FoundationDesignCalculator.NrKNOkwvYYm(FoundationEngine, FoundationEngine.DefaultBeamWidth, FoundationEngine.DefaultBeamHeight);
		StatusMessage = $"Da tu dong tao {value} dam giang mong.";
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void InjcVJrR9Ai(object object_3)
	{
		IsDrawingTieBeam = !IsDrawingTieBeam;
		if (IsDrawingTieBeam)
		{
			IsDrawingStripFooting = false;
			ActiveTool = "drawTieBeam";
			StatusMessage = "Che do ve dam giang mong: Click diem thu nhat roi click diem thu hai tren Canvas (Ho tro bat diem tam dai, tam coc, giao luoi, Shift de khoa truc)...";
		}
		else
		{
			ActiveTool = "select";
			StatusMessage = "Da tat che do ve dam giang mong.";
		}
		FirstCapForTieBeam = null;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void DFNcVDXMP0v(object object_3)
	{
		if (!(object_3 is string text))
		{
			return;
		}
		List<HtPileCapModel> list;
		if (FoundationEngine.SelectedPileCaps.Count > 0)
		{
			list = FoundationEngine.SelectedPileCaps.ToList();
		}
		else
		{
			list = ((FoundationEngine.SelectedPileCap == null) ? new List<HtPileCapModel>() : new List<HtPileCapModel> { FoundationEngine.SelectedPileCap });
		}
		if (list.Count <= 0)
		{
			return;
		}
		y1dhwPJkOZZ("Doi mau bo tri coc " + text);
		foreach (HtPileCapModel item in list)
		{
			item.PresetType = text;
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void QvecVbr27ZP(object object_3)
	{
		if (!(object_3 is string text))
		{
			return;
		}
		List<HtPileCapModel> list;
		if (FoundationEngine.SelectedPileCaps.Count > 0)
		{
			list = FoundationEngine.SelectedPileCaps.ToList();
		}
		else
		{
			list = ((FoundationEngine.SelectedPileCap != null) ? new List<HtPileCapModel> { FoundationEngine.SelectedPileCap } : new List<HtPileCapModel>());
		}
		if (list.Count <= 0)
		{
			return;
		}
		y1dhwPJkOZZ("Doi lech tam dai " + text);
		foreach (HtPileCapModel item in list)
		{
			item.EccentricityType = text;
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void riKcVvGTC0h(object object_3)
	{
		List<HtPileCapModel> list;
		if (FoundationEngine.SelectedPileCaps.Count > 0)
		{
			list = FoundationEngine.SelectedPileCaps.ToList();
		}
		else
		{
			list = ((FoundationEngine.SelectedPileCap == null) ? new List<HtPileCapModel>() : new List<HtPileCapModel> { FoundationEngine.SelectedPileCap });
		}
		if (list.Count <= 0)
		{
			return;
		}
		y1dhwPJkOZZ("Lat dai coc theo truc X");
		foreach (HtPileCapModel item in list)
		{
			item.FlipX();
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void MVUcVBVlAXQ(object object_3)
	{
		List<HtPileCapModel> list;
		if (FoundationEngine.SelectedPileCaps.Count > 0)
		{
			list = FoundationEngine.SelectedPileCaps.ToList();
		}
		else
		{
			list = ((FoundationEngine.SelectedPileCap != null) ? new List<HtPileCapModel> { FoundationEngine.SelectedPileCap } : new List<HtPileCapModel>());
		}
		if (list.Count <= 0)
		{
			return;
		}
		y1dhwPJkOZZ("Lat dai coc theo truc Y");
		foreach (HtPileCapModel item in list)
		{
			item.FlipY();
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void Sl2cVG1jOjr(object object_3)
	{
		List<HtPileCapModel> list;
		if (FoundationEngine.SelectedPileCaps.Count > 0)
		{
			list = FoundationEngine.SelectedPileCaps.ToList();
		}
		else
		{
			list = ((FoundationEngine.SelectedPileCap == null) ? new List<HtPileCapModel>() : new List<HtPileCapModel> { FoundationEngine.SelectedPileCap });
		}
		if (list.Count <= 0)
		{
			return;
		}
		y1dhwPJkOZZ("Xoay dai coc");
		double result = 0.0;
		bool flag = object_3 != null && double.TryParse(object_3.ToString(), out result);
		foreach (HtPileCapModel item in list)
		{
			if (flag)
			{
				item.SetAngle(result);
			}
			else
			{
				item.Rotate90();
			}
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void rUlcVhYCWtA(object object_3)
	{
		if (!(object_3 is string text))
		{
			return;
		}
		List<HtPileCapModel> list;
		if (FoundationEngine.SelectedPileCaps.Count > 0)
		{
			list = FoundationEngine.SelectedPileCaps.ToList();
		}
		else
		{
			list = ((FoundationEngine.SelectedPileCap == null) ? new List<HtPileCapModel>() : new List<HtPileCapModel> { FoundationEngine.SelectedPileCap });
		}
		if (list.Count <= 0)
		{
			return;
		}
		y1dhwPJkOZZ("Doi kieu dang dai " + text);
		foreach (HtPileCapModel item in list)
		{
			item.CapShapeType = text;
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void D9gcVwVWP4C(object object_3)
	{
		FoundationEngine.znoNvDXXobd();
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void lNNcVQqICIY(object object_3)
	{
		y1dhwPJkOZZ("Ap dung thiet lap chung cho toan bo dai mong");
		FoundationEngine.mqXNvvcJSpa();
		StatusMessage = "Da ap dung thiet lap chung cho toan bo dai mong.";
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void BuvcV6mcgmp(object object_3)
	{
		List<HtStripFootingModel> list;
		if (FoundationEngine.SelectedStripFootings.Count > 0)
		{
			list = FoundationEngine.SelectedStripFootings.ToList();
		}
		else
		{
			list = ((FoundationEngine.SelectedStripFooting == null) ? new List<HtStripFootingModel>() : new List<HtStripFootingModel> { FoundationEngine.SelectedStripFooting });
		}
		if (list.Count <= 0)
		{
			List<HtPileCapModel> list2;
			if (FoundationEngine.SelectedPileCaps.Count > 0)
			{
				list2 = FoundationEngine.SelectedPileCaps.ToList();
			}
			else
			{
				list2 = ((FoundationEngine.SelectedPileCap != null) ? new List<HtPileCapModel> { FoundationEngine.SelectedPileCap } : new List<HtPileCapModel>());
			}
			if (list2.Count <= 0)
			{
				if (FoundationEngine.SelectedTieBeam != null)
				{
					HtTieBeamModel selectedTieBeam = FoundationEngine.SelectedTieBeam;
					y1dhwPJkOZZ("Xoa dam giang mong " + selectedTieBeam.Name);
					FoundationEngine.TieBeams.Remove(selectedTieBeam);
					FoundationEngine.SelectedTieBeam = null;
					StatusMessage = "Da xoa dam giang mong " + selectedTieBeam.Name + ".";
					DCkcHtDjxdb?.Invoke();
				}
				return;
			}
			y1dhwPJkOZZ($"Xoa {list2.Count} dai mong");
			foreach (HtPileCapModel mgvG85Gl9ZK in list2)
			{
				FoundationEngine.PileCaps.Remove(mgvG85Gl9ZK);
				foreach (HtPileModel item in mgvG85Gl9ZK.Piles.ToList())
				{
					FoundationEngine.AllPiles.Remove(item);
				}
				foreach (HtTieBeamModel item2 in FoundationEngine.TieBeams.Where((HtTieBeamModel tb) => tb.StartCapId == mgvG85Gl9ZK.Id || tb.EndCapId == mgvG85Gl9ZK.Id).ToList())
				{
					FoundationEngine.TieBeams.Remove(item2);
				}
			}
			FoundationEngine.znoNvDXXobd();
			StatusMessage = $"Da xoa {list2.Count} dai mong.";
			DCkcHtDjxdb?.Invoke();
			return;
		}
		y1dhwPJkOZZ($"Xoa {list.Count} dam mong bang");
		foreach (HtStripFootingModel item3 in list)
		{
			FoundationEngine.StripFootings.Remove(item3);
		}
		FoundationEngine.SelectedStripFootings.Clear();
		FoundationEngine.SelectedStripFooting = null;
		foreach (HtStripFootingModel stripFooting in FoundationEngine.StripFootings)
		{
			stripFooting.SlabBoundary = FoundationDesignCalculator.F81NqHMwcef(stripFooting, FoundationEngine);
		}
		FoundationDesignCalculator.UdJNqV9W2Qp(FoundationEngine);
		if (FoundationEngine.IsSolved)
		{
			FoundationDesignCalculator.pEuNqReugwy(FoundationEngine, FoundationEngine.MeshElementSize);
		}
		StatusMessage = $"Da xoa {list.Count} dam mong bang.";
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void Qs2cVrtoySw(object object_3)
	{
		PxwNYDkDuBA();
	}

	[CompilerGenerated]
	private void ekhcVXZqKWO(object object_3)
	{
		vBGNYvxp3mG();
	}

	[CompilerGenerated]
	private void pbtcV0m5M3P(object object_3)
	{
		nLsNYBZVZcD();
	}

	[CompilerGenerated]
	private void erCcV2dEKuf(object object_3)
	{
		qtZNYGtudJ6();
	}

	[CompilerGenerated]
	private void zvgcVfXDEIT(object object_3)
	{
		if (object_3 is string activeFoundationSubTab)
		{
			ActiveFoundationSubTab = activeFoundationSubTab;
		}
	}

	[CompilerGenerated]
	private void mGxcVIc79YT(object object_3)
	{
		if (!(object_3 is string text))
		{
			return;
		}
		bool flag = FoundationEngine.DisplayMode == text;
		switch (text)
		{
		case "Rebar":
			FoundationEngine.DisplayMode = ((!flag) ? "Rebar" : "Standard");
			break;
		case "Shears":
		case "BeamShears":
			if (flag && FoundationEngine.ShowBeamShears)
			{
				FoundationEngine.ShowBeamShears = false;
				FoundationEngine.DisplayMode = "Standard";
			}
			else
			{
				FoundationEngine.DisplayMode = text;
				FoundationEngine.ShowBeamShears = true;
				FoundationEngine.ShowBeamMoments = false;
			}
			break;
		case "Soil":
			FoundationEngine.DisplayMode = (flag ? "Standard" : "Soil");
			if (FoundationEngine.DisplayMode == "Soil")
			{
				FoundationEngine.ShowCapStressContour = true;
				FoundationEngine.ShowBeamMoments = false;
				FoundationEngine.ShowBeamShears = false;
			}
			break;
		case "Moments":
			if (!flag || !FoundationEngine.ShowBeamMoments)
			{
				FoundationEngine.DisplayMode = text;
				FoundationEngine.ShowBeamMoments = true;
				FoundationEngine.ShowBeamShears = false;
			}
			else
			{
				FoundationEngine.ShowBeamMoments = false;
				FoundationEngine.DisplayMode = "Standard";
			}
			break;
		case "shellMxx":
		case "shellMyy":
		case "shellMxy":
		case "shellUz":
			if (!flag || !FoundationEngine.ShowCapStressContour)
			{
				FoundationEngine.DisplayMode = text;
				FoundationEngine.ShowCapStressContour = true;
			}
			else
			{
				FoundationEngine.ShowCapStressContour = false;
				FoundationEngine.DisplayMode = "Standard";
			}
			break;
		default:
			FoundationEngine.DisplayMode = (flag ? "Standard" : text);
			break;
		case "Piles":
			if (!flag || !FoundationEngine.ShowPileForces)
			{
				FoundationEngine.DisplayMode = text;
				FoundationEngine.ShowPileForces = true;
			}
			else
			{
				FoundationEngine.ShowPileForces = false;
				FoundationEngine.DisplayMode = "Standard";
			}
			break;
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void JEUcVyP113B(object object_3)
	{
		if (object_3 is string foundationInspectorTab)
		{
			FoundationInspectorTab = foundationInspectorTab;
			DCkcHtDjxdb?.Invoke();
		}
	}

	[CompilerGenerated]
	private void lkRcVSJukhQ(object object_3)
	{
		switch (object_3 as string)
		{
		case "AutoRelease1P":
			FoundationEngine.AutoRelease1PPileCapMoments = !FoundationEngine.AutoRelease1PPileCapMoments;
			break;
		case "BeamBadges":
			FoundationEngine.ShowBeamMomentBadges = !FoundationEngine.ShowBeamMomentBadges;
			FoundationEngine.ShowBeamShearBadges = FoundationEngine.ShowBeamMomentBadges;
			break;
		case "Reactions":
			FoundationEngine.ShowColumnReactions = !FoundationEngine.ShowColumnReactions;
			break;
		case "BeamMoments":
			FoundationEngine.ShowBeamMoments = !FoundationEngine.ShowBeamMoments;
			if (!FoundationEngine.ShowBeamMoments)
			{
				if (FoundationEngine.DisplayMode == "Moments")
				{
					FoundationEngine.DisplayMode = "Standard";
				}
			}
			else
			{
				FoundationEngine.DisplayMode = "Moments";
				FoundationEngine.ShowBeamShears = false;
			}
			break;
		case "CapMoments":
			FoundationEngine.ShowCapMoments = !FoundationEngine.ShowCapMoments;
			break;
		case "PileCaps":
			FoundationEngine.ShowPileCaps = !FoundationEngine.ShowPileCaps;
			break;
		case "CapMesh":
			FoundationEngine.ShowCapMesh = !FoundationEngine.ShowCapMesh;
			break;
		case "TieBeams":
			FoundationEngine.ShowTieBeams = !FoundationEngine.ShowTieBeams;
			break;
		case "Piles":
			FoundationEngine.ShowPiles = !FoundationEngine.ShowPiles;
			break;
		case "Names":
			FoundationEngine.ShowNames = !FoundationEngine.ShowNames;
			break;
		case "CapStress":
			FoundationEngine.ShowCapStressContour = !FoundationEngine.ShowCapStressContour;
			break;
		case "Columns":
			FoundationEngine.ShowColumns = !FoundationEngine.ShowColumns;
			break;
		case "Grids":
			FoundationEngine.ShowGrids = !FoundationEngine.ShowGrids;
			break;
		case "BeamShears":
			FoundationEngine.ShowBeamShears = !FoundationEngine.ShowBeamShears;
			if (FoundationEngine.ShowBeamShears)
			{
				FoundationEngine.DisplayMode = "Shears";
				FoundationEngine.ShowBeamMoments = false;
			}
			else if (FoundationEngine.DisplayMode == "Shears" || FoundationEngine.DisplayMode == "BeamShears")
			{
				FoundationEngine.DisplayMode = "Standard";
			}
			break;
		case "PileForces":
			FoundationEngine.ShowPileForces = !FoundationEngine.ShowPileForces;
			break;
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void VrpcVWdx27A(object object_3)
	{
		FoundationEngine.ShowPileCaps = true;
		FoundationEngine.ShowPiles = true;
		FoundationEngine.ShowTieBeams = true;
		FoundationEngine.ShowColumns = true;
		FoundationEngine.ShowGrids = true;
		FoundationEngine.ShowCapMesh = true;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void R9lcV8WCqLT(object object_3)
	{
		FoundationEngine.ShowPileCaps = false;
		FoundationEngine.ShowPiles = false;
		FoundationEngine.ShowTieBeams = false;
		FoundationEngine.ShowColumns = false;
		FoundationEngine.ShowGrids = false;
		FoundationEngine.ShowCapMesh = false;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void BljcV5Kq0m8(object object_3)
	{
		FoundationEngine.BeamMomentScale = 1.0;
		FoundationEngine.BeamShearScale = 1.0;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void cKZcVuWixes(object object_3)
	{
		FoundationEngine.ShowCapStressContour = false;
		FoundationEngine.ShowBeamMoments = false;
		FoundationEngine.ShowBeamShears = false;
		FoundationEngine.ShowBeamMomentBadges = false;
		FoundationEngine.ShowBeamShearBadges = false;
		FoundationEngine.ShowPileForces = false;
		FoundationEngine.ShowCapMoments = false;
		FoundationEngine.ShowColumnReactions = false;
		FoundationEngine.ShowCapMesh = false;
		FoundationEngine.DisplayMode = "Standard";
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void TPycV1mj9fM(object object_3)
	{
		if (FoundationEngine.IsSolved)
		{
			FoundationDesignCalculator.pEuNqReugwy(FoundationEngine);
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void pLBcV70PNDA(object object_3)
	{
		FoundationEngine.XdXNvGO2aal();
		if (FoundationEngine.SelectedPileCap != null)
		{
			IsAligningCapEdge = true;
			AlignSelectedCap = FoundationEngine.SelectedPileCap;
			AlignCapEdgeStep = 1;
			AlignPickedEdge = null;
			AlignPickedEdgeLine = null;
			StatusMessage = "Can mep dai: Buoc 1 - Click vao CANH DAI MONG can can chinh tren Canvas.";
		}
		else
		{
			StatusMessage = "Vui long click chon 1 dai mong truoc khi bam Can mep.";
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void jGjcVOK6Vi9(object object_3)
	{
		IsAligningCapEdge = false;
		AlignCapEdgeStep = 0;
		AlignSelectedCap = null;
		AlignPickedEdge = null;
		AlignPickedEdgeLine = null;
		StatusMessage = "Da huy lenh can mep dai.";
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void NQOcVqq2OYp(object object_3)
	{
		try
		{
			FoundationEngine.A6oNvwSixJF(bool_36: true);
			if (FoundationEngine.AllBaseReactions.Count > 0)
			{
				FoundationDesignCalculator.ExENO4JcMCk(Engine, FoundationEngine);
				DCkcHtDjxdb?.Invoke();
			}
		}
		catch (Exception ex)
		{
			FoundationEngine.SummaryText = "Loi chon tat ca to hop: " + ex.Message;
		}
	}

	[CompilerGenerated]
	private void tvScVgq3Gtd(object object_3)
	{
		try
		{
			FoundationEngine.A6oNvwSixJF(bool_36: false);
			if (FoundationEngine.AllBaseReactions.Count > 0)
			{
				FoundationDesignCalculator.ExENO4JcMCk(Engine, FoundationEngine);
				DCkcHtDjxdb?.Invoke();
			}
		}
		catch (Exception ex)
		{
			FoundationEngine.SummaryText = "Loi bo chon to hop: " + ex.Message;
		}
	}

	[CompilerGenerated]
	private void NKtcVaqPR45(object object_3)
	{
		try
		{
			FoundationEngine.E3YNvQ4fmg5("ULS");
			if (FoundationEngine.AllBaseReactions.Count > 0)
			{
				FoundationDesignCalculator.ExENO4JcMCk(Engine, FoundationEngine);
				DCkcHtDjxdb?.Invoke();
			}
		}
		catch (Exception ex)
		{
			FoundationEngine.SummaryText = "Loi chon to hop ULS: " + ex.Message;
		}
	}

	[CompilerGenerated]
	private void V3OcVKIfStm(object object_3)
	{
		try
		{
			FoundationEngine.E3YNvQ4fmg5("SLS");
			if (FoundationEngine.AllBaseReactions.Count > 0)
			{
				FoundationDesignCalculator.ExENO4JcMCk(Engine, FoundationEngine);
				DCkcHtDjxdb?.Invoke();
			}
		}
		catch (Exception ex)
		{
			FoundationEngine.SummaryText = "Loi chon to hop SLS: " + ex.Message;
		}
	}

	[CompilerGenerated]
	private void RtccVEQtf6L(object object_3)
	{
		try
		{
			FoundationEngine.oeiNv6k6lKc();
			StatusMessage = "Da chon to hop mac dinh theo TCVN: ULS (thep/choc thung/truot/lat) va SLS (ap luc dat/do lun).";
		}
		catch (Exception ex)
		{
			FoundationEngine.SummaryText = "Loi chon to hop mac dinh TCVN: " + ex.Message;
		}
	}

	[CompilerGenerated]
	private void bagcV4OTTaq(object object_3)
	{
		try
		{
			FoundationEngine.KHBNvrETHN5(bool_36: true);
		}
		catch (Exception ex)
		{
			FoundationEngine.SummaryText = "Loi chon toan bo ULS: " + ex.Message;
		}
	}

	[CompilerGenerated]
	private void G0ccVocnl3A(object object_3)
	{
		try
		{
			FoundationEngine.KHBNvrETHN5(bool_36: false);
		}
		catch (Exception ex)
		{
			FoundationEngine.SummaryText = "Loi bo chon toan bo ULS: " + ex.Message;
		}
	}

	[CompilerGenerated]
	private void fPTcVkgxyIn(object object_3)
	{
		try
		{
			FoundationEngine.GNWNvXuW5We(bool_36: true);
		}
		catch (Exception ex)
		{
			FoundationEngine.SummaryText = "Loi chon toan bo SLS: " + ex.Message;
		}
	}

	[CompilerGenerated]
	private void EQOcVA2dBx5(object object_3)
	{
		try
		{
			FoundationEngine.GNWNvXuW5We(bool_36: false);
		}
		catch (Exception ex)
		{
			FoundationEngine.SummaryText = "Loi bo chon toan bo SLS: " + ex.Message;
		}
	}

	[CompilerGenerated]
	private void UCpcVF6mywk(object object_3)
	{
		YBZNYJ6Ib1v();
	}

	[CompilerGenerated]
	private void zQScVYU5Nf7(object object_3)
	{
		E2jNYREDjCa();
	}

	[CompilerGenerated]
	private void dYpcVdAYjlq()
	{
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void PBGcVpyO5nS(object object_3)
	{
		FoundationEngine.TWINv0B3XJc(bool_36: true);
	}

	[CompilerGenerated]
	private void cqvcVt3NWME(object object_3)
	{
		FoundationEngine.TWINv0B3XJc(bool_36: false);
	}

	[CompilerGenerated]
	private void KricVzE0sWV(object object_3)
	{
		HTAnalysisWindow? activeInstance = HTAnalysisWindow.ActiveInstance;
		if (activeInstance != null)
		{
			HtFemCanvas? canvas2D = activeInstance.Canvas2D;
			if (canvas2D == null)
			{
				if (activeInstance != null)
				{
					goto IL_0015;
				}
			}
			else
			{
				canvas2D.f0ncZbbjWlP();
				if (activeInstance != null)
				{
					goto IL_0015;
				}
			}
		}
		else if (activeInstance != null)
		{
			goto IL_0015;
		}
		goto IL_0022;
		IL_0015:
		activeInstance.Canvas3D?.BUFcJcqCXXq();
		goto IL_0022;
		IL_0022:
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void FwucnVPPU51(object object_3)
	{
		HtMaterialDefinitionDialog.PwncGqZntLm(this);
	}

	[CompilerGenerated]
	private void iNfcnn1A8U6(object object_3)
	{
		HtLoadCaseDefinitionDialog.MXOcBZNEgLj(this);
	}

	[CompilerGenerated]
	private void eYXcnsW2WNR(object object_3)
	{
		HtLoadComboDefinitionDialog.yr0cGVSh5qT(this);
	}

	[CompilerGenerated]
	private void W0wcnHtvenN(object object_3)
	{
		UjlNdDqALXr();
	}

	[CompilerGenerated]
	private void XH3cnUY0Iwm(object object_3)
	{
		RunAnalysis();
	}

	[CompilerGenerated]
	private void zMAcnLB18ge(object object_3)
	{
		Md9NYt60s7u();
	}

	[CompilerGenerated]
	private void qVUcnChqJoF(object object_3)
	{
		MnxNY1GcOK6();
	}

	[CompilerGenerated]
	private void oP4cnivjdCt(object object_3)
	{
		bV2NYzNihGQ();
	}

	[CompilerGenerated]
	private void aSocneJSoXm(object object_3)
	{
		ogRNdHUVnIw();
	}

	[CompilerGenerated]
	private void INkcnlaVqK2(object object_3)
	{
		ixENdUG0QCb();
	}

	[CompilerGenerated]
	private void GxIcnMK48Ub(object object_3)
	{
		ixENdUG0QCb();
	}

	[CompilerGenerated]
	private void drMcn9BUxYY(object object_3)
	{
		hKkNY8R2qxd();
	}

	[CompilerGenerated]
	private void AyacnxJQYZ6(object object_3)
	{
		zmGNY0vWJMd();
	}

	[CompilerGenerated]
	private void wk2cnmHJ8tk(object object_3)
	{
		PvMNY2WwRrl(object_3?.ToString());
	}

	[CompilerGenerated]
	private void hMWcnjdF93v(object object_3)
	{
		o0jNYf6TTLO(object_3?.ToString());
	}

	[CompilerGenerated]
	private void iAPcnN5mKw2(object object_3)
	{
		if (CurrentCombos == null)
		{
			return;
		}
		foreach (LoadComboItem currentCombo in CurrentCombos)
		{
			currentCombo.IsSelected = true;
		}
		OnPropertyChanged("CurrentSelectedComboCount");
	}

	[CompilerGenerated]
	private void DT7cncK5tII(object object_3)
	{
		if (CurrentCombos == null)
		{
			return;
		}
		foreach (LoadComboItem currentCombo in CurrentCombos)
		{
			currentCombo.IsSelected = false;
		}
		OnPropertyChanged("CurrentSelectedComboCount");
	}

	[CompilerGenerated]
	private void IMQcnT3OV6b(object object_3)
	{
		if (object_3 is string text && !string.IsNullOrEmpty(text))
		{
			CurrentDesignElement = text;
		}
	}

	[CompilerGenerated]
	private void wEdcn3PBDnk(object object_3)
	{
		if (object_3 is string text && !string.IsNullOrEmpty(text))
		{
			CurrentLimitState = text;
		}
	}

	[CompilerGenerated]
	private void w3QcnZMbBmP(object object_3)
	{
		g29NYIBr4xc();
	}

	[CompilerGenerated]
	private void GtDcnP6Ryjs(object object_3)
	{
		foreach (LoadComboItem columnDesignCombo in ColumnDesignCombos)
		{
			columnDesignCombo.IsSelected = true;
		}
	}

	[CompilerGenerated]
	private void FcfcnRGyycK(object object_3)
	{
		foreach (LoadComboItem columnDesignCombo in ColumnDesignCombos)
		{
			columnDesignCombo.IsSelected = false;
		}
	}

	[CompilerGenerated]
	private void rywcnJDGFRq(object object_3)
	{
		sFSNYyS2oam();
	}

	[CompilerGenerated]
	private void krEcnDbhAda(object object_3)
	{
		tNFNYSIVRNX();
	}

	[CompilerGenerated]
	private void eL4cnb6im2O(object object_3)
	{
		JfVNdjcGoVL();
	}

	[CompilerGenerated]
	private void ztTcnvjSGoO(object object_3)
	{
		pT3NdNHxvAP();
	}

	[CompilerGenerated]
	private void OEUcnBBSikl(object object_3)
	{
		bVCNp7TbXP8();
	}

	[CompilerGenerated]
	private void dbqcnGOQUZU(object object_3)
	{
		ImdNYWotlnj();
	}

	[CompilerGenerated]
	private void UZ1cnhMGMdt(object object_3)
	{
		bGeNdcEGg2s();
	}

	[CompilerGenerated]
	private void a0Ncnw4MFP9(object object_3)
	{
		CZsNdT5LIaM();
	}

	[CompilerGenerated]
	private void Qp3cnQTBD7W(object object_3)
	{
		pbnNd3CEjmU(object_3 as SlabStripDesignResult);
	}

	[CompilerGenerated]
	private void ci6cn6ZBFKq(object object_3)
	{
		s1wNdZ6R8Fm();
	}

	[CompilerGenerated]
	private void DofcnrbADlI(object object_3)
	{
		YAvNYQGuKvv();
	}

	[CompilerGenerated]
	private void ULBcnXMJ8Hk(object object_3)
	{
		StatusMessage = "Da chuyen du lieu thep sang module Detailing.";
	}

	[CompilerGenerated]
	private void Owicn0DTtwE(object object_3)
	{
		cHCNpQt87XD();
	}

	[CompilerGenerated]
	private void SmRcn2dBUde(object object_3)
	{
		StatusMessage = "Chuc nang xuat .e2k da ngung ho tro de tranh sai lech mo hinh. Vui long dung nut 'Exp ETABS' de day truc tiep sang ETABS OAPI.";
	}

	[CompilerGenerated]
	private void Th5cnfwmVOl(object object_3)
	{
		Cursor overrideCursor = Mouse.OverrideCursor;
		try
		{
			Mouse.OverrideCursor = Cursors.Wait;
			StatusMessage = "Dang day mo hinh sang ETABS...";
			HtMaterialDefinition? selectedBeamMaterial = SelectedBeamMaterial;
			object obj;
			if (selectedBeamMaterial == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedBeamMaterial.Name;
				if (obj != null)
				{
					goto IL_002e;
				}
			}
			obj = "B25";
			goto IL_002e;
			IL_002e:
			string string_ = (string)obj;
			if (EtabsE2kExporter.UVCNEaeVjx1(Engine, out var string_2, string_))
			{
				StatusMessage = string_2;
			}
			else
			{
				StatusMessage = string_2;
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi xuat ETABS: " + ex.Message;
		}
		finally
		{
			Mouse.OverrideCursor = overrideCursor;
		}
	}

	[CompilerGenerated]
	private void QBDcnIT4RyQ(object object_3)
	{
		Cursor overrideCursor = Mouse.OverrideCursor;
		try
		{
			Mouse.OverrideCursor = Cursors.Wait;
			StatusMessage = "Dang day mo hinh sang Autodesk Robot...";
			if (!HTAnalysisRobotModelExporter.X6dN437p0Yy(Engine, out var string_))
			{
				StatusMessage = string_;
			}
			else
			{
				StatusMessage = string_;
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi xuat Robot: " + ex.Message;
		}
		finally
		{
			Mouse.OverrideCursor = overrideCursor;
		}
	}

	[CompilerGenerated]
	private void EyWcnyAXPcy(object object_3)
	{
		k4oNp0aiXg5();
	}

	[CompilerGenerated]
	private void KfecnSRdLlQ(object object_3)
	{
		if (!IsRightInspectorOpen)
		{
			IsRightInspectorOpen = true;
			if (SelectedRightTab == "properties")
			{
				SelectedRightTab = "elements";
			}
		}
		else if (!(SelectedRightTab == "properties"))
		{
			IsRightInspectorOpen = false;
		}
		else
		{
			SelectedRightTab = "elements";
		}
	}

	[CompilerGenerated]
	private void j4vcnW7mL6K(object object_3)
	{
		IsRightInspectorOpen = true;
		if (SelectedRightTab == "properties")
		{
			SelectedRightTab = "elements";
		}
	}

	[CompilerGenerated]
	private void UPEcn8IgQWy(object object_3)
	{
		IsRightInspectorOpen = false;
	}

	[CompilerGenerated]
	private void yF1cn5BSXTy(object object_3)
	{
		IsRightInspectorOpen = true;
		if (int.TryParse(object_3?.ToString(), out var result))
		{
			DisplayOptionsTabIndex = result;
		}
		else
		{
			if (!(object_3 is string text))
			{
				return;
			}
			if (!text.Equals("elements", StringComparison.OrdinalIgnoreCase))
			{
				if (!text.Equals("loads", StringComparison.OrdinalIgnoreCase))
				{
					if (text.Equals("forces", StringComparison.OrdinalIgnoreCase))
					{
						DisplayOptionsTabIndex = 2;
					}
					else if (text.Equals("rebar", StringComparison.OrdinalIgnoreCase))
					{
						DisplayOptionsTabIndex = 3;
					}
				}
				else
				{
					DisplayOptionsTabIndex = 1;
				}
			}
			else
			{
				DisplayOptionsTabIndex = 0;
			}
		}
	}

	[CompilerGenerated]
	private void V43cnu6qpAs(object object_3)
	{
		IsShowDesignStrips = true;
		Engine.q4LN5f4Cs1Y(ActiveStory);
		DCkcHtDjxdb?.Invoke();
		StatusMessage = $"Da tu dong sinh {Enumerable.Count(Engine.DesignStrips, (SlabDesignStrip slabDesignStrip_1) => slabDesignStrip_1.Story == ActiveStory)} dai Design Strip (rong 1m o giua moi o san) cho tang.";
	}

	[CompilerGenerated]
	private bool b7mcn1DaDu9(SlabDesignStrip slabDesignStrip_1)
	{
		return slabDesignStrip_1.Story == ActiveStory;
	}

	[CompilerGenerated]
	private void EuFcn7wla9b(object object_3)
	{
		ActiveTool = "drawStrip";
		IsShowDesignStrips = true;
		StatusMessage = "Che do ve Strip thu cong: Click 2 diem tren mat bang de tao dai Strip (Chuot phai de thoat).";
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void DdAcnOwFFBi(object object_3)
	{
		Engine.DesignStrips.RemoveAll((SlabDesignStrip slabDesignStrip_1) => slabDesignStrip_1.Story == ActiveStory);
		DCkcHtDjxdb?.Invoke();
		StatusMessage = "Da xoa tat ca dai Design Strip cua tang.";
	}

	[CompilerGenerated]
	private bool xj9cnqoCZO5(SlabDesignStrip slabDesignStrip_1)
	{
		return slabDesignStrip_1.Story == ActiveStory;
	}

	[CompilerGenerated]
	private void qHVcngPi5TR(object object_3)
	{
		IsShowDesignStrips = !IsShowDesignStrips;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void hwqcnaxZrwA(object object_3)
	{
		IsShowStripForces = !IsShowStripForces;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void XT7cnKrNXYx(object object_3)
	{
		ShowTopRebar = !ShowTopRebar;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void A4UcnEycsEA(object object_3)
	{
		ShowBotRebar = !ShowBotRebar;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void fh4cn4XcslG(object object_3)
	{
		ShowStirrup = !ShowStirrup;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void LC6cnoIBRUk(object object_3)
	{
		ShowRebarArea = !ShowRebarArea;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void Mh8cnksQqWq(object object_3)
	{
		EeTcx4BCqk8 = true;
		g0YceZNwS4u = true;
		lWTcm9sVI78 = true;
		OtbcxoQxv8u = true;
		zPfce3NhqPa = true;
		o7vcmMK7g8U = true;
		B5QcxkUenVr = true;
		eaVcePOEcOS = true;
		eflcxA0Idx0 = true;
		AdHcm6t9tTR = true;
		E7McmrgYpP2 = true;
		JYWc91qquaK = true;
		dhuclhTQp4x = true;
		ksmclwXamWD = true;
		eOIcl6eJrlu = true;
		bl9clr3XhaI = true;
		CElclXa6mbY = true;
		Cxdcl0SCEnG = true;
		Bn6c9uKPWBv = true;
		n2scxaaGMaL = true;
		zKmc9SqNtAW = true;
		FoundationEngine.ShowPileCaps = true;
		FoundationEngine.ShowPiles = true;
		FoundationEngine.ShowTieBeams = true;
		FoundationEngine.ShowColumns = true;
		FoundationEngine.ShowGrids = true;
		FoundationEngine.ShowCapMesh = true;
		OnPropertyChanged("IsShowColumns");
		OnPropertyChanged("IsShowColumnSections");
		OnPropertyChanged("IsShowColumnLabels");
		OnPropertyChanged("IsShowBeams");
		OnPropertyChanged("IsShowBeamSections");
		OnPropertyChanged("IsShowBeamLabels");
		OnPropertyChanged("IsShowSlabs");
		OnPropertyChanged("IsShowSlabSections");
		OnPropertyChanged("IsShowGrids");
		OnPropertyChanged("IsShowSupports");
		OnPropertyChanged("IsShowNodes");
		OnPropertyChanged("IsShowFemMesh");
		OnPropertyChanged("IsShowLoads");
		OnPropertyChanged("IsShowLoadValues");
		OnPropertyChanged("IsShowLineLoads");
		OnPropertyChanged("IsShowAreaLoads");
		OnPropertyChanged("IsShowPointLoads");
		OnPropertyChanged("IsShowWindLoads");
		OnPropertyChanged("IsShowForces");
		OnPropertyChanged("IsShowValues");
		OnPropertyChanged("IsFillDiagram");
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void ohocnAO6MEE(object object_3)
	{
		FoundationEngine.ShowPileCaps = false;
		FoundationEngine.ShowPiles = false;
		FoundationEngine.ShowTieBeams = false;
		FoundationEngine.ShowColumns = false;
		FoundationEngine.ShowGrids = false;
		FoundationEngine.ShowCapMesh = false;
		g0YceZNwS4u = false;
		lWTcm9sVI78 = false;
		zPfce3NhqPa = false;
		o7vcmMK7g8U = false;
		eaVcePOEcOS = false;
		E7McmrgYpP2 = false;
		JYWc91qquaK = false;
		ksmclwXamWD = false;
		n2scxaaGMaL = false;
		VYHcmCK6Ugs = false;
		HbbcmisXhMW = false;
		g7YcmeBFDNN = false;
		buoclQxLFP1 = false;
		OnPropertyChanged("IsShowColumnSections");
		OnPropertyChanged("IsShowColumnLabels");
		OnPropertyChanged("IsShowBeamSections");
		OnPropertyChanged("IsShowBeamLabels");
		OnPropertyChanged("IsShowSlabSections");
		OnPropertyChanged("IsShowNodes");
		OnPropertyChanged("IsShowFemMesh");
		OnPropertyChanged("IsShowLoadValues");
		OnPropertyChanged("IsShowValues");
		OnPropertyChanged("IsShowBeamLocalAxes");
		OnPropertyChanged("IsShowColumnLocalAxes");
		OnPropertyChanged("IsShowSlabLocalAxes");
		OnPropertyChanged("IsShowWallLocalAxes");
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void XPccnFg8tyd(object object_3)
	{
		EeTcx4BCqk8 = true;
		g0YceZNwS4u = true;
		lWTcm9sVI78 = false;
		OtbcxoQxv8u = true;
		zPfce3NhqPa = true;
		o7vcmMK7g8U = false;
		B5QcxkUenVr = true;
		eaVcePOEcOS = true;
		eflcxA0Idx0 = true;
		AdHcm6t9tTR = true;
		E7McmrgYpP2 = true;
		JYWc91qquaK = false;
		dhuclhTQp4x = true;
		ksmclwXamWD = false;
		eOIcl6eJrlu = true;
		bl9clr3XhaI = true;
		CElclXa6mbY = true;
		Cxdcl0SCEnG = true;
		Bn6c9uKPWBv = false;
		zKmc9SqNtAW = true;
		n2scxaaGMaL = false;
		cOHcU9BG57m = true;
		A8GcUMBUWeJ = true;
		Uv8cxKQObEE = 1.0;
		Uigc9yUALnR = 0.55;
		OnPropertyChanged("IsShowColumns");
		OnPropertyChanged("IsShowColumnSections");
		OnPropertyChanged("IsShowColumnLabels");
		OnPropertyChanged("IsShowBeams");
		OnPropertyChanged("IsShowBeamSections");
		OnPropertyChanged("IsShowBeamLabels");
		OnPropertyChanged("IsShowSlabs");
		OnPropertyChanged("IsShowSlabSections");
		OnPropertyChanged("IsShowGrids");
		OnPropertyChanged("IsShowSupports");
		OnPropertyChanged("IsShowNodes");
		OnPropertyChanged("IsShowFemMesh");
		OnPropertyChanged("IsShowLoads");
		OnPropertyChanged("IsShowLoadValues");
		OnPropertyChanged("IsShowLineLoads");
		OnPropertyChanged("IsShowAreaLoads");
		OnPropertyChanged("IsShowPointLoads");
		OnPropertyChanged("IsShowWindLoads");
		OnPropertyChanged("IsShowForces");
		OnPropertyChanged("IsFillDiagram");
		OnPropertyChanged("IsShowValues");
		OnPropertyChanged("IsDistinguishSigns");
		OnPropertyChanged("IsFilterSmallValues");
		OnPropertyChanged("MinDisplayThreshold");
		OnPropertyChanged("DiagramScale");
		OnPropertyChanged("DiagramScaleDisplay");
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void uplcnYIygxQ(object object_3)
	{
		try
		{
			if (Engine == null)
			{
				StatusMessage = "Mo hinh chua duoc khoi tao.";
				return;
			}
			if (Engine.FemModel == null)
			{
				HtFemAnalysisRunner.AwFN5nfovyq(Engine);
			}
			int value = HtFemAnalysisRunner.oQtN5eTGKyn(Engine);
			List<HtBeam> list = Engine.Beams.Where((HtBeam b) => b.N1 != null && b.N2 != null && new HtVec(b.N2.X - b.N1.X, b.N2.Y - b.N1.Y, b.N2.Z - b.N1.Z).Length < 0.1).ToList();
			List<HtColumn> list2 = Engine.Columns.Where((HtColumn c) => c.NBot != null && c.NTop != null && new HtVec(c.NTop.X - c.NBot.X, c.NTop.Y - c.NBot.Y, c.NTop.Z - c.NBot.Z).Length < 0.1).ToList();
			int num = 0;
			for (int num2 = 0; num2 < Engine.Beams.Count; num2++)
			{
				HtBeam htBeam = Engine.Beams[num2];
				if (htBeam.N1 == null || htBeam.N2 == null)
				{
					continue;
				}
				for (int num3 = num2 + 1; num3 < Engine.Beams.Count; num3++)
				{
					HtBeam htBeam2 = Engine.Beams[num3];
					if (htBeam2.N1 != null && htBeam2.N2 != null && htBeam.Story == htBeam2.Story && ((Math.Abs(htBeam.N1.X - htBeam2.N1.X) < 0.05 && Math.Abs(htBeam.N1.Y - htBeam2.N1.Y) < 0.05 && Math.Abs(htBeam.N2.X - htBeam2.N2.X) < 0.05 && !(Math.Abs(htBeam.N2.Y - htBeam2.N2.Y) >= 0.05)) || (Math.Abs(htBeam.N1.X - htBeam2.N2.X) < 0.05 && Math.Abs(htBeam.N1.Y - htBeam2.N2.Y) < 0.05 && Math.Abs(htBeam.N2.X - htBeam2.N1.X) < 0.05 && Math.Abs(htBeam.N2.Y - htBeam2.N1.Y) < 0.05)))
					{
						num++;
					}
				}
			}
			List<string> list3 = new List<string>();
			if (list.Count > 0)
			{
				list3.Add($"{list.Count} dam ngan <0.1m");
			}
			if (list2.Count > 0)
			{
				list3.Add($"{list2.Count} cot ngan <0.1m");
			}
			if (num > 0)
			{
				list3.Add($"{num} cap dam trung vi tri");
			}
			if (list3.Count <= 0)
			{
				StatusMessage = $"Kiem tra mo hinh HOAN TAT: {Engine.Columns.Count} cot, {Engine.Beams.Count} dam, {Engine.Slabs.Count} san. 100% ({value}) chan cot day da ngam cung 6 DOF. Mo hinh hop le san sang giai!";
			}
			else
			{
				StatusMessage = $"Kiem tra mo hinh: {Engine.Columns.Count} cot, {Engine.Beams.Count} dam, {Engine.Slabs.Count} san. Da ngam {value} chan cot. CANH BAO: {string.Join(", ", list3)}.";
			}
			DCkcHtDjxdb?.Invoke();
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi kiem tra mo hinh: " + ex.Message;
		}
	}

	[CompilerGenerated]
	private void Gitcnd770WH(object object_3)
	{
		RunAnalysis();
		ActiveModule = 5;
		DisplayMode = "M3";
		if (Engine.FemModel != null && !AccuracySummary.Contains("Chưa có kết quả FEM"))
		{
			StatusMessage = "Da giai FEM thanh cong cho to hop '" + A2oclPX9UJK + "'. Chuyen sang Module 5: Xem bieu do noi luc.";
		}
	}

	[CompilerGenerated]
	private void v5mcnpgaFhO(object object_3)
	{
		IsShowBeamSections = !IsShowBeamSections;
	}

	[CompilerGenerated]
	private void BdgcntkEtgP(object object_3)
	{
		IsShowBeamLabels = !IsShowBeamLabels;
	}

	[CompilerGenerated]
	private void hr0cnzmIo8S(object object_3)
	{
		IsShowColumnSections = !IsShowColumnSections;
	}

	[CompilerGenerated]
	private void WB1csVin2Hw(object object_3)
	{
		IsShowColumnLabels = !IsShowColumnLabels;
	}

	[CompilerGenerated]
	private void NUlcsnuRdTG(object object_3)
	{
		IsShowSlabSections = !IsShowSlabSections;
	}

	[CompilerGenerated]
	private void FkBcsshxJce(object object_3)
	{
		IsGroupColumnsByElevation = !IsGroupColumnsByElevation;
	}

	[CompilerGenerated]
	private void bS3csHbh2kq(object object_3)
	{
		x6FNFqhOBFo();
	}

	[CompilerGenerated]
	private void cttcsU7Hpne(object object_3)
	{
		IsShowColumnRebar = !IsShowColumnRebar;
	}

	[CompilerGenerated]
	private void AoRcsL66Oqn(object object_3)
	{
		IsShowColumnAs = !IsShowColumnAs;
	}

	[CompilerGenerated]
	private void LawcsCK8whJ(object object_3)
	{
		IsShowColumnFs = !IsShowColumnFs;
	}

	[CompilerGenerated]
	private void SPncsinPkq0(object object_3)
	{
		IsShowBeamRebar = !IsShowBeamRebar;
		if (IsModule8Foundation || IsModule9StripFooting)
		{
			FoundationEngine.DisplayMode = ((!IsShowBeamRebar) ? "Standard" : "Rebar");
		}
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void M5ocse8tWFP(object object_3)
	{
		IsShowLoads = !IsShowLoads;
	}

	[CompilerGenerated]
	private void saNcslLdb2K(object object_3)
	{
		IsShowLoadValues = !IsShowLoadValues;
	}

	[CompilerGenerated]
	private void KWPcsMv6rqh(object object_3)
	{
		IsShowForces = !IsShowForces;
	}

	[CompilerGenerated]
	private void NBMcs9KLRmb(object object_3)
	{
		h31hwyQkiks();
	}

	[CompilerGenerated]
	private void vN8csx3LeN6(object object_3)
	{
		ee7NdqKXADn();
	}

	[CompilerGenerated]
	private void zTNcsmMFoB0(object object_3)
	{
		jMoNdKeVjjx();
	}

	[CompilerGenerated]
	private void UgPcsj5H4fj(object object_3)
	{
		rTxNdEZmZAC((object_3 as HtRevitLoadCombination) ?? SelectedCombo);
	}

	[CompilerGenerated]
	private void jmkcsNShlPO(object object_3)
	{
		tlTNpd9FtkS();
	}

	[CompilerGenerated]
	private bool oUXcscjWeNJ(object object_3)
	{
		return HasAnySelection;
	}

	[CompilerGenerated]
	private void YTMcsT6nllG(object object_3)
	{
		ModelMode = "blank";
		FMQNFORegLw();
	}

	[CompilerGenerated]
	private void y4lcs3cUTOx(object object_3)
	{
		jsxNptdmIPt();
	}

	[CompilerGenerated]
	private void StWcsZWITMi(object object_3)
	{
		CaseType = ((!(CaseType == "combo")) ? "combo" : "load");
	}

	[CompilerGenerated]
	private void os7csPiKt9q(object object_3)
	{
		if (object_3 is HtRevitLoadCase htRevitLoadCase_)
		{
			pvNNdFX02Kc(htRevitLoadCase_);
		}
	}

	[CompilerGenerated]
	private void mQBcsRqbTdq(object object_3)
	{
		IsShowNodes = !IsShowNodes;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void FZgcsJVadne(object object_3)
	{
		IsShowFemMesh = !IsShowFemMesh;
		FoundationEngine.ShowCapMesh = IsShowFemMesh;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void YmUcsDSXEJ1(object object_3)
	{
		IsShowSupports = !IsShowSupports;
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void vHxcsb6YBeC(object object_3)
	{
		nZENpGydBg5();
	}

	[CompilerGenerated]
	private void uOHcsvfewpj(object object_3)
	{
		QLZNpbMN2Jd();
	}

	[CompilerGenerated]
	private void rHdcsBJ0MHA(object object_3)
	{
		DXgNtLYZCos();
	}

	[CompilerGenerated]
	private void r1kcsGTZgBk(object object_3)
	{
		lIoNFFFu6QE();
	}

	[CompilerGenerated]
	private void wnxcsh31rnR(object object_3)
	{
		OQFNdWhaJ4J();
	}

	[CompilerGenerated]
	private void CAIcswUoTXb(object object_3)
	{
		AAxNpHxYSMJ();
	}

	[CompilerGenerated]
	private void pE8csQBHoQo(object object_3)
	{
		F1XNpMQx4CC();
	}

	[CompilerGenerated]
	private void sRIcs6xdIJr(object object_3)
	{
		xqwNp9npV6D();
	}

	[CompilerGenerated]
	private void m5Xcsr4W5xY(object object_3)
	{
		GSVNpx96SJx();
	}

	[CompilerGenerated]
	private void K5ecsXLIt2b(object object_3)
	{
		mVUNpmT3OcX();
	}

	[CompilerGenerated]
	private void bERcs0CKXe7(object object_3)
	{
		KaONpjHrcnm();
	}

	[CompilerGenerated]
	private void bwxcs2iSloq(object object_3)
	{
		kAANpNmy0Vx();
	}

	[CompilerGenerated]
	private void bSJcsfH6VpA(object object_3)
	{
		twXNpLgfpSM(object_3 as string);
	}

	[CompilerGenerated]
	private void uq6csI71sli(object object_3)
	{
		vT0NpCR6Gg4();
	}

	[CompilerGenerated]
	private void WRecsyO53ou(object object_3)
	{
		rIINpi8m7bF();
	}

	[CompilerGenerated]
	private void GfpcsSFAiVk(object object_3)
	{
		uX5NpepRwVu(object_3 as string);
	}

	[CompilerGenerated]
	private void aaGcsWbbjr6(object object_3)
	{
		JB3Nplg2Lu4();
	}

	[CompilerGenerated]
	private void WQ3cs8aF6vT(object object_3)
	{
		i1fNpUKsrVh();
	}

	[CompilerGenerated]
	private void Nsscs5Xpisg(object object_3)
	{
		pTsNdpoJiSZ();
	}

	[CompilerGenerated]
	private void tjwcsuQOH3R(object object_3)
	{
		tCqhw5ShKHH();
	}

	[CompilerGenerated]
	private void IfCcs1Aqo7m(object object_3)
	{
		RHThwuH2nq0();
	}

	[CompilerGenerated]
	private bool ygics7uT2d9(object object_3)
	{
		return SelectedDisplayLoadCase != null;
	}

	[CompilerGenerated]
	private void jJPcsOnCdyj(object object_3)
	{
		eB6Nda9RZne();
	}

	[CompilerGenerated]
	private void lERcsqvlE7p(object object_3)
	{
		gtjNtmOGkb2();
	}

	[CompilerGenerated]
	private void hiIcsgPoDHV(object object_3)
	{
		PAlNtjCuU8J();
	}

	[CompilerGenerated]
	private void uyXcsaf8gGN(object object_3)
	{
		SjmNtNxa8oX();
	}

	[CompilerGenerated]
	private void naLcsKyCk8V(object object_3)
	{
		IsStairLoadCalculatorVisible = !IsStairLoadCalculatorVisible;
	}

	[CompilerGenerated]
	private void igkcsEGQqmT(object object_3)
	{
		Ci9Npc7PkvC();
	}

	[CompilerGenerated]
	private void kq0cs4l403x(object object_3)
	{
		Undo();
	}

	[CompilerGenerated]
	private bool XmZcsoy1wwf(object object_3)
	{
		return CanUndo;
	}

	[CompilerGenerated]
	private void tllcsk9YcQQ(object object_3)
	{
		Redo();
	}

	[CompilerGenerated]
	private bool Kc9csAklB9g(object object_3)
	{
		return CanRedo;
	}

	[CompilerGenerated]
	private void fu2csFTBCEP(object object_3)
	{
		DjXNFAmUYbi();
	}

	[CompilerGenerated]
	private void v4lcsYK9gQ1(object object_3)
	{
		rmgNd1XEyT9();
	}

	[CompilerGenerated]
	private void EmTcsddc3B4(object object_3)
	{
		wgeNdOQeH1M();
	}

	[CompilerGenerated]
	private void fvRcsp9gbrv(object object_3)
	{
		hS9Nd7GppS2();
	}

	[CompilerGenerated]
	private void jQLcstAKPNV(object? sender, EventArgs e)
	{
		zy8cU316Om5 = null;
		IsSpreadsheetDetached = false;
	}

	[CompilerGenerated]
	private void z69cszG38Oc(object object_3)
	{
		CWdNYlU1hYQ();
	}

	[CompilerGenerated]
	private void biHcHVyyrf8(object? sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged("IsFoundationSingleFootingSectionVisible");
		OnPropertyChanged("IsFoundationSingleFootingSelectedVisible");
		OnPropertyChanged("FoundationWorkspaceSummary");
	}

	[CompilerGenerated]
	private void HsmcHnxIEb9(FoundationWorkspace foundationWorkspace_4)
	{
		foundationWorkspace_4.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			OnPropertyChanged("SelectionCountSummary");
			OnPropertyChanged("IsFoundationPileCapSectionVisible");
			OnPropertyChanged("IsFoundationStripConfigSectionVisible");
			OnPropertyChanged("IsFoundationStripSelectedVisible");
			OnPropertyChanged("IsFoundationSingleFootingSectionVisible");
			OnPropertyChanged("IsFoundationSingleFootingSelectedVisible");
			OnPropertyChanged("FoundationWorkspaceSummary");
			OnPropertyChanged("FoundationEngine");
			DCkcHtDjxdb?.Invoke();
		};
		foundationWorkspace_4.RequestRedraw += () =>
		{
			DCkcHtDjxdb?.Invoke();
		};
	}

	[CompilerGenerated]
	private void dbAcHsv7Zws(object? sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged("SelectionCountSummary");
		OnPropertyChanged("IsFoundationPileCapSectionVisible");
		OnPropertyChanged("IsFoundationStripConfigSectionVisible");
		OnPropertyChanged("IsFoundationStripSelectedVisible");
		OnPropertyChanged("IsFoundationSingleFootingSectionVisible");
		OnPropertyChanged("IsFoundationSingleFootingSelectedVisible");
		OnPropertyChanged("FoundationWorkspaceSummary");
		OnPropertyChanged("FoundationEngine");
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void i1mcHH8XqWo()
	{
		DCkcHtDjxdb?.Invoke();
	}

	[CompilerGenerated]
	private void odKcHUNbsi2(object? sender, EventArgs e)
	{
		HdVcCy4WV95 = null;
	}

	[CompilerGenerated]
	private void QKwcHLmefrV(object object_3)
	{
		IsColumnShowBothStations = !IsColumnShowBothStations;
	}

	[CompilerGenerated]
	private void JOxcHCaOURZ(object object_3)
	{
		NTBNYpWn6SB();
	}

	[CompilerGenerated]
	private void zOUcHi8Z5of(object object_3)
	{
		QKhNYXlNFYa();
	}

	[CompilerGenerated]
	private void fVscHePPw4S(object object_3)
	{
		if (object_3 is string text && !string.IsNullOrEmpty(text))
		{
			MappingDetailTab = text;
		}
	}

	[CompilerGenerated]
	private void UWBcHl7EnGW(object object_3)
	{
		Ef5NdedNF39();
	}

	[CompilerGenerated]
	private void TBacHMK8AwP(object object_3)
	{
		NONNdMXFJj9();
	}

	[CompilerGenerated]
	private bool xvycH9B74wG(object object_3)
	{
		return (object_3 as DesignSummaryRow)?.ElementType.Equals(IjyciJ06QpC, StringComparison.OrdinalIgnoreCase) ?? false;
	}

	[CompilerGenerated]
	private bool xAIcHxAeFx6(object object_3)
	{
		ColumnDesignRow Ua2GIzVM1jk = object_3 as ColumnDesignRow;
		string value;
		object obj;
		if (Ua2GIzVM1jk != null)
		{
			if (string.IsNullOrEmpty(FilterRebarStory) || !(FilterRebarStory != "Tất cả tầng"))
			{
				goto IL_0040;
			}
			value = $"Tầng {Ua2GIzVM1jk.Story}";
			HtLevel? htLevel = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == Ua2GIzVM1jk.Story);
			if (htLevel == null)
			{
				obj = null;
			}
			else
			{
				obj = htLevel.Name;
				if (obj != null)
				{
					goto IL_020a;
				}
			}
			obj = "";
			goto IL_020a;
		}
		return false;
		IL_020a:
		string value2 = (string)obj;
		if (!FilterRebarStory.Equals(value, StringComparison.OrdinalIgnoreCase) && !FilterRebarStory.Equals(Ua2GIzVM1jk.Story.ToString(), StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(value2) || !FilterRebarStory.Equals(value2, StringComparison.OrdinalIgnoreCase)))
		{
			return false;
		}
		goto IL_0040;
		IL_0040:
		if (!string.IsNullOrEmpty(FilterRebarStatus) && FilterRebarStatus != "Tất cả trạng thái")
		{
			if (FilterRebarStatus == "PASS" && Ua2GIzVM1jk.Status != "PASS")
			{
				return false;
			}
			if (FilterRebarStatus.Contains("CHƯA ĐẠT") && Ua2GIzVM1jk.Status == "PASS")
			{
				return false;
			}
		}
		if (!string.IsNullOrWhiteSpace(FilterRebarSearchText))
		{
			string value3 = FilterRebarSearchText.Trim();
			if ((string.IsNullOrEmpty(Ua2GIzVM1jk.GroupName) || Ua2GIzVM1jk.GroupName.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(Ua2GIzVM1jk.ElementName) || Ua2GIzVM1jk.ElementName.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(Ua2GIzVM1jk.Section) || Ua2GIzVM1jk.Section.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(Ua2GIzVM1jk.GoverningCombo) || Ua2GIzVM1jk.GoverningCombo.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(Ua2GIzVM1jk.RebarChosenCol) || Ua2GIzVM1jk.RebarChosenCol.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0))
			{
				return false;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private bool nifcHm6c1gO(object object_3)
	{
		BeamDesignRow bhfGynTJ3U2 = object_3 as BeamDesignRow;
		if (bhfGynTJ3U2 == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(FilterBeamType) && FilterBeamType != "TẤT CẢ")
		{
			if (FilterBeamType.Equals("DẦM KHUNG", StringComparison.OrdinalIgnoreCase) && bhfGynTJ3U2.BeamType != "DẦM KHUNG")
			{
				return false;
			}
			if (FilterBeamType.Equals("DẦM MÓNG", StringComparison.OrdinalIgnoreCase) && bhfGynTJ3U2.BeamType != "DẦM MÓNG" && bhfGynTJ3U2.BeamType != "MÓNG BĂNG")
			{
				return false;
			}
		}
		if (string.IsNullOrEmpty(FilterRebarStory) || !(FilterRebarStory != "Tất cả tầng"))
		{
			goto IL_0059;
		}
		string value = $"Tầng {bhfGynTJ3U2.Story}";
		HtLevel? htLevel = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == bhfGynTJ3U2.Story);
		object obj;
		if (htLevel == null)
		{
			obj = null;
		}
		else
		{
			obj = htLevel.Name;
			if (obj != null)
			{
				goto IL_031c;
			}
		}
		obj = "";
		goto IL_031c;
		IL_0059:
		if (!string.IsNullOrEmpty(FilterRebarStatus) && FilterRebarStatus != "Tất cả trạng thái")
		{
			if (FilterRebarStatus == "PASS" && bhfGynTJ3U2.Status != "PASS")
			{
				return false;
			}
			if (FilterRebarStatus.Contains("CHƯA ĐẠT") && bhfGynTJ3U2.Status == "PASS")
			{
				return false;
			}
		}
		if (!string.IsNullOrWhiteSpace(FilterRebarSearchText))
		{
			string value2 = FilterRebarSearchText.Trim();
			if ((string.IsNullOrEmpty(bhfGynTJ3U2.GroupName) || bhfGynTJ3U2.GroupName.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.ElementName) || bhfGynTJ3U2.ElementName.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.Section) || bhfGynTJ3U2.Section.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.BeamType) || bhfGynTJ3U2.BeamType.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.GoverningCombo) || bhfGynTJ3U2.GoverningCombo.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.TopRebarDisplay) || bhfGynTJ3U2.TopRebarDisplay.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(bhfGynTJ3U2.BotRebarDisplay) || bhfGynTJ3U2.BotRebarDisplay.IndexOf(value2, StringComparison.OrdinalIgnoreCase) < 0))
			{
				return false;
			}
		}
		return true;
		IL_031c:
		string value3 = (string)obj;
		if (!FilterRebarStory.Equals(value, StringComparison.OrdinalIgnoreCase) && !FilterRebarStory.Equals(bhfGynTJ3U2.Story.ToString(), StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(value3) || !FilterRebarStory.Equals(value3, StringComparison.OrdinalIgnoreCase)))
		{
			return false;
		}
		goto IL_0059;
	}

	[CompilerGenerated]
	private bool L8bcHjM2Jra(object object_3)
	{
		SlabStripDesignResult lXFGyH8cDYj = object_3 as SlabStripDesignResult;
		string value;
		object obj;
		if (lXFGyH8cDYj != null)
		{
			if (string.IsNullOrEmpty(FilterRebarStory) || !(FilterRebarStory != "Tất cả tầng"))
			{
				goto IL_002d;
			}
			value = $"Tầng {lXFGyH8cDYj.Story}";
			HtLevel? htLevel = Engine.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == lXFGyH8cDYj.Story);
			if (htLevel == null)
			{
				obj = null;
			}
			else
			{
				obj = htLevel.Name;
				if (obj != null)
				{
					goto IL_01ef;
				}
			}
			obj = "";
			goto IL_01ef;
		}
		return false;
		IL_01ef:
		string value2 = (string)obj;
		if (!FilterRebarStory.Equals(value, StringComparison.OrdinalIgnoreCase) && !FilterRebarStory.Equals(lXFGyH8cDYj.Story.ToString(), StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(value2) || !FilterRebarStory.Equals(value2, StringComparison.OrdinalIgnoreCase)))
		{
			return false;
		}
		goto IL_002d;
		IL_002d:
		if (!string.IsNullOrEmpty(FilterRebarStatus) && FilterRebarStatus != "Tất cả trạng thái")
		{
			if (FilterRebarStatus == "PASS" && lXFGyH8cDYj.Status != "PASS")
			{
				return false;
			}
			if (FilterRebarStatus.IndexOf("CHƯA ĐẠT", StringComparison.OrdinalIgnoreCase) >= 0 && lXFGyH8cDYj.Status == "PASS")
			{
				return false;
			}
		}
		if (!string.IsNullOrWhiteSpace(FilterRebarSearchText))
		{
			string value3 = FilterRebarSearchText.Trim();
			if ((string.IsNullOrEmpty(lXFGyH8cDYj.StripName) || lXFGyH8cDYj.StripName.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(lXFGyH8cDYj.Direction) || lXFGyH8cDYj.Direction.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(lXFGyH8cDYj.RebarChosenTop) || lXFGyH8cDYj.RebarChosenTop.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(lXFGyH8cDYj.RebarChosenBot) || lXFGyH8cDYj.RebarChosenBot.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(lXFGyH8cDYj.GoverningCombo) || lXFGyH8cDYj.GoverningCombo.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0) && (string.IsNullOrEmpty(lXFGyH8cDYj.Status) || lXFGyH8cDYj.Status.IndexOf(value3, StringComparison.OrdinalIgnoreCase) < 0))
			{
				return false;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private bool hdncHNeXJ9q(string string_104)
	{
		if (string_104.Equals("BAO_ULS", StringComparison.OrdinalIgnoreCase) || string_104.StartsWith("BAO", StringComparison.OrdinalIgnoreCase) || string_104.IndexOf("ENV", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return Engine.RevitCombinations.Any((HtRevitLoadCombination rc) => rc.Name.Equals(string_104, StringComparison.OrdinalIgnoreCase) && rc.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase));
	}

	[CompilerGenerated]
	internal static bool zErcHcypBIK(ObservableCollection<LoadComboItem> observableCollection_68, List<HtRevitLoadCombination> list_4, bool bool_110)
	{
		bool flag = observableCollection_68.Count > 0;
		HashSet<string> hashSet = new HashSet<string>(from c in observableCollection_68
			where c.IsSelected
			select c.Name, StringComparer.OrdinalIgnoreCase);
		observableCollection_68.Clear();
		foreach (HtRevitLoadCombination item in list_4)
		{
			observableCollection_68.Add(new LoadComboItem
			{
				Name = item.Name,
				Type = ((!bool_110) ? (item.Type ?? "ULS") : "SLS"),
				FormulaDisplay = (item.FormulaDisplay ?? item.Name),
				IsSelected = (flag && hashSet.Contains(item.Name))
			});
		}
		return flag;
	}

	[CompilerGenerated]
	private void iSrcHTaUHtX(object? sender, EventArgs e)
	{
		i08ceCSJyTJ = null;
	}

	[CompilerGenerated]
	private bool WtDcHZfwqF7(HtRevitLoadCombination htRevitLoadCombination_1)
	{
		if (!htRevitLoadCombination_1.Name.Equals(SelectedBeamUlsCombo, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return htRevitLoadCombination_1.Type.Equals("Envelope", StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool XlAcHPKDcCI(HtBeam htBeam_0)
	{
		return vqNNtVpIF3h(htBeam_0);
	}

	[CompilerGenerated]
	private bool NbVcHR5ZI1q(HtBeam htBeam_0)
	{
		return !vqNNtVpIF3h(htBeam_0);
	}

	[CompilerGenerated]
	private bool zQNcHJlOmtW(string string_104)
	{
		if (!Engine.CaseResultsCache.TryGetValue(string_104, out var value))
		{
			return true;
		}
		return !value.ShellMesh.Any((HtShellQuad q) => !q.IsWall);
	}

	[CompilerGenerated]
	private void KJHcHbX4aAy(object? sender, EventArgs e)
	{
		Hn5ceigiybW = null;
	}

	[CompilerGenerated]
	private bool iFFcHvg2sSW(DesignSummaryRow designSummaryRow_1)
	{
		if (!(designSummaryRow_1.ElementName == SelectedBeamRebarResult.ElementName))
		{
			return false;
		}
		return designSummaryRow_1.Story == SelectedBeamRebarResult.Story;
	}

	[CompilerGenerated]
	private void WVHcHBGarNj(object? sender, EventArgs e)
	{
		ifncee0AgcV = null;
	}

	[CompilerGenerated]
	private void jfBcHGHB8kW(object? sender, EventArgs e)
	{
		BDwcelFMZry = null;
	}

	[CompilerGenerated]
	private void dTScHhKK3Tq(object object_3)
	{
		a3bNdbleOZl();
	}

	[CompilerGenerated]
	private bool Od5cHw5nj2X(FemMember femMember_0)
	{
		return femMember_0.Beam == yiTcxzOangB;
	}

	[CompilerGenerated]
	private bool m4XcHQN3FWS(FemMember femMember_0)
	{
		return femMember_0.Column == JS0cmVKROx6;
	}

	[CompilerGenerated]
	private bool OjWcH6WgMZt(FemPanel femPanel_0)
	{
		return femPanel_0.Id == CLHcmnJSP6J.Id;
	}

	[CompilerGenerated]
	private bool biXcHr4ZfTc(HtMaterialDefinition htMaterialDefinition_6)
	{
		return htMaterialDefinition_6.Name == jLEce7spffu.MaterialName;
	}

	[CompilerGenerated]
	private void BgucHXJmbiS(object? sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "IsSelfWeight") || !(sender is HtRevitLoadCase { IsSelfWeight: not false } htRevitLoadCase))
		{
			return;
		}
		foreach (HtRevitLoadCase displayLoadCase in DisplayLoadCases)
		{
			if (displayLoadCase != htRevitLoadCase && displayLoadCase.IsSelfWeight)
			{
				displayLoadCase.IsSelfWeight = false;
			}
		}
		foreach (HtRevitLoadCase revitLoadCase in Engine.RevitLoadCases)
		{
			if (revitLoadCase != htRevitLoadCase && revitLoadCase.IsSelfWeight)
			{
				revitLoadCase.IsSelfWeight = false;
			}
		}
		mTbNp2tpDPX();
	}

	[CompilerGenerated]
	private bool U44cH0DluMj(WindPressureZone windPressureZone_0)
	{
		return windPressureZone_0.ZoneName.Equals(WindZone, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool lHIcH2qi43G(WindPressureZone windPressureZone_0)
	{
		return windPressureZone_0.ZoneName.Equals(WindZone, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool Tm8cHfcU7dt(FemModelIssue femModelIssue_1)
	{
		if (!string.IsNullOrWhiteSpace(FinderSearch))
		{
			return $"{femModelIssue_1.ElementId} {femModelIssue_1.Name} {femModelIssue_1.Kind} {femModelIssue_1.Story} {femModelIssue_1.NodeNumber} {femModelIssue_1.Issue}".IndexOf(FinderSearch.Trim(), StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	[CompilerGenerated]
	private bool STNcHIoUfUm(HtLevel htLevel_1)
	{
		return htLevel_1.StoryIndex == xEScxSYyluw;
	}

	[CompilerGenerated]
	private bool qqrcHyphs8N(HtRevitLoadCombination htRevitLoadCombination_1)
	{
		return htRevitLoadCombination_1.Name.Equals(A2oclPX9UJK, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool D5lcHStFyGI(HtRevitLoadCase htRevitLoadCase_1)
	{
		return htRevitLoadCase_1.Name.Equals(A2oclPX9UJK, StringComparison.OrdinalIgnoreCase);
	}

	[CompilerGenerated]
	private bool GUYcHWtm1CU(HtLevel htLevel_1)
	{
		return htLevel_1.StoryIndex == xEScxSYyluw;
	}

	[CompilerGenerated]
	private bool dL1cH8cwpYy(HtLevel htLevel_1)
	{
		return htLevel_1.StoryIndex == L1tcxtW7hPZ;
	}

	[CompilerGenerated]
	private bool HPEcH5FRDh9(HtLevel htLevel_1)
	{
		return htLevel_1.StoryIndex == L1tcxtW7hPZ;
	}

	[CompilerGenerated]
	private void zglcHuZAtGK(object object_3)
	{
		if (object_3 is BeamSupportNode qqCADBNrj9Pt9cMUDLPS_)
		{
			qsjNtiOL6Pt(qqCADBNrj9Pt9cMUDLPS_);
		}
	}

	[CompilerGenerated]
	private bool M5ecH1NhBA8(SlabDistributionModeOption slabDistributionModeOption_0)
	{
		return slabDistributionModeOption_0.Mode == Engine.SlabDistributionMode;
	}

	[CompilerGenerated]
	private bool HcPcH79WWor(FemMember femMember_0)
	{
		return femMember_0.Beam == yiTcxzOangB;
	}

	[CompilerGenerated]
	private bool RX6cHOsDOTN(FemMember femMember_0)
	{
		return femMember_0.Column == JS0cmVKROx6;
	}

	[CompilerGenerated]
	private bool g2LcHqwPKH2(FemPanel femPanel_0)
	{
		return femPanel_0.Id == CLHcmnJSP6J.Id;
	}

	[CompilerGenerated]
	private bool SeGcHgG71sT(HtLevel htLevel_1)
	{
		return htLevel_1.StoryIndex == xEScxSYyluw;
	}

	[CompilerGenerated]
	private void dm7cHa2NSMq(object object_3)
	{
		s3ANtvoNKOo(object_3 as string);
	}

	[CompilerGenerated]
	private void oi4cHKkkppj(object object_3)
	{
		FI2NtBUpujp();
	}

	[CompilerGenerated]
	private void YCucHEIwQt9(object object_3)
	{
		eRRNtGLcI83();
	}

	[CompilerGenerated]
	private int LLwcH4qck4J(HtSectionCatalogItem htSectionCatalogItem_2)
	{
		return Engine.Sections.IndexOf(htSectionCatalogItem_2);
	}

	[CompilerGenerated]
	private void XK0cHoMiAjX(object object_3)
	{
		IEXcN0k7eIu.Clear();
		JK4Nt650gZF(FemMaterialLibrary.SSBNItimGwo(Engine));
	}

	internal static bool k9Hun96te6WA9td5tllA()
	{
		return ExW56w6tiqZC2YT1UQDY == null;
	}
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class HtMemberDiagramViewModel : ObservableObject
{
	[CompilerGenerated]
	private readonly HtBeam? NTBc3RbFErK;

	[CompilerGenerated]
	private readonly HtColumn? b07c3JOOByr;

	[CompilerGenerated]
	private readonly HtFemEngine dBuc3DBOvXw;

	[CompilerGenerated]
	private readonly HTAnalysisViewModel? KRec3bYqZBh;

	[CompilerGenerated]
	private readonly ObservableCollection<string> Tu1c3vIbSmV = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<MemberForceRow> A8Vc3BD8E0p = new ObservableCollection<MemberForceRow>();

	private MemberForceRow? sKqc3GkWGN3;

	private string biZc3hfh5ik = "UCOMBO1";

	private bool Inac3wvI0V6 = true;

	private bool fFpc3QLYSst = true;

	private double Kmpc362i0kU;

	private double Opcc3rdPrxm;

	private double U6wc3Xwxx2N;

	private double X1ac30E1kjt;

	private double xkOc32DaxS1;

	private double cjIc3fephMw;

	private double hXnc3IXMSul;

	private double gYsc3ySCklT;

	private double rv2c3SRmQ1K;

	private double vKyc3WkiDe7;

	private double lytc38IKyYh;

	[CompilerGenerated]
	private double IZEc35iD2MF;

	[CompilerGenerated]
	private double MChc3uXgltn;

	[CompilerGenerated]
	private double jLMc31emTwm;

	[CompilerGenerated]
	private double Mvmc37UuPrv;

	[CompilerGenerated]
	private double E1Uc3OxQJGc;

	[CompilerGenerated]
	private double YT1c3qKav0B;

	[CompilerGenerated]
	private double iAbc3gLM9hI;

	[CompilerGenerated]
	private double xwfc3awSwnk;

	[CompilerGenerated]
	private double LGpc3K4jRYS;

	[CompilerGenerated]
	private double Tqcc3EBhWXj;

	[CompilerGenerated]
	private double Qmcc34bw1mQ;

	[CompilerGenerated]
	private readonly ICommand LM7c3oee4oK;

	[CompilerGenerated]
	private readonly ICommand eB1c3k2A8tr;

	[CompilerGenerated]
	private readonly ICommand jyGc3At2A7x;

	[CompilerGenerated]
	private readonly ICommand cHoc3FM8U1v;

	[CompilerGenerated]
	private readonly ICommand kyac3YLdjS1;

	[CompilerGenerated]
	private Action? Fv6c3dTpiHf;

	internal static object dpKgcM6t6D9OtcgG9vJC;

	public HtBeam? Beam
	{
		[CompilerGenerated]
		get
		{
			return NTBc3RbFErK;
		}
	}

	public HtColumn? Column
	{
		[CompilerGenerated]
		get
		{
			return b07c3JOOByr;
		}
	}

	public HtFemEngine Engine
	{
		[CompilerGenerated]
		get
		{
			return dBuc3DBOvXw;
		}
	}

	public HTAnalysisViewModel? MainVm
	{
		[CompilerGenerated]
		get
		{
			return KRec3bYqZBh;
		}
	}

	public bool IsBeam => Beam != null;

	public bool IsColumn => Column != null;

	public string MemberType
	{
		get
		{
			if (IsBeam)
			{
				if (!Beam.IsNullSection)
				{
					return "Beam";
				}
				return "Null Beam";
			}
			return "Column";
		}
	}

	public string MemberName
	{
		get
		{
			if (!IsBeam)
			{
				return Column.Name;
			}
			return Beam.Name;
		}
	}

	public int Story
	{
		get
		{
			if (!IsBeam)
			{
				return Column.Story;
			}
			return Beam.Story;
		}
	}

	public string StoryText
	{
		get
		{
			HTAnalysisViewModel? mainVm = MainVm;
			object obj;
			if (mainVm == null)
			{
				obj = null;
			}
			else
			{
				HtLevel? htLevel = mainVm.Engine.Levels.FirstOrDefault((HtLevel htLevel_0) => htLevel_0.StoryIndex == Story);
				if (htLevel == null)
				{
					obj = null;
				}
				else
				{
					obj = htLevel.DisplayName;
					if (obj != null)
					{
						goto IL_0071;
					}
				}
			}
			if (Story != 0)
			{
				return $"Story {Story}";
			}
			obj = "F01 (±0.000)";
			goto IL_0071;
			IL_0071:
			return (string)obj;
		}
	}

	public string Title => $"Diagrams for {MemberType} {MemberName} at Story {Story}";

	public string SectionText
	{
		get
		{
			if (!IsBeam)
			{
				return $"{Math.Round(Column.Width * 1000.0)}x{Math.Round(Column.Height * 1000.0)} mm";
			}
			if (!Beam.IsNullSection)
			{
				return $"{Math.Round(Beam.Width * 1000.0)}x{Math.Round(Beam.Height * 1000.0)} mm";
			}
			return "None";
		}
	}

	public double Length
	{
		get
		{
			if (!IsBeam)
			{
				return Column.L;
			}
			return Beam.L;
		}
	}

	public string LengthText => $"{Length:F2} m";

	public ObservableCollection<string> AvailableCases
	{
		[CompilerGenerated]
		get
		{
			return Tu1c3vIbSmV;
		}
	}

	public ObservableCollection<MemberForceRow> ComboForcesTable
	{
		[CompilerGenerated]
		get
		{
			return A8Vc3BD8E0p;
		}
	}

	public MemberForceRow? SelectedComboRow
	{
		get
		{
			return sKqc3GkWGN3;
		}
		set
		{
			if (sKqc3GkWGN3 != value)
			{
				sKqc3GkWGN3 = value;
				OnPropertyChanged("SelectedComboRow");
				if (value != null && !string.IsNullOrEmpty(value.ComboName) && value.ComboName != SelectedCase)
				{
					SelectedCase = value.ComboName;
				}
			}
		}
	}

	public string SelectedCase
	{
		get
		{
			return biZc3hfh5ik;
		}
		set
		{
			if (!(biZc3hfh5ik != value))
			{
				return;
			}
			biZc3hfh5ik = value;
			OnPropertyChanged("SelectedCase");
			if (MainVm != null && MainVm.ActiveCase != value)
			{
				MainVm.ActiveCase = value;
			}
			fjtcTt1Qy5y();
			if (sKqc3GkWGN3?.ComboName != value)
			{
				sKqc3GkWGN3 = ComboForcesTable.FirstOrDefault((MemberForceRow r) => r.ComboName == value);
				OnPropertyChanged("SelectedComboRow");
			}
		}
	}

	public bool IsMajor
	{
		get
		{
			return Inac3wvI0V6;
		}
		set
		{
			if (Inac3wvI0V6 != value)
			{
				Inac3wvI0V6 = value;
				OnPropertyChanged("IsMajor");
				OnPropertyChanged("IsMinor");
				fjtcTt1Qy5y();
			}
		}
	}

	public bool IsMinor
	{
		get
		{
			return !Inac3wvI0V6;
		}
		set
		{
			IsMajor = !value;
		}
	}

	public bool ScrollForValues
	{
		get
		{
			return fFpc3QLYSst;
		}
		set
		{
			if (fFpc3QLYSst != value)
			{
				fFpc3QLYSst = value;
				OnPropertyChanged("ScrollForValues");
				OnPropertyChanged("ShowMax");
				Fv6c3dTpiHf?.Invoke();
			}
		}
	}

	public bool ShowMax
	{
		get
		{
			return !fFpc3QLYSst;
		}
		set
		{
			ScrollForValues = !value;
		}
	}

	public double CurrentX
	{
		get
		{
			return Kmpc362i0kU;
		}
		set
		{
			double num = Math.Max(0.0, Math.Min(Length, value));
			if (!(Math.Abs(Kmpc362i0kU - num) <= 0.0001))
			{
				Kmpc362i0kU = num;
				OnPropertyChanged("CurrentX");
				OnPropertyChanged("CurrentXText");
				TeYcTz4mhZ1();
				Fv6c3dTpiHf?.Invoke();
			}
		}
	}

	public string CurrentXText
	{
		get
		{
			return $"{Kmpc362i0kU:F3}";
		}
		set
		{
			if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				CurrentX = result;
			}
		}
	}

	public double CurV
	{
		[CompilerGenerated]
		get
		{
			return IZEc35iD2MF;
		}
		[CompilerGenerated]
		private set
		{
			IZEc35iD2MF = value;
		}
	}

	public double CurM
	{
		[CompilerGenerated]
		get
		{
			return MChc3uXgltn;
		}
		[CompilerGenerated]
		private set
		{
			MChc3uXgltn = value;
		}
	}

	public double CurN
	{
		[CompilerGenerated]
		get
		{
			return jLMc31emTwm;
		}
		[CompilerGenerated]
		private set
		{
			jLMc31emTwm = value;
		}
	}

	public double CurMx
	{
		[CompilerGenerated]
		get
		{
			return Mvmc37UuPrv;
		}
		[CompilerGenerated]
		private set
		{
			Mvmc37UuPrv = value;
		}
	}

	public double CurMy
	{
		[CompilerGenerated]
		get
		{
			return E1Uc3OxQJGc;
		}
		[CompilerGenerated]
		private set
		{
			E1Uc3OxQJGc = value;
		}
	}

	public double CurDefl
	{
		[CompilerGenerated]
		get
		{
			return YT1c3qKav0B;
		}
		[CompilerGenerated]
		private set
		{
			YT1c3qKav0B = value;
		}
	}

	public string CurVText => $"{CurV:F2} kN";

	public string CurMText => $"{CurM:F2} kNm";

	public string CurNText => $"{CurN:F1} kN";

	public string CurMxText => $"{CurMx:F1} kNm";

	public string CurMyText => $"{CurMy:F1} kNm";

	public string CurDeflText => $"{CurDefl:F3} mm";

	public double MaxV
	{
		[CompilerGenerated]
		get
		{
			return iAbc3gLM9hI;
		}
		[CompilerGenerated]
		private set
		{
			iAbc3gLM9hI = value;
		}
	}

	public double MinV
	{
		[CompilerGenerated]
		get
		{
			return xwfc3awSwnk;
		}
		[CompilerGenerated]
		private set
		{
			xwfc3awSwnk = value;
		}
	}

	public double MaxM
	{
		[CompilerGenerated]
		get
		{
			return LGpc3K4jRYS;
		}
		[CompilerGenerated]
		private set
		{
			LGpc3K4jRYS = value;
		}
	}

	public double MinM
	{
		[CompilerGenerated]
		get
		{
			return Tqcc3EBhWXj;
		}
		[CompilerGenerated]
		private set
		{
			Tqcc3EBhWXj = value;
		}
	}

	public double MaxDefl
	{
		[CompilerGenerated]
		get
		{
			return Qmcc34bw1mQ;
		}
		[CompilerGenerated]
		private set
		{
			Qmcc34bw1mQ = value;
		}
	}

	public string MaxVText
	{
		get
		{
			if (IsColumn)
			{
				if (Inac3wvI0V6)
				{
					return $"V2 = {MaxV:F1} kN";
				}
				return $"V3 = {MaxV:F1} kN";
			}
			return $"Max: {MaxV:F2} kN  |  Min: {MinV:F2} kN";
		}
	}

	public string MaxMText => $"Max: {MaxM:F2} kNm  |  Min: {MinM:F2} kNm";

	public string MaxNText
	{
		get
		{
			if (IsColumn)
			{
				return $"N = {X1ac30E1kjt:F1} kN (Chân) / {U6wc3Xwxx2N:F1} kN (Đỉnh)";
			}
			return $"N = {Opcc3rdPrxm:F1} kN (Axial Force)";
		}
	}

	public string MaxMxText => $"Max: {Math.Max(cjIc3fephMw, xkOc32DaxS1):F1} kNm  |  Min: {Math.Min(cjIc3fephMw, xkOc32DaxS1):F1} kNm";

	public string MaxMyText => $"Max: {Math.Max(gYsc3ySCklT, hXnc3IXMSul):F1} kNm  |  Min: {Math.Min(gYsc3ySCklT, hXnc3IXMSul):F1} kNm";

	public string MaxDeflText => $"Max: {MaxDefl:F3} mm";

	public double ClipStart
	{
		get
		{
			if (Beam != null)
			{
				return Beam.ClipStart;
			}
			return 0.0;
		}
	}

	public double ClipEnd
	{
		get
		{
			if (Beam == null)
			{
				return 0.0;
			}
			return Beam.ClipEnd;
		}
	}

	public double TopBeamH
	{
		get
		{
			if (Column != null)
			{
				return Column.TopBeamH;
			}
			return 0.0;
		}
	}

	public double ClearHeight
	{
		get
		{
			if (Column == null)
			{
				return Length;
			}
			return Math.Max(0.2, Column.L - Column.TopBeamH);
		}
	}

	public bool HasEndOffsets
	{
		get
		{
			if (IsBeam && (!(ClipStart <= 0.01) || ClipEnd > 0.01))
			{
				return true;
			}
			if (!IsColumn)
			{
				return false;
			}
			return TopBeamH > 0.01;
		}
	}

	public double MFaceLeft
	{
		get
		{
			if (Beam == null)
			{
				return 0.0;
			}
			return Beam.Mleft;
		}
	}

	public double MFaceRight
	{
		get
		{
			if (Beam == null)
			{
				if (Column != null)
				{
					if (!Inac3wvI0V6)
					{
						return hXnc3IXMSul;
					}
					return xkOc32DaxS1;
				}
				return 0.0;
			}
			return Beam.Mright;
		}
	}

	public double VFaceLeft
	{
		get
		{
			if (Beam == null)
			{
				return 0.0;
			}
			return Beam.Vleft;
		}
	}

	public double VFaceRight
	{
		get
		{
			if (Beam != null)
			{
				return Beam.Vright;
			}
			if (Column != null)
			{
				return rv2c3SRmQ1K;
			}
			return 0.0;
		}
	}

	public string FaceVText
	{
		get
		{
			if (!HasEndOffsets)
			{
				return string.Empty;
			}
			if (!IsColumn)
			{
				return $"Face: {Math.Max(Math.Abs(VFaceLeft), Math.Abs(VFaceRight)):F2} kN";
			}
			return $"Mép dầm: {ClearHeight:F2}m";
		}
	}

	public string FaceMText
	{
		get
		{
			if (!HasEndOffsets)
			{
				return string.Empty;
			}
			if (IsColumn)
			{
				return $"M_mép: {MFaceRight:F2} kNm";
			}
			return $"Face: {MFaceLeft:F2} / {MFaceRight:F2} kNm";
		}
	}

	public ICommand JumpToStartCommand
	{
		[CompilerGenerated]
		get
		{
			return LM7c3oee4oK;
		}
	}

	public ICommand JumpToFaceStartCommand
	{
		[CompilerGenerated]
		get
		{
			return eB1c3k2A8tr;
		}
	}

	public ICommand JumpToMidCommand
	{
		[CompilerGenerated]
		get
		{
			return jyGc3At2A7x;
		}
	}

	public ICommand JumpToFaceEndCommand
	{
		[CompilerGenerated]
		get
		{
			return cHoc3FM8U1v;
		}
	}

	public ICommand JumpToEndCommand
	{
		[CompilerGenerated]
		get
		{
			return kyac3YLdjS1;
		}
	}

	public event Action? RequestRedraw
	{
		[CompilerGenerated]
		add
		{
			Action action = Fv6c3dTpiHf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref Fv6c3dTpiHf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = Fv6c3dTpiHf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref Fv6c3dTpiHf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public HtMemberDiagramViewModel(HtBeam? htBeam_1, HtColumn? htColumn_1, HtFemEngine engine, HTAnalysisViewModel? hTAnalysisViewModel_1 = null)
	{
		NTBc3RbFErK = htBeam_1;
		b07c3JOOByr = htColumn_1;
		dBuc3DBOvXw = engine;
		KRec3bYqZBh = hTAnalysisViewModel_1;
		LM7c3oee4oK = new RelayCommand((object object_2) =>
		{
			CurrentX = 0.0;
		});
		eB1c3k2A8tr = new RelayCommand((object object_2) =>
		{
			CurrentX = ClipStart;
		});
		jyGc3At2A7x = new RelayCommand((object object_2) =>
		{
			CurrentX = Length / 2.0;
		});
		cHoc3FM8U1v = new RelayCommand((object object_2) =>
		{
			CurrentX = (IsColumn ? ClearHeight : Math.Max(0.0, Length - ClipEnd));
		});
		kyac3YLdjS1 = new RelayCommand((object object_2) =>
		{
			CurrentX = Length;
		});
		if (hTAnalysisViewModel_1 != null)
		{
			foreach (string availableCaseItem in hTAnalysisViewModel_1.AvailableCaseItems)
			{
				AvailableCases.Add(availableCaseItem);
			}
			biZc3hfh5ik = hTAnalysisViewModel_1.ActiveCase;
		}
		else
		{
			AvailableCases.Add("UCOMBO1");
			AvailableCases.Add("DEAD");
			AvailableCases.Add("LIVE");
			AvailableCases.Add("SDL");
			biZc3hfh5ik = "UCOMBO1";
		}
		Kmpc362i0kU = Length / 2.0;
		kE4cTp2ITrR();
		fjtcTt1Qy5y();
	}

	public void kE4cTp2ITrR()
	{
		ComboForcesTable.Clear();
		if (Engine?.CaseResultsCache != null && Engine.CaseResultsCache.Count > 0)
		{
			foreach (KeyValuePair<string, HtCaseResultSnapshot> item2 in Engine.CaseResultsCache)
			{
				string key = item2.Key;
				HtCaseResultSnapshot value = item2.Value;
				if (IsColumn && Column != null)
				{
					(int, double, double, double, double, double, double, double, double) tuple = value.Columns.FirstOrDefault(((int, double, double, double, double, double, double, double, double) valueTuple_0) => valueTuple_0.Item1 == Column.Id);
					(int, double, double, double, double, double, double, double, double) tuple2 = tuple;
					if (tuple2.Item1 != 0 || tuple2.Item2 != 0.0 || tuple2.Item3 != 0.0 || tuple2.Item4 != 0.0 || tuple2.Item5 != 0.0 || tuple2.Item6 != 0.0 || tuple2.Item7 != 0.0 || tuple2.Item8 != 0.0 || tuple2.Item9 != 0.0)
					{
						double num = Math.Max(0.2, Column.L - Column.TopBeamH);
						double num2 = ((!(num > 0.0001)) ? 0.0 : ((tuple.Item6 - tuple.Item7) / num));
						double num3 = ((num <= 0.0001) ? 0.0 : ((tuple.Item8 - tuple.Item9) / num));
						double num4 = tuple.Item5;
						if (!(Math.Abs(num4) >= 1E-06))
						{
							num4 = Math.Max(Math.Abs(num2), Math.Abs(num3));
						}
						double num5 = Column.Width * Column.Height * 25.0 * 1.1;
						double item = tuple.Item2;
						double num6 = item - num5 * Column.L;
						ComboForcesTable.Add(new MemberForceRow
						{
							ComboName = key,
							MemberType = "Column",
							P = Math.Min(num6, item),
							PBot = num6,
							PTop = item,
							MxBot = tuple.Item7,
							MxTop = tuple.Item6,
							MyBot = tuple.Item9,
							MyTop = tuple.Item8,
							V = num4,
							V2 = num2,
							V3 = num3
						});
					}
				}
				else if (IsBeam && Beam != null)
				{
					(int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double) tuple3 = value.Beams.FirstOrDefault(((int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double) valueTuple_0) => valueTuple_0.Item1 == Beam.Id);
					var (num7, list, num8, num9, num10, num11, num12, num13, num14, num15, num16, num17) = tuple3;
					if (num7 != 0 || list != null || num8 != 0.0 || num9 != 0.0 || num10 != 0.0 || num11 != 0.0 || num12 != 0.0 || num13 != 0.0 || num14 != 0.0 || num15 != 0.0 || num16 != 0.0 || num17 != 0.0)
					{
						ComboForcesTable.Add(new MemberForceRow
						{
							ComboName = key,
							MemberType = "Beam",
							P = tuple3.Item8,
							MLeft = tuple3.Item3,
							MMid = tuple3.Item5,
							MRight = tuple3.Item4,
							VLeft = tuple3.Item6,
							VRight = tuple3.Item7,
							VMax = Math.Max(Math.Abs(tuple3.Item6), Math.Abs(tuple3.Item7))
						});
					}
				}
			}
		}
		if (ComboForcesTable.Count == 0)
		{
			if (!IsColumn || Column == null)
			{
				if (IsBeam && Beam != null)
				{
					ComboForcesTable.Add(new MemberForceRow
					{
						ComboName = SelectedCase,
						MemberType = "Beam",
						P = Beam.N,
						MLeft = Beam.Mleft,
						MMid = Beam.Mmid,
						MRight = Beam.Mright,
						VLeft = Beam.Vleft,
						VRight = Beam.Vright,
						VMax = Math.Max(Math.Abs(Beam.Vleft), Math.Abs(Beam.Vright))
					});
				}
			}
			else
			{
				double num18 = Math.Max(0.2, Column.L - Column.TopBeamH);
				double num19 = ((num18 <= 0.0001) ? 0.0 : ((Column.M3_top - Column.M3_bot) / num18));
				double num20 = ((!(num18 <= 0.0001)) ? ((Column.M2_top - Column.M2_bot) / num18) : 0.0);
				double num21 = Column.V;
				if (!(Math.Abs(num21) >= 1E-06))
				{
					num21 = Math.Max(Math.Abs(num19), Math.Abs(num20));
				}
				double num22 = Column.Width * Column.Height * 25.0 * 1.1;
				double n = Column.N;
				double num23 = n - num22 * Column.L;
				ComboForcesTable.Add(new MemberForceRow
				{
					ComboName = SelectedCase,
					MemberType = "Column",
					P = Math.Min(num23, n),
					PBot = num23,
					PTop = n,
					MxBot = Column.M3_bot,
					MxTop = Column.M3_top,
					MyBot = Column.M2_bot,
					MyTop = Column.M2_top,
					V = num21,
					V2 = num19,
					V3 = num20
				});
			}
		}
		sKqc3GkWGN3 = ComboForcesTable.FirstOrDefault((MemberForceRow memberForceRow_1) => memberForceRow_1.ComboName == SelectedCase) ?? ComboForcesTable.FirstOrDefault();
		OnPropertyChanged("SelectedComboRow");
	}

	public void fjtcTt1Qy5y()
	{
		if (Engine != null && !Engine.CaseResultsCache.ContainsKey(biZc3hfh5ik))
		{
			try
			{
				HtFemAnalysisRunner.tpmN8YRlftp(Engine, biZc3hfh5ik);
			}
			catch
			{
			}
		}
		if (Engine?.CaseResultsCache == null || !Engine.CaseResultsCache.TryGetValue(biZc3hfh5ik, out var value))
		{
			if (IsColumn && Column != null)
			{
				Opcc3rdPrxm = Column.N;
				cjIc3fephMw = Column.M3_bot;
				xkOc32DaxS1 = Column.M3_top;
				gYsc3ySCklT = Column.M2_bot;
				hXnc3IXMSul = Column.M2_top;
				rv2c3SRmQ1K = Column.V;
			}
		}
		else if (IsColumn && Column != null)
		{
			(int, double, double, double, double, double, double, double, double) tuple = value.Columns.FirstOrDefault(((int, double, double, double, double, double, double, double, double) valueTuple_0) => valueTuple_0.Item1 == Column.Id);
			(int, double, double, double, double, double, double, double, double) tuple2 = tuple;
			if (tuple2.Item1 != 0 || tuple2.Item2 != 0.0 || tuple2.Item3 != 0.0 || tuple2.Item4 != 0.0 || tuple2.Item5 != 0.0 || tuple2.Item6 != 0.0 || tuple2.Item7 != 0.0 || tuple2.Item8 != 0.0 || tuple2.Item9 != 0.0)
			{
				Opcc3rdPrxm = tuple.Item2;
				cjIc3fephMw = tuple.Item7;
				xkOc32DaxS1 = tuple.Item6;
				gYsc3ySCklT = tuple.Item9;
				hXnc3IXMSul = tuple.Item8;
				rv2c3SRmQ1K = tuple.Item5;
			}
		}
		else if (IsBeam && Beam != null)
		{
			(int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double) tuple3 = value.Beams.FirstOrDefault(((int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double) valueTuple_0) => valueTuple_0.Item1 == Beam.Id);
			if (tuple3.Item1 == Beam.Id)
			{
				Beam.Stations = new List<HtStationForce>(tuple3.Item2);
				Beam.Mleft = tuple3.Item3;
				Beam.Mright = tuple3.Item4;
				Beam.Mmid = tuple3.Item5;
				Beam.Vleft = tuple3.Item6;
				Beam.Vright = tuple3.Item7;
				Beam.N = tuple3.Item8;
				Beam.Mmax = tuple3.Item9;
				Beam.Vmax = tuple3.Item10;
				Beam.MleftCenter = tuple3.Item11;
				Beam.MrightCenter = tuple3.Item12;
			}
		}
		if (!IsBeam || Beam == null)
		{
			if (IsColumn && Column != null)
			{
				double num = Column.Width * Column.Height * 25.0 * 1.1;
				U6wc3Xwxx2N = Opcc3rdPrxm;
				X1ac30E1kjt = U6wc3Xwxx2N - num * Column.L;
				double num2 = Math.Max(0.2, Column.L - Column.TopBeamH);
				vKyc3WkiDe7 = ((num2 <= 0.0001) ? 0.0 : ((xkOc32DaxS1 - cjIc3fephMw) / num2));
				lytc38IKyYh = ((num2 <= 0.0001) ? 0.0 : ((hXnc3IXMSul - gYsc3ySCklT) / num2));
				double value2 = (MinV = (MaxV = (rv2c3SRmQ1K = (Inac3wvI0V6 ? vKyc3WkiDe7 : lytc38IKyYh))));
				bool inac3wvI0V = Inac3wvI0V6;
				double val = ((!inac3wvI0V) ? gYsc3ySCklT : cjIc3fephMw);
				double val2 = ((!inac3wvI0V) ? hXnc3IXMSul : xkOc32DaxS1);
				MaxM = Math.Max(val, val2);
				MinM = Math.Min(val, val2);
				double num5 = ((!inac3wvI0V) ? Column.I_weak : Column.I_strong);
				double num6 = Column.E * num5;
				if (!(num6 <= 0.0001))
				{
					MaxDefl = Math.Abs(value2) * Math.Pow(num2, 3.0) / (3.0 * num6) * 1000.0;
				}
				else
				{
					MaxDefl = 0.0;
				}
			}
		}
		else
		{
			if (Beam.Stations.Count <= 0)
			{
				MaxV = Math.Max(Beam.Vleft, Beam.Vright);
				MinV = Math.Min(Beam.Vleft, Beam.Vright);
				MaxM = Math.Max(Beam.Mmid, Math.Max(Beam.Mleft, Beam.Mright));
				MinM = Math.Min(Beam.Mmid, Math.Min(Beam.Mleft, Beam.Mright));
			}
			else
			{
				MaxV = ((!Inac3wvI0V6) ? Beam.Stations.Max((HtStationForce s) => s.V3) : Beam.Stations.Max((HtStationForce s) => s.V2));
				MinV = (Inac3wvI0V6 ? Beam.Stations.Min((HtStationForce s) => s.V2) : Beam.Stations.Min((HtStationForce s) => s.V3));
				MaxM = (Inac3wvI0V6 ? Beam.Stations.Max((HtStationForce s) => s.M3) : Beam.Stations.Max((HtStationForce s) => s.M2));
				MinM = ((!Inac3wvI0V6) ? Beam.Stations.Min((HtStationForce s) => s.M2) : Beam.Stations.Min((HtStationForce s) => s.M3));
			}
			double l = Beam.L;
			double num7 = Beam.E * Beam.I;
			if (num7 <= 0.0001 || !(l > 0.0001))
			{
				MaxDefl = 0.0;
			}
			else
			{
				double num8 = 0.0 - Beam.Mleft;
				double num9 = 0.0 - Beam.Mright;
				double num10 = Beam.Mmid + (num8 + num9) / 2.0;
				double num11 = 5.0 * num10 * l * l / (48.0 * num7) - (num8 + num9) * l * l / (16.0 * num7);
				MaxDefl = Math.Max(0.0, num11 * 1000.0);
			}
		}
		OnPropertyChanged("MaxVText");
		OnPropertyChanged("MaxMText");
		OnPropertyChanged("MaxNText");
		OnPropertyChanged("MaxMxText");
		OnPropertyChanged("MaxMyText");
		OnPropertyChanged("MaxDeflText");
		OnPropertyChanged("FaceVText");
		OnPropertyChanged("FaceMText");
		OnPropertyChanged("HasEndOffsets");
		TeYcTz4mhZ1();
		Fv6c3dTpiHf?.Invoke();
	}

	public void TeYcTz4mhZ1()
	{
		double kmpc362i0kU = Kmpc362i0kU;
		if (!IsBeam || Beam == null)
		{
			if (IsColumn && Column != null)
			{
				CurN = ipNc3UFaQAY(kmpc362i0kU);
				CurMx = Sf6c3Lk0KID(kmpc362i0kU);
				CurMy = QaIc3CPRMc4(kmpc362i0kU);
				CurV = m0Jc3iSfvIn(kmpc362i0kU);
				CurM = (Inac3wvI0V6 ? CurMx : CurMy);
				CurDefl = IkRc3lGP04L(kmpc362i0kU);
			}
		}
		else
		{
			CurV = Nvhc3VeRC1T(kmpc362i0kU);
			CurM = PQ2c3nu9ycm(kmpc362i0kU);
			CurN = SlSc3saK5Bi(kmpc362i0kU);
			CurDefl = fSgc3HxEbl6(kmpc362i0kU);
		}
		OnPropertyChanged("CurVText");
		OnPropertyChanged("CurMText");
		OnPropertyChanged("CurNText");
		OnPropertyChanged("CurMxText");
		OnPropertyChanged("CurMyText");
		OnPropertyChanged("CurDeflText");
	}

	public double Nvhc3VeRC1T(double double_22)
	{
		if (Beam == null)
		{
			return 0.0;
		}
		if (Beam.Stations.Count > 0)
		{
			double result = (Inac3wvI0V6 ? Beam.Stations[0].V2 : Beam.Stations[0].V3);
			double result2 = ((!Inac3wvI0V6) ? Beam.Stations[Beam.Stations.Count - 1].V3 : Beam.Stations[Beam.Stations.Count - 1].V2);
			if (double_22 <= Beam.Stations[0].X)
			{
				return result;
			}
			if (!(double_22 < Beam.Stations[Beam.Stations.Count - 1].X))
			{
				return result2;
			}
			for (int i = 0; i < Beam.Stations.Count - 1; i++)
			{
				if (double_22 >= Beam.Stations[i].X && double_22 <= Beam.Stations[i + 1].X)
				{
					double num = Beam.Stations[i + 1].X - Beam.Stations[i].X;
					double num2 = ((!Inac3wvI0V6) ? Beam.Stations[i].V3 : Beam.Stations[i].V2);
					double num3 = ((!Inac3wvI0V6) ? Beam.Stations[i + 1].V3 : Beam.Stations[i + 1].V2);
					if (num >= 1E-09)
					{
						double num4 = (double_22 - Beam.Stations[i].X) / num;
						return num2 + num4 * (num3 - num2);
					}
					return num2;
				}
			}
		}
		double num5 = ((Beam.L <= 1E-06) ? 0.0 : (double_22 / Beam.L));
		return Beam.Vleft + num5 * (Beam.Vright - Beam.Vleft);
	}

	public double PQ2c3nu9ycm(double double_22)
	{
		if (Beam != null)
		{
			if (Beam.Stations.Count > 0)
			{
				double result = ((!Inac3wvI0V6) ? Beam.Stations[0].M2 : Beam.Stations[0].M3);
				double result2 = ((!Inac3wvI0V6) ? Beam.Stations[Beam.Stations.Count - 1].M2 : Beam.Stations[Beam.Stations.Count - 1].M3);
				if (!(double_22 > Beam.Stations[0].X))
				{
					return result;
				}
				if (!(double_22 < Beam.Stations[Beam.Stations.Count - 1].X))
				{
					return result2;
				}
				for (int i = 0; i < Beam.Stations.Count - 1; i++)
				{
					if (!(double_22 < Beam.Stations[i].X) && double_22 <= Beam.Stations[i + 1].X)
					{
						double num = Beam.Stations[i + 1].X - Beam.Stations[i].X;
						double num2 = (Inac3wvI0V6 ? Beam.Stations[i].M3 : Beam.Stations[i].M2);
						double num3 = (Inac3wvI0V6 ? Beam.Stations[i + 1].M3 : Beam.Stations[i + 1].M2);
						if (!(num < 1E-09))
						{
							double num4 = (double_22 - Beam.Stations[i].X) / num;
							return num2 + num4 * (num3 - num2);
						}
						return num2;
					}
				}
			}
			double num5 = ((Beam.L <= 1E-06) ? 0.0 : (double_22 / Beam.L));
			double num6 = Beam.Mleft + num5 * (Beam.Mright - Beam.Mleft);
			double num7 = 4.0 * Beam.Mmid * num5 * (1.0 - num5);
			return num6 + num7;
		}
		return 0.0;
	}

	public double SlSc3saK5Bi(double double_22)
	{
		if (Beam == null)
		{
			return 0.0;
		}
		return Beam.N;
	}

	public double fSgc3HxEbl6(double double_22)
	{
		if (Beam != null && Beam.L >= 1E-06)
		{
			double l = Beam.L;
			double num = Beam.E * Beam.I;
			if (num >= 0.0001)
			{
				double num2 = double_22 / l;
				if (!(num2 > 0.0) || !(num2 < 1.0))
				{
					return 0.0;
				}
				double num3 = 0.0 - Beam.Mleft;
				double num4 = 0.0 - Beam.Mright;
				double num5 = (Beam.Mmid + (num3 + num4) / 2.0) * l * l / num * (num2 - 2.0 * Math.Pow(num2, 3.0) + Math.Pow(num2, 4.0)) * (1.0 / 3.0);
				double num6 = num3 * l * l / (6.0 * num) * num2 * (1.0 - num2) * (2.0 - num2);
				double num7 = num4 * l * l / (6.0 * num) * num2 * (1.0 - num2) * (1.0 + num2);
				return (num5 - num6 - num7) * 1000.0;
			}
			return 0.0;
		}
		return 0.0;
	}

	public double ipNc3UFaQAY(double double_22)
	{
		if (Column != null)
		{
			double num = Column.Width * Column.Height * 25.0 * 1.1;
			double num2 = Math.Max(0.0, Math.Min(Column.L, double_22));
			return X1ac30E1kjt + num * num2;
		}
		return 0.0;
	}

	public double Sf6c3Lk0KID(double double_22)
	{
		if (Column != null)
		{
			double num = Math.Max(0.2, Column.L - Column.TopBeamH);
			if (double_22 < num)
			{
				double num2 = Math.Max(0.0, Math.Min(1.0, double_22 / num));
				return cjIc3fephMw + num2 * (xkOc32DaxS1 - cjIc3fephMw);
			}
			return xkOc32DaxS1;
		}
		return 0.0;
	}

	public double QaIc3CPRMc4(double double_22)
	{
		if (Column == null)
		{
			return 0.0;
		}
		double num = Math.Max(0.2, Column.L - Column.TopBeamH);
		if (!(double_22 >= num))
		{
			double num2 = Math.Max(0.0, Math.Min(1.0, double_22 / num));
			return gYsc3ySCklT + num2 * (hXnc3IXMSul - gYsc3ySCklT);
		}
		return hXnc3IXMSul;
	}

	public double m0Jc3iSfvIn(double double_22)
	{
		if (Column == null)
		{
			return 0.0;
		}
		double num = Math.Max(0.2, Column.L - Column.TopBeamH);
		if (!(double_22 > num))
		{
			if (!Inac3wvI0V6)
			{
				return lytc38IKyYh;
			}
			return vKyc3WkiDe7;
		}
		return 0.0;
	}

	public double APXc3e0fGuK(double double_22)
	{
		if (!Inac3wvI0V6)
		{
			return QaIc3CPRMc4(double_22);
		}
		return Sf6c3Lk0KID(double_22);
	}

	public double IkRc3lGP04L(double double_22)
	{
		if (Column != null)
		{
			double num = Math.Max(0.2, Column.L - Column.TopBeamH);
			double value = m0Jc3iSfvIn(double_22);
			double num2 = (Inac3wvI0V6 ? Column.I_strong : Column.I_weak);
			double num3 = Column.E * num2;
			if (num3 >= 0.0001)
			{
				double num4 = Math.Min(double_22, num);
				return Math.Abs(value) * num4 * num4 * (3.0 * num - num4) / (6.0 * num3) * 1000.0;
			}
			return 0.0;
		}
		return 0.0;
	}

	[CompilerGenerated]
	private bool ti6c3Mr1VE5(HtLevel htLevel_0)
	{
		return htLevel_0.StoryIndex == Story;
	}

	[CompilerGenerated]
	private void KWQc39M7yfg(object object_2)
	{
		CurrentX = 0.0;
	}

	[CompilerGenerated]
	private void DJMc3xL9yNk(object object_2)
	{
		CurrentX = ClipStart;
	}

	[CompilerGenerated]
	private void QZ0c3m8ilN9(object object_2)
	{
		CurrentX = Length / 2.0;
	}

	[CompilerGenerated]
	private void Gofc3jf8Ln0(object object_2)
	{
		CurrentX = (IsColumn ? ClearHeight : Math.Max(0.0, Length - ClipEnd));
	}

	[CompilerGenerated]
	private void AfCc3NvpG8X(object object_2)
	{
		CurrentX = Length;
	}

	[CompilerGenerated]
	private bool X88c3cSKgt2((int, double, double, double, double, double, double, double, double) valueTuple_0)
	{
		return valueTuple_0.Item1 == Column.Id;
	}

	[CompilerGenerated]
	private bool lxXc3TYfM8H((int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double) valueTuple_0)
	{
		return valueTuple_0.Item1 == Beam.Id;
	}

	[CompilerGenerated]
	private bool qQqc33RsbjW(MemberForceRow memberForceRow_1)
	{
		return memberForceRow_1.ComboName == SelectedCase;
	}

	[CompilerGenerated]
	private bool QgXc3ZHCKaq((int, double, double, double, double, double, double, double, double) valueTuple_0)
	{
		return valueTuple_0.Item1 == Column.Id;
	}

	[CompilerGenerated]
	private bool U1Nc3PEQXAW((int, List<HtStationForce>, double, double, double, double, double, double, double, double, double, double) valueTuple_0)
	{
		return valueTuple_0.Item1 == Beam.Id;
	}

	internal static bool nIDaNt6trCY9ddMbSHwY()
	{
		return dpKgcM6t6D9OtcgG9vJC == null;
	}
}

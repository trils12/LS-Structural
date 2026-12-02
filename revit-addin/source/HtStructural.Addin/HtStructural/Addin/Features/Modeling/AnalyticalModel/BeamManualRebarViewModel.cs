using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class BeamManualRebarViewModel : ObservableObject
{
	private readonly HTAnalysisViewModel U8SccWBRuMo;

	private readonly Window Aclcc8mNMnd;

	[CompilerGenerated]
	private readonly ObservableCollection<HtBeam> rdicc5YGWvr = new ObservableCollection<HtBeam>();

	private HtBeam? hC0ccu6Aukv;

	private bool NTMcc15BlIo = true;

	private bool vHpcc7J0dpY;

	private double FvvccO3PaKg = 220.0;

	private string INTccqmWmNL = "--";

	private string B0bccgelUe3 = "--";

	private string rixccaiyi67 = "--";

	private string owsccKXGhPP = "--";

	[CompilerGenerated]
	private readonly RebarPositionSelection IWWccEIbWDx;

	[CompilerGenerated]
	private readonly RebarPositionSelection G42cc4wkGJJ;

	[CompilerGenerated]
	private readonly RebarPositionSelection kxTccok1Qj6;

	[CompilerGenerated]
	private readonly ObservableCollection<string> Ebwcckq5NNo = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> FJ9ccAc24dP = new ObservableCollection<string> { "φ6", "φ8", "φ10" };

	[CompilerGenerated]
	private readonly List<int> oMJccFZnjYS = new List<int> { 2, 4 };

	[CompilerGenerated]
	private readonly List<string> ixNccYtOCgO = new List<string> { "a80", "a100", "a120", "a150" };

	[CompilerGenerated]
	private readonly List<string> TPiccdAkEH4 = new List<string> { "a120", "a150", "a180", "a200", "a250" };

	[CompilerGenerated]
	private readonly List<string> nMTccpflIAO = new List<string> { "a100", "a120", "a150", "a180", "a200", "a250" };

	private string CG1cctH0qYv = "φ8";

	private int mEvcczININu = 2;

	private string uMUcTVxk9CM = "a100";

	private string WtZcTnh4M4m = "a200";

	private string Ns2cTsSDWDP = "a100";

	private string XH3cTH58TSc = "a150";

	private string NGMcTUhVolp = "φ8 a100/200";

	private bool IB4cTLqRC42;

	private string bW2cTCc4j9p = "VL = 0 kN";

	private string sqEcTiVChsn = "VM = 0 kN";

	private string umNcTeLnMIW = "VR = 0 kN";

	private string bL9cTlbXRsv = "--";

	private string yYvcTMFVMaB = "--";

	[CompilerGenerated]
	private readonly ICommand rBtcT9TfoiA;

	[CompilerGenerated]
	private readonly ICommand ynucTx4Ecyn;

	[CompilerGenerated]
	private readonly ICommand tcWcTm9Tgir;

	[CompilerGenerated]
	private readonly ICommand HQGcTjsdxQQ;

	private static object UiNsrI6tZyKWCW3QvUy0;

	public ObservableCollection<HtBeam> TargetBeams
	{
		[CompilerGenerated]
		get
		{
			return rdicc5YGWvr;
		}
	}

	public HtBeam? SelectedBeamItem
	{
		get
		{
			return hC0ccu6Aukv;
		}
		set
		{
			if (hC0ccu6Aukv != value)
			{
				hC0ccu6Aukv = value;
				OnPropertyChanged("SelectedBeamItem");
				OnPropertyChanged("SelectedBeamQuickInfo");
				qH9ccXf3fxH();
			}
		}
	}

	public bool IsMultiBeam => TargetBeams.Count > 1;

	public bool IsApplyToAll
	{
		get
		{
			return NTMcc15BlIo;
		}
		set
		{
			NTMcc15BlIo = value;
			OnPropertyChanged("IsApplyToAll");
		}
	}

	public bool IsAllowExtendedDiams
	{
		get
		{
			return vHpcc7J0dpY;
		}
		set
		{
			if (vHpcc7J0dpY != value)
			{
				vHpcc7J0dpY = value;
				OnPropertyChanged("IsAllowExtendedDiams");
				xbmccvAOV8X();
			}
		}
	}

	public string BeamCountSummary
	{
		get
		{
			if (TargetBeams.Count != 1)
			{
				return $"{TargetBeams.Count} dầm đang quét";
			}
			return "1 dầm đang chọn";
		}
	}

	public string SelectedBeamQuickInfo
	{
		get
		{
			if (SelectedBeamItem != null)
			{
				return $"{SelectedBeamItem.SectionDisplay} • L={SelectedBeamItem.L:F2}m • Tầng {SelectedBeamItem.Story}";
			}
			return "--";
		}
	}

	public double CustomBeamWidthMm
	{
		get
		{
			return FvvccO3PaKg;
		}
		set
		{
			if (Math.Abs(FvvccO3PaKg - value) > 0.1 && !(value < 50.0) && value <= 3000.0)
			{
				FvvccO3PaKg = value;
				OnPropertyChanged("CustomBeamWidthMm");
				LeftPos.BeamWidthMm = value;
				MidPos.BeamWidthMm = value;
				RightPos.BeamWidthMm = value;
				LeftPos.LgHcNYRdfPE();
				MidPos.LgHcNYRdfPE();
				RightPos.LgHcNYRdfPE();
			}
		}
	}

	public string SectionAndLengthDisplay
	{
		get
		{
			return INTccqmWmNL;
		}
		set
		{
			INTccqmWmNL = value;
			OnPropertyChanged("SectionAndLengthDisplay");
		}
	}

	public string StoryAndGroupDisplay
	{
		get
		{
			return B0bccgelUe3;
		}
		set
		{
			B0bccgelUe3 = value;
			OnPropertyChanged("StoryAndGroupDisplay");
		}
	}

	public string InternalForcesDisplay
	{
		get
		{
			return rixccaiyi67;
		}
		set
		{
			rixccaiyi67 = value;
			OnPropertyChanged("InternalForcesDisplay");
		}
	}

	public string VMaxDisplay
	{
		get
		{
			return owsccKXGhPP;
		}
		set
		{
			owsccKXGhPP = value;
			OnPropertyChanged("VMaxDisplay");
		}
	}

	public RebarPositionSelection LeftPos
	{
		[CompilerGenerated]
		get
		{
			return IWWccEIbWDx;
		}
	}

	public RebarPositionSelection MidPos
	{
		[CompilerGenerated]
		get
		{
			return G42cc4wkGJJ;
		}
	}

	public RebarPositionSelection RightPos
	{
		[CompilerGenerated]
		get
		{
			return kxTccok1Qj6;
		}
	}

	public ObservableCollection<string> StirrupOptions
	{
		[CompilerGenerated]
		get
		{
			return Ebwcckq5NNo;
		}
	}

	public ObservableCollection<string> AvailableStirrupDiamsDisplay
	{
		[CompilerGenerated]
		get
		{
			return FJ9ccAc24dP;
		}
	}

	public List<int> AvailableStirrupLegs
	{
		[CompilerGenerated]
		get
		{
			return oMJccFZnjYS;
		}
	}

	public List<string> AvailableGoiSpacingsDisplay
	{
		[CompilerGenerated]
		get
		{
			return ixNccYtOCgO;
		}
	}

	public List<string> AvailableNhipSpacingsDisplay
	{
		[CompilerGenerated]
		get
		{
			return TPiccdAkEH4;
		}
	}

	public List<string> AvailableUniformSpacingsDisplay
	{
		[CompilerGenerated]
		get
		{
			return nMTccpflIAO;
		}
	}

	public string SelectedStirrupDiamDisplay
	{
		get
		{
			return CG1cctH0qYv;
		}
		set
		{
			if (CG1cctH0qYv != value && !string.IsNullOrWhiteSpace(value))
			{
				CG1cctH0qYv = value.Trim();
				OnPropertyChanged("SelectedStirrupDiamDisplay");
				kBtccGfQCg8();
			}
		}
	}

	public int SelectedStirrupLegs
	{
		get
		{
			return mEvcczININu;
		}
		set
		{
			if (mEvcczININu != value && value > 0)
			{
				mEvcczININu = value;
				OnPropertyChanged("SelectedStirrupLegs");
				kBtccGfQCg8();
			}
		}
	}

	public string SelectedLeftSpacingDisplay
	{
		get
		{
			return uMUcTVxk9CM;
		}
		set
		{
			string text = Ntucchdj8pq(value);
			if (uMUcTVxk9CM != text)
			{
				uMUcTVxk9CM = text;
				OnPropertyChanged("SelectedLeftSpacingDisplay");
				kBtccGfQCg8();
			}
		}
	}

	public string SelectedMidSpacingDisplay
	{
		get
		{
			return WtZcTnh4M4m;
		}
		set
		{
			string text = Ntucchdj8pq(value);
			if (WtZcTnh4M4m != text)
			{
				WtZcTnh4M4m = text;
				OnPropertyChanged("SelectedMidSpacingDisplay");
				kBtccGfQCg8();
			}
		}
	}

	public string SelectedRightSpacingDisplay
	{
		get
		{
			return Ns2cTsSDWDP;
		}
		set
		{
			string text = Ntucchdj8pq(value);
			if (Ns2cTsSDWDP != text)
			{
				Ns2cTsSDWDP = text;
				OnPropertyChanged("SelectedRightSpacingDisplay");
				kBtccGfQCg8();
			}
		}
	}

	public string SelectedUniformSpacingDisplay
	{
		get
		{
			return XH3cTH58TSc;
		}
		set
		{
			string text = Ntucchdj8pq(value);
			if (XH3cTH58TSc != text)
			{
				XH3cTH58TSc = text;
				OnPropertyChanged("SelectedUniformSpacingDisplay");
				kBtccGfQCg8();
			}
		}
	}

	public string FullStirrupSummary
	{
		get
		{
			return NGMcTUhVolp;
		}
		private set
		{
			if (NGMcTUhVolp != value)
			{
				NGMcTUhVolp = value;
				OnPropertyChanged("FullStirrupSummary");
				OnPropertyChanged("SelectedStirrupPattern");
			}
		}
	}

	public bool IsUniformStirrup
	{
		get
		{
			return IB4cTLqRC42;
		}
		set
		{
			if (IB4cTLqRC42 != value)
			{
				IB4cTLqRC42 = value;
				OnPropertyChanged("IsUniformStirrup");
				kBtccGfQCg8();
			}
		}
	}

	public string SelectedStirrupPattern
	{
		get
		{
			return FullStirrupSummary;
		}
		set
		{
			sQcccwN006u(value);
		}
	}

	public string SelectedStirrupLeftPattern
	{
		get
		{
			if (!IsUniformStirrup)
			{
				return ((SelectedStirrupLegs <= 2) ? "" : $"{SelectedStirrupLegs}") + SelectedStirrupDiamDisplay + " " + SelectedLeftSpacingDisplay;
			}
			return FullStirrupSummary;
		}
	}

	public string SelectedStirrupMidPattern
	{
		get
		{
			if (IsUniformStirrup)
			{
				return FullStirrupSummary;
			}
			return ((SelectedStirrupLegs > 2) ? $"{SelectedStirrupLegs}" : "") + SelectedStirrupDiamDisplay + " " + SelectedMidSpacingDisplay;
		}
	}

	public string SelectedStirrupRightPattern
	{
		get
		{
			if (!IsUniformStirrup)
			{
				return ((SelectedStirrupLegs <= 2) ? "" : $"{SelectedStirrupLegs}") + SelectedStirrupDiamDisplay + " " + SelectedRightSpacingDisplay;
			}
			return FullStirrupSummary;
		}
	}

	public string VLeftDisplay
	{
		get
		{
			return bW2cTCc4j9p;
		}
		set
		{
			bW2cTCc4j9p = value;
			OnPropertyChanged("VLeftDisplay");
		}
	}

	public string VMidDisplay
	{
		get
		{
			return sqEcTiVChsn;
		}
		set
		{
			sqEcTiVChsn = value;
			OnPropertyChanged("VMidDisplay");
		}
	}

	public string VRightDisplay
	{
		get
		{
			return umNcTeLnMIW;
		}
		set
		{
			umNcTeLnMIW = value;
			OnPropertyChanged("VRightDisplay");
		}
	}

	public string CsTopSummary
	{
		get
		{
			return bL9cTlbXRsv;
		}
		set
		{
			bL9cTlbXRsv = value;
			OnPropertyChanged("CsTopSummary");
		}
	}

	public string CsBotSummary
	{
		get
		{
			return yYvcTMFVMaB;
		}
		set
		{
			yYvcTMFVMaB = value;
			OnPropertyChanged("CsBotSummary");
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return rBtcT9TfoiA;
		}
	}

	public ICommand ResetAutoCommand
	{
		[CompilerGenerated]
		get
		{
			return ynucTx4Ecyn;
		}
	}

	public ICommand SyncCsCommand
	{
		[CompilerGenerated]
		get
		{
			return tcWcTm9Tgir;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return HQGcTjsdxQQ;
		}
	}

	public void xbmccvAOV8X()
	{
		BeamRebarConfig beamRebarConfig2 = new BeamRebarConfigViewModel().Config ?? BeamRebarConfigViewModel.M3cjSs89Ujv();
		List<int> list = ((beamRebarConfig2.AvailableLongRebars != null && beamRebarConfig2.AvailableLongRebars.Count > 0) ? beamRebarConfig2.AvailableLongRebars.ToList() : new List<int> { 16, 18 });
		IEnumerable<int> diams = (vHpcc7J0dpY ? new List<int> { 14, 16, 18, 20, 22, 25, 28, 32 } : list);
		LeftPos.vWmcNE6G1Uo(diams, LeftPos.CsDiam, LeftPos.L1Diam, LeftPos.L2Diam, LeftPos.L3Diam);
		MidPos.vWmcNE6G1Uo(diams, MidPos.CsDiam, MidPos.L1Diam, MidPos.L2Diam, MidPos.L3Diam);
		RightPos.vWmcNE6G1Uo(diams, RightPos.CsDiam, RightPos.L1Diam, RightPos.L2Diam, RightPos.L3Diam);
	}

	public static string QcBccBQrmRa(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return "";
		}
		string text = raw.Trim();
		int num = text.IndexOf('(');
		if (num >= 0)
		{
			text = text.Substring(0, num).Trim();
		}
		int num2 = text.IndexOf('[');
		if (num2 >= 0)
		{
			text = text.Substring(0, num2).Trim();
		}
		int num3 = text.IndexOf('|');
		if (num3 >= 0)
		{
			text = text.Substring(0, num3).Trim();
		}
		return text.Trim();
	}

	private void kBtccGfQCg8()
	{
		string text = (string.IsNullOrWhiteSpace(SelectedStirrupDiamDisplay) ? "φ8" : SelectedStirrupDiamDisplay);
		if (!text.StartsWith("φ") && !text.StartsWith("d") && !text.StartsWith("D"))
		{
			text = "φ" + text;
		}
		string text2 = ((SelectedStirrupLegs <= 2) ? "" : $"{SelectedStirrupLegs}") + text;
		if (IsUniformStirrup)
		{
			string text3 = ((!string.IsNullOrWhiteSpace(SelectedUniformSpacingDisplay)) ? SelectedUniformSpacingDisplay : "a150");
			if (!text3.StartsWith("a", StringComparison.OrdinalIgnoreCase))
			{
				text3 = "a" + text3;
			}
			FullStirrupSummary = text2 + " " + text3;
		}
		else
		{
			string text4 = (string.IsNullOrWhiteSpace(SelectedLeftSpacingDisplay) ? "a100" : SelectedLeftSpacingDisplay);
			string text5 = (string.IsNullOrWhiteSpace(SelectedMidSpacingDisplay) ? "a200" : SelectedMidSpacingDisplay);
			string text6 = (string.IsNullOrWhiteSpace(SelectedRightSpacingDisplay) ? "a100" : SelectedRightSpacingDisplay);
			if (!text4.StartsWith("a", StringComparison.OrdinalIgnoreCase))
			{
				text4 = "a" + text4;
			}
			if (!text5.StartsWith("a", StringComparison.OrdinalIgnoreCase))
			{
				text5 = "a" + text5;
			}
			if (!text6.StartsWith("a", StringComparison.OrdinalIgnoreCase))
			{
				text6 = "a" + text6;
			}
			string text7 = text4.TrimStart('a', 'A');
			string value = text5.TrimStart('a', 'A');
			string text8 = text6.TrimStart('a', 'A');
			if (!(text7 == text8))
			{
				FullStirrupSummary = $"{text2} a{text7}/{value}/{text8}";
			}
			else
			{
				FullStirrupSummary = $"{text2} a{text7}/{value}";
			}
		}
		OnPropertyChanged("SelectedStirrupLeftPattern");
		OnPropertyChanged("SelectedStirrupMidPattern");
		OnPropertyChanged("SelectedStirrupRightPattern");
	}

	public static string Ntucchdj8pq(string? raw)
	{
		if (string.IsNullOrWhiteSpace(raw))
		{
			return "a100";
		}
		Match match = Regex.Match(raw.Trim().ToLowerInvariant(), "\\d+");
		if (match.Success)
		{
			return "a" + match.Value;
		}
		return "a100";
	}

	public void sQcccwN006u(string? string_15, string? string_16 = null, string? string_17 = null, string? string_18 = null, BeamRebarConfig? beamRebarConfig_0 = null)
	{
		if (beamRebarConfig_0 == null || beamRebarConfig_0.AvailableStirrupRebars == null || beamRebarConfig_0.AvailableStirrupRebars.Count <= 0)
		{
			if (AvailableStirrupDiamsDisplay.Count == 0)
			{
				AvailableStirrupDiamsDisplay.Add("φ6");
				AvailableStirrupDiamsDisplay.Add("φ8");
				AvailableStirrupDiamsDisplay.Add("φ10");
			}
		}
		else
		{
			List<int> list = (from x in beamRebarConfig_0.AvailableStirrupRebars.Distinct()
				orderby x
				select x).ToList();
			AvailableStirrupDiamsDisplay.Clear();
			foreach (int item in list)
			{
				AvailableStirrupDiamsDisplay.Add($"φ{item}");
			}
		}
		string text = QcBccBQrmRa(string_15);
		if (string.IsNullOrWhiteSpace(text))
		{
			text = "φ8 a100/200";
		}
		int num = 2;
		Match match = Regex.Match(text, "^(\\d+)\\s*[φdD]");
		if (match.Success && int.TryParse(match.Groups[1].Value, out var result) && result >= 2)
		{
			num = result;
		}
		mEvcczININu = num;
		OnPropertyChanged("SelectedStirrupLegs");
		Match match2 = Regex.Match(text, "[φdD](\\d+)");
		string text2 = "φ8";
		if (match2.Success)
		{
			text2 = "φ" + match2.Groups[1].Value;
		}
		if (!AvailableStirrupDiamsDisplay.Contains(text2))
		{
			AvailableStirrupDiamsDisplay.Add(text2);
		}
		CG1cctH0qYv = text2;
		OnPropertyChanged("SelectedStirrupDiamDisplay");
		bool flag = false;
		string text3 = "a100";
		string text4 = "a200";
		string text5 = "a100";
		string xH3cTH58TSc = "a150";
		Match match3 = Regex.Match(Regex.Replace(text, "^\\s*(\\d*\\s*[φdD]\\d+)\\s*", ""), "[aA]?(\\d+)(?:[/-][aA]?(\\d+))?(?:[/-][aA]?(\\d+))?");
		if (match3.Success)
		{
			string value = match3.Groups[1].Value;
			string text6 = (match3.Groups[2].Success ? match3.Groups[2].Value : "");
			string text7 = ((!match3.Groups[3].Success) ? "" : match3.Groups[3].Value);
			if (!string.IsNullOrEmpty(text6))
			{
				if (string.IsNullOrEmpty(text7))
				{
					flag = false;
					text3 = "a" + value;
					text4 = "a" + text6;
					text5 = "a" + value;
				}
				else
				{
					flag = false;
					text3 = "a" + value;
					text4 = "a" + text6;
					text5 = "a" + text7;
				}
			}
			else
			{
				flag = text.IndexOf("đều", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("deu", StringComparison.OrdinalIgnoreCase) >= 0;
				xH3cTH58TSc = "a" + value;
				text3 = "a" + value;
				text4 = "a" + value;
				text5 = "a" + value;
			}
		}
		if (!string.IsNullOrWhiteSpace(string_16) && !string.IsNullOrWhiteSpace(string_17) && !string.IsNullOrWhiteSpace(string_18))
		{
			string input = Regex.Replace(string_16, "^\\s*(\\d*\\s*[φdD]\\d+)\\s*", "");
			string input2 = Regex.Replace(string_17, "^\\s*(\\d*\\s*[φdD]\\d+)\\s*", "");
			string input3 = Regex.Replace(string_18, "^\\s*(\\d*\\s*[φdD]\\d+)\\s*", "");
			Match match4 = Regex.Match(input, "[aA]?(\\d+)");
			Match match5 = Regex.Match(input2, "[aA]?(\\d+)");
			Match match6 = Regex.Match(input3, "[aA]?(\\d+)");
			if (match4.Success && match5.Success && match6.Success)
			{
				text3 = "a" + match4.Groups[1].Value;
				text4 = "a" + match5.Groups[1].Value;
				text5 = "a" + match6.Groups[1].Value;
				if (text3 != text4 || text4 != text5)
				{
					flag = false;
				}
				else if (flag)
				{
					xH3cTH58TSc = text3;
				}
			}
		}
		IB4cTLqRC42 = flag;
		XH3cTH58TSc = xH3cTH58TSc;
		uMUcTVxk9CM = text3;
		WtZcTnh4M4m = text4;
		Ns2cTsSDWDP = text5;
		OnPropertyChanged("IsUniformStirrup");
		OnPropertyChanged("SelectedUniformSpacingDisplay");
		OnPropertyChanged("SelectedLeftSpacingDisplay");
		OnPropertyChanged("SelectedMidSpacingDisplay");
		OnPropertyChanged("SelectedRightSpacingDisplay");
		kBtccGfQCg8();
	}

	public BeamManualRebarViewModel(HTAnalysisViewModel hTAnalysisViewModel_1, List<HtBeam> list_4, Window window_1)
	{
		U8SccWBRuMo = hTAnalysisViewModel_1;
		Aclcc8mNMnd = window_1;
		IWWccEIbWDx = new RebarPositionSelection("Left", "GỐI TRÁI (TOP)", iRBcc0nmf0x);
		G42cc4wkGJJ = new RebarPositionSelection("Mid", "NHỊP (BOT)", iRBcc0nmf0x);
		kxTccok1Qj6 = new RebarPositionSelection("Right", "GỐI PHẢI (TOP)", iRBcc0nmf0x);
		rBtcT9TfoiA = new RelayCommand((object object_2) =>
		{
			ExecuteApply();
		});
		ynucTx4Ecyn = new RelayCommand((object object_2) =>
		{
			KQxcc25iqtw();
		});
		tcWcTm9Tgir = new RelayCommand((object object_2) =>
		{
			PwYccr0FlyP();
		});
		HQGcTjsdxQQ = new RelayCommand((object object_2) =>
		{
			Aclcc8mNMnd.Close();
		});
		hqoccQWFiaC();
		GQacc6xkSGn(list_4);
	}

	private void hqoccQWFiaC()
	{
		StirrupOptions.Clear();
		StirrupOptions.Add("φ8 a100/200");
		StirrupOptions.Add("φ8 a150");
		StirrupOptions.Add("φ8 a100");
		StirrupOptions.Add("φ8 a200");
		StirrupOptions.Add("φ10 a100/200");
		StirrupOptions.Add("φ10 a150");
		StirrupOptions.Add("φ10 a100");
		StirrupOptions.Add("φ6 a100/200");
		StirrupOptions.Add("φ6 a150");
	}

	public void GQacc6xkSGn(List<HtBeam> list_4)
	{
		TargetBeams.Clear();
		if (list_4 != null && list_4.Count > 0)
		{
			foreach (HtBeam item in list_4)
			{
				TargetBeams.Add(item);
			}
		}
		OnPropertyChanged("IsMultiBeam");
		OnPropertyChanged("BeamCountSummary");
		SelectedBeamItem = TargetBeams.FirstOrDefault();
	}

	private void PwYccr0FlyP()
	{
		HtBeam selectedBeamItem = SelectedBeamItem;
		if (selectedBeamItem != null)
		{
			int num;
			if (MidPos.CsDiam > 0)
			{
				num = MidPos.CsDiam;
			}
			else
			{
				num = ((LeftPos.CsDiam <= 0) ? 16 : LeftPos.CsDiam);
			}
			int csCount = ((MidPos.CsCount <= 0) ? 2 : MidPos.CsCount);
			LeftPos.CsCount = csCount;
			LeftPos.CsDiam = num;
			MidPos.CsCount = csCount;
			MidPos.CsDiam = num;
			RightPos.CsCount = csCount;
			RightPos.CsDiam = num;
			BeamRebarConfig beamRebarConfig2 = new BeamRebarConfigViewModel().Config ?? BeamRebarConfigViewModel.M3cjSs89Ujv();
			if (beamRebarConfig2.AvailableLongRebars == null || beamRebarConfig2.AvailableLongRebars.Count == 0)
			{
				beamRebarConfig2.AvailableLongRebars = new List<int> { 14, 16, 18, 20, 22, 25 };
			}
			double num2 = Math.Max(selectedBeamItem.Width * 1000.0, 100.0);
			double double_ = Math.Max(selectedBeamItem.Height * 1000.0, 100.0);
			LeftPos.BeamWidthMm = num2;
			MidPos.BeamWidthMm = num2;
			RightPos.BeamWidthMm = num2;
			double double_2 = ((selectedBeamItem.DesignMleft <= 0.0) ? Math.Abs(selectedBeamItem.Mleft) : selectedBeamItem.DesignMleft);
			double double_3 = ((selectedBeamItem.DesignMmid <= 0.0) ? Math.Abs(selectedBeamItem.Mmid) : selectedBeamItem.DesignMmid);
			double double_4 = ((selectedBeamItem.DesignMright <= 0.0) ? Math.Abs(selectedBeamItem.Mright) : selectedBeamItem.DesignMright);
			List<RebarLayoutOption> list_ = BeamRebarSelector.tiVNK6bVXrI(num2, double_, LeftPos.AsReq, beamRebarConfig2, bool_0: true, double_2, "", num);
			List<RebarLayoutOption> list_2 = BeamRebarSelector.tiVNK6bVXrI(num2, double_, MidPos.AsReq, beamRebarConfig2, bool_0: false, double_3, "", num);
			List<RebarLayoutOption> list_3 = BeamRebarSelector.tiVNK6bVXrI(num2, double_, RightPos.AsReq, beamRebarConfig2, bool_0: true, double_4, "", num);
			LeftPos.vWmcNE6G1Uo(beamRebarConfig2.AvailableLongRebars, num);
			MidPos.vWmcNE6G1Uo(beamRebarConfig2.AvailableLongRebars, num);
			RightPos.vWmcNE6G1Uo(beamRebarConfig2.AvailableLongRebars, num);
			LeftPos.qk2cNkaQeQt(list_, LeftPos.FullPattern);
			MidPos.qk2cNkaQeQt(list_2, MidPos.FullPattern);
			RightPos.qk2cNkaQeQt(list_3, RightPos.FullPattern);
			iRBcc0nmf0x();
		}
	}

	private void qH9ccXf3fxH()
	{
		HtBeam b = SelectedBeamItem;
		BeamRebarConfig beamRebarConfig2;
		int num7;
		List<RebarLayoutOption> list;
		List<RebarLayoutOption> list2;
		List<RebarLayoutOption> list3;
		object obj;
		if (b != null)
		{
			double num = Math.Max(b.Width * 1000.0, 100.0);
			double double_ = Math.Max(b.Height * 1000.0, 100.0);
			FvvccO3PaKg = num;
			OnPropertyChanged("CustomBeamWidthMm");
			LeftPos.BeamWidthMm = num;
			MidPos.BeamWidthMm = num;
			RightPos.BeamWidthMm = num;
			double num2 = ((b.DesignMleft <= 0.0) ? Math.Abs(b.Mleft) : b.DesignMleft);
			double num3 = ((b.DesignMmid <= 0.0) ? Math.Abs(b.Mmid) : b.DesignMmid);
			double num4 = ((b.DesignMright <= 0.0) ? Math.Abs(b.Mright) : b.DesignMright);
			double num5 = ((b.DesignVleft <= 0.0) ? Math.Abs(b.Vleft) : b.DesignVleft);
			double num6 = ((b.DesignVright <= 0.0) ? Math.Abs(b.Vright) : b.DesignVright);
			double value = ((b.DesignVmax <= 0.0) ? Math.Max(num5, num6) : b.DesignVmax);
			string value2 = ((!string.IsNullOrEmpty(b.DesignGoverningCombo)) ? (" [" + b.DesignGoverningCombo + "]") : "");
			SectionAndLengthDisplay = $"{b.SectionDisplay} (L = {b.L:F2}m)";
			StoryAndGroupDisplay = $"Tầng {b.Story} • Nhóm {b.GroupName ?? b.Name}";
			InternalForcesDisplay = $"ML={num2:F1} | MM={num3:F1} | MR={num4:F1} kNm{value2}";
			VMaxDisplay = $"Vmax = {value:F1} kN";
			VLeftDisplay = $"VL = {num5:F1} kN";
			double value3 = ((b.Stations != null && b.Stations.Count > 0) ? Math.Abs(b.Stations.OrderBy((HtStationForce st) => Math.Abs(st.X - b.L / 2.0)).FirstOrDefault()?.V ?? 0.0) : (Math.Abs(num5 - num6) / 2.0));
			VMidDisplay = $"VM ≈ {value3:F1} kN";
			VRightDisplay = $"VR = {num6:F1} kN";
			LeftPos.AsReq = b.AsReqLeft;
			MidPos.AsReq = b.AsReqMid;
			RightPos.AsReq = b.AsReqRight;
			beamRebarConfig2 = new BeamRebarConfigViewModel().Config ?? BeamRebarConfigViewModel.M3cjSs89Ujv();
			if (beamRebarConfig2.AvailableLongRebars == null || beamRebarConfig2.AvailableLongRebars.Count == 0)
			{
				beamRebarConfig2.AvailableLongRebars = new List<int> { 14, 16, 18, 20, 22, 25 };
			}
			if (beamRebarConfig2.AvailableStirrupRebars == null || beamRebarConfig2.AvailableStirrupRebars.Count == 0)
			{
				beamRebarConfig2.AvailableStirrupRebars = new List<int> { 6, 8, 10 };
			}
			num7 = 16;
			if (!string.IsNullOrEmpty(b.RebarBottomMid))
			{
				num7 = HTAnalysisViewModel.ASaNFEGXjgc(b.RebarBottomMid);
			}
			else if (!string.IsNullOrEmpty(b.RebarTopLeft))
			{
				num7 = HTAnalysisViewModel.ASaNFEGXjgc(b.RebarTopLeft);
			}
			if (num7 <= 0)
			{
				num7 = 16;
			}
			list = BeamRebarSelector.tiVNK6bVXrI(num, double_, LeftPos.AsReq, beamRebarConfig2, bool_0: true, num2, "", num7);
			list2 = BeamRebarSelector.tiVNK6bVXrI(num, double_, MidPos.AsReq, beamRebarConfig2, bool_0: false, num3, "", num7);
			list3 = BeamRebarSelector.tiVNK6bVXrI(num, double_, RightPos.AsReq, beamRebarConfig2, bool_0: true, num4, "", num7);
			if (!string.IsNullOrEmpty(b.RebarTopLeft))
			{
				obj = b.RebarTopLeft;
			}
			else
			{
				RebarLayoutOption? rebarLayoutOption = list.FirstOrDefault();
				if (rebarLayoutOption == null)
				{
					obj = null;
				}
				else
				{
					obj = rebarLayoutOption.RebarPattern;
					if (obj != null)
					{
						goto IL_0590;
					}
				}
				obj = $"2d{num7}";
			}
			goto IL_0590;
		}
		SectionAndLengthDisplay = "--";
		StoryAndGroupDisplay = "--";
		InternalForcesDisplay = "--";
		VMaxDisplay = "--";
		LeftPos.BeamWidthMm = 200.0;
		MidPos.BeamWidthMm = 200.0;
		RightPos.BeamWidthMm = 200.0;
		LeftPos.AsReq = 0.0;
		MidPos.AsReq = 0.0;
		RightPos.AsReq = 0.0;
		LeftPos.Options.Clear();
		MidPos.Options.Clear();
		RightPos.Options.Clear();
		return;
		IL_0604:
		object obj2;
		string string_ = (string)obj2;
		string string_2 = (string.IsNullOrEmpty(b.RebarStirrup) ? "φ8 a100/200" : b.RebarStirrup);
		sQcccwN006u(string_2, b.RebarStirrupLeft, b.RebarStirrupMid, b.RebarStirrupRight, beamRebarConfig2);
		LeftPos.vWmcNE6G1Uo(beamRebarConfig2.AvailableLongRebars, num7);
		MidPos.vWmcNE6G1Uo(beamRebarConfig2.AvailableLongRebars, num7);
		RightPos.vWmcNE6G1Uo(beamRebarConfig2.AvailableLongRebars, num7);
		string string_3;
		LeftPos.qk2cNkaQeQt(list, string_3);
		string string_4;
		MidPos.qk2cNkaQeQt(list2, string_4);
		RightPos.qk2cNkaQeQt(list3, string_);
		xbmccvAOV8X();
		iRBcc0nmf0x();
		return;
		IL_0590:
		string_3 = (string)obj;
		object obj3;
		if (!string.IsNullOrEmpty(b.RebarBottomMid))
		{
			obj3 = b.RebarBottomMid;
		}
		else
		{
			RebarLayoutOption? rebarLayoutOption2 = list2.FirstOrDefault();
			if (rebarLayoutOption2 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = rebarLayoutOption2.RebarPattern;
				if (obj3 != null)
				{
					goto IL_05b2;
				}
			}
			obj3 = $"2d{num7}";
		}
		goto IL_05b2;
		IL_05b2:
		string_4 = (string)obj3;
		if (string.IsNullOrEmpty(b.RebarTopRight))
		{
			RebarLayoutOption? rebarLayoutOption3 = list3.FirstOrDefault();
			if (rebarLayoutOption3 != null)
			{
				obj2 = rebarLayoutOption3.RebarPattern;
				if (obj2 != null)
				{
					goto IL_0604;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = $"2d{num7}";
		}
		else
		{
			obj2 = b.RebarTopRight;
		}
		goto IL_0604;
	}

	private void iRBcc0nmf0x()
	{
		string csTopSummary = ((LeftPos.CsCount <= 0) ? "--" : $"{LeftPos.CsCount}d{LeftPos.CsDiam}");
		string csBotSummary = ((MidPos.CsCount > 0) ? $"{MidPos.CsCount}d{MidPos.CsDiam}" : "--");
		CsTopSummary = csTopSummary;
		CsBotSummary = csBotSummary;
	}

	private void ExecuteApply()
	{
		if (TargetBeams.Count != 0 || SelectedBeamItem != null)
		{
			List<HtBeam> list;
			if (IsApplyToAll && TargetBeams.Count > 1)
			{
				list = TargetBeams.ToList();
			}
			else
			{
				list = ((SelectedBeamItem == null) ? new List<HtBeam>() : new List<HtBeam> { SelectedBeamItem });
			}
			if (list.Count == 0)
			{
				return;
			}
			string text = QcBccBQrmRa(LeftPos.FullPattern);
			string text2 = QcBccBQrmRa(MidPos.FullPattern);
			string text3 = QcBccBQrmRa(RightPos.FullPattern);
			string fullStirrupSummary = FullStirrupSummary;
			string selectedStirrupLeftPattern = SelectedStirrupLeftPattern;
			string selectedStirrupMidPattern = SelectedStirrupMidPattern;
			string selectedStirrupRightPattern = SelectedStirrupRightPattern;
			string rebarTopMid = ((LeftPos.CsCount <= 0) ? HTAnalysisViewModel.vJHNFK6ERjo(text) : $"{LeftPos.CsCount}d{LeftPos.CsDiam}");
			string text4 = ((MidPos.CsCount <= 0) ? HTAnalysisViewModel.vJHNFK6ERjo(text2) : $"{MidPos.CsCount}d{MidPos.CsDiam}");
			foreach (HtBeam b in list)
			{
				b.RebarTopLeft = text;
				b.RebarBottomMid = text2;
				b.RebarTopRight = text3;
				b.RebarStirrup = fullStirrupSummary;
				b.RebarStirrupLeft = selectedStirrupLeftPattern;
				b.RebarStirrupMid = selectedStirrupMidPattern;
				b.RebarStirrupRight = selectedStirrupRightPattern;
				b.RebarTopMid = rebarTopMid;
				b.RebarBottomLeft = text4;
				b.RebarBottomRight = text4;
				b.IsManualOverride = true;
				BeamDesignRow beamDesignRow2 = U8SccWBRuMo.BeamRebarResults.FirstOrDefault((BeamDesignRow r) => (b.Id > 0 && r.BeamId == b.Id) || r.ElementName == b.Name);
				if (beamDesignRow2 != null)
				{
					beamDesignRow2.RebarChosenLeft = text;
					beamDesignRow2.RebarChosenMid = text2;
					beamDesignRow2.RebarChosenRight = text3;
					beamDesignRow2.StirrupAsw = fullStirrupSummary;
					beamDesignRow2.IsManualOverride = true;
					double num = BeamBatchItem.ParseRebarArea(text);
					double num2 = BeamBatchItem.ParseRebarArea(text2);
					double num3 = BeamBatchItem.ParseRebarArea(text3);
					bool flag = (!(beamDesignRow2.AsLeft > 0.0) || !(num < beamDesignRow2.AsLeft * 0.98)) && (!(beamDesignRow2.AsMid > 0.0) || num2 >= beamDesignRow2.AsMid * 0.98) && (!(beamDesignRow2.AsRight > 0.0) || num3 >= beamDesignRow2.AsRight * 0.98);
					beamDesignRow2.Status = (flag ? "PASS" : "THIẾU THÉP");
				}
				DesignSummaryRow hmldOwNhgl5JNO9UZu59 = U8SccWBRuMo.RebarDemands.FirstOrDefault((DesignSummaryRow d) => d.ElementName == b.Name && d.Story == b.Story);
				if (hmldOwNhgl5JNO9UZu59 != null)
				{
					hmldOwNhgl5JNO9UZu59.RebarChosenLeft = text;
					hmldOwNhgl5JNO9UZu59.RebarChosenMid = text2;
					hmldOwNhgl5JNO9UZu59.RebarChosenRight = text3;
					hmldOwNhgl5JNO9UZu59.StirrupAsw = fullStirrupSummary;
					if (beamDesignRow2 != null)
					{
						hmldOwNhgl5JNO9UZu59.Status = beamDesignRow2.Status;
					}
				}
				if (U8SccWBRuMo.FoundationEngine != null)
				{
					HtTieBeamModel htTieBeamModel = U8SccWBRuMo.FoundationEngine.TieBeams.FirstOrDefault((HtTieBeamModel x) => x.Name == b.Name || x.Id == b.Id);
					if (htTieBeamModel != null)
					{
						htTieBeamModel.RebarTopStart = text;
						htTieBeamModel.RebarBottomMid = text2;
						htTieBeamModel.RebarTopEnd = text3;
						htTieBeamModel.RebarStirrup = fullStirrupSummary;
						htTieBeamModel.IsManualOverride = true;
					}
					HtStripFootingModel htStripFootingModel = U8SccWBRuMo.FoundationEngine.StripFootings.FirstOrDefault((HtStripFootingModel x) => x.Name == b.Name || x.Id == b.Id);
					if (htStripFootingModel != null)
					{
						htStripFootingModel.RebarTopLeft = text;
						htStripFootingModel.RebarBottomMid = text2;
						htStripFootingModel.RebarTopRight = text3;
						htStripFootingModel.RebarStirrup = fullStirrupSummary;
						htStripFootingModel.IsManualOverride = true;
					}
				}
			}
			U8SccWBRuMo.zfYNFI1M0Ok();
			U8SccWBRuMo.StatusMessage = $"Da ap dung bo tri thep thu cong cho {list.Count} dam tren mat bang HTAnalysis.";
			Aclcc8mNMnd.Close();
		}
		else
		{
			MessageBox.Show("Khong co dam nao duoc chon de ap dung.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void KQxcc25iqtw()
	{
		List<HtBeam> list;
		if (IsApplyToAll && TargetBeams.Count > 1)
		{
			list = TargetBeams.ToList();
		}
		else
		{
			list = ((SelectedBeamItem == null) ? new List<HtBeam>() : new List<HtBeam> { SelectedBeamItem });
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (HtBeam b in list)
		{
			b.IsManualOverride = false;
			if (U8SccWBRuMo.FoundationEngine != null)
			{
				HtTieBeamModel htTieBeamModel = U8SccWBRuMo.FoundationEngine.TieBeams.FirstOrDefault((HtTieBeamModel x) => x.Name == b.Name || x.Id == b.Id);
				if (htTieBeamModel != null)
				{
					htTieBeamModel.IsManualOverride = false;
				}
				HtStripFootingModel htStripFootingModel = U8SccWBRuMo.FoundationEngine.StripFootings.FirstOrDefault((HtStripFootingModel x) => x.Name == b.Name || x.Id == b.Id);
				if (htStripFootingModel != null)
				{
					htStripFootingModel.IsManualOverride = false;
				}
			}
		}
		U8SccWBRuMo.Md9NYt60s7u(bool_110: false);
		U8SccWBRuMo.zfYNFI1M0Ok();
		qH9ccXf3fxH();
		U8SccWBRuMo.StatusMessage = $"Da mo khoa va tinh lai thep tu dong cho {list.Count} dam.";
	}

	[CompilerGenerated]
	private void fZTccf0G6I0(object object_2)
	{
		ExecuteApply();
	}

	[CompilerGenerated]
	private void tkVccIgksjY(object object_2)
	{
		KQxcc25iqtw();
	}

	[CompilerGenerated]
	private void YsCccyAiufV(object object_2)
	{
		PwYccr0FlyP();
	}

	[CompilerGenerated]
	private void BfVccSFwCQi(object object_2)
	{
		Aclcc8mNMnd.Close();
	}

	internal static bool D39cvC6tPUdunqsikOmR()
	{
		return UiNsrI6tZyKWCW3QvUy0 == null;
	}
}

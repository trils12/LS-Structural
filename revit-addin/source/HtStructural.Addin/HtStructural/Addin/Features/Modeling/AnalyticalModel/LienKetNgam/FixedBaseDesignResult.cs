using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public sealed class FixedBaseDesignResult : INotifyPropertyChanged
{
	private FixedBaseContactState Xe7xfbNMK6U;

	private double FLKxfvY5j29;

	private double inTxfBWfX8E;

	private double I6LxfG0T9j4;

	private double jSGxfhd89SL;

	private double f9hxfwd3jJK;

	private double mSbxfQGIOWk;

	private double wJgxf6VeSOD;

	private double SKLxfrwvNkh;

	private double rZQxfX1p0V8;

	private double cAyxf0wP7mg;

	private double S6txf2TgxE1;

	private double EqtxffaEXYy;

	private double QgJxfIveFwF;

	private FixedBaseCheckState JESxfyF3Y6w;

	private string GGwxfSXddcI = "1_ULS2";

	private string DZdxfWws0Fv = "";

	private string bSRxf8dJO5B = "";

	[CompilerGenerated]
	private readonly List<string> PYIxf5peOSP = new List<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseCheckItem> naaxfu56cFI = new ObservableCollection<FixedBaseCheckItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBasePlatePanelResult> babxf10c0nN = new ObservableCollection<FixedBasePlatePanelResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseBoltResult> oOLxf70GTlO = new ObservableCollection<FixedBaseBoltResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseComboResult> ExQxfON5FKI = new ObservableCollection<FixedBaseComboResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<FixedBaseExplanationStep> doQxfqtJAJM = new ObservableCollection<FixedBaseExplanationStep>();

	private static object sIH2km6jCWFLiUUrjLni;

	public FixedBaseContactState ContactState
	{
		get
		{
			return Xe7xfbNMK6U;
		}
		set
		{
			Xe7xfbNMK6U = value;
			cTfxfD8ombj("ContactState");
		}
	}

	public double NeutralAxisXMm
	{
		get
		{
			return FLKxfvY5j29;
		}
		set
		{
			FLKxfvY5j29 = value;
			cTfxfD8ombj("NeutralAxisXMm");
		}
	}

	public double CompressionForceCKn
	{
		get
		{
			return inTxfBWfX8E;
		}
		set
		{
			inTxfBWfX8E = value;
			cTfxfD8ombj("CompressionForceCKn");
		}
	}

	public double TensionForceTKn
	{
		get
		{
			return I6LxfG0T9j4;
		}
		set
		{
			I6LxfG0T9j4 = value;
			cTfxfD8ombj("TensionForceTKn");
		}
	}

	public double MaxBoltTensionKn
	{
		get
		{
			return jSGxfhd89SL;
		}
		set
		{
			jSGxfhd89SL = value;
			cTfxfD8ombj("MaxBoltTensionKn");
		}
	}

	public double MaxBearingStressMpa
	{
		get
		{
			return f9hxfwd3jJK;
		}
		set
		{
			f9hxfwd3jJK = value;
			cTfxfD8ombj("MaxBearingStressMpa");
		}
	}

	public double LimitBearingStressMpa
	{
		get
		{
			return mSbxfQGIOWk;
		}
		set
		{
			mSbxfQGIOWk = value;
			cTfxfD8ombj("LimitBearingStressMpa");
		}
	}

	public double MaxPlateThicknessReqMm
	{
		get
		{
			return wJgxf6VeSOD;
		}
		set
		{
			wJgxf6VeSOD = value;
			cTfxfD8ombj("MaxPlateThicknessReqMm");
		}
	}

	public double MaxWeldStressMpa
	{
		get
		{
			return SKLxfrwvNkh;
		}
		set
		{
			SKLxfrwvNkh = value;
			cTfxfD8ombj("MaxWeldStressMpa");
		}
	}

	public double MaxShearRatio
	{
		get
		{
			return rZQxfX1p0V8;
		}
		set
		{
			rZQxfX1p0V8 = value;
			cTfxfD8ombj("MaxShearRatio");
		}
	}

	public double MaxFlangeForceKn
	{
		get
		{
			return cAyxf0wP7mg;
		}
		set
		{
			cAyxf0wP7mg = value;
			cTfxfD8ombj("MaxFlangeForceKn");
		}
	}

	public double CantileverStripMomentNmm
	{
		get
		{
			return S6txf2TgxE1;
		}
		set
		{
			S6txf2TgxE1 = value;
			cTfxfD8ombj("CantileverStripMomentNmm");
		}
	}

	public double CantileverStripThickReqMm
	{
		get
		{
			return EqtxffaEXYy;
		}
		set
		{
			EqtxffaEXYy = value;
			cTfxfD8ombj("CantileverStripThickReqMm");
		}
	}

	public double OverallRatio
	{
		get
		{
			return QgJxfIveFwF;
		}
		set
		{
			QgJxfIveFwF = value;
			cTfxfD8ombj("OverallRatio");
			cTfxfD8ombj("OverallRatioPercentText");
		}
	}

	public string OverallRatioPercentText => $"{QgJxfIveFwF * 100.0:F2}%";

	public FixedBaseCheckState OverallState
	{
		get
		{
			return JESxfyF3Y6w;
		}
		set
		{
			JESxfyF3Y6w = value;
			cTfxfD8ombj("OverallState");
		}
	}

	public string GoverningComboName
	{
		get
		{
			return GGwxfSXddcI;
		}
		set
		{
			GGwxfSXddcI = value;
			cTfxfD8ombj("GoverningComboName");
		}
	}

	public string SummaryMessage
	{
		get
		{
			return DZdxfWws0Fv;
		}
		set
		{
			DZdxfWws0Fv = value;
			cTfxfD8ombj("SummaryMessage");
			cTfxfD8ombj("OverallText");
		}
	}

	public string OverallText => DZdxfWws0Fv;

	public string FullExplanationText
	{
		get
		{
			return bSRxf8dJO5B;
		}
		set
		{
			bSRxf8dJO5B = value;
			cTfxfD8ombj("FullExplanationText");
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return PYIxf5peOSP;
		}
	}

	public double AllowableBearingStressMpa => mSbxfQGIOWk;

	public double LimitBearingMpa => mSbxfQGIOWk;

	public double CompressedLengthMm => FLKxfvY5j29;

	public double RequiredPlateThicknessMm => wJgxf6VeSOD;

	public double AllowableBoltTensionKn
	{
		get
		{
			if (CheckItems?.FirstOrDefault((FixedBaseCheckItem x) => x.Formula.Contains("P_max") || x.Name.Contains("kéo")) != null)
			{
				return 0.0;
			}
			return 0.0;
		}
	}

	public string GoverningPanelId
	{
		get
		{
			ObservableCollection<FixedBasePlatePanelResult> panels = Panels;
			object obj;
			if (panels != null)
			{
				FixedBasePlatePanelResult? fixedBasePlatePanelResult = panels.FirstOrDefault((FixedBasePlatePanelResult x) => x.IsGoverning);
				if (fixedBasePlatePanelResult == null)
				{
					obj = null;
				}
				else
				{
					obj = fixedBasePlatePanelResult.ShortCode;
					if (obj != null)
					{
						goto IL_0049;
					}
				}
			}
			else
			{
				obj = null;
			}
			obj = "Ô 1A";
			goto IL_0049;
			IL_0049:
			return (string)obj;
		}
	}

	public string CriticalCheckName
	{
		get
		{
			ObservableCollection<FixedBaseCheckItem> checkItems = CheckItems;
			object obj;
			if (checkItems == null)
			{
				obj = null;
			}
			else
			{
				FixedBaseCheckItem? fixedBaseCheckItem = checkItems.OrderByDescending((FixedBaseCheckItem x) => x.Ratio).FirstOrDefault();
				if (fixedBaseCheckItem == null)
				{
					obj = null;
				}
				else
				{
					obj = fixedBaseCheckItem.Name;
					if (obj != null)
					{
						goto IL_004c;
					}
				}
			}
			obj = "Ép mặt bê tông móng ULS";
			goto IL_004c;
			IL_004c:
			return (string)obj;
		}
	}

	public string OverallEvaluation
	{
		get
		{
			if (OverallState == FixedBaseCheckState.Pass)
			{
				return "Đạt";
			}
			return "Không đạt";
		}
	}

	public ObservableCollection<FixedBaseCheckItem> CheckItems
	{
		[CompilerGenerated]
		get
		{
			return naaxfu56cFI;
		}
	}

	public ObservableCollection<FixedBasePlatePanelResult> Panels
	{
		[CompilerGenerated]
		get
		{
			return babxf10c0nN;
		}
	}

	public ObservableCollection<FixedBaseBoltResult> BoltForces
	{
		[CompilerGenerated]
		get
		{
			return oOLxf70GTlO;
		}
	}

	public ObservableCollection<FixedBaseComboResult> ComboResults
	{
		[CompilerGenerated]
		get
		{
			return ExQxfON5FKI;
		}
	}

	public ObservableCollection<FixedBaseExplanationStep> ExplanationSteps
	{
		[CompilerGenerated]
		get
		{
			return doQxfqtJAJM;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void cTfxfD8ombj([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool fp13ql6jixmOvRyNMZ6V()
	{
		return sIH2km6jCWFLiUUrjLni == null;
	}
}

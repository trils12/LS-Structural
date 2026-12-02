using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamRebarSpreadsheetRow : ObservableObject
{
	[CompilerGenerated]
	private Action<BeamRebarSpreadsheetRow, string> r8msSLQEjl8;

	[CompilerGenerated]
	private bool yQSsSCAey5Z;

	[CompilerGenerated]
	private BeamGroupModel ROosSiy6ulj;

	[CompilerGenerated]
	private BeamConfigRepository.BeamConfigData H9LsSeXjI7V;

	[CompilerGenerated]
	private string ajksSlo1wbK;

	[CompilerGenerated]
	private string kd8sSMCY6kf;

	[CompilerGenerated]
	private int a9ksS9OjiFp;

	[CompilerGenerated]
	private int RSnsSxt3Ywh;

	private bool QrfsSmFj916 = true;

	private bool HxksSjvPw9W;

	private string nJjsSN8sNe2 = "";

	private string mwVsScp1GmH = "";

	private string KMssSTo3n8e = "";

	private string jILsS3b1fNG = "";

	private string Gm9sSZ2kURv = "300x600";

	private string NFVsSPQC2Hy = "0";

	private string n4xsSR7UV4Q = "Cot / Cot";

	private string qg1sSJceqp6 = "25";

	private string VEssSD73Rpb = "-";

	private string i1qsSbtcprn = "-";

	private string vgKsSv2eTDK = "-";

	private string cQPsSBZsmJu = "-";

	private string X7TsSGL0vVF = "-";

	private string VEisShd4vMe = "-";

	private string G9dsSw2LbPD = "-";

	private string KOGsSQiLisD = "250 / 250";

	private string XDksS62T30e = "-";

	private string Il9sSr0N9Q4 = "-";

	private string GjssSXemyB8 = "-";

	private string iEVsS0QPABP = "-";

	private string S3esS2GU9AB = "-";

	private string y0ysSfUI3ZX = "-";

	private string ARFsSIoQ01K = "-";

	private string NGlsSy74FvX = "-";

	private string BAisSSJXYvX = "-";

	private string RtrsSWavXpm = "-";

	private string WHtsS81DcqW = "-";

	private string FNXsS59sXhR = "-";

	private string nFusSu577Iw = "-";

	private string Ua8sS1M4tCq = "-";

	private string TFCsS7VTbYQ = "-";

	private string rLlsSOacx40 = "-";

	private static object uiIQjxw9BwEHp85OjP4r;

	internal Action<BeamRebarSpreadsheetRow, string> OnCellEditedCallback
	{
		[CompilerGenerated]
		get
		{
			return r8msSLQEjl8;
		}
		[CompilerGenerated]
		set
		{
			r8msSLQEjl8 = value;
		}
	}

	internal bool SuppressCallback
	{
		[CompilerGenerated]
		get
		{
			return yQSsSCAey5Z;
		}
		[CompilerGenerated]
		set
		{
			yQSsSCAey5Z = value;
		}
	}

	public BeamGroupModel SourceGroup
	{
		[CompilerGenerated]
		get
		{
			return ROosSiy6ulj;
		}
		[CompilerGenerated]
		set
		{
			ROosSiy6ulj = value;
		}
	}

	public BeamConfigRepository.BeamConfigData SourceConfig
	{
		[CompilerGenerated]
		get
		{
			return H9LsSeXjI7V;
		}
		[CompilerGenerated]
		set
		{
			H9LsSeXjI7V = value;
		}
	}

	public string GroupGuid
	{
		[CompilerGenerated]
		get
		{
			return ajksSlo1wbK;
		}
		[CompilerGenerated]
		set
		{
			ajksSlo1wbK = value;
		}
	}

	public string UniqueId
	{
		[CompilerGenerated]
		get
		{
			return kd8sSMCY6kf;
		}
		[CompilerGenerated]
		set
		{
			kd8sSMCY6kf = value;
		}
	}

	public int GroupOrderIndex
	{
		[CompilerGenerated]
		get
		{
			return a9ksS9OjiFp;
		}
		[CompilerGenerated]
		set
		{
			a9ksS9OjiFp = value;
		}
	}

	public int SpanIndex
	{
		[CompilerGenerated]
		get
		{
			return RSnsSxt3Ywh;
		}
		[CompilerGenerated]
		set
		{
			RSnsSxt3Ywh = value;
		}
	}

	public bool IsFirstSpan => SpanIndex == 0;

	public bool IsChecked
	{
		get
		{
			return QrfsSmFj916;
		}
		set
		{
			if (QrfsSmFj916 != value)
			{
				QrfsSmFj916 = value;
				OnPropertyChanged("IsChecked");
			}
		}
	}

	public bool IsModified
	{
		get
		{
			return HxksSjvPw9W;
		}
		set
		{
			if (HxksSjvPw9W != value)
			{
				HxksSjvPw9W = value;
				OnPropertyChanged("IsModified");
			}
		}
	}

	public string LevelName
	{
		get
		{
			return nJjsSN8sNe2;
		}
		set
		{
			nJjsSN8sNe2 = value ?? "";
			OnPropertyChanged("LevelName");
			OnPropertyChanged("LevelDisplay");
		}
	}

	public string LevelDisplay
	{
		get
		{
			if (IsFirstSpan)
			{
				return nJjsSN8sNe2;
			}
			return "";
		}
	}

	public string BeamMark
	{
		get
		{
			return mwVsScp1GmH;
		}
		set
		{
			mwVsScp1GmH = value ?? "";
			OnPropertyChanged("BeamMark");
			OnPropertyChanged("BeamMarkDisplay");
		}
	}

	public string BeamMarkDisplay
	{
		get
		{
			if (!IsFirstSpan)
			{
				return "  -> " + mwVsScp1GmH;
			}
			return mwVsScp1GmH;
		}
	}

	public string SpanName
	{
		get
		{
			return KMssSTo3n8e;
		}
		set
		{
			KMssSTo3n8e = value ?? "";
			OnPropertyChanged("SpanName");
		}
	}

	public string SpanMark
	{
		get
		{
			return jILsS3b1fNG;
		}
		set
		{
			jILsS3b1fNG = value ?? "";
			OnPropertyChanged("SpanMark");
		}
	}

	public string Dimension
	{
		get
		{
			return Gm9sSZ2kURv;
		}
		set
		{
			dt3sSsm4jGU(ref Gm9sSZ2kURv, value, "Dimension");
		}
	}

	public string SpanLengthDisplay
	{
		get
		{
			return NFVsSPQC2Hy;
		}
		set
		{
			NFVsSPQC2Hy = value ?? "0";
			OnPropertyChanged("SpanLengthDisplay");
		}
	}

	public string SupportLeftRightDisplay
	{
		get
		{
			return n4xsSR7UV4Q;
		}
		set
		{
			n4xsSR7UV4Q = value ?? "";
			OnPropertyChanged("SupportLeftRightDisplay");
		}
	}

	public string Cover
	{
		get
		{
			return qg1sSJceqp6;
		}
		set
		{
			dt3sSsm4jGU(ref qg1sSJceqp6, value, "Cover");
		}
	}

	public string SecondaryBeamDisplay
	{
		get
		{
			return VEssSD73Rpb;
		}
		set
		{
			VEssSD73Rpb = value ?? "-";
			OnPropertyChanged("SecondaryBeamDisplay");
		}
	}

	public string Main1Top
	{
		get
		{
			return i1qsSbtcprn;
		}
		set
		{
			dt3sSsm4jGU(ref i1qsSbtcprn, value, "Main1Top");
		}
	}

	public string Main1Bot
	{
		get
		{
			return vgKsSv2eTDK;
		}
		set
		{
			dt3sSsm4jGU(ref vgKsSv2eTDK, value, "Main1Bot");
		}
	}

	public string Main2Top
	{
		get
		{
			return cQPsSBZsmJu;
		}
		set
		{
			dt3sSsm4jGU(ref cQPsSBZsmJu, value, "Main2Top");
		}
	}

	public string Main2Bot
	{
		get
		{
			return X7TsSGL0vVF;
		}
		set
		{
			dt3sSsm4jGU(ref X7TsSGL0vVF, value, "Main2Bot");
		}
	}

	public string Main3Top
	{
		get
		{
			return VEisShd4vMe;
		}
		set
		{
			dt3sSsm4jGU(ref VEisShd4vMe, value, "Main3Top");
		}
	}

	public string Main3Bot
	{
		get
		{
			return G9dsSw2LbPD;
		}
		set
		{
			dt3sSsm4jGU(ref G9dsSw2LbPD, value, "Main3Bot");
		}
	}

	public string AnchorLeftRight
	{
		get
		{
			return KOGsSQiLisD;
		}
		set
		{
			dt3sSsm4jGU(ref KOGsSQiLisD, value, "AnchorLeftRight");
		}
	}

	public string AddL1LeftTop
	{
		get
		{
			return XDksS62T30e;
		}
		set
		{
			dt3sSsm4jGU(ref XDksS62T30e, value, "AddL1LeftTop");
		}
	}

	public string AddL1MidBot
	{
		get
		{
			return Il9sSr0N9Q4;
		}
		set
		{
			dt3sSsm4jGU(ref Il9sSr0N9Q4, value, "AddL1MidBot");
		}
	}

	public string AddL1RightTop
	{
		get
		{
			return GjssSXemyB8;
		}
		set
		{
			dt3sSsm4jGU(ref GjssSXemyB8, value, "AddL1RightTop");
		}
	}

	public string AddL2LeftTop
	{
		get
		{
			return iEVsS0QPABP;
		}
		set
		{
			dt3sSsm4jGU(ref iEVsS0QPABP, value, "AddL2LeftTop");
		}
	}

	public string AddL2MidBot
	{
		get
		{
			return S3esS2GU9AB;
		}
		set
		{
			dt3sSsm4jGU(ref S3esS2GU9AB, value, "AddL2MidBot");
		}
	}

	public string AddL2RightTop
	{
		get
		{
			return y0ysSfUI3ZX;
		}
		set
		{
			dt3sSsm4jGU(ref y0ysSfUI3ZX, value, "AddL2RightTop");
		}
	}

	public string AddL3LeftTop
	{
		get
		{
			return ARFsSIoQ01K;
		}
		set
		{
			dt3sSsm4jGU(ref ARFsSIoQ01K, value, "AddL3LeftTop");
		}
	}

	public string AddL3MidBot
	{
		get
		{
			return NGlsSy74FvX;
		}
		set
		{
			dt3sSsm4jGU(ref NGlsSy74FvX, value, "AddL3MidBot");
		}
	}

	public string AddL3RightTop
	{
		get
		{
			return BAisSSJXYvX;
		}
		set
		{
			dt3sSsm4jGU(ref BAisSSJXYvX, value, "AddL3RightTop");
		}
	}

	public string StirrupLeft
	{
		get
		{
			return RtrsSWavXpm;
		}
		set
		{
			dt3sSsm4jGU(ref RtrsSWavXpm, value, "StirrupLeft");
		}
	}

	public string StirrupMiddle
	{
		get
		{
			return WHtsS81DcqW;
		}
		set
		{
			dt3sSsm4jGU(ref WHtsS81DcqW, value, "StirrupMiddle");
		}
	}

	public string StirrupRight
	{
		get
		{
			return FNXsS59sXhR;
		}
		set
		{
			dt3sSsm4jGU(ref FNXsS59sXhR, value, "StirrupRight");
		}
	}

	public string StructuralStirrupDisplay
	{
		get
		{
			return nFusSu577Iw;
		}
		set
		{
			dt3sSsm4jGU(ref nFusSu577Iw, value, "StructuralStirrupDisplay");
		}
	}

	public string SideBarDisplay
	{
		get
		{
			return Ua8sS1M4tCq;
		}
		set
		{
			dt3sSsm4jGU(ref Ua8sS1M4tCq, value, "SideBarDisplay");
		}
	}

	public string SuspensionStirrup
	{
		get
		{
			return TFCsS7VTbYQ;
		}
		set
		{
			dt3sSsm4jGU(ref TFCsS7VTbYQ, value, "SuspensionStirrup");
		}
	}

	public string DiagonalBarDisplay
	{
		get
		{
			return rLlsSOacx40;
		}
		set
		{
			dt3sSsm4jGU(ref rLlsSOacx40, value, "DiagonalBarDisplay");
		}
	}

	private void dt3sSsm4jGU(ref string string_34, string string_35, string string_36)
	{
		string text = (string.IsNullOrWhiteSpace(string_35) ? "-" : string_35.Trim());
		if (!string.Equals(string_34, text, StringComparison.Ordinal))
		{
			string_34 = text;
			OnPropertyChanged(string_36);
			if (!SuppressCallback)
			{
				IsModified = true;
				OnCellEditedCallback?.Invoke(this, string_36);
			}
		}
	}

	public string FdnsSHiRWUs(string string_34)
	{
		if (string_34 != null)
		{
			switch (string_34.Length)
			{
			case 17:
				if (string_34 == "SuspensionStirrup")
				{
					return SuspensionStirrup;
				}
				break;
			case 24:
				if (string_34 == "StructuralStirrupDisplay")
				{
					return StructuralStirrupDisplay;
				}
				break;
			case 14:
				if (string_34 == "SideBarDisplay")
				{
					return SideBarDisplay;
				}
				break;
			case 18:
				if (string_34 == "DiagonalBarDisplay")
				{
					return DiagonalBarDisplay;
				}
				break;
			case 8:
				switch (string_34[4])
				{
				case '3':
					if (!(string_34 == "Main3Top"))
					{
						if (string_34 == "Main3Bot")
						{
							return Main3Bot;
						}
						break;
					}
					return Main3Top;
				case '2':
					if (!(string_34 == "Main2Top"))
					{
						if (string_34 == "Main2Bot")
						{
							return Main2Bot;
						}
						break;
					}
					return Main2Top;
				case '1':
					if (!(string_34 == "Main1Top"))
					{
						if (string_34 == "Main1Bot")
						{
							return Main1Bot;
						}
						break;
					}
					return Main1Top;
				}
				break;
			case 11:
				switch (string_34[4])
				{
				case '3':
					if (string_34 == "AddL3MidBot")
					{
						return AddL3MidBot;
					}
					break;
				case '1':
					if (string_34 == "AddL1MidBot")
					{
						return AddL1MidBot;
					}
					break;
				case 'r':
					if (string_34 == "StirrupLeft")
					{
						return StirrupLeft;
					}
					break;
				case '2':
					if (string_34 == "AddL2MidBot")
					{
						return AddL2MidBot;
					}
					break;
				}
				break;
			case 5:
				if (string_34 == "Cover")
				{
					return Cover;
				}
				break;
			case 15:
				if (string_34 == "AnchorLeftRight")
				{
					return AnchorLeftRight;
				}
				break;
			case 12:
				switch (string_34[4])
				{
				case 'r':
					if (string_34 == "StirrupRight")
					{
						return StirrupRight;
					}
					break;
				case '3':
					if (string_34 == "AddL3LeftTop")
					{
						return AddL3LeftTop;
					}
					break;
				case '1':
					if (string_34 == "AddL1LeftTop")
					{
						return AddL1LeftTop;
					}
					break;
				case '2':
					if (string_34 == "AddL2LeftTop")
					{
						return AddL2LeftTop;
					}
					break;
				}
				break;
			case 13:
				switch (string_34[4])
				{
				case 'r':
					if (string_34 == "StirrupMiddle")
					{
						return StirrupMiddle;
					}
					break;
				case '1':
					if (string_34 == "AddL1RightTop")
					{
						return AddL1RightTop;
					}
					break;
				case '2':
					if (string_34 == "AddL2RightTop")
					{
						return AddL2RightTop;
					}
					break;
				case '3':
					if (string_34 == "AddL3RightTop")
					{
						return AddL3RightTop;
					}
					break;
				}
				break;
			case 9:
				if (string_34 == "Dimension")
				{
					return Dimension;
				}
				break;
			}
		}
		return null;
	}

	public void cQAsSUAshxF(string string_34, string string_35)
	{
		if (string_34 == null)
		{
			return;
		}
		switch (string_34.Length)
		{
		case 24:
			if (string_34 == "StructuralStirrupDisplay")
			{
				StructuralStirrupDisplay = string_35;
			}
			break;
		case 6:
		case 7:
		case 10:
		case 16:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
			break;
		case 18:
			if (string_34 == "DiagonalBarDisplay")
			{
				DiagonalBarDisplay = string_35;
			}
			break;
		case 13:
			switch (string_34[4])
			{
			case '2':
				if (string_34 == "AddL2RightTop")
				{
					AddL2RightTop = string_35;
				}
				break;
			case '3':
				if (string_34 == "AddL3RightTop")
				{
					AddL3RightTop = string_35;
				}
				break;
			case 'r':
				if (string_34 == "StirrupMiddle")
				{
					StirrupMiddle = string_35;
				}
				break;
			case '1':
				if (string_34 == "AddL1RightTop")
				{
					AddL1RightTop = string_35;
				}
				break;
			}
			break;
		case 8:
			switch (string_34[4])
			{
			case '3':
				if (!(string_34 == "Main3Top"))
				{
					if (string_34 == "Main3Bot")
					{
						Main3Bot = string_35;
					}
				}
				else
				{
					Main3Top = string_35;
				}
				break;
			case '2':
				if (!(string_34 == "Main2Top"))
				{
					if (string_34 == "Main2Bot")
					{
						Main2Bot = string_35;
					}
				}
				else
				{
					Main2Top = string_35;
				}
				break;
			case '1':
				if (string_34 == "Main1Top")
				{
					Main1Top = string_35;
				}
				else if (string_34 == "Main1Bot")
				{
					Main1Bot = string_35;
				}
				break;
			}
			break;
		case 12:
			switch (string_34[4])
			{
			case '3':
				if (string_34 == "AddL3LeftTop")
				{
					AddL3LeftTop = string_35;
				}
				break;
			case '2':
				if (string_34 == "AddL2LeftTop")
				{
					AddL2LeftTop = string_35;
				}
				break;
			case '1':
				if (string_34 == "AddL1LeftTop")
				{
					AddL1LeftTop = string_35;
				}
				break;
			case 'r':
				if (string_34 == "StirrupRight")
				{
					StirrupRight = string_35;
				}
				break;
			}
			break;
		case 9:
			if (string_34 == "Dimension")
			{
				Dimension = string_35;
			}
			break;
		case 14:
			if (string_34 == "SideBarDisplay")
			{
				SideBarDisplay = string_35;
			}
			break;
		case 11:
			switch (string_34[4])
			{
			case '2':
				if (string_34 == "AddL2MidBot")
				{
					AddL2MidBot = string_35;
				}
				break;
			case '1':
				if (string_34 == "AddL1MidBot")
				{
					AddL1MidBot = string_35;
				}
				break;
			case '3':
				if (string_34 == "AddL3MidBot")
				{
					AddL3MidBot = string_35;
				}
				break;
			case 'r':
				if (string_34 == "StirrupLeft")
				{
					StirrupLeft = string_35;
				}
				break;
			}
			break;
		case 5:
			if (string_34 == "Cover")
			{
				Cover = string_35;
			}
			break;
		case 15:
			if (string_34 == "AnchorLeftRight")
			{
				AnchorLeftRight = string_35;
			}
			break;
		case 17:
			if (string_34 == "SuspensionStirrup")
			{
				SuspensionStirrup = string_35;
			}
			break;
		}
	}

	internal static bool swIGo4w9GZddyZiLquX7()
	{
		return uiIQjxw9BwEHp85OjP4r == null;
	}
}

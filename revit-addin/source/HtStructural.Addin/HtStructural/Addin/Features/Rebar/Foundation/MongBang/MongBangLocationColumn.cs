using System;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangLocationColumn : MongBangObservableObject
{
	private readonly Action<MongBangLocationColumn, string> xcNCk8NtEuK;

	private bool V68Ck5FDr47;

	[CompilerGenerated]
	private string UPhCkuQH8uv = string.Empty;

	[CompilerGenerated]
	private string EHrCk1MWDih = string.Empty;

	[CompilerGenerated]
	private bool z3iCk7soIt4;

	[CompilerGenerated]
	private bool ncWCkOijiYO;

	[CompilerGenerated]
	private int Eo2CkqL4IbV = -1;

	[CompilerGenerated]
	private int aIeCkgk9iSV = -1;

	[CompilerGenerated]
	private string wx6CkaDXYLi = string.Empty;

	private string TgiCkKFL5Vy = string.Empty;

	private string hB7CkEggD0N = string.Empty;

	private string H0CCk409jPT = string.Empty;

	private bool JcPCko98ywD;

	private bool D25CkkbQpaR;

	private bool T9RCkAtt8ph;

	private bool iEjCkFn2jvj;

	private bool oyiCkYL3YyD;

	[CompilerGenerated]
	private readonly ICommand BP8CkdfnfAP;

	[CompilerGenerated]
	private readonly ICommand eFNCkpnjQXh;

	internal static object t80p3Lwp8cTUdoIUDvIe;

	public string HeaderTitle
	{
		[CompilerGenerated]
		get
		{
			return UPhCkuQH8uv;
		}
		[CompilerGenerated]
		set
		{
			UPhCkuQH8uv = value;
		}
	}

	public string SubHeader
	{
		[CompilerGenerated]
		get
		{
			return EHrCk1MWDih;
		}
		[CompilerGenerated]
		set
		{
			EHrCk1MWDih = value;
		}
	}

	public bool HasSubHeader => !string.IsNullOrWhiteSpace(SubHeader);

	public bool IsSupport
	{
		[CompilerGenerated]
		get
		{
			return z3iCk7soIt4;
		}
		[CompilerGenerated]
		set
		{
			z3iCk7soIt4 = value;
		}
	}

	public bool IsSpan
	{
		[CompilerGenerated]
		get
		{
			return ncWCkOijiYO;
		}
		[CompilerGenerated]
		set
		{
			ncWCkOijiYO = value;
		}
	}

	public int SupportIndex
	{
		[CompilerGenerated]
		get
		{
			return Eo2CkqL4IbV;
		}
		[CompilerGenerated]
		set
		{
			Eo2CkqL4IbV = value;
		}
	}

	public int SpanIndex
	{
		[CompilerGenerated]
		get
		{
			return aIeCkgk9iSV;
		}
		[CompilerGenerated]
		set
		{
			aIeCkgk9iSV = value;
		}
	}

	public string LocationKey
	{
		[CompilerGenerated]
		get
		{
			return wx6CkaDXYLi;
		}
		[CompilerGenerated]
		set
		{
			wx6CkaDXYLi = value;
		}
	}

	public double ColWidth
	{
		get
		{
			if (!IsSupport)
			{
				return 96.0;
			}
			return 86.0;
		}
	}

	public double InputWidth
	{
		get
		{
			if (IsSupport)
			{
				return 72.0;
			}
			return 82.0;
		}
	}

	public string TopExtraText
	{
		get
		{
			return TgiCkKFL5Vy;
		}
		set
		{
			string text = value ?? string.Empty;
			if (TgiCkKFL5Vy != text)
			{
				TgiCkKFL5Vy = text;
				xrHCEcTLJ7U("TopExtraText");
				if (!V68Ck5FDr47)
				{
					xcNCk8NtEuK?.Invoke(this, "TopExtraText");
				}
			}
		}
	}

	public string BotExtraText
	{
		get
		{
			return hB7CkEggD0N;
		}
		set
		{
			string text = value ?? string.Empty;
			if (hB7CkEggD0N != text)
			{
				hB7CkEggD0N = text;
				xrHCEcTLJ7U("BotExtraText");
				if (!V68Ck5FDr47)
				{
					xcNCk8NtEuK?.Invoke(this, "BotExtraText");
				}
			}
		}
	}

	public string CustomOffsetText
	{
		get
		{
			return H0CCk409jPT;
		}
		set
		{
			string text = value ?? string.Empty;
			if (H0CCk409jPT != text)
			{
				H0CCk409jPT = text;
				xrHCEcTLJ7U("CustomOffsetText");
				if (!V68Ck5FDr47)
				{
					xcNCk8NtEuK?.Invoke(this, "CustomOffsetText");
				}
			}
		}
	}

	public bool HasTopExtra
	{
		get
		{
			return JcPCko98ywD;
		}
		set
		{
			if (JcPCko98ywD != value)
			{
				JcPCko98ywD = value;
				xrHCEcTLJ7U("HasTopExtra");
			}
		}
	}

	public bool HasBotExtra
	{
		get
		{
			return D25CkkbQpaR;
		}
		set
		{
			if (D25CkkbQpaR != value)
			{
				D25CkkbQpaR = value;
				xrHCEcTLJ7U("HasBotExtra");
			}
		}
	}

	public bool TopExtraInvalid
	{
		get
		{
			return T9RCkAtt8ph;
		}
		set
		{
			if (T9RCkAtt8ph != value)
			{
				T9RCkAtt8ph = value;
				xrHCEcTLJ7U("TopExtraInvalid");
			}
		}
	}

	public bool BotExtraInvalid
	{
		get
		{
			return iEjCkFn2jvj;
		}
		set
		{
			if (iEjCkFn2jvj != value)
			{
				iEjCkFn2jvj = value;
				xrHCEcTLJ7U("BotExtraInvalid");
			}
		}
	}

	public bool CustomOffsetInvalid
	{
		get
		{
			return oyiCkYL3YyD;
		}
		set
		{
			if (oyiCkYL3YyD != value)
			{
				oyiCkYL3YyD = value;
				xrHCEcTLJ7U("CustomOffsetInvalid");
			}
		}
	}

	public string CustomOffsetToolTip
	{
		get
		{
			if (!IsSpan)
			{
				return "Chiều dài vươn GC gối dưới từ mép gối (mm). Nhập 1 số (vd 1200) hoặc T/P (vd 1000/1200). Để trống = L/x";
			}
			return "Chiều dài cắt GC nhịp trên từ mép gối (mm). Nhập 1 số (vd 1100) hoặc T/P (vd 1000/1200). Để trống = L/x";
		}
	}

	public ICommand ClearTopCommand
	{
		[CompilerGenerated]
		get
		{
			return BP8CkdfnfAP;
		}
	}

	public ICommand ClearBotCommand
	{
		[CompilerGenerated]
		get
		{
			return eFNCkpnjQXh;
		}
	}

	public MongBangLocationColumn(Action<MongBangLocationColumn, string> action_1)
	{
		xcNCk8NtEuK = action_1;
		BP8CkdfnfAP = new MongBangRelayCommand((object object_2) =>
		{
			if (IsSpan)
			{
				T9RCkAtt8ph = false;
				xrHCEcTLJ7U("TopExtraInvalid");
				if (!string.IsNullOrEmpty(TgiCkKFL5Vy) || JcPCko98ywD)
				{
					TopExtraText = string.Empty;
				}
			}
		});
		eFNCkpnjQXh = new MongBangRelayCommand((object object_2) =>
		{
			if (IsSupport)
			{
				iEjCkFn2jvj = false;
				xrHCEcTLJ7U("BotExtraInvalid");
				if (!string.IsNullOrEmpty(hB7CkEggD0N) || D25CkkbQpaR)
				{
					BotExtraText = string.Empty;
				}
			}
		});
	}

	public void hXRCkyHeGF8(string string_6, bool bool_8, string string_7, bool bool_9, string string_8)
	{
		V68Ck5FDr47 = true;
		try
		{
			TgiCkKFL5Vy = string_6 ?? string.Empty;
			JcPCko98ywD = bool_8;
			T9RCkAtt8ph = false;
			hB7CkEggD0N = string_7 ?? string.Empty;
			D25CkkbQpaR = bool_9;
			iEjCkFn2jvj = false;
			H0CCk409jPT = string_8 ?? string.Empty;
			oyiCkYL3YyD = false;
		}
		finally
		{
			V68Ck5FDr47 = false;
		}
		xrHCEcTLJ7U("TopExtraText");
		xrHCEcTLJ7U("HasTopExtra");
		xrHCEcTLJ7U("TopExtraInvalid");
		xrHCEcTLJ7U("BotExtraText");
		xrHCEcTLJ7U("HasBotExtra");
		xrHCEcTLJ7U("BotExtraInvalid");
		xrHCEcTLJ7U("CustomOffsetText");
		xrHCEcTLJ7U("CustomOffsetInvalid");
	}

	[CompilerGenerated]
	private void NgUCkSlBPZ4(object object_2)
	{
		if (IsSpan)
		{
			T9RCkAtt8ph = false;
			xrHCEcTLJ7U("TopExtraInvalid");
			if (!string.IsNullOrEmpty(TgiCkKFL5Vy) || JcPCko98ywD)
			{
				TopExtraText = string.Empty;
			}
		}
	}

	[CompilerGenerated]
	private void EpnCkWJL0QO(object object_2)
	{
		if (IsSupport)
		{
			iEjCkFn2jvj = false;
			xrHCEcTLJ7U("BotExtraInvalid");
			if (!string.IsNullOrEmpty(hB7CkEggD0N) || D25CkkbQpaR)
			{
				BotExtraText = string.Empty;
			}
		}
	}

	internal static bool JCkxJWwp5jRVLHAbX4MQ()
	{
		return t80p3Lwp8cTUdoIUDvIe == null;
	}
}

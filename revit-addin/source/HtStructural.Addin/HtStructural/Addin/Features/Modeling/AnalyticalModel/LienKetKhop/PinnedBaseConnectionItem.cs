using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public sealed class PinnedBaseConnectionItem : INotifyPropertyChanged
{
	private PinnedBaseDesignInput kPHx8ovcJe0;

	private PinnedBaseDesignResult gM9x8kuFYLv;

	private static object TXK4gR6NWLvLQwJObYYJ;

	public PinnedBaseDesignInput Input
	{
		get
		{
			return kPHx8ovcJe0;
		}
		set
		{
			kPHx8ovcJe0 = value;
			JkEx84yke98("Input");
		}
	}

	public PinnedBaseDesignResult Result
	{
		get
		{
			return gM9x8kuFYLv;
		}
		set
		{
			gM9x8kuFYLv = value;
			JkEx84yke98("Result");
			JkEx84yke98("OverallStatusText");
			JkEx84yke98("MaxRatioText");
			JkEx84yke98("GoverningComboText");
			JkEx84yke98("BearingRatioText");
			JkEx84yke98("PlateRatioText");
			JkEx84yke98("WeldRatioText");
			JkEx84yke98("ShearRatioText");
			JkEx84yke98("BoltRatioText");
			JkEx84yke98("SectionText");
			JkEx84yke98("PlateText");
			JkEx84yke98("BoltText");
			JkEx84yke98("ComboCountText");
			JkEx84yke98("ForceSummaryText");
		}
	}

	public string SectionText
	{
		get
		{
			PinnedBaseDesignInput input = Input;
			object obj;
			if (input != null)
			{
				obj = input.SectionText;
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
		}
	}

	public string PlateText
	{
		get
		{
			PinnedBaseDesignInput input = Input;
			object obj;
			if (input != null)
			{
				obj = input.PlateText;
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
		}
	}

	public string BoltText
	{
		get
		{
			PinnedBaseDesignInput input = Input;
			object obj;
			if (input == null)
			{
				obj = null;
			}
			else
			{
				obj = input.BoltText;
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

	public string StoryText
	{
		get
		{
			PinnedBaseDesignInput input = Input;
			object obj;
			if (input == null)
			{
				obj = null;
			}
			else
			{
				obj = input.Story;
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

	public string ComboCountText
	{
		get
		{
			if (Input != null)
			{
				return Input.Combos.Count.ToString();
			}
			return "0";
		}
	}

	public string ForceSummaryText
	{
		get
		{
			if (Input == null || Input.Combos.Count == 0)
			{
				return "—";
			}
			double value = Input.Combos.Max((PinnedBaseComboForce c) => c.AxialKn);
			double value2 = Input.Combos.Min((PinnedBaseComboForce c) => c.AxialKn);
			double value3 = Input.Combos.Max((PinnedBaseComboForce c) => c.ResultantShearKn);
			return $"N: {value2:F1}…{value:F1} | V: {value3:F1}";
		}
	}

	public string OverallStatusText
	{
		get
		{
			PinnedBaseDesignResult result = Result;
			object obj;
			if (result == null)
			{
				obj = null;
			}
			else
			{
				obj = result.OverallText;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			obj = "CHƯA TÍNH";
			goto IL_001c;
			IL_001c:
			return (string)obj;
		}
	}

	public string MaxRatioText
	{
		get
		{
			if (Result != null)
			{
				return $"{Result.MaxRatio:F3}";
			}
			return "—";
		}
	}

	public string GoverningComboText
	{
		get
		{
			PinnedBaseDesignResult result = Result;
			object obj;
			if (result != null)
			{
				obj = result.GoverningComboName;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			else
			{
				obj = null;
			}
			obj = "—";
			goto IL_001c;
			IL_001c:
			return (string)obj;
		}
	}

	public string BearingRatioText
	{
		get
		{
			if (Result == null)
			{
				return "—";
			}
			return $"{Result.IeTx8TpAg57("Bearing"):F3}";
		}
	}

	public string PlateRatioText
	{
		get
		{
			if (Result == null)
			{
				return "—";
			}
			return $"{Result.IeTx8TpAg57("PlateThickness"):F3}";
		}
	}

	public string WeldRatioText
	{
		get
		{
			if (Result == null)
			{
				return "—";
			}
			return $"{Math.Max(Result.IeTx8TpAg57("ColumnWeldMetal"), Result.IeTx8TpAg57("ColumnWeldFusion")):F3}";
		}
	}

	public string ShearRatioText
	{
		get
		{
			if (Result != null)
			{
				return $"{Result.IeTx8TpAg57("ShearTransfer"):F3}";
			}
			return "—";
		}
	}

	public string BoltRatioText
	{
		get
		{
			if (Result != null)
			{
				return $"{Result.IeTx8TpAg57("BoltTension"):F3}";
			}
			return "—";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public PinnedBaseConnectionItem(PinnedBaseDesignInput pinnedBaseDesignInput_1)
	{
		kPHx8ovcJe0 = pinnedBaseDesignInput_1 ?? throw new ArgumentNullException("input");
	}

	private void JkEx84yke98([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool IdigCg6N8DSWMdGEeHit()
	{
		return TXK4gR6NWLvLQwJObYYJ == null;
	}
}

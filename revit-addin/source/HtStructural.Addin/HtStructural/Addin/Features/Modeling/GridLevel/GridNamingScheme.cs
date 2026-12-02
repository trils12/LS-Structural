using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.GridLevel;

public class GridNamingScheme : ObservableObject
{
	private string X1RnRIu4Dya = "";

	private string lXUnRyWCNBh = "";

	private int eudnRSiPeYg = 1;

	private bool Aq5nRWq8nkn = true;

	internal static object pMPyQehoN217ldfx3pyr;

	public string Prefix
	{
		get
		{
			return X1RnRIu4Dya;
		}
		set
		{
			if (X1RnRIu4Dya != value)
			{
				X1RnRIu4Dya = value ?? "";
				OnPropertyChanged("Prefix");
			}
		}
	}

	public string Suffix
	{
		get
		{
			return lXUnRyWCNBh;
		}
		set
		{
			if (lXUnRyWCNBh != value)
			{
				lXUnRyWCNBh = value ?? "";
				OnPropertyChanged("Suffix");
			}
		}
	}

	public int StartNumber
	{
		get
		{
			return eudnRSiPeYg;
		}
		set
		{
			if (eudnRSiPeYg != value)
			{
				eudnRSiPeYg = value;
				OnPropertyChanged("StartNumber");
			}
		}
	}

	public bool UseLetters
	{
		get
		{
			return Aq5nRWq8nkn;
		}
		set
		{
			if (Aq5nRWq8nkn != value)
			{
				Aq5nRWq8nkn = value;
				OnPropertyChanged("UseLetters");
			}
		}
	}

	public string h0xnRfHkqCr(int int_1)
	{
		string text;
		if (Aq5nRWq8nkn)
		{
			int num = eudnRSiPeYg + int_1;
			text = "";
			while (num > 0)
			{
				num--;
				text = (char)(65 + num % 26) + text;
				num /= 26;
			}
		}
		else
		{
			text = (eudnRSiPeYg + int_1).ToString();
		}
		return X1RnRIu4Dya + text + lXUnRyWCNBh;
	}

	internal static bool QBkwTmhoc3d0XE4qnBqq()
	{
		return pMPyQehoN217ldfx3pyr == null;
	}
}

using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class LoadCaseItem : INotifyPropertyChanged
{
	private string H1jmrCvBpRO = "";

	private string YNkmrifVj5e = "";

	private string CGPmreCt5Jr = "";

	private string wXCmrlD7VGD = "";

	public Action<string, string> c3FmrMLM8QS;

	private static object zpqyUI6vPwvOmgQwZU3k;

	public string Type
	{
		get
		{
			return H1jmrCvBpRO;
		}
		set
		{
			H1jmrCvBpRO = value ?? "";
			EqOmrL0TqgE("Type");
		}
	}

	public string CaseName
	{
		get
		{
			return YNkmrifVj5e;
		}
		set
		{
			string yNkmrifVj5e = YNkmrifVj5e;
			YNkmrifVj5e = value ?? "";
			if (yNkmrifVj5e != YNkmrifVj5e)
			{
				c3FmrMLM8QS?.Invoke(yNkmrifVj5e, YNkmrifVj5e);
				EqOmrL0TqgE("CaseName");
			}
		}
	}

	public string Description
	{
		get
		{
			return CGPmreCt5Jr;
		}
		set
		{
			CGPmreCt5Jr = value ?? "";
			EqOmrL0TqgE("Description");
		}
	}

	public string Note
	{
		get
		{
			return wXCmrlD7VGD;
		}
		set
		{
			wXCmrlD7VGD = value ?? "";
			EqOmrL0TqgE("Note");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void EqOmrL0TqgE([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool v1aW726vROYw6yNoSbPP()
	{
		return zpqyUI6vPwvOmgQwZU3k == null;
	}
}

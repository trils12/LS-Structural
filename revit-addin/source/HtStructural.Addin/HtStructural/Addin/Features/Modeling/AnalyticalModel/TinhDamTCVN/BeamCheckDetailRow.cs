using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class BeamCheckDetailRow : INotifyPropertyChanged
{
	private int T3IjhPTy5wx;

	private string MfFjhRF3eXR = string.Empty;

	private string QjojhJd0Xoj = string.Empty;

	private string uXbjhD8aYfO = string.Empty;

	private string rabjhb59rks = string.Empty;

	private string XrmjhvmUqsT = string.Empty;

	private string QbHjhBWafWq = string.Empty;

	private double CGpjhG1UnlS;

	private double sFrjhhSIpCa;

	private string lCkjhwoxYLZ = string.Empty;

	private double dSRjhQeJGDa;

	private BeamCheckState CXhjh61ha6f;

	private string Rp2jhrqP6uZ = "DAT";

	private string AXrjhXyryhY = string.Empty;

	private string qoejh0BCkf3 = string.Empty;

	private static object AU1nYl6SURlujqT1ZHJS;

	public int Index
	{
		get
		{
			return T3IjhPTy5wx;
		}
		set
		{
			if (T3IjhPTy5wx != value)
			{
				T3IjhPTy5wx = value;
				AqJjhZDIiwB("Index");
			}
		}
	}

	public string Key
	{
		get
		{
			return MfFjhRF3eXR;
		}
		set
		{
			if (MfFjhRF3eXR != value)
			{
				MfFjhRF3eXR = value;
				AqJjhZDIiwB("Key");
			}
		}
	}

	public string Category
	{
		get
		{
			return QjojhJd0Xoj;
		}
		set
		{
			if (QjojhJd0Xoj != value)
			{
				QjojhJd0Xoj = value;
				AqJjhZDIiwB("Category");
			}
		}
	}

	public string Clause
	{
		get
		{
			return uXbjhD8aYfO;
		}
		set
		{
			if (uXbjhD8aYfO != value)
			{
				uXbjhD8aYfO = value;
				AqJjhZDIiwB("Clause");
			}
		}
	}

	public string Location
	{
		get
		{
			return rabjhb59rks;
		}
		set
		{
			if (rabjhb59rks != value)
			{
				rabjhb59rks = value;
				AqJjhZDIiwB("Location");
			}
		}
	}

	public string Formula
	{
		get
		{
			return XrmjhvmUqsT;
		}
		set
		{
			if (XrmjhvmUqsT != value)
			{
				XrmjhvmUqsT = value;
				AqJjhZDIiwB("Formula");
			}
		}
	}

	public string Substitution
	{
		get
		{
			return QbHjhBWafWq;
		}
		set
		{
			if (QbHjhBWafWq != value)
			{
				QbHjhBWafWq = value;
				AqJjhZDIiwB("Substitution");
			}
		}
	}

	public double Demand
	{
		get
		{
			return CGpjhG1UnlS;
		}
		set
		{
			if (Math.Abs(CGpjhG1UnlS - value) > 1E-06)
			{
				CGpjhG1UnlS = value;
				AqJjhZDIiwB("Demand");
			}
		}
	}

	public double Capacity
	{
		get
		{
			return sFrjhhSIpCa;
		}
		set
		{
			if (Math.Abs(sFrjhhSIpCa - value) > 1E-06)
			{
				sFrjhhSIpCa = value;
				AqJjhZDIiwB("Capacity");
			}
		}
	}

	public string Unit
	{
		get
		{
			return lCkjhwoxYLZ;
		}
		set
		{
			if (lCkjhwoxYLZ != value)
			{
				lCkjhwoxYLZ = value;
				AqJjhZDIiwB("Unit");
			}
		}
	}

	public double Ratio
	{
		get
		{
			return dSRjhQeJGDa;
		}
		set
		{
			if (Math.Abs(dSRjhQeJGDa - value) > 1E-06)
			{
				dSRjhQeJGDa = value;
				AqJjhZDIiwB("Ratio");
				AqJjhZDIiwB("RatioPercentText");
			}
		}
	}

	public string RatioPercentText
	{
		get
		{
			if (sFrjhhSIpCa > 1E-06 || !(CGpjhG1UnlS <= 1E-06))
			{
				if (sFrjhhSIpCa > 1E-06 || !(CGpjhG1UnlS > 1E-06))
				{
					return $"{dSRjhQeJGDa * 100.0:0.0}%";
				}
				return "N/A";
			}
			return "0.0%";
		}
	}

	public BeamCheckState State
	{
		get
		{
			return CXhjh61ha6f;
		}
		set
		{
			if (CXhjh61ha6f != value)
			{
				CXhjh61ha6f = value;
				AqJjhZDIiwB("State");
			}
		}
	}

	public string StatusText
	{
		get
		{
			return Rp2jhrqP6uZ;
		}
		set
		{
			if (Rp2jhrqP6uZ != value)
			{
				Rp2jhrqP6uZ = value;
				AqJjhZDIiwB("StatusText");
			}
		}
	}

	public string GoverningCombo
	{
		get
		{
			return AXrjhXyryhY;
		}
		set
		{
			if (AXrjhXyryhY != value)
			{
				AXrjhXyryhY = value;
				AqJjhZDIiwB("GoverningCombo");
			}
		}
	}

	public string Note
	{
		get
		{
			return qoejh0BCkf3;
		}
		set
		{
			if (qoejh0BCkf3 != value)
			{
				qoejh0BCkf3 = value;
				AqJjhZDIiwB("Note");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void AqJjhZDIiwB([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool J5HqEY6SLWDZSUOIyVTf()
	{
		return AU1nYl6SURlujqT1ZHJS == null;
	}
}

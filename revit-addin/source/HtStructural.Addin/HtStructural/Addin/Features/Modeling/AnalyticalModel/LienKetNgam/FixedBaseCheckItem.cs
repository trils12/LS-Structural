using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public sealed class FixedBaseCheckItem : INotifyPropertyChanged
{
	private int Ffqx2iVl5ph;

	private string DhPx2ekqoXi;

	private string MlTx2l6ljPK;

	private string QnCx2MZ4TXK;

	private string ml2x29YdfX9;

	private string WOox2x8MKLs;

	private string IHkx2mflSUA;

	private double uogx2jhZon1;

	private FixedBaseCheckState y3px2NjGD5L;

	private string APSx2cuPOyy;

	private string HR1x2TnLNxT;

	private string HGjx23lfi0U;

	private string e98x2ZgjfQQ = "1_ULS2";

	private static object qpGWOI6moDAMMemEaSxk;

	public int Index
	{
		get
		{
			return Ffqx2iVl5ph;
		}
		set
		{
			Ffqx2iVl5ph = value;
			m5Tx2CaDiiQ("Index");
		}
	}

	public string Category
	{
		get
		{
			return MlTx2l6ljPK;
		}
		set
		{
			MlTx2l6ljPK = value;
			m5Tx2CaDiiQ("Category");
		}
	}

	public string Name
	{
		get
		{
			if (!string.IsNullOrEmpty(DhPx2ekqoXi))
			{
				return DhPx2ekqoXi;
			}
			if (string.IsNullOrEmpty(QnCx2MZ4TXK))
			{
				return MlTx2l6ljPK;
			}
			return QnCx2MZ4TXK;
		}
		set
		{
			DhPx2ekqoXi = value;
			m5Tx2CaDiiQ("Name");
		}
	}

	public string Description
	{
		get
		{
			return QnCx2MZ4TXK;
		}
		set
		{
			QnCx2MZ4TXK = value;
			m5Tx2CaDiiQ("Description");
		}
	}

	public string Clause
	{
		get
		{
			return APSx2cuPOyy;
		}
		set
		{
			APSx2cuPOyy = value;
			m5Tx2CaDiiQ("Clause");
			m5Tx2CaDiiQ("StandardRef");
		}
	}

	public string Formula
	{
		get
		{
			return ml2x29YdfX9;
		}
		set
		{
			ml2x29YdfX9 = value;
			m5Tx2CaDiiQ("Formula");
		}
	}

	public string Substitution
	{
		get
		{
			if (string.IsNullOrEmpty(HGjx23lfi0U))
			{
				return HR1x2TnLNxT;
			}
			return HGjx23lfi0U;
		}
		set
		{
			HGjx23lfi0U = value;
			m5Tx2CaDiiQ("Substitution");
		}
	}

	public string CalculatedValue
	{
		get
		{
			return WOox2x8MKLs;
		}
		set
		{
			WOox2x8MKLs = value;
			m5Tx2CaDiiQ("CalculatedValue");
			m5Tx2CaDiiQ("Demand");
		}
	}

	public string Demand
	{
		get
		{
			return WOox2x8MKLs;
		}
		set
		{
			WOox2x8MKLs = value;
			m5Tx2CaDiiQ("Demand");
			m5Tx2CaDiiQ("CalculatedValue");
		}
	}

	public string LimitValue
	{
		get
		{
			return IHkx2mflSUA;
		}
		set
		{
			IHkx2mflSUA = value;
			m5Tx2CaDiiQ("LimitValue");
			m5Tx2CaDiiQ("Capacity");
		}
	}

	public string Capacity
	{
		get
		{
			return IHkx2mflSUA;
		}
		set
		{
			IHkx2mflSUA = value;
			m5Tx2CaDiiQ("Capacity");
			m5Tx2CaDiiQ("LimitValue");
		}
	}

	public double Ratio
	{
		get
		{
			return uogx2jhZon1;
		}
		set
		{
			uogx2jhZon1 = value;
			m5Tx2CaDiiQ("Ratio");
			m5Tx2CaDiiQ("RatioPercentText");
		}
	}

	public string RatioPercentText => $"{uogx2jhZon1 * 100.0:F2}%";

	public FixedBaseCheckState State
	{
		get
		{
			return y3px2NjGD5L;
		}
		set
		{
			y3px2NjGD5L = value;
			m5Tx2CaDiiQ("State");
			m5Tx2CaDiiQ("StatusText");
		}
	}

	public string StatusText
	{
		get
		{
			if (y3px2NjGD5L == FixedBaseCheckState.Pass)
			{
				return "OK";
			}
			if (y3px2NjGD5L == FixedBaseCheckState.Fail)
			{
				return "FAIL";
			}
			if (y3px2NjGD5L != FixedBaseCheckState.Review)
			{
				return "—";
			}
			return "XEM LAI";
		}
	}

	public string StandardRef
	{
		get
		{
			return APSx2cuPOyy;
		}
		set
		{
			APSx2cuPOyy = value;
			m5Tx2CaDiiQ("StandardRef");
			m5Tx2CaDiiQ("Clause");
		}
	}

	public string Note
	{
		get
		{
			return HR1x2TnLNxT;
		}
		set
		{
			HR1x2TnLNxT = value;
			m5Tx2CaDiiQ("Note");
		}
	}

	public string ComboName
	{
		get
		{
			return e98x2ZgjfQQ;
		}
		set
		{
			e98x2ZgjfQQ = value;
			m5Tx2CaDiiQ("ComboName");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void m5Tx2CaDiiQ([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool cVwk0L6mkcHiteO7utv5()
	{
		return qpGWOI6moDAMMemEaSxk == null;
	}
}

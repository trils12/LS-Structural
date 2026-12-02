using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.UI;

public class ChuyenViKetCauLoadComboItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string wbYjMJ0FaQY;

	private bool C1yjMDTDAO3;

	private bool P9qjMbLECpx;

	internal static object K9eWdM6XupmyEunTHEFE;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return wbYjMJ0FaQY;
		}
		[CompilerGenerated]
		set
		{
			wbYjMJ0FaQY = value;
		}
	}

	public bool IsWind
	{
		get
		{
			return C1yjMDTDAO3;
		}
		set
		{
			C1yjMDTDAO3 = value;
			fKVjMRRFRJg("IsWind");
		}
	}

	public bool IsSeismic
	{
		get
		{
			return P9qjMbLECpx;
		}
		set
		{
			P9qjMbLECpx = value;
			fKVjMRRFRJg("IsSeismic");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void fKVjMRRFRJg(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool VDk1I46X1QQPJ2BxBdq1()
	{
		return K9eWdM6XupmyEunTHEFE == null;
	}
}

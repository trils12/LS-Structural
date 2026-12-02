using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class CalculationTheoryOptions : INotifyPropertyChanged
{
	private bool w1KmX3S1nTK = true;

	private bool LEZmXZouhOx = true;

	private bool kvfmXPdqNlV = true;

	private bool FwPmXRWVcnh = true;

	private bool M9FmXJTaOcJ = true;

	private static object d6voFv6vKGuukBBF69IZ;

	public bool LyThuyetCot
	{
		get
		{
			return w1KmX3S1nTK;
		}
		set
		{
			w1KmX3S1nTK = value;
			yMtmXTDPmka("LyThuyetCot");
		}
	}

	public bool LyThuyetDam
	{
		get
		{
			return LEZmXZouhOx;
		}
		set
		{
			LEZmXZouhOx = value;
			yMtmXTDPmka("LyThuyetDam");
		}
	}

	public bool LyThuyetSan
	{
		get
		{
			return kvfmXPdqNlV;
		}
		set
		{
			kvfmXPdqNlV = value;
			yMtmXTDPmka("LyThuyetSan");
		}
	}

	public bool LyThuyetMong
	{
		get
		{
			return FwPmXRWVcnh;
		}
		set
		{
			FwPmXRWVcnh = value;
			yMtmXTDPmka("LyThuyetMong");
		}
	}

	public bool LyThuyetGio
	{
		get
		{
			return M9FmXJTaOcJ;
		}
		set
		{
			M9FmXJTaOcJ = value;
			yMtmXTDPmka("LyThuyetGio");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void yMtmXTDPmka([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool LCZDw06vEE1PbWk7EisI()
	{
		return d6voFv6vKGuukBBF69IZ == null;
	}
}

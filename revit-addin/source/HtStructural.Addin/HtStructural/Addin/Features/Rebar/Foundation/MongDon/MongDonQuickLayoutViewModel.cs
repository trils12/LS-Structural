using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongDon;

public class MongDonQuickLayoutViewModel : MongDonObservableObject
{
	[CompilerGenerated]
	private readonly ObservableCollection<string> StWH7Pc9nRK;

	[CompilerGenerated]
	private ObservableCollection<MongDonSelectableFoundation> RHlH7RWXIjA = new ObservableCollection<MongDonSelectableFoundation>();

	private bool FStH7JtIk9H = true;

	private string QU8H7D3L4Tt = "D12";

	private double t8jH7bs63Rq = 150.0;

	private bool x12H7v69xE6 = true;

	private double PqhH7BSGRAs = 200.0;

	private bool sI5H7G1Cmb4 = true;

	private double jxIH7h6o3R2 = 200.0;

	private bool orsH7wBZxHw = true;

	private string oxnH7Qxdvim = "D12";

	private double q7nH76sltps = 150.0;

	private bool lHMH7rvUlIn = true;

	private double TBBH7XJF7ZK = 200.0;

	private bool vq9H70GQNbX = true;

	private double JfyH72srB1G = 200.0;

	private bool OgkH7f8822O;

	private int XLAH7IwON6j = 50;

	private bool JRqH7y5PfOa;

	private bool nVWH7SZWncT;

	[CompilerGenerated]
	private bool LpZH7WJP0m6;

	[CompilerGenerated]
	private readonly ICommand jucH78sjXr3;

	[CompilerGenerated]
	private readonly ICommand fkMH756cfRn;

	[CompilerGenerated]
	private readonly ICommand J4DH7uVYaMu;

	[CompilerGenerated]
	private readonly ICommand qa9H71Iw2e5;

	internal static object UU9sbSwNSfPuSVEJxi5a;

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return StWH7Pc9nRK;
		}
	}

	public ObservableCollection<MongDonSelectableFoundation> Foundations
	{
		[CompilerGenerated]
		get
		{
			return RHlH7RWXIjA;
		}
		[CompilerGenerated]
		set
		{
			RHlH7RWXIjA = value;
		}
	}

	public bool ApplyBottomX
	{
		get
		{
			return FStH7JtIk9H;
		}
		set
		{
			FStH7JtIk9H = value;
			CPmCanLAX3m("ApplyBottomX");
		}
	}

	public string BottomXDiameter
	{
		get
		{
			return QU8H7D3L4Tt;
		}
		set
		{
			QU8H7D3L4Tt = value;
			CPmCanLAX3m("BottomXDiameter");
		}
	}

	public double BottomXSpacing
	{
		get
		{
			return t8jH7bs63Rq;
		}
		set
		{
			t8jH7bs63Rq = value;
			CPmCanLAX3m("BottomXSpacing");
		}
	}

	public bool BottomXHasLeftHook
	{
		get
		{
			return x12H7v69xE6;
		}
		set
		{
			x12H7v69xE6 = value;
			CPmCanLAX3m("BottomXHasLeftHook");
		}
	}

	public double BottomXLeftHookLength
	{
		get
		{
			return PqhH7BSGRAs;
		}
		set
		{
			PqhH7BSGRAs = value;
			CPmCanLAX3m("BottomXLeftHookLength");
		}
	}

	public bool BottomXHasRightHook
	{
		get
		{
			return sI5H7G1Cmb4;
		}
		set
		{
			sI5H7G1Cmb4 = value;
			CPmCanLAX3m("BottomXHasRightHook");
		}
	}

	public double BottomXRightHookLength
	{
		get
		{
			return jxIH7h6o3R2;
		}
		set
		{
			jxIH7h6o3R2 = value;
			CPmCanLAX3m("BottomXRightHookLength");
		}
	}

	public bool ApplyBottomY
	{
		get
		{
			return orsH7wBZxHw;
		}
		set
		{
			orsH7wBZxHw = value;
			CPmCanLAX3m("ApplyBottomY");
		}
	}

	public string BottomYDiameter
	{
		get
		{
			return oxnH7Qxdvim;
		}
		set
		{
			oxnH7Qxdvim = value;
			CPmCanLAX3m("BottomYDiameter");
		}
	}

	public double BottomYSpacing
	{
		get
		{
			return q7nH76sltps;
		}
		set
		{
			q7nH76sltps = value;
			CPmCanLAX3m("BottomYSpacing");
		}
	}

	public bool BottomYHasLeftHook
	{
		get
		{
			return lHMH7rvUlIn;
		}
		set
		{
			lHMH7rvUlIn = value;
			CPmCanLAX3m("BottomYHasLeftHook");
		}
	}

	public double BottomYLeftHookLength
	{
		get
		{
			return TBBH7XJF7ZK;
		}
		set
		{
			TBBH7XJF7ZK = value;
			CPmCanLAX3m("BottomYLeftHookLength");
		}
	}

	public bool BottomYHasRightHook
	{
		get
		{
			return vq9H70GQNbX;
		}
		set
		{
			vq9H70GQNbX = value;
			CPmCanLAX3m("BottomYHasRightHook");
		}
	}

	public double BottomYRightHookLength
	{
		get
		{
			return JfyH72srB1G;
		}
		set
		{
			JfyH72srB1G = value;
			CPmCanLAX3m("BottomYRightHookLength");
		}
	}

	public bool ApplyCover
	{
		get
		{
			return OgkH7f8822O;
		}
		set
		{
			OgkH7f8822O = value;
			CPmCanLAX3m("ApplyCover");
		}
	}

	public int Cover
	{
		get
		{
			return XLAH7IwON6j;
		}
		set
		{
			XLAH7IwON6j = value;
			CPmCanLAX3m("Cover");
		}
	}

	public bool ApplyLayerSwap
	{
		get
		{
			return JRqH7y5PfOa;
		}
		set
		{
			JRqH7y5PfOa = value;
			CPmCanLAX3m("ApplyLayerSwap");
		}
	}

	public bool IsLayerSwapped
	{
		get
		{
			return nVWH7SZWncT;
		}
		set
		{
			nVWH7SZWncT = value;
			CPmCanLAX3m("IsLayerSwapped");
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return LpZH7WJP0m6;
		}
		[CompilerGenerated]
		private set
		{
			LpZH7WJP0m6 = value;
		}
	}

	public ICommand ConfirmCommand
	{
		[CompilerGenerated]
		get
		{
			return jucH78sjXr3;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return fkMH756cfRn;
		}
	}

	public ICommand CheckAllCommand
	{
		[CompilerGenerated]
		get
		{
			return J4DH7uVYaMu;
		}
	}

	public ICommand UncheckAllCommand
	{
		[CompilerGenerated]
		get
		{
			return qa9H71Iw2e5;
		}
	}

	public MongDonQuickLayoutViewModel(ObservableCollection<string> observableCollection_2)
	{
		StWH7Pc9nRK = observableCollection_2;
		jucH78sjXr3 = new BeamRelayCommand((object object_2) =>
		{
			IsConfirmed = true;
			if (object_2 is Window window)
			{
				window.Close();
			}
		});
		fkMH756cfRn = new BeamRelayCommand((object object_2) =>
		{
			IsConfirmed = false;
			if (object_2 is Window window)
			{
				window.Close();
			}
		});
		J4DH7uVYaMu = new BeamRelayCommand((object object_2) =>
		{
			foreach (MongDonSelectableFoundation foundation in Foundations)
			{
				foundation.IsSelected = true;
			}
		});
		qa9H71Iw2e5 = new BeamRelayCommand((object object_2) =>
		{
			foreach (MongDonSelectableFoundation foundation2 in Foundations)
			{
				foundation2.IsSelected = false;
			}
		});
	}

	[CompilerGenerated]
	private void bqsH7chDJcm(object object_2)
	{
		IsConfirmed = true;
		if (object_2 is Window window)
		{
			window.Close();
		}
	}

	[CompilerGenerated]
	private void CaZH7THDpa7(object object_2)
	{
		IsConfirmed = false;
		if (object_2 is Window window)
		{
			window.Close();
		}
	}

	[CompilerGenerated]
	private void FhaH73p6RgX(object object_2)
	{
		foreach (MongDonSelectableFoundation foundation in Foundations)
		{
			foundation.IsSelected = true;
		}
	}

	[CompilerGenerated]
	private void nRcH7ZjdxC2(object object_2)
	{
		foreach (MongDonSelectableFoundation foundation in Foundations)
		{
			foundation.IsSelected = false;
		}
	}

	internal static bool RWhFu7wNWgSmFw4Vw3YN()
	{
		return UU9sbSwNSfPuSVEJxi5a == null;
	}
}

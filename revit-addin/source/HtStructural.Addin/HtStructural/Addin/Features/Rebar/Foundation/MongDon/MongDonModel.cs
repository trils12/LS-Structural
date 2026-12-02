using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongDon;

public class MongDonModel : MongDonObservableObject
{
	[CompilerGenerated]
	private ObservableCollection<MongDonFoundationItem> Xh5CaGtaFqG = new ObservableCollection<MongDonFoundationItem>();

	private MongDonFoundationItem RgvCahSyr0C;

	private int cI8Cawt7YnI;

	private string rndCaQ8rJLA;

	private double qwHCa6u7khP = 1600.0;

	private double GrlCarfti1B = 1600.0;

	private double DSwCaXYkjJ3 = 700.0;

	private double bHICa093nZY = 250.0;

	private double Q32Ca2DtXyl = 200.0;

	private double SJ0Cafl4Eas = 150.0;

	private static object hg0qtywduytYWpDFHpco;

	public ObservableCollection<MongDonFoundationItem> Foundations
	{
		[CompilerGenerated]
		get
		{
			return Xh5CaGtaFqG;
		}
		[CompilerGenerated]
		set
		{
			Xh5CaGtaFqG = value;
		}
	}

	public MongDonFoundationItem SelectedFoundation
	{
		get
		{
			return RgvCahSyr0C;
		}
		set
		{
			RgvCahSyr0C = value;
			CPmCanLAX3m("SelectedFoundation");
		}
	}

	public int SelectedCount
	{
		get
		{
			return cI8Cawt7YnI;
		}
		set
		{
			cI8Cawt7YnI = value;
			CPmCanLAX3m("SelectedCount");
		}
	}

	public string ElementName
	{
		get
		{
			return rndCaQ8rJLA;
		}
		set
		{
			rndCaQ8rJLA = value;
			CPmCanLAX3m("ElementName");
		}
	}

	public double Width
	{
		get
		{
			return qwHCa6u7khP;
		}
		set
		{
			qwHCa6u7khP = value;
			CPmCanLAX3m("Width");
		}
	}

	public double Length
	{
		get
		{
			return GrlCarfti1B;
		}
		set
		{
			GrlCarfti1B = value;
			CPmCanLAX3m("Length");
		}
	}

	public double Height
	{
		get
		{
			return DSwCaXYkjJ3;
		}
		set
		{
			DSwCaXYkjJ3 = value;
			CPmCanLAX3m("Height");
		}
	}

	public double H1
	{
		get
		{
			return bHICa093nZY;
		}
		set
		{
			bHICa093nZY = value;
			CPmCanLAX3m("H1");
		}
	}

	public double H2
	{
		get
		{
			return Q32Ca2DtXyl;
		}
		set
		{
			Q32Ca2DtXyl = value;
			CPmCanLAX3m("H2");
		}
	}

	public double H3
	{
		get
		{
			return SJ0Cafl4Eas;
		}
		set
		{
			SJ0Cafl4Eas = value;
			CPmCanLAX3m("H3");
		}
	}

	public double TotalHeight => H1 + H2 + H3;

	internal static bool HiiqsYwd1Qgvp7ORhuKW()
	{
		return hg0qtywduytYWpDFHpco == null;
	}
}

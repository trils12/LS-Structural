using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationReinforceZone : ObservableObject
{
	private bool U9rnfpt5t6K = true;

	private string C87nftZYVft = "Dưới cột";

	private double rsSnfzE7uw1 = 2000.0;

	private double GbUnIV7SaoO = 2000.0;

	private bool cw1nInwMKgg = true;

	private string LOknIs5EVjv = "D16";

	private bool gajnIHReUYd = true;

	private string n2ZnIUQiwuN = "D16";

	private double URrnILCYELK = 100.0;

	private double l2LnICAJFBC = 300.0;

	internal static object SFVeeahFkZ3a8ZpUSV2n;

	public bool IsEnabled
	{
		get
		{
			return U9rnfpt5t6K;
		}
		set
		{
			U9rnfpt5t6K = value;
			OnPropertyChanged("IsEnabled");
		}
	}

	public string ZoneName
	{
		get
		{
			return C87nftZYVft;
		}
		set
		{
			C87nftZYVft = value;
			OnPropertyChanged("ZoneName");
		}
	}

	public double ZoneLength
	{
		get
		{
			return rsSnfzE7uw1;
		}
		set
		{
			rsSnfzE7uw1 = value;
			OnPropertyChanged("ZoneLength");
		}
	}

	public double ZoneWidth
	{
		get
		{
			return GbUnIV7SaoO;
		}
		set
		{
			GbUnIV7SaoO = value;
			OnPropertyChanged("ZoneWidth");
		}
	}

	public bool IsXEnabled
	{
		get
		{
			return cw1nInwMKgg;
		}
		set
		{
			cw1nInwMKgg = value;
			OnPropertyChanged("IsXEnabled");
		}
	}

	public string DiameterX
	{
		get
		{
			return LOknIs5EVjv;
		}
		set
		{
			LOknIs5EVjv = value;
			OnPropertyChanged("DiameterX");
		}
	}

	public bool IsYEnabled
	{
		get
		{
			return gajnIHReUYd;
		}
		set
		{
			gajnIHReUYd = value;
			OnPropertyChanged("IsYEnabled");
		}
	}

	public string DiameterY
	{
		get
		{
			return n2ZnIUQiwuN;
		}
		set
		{
			n2ZnIUQiwuN = value;
			OnPropertyChanged("DiameterY");
		}
	}

	public double Spacing
	{
		get
		{
			return URrnILCYELK;
		}
		set
		{
			URrnILCYELK = value;
			OnPropertyChanged("Spacing");
		}
	}

	public double Extend
	{
		get
		{
			return l2LnICAJFBC;
		}
		set
		{
			l2LnICAJFBC = value;
			OnPropertyChanged("Extend");
		}
	}

	public FoundationReinforceZone vMknfdEeM6W()
	{
		return new FoundationReinforceZone
		{
			IsEnabled = IsEnabled,
			ZoneName = ZoneName,
			ZoneLength = ZoneLength,
			ZoneWidth = ZoneWidth,
			IsXEnabled = IsXEnabled,
			DiameterX = DiameterX,
			IsYEnabled = IsYEnabled,
			DiameterY = DiameterY,
			Spacing = Spacing,
			Extend = Extend
		};
	}

	internal static bool KsoEeihFAKEPeXXTSLLo()
	{
		return SFVeeahFkZ3a8ZpUSV2n == null;
	}
}

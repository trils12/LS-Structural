using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Circular.Services;

public class CircularColumnStirrupItem : ObservableObject
{
	private string OYInhBVT9rQ;

	private int W1SnhG2IUgi;

	private string TRanhh572rt = "D8";

	private string W5ynhwHD5pc = "M_T1";

	private string Y9onhQ1i1AY = "Stirrup - 135 deg";

	private StirrupDistributionType Qoxnh6VybMh = StirrupDistributionType.ThreeZone;

	private double vabnhrxE6f8 = 100.0;

	private double rgTnhXtfw1C = 200.0;

	private static object SKjUxnhABTnSZFrgvx7x;

	public string StoryName
	{
		get
		{
			return OYInhBVT9rQ;
		}
		set
		{
			OYInhBVT9rQ = value;
			OnPropertyChanged("StoryName");
		}
	}

	public int StoryIndex
	{
		get
		{
			return W1SnhG2IUgi;
		}
		set
		{
			W1SnhG2IUgi = value;
			OnPropertyChanged("StoryIndex");
		}
	}

	public string Diameter
	{
		get
		{
			return TRanhh572rt;
		}
		set
		{
			TRanhh572rt = value;
			OnPropertyChanged("Diameter");
		}
	}

	public string Shape
	{
		get
		{
			return W5ynhwHD5pc;
		}
		set
		{
			W5ynhwHD5pc = value;
			OnPropertyChanged("Shape");
		}
	}

	public string Hook
	{
		get
		{
			return Y9onhQ1i1AY;
		}
		set
		{
			Y9onhQ1i1AY = value;
			OnPropertyChanged("Hook");
		}
	}

	public StirrupDistributionType DistributionType
	{
		get
		{
			return Qoxnh6VybMh;
		}
		set
		{
			if (Qoxnh6VybMh != value)
			{
				Qoxnh6VybMh = value;
				OnPropertyChanged("DistributionType");
				OnPropertyChanged("IsUniform");
				OnPropertyChanged("IsTwoZone");
				OnPropertyChanged("IsThreeZone");
			}
		}
	}

	public bool IsUniform
	{
		get
		{
			return DistributionType == StirrupDistributionType.Uniform;
		}
		set
		{
			if (value)
			{
				DistributionType = StirrupDistributionType.Uniform;
			}
		}
	}

	public bool IsTwoZone
	{
		get
		{
			return DistributionType == StirrupDistributionType.TwoZone;
		}
		set
		{
			if (value)
			{
				DistributionType = StirrupDistributionType.TwoZone;
			}
		}
	}

	public bool IsThreeZone
	{
		get
		{
			return DistributionType == StirrupDistributionType.ThreeZone;
		}
		set
		{
			if (value)
			{
				DistributionType = StirrupDistributionType.ThreeZone;
			}
		}
	}

	public double SpacingSupport
	{
		get
		{
			return vabnhrxE6f8;
		}
		set
		{
			vabnhrxE6f8 = value;
			OnPropertyChanged("SpacingSupport");
		}
	}

	public double SpacingCenter
	{
		get
		{
			return rgTnhXtfw1C;
		}
		set
		{
			rgTnhXtfw1C = value;
			OnPropertyChanged("SpacingCenter");
		}
	}

	internal static bool z5oDh7hAGFWCYgkR9Khr()
	{
		return SKjUxnhABTnSZFrgvx7x == null;
	}
}

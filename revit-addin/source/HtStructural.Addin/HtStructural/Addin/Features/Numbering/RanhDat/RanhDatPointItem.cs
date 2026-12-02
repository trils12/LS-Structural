using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.RanhDat;

public class RanhDatPointItem : ObservableObject
{
	private string ib4UGOHngiZ = "";

	private string BCRUGqE839L = "";

	private string UtYUGg1BcMx = "";

	private static object IjW7ZkwbtuETyjWaiQSa;

	public string Name
	{
		get
		{
			return ib4UGOHngiZ;
		}
		set
		{
			if (ib4UGOHngiZ != value)
			{
				ib4UGOHngiZ = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public string X
	{
		get
		{
			return BCRUGqE839L;
		}
		set
		{
			if (BCRUGqE839L != value)
			{
				BCRUGqE839L = value;
				OnPropertyChanged("X");
			}
		}
	}

	public string Y
	{
		get
		{
			return UtYUGg1BcMx;
		}
		set
		{
			if (UtYUGg1BcMx != value)
			{
				UtYUGg1BcMx = value;
				OnPropertyChanged("Y");
			}
		}
	}

	internal static bool cFJRnFwbzWaPvm4s5cmX()
	{
		return IjW7ZkwbtuETyjWaiQSa == null;
	}
}

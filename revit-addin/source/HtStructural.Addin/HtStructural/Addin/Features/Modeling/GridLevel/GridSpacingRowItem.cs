using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.GridLevel;

public class GridSpacingRowItem : ObservableObject
{
	private string BfQnERuibHN;

	private double w9anEJivkpJ;

	private int g5UnED2iXt2;

	internal static object Nps7FnhtIrPFKrocGtsL;

	public int Index
	{
		get
		{
			return g5UnED2iXt2;
		}
		set
		{
			if (g5UnED2iXt2 != value)
			{
				g5UnED2iXt2 = value;
				OnPropertyChanged("Index");
			}
		}
	}

	public string Name
	{
		get
		{
			return BfQnERuibHN;
		}
		set
		{
			if (BfQnERuibHN != value)
			{
				BfQnERuibHN = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public double Distance
	{
		get
		{
			return w9anEJivkpJ;
		}
		set
		{
			if (w9anEJivkpJ != value)
			{
				w9anEJivkpJ = value;
				OnPropertyChanged("Distance");
			}
		}
	}

	public GridSpacingRowItem(int int_1, double double_1 = 0.0)
	{
		g5UnED2iXt2 = int_1;
		w9anEJivkpJ = double_1;
		BfQnERuibHN = "";
	}

	internal static bool QikG2whtyUx15Zr5xw3Y()
	{
		return Nps7FnhtIrPFKrocGtsL == null;
	}
}

using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.GridLevel;

public class LevelRowItem : ObservableObject
{
	private string c0vnEfU2nVF;

	private double BUEnEIgbYya;

	private double QAnnEyHiIiM;

	private int LsTnEShG6r1;

	internal static object cF6K2qhtuoXrfUP5SuYw;

	public int Index
	{
		get
		{
			return LsTnEShG6r1;
		}
		set
		{
			if (LsTnEShG6r1 != value)
			{
				LsTnEShG6r1 = value;
				OnPropertyChanged("Index");
			}
		}
	}

	public string Name
	{
		get
		{
			return c0vnEfU2nVF;
		}
		set
		{
			if (c0vnEfU2nVF != value)
			{
				c0vnEfU2nVF = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public double Elevation
	{
		get
		{
			return BUEnEIgbYya;
		}
		set
		{
			if (BUEnEIgbYya != value)
			{
				BUEnEIgbYya = value;
				OnPropertyChanged("Elevation");
			}
		}
	}

	public double Distance
	{
		get
		{
			return QAnnEyHiIiM;
		}
		set
		{
			if (QAnnEyHiIiM != value)
			{
				QAnnEyHiIiM = value;
				OnPropertyChanged("Distance");
			}
		}
	}

	public LevelRowItem(int int_1, double double_2 = 0.0, double double_3 = 0.0)
	{
		LsTnEShG6r1 = int_1;
		BUEnEIgbYya = double_2;
		QAnnEyHiIiM = double_3;
		c0vnEfU2nVF = "";
	}

	internal static bool cKLsQmht19yqOXK8PhVT()
	{
		return cF6K2qhtuoXrfUP5SuYw == null;
	}
}

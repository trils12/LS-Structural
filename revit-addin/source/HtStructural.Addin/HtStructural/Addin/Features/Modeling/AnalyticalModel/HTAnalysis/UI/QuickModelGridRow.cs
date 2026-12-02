using System;
using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public class QuickModelGridRow : INotifyPropertyChanged
{
	private string BG4NuKIKcZl = "";

	private double ORCNuEXiNqC;

	private double mnpNu48Ab7D;

	internal static object pEEaB06YJ5qG3VKY98AV;

	public string Name
	{
		get
		{
			return BG4NuKIKcZl;
		}
		set
		{
			if (BG4NuKIKcZl != value)
			{
				BG4NuKIKcZl = value;
				jMjNuaBIODO("Name");
			}
		}
	}

	public double Spacing
	{
		get
		{
			return ORCNuEXiNqC;
		}
		set
		{
			if (Math.Abs(ORCNuEXiNqC - value) > 1E-09)
			{
				ORCNuEXiNqC = value;
				jMjNuaBIODO("Spacing");
			}
		}
	}

	public double Ordinate
	{
		get
		{
			return mnpNu48Ab7D;
		}
		set
		{
			if (Math.Abs(mnpNu48Ab7D - value) > 1E-09)
			{
				mnpNu48Ab7D = value;
				jMjNuaBIODO("Ordinate");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void jMjNuaBIODO(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool wFs5mc6YD0ZAEG818ORm()
	{
		return pEEaB06YJ5qG3VKY98AV == null;
	}
}

using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtSoilBay : INotifyPropertyChanged
{
	private static object nH6FnS648WsbBxRnsCfh;

	public string Id { get; set; } = "";

	public string Label { get; set; } = "";

	public double X1 { get; set; }

	public double X2 { get; set; }

	public double Y1 { get; set; }

	public double Y2 { get; set; }

	public double HoleX1 { get; set; }

	public double HoleX2 { get; set; }

	public double HoleY1 { get; set; }

	public double HoleY2 { get; set; }

	public List<(double X1, double Y1, double X2, double Y2)> MiterLines { get; } = new List<(double, double, double, double)>();

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool Ap7K0W645Lh3b9XQum6i()
	{
		return nH6FnS648WsbBxRnsCfh == null;
	}
}

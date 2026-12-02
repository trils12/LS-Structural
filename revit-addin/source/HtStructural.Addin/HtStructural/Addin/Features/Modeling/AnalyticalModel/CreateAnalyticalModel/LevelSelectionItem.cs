using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

public class LevelSelectionItem : ObservableObject
{
	[CompilerGenerated]
	private ElementId cifjs0l2174;

	[CompilerGenerated]
	private string Vdijs2YT4K0;

	[CompilerGenerated]
	private double u7Djsfg1QuG;

	private bool PQFjsIdJgCb;

	internal static object q7Farn6rf1OFFYJfRdVB;

	public ElementId LevelId
	{
		[CompilerGenerated]
		get
		{
			return cifjs0l2174;
		}
		[CompilerGenerated]
		set
		{
			cifjs0l2174 = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return Vdijs2YT4K0;
		}
		[CompilerGenerated]
		set
		{
			Vdijs2YT4K0 = value;
		}
	}

	public double Elevation
	{
		[CompilerGenerated]
		get
		{
			return u7Djsfg1QuG;
		}
		[CompilerGenerated]
		set
		{
			u7Djsfg1QuG = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return PQFjsIdJgCb;
		}
		set
		{
			PQFjsIdJgCb = value;
			OnPropertyChanged("IsSelected");
		}
	}

	internal static bool BaVHp56rIbiCWb2XFPG1()
	{
		return q7Farn6rf1OFFYJfRdVB == null;
	}
}

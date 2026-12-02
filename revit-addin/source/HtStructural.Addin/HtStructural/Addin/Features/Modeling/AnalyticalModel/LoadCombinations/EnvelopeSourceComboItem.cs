using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class EnvelopeSourceComboItem : INotifyPropertyChanged
{
	private bool KmXmA1laOR4;

	[CompilerGenerated]
	private string CnImA7iZLLY;

	[CompilerGenerated]
	private string ybdmAOv8bWU;

	[CompilerGenerated]
	private LoadCombinationState O2HmAqiBEgd;

	[CompilerGenerated]
	private ElementId B9mmAg7g9Za;

	private static object riru626Q6A36TLon3tSf;

	public bool IsSelected
	{
		get
		{
			return KmXmA1laOR4;
		}
		set
		{
			KmXmA1laOR4 = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return CnImA7iZLLY;
		}
		[CompilerGenerated]
		set
		{
			CnImA7iZLLY = value;
		}
	}

	public string StateDisplay
	{
		[CompilerGenerated]
		get
		{
			return ybdmAOv8bWU;
		}
		[CompilerGenerated]
		set
		{
			ybdmAOv8bWU = value;
		}
	}

	public LoadCombinationState State
	{
		[CompilerGenerated]
		get
		{
			return O2HmAqiBEgd;
		}
		[CompilerGenerated]
		set
		{
			O2HmAqiBEgd = value;
		}
	}

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return B9mmAg7g9Za;
		}
		[CompilerGenerated]
		set
		{
			B9mmAg7g9Za = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool nlNA116QriBo1CTSagg3()
	{
		return riru626Q6A36TLon3tSf == null;
	}
}

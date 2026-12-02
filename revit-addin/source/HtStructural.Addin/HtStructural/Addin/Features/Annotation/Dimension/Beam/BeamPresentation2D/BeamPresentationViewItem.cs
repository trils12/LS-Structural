using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.BeamPresentation2D;

public class BeamPresentationViewItem : INotifyPropertyChanged
{
	private bool kJHswUl6AQW = true;

	private string xnJswL3WBvB = "Sẵn sàng";

	private string ddCswCTehvw;

	private string WNkswiCNyOe;

	[CompilerGenerated]
	private View uVAsweioPUk;

	internal static object GrPBFjwlEctkPyeR8ik8;

	public View View
	{
		[CompilerGenerated]
		get
		{
			return uVAsweioPUk;
		}
		[CompilerGenerated]
		set
		{
			uVAsweioPUk = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return kJHswUl6AQW;
		}
		set
		{
			kJHswUl6AQW = value;
			ONqswHsIqK9("IsSelected");
		}
	}

	public string ViewName
	{
		get
		{
			return ddCswCTehvw;
		}
		set
		{
			ddCswCTehvw = value;
			ONqswHsIqK9("ViewName");
		}
	}

	public string SheetName
	{
		get
		{
			return WNkswiCNyOe;
		}
		set
		{
			WNkswiCNyOe = value;
			ONqswHsIqK9("SheetName");
		}
	}

	public string Status
	{
		get
		{
			return xnJswL3WBvB;
		}
		set
		{
			xnJswL3WBvB = value;
			ONqswHsIqK9("Status");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void ONqswHsIqK9(string string_3)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_3));
	}

	internal static bool jv54ntwl4Of9fwh1lNrh()
	{
		return GrPBFjwlEctkPyeR8ik8 == null;
	}
}

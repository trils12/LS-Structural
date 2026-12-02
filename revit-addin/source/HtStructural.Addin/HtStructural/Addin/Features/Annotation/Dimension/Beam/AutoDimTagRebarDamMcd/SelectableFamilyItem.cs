using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

public class SelectableFamilyItem : ObservableObject
{
	private string WbyUuu7iiME;

	private bool YOKUu1fyXUV;

	[CompilerGenerated]
	private ElementId labUu7qEMyy;

	internal static object ccH5rNwhOpmTvUDRkeg0;

	public string Name
	{
		get
		{
			return WbyUuu7iiME;
		}
		set
		{
			WbyUuu7iiME = value;
			OnPropertyChanged("Name");
		}
	}

	public bool IsSelected
	{
		get
		{
			return YOKUu1fyXUV;
		}
		set
		{
			YOKUu1fyXUV = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public ElementId FamilyId
	{
		[CompilerGenerated]
		get
		{
			return labUu7qEMyy;
		}
		[CompilerGenerated]
		set
		{
			labUu7qEMyy = value;
		}
	}

	internal static bool j2j5pnwhqLEmuDpoHyTl()
	{
		return ccH5rNwhOpmTvUDRkeg0 == null;
	}
}

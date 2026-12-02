using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.CreatMcnDam;

public class McnPickPoint : ObservableObject
{
	[CompilerGenerated]
	private int xoJU5ah23IR;

	[CompilerGenerated]
	private XYZ PIfU5K14xWI;

	[CompilerGenerated]
	private FamilyInstance TWGU5EuSyQj;

	[CompilerGenerated]
	private string kooU54uYAeY;

	[CompilerGenerated]
	private string oM9U5opt7qI;

	private string FNsU5kj8yP6;

	[CompilerGenerated]
	private string qLdU5AK6RqR;

	internal static object rOXmKCwhh8MJrBhvl7ra;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return xoJU5ah23IR;
		}
		[CompilerGenerated]
		set
		{
			xoJU5ah23IR = value;
		}
	}

	public XYZ WorldPoint
	{
		[CompilerGenerated]
		get
		{
			return PIfU5K14xWI;
		}
		[CompilerGenerated]
		set
		{
			PIfU5K14xWI = value;
		}
	}

	public FamilyInstance NearestBeam
	{
		[CompilerGenerated]
		get
		{
			return TWGU5EuSyQj;
		}
		[CompilerGenerated]
		set
		{
			TWGU5EuSyQj = value;
		}
	}

	public string BeamMark
	{
		[CompilerGenerated]
		get
		{
			return kooU54uYAeY;
		}
		[CompilerGenerated]
		set
		{
			kooU54uYAeY = value;
		}
	}

	public string SectionSize
	{
		[CompilerGenerated]
		get
		{
			return oM9U5opt7qI;
		}
		[CompilerGenerated]
		set
		{
			oM9U5opt7qI = value;
		}
	}

	public string ExpectedName
	{
		get
		{
			return FNsU5kj8yP6;
		}
		set
		{
			FNsU5kj8yP6 = value;
			OnPropertyChanged("ExpectedName");
		}
	}

	public string CreatedViewName
	{
		[CompilerGenerated]
		get
		{
			return qLdU5AK6RqR;
		}
		[CompilerGenerated]
		set
		{
			qLdU5AK6RqR = value;
		}
	}

	internal static bool Tr9YtGwhwOLA805AaO92()
	{
		return rOXmKCwhh8MJrBhvl7ra == null;
	}
}

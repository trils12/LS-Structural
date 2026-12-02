using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public class MongDonViewTemplateOption
{
	[CompilerGenerated]
	private ElementId J6PiJTt7VBj = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string O9YiJ3Ne6mB = "<Không áp dụng>";

	internal static object cpoqKlQVF4BVR53Za1H6;

	public ElementId ViewId
	{
		[CompilerGenerated]
		get
		{
			return J6PiJTt7VBj;
		}
		[CompilerGenerated]
		set
		{
			J6PiJTt7VBj = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return O9YiJ3Ne6mB;
		}
		[CompilerGenerated]
		set
		{
			O9YiJ3Ne6mB = value;
		}
	}

	public override string ToString()
	{
		return Name;
	}

	internal static bool lbQP3gQVYUl0rUMKUT5b()
	{
		return cpoqKlQVF4BVR53Za1H6 == null;
	}
}

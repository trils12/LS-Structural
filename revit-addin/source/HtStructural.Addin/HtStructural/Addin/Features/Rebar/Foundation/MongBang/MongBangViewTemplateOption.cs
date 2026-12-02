using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public class MongBangViewTemplateOption
{
	[CompilerGenerated]
	private ElementId xO4HDGVjMok = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string zp0HDhFkQgn = "<None>";

	private static object IwPk9jwjri6cuqO6uddc;

	public ElementId TemplateId
	{
		[CompilerGenerated]
		get
		{
			return xO4HDGVjMok;
		}
		[CompilerGenerated]
		set
		{
			xO4HDGVjMok = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return zp0HDhFkQgn;
		}
		[CompilerGenerated]
		set
		{
			zp0HDhFkQgn = value;
		}
	}

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool yVZ1xPwjXmP8dLRKS5Kt()
	{
		return IwPk9jwjri6cuqO6uddc == null;
	}
}

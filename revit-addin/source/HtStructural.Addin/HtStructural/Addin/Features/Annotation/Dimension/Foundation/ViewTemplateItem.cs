using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Annotation.Dimension.Foundation;

public class ViewTemplateItem
{
	[CompilerGenerated]
	private View THdnET3kvhR;

	[CompilerGenerated]
	private string stInE38MC7c;

	private static object DZ4DjJht6df29raVEIIC;

	public View View
	{
		[CompilerGenerated]
		get
		{
			return THdnET3kvhR;
		}
		[CompilerGenerated]
		set
		{
			THdnET3kvhR = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return stInE38MC7c;
		}
		[CompilerGenerated]
		set
		{
			stInE38MC7c = value;
		}
	}

	public ViewTemplateItem(View view_1)
	{
		View = view_1;
		if (view_1 == null)
		{
			Name = "None";
		}
		else
		{
			Name = view_1.Name;
		}
	}

	internal static bool sqDsuqhtrBhXKXXRnCyB()
	{
		return DZ4DjJht6df29raVEIIC == null;
	}
}

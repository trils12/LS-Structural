using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.ViewSheet.View.ViewCopy;

public sealed class ViewCopyViewGroup : ObservableObject
{
	[CompilerGenerated]
	private readonly string VAtoAnmnOe;

	[CompilerGenerated]
	private readonly ObservableCollection<ViewCopyViewItem> Jt9oF9XFH1 = new ObservableCollection<ViewCopyViewItem>();

	private static object nd6FuFhq7jAS7cV8VeDQ;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return VAtoAnmnOe;
		}
	}

	public ObservableCollection<ViewCopyViewItem> Children
	{
		[CompilerGenerated]
		get
		{
			return Jt9oF9XFH1;
		}
	}

	public ViewCopyViewGroup(string string_1)
	{
		VAtoAnmnOe = string_1;
	}

	internal static bool RSf6ZshqOong2qOUke2P()
	{
		return nd6FuFhq7jAS7cV8VeDQ == null;
	}
}

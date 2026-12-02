using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;
using HtStructural.Addin.Windows;

namespace HtStructural.Addin.Features.Annotation.Tag.Alignment;

public class TagAlignmentHandler : IExternalEventHandler
{
	private readonly TagAlignmentWindow Y94PoX0bw2;

	[CompilerGenerated]
	private TagAlignmentRequestId xiZPkc6Oqd;

	private static object owysEUh5Ue46v6K1RJRh;

	public TagAlignmentRequestId Request
	{
		[CompilerGenerated]
		get
		{
			return xiZPkc6Oqd;
		}
		[CompilerGenerated]
		set
		{
			xiZPkc6Oqd = value;
		}
	}

	public TagAlignmentHandler(TagAlignmentWindow tagAlignmentWindow_1)
	{
		Y94PoX0bw2 = tagAlignmentWindow_1 ?? throw new ArgumentNullException("window");
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (Request == TagAlignmentRequestId.Execute)
			{
				Y94PoX0bw2.k6DRktn33Z(uiapplication_0);
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Tag Alignment Error", ex.Message);
		}
		finally
		{
			Request = TagAlignmentRequestId.None;
		}
	}

	public string GetName()
	{
		return "TagAlignmentHandler";
	}

	internal static bool eJDqgCh5LCLi7i9AFK24()
	{
		return owysEUh5Ue46v6K1RJRh == null;
	}
}

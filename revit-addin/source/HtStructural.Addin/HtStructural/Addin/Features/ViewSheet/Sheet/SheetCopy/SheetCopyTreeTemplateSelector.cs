using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.SheetCopy;

public sealed class SheetCopyTreeTemplateSelector : DataTemplateSelector
{
	[CompilerGenerated]
	private DataTemplate? iwlqzTUaDc;

	[CompilerGenerated]
	private DataTemplate? Em4gVv3Dq1;

	internal static object? ggDuwxhOqTUywb3DcRY8;

	public DataTemplate? GroupTemplate
	{
		[CompilerGenerated]
		get
		{
			return iwlqzTUaDc;
		}
		[CompilerGenerated]
		set
		{
			iwlqzTUaDc = value;
		}
	}

	public DataTemplate? SheetTemplate
	{
		[CompilerGenerated]
		get
		{
			return Em4gVv3Dq1;
		}
		[CompilerGenerated]
		set
		{
			Em4gVv3Dq1 = value;
		}
	}

	public override DataTemplate SelectTemplate(object item, DependencyObject container)
	{
		if (item is SheetCopySheetNode)
		{
			return SheetTemplate ?? base.SelectTemplate(item, container);
		}
		if (item is SheetCopyGroupNode)
		{
			return GroupTemplate ?? base.SelectTemplate(item, container);
		}
		return base.SelectTemplate(item, container);
	}

	internal static bool ansRWwhOg9jnLOSi3AyY()
	{
		return ggDuwxhOqTUywb3DcRY8 == null;
	}
}

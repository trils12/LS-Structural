using System.Windows;

namespace HtStructural.Addin.Unsorted;

public class BindingProxy : Freezable
{
	public static readonly DependencyProperty sqMnyAlhm5e;

	private static object ztOMMMhYmWHrULJZONGa;

	public object Data
	{
		get
		{
			return ((DependencyObject)this).GetValue(sqMnyAlhm5e);
		}
		set
		{
			((DependencyObject)this).SetValue(sqMnyAlhm5e, value);
		}
	}

	protected override Freezable CreateInstanceCore()
	{
		return (Freezable)(object)new BindingProxy();
	}

	static BindingProxy()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		sqMnyAlhm5e = DependencyProperty.Register("Data", typeof(object), typeof(BindingProxy), new PropertyMetadata((PropertyChangedCallback)null));
	}

	internal static bool RpInFvhYj1os7JYhlhWg()
	{
		return ztOMMMhYmWHrULJZONGa == null;
	}
}

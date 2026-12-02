using System.Windows;

namespace HtStructural.Addin.Unsorted;

public class BindingDataProxy : Freezable
{
	public static readonly DependencyProperty qstnxFqgK27;

	private static object bDQ583haouZqbcOdVsCJ;

	public object Data
	{
		get
		{
			return ((DependencyObject)this).GetValue(qstnxFqgK27);
		}
		set
		{
			((DependencyObject)this).SetValue(qstnxFqgK27, value);
		}
	}

	protected override Freezable CreateInstanceCore()
	{
		return (Freezable)(object)new BindingDataProxy();
	}

	static BindingDataProxy()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		qstnxFqgK27 = DependencyProperty.Register("Data", typeof(object), typeof(BindingDataProxy), new PropertyMetadata((PropertyChangedCallback)null));
	}

	internal static bool V3E0irhakAF0ImsCSADg()
	{
		return bDQ583haouZqbcOdVsCJ == null;
	}
}

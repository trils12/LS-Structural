using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace HtStructural.Addin.Unsorted;

public class LabeledValueField : ContentControl
{
	public static readonly DependencyProperty LabelProperty;

	public static readonly DependencyProperty SymbolProperty;

	public static readonly DependencyProperty UnitProperty;

	public static readonly DependencyProperty SymbolWidthProperty;

	public static readonly DependencyProperty ValueWidthProperty;

	public static readonly DependencyProperty UnitWidthProperty;

	internal static object CapxbVhSmWlldk3MWuRB;

	public string Label
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(LabelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LabelProperty, (object)value);
		}
	}

	public string? Symbol
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(SymbolProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SymbolProperty, (object)value);
		}
	}

	public string? Unit
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(UnitProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UnitProperty, (object)value);
		}
	}

	public GridLength SymbolWidth
	{
		get
		{
			return (GridLength)((DependencyObject)this).GetValue(SymbolWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SymbolWidthProperty, (object)value);
		}
	}

	public GridLength ValueWidth
	{
		get
		{
			return (GridLength)((DependencyObject)this).GetValue(ValueWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueWidthProperty, (object)value);
		}
	}

	public GridLength UnitWidth
	{
		get
		{
			return (GridLength)((DependencyObject)this).GetValue(UnitWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UnitWidthProperty, (object)value);
		}
	}

	protected override void OnContentChanged(object oldContent, object newContent)
	{
		base.OnContentChanged(oldContent, newContent);
		jebjm6Vew4();
	}

	private void jebjm6Vew4()
	{
		if (Content is UIElement element && !string.IsNullOrEmpty(Label) && string.IsNullOrEmpty(AutomationProperties.GetName((DependencyObject)(object)element)))
		{
			string value = ((!string.IsNullOrEmpty(Unit) && !(Unit == "—")) ? (Label + " (" + Unit + ")") : Label);
			AutomationProperties.SetName((DependencyObject)(object)element, value);
		}
	}

	static LabeledValueField()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected Obj, but got Unknown
		LabelProperty = DependencyProperty.Register("Label", typeof(string), typeof(LabeledValueField), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((LabeledValueField)(object)d).jebjm6Vew4();
		})));
		SymbolProperty = DependencyProperty.Register("Symbol", typeof(string), typeof(LabeledValueField), new PropertyMetadata((PropertyChangedCallback)null));
		UnitProperty = DependencyProperty.Register("Unit", typeof(string), typeof(LabeledValueField), new PropertyMetadata((PropertyChangedCallback)null));
		SymbolWidthProperty = DependencyProperty.Register("SymbolWidth", typeof(GridLength), typeof(LabeledValueField), new PropertyMetadata((object)new GridLength(36.0)));
		ValueWidthProperty = DependencyProperty.Register("ValueWidth", typeof(GridLength), typeof(LabeledValueField), new PropertyMetadata((object)new GridLength(96.0)));
		UnitWidthProperty = DependencyProperty.Register("UnitWidth", typeof(GridLength), typeof(LabeledValueField), new PropertyMetadata((object)new GridLength(44.0)));
	}

	internal static bool Y3AFomhSjmr68twrZCNK()
	{
		return CapxbVhSmWlldk3MWuRB == null;
	}
}

using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace HtStructural.Addin.UI.Controls;

public partial class NumericUpDown : UserControl, IComponentConnector
{
	private static readonly Regex CBp9t9vjUZ;

	public static readonly DependencyProperty ipy9zcwfCn;

	public static readonly DependencyProperty XZuxV4YeOt;

	public static readonly DependencyProperty wyBxnYGd6R;

	public static readonly DependencyProperty vCrxsTy9OO;

	public static readonly DependencyProperty eetxHlICeS;

	public static readonly DependencyProperty RkYxUjMZwj;

	public static readonly RoutedEvent jnWxLlNWOF;

	private bool cZvxC8hQk2;

	internal static object EQXo3Lhyk0hdQ6toONDA;

	public double Value
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ipy9zcwfCn);
		}
		set
		{
			((DependencyObject)this).SetValue(ipy9zcwfCn, (object)value);
		}
	}

	public double Minimum
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(XZuxV4YeOt);
		}
		set
		{
			((DependencyObject)this).SetValue(XZuxV4YeOt, (object)value);
		}
	}

	public double Maximum
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(wyBxnYGd6R);
		}
		set
		{
			((DependencyObject)this).SetValue(wyBxnYGd6R, (object)value);
		}
	}

	public double Increment
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(vCrxsTy9OO);
		}
		set
		{
			((DependencyObject)this).SetValue(vCrxsTy9OO, (object)value);
		}
	}

	public string Unit
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(eetxHlICeS);
		}
		set
		{
			((DependencyObject)this).SetValue(eetxHlICeS, (object)value);
		}
	}

	public int DecimalPlaces
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(RkYxUjMZwj);
		}
		set
		{
			((DependencyObject)this).SetValue(RkYxUjMZwj, (object)value);
		}
	}

	public event RoutedPropertyChangedEventHandler<double> ValueChanged
	{
		add
		{
			AddHandler(jnWxLlNWOF, value);
		}
		remove
		{
			RemoveHandler(jnWxLlNWOF, value);
		}
	}

	public NumericUpDown()
	{
		InitializeComponent();
	}

	private static object Yoy9kKGQaE(object object_1, object object_2)
	{
		if (!(object_1 is NumericUpDown numericUpDown) || !(object_2 is double val))
		{
			return object_2;
		}
		double val2 = Math.Max(numericUpDown.Minimum, val);
		val2 = Math.Min(numericUpDown.Maximum, val2);
		if (numericUpDown.DecimalPlaces >= 0)
		{
			val2 = Math.Round(val2, numericUpDown.DecimalPlaces);
		}
		return val2;
	}

	private static void sKh9AhnApn(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is NumericUpDown numericUpDown)
		{
			RoutedPropertyChangedEventArgs<double> e2 = new RoutedPropertyChangedEventArgs<double>((double)e.OldValue, (double)e.NewValue, jnWxLlNWOF);
			numericUpDown.RaiseEvent(e2);
		}
	}

	private void uuQ9F9Yvxb(object sender, MouseButtonEventArgs e)
	{
		Value += Increment;
	}

	private void tHA9YbH5o5(object sender, MouseButtonEventArgs e)
	{
		Value -= Increment;
	}

	private void Rxd9dDUxvI(object sender, TextCompositionEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			bool flag = Regex.IsMatch(textBox.Text.Insert(textBox.CaretIndex, e.Text), "^-?(\\d*[.,]?\\d*)?$");
			e.Handled = !flag;
		}
	}

	private void iM89peKxbZ(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox { Text: var text } textBox)
		{
			if (text == null)
			{
				text = "";
			}
			if (!double.TryParse(text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				textBox.Text = Value.ToString($"F{DecimalPlaces}", CultureInfo.InvariantCulture);
			}
			else
			{
				Value = result;
			}
		}
	}

	static NumericUpDown()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_005a: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		CBp9t9vjUZ = new Regex("^[+-]?(\\d+\\.?\\d*|\\.\\d+)$");
		ipy9zcwfCn = DependencyProperty.Register("Value", typeof(double), typeof(NumericUpDown), (PropertyMetadata)(object)new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, sKh9AhnApn, Yoy9kKGQaE));
		XZuxV4YeOt = DependencyProperty.Register("Minimum", typeof(double), typeof(NumericUpDown), new PropertyMetadata((object)double.MinValue));
		wyBxnYGd6R = DependencyProperty.Register("Maximum", typeof(double), typeof(NumericUpDown), new PropertyMetadata((object)double.MaxValue));
		vCrxsTy9OO = DependencyProperty.Register("Increment", typeof(double), typeof(NumericUpDown), new PropertyMetadata((object)1.0));
		eetxHlICeS = DependencyProperty.Register("Unit", typeof(string), typeof(NumericUpDown), new PropertyMetadata((PropertyChangedCallback)null));
		RkYxUjMZwj = DependencyProperty.Register("DecimalPlaces", typeof(int), typeof(NumericUpDown), new PropertyMetadata((object)2));
		jnWxLlNWOF = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<double>), typeof(NumericUpDown));
	}

	internal static bool oBV6u5hyApmDqkDvUh7r()
	{
		return EQXo3Lhyk0hdQ6toONDA == null;
	}
}

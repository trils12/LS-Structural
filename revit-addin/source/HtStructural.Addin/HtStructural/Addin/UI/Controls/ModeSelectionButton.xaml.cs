using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace HtStructural.Addin.UI.Controls;

public partial class ModeSelectionButton : UserControl, IComponentConnector
{
	public static readonly DependencyProperty BwM97fuRTg;

	public static readonly DependencyProperty qFc9OxG1yx;

	public static readonly DependencyProperty VdM9qeJWEa;

	public static readonly DependencyProperty IKT9g4p5Ub;

	public static readonly DependencyProperty k7o9avcuwD;

	public static readonly DependencyProperty Dti9KB3BqZ;

	private bool LAk9E7BW3I;

	private static object NNaVMAhyEMub1rEYPe3H;

	public string Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(BwM97fuRTg);
		}
		set
		{
			((DependencyObject)this).SetValue(BwM97fuRTg, (object)value);
		}
	}

	public string ModeValue
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(qFc9OxG1yx);
		}
		set
		{
			((DependencyObject)this).SetValue(qFc9OxG1yx, (object)value);
		}
	}

	public string CurrentMode
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(VdM9qeJWEa);
		}
		set
		{
			((DependencyObject)this).SetValue(VdM9qeJWEa, (object)value);
		}
	}

	public ICommand Command
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(IKT9g4p5Ub);
		}
		set
		{
			((DependencyObject)this).SetValue(IKT9g4p5Ub, (object)value);
		}
	}

	public object CommandParameter
	{
		get
		{
			return ((DependencyObject)this).GetValue(k7o9avcuwD);
		}
		set
		{
			((DependencyObject)this).SetValue(k7o9avcuwD, value);
		}
	}

	public string IconText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(Dti9KB3BqZ);
		}
		set
		{
			((DependencyObject)this).SetValue(Dti9KB3BqZ, (object)value);
		}
	}

	public bool IsActive
	{
		get
		{
			if (!string.IsNullOrEmpty(ModeValue) && !string.IsNullOrEmpty(CurrentMode))
			{
				return string.Equals(ModeValue, CurrentMode, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	public ModeSelectionButton()
	{
		InitializeComponent();
		MouseEnter += d659uo28Ry;
		MouseLeave += JgF91DNPyJ;
	}

	private static void E269SPmjAj(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is ModeSelectionButton modeSelectionButton2)
		{
			modeSelectionButton2.Iyo9WEZYHR();
		}
	}

	private void Iyo9WEZYHR()
	{
		if (MainBorder != null)
		{
			if (IsActive)
			{
				MainBorder.Background = (TryFindResource("ModeActiveBrush") as Brush) ?? new SolidColorBrush(Color.FromRgb(38, 59, 64));
				MainBorder.BorderBrush = (TryFindResource("ModeActiveBorderBrush") as Brush) ?? new SolidColorBrush(Color.FromRgb(20, 125, 135));
				ButtonText.FontWeight = FontWeights.Bold;
				ButtonText.Foreground = (TryFindResource("PrimaryDarkBrush") as Brush) ?? new SolidColorBrush(Color.FromRgb(13, 98, 106));
				((UIElement)ActiveIndicator).Visibility = Visibility.Visible;
			}
			else
			{
				MainBorder.Background = (TryFindResource("PanelBgBrush") as Brush) ?? new SolidColorBrush(Colors.White);
				MainBorder.BorderBrush = (TryFindResource("BorderBrush") as Brush) ?? new SolidColorBrush(Color.FromRgb(224, 224, 224));
				ButtonText.FontWeight = FontWeights.Normal;
				ButtonText.Foreground = (TryFindResource("TextPrimaryBrush") as Brush) ?? new SolidColorBrush(Color.FromRgb(33, 33, 33));
				((UIElement)ActiveIndicator).Visibility = Visibility.Collapsed;
			}
		}
	}

	private void yXT98Sbh00(object sender, MouseButtonEventArgs e)
	{
		Focus();
		ExecuteCommand();
		e.Handled = true;
	}

	private void ln095d981J(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6 || (int)e.Key == 18)
		{
			ExecuteCommand();
			e.Handled = true;
		}
	}

	private void ExecuteCommand()
	{
		object parameter = CommandParameter ?? ModeValue;
		if (Command != null && Command.CanExecute(parameter))
		{
			Command.Execute(parameter);
		}
	}

	private void d659uo28Ry(object sender, MouseEventArgs e)
	{
		if (!IsActive)
		{
			MainBorder.Background = (TryFindResource("HoverBgBrush") as Brush) ?? new SolidColorBrush(Color.FromRgb(224, 247, 250));
			MainBorder.BorderBrush = (TryFindResource("PrimaryBrush") as Brush) ?? new SolidColorBrush(Color.FromRgb(20, 125, 135));
		}
	}

	private void JgF91DNPyJ(object sender, MouseEventArgs e)
	{
		Iyo9WEZYHR();
	}

	static ModeSelectionButton()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		BwM97fuRTg = DependencyProperty.Register("Text", typeof(string), typeof(ModeSelectionButton), new PropertyMetadata((object)"Mode"));
		qFc9OxG1yx = DependencyProperty.Register("ModeValue", typeof(string), typeof(ModeSelectionButton), new PropertyMetadata((object)null, (PropertyChangedCallback)E269SPmjAj));
		VdM9qeJWEa = DependencyProperty.Register("CurrentMode", typeof(string), typeof(ModeSelectionButton), new PropertyMetadata((object)null, (PropertyChangedCallback)E269SPmjAj));
		IKT9g4p5Ub = DependencyProperty.Register("Command", typeof(ICommand), typeof(ModeSelectionButton), new PropertyMetadata((PropertyChangedCallback)null));
		k7o9avcuwD = DependencyProperty.Register("CommandParameter", typeof(object), typeof(ModeSelectionButton), new PropertyMetadata((PropertyChangedCallback)null));
		Dti9KB3BqZ = DependencyProperty.Register("IconText", typeof(string), typeof(ModeSelectionButton), new PropertyMetadata((PropertyChangedCallback)null));
	}

	internal static bool Yb5IFghy47q33LC3HKRc()
	{
		return NNaVMAhyEMub1rEYPe3H == null;
	}
}

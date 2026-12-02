using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace HtStructural.Addin.UI.Controls;

public partial class HeaderPanel : UserControl, IComponentConnector
{
	public static readonly DependencyProperty Yiu9CBRLJt;

	public static readonly DependencyProperty SMD9i7iTNv;

	public static readonly DependencyProperty ebC9eEREd2;

	public static readonly DependencyProperty Xic9lqNsbx;

	private bool rqx9MSS3q1;

	internal static object O0TYGehyS8uHuZsuRxZj;

	public string Title
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(Yiu9CBRLJt);
		}
		set
		{
			((DependencyObject)this).SetValue(Yiu9CBRLJt, (object)value);
		}
	}

	public string Subtitle
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(SMD9i7iTNv);
		}
		set
		{
			((DependencyObject)this).SetValue(SMD9i7iTNv, (object)value);
		}
	}

	public string IconText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ebC9eEREd2);
		}
		set
		{
			((DependencyObject)this).SetValue(ebC9eEREd2, (object)value);
		}
	}

	public object HeaderContent
	{
		get
		{
			return ((DependencyObject)this).GetValue(Xic9lqNsbx);
		}
		set
		{
			((DependencyObject)this).SetValue(Xic9lqNsbx, value);
		}
	}

	public HeaderPanel()
	{
		try
		{
			ResourceDictionary resourceDictionary = UiThemeManager.SYKMJmiw8X();
			if (resourceDictionary != null && !Resources.MergedDictionaries.Contains(resourceDictionary))
			{
				Resources.MergedDictionaries.Insert(0, resourceDictionary);
			}
			InitializeComponent();
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("HeaderPanel khong the nap giao dien. Chi tiet: " + trc9U12WtA(ex), ex);
		}
	}

	private static string trc9U12WtA(Exception exception_0)
	{
		List<string> list = new List<string>();
		for (Exception ex = exception_0; ex != null; ex = ex.InnerException)
		{
			list.Add(ex.GetType().Name + ": " + ex.Message);
		}
		return string.Join(" --> ", list);
	}

	private static void Oim9LKQ7iK(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is HeaderPanel { SubtitleBlock: not null, SubtitleBlock: var subtitleBlock })
		{
			((UIElement)subtitleBlock).Visibility = (string.IsNullOrEmpty(e.NewValue as string) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	static HeaderPanel()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		Yiu9CBRLJt = DependencyProperty.Register("Title", typeof(string), typeof(HeaderPanel), new PropertyMetadata((object)"Window Title"));
		SMD9i7iTNv = DependencyProperty.Register("Subtitle", typeof(string), typeof(HeaderPanel), new PropertyMetadata((object)null, (PropertyChangedCallback)Oim9LKQ7iK));
		ebC9eEREd2 = DependencyProperty.Register("IconText", typeof(string), typeof(HeaderPanel), new PropertyMetadata((PropertyChangedCallback)null));
		Xic9lqNsbx = DependencyProperty.Register("HeaderContent", typeof(object), typeof(HeaderPanel), new PropertyMetadata((PropertyChangedCallback)null));
	}

	internal static bool Rb3E63hyW9H3MF2i2CYf()
	{
		return O0TYGehyS8uHuZsuRxZj == null;
	}
}

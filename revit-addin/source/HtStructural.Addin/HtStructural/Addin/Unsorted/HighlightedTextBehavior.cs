using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace HtStructural.Addin.Unsorted;

public static class HighlightedTextBehavior
{
	public static readonly DependencyProperty HighlightedTextProperty;

	private static object bBYQqV6P5PC90xnw2WDV;

	public static string GetHighlightedText(DependencyObject obj)
	{
		return (string)obj.GetValue(HighlightedTextProperty);
	}

	public static void SetHighlightedText(DependencyObject obj, object value)
	{
		obj.SetValue(HighlightedTextProperty, value);
	}

	private static void amgmn57Y7o3(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (!(sender is RichTextBox richTextBox))
		{
			return;
		}
		string text = e.NewValue as string;
		richTextBox.Document.Blocks.Clear();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		Regex regex = new Regex("\\[(Yellow|Blue|Green|Orange|Cyan)\\](.*?)\\[/\\1\\]", RegexOptions.Singleline);
		string[] array = text.Split(new string[2] { "\r\n", "\n" }, StringSplitOptions.None);
		foreach (string text2 in array)
		{
			Paragraph paragraph = new Paragraph
			{
				Margin = new Thickness(0.0),
				LineHeight = 16.0
			};
			int num = 0;
			foreach (Match item in regex.Matches(text2))
			{
				if (item.Index > num)
				{
					string text3 = text2.Substring(num, item.Index - num);
					paragraph.Inlines.Add(new Run(text3)
					{
						Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D4D4D4"))
					});
				}
				string value = item.Groups[1].Value;
				string value2 = item.Groups[2].Value;
				string value3 = "#D4D4D4";
				bool flag = false;
				switch (value)
				{
				case "Green":
					value3 = "#6A9955";
					break;
				case "Blue":
					value3 = "#569CD6";
					flag = true;
					break;
				case "Orange":
					value3 = "#CE9178";
					flag = true;
					break;
				case "Yellow":
					value3 = "#DCDCAA";
					break;
				case "Cyan":
					value3 = "#9CDCFE";
					break;
				}
				paragraph.Inlines.Add(new Run(value2)
				{
					Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(value3)),
					FontWeight = (flag ? FontWeights.Bold : FontWeights.Normal)
				});
				num = item.Index + item.Length;
			}
			if (num < text2.Length)
			{
				string text4 = text2.Substring(num);
				paragraph.Inlines.Add(new Run(text4)
				{
					Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D4D4D4"))
				});
			}
			if (paragraph.Inlines.Count == 0)
			{
				paragraph.Inlines.Add(new Run(""));
			}
			richTextBox.Document.Blocks.Add(paragraph);
		}
	}

	static HighlightedTextBehavior()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		HighlightedTextProperty = DependencyProperty.RegisterAttached("HighlightedText", typeof(string), typeof(HighlightedTextBehavior), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)amgmn57Y7o3));
	}

	internal static bool OGwLaI6PugC4suXxUeMJ()
	{
		return bBYQqV6P5PC90xnw2WDV == null;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Setup.About;

public static class LanguageManager
{
	private static readonly string[] xw6NPahJnK;

	private static readonly string GOJNRuZAkq;

	private static readonly string xe6NJDi0Cc;

	private static string vfjNDHAiJT;

	[CompilerGenerated]
	private static Action DjeNbvFaRn;

	private static object wTQI0IhSucapKcAicMZG;

	public static string CurrentLanguage => vfjNDHAiJT;

	public static event Action LanguageChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = DjeNbvFaRn;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref DjeNbvFaRn, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = DjeNbvFaRn;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref DjeNbvFaRn, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static IReadOnlyList<string> F6dN9P7cQ7()
	{
		return xw6NPahJnK;
	}

	public static string WBgNxb2AXa(string string_4)
	{
		return string_4 switch
		{
			"vi" => Strings.Localization_Language_Vietnamese, 
			"en" => Strings.Localization_Language_English, 
			"es" => Strings.Localization_Language_Spanish, 
			"th" => Strings.Localization_Language_Thai, 
			_ => string_4, 
		};
	}

	public static string YXUNm7ITOF()
	{
		if (!string.Equals(vfjNDHAiJT, "vi", StringComparison.OrdinalIgnoreCase))
		{
			return "vi";
		}
		return "en";
	}

	public static string sXQNjCaj66()
	{
		return vfjNDHAiJT.ToUpperInvariant();
	}

	public static void Initialize()
	{
		try
		{
			vfjNDHAiJT = kiDN3VkdQT();
			CultureInfo currentUICulture = new CultureInfo(vfjNDHAiJT);
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
		}
		catch (Exception)
		{
			vfjNDHAiJT = "vi";
			Thread.CurrentThread.CurrentUICulture = new CultureInfo("vi");
		}
	}

	public static bool bSXNNLTpPV(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			return false;
		}
		string_4 = J39NTZ6qna(string_4);
		if (string_4 == null)
		{
			return false;
		}
		if (!string.Equals(vfjNDHAiJT, string_4, StringComparison.OrdinalIgnoreCase))
		{
			vfjNDHAiJT = string_4;
			CultureInfo currentUICulture = new CultureInfo(string_4);
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
			uYVNZZnpkN(string_4);
			DjeNbvFaRn?.Invoke();
			return true;
		}
		return false;
	}

	public static bool x2VNcRkV74(string string_4)
	{
		return bSXNNLTpPV(string_4);
	}

	private static string J39NTZ6qna(string string_4)
	{
		string[] array = xw6NPahJnK;
		int num = 0;
		string text;
		while (true)
		{
			if (num >= array.Length)
			{
				return null;
			}
			text = array[num];
			if (string.Equals(text, string_4, StringComparison.OrdinalIgnoreCase))
			{
				break;
			}
			num++;
		}
		return text;
	}

	private static string kiDN3VkdQT()
	{
		try
		{
			if (File.Exists(xe6NJDi0Cc))
			{
				string text = File.ReadAllText(xe6NJDi0Cc, Encoding.UTF8).Trim();
				if (!string.IsNullOrEmpty(text))
				{
					string[] array = xw6NPahJnK;
					foreach (string text2 in array)
					{
						if (string.Equals(text2, text, StringComparison.OrdinalIgnoreCase))
						{
							return text2;
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return "vi";
	}

	private static void uYVNZZnpkN(string string_4)
	{
		try
		{
			if (!Directory.Exists(GOJNRuZAkq))
			{
				Directory.CreateDirectory(GOJNRuZAkq);
			}
			File.WriteAllText(xe6NJDi0Cc, string_4, Encoding.UTF8);
		}
		catch (Exception)
		{
		}
	}

	static LanguageManager()
	{
		xw6NPahJnK = new string[4] { "vi", "en", "es", "th" };
		GOJNRuZAkq = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		xe6NJDi0Cc = Path.Combine(GOJNRuZAkq, "language.txt");
		vfjNDHAiJT = "vi";
	}

	internal static bool qmuGOKhS1G2tQN2jTnF7()
	{
		return wTQI0IhSucapKcAicMZG == null;
	}
}

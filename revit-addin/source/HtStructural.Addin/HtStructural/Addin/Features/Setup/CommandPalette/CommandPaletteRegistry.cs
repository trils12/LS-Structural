using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.CommandPalette;

public class CommandPaletteRegistry
{
	public class xSt9nAPv1KnT9SK5NphD
	{
		[CompilerGenerated]
		private bool oY7Pv7elDW8 = true;

		[CompilerGenerated]
		private bool TnkPvO8798r;

		internal static object ofq1oj0RWquJE1ev1lKg;

		public bool IsEnabled
		{
			[CompilerGenerated]
			get
			{
				return oY7Pv7elDW8;
			}
			[CompilerGenerated]
			set
			{
				oY7Pv7elDW8 = value;
			}
		}

		public bool IsPriority
		{
			[CompilerGenerated]
			get
			{
				return TnkPvO8798r;
			}
			[CompilerGenerated]
			set
			{
				TnkPvO8798r = value;
			}
		}

		internal static bool LsKklZ0R8pT5aQuikxof()
		{
			return ofq1oj0RWquJE1ev1lKg == null;
		}
	}

	private static readonly string ConfigPath;

	internal static object lH8mAZwuUrADiHr5d7FH;

	public static List<CommandPaletteItem> jwRLym2Pqkg()
	{
		List<CommandPaletteItem> list = new List<CommandPaletteItem>();
		foreach (RibbonCommandRegistry.t33WEHTtKVNZ7himCKQE item in RibbonCommandRegistry.qPKn3AugS0Z())
		{
			SNbLyjoBPkt(item.Items, item.Name, list);
		}
		I52Ly3nd0TP(list);
		return list;
	}

	private static void SNbLyjoBPkt(IReadOnlyList<RibbonCommandRegistry.JracvWTtfhx8snxZ0xbx> ireadOnlyList_0, string string_0, List<CommandPaletteItem> list_0)
	{
		foreach (RibbonCommandRegistry.JracvWTtfhx8snxZ0xbx item in ireadOnlyList_0)
		{
			if (!(item is RibbonCommandRegistry.btJFdCTtIdl5XmTgYDlJ pb))
			{
				if (!(item is RibbonCommandRegistry.pw1JXETt1QC5wvrCaPOW pw1JXETt1QC5wvrCaPOW))
				{
					if (item is RibbonCommandRegistry.kdw8KmTtgnkcO5rTW8HG kdw8KmTtgnkcO5rTW8HG)
					{
						SNbLyjoBPkt(kdw8KmTtgnkcO5rTW8HG.Items, string_0, list_0);
					}
				}
				else
				{
					SNbLyjoBPkt(pw1JXETt1QC5wvrCaPOW.Buttons, string_0, list_0);
				}
			}
			else
			{
				list_0.Add(CreateCommand(pb, string_0));
			}
		}
	}

	private static CommandPaletteItem CreateCommand(RibbonCommandRegistry.btJFdCTtIdl5XmTgYDlJ pb, string panelName)
	{
		RibbonCommandAttribute customAttribute = pb.CommandType.GetCustomAttribute<RibbonCommandAttribute>();
		object obj;
		if (customAttribute != null)
		{
			obj = customAttribute.Name;
			if (obj != null)
			{
				goto IL_001f;
			}
		}
		else
		{
			obj = null;
		}
		obj = pb.IconBaseName;
		goto IL_001f;
		IL_0062:
		object obj2;
		string description = (string)obj2;
		string iconBaseName = pb.IconBaseName;
		string groupColor = Ja7LycFjG7w(panelName);
		(string, string) tuple = OxpLyNlrNgr(iconBaseName);
		string text;
		string displayName;
		return new CommandPaletteItem
		{
			CommandName = text,
			CommandType = pb.CommandType,
			DisplayName = displayName,
			Description = description,
			Group = panelName,
			GroupColor = groupColor,
			IconImagePath = tuple.Item1,
			IconData = tuple.Item2,
			IsEnabled = true
		};
		IL_0029:
		object obj3;
		displayName = (string)obj3;
		obj2 = pb.OverrideTooltip;
		if (obj2 == null)
		{
			if (customAttribute == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = customAttribute.Tooltip;
				if (obj2 != null)
				{
					goto IL_0062;
				}
			}
			obj2 = string.Empty;
		}
		goto IL_0062;
		IL_001f:
		text = (string)obj;
		obj3 = pb.OverrideText;
		if (obj3 == null)
		{
			if (customAttribute != null)
			{
				obj3 = customAttribute.Text;
				if (obj3 != null)
				{
					goto IL_0029;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = text;
		}
		goto IL_0029;
	}

	private static (string, string) OxpLyNlrNgr(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string item = null;
			string item2 = null;
			try
			{
				string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
				string text = Path.Combine(directoryName, "Resources", "Images", "Icons", string_0 + "_32.png");
				item = (File.Exists(text) ? text : ("pack://application:,,,/LSTool;component/Resources/Images/Icons/" + string_0 + "_32.png"));
				string text2 = Path.Combine(directoryName, "Resources", "Images", "Icons", "svg", string_0 + ".svg");
				if (!File.Exists(text2))
				{
					text2 = Path.Combine(directoryName, "Resources", "Images", "Icons", string_0 + ".svg");
				}
				if (File.Exists(text2))
				{
					XElement xElement = XDocument.Load(text2).Descendants().FirstOrDefault((XElement e) => e.Name.LocalName == "path");
					if (xElement != null)
					{
						XAttribute xAttribute = xElement.Attribute("d");
						if (xAttribute != null)
						{
							item2 = xAttribute.Value;
						}
					}
				}
			}
			catch
			{
			}
			return (item, item2);
		}
		return (null, null);
	}

	private static string Ja7LycFjG7w(string string_0)
	{
		return string_0 switch
		{
			"HT General" => "#89B4FA", 
			"HT Modeling" => "#A6E3A1", 
			"HT Rebar" => "#F38BA8", 
			"HT Estimation" => "#CBA6F7", 
			"HT Design" => "#F9E2AF", 
			_ => "#94E2D5", 
		};
	}

	public static void BDeLyTSIaBv(IEnumerable<CommandPaletteItem> ienumerable_0)
	{
		try
		{
			Dictionary<string, xSt9nAPv1KnT9SK5NphD> value = ienumerable_0.ToDictionary((CommandPaletteItem c) => c.CommandName, (CommandPaletteItem c) => new xSt9nAPv1KnT9SK5NphD
			{
				IsEnabled = c.IsEnabled,
				IsPriority = c.IsPriority
			});
			string directoryName = Path.GetDirectoryName(ConfigPath);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(value, Formatting.Indented);
			File.WriteAllText(ConfigPath, contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	private static void I52Ly3nd0TP(List<CommandPaletteItem> list_0)
	{
		if (!File.Exists(ConfigPath))
		{
			return;
		}
		try
		{
			JObject jObject = JObject.Parse(File.ReadAllText(ConfigPath, Encoding.UTF8));
			foreach (CommandPaletteItem item in list_0)
			{
				if (!jObject.TryGetValue(item.CommandName, out JToken value))
				{
					continue;
				}
				if (value.Type != JTokenType.Boolean)
				{
					if (value.Type == JTokenType.Object)
					{
						xSt9nAPv1KnT9SK5NphD xSt9nAPv1KnT9SK5NphD2 = value.ToObject<xSt9nAPv1KnT9SK5NphD>();
						if (xSt9nAPv1KnT9SK5NphD2 != null)
						{
							item.IsEnabled = xSt9nAPv1KnT9SK5NphD2.IsEnabled;
							item.IsPriority = xSt9nAPv1KnT9SK5NphD2.IsPriority;
						}
					}
				}
				else
				{
					item.IsEnabled = (bool)value;
					item.IsPriority = false;
				}
			}
		}
		catch
		{
		}
	}

	static CommandPaletteRegistry()
	{
		ConfigPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT Structural", "CommandPaletteConfig.json");
	}

	internal static bool rOhfWZwuLbaGkess9Mh5()
	{
		return lH8mAZwuUrADiHr5d7FH == null;
	}
}

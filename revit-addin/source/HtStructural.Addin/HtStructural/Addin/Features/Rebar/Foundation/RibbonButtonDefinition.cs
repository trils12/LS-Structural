using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace HtStructural.Addin.Features.Rebar.Foundation;

public sealed class RibbonButtonDefinition
{
	[CompilerGenerated]
	private string X53n3baiswg = string.Empty;

	[CompilerGenerated]
	private string? gh2n3vZZk3b;

	[CompilerGenerated]
	private string? xyVn3BHDk7K;

	[CompilerGenerated]
	private string cirn3GRSZXK = string.Empty;

	[CompilerGenerated]
	private string? ue8n3hp4EXk;

	[CompilerGenerated]
	private string? sHWn3wtdsub;

	[CompilerGenerated]
	private string? yc0n3Qg2u1y;

	[CompilerGenerated]
	private string? yNMn36rWCI1;

	internal static object? LylmrchEm1sPT9EKhVq5;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return X53n3baiswg;
		}
		[CompilerGenerated]
		set
		{
			X53n3baiswg = value;
		}
	}

	public string? Text
	{
		[CompilerGenerated]
		get
		{
			return gh2n3vZZk3b;
		}
		[CompilerGenerated]
		set
		{
			gh2n3vZZk3b = value;
		}
	}

	public string? Tooltip
	{
		[CompilerGenerated]
		get
		{
			return xyVn3BHDk7K;
		}
		[CompilerGenerated]
		set
		{
			xyVn3BHDk7K = value;
		}
	}

	public string CommandClass
	{
		[CompilerGenerated]
		get
		{
			return cirn3GRSZXK;
		}
		[CompilerGenerated]
		set
		{
			cirn3GRSZXK = value;
		}
	}

	public string? AssemblyPath
	{
		[CompilerGenerated]
		get
		{
			return ue8n3hp4EXk;
		}
		[CompilerGenerated]
		set
		{
			ue8n3hp4EXk = value;
		}
	}

	public string? AvailabilityClass
	{
		[CompilerGenerated]
		get
		{
			return sHWn3wtdsub;
		}
		[CompilerGenerated]
		set
		{
			sHWn3wtdsub = value;
		}
	}

	public string? LargeImagePath
	{
		[CompilerGenerated]
		get
		{
			return yc0n3Qg2u1y;
		}
		[CompilerGenerated]
		set
		{
			yc0n3Qg2u1y = value;
		}
	}

	public string? ImagePath
	{
		[CompilerGenerated]
		get
		{
			return yNMn36rWCI1;
		}
		[CompilerGenerated]
		set
		{
			yNMn36rWCI1 = value;
		}
	}

	public static RibbonButtonDefinition Load(string buttonDir)
	{
		RibbonButtonDefinition ribbonButtonDefinition2 = new RibbonButtonDefinition
		{
			Name = Path.GetFileNameWithoutExtension(buttonDir)
		};
		try
		{
			string path = Path.Combine(buttonDir, "command.json");
			Dictionary<string, JsonElement> XK6Tt2WGU1m;
			if (File.Exists(path))
			{
				string text = File.ReadAllText(path, Encoding.UTF8);
				if (!string.IsNullOrEmpty(text) && text[0] == '\ufeff')
				{
					text = text.Substring(1);
				}
				XK6Tt2WGU1m = JsonSerializerHelper.CwHnY9x7SMF(text);
				ribbonButtonDefinition2.Text = BQfn3JX1FuS("text");
				ribbonButtonDefinition2.Tooltip = BQfn3JX1FuS("tooltip");
				string text2 = BQfn3JX1FuS("commandClass");
				ribbonButtonDefinition2.CommandClass = (string.IsNullOrWhiteSpace(text2) ? ribbonButtonDefinition2.Name : text2);
				string text3 = BQfn3JX1FuS("assembly");
				ribbonButtonDefinition2.AssemblyPath = ((!string.IsNullOrWhiteSpace(text3)) ? text3 : null);
				string text4 = BQfn3JX1FuS("availabilityClass");
				ribbonButtonDefinition2.AvailabilityClass = ((!string.IsNullOrWhiteSpace(text4)) ? text4 : null);
				string text5 = EUvn3DS2jyw(BQfn3JX1FuS("largeImage"));
				string text6 = EUvn3DS2jyw(BQfn3JX1FuS("image"));
				ribbonButtonDefinition2.LargeImagePath = (string.IsNullOrWhiteSpace(text5) ? null : text5);
				ribbonButtonDefinition2.ImagePath = ((!string.IsNullOrWhiteSpace(text6)) ? text6 : null);
			}
			string BQfn3JX1FuS(object object_1)
			{
				if (!XK6Tt2WGU1m.TryGetValue((string)object_1, out var value))
				{
					return string.Empty;
				}
				return value.ValueKind switch
				{
					JsonValueKind.False => bool.FalseString, 
					JsonValueKind.True => bool.TrueString, 
					JsonValueKind.Number => value.ToString(), 
					JsonValueKind.String => value.GetString() ?? string.Empty, 
					JsonValueKind.Array => string.Join(",", from e in value.EnumerateArray()
						select e.ToString()), 
					_ => value.ToString(), 
				};
			}
		}
		catch
		{
		}
		if (string.IsNullOrWhiteSpace(ribbonButtonDefinition2.CommandClass))
		{
			ribbonButtonDefinition2.CommandClass = ribbonButtonDefinition2.Name;
		}
		return ribbonButtonDefinition2;
		string EUvn3DS2jyw(string string_8)
		{
			if (!string.IsNullOrWhiteSpace(string_8))
			{
				if (!Path.IsPathRooted(string_8))
				{
					return Path.Combine(buttonDir, string_8);
				}
				return string_8;
			}
			return string.Empty;
		}
	}

	internal static bool jjej6HhEjZG71INhUU4S()
	{
		return LylmrchEm1sPT9EKhVq5 == null;
	}
}

using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools.BeamAutomation;

public class BeamAutomationViewModel
{
	[CompilerGenerated]
	private BeamAutomationConfig qnPCiiisMyg = new BeamAutomationConfig();

	private static object ArVdIvwaWSYeFTtK7q45;

	public BeamAutomationConfig Config
	{
		[CompilerGenerated]
		get
		{
			return qnPCiiisMyg;
		}
		[CompilerGenerated]
		set
		{
			qnPCiiisMyg = value;
		}
	}

	public double Cover
	{
		get
		{
			return Config.Cover;
		}
		set
		{
			Config.Cover = value;
		}
	}

	public double DMain
	{
		get
		{
			return Config.DMain;
		}
		set
		{
			Config.DMain = value;
			Config.BarTypeNameMain = $"D{value}";
		}
	}

	public double DSupp
	{
		get
		{
			return Config.DSupp;
		}
		set
		{
			Config.DSupp = value;
			Config.BarTypeNameSupp = $"D{value}";
		}
	}

	public double DStirrup
	{
		get
		{
			return Config.DStirrup;
		}
		set
		{
			Config.DStirrup = value;
			Config.BarTypeNameStirrup = $"D{value}";
		}
	}

	public double StirrupSpacingSecondary
	{
		get
		{
			return Config.StirrupSpacingSecondary;
		}
		set
		{
			Config.StirrupSpacingSecondary = value;
		}
	}

	public double StirrupSpacingSupport
	{
		get
		{
			return Config.StirrupSpacingSupport;
		}
		set
		{
			Config.StirrupSpacingSupport = value;
		}
	}

	public double StirrupSpacingSpan
	{
		get
		{
			return Config.StirrupSpacingSpan;
		}
		set
		{
			Config.StirrupSpacingSpan = value;
		}
	}

	public int NumTopMain
	{
		get
		{
			return Config.NumTopMain;
		}
		set
		{
			Config.NumTopMain = value;
		}
	}

	public int NumBotMain
	{
		get
		{
			return Config.NumBotMain;
		}
		set
		{
			Config.NumBotMain = value;
		}
	}

	public int NumTopExtra
	{
		get
		{
			return Config.NumTopExtra;
		}
		set
		{
			Config.NumTopExtra = value;
		}
	}

	public int NumBotExtra
	{
		get
		{
			return Config.NumBotExtra;
		}
		set
		{
			Config.NumBotExtra = value;
		}
	}

	public double AncMainTop
	{
		get
		{
			return Config.AncMainTop;
		}
		set
		{
			Config.AncMainTop = value;
		}
	}

	public double AncMainBot
	{
		get
		{
			return Config.AncMainBot;
		}
		set
		{
			Config.AncMainBot = value;
		}
	}

	public void WxUCiCZj0vN(string string_0)
	{
		string contents = JsonConvert.SerializeObject(Config, Formatting.Indented);
		int num = 5;
		while (num > 0)
		{
			try
			{
				File.WriteAllText(string_0, contents, Encoding.UTF8);
				break;
			}
			catch (IOException)
			{
				num--;
				if (num == 0)
				{
					throw;
				}
				Thread.Sleep(200);
			}
		}
	}

	internal static bool UhNBV9wa8yot011U1mgb()
	{
		return ArVdIvwaWSYeFTtK7q45 == null;
	}
}

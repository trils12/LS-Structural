using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools.SlabAutomation;

public class SlabAutomationViewModel
{
	[CompilerGenerated]
	private SlabAutomationConfig zJ4CCNEwn2l = new SlabAutomationConfig();

	internal static object yO3DnPwahBH8YVTNLKvU;

	public SlabAutomationConfig Config
	{
		[CompilerGenerated]
		get
		{
			return zJ4CCNEwn2l;
		}
		[CompilerGenerated]
		set
		{
			zJ4CCNEwn2l = value;
		}
	}

	public bool DrawBottom
	{
		get
		{
			return Config.DrawBottom;
		}
		set
		{
			Config.DrawBottom = value;
		}
	}

	public bool DrawTop
	{
		get
		{
			return Config.DrawTop;
		}
		set
		{
			Config.DrawTop = value;
		}
	}

	public bool DrawHat
	{
		get
		{
			return Config.DrawHat;
		}
		set
		{
			Config.DrawHat = value;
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

	public double BarDiaBot
	{
		get
		{
			return Config.BarDiaBot;
		}
		set
		{
			Config.BarDiaBot = value;
		}
	}

	public double SpacingBot
	{
		get
		{
			return Config.SpacingBot;
		}
		set
		{
			Config.SpacingBot = value;
		}
	}

	public double BotHook
	{
		get
		{
			return Config.BotHook;
		}
		set
		{
			Config.BotHook = value;
		}
	}

	public int BotHookType
	{
		get
		{
			return Config.BotHookType;
		}
		set
		{
			Config.BotHookType = value;
		}
	}

	public double BarDiaTop
	{
		get
		{
			return Config.BarDiaTop;
		}
		set
		{
			Config.BarDiaTop = value;
		}
	}

	public double SpacingTop
	{
		get
		{
			return Config.SpacingTop;
		}
		set
		{
			Config.SpacingTop = value;
		}
	}

	public double TopHook
	{
		get
		{
			return Config.TopHook;
		}
		set
		{
			Config.TopHook = value;
		}
	}

	public double BarDiaHat
	{
		get
		{
			return Config.BarDiaHat;
		}
		set
		{
			Config.BarDiaHat = value;
		}
	}

	public double SpacingHat
	{
		get
		{
			return Config.SpacingHat;
		}
		set
		{
			Config.SpacingHat = value;
		}
	}

	public double BarDiaDist
	{
		get
		{
			return Config.BarDiaDist;
		}
		set
		{
			Config.BarDiaDist = value;
		}
	}

	public double SpacingDist
	{
		get
		{
			return Config.SpacingDist;
		}
		set
		{
			Config.SpacingDist = value;
		}
	}

	public double SlabHook
	{
		get
		{
			return Config.SlabHook;
		}
		set
		{
			Config.SlabHook = value;
		}
	}

	public double BeamHook
	{
		get
		{
			return Config.BeamHook;
		}
		set
		{
			Config.BeamHook = value;
		}
	}

	public double EdgeAnchorage
	{
		get
		{
			return Config.EdgeAnchorage;
		}
		set
		{
			Config.EdgeAnchorage = value;
		}
	}

	public void syvCCjPUOPc(string string_0)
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

	internal static bool cghJ20wawCOIb6j2Dqeg()
	{
		return yO3DnPwahBH8YVTNLKvU == null;
	}
}

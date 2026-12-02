using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public class PolylineBeamNode : PolylineBeamObservableBase
{
	[CompilerGenerated]
	private Action nJEeJ7UmGxe;

	private int XsheJOL7gEj;

	private string ykoeJqrp2ky = "A";

	private PolylineBeamSupportKind d4meJgfqTKq;

	private double xLMeJaa11r4 = 250.0;

	private double MLAeJKHp5Bd = 650.0;

	private double DQqeJENy3HO;

	private KinkNodeRule D3jeJ4pwyoe;

	private KinkNodeRule woMeJoyerqU;

	private int PSLeJkBe7UA = 2;

	private int aJBeJADWs5U = 18;

	private double o8geJFpJumC = 0.25;

	private static object MjxDH7QmkObiUhlXxD6i;

	public int NodeIndex
	{
		get
		{
			return XsheJOL7gEj;
		}
		set
		{
			if (XsheJOL7gEj != value)
			{
				XsheJOL7gEj = value;
				M7CeJsXiY0d("NodeIndex");
			}
		}
	}

	public string NodeName
	{
		get
		{
			return ykoeJqrp2ky;
		}
		set
		{
			string text = (string.IsNullOrWhiteSpace(value) ? $"N{XsheJOL7gEj + 1}" : value.Trim());
			if (ykoeJqrp2ky != text)
			{
				ykoeJqrp2ky = text;
				M7CeJsXiY0d("NodeName");
				nJEeJ7UmGxe?.Invoke();
			}
		}
	}

	public PolylineBeamSupportKind SupportKind
	{
		get
		{
			return d4meJgfqTKq;
		}
		set
		{
			if (d4meJgfqTKq == value)
			{
				return;
			}
			d4meJgfqTKq = value;
			if (d4meJgfqTKq != PolylineBeamSupportKind.FreeKnee)
			{
				if (!(xLMeJaa11r4 > 10.0))
				{
					xLMeJaa11r4 = (IsBeamSupport ? 220.0 : 250.0);
					M7CeJsXiY0d("SupportWidthMm");
				}
				if (HasUpperSupport)
				{
					if (!(DQqeJENy3HO >= 150.0))
					{
						DQqeJENy3HO = ((d4meJgfqTKq != PolylineBeamSupportKind.BeamAbove) ? 650.0 : 350.0);
						M7CeJsXiY0d("SupportHeightAboveMm");
					}
				}
				else if (DQqeJENy3HO > 0.0)
				{
					DQqeJENy3HO = 0.0;
					M7CeJsXiY0d("SupportHeightAboveMm");
				}
			}
			else
			{
				xLMeJaa11r4 = 0.0;
				DQqeJENy3HO = 0.0;
				M7CeJsXiY0d("SupportWidthMm");
				M7CeJsXiY0d("SupportHeightAboveMm");
			}
			M7CeJsXiY0d("SupportKind");
			M7CeJsXiY0d("HasSupport");
			M7CeJsXiY0d("HasLowerSupport");
			M7CeJsXiY0d("HasUpperSupport");
			M7CeJsXiY0d("IsBeamSupport");
			M7CeJsXiY0d("EffectiveSupportWidthMm");
			nJEeJ7UmGxe?.Invoke();
		}
	}

	public bool HasSupport => d4meJgfqTKq != PolylineBeamSupportKind.FreeKnee;

	public bool HasLowerSupport
	{
		get
		{
			if (d4meJgfqTKq == PolylineBeamSupportKind.Column || d4meJgfqTKq == PolylineBeamSupportKind.ColumnThrough || d4meJgfqTKq == PolylineBeamSupportKind.Beam || d4meJgfqTKq == PolylineBeamSupportKind.Wall)
			{
				return true;
			}
			return d4meJgfqTKq == PolylineBeamSupportKind.WallThrough;
		}
	}

	public bool HasUpperSupport
	{
		get
		{
			if (d4meJgfqTKq == PolylineBeamSupportKind.ColumnThrough || d4meJgfqTKq == PolylineBeamSupportKind.ColumnAbove || d4meJgfqTKq == PolylineBeamSupportKind.BeamAbove)
			{
				return true;
			}
			return d4meJgfqTKq == PolylineBeamSupportKind.WallThrough;
		}
	}

	public bool IsBeamSupport
	{
		get
		{
			if (d4meJgfqTKq == PolylineBeamSupportKind.Beam)
			{
				return true;
			}
			return d4meJgfqTKq == PolylineBeamSupportKind.BeamAbove;
		}
	}

	public double EffectiveSupportWidthMm
	{
		get
		{
			if (!HasSupport)
			{
				return 0.0;
			}
			if (xLMeJaa11r4 > 10.0)
			{
				return xLMeJaa11r4;
			}
			if (IsBeamSupport)
			{
				return 220.0;
			}
			return 250.0;
		}
	}

	public double SupportWidthMm
	{
		get
		{
			return xLMeJaa11r4;
		}
		set
		{
			double num = Math.Max(0.0, Math.Round(value));
			if (!(Math.Abs(xLMeJaa11r4 - num) <= 0.01))
			{
				xLMeJaa11r4 = num;
				M7CeJsXiY0d("SupportWidthMm");
				M7CeJsXiY0d("EffectiveSupportWidthMm");
				nJEeJ7UmGxe?.Invoke();
			}
		}
	}

	public double SupportHeightBelowMm
	{
		get
		{
			return MLAeJKHp5Bd;
		}
		set
		{
			double num = Math.Max(200.0, Math.Round(value));
			if (!(Math.Abs(MLAeJKHp5Bd - num) <= 0.01))
			{
				MLAeJKHp5Bd = num;
				M7CeJsXiY0d("SupportHeightBelowMm");
				nJEeJ7UmGxe?.Invoke();
			}
		}
	}

	public double SupportHeightAboveMm
	{
		get
		{
			return DQqeJENy3HO;
		}
		set
		{
			double num = Math.Max(0.0, Math.Round(value));
			if (!(Math.Abs(DQqeJENy3HO - num) <= 0.01))
			{
				DQqeJENy3HO = num;
				M7CeJsXiY0d("SupportHeightAboveMm");
				nJEeJ7UmGxe?.Invoke();
			}
		}
	}

	public KinkNodeRule TopNodeRule
	{
		get
		{
			return D3jeJ4pwyoe;
		}
		set
		{
			if (D3jeJ4pwyoe != value)
			{
				D3jeJ4pwyoe = value;
				M7CeJsXiY0d("TopNodeRule");
				nJEeJ7UmGxe?.Invoke();
			}
		}
	}

	public KinkNodeRule BottomNodeRule
	{
		get
		{
			return woMeJoyerqU;
		}
		set
		{
			if (woMeJoyerqU != value)
			{
				woMeJoyerqU = value;
				M7CeJsXiY0d("BottomNodeRule");
				nJEeJ7UmGxe?.Invoke();
			}
		}
	}

	public int TopAddCount
	{
		get
		{
			return PSLeJkBe7UA;
		}
		set
		{
			int num = Math.Max(0, Math.Min(10, value));
			if (PSLeJkBe7UA != num)
			{
				PSLeJkBe7UA = num;
				M7CeJsXiY0d("TopAddCount");
				nJEeJ7UmGxe?.Invoke();
			}
		}
	}

	public int TopAddDiameter
	{
		get
		{
			return aJBeJADWs5U;
		}
		set
		{
			int num = Math.Max(10, value);
			if (aJBeJADWs5U != num)
			{
				aJBeJADWs5U = num;
				M7CeJsXiY0d("TopAddDiameter");
				nJEeJ7UmGxe?.Invoke();
			}
		}
	}

	public double TopAddReachRatio
	{
		get
		{
			return o8geJFpJumC;
		}
		set
		{
			double num = Math.Max(0.1, Math.Min(0.45, Math.Round(value, 2)));
			if (!(Math.Abs(o8geJFpJumC - num) <= 0.001))
			{
				o8geJFpJumC = num;
				M7CeJsXiY0d("TopAddReachRatio");
				nJEeJ7UmGxe?.Invoke();
			}
		}
	}

	public event Action Changed
	{
		[CompilerGenerated]
		add
		{
			Action action = nJEeJ7UmGxe;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref nJEeJ7UmGxe, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = nJEeJ7UmGxe;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref nJEeJ7UmGxe, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	internal static bool sq3P39QmA5SyqpcaOchq()
	{
		return MjxDH7QmkObiUhlXxD6i == null;
	}
}

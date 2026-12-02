using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public class PolylineBeamSegment : PolylineBeamObservableBase
{
	[CompilerGenerated]
	private Action mx4eJGqmrrq;

	private int MtgeJhFedKH = 1;

	private double gcGeJwBtNWA = 3000.0;

	private double qPKeJQA6U0u;

	private double S75eJ6aAyU9 = 220.0;

	private double oEqeJrUZeUr = 400.0;

	private int EqgeJXgq5JZ = 8;

	private int sLPeJ0OWxIY = 2;

	private PolylineBeamStirrupMode blDeJ2kE29C;

	private double omOeJf48hmv = 100.0;

	private double IAGeJIoR5o6 = 200.0;

	private int SpGeJyEqyZe = 2;

	private int ojweJS7yluy = 18;

	private double X6ueJWgoyXt = 0.15;

	private int xfteJ8ioFtl;

	private int PFjeJ5axOol = 12;

	internal static object snrVOdQmEHc63sxCBQIu;

	public int Index
	{
		get
		{
			return MtgeJhFedKH;
		}
		set
		{
			if (MtgeJhFedKH != value)
			{
				MtgeJhFedKH = value;
				M7CeJsXiY0d("Index");
				M7CeJsXiY0d("SegmentTitle");
			}
		}
	}

	public string SegmentTitle => $"Đoạn {MtgeJhFedKH}";

	public double HorizontalLengthMm
	{
		get
		{
			return gcGeJwBtNWA;
		}
		set
		{
			double num = Math.Max(0.0, Math.Round(value));
			if (!(Math.Abs(gcGeJwBtNWA - num) <= 0.01))
			{
				gcGeJwBtNWA = num;
				M7CeJsXiY0d("HorizontalLengthMm");
				M7CeJsXiY0d("SlopeLengthMm");
				M7CeJsXiY0d("SlopeAngleDeg");
				M7CeJsXiY0d("SlopeSummary");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public double ElevationDeltaMm
	{
		get
		{
			return qPKeJQA6U0u;
		}
		set
		{
			double num = Math.Round(value);
			if (!(Math.Abs(qPKeJQA6U0u - num) <= 0.01))
			{
				qPKeJQA6U0u = num;
				M7CeJsXiY0d("ElevationDeltaMm");
				M7CeJsXiY0d("SlopeLengthMm");
				M7CeJsXiY0d("SlopeAngleDeg");
				M7CeJsXiY0d("SlopeSummary");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public double SlopeLengthMm => Math.Round(Math.Sqrt(gcGeJwBtNWA * gcGeJwBtNWA + qPKeJQA6U0u * qPKeJQA6U0u), 0);

	public double SlopeAngleDeg => Math.Round(Math.Atan2(qPKeJQA6U0u, Math.Max(0.0, gcGeJwBtNWA)) * 180.0 / Math.PI, 1);

	public string SlopeSummary
	{
		get
		{
			if (!(Math.Abs(qPKeJQA6U0u) >= 1.0))
			{
				return "Ngang (0°)";
			}
			if (qPKeJQA6U0u <= 0.0)
			{
				return $"{SlopeAngleDeg:0.0}° (Xuống)";
			}
			return $"+{SlopeAngleDeg:0.0}° (Lên)";
		}
	}

	public double WidthMm
	{
		get
		{
			return S75eJ6aAyU9;
		}
		set
		{
			double num = Math.Max(100.0, Math.Round(value));
			if (!(Math.Abs(S75eJ6aAyU9 - num) <= 0.01))
			{
				S75eJ6aAyU9 = num;
				M7CeJsXiY0d("WidthMm");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public double HeightMm
	{
		get
		{
			return oEqeJrUZeUr;
		}
		set
		{
			double num = Math.Max(150.0, Math.Round(value));
			if (!(Math.Abs(oEqeJrUZeUr - num) <= 0.01))
			{
				oEqeJrUZeUr = num;
				M7CeJsXiY0d("HeightMm");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public int StirrupDiameter
	{
		get
		{
			return EqgeJXgq5JZ;
		}
		set
		{
			int num = Math.Max(6, value);
			if (EqgeJXgq5JZ != num)
			{
				EqgeJXgq5JZ = num;
				M7CeJsXiY0d("StirrupDiameter");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public int StirrupLegs
	{
		get
		{
			return sLPeJ0OWxIY;
		}
		set
		{
			int num = Math.Max(2, Math.Min(6, value));
			if (sLPeJ0OWxIY != num)
			{
				sLPeJ0OWxIY = num;
				M7CeJsXiY0d("StirrupLegs");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public PolylineBeamStirrupMode StirrupMode
	{
		get
		{
			return blDeJ2kE29C;
		}
		set
		{
			if (blDeJ2kE29C != value)
			{
				blDeJ2kE29C = value;
				M7CeJsXiY0d("StirrupMode");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public double SpacingSupportMm
	{
		get
		{
			return omOeJf48hmv;
		}
		set
		{
			double num = Math.Max(50.0, Math.Round(value));
			if (!(Math.Abs(omOeJf48hmv - num) <= 0.01))
			{
				omOeJf48hmv = num;
				M7CeJsXiY0d("SpacingSupportMm");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public double SpacingMidMm
	{
		get
		{
			return IAGeJIoR5o6;
		}
		set
		{
			double num = Math.Max(50.0, Math.Round(value));
			if (!(Math.Abs(IAGeJIoR5o6 - num) <= 0.01))
			{
				IAGeJIoR5o6 = num;
				M7CeJsXiY0d("SpacingMidMm");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public int BotAddCount
	{
		get
		{
			return SpGeJyEqyZe;
		}
		set
		{
			int num = Math.Max(0, Math.Min(10, value));
			if (SpGeJyEqyZe != num)
			{
				SpGeJyEqyZe = num;
				M7CeJsXiY0d("BotAddCount");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public int BotAddDiameter
	{
		get
		{
			return ojweJS7yluy;
		}
		set
		{
			int num = Math.Max(10, value);
			if (ojweJS7yluy != num)
			{
				ojweJS7yluy = num;
				M7CeJsXiY0d("BotAddDiameter");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public double BotAddTrimRatio
	{
		get
		{
			return X6ueJWgoyXt;
		}
		set
		{
			double num = Math.Max(0.0, Math.Min(0.4, Math.Round(value, 2)));
			if (!(Math.Abs(X6ueJWgoyXt - num) <= 0.001))
			{
				X6ueJWgoyXt = num;
				M7CeJsXiY0d("BotAddTrimRatio");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public int SideBarCount
	{
		get
		{
			return xfteJ8ioFtl;
		}
		set
		{
			int num = Math.Max(0, Math.Min(8, value));
			if (xfteJ8ioFtl != num)
			{
				xfteJ8ioFtl = num;
				M7CeJsXiY0d("SideBarCount");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public int SideBarDiameter
	{
		get
		{
			return PFjeJ5axOol;
		}
		set
		{
			int num = Math.Max(10, value);
			if (PFjeJ5axOol != num)
			{
				PFjeJ5axOol = num;
				M7CeJsXiY0d("SideBarDiameter");
				mx4eJGqmrrq?.Invoke();
			}
		}
	}

	public event Action Changed
	{
		[CompilerGenerated]
		add
		{
			Action action = mx4eJGqmrrq;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref mx4eJGqmrrq, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = mx4eJGqmrrq;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref mx4eJGqmrrq, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	internal static bool FEB6C2Qm4t3RHDS12R4b()
	{
		return snrVOdQmEHc63sxCBQIu == null;
	}
}

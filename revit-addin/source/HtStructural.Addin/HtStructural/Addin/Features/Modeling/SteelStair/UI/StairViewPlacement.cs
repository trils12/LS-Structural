using System.Runtime.CompilerServices;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairViewPlacement
{
	[CompilerGenerated]
	private string h0Eeui67WDR = string.Empty;

	[CompilerGenerated]
	private string FNDeueBBQhP = string.Empty;

	[CompilerGenerated]
	private int YRMeulItnZC;

	[CompilerGenerated]
	private double LGPeuM5LKYc;

	[CompilerGenerated]
	private double F4Ueu9NPgiZ;

	[CompilerGenerated]
	private double sdneuxo1lSa;

	[CompilerGenerated]
	private Rect g7Yeum5SGry;

	[CompilerGenerated]
	private Rect fWFeujf5j1T;

	internal static object U28ElRQ3qT0WyBH7qkTJ;

	public string ViewKey
	{
		[CompilerGenerated]
		get
		{
			return h0Eeui67WDR;
		}
		[CompilerGenerated]
		set
		{
			h0Eeui67WDR = value;
		}
	}

	public string ViewName
	{
		[CompilerGenerated]
		get
		{
			return FNDeueBBQhP;
		}
		[CompilerGenerated]
		set
		{
			FNDeueBBQhP = value;
		}
	}

	public int ViewScale
	{
		[CompilerGenerated]
		get
		{
			return YRMeulItnZC;
		}
		[CompilerGenerated]
		set
		{
			YRMeulItnZC = value;
		}
	}

	public double K
	{
		[CompilerGenerated]
		get
		{
			return LGPeuM5LKYc;
		}
		[CompilerGenerated]
		set
		{
			LGPeuM5LKYc = value;
		}
	}

	public double OffsetX
	{
		[CompilerGenerated]
		get
		{
			return F4Ueu9NPgiZ;
		}
		[CompilerGenerated]
		set
		{
			F4Ueu9NPgiZ = value;
		}
	}

	public double OffsetY
	{
		[CompilerGenerated]
		get
		{
			return sdneuxo1lSa;
		}
		[CompilerGenerated]
		set
		{
			sdneuxo1lSa = value;
		}
	}

	public Rect SourceBounds
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return g7Yeum5SGry;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			g7Yeum5SGry = value;
		}
	}

	public Rect PaperRect
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return fWFeujf5j1T;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			fWFeujf5j1T = value;
		}
	}

	public Point zJreuL0t6oH(double double_3, double double_4)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Rect sourceBounds = SourceBounds;
		double num = (double_3 - sourceBounds.Left) * K + OffsetX;
		sourceBounds = SourceBounds;
		return new Point(num, (double_4 - sourceBounds.Top) * K + OffsetY);
	}

	public Point qHteuCHdoAD(double double_3, double double_4)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		double num = (double_3 - OffsetX) / K;
		Rect sourceBounds = SourceBounds;
		double num2 = num + sourceBounds.Left;
		double num3 = (double_4 - OffsetY) / K;
		sourceBounds = SourceBounds;
		return new Point(num2, num3 + sourceBounds.Top);
	}

	internal static bool vJ0lcqQ3gTAY2GuyacUr()
	{
		return U28ElRQ3qT0WyBH7qkTJ == null;
	}
}

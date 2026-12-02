using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public class DialogApplyEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly bool mDomjaT3Jd;

	[CompilerGenerated]
	private bool vF7mNL8VEn;

	[CompilerGenerated]
	private string? MNqmcvepLV;

	private static object? Ma3cFUhSilpmP5Y7DkfP;

	public bool CloseAfter
	{
		[CompilerGenerated]
		get
		{
			return mDomjaT3Jd;
		}
	}

	public bool Cancel
	{
		[CompilerGenerated]
		get
		{
			return vF7mNL8VEn;
		}
		[CompilerGenerated]
		set
		{
			vF7mNL8VEn = value;
		}
	}

	public string? ErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return MNqmcvepLV;
		}
		[CompilerGenerated]
		set
		{
			MNqmcvepLV = value;
		}
	}

	public DialogApplyEventArgs(bool bool_2)
	{
		mDomjaT3Jd = bool_2;
	}

	internal static bool ItwVAGhSebAVZm3QQa6y()
	{
		return Ma3cFUhSilpmP5Y7DkfP == null;
	}
}

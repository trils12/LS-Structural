using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.AutoBackup;

public class DocumentBackupState
{
	[CompilerGenerated]
	private string Cu4L9Lgot8r = string.Empty;

	[CompilerGenerated]
	private string eLkL9C3Tu2R = string.Empty;

	[CompilerGenerated]
	private DateTime qKiL9i4P7JZ = DateTime.UtcNow;

	[CompilerGenerated]
	private DateTime? WG6L9eebZ5T;

	[CompilerGenerated]
	private int zEWL9llMZeS;

	[CompilerGenerated]
	private bool dujL9M7L4D0;

	internal static object pB5yCPwflxaEOTcGEBNU;

	public string DocumentKey
	{
		[CompilerGenerated]
		get
		{
			return Cu4L9Lgot8r;
		}
		[CompilerGenerated]
		set
		{
			Cu4L9Lgot8r = value;
		}
	}

	public string DocumentTitle
	{
		[CompilerGenerated]
		get
		{
			return eLkL9C3Tu2R;
		}
		[CompilerGenerated]
		set
		{
			eLkL9C3Tu2R = value;
		}
	}

	public DateTime LastSavedUtc
	{
		[CompilerGenerated]
		get
		{
			return qKiL9i4P7JZ;
		}
		[CompilerGenerated]
		set
		{
			qKiL9i4P7JZ = value;
		}
	}

	public DateTime? SnoozeUntilUtc
	{
		[CompilerGenerated]
		get
		{
			return WG6L9eebZ5T;
		}
		[CompilerGenerated]
		set
		{
			WG6L9eebZ5T = value;
		}
	}

	public int UnsavedChangesCount
	{
		[CompilerGenerated]
		get
		{
			return zEWL9llMZeS;
		}
		[CompilerGenerated]
		set
		{
			zEWL9llMZeS = value;
		}
	}

	public bool IsPromptShowing
	{
		[CompilerGenerated]
		get
		{
			return dujL9M7L4D0;
		}
		[CompilerGenerated]
		set
		{
			dujL9M7L4D0 = value;
		}
	}

	public TimeSpan xpUL9H43p1m()
	{
		TimeSpan timeSpan = DateTime.UtcNow - LastSavedUtc;
		if (!(timeSpan < TimeSpan.Zero))
		{
			return timeSpan;
		}
		return TimeSpan.Zero;
	}

	public TimeSpan IxsL9UJgHMI(int int_1)
	{
		int num = Math.Max(1, int_1);
		TimeSpan timeSpan = ((SnoozeUntilUtc.HasValue && SnoozeUntilUtc.Value > LastSavedUtc.AddMinutes(num)) ? SnoozeUntilUtc.Value : LastSavedUtc.AddMinutes(num)) - DateTime.UtcNow;
		if (timeSpan < TimeSpan.Zero)
		{
			return TimeSpan.Zero;
		}
		return timeSpan;
	}

	internal static bool DZmr4bwfMUZIIyOtlAqd()
	{
		return pB5yCPwflxaEOTcGEBNU == null;
	}
}

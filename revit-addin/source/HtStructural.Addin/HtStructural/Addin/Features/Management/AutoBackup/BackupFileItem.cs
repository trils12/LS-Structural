using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.AutoBackup;

public class BackupFileItem : INotifyPropertyChanged
{
	private int yECL9j27X2B;

	[CompilerGenerated]
	private string jiDL9NTXLpG = string.Empty;

	[CompilerGenerated]
	private string eaKL9ck0P6A = string.Empty;

	[CompilerGenerated]
	private long ucrL9TxrOhY;

	[CompilerGenerated]
	private string KEIL93ZWTmZ = "0.0";

	[CompilerGenerated]
	private DateTime tD0L9Z2gmJu;

	[CompilerGenerated]
	private string sS5L9P5WURQ = string.Empty;

	[CompilerGenerated]
	private bool RmYL9R0qDvj;

	internal static object HQ5B9XwfxVQusACZjvWx;

	public int Index
	{
		get
		{
			return yECL9j27X2B;
		}
		set
		{
			yECL9j27X2B = value;
			dgQL9mJISuK("Index");
		}
	}

	public string FileName
	{
		[CompilerGenerated]
		get
		{
			return jiDL9NTXLpG;
		}
		[CompilerGenerated]
		set
		{
			jiDL9NTXLpG = value;
		}
	}

	public string FullPath
	{
		[CompilerGenerated]
		get
		{
			return eaKL9ck0P6A;
		}
		[CompilerGenerated]
		set
		{
			eaKL9ck0P6A = value;
		}
	}

	public long SizeBytes
	{
		[CompilerGenerated]
		get
		{
			return ucrL9TxrOhY;
		}
		[CompilerGenerated]
		set
		{
			ucrL9TxrOhY = value;
		}
	}

	public string SizeMbText
	{
		[CompilerGenerated]
		get
		{
			return KEIL93ZWTmZ;
		}
		[CompilerGenerated]
		set
		{
			KEIL93ZWTmZ = value;
		}
	}

	public DateTime LastModified
	{
		[CompilerGenerated]
		get
		{
			return tD0L9Z2gmJu;
		}
		[CompilerGenerated]
		set
		{
			tD0L9Z2gmJu = value;
		}
	}

	public string TimeText
	{
		[CompilerGenerated]
		get
		{
			return sS5L9P5WURQ;
		}
		[CompilerGenerated]
		set
		{
			sS5L9P5WURQ = value;
		}
	}

	public bool IsRevitTempBackup
	{
		[CompilerGenerated]
		get
		{
			return RmYL9R0qDvj;
		}
		[CompilerGenerated]
		set
		{
			RmYL9R0qDvj = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void dgQL9mJISuK([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool E0xgESwfmSgIaA0dFy8P()
	{
		return HQ5B9XwfxVQusACZjvWx == null;
	}
}

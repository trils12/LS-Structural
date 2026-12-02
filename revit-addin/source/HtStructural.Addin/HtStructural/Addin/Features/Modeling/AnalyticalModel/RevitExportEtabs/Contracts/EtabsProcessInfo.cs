using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs.Contracts;

public class EtabsProcessInfo
{
	[CompilerGenerated]
	private int tG4jB0WNQFX;

	[CompilerGenerated]
	private string BDyjB2nJEiw = "ETABS";

	[CompilerGenerated]
	private string tTijBfLRO5r = string.Empty;

	[CompilerGenerated]
	private Version HW5jBIDvtMq = new Version(0, 0);

	[CompilerGenerated]
	private string RY5jByroZxI = string.Empty;

	[CompilerGenerated]
	private bool qwhjBSbDG6d = true;

	internal static object TkwG956yVtopYRPMkb2r;

	public int ProcessId
	{
		[CompilerGenerated]
		get
		{
			return tG4jB0WNQFX;
		}
		[CompilerGenerated]
		set
		{
			tG4jB0WNQFX = value;
		}
	}

	public string ProcessName
	{
		[CompilerGenerated]
		get
		{
			return BDyjB2nJEiw;
		}
		[CompilerGenerated]
		set
		{
			BDyjB2nJEiw = value;
		}
	}

	public string ExePath
	{
		[CompilerGenerated]
		get
		{
			return tTijBfLRO5r;
		}
		[CompilerGenerated]
		set
		{
			tTijBfLRO5r = value;
		}
	}

	public Version Version
	{
		[CompilerGenerated]
		get
		{
			return HW5jBIDvtMq;
		}
		[CompilerGenerated]
		set
		{
			HW5jBIDvtMq = value;
		}
	}

	public string ModelPath
	{
		[CompilerGenerated]
		get
		{
			return RY5jByroZxI;
		}
		[CompilerGenerated]
		set
		{
			RY5jByroZxI = value;
		}
	}

	public string ModelFileName
	{
		get
		{
			if (string.IsNullOrEmpty(ModelPath))
			{
				return "(Mô hình đang mở)";
			}
			return Path.GetFileName(ModelPath);
		}
	}

	public bool IsResponsive
	{
		[CompilerGenerated]
		get
		{
			return qwhjBSbDG6d;
		}
		[CompilerGenerated]
		set
		{
			qwhjBSbDG6d = value;
		}
	}

	public override string ToString()
	{
		return $"PID {ProcessId} - {ModelFileName}";
	}

	internal static bool KmCpbW6yn0Z6EdEmgYpE()
	{
		return TkwG956yVtopYRPMkb2r == null;
	}
}

using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Setup.UpdaterManager;

public class UpdaterInfoItem
{
	[CompilerGenerated]
	private UpdaterId WavLgdSudC1;

	[CompilerGenerated]
	private string DOBLgpcXUpo;

	[CompilerGenerated]
	private string IwtLgtaXSm2;

	[CompilerGenerated]
	private string OYULgzPB1TY;

	[CompilerGenerated]
	private string NfJLaV7FS4g;

	[CompilerGenerated]
	private bool yJjLanjscqi;

	[CompilerGenerated]
	private bool g7OLasdfNfW;

	[CompilerGenerated]
	private bool i1MLaHCjNcQ;

	private static object SScr8Ww73S7vxEluPr74;

	public UpdaterId Id
	{
		[CompilerGenerated]
		get
		{
			return WavLgdSudC1;
		}
		[CompilerGenerated]
		set
		{
			WavLgdSudC1 = value;
		}
	}

	public string GuidString
	{
		[CompilerGenerated]
		get
		{
			return DOBLgpcXUpo;
		}
		[CompilerGenerated]
		set
		{
			DOBLgpcXUpo = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return IwtLgtaXSm2;
		}
		[CompilerGenerated]
		set
		{
			IwtLgtaXSm2 = value;
		}
	}

	public string AdditionalInfo
	{
		[CompilerGenerated]
		get
		{
			return OYULgzPB1TY;
		}
		[CompilerGenerated]
		set
		{
			OYULgzPB1TY = value;
		}
	}

	public string ModuleName
	{
		[CompilerGenerated]
		get
		{
			return NfJLaV7FS4g;
		}
		[CompilerGenerated]
		set
		{
			NfJLaV7FS4g = value;
		}
	}

	public bool IsHtStructural
	{
		[CompilerGenerated]
		get
		{
			return yJjLanjscqi;
		}
		[CompilerGenerated]
		set
		{
			yJjLanjscqi = value;
		}
	}

	public bool IsOptional
	{
		[CompilerGenerated]
		get
		{
			return g7OLasdfNfW;
		}
		[CompilerGenerated]
		set
		{
			g7OLasdfNfW = value;
		}
	}

	public bool IsRegistered
	{
		[CompilerGenerated]
		get
		{
			return i1MLaHCjNcQ;
		}
		[CompilerGenerated]
		set
		{
			i1MLaHCjNcQ = value;
		}
	}

	public string StatusText
	{
		get
		{
			if (!IsOptional)
			{
				return "Bắt buộc (Mandatory - Nguy cơ báo lỗi)";
			}
			return "Tùy chọn (Optional - An toàn)";
		}
	}

	public string RiskColor
	{
		get
		{
			if (!IsOptional)
			{
				return "#EF4444";
			}
			return "#22C55E";
		}
	}

	public bool CanModify => IsHtStructural;

	internal static bool UyDQHxw7ZUdQSTeFDcda()
	{
		return SScr8Ww73S7vxEluPr74 == null;
	}
}

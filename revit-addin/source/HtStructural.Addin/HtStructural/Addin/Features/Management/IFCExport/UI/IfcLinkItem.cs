using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public class IfcLinkItem : ObservableObject
{
	private bool DtyL657cuO5 = true;

	[CompilerGenerated]
	private long jS2L6u9eGWl;

	[CompilerGenerated]
	private string xlUL616OEHf = "";

	[CompilerGenerated]
	private string ll1L67submN = "";

	[CompilerGenerated]
	private string hNyL6O2Z2Vq = "";

	[CompilerGenerated]
	private string lkrL6qIxrfH = "Chưa đọc";

	[CompilerGenerated]
	private string GylL6gaQYxK = "";

	[CompilerGenerated]
	private bool vGIL6aHOBLg;

	[CompilerGenerated]
	private int Ir4L6KXhWUL;

	[CompilerGenerated]
	private IfcTransformData M97L6EwNkHf;

	[CompilerGenerated]
	private IfcTransformData HbUL64YjMSt;

	[CompilerGenerated]
	private IfcCoordinateInfo DYlL6oi6Sbh;

	[CompilerGenerated]
	private double? iXJL6k73Yoe;

	[CompilerGenerated]
	private double? xqGL6AvAiWs;

	[CompilerGenerated]
	private string Vk2L6FPdHUn = "Chưa xác định";

	[CompilerGenerated]
	private string Bn3L6YSZfXh = "";

	[CompilerGenerated]
	private List<IfcInspectionIssue> iB9L6df6ivB = new List<IfcInspectionIssue>();

	internal static object UnhMsXw8s9Fay8Y4ajyI;

	public bool IsSelected
	{
		get
		{
			return DtyL657cuO5;
		}
		set
		{
			DtyL657cuO5 = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public long InstanceId
	{
		[CompilerGenerated]
		get
		{
			return jS2L6u9eGWl;
		}
		[CompilerGenerated]
		set
		{
			jS2L6u9eGWl = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return xlUL616OEHf;
		}
		[CompilerGenerated]
		set
		{
			xlUL616OEHf = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return ll1L67submN;
		}
		[CompilerGenerated]
		set
		{
			ll1L67submN = value;
		}
	}

	public string Path
	{
		[CompilerGenerated]
		get
		{
			return hNyL6O2Z2Vq;
		}
		[CompilerGenerated]
		set
		{
			hNyL6O2Z2Vq = value;
		}
	}

	public string LoadStatus
	{
		[CompilerGenerated]
		get
		{
			return lkrL6qIxrfH;
		}
		[CompilerGenerated]
		set
		{
			lkrL6qIxrfH = value;
		}
	}

	public string Attachment
	{
		[CompilerGenerated]
		get
		{
			return GylL6gaQYxK;
		}
		[CompilerGenerated]
		set
		{
			GylL6gaQYxK = value;
		}
	}

	public bool IsNested
	{
		[CompilerGenerated]
		get
		{
			return vGIL6aHOBLg;
		}
		[CompilerGenerated]
		set
		{
			vGIL6aHOBLg = value;
		}
	}

	public int NestedInstanceCount
	{
		[CompilerGenerated]
		get
		{
			return Ir4L6KXhWUL;
		}
		[CompilerGenerated]
		set
		{
			Ir4L6KXhWUL = value;
		}
	}

	public IfcTransformData Transform
	{
		[CompilerGenerated]
		get
		{
			return M97L6EwNkHf;
		}
		[CompilerGenerated]
		set
		{
			M97L6EwNkHf = value;
		}
	}

	public IfcTransformData TotalTransform
	{
		[CompilerGenerated]
		get
		{
			return HbUL64YjMSt;
		}
		[CompilerGenerated]
		set
		{
			HbUL64YjMSt = value;
		}
	}

	public IfcCoordinateInfo Coordinates
	{
		[CompilerGenerated]
		get
		{
			return DYlL6oi6Sbh;
		}
		[CompilerGenerated]
		set
		{
			DYlL6oi6Sbh = value;
		}
	}

	public double? SharedOriginDifferenceMetres
	{
		[CompilerGenerated]
		get
		{
			return iXJL6k73Yoe;
		}
		[CompilerGenerated]
		set
		{
			iXJL6k73Yoe = value;
		}
	}

	public double? SharedRotationDifferenceDegrees
	{
		[CompilerGenerated]
		get
		{
			return xqGL6AvAiWs;
		}
		[CompilerGenerated]
		set
		{
			xqGL6AvAiWs = value;
		}
	}

	public string SharedStatus
	{
		[CompilerGenerated]
		get
		{
			return Vk2L6FPdHUn;
		}
		[CompilerGenerated]
		set
		{
			Vk2L6FPdHUn = value;
		}
	}

	public string SiteName
	{
		[CompilerGenerated]
		get
		{
			return Bn3L6YSZfXh;
		}
		[CompilerGenerated]
		set
		{
			Bn3L6YSZfXh = value;
		}
	}

	public bool IsNotShared
	{
		get
		{
			if (string.IsNullOrWhiteSpace(SiteName) || SiteName.IndexOf("<Not Shared>", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			if (string.IsNullOrWhiteSpace(Name))
			{
				return false;
			}
			return Name.IndexOf("<Not Shared>", StringComparison.OrdinalIgnoreCase) >= 0;
		}
	}

	public List<IfcInspectionIssue> Issues
	{
		[CompilerGenerated]
		get
		{
			return iB9L6df6ivB;
		}
		[CompilerGenerated]
		set
		{
			iB9L6df6ivB = value;
		}
	}

	public double? X => Transform?.Origin.X;

	public double? Y => Transform?.Origin.Y;

	public double? Z => Transform?.Origin.Z;

	public double? Rotation => Transform?.RotationDegrees;

	public string Status
	{
		get
		{
			if (Issues.Any((IfcInspectionIssue x) => x.Severity == "Lỗi"))
			{
				return "Lỗi";
			}
			if (Issues.Count <= 0)
			{
				return "Đã đọc";
			}
			return "Cảnh báo";
		}
	}

	internal static bool mQJwNnw8HArYDfoi0tTg()
	{
		return UnhMsXw8s9Fay8Y4ajyI == null;
	}
}

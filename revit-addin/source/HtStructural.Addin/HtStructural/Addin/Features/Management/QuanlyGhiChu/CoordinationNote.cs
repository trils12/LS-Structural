using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.QuanlyGhiChu;

public sealed class CoordinationNote : INotifyPropertyChanged
{
	private string DuILTg55opS = "Ghi chú mới";

	private string cipLTaZw3aq = string.Empty;

	private string Lx3LTKV9XfL = string.Empty;

	private string v4ILTEP0wBW = "Open";

	private string m3wLT419Cyt = "Normal";

	private string mBaLToCwl5n = "Dự án mặc định";

	private string WxwLTkNOdE4 = "Báo cáo chung";

	private string tuPLTAQVuMZ = string.Empty;

	private string VP5LTFHsbZS = string.Empty;

	private string BSvLTYDIYDv = string.Empty;

	private string YmZLTd5Us4H = string.Empty;

	private string cjJLTpqUbI0 = string.Empty;

	private string mdyLTt6gdAN = "[]";

	private string YjkLTzfnOV9 = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

	private string Nq4L3V72GMX = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

	[CompilerGenerated]
	private string mHRL3n6GvC9 = Guid.NewGuid().ToString("N");

	internal static object dhPs2ywIWdvLxbxc5v9G;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return mHRL3n6GvC9;
		}
		[CompilerGenerated]
		set
		{
			mHRL3n6GvC9 = value;
		}
	}

	public string Title
	{
		get
		{
			return DuILTg55opS;
		}
		set
		{
			Set(ref DuILTg55opS, value, "Title");
		}
	}

	public string Description
	{
		get
		{
			return cipLTaZw3aq;
		}
		set
		{
			Set(ref cipLTaZw3aq, value, "Description");
		}
	}

	public string Owner
	{
		get
		{
			return Lx3LTKV9XfL;
		}
		set
		{
			Set(ref Lx3LTKV9XfL, value, "Owner");
		}
	}

	public string Status
	{
		get
		{
			return v4ILTEP0wBW;
		}
		set
		{
			if (Set(ref v4ILTEP0wBW, value, "Status"))
			{
				eQJLTqu5asx("StatusColor");
				eQJLTqu5asx("StatusDisplayName");
			}
		}
	}

	public string Priority
	{
		get
		{
			return m3wLT419Cyt;
		}
		set
		{
			if (Set(ref m3wLT419Cyt, value, "Priority"))
			{
				eQJLTqu5asx("PriorityColor");
				eQJLTqu5asx("PriorityDisplayName");
			}
		}
	}

	public string ProjectName
	{
		get
		{
			return mBaLToCwl5n;
		}
		set
		{
			Set(ref mBaLToCwl5n, value, "ProjectName");
		}
	}

	public string ReportName
	{
		get
		{
			return WxwLTkNOdE4;
		}
		set
		{
			Set(ref WxwLTkNOdE4, value, "ReportName");
		}
	}

	public string ReviewSheetNumber
	{
		get
		{
			return tuPLTAQVuMZ;
		}
		set
		{
			if (Set(ref tuPLTAQVuMZ, value, "ReviewSheetNumber"))
			{
				eQJLTqu5asx("HasReviewSheet");
				eQJLTqu5asx("SheetDisplay");
			}
		}
	}

	public string ReviewSheetName
	{
		get
		{
			return VP5LTFHsbZS;
		}
		set
		{
			if (Set(ref VP5LTFHsbZS, value, "ReviewSheetName"))
			{
				eQJLTqu5asx("SheetDisplay");
			}
		}
	}

	public string ReviewSheetUniqueId
	{
		get
		{
			return BSvLTYDIYDv;
		}
		set
		{
			Set(ref BSvLTYDIYDv, value, "ReviewSheetUniqueId");
		}
	}

	public string ImageFile
	{
		get
		{
			return YmZLTd5Us4H;
		}
		set
		{
			Set(ref YmZLTd5Us4H, value, "ImageFile");
		}
	}

	public string RawImageFile
	{
		get
		{
			return cjJLTpqUbI0;
		}
		set
		{
			Set(ref cjJLTpqUbI0, value, "RawImageFile");
		}
	}

	public string VectorDataJson
	{
		get
		{
			return mdyLTt6gdAN;
		}
		set
		{
			Set(ref mdyLTt6gdAN, value, "VectorDataJson");
		}
	}

	public string CreatedAt
	{
		get
		{
			return YjkLTzfnOV9;
		}
		set
		{
			Set(ref YjkLTzfnOV9, value, "CreatedAt");
		}
	}

	public string UpdatedAt
	{
		get
		{
			return Nq4L3V72GMX;
		}
		set
		{
			Set(ref Nq4L3V72GMX, value, "UpdatedAt");
		}
	}

	public bool HasReviewSheet => !string.IsNullOrWhiteSpace(ReviewSheetNumber);

	public string SheetDisplay
	{
		get
		{
			if (HasReviewSheet)
			{
				return ReviewSheetNumber + " - " + ReviewSheetName;
			}
			return "Không gắn Sheet";
		}
	}

	public string StatusDisplayName => Status switch
	{
		"Blocked" => "Bị chặn", 
		"In progress" => "Đang xử lý", 
		"Open" => "Chưa xử lý", 
		"Resolved" => "Đã xử lý", 
		_ => Status, 
	};

	public string PriorityDisplayName => Priority switch
	{
		"Low" => "Thấp", 
		"Urgent" => "Khẩn cấp", 
		"High" => "Cao", 
		"Normal" => "Bình thường", 
		_ => Priority, 
	};

	public string StatusColor => Status switch
	{
		"In progress" => "#FFB300", 
		"Resolved" => "#4CAF50", 
		"Blocked" => "#9E9E9E", 
		"Open" => "#FF4081", 
		_ => "#2196F3", 
	};

	public string PriorityColor => Priority switch
	{
		"Normal" => "#1E88E5", 
		"Low" => "#78909C", 
		"High" => "#FB8C00", 
		"Urgent" => "#E53935", 
		_ => "#1E88E5", 
	};

	public event PropertyChangedEventHandler PropertyChanged;

	private bool Set<T>(ref T field, T value, [CallerMemberName] string name = null)
	{
		if (!object.Equals(field, value))
		{
			field = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
			return true;
		}
		return false;
	}

	private void eQJLTqu5asx(string string_16)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_16));
	}

	internal static bool zQStoTwI8J02Wk5lmpqE()
	{
		return dhPs2ywIWdvLxbxc5v9G == null;
	}
}

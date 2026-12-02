using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.ParamManager;

namespace HtStructural.Addin.Features.Parameter.ParameterManager;

public class ProjectParameterItem : INotifyPropertyChanged
{
	private bool HnrUvTwQmrO;

	private string n0IUv3bqYD9;

	private bool bnCUvZEGnd6;

	private string GxLUvPPy8ZP;

	private string CnKUvRIM478;

	private string AQIUvJClIkq;

	private bool TUlUvDfpm47;

	private string zwJUvbAr6Ji;

	private int CrCUvvEJvw1;

	private int rmLUvB8DOFI;

	private AuditItemStatus KlJUvGnFedC;

	private string gyMUvhrTwlC;

	[CompilerGenerated]
	private List<ElementId> zkIUvwT0YoR = new List<ElementId>();

	[CompilerGenerated]
	private string w8DUvQPvYSq;

	[CompilerGenerated]
	private string nYcUv6eUqUL;

	[CompilerGenerated]
	private ElementId CesUvrhbt32;

	internal static object enQHH1wbGpuOjEUquLdL;

	public bool IsSelected
	{
		get
		{
			return HnrUvTwQmrO;
		}
		set
		{
			HnrUvTwQmrO = value;
			YDBUvcsJS0B("IsSelected");
		}
	}

	public string Name
	{
		get
		{
			return n0IUv3bqYD9;
		}
		set
		{
			n0IUv3bqYD9 = value;
			YDBUvcsJS0B("Name");
		}
	}

	public bool IsShared
	{
		get
		{
			return bnCUvZEGnd6;
		}
		set
		{
			bnCUvZEGnd6 = value;
			YDBUvcsJS0B("IsShared");
		}
	}

	public string Guid
	{
		get
		{
			return GxLUvPPy8ZP;
		}
		set
		{
			GxLUvPPy8ZP = value;
			YDBUvcsJS0B("Guid");
		}
	}

	public string DataType
	{
		get
		{
			return CnKUvRIM478;
		}
		set
		{
			CnKUvRIM478 = value;
			YDBUvcsJS0B("DataType");
		}
	}

	public string GroupUnder
	{
		get
		{
			return AQIUvJClIkq;
		}
		set
		{
			AQIUvJClIkq = value;
			YDBUvcsJS0B("GroupUnder");
		}
	}

	public bool IsInstance
	{
		get
		{
			return TUlUvDfpm47;
		}
		set
		{
			TUlUvDfpm47 = value;
			YDBUvcsJS0B("IsInstance");
		}
	}

	public string CategoriesString
	{
		get
		{
			return zwJUvbAr6Ji;
		}
		set
		{
			zwJUvbAr6Ji = value;
			YDBUvcsJS0B("CategoriesString");
		}
	}

	public List<ElementId> CategoryIds
	{
		[CompilerGenerated]
		get
		{
			return zkIUvwT0YoR;
		}
		[CompilerGenerated]
		set
		{
			zkIUvwT0YoR = value;
		}
	}

	public int ElementCount
	{
		get
		{
			return CrCUvvEJvw1;
		}
		set
		{
			CrCUvvEJvw1 = value;
			YDBUvcsJS0B("ElementCount");
			YDBUvcsJS0B("UsageSummary");
		}
	}

	public int HasValueCount
	{
		get
		{
			return rmLUvB8DOFI;
		}
		set
		{
			rmLUvB8DOFI = value;
			YDBUvcsJS0B("HasValueCount");
			YDBUvcsJS0B("UsageSummary");
			YDBUvcsJS0B("IsUnused");
		}
	}

	public string UsageSummary
	{
		get
		{
			if (ElementCount <= 0)
			{
				return "0 elems";
			}
			return $"{HasValueCount}/{ElementCount} elems";
		}
	}

	public bool IsUnused => HasValueCount == 0;

	public string GroupName
	{
		[CompilerGenerated]
		get
		{
			return w8DUvQPvYSq;
		}
		[CompilerGenerated]
		set
		{
			w8DUvQPvYSq = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return nYcUv6eUqUL;
		}
		[CompilerGenerated]
		set
		{
			nYcUv6eUqUL = value;
		}
	}

	public ElementId ParameterElementId
	{
		[CompilerGenerated]
		get
		{
			return CesUvrhbt32;
		}
		[CompilerGenerated]
		set
		{
			CesUvrhbt32 = value;
		}
	}

	public AuditItemStatus AuditStatus
	{
		get
		{
			return KlJUvGnFedC;
		}
		set
		{
			KlJUvGnFedC = value;
			YDBUvcsJS0B("AuditStatus");
			YDBUvcsJS0B("AuditStatusText");
		}
	}

	public string AuditMessage
	{
		get
		{
			return gyMUvhrTwlC;
		}
		set
		{
			gyMUvhrTwlC = value;
			YDBUvcsJS0B("AuditMessage");
		}
	}

	public string AuditStatusText => AuditStatus switch
	{
		AuditItemStatus.Unused => "\ud83e\uddf9 KHONG DUNG (0%)", 
		AuditItemStatus.MissingCategories => "⚠\ufe0f THIEU CATEGORIES", 
		AuditItemStatus.Missing => "❌ THIEU BIEN", 
		AuditItemStatus.WrongType => "⚠\ufe0f SAI KIEU DL", 
		_ => "✅ HOP LE", 
	};

	public event PropertyChangedEventHandler PropertyChanged;

	protected void YDBUvcsJS0B([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool LwUbOdwbh5J5UUyUYDwu()
	{
		return enQHH1wbGpuOjEUquLdL == null;
	}
}

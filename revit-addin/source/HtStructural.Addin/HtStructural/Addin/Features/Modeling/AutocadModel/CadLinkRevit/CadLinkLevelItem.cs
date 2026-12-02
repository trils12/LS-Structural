using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;

public class CadLinkLevelItem : INotifyPropertyChanged
{
	private bool jqjc0gnNnKX = true;

	private ElementId EY3c0aX6579;

	private string A42c0KMwcgZ = string.Empty;

	private double OqDc0Ek3UsW;

	private string gVGc04jF9Nq = "+0.000 m";

	private ElementId SPuc0oV7r7Z;

	private string bYVc0k1AMQW = string.Empty;

	private string fxyc0A24HNT = string.Empty;

	private string D0pc0F7KtlI = string.Empty;

	private double[] Iylc0YjKg25;

	private ElementId GFMc0dI2DvI;

	private ElementId pIWc0pSFraB;

	private CadLinkStatus PMDc0tYfjv8;

	[CompilerGenerated]
	private DateTime XP5c0zFbk0o = DateTime.MinValue;

	internal static object fPNToSrnd6osoQeDsxOA;

	public bool IsSelected
	{
		get
		{
			return jqjc0gnNnKX;
		}
		set
		{
			jqjc0gnNnKX = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public ElementId LevelId
	{
		get
		{
			return EY3c0aX6579;
		}
		set
		{
			EY3c0aX6579 = value;
			OnPropertyChanged("LevelId");
		}
	}

	public string LevelName
	{
		get
		{
			return A42c0KMwcgZ;
		}
		set
		{
			A42c0KMwcgZ = value;
			OnPropertyChanged("LevelName");
		}
	}

	public double Elevation
	{
		get
		{
			return OqDc0Ek3UsW;
		}
		set
		{
			OqDc0Ek3UsW = value;
			OnPropertyChanged("Elevation");
		}
	}

	public string ElevationText
	{
		get
		{
			return gVGc04jF9Nq;
		}
		set
		{
			gVGc04jF9Nq = value;
			OnPropertyChanged("ElevationText");
		}
	}

	public ElementId TargetPlanViewId
	{
		get
		{
			return SPuc0oV7r7Z;
		}
		set
		{
			SPuc0oV7r7Z = value;
			OnPropertyChanged("TargetPlanViewId");
		}
	}

	public string TargetPlanViewName
	{
		get
		{
			return bYVc0k1AMQW;
		}
		set
		{
			bYVc0k1AMQW = value;
			OnPropertyChanged("TargetPlanViewName");
		}
	}

	public string CadFileName
	{
		get
		{
			return fxyc0A24HNT;
		}
		set
		{
			fxyc0A24HNT = value;
			OnPropertyChanged("CadFileName");
		}
	}

	public string CadFilePath
	{
		get
		{
			return D0pc0F7KtlI;
		}
		set
		{
			D0pc0F7KtlI = value;
			OnPropertyChanged("CadFilePath");
		}
	}

	public double[] CadBasePoint
	{
		get
		{
			return Iylc0YjKg25;
		}
		set
		{
			Iylc0YjKg25 = value;
			OnPropertyChanged("CadBasePoint");
			OnPropertyChanged("CadPointText");
		}
	}

	public string CadPointText
	{
		get
		{
			if (Iylc0YjKg25 != null && Iylc0YjKg25.Length >= 2)
			{
				return $"X: {Iylc0YjKg25[0]:F0}, Y: {Iylc0YjKg25[1]:F0}";
			}
			return "Chua quet";
		}
	}

	public ElementId CadLinkTypeId
	{
		get
		{
			return GFMc0dI2DvI;
		}
		set
		{
			GFMc0dI2DvI = value;
			OnPropertyChanged("CadLinkTypeId");
			OnPropertyChanged("IsLinked");
		}
	}

	public ElementId ImportInstanceId
	{
		get
		{
			return pIWc0pSFraB;
		}
		set
		{
			pIWc0pSFraB = value;
			OnPropertyChanged("ImportInstanceId");
		}
	}

	public bool IsLinked
	{
		get
		{
			if (GFMc0dI2DvI != null)
			{
				return GFMc0dI2DvI != ElementId.InvalidElementId;
			}
			return false;
		}
	}

	public CadLinkStatus Status
	{
		get
		{
			return PMDc0tYfjv8;
		}
		set
		{
			PMDc0tYfjv8 = value;
			OnPropertyChanged("Status");
			OnPropertyChanged("StatusText");
		}
	}

	public string StatusText => PMDc0tYfjv8 switch
	{
		CadLinkStatus.FileNotFound => "Mat file CAD", 
		CadLinkStatus.Linked => "Da Link", 
		CadLinkStatus.ReadyToLink => "San sang Link", 
		CadLinkStatus.Modified => "Can Reload", 
		_ => "Chua quet", 
	};

	public DateTime LastFileWriteTimeUtc
	{
		[CompilerGenerated]
		get
		{
			return XP5c0zFbk0o;
		}
		[CompilerGenerated]
		set
		{
			XP5c0zFbk0o = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool TV3vtyrnpobirZq8Vqcb()
	{
		return fPNToSrnd6osoQeDsxOA == null;
	}
}

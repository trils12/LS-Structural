using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;

public class CadLinkRevitViewModel : INotifyPropertyChanged
{
	private ObservableCollection<CadLinkLevelItem> ePkcXp09IHn = new ObservableCollection<CadLinkLevelItem>();

	private CadLinkLevelItem HpccXt4FKyu;

	private string vhOcXzqKfsY = "CAD_";

	private string ukEc0VAtNWB = string.Empty;

	private bool b8sc0nRPxeI;

	private bool gOLc0sYTGJY;

	private string sbFc0HbpfwU = "Chua chon moc (Bat buoc)";

	private bool gqSc0UT9TI4;

	[CompilerGenerated]
	private double[] Aq6c0LPcQlL = new double[3];

	private bool X1Fc0CsHQA3;

	private bool ywIc0iKb8QD = true;

	private bool lB3c0eHqDS6 = true;

	private static object HEPReQrnWS9NF6ptss9L;

	public ObservableCollection<CadLinkLevelItem> Levels
	{
		get
		{
			return ePkcXp09IHn;
		}
		set
		{
			ePkcXp09IHn = value;
			OnPropertyChanged("Levels");
		}
	}

	public CadLinkLevelItem SelectedLevelItem
	{
		get
		{
			return HpccXt4FKyu;
		}
		set
		{
			HpccXt4FKyu = value;
			OnPropertyChanged("SelectedLevelItem");
			OnPropertyChanged("HasSelectedLevel");
		}
	}

	public bool HasSelectedLevel => HpccXt4FKyu != null;

	public string FilePrefix
	{
		get
		{
			return vhOcXzqKfsY;
		}
		set
		{
			vhOcXzqKfsY = value;
			OnPropertyChanged("FilePrefix");
			RqJcXAHsZ2J();
		}
	}

	public string ExportDirectory
	{
		get
		{
			return ukEc0VAtNWB;
		}
		set
		{
			ukEc0VAtNWB = value;
			OnPropertyChanged("ExportDirectory");
			RqJcXAHsZ2J();
		}
	}

	public bool IsCadReady
	{
		get
		{
			return b8sc0nRPxeI;
		}
		set
		{
			b8sc0nRPxeI = value;
			OnPropertyChanged("IsCadReady");
			cVicXdtM7nM();
		}
	}

	public bool IsRevitReady
	{
		get
		{
			return gOLc0sYTGJY;
		}
		set
		{
			gOLc0sYTGJY = value;
			OnPropertyChanged("IsRevitReady");
			cVicXdtM7nM();
		}
	}

	public string RevitPointText
	{
		get
		{
			return sbFc0HbpfwU;
		}
		set
		{
			sbFc0HbpfwU = value;
			OnPropertyChanged("RevitPointText");
		}
	}

	public bool CanApply
	{
		get
		{
			return gqSc0UT9TI4;
		}
		set
		{
			gqSc0UT9TI4 = value;
			OnPropertyChanged("CanApply");
		}
	}

	public double[] RevitBasePoint
	{
		[CompilerGenerated]
		get
		{
			return Aq6c0LPcQlL;
		}
		[CompilerGenerated]
		set
		{
			Aq6c0LPcQlL = value;
		}
	}

	public bool IsFlattenBlocksEnabled
	{
		get
		{
			return X1Fc0CsHQA3;
		}
		set
		{
			X1Fc0CsHQA3 = value;
			OnPropertyChanged("IsFlattenBlocksEnabled");
		}
	}

	public bool IsCleanGarbageEnabled
	{
		get
		{
			return ywIc0iKb8QD;
		}
		set
		{
			ywIc0iKb8QD = value;
			OnPropertyChanged("IsCleanGarbageEnabled");
		}
	}

	public bool IsHalftoneEnabled
	{
		get
		{
			return lB3c0eHqDS6;
		}
		set
		{
			lB3c0eHqDS6 = value;
			OnPropertyChanged("IsHalftoneEnabled");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void Initialize(Document doc)
	{
		if (doc == null)
		{
			return;
		}
		CadLinkConfig cadLinkConfig = CadLinkConfig.Load();
		if (!string.IsNullOrWhiteSpace(cadLinkConfig.ExportDirectory))
		{
			ukEc0VAtNWB = cadLinkConfig.ExportDirectory;
		}
		if (!string.IsNullOrWhiteSpace(cadLinkConfig.FilePrefix))
		{
			vhOcXzqKfsY = cadLinkConfig.FilePrefix;
		}
		if (cadLinkConfig.RevitBasePoint != null && cadLinkConfig.RevitBasePoint.Length >= 3)
		{
			RevitBasePoint = cadLinkConfig.RevitBasePoint;
			if (Math.Abs(RevitBasePoint[0]) > 1E-06 || Math.Abs(RevitBasePoint[1]) > 1E-06)
			{
				double num = 304.8;
				RevitPointText = $"X: {RevitBasePoint[0] * num:F1}, Y: {RevitBasePoint[1] * num:F1} (mm)";
				IsRevitReady = true;
			}
		}
		X1Fc0CsHQA3 = cadLinkConfig.IsFlattenBlocksEnabled;
		ywIc0iKb8QD = cadLinkConfig.IsCleanGarbageEnabled;
		lB3c0eHqDS6 = cadLinkConfig.IsHalftoneEnabled;
		OnPropertyChanged("ExportDirectory");
		OnPropertyChanged("FilePrefix");
		OnPropertyChanged("IsFlattenBlocksEnabled");
		OnPropertyChanged("IsCleanGarbageEnabled");
		OnPropertyChanged("IsHalftoneEnabled");
		List<Level> list = (from Level l in new FilteredElementCollector(doc).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		List<ViewPlan> source = (from ViewPlan v in new FilteredElementCollector(doc).OfClass(typeof(ViewPlan))
			where !v.IsTemplate && v.GenLevel != null
			select v).ToList();
		Levels.Clear();
		double num2 = 0.3048;
		ElementId ReuGzTZYaoL = null;
		if (doc.ActiveView is ViewPlan { GenLevel: not null } viewPlan)
		{
			ReuGzTZYaoL = viewPlan.GenLevel.Id;
		}
		foreach (Level YWkGzZX9NYj in list)
		{
			double num3 = YWkGzZX9NYj.Elevation * num2;
			string elevationText = ((num3 < 0.0) ? "" : "+") + num3.ToString("F3") + " m";
			List<ViewPlan> source2 = source.Where((ViewPlan v) => v.GenLevel.Id == YWkGzZX9NYj.Id).ToList();
			ViewPlan viewPlan2 = source2.FirstOrDefault((ViewPlan v) => v.ViewType == ViewType.EngineeringPlan || v.Name.IndexOf("KC", StringComparison.OrdinalIgnoreCase) >= 0) ?? source2.FirstOrDefault((ViewPlan v) => v.ViewType == ViewType.FloorPlan) ?? source2.FirstOrDefault();
			CadLinkLevelItem item = new CadLinkLevelItem
			{
				LevelId = YWkGzZX9NYj.Id,
				LevelName = YWkGzZX9NYj.Name,
				Elevation = YWkGzZX9NYj.Elevation,
				ElevationText = elevationText,
				TargetPlanViewId = ((viewPlan2 == null) ? ElementId.InvalidElementId : viewPlan2.Id),
				TargetPlanViewName = ((viewPlan2 != null) ? viewPlan2.Name : "(Chua co View)"),
				IsSelected = true
			};
			Levels.Add(item);
		}
		cF5cXkOMP6R(doc);
		RqJcXAHsZ2J();
		if (!(ReuGzTZYaoL != null))
		{
			SelectedLevelItem = Levels.FirstOrDefault();
		}
		else
		{
			SelectedLevelItem = Levels.FirstOrDefault((CadLinkLevelItem x) => x.LevelId == ReuGzTZYaoL) ?? Levels.FirstOrDefault();
		}
		cVicXdtM7nM();
	}

	public void cF5cXkOMP6R(Document document_0)
	{
		if (document_0 == null)
		{
			return;
		}
		try
		{
			foreach (ImportInstance item in (from ImportInstance i in new FilteredElementCollector(document_0).OfClass(typeof(ImportInstance))
				where i.IsLinked
				select i).ToList())
			{
				ElementId typeId = item.GetTypeId();
				if (!(document_0.GetElement(typeId) is CADLinkType cADLinkType))
				{
					continue;
				}
				ExternalFileReference externalFileReference = cADLinkType.GetExternalFileReference();
				if (externalFileReference == null)
				{
					continue;
				}
				string text = ModelPathUtils.ConvertModelPathToUserVisiblePath(externalFileReference.GetAbsolutePath());
				string bthGzD0AaDD = Path.GetFileName(text);
				ElementId ownerViewId = item.OwnerViewId;
				ElementId OS3GzJjmNvQ = null;
				if (ownerViewId != null && ownerViewId != ElementId.InvalidElementId && document_0.GetElement(ownerViewId) is ViewPlan { GenLevel: not null } viewPlan)
				{
					OS3GzJjmNvQ = viewPlan.GenLevel.Id;
				}
				CadLinkLevelItem cadLinkLevelItem2 = null;
				if (OS3GzJjmNvQ != null)
				{
					cadLinkLevelItem2 = Levels.FirstOrDefault((CadLinkLevelItem l) => l.LevelId == OS3GzJjmNvQ);
				}
				if (cadLinkLevelItem2 == null && !string.IsNullOrWhiteSpace(bthGzD0AaDD))
				{
					cadLinkLevelItem2 = Levels.FirstOrDefault((CadLinkLevelItem l) => !string.IsNullOrWhiteSpace(l.CadFileName) && string.Equals(l.CadFileName, bthGzD0AaDD, StringComparison.OrdinalIgnoreCase));
				}
				if (cadLinkLevelItem2 != null)
				{
					cadLinkLevelItem2.CadLinkTypeId = cADLinkType.Id;
					cadLinkLevelItem2.ImportInstanceId = item.Id;
					if (!string.IsNullOrWhiteSpace(text))
					{
						cadLinkLevelItem2.CadFilePath = text;
						cadLinkLevelItem2.CadFileName = Path.GetFileName(text);
					}
					if (!File.Exists(text))
					{
						cadLinkLevelItem2.Status = CadLinkStatus.FileNotFound;
						continue;
					}
					cadLinkLevelItem2.Status = CadLinkStatus.Linked;
					cadLinkLevelItem2.LastFileWriteTimeUtc = File.GetLastWriteTimeUtc(text);
				}
			}
		}
		catch
		{
		}
	}

	public void RqJcXAHsZ2J()
	{
		string text = FilePrefix ?? "";
		string text2 = ExportDirectory ?? "";
		foreach (CadLinkLevelItem level in Levels)
		{
			string text3 = t6dcXFfrm2D(level.LevelName);
			string path = (level.CadFileName = text + text3 + ".dwg");
			if (string.IsNullOrWhiteSpace(text2))
			{
				continue;
			}
			string path2 = (level.CadFilePath = Path.Combine(text2, path));
			if (level.IsLinked)
			{
				if (File.Exists(path2))
				{
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(path2);
					if (!(level.LastFileWriteTimeUtc != DateTime.MinValue) || !(lastWriteTimeUtc > level.LastFileWriteTimeUtc))
					{
						level.Status = CadLinkStatus.Linked;
					}
					else
					{
						level.Status = CadLinkStatus.Modified;
					}
				}
				else
				{
					level.Status = CadLinkStatus.FileNotFound;
				}
			}
			else if (File.Exists(path2))
			{
				level.Status = CadLinkStatus.ReadyToLink;
			}
			else
			{
				level.Status = CadLinkStatus.NotScanned;
			}
		}
		cVicXdtM7nM();
	}

	public static string t6dcXFfrm2D(string string_3)
	{
		if (string.IsNullOrWhiteSpace(string_3))
		{
			return "MatBang";
		}
		string text = new string(Path.GetInvalidFileNameChars());
		string text2 = string_3;
		string text3 = text;
		foreach (char oldChar in text3)
		{
			text2 = text2.Replace(oldChar, '_');
		}
		return text2.Trim();
	}

	public void NCZcXYqSl0k()
	{
		CadLinkConfig cadLinkConfig = new CadLinkConfig();
		cadLinkConfig.ExportDirectory = ExportDirectory;
		cadLinkConfig.FilePrefix = FilePrefix;
		cadLinkConfig.RevitBasePoint = RevitBasePoint;
		cadLinkConfig.IsFlattenBlocksEnabled = IsFlattenBlocksEnabled;
		cadLinkConfig.IsCleanGarbageEnabled = IsCleanGarbageEnabled;
		cadLinkConfig.IsHalftoneEnabled = IsHalftoneEnabled;
		cadLinkConfig.Save();
	}

	public void cVicXdtM7nM()
	{
		bool flag = Levels.Any((CadLinkLevelItem l) => l.IsSelected && (l.Status == CadLinkStatus.ReadyToLink || l.Status == CadLinkStatus.Modified || File.Exists(l.CadFilePath)));
		CanApply = IsRevitReady & flag;
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool y8gXrXrn81kmV0nFNoEO()
	{
		return HEPReQrnWS9NF6ptss9L == null;
	}
}

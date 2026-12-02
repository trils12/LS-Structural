using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Numbering.PileNumber;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Numbering.ToaDoCoc;

using Parameter = Autodesk.Revit.DB.Parameter;

public class PileCoordinateViewModel : ObservableObject
{
	private readonly Document YVfUh3Z95dy;

	private readonly List<Element> Q0gUhZEGltu;

	private readonly PileCoordinateSettings BLRUhPUcTiK;

	[CompilerGenerated]
	private readonly ObservableCollection<string> KIvUhRWfcCI;

	[CompilerGenerated]
	private readonly ObservableCollection<string> SODUhJ9gQom;

	[CompilerGenerated]
	private readonly ObservableCollection<int> IByUhDWXne0;

	[CompilerGenerated]
	private readonly ObservableCollection<PileTypeItem> CNbUhbj1J97;

	[CompilerGenerated]
	private readonly ObservableCollection<PileCoordinatePreviewItem> yGoUhvUQW8T;

	[CompilerGenerated]
	private readonly ICommand BVyUhB2jMCO;

	[CompilerGenerated]
	private readonly ICommand EtqUhG2rnWN;

	[CompilerGenerated]
	private Action? XIvUhhQP9nW;

	[CompilerGenerated]
	private bool Ce8UhwItAPH;

	private string ALgUhQW8M9b = "ProjectBasePoint";

	private string IfWUh6L2waO = "mm";

	private int tojUhrWNxLN;

	private bool c3JUhXEDYEr;

	private static object gO9stcwvZiaf0nWi0ieG;

	public ObservableCollection<string> CoordinateOrigins
	{
		[CompilerGenerated]
		get
		{
			return KIvUhRWfcCI;
		}
	}

	public ObservableCollection<string> DisplayUnits
	{
		[CompilerGenerated]
		get
		{
			return SODUhJ9gQom;
		}
	}

	public ObservableCollection<int> DecimalPlacesOptions
	{
		[CompilerGenerated]
		get
		{
			return IByUhDWXne0;
		}
	}

	public ObservableCollection<PileTypeItem> TypeItems
	{
		[CompilerGenerated]
		get
		{
			return CNbUhbj1J97;
		}
	}

	public ObservableCollection<PileCoordinatePreviewItem> Previews
	{
		[CompilerGenerated]
		get
		{
			return yGoUhvUQW8T;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return BVyUhB2jMCO;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return EtqUhG2rnWN;
		}
	}

	public Action? CloseAction
	{
		[CompilerGenerated]
		get
		{
			return XIvUhhQP9nW;
		}
		[CompilerGenerated]
		set
		{
			XIvUhhQP9nW = value;
		}
	}

	public bool DialogResult
	{
		[CompilerGenerated]
		get
		{
			return Ce8UhwItAPH;
		}
		[CompilerGenerated]
		private set
		{
			Ce8UhwItAPH = value;
		}
	}

	public string SelectedCoordinateOrigin
	{
		get
		{
			return ALgUhQW8M9b;
		}
		set
		{
			if (ALgUhQW8M9b != value)
			{
				ALgUhQW8M9b = value;
				OnPropertyChanged("SelectedCoordinateOrigin");
				duIUhmoPHQe();
			}
		}
	}

	public string SelectedDisplayUnit
	{
		get
		{
			return IfWUh6L2waO;
		}
		set
		{
			if (IfWUh6L2waO != value)
			{
				IfWUh6L2waO = value;
				OnPropertyChanged("SelectedDisplayUnit");
				duIUhmoPHQe();
			}
		}
	}

	public int SelectedDecimalPlaces
	{
		get
		{
			return tojUhrWNxLN;
		}
		set
		{
			if (tojUhrWNxLN != value)
			{
				tojUhrWNxLN = value;
				OnPropertyChanged("SelectedDecimalPlaces");
				duIUhmoPHQe();
			}
		}
	}

	public bool AutoUpdate
	{
		get
		{
			return c3JUhXEDYEr;
		}
		set
		{
			if (c3JUhXEDYEr != value)
			{
				c3JUhXEDYEr = value;
				OnPropertyChanged("AutoUpdate");
			}
		}
	}

	public PileCoordinateViewModel(Document document_1, List<Element> list_1)
	{
		YVfUh3Z95dy = document_1;
		Q0gUhZEGltu = list_1;
		BLRUhPUcTiK = PileCoordinateSettings.Load();
		yGoUhvUQW8T = new ObservableCollection<PileCoordinatePreviewItem>();
		KIvUhRWfcCI = new ObservableCollection<string> { "ProjectBasePoint", "SurveyPoint", "InternalOrigin" };
		SODUhJ9gQom = new ObservableCollection<string> { "mm", "m" };
		IByUhDWXne0 = new ObservableCollection<int> { 0, 1, 2, 3 };
		CNbUhbj1J97 = new ObservableCollection<PileTypeItem>();
		BVyUhB2jMCO = new BeamRelayCommand(ExecuteApply);
		EtqUhG2rnWN = new BeamRelayCommand(GaRUhcXOCVC);
		ALgUhQW8M9b = ((!CoordinateOrigins.Contains(BLRUhPUcTiK.CoordinateOrigin)) ? "ProjectBasePoint" : BLRUhPUcTiK.CoordinateOrigin);
		IfWUh6L2waO = ((!DisplayUnits.Contains(BLRUhPUcTiK.DisplayUnit)) ? "mm" : BLRUhPUcTiK.DisplayUnit);
		tojUhrWNxLN = (DecimalPlacesOptions.Contains(BLRUhPUcTiK.DecimalPlaces) ? BLRUhPUcTiK.DecimalPlaces : 0);
		c3JUhXEDYEr = BLRUhPUcTiK.AutoUpdate;
		foreach (PileTypeItem item in PileNumberService.mdDUw5F6vab(YVfUh3Z95dy, Q0gUhZEGltu))
		{
			item.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "IsPile" || e.PropertyName == "IsCap" || e.PropertyName == "IsIgnored")
				{
					duIUhmoPHQe();
				}
			};
			TypeItems.Add(item);
		}
		duIUhmoPHQe();
	}

	public void duIUhmoPHQe()
	{
		Previews.Clear();
		if (Q0gUhZEGltu == null || Q0gUhZEGltu.Count == 0 || TypeItems == null || TypeItems.Count == 0)
		{
			return;
		}
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		HashSet<ElementId> hashSet2 = new HashSet<ElementId>();
		foreach (PileTypeItem typeItem in TypeItems)
		{
			if (!typeItem.IsPile)
			{
				if (typeItem.IsCap)
				{
					hashSet2.Add(typeItem.Id);
				}
			}
			else
			{
				hashSet.Add(typeItem.Id);
			}
		}
		List<Element> list = new List<Element>();
		List<Element> list2 = new List<Element>();
		HashSet<ElementId> hashSet3 = new HashSet<ElementId>();
		foreach (Element item in Q0gUhZEGltu)
		{
			ElementId typeId = item.GetTypeId();
			if (!hashSet2.Contains(typeId))
			{
				if (hashSet.Contains(typeId) && hashSet3.Add(item.Id))
				{
					list2.Add(item);
				}
			}
			else
			{
				list.Add(item);
			}
		}
		foreach (Element item2 in list)
		{
			if (!(item2 is FamilyInstance familyInstance))
			{
				continue;
			}
			foreach (ElementId subComponentId in familyInstance.GetSubComponentIds())
			{
				Element element = YVfUh3Z95dy.GetElement(subComponentId);
				if (element != null)
				{
					ElementId typeId2 = element.GetTypeId();
					if (hashSet.Contains(typeId2) && hashSet3.Add(subComponentId))
					{
						list2.Add(element);
					}
				}
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		XYZ xYZ = XYZ.Zero;
		ProjectLocation projectLocation = null;
		if (SelectedCoordinateOrigin == "ProjectBasePoint")
		{
			xYZ = PileCoordinateUpdater.zMuUheVTjaX(YVfUh3Z95dy);
		}
		else if (SelectedCoordinateOrigin == "SurveyPoint")
		{
			projectLocation = YVfUh3Z95dy.ActiveProjectLocation;
		}
		foreach (Element item3 in list2)
		{
			if (!(item3.Location is LocationPoint { Point: var point }))
			{
				continue;
			}
			PileCoordinateUpdater.mtjUhCp3BLJ(item3, out var double_, out var double_2);
			XYZ xYZ2;
			double num;
			double num2;
			if (!(SelectedCoordinateOrigin == "SurveyPoint") || projectLocation == null)
			{
				xYZ2 = point - xYZ;
				num = double_ - xYZ.Z;
				num2 = double_2 - xYZ.Z;
			}
			else
			{
				ProjectPosition projectPosition = projectLocation.GetProjectPosition(point);
				xYZ2 = new XYZ(projectPosition.EastWest, projectPosition.NorthSouth, projectPosition.Elevation);
				num = projectLocation.GetProjectPosition(new XYZ(point.X, point.Y, double_)).Elevation;
				num2 = projectLocation.GetProjectPosition(new XYZ(point.X, point.Y, double_2)).Elevation;
			}
			ObservableCollection<PileCoordinatePreviewItem> previews = Previews;
			PileCoordinatePreviewItem pileCoordinatePreviewItem = new PileCoordinatePreviewItem
			{
				PileId = item3.Id,
				PileName = item3.Name
			};
			Parameter parameter = item3.LookupParameter("Mark");
			object obj;
			if (parameter == null)
			{
				obj = null;
			}
			else
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_02db;
				}
			}
			Parameter parameter2 = item3.LookupParameter("Comments");
			if (parameter2 == null)
			{
				obj = null;
			}
			else
			{
				obj = parameter2.AsString();
				if (obj != null)
				{
					goto IL_02db;
				}
			}
			obj = "";
			goto IL_02db;
			IL_02db:
			pileCoordinatePreviewItem.PileMark = (string)obj;
			pileCoordinatePreviewItem.ValX = CAJUhjgFLZ2(xYZ2.X);
			pileCoordinatePreviewItem.ValY = CAJUhjgFLZ2(xYZ2.Y);
			pileCoordinatePreviewItem.ValZ = CAJUhjgFLZ2(xYZ2.Z);
			pileCoordinatePreviewItem.ValTopZ = CAJUhjgFLZ2(num);
			pileCoordinatePreviewItem.ValBottomZ = CAJUhjgFLZ2(num2);
			pileCoordinatePreviewItem.RelativeX = xYZ2.X;
			pileCoordinatePreviewItem.RelativeY = xYZ2.Y;
			pileCoordinatePreviewItem.RelativeZ = xYZ2.Z;
			pileCoordinatePreviewItem.RelativeTopZ = num;
			pileCoordinatePreviewItem.RelativeBottomZ = num2;
			previews.Add(pileCoordinatePreviewItem);
		}
	}

	private string CAJUhjgFLZ2(double double_0)
	{
		double num = ((!(SelectedDisplayUnit == "m")) ? (double_0 * 304.8) : (double_0 * 0.3048));
		string text = "F" + SelectedDecimalPlaces;
		return num.ToString(text);
	}

	public void gJKUhN8CwxY()
	{
		BLRUhPUcTiK.CoordinateOrigin = SelectedCoordinateOrigin;
		BLRUhPUcTiK.DisplayUnit = SelectedDisplayUnit;
		BLRUhPUcTiK.DecimalPlaces = SelectedDecimalPlaces;
		BLRUhPUcTiK.AutoUpdate = AutoUpdate;
		PileCoordinateSettings.Save(BLRUhPUcTiK);
	}

	private void ExecuteApply(object obj)
	{
		gJKUhN8CwxY();
		DialogResult = true;
		CloseAction?.Invoke();
	}

	private void GaRUhcXOCVC(object object_2)
	{
		DialogResult = false;
		CloseAction?.Invoke();
	}

	[CompilerGenerated]
	private void qndUhTJrpj3(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsPile" || e.PropertyName == "IsCap" || e.PropertyName == "IsIgnored")
		{
			duIUhmoPHQe();
		}
	}

	internal static bool cR6M12wvPR3v6dohiZUd()
	{
		return gO9stcwvZiaf0nWi0ieG == null;
	}
}

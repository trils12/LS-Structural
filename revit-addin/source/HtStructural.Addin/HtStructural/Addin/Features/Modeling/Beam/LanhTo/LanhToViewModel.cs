using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.Beam.LanhTo;

public class LanhToViewModel : INotifyPropertyChanged
{
	private readonly UIDocument xYllrGQ54xf;

	private readonly Document bfZlrhdlaxA;

	private readonly LanhToHandler eWglrwiuDjf;

	private readonly ExternalEvent CbJlrQtZJXF;

	private object f1ylr6rePv6;

	[CompilerGenerated]
	private readonly ObservableCollection<RevitLinkInstance> LNBlrrXyyV6 = new ObservableCollection<RevitLinkInstance>();

	private FamilySymbol NfplrXC55dS;

	[CompilerGenerated]
	private readonly ObservableCollection<FamilySymbol> DLtlr0vkXod = new ObservableCollection<FamilySymbol>();

	[CompilerGenerated]
	private readonly ObservableCollection<OpeningGroup> aHklr2YOFj8 = new ObservableCollection<OpeningGroup>();

	[CompilerGenerated]
	private readonly ICollectionView WBnlrfK9m4t;

	private string jEelrIq4eXB;

	private bool XdQlryIvE9m = true;

	private bool YtclrSJ8b7t = true;

	private bool gZBlrWSS4be = true;

	private double aKdlr8TLupc = UnitUtils.ConvertToInternalUnits(200.0, UnitTypeId.Millimeters);

	private double Ft1lr5NkTp3 = UnitUtils.ConvertToInternalUnits(15.0, UnitTypeId.Millimeters);

	[CompilerGenerated]
	private readonly ICommand TSElruS6d9k;

	[CompilerGenerated]
	private readonly ICommand xR6lr1IrnO5;

	[CompilerGenerated]
	private readonly ICommand tMxlr79sNYq;

	private readonly LanhToBeamCreator gIUlrOJ5UhP;

	internal static object GWfIPaQ6koFVJxpd84GB;

	public ObservableCollection<RevitLinkInstance> Links
	{
		[CompilerGenerated]
		get
		{
			return LNBlrrXyyV6;
		}
	}

	public ObservableCollection<FamilySymbol> BeamFamilies
	{
		[CompilerGenerated]
		get
		{
			return DLtlr0vkXod;
		}
	}

	public ObservableCollection<OpeningGroup> OpeningGroups
	{
		[CompilerGenerated]
		get
		{
			return aHklr2YOFj8;
		}
	}

	public ICollectionView OpeningGroupsView
	{
		[CompilerGenerated]
		get
		{
			return WBnlrfK9m4t;
		}
	}

	public string StatusMessage
	{
		get
		{
			return jEelrIq4eXB;
		}
		set
		{
			jEelrIq4eXB = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public bool FilterHostedDoors
	{
		get
		{
			return XdQlryIvE9m;
		}
		set
		{
			XdQlryIvE9m = value;
			OnPropertyChanged("FilterHostedDoors");
		}
	}

	public bool FilterFreeDoors
	{
		get
		{
			return YtclrSJ8b7t;
		}
		set
		{
			YtclrSJ8b7t = value;
			OnPropertyChanged("FilterFreeDoors");
		}
	}

	public bool FilterCurtainWalls
	{
		get
		{
			return gZBlrWSS4be;
		}
		set
		{
			gZBlrWSS4be = value;
			OnPropertyChanged("FilterCurtainWalls");
		}
	}

	public double GlobalOffset
	{
		get
		{
			return aKdlr8TLupc;
		}
		set
		{
			aKdlr8TLupc = value;
			OnPropertyChanged("GlobalOffset");
		}
	}

	public double GlobalZOffset
	{
		get
		{
			return Ft1lr5NkTp3;
		}
		set
		{
			Ft1lr5NkTp3 = value;
			OnPropertyChanged("GlobalZOffset");
		}
	}

	public ICommand ScanCommand
	{
		[CompilerGenerated]
		get
		{
			return TSElruS6d9k;
		}
	}

	public ICommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return xR6lr1IrnO5;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return tMxlr79sNYq;
		}
	}

	public RevitLinkInstance SelectedLink
	{
		get
		{
			return (RevitLinkInstance)f1ylr6rePv6;
		}
		set
		{
			f1ylr6rePv6 = value;
			OnPropertyChanged("SelectedLink");
		}
	}

	public FamilySymbol SelectedBeamFamily
	{
		get
		{
			return NfplrXC55dS;
		}
		set
		{
			NfplrXC55dS = value;
			OnPropertyChanged("SelectedBeamFamily");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public LanhToViewModel(UIDocument uidocument_1, ExternalEvent externalEvent_1, LanhToHandler lanhToHandler_0)
	{
		xYllrGQ54xf = uidocument_1;
		bfZlrhdlaxA = uidocument_1.Document;
		CbJlrQtZJXF = externalEvent_1;
		eWglrwiuDjf = lanhToHandler_0;
		gIUlrOJ5UhP = new LanhToBeamCreator(bfZlrhdlaxA);
		yoLlrNhHlAG();
		IZPlrcparqJ();
		WBnlrfK9m4t = CollectionViewSource.GetDefaultView(OpeningGroups);
		TSElruS6d9k = new RelayCommand((object object_2) =>
		{
			Kqwlr3g78qC(object_2);
		}, (object object_2) => A8blrTDWEcb());
		xR6lr1IrnO5 = new RelayCommand((object object_2) =>
		{
			vOtlrRR7TQr();
		}, (object object_2) => Vs5lrPSFe5u());
		tMxlr79sNYq = new RelayCommand((object p) =>
		{
			(p as Window)?.Close();
		});
	}

	private void yoLlrNhHlAG()
	{
		Links.Clear();
		foreach (RevitLinkInstance item in new FilteredElementCollector(bfZlrhdlaxA).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>().ToList())
		{
			Links.Add(item);
		}
		if (Links.Any())
		{
			SelectedLink = Links[0];
		}
	}

	private void IZPlrcparqJ()
	{
		BeamFamilies.Clear();
		foreach (FamilySymbol item in (from FamilySymbol x in new FilteredElementCollector(bfZlrhdlaxA).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralFraming)
			where x.FamilyName.IndexOf("Universal", StringComparison.OrdinalIgnoreCase) < 0
			group x by x.FamilyName into g
			select g.First() into x
			orderby x.FamilyName
			select x).ToList())
		{
			BeamFamilies.Add(item);
		}
		if (BeamFamilies.Any())
		{
			SelectedBeamFamily = BeamFamilies[0];
		}
	}

	private bool A8blrTDWEcb()
	{
		return SelectedLink != null;
	}

	private void Kqwlr3g78qC(object object_2)
	{
		Window window = object_2 as Window;
		window?.Hide();
		try
		{
			List<BuiltInCategory> list = new List<BuiltInCategory>();
			List<string> list2 = new List<string>();
			if (FilterHostedDoors || FilterFreeDoors)
			{
				list.Add(BuiltInCategory.OST_Doors);
				list.Add(BuiltInCategory.OST_Windows);
				if (!FilterHostedDoors || !FilterFreeDoors)
				{
					if (!FilterHostedDoors)
					{
						list2.Add("Cửa tự do");
					}
					else
					{
						list2.Add("Cửa có Host");
					}
				}
				else
				{
					list2.Add("Cửa");
				}
			}
			if (FilterCurtainWalls)
			{
				list.Add(BuiltInCategory.OST_CurtainWallPanels);
				list.Add(BuiltInCategory.OST_Walls);
				list2.Add("Curtain Wall");
			}
			if (list.Count == 0)
			{
				StatusMessage = Strings.Common_Msg_SelectAtLeast1Scan;
				window?.Show();
				return;
			}
			string text = "Chọn " + string.Join("/", list2) + " từ Link";
			LinkedOpeningSelectionFilter selectionFilter = new LinkedOpeningSelectionFilter(SelectedLink, list, FilterHostedDoors, FilterFreeDoors, FilterCurtainWalls);
			IList<Reference> ilist_;
			try
			{
				SelectionPromptBanner.Show("CHỌN Ô CỬA", text, "Nhấn ESC hoặc Finish để hoàn tất");
				ilist_ = xYllrGQ54xf.Selection.PickObjects(ObjectType.LinkedElement, selectionFilter, text);
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			nlilrZxsyeS(ilist_, SelectedLink.GetLinkDocument());
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		finally
		{
			window?.Show();
		}
	}

	private void nlilrZxsyeS(IList<Reference> ilist_0, Document document_0)
	{
		OpeningGroups.Clear();
		List<OpeningInfo> list = new List<OpeningInfo>();
		Transform totalTransform = ((Instance)f1ylr6rePv6).GetTotalTransform();
		foreach (Reference item in ilist_0)
		{
			Element element = document_0.GetElement(item.LinkedElementId);
			OpeningInfo openingInfo2 = gIUlrOJ5UhP.Qc0l6ou4x22(element, totalTransform);
			if (openingInfo2 != null)
			{
				list.Add(openingInfo2);
			}
		}
		double num = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
		List<OpeningInfo> list2 = new List<OpeningInfo>();
		foreach (OpeningInfo item2 in list)
		{
			bool flag = false;
			foreach (OpeningInfo item3 in list2)
			{
				if (!(item2.LocationCurve != null) || !(item3.LocationCurve != null))
				{
					if (item2.LocationPoint != null && item3.LocationPoint != null && !(item2.LocationPoint.DistanceTo(item3.LocationPoint) >= num))
					{
						flag = true;
						break;
					}
					continue;
				}
				XYZ xYZ = (item2.LocationCurve.GetEndPoint(0) + item2.LocationCurve.GetEndPoint(1)) / 2.0;
				XYZ source = (item3.LocationCurve.GetEndPoint(0) + item3.LocationCurve.GetEndPoint(1)) / 2.0;
				if (xYZ.DistanceTo(source) < num)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list2.Add(item2);
			}
		}
		int num2 = list.Count - list2.Count;
		List<OpeningGroup> list3 = (from x in list2
			group x by new
			{
				Level = x.LevelName,
				Width = Math.Round(x.OpeningWidth, 4),
				Thick = Math.Round(x.WallThickness, 4)
			} into g
			orderby g.Key.Level, g.Key.Width
			select new OpeningGroup(g.ToList())).ToList();
		foreach (OpeningGroup item4 in list3)
		{
			OpeningGroups.Add(item4);
		}
		string value = ((num2 <= 0) ? "" : $" (đã loại {num2} trùng)");
		StatusMessage = $"Tìm thấy {list2.Count} đối tượng, {list3.Count} nhóm kích thước{value}.";
	}

	private bool Vs5lrPSFe5u()
	{
		if (!OpeningGroups.Any((OpeningGroup g) => g.IsChecked))
		{
			return false;
		}
		return SelectedBeamFamily != null;
	}

	private void vOtlrRR7TQr()
	{
		StatusMessage = Strings.Common_Msg_CreatingBeams;
		CbJlrQtZJXF.Raise();
	}

	public void xYZlrJlJiCt()
	{
		int num = 0;
		foreach (OpeningGroup openingGroup in OpeningGroups)
		{
			if (openingGroup.IsChecked)
			{
				gIUlrOJ5UhP.gx2l6kQOtRr(openingGroup, SelectedBeamFamily, GlobalOffset, GlobalZOffset);
				num += openingGroup.Count;
			}
		}
		StatusMessage = string.Format(Strings.Common_Msg_CreatedLanhTo2, num);
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void MXglrDJXx1O(object object_2)
	{
		Kqwlr3g78qC(object_2);
	}

	[CompilerGenerated]
	private bool ksulrbq3ZKm(object object_2)
	{
		return A8blrTDWEcb();
	}

	[CompilerGenerated]
	private void IMtlrv3agfy(object object_2)
	{
		vOtlrRR7TQr();
	}

	[CompilerGenerated]
	private bool z5OlrBJ6GOE(object object_2)
	{
		return Vs5lrPSFe5u();
	}

	internal static bool Bn7mwIQ6A2kdwu7wiTy0()
	{
		return GWfIPaQ6koFVJxpd84GB == null;
	}
}

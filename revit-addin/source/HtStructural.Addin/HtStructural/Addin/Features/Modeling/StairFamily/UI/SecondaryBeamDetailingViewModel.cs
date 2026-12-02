using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoMcnDam;
using HtStructural.Addin.Features.Annotation.Dimension.Beam;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Beam.Secondary;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class SecondaryBeamDetailingViewModel : ObservableObject
{
	private class ry5YP3Zxy13VknRWUi67
	{
		[CompilerGenerated]
		private XYZ yGZZxSXcnvM;

		[CompilerGenerated]
		private XYZ ICUZxWFp7Tv;

		[CompilerGenerated]
		private Reference uBfZx8r0OLg;

		[CompilerGenerated]
		private Reference UZOZx53c9SN;

		private static object mVdHK4XR2NtMaL305DYj;

		public XYZ WorldOrigin
		{
			[CompilerGenerated]
			get
			{
				return yGZZxSXcnvM;
			}
			[CompilerGenerated]
			set
			{
				yGZZxSXcnvM = value;
			}
		}

		public XYZ WorldNormal
		{
			[CompilerGenerated]
			get
			{
				return ICUZxWFp7Tv;
			}
			[CompilerGenerated]
			set
			{
				ICUZxWFp7Tv = value;
			}
		}

		public Reference InstanceRef
		{
			[CompilerGenerated]
			get
			{
				return uBfZx8r0OLg;
			}
			[CompilerGenerated]
			set
			{
				uBfZx8r0OLg = value;
			}
		}

		public Reference RawRef
		{
			[CompilerGenerated]
			get
			{
				return UZOZx53c9SN;
			}
			[CompilerGenerated]
			set
			{
				UZOZx53c9SN = value;
			}
		}

		internal static bool jEfZFkXRf3aoFMwnSxJW()
		{
			return mVdHK4XR2NtMaL305DYj == null;
		}
	}

	private readonly Document hiiHGIZNxbP;

	[CompilerGenerated]
	private readonly ObservableCollection<SecondaryAltSecondaryBeamDetailingViewModel> kLsHGybQ3LN = new ObservableCollection<SecondaryAltSecondaryBeamDetailingViewModel>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> AVSHGSbTpi2 = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarHookType> LNLHGWU5pM9 = new ObservableCollection<RebarHookType>();

	private object bW7HG8Gvv7Y;

	[CompilerGenerated]
	private List<SecondaryAltSecondaryBeamDetailingViewModel> K3WHG5Kodge = new List<SecondaryAltSecondaryBeamDetailingViewModel>();

	private double TyNHGuL8oTU = 25.0;

	private int WflHG1V6UMG = 2;

	private string vnaHG7ZcJcb = "D12";

	private double sh4HGOinpBs = 40.0;

	private int RllHGqZ4oT0 = 2;

	private string y1ZHGguONGk = "D12";

	private string sYBHGaDrsQt = "D6";

	private double HwgHGKxq0nf = 150.0;

	private double fY0HGEoQ7ad = 50.0;

	[CompilerGenerated]
	private readonly ObservableCollection<RebarHookType> Np4HG40KnWF = new ObservableCollection<RebarHookType>();

	private RebarHookType ucqHGoMRwbY;

	private RebarHookType XhaHGkx8LmV;

	private bool KC9HGAPa8ai = true;

	private string COlHGFktDF4 = "";

	[CompilerGenerated]
	private readonly ObservableCollection<string> TplHGYMeJ5G = new ObservableCollection<string>();

	private string DdaHGdK3pAs = "X";

	private string pn9HGpBTUSW = "Y";

	private string ac4HGtf48pw = "Other";

	private string WdcHGz8GMGh = "(Không gán)";

	[CompilerGenerated]
	private readonly ObservableCollection<SheetOption> ikqHhVFwdPi = new ObservableCollection<SheetOption>();

	private SheetOption CmNHhnaYIKH;

	private bool tmGHhsoNVYK = true;

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> dcAHhHrNRbX = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarDotVisual> BZVHhUXSIJH = new ObservableCollection<RebarDotVisual>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> RwWHhLtsaSs = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> asRHhCCKel8 = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> s9YHhit8VYb = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private readonly ICommand s0nHheoAOvM;

	[CompilerGenerated]
	private readonly ICommand p3SHhl9FYJS;

	[CompilerGenerated]
	private readonly ICommand e9fHhMUIyIH;

	[CompilerGenerated]
	private readonly ICommand gAEHh9M6fuM;

	[CompilerGenerated]
	private readonly ICommand WYkHhxbonqC;

	[CompilerGenerated]
	private readonly ICommand mXgHhmLti9R;

	[CompilerGenerated]
	private readonly ICommand MseHhjtkqaE;

	[CompilerGenerated]
	private readonly ICommand yQBHhNan0jW;

	[CompilerGenerated]
	private readonly ICommand NWUHhcjFByL;

	private Dictionary<string, Color> lFAHhTMChCs = new Dictionary<string, Color>();

	private Random okRHh3Xhjn4 = new Random();

	private Rebar XbjHhZU6Q21;

	internal static object tqJPS5wjyiEleQdItTrT;

	public ObservableCollection<SecondaryAltSecondaryBeamDetailingViewModel> BeamList
	{
		[CompilerGenerated]
		get
		{
			return kLsHGybQ3LN;
		}
	}

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return AVSHGSbTpi2;
		}
	}

	public ObservableCollection<RebarHookType> AllHookTypes
	{
		[CompilerGenerated]
		get
		{
			return LNLHGWU5pM9;
		}
	}

	public SecondaryAltSecondaryBeamDetailingViewModel SelectedBeam
	{
		get
		{
			return (SecondaryAltSecondaryBeamDetailingViewModel)bW7HG8Gvv7Y;
		}
		set
		{
			if (bW7HG8Gvv7Y != null)
			{
				((ObservableObject)bW7HG8Gvv7Y).PropertyChanged -= sfxHBcn8ZAQ;
			}
			bW7HG8Gvv7Y = value;
			if (bW7HG8Gvv7Y != null)
			{
				((ObservableObject)bW7HG8Gvv7Y).PropertyChanged += sfxHBcn8ZAQ;
			}
			OnPropertyChanged("SelectedBeam");
			if (bW7HG8Gvv7Y != null)
			{
				if (!string.IsNullOrEmpty(((SecondaryAltSecondaryBeamDetailingViewModel)bW7HG8Gvv7Y).SelectedClosedHookName))
				{
					RebarHookType rebarHookType = StirrupHookTypes.FirstOrDefault((RebarHookType rebarHookType_2) => rebarHookType_2.Name == ((SecondaryAltSecondaryBeamDetailingViewModel)bW7HG8Gvv7Y).SelectedClosedHookName);
					if (rebarHookType != null)
					{
						ucqHGoMRwbY = rebarHookType;
					}
				}
				if (!string.IsNullOrEmpty(((SecondaryAltSecondaryBeamDetailingViewModel)bW7HG8Gvv7Y).SelectedCHookName))
				{
					RebarHookType rebarHookType2 = StirrupHookTypes.FirstOrDefault((RebarHookType rebarHookType_2) => rebarHookType_2.Name == ((SecondaryAltSecondaryBeamDetailingViewModel)bW7HG8Gvv7Y).SelectedCHookName);
					if (rebarHookType2 != null)
					{
						XhaHGkx8LmV = rebarHookType2;
					}
				}
				OnPropertyChanged("SelectedClosedStirrupHook");
				OnPropertyChanged("SelectedCTieHook");
			}
			FT5HBDuoFJT();
		}
	}

	public List<SecondaryAltSecondaryBeamDetailingViewModel> DataGridSelectedItems
	{
		[CompilerGenerated]
		get
		{
			return K3WHG5Kodge;
		}
		[CompilerGenerated]
		set
		{
			K3WHG5Kodge = value;
		}
	}

	public double Cover
	{
		get
		{
			return TyNHGuL8oTU;
		}
		set
		{
			TyNHGuL8oTU = value;
			OnPropertyChanged("Cover");
			FT5HBDuoFJT();
		}
	}

	public int DefaultTopQuantity
	{
		get
		{
			return WflHG1V6UMG;
		}
		set
		{
			WflHG1V6UMG = value;
			OnPropertyChanged("DefaultTopQuantity");
			FT5HBDuoFJT();
		}
	}

	public string DefaultTopDiameter
	{
		get
		{
			return vnaHG7ZcJcb;
		}
		set
		{
			vnaHG7ZcJcb = value;
			OnPropertyChanged("DefaultTopDiameter");
			FT5HBDuoFJT();
		}
	}

	public double TopAnchorMultiplier
	{
		get
		{
			return sh4HGOinpBs;
		}
		set
		{
			sh4HGOinpBs = value;
			OnPropertyChanged("TopAnchorMultiplier");
			FT5HBDuoFJT();
		}
	}

	public int DefaultBottomQuantity
	{
		get
		{
			return RllHGqZ4oT0;
		}
		set
		{
			RllHGqZ4oT0 = value;
			OnPropertyChanged("DefaultBottomQuantity");
			FT5HBDuoFJT();
		}
	}

	public string DefaultBottomDiameter
	{
		get
		{
			return y1ZHGguONGk;
		}
		set
		{
			y1ZHGguONGk = value;
			OnPropertyChanged("DefaultBottomDiameter");
			FT5HBDuoFJT();
		}
	}

	public string DefaultStirrupDiameter
	{
		get
		{
			return sYBHGaDrsQt;
		}
		set
		{
			sYBHGaDrsQt = value;
			OnPropertyChanged("DefaultStirrupDiameter");
			FT5HBDuoFJT();
		}
	}

	public double DefaultStirrupSpacing
	{
		get
		{
			return HwgHGKxq0nf;
		}
		set
		{
			HwgHGKxq0nf = value;
			OnPropertyChanged("DefaultStirrupSpacing");
			FT5HBDuoFJT();
		}
	}

	public double StirrupOffset
	{
		get
		{
			return fY0HGEoQ7ad;
		}
		set
		{
			fY0HGEoQ7ad = value;
			OnPropertyChanged("StirrupOffset");
			FT5HBDuoFJT();
		}
	}

	public ObservableCollection<RebarHookType> StirrupHookTypes
	{
		[CompilerGenerated]
		get
		{
			return Np4HG40KnWF;
		}
	}

	public RebarHookType SelectedClosedStirrupHook
	{
		get
		{
			return ucqHGoMRwbY;
		}
		set
		{
			ucqHGoMRwbY = value;
			OnPropertyChanged("SelectedClosedStirrupHook");
			if (SelectedBeam != null && value != null)
			{
				SelectedBeam.SelectedClosedHookName = value.Name;
			}
		}
	}

	public RebarHookType SelectedCTieHook
	{
		get
		{
			return XhaHGkx8LmV;
		}
		set
		{
			XhaHGkx8LmV = value;
			OnPropertyChanged("SelectedCTieHook");
			if (SelectedBeam != null && value != null)
			{
				SelectedBeam.SelectedCHookName = value.Name;
			}
		}
	}

	public bool AssignHostMarkToPartition
	{
		get
		{
			return KC9HGAPa8ai;
		}
		set
		{
			KC9HGAPa8ai = value;
			OnPropertyChanged("AssignHostMarkToPartition");
		}
	}

	public string CommentText
	{
		get
		{
			return COlHGFktDF4;
		}
		set
		{
			COlHGFktDF4 = value;
			OnPropertyChanged("CommentText");
		}
	}

	public ObservableCollection<string> RebarParameterList
	{
		[CompilerGenerated]
		get
		{
			return TplHGYMeJ5G;
		}
	}

	public string DirectionXText
	{
		get
		{
			return DdaHGdK3pAs;
		}
		set
		{
			DdaHGdK3pAs = value;
			OnPropertyChanged("DirectionXText");
		}
	}

	public string DirectionYText
	{
		get
		{
			return pn9HGpBTUSW;
		}
		set
		{
			pn9HGpBTUSW = value;
			OnPropertyChanged("DirectionYText");
		}
	}

	public string DirectionOtherText
	{
		get
		{
			return ac4HGtf48pw;
		}
		set
		{
			ac4HGtf48pw = value;
			OnPropertyChanged("DirectionOtherText");
		}
	}

	public string SelectedDirectionParameter
	{
		get
		{
			return WdcHGz8GMGh;
		}
		set
		{
			WdcHGz8GMGh = value;
			OnPropertyChanged("SelectedDirectionParameter");
		}
	}

	public ObservableCollection<SheetOption> AvailableSheets
	{
		[CompilerGenerated]
		get
		{
			return ikqHhVFwdPi;
		}
	}

	public SheetOption SelectedSheet
	{
		get
		{
			return CmNHhnaYIKH;
		}
		set
		{
			CmNHhnaYIKH = value;
			OnPropertyChanged("SelectedSheet");
		}
	}

	public bool Create3DRebarOnDraftingView
	{
		get
		{
			return tmGHhsoNVYK;
		}
		set
		{
			tmGHhsoNVYK = value;
			OnPropertyChanged("Create3DRebarOnDraftingView");
		}
	}

	public ObservableCollection<PreviewLineItem> SectionLines
	{
		[CompilerGenerated]
		get
		{
			return dcAHhHrNRbX;
		}
	}

	public ObservableCollection<RebarDotVisual> SectionDots
	{
		[CompilerGenerated]
		get
		{
			return BZVHhUXSIJH;
		}
	}

	public ObservableCollection<PreviewTextItem> SectionTexts
	{
		[CompilerGenerated]
		get
		{
			return RwWHhLtsaSs;
		}
	}

	public ObservableCollection<PreviewLineItem> ElevationLines
	{
		[CompilerGenerated]
		get
		{
			return asRHhCCKel8;
		}
	}

	public ObservableCollection<PreviewTextItem> ElevationTexts
	{
		[CompilerGenerated]
		get
		{
			return s9YHhit8VYb;
		}
	}

	public ICommand SelectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return s0nHheoAOvM;
		}
	}

	public ICommand DeselectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return p3SHhl9FYJS;
		}
	}

	public ICommand ApplyToAllCommand
	{
		[CompilerGenerated]
		get
		{
			return e9fHhMUIyIH;
		}
	}

	public ICommand CreateRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return gAEHh9M6fuM;
		}
	}

	public ICommand OpenMcnSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return WYkHhxbonqC;
		}
	}

	public ICommand CreateMcnRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return mXgHhmLti9R;
		}
	}

	public ICommand CreateDraftingViewCommand
	{
		[CompilerGenerated]
		get
		{
			return MseHhjtkqaE;
		}
	}

	public ICommand RemoveSelectedBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return yQBHhNan0jW;
		}
	}

	public ICommand ApplyToSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return NWUHhcjFByL;
		}
	}

	private void sfxHBcn8ZAQ(object sender, PropertyChangedEventArgs e)
	{
		if (e != null && !string.IsNullOrEmpty(e.PropertyName) && (e.PropertyName == "TopQuantity" || e.PropertyName == "TopDiameter" || e.PropertyName == "BottomQuantity" || e.PropertyName == "BottomDiameter" || e.PropertyName == "StirrupDiameter" || e.PropertyName == "StirrupSpacing" || e.PropertyName == "Mark" || e.PropertyName == "Width" || e.PropertyName == "Height"))
		{
			FT5HBDuoFJT();
		}
	}

	public SecondaryBeamDetailingViewModel(Document document_1, List<SecondaryAltSecondaryBeamDetailingViewModel> list_1)
	{
		hiiHGIZNxbP = document_1;
		foreach (string item in (from RebarBarType x in new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType))
			select x.Name into x
			orderby x
			select x).ToList())
		{
			BarDiameters.Add(item);
		}
		List<RebarHookType> list = (from RebarHookType x in new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType))
			orderby x.Name
			select x).ToList();
		foreach (RebarHookType item2 in list)
		{
			AllHookTypes.Add(item2);
		}
		List<RebarHookType> list2 = list.Where((RebarHookType h) => h.Name.ToLower().Contains("stirrup")).ToList();
		if (list2.Count == 0)
		{
			list2 = list;
		}
		foreach (RebarHookType item3 in list2)
		{
			StirrupHookTypes.Add(item3);
		}
		if (StirrupHookTypes.Count > 0)
		{
			SelectedClosedStirrupHook = StirrupHookTypes.FirstOrDefault((RebarHookType h) => h.Name.Contains("135")) ?? StirrupHookTypes[0];
			SelectedCTieHook = StirrupHookTypes.FirstOrDefault((RebarHookType h) => h.Name.Contains("135")) ?? StirrupHookTypes[0];
		}
		foreach (SecondaryAltSecondaryBeamDetailingViewModel item4 in list_1)
		{
			bool flag = item4.Height < 150.0;
			bool flag2 = item4.Width < 150.0;
			item4.IsShallowBeam = flag;
			if (!flag)
			{
				if (!flag2)
				{
					item4.TopQuantity = WflHG1V6UMG;
					item4.BottomQuantity = RllHGqZ4oT0;
				}
				else
				{
					item4.TopQuantity = 1;
					item4.BottomQuantity = 1;
				}
			}
			else
			{
				item4.TopQuantity = 0;
				item4.BottomQuantity = 2;
			}
			item4.TopDiameter = vnaHG7ZcJcb;
			item4.BottomDiameter = y1ZHGguONGk;
			item4.StirrupDiameter = sYBHGaDrsQt;
			item4.StirrupSpacing = HwgHGKxq0nf;
			if (SelectedClosedStirrupHook != null)
			{
				item4.SelectedClosedHookName = SelectedClosedStirrupHook.Name;
			}
			if (SelectedCTieHook != null)
			{
				item4.SelectedCHookName = SelectedCTieHook.Name;
			}
			BeamList.Add(item4);
		}
		if (BeamList.Count > 0)
		{
			SelectedBeam = BeamList[0];
		}
		s0nHheoAOvM = new BeamRelayCommand((object object_3) =>
		{
			ox5HB3cpfT3();
		});
		p3SHhl9FYJS = new BeamRelayCommand((object object_3) =>
		{
			EEnHBZZH5f9();
		});
		e9fHhMUIyIH = new BeamRelayCommand((object object_3) =>
		{
			rE7HBPWRVJ1();
		});
		gAEHh9M6fuM = new BeamRelayCommand((object object_3) =>
		{
			CreateReinforcement();
			(object_3 as Window)?.Close();
		});
		WYkHhxbonqC = new BeamRelayCommand((object object_3) =>
		{
			n6WHB2x8Rbh(object_3 as Window);
		});
		mXgHhmLti9R = new BeamRelayCommand((object object_3) =>
		{
			r8CHByQahex(object_3 as Window);
		});
		MseHhjtkqaE = new BeamRelayCommand((object object_3) =>
		{
			LVgHB4Vm6Cg(object_3 as Window);
		});
		yQBHhNan0jW = new BeamRelayCommand((object object_3) =>
		{
			yfKHBRggytU();
		});
		NWUHhcjFByL = new BeamRelayCommand((object object_3) =>
		{
			kDrHBJYhycn();
		});
		xV1HGxlyrPA();
		yw6HBTs8AiG();
		FT5HBDuoFJT();
	}

	private void yw6HBTs8AiG()
	{
		AvailableSheets.Clear();
		SheetOption sheetOption2 = new SheetOption
		{
			SheetId = ElementId.InvalidElementId,
			DisplayName = "<Không chèn Sheet>"
		};
		AvailableSheets.Add(sheetOption2);
		SheetOption selectedSheet = sheetOption2;
		ElementId elementId = ((hiiHGIZNxbP?.ActiveView is ViewSheet viewSheet) ? viewSheet.Id : ElementId.InvalidElementId);
		try
		{
			if (hiiHGIZNxbP != null)
			{
				foreach (ViewSheet item in (from ViewSheet s in new FilteredElementCollector(hiiHGIZNxbP).OfClass(typeof(ViewSheet))
					where s != null && !s.IsTemplate && !s.IsPlaceholder
					orderby s.SheetNumber
					select s).ToList())
				{
					SheetOption sheetOption3 = new SheetOption
					{
						SheetId = item.Id,
						DisplayName = item.SheetNumber + " - " + item.Name
					};
					AvailableSheets.Add(sheetOption3);
					if (elementId != ElementId.InvalidElementId && item.Id == elementId)
					{
						selectedSheet = sheetOption3;
					}
				}
			}
		}
		catch
		{
		}
		SelectedSheet = selectedSheet;
	}

	private void ox5HB3cpfT3()
	{
		foreach (SecondaryAltSecondaryBeamDetailingViewModel beam in BeamList)
		{
			beam.IsSelected = true;
		}
	}

	private void EEnHBZZH5f9()
	{
		foreach (SecondaryAltSecondaryBeamDetailingViewModel beam in BeamList)
		{
			beam.IsSelected = false;
		}
	}

	private void rE7HBPWRVJ1()
	{
		if (SelectedBeam == null)
		{
			return;
		}
		foreach (SecondaryAltSecondaryBeamDetailingViewModel beam in BeamList)
		{
			if (beam != SelectedBeam)
			{
				beam.TopQuantity = SelectedBeam.TopQuantity;
				beam.BottomQuantity = SelectedBeam.BottomQuantity;
				beam.TopDiameter = SelectedBeam.TopDiameter;
				beam.BottomDiameter = SelectedBeam.BottomDiameter;
				beam.StirrupDiameter = SelectedBeam.StirrupDiameter;
				beam.StirrupSpacing = SelectedBeam.StirrupSpacing;
				beam.SelectedClosedHookName = SelectedBeam.SelectedClosedHookName;
				beam.SelectedCHookName = SelectedBeam.SelectedCHookName;
			}
		}
		FT5HBDuoFJT();
	}

	private void yfKHBRggytU()
	{
		List<SecondaryAltSecondaryBeamDetailingViewModel> list = new List<SecondaryAltSecondaryBeamDetailingViewModel>();
		if (DataGridSelectedItems == null || DataGridSelectedItems.Count <= 0)
		{
			if (SelectedBeam != null)
			{
				list.Add(SelectedBeam);
			}
		}
		else
		{
			list.AddRange(DataGridSelectedItems);
		}
		foreach (SecondaryAltSecondaryBeamDetailingViewModel item in list.Distinct())
		{
			BeamList.Remove(item);
		}
		DataGridSelectedItems.Clear();
		if (BeamList.Count <= 0)
		{
			SelectedBeam = null;
		}
		else
		{
			SelectedBeam = BeamList[0];
		}
		FT5HBDuoFJT();
	}

	private void kDrHBJYhycn()
	{
		if (SelectedBeam == null)
		{
			return;
		}
		List<SecondaryAltSecondaryBeamDetailingViewModel> list = new List<SecondaryAltSecondaryBeamDetailingViewModel>();
		if (DataGridSelectedItems != null && DataGridSelectedItems.Count > 0)
		{
			list = DataGridSelectedItems.Where((SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0) => secondaryAltSecondaryBeamDetailingViewModel_0 != SelectedBeam).ToList();
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (SecondaryAltSecondaryBeamDetailingViewModel item in list)
		{
			item.TopQuantity = SelectedBeam.TopQuantity;
			item.BottomQuantity = SelectedBeam.BottomQuantity;
			item.TopDiameter = SelectedBeam.TopDiameter;
			item.BottomDiameter = SelectedBeam.BottomDiameter;
			item.StirrupDiameter = SelectedBeam.StirrupDiameter;
			item.StirrupSpacing = SelectedBeam.StirrupSpacing;
			item.SelectedClosedHookName = SelectedBeam.SelectedClosedHookName;
			item.SelectedCHookName = SelectedBeam.SelectedCHookName;
		}
		FT5HBDuoFJT();
	}

	private void FT5HBDuoFJT()
	{
		EMcHBvQ5JCy();
		fVGHBrhEpFA();
		OnPropertyChanged("SectionLines");
		OnPropertyChanged("SectionDots");
		OnPropertyChanged("SectionTexts");
		OnPropertyChanged("ElevationLines");
		OnPropertyChanged("ElevationTexts");
	}

	private string PlTHBbMdJ7O(SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0)
	{
		if (secondaryAltSecondaryBeamDetailingViewModel_0 == null)
		{
			return "DP";
		}
		if (!string.IsNullOrWhiteSpace(secondaryAltSecondaryBeamDetailingViewModel_0.Mark))
		{
			return secondaryAltSecondaryBeamDetailingViewModel_0.Mark.Trim();
		}
		if (string.IsNullOrWhiteSpace(secondaryAltSecondaryBeamDetailingViewModel_0.TypeName))
		{
			return "DP";
		}
		return secondaryAltSecondaryBeamDetailingViewModel_0.TypeName.Trim();
	}

	private void EMcHBvQ5JCy()
	{
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b73: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3f: Unknown result type (might be due to invalid IL or missing references)
		SectionLines.Clear();
		SectionTexts.Clear();
		SectionDots.Clear();
		if (SelectedBeam == null)
		{
			return;
		}
		SecondaryAltSecondaryBeamDetailingViewModel selectedBeam = SelectedBeam;
		double num = ((selectedBeam.Width <= 0.0) ? 220.0 : selectedBeam.Width);
		double num2 = ((selectedBeam.Height <= 0.0) ? 300.0 : selectedBeam.Height);
		double num3 = 115.0;
		double num4 = 118.0;
		double num5 = Math.Min(num3 / num, num4 / num2);
		if (!(num5 > 0.0))
		{
			num5 = 0.5;
		}
		double num6 = Math.Max(42.0, num * num5);
		double num7 = Math.Max(48.0, num2 * num5);
		double num8 = 64.0 + (num3 - num6) * 0.5;
		double num9 = 32.0 + (num4 - num7) * 0.5;
		qQUHGNHwNEZ(num8, num9, num6, num7, "#CBD5E1", 1.6, SectionLines);
		double num10 = DfNHGmjBiey(selectedBeam.StirrupDiameter);
		double num11 = DfNHGmjBiey(selectedBeam.TopDiameter);
		double num12 = DfNHGmjBiey(selectedBeam.BottomDiameter);
		double num13 = Math.Max(5.0, Math.Min(14.0, Cover * num5));
		double num14 = Math.Max(2.0, num10 * num5);
		double num15 = num8 + num13;
		double num16 = num8 + num6 - num13;
		double num17 = num9 + num13;
		double num18 = num9 + num7 - num13;
		double num19 = Math.Max(8.0, num16 - num15);
		double num20 = Math.Max(8.0, num18 - num17);
		bool num21 = selectedBeam.IsShallowBeam || selectedBeam.Height < 150.0;
		bool flag = selectedBeam.Width < 150.0;
		int num22 = Math.Max(0, selectedBeam.TopQuantity);
		int num23 = Math.Max(0, selectedBeam.BottomQuantity);
		double num24 = Math.Max(6.5, Math.Min(13.0, num11 * num5));
		double num25 = Math.Max(6.5, Math.Min(13.0, num12 * num5));
		List<Point> list = new List<Point>();
		List<Point> list2 = new List<Point>();
		Point val = new Point(num16, num9 + num7 * 0.5);
		if (num21)
		{
			double num26 = num25 * 0.5;
			double num27 = Math.Max(1.0, num14 * 0.5);
			double num28 = num26 + num27;
			double num29 = num17 + num20 / 2.0;
			int num30 = ((num23 <= 0) ? 2 : num23);
			double num31 = Math.Max(4.0, num19 - 2.0 * num28);
			double num32 = ((num30 <= 1) ? 0.0 : (num31 / (double)(num30 - 1)));
			for (int i = 0; i < num30; i++)
			{
				double num33 = ((num30 != 1) ? (num15 + num28 + (double)i * num32) : ((num15 + num16) / 2.0));
				list2.Add(new Point(num33, num29));
				SectionDots.Add(new RebarDotVisual
				{
					X = num33 - num25 / 2.0,
					Y = num29 - num25 / 2.0,
					Diameter = num25,
					Fill = "#38BDF8",
					Stroke = "#0284C7"
				});
			}
			if (list2.Count < 2)
			{
				SectionLines.Add(new PreviewLineItem
				{
					X1 = num15,
					Y1 = num29,
					X2 = num16,
					Y2 = num29,
					Stroke = "#22C55E",
					Thickness = 1.8
				});
				val = new Point(num16, num29);
			}
			else
			{
				Point val2 = list2[0];
				double x = val2.X;
				val2 = list2[list2.Count - 1];
				double x2 = val2.X;
				double double_ = Math.Max(7.0, Math.Min((x2 - x) * 0.28, 16.0 * num5));
				FWmHBh0nsKN(x, x2, num29, num28, double_);
				val = new Point(0.5 * (x + x2), num29 - num28);
			}
			if (num22 > 0)
			{
				double num34 = num24 * 0.5 + num27;
				double num35 = num17 + num34;
				double num36 = Math.Max(4.0, num19 - 2.0 * num34);
				double num37 = ((num22 <= 1) ? 0.0 : (num36 / (double)(num22 - 1)));
				for (int j = 0; j < num22; j++)
				{
					double num38 = ((num22 != 1) ? (num15 + num34 + (double)j * num37) : ((num15 + num16) / 2.0));
					list.Add(new Point(num38, num35));
					SectionDots.Add(new RebarDotVisual
					{
						X = num38 - num24 / 2.0,
						Y = num35 - num24 / 2.0,
						Diameter = num24,
						Fill = "#38BDF8",
						Stroke = "#0284C7"
					});
				}
			}
		}
		else if (flag || (num22 <= 1 && num23 <= 1))
		{
			double num39 = Math.Max(num24, num25) * 0.5;
			double num40 = Math.Max(1.0, num14 * 0.5);
			double num41 = num39 + num40;
			double num42 = num15 + num19 / 2.0;
			double num43 = num17 + num41;
			double num44 = num18 - num41;
			if (num22 > 0)
			{
				list.Add(new Point(num42, num43));
				SectionDots.Add(new RebarDotVisual
				{
					X = num42 - num24 / 2.0,
					Y = num43 - num24 / 2.0,
					Diameter = num24,
					Fill = "#38BDF8",
					Stroke = "#0284C7"
				});
			}
			if (num23 > 0)
			{
				list2.Add(new Point(num42, num44));
				SectionDots.Add(new RebarDotVisual
				{
					X = num42 - num25 / 2.0,
					Y = num44 - num25 / 2.0,
					Diameter = num25,
					Fill = "#38BDF8",
					Stroke = "#0284C7"
				});
			}
			double double_2 = Math.Max(7.0, Math.Min((num44 - num43) * 0.25, 16.0 * num5));
			Md9HBGdOD1P(num42, num43, num44, num41, double_2);
			val = new Point(num42 - num41, 0.5 * (num43 + num44));
		}
		else
		{
			double num45 = num24 * 0.5;
			double num46 = num25 * 0.5;
			double num47 = Math.Max(1.0, num14 * 0.5);
			double num48 = num45 + num47;
			double num49 = num46 + num47;
			double num50 = Math.Max(3.5, Math.Min(0.5 * (num48 + num49), Math.Min(num19, num20) * 0.25));
			double double_3 = Math.Max(8.5, Math.Min(Math.Max(48.0, 6.5 * num10) * num5, Math.Min(num19, num20) * 0.34));
			Y4VHBBpV1Xy(num15, num17, num16, num18, num50, double_3);
			if (num22 > 0)
			{
				double num51 = num17 + num50;
				double num52 = Math.Max(4.0, num19 - 2.0 * num50);
				double num53 = ((num22 <= 1) ? 0.0 : (num52 / (double)(num22 - 1)));
				for (int k = 0; k < num22; k++)
				{
					double num54 = ((num22 != 1) ? (num15 + num50 + (double)k * num53) : ((num15 + num16) / 2.0));
					list.Add(new Point(num54, num51));
					SectionDots.Add(new RebarDotVisual
					{
						X = num54 - num24 / 2.0,
						Y = num51 - num24 / 2.0,
						Diameter = num24,
						Fill = "#38BDF8",
						Stroke = "#0284C7"
					});
				}
			}
			if (num23 > 0)
			{
				double num55 = num18 - num50;
				double num56 = Math.Max(4.0, num19 - 2.0 * num50);
				double num57 = ((num23 <= 1) ? 0.0 : (num56 / (double)(num23 - 1)));
				for (int l = 0; l < num23; l++)
				{
					double num58 = ((num23 != 1) ? (num15 + num50 + (double)l * num57) : ((num15 + num16) / 2.0));
					list2.Add(new Point(num58, num55));
					SectionDots.Add(new RebarDotVisual
					{
						X = num58 - num25 / 2.0,
						Y = num55 - num25 / 2.0,
						Diameter = num25,
						Fill = "#38BDF8",
						Stroke = "#0284C7"
					});
				}
			}
			val = new Point(num16, num9 + num7 * 0.5);
		}
		double double_4 = num9 - 18.0;
		double num59 = num9 + num7 + 18.0;
		double double_5 = num8 - 20.0;
		ar0HG35X0he(num9, num9 + num7, num8, double_5, $"{num2:F0}", SectionLines, SectionTexts, bool_2: false);
		double num60 = num59 + 20.0;
		qakHGT85Wcl(num8, num8 + num6, num59 + 3.0, num60, $"{num:F0}", SectionLines, SectionTexts);
		double num61 = num8 + num6 + 16.0;
		double num62 = num61 + 54.0;
		double num63 = 8.5;
		double double_6 = num62 + num63;
		if (list.Count > 0)
		{
			VYBHB6YVkPQ(list, double_4, num61, num62, double_6, num63, $"{num22}Ø{num11:F0}", "1", "#38BDF8", bool_2: true, num24);
		}
		double double_7 = num9 + num7 * 0.5;
		string string_ = ((list.Count <= 0) ? "2" : "3");
		VYBHB6YVkPQ(new List<Point> { val }, double_7, num61, num62, double_6, num63, $"Ø{num10:F0}a{selectedBeam.StirrupSpacing:F0}", string_, "#22C55E", bool_2: false, 0.0);
		if (list2.Count > 0)
		{
			string string_2 = ((list.Count > 0) ? "2" : "1");
			VYBHB6YVkPQ(list2, num59, num61, num62, double_6, num63, $"{num23}Ø{num12:F0}", string_2, "#38BDF8", bool_2: true, num25);
		}
		string text = PlTHBbMdJ7O(selectedBeam);
		string text2 = "CHI TIẾT DẦM " + text;
		double num64 = num8 + num6 * 0.5 + 18.0;
		double num65 = num60 + 14.0;
		double num66 = Math.Max(78.0, (double)text2.Length * 6.4);
		double num67 = Math.Max(8.0, num64 - num66 * 0.5);
		SectionTexts.Add(new PreviewTextItem
		{
			X = num67,
			Y = num65,
			Text = text2,
			Color = "#FACC15",
			FontSize = 11.5
		});
		SectionLines.Add(new PreviewLineItem
		{
			X1 = num67,
			Y1 = num65 + 15.0,
			X2 = num67 + num66,
			Y2 = num65 + 15.0,
			Stroke = "#FACC15",
			Thickness = 1.2
		});
		string text3 = $"({num:F0}x{num2:F0}) - L={selectedBeam.Length:F0} - TL 1:20";
		double x3 = Math.Max(8.0, num64 - (double)text3.Length * 2.9);
		SectionTexts.Add(new PreviewTextItem
		{
			X = x3,
			Y = num65 + 18.0,
			Text = text3,
			Color = "#94A3B8",
			FontSize = 9.5
		});
	}

	private void Y4VHBBpV1Xy(double double_4, double double_5, double double_6, double double_7, double double_8, double double_9)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.70710678;
		double num2 = double_6 - double_8;
		double num3 = double_5 + double_8;
		List<Point> list = new List<Point>();
		Point val = new Point(num2 + double_8 * num, num3 + double_8 * num);
		list.Add(new Point(val.X - double_9 * num, val.Y + double_9 * num));
		ucNHBwKq5dM(list, num2, num3, double_8, -45.0, 90.0);
		ucNHBwKq5dM(list, double_4 + double_8, double_5 + double_8, double_8, 90.0, 180.0);
		ucNHBwKq5dM(list, double_4 + double_8, double_7 - double_8, double_8, 180.0, 270.0);
		ucNHBwKq5dM(list, double_6 - double_8, double_7 - double_8, double_8, 270.0, 360.0);
		ucNHBwKq5dM(list, num2, num3, double_8, 0.0, 135.0);
		Point val2 = new Point(num2 - double_8 * num, num3 - double_8 * num);
		list.Add(new Point(val2.X - double_9 * num, val2.Y + double_9 * num));
		DccHBQOE3Sp(list, "#22C55E", 1.75);
	}

	private void Md9HBGdOD1P(double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.70710678;
		List<Point> list = new List<Point>();
		Point val = new Point(double_4 + double_7 * num, double_6 + double_7 * num);
		list.Add(new Point(val.X + double_8 * num, val.Y - double_8 * num));
		ucNHBwKq5dM(list, double_4, double_6, double_7, 315.0, 180.0);
		ucNHBwKq5dM(list, double_4, double_5, double_7, 180.0, 45.0);
		Point val2 = new Point(double_4 + double_7 * num, double_5 - double_7 * num);
		list.Add(new Point(val2.X + double_8 * num, val2.Y + double_8 * num));
		DccHBQOE3Sp(list, "#22C55E", 1.75);
	}

	private void FWmHBh0nsKN(double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.70710678;
		List<Point> list = new List<Point>();
		Point val = new Point(double_4 - double_7 * num, double_6 + double_7 * num);
		list.Add(new Point(val.X + double_8 * num, val.Y + double_8 * num));
		ucNHBwKq5dM(list, double_4, double_6, double_7, 225.0, 90.0);
		ucNHBwKq5dM(list, double_5, double_6, double_7, 90.0, -45.0);
		Point val2 = new Point(double_5 + double_7 * num, double_6 + double_7 * num);
		list.Add(new Point(val2.X - double_8 * num, val2.Y + double_8 * num));
		DccHBQOE3Sp(list, "#22C55E", 1.75);
	}

	private static void ucNHBwKq5dM(List<Point> list_1, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int num = 6;
		for (int i = 0; i <= num; i++)
		{
			double num2 = (double)i / (double)num;
			double num3 = (double_7 + (double_8 - double_7) * num2) * Math.PI / 180.0;
			list_1.Add(new Point(double_4 + double_6 * Math.Cos(num3), double_5 - double_6 * Math.Sin(num3)));
		}
	}

	private void DccHBQOE3Sp(List<Point> list_1, string string_8, double double_4)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (list_1 == null || list_1.Count < 2)
		{
			return;
		}
		for (int i = 0; i < list_1.Count - 1; i++)
		{
			Point val = list_1[i + 1];
			double x = val.X;
			val = list_1[i];
			if (!(Math.Abs(x - val.X) >= 0.001))
			{
				val = list_1[i + 1];
				double y = val.Y;
				val = list_1[i];
				if (Math.Abs(y - val.Y) < 0.001)
				{
					continue;
				}
			}
			ObservableCollection<PreviewLineItem> sectionLines = SectionLines;
			PreviewLineItem uZJxMEHRKusRO5Oihq12 = new PreviewLineItem();
			val = list_1[i];
			uZJxMEHRKusRO5Oihq12.X1 = val.X;
			val = list_1[i];
			uZJxMEHRKusRO5Oihq12.Y1 = val.Y;
			val = list_1[i + 1];
			uZJxMEHRKusRO5Oihq12.X2 = val.X;
			val = list_1[i + 1];
			uZJxMEHRKusRO5Oihq12.Y2 = val.Y;
			uZJxMEHRKusRO5Oihq12.Stroke = string_8;
			uZJxMEHRKusRO5Oihq12.Thickness = double_4;
			sectionLines.Add(uZJxMEHRKusRO5Oihq12);
		}
	}

	private void VYBHB6YVkPQ(List<Point> list_1, double double_4, double double_5, double double_6, double double_7, double double_8, string string_8, string string_9, string string_10, bool bool_2, double double_9)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (list_1 == null || list_1.Count == 0)
		{
			return;
		}
		double x = list_1.Min((Point p) => p.X);
		double num = 2.8;
		foreach (Point item in list_1)
		{
			Point current = item;
			if (!(Math.Abs(current.Y - double_4) <= 0.5))
			{
				SectionLines.Add(new PreviewLineItem
				{
					X1 = current.X,
					Y1 = current.Y,
					X2 = current.X,
					Y2 = double_4,
					Stroke = "#94A3B8",
					Thickness = 1.0
				});
			}
			if (!bool_2)
			{
				SectionLines.Add(new PreviewLineItem
				{
					X1 = current.X - num,
					Y1 = current.Y + num,
					X2 = current.X + num,
					Y2 = current.Y - num,
					Stroke = "#E2E8F0",
					Thickness = 1.25
				});
			}
		}
		SectionLines.Add(new PreviewLineItem
		{
			X1 = x,
			Y1 = double_4,
			X2 = double_6,
			Y2 = double_4,
			Stroke = "#94A3B8",
			Thickness = 1.1
		});
		SectionTexts.Add(new PreviewTextItem
		{
			X = double_5 + 2.0,
			Y = double_4 - 14.0,
			Text = string_8,
			Color = string_10,
			FontSize = 10.0
		});
		SectionDots.Add(new RebarDotVisual
		{
			X = double_7 - double_8,
			Y = double_4 - double_8,
			Diameter = double_8 * 2.0,
			Fill = "Transparent",
			Stroke = "#FACC15",
			StrokeThickness = 1.35
		});
		SectionTexts.Add(new PreviewTextItem
		{
			X = double_7 - 3.2,
			Y = double_4 - 6.5,
			Text = string_9,
			Color = "#FACC15",
			FontSize = 9.5
		});
	}

	private void fVGHBrhEpFA()
	{
		ElevationLines.Clear();
		ElevationTexts.Clear();
		if (SelectedBeam == null)
		{
			return;
		}
		SecondaryAltSecondaryBeamDetailingViewModel selectedBeam = SelectedBeam;
		double num = 32.0;
		bool flag = selectedBeam.LeftSupport != null && selectedBeam.LeftSupportWidth >= Cover;
		bool flag2 = selectedBeam.RightSupport != null && selectedBeam.RightSupportWidth >= Cover;
		double num2 = (flag ? selectedBeam.LeftSupportWidth : 0.0);
		double num3 = (flag2 ? selectedBeam.RightSupportWidth : 0.0);
		double num4 = (flag ? num2 : 120.0);
		double num5 = ((!flag2) ? 120.0 : num3);
		double num6 = ((selectedBeam.ClearSpan <= 0.0) ? selectedBeam.Length : selectedBeam.ClearSpan);
		if (!(num6 > 0.0))
		{
			num6 = 1000.0;
		}
		double val = num4 + num6 + num5;
		double num7 = (600.0 - 2.0 * num) / Math.Max(1.0, val);
		double num8 = ((!(selectedBeam.Height <= 0.0)) ? selectedBeam.Height : 300.0);
		bool flag3;
		double num9 = ((!(flag3 = selectedBeam.IsShallowBeam || selectedBeam.Height < 150.0)) ? Math.Max(46.0, Math.Min(76.0, num8 * 0.22)) : 36.0);
		double num10 = 44.0;
		double num11 = num10 + num9;
		double num12 = num;
		double num13 = (flag ? Math.Max(28.0, num2 * num7) : Math.Max(16.0, num4 * num7));
		double num14 = (flag2 ? Math.Max(28.0, num3 * num7) : Math.Max(16.0, num5 * num7));
		double num15 = num12 + num13;
		double num16 = Math.Max(80.0, num6 * num7);
		double num17 = num15 + num16;
		double num18 = num17;
		double num19 = num10 - 4.0;
		double num20 = ((!flag3) ? (num11 + 24.0) : (num11 + 38.0));
		double double_ = num20 - num19;
		if (flag)
		{
			qQUHGNHwNEZ(num12, num19, num13, double_, "#64748B", 1.5, ElevationLines);
			string value = (string.IsNullOrWhiteSpace(selectedBeam.LeftSupportName) ? "Gối" : selectedBeam.LeftSupportName);
			ElevationTexts.Add(new PreviewTextItem
			{
				X = num12,
				Y = num19 - 15.0,
				Text = $"{value} (b={num2:F0})",
				Color = "#94A3B8",
				FontSize = 9.5
			});
		}
		else
		{
			ElevationTexts.Add(new PreviewTextItem
			{
				X = Math.Max(4.0, num15 - 48.0),
				Y = num10 - 15.0,
				Text = "Đầu tự do",
				Color = "#64748B",
				FontSize = 9.0
			});
		}
		if (!flag2)
		{
			ElevationTexts.Add(new PreviewTextItem
			{
				X = num17 + 4.0,
				Y = num10 - 15.0,
				Text = "Đầu tự do",
				Color = "#64748B",
				FontSize = 9.0
			});
		}
		else
		{
			qQUHGNHwNEZ(num18, num19, num14, double_, "#64748B", 1.5, ElevationLines);
			string value2 = ((!string.IsNullOrWhiteSpace(selectedBeam.RightSupportName)) ? selectedBeam.RightSupportName : "Gối");
			ElevationTexts.Add(new PreviewTextItem
			{
				X = num18,
				Y = num19 - 15.0,
				Text = $"{value2} (b={num3:F0})",
				Color = "#94A3B8",
				FontSize = 9.5
			});
		}
		qQUHGNHwNEZ(num15, num10, num16, num9, "#94A3B8", 1.5, ElevationLines);
		double num21 = DfNHGmjBiey(selectedBeam.TopDiameter);
		double num22 = DfNHGmjBiey(selectedBeam.BottomDiameter);
		double num23 = num9 / Math.Max(1.0, num8);
		double num24 = (flag3 ? 6.0 : Math.Max(5.0, Math.Min(11.0, Cover * num23)));
		double num25 = num10 + num24;
		double num26 = num11 - num24;
		double num27 = Math.Max(4.0, Cover * num7);
		double num28 = Math.Max(50.0, num8 - 2.0 * Cover);
		double num29 = Math.Max(8.0, (num26 - num25) * 0.76);
		if (!flag3 && selectedBeam.TopQuantity > 0)
		{
			double num30 = TopAnchorMultiplier * num21;
			double num31 = 0.0;
			double num32 = 0.0;
			double num33;
			if (!flag)
			{
				num33 = num15 + num27;
			}
			else
			{
				double num34 = Math.Max(0.0, num2 - Cover);
				if (num30 <= num34)
				{
					num32 = num30;
					num31 = 0.0;
				}
				else
				{
					num32 = num34;
					num31 = Math.Min(num28, num30 - num34);
				}
				double num35 = num32 / Math.Max(1.0, num2) * num13;
				num33 = Math.Max(num12 + 4.0, num15 - num35);
			}
			double num36 = 0.0;
			double num37 = 0.0;
			double num40;
			if (flag2)
			{
				double num38 = Math.Max(0.0, num3 - Cover);
				if (num30 > num38)
				{
					num37 = num38;
					num36 = Math.Min(num28, num30 - num38);
				}
				else
				{
					num37 = num30;
					num36 = 0.0;
				}
				double num39 = num37 / Math.Max(1.0, num3) * num14;
				num40 = Math.Min(num18 + num14 - 4.0, num17 + num39);
			}
			else
			{
				num40 = num17 - num27;
			}
			ElevationLines.Add(new PreviewLineItem
			{
				X1 = num33,
				Y1 = num25,
				X2 = num40,
				Y2 = num25,
				Stroke = "#38BDF8",
				Thickness = 2.4
			});
			if (!(num31 <= 1.0))
			{
				double num41 = Math.Max(8.0, Math.Min(num29, num31 / num28 * num29));
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num33,
					Y1 = num25,
					X2 = num33,
					Y2 = num25 + num41,
					Stroke = "#38BDF8",
					Thickness = 2.4
				});
			}
			if (!(num36 <= 1.0))
			{
				double num42 = Math.Max(8.0, Math.Min(num29, num36 / num28 * num29));
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num40,
					Y1 = num25,
					X2 = num40,
					Y2 = num25 + num42,
					Stroke = "#38BDF8",
					Thickness = 2.4
				});
			}
			ElevationTexts.Add(new PreviewTextItem
			{
				X = (num15 + num17) / 2.0 - 22.0,
				Y = num25 - 14.0,
				Text = $"{selectedBeam.TopQuantity}{selectedBeam.TopDiameter}",
				Color = "#38BDF8",
				FontSize = 10.0
			});
		}
		if (selectedBeam.BottomQuantity > 0)
		{
			double val2 = Math.Max(15.0 * num22, 150.0);
			double x;
			if (flag)
			{
				double num43 = Math.Min(val2, Math.Max(0.0, num2 - Cover)) / Math.Max(1.0, num2) * num13;
				x = Math.Max(num12 + 6.0, num15 - num43);
			}
			else
			{
				x = num15 + num27;
			}
			double x2;
			if (!flag2)
			{
				x2 = num17 - num27;
			}
			else
			{
				double num44 = Math.Min(val2, Math.Max(0.0, num3 - Cover)) / Math.Max(1.0, num3) * num14;
				x2 = Math.Min(num18 + num14 - 6.0, num17 + num44);
			}
			ElevationLines.Add(new PreviewLineItem
			{
				X1 = x,
				Y1 = num26,
				X2 = x2,
				Y2 = num26,
				Stroke = "#38BDF8",
				Thickness = 2.4
			});
			ElevationTexts.Add(new PreviewTextItem
			{
				X = (num15 + num17) / 2.0 - 22.0,
				Y = num26 + 3.0,
				Text = $"{selectedBeam.BottomQuantity}{selectedBeam.BottomDiameter}",
				Color = "#38BDF8",
				FontSize = 10.0
			});
		}
		double val3 = ((selectedBeam.StirrupSpacing <= 0.0) ? 150.0 : selectedBeam.StirrupSpacing);
		double num45 = num15 + Math.Max(6.0, StirrupOffset * num7);
		double num46 = num17 - Math.Max(6.0, StirrupOffset * num7);
		double num47 = Math.Max(10.0, num46 - num45);
		int num48 = (int)(num6 / Math.Max(50.0, val3));
		if (num48 < 1)
		{
			num48 = 1;
		}
		if (num48 > 24)
		{
			num48 = 24;
		}
		double num49 = num47 / (double)num48;
		bool flag4;
		double num50 = ((flag4 = flag3 || selectedBeam.TopQuantity <= 0) ? (num26 - 7.0) : (num25 - 2.0));
		double y = (flag4 ? (num11 - 2.0) : (num26 + 2.0));
		for (int i = 0; i <= num48; i++)
		{
			double num51 = num45 + (double)i * num49;
			ElevationLines.Add(new PreviewLineItem
			{
				X1 = num51,
				Y1 = num50,
				X2 = num51,
				Y2 = y,
				Stroke = "#22C55E",
				Thickness = ((!flag4) ? 1.5 : 2.0)
			});
			if (flag4)
			{
				ElevationLines.Add(new PreviewLineItem
				{
					X1 = num51 - 2.5,
					Y1 = num50,
					X2 = num51 + 2.5,
					Y2 = num50,
					Stroke = "#22C55E",
					Thickness = 2.0
				});
			}
		}
		double double_2 = ((flag | flag2) ? Math.Max(num11, num20) : num11) + 18.0;
		qakHGT85Wcl(num15, num17, num11, double_2, $"L={num6:F0}", ElevationLines, ElevationTexts, bool_2: false);
		string text = (flag4 ? $"Đai C: {selectedBeam.StirrupDiameter}a{selectedBeam.StirrupSpacing}" : $"{selectedBeam.StirrupDiameter}a{selectedBeam.StirrupSpacing}");
		ElevationTexts.Add(new PreviewTextItem
		{
			X = (num15 + num17) / 2.0 - 30.0,
			Y = num10 - 22.0,
			Text = text,
			Color = "#22C55E",
			FontSize = 10.5
		});
	}

	private List<SecondaryAltSecondaryBeamDetailingViewModel> nmeHBXNb5IT()
	{
		List<SecondaryAltSecondaryBeamDetailingViewModel> list = new List<SecondaryAltSecondaryBeamDetailingViewModel>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<SecondaryAltSecondaryBeamDetailingViewModel> list2 = new List<SecondaryAltSecondaryBeamDetailingViewModel>();
		if (SelectedBeam != null)
		{
			list2.Add(SelectedBeam);
		}
		foreach (SecondaryAltSecondaryBeamDetailingViewModel beam in BeamList)
		{
			if (beam != null && beam != SelectedBeam)
			{
				list2.Add(beam);
			}
		}
		foreach (SecondaryAltSecondaryBeamDetailingViewModel item2 in list2)
		{
			string item;
			if (string.IsNullOrWhiteSpace(item2.Mark))
			{
				item = ((item2.BeamElement == null) ? Guid.NewGuid().ToString() : item2.BeamElement.Id.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				item = item2.Mark.Trim();
			}
			if (!hashSet.Contains(item))
			{
				hashSet.Add(item);
				list.Add(item2);
			}
		}
		return list;
	}

	private bool cjlHB08D2A7(Element element_0)
	{
		if (element_0 == null)
		{
			return false;
		}
		try
		{
			return (from Rebar r in new FilteredElementCollector(hiiHGIZNxbP).OfClass(typeof(Rebar))
				where r.GetHostId() == element_0.Id
				select r).ToList().Count > 0;
		}
		catch
		{
			return false;
		}
	}

	private void n6WHB2x8Rbh(Window window_0)
	{
		try
		{
			UIDocument uidocument_ = new UIDocument(hiiHGIZNxbP);
			AutoMcnDamViewModel autoMcnDamViewModel2 = DKvHBfFAU6I(uidocument_);
			AutoMcnDamWindow autoMcnDamWindow = new AutoMcnDamWindow(autoMcnDamViewModel2);
			if (window_0 != null)
			{
				autoMcnDamWindow.Owner = window_0;
			}
			autoMcnDamWindow.ShowDialog();
			try
			{
				autoMcnDamViewModel2.SaveSettingsCommand?.Execute(null);
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi mở bảng Cài đặt MCN Dầm: " + ex.Message, Strings.Common_Dialog_Error);
		}
	}

	private AutoMcnDamViewModel DKvHBfFAU6I(UIDocument uidocument_0 = null)
	{
		AutoMcnDamViewModel autoMcnDamViewModel2 = ((uidocument_0 == null) ? new AutoMcnDamViewModel(hiiHGIZNxbP) : new AutoMcnDamViewModel(uidocument_0));
		try
		{
			string path = ((!string.IsNullOrEmpty(autoMcnDamViewModel2.ConfigFolderPath) && Directory.Exists(autoMcnDamViewModel2.ConfigFolderPath)) ? autoMcnDamViewModel2.ConfigFolderPath : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "AutoMcnDam"));
			if (Directory.Exists(path))
			{
				List<string> list = (from f in Directory.GetFiles(path, "*.json")
					where !string.Equals(Path.GetFileName(f), "global.json", StringComparison.OrdinalIgnoreCase)
					orderby File.GetLastWriteTimeUtc(f) descending
					select f).ToList();
				if (list.Count > 0)
				{
					autoMcnDamViewModel2.SelectedConfigName = Path.GetFileNameWithoutExtension(list[0]);
					autoMcnDamViewModel2.LoadSettingsCommand?.Execute(null);
				}
			}
		}
		catch
		{
		}
		if (autoMcnDamViewModel2.SelectedDimensionType == null && autoMcnDamViewModel2.DimensionTypes != null && autoMcnDamViewModel2.DimensionTypes.Count > 0)
		{
			autoMcnDamViewModel2.SelectedDimensionType = autoMcnDamViewModel2.DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName.IndexOf("2.0", StringComparison.OrdinalIgnoreCase) >= 0) ?? autoMcnDamViewModel2.DimensionTypes.FirstOrDefault();
		}
		if (autoMcnDamViewModel2.SelectedTagType == null && autoMcnDamViewModel2.TagTypes != null && autoMcnDamViewModel2.TagTypes.Count > 0)
		{
			autoMcnDamViewModel2.SelectedTagType = autoMcnDamViewModel2.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.IndexOf("SL&DK", StringComparison.OrdinalIgnoreCase) >= 0) ?? autoMcnDamViewModel2.TagTypes.FirstOrDefault();
		}
		if (autoMcnDamViewModel2.SelectedSingleRebarTagType == null && autoMcnDamViewModel2.TagTypes != null && autoMcnDamViewModel2.TagTypes.Count > 0)
		{
			autoMcnDamViewModel2.SelectedSingleRebarTagType = autoMcnDamViewModel2.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.IndexOf("@BSA3-RT_BOT", StringComparison.OrdinalIgnoreCase) >= 0) ?? autoMcnDamViewModel2.SelectedTagType ?? autoMcnDamViewModel2.TagTypes.FirstOrDefault();
		}
		if (autoMcnDamViewModel2.SelectedStirrupTagType == null && autoMcnDamViewModel2.TagTypes != null && autoMcnDamViewModel2.TagTypes.Count > 0)
		{
			autoMcnDamViewModel2.SelectedStirrupTagType = autoMcnDamViewModel2.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.IndexOf("DK&KC", StringComparison.OrdinalIgnoreCase) >= 0) ?? autoMcnDamViewModel2.SelectedTagType ?? autoMcnDamViewModel2.TagTypes.FirstOrDefault();
		}
		if (autoMcnDamViewModel2.SelectedLeftStirrupTagType == null && autoMcnDamViewModel2.TagTypes != null && autoMcnDamViewModel2.TagTypes.Count > 0)
		{
			autoMcnDamViewModel2.SelectedLeftStirrupTagType = autoMcnDamViewModel2.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.IndexOf("T_RT_DK&KC", StringComparison.OrdinalIgnoreCase) >= 0) ?? autoMcnDamViewModel2.SelectedStirrupTagType ?? autoMcnDamViewModel2.TagTypes.FirstOrDefault();
		}
		return autoMcnDamViewModel2;
	}

	private void gi3HBIKLkg7()
	{
		List<(Rebar, string)> list = new List<(Rebar, string)>();
		using (Transaction transaction = new Transaction(hiiHGIZNxbP, "Tạo thép 3D dầm phụ"))
		{
			transaction.Start();
			foreach (SecondaryAltSecondaryBeamDetailingViewModel beam in BeamList)
			{
				if (!(beam.BeamElement is FamilyInstance familyInstance) || cjlHB08D2A7(familyInstance))
				{
					continue;
				}
				RebarBarType rebarBarType = pexHGjgt5hT(beam.TopDiameter);
				RebarBarType rebarBarType2 = pexHGjgt5hT(beam.BottomDiameter);
				RebarBarType rebarBarType3 = pexHGjgt5hT(beam.StirrupDiameter);
				if (rebarBarType2 == null || rebarBarType3 == null)
				{
					continue;
				}
				if (!beam.IsShallowBeam && beam.Height >= 150.0 && beam.TopQuantity > 0 && rebarBarType != null)
				{
					Rebar rebar = xutHGH07sui(familyInstance, beam, rebarBarType);
					if (rebar != null)
					{
						list.Add((rebar, beam.TopDiameter));
					}
				}
				if (beam.BottomQuantity > 0)
				{
					Rebar rebar2 = aTKHGUdvsYg(familyInstance, beam, rebarBarType2);
					if (rebar2 != null)
					{
						list.Add((rebar2, beam.BottomDiameter));
					}
				}
				Rebar rebar3 = jbiHGihZ7mN(familyInstance, beam, rebarBarType3);
				if (rebar3 != null)
				{
					list.Add((rebar3, beam.StirrupDiameter));
				}
			}
			hiiHGIZNxbP.Regenerate();
			transaction.Commit();
		}
		if (list.Count > 0)
		{
			lk7HGnimVCM(list);
		}
	}

	private void r8CHByQahex(Window window_0)
	{
		if (BeamList.Count == 0)
		{
			return;
		}
		AutoMcnDamViewModel autoMcnDamViewModel2 = DKvHBfFAU6I();
		AutoMcnDamService autoMcnDamService = new AutoMcnDamService();
		int int_ = ((autoMcnDamViewModel2 != null && autoMcnDamViewModel2.ViewScale > 0) ? autoMcnDamViewModel2.ViewScale : 20);
		ElementId elementId = ElementId.InvalidElementId;
		List<ElementId> list = new List<ElementId>();
		using (TransactionGroup transactionGroup = new TransactionGroup(hiiHGIZNxbP, "Triển khai MCN Dầm Phụ"))
		{
			transactionGroup.Start();
			try
			{
				gi3HBIKLkg7();
				List<ViewFamilyType> list2 = (from ViewFamilyType x in new FilteredElementCollector(hiiHGIZNxbP).OfClass(typeof(ViewFamilyType))
					where x.ViewFamily == ViewFamily.Detail || x.ViewFamily == ViewFamily.Section
					select x).ToList();
				ViewFamilyType viewFamilyType = list2.FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Detail) ?? list2.FirstOrDefault();
				if (viewFamilyType == null)
				{
					transactionGroup.RollBack();
					MessageBox.Show("Không tìm thấy ViewFamilyType cho Mặt cắt (Detail/Section) trong dự án.", Strings.Common_Dialog_Error);
					return;
				}
				List<ViewSection> list3 = (from ViewSection v in new FilteredElementCollector(hiiHGIZNxbP).OfClass(typeof(ViewSection))
					where !v.IsTemplate
					select v).ToList();
				List<SecondaryAltSecondaryBeamDetailingViewModel> list4 = nmeHBXNb5IT();
				List<(ViewSection, SecondaryAltSecondaryBeamDetailingViewModel)> list5 = new List<(ViewSection, SecondaryAltSecondaryBeamDetailingViewModel)>();
				using (Transaction transaction = new Transaction(hiiHGIZNxbP, "Tạo View MCN CHI TIẾT Dầm Phụ"))
				{
					transaction.Start();
					foreach (SecondaryAltSecondaryBeamDetailingViewModel item in list4)
					{
						string text = PlTHBbMdJ7O(item);
						string fNLZxOjVK2p = biJHBEtLtMf("CHI TIẾT DẦM " + text);
						ViewSection viewSection = list3.FirstOrDefault((ViewSection v) => string.Equals(v.Name, fNLZxOjVK2p, StringComparison.OrdinalIgnoreCase));
						if (viewSection != null)
						{
							fnZHBuvbSIw(item.BeamElement, viewSection, int_);
							q9mHB7cAl2Q(viewSection, item);
							if (!nDPHB5BUhJi(viewSection))
							{
								list5.Add((viewSection, item));
							}
						}
						else
						{
							viewSection = FqVHBOwZHJJ(item, viewFamilyType, list2, int_, fNLZxOjVK2p);
							if (viewSection != null)
							{
								list3.Add(viewSection);
								list5.Add((viewSection, item));
							}
						}
						if (viewSection != null)
						{
							list.Add(viewSection.Id);
							if (elementId == ElementId.InvalidElementId || item == SelectedBeam)
							{
								elementId = viewSection.Id;
							}
						}
					}
					hiiHGIZNxbP.Regenerate();
					transaction.Commit();
				}
				if (list5.Count > 0)
				{
					List<Element> list6 = new FilteredElementCollector(hiiHGIZNxbP).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToElements()
						.ToList();
					List<Element> collection = new FilteredElementCollector(hiiHGIZNxbP).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements()
						.ToList();
					list6.AddRange(collection);
					using Transaction transaction2 = new Transaction(hiiHGIZNxbP, "Auto Dim & Tag MCN Dầm Phụ");
					transaction2.Start();
					foreach (var (viewSection2, secondaryAltSecondaryBeamDetailingViewModel) in list5)
					{
						try
						{
							if (!rlUHBS1EtM0(viewSection2))
							{
								autoMcnDamService.k2vUEsmjCDL(hiiHGIZNxbP, viewSection2, secondaryAltSecondaryBeamDetailingViewModel.BeamElement, list6, autoMcnDamViewModel2);
							}
						}
						catch (Exception)
						{
						}
						try
						{
							FVaHBKALYvm(viewSection2, secondaryAltSecondaryBeamDetailingViewModel, autoMcnDamViewModel2);
						}
						catch (Exception)
						{
						}
					}
					transaction2.Commit();
				}
				if (list.Count > 0 && SelectedSheet != null && SelectedSheet.SheetId != null && SelectedSheet.SheetId != ElementId.InvalidElementId)
				{
					using Transaction transaction3 = new Transaction(hiiHGIZNxbP, "Chèn View MCN vào Sheet");
					transaction3.Start();
					object obj;
					if (autoMcnDamViewModel2 == null)
					{
						obj = null;
					}
					else
					{
						ElementDisplayItem<ElementType> selectedViewportType = autoMcnDamViewModel2.SelectedViewportType;
						if (selectedViewportType != null)
						{
							ElementType element = selectedViewportType.Element;
							if (element == null)
							{
								obj = null;
							}
							else
							{
								obj = element.Id;
								if (obj != null)
								{
									goto IL_0378;
								}
							}
						}
						else
						{
							obj = null;
						}
					}
					obj = ElementId.InvalidElementId;
					goto IL_0378;
					IL_0378:
					ElementId elementId_ = (ElementId)obj;
					ViewSheet viewSheet = WsQHBokjyT5(SelectedSheet.SheetId, list, elementId_, bool_2: false);
					if (viewSheet != null)
					{
						elementId = viewSheet.Id;
					}
					transaction3.Commit();
				}
				transactionGroup.Assimilate();
			}
			catch (Exception ex3)
			{
				transactionGroup.RollBack();
				MessageBox.Show("Lỗi khi triển khai MCN Revit: " + ex3.Message, Strings.Common_Dialog_Error);
				return;
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		window_0?.Close();
		try
		{
			UIDocument uIDocument = new UIDocument(hiiHGIZNxbP);
			try
			{
				uIDocument.Selection.SetElementIds(list);
			}
			catch
			{
			}
			if (elementId != ElementId.InvalidElementId && hiiHGIZNxbP.GetElement(elementId) is View activeView)
			{
				uIDocument.ActiveView = activeView;
			}
		}
		catch
		{
		}
	}

	private bool rlUHBS1EtM0(View view_0)
	{
		if (view_0 != null)
		{
			try
			{
				return new FilteredElementCollector(hiiHGIZNxbP, view_0.Id).OfClass(typeof(IndependentTag)).GetElementCount() > 0;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	private HashSet<ElementId> if1HBWXrfWQ(View view_0)
	{
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		if (view_0 != null)
		{
			try
			{
				foreach (MultiReferenceAnnotation item in new FilteredElementCollector(hiiHGIZNxbP, view_0.Id).OfClass(typeof(MultiReferenceAnnotation)).Cast<MultiReferenceAnnotation>())
				{
					if (item.DimensionId != null && item.DimensionId != ElementId.InvalidElementId)
					{
						hashSet.Add(item.DimensionId);
					}
				}
			}
			catch
			{
			}
			return hashSet;
		}
		return hashSet;
	}

	private bool OcWHB8hmAXO(Dimension dimension_0, ElementId elementId_0)
	{
		if (dimension_0 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return false;
		}
		try
		{
			ReferenceArray references = dimension_0.References;
			if (references == null || references.Size == 0)
			{
				return false;
			}
			foreach (Reference item in references)
			{
				if (item != null && item.ElementId == elementId_0)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool nDPHB5BUhJi(View view_0)
	{
		if (view_0 == null)
		{
			return false;
		}
		try
		{
			if (rlUHBS1EtM0(view_0))
			{
				HashSet<ElementId> bf0Zxg52G19 = if1HBWXrfWQ(view_0);
				return (from Dimension d in new FilteredElementCollector(hiiHGIZNxbP, view_0.Id).OfClass(typeof(Dimension))
					where !(d is SpotDimension) && !bf0Zxg52G19.Contains(d.Id)
					select d).ToList().Count >= 2;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private void fnZHBuvbSIw(Element element_0, View view_0, int int_2)
	{
		if (element_0 == null || view_0 == null)
		{
			return;
		}
		try
		{
			if (view_0.ViewTemplateId != ElementId.InvalidElementId)
			{
				try
				{
					view_0.ViewTemplateId = ElementId.InvalidElementId;
				}
				catch
				{
				}
			}
			try
			{
				ICollection<ElementId> filters = view_0.GetFilters();
				if (filters != null && filters.Count > 0)
				{
					foreach (ElementId item in filters.ToList())
					{
						try
						{
							view_0.SetFilterVisibility(item, visibility: true);
							view_0.RemoveFilter(item);
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				Parameter parameter = view_0.LookupParameter("BS_SECTION_FILTER");
				if (parameter != null && !parameter.IsReadOnly)
				{
					string text = element_0.LookupParameter("BS_SECTION_FILTER")?.AsString();
					parameter.Set(text ?? string.Empty);
				}
			}
			catch
			{
			}
			try
			{
				view_0.SetCategoryHidden(new ElementId(BuiltInCategory.OST_StructuralFraming), hide: false);
			}
			catch
			{
			}
			try
			{
				view_0.SetCategoryHidden(new ElementId(BuiltInCategory.OST_Rebar), hide: false);
			}
			catch
			{
			}
			try
			{
				view_0.Scale = ((int_2 > 0) ? int_2 : 20);
			}
			catch
			{
			}
			try
			{
				view_0.DetailLevel = ViewDetailLevel.Fine;
			}
			catch
			{
			}
			try
			{
				view_0.CropBoxActive = true;
			}
			catch
			{
			}
			try
			{
				view_0.CropBoxVisible = false;
			}
			catch
			{
			}
			foreach (Rebar item2 in (from Rebar r in new FilteredElementCollector(hiiHGIZNxbP).OfClass(typeof(Rebar))
				where r.GetHostId() == element_0.Id
				select r).ToList())
			{
				try
				{
					item2.SetUnobscuredInView(view_0, unobscured: true);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private XYZ nUkHB1kBerF(FamilyInstance familyInstance_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, out double double_4, out double double_5)
	{
		double zmjZxAJEnpd = default(double);
		double MDaZxkBGvpW = default(double);
		double rOtZxoBqPHR = default(double);
		double XXpZx4L9ncb = default(double);
		double num = 0.0032808398950131233;
		double_4 = 250.0 / 381.0;
		double_5 = 250.0 / 381.0;
		if (familyInstance_0 != null)
		{
			double num2 = z3wHGlRWo0e(familyInstance_0, xyz_0, bool_2: true);
			double num3 = z3wHGlRWo0e(familyInstance_0, xyz_0, bool_2: false);
			bool flag;
			double z = ((flag = !(num2 <= num3 + 0.001) && Math.Abs(num2 - num3) < 20.0) ? (0.5 * (num2 + num3)) : xyz_0.Z);
			if (flag)
			{
				double_5 = num2 - num3;
			}
			double num4 = 0.0;
			try
			{
				Options options = new Options
				{
					ComputeReferences = false,
					DetailLevel = ViewDetailLevel.Fine
				};
				GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
				if (geometryElement != null)
				{
					XXpZx4L9ncb = double.MaxValue;
					rOtZxoBqPHR = double.MinValue;
					MDaZxkBGvpW = double.MaxValue;
					zmjZxAJEnpd = double.MinValue;
					foreach (GeometryObject item in geometryElement)
					{
						if (item is GeometryInstance geometryInstance)
						{
							GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
							if (!(symbolGeometry != null))
							{
								continue;
							}
							foreach (GeometryObject item2 in symbolGeometry)
							{
								if (item2 is Solid object_)
								{
									whFHGXIfvVE(object_, geometryInstance.Transform);
								}

							}
						}
						else if (item is Solid object_2)
						{
							whFHGXIfvVE(object_2, null);
						}
					}
					if (!(XXpZx4L9ncb >= rOtZxoBqPHR))
					{
						double num5 = 0.5 * (XXpZx4L9ncb + rOtZxoBqPHR);
						if (Math.Abs(num5) < 3.0)
						{
							num4 = num5;
						}
						double num6 = rOtZxoBqPHR - XXpZx4L9ncb;
						if (num6 > 50.0 * num && num6 < 3000.0 * num)
						{
							double_4 = num6;
						}
					}
					if (MDaZxkBGvpW < zmjZxAJEnpd && !flag)
					{
						z = 0.5 * (MDaZxkBGvpW + zmjZxAJEnpd);
						double num7 = zmjZxAJEnpd - MDaZxkBGvpW;
						if (num7 > 50.0 * num && num7 < 3000.0 * num)
						{
							double_5 = num7;
						}
					}
				}
			}
			catch
			{
			}
			return new XYZ(xyz_0.X + xyz_2.X * num4, xyz_0.Y + xyz_2.Y * num4, z);
		}
		return xyz_0;
	
		void whFHGXIfvVE(object obj2, Transform transform_0)
								{
									if (!((GeometryObject)obj2 == null) && ((Solid)obj2).Volume > 1E-06)
									{
										foreach (Edge edge in ((Solid)obj2).Edges)
										{
											Curve curve = edge.AsCurve();
											if (!(curve == null))
											{
												for (int i = 0; i <= 1; i++)
												{
													XYZ xYZ = curve.GetEndPoint(i);
													if (transform_0 != null)
													{
														xYZ = transform_0.OfPoint(xYZ);
													}
													double num8 = (xYZ - xyz_0).DotProduct(xyz_2);
													if (!(num8 >= XXpZx4L9ncb))
													{
														XXpZx4L9ncb = num8;
													}
													if (!(num8 <= rOtZxoBqPHR))
													{
														rOtZxoBqPHR = num8;
													}
													if (!(xYZ.Z >= MDaZxkBGvpW))
													{
														MDaZxkBGvpW = xYZ.Z;
													}
													if (!(xYZ.Z <= zmjZxAJEnpd))
													{
														zmjZxAJEnpd = xYZ.Z;
													}
												}
											}
										}
									}
								}
	}

	private void q9mHB7cAl2Q(ViewSection viewSection_0, SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0)
	{
		FamilyInstance familyInstance = secondaryAltSecondaryBeamDetailingViewModel_0?.BeamElement as FamilyInstance;
		if (viewSection_0 == null || familyInstance == null)
		{
			return;
		}
		try
		{
			Line line = (familyInstance.Location as LocationCurve)?.Curve as Line;
			if (!(line == null))
			{
				double num = 0.0032808398950131233;
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				XYZ xYZ = (endPoint2 - endPoint).Normalize();
				if (xYZ.IsZeroLength())
				{
					xYZ = XYZ.BasisX;
				}
				XYZ xYZ2 = endPoint + xYZ * (secondaryAltSecondaryBeamDetailingViewModel_0.LeftOverlap * num);
				XYZ xYZ3 = endPoint2 - xYZ * (secondaryAltSecondaryBeamDetailingViewModel_0.RightOverlap * num);
				XYZ xyz_ = ((xYZ2.DistanceTo(xYZ3) <= 100.0 * num) ? ((endPoint + endPoint2) * 0.5) : ((xYZ2 + xYZ3) * 0.5));
				XYZ viewDirection = viewSection_0.ViewDirection;
				XYZ rightDirection = viewSection_0.RightDirection;
				_ = viewSection_0.UpDirection;
				XYZ xYZ4 = nUkHB1kBerF(familyInstance, xyz_, viewDirection, rightDirection, out var double_, out var double_2);
				double num2 = Math.Max(Math.Max(100.0, secondaryAltSecondaryBeamDetailingViewModel_0.Width) * num, double_);
				double num3 = Math.Max(Math.Max(100.0, secondaryAltSecondaryBeamDetailingViewModel_0.Height) * num, double_2);
				double num4 = 260.0 * num;
				double num5 = 260.0 * num;
				double num6 = 290.0 * num;
				double num7 = num2 * 0.5 + num4;
				double num8 = num3 * 0.5;
				BoundingBoxXYZ cropBox = viewSection_0.CropBox;
				if (cropBox != null)
				{
					Transform transform = cropBox.Transform ?? Transform.Identity;
					XYZ xYZ5 = xYZ4 - transform.Origin;
					double num9 = xYZ5.DotProduct(transform.BasisX);
					double num10 = xYZ5.DotProduct(transform.BasisY);
					cropBox.Min = new XYZ(num9 - num7, num10 - (num8 + num6), cropBox.Min.Z);
					cropBox.Max = new XYZ(num9 + num7, num10 + (num8 + num5), cropBox.Max.Z);
					viewSection_0.CropBox = cropBox;
					viewSection_0.CropBoxActive = true;
					viewSection_0.CropBoxVisible = false;
				}
			}
		}
		catch
		{
		}
	}

	private ViewSection FqVHBOwZHJJ(SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0, ViewFamilyType viewFamilyType_0, List<ViewFamilyType> list_1, int int_2, string string_8)
	{
		if (secondaryAltSecondaryBeamDetailingViewModel_0?.BeamElement is FamilyInstance familyInstance)
		{
			Line line = (familyInstance.Location as LocationCurve)?.Curve as Line;
			if (!(line == null))
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				XYZ xYZ = (endPoint2 - endPoint).Normalize();
				if (xYZ.IsZeroLength())
				{
					xYZ = XYZ.BasisX;
				}
				double num = 0.0032808398950131233;
				XYZ xYZ2 = endPoint + xYZ * (secondaryAltSecondaryBeamDetailingViewModel_0.LeftOverlap * num);
				XYZ xYZ3 = endPoint2 - xYZ * (secondaryAltSecondaryBeamDetailingViewModel_0.RightOverlap * num);
				XYZ xyz_ = ((xYZ2.DistanceTo(xYZ3) <= 125.0 / 381.0) ? ((endPoint + endPoint2) * 0.5) : ((xYZ2 + xYZ3) * 0.5));
				XYZ xYZ4 = xYZ;
				if (!(xYZ4.X >= -0.001) || (Math.Abs(xYZ4.X) < 0.001 && xYZ4.Y < -0.001))
				{
					xYZ4 = xYZ4.Negate();
				}
				bool flag = Math.Abs(xYZ4.X) >= Math.Abs(xYZ4.Y);
				string yK0ZxYWvA6a = ((!flag) ? "PY" : "PX");
				ViewFamilyType viewFamilyType = null;
				if (list_1 != null && list_1.Count > 0)
				{
					viewFamilyType = list_1.FirstOrDefault((ViewFamilyType v) => v.Name.IndexOf("MCN", StringComparison.OrdinalIgnoreCase) >= 0 && (v.Name.IndexOf("Lanh Tô", StringComparison.OrdinalIgnoreCase) >= 0 || v.Name.IndexOf("Lanh To", StringComparison.OrdinalIgnoreCase) >= 0)) ?? list_1.FirstOrDefault((ViewFamilyType v) => v.Name.IndexOf("MCN", StringComparison.OrdinalIgnoreCase) >= 0 && v.Name.IndexOf("Móng", StringComparison.OrdinalIgnoreCase) < 0 && v.Name.IndexOf("Mong", StringComparison.OrdinalIgnoreCase) < 0 && v.Name.IndexOf(yK0ZxYWvA6a, StringComparison.OrdinalIgnoreCase) >= 0) ?? list_1.FirstOrDefault((ViewFamilyType v) => v.Name.IndexOf("MCN", StringComparison.OrdinalIgnoreCase) >= 0 && v.Name.IndexOf("Móng", StringComparison.OrdinalIgnoreCase) < 0 && v.Name.IndexOf("Mong", StringComparison.OrdinalIgnoreCase) < 0) ?? viewFamilyType_0;
				}
				if (viewFamilyType == null)
				{
					viewFamilyType = viewFamilyType_0;
				}
				XYZ xYZ5 = xYZ4;
				XYZ basisZ = XYZ.BasisZ;
				XYZ xYZ6 = basisZ.CrossProduct(xYZ5);
				if (xYZ6.IsZeroLength())
				{
					xYZ6 = XYZ.BasisX;
				}
				xYZ6 = xYZ6.Normalize();
				XYZ origin = nUkHB1kBerF(familyInstance, xyz_, xYZ5, xYZ6, out var double_, out var double_2);
				double num2 = Math.Max(Math.Max(100.0, secondaryAltSecondaryBeamDetailingViewModel_0.Width) * num, double_);
				double num3 = Math.Max(Math.Max(100.0, secondaryAltSecondaryBeamDetailingViewModel_0.Height) * num, double_2);
				Transform identity = Transform.Identity;
				identity.Origin = origin;
				identity.BasisZ = xYZ5;
				identity.BasisY = basisZ;
				identity.BasisX = xYZ6;
				double num4 = 260.0 * num;
				double num5 = 260.0 * num;
				double num6 = 290.0 * num;
				double z = Math.Max(250.0, secondaryAltSecondaryBeamDetailingViewModel_0.StirrupSpacing + 100.0) * num;
				double num7 = num2 * 0.5 + num4;
				double num8 = num3 * 0.5;
				BoundingBoxXYZ sectionBox = new BoundingBoxXYZ
				{
					Transform = identity,
					Min = new XYZ(0.0 - num7, 0.0 - (num8 + num6), -25.0 * num),
					Max = new XYZ(num7, num8 + num5, z)
				};
				ViewSection viewSection = ((viewFamilyType.ViewFamily != ViewFamily.Section) ? ViewSection.CreateDetail(hiiHGIZNxbP, viewFamilyType.Id, sectionBox) : ViewSection.CreateSection(hiiHGIZNxbP, viewFamilyType.Id, sectionBox));
				if (viewSection != null)
				{
					fnZHBuvbSIw(familyInstance, viewSection, int_2);
					SetUniqueViewName(viewSection, string_8);
					try
					{
						Parameter parameter = ((Element)viewSection).get_Parameter(BuiltInParameter.VIEW_DESCRIPTION);
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set(string_8);
						}
					}
					catch
					{
					}
					return viewSection;
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private Reference gIXHBqjipyI(Element element_0, Reference reference_0)
	{
		if (element_0 == null || reference_0 == null)
		{
			return null;
		}
		try
		{
			string text = reference_0.ConvertToStableRepresentation(hiiHGIZNxbP);
			if (string.IsNullOrEmpty(text))
			{
				return reference_0;
			}
			if (text.StartsWith(element_0.UniqueId, StringComparison.OrdinalIgnoreCase))
			{
				return reference_0;
			}
			string representation = element_0.UniqueId + ":0:INSTANCE:" + text;
			return Reference.ParseFromStableRepresentation(hiiHGIZNxbP, representation);
		}
		catch
		{
			return reference_0;
		}
	}

	private List<ry5YP3Zxy13VknRWUi67> tZ0HBgXkLna(FamilyInstance familyInstance_0, View view_0)
	{
		List<ry5YP3Zxy13VknRWUi67> z1hZxd6TppR = new List<ry5YP3Zxy13VknRWUi67>();
		if (familyInstance_0 != null)
		{
			List<Options> list = new List<Options>
			{
				new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine
				}
			};
			if (view_0 != null)
			{
				list.Add(new Options
				{
					View = view_0,
					ComputeReferences = true
				});
			}
			foreach (Options item in list)
			{
				try
				{
					GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(item);
					if (geometryElement == null)
					{
						continue;
					}
					foreach (GeometryObject item2 in geometryElement)
					{
						if (!(item2 is Solid { Volume: >1E-06 } solid))
						{
							if (!(item2 is GeometryInstance geometryInstance))
							{
								continue;
							}
							GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
							if (!(symbolGeometry != null))
							{
								continue;
							}
							foreach (GeometryObject item3 in symbolGeometry)
							{
								if (item3 is Solid solid_)
								{
									shVHG0gB79f(solid_, geometryInstance.Transform);
								}
							}
						}
						else
						{
							shVHG0gB79f(solid, null);
						}
					}
				}
				catch
				{
				}
			}
			return z1hZxd6TppR;
		}
		return z1hZxd6TppR;
		void shVHG0gB79f(Solid solid2, Transform transform_0)
		{
			if (solid2 == null || !(solid2.Volume > 1E-06))
			{
				return;
			}
			foreach (Face face in solid2.Faces)
			{
				if (face is PlanarFace { Reference: not null } planarFace)
				{
					XYZ worldNormal = ((transform_0 != null) ? transform_0.OfVector(planarFace.FaceNormal) : planarFace.FaceNormal).Normalize();
					XYZ worldOrigin = ((transform_0 != null) ? transform_0.OfPoint(planarFace.Origin) : planarFace.Origin);
					z1hZxd6TppR.Add(new ry5YP3Zxy13VknRWUi67
					{
						WorldOrigin = worldOrigin,
						WorldNormal = worldNormal,
						InstanceRef = gIXHBqjipyI(familyInstance_0, planarFace.Reference),
						RawRef = planarFace.Reference
					});
				}
			}
		}
	}

	private bool VDcHBanGhKL(View view_0, Line line_0, DimensionType dimensionType_0, List<(Reference, Reference)> list_1)
	{
		if (view_0 == null || line_0 == null || list_1 == null)
		{
			return false;
		}
		foreach (var (reference, reference2) in list_1)
		{
			if (reference == null || reference2 == null)
			{
				continue;
			}
			try
			{
				ReferenceArray referenceArray = new ReferenceArray();
				referenceArray.Append(reference);
				referenceArray.Append(reference2);
				Dimension dimension = ((dimensionType_0 == null) ? hiiHGIZNxbP.Create.NewDimension(view_0, line_0, referenceArray) : hiiHGIZNxbP.Create.NewDimension(view_0, line_0, referenceArray, dimensionType_0));
				if (dimension != null)
				{
					if (!dimension.Value.HasValue || !(dimension.Value.Value <= 0.0001))
					{
						return true;
					}
					try
					{
						hiiHGIZNxbP.Delete(dimension.Id);
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
		}
		return false;
	}

	private void FVaHBKALYvm(ViewSection viewSection_0, SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0, AutoMcnDamViewModel autoMcnDamViewModel_0)
	{
		FamilyInstance familyInstance = secondaryAltSecondaryBeamDetailingViewModel_0?.BeamElement as FamilyInstance;
		if (viewSection_0 == null || familyInstance == null || (autoMcnDamViewModel_0 != null && !autoMcnDamViewModel_0.IsCreateDim))
		{
			return;
		}
		XYZ origin = viewSection_0.Origin;
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ viewDirection = viewSection_0.ViewDirection;
		double num = ((viewSection_0.Scale <= 0) ? 20.0 : ((double)viewSection_0.Scale));
		double num2 = 0.0032808398950131233;
		HashSet<ElementId> c6ZZxzVxWIO = if1HBWXrfWQ(viewSection_0);
		List<Dimension> list = (from Dimension d in new FilteredElementCollector(hiiHGIZNxbP, viewSection_0.Id).OfClass(typeof(Dimension))
			where !(d is SpotDimension) && !c6ZZxzVxWIO.Contains(d.Id)
			select d).ToList();
		bool flag = false;
		bool flag2 = false;
		foreach (Dimension item in list)
		{
			if ((OcWHB8hmAXO(item, familyInstance.Id) || item.References == null || item.References.Size <= 0) && item.Curve is Line line)
			{
				XYZ xYZ = line.Direction.Normalize();
				if (!(Math.Abs(xYZ.DotProduct(rightDirection)) <= 0.7))
				{
					flag = true;
				}
				if (Math.Abs(xYZ.DotProduct(upDirection)) > 0.7)
				{
					flag2 = true;
				}
			}
		}
		if (flag & flag2)
		{
			return;
		}
		List<ry5YP3Zxy13VknRWUi67> list2 = tZ0HBgXkLna(familyInstance, viewSection_0);
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MaxValue;
		double num6 = double.MinValue;
		ry5YP3Zxy13VknRWUi67 ry5YP3Zxy13VknRWUi68 = null;
		ry5YP3Zxy13VknRWUi67 ry5YP3Zxy13VknRWUi69 = null;
		ry5YP3Zxy13VknRWUi67 ry5YP3Zxy13VknRWUi70 = null;
		ry5YP3Zxy13VknRWUi67 ry5YP3Zxy13VknRWUi71 = null;
		foreach (ry5YP3Zxy13VknRWUi67 item2 in list2)
		{
			if (!(Math.Abs(item2.WorldNormal.DotProduct(viewDirection)) > 0.25))
			{
				XYZ xYZ2 = item2.WorldOrigin - origin;
				double num7 = xYZ2.DotProduct(rightDirection);
				double num8 = xYZ2.DotProduct(upDirection);
				double num9 = item2.WorldNormal.DotProduct(rightDirection);
				double num10 = item2.WorldNormal.DotProduct(upDirection);
				if (!(num9 >= -0.8) && num7 < num3)
				{
					num3 = num7;
					ry5YP3Zxy13VknRWUi68 = item2;
				}
				if (!(num9 <= 0.8) && num7 > num4)
				{
					num4 = num7;
					ry5YP3Zxy13VknRWUi69 = item2;
				}
				if (!(num10 >= -0.8) && num8 < num5)
				{
					num5 = num8;
					ry5YP3Zxy13VknRWUi70 = item2;
				}
				if (num10 > 0.8 && num8 > num6)
				{
					num6 = num8;
					ry5YP3Zxy13VknRWUi71 = item2;
				}
			}
		}
		double num11 = Math.Max(100.0, secondaryAltSecondaryBeamDetailingViewModel_0.Width) * 0.5 * num2;
		double num12 = Math.Max(100.0, secondaryAltSecondaryBeamDetailingViewModel_0.Height) * 0.5 * num2;
		if (!(num3 < num4))
		{
			num3 = 0.0 - num11;
			num4 = num11;
		}
		if (!(num5 < num6))
		{
			num5 = 0.0 - num12;
			num6 = num12;
		}
		List<IndependentTag> list3 = new FilteredElementCollector(hiiHGIZNxbP, viewSection_0.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().ToList();
		double num13 = num3;
		double num14 = num5;
		bool flag3 = false;
		foreach (IndependentTag item3 in list3)
		{
			try
			{
				XYZ xYZ3 = item3.TagHeadPosition - origin;
				double num15 = xYZ3.DotProduct(rightDirection);
				double num16 = xYZ3.DotProduct(upDirection);
				if (!(num15 >= num3 - 5.0 * num2) && num15 < num13)
				{
					num13 = num15;
				}
				if (num16 < num5 + 5.0 * num2 && (!flag3 || !(num16 >= num14)))
				{
					num14 = num16;
					flag3 = true;
				}
			}
			catch
			{
			}
		}
		foreach (ElementId item4 in c6ZZxzVxWIO)
		{
			try
			{
				if ((hiiHGIZNxbP.GetElement(item4) as Dimension)?.Curve is Line line2)
				{
					double num17 = (line2.Origin - origin).DotProduct(upDirection);
					if (num17 < num5 + 5.0 * num2 && (!flag3 || num17 < num14))
					{
						num14 = num17;
						flag3 = true;
					}
				}
			}
			catch
			{
			}
		}
		double num18 = ((autoMcnDamViewModel_0 == null || autoMcnDamViewModel_0.DimTagOffsetMM <= 0.0) ? 6.0 : autoMcnDamViewModel_0.DimTagOffsetMM);
		double num19 = num13 - num18 * num * num2;
		double num20 = (flag3 ? (num14 - num18 * num * num2) : (num5 - 7.5 * num * num2));
		DimensionType dimensionType_ = autoMcnDamViewModel_0?.SelectedDimensionType?.Element;
		if (!flag)
		{
			List<(Reference, Reference)> list4 = new List<(Reference, Reference)>();
			if (ry5YP3Zxy13VknRWUi68 != null && ry5YP3Zxy13VknRWUi69 != null)
			{
				list4.Add((ry5YP3Zxy13VknRWUi68.InstanceRef, ry5YP3Zxy13VknRWUi69.InstanceRef));
				list4.Add((ry5YP3Zxy13VknRWUi68.RawRef, ry5YP3Zxy13VknRWUi69.RawRef));
			}
			try
			{
				IList<Reference> references = familyInstance.GetReferences(FamilyInstanceReferenceType.Left);
				IList<Reference> references2 = familyInstance.GetReferences(FamilyInstanceReferenceType.Right);
				if (references != null && references.Count > 0 && references2 != null && references2.Count > 0)
				{
					list4.Add((references[0], references2[0]));
				}
			}
			catch
			{
			}
			XYZ endpoint = origin + (num3 - 50.0 * num2) * rightDirection + num20 * upDirection;
			XYZ endpoint2 = origin + (num4 + 50.0 * num2) * rightDirection + num20 * upDirection;
			Line line_ = Line.CreateBound(endpoint, endpoint2);
			VDcHBanGhKL(viewSection_0, line_, dimensionType_, list4);
		}
		if (flag2)
		{
			return;
		}
		List<(Reference, Reference)> list5 = new List<(Reference, Reference)>();
		if (ry5YP3Zxy13VknRWUi70 != null && ry5YP3Zxy13VknRWUi71 != null)
		{
			list5.Add((ry5YP3Zxy13VknRWUi70.InstanceRef, ry5YP3Zxy13VknRWUi71.InstanceRef));
			list5.Add((ry5YP3Zxy13VknRWUi70.RawRef, ry5YP3Zxy13VknRWUi71.RawRef));
		}
		try
		{
			IList<Reference> references3 = familyInstance.GetReferences(FamilyInstanceReferenceType.Bottom);
			IList<Reference> references4 = familyInstance.GetReferences(FamilyInstanceReferenceType.Top);
			if (references3 != null && references3.Count > 0 && references4 != null && references4.Count > 0)
			{
				list5.Add((references3[0], references4[0]));
			}
		}
		catch
		{
		}
		XYZ endpoint3 = origin + num19 * rightDirection + (num5 - 50.0 * num2) * upDirection;
		XYZ endpoint4 = origin + num19 * rightDirection + (num6 + 50.0 * num2) * upDirection;
		Line line_2 = Line.CreateBound(endpoint3, endpoint4);
		VDcHBanGhKL(viewSection_0, line_2, dimensionType_, list5);
	}

	private string biJHBEtLtMf(string string_8)
	{
		string text = string_8 ?? "CHI TIẾT DẦM";
		char[] array = new char[13]
		{
			'\\', ':', '{', '}', '[', ']', '|', ';', '<', '>',
			'?', '`', '~'
		};
		foreach (char oldChar in array)
		{
			text = text.Replace(oldChar, '-');
		}
		return text.Trim();
	}

	private void SetUniqueViewName(View view, string baseName)
	{
		string text = biJHBEtLtMf(baseName);
		for (int i = 0; i < 100; i++)
		{
			string name = ((i != 0) ? $"{text} ({i})" : text);
			try
			{
				view.Name = name;
				break;
			}
			catch
			{
			}
		}
	}

	private void LVgHB4Vm6Cg(Window window_0)
	{
		if (BeamList.Count == 0)
		{
			return;
		}
		try
		{
			if (Create3DRebarOnDraftingView)
			{
				gi3HBIKLkg7();
			}
			double num = 20.0;
			List<SecondaryAltSecondaryBeamDetailingViewModel> list = nmeHBXNb5IT();
			if (list.Count == 0)
			{
				return;
			}
			List<string> values = (from secondaryAltSecondaryBeamDetailingViewModel_0 in list
				select PlTHBbMdJ7O(secondaryAltSecondaryBeamDetailingViewModel_0) into m
				where !string.IsNullOrWhiteSpace(m)
				select m).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
			string text = string.Join(", ", values);
			string string_ = (string.IsNullOrWhiteSpace(text) ? "CHI TIẾT DẦM" : ("CHI TIẾT DẦM " + text));
			string EBVZmnuXxTg = biJHBEtLtMf(string_);
			ViewDrafting viewDrafting = new FilteredElementCollector(hiiHGIZNxbP).OfClass(typeof(ViewDrafting)).Cast<ViewDrafting>().FirstOrDefault((ViewDrafting v) => !v.IsTemplate && string.Equals(v.Name, EBVZmnuXxTg, StringComparison.OrdinalIgnoreCase));
			if (viewDrafting == null)
			{
				DrawingScene tmcTvYsmzVDt6gxiuBxi_ = t9SHBAB4lHB(list, num);
				RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(hiiHGIZNxbP, num);
				revitDraftingRenderer.T4ysjDrZVID();
				viewDrafting = revitDraftingRenderer.PPnsjbRwxnk(tmcTvYsmzVDt6gxiuBxi_, EBVZmnuXxTg);
			}
			if (viewDrafting == null)
			{
				return;
			}
			View activeView = viewDrafting;
			if (SelectedSheet != null && SelectedSheet.SheetId != null && SelectedSheet.SheetId != ElementId.InvalidElementId)
			{
				using Transaction transaction = new Transaction(hiiHGIZNxbP, "Chèn 2D Drafting View vào Sheet");
				transaction.Start();
				ViewSheet viewSheet = WsQHBokjyT5(SelectedSheet.SheetId, new List<ElementId> { viewDrafting.Id }, ElementId.InvalidElementId, bool_2: true);
				if (viewSheet != null)
				{
					activeView = viewSheet;
				}
				transaction.Commit();
			}
			window_0?.Close();
			try
			{
				new UIDocument(hiiHGIZNxbP).ActiveView = activeView;
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi tạo 2D Drafting View: " + ex.Message, Strings.Common_Dialog_Error);
		}
	}

	private ViewSheet WsQHBokjyT5(ElementId elementId_0, List<ElementId> list_1, ElementId elementId_1, bool bool_2)
	{
		if (elementId_0 == null || elementId_0 == ElementId.InvalidElementId || list_1 == null || list_1.Count == 0)
		{
			return null;
		}
		if (!(hiiHGIZNxbP.GetElement(elementId_0) is ViewSheet { IsValidObject: not false } viewSheet))
		{
			return null;
		}
		double num = 0.0032808398950131233;
		XYZ xYZ = new XYZ(0.0, 0.0, 0.0);
		XYZ xYZ2 = new XYZ(1.3779527559055118, 0.9744094488188976, 0.0);
		try
		{
			IList<Element> list = new FilteredElementCollector(hiiHGIZNxbP, viewSheet.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().ToElements();
			double num2 = double.MaxValue;
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			double num5 = double.MinValue;
			foreach (Element item in list)
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)viewSheet);
				if (boundingBoxXYZ != null)
				{
					if (!(boundingBoxXYZ.Min.X >= num2))
					{
						num2 = boundingBoxXYZ.Min.X;
					}
					if (!(boundingBoxXYZ.Min.Y >= num3))
					{
						num3 = boundingBoxXYZ.Min.Y;
					}
					if (!(boundingBoxXYZ.Max.X <= num4))
					{
						num4 = boundingBoxXYZ.Max.X;
					}
					if (boundingBoxXYZ.Max.Y > num5)
					{
						num5 = boundingBoxXYZ.Max.Y;
					}
				}
			}
			if (num2 < num4 && num3 < num5)
			{
				xYZ = new XYZ(num2, num3, 0.0);
				xYZ2 = new XYZ(num4, num5, 0.0);
			}
		}
		catch
		{
		}
		double num6 = Math.Max(200.0 * num, xYZ2.X - xYZ.X);
		double num7 = Math.Max(150.0 * num, xYZ2.Y - xYZ.Y);
		double num8 = xYZ.X + num6 * 0.58;
		double y = xYZ.Y + num7 * 0.32;
		List<Viewport> source = new FilteredElementCollector(hiiHGIZNxbP).OfClass(typeof(Viewport)).Cast<Viewport>().ToList();
		foreach (ElementId z3XZmHWeWnB in list_1)
		{
			if (z3XZmHWeWnB == null || z3XZmHWeWnB == ElementId.InvalidElementId || source.FirstOrDefault((Viewport vp) => vp.ViewId == z3XZmHWeWnB) != null || !Viewport.CanAddViewToSheet(hiiHGIZNxbP, viewSheet.Id, z3XZmHWeWnB))
			{
				continue;
			}
			Viewport viewport = null;
			try
			{
				viewport = Viewport.Create(hiiHGIZNxbP, viewSheet.Id, z3XZmHWeWnB, new XYZ(num8, y, 0.0));
			}
			catch
			{
			}
			if (viewport == null)
			{
				continue;
			}
			if (!bool_2)
			{
				if (elementId_1 != null && elementId_1 != ElementId.InvalidElementId)
				{
					try
					{
						viewport.ChangeTypeId(elementId_1);
					}
					catch
					{
					}
				}
			}
			else
			{
				ElementId elementId = FfBHBkreplB(viewport);
				if (elementId != ElementId.InvalidElementId && viewport.GetTypeId() != elementId)
				{
					try
					{
						viewport.ChangeTypeId(elementId);
					}
					catch
					{
					}
				}
			}
			try
			{
				Outline boxOutline = viewport.GetBoxOutline();
				if (boxOutline == null)
				{
					num8 += 110.0 * num;
					continue;
				}
				double num9 = Math.Max(60.0 * num, boxOutline.MaximumPoint.X - boxOutline.MinimumPoint.X);
				num8 += num9 + 25.0 * num;
			}
			catch
			{
				num8 += 110.0 * num;
			}
		}
		return viewSheet;
	}

	private ElementId FfBHBkreplB(Viewport viewport_0)
	{
		if (viewport_0 == null)
		{
			return ElementId.InvalidElementId;
		}
		try
		{
			foreach (ElementId validType in viewport_0.GetValidTypes())
			{
				if (hiiHGIZNxbP.GetElement(validType) is ElementType elementType)
				{
					Parameter parameter = ((Element)elementType).get_Parameter(BuiltInParameter.VIEWPORT_ATTR_SHOW_LABEL);
					if (parameter != null && parameter.AsInteger() == 0)
					{
						return validType;
					}
					if (string.Equals(elementType.Name, "HT_No Title", StringComparison.OrdinalIgnoreCase))
					{
						return validType;
					}
				}
			}
			if (hiiHGIZNxbP.GetElement(viewport_0.GetTypeId()) is ElementType elementType2)
			{
				ElementType elementType3 = elementType2.Duplicate("HT_No Title");
				Parameter parameter2 = ((Element)elementType3).get_Parameter(BuiltInParameter.VIEWPORT_ATTR_SHOW_LABEL);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(0);
				}
				return elementType3.Id;
			}
		}
		catch
		{
		}
		return ElementId.InvalidElementId;
	}

	private DrawingScene t9SHBAB4lHB(List<SecondaryAltSecondaryBeamDetailingViewModel> list_1, double double_4)
	{
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a15: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b45: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0962: Unknown result type (might be due to invalid IL or missing references)
		DrawingScene drawingScene = new DrawingScene();
		double num = 0.0;
		double num2 = 0.0;
		double num3 = RevitDraftingRenderer.BaseTextMm * double_4;
		double height = RevitDraftingRenderer.TitleTextMm * double_4;
		foreach (SecondaryAltSecondaryBeamDetailingViewModel item in list_1)
		{
			double num4 = ((item.Width <= 0.0) ? 220.0 : item.Width);
			double num5 = ((item.Height <= 0.0) ? 300.0 : item.Height);
			double num6 = Math.Max(15.0, Cover);
			double num7 = num;
			double num8 = num2;
			double num9 = num7 + num4;
			double num10 = num8 + num5;
			drawingScene.Lines.Add(new SceneLine
			{
				X1 = num7,
				Y1 = num8,
				X2 = num9,
				Y2 = num8,
				Layer = "HT_net thay"
			});
			drawingScene.Lines.Add(new SceneLine
			{
				X1 = num9,
				Y1 = num8,
				X2 = num9,
				Y2 = num10,
				Layer = "HT_net thay"
			});
			drawingScene.Lines.Add(new SceneLine
			{
				X1 = num9,
				Y1 = num10,
				X2 = num7,
				Y2 = num10,
				Layer = "HT_net thay"
			});
			drawingScene.Lines.Add(new SceneLine
			{
				X1 = num7,
				Y1 = num10,
				X2 = num7,
				Y2 = num8,
				Layer = "HT_net thay"
			});
			double num11 = num7 + num6;
			double num12 = num9 - num6;
			double num13 = num8 + num6;
			double num14 = num10 - num6;
			double num15 = Math.Max(20.0, num12 - num11);
			double num16 = Math.Max(20.0, num14 - num13);
			double value = DfNHGmjBiey(item.TopDiameter);
			double value2 = DfNHGmjBiey(item.BottomDiameter);
			double num17 = DfNHGmjBiey(item.StirrupDiameter);
			double num18 = Math.Max(7.0, Math.Min(11.0, 0.45 * double_4));
			bool num19 = item.IsShallowBeam || num5 < 150.0;
			bool flag = num4 < 150.0;
			int num20 = Math.Max(0, item.TopQuantity);
			int num21 = Math.Max(0, item.BottomQuantity);
			List<Point> list = new List<Point>();
			List<Point> list2 = new List<Point>();
			Point val = new Point(num12, num8 + 0.5 * num5);
			double num22 = Math.Max(3.0, num17 * 0.5);
			double num23 = Math.Max(8.0, Math.Min(num18 + num22, Math.Min(num15, num16) * 0.25));
			if (!num19)
			{
				if (flag || (num20 <= 1 && num21 <= 1))
				{
					double num24 = 0.5 * (num11 + num12);
					double num25 = num14 - num23;
					double num26 = num13 + num23;
					if (num20 > 0)
					{
						list.Add(new Point(num24, num25));
						drawingScene.Circles.Add(new SceneCircle
						{
							CX = num24,
							CY = num25,
							R = num18,
							Fill = "#00E5FF",
							Layer = "HT_thep chu",
							Symbol = true
						});
					}
					if (num21 > 0)
					{
						list2.Add(new Point(num24, num26));
						drawingScene.Circles.Add(new SceneCircle
						{
							CX = num24,
							CY = num26,
							R = num18,
							Fill = "#00E5FF",
							Layer = "HT_thep chu",
							Symbol = true
						});
					}
					double double_5 = Math.Max(26.0, Math.Min((num25 - num26) * 0.25, 5.2 * Math.Max(6.0, num17)));
					e4HHBdAopK8(drawingScene, num24, num26, num25, num23, double_5);
					val = new Point(num24 - num23, 0.5 * (num25 + num26));
				}
				else
				{
					double val2 = Math.Max(48.0, 6.5 * Math.Max(6.0, num17));
					double val3 = Math.Min(num15, num16) * 0.34;
					double double_6 = Math.Max(26.0, Math.Min(val2, val3));
					P8rHBYuWfYe(drawingScene, num11, num13, num12, num14, num23, double_6);
					if (num20 > 0)
					{
						double num27 = num14 - num23;
						double num28 = Math.Max(10.0, num15 - 2.0 * num23);
						double num29 = ((num20 <= 1) ? 0.0 : (num28 / (double)(num20 - 1)));
						for (int i = 0; i < num20; i++)
						{
							double num30 = ((num20 != 1) ? (num11 + num23 + (double)i * num29) : (0.5 * (num11 + num12)));
							list.Add(new Point(num30, num27));
							drawingScene.Circles.Add(new SceneCircle
							{
								CX = num30,
								CY = num27,
								R = num18,
								Fill = "#00E5FF",
								Layer = "HT_thep chu",
								Symbol = true
							});
						}
					}
					if (num21 > 0)
					{
						double num31 = num13 + num23;
						double num32 = Math.Max(10.0, num15 - 2.0 * num23);
						double num33 = ((num21 <= 1) ? 0.0 : (num32 / (double)(num21 - 1)));
						for (int j = 0; j < num21; j++)
						{
							double num34 = ((num21 != 1) ? (num11 + num23 + (double)j * num33) : (0.5 * (num11 + num12)));
							list2.Add(new Point(num34, num31));
							drawingScene.Circles.Add(new SceneCircle
							{
								CX = num34,
								CY = num31,
								R = num18,
								Fill = "#00E5FF",
								Layer = "HT_thep chu",
								Symbol = true
							});
						}
					}
					val = new Point(num12, num8 + 0.5 * num5);
				}
			}
			else
			{
				double num35 = num13 + 0.5 * num16;
				int num36 = ((num21 <= 0) ? 2 : num21);
				double num37 = Math.Max(10.0, num15 - 2.0 * num23);
				double num38 = ((num36 <= 1) ? 0.0 : (num37 / (double)(num36 - 1)));
				for (int k = 0; k < num36; k++)
				{
					double num39 = ((num36 != 1) ? (num11 + num23 + (double)k * num38) : (0.5 * (num11 + num12)));
					list2.Add(new Point(num39, num35));
					drawingScene.Circles.Add(new SceneCircle
					{
						CX = num39,
						CY = num35,
						R = num18,
						Fill = "#00E5FF",
						Layer = "HT_thep chu",
						Symbol = true
					});
				}
				Point val4;
				double num40;
				if (list2.Count >= 2)
				{
					val4 = list2[0];
					num40 = val4.X;
				}
				else
				{
					num40 = num11 + num23;
				}
				double num41 = num40;
				double num42;
				if (list2.Count >= 2)
				{
					val4 = list2[list2.Count - 1];
					num42 = val4.X;
				}
				else
				{
					num42 = num12 - num23;
				}
				double num43 = num42;
				double double_7 = Math.Max(26.0, Math.Min((num43 - num41) * 0.25, 5.2 * Math.Max(6.0, num17)));
				TpVHBp6gaNQ(drawingScene, num41, num43, num35, num23, double_7);
				val = new Point(0.5 * (num41 + num43), num35 + num23);
			}
			double double_8 = num10 + 2.3 * double_4;
			double num44 = num8 - 2.4 * double_4;
			double num45 = 6.5 * double_4;
			drawingScene.Dims.Add(new SceneDimension
			{
				X1 = num7,
				Y1 = num8,
				X2 = num7,
				Y2 = num10,
				N0AsmoeEyRh = num7 - num45,
				Text = $"{Math.Round(num5):0}",
				Orientation = "V",
				Layer = "HT_dim"
			});
			string string_ = ((!(Math.Abs(item.TopElevationM) >= 0.0001)) ? "±0.000" : item.TopElevationM.ToString("+0.000;-0.000", CultureInfo.InvariantCulture));
			double double_9 = num7 - 12.5 * double_4;
			GXLHBFTanJw(drawingScene, num7, double_9, num10, string_, double_4);
			double num46 = num44 - 0.6 * double_4;
			double num47 = num44 - 4.2 * double_4;
			drawingScene.Dims.Add(new SceneDimension
			{
				X1 = num7,
				Y1 = num46,
				X2 = num9,
				Y2 = num46,
				N0AsmoeEyRh = num47,
				Text = $"{Math.Round(num4):0}",
				Orientation = "H",
				Layer = "HT_dim"
			});
			double num48 = num9 + 3.0 * double_4;
			double num49 = 8.5 * double_4;
			double num50 = num48 + num49;
			double num51 = 2.0 * double_4;
			double double_10 = num50 + num51;
			if (list.Count > 0)
			{
				BGKHBzBf9Lu(drawingScene, list, double_8, num48, num50, double_10, num51, $"{num20}Ø{value:F0}", "1", num3, double_4, bool_2: true, num18);
			}
			string string_2 = ((list.Count <= 0) ? "2" : "3");
			BGKHBzBf9Lu(drawingScene, new List<Point> { val }, num8 + 0.5 * num5, num48, num50, double_10, num51, $"Ø{num17:F0}a{item.StirrupSpacing:F0}", string_2, num3, double_4, bool_2: false, num18);
			if (list2.Count > 0)
			{
				string string_3 = ((list.Count <= 0) ? "1" : "2");
				BGKHBzBf9Lu(drawingScene, list2, num44, num48, num50, double_10, num51, $"{num21}Ø{value2:F0}", string_3, num3, double_4, bool_2: true, num18);
			}
			string text = PlTHBbMdJ7O(item);
			double x = num7 + 0.5 * num4;
			double num52 = num47 - 4.5 * double_4;
			drawingScene.Texts.Add(new SceneText
			{
				X = x,
				Y = num52,
				Text = "CHI TIẾT DẦM " + text,
				Height = height,
				Layer = "HT_Tieu de",
				Align = "CENTER",
				Underline = true
			});
			drawingScene.Texts.Add(new SceneText
			{
				X = x,
				Y = num52 - 3.6 * double_4,
				Text = $"({num4:F0}x{num5:F0}) - L={item.Length:F0} - TL 1:{double_4:F0}",
				Height = num3,
				Layer = "HT_text",
				Align = "CENTER",
				Underline = false
			});
			num += num4 + 32.0 * double_4;
		}
		return drawingScene;
	}

	private static void GXLHBFTanJw(DrawingScene drawingScene_0, double double_4, double double_5, double double_6, string string_8, double double_7)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.45 * double_7;
		double num2 = 0.85 * double_7;
		double num3 = 5.4 * double_7;
		double x = Math.Min(double_4, double_5 - 1.1 * double_7);
		double x2 = Math.Max(double_4, double_5 + 1.1 * double_7);
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = double_6,
			X2 = x2,
			Y2 = double_6,
			Layer = "HT_dim",
			Symbol = true
		});
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = true,
			Layer = "HT_dim",
			Symbol = true
		};
		scenePolyline.gl8sm2foyLO.Add(new Point(double_5, double_6));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_5 - num2, double_6 + num));
		scenePolyline.gl8sm2foyLO.Add(new Point(double_5 + num2, double_6 + num));
		drawingScene_0.Polys.Add(scenePolyline);
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = double_5 - num2,
			Y1 = double_6 + num,
			X2 = double_5 + num3,
			Y2 = double_6 + num,
			Layer = "HT_dim",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_5 + 0.52 * num3,
			Y = double_6 + num + 0.95 * double_7,
			Text = string_8,
			Height = 1.65 * double_7,
			Layer = "HT_text",
			Align = "CENTER"
		});
	}

	private static void P8rHBYuWfYe(DrawingScene drawingScene_0, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.70710678;
		double num2 = double_6 - double_8;
		double num3 = double_7 - double_8;
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = "HT_thep dai",
			Symbol = true
		};
		Point val = new Point(num2 + double_8 * num, num3 - double_8 * num);
		scenePolyline.gl8sm2foyLO.Add(new Point(val.X - double_9 * num, val.Y - double_9 * num));
		mlvHBtkuHPc(scenePolyline, num2, num3, double_8, -45.0, 90.0);
		mlvHBtkuHPc(scenePolyline, double_4 + double_8, double_7 - double_8, double_8, 90.0, 180.0);
		mlvHBtkuHPc(scenePolyline, double_4 + double_8, double_5 + double_8, double_8, 180.0, 270.0);
		mlvHBtkuHPc(scenePolyline, double_6 - double_8, double_5 + double_8, double_8, 270.0, 360.0);
		mlvHBtkuHPc(scenePolyline, num2, num3, double_8, 0.0, 135.0);
		Point val2 = new Point(num2 - double_8 * num, num3 + double_8 * num);
		scenePolyline.gl8sm2foyLO.Add(new Point(val2.X - double_9 * num, val2.Y - double_9 * num));
		drawingScene_0.Polys.Add(scenePolyline);
	}

	private static void e4HHBdAopK8(DrawingScene drawingScene_0, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.70710678;
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = "HT_thep dai",
			Symbol = true
		};
		Point val = new Point(double_4 + double_7 * num, double_5 - double_7 * num);
		scenePolyline.gl8sm2foyLO.Add(new Point(val.X + double_8 * num, val.Y + double_8 * num));
		mlvHBtkuHPc(scenePolyline, double_4, double_5, double_7, 315.0, 180.0);
		mlvHBtkuHPc(scenePolyline, double_4, double_6, double_7, 180.0, 45.0);
		Point val2 = new Point(double_4 + double_7 * num, double_6 + double_7 * num);
		scenePolyline.gl8sm2foyLO.Add(new Point(val2.X + double_8 * num, val2.Y - double_8 * num));
		drawingScene_0.Polys.Add(scenePolyline);
	}

	private static void TpVHBp6gaNQ(DrawingScene drawingScene_0, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.70710678;
		ScenePolyline scenePolyline = new ScenePolyline
		{
			kjdsmf7ri0R = false,
			Layer = "HT_thep dai",
			Symbol = true
		};
		Point val = new Point(double_4 - double_7 * num, double_6 - double_7 * num);
		scenePolyline.gl8sm2foyLO.Add(new Point(val.X + double_8 * num, val.Y - double_8 * num));
		mlvHBtkuHPc(scenePolyline, double_4, double_6, double_7, 225.0, 90.0);
		mlvHBtkuHPc(scenePolyline, double_5, double_6, double_7, 90.0, -45.0);
		Point val2 = new Point(double_5 + double_7 * num, double_6 - double_7 * num);
		scenePolyline.gl8sm2foyLO.Add(new Point(val2.X - double_8 * num, val2.Y - double_8 * num));
		drawingScene_0.Polys.Add(scenePolyline);
	}

	private static void mlvHBtkuHPc(object object_3, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		double num = double_7 * Math.PI / 180.0;
		double num2 = double_8 * Math.PI / 180.0;
		double num3 = 0.5 * (double_7 + double_8) * Math.PI / 180.0;
		Point item = new Point(double_4 + double_6 * Math.Cos(num), double_5 + double_6 * Math.Sin(num));
		Point item2 = new Point(double_4 + double_6 * Math.Cos(num2), double_5 + double_6 * Math.Sin(num2));
		Point val = new Point(double_4 + double_6 * Math.Cos(num3), double_5 + double_6 * Math.Sin(num3));
		((ScenePolyline)object_3).gl8sm2foyLO.Add(item);
		int key = ((ScenePolyline)object_3).gl8sm2foyLO.Count - 1;
		((ScenePolyline)object_3).gl8sm2foyLO.Add(item2);
		double num4 = item2.X - item.X;
		double num5 = item2.Y - item.Y;
		double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
		if (num6 > 0.0001)
		{
			double num7 = (0.0 - num5) / num6;
			double num8 = num4 / num6;
			double num9 = 0.5 * (item.X + item2.X);
			double num10 = 0.5 * (item.Y + item2.Y);
			double num11 = 0.0 - ((val.X - num9) * num7 + (val.Y - num10) * num8);
			double value = 2.0 * num11 / num6;
			((ScenePolyline)object_3).PeIsmy7IOYS.Add(new KeyValuePair<int, double>(key, value));
		}
	}

	private void BGKHBzBf9Lu(DrawingScene drawingScene_0, List<Point> list_1, double double_4, double double_5, double double_6, double double_7, double double_8, string string_8, string string_9, double double_9, double double_10, bool bool_2, double double_11)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (list_1 == null || list_1.Count == 0)
		{
			return;
		}
		double x = list_1.Min((Point p) => p.X);
		double num = 0.55 * double_10;
		foreach (Point item in list_1)
		{
			Point current = item;
			if (!(Math.Abs(current.Y - double_4) <= 0.5))
			{
				drawingScene_0.Lines.Add(new SceneLine
				{
					X1 = current.X,
					Y1 = current.Y,
					X2 = current.X,
					Y2 = double_4,
					Layer = "HT_manh",
					Symbol = true
				});
			}
			if (!bool_2)
			{
				drawingScene_0.Lines.Add(new SceneLine
				{
					X1 = current.X - num,
					Y1 = current.Y - num,
					X2 = current.X + num,
					Y2 = current.Y + num,
					Layer = "HT_dim",
					Symbol = true
				});
			}
		}
		drawingScene_0.Lines.Add(new SceneLine
		{
			X1 = x,
			Y1 = double_4,
			X2 = double_6,
			Y2 = double_4,
			Layer = "HT_manh",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = 0.5 * (double_5 + double_6),
			Y = double_4 + 1.35 * double_10,
			Text = string_8,
			Height = double_9,
			Layer = "HT_text",
			Align = "CENTER"
		});
		drawingScene_0.Circles.Add(new SceneCircle
		{
			CX = double_7,
			CY = double_4,
			R = double_8,
			Fill = "",
			Layer = "HT_dim",
			Symbol = true
		});
		drawingScene_0.Texts.Add(new SceneText
		{
			X = double_7,
			Y = double_4,
			Text = string_9,
			Height = double_9,
			Layer = "HT_Tieu de",
			Align = "CENTER"
		});
	}

	private Color UYTHGVAlIgC(string string_8)
	{
		if (string.IsNullOrEmpty(string_8))
		{
			string_8 = "D12";
		}
		if (!lFAHhTMChCs.ContainsKey(string_8))
		{
			byte red = (byte)okRHh3Xhjn4.Next(50, 255);
			byte green = (byte)okRHh3Xhjn4.Next(50, 255);
			byte blue = (byte)okRHh3Xhjn4.Next(50, 255);
			lFAHhTMChCs[string_8] = new Color(red, green, blue);
		}
		return lFAHhTMChCs[string_8];
	}

	private void CreateReinforcement()
	{
		lFAHhTMChCs.Clear();
		List<(Rebar, string)> list = new List<(Rebar, string)>();
		using Transaction transaction = new Transaction(hiiHGIZNxbP, "Tạo thép dầm phụ");
		transaction.Start();
		try
		{
			int num = 0;
			foreach (SecondaryAltSecondaryBeamDetailingViewModel beam in BeamList)
			{
				if (!(beam.BeamElement is FamilyInstance familyInstance))
				{
					continue;
				}
				if (cjlHB08D2A7(familyInstance))
				{
					num++;
					continue;
				}
				RebarBarType rebarBarType = pexHGjgt5hT(beam.TopDiameter);
				RebarBarType rebarBarType2 = pexHGjgt5hT(beam.BottomDiameter);
				RebarBarType rebarBarType3 = pexHGjgt5hT(beam.StirrupDiameter);
				if (rebarBarType2 != null && rebarBarType3 != null && (beam.IsShallowBeam || !(beam.Height >= 150.0) || beam.TopQuantity <= 0 || rebarBarType != null))
				{
					if (!beam.IsShallowBeam && beam.Height >= 150.0 && beam.TopQuantity > 0 && rebarBarType != null)
					{
						Rebar rebar = xutHGH07sui(familyInstance, beam, rebarBarType);
						if (rebar != null)
						{
							list.Add((rebar, beam.TopDiameter));
						}
					}
					if (beam.BottomQuantity > 0)
					{
						Rebar rebar2 = aTKHGUdvsYg(familyInstance, beam, rebarBarType2);
						if (rebar2 != null)
						{
							list.Add((rebar2, beam.BottomDiameter));
						}
					}
					Rebar rebar3 = jbiHGihZ7mN(familyInstance, beam, rebarBarType3);
					if (rebar3 != null)
					{
						list.Add((rebar3, beam.StirrupDiameter));
					}
				}
				else
				{
					MessageBox.Show("Không tìm thấy loại thép cho dầm " + beam.DisplayName, Strings.Common_Dialog_Error);
				}
			}
			transaction.Commit();
			if (list.Count > 0)
			{
				lk7HGnimVCM(list);
			}
			MessageBox.Show((num <= 0) ? $"Tạo thép thành công! Đã tạo {list.Count} thanh thép." : $"Hoàn tất! Đã tạo {list.Count} thanh thép mới (giữ nguyên {num} dầm đã có thép).", Strings.Common_Dialog_Notice);
		}
		catch (Exception ex)
		{
			transaction.RollBack();
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error);
		}
	}

	private void lk7HGnimVCM(List<(Rebar, string)> list_1)
	{
		try
		{
			View3D view3D = new FilteredElementCollector(hiiHGIZNxbP).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault((View3D v) => !v.IsTemplate);
			if (view3D == null)
			{
				return;
			}
			using Transaction transaction = new Transaction(hiiHGIZNxbP, "Gán màu và hiển thị thép");
			transaction.Start();
			foreach (var (rebar, string_) in list_1)
			{
				if (rebar != null)
				{
					try
					{
						rebar.SetUnobscuredInView(view3D, unobscured: true);
						Color color = UYTHGVAlIgC(string_);
						OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
						overrideGraphicSettings.SetProjectionLineColor(color);
						overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
						view3D.SetElementOverrides(rebar.Id, overrideGraphicSettings);
					}
					catch
					{
					}
				}
			}
			transaction.Commit();
		}
		catch (Exception)
		{
		}
	}

	private void rO4HGsKaEh6()
	{
		try
		{
			View3D view3D = new FilteredElementCollector(hiiHGIZNxbP).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault((View3D v) => !v.IsTemplate && v.Name.Contains("3D"));
			if (view3D != null)
			{
				new UIDocument(hiiHGIZNxbP).ActiveView = view3D;
			}
		}
		catch
		{
		}
	}

	private Rebar xutHGH07sui(FamilyInstance familyInstance_0, SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0, RebarBarType rebarBarType_0)
	{
		XbjHhZU6Q21 = null;
		tvaHGLiS8Mt(familyInstance_0, secondaryAltSecondaryBeamDetailingViewModel_0, rebarBarType_0);
		return XbjHhZU6Q21;
	}

	private Rebar aTKHGUdvsYg(FamilyInstance familyInstance_0, SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0, RebarBarType rebarBarType_0)
	{
		XbjHhZU6Q21 = null;
		rEBHGCpE8Ex(familyInstance_0, secondaryAltSecondaryBeamDetailingViewModel_0, rebarBarType_0);
		return XbjHhZU6Q21;
	}

	private void tvaHGLiS8Mt(FamilyInstance familyInstance_0, SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0, RebarBarType rebarBarType_0)
	{
		if (secondaryAltSecondaryBeamDetailingViewModel_0.IsShallowBeam || secondaryAltSecondaryBeamDetailingViewModel_0.Height < 150.0 || secondaryAltSecondaryBeamDetailingViewModel_0.TopQuantity <= 0)
		{
			return;
		}
		Line line = (familyInstance_0.Location as LocationCurve)?.Curve as Line;
		if (line == null)
		{
			return;
		}
		double num = 0.0032808398950131233;
		XYZ endPoint = line.GetEndPoint(0);
		XYZ endPoint2 = line.GetEndPoint(1);
		XYZ xYZ = (endPoint2 - endPoint).Normalize();
		if (xYZ.IsZeroLength())
		{
			xYZ = new XYZ(1.0, 0.0, 0.0);
		}
		double num2 = secondaryAltSecondaryBeamDetailingViewModel_0.LeftSupportWidth * num;
		double num3 = secondaryAltSecondaryBeamDetailingViewModel_0.RightSupportWidth * num;
		double num4 = secondaryAltSecondaryBeamDetailingViewModel_0.LeftOverlap * num;
		double num5 = secondaryAltSecondaryBeamDetailingViewModel_0.RightOverlap * num;
		_ = endPoint + xYZ * num4;
		XYZ xYZ2 = endPoint2 - xYZ * num5;
		XYZ source = new XYZ(0.0, 0.0, 1.0);
		XYZ xYZ3 = xYZ.CrossProduct(source);
		if (Math.Abs(xYZ.Z) > 0.9)
		{
			source = new XYZ(1.0, 0.0, 0.0);
			xYZ3 = xYZ.CrossProduct(source);
		}
		XYZ xYZ4 = xYZ3.Normalize();
		XYZ norm = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ);
		T6cHGeU1Sk9(familyInstance_0, line, xYZ, xYZ4, out var double_, out var double_2, out var double_3);
		XYZ xyz_ = endPoint + xYZ * 0.1;
		double num6 = z3wHGlRWo0e(familyInstance_0, xyz_, bool_2: true);
		double num7 = z3wHGlRWo0e(familyInstance_0, xyz_, bool_2: false);
		double num8 = num6 - num7;
		double num9 = secondaryAltSecondaryBeamDetailingViewModel_0.Width * num;
		double num10 = Cover * num;
		double num11 = DfNHGmjBiey(secondaryAltSecondaryBeamDetailingViewModel_0.StirrupDiameter) * num;
		double num12 = DfNHGmjBiey(secondaryAltSecondaryBeamDetailingViewModel_0.TopDiameter) * num;
		double num13 = num6 - num10 - num11 - num12 / 2.0;
		double z = num13;
		double num14 = num9 - 2.0 * num10 - 2.0 * num11 - num12;
		if (!(num14 >= 0.01))
		{
			num14 = 0.01;
		}
		double num15 = ((secondaryAltSecondaryBeamDetailingViewModel_0.TopQuantity <= 1) ? 0.0 : (num14 / 2.0));
		XYZ xYZ5 = endPoint + xYZ4 * double_ + xYZ * num4;
		xYZ2 = endPoint2 + xYZ4 * double_ - xYZ * num5;
		bool flag = secondaryAltSecondaryBeamDetailingViewModel_0.LeftSupport == null || num2 < num10;
		bool flag2 = secondaryAltSecondaryBeamDetailingViewModel_0.RightSupport == null || num3 < num10;
		XYZ xYZ6 = xYZ5 + xYZ4 * num15;
		xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, num13);
		XYZ xYZ7 = xYZ2 + xYZ4 * num15;
		xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, z);
		double num16 = 0.0;
		double num17 = 0.0;
		if (flag)
		{
			xYZ6 = endPoint + xYZ * double_2 + xYZ4 * double_ + xYZ4 * num15 + xYZ * num10;
			xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, num13);
		}
		else
		{
			double num18 = TopAnchorMultiplier * num12;
			double num19 = num2 - num10;
			if (!(num18 <= num19))
			{
				num16 = num19;
				num17 = num18 - num19;
				double num20 = num8 - 2.0 * num10;
				if (!(num17 <= num20))
				{
					num17 = num20;
				}
			}
			else
			{
				num16 = num18;
			}
			xYZ6 -= xYZ * num16;
		}
		double num21 = 0.0;
		double num22 = 0.0;
		if (!flag2)
		{
			double num23 = TopAnchorMultiplier * num12;
			double num24 = num3 - num10;
			if (num23 > num24)
			{
				num21 = num24;
				num22 = num23 - num24;
				double num25 = num8 - 2.0 * num10;
				if (!(num22 <= num25))
				{
					num22 = num25;
				}
			}
			else
			{
				num21 = num23;
			}
			xYZ7 += xYZ * num21;
		}
		else
		{
			xYZ7 = endPoint2 + xYZ * double_3 + xYZ4 * double_ + xYZ4 * num15 - xYZ * num10;
			xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, z);
		}
		List<Curve> list = new List<Curve>();
		if (num17 > 0.001)
		{
			XYZ endpoint = new XYZ(xYZ6.X, xYZ6.Y, xYZ6.Z - num17);
			list.Add(Line.CreateBound(endpoint, xYZ6));
		}
		list.Add(Line.CreateBound(xYZ6, xYZ7));
		if (!(num22 <= 0.001))
		{
			XYZ endpoint2 = new XYZ(xYZ7.X, xYZ7.Y, xYZ7.Z - num22);
			list.Add(Line.CreateBound(xYZ7, endpoint2));
		}
		try
		{
			int topQuantity = secondaryAltSecondaryBeamDetailingViewModel_0.TopQuantity;
			Rebar rebar = RebarApiCompat.CreateFromCurves(hiiHGIZNxbP, RebarStyle.Standard, rebarBarType_0, null, null, familyInstance_0, norm, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				if (topQuantity > 1)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(topQuantity, num14, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				kbkHGMUkOQf(rebar, secondaryAltSecondaryBeamDetailingViewModel_0, familyInstance_0);
				XbjHhZU6Q21 = rebar;
			}
		}
		catch (Exception)
		{
		}
	}

	private void rEBHGCpE8Ex(FamilyInstance familyInstance_0, SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0, RebarBarType rebarBarType_0)
	{
		Line line = (familyInstance_0.Location as LocationCurve)?.Curve as Line;
		if (line == null)
		{
			return;
		}
		double num = 0.0032808398950131233;
		XYZ endPoint = line.GetEndPoint(0);
		XYZ endPoint2 = line.GetEndPoint(1);
		XYZ xYZ = (endPoint2 - endPoint).Normalize();
		if (xYZ.IsZeroLength())
		{
			xYZ = new XYZ(1.0, 0.0, 0.0);
		}
		double num2 = secondaryAltSecondaryBeamDetailingViewModel_0.LeftSupportWidth * num;
		double num3 = secondaryAltSecondaryBeamDetailingViewModel_0.RightSupportWidth * num;
		double num4 = secondaryAltSecondaryBeamDetailingViewModel_0.LeftOverlap * num;
		double num5 = secondaryAltSecondaryBeamDetailingViewModel_0.RightOverlap * num;
		_ = endPoint + xYZ * num4;
		XYZ xYZ2 = endPoint2 - xYZ * num5;
		XYZ source = new XYZ(0.0, 0.0, 1.0);
		XYZ xYZ3 = xYZ.CrossProduct(source);
		if (!(Math.Abs(xYZ.Z) <= 0.9))
		{
			source = new XYZ(1.0, 0.0, 0.0);
			xYZ3 = xYZ.CrossProduct(source);
		}
		XYZ xYZ4 = xYZ3.Normalize();
		XYZ norm = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ);
		T6cHGeU1Sk9(familyInstance_0, line, xYZ, xYZ4, out var double_, out var double_2, out var double_3);
		XYZ xyz_ = endPoint + xYZ * 0.1;
		double num6 = z3wHGlRWo0e(familyInstance_0, xyz_, bool_2: false);
		double num7 = secondaryAltSecondaryBeamDetailingViewModel_0.Width * num;
		double num8 = Cover * num;
		double num9 = DfNHGmjBiey(secondaryAltSecondaryBeamDetailingViewModel_0.StirrupDiameter) * num;
		double num10 = DfNHGmjBiey(secondaryAltSecondaryBeamDetailingViewModel_0.BottomDiameter) * num;
		double num11 = num6 + num8 + num9 + num10 / 2.0;
		double z = num11;
		double num12 = num7 - 2.0 * num8 - 2.0 * num9 - num10;
		if (num12 < 0.01)
		{
			num12 = 0.01;
		}
		double num13 = ((secondaryAltSecondaryBeamDetailingViewModel_0.BottomQuantity <= 1) ? 0.0 : (num12 / 2.0));
		XYZ xYZ5 = endPoint + xYZ4 * double_ + xYZ * num4;
		xYZ2 = endPoint2 + xYZ4 * double_ - xYZ * num5;
		bool flag = secondaryAltSecondaryBeamDetailingViewModel_0.LeftSupport == null || num2 < num8;
		bool flag2 = secondaryAltSecondaryBeamDetailingViewModel_0.RightSupport == null || num3 < num8;
		XYZ xYZ6 = xYZ5 + xYZ4 * num13;
		xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, num11);
		XYZ xYZ7 = xYZ2 + xYZ4 * num13;
		xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, z);
		double val = Math.Max(15.0 * num10, 150.0 * num);
		double num14 = 0.0;
		if (!flag)
		{
			double val2 = num2 - num8;
			num14 = Math.Min(val, val2);
			if (!(num14 >= 0.0))
			{
				num14 = 0.0;
			}
			xYZ6 -= xYZ * num14;
		}
		else
		{
			xYZ6 = endPoint + xYZ * double_2 + xYZ4 * double_ + xYZ4 * num13 + xYZ * num8;
			xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, num11);
		}
		double num15 = 0.0;
		if (!flag2)
		{
			double val3 = num3 - num8;
			num15 = Math.Min(val, val3);
			if (!(num15 >= 0.0))
			{
				num15 = 0.0;
			}
			xYZ7 += xYZ * num15;
		}
		else
		{
			xYZ7 = endPoint2 + xYZ * double_3 + xYZ4 * double_ + xYZ4 * num13 - xYZ * num8;
			xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, z);
		}
		List<Curve> curves = new List<Curve> { Line.CreateBound(xYZ6, xYZ7) };
		try
		{
			int bottomQuantity = secondaryAltSecondaryBeamDetailingViewModel_0.BottomQuantity;
			Rebar rebar = RebarApiCompat.CreateFromCurves(hiiHGIZNxbP, RebarStyle.Standard, rebarBarType_0, null, null, familyInstance_0, norm, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				if (bottomQuantity > 1)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(bottomQuantity, num12, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				kbkHGMUkOQf(rebar, secondaryAltSecondaryBeamDetailingViewModel_0, familyInstance_0);
				XbjHhZU6Q21 = rebar;
			}
		}
		catch (Exception)
		{
		}
	}

	private Rebar jbiHGihZ7mN(FamilyInstance familyInstance_0, SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0, RebarBarType rebarBarType_0)
	{
		Line line = (familyInstance_0.Location as LocationCurve)?.Curve as Line;
		if (!(line == null))
		{
			double num = 0.0032808398950131233;
			XYZ endPoint = line.GetEndPoint(0);
			XYZ xYZ = (line.GetEndPoint(1) - endPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ basisZ = XYZ.BasisZ;
			XYZ xYZ2 = xYZ.CrossProduct(basisZ);
			if (xYZ2.IsZeroLength())
			{
				basisZ = XYZ.BasisX;
				xYZ2 = xYZ.CrossProduct(basisZ);
			}
			XYZ xYZ3 = xYZ2.Normalize();
			double num2 = Cover * num;
			double spacing = secondaryAltSecondaryBeamDetailingViewModel_0.StirrupSpacing * num;
			XYZ xyz_ = endPoint + xYZ * 0.1;
			double num3 = z3wHGlRWo0e(familyInstance_0, xyz_, bool_2: true);
			double num4 = z3wHGlRWo0e(familyInstance_0, xyz_, bool_2: false);
			T6cHGeU1Sk9(familyInstance_0, line, xYZ, xYZ3, out var double_, out var _, out var _);
			double num5 = secondaryAltSecondaryBeamDetailingViewModel_0.Width * num;
			double num6 = num3 - num2;
			double num7 = num4 + num2;
			double num8 = num5 - 2.0 * num2;
			if (!(num8 >= 0.05))
			{
				num8 = 0.1;
			}
			double num9 = num8 / 2.0;
			double num10 = secondaryAltSecondaryBeamDetailingViewModel_0.LeftOverlap * num;
			double num11 = secondaryAltSecondaryBeamDetailingViewModel_0.RightOverlap * num;
			double num12 = 50.0 * num;
			double num13 = num10 + num12;
			double num14 = num11 + num12;
			double num15 = line.Length - num13 - num14;
			if (num15 > 0.0)
			{
				XYZ xYZ4 = endPoint + xYZ * num13 + xYZ3 * double_;
				try
				{
					bool num16 = secondaryAltSecondaryBeamDetailingViewModel_0.TopQuantity == 1 && secondaryAltSecondaryBeamDetailingViewModel_0.BottomQuantity == 1;
					bool flag = secondaryAltSecondaryBeamDetailingViewModel_0.IsShallowBeam || secondaryAltSecondaryBeamDetailingViewModel_0.Height < 150.0;
					bool flag2 = secondaryAltSecondaryBeamDetailingViewModel_0.Width < 150.0;
					bool num17 = num16 | flag | flag2;
					List<Curve> list = new List<Curve>();
					Rebar rebar = null;
					if (num17)
					{
						RebarHookType rebarHookType = AllHookTypes.FirstOrDefault((RebarHookType h) => h.Name == secondaryAltSecondaryBeamDetailingViewModel_0.SelectedCHookName) ?? SelectedCTieHook ?? AllHookTypes.FirstOrDefault();
						if (flag)
						{
							double z = (num6 + num7) / 2.0;
							XYZ endpoint = new XYZ(xYZ4.X - xYZ3.X * num9, xYZ4.Y - xYZ3.Y * num9, z);
							XYZ endpoint2 = new XYZ(xYZ4.X + xYZ3.X * num9, xYZ4.Y + xYZ3.Y * num9, z);
							list.Add(Line.CreateBound(endpoint, endpoint2));
							rebar = RebarApiCompat.CreateFromCurves(hiiHGIZNxbP, RebarStyle.StirrupTie, rebarBarType_0, rebarHookType, rebarHookType, familyInstance_0, xYZ, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
						}
						else
						{
							XYZ xYZ5 = xYZ4;
							XYZ endpoint3 = new XYZ(xYZ5.X, xYZ5.Y, num7);
							XYZ endpoint4 = new XYZ(xYZ5.X, xYZ5.Y, num6);
							list.Add(Line.CreateBound(endpoint3, endpoint4));
							rebar = RebarApiCompat.CreateFromCurves(hiiHGIZNxbP, RebarStyle.StirrupTie, rebarBarType_0, rebarHookType, rebarHookType, familyInstance_0, xYZ, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
						}
					}
					else
					{
						XYZ xYZ6 = new XYZ(xYZ4.X, xYZ4.Y, num7) - xYZ3 * num9;
						XYZ xYZ7 = new XYZ(xYZ4.X, xYZ4.Y, num7) + xYZ3 * num9;
						XYZ xYZ8 = new XYZ(xYZ4.X, xYZ4.Y, num6) + xYZ3 * num9;
						XYZ xYZ9 = new XYZ(xYZ4.X, xYZ4.Y, num6) - xYZ3 * num9;
						list.Add(Line.CreateBound(xYZ9, xYZ6));
						list.Add(Line.CreateBound(xYZ6, xYZ7));
						list.Add(Line.CreateBound(xYZ7, xYZ8));
						list.Add(Line.CreateBound(xYZ8, xYZ9));
						RebarHookType rebarHookType2 = AllHookTypes.FirstOrDefault((RebarHookType h) => h.Name == secondaryAltSecondaryBeamDetailingViewModel_0.SelectedClosedHookName) ?? SelectedClosedStirrupHook ?? AllHookTypes.FirstOrDefault();
						rebar = RebarApiCompat.CreateFromCurves(hiiHGIZNxbP, RebarStyle.StirrupTie, rebarBarType_0, rebarHookType2, rebarHookType2, familyInstance_0, xYZ, list, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					}
					if (rebar != null)
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, num15, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						kbkHGMUkOQf(rebar, secondaryAltSecondaryBeamDetailingViewModel_0, familyInstance_0);
					}
					return rebar;
				}
				catch (Exception)
				{
					return null;
				}
			}
			return null;
		}
		return null;
	}

	private void T6cHGeU1Sk9(FamilyInstance familyInstance_0, Line line_0, XYZ xyz_0, XYZ xyz_1, out double double_4, out double double_5, out double double_6)
	{
		double_4 = 0.0;
		double_5 = 0.0;
		double_6 = 0.0;
		if (familyInstance_0 == null || line_0 == null)
		{
			return;
		}
		BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		double length = line_0.Length;
		XYZ endPoint = line_0.GetEndPoint(0);
		XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		IntersectionResult intersectionResult = Line.CreateUnbound(endPoint, xyz_0).Project(xYZ);
		if (intersectionResult != null)
		{
			XYZ xYZ2 = xYZ - intersectionResult.XYZPoint;
			double_4 = xYZ2.DotProduct(xyz_1);
		}
		if (Math.Abs(double_4) > 2.0)
		{
			double_4 = 0.0;
		}
		XYZ[] array = new XYZ[8]
		{
			boundingBoxXYZ.Min,
			boundingBoxXYZ.Max,
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z)
		};
		double num = double.MaxValue;
		double num2 = double.MinValue;
		XYZ[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			double num3 = (array2[i] - endPoint).DotProduct(xyz_0);
			if (!(num3 >= num))
			{
				num = num3;
			}
			if (!(num3 <= num2))
			{
				num2 = num3;
			}
		}
		double_5 = num;
		double_6 = num2 - length;
		if (!(double_5 >= -3.0))
		{
			double_5 = -1.0;
		}
		if (!(double_6 <= 3.0))
		{
			double_6 = 1.0;
		}
	}

	private double z3wHGlRWo0e(Element element_0, XYZ xyz_0, bool bool_2)
	{
		if (element_0 != null)
		{
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					if (!(item is GeometryInstance { Transform: var transform } geometryInstance))
					{
						continue;
					}
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (!(symbolGeometry != null))
					{
						continue;
					}
					foreach (GeometryObject item2 in symbolGeometry)
					{
						if (!(item2 is Solid { Volume: >0.0 } solid))
						{
							continue;
						}
						double num = (bool_2 ? (-99999) : 99999);
						foreach (Face face in solid.Faces)
						{
							if (!(face is PlanarFace planarFace))
							{
								continue;
							}
							XYZ xYZ = transform.OfVector(planarFace.FaceNormal).Normalize();
							if (!bool_2 || !(xYZ.Z > 0.5))
							{
								if (!bool_2 && xYZ.Z < -0.5)
								{
									double z = transform.OfPoint(planarFace.Origin).Z;
									if (z < num)
									{
										num = z;
									}
								}
							}
							else
							{
								double z2 = transform.OfPoint(planarFace.Origin).Z;
								if (z2 > num)
								{
									num = z2;
								}
							}
						}
						if (!(Math.Abs(num) >= 10000.0))
						{
							return num;
						}
					}
				}
				foreach (GeometryObject item3 in geometryElement)
				{
					if (!(item3 is Solid { Volume: >0.0 } solid2))
					{
						continue;
					}
					double num2 = (bool_2 ? (-99999) : 99999);
					foreach (Face face2 in solid2.Faces)
					{
						if (!(face2 is PlanarFace planarFace2))
						{
							continue;
						}
						if (!bool_2 || planarFace2.FaceNormal.Z <= 0.5)
						{
							if (!bool_2 && planarFace2.FaceNormal.Z < -0.5)
							{
								double z3 = planarFace2.Origin.Z;
								if (z3 < num2)
								{
									num2 = z3;
								}
							}
						}
						else
						{
							double z4 = planarFace2.Origin.Z;
							if (z4 > num2)
							{
								num2 = z4;
							}
						}
					}
					if (!(Math.Abs(num2) >= 10000.0))
					{
						return num2;
					}
				}
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return xyz_0.Z;
			}
			if (!bool_2)
			{
				return boundingBoxXYZ.Min.Z;
			}
			return boundingBoxXYZ.Max.Z;
		}
		return xyz_0.Z;
	}

	private void kbkHGMUkOQf(Rebar rebar_1, SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0, FamilyInstance familyInstance_0 = null)
	{
		if (rebar_1 == null)
		{
			return;
		}
		string value = secondaryAltSecondaryBeamDetailingViewModel_0?.Mark;
		if (AssignHostMarkToPartition && !string.IsNullOrEmpty(value))
		{
			Parameter parameter = rebar_1.LookupParameter("Partition");
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(value);
			}
		}
		if (!string.IsNullOrEmpty(CommentText))
		{
			Parameter parameter2 = rebar_1.LookupParameter("Comments");
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(CommentText);
			}
		}
		if (string.IsNullOrEmpty(SelectedDirectionParameter) || !(SelectedDirectionParameter != "(Không gán)") || !(SelectedDirectionParameter != "<None>"))
		{
			return;
		}
		try
		{
			Parameter parameter3 = rebar_1.LookupParameter(SelectedDirectionParameter);
			if (parameter3 != null && !parameter3.IsReadOnly)
			{
				string value2 = G9mHG9BKiYV(secondaryAltSecondaryBeamDetailingViewModel_0, familyInstance_0);
				parameter3.Set(value2);
			}
		}
		catch
		{
		}
	}

	private string G9mHG9BKiYV(SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0, FamilyInstance familyInstance_0)
	{
		XYZ xYZ = XYZ.BasisX;
		if (secondaryAltSecondaryBeamDetailingViewModel_0 == null || secondaryAltSecondaryBeamDetailingViewModel_0.StartPoint == null || secondaryAltSecondaryBeamDetailingViewModel_0.EndPoint == null)
		{
			if (familyInstance_0?.Location is LocationCurve { Curve: Line curve })
			{
				xYZ = curve.Direction;
			}
		}
		else
		{
			XYZ xYZ2 = secondaryAltSecondaryBeamDetailingViewModel_0.EndPoint - secondaryAltSecondaryBeamDetailingViewModel_0.StartPoint;
			if (!xYZ2.IsZeroLength())
			{
				xYZ = xYZ2.Normalize();
			}
		}
		double num = Math.Abs(xYZ.X);
		double num2 = Math.Abs(xYZ.Y);
		if (num <= 0.9)
		{
			if (num2 <= 0.9)
			{
				return DirectionOtherText;
			}
			return DirectionYText;
		}
		return DirectionXText;
	}

	private void xV1HGxlyrPA()
	{
		RebarParameterList.Clear();
		HashSet<string> BtRZmCaTJHU = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		bVJHGfOwfQ3("(Không gán)");
		bVJHGfOwfQ3("BS_REBAR_DIRECTION");
		bVJHGfOwfQ3("HT_REBAR_DIRECTION");
		bVJHGfOwfQ3("Comments");
		bVJHGfOwfQ3("Mark");
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"A", "B", "C", "D", "E", "F", "G", "H", "J", "K",
			"O", "R", "Total Bar Length", "Bar Length", "Total Length", "Length", "Hook Length", "Estimated Reinforcement Volume", "Reinforcement Volume"
		};
		try
		{
			DefinitionBindingMapIterator definitionBindingMapIterator = hiiHGIZNxbP.ParameterBindings.ForwardIterator();
			while (definitionBindingMapIterator.MoveNext())
			{
				if (!(definitionBindingMapIterator.Current is InstanceBinding instanceBinding))
				{
					continue;
				}
				bool flag = false;
				foreach (Category category in instanceBinding.Categories)
				{
					if (category.Id.bqynAg4Pog4() == -2009000)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					string name = definitionBindingMapIterator.Key.Name;
					if (!hashSet.Contains(name))
					{
						bVJHGfOwfQ3(name);
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			Rebar rebar = new FilteredElementCollector(hiiHGIZNxbP).OfClass(typeof(Rebar)).Cast<Rebar>().FirstOrDefault();
			if (rebar != null)
			{
				foreach (Parameter parameter in rebar.Parameters)
				{
					if (!parameter.IsReadOnly && parameter.StorageType == StorageType.String)
					{
						string name2 = parameter.Definition.Name;
						if (!hashSet.Contains(name2))
						{
							bVJHGfOwfQ3(name2);
						}
					}
				}
			}
		}
		catch
		{
		}
		if (RebarParameterList.Contains("BS_REBAR_DIRECTION"))
		{
			SelectedDirectionParameter = "BS_REBAR_DIRECTION";
		}
		else if (RebarParameterList.Contains("HT_REBAR_DIRECTION"))
		{
			SelectedDirectionParameter = "HT_REBAR_DIRECTION";
		}
		else
		{
			SelectedDirectionParameter = "(Không gán)";
		}
		void bVJHGfOwfQ3(string string_8)
		{
			if (!string.IsNullOrEmpty(string_8) && !BtRZmCaTJHU.Contains(string_8))
			{
				RebarParameterList.Add(string_8);
				BtRZmCaTJHU.Add(string_8);
			}
		}
	}

	private double DfNHGmjBiey(string string_8)
	{
		if (string.IsNullOrEmpty(string_8))
		{
			return 10.0;
		}
		if (!double.TryParse(string_8.Replace("D", "").Replace("T", "").Replace("Φ", "")
			.Replace("d", ""), out var result))
		{
			return 10.0;
		}
		return result;
	}

	private RebarBarType pexHGjgt5hT(string string_8)
	{
		return new FilteredElementCollector(hiiHGIZNxbP).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => x.Name == string_8 || x.Name.Contains(string_8));
	}

	private void qQUHGNHwNEZ(double double_4, double double_5, double double_6, double double_7, string string_8, double double_8, ObservableCollection<PreviewLineItem> observableCollection_11)
	{
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = double_4,
			Y1 = double_5,
			X2 = double_4 + double_6,
			Y2 = double_5,
			Stroke = string_8,
			Thickness = double_8
		});
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = double_4 + double_6,
			Y1 = double_5,
			X2 = double_4 + double_6,
			Y2 = double_5 + double_7,
			Stroke = string_8,
			Thickness = double_8
		});
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = double_4 + double_6,
			Y1 = double_5 + double_7,
			X2 = double_4,
			Y2 = double_5 + double_7,
			Stroke = string_8,
			Thickness = double_8
		});
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = double_4,
			Y1 = double_5 + double_7,
			X2 = double_4,
			Y2 = double_5,
			Stroke = string_8,
			Thickness = double_8
		});
	}

	private void odhHGcAxuBL(double double_4, double double_5, double double_6, string string_8, ObservableCollection<PreviewLineItem> observableCollection_11)
	{
		int num = 16;
		for (int i = 0; i < num; i++)
		{
			double num2 = Math.PI * 2.0 * (double)i / (double)num;
			double num3 = Math.PI * 2.0 * (double)(i + 1) / (double)num;
			observableCollection_11.Add(new PreviewLineItem
			{
				X1 = double_4 + double_6 * Math.Cos(num2),
				Y1 = double_5 + double_6 * Math.Sin(num2),
				X2 = double_4 + double_6 * Math.Cos(num3),
				Y2 = double_5 + double_6 * Math.Sin(num3),
				Stroke = string_8,
				Thickness = 1.25
			});
		}
	}

	private void qakHGT85Wcl(double double_4, double double_5, double double_6, double double_7, string string_8, ObservableCollection<PreviewLineItem> observableCollection_11, ObservableCollection<PreviewTextItem> observableCollection_12, bool bool_2 = true)
	{
		double num = Math.Min(double_4, double_5);
		double num2 = Math.Max(double_4, double_5);
		double y = ((double_7 <= double_6) ? (double_6 - 2.0) : (double_6 + 2.0));
		double y2 = ((double_7 <= double_6) ? (double_7 - 4.0) : (double_7 + 4.0));
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = num,
			Y1 = y,
			X2 = num,
			Y2 = y2,
			Stroke = "#64748B",
			Thickness = 1.0
		});
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = num2,
			Y1 = y,
			X2 = num2,
			Y2 = y2,
			Stroke = "#64748B",
			Thickness = 1.0
		});
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = num,
			Y1 = double_7,
			X2 = num2,
			Y2 = double_7,
			Stroke = "#94A3B8",
			Thickness = 1.0
		});
		double num3 = 3.5;
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = num - num3,
			Y1 = double_7 + num3,
			X2 = num + num3,
			Y2 = double_7 - num3,
			Stroke = "#CBD5E1",
			Thickness = 1.25
		});
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = num2 - num3,
			Y1 = double_7 + num3,
			X2 = num2 + num3,
			Y2 = double_7 - num3,
			Stroke = "#CBD5E1",
			Thickness = 1.25
		});
		double y3 = ((!bool_2) ? (double_7 + 3.0) : (double_7 - 14.0));
		double x = (num + num2) / 2.0 - (double)string_8.Length * 3.2;
		observableCollection_12.Add(new PreviewTextItem
		{
			X = x,
			Y = y3,
			Text = string_8,
			Color = "#F1F5F9",
			FontSize = 10.0
		});
	}

	private void ar0HG35X0he(double double_4, double double_5, double double_6, double double_7, string string_8, ObservableCollection<PreviewLineItem> observableCollection_11, ObservableCollection<PreviewTextItem> observableCollection_12, bool bool_2 = true)
	{
		double num = Math.Min(double_4, double_5);
		double num2 = Math.Max(double_4, double_5);
		double x = ((double_7 <= double_6) ? (double_6 - 2.0) : (double_6 + 2.0));
		double x2 = ((double_7 <= double_6) ? (double_7 - 4.0) : (double_7 + 4.0));
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = x,
			Y1 = num,
			X2 = x2,
			Y2 = num,
			Stroke = "#64748B",
			Thickness = 1.0
		});
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = x,
			Y1 = num2,
			X2 = x2,
			Y2 = num2,
			Stroke = "#64748B",
			Thickness = 1.0
		});
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = double_7,
			Y1 = num,
			X2 = double_7,
			Y2 = num2,
			Stroke = "#94A3B8",
			Thickness = 1.0
		});
		double num3 = 3.5;
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = double_7 - num3,
			Y1 = num + num3,
			X2 = double_7 + num3,
			Y2 = num - num3,
			Stroke = "#CBD5E1",
			Thickness = 1.25
		});
		observableCollection_11.Add(new PreviewLineItem
		{
			X1 = double_7 - num3,
			Y1 = num2 + num3,
			X2 = double_7 + num3,
			Y2 = num2 - num3,
			Stroke = "#CBD5E1",
			Thickness = 1.25
		});
		double x3 = ((!bool_2) ? (double_7 - (double)string_8.Length * 6.5 - 6.0) : (double_7 + 6.0));
		double y = (num + num2) / 2.0 - 7.0;
		observableCollection_12.Add(new PreviewTextItem
		{
			X = x3,
			Y = y,
			Text = string_8,
			Color = "#F1F5F9",
			FontSize = 10.0
		});
	}

	private void fSfHGZH6In6(double double_4, double double_5, double double_6, string string_8, ObservableCollection<PreviewLineItem> observableCollection_11, ObservableCollection<PreviewTextItem> observableCollection_12)
	{
		qakHGT85Wcl(double_4, double_5, double_6 - 10.0, double_6, string_8, observableCollection_11, observableCollection_12);
	}

	private void lo5HGPjd4Z3(double double_4, double double_5, double double_6, string string_8, ObservableCollection<PreviewLineItem> observableCollection_11, ObservableCollection<PreviewTextItem> observableCollection_12)
	{
		ar0HG35X0he(double_4, double_5, double_6 - 10.0, double_6, string_8, observableCollection_11, observableCollection_12);
	}

	[CompilerGenerated]
	private bool CQcHGRIFeLY(RebarHookType rebarHookType_2)
	{
		return rebarHookType_2.Name == ((SecondaryAltSecondaryBeamDetailingViewModel)bW7HG8Gvv7Y).SelectedClosedHookName;
	}

	[CompilerGenerated]
	private bool veXHGJSY9Dn(RebarHookType rebarHookType_2)
	{
		return rebarHookType_2.Name == ((SecondaryAltSecondaryBeamDetailingViewModel)bW7HG8Gvv7Y).SelectedCHookName;
	}

	[CompilerGenerated]
	private void Pt9HGDTrPA5(object object_3)
	{
		ox5HB3cpfT3();
	}

	[CompilerGenerated]
	private void llUHGbQXVkB(object object_3)
	{
		EEnHBZZH5f9();
	}

	[CompilerGenerated]
	private void QotHGvNOSNO(object object_3)
	{
		rE7HBPWRVJ1();
	}

	[CompilerGenerated]
	private void wQJHGBdVBVg(object object_3)
	{
		CreateReinforcement();
		(object_3 as Window)?.Close();
	}

	[CompilerGenerated]
	private void qwgHGGK8hCW(object object_3)
	{
		n6WHB2x8Rbh(object_3 as Window);
	}

	[CompilerGenerated]
	private void YlUHGhgGWlg(object object_3)
	{
		r8CHByQahex(object_3 as Window);
	}

	[CompilerGenerated]
	private void VqIHGw2w3jL(object object_3)
	{
		LVgHB4Vm6Cg(object_3 as Window);
	}

	[CompilerGenerated]
	private void oo8HGQIIdfv(object object_3)
	{
		yfKHBRggytU();
	}

	[CompilerGenerated]
	private void SKwHG61771Q(object object_3)
	{
		kDrHBJYhycn();
	}

	[CompilerGenerated]
	private bool oagHGr5kME9(SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0)
	{
		return secondaryAltSecondaryBeamDetailingViewModel_0 != SelectedBeam;
	}

	[CompilerGenerated]
	private string WpHHG2uN1B2(SecondaryAltSecondaryBeamDetailingViewModel secondaryAltSecondaryBeamDetailingViewModel_0)
	{
		return PlTHBbMdJ7O(secondaryAltSecondaryBeamDetailingViewModel_0);
	}

	internal static bool AQHjcvwjSoFdxsrvN16Y()
	{
		return tqJPS5wjyiEleQdItTrT == null;
	}
}

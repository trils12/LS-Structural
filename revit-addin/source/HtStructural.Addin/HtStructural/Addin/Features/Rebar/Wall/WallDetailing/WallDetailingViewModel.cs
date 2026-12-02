using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Wall.WallDetailing;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using Wall = Autodesk.Revit.DB.Wall;

public class WallDetailingViewModel : ObservableObject
{
	public class M2XomaZWUdx1EpaROTHd
	{
		[CompilerGenerated]
		private int qunZWLvxpNd;

		[CompilerGenerated]
		private double dqNZWCw7RKf;

		[CompilerGenerated]
		private double zodZWiUFaDo;

		internal static object fsQRvNX8aGu3O22KgYBH;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return qunZWLvxpNd;
			}
			[CompilerGenerated]
			set
			{
				qunZWLvxpNd = value;
			}
		}

		public double X
		{
			[CompilerGenerated]
			get
			{
				return dqNZWCw7RKf;
			}
			[CompilerGenerated]
			set
			{
				dqNZWCw7RKf = value;
			}
		}

		public double Y
		{
			[CompilerGenerated]
			get
			{
				return zodZWiUFaDo;
			}
			[CompilerGenerated]
			set
			{
				zodZWiUFaDo = value;
			}
		}

		internal static bool SdIhIhX8K0WNvkTNOxFl()
		{
			return fsQRvNX8aGu3O22KgYBH == null;
		}
	}

	private class KbUgmcZWeyZBMFrlBBLd
	{
		[CompilerGenerated]
		private double BiaZWlJYuYF;

		[CompilerGenerated]
		private string BPAZWMTVwAs;

		internal static object h1v0CtX84oqi2oHsXcf3;

		public double PositionMm
		{
			[CompilerGenerated]
			get
			{
				return BiaZWlJYuYF;
			}
			[CompilerGenerated]
			set
			{
				BiaZWlJYuYF = value;
			}
		}

		public string Diameter
		{
			[CompilerGenerated]
			get
			{
				return BPAZWMTVwAs;
			}
			[CompilerGenerated]
			set
			{
				BPAZWMTVwAs = value;
			}
		}

		internal static bool zFoGoEX8oEW4t0feaiH2()
		{
			return h1v0CtX84oqi2oHsXcf3 == null;
		}
	}

	private readonly Document GjfUUEciA6k;

	private readonly object eofUU4aWKdg;

	private bool A5eUUorMss8 = true;

	private ObservableCollection<string> FxJUUku6GZU = new ObservableCollection<string>();

	private string HdyUUAolVci = "Comments";

	private string OCJUUFWaO0e;

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewShapeItem> QwCUUYmQmR6 = new ObservableCollection<PreviewShapeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> TGrUUdnZdx6 = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> Ab0UUph7WAe = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewShapeItem> QA3UUtCnJb3 = new ObservableCollection<PreviewShapeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> IHYUUzIOgsp = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> AfVULV3kMBW = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewShapeItem> FwsULnEIdak = new ObservableCollection<PreviewShapeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> gKZULsOoM03 = new ObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> SsyULHt9wNG = new ObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private Action? CnTULUNZPoT;

	[CompilerGenerated]
	private List<string> j2OULLU19M0 = new List<string>();

	[CompilerGenerated]
	private List<string> HkTULCsh8Os = new List<string>();

	[CompilerGenerated]
	private readonly List<WallStirrupShapeType> QKeULiUcm36 = Enum.GetValues(typeof(WallStirrupShapeType)).Cast<WallStirrupShapeType>().ToList();

	private static Dictionary<string, Color> YZ4ULewFSYf;

	private static Random TypULlqpODM;

	private string WYrULMDr4P7 = "General";

	private string NrpUL9VUKSw = "MainStirrup";

	private double MRFULxIX8Oa;

	private double GL1ULmQ53dh;

	private bool eE5ULjJoobn;

	private double xSAULNe0bBx;

	private double MAHULcAcMl7;

	private bool YgmULTt5RHJ;

	private double UCoUL3UBhiv;

	private double MTHULZQOEsp;

	private bool MKHULPlrAus;

	private object XrSULRrFZVN;

	private bool KFdULJ3JYO2;

	private object VSDULD9TWOI;

	[CompilerGenerated]
	private readonly ICommand FIdULbPWa6j;

	[CompilerGenerated]
	private readonly ICommand kJjULvDjhU6;

	[CompilerGenerated]
	private readonly ICommand wdHULBpJopd;

	[CompilerGenerated]
	private readonly ICommand EduULGJW7pA;

	[CompilerGenerated]
	private readonly ICommand QsnULhHGDu9;

	[CompilerGenerated]
	private readonly ICommand s1mULwCg2ke;

	[CompilerGenerated]
	private readonly ICommand KZmULQhHEhE;

	[CompilerGenerated]
	private readonly ICommand BxqUL6YAZS9;

	[CompilerGenerated]
	private List<M2XomaZWUdx1EpaROTHd> sG1ULr1eSJX = new List<M2XomaZWUdx1EpaROTHd>();

	private List<int> AruULXFjeAv = new List<int>();

	[CompilerGenerated]
	private Action dp0UL0onKr5;

	internal static object LOpeowwcdhx5vTGYtlqb;

	public bool EnableAutoPartition
	{
		get
		{
			return A5eUUorMss8;
		}
		set
		{
			A5eUUorMss8 = value;
			OnPropertyChanged("EnableAutoPartition");
		}
	}

	public ObservableCollection<string> AvailableRebarParameters
	{
		get
		{
			return FxJUUku6GZU;
		}
		set
		{
			FxJUUku6GZU = value;
			OnPropertyChanged("AvailableRebarParameters");
		}
	}

	public string SelectedLevelParameter
	{
		get
		{
			return HdyUUAolVci;
		}
		set
		{
			HdyUUAolVci = value;
			OnPropertyChanged("SelectedLevelParameter");
		}
	}

	public string SelectedQuantityParameter
	{
		get
		{
			return OCJUUFWaO0e;
		}
		set
		{
			OCJUUFWaO0e = value;
			OnPropertyChanged("SelectedQuantityParameter");
		}
	}

	public ObservableCollection<PreviewShapeItem> CanvasShapes
	{
		[CompilerGenerated]
		get
		{
			return QwCUUYmQmR6;
		}
	}

	public ObservableCollection<PreviewLineItem> CanvasLines
	{
		[CompilerGenerated]
		get
		{
			return TGrUUdnZdx6;
		}
	}

	public ObservableCollection<PreviewTextItem> CanvasTexts
	{
		[CompilerGenerated]
		get
		{
			return Ab0UUph7WAe;
		}
	}

	public ObservableCollection<PreviewShapeItem> SectionShapes
	{
		[CompilerGenerated]
		get
		{
			return QA3UUtCnJb3;
		}
	}

	public ObservableCollection<PreviewLineItem> SectionLines
	{
		[CompilerGenerated]
		get
		{
			return IHYUUzIOgsp;
		}
	}

	public ObservableCollection<PreviewTextItem> SectionTexts
	{
		[CompilerGenerated]
		get
		{
			return AfVULV3kMBW;
		}
	}

	public ObservableCollection<PreviewShapeItem> SectionCompareShapes
	{
		[CompilerGenerated]
		get
		{
			return FwsULnEIdak;
		}
	}

	public ObservableCollection<PreviewLineItem> SectionCompareLines
	{
		[CompilerGenerated]
		get
		{
			return gKZULsOoM03;
		}
	}

	public ObservableCollection<PreviewTextItem> SectionCompareTexts
	{
		[CompilerGenerated]
		get
		{
			return SsyULHt9wNG;
		}
	}

	public Action? RequestCloseWindow
	{
		[CompilerGenerated]
		get
		{
			return CnTULUNZPoT;
		}
		[CompilerGenerated]
		set
		{
			CnTULUNZPoT = value;
		}
	}

	public WallDetailModel Model => (WallDetailModel)eofUU4aWKdg;

	public ObservableCollection<WallMainRebarConfig> MainRebarList => ((WallDetailModel)eofUU4aWKdg).MainRebarList;

	public ObservableCollection<WallStirrupConfig> StirrupList => ((WallDetailModel)eofUU4aWKdg).StirrupList;

	public List<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return j2OULLU19M0;
		}
		[CompilerGenerated]
		private set
		{
			j2OULLU19M0 = value;
		}
	}

	public List<string> HookTypes
	{
		[CompilerGenerated]
		get
		{
			return HkTULCsh8Os;
		}
		[CompilerGenerated]
		private set
		{
			HkTULCsh8Os = value;
		}
	}

	public List<WallStirrupShapeType> StirrupTypes
	{
		[CompilerGenerated]
		get
		{
			return QKeULiUcm36;
		}
	}

	public string CurrentMode
	{
		get
		{
			return WYrULMDr4P7;
		}
		set
		{
			WYrULMDr4P7 = value;
			OnPropertyChanged("CurrentMode");
			P08UUiuViGG();
			if (WYrULMDr4P7 == "AssignInfo")
			{
				skLUHFdrGRe();
			}
		}
	}

	public bool IsGeneralTabSelected => CurrentMode == "General";

	public bool IsMainTabSelected => CurrentMode == "Main";

	public bool IsStirrupTabSelected => CurrentMode == "Stirrup";

	public bool IsAssignInfoTabSelected => CurrentMode == "AssignInfo";

	public string CurrentStirrupMode
	{
		get
		{
			return NrpUL9VUKSw;
		}
		set
		{
			NrpUL9VUKSw = value;
			OnPropertyChanged("CurrentStirrupMode");
			vltUUe3shna();
		}
	}

	public bool IsStirrupMainSelected => CurrentStirrupMode == "MainStirrup";

	public bool IsStirrupEndZoneSelected => CurrentStirrupMode == "EndZoneStirrup";

	public bool IsStirrupHookSelected => CurrentStirrupMode == "HookStirrup";

	public double TopAnchorTextBoxX
	{
		get
		{
			return MRFULxIX8Oa;
		}
		set
		{
			MRFULxIX8Oa = value;
			OnPropertyChanged("TopAnchorTextBoxX");
		}
	}

	public double TopAnchorTextBoxY
	{
		get
		{
			return GL1ULmQ53dh;
		}
		set
		{
			GL1ULmQ53dh = value;
			OnPropertyChanged("TopAnchorTextBoxY");
		}
	}

	public bool IsTopAnchorTextBoxVisible
	{
		get
		{
			return eE5ULjJoobn;
		}
		set
		{
			eE5ULjJoobn = value;
			OnPropertyChanged("IsTopAnchorTextBoxVisible");
		}
	}

	public double DowelBendTextBoxX
	{
		get
		{
			return xSAULNe0bBx;
		}
		set
		{
			xSAULNe0bBx = value;
			OnPropertyChanged("DowelBendTextBoxX");
		}
	}

	public double DowelBendTextBoxY
	{
		get
		{
			return MAHULcAcMl7;
		}
		set
		{
			MAHULcAcMl7 = value;
			OnPropertyChanged("DowelBendTextBoxY");
		}
	}

	public bool IsDowelBendTextBoxVisible
	{
		get
		{
			return YgmULTt5RHJ;
		}
		set
		{
			YgmULTt5RHJ = value;
			OnPropertyChanged("IsDowelBendTextBoxVisible");
		}
	}

	public double FoundationHeightTextBoxX
	{
		get
		{
			return UCoUL3UBhiv;
		}
		set
		{
			UCoUL3UBhiv = value;
			OnPropertyChanged("FoundationHeightTextBoxX");
		}
	}

	public double FoundationHeightTextBoxY
	{
		get
		{
			return MTHULZQOEsp;
		}
		set
		{
			MTHULZQOEsp = value;
			OnPropertyChanged("FoundationHeightTextBoxY");
		}
	}

	public bool IsFoundationHeightTextBoxVisible
	{
		get
		{
			return MKHULPlrAus;
		}
		set
		{
			MKHULPlrAus = value;
			OnPropertyChanged("IsFoundationHeightTextBoxVisible");
		}
	}

	public WallMainRebarConfig SelectedMainRebar
	{
		get
		{
			return (WallMainRebarConfig)XrSULRrFZVN;
		}
		set
		{
			if (XrSULRrFZVN != null)
			{
				((ObservableObject)XrSULRrFZVN).PropertyChanged -= anyUHpXhNYr;
			}
			XrSULRrFZVN = value;
			OnPropertyChanged("SelectedMainRebar");
			if (XrSULRrFZVN != null)
			{
				((ObservableObject)XrSULRrFZVN).PropertyChanged += anyUHpXhNYr;
				DrawSection(value.StoryIndex);
				IM3UUctMrxJ(value.StoryIndex);
			}
		}
	}

	public WallStirrupConfig SelectedStirrup
	{
		get
		{
			return (WallStirrupConfig)VSDULD9TWOI;
		}
		set
		{
			if (VSDULD9TWOI != null)
			{
				((ObservableObject)VSDULD9TWOI).PropertyChanged -= IK9UHt6vOf7;
			}
			VSDULD9TWOI = value;
			OnPropertyChanged("SelectedStirrup");
			if (VSDULD9TWOI != null)
			{
				((ObservableObject)VSDULD9TWOI).PropertyChanged += IK9UHt6vOf7;
				DrawSection(((WallStirrupConfig)VSDULD9TWOI).StoryIndex);
			}
		}
	}

	public ICommand SelectModeCommand
	{
		[CompilerGenerated]
		get
		{
			return FIdULbPWa6j;
		}
	}

	public ICommand SelectStirrupModeCommand
	{
		[CompilerGenerated]
		get
		{
			return kJjULvDjhU6;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return wdHULBpJopd;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return EduULGJW7pA;
		}
	}

	public ICommand CopyMainRebarToSameSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return QsnULhHGDu9;
		}
	}

	public ICommand CopyStirrupToSameSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return s1mULwCg2ke;
		}
	}

	public ICommand PickHookPointsCommand
	{
		[CompilerGenerated]
		get
		{
			return KZmULQhHEhE;
		}
	}

	public ICommand ClearStirrupPickCommand
	{
		[CompilerGenerated]
		get
		{
			return BxqUL6YAZS9;
		}
	}

	public List<M2XomaZWUdx1EpaROTHd> SnapPoints
	{
		[CompilerGenerated]
		get
		{
			return sG1ULr1eSJX;
		}
		[CompilerGenerated]
		set
		{
			sG1ULr1eSJX = value;
		}
	}

	public event Action StartCanvasPickRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = dp0UL0onKr5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref dp0UL0onKr5, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = dp0UL0onKr5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref dp0UL0onKr5, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private void ljAUHAdvmyZ()
	{
		if (GjfUUEciA6k != null)
		{
			List<string> list = (from RebarBarType x in new FilteredElementCollector(GjfUUEciA6k).OfClass(typeof(RebarBarType))
				select x.Name into x
				orderby x
				select x).ToList();
			if (!list.Any())
			{
				BarDiameters = new List<string> { "D10", "D12", "D14", "D16", "D18", "D20", "D22", "D25", "D28", "D32" };
			}
			else
			{
				BarDiameters = list;
				OnPropertyChanged("BarDiameters");
			}
			List<string> list2 = (from RebarHookType x in new FilteredElementCollector(GjfUUEciA6k).OfClass(typeof(RebarHookType))
				select x.Name into x
				orderby x
				select x).ToList();
			if (list2.Any())
			{
				HookTypes = list2;
				OnPropertyChanged("HookTypes");
			}
			else
			{
				HookTypes = new List<string> { "Stirrup/Tie - 135 deg.", "Stirrup/Tie Seismic - 135 deg." };
			}
		}
	}

	private void skLUHFdrGRe()
	{
		if (GjfUUEciA6k == null)
		{
			return;
		}
		AvailableRebarParameters.Clear();
		List<string> list = new List<string> { "", "Comments", "Partition", "Mark", "Image", "Schedule Level" };
		HashSet<string> hashSet = new HashSet<string>(list);
		foreach (string item in list)
		{
			AvailableRebarParameters.Add(item);
		}
		try
		{
			if (!(new FilteredElementCollector(GjfUUEciA6k).OfCategory(BuiltInCategory.OST_Rebar).WhereElementIsNotElementType().FirstElement() is Rebar rebar))
			{
				DefinitionBindingMapIterator definitionBindingMapIterator = GjfUUEciA6k.ParameterBindings.ForwardIterator();
				while (definitionBindingMapIterator.MoveNext())
				{
					Definition key = definitionBindingMapIterator.Key;
					if (definitionBindingMapIterator.Current is ElementBinding elementBinding && elementBinding.Categories.Contains(GjfUUEciA6k.Settings.Categories.get_Item(BuiltInCategory.OST_Rebar)) && !hashSet.Contains(key.Name))
					{
						AvailableRebarParameters.Add(key.Name);
						hashSet.Add(key.Name);
					}
				}
				return;
			}
			foreach (Parameter parameter in rebar.Parameters)
			{
				if (!parameter.IsReadOnly && parameter.Definition != null)
				{
					string name = parameter.Definition.Name;
					if (!hashSet.Contains(name))
					{
						AvailableRebarParameters.Add(name);
						hashSet.Add(name);
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void uvZUHYyN8YJ(Rebar rebar_0)
	{
		if (rebar_0 == null || GjfUUEciA6k == null)
		{
			return;
		}
		try
		{
			foreach (View3D item in (from View3D v in new FilteredElementCollector(GjfUUEciA6k).OfClass(typeof(View3D))
				where !v.IsTemplate
				select v).ToList())
			{
				try
				{
					MethodInfo method = rebar_0.GetType().GetMethod("SetSolidInView");
					if (method != null)
					{
						method.Invoke(rebar_0, new object[2] { item, true });
					}
					MethodInfo method2 = rebar_0.GetType().GetMethod("SetUnobscuredInView");
					if (method2 != null)
					{
						method2.Invoke(rebar_0, new object[2] { item, true });
					}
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

	private void mTaUHdOLUop(Rebar rebar_0)
	{
		if (rebar_0 == null)
		{
			return;
		}
		try
		{
			string name = rebar_0.Name;
			ElementId typeId = rebar_0.GetTypeId();
			if (GjfUUEciA6k.GetElement(typeId) is RebarBarType rebarBarType)
			{
				name = rebarBarType.Name;
			}
			if (!YZ4ULewFSYf.ContainsKey(name))
			{
				byte red = (byte)TypULlqpODM.Next(50, 200);
				byte green = (byte)TypULlqpODM.Next(50, 200);
				byte blue = (byte)TypULlqpODM.Next(50, 200);
				YZ4ULewFSYf[name] = new Color(red, green, blue);
			}
			Color color = YZ4ULewFSYf[name];
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetProjectionLineColor(color);
			overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
			FillPatternElement fillPatternElement = new FilteredElementCollector(GjfUUEciA6k).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement x) => x.GetFillPattern().IsSolidFill);
			if (fillPatternElement != null)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(fillPatternElement.Id);
			}
			GjfUUEciA6k.ActiveView.SetElementOverrides(rebar_0.Id, overrideGraphicSettings);
		}
		catch
		{
		}
	}

	private void anyUHpXhNYr(object sender, PropertyChangedEventArgs e)
	{
		if (XrSULRrFZVN == null)
		{
			return;
		}
		if (!KFdULJ3JYO2 && ((WallMainRebarConfig)XrSULRrFZVN).IsUniform)
		{
			if (e.PropertyName == "TotalQuantity")
			{
				KFdULJ3JYO2 = true;
				try
				{
					if (((WallMainRebarConfig)XrSULRrFZVN).TotalQuantity > 1)
					{
						double num = ((WallMainRebarConfig)XrSULRrFZVN).SectionH - 2.0 * ((WallDetailModel)eofUU4aWKdg).Cover;
						if (num > 0.0)
						{
							((WallMainRebarConfig)XrSULRrFZVN).PrimarySpacing = Math.Floor(num / (double)(((WallMainRebarConfig)XrSULRrFZVN).TotalQuantity - 1));
						}
					}
				}
				finally
				{
					KFdULJ3JYO2 = false;
				}
			}
			else if (e.PropertyName == "PrimarySpacing")
			{
				KFdULJ3JYO2 = true;
				try
				{
					if (((WallMainRebarConfig)XrSULRrFZVN).PrimarySpacing > 0.0)
					{
						double num2 = ((WallMainRebarConfig)XrSULRrFZVN).SectionH - 2.0 * ((WallDetailModel)eofUU4aWKdg).Cover;
						if (num2 > 0.0)
						{
							((WallMainRebarConfig)XrSULRrFZVN).TotalQuantity = (int)(num2 / ((WallMainRebarConfig)XrSULRrFZVN).PrimarySpacing) + 1;
						}
					}
				}
				finally
				{
					KFdULJ3JYO2 = false;
				}
			}
		}
		DrawSection(((WallMainRebarConfig)XrSULRrFZVN).StoryIndex);
		UpdateCanvas();
	}

	private void IK9UHt6vOf7(object sender, PropertyChangedEventArgs e)
	{
		if ((e.PropertyName == "OuterShape" || e.PropertyName == "OuterA" || e.PropertyName == "OuterB" || e.PropertyName == "OuterLap" || e.PropertyName == "EndZoneShape" || e.PropertyName == "EndZoneA" || e.PropertyName == "EndZoneB" || e.PropertyName == "EndZoneLap" || e.PropertyName == "PickPosition") && VSDULD9TWOI != null)
		{
			DrawSection(((WallStirrupConfig)VSDULD9TWOI).StoryIndex);
		}
	}

	private void bDoUHzyEbFn()
	{
		if (SelectedStirrup != null)
		{
			SelectedStirrup.PickPosition = string.Empty;
		}
	}

	public void nuyUUVknroR(double double_6, double double_7)
	{
		if (CurrentStirrupMode != "HookStirrup")
		{
			return;
		}
		double num = 15.0;
		int num2 = -1;
		for (int i = 0; i < SnapPoints.Count; i++)
		{
			M2XomaZWUdx1EpaROTHd m2XomaZWUdx1EpaROTHd = SnapPoints[i];
			if (!(Math.Sqrt(Math.Pow(m2XomaZWUdx1EpaROTHd.X - double_6, 2.0) + Math.Pow(m2XomaZWUdx1EpaROTHd.Y - double_7, 2.0)) >= num))
			{
				num2 = SnapPoints[i].Index;
				break;
			}
		}
		if (num2 == -1)
		{
			return;
		}
		if (!AruULXFjeAv.Contains(num2))
		{
			AruULXFjeAv.Add(num2);
		}
		else
		{
			AruULXFjeAv.Remove(num2);
		}
		if (SelectedStirrup != null)
		{
			DrawSection(SelectedStirrup.StoryIndex);
		}
		if (AruULXFjeAv.Count == 2)
		{
			sLKUUnSmhaV(AruULXFjeAv[0], AruULXFjeAv[1]);
			AruULXFjeAv.Clear();
			if (SelectedStirrup != null)
			{
				DrawSection(SelectedStirrup.StoryIndex);
			}
		}
	}

	private void sLKUUnSmhaV(int int_0, int int_1)
	{
		if (SelectedStirrup == null)
		{
			return;
		}
		int value = Math.Min(int_0, int_1);
		int value2 = Math.Max(int_0, int_1);
		string item = $"{value}-{value2}";
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(SelectedStirrup.PickPosition))
		{
			list = (from p in SelectedStirrup.PickPosition.Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries)
				select p.Trim()).ToList();
		}
		if (list.Contains(item))
		{
			list.Remove(item);
		}
		else
		{
			list.Add(item);
		}
		SelectedStirrup.PickPosition = string.Join("; ", list);
	}

	public WallDetailingViewModel(Document document_1, WallDetailModel wallDetailModel_0)
	{
		GjfUUEciA6k = document_1;
		eofUU4aWKdg = wallDetailModel_0;
		ljAUHAdvmyZ();
		if (StirrupList.Any())
		{
			SelectedStirrup = StirrupList.First();
		}
		FIdULbPWa6j = new BeamRelayCommand((object object_5) =>
		{
			CurrentMode = object_5?.ToString();
		});
		kJjULvDjhU6 = new BeamRelayCommand((object object_5) =>
		{
			CurrentStirrupMode = object_5?.ToString();
		});
		wdHULBpJopd = new BeamRelayCommand((object object_5) =>
		{
			ExecuteApply(object_5 as Window);
		});
		EduULGJW7pA = new BeamRelayCommand((object p) =>
		{
			(p as Window)?.Close();
		});
		QsnULhHGDu9 = new BeamRelayCommand((object object_5) =>
		{
			LGgUUlF5PLZ();
		});
		s1mULwCg2ke = new BeamRelayCommand((object object_5) =>
		{
			XncUUMSSgmJ();
		});
		KZmULQhHEhE = new BeamRelayCommand((object object_5) =>
		{
			MKDUUsCy0kH();
		});
		BxqUL6YAZS9 = new BeamRelayCommand((object object_5) =>
		{
			bDoUHzyEbFn();
		});
		DvBUUU7qJNh();
		((ObservableObject)eofUU4aWKdg).PropertyChanged += l5xUUHST1UY;
		UpdateCanvas();
	}

	private void MKDUUsCy0kH()
	{
		dp0UL0onKr5?.Invoke();
	}

	private void l5xUUHST1UY(object sender, PropertyChangedEventArgs e)
	{
		UpdateCanvas();
	}

	private void DvBUUU7qJNh()
	{
		((WallDetailModel)eofUU4aWKdg).MainRebarList.Clear();
		((WallDetailModel)eofUU4aWKdg).StirrupList.Clear();
		foreach (WallStory story in ((WallDetailModel)eofUU4aWKdg).Stories)
		{
			WallMainRebarConfig wallMainRebarConfig2 = new WallMainRebarConfig
			{
				StoryIndex = story.Index,
				StoryName = story.LevelName,
				SectionB = story.SectionB,
				SectionH = story.SectionH,
				DistributionType = WallRebarDistributionType.ConcentratedEnds,
				PrimaryDiameter = "D16",
				PrimarySpacing = 200.0,
				TotalQuantity = (int)((story.SectionH - 2.0 * ((WallDetailModel)eofUU4aWKdg).Cover) / 200.0) + 1,
				SecondaryDiameter = "D14",
				SecondarySpacing = 200.0,
				EndZoneLength = Math.Round(story.SectionH / 4.0 / 50.0) * 50.0,
				EndZoneSpacing = 100.0
			};
			wallMainRebarConfig2.PropertyChanged += tImUULrou3u;
			((WallDetailModel)eofUU4aWKdg).MainRebarList.Add(wallMainRebarConfig2);
			WallStirrupConfig wallStirrupConfig2 = new WallStirrupConfig
			{
				StoryIndex = story.Index,
				StoryName = story.LevelName,
				Diameter = "D8",
				SpacingVertical = 200.0,
				SpacingHorizontal = 400.0
			};
			wallStirrupConfig2.PropertyChanged += AvoUUClH885;
			((WallDetailModel)eofUU4aWKdg).StirrupList.Add(wallStirrupConfig2);
		}
		if (((WallDetailModel)eofUU4aWKdg).MainRebarList.Count > 0)
		{
			((WallDetailModel)eofUU4aWKdg).MainRebarList[0].IsDowel = true;
			((WallDetailModel)eofUU4aWKdg).MainRebarList[((WallDetailModel)eofUU4aWKdg).MainRebarList.Count - 1].HasTopAnchor = true;
		}
	}

	private void tImUULrou3u(object sender, PropertyChangedEventArgs e)
	{
		UpdateCanvas();
	}

	private void AvoUUClH885(object sender, PropertyChangedEventArgs e)
	{
		UpdateCanvas();
	}

	private void P08UUiuViGG()
	{
		OnPropertyChanged("IsGeneralTabSelected");
		OnPropertyChanged("IsMainTabSelected");
		OnPropertyChanged("IsMainTabSelected");
		OnPropertyChanged("IsStirrupTabSelected");
		OnPropertyChanged("IsAssignInfoTabSelected");
	}

	private void vltUUe3shna()
	{
		OnPropertyChanged("IsStirrupMainSelected");
		OnPropertyChanged("IsStirrupEndZoneSelected");
		OnPropertyChanged("IsStirrupHookSelected");
	}

	private void LGgUUlF5PLZ()
	{
		if (SelectedMainRebar == null)
		{
			return;
		}
		WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory wallStory_0) => wallStory_0.Index == SelectedMainRebar.StoryIndex);
		if (wallStory2 == null)
		{
			return;
		}
		int num = 0;
		foreach (WallMainRebarConfig rebar in ((WallDetailModel)eofUU4aWKdg).MainRebarList)
		{
			if (rebar.StoryIndex != SelectedMainRebar.StoryIndex)
			{
				WallStory wallStory3 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == rebar.StoryIndex);
				if (wallStory3 != null && Math.Abs(wallStory3.SectionB - wallStory2.SectionB) < 1.0 && Math.Abs(wallStory3.SectionH - wallStory2.SectionH) < 1.0)
				{
					rebar.DistributionType = SelectedMainRebar.DistributionType;
					rebar.PrimaryDiameter = SelectedMainRebar.PrimaryDiameter;
					rebar.PrimarySpacing = SelectedMainRebar.PrimarySpacing;
					rebar.SecondaryDiameter = SelectedMainRebar.SecondaryDiameter;
					rebar.SecondarySpacing = SelectedMainRebar.SecondarySpacing;
					rebar.EndZoneLength = SelectedMainRebar.EndZoneLength;
					rebar.EndZoneSpacing = SelectedMainRebar.EndZoneSpacing;
					rebar.EndZoneQuantityX = SelectedMainRebar.EndZoneQuantityX;
					rebar.CenterQuantityX = SelectedMainRebar.CenterQuantityX;
					rebar.QuantityY = SelectedMainRebar.QuantityY;
					rebar.TotalQuantity = SelectedMainRebar.TotalQuantity;
					rebar.QuantityLayers = SelectedMainRebar.QuantityLayers;
					num++;
				}
			}
		}
		if (num <= 0)
		{
			MessageBox.Show("Không tìm thấy tầng nào khác có cùng tiết diện.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			MessageBox.Show($"Đã sao chép thép chủ lên {num} tầng có cùng tiết diện {wallStory2.SectionB}x{wallStory2.SectionH}.", Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		UpdateCanvas();
	}

	private void XncUUMSSgmJ()
	{
		if (SelectedStirrup == null)
		{
			return;
		}
		WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory wallStory_0) => wallStory_0.Index == SelectedStirrup.StoryIndex);
		if (wallStory2 == null)
		{
			return;
		}
		foreach (WallStirrupConfig tcDZWjVDMT6 in ((WallDetailModel)eofUU4aWKdg).StirrupList)
		{
			if (tcDZWjVDMT6.StoryIndex != SelectedStirrup.StoryIndex)
			{
				WallStory wallStory3 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == tcDZWjVDMT6.StoryIndex);
				if (wallStory3 != null && Math.Abs(wallStory3.SectionB - wallStory2.SectionB) < 1.0 && Math.Abs(wallStory3.SectionH - wallStory2.SectionH) < 1.0)
				{
					tcDZWjVDMT6.OuterShape = SelectedStirrup.OuterShape;
					tcDZWjVDMT6.OuterDiameter = SelectedStirrup.OuterDiameter;
					tcDZWjVDMT6.OuterSpacing = SelectedStirrup.OuterSpacing;
					tcDZWjVDMT6.OuterA = SelectedStirrup.OuterA;
					tcDZWjVDMT6.OuterB = SelectedStirrup.OuterB;
					tcDZWjVDMT6.EndZoneShape = SelectedStirrup.EndZoneShape;
					tcDZWjVDMT6.EndZoneDiameter = SelectedStirrup.EndZoneDiameter;
					tcDZWjVDMT6.EndZoneSpacing = SelectedStirrup.EndZoneSpacing;
					tcDZWjVDMT6.EndZoneA = SelectedStirrup.EndZoneA;
					tcDZWjVDMT6.EndZoneB = SelectedStirrup.EndZoneB;
					tcDZWjVDMT6.CStirrupDiameter = SelectedStirrup.CStirrupDiameter;
					tcDZWjVDMT6.CStirrupSpacing = SelectedStirrup.CStirrupSpacing;
					tcDZWjVDMT6.PickPosition = SelectedStirrup.PickPosition;
					tcDZWjVDMT6.CStirrupStart = SelectedStirrup.CStirrupStart;
					tcDZWjVDMT6.Diameter = SelectedStirrup.Diameter;
					tcDZWjVDMT6.SpacingVertical = SelectedStirrup.SpacingVertical;
					tcDZWjVDMT6.SpacingHorizontal = SelectedStirrup.SpacingHorizontal;
				}
			}
		}
		UpdateCanvas();
	}

	private void UpdateCanvas()
	{
		CanvasLines.Clear();
		CanvasShapes.Clear();
		CanvasTexts.Clear();
		SectionLines.Clear();
		SectionShapes.Clear();
		SectionTexts.Clear();
		SectionCompareLines.Clear();
		SectionCompareShapes.Clear();
		SectionCompareTexts.Clear();
		if (((WallDetailModel)eofUU4aWKdg).Stories.Count == 0)
		{
			return;
		}
		double double_ = 450.0;
		double num = 0.1;
		double num2 = 800.0;
		double num3 = num2;
		foreach (WallStory story in ((WallDetailModel)eofUU4aWKdg).Stories)
		{
			story.DrawY = num3;
			double num4 = (story.DrawHeight = story.Height * num);
			num3 -= num4;
		}
		double num6 = 160.0;
		for (int i = 0; i < ((WallDetailModel)eofUU4aWKdg).Stories.Count; i++)
		{
			((WallDetailModel)eofUU4aWKdg).Stories[i].DrawSectionY = ((WallDetailModel)eofUU4aWKdg).Stories[i].DrawY - ((WallDetailModel)eofUU4aWKdg).Stories[i].DrawHeight / 2.0;
		}
		double num7 = num6 + 45.0;
		for (int j = 1; j < ((WallDetailModel)eofUU4aWKdg).Stories.Count; j++)
		{
			double drawSectionY = ((WallDetailModel)eofUU4aWKdg).Stories[j - 1].DrawSectionY;
			double drawSectionY2 = ((WallDetailModel)eofUU4aWKdg).Stories[j].DrawSectionY;
			if (!(drawSectionY - drawSectionY2 >= num7))
			{
				((WallDetailModel)eofUU4aWKdg).Stories[j].DrawSectionY = drawSectionY - num7;
			}
		}
		Aj6UU9PGBle(double_, num, num2);
		if (((WallDetailModel)eofUU4aWKdg).Stories.Count > 0)
		{
			DrawSection(SelectedMainRebar?.StoryIndex ?? 0);
			IM3UUctMrxJ(SelectedMainRebar?.StoryIndex ?? 0);
		}
	}

	private void Aj6UU9PGBle(double double_6, double double_7, double double_8)
	{
		IsFoundationHeightTextBoxVisible = false;
		IsDowelBendTextBoxVisible = false;
		IsTopAnchorTextBoxVisible = false;
		double num = double_8;
		double num2 = 0.0;
		double num3 = 0.0;
		if (((WallDetailModel)eofUU4aWKdg).Stories.Any())
		{
			num2 = ((WallDetailModel)eofUU4aWKdg).Stories.Max((WallStory s) => s.SectionB) * double_7 / 2.0;
			num3 = ((WallDetailModel)eofUU4aWKdg).Stories.Max((WallStory s) => Math.Max(s.SectionB, s.SectionH));
		}
		if (!(num3 > 0.0))
		{
			num3 = 400.0;
		}
		double num4 = 160.0;
		double num5 = num4 / num3;
		for (int num6 = 0; num6 < ((WallDetailModel)eofUU4aWKdg).Stories.Count; num6++)
		{
			WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories[num6];
			double drawHeight = wallStory2.DrawHeight;
			double num7 = wallStory2.SectionB * double_7;
			double num8 = num7 / 2.0;
			string stroke = "#90A4AE";
			string fill = "#37474F";
			string stroke2 = "#555555";
			string string_ = "#4FC3F7";
			if (num6 == 0 && ((WallDetailModel)eofUU4aWKdg).MainRebarList.Any((WallMainRebarConfig wallMainRebarConfig2) => wallMainRebarConfig2.IsDowel))
			{
				double num9 = ((WallDetailModel)eofUU4aWKdg).FoundationHeight * double_7;
				double num10 = num9 + 50.0 * double_7;
				double num11 = num7 + 800.0 * double_7;
				CanvasShapes.Add(new PreviewShapeItem
				{
					Points = FormattableString.Invariant($"{double_6 - num11 / 2.0},{num} {double_6 + num11 / 2.0},{num} {double_6 + num11 / 2.0},{num + num10} {double_6 - num11 / 2.0},{num + num10}"),
					Fill = "#2D2D30",
					Stroke = "#78909C",
					Thickness = 1.0
				});
				double num12 = double_6 - num11 / 2.0 - 25.0;
				CanvasLines.Add(new PreviewLineItem
				{
					X1 = num12,
					Y1 = num,
					X2 = num12,
					Y2 = num + num9,
					Stroke = "#4FC3F7",
					Thickness = 1.0
				});
				CanvasLines.Add(new PreviewLineItem
				{
					X1 = num12 - 3.0,
					Y1 = num,
					X2 = num12 + 3.0,
					Y2 = num,
					Stroke = "#4FC3F7",
					Thickness = 1.0
				});
				CanvasLines.Add(new PreviewLineItem
				{
					X1 = num12 - 3.0,
					Y1 = num + num9,
					X2 = num12 + 3.0,
					Y2 = num + num9,
					Stroke = "#4FC3F7",
					Thickness = 1.0
				});
				FoundationHeightTextBoxX = num12;
				FoundationHeightTextBoxY = num + num9 / 2.0;
				IsFoundationHeightTextBoxVisible = true;
			}
			CanvasShapes.Add(new PreviewShapeItem
			{
				Points = FormattableString.Invariant($"{double_6 - num8},{num} {double_6 + num8},{num} {double_6 + num8},{num - drawHeight} {double_6 - num8},{num - drawHeight}"),
				Stroke = stroke,
				Thickness = 2.0,
				Fill = "#252526"
			});
			double num13 = 0.0;
			if (!(wallStory2.BeamDepthTop <= 0.0))
			{
				num13 = wallStory2.BeamDepthTop * double_7;
				double num14 = num - drawHeight;
				double num15 = num7 + 600.0 * double_7;
				double num16 = double_6 - num15 / 2.0;
				CanvasShapes.Add(new PreviewShapeItem
				{
					Points = FormattableString.Invariant($"{num16},{num14} {num16 + num15},{num14} {num16 + num15},{num14 + num13} {num16},{num14 + num13}"),
					Stroke = "#78909C",
					Thickness = 1.0,
					Fill = fill
				});
			}
			double num17 = num - drawHeight;
			double num18 = double_6 - num2 - 135.0;
			double x = double_6 + num2 + 300.0;
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num18,
				Y1 = num17,
				X2 = x,
				Y2 = num17,
				Stroke = stroke2,
				Thickness = 1.0,
				StrokeDashArray = "5 2"
			});
			CanvasTexts.Add(new PreviewTextItem
			{
				X = num18,
				Y = num17 - 16.0,
				Text = wallStory2.LevelName,
				Color = "#B0BEC5",
				FontSize = 10.0,
				FontWeight = "Bold"
			});
			double num19 = double_6 - num2 - 55.0;
			if (!(wallStory2.BeamDepthTop <= 0.0))
			{
				double num20 = num - drawHeight + num13;
				weEUUJFK9mc(CanvasLines, CanvasTexts, num19, num20, num19, num, $"{wallStory2.Height - wallStory2.BeamDepthTop:F0}", string_, bool_5: true);
				weEUUJFK9mc(CanvasLines, CanvasTexts, num19, num - drawHeight, num19, num20, $"{wallStory2.BeamDepthTop:F0}", string_, bool_5: true);
			}
			double num21 = double_6 - num2 - 90.0;
			weEUUJFK9mc(CanvasLines, CanvasTexts, num21, num, num21, num - drawHeight, $"{wallStory2.Height:F0}", string_, bool_5: true);
			double num22 = double_6 - num2 - 275.0;
			momUUxURJvv(num6, num22, num5, num4);
			double num23 = wallStory2.SectionH * num5;
			double num24 = wallStory2.SectionB * num5;
			if (num24 >= 20.0)
			{
				if (!(num23 <= 260.0))
				{
					num23 = 260.0;
				}
			}
			else
			{
				double num25 = 20.0 / num24;
				double num26 = num23 * num25;
				num23 = ((!(num26 > 260.0)) ? num26 : 260.0);
			}
			double num27 = num22 + num23 / 2.0;
			double num28 = double_6 - num7 / 2.0;
			double y = wallStory2.DrawY - wallStory2.DrawHeight / 2.0;
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num27 + 10.0,
				Y1 = wallStory2.DrawSectionY,
				X2 = num28 - 5.0,
				Y2 = y,
				Stroke = "#78909C",
				Thickness = 1.0,
				StrokeDashArray = "2 2"
			});
			num -= drawHeight;
		}
		tleUUjwJ71f(double_6, double_7);
		WJNUUNo1TAW(double_6, double_7);
	}

	private void momUUxURJvv(int int_0, double double_6, double double_7, double double_8)
	{
		if (int_0 < 0 || int_0 >= ((WallDetailModel)eofUU4aWKdg).Stories.Count)
		{
			return;
		}
		WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories[int_0];
		WallMainRebarConfig wallMainRebarConfig2 = ((WallDetailModel)eofUU4aWKdg).MainRebarList[int_0];
		double sectionB = wallStory2.SectionB;
		double sectionH = wallStory2.SectionH;
		double num = sectionH * double_7;
		double num2 = sectionB * double_7;
		if (num2 >= 20.0)
		{
			if (num > 260.0)
			{
				num = 260.0;
				num2 = Math.Max(20.0, num * (sectionB / sectionH));
			}
		}
		else
		{
			double num3 = 20.0 / num2;
			double num4 = num * num3;
			if (!(num4 > 260.0))
			{
				num2 = 20.0;
				num = num4;
			}
			else
			{
				num = 260.0;
				num2 = Math.Max(16.0, num * (sectionB / sectionH));
			}
		}
		double num5 = num / sectionH;
		double drawSectionY = wallStory2.DrawSectionY;
		double num6 = double_6 - num / 2.0;
		double num7 = drawSectionY - num2 / 2.0;
		double num8 = num6 + num;
		double num9 = num7 + num2;
		string text = ((int_0 != 0) ? ("MCN " + wallStory2.LevelName) : "MCN MONG");
		CanvasTexts.Add(new PreviewTextItem
		{
			X = double_6 - 35.0,
			Y = num7 - 18.0,
			Text = text,
			Color = "#B0BEC5",
			FontSize = 10.0,
			FontWeight = "Bold"
		});
		CanvasShapes.Add(new PreviewShapeItem
		{
			Points = FormattableString.Invariant($"{num6},{num7} {num8},{num7} {num8},{num9} {num6},{num9}"),
			Stroke = "#81C784",
			Thickness = 1.5,
			Fill = "#252526"
		});
		double num10 = num2 * 0.08;
		double num11 = num6 + num10;
		double num12 = num7 + num10;
		double num13 = num8 - num10;
		double num14 = num9 - num10;
		CanvasShapes.Add(new PreviewShapeItem
		{
			Points = FormattableString.Invariant($"{num11},{num12} {num13},{num12} {num13},{num14} {num11},{num14}"),
			Stroke = "#FF5252",
			Thickness = 1.0,
			Fill = "Transparent"
		});
		double num15 = 16.0;
		if (double.TryParse(wallMainRebarConfig2.PrimaryDiameter.Replace("D", "").Replace("d", ""), out var result))
		{
			num15 = result;
		}
		double double_9 = Math.Max(2.0, num15 / 2.0 * num5 * 1.5);
		double num16 = num2 * 0.2;
		double num17 = num7 + num16;
		double num18 = num9 - num16;
		int quantityY = wallMainRebarConfig2.QuantityY;
		int num19 = 1;
		List<M2XomaZWUdx1EpaROTHd> list = new List<M2XomaZWUdx1EpaROTHd>();
		WallStirrupConfig wallStirrupConfig2 = ((WallDetailModel)eofUU4aWKdg).StirrupList.FirstOrDefault((WallStirrupConfig x) => x.StoryIndex == int_0);
		if (wallMainRebarConfig2.DistributionType != WallRebarDistributionType.Uniform)
		{
			double num20 = wallMainRebarConfig2.EndZoneLength * num5;
			int endZoneQuantityX = wallMainRebarConfig2.EndZoneQuantityX;
			if (endZoneQuantityX > 0)
			{
				double num21 = num6 + num16;
				double num22 = num6 + num20;
				double num23 = ((endZoneQuantityX > 1) ? ((num22 - num21) / (double)(endZoneQuantityX - 1)) : 0.0);
				for (int num24 = 0; num24 < endZoneQuantityX; num24++)
				{
					double double_10 = num21 + (double)num24 * num23;
					HmUUUmFwoxa(double_10, num17, double_9, "#FF5252", "#FF5252", num19++, list);
					HmUUUmFwoxa(double_10, num18, double_9, "#FF5252", "#FF5252", num19++, list);
				}
			}
			int centerQuantityX = wallMainRebarConfig2.CenterQuantityX;
			if (centerQuantityX > 0)
			{
				double num25 = num6 + num20;
				double num26 = (num8 - num20 - num25) / (double)(centerQuantityX + 1);
				for (int num27 = 1; num27 <= centerQuantityX; num27++)
				{
					double double_11 = num25 + (double)num27 * num26;
					HmUUUmFwoxa(double_11, num17, double_9, "#64B5F6", "#64B5F6", num19++, list);
					HmUUUmFwoxa(double_11, num18, double_9, "#64B5F6", "#64B5F6", num19++, list);
				}
			}
			int endZoneQuantityX2 = wallMainRebarConfig2.EndZoneQuantityX;
			if (endZoneQuantityX2 > 0)
			{
				double num28 = num8 - num20;
				double num29 = num8 - num16;
				double num30 = ((endZoneQuantityX2 <= 1) ? 0.0 : ((num29 - num28) / (double)(endZoneQuantityX2 - 1)));
				for (int num31 = 0; num31 < endZoneQuantityX2; num31++)
				{
					double double_12 = num28 + (double)num31 * num30;
					HmUUUmFwoxa(double_12, num17, double_9, "#FF5252", "#FF5252", num19++, list);
					HmUUUmFwoxa(double_12, num18, double_9, "#FF5252", "#FF5252", num19++, list);
				}
			}
			if (quantityY > 2)
			{
				double num32 = (num18 - num17) / (double)(quantityY - 1);
				double double_13 = num6 + num16;
				for (int num33 = 1; num33 < quantityY - 1; num33++)
				{
					double double_14 = num17 + (double)num33 * num32;
					HmUUUmFwoxa(double_13, double_14, double_9, "#FF5252", "#FF5252", num19++, list);
				}
				double double_15 = num6 + num20;
				for (int num34 = 1; num34 < quantityY - 1; num34++)
				{
					double double_16 = num17 + (double)num34 * num32;
					HmUUUmFwoxa(double_15, double_16, double_9, "#FF5252", "#FF5252", num19++, list);
				}
				double double_17 = num8 - num20;
				for (int num35 = 1; num35 < quantityY - 1; num35++)
				{
					double double_18 = num17 + (double)num35 * num32;
					HmUUUmFwoxa(double_17, double_18, double_9, "#FF5252", "#FF5252", num19++, list);
				}
				double double_19 = num8 - num16;
				for (int num36 = 1; num36 < quantityY - 1; num36++)
				{
					double double_20 = num17 + (double)num36 * num32;
					HmUUUmFwoxa(double_19, double_20, double_9, "#FF5252", "#FF5252", num19++, list);
				}
			}
		}
		else
		{
			double num37 = wallMainRebarConfig2.PrimarySpacing * num5;
			for (double num38 = num6 + num16; num38 <= num8 - num16 + 0.1; num38 += num37 / 2.0)
			{
				HmUUUmFwoxa(num38, num17, double_9, "#FF5252", "#FF5252", num19++, list);
				HmUUUmFwoxa(num38, num18, double_9, "#FF5252", "#FF5252", num19++, list);
			}
		}
		if (wallMainRebarConfig2.DistributionType == WallRebarDistributionType.ConcentratedEnds)
		{
			double num39 = wallMainRebarConfig2.EndZoneLength * num5;
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num6 + num39,
				Y1 = num7 - 3.0,
				X2 = num6 + num39,
				Y2 = num9 + 3.0,
				Stroke = "#FF5252",
				Thickness = 0.8,
				StrokeDashArray = "2 1"
			});
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num8 - num39,
				Y1 = num7 - 3.0,
				X2 = num8 - num39,
				Y2 = num9 + 3.0,
				Stroke = "#FF5252",
				Thickness = 0.8,
				StrokeDashArray = "2 1"
			});
		}
		if (wallStirrupConfig2 != null && !string.IsNullOrEmpty(wallStirrupConfig2.PickPosition))
		{
			double num40 = 3.0;
			string[] array = wallStirrupConfig2.PickPosition.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string obj in array)
			{
				string[] array2 = obj.Trim().Split('-');
				if (array2.Length != 2 || !int.TryParse(array2[0], out var HEZZWZvvbNe) || !int.TryParse(array2[1], out var Gg1ZWPLuqVX))
				{
					continue;
				}
				M2XomaZWUdx1EpaROTHd m2XomaZWUdx1EpaROTHd = list.FirstOrDefault((M2XomaZWUdx1EpaROTHd p) => p.Index == HEZZWZvvbNe);
				M2XomaZWUdx1EpaROTHd m2XomaZWUdx1EpaROTHd2 = list.FirstOrDefault((M2XomaZWUdx1EpaROTHd p) => p.Index == Gg1ZWPLuqVX);
				if (m2XomaZWUdx1EpaROTHd != null && m2XomaZWUdx1EpaROTHd2 != null)
				{
					if (Math.Abs(m2XomaZWUdx1EpaROTHd.X - m2XomaZWUdx1EpaROTHd2.X) >= 1.0)
					{
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = m2XomaZWUdx1EpaROTHd.X,
							Y1 = m2XomaZWUdx1EpaROTHd.Y,
							X2 = m2XomaZWUdx1EpaROTHd2.X,
							Y2 = m2XomaZWUdx1EpaROTHd2.Y,
							Stroke = "#FF5252",
							Thickness = 0.8
						});
						continue;
					}
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = m2XomaZWUdx1EpaROTHd.X,
						Y1 = m2XomaZWUdx1EpaROTHd.Y,
						X2 = m2XomaZWUdx1EpaROTHd2.X,
						Y2 = m2XomaZWUdx1EpaROTHd2.Y,
						Stroke = "#FF5252",
						Thickness = 0.8
					});
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = m2XomaZWUdx1EpaROTHd.X - num40,
						Y1 = m2XomaZWUdx1EpaROTHd.Y,
						X2 = m2XomaZWUdx1EpaROTHd.X + num40,
						Y2 = m2XomaZWUdx1EpaROTHd.Y,
						Stroke = "#FF5252",
						Thickness = 0.8
					});
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = m2XomaZWUdx1EpaROTHd2.X - num40,
						Y1 = m2XomaZWUdx1EpaROTHd2.Y,
						X2 = m2XomaZWUdx1EpaROTHd2.X + num40,
						Y2 = m2XomaZWUdx1EpaROTHd2.Y,
						Stroke = "#FF5252",
						Thickness = 0.8
					});
				}
			}
		}
		double num42 = num8 + 12.0;
		CanvasLines.Add(new PreviewLineItem
		{
			X1 = num42,
			Y1 = num7,
			X2 = num42,
			Y2 = num9,
			Stroke = "#64B5F6",
			Thickness = 0.8
		});
		CanvasLines.Add(new PreviewLineItem
		{
			X1 = num42 - 3.0,
			Y1 = num7,
			X2 = num42 + 3.0,
			Y2 = num7,
			Stroke = "#64B5F6",
			Thickness = 0.8
		});
		CanvasLines.Add(new PreviewLineItem
		{
			X1 = num42 - 3.0,
			Y1 = num9,
			X2 = num42 + 3.0,
			Y2 = num9,
			Stroke = "#64B5F6",
			Thickness = 0.8
		});
		CanvasTexts.Add(new PreviewTextItem
		{
			X = num42 + 4.0,
			Y = drawSectionY - 4.0,
			Text = $"{sectionB:F0}",
			Color = "#64B5F6",
			FontSize = 8.0
		});
		double num43 = num9 + 10.0;
		double num44 = num9 + 10.0;
		if (wallMainRebarConfig2.DistributionType == WallRebarDistributionType.ConcentratedEnds)
		{
			double num45 = wallMainRebarConfig2.EndZoneLength * num5;
			double endZoneLength = wallMainRebarConfig2.EndZoneLength;
			double value = sectionH - 2.0 * endZoneLength;
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num6,
				Y1 = num43,
				X2 = num6 + num45,
				Y2 = num43,
				Stroke = "#B0BEC5",
				Thickness = 0.8
			});
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num6,
				Y1 = num43 - 3.0,
				X2 = num6,
				Y2 = num43 + 3.0,
				Stroke = "#B0BEC5",
				Thickness = 0.8
			});
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num6 + num45,
				Y1 = num43 - 3.0,
				X2 = num6 + num45,
				Y2 = num43 + 3.0,
				Stroke = "#B0BEC5",
				Thickness = 0.8
			});
			CanvasTexts.Add(new PreviewTextItem
			{
				X = num6 + num45 / 2.0 - 10.0,
				Y = num43 + 2.0,
				Text = $"{endZoneLength:F0}",
				Color = "#B0BEC5",
				FontSize = 8.0
			});
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num6 + num45,
				Y1 = num43,
				X2 = num8 - num45,
				Y2 = num43,
				Stroke = "#B0BEC5",
				Thickness = 0.8
			});
			CanvasTexts.Add(new PreviewTextItem
			{
				X = double_6 - 12.0,
				Y = num43 + 2.0,
				Text = $"{value:F0}",
				Color = "#B0BEC5",
				FontSize = 8.0
			});
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num8 - num45,
				Y1 = num43,
				X2 = num8,
				Y2 = num43,
				Stroke = "#B0BEC5",
				Thickness = 0.8
			});
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num8 - num45,
				Y1 = num43 - 3.0,
				X2 = num8 - num45,
				Y2 = num43 + 3.0,
				Stroke = "#B0BEC5",
				Thickness = 0.8
			});
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = num8,
				Y1 = num43 - 3.0,
				X2 = num8,
				Y2 = num43 + 3.0,
				Stroke = "#B0BEC5",
				Thickness = 0.8
			});
			CanvasTexts.Add(new PreviewTextItem
			{
				X = num8 - num45 / 2.0 - 10.0,
				Y = num43 + 2.0,
				Text = $"{endZoneLength:F0}",
				Color = "#B0BEC5",
				FontSize = 8.0
			});
			num44 = num9 + 22.0;
		}
		CanvasLines.Add(new PreviewLineItem
		{
			X1 = num6,
			Y1 = num44,
			X2 = num8,
			Y2 = num44,
			Stroke = "#B0BEC5",
			Thickness = 0.8
		});
		CanvasLines.Add(new PreviewLineItem
		{
			X1 = num6,
			Y1 = num44 - 3.0,
			X2 = num6,
			Y2 = num44 + 3.0,
			Stroke = "#B0BEC5",
			Thickness = 0.8
		});
		CanvasLines.Add(new PreviewLineItem
		{
			X1 = num8,
			Y1 = num44 - 3.0,
			X2 = num8,
			Y2 = num44 + 3.0,
			Stroke = "#B0BEC5",
			Thickness = 0.8
		});
		CanvasTexts.Add(new PreviewTextItem
		{
			X = double_6 - 12.0,
			Y = num44 + 2.0,
			Text = $"{sectionH:F0}",
			Color = "#B0BEC5",
			FontSize = 8.0
		});
		double num46 = num44 + 12.0;
		string text2 = $"{sectionH:F0}x{sectionB:F0}";
		CanvasTexts.Add(new PreviewTextItem
		{
			X = double_6 - (double)text2.Length * 2.8,
			Y = num46,
			Text = text2,
			Color = "#90A4AE",
			FontSize = 9.0,
			FontWeight = "Bold"
		});
		string text3 = "";
		if (wallMainRebarConfig2.DistributionType != WallRebarDistributionType.Uniform)
		{
			text3 = $"Bien: {wallMainRebarConfig2.QuantityY}x{wallMainRebarConfig2.EndZoneQuantityX}{wallMainRebarConfig2.PrimaryDiameter} (x2) - Giua: {wallMainRebarConfig2.QuantityY}x{wallMainRebarConfig2.CenterQuantityX}{wallMainRebarConfig2.SecondaryDiameter}";
		}
		else
		{
			int value2 = (int)((sectionH - 2.0 * ((WallDetailModel)eofUU4aWKdg).Cover) / wallMainRebarConfig2.PrimarySpacing) + 1;
			text3 = $"Thep chu: {wallMainRebarConfig2.QuantityY}x{value2}{wallMainRebarConfig2.PrimaryDiameter} a{wallMainRebarConfig2.PrimarySpacing:F0}";
		}
		CanvasTexts.Add(new PreviewTextItem
		{
			X = double_6 - (double)text3.Length * 2.8,
			Y = num46 + 12.0,
			Text = text3,
			Color = "#81C784",
			FontSize = 9.0,
			FontWeight = "Normal"
		});
	}

	private void HmUUUmFwoxa(double double_6, double double_7, double double_8, string string_4, string string_5, int int_0 = 0, List<M2XomaZWUdx1EpaROTHd> list_5 = null)
	{
		double num = double_8 * 0.707;
		string points = FormattableString.Invariant($"{double_6 - double_8},{double_7} {double_6 - num},{double_7 - num} {double_6},{double_7 - double_8} {double_6 + num},{double_7 - num} {double_6 + double_8},{double_7} {double_6 + num},{double_7 + num} {double_6},{double_7 + double_8} {double_6 - num},{double_7 + num}");
		CanvasShapes.Add(new PreviewShapeItem
		{
			Points = points,
			Stroke = string_5,
			Fill = string_4,
			Thickness = 1.0
		});
		if (int_0 > 0)
		{
			list_5?.Add(new M2XomaZWUdx1EpaROTHd
			{
				Index = int_0,
				X = double_6,
				Y = double_7
			});
		}
	}

	private void tleUUjwJ71f(double double_6, double double_7)
	{
		string text = "#FF5252";
		string text2 = "#FFA726";
		double num = 0.0;
		if (((WallDetailModel)eofUU4aWKdg).Stories.Any())
		{
			num = ((WallDetailModel)eofUU4aWKdg).Stories.Max((WallStory s) => s.SectionB) * double_7 / 2.0;
		}
		double num2 = double_6 + num + 70.0;
		for (int num3 = 0; num3 < ((WallDetailModel)eofUU4aWKdg).Stories.Count; num3++)
		{
			WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories[num3];
			WallMainRebarConfig wallMainRebarConfig2 = ((WallDetailModel)eofUU4aWKdg).MainRebarList[num3];
			double drawY = wallStory2.DrawY;
			double drawHeight = wallStory2.DrawHeight;
			double num4 = drawY - drawHeight;
			double num5 = wallStory2.SectionB * double_7 / 2.0;
			double num6 = ((WallDetailModel)eofUU4aWKdg).Cover * double_7;
			double num7 = 0.0;
			double num8 = 16.0;
			if (double.TryParse(wallMainRebarConfig2.PrimaryDiameter.Replace("D", "").Replace("d", ""), out var result))
			{
				num8 = result;
			}
			double num9 = num8;
			double num10 = num5;
			double num11 = num6;
			if (num3 < ((WallDetailModel)eofUU4aWKdg).Stories.Count - 1)
			{
				WallStory wallStory3 = ((WallDetailModel)eofUU4aWKdg).Stories[num3 + 1];
				if (double.TryParse(((WallDetailModel)eofUU4aWKdg).MainRebarList[num3 + 1].PrimaryDiameter.Replace("D", "").Replace("d", ""), out var result2))
				{
					num9 = result2;
				}
				num7 = num9 * ((WallDetailModel)eofUU4aWKdg).LapLengthMultiplier * double_7;
				num10 = wallStory3.SectionB * double_7 / 2.0;
				num11 = ((WallDetailModel)eofUU4aWKdg).Cover * double_7;
			}
			double num12 = ((WallDetailModel)eofUU4aWKdg).FoundationHeight * double_7;
			double num13 = ((WallDetailModel)eofUU4aWKdg).DowelHorizontalBend * double_7;
			for (int num14 = 0; num14 < 2; num14++)
			{
				for (int num15 = 0; num15 < 2; num15++)
				{
					double num16 = 0.0;
					double num17 = 0.0;
					if (num14 == 0)
					{
						num16 = ((num15 != 0) ? (double_6 + num5 - num6) : (double_6 - num5 + num6));
						num17 = ((num15 == 0) ? (double_6 - num10 + num11) : (double_6 + num10 - num11));
					}
					else
					{
						num16 = num2 + (double)(num15 * 50);
						num17 = num16;
					}
					double num18 = 0.0;
					num18 = ((num14 == 0) ? ((double)((num15 == 0) ? (-2) : 2)) : ((double)((num15 != 0) ? 4 : (-4))));
					double num19 = 0.0;
					double num20 = 0.0;
					if (((WallDetailModel)eofUU4aWKdg).EnableSoleSplicing && num15 == 1)
					{
						double num21 = (((WallDetailModel)eofUU4aWKdg).UseSpliceGapManual ? ((WallDetailModel)eofUU4aWKdg).SpliceGap : (10.0 * num8));
						num19 = (num8 * ((WallDetailModel)eofUU4aWKdg).LapLengthMultiplier + num21) * double_7;
						if (num3 < ((WallDetailModel)eofUU4aWKdg).Stories.Count - 1)
						{
							double num22 = ((!((WallDetailModel)eofUU4aWKdg).UseSpliceGapManual) ? (10.0 * num9) : ((WallDetailModel)eofUU4aWKdg).SpliceGap);
							num20 = (num9 * ((WallDetailModel)eofUU4aWKdg).LapLengthMultiplier + num22) * double_7;
						}
					}
					double y = drawY;
					if (num3 > 0 && ((WallDetailModel)eofUU4aWKdg).EnableSoleSplicing && num15 == 1)
					{
						y = drawY - num19;
					}
					double num23 = num4;
					if (num3 < ((WallDetailModel)eofUU4aWKdg).Stories.Count - 1 && ((WallDetailModel)eofUU4aWKdg).EnableSoleSplicing && num15 == 1)
					{
						num23 = num4 - num20;
					}
					double num24 = num7;
					if (num3 == ((WallDetailModel)eofUU4aWKdg).Stories.Count - 1)
					{
						num24 = 0.0;
					}
					string stroke = text;
					if (num3 == 0 && wallMainRebarConfig2.IsDowel && ((WallDetailModel)eofUU4aWKdg).SplitDowelRebar)
					{
						stroke = text2;
					}
					if (num3 == 0 && wallMainRebarConfig2.IsDowel)
					{
						double num25 = ((WallDetailModel)eofUU4aWKdg).LapLengthMultiplier * num8 * double_7;
						if (((WallDetailModel)eofUU4aWKdg).SplitDowelRebar)
						{
							double num26 = drawY + num12;
							double num27 = drawY - num25;
							if (((WallDetailModel)eofUU4aWKdg).EnableSoleSplicing && num15 == 1)
							{
								num27 = drawY - num19 - num25;
							}
							double num28 = ((num15 == 0) ? 1 : (-1));
							if (num14 == 1)
							{
								num28 = ((num15 != 0) ? 1 : (-1));
							}
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num16,
								Y1 = num26,
								X2 = num16 + num13 * num28,
								Y2 = num26,
								Stroke = text2,
								Thickness = 2.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num16,
								Y1 = num26,
								X2 = num16,
								Y2 = num27,
								Stroke = text2,
								Thickness = 2.0
							});
							double y2 = drawY;
							if (((WallDetailModel)eofUU4aWKdg).EnableSoleSplicing && num15 == 1)
							{
								y2 = drawY - num19;
							}
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num16 + num18,
								Y1 = y2,
								X2 = num16 + num18,
								Y2 = num27,
								Stroke = stroke,
								Thickness = 2.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num16 + num18,
								Y1 = num27,
								X2 = num16,
								Y2 = num27,
								Stroke = stroke,
								Thickness = 2.0
							});
							y = num27;
							num23 = ((num3 >= ((WallDetailModel)eofUU4aWKdg).Stories.Count - 1) ? num4 : (num4 - num20));
							if (num14 == 1 && num15 == 1)
							{
								double num29 = num16 + 25.0;
								double num30 = num19;
								if (!((WallDetailModel)eofUU4aWKdg).EnableSoleSplicing)
								{
									double double_8 = drawY;
									double double_9 = drawY - num25;
									weEUUJFK9mc(CanvasLines, CanvasTexts, num29, double_8, num29, double_9, $"{num25 / double_7:F0}", "#4FC3F7", bool_5: true);
								}
								else
								{
									double num31 = drawY;
									double num32 = drawY - num25;
									double num33 = drawY - num30;
									double num34 = drawY - num30 - num25;
									CanvasLines.Add(new PreviewLineItem
									{
										X1 = num29,
										Y1 = num31,
										X2 = num29,
										Y2 = num34,
										Stroke = "#4FC3F7",
										Thickness = 1.0
									});
									CanvasLines.Add(new PreviewLineItem
									{
										X1 = num29 - 4.0,
										Y1 = num31,
										X2 = num29 + 4.0,
										Y2 = num31,
										Stroke = "#4FC3F7",
										Thickness = 1.0
									});
									CanvasLines.Add(new PreviewLineItem
									{
										X1 = num29 - 4.0,
										Y1 = num32,
										X2 = num29 + 4.0,
										Y2 = num32,
										Stroke = "#4FC3F7",
										Thickness = 1.0
									});
									CanvasLines.Add(new PreviewLineItem
									{
										X1 = num29 - 4.0,
										Y1 = num33,
										X2 = num29 + 4.0,
										Y2 = num33,
										Stroke = "#4FC3F7",
										Thickness = 1.0
									});
									CanvasLines.Add(new PreviewLineItem
									{
										X1 = num29 - 4.0,
										Y1 = num34,
										X2 = num29 + 4.0,
										Y2 = num34,
										Stroke = "#4FC3F7",
										Thickness = 1.0
									});
									CanvasTexts.Add(new PreviewTextItem
									{
										X = num29 + 5.0,
										Y = (num31 + num32) / 2.0 - 5.0,
										Text = $"{num25 / double_7:F0}",
										Color = "#4FC3F7",
										FontSize = 10.0
									});
									CanvasTexts.Add(new PreviewTextItem
									{
										X = num29 + 5.0,
										Y = (num32 + num33) / 2.0 - 5.0,
										Text = $"{(num30 - num25) / double_7:F0}",
										Color = "#4FC3F7",
										FontSize = 10.0
									});
									CanvasTexts.Add(new PreviewTextItem
									{
										X = num29 + 5.0,
										Y = (num33 + num34) / 2.0 - 5.0,
										Text = $"{num25 / double_7:F0}",
										Color = "#4FC3F7",
										FontSize = 10.0
									});
								}
							}
						}
						else
						{
							double num35 = drawY + num12;
							double num36 = ((num15 == 0) ? 1 : (-1));
							if (num14 == 1)
							{
								num36 = ((num15 != 0) ? 1 : (-1));
							}
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num16,
								Y1 = num35,
								X2 = num16 + num13 * num36,
								Y2 = num35,
								Stroke = stroke,
								Thickness = 2.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num16,
								Y1 = num35,
								X2 = num16,
								Y2 = drawY,
								Stroke = stroke,
								Thickness = 2.0
							});
							if (num14 == 1 && num15 == 1)
							{
								double num37 = num35 + 12.0;
								double num38 = num16;
								double num39 = num16 + num13 * num36;
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num38,
									Y1 = num37,
									X2 = num39,
									Y2 = num37,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num38,
									Y1 = num37 - 3.0,
									X2 = num38,
									Y2 = num37 + 3.0,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num39,
									Y1 = num37 - 3.0,
									X2 = num39,
									Y2 = num37 + 3.0,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								DowelBendTextBoxX = (num38 + num39) / 2.0;
								DowelBendTextBoxY = num37;
								IsDowelBendTextBoxVisible = true;
							}
						}
						if (num15 == 1)
						{
							double num40 = drawY + num12 + 12.0;
							double num41 = num16;
							double num42 = num16 + num13 * (double)((num15 == 0) ? 1 : (-1));
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num41,
								Y1 = num40,
								X2 = num42,
								Y2 = num40,
								Stroke = "#4FC3F7",
								Thickness = 1.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num41,
								Y1 = num40 - 3.0,
								X2 = num41,
								Y2 = num40 + 3.0,
								Stroke = "#4FC3F7",
								Thickness = 1.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num42,
								Y1 = num40 - 3.0,
								X2 = num42,
								Y2 = num40 + 3.0,
								Stroke = "#4FC3F7",
								Thickness = 1.0
							});
						}
					}
					if (num3 >= ((WallDetailModel)eofUU4aWKdg).Stories.Count - 1)
					{
						if (wallMainRebarConfig2.HasTopAnchor)
						{
							_ = ((WallDetailModel)eofUU4aWKdg).TopAnchorLength;
							double num43 = ((WallDetailModel)eofUU4aWKdg).TopAnchorHorizontal * double_7;
							double num44 = num23;
							double num45 = ((num15 == 0) ? 1 : (-1));
							if (num14 == 1)
							{
								num45 = ((num15 != 0) ? 1 : (-1));
							}
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num16,
								Y1 = y,
								X2 = num16,
								Y2 = num44,
								Stroke = stroke,
								Thickness = 2.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num16,
								Y1 = num44,
								X2 = num16 + num43 * num45,
								Y2 = num44,
								Stroke = stroke,
								Thickness = 2.0
							});
							if (num14 == 1 && num15 == 1)
							{
								double num46 = num44 - 12.0;
								double num47 = num16;
								double num48 = num16 + num43 * num45;
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num47,
									Y1 = num46,
									X2 = num48,
									Y2 = num46,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num47,
									Y1 = num46 - 3.0,
									X2 = num47,
									Y2 = num46 + 3.0,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num48,
									Y1 = num46 - 3.0,
									X2 = num48,
									Y2 = num46 + 3.0,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								TopAnchorTextBoxX = (num47 + num48) / 2.0;
								TopAnchorTextBoxY = num46;
								IsTopAnchorTextBoxVisible = true;
							}
						}
						else
						{
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num16,
								Y1 = y,
								X2 = num16,
								Y2 = num23,
								Stroke = stroke,
								Thickness = 2.0
							});
						}
						continue;
					}
					WallStory wallStory4 = ((WallDetailModel)eofUU4aWKdg).Stories[num3 + 1];
					double num49 = wallStory2.SectionB - wallStory4.SectionB;
					if (num49 <= 0.0)
					{
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num16,
							Y1 = y,
							X2 = num16,
							Y2 = num23,
							Stroke = stroke,
							Thickness = 2.0
						});
						if (num24 > 0.0)
						{
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num16,
								Y1 = num23,
								X2 = num16 + num18,
								Y2 = num23,
								Stroke = stroke,
								Thickness = 2.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num16 + num18,
								Y1 = num23,
								X2 = num16 + num18,
								Y2 = num23 - num24,
								Stroke = "#FF5252",
								Thickness = 3.0
							});
						}
						if (num14 == 1 && num15 == 1)
						{
							double num50 = num16 + 25.0;
							double num51 = num20;
							if (((WallDetailModel)eofUU4aWKdg).EnableSoleSplicing)
							{
								double num52 = num4;
								double num53 = num4 - num24;
								double num54 = num4 - num51;
								double num55 = num4 - num51 - num24;
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num50,
									Y1 = num52,
									X2 = num50,
									Y2 = num55,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num50 - 4.0,
									Y1 = num52,
									X2 = num50 + 4.0,
									Y2 = num52,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num50 - 4.0,
									Y1 = num53,
									X2 = num50 + 4.0,
									Y2 = num53,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num50 - 4.0,
									Y1 = num54,
									X2 = num50 + 4.0,
									Y2 = num54,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num50 - 4.0,
									Y1 = num55,
									X2 = num50 + 4.0,
									Y2 = num55,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasTexts.Add(new PreviewTextItem
								{
									X = num50 + 5.0,
									Y = (num52 + num53) / 2.0 - 5.0,
									Text = $"{num24 / double_7:F0}",
									Color = "#4FC3F7",
									FontSize = 10.0
								});
								CanvasTexts.Add(new PreviewTextItem
								{
									X = num50 + 5.0,
									Y = (num53 + num54) / 2.0 - 5.0,
									Text = $"{(num51 - num24) / double_7:F0}",
									Color = "#4FC3F7",
									FontSize = 10.0
								});
								CanvasTexts.Add(new PreviewTextItem
								{
									X = num50 + 5.0,
									Y = (num54 + num55) / 2.0 - 5.0,
									Text = $"{num24 / double_7:F0}",
									Color = "#4FC3F7",
									FontSize = 10.0
								});
							}
							else
							{
								double double_10 = num4;
								double double_11 = num4 - num24;
								weEUUJFK9mc(CanvasLines, CanvasTexts, num50, double_10, num50, double_11, $"{num24 / double_7:F0}", "#4FC3F7", bool_5: true);
							}
						}
						continue;
					}
					if (!(num49 > ((WallDetailModel)eofUU4aWKdg).SectionOffsetThreshold))
					{
						double num56 = 100.0 * double_7;
						double num57 = num23 + num56;
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num16,
							Y1 = y,
							X2 = num16,
							Y2 = num57,
							Stroke = stroke,
							Thickness = 2.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num16,
							Y1 = num57,
							X2 = num17,
							Y2 = num23,
							Stroke = stroke,
							Thickness = 2.0
						});
						if (!(num24 <= 0.0))
						{
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num17,
								Y1 = num23,
								X2 = num17 + num18,
								Y2 = num23,
								Stroke = stroke,
								Thickness = 2.0
							});
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num17 + num18,
								Y1 = num23,
								X2 = num17 + num18,
								Y2 = num23 - num24,
								Stroke = "#FF5252",
								Thickness = 3.0
							});
						}
						if (num14 == 1 && num15 == 1)
						{
							double num58 = num17 + 25.0;
							double num59 = num20;
							if (((WallDetailModel)eofUU4aWKdg).EnableSoleSplicing)
							{
								double num60 = num4;
								double num61 = num4 - num24;
								double num62 = num4 - num59;
								double num63 = num4 - num59 - num24;
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num58,
									Y1 = num60,
									X2 = num58,
									Y2 = num63,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num58 - 4.0,
									Y1 = num60,
									X2 = num58 + 4.0,
									Y2 = num60,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num58 - 4.0,
									Y1 = num61,
									X2 = num58 + 4.0,
									Y2 = num61,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num58 - 4.0,
									Y1 = num62,
									X2 = num58 + 4.0,
									Y2 = num62,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasLines.Add(new PreviewLineItem
								{
									X1 = num58 - 4.0,
									Y1 = num63,
									X2 = num58 + 4.0,
									Y2 = num63,
									Stroke = "#4FC3F7",
									Thickness = 1.0
								});
								CanvasTexts.Add(new PreviewTextItem
								{
									X = num58 + 5.0,
									Y = (num60 + num61) / 2.0 - 5.0,
									Text = $"{num24 / double_7:F0}",
									Color = "#4FC3F7",
									FontSize = 10.0
								});
								CanvasTexts.Add(new PreviewTextItem
								{
									X = num58 + 5.0,
									Y = (num61 + num62) / 2.0 - 5.0,
									Text = $"{(num59 - num24) / double_7:F0}",
									Color = "#4FC3F7",
									FontSize = 10.0
								});
								CanvasTexts.Add(new PreviewTextItem
								{
									X = num58 + 5.0,
									Y = (num62 + num63) / 2.0 - 5.0,
									Text = $"{num24 / double_7:F0}",
									Color = "#4FC3F7",
									FontSize = 10.0
								});
							}
							else
							{
								double double_12 = num4;
								double double_13 = num4 - num24;
								weEUUJFK9mc(CanvasLines, CanvasTexts, num58, double_12, num58, double_13, $"{num24 / double_7:F0}", "#4FC3F7", bool_5: true);
							}
						}
						continue;
					}
					double num64 = 15.0;
					double num65 = ((WallDetailModel)eofUU4aWKdg).CutRebarLapMultiplier * num9 * double_7;
					double num66 = ((num15 == 0) ? 1 : (-1));
					if (num14 == 1)
					{
						num66 = ((num15 != 0) ? 1 : (-1));
					}
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num16,
						Y1 = y,
						X2 = num16,
						Y2 = num23,
						Stroke = stroke,
						Thickness = 2.0
					});
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num16,
						Y1 = num23,
						X2 = num16 + num64 * num66,
						Y2 = num23,
						Stroke = stroke,
						Thickness = 2.0
					});
					double num67 = num17;
					double y3 = num23 + num65;
					if (!(num65 <= 0.0))
					{
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num67,
							Y1 = num23,
							X2 = num67 + num18,
							Y2 = num23,
							Stroke = stroke,
							Thickness = 2.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num67 + num18,
							Y1 = num23,
							X2 = num67 + num18,
							Y2 = y3,
							Stroke = "#FF5252",
							Thickness = 2.0
						});
					}
					if (num14 == 1 && num15 == 1)
					{
						double num68 = num67 + 25.0;
						double num69 = ((WallDetailModel)eofUU4aWKdg).CutRebarLapMultiplier * num9 * double_7;
						double num70 = num20;
						if (!((WallDetailModel)eofUU4aWKdg).EnableSoleSplicing)
						{
							double double_14 = num4 + num69;
							double double_15 = num4;
							weEUUJFK9mc(CanvasLines, CanvasTexts, num68, double_14, num68, double_15, $"{num69 / double_7:F0}", "#4FC3F7", bool_5: true);
							continue;
						}
						double num71 = num4 + num69;
						double num72 = num4;
						double num73 = num4 - num70 + num69;
						double num74 = num4 - num70;
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num68,
							Y1 = num71,
							X2 = num68,
							Y2 = num74,
							Stroke = "#4FC3F7",
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num68 - 4.0,
							Y1 = num71,
							X2 = num68 + 4.0,
							Y2 = num71,
							Stroke = "#4FC3F7",
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num68 - 4.0,
							Y1 = num72,
							X2 = num68 + 4.0,
							Y2 = num72,
							Stroke = "#4FC3F7",
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num68 - 4.0,
							Y1 = num73,
							X2 = num68 + 4.0,
							Y2 = num73,
							Stroke = "#4FC3F7",
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num68 - 4.0,
							Y1 = num74,
							X2 = num68 + 4.0,
							Y2 = num74,
							Stroke = "#4FC3F7",
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = num68 + 5.0,
							Y = (num71 + num72) / 2.0 - 5.0,
							Text = $"{num69 / double_7:F0}",
							Color = "#4FC3F7",
							FontSize = 10.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = num68 + 5.0,
							Y = (num72 + num73) / 2.0 - 5.0,
							Text = $"{(num70 - num69) / double_7:F0}",
							Color = "#4FC3F7",
							FontSize = 10.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = num68 + 5.0,
							Y = (num73 + num74) / 2.0 - 5.0,
							Text = $"{num69 / double_7:F0}",
							Color = "#4FC3F7",
							FontSize = 10.0
						});
					}
				}
			}
		}
	}

	private void WJNUUNo1TAW(double double_6, double double_7)
	{
		foreach (WallStory PbuZWJVoN8P in ((WallDetailModel)eofUU4aWKdg).Stories)
		{
			WallStirrupConfig wallStirrupConfig2 = ((WallDetailModel)eofUU4aWKdg).StirrupList.FirstOrDefault((WallStirrupConfig x) => x.StoryIndex == PbuZWJVoN8P.Index);
			if (wallStirrupConfig2 != null)
			{
				double num = PbuZWJVoN8P.DrawY - PbuZWJVoN8P.DrawHeight;
				double drawY = PbuZWJVoN8P.DrawY;
				double num2 = PbuZWJVoN8P.SectionB * double_7 / 2.0;
				double num3 = wallStirrupConfig2.SpacingVertical * double_7;
				for (double num4 = drawY - ((WallDetailModel)eofUU4aWKdg).StirrupOffset * double_7; num4 > num; num4 -= num3)
				{
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = double_6 - num2,
						Y1 = num4,
						X2 = double_6 + num2,
						Y2 = num4,
						Stroke = "#81C784",
						Thickness = 1.0
					});
				}
			}
		}
	}

	private void DrawSection(int storyIndex)
	{
		SectionLines.Clear();
		SectionShapes.Clear();
		SectionTexts.Clear();
		SnapPoints.Clear();
		if (storyIndex < 0 || storyIndex >= ((WallDetailModel)eofUU4aWKdg).Stories.Count)
		{
			return;
		}
		WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories[storyIndex];
		WallMainRebarConfig wallMainRebarConfig2 = ((WallDetailModel)eofUU4aWKdg).MainRebarList.FirstOrDefault((WallMainRebarConfig x) => x.StoryIndex == storyIndex);
		double num = 300.0;
		double sectionB = wallStory2.SectionB;
		double sectionH = wallStory2.SectionH;
		double val = 440.0 / sectionH;
		double val2 = 240.0 / sectionB;
		double num2 = Math.Min(val, val2);
		if (!(num2 <= 2.4))
		{
			num2 = 2.4;
		}
		double num3 = 500.0 / 2.0;
		double num4 = num / 2.0;
		double num5 = sectionH * num2;
		double num6 = sectionB * num2;
		double num7 = num3 - num5 / 2.0;
		double num8 = num4 - num6 / 2.0;
		double num9 = num3 + num5 / 2.0;
		double num10 = num4 + num6 / 2.0;
		SectionShapes.Add(new PreviewShapeItem
		{
			Points = FormattableString.Invariant($"{num7},{num8} {num9},{num8} {num9},{num10} {num7},{num10}"),
			Stroke = "#81C784",
			Thickness = 2.0,
			Fill = "#37474F"
		});
		if (wallMainRebarConfig2 != null)
		{
			double num11 = (num10 - num8) * 0.2;
			double double_ = Math.Max(3.0, nw8UUR7fOwM(wallMainRebarConfig2.PrimaryDiameter) / 2.0 * num2 * 2.0);
			Math.Max(2.0, nw8UUR7fOwM(wallMainRebarConfig2.SecondaryDiameter) / 2.0 * num2 * 2.0);
			double num12 = num8 + num11;
			double num13 = num10 - num11;
			if (wallMainRebarConfig2.DistributionType == WallRebarDistributionType.Uniform)
			{
				double num14 = wallMainRebarConfig2.PrimarySpacing * num2;
				bool flag = true;
				int num15 = 1;
				for (double num16 = num7 + num11; num16 <= num9 - num11; num16 += num14 / 2.0)
				{
					QK3UUPHJUSS(num16, num12, double_, "#FF5252", "#FF5252", num15++);
					QK3UUPHJUSS(num16, num13, double_, "#FF5252", "#FF5252", num15++);
					flag = !flag;
				}
			}
			else
			{
				double num17 = wallMainRebarConfig2.EndZoneLength * num2;
				int num18 = 1;
				int endZoneQuantityX = wallMainRebarConfig2.EndZoneQuantityX;
				if (endZoneQuantityX > 0)
				{
					double num19 = num7 + num11;
					double num20 = num7 + num17;
					double num21 = ((endZoneQuantityX <= 1) ? 0.0 : ((num20 - num19) / (double)(endZoneQuantityX - 1)));
					for (int num22 = 0; num22 < endZoneQuantityX; num22++)
					{
						double double_2 = num19 + (double)num22 * num21;
						QK3UUPHJUSS(double_2, num12, double_, "#FF5252", "#FF5252", num18++);
						QK3UUPHJUSS(double_2, num13, double_, "#FF5252", "#FF5252", num18++);
					}
				}
				int centerQuantityX = wallMainRebarConfig2.CenterQuantityX;
				if (centerQuantityX > 0)
				{
					double num23 = num7 + num17;
					double num24 = (num9 - num17 - num23) / (double)(centerQuantityX + 1);
					for (int num25 = 1; num25 <= centerQuantityX; num25++)
					{
						double double_3 = num23 + (double)num25 * num24;
						QK3UUPHJUSS(double_3, num12, double_, "#64B5F6", "#64B5F6", num18++);
						QK3UUPHJUSS(double_3, num13, double_, "#64B5F6", "#64B5F6", num18++);
					}
				}
				int endZoneQuantityX2 = wallMainRebarConfig2.EndZoneQuantityX;
				if (endZoneQuantityX2 > 0)
				{
					double num26 = num9 - num17;
					double num27 = num9 - num11;
					double num28 = ((endZoneQuantityX2 <= 1) ? 0.0 : ((num27 - num26) / (double)(endZoneQuantityX2 - 1)));
					for (int num29 = 0; num29 < endZoneQuantityX2; num29++)
					{
						double double_4 = num26 + (double)num29 * num28;
						QK3UUPHJUSS(double_4, num12, double_, "#FF5252", "#FF5252", num18++);
						QK3UUPHJUSS(double_4, num13, double_, "#FF5252", "#FF5252", num18++);
					}
				}
				int quantityY = wallMainRebarConfig2.QuantityY;
				if (quantityY > 2)
				{
					double num30 = (num13 - num12) / (double)(quantityY - 1);
					double double_5 = num7 + num11;
					for (int num31 = 1; num31 < quantityY - 1; num31++)
					{
						double double_6 = num12 + (double)num31 * num30;
						QK3UUPHJUSS(double_5, double_6, double_, "#FF5252", "#FF5252", num18++);
					}
					double double_7 = num7 + num17;
					for (int num32 = 1; num32 < quantityY - 1; num32++)
					{
						double double_8 = num12 + (double)num32 * num30;
						QK3UUPHJUSS(double_7, double_8, double_, "#FF5252", "#FF5252", num18++);
					}
					double double_9 = num9 - num17;
					for (int num33 = 1; num33 < quantityY - 1; num33++)
					{
						double double_10 = num12 + (double)num33 * num30;
						QK3UUPHJUSS(double_9, double_10, double_, "#FF5252", "#FF5252", num18++);
					}
					double double_11 = num9 - num11;
					for (int num34 = 1; num34 < quantityY - 1; num34++)
					{
						double double_12 = num12 + (double)num34 * num30;
						QK3UUPHJUSS(double_11, double_12, double_, "#FF5252", "#FF5252", num18++);
					}
				}
				SectionLines.Add(new PreviewLineItem
				{
					X1 = num7 + num17,
					Y1 = num8 - 5.0,
					X2 = num7 + num17,
					Y2 = num10 + 5.0,
					Stroke = "#FF5252",
					Thickness = 1.0,
					StrokeDashArray = "3 2"
				});
				SectionLines.Add(new PreviewLineItem
				{
					X1 = num9 - num17,
					Y1 = num8 - 5.0,
					X2 = num9 - num17,
					Y2 = num10 + 5.0,
					Stroke = "#FF5252",
					Thickness = 1.0,
					StrokeDashArray = "3 2"
				});
			}
		}
		WallStirrupConfig wallStirrupConfig2 = ((WallDetailModel)eofUU4aWKdg).StirrupList.FirstOrDefault((WallStirrupConfig x) => x.StoryIndex == storyIndex);
		if (wallStirrupConfig2 != null)
		{
			double num35 = (num10 - num8) * 0.08;
			double num36 = num7 + num35;
			double num37 = num9 - num35;
			double num38 = num8 + num35;
			double num39 = num10 - num35;
			SectionShapes.Add(new PreviewShapeItem
			{
				Points = FormattableString.Invariant($"{num36},{num38} {num37},{num38} {num37},{num39} {num36},{num39}"),
				Stroke = "#FF5252",
				Thickness = 1.5,
				Fill = "Transparent"
			});
			if (wallMainRebarConfig2 != null && !string.IsNullOrEmpty(wallStirrupConfig2.PickPosition))
			{
				double num40 = 5.0;
				string[] array = wallStirrupConfig2.PickPosition.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string obj in array)
				{
					string[] array2 = obj.Trim().Split('-');
					if (array2.Length != 2 || !int.TryParse(array2[0], out var mRrZWhZe6Fw) || !int.TryParse(array2[1], out var exnZWwrWGIl))
					{
						continue;
					}
					M2XomaZWUdx1EpaROTHd m2XomaZWUdx1EpaROTHd = SnapPoints.FirstOrDefault((M2XomaZWUdx1EpaROTHd p) => p.Index == mRrZWhZe6Fw);
					M2XomaZWUdx1EpaROTHd m2XomaZWUdx1EpaROTHd2 = SnapPoints.FirstOrDefault((M2XomaZWUdx1EpaROTHd p) => p.Index == exnZWwrWGIl);
					if (m2XomaZWUdx1EpaROTHd != null && m2XomaZWUdx1EpaROTHd2 != null)
					{
						if (Math.Abs(m2XomaZWUdx1EpaROTHd.X - m2XomaZWUdx1EpaROTHd2.X) >= 1.0)
						{
							SectionLines.Add(new PreviewLineItem
							{
								X1 = m2XomaZWUdx1EpaROTHd.X,
								Y1 = m2XomaZWUdx1EpaROTHd.Y,
								X2 = m2XomaZWUdx1EpaROTHd2.X,
								Y2 = m2XomaZWUdx1EpaROTHd2.Y,
								Stroke = "#FF5252",
								Thickness = 1.0
							});
							continue;
						}
						SectionLines.Add(new PreviewLineItem
						{
							X1 = m2XomaZWUdx1EpaROTHd.X,
							Y1 = m2XomaZWUdx1EpaROTHd.Y,
							X2 = m2XomaZWUdx1EpaROTHd2.X,
							Y2 = m2XomaZWUdx1EpaROTHd2.Y,
							Stroke = "#FF5252",
							Thickness = 1.0
						});
						SectionLines.Add(new PreviewLineItem
						{
							X1 = m2XomaZWUdx1EpaROTHd.X - num40,
							Y1 = m2XomaZWUdx1EpaROTHd.Y,
							X2 = m2XomaZWUdx1EpaROTHd.X + num40,
							Y2 = m2XomaZWUdx1EpaROTHd.Y,
							Stroke = "#FF5252",
							Thickness = 1.0
						});
						SectionLines.Add(new PreviewLineItem
						{
							X1 = m2XomaZWUdx1EpaROTHd2.X - num40,
							Y1 = m2XomaZWUdx1EpaROTHd2.Y,
							X2 = m2XomaZWUdx1EpaROTHd2.X + num40,
							Y2 = m2XomaZWUdx1EpaROTHd2.Y,
							Stroke = "#FF5252",
							Thickness = 1.0
						});
					}
				}
			}
		}
		double num42 = num9 + 15.0;
		SectionLines.Add(new PreviewLineItem
		{
			X1 = num42,
			Y1 = num8,
			X2 = num42,
			Y2 = num10,
			Stroke = "#64B5F6",
			Thickness = 1.0
		});
		SectionLines.Add(new PreviewLineItem
		{
			X1 = num42 - 5.0,
			Y1 = num8,
			X2 = num42 + 5.0,
			Y2 = num8,
			Stroke = "#64B5F6",
			Thickness = 1.0
		});
		SectionLines.Add(new PreviewLineItem
		{
			X1 = num42 - 5.0,
			Y1 = num10,
			X2 = num42 + 5.0,
			Y2 = num10,
			Stroke = "#64B5F6",
			Thickness = 1.0
		});
		SectionTexts.Add(new PreviewTextItem
		{
			X = num42 + 5.0,
			Y = num4 - 5.0,
			Text = $"{sectionB:F0}",
			Color = "#64B5F6",
			FontSize = 10.0
		});
		double num43 = num10 + 25.0;
		double num44 = num10 + 55.0;
		if (wallMainRebarConfig2 == null || wallMainRebarConfig2.DistributionType != WallRebarDistributionType.ConcentratedEnds)
		{
			num44 = num43;
		}
		else
		{
			double num45 = wallMainRebarConfig2.EndZoneLength * num2;
			double endZoneLength = wallMainRebarConfig2.EndZoneLength;
			double value = sectionH - 2.0 * endZoneLength;
			SectionLines.Add(new PreviewLineItem
			{
				X1 = num7,
				Y1 = num43,
				X2 = num7 + num45,
				Y2 = num43,
				Stroke = "#B0BEC5",
				Thickness = 1.0
			});
			SectionLines.Add(new PreviewLineItem
			{
				X1 = num7,
				Y1 = num43 - 5.0,
				X2 = num7,
				Y2 = num43 + 5.0,
				Stroke = "#B0BEC5",
				Thickness = 1.0
			});
			SectionLines.Add(new PreviewLineItem
			{
				X1 = num7 + num45,
				Y1 = num43 - 5.0,
				X2 = num7 + num45,
				Y2 = num43 + 5.0,
				Stroke = "#B0BEC5",
				Thickness = 1.0
			});
			SectionTexts.Add(new PreviewTextItem
			{
				X = num7 + num45 / 2.0 - 15.0,
				Y = num43 + 5.0,
				Text = $"{endZoneLength:F0}",
				Color = "#B0BEC5",
				FontSize = 10.0
			});
			SectionLines.Add(new PreviewLineItem
			{
				X1 = num7 + num45,
				Y1 = num43,
				X2 = num9 - num45,
				Y2 = num43,
				Stroke = "#B0BEC5",
				Thickness = 1.0
			});
			SectionTexts.Add(new PreviewTextItem
			{
				X = num3 - 20.0,
				Y = num43 + 5.0,
				Text = $"{value:F0}",
				Color = "#B0BEC5",
				FontSize = 10.0
			});
			SectionLines.Add(new PreviewLineItem
			{
				X1 = num9 - num45,
				Y1 = num43,
				X2 = num9,
				Y2 = num43,
				Stroke = "#B0BEC5",
				Thickness = 1.0
			});
			SectionLines.Add(new PreviewLineItem
			{
				X1 = num9 - num45,
				Y1 = num43 - 5.0,
				X2 = num9 - num45,
				Y2 = num43 + 5.0,
				Stroke = "#B0BEC5",
				Thickness = 1.0
			});
			SectionLines.Add(new PreviewLineItem
			{
				X1 = num9,
				Y1 = num43 - 5.0,
				X2 = num9,
				Y2 = num43 + 5.0,
				Stroke = "#B0BEC5",
				Thickness = 1.0
			});
			SectionTexts.Add(new PreviewTextItem
			{
				X = num9 - num45 / 2.0 - 15.0,
				Y = num43 + 5.0,
				Text = $"{endZoneLength:F0}",
				Color = "#B0BEC5",
				FontSize = 10.0
			});
		}
		SectionLines.Add(new PreviewLineItem
		{
			X1 = num7,
			Y1 = num44,
			X2 = num9,
			Y2 = num44,
			Stroke = "#B0BEC5",
			Thickness = 1.0
		});
		SectionLines.Add(new PreviewLineItem
		{
			X1 = num7,
			Y1 = num44 - 5.0,
			X2 = num7,
			Y2 = num44 + 5.0,
			Stroke = "#B0BEC5",
			Thickness = 1.0
		});
		SectionLines.Add(new PreviewLineItem
		{
			X1 = num9,
			Y1 = num44 - 5.0,
			X2 = num9,
			Y2 = num44 + 5.0,
			Stroke = "#B0BEC5",
			Thickness = 1.0
		});
		SectionTexts.Add(new PreviewTextItem
		{
			X = num3 - 20.0,
			Y = num44 + 5.0,
			Text = $"{sectionH:F0}",
			Color = "#B0BEC5",
			FontSize = 10.0
		});
		SectionTexts.Add(new PreviewTextItem
		{
			X = -5.0,
			Y = num4 + 45.0,
			Text = "Mặt cắt: " + wallStory2.LevelName,
			Color = "#B0BEC5",
			FontSize = 12.0,
			FontWeight = "Bold",
			Rotation = -90.0
		});
		string text = "";
		if (wallMainRebarConfig2 != null)
		{
			if (wallMainRebarConfig2.DistributionType == WallRebarDistributionType.Uniform)
			{
				int value2 = (int)((sectionH - 2.0 * ((WallDetailModel)eofUU4aWKdg).Cover) / wallMainRebarConfig2.PrimarySpacing) + 1;
				text = $"Thep chu: {wallMainRebarConfig2.QuantityY}x{value2}{wallMainRebarConfig2.PrimaryDiameter} a{wallMainRebarConfig2.PrimarySpacing:F0}";
			}
			else
			{
				text = $"Bien: {wallMainRebarConfig2.QuantityY}x{wallMainRebarConfig2.EndZoneQuantityX}{wallMainRebarConfig2.PrimaryDiameter} (x2) - Giua: {wallMainRebarConfig2.QuantityY}x{wallMainRebarConfig2.CenterQuantityX}{wallMainRebarConfig2.SecondaryDiameter}";
			}
			SectionTexts.Add(new PreviewTextItem
			{
				X = num3 - (double)text.Length * 3.0,
				Y = num44 + 25.0,
				Text = text,
				Color = "#81C784",
				FontSize = 10.0,
				FontWeight = "Normal"
			});
		}
		if (wallStirrupConfig2 != null)
		{
			hIXUUTIWkP6(wallStirrupConfig2, num7, num8, num9, num2);
		}
	}

	private void IM3UUctMrxJ(int int_0)
	{
		SectionCompareLines.Clear();
		SectionCompareShapes.Clear();
		SectionCompareTexts.Clear();
		if (int_0 < 0 || int_0 >= ((WallDetailModel)eofUU4aWKdg).Stories.Count)
		{
			return;
		}
		WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories[int_0];
		WallStory wallStory3 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == int_0 + 1);
		if (wallStory3 != null)
		{
			double num = 350.0;
			double num2 = 150.0;
			double sectionB = wallStory2.SectionB;
			double sectionH = wallStory2.SectionH;
			double num3 = Math.Max(sectionB, wallStory3.SectionB);
			double num4 = Math.Max(sectionH, wallStory3.SectionH);
			double val = 300.0 / num4;
			double val2 = 100.0 / num3;
			double num5 = Math.Min(val, val2);
			if (!(num5 <= 1.5))
			{
				num5 = 1.5;
			}
			double num6 = num / 2.0;
			double num7 = num2 / 2.0;
			double num8 = sectionH * num5;
			double num9 = sectionB * num5;
			double num10 = num6 - num8 / 2.0;
			double num11 = num7 - num9 / 2.0;
			double num12 = num6 + num8 / 2.0;
			double num13 = num7 + num9 / 2.0;
			SectionCompareShapes.Add(new PreviewShapeItem
			{
				Points = FormattableString.Invariant($"{num10},{num11} {num12},{num11} {num12},{num13} {num10},{num13}"),
				Stroke = "#81C784",
				Thickness = 1.0,
				Fill = "Transparent"
			});
			double sectionB2 = wallStory3.SectionB;
			double num14 = wallStory3.SectionH * num5;
			double num15 = sectionB2 * num5;
			double num16 = 0.0;
			double num17 = 0.0;
			Wall wall = wallStory2.WallElement as Wall;
			Wall wall2 = wallStory3.WallElement as Wall;
			if (wall != null && wall2 != null)
			{
				LocationCurve locationCurve = wall.Location as LocationCurve;
				LocationCurve locationCurve2 = wall2.Location as LocationCurve;
				if (locationCurve != null && locationCurve2 != null)
				{
					XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
					XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
					XYZ endPoint3 = locationCurve2.Curve.GetEndPoint(0);
					XYZ endPoint4 = locationCurve2.Curve.GetEndPoint(1);
					XYZ xYZ = (endPoint + endPoint2) / 2.0;
					XYZ xYZ2 = (endPoint3 + endPoint4) / 2.0;
					XYZ xYZ3 = (endPoint2 - endPoint).Normalize();
					XYZ xYZ4 = new XYZ(0.0 - xYZ3.Y, xYZ3.X, 0.0);
					double num18 = (xYZ2.X - xYZ.X) * 304.8;
					double num19 = (xYZ2.Y - xYZ.Y) * 304.8;
					num16 = num18 * xYZ4.X + num19 * xYZ4.Y;
					num17 = num18 * xYZ3.X + num19 * xYZ3.Y;
				}
			}
			double num20 = num17 * num5;
			double num21 = (0.0 - num16) * num5;
			double num22 = num6 + num20 - num14 / 2.0;
			double num23 = num7 + num21 - num15 / 2.0;
			double num24 = num22 + num14;
			double num25 = num23 + num15;
			SectionCompareShapes.Add(new PreviewShapeItem
			{
				Points = FormattableString.Invariant($"{num22},{num23} {num24},{num23} {num24},{num25} {num22},{num25}"),
				Stroke = "#FFB74D",
				Thickness = 0.8,
				Fill = "Transparent"
			});
			double num26 = 8.0;
			double value = (num10 - num22) / num5;
			if (!(Math.Abs(value) <= 1.0))
			{
				double num27 = Math.Max(num13, num25) + num26;
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num10,
					Y1 = num27,
					X2 = num22,
					Y2 = num27,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num10,
					Y1 = num27 - 3.0,
					X2 = num10,
					Y2 = num27 + 3.0,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num22,
					Y1 = num27 - 3.0,
					X2 = num22,
					Y2 = num27 + 3.0,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				double x = Math.Min(num10, num22) + Math.Abs(num10 - num22) / 2.0 - 10.0;
				SectionCompareTexts.Add(new PreviewTextItem
				{
					X = x,
					Y = num27 + 3.0,
					Text = $"{Math.Abs(value):F0}",
					Color = "#FFB74D",
					FontSize = 9.0
				});
			}
			double value2 = (num24 - num12) / num5;
			if (!(Math.Abs(value2) <= 1.0))
			{
				double num28 = Math.Max(num13, num25) + num26;
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num12,
					Y1 = num28,
					X2 = num24,
					Y2 = num28,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num12,
					Y1 = num28 - 3.0,
					X2 = num12,
					Y2 = num28 + 3.0,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num24,
					Y1 = num28 - 3.0,
					X2 = num24,
					Y2 = num28 + 3.0,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				double x2 = Math.Min(num12, num24) + Math.Abs(num12 - num24) / 2.0 - 10.0;
				SectionCompareTexts.Add(new PreviewTextItem
				{
					X = x2,
					Y = num28 + 3.0,
					Text = $"{Math.Abs(value2):F0}",
					Color = "#FFB74D",
					FontSize = 9.0
				});
			}
			double value3 = (num23 - num11) / num5;
			if (Math.Abs(value3) > 1.0)
			{
				double num29 = Math.Max(num12, num24) + num26;
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num29,
					Y1 = num11,
					X2 = num29,
					Y2 = num23,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num29 - 3.0,
					Y1 = num11,
					X2 = num29 + 3.0,
					Y2 = num11,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num29 - 3.0,
					Y1 = num23,
					X2 = num29 + 3.0,
					Y2 = num23,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				double y = Math.Min(num11, num23) + Math.Abs(num11 - num23) / 2.0 - 5.0;
				SectionCompareTexts.Add(new PreviewTextItem
				{
					X = num29 + 3.0,
					Y = y,
					Text = $"{Math.Abs(value3):F0}",
					Color = "#FFB74D",
					FontSize = 9.0
				});
			}
			double value4 = (num13 - num25) / num5;
			if (!(Math.Abs(value4) <= 1.0))
			{
				double num30 = Math.Max(num12, num24) + num26;
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num30,
					Y1 = num13,
					X2 = num30,
					Y2 = num25,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num30 - 3.0,
					Y1 = num13,
					X2 = num30 + 3.0,
					Y2 = num13,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				SectionCompareLines.Add(new PreviewLineItem
				{
					X1 = num30 - 3.0,
					Y1 = num25,
					X2 = num30 + 3.0,
					Y2 = num25,
					Stroke = "#FFB74D",
					Thickness = 1.0
				});
				double y2 = Math.Min(num13, num25) + Math.Abs(num13 - num25) / 2.0 - 5.0;
				SectionCompareTexts.Add(new PreviewTextItem
				{
					X = num30 + 3.0,
					Y = y2,
					Text = $"{Math.Abs(value4):F0}",
					Color = "#FFB74D",
					FontSize = 9.0
				});
			}
			SectionCompareLines.Add(new PreviewLineItem
			{
				X1 = 20.0,
				Y1 = num7,
				X2 = num - 20.0,
				Y2 = num7,
				Stroke = "#FF5252",
				Thickness = 0.5
			});
			SectionCompareLines.Add(new PreviewLineItem
			{
				X1 = num6,
				Y1 = 10.0,
				X2 = num6,
				Y2 = num2 - 10.0,
				Stroke = "#FF5252",
				Thickness = 0.5
			});
			SectionCompareTexts.Add(new PreviewTextItem
			{
				X = num / 2.0 - 50.0,
				Y = 5.0,
				Text = "So sánh mặt cắt",
				Color = "#B0BEC5",
				FontSize = 11.0,
				FontWeight = "Bold"
			});
			SectionCompareTexts.Add(new PreviewTextItem
			{
				X = 5.0,
				Y = num2 - 15.0,
				Text = "▪ " + wallStory2.LevelName,
				Color = "#81C784",
				FontSize = 9.0
			});
			SectionCompareTexts.Add(new PreviewTextItem
			{
				X = 100.0,
				Y = num2 - 15.0,
				Text = "▪ " + wallStory3.LevelName,
				Color = "#FFB74D",
				FontSize = 9.0
			});
		}
		else
		{
			SectionCompareTexts.Add(new PreviewTextItem
			{
				X = 150.0,
				Y = 80.0,
				Text = "Tầng đỉnh - không có so sánh",
				Color = "#B0BEC5",
				FontSize = 11.0
			});
		}
	}

	private void hIXUUTIWkP6(WallStirrupConfig wallStirrupConfig_0, double double_6, double double_7, double double_8, double double_9)
	{
		WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory x) => x.Index == wallStirrupConfig_0.StoryIndex);
		if (wallStory2 == null || IsStirrupHookSelected)
		{
			return;
		}
		double sectionH = wallStory2.SectionH;
		double sectionB = wallStory2.SectionB;
		double cover = ((WallDetailModel)eofUU4aWKdg).Cover;
		WallStirrupShapeType wallStirrupShapeType = wallStirrupConfig_0.OuterShape;
		double value = wallStirrupConfig_0.OuterA;
		_ = wallStirrupConfig_0.OuterB;
		double num = wallStirrupConfig_0.OuterLap;
		if (IsStirrupEndZoneSelected)
		{
			wallStirrupShapeType = wallStirrupConfig_0.EndZoneShape;
			value = wallStirrupConfig_0.EndZoneA;
			_ = wallStirrupConfig_0.EndZoneB;
			num = wallStirrupConfig_0.EndZoneLap;
		}
		double num2 = nw8UUR7fOwM(wallStirrupConfig_0.Diameter);
		double num3;
		object obj;
		if (IsStirrupEndZoneSelected)
		{
			WallMainRebarConfig wallMainRebarConfig2 = ((WallDetailModel)eofUU4aWKdg).MainRebarList.FirstOrDefault((WallMainRebarConfig r) => r.StoryIndex == wallStirrupConfig_0.StoryIndex);
			num3 = wallMainRebarConfig2?.EndZoneLength ?? 400.0;
			if (wallMainRebarConfig2 == null)
			{
				obj = null;
			}
			else
			{
				obj = wallMainRebarConfig2.PrimaryDiameter;
				if (obj != null)
				{
					goto IL_0540;
				}
			}
			obj = "D16";
			goto IL_0540;
		}
		double num4 = sectionH - 2.0 * cover;
		goto IL_056a;
		IL_0540:
		double num5 = nw8UUR7fOwM((string)obj);
		double num6 = num2;
		num4 = num3 - cover + 0.5 * num5 + 0.5 * num6;
		goto IL_056a;
		IL_056a:
		double num7 = sectionB - 2.0 * cover;
		double num8 = double_6 + num4 * double_9;
		double num9 = double_7 - 30.0;
		double num10 = num9 - num7 * double_9;
		double num11 = num * double_9;
		switch (wallStirrupShapeType)
		{
		case WallStirrupShapeType.LAP:
		{
			double num13 = num11;
			SectionLines.Add(new PreviewLineItem
			{
				X1 = double_6,
				Y1 = num10,
				X2 = num8,
				Y2 = num10,
				Stroke = "#B0BEC5",
				Thickness = 2.0
			});
			SectionLines.Add(new PreviewLineItem
			{
				X1 = double_6,
				Y1 = num10,
				X2 = double_6,
				Y2 = num9,
				Stroke = "#B0BEC5",
				Thickness = 2.0
			});
			SectionLines.Add(new PreviewLineItem
			{
				X1 = double_6,
				Y1 = num9,
				X2 = double_6 + num13,
				Y2 = num9,
				Stroke = "#B0BEC5",
				Thickness = 2.0
			});
			SectionTexts.Add(new PreviewTextItem
			{
				X = (double_6 + num8) / 2.0 - 15.0,
				Y = num10 + 5.0,
				Text = $"{num4:0}",
				Color = "#64B5F6",
				FontSize = 9.0
			});
			SectionTexts.Add(new PreviewTextItem
			{
				X = double_6 + 5.0,
				Y = (num10 + num9) / 2.0 - 5.0,
				Text = $"{num7:0}",
				Color = "#64B5F6",
				FontSize = 9.0,
				Rotation = -90.0
			});
			SectionTexts.Add(new PreviewTextItem
			{
				X = double_6 + num13 / 2.0 - 10.0,
				Y = num9 - 12.0,
				Text = $"{num:0}",
				Color = "#FF5252",
				FontSize = 9.0
			});
			break;
		}
		case WallStirrupShapeType.CN:
		{
			SectionShapes.Add(new PreviewShapeItem
			{
				Points = FormattableString.Invariant($"{double_6},{num10} {num8},{num10} {num8},{num9} {double_6},{num9}"),
				Stroke = "#B0BEC5",
				Thickness = 2.0,
				Fill = "Transparent"
			});
			double num12 = (double_6 + num8) / 2.0;
			SectionTexts.Add(new PreviewTextItem
			{
				X = num12 - 15.0,
				Y = num10 + 5.0,
				Text = $"{num4:0}",
				Color = "#64B5F6",
				FontSize = 9.0
			});
			SectionTexts.Add(new PreviewTextItem
			{
				X = double_6 + 5.0,
				Y = (num10 + num9) / 2.0 - 5.0,
				Text = $"{num7:0}",
				Color = "#64B5F6",
				FontSize = 9.0,
				Rotation = -90.0
			});
			break;
		}
		case WallStirrupShapeType.AB:
			SectionLines.Add(new PreviewLineItem
			{
				X1 = double_6,
				Y1 = num9,
				X2 = num8,
				Y2 = num9,
				Stroke = "#B0BEC5",
				Thickness = 2.0
			});
			SectionLines.Add(new PreviewLineItem
			{
				X1 = double_6,
				Y1 = num10,
				X2 = double_6,
				Y2 = num9,
				Stroke = "#B0BEC5",
				Thickness = 2.0
			});
			SectionLines.Add(new PreviewLineItem
			{
				X1 = num8,
				Y1 = num10,
				X2 = num8,
				Y2 = num9,
				Stroke = "#B0BEC5",
				Thickness = 2.0
			});
			SectionTexts.Add(new PreviewTextItem
			{
				X = (double_6 + num8) / 2.0 - 15.0,
				Y = num9 - 12.0,
				Text = $"{num4:0}",
				Color = "#64B5F6",
				FontSize = 9.0
			});
			SectionTexts.Add(new PreviewTextItem
			{
				X = double_6 + 5.0,
				Y = (num10 + num9) / 2.0 - 5.0,
				Text = $"{value:0}",
				Color = "#64B5F6",
				FontSize = 9.0,
				Rotation = -90.0
			});
			break;
		}
	}

	private void jLCUU3MDtnw(double double_6, double double_7, double double_8, string string_4)
	{
		double num = (double_8 - double_7) / 4.0;
		SectionLines.Add(new PreviewLineItem
		{
			X1 = double_6,
			Y1 = double_7,
			X2 = double_6 - 5.0,
			Y2 = double_7 + num,
			Stroke = string_4,
			Thickness = 1.0
		});
		SectionLines.Add(new PreviewLineItem
		{
			X1 = double_6 - 5.0,
			Y1 = double_7 + num,
			X2 = double_6 + 5.0,
			Y2 = double_7 + num * 3.0,
			Stroke = string_4,
			Thickness = 1.0
		});
		SectionLines.Add(new PreviewLineItem
		{
			X1 = double_6 + 5.0,
			Y1 = double_7 + num * 3.0,
			X2 = double_6,
			Y2 = double_8,
			Stroke = string_4,
			Thickness = 1.0
		});
	}

	private void c50UUZ4Ai5w(double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, bool bool_5)
	{
		string string_ = ((!bool_5) ? "Transparent" : "#FF5252");
		string string_2 = ((!bool_5) ? "#81C784" : "#FF5252");
		for (double num = double_6; num <= double_7; num += double_10)
		{
			QK3UUPHJUSS(num, double_8, double_11, string_, string_2);
			QK3UUPHJUSS(num, double_9, double_11, string_, string_2);
		}
	}

	private void QK3UUPHJUSS(double double_6, double double_7, double double_8, string string_4, string string_5, int int_0 = 0)
	{
		int num = 12;
		string text = "";
		for (int i = 0; i < num; i++)
		{
			double num2 = Math.PI * 2.0 * (double)i / (double)num;
			double value = double_6 + double_8 * Math.Cos(num2);
			double value2 = double_7 + double_8 * Math.Sin(num2);
			if (i > 0)
			{
				text += " ";
			}
			text += $"{value:F1},{value2:F1}";
		}
		SectionShapes.Add(new PreviewShapeItem
		{
			Points = text,
			Fill = string_4,
			Stroke = string_5,
			Thickness = 1.5
		});
		if (int_0 > 0)
		{
			SectionTexts.Add(new PreviewTextItem
			{
				X = double_6 + double_8 + 1.0,
				Y = double_7 - double_8 - 1.0,
				Text = int_0.ToString(),
				Color = "#B0BEC5",
				FontSize = 4.0
			});
			SnapPoints.Add(new M2XomaZWUdx1EpaROTHd
			{
				Index = int_0,
				X = double_6,
				Y = double_7
			});
		}
	}

	private double nw8UUR7fOwM(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			return 16.0;
		}
		if (!double.TryParse(new string(string_4.Where(char.IsDigit).ToArray()), out var result))
		{
			return 16.0;
		}
		return result;
	}

	private void weEUUJFK9mc(ObservableCollection<PreviewLineItem> observableCollection_10, ObservableCollection<PreviewTextItem> observableCollection_11, double double_6, double double_7, double double_8, double double_9, string string_4, string string_5, bool bool_5)
	{
		observableCollection_10.Add(new PreviewLineItem
		{
			X1 = double_6,
			Y1 = double_7,
			X2 = double_8,
			Y2 = double_9,
			Stroke = string_5,
			Thickness = 1.0
		});
		double num = 3.0;
		if (!bool_5)
		{
			observableCollection_10.Add(new PreviewLineItem
			{
				X1 = double_6,
				Y1 = double_7 - num,
				X2 = double_6,
				Y2 = double_7 + num,
				Stroke = string_5,
				Thickness = 1.0
			});
			observableCollection_10.Add(new PreviewLineItem
			{
				X1 = double_8,
				Y1 = double_9 - num,
				X2 = double_8,
				Y2 = double_9 + num,
				Stroke = string_5,
				Thickness = 1.0
			});
			observableCollection_11.Add(new PreviewTextItem
			{
				X = (double_6 + double_8) / 2.0 - (double)string_4.Length * 3.0,
				Y = double_7 - 15.0,
				Text = string_4,
				Color = string_5,
				FontSize = 10.0,
				Rotation = 0.0
			});
		}
		else
		{
			observableCollection_10.Add(new PreviewLineItem
			{
				X1 = double_6 - num,
				Y1 = double_7,
				X2 = double_6 + num,
				Y2 = double_7,
				Stroke = string_5,
				Thickness = 1.0
			});
			observableCollection_10.Add(new PreviewLineItem
			{
				X1 = double_8 - num,
				Y1 = double_9,
				X2 = double_8 + num,
				Y2 = double_9,
				Stroke = string_5,
				Thickness = 1.0
			});
			observableCollection_11.Add(new PreviewTextItem
			{
				X = double_6 - 15.0,
				Y = (double_7 + double_9) / 2.0 - (double)string_4.Length * 3.0,
				Text = string_4,
				Color = string_5,
				FontSize = 10.0,
				Rotation = -90.0
			});
		}
	}

	private void ExecuteApply(Window window)
	{
		try
		{
			using (Transaction transaction = new Transaction(GjfUUEciA6k, "Vẽ thép vách"))
			{
				transaction.Start();
				CreateReinforcement();
				transaction.Commit();
			}
			MessageBox.Show("Đã tạo thép vách thành công!", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			window?.Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void CreateReinforcement()
	{
		if (eofUU4aWKdg != null && ((WallDetailModel)eofUU4aWKdg).Stories.Count != 0)
		{
			wmvUUvCxdQf();
			GvtUUhF9pQD();
			FVRUUwxSOga();
			aqrUUBrsbgJ();
			RncUUQl62UR();
			jhbUU6gwS44();
			KR2UUfNe9tT();
			GjfUUEciA6k.Regenerate();
			PxFUUD9anyM();
		}
	}

	private void PxFUUD9anyM()
	{
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "WallMainRebar_Log.txt");
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
		handler.AppendLiteral("=== CreateMainRebar called at ");
		handler.AppendFormatted(DateTime.Now);
		handler.AppendLiteral(" ===");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
		handler.AppendLiteral("MainRebarList.Count = ");
		handler.AppendFormatted(((WallDetailModel)eofUU4aWKdg).MainRebarList.Count);
		stringBuilder4.AppendLine(ref handler);
		if (GjfUUEciA6k != null && ((WallDetailModel)eofUU4aWKdg).MainRebarList.Count != 0)
		{
			((WallDetailModel)eofUU4aWKdg).Stories.Max((WallStory s) => s.Index);
			double cover = ((WallDetailModel)eofUU4aWKdg).Cover;
			int num = 0;
			int num2 = 0;
			try
			{
				foreach (WallMainRebarConfig NvtZWfKwR0g in ((WallDetailModel)eofUU4aWKdg).MainRebarList)
				{
					WallStory MqZZW8m12QA = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == NvtZWfKwR0g.StoryIndex);
					if (MqZZW8m12QA != null && MqZZW8m12QA.WallElement != null)
					{
						if (MqZZW8m12QA.WallElement is Wall wall)
						{
							Element element = wall;
							if (!(wall.Location is LocationCurve locationCurve))
							{
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder5 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
								handler.AppendLiteral("Skip story ");
								handler.AppendFormatted(MqZZW8m12QA.LevelName);
								handler.AppendLiteral(": LocationCurve is null");
								stringBuilder5.AppendLine(ref handler);
								continue;
							}
							XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
							XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - endPoint).Normalize();
							XYZ orientation = wall.Orientation;
							double sectionH = MqZZW8m12QA.SectionH;
							double sectionB = MqZZW8m12QA.SectionB;
							double clearHeight = MqZZW8m12QA.ClearHeight;
							double z = MqZZW8m12QA.BasePoint.Z;
							double num3 = X7cUUS9oBZX(wall, z, MqZZW8m12QA.Height.UkxndTOb2wG());
							double num4 = j5PUUWh2WBb(wall, num3, z, clearHeight.UkxndTOb2wG(), MqZZW8m12QA.Height.UkxndTOb2wG());
							double num5 = (MqZZW8m12QA.Height - clearHeight).UkxndTOb2wG();
							if (!(num5 >= 0.5))
							{
								num5 = 1.5;
							}
							if (num4 != double.MaxValue && num3 - num4 > num5 + 1.0)
							{
								num3 = num4 + num5;
							}
							double num6 = cover.UkxndTOb2wG();
							XYZ basePoint = MqZZW8m12QA.BasePoint;
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder6 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(52, 5, stringBuilder2);
							handler.AppendLiteral("\nStory ");
							handler.AppendFormatted(MqZZW8m12QA.LevelName);
							handler.AppendLiteral(": wallLen=");
							handler.AppendFormatted(sectionH);
							handler.AppendLiteral("mm, thickness=");
							handler.AppendFormatted(sectionB);
							handler.AppendLiteral("mm, baseZ=");
							handler.AppendFormatted(z, "F4");
							handler.AppendLiteral("ft, topZ=");
							handler.AppendFormatted(num3, "F4");
							handler.AppendLiteral("ft");
							stringBuilder6.AppendLine(ref handler);
							List<KbUgmcZWeyZBMFrlBBLd> list = Hj7UUbWXIjR(NvtZWfKwR0g, cover, sectionH);
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder7 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(36, 2, stringBuilder2);
							handler.AppendLiteral("  barPositions.Count = ");
							handler.AppendFormatted(list.Count);
							handler.AppendLiteral(", DistType = ");
							handler.AppendFormatted(NvtZWfKwR0g.DistributionType);
							stringBuilder7.AppendLine(ref handler);
							if (list.Count > 0)
							{
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder8 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
								handler.AppendLiteral("  Bar positions (mm): ");
								handler.AppendFormatted(string.Join(", ", list.Select((KbUgmcZWeyZBMFrlBBLd bp) => bp.PositionMm.ToString("F1"))));
								stringBuilder8.AppendLine(ref handler);
								for (int num7 = 1; num7 < list.Count; num7++)
								{
									double value = list[num7].PositionMm - list[num7 - 1].PositionMm;
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder9 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(8, 2, stringBuilder2);
									handler.AppendLiteral("  sp[");
									handler.AppendFormatted(num7);
									handler.AppendLiteral("]=");
									handler.AppendFormatted(value, "F1");
									handler.AppendLiteral(" ");
									stringBuilder9.Append(ref handler);
								}
								stringBuilder.AppendLine();
							}
							if (list.Count == 0)
							{
								stringBuilder.AppendLine("  SKIP: barPositions is empty");
								continue;
							}
							Dictionary<int, XYZ> dictionary = new Dictionary<int, XYZ>();
							HashSet<int> hashSet = new HashSet<int>();
							HashSet<int> hashSet2 = new HashSet<int>();
							bool flag = false;
							double num8 = 0.0;
							double num9 = 0.0;
							double num10 = 0.0;
							double num11 = 0.0;
							double num12 = 0.0;
							double num13 = 0.0;
							List<(double, string)> list2 = new List<(double, string)>();
							double num14 = num3;
							double num15 = 0.0;
							foreach (KbUgmcZWeyZBMFrlBBLd item in list)
							{
								double num16 = nw8UUR7fOwM(item.Diameter);
								if (num16 > num15)
								{
									num15 = num16;
								}
							}
							WallMainRebarConfig wallMainRebarConfig2 = ((WallDetailModel)eofUU4aWKdg).MainRebarList.FirstOrDefault((WallMainRebarConfig r) => r.StoryIndex == MqZZW8m12QA.Index + 1);
							if (wallMainRebarConfig2 != null)
							{
								foreach (KbUgmcZWeyZBMFrlBBLd item2 in Hj7UUbWXIjR(wallMainRebarConfig2, cover, sectionH))
								{
									double num17 = nw8UUR7fOwM(item2.Diameter);
									if (num17 > num15)
									{
										num15 = num17;
									}
								}
							}
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder10 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(58, 1, stringBuilder2);
							handler.AppendLiteral("  MAX DIAMETER in section: ");
							handler.AppendFormatted(num15);
							handler.AppendLiteral("mm (for lap length calculation)");
							stringBuilder10.AppendLine(ref handler);
							WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == MqZZW8m12QA.Index + 1);
							WallMainRebarConfig wallMainRebarConfig3 = ((WallDetailModel)eofUU4aWKdg).MainRebarList.FirstOrDefault((WallMainRebarConfig r) => r.StoryIndex == MqZZW8m12QA.Index + 1);
							bool hasTopAnchor = NvtZWfKwR0g.HasTopAnchor;
							if (wallStory2 != null && !hasTopAnchor && wallStory2.WallElement != null)
							{
								if (wallStory2.BasePoint != null)
								{
									num14 = wallStory2.BasePoint.Z;
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder11 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(64, 2, stringBuilder2);
									handler.AppendLiteral("  SPLICE: Using beam top level = nextStory.BasePoint.Z = ");
									handler.AppendFormatted(num14, "F4");
									handler.AppendLiteral("ft (");
									handler.AppendFormatted(num14 * 304.8, "F0");
									handler.AppendLiteral("mm)");
									stringBuilder11.AppendLine(ref handler);
								}
								double num18 = MqZZW8m12QA.SectionB / 2.0;
								double num19 = wallStory2.SectionB / 2.0;
								Wall wall2 = MqZZW8m12QA.WallElement as Wall;
								Wall wall3 = wallStory2.WallElement as Wall;
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder12 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(36, 2, stringBuilder2);
								handler.AppendLiteral("  WALL ELEMENTS: curWall=");
								handler.AppendFormatted((wall2 != null) ? wall2.Id.ToString() : "NULL");
								handler.AppendLiteral(", nextWall=");
								handler.AppendFormatted((wall3 == null) ? "NULL" : wall3.Id.ToString());
								stringBuilder12.AppendLine(ref handler);
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder13 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(14, 3, stringBuilder2);
								handler.AppendLiteral("  perpDir=(");
								handler.AppendFormatted(orientation.X, "F3");
								handler.AppendLiteral(",");
								handler.AppendFormatted(orientation.Y, "F3");
								handler.AppendLiteral(",");
								handler.AppendFormatted(orientation.Z, "F3");
								handler.AppendLiteral(")");
								stringBuilder13.AppendLine(ref handler);
								double num20 = 0.0;
								double num21 = 0.0;
								double num22 = MqZZW8m12QA.SectionH / 2.0;
								double num23 = wallStory2.SectionH / 2.0;
								if (wall2 != null && wall3 != null && wall2 != null && wall3 != null)
								{
									LocationCurve locationCurve2 = wall2.Location as LocationCurve;
									LocationCurve locationCurve3 = wall3.Location as LocationCurve;
									if (locationCurve2 != null && locationCurve3 != null)
									{
										XYZ endPoint2 = locationCurve2.Curve.GetEndPoint(0);
										XYZ endPoint3 = locationCurve2.Curve.GetEndPoint(1);
										XYZ endPoint4 = locationCurve3.Curve.GetEndPoint(0);
										XYZ endPoint5 = locationCurve3.Curve.GetEndPoint(1);
										XYZ xYZ2 = (endPoint2 + endPoint3) / 2.0;
										XYZ xYZ3 = (endPoint4 + endPoint5) / 2.0;
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder14 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(25, 4, stringBuilder2);
										handler.AppendLiteral("  curMid=(");
										handler.AppendFormatted(xYZ2.X, "F4");
										handler.AppendLiteral(",");
										handler.AppendFormatted(xYZ2.Y, "F4");
										handler.AppendLiteral("), nextMid=(");
										handler.AppendFormatted(xYZ3.X, "F4");
										handler.AppendLiteral(",");
										handler.AppendFormatted(xYZ3.Y, "F4");
										handler.AppendLiteral(")");
										stringBuilder14.AppendLine(ref handler);
										double num24 = (xYZ3.X - xYZ2.X) * 304.8;
										double num25 = (xYZ3.Y - xYZ2.Y) * 304.8;
										num20 = num24 * orientation.X + num25 * orientation.Y;
										num21 = num24 * xYZ.X + num25 * xYZ.Y;
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder15 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(58, 4, stringBuilder2);
										handler.AppendLiteral("  worldDiff=(");
										handler.AppendFormatted(num24, "F1");
										handler.AppendLiteral(",");
										handler.AppendFormatted(num25, "F1");
										handler.AppendLiteral(")mm, originDiffPerp=");
										handler.AppendFormatted(num20, "F1");
										handler.AppendLiteral("mm, originDiffWallDir=");
										handler.AppendFormatted(num21, "F1");
										handler.AppendLiteral("mm");
										stringBuilder15.AppendLine(ref handler);
									}
								}
								double num26 = 0.0;
								double num27 = 0.0;
								double num28 = 0.0;
								double num29 = 0.0;
								BoundingBoxXYZ boundingBoxXYZ = ((Element)wall2)?.get_BoundingBox((View)null);
								BoundingBoxXYZ boundingBoxXYZ2 = ((Element)wall3)?.get_BoundingBox((View)null);
								if (boundingBoxXYZ == null || boundingBoxXYZ2 == null)
								{
									num26 = num18 - (num19 + num20);
									num27 = num19 - num18 - num20;
									num28 = num22 - (num23 - num21);
									num29 = num22 - (num23 + num21);
								}
								else
								{
									double num30 = (boundingBoxXYZ.Max.X * orientation.X + boundingBoxXYZ.Max.Y * orientation.Y) * 304.8;
									double num31 = (boundingBoxXYZ.Min.X * orientation.X + boundingBoxXYZ.Min.Y * orientation.Y) * 304.8;
									double num32 = (boundingBoxXYZ2.Max.X * orientation.X + boundingBoxXYZ2.Max.Y * orientation.Y) * 304.8;
									double num33 = (boundingBoxXYZ2.Min.X * orientation.X + boundingBoxXYZ2.Min.Y * orientation.Y) * 304.8;
									if (num30 < num31)
									{
										double num34 = num31;
										num31 = num30;
										num30 = num34;
										double num35 = num33;
										num33 = num32;
										num32 = num35;
									}
									num26 = num30 - num32;
									num27 = num33 - num31;
									double num36 = (boundingBoxXYZ.Min.X * xYZ.X + boundingBoxXYZ.Min.Y * xYZ.Y) * 304.8;
									double num37 = (boundingBoxXYZ.Max.X * xYZ.X + boundingBoxXYZ.Max.Y * xYZ.Y) * 304.8;
									double num38 = (boundingBoxXYZ2.Min.X * xYZ.X + boundingBoxXYZ2.Min.Y * xYZ.Y) * 304.8;
									double num39 = (boundingBoxXYZ2.Max.X * xYZ.X + boundingBoxXYZ2.Max.Y * xYZ.Y) * 304.8;
									if (!(num36 <= num37))
									{
										double num40 = num37;
										num37 = num36;
										num36 = num40;
										double num41 = num39;
										num39 = num38;
										num38 = num41;
									}
									num28 = num38 - num36;
									num29 = num37 - num39;
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder16 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(40, 4, stringBuilder2);
									handler.AppendLiteral("  BB EDGES (mm): curF=");
									handler.AppendFormatted(num30, "F1");
									handler.AppendLiteral(" curB=");
									handler.AppendFormatted(num31, "F1");
									handler.AppendLiteral(" curL=");
									handler.AppendFormatted(num36, "F1");
									handler.AppendLiteral(" curR=");
									handler.AppendFormatted(num37, "F1");
									stringBuilder16.AppendLine(ref handler);
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder17 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(44, 4, stringBuilder2);
									handler.AppendLiteral("  BB EDGES (mm): nextF=");
									handler.AppendFormatted(num32, "F1");
									handler.AppendLiteral(" nextB=");
									handler.AppendFormatted(num33, "F1");
									handler.AppendLiteral(" nextL=");
									handler.AppendFormatted(num38, "F1");
									handler.AppendLiteral(" nextR=");
									handler.AppendFormatted(num39, "F1");
									stringBuilder17.AppendLine(ref handler);
								}
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder18 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(66, 5, stringBuilder2);
								handler.AppendLiteral("  4-EDGE CHECK: Front=");
								handler.AppendFormatted(num26, "F1");
								handler.AppendLiteral("mm, Back=");
								handler.AppendFormatted(num27, "F1");
								handler.AppendLiteral("mm, Left=");
								handler.AppendFormatted(num28, "F1");
								handler.AppendLiteral("mm, Right=");
								handler.AppendFormatted(num29, "F1");
								handler.AppendLiteral("mm, threshold=");
								handler.AppendFormatted(((WallDetailModel)eofUU4aWKdg).SectionOffsetThreshold);
								handler.AppendLiteral("mm");
								stringBuilder18.AppendLine(ref handler);
								if (!(num26 <= 1.0) || num27 > 1.0 || num28 > 1.0 || !(num29 <= 1.0))
								{
									num8 = Math.Abs(num26);
									num9 = Math.Abs(num27);
									num10 = Math.Abs(num28);
									num11 = Math.Abs(num29);
									num12 = num23;
									num13 = num21;
									if (num26 <= 1.0 && !(num27 > 1.0) && !(num28 > 1.0) && !(num29 > 1.0))
									{
										stringBuilder.AppendLine("  STORY OFFSET: None (<= 1mm)");
									}
									else
									{
										double num42 = Math.Max(Math.Max(Math.Abs(num26), Math.Abs(num27)), Math.Max(Math.Abs(num28), Math.Abs(num29)));
										num42.UkxndTOb2wG();
										flag = !(num26 <= ((WallDetailModel)eofUU4aWKdg).SectionOffsetThreshold) || num27 > ((WallDetailModel)eofUU4aWKdg).SectionOffsetThreshold || num28 > ((WallDetailModel)eofUU4aWKdg).SectionOffsetThreshold || num29 > ((WallDetailModel)eofUU4aWKdg).SectionOffsetThreshold;
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder19 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(39, 2, stringBuilder2);
										handler.AppendLiteral("  STORY OFFSET: maxOffset=");
										handler.AppendFormatted(num42);
										handler.AppendLiteral("mm, needsCut=");
										handler.AppendFormatted(flag);
										stringBuilder19.AppendLine(ref handler);
									}
									if (wallMainRebarConfig3 != null)
									{
										List<KbUgmcZWeyZBMFrlBBLd> list3 = Hj7UUbWXIjR(wallMainRebarConfig3, cover, wallStory2.SectionH);
										List<XYZ> list4 = new List<XYZ>();
										if ((wallStory2.WallElement as Wall)?.Location is LocationCurve locationCurve4)
										{
											XYZ endPoint6 = locationCurve4.Curve.GetEndPoint(0);
											XYZ xYZ4 = (locationCurve4.Curve.GetEndPoint(1) - endPoint6).Normalize();
											foreach (KbUgmcZWeyZBMFrlBBLd item3 in list3)
											{
												double num43 = item3.PositionMm.UkxndTOb2wG();
												XYZ xYZ5 = endPoint6 + xYZ4 * num43;
												list4.Add(new XYZ(xYZ5.X, xYZ5.Y, 0.0));
											}
											stringBuilder2 = stringBuilder;
											StringBuilder stringBuilder20 = stringBuilder2;
											handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
											handler.AppendLiteral("  Upper bars: ");
											handler.AppendFormatted(list4.Count);
											handler.AppendLiteral(" positions calculated");
											stringBuilder20.AppendLine(ref handler);
											LocationCurve obj = (MqZZW8m12QA.WallElement as Wall)?.Location as LocationCurve;
											XYZ endPoint7 = obj.Curve.GetEndPoint(0);
											XYZ xYZ6 = (obj.Curve.GetEndPoint(1) - endPoint7).Normalize();
											List<XYZ> list5 = new List<XYZ>();
											foreach (KbUgmcZWeyZBMFrlBBLd item4 in list)
											{
												double num44 = item4.PositionMm.UkxndTOb2wG();
												XYZ xYZ7 = endPoint7 + xYZ6 * num44;
												list5.Add(new XYZ(xYZ7.X, xYZ7.Y, 0.0));
											}
											HashSet<int> hashSet3 = new HashSet<int>();
											HashSet<int> hashSet4 = new HashSet<int>();
											Dictionary<int, double> dictionary2 = new Dictionary<int, double>();
											if (!(Model.StraightBarOffsetThreshold.UkxndTOb2wG() > 0.0))
											{
												150.0.UkxndTOb2wG();
											}
											for (int num45 = 0; num45 < list4.Count; num45++)
											{
												XYZ xYZ8 = list4[num45];
												int num46 = -1;
												double num47 = double.MaxValue;
												for (int num48 = 0; num48 < list5.Count; num48++)
												{
													if (!hashSet3.Contains(num48))
													{
														double num49 = list5[num48].DistanceTo(xYZ8);
														if (!(num49 >= num47))
														{
															num47 = num49;
															num46 = num48;
														}
													}
												}
												double num50 = sectionH.UkxndTOb2wG() * 0.5;
												double num51 = ((WallDetailModel)eofUU4aWKdg).SectionOffsetThreshold.UkxndTOb2wG();
												if (num51 <= 0.0)
												{
													num51 = 200.0.UkxndTOb2wG();
												}
												if (num46 >= 0 && num47 < num50 && num47 <= num51)
												{
													hashSet3.Add(num46);
													hashSet4.Add(num45);
													dictionary2[num45] = num47;
													XYZ value2 = xYZ8 - list5[num46];
													dictionary[num46] = value2;
													stringBuilder2 = stringBuilder;
													StringBuilder stringBuilder21 = stringBuilder2;
													handler = new StringBuilder.AppendInterpolatedStringHandler(49, 4, stringBuilder2);
													handler.AppendLiteral("    Bar ");
													handler.AppendFormatted(num46 + 1);
													handler.AppendLiteral(" MATCHED: lowerX=");
													handler.AppendFormatted(list[num46].PositionMm, "F0");
													handler.AppendLiteral("mm -> upperX=");
													handler.AppendFormatted(list3[num45].PositionMm, "F0");
													handler.AppendLiteral("mm, dist=");
													handler.AppendFormatted(num47 * 304.8, "F0");
													handler.AppendLiteral("mm");
													stringBuilder21.AppendLine(ref handler);
												}
											}
											for (int num52 = 0; num52 < list.Count; num52++)
											{
												if (!dictionary.ContainsKey(num52))
												{
													hashSet.Add(num52);
													stringBuilder2 = stringBuilder;
													StringBuilder stringBuilder22 = stringBuilder2;
													handler = new StringBuilder.AppendInterpolatedStringHandler(49, 2, stringBuilder2);
													handler.AppendLiteral("    Bar ");
													handler.AppendFormatted(num52 + 1);
													handler.AppendLiteral(" UNMATCHED: lowerX=");
													handler.AppendFormatted(list[num52].PositionMm, "F0");
													handler.AppendLiteral("mm, no close upper bar");
													stringBuilder22.AppendLine(ref handler);
												}
											}
											double num53 = 2.0 * num15;
											for (int num54 = 0; num54 < list3.Count; num54++)
											{
												if (hashSet4.Contains(num54))
												{
													continue;
												}
												double positionMm = list3[num54].PositionMm;
												bool flag2 = false;
												double num55 = double.MaxValue;
												for (int num56 = 0; num56 < list.Count; num56++)
												{
													double positionMm2 = list[num56].PositionMm;
													double num57 = Math.Abs(positionMm - positionMm2);
													if (!(num57 >= num55))
													{
														num55 = num57;
													}
													if (!(num57 > num53))
													{
														XYZ xYZ9 = list4[num54];
														XYZ source = list5[num56];
														double num58 = xYZ9.DistanceTo(source);
														double num59 = ((WallDetailModel)eofUU4aWKdg).SectionOffsetThreshold.UkxndTOb2wG();
														if (!(num59 > 0.0))
														{
															num59 = 200.0.UkxndTOb2wG();
														}
														if (num58 <= num59)
														{
															flag2 = true;
															break;
														}
													}
												}
												if (!flag2)
												{
													list2.Add((list3[num54].PositionMm, list3[num54].Diameter));
													stringBuilder2 = stringBuilder;
													StringBuilder stringBuilder23 = stringBuilder2;
													handler = new StringBuilder.AppendInterpolatedStringHandler(58, 4, stringBuilder2);
													handler.AppendLiteral("    Upper Bar ");
													handler.AppendFormatted(num54 + 1);
													handler.AppendLiteral(" NEEDS SPLICE: pos=");
													handler.AppendFormatted(positionMm, "F0");
													handler.AppendLiteral("mm, closest lower=");
													handler.AppendFormatted(num55, "F0");
													handler.AppendLiteral("mm > ");
													handler.AppendFormatted(num53, "F0");
													handler.AppendLiteral("mm");
													stringBuilder23.AppendLine(ref handler);
												}
											}
										}
										else
										{
											for (int num60 = 0; num60 < list.Count; num60++)
											{
												hashSet.Add(num60);
											}
										}
									}
									else
									{
										for (int num61 = 0; num61 < list.Count; num61++)
										{
											hashSet.Add(num61);
										}
									}
								}
								else
								{
									stringBuilder.AppendLine("  NO SECTION OFFSET: Checking for splice bars...");
									for (int num62 = 0; num62 < list.Count; num62++)
									{
										hashSet2.Add(num62);
									}
									if (wallMainRebarConfig3 != null)
									{
										List<KbUgmcZWeyZBMFrlBBLd> list6 = Hj7UUbWXIjR(wallMainRebarConfig3, cover, wallStory2.SectionH);
										if ((wallStory2.WallElement as Wall)?.Location is LocationCurve locationCurve5)
										{
											XYZ endPoint8 = locationCurve5.Curve.GetEndPoint(0);
											(locationCurve5.Curve.GetEndPoint(1) - endPoint8).Normalize();
											((MqZZW8m12QA.WallElement as Wall)?.Location as LocationCurve).Curve.GetEndPoint(0);
											double num63 = 2.0 * num15;
											for (int num64 = 0; num64 < list6.Count; num64++)
											{
												double positionMm3 = list6[num64].PositionMm;
												bool flag3 = false;
												double num65 = double.MaxValue;
												for (int num66 = 0; num66 < list.Count; num66++)
												{
													double positionMm4 = list[num66].PositionMm;
													double num67 = Math.Abs(positionMm3 - positionMm4);
													if (!(num67 >= num65))
													{
														num65 = num67;
													}
													if (!(num67 > num63))
													{
														flag3 = true;
														break;
													}
												}
												if (!flag3)
												{
													list2.Add((list6[num64].PositionMm, list6[num64].Diameter));
													stringBuilder2 = stringBuilder;
													StringBuilder stringBuilder24 = stringBuilder2;
													handler = new StringBuilder.AppendInterpolatedStringHandler(70, 4, stringBuilder2);
													handler.AppendLiteral("    Upper Bar ");
													handler.AppendFormatted(num64 + 1);
													handler.AppendLiteral(" NEEDS SPLICE (NO OFFSET): pos=");
													handler.AppendFormatted(positionMm3, "F0");
													handler.AppendLiteral("mm, closest lower=");
													handler.AppendFormatted(num65, "F0");
													handler.AppendLiteral("mm > ");
													handler.AppendFormatted(num63, "F0");
													handler.AppendLiteral("mm");
													stringBuilder24.AppendLine(ref handler);
												}
											}
											stringBuilder2 = stringBuilder;
											StringBuilder stringBuilder25 = stringBuilder2;
											handler = new StringBuilder.AppendInterpolatedStringHandler(49, 1, stringBuilder2);
											handler.AppendLiteral("  NO OFFSET SPLICE CHECK: ");
											handler.AppendFormatted(list2.Count);
											handler.AppendLiteral(" upper bars need splice");
											stringBuilder25.AppendLine(ref handler);
										}
									}
								}
							}
							else
							{
								for (int num68 = 0; num68 < list.Count; num68++)
								{
									hashSet2.Add(num68);
								}
							}
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder26 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(50, 3, stringBuilder2);
							handler.AppendLiteral("  Bar classification: ");
							handler.AppendFormatted(dictionary.Count);
							handler.AppendLiteral(" matched, ");
							handler.AppendFormatted(hashSet.Count);
							handler.AppendLiteral(" unmatched, ");
							handler.AppendFormatted(hashSet2.Count);
							handler.AppendLiteral(" flush");
							stringBuilder26.AppendLine(ref handler);
							double num69 = 10.0;
							WallStirrupConfig wallStirrupConfig2 = ((WallDetailModel)eofUU4aWKdg).StirrupList.FirstOrDefault((WallStirrupConfig s) => s.StoryIndex == MqZZW8m12QA.Index);
							if (wallStirrupConfig2 != null)
							{
								double num70 = nw8UUR7fOwM(wallStirrupConfig2.OuterDiameter);
								if (!(num70 <= 0.0))
								{
									num69 = num70;
								}
							}
							double num71 = nw8UUR7fOwM(NvtZWfKwR0g.PrimaryDiameter);
							double num72 = cover + num69 + num71 / 2.0;
							double num73 = num72.UkxndTOb2wG();
							double num74 = (sectionB / 2.0).UkxndTOb2wG() - num73;
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder27 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(48, 5, stringBuilder2);
							handler.AppendLiteral("  inset=");
							handler.AppendFormatted(num72);
							handler.AppendLiteral("mm (cover=");
							handler.AppendFormatted(cover);
							handler.AppendLiteral("+stirrup=");
							handler.AppendFormatted(num69);
							handler.AppendLiteral("+barR=");
							handler.AppendFormatted(num71 / 2.0);
							handler.AppendLiteral("), barOffset=");
							handler.AppendFormatted(num74, "F4");
							handler.AppendLiteral("ft");
							stringBuilder27.AppendLine(ref handler);
							double[] array = new double[2] { 1.0, -1.0 };
							foreach (double num76 in array)
							{
								double num77 = num76 * num74;
								int count = list.Count;
								int num78 = 0;
								foreach (KbUgmcZWeyZBMFrlBBLd item5 in list)
								{
									num78++;
									int num79 = num78;
									int num80 = 0;
									int num81 = num79 - 1;
									string text = "Thepchunhip";
									if (NvtZWfKwR0g.DistributionType == WallRebarDistributionType.Uniform)
									{
										num80 = count * 2;
										text = "Thepchunhip";
									}
									else
									{
										int endZoneQuantityX = NvtZWfKwR0g.EndZoneQuantityX;
										int centerQuantityX = NvtZWfKwR0g.CenterQuantityX;
										if (num81 >= endZoneQuantityX)
										{
											if (num81 >= endZoneQuantityX + centerQuantityX)
											{
												num80 = endZoneQuantityX * 2;
												text = "Thepchubien";
											}
											else
											{
												num80 = centerQuantityX * 2;
												text = "Thepchunhip";
											}
										}
										else
										{
											num80 = endZoneQuantityX * 2;
											text = "Thepchubien";
										}
									}
									double num82 = item5.PositionMm.UkxndTOb2wG();
									string diameter = item5.Diameter;
									nw8UUR7fOwM(diameter);
									RebarBarType rebarBarType = vvWUU0MLMTn(diameter);
									if (rebarBarType == null)
									{
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder28 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(27, 2, stringBuilder2);
										handler.AppendLiteral("  Bar ");
										handler.AppendFormatted(num79);
										handler.AppendLiteral(": barType NULL for '");
										handler.AppendFormatted(diameter);
										handler.AppendLiteral("'");
										stringBuilder28.AppendLine(ref handler);
										num2++;
										continue;
									}
									XYZ xYZ10 = basePoint + xYZ * num82 + orientation * num77;
									bool flag4 = NvtZWfKwR0g.IsDowel && NvtZWfKwR0g.StoryIndex == 0;
									double num83 = ((WallDetailModel)eofUU4aWKdg).FoundationHeight.UkxndTOb2wG();
									double num84 = ((WallDetailModel)eofUU4aWKdg).DowelHorizontalBend.UkxndTOb2wG();
									if (rebarBarType != null)
									{
										num84 -= rebarBarType.BarNominalDiameter / 2.0;
										if (num84 < 0.001)
										{
											num84 = 0.001;
										}
									}
									double num85 = Math.Max(nw8UUR7fOwM(NvtZWfKwR0g.PrimaryDiameter), nw8UUR7fOwM(NvtZWfKwR0g.SecondaryDiameter));
									double num86 = (((WallDetailModel)eofUU4aWKdg).LapLengthMultiplier * num85).UkxndTOb2wG();
									double num87 = ((WallDetailModel)eofUU4aWKdg).TopAnchorLength.UkxndTOb2wG();
									double double_ = ((!((WallDetailModel)eofUU4aWKdg).UseSpliceGapAuto) ? ((WallDetailModel)eofUU4aWKdg).SpliceGap : (10.0 * num85));
									double num88 = ((((WallDetailModel)eofUU4aWKdg).EnableSoleSplicing && num81 % 2 != 0) ? (num86 + double_.UkxndTOb2wG()) : 0.0);
									double num89 = z;
									if (MqZZW8m12QA.Index > 0)
									{
										num89 += num88;
									}
									double z2 = num3;
									bool hasTopAnchor2 = NvtZWfKwR0g.HasTopAnchor;
									if (flag4)
									{
										num89 = z - num83;
									}
									double num90 = z + MqZZW8m12QA.Height.UkxndTOb2wG();
									if (!hasTopAnchor2)
									{
										z2 = num90 + num86 + num88;
									}
									int num91 = num79 - 1;
									bool flag5 = dictionary.ContainsKey(num91);
									bool flag6 = hashSet.Contains(num91);
									hashSet2.Contains(num91);
									double positionMm5 = item5.PositionMm;
									double num92 = sectionH - item5.PositionMm;
									double num93 = sectionH / 2.0;
									double num94 = positionMm5 - num93;
									double num95 = 0.0;
									double num96 = ((num76 <= 0.0) ? num9 : num8);
									if (!(num96 <= num95))
									{
										num95 = num96;
									}
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder29 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(42, 6, stringBuilder2);
									handler.AppendLiteral("    Bar#");
									handler.AppendFormatted(num79);
									handler.AppendLiteral(" Layer");
									handler.AppendFormatted((num76 <= 0.0) ? "Back" : "Front");
									handler.AppendLiteral(": posL=");
									handler.AppendFormatted(positionMm5, "F0");
									handler.AppendLiteral("mm, posR=");
									handler.AppendFormatted(num92, "F0");
									handler.AppendLiteral("mm, dL=");
									handler.AppendFormatted(num10, "F0");
									handler.AppendLiteral(", dR=");
									handler.AppendFormatted(num11, "F0");
									stringBuilder29.AppendLine(ref handler);
									if (!(num10 <= 1.0) && positionMm5 <= num10 + 5.0)
									{
										if (!(num10 <= num95))
										{
											num95 = num10;
										}
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder30 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder2);
										handler.AppendLiteral("      -> LEFT EDGE HIT: ");
										handler.AppendFormatted(positionMm5, "F0");
										handler.AppendLiteral(" <= ");
										handler.AppendFormatted(num10, "F0");
										handler.AppendLiteral("+5");
										stringBuilder30.AppendLine(ref handler);
									}
									if (!(num11 <= 1.0) && num92 <= num11 + 5.0)
									{
										if (num11 > num95)
										{
											num95 = num11;
										}
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder31 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(31, 2, stringBuilder2);
										handler.AppendLiteral("      -> RIGHT EDGE HIT: ");
										handler.AppendFormatted(num92, "F0");
										handler.AppendLiteral(" <= ");
										handler.AppendFormatted(num11, "F0");
										handler.AppendLiteral("+5");
										stringBuilder31.AppendLine(ref handler);
									}
									double num97 = num95;
									bool flag8;
									bool flag7 = (flag8 = (flag5 | flag6) && num97 > 1.0) && num97 > ((WallDetailModel)eofUU4aWKdg).SectionOffsetThreshold;
									if (flag8)
									{
										string text2 = $"perp={num96:F1}";
										if (!(num12 <= 0.0))
										{
											double num98 = 0.0 - num12 + num13;
											double num99 = num12 + num13;
											if (num94 < num98 && num10 > 1.0)
											{
												text2 += $", LEFT={num10:F1}";
											}
											if (num94 > num99 && num11 > 1.0)
											{
												text2 += $", RIGHT={num11:F1}";
											}
										}
										string value3 = (flag5 ? "MATCHED" : "UNMATCHED");
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder32 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(27, 5, stringBuilder2);
										handler.AppendLiteral("    Bar#");
										handler.AppendFormatted(num79);
										handler.AppendLiteral(" ");
										handler.AppendFormatted(value3);
										handler.AppendLiteral(" (");
										handler.AppendFormatted(text2);
										handler.AppendLiteral(") → offset=");
										handler.AppendFormatted(num97, "F1");
										handler.AppendLiteral("mm → ");
										handler.AppendFormatted((!flag7) ? "BEND" : "CUT");
										stringBuilder32.AppendLine(ref handler);
									}
									double num100 = num97.UkxndTOb2wG();
									XYZ xYZ11 = ((!(num76 <= 0.0)) ? orientation : (-orientation));
									List<Curve> list7 = new List<Curve>();
									XYZ xYZ12 = new XYZ(xYZ10.X, xYZ10.Y, num89);
									XYZ xYZ13 = new XYZ(xYZ10.X, xYZ10.Y, z2);
									if (!flag4 || num84 <= 0.0)
									{
										if (!hasTopAnchor2 || !(num87 > 0.0))
										{
											bool flag9 = false;
											double num101 = 0.0;
											if (flag5 && dictionary.ContainsKey(num91))
											{
												XYZ xYZ14 = dictionary[num91];
												double num102 = num76 * (MqZZW8m12QA.SectionB / 2.0 - num72);
												double double_2 = num76 * (wallStory2.SectionB / 2.0 - num72) - num102;
												XYZ xYZ15 = orientation * double_2.UkxndTOb2wG();
												num101 = (xYZ14 + xYZ15).GetLength() * 304.8;
												if (num101 > 2.0)
												{
													flag9 = true;
												}
											}
											bool flag10 = flag8 & flag7;
											bool flag11 = num101 < 95.0;
											bool flag12 = flag9 && !flag11;
											if (!flag6)
											{
												if (!(flag10 | flag12))
												{
													if ((flag8 && !flag7) | flag9)
													{
														XYZ xYZ16 = new XYZ(0.0, 0.0, 0.0);
														double num103 = 0.0;
														if (!flag5 || !dictionary.ContainsKey(num91))
														{
															num103 = num100;
															xYZ16 = -xYZ11 * num103;
														}
														else
														{
															XYZ xYZ17 = dictionary[num91];
															double num104 = num76 * (MqZZW8m12QA.SectionB / 2.0 - num72);
															double num105 = num76 * (wallStory2.SectionB / 2.0 - num72) - num104;
															double num106 = num105.UkxndTOb2wG();
															XYZ xYZ18 = orientation * num106;
															xYZ16 = xYZ17 + xYZ18;
															num103 = xYZ16.GetLength();
															stringBuilder2 = stringBuilder;
															StringBuilder stringBuilder33 = stringBuilder2;
															handler = new StringBuilder.AppendInterpolatedStringHandler(65, 4, stringBuilder2);
															handler.AppendLiteral("    MATCHED OFFSET: centerShift=(");
															handler.AppendFormatted(xYZ17.X, "F3");
															handler.AppendLiteral(",");
															handler.AppendFormatted(xYZ17.Y, "F3");
															handler.AppendLiteral("), thickShift=");
															handler.AppendFormatted(num105, "F1");
															handler.AppendLiteral("mm -> TotalMag=");
															handler.AppendFormatted(num103 * 304.8, "F1");
															handler.AppendLiteral("mm");
															stringBuilder33.AppendLine(ref handler);
														}
														if (num103 >= 0.006)
														{
															if (!(num90 - num3 >= 0.1))
															{
																500.0.UkxndTOb2wG();
															}
															double z3 = ((num4 >= num3) ? (num3 - 500.0.UkxndTOb2wG()) : num4);
															XYZ xYZ19 = new XYZ(xYZ10.X, xYZ10.Y, z3);
															XYZ xYZ20 = new XYZ(xYZ10.X + xYZ16.X, xYZ10.Y + xYZ16.Y, num90);
															XYZ endpoint = new XYZ(xYZ10.X + xYZ16.X, xYZ10.Y + xYZ16.Y, num90 + num86);
															list7.Add(Line.CreateBound(xYZ12, xYZ19));
															list7.Add(Line.CreateBound(xYZ19, xYZ20));
															list7.Add(Line.CreateBound(xYZ20, endpoint));
															stringBuilder2 = stringBuilder;
															StringBuilder stringBuilder34 = stringBuilder2;
															handler = new StringBuilder.AppendInterpolatedStringHandler(60, 1, stringBuilder2);
															handler.AppendLiteral("    BEND Bar: diagonal transition with VectorOffset (mag=");
															handler.AppendFormatted(num103 * 304.8, "F1");
															handler.AppendLiteral("mm)");
															stringBuilder34.AppendLine(ref handler);
														}
														else
														{
															list7.Add(Line.CreateBound(xYZ12, xYZ13));
															stringBuilder2 = stringBuilder;
															StringBuilder stringBuilder35 = stringBuilder2;
															handler = new StringBuilder.AppendInterpolatedStringHandler(50, 1, stringBuilder2);
															handler.AppendLiteral("    SKIP BEND (offset negligible ");
															handler.AppendFormatted(num103 * 304.8, "F1");
															handler.AppendLiteral("mm): straight bar");
															stringBuilder35.AppendLine(ref handler);
														}
													}
													else
													{
														list7.Add(Line.CreateBound(xYZ12, xYZ13));
													}
												}
												else
												{
													double num107 = ((WallDetailModel)eofUU4aWKdg).TopAnchorHorizontal.UkxndTOb2wG();
													if (rebarBarType != null)
													{
														num107 -= rebarBarType.BarNominalDiameter / 2.0;
														if (num107 < 0.001)
														{
															num107 = 0.001;
														}
													}
													XYZ xYZ21 = new XYZ(xYZ10.X, xYZ10.Y, num90 - num6);
													XYZ endpoint2 = xYZ21 - xYZ11 * num107;
													list7.Add(Line.CreateBound(xYZ12, xYZ21));
													list7.Add(Line.CreateBound(xYZ21, endpoint2));
													if (!flag10)
													{
														stringBuilder2 = stringBuilder;
														StringBuilder stringBuilder36 = stringBuilder2;
														handler = new StringBuilder.AppendInterpolatedStringHandler(40, 1, stringBuilder2);
														handler.AppendLiteral("    CUT Bar: Vector Offset >= 100mm (");
														handler.AppendFormatted(num101, "F1");
														handler.AppendLiteral("mm)");
														stringBuilder36.AppendLine(ref handler);
													}
													else
													{
														stringBuilder2 = stringBuilder;
														StringBuilder stringBuilder37 = stringBuilder2;
														handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
														handler.AppendLiteral("    CUT Bar: Edge Offset > 51mm (");
														handler.AppendFormatted(num97, "F1");
														handler.AppendLiteral("mm)");
														stringBuilder37.AppendLine(ref handler);
													}
												}
											}
											else
											{
												double num108 = ((WallDetailModel)eofUU4aWKdg).TopAnchorHorizontal.UkxndTOb2wG();
												if (rebarBarType != null)
												{
													num108 -= rebarBarType.BarNominalDiameter / 2.0;
													if (num108 < 0.001)
													{
														num108 = 0.001;
													}
												}
												XYZ xYZ22 = new XYZ(xYZ10.X, xYZ10.Y, num90 - num6);
												XYZ endpoint3 = xYZ22 - xYZ11 * num108;
												list7.Add(Line.CreateBound(xYZ12, xYZ22));
												list7.Add(Line.CreateBound(xYZ22, endpoint3));
												stringBuilder2 = stringBuilder;
												StringBuilder stringBuilder38 = stringBuilder2;
												handler = new StringBuilder.AppendInterpolatedStringHandler(49, 2, stringBuilder2);
												handler.AppendLiteral("    UNMATCHED Bar: CUT at Z=");
												handler.AppendFormatted(xYZ22.Z, "F4");
												handler.AppendLiteral("ft, bendLen=");
												handler.AppendFormatted(((WallDetailModel)eofUU4aWKdg).TopAnchorHorizontal);
												handler.AppendLiteral("mm inward");
												stringBuilder38.AppendLine(ref handler);
											}
										}
										else
										{
											double num109 = ((WallDetailModel)eofUU4aWKdg).TopAnchorHorizontal.UkxndTOb2wG();
											if (rebarBarType != null)
											{
												num109 -= rebarBarType.BarNominalDiameter / 2.0;
												if (!(num109 >= 0.001))
												{
													num109 = 0.001;
												}
											}
											XYZ xYZ23 = new XYZ(xYZ10.X, xYZ10.Y, num3 - num6);
											XYZ endpoint4 = xYZ23 - xYZ11 * num109;
											list7.Add(Line.CreateBound(xYZ12, xYZ23));
											list7.Add(Line.CreateBound(xYZ23, endpoint4));
											stringBuilder2 = stringBuilder;
											StringBuilder stringBuilder39 = stringBuilder2;
											handler = new StringBuilder.AppendInterpolatedStringHandler(62, 3, stringBuilder2);
											handler.AppendLiteral("    TOP ANCHOR Bar: extends to Z=");
											handler.AppendFormatted(xYZ23.Z, "F4");
											handler.AppendLiteral("ft (topZ+");
											handler.AppendFormatted(((WallDetailModel)eofUU4aWKdg).TopAnchorLength);
											handler.AppendLiteral("-cover), horizLen=");
											handler.AppendFormatted(((WallDetailModel)eofUU4aWKdg).TopAnchorHorizontal);
											handler.AppendLiteral("mm");
											stringBuilder39.AppendLine(ref handler);
										}
									}
									else
									{
										if (((WallDetailModel)eofUU4aWKdg).SplitDowelRebar)
										{
											stringBuilder.AppendLine("    SPLIT DOWEL Mode: Creating 2 separate bars");
											List<Curve> list8 = new List<Curve>();
											XYZ xYZ24 = new XYZ(xYZ10.X, xYZ10.Y, z - num83);
											XYZ xYZ25 = xYZ24 + xYZ11 * num84;
											XYZ xYZ26 = new XYZ(xYZ10.X, xYZ10.Y, z + num86 + num88);
											list8.Add(Line.CreateBound(xYZ25, xYZ24));
											list8.Add(Line.CreateBound(xYZ24, xYZ26));
											XYZ xYZ27 = (xYZ24 - xYZ25).Normalize();
											XYZ source2 = (xYZ26 - xYZ24).Normalize();
											XYZ xYZ28 = xYZ27.CrossProduct(source2);
											xYZ28 = (xYZ28.IsZeroLength() ? orientation : xYZ28.Normalize());
											try
											{
												Rebar rebar = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType, null, null, element, xYZ28, list8, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
												if (rebar != null)
												{
													num++;
													stringBuilder2 = stringBuilder;
													StringBuilder stringBuilder40 = stringBuilder2;
													handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
													handler.AppendLiteral("    BAR1 (Dowel): SUCCESS! Id=");
													handler.AppendFormatted(rebar.Id);
													stringBuilder40.AppendLine(ref handler);
													qbJUU85u40F(rebar, element, MqZZW8m12QA.LevelName, num80, text);
												}
											}
											catch (Exception ex)
											{
												stringBuilder2 = stringBuilder;
												StringBuilder stringBuilder41 = stringBuilder2;
												handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
												handler.AppendLiteral("    BAR1 (Dowel): ERROR - ");
												handler.AppendFormatted(ex.Message);
												stringBuilder41.AppendLine(ref handler);
												num2++;
											}
											List<Curve> list9 = new List<Curve>();
											XYZ endpoint5 = new XYZ(xYZ10.X, xYZ10.Y, z + num88);
											if (!hasTopAnchor2 || num87 <= 0.0)
											{
												XYZ endpoint6 = new XYZ(xYZ10.X, xYZ10.Y, z2);
												list9.Add(Line.CreateBound(endpoint5, endpoint6));
											}
											else
											{
												double num110 = ((WallDetailModel)eofUU4aWKdg).TopAnchorHorizontal.UkxndTOb2wG();
												if (rebarBarType != null)
												{
													num110 -= rebarBarType.BarNominalDiameter / 2.0;
													if (!(num110 >= 0.001))
													{
														num110 = 0.001;
													}
												}
												XYZ xYZ29 = new XYZ(xYZ10.X, xYZ10.Y, num3 - num6);
												XYZ endpoint7 = xYZ29 - xYZ11 * num110;
												list9.Add(Line.CreateBound(endpoint5, xYZ29));
												list9.Add(Line.CreateBound(xYZ29, endpoint7));
											}
											try
											{
												XYZ norm = orientation;
												if (list9.Count >= 2)
												{
													Line line = list9[0] as Line;
													Line line2 = list9[1] as Line;
													if (line != null && line2 != null)
													{
														XYZ xYZ30 = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
														XYZ source3 = (line2.GetEndPoint(1) - line2.GetEndPoint(0)).Normalize();
														XYZ xYZ31 = xYZ30.CrossProduct(source3);
														if (!xYZ31.IsZeroLength())
														{
															norm = xYZ31.Normalize();
														}
													}
												}
												Rebar rebar2 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType, null, null, element, norm, list9, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
												if (rebar2 != null)
												{
													num++;
													stringBuilder2 = stringBuilder;
													StringBuilder stringBuilder42 = stringBuilder2;
													handler = new StringBuilder.AppendInterpolatedStringHandler(44, 2, stringBuilder2);
													handler.AppendLiteral("    BAR2 (Main): SUCCESS! Id=");
													handler.AppendFormatted(rebar2.Id);
													handler.AppendLiteral(", hasTopAnchor=");
													handler.AppendFormatted(hasTopAnchor2);
													stringBuilder42.AppendLine(ref handler);
													qbJUU85u40F(rebar2, element, MqZZW8m12QA.LevelName, num80, text);
												}
											}
											catch (Exception ex2)
											{
												stringBuilder2 = stringBuilder;
												StringBuilder stringBuilder43 = stringBuilder2;
												handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
												handler.AppendLiteral("    BAR2 (Main): ERROR - ");
												handler.AppendFormatted(ex2.Message);
												stringBuilder43.AppendLine(ref handler);
												num2++;
											}
											continue;
										}
										XYZ xYZ32 = xYZ12 + xYZ11 * num84;
										if (flag7)
										{
											double num111 = ((WallDetailModel)eofUU4aWKdg).TopAnchorHorizontal.UkxndTOb2wG();
											if (rebarBarType != null)
											{
												num111 -= rebarBarType.BarNominalDiameter / 2.0;
												if (num111 < 0.001)
												{
													num111 = 0.001;
												}
											}
											XYZ xYZ33 = new XYZ(xYZ10.X, xYZ10.Y, num90 - num6);
											XYZ endpoint8 = xYZ33 - xYZ11 * num111;
											list7.Add(Line.CreateBound(xYZ32, xYZ12));
											list7.Add(Line.CreateBound(xYZ12, xYZ33));
											list7.Add(Line.CreateBound(xYZ33, endpoint8));
											stringBuilder.AppendLine("    DOWEL + CUT Bar: Foundation bend + CUT at floor (edge offset > 51mm)");
										}
										else if (!hasTopAnchor2 || !(num87 > 0.0))
										{
											list7.Add(Line.CreateBound(xYZ32, xYZ12));
											list7.Add(Line.CreateBound(xYZ12, xYZ13));
											stringBuilder2 = stringBuilder;
											StringBuilder stringBuilder44 = stringBuilder2;
											handler = new StringBuilder.AppendInterpolatedStringHandler(56, 5, stringBuilder2);
											handler.AppendLiteral("    SINGLE DOWEL Bar: bendStart=(");
											handler.AppendFormatted(xYZ32.X, "F4");
											handler.AppendLiteral(",");
											handler.AppendFormatted(xYZ32.Y, "F4");
											handler.AppendLiteral(",");
											handler.AppendFormatted(xYZ32.Z, "F4");
											handler.AppendLiteral("), foundH=");
											handler.AppendFormatted(((WallDetailModel)eofUU4aWKdg).FoundationHeight);
											handler.AppendLiteral("mm, bend=");
											handler.AppendFormatted(((WallDetailModel)eofUU4aWKdg).DowelHorizontalBend);
											handler.AppendLiteral("mm");
											stringBuilder44.AppendLine(ref handler);
										}
										else
										{
											double num112 = ((WallDetailModel)eofUU4aWKdg).TopAnchorHorizontal.UkxndTOb2wG();
											if (rebarBarType != null)
											{
												num112 -= rebarBarType.BarNominalDiameter / 2.0;
												if (!(num112 >= 0.001))
												{
													num112 = 0.001;
												}
											}
											XYZ xYZ34 = new XYZ(xYZ10.X, xYZ10.Y, num3 - num6);
											XYZ endpoint9 = xYZ34 - xYZ11 * num112;
											list7.Add(Line.CreateBound(xYZ32, xYZ12));
											list7.Add(Line.CreateBound(xYZ12, xYZ34));
											list7.Add(Line.CreateBound(xYZ34, endpoint9));
											stringBuilder.AppendLine("    DOWEL+TOP ANCHOR Bar: S-shape with extends into slab");
										}
									}
									try
									{
										string value4 = ((num76 <= 0.0) ? "Back" : "Front");
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder45 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(30, 5, stringBuilder2);
										handler.AppendLiteral("  ");
										handler.AppendFormatted(value4);
										handler.AppendLiteral(" Bar ");
										handler.AppendFormatted(num79);
										handler.AppendLiteral(": d=");
										handler.AppendFormatted(diameter);
										handler.AppendLiteral(", posX=");
										handler.AppendFormatted(item5.PositionMm);
										handler.AppendLiteral("mm, isDowel=");
										handler.AppendFormatted(flag4);
										stringBuilder45.AppendLine(ref handler);
										XYZ norm2;
										if (list7.Count < 2)
										{
											norm2 = orientation;
										}
										else
										{
											Line line3 = list7[0] as Line;
											Line line4 = list7[1] as Line;
											if (!(line3 != null) || !(line4 != null))
											{
												norm2 = orientation;
											}
											else
											{
												XYZ xYZ35 = (line3.GetEndPoint(1) - line3.GetEndPoint(0)).Normalize();
												XYZ source4 = (line4.GetEndPoint(1) - line4.GetEndPoint(0)).Normalize();
												XYZ xYZ36 = xYZ35.CrossProduct(source4);
												norm2 = ((!xYZ36.IsZeroLength()) ? xYZ36.Normalize() : orientation);
											}
										}
										Rebar rebar3 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType, null, null, element, norm2, list7, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
										if (rebar3 != null)
										{
											num++;
											stringBuilder2 = stringBuilder;
											StringBuilder stringBuilder46 = stringBuilder2;
											handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
											handler.AppendLiteral("    -> SUCCESS! RebarId=");
											handler.AppendFormatted(rebar3.Id);
											stringBuilder46.AppendLine(ref handler);
											qbJUU85u40F(rebar3, element, MqZZW8m12QA.LevelName, num80, text);
										}
										else
										{
											stringBuilder.AppendLine("    -> FAILED: rebar is NULL");
											num2++;
										}
									}
									catch (Exception ex3)
									{
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder47 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
										handler.AppendLiteral("  ERROR creating rebar: ");
										handler.AppendFormatted(ex3.Message);
										stringBuilder47.AppendLine(ref handler);
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder48 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(18, 3, stringBuilder2);
										handler.AppendLiteral("    pBottom=(");
										handler.AppendFormatted(xYZ12.X, "F4");
										handler.AppendLiteral(", ");
										handler.AppendFormatted(xYZ12.Y, "F4");
										handler.AppendLiteral(", ");
										handler.AppendFormatted(xYZ12.Z, "F4");
										handler.AppendLiteral(")");
										stringBuilder48.AppendLine(ref handler);
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder49 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(15, 3, stringBuilder2);
										handler.AppendLiteral("    pTop=(");
										handler.AppendFormatted(xYZ13.X, "F4");
										handler.AppendLiteral(", ");
										handler.AppendFormatted(xYZ13.Y, "F4");
										handler.AppendLiteral(", ");
										handler.AppendFormatted(xYZ13.Z, "F4");
										handler.AppendLiteral(")");
										stringBuilder49.AppendLine(ref handler);
										num2++;
									}
								}
							}
							int quantityY = NvtZWfKwR0g.QuantityY;
							if (quantityY > 2)
							{
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder50 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(47, 2, stringBuilder2);
								handler.AppendLiteral("  Creating nY bars: nY=");
								handler.AppendFormatted(quantityY);
								handler.AppendLiteral(", intermediate=");
								handler.AppendFormatted(quantityY - 2);
								handler.AppendLiteral(" per edge");
								stringBuilder50.AppendLine(ref handler);
								string primaryDiameter = NvtZWfKwR0g.PrimaryDiameter;
								RebarBarType rebarBarType2 = vvWUU0MLMTn(primaryDiameter);
								if (rebarBarType2 != null)
								{
									double num113 = 2.0 * num74 / (double)(quantityY - 1);
									double num114 = cover.UkxndTOb2wG();
									double num115 = (sectionH - cover).UkxndTOb2wG();
									for (int num116 = 1; num116 < quantityY - 1; num116++)
									{
										double num117 = 0.0 - num74 + (double)num116 * num113;
										bool flag13 = NvtZWfKwR0g.IsDowel && NvtZWfKwR0g.StoryIndex == 0;
										double num118 = ((WallDetailModel)eofUU4aWKdg).FoundationHeight.UkxndTOb2wG();
										double num119 = ((WallDetailModel)eofUU4aWKdg).DowelHorizontalBend.UkxndTOb2wG();
										if (rebarBarType2 != null)
										{
											num119 -= rebarBarType2.BarNominalDiameter / 2.0;
											if (num119 < 0.001)
											{
												num119 = 0.001;
											}
										}
										bool splitDowelRebar = ((WallDetailModel)eofUU4aWKdg).SplitDowelRebar;
										string primaryDiameter2 = NvtZWfKwR0g.PrimaryDiameter;
										double num120 = nw8UUR7fOwM(primaryDiameter2);
										double num121 = (((WallDetailModel)eofUU4aWKdg).LapLengthMultiplier * num120).UkxndTOb2wG();
										bool hasTopAnchor3 = NvtZWfKwR0g.HasTopAnchor;
										double num122 = ((WallDetailModel)eofUU4aWKdg).TopAnchorLength.UkxndTOb2wG();
										double num123 = ((WallDetailModel)eofUU4aWKdg).TopAnchorHorizontal.UkxndTOb2wG();
										if (rebarBarType2 != null)
										{
											num123 -= rebarBarType2.BarNominalDiameter / 2.0;
											if (!(num123 >= 0.001))
											{
												num123 = 0.001;
											}
										}
										double num124 = ((WallDetailModel)eofUU4aWKdg).Cover.UkxndTOb2wG();
										double z4 = ((!hasTopAnchor3) ? (num3 + num121) : (num3 + num122 - num124));
										XYZ xYZ37 = basePoint + xYZ * num114 + orientation * num117;
										XYZ xYZ38 = -xYZ;
										if ((flag13 && num119 > 0.0) & splitDowelRebar)
										{
											XYZ xYZ39 = new XYZ(xYZ37.X, xYZ37.Y, z - num118);
											XYZ xYZ40 = xYZ39 + xYZ38 * num119;
											XYZ xYZ41 = new XYZ(xYZ37.X, xYZ37.Y, z + num121);
											List<Curve> curves = new List<Curve>
											{
												Line.CreateBound(xYZ40, xYZ39),
												Line.CreateBound(xYZ39, xYZ41)
											};
											XYZ xYZ42 = (xYZ39 - xYZ40).Normalize();
											XYZ source5 = (xYZ41 - xYZ39).Normalize();
											XYZ xYZ43 = xYZ42.CrossProduct(source5);
											xYZ43 = (xYZ43.IsZeroLength() ? orientation : xYZ43.Normalize());
											try
											{
												Rebar rebar4 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType2, null, null, element, xYZ43, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
												if (rebar4 != null)
												{
													num++;
													stringBuilder2 = stringBuilder;
													StringBuilder stringBuilder51 = stringBuilder2;
													handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
													handler.AppendLiteral("    nY LeftDowel j=");
													handler.AppendFormatted(num116);
													handler.AppendLiteral(": SUCCESS!");
													stringBuilder51.AppendLine(ref handler);
													qbJUU85u40F(rebar4, element, MqZZW8m12QA.LevelName, NvtZWfKwR0g.QuantityY, "Thepchubien");
												}
											}
											catch (Exception ex4)
											{
												stringBuilder2 = stringBuilder;
												StringBuilder stringBuilder52 = stringBuilder2;
												handler = new StringBuilder.AppendInterpolatedStringHandler(29, 2, stringBuilder2);
												handler.AppendLiteral("    nY LeftDowel j=");
												handler.AppendFormatted(num116);
												handler.AppendLiteral(": ERROR - ");
												handler.AppendFormatted(ex4.Message);
												stringBuilder52.AppendLine(ref handler);
												num2++;
											}
											XYZ endpoint10 = new XYZ(xYZ37.X, xYZ37.Y, z);
											List<Curve> list10 = new List<Curve>();
											if (!hasTopAnchor3 || num122 <= 0.0)
											{
												XYZ endpoint11 = new XYZ(xYZ37.X, xYZ37.Y, z4);
												list10.Add(Line.CreateBound(endpoint10, endpoint11));
											}
											else
											{
												XYZ xYZ44 = new XYZ(xYZ37.X, xYZ37.Y, z4);
												XYZ endpoint12 = xYZ44 - xYZ38 * num123;
												list10.Add(Line.CreateBound(endpoint10, xYZ44));
												list10.Add(Line.CreateBound(xYZ44, endpoint12));
											}
											try
											{
												XYZ norm3 = orientation;
												if (list10.Count >= 2)
												{
													Line line5 = list10[0] as Line;
													Line line6 = list10[1] as Line;
													if (line5 != null && line6 != null)
													{
														XYZ xYZ45 = (line5.GetEndPoint(1) - line5.GetEndPoint(0)).Normalize();
														XYZ source6 = (line6.GetEndPoint(1) - line6.GetEndPoint(0)).Normalize();
														XYZ xYZ46 = xYZ45.CrossProduct(source6);
														if (!xYZ46.IsZeroLength())
														{
															norm3 = xYZ46.Normalize();
														}
													}
												}
												Rebar rebar5 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType2, null, null, element, norm3, list10, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
												if (rebar5 != null)
												{
													num++;
													stringBuilder2 = stringBuilder;
													StringBuilder stringBuilder53 = stringBuilder2;
													handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder2);
													handler.AppendLiteral("    nY LeftMain j=");
													handler.AppendFormatted(num116);
													handler.AppendLiteral(": SUCCESS!");
													stringBuilder53.AppendLine(ref handler);
													qbJUU85u40F(rebar5, element, MqZZW8m12QA.LevelName, NvtZWfKwR0g.QuantityY, "Thepchubien");
												}
											}
											catch (Exception ex5)
											{
												stringBuilder2 = stringBuilder;
												StringBuilder stringBuilder54 = stringBuilder2;
												handler = new StringBuilder.AppendInterpolatedStringHandler(28, 2, stringBuilder2);
												handler.AppendLiteral("    nY LeftMain j=");
												handler.AppendFormatted(num116);
												handler.AppendLiteral(": ERROR - ");
												handler.AppendFormatted(ex5.Message);
												stringBuilder54.AppendLine(ref handler);
												num2++;
											}
										}
										else
										{
											double z5 = (flag13 ? (z - num118) : z);
											XYZ xYZ47 = new XYZ(xYZ37.X, xYZ37.Y, z5);
											List<Curve> list11 = new List<Curve>();
											if (!flag13 || !(num119 > 0.0))
											{
												if (!hasTopAnchor3 || num122 <= 0.0)
												{
													XYZ endpoint13 = new XYZ(xYZ37.X, xYZ37.Y, z4);
													list11.Add(Line.CreateBound(xYZ47, endpoint13));
												}
												else
												{
													XYZ xYZ48 = new XYZ(xYZ37.X, xYZ37.Y, z4);
													XYZ endpoint14 = xYZ48 - xYZ38 * num123;
													list11.Add(Line.CreateBound(xYZ47, xYZ48));
													list11.Add(Line.CreateBound(xYZ48, endpoint14));
												}
											}
											else
											{
												XYZ endpoint15 = xYZ47 + xYZ38 * num119;
												if (!hasTopAnchor3 || num122 <= 0.0)
												{
													XYZ endpoint16 = new XYZ(xYZ37.X, xYZ37.Y, z4);
													list11.Add(Line.CreateBound(endpoint15, xYZ47));
													list11.Add(Line.CreateBound(xYZ47, endpoint16));
												}
												else
												{
													XYZ xYZ49 = new XYZ(xYZ37.X, xYZ37.Y, z4);
													XYZ endpoint17 = xYZ49 - xYZ38 * num123;
													list11.Add(Line.CreateBound(endpoint15, xYZ47));
													list11.Add(Line.CreateBound(xYZ47, xYZ49));
													list11.Add(Line.CreateBound(xYZ49, endpoint17));
												}
											}
											try
											{
												XYZ norm4 = orientation;
												if (list11.Count >= 2)
												{
													Line line7 = list11[0] as Line;
													Line line8 = list11[1] as Line;
													if (line7 != null && line8 != null)
													{
														XYZ xYZ50 = (line7.GetEndPoint(1) - line7.GetEndPoint(0)).Normalize();
														XYZ source7 = (line8.GetEndPoint(1) - line8.GetEndPoint(0)).Normalize();
														XYZ xYZ51 = xYZ50.CrossProduct(source7);
														if (!xYZ51.IsZeroLength())
														{
															norm4 = xYZ51.Normalize();
														}
													}
												}
												Rebar rebar6 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType2, null, null, element, norm4, list11, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
												if (rebar6 != null)
												{
													num++;
													stringBuilder2 = stringBuilder;
													StringBuilder stringBuilder55 = stringBuilder2;
													handler = new StringBuilder.AppendInterpolatedStringHandler(42, 3, stringBuilder2);
													handler.AppendLiteral("    nY LeftEdge j=");
													handler.AppendFormatted(num116);
													handler.AppendLiteral(": SUCCESS! Id=");
													handler.AppendFormatted(rebar6.Id);
													handler.AppendLiteral(", isDowel=");
													handler.AppendFormatted(flag13);
													stringBuilder55.AppendLine(ref handler);
													qbJUU85u40F(rebar6, element, MqZZW8m12QA.LevelName, NvtZWfKwR0g.QuantityY, "Thepchubien");
												}
											}
											catch (Exception ex6)
											{
												stringBuilder2 = stringBuilder;
												StringBuilder stringBuilder56 = stringBuilder2;
												handler = new StringBuilder.AppendInterpolatedStringHandler(28, 2, stringBuilder2);
												handler.AppendLiteral("    nY LeftEdge j=");
												handler.AppendFormatted(num116);
												handler.AppendLiteral(": ERROR - ");
												handler.AppendFormatted(ex6.Message);
												stringBuilder56.AppendLine(ref handler);
												num2++;
											}
										}
										XYZ xYZ52 = basePoint + xYZ * num115 + orientation * num117;
										XYZ xYZ53 = xYZ;
										if (!((flag13 && num119 > 0.0) & splitDowelRebar))
										{
											double z6 = (flag13 ? (z - num118) : z);
											XYZ xYZ54 = new XYZ(xYZ52.X, xYZ52.Y, z6);
											List<Curve> list12 = new List<Curve>();
											if (!flag13 || num119 <= 0.0)
											{
												if (!hasTopAnchor3 || !(num122 > 0.0))
												{
													XYZ endpoint18 = new XYZ(xYZ52.X, xYZ52.Y, z4);
													list12.Add(Line.CreateBound(xYZ54, endpoint18));
												}
												else
												{
													XYZ xYZ55 = new XYZ(xYZ52.X, xYZ52.Y, z4);
													XYZ endpoint19 = xYZ55 - xYZ53 * num123;
													list12.Add(Line.CreateBound(xYZ54, xYZ55));
													list12.Add(Line.CreateBound(xYZ55, endpoint19));
												}
											}
											else
											{
												XYZ endpoint20 = xYZ54 + xYZ53 * num119;
												if (!hasTopAnchor3 || !(num122 > 0.0))
												{
													XYZ endpoint21 = new XYZ(xYZ52.X, xYZ52.Y, z4);
													list12.Add(Line.CreateBound(endpoint20, xYZ54));
													list12.Add(Line.CreateBound(xYZ54, endpoint21));
												}
												else
												{
													XYZ xYZ56 = new XYZ(xYZ52.X, xYZ52.Y, z4);
													XYZ endpoint22 = xYZ56 - xYZ53 * num123;
													list12.Add(Line.CreateBound(endpoint20, xYZ54));
													list12.Add(Line.CreateBound(xYZ54, xYZ56));
													list12.Add(Line.CreateBound(xYZ56, endpoint22));
												}
											}
											try
											{
												XYZ norm5 = orientation;
												if (list12.Count >= 2)
												{
													Line line9 = list12[0] as Line;
													Line line10 = list12[1] as Line;
													if (line9 != null && line10 != null)
													{
														XYZ xYZ57 = (line9.GetEndPoint(1) - line9.GetEndPoint(0)).Normalize();
														XYZ source8 = (line10.GetEndPoint(1) - line10.GetEndPoint(0)).Normalize();
														XYZ xYZ58 = xYZ57.CrossProduct(source8);
														if (!xYZ58.IsZeroLength())
														{
															norm5 = xYZ58.Normalize();
														}
													}
												}
												Rebar rebar7 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType2, null, null, element, norm5, list12, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
												if (rebar7 != null)
												{
													num++;
													stringBuilder2 = stringBuilder;
													StringBuilder stringBuilder57 = stringBuilder2;
													handler = new StringBuilder.AppendInterpolatedStringHandler(43, 3, stringBuilder2);
													handler.AppendLiteral("    nY RightEdge j=");
													handler.AppendFormatted(num116);
													handler.AppendLiteral(": SUCCESS! Id=");
													handler.AppendFormatted(rebar7.Id);
													handler.AppendLiteral(", isDowel=");
													handler.AppendFormatted(flag13);
													stringBuilder57.AppendLine(ref handler);
													qbJUU85u40F(rebar7, element, MqZZW8m12QA.LevelName, NvtZWfKwR0g.QuantityY, "Thepchubien");
												}
											}
											catch (Exception ex7)
											{
												stringBuilder2 = stringBuilder;
												StringBuilder stringBuilder58 = stringBuilder2;
												handler = new StringBuilder.AppendInterpolatedStringHandler(29, 2, stringBuilder2);
												handler.AppendLiteral("    nY RightEdge j=");
												handler.AppendFormatted(num116);
												handler.AppendLiteral(": ERROR - ");
												handler.AppendFormatted(ex7.Message);
												stringBuilder58.AppendLine(ref handler);
												num2++;
											}
											continue;
										}
										XYZ xYZ59 = new XYZ(xYZ52.X, xYZ52.Y, z - num118);
										XYZ xYZ60 = xYZ59 + xYZ53 * num119;
										XYZ xYZ61 = new XYZ(xYZ52.X, xYZ52.Y, z + num121);
										List<Curve> curves2 = new List<Curve>
										{
											Line.CreateBound(xYZ60, xYZ59),
											Line.CreateBound(xYZ59, xYZ61)
										};
										XYZ xYZ62 = (xYZ59 - xYZ60).Normalize();
										XYZ source9 = (xYZ61 - xYZ59).Normalize();
										XYZ xYZ63 = xYZ62.CrossProduct(source9);
										xYZ63 = (xYZ63.IsZeroLength() ? orientation : xYZ63.Normalize());
										try
										{
											Rebar rebar8 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType2, null, null, element, xYZ63, curves2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
											if (rebar8 != null)
											{
												num++;
												stringBuilder2 = stringBuilder;
												StringBuilder stringBuilder59 = stringBuilder2;
												handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
												handler.AppendLiteral("    nY RightDowel j=");
												handler.AppendFormatted(num116);
												handler.AppendLiteral(": SUCCESS!");
												stringBuilder59.AppendLine(ref handler);
												qbJUU85u40F(rebar8, element, MqZZW8m12QA.LevelName, NvtZWfKwR0g.QuantityY, "Thepchubien");
											}
										}
										catch (Exception ex8)
										{
											stringBuilder2 = stringBuilder;
											StringBuilder stringBuilder60 = stringBuilder2;
											handler = new StringBuilder.AppendInterpolatedStringHandler(30, 2, stringBuilder2);
											handler.AppendLiteral("    nY RightDowel j=");
											handler.AppendFormatted(num116);
											handler.AppendLiteral(": ERROR - ");
											handler.AppendFormatted(ex8.Message);
											stringBuilder60.AppendLine(ref handler);
											num2++;
										}
										XYZ endpoint23 = new XYZ(xYZ52.X, xYZ52.Y, z);
										List<Curve> list13 = new List<Curve>();
										if (!hasTopAnchor3 || num122 <= 0.0)
										{
											XYZ endpoint24 = new XYZ(xYZ52.X, xYZ52.Y, z4);
											list13.Add(Line.CreateBound(endpoint23, endpoint24));
										}
										else
										{
											XYZ xYZ64 = new XYZ(xYZ52.X, xYZ52.Y, z4);
											XYZ endpoint25 = xYZ64 - xYZ53 * num123;
											list13.Add(Line.CreateBound(endpoint23, xYZ64));
											list13.Add(Line.CreateBound(xYZ64, endpoint25));
										}
										try
										{
											XYZ norm6 = orientation;
											if (list13.Count >= 2)
											{
												Line line11 = list13[0] as Line;
												Line line12 = list13[1] as Line;
												if (line11 != null && line12 != null)
												{
													XYZ xYZ65 = (line11.GetEndPoint(1) - line11.GetEndPoint(0)).Normalize();
													XYZ source10 = (line12.GetEndPoint(1) - line12.GetEndPoint(0)).Normalize();
													XYZ xYZ66 = xYZ65.CrossProduct(source10);
													if (!xYZ66.IsZeroLength())
													{
														norm6 = xYZ66.Normalize();
													}
												}
											}
											Rebar rebar9 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType2, null, null, element, norm6, list13, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
											if (rebar9 != null)
											{
												num++;
												stringBuilder2 = stringBuilder;
												StringBuilder stringBuilder61 = stringBuilder2;
												handler = new StringBuilder.AppendInterpolatedStringHandler(29, 1, stringBuilder2);
												handler.AppendLiteral("    nY RightMain j=");
												handler.AppendFormatted(num116);
												handler.AppendLiteral(": SUCCESS!");
												stringBuilder61.AppendLine(ref handler);
												qbJUU85u40F(rebar9, element, MqZZW8m12QA.LevelName, NvtZWfKwR0g.QuantityY, "Thepchubien");
											}
										}
										catch (Exception ex9)
										{
											stringBuilder2 = stringBuilder;
											StringBuilder stringBuilder62 = stringBuilder2;
											handler = new StringBuilder.AppendInterpolatedStringHandler(29, 2, stringBuilder2);
											handler.AppendLiteral("    nY RightMain j=");
											handler.AppendFormatted(num116);
											handler.AppendLiteral(": ERROR - ");
											handler.AppendFormatted(ex9.Message);
											stringBuilder62.AppendLine(ref handler);
											num2++;
										}
									}
								}
								else
								{
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder63 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
									handler.AppendLiteral("  SKIP nY bars: barType NULL for '");
									handler.AppendFormatted(primaryDiameter);
									handler.AppendLiteral("'");
									stringBuilder63.AppendLine(ref handler);
								}
								stringBuilder2 = stringBuilder;
								StringBuilder stringBuilder64 = stringBuilder2;
								handler = new StringBuilder.AppendInterpolatedStringHandler(50, 3, stringBuilder2);
								handler.AppendLiteral("  nY2 check: DistributionType=");
								handler.AppendFormatted(NvtZWfKwR0g.DistributionType);
								handler.AppendLiteral(", HasBoundaryY=");
								handler.AppendFormatted(NvtZWfKwR0g.HasBoundaryY);
								handler.AppendLiteral(", nY=");
								handler.AppendFormatted(quantityY);
								stringBuilder64.AppendLine(ref handler);
								if (NvtZWfKwR0g.DistributionType == WallRebarDistributionType.ConcentratedEnds && NvtZWfKwR0g.HasBoundaryY)
								{
									double endZoneLength = NvtZWfKwR0g.EndZoneLength;
									double num125 = endZoneLength.UkxndTOb2wG();
									double num126 = (sectionH - endZoneLength).UkxndTOb2wG();
									stringBuilder2 = stringBuilder;
									StringBuilder stringBuilder65 = stringBuilder2;
									handler = new StringBuilder.AppendInterpolatedStringHandler(77, 3, stringBuilder2);
									handler.AppendLiteral("  Creating nY at end zone boundaries: leftX=");
									handler.AppendFormatted(endZoneLength);
									handler.AppendLiteral("mm, rightX=");
									handler.AppendFormatted(sectionH - endZoneLength);
									handler.AppendLiteral("mm, intermediate bars=");
									handler.AppendFormatted(quantityY - 2);
									stringBuilder65.AppendLine(ref handler);
									for (int num127 = 1; num127 < quantityY - 1; num127++)
									{
										double num128 = 0.0 - num74 + (double)num127 * (2.0 * num74) / (double)(quantityY - 1);
										XYZ xYZ67 = basePoint + xYZ * num125 + orientation * num128;
										XYZ endpoint26 = new XYZ(xYZ67.X, xYZ67.Y, z);
										XYZ endpoint27 = new XYZ(xYZ67.X, xYZ67.Y, num3);
										List<Curve> curves3 = new List<Curve> { Line.CreateBound(endpoint26, endpoint27) };
										try
										{
											Rebar rebar10 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType2, null, null, element, orientation, curves3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
											if (rebar10 != null)
											{
												num++;
												stringBuilder2 = stringBuilder;
												StringBuilder stringBuilder66 = stringBuilder2;
												handler = new StringBuilder.AppendInterpolatedStringHandler(36, 2, stringBuilder2);
												handler.AppendLiteral("    nY LeftBoundary j=");
												handler.AppendFormatted(num127);
												handler.AppendLiteral(": SUCCESS! Id=");
												handler.AppendFormatted(rebar10.Id);
												stringBuilder66.AppendLine(ref handler);
												qbJUU85u40F(rebar10, element, MqZZW8m12QA.LevelName, NvtZWfKwR0g.QuantityY, "Thepchubien");
											}
										}
										catch (Exception ex10)
										{
											stringBuilder2 = stringBuilder;
											StringBuilder stringBuilder67 = stringBuilder2;
											handler = new StringBuilder.AppendInterpolatedStringHandler(32, 2, stringBuilder2);
											handler.AppendLiteral("    nY LeftBoundary j=");
											handler.AppendFormatted(num127);
											handler.AppendLiteral(": ERROR - ");
											handler.AppendFormatted(ex10.Message);
											stringBuilder67.AppendLine(ref handler);
											num2++;
										}
										XYZ xYZ68 = basePoint + xYZ * num126 + orientation * num128;
										XYZ endpoint28 = new XYZ(xYZ68.X, xYZ68.Y, z);
										XYZ endpoint29 = new XYZ(xYZ68.X, xYZ68.Y, num3);
										List<Curve> curves4 = new List<Curve> { Line.CreateBound(endpoint28, endpoint29) };
										try
										{
											Rebar rebar11 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType2, null, null, element, orientation, curves4, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
											if (rebar11 != null)
											{
												num++;
												stringBuilder2 = stringBuilder;
												StringBuilder stringBuilder68 = stringBuilder2;
												handler = new StringBuilder.AppendInterpolatedStringHandler(37, 2, stringBuilder2);
												handler.AppendLiteral("    nY RightBoundary j=");
												handler.AppendFormatted(num127);
												handler.AppendLiteral(": SUCCESS! Id=");
												handler.AppendFormatted(rebar11.Id);
												stringBuilder68.AppendLine(ref handler);
												qbJUU85u40F(rebar11, element, MqZZW8m12QA.LevelName, NvtZWfKwR0g.QuantityY, "Thepchubien");
											}
										}
										catch (Exception ex11)
										{
											stringBuilder2 = stringBuilder;
											StringBuilder stringBuilder69 = stringBuilder2;
											handler = new StringBuilder.AppendInterpolatedStringHandler(33, 2, stringBuilder2);
											handler.AppendLiteral("    nY RightBoundary j=");
											handler.AppendFormatted(num127);
											handler.AppendLiteral(": ERROR - ");
											handler.AppendFormatted(ex11.Message);
											stringBuilder69.AppendLine(ref handler);
											num2++;
										}
									}
								}
							}
							if (list2.Count <= 0 || wallStory2 == null)
							{
								continue;
							}
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder70 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
							handler.AppendLiteral("  Creating SPLICE BARS: ");
							handler.AppendFormatted(list2.Count);
							handler.AppendLiteral(" unmatched upper bars");
							stringBuilder70.AppendLine(ref handler);
							LocationCurve locationCurve6 = (wallStory2.WallElement as Wall)?.Location as LocationCurve;
							XYZ xYZ69 = wallStory2.BasePoint;
							XYZ xYZ70 = xYZ;
							if (locationCurve6 != null)
							{
								XYZ endPoint9 = locationCurve6.Curve.GetEndPoint(0);
								xYZ70 = (locationCurve6.Curve.GetEndPoint(1) - endPoint9).Normalize();
								xYZ69 = endPoint9;
							}
							double num129 = (wallStory2.SectionB / 2.0).UkxndTOb2wG() - num73;
							foreach (var (num130, text3) in list2)
							{
								nw8UUR7fOwM(text3);
								double num131 = 40.0 * num15;
								double num132 = num131.UkxndTOb2wG();
								RebarBarType rebarBarType3 = vvWUU0MLMTn(text3);
								if (rebarBarType3 == null)
								{
									continue;
								}
								double num133 = num130.UkxndTOb2wG();
								array = new double[2] { 1.0, -1.0 };
								foreach (double num134 in array)
								{
									double num135 = num134 * num129;
									XYZ xYZ71 = xYZ69 + xYZ70 * num133 + orientation * num135;
									XYZ endpoint30 = new XYZ(xYZ71.X, xYZ71.Y, num14 - num132);
									XYZ endpoint31 = new XYZ(xYZ71.X, xYZ71.Y, num14 + num132);
									List<Curve> curves5 = new List<Curve> { Line.CreateBound(endpoint30, endpoint31) };
									try
									{
										Element host = wallStory2.WallElement ?? element;
										Rebar rebar12 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.Standard, rebarBarType3, null, null, host, orientation, curves5, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
										if (rebar12 == null)
										{
											continue;
										}
										num++;
										string value5 = ((num134 <= 0.0) ? "Back" : "Front");
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder71 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(54, 5, stringBuilder2);
										handler.AppendLiteral("    SPLICE ");
										handler.AppendFormatted(value5);
										handler.AppendLiteral(": posX=");
										handler.AppendFormatted(num130, "F0");
										handler.AppendLiteral("mm, d=");
										handler.AppendFormatted(text3);
										handler.AppendLiteral(", len=");
										handler.AppendFormatted(num131 * 2.0, "F0");
										handler.AppendLiteral("mm (80d) -> SUCCESS! Id=");
										handler.AppendFormatted(rebar12.Id);
										stringBuilder71.AppendLine(ref handler);
										string string_ = "Thepchunhip";
										if (NvtZWfKwR0g.DistributionType == WallRebarDistributionType.ConcentratedEnds)
										{
											double endZoneLength2 = NvtZWfKwR0g.EndZoneLength;
											if (num130 < endZoneLength2 || num130 >= sectionH - endZoneLength2)
											{
												string_ = "Thepchubien";
											}
										}
										qbJUU85u40F(rebar12, element, MqZZW8m12QA.LevelName, -1, string_);
									}
									catch (Exception ex12)
									{
										stringBuilder2 = stringBuilder;
										StringBuilder stringBuilder72 = stringBuilder2;
										handler = new StringBuilder.AppendInterpolatedStringHandler(28, 2, stringBuilder2);
										handler.AppendLiteral("    SPLICE ERROR: posX=");
										handler.AppendFormatted(num130, "F0");
										handler.AppendLiteral("mm - ");
										handler.AppendFormatted(ex12.Message);
										stringBuilder72.AppendLine(ref handler);
										num2++;
									}
								}
							}
						}
						else
						{
							stringBuilder2 = stringBuilder;
							StringBuilder stringBuilder73 = stringBuilder2;
							handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
							handler.AppendLiteral("Skip story ");
							handler.AppendFormatted(MqZZW8m12QA.LevelName);
							handler.AppendLiteral(": WallElement is not Wall");
							stringBuilder73.AppendLine(ref handler);
						}
					}
					else
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder74 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
						handler.AppendLiteral("Skip story ");
						handler.AppendFormatted(NvtZWfKwR0g.StoryIndex);
						handler.AppendLiteral(": story or WallElement is null");
						stringBuilder74.AppendLine(ref handler);
					}
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder75 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(44, 2, stringBuilder2);
				handler.AppendLiteral("\n=== COMPLETED: ");
				handler.AppendFormatted(num);
				handler.AppendLiteral(" rebars created, ");
				handler.AppendFormatted(num2);
				handler.AppendLiteral(" errors ===");
				stringBuilder75.AppendLine(ref handler);
			}
			catch (Exception ex13)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder76 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
				handler.AppendLiteral("\n=== FATAL ERROR: ");
				handler.AppendFormatted(ex13.Message);
				handler.AppendLiteral(" ===");
				stringBuilder76.AppendLine(ref handler);
				stringBuilder.AppendLine(ex13.StackTrace);
			}
			File.WriteAllText(path, stringBuilder.ToString());
			RequestCloseWindow?.Invoke();
		}
		else
		{
			stringBuilder.AppendLine("ABORTED: _doc is null or MainRebarList is empty");
			File.WriteAllText(path, stringBuilder.ToString());
		}
	}

	private List<KbUgmcZWeyZBMFrlBBLd> Hj7UUbWXIjR(WallMainRebarConfig wallMainRebarConfig_0, double double_6, double double_7)
	{
		List<KbUgmcZWeyZBMFrlBBLd> list = new List<KbUgmcZWeyZBMFrlBBLd>();
		if (wallMainRebarConfig_0.DistributionType != WallRebarDistributionType.Uniform)
		{
			double endZoneLength = wallMainRebarConfig_0.EndZoneLength;
			double num = 8.0;
			double num2 = nw8UUR7fOwM(wallMainRebarConfig_0.PrimaryDiameter);
			double num3 = double_6 + num + num2 / 2.0;
			double num4 = num2 / 2.0 + 4.0;
			int endZoneQuantityX = wallMainRebarConfig_0.EndZoneQuantityX;
			if (endZoneQuantityX > 0)
			{
				double num5 = num3;
				double num6 = endZoneLength - num4;
				double num7 = ((endZoneQuantityX <= 1) ? 0.0 : ((num6 - num5) / (double)(endZoneQuantityX - 1)));
				for (int i = 0; i < endZoneQuantityX; i++)
				{
					double positionMm = num5 + (double)i * num7;
					list.Add(new KbUgmcZWeyZBMFrlBBLd
					{
						PositionMm = positionMm,
						Diameter = wallMainRebarConfig_0.PrimaryDiameter
					});
				}
			}
			int centerQuantityX = wallMainRebarConfig_0.CenterQuantityX;
			if (centerQuantityX > 0)
			{
				double num8 = endZoneLength;
				double num9 = (double_7 - endZoneLength - num8) / (double)(centerQuantityX + 1);
				for (int j = 1; j <= centerQuantityX; j++)
				{
					double positionMm2 = num8 + (double)j * num9;
					list.Add(new KbUgmcZWeyZBMFrlBBLd
					{
						PositionMm = positionMm2,
						Diameter = wallMainRebarConfig_0.SecondaryDiameter
					});
				}
			}
			int endZoneQuantityX2 = wallMainRebarConfig_0.EndZoneQuantityX;
			if (endZoneQuantityX2 > 0)
			{
				double num10 = double_7 - endZoneLength + num4;
				double num11 = double_7 - num3;
				double num12 = ((endZoneQuantityX2 <= 1) ? 0.0 : ((num11 - num10) / (double)(endZoneQuantityX2 - 1)));
				for (int k = 0; k < endZoneQuantityX2; k++)
				{
					double positionMm3 = num10 + (double)k * num12;
					list.Add(new KbUgmcZWeyZBMFrlBBLd
					{
						PositionMm = positionMm3,
						Diameter = wallMainRebarConfig_0.PrimaryDiameter
					});
				}
			}
		}
		else
		{
			double num13 = double_7 - 2.0 * double_6;
			int num14 = wallMainRebarConfig_0.TotalQuantity;
			if (num14 <= 0 && wallMainRebarConfig_0.PrimarySpacing > 0.0)
			{
				num14 = (int)Math.Floor(num13 / wallMainRebarConfig_0.PrimarySpacing) + 1;
			}
			if (num14 < 2)
			{
				num14 = 2;
			}
			double num15 = num13 / (double)(num14 - 1);
			for (int l = 0; l < num14; l++)
			{
				double positionMm4 = double_6 + (double)l * num15;
				list.Add(new KbUgmcZWeyZBMFrlBBLd
				{
					PositionMm = positionMm4,
					Diameter = wallMainRebarConfig_0.PrimaryDiameter
				});
			}
		}
		return list;
	}

	private void wmvUUvCxdQf()
	{
		foreach (WallStirrupConfig nWSZWu12LEQ in ((WallDetailModel)eofUU4aWKdg).StirrupList)
		{
			if (nWSZWu12LEQ.OuterShape != WallStirrupShapeType.CN)
			{
				continue;
			}
			WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == nWSZWu12LEQ.StoryIndex);
			if (wallStory2 == null || wallStory2.WallElement == null)
			{
				continue;
			}
			Element wallElement = wallStory2.WallElement;
			if (!(wallElement is Wall wall))
			{
				continue;
			}
			RebarBarType rebarBarType = vvWUU0MLMTn(nWSZWu12LEQ.OuterDiameter);
			if (rebarBarType == null)
			{
				continue;
			}
			RebarHookType rebarHookType = X5mUU29TmCB(nWSZWu12LEQ.StirrupHook);
			double sectionH = wallStory2.SectionH;
			double sectionB = wallStory2.SectionB;
			double clearHeight = wallStory2.ClearHeight;
			double cover = ((WallDetailModel)eofUU4aWKdg).Cover;
			double double_ = sectionH - 2.0 * cover;
			double double_2 = sectionB - 2.0 * cover;
			double num = double_.UkxndTOb2wG();
			double num2 = double_2.UkxndTOb2wG();
			double num3 = cover.UkxndTOb2wG();
			double num4 = ((WallDetailModel)eofUU4aWKdg).StirrupOffset.UkxndTOb2wG();
			(sectionB / 2.0).UkxndTOb2wG();
			if (!(wall.Location is LocationCurve { Curve: var curve }))
			{
				continue;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ xYZ = (curve.GetEndPoint(1) - endPoint).Normalize();
			XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
			XYZ basePoint = wallStory2.BasePoint;
			double num5 = basePoint.Z + num4;
			XYZ xYZ3 = basePoint + xYZ * num3 - xYZ2 * (num2 / 2.0);
			XYZ xYZ4 = basePoint + xYZ * (num3 + num) - xYZ2 * (num2 / 2.0);
			XYZ xYZ5 = basePoint + xYZ * (num3 + num) + xYZ2 * (num2 / 2.0);
			XYZ xYZ6 = basePoint + xYZ * num3 + xYZ2 * (num2 / 2.0);
			xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, num5);
			xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, num5);
			xYZ5 = new XYZ(xYZ5.X, xYZ5.Y, num5);
			xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, num5);
			List<Curve> curves = new List<Curve>
			{
				Line.CreateBound(xYZ3, xYZ4),
				Line.CreateBound(xYZ4, xYZ5),
				Line.CreateBound(xYZ5, xYZ6),
				Line.CreateBound(xYZ6, xYZ3)
			};
			XYZ basisZ = XYZ.BasisZ;
			try
			{
				Rebar rebar = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.StirrupTie, rebarBarType, rebarHookType, rebarHookType, wallElement, basisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					qbJUU85u40F(rebar, wallElement, wallStory2.LevelName, -1, "Thepdaibien");
					double num6 = basePoint.Z + clearHeight.UkxndTOb2wG() - num4 - num5;
					double num7 = nWSZWu12LEQ.OuterSpacing.UkxndTOb2wG();
					if (!(num6 <= 0.0) && num7 > 0.0)
					{
						rebar.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num7, num6, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void aqrUUBrsbgJ()
	{
		foreach (WallStirrupConfig LkWZWO8lqY0 in ((WallDetailModel)eofUU4aWKdg).StirrupList)
		{
			if (LkWZWO8lqY0.EndZoneShape != WallStirrupShapeType.CN)
			{
				continue;
			}
			WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == LkWZWO8lqY0.StoryIndex);
			if (wallStory2 == null || wallStory2.WallElement == null)
			{
				continue;
			}
			Element wallElement = wallStory2.WallElement;
			if (!(wallElement is Wall wall))
			{
				continue;
			}
			RebarBarType rebarBarType = vvWUU0MLMTn(LkWZWO8lqY0.EndZoneDiameter);
			if (rebarBarType == null)
			{
				continue;
			}
			RebarHookType rebarHookType_ = X5mUU29TmCB(LkWZWO8lqY0.StirrupHook);
			double sectionH = wallStory2.SectionH;
			double sectionB = wallStory2.SectionB;
			double clearHeight = wallStory2.ClearHeight;
			double cover = ((WallDetailModel)eofUU4aWKdg).Cover;
			WallMainRebarConfig wallMainRebarConfig2 = ((WallDetailModel)eofUU4aWKdg).MainRebarList.FirstOrDefault((WallMainRebarConfig r) => r.StoryIndex == LkWZWO8lqY0.StoryIndex);
			if (wallMainRebarConfig2 != null && wallMainRebarConfig2.IsUniform)
			{
				continue;
			}
			double num = wallMainRebarConfig2?.EndZoneLength ?? 500.0;
			if (!(num > 0.0))
			{
				num = 500.0;
			}
			double num2 = num - 2.0 * cover;
			double double_ = sectionB - 2.0 * cover;
			if (!(num2 <= 0.0))
			{
				num2.UkxndTOb2wG();
				double double_2 = double_.UkxndTOb2wG();
				double double_3 = cover.UkxndTOb2wG();
				double num3 = ((WallDetailModel)eofUU4aWKdg).StirrupOffset.UkxndTOb2wG();
				double num4 = num.UkxndTOb2wG();
				double num5 = sectionH.UkxndTOb2wG();
				if (wall.Location is LocationCurve { Curve: var curve })
				{
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ xYZ = (curve.GetEndPoint(1) - endPoint).Normalize();
					XYZ xyz_ = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
					XYZ basePoint = wallStory2.BasePoint;
					double double_4 = basePoint.Z + num3;
					double double_5 = (num - cover).UkxndTOb2wG();
					RvfUUGtHQV6(wallElement, wallStory2.LevelName, rebarBarType, rebarHookType_, basePoint, xYZ, xyz_, double_3, double_5, double_2, double_4, clearHeight, LkWZWO8lqY0.EndZoneSpacing, basePoint.Z);
					XYZ xyz_2 = basePoint + xYZ * (num5 - num4);
					RvfUUGtHQV6(wallElement, wallStory2.LevelName, rebarBarType, rebarHookType_, xyz_2, xYZ, xyz_, 0.0, double_5, double_2, double_4, clearHeight, LkWZWO8lqY0.EndZoneSpacing, basePoint.Z);
				}
			}
		}
	}

	private void RvfUUGtHQV6(Element element_0, string string_4, RebarBarType rebarBarType_0, RebarHookType rebarHookType_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, string string_5 = "Thepdaibien")
	{
		XYZ xYZ = xyz_0 + xyz_1 * double_6 - xyz_2 * (double_8 / 2.0);
		XYZ xYZ2 = xyz_0 + xyz_1 * (double_6 + double_7) - xyz_2 * (double_8 / 2.0);
		XYZ xYZ3 = xyz_0 + xyz_1 * (double_6 + double_7) + xyz_2 * (double_8 / 2.0);
		XYZ xYZ4 = xyz_0 + xyz_1 * double_6 + xyz_2 * (double_8 / 2.0);
		xYZ = new XYZ(xYZ.X, xYZ.Y, double_9);
		xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, double_9);
		xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, double_9);
		xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, double_9);
		List<Curve> curves = new List<Curve>
		{
			Line.CreateBound(xYZ, xYZ2),
			Line.CreateBound(xYZ2, xYZ3),
			Line.CreateBound(xYZ3, xYZ4),
			Line.CreateBound(xYZ4, xYZ)
		};
		XYZ basisZ = XYZ.BasisZ;
		try
		{
			Rebar rebar = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.StirrupTie, rebarBarType_0, rebarHookType_0, rebarHookType_0, element_0, basisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				qbJUU85u40F(rebar, element_0, string_4, -1, string_5);
				double num = ((WallDetailModel)eofUU4aWKdg).StirrupOffset.UkxndTOb2wG();
				double num2 = double_12 + double_10.UkxndTOb2wG() - num - double_9;
				double num3 = double_11.UkxndTOb2wG();
				if (num2 > 0.0 && !(num3 <= 0.0))
				{
					rebar.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num3, num2, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void GvtUUhF9pQD()
	{
		foreach (WallStirrupConfig S1IZWgrMFmH in ((WallDetailModel)eofUU4aWKdg).StirrupList)
		{
			if (S1IZWgrMFmH.OuterShape != WallStirrupShapeType.AB)
			{
				continue;
			}
			WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == S1IZWgrMFmH.StoryIndex);
			if (wallStory2 == null || wallStory2.WallElement == null)
			{
				continue;
			}
			Element wallElement = wallStory2.WallElement;
			if (!(wallElement is Wall wall))
			{
				continue;
			}
			RebarBarType rebarBarType = vvWUU0MLMTn(S1IZWgrMFmH.OuterDiameter);
			if (rebarBarType == null)
			{
				continue;
			}
			X5mUU29TmCB(S1IZWgrMFmH.StirrupHook);
			double sectionH = wallStory2.SectionH;
			double sectionB = wallStory2.SectionB;
			double clearHeight = wallStory2.ClearHeight;
			double cover = ((WallDetailModel)eofUU4aWKdg).Cover;
			_ = S1IZWgrMFmH.OuterA;
			double double_ = sectionH - 2.0 * cover;
			double double_2 = sectionB - 2.0 * cover;
			double num = double_.UkxndTOb2wG();
			double num2 = double_2.UkxndTOb2wG();
			double num3 = cover.UkxndTOb2wG();
			double num4 = ((WallDetailModel)eofUU4aWKdg).StirrupOffset.UkxndTOb2wG();
			if (!(wall.Location is LocationCurve { Curve: var curve }))
			{
				continue;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ xYZ = (curve.GetEndPoint(1) - endPoint).Normalize();
			XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
			XYZ basePoint = wallStory2.BasePoint;
			double num5 = basePoint.Z + num4;
			XYZ xYZ3 = basePoint + xYZ * num3 - xYZ2 * (num2 / 2.0);
			XYZ xYZ4 = basePoint + xYZ * (num3 + num) - xYZ2 * (num2 / 2.0);
			XYZ xYZ5 = basePoint + xYZ * (num3 + num) + xYZ2 * (num2 / 2.0);
			XYZ xYZ6 = basePoint + xYZ * num3 + xYZ2 * (num2 / 2.0);
			xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, num5);
			xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, num5);
			xYZ5 = new XYZ(xYZ5.X, xYZ5.Y, num5);
			xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, num5);
			List<Curve> curves = new List<Curve>
			{
				Line.CreateBound(xYZ6, xYZ3),
				Line.CreateBound(xYZ3, xYZ4),
				Line.CreateBound(xYZ4, xYZ5)
			};
			List<Curve> curves2 = new List<Curve>
			{
				Line.CreateBound(xYZ3, xYZ6),
				Line.CreateBound(xYZ6, xYZ5),
				Line.CreateBound(xYZ5, xYZ4)
			};
			XYZ basisZ = XYZ.BasisZ;
			try
			{
				Rebar rebar = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.StirrupTie, rebarBarType, null, null, wallElement, basisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					qbJUU85u40F(rebar, wallElement, wallStory2.LevelName, -1, "Thepdaibien");
					double num6 = basePoint.Z + clearHeight.UkxndTOb2wG() - num4 - num5;
					double num7 = S1IZWgrMFmH.OuterSpacing.UkxndTOb2wG();
					if (!(num6 <= 0.0) && num7 > 0.0)
					{
						rebar.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num7, num6, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
				}
				Rebar rebar2 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.StirrupTie, rebarBarType, null, null, wallElement, basisZ, curves2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar2 != null)
				{
					qbJUU85u40F(rebar2, wallElement, wallStory2.LevelName, -1, "Thepdaibien");
					double num8 = basePoint.Z + clearHeight.UkxndTOb2wG() - num4 - num5;
					double num9 = S1IZWgrMFmH.OuterSpacing.UkxndTOb2wG();
					if (num8 > 0.0 && num9 > 0.0)
					{
						rebar2.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num9, num8, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void FVRUUwxSOga()
	{
		foreach (WallStirrupConfig Aq2ZWKofmVQ in ((WallDetailModel)eofUU4aWKdg).StirrupList)
		{
			if (Aq2ZWKofmVQ.OuterShape != WallStirrupShapeType.LAP)
			{
				continue;
			}
			WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == Aq2ZWKofmVQ.StoryIndex);
			if (wallStory2 == null || wallStory2.WallElement == null)
			{
				continue;
			}
			Element wallElement = wallStory2.WallElement;
			if (!(wallElement is Wall wall))
			{
				continue;
			}
			RebarBarType rebarBarType = vvWUU0MLMTn(Aq2ZWKofmVQ.OuterDiameter);
			if (rebarBarType == null)
			{
				continue;
			}
			X5mUU29TmCB(Aq2ZWKofmVQ.StirrupHook);
			double sectionH = wallStory2.SectionH;
			double sectionB = wallStory2.SectionB;
			double clearHeight = wallStory2.ClearHeight;
			double cover = ((WallDetailModel)eofUU4aWKdg).Cover;
			_ = Aq2ZWKofmVQ.OuterA;
			double outerLap = Aq2ZWKofmVQ.OuterLap;
			double double_ = sectionH - cover;
			double double_2 = sectionB - 2.0 * cover;
			double num = double_.UkxndTOb2wG();
			double num2 = double_2.UkxndTOb2wG();
			double num3 = outerLap.UkxndTOb2wG();
			double num4 = cover.UkxndTOb2wG();
			double num5 = ((WallDetailModel)eofUU4aWKdg).StirrupOffset.UkxndTOb2wG();
			if (!(wall.Location is LocationCurve locationCurve))
			{
				continue;
			}
			XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
			XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
			XYZ basePoint = wallStory2.BasePoint;
			double num6 = basePoint.Z + num5;
			XYZ xYZ3 = basePoint + xYZ * num4 + xYZ2 * (num2 / 2.0);
			XYZ xYZ4 = basePoint + xYZ * (num4 + num) + xYZ2 * (num2 / 2.0);
			XYZ xYZ5 = basePoint + xYZ * num4 - xYZ2 * (num2 / 2.0);
			XYZ xYZ6 = xYZ5 + xYZ * num3;
			xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, num6);
			xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, num6);
			xYZ5 = new XYZ(xYZ5.X, xYZ5.Y, num6);
			xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, num6);
			double num7 = num / 2.0;
			XYZ xYZ7 = basePoint + xYZ * (num4 + num7) + xYZ2 * (num2 / 2.0);
			XYZ xYZ8 = basePoint + xYZ * (num4 + num7) - xYZ2 * (num2 / 2.0);
			xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, num6);
			xYZ8 = new XYZ(xYZ8.X, xYZ8.Y, num6);
			XYZ xYZ9 = basePoint + xYZ * (num4 + num) - xYZ2 * (num2 / 2.0);
			xYZ9 = new XYZ(xYZ9.X, xYZ9.Y, num6);
			XYZ xYZ10 = xYZ5 + xYZ * num3;
			xYZ10 = new XYZ(xYZ10.X, xYZ10.Y, num6);
			List<Curve> curves = new List<Curve>
			{
				Line.CreateBound(xYZ4, xYZ3),
				Line.CreateBound(xYZ3, xYZ5),
				Line.CreateBound(xYZ5, xYZ10)
			};
			XYZ xYZ11 = new XYZ((xYZ3.X + xYZ9.X) / 2.0, (xYZ3.Y + xYZ9.Y) / 2.0, num6);
			Line.CreateBound(xYZ11, xYZ11 + XYZ.BasisZ);
			XYZ basisZ = XYZ.BasisZ;
			try
			{
				Rebar rebar = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.StirrupTie, rebarBarType, null, null, wallElement, basisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					qbJUU85u40F(rebar, wallElement, wallStory2.LevelName, -1, "Thepdaibien");
					double num8 = basePoint.Z + clearHeight.UkxndTOb2wG() - num5 - num6;
					double num9 = Aq2ZWKofmVQ.OuterSpacing.UkxndTOb2wG();
					if (!(num8 <= 0.0) && num9 > 0.0)
					{
						rebar.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num9, num8, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
				}
				XYZ xYZ12 = xYZ4 - xYZ * num3;
				xYZ12 = new XYZ(xYZ12.X, xYZ12.Y, num6);
				List<Curve> curves2 = new List<Curve>
				{
					Line.CreateBound(xYZ5, xYZ9),
					Line.CreateBound(xYZ9, xYZ4),
					Line.CreateBound(xYZ4, xYZ12)
				};
				Rebar rebar2 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.StirrupTie, rebarBarType, null, null, wallElement, basisZ, curves2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar2 != null)
				{
					qbJUU85u40F(rebar2, wallElement, wallStory2.LevelName, -1, "Thepdaibien");
					double num10 = basePoint.Z + clearHeight.UkxndTOb2wG() - num5 - num6;
					double num11 = Aq2ZWKofmVQ.OuterSpacing.UkxndTOb2wG();
					if (num10 > 0.0 && num11 > 0.0)
					{
						rebar2.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num11, num10, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void RncUUQl62UR()
	{
		foreach (WallStirrupConfig WgUZWobiIsQ in ((WallDetailModel)eofUU4aWKdg).StirrupList)
		{
			if (WgUZWobiIsQ.EndZoneShape != WallStirrupShapeType.AB)
			{
				continue;
			}
			WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == WgUZWobiIsQ.StoryIndex);
			if (wallStory2 == null || wallStory2.WallElement == null)
			{
				continue;
			}
			Element wallElement = wallStory2.WallElement;
			if (!(wallElement is Wall wall))
			{
				continue;
			}
			RebarBarType rebarBarType = vvWUU0MLMTn(WgUZWobiIsQ.EndZoneDiameter);
			if (rebarBarType == null)
			{
				continue;
			}
			RebarHookType rebarHookType_ = X5mUU29TmCB(WgUZWobiIsQ.StirrupHook);
			WallMainRebarConfig wallMainRebarConfig2 = ((WallDetailModel)eofUU4aWKdg).MainRebarList.FirstOrDefault((WallMainRebarConfig r) => r.StoryIndex == WgUZWobiIsQ.StoryIndex);
			if (wallMainRebarConfig2 == null || !wallMainRebarConfig2.IsUniform)
			{
				double num = wallMainRebarConfig2?.EndZoneLength ?? 500.0;
				if (!(num > 0.0))
				{
					num = 500.0;
				}
				double sectionH = wallStory2.SectionH;
				double sectionB = wallStory2.SectionB;
				double clearHeight = wallStory2.ClearHeight;
				double cover = ((WallDetailModel)eofUU4aWKdg).Cover;
				double double_ = num - cover;
				double double_2 = sectionB - 2.0 * cover;
				double double_3 = double_.UkxndTOb2wG();
				double double_4 = double_2.UkxndTOb2wG();
				double double_5 = cover.UkxndTOb2wG();
				double num2 = ((WallDetailModel)eofUU4aWKdg).StirrupOffset.UkxndTOb2wG();
				double num3 = sectionH.UkxndTOb2wG();
				double num4 = num.UkxndTOb2wG();
				if (wall.Location is LocationCurve locationCurve)
				{
					XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
					XYZ xyz_ = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
					XYZ basePoint = wallStory2.BasePoint;
					double double_6 = basePoint.Z + num2;
					gC7UUrNI1DA(wallElement, wallStory2.LevelName, rebarBarType, rebarHookType_, basePoint, xYZ, xyz_, double_5, double_3, double_4, double_6, clearHeight, WgUZWobiIsQ.EndZoneSpacing, basePoint.Z);
					XYZ xyz_2 = basePoint + xYZ * (num3 - num4);
					gC7UUrNI1DA(wallElement, wallStory2.LevelName, rebarBarType, rebarHookType_, xyz_2, xYZ, xyz_, 0.0, double_3, double_4, double_6, clearHeight, WgUZWobiIsQ.EndZoneSpacing, basePoint.Z);
				}
			}
		}
	}

	private void jhbUU6gwS44()
	{
		foreach (WallStirrupConfig puvZWFmZhyG in ((WallDetailModel)eofUU4aWKdg).StirrupList)
		{
			if (puvZWFmZhyG.EndZoneShape != WallStirrupShapeType.LAP)
			{
				continue;
			}
			WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == puvZWFmZhyG.StoryIndex);
			if (wallStory2 == null || wallStory2.WallElement == null)
			{
				continue;
			}
			Element wallElement = wallStory2.WallElement;
			if (!(wallElement is Wall wall))
			{
				continue;
			}
			RebarBarType rebarBarType = vvWUU0MLMTn(puvZWFmZhyG.EndZoneDiameter);
			if (rebarBarType == null)
			{
				continue;
			}
			RebarHookType rebarHookType_ = X5mUU29TmCB(puvZWFmZhyG.StirrupHook);
			WallMainRebarConfig wallMainRebarConfig2 = ((WallDetailModel)eofUU4aWKdg).MainRebarList.FirstOrDefault((WallMainRebarConfig r) => r.StoryIndex == puvZWFmZhyG.StoryIndex);
			if (wallMainRebarConfig2 == null || !wallMainRebarConfig2.IsUniform)
			{
				double num = wallMainRebarConfig2?.EndZoneLength ?? 500.0;
				if (!(num > 0.0))
				{
					num = 500.0;
				}
				double sectionH = wallStory2.SectionH;
				double sectionB = wallStory2.SectionB;
				double clearHeight = wallStory2.ClearHeight;
				double cover = ((WallDetailModel)eofUU4aWKdg).Cover;
				double endZoneLap = puvZWFmZhyG.EndZoneLap;
				double double_ = num - cover;
				double double_2 = sectionB - 2.0 * cover;
				double double_3 = double_.UkxndTOb2wG();
				double double_4 = double_2.UkxndTOb2wG();
				double double_5 = endZoneLap.UkxndTOb2wG();
				double double_6 = cover.UkxndTOb2wG();
				double num2 = ((WallDetailModel)eofUU4aWKdg).StirrupOffset.UkxndTOb2wG();
				double num3 = sectionH.UkxndTOb2wG();
				double num4 = num.UkxndTOb2wG();
				if (wall.Location is LocationCurve locationCurve)
				{
					XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
					XYZ xyz_ = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
					XYZ basePoint = wallStory2.BasePoint;
					double double_7 = basePoint.Z + num2;
					LsaUUX6Eu3R(wallElement, wallStory2.LevelName, rebarBarType, rebarHookType_, basePoint, xYZ, xyz_, double_6, double_3, double_4, double_5, double_7, clearHeight, puvZWFmZhyG.EndZoneSpacing, basePoint.Z);
					XYZ xyz_2 = basePoint + xYZ * (num3 - num4);
					LsaUUX6Eu3R(wallElement, wallStory2.LevelName, rebarBarType, rebarHookType_, xyz_2, xYZ, xyz_, 0.0, double_3, double_4, double_5, double_7, clearHeight, puvZWFmZhyG.EndZoneSpacing, basePoint.Z);
				}
			}
		}
	}

	private void gC7UUrNI1DA(Element element_0, string string_4, RebarBarType rebarBarType_0, RebarHookType rebarHookType_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, string string_5 = "Thepdaibien")
	{
		XYZ xYZ = xyz_0 + xyz_1 * double_6 - xyz_2 * (double_8 / 2.0);
		XYZ xYZ2 = xyz_0 + xyz_1 * (double_6 + double_7) - xyz_2 * (double_8 / 2.0);
		XYZ xYZ3 = xyz_0 + xyz_1 * (double_6 + double_7) + xyz_2 * (double_8 / 2.0);
		XYZ xYZ4 = xyz_0 + xyz_1 * double_6 + xyz_2 * (double_8 / 2.0);
		xYZ = new XYZ(xYZ.X, xYZ.Y, double_9);
		xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, double_9);
		xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, double_9);
		xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, double_9);
		List<Curve> curves = new List<Curve>
		{
			Line.CreateBound(xYZ4, xYZ),
			Line.CreateBound(xYZ, xYZ2),
			Line.CreateBound(xYZ2, xYZ3)
		};
		try
		{
			Rebar rebar = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.StirrupTie, rebarBarType_0, null, null, element_0, XYZ.BasisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				qbJUU85u40F(rebar, element_0, string_4, -1, string_5);
				double num = ((WallDetailModel)eofUU4aWKdg).StirrupOffset.UkxndTOb2wG();
				double num2 = double_12 + double_10.UkxndTOb2wG() - num - double_9;
				double num3 = double_11.UkxndTOb2wG();
				if (num2 > 0.0 && num3 > 0.0)
				{
					rebar.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num3, num2, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void LsaUUX6Eu3R(Element element_0, string string_4, RebarBarType rebarBarType_0, RebarHookType rebarHookType_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, string string_5 = "Thepdaibien")
	{
		XYZ xYZ = xyz_0 + xyz_1 * double_6 + xyz_2 * (double_8 / 2.0);
		XYZ xYZ2 = xyz_0 + xyz_1 * (double_6 + double_7) + xyz_2 * (double_8 / 2.0);
		XYZ xYZ3 = xyz_0 + xyz_1 * (double_6 + double_7) - xyz_2 * (double_8 / 2.0);
		XYZ xYZ4 = xyz_0 + xyz_1 * double_6 - xyz_2 * (double_8 / 2.0);
		XYZ xYZ5 = xYZ4 + xyz_1 * double_9;
		xYZ = new XYZ(xYZ.X, xYZ.Y, double_10);
		xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, double_10);
		xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, double_10);
		xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, double_10);
		xYZ5 = new XYZ(xYZ5.X, xYZ5.Y, double_10);
		List<Curve> curves = new List<Curve>
		{
			Line.CreateBound(xYZ2, xYZ),
			Line.CreateBound(xYZ, xYZ4),
			Line.CreateBound(xYZ4, xYZ5)
		};
		XYZ xYZ6 = new XYZ((xYZ.X + xYZ3.X) / 2.0, (xYZ.Y + xYZ3.Y) / 2.0, double_10);
		Line.CreateBound(xYZ6, xYZ6 + XYZ.BasisZ);
		try
		{
			Rebar rebar = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.StirrupTie, rebarBarType_0, null, null, element_0, XYZ.BasisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				qbJUU85u40F(rebar, element_0, string_4, -1, string_5);
				double num = ((WallDetailModel)eofUU4aWKdg).StirrupOffset.UkxndTOb2wG();
				double num2 = double_13 + double_11.UkxndTOb2wG() - num - double_10;
				double num3 = double_12.UkxndTOb2wG();
				if (num2 > 0.0 && num3 > 0.0)
				{
					rebar.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num3, num2, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
			}
			XYZ xYZ7 = xYZ2 - xyz_1 * double_9;
			xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, double_10);
			List<Curve> curves2 = new List<Curve>
			{
				Line.CreateBound(xYZ4, xYZ3),
				Line.CreateBound(xYZ3, xYZ2),
				Line.CreateBound(xYZ2, xYZ7)
			};
			Rebar rebar2 = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.StirrupTie, rebarBarType_0, null, null, element_0, XYZ.BasisZ, curves2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar2 != null)
			{
				qbJUU85u40F(rebar2, element_0, string_4, -1, string_5);
				double num4 = ((WallDetailModel)eofUU4aWKdg).StirrupOffset.UkxndTOb2wG();
				double num5 = double_13 + double_11.UkxndTOb2wG() - num4 - double_10;
				double num6 = double_12.UkxndTOb2wG();
				if (!(num5 <= 0.0) && num6 > 0.0)
				{
					rebar2.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num6, num5, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private RebarBarType vvWUU0MLMTn(string string_4)
	{
		if (!string.IsNullOrEmpty(string_4))
		{
			string Xb6ZWdNtWMC = new string(string_4.Where(char.IsDigit).ToArray());
			if (double.TryParse(Xb6ZWdNtWMC, out var vWyZWpqWg3N))
			{
				return new FilteredElementCollector(GjfUUEciA6k).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => x.Name.Contains(Xb6ZWdNtWMC) || Math.Abs(x.XyyndMBU1Rg() * 304.8 - vWyZWpqWg3N) < 0.5);
			}
			return null;
		}
		return null;
	}

	private RebarHookType X5mUU29TmCB(string string_4)
	{
		if (!string.IsNullOrEmpty(string_4))
		{
			return new FilteredElementCollector(GjfUUEciA6k).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name == string_4 || x.Name.Contains(string_4));
		}
		return null;
	}

	private void KR2UUfNe9tT()
	{
		foreach (WallStirrupConfig LNgZ8sT7n3l in ((WallDetailModel)eofUU4aWKdg).StirrupList)
		{
			WallStory wallStory2 = ((WallDetailModel)eofUU4aWKdg).Stories.FirstOrDefault((WallStory s) => s.Index == LNgZ8sT7n3l.StoryIndex);
			if (wallStory2 == null || !(wallStory2.WallElement is Wall wall))
			{
				continue;
			}
			Element element = wall;
			RebarBarType rebarBarType = vvWUU0MLMTn(LNgZ8sT7n3l.CStirrupDiameter);
			if (rebarBarType == null)
			{
				continue;
			}
			RebarHookType rebarHookType = X5mUU29TmCB(LNgZ8sT7n3l.CStirrupHook);
			double sectionH = wallStory2.SectionH;
			double sectionB = wallStory2.SectionB;
			double clearHeight = wallStory2.ClearHeight;
			double cover = ((WallDetailModel)eofUU4aWKdg).Cover;
			double cStirrupSpacing = LNgZ8sT7n3l.CStirrupSpacing;
			_ = LNgZ8sT7n3l.CStirrupStart;
			List<Tuple<int, int>> list = wGTUUyFTcIp(LNgZ8sT7n3l.PickPosition);
			if (list.Count == 0)
			{
				continue;
			}
			WallMainRebarConfig wallMainRebarConfig2 = ((WallDetailModel)eofUU4aWKdg).MainRebarList.FirstOrDefault((WallMainRebarConfig r) => r.StoryIndex == LNgZ8sT7n3l.StoryIndex);
			if (wallMainRebarConfig2 == null)
			{
				continue;
			}
			_ = wallMainRebarConfig2.TotalQuantity;
			if (!(wall.Location is LocationCurve locationCurve))
			{
				continue;
			}
			XYZ xYZ = (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize();
			XYZ orientation = wall.Orientation;
			XYZ basePoint = wallStory2.BasePoint;
			double num = ((WallDetailModel)eofUU4aWKdg).StirrupOffset.UkxndTOb2wG();
			double num2 = basePoint.Z + num;
			double num3 = cover.UkxndTOb2wG();
			double num4 = cStirrupSpacing.UkxndTOb2wG();
			foreach (Tuple<int, int> item3 in list)
			{
				int item = item3.Item1;
				int item2 = item3.Item2;
				double num5 = zqLUUI6o8pn(item, wallMainRebarConfig2, cover, sectionH);
				double num6 = zqLUUI6o8pn(item2, wallMainRebarConfig2, cover, sectionH);
				double num7 = (num5 + num6) / 2.0;
				int endZoneQuantityX = wallMainRebarConfig2.EndZoneQuantityX;
				int centerQuantityX = wallMainRebarConfig2.CenterQuantityX;
				int num8 = (item - 1) / 2;
				string string_;
				if (num8 < endZoneQuantityX)
				{
					string_ = wallMainRebarConfig2.PrimaryDiameter;
				}
				else
				{
					string_ = ((num8 < endZoneQuantityX + centerQuantityX) ? wallMainRebarConfig2.SecondaryDiameter : wallMainRebarConfig2.PrimaryDiameter);
				}
				double num9 = nw8UUR7fOwM(string_);
				double num10 = (num7 + num9).UkxndTOb2wG();
				XYZ xYZ2 = basePoint + xYZ * num10 + orientation * (sectionB.UkxndTOb2wG() / 2.0 - num3);
				XYZ xYZ3 = basePoint + xYZ * num10 - orientation * (sectionB.UkxndTOb2wG() / 2.0 - num3);
				xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, num2);
				xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, num2);
				List<Curve> curves = new List<Curve> { Line.CreateBound(xYZ2, xYZ3) };
				try
				{
					Rebar rebar = RebarApiCompat.CreateFromCurves(GjfUUEciA6k, RebarStyle.StirrupTie, rebarBarType, rebarHookType, rebarHookType, element, XYZ.BasisZ, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar != null)
					{
						qbJUU85u40F(rebar, element, wallStory2.LevelName, -1, "ThepdaiClink");
						double num11 = basePoint.Z + clearHeight.UkxndTOb2wG() - num - num2;
						if (num11 > 0.0 && num4 > 0.0)
						{
							rebar.GetShapeDrivenAccessor()?.SetLayoutAsMaximumSpacing(num4, num11, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
						}
					}
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private double zqLUUI6o8pn(int int_0, WallMainRebarConfig wallMainRebarConfig_0, double double_6, double double_7)
	{
		int num = (int_0 - 1) / 2;
		if (wallMainRebarConfig_0.DistributionType != WallRebarDistributionType.Uniform)
		{
			List<double> list = new List<double>();
			double endZoneLength = wallMainRebarConfig_0.EndZoneLength;
			double num2 = 8.0;
			double num3 = nw8UUR7fOwM(wallMainRebarConfig_0.PrimaryDiameter);
			double num4 = double_6 + num2 + num3 / 2.0;
			double num5 = num3 / 2.0 + 4.0;
			int endZoneQuantityX = wallMainRebarConfig_0.EndZoneQuantityX;
			if (endZoneQuantityX > 0)
			{
				double num6 = num4;
				double num7 = endZoneLength - num5;
				double num8 = ((endZoneQuantityX <= 1) ? 0.0 : ((num7 - num6) / (double)(endZoneQuantityX - 1)));
				for (int i = 0; i < endZoneQuantityX; i++)
				{
					list.Add(num6 + (double)i * num8);
				}
			}
			int centerQuantityX = wallMainRebarConfig_0.CenterQuantityX;
			if (centerQuantityX > 0)
			{
				double num9 = endZoneLength;
				double num10 = (double_7 - endZoneLength - num9) / (double)(centerQuantityX + 1);
				for (int j = 1; j <= centerQuantityX; j++)
				{
					list.Add(num9 + (double)j * num10);
				}
			}
			int endZoneQuantityX2 = wallMainRebarConfig_0.EndZoneQuantityX;
			if (endZoneQuantityX2 > 0)
			{
				double num11 = double_7 - endZoneLength + num5;
				double num12 = double_7 - num4;
				double num13 = ((endZoneQuantityX2 <= 1) ? 0.0 : ((num12 - num11) / (double)(endZoneQuantityX2 - 1)));
				for (int k = 0; k < endZoneQuantityX2; k++)
				{
					list.Add(num11 + (double)k * num13);
				}
			}
			if (num < 0 || num >= list.Count)
			{
				return double_6;
			}
			return list[num];
		}
		double num14 = double_7 - 2.0 * double_6;
		int num15 = wallMainRebarConfig_0.TotalQuantity;
		if (num15 <= 0 && wallMainRebarConfig_0.PrimarySpacing > 0.0)
		{
			num15 = (int)Math.Floor(num14 / wallMainRebarConfig_0.PrimarySpacing) + 1;
		}
		if (num15 < 2)
		{
			num15 = 2;
		}
		double num16 = num14 / (double)(num15 - 1);
		return double_6 + (double)num * num16;
	}

	private List<Tuple<int, int>> wGTUUyFTcIp(string string_4)
	{
		List<Tuple<int, int>> list = new List<Tuple<int, int>>();
		if (!string.IsNullOrEmpty(string_4))
		{
			string[] array = string_4.Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Trim().Split(new char[3] { '-', ':', '>' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length == 2 && int.TryParse(array2[0].Trim(), out var result) && int.TryParse(array2[1].Trim(), out var result2))
				{
					list.Add(new Tuple<int, int>(result, result2));
				}
			}
			return list;
		}
		return list;
	}

	private double X7cUUS9oBZX(Wall wall_0, double double_6, double double_7)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)wall_0).get_BoundingBox((View)null);
			double num = boundingBoxXYZ?.Max.Z ?? (double_6 + double_7);
			double num2 = num - 2.0;
			double z = num + 2.0;
			double num3 = 1.0;
			XYZ minimumPoint = new XYZ(boundingBoxXYZ.Min.X - num3, boundingBoxXYZ.Min.Y - num3, num2);
			XYZ maximumPoint = new XYZ(boundingBoxXYZ.Max.X + num3, boundingBoxXYZ.Max.Y + num3, z);
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(minimumPoint, maximumPoint));
			ElementMulticategoryFilter filter2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_Floors
			});
			LogicalAndFilter filter3 = new LogicalAndFilter(filter, filter2);
			IList<Element> list = new FilteredElementCollector(GjfUUEciA6k).WherePasses(filter3).ToElements();
			double result = double.MinValue;
			double num4 = double.MaxValue;
			bool flag = false;
			foreach (Element item in list)
			{
				if (!(item.Id == wall_0.Id))
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null && !(boundingBoxXYZ2.Max.Z < num2) && boundingBoxXYZ2.Min.Z < num4)
					{
						num4 = boundingBoxXYZ2.Min.Z;
						result = boundingBoxXYZ2.Max.Z;
						flag = true;
					}
				}
			}
			if (flag)
			{
				return result;
			}
			return num;
		}
		catch
		{
			return double_6 + double_7;
		}
	}

	private double j5PUUWh2WBb(Wall wall_0, double double_6, double double_7, double double_8, double double_9)
	{
		try
		{
			double num = double_6 - 4.0;
			double num2 = double_6 + 2.0;
			BoundingBoxXYZ boundingBoxXYZ = ((Element)wall_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				if (double_8 >= double_9 * 0.95)
				{
					return double.MaxValue;
				}
				return double_7 + double_8;
			}
			double num3 = 1.0;
			XYZ minimumPoint = new XYZ(boundingBoxXYZ.Min.X - num3, boundingBoxXYZ.Min.Y - num3, num);
			XYZ maximumPoint = new XYZ(boundingBoxXYZ.Max.X + num3, boundingBoxXYZ.Max.Y + num3, num2);
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(minimumPoint, maximumPoint));
			ElementMulticategoryFilter filter2 = new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_Floors
			});
			LogicalAndFilter filter3 = new LogicalAndFilter(filter, filter2);
			IList<Element> list = new FilteredElementCollector(GjfUUEciA6k).WherePasses(filter3).ToElements();
			double num4 = double.MaxValue;
			bool flag = false;
			foreach (Element item in list)
			{
				if (!(item.Id == wall_0.Id))
				{
					BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 != null && !(boundingBoxXYZ2.Max.Z < num) && !(boundingBoxXYZ2.Min.Z > num2) && boundingBoxXYZ2.Min.Z < num4)
					{
						num4 = boundingBoxXYZ2.Min.Z;
						flag = true;
					}
				}
			}
			if (!flag)
			{
				if (double_8 >= double_9 * 0.99)
				{
					return double.MaxValue;
				}
				return double_7 + double_8;
			}
			return num4;
		}
		catch
		{
			if (double_8 >= double_9 * 0.99)
			{
				return double.MaxValue;
			}
			return double_7 + double_8;
		}
	}

	private void qbJUU85u40F(Rebar rebar_0, Element element_0, string string_4, int int_0 = -1, string string_5 = "")
	{
		if (rebar_0 == null || element_0 == null)
		{
			return;
		}
		try
		{
			if (EnableAutoPartition)
			{
				Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
				Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter != null && parameter2 != null && !parameter.IsReadOnly)
				{
					string value = parameter2.AsString();
					if (!string.IsNullOrEmpty(value))
					{
						parameter.Set(value);
					}
				}
			}
			if (!string.IsNullOrEmpty(string_5))
			{
				Parameter parameter3 = rebar_0.LookupParameter("@HT_RebarTag");
				if (parameter3 != null && !parameter3.IsReadOnly)
				{
					parameter3.Set(string_5);
				}
			}
			if (!string.IsNullOrEmpty(SelectedLevelParameter))
			{
				Parameter parameter4 = rebar_0.LookupParameter(SelectedLevelParameter);
				if (parameter4 != null && !parameter4.IsReadOnly)
				{
					parameter4.Set(string_4);
				}
			}
			if (!string.IsNullOrEmpty(SelectedQuantityParameter) && int_0 > 0)
			{
				Parameter parameter5 = rebar_0.LookupParameter(SelectedQuantityParameter);
				if (parameter5 != null && !parameter5.IsReadOnly)
				{
					int num = 1;
					if (element_0 != null && element_0.GroupId != ElementId.InvalidElementId)
					{
						try
						{
							if (GjfUUEciA6k.GetElement(element_0.GroupId) is Group { GroupType: not null } obj)
							{
								GroupType LLWZ8U6ixMQ = obj.GroupType;
								int num2 = (from Group g in new FilteredElementCollector(GjfUUEciA6k).OfClass(typeof(Group))
									where g.GroupType.Id == LLWZ8U6ixMQ.Id
									select g).Count();
								if (num2 > 1)
								{
									num = num2;
								}
							}
						}
						catch
						{
						}
					}
					int num3 = int_0 * num;
					if (parameter5.StorageType == StorageType.Integer)
					{
						parameter5.Set(num3);
					}
					else if (parameter5.StorageType != StorageType.String)
					{
						if (parameter5.StorageType == StorageType.Double)
						{
							parameter5.Set((double)num3);
						}
					}
					else
					{
						parameter5.Set(num3.ToString());
					}
				}
			}
			uvZUHYyN8YJ(rebar_0);
			mTaUHdOLUop(rebar_0);
		}
		catch (Exception)
		{
		}
	}

	static WallDetailingViewModel()
	{
		YZ4ULewFSYf = new Dictionary<string, Color>();
		TypULlqpODM = new Random();
	}

	[CompilerGenerated]
	private void Xj5UU5eqEtj(object object_5)
	{
		CurrentMode = object_5?.ToString();
	}

	[CompilerGenerated]
	private void U0fUUuSFaGc(object object_5)
	{
		CurrentStirrupMode = object_5?.ToString();
	}

	[CompilerGenerated]
	private void EvVUU15uOeP(object object_5)
	{
		ExecuteApply(object_5 as Window);
	}

	[CompilerGenerated]
	private void oxqUU7jpA7J(object object_5)
	{
		LGgUUlF5PLZ();
	}

	[CompilerGenerated]
	private void VomUUORruRX(object object_5)
	{
		XncUUMSSgmJ();
	}

	[CompilerGenerated]
	private void qQ3UUqLmqBK(object object_5)
	{
		MKDUUsCy0kH();
	}

	[CompilerGenerated]
	private void ho5UUgoY47W(object object_5)
	{
		bDoUHzyEbFn();
	}

	[CompilerGenerated]
	private bool SpoUUaGEUwM(WallStory wallStory_0)
	{
		return wallStory_0.Index == SelectedMainRebar.StoryIndex;
	}

	[CompilerGenerated]
	private bool SKTUUKOJ0LM(WallStory wallStory_0)
	{
		return wallStory_0.Index == SelectedStirrup.StoryIndex;
	}

	internal static bool G9OG4QwcpUcYqv3xxcQm()
	{
		return LOpeowwcdhx5vTGYtlqb == null;
	}
}

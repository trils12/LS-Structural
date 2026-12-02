using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Utils;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.Floor.Shaft;

public class ShaftOpeningViewModel : INotifyPropertyChanged
{
	private readonly UIDocument rgMHMAsKU6u;

	private readonly Document IU5HMF8NODg;

	private SymbolicLineStyleOption G3RHMYILEoK;

	private ObservableCollection<SymbolicLineStyleOption> iWJHMdg3YiV = new ObservableCollection<SymbolicLineStyleOption>();

	private ObservableCollection<Level> Us8HMpKPmeB = new ObservableCollection<Level>();

	private Level g43HMtBPnge;

	private Level QWwHMzxtu8W;

	private double qVEH9Vj6Tin;

	private double BF7H9nKo9re;

	private bool YHyH9s0LfCP = true;

	private bool fifH9H234Nj = true;

	private bool cUDH9UkQI2C = true;

	private bool sx1H9LpypPR = true;

	private double r5DH9CfqjUy = 500.0;

	private ObservableCollection<OpeningFamilyOption> C4HH9iwFaSw = new ObservableCollection<OpeningFamilyOption>();

	private OpeningFamilyOption rD7H9eS0ZRu;

	[CompilerGenerated]
	private readonly ICommand aswH9lLBdnb;

	[CompilerGenerated]
	private readonly ICommand cBfH9Mc5Fep;

	[CompilerGenerated]
	private readonly ICommand o6KH999c7Kd;

	[CompilerGenerated]
	private readonly ICommand ATUH9x4M4Z7;

	[CompilerGenerated]
	private bool VK1H9myvb56;

	[CompilerGenerated]
	private bool zYbH9jrVVh5;

	[CompilerGenerated]
	private bool bqvH9NJtGAS;

	private readonly List<Element> Vt7H9cIiGaD;

	[CompilerGenerated]
	private Action qY1H9Thm8vv;

	internal static object hnW70RwmJUDmf2064oNV;

	public ObservableCollection<Level> Levels
	{
		get
		{
			return Us8HMpKPmeB;
		}
		set
		{
			Us8HMpKPmeB = value;
			HVsHMKvUvQX("Levels");
		}
	}

	public Level SelectedTopLevel
	{
		get
		{
			return g43HMtBPnge;
		}
		set
		{
			g43HMtBPnge = value;
			HVsHMKvUvQX("SelectedTopLevel");
		}
	}

	public Level SelectedBottomLevel
	{
		get
		{
			return QWwHMzxtu8W;
		}
		set
		{
			QWwHMzxtu8W = value;
			HVsHMKvUvQX("SelectedBottomLevel");
		}
	}

	public double TopOffset
	{
		get
		{
			return qVEH9Vj6Tin;
		}
		set
		{
			qVEH9Vj6Tin = value;
			HVsHMKvUvQX("TopOffset");
		}
	}

	public double BottomOffset
	{
		get
		{
			return BF7H9nKo9re;
		}
		set
		{
			BF7H9nKo9re = value;
			HVsHMKvUvQX("BottomOffset");
		}
	}

	public SymbolicLineStyleOption SelectedSymbolicLine
	{
		get
		{
			return G3RHMYILEoK;
		}
		set
		{
			if (G3RHMYILEoK != value)
			{
				G3RHMYILEoK = value;
				HVsHMKvUvQX("SelectedSymbolicLine");
			}
		}
	}

	public ObservableCollection<SymbolicLineStyleOption> SymbolicLines
	{
		get
		{
			return iWJHMdg3YiV;
		}
		set
		{
			if (iWJHMdg3YiV != value)
			{
				iWJHMdg3YiV = value;
				HVsHMKvUvQX("SymbolicLines");
			}
		}
	}

	public bool DrawDiagonals
	{
		get
		{
			return YHyH9s0LfCP;
		}
		set
		{
			YHyH9s0LfCP = value;
			HVsHMKvUvQX("DrawDiagonals");
		}
	}

	public bool UseDetailLines
	{
		get
		{
			return fifH9H234Nj;
		}
		set
		{
			if (fifH9H234Nj != value)
			{
				fifH9H234Nj = value;
				HVsHMKvUvQX("UseDetailLines");
				HVsHMKvUvQX("UseModelLines");
			}
		}
	}

	public bool UseModelLines
	{
		get
		{
			return !fifH9H234Nj;
		}
		set
		{
			if (fifH9H234Nj == value)
			{
				fifH9H234Nj = !value;
				HVsHMKvUvQX("UseDetailLines");
				HVsHMKvUvQX("UseModelLines");
			}
		}
	}

	public bool IsShaftMode
	{
		get
		{
			return cUDH9UkQI2C;
		}
		set
		{
			if (cUDH9UkQI2C != value)
			{
				cUDH9UkQI2C = value;
				HVsHMKvUvQX("IsShaftMode");
				HVsHMKvUvQX("IsFamilyMode");
			}
		}
	}

	public bool IsFamilyMode
	{
		get
		{
			return !cUDH9UkQI2C;
		}
		set
		{
			if (cUDH9UkQI2C == value)
			{
				cUDH9UkQI2C = !value;
				HVsHMKvUvQX("IsShaftMode");
				HVsHMKvUvQX("IsFamilyMode");
			}
		}
	}

	public bool AutoGroup
	{
		get
		{
			return sx1H9LpypPR;
		}
		set
		{
			if (sx1H9LpypPR != value)
			{
				sx1H9LpypPR = value;
				HVsHMKvUvQX("AutoGroup");
			}
		}
	}

	public double CutDepth
	{
		get
		{
			return r5DH9CfqjUy;
		}
		set
		{
			if (r5DH9CfqjUy != value)
			{
				r5DH9CfqjUy = value;
				HVsHMKvUvQX("CutDepth");
			}
		}
	}

	public ObservableCollection<OpeningFamilyOption> OpeningFamilies
	{
		get
		{
			return C4HH9iwFaSw;
		}
		set
		{
			C4HH9iwFaSw = value;
			HVsHMKvUvQX("OpeningFamilies");
		}
	}

	public OpeningFamilyOption SelectedOpeningFamily
	{
		get
		{
			return rD7H9eS0ZRu;
		}
		set
		{
			rD7H9eS0ZRu = value;
			HVsHMKvUvQX("SelectedOpeningFamily");
		}
	}

	public ICommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return aswH9lLBdnb;
		}
	}

	public ICommand PickTwoPointsCommand
	{
		[CompilerGenerated]
		get
		{
			return cBfH9Mc5Fep;
		}
	}

	public ICommand ScanElementsCommand
	{
		[CompilerGenerated]
		get
		{
			return o6KH999c7Kd;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return ATUH9x4M4Z7;
		}
	}

	public bool IsCreateClicked
	{
		[CompilerGenerated]
		get
		{
			return VK1H9myvb56;
		}
		[CompilerGenerated]
		private set
		{
			VK1H9myvb56 = value;
		}
	}

	public bool IsPickTwoPointsClicked
	{
		[CompilerGenerated]
		get
		{
			return zYbH9jrVVh5;
		}
		[CompilerGenerated]
		private set
		{
			zYbH9jrVVh5 = value;
		}
	}

	public bool IsScanElementsClicked
	{
		[CompilerGenerated]
		get
		{
			return bqvH9NJtGAS;
		}
		[CompilerGenerated]
		private set
		{
			bqvH9NJtGAS = value;
		}
	}

	public event Action RequestClose
	{
		[CompilerGenerated]
		add
		{
			Action action = qY1H9Thm8vv;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref qY1H9Thm8vv, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = qY1H9Thm8vv;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref qY1H9Thm8vv, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ShaftOpeningViewModel(UIDocument uidocument_1, List<Element> list_1 = null)
	{
		rgMHMAsKU6u = uidocument_1;
		IU5HMF8NODg = uidocument_1.Document;
		Vt7H9cIiGaD = list_1;
		aswH9lLBdnb = new BeamRelayCommand((object object_1) =>
		{
			Q8yHMqW0hup();
		});
		cBfH9Mc5Fep = new BeamRelayCommand((object object_1) =>
		{
			Q8yHMqW0hup();
		});
		o6KH999c7Kd = new BeamRelayCommand((object object_1) =>
		{
			FcXHMgFfj95();
		});
		ATUH9x4M4Z7 = new BeamRelayCommand((object object_1) =>
		{
			Cancel();
		});
		QpvHMO8tPiC();
		hoxHM5P3HN6();
		U3sHM7PIetd();
		vHKHMu4uApH();
	}

	private void hoxHM5P3HN6()
	{
		List<OpeningFamilyOption> list = new List<OpeningFamilyOption>();
		try
		{
			foreach (FamilySymbol item in (from s in new FilteredElementCollector(IU5HMF8NODg).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().Where((FamilySymbol s) =>
				{
					if (s.Category == null)
					{
						return false;
					}
					return s.Category.Id.bqynAg4Pog4() == -2000151 || s.Category.Id.bqynAg4Pog4() == -2001320 || s.Category.Id.bqynAg4Pog4() == -2000032;
				})
					.Where((FamilySymbol s) =>
					{
						if (s.FamilyName != null && (s.FamilyName.IndexOf("Opening", StringComparison.OrdinalIgnoreCase) >= 0 || s.FamilyName.IndexOf("LoMo", StringComparison.OrdinalIgnoreCase) >= 0 || s.FamilyName.IndexOf("Shaft", StringComparison.OrdinalIgnoreCase) >= 0))
						{
							return true;
						}
						if (s.Name == null)
						{
							return false;
						}
						return s.Name.IndexOf("Opening", StringComparison.OrdinalIgnoreCase) >= 0 || s.Name.IndexOf("LoMo", StringComparison.OrdinalIgnoreCase) >= 0;
					})
				orderby s.FamilyName, s.Name
				select s).ToList())
			{
				list.Add(new OpeningFamilyOption
				{
					Id = item.Id,
					Name = item.FamilyName + " : " + item.Name,
					Symbol = item
				});
			}
		}
		catch
		{
		}
		OpeningFamilies = new ObservableCollection<OpeningFamilyOption>(list);
		if (OpeningFamilies.Count > 0)
		{
			SelectedOpeningFamily = OpeningFamilies[0];
		}
	}

	private void vHKHMu4uApH()
	{
		try
		{
			AppSettings ExXZijqwEnN = AppSettings.Load();
			if (ExXZijqwEnN.ShaftTopOffset != 0.0)
			{
				TopOffset = ExXZijqwEnN.ShaftTopOffset;
			}
			if (ExXZijqwEnN.ShaftBottomOffset != 0.0)
			{
				BottomOffset = ExXZijqwEnN.ShaftBottomOffset;
			}
			DrawDiagonals = ExXZijqwEnN.ShaftDrawDiagonal;
			UseDetailLines = ExXZijqwEnN.ShaftUseDetailLine;
			IsShaftMode = !ExXZijqwEnN.ShaftIsFamilyMode;
			AutoGroup = ExXZijqwEnN.ShaftAutoGroup;
			if (!(ExXZijqwEnN.ShaftCutDepth <= 0.0))
			{
				CutDepth = ExXZijqwEnN.ShaftCutDepth;
			}
			string GIXZimPkovS = ExXZijqwEnN.ShaftSymbolicLine;
			if (!string.IsNullOrEmpty(GIXZimPkovS))
			{
				SymbolicLineStyleOption symbolicLineStyleOption2 = SymbolicLines.FirstOrDefault((SymbolicLineStyleOption x) => x.Name == GIXZimPkovS);
				if (symbolicLineStyleOption2 != null)
				{
					SelectedSymbolicLine = symbolicLineStyleOption2;
				}
			}
			if (!string.IsNullOrEmpty(ExXZijqwEnN.ShaftFamilyName) && OpeningFamilies.Count > 0)
			{
				OpeningFamilyOption q1FQvhH9Jqx18krf2dg2 = OpeningFamilies.FirstOrDefault((OpeningFamilyOption x) => x.Name.IndexOf(ExXZijqwEnN.ShaftFamilyName, StringComparison.OrdinalIgnoreCase) >= 0);
				if (q1FQvhH9Jqx18krf2dg2 != null)
				{
					SelectedOpeningFamily = q1FQvhH9Jqx18krf2dg2;
				}
			}
		}
		catch
		{
		}
	}

	private void K9xHM14KxOq()
	{
		try
		{
			AppSettings appSettings = AppSettings.Load();
			appSettings.ShaftTopOffset = TopOffset;
			appSettings.ShaftBottomOffset = BottomOffset;
			appSettings.ShaftDrawDiagonal = DrawDiagonals;
			appSettings.ShaftUseDetailLine = UseDetailLines;
			appSettings.ShaftIsFamilyMode = IsFamilyMode;
			appSettings.ShaftAutoGroup = AutoGroup;
			appSettings.ShaftCutDepth = CutDepth;
			if (SelectedSymbolicLine != null)
			{
				appSettings.ShaftSymbolicLine = SelectedSymbolicLine.Name;
			}
			if (SelectedOpeningFamily != null)
			{
				appSettings.ShaftFamilyName = SelectedOpeningFamily.Name;
			}
			appSettings.Save();
		}
		catch
		{
		}
	}

	private void U3sHM7PIetd()
	{
		List<Level> list = (from Level l in new FilteredElementCollector(IU5HMF8NODg).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		Levels = new ObservableCollection<Level>(list);
		Level nMwZic4PIvN = IU5HMF8NODg.ActiveView.GenLevel;
		if (nMwZic4PIvN == null && Vt7H9cIiGaD != null && Vt7H9cIiGaD.Any())
		{
			ElementId levelId = Vt7H9cIiGaD.First().LevelId;
			if (levelId != ElementId.InvalidElementId)
			{
				nMwZic4PIvN = IU5HMF8NODg.GetElement(levelId) as Level;
			}
		}
		if (nMwZic4PIvN != null)
		{
			SelectedBottomLevel = nMwZic4PIvN;
			int num = list.FindIndex((Level l) => l.Id == nMwZic4PIvN.Id);
			if (num < 0 || num >= list.Count - 1)
			{
				SelectedTopLevel = nMwZic4PIvN;
				if (TopOffset == 0.0)
				{
					TopOffset = 3000.0;
				}
			}
			else
			{
				SelectedTopLevel = list[num + 1];
			}
		}
		else if (list.Any())
		{
			SelectedBottomLevel = list.FirstOrDefault();
			SelectedTopLevel = list.LastOrDefault();
		}
	}

	private void QpvHMO8tPiC()
	{
		Category category = IU5HMF8NODg.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category != null)
		{
			foreach (Category subCategory in category.SubCategories)
			{
				SymbolicLines.Add(new SymbolicLineStyleOption(subCategory.Name, subCategory));
			}
		}
		SelectedSymbolicLine = SymbolicLines.FirstOrDefault((SymbolicLineStyleOption x) => x.Name == "Thin Lines") ?? SymbolicLines.FirstOrDefault();
	}

	private void Q8yHMqW0hup()
	{
		K9xHM14KxOq();
		IsCreateClicked = true;
		IsPickTwoPointsClicked = true;
		lSBHMaJKjY3();
	}

	private void FcXHMgFfj95()
	{
		K9xHM14KxOq();
		IsCreateClicked = true;
		IsScanElementsClicked = true;
		lSBHMaJKjY3();
	}

	private void Cancel()
	{
		IsCreateClicked = false;
		IsPickTwoPointsClicked = false;
		IsScanElementsClicked = false;
		lSBHMaJKjY3();
	}

	private void lSBHMaJKjY3()
	{
		qY1H9Thm8vv?.Invoke();
	}

	protected void HVsHMKvUvQX(string string_0)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_0));
	}

	[CompilerGenerated]
	private void INPHMEo0CqF(object object_1)
	{
		Q8yHMqW0hup();
	}

	[CompilerGenerated]
	private void e7iHM42v1kF(object object_1)
	{
		Q8yHMqW0hup();
	}

	[CompilerGenerated]
	private void zUeHMoWrI4k(object object_1)
	{
		FcXHMgFfj95();
	}

	[CompilerGenerated]
	private void n1yHMktHKBl(object object_1)
	{
		Cancel();
	}

	internal static bool rdkclJwmDHtJmZHln5Nl()
	{
		return hnW70RwmJUDmf2064oNV == null;
	}
}

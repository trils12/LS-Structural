using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.PileNumber;

using Parameter = Autodesk.Revit.DB.Parameter;

public class PileNumberViewModel : ObservableObject
{
	private Document DJJUwU9Zu3O;

	private List<Element> acjUwLdhIkY;

	private string iruUwC7jV91;

	private int UdAUwiDDWJR;

	private double NemUwe5jdF6;

	private bool gZxUwlgjBAK;

	private string Ym8UwMqh0Ru;

	[CompilerGenerated]
	private readonly ObservableCollection<string> WDVUw9tnIF9;

	[CompilerGenerated]
	private readonly ObservableCollection<PileTypeItem> sCLUwxIwmv3;

	[CompilerGenerated]
	private readonly ObservableCollection<PileNumberPreviewItem> UYtUwmoPKP2;

	[CompilerGenerated]
	private readonly ICommand mnuUwjEI8eR;

	[CompilerGenerated]
	private readonly ICommand ElDUwNAgYZ6;

	[CompilerGenerated]
	private Action oWkUwcMdtQQ;

	[CompilerGenerated]
	private bool iXhUwTYa1kS;

	private static object GTbEkuwvIuVJuKe6kutc;

	public string NameFormat
	{
		get
		{
			return iruUwC7jV91;
		}
		set
		{
			if (iruUwC7jV91 != value)
			{
				iruUwC7jV91 = value;
				OnPropertyChanged("NameFormat");
				M4VUwnN4H6u();
			}
		}
	}

	public int StartNumber
	{
		get
		{
			return UdAUwiDDWJR;
		}
		set
		{
			if (UdAUwiDDWJR != value)
			{
				UdAUwiDDWJR = value;
				OnPropertyChanged("StartNumber");
				M4VUwnN4H6u();
			}
		}
	}

	public double RowTolerance
	{
		get
		{
			return NemUwe5jdF6;
		}
		set
		{
			if (NemUwe5jdF6 != value)
			{
				NemUwe5jdF6 = value;
				OnPropertyChanged("RowTolerance");
				M4VUwnN4H6u();
			}
		}
	}

	public bool IsContinuousNumbering
	{
		get
		{
			return gZxUwlgjBAK;
		}
		set
		{
			if (gZxUwlgjBAK != value)
			{
				gZxUwlgjBAK = value;
				OnPropertyChanged("IsContinuousNumbering");
				M4VUwnN4H6u();
			}
		}
	}

	public string SelectedParameter
	{
		get
		{
			return Ym8UwMqh0Ru;
		}
		set
		{
			if (Ym8UwMqh0Ru != value)
			{
				Ym8UwMqh0Ru = value;
				OnPropertyChanged("SelectedParameter");
				M4VUwnN4H6u();
			}
		}
	}

	public ObservableCollection<string> TargetParameters
	{
		[CompilerGenerated]
		get
		{
			return WDVUw9tnIF9;
		}
	}

	public ObservableCollection<PileTypeItem> TypeItems
	{
		[CompilerGenerated]
		get
		{
			return sCLUwxIwmv3;
		}
	}

	public ObservableCollection<PileNumberPreviewItem> Previews
	{
		[CompilerGenerated]
		get
		{
			return UYtUwmoPKP2;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return mnuUwjEI8eR;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return ElDUwNAgYZ6;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return oWkUwcMdtQQ;
		}
		[CompilerGenerated]
		set
		{
			oWkUwcMdtQQ = value;
		}
	}

	public bool DialogResult
	{
		[CompilerGenerated]
		get
		{
			return iXhUwTYa1kS;
		}
		[CompilerGenerated]
		private set
		{
			iXhUwTYa1kS = value;
		}
	}

	public PileNumberViewModel(Document document_1, List<Element> list_0)
	{
		DJJUwU9Zu3O = document_1;
		acjUwLdhIkY = list_0;
		UYtUwmoPKP2 = new ObservableCollection<PileNumberPreviewItem>();
		sCLUwxIwmv3 = new ObservableCollection<PileTypeItem>();
		WDVUw9tnIF9 = new ObservableCollection<string>();
		mnuUwjEI8eR = new PileNumberRelayCommand(ExecuteApply);
		ElDUwNAgYZ6 = new PileNumberRelayCommand(mwUUwstrwRg);
		NameFormat = "P{N}";
		StartNumber = 1;
		RowTolerance = 100.0;
		IsContinuousNumbering = true;
		foreach (PileTypeItem item in PileNumberService.mdDUw5F6vab(DJJUwU9Zu3O, acjUwLdhIkY))
		{
			item.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "IsPile" || e.PropertyName == "IsCap" || e.PropertyName == "IsIgnored")
				{
					M4VUwnN4H6u();
					eUpUwVfn10X();
				}
			};
			TypeItems.Add(item);
		}
		eUpUwVfn10X();
		M4VUwnN4H6u();
	}

	private void eUpUwVfn10X()
	{
		string selectedParameter = SelectedParameter;
		TargetParameters.Clear();
		TargetParameters.Add("Mark");
		TargetParameters.Add("Comments");
		HashSet<ElementId> hashSet = (from t in TypeItems
			where t.IsPile
			select t.Id).ToHashSet();
		Element element = null;
		foreach (Element item in acjUwLdhIkY)
		{
			if (hashSet.Contains(item.GetTypeId()))
			{
				element = item;
				break;
			}
			if (item is FamilyInstance familyInstance)
			{
				foreach (ElementId subComponentId in familyInstance.GetSubComponentIds())
				{
					Element element2 = DJJUwU9Zu3O.GetElement(subComponentId);
					if (element2 != null && hashSet.Contains(element2.GetTypeId()))
					{
						element = element2;
						break;
					}
				}
			}
			if (element != null)
			{
				break;
			}
		}
		if (element != null)
		{
			foreach (Parameter parameter in element.Parameters)
			{
				if (parameter.StorageType == StorageType.String && !parameter.IsReadOnly)
				{
					string name = parameter.Definition.Name;
					if (!TargetParameters.Contains(name))
					{
						TargetParameters.Add(name);
					}
				}
			}
		}
		if (string.IsNullOrEmpty(selectedParameter) || !TargetParameters.Contains(selectedParameter))
		{
			SelectedParameter = ((!TargetParameters.Contains("Mark")) ? (TargetParameters.FirstOrDefault() ?? "") : "Mark");
		}
		else
		{
			SelectedParameter = selectedParameter;
		}
	}

	private void M4VUwnN4H6u()
	{
		List<PileNumberPreviewItem> list = new PileNumberService(DJJUwU9Zu3O, acjUwLdhIkY, this).xVgUw1yArAN();
		Previews.Clear();
		foreach (PileNumberPreviewItem item in list)
		{
			Previews.Add(item);
		}
	}

	private void ExecuteApply(object obj)
	{
		DialogResult = true;
		CloseAction?.Invoke();
	}

	private void mwUUwstrwRg(object object_2)
	{
		DialogResult = false;
		CloseAction?.Invoke();
	}

	[CompilerGenerated]
	private void PlJUwH1xQMc(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsPile" || e.PropertyName == "IsCap" || e.PropertyName == "IsIgnored")
		{
			M4VUwnN4H6u();
			eUpUwVfn10X();
		}
	}

	internal static bool OZye6vwvy5Wn0tXeFuZg()
	{
		return GTbEkuwvIuVJuKe6kutc == null;
	}
}

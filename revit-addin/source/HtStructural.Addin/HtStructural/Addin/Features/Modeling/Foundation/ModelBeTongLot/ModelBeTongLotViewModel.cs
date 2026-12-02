using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.Foundation.ModelBeTongLot;

public class ModelBeTongLotViewModel : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string Wbye0eIGUSn = "";

	private readonly Document XTfe0lWnWhG;

	private List<LeanConcreteFootprint> nI9e0MlcERd;

	[CompilerGenerated]
	private ObservableCollection<LeanConcreteSectionGroup> kUUe09f8l7V = new ObservableCollection<LeanConcreteSectionGroup>();

	[CompilerGenerated]
	private ObservableCollection<FloorType> Gfhe0xaHOlr;

	private FloorType WS0e0mCoY2m;

	private double oJoe0jI6VTd = 100.0;

	private bool cfse0NcUWxD = true;

	private bool nlxe0cvDvpu = true;

	private double LG1e0TOT0mP = 800.0;

	[CompilerGenerated]
	private readonly ICommand lmDe03Purba;

	private bool u4Xe0ZmIjQm = true;

	[CompilerGenerated]
	private readonly ICommand NNne0Pdf89r;

	[CompilerGenerated]
	private readonly ICommand INne0RbbFoG;

	[CompilerGenerated]
	private readonly ICommand Ri7e0J9nRsH;

	[CompilerGenerated]
	private Action iTSe0D6eM8h;

	[CompilerGenerated]
	private List<Element> mU1e0bmVlfm = new List<Element>();

	private bool bXEe0v4Jhmu;

	internal static object w2cwnDQN8GyZ631t64bI;

	public string ActionRequest
	{
		[CompilerGenerated]
		get
		{
			return Wbye0eIGUSn;
		}
		[CompilerGenerated]
		set
		{
			Wbye0eIGUSn = value;
		}
	}

	public Document Doc => XTfe0lWnWhG;

	public List<LeanConcreteFootprint> Footprints
	{
		get
		{
			return nI9e0MlcERd;
		}
		set
		{
			nI9e0MlcERd = value;
			RGteXA5kHe9("Footprints");
		}
	}

	public ObservableCollection<LeanConcreteSectionGroup> TargetSections
	{
		[CompilerGenerated]
		get
		{
			return kUUe09f8l7V;
		}
		[CompilerGenerated]
		set
		{
			kUUe09f8l7V = value;
		}
	}

	public ObservableCollection<FloorType> FloorTypes
	{
		[CompilerGenerated]
		get
		{
			return Gfhe0xaHOlr;
		}
		[CompilerGenerated]
		set
		{
			Gfhe0xaHOlr = value;
		}
	}

	public FloorType SelectedFloorType
	{
		get
		{
			return WS0e0mCoY2m;
		}
		set
		{
			WS0e0mCoY2m = value;
			RGteXA5kHe9("SelectedFloorType");
		}
	}

	public double OffsetValue
	{
		get
		{
			return oJoe0jI6VTd;
		}
		set
		{
			oJoe0jI6VTd = value;
			RGteXA5kHe9("OffsetValue");
		}
	}

	public bool IsPickBeamAllowed
	{
		get
		{
			return cfse0NcUWxD;
		}
		set
		{
			cfse0NcUWxD = value;
			RGteXA5kHe9("IsPickBeamAllowed");
		}
	}

	public bool IsPickFoundationAllowed
	{
		get
		{
			return nlxe0cvDvpu;
		}
		set
		{
			nlxe0cvDvpu = value;
			RGteXA5kHe9("IsPickFoundationAllowed");
		}
	}

	public double AutoTrimThreshold
	{
		get
		{
			return LG1e0TOT0mP;
		}
		set
		{
			LG1e0TOT0mP = value;
			RGteXA5kHe9("AutoTrimThreshold");
		}
	}

	public ICommand AutoTrimCommand
	{
		[CompilerGenerated]
		get
		{
			return lmDe03Purba;
		}
	}

	public bool IsPickGridAllowed
	{
		get
		{
			return u4Xe0ZmIjQm;
		}
		set
		{
			u4Xe0ZmIjQm = value;
			RGteXA5kHe9("IsPickGridAllowed");
		}
	}

	public ICommand PickObjectsCommand
	{
		[CompilerGenerated]
		get
		{
			return NNne0Pdf89r;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return INne0RbbFoG;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return Ri7e0J9nRsH;
		}
	}

	public List<Element> RawSelectedElements
	{
		[CompilerGenerated]
		get
		{
			return mU1e0bmVlfm;
		}
		[CompilerGenerated]
		private set
		{
			mU1e0bmVlfm = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public event Action RequestClose
	{
		[CompilerGenerated]
		add
		{
			Action action = iTSe0D6eM8h;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref iTSe0D6eM8h, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = iTSe0D6eM8h;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref iTSe0D6eM8h, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected void RGteXA5kHe9(string string_1 = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	private void bdGeXFFJvsu()
	{
		if (Footprints == null)
		{
			return;
		}
		foreach (LeanConcreteFootprint footprint in Footprints)
		{
			bool flag = false;
			if (footprint.ElementId != ElementId.InvalidElementId)
			{
				Element element = XTfe0lWnWhG.GetElement(footprint.ElementId);
				if (element != null && element.Category != null && element.Category.Id.bqynAg4Pog4() == -2001300)
				{
					flag = true;
				}
			}
			foreach (FootprintEdge edge in footprint.Edges)
			{
				if (!(edge.RevitCurve == null))
				{
					if (!flag)
					{
						double num = UnitUtils.ConvertFromInternalUnits(edge.RevitCurve.Length, UnitTypeId.Millimeters);
						edge.IsOffsetAllowed = num > LG1e0TOT0mP;
					}
					else
					{
						edge.IsOffsetAllowed = true;
					}
				}
			}
		}
		RGteXA5kHe9("TriggerCanvasRedraw");
	}

	public void K6JeXYeplfV(List<Element> list_2)
	{
		RawSelectedElements = list_2;
		wmme0Vxv338();
		FDoeXdLju4L();
	}

	public void FDoeXdLju4L()
	{
		List<Element> list = new List<Element>();
		foreach (Element rawSelectedElement in RawSelectedElements)
		{
			object obj;
			if (rawSelectedElement != null)
			{
				obj = rawSelectedElement.GetTypeId();
				if (obj != null)
				{
					goto IL_0035;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_0035;
			IL_0065:
			object obj2;
			string rm3JinUmDrg = (string)obj2;
			LeanConcreteSectionGroup leanConcreteSectionGroup = TargetSections.FirstOrDefault((LeanConcreteSectionGroup x) => x.SectionName == rm3JinUmDrg);
			if (leanConcreteSectionGroup == null || !leanConcreteSectionGroup.IsSelected)
			{
				if (leanConcreteSectionGroup == null)
				{
					list.Add(rawSelectedElement);
				}
			}
			else
			{
				list.Add(rawSelectedElement);
			}
			continue;
			IL_0035:
			ElementId elementId = (ElementId)obj;
			ElementType elementType = ((!(elementId != ElementId.InvalidElementId)) ? null : (XTfe0lWnWhG.GetElement(elementId) as ElementType));
			if (elementType != null)
			{
				obj2 = elementType.Name;
			}
			else
			{
				if (rawSelectedElement == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = rawSelectedElement.Name;
					if (obj2 != null)
					{
						goto IL_0065;
					}
				}
				obj2 = "Vô danh";
			}
			goto IL_0065;
		}
		LeanConcreteCreator leanConcreteCreator2 = new LeanConcreteCreator();
		Footprints = leanConcreteCreator2.FV8eXfkG182(list);
		if (Footprints.Any())
		{
			bdGeXFFJvsu();
		}
		RGteXA5kHe9("TriggerCanvasRedraw");
	}

	public ModelBeTongLotViewModel(Document document_1, List<LeanConcreteFootprint> list_2)
	{
		XTfe0lWnWhG = document_1;
		Footprints = list_2;
		List<FloorType> list = (from FloorType f in new FilteredElementCollector(XTfe0lWnWhG).OfClass(typeof(FloorType))
			orderby f.Name
			select f).ToList();
		FloorTypes = new ObservableCollection<FloorType>(list);
		SelectedFloorType = FloorTypes.FirstOrDefault();
		INne0RbbFoG = new RelayCommand((object object_1) =>
		{
			LY0eXzCwLUo();
			ExecuteApply();
		});
		Ri7e0J9nRsH = new RelayCommand((object object_1) =>
		{
			LY0eXzCwLUo();
			ActionRequest = "Cancel";
			iTSe0D6eM8h?.Invoke();
		});
		lmDe03Purba = new RelayCommand((object object_1) =>
		{
			bdGeXFFJvsu();
		});
		NNne0Pdf89r = new RelayCommand((object object_1) =>
		{
			LY0eXzCwLUo();
			ActionRequest = "PickObjects";
			iTSe0D6eM8h?.Invoke();
		});
		cRXeXtCiGBd();
	}

	private string kUyeXpYmVPu()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "ModelBeTongLotSettings.json");
	}

	private void cRXeXtCiGBd()
	{
		try
		{
			string path = kUyeXpYmVPu();
			if (!File.Exists(path))
			{
				return;
			}
			string string_ = File.ReadAllText(path, Encoding.UTF8);
			ModelBeTongLotSettings jWJJiHlOBiU = JsonSerializerHelper.cGBnYC0I6N9<ModelBeTongLotSettings>(string_);
			if (jWJJiHlOBiU != null)
			{
				OffsetValue = jWJJiHlOBiU.OffsetValue;
				AutoTrimThreshold = jWJJiHlOBiU.AutoTrimThreshold;
				IsPickBeamAllowed = jWJJiHlOBiU.IsPickBeamAllowed;
				IsPickFoundationAllowed = jWJJiHlOBiU.IsPickFoundationAllowed;
				IsPickGridAllowed = jWJJiHlOBiU.IsPickGridAllowed;
				FloorType floorType = FloorTypes.FirstOrDefault((FloorType x) => x.Name == jWJJiHlOBiU.SelectedFloorTypeName);
				if (floorType != null)
				{
					SelectedFloorType = floorType;
				}
			}
		}
		catch
		{
		}
	}

	public void LY0eXzCwLUo()
	{
		try
		{
			string contents = JsonSerializerHelper.McUnYeWLV6q(new ModelBeTongLotSettings
			{
				OffsetValue = OffsetValue,
				AutoTrimThreshold = AutoTrimThreshold,
				IsPickBeamAllowed = IsPickBeamAllowed,
				IsPickFoundationAllowed = IsPickFoundationAllowed,
				IsPickGridAllowed = IsPickGridAllowed,
				SelectedFloorTypeName = SelectedFloorType?.Name
			});
			File.WriteAllText(kUyeXpYmVPu(), contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	private void ExecuteApply()
	{
		LeanConcreteCreator leanConcreteCreator2 = new LeanConcreteCreator();
		ElementId elementId = SelectedFloorType?.Id;
		ElementId elementId2 = ElementId.InvalidElementId;
		if (Footprints != null && Footprints.Any())
		{
			Element element = XTfe0lWnWhG.GetElement(Footprints.First().ElementId);
			if (element != null)
			{
				elementId2 = element.LevelId;
			}
		}
		if (elementId2 == ElementId.InvalidElementId)
		{
			elementId2 = new FilteredElementCollector(XTfe0lWnWhG).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault()?.Id;
		}
		if (elementId != null && elementId2 != null && Footprints != null && Footprints.Any())
		{
			List<LeanConcreteFootprint> list = Footprints.Where((LeanConcreteFootprint f) => f.IsActive).ToList();
			if (list.Any())
			{
				leanConcreteCreator2.nKceXuBK57k(XTfe0lWnWhG, OffsetValue, list, elementId, elementId2);
			}
		}
		ActionRequest = "Apply";
		iTSe0D6eM8h?.Invoke();
	}

	private void wmme0Vxv338()
	{
		TargetSections.Clear();
		if (RawSelectedElements == null || !RawSelectedElements.Any())
		{
			return;
		}
		foreach (var item in (from g in RawSelectedElements.GroupBy((Element element_0) =>
			{
				object obj;
				if (element_0 != null)
				{
					obj = element_0.GetTypeId();
					if (obj != null)
					{
						goto IL_000f;
					}
				}
				else
				{
					obj = null;
				}
				obj = ElementId.InvalidElementId;
				goto IL_000f;
				IL_00c7:
				string category;
				object obj2;
				return new
				{
					Category = category,
					SectionName = (string)obj2
				};
				IL_0043:
				object obj3;
				string text = (string)obj3;
				switch (text)
				{
				case "Structural Framing":
					text = "Dầm";
					break;
				case "Structural Foundations":
					text = "Móng";
					break;
				case "Floors":
					text = "Sàn Móng";
					break;
				}
				category = text;
				ElementType elementType;
				if (elementType != null)
				{
					obj2 = elementType.Name;
				}
				else
				{
					if (element_0 != null)
					{
						obj2 = element_0.Name;
						if (obj2 != null)
						{
							goto IL_00c7;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "Vô danh";
				}
				goto IL_00c7;
				IL_000f:
				ElementId elementId = (ElementId)obj;
				elementType = ((!(elementId != ElementId.InvalidElementId)) ? null : (XTfe0lWnWhG.GetElement(elementId) as ElementType));
				if (element_0 != null)
				{
					Category category2 = element_0.Category;
					if (category2 != null)
					{
						obj3 = category2.Name;
						if (obj3 != null)
						{
							goto IL_0043;
						}
					}
					else
					{
						obj3 = null;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "Unknown";
				goto IL_0043;
			})
			orderby g.Key.Category, g.Key.SectionName
			select g).ToList())
		{
			LeanConcreteSectionGroup leanConcreteSectionGroup = new LeanConcreteSectionGroup
			{
				IsSelected = true,
				Category = item.Key.Category,
				SectionName = item.Key.SectionName,
				Count = item.Count(),
				Instances = item.Select((Element e) => e.Id).ToList()
			};
			leanConcreteSectionGroup.PropertyChanged += wpMe0n0LCIo;
			TargetSections.Add(leanConcreteSectionGroup);
		}
	}

	private void wpMe0n0LCIo(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected" && !bXEe0v4Jhmu)
		{
			bXEe0v4Jhmu = true;
			((DispatcherObject)Application.Current).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				FDoeXdLju4L();
				bXEe0v4Jhmu = false;
			}), (DispatcherPriority)4, Array.Empty<object>());
		}
	}

	[CompilerGenerated]
	private void yrJe0smCP2C(object object_1)
	{
		LY0eXzCwLUo();
		ExecuteApply();
	}

	[CompilerGenerated]
	private void mWse0Hf4IcK(object object_1)
	{
		LY0eXzCwLUo();
		ActionRequest = "Cancel";
		iTSe0D6eM8h?.Invoke();
	}

	[CompilerGenerated]
	private void cLPe0UH3nvk(object object_1)
	{
		bdGeXFFJvsu();
	}

	[CompilerGenerated]
	private void dpae0Lvcfb3(object object_1)
	{
		LY0eXzCwLUo();
		ActionRequest = "PickObjects";
		iTSe0D6eM8h?.Invoke();
	}

	[CompilerGenerated]
	private dynamic Tlye0CUSlYG(Element element_0)
	{
		object obj;
		if (element_0 != null)
		{
			obj = element_0.GetTypeId();
			if (obj != null)
			{
				goto IL_000f;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_000f;
		IL_00c7:
		string category;
		object obj2;
		return new
		{
			Category = category,
			SectionName = (string)obj2
		};
		IL_0043:
		object obj3;
		string text = (string)obj3;
		switch (text)
		{
		case "Structural Framing":
			text = "Dầm";
			break;
		case "Structural Foundations":
			text = "Móng";
			break;
		case "Floors":
			text = "Sàn Móng";
			break;
		}
		category = text;
		ElementType elementType;
		if (elementType != null)
		{
			obj2 = elementType.Name;
		}
		else
		{
			if (element_0 != null)
			{
				obj2 = element_0.Name;
				if (obj2 != null)
				{
					goto IL_00c7;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "Vô danh";
		}
		goto IL_00c7;
		IL_000f:
		ElementId elementId = (ElementId)obj;
		elementType = ((!(elementId != ElementId.InvalidElementId)) ? null : (XTfe0lWnWhG.GetElement(elementId) as ElementType));
		if (element_0 != null)
		{
			Category category2 = element_0.Category;
			if (category2 != null)
			{
				obj3 = category2.Name;
				if (obj3 != null)
				{
					goto IL_0043;
				}
			}
			else
			{
				obj3 = null;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "Unknown";
		goto IL_0043;
	}

	[CompilerGenerated]
	private void wRMe0iCovli()
	{
		FDoeXdLju4L();
		bXEe0v4Jhmu = false;
	}

	internal static bool Yera53QN5wr481TSOVpC()
	{
		return w2cwnDQN8GyZ631t64bI == null;
	}
}

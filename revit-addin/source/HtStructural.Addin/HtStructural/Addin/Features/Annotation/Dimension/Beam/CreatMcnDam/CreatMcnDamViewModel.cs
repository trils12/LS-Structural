using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.CreatMcnDam;

using Parameter = Autodesk.Revit.DB.Parameter;

public class CreatMcnDamViewModel : ObservableObject
{
	[CompilerGenerated]
	private UIDocument WlIU53CJf78;

	private McnSectionCreator HiiU5ZxgdPw;

	[CompilerGenerated]
	private readonly List<FamilyInstance> JSDU5PZpEbx;

	[CompilerGenerated]
	private ElementId Wp9U5R9lEbc;

	[CompilerGenerated]
	private Action P2JU5JkIgf4;

	[CompilerGenerated]
	private bool Y4yU5DeETRG;

	[CompilerGenerated]
	private readonly ICommand hiZU5bq4t2M;

	[CompilerGenerated]
	private readonly ICommand PP9U5vHyBqc;

	[CompilerGenerated]
	private ICommand MeyU5BkXytq;

	[CompilerGenerated]
	private ICommand pN3U5GvgKvy;

	[CompilerGenerated]
	private ICommand oTEU5hxP3bH;

	private int BAeU5wWsHpn = 25;

	private double vrOU5QXntSg = 200.0;

	private double q2rU56SGROk = 200.0;

	private double kkkU5roL6XM = 200.0;

	private double XIXU5Xjigha = 300.0;

	private string WSIU50lVqxP = "{Mark}_MCN_{STT}";

	private bool rvjU52DeNDy = true;

	private double EH4U5fKgGEZ = 30.0;

	[CompilerGenerated]
	private ObservableCollection<ViewFamilyType> WwmU5I1TgRN;

	private ViewFamilyType uChU5y0MCJC;

	private ViewFamilyType fOeU5S5BUAn;

	[CompilerGenerated]
	private ObservableCollection<McnPickPoint> IiBU5WEFaHB;

	[CompilerGenerated]
	private ObservableCollection<ElementType> RY7U58RDxdd;

	private object xFDU55Z5wyQ;

	[CompilerGenerated]
	private ObservableCollection<string> ktmU5uHWU46;

	private bool CEcU51s1np3;

	private string jkFU57HkBQU;

	private string IkiU5OHdFmp = "Default";

	private static object DseWANwhvfrBZBN63iUP;

	public UIDocument UIDoc
	{
		[CompilerGenerated]
		get
		{
			return WlIU53CJf78;
		}
		[CompilerGenerated]
		private set
		{
			WlIU53CJf78 = value;
		}
	}

	public List<FamilyInstance> SelectedBeams
	{
		[CompilerGenerated]
		get
		{
			return JSDU5PZpEbx;
		}
	}

	public ElementId McdViewId
	{
		[CompilerGenerated]
		get
		{
			return Wp9U5R9lEbc;
		}
		[CompilerGenerated]
		private set
		{
			Wp9U5R9lEbc = value;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return P2JU5JkIgf4;
		}
		[CompilerGenerated]
		set
		{
			P2JU5JkIgf4 = value;
		}
	}

	public bool DialogResult
	{
		[CompilerGenerated]
		get
		{
			return Y4yU5DeETRG;
		}
		[CompilerGenerated]
		set
		{
			Y4yU5DeETRG = value;
		}
	}

	public ICommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return hiZU5bq4t2M;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return PP9U5vHyBqc;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return MeyU5BkXytq;
		}
		[CompilerGenerated]
		private set
		{
			MeyU5BkXytq = value;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return pN3U5GvgKvy;
		}
		[CompilerGenerated]
		private set
		{
			pN3U5GvgKvy = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return oTEU5hxP3bH;
		}
		[CompilerGenerated]
		private set
		{
			oTEU5hxP3bH = value;
		}
	}

	public int ScaleMCN
	{
		get
		{
			return BAeU5wWsHpn;
		}
		set
		{
			BAeU5wWsHpn = value;
			OnPropertyChanged("ScaleMCN");
		}
	}

	public double OffsetTop
	{
		get
		{
			return vrOU5QXntSg;
		}
		set
		{
			vrOU5QXntSg = value;
			OnPropertyChanged("OffsetTop");
		}
	}

	public double OffsetBottom
	{
		get
		{
			return q2rU56SGROk;
		}
		set
		{
			q2rU56SGROk = value;
			OnPropertyChanged("OffsetBottom");
		}
	}

	public double OffsetSide
	{
		get
		{
			return kkkU5roL6XM;
		}
		set
		{
			kkkU5roL6XM = value;
			OnPropertyChanged("OffsetSide");
		}
	}

	public double FarClipOffset
	{
		get
		{
			return XIXU5Xjigha;
		}
		set
		{
			XIXU5Xjigha = value;
			OnPropertyChanged("FarClipOffset");
		}
	}

	public string NamingRule
	{
		get
		{
			return WSIU50lVqxP;
		}
		set
		{
			WSIU50lVqxP = value;
			OnPropertyChanged("NamingRule");
			aPtU5TSaULO();
		}
	}

	public bool PlaceOnSheet
	{
		get
		{
			return rvjU52DeNDy;
		}
		set
		{
			rvjU52DeNDy = value;
			OnPropertyChanged("PlaceOnSheet");
		}
	}

	public double ViewSpacing
	{
		get
		{
			return EH4U5fKgGEZ;
		}
		set
		{
			EH4U5fKgGEZ = value;
			OnPropertyChanged("ViewSpacing");
		}
	}

	public ObservableCollection<ViewFamilyType> DetailTypes
	{
		[CompilerGenerated]
		get
		{
			return WwmU5I1TgRN;
		}
		[CompilerGenerated]
		set
		{
			WwmU5I1TgRN = value;
		}
	}

	public ViewFamilyType SelectedDetailTypeX
	{
		get
		{
			return uChU5y0MCJC;
		}
		set
		{
			uChU5y0MCJC = value;
			OnPropertyChanged("SelectedDetailTypeX");
		}
	}

	public ViewFamilyType SelectedDetailTypeY
	{
		get
		{
			return fOeU5S5BUAn;
		}
		set
		{
			fOeU5S5BUAn = value;
			OnPropertyChanged("SelectedDetailTypeY");
		}
	}

	public ObservableCollection<McnPickPoint> PickedPoints
	{
		[CompilerGenerated]
		get
		{
			return IiBU5WEFaHB;
		}
		[CompilerGenerated]
		set
		{
			IiBU5WEFaHB = value;
		}
	}

	public ObservableCollection<ElementType> ViewportTypes
	{
		[CompilerGenerated]
		get
		{
			return RY7U58RDxdd;
		}
		[CompilerGenerated]
		set
		{
			RY7U58RDxdd = value;
		}
	}

	public ElementType SelectedViewportType
	{
		get
		{
			return (ElementType)xFDU55Z5wyQ;
		}
		set
		{
			xFDU55Z5wyQ = value;
			OnPropertyChanged("SelectedViewportType");
		}
	}

	public ElementId SelectedViewportTypeId
	{
		get
		{
			object obj = xFDU55Z5wyQ;
			object obj2;
			if (obj != null)
			{
				obj2 = ((Element)obj).Id;
				if (obj2 != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = ElementId.InvalidElementId;
			goto IL_001b;
			IL_001b:
			return (ElementId)obj2;
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return ktmU5uHWU46;
		}
		[CompilerGenerated]
		set
		{
			ktmU5uHWU46 = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return jkFU57HkBQU;
		}
		set
		{
			if (!(jkFU57HkBQU != value))
			{
				return;
			}
			jkFU57HkBQU = value;
			OnPropertyChanged("SelectedConfigItem");
			if (!string.IsNullOrEmpty(value))
			{
				SelectedConfigName = value;
				if (!CEcU51s1np3 && File.Exists(d7EU5l5GAfu(value)))
				{
					wE4U59vLmZ3();
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return IkiU5OHdFmp;
		}
		set
		{
			if (IkiU5OHdFmp != value)
			{
				IkiU5OHdFmp = value;
				OnPropertyChanged("SelectedConfigName");
			}
			if (SavedConfigs != null && SavedConfigs.Contains(value) && jkFU57HkBQU != value)
			{
				SelectedConfigItem = value;
			}
		}
	}

	public CreatMcnDamViewModel(UIDocument uidocument_1, List<FamilyInstance> list_1, List<XYZ> list_2, ViewSection viewSection_0)
	{
		try
		{
			UIDoc = uidocument_1;
			JSDU5PZpEbx = list_1;
			McdViewId = viewSection_0.Id;
			HiiU5ZxgdPw = new McnSectionCreator();
			DetailTypes = new ObservableCollection<ViewFamilyType>();
			SavedConfigs = new ObservableCollection<string>();
			PickedPoints = new ObservableCollection<McnPickPoint>();
			zmLU5it8YQE();
			int i = 1;
			using (List<XYZ>.Enumerator enumerator = list_2.GetEnumerator())
			{
				string text;
				object obj;
				double a;
				FamilyInstance familyInstance;
				double a2;
				XYZ current;
				for (; enumerator.MoveNext(); text = (string)obj, a = ((familyInstance == null) ? 0.0 : (HiiU5ZxgdPw.GetBeamWidth(familyInstance) * 304.8)), a2 = ((familyInstance == null) ? 0.0 : (HiiU5ZxgdPw.GetBeamHeight(familyInstance) * 304.8)), PickedPoints.Add(new McnPickPoint
				{
					Index = i,
					WorldPoint = current,
					NearestBeam = familyInstance,
					BeamMark = text,
					SectionSize = $"{Math.Round(a)}x{Math.Round(a2)}",
					ExpectedName = NamingRule.Replace("{Mark}", text).Replace("{STT}", i.ToString())
				}), i++)
				{
					current = enumerator.Current;
					familyInstance = HiiU5ZxgdPw.C1IU5UKU9JS(current, list_1);
					if (familyInstance != null)
					{
						Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.DOOR_NUMBER);
						if (parameter != null)
						{
							obj = parameter.AsString();
							if (obj != null)
							{
								continue;
							}
						}
						else
						{
							obj = null;
						}
					}
					else
					{
						obj = null;
					}
					if (familyInstance != null)
					{
						obj = familyInstance.Name;
						if (obj != null)
						{
							continue;
						}
					}
					else
					{
						obj = null;
					}
					obj = "N/A";
				}
			}
			gYEU5Mn57Ip();
			wE4U59vLmZ3();
			hiZU5bq4t2M = new RelayCommand(Create);
			PP9U5vHyBqc = new RelayCommand(Close);
			AddConfigCommand = new RelayCommand(Bc3U5NbEFpy);
			DeleteConfigCommand = new RelayCommand(q4YU5cvPx1O);
			SaveSettingsCommand = new RelayCommand(uhwU5xkyu0X);
		}
		catch (Exception ex)
		{
			TaskDialog.Show("VM Error", string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			throw;
		}
	}

	private void Create(object obj)
	{
		uhwU5xkyu0X(null);
		DialogResult = true;
		Document document = UIDoc.Document;
		List<ElementId> list = HiiU5ZxgdPw.KgIU5VoJsHQ(document, this);
		if (list.Count > 0 && !PlaceOnSheet)
		{
			TaskDialog.Show("Thanh cong", $"Da tao {list.Count} view MCN.");
		}
		CloseAction?.Invoke();
	}

	private void Close(object obj)
	{
		uhwU5xkyu0X(null);
		CloseAction?.Invoke();
	}

	private void zmLU5it8YQE()
	{
		try
		{
			List<ViewFamilyType> list = (from ViewFamilyType x in new FilteredElementCollector(UIDoc.Document).OfClass(typeof(ViewFamilyType))
				where x.ViewFamily == ViewFamily.Detail
				orderby x.Name
				select x).ToList();
			DetailTypes = new ObservableCollection<ViewFamilyType>(list);
			SelectedDetailTypeX = DetailTypes.FirstOrDefault();
			SelectedDetailTypeY = DetailTypes.FirstOrDefault();
			List<ElementType> list2 = (from ElementType x in new FilteredElementCollector(UIDoc.Document).OfClass(typeof(ElementType))
				where x.FamilyName == "Viewport"
				orderby x.Name
				select x).ToList();
			ViewportTypes = new ObservableCollection<ElementType>(list2);
			SelectedViewportType = ViewportTypes.FirstOrDefault();
		}
		catch
		{
			DetailTypes = new ObservableCollection<ViewFamilyType>();
			ViewportTypes = new ObservableCollection<ElementType>();
		}
	}

	private string bSdU5eLnJwO()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "CreatMcnDam");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	private string d7EU5l5GAfu(string string_3)
	{
		if (string.IsNullOrEmpty(string_3))
		{
			string_3 = "Default";
		}
		return Path.Combine(bSdU5eLnJwO(), string_3 + ".json");
	}

	private void gYEU5Mn57Ip()
	{
		CEcU51s1np3 = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			string path = bSdU5eLnJwO();
			if (Directory.Exists(path))
			{
				string[] files = Directory.GetFiles(path, "*.json");
				foreach (string path2 in files)
				{
					SavedConfigs.Add(Path.GetFileNameWithoutExtension(path2));
				}
			}
			if (!SavedConfigs.Contains("Default"))
			{
				SavedConfigs.Insert(0, "Default");
			}
			if (!string.IsNullOrEmpty(selectedConfigName) && SavedConfigs.Contains(selectedConfigName))
			{
				SelectedConfigName = selectedConfigName;
			}
			else if (string.IsNullOrEmpty(SelectedConfigName))
			{
				SelectedConfigName = "Default";
			}
		}
		finally
		{
			CEcU51s1np3 = false;
		}
	}

	private void wE4U59vLmZ3()
	{
		CreatMcnDamSettings s = KhCU5j6Nq5H(SelectedConfigName);
		ScaleMCN = s.ScaleMCN;
		OffsetTop = s.OffsetTop;
		OffsetBottom = s.OffsetBottom;
		OffsetSide = s.OffsetSide;
		FarClipOffset = s.FarClipOffset;
		NamingRule = s.NamingRule;
		PlaceOnSheet = s.PlaceOnSheet;
		ViewSpacing = s.ViewSpacing;
		if (!string.IsNullOrEmpty(s.SelectedDetailTypeXName) && DetailTypes != null)
		{
			ViewFamilyType viewFamilyType = DetailTypes.FirstOrDefault((ViewFamilyType t) => t.Name == s.SelectedDetailTypeXName);
			if (viewFamilyType != null)
			{
				SelectedDetailTypeX = viewFamilyType;
			}
		}
		if (!string.IsNullOrEmpty(s.SelectedDetailTypeYName) && DetailTypes != null)
		{
			ViewFamilyType viewFamilyType2 = DetailTypes.FirstOrDefault((ViewFamilyType t) => t.Name == s.SelectedDetailTypeYName);
			if (viewFamilyType2 != null)
			{
				SelectedDetailTypeY = viewFamilyType2;
			}
		}
		if (!string.IsNullOrEmpty(s.SelectedViewportTypeName) && ViewportTypes != null)
		{
			ElementType elementType = ViewportTypes.FirstOrDefault((ElementType t) => t.Name == s.SelectedViewportTypeName);
			if (elementType != null)
			{
				SelectedViewportType = elementType;
			}
		}
	}

	public void uhwU5xkyu0X(object object_3)
	{
		CreatMcnDamSettings creatMcnDamSettings = new CreatMcnDamSettings
		{
			ScaleMCN = ScaleMCN,
			OffsetTop = OffsetTop,
			OffsetBottom = OffsetBottom,
			OffsetSide = OffsetSide,
			FarClipOffset = FarClipOffset,
			NamingRule = NamingRule,
			PlaceOnSheet = PlaceOnSheet,
			ViewSpacing = ViewSpacing
		};
		ViewFamilyType selectedDetailTypeX = SelectedDetailTypeX;
		object obj;
		if (selectedDetailTypeX == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedDetailTypeX.Name;
			if (obj != null)
			{
				goto IL_007a;
			}
		}
		obj = "";
		goto IL_007a;
		IL_009a:
		object obj2;
		creatMcnDamSettings.SelectedDetailTypeYName = (string)obj2;
		ElementType selectedViewportType = SelectedViewportType;
		object obj3;
		if (selectedViewportType != null)
		{
			obj3 = selectedViewportType.Name;
			if (obj3 != null)
			{
				goto IL_00ba;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "";
		goto IL_00ba;
		IL_00ba:
		creatMcnDamSettings.SelectedViewportTypeName = (string)obj3;
		CreatMcnDamSettings creatMcnDamSettings_ = creatMcnDamSettings;
		if (string.IsNullOrEmpty(SelectedConfigName))
		{
			SelectedConfigName = "Default";
		}
		cXcU5m5VrM0(SelectedConfigName, creatMcnDamSettings_);
		if (!SavedConfigs.Contains(SelectedConfigName))
		{
			SavedConfigs.Add(SelectedConfigName);
		}
		if (object_3 != null)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_SavedConfig, SelectedConfigName));
		}
		return;
		IL_007a:
		creatMcnDamSettings.SelectedDetailTypeXName = (string)obj;
		ViewFamilyType selectedDetailTypeY = SelectedDetailTypeY;
		if (selectedDetailTypeY != null)
		{
			obj2 = selectedDetailTypeY.Name;
			if (obj2 != null)
			{
				goto IL_009a;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_009a;
	}

	private bool cXcU5m5VrM0(string string_3, CreatMcnDamSettings creatMcnDamSettings_0)
	{
		try
		{
			string path = d7EU5l5GAfu(string_3);
			string contents = JsonConvert.SerializeObject(creatMcnDamSettings_0, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
			return true;
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			return false;
		}
	}

	private CreatMcnDamSettings KhCU5j6Nq5H(string string_3)
	{
		try
		{
			string path = d7EU5l5GAfu(string_3);
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<CreatMcnDamSettings>(File.ReadAllText(path, Encoding.UTF8)) ?? new CreatMcnDamSettings();
			}
		}
		catch
		{
		}
		return new CreatMcnDamSettings();
	}

	private void Bc3U5NbEFpy(object object_3)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseEnterTemplateName);
			return;
		}
		if (SavedConfigs.Contains(SelectedConfigName))
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_TemplateExists, SelectedConfigName));
			return;
		}
		uhwU5xkyu0X(null);
		CEcU51s1np3 = true;
		SelectedConfigItem = SelectedConfigName;
		CEcU51s1np3 = false;
		TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedTemplate, SelectedConfigName));
	}

	private void q4YU5cvPx1O(object object_3)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName) && !(SelectedConfigName == "Default"))
		{
			string path = d7EU5l5GAfu(SelectedConfigName);
			if (File.Exists(path) && TaskDialog.Show(Strings.Common_Dialog_Confirm, string.Format(Strings.Common_Msg_ConfirmDeleteTemplate, SelectedConfigName), TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
			{
				File.Delete(path);
				gYEU5Mn57Ip();
				SelectedConfigName = "Default";
			}
		}
		else
		{
			TaskDialog.Show("Warning", Strings.Common_Msg_CannotDeleteDefaultConfig);
		}
	}

	private void aPtU5TSaULO()
	{
		if (PickedPoints == null)
		{
			return;
		}
		int num = 1;
		foreach (McnPickPoint pickedPoint in PickedPoints)
		{
			pickedPoint.ExpectedName = NamingRule.Replace("{Mark}", pickedPoint.BeamMark).Replace("{STT}", num.ToString());
			num++;
		}
	}

	internal static bool qIEd63whBlqqhviIXrsk()
	{
		return DseWANwhvfrBZBN63iUP == null;
	}
}

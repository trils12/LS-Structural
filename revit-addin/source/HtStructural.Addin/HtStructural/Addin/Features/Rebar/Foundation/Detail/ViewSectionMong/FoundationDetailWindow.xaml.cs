using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.UI.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.ViewSectionMong;

using Parameter = Autodesk.Revit.DB.Parameter;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public partial class FoundationDetailWindow : BaseWindow, IComponentConnector
{
	private class zsalG6T7dLK28tPrLqOg
	{
		[CompilerGenerated]
		private Viewport? s9WT7pC8qBt;

		[CompilerGenerated]
		private double CyrT7txbcUG;

		[CompilerGenerated]
		private double hjPT7zUx4Jm;

		[CompilerGenerated]
		private Viewport? eqHTOVern61;

		[CompilerGenerated]
		private double bYrTOnpyuIx;

		[CompilerGenerated]
		private double tslTOs11DyO;

		[CompilerGenerated]
		private Viewport? BvyTOHvO8gd;

		[CompilerGenerated]
		private double BifTOUS7DqH;

		[CompilerGenerated]
		private double LEATOLCc44O;

		[CompilerGenerated]
		private double RpbTOCvIVpJ;

		private static object? JFe3W3rDK8YGfBBbo8Wg;

		public Viewport? VpCallout
		{
			[CompilerGenerated]
			get
			{
				return s9WT7pC8qBt;
			}
			[CompilerGenerated]
			set
			{
				s9WT7pC8qBt = value;
			}
		}

		public double CalloutW
		{
			[CompilerGenerated]
			get
			{
				return CyrT7txbcUG;
			}
			[CompilerGenerated]
			set
			{
				CyrT7txbcUG = value;
			}
		}

		public double CalloutH
		{
			[CompilerGenerated]
			get
			{
				return hjPT7zUx4Jm;
			}
			[CompilerGenerated]
			set
			{
				hjPT7zUx4Jm = value;
			}
		}

		public Viewport? VpSection
		{
			[CompilerGenerated]
			get
			{
				return eqHTOVern61;
			}
			[CompilerGenerated]
			set
			{
				eqHTOVern61 = value;
			}
		}

		public double SectionW
		{
			[CompilerGenerated]
			get
			{
				return bYrTOnpyuIx;
			}
			[CompilerGenerated]
			set
			{
				bYrTOnpyuIx = value;
			}
		}

		public double SectionH
		{
			[CompilerGenerated]
			get
			{
				return tslTOs11DyO;
			}
			[CompilerGenerated]
			set
			{
				tslTOs11DyO = value;
			}
		}

		public Viewport? VpSection2
		{
			[CompilerGenerated]
			get
			{
				return BvyTOHvO8gd;
			}
			[CompilerGenerated]
			set
			{
				BvyTOHvO8gd = value;
			}
		}

		public double Section2W
		{
			[CompilerGenerated]
			get
			{
				return BifTOUS7DqH;
			}
			[CompilerGenerated]
			set
			{
				BifTOUS7DqH = value;
			}
		}

		public double Section2H
		{
			[CompilerGenerated]
			get
			{
				return LEATOLCc44O;
			}
			[CompilerGenerated]
			set
			{
				LEATOLCc44O = value;
			}
		}

		public double ColWidth
		{
			[CompilerGenerated]
			get
			{
				return RpbTOCvIVpJ;
			}
			[CompilerGenerated]
			set
			{
				RpbTOCvIVpJ = value;
			}
		}

		internal static bool uIsSURrDEEB6OWmUv4Vw()
		{
			return JFe3W3rDK8YGfBBbo8Wg == null;
		}
	}

	private sealed class ny6TqyTOiZi7wQbS76h6 : ISelectionFilter
	{
		internal static object AXjhXLrDo2ndoEuTxxvB;

		public bool AllowElement(Element element_0)
		{
			if (element_0 != null)
			{
				return element_0.Category?.Id.bqynAg4Pog4() == -2001300;
			}
			return false;
		}

		public bool AllowReference(Autodesk.Revit.DB.Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool DGuPpcrDkZiEqS5hkb3H()
		{
			return AXjhXLrDo2ndoEuTxxvB == null;
		}
	}

	private sealed class cQF8bRTOepjjPAZLCWEO
	{
		[CompilerGenerated]
		private readonly Element? VgiTO92FVhL;

		[CompilerGenerated]
		private readonly string UW0TOxl7i9y;

		private static object Q08DyBrDFXMxP7NCwfHH;

		public Element? Element
		{
			[CompilerGenerated]
			get
			{
				return VgiTO92FVhL;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return UW0TOxl7i9y;
			}
		}

		private cQF8bRTOepjjPAZLCWEO(Element? element, string string_1)
		{
			VgiTO92FVhL = element;
			UW0TOxl7i9y = string_1;
		}

		public cQF8bRTOepjjPAZLCWEO(Element element_0)
		{
			VgiTO92FVhL = element_0;
			UW0TOxl7i9y = r2WTOMCQ2jG(element_0);
		}

		public static cQF8bRTOepjjPAZLCWEO XsDTOlQt5cl()
		{
			return new cQF8bRTOepjjPAZLCWEO(null, "<Khong chon>");
		}

		public override string ToString()
		{
			return DisplayName;
		}

		private static string r2WTOMCQ2jG(Element element_0)
		{
			if (element_0 is ViewSheet viewSheet)
			{
				return viewSheet.SheetNumber + " - " + viewSheet.Name;
			}
			if (!(element_0 is Autodesk.Revit.DB.View view) || string.IsNullOrWhiteSpace(view.Name))
			{
				if (!(element_0 is DimensionType dimensionType) || string.IsNullOrWhiteSpace(dimensionType.Name))
				{
					Parameter parameter = element_0.get_Parameter(BuiltInParameter.SYMBOL_NAME_PARAM);
					if (parameter != null)
					{
						string text = parameter.AsString();
						if (!string.IsNullOrWhiteSpace(text))
						{
							return text;
						}
					}
					if (!string.IsNullOrWhiteSpace(element_0.Name))
					{
						return element_0.Name;
					}
					return $"ID {element_0.Id.bqynAg4Pog4()}";
				}
				return dimensionType.Name;
			}
			return view.Name;
		}

		internal static bool HgeoTurDYjHyGwTkgEGl()
		{
			return Q08DyBrDFXMxP7NCwfHH == null;
		}
	}

	public sealed class FoundationItemConfig
	{
		internal static object FBm3N9rDpEYHkcNPbr5A;

		public string Name { get; set; } = string.Empty;

		public bool IsCreateTwoSections { get; set; }

		public int SelectedEdgeIndex { get; set; } = -1;

		public int SelectedEdge2Index { get; set; } = -1;

		internal static bool TEeNNHrDthGDbka8Zt9o()
		{
			return FBm3N9rDpEYHkcNPbr5A == null;
		}
	}

	public sealed class FoundationDetailGlobalSettings
	{
		private static object? m9UpOxrbVUkZHnoeyoPb;

		public string? CustomConfigDir { get; set; }

		public string? LastSelectedConfig { get; set; }

		internal static bool oYGJIkrbn8lgjBvW4WVu()
		{
			return m9UpOxrbVUkZHnoeyoPb == null;
		}
	}

	[DataContract]
	public sealed class FoundationDetailConfig
	{
		private static string? _customConfigDir;

		private static string? _lastSelectedConfig;

		internal static FoundationDetailConfig Ti7xFMrbHO79TZf65Tpk;

		[DataMember]
		public int ConfigVersion { get; set; }

		[DataMember]
		public int? CalloutTypeId { get; set; }

		[DataMember]
		public string? CalloutTypeName { get; set; }

		[DataMember]
		public int? SectionTypeId { get; set; }

		[DataMember]
		public string? SectionTypeName { get; set; }

		[DataMember]
		public int? CalloutTemplateId { get; set; }

		[DataMember]
		public string? CalloutTemplateName { get; set; }

		[DataMember]
		public int? SectionTemplateId { get; set; }

		[DataMember]
		public string? SectionTemplateName { get; set; }

		[DataMember]
		public int? SheetId { get; set; }

		[DataMember]
		public string? SheetName { get; set; }

		[DataMember]
		public string CalloutName { get; set; } = "{Mark} CHI TIET THEP MONG LOP DUOI";

		[DataMember]
		public string SectionName { get; set; } = "{Mark}_MCD_1";

		[DataMember]
		public string Section2Name { get; set; } = "{Mark}_MCN_1";

		[DataMember]
		public double OffsetMm { get; set; } = 300.0;

		[DataMember]
		public double FarClipOffsetMm { get; set; } = 2500.0;

		[DataMember]
		public double SectionCutOffsetMm { get; set; } = 500.0;

		[DataMember]
		public int CalloutScale { get; set; } = 25;

		[DataMember]
		public int SectionScale { get; set; } = 25;

		[DataMember]
		public List<string> TwoSectionsFoundations { get; set; } = new List<string>();

		[DataMember]
		public List<FoundationItemConfig> FoundationItems { get; set; } = new List<FoundationItemConfig>();

		[JsonExtensionData]
		public IDictionary<string, JToken>? AdditionalData { get; set; }

		public static FoundationDetailConfig Load(string name)
		{
			try
			{
				string configPath = GetConfigPath(name);
				if (File.Exists(configPath))
				{
					string value = File.ReadAllText(configPath, Encoding.UTF8);
					if (!string.IsNullOrWhiteSpace(value))
					{
						FoundationDetailConfig foundationDetailConfig = JsonConvert.DeserializeObject<FoundationDetailConfig>(value);
						if (foundationDetailConfig != null)
						{
							if (foundationDetailConfig.ConfigVersion < 2 && foundationDetailConfig.OffsetMm <= 0.0 && foundationDetailConfig.FarClipOffsetMm <= 0.0)
							{
								foundationDetailConfig.OffsetMm = 300.0;
								foundationDetailConfig.FarClipOffsetMm = 2500.0;
								if (foundationDetailConfig.SectionCutOffsetMm <= 0.0)
								{
									foundationDetailConfig.SectionCutOffsetMm = 500.0;
								}
							}
							return foundationDetailConfig;
						}
					}
				}
			}
			catch
			{
			}
			return new FoundationDetailConfig();
		}

		public bool Save(string name, out string errorMessage)
		{
			errorMessage = string.Empty;
			try
			{
				ConfigVersion = 2;
				string configPath = GetConfigPath(name);
				string directoryName = System.IO.Path.GetDirectoryName(configPath);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				string contents = JsonConvert.SerializeObject(this, Formatting.Indented);
				File.WriteAllText(configPath, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				SetLastSelectedConfig(name);
				return true;
			}
			catch (Exception ex)
			{
				errorMessage = ex.Message;
				return false;
			}
		}

		private static string GetSettingsFilePath()
		{
			return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HTStructural", "Configs", "FoundationDetail", "global_settings.json");
		}

		private static FoundationDetailGlobalSettings LoadGlobalSettings()
		{
			string settingsFilePath = GetSettingsFilePath();
			if (File.Exists(settingsFilePath))
			{
				try
				{
					FoundationDetailGlobalSettings foundationDetailGlobalSettings = JsonConvert.DeserializeObject<FoundationDetailGlobalSettings>(File.ReadAllText(settingsFilePath, Encoding.UTF8));
					if (foundationDetailGlobalSettings != null)
					{
						return foundationDetailGlobalSettings;
					}
				}
				catch
				{
				}
			}
			return new FoundationDetailGlobalSettings();
		}

		private static void SaveGlobalSettings(FoundationDetailGlobalSettings settings)
		{
			string settingsFilePath = GetSettingsFilePath();
			try
			{
				string directoryName = System.IO.Path.GetDirectoryName(settingsFilePath);
				if (!string.IsNullOrEmpty(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				string contents = JsonConvert.SerializeObject(settings, Formatting.Indented);
				File.WriteAllText(settingsFilePath, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch
			{
			}
		}

		public static string GetConfigDir()
		{
			if (string.IsNullOrEmpty(_customConfigDir) || !Directory.Exists(_customConfigDir))
			{
				FoundationDetailGlobalSettings foundationDetailGlobalSettings = LoadGlobalSettings();
				if (string.IsNullOrEmpty(foundationDetailGlobalSettings.CustomConfigDir) || !Directory.Exists(foundationDetailGlobalSettings.CustomConfigDir))
				{
					string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HTStructural", "Configs", "FoundationDetail");
					Directory.CreateDirectory(text);
					return text;
				}
				_customConfigDir = foundationDetailGlobalSettings.CustomConfigDir;
				if (!string.IsNullOrEmpty(foundationDetailGlobalSettings.LastSelectedConfig))
				{
					_lastSelectedConfig = foundationDetailGlobalSettings.LastSelectedConfig;
				}
				return _customConfigDir;
			}
			return _customConfigDir;
		}

		public static void SetConfigDir(string path)
		{
			if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
			{
				_customConfigDir = path;
				FoundationDetailGlobalSettings foundationDetailGlobalSettings = LoadGlobalSettings();
				foundationDetailGlobalSettings.CustomConfigDir = path;
				SaveGlobalSettings(foundationDetailGlobalSettings);
			}
		}

		public static string GetLastSelectedConfig()
		{
			if (!string.IsNullOrWhiteSpace(_lastSelectedConfig))
			{
				return _lastSelectedConfig;
			}
			FoundationDetailGlobalSettings foundationDetailGlobalSettings = LoadGlobalSettings();
			if (!string.IsNullOrWhiteSpace(foundationDetailGlobalSettings.LastSelectedConfig))
			{
				_lastSelectedConfig = foundationDetailGlobalSettings.LastSelectedConfig;
				return _lastSelectedConfig;
			}
			return "Default";
		}

		public static void SetLastSelectedConfig(string configName)
		{
			if (!string.IsNullOrWhiteSpace(configName))
			{
				_lastSelectedConfig = configName;
				FoundationDetailGlobalSettings foundationDetailGlobalSettings = LoadGlobalSettings();
				if (!string.IsNullOrEmpty(_customConfigDir))
				{
					foundationDetailGlobalSettings.CustomConfigDir = _customConfigDir;
				}
				foundationDetailGlobalSettings.LastSelectedConfig = configName;
				SaveGlobalSettings(foundationDetailGlobalSettings);
			}
		}

		public static string GetConfigPath(string name)
		{
			return System.IO.Path.Combine(GetConfigDir(), name + ".json");
		}

		internal static bool yk4Nq7rbU4OgWp81nSWG()
		{
			return Ti7xFMrbHO79TZf65Tpk == null;
		}
	}

	private readonly struct BVAWrrTOmGFn4OpFMaO3
	{
		[CompilerGenerated]
		private readonly ViewFamilyType P8MTOjGwvrV;

		[CompilerGenerated]
		private readonly ViewFamilyType lxeTONNVq3y;

		[CompilerGenerated]
		private readonly Autodesk.Revit.DB.View? BFJTOcqCxji;

		[CompilerGenerated]
		private readonly Autodesk.Revit.DB.View? M3cTOTHxwsr;

		[CompilerGenerated]
		private readonly ViewSheet? Wt5TO3J8qcB;

		[CompilerGenerated]
		private readonly string lwETOZEvLfH;

		[CompilerGenerated]
		private readonly string NDVTOPoY0rp;

		[CompilerGenerated]
		private readonly string zvpTORZYbY7;

		[CompilerGenerated]
		private readonly double tWfTOJ0qLET;

		[CompilerGenerated]
		private readonly double xFBTOD3Zy2S;

		[CompilerGenerated]
		private readonly int b8aTObbadUP;

		[CompilerGenerated]
		private readonly int m2eTOv4u7Ed;

		private static object uGUbHIrbCNDqVHnRjrPO;

		public ViewFamilyType CalloutType
		{
			[CompilerGenerated]
			get
			{
				return P8MTOjGwvrV;
			}
		}

		public ViewFamilyType SectionType
		{
			[CompilerGenerated]
			get
			{
				return lxeTONNVq3y;
			}
		}

		public Autodesk.Revit.DB.View? CalloutTemplate
		{
			[CompilerGenerated]
			get
			{
				return BFJTOcqCxji;
			}
		}

		public Autodesk.Revit.DB.View? SectionTemplate
		{
			[CompilerGenerated]
			get
			{
				return M3cTOTHxwsr;
			}
		}

		public ViewSheet? Sheet
		{
			[CompilerGenerated]
			get
			{
				return Wt5TO3J8qcB;
			}
		}

		public string CalloutName
		{
			[CompilerGenerated]
			get
			{
				return lwETOZEvLfH;
			}
		}

		public string SectionName
		{
			[CompilerGenerated]
			get
			{
				return NDVTOPoY0rp;
			}
		}

		public string Section2Name
		{
			[CompilerGenerated]
			get
			{
				return zvpTORZYbY7;
			}
		}

		public double OffsetFeet
		{
			[CompilerGenerated]
			get
			{
				return tWfTOJ0qLET;
			}
		}

		public double FarClipOffsetFeet
		{
			[CompilerGenerated]
			get
			{
				return xFBTOD3Zy2S;
			}
		}

		public int CalloutScale
		{
			[CompilerGenerated]
			get
			{
				return b8aTObbadUP;
			}
		}

		public int SectionScale
		{
			[CompilerGenerated]
			get
			{
				return m2eTOv4u7Ed;
			}
		}

		public BVAWrrTOmGFn4OpFMaO3(ViewFamilyType viewFamilyType_2, ViewFamilyType viewFamilyType_3, Autodesk.Revit.DB.View? calloutTemplate, Autodesk.Revit.DB.View? sectionTemplate, ViewSheet? sheet, string string_3, string string_4, string string_5, double double_2, double double_3, int int_2, int int_3)
		{
			P8MTOjGwvrV = viewFamilyType_2;
			lxeTONNVq3y = viewFamilyType_3;
			BFJTOcqCxji = calloutTemplate;
			M3cTOTHxwsr = sectionTemplate;
			Wt5TO3J8qcB = sheet;
			lwETOZEvLfH = string_3;
			NDVTOPoY0rp = string_4;
			zvpTORZYbY7 = string_5;
			tWfTOJ0qLET = double_2;
			xFBTOD3Zy2S = double_3;
			b8aTObbadUP = int_2;
			m2eTOv4u7Ed = int_3;
		}

		internal static bool i3eb9YrbijDhUcaU2p9v()
		{
			return uGUbHIrbCNDqVHnRjrPO == null;
		}
	}

	private readonly UIDocument e02y0Hs3CZ;

	private readonly Document d4ey2xt4xw;

	private FoundationDetailConfig gJTyfRuqg3 = new FoundationDetailConfig();

	private bool wOQyI65fc3;

	[CompilerGenerated]
	private readonly FoundationDetailViewModel uhPyyWbiws;

	private Point c0uySJsLr7;

	private Point DoxyWNJnYN;

	private bool Kpfy88yF9b;

	private BVAWrrTOmGFn4OpFMaO3? EGJy5PmrDw;

	private readonly ExternalEvent cBEyuQnYDC;

	private readonly FoundationDetailHandler D33y1BnlvR;

	private bool E4FyO0rvYp;

	private static object bEP4jhh1tDHjaouXJIo2;

	public FoundationDetailViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return uhPyyWbiws;
		}
	}

	public FoundationDetailWindow(UIDocument uidocument_1, List<Element> list_0)
	{
		e02y0Hs3CZ = uidocument_1 ?? throw new ArgumentNullException("uiDoc");
		d4ey2xt4xw = uidocument_1.Document ?? throw new ArgumentNullException("Document");
		uhPyyWbiws = new FoundationDetailViewModel(uidocument_1, list_0);
		ViewModel.ConfigDirectory = FoundationDetailConfig.GetConfigDir();
		D33y1BnlvR = new FoundationDetailHandler(Vbey36ROti);
		cBEyuQnYDC = ExternalEvent.Create(D33y1BnlvR);
		InitializeComponent();
		DataContext = ViewModel;
		ViewModel.PropertyChanged += t9AyUIExVn;
		foreach (FoundationSectionItem foundation in ViewModel.Foundations)
		{
			foundation.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "IsCreateTwoSections")
				{
					qV1yCZI03y();
				}
			};
		}
		aF3ysSKDUi();
		NrWIp3fcF4(FoundationDetailConfig.GetLastSelectedConfig());
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			gDXyL61bEn();
		};
	}

	private void NrWIp3fcF4(string? string_0 = null)
	{
		wOQyI65fc3 = true;
		string text = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0 : ViewModel.SelectedConfigName);
		ViewModel.SavedConfigs.Clear();
		List<string> list = new List<string>();
		try
		{
			string configDir = FoundationDetailConfig.GetConfigDir();
			if (Directory.Exists(configDir))
			{
				string[] files = Directory.GetFiles(configDir, "*.json");
				for (int i = 0; i < files.Length; i++)
				{
					string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(files[i]);
					if (!string.Equals(fileNameWithoutExtension, "global_settings", StringComparison.OrdinalIgnoreCase))
					{
						list.Add(fileNameWithoutExtension);
						ViewModel.SavedConfigs.Add(fileNameWithoutExtension);
					}
				}
			}
			if (!ViewModel.SavedConfigs.Contains("Default"))
			{
				ViewModel.SavedConfigs.Insert(0, "Default");
			}
			string text2 = "Default";
			if (string.IsNullOrWhiteSpace(text) || !(text != "Default") || !ViewModel.SavedConfigs.Contains(text))
			{
				string lastSelectedConfig = FoundationDetailConfig.GetLastSelectedConfig();
				if (string.IsNullOrWhiteSpace(lastSelectedConfig) || !ViewModel.SavedConfigs.Contains(lastSelectedConfig))
				{
					if (list.Count > 0)
					{
						text2 = list[0];
					}
				}
				else
				{
					text2 = lastSelectedConfig;
				}
			}
			else
			{
				text2 = text;
			}
			ViewModel.SelectedConfigName = text2;
			if (ConfigComboBox != null)
			{
				((Selector)ConfigComboBox).SelectedItem = text2;
				((System.Windows.Controls.ComboBox)ConfigComboBox).Text = text2;
			}
		}
		catch
		{
		}
		finally
		{
			wOQyI65fc3 = false;
		}
		tiBIzkpT8j(ViewModel.SelectedConfigName);
	}

	private void AVXIttKIVA(object sender, SelectionChangedEventArgs e)
	{
		if (!wOQyI65fc3 && ((Selector)ConfigComboBox).SelectedItem is string text && !string.IsNullOrWhiteSpace(text))
		{
			wOQyI65fc3 = true;
			try
			{
				ViewModel.SelectedConfigName = text;
			}
			finally
			{
				wOQyI65fc3 = false;
			}
			FoundationDetailConfig.SetLastSelectedConfig(text);
			tiBIzkpT8j(text);
		}
	}

	private void tiBIzkpT8j(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			gJTyfRuqg3 = FoundationDetailConfig.Load(string_0);
			mRRyxjKmiv(gJTyfRuqg3);
		}
	}

	private void iDyyV8PVH1(object sender, RoutedEventArgs e)
	{
		string text = (ViewModel.SelectedConfigName ?? string.Empty).Trim();
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (!luUyZ0auCl(out var bvawrrTOmGFn4OpFMaO3_))
			{
				return;
			}
			cxYyPS3RXA(bvawrrTOmGFn4OpFMaO3_);
			if (!gJTyfRuqg3.Save(text, out var errorMessage))
			{
				qtnyc1ihEn("Lỗi khi lưu cấu hình: " + errorMessage, StatusLevel.Error);
				return;
			}
			wOQyI65fc3 = true;
			try
			{
				if (!ViewModel.SavedConfigs.Contains(text))
				{
					ViewModel.SavedConfigs.Add(text);
				}
				ViewModel.SelectedConfigName = text;
				if (ConfigComboBox != null)
				{
					((Selector)ConfigComboBox).SelectedItem = text;
					((System.Windows.Controls.ComboBox)ConfigComboBox).Text = text;
				}
			}
			finally
			{
				wOQyI65fc3 = false;
			}
			qtnyc1ihEn("Đã lưu cấu hình '" + text + "' thành công!", StatusLevel.Success);
		}
		else
		{
			qtnyc1ihEn("Vui lòng nhập tên cấu hình.", StatusLevel.Warning);
		}
	}

	private void z5cyn7IsUB(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrEmpty(ViewModel.SelectedConfigName) || ViewModel.SelectedConfigName == "Default")
		{
			qtnyc1ihEn("Không thể xóa cấu hình mặc định.", StatusLevel.Warning);
			return;
		}
		string selectedConfigName = ViewModel.SelectedConfigName;
		string configPath = FoundationDetailConfig.GetConfigPath(selectedConfigName);
		if (!File.Exists(configPath))
		{
			return;
		}
		try
		{
			File.Delete(configPath);
			FoundationDetailConfig.SetLastSelectedConfig("Default");
			NrWIp3fcF4("Default");
			qtnyc1ihEn("Đã xóa cấu hình '" + selectedConfigName + "' thành công!", StatusLevel.Success);
		}
		catch (Exception ex)
		{
			qtnyc1ihEn("Lỗi khi xóa cấu hình: " + ex.Message, StatusLevel.Error);
		}
	}

	private void aF3ysSKDUi()
	{
		List<ViewFamilyType> source = (from ViewFamilyType v in new FilteredElementCollector(d4ey2xt4xw).OfClass(typeof(ViewFamilyType))
			where v != null
			select v).ToList();
		HashSet<ViewFamily> ysNTOh7sHcY = new HashSet<ViewFamily>
		{
			ViewFamily.StructuralPlan,
			ViewFamily.Detail,
			ViewFamily.FloorPlan
		};
		HashSet<ViewFamily> rA9TOwMwAy5 = new HashSet<ViewFamily>
		{
			ViewFamily.Section,
			ViewFamily.Detail
		};
		List<cQF8bRTOepjjPAZLCWEO> itemsSource = (from vft in source
			where ysNTOh7sHcY.Contains(vft.ViewFamily)
			select new cQF8bRTOepjjPAZLCWEO(vft) into w
			orderby w.DisplayName
			select w).ToList();
		List<cQF8bRTOepjjPAZLCWEO> itemsSource2 = (from vft in source
			where rA9TOwMwAy5.Contains(vft.ViewFamily)
			select new cQF8bRTOepjjPAZLCWEO(vft) into w
			orderby w.DisplayName
			select w).ToList();
		List<cQF8bRTOepjjPAZLCWEO> ilist_ = (from Autodesk.Revit.DB.View v in new FilteredElementCollector(d4ey2xt4xw).OfClass(typeof(Autodesk.Revit.DB.View))
			where v.IsTemplate
			select new cQF8bRTOepjjPAZLCWEO(v) into w
			orderby w.DisplayName
			select w).ToList();
		List<cQF8bRTOepjjPAZLCWEO> ilist_2 = (from ViewSheet s in new FilteredElementCollector(d4ey2xt4xw).OfCategory(BuiltInCategory.OST_Sheets).WhereElementIsNotElementType()
			select new cQF8bRTOepjjPAZLCWEO(s) into w
			orderby w.DisplayName
			select w).ToList();
		cQF8bRTOepjjPAZLCWEO object_ = cQF8bRTOepjjPAZLCWEO.XsDTOlQt5cl();
		((ItemsControl)CalloutTypeComboBox).ItemsSource = itemsSource;
		((ItemsControl)SectionTypeComboBox).ItemsSource = itemsSource2;
		((ItemsControl)CalloutTemplateComboBox).ItemsSource = Vr1yHvw38d(ilist_, object_);
		((ItemsControl)SectionTemplateComboBox).ItemsSource = Vr1yHvw38d(ilist_, object_);
		((ItemsControl)SheetComboBox).ItemsSource = Vr1yHvw38d(ilist_2, object_);
		if (((ItemsControl)CalloutTypeComboBox).Items.Count > 0 && ((Selector)CalloutTypeComboBox).SelectedIndex < 0)
		{
			((Selector)CalloutTypeComboBox).SelectedIndex = 0;
		}
		if (((ItemsControl)SectionTypeComboBox).Items.Count > 0 && ((Selector)SectionTypeComboBox).SelectedIndex < 0)
		{
			((Selector)SectionTypeComboBox).SelectedIndex = 0;
		}
	}

	private static IList<cQF8bRTOepjjPAZLCWEO> Vr1yHvw38d(IList<cQF8bRTOepjjPAZLCWEO> ilist_0, object object_2)
	{
		List<cQF8bRTOepjjPAZLCWEO> list = new List<cQF8bRTOepjjPAZLCWEO>(ilist_0.Count + 1);
		list.Add((cQF8bRTOepjjPAZLCWEO)object_2);
		list.AddRange(ilist_0);
		return list;
	}

	private void t9AyUIExVn(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedFoundation")
		{
			gDXyL61bEn();
		}
		else if (!(e.PropertyName == "SectionCutOffset"))
		{
			if (e.PropertyName == "SelectedConfigName" && !wOQyI65fc3 && !string.IsNullOrWhiteSpace(ViewModel.SelectedConfigName) && (File.Exists(FoundationDetailConfig.GetConfigPath(ViewModel.SelectedConfigName)) || ViewModel.SelectedConfigName == "Default"))
			{
				FoundationDetailConfig.SetLastSelectedConfig(ViewModel.SelectedConfigName);
				tiBIzkpT8j(ViewModel.SelectedConfigName);
			}
		}
		else
		{
			qV1yCZI03y();
		}
	}

	private void gDXyL61bEn()
	{
		FoundationSectionItem selectedFoundation = ViewModel.SelectedFoundation;
		if (selectedFoundation != null && selectedFoundation.Edges.Count != 0)
		{
			double num = 20.0;
			double num2 = ((((FrameworkElement)DrawingCanvas).ActualWidth <= 0.0) ? 360.0 : ((FrameworkElement)DrawingCanvas).ActualWidth);
			double num3 = ((((FrameworkElement)DrawingCanvas).ActualHeight <= 0.0) ? 300.0 : ((FrameworkElement)DrawingCanvas).ActualHeight);
			double num4 = selectedFoundation.MaxX - selectedFoundation.MinX;
			double num5 = selectedFoundation.MaxY - selectedFoundation.MinY;
			if (num4 >= 1E-06 && num5 >= 1E-06)
			{
				double val = (num2 - num * 2.0) / num4;
				double val2 = (num3 - num * 2.0) / num5;
				double num6 = Math.Min(val, val2);
				CanvasScaleTransform.ScaleX = num6;
				CanvasScaleTransform.ScaleY = 0.0 - num6;
				double num7 = (selectedFoundation.MinX + selectedFoundation.MaxX) / 2.0;
				double num8 = (selectedFoundation.MinY + selectedFoundation.MaxY) / 2.0;
				YQBy7y9rDX.X = num2 / 2.0 - num7 * num6;
				YQBy7y9rDX.Y = num3 / 2.0 + num8 * num6;
				qV1yCZI03y();
			}
		}
	}

	private void qV1yCZI03y()
	{
		if (AnnotationCanvas == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)AnnotationCanvas).Children.Clear();
		FoundationSectionItem selectedFoundation = ViewModel.SelectedFoundation;
		if (selectedFoundation == null)
		{
			return;
		}
		double v4FTO0poS44 = CanvasScaleTransform.ScaleX;
		if (!(Math.Abs(v4FTO0poS44) >= 1E-06))
		{
			return;
		}
		double QE6TO6YxbEp = (selectedFoundation.MinX + selectedFoundation.MaxX) / 2.0;
		double bVmTOrQXV1g = (selectedFoundation.MinY + selectedFoundation.MaxY) / 2.0;
		TextBlock element = new TextBlock
		{
			Text = selectedFoundation.Name,
			Foreground = (Brush)FindResource("TextPrimaryBrush"),
			FontWeight = FontWeights.Bold,
			FontSize = 14.0 / v4FTO0poS44,
			RenderTransform = new ScaleTransform(1.0, -1.0, 0.0, 0.0),
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		Canvas.SetLeft(element, QE6TO6YxbEp - (double)selectedFoundation.Name.Length * 3.5 / v4FTO0poS44);
		Canvas.SetTop(element, bVmTOrQXV1g + 7.0 / v4FTO0poS44);
		((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(element);
		Action<FoundationEdgeItem> action = (FoundationEdgeItem edge) =>
		{
			double num = edge.X2 - edge.X1;
			double num2 = edge.Y2 - edge.Y1;
			double num3 = Math.Sqrt(num * num + num2 * num2);
			if (num3 > 1E-06)
			{
				double num4 = num / num3;
				double num5 = 0.0 - num2 / num3;
				double num6 = num4;
				double num7 = QE6TO6YxbEp - edge.X1;
				double num8 = bVmTOrQXV1g - edge.Y1;
				if (num5 * num7 + num6 * num8 < 0.0)
				{
					num5 = 0.0 - num5;
					num6 = 0.0 - num6;
				}
				double num9 = ViewModel.SectionCutOffset / 304.8;
				double num10 = num5 * num9;
				double num11 = num6 * num9;
				System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
				{
					X1 = edge.X1 + num10,
					Y1 = edge.Y1 + num11,
					X2 = edge.X2 + num10,
					Y2 = edge.Y2 + num11,
					Stroke = Brushes.Red,
					StrokeDashArray = new DoubleCollection { 4.0, 4.0 },
					StrokeThickness = 2.0 / Math.Abs(v4FTO0poS44)
				};
				((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(element2);
			}
		};
		if (selectedFoundation.SelectedEdge != null)
		{
			action(selectedFoundation.SelectedEdge);
		}
		if (selectedFoundation.IsCreateTwoSections && selectedFoundation.SelectedEdge2 != null)
		{
			action(selectedFoundation.SelectedEdge2);
		}
	}

	private void VLeyigKAcb(object sender, MouseWheelEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UIElement relativeTo = sender as UIElement;
		Point position = e.GetPosition(relativeTo);
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		CanvasScaleTransform.ScaleX *= num;
		CanvasScaleTransform.ScaleY *= num;
		YQBy7y9rDX.X = position.X - (position.X - YQBy7y9rDX.X) * num;
		YQBy7y9rDX.Y = position.Y - (position.Y - YQBy7y9rDX.Y) * num;
		e.Handled = true;
	}

	private void ndpyeXBj7W(object sender, MouseButtonEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		c0uySJsLr7 = e.GetPosition(this);
		DoxyWNJnYN = new Point(YQBy7y9rDX.X, YQBy7y9rDX.Y);
		if (sender is UIElement uIElement)
		{
			uIElement.CaptureMouse();
			Kpfy88yF9b = true;
		}
	}

	private void DtPylR5giv(object sender, System.Windows.Input.MouseEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (Kpfy88yF9b)
		{
			Point position = e.GetPosition(this);
			YQBy7y9rDX.X = DoxyWNJnYN.X + (position.X - c0uySJsLr7.X);
			YQBy7y9rDX.Y = DoxyWNJnYN.Y + (position.Y - c0uySJsLr7.Y);
		}
	}

	private void DLfyMWEpBk(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (sender is UIElement uIElement)
		{
			uIElement.ReleaseMouseCapture();
			Kpfy88yF9b = false;
		}
		Point position = e.GetPosition(this);
		if (!(Math.Abs(position.X - c0uySJsLr7.X) < 3.0) || !(Math.Abs(position.Y - c0uySJsLr7.Y) < 3.0))
		{
			return;
		}
		FoundationSectionItem selectedFoundation = ViewModel.SelectedFoundation;
		if (selectedFoundation == null)
		{
			return;
		}
		Point position2 = e.GetPosition((IInputElement)DrawingCanvas);
		double x = position2.X;
		double y = position2.Y;
		FoundationEdgeItem foundationEdgeItem2 = null;
		double num = double.MaxValue;
		foreach (FoundationEdgeItem edge in selectedFoundation.Edges)
		{
			double num2 = X3Dy9WvrXk(x, y, edge.X1, edge.Y1, edge.X2, edge.Y2);
			if (num2 < num)
			{
				num = num2;
				foundationEdgeItem2 = edge;
			}
		}
		if (!(num < 5.0 / Math.Abs(CanvasScaleTransform.ScaleX)))
		{
			return;
		}
		if (selectedFoundation.IsCreateTwoSections)
		{
			if (selectedFoundation.SelectedEdge == null)
			{
				selectedFoundation.SelectedEdge = foundationEdgeItem2;
			}
			else if (selectedFoundation.SelectedEdge2 != null || foundationEdgeItem2 == selectedFoundation.SelectedEdge)
			{
				if (foundationEdgeItem2 != selectedFoundation.SelectedEdge && foundationEdgeItem2 != selectedFoundation.SelectedEdge2)
				{
					selectedFoundation.SelectedEdge = selectedFoundation.SelectedEdge2;
					selectedFoundation.SelectedEdge2 = foundationEdgeItem2;
				}
			}
			else
			{
				selectedFoundation.SelectedEdge2 = foundationEdgeItem2;
			}
		}
		else
		{
			selectedFoundation.SelectedEdge = foundationEdgeItem2;
			selectedFoundation.SelectedEdge2 = null;
		}
		qV1yCZI03y();
	}

	private double X3Dy9WvrXk(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		double num = (double_4 - double_2) * (double_4 - double_2) + (double_5 - double_3) * (double_5 - double_3);
		if (num != 0.0)
		{
			double num2 = Math.Max(0.0, Math.Min(1.0, ((double_0 - double_2) * (double_4 - double_2) + (double_1 - double_3) * (double_5 - double_3)) / num));
			double num3 = double_2 + num2 * (double_4 - double_2);
			double num4 = double_3 + num2 * (double_5 - double_3);
			return Math.Sqrt((double_0 - num3) * (double_0 - num3) + (double_1 - num4) * (double_1 - num4));
		}
		return Math.Sqrt((double_0 - double_2) * (double_0 - double_2) + (double_1 - double_3) * (double_1 - double_3));
	}

	private void mRRyxjKmiv(FoundationDetailConfig foundationDetailConfig_1)
	{
		wTwymAZAnU(CalloutTypeComboBox, foundationDetailConfig_1.CalloutTypeId, foundationDetailConfig_1.CalloutTypeName);
		wTwymAZAnU(SectionTypeComboBox, foundationDetailConfig_1.SectionTypeId, foundationDetailConfig_1.SectionTypeName);
		wTwymAZAnU(CalloutTemplateComboBox, foundationDetailConfig_1.CalloutTemplateId, foundationDetailConfig_1.CalloutTemplateName);
		wTwymAZAnU(SectionTemplateComboBox, foundationDetailConfig_1.SectionTemplateId, foundationDetailConfig_1.SectionTemplateName);
		wTwymAZAnU(SheetComboBox, foundationDetailConfig_1.SheetId, foundationDetailConfig_1.SheetName);
		double num = foundationDetailConfig_1.OffsetMm;
		double num2 = foundationDetailConfig_1.FarClipOffsetMm;
		double num3 = foundationDetailConfig_1.SectionCutOffsetMm;
		if (foundationDetailConfig_1.ConfigVersion < 2 && num <= 0.0 && num2 <= 0.0)
		{
			num = 300.0;
			num2 = 2500.0;
			if (num3 <= 0.0)
			{
				num3 = 500.0;
			}
		}
		OffsetTextBox.Text = num.ToString(CultureInfo.InvariantCulture);
		FarClipOffsetTextBox.Text = num2.ToString(CultureInfo.InvariantCulture);
		ViewModel.SectionCutOffset = num3;
		ViewModel.CalloutScale = ((foundationDetailConfig_1.CalloutScale <= 0) ? 25 : foundationDetailConfig_1.CalloutScale);
		ViewModel.SectionScale = ((foundationDetailConfig_1.SectionScale <= 0) ? 25 : foundationDetailConfig_1.SectionScale);
		CalloutNameTextBox.Text = (string.IsNullOrWhiteSpace(foundationDetailConfig_1.CalloutName) ? "{Mark} CHI TIET THEP MONG LOP DUOI" : foundationDetailConfig_1.CalloutName);
		SectionNameTextBox.Text = ((!string.IsNullOrWhiteSpace(foundationDetailConfig_1.SectionName)) ? foundationDetailConfig_1.SectionName : "{Mark}_MCD_1");
		Section2NameTextBox.Text = (string.IsNullOrWhiteSpace(foundationDetailConfig_1.Section2Name) ? "{Mark}_MCN_1" : foundationDetailConfig_1.Section2Name);
		for (int i = 0; i < ViewModel.Foundations.Count; i++)
		{
			FoundationSectionItem q0yTOfX3doW = ViewModel.Foundations[i];
			FoundationItemConfig foundationItemConfig = null;
			if (foundationDetailConfig_1.FoundationItems != null && foundationDetailConfig_1.FoundationItems.Count > 0)
			{
				foundationItemConfig = foundationDetailConfig_1.FoundationItems.FirstOrDefault((FoundationItemConfig x) => string.Equals(x.Name, q0yTOfX3doW.Name, StringComparison.OrdinalIgnoreCase));
				if (foundationItemConfig == null && foundationDetailConfig_1.FoundationItems.Count == ViewModel.Foundations.Count)
				{
					foundationItemConfig = foundationDetailConfig_1.FoundationItems[i];
				}
			}
			if (foundationItemConfig != null)
			{
				q0yTOfX3doW.IsCreateTwoSections = foundationItemConfig.IsCreateTwoSections;
				q0yTOfX3doW.SelectedEdge = ((foundationItemConfig.SelectedEdgeIndex >= 0 && foundationItemConfig.SelectedEdgeIndex < q0yTOfX3doW.Edges.Count) ? q0yTOfX3doW.Edges[foundationItemConfig.SelectedEdgeIndex] : null);
				q0yTOfX3doW.SelectedEdge2 = ((q0yTOfX3doW.IsCreateTwoSections && foundationItemConfig.SelectedEdge2Index >= 0 && foundationItemConfig.SelectedEdge2Index < q0yTOfX3doW.Edges.Count) ? q0yTOfX3doW.Edges[foundationItemConfig.SelectedEdge2Index] : null);
			}
			else if (foundationDetailConfig_1.TwoSectionsFoundations != null)
			{
				q0yTOfX3doW.IsCreateTwoSections = foundationDetailConfig_1.TwoSectionsFoundations.Contains(q0yTOfX3doW.Name);
			}
		}
		qV1yCZI03y();
	}

	private static void wTwymAZAnU(object object_2, int? nullable_1, string? displayName)
	{
		if (((ItemsControl)object_2).ItemsSource == null)
		{
			return;
		}
		if (nullable_1.HasValue && nullable_1.Value > 0 && !string.IsNullOrWhiteSpace(displayName))
		{
			foreach (object item in ((ItemsControl)object_2).ItemsSource)
			{
				if (item is cQF8bRTOepjjPAZLCWEO { Element: var element } cQF8bRTOepjjPAZLCWEO2 && element?.Id.bqynAg4Pog4() == nullable_1.Value && string.Equals(cQF8bRTOepjjPAZLCWEO2.DisplayName, displayName, StringComparison.OrdinalIgnoreCase))
				{
					((Selector)object_2).SelectedItem = cQF8bRTOepjjPAZLCWEO2;
					return;
				}
			}
		}
		if (!string.IsNullOrWhiteSpace(displayName))
		{
			foreach (object item2 in ((ItemsControl)object_2).ItemsSource)
			{
				if (item2 is cQF8bRTOepjjPAZLCWEO cQF8bRTOepjjPAZLCWEO3 && string.Equals(cQF8bRTOepjjPAZLCWEO3.DisplayName, displayName, StringComparison.OrdinalIgnoreCase))
				{
					((Selector)object_2).SelectedItem = cQF8bRTOepjjPAZLCWEO3;
					return;
				}
			}
		}
		if (nullable_1.HasValue && nullable_1.Value > 0)
		{
			foreach (object item3 in ((ItemsControl)object_2).ItemsSource)
			{
				if (item3 is cQF8bRTOepjjPAZLCWEO { Element: var element2 } cQF8bRTOepjjPAZLCWEO4 && element2?.Id.bqynAg4Pog4() == nullable_1.Value)
				{
					((Selector)object_2).SelectedItem = cQF8bRTOepjjPAZLCWEO4;
					return;
				}
			}
		}
		if (((ItemsControl)object_2).Items.Count > 0)
		{
			((Selector)object_2).SelectedIndex = 0;
		}
	}

	private void fsoyjF9oC9(object sender, RoutedEventArgs e)
	{
		if (luUyZ0auCl(out var bvawrrTOmGFn4OpFMaO3_))
		{
			jAlyRbhrDe(bvawrrTOmGFn4OpFMaO3_);
			if (ViewModel.Foundations.ToList().Count == 0)
			{
				Autodesk.Revit.UI.TaskDialog.Show("HT-Structural", "Không có móng nào được chọn.");
				return;
			}
			EGJy5PmrDw = bvawrrTOmGFn4OpFMaO3_;
			cBEyuQnYDC.Raise();
		}
	}

	private void ICTyNwjftt(object sender, RoutedEventArgs e)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chon thu muc luu cau hinh";
		folderBrowserDialog.SelectedPath = ViewModel.ConfigDirectory;
		folderBrowserDialog.ShowNewFolderButton = true;
		if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			string selectedPath = folderBrowserDialog.SelectedPath;
			FoundationDetailConfig.SetConfigDir(selectedPath);
			ViewModel.ConfigDirectory = selectedPath;
			NrWIp3fcF4();
		}
	}

	private void qtnyc1ihEn(string string_0, StatusLevel statusLevel_0)
	{
		MyStatusFooter.StatusText = string_0;
		MyStatusFooter.StatusType = statusLevel_0;
	}

	private static void b3WyTBvovi(string string_0, Exception exception_0)
	{
		try
		{
			string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HTStructural", "Configs", "FoundationDetail");
			Directory.CreateDirectory(text);
			string path = System.IO.Path.Combine(text, "log.txt");
			string contents = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR in {string_0}: {exception_0.Message}\nStacktrace: {exception_0.StackTrace}\n\n";
			File.AppendAllText(path, contents);
		}
		catch
		{
		}
	}

	private void Vbey36ROti(UIApplication uiapplication_0)
	{
		if (!EGJy5PmrDw.HasValue)
		{
			return;
		}
		BVAWrrTOmGFn4OpFMaO3 value = EGJy5PmrDw.Value;
		List<FoundationSectionItem> list = ViewModel.Foundations.ToList();
		List<(Autodesk.Revit.DB.View, Autodesk.Revit.DB.View, Autodesk.Revit.DB.View)> list2 = new List<(Autodesk.Revit.DB.View, Autodesk.Revit.DB.View, Autodesk.Revit.DB.View)>();
		using Transaction transaction = new Transaction(d4ey2xt4xw, "Tạo chi tiết móng");
		try
		{
			transaction.Start();
			if (!(d4ey2xt4xw.ActiveView is ViewPlan viewPlan_))
			{
				qtnyc1ihEn("Vui lòng chạy công cụ trên mặt bằng.", StatusLevel.Warning);
				transaction.RollBack();
				return;
			}
			foreach (FoundationSectionItem item in list)
			{
				UKRyJXN9lT(item, viewPlan_, value, list2);
			}
			if (list2.Count == 0)
			{
				transaction.RollBack();
				qtnyc1ihEn("Không tạo được view nào. Kiểm tra lại.", StatusLevel.Warning);
				return;
			}
			mebyDxwntA(value.Sheet, list2);
			transaction.Commit();
		}
		catch (Exception ex)
		{
			if (transaction.GetStatus() == TransactionStatus.Started)
			{
				transaction.RollBack();
			}
			qtnyc1ihEn("Lỗi: " + ex.Message, StatusLevel.Error);
			return;
		}
		qtnyc1ihEn($"Đã tạo thành công {list2.Count} nhóm view chi tiết.", StatusLevel.Success);
	}

	private bool luUyZ0auCl(out BVAWrrTOmGFn4OpFMaO3 bvawrrTOmGFn4OpFMaO3_0)
	{
		bvawrrTOmGFn4OpFMaO3_0 = default;
		ViewFamilyType viewFamilyType = fXAyQI4oOG<ViewFamilyType>((Selector)CalloutTypeComboBox);
		ViewFamilyType viewFamilyType2 = fXAyQI4oOG<ViewFamilyType>((Selector)SectionTypeComboBox);
		Autodesk.Revit.DB.View calloutTemplate = fXAyQI4oOG<Autodesk.Revit.DB.View>((Selector)CalloutTemplateComboBox);
		Autodesk.Revit.DB.View sectionTemplate = fXAyQI4oOG<Autodesk.Revit.DB.View>((Selector)SectionTemplateComboBox);
		ViewSheet sheet = fXAyQI4oOG<ViewSheet>((Selector)SheetComboBox);
		string text = CalloutNameTextBox.Text ?? string.Empty;
		string text2 = SectionNameTextBox.Text ?? string.Empty;
		string string_ = Section2NameTextBox.Text ?? string.Empty;
		if (viewFamilyType == null || viewFamilyType2 == null || string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2))
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT-Structural", "Vui long chon day du cac tuy chon bat buoc.");
			return false;
		}
		if (!HViybccsIM(OffsetTextBox.Text, out var double_) || !HViybccsIM(FarClipOffsetTextBox.Text, out var double_2))
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT-Structural", "Gia tri offset phai la so.");
			return false;
		}
		int int_ = ((ViewModel.CalloutScale <= 0) ? 25 : ViewModel.CalloutScale);
		int int_2 = ((ViewModel.SectionScale <= 0) ? 25 : ViewModel.SectionScale);
		bvawrrTOmGFn4OpFMaO3_0 = new BVAWrrTOmGFn4OpFMaO3(viewFamilyType, viewFamilyType2, calloutTemplate, sectionTemplate, sheet, text, text2, string_, zbhyvgdlpm(double_), zbhyvgdlpm(double_2), int_, int_2);
		return true;
	}

	private void cxYyPS3RXA(BVAWrrTOmGFn4OpFMaO3 bvawrrTOmGFn4OpFMaO3_0)
	{
		gJTyfRuqg3.ConfigVersion = 2;
		gJTyfRuqg3.CalloutTypeId = bvawrrTOmGFn4OpFMaO3_0.CalloutType.Id.bqynAg4Pog4();
		FoundationDetailConfig foundationDetailConfig = gJTyfRuqg3;
		cQF8bRTOepjjPAZLCWEO obj = ((Selector)CalloutTypeComboBox).SelectedItem as cQF8bRTOepjjPAZLCWEO;
		object obj2;
		if (obj != null)
		{
			obj2 = obj.DisplayName;
			if (obj2 != null)
			{
				goto IL_005e;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = bvawrrTOmGFn4OpFMaO3_0.CalloutType.Name;
		goto IL_005e;
		IL_00af:
		FoundationDetailConfig foundationDetailConfig2;
		object obj3;
		foundationDetailConfig2.SectionTypeName = (string?)obj3;
		gJTyfRuqg3.CalloutTemplateId = bvawrrTOmGFn4OpFMaO3_0.CalloutTemplate?.Id.bqynAg4Pog4();
		FoundationDetailConfig foundationDetailConfig3 = gJTyfRuqg3;
		object obj5;
		if (bvawrrTOmGFn4OpFMaO3_0.CalloutTemplate != null)
		{
			cQF8bRTOepjjPAZLCWEO obj4 = ((Selector)CalloutTemplateComboBox).SelectedItem as cQF8bRTOepjjPAZLCWEO;
			if (obj4 == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = obj4.DisplayName;
				if (obj5 != null)
				{
					goto IL_010d;
				}
			}
			obj5 = bvawrrTOmGFn4OpFMaO3_0.CalloutTemplate.Name;
		}
		else
		{
			obj5 = null;
		}
		goto IL_010d;
		IL_0171:
		FoundationDetailConfig foundationDetailConfig4;
		object obj6;
		foundationDetailConfig4.SectionTemplateName = (string?)obj6;
		gJTyfRuqg3.SheetId = bvawrrTOmGFn4OpFMaO3_0.Sheet?.Id.bqynAg4Pog4();
		FoundationDetailConfig foundationDetailConfig5 = gJTyfRuqg3;
		object obj8;
		if (bvawrrTOmGFn4OpFMaO3_0.Sheet != null)
		{
			cQF8bRTOepjjPAZLCWEO obj7 = ((Selector)SheetComboBox).SelectedItem as cQF8bRTOepjjPAZLCWEO;
			if (obj7 == null)
			{
				obj8 = null;
			}
			else
			{
				obj8 = obj7.DisplayName;
				if (obj8 != null)
				{
					goto IL_01e6;
				}
			}
			obj8 = bvawrrTOmGFn4OpFMaO3_0.Sheet.SheetNumber + " - " + bvawrrTOmGFn4OpFMaO3_0.Sheet.Name;
		}
		else
		{
			obj8 = null;
		}
		goto IL_01e6;
		IL_01e6:
		foundationDetailConfig5.SheetName = (string?)obj8;
		gJTyfRuqg3.CalloutName = bvawrrTOmGFn4OpFMaO3_0.CalloutName;
		gJTyfRuqg3.SectionName = bvawrrTOmGFn4OpFMaO3_0.SectionName;
		gJTyfRuqg3.Section2Name = bvawrrTOmGFn4OpFMaO3_0.Section2Name;
		gJTyfRuqg3.OffsetMm = Math.Round(NQqyBiYWri(bvawrrTOmGFn4OpFMaO3_0.OffsetFeet), 2);
		gJTyfRuqg3.FarClipOffsetMm = Math.Round(NQqyBiYWri(bvawrrTOmGFn4OpFMaO3_0.FarClipOffsetFeet), 2);
		gJTyfRuqg3.SectionCutOffsetMm = ViewModel.SectionCutOffset;
		gJTyfRuqg3.CalloutScale = bvawrrTOmGFn4OpFMaO3_0.CalloutScale;
		gJTyfRuqg3.SectionScale = bvawrrTOmGFn4OpFMaO3_0.SectionScale;
		gJTyfRuqg3.TwoSectionsFoundations = (from f in ViewModel.Foundations
			where f.IsCreateTwoSections
			select f.Name).ToList();
		gJTyfRuqg3.FoundationItems = ViewModel.Foundations.Select((FoundationSectionItem f) => new FoundationItemConfig
		{
			Name = (f.Name ?? string.Empty),
			IsCreateTwoSections = f.IsCreateTwoSections,
			SelectedEdgeIndex = ((f.SelectedEdge != null) ? f.Edges.IndexOf(f.SelectedEdge) : (-1)),
			SelectedEdge2Index = ((f.SelectedEdge2 == null) ? (-1) : f.Edges.IndexOf(f.SelectedEdge2))
		}).ToList();
		return;
		IL_005e:
		foundationDetailConfig.CalloutTypeName = (string?)obj2;
		gJTyfRuqg3.SectionTypeId = bvawrrTOmGFn4OpFMaO3_0.SectionType.Id.bqynAg4Pog4();
		foundationDetailConfig2 = gJTyfRuqg3;
		cQF8bRTOepjjPAZLCWEO obj9 = ((Selector)SectionTypeComboBox).SelectedItem as cQF8bRTOepjjPAZLCWEO;
		if (obj9 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = obj9.DisplayName;
			if (obj3 != null)
			{
				goto IL_00af;
			}
		}
		obj3 = bvawrrTOmGFn4OpFMaO3_0.SectionType.Name;
		goto IL_00af;
		IL_010d:
		foundationDetailConfig3.CalloutTemplateName = (string?)obj5;
		gJTyfRuqg3.SectionTemplateId = bvawrrTOmGFn4OpFMaO3_0.SectionTemplate?.Id.bqynAg4Pog4();
		foundationDetailConfig4 = gJTyfRuqg3;
		if (bvawrrTOmGFn4OpFMaO3_0.SectionTemplate != null)
		{
			cQF8bRTOepjjPAZLCWEO obj10 = ((Selector)SectionTemplateComboBox).SelectedItem as cQF8bRTOepjjPAZLCWEO;
			if (obj10 != null)
			{
				obj6 = obj10.DisplayName;
				if (obj6 != null)
				{
					goto IL_0171;
				}
			}
			else
			{
				obj6 = null;
			}
			obj6 = bvawrrTOmGFn4OpFMaO3_0.SectionTemplate.Name;
		}
		else
		{
			obj6 = null;
		}
		goto IL_0171;
	}

	private void jAlyRbhrDe(BVAWrrTOmGFn4OpFMaO3 bvawrrTOmGFn4OpFMaO3_0)
	{
		cxYyPS3RXA(bvawrrTOmGFn4OpFMaO3_0);
		string name = (string.IsNullOrWhiteSpace(ViewModel.SelectedConfigName) ? "Default" : ViewModel.SelectedConfigName.Trim());
		gJTyfRuqg3.Save(name, out var _);
	}

	private void UKRyJXN9lT(FoundationSectionItem foundationSectionItem_0, ViewPlan viewPlan_0, BVAWrrTOmGFn4OpFMaO3 bvawrrTOmGFn4OpFMaO3_0, List<(Autodesk.Revit.DB.View?, Autodesk.Revit.DB.View?, Autodesk.Revit.DB.View?)> createdViewPairs)
	{
		Element foundation = foundationSectionItem_0.Foundation;
		string mark = zUgywShABU(foundation, BuiltInParameter.DOOR_NUMBER, $"ID_{foundation.Id.bqynAg4Pog4()}");
		BoundingBoxXYZ boundingBoxXYZ = foundation.get_BoundingBox((Autodesk.Revit.DB.View)viewPlan_0) ?? foundation.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		XYZ min = boundingBoxXYZ.Min;
		XYZ max = boundingBoxXYZ.Max;
		XYZ center = new XYZ((min.X + max.X) * 0.5, (min.Y + max.Y) * 0.5, (min.Z + max.Z) * 0.5);
		try
		{
			Options options = new Options
			{
				ComputeReferences = false
			};
			GeometryElement geometryElement = foundation.get_Geometry(options);
			Solid solid = (((object)geometryElement == null) ? null : (from s in geometryElement.OfType<Solid>()
				where s != null && s.Volume > 1E-06
				orderby s.Volume descending
				select s).FirstOrDefault());
			if (solid != null)
			{
				center = solid.ComputeCentroid();
			}
		}
		catch
		{
		}
		Autodesk.Revit.DB.View view = CreateCalloutView(viewPlan_0, bvawrrTOmGFn4OpFMaO3_0, mark, min, max);
		Autodesk.Revit.DB.View view2 = CreateSectionView(bvawrrTOmGFn4OpFMaO3_0, bvawrrTOmGFn4OpFMaO3_0.SectionName, mark, min, max, center, foundationSectionItem_0.SelectedEdge);
		Autodesk.Revit.DB.View view3 = null;
		if (foundationSectionItem_0.IsCreateTwoSections && foundationSectionItem_0.SelectedEdge2 != null)
		{
			view3 = CreateSectionView(bvawrrTOmGFn4OpFMaO3_0, bvawrrTOmGFn4OpFMaO3_0.Section2Name, mark, min, max, center, foundationSectionItem_0.SelectedEdge2);
		}
		if (view != null || view2 != null || view3 != null)
		{
			createdViewPairs.Add((view, view2, view3));
		}
	}

	private Autodesk.Revit.DB.View? CreateCalloutView(ViewPlan parentView, BVAWrrTOmGFn4OpFMaO3 context, string mark, XYZ min, XYZ max)
	{
		try
		{
			double offsetFeet = context.OffsetFeet;
			XYZ point = new XYZ(min.X - offsetFeet, min.Y - offsetFeet, 0.0);
			XYZ point2 = new XYZ(max.X + offsetFeet, max.Y + offsetFeet, 0.0);
			Autodesk.Revit.DB.View view = ViewSection.CreateCallout(d4ey2xt4xw, parentView.Id, context.CalloutType.Id, point, point2);
			if (view != null)
			{
				ryWyhXPIis(view, oVUyGLFkcp(context.CalloutName, mark));
				if (context.CalloutTemplate != null)
				{
					view.ViewTemplateId = context.CalloutTemplate.Id;
				}
				try
				{
					view.Scale = context.CalloutScale;
				}
				catch
				{
				}
				return view;
			}
			return null;
		}
		catch (Exception exception_)
		{
			b3WyTBvovi("CreateCalloutView", exception_);
		}
		return null;
	}

	private Autodesk.Revit.DB.View? CreateSectionView(BVAWrrTOmGFn4OpFMaO3 context, string nameTemplate, string mark, XYZ min, XYZ max, XYZ center, FoundationEdgeItem selectedEdge)
	{
		try
		{
			double num = max.X - min.X;
			double num2 = max.Y - min.Y;
			double num3 = max.Z - min.Z;
			if (!(num3 >= 0.001))
			{
				num3 = 0.1;
			}
			XYZ xYZ;
			double num4;
			double num5;
			if (selectedEdge == null)
			{
				if (num >= num2)
				{
					xYZ = XYZ.BasisY;
					num4 = num2;
					num5 = num;
				}
				else
				{
					xYZ = XYZ.BasisX;
					num4 = num;
					num5 = num2;
				}
			}
			else
			{
				xYZ = (selectedEdge.EndPoint - selectedEdge.StartPoint).Normalize().CrossProduct(XYZ.BasisZ).Normalize();
				XYZ source = (center - selectedEdge.StartPoint).Normalize();
				if (!(xYZ.DotProduct(source) >= 0.0))
				{
					xYZ = -xYZ;
				}
				num4 = Math.Sqrt(num * num + num2 * num2);
				num5 = num4;
			}
			XYZ basisZ = XYZ.BasisZ;
			XYZ xYZ2 = basisZ.CrossProduct(xYZ);
			if (!(xYZ2.GetLength() >= 1E-06))
			{
				xYZ2 = xYZ.CrossProduct(basisZ);
			}
			xYZ2 = xYZ2.Normalize();
			Autodesk.Revit.DB.Transform transform = Autodesk.Revit.DB.Transform.CreateTranslation(XYZ.Zero);
			XYZ origin = center;
			if (selectedEdge != null)
			{
				double num6 = ViewModel.SectionCutOffset / 304.8;
				XYZ xYZ3 = new XYZ(selectedEdge.StartPoint.X, selectedEdge.StartPoint.Y, center.Z);
				double num7 = (center - xYZ3).DotProduct(xYZ);
				origin = center - num7 * xYZ + xYZ * num6;
			}
			transform.Origin = origin;
			transform.BasisX = xYZ2;
			transform.BasisY = basisZ;
			transform.BasisZ = xYZ;
			double offsetFeet = context.OffsetFeet;
			double num8 = context.FarClipOffsetFeet;
			if (!(num8 > 1E-06))
			{
				num8 = num5;
			}
			BoundingBoxXYZ sectionBox = new BoundingBoxXYZ
			{
				Min = new XYZ((0.0 - num4) / 2.0 - offsetFeet, (0.0 - num3) / 2.0 - offsetFeet, 0.0),
				Max = new XYZ(num4 / 2.0 + offsetFeet, num3 / 2.0 + offsetFeet, num8),
				Transform = transform
			};
			ViewSection viewSection = ((context.SectionType.ViewFamily == ViewFamily.Section) ? ViewSection.CreateSection(d4ey2xt4xw, context.SectionType.Id, sectionBox) : ViewSection.CreateDetail(d4ey2xt4xw, context.SectionType.Id, sectionBox));
			if (viewSection != null)
			{
				ryWyhXPIis(viewSection, oVUyGLFkcp(nameTemplate, mark));
				if (context.SectionTemplate != null)
				{
					viewSection.ViewTemplateId = context.SectionTemplate.Id;
				}
				try
				{
					viewSection.Scale = context.SectionScale;
				}
				catch
				{
				}
				Parameter parameter = ((Element)viewSection).get_Parameter(BuiltInParameter.VIEWER_BOUND_OFFSET_FAR);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(context.FarClipOffsetFeet);
				}
				return viewSection;
			}
			return null;
		}
		catch (Exception exception_)
		{
			b3WyTBvovi("CreateSectionView", exception_);
			return null;
		}
	}

	private void mebyDxwntA(ViewSheet? viewSheet_0, List<(Autodesk.Revit.DB.View?, Autodesk.Revit.DB.View?, Autodesk.Revit.DB.View?)> viewPairs)
	{
		if (viewSheet_0 == null || viewPairs.Count == 0)
		{
			return;
		}
		double num = 2.0;
		try
		{
			Parameter parameter = ((Element)viewSheet_0).get_Parameter(BuiltInParameter.SHEET_WIDTH);
			if (parameter != null && parameter.StorageType == StorageType.Double)
			{
				Math.Max(0.5, parameter.AsDouble() - 0.5);
			}
			Parameter parameter2 = ((Element)viewSheet_0).get_Parameter(BuiltInParameter.SHEET_HEIGHT);
			if (parameter2 != null && parameter2.StorageType == StorageType.Double)
			{
				num = Math.Max(0.5, parameter2.AsDouble() - 0.5);
			}
		}
		catch
		{
		}
		List<zsalG6T7dLK28tPrLqOg> list = new List<zsalG6T7dLK28tPrLqOg>();
		foreach (var viewPair in viewPairs)
		{
			Viewport viewport = null;
			Viewport viewport2 = null;
			Viewport viewport3 = null;
			double num2 = 0.0;
			double calloutH = 0.0;
			double num3 = 0.0;
			double sectionH = 0.0;
			double num4 = 0.0;
			double section2H = 0.0;
			if (viewPair.Item1 != null && Viewport.CanAddViewToSheet(d4ey2xt4xw, viewSheet_0.Id, viewPair.Item1.Id))
			{
				viewport = Viewport.Create(d4ey2xt4xw, viewSheet_0.Id, viewPair.Item1.Id, XYZ.Zero);
			}
			if (viewPair.Item2 != null && Viewport.CanAddViewToSheet(d4ey2xt4xw, viewSheet_0.Id, viewPair.Item2.Id))
			{
				viewport2 = Viewport.Create(d4ey2xt4xw, viewSheet_0.Id, viewPair.Item2.Id, XYZ.Zero);
			}
			if (viewPair.Item3 != null && Viewport.CanAddViewToSheet(d4ey2xt4xw, viewSheet_0.Id, viewPair.Item3.Id))
			{
				viewport3 = Viewport.Create(d4ey2xt4xw, viewSheet_0.Id, viewPair.Item3.Id, XYZ.Zero);
			}
			d4ey2xt4xw.Regenerate();
			if (viewport != null)
			{
				Outline boxOutline = viewport.GetBoxOutline();
				num2 = boxOutline.MaximumPoint.X - boxOutline.MinimumPoint.X;
				calloutH = boxOutline.MaximumPoint.Y - boxOutline.MinimumPoint.Y;
			}
			if (viewport2 != null)
			{
				Outline boxOutline2 = viewport2.GetBoxOutline();
				num3 = boxOutline2.MaximumPoint.X - boxOutline2.MinimumPoint.X;
				sectionH = boxOutline2.MaximumPoint.Y - boxOutline2.MinimumPoint.Y;
			}
			if (viewport3 != null)
			{
				Outline boxOutline3 = viewport3.GetBoxOutline();
				num4 = boxOutline3.MaximumPoint.X - boxOutline3.MinimumPoint.X;
				section2H = boxOutline3.MaximumPoint.Y - boxOutline3.MinimumPoint.Y;
			}
			double num5 = Math.Max(num2, Math.Max(num3, num4));
			if (num5 > 0.0)
			{
				list.Add(new zsalG6T7dLK28tPrLqOg
				{
					VpCallout = viewport,
					CalloutW = num2,
					CalloutH = calloutH,
					VpSection = viewport2,
					SectionW = num3,
					SectionH = sectionH,
					VpSection2 = viewport3,
					Section2W = num4,
					Section2H = section2H,
					ColWidth = num5
				});
			}
		}
		double o6gTO8bXa3X = 0.5;
		double JpBTOSgF0x9 = num - 0.5;
		double dIXTO5d722J = 0.2;
		double KDxTOWZ3TG7 = 0.2;
		double a4WTOuVcvfD = o6gTO8bXa3X;
		List<zsalG6T7dLK28tPrLqOg> V8DTOyqlNEE = new List<zsalG6T7dLK28tPrLqOg>();
		Action action = () =>
		{
			if (V8DTOyqlNEE.Count != 0)
			{
				double num6 = (V8DTOyqlNEE.Any((zsalG6T7dLK28tPrLqOg v) => v.VpCallout != null) ? V8DTOyqlNEE.Max((zsalG6T7dLK28tPrLqOg v) => v.CalloutH) : 0.0);
				double num7 = (V8DTOyqlNEE.Any((zsalG6T7dLK28tPrLqOg v) => v.VpSection != null) ? V8DTOyqlNEE.Max((zsalG6T7dLK28tPrLqOg v) => v.SectionH) : 0.0);
				double num8 = (V8DTOyqlNEE.Any((zsalG6T7dLK28tPrLqOg v) => v.VpSection2 != null) ? V8DTOyqlNEE.Max((zsalG6T7dLK28tPrLqOg v) => v.Section2H) : 0.0);
				double num9 = JpBTOSgF0x9 - num6 - KDxTOWZ3TG7;
				double num10 = num9 - num7 - KDxTOWZ3TG7;
				double num11 = o6gTO8bXa3X;
				foreach (zsalG6T7dLK28tPrLqOg item in V8DTOyqlNEE)
				{
					double x = num11 + item.ColWidth / 2.0;
					if (item.VpCallout != null)
					{
						item.VpCallout.SetBoxCenter(new XYZ(x, JpBTOSgF0x9 - item.CalloutH / 2.0, 0.0));
					}
					if (item.VpSection != null)
					{
						item.VpSection.SetBoxCenter(new XYZ(x, num9 - item.SectionH / 2.0, 0.0));
					}
					if (item.VpSection2 != null)
					{
						item.VpSection2.SetBoxCenter(new XYZ(x, num10 - item.Section2H / 2.0, 0.0));
					}
					num11 += item.ColWidth + dIXTO5d722J;
				}
				JpBTOSgF0x9 = num10 - num8 - KDxTOWZ3TG7;
				V8DTOyqlNEE.Clear();
				a4WTOuVcvfD = o6gTO8bXa3X;
			}
		};
		foreach (zsalG6T7dLK28tPrLqOg item2 in list)
		{
			V8DTOyqlNEE.Add(item2);
			a4WTOuVcvfD += item2.ColWidth + dIXTO5d722J;
		}
		action();
	}

	private static bool HViybccsIM(string? string_0, out double double_0)
	{
		if (!double.TryParse(string_0, NumberStyles.Float, CultureInfo.InvariantCulture, out double_0))
		{
			return double.TryParse(string_0, NumberStyles.Float, CultureInfo.CurrentCulture, out double_0);
		}
		return true;
	}

	private static double zbhyvgdlpm(double double_0)
	{
		return double_0 / 304.8;
	}

	private static double NQqyBiYWri(double double_0)
	{
		return double_0 * 304.8;
	}

	private static string oVUyGLFkcp(object object_2, string string_0)
	{
		return ((string)(object_2 ?? string.Empty)).Replace("{Mark}", string_0);
	}

	private void ryWyhXPIis(Autodesk.Revit.DB.View view_0, string string_0)
	{
		if (view_0 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		try
		{
			view_0.Name = string_0;
		}
		catch
		{
			string text = string_0;
			int num = 0;
			bool flag = false;
			Match match = Regex.Match(string_0, "^(.*?)(\\d+)$");
			if (!match.Success)
			{
				text = string_0 + "_";
			}
			else
			{
				text = match.Groups[1].Value;
				if (int.TryParse(match.Groups[2].Value, out var result))
				{
					num = result;
					flag = true;
				}
			}
			for (int i = 1; i <= 50; i++)
			{
				try
				{
					view_0.Name = (flag ? $"{text}{num + i}" : $"{text}{i}");
					break;
				}
				catch
				{
				}
			}
		}
	}

	private static string zUgywShABU(Element element_0, BuiltInParameter builtInParameter_0, object object_2)
	{
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter != null && parameter.HasValue)
		{
			string text = parameter.AsString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
		}
		return (string)object_2;
	}

	private static T? fXAyQI4oOG<T>(Selector selector_0) where T : Element
	{
		if (!(selector_0.SelectedItem is cQF8bRTOepjjPAZLCWEO cQF8bRTOepjjPAZLCWEO2))
		{
			return null;
		}
		return cQF8bRTOepjjPAZLCWEO2.Element as T;
	}


	[CompilerGenerated]
	private void K2Myr2C6T5(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsCreateTwoSections")
		{
			qV1yCZI03y();
		}
	}

	[CompilerGenerated]
	private void epWyXw99yh(object sender, RoutedEventArgs e)
	{
		gDXyL61bEn();
	}

	internal static bool q89iqSh1z9ZPbBGfN2ie()
	{
		return bEP4jhh1tDHjaouXJIo2 == null;
	}
}

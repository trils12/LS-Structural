using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.McdCot;

public class AutoDimRebarMcdColumnViewModel : INotifyPropertyChanged
{
	private UIDocument fVuC6FHd1sv;

	private Document eN2C6Y5pS6X;

	private AutoDimRebarMcdColumnSettings sctC6dYNpFc = new AutoDimRebarMcdColumnSettings();

	private AutoDimRebarMcdColumnHandler lJ1C6pMWSdq;

	private ExternalEvent fVTC6tdr5vF;

	private bool zuPC6zRIYLG;

	[CompilerGenerated]
	private Action B0lCrVqgR6B;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<DimensionType>> Jo2CrnHvMHV;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> kpSCrsi9RO3;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<Element>> BTcCrHhsYQl;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> UIwCrUMfvWd;

	private bool v5JCrL3AKaP;

	private ElementDisplayItem<DimensionType> k1sCrCt3D3R;

	private ElementDisplayItem<FamilySymbol> wS3Cri7N1Lr;

	private ElementDisplayItem<FamilySymbol> IAcCreutalT;

	private ElementDisplayItem<Element> verCrlQgYYT;

	private ElementDisplayItem<FamilySymbol> DEqCrMxic4J;

	[CompilerGenerated]
	private ObservableCollection<string> tL2Cr9BOyX3 = new ObservableCollection<string>();

	private string GbACrx4qGn3;

	private string Uy5CrmtefaY = "Default";

	private string bmVCrj8vEaV;

	[CompilerGenerated]
	private ICommand VDECrNq1JDG;

	[CompilerGenerated]
	private ICommand y63CrcauLre;

	[CompilerGenerated]
	private ICommand GPCCrT32si2;

	[CompilerGenerated]
	private ICommand rBqCr3HeNo9;

	[CompilerGenerated]
	private ICommand djuCrZoIqpP;

	[CompilerGenerated]
	private ICommand ORECrPQkNdE;

	[CompilerGenerated]
	private ICommand F1BCrRe7TOB;

	[CompilerGenerated]
	private ICommand aVhCrJTxecc;

	[CompilerGenerated]
	private ICommand BlrCrDMAwFm;

	private static object EAGVwRwkg1GjDndLh0NS;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return B0lCrVqgR6B;
		}
		[CompilerGenerated]
		set
		{
			B0lCrVqgR6B = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<DimensionType>> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return Jo2CrnHvMHV;
		}
		[CompilerGenerated]
		set
		{
			Jo2CrnHvMHV = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> TagTypes
	{
		[CompilerGenerated]
		get
		{
			return kpSCrsi9RO3;
		}
		[CompilerGenerated]
		set
		{
			kpSCrsi9RO3 = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<Element>> BendingDetailTypes
	{
		[CompilerGenerated]
		get
		{
			return BTcCrHhsYQl;
		}
		[CompilerGenerated]
		set
		{
			BTcCrHhsYQl = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> BreakLineFamilies
	{
		[CompilerGenerated]
		get
		{
			return UIwCrUMfvWd;
		}
		[CompilerGenerated]
		set
		{
			UIwCrUMfvWd = value;
		}
	}

	public bool IsBendingDetailSupported
	{
		get
		{
			return v5JCrL3AKaP;
		}
		set
		{
			v5JCrL3AKaP = value;
			gZlC68TZDDf("IsBendingDetailSupported");
		}
	}

	public ElementDisplayItem<DimensionType> SelectedDimensionType
	{
		get
		{
			return k1sCrCt3D3R;
		}
		set
		{
			k1sCrCt3D3R = value;
			gZlC68TZDDf("SelectedDimensionType");
			if (value != null)
			{
				sctC6dYNpFc.SelectedDimensionTypeName = value.DisplayName;
			}
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedStirrupTagType
	{
		get
		{
			return wS3Cri7N1Lr;
		}
		set
		{
			wS3Cri7N1Lr = value;
			gZlC68TZDDf("SelectedStirrupTagType");
			if (value != null)
			{
				sctC6dYNpFc.SelectedStirrupTagTypeName = value.DisplayName;
			}
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedMainBarTagType
	{
		get
		{
			return IAcCreutalT;
		}
		set
		{
			IAcCreutalT = value;
			gZlC68TZDDf("SelectedMainBarTagType");
			if (value != null)
			{
				sctC6dYNpFc.SelectedMainBarTagTypeName = value.DisplayName;
			}
		}
	}

	public ElementDisplayItem<Element> SelectedBendingDetailType
	{
		get
		{
			return verCrlQgYYT;
		}
		set
		{
			verCrlQgYYT = value;
			gZlC68TZDDf("SelectedBendingDetailType");
			if (value != null)
			{
				sctC6dYNpFc.SelectedBendingDetailTypeName = value.DisplayName;
			}
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedBreakLineFamily
	{
		get
		{
			return DEqCrMxic4J;
		}
		set
		{
			DEqCrMxic4J = value;
			gZlC68TZDDf("SelectedBreakLineFamily");
			if (value != null)
			{
				sctC6dYNpFc.SelectedBreakLineFamilyName = value.DisplayName;
			}
		}
	}

	public bool IsDimStirrupZone
	{
		get
		{
			return sctC6dYNpFc.IsDimStirrupZone;
		}
		set
		{
			sctC6dYNpFc.IsDimStirrupZone = value;
			gZlC68TZDDf("IsDimStirrupZone");
		}
	}

	public double DimStirrupZoneOffsetX
	{
		get
		{
			return sctC6dYNpFc.DimStirrupZoneOffsetX;
		}
		set
		{
			sctC6dYNpFc.DimStirrupZoneOffsetX = value;
			gZlC68TZDDf("DimStirrupZoneOffsetX");
		}
	}

	public bool IsDimFoundationHeight
	{
		get
		{
			return sctC6dYNpFc.IsDimFoundationHeight;
		}
		set
		{
			sctC6dYNpFc.IsDimFoundationHeight = value;
			gZlC68TZDDf("IsDimFoundationHeight");
		}
	}

	public bool IsDimContinuousHeight
	{
		get
		{
			return sctC6dYNpFc.IsDimContinuousHeight;
		}
		set
		{
			sctC6dYNpFc.IsDimContinuousHeight = value;
			gZlC68TZDDf("IsDimContinuousHeight");
		}
	}

	public double DimContinuousOffsetX
	{
		get
		{
			return sctC6dYNpFc.DimContinuousOffsetX;
		}
		set
		{
			sctC6dYNpFc.DimContinuousOffsetX = value;
			gZlC68TZDDf("DimContinuousOffsetX");
		}
	}

	public bool IsTagStirrupZone
	{
		get
		{
			return sctC6dYNpFc.IsTagStirrupZone;
		}
		set
		{
			sctC6dYNpFc.IsTagStirrupZone = value;
			gZlC68TZDDf("IsTagStirrupZone");
		}
	}

	public double StirrupTagOffsetX
	{
		get
		{
			return sctC6dYNpFc.StirrupTagOffsetX;
		}
		set
		{
			sctC6dYNpFc.StirrupTagOffsetX = value;
			gZlC68TZDDf("StirrupTagOffsetX");
		}
	}

	public double StirrupTagOffsetY
	{
		get
		{
			return sctC6dYNpFc.StirrupTagOffsetY;
		}
		set
		{
			sctC6dYNpFc.StirrupTagOffsetY = value;
			gZlC68TZDDf("StirrupTagOffsetY");
		}
	}

	public bool IsCreateBendingDetail
	{
		get
		{
			return sctC6dYNpFc.IsCreateBendingDetail;
		}
		set
		{
			sctC6dYNpFc.IsCreateBendingDetail = value;
			gZlC68TZDDf("IsCreateBendingDetail");
		}
	}

	public double BendingDetailOffsetX
	{
		get
		{
			return sctC6dYNpFc.BendingDetailOffsetX;
		}
		set
		{
			sctC6dYNpFc.BendingDetailOffsetX = value;
			gZlC68TZDDf("BendingDetailOffsetX");
		}
	}

	public double BendingDetailSpacingX
	{
		get
		{
			return sctC6dYNpFc.BendingDetailSpacingX;
		}
		set
		{
			sctC6dYNpFc.BendingDetailSpacingX = value;
			gZlC68TZDDf("BendingDetailSpacingX");
		}
	}

	public double MainBarTagOffsetX
	{
		get
		{
			return sctC6dYNpFc.MainBarTagOffsetX;
		}
		set
		{
			sctC6dYNpFc.MainBarTagOffsetX = value;
			gZlC68TZDDf("MainBarTagOffsetX");
		}
	}

	public double MainBarTagOffsetY
	{
		get
		{
			return sctC6dYNpFc.MainBarTagOffsetY;
		}
		set
		{
			sctC6dYNpFc.MainBarTagOffsetY = value;
			gZlC68TZDDf("MainBarTagOffsetY");
		}
	}

	public bool IsDrawBeamSlabLines
	{
		get
		{
			return sctC6dYNpFc.IsDrawBeamSlabLines;
		}
		set
		{
			sctC6dYNpFc.IsDrawBeamSlabLines = value;
			gZlC68TZDDf("IsDrawBeamSlabLines");
		}
	}

	public double BreakLineOffset
	{
		get
		{
			return sctC6dYNpFc.BreakLineOffset;
		}
		set
		{
			sctC6dYNpFc.BreakLineOffset = value;
			gZlC68TZDDf("BreakLineOffset");
		}
	}

	public bool IsDrawRebarEndSymbol
	{
		get
		{
			return sctC6dYNpFc.IsDrawRebarEndSymbol;
		}
		set
		{
			sctC6dYNpFc.IsDrawRebarEndSymbol = value;
			gZlC68TZDDf("IsDrawRebarEndSymbol");
		}
	}

	public double RebarEndSymbolSize
	{
		get
		{
			return sctC6dYNpFc.RebarEndSymbolSize;
		}
		set
		{
			sctC6dYNpFc.RebarEndSymbolSize = value;
			gZlC68TZDDf("RebarEndSymbolSize");
		}
	}

	public bool CleanupTags
	{
		get
		{
			return sctC6dYNpFc.CleanupTags;
		}
		set
		{
			sctC6dYNpFc.CleanupTags = value;
			gZlC68TZDDf("CleanupTags");
		}
	}

	public bool CleanupDimensions
	{
		get
		{
			return sctC6dYNpFc.CleanupDimensions;
		}
		set
		{
			sctC6dYNpFc.CleanupDimensions = value;
			gZlC68TZDDf("CleanupDimensions");
		}
	}

	public bool CleanupBendingDetails
	{
		get
		{
			return sctC6dYNpFc.CleanupBendingDetails;
		}
		set
		{
			sctC6dYNpFc.CleanupBendingDetails = value;
			gZlC68TZDDf("CleanupBendingDetails");
		}
	}

	public bool CleanupTextNotes
	{
		get
		{
			return sctC6dYNpFc.CleanupTextNotes;
		}
		set
		{
			sctC6dYNpFc.CleanupTextNotes = value;
			gZlC68TZDDf("CleanupTextNotes");
		}
	}

	public bool CleanupBreakLines
	{
		get
		{
			return sctC6dYNpFc.CleanupBreakLines;
		}
		set
		{
			sctC6dYNpFc.CleanupBreakLines = value;
			gZlC68TZDDf("CleanupBreakLines");
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return tL2Cr9BOyX3;
		}
		[CompilerGenerated]
		set
		{
			tL2Cr9BOyX3 = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return GbACrx4qGn3;
		}
		set
		{
			if (!(GbACrx4qGn3 != value))
			{
				return;
			}
			GbACrx4qGn3 = value;
			gZlC68TZDDf("SelectedConfigItem");
			if (!string.IsNullOrEmpty(value))
			{
				SelectedConfigName = value;
				if (!zuPC6zRIYLG && File.Exists(MQ8C6QUVDiS(value)))
				{
					xHlC62mtacy();
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return Uy5CrmtefaY;
		}
		set
		{
			if (Uy5CrmtefaY != value)
			{
				Uy5CrmtefaY = value;
				gZlC68TZDDf("SelectedConfigName");
			}
			if (SavedConfigs == null || !SavedConfigs.Contains(value))
			{
				if (GbACrx4qGn3 != null)
				{
					GbACrx4qGn3 = null;
					gZlC68TZDDf("SelectedConfigItem");
				}
			}
			else if (GbACrx4qGn3 != value)
			{
				SelectedConfigItem = value;
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return bmVCrj8vEaV;
		}
		set
		{
			bmVCrj8vEaV = value;
			gZlC68TZDDf("ConfigFolderPath");
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return VDECrNq1JDG;
		}
		[CompilerGenerated]
		private set
		{
			VDECrNq1JDG = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return y63CrcauLre;
		}
		[CompilerGenerated]
		private set
		{
			y63CrcauLre = value;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return GPCCrT32si2;
		}
		[CompilerGenerated]
		private set
		{
			GPCCrT32si2 = value;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return rBqCr3HeNo9;
		}
		[CompilerGenerated]
		private set
		{
			rBqCr3HeNo9 = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return djuCrZoIqpP;
		}
		[CompilerGenerated]
		private set
		{
			djuCrZoIqpP = value;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return ORECrPQkNdE;
		}
		[CompilerGenerated]
		private set
		{
			ORECrPQkNdE = value;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return F1BCrRe7TOB;
		}
		[CompilerGenerated]
		private set
		{
			F1BCrRe7TOB = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return aVhCrJTxecc;
		}
		[CompilerGenerated]
		private set
		{
			aVhCrJTxecc = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return BlrCrDMAwFm;
		}
		[CompilerGenerated]
		private set
		{
			BlrCrDMAwFm = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public AutoDimRebarMcdColumnViewModel(UIDocument uidocument_1)
	{
		fVuC6FHd1sv = uidocument_1;
		eN2C6Y5pS6X = uidocument_1.Document;
		z3gC6rkYONY();
		ey8C6XtEEDa();
		FUBC66IRb0V();
		xHlC62mtacy();
		lJ1C6pMWSdq = new AutoDimRebarMcdColumnHandler(this);
		try
		{
			fVTC6tdr5vF = ExternalEvent.Create(lJ1C6pMWSdq);
		}
		catch
		{
		}
		tEfC6Ruo1Hl();
	}

	private void tEfC6Ruo1Hl()
	{
		ExecuteCommand = new RelayCommand((object object_1) =>
		{
			AsSC6Srsh8R();
		});
		CloseCommand = new RelayCommand((object object_1) =>
		{
			CloseAction?.Invoke();
		});
		AddConfigCommand = new RelayCommand((object object_1) =>
		{
			zdKC6bHlwg2(null);
		});
		SaveSettingsCommand = new RelayCommand((object object_1) =>
		{
			jtvC6ve6B1i(null);
		});
		DeleteConfigCommand = new RelayCommand((object object_1) =>
		{
			S0MC6BXT3dT(null);
		});
		ImportConfigCommand = new RelayCommand((object object_1) =>
		{
			gH1C6G4kvrB(null);
		});
		ExportConfigCommand = new RelayCommand((object object_1) =>
		{
			KoMC6hSV1Xq(null);
		});
		MoveUpCommand = new RelayCommand((object object_1) =>
		{
			QIxC6woQjaq(-1);
		});
		MoveDownCommand = new RelayCommand((object object_1) =>
		{
			QIxC6woQjaq(1);
		});
	}

	private bool nNaC6JT00y6(string string_3)
	{
		try
		{
			string path = MQ8C6QUVDiS(string_3);
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			xtVC6IUioiG();
			string contents = JsonConvert.SerializeObject(sctC6dYNpFc, Formatting.Indented);
			File.WriteAllText(path, contents);
			return true;
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			return false;
		}
	}

	private AutoDimRebarMcdColumnSettings Y8wC6D7Y5xH(string string_3)
	{
		try
		{
			string path = MQ8C6QUVDiS(string_3);
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<AutoDimRebarMcdColumnSettings>(File.ReadAllText(path)) ?? new AutoDimRebarMcdColumnSettings();
			}
		}
		catch
		{
		}
		return new AutoDimRebarMcdColumnSettings();
	}

	private void zdKC6bHlwg2(object object_1)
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
		string selectedConfigName = SelectedConfigName;
		if (nNaC6JT00y6(selectedConfigName))
		{
			if (!SavedConfigs.Contains(selectedConfigName))
			{
				SavedConfigs.Add(selectedConfigName);
			}
			zuPC6zRIYLG = true;
			SelectedConfigItem = selectedConfigName;
			zuPC6zRIYLG = false;
			TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedTemplate, selectedConfigName));
		}
	}

	private void jtvC6ve6B1i(object object_1)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName) && nNaC6JT00y6(SelectedConfigName))
		{
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				SavedConfigs.Add(SelectedConfigName);
			}
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Đã cập nhật template: '" + SelectedConfigName + "'");
		}
	}

	private void S0MC6BXT3dT(object object_1)
	{
		if (string.IsNullOrEmpty(SelectedConfigItem))
		{
			return;
		}
		string selectedConfigItem = SelectedConfigItem;
		string path = MQ8C6QUVDiS(selectedConfigItem);
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
		SavedConfigs.Remove(selectedConfigItem);
		if (SavedConfigs.Any())
		{
			zuPC6zRIYLG = true;
			SelectedConfigItem = SavedConfigs.First();
			zuPC6zRIYLG = false;
		}
	}

	private void gH1C6G4kvrB(object object_1)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "JSON|*.json",
			Title = "Import Config"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
			string destFileName = MQ8C6QUVDiS(fileNameWithoutExtension);
			File.Copy(openFileDialog.FileName, destFileName, overwrite: true);
			if (!SavedConfigs.Contains(fileNameWithoutExtension))
			{
				SavedConfigs.Add(fileNameWithoutExtension);
			}
			zuPC6zRIYLG = true;
			SelectedConfigItem = fileNameWithoutExtension;
			zuPC6zRIYLG = false;
			xHlC62mtacy();
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, ex.Message);
		}
	}

	private void KoMC6hSV1Xq(object object_1)
	{
		if (string.IsNullOrEmpty(SelectedConfigItem))
		{
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "JSON|*.json",
			FileName = SelectedConfigItem + ".json",
			Title = "Export Config"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			string text = MQ8C6QUVDiS(SelectedConfigItem);
			if (File.Exists(text))
			{
				File.Copy(text, saveFileDialog.FileName, overwrite: true);
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, ex.Message);
		}
	}

	private void QIxC6woQjaq(int int_0)
	{
		if (!string.IsNullOrEmpty(SelectedConfigItem))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigItem);
			int num2 = num + int_0;
			if (num2 >= 0 && num2 < SavedConfigs.Count)
			{
				SavedConfigs.Move(num, num2);
			}
		}
	}

	private string MQ8C6QUVDiS(string string_3)
	{
		return Path.Combine(ConfigFolderPath ?? "", string_3 + ".json");
	}

	private void FUBC66IRb0V()
	{
		SavedConfigs.Clear();
		if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
		{
			foreach (string item in from f in Directory.GetFiles(ConfigFolderPath, "*.json")
				where !Path.GetFileName(f).Equals("machine.json", StringComparison.OrdinalIgnoreCase)
				select f)
			{
				SavedConfigs.Add(Path.GetFileNameWithoutExtension(item));
			}
		}
		if (SavedConfigs.Any() && string.IsNullOrEmpty(SelectedConfigItem))
		{
			zuPC6zRIYLG = true;
			SelectedConfigItem = SavedConfigs.First();
			zuPC6zRIYLG = false;
		}
	}

	private void z3gC6rkYONY()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
		ConfigFolderPath = Path.Combine(folderPath, "HtStructural", "AutoDimMcdColumn");
		string path = Path.Combine(ConfigFolderPath, "machine.json");
		try
		{
			if (File.Exists(path))
			{
				var anon = JsonConvert.DeserializeAnonymousType(File.ReadAllText(path), new
				{
					ConfigFolderPath = ""
				});
				if (!string.IsNullOrEmpty(anon?.ConfigFolderPath))
				{
					ConfigFolderPath = anon.ConfigFolderPath;
				}
			}
		}
		catch
		{
		}
		if (!Directory.Exists(ConfigFolderPath))
		{
			Directory.CreateDirectory(ConfigFolderPath);
		}
	}

	private void ey8C6XtEEDa()
	{
		DimensionTypes = new ObservableCollection<ElementDisplayItem<DimensionType>>(from DimensionType d in new FilteredElementCollector(eN2C6Y5pS6X).OfClass(typeof(DimensionType))
			where d.StyleType == DimensionStyleType.Linear
			select new ElementDisplayItem<DimensionType>(d.Name, d));
		Category vEoRiE19hqo = eN2C6Y5pS6X.Settings.Categories.get_Item(BuiltInCategory.OST_RebarTags);
		TagTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(from FamilySymbol fs in new FilteredElementCollector(eN2C6Y5pS6X).OfClass(typeof(FamilySymbol))
			where fs.Category != null && fs.Category.Id == vEoRiE19hqo.Id
			select new ElementDisplayItem<FamilySymbol>(fs.Name, fs));
		uKVC603O6Gf();
		BreakLineFamilies = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(from FamilySymbol fs in new FilteredElementCollector(eN2C6Y5pS6X).OfClass(typeof(FamilySymbol))
			where fs.Category != null && fs.Category.BuiltInCategory == BuiltInCategory.OST_DetailComponents && fs.Family.FamilyPlacementType == FamilyPlacementType.CurveBasedDetail
			select new ElementDisplayItem<FamilySymbol>(fs.FamilyName + ": " + fs.Name, fs));
	}

	private void uKVC603O6Gf()
	{
		try
		{
			Type type = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					string name = assembly.GetName().Name;
					if (!name.Equals("RevitAPI", StringComparison.OrdinalIgnoreCase) && !name.Equals("RevitAPIUI", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					string location = assembly.Location;
					if (!string.IsNullOrEmpty(location) && location.IndexOf("Autodesk", StringComparison.OrdinalIgnoreCase) >= 0 && location.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) < 0 && location.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) < 0)
					{
						Type type2 = assembly.GetType("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
						if (type2 != null && type2.FullName == "Autodesk.Revit.DB.Structure.RebarBendingDetailType")
						{
							type = type2;
							break;
						}
					}
				}
				catch
				{
				}
			}
			if (type == null)
			{
				assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly2 in assemblies)
				{
					try
					{
						string name2 = assembly2.GetName().Name;
						if (string.IsNullOrEmpty(name2) || name2.Contains("Proxy") || name2.Contains("TestRunner"))
						{
							continue;
						}
						string location2 = assembly2.Location;
						if (string.IsNullOrEmpty(location2) || (location2.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) < 0 && location2.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) < 0))
						{
							Type type3 = assembly2.GetType("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
							if (type3 != null && type3.FullName == "Autodesk.Revit.DB.Structure.RebarBendingDetailType")
							{
								type = type3;
								break;
							}
						}
					}
					catch
					{
					}
				}
			}
			if (!(type != null))
			{
				IsBendingDetailSupported = false;
				BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>();
				return;
			}
			IsBendingDetailSupported = true;
			IList<Element> source = new FilteredElementCollector(eN2C6Y5pS6X).OfClass(type).ToElements();
			BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>(source.Select((Element x) => new ElementDisplayItem<Element>(x.Name, x)));
		}
		catch
		{
			IsBendingDetailSupported = false;
			BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>();
		}
	}

	private void xHlC62mtacy()
	{
		sctC6dYNpFc = Y8wC6D7Y5xH(SelectedConfigName ?? "Default");
		DPxC6fncGP3();
	}

	private void DPxC6fncGP3()
	{
		gZlC68TZDDf("IsDimStirrupZone");
		gZlC68TZDDf("DimStirrupZoneOffsetX");
		gZlC68TZDDf("IsDimFoundationHeight");
		gZlC68TZDDf("IsDimContinuousHeight");
		gZlC68TZDDf("DimContinuousOffsetX");
		gZlC68TZDDf("IsTagStirrupZone");
		gZlC68TZDDf("StirrupTagOffsetX");
		gZlC68TZDDf("StirrupTagOffsetY");
		gZlC68TZDDf("IsCreateBendingDetail");
		gZlC68TZDDf("BendingDetailOffsetX");
		gZlC68TZDDf("BendingDetailSpacingX");
		gZlC68TZDDf("MainBarTagOffsetX");
		gZlC68TZDDf("MainBarTagOffsetY");
		gZlC68TZDDf("IsDrawBeamSlabLines");
		gZlC68TZDDf("BreakLineOffset");
		gZlC68TZDDf("IsDrawRebarEndSymbol");
		gZlC68TZDDf("RebarEndSymbolSize");
		gZlC68TZDDf("CleanupTags");
		gZlC68TZDDf("CleanupDimensions");
		gZlC68TZDDf("CleanupBendingDetails");
		gZlC68TZDDf("CleanupTextNotes");
		gZlC68TZDDf("CleanupBreakLines");
		if (DimensionTypes != null && DimensionTypes.Any())
		{
			SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> elementDisplayItem_5) => elementDisplayItem_5.DisplayName == sctC6dYNpFc.SelectedDimensionTypeName) ?? DimensionTypes.First();
		}
		if (TagTypes != null && TagTypes.Any())
		{
			SelectedStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_5) => elementDisplayItem_5.DisplayName == sctC6dYNpFc.SelectedStirrupTagTypeName) ?? TagTypes.First();
			SelectedMainBarTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_5) => elementDisplayItem_5.DisplayName == sctC6dYNpFc.SelectedMainBarTagTypeName) ?? TagTypes.First();
		}
		if (BendingDetailTypes != null && BendingDetailTypes.Any())
		{
			SelectedBendingDetailType = BendingDetailTypes.FirstOrDefault((ElementDisplayItem<Element> elementDisplayItem_5) => elementDisplayItem_5.DisplayName == sctC6dYNpFc.SelectedBendingDetailTypeName) ?? BendingDetailTypes.First();
		}
		if (BreakLineFamilies != null && BreakLineFamilies.Any())
		{
			SelectedBreakLineFamily = BreakLineFamilies.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_5) => elementDisplayItem_5.DisplayName == sctC6dYNpFc.SelectedBreakLineFamilyName) ?? BreakLineFamilies.First();
		}
	}

	private void xtVC6IUioiG()
	{
		if (SelectedDimensionType != null)
		{
			sctC6dYNpFc.SelectedDimensionTypeName = SelectedDimensionType.DisplayName;
		}
		if (SelectedStirrupTagType != null)
		{
			sctC6dYNpFc.SelectedStirrupTagTypeName = SelectedStirrupTagType.DisplayName;
		}
		if (SelectedMainBarTagType != null)
		{
			sctC6dYNpFc.SelectedMainBarTagTypeName = SelectedMainBarTagType.DisplayName;
		}
		if (SelectedBendingDetailType != null)
		{
			sctC6dYNpFc.SelectedBendingDetailTypeName = SelectedBendingDetailType.DisplayName;
		}
		if (SelectedBreakLineFamily != null)
		{
			sctC6dYNpFc.SelectedBreakLineFamilyName = SelectedBreakLineFamily.DisplayName;
		}
	}

	public void tKYC6y8p2Q2()
	{
		string text = (SelectedConfigName = ((!string.IsNullOrWhiteSpace(SelectedConfigName)) ? SelectedConfigName.Trim() : "Default"));
		nNaC6JT00y6(text);
		if (!SavedConfigs.Contains(text))
		{
			SavedConfigs.Add(text);
		}
	}

	private void AsSC6Srsh8R()
	{
		tKYC6y8p2Q2();
		lJ1C6pMWSdq.Request = McdColumnRequestId.Execute;
		fVTC6tdr5vF?.Raise();
	}

	public void AbFC6WC6sDH(UIDocument uidocument_1)
	{
		fVuC6FHd1sv = uidocument_1;
		eN2C6Y5pS6X = uidocument_1.Document;
		try
		{
			new AutoDimMcdColumnProcessor(fVuC6FHd1sv, sctC6dYNpFc).rEBCQ2LbqTP();
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", ex.Message);
		}
	}

	protected void gZlC68TZDDf([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	[CompilerGenerated]
	private void ChgC65H8t4y(object object_1)
	{
		AsSC6Srsh8R();
	}

	[CompilerGenerated]
	private void AYVC6uYBSKB(object object_1)
	{
		CloseAction?.Invoke();
	}

	[CompilerGenerated]
	private void dRrC618fSXH(object object_1)
	{
		zdKC6bHlwg2(null);
	}

	[CompilerGenerated]
	private void WyFC67SjPX2(object object_1)
	{
		jtvC6ve6B1i(null);
	}

	[CompilerGenerated]
	private void dFmC6Orr3RU(object object_1)
	{
		S0MC6BXT3dT(null);
	}

	[CompilerGenerated]
	private void aqOC6qAaknY(object object_1)
	{
		gH1C6G4kvrB(null);
	}

	[CompilerGenerated]
	private void ekRC6gT9aut(object object_1)
	{
		KoMC6hSV1Xq(null);
	}

	[CompilerGenerated]
	private void KmEC6ag328o(object object_1)
	{
		QIxC6woQjaq(-1);
	}

	[CompilerGenerated]
	private void pdTC6K01nGG(object object_1)
	{
		QIxC6woQjaq(1);
	}

	[CompilerGenerated]
	private bool vE1C6Ew5aZ8(ElementDisplayItem<DimensionType> elementDisplayItem_5)
	{
		return elementDisplayItem_5.DisplayName == sctC6dYNpFc.SelectedDimensionTypeName;
	}

	[CompilerGenerated]
	private bool nMPC64X7Rx0(ElementDisplayItem<FamilySymbol> elementDisplayItem_5)
	{
		return elementDisplayItem_5.DisplayName == sctC6dYNpFc.SelectedStirrupTagTypeName;
	}

	[CompilerGenerated]
	private bool MWnC6ocpivY(ElementDisplayItem<FamilySymbol> elementDisplayItem_5)
	{
		return elementDisplayItem_5.DisplayName == sctC6dYNpFc.SelectedMainBarTagTypeName;
	}

	[CompilerGenerated]
	private bool H3kC6kLqi1E(ElementDisplayItem<Element> elementDisplayItem_5)
	{
		return elementDisplayItem_5.DisplayName == sctC6dYNpFc.SelectedBendingDetailTypeName;
	}

	[CompilerGenerated]
	private bool RLOC6AI9Uae(ElementDisplayItem<FamilySymbol> elementDisplayItem_5)
	{
		return elementDisplayItem_5.DisplayName == sctC6dYNpFc.SelectedBreakLineFamilyName;
	}

	internal static bool zyhLlSwkaPfjbXvOuYnK()
	{
		return EAGVwRwkg1GjDndLh0NS == null;
	}
}

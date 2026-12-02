using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Column.McnCot;

public class AutoDimRebarMcnColumnViewModel : ObservableObject
{
	private UIDocument OhUCwKxofYU;

	private Document MF1CwEGmadl;

	private AutoDimRebarMcnColumnSettings WbhCw4Juw0c;

	private readonly AutoDimRebarMcnColumnHandler ajyCwoBPMBO;

	private readonly ExternalEvent UDRCwkVo8yZ;

	[CompilerGenerated]
	private Action NaHCwAWyRSV;

	[CompilerGenerated]
	private ICommand RrbCwFRyFtu;

	[CompilerGenerated]
	private ICommand bTWCwYB3JN7;

	[CompilerGenerated]
	private ICommand cc9CwdwyRcJ;

	[CompilerGenerated]
	private ICommand zp8CwpMSj1e;

	[CompilerGenerated]
	private ICommand WXYCwt0S0n8;

	[CompilerGenerated]
	private ICommand XfkCwzDJ88a;

	[CompilerGenerated]
	private ICommand j5dCQV7Shpk;

	[CompilerGenerated]
	private ICommand H7HCQn7bbxd;

	[CompilerGenerated]
	private ICommand qsACQskJIU1;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<DimensionType>> UDHCQHp6wMQ;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> p8ICQUtkaH8;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<Element>> Q9ACQLcJ2FD;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<TextNoteType>> ilrCQCW4Saq;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<GraphicsStyle>> C4aCQiwCij6;

	[CompilerGenerated]
	private bool KDhCQePxDMM;

	[CompilerGenerated]
	private ObservableCollection<string> JhtCQlCVfFJ = new ObservableCollection<string>();

	private bool RL2CQMb3lXg;

	private string RpZCQ9J3f8D;

	private string uy3CQxJxkV0 = "Default";

	private string e53CQmbPSsX;

	private ElementDisplayItem<DimensionType> bMwCQjeHW0C;

	private ElementDisplayItem<FamilySymbol> Db2CQNrBklt;

	private ElementDisplayItem<TextNoteType> vKmCQcgldbq;

	private ElementDisplayItem<GraphicsStyle> mIsCQT8mMpq;

	private ElementDisplayItem<Element> bxQCQ3Wcdvp;

	private ElementDisplayItem<FamilySymbol> kyKCQZOvAPw;

	private ElementDisplayItem<FamilySymbol> HmDCQPbiPkU;

	private ElementDisplayItem<TextNoteType> g2cCQRZbOyH;

	private static object nSW7BEwkbt3l8dbjnyFT;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return NaHCwAWyRSV;
		}
		[CompilerGenerated]
		set
		{
			NaHCwAWyRSV = value;
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return RrbCwFRyFtu;
		}
		[CompilerGenerated]
		private set
		{
			RrbCwFRyFtu = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return bTWCwYB3JN7;
		}
		[CompilerGenerated]
		private set
		{
			bTWCwYB3JN7 = value;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return cc9CwdwyRcJ;
		}
		[CompilerGenerated]
		private set
		{
			cc9CwdwyRcJ = value;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return zp8CwpMSj1e;
		}
		[CompilerGenerated]
		private set
		{
			zp8CwpMSj1e = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return WXYCwt0S0n8;
		}
		[CompilerGenerated]
		private set
		{
			WXYCwt0S0n8 = value;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return XfkCwzDJ88a;
		}
		[CompilerGenerated]
		private set
		{
			XfkCwzDJ88a = value;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return j5dCQV7Shpk;
		}
		[CompilerGenerated]
		private set
		{
			j5dCQV7Shpk = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return H7HCQn7bbxd;
		}
		[CompilerGenerated]
		private set
		{
			H7HCQn7bbxd = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return qsACQskJIU1;
		}
		[CompilerGenerated]
		private set
		{
			qsACQskJIU1 = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<DimensionType>> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return UDHCQHp6wMQ;
		}
		[CompilerGenerated]
		set
		{
			UDHCQHp6wMQ = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> TagTypes
	{
		[CompilerGenerated]
		get
		{
			return p8ICQUtkaH8;
		}
		[CompilerGenerated]
		set
		{
			p8ICQUtkaH8 = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<Element>> BendingDetailTypes
	{
		[CompilerGenerated]
		get
		{
			return Q9ACQLcJ2FD;
		}
		[CompilerGenerated]
		set
		{
			Q9ACQLcJ2FD = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<TextNoteType>> TextTypes
	{
		[CompilerGenerated]
		get
		{
			return ilrCQCW4Saq;
		}
		[CompilerGenerated]
		set
		{
			ilrCQCW4Saq = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<GraphicsStyle>> LineStyles
	{
		[CompilerGenerated]
		get
		{
			return C4aCQiwCij6;
		}
		[CompilerGenerated]
		set
		{
			C4aCQiwCij6 = value;
		}
	}

	public bool IsBendingDetailSupported
	{
		[CompilerGenerated]
		get
		{
			return KDhCQePxDMM;
		}
		[CompilerGenerated]
		set
		{
			KDhCQePxDMM = value;
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return JhtCQlCVfFJ;
		}
		[CompilerGenerated]
		set
		{
			JhtCQlCVfFJ = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return RpZCQ9J3f8D;
		}
		set
		{
			if (!(RpZCQ9J3f8D != value))
			{
				return;
			}
			RpZCQ9J3f8D = value;
			OnPropertyChanged("SelectedConfigItem");
			if (!string.IsNullOrEmpty(value))
			{
				SelectedConfigName = value;
				if (!RL2CQMb3lXg && File.Exists(WYuCwRshJoS(value)))
				{
					OtuCw0ngpcM();
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return uy3CQxJxkV0;
		}
		set
		{
			bool flag = uy3CQxJxkV0 != value;
			if (flag)
			{
				uy3CQxJxkV0 = value;
				OnPropertyChanged("SelectedConfigName");
			}
			if (SavedConfigs.Contains(value))
			{
				if (RpZCQ9J3f8D != value)
				{
					SelectedConfigItem = value;
				}
			}
			else if (RpZCQ9J3f8D != null)
			{
				SelectedConfigItem = null;
			}
			if (flag && !RL2CQMb3lXg && !string.IsNullOrEmpty(value) && File.Exists(WYuCwRshJoS(value)) && !SavedConfigs.Contains(value))
			{
				OtuCw0ngpcM();
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return e53CQmbPSsX;
		}
		set
		{
			e53CQmbPSsX = value;
			OnPropertyChanged("ConfigFolderPath");
		}
	}

	public ElementDisplayItem<DimensionType> SelectedDimensionType
	{
		get
		{
			return bMwCQjeHW0C;
		}
		set
		{
			bMwCQjeHW0C = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedTagType
	{
		get
		{
			return Db2CQNrBklt;
		}
		set
		{
			Db2CQNrBklt = value;
			OnPropertyChanged("SelectedTagType");
		}
	}

	public ElementDisplayItem<TextNoteType> SelectedTextType
	{
		get
		{
			return vKmCQcgldbq;
		}
		set
		{
			vKmCQcgldbq = value;
			OnPropertyChanged("SelectedTextType");
		}
	}

	public ElementDisplayItem<GraphicsStyle> SelectedLineStyle
	{
		get
		{
			return mIsCQT8mMpq;
		}
		set
		{
			mIsCQT8mMpq = value;
			OnPropertyChanged("SelectedLineStyle");
		}
	}

	public ElementDisplayItem<Element> SelectedBendingDetailType
	{
		get
		{
			return bxQCQ3Wcdvp;
		}
		set
		{
			bxQCQ3Wcdvp = value;
			OnPropertyChanged("SelectedBendingDetailType");
		}
	}

	public double DimOffsetX
	{
		get
		{
			return WbhCw4Juw0c.DimOffsetX;
		}
		set
		{
			WbhCw4Juw0c.DimOffsetX = value;
			OnPropertyChanged("DimOffsetX");
		}
	}

	public double DimOffsetY
	{
		get
		{
			return WbhCw4Juw0c.DimOffsetY;
		}
		set
		{
			WbhCw4Juw0c.DimOffsetY = value;
			OnPropertyChanged("DimOffsetY");
		}
	}

	public double TagLeaderLength
	{
		get
		{
			return WbhCw4Juw0c.TagLeaderLength;
		}
		set
		{
			WbhCw4Juw0c.TagLeaderLength = value;
			OnPropertyChanged("TagLeaderLength");
		}
	}

	public double TagOffsetX
	{
		get
		{
			return WbhCw4Juw0c.TagOffsetX;
		}
		set
		{
			WbhCw4Juw0c.TagOffsetX = value;
			OnPropertyChanged("TagOffsetX");
		}
	}

	public double TagOffsetY
	{
		get
		{
			return WbhCw4Juw0c.TagOffsetY;
		}
		set
		{
			WbhCw4Juw0c.TagOffsetY = value;
			OnPropertyChanged("TagOffsetY");
		}
	}

	public bool IsTagMainBar
	{
		get
		{
			return WbhCw4Juw0c.IsTagMainBar;
		}
		set
		{
			WbhCw4Juw0c.IsTagMainBar = value;
			OnPropertyChanged("IsTagMainBar");
		}
	}

	public bool IsTagStirrup
	{
		get
		{
			return WbhCw4Juw0c.IsTagStirrup;
		}
		set
		{
			WbhCw4Juw0c.IsTagStirrup = value;
			OnPropertyChanged("IsTagStirrup");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedStirrupTagType
	{
		get
		{
			return kyKCQZOvAPw;
		}
		set
		{
			kyKCQZOvAPw = value;
			OnPropertyChanged("SelectedStirrupTagType");
		}
	}

	public double StirrupTagOffsetX
	{
		get
		{
			return WbhCw4Juw0c.StirrupTagOffsetX;
		}
		set
		{
			WbhCw4Juw0c.StirrupTagOffsetX = value;
			OnPropertyChanged("StirrupTagOffsetX");
		}
	}

	public double StirrupTagOffsetY
	{
		get
		{
			return WbhCw4Juw0c.StirrupTagOffsetY;
		}
		set
		{
			WbhCw4Juw0c.StirrupTagOffsetY = value;
			OnPropertyChanged("StirrupTagOffsetY");
		}
	}

	public double StirrupLeaderOffsetX
	{
		get
		{
			return WbhCw4Juw0c.StirrupLeaderOffsetX;
		}
		set
		{
			WbhCw4Juw0c.StirrupLeaderOffsetX = value;
			OnPropertyChanged("StirrupLeaderOffsetX");
		}
	}

	public bool IsTagHook
	{
		get
		{
			return WbhCw4Juw0c.IsTagHook;
		}
		set
		{
			WbhCw4Juw0c.IsTagHook = value;
			OnPropertyChanged("IsTagHook");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedHookTagType
	{
		get
		{
			return HmDCQPbiPkU;
		}
		set
		{
			HmDCQPbiPkU = value;
			OnPropertyChanged("SelectedHookTagType");
		}
	}

	public double HookTagOffsetX
	{
		get
		{
			return WbhCw4Juw0c.HookTagOffsetX;
		}
		set
		{
			WbhCw4Juw0c.HookTagOffsetX = value;
			OnPropertyChanged("HookTagOffsetX");
		}
	}

	public double HookTagOffsetY
	{
		get
		{
			return WbhCw4Juw0c.HookTagOffsetY;
		}
		set
		{
			WbhCw4Juw0c.HookTagOffsetY = value;
			OnPropertyChanged("HookTagOffsetY");
		}
	}

	public bool IsCreateBendingDetail
	{
		get
		{
			return WbhCw4Juw0c.IsCreateBendingDetail;
		}
		set
		{
			WbhCw4Juw0c.IsCreateBendingDetail = value;
			OnPropertyChanged("IsCreateBendingDetail");
		}
	}

	public bool IsBendingDetailAbove
	{
		get
		{
			return WbhCw4Juw0c.IsBendingDetailAbove;
		}
		set
		{
			WbhCw4Juw0c.IsBendingDetailAbove = value;
			OnPropertyChanged("IsBendingDetailAbove");
		}
	}

	public double BendingDetailOffsetX
	{
		get
		{
			return WbhCw4Juw0c.BendingDetailOffsetX;
		}
		set
		{
			WbhCw4Juw0c.BendingDetailOffsetX = value;
			OnPropertyChanged("BendingDetailOffsetX");
		}
	}

	public double BendingDetailOffsetY
	{
		get
		{
			return WbhCw4Juw0c.BendingDetailOffsetY;
		}
		set
		{
			WbhCw4Juw0c.BendingDetailOffsetY = value;
			OnPropertyChanged("BendingDetailOffsetY");
		}
	}

	public bool IsCreateAnnotationTable
	{
		get
		{
			return WbhCw4Juw0c.IsCreateAnnotationTable;
		}
		set
		{
			WbhCw4Juw0c.IsCreateAnnotationTable = value;
			OnPropertyChanged("IsCreateAnnotationTable");
		}
	}

	public double TableOffsetX
	{
		get
		{
			return WbhCw4Juw0c.TableOffsetX;
		}
		set
		{
			WbhCw4Juw0c.TableOffsetX = value;
			OnPropertyChanged("TableOffsetX");
		}
	}

	public double TableOffsetY
	{
		get
		{
			return WbhCw4Juw0c.TableOffsetY;
		}
		set
		{
			WbhCw4Juw0c.TableOffsetY = value;
			OnPropertyChanged("TableOffsetY");
		}
	}

	public double TableRowHeight
	{
		get
		{
			return WbhCw4Juw0c.TableRowHeight;
		}
		set
		{
			WbhCw4Juw0c.TableRowHeight = value;
			OnPropertyChanged("TableRowHeight");
		}
	}

	public double TableColWidth1
	{
		get
		{
			return WbhCw4Juw0c.TableColWidth1;
		}
		set
		{
			WbhCw4Juw0c.TableColWidth1 = value;
			OnPropertyChanged("TableColWidth1");
		}
	}

	public double TableColWidth2
	{
		get
		{
			return WbhCw4Juw0c.TableColWidth2;
		}
		set
		{
			WbhCw4Juw0c.TableColWidth2 = value;
			OnPropertyChanged("TableColWidth2");
		}
	}

	public string TableLabel1
	{
		get
		{
			return WbhCw4Juw0c.TableLabel1;
		}
		set
		{
			WbhCw4Juw0c.TableLabel1 = value;
			OnPropertyChanged("TableLabel1");
		}
	}

	public string TableLabel2
	{
		get
		{
			return WbhCw4Juw0c.TableLabel2;
		}
		set
		{
			WbhCw4Juw0c.TableLabel2 = value;
			OnPropertyChanged("TableLabel2");
		}
	}

	public string TableLabel3
	{
		get
		{
			return WbhCw4Juw0c.TableLabel3;
		}
		set
		{
			WbhCw4Juw0c.TableLabel3 = value;
			OnPropertyChanged("TableLabel3");
		}
	}

	public bool IsShowDiameterLabels
	{
		get
		{
			return WbhCw4Juw0c.IsShowDiameterLabels;
		}
		set
		{
			WbhCw4Juw0c.IsShowDiameterLabels = value;
			OnPropertyChanged("IsShowDiameterLabels");
		}
	}

	public double DiameterLabelOffset
	{
		get
		{
			return WbhCw4Juw0c.DiameterLabelOffset;
		}
		set
		{
			WbhCw4Juw0c.DiameterLabelOffset = value;
			OnPropertyChanged("DiameterLabelOffset");
		}
	}

	public ElementDisplayItem<TextNoteType> SelectedDiameterLabelTextType
	{
		get
		{
			return g2cCQRZbOyH;
		}
		set
		{
			g2cCQRZbOyH = value;
			OnPropertyChanged("SelectedDiameterLabelTextType");
		}
	}

	public bool IsSeparateStructuralStirrup
	{
		get
		{
			return WbhCw4Juw0c.IsSeparateStructuralStirrup;
		}
		set
		{
			WbhCw4Juw0c.IsSeparateStructuralStirrup = value;
			OnPropertyChanged("IsSeparateStructuralStirrup");
		}
	}

	public double TableColWidth3
	{
		get
		{
			return WbhCw4Juw0c.TableColWidth3;
		}
		set
		{
			WbhCw4Juw0c.TableColWidth3 = value;
			OnPropertyChanged("TableColWidth3");
		}
	}

	public string TableLabelStructural
	{
		get
		{
			return WbhCw4Juw0c.TableLabelStructural;
		}
		set
		{
			WbhCw4Juw0c.TableLabelStructural = value;
			OnPropertyChanged("TableLabelStructural");
		}
	}

	public bool CleanupTags
	{
		get
		{
			return WbhCw4Juw0c.CleanupTags;
		}
		set
		{
			WbhCw4Juw0c.CleanupTags = value;
			OnPropertyChanged("CleanupTags");
		}
	}

	public bool CleanupDimensions
	{
		get
		{
			return WbhCw4Juw0c.CleanupDimensions;
		}
		set
		{
			WbhCw4Juw0c.CleanupDimensions = value;
			OnPropertyChanged("CleanupDimensions");
		}
	}

	public bool CleanupBendingDetails
	{
		get
		{
			return WbhCw4Juw0c.CleanupBendingDetails;
		}
		set
		{
			WbhCw4Juw0c.CleanupBendingDetails = value;
			OnPropertyChanged("CleanupBendingDetails");
		}
	}

	public bool CleanupTextNotes
	{
		get
		{
			return WbhCw4Juw0c.CleanupTextNotes;
		}
		set
		{
			WbhCw4Juw0c.CleanupTextNotes = value;
			OnPropertyChanged("CleanupTextNotes");
		}
	}

	public bool CleanupDetailLines
	{
		get
		{
			return WbhCw4Juw0c.CleanupDetailLines;
		}
		set
		{
			WbhCw4Juw0c.CleanupDetailLines = value;
			OnPropertyChanged("CleanupDetailLines");
		}
	}

	public bool HasExternalEvent => UDRCwkVo8yZ != null;

	public AutoDimRebarMcnColumnViewModel(UIDocument uidocument_1)
	{
		OhUCwKxofYU = uidocument_1;
		MF1CwEGmadl = uidocument_1.Document;
		wCOCwJBlucS();
		kiNCwXWw5V7();
		LKCCwbq0PqS();
		OtuCw0ngpcM();
		ajyCwoBPMBO = new AutoDimRebarMcnColumnHandler(this);
		try
		{
			UDRCwkVo8yZ = ExternalEvent.Create(ajyCwoBPMBO);
		}
		catch
		{
		}
		WBOCw3nRdpg();
	}

	private void WBOCw3nRdpg()
	{
		ExecuteCommand = new RelayCommand(yR2CwScBIYM);
		CloseCommand = new RelayCommand(Close);
		SaveSettingsCommand = new RelayCommand(krTCwIZaGnp);
		AddConfigCommand = new RelayCommand(I8ICwG5fS01);
		DeleteConfigCommand = new RelayCommand(y4LCwhgCBvW);
		ImportConfigCommand = new RelayCommand(MQkCwwbi9EN);
		ExportConfigCommand = new RelayCommand(ywCCwQHhd8e);
		MoveUpCommand = new RelayCommand(fL1Cw6HeUeI);
		MoveDownCommand = new RelayCommand(OhECwr4vouw);
	}

	private string kaeCwZdMjuR()
	{
		try
		{
			if (OhUCwKxofYU?.Application?.Application?.VersionNumber != null)
			{
				return OhUCwKxofYU.Application.Application.VersionNumber;
			}
		}
		catch
		{
		}
		return "Common";
	}

	private string WLICwPb880Q()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			string text = kaeCwZdMjuR();
			string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Configs", text, "AutoDimMcnCot");
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "AutoDimMcnCot");
			if (!Directory.Exists(text2))
			{
				try
				{
					Directory.CreateDirectory(text2);
					if (Directory.Exists(path))
					{
						string[] files = Directory.GetFiles(path, "*.json");
						foreach (string text3 in files)
						{
							string text4 = Path.Combine(text2, Path.GetFileName(text3));
							if (!File.Exists(text4))
							{
								File.Copy(text3, text4);
							}
						}
					}
				}
				catch
				{
				}
			}
			return text2;
		}
		return ConfigFolderPath;
	}

	private string WYuCwRshJoS(string string_3)
	{
		if (string.IsNullOrEmpty(string_3))
		{
			string_3 = "Default";
		}
		return Path.Combine(WLICwPb880Q(), string_3 + ".json");
	}

	private void wCOCwJBlucS()
	{
		try
		{
			string path = Path.Combine(WLICwPb880Q(), "machine.json");
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path);
				var anonymousTypeObject = new
				{
					ConfigFolderPath = ""
				};
				var anon = JsonConvert.DeserializeAnonymousType(value, anonymousTypeObject);
				if (!string.IsNullOrEmpty(anon.ConfigFolderPath) && Directory.Exists(anon.ConfigFolderPath))
				{
					ConfigFolderPath = anon.ConfigFolderPath;
				}
			}
		}
		catch
		{
		}
	}

	private void gUHCwDGV7pb()
	{
		try
		{
			string text = WLICwPb880Q();
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = Path.Combine(text, "machine.json");
			string contents = JsonSerializerHelper.McUnYeWLV6q(new { ConfigFolderPath });
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	private void LKCCwbq0PqS()
	{
		RL2CQMb3lXg = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			string path = WLICwPb880Q();
			if (Directory.Exists(path))
			{
				foreach (string item in from f in Directory.GetFiles(path, "*.json")
					where !Path.GetFileName(f).Equals("machine.json", StringComparison.OrdinalIgnoreCase)
					select f)
				{
					SavedConfigs.Add(Path.GetFileNameWithoutExtension(item));
				}
			}
			if (!SavedConfigs.Contains("Default"))
			{
				SavedConfigs.Insert(0, "Default");
			}
			if (string.IsNullOrEmpty(selectedConfigName) || !SavedConfigs.Contains(selectedConfigName))
			{
				if (string.IsNullOrEmpty(SelectedConfigName))
				{
					SelectedConfigName = "Default";
				}
			}
			else
			{
				SelectedConfigName = selectedConfigName;
			}
		}
		finally
		{
			RL2CQMb3lXg = false;
		}
	}

	private bool RxhCwvImo3f(string string_3)
	{
		try
		{
			string path = WYuCwRshJoS(string_3);
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(WbhCw4Juw0c, Formatting.Indented);
			File.WriteAllText(path, contents);
			return true;
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			return false;
		}
	}

	private AutoDimRebarMcnColumnSettings OJ7CwBoXPiG(string string_3)
	{
		try
		{
			string path = WYuCwRshJoS(string_3);
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<AutoDimRebarMcnColumnSettings>(File.ReadAllText(path)) ?? new AutoDimRebarMcnColumnSettings();
			}
		}
		catch
		{
		}
		return new AutoDimRebarMcnColumnSettings();
	}

	private void I8ICwG5fS01(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseEnterTemplateBeforeAdd);
		}
		else if (!SavedConfigs.Contains(SelectedConfigName))
		{
			string selectedConfigName = SelectedConfigName;
			TfACwfgvr4w();
			if (RxhCwvImo3f(selectedConfigName))
			{
				if (!SavedConfigs.Contains(selectedConfigName))
				{
					SavedConfigs.Add(selectedConfigName);
				}
				RL2CQMb3lXg = true;
				SelectedConfigItem = selectedConfigName;
				RL2CQMb3lXg = false;
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedTemplate, selectedConfigName));
			}
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, "Template '" + SelectedConfigName + "' đã tồn tại. Bấm 'Cập Nhật' để lưu thay đổi.");
		}
	}

	private void y4LCwhgCBvW(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show("Warning", Strings.Common_Msg_CannotDeleteDefaultConfig);
			return;
		}
		string path = WYuCwRshJoS(SelectedConfigName);
		if (File.Exists(path) && Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Confirm, string.Format(Strings.Common_Msg_ConfirmDeleteTemplate, SelectedConfigName), TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
		{
			File.Delete(path);
			LKCCwbq0PqS();
			SelectedConfigName = "Default";
		}
	}

	private void MQkCwwbi9EN(object object_2)
	{
		try
		{
			using OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "JSON Files (*.json)|*.json";
			openFileDialog.Title = "Import Template";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileName = openFileDialog.FileName;
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
				string destFileName = WYuCwRshJoS(fileNameWithoutExtension);
				File.Copy(fileName, destFileName, overwrite: true);
				LKCCwbq0PqS();
				SelectedConfigName = fileNameWithoutExtension;
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ImportedTemplate, fileNameWithoutExtension));
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorImport + ex.Message);
		}
	}

	private void ywCCwQHhd8e(object object_2)
	{
		try
		{
			if (!string.IsNullOrEmpty(SelectedConfigName))
			{
				using (SaveFileDialog saveFileDialog = new SaveFileDialog())
				{
					saveFileDialog.Filter = "JSON Files (*.json)|*.json";
					saveFileDialog.Title = "Export Template";
					saveFileDialog.FileName = SelectedConfigName + ".json";
					if (saveFileDialog.ShowDialog() == DialogResult.OK)
					{
						string text = WYuCwRshJoS(SelectedConfigName);
						if (!File.Exists(text))
						{
							krTCwIZaGnp(null);
							text = WYuCwRshJoS(SelectedConfigName);
						}
						if (File.Exists(text))
						{
							File.Copy(text, saveFileDialog.FileName, overwrite: true);
							Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ExportedTemplate, SelectedConfigName));
						}
					}
					return;
				}
			}
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectTemplate);
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorExport + ex.Message);
		}
	}

	private void fL1Cw6HeUeI(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num > 0)
			{
				RL2CQMb3lXg = true;
				SavedConfigs.Move(num, num - 1);
				RL2CQMb3lXg = false;
			}
		}
	}

	private void OhECwr4vouw(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num >= 0 && num < SavedConfigs.Count - 1)
			{
				RL2CQMb3lXg = true;
				SavedConfigs.Move(num, num + 1);
				RL2CQMb3lXg = false;
			}
		}
	}

	private void kiNCwXWw5V7()
	{
		IOrderedEnumerable<DimensionType> source = from DimensionType x in new FilteredElementCollector(MF1CwEGmadl).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			orderby x.Name
			select x;
		DimensionTypes = new ObservableCollection<ElementDisplayItem<DimensionType>>(source.Select((DimensionType x) => new ElementDisplayItem<DimensionType>(x.Name, x)));
		IOrderedEnumerable<FamilySymbol> source2 = from FamilySymbol x in new FilteredElementCollector(MF1CwEGmadl).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x;
		TagTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source2.Select((FamilySymbol x) => new ElementDisplayItem<FamilySymbol>(x.Name, x)));
		IOrderedEnumerable<TextNoteType> source3 = from TextNoteType x in new FilteredElementCollector(MF1CwEGmadl).OfClass(typeof(TextNoteType))
			orderby x.Name
			select x;
		TextTypes = new ObservableCollection<ElementDisplayItem<TextNoteType>>(source3.Select((TextNoteType x) => new ElementDisplayItem<TextNoteType>(x.Name, x)));
		Category category = MF1CwEGmadl.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category != null)
		{
			IOrderedEnumerable<GraphicsStyle> source4 = from Category c in category.SubCategories
				select c.GetGraphicsStyle(GraphicsStyleType.Projection) into gs
				where gs != null
				orderby gs.Name
				select gs;
			LineStyles = new ObservableCollection<ElementDisplayItem<GraphicsStyle>>(source4.Select((GraphicsStyle x) => new ElementDisplayItem<GraphicsStyle>(x.Name, x)));
		}
		else
		{
			LineStyles = new ObservableCollection<ElementDisplayItem<GraphicsStyle>>();
		}
		SeOCw8u63V9();
	}

	private void OtuCw0ngpcM()
	{
		WbhCw4Juw0c = OJ7CwBoXPiG(SelectedConfigName);
		nCyCw2S2Enr();
	}

	private void nCyCw2S2Enr()
	{
		OnPropertyChanged("DimOffsetX");
		OnPropertyChanged("DimOffsetY");
		OnPropertyChanged("TagLeaderLength");
		OnPropertyChanged("TagOffsetX");
		OnPropertyChanged("TagOffsetY");
		OnPropertyChanged("IsTagMainBar");
		OnPropertyChanged("IsTagStirrup");
		OnPropertyChanged("StirrupTagOffsetX");
		OnPropertyChanged("StirrupTagOffsetY");
		OnPropertyChanged("StirrupLeaderOffsetX");
		OnPropertyChanged("IsTagHook");
		OnPropertyChanged("HookTagOffsetX");
		OnPropertyChanged("HookTagOffsetY");
		OnPropertyChanged("IsCreateBendingDetail");
		OnPropertyChanged("IsBendingDetailAbove");
		OnPropertyChanged("BendingDetailOffsetX");
		OnPropertyChanged("BendingDetailOffsetY");
		OnPropertyChanged("IsCreateAnnotationTable");
		OnPropertyChanged("TableOffsetX");
		OnPropertyChanged("TableOffsetY");
		OnPropertyChanged("TableRowHeight");
		OnPropertyChanged("TableColWidth1");
		OnPropertyChanged("TableColWidth2");
		OnPropertyChanged("TableLabel1");
		OnPropertyChanged("TableLabel2");
		OnPropertyChanged("TableLabel3");
		OnPropertyChanged("IsSeparateStructuralStirrup");
		OnPropertyChanged("TableColWidth3");
		OnPropertyChanged("TableLabelStructural");
		OnPropertyChanged("IsShowDiameterLabels");
		OnPropertyChanged("DiameterLabelOffset");
		if (TextTypes != null && TextTypes.Any())
		{
			SelectedDiameterLabelTextType = TextTypes.FirstOrDefault((ElementDisplayItem<TextNoteType> elementDisplayItem_8) => elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedDiameterLabelTextTypeName) ?? TextTypes.First();
		}
		OnPropertyChanged("CleanupTags");
		OnPropertyChanged("CleanupDimensions");
		OnPropertyChanged("CleanupBendingDetails");
		OnPropertyChanged("CleanupTextNotes");
		OnPropertyChanged("CleanupDetailLines");
		if (DimensionTypes != null && DimensionTypes.Any())
		{
			SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> elementDisplayItem_8) => elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedDimensionTypeName) ?? DimensionTypes.First();
		}
		if (TagTypes != null && TagTypes.Any())
		{
			SelectedTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_8) => elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedTagTypeName) ?? TagTypes.First();
		}
		if (TextTypes != null && TextTypes.Any())
		{
			SelectedTextType = TextTypes.FirstOrDefault((ElementDisplayItem<TextNoteType> elementDisplayItem_8) => elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedTextTypeName) ?? TextTypes.First();
		}
		if (LineStyles != null && LineStyles.Any())
		{
			SelectedLineStyle = LineStyles.FirstOrDefault((ElementDisplayItem<GraphicsStyle> elementDisplayItem_8) => elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedDetailLineStyleName) ?? LineStyles.First();
		}
		if (BendingDetailTypes != null && BendingDetailTypes.Any())
		{
			SelectedBendingDetailType = BendingDetailTypes.FirstOrDefault((ElementDisplayItem<Element> elementDisplayItem_8) => elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedBendingDetailTypeName) ?? BendingDetailTypes.First();
		}
		if (TagTypes != null && TagTypes.Any())
		{
			SelectedStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_8) => elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedStirrupTagTypeName) ?? TagTypes.First();
		}
		if (TagTypes != null && TagTypes.Any())
		{
			SelectedHookTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_8) => elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedHookTagTypeName) ?? TagTypes.First();
		}
	}

	private void TfACwfgvr4w()
	{
		WbhCw4Juw0c.SelectedDimensionTypeName = SelectedDimensionType?.DisplayName;
		WbhCw4Juw0c.SelectedTagTypeName = SelectedTagType?.DisplayName;
		WbhCw4Juw0c.SelectedTextTypeName = SelectedTextType?.DisplayName;
		WbhCw4Juw0c.SelectedDetailLineStyleName = SelectedLineStyle?.DisplayName;
		WbhCw4Juw0c.SelectedBendingDetailTypeName = SelectedBendingDetailType?.DisplayName;
		WbhCw4Juw0c.SelectedStirrupTagTypeName = SelectedStirrupTagType?.DisplayName;
		WbhCw4Juw0c.SelectedHookTagTypeName = SelectedHookTagType?.DisplayName;
		WbhCw4Juw0c.SelectedDiameterLabelTextTypeName = SelectedDiameterLabelTextType?.DisplayName;
	}

	private void krTCwIZaGnp(object object_2)
	{
		TfACwfgvr4w();
		if (string.IsNullOrEmpty(SelectedConfigName))
		{
			SelectedConfigName = "Default";
		}
		if (RxhCwvImo3f(SelectedConfigName))
		{
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				SavedConfigs.Add(SelectedConfigName);
			}
			if (object_2 != null)
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_SavedConfig, SelectedConfigName));
			}
		}
	}

	public void QTNCwyc9N3A()
	{
		krTCwIZaGnp(null);
	}

	private void Close(object obj)
	{
		CloseAction?.Invoke();
	}

	private void yR2CwScBIYM(object object_2)
	{
		krTCwIZaGnp(null);
		ajyCwoBPMBO.Request = McnColumnRequestId.Execute;
		if (UDRCwkVo8yZ != null)
		{
			UDRCwkVo8yZ.Raise();
		}
		else if (OhUCwKxofYU != null)
		{
			kw2CwWBfRXj(OhUCwKxofYU);
		}
	}

	public void kw2CwWBfRXj(UIDocument uidocument_1)
	{
		OhUCwKxofYU = uidocument_1;
		MF1CwEGmadl = uidocument_1.Document;
		try
		{
			new AutoDimMcnColumnProcessor(OhUCwKxofYU, WbhCw4Juw0c).A89Ch0s0gG1();
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", ex.Message);
		}
	}

	private void SeOCw8u63V9()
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
			IList<Element> list = new FilteredElementCollector(MF1CwEGmadl).OfClass(type).ToElements();
			if (!list.Any())
			{
				try
				{
					MethodInfo method = type.GetMethod("CreateSchematic", BindingFlags.Static | BindingFlags.Public);
					if (method != null)
					{
						using Transaction transaction = new Transaction(MF1CwEGmadl, "Init BD Type");
						transaction.Start();
						if (method.Invoke(null, new object[1] { MF1CwEGmadl }) is Element item)
						{
							list.Add(item);
						}
						transaction.Commit();
					}
				}
				catch
				{
				}
			}
			BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>(list.Select((Element x) => new ElementDisplayItem<Element>(x.Name, x)));
		}
		catch
		{
			IsBendingDetailSupported = false;
			BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>();
		}
	}

	[CompilerGenerated]
	private bool E7ZCw5cJJ7D(ElementDisplayItem<TextNoteType> elementDisplayItem_8)
	{
		return elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedDiameterLabelTextTypeName;
	}

	[CompilerGenerated]
	private bool iL1CwuZnDbp(ElementDisplayItem<DimensionType> elementDisplayItem_8)
	{
		return elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedDimensionTypeName;
	}

	[CompilerGenerated]
	private bool YAfCw1lsPRM(ElementDisplayItem<FamilySymbol> elementDisplayItem_8)
	{
		return elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedTagTypeName;
	}

	[CompilerGenerated]
	private bool noGCw7sVEiZ(ElementDisplayItem<TextNoteType> elementDisplayItem_8)
	{
		return elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedTextTypeName;
	}

	[CompilerGenerated]
	private bool kx9CwOr3yaQ(ElementDisplayItem<GraphicsStyle> elementDisplayItem_8)
	{
		return elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedDetailLineStyleName;
	}

	[CompilerGenerated]
	private bool KumCwqSf0AS(ElementDisplayItem<Element> elementDisplayItem_8)
	{
		return elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedBendingDetailTypeName;
	}

	[CompilerGenerated]
	private bool aN3Cwg3C8RB(ElementDisplayItem<FamilySymbol> elementDisplayItem_8)
	{
		return elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedStirrupTagTypeName;
	}

	[CompilerGenerated]
	private bool MKmCwanRfS8(ElementDisplayItem<FamilySymbol> elementDisplayItem_8)
	{
		return elementDisplayItem_8.DisplayName == WbhCw4Juw0c.SelectedHookTagTypeName;
	}

	internal static bool A7CaxOwkvGXGqMDuhaiD()
	{
		return nSW7BEwkbt3l8dbjnyFT == null;
	}
}

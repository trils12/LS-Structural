using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public sealed class Cad2dViewModel : ObservableObject
{
	private readonly CadRevitBridge v8Wc28HEv4a;

	private readonly ICad2dEngine RkVc25Pgx11;

	private Cad2dProjectSnapshot jW5c2uhbk8W;

	private Cad2dEngineRunResult iBoc21PfoXV;

	private string hvVc27SD6lJ;

	private string O2qc2OZ6h32;

	private CancellationTokenSource eyuc2qnZYdh;

	private bool cSEc2g070GQ;

	private string bjYc2a2Uc3T = "Them DWG va Scan de xem truoc.";

	private CadSource osWc2KNX48L;

	private Cad2dViewRowItem LuBc2ERuyq1;

	[CompilerGenerated]
	private CadProjectState N58c24WYg34;

	[CompilerGenerated]
	private readonly ObservableCollection<CadSource> vOYc2o7NH4Q = new ObservableCollection<CadSource>();

	[CompilerGenerated]
	private readonly ObservableCollection<Cad2dViewRowItem> Ltcc2ktcpmo = new ObservableCollection<Cad2dViewRowItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<Cad2dNamedOption> CmBc2AvXZi2 = new ObservableCollection<Cad2dNamedOption>();

	[CompilerGenerated]
	private readonly ObservableCollection<Cad2dNamedOption> mMBc2FnWU9x = new ObservableCollection<Cad2dNamedOption>();

	[CompilerGenerated]
	private readonly ObservableCollection<Cad2dNamedOption> vM1c2YAFPD5 = new ObservableCollection<Cad2dNamedOption>();

	[CompilerGenerated]
	private int w2lc2dO4bWW;

	[CompilerGenerated]
	private readonly ICommand r7Mc2pC9Q77;

	[CompilerGenerated]
	private readonly ICommand WPic2tCMeUT;

	[CompilerGenerated]
	private readonly ICommand LtSc2z5atME;

	[CompilerGenerated]
	private readonly ICommand wk8cfV1aMuT;

	[CompilerGenerated]
	private readonly ICommand E9vcfnLaupW;

	[CompilerGenerated]
	private readonly ICommand UklcfsgoeFe;

	[CompilerGenerated]
	private readonly ICommand j8BcfH2rjPD;

	[CompilerGenerated]
	private readonly ICommand dbrcfU3jhn9;

	[CompilerGenerated]
	private readonly ICommand SOVcfLMkusy;

	[CompilerGenerated]
	private readonly ICommand FClcfCbdUaE;

	[CompilerGenerated]
	private readonly ICommand BxtcfikC4GM;

	[CompilerGenerated]
	private readonly ICommand SQ1cfeHQl4g;

	private static object EbJIjwrsspSi1vhBH4kF;

	public CadProjectState State
	{
		[CompilerGenerated]
		get
		{
			return N58c24WYg34;
		}
		[CompilerGenerated]
		private set
		{
			N58c24WYg34 = value;
		}
	}

	public CadSettings Settings => State.Settings;

	public ObservableCollection<CadSource> Sources
	{
		[CompilerGenerated]
		get
		{
			return vOYc2o7NH4Q;
		}
	}

	public ObservableCollection<Cad2dViewRowItem> Rows
	{
		[CompilerGenerated]
		get
		{
			return Ltcc2ktcpmo;
		}
	}

	public ObservableCollection<Cad2dNamedOption> Sheets
	{
		[CompilerGenerated]
		get
		{
			return CmBc2AvXZi2;
		}
	}

	public ObservableCollection<Cad2dNamedOption> TitleBlocks
	{
		[CompilerGenerated]
		get
		{
			return mMBc2FnWU9x;
		}
	}

	public ObservableCollection<Cad2dNamedOption> DraftingTypes
	{
		[CompilerGenerated]
		get
		{
			return vM1c2YAFPD5;
		}
	}

	public string ProjectName => jW5c2uhbk8W.ProjectName;

	public int InputErrorCount
	{
		[CompilerGenerated]
		get
		{
			return w2lc2dO4bWW;
		}
		[CompilerGenerated]
		set
		{
			w2lc2dO4bWW = value;
		}
	}

	public bool Busy
	{
		get
		{
			return cSEc2g070GQ;
		}
		private set
		{
			cSEc2g070GQ = value;
			OnPropertyChanged("Busy");
			OnPropertyChanged("IsIdle");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public bool IsIdle => !Busy;

	public string StatusText
	{
		get
		{
			return bjYc2a2Uc3T;
		}
		private set
		{
			bjYc2a2Uc3T = value;
			OnPropertyChanged("StatusText");
		}
	}

	public CadSource SelectedSource
	{
		get
		{
			return osWc2KNX48L;
		}
		set
		{
			osWc2KNX48L = value;
			iBoc21PfoXV = null;
			Rows.Clear();
			OnPropertyChanged("SelectedSource");
		}
	}

	public Cad2dViewRowItem SelectedRow
	{
		get
		{
			return LuBc2ERuyq1;
		}
		set
		{
			LuBc2ERuyq1 = value;
			OnPropertyChanged("SelectedRow");
		}
	}

	public ICommand AddCommand
	{
		[CompilerGenerated]
		get
		{
			return r7Mc2pC9Q77;
		}
	}

	public ICommand RelinkCommand
	{
		[CompilerGenerated]
		get
		{
			return WPic2tCMeUT;
		}
	}

	public ICommand ScanCommand
	{
		[CompilerGenerated]
		get
		{
			return LtSc2z5atME;
		}
	}

	public ICommand SelectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return wk8cfV1aMuT;
		}
	}

	public ICommand SyncChangedCommand
	{
		[CompilerGenerated]
		get
		{
			return E9vcfnLaupW;
		}
	}

	public ICommand SyncAllCommand
	{
		[CompilerGenerated]
		get
		{
			return UklcfsgoeFe;
		}
	}

	public ICommand SaveCommand
	{
		[CompilerGenerated]
		get
		{
			return j8BcfH2rjPD;
		}
	}

	public ICommand RefreshCommand
	{
		[CompilerGenerated]
		get
		{
			return dbrcfU3jhn9;
		}
	}

	public ICommand PlaceCommand
	{
		[CompilerGenerated]
		get
		{
			return SOVcfLMkusy;
		}
	}

	public ICommand LogCommand
	{
		[CompilerGenerated]
		get
		{
			return FClcfCbdUaE;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return BxtcfikC4GM;
		}
	}

	public ICommand CacheFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return SQ1cfeHQl4g;
		}
	}

	public Cad2dViewModel(CadRevitBridge cadRevitBridge_1, Cad2dProjectSnapshot cad2dProjectSnapshot_1, ICad2dEngine iCad2dEngine_1)
	{
		v8Wc28HEv4a = cadRevitBridge_1;
		RkVc25Pgx11 = iCad2dEngine_1;
		iyPc2eB2tqe(cad2dProjectSnapshot_1);
		r7Mc2pC9Q77 = new RelayCommand((object object_2) =>
		{
			jfVc2Cxn4DU(bool_1: false);
		}, (object object_2) => !Busy);
		WPic2tCMeUT = new RelayCommand((object object_2) =>
		{
			jfVc2Cxn4DU(bool_1: true);
		}, (object object_2) => !Busy && SelectedSource != null);
		LtSc2z5atME = new RelayCommand(async (object object_2) =>
		{
			await trDc2l5FEN5(G1sc2MbRcFT);
		}, (object object_2) => !Busy && SelectedSource != null);
		wk8cfV1aMuT = new RelayCommand((object object_2) =>
		{
			foreach (Cad2dViewRowItem row in Rows)
			{
				row.Selected = row.CanSync;
			}
		}, (object object_2) => !Busy);
		E9vcfnLaupW = new RelayCommand(async (object object_2) =>
		{
			await trDc2l5FEN5(() => jSoc2xu8ZU6(bool_1: false));
		}, (object object_2) => !Busy && iBoc21PfoXV != null);
		UklcfsgoeFe = new RelayCommand(async (object object_2) =>
		{
			await trDc2l5FEN5(() => jSoc2xu8ZU6(bool_1: true));
		}, (object object_2) => !Busy && iBoc21PfoXV != null);
		j8BcfH2rjPD = new RelayCommand(async (object object_2) =>
		{
			await trDc2l5FEN5(async () =>
			{
				w3Lc2irIpXD();
				iyPc2eB2tqe(await v8Wc28HEv4a.vfpcIg1chVR(State, jW5c2uhbk8W.StorageToken));
				StatusText = "Da luu nguon va Settings vao RVT.";
			});
		}, (object object_2) => !Busy);
		dbrcfU3jhn9 = new RelayCommand(async (object object_2) =>
		{
			await trDc2l5FEN5(async () =>
			{
				iyPc2eB2tqe(await v8Wc28HEv4a.RMdcIOvJ2D4());
				StatusText = "Da doc lai RVT. Scan lai de cap nhat.";
			});
		}, (object object_2) => !Busy);
		SOVcfLMkusy = new RelayCommand(async (object object_2) =>
		{
			await trDc2l5FEN5(async () =>
			{
				string viewId = SelectedRow.ViewId;
				iyPc2eB2tqe(await v8Wc28HEv4a.KZgcIKSiUjl(SelectedSource.Id, viewId, Settings.TargetSheetUniqueId, jW5c2uhbk8W.StorageToken));
				StatusText = "Da dat Viewport. Scan lai de cap nhat.";
			});
		}, (object object_2) => !Busy && SelectedSource != null && SelectedRow?.Item.Mapping != null);
		FClcfCbdUaE = new RelayCommand((object _) =>
		{
			Directory.CreateDirectory(Cad2dLogger.Folder);
			Process.Start(new ProcessStartInfo(Cad2dLogger.Folder)
			{
				UseShellExecute = true
			});
		});
		BxtcfikC4GM = new RelayCommand((object object_2) =>
		{
			eyuc2qnZYdh?.Cancel();
		}, (object object_2) => Busy && eyuc2qnZYdh != null);
		SQ1cfeHQl4g = new RelayCommand((object object_2) =>
		{
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.Description = "Chon thu muc cache CAD2D";
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				Settings.CacheFolder = folderBrowserDialog.SelectedPath;
				OnPropertyChanged("Settings");
			}
		}, (object object_2) => !Busy);
	}

	private void jfVc2Cxn4DU(bool bool_1)
	{
		Microsoft.Win32.OpenFileDialog L9JGz1B49HR = new Microsoft.Win32.OpenFileDialog
		{
			Filter = "AutoCAD drawing (*.dwg)|*.dwg",
			Multiselect = !bool_1,
			CheckFileExists = true
		};
		if (L9JGz1B49HR.ShowDialog() != true)
		{
			return;
		}
		if (!bool_1)
		{
			string[] fileNames = L9JGz1B49HR.FileNames;
			foreach (string fxrGzO1n67L in fileNames)
			{
				if (!Sources.Any((CadSource s) => s.FilePath.Equals(fxrGzO1n67L, StringComparison.OrdinalIgnoreCase)))
				{
					CadSource cadSource = new CadSource
					{
						FilePath = fxrGzO1n67L
					};
					Sources.Add(cadSource);
					SelectedSource = cadSource;
				}
			}
		}
		else
		{
			if (Sources.Any((CadSource s) => s != SelectedSource && s.FilePath.Equals(L9JGz1B49HR.FileName, StringComparison.OrdinalIgnoreCase)))
			{
				StatusText = "Duong dan nay da thuoc nguon khac.";
				return;
			}
			SelectedSource.FilePath = L9JGz1B49HR.FileName;
			CadSource selectedSource = SelectedSource;
			int index = Sources.IndexOf(selectedSource);
			Sources.RemoveAt(index);
			Sources.Insert(index, selectedSource);
			SelectedSource = selectedSource;
		}
		StatusText = "Nguon chua luu. Scan la dry run; Luu Settings hoac Sync se luu vao RVT.";
	}

	private void w3Lc2irIpXD()
	{
		State.Sources = Sources.ToList();
	}

	private void iyPc2eB2tqe(Cad2dProjectSnapshot cad2dProjectSnapshot_1)
	{
		string DNZGzg77wde = SelectedSource?.Id;
		jW5c2uhbk8W = cad2dProjectSnapshot_1;
		State = Cad2dStateStorage.Copy(cad2dProjectSnapshot_1.State);
		Sources.Clear();
		foreach (CadSource source in State.Sources)
		{
			Sources.Add(source);
		}
		Sheets.Clear();
		foreach (Cad2dNamedOption sheet in cad2dProjectSnapshot_1.Sheets)
		{
			Sheets.Add(sheet);
		}
		TitleBlocks.Clear();
		foreach (Cad2dNamedOption titleBlock in cad2dProjectSnapshot_1.TitleBlocks)
		{
			TitleBlocks.Add(titleBlock);
		}
		DraftingTypes.Clear();
		foreach (Cad2dNamedOption draftingType in cad2dProjectSnapshot_1.DraftingTypes)
		{
			DraftingTypes.Add(draftingType);
		}
		SelectedSource = Sources.FirstOrDefault((CadSource s) => s.Id == DNZGzg77wde) ?? Sources.FirstOrDefault();
		OnPropertyChanged("State");
		OnPropertyChanged("Settings");
		OnPropertyChanged("ProjectName");
	}

	private async Task trDc2l5FEN5(Func<Task> func_0)
	{
		if (Busy)
		{
			return;
		}
		if (InputErrorCount > 0)
		{
			StatusText = "Sua cac o nhap dang bao loi truoc khi tiep tuc.";
			return;
		}
		Busy = true;
		eyuc2qnZYdh = new CancellationTokenSource();
		try
		{
			await func_0();
		}
		catch (OperationCanceledException)
		{
			StatusText = "Da huy tac vu CAD2D.";
		}
		catch (Exception ex2)
		{
			StatusText = ex2.Message;
			Cad2dLogger.wD7cIVSCmgl("ERROR " + ex2);
		}
		finally
		{
			eyuc2qnZYdh.Dispose();
			eyuc2qnZYdh = null;
			Busy = false;
		}
	}

	private async Task G1sc2MbRcFT()
	{
		TeIc2mguXby();
		Cad2dProjectSnapshot cad2dProjectSnapshot = await v8Wc28HEv4a.RMdcIOvJ2D4();
		if (cad2dProjectSnapshot.StorageToken != jW5c2uhbk8W.StorageToken)
		{
			throw new InvalidOperationException("RVT mapping da thay doi. Bam Refresh truoc.");
		}
		jW5c2uhbk8W.MappingErrors = cad2dProjectSnapshot.MappingErrors;
		iBoc21PfoXV = null;
		Rows.Clear();
		StatusText = "Dang scan DWG; chua thay doi RVT / cache dang link...";
		CadSettings settings = Cad2dStateStorage.Copy(Settings);
		CadSource source = Cad2dStateStorage.Copy(SelectedSource);
		Cad2dEngineRunResult cad2dEngineRunResult = (iBoc21PfoXV = await RkVc25Pgx11.oUYhwqiAUqs(source, settings, Array.Empty<string>(), eyuc2qnZYdh.Token));
		hvVc27SD6lJ = JsonConvert.SerializeObject(settings);
		O2qc2OZ6h32 = source.Id;
		LVOc294HWg9();
		StatusText = string.Join(" | ", from r in Rows
			group r by r.Status into g
			select g.Count() + " " + g.Key) + " | Log: " + Path.Combine(cad2dEngineRunResult.JobFolder, "engine.log");
	}

	private void LVOc294HWg9()
	{
		Rows.Clear();
		foreach (Cad2dSyncPlanItem item in Cad2dSyncPlanner.Plan(SelectedSource.Id, iBoc21PfoXV.Response.Frames, State.Mappings))
		{
			if (item.CanSync && item.Mapping != null)
			{
				if (jW5c2uhbk8W.MappingErrors.TryGetValue(SelectedSource.Id + "/" + item.Frame.ViewId, out var value))
				{
					item.Status = "ERROR";
					item.Message = value;
				}
				else if (!File.Exists(item.Mapping.CacheFile) || Cad2dNamingHelper.NExcfG1jN9S(item.Mapping.CacheFile) != item.Mapping.CacheHash)
				{
					item.Status = "CHANGED";
					item.NeedsExport = true;
					item.Message = "Cache khong khop mapping (Undo / thay doi file). Se tao lai cache.";
				}
			}
			Rows.Add(new Cad2dViewRowItem
			{
				Item = item,
				Selected = (item.Status == "NEW" || item.Status == "CHANGED")
			});
		}
	}

	private async Task jSoc2xu8ZU6(bool bool_1)
	{
		TeIc2mguXby();
		if (iBoc21PfoXV == null || O2qc2OZ6h32 != SelectedSource.Id || hvVc27SD6lJ != JsonConvert.SerializeObject(Settings))
		{
			throw new InvalidOperationException("Nguon / Settings da thay doi. Scan lai.");
		}
		List<Cad2dSyncPlanItem> items = (from r in Rows
			where r.Selected && r.CanSync && (bool_1 || r.Status != "UNCHANGED")
			select r.Item).ToList();
		if (items.Count == 0)
		{
			StatusText = "Danh dau drawing can sync trong cot Chon.";
			return;
		}
		StatusText = "Dang chuan bi " + items.Count + " drawing...";
		w3Lc2irIpXD();
		Cad2dSyncRequest request = new Cad2dSyncRequest
		{
			State = Cad2dStateStorage.Copy(State),
			Source = Cad2dStateStorage.Copy(SelectedSource),
			StorageToken = jW5c2uhbk8W.StorageToken,
			SourceHash = iBoc21PfoXV.SourceHash,
			Items = Cad2dStateStorage.Copy(items)
		};
		string[] handles = (from i in items
			where bool_1 || i.NeedsExport
			select i.Frame.Handle).ToArray();
		if (handles.Length != 0)
		{
			Cad2dEngineRunResult cad2dEngineRunResult = await RkVc25Pgx11.oUYhwqiAUqs(request.Source, request.State.Settings, handles, eyuc2qnZYdh.Token);
			if (cad2dEngineRunResult.SourceHash != iBoc21PfoXV.SourceHash)
			{
				throw new InvalidOperationException("DWG da thay doi sau Scan. Scan lai.");
			}
			string[] array = handles;
			foreach (string OO3GzoOdMUA in array)
			{
				CadFrame frame = items.Single((Cad2dSyncPlanItem i) => i.Frame.Handle == OO3GzoOdMUA).Frame;
				CadFrame cadFrame = cad2dEngineRunResult.Response.Frames.SingleOrDefault((CadFrame f) => f.Handle == OO3GzoOdMUA);
				if (cadFrame == null || !string.IsNullOrEmpty(cadFrame.Error) || cadFrame.GeometryHash != frame.GeometryHash || Cad2dNamingHelper.L2XcfhDY7d7(cadFrame) != Cad2dNamingHelper.L2XcfhDY7d7(frame) || !File.Exists(cadFrame.OutputFile))
				{
					throw new InvalidOperationException("Export khong khop Scan: " + frame.ViewId + ". " + cadFrame?.Error);
				}
				request.StagedFiles.Add(OO3GzoOdMUA, cadFrame.OutputFile);
			}
		}
		eyuc2qnZYdh.Token.ThrowIfCancellationRequested();
		StatusText = "Dang ap dung trong Revit...";
		Cad2dSyncResult report = await v8Wc28HEv4a.ku2cIa4bACH(request);
		if (report.Succeeded > 0)
		{
			iyPc2eB2tqe(await v8Wc28HEv4a.RMdcIOvJ2D4());
		}
		StatusText = "Da sync " + report.Succeeded + "/" + items.Count + ". " + string.Join(" | ", report.Messages) + " Scan lai de tiep tuc.";
	}

	private void TeIc2mguXby()
	{
		if (Settings.DefaultScale < 1 || Settings.DefaultScale > 24000 || !(Settings.ContentScale > 0.0) || double.IsInfinity(Settings.ContentScale) || !(Settings.UnitlessToMillimeters > 0.0) || double.IsInfinity(Settings.UnitlessToMillimeters))
		{
			throw new InvalidOperationException("Scale / he so don vi khong hop le.");
		}
		if (string.IsNullOrWhiteSpace(Settings.FrameBlock) || string.IsNullOrWhiteSpace(Settings.FrameLayer))
		{
			throw new InvalidOperationException("Nhap ten block va layer khung.");
		}
	}

	public void Cancel()
	{
		eyuc2qnZYdh?.Cancel();
	}

	[CompilerGenerated]
	private void EJxc2jJOZ6m(object object_2)
	{
		jfVc2Cxn4DU(bool_1: false);
	}

	[CompilerGenerated]
	private bool ry0c2Ns89G9(object object_2)
	{
		return !Busy;
	}

	[CompilerGenerated]
	private void MmNc2cOuGLI(object object_2)
	{
		jfVc2Cxn4DU(bool_1: true);
	}

	[CompilerGenerated]
	private bool uaPc2TiAk04(object object_2)
	{
		if (!Busy)
		{
			return SelectedSource != null;
		}
		return false;
	}

	[CompilerGenerated]
	private async void N6gc23rBF7r(object object_2)
	{
		await trDc2l5FEN5(G1sc2MbRcFT);
	}

	[CompilerGenerated]
	private bool uK1c2ZHyXqj(object object_2)
	{
		if (Busy)
		{
			return false;
		}
		return SelectedSource != null;
	}

	[CompilerGenerated]
	private void EiBc2PIfwE2(object object_2)
	{
		foreach (Cad2dViewRowItem row in Rows)
		{
			row.Selected = row.CanSync;
		}
	}

	[CompilerGenerated]
	private bool I7qc2R4PEPd(object object_2)
	{
		return !Busy;
	}

	[CompilerGenerated]
	private async void h5Dc2JaBRYR(object object_2)
	{
		await trDc2l5FEN5(() => jSoc2xu8ZU6(bool_1: false));
	}

	[CompilerGenerated]
	private Task dZMc2DloNnp()
	{
		return jSoc2xu8ZU6(bool_1: false);
	}

	[CompilerGenerated]
	private bool SLyc2bWiv62(object object_2)
	{
		if (Busy)
		{
			return false;
		}
		return iBoc21PfoXV != null;
	}

	[CompilerGenerated]
	private async void OdQc2v1ul8W(object object_2)
	{
		await trDc2l5FEN5(() => jSoc2xu8ZU6(bool_1: true));
	}

	[CompilerGenerated]
	private Task MDhc2BsT9mT()
	{
		return jSoc2xu8ZU6(bool_1: true);
	}

	[CompilerGenerated]
	private bool UCnc2G4FZRc(object object_2)
	{
		if (!Busy)
		{
			return iBoc21PfoXV != null;
		}
		return false;
	}

	[CompilerGenerated]
	private async void CIDc2hXjaA4(object object_2)
	{
		await trDc2l5FEN5(async () =>
		{
			w3Lc2irIpXD();
			iyPc2eB2tqe(await v8Wc28HEv4a.vfpcIg1chVR(State, jW5c2uhbk8W.StorageToken));
			StatusText = "Da luu nguon va Settings vao RVT.";
		});
	}

	[CompilerGenerated]
	private async Task Aqdc2w4hpSg()
	{
		w3Lc2irIpXD();
		iyPc2eB2tqe(await v8Wc28HEv4a.vfpcIg1chVR(State, jW5c2uhbk8W.StorageToken));
		StatusText = "Da luu nguon va Settings vao RVT.";
	}

	[CompilerGenerated]
	private bool pRxc2Q08yuh(object object_2)
	{
		return !Busy;
	}

	[CompilerGenerated]
	private async void a97c267KeYM(object object_2)
	{
		await trDc2l5FEN5(async () =>
		{
			iyPc2eB2tqe(await v8Wc28HEv4a.RMdcIOvJ2D4());
			StatusText = "Da doc lai RVT. Scan lai de cap nhat.";
		});
	}

	[CompilerGenerated]
	private async Task Xe5c2rFpMyn()
	{
		iyPc2eB2tqe(await v8Wc28HEv4a.RMdcIOvJ2D4());
		StatusText = "Da doc lai RVT. Scan lai de cap nhat.";
	}

	[CompilerGenerated]
	private bool PBgc2XwTbhP(object object_2)
	{
		return !Busy;
	}

	[CompilerGenerated]
	private async void yyxc20JYnOr(object object_2)
	{
		await trDc2l5FEN5(async () =>
		{
			string viewId = SelectedRow.ViewId;
			iyPc2eB2tqe(await v8Wc28HEv4a.KZgcIKSiUjl(SelectedSource.Id, viewId, Settings.TargetSheetUniqueId, jW5c2uhbk8W.StorageToken));
			StatusText = "Da dat Viewport. Scan lai de cap nhat.";
		});
	}

	[CompilerGenerated]
	private async Task nRNc225nWI9()
	{
		string viewId = SelectedRow.ViewId;
		iyPc2eB2tqe(await v8Wc28HEv4a.KZgcIKSiUjl(SelectedSource.Id, viewId, Settings.TargetSheetUniqueId, jW5c2uhbk8W.StorageToken));
		StatusText = "Da dat Viewport. Scan lai de cap nhat.";
	}

	[CompilerGenerated]
	private bool KNZc2f6Wupf(object object_2)
	{
		if (Busy || SelectedSource == null)
		{
			return false;
		}
		return SelectedRow?.Item.Mapping != null;
	}

	[CompilerGenerated]
	private void Oq8c2ISXh7h(object object_2)
	{
		eyuc2qnZYdh?.Cancel();
	}

	[CompilerGenerated]
	private bool FjNc2ykSF6K(object object_2)
	{
		if (!Busy)
		{
			return false;
		}
		return eyuc2qnZYdh != null;
	}

	[CompilerGenerated]
	private void DsLc2Sts2v5(object object_2)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chon thu muc cache CAD2D";
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			Settings.CacheFolder = folderBrowserDialog.SelectedPath;
			OnPropertyChanged("Settings");
		}
	}

	[CompilerGenerated]
	private bool Llgc2Wjj9DK(object object_2)
	{
		return !Busy;
	}

	internal static bool CGJyVbrsHmkJE176KWaE()
	{
		return EbJIjwrsspSi1vhBH4kF == null;
	}
}

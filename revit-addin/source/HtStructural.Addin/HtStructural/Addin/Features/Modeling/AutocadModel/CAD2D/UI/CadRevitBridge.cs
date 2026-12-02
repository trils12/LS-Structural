using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public sealed class CadRevitBridge : IExternalEventHandler, IDisposable
{
	private readonly Document wiGcIonlmWt;

	private readonly ExternalEvent wmPcIk5jvOI;

	private Action<UIApplication> lq7cIARdIpG;

	private bool VG6cIFJeqH1;

	[CompilerGenerated]
	private Action<bool> PcjcIY270ZS;

	private static object gLmFurrHCejA5K8u3yKH;

	public Action<bool> SetWindowVisible
	{
		[CompilerGenerated]
		get
		{
			return PcjcIY270ZS;
		}
		[CompilerGenerated]
		set
		{
			PcjcIY270ZS = value;
		}
	}

	public CadRevitBridge(Document document_0)
	{
		wiGcIonlmWt = document_0;
		wmPcIk5jvOI = ExternalEvent.Create(this);
	}

	public bool EwocIuxvbU4(Document document_0)
	{
		if (wiGcIonlmWt.IsValidObject)
		{
			return wiGcIonlmWt.Equals(document_0);
		}
		return false;
	}

	public string GetName()
	{
		return "HT CAD 2D Manager";
	}

	private Task<T> C44cI1HJGTG<T>(Func<UIApplication, T> func_0)
	{
		if (!VG6cIFJeqH1)
		{
			if (lq7cIARdIpG == null)
			{
				TaskCompletionSource<T> Ff2hVJXtBwF = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
				lq7cIARdIpG = (UIApplication app) =>
				{
					try
					{
						if (!wiGcIonlmWt.IsValidObject || app.ActiveUIDocument == null || !wiGcIonlmWt.Equals(app.ActiveUIDocument.Document))
						{
							throw new InvalidOperationException("Hay kich hoat lai dung RVT da mo CAD2D Manager.");
						}
						Ff2hVJXtBwF.SetResult(func_0(app));
					}
					catch (Exception exception)
					{
						Ff2hVJXtBwF.SetException(exception);
					}
				};
				ExternalEventRequest externalEventRequest = wmPcIk5jvOI.Raise();
				if (externalEventRequest != ExternalEventRequest.Accepted)
				{
					lq7cIARdIpG = null;
					Ff2hVJXtBwF.SetException(new InvalidOperationException("Revit tu choi request: " + externalEventRequest));
				}
				return Ff2hVJXtBwF.Task;
			}
			throw new InvalidOperationException("Dang co request CAD2D cho Revit.");
		}
		throw new ObjectDisposedException("CadRevitBridge");
	}

	public void Execute(UIApplication uiapplication_0)
	{
		Action<UIApplication> action = lq7cIARdIpG;
		lq7cIARdIpG = null;
		action?.Invoke(uiapplication_0);
	}

	public Task<Cad2dProjectSnapshot> RMdcIOvJ2D4()
	{
		return C44cI1HJGTG((UIApplication uiapplication_0) => o6acIqlP3XM());
	}

	public Cad2dProjectSnapshot o6acIqlP3XM()
	{
		CadProjectState cadProjectState = Cad2dStateStorage.JJacfD1RBMh(wiGcIonlmWt);
		Cad2dProjectSnapshot cad2dProjectSnapshot = new Cad2dProjectSnapshot
		{
			State = cadProjectState,
			StorageToken = Cad2dStateStorage.BMPcfb2vh0N(wiGcIonlmWt),
			ProjectName = wiGcIonlmWt.Title,
			Sheets = (from ViewSheet s in new FilteredElementCollector(wiGcIonlmWt).OfClass(typeof(ViewSheet))
				where !s.IsPlaceholder
				select new Cad2dNamedOption
				{
					Id = s.UniqueId,
					Name = s.SheetNumber + " - " + s.Name
				} into s
				orderby s.Name
				select s).ToList(),
			TitleBlocks = (from FamilySymbol s in new FilteredElementCollector(wiGcIonlmWt).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().OfClass(typeof(FamilySymbol))
				select new Cad2dNamedOption
				{
					Id = s.UniqueId,
					Name = s.FamilyName + " : " + s.Name
				}).ToList(),
			DraftingTypes = (from ViewFamilyType t in new FilteredElementCollector(wiGcIonlmWt).OfClass(typeof(ViewFamilyType))
				where t.ViewFamily == ViewFamily.Drafting
				select new Cad2dNamedOption
				{
					Id = t.UniqueId,
					Name = t.Name
				}).ToList()
		};
		cad2dProjectSnapshot.Sheets.Insert(0, new Cad2dNamedOption
		{
			Name = "Theo SHEET_NUMBER trong CAD"
		});
		cad2dProjectSnapshot.TitleBlocks.Insert(0, new Cad2dNamedOption
		{
			Name = "(Chon Title Block)"
		});
		cad2dProjectSnapshot.DraftingTypes.Insert(0, new Cad2dNamedOption
		{
			Name = "Drafting Type mac dinh"
		});
		foreach (CadViewMapping mapping in cadProjectState.Mappings)
		{
			try
			{
				Cad2dLinkFactory.Validate(wiGcIonlmWt, mapping);
			}
			catch (Exception ex)
			{
				cad2dProjectSnapshot.MappingErrors[mapping.SourceId + "/" + mapping.ViewId] = ex.Message;
			}
		}
		return cad2dProjectSnapshot;
	}

	public Task<Cad2dProjectSnapshot> vfpcIg1chVR(CadProjectState cadProjectState_0, string string_0)
	{
		CadProjectState n8nhVGkkBlp = Cad2dStateStorage.Copy(cadProjectState_0);
		return C44cI1HJGTG((UIApplication _) =>
		{
			YVMcIELuCtL(string_0);
			using (Transaction transaction = new Transaction(wiGcIonlmWt, "HT CAD2D Settings"))
			{
				transaction.Start();
				Cad2dStateStorage.Save(wiGcIonlmWt, n8nhVGkkBlp);
				if (transaction.Commit() != TransactionStatus.Committed)
				{
					throw new InvalidOperationException("Khong luu duoc CAD2D settings.");
				}
			}
			return o6acIqlP3XM();
		});
	}

	public Task<Cad2dSyncResult> ku2cIa4bACH(Cad2dSyncRequest h02orccIm9Q2nHFNWw56_0)
	{
		return C44cI1HJGTG((UIApplication _) => new Cad2dSyncApplier().Apply(wiGcIonlmWt, h02orccIm9Q2nHFNWw56_0));
	}

	public Task<Cad2dProjectSnapshot> KZgcIKSiUjl(string string_0, string string_1, string string_2, string string_3)
	{
		return C44cI1HJGTG((UIApplication app) =>
		{
			YVMcIELuCtL(string_3);
			CadProjectState cadProjectState = Cad2dStateStorage.JJacfD1RBMh(wiGcIonlmWt);
			CadViewMapping cadViewMapping = cadProjectState.Mappings.Single((CadViewMapping m) => m.SourceId == string_0 && m.ViewId.Equals(string_1, StringComparison.OrdinalIgnoreCase));
			Cad2dLinkFactory.Validate(wiGcIonlmWt, cadViewMapping);
			if (!string.IsNullOrEmpty(cadViewMapping.ViewportUniqueId))
			{
				throw new InvalidOperationException("Drawing da co Viewport. Sync se giu vi tri hien tai.");
			}
			ViewSheet viewSheet = (string.IsNullOrEmpty(string_2) ? (app.ActiveUIDocument.ActiveView as ViewSheet) : (wiGcIonlmWt.GetElement(string_2) as ViewSheet));
			if (viewSheet == null)
			{
				throw new InvalidOperationException("Chon Sheet trong Settings hoac mo Sheet dich truoc.");
			}
			try
			{
				SetWindowVisible?.Invoke(obj: false);
				app.ActiveUIDocument.ActiveView = viewSheet;
				SelectionPromptBanner.Show("CAD 2D Manager", "Chon tam Viewport tren Sheet", "ESC de huy");
				XYZ xyz_ = app.ActiveUIDocument.Selection.PickPoint("Chon tam Viewport CAD2D");
				using (Transaction transaction = new Transaction(wiGcIonlmWt, "HT CAD2D Place Viewport"))
				{
					transaction.Start();
					Viewport viewport = Cad2dViewportPlacer.OEycI9Zb8Ux(wiGcIonlmWt, (ViewDrafting)wiGcIonlmWt.GetElement(cadViewMapping.RevitViewUniqueId), viewSheet, xyz_);
					cadViewMapping.ViewportUniqueId = viewport.UniqueId;
					cadViewMapping.SheetUniqueId = viewSheet.UniqueId;
					Cad2dStateStorage.Save(wiGcIonlmWt, cadProjectState);
					if (transaction.Commit() != TransactionStatus.Committed)
					{
						throw new InvalidOperationException("Khong dat duoc Viewport.");
					}
				}
				return o6acIqlP3XM();
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
				SetWindowVisible?.Invoke(obj: true);
			}
		});
	}

	private void YVMcIELuCtL(string string_0)
	{
		if (wiGcIonlmWt.IsReadOnly || wiGcIonlmWt.IsFamilyDocument || wiGcIonlmWt.IsModifiable)
		{
			throw new InvalidOperationException("Document khong san sang.");
		}
		if (Cad2dStateStorage.BMPcfb2vh0N(wiGcIonlmWt) != string_0)
		{
			throw new InvalidOperationException("Mapping da thay doi. Refresh du lieu truoc.");
		}
	}

	public void Dispose()
	{
		if (lq7cIARdIpG == null)
		{
			VG6cIFJeqH1 = true;
			wmPcIk5jvOI.Dispose();
		}
	}

	[CompilerGenerated]
	private Cad2dProjectSnapshot h4OcI4dW2sP(UIApplication uiapplication_0)
	{
		return o6acIqlP3XM();
	}

	internal static bool nSbvq8rHirSFmbV7bmk9()
	{
		return gLmFurrHCejA5K8u3yKH == null;
	}
}

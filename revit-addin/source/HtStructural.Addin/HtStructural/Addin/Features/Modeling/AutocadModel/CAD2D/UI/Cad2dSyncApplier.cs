using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

internal sealed class Cad2dSyncApplier
{
	private sealed class xGPoLRhVcwMQZhXhHDfB : IFailuresPreprocessor
	{
		private static object xTG0TCyPs8bY8RHff8Gi;

		public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor_0)
		{
			foreach (FailureMessageAccessor failureMessage in failuresAccessor_0.GetFailureMessages())
			{
				if (failureMessage.GetSeverity() == FailureSeverity.Error)
				{
					return FailureProcessingResult.ProceedWithRollBack;
				}
			}
			return FailureProcessingResult.Continue;
		}

		internal static bool MKX8TyyPHqxn9kc5VRPd()
		{
			return xTG0TCyPs8bY8RHff8Gi == null;
		}
	}

	private static object rZBWyhrspvhoDUeRM1we;

	public Cad2dSyncResult Apply(Document doc, Cad2dSyncRequest request)
	{
		if (doc.IsReadOnly || doc.IsFamilyDocument || doc.IsModifiable)
		{
			throw new InvalidOperationException("Document khong san sang cho CAD2D sync.");
		}
		if (!(Cad2dStateStorage.BMPcfb2vh0N(doc) != request.StorageToken))
		{
			if (Cad2dNamingHelper.NExcfG1jN9S(request.Source.FilePath) != request.SourceHash)
			{
				throw new InvalidOperationException("DWG da thay doi sau Scan. Scan lai truoc Sync.");
			}
			Cad2dSyncResult cad2dSyncResult = new Cad2dSyncResult();
			CadProjectState cadProjectState = Cad2dStateStorage.Copy(request.State);
			string text = cadProjectState.Settings.CacheFolder;
			if (string.IsNullOrWhiteSpace(text))
			{
				if (doc.IsModelInCloud || string.IsNullOrEmpty(doc.PathName) || !Path.IsPathRooted(doc.PathName))
				{
					throw new InvalidOperationException("RVT cloud / chua Save: chon Cache Folder trong Settings.");
				}
				text = Path.Combine(Path.GetDirectoryName(doc.PathName), ".HT_Structural", "CAD2D", "Cache");
			}
			text = Path.GetFullPath(text);
			List<Cad2dCacheTransaction> list = new List<Cad2dCacheTransaction>();
			using TransactionGroup transactionGroup = new TransactionGroup(doc, "HT CAD 2D Sync");
			transactionGroup.Start();
			try
			{
				foreach (Cad2dSyncPlanItem item in request.Items)
				{
					if (!item.CanSync)
					{
						continue;
					}
					CadProjectState cadProjectState2 = Cad2dStateStorage.Copy(cadProjectState);
					Cad2dCacheTransaction cad2dCacheTransaction = null;
					try
					{
						string text2 = ((item.Mapping != null) ? item.Mapping.CacheFile : Path.Combine(text, cadProjectState.ProjectId, request.Source.Id, Cad2dNamingHelper.mXtcfwosd6d(item.Frame.ViewId)));
						if (item.Mapping != null)
						{
							Cad2dLinkFactory.Validate(doc, item.Mapping);
						}
						if (request.StagedFiles.TryGetValue(item.Frame.Handle, out var value))
						{
							cad2dCacheTransaction = new Cad2dCacheTransaction(value, text2);
						}
						else if (!File.Exists(text2) || item.Mapping == null || Cad2dNamingHelper.NExcfG1jN9S(text2) != item.Mapping.CacheHash)
						{
							throw new InvalidOperationException("Cache bi mat / thay doi. Scan lai hoac Sync All.");
						}
						using (Transaction transaction = new Transaction(doc, "CAD2D " + item.Frame.ViewId))
						{
							transaction.Start();
							transaction.SetFailureHandlingOptions(transaction.GetFailureHandlingOptions().SetFailuresPreprocessor(new xGPoLRhVcwMQZhXhHDfB()).SetClearAfterRollback(bFlag: true));
							CadViewMapping mapping = dP4cIGq9lLq(doc, cadProjectState, request.Source.Id, item, text2, cad2dCacheTransaction != null, cad2dSyncResult.Messages);
							cadProjectState.Mappings.RemoveAll((CadViewMapping m) => m.SourceId == mapping.SourceId && m.ViewId.Equals(mapping.ViewId, StringComparison.OrdinalIgnoreCase));
							cadProjectState.Mappings.Add(mapping);
							Cad2dStateStorage.Save(doc, cadProjectState);
							if (transaction.Commit() != TransactionStatus.Committed)
							{
								throw new InvalidOperationException("Revit khong commit transaction.");
							}
						}
						if (cad2dCacheTransaction != null)
						{
							list.Add(cad2dCacheTransaction);
						}
						cad2dSyncResult.Succeeded++;
						Cad2dLogger.wD7cIVSCmgl(doc.Title + " | " + request.Source.FilePath + " | " + item.Frame.ViewId + " | SYNC OK");
					}
					catch (Exception ex)
					{
						cadProjectState = cadProjectState2;
						cad2dCacheTransaction?.Dispose();
						cad2dSyncResult.Messages.Add(item.Frame.ViewId + ": " + ex.Message);
						Cad2dLogger.wD7cIVSCmgl(doc.Title + " | " + request.Source.FilePath + " | " + item.Frame.ViewId + " | ERROR " + ex);
					}
				}
				if (cad2dSyncResult.Succeeded == 0)
				{
					transactionGroup.RollBack();
				}
				else if (transactionGroup.Assimilate() != TransactionStatus.Committed)
				{
					throw new InvalidOperationException("Khong commit duoc CAD2D TransactionGroup.");
				}
				foreach (Cad2dCacheTransaction item2 in list)
				{
					item2.lWncfoT8bDL();
				}
				return cad2dSyncResult;
			}
			finally
			{
				foreach (Cad2dCacheTransaction item3 in list)
				{
					item3.Dispose();
				}
			}
		}
		throw new InvalidOperationException("Mapping da thay doi. Refresh va Scan lai.");
	}

	private static CadViewMapping dP4cIGq9lLq(Document document_0, CadProjectState cadProjectState_0, string string_0, Cad2dSyncPlanItem cad2dSyncPlanItem_0, string string_1, bool bool_0, List<string> list_0)
	{
		CadFrame frame = cad2dSyncPlanItem_0.Frame;
		CadSettings settings = cadProjectState_0.Settings;
		CadViewMapping cadViewMapping = ((cad2dSyncPlanItem_0.Mapping != null) ? Cad2dStateStorage.Copy(cad2dSyncPlanItem_0.Mapping) : new CadViewMapping
		{
			SourceId = string_0,
			ViewId = frame.ViewId
		});
		Viewport viewport = null;
		XYZ xyz_ = null;
		ViewDrafting H8ChVZRanhk;
		if (cad2dSyncPlanItem_0.Mapping != null)
		{
			H8ChVZRanhk = (ViewDrafting)document_0.GetElement(cadViewMapping.RevitViewUniqueId);
			if (!string.IsNullOrEmpty(cadViewMapping.ViewportUniqueId))
			{
				viewport = (Viewport)document_0.GetElement(cadViewMapping.ViewportUniqueId);
				xyz_ = viewport.GetBoxCenter();
			}
			if (bool_0)
			{
				Cad2dLinkFactory.OLOcILeHWrc(document_0, cadViewMapping);
			}
			if (settings.AutoRename && H8ChVZRanhk.Name != "CAD - " + frame.ViewName)
			{
				H8ChVZRanhk.Name = "CAD - " + frame.ViewName;
			}
			if (settings.ApplyChangedScale && frame.RequestedScale != cadViewMapping.RequestedScale)
			{
				H8ChVZRanhk.Scale = ((!settings.AutoFit) ? frame.RequestedScale : CadScaleFitter.AutoFit(frame.WidthMm, frame.HeightMm, settings));
			}
		}
		else
		{
			H8ChVZRanhk = CadDraftingViewFactory.Create(document_0, frame, settings);
			ImportInstance importInstance = Cad2dLinkFactory.Create(document_0, H8ChVZRanhk, string_1);
			cadViewMapping.RevitViewUniqueId = H8ChVZRanhk.UniqueId;
			cadViewMapping.InstanceUniqueId = importInstance.UniqueId;
			cadViewMapping.LinkTypeUniqueId = document_0.GetElement(importInstance.GetTypeId()).UniqueId;
		}
		if (string.IsNullOrEmpty(cadViewMapping.ViewportUniqueId))
		{
			Viewport viewport2 = new FilteredElementCollector(document_0).OfClass(typeof(Viewport)).Cast<Viewport>().FirstOrDefault((Viewport v) => v.ViewId == H8ChVZRanhk.Id);
			if (viewport2 == null)
			{
				ViewSheet viewSheet = Cad2dSheetFactory.IDMcIelDW9p(document_0, frame, settings);
				if (viewSheet == null || viewSheet.GetAllViewports().Count != 0)
				{
					list_0.Add(frame.ViewId + ": View/Link da san sang; dung Dat len Sheet de chon vi tri.");
				}
				else
				{
					Viewport viewport3 = Cad2dViewportPlacer.OEycI9Zb8Ux(document_0, H8ChVZRanhk, viewSheet, null);
					cadViewMapping.ViewportUniqueId = viewport3.UniqueId;
					cadViewMapping.SheetUniqueId = viewSheet.UniqueId;
				}
			}
			else
			{
				cadViewMapping.ViewportUniqueId = viewport2.UniqueId;
				cadViewMapping.SheetUniqueId = document_0.GetElement(viewport2.SheetId).UniqueId;
			}
		}
		document_0.Regenerate();
		Cad2dViewportPlacer.nGscIxZOKEx(viewport, xyz_);
		cadViewMapping.CacheFile = string_1;
		cadViewMapping.CacheHash = Cad2dNamingHelper.NExcfG1jN9S(string_1);
		cadViewMapping.GeometryHash = frame.GeometryHash;
		cadViewMapping.MetadataHash = Cad2dNamingHelper.L2XcfhDY7d7(frame);
		cadViewMapping.RequestedScale = frame.RequestedScale;
		cadViewMapping.LastSyncUtc = DateTime.UtcNow.ToString("O");
		return cadViewMapping;
	}

	internal static bool og6W0Rrstw3Md66UkA7f()
	{
		return rZBWyhrspvhoDUeRM1we == null;
	}
}

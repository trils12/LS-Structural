using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

public static class Cad2dSyncPlanner
{
	public static List<Cad2dSyncPlanItem> Plan(string sourceId, IEnumerable<CadFrame> frames, IEnumerable<CadViewMapping> mappings)
	{
		List<CadFrame> TPtGzYPxAgZ = frames.ToList();
		List<CadViewMapping> source = mappings.Where((CadViewMapping m) => m.SourceId == sourceId).ToList();
		HashSet<string> hashSet = new HashSet<string>(from g in TPtGzYPxAgZ.GroupBy((CadFrame f) => (f.ViewId ?? "").Trim(), StringComparer.OrdinalIgnoreCase)
			where g.Count() > 1
			select g.Key, StringComparer.OrdinalIgnoreCase);
		if (!source.GroupBy((CadViewMapping m) => m.ViewId, StringComparer.OrdinalIgnoreCase).Any((IGrouping<string, CadViewMapping> g) => g.Count() > 1))
		{
			List<Cad2dSyncPlanItem> list = new List<Cad2dSyncPlanItem>();
			foreach (CadFrame IxUGztxn2Tb in TPtGzYPxAgZ)
			{
				CadViewMapping cadViewMapping = source.FirstOrDefault((CadViewMapping x) => string.Equals(x.ViewId, IxUGztxn2Tb.ViewId, StringComparison.OrdinalIgnoreCase));
				Cad2dSyncPlanItem cad2dSyncPlanItem2 = new Cad2dSyncPlanItem
				{
					Frame = IxUGztxn2Tb,
					Mapping = cadViewMapping,
					Message = (IxUGztxn2Tb.Warning ?? "")
				};
				if (string.IsNullOrWhiteSpace(IxUGztxn2Tb.ViewId) || !string.IsNullOrEmpty(IxUGztxn2Tb.Error))
				{
					cad2dSyncPlanItem2.Status = "ERROR";
					cad2dSyncPlanItem2.Message = ((!string.IsNullOrWhiteSpace(IxUGztxn2Tb.ViewId)) ? IxUGztxn2Tb.Error : "Thieu VIEW_ID");
				}
				else if (!hashSet.Contains(IxUGztxn2Tb.ViewId.Trim()))
				{
					cad2dSyncPlanItem2.NeedsExport = cadViewMapping == null || cadViewMapping.GeometryHash != IxUGztxn2Tb.GeometryHash;
					Cad2dSyncPlanItem cad2dSyncPlanItem3 = cad2dSyncPlanItem2;
					string status;
					if (cadViewMapping == null)
					{
						status = "NEW";
					}
					else
					{
						status = ((!cad2dSyncPlanItem2.NeedsExport && !(cadViewMapping.MetadataHash != Cad2dNamingHelper.L2XcfhDY7d7(IxUGztxn2Tb))) ? "UNCHANGED" : "CHANGED");
					}
					cad2dSyncPlanItem3.Status = status;
				}
				else
				{
					cad2dSyncPlanItem2.Status = "DUPLICATE_ID";
					cad2dSyncPlanItem2.Message = "VIEW_ID trung trong DWG";
				}
				list.Add(cad2dSyncPlanItem2);
			}
			{
				foreach (CadViewMapping item in source.Where((CadViewMapping m) => !TPtGzYPxAgZ.Any((CadFrame f) => string.Equals(f.ViewId, m.ViewId, StringComparison.OrdinalIgnoreCase))))
				{
					list.Add(new Cad2dSyncPlanItem
					{
						Mapping = item,
						Frame = new CadFrame
						{
							ViewId = item.ViewId,
							ViewName = item.ViewId
						},
						Status = "MISSING",
						Message = "Giu nguyen View / Sheet trong Revit"
					});
				}
				return list;
			}
		}
		throw new InvalidDataException("Mapping trung VIEW_ID. Dung sync de tranh ghi de.");
	}
}

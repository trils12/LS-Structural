using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Revit;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;


public sealed class TownhouseRevitBridgeHandler : IExternalEventHandler
{
	private readonly TownhouseWorkspaceViewModel HIZlOH7atyo;

	private readonly Dispatcher GYilOUM6f7B;

	private readonly object XSElOL8SR94 = new object();

	private TownhouseRevitRequestKind wKFlOCo1wiO;

	private TownhouseCommitSnapshot? dl9lOiGVXXN;

	internal static object Xio0kFQrW3Nn7dUqITSh;

	public TownhouseRevitBridgeHandler(TownhouseWorkspaceViewModel segzxflXE8DpRxa9Iyw9_1)
	{
		HIZlOH7atyo = segzxflXE8DpRxa9Iyw9_1 ?? throw new ArgumentNullException("viewModel");
		GYilOUM6f7B = Dispatcher.CurrentDispatcher;
	}

	public bool dfhlOnJrae6(TownhouseRevitRequestKind townhouseRevitRequestKind_1, TownhouseCommitSnapshot? townhouseCommitSnapshot_1 = null)
	{
		lock (XSElOL8SR94)
		{
			if (wKFlOCo1wiO == TownhouseRevitRequestKind.None)
			{
				wKFlOCo1wiO = townhouseRevitRequestKind_1;
				dl9lOiGVXXN = townhouseCommitSnapshot_1;
				return true;
			}
			return false;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		TownhouseRevitRequestKind townhouseRevitRequestKind;
		TownhouseCommitSnapshot townhouseCommitSnapshot;
		lock (XSElOL8SR94)
		{
			townhouseRevitRequestKind = wKFlOCo1wiO;
			townhouseCommitSnapshot = dl9lOiGVXXN;
			wKFlOCo1wiO = TownhouseRevitRequestKind.None;
			dl9lOiGVXXN = null;
		}
		if (townhouseRevitRequestKind == TownhouseRevitRequestKind.None)
		{
			return;
		}
		try
		{
			Document document = uiapplication_0.ActiveUIDocument?.Document;
			if (document == null)
			{
				foreach (Document document2 in uiapplication_0.Application.Documents)
				{
					if (!document2.IsLinked && !document2.IsFamilyDocument)
					{
						document = document2;
						break;
					}
				}
			}
			if (document == null)
			{
				return;
			}
			switch (townhouseRevitRequestKind)
			{
			case TownhouseRevitRequestKind.ExtractLinkData:
			{
				RevitLinkUnderlayReader revitLinkUnderlayReader5 = new RevitLinkUnderlayReader();
				long num5 = HIZlOH7atyo.SelectedLink?.InstanceId ?? (-1L);
				if (num5 > 0L)
				{
					(List<DraftGrid>, List<DraftLevel>) tuple2 = revitLinkUnderlayReader5.pUqlONhHl4c(document, num5);
					List<DraftGrid> EnKJ6O0OqfI = tuple2.Item1;
					List<DraftLevel> delJ6qQ1j6s = tuple2.Item2;
					Dictionary<string, LinkUnderlayData> siyJ6gwA9Kr = revitLinkUnderlayReader5.ptylOcfOZcH(document, num5, HIZlOH7atyo.UnderlayOptions.CutHeightMm);
					a32lOsTk7Kw(() =>
					{
						HIZlOH7atyo.Fxsl265LxWP(EnKJ6O0OqfI, delJ6qQ1j6s, siyJ6gwA9Kr);
					});
				}
				break;
			}
			default:
			{
				GridImportResult Gf8JrURx5jD = new RevitGridReader().R6al7cOVIMw(document);
				a32lOsTk7Kw(() =>
				{
					HIZlOH7atyo.imIl0NmtqAi(Gf8JrURx5jD);
				});
				break;
			}
			case TownhouseRevitRequestKind.Commit:
				if (townhouseCommitSnapshot != null)
				{
					TownhouseBuildResult PGWJ6IXc66Y = new TownhouseRevitBuilder().xR1l70Z9B8h(document, townhouseCommitSnapshot);
					a32lOsTk7Kw(() =>
					{
						HIZlOH7atyo.OAol0jfBcFp(PGWJ6IXc66Y.Summary);
					});
				}
				break;
			case TownhouseRevitRequestKind.Preflight:
			{
				RevitProjectCatalog revit = new RevitTypeCatalogReader().Fenl7RisjII(document);
				CommitPreview o70J60ZSYcc = new CommitPreviewBuilder().mhFMnD5MQKN(HIZlOH7atyo.Session.Document, revit);
				a32lOsTk7Kw(() =>
				{
					HIZlOH7atyo.iBcl0mEmduT(o70J60ZSYcc);
				});
				break;
			}
			case TownhouseRevitRequestKind.ExtractLevelsOnly:
			{
				RevitLinkUnderlayReader revitLinkUnderlayReader2 = new RevitLinkUnderlayReader();
				long num2 = HIZlOH7atyo.SelectedLink?.InstanceId ?? (-1L);
				if (num2 > 0L)
				{
					List<DraftLevel> ijtJ6Y5rxiN = revitLinkUnderlayReader2.pUqlONhHl4c(document, num2).Item2;
					a32lOsTk7Kw(() =>
					{
						HIZlOH7atyo.Fxsl265LxWP(new List<DraftGrid>(), ijtJ6Y5rxiN, new Dictionary<string, LinkUnderlayData>());
					});
				}
				break;
			}
			case TownhouseRevitRequestKind.ExtractUnderlayOnly:
			{
				RevitLinkUnderlayReader revitLinkUnderlayReader4 = new RevitLinkUnderlayReader();
				long num4 = HIZlOH7atyo.SelectedLink?.InstanceId ?? (-1L);
				if (num4 > 0L)
				{
					Dictionary<string, LinkUnderlayData> VN6J6Emyr9n = revitLinkUnderlayReader4.ptylOcfOZcH(document, num4, HIZlOH7atyo.UnderlayOptions.CutHeightMm);
					a32lOsTk7Kw(() =>
					{
						HIZlOH7atyo.SuPl2Q9McM5(VN6J6Emyr9n);
					});
				}
				break;
			}
			case TownhouseRevitRequestKind.ExtractRevitCadLinkData:
			{
				RevitLinkUnderlayReader revitLinkUnderlayReader3 = new RevitLinkUnderlayReader();
				long num3 = HIZlOH7atyo.SelectedRevitCadLink?.InstanceId ?? (-1L);
				if (num3 > 0L)
				{
					string string_ = (HIZlOH7atyo.Session.Document.CJqlgHN2OXp(HIZlOH7atyo.ActiveLevelId, out var a1pAeylq2gKgmJQGorCV_) ? a1pAeylq2gKgmJQGorCV_.Name : "Tầng hiện hành");
					CadUnderlayData bmpJrneSHkT = revitLinkUnderlayReader3.XIQlOxkZVOc(document, num3, string_);
					a32lOsTk7Kw(() =>
					{
						HIZlOH7atyo.TCTl2GOaBtv(bmpJrneSHkT);
					});
				}
				break;
			}
			case TownhouseRevitRequestKind.RefreshCadLinks:
			{
				IReadOnlyList<CadLinkInfo> UyQJ6tDFVlc = new RevitLinkUnderlayReader().xBalO98b0Zx(document);
				a32lOsTk7Kw(() =>
				{
					HIZlOH7atyo.BMYl2vkAr3x(UyQJ6tDFVlc);
				});
				break;
			}
			case TownhouseRevitRequestKind.RefreshLinks:
			{
				IReadOnlyList<RevitLinkInfo> OPKJ6uFSwMG = new RevitLinkUnderlayReader().C7glOMZl8b0(document);
				a32lOsTk7Kw(() =>
				{
					HIZlOH7atyo.nlJl2bdOPlu(OPKJ6uFSwMG);
				});
				break;
			}
			case TownhouseRevitRequestKind.ExtractGridsOnly:
			{
				RevitLinkUnderlayReader revitLinkUnderlayReader = new RevitLinkUnderlayReader();
				long num = HIZlOH7atyo.SelectedLink?.InstanceId ?? (-1L);
				if (num > 0L)
				{
					List<DraftGrid> F1MJ6kQbgAP;
					(F1MJ6kQbgAP, _) = revitLinkUnderlayReader.pUqlONhHl4c(document, num);
					a32lOsTk7Kw(() =>
					{
						HIZlOH7atyo.Fxsl265LxWP(F1MJ6kQbgAP, new List<DraftLevel>(), new Dictionary<string, LinkUnderlayData>());
					});
				}
				break;
			}
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception O5qJ6WC5jo4 = ex2;
			a32lOsTk7Kw(() =>
			{
				HIZlOH7atyo.vtTl0cZxAZC(O5qJ6WC5jo4.Message);
			});
		}
	}

	private void a32lOsTk7Kw(Action action_0)
	{
		if (GYilOUM6f7B != null)
		{
			GYilOUM6f7B.BeginInvoke((Delegate)action_0, (DispatcherPriority)4, Array.Empty<object>());
			return;
		}
		System.Windows.Application current = System.Windows.Application.Current;
		if (((current != null) ? ((DispatcherObject)current).Dispatcher : null) == null)
		{
			action_0();
		}
		else
		{
			((DispatcherObject)System.Windows.Application.Current).Dispatcher.BeginInvoke((Delegate)action_0, (DispatcherPriority)4, Array.Empty<object>());
		}
	}

	public string GetName()
	{
		return "HT Townhouse Canvas Revit Bridge";
	}

	internal static bool qnxIXbQr8TYd1TXYNKGR()
	{
		return Xio0kFQrW3Nn7dUqITSh == null;
	}
}

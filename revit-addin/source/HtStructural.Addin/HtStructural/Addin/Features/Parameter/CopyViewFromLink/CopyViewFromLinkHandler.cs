using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Parameter.CopyViewFromLink;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class CopyViewFromLinkHandler : IExternalEventHandler
{
	private class n0EJMOTbg9fwtONCdrmF
	{
		[CompilerGenerated]
		private View ScyTbaNXZjc;

		[CompilerGenerated]
		private OverrideGraphicSettings viLTbKlEuap;

		[CompilerGenerated]
		private bool okHTbEEM803;

		[CompilerGenerated]
		private bool TBaTb4h7xmF;

		internal static object sg2W8orj2mZ0aC9RkamL;

		public View View
		{
			[CompilerGenerated]
			get
			{
				return ScyTbaNXZjc;
			}
			[CompilerGenerated]
			set
			{
				ScyTbaNXZjc = value;
			}
		}

		public OverrideGraphicSettings Overrides
		{
			[CompilerGenerated]
			get
			{
				return viLTbKlEuap;
			}
			[CompilerGenerated]
			set
			{
				viLTbKlEuap = value;
			}
		}

		public bool IsVisible
		{
			[CompilerGenerated]
			get
			{
				return okHTbEEM803;
			}
			[CompilerGenerated]
			set
			{
				okHTbEEM803 = value;
			}
		}

		public bool IsEnabled
		{
			[CompilerGenerated]
			get
			{
				return TBaTb4h7xmF;
			}
			[CompilerGenerated]
			set
			{
				TBaTb4h7xmF = value;
			}
		}

		internal static bool BU1YI6rjft7tq6Ovfpak()
		{
			return sg2W8orj2mZ0aC9RkamL == null;
		}
	}

	private class r6S1YTTboHDmRFydRn8B
	{
		[CompilerGenerated]
		private ElementId R63Tbkl06cV;

		[CompilerGenerated]
		private XYZ UcjTbAW31Pe;

		internal static object WCrYrSrjyLACDtY04XLf;

		public ElementId SheetId
		{
			[CompilerGenerated]
			get
			{
				return R63Tbkl06cV;
			}
			[CompilerGenerated]
			set
			{
				R63Tbkl06cV = value;
			}
		}

		public XYZ Point
		{
			[CompilerGenerated]
			get
			{
				return UcjTbAW31Pe;
			}
			[CompilerGenerated]
			set
			{
				UcjTbAW31Pe = value;
			}
		}

		internal static bool aR7tAQrjSwPRCmRXkNLe()
		{
			return WCrYrSrjyLACDtY04XLf == null;
		}
	}

	private class qnb6aITbFT0aXXZMG1EJ
	{
		[CompilerGenerated]
		private ElementId mFDTbYOtKym;

		[CompilerGenerated]
		private XYZ GfATbd0oX1d;

		private static object vsBpwlrj88gdB82GHrPP;

		public ElementId SheetId
		{
			[CompilerGenerated]
			get
			{
				return mFDTbYOtKym;
			}
			[CompilerGenerated]
			set
			{
				mFDTbYOtKym = value;
			}
		}

		public XYZ Center
		{
			[CompilerGenerated]
			get
			{
				return GfATbd0oX1d;
			}
			[CompilerGenerated]
			set
			{
				GfATbd0oX1d = value;
			}
		}

		internal static bool jN70rSrj5EPVYk112UZc()
		{
			return vsBpwlrj88gdB82GHrPP == null;
		}
	}

	[CompilerGenerated]
	private CopyViewFromLinkViewModel lFlc5k0RbO;

	private static object GweYhChWycAeSSmugZA4;

	public CopyViewFromLinkViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return lFlc5k0RbO;
		}
		[CompilerGenerated]
		set
		{
			lFlc5k0RbO = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		if (ViewModel == null)
		{
			return;
		}
		Document document = uiapplication_0.ActiveUIDocument.Document;
		List<CopyViewFromLinkViewModel.W556mtZir1sO43ZeFj7d> list = ViewModel.BL0HxarUVNf();
		if (list == null || list.Count == 0)
		{
			return;
		}
		SourceDocumentItem selectedSource = ViewModel.SelectedSource;
		if (selectedSource == null)
		{
			return;
		}
		Document document2 = selectedSource.Document;
		if (document2 != null)
		{
			bool isOverwriteExisting = ViewModel.IsOverwriteExisting;
			int num = 0;
			int num2 = 0;
			try
			{
				using (TransactionGroup transactionGroup = new TransactionGroup(document, "Copy Views From Source"))
				{
					transactionGroup.Start();
					CopyPasteOptions copyPasteOptions = new CopyPasteOptions();
					copyPasteOptions.SetDuplicateTypeNamesHandler(new UseDestinationTypesHandler());
					foreach (CopyViewFromLinkViewModel.W556mtZir1sO43ZeFj7d item in list)
					{
						try
						{
							using Transaction transaction = new Transaction(document, "Copy View: " + item.OriginalName);
							transaction.Start();
							string string_ = (string.IsNullOrWhiteSpace(item.NewName) ? item.OriginalName : item.NewName);
							bool flag = false;
							switch (item.ViewType)
							{
							case "View Template":
								flag = qlbcfm5U89(document2, document, item, string_, isOverwriteExisting, copyPasteOptions);
								break;
							default:
							{
								List<ElementId> elementsToCopy = new List<ElementId> { item.SourceViewId };
								ICollection<ElementId> collection = ElementTransformUtils.CopyElements(document2, elementsToCopy, document, null, copyPasteOptions);
								if (collection != null && collection.Count > 0)
								{
									VOKc8FvFDt(document, collection, item);
									item.Status = "Da copy";
									flag = true;
								}
								break;
							}
							case "Legend":
								flag = svLcSrrj8U(document2, document, item, string_, isOverwriteExisting, copyPasteOptions);
								break;
							case "Schedule":
								flag = QP5cyM6JZx(document2, document, item, string_, isOverwriteExisting, copyPasteOptions);
								break;
							case "Filter":
								flag = TX5cIOptAX(document2, document, item, string_, isOverwriteExisting, copyPasteOptions);
								break;
							case "Drafting View":
								flag = rk3cWGng6T(document2, document, item, string_, isOverwriteExisting, copyPasteOptions);
								break;
							}
							if (!flag)
							{
								transaction.RollBack();
								item.Status = "Loi: Khong the sao chep";
								num2++;
							}
							else
							{
								transaction.Commit();
								num++;
							}
						}
						catch (Exception ex)
						{
							item.Status = "Loi: " + ex.Message;
							num2++;
						}
					}
					transactionGroup.Assimilate();
				}
				if (num2 == 0)
				{
					ViewModel.StatusMessage = $"Thanh cong! Da sao chep {num} muc.";
				}
				else
				{
					ViewModel.StatusMessage = $"Hoan thanh: {num} thanh cong, {num2} that bai.";
				}
				return;
			}
			catch (Exception ex2)
			{
				ViewModel.StatusMessage = "Loi: " + ex2.Message;
				return;
			}
		}
		ViewModel.StatusMessage = (selectedSource.IsLink ? "Loi: File Link chua duoc load." : "Loi: Khong the truy cap file project.");
	}

	private bool qlbcfm5U89(Document document_0, Document document_1, CopyViewFromLinkViewModel.W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d_0, string string_0, bool bool_0, CopyPasteOptions copyPasteOptions_0)
	{
		View iUyTvZwMGj8 = null;
		if (bool_0)
		{
			iUyTvZwMGj8 = new FilteredElementCollector(document_1).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View v) => v.IsTemplate && string.Equals(v.Name, string_0, StringComparison.OrdinalIgnoreCase));
		}
		List<View> list = null;
		if (iUyTvZwMGj8 != null)
		{
			list = (from View v in new FilteredElementCollector(document_1).OfClass(typeof(View))
				where !v.IsTemplate && v.ViewTemplateId == iUyTvZwMGj8.Id
				select v).ToList();
			try
			{
				iUyTvZwMGj8.Name = string_0 + "_old_" + Guid.NewGuid().ToString("N").Substring(0, 6);
			}
			catch
			{
			}
		}
		ICollection<ElementId> collection = ElementTransformUtils.CopyElements(document_0, new List<ElementId> { w556mtZir1sO43ZeFj7d_0.SourceViewId }, document_1, null, copyPasteOptions_0);
		if (collection == null || collection.Count == 0)
		{
			return false;
		}
		View view = collection.Select((ElementId id) => document_1.GetElement(id)).OfType<View>().FirstOrDefault((View v) => v.IsTemplate);
		if (view != null)
		{
			try
			{
				view.Name = string_0;
			}
			catch
			{
				try
				{
					view.Name = string_0 + "_Copy";
				}
				catch
				{
				}
			}
			if (iUyTvZwMGj8 == null)
			{
				w556mtZir1sO43ZeFj7d_0.Status = "Da copy";
			}
			else
			{
				if (list != null)
				{
					foreach (View item in list)
					{
						try
						{
							item.ViewTemplateId = view.Id;
						}
						catch
						{
						}
					}
				}
				try
				{
					document_1.Delete(iUyTvZwMGj8.Id);
				}
				catch
				{
				}
				w556mtZir1sO43ZeFj7d_0.Status = "Da ghi de";
			}
			return true;
		}
		return false;
	}

	private bool TX5cIOptAX(Document document_0, Document document_1, CopyViewFromLinkViewModel.W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d_0, string string_0, bool bool_0, CopyPasteOptions copyPasteOptions_0)
	{
		ParameterFilterElement parameterFilterElement = null;
		if (bool_0)
		{
			parameterFilterElement = new FilteredElementCollector(document_1).OfClass(typeof(ParameterFilterElement)).Cast<ParameterFilterElement>().FirstOrDefault((ParameterFilterElement f) => string.Equals(f.Name, string_0, StringComparison.OrdinalIgnoreCase));
		}
		List<n0EJMOTbg9fwtONCdrmF> list = null;
		if (parameterFilterElement != null)
		{
			list = new List<n0EJMOTbg9fwtONCdrmF>();
			foreach (View item in (from View v in new FilteredElementCollector(document_1).OfClass(typeof(View))
				where v.AreGraphicsOverridesAllowed()
				select v).ToList())
			{
				try
				{
					if (item.IsFilterApplied(parameterFilterElement.Id))
					{
						OverrideGraphicSettings filterOverrides = item.GetFilterOverrides(parameterFilterElement.Id);
						bool filterVisibility = item.GetFilterVisibility(parameterFilterElement.Id);
						bool isEnabled = true;
						try
						{
							isEnabled = item.GetIsFilterEnabled(parameterFilterElement.Id);
						}
						catch
						{
						}
						list.Add(new n0EJMOTbg9fwtONCdrmF
						{
							View = item,
							Overrides = filterOverrides,
							IsVisible = filterVisibility,
							IsEnabled = isEnabled
						});
					}
				}
				catch
				{
				}
			}
			try
			{
				parameterFilterElement.Name = string_0 + "_old_" + Guid.NewGuid().ToString("N").Substring(0, 6);
			}
			catch
			{
			}
		}
		ICollection<ElementId> collection = ElementTransformUtils.CopyElements(document_0, new List<ElementId> { w556mtZir1sO43ZeFj7d_0.SourceViewId }, document_1, null, copyPasteOptions_0);
		if (collection == null || collection.Count == 0)
		{
			return false;
		}
		ParameterFilterElement parameterFilterElement2 = collection.Select((ElementId id) => document_1.GetElement(id)).OfType<ParameterFilterElement>().FirstOrDefault();
		if (parameterFilterElement2 != null)
		{
			try
			{
				parameterFilterElement2.Name = string_0;
			}
			catch
			{
				try
				{
					parameterFilterElement2.Name = string_0 + "_Copy";
				}
				catch
				{
				}
			}
			if (parameterFilterElement != null)
			{
				if (list != null)
				{
					foreach (n0EJMOTbg9fwtONCdrmF item2 in list)
					{
						try
						{
							item2.View.AddFilter(parameterFilterElement2.Id);
							if (item2.Overrides != null)
							{
								item2.View.SetFilterOverrides(parameterFilterElement2.Id, item2.Overrides);
							}
							item2.View.SetFilterVisibility(parameterFilterElement2.Id, item2.IsVisible);
							try
							{
								item2.View.SetIsFilterEnabled(parameterFilterElement2.Id, item2.IsEnabled);
							}
							catch
							{
							}
						}
						catch
						{
						}
					}
				}
				try
				{
					document_1.Delete(parameterFilterElement.Id);
				}
				catch
				{
				}
				w556mtZir1sO43ZeFj7d_0.Status = "Da ghi de";
			}
			else
			{
				w556mtZir1sO43ZeFj7d_0.Status = "Da copy";
			}
			return true;
		}
		return false;
	}

	private bool QP5cyM6JZx(Document document_0, Document document_1, CopyViewFromLinkViewModel.W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d_0, string string_0, bool bool_0, CopyPasteOptions copyPasteOptions_0)
	{
		ViewSchedule u7ZTvnYeBuO = null;
		if (bool_0)
		{
			u7ZTvnYeBuO = new FilteredElementCollector(document_1).OfClass(typeof(ViewSchedule)).Cast<ViewSchedule>().FirstOrDefault((ViewSchedule s) => !s.IsTemplate && !s.IsTitleblockRevisionSchedule && string.Equals(s.Name, string_0, StringComparison.OrdinalIgnoreCase));
		}
		List<r6S1YTTboHDmRFydRn8B> list = null;
		if (u7ZTvnYeBuO != null)
		{
			list = (from ScheduleSheetInstance ssi in new FilteredElementCollector(document_1).OfClass(typeof(ScheduleSheetInstance))
				where ssi.ScheduleId == u7ZTvnYeBuO.Id
				select new r6S1YTTboHDmRFydRn8B
				{
					SheetId = ssi.OwnerViewId,
					Point = ssi.Point
				}).ToList();
			try
			{
				u7ZTvnYeBuO.Name = string_0 + "_old_" + Guid.NewGuid().ToString("N").Substring(0, 6);
			}
			catch
			{
			}
		}
		ICollection<ElementId> collection = ElementTransformUtils.CopyElements(document_0, new List<ElementId> { w556mtZir1sO43ZeFj7d_0.SourceViewId }, document_1, null, copyPasteOptions_0);
		if (collection == null || collection.Count == 0)
		{
			return false;
		}
		ViewSchedule viewSchedule = collection.Select((ElementId id) => document_1.GetElement(id)).OfType<ViewSchedule>().FirstOrDefault();
		if (viewSchedule != null)
		{
			try
			{
				viewSchedule.Name = string_0;
			}
			catch
			{
				try
				{
					viewSchedule.Name = string_0 + "_Copy";
				}
				catch
				{
				}
			}
			if (u7ZTvnYeBuO == null)
			{
				w556mtZir1sO43ZeFj7d_0.Status = "Da copy";
			}
			else
			{
				try
				{
					document_1.Delete(u7ZTvnYeBuO.Id);
				}
				catch
				{
				}
				if (list != null)
				{
					foreach (r6S1YTTboHDmRFydRn8B item in list)
					{
						try
						{
							ScheduleSheetInstance.Create(document_1, item.SheetId, viewSchedule.Id, item.Point);
						}
						catch
						{
						}
					}
				}
				w556mtZir1sO43ZeFj7d_0.Status = "Da ghi de";
			}
			return true;
		}
		return false;
	}

	private bool svLcSrrj8U(Document document_0, Document document_1, CopyViewFromLinkViewModel.W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d_0, string string_0, bool bool_0, CopyPasteOptions copyPasteOptions_0)
	{
		View EhDTviEkDbW = null;
		if (bool_0)
		{
			EhDTviEkDbW = new FilteredElementCollector(document_1).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View v) => v.ViewType == ViewType.Legend && !v.IsTemplate && string.Equals(v.Name, string_0, StringComparison.OrdinalIgnoreCase));
		}
		List<qnb6aITbFT0aXXZMG1EJ> list = null;
		if (EhDTviEkDbW != null)
		{
			list = (from Viewport vp in new FilteredElementCollector(document_1).OfClass(typeof(Viewport))
				where vp.ViewId == EhDTviEkDbW.Id
				select new qnb6aITbFT0aXXZMG1EJ
				{
					SheetId = vp.SheetId,
					Center = vp.GetBoxCenter()
				}).ToList();
			try
			{
				EhDTviEkDbW.Name = string_0 + "_old_" + Guid.NewGuid().ToString("N").Substring(0, 6);
			}
			catch
			{
			}
		}
		List<ElementId> collection = new FilteredElementCollector(document_0, w556mtZir1sO43ZeFj7d_0.SourceViewId).ToElementIds().ToList();
		List<ElementId> list2 = new List<ElementId> { w556mtZir1sO43ZeFj7d_0.SourceViewId };
		list2.AddRange(collection);
		list2 = list2.Distinct().ToList();
		ICollection<ElementId> collection2 = ElementTransformUtils.CopyElements(document_0, list2, document_1, null, copyPasteOptions_0);
		if (collection2 == null || collection2.Count == 0)
		{
			return false;
		}
		View view = collection2.Select((ElementId id) => document_1.GetElement(id)).OfType<View>().FirstOrDefault((View v) => v.ViewType == ViewType.Legend && !v.IsTemplate);
		if (view != null)
		{
			try
			{
				view.Name = string_0;
			}
			catch
			{
				try
				{
					view.Name = string_0 + "_Copy";
				}
				catch
				{
				}
			}
			if (EhDTviEkDbW == null)
			{
				w556mtZir1sO43ZeFj7d_0.Status = "Da copy";
			}
			else
			{
				try
				{
					document_1.Delete(EhDTviEkDbW.Id);
				}
				catch
				{
				}
				if (list != null)
				{
					foreach (qnb6aITbFT0aXXZMG1EJ item in list)
					{
						try
						{
							Viewport.Create(document_1, item.SheetId, view.Id, item.Center);
						}
						catch
						{
						}
					}
				}
				w556mtZir1sO43ZeFj7d_0.Status = "Da ghi de";
			}
			return true;
		}
		return false;
	}

	private bool rk3cWGng6T(Document document_0, Document document_1, CopyViewFromLinkViewModel.W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d_0, string string_0, bool bool_0, CopyPasteOptions copyPasteOptions_0)
	{
		View mUcTvmMPqQM = null;
		if (bool_0)
		{
			mUcTvmMPqQM = new FilteredElementCollector(document_1).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View v) => v.ViewType == ViewType.DraftingView && !v.IsTemplate && string.Equals(v.Name, string_0, StringComparison.OrdinalIgnoreCase));
		}
		List<qnb6aITbFT0aXXZMG1EJ> list = null;
		if (mUcTvmMPqQM != null)
		{
			list = (from Viewport vp in new FilteredElementCollector(document_1).OfClass(typeof(Viewport))
				where vp.ViewId == mUcTvmMPqQM.Id
				select new qnb6aITbFT0aXXZMG1EJ
				{
					SheetId = vp.SheetId,
					Center = vp.GetBoxCenter()
				}).ToList();
			try
			{
				mUcTvmMPqQM.Name = string_0 + "_old_" + Guid.NewGuid().ToString("N").Substring(0, 6);
			}
			catch
			{
			}
		}
		List<ElementId> collection = new FilteredElementCollector(document_0, w556mtZir1sO43ZeFj7d_0.SourceViewId).ToElementIds().ToList();
		List<ElementId> list2 = new List<ElementId> { w556mtZir1sO43ZeFj7d_0.SourceViewId };
		list2.AddRange(collection);
		list2 = list2.Distinct().ToList();
		ICollection<ElementId> collection2 = ElementTransformUtils.CopyElements(document_0, list2, document_1, null, copyPasteOptions_0);
		if (collection2 == null || collection2.Count == 0)
		{
			return false;
		}
		View view = collection2.Select((ElementId id) => document_1.GetElement(id)).OfType<View>().FirstOrDefault((View v) => v.ViewType == ViewType.DraftingView && !v.IsTemplate);
		if (view == null)
		{
			return false;
		}
		try
		{
			view.Name = string_0;
		}
		catch
		{
			try
			{
				view.Name = string_0 + "_Copy";
			}
			catch
			{
			}
		}
		if (mUcTvmMPqQM == null)
		{
			w556mtZir1sO43ZeFj7d_0.Status = "Da copy";
		}
		else
		{
			try
			{
				document_1.Delete(mUcTvmMPqQM.Id);
			}
			catch
			{
			}
			if (list != null)
			{
				foreach (qnb6aITbFT0aXXZMG1EJ item in list)
				{
					try
					{
						Viewport.Create(document_1, item.SheetId, view.Id, item.Center);
					}
					catch
					{
					}
				}
			}
			w556mtZir1sO43ZeFj7d_0.Status = "Da ghi de";
		}
		return true;
	}

	private void VOKc8FvFDt(Document document_0, ICollection<ElementId> icollection_0, CopyViewFromLinkViewModel.W556mtZir1sO43ZeFj7d w556mtZir1sO43ZeFj7d_0)
	{
		if (string.IsNullOrWhiteSpace(w556mtZir1sO43ZeFj7d_0.NewName) || w556mtZir1sO43ZeFj7d_0.NewName == w556mtZir1sO43ZeFj7d_0.OriginalName)
		{
			return;
		}
		foreach (ElementId item in icollection_0)
		{
			Element element = document_0.GetElement(item);
			if (element == null || ((!(element is View) || element is ViewSheet) && !(element is ParameterFilterElement)))
			{
				continue;
			}
			try
			{
				element.Name = w556mtZir1sO43ZeFj7d_0.NewName;
				break;
			}
			catch
			{
				try
				{
					element.Name = w556mtZir1sO43ZeFj7d_0.NewName + "_Copy";
				}
				catch
				{
				}
			}
		}
	}

	public string GetName()
	{
		return "CopyViewHandler";
	}

	internal static bool AMRkZ3hWSCichSuHVgFU()
	{
		return GweYhChWycAeSSmugZA4 == null;
	}
}

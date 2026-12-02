using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Management.SubcategoryPainter.Handlers;

namespace HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

using Family = Autodesk.Revit.DB.Family;

public sealed class SubcategoryPainterHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private SubcategoryPainterMode UjxLhe5mu6D;

	[CompilerGenerated]
	private Action<SubcategoryPaintItem> VGgLhlTFyAn;

	[CompilerGenerated]
	private Action<string> NYFLhMTSlfR;

	[CompilerGenerated]
	private Action<int> y48Lh9EHcIQ;

	[CompilerGenerated]
	private IList<SubcategoryPaintItem> srQLhxrPDPv;

	[CompilerGenerated]
	private Action<SubcategoryApplyResult> KpLLhmR7cIC;

	private static object rRuj0TwWUd5M7pwJmdJL;

	public SubcategoryPainterMode Mode
	{
		[CompilerGenerated]
		get
		{
			return UjxLhe5mu6D;
		}
		[CompilerGenerated]
		set
		{
			UjxLhe5mu6D = value;
		}
	}

	public Action<SubcategoryPaintItem> ItemPicked
	{
		[CompilerGenerated]
		get
		{
			return VGgLhlTFyAn;
		}
		[CompilerGenerated]
		set
		{
			VGgLhlTFyAn = value;
		}
	}

	public Action<string> PickFailed
	{
		[CompilerGenerated]
		get
		{
			return NYFLhMTSlfR;
		}
		[CompilerGenerated]
		set
		{
			NYFLhMTSlfR = value;
		}
	}

	public Action<int> PickFinished
	{
		[CompilerGenerated]
		get
		{
			return y48Lh9EHcIQ;
		}
		[CompilerGenerated]
		set
		{
			y48Lh9EHcIQ = value;
		}
	}

	public IList<SubcategoryPaintItem> ItemsToApply
	{
		[CompilerGenerated]
		get
		{
			return srQLhxrPDPv;
		}
		[CompilerGenerated]
		set
		{
			srQLhxrPDPv = value;
		}
	}

	public Action<SubcategoryApplyResult> ApplyCompleted
	{
		[CompilerGenerated]
		get
		{
			return KpLLhmR7cIC;
		}
		[CompilerGenerated]
		set
		{
			KpLLhmR7cIC = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument != null && uIDocument.Document != null)
		{
			if (Mode != SubcategoryPainterMode.Apply)
			{
				R8iLhsgPdtj(uIDocument);
			}
			else
			{
				ExecuteApply(uIDocument.Document);
			}
		}
		else if (Mode != SubcategoryPainterMode.Apply)
		{
			YBPLhLDIG6N(PickFailed, "Không có project Revit đang mở.");
		}
		else
		{
			SubcategoryApplyResult subcategoryApplyResult2 = new SubcategoryApplyResult();
			subcategoryApplyResult2.Messages.Add("Không có project Revit đang mở.");
			YBPLhLDIG6N(ApplyCompleted, subcategoryApplyResult2);
		}
	}

	public string GetName()
	{
		return "HT-Structural - Gán Subcategory cho khối family";
	}

	private void R8iLhsgPdtj(UIDocument uidocument_0)
	{
		Document document = uidocument_0.Document;
		int obj = 0;
		try
		{
			obj = QJdLhHbWHSa(uidocument_0, document);
		}
		catch (Exception ex)
		{
			SubcategoryPainterLogger.Error("Loi khong bat duoc trong vong pick", ex);
			YBPLhLDIG6N(PickFailed, "Lỗi khi chọn khối: " + ex.Message);
		}
		finally
		{
			if (PickFinished != null)
			{
				PickFinished(obj);
			}
		}
	}

	private int QJdLhHbWHSa(UIDocument uidocument_0, Document document_0)
	{
		int num = 0;
		using (FamilyDocumentSession pBJbGFLhIpT9wBEJLZAR_ = new FamilyDocumentSession())
		{
			NestedFormPicker nestedFormPicker = new NestedFormPicker(document_0, pBJbGFLhIpT9wBEJLZAR_);
			while (true)
			{
				Reference reference_;
				try
				{
					reference_ = uidocument_0.Selection.PickObject(ObjectType.Face, "Chọn mặt của khối cần gán subcategory (ESC để kết thúc)");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
				catch (Exception ex2)
				{
					SubcategoryPainterLogger.Error("Loi khi pick", ex2);
					YBPLhLDIG6N(PickFailed, "Lỗi khi chọn: " + ex2.Message);
					break;
				}
				FormPickResult formPickResult;
				try
				{
					formPickResult = nestedFormPicker.p0MLh7ujcRN(reference_);
				}
				catch (Exception ex3)
				{
					SubcategoryPainterLogger.Error("Loi khi truy nguoc khoi", ex3);
					YBPLhLDIG6N(PickFailed, "Lỗi khi truy ngược khối: " + ex3.Message);
					continue;
				}
				if (!formPickResult.Success)
				{
					YBPLhLDIG6N(PickFailed, formPickResult.ErrorMessage);
					continue;
				}
				SubcategoryPaintItem zORTitLwhcZ2N9fvHHv7 = M77LhUVWpIH(document_0, reference_, formPickResult, nestedFormPicker.LastPickedSolid);
				if (zORTitLwhcZ2N9fvHHv7 == null)
				{
					YBPLhLDIG6N(PickFailed, "Không dựng được dữ liệu cho khối vừa chọn.");
					continue;
				}
				num++;
				if (ItemPicked != null)
				{
					ItemPicked(zORTitLwhcZ2N9fvHHv7);
				}
			}
		}
		return num;
	}

	private static SubcategoryPaintItem M77LhUVWpIH(Document document_0, Reference reference_0, FormPickResult n0vi0eLwcyRmK7ObOWF8_0, GeometryObject geometryObject_0)
	{
		if (!(document_0.GetElement(reference_0.ElementId) is FamilyInstance familyInstance))
		{
			return null;
		}
		Family family = ((familyInstance.Symbol == null) ? null : familyInstance.Symbol.Family);
		if (family == null)
		{
			return null;
		}
		SubcategoryPaintItem zORTitLwhcZ2N9fvHHv7 = new SubcategoryPaintItem
		{
			HostInstanceId = familyInstance.Id,
			TopFamilyUniqueId = family.UniqueId,
			TopFamilyName = family.Name,
			FormId = n0vi0eLwcyRmK7ObOWF8_0.FormId,
			FormName = n0vi0eLwcyRmK7ObOWF8_0.FormName,
			CurrentSubcategory = n0vi0eLwcyRmK7ObOWF8_0.CurrentSubcategory,
			CategoryName = n0vi0eLwcyRmK7ObOWF8_0.CategoryName,
			Mesh = SolidMeshTriangulator.pDaLh2Qry1P(geometryObject_0)
		};
		zORTitLwhcZ2N9fvHHv7.NestedPath.AddRange(n0vi0eLwcyRmK7ObOWF8_0.NestedPath);
		zORTitLwhcZ2N9fvHHv7.FamilyChain.AddRange(n0vi0eLwcyRmK7ObOWF8_0.FamilyChain);
		zORTitLwhcZ2N9fvHHv7.AvailableSubcategories.AddRange(n0vi0eLwcyRmK7ObOWF8_0.AvailableSubcategories);
		if (n0vi0eLwcyRmK7ObOWF8_0.AmbiguousCandidates.Count <= 0)
		{
			if (zORTitLwhcZ2N9fvHHv7.IsNested)
			{
				zORTitLwhcZ2N9fvHHv7.Note = "Nằm trong family lồng - thay đổi sẽ ảnh hưởng mọi nơi dùng family này.";
			}
		}
		else
		{
			zORTitLwhcZ2N9fvHHv7.Note = "Có " + n0vi0eLwcyRmK7ObOWF8_0.AmbiguousCandidates.Count + " khối khác cũng sát điểm click - kiểm tra lại preview trước khi áp dụng.";
		}
		return zORTitLwhcZ2N9fvHHv7;
	}

	private void ExecuteApply(Document doc)
	{
		SubcategoryApplyResult subcategoryApplyResult2;
		try
		{
			subcategoryApplyResult2 = SubcategoryApplier.Apply(doc, ItemsToApply);
		}
		catch (Exception ex)
		{
			SubcategoryPainterLogger.Error("Loi khong bat duoc khi apply", ex);
			subcategoryApplyResult2 = new SubcategoryApplyResult();
			subcategoryApplyResult2.FailCount = ((ItemsToApply != null) ? ItemsToApply.Count : 0);
			subcategoryApplyResult2.Messages.Add(ex.Message);
		}
		YBPLhLDIG6N(ApplyCompleted, subcategoryApplyResult2);
	}

	private static void YBPLhLDIG6N<T>(Action<T> action_4, T gparam_0)
	{
		action_4?.Invoke(gparam_0);
	}

	internal static bool gVpxhtwWLGta11yPpAUy()
	{
		return rRuj0TwWUd5M7pwJmdJL == null;
	}
}

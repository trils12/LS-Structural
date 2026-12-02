using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Management.TagDesigner;

using Family = Autodesk.Revit.DB.Family;

public class TagDesignerHandler : IExternalEventHandler
{
	[CompilerGenerated]
	private TagLayoutModel D3rLv2IqfHq;

	[CompilerGenerated]
	private Action<bool, string> K7dLvfdG8cC;

	[CompilerGenerated]
	private bool Y6pLvIl92oI;

	private static object mCx1sXwSRNddtxEADEea;

	public TagLayoutModel LayoutModel
	{
		[CompilerGenerated]
		get
		{
			return D3rLv2IqfHq;
		}
		[CompilerGenerated]
		set
		{
			D3rLv2IqfHq = value;
		}
	}

	public Action<bool, string> OnCompleted
	{
		[CompilerGenerated]
		get
		{
			return K7dLvfdG8cC;
		}
		[CompilerGenerated]
		set
		{
			K7dLvfdG8cC = value;
		}
	}

	public bool OpenFamilyEditorAfterCreate
	{
		[CompilerGenerated]
		get
		{
			return Y6pLvIl92oI;
		}
		[CompilerGenerated]
		set
		{
			Y6pLvIl92oI = value;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = uiapplication_0?.ActiveUIDocument;
		if (uIDocument == null || uIDocument.Document == null)
		{
			return;
		}
		Document iKpPD2V3vc3 = uIDocument.Document;
		if (LayoutModel != null)
		{
			try
			{
				Family family = TagFamilyBuilder.x1eLbGDFTek(iKpPD2V3vc3, LayoutModel, out var string_, out var string_2, out var string_3);
				if (family == null)
				{
					OnCompleted?.Invoke(arg1: false, "Khong tim thay Family '" + string_ + "' sau khi nap vao du an.");
				}
				else if (!OpenFamilyEditorAfterCreate)
				{
					List<FamilySymbol> list = (from id in family.GetFamilySymbolIds()
						select iKpPD2V3vc3.GetElement(id) as FamilySymbol into s
						where s != null
						select s).ToList();
					FamilySymbol familySymbol = null;
					if (!string.IsNullOrWhiteSpace(LayoutModel.SelectedTypeName))
					{
						familySymbol = list.FirstOrDefault((FamilySymbol s) => s.Name.Equals(LayoutModel.SelectedTypeName, StringComparison.OrdinalIgnoreCase));
					}
					if (familySymbol == null)
					{
						familySymbol = list.FirstOrDefault();
					}
					SelectionPromptBanner.Show("GÁN TAG CẤU KIỆN", "Click chọn cấu kiện trên bản vẽ để gán Tag...", "Nhấn ESC để kết thúc");
					try
					{
						while (true)
						{
							Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, "Chon cau kien de gan Tag");
							if (reference == null)
							{
								break;
							}
							Element element = iKpPD2V3vc3.GetElement(reference);
							if (element != null)
							{
								using Transaction transaction = new Transaction(iKpPD2V3vc3, "Place Custom Tag");
								transaction.Start();
								XYZ xYZ = reference.GlobalPoint;
								if (xYZ == null)
								{
									xYZ = ((element.Location is LocationPoint locationPoint) ? locationPoint.Point : XYZ.Zero);
								}
								IndependentTag independentTag = IndependentTag.Create(iKpPD2V3vc3, uIDocument.ActiveView.Id, new Reference(element), addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ);
								if (familySymbol != null)
								{
									if (!familySymbol.IsActive)
									{
										familySymbol.Activate();
									}
									independentTag.ChangeTypeId(familySymbol.Id);
								}
								transaction.Commit();
							}
						}
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
					string text = ((familySymbol == null) ? string.Empty : $" (Type: {familySymbol.Name} / tổng {list.Count} Type)");
					string text2 = "Hoan tat sinh va gan Tag Family: " + string_ + text;
					if (!string.IsNullOrWhiteSpace(string_2))
					{
						text2 = text2 + " | " + string_2;
					}
					OnCompleted?.Invoke(arg1: true, text2);
				}
				else if (!string.IsNullOrWhiteSpace(string_3) && File.Exists(string_3))
				{
					uiapplication_0.OpenAndActivateDocument(string_3);
					OnCompleted?.Invoke(arg1: true, "Đã mở '" + string_ + ".rfa' trong Family Editor. Chọn Label → Properties → dòng 'Label' → Edit... để đổi tham số, rồi Load into Project. Lần sinh sau tool sẽ giữ nguyên Label này.");
				}
				else
				{
					OnCompleted?.Invoke(arg1: false, "Khong tim thay file .rfa vua sinh de mo Family Editor.");
				}
				return;
			}
			catch (Exception ex2)
			{
				SelectionPromptBanner.kgo9bEPQU1();
				string text3 = ((ex2.InnerException != null) ? ex2.InnerException.Message : ex2.Message);
				OnCompleted?.Invoke(arg1: false, "Loi sinh Tag: " + text3);
				return;
			}
		}
		OnCompleted?.Invoke(arg1: false, "LayoutModel chua duoc khoi tao.");
	}

	public string GetName()
	{
		return "TagPlacementHandler";
	}

	internal static bool u4aJAYwSJfLYiyHgjjAB()
	{
		return mCx1sXwSRNddtxEADEea == null;
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

using Parameter = Autodesk.Revit.DB.Parameter;

[Transaction(TransactionMode.Manual)]
public class McdMongBangCommand : IExternalCommand
{
	private class AZsNlFRyM4woXD4PAFT4
	{
		[CompilerGenerated]
		private FamilyInstance D25Ry9NBlfL;

		[CompilerGenerated]
		private double gKRRyxbctZO;

		[CompilerGenerated]
		private double HuDRymJQfoy;

		[CompilerGenerated]
		private double bykRyjpUm46;

		[CompilerGenerated]
		private double pJJRyNMfvFB;

		[CompilerGenerated]
		private double lNGRycqNGvI;

		internal static object K37vqq2ZvPfUo6uZfIf0;

		public FamilyInstance Foundation
		{
			[CompilerGenerated]
			get
			{
				return D25Ry9NBlfL;
			}
			[CompilerGenerated]
			set
			{
				D25Ry9NBlfL = value;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return gKRRyxbctZO;
			}
			[CompilerGenerated]
			set
			{
				gKRRyxbctZO = value;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return HuDRymJQfoy;
			}
			[CompilerGenerated]
			set
			{
				HuDRymJQfoy = value;
			}
		}

		public double CenterV
		{
			[CompilerGenerated]
			get
			{
				return bykRyjpUm46;
			}
			[CompilerGenerated]
			set
			{
				bykRyjpUm46 = value;
			}
		}

		public double W
		{
			[CompilerGenerated]
			get
			{
				return pJJRyNMfvFB;
			}
			[CompilerGenerated]
			set
			{
				pJJRyNMfvFB = value;
			}
		}

		public double Score
		{
			[CompilerGenerated]
			get
			{
				return lNGRycqNGvI;
			}
			[CompilerGenerated]
			set
			{
				lNGRycqNGvI = value;
			}
		}

		internal static bool AZFQcs2ZB4WFLdmsjZF3()
		{
			return K37vqq2ZvPfUo6uZfIf0 == null;
		}
	}

	private static object OOIFdNQsO6ABcE3onfJB;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			_ = document.ActiveView;
			try
			{
				List<FamilyInstance> list = new List<FamilyInstance>();
				List<Element> list2 = new List<Element>();
				ICollection<ElementId> elementIds = activeUIDocument.Selection.GetElementIds();
				if (elementIds != null && elementIds.Count > 0)
				{
					foreach (ElementId item3 in elementIds)
					{
						Element element = document.GetElement(item3);
						if (element == null || element.Category == null)
						{
							continue;
						}
						switch (element.Category.Id.bqynAg4Pog4())
						{
						case -2001320:
						case -2001300:
							if (element is FamilyInstance item)
							{
								list.Add(item);
							}
							break;
						case -2001330:
						case -2000100:
						case -2000011:
							list2.Add(element);
							break;
						}
					}
				}
				if (list.Count == 0)
				{
					try
					{
						SelectionPromptBanner.Show("BƯỚC 1: CHỌN MÓNG BĂNG", "Quét chọn các móng băng/dầm móng cần triển khai...", "Nhấn Finish hoặc Esc khi hoàn tất");
						IList<Reference> list3 = activeUIDocument.Selection.PickObjects(ObjectType.Element, new StripFootingSelectionFilter(), "Quét chọn các móng băng/dầm móng để triển khai");
						if (list3 != null && list3.Count > 0)
						{
							foreach (Reference item4 in list3)
							{
								if (document.GetElement(item4) is FamilyInstance item2)
								{
									list.Add(item2);
								}
							}
						}
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
				}
				if (list.Count == 0)
				{
					return Result.Cancelled;
				}
				if (list2.Count == 0)
				{
					try
					{
						SelectionPromptBanner.Show("BƯỚC 2: CHỌN GỐI ĐỠ", "Quét chọn các cột/gối đỡ trên móng vừa chọn...", "Nhấn Finish để xác nhận, hoặc Esc để bỏ qua");
						IList<Reference> list4 = activeUIDocument.Selection.PickObjects(ObjectType.Element, new McdSupportSelectionFilter(), "Quét chọn các cột/gối đỡ (Nhấn Finish hoặc Esc để bỏ qua)");
						if (list4 != null && list4.Count > 0)
						{
							foreach (Reference item5 in list4)
							{
								Element element2 = document.GetElement(item5);
								if (element2 != null)
								{
									list2.Add(element2);
								}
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
				}
				McdMongBangWindow mcdMongBangWindow2 = new McdMongBangWindow(new McdMongBangViewModel(activeUIDocument, list, list2));
				new WindowInteropHelper(mcdMongBangWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
				mcdMongBangWindow2.Show();
				return Result.Succeeded;
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return Result.Cancelled;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
		}
		catch (Exception ex3)
		{
			string_0 = ex3.Message;
			return Result.Failed;
		}
	}

	private static double dIei2cnun3U(object object_1)
	{
		FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
		Parameter parameter = ((Element)symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
		if (parameter == null || !parameter.HasValue)
		{
			string[] array = new string[6] { "b", "Width", "B", "Chieu rong", "Chiều rộng", "cx" };
			int num = 0;
			Parameter parameter2;
			while (true)
			{
				if (num < array.Length)
				{
					string name = array[num];
					parameter2 = symbol.LookupParameter(name);
					if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double)
					{
						break;
					}
					Parameter parameter3 = ((Element)object_1).LookupParameter(name);
					if (parameter3 == null || !parameter3.HasValue || parameter3.StorageType != StorageType.Double)
					{
						num++;
						continue;
					}
					return parameter3.AsDouble();
				}
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double val = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
						double val2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
						return Math.Min(val, val2);
					}
				}
				catch
				{
				}
				return 0.9842519685039369;
			}
			return parameter2.AsDouble();
		}
		return parameter.AsDouble();
	}

	internal static bool nyNqJGQsqpuOPRWojSJU()
	{
		return OOIFdNQsO6ABcE3onfJB == null;
	}
}

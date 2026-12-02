using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class LevelDimensionService
{
	private readonly UIDocument WwB3V3qPw4;

	private readonly Document MyE3nvmRxW;

	private readonly object xag3sSlLl3;

	internal static object JPdYvBh8bfG3HY7JjIcw;

	public LevelDimensionService(UIDocument uidocument_1)
	{
		WwB3V3qPw4 = uidocument_1;
		MyE3nvmRxW = uidocument_1.Document;
		xag3sSlLl3 = MyE3nvmRxW.ActiveView;
	}

	public void Q2lTt2FA3w()
	{
		try
		{
			DimensionGridsSettingViewModel dimensionGridsSettingViewModel2 = new DimensionGridsSettingViewModel(MyE3nvmRxW);
			if (!dimensionGridsSettingViewModel2.WPxHCIbdJIL() || !dimensionGridsSettingViewModel2.Hc3HCy8Wc4v())
			{
				return;
			}
			if (dimensionGridsSettingViewModel2.DimensionType1 != null && dimensionGridsSettingViewModel2.DimensionType2 != null)
			{
				while (true)
				{
					using Transaction transaction = new Transaction(MyE3nvmRxW, "Dimension");
					transaction.Start();
					bWHTzbKqpR(dimensionGridsSettingViewModel2);
					transaction.Commit();
				}
			}
			TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_NoDimTypeFound);
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message));
		}
	}

	private void bWHTzbKqpR(DimensionGridsSettingViewModel dimensionGridsSettingViewModel_0)
	{
		if (dimensionGridsSettingViewModel_0 == null)
		{
			return;
		}
		SimplePlane simplePlane2 = ((View)xag3sSlLl3).yLJndcTeV0Z();
		if (simplePlane2 != null)
		{
			Reference reference;
			try
			{
				reference = WwB3V3qPw4.Selection.PickObject(ObjectType.Element, new LevelSelectionFilter(), "Chọn level để dim");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				throw;
			}
			if (reference == null)
			{
				return;
			}
			XYZ xYZ = reference.GlobalPoint.eHpndf32whA(simplePlane2);
			if (xYZ == null || !(MyE3nvmRxW.GetElement(reference) is Level level))
			{
				return;
			}
			List<Level> list = (from Level x in new FilteredElementCollector(MyE3nvmRxW, ((Element)xag3sSlLl3).Id).OfClass(typeof(Level))
				orderby x.Elevation
				select x).ToList();
			if (list.Count < 2)
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_Need2LevelsMin);
				return;
			}
			Curve curve = (from x in level.GetCurvesInView(DatumExtentType.ViewSpecific, (View)xag3sSlLl3)
				orderby x.ApproximateLength descending
				select x).FirstOrDefault();
			if (curve == null)
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_NoLevelLineInView);
				return;
			}
			XYZ xYZ2 = curve.SP().eHpndf32whA(simplePlane2);
			XYZ xYZ3 = curve.EP().eHpndf32whA(simplePlane2);
			if (xYZ2 == null || xYZ3 == null)
			{
				return;
			}
			XYZ xYZ4 = (xYZ2 - xYZ).Normalize();
			if (!((xYZ2 - xYZ).GetLength() <= (xYZ3 - xYZ).GetLength()))
			{
				xYZ4 = (xYZ3 - xYZ).Normalize();
			}
			Line line = xYZ.JgmndNl868s(xYZ4.CrossProduct(((View)xag3sSlLl3).ViewDirection));
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (Level item in list)
			{
				referenceArray.Append(new Reference(item));
			}
			MyE3nvmRxW.Create.NewDimension((View)xag3sSlLl3, line, referenceArray, dimensionGridsSettingViewModel_0.DimensionType2);
			if (list.Count > 2)
			{
				ReferenceArray referenceArray2 = new ReferenceArray();
				Level level2 = list.FirstOrDefault();
				Level level3 = list.LastOrDefault();
				if (level2 != null)
				{
					referenceArray2.Append(new Reference(level2));
				}
				if (level3 != null)
				{
					referenceArray2.Append(new Reference(level3));
				}
				Line line2 = line.CreateTransformed(Transform.CreateTranslation(xYZ4 * dimensionGridsSettingViewModel_0.Distance * ((View)xag3sSlLl3).Scale)) as Line;
				if (line2 != null)
				{
					MyE3nvmRxW.Create.NewDimension((View)xag3sSlLl3, line2, referenceArray2, dimensionGridsSettingViewModel_0.DimensionType1);
				}
			}
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_CannotDetermineViewPlane);
		}
	}

	internal static bool vnZApuh8vVxJRLmxyHV4()
	{
		return JPdYvBh8bfG3HY7JjIcw == null;
	}
}

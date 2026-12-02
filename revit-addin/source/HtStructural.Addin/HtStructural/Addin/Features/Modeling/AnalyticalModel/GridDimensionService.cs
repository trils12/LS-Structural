using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class GridDimensionService
{
	private class om2aStTvf42gDTxcQ8FW
	{
		[CompilerGenerated]
		private bool UrYTvIgavbB;

		[CompilerGenerated]
		private bool o0bTvywqRNo;

		[CompilerGenerated]
		private string FZ7TvSdLc0Q;

		[CompilerGenerated]
		private Grid jmNTvWoZ9YQ;

		[CompilerGenerated]
		private Curve KLOTv8xwW2H;

		[CompilerGenerated]
		private XYZ N2LTv5NYxQZ;

		[CompilerGenerated]
		private SimplePlane yCYTvuY44Mu;

		[CompilerGenerated]
		private List<GridReferenceInfo> NbLTv1QQTjf;

		[CompilerGenerated]
		private GridReferenceInfo AWuTv7VKbup;

		internal static object z2Ec16rNNoqDhwe8OJy4;

		public bool Success
		{
			[CompilerGenerated]
			get
			{
				return UrYTvIgavbB;
			}
			[CompilerGenerated]
			set
			{
				UrYTvIgavbB = value;
			}
		}

		public bool IsCancelled
		{
			[CompilerGenerated]
			get
			{
				return o0bTvywqRNo;
			}
			[CompilerGenerated]
			set
			{
				o0bTvywqRNo = value;
			}
		}

		public string ErrorMessage
		{
			[CompilerGenerated]
			get
			{
				return FZ7TvSdLc0Q;
			}
			[CompilerGenerated]
			set
			{
				FZ7TvSdLc0Q = value;
			}
		}

		public Grid SelectedGrid
		{
			[CompilerGenerated]
			get
			{
				return jmNTvWoZ9YQ;
			}
			[CompilerGenerated]
			set
			{
				jmNTvWoZ9YQ = value;
			}
		}

		public Curve SelectedCurve
		{
			[CompilerGenerated]
			get
			{
				return KLOTv8xwW2H;
			}
			[CompilerGenerated]
			set
			{
				KLOTv8xwW2H = value;
			}
		}

		public XYZ PickPoint
		{
			[CompilerGenerated]
			get
			{
				return N2LTv5NYxQZ;
			}
			[CompilerGenerated]
			set
			{
				N2LTv5NYxQZ = value;
			}
		}

		public SimplePlane Plane
		{
			[CompilerGenerated]
			get
			{
				return yCYTvuY44Mu;
			}
			[CompilerGenerated]
			set
			{
				yCYTvuY44Mu = value;
			}
		}

		public List<GridReferenceInfo> GridDimensionModels
		{
			[CompilerGenerated]
			get
			{
				return NbLTv1QQTjf;
			}
			[CompilerGenerated]
			set
			{
				NbLTv1QQTjf = value;
			}
		}

		public GridReferenceInfo SelectedGridDimension
		{
			[CompilerGenerated]
			get
			{
				return AWuTv7VKbup;
			}
			[CompilerGenerated]
			set
			{
				AWuTv7VKbup = value;
			}
		}

		internal static bool afAaWprNcOJ0JsyO0SYd()
		{
			return z2Ec16rNNoqDhwe8OJy4 == null;
		}
	}

	private readonly UIDocument wF5TA0jOV0;

	private readonly Document VUOTFbF6LM;

	private readonly object nnWTYvyuVX;

	private static object pwenyKh8RCEOSigXJYru;

	public GridDimensionService(UIDocument uidocument_1)
	{
		wF5TA0jOV0 = uidocument_1;
		VUOTFbF6LM = uidocument_1.Document;
		nnWTYvyuVX = VUOTFbF6LM.ActiveView;
	}

	public string BwfTg1WVl7()
	{
		try
		{
			DimensionGridsSettingViewModel dimensionGridsSettingViewModel2 = new DimensionGridsSettingViewModel(VUOTFbF6LM);
			if (!dimensionGridsSettingViewModel2.WPxHCIbdJIL())
			{
				return "";
			}
			if (!dimensionGridsSettingViewModel2.Hc3HCy8Wc4v())
			{
				return "";
			}
			if (dimensionGridsSettingViewModel2.DimensionType1 == null || dimensionGridsSettingViewModel2.DimensionType2 == null)
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_NoDimTypeFound);
				return "";
			}
			while (true)
			{
				om2aStTvf42gDTxcQ8FW om2aStTvf42gDTxcQ8FW2 = mX8TaFvyvE(dimensionGridsSettingViewModel2);
				if (om2aStTvf42gDTxcQ8FW2.IsCancelled)
				{
					break;
				}
				if (om2aStTvf42gDTxcQ8FW2.Success)
				{
					using Transaction transaction = new Transaction(VUOTFbF6LM, "Dimension");
					transaction.Start();
					try
					{
						rWmTKe25iZ(dimensionGridsSettingViewModel2, om2aStTvf42gDTxcQ8FW2);
						transaction.Commit();
					}
					catch (Exception ex)
					{
						transaction.RollBack();
						TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_CannotCreateDim, ex.Message));
					}
					finally
					{
						if (om2aStTvf42gDTxcQ8FW2.GridDimensionModels != null && VUOTFbF6LM.IsModifiable)
						{
							try
							{
								using Transaction transaction2 = new Transaction(VUOTFbF6LM, "Reset Grid Types");
								transaction2.Start();
								foreach (GridReferenceInfo gridDimensionModel in om2aStTvf42gDTxcQ8FW2.GridDimensionModels)
								{
									try
									{
										gridDimensionModel.TiEnZ6DwUIL();
									}
									catch
									{
									}
								}
								transaction2.Commit();
							}
							catch
							{
							}
						}
					}
				}
				else if (!string.IsNullOrEmpty(om2aStTvf42gDTxcQ8FW2.ErrorMessage))
				{
					TaskDialog.Show(Strings.Common_Dialog_Warning, om2aStTvf42gDTxcQ8FW2.ErrorMessage);
				}
			}
		}
		catch (Exception ex2)
		{
			if (!(ex2 is Autodesk.Revit.Exceptions.OperationCanceledException))
			{
				return ex2.Message;
			}
		}
		return "";
	}

	private om2aStTvf42gDTxcQ8FW mX8TaFvyvE(DimensionGridsSettingViewModel dimensionGridsSettingViewModel_0)
	{
		om2aStTvf42gDTxcQ8FW om2aStTvf42gDTxcQ8FW2 = new om2aStTvf42gDTxcQ8FW
		{
			Success = false
		};
		SimplePlane simplePlane2 = ((View)nnWTYvyuVX).yLJndcTeV0Z();
		if (simplePlane2 == null)
		{
			om2aStTvf42gDTxcQ8FW2.ErrorMessage = Strings.Common_Msg_CannotDetermineViewPlane;
			return om2aStTvf42gDTxcQ8FW2;
		}
		Reference reference;
		try
		{
			reference = wF5TA0jOV0.Selection.PickObject(ObjectType.Element, new GridSelectionFilter(), "Chọn lưới để dim");
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			om2aStTvf42gDTxcQ8FW2.IsCancelled = true;
			return om2aStTvf42gDTxcQ8FW2;
		}
		if (reference != null)
		{
			if (VUOTFbF6LM.GetElement(reference) is Grid grid)
			{
				SimplePlane simplePlane3 = new SimplePlane(simplePlane2.Normal, simplePlane2.Origin);
				XYZ xYZ = reference.GlobalPoint.eHpndf32whA(simplePlane3);
				if (xYZ != null)
				{
					if (grid.IsCurved)
					{
						om2aStTvf42gDTxcQ8FW2.ErrorMessage = "Không hỗ trợ dim lưới cong.";
						return om2aStTvf42gDTxcQ8FW2;
					}
					Curve curve = (from x in grid.GetCurvesInView(DatumExtentType.ViewSpecific, (View)nnWTYvyuVX)
						orderby x.ApproximateLength descending
						select x).FirstOrDefault();
					if (curve == null)
					{
						om2aStTvf42gDTxcQ8FW2.ErrorMessage = "Không tìm thấy đường lưới trong view.";
						return om2aStTvf42gDTxcQ8FW2;
					}
					GridReferenceInfo selectedGridDimension = new GridReferenceInfo(grid, (View)nnWTYvyuVX, VUOTFbF6LM);
					List<Grid> list = (from Grid x in new FilteredElementCollector(VUOTFbF6LM, ((Element)nnWTYvyuVX).Id).OfClass(typeof(Grid))
						where !x.IsCurved
						select x).ToList();
					if (list.Count < 2)
					{
						om2aStTvf42gDTxcQ8FW2.ErrorMessage = "Cần ít nhất 2 lưới trong view để tạo kích thước.";
						return om2aStTvf42gDTxcQ8FW2;
					}
					List<GridReferenceInfo> gridDimensionModels = list.Select((Grid grid_0) => new GridReferenceInfo(grid_0, (View)nnWTYvyuVX, VUOTFbF6LM)).ToList();
					om2aStTvf42gDTxcQ8FW2.Success = true;
					om2aStTvf42gDTxcQ8FW2.SelectedGrid = grid;
					om2aStTvf42gDTxcQ8FW2.SelectedCurve = curve;
					om2aStTvf42gDTxcQ8FW2.PickPoint = xYZ;
					om2aStTvf42gDTxcQ8FW2.Plane = simplePlane3;
					om2aStTvf42gDTxcQ8FW2.GridDimensionModels = gridDimensionModels;
					om2aStTvf42gDTxcQ8FW2.SelectedGridDimension = selectedGridDimension;
					return om2aStTvf42gDTxcQ8FW2;
				}
				om2aStTvf42gDTxcQ8FW2.ErrorMessage = "Không thể xác định điểm chọn.";
				return om2aStTvf42gDTxcQ8FW2;
			}
			om2aStTvf42gDTxcQ8FW2.ErrorMessage = "Không tìm thấy lưới được chọn.";
			return om2aStTvf42gDTxcQ8FW2;
		}
		return om2aStTvf42gDTxcQ8FW2;
	}

	private void rWmTKe25iZ(DimensionGridsSettingViewModel dimensionGridsSettingViewModel_0, om2aStTvf42gDTxcQ8FW om2aStTvf42gDTxcQ8FW_0)
	{
		if (dimensionGridsSettingViewModel_0 != null && om2aStTvf42gDTxcQ8FW_0 != null && om2aStTvf42gDTxcQ8FW_0.Success)
		{
			Curve selectedCurve = om2aStTvf42gDTxcQ8FW_0.SelectedCurve;
			XYZ pickPoint = om2aStTvf42gDTxcQ8FW_0.PickPoint;
			SimplePlane plane = om2aStTvf42gDTxcQ8FW_0.Plane;
			GridReferenceInfo selectedGridDimension = om2aStTvf42gDTxcQ8FW_0.SelectedGridDimension;
			List<GridReferenceInfo> gridDimensionModels = om2aStTvf42gDTxcQ8FW_0.GridDimensionModels;
			if (!selectedCurve.Direction().qRLndZvBxFg(((View)nnWTYvyuVX).RightDirection) && !selectedCurve.Direction().qRLndZvBxFg(((View)nnWTYvyuVX).UpDirection))
			{
				tmgT4tEPsa(gridDimensionModels, dimensionGridsSettingViewModel_0, selectedGridDimension, selectedCurve, pickPoint, plane);
			}
			else
			{
				cskTEdMUgo(gridDimensionModels, dimensionGridsSettingViewModel_0, selectedGridDimension, selectedCurve, pickPoint, plane);
			}
		}
	}

	private void cskTEdMUgo(IEnumerable<GridReferenceInfo> ienumerable_0, DimensionGridsSettingViewModel dimensionGridsSettingViewModel_0, GridReferenceInfo gridReferenceInfo_0, Curve curve_0, XYZ xyz_0, SimplePlane simplePlane_0)
	{
		A7BTo3Hx2d(ienumerable_0, dimensionGridsSettingViewModel_0, curve_0, xyz_0, simplePlane_0, (GridReferenceInfo gdm) => gdm.Direction == gridReferenceInfo_0.Direction);
	}

	private void tmgT4tEPsa(IEnumerable<GridReferenceInfo> ienumerable_0, DimensionGridsSettingViewModel dimensionGridsSettingViewModel_0, GridReferenceInfo gridReferenceInfo_0, Curve curve_0, XYZ xyz_0, SimplePlane simplePlane_0)
	{
		A7BTo3Hx2d(ienumerable_0, dimensionGridsSettingViewModel_0, curve_0, xyz_0, simplePlane_0, (GridReferenceInfo gdm) => gdm.Direct.qRLndZvBxFg(curve_0.Direction()));
	}

	private void A7BTo3Hx2d(IEnumerable<GridReferenceInfo> ienumerable_0, DimensionGridsSettingViewModel dimensionGridsSettingViewModel_0, Curve curve_0, XYZ xyz_0, SimplePlane simplePlane_0, Func<GridReferenceInfo, bool> func_0)
	{
		try
		{
			XYZ xYZ = curve_0.SP().eHpndf32whA(simplePlane_0);
			XYZ xYZ2 = curve_0.EP().eHpndf32whA(simplePlane_0);
			if (xYZ == null || xYZ2 == null)
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_CannotDetermineGridEndpoint);
				return;
			}
			XYZ xYZ3 = (xYZ - xyz_0).Normalize();
			if (!((xYZ - xyz_0).GetLength() <= (xYZ2 - xyz_0).GetLength()))
			{
				xYZ3 = -xYZ3;
			}
			ReferenceArray referenceArray = new ReferenceArray();
			List<GridReferenceInfo> list = new List<GridReferenceInfo>();
			foreach (GridReferenceInfo item in ienumerable_0.Where(func_0))
			{
				if (item?.Grid != null)
				{
					referenceArray.Append(new Reference(item.Grid));
					list.Add(item);
				}
			}
			if (list.Count >= 2)
			{
				XYZ xYZ4 = curve_0.Direction().CrossProduct(((View)nnWTYvyuVX).ViewDirection);
				if (xYZ4 == null || !(xYZ4.GetLength() >= 1E-06))
				{
					TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_CannotDetermineGridDir);
					return;
				}
				xYZ4 = xYZ4.Normalize();
				Line line = Line.CreateUnbound(xyz_0, xYZ4);
				if (!(line == null))
				{
					try
					{
						VUOTFbF6LM.Create.NewDimension((View)nnWTYvyuVX, line, referenceArray, dimensionGridsSettingViewModel_0.DimensionType2);
					}
					catch (Exception ex)
					{
						TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
						return;
					}
					if (list.Count <= 2)
					{
						return;
					}
					GridReferenceInfo gridReferenceInfo2 = list.FirstOrDefault();
					if (gridReferenceInfo2?.Line == null)
					{
						return;
					}
					XYZ r6sTvqBllgJ = gridReferenceInfo2.Line.Direction.CrossProduct(XYZ.BasisZ);
					if (r6sTvqBllgJ == null || !(r6sTvqBllgJ.GetLength() >= 1E-06))
					{
						return;
					}
					r6sTvqBllgJ = r6sTvqBllgJ.Normalize();
					list = list.OrderBy((GridReferenceInfo x) => (x.Line?.SP()?.DotProduct(r6sTvqBllgJ)).GetValueOrDefault()).ToList();
					ReferenceArray referenceArray2 = new ReferenceArray();
					Grid grid = list.FirstOrDefault()?.Grid;
					Grid grid2 = list.LastOrDefault()?.Grid;
					if (grid != null)
					{
						referenceArray2.Append(new Reference(grid));
					}
					if (grid2 != null && grid != grid2)
					{
						referenceArray2.Append(new Reference(grid2));
					}
					if (referenceArray2.Size < 2)
					{
						return;
					}
					XYZ xYZ5 = xYZ3 * dimensionGridsSettingViewModel_0.Distance * ((View)nnWTYvyuVX).Scale;
					Line line2 = Line.CreateUnbound(xyz_0 + xYZ5, xYZ4);
					if (line2 != null)
					{
						try
						{
							VUOTFbF6LM.Create.NewDimension((View)nnWTYvyuVX, line2, referenceArray2, dimensionGridsSettingViewModel_0.DimensionType1);
							return;
						}
						catch (Exception ex2)
						{
							TaskDialog.Show(Strings.Common_Dialog_Warning, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message));
							return;
						}
					}
				}
				else
				{
					TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_CannotCreateDimLine);
				}
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, $"Chỉ tìm thấy {list.Count} lưới cùng hướng. Cần ít nhất 2 lưới.");
			}
		}
		catch (Exception ex3)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message));
		}
	}

	[CompilerGenerated]
	private GridReferenceInfo Dk1TkDWMbg(Grid grid_0)
	{
		return new GridReferenceInfo(grid_0, (View)nnWTYvyuVX, VUOTFbF6LM);
	}

	internal static bool CEXJyEh8JMS3guA6elIF()
	{
		return pwenyKh8RCEOSigXJYru == null;
	}
}

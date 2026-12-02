using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Annotation.Dimension.DimColumn;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Annotation.Dimension.Offset;

using Parameter = Autodesk.Revit.DB.Parameter;

using Dimension = Autodesk.Revit.DB.Dimension;

public class DimColumnService
{
	private struct NqaLjmTv4bpqW9AIU3yi(Reference reference_1, double double_1, double double_2 = 0.0)
	{
		public Reference B9ITvowSFeT = reference_1;

		public double F94TvkeF7ij = double_1;

		public double Area = double_2;

		internal static object aL4EEmrNXjeGkWjMadEJ;

		internal static bool r6qLRnrN0XbefT4LIrXL()
		{
			return aL4EEmrNXjeGkWjMadEJ == null;
		}
	}

	private class LR16yWTvApBQaAemEhbX
	{
		[CompilerGenerated]
		private List<Wall> cgxTvFDFjxT = new List<Wall>();

		private static object BF4obsrNfbCyagXQAokp;

		public List<Wall> Walls
		{
			[CompilerGenerated]
			get
			{
				return cgxTvFDFjxT;
			}
			[CompilerGenerated]
			set
			{
				cgxTvFDFjxT = value;
			}
		}

		internal static bool R72DxurNIMKCd3uKM24O()
		{
			return BF4obsrNfbCyagXQAokp == null;
		}
	}

	private readonly UIDocument Lpm3qkBBSY;

	private readonly Document lV53gTBxll;

	private readonly object kFg3aaZ65g;

	internal static object USq3GZh8GpZuvkhZpCqH;

	public DimColumnService(UIDocument uidocument_1)
	{
		Lpm3qkBBSY = uidocument_1;
		lV53gTBxll = uidocument_1.Document;
		kFg3aaZ65g = lV53gTBxll.ActiveView;
	}

	private void Log(string msg)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "DimColumnDebug.txt"), $"{DateTime.Now:HH:mm:ss} {msg}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	public string R2r3LYcC2t()
	{
		try
		{
			Log($"=== DimColumn START (View='{((Element)kFg3aaZ65g)?.Name}', ViewType={((View)kFg3aaZ65g)?.ViewType}) ===");
			DimColumnViewModel ojiok9Hik9TkFImjY6y9 = new DimColumnViewModel(lV53gTBxll);
			if (!ojiok9Hik9TkFImjY6y9.fyRHiFdDhbt() || !ojiok9Hik9TkFImjY6y9.KgxHiYimrIE())
			{
				return "";
			}
			if (ojiok9Hik9TkFImjY6y9.SelectedDimensionType == null)
			{
				TaskDialog.Show("Canh bao", "Khong tim thay loai kich thuoc tuyen tinh.");
				return "";
			}
			ojiok9Hik9TkFImjY6y9.AwTHido1AcY();
			List<Grid> list = dYN38aZ2C3(bool_0: true);
			if (list.Count == 0)
			{
				list = dYN38aZ2C3(bool_0: false);
			}
			Log($"Grids: {list.Count}");
			while (true)
			{
				IList<Reference> list2;
				try
				{
					string text = nNq3uodY3F(ojiok9Hik9TkFImjY6y9);
					SelectionPromptBanner.Show("DIM COT & VACH", text, "Nhan Finish tren thanh Options sau khi chon xong (ESC de thoat)");
					list2 = Lpm3qkBBSY.Selection.PickObjects(ObjectType.Element, new DimColumnSelectionFilter(ojiok9Hik9TkFImjY6y9.DimColumns, ojiok9Hik9TkFImjY6y9.DimWalls), text);
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
				if (list2 == null || list2.Count == 0)
				{
					continue;
				}
				List<Element> list3 = XTx351rXd0(list2, ojiok9Hik9TkFImjY6y9);
				if (list3.Count != 0)
				{
					using TransactionGroup transactionGroup = new TransactionGroup(lV53gTBxll, "Dim Cot & Vach voi Luoi");
					transactionGroup.Start();
					int num = 0;
					try
					{
						using Transaction transaction = new Transaction(lV53gTBxll, "Tao kich thuoc dinh vi");
						transaction.Start();
						Xi23QCVU6K();
						foreach (FamilyInstance item in list3.OfType<FamilyInstance>().ToList())
						{
							num += U5d3iqyu44(item, list, ojiok9Hik9TkFImjY6y9);
						}
						List<Wall> list4 = list3.OfType<Wall>().ToList();
						if (list4.Count > 0)
						{
							List<LR16yWTvApBQaAemEhbX> list5 = UTA3lpwdYE(list4);
							Log($"Clustered {list4.Count} walls into {list5.Count} clusters");
							foreach (LR16yWTvApBQaAemEhbX item2 in list5)
							{
								num = ((item2.Walls.Count == 1) ? (num + U5d3iqyu44(item2.Walls[0], list, ojiok9Hik9TkFImjY6y9)) : (num + tAl3xp9gbb(item2, list, ojiok9Hik9TkFImjY6y9)));
							}
						}
						transaction.Commit();
						transactionGroup.Assimilate();
						Log($"Done: {num} dims for {list3.Count} elements");
						if (num <= 0)
						{
							TaskDialog.Show("Canh bao", "Khong tao duoc kich thuoc.\nNguyen nhan co the: khong co luoi phu hop, cau kien xoay nghieng, hoac cut plane cua view khong cat qua cau kien.");
							continue;
						}
						TaskDialog.Show("Thong bao", $"Da tao {num} kich thuoc cho {list3.Count} cau kien.");
					}
					catch (Exception ex2)
					{
						transactionGroup.RollBack();
						Log("ERROR: " + ex2.Message);
						TaskDialog.Show("Loi", "Loi khi tao kich thuoc: " + ex2.Message);
					}
				}
				else
				{
					TaskDialog.Show("Canh bao", "Khong co cau kien hop le. Vui long chon cot hoac vach.");
				}
			}
		}
		catch (Exception ex3)
		{
			if (!(ex3 is Autodesk.Revit.Exceptions.OperationCanceledException))
			{
				return ex3.Message;
			}
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
		return "";
	}

	private static void oLk3CABnd7(DimColumnViewModel dimColumnViewModel_0, out bool bool_0, out bool bool_1, out bool bool_2, out bool bool_3)
	{
		if (dimColumnViewModel_0.DimTop || dimColumnViewModel_0.DimBottom || dimColumnViewModel_0.DimLeft || dimColumnViewModel_0.DimRight)
		{
			bool_0 = dimColumnViewModel_0.DimTop;
			bool_1 = dimColumnViewModel_0.DimBottom;
			bool_2 = dimColumnViewModel_0.DimLeft;
			bool_3 = dimColumnViewModel_0.DimRight;
		}
		else
		{
			DimColumnViewModel.DimColumnDirection selectedDirection = dimColumnViewModel_0.SelectedDirection;
			bool_0 = selectedDirection == DimColumnViewModel.DimColumnDirection.TopLeft || selectedDirection == DimColumnViewModel.DimColumnDirection.TopRight || selectedDirection == DimColumnViewModel.DimColumnDirection.All;
			bool_1 = selectedDirection == DimColumnViewModel.DimColumnDirection.LeftBottom || selectedDirection == DimColumnViewModel.DimColumnDirection.RightBottom || selectedDirection == DimColumnViewModel.DimColumnDirection.All;
			bool_2 = selectedDirection == DimColumnViewModel.DimColumnDirection.TopLeft || selectedDirection == DimColumnViewModel.DimColumnDirection.LeftBottom || selectedDirection == DimColumnViewModel.DimColumnDirection.LeftRight || selectedDirection == DimColumnViewModel.DimColumnDirection.All;
			bool_3 = selectedDirection == DimColumnViewModel.DimColumnDirection.TopRight || selectedDirection == DimColumnViewModel.DimColumnDirection.RightBottom || selectedDirection == DimColumnViewModel.DimColumnDirection.LeftRight || selectedDirection == DimColumnViewModel.DimColumnDirection.All;
		}
	}

	private int U5d3iqyu44(Element element_0, List<Grid> list_0, DimColumnViewModel dimColumnViewModel_0)
	{
		XYZ xYZ = ((View)kFg3aaZ65g).RightDirection.Normalize();
		XYZ xYZ2 = ((View)kFg3aaZ65g).UpDirection.Normalize();
		double double_ = dimColumnViewModel_0.DistanceToColumn.UkxndTOb2wG();
		double double_2 = dimColumnViewModel_0.DistanceBetweenRows.UkxndTOb2wG();
		List<double> list_1 = AcI3wd1GCP(element_0);
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)kFg3aaZ65g) ?? element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			List<XYZ> list = sel30BXFn8(boundingBoxXYZ);
			XYZ xyz_ = list.Aggregate(XYZ.Zero, (XYZ a, XYZ b) => a + b) / list.Count;
			oLk3CABnd7(dimColumnViewModel_0, out var bool_, out var bool_2, out var bool_3, out var bool_4);
			int num = 0;
			if (bool_ | bool_2)
			{
				Grid grid = pSq3GOYEyQ(xyz_, list_0, xYZ);
				if (grid == null)
				{
					Log("  X-axis: no suitable grid found");
				}
				else
				{
					List<List<NqaLjmTv4bpqW9AIU3yi>> list2 = Rei3ceMncW(element_0, xYZ, list);
					Log($"  Elem {element_0.Id} X-axis grid={grid.Name} candidateSets={list2.Count}");
					if (bool_)
					{
						num += gla3eTHyEB(element_0, list, grid, list2, xYZ, xYZ2, 1, double_, double_2, list_1, dimColumnViewModel_0);
					}
					if (bool_2)
					{
						num += gla3eTHyEB(element_0, list, grid, list2, xYZ, xYZ2, -1, double_, double_2, list_1, dimColumnViewModel_0);
					}
				}
			}
			if (bool_4 | bool_3)
			{
				Grid grid2 = pSq3GOYEyQ(xyz_, list_0, xYZ2);
				if (grid2 == null)
				{
					Log("  Y-axis: no suitable grid found");
				}
				else
				{
					List<List<NqaLjmTv4bpqW9AIU3yi>> list3 = Rei3ceMncW(element_0, xYZ2, list);
					Log($"  Elem {element_0.Id} Y-axis grid={grid2.Name} candidateSets={list3.Count}");
					if (bool_4)
					{
						num += gla3eTHyEB(element_0, list, grid2, list3, xYZ2, xYZ, 1, double_, double_2, list_1, dimColumnViewModel_0);
					}
					if (bool_3)
					{
						num += gla3eTHyEB(element_0, list, grid2, list3, xYZ2, xYZ, -1, double_, double_2, list_1, dimColumnViewModel_0);
					}
				}
			}
			return num;
		}
		Log($"  Null bbox for {element_0.Id}");
		return 0;
	}

	private int gla3eTHyEB(Element element_0, List<XYZ> list_0, Grid grid_0, List<List<NqaLjmTv4bpqW9AIU3yi>> list_1, XYZ xyz_0, XYZ xyz_1, int int_0, double double_0, double double_1, List<double> list_2, DimColumnViewModel dimColumnViewModel_0)
	{
		XYZ xYZ = list_0.Aggregate(XYZ.Zero, (XYZ a, XYZ b) => a + b) / list_0.Count;
		double num = ((int_0 <= 0) ? list_0.Min((XYZ c) => c.DotProduct(xyz_1)) : list_0.Max((XYZ c) => c.DotProduct(xyz_1)));
		double num2 = num + (double)int_0 * double_0;
		double num3 = num + (double)int_0 * (double_0 + double_1);
		double num4 = 2.0.UkxndTOb2wG();
		for (int num5 = 0; num5 < list_1.Count; num5++)
		{
			List<NqaLjmTv4bpqW9AIU3yi> list = list_1[num5];
			if (list == null || list.Count == 0)
			{
				continue;
			}
			List<NqaLjmTv4bpqW9AIU3yi> list2 = wOb3fZNb6i(list, grid_0, xyz_0, num4);
			if (list2.Count < 2)
			{
				continue;
			}
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (NqaLjmTv4bpqW9AIU3yi item in list2)
			{
				referenceArray.Append(item.B9ITvowSFeT);
			}
			Dimension dimension = null;
			double z = list_2[0];
			foreach (double item2 in list_2)
			{
				XYZ xYZ2 = jtk3SKERFf(xYZ, xyz_1, num2 - xYZ.DotProduct(xyz_1));
				xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, item2);
				Line line = gJ13yFlYgL(xYZ2, xyz_0, list_0, grid_0);
				if (!(line == null))
				{
					dimension = JNc36PoPf3(line, referenceArray, dimColumnViewModel_0.SelectedDimensionType);
					if (dimension != null)
					{
						z = item2;
						break;
					}
				}
			}
			if (dimension == null && list.Count >= 2)
			{
				ReferenceArray referenceArray2 = new ReferenceArray();
				referenceArray2.Append(list.First().B9ITvowSFeT);
				referenceArray2.Append(list.Last().B9ITvowSFeT);
				foreach (double item3 in list_2)
				{
					XYZ xYZ3 = jtk3SKERFf(xYZ, xyz_1, num2 - xYZ.DotProduct(xyz_1));
					xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, item3);
					Line line2 = gJ13yFlYgL(xYZ3, xyz_0, list_0, grid_0);
					if (!(line2 == null))
					{
						dimension = JNc36PoPf3(line2, referenceArray2, dimColumnViewModel_0.SelectedDimensionType);
						if (dimension != null)
						{
							z = item3;
							list2 = new List<NqaLjmTv4bpqW9AIU3yi>
							{
								list.First(),
								list.Last()
							};
							break;
						}
					}
				}
			}
			if (dimension == null)
			{
				continue;
			}
			Log($"    Dim {dimension.Id} usable via candidateSet[{num5}] (axis={xyz_0}, side={int_0}, refs={list2.Count})");
			YgI3WrHoNn(dimension, dimColumnViewModel_0);
			int num6 = 1;
			if (dimColumnViewModel_0.CreateTotalDimension && list2.Count >= 3)
			{
				XYZ xYZ4 = jtk3SKERFf(xYZ, xyz_1, num3 - xYZ.DotProduct(xyz_1));
				xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, z);
				ReferenceArray referenceArray3 = new ReferenceArray();
				referenceArray3.Append(list2.First().B9ITvowSFeT);
				referenceArray3.Append(list2.Last().B9ITvowSFeT);
				Line line_ = gJ13yFlYgL(xYZ4, xyz_0, list_0, grid_0);
				Dimension dimension2 = JNc36PoPf3(line_, referenceArray3, dimColumnViewModel_0.SelectedDimensionType);
				if (dimension2 != null)
				{
					num6++;
					Log($"    Total dim {dimension2.Id} usable");
				}
			}
			return num6;
		}
		int num7 = ayA3XaBUYu(list_0, grid_0, xyz_0, xyz_1, xYZ, num2, num3, list_2[0], num4, dimColumnViewModel_0);
		if (num7 <= 0)
		{
			return 0;
		}
		Log($"    Elem {element_0.Id}: Created {num7} dim(s) via Invisible DetailCurve fallback");
		return num7;
	}

	private List<LR16yWTvApBQaAemEhbX> UTA3lpwdYE(List<Wall> list_0)
	{
		int[] nMpTvYp9ZHn;
		if (list_0.Count > 1)
		{
			int count = list_0.Count;
			nMpTvYp9ZHn = new int[count];
			for (int i = 0; i < count; i++)
			{
				nMpTvYp9ZHn[i] = i;
			}
			for (int j = 0; j < count; j++)
			{
				Line line = (list_0[j].Location as LocationCurve)?.Curve as Line;
				BoundingBoxXYZ boundingBoxXYZ = ((Element)list_0[j]).get_BoundingBox((View)kFg3aaZ65g) ?? ((Element)list_0[j]).get_BoundingBox((View)null);
				if (line == null || boundingBoxXYZ == null)
				{
					continue;
				}
				for (int k = j + 1; k < count; k++)
				{
					Line line2 = (list_0[k].Location as LocationCurve)?.Curve as Line;
					BoundingBoxXYZ boundingBoxXYZ2 = ((Element)list_0[k]).get_BoundingBox((View)kFg3aaZ65g) ?? ((Element)list_0[k]).get_BoundingBox((View)null);
					if (!(line2 == null) && boundingBoxXYZ2 != null && tXb3MOsRJQ(list_0[j], line, boundingBoxXYZ, list_0[k], line2, boundingBoxXYZ2))
					{
						WEC37gYJWo(j, k);
					}
				}
			}
			Dictionary<int, List<Wall>> dictionary = new Dictionary<int, List<Wall>>();
			for (int l = 0; l < count; l++)
			{
				int key = DUa31leMYw(l);
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = new List<Wall>();
				}
				dictionary[key].Add(list_0[l]);
			}
			return dictionary.Values.Select((List<Wall> wList) => new LR16yWTvApBQaAemEhbX
			{
				Walls = wList
			}).ToList();
		}
		return list_0.Select((Wall w) => new LR16yWTvApBQaAemEhbX
		{
			Walls = new List<Wall> { w }
		}).ToList();
		int DUa31leMYw(int int_0)
		{
			if (nMpTvYp9ZHn[int_0] == int_0)
			{
				return int_0;
			}
			return nMpTvYp9ZHn[int_0] = DUa31leMYw(nMpTvYp9ZHn[int_0]);
		}
		void WEC37gYJWo(int int_0, int int_1)
		{
			int num = DUa31leMYw(int_0);
			int num2 = DUa31leMYw(int_1);
			if (num != num2)
			{
				nMpTvYp9ZHn[num] = num2;
			}
		}
	}

	private bool tXb3MOsRJQ(Wall wall_0, Line line_0, BoundingBoxXYZ boundingBoxXYZ_0, Wall wall_1, Line line_1, BoundingBoxXYZ boundingBoxXYZ_1)
	{
		double width = wall_0.Width;
		double width2 = wall_1.Width;
		double num = Math.Max(width, width2) * 1.5 + 0.5;
		XYZ endPoint = line_0.GetEndPoint(0);
		XYZ endPoint2 = line_0.GetEndPoint(1);
		XYZ endPoint3 = line_1.GetEndPoint(0);
		XYZ endPoint4 = line_1.GetEndPoint(1);
		if (!(endPoint.DistanceTo(endPoint3) >= num) || endPoint.DistanceTo(endPoint4) < num || endPoint2.DistanceTo(endPoint3) < num || !(endPoint2.DistanceTo(endPoint4) >= num))
		{
			return true;
		}
		if (!(xEV39Jko1T(endPoint, endPoint3, endPoint4) >= num) || xEV39Jko1T(endPoint2, endPoint3, endPoint4) < num || xEV39Jko1T(endPoint3, endPoint, endPoint2) < num || xEV39Jko1T(endPoint4, endPoint, endPoint2) < num)
		{
			return true;
		}
		double num2 = 0.5;
		if ((!(boundingBoxXYZ_0.Min.X - num2 > boundingBoxXYZ_1.Max.X) && boundingBoxXYZ_0.Max.X + num2 >= boundingBoxXYZ_1.Min.X) & (!(boundingBoxXYZ_0.Min.Y - num2 > boundingBoxXYZ_1.Max.Y) && boundingBoxXYZ_0.Max.Y + num2 >= boundingBoxXYZ_1.Min.Y))
		{
			if (!(line_0.Distance(endPoint3) >= num))
			{
				return true;
			}
			return line_0.Distance(endPoint4) < num;
		}
		return false;
	}

	private static double xEV39Jko1T(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		XYZ xYZ = xyz_2 - xyz_1;
		double num = xYZ.DotProduct(xYZ);
		if (num >= 1E-09)
		{
			double num2 = Math.Max(0.0, Math.Min(1.0, (xyz_0 - xyz_1).DotProduct(xYZ) / num));
			XYZ source = xyz_1 + num2 * xYZ;
			return xyz_0.DistanceTo(source);
		}
		return xyz_0.DistanceTo(xyz_1);
	}

	private int tAl3xp9gbb(LR16yWTvApBQaAemEhbX lr16yWTvApBQaAemEhbX_0, List<Grid> list_0, DimColumnViewModel dimColumnViewModel_0)
	{
		int num = 0;
		XYZ AOeTBCygUHH = ((View)kFg3aaZ65g).RightDirection.Normalize();
		XYZ k8FTBiCyp5E = ((View)kFg3aaZ65g).UpDirection.Normalize();
		double num2 = dimColumnViewModel_0.DistanceToColumn.UkxndTOb2wG();
		double num3 = dimColumnViewModel_0.DistanceBetweenRows.UkxndTOb2wG();
		double z = S3Y3hwacUg();
		List<XYZ> list = new List<XYZ>();
		foreach (Wall wall in lr16yWTvApBQaAemEhbX_0.Walls)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)wall).get_BoundingBox((View)kFg3aaZ65g) ?? ((Element)wall).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				list.AddRange(sel30BXFn8(boundingBoxXYZ));
			}
		}
		if (list.Count != 0)
		{
			double num4 = list.Min((XYZ c) => c.DotProduct(AOeTBCygUHH));
			double num5 = list.Max((XYZ c) => c.DotProduct(AOeTBCygUHH));
			double num6 = list.Min((XYZ c) => c.DotProduct(k8FTBiCyp5E));
			double num7 = list.Max((XYZ c) => c.DotProduct(k8FTBiCyp5E));
			XYZ xYZ = list.Aggregate(XYZ.Zero, (XYZ a, XYZ b) => a + b) / list.Count;
			List<Wall> list2 = new List<Wall>();
			List<Wall> list3 = new List<Wall>();
			foreach (Wall wall2 in lr16yWTvApBQaAemEhbX_0.Walls)
			{
				Line line = (wall2.Location as LocationCurve)?.Curve as Line;
				if (line == null)
				{
					continue;
				}
				XYZ xYZ2 = line.Direction.Normalize();
				if (Math.Abs(xYZ2.DotProduct(k8FTBiCyp5E)) <= 0.7)
				{
					if (Math.Abs(xYZ2.DotProduct(AOeTBCygUHH)) > 0.7)
					{
						list3.Add(wall2);
					}
				}
				else
				{
					list2.Add(wall2);
				}
			}
			Log($"  DimWallCluster: {lr16yWTvApBQaAemEhbX_0.Walls.Count} walls (Vert={list2.Count}, Horiz={list3.Count})");
			oLk3CABnd7(dimColumnViewModel_0, out var bool_, out var bool_2, out var bool_3, out var bool_4);
			if (bool_2 | bool_)
			{
				List<NqaLjmTv4bpqW9AIU3yi> list4 = new List<NqaLjmTv4bpqW9AIU3yi>();
				foreach (Wall wall3 in lr16yWTvApBQaAemEhbX_0.Walls)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = ((Element)wall3).get_BoundingBox((View)kFg3aaZ65g) ?? ((Element)wall3).get_BoundingBox((View)null);
					List<XYZ> list_1 = ((boundingBoxXYZ2 == null) ? list : sel30BXFn8(boundingBoxXYZ2));
					list4.AddRange(AfY33IJHbS(wall3, AOeTBCygUHH, list_1));
				}
				List<NqaLjmTv4bpqW9AIU3yi> list5 = xBG3NN1HaX(list4, 2.0.UkxndTOb2wG());
				List<Grid> list6 = zm23mangTT(list_0, num4 - 1.0, num5 + 1.0, AOeTBCygUHH);
				List<NqaLjmTv4bpqW9AIU3yi> list7 = new List<NqaLjmTv4bpqW9AIU3yi>(list5);
				foreach (Grid item in list6)
				{
					double double_ = QDk3IcRJ2e(item, AOeTBCygUHH);
					list7.Add(new NqaLjmTv4bpqW9AIU3yi(new Reference(item), double_, double.MaxValue));
				}
				List<NqaLjmTv4bpqW9AIU3yi> list8 = xBG3NN1HaX(list7, 2.0.UkxndTOb2wG());
				int num8 = ((!bool_2) ? 1 : (-1));
				double num9 = ((num8 >= 0) ? num7 : num6);
				List<NqaLjmTv4bpqW9AIU3yi> list9 = ((list8.Count <= list5.Count) ? list5 : list8);
				if (list9.Count >= 2)
				{
					double num10 = num9 + (double)num8 * num2;
					XYZ xYZ3 = jtk3SKERFf(xYZ, k8FTBiCyp5E, num10 - xYZ.DotProduct(k8FTBiCyp5E));
					xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, z);
					Line line2 = ivG3jw124C(xYZ3, AOeTBCygUHH, num4 - 1.0, num5 + 1.0);
					if (line2 != null)
					{
						ReferenceArray referenceArray = new ReferenceArray();
						foreach (NqaLjmTv4bpqW9AIU3yi item2 in list9)
						{
							referenceArray.Append(item2.B9ITvowSFeT);
						}
						Dimension dimension = JNc36PoPf3(line2, referenceArray, dimColumnViewModel_0.SelectedDimensionType);
						if (dimension != null)
						{
							num++;
							YgI3WrHoNn(dimension, dimColumnViewModel_0);
							Log($"    Cluster Dim X Row 1: {dimension.Id}");
						}
					}
				}
				if (list8.Count > list5.Count && list5.Count >= 2)
				{
					double num11 = num9 + (double)num8 * (num2 + num3);
					XYZ xYZ4 = jtk3SKERFf(xYZ, k8FTBiCyp5E, num11 - xYZ.DotProduct(k8FTBiCyp5E));
					xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, z);
					Line line3 = ivG3jw124C(xYZ4, AOeTBCygUHH, num4 - 1.0, num5 + 1.0);
					if (line3 != null)
					{
						ReferenceArray referenceArray2 = new ReferenceArray();
						foreach (NqaLjmTv4bpqW9AIU3yi item3 in list5)
						{
							referenceArray2.Append(item3.B9ITvowSFeT);
						}
						Dimension dimension2 = JNc36PoPf3(line3, referenceArray2, dimColumnViewModel_0.SelectedDimensionType);
						if (dimension2 != null)
						{
							num++;
							YgI3WrHoNn(dimension2, dimColumnViewModel_0);
							Log($"    Cluster Dim X Row 2: {dimension2.Id}");
						}
					}
				}
				if (dimColumnViewModel_0.CreateTotalDimension && list5.Count >= 2)
				{
					double num12 = ((list8.Count <= list5.Count) ? (num2 + num3) : (num2 + 2.0 * num3));
					double num13 = num9 + (double)num8 * num12;
					XYZ xYZ5 = jtk3SKERFf(xYZ, k8FTBiCyp5E, num13 - xYZ.DotProduct(k8FTBiCyp5E));
					xYZ5 = new XYZ(xYZ5.X, xYZ5.Y, z);
					Line line4 = ivG3jw124C(xYZ5, AOeTBCygUHH, num4 - 1.0, num5 + 1.0);
					if (line4 != null)
					{
						ReferenceArray referenceArray3 = new ReferenceArray();
						referenceArray3.Append(list5.First().B9ITvowSFeT);
						referenceArray3.Append(list5.Last().B9ITvowSFeT);
						Dimension dimension3 = JNc36PoPf3(line4, referenceArray3, dimColumnViewModel_0.SelectedDimensionType);
						if (dimension3 != null)
						{
							num++;
							YgI3WrHoNn(dimension3, dimColumnViewModel_0);
							Log($"    Cluster Dim X Total: {dimension3.Id}");
						}
					}
				}
			}
			{
				foreach (Wall item4 in list2)
				{
					BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item4).get_BoundingBox((View)kFg3aaZ65g) ?? ((Element)item4).get_BoundingBox((View)null);
					if (boundingBoxXYZ3 == null)
					{
						continue;
					}
					List<XYZ> list10 = sel30BXFn8(boundingBoxXYZ3);
					double num14 = list10.Min((XYZ c) => c.DotProduct(AOeTBCygUHH));
					double num15 = list10.Max((XYZ c) => c.DotProduct(AOeTBCygUHH));
					double val = list10.Min((XYZ c) => c.DotProduct(k8FTBiCyp5E));
					double val2 = list10.Max((XYZ c) => c.DotProduct(k8FTBiCyp5E));
					int num16 = (((num14 + num15) / 2.0 >= xYZ.DotProduct(AOeTBCygUHH)) ? 1 : (-1));
					if ((num16 == -1 && !bool_3) || (num16 == 1 && !bool_4))
					{
						continue;
					}
					double num17 = ((num16 >= 0) ? num15 : num14);
					List<NqaLjmTv4bpqW9AIU3yi> list11 = new List<NqaLjmTv4bpqW9AIU3yi>();
					list11.AddRange(AfY33IJHbS(item4, k8FTBiCyp5E, list10));
					foreach (Wall item5 in list3)
					{
						BoundingBoxXYZ boundingBoxXYZ4 = ((Element)item5).get_BoundingBox((View)kFg3aaZ65g) ?? ((Element)item5).get_BoundingBox((View)null);
						if (boundingBoxXYZ4 != null)
						{
							List<XYZ> list12 = sel30BXFn8(boundingBoxXYZ4);
							double num18 = list12.Min((XYZ c) => c.DotProduct(AOeTBCygUHH));
							double num19 = list12.Max((XYZ c) => c.DotProduct(AOeTBCygUHH));
							if (num14 - 1.0 <= num19 && num15 + 1.0 >= num18)
							{
								list11.AddRange(AfY33IJHbS(item5, k8FTBiCyp5E, list12));
							}
						}
					}
					List<NqaLjmTv4bpqW9AIU3yi> list13 = xBG3NN1HaX(list11, 2.0.UkxndTOb2wG());
					if (list13.Count < 2)
					{
						continue;
					}
					double double_2 = Math.Min(val, list13.First().F94TvkeF7ij) - 1.0;
					double double_3 = Math.Max(val2, list13.Last().F94TvkeF7ij) + 1.0;
					double num20 = num17 + (double)num16 * num2;
					XYZ xYZ6 = jtk3SKERFf(xYZ, AOeTBCygUHH, num20 - xYZ.DotProduct(AOeTBCygUHH));
					xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, z);
					Line line5 = ivG3jw124C(xYZ6, k8FTBiCyp5E, double_2, double_3);
					if (line5 != null)
					{
						ReferenceArray referenceArray4 = new ReferenceArray();
						foreach (NqaLjmTv4bpqW9AIU3yi item6 in list13)
						{
							referenceArray4.Append(item6.B9ITvowSFeT);
						}
						Dimension dimension4 = JNc36PoPf3(line5, referenceArray4, dimColumnViewModel_0.SelectedDimensionType);
						if (dimension4 != null)
						{
							num++;
							YgI3WrHoNn(dimension4, dimColumnViewModel_0);
							Log($"    Vert Wall {item4.Id} Dim Y Row 1: {dimension4.Id}");
						}
					}
					if (list13.Count < 3)
					{
						continue;
					}
					double num21 = num17 + (double)num16 * (num2 + num3);
					XYZ xYZ7 = jtk3SKERFf(xYZ, AOeTBCygUHH, num21 - xYZ.DotProduct(AOeTBCygUHH));
					xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, z);
					Line line6 = ivG3jw124C(xYZ7, k8FTBiCyp5E, double_2, double_3);
					if (line6 != null)
					{
						ReferenceArray referenceArray5 = new ReferenceArray();
						referenceArray5.Append(list13.First().B9ITvowSFeT);
						referenceArray5.Append(list13.Last().B9ITvowSFeT);
						Dimension dimension5 = JNc36PoPf3(line6, referenceArray5, dimColumnViewModel_0.SelectedDimensionType);
						if (dimension5 != null)
						{
							num++;
							YgI3WrHoNn(dimension5, dimColumnViewModel_0);
							Log($"    Vert Wall {item4.Id} Dim Y Row 2 (Total): {dimension5.Id}");
						}
					}
				}
				return num;
			}
		}
		return 0;
	}

	private List<Grid> zm23mangTT(List<Grid> list_0, double double_0, double double_1, XYZ xyz_0)
	{
		if (!(double_0 <= double_1))
		{
			double num = double_0;
			double_0 = double_1;
			double_1 = num;
		}
		List<Grid> list = new List<Grid>();
		foreach (Grid item in list_0)
		{
			Line line = LP232P7xih(item);
			if (!(line == null) && !(Math.Abs(line.Direction.Normalize().DotProduct(xyz_0)) > 0.5))
			{
				double num2 = line.GetEndPoint(0).DotProduct(xyz_0);
				if (num2 >= double_0 && num2 <= double_1)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private Line ivG3jw124C(XYZ xyz_0, XYZ xyz_1, double double_0, double double_1)
	{
		if (!(double_0 <= double_1))
		{
			double num = double_0;
			double_0 = double_1;
			double_1 = num;
		}
		double num2 = xyz_0.DotProduct(xyz_1);
		XYZ xYZ = xyz_0 + xyz_1 * (double_0 - num2);
		XYZ xYZ2 = xyz_0 + xyz_1 * (double_1 - num2);
		if (xYZ.DistanceTo(xYZ2) >= 0.0001)
		{
			try
			{
				return Line.CreateBound(xYZ, xYZ2);
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private List<NqaLjmTv4bpqW9AIU3yi> xBG3NN1HaX(List<NqaLjmTv4bpqW9AIU3yi> list_0, double double_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return new List<NqaLjmTv4bpqW9AIU3yi>();
		}
		List<NqaLjmTv4bpqW9AIU3yi> list = list_0.OrderBy((NqaLjmTv4bpqW9AIU3yi x) => x.F94TvkeF7ij).ToList();
		List<List<NqaLjmTv4bpqW9AIU3yi>> list2 = new List<List<NqaLjmTv4bpqW9AIU3yi>>();
		foreach (NqaLjmTv4bpqW9AIU3yi item in list)
		{
			if (list2.Count == 0 || !(Math.Abs(item.F94TvkeF7ij - list2.Last()[0].F94TvkeF7ij) < double_0))
			{
				list2.Add(new List<NqaLjmTv4bpqW9AIU3yi> { item });
			}
			else
			{
				list2.Last().Add(item);
			}
		}
		return (from g in list2
			select g.OrderByDescending((NqaLjmTv4bpqW9AIU3yi x) => x.Area).First() into x
			orderby x.F94TvkeF7ij
			select x).ToList();
	}

	private List<List<NqaLjmTv4bpqW9AIU3yi>> Rei3ceMncW(Element element_0, XYZ xyz_0, List<XYZ> list_0)
	{
		List<List<NqaLjmTv4bpqW9AIU3yi>> list = new List<List<NqaLjmTv4bpqW9AIU3yi>>();
		double double_ = 2.0.UkxndTOb2wG();
		if (!(element_0 is Wall wall_))
		{
			if (element_0 is FamilyInstance familyInstance)
			{
				Options options = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine,
					IncludeNonVisibleObjects = false
				};
				GeometryElement geometryElement = ((Element)familyInstance).get_Geometry(options);
				if (geometryElement != null)
				{
					List<NqaLjmTv4bpqW9AIU3yi> list_1 = new List<NqaLjmTv4bpqW9AIU3yi>();
					fhb3RAbhGq(geometryElement, Transform.Identity, xyz_0, list_1);
					list_1 = vc23TPQaV9(list_1, double_, bool_0: true);
					if (list_1.Count > 0)
					{
						list.Add(list_1);
					}
					List<NqaLjmTv4bpqW9AIU3yi> list_2 = new List<NqaLjmTv4bpqW9AIU3yi>();
					efe3JS1Moy(geometryElement, Transform.Identity, xyz_0, list_2);
					list_2 = vc23TPQaV9(list_2, double_, bool_0: true);
					if (list_2.Count > 0)
					{
						list.Add(list_2);
					}
				}
				Options options2 = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement2 = ((Element)familyInstance).get_Geometry(options2);
				if (geometryElement2 != null)
				{
					List<NqaLjmTv4bpqW9AIU3yi> list_3 = new List<NqaLjmTv4bpqW9AIU3yi>();
					fhb3RAbhGq(geometryElement2, Transform.Identity, xyz_0, list_3);
					efe3JS1Moy(geometryElement2, Transform.Identity, xyz_0, list_3);
					list_3 = vc23TPQaV9(list_3, double_, bool_0: true);
					if (list_3.Count > 0)
					{
						list.Add(list_3);
					}
				}
				Options options3 = new Options
				{
					ComputeReferences = true,
					View = (View)kFg3aaZ65g,
					IncludeNonVisibleObjects = false
				};
				GeometryElement geometryElement3 = ((Element)familyInstance).get_Geometry(options3);
				if (geometryElement3 != null)
				{
					List<NqaLjmTv4bpqW9AIU3yi> list_4 = new List<NqaLjmTv4bpqW9AIU3yi>();
					fhb3RAbhGq(geometryElement3, Transform.Identity, xyz_0, list_4);
					efe3JS1Moy(geometryElement3, Transform.Identity, xyz_0, list_4);
					list_4 = vc23TPQaV9(list_4, double_, bool_0: true);
					if (list_4.Count > 0)
					{
						list.Add(list_4);
					}
					List<NqaLjmTv4bpqW9AIU3yi> list_5 = new List<NqaLjmTv4bpqW9AIU3yi>();
					uUv3vb87BM(geometryElement3, Transform.Identity, xyz_0, list_5);
					list_5 = vc23TPQaV9(list_5, double_, bool_0: true);
					if (list_5.Count > 0)
					{
						list.Add(list_5);
					}
				}
				if (geometryElement != null)
				{
					List<NqaLjmTv4bpqW9AIU3yi> list_6 = new List<NqaLjmTv4bpqW9AIU3yi>();
					uFP3DliyQI(geometryElement, xyz_0, list_6);
					list_6 = vc23TPQaV9(list_6, double_, bool_0: true);
					if (list_6.Count > 0)
					{
						list.Add(list_6);
					}
				}
			}
			return list;
		}
		List<NqaLjmTv4bpqW9AIU3yi> list_7 = AfY33IJHbS(wall_, xyz_0, list_0);
		List<NqaLjmTv4bpqW9AIU3yi> list2 = vc23TPQaV9(list_7, double_, bool_0: true);
		if (list2.Count > 0)
		{
			list.Add(list2);
		}
		List<NqaLjmTv4bpqW9AIU3yi> list_8 = ggV3PorksW(wall_, xyz_0);
		List<NqaLjmTv4bpqW9AIU3yi> list3 = vc23TPQaV9(list_8, double_, bool_0: true);
		if (list3.Count > 0)
		{
			list.Add(list3);
		}
		return list;
	}

	private List<NqaLjmTv4bpqW9AIU3yi> vc23TPQaV9(List<NqaLjmTv4bpqW9AIU3yi> list_0, double double_0, bool bool_0)
	{
		List<NqaLjmTv4bpqW9AIU3yi> list = xBG3NN1HaX(list_0, double_0);
		if (!bool_0 || list.Count <= 2)
		{
			return list;
		}
		return new List<NqaLjmTv4bpqW9AIU3yi>
		{
			list.First(),
			list.Last()
		};
	}

	private List<NqaLjmTv4bpqW9AIU3yi> AfY33IJHbS(Wall wall_0, XYZ xyz_0, List<XYZ> list_0)
	{
		List<NqaLjmTv4bpqW9AIU3yi> list = new List<NqaLjmTv4bpqW9AIU3yi>();
		Line line = (wall_0.Location as LocationCurve)?.Curve as Line;
		if (!(line == null))
		{
			if (!(Math.Abs(line.Direction.Normalize().DotProduct(xyz_0)) > 0.5))
			{
				try
				{
					XYZ xYZ = (line.GetEndPoint(0) + line.GetEndPoint(1)) * 0.5;
					XYZ xYZ2 = wall_0.Orientation.Normalize();
					IList<Reference> sideFaces = HostObjectUtils.GetSideFaces(wall_0, ShellLayerType.Exterior);
					if (sideFaces != null && sideFaces.Count > 0 && sideFaces[0] != null)
					{
						double double_ = CyP3ZvONEa(wall_0, sideFaces[0], xyz_0, (xYZ + xYZ2 * (wall_0.Width * 0.5)).DotProduct(xyz_0));
						list.Add(new NqaLjmTv4bpqW9AIU3yi(sideFaces[0], double_, 100.0));
					}
					IList<Reference> sideFaces2 = HostObjectUtils.GetSideFaces(wall_0, ShellLayerType.Interior);
					if (sideFaces2 != null && sideFaces2.Count > 0 && sideFaces2[0] != null)
					{
						double double_2 = CyP3ZvONEa(wall_0, sideFaces2[0], xyz_0, (xYZ - xYZ2 * (wall_0.Width * 0.5)).DotProduct(xyz_0));
						list.Add(new NqaLjmTv4bpqW9AIU3yi(sideFaces2[0], double_2, 100.0));
					}
				}
				catch (Exception ex)
				{
					Log($"    Wall {wall_0.Id}: HostObjectUtils failed ({ex.Message}), fallback to geometry");
				}
				if (list.Count < 2)
				{
					list = ggV3PorksW(wall_0, xyz_0);
				}
				return list;
			}
			return ggV3PorksW(wall_0, xyz_0);
		}
		return list;
	}

	private double CyP3ZvONEa(Element element_0, Reference reference_0, XYZ xyz_0, double double_0)
	{
		try
		{
			if (element_0.GetGeometryObjectFromReference(reference_0) is PlanarFace planarFace)
			{
				return planarFace.Origin.DotProduct(xyz_0);
			}
		}
		catch
		{
		}
		return double_0;
	}

	private List<NqaLjmTv4bpqW9AIU3yi> ggV3PorksW(Wall wall_0, XYZ xyz_0)
	{
		List<NqaLjmTv4bpqW9AIU3yi> list = new List<NqaLjmTv4bpqW9AIU3yi>();
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = ((Element)wall_0).get_Geometry(options);
		if (geometryElement != null)
		{
			efe3JS1Moy(geometryElement, Transform.Identity, xyz_0, list);
			fhb3RAbhGq(geometryElement, Transform.Identity, xyz_0, list);
		}
		if (list.Count == 0)
		{
			Options options2 = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = true
			};
			GeometryElement geometryElement2 = ((Element)wall_0).get_Geometry(options2);
			if (geometryElement2 != null)
			{
				efe3JS1Moy(geometryElement2, Transform.Identity, xyz_0, list);
				fhb3RAbhGq(geometryElement2, Transform.Identity, xyz_0, list);
			}
		}
		return list;
	}

	private void fhb3RAbhGq(GeometryElement geometryElement_0, Transform transform_0, XYZ xyz_0, List<NqaLjmTv4bpqW9AIU3yi> list_0)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is GeometryInstance geometryInstance))
			{
				continue;
			}
			Transform transform = ((transform_0 != null && !transform_0.IsIdentity) ? transform_0.Multiply(geometryInstance.Transform) : geometryInstance.Transform);
			GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
			if (!(symbolGeometry != null))
			{
				continue;
			}
			foreach (GeometryObject item2 in symbolGeometry)
			{
				if (!(item2 is Solid solid) || solid.Faces.Size <= 0 || !(solid.Volume > 1E-06))
				{
					if (item2 is GeometryInstance geometryInstance2)
					{
						Transform transform_1 = transform.Multiply(geometryInstance2.Transform);
						fhb3RAbhGq(geometryInstance2.GetSymbolGeometry(), transform_1, xyz_0, list_0);
					}
				}
				else
				{
					mUO3b3HUEK(solid, transform, xyz_0, list_0);
				}
			}
		}
	}

	private void efe3JS1Moy(GeometryElement geometryElement_0, Transform transform_0, XYZ xyz_0, List<NqaLjmTv4bpqW9AIU3yi> list_0)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is Solid solid && solid.Faces.Size > 0 && solid.Volume > 1E-06)
			{
				mUO3b3HUEK(solid, transform_0, xyz_0, list_0);
			}
		}
	}

	private void uFP3DliyQI(GeometryElement geometryElement_0, XYZ xyz_0, List<NqaLjmTv4bpqW9AIU3yi> list_0)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is GeometryInstance geometryInstance))
			{
				continue;
			}
			GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
			if (instanceGeometry == null)
			{
				continue;
			}
			foreach (GeometryObject item2 in instanceGeometry)
			{
				if (item2 is Solid solid && solid.Faces.Size > 0 && solid.Volume > 1E-06)
				{
					mUO3b3HUEK(solid, Transform.Identity, xyz_0, list_0);
				}
			}
		}
	}

	private void mUO3b3HUEK(Solid solid_0, Transform transform_0, XYZ xyz_0, List<NqaLjmTv4bpqW9AIU3yi> list_0)
	{
		foreach (Face face in solid_0.Faces)
		{
			if (face is PlanarFace { Reference: not null } planarFace)
			{
				XYZ xYZ = ((transform_0 != null && !transform_0.IsIdentity) ? transform_0.OfVector(planarFace.FaceNormal).Normalize() : planarFace.FaceNormal.Normalize());
				if (!(Math.Abs(xYZ.Z) > 0.1) && !(Math.Abs(xYZ.DotProduct(xyz_0)) <= 0.85))
				{
					double double_ = ((transform_0 != null && !transform_0.IsIdentity) ? transform_0.OfPoint(planarFace.Origin) : planarFace.Origin).DotProduct(xyz_0);
					list_0.Add(new NqaLjmTv4bpqW9AIU3yi(planarFace.Reference, double_, planarFace.Area));
				}
			}
		}
	}

	private void uUv3vb87BM(GeometryElement geometryElement_0, Transform transform_0, XYZ xyz_0, List<NqaLjmTv4bpqW9AIU3yi> list_0)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is GeometryInstance geometryInstance))
			{
				if (!(item is Curve { Reference: not null, IsBound: not false } curve))
				{
					if (!(item is Solid solid) || solid.Edges.Size <= 0)
					{
						continue;
					}
					foreach (Edge edge in solid.Edges)
					{
						if (edge.Reference != null)
						{
							Curve curve2 = null;
							try
							{
								curve2 = edge.AsCurve();
							}
							catch
							{
							}
							if (curve2 != null && curve2.IsBound)
							{
								BjN3BQKp6l(curve2, edge.Reference, transform_0, xyz_0, list_0);
							}
						}
					}
				}
				else
				{
					BjN3BQKp6l(curve, curve.Reference, transform_0, xyz_0, list_0);
				}
			}
			else
			{
				Transform transform_1 = ((transform_0 != null && !transform_0.IsIdentity) ? transform_0.Multiply(geometryInstance.Transform) : geometryInstance.Transform);
				uUv3vb87BM(geometryInstance.GetSymbolGeometry(), transform_1, xyz_0, list_0);
			}
		}
	}

	private void BjN3BQKp6l(Curve curve_0, Reference reference_0, Transform transform_0, XYZ xyz_0, List<NqaLjmTv4bpqW9AIU3yi> list_0)
	{
		try
		{
			XYZ xYZ = curve_0.GetEndPoint(0);
			XYZ xYZ2 = curve_0.GetEndPoint(1);
			if (transform_0 != null && !transform_0.IsIdentity)
			{
				xYZ = transform_0.OfPoint(xYZ);
				xYZ2 = transform_0.OfPoint(xYZ2);
			}
			XYZ xYZ3 = new XYZ(xYZ2.X - xYZ.X, xYZ2.Y - xYZ.Y, 0.0);
			double length = xYZ3.GetLength();
			if (length >= 0.001 && Math.Abs((xYZ3 / length).DotProduct(xyz_0)) <= 0.15)
			{
				double double_ = ((xYZ + xYZ2) * 0.5).DotProduct(xyz_0);
				list_0.Add(new NqaLjmTv4bpqW9AIU3yi(reference_0, double_, length));
			}
		}
		catch
		{
		}
	}

	private Grid pSq3GOYEyQ(XYZ xyz_0, List<Grid> list_0, XYZ xyz_1)
	{
		Grid result = null;
		double num = double.MaxValue;
		foreach (Grid item in list_0)
		{
			Line line = LP232P7xih(item);
			if (!(line == null) && !(Math.Abs(line.Direction.Normalize().DotProduct(xyz_1)) > 0.5))
			{
				double num2 = Math.Abs((xyz_0 - line.GetEndPoint(0)).DotProduct(xyz_1));
				if (num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private double S3Y3hwacUg()
	{
		if (((View)kFg3aaZ65g).SketchPlane != null)
		{
			try
			{
				return ((View)kFg3aaZ65g).SketchPlane.GetPlane().Origin.Z;
			}
			catch
			{
			}
		}
		if (kFg3aaZ65g is ViewPlan viewPlan)
		{
			try
			{
				PlanViewRange viewRange = viewPlan.GetViewRange();
				ElementId levelId = viewRange.GetLevelId(PlanViewPlane.CutPlane);
				if (lV53gTBxll.GetElement(levelId) is Level level)
				{
					return level.ProjectElevation + viewRange.GetOffset(PlanViewPlane.CutPlane);
				}
			}
			catch
			{
			}
		}
		if (((View)kFg3aaZ65g).GenLevel != null)
		{
			return ((View)kFg3aaZ65g).GenLevel.ProjectElevation;
		}
		return ((View)kFg3aaZ65g).Origin.Z;
	}

	private List<double> AcI3wd1GCP(Element element_0)
	{
		List<double> SrMTBji3CBh = new List<double>();
		p4M3OlvDfs(S3Y3hwacUg());
		p4M3OlvDfs(((View)kFg3aaZ65g).Origin.Z);
		if (((View)kFg3aaZ65g).GenLevel != null)
		{
			p4M3OlvDfs(((View)kFg3aaZ65g).GenLevel.ProjectElevation);
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			XYZ xYZ = boundingBoxXYZ.Transform.OfPoint(boundingBoxXYZ.Min);
			XYZ xYZ2 = boundingBoxXYZ.Transform.OfPoint(boundingBoxXYZ.Max);
			p4M3OlvDfs((xYZ.Z + xYZ2.Z) * 0.5);
		}
		return SrMTBji3CBh;
		void p4M3OlvDfs(double double_0)
		{
			if (!SrMTBji3CBh.Any((double existing) => Math.Abs(existing - double_0) < 0.001))
			{
				SrMTBji3CBh.Add(double_0);
			}
		}
	}

	private void Xi23QCVU6K()
	{
		try
		{
			Category category = Category.GetCategory(lV53gTBxll, BuiltInCategory.OST_Dimensions);
			if (category != null && ((View)kFg3aaZ65g).CanCategoryBeHidden(category.Id) && ((View)kFg3aaZ65g).GetCategoryHidden(category.Id))
			{
				((View)kFg3aaZ65g).SetCategoryHidden(category.Id, false);
				Log("  Unhid OST_Dimensions category in activeView");
			}
		}
		catch
		{
		}
	}

	private Dimension JNc36PoPf3(Line line_0, ReferenceArray referenceArray_0, DimensionType dimensionType_0)
	{
		if (line_0 == null || referenceArray_0 == null || referenceArray_0.Size < 2)
		{
			return null;
		}
		Dimension dimension = null;
		try
		{
			dimension = lV53gTBxll.Create.NewDimension((View)kFg3aaZ65g, line_0, referenceArray_0, dimensionType_0);
			if (dimension == null)
			{
				return null;
			}
			lV53gTBxll.Regenerate();
			if (!Ds53rLmECG(dimension))
			{
				try
				{
					ElementTransformUtils.MoveElement(lV53gTBxll, dimension.Id, new XYZ(0.001, 0.0, 0.0));
					ElementTransformUtils.MoveElement(lV53gTBxll, dimension.Id, new XYZ(-0.001, 0.0, 0.0));
					lV53gTBxll.Regenerate();
				}
				catch
				{
				}
			}
			if (!Ds53rLmECG(dimension))
			{
				Log($"    [Rejected] Dim {dimension.Id} is hidden/unusable in Revit -> deleting");
				try
				{
					lV53gTBxll.Delete(dimension.Id);
				}
				catch
				{
				}
				return null;
			}
			return dimension;
		}
		catch (Exception ex)
		{
			Log("    NewDimension exception: " + ex.Message);
			if (dimension != null && dimension.IsValidObject)
			{
				try
				{
					lV53gTBxll.Delete(dimension.Id);
				}
				catch
				{
				}
			}
			return null;
		}
	}

	private bool Ds53rLmECG(Dimension dimension_0)
	{
		if (dimension_0 == null || !dimension_0.IsValidObject)
		{
			return false;
		}
		try
		{
			if (!dimension_0.AreReferencesAvailable)
			{
				return false;
			}
		}
		catch
		{
		}
		try
		{
			if (dimension_0.IsHidden((View)kFg3aaZ65g))
			{
				return false;
			}
		}
		catch
		{
		}
		bool flag = false;
		try
		{
			if (dimension_0.Segments == null || dimension_0.Segments.Size <= 0)
			{
				if (dimension_0.Value.HasValue && dimension_0.Value.Value > 0.0001)
				{
					flag = true;
				}
			}
			else
			{
				foreach (DimensionSegment segment in dimension_0.Segments)
				{
					if (segment.Value.HasValue && !(segment.Value.Value <= 0.0001))
					{
						flag = true;
						break;
					}
				}
			}
		}
		catch
		{
		}
		if (flag)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)dimension_0).get_BoundingBox((View)kFg3aaZ65g);
			if (boundingBoxXYZ == null)
			{
				try
				{
					Parameter parameter = ((Element)kFg3aaZ65g).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
					if (parameter != null && !parameter.IsReadOnly && parameter.AsInteger() == 1)
					{
						parameter.Set(0);
						lV53gTBxll.Regenerate();
						boundingBoxXYZ = ((Element)dimension_0).get_BoundingBox((View)kFg3aaZ65g);
					}
				}
				catch
				{
				}
			}
			return boundingBoxXYZ != null;
		}
		return false;
	}

	private int ayA3XaBUYu(List<XYZ> list_0, Grid grid_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_0, double double_1, double double_2, double double_3, DimColumnViewModel dimColumnViewModel_0)
	{
		List<ElementId> cNwTBDXGPTw = new List<ElementId>();
		try
		{
			double num = list_0.Min((XYZ c) => c.DotProduct(xyz_0));
			double num2 = list_0.Max((XYZ c) => c.DotProduct(xyz_0));
			double paJTBbkK4BI;
			GraphicsStyle JcETBBm0Bhh;
			double UYQTBvvYNW6;
			if (num2 - num >= double_3)
			{
				QDk3IcRJ2e(grid_0, xyz_0);
				paJTBbkK4BI = xyz_2.DotProduct(xyz_1);
				JcETBBm0Bhh = new FilteredElementCollector(lV53gTBxll).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name.IndexOf("Invisible", StringComparison.OrdinalIgnoreCase) >= 0);
				UYQTBvvYNW6 = ((View)kFg3aaZ65g).Origin.Z;
				if (((View)kFg3aaZ65g).SketchPlane == null)
				{
					if (((View)kFg3aaZ65g).GenLevel != null)
					{
						UYQTBvvYNW6 = ((View)kFg3aaZ65g).GenLevel.ProjectElevation;
					}
				}
				else
				{
					try
					{
						UYQTBvvYNW6 = ((View)kFg3aaZ65g).SketchPlane.GetPlane().Origin.Z;
					}
					catch
					{
					}
				}
				Reference reference = uDhTBZmuTBj(num);
				Reference reference2 = uDhTBZmuTBj(num2);
				if (reference == null || reference2 == null)
				{
					foreach (ElementId item in cNwTBDXGPTw)
					{
						try
						{
							lV53gTBxll.Delete(item);
						}
						catch
						{
						}
					}
					return 0;
				}
				List<NqaLjmTv4bpqW9AIU3yi> list_1 = new List<NqaLjmTv4bpqW9AIU3yi>
				{
					new NqaLjmTv4bpqW9AIU3yi(reference, num, 1.0),
					new NqaLjmTv4bpqW9AIU3yi(reference2, num2, 1.0)
				};
				List<NqaLjmTv4bpqW9AIU3yi> list = wOb3fZNb6i(list_1, grid_0, xyz_0, double_3);
				if (list.Count >= 2)
				{
					ReferenceArray referenceArray = new ReferenceArray();
					foreach (NqaLjmTv4bpqW9AIU3yi item2 in list)
					{
						referenceArray.Append(item2.B9ITvowSFeT);
					}
					XYZ xYZ = jtk3SKERFf(xyz_2, xyz_1, double_0 - paJTBbkK4BI);
					xYZ = new XYZ(xYZ.X, xYZ.Y, UYQTBvvYNW6);
					Line line_ = gJ13yFlYgL(xYZ, xyz_0, list_0, grid_0);
					Dimension dimension = JNc36PoPf3(line_, referenceArray, dimColumnViewModel_0.SelectedDimensionType);
					if (dimension != null)
					{
						YgI3WrHoNn(dimension, dimColumnViewModel_0);
						int num3 = 1;
						if (dimColumnViewModel_0.CreateTotalDimension && list.Count >= 3)
						{
							XYZ xYZ2 = jtk3SKERFf(xyz_2, xyz_1, double_1 - paJTBbkK4BI);
							xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, UYQTBvvYNW6);
							Line line_2 = gJ13yFlYgL(xYZ2, xyz_0, list_0, grid_0);
							ReferenceArray referenceArray2 = new ReferenceArray();
							referenceArray2.Append(list.First().B9ITvowSFeT);
							referenceArray2.Append(list.Last().B9ITvowSFeT);
							if (JNc36PoPf3(line_2, referenceArray2, dimColumnViewModel_0.SelectedDimensionType) != null)
							{
								num3++;
							}
						}
						return num3;
					}
					foreach (ElementId item3 in cNwTBDXGPTw)
					{
						try
						{
							lV53gTBxll.Delete(item3);
						}
						catch
						{
						}
					}
					return 0;
				}
				foreach (ElementId item4 in cNwTBDXGPTw)
				{
					try
					{
						lV53gTBxll.Delete(item4);
					}
					catch
					{
					}
				}
				return 0;
			}
			return 0;
			Reference uDhTBZmuTBj(double posOnMeasure)
			{
				XYZ xYZ3 = xyz_0 * posOnMeasure + xyz_1 * paJTBbkK4BI;
				xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, UYQTBvvYNW6);
				double num4 = 15.0.UkxndTOb2wG();
				Line geometryCurve = Line.CreateBound(xYZ3 - xyz_1 * num4, xYZ3 + xyz_1 * num4);
				DetailCurve detailCurve = lV53gTBxll.Create.NewDetailCurve((View)kFg3aaZ65g, geometryCurve);
				if (detailCurve != null)
				{
					cNwTBDXGPTw.Add(detailCurve.Id);
					if (JcETBBm0Bhh != null)
					{
						try
						{
							detailCurve.LineStyle = JcETBBm0Bhh;
						}
						catch
						{
						}
					}
					return detailCurve.GeometryCurve?.Reference;
				}
				return null;
			}
		}
		catch
		{
			foreach (ElementId item5 in cNwTBDXGPTw)
			{
				try
				{
					lV53gTBxll.Delete(item5);
				}
				catch
				{
				}
			}
			return 0;
		}
	}

	private static List<XYZ> sel30BXFn8(BoundingBoxXYZ boundingBoxXYZ_0)
	{
		Transform transform = boundingBoxXYZ_0.Transform ?? Transform.Identity;
		List<XYZ> list = new List<XYZ>(8);
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				for (int k = 0; k < 2; k++)
				{
					list.Add(transform.OfPoint(new XYZ((i != 0) ? boundingBoxXYZ_0.Max.X : boundingBoxXYZ_0.Min.X, (j != 0) ? boundingBoxXYZ_0.Max.Y : boundingBoxXYZ_0.Min.Y, (k != 0) ? boundingBoxXYZ_0.Max.Z : boundingBoxXYZ_0.Min.Z)));
				}
			}
		}
		return list;
	}

	private Line LP232P7xih(Grid grid_0)
	{
		IList<Curve> curvesInView = grid_0.GetCurvesInView(DatumExtentType.ViewSpecific, (View)kFg3aaZ65g);
		if (curvesInView == null || curvesInView.Count == 0)
		{
			curvesInView = grid_0.GetCurvesInView(DatumExtentType.Model, (View)kFg3aaZ65g);
		}
		if (curvesInView != null)
		{
			return curvesInView.OfType<Line>().FirstOrDefault();
		}
		return null;
	}

	private List<NqaLjmTv4bpqW9AIU3yi> wOb3fZNb6i(List<NqaLjmTv4bpqW9AIU3yi> list_0, Grid grid_0, XYZ xyz_0, double double_0)
	{
		double num = QDk3IcRJ2e(grid_0, xyz_0);
		List<NqaLjmTv4bpqW9AIU3yi> list = new List<NqaLjmTv4bpqW9AIU3yi>();
		foreach (NqaLjmTv4bpqW9AIU3yi item in list_0)
		{
			if (Math.Abs(item.F94TvkeF7ij - num) >= double_0)
			{
				list.Add(item);
				continue;
			}
			Log($"    Dedup: elem face at {item.F94TvkeF7ij * 304.8:F1}mm coincides with grid '{grid_0.Name}' ({num * 304.8:F1}mm) -> using grid ref");
		}
		list.Add(new NqaLjmTv4bpqW9AIU3yi(new Reference(grid_0), num, double.MaxValue));
		list.Sort((NqaLjmTv4bpqW9AIU3yi a, NqaLjmTv4bpqW9AIU3yi b) => a.F94TvkeF7ij.CompareTo(b.F94TvkeF7ij));
		List<NqaLjmTv4bpqW9AIU3yi> list2 = new List<NqaLjmTv4bpqW9AIU3yi>();
		double num2 = double.MinValue;
		foreach (NqaLjmTv4bpqW9AIU3yi item2 in list)
		{
			if (item2.F94TvkeF7ij - num2 >= double_0)
			{
				list2.Add(item2);
				num2 = item2.F94TvkeF7ij;
			}
		}
		return list2;
	}

	private double QDk3IcRJ2e(Grid grid_0, XYZ xyz_0)
	{
		Line line = LP232P7xih(grid_0);
		if (!(line == null))
		{
			return line.GetEndPoint(0).DotProduct(xyz_0);
		}
		return 0.0;
	}

	private Line gJ13yFlYgL(XYZ xyz_0, XYZ xyz_1, List<XYZ> list_0, Grid grid_0)
	{
		Line line = LP232P7xih(grid_0);
		if (!(line == null))
		{
			double val = line.GetEndPoint(0).DotProduct(xyz_1);
			double val2 = list_0.Min((XYZ c) => c.DotProduct(xyz_1));
			double val3 = list_0.Max((XYZ c) => c.DotProduct(xyz_1));
			double num = Math.Min(val, val2) - 2.0;
			double num2 = Math.Max(val, val3) + 2.0;
			double num3 = xyz_0.DotProduct(xyz_1);
			XYZ xYZ = xyz_0 + xyz_1 * (num - num3);
			XYZ xYZ2 = xyz_0 + xyz_1 * (num2 - num3);
			if (!xYZ.IsAlmostEqualTo(xYZ2))
			{
				try
				{
					return Line.CreateBound(xYZ, xYZ2);
				}
				catch
				{
					return null;
				}
			}
			return null;
		}
		return null;
	}

	private static XYZ jtk3SKERFf(XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		return new XYZ(xyz_0.X + xyz_1.X * double_0, xyz_0.Y + xyz_1.Y * double_0, xyz_0.Z + xyz_1.Z * double_0);
	}

	private void YgI3WrHoNn(Dimension dimension_0, DimColumnViewModel dimColumnViewModel_0)
	{
		if (dimColumnViewModel_0.AutoMoveSmallDimText)
		{
			try
			{
				new DimensionTextOffsetHelper(dimension_0, dimColumnViewModel_0.TextOffsetFactor).B1Bsn6xX9ev(dimColumnViewModel_0.TextMoveThreshold);
			}
			catch
			{
			}
		}
	}

	private List<Grid> dYN38aZ2C3(bool bool_0)
	{
		return (from Grid g in ((!bool_0) ? new FilteredElementCollector(lV53gTBxll) : new FilteredElementCollector(lV53gTBxll, ((Element)kFg3aaZ65g).Id)).OfClass(typeof(Grid))
			where !g.IsCurved
			select g).ToList();
	}

	private List<Element> XTx351rXd0(IList<Reference> ilist_0, DimColumnViewModel dimColumnViewModel_0)
	{
		List<Element> list = new List<Element>();
		foreach (Reference item in ilist_0)
		{
			Element element = lV53gTBxll.GetElement(item);
			if (element != null)
			{
				bool num = element is FamilyInstance { Category: var category } && category != null && category.Id.bqynAg4Pog4() == -2001330;
				bool flag = element is Wall;
				if ((num && dimColumnViewModel_0.DimColumns) || (flag && dimColumnViewModel_0.DimWalls))
				{
					list.Add(element);
				}
			}
		}
		return list;
	}

	private string nNq3uodY3F(DimColumnViewModel dimColumnViewModel_0)
	{
		if (dimColumnViewModel_0.DimColumns && dimColumnViewModel_0.DimWalls)
		{
			return "Chon cot va vach can dim (ESC de thoat)";
		}
		if (dimColumnViewModel_0.DimColumns)
		{
			return "Chon cot can dim (ESC de thoat)";
		}
		return "Chon vach can dim (ESC de thoat)";
	}

	internal static bool wVWKqWh8hwiqo4epPLQ9()
	{
		return USq3GZh8GpZuvkhZpCqH == null;
	}
}

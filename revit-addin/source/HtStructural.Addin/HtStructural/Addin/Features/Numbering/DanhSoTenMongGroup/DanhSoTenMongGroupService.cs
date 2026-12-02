using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenMongGroup;

using Parameter = Autodesk.Revit.DB.Parameter;

public class DanhSoTenMongGroupService
{
	private class fDKreTPnZYCH9mukaF5g
	{
		[CompilerGenerated]
		private readonly Element rcFPnRv3Kop;

		[CompilerGenerated]
		private readonly bool AZsPnJcKliY;

		[CompilerGenerated]
		private readonly double zMmPnDKoqV3;

		[CompilerGenerated]
		private readonly double viDPnbqJQFl;

		[CompilerGenerated]
		private readonly int uaRPnvJQPsY;

		[CompilerGenerated]
		private readonly int w7cPnB9Rvjh;

		[CompilerGenerated]
		private readonly double fHLPnGvStKh;

		[CompilerGenerated]
		private readonly ElementId iSxPnhoCP0F;

		[CompilerGenerated]
		private readonly string PUIPnwcXOkT;

		private static object KtFwiiXp6Z2toPjgFeSj;

		public Element Instance
		{
			[CompilerGenerated]
			get
			{
				return rcFPnRv3Kop;
			}
		}

		public bool IsValid
		{
			[CompilerGenerated]
			get
			{
				return AZsPnJcKliY;
			}
		}

		public double Volume
		{
			[CompilerGenerated]
			get
			{
				return zMmPnDKoqV3;
			}
		}

		public double SurfaceArea
		{
			[CompilerGenerated]
			get
			{
				return viDPnbqJQFl;
			}
		}

		public int FacesCount
		{
			[CompilerGenerated]
			get
			{
				return uaRPnvJQPsY;
			}
		}

		public int EdgesCount
		{
			[CompilerGenerated]
			get
			{
				return w7cPnB9Rvjh;
			}
		}

		public double Thickness
		{
			[CompilerGenerated]
			get
			{
				return fHLPnGvStKh;
			}
		}

		public ElementId TypeId
		{
			[CompilerGenerated]
			get
			{
				return iSxPnhoCP0F;
			}
		}

		public string TypeName
		{
			[CompilerGenerated]
			get
			{
				return PUIPnwcXOkT;
			}
		}

		public fDKreTPnZYCH9mukaF5g(Element element_1)
		{
			rcFPnRv3Kop = element_1;
			iSxPnhoCP0F = element_1.GetTypeId();
			PUIPnwcXOkT = element_1.Name;
			Solid solid = UBmPnPWnEk6(element_1);
			if (!(solid != null) || !(solid.Volume > 0.0))
			{
				AZsPnJcKliY = false;
				return;
			}
			zMmPnDKoqV3 = solid.Volume;
			viDPnbqJQFl = solid.SurfaceArea;
			uaRPnvJQPsY = solid.Faces.Size;
			w7cPnB9Rvjh = solid.Edges.Size;
			BoundingBoxXYZ boundingBox = solid.GetBoundingBox();
			if (boundingBox != null)
			{
				fHLPnGvStKh = boundingBox.Max.Z - boundingBox.Min.Z;
			}
			AZsPnJcKliY = true;
		}

		private Solid UBmPnPWnEk6(Element element_1)
		{
			Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = element_1.get_Geometry(options);
			if (geometryElement == null)
			{
				return null;
			}
			Solid result = null;
			double num = 0.0;
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid solid) || solid.Faces.Size <= 0 || !(solid.Volume > 0.0))
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
					{
						if (item2 is Solid solid2 && solid2.Faces.Size > 0 && solid2.Volume > 0.0 && solid2.Volume > num)
						{
							num = solid2.Volume;
							result = solid2;
						}
					}
				}
				else if (solid.Volume > num)
				{
					num = solid.Volume;
					result = solid;
				}
			}
			return result;
		}

		internal static bool JxmwfRXprZutMQHcxo8B()
		{
			return KtFwiiXp6Z2toPjgFeSj == null;
		}
	}

	private Document e6XUwpKeSVS;

	private List<Element> oJiUwtci4Ei;

	private DanhSoTenMongGroupViewModel IlQUwzqw0id;

	internal static object OhsNXDwv4YB1ojieJqsT;

	public DanhSoTenMongGroupService(Document document_1, List<Element> list_1, DanhSoTenMongGroupViewModel danhSoTenMongGroupViewModel_1)
	{
		e6XUwpKeSVS = document_1;
		oJiUwtci4Ei = list_1;
		IlQUwzqw0id = danhSoTenMongGroupViewModel_1;
	}

	public List<MongMarkPreviewItem> dNtUwFbDrDQ()
	{
		List<fDKreTPnZYCH9mukaF5g> list = new List<fDKreTPnZYCH9mukaF5g>();
		foreach (Element item in oJiUwtci4Ei)
		{
			fDKreTPnZYCH9mukaF5g fDKreTPnZYCH9mukaF5g2 = new fDKreTPnZYCH9mukaF5g(item);
			if (fDKreTPnZYCH9mukaF5g2.IsValid)
			{
				list.Add(fDKreTPnZYCH9mukaF5g2);
			}
		}
		List<MongMarkPreviewItem> list2 = new List<MongMarkPreviewItem>();
		if (list.Count != 0)
		{
			List<List<fDKreTPnZYCH9mukaF5g>> list3 = new List<List<fDKreTPnZYCH9mukaF5g>>();
			foreach (fDKreTPnZYCH9mukaF5g item2 in list)
			{
				bool flag = false;
				foreach (List<fDKreTPnZYCH9mukaF5g> item3 in list3)
				{
					if (iJqUwYC5pZi(item2, item3[0]))
					{
						item3.Add(item2);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list3.Add(new List<fDKreTPnZYCH9mukaF5g> { item2 });
				}
			}
			list3 = (from g in list3
				orderby g[0].Volume descending, g[0].TypeName
				select g).ToList();
			int num = IlQUwzqw0id.StartNumber;
			{
				foreach (List<fDKreTPnZYCH9mukaF5g> item4 in list3)
				{
					int num2 = 1;
					using (List<fDKreTPnZYCH9mukaF5g>.Enumerator enumerator2 = item4.GetEnumerator())
					{
						string oldMark;
						object obj;
						fDKreTPnZYCH9mukaF5g current4;
						string text;
						for (; enumerator2.MoveNext(); oldMark = (string)obj, list2.Add(new MongMarkPreviewItem
						{
							FoundationId = current4.Instance.Id,
							ElementName = current4.Instance.Name,
							GroupName = $"Nhóm {num}",
							GroupIndex = num,
							OldMark = oldMark,
							NewMark = text,
							Volume = Math.Round(current4.Volume * 0.0283168, 2),
							TopArea = Math.Round(current4.SurfaceArea * 0.092903, 2),
							Thickness = Math.Round(current4.Thickness * 304.8, 0),
							TypeName = current4.TypeName
						}), num2++)
						{
							current4 = enumerator2.Current;
							string newValue = "";
							if (string.IsNullOrWhiteSpace(IlQUwzqw0id.LevelPrefix))
							{
								if (current4.Instance.LevelId != ElementId.InvalidElementId && e6XUwpKeSVS.GetElement(current4.Instance.LevelId) is Level level)
								{
									newValue = level.Name;
								}
							}
							else
							{
								newValue = IlQUwzqw0id.LevelPrefix;
							}
							text = IlQUwzqw0id.NameFormat.Replace("{T}", newValue).Replace("{P}", IlQUwzqw0id.Prefix).Replace("{N}", num.ToString());
							text = (text.Contains("{S}") ? text.Replace("{S}", num2.ToString()) : text.Replace("-{S}", "").Replace("{S}", ""));
							text += IlQUwzqw0id.Suffix;
							Parameter parameter = current4.Instance.get_Parameter(BuiltInParameter.DOOR_NUMBER);
							if (parameter != null)
							{
								obj = parameter.AsString();
								if (obj != null)
								{
									continue;
								}
							}
							else
							{
								obj = null;
							}
							obj = "";
						}
					}
					num++;
				}
				return list2;
			}
		}
		return list2;
	}

	private bool iJqUwYC5pZi(fDKreTPnZYCH9mukaF5g fDKreTPnZYCH9mukaF5g_0, fDKreTPnZYCH9mukaF5g fDKreTPnZYCH9mukaF5g_1)
	{
		if (!IlQUwzqw0id.GroupByType || !(fDKreTPnZYCH9mukaF5g_0.TypeId != fDKreTPnZYCH9mukaF5g_1.TypeId))
		{
			if (IlQUwzqw0id.GroupByVolume)
			{
				double num = IlQUwzqw0id.VolumeTolerance * 35.3147;
				if (Math.Abs(fDKreTPnZYCH9mukaF5g_0.Volume - fDKreTPnZYCH9mukaF5g_1.Volume) > num)
				{
					return false;
				}
			}
			if (IlQUwzqw0id.GroupByArea)
			{
				double num2 = IlQUwzqw0id.AreaTolerance * 10.7639;
				if (!(Math.Abs(fDKreTPnZYCH9mukaF5g_0.SurfaceArea - fDKreTPnZYCH9mukaF5g_1.SurfaceArea) <= num2))
				{
					return false;
				}
			}
			if (IlQUwzqw0id.GroupByThickness)
			{
				double num3 = IlQUwzqw0id.ThicknessTolerance / 304.8;
				if (!(Math.Abs(fDKreTPnZYCH9mukaF5g_0.Thickness - fDKreTPnZYCH9mukaF5g_1.Thickness) <= num3))
				{
					return false;
				}
			}
			if (IlQUwzqw0id.GroupByVolume || IlQUwzqw0id.GroupByArea)
			{
				if (fDKreTPnZYCH9mukaF5g_0.FacesCount != fDKreTPnZYCH9mukaF5g_1.FacesCount)
				{
					return false;
				}
				if (fDKreTPnZYCH9mukaF5g_0.EdgesCount != fDKreTPnZYCH9mukaF5g_1.EdgesCount)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public void mDlUwd3S5eB(IEnumerable<MongMarkPreviewItem> ienumerable_0)
	{
		using TransactionGroup transactionGroup = new TransactionGroup(e6XUwpKeSVS, "Danh So Ten Mong Group");
		transactionGroup.Start();
		using (Transaction transaction = new Transaction(e6XUwpKeSVS, "Gan Mark cho Mong"))
		{
			transaction.Start();
			foreach (MongMarkPreviewItem item in ienumerable_0)
			{
				Element element = e6XUwpKeSVS.GetElement(item.FoundationId);
				if (element != null)
				{
					Parameter parameter = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter != null && !parameter.IsReadOnly)
					{
						parameter.Set(item.NewMark);
					}
				}
			}
			transaction.Commit();
		}
		transactionGroup.Assimilate();
	}

	internal static bool Qd3JQEwvoT0J5jM5NlLP()
	{
		return OhsNXDwv4YB1ojieJqsT == null;
	}
}

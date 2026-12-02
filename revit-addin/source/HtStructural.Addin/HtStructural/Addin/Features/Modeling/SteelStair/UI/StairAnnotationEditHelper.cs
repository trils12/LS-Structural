using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelStair.Drawing;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class StairAnnotationEditHelper
{
	internal static object TFIK2HQZbioC81QPrbDs;

	public static bool N8se1Yhrkr9(StairAnnotation stairAnnotation_0)
	{
		if (stairAnnotation_0 != null)
		{
			if (stairAnnotation_0.Kind != StairAnnotationKind.SectionMark)
			{
				return stairAnnotation_0.Kind != StairAnnotationKind.Axis;
			}
			return CHne1tdZlRv(stairAnnotation_0) != null;
		}
		return false;
	}

	public static bool SZLe1diHRXb(StairAnnotation stairAnnotation_0)
	{
		if (stairAnnotation_0 == null)
		{
			return false;
		}
		return stairAnnotation_0.Kind != StairAnnotationKind.Axis;
	}

	public static void CvTe1pkv5JD(StairAnnotation stairAnnotation_0, ref double double_0, ref double double_1)
	{
		if (stairAnnotation_0 == null)
		{
			return;
		}
		if (stairAnnotation_0.Kind == StairAnnotationKind.Dimension)
		{
			if (stairAnnotation_0.Orientation == "H")
			{
				double_0 = 0.0;
				return;
			}
			if (stairAnnotation_0.Orientation == "V")
			{
				double_1 = 0.0;
				return;
			}
			double num = ampe7UoWlnW(stairAnnotation_0, double_0, double_1, out var double_2, out var double_3);
			double_0 = double_2 * num;
			double_1 = double_3 * num;
		}
		else if (stairAnnotation_0.Kind == StairAnnotationKind.Level)
		{
			double_1 = 0.0;
		}
		else if (stairAnnotation_0.Kind == StairAnnotationKind.SectionMark)
		{
			if (Math.Abs(stairAnnotation_0.X2 - stairAnnotation_0.X1) < Math.Abs(stairAnnotation_0.Y2 - stairAnnotation_0.Y1))
			{
				double_1 = 0.0;
			}
			else
			{
				double_0 = 0.0;
			}
		}
	}

	public static string CHne1tdZlRv(StairAnnotation stairAnnotation_0)
	{
		object obj;
		if (stairAnnotation_0 != null)
		{
			obj = stairAnnotation_0.Key;
			if (obj != null)
			{
				goto IL_000c;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_000c;
		IL_000c:
		string text = (string)obj;
		if (!text.StartsWith("SM|F", StringComparison.Ordinal))
		{
			if (!(text == "SM|A"))
			{
				return null;
			}
			return "XSEC|A";
		}
		return "SEC|F" + text.Substring(4);
	}

	public static double FGMe1zKOi7u(StairAnnotation stairAnnotation_0, double double_0, double double_1)
	{
		if (stairAnnotation_0 == null)
		{
			return 0.0;
		}
		if (Math.Abs(stairAnnotation_0.X2 - stairAnnotation_0.X1) < Math.Abs(stairAnnotation_0.Y2 - stairAnnotation_0.Y1))
		{
			return 0.0 - double_0;
		}
		return double_1;
	}

	public static void ycpe7VqsSsQ(StairViewEdit stairViewEdit_0, string string_0, bool bool_0)
	{
		if (stairViewEdit_0 != null && !string.IsNullOrEmpty(string_0))
		{
			if (stairViewEdit_0.HiddenCategories == null)
			{
				stairViewEdit_0.HiddenCategories = new List<string>();
			}
			stairViewEdit_0.HiddenCategories.RemoveAll((string c) => c == string_0);
			if (bool_0)
			{
				stairViewEdit_0.HiddenCategories.Add(string_0);
			}
		}
	}

	public static void U7se7njcA4Z(StairViewEdit stairViewEdit_0)
	{
		if (stairViewEdit_0 != null)
		{
			stairViewEdit_0.SectionCutOffsetMm = 0.0;
			stairViewEdit_0.SectionDepthMm = 0.0;
			AmUe7ssUgDX(stairViewEdit_0);
		}
	}

	public static void AmUe7ssUgDX(StairViewEdit stairViewEdit_0)
	{
		if (stairViewEdit_0 != null)
		{
			double? num = (stairViewEdit_0.CropMaxY = null);
			double? num3 = (stairViewEdit_0.CropMaxX = num);
			double? cropMinX = (stairViewEdit_0.CropMinY = num3);
			stairViewEdit_0.CropMinX = cropMinX;
		}
	}

	public static void nyZe7HkIajU(StairViewEdit stairViewEdit_0, double double_0, double double_1, double double_2, double double_3)
	{
		if (stairViewEdit_0 != null)
		{
			stairViewEdit_0.CropMinX = Math.Min(double_0, double_2);
			stairViewEdit_0.CropMaxX = Math.Max(double_0, double_2);
			stairViewEdit_0.CropMinY = Math.Min(double_1, double_3);
			stairViewEdit_0.CropMaxY = Math.Max(double_1, double_3);
		}
	}

	private static double ampe7UoWlnW(StairAnnotation stairAnnotation_0, double double_0, double double_1, out double double_2, out double double_3)
	{
		double num = stairAnnotation_0.X2 - stairAnnotation_0.X1;
		double num2 = stairAnnotation_0.Y2 - stairAnnotation_0.Y1;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-09)
		{
			double_2 = (0.0 - num2) / num3;
			double_3 = num / num3;
			return double_0 * double_2 + double_1 * double_3;
		}
		double_2 = 0.0;
		double_3 = 1.0;
		return double_1;
	}

	public static StairManualAnnotation gVLe7LAdKNP(StairViewEdit stairViewEdit_0, StairAnnotation stairAnnotation_0)
	{
		if (stairViewEdit_0?.Manual == null || stairAnnotation_0 == null || !stairAnnotation_0.IsManual)
		{
			return null;
		}
		return stairViewEdit_0.Manual.FirstOrDefault((StairManualAnnotation m) => string.Equals(m.Id, stairAnnotation_0.ManualId, StringComparison.Ordinal));
	}

	public static void Move(StairViewEdit edit, StairAnnotation item, double dx, double dy)
	{
		if (edit == null || !N8se1Yhrkr9(item))
		{
			return;
		}
		CvTe1pkv5JD(item, ref dx, ref dy);
		StairManualAnnotation stairManualAnnotation = gVLe7LAdKNP(edit, item);
		double double_;
		double double_2;
		if (stairManualAnnotation == null)
		{
			if (item.Kind == StairAnnotationKind.Dimension)
			{
				string key = ((!string.IsNullOrEmpty(item.GroupKey)) ? item.GroupKey : item.Key);
				StairAnnotationOverride orAdd = edit.GetOrAdd(key);
				if (!(item.Orientation == "H"))
				{
					if (!(item.Orientation == "V"))
					{
						orAdd.Dy += ampe7UoWlnW(item, dx, dy, out double_, out double_2);
					}
					else
					{
						orAdd.Dx += dx;
					}
				}
				else
				{
					orAdd.Dy += dy;
				}
			}
			else
			{
				StairAnnotationOverride orAdd2 = edit.GetOrAdd(item.Key);
				orAdd2.Dx += dx;
				if (item.Kind != StairAnnotationKind.Level)
				{
					orAdd2.Dy += dy;
				}
			}
			return;
		}
		switch (stairManualAnnotation.Kind)
		{
		case StairManualKind.DimAligned:
			stairManualAnnotation.Position += ampe7UoWlnW(item, dx, dy, out double_2, out double_);
			break;
		case StairManualKind.DimVertical:
			stairManualAnnotation.Position += dx;
			break;
		case StairManualKind.Note:
			stairManualAnnotation.X1 += dx;
			stairManualAnnotation.Y1 += dy;
			break;
		case StairManualKind.DimHorizontal:
			stairManualAnnotation.Position += dy;
			break;
		case StairManualKind.Tag:
		case StairManualKind.PartTag:
			stairManualAnnotation.X2 += dx;
			stairManualAnnotation.Y2 += dy;
			break;
		case StairManualKind.Level:
			stairManualAnnotation.X1 += dx;
			stairManualAnnotation.X2 += dx;
			break;
		}
	}

	public static void p9Ye7Ci57Wm(StairViewEdit stairViewEdit_0, StairAnnotation stairAnnotation_0)
	{
		if (stairViewEdit_0 == null || stairAnnotation_0 == null)
		{
			return;
		}
		if (stairAnnotation_0.IsManual)
		{
			stairViewEdit_0.Manual?.RemoveAll((StairManualAnnotation m) => string.Equals(m.Id, stairAnnotation_0.ManualId, StringComparison.Ordinal));
		}
		else
		{
			stairViewEdit_0.GetOrAdd(stairAnnotation_0.Key).Hidden = true;
		}
	}

	public static void Reset(StairViewEdit edit, StairAnnotation item)
	{
		if (edit?.Overrides == null || item == null || item.IsManual)
		{
			return;
		}
		edit.Overrides.RemoveAll((StairAnnotationOverride o) =>
		{
			if (string.Equals(o.Key, item.Key, StringComparison.Ordinal))
			{
				return true;
			}
			return !string.IsNullOrEmpty(item.GroupKey) && string.Equals(o.Key, item.GroupKey, StringComparison.Ordinal);
		});
	}

	public static void SetText(StairViewEdit edit, StairAnnotation item, string text)
	{
		if (edit != null && SZLe1diHRXb(item))
		{
			StairManualAnnotation stairManualAnnotation = gVLe7LAdKNP(edit, item);
			if (stairManualAnnotation == null)
			{
				edit.GetOrAdd(item.Key).Text = text ?? string.Empty;
			}
			else if (!string.IsNullOrWhiteSpace(text) || rCfe7idhN85(stairManualAnnotation.Kind))
			{
				stairManualAnnotation.Text = text ?? string.Empty;
			}
		}
	}

	private static bool rCfe7idhN85(StairManualKind stairManualKind_0)
	{
		if (stairManualKind_0 == StairManualKind.DimHorizontal || stairManualKind_0 == StairManualKind.DimVertical)
		{
			return true;
		}
		return stairManualKind_0 == StairManualKind.DimAligned;
	}

	public static void Add(StairViewEdit edit, object item)
	{
		if (edit != null && item != null)
		{
			if (edit.Manual == null)
			{
				edit.Manual = new List<StairManualAnnotation>();
			}
			edit.Manual.Add((StairManualAnnotation)item);
		}
	}

	public static void GyPe7ebrv92(StairViewEdit stairViewEdit_0)
	{
		if (stairViewEdit_0?.Overrides == null)
		{
			return;
		}
		foreach (StairAnnotationOverride @override in stairViewEdit_0.Overrides)
		{
			@override.Hidden = false;
		}
	}

	public static void JgGe7lT8pPi(StairViewEdit stairViewEdit_0)
	{
		stairViewEdit_0?.Overrides?.Clear();
	}

	public static void spEe7MajB9u(StairViewEdit stairViewEdit_0)
	{
		stairViewEdit_0?.Manual?.Clear();
	}

	public static int dJSe79TUtfM(StairViewEdit stairViewEdit_0)
	{
		int? num;
		if (stairViewEdit_0 == null)
		{
			num = null;
		}
		else
		{
			List<StairAnnotationOverride> overrides = stairViewEdit_0.Overrides;
			num = ((overrides != null) ? new int?(Enumerable.Count(overrides, (StairAnnotationOverride o) => o.Hidden)) : ((int?)null));
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}

	public static void MXee7xigXoA(List<StairViewEdit> list_0)
	{
		if (list_0 == null)
		{
			return;
		}
		foreach (StairViewEdit item in list_0)
		{
			item.Overrides?.RemoveAll((StairAnnotationOverride o) => !o.Hidden && !(Math.Abs(o.Dx) >= 1E-06) && Math.Abs(o.Dy) < 1E-06 && string.IsNullOrWhiteSpace(o.Text));
		}
		list_0.RemoveAll((StairViewEdit e) => e?.IsEmpty ?? true);
	}

	public static StairViewEdit rbIe7mO246H(List<StairViewEdit> list_0, string string_0)
	{
		StairViewEdit stairViewEdit = list_0.FirstOrDefault((StairViewEdit e) => string.Equals(e.ViewKey, string_0, StringComparison.Ordinal));
		if (stairViewEdit == null)
		{
			stairViewEdit = new StairViewEdit
			{
				ViewKey = string_0
			};
			list_0.Add(stairViewEdit);
			return stairViewEdit;
		}
		return stairViewEdit;
	}

	public static List<StairViewEdit> mJPe7jHqJac(IEnumerable<StairViewEdit> ienumerable_0)
	{
		List<StairViewEdit> list = new List<StairViewEdit>();
		if (ienumerable_0 != null)
		{
			foreach (StairViewEdit item in ienumerable_0)
			{
				if (item != null)
				{
					StairViewEdit stairViewEdit = new StairViewEdit
					{
						ViewKey = item.ViewKey,
						BlockDx = item.BlockDx,
						BlockDy = item.BlockDy,
						SectionCutOffsetMm = item.SectionCutOffsetMm,
						SectionDepthMm = item.SectionDepthMm,
						CropMinX = item.CropMinX,
						CropMinY = item.CropMinY,
						CropMaxX = item.CropMaxX,
						CropMaxY = item.CropMaxY
					};
					if (item.HiddenCategories != null)
					{
						stairViewEdit.HiddenCategories.AddRange(item.HiddenCategories);
					}
					if (item.Overrides != null)
					{
						stairViewEdit.Overrides.AddRange(item.Overrides.Select((StairAnnotationOverride o) => new StairAnnotationOverride
						{
							Key = o.Key,
							Hidden = o.Hidden,
							Dx = o.Dx,
							Dy = o.Dy,
							Text = o.Text
						}));
					}
					if (item.Manual != null)
					{
						stairViewEdit.Manual.AddRange(item.Manual.Select((StairManualAnnotation m) => new StairManualAnnotation
						{
							Id = m.Id,
							Kind = m.Kind,
							X1 = m.X1,
							Y1 = m.Y1,
							X2 = m.X2,
							Y2 = m.Y2,
							Position = m.Position,
							Text = m.Text,
							RefPartId = m.RefPartId,
							RefMark = m.RefMark
						}));
					}
					list.Add(stairViewEdit);
				}
			}
			return list;
		}
		return list;
	}

	internal static bool vRcynfQZvKRx1kI6ysfm()
	{
		return TFIK2HQZbioC81QPrbDs == null;
	}
}

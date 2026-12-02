using System;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public static class SceneBoundsHelper
{
	public const double TextWidthFactor = 0.62;

	private static object pAlQ5VQ3DojlJbP3OwXF;

	public static double Qioe8E5gwh7(object object_1, double double_0)
	{
		return (double)Math.Max(1, ((string)(object_1 ?? string.Empty)).Length) * double_0 * 0.62;
	}

	public static Rect mYSe849Owv7(string string_0)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		double num = Qioe8E5gwh7(((SceneText)(object)string_0).Text, ((SceneText)(object)string_0).Height);
		double height = ((SceneText)(object)string_0).Height;
		double num2;
		if (((SceneText)(object)string_0).Align == "LEFT")
		{
			num2 = ((SceneText)(object)string_0).X;
		}
		else
		{
			num2 = ((((SceneText)(object)string_0).Align == "RIGHT") ? (((SceneText)(object)string_0).X - num) : (((SceneText)(object)string_0).X - num / 2.0));
		}
		if (Math.Abs(((SceneText)(object)string_0).omusmaMeFcL) <= 45.0)
		{
			return new Rect(num2, ((SceneText)(object)string_0).Y - height / 2.0, num, height);
		}
		double num3;
		if (((SceneText)(object)string_0).Align == "LEFT")
		{
			num3 = ((SceneText)(object)string_0).Y;
		}
		else
		{
			num3 = ((((SceneText)(object)string_0).Align == "RIGHT") ? (((SceneText)(object)string_0).Y - num) : (((SceneText)(object)string_0).Y - num / 2.0));
		}
		return new Rect(((SceneText)(object)string_0).X - height / 2.0, num3, height, num);
	}

	public static Rect tWJe8opLORo(DrawingScene drawingScene_0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		Rect joCJiWPldfC = Rect.Empty;
		if (drawingScene_0 == null)
		{
			return joCJiWPldfC;
		}
		foreach (SceneLine line in drawingScene_0.Lines)
		{
			nD4e8ks9T7K(line.X1, line.Y1);
			nD4e8ks9T7K(line.X2, line.Y2);
		}
		foreach (ScenePolyline poly in drawingScene_0.Polys)
		{
			foreach (Point item in poly.gl8sm2foyLO)
			{
				Point current2 = item;
				nD4e8ks9T7K(current2.X, current2.Y);
			}
		}
		foreach (SceneCircle circle in drawingScene_0.Circles)
		{
			nD4e8ks9T7K(circle.CX - circle.R, circle.CY - circle.R);
			nD4e8ks9T7K(circle.CX + circle.R, circle.CY + circle.R);
		}
		foreach (SceneLeader leader in drawingScene_0.Leaders)
		{
			foreach (Point item2 in leader.gY6smd5Z7uL)
			{
				Point current4 = item2;
				nD4e8ks9T7K(current4.X, current4.Y);
			}
		}
		foreach (SceneText text in drawingScene_0.Texts)
		{
			if (!string.IsNullOrWhiteSpace(text.Text))
			{
				Rect val = mYSe849Owv7((string)(object)text);
				nD4e8ks9T7K(val.Left, val.Top);
				nD4e8ks9T7K(val.Right, val.Bottom);
			}
		}
		foreach (SceneDimension dim in drawingScene_0.Dims)
		{
			nD4e8ks9T7K(dim.X1, dim.Y1);
			nD4e8ks9T7K(dim.X2, dim.Y2);
			if (!(dim.Orientation == "V"))
			{
				if (dim.Orientation == "H")
				{
					nD4e8ks9T7K(dim.X1, dim.N0AsmoeEyRh);
					nD4e8ks9T7K(dim.X2, dim.N0AsmoeEyRh);
					continue;
				}
				double num = dim.X2 - dim.X1;
				double num2 = dim.Y2 - dim.Y1;
				double num3 = Math.Sqrt(num * num + num2 * num2);
				if (num3 > 1E-09)
				{
					double num4 = (0.0 - num2) / num3;
					double num5 = num / num3;
					nD4e8ks9T7K(dim.X1 + num4 * dim.N0AsmoeEyRh, dim.Y1 + num5 * dim.N0AsmoeEyRh);
					nD4e8ks9T7K(dim.X2 + num4 * dim.N0AsmoeEyRh, dim.Y2 + num5 * dim.N0AsmoeEyRh);
				}
			}
			else
			{
				nD4e8ks9T7K(dim.N0AsmoeEyRh, dim.Y1);
				nD4e8ks9T7K(dim.N0AsmoeEyRh, dim.Y2);
			}
		}
		return joCJiWPldfC;
		void nD4e8ks9T7K(double double_0, double double_1)
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			if (!double.IsNaN(double_0) && !double.IsNaN(double_1) && !double.IsInfinity(double_0) && !double.IsInfinity(double_1))
			{
				joCJiWPldfC.Union(new Point(double_0, double_1));
			}
		}
	}

	internal static bool KfJEZKQ3bD12uJXqL6M3()
	{
		return pAlQ5VQ3DojlJbP3OwXF == null;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public class DrawingScene
{
	[CompilerGenerated]
	private readonly List<SceneLine> DVqsjCtZmvJ = new List<SceneLine>();

	[CompilerGenerated]
	private readonly List<ScenePolyline> vXQsjiFuDvL = new List<ScenePolyline>();

	[CompilerGenerated]
	private readonly List<SceneCircle> xV0sjeSBPiC = new List<SceneCircle>();

	[CompilerGenerated]
	private readonly List<SceneText> NkvsjlkoupR = new List<SceneText>();

	[CompilerGenerated]
	private readonly List<SceneDimension> C8XsjM6i1Vv = new List<SceneDimension>();

	[CompilerGenerated]
	private readonly List<SceneLeader> E1Nsj9s9JMy = new List<SceneLeader>();

	private static object qr5X9FwCffiKuIbbiS1o;

	public List<SceneLine> Lines
	{
		[CompilerGenerated]
		get
		{
			return DVqsjCtZmvJ;
		}
	}

	public List<ScenePolyline> Polys
	{
		[CompilerGenerated]
		get
		{
			return vXQsjiFuDvL;
		}
	}

	public List<SceneCircle> Circles
	{
		[CompilerGenerated]
		get
		{
			return xV0sjeSBPiC;
		}
	}

	public List<SceneText> Texts
	{
		[CompilerGenerated]
		get
		{
			return NkvsjlkoupR;
		}
	}

	public List<SceneDimension> Dims
	{
		[CompilerGenerated]
		get
		{
			return C8XsjM6i1Vv;
		}
	}

	public List<SceneLeader> Leaders
	{
		[CompilerGenerated]
		get
		{
			return E1Nsj9s9JMy;
		}
	}

	public void w3ZsjnnNtga(string string_0)
	{
		string text = string_0 ?? "";
		foreach (SceneLine line in Lines)
		{
			if (line != null)
			{
				line.rQasmrv4r5n = text;
			}
		}
		foreach (ScenePolyline poly in Polys)
		{
			if (poly != null)
			{
				poly.pFcsmSeRDuS = text;
			}
		}
		foreach (SceneCircle circle in Circles)
		{
			if (circle != null)
			{
				circle.I07smuxNq4k = text;
			}
		}
		foreach (SceneText text2 in Texts)
		{
			if (text2 != null)
			{
				text2.qyMsmgQTnjY = text;
			}
		}
		foreach (SceneDimension dim in Dims)
		{
			if (dim != null)
			{
				dim.r9osmANMYby = text;
			}
		}
		foreach (SceneLeader leader in Leaders)
		{
			if (leader != null)
			{
				leader.fIHsmtbRwfQ = text;
			}
		}
	}

	public void RyksjsDMELH(DrawingScene drawingScene_0, string string_0 = null)
	{
		if (drawingScene_0 == null)
		{
			return;
		}
		bool flag = string_0 != null;
		foreach (SceneLine line in drawingScene_0.Lines)
		{
			if (line != null)
			{
				if (flag)
				{
					line.rQasmrv4r5n = string_0;
				}
				Lines.Add(line);
			}
		}
		foreach (ScenePolyline poly in drawingScene_0.Polys)
		{
			if (poly != null)
			{
				if (flag)
				{
					poly.pFcsmSeRDuS = string_0;
				}
				Polys.Add(poly);
			}
		}
		foreach (SceneCircle circle in drawingScene_0.Circles)
		{
			if (circle != null)
			{
				if (flag)
				{
					circle.I07smuxNq4k = string_0;
				}
				Circles.Add(circle);
			}
		}
		foreach (SceneText text in drawingScene_0.Texts)
		{
			if (text != null)
			{
				if (flag)
				{
					text.qyMsmgQTnjY = string_0;
				}
				Texts.Add(text);
			}
		}
		foreach (SceneDimension dim in drawingScene_0.Dims)
		{
			if (dim != null)
			{
				if (flag)
				{
					dim.r9osmANMYby = string_0;
				}
				Dims.Add(dim);
			}
		}
		foreach (SceneLeader leader in drawingScene_0.Leaders)
		{
			if (leader != null)
			{
				if (flag)
				{
					leader.fIHsmtbRwfQ = string_0;
				}
				Leaders.Add(leader);
			}
		}
	}

	public bool MYQsjHH8y7v(out double double_0, out double double_1, out double double_2, out double double_3)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		double pxn3cRGHFPa = double.MaxValue;
		double cgj3cDrupjn = double.MaxValue;
		double iTQ3cJ3Ab2Z = double.MinValue;
		double Fcg3cbp3Y9Q = double.MinValue;
		bool Fs33cvSLdZA = false;
		foreach (SceneLine line in Lines)
		{
			if (line != null)
			{
				bOAsjLK6Maf(line.X1, line.Y1);
				bOAsjLK6Maf(line.X2, line.Y2);
			}
		}
		foreach (ScenePolyline poly in Polys)
		{
			if (poly?.gl8sm2foyLO == null)
			{
				continue;
			}
			foreach (Point item in poly.gl8sm2foyLO)
			{
				Point current3 = item;
				bOAsjLK6Maf(current3.X, current3.Y);
			}
		}
		foreach (SceneCircle circle in Circles)
		{
			if (circle != null)
			{
				double num = Math.Abs(circle.R);
				bOAsjLK6Maf(circle.CX - num, circle.CY - num);
				bOAsjLK6Maf(circle.CX + num, circle.CY + num);
			}
		}
		foreach (SceneLeader leader in Leaders)
		{
			if (leader?.gY6smd5Z7uL == null)
			{
				continue;
			}
			foreach (Point item2 in leader.gY6smd5Z7uL)
			{
				Point current6 = item2;
				bOAsjLK6Maf(current6.X, current6.Y);
			}
		}
		foreach (SceneDimension dim in Dims)
		{
			if (dim != null)
			{
				bOAsjLK6Maf(dim.X1, dim.Y1);
				bOAsjLK6Maf(dim.X2, dim.Y2);
				double num2 = 45.0;
				if (string.Equals(dim.Orientation, "V", StringComparison.OrdinalIgnoreCase))
				{
					double num3 = 0.5 * (dim.X1 + dim.X2);
					double num4 = ((dim.N0AsmoeEyRh > num3) ? num2 : (0.0 - num2));
					bOAsjLK6Maf(dim.N0AsmoeEyRh, dim.Y1);
					bOAsjLK6Maf(dim.N0AsmoeEyRh + num4, dim.Y2);
				}
				else
				{
					double num5 = 0.5 * (dim.Y1 + dim.Y2);
					double num6 = ((dim.N0AsmoeEyRh < num5) ? (0.0 - num2) : num2);
					bOAsjLK6Maf(dim.X1, dim.N0AsmoeEyRh);
					bOAsjLK6Maf(dim.X2, dim.N0AsmoeEyRh + num6);
				}
			}
		}
		foreach (SceneText text in Texts)
		{
			if (text == null)
			{
				continue;
			}
			double num7 = Math.Max(1.0, text.Height);
			double num8 = (double)(text.Text ?? "").Length * num7 * 0.58;
			double num9 = ((!text.Underline) ? 0.0 : (0.35 * num7));
			if (Math.Abs(text.omusmaMeFcL) <= 45.0 || !(Math.Abs(text.omusmaMeFcL) < 135.0))
			{
				double x = text.X;
				double x2 = text.X;
				if (string.Equals(text.Align, "CENTER", StringComparison.OrdinalIgnoreCase))
				{
					x = text.X - 0.52 * num8;
					x2 = text.X + 0.52 * num8;
				}
				else if (!string.Equals(text.Align, "RIGHT", StringComparison.OrdinalIgnoreCase))
				{
					x = text.X - 0.25 * num7;
					x2 = text.X + num8;
				}
				else
				{
					x = text.X - num8;
					x2 = text.X + 0.25 * num7;
				}
				bOAsjLK6Maf(x, text.Y - 0.65 * num7 - num9);
				bOAsjLK6Maf(x2, text.Y + 0.65 * num7);
			}
			else
			{
				bOAsjLK6Maf(text.X - 0.65 * num7, text.Y - 0.52 * num8);
				bOAsjLK6Maf(text.X + 0.65 * num7, text.Y + 0.52 * num8);
			}
		}
		if (!Fs33cvSLdZA || iTQ3cJ3Ab2Z <= pxn3cRGHFPa || Fcg3cbp3Y9Q <= cgj3cDrupjn)
		{
			double_0 = 0.0;
			double_1 = 0.0;
			double_2 = 0.0;
			double_3 = 0.0;
			return false;
		}
		double_0 = pxn3cRGHFPa;
		double_1 = cgj3cDrupjn;
		double_2 = iTQ3cJ3Ab2Z;
		double_3 = Fcg3cbp3Y9Q;
		return true;
		void bOAsjLK6Maf(double num10, double num11)
		{
			if (!double.IsNaN(num10) && !double.IsInfinity(num10) && !double.IsNaN(num11) && !double.IsInfinity(num11))
			{
				if (!(num10 >= pxn3cRGHFPa))
				{
					pxn3cRGHFPa = num10;
				}
				if (!(num10 <= iTQ3cJ3Ab2Z))
				{
					iTQ3cJ3Ab2Z = num10;
				}
				if (!(num11 >= cgj3cDrupjn))
				{
					cgj3cDrupjn = num11;
				}
				if (num11 > Fcg3cbp3Y9Q)
				{
					Fcg3cbp3Y9Q = num11;
				}
				Fs33cvSLdZA = true;
			}
		}
	}

	public Rect IRfsjULxh4C(double double_0, double double_1 = 2.2, string string_0 = "HT_net manh")
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (MYQsjHH8y7v(out var double_2, out var double_3, out var double_4, out var double_5))
		{
			double num = Math.Max(15.0, double_1 * Math.Max(1.0, double_0));
			double num2 = double_2 - num;
			double num3 = double_3 - num;
			double num4 = double_4 + num;
			double num5 = double_5 + num;
			Polys.Add(new ScenePolyline
			{
				kjdsmf7ri0R = true,
				Layer = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0 : "HT_net manh"),
				JSxsmINC5fp = "DASHED",
				Symbol = true,
				gl8sm2foyLO = new List<Point>
				{
					new Point(num2, num3),
					new Point(num4, num3),
					new Point(num4, num5),
					new Point(num2, num5)
				}
			});
			return new Rect(new Point(num2, num3), new Point(num4, num5));
		}
		return Rect.Empty;
	}

	internal static bool BMrfH0wCI9Ee1eEyVTRX()
	{
		return qr5X9FwCffiKuIbbiS1o == null;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class PlatePart : PartBase
{
	private PartPlane _plane;

	private double _depth;

	private double _thickness = 10.0;

	private ThicknessSide _side = ThicknessSide.Center;

	private string _material = "CCT38";

	private static object mVrY4lr9FIcGDpRhruql;

	public override PartKind Kind => PartKind.Plate;

	public override string KindLabel => "Bản mã";

	public override string DisplayText => $"{KindLabel}  {Name}  [PL{Thickness:0.#} - {Plane}]";

	public PartPlane Plane
	{
		get
		{
			return _plane;
		}
		set
		{
			Set(ref _plane, value, "Plane");
		}
	}

	public double Depth
	{
		get
		{
			return _depth;
		}
		set
		{
			Set(ref _depth, value, "Depth");
		}
	}

	public double Thickness
	{
		get
		{
			return _thickness;
		}
		set
		{
			Set(ref _thickness, value, "Thickness");
		}
	}

	public ThicknessSide Side
	{
		get
		{
			return _side;
		}
		set
		{
			Set(ref _side, value, "Side");
		}
	}

	public string Material
	{
		get
		{
			return _material;
		}
		set
		{
			Set(ref _material, value, "Material");
		}
	}

	public List<V2> Outline { get; set; } = new List<V2>();

	[JsonIgnore]
	public List<V2> ShopOutline { get; set; } = new List<V2>();

	[JsonIgnore]
	public double SpanU
	{
		get
		{
			if (Outline.Count > 0)
			{
				return Math.Round(Outline.Max((V2 p) => p.X) - Outline.Min((V2 p) => p.X), 1);
			}
			return 0.0;
		}
		set
		{
			if (Outline.Count < 3 || !(value > 1.0))
			{
				return;
			}
			double num = Outline.Min((V2 p) => p.X);
			double num2 = Outline.Max((V2 p) => p.X);
			double num3 = num2 - num;
			if (num3 >= 0.0001 && Math.Abs(value - num3) >= 0.01)
			{
				double num4;
				if (!(num >= -0.001) && !(num2 <= 0.001))
				{
					num4 = 0.5 * (num + num2);
				}
				else
				{
					num4 = ((!(Math.Abs(num) <= Math.Abs(num2))) ? num2 : num);
				}
				double num5 = value / num3;
				for (int num6 = 0; num6 < Outline.Count; num6++)
				{
					double x = Math.Round(num4 + (Outline[num6].X - num4) * num5, 2);
					Outline[num6] = new V2(x, Outline[num6].Y);
				}
				NotifyGeometryChanged();
			}
		}
	}

	[JsonIgnore]
	public double SpanV
	{
		get
		{
			if (Outline.Count > 0)
			{
				return Math.Round(Outline.Max((V2 p) => p.Y) - Outline.Min((V2 p) => p.Y), 1);
			}
			return 0.0;
		}
		set
		{
			if (Outline.Count < 3 || !(value > 1.0))
			{
				return;
			}
			double num = Outline.Min((V2 p) => p.Y);
			double num2 = Outline.Max((V2 p) => p.Y);
			double num3 = num2 - num;
			if (!(num3 < 0.0001) && Math.Abs(value - num3) >= 0.01)
			{
				double num4;
				if (num < -0.001 && !(num2 <= 0.001))
				{
					num4 = 0.5 * (num + num2);
				}
				else
				{
					num4 = ((Math.Abs(num) > Math.Abs(num2)) ? num2 : num);
				}
				double num5 = value / num3;
				for (int num6 = 0; num6 < Outline.Count; num6++)
				{
					double y = Math.Round(num4 + (Outline[num6].Y - num4) * num5, 2);
					Outline[num6] = new V2(Outline[num6].X, y);
				}
				NotifyGeometryChanged();
			}
		}
	}

	[JsonIgnore]
	public string VerticesText
	{
		get
		{
			return string.Join("; ", Outline.Select((V2 p) => string.Format(CultureInfo.InvariantCulture, "{0:0.#},{1:0.#}", p.X, p.Y)));
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return;
			}
			List<V2> list = new List<V2>();
			string[] array = value.Split(new char[3] { ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Trim().Split(new char[2] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length >= 2 && double.TryParse(array2[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && double.TryParse(array2[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
				{
					list.Add(new V2(result, result2));
				}
			}
			if (list.Count >= 3 && Math.Abs(Polygon2DUtils.n5STJxCdkEP(list)) > 1.0)
			{
				Outline = Polygon2DUtils.P6FTJmIlNxC(list);
				NotifyGeometryChanged();
			}
		}
	}

	public void SetEdgeLength(int edgeIndex, double newLen)
	{
		int count = Outline.Count;
		if (count < 3 || edgeIndex < 0 || edgeIndex >= count || !(newLen > 1.0))
		{
			return;
		}
		int num = (edgeIndex + 1) % count;
		V2 v = Outline[edgeIndex];
		V2 v2 = Outline[num];
		double length = (v2 - v).Length;
		if (length < 0.0001)
		{
			return;
		}
		V2 v3 = (v2 - v) * (1.0 / length);
		if (count == 4)
		{
			int index = (edgeIndex + count - 1) % count;
			int index2 = (num + 1) % count;
			V2 b = (v - Outline[index]).Normalize();
			V2 b2 = (Outline[index2] - v2).Normalize();
			if (Math.Abs(V2.Dot(v3, b)) < 0.05 && Math.Abs(V2.Dot(v3, b2)) < 0.05)
			{
				V2 v4 = v3 * (newLen - length);
				Outline[num] = new V2(Math.Round(v2.X + v4.X, 2), Math.Round(v2.Y + v4.Y, 2));
				Outline[index2] = new V2(Math.Round(Outline[index2].X + v4.X, 2), Math.Round(Outline[index2].Y + v4.Y, 2));
				NotifyGeometryChanged();
				return;
			}
		}
		int index3 = (edgeIndex + count - 1) % count;
		int index4 = (num + 1) % count;
		double num2 = Math.Abs(V2.Dot((v - Outline[index3]).Normalize(), v3));
		if (!(Math.Abs(V2.Dot(v3, (Outline[index4] - v2).Normalize())) < 0.15) || num2 < 0.15)
		{
			V2 v5 = v + v3 * newLen;
			Outline[num] = new V2(Math.Round(v5.X, 2), Math.Round(v5.Y, 2));
		}
		else
		{
			V2 v6 = v2 - v3 * newLen;
			Outline[edgeIndex] = new V2(Math.Round(v6.X, 2), Math.Round(v6.Y, 2));
		}
		NotifyGeometryChanged();
	}

	public int InsertVertexOnEdge(int edgeIndex = -1)
	{
		int count = Outline.Count;
		if (count >= 3)
		{
			if (edgeIndex < 0 || edgeIndex >= count)
			{
				double num = -1.0;
				edgeIndex = 0;
				for (int i = 0; i < count; i++)
				{
					double length = (Outline[(i + 1) % count] - Outline[i]).Length;
					if (!(length <= num))
					{
						num = length;
						edgeIndex = i;
					}
				}
			}
			V2 v = Outline[edgeIndex];
			V2 v2 = Outline[(edgeIndex + 1) % count];
			V2 item = new V2(Math.Round(0.5 * (v.X + v2.X), 2), Math.Round(0.5 * (v.Y + v2.Y), 2));
			int num2 = edgeIndex + 1;
			Outline.Insert(num2, item);
			NotifyGeometryChanged();
			return num2;
		}
		return -1;
	}

	public bool DeleteVertexAt(int vertexIndex = -1)
	{
		int count = Outline.Count;
		if (count > 3)
		{
			if (vertexIndex < 0 || vertexIndex >= count)
			{
				double num = -2.0;
				vertexIndex = count - 1;
				for (int i = 0; i < count; i++)
				{
					V2 v = Outline[(i + count - 1) % count];
					V2 v2 = Outline[i];
					V2 v3 = Outline[(i + 1) % count];
					double num2 = V2.Dot((v2 - v).Normalize(), (v3 - v2).Normalize());
					if (!(num2 <= num))
					{
						num = num2;
						vertexIndex = i;
					}
				}
			}
			Outline.RemoveAt(vertexIndex);
			NotifyGeometryChanged();
			return true;
		}
		return false;
	}

	public bool ChamferVertex(int vertexIndex, double dx, double dy)
	{
		int count = Outline.Count;
		if (count < 3 || vertexIndex < 0 || vertexIndex >= count || dx <= 0.5 || !(dy > 0.5))
		{
			return false;
		}
		int index = (vertexIndex + count - 1) % count;
		int index2 = (vertexIndex + 1) % count;
		V2 v = Outline[index];
		V2 v2 = Outline[vertexIndex];
		V2 v3 = Outline[index2];
		double length = (v - v2).Length;
		double length2 = (v3 - v2).Length;
		if (!(length <= dx + 2.0) && length2 > dy + 2.0)
		{
			V2 v4 = (v - v2) * (1.0 / length);
			V2 v5 = (v3 - v2) * (1.0 / length2);
			V2 value = new V2(Math.Round(v2.X + v4.X * dx, 2), Math.Round(v2.Y + v4.Y * dx, 2));
			V2 item = new V2(Math.Round(v2.X + v5.X * dy, 2), Math.Round(v2.Y + v5.Y * dy, 2));
			Outline[vertexIndex] = value;
			Outline.Insert(vertexIndex + 1, item);
			NotifyGeometryChanged();
			return true;
		}
		return false;
	}

	public bool ToggleWebCopeChamfers(double cope = 15.0)
	{
		if (Outline.Count >= 3)
		{
			double num = Outline.Min((V2 p) => p.X);
			double num2 = Outline.Max((V2 p) => p.X);
			double num3 = Outline.Min((V2 p) => p.Y);
			double num4 = Outline.Max((V2 p) => p.Y);
			if (!(num2 - num >= cope * 2.2) || !(num4 - num3 >= cope * 2.2))
			{
				return false;
			}
			if (Outline.Count <= 4)
			{
				if (!(Math.Abs(num) >= Math.Abs(num2)) && num >= -2.0 && num2 > num + cope * 2.2)
				{
					Outline = new List<V2>
					{
						new V2(Math.Round(num + cope, 2), num3),
						new V2(num2, num3),
						new V2(num2, num4),
						new V2(Math.Round(num + cope, 2), num4),
						new V2(num, Math.Round(num4 - cope, 2)),
						new V2(num, Math.Round(num3 + cope, 2))
					};
				}
				else if (!(Math.Abs(num2) < Math.Abs(num)) || !(num2 <= 2.0) || !(num2 > num + cope * 2.2))
				{
					Outline = new List<V2>
					{
						new V2(Math.Round(num + cope, 2), num3),
						new V2(Math.Round(num2 - cope, 2), num3),
						new V2(num2, Math.Round(num3 + cope, 2)),
						new V2(num2, Math.Round(num4 - cope, 2)),
						new V2(Math.Round(num2 - cope, 2), num4),
						new V2(Math.Round(num + cope, 2), num4),
						new V2(num, Math.Round(num4 - cope, 2)),
						new V2(num, Math.Round(num3 + cope, 2))
					};
				}
				else
				{
					Outline = new List<V2>
					{
						new V2(num, num3),
						new V2(Math.Round(num2 - cope, 2), num3),
						new V2(num2, Math.Round(num3 + cope, 2)),
						new V2(num2, Math.Round(num4 - cope, 2)),
						new V2(Math.Round(num2 - cope, 2), num4),
						new V2(num, num4)
					};
				}
				NotifyGeometryChanged();
				return true;
			}
			Outline = new List<V2>
			{
				new V2(num, num3),
				new V2(num2, num3),
				new V2(num2, num4),
				new V2(num, num4)
			};
			NotifyGeometryChanged();
			return true;
		}
		return false;
	}

	public void RotateInPlane(double angleDeg = 90.0)
	{
		if (Outline.Count >= 3)
		{
			double num = 0.5 * (Outline.Min((V2 p) => p.X) + Outline.Max((V2 p) => p.X));
			double num2 = 0.5 * (Outline.Min((V2 p) => p.Y) + Outline.Max((V2 p) => p.Y));
			double num3 = angleDeg * Math.PI / 180.0;
			double num4 = Math.Cos(num3);
			double num5 = Math.Sin(num3);
			for (int num6 = 0; num6 < Outline.Count; num6++)
			{
				double num7 = Outline[num6].X - num;
				double num8 = Outline[num6].Y - num2;
				Outline[num6] = new V2(Math.Round(num + num7 * num4 - num8 * num5, 2), Math.Round(num2 + num7 * num5 + num8 * num4, 2));
			}
			Outline = Polygon2DUtils.P6FTJmIlNxC(Outline);
			NotifyGeometryChanged();
		}
	}

	public override void NotifyGeometryChanged()
	{
		base.NotifyGeometryChanged();
		OnPropertyChanged("SpanU");
		OnPropertyChanged("SpanV");
		OnPropertyChanged("VerticesText");
	}

	public override PartBase CloneWithNewName(string newName)
	{
		return new PlatePart
		{
			Name = newName,
			Plane = Plane,
			Depth = Depth,
			Thickness = Thickness,
			Side = Side,
			Material = Material,
			Outline = Outline.Select((V2 p) => new V2(p.X, p.Y)).ToList()
		};
	}

	public override void Translate(V3 deltaMm)
	{
		double num = V3.Dot(deltaMm, PartPlaneHelper.yRxTZtIs2jy(Plane));
		double num2 = V3.Dot(deltaMm, PartPlaneHelper.hgkTZzDFgQu(Plane));
		double num3 = V3.Dot(deltaMm, PartPlaneHelper.bT8TZpUt0cK(Plane));
		Depth = Math.Round(Depth + num3, 2);
		for (int i = 0; i < Outline.Count; i++)
		{
			Outline[i] = new V2(Math.Round(Outline[i].X + num, 2), Math.Round(Outline[i].Y + num2, 2));
		}
		NotifyGeometryChanged();
	}

	public override void Mirror(int axis)
	{
		double num = V3.Dot(PartBase.MirrorV3(PartPlaneHelper.yRxTZtIs2jy(Plane), axis), PartPlaneHelper.yRxTZtIs2jy(Plane));
		double num2 = V3.Dot(PartBase.MirrorV3(PartPlaneHelper.hgkTZzDFgQu(Plane), axis), PartPlaneHelper.hgkTZzDFgQu(Plane));
		if (!(V3.Dot(PartBase.MirrorV3(PartPlaneHelper.bT8TZpUt0cK(Plane), axis), PartPlaneHelper.bT8TZpUt0cK(Plane)) >= 0.0))
		{
			Depth = 0.0 - Depth;
			if (Side != ThicknessSide.Positive)
			{
				if (Side == ThicknessSide.Negative)
				{
					Side = ThicknessSide.Positive;
				}
			}
			else
			{
				Side = ThicknessSide.Negative;
			}
		}
		if (!(num >= 0.0) || num2 < 0.0)
		{
			for (int i = 0; i < Outline.Count; i++)
			{
				Outline[i] = new V2(Outline[i].X * num, Outline[i].Y * num2);
			}
			Outline = Polygon2DUtils.P6FTJmIlNxC(Outline);
		}
		NotifyGeometryChanged();
	}

	internal static bool wvrGKyr9Y1gqqNDNpTia()
	{
		return mVrY4lr9FIcGDpRhruql == null;
	}
}

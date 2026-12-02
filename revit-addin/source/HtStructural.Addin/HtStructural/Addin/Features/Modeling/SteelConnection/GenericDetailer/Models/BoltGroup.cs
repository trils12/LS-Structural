using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class BoltGroup : PartBase
{
	private PartPlane _plane = PartPlane.YZ;

	private double _depth;

	private double _diameter = 20.0;

	private string _grade = "8.8";

	private ThicknessSide _headSide = ThicknessSide.Negative;

	private double _originU;

	private double _originV;

	private string _distUSpec = "100";

	private string _distVSpec = "120";

	private BoltKind _boltType;

	private bool _isAnchorBolt;

	private double _anchorEmbedLength = 350.0;

	private double _anchorHookLength = 90.0;

	private bool _syncingSpec;

	internal static object Q3S264r9piLy7G4yJll0;

	public override PartKind Kind => PartKind.Bolt;

	public override string KindLabel
	{
		get
		{
			if (_boltType == BoltKind.Ramset)
			{
				return "BL Ramset";
			}
			if (!_isAnchorBolt)
			{
				return "Bu lông";
			}
			return "BL neo";
		}
	}

	public override string DisplayText
	{
		get
		{
			if (_boltType == BoltKind.Ramset)
			{
				return $"{KindLabel}  {Name}  [{Points.Count}xM{Diameter:0}x{AnchorEmbedLength:0}]";
			}
			if (!_isAnchorBolt)
			{
				return $"{KindLabel}  {Name}  [{Points.Count}xM{Diameter:0} - {Grade}]";
			}
			return $"{KindLabel}  {Name}  [{Points.Count}xM{Diameter:0} - L={AnchorEmbedLength:0}]";
		}
	}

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

	public double Diameter
	{
		get
		{
			return _diameter;
		}
		set
		{
			Set(ref _diameter, value, "Diameter");
		}
	}

	public string Grade
	{
		get
		{
			return _grade;
		}
		set
		{
			Set(ref _grade, value, "Grade");
		}
	}

	public ThicknessSide HeadSide
	{
		get
		{
			return _headSide;
		}
		set
		{
			Set(ref _headSide, value, "HeadSide");
		}
	}

	public BoltKind BoltType
	{
		get
		{
			return _boltType;
		}
		set
		{
			if (!Set(ref _boltType, value, "BoltType"))
			{
				return;
			}
			_isAnchorBolt = value != BoltKind.Standard;
			if (value != BoltKind.Ramset)
			{
				if (value == BoltKind.AnchorL && _anchorHookLength < 10.0)
				{
					_anchorHookLength = Math.Max(70.0, Math.Round(3.5 * _diameter / 5.0) * 5.0);
					OnPropertyChanged("AnchorHookLength");
				}
			}
			else
			{
				if (_anchorEmbedLength > 260.0)
				{
					_anchorEmbedLength = Math.Max(140.0, Math.Round(9.0 * _diameter / 10.0) * 10.0);
				}
				OnPropertyChanged("AnchorEmbedLength");
			}
			OnPropertyChanged("IsAnchorBolt");
			OnPropertyChanged("IsRamsetBolt");
			OnPropertyChanged("IsAnchorOrRamset");
			OnPropertyChanged("KindLabel");
			OnPropertyChanged("DisplayText");
			NotifyGeometryChanged();
		}
	}

	public bool IsAnchorBolt
	{
		get
		{
			return _isAnchorBolt;
		}
		set
		{
			if (Set(ref _isAnchorBolt, value, "IsAnchorBolt"))
			{
				if (value && _boltType == BoltKind.Standard)
				{
					_boltType = BoltKind.AnchorL;
				}
				else if (!value && _boltType != BoltKind.Standard)
				{
					_boltType = BoltKind.Standard;
				}
				OnPropertyChanged("BoltType");
				OnPropertyChanged("IsRamsetBolt");
				OnPropertyChanged("IsAnchorOrRamset");
				OnPropertyChanged("KindLabel");
				OnPropertyChanged("DisplayText");
				NotifyGeometryChanged();
			}
		}
	}

	[JsonIgnore]
	public bool IsRamsetBolt => _boltType == BoltKind.Ramset;

	[JsonIgnore]
	public bool IsAnchorOrRamset
	{
		get
		{
			if (_isAnchorBolt)
			{
				return true;
			}
			return _boltType != BoltKind.Standard;
		}
	}

	public double AnchorEmbedLength
	{
		get
		{
			return _anchorEmbedLength;
		}
		set
		{
			if (Set(ref _anchorEmbedLength, Math.Max(50.0, value), "AnchorEmbedLength"))
			{
				NotifyGeometryChanged();
			}
		}
	}

	public double AnchorHookLength
	{
		get
		{
			return _anchorHookLength;
		}
		set
		{
			if (Set(ref _anchorHookLength, Math.Max(0.0, value), "AnchorHookLength"))
			{
				NotifyGeometryChanged();
			}
		}
	}

	[JsonIgnore]
	public double OriginU
	{
		get
		{
			return _originU;
		}
		set
		{
			if (Set(ref _originU, value, "OriginU") && !_syncingSpec)
			{
				RebuildGridPoints();
			}
		}
	}

	[JsonIgnore]
	public double OriginV
	{
		get
		{
			return _originV;
		}
		set
		{
			if (Set(ref _originV, value, "OriginV") && !_syncingSpec)
			{
				RebuildGridPoints();
			}
		}
	}

	[JsonIgnore]
	public string DistUSpec
	{
		get
		{
			return _distUSpec;
		}
		set
		{
			if (Set(ref _distUSpec, value ?? "0", "DistUSpec") && !_syncingSpec)
			{
				RebuildGridPoints();
			}
		}
	}

	[JsonIgnore]
	public string DistVSpec
	{
		get
		{
			return _distVSpec;
		}
		set
		{
			if (Set(ref _distVSpec, value ?? "0", "DistVSpec") && !_syncingSpec)
			{
				RebuildGridPoints();
			}
		}
	}

	public List<V2> Points { get; set; } = new List<V2>();

	[JsonIgnore]
	public V3? CustomAxis3D { get; set; }

	[JsonIgnore]
	public List<V3>? CustomCenters3D { get; set; }

	public V3 EffectiveAxis3D()
	{
		if (!CustomAxis3D.HasValue || !(CustomAxis3D.Value.Length > 0.0001))
		{
			return PartPlaneHelper.bT8TZpUt0cK(_plane);
		}
		return CustomAxis3D.Value.Normalize();
	}

	public V3 EffectiveCenter3D(int index)
	{
		if (CustomCenters3D == null || index < 0 || index >= CustomCenters3D.Count)
		{
			if (index < 0 || index >= Points.Count)
			{
				return PartPlaneHelper.bT8TZpUt0cK(_plane) * _depth;
			}
			return PartPlaneHelper.CspTPVf2uGx(_plane, Points[index], _depth);
		}
		return CustomCenters3D[index];
	}

	public static List<double> ParseTeklaSpacing(string? spec)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(spec))
		{
			string[] array = spec.Split(new char[4] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				int num = text.IndexOfAny(new char[3] { '*', 'x', 'X' });
				int result2;
				double result3;
				if (num <= 0 || num >= text.Length - 1)
				{
					if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && Math.Abs(result) > 0.001)
					{
						list.Add(Math.Abs(result));
					}
				}
				else if (int.TryParse(text.Substring(0, num), out result2) && double.TryParse(text.Substring(num + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out result3) && result2 > 0 && result2 <= 50 && Math.Abs(result3) > 0.001)
				{
					for (int j = 0; j < result2; j++)
					{
						list.Add(Math.Abs(result3));
					}
				}
			}
		}
		if (list.Count != 0)
		{
			double num2 = list.Sum();
			List<double> list2 = new List<double>(list.Count + 1);
			double num3 = -0.5 * num2;
			list2.Add(Math.Round(num3, 2));
			{
				foreach (double item in list)
				{
					num3 += item;
					list2.Add(Math.Round(num3, 2));
				}
				return list2;
			}
		}
		return new List<double> { 0.0 };
	}

	public static string FormatTeklaSpacing(IList<double> sortedCoords)
	{
		if (sortedCoords == null || sortedCoords.Count <= 1)
		{
			return "0";
		}
		List<double> kluhZLBMwq3 = new List<double>();
		for (int i = 0; i + 1 < sortedCoords.Count; i++)
		{
			double num = Math.Round(sortedCoords[i + 1] - sortedCoords[i], 1);
			if (!(num <= 0.1))
			{
				kluhZLBMwq3.Add(num);
			}
		}
		if (kluhZLBMwq3.Count != 0)
		{
			if (kluhZLBMwq3.Count <= 1 || !kluhZLBMwq3.All((double x) => Math.Abs(x - kluhZLBMwq3[0]) < 0.2))
			{
				return string.Join(" ", kluhZLBMwq3.Select((double x) => x.ToString("0.#", CultureInfo.InvariantCulture)));
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}*{1:0.#}", kluhZLBMwq3.Count, kluhZLBMwq3[0]);
		}
		return "0";
	}

	public void RebuildGridPoints()
	{
		List<double> list = ParseTeklaSpacing(_distUSpec);
		List<double> list2 = ParseTeklaSpacing(_distVSpec);
		Points.Clear();
		foreach (double item in list2)
		{
			foreach (double item2 in list)
			{
				Points.Add(new V2(Math.Round(_originU + item2, 2), Math.Round(_originV + item, 2)));
			}
		}
		NotifyGeometryChanged();
	}

	public void SyncSpecFromPoints()
	{
		if (Points.Count == 0)
		{
			return;
		}
		_syncingSpec = true;
		try
		{
			List<double> list = (from x in Points.Select((V2 p) => Math.Round(p.X, 1)).Distinct()
				orderby x
				select x).ToList();
			List<double> list2 = (from x in Points.Select((V2 p) => Math.Round(p.Y, 1)).Distinct()
				orderby x
				select x).ToList();
			_originU = Math.Round(0.5 * (list.First() + list.Last()), 1);
			_originV = Math.Round(0.5 * (list2.First() + list2.Last()), 1);
			_distUSpec = FormatTeklaSpacing(list);
			_distVSpec = FormatTeklaSpacing(list2);
			OnPropertyChanged("OriginU");
			OnPropertyChanged("OriginV");
			OnPropertyChanged("DistUSpec");
			OnPropertyChanged("DistVSpec");
		}
		finally
		{
			_syncingSpec = false;
		}
	}

	public override void NotifyGeometryChanged()
	{
		base.NotifyGeometryChanged();
		OnPropertyChanged("DisplayText");
	}

	public override PartBase CloneWithNewName(string newName)
	{
		BoltGroup boltGroup = new BoltGroup();
		boltGroup.Name = newName;
		boltGroup.Plane = Plane;
		boltGroup.Depth = Depth;
		boltGroup.Diameter = Diameter;
		boltGroup.Grade = Grade;
		boltGroup.HeadSide = HeadSide;
		boltGroup.BoltType = BoltType;
		boltGroup.IsAnchorBolt = IsAnchorBolt;
		boltGroup.AnchorEmbedLength = AnchorEmbedLength;
		boltGroup.AnchorHookLength = AnchorHookLength;
		boltGroup.Points = Points.Select((V2 p) => new V2(p.X, p.Y)).ToList();
		boltGroup.SyncSpecFromPoints();
		return boltGroup;
	}

	public override void Translate(V3 deltaMm)
	{
		double num = V3.Dot(deltaMm, PartPlaneHelper.yRxTZtIs2jy(Plane));
		double num2 = V3.Dot(deltaMm, PartPlaneHelper.hgkTZzDFgQu(Plane));
		double num3 = V3.Dot(deltaMm, PartPlaneHelper.bT8TZpUt0cK(Plane));
		Depth = Math.Round(Depth + num3, 2);
		for (int i = 0; i < Points.Count; i++)
		{
			Points[i] = new V2(Math.Round(Points[i].X + num, 2), Math.Round(Points[i].Y + num2, 2));
		}
		SyncSpecFromPoints();
		NotifyGeometryChanged();
	}

	public override void Mirror(int axis)
	{
		double num = V3.Dot(PartBase.MirrorV3(PartPlaneHelper.yRxTZtIs2jy(Plane), axis), PartPlaneHelper.yRxTZtIs2jy(Plane));
		double num2 = V3.Dot(PartBase.MirrorV3(PartPlaneHelper.hgkTZzDFgQu(Plane), axis), PartPlaneHelper.hgkTZzDFgQu(Plane));
		if (!(V3.Dot(PartBase.MirrorV3(PartPlaneHelper.bT8TZpUt0cK(Plane), axis), PartPlaneHelper.bT8TZpUt0cK(Plane)) >= 0.0))
		{
			Depth = 0.0 - Depth;
			if (HeadSide == ThicknessSide.Positive)
			{
				HeadSide = ThicknessSide.Negative;
			}
			else if (HeadSide == ThicknessSide.Negative)
			{
				HeadSide = ThicknessSide.Positive;
			}
		}
		if (!(num >= 0.0) || num2 < 0.0)
		{
			for (int i = 0; i < Points.Count; i++)
			{
				Points[i] = new V2(Points[i].X * num, Points[i].Y * num2);
			}
		}
		SyncSpecFromPoints();
		NotifyGeometryChanged();
	}

	internal static bool P0GeMMr9tErI3EUr9Nw8()
	{
		return Q3S264r9piLy7G4yJll0 == null;
	}
}

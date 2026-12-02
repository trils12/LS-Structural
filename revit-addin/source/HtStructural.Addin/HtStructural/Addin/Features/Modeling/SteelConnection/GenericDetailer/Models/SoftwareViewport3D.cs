using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.UI;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class SoftwareViewport3D : Border
{
	[CompilerGenerated]
	private Action<string>? HQSTMLJybk3;

	[CompilerGenerated]
	private Action<string, V3, V3, bool>? s73TMCIh88G;

	private CanvasTool GbJTMi08osU;

	private readonly Viewport3D J6mTMejrjFQ = new Viewport3D();

	private readonly OrthographicCamera SUkTMlpZRZH = new OrthographicCamera();

	private readonly ModelVisual3D wvbTMMTMIst = new ModelVisual3D();

	private readonly ModelVisual3D SWATM9NMDsT = new ModelVisual3D();

	private readonly Dictionary<GeometryModel3D, string> zkHTMxSsiiL = new Dictionary<GeometryModel3D, string>();

	private List<PartSolid> RR5TMmXneAW = new List<PartSolid>();

	private string bHNTMja67gx = string.Empty;

	private readonly HashSet<string> r9nTMNxDq3V = new HashSet<string>();

	private V3 uHoTMc0o52o = V3.Zero;

	private double OxwTMTunfoG = -60.0;

	private double BssTM350OjD = 25.0;

	private double V8VTMZYKpBQ = 2000.0;

	private bool EWsTMPVP85n;

	private Point E4qTMRV8uF4;

	private Point gVQTMJEHJxa;

	private bool KLJTMDK5O4Q;

	private bool J75TMbMV7Ul;

	private bool jTKTMv0pBZS;

	private static readonly Dictionary<string, Material> v4ZTMBG0vsB;

	private static object J0SBTSrlSZ3is32Givfg;

	public CanvasTool Tool
	{
		get
		{
			return GbJTMi08osU;
		}
		set
		{
			if (GbJTMi08osU != value)
			{
				GbJTMi08osU = value;
				if (GbJTMi08osU != CanvasTool.Weld)
				{
					njKTMnreYRg();
				}
			}
		}
	}

	public double Yaw => OxwTMTunfoG;

	public double Pitch => BssTM350OjD;

	public event Action<string>? PartPicked
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = HQSTMLJybk3;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref HQSTMLJybk3, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = HQSTMLJybk3;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref HQSTMLJybk3, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string, V3, V3, bool>? WeldClick3D
	{
		[CompilerGenerated]
		add
		{
			Action<string, V3, V3, bool> action = s73TMCIh88G;
			Action<string, V3, V3, bool> action2;
			do
			{
				action2 = action;
				Action<string, V3, V3, bool> value2 = (Action<string, V3, V3, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref s73TMCIh88G, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, V3, V3, bool> action = s73TMCIh88G;
			Action<string, V3, V3, bool> action2;
			do
			{
				action2 = action;
				Action<string, V3, V3, bool> value2 = (Action<string, V3, V3, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref s73TMCIh88G, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public SoftwareViewport3D()
	{
		ClipToBounds = true;
		Background = (TryFindResource("InputBgBrush") as Brush) ?? new SolidColorBrush(Color.FromRgb(20, 21, 27));
		J6mTMejrjFQ.Camera = SUkTMlpZRZH;
		SUkTMlpZRZH.UpDirection = new Vector3D(0.0, 0.0, 1.0);
		SUkTMlpZRZH.NearPlaneDistance = 1.0;
		SUkTMlpZRZH.FarPlaneDistance = 100000000.0;
		Model3DGroup content = new Model3DGroup
		{
			Children = 
			{
				(Model3D)new AmbientLight(Color.FromRgb(85, 88, 96)),
				(Model3D)new DirectionalLight(Color.FromRgb(200, 200, 200), new Vector3D(-0.5, 0.8, -1.0)),
				(Model3D)new DirectionalLight(Color.FromRgb(112, 112, 120), new Vector3D(0.6, -0.4, 0.3))
			}
		};
		J6mTMejrjFQ.Children.Add(new ModelVisual3D
		{
			Content = content
		});
		J6mTMejrjFQ.Children.Add(wvbTMMTMIst);
		J6mTMejrjFQ.Children.Add(SWATM9NMDsT);
		Child = J6mTMejrjFQ;
		Focusable = true;
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			pEZTlpsVJ3c();
		};
	}

	public void U9TTloFwl5I(List<PartSolid> list_1, string string_1, IEnumerable<string>? selectedIds = null)
	{
		RR5TMmXneAW = list_1 ?? new List<PartSolid>();
		bHNTMja67gx = string_1 ?? string.Empty;
		r9nTMNxDq3V.Clear();
		if (!string.IsNullOrEmpty(bHNTMja67gx))
		{
			r9nTMNxDq3V.Add(bHNTMja67gx);
		}
		if (selectedIds != null)
		{
			foreach (string selectedId in selectedIds)
			{
				if (!string.IsNullOrEmpty(selectedId))
				{
					r9nTMNxDq3V.Add(selectedId);
				}
			}
		}
		TZXTltENNUG();
		if (!EWsTMPVP85n)
		{
			jJDTlAtjKqx();
		}
	}

	public void jB3TlkIDnqo(string string_1, IEnumerable<string>? selectedIds = null)
	{
		bHNTMja67gx = string_1 ?? string.Empty;
		r9nTMNxDq3V.Clear();
		if (!string.IsNullOrEmpty(bHNTMja67gx))
		{
			r9nTMNxDq3V.Add(bHNTMja67gx);
		}
		if (selectedIds != null)
		{
			foreach (string selectedId in selectedIds)
			{
				if (!string.IsNullOrEmpty(selectedId))
				{
					r9nTMNxDq3V.Add(selectedId);
				}
			}
		}
		TZXTltENNUG();
	}

	public void jJDTlAtjKqx()
	{
		if (RR5TMmXneAW.Count != 0)
		{
			V3 v = new V3(double.MaxValue, double.MaxValue, double.MaxValue);
			V3 v2 = new V3(double.MinValue, double.MinValue, double.MinValue);
			foreach (PartSolid item in RR5TMmXneAW)
			{
				item.viQTJIvH7Jj(out var v3_, out var v3_2);
				v = new V3(Math.Min(v.X, v3_.X), Math.Min(v.Y, v3_.Y), Math.Min(v.Z, v3_.Z));
				v2 = new V3(Math.Max(v2.X, v3_2.X), Math.Max(v2.Y, v3_2.Y), Math.Max(v2.Z, v3_2.Z));
			}
			uHoTMc0o52o = (v + v2) * 0.5;
			double length = (v2 - v).Length;
			double val = ((ActualHeight <= 1.0) ? 1.5 : (ActualWidth / ActualHeight));
			V8VTMZYKpBQ = Math.Max(length * 1.15 * Math.Max(1.0, val), 100.0);
			EWsTMPVP85n = true;
			pEZTlpsVJ3c();
		}
		else
		{
			pEZTlpsVJ3c();
		}
	}

	public void zxsTlFouIJP(string string_1)
	{
		switch (string_1)
		{
		default:
			OxwTMTunfoG = -60.0;
			BssTM350OjD = 25.0;
			break;
		case "top":
			OxwTMTunfoG = -90.0;
			BssTM350OjD = 89.9;
			break;
		case "front":
			OxwTMTunfoG = -90.0;
			BssTM350OjD = 0.0;
			break;
		case "side":
			OxwTMTunfoG = 0.0;
			BssTM350OjD = 0.0;
			break;
		}
		jJDTlAtjKqx();
	}

	private V3 GTNTlYX0wHB()
	{
		double num = OxwTMTunfoG * Math.PI / 180.0;
		double num2 = BssTM350OjD * Math.PI / 180.0;
		return new V3(Math.Cos(num2) * Math.Cos(num), Math.Cos(num2) * Math.Sin(num), Math.Sin(num2));
	}

	private void TUCTldDBlDk(out V3 v3_1, out V3 v3_2)
	{
		V3 v = -GTNTlYX0wHB();
		v3_1 = V3.Cross(v, V3.UnitZ).Normalize();
		if (v3_1.Length < 0.5)
		{
			v3_1 = V3.UnitX;
		}
		v3_2 = V3.Cross(v3_1, v).Normalize();
	}

	private void pEZTlpsVJ3c()
	{
		V3 v = GTNTlYX0wHB();
		double num = Math.Max(V8VTMZYKpBQ * 5.0, 10000.0);
		V3 v2 = uHoTMc0o52o + v * num;
		SUkTMlpZRZH.Position = new Point3D(v2.X, v2.Y, v2.Z);
		SUkTMlpZRZH.LookDirection = new Vector3D(0.0 - v.X, 0.0 - v.Y, 0.0 - v.Z);
		TUCTldDBlDk(out var _, out var v3_2);
		SUkTMlpZRZH.UpDirection = new Vector3D(v3_2.X, v3_2.Y, v3_2.Z);
		SUkTMlpZRZH.Width = V8VTMZYKpBQ;
	}

	private void TZXTltENNUG()
	{
		zkHTMxSsiiL.Clear();
		Model3DGroup model3DGroup = new Model3DGroup();
		foreach (PartSolid item in RR5TMmXneAW)
		{
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			Point3DCollection positions = meshGeometry3D.Positions;
			Vector3DCollection normals = meshGeometry3D.Normals;
			Int32Collection triangleIndices = meshGeometry3D.TriangleIndices;
			foreach (SolidFace face in item.Faces)
			{
				List<int> list = PolygonTriangulator.t5TTJK2G8mA(face);
				int count = positions.Count;
				Vector3D value = new Vector3D(face.Normal.X, face.Normal.Y, face.Normal.Z);
				foreach (V3 vertex in face.Vertices)
				{
					positions.Add(new Point3D(vertex.X, vertex.Y, vertex.Z));
					normals.Add(value);
				}
				foreach (int item2 in list)
				{
					triangleIndices.Add(count + item2);
				}
			}
			((Freezable)meshGeometry3D).Freeze();
			bool bool_ = !string.IsNullOrEmpty(item.PartId) && (r9nTMNxDq3V.Contains(item.PartId) || item.PartId == bHNTMja67gx);
			Material material = GwGTlzAoaHj(item.Kind, bool_);
			GeometryModel3D geometryModel3D = new GeometryModel3D(meshGeometry3D, material)
			{
				BackMaterial = material
			};
			model3DGroup.Children.Add(geometryModel3D);
			zkHTMxSsiiL[geometryModel3D] = item.PartId;
		}
		wvbTMMTMIst.Content = model3DGroup;
	}

	private static Material GwGTlzAoaHj(PartKind partKind_0, bool bool_4)
	{
		string key = partKind_0.ToString() + (bool_4 ? "_s" : "");
		if (v4ZTMBG0vsB.TryGetValue(key, out var value))
		{
			return value;
		}
		Color color = (bool_4 ? Color.FromRgb(74, 159, 229) : (partKind_0 switch
		{
			PartKind.Bolt => Color.FromRgb(200, 154, 80), 
			PartKind.Member => Color.FromRgb(138, 148, 168), 
			PartKind.Plate => Color.FromRgb(201, 207, 218), 
			_ => Color.FromRgb(90, 168, 200), 
		}));
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb(48, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 30.0));
		((Freezable)materialGroup).Freeze();
		v4ZTMBG0vsB[key] = materialGroup;
		return materialGroup;
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		E4qTMRV8uF4 = (gVQTMJEHJxa = e.GetPosition(this));
		jTKTMv0pBZS = false;
		if (e.ChangedButton != MouseButton.Left)
		{
			if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right)
			{
				if (e.ChangedButton == MouseButton.Middle && e.ClickCount == 2)
				{
					jJDTlAtjKqx();
					return;
				}
				J75TMbMV7Ul = true;
			}
		}
		else
		{
			KLJTMDK5O4Q = true;
		}
		CaptureMouse();
		e.Handled = true;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Point position = e.GetPosition(this);
		if (KLJTMDK5O4Q || J75TMbMV7Ul)
		{
			Vector val = position - gVQTMJEHJxa;
			gVQTMJEHJxa = position;
			Vector val2 = position - E4qTMRV8uF4;
			if (!(val2.Length <= 3.0))
			{
				jTKTMv0pBZS = true;
			}
			if (!KLJTMDK5O4Q)
			{
				if (J75TMbMV7Ul)
				{
					double num = V8VTMZYKpBQ / Math.Max(ActualWidth, 1.0);
					TUCTldDBlDk(out var v3_, out var v3_2);
					uHoTMc0o52o = uHoTMc0o52o - v3_ * (val.X * num) + v3_2 * (val.Y * num);
				}
			}
			else
			{
				OxwTMTunfoG -= val.X * 0.4;
				BssTM350OjD = Polygon2DUtils.LIQTJ9ofBZV(BssTM350OjD + val.Y * 0.4, -89.9, 89.9);
			}
			pEZTlpsVJ3c();
		}
		else if (GbJTMi08osU == CanvasTool.Weld)
		{
			Y4JTMsZn9ch(position);
		}
	}

	protected override void OnMouseLeave(MouseEventArgs e)
	{
		base.OnMouseLeave(e);
		njKTMnreYRg();
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		base.OnMouseUp(e);
		bool kLJTMDK5O4Q = KLJTMDK5O4Q;
		J75TMbMV7Ul = false;
		KLJTMDK5O4Q = false;
		ReleaseMouseCapture();
		if (kLJTMDK5O4Q && !jTKTMv0pBZS && e.ChangedButton == MouseButton.Left)
		{
			Point position = e.GetPosition(J6mTMejrjFQ);
			string text = sHITMHcw40N(position);
			if (GbJTMi08osU != CanvasTool.Weld || s73TMCIh88G == null)
			{
				HQSTMLJybk3?.Invoke(text);
				return;
			}
			NgsTMVIQYKL(position, out var v3_, out var v3_2);
			bool arg = (Keyboard.Modifiers & (ModifierKeys)4) > 0;
			s73TMCIh88G(text, v3_, v3_2, arg);
		}
	}

	private void NgsTMVIQYKL(Point point_2, out V3 v3_1, out V3 v3_2)
	{
		double num = V8VTMZYKpBQ / Math.Max(ActualWidth, 1.0);
		TUCTldDBlDk(out var v3_3, out var v3_4);
		V3 v = GTNTlYX0wHB();
		double num2 = (point_2.X - ActualWidth / 2.0) * num;
		double num3 = (ActualHeight / 2.0 - point_2.Y) * num;
		v3_1 = uHoTMc0o52o + v3_3 * num2 + v3_4 * num3 + v * 5000.0;
		v3_2 = -v;
	}

	private void njKTMnreYRg()
	{
		if (SWATM9NMDsT.Content != null)
		{
			SWATM9NMDsT.Content = null;
		}
	}

	private void Y4JTMsZn9ch(Point point_2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		NgsTMVIQYKL(point_2, out var v3_, out var v3_2);
		double double_ = Math.Max(14.0, V8VTMZYKpBQ / Math.Max(ActualWidth, 1.0) * 12.0);
		if (!SolidPrimitiveBuilder.RvHTDwJSSy9(RR5TMmXneAW, v3_, v3_2, double_, out var enCbf1hPFLQchpxxOReX_, out var _))
		{
			njKTMnreYRg();
			return;
		}
		PartSolid partSolid = SolidPrimitiveBuilder.McoTD3OO4Y4(new WeldPart
		{
			Start = enCbf1hPFLQchpxxOReX_.D8thPY1kiEo,
			End = enCbf1hPFLQchpxxOReX_.End,
			Leg1Dir = enCbf1hPFLQchpxxOReX_.roVhPdZvsX8,
			Leg2Dir = enCbf1hPFLQchpxxOReX_.U60hPpQVymZ,
			Size = 8.0
		});
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		foreach (SolidFace face in partSolid.Faces)
		{
			List<int> list = PolygonTriangulator.t5TTJK2G8mA(face);
			int count = meshGeometry3D.Positions.Count;
			Vector3D value = new Vector3D(face.Normal.X, face.Normal.Y, face.Normal.Z);
			foreach (V3 vertex in face.Vertices)
			{
				meshGeometry3D.Positions.Add(new Point3D(vertex.X, vertex.Y, vertex.Z));
				meshGeometry3D.Normals.Add(value);
			}
			foreach (int item in list)
			{
				meshGeometry3D.TriangleIndices.Add(count + item);
			}
		}
		((Freezable)meshGeometry3D).Freeze();
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(Color.FromRgb(245, 158, 11))));
		materialGroup.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb(144, 85, 5))));
		((Freezable)materialGroup).Freeze();
		SWATM9NMDsT.Content = new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		};
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseWheel(e);
		Point position = e.GetPosition(this);
		double num = V8VTMZYKpBQ / Math.Max(ActualWidth, 1.0);
		TUCTldDBlDk(out var v3_, out var v3_2);
		double num2 = (position.X - ActualWidth / 2.0) * num;
		double num3 = (ActualHeight / 2.0 - position.Y) * num;
		V3 v = uHoTMc0o52o + v3_ * num2 + v3_2 * num3;
		double num4 = ((e.Delta <= 0) ? 1.2 : (5.0 / 6.0));
		V8VTMZYKpBQ = Polygon2DUtils.LIQTJ9ofBZV(V8VTMZYKpBQ * num4, 5.0, 1000000.0);
		double num5 = V8VTMZYKpBQ / Math.Max(ActualWidth, 1.0);
		uHoTMc0o52o = v - v3_ * ((position.X - ActualWidth / 2.0) * num5) - v3_2 * ((ActualHeight / 2.0 - position.Y) * num5);
		pEZTlpsVJ3c();
		e.Handled = true;
	}

	private string sHITMHcw40N(Point point_2)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		string OnChjriFIbV = string.Empty;
		VisualTreeHelper.HitTest(J6mTMejrjFQ, null, (HitTestResult r) =>
		{
			if (!(r is RayMeshGeometry3DHitTestResult { ModelHit: GeometryModel3D modelHit }) || !zkHTMxSsiiL.TryGetValue(modelHit, out var value))
			{
				return HitTestResultBehavior.Continue;
			}
			OnChjriFIbV = value;
			return HitTestResultBehavior.Stop;
		}, new PointHitTestParameters(point_2));
		return OnChjriFIbV;
	}

	static SoftwareViewport3D()
	{
		v4ZTMBG0vsB = new Dictionary<string, Material>();
	}

	[CompilerGenerated]
	private void oXhTMU4Z2p4(object sender, SizeChangedEventArgs e)
	{
		pEZTlpsVJ3c();
	}

	internal static bool dxyDqXrlWMHyksxvCryh()
	{
		return J0SBTSrlSZ3is32Givfg == null;
	}
}

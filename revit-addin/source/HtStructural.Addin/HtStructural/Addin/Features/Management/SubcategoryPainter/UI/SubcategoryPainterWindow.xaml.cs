using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Management.SubcategoryPainter.Handlers;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

public partial class SubcategoryPainterWindow : BaseWindow, IComponentConnector
{
	private readonly ObservableCollection<SubcategoryPaintItem> MxiLGO3BueH = new ObservableCollection<SubcategoryPaintItem>();

	private readonly SubcategoryPainterHandler SwyLGqalLqQ;

	private readonly ExternalEvent Y9mLGgd84cA;

	private readonly Dictionary<GeometryModel3D, SubcategoryPaintItem> RUJLGaYXyHN = new Dictionary<GeometryModel3D, SubcategoryPaintItem>();

	private readonly Dictionary<SubcategoryPaintItem, GeometryModel3D> VBnLGKv5cjN = new Dictionary<SubcategoryPaintItem, GeometryModel3D>();

	private double iHeLGETV47m = -Math.PI / 4.0;

	private double t7ILG4LSYTv = Math.PI / 6.0;

	private double QYdLGoC8MgI = 20.0;

	private Vector3D r2GLGkJLe4W;

	private bool IYHLGACfWqA;

	private bool MO5LGFdHjjn;

	private Point v04LGYf7B3F;

	private bool kABLGdWsUoZ;

	private readonly List<string> MpTLGpC5T3e = new List<string>();

	private static readonly Material SelectedMaterial;

	private static readonly Material Q2KLGtU7aA4;

	private bool c0lLGzxL521;

	internal static object PvqRVewSt3XrqURXwAOG;

	public SubcategoryPainterWindow()
	{
		InitializeComponent();
		SwyLGqalLqQ = new SubcategoryPainterHandler
		{
			ItemPicked = nhkLG3Xvfwp,
			PickFailed = TDuLGZhvLG0,
			PickFinished = Ak6LGPQYadO,
			ApplyCompleted = EJ8LGRHYCDE
		};
		Y9mLGgd84cA = ExternalEvent.Create(SwyLGqalLqQ);
		((ItemsControl)ItemsGrid).ItemsSource = MxiLGO3BueH;
		nPMLGBtOAKQ();
	}

	private void zEULGxPiXwU(object sender, RoutedEventArgs e)
	{
		awDLGIKnSoI(() =>
		{
			SwyLGqalLqQ.Mode = SubcategoryPainterMode.Pick;
			StatusText.Text = "Đang chờ chọn khối trong view 3D của Revit... (ESC để kết thúc)";
			MpTLGpC5T3e.Clear();
			KjLLGhX2EVs();
			kABLGdWsUoZ = true;
			Hide();
			Y9mLGgd84cA.Raise();
		});
	}

	private void Y7rLGmdVn0d(object sender, RoutedEventArgs e)
	{
		awDLGIKnSoI(() =>
		{
			foreach (SubcategoryPaintItem item in nRsLGD2xbfg())
			{
				MxiLGO3BueH.Remove(item);
			}
			R5TLGwBuTHe();
			nPMLGBtOAKQ();
		});
	}

	private void XIpLGja6PvH(object sender, RoutedEventArgs e)
	{
		awDLGIKnSoI(() =>
		{
			string text = (((System.Windows.Controls.ComboBox)SubcategoryCombo).Text ?? string.Empty).Trim();
			if (!string.IsNullOrEmpty(text))
			{
				List<SubcategoryPaintItem> list = nRsLGD2xbfg();
				if (list.Count == 0)
				{
					ajKLGG4UcYm("Chưa chọn dòng nào trong bảng.");
				}
				else
				{
					foreach (SubcategoryPaintItem item in list)
					{
						item.NewSubcategory = text;
					}
					((ItemsControl)ItemsGrid).Items.Refresh();
					nPMLGBtOAKQ();
				}
			}
			else
			{
				ajKLGG4UcYm("Hãy chọn hoặc gõ tên subcategory trước khi gán.");
			}
		});
	}

	private void sYYLGN8gxr4(object sender, RoutedEventArgs e)
	{
		awDLGIKnSoI(() =>
		{
			foreach (SubcategoryPaintItem item in nRsLGD2xbfg())
			{
				item.NewSubcategory = null;
			}
			((ItemsControl)ItemsGrid).Items.Refresh();
			nPMLGBtOAKQ();
		});
	}

	private void fttLGcEIJGy(object sender, RoutedEventArgs e)
	{
		awDLGIKnSoI(() =>
		{
			List<SubcategoryPaintItem> list = new List<SubcategoryPaintItem>();
			foreach (SubcategoryPaintItem item2 in MxiLGO3BueH)
			{
				if (!string.IsNullOrEmpty(item2.NewSubcategory))
				{
					list.Add(item2);
				}
			}
			if (list.Count != 0)
			{
				List<string> list2 = new List<string>();
				foreach (SubcategoryPaintItem item3 in list)
				{
					if (item3.IsNested && item3.FamilyChain.Count > 0)
					{
						string item = item3.FamilyChain[item3.FamilyChain.Count - 1];
						if (!list2.Contains(item))
						{
							list2.Add(item);
						}
					}
				}
				if (list2.Count > 0)
				{
					string messageBoxText = "Có " + list2.Count + " family lồng sẽ bị sửa: " + string.Join(", ", list2.ToArray()) + ".\n\nSubcategory nằm bên trong family lồng nên thay đổi này ảnh hưởng tới MỌI nơi đang dùng các family đó, không riêng đối tượng bạn chọn.\n\nTiếp tục?";
					if (MessageBox.Show(this, messageBoxText, "Xác nhận sửa family lồng", MessageBoxButton.OKCancel, MessageBoxImage.Exclamation) != MessageBoxResult.OK)
					{
						return;
					}
				}
				((UIElement)ApplyButton).IsEnabled = false;
				StatusText.Text = "Đang mở family và áp dụng... (family lớn có thể mất một lúc)";
				SwyLGqalLqQ.Mode = SubcategoryPainterMode.Apply;
				SwyLGqalLqQ.ItemsToApply = list;
				Y9mLGgd84cA.Raise();
			}
			else
			{
				ajKLGG4UcYm("Chưa có dòng nào được gán subcategory mới.");
			}
		});
	}

	private void RQjLGTZ6kCI(object sender, RoutedEventArgs e)
	{
		awDLGIKnSoI(() =>
		{
			Close();
		});
	}

	private void nhkLG3Xvfwp(SubcategoryPaintItem subcategoryPaintItem_0)
	{
		awDLGIKnSoI(() =>
		{
			MxiLGO3BueH.Add(subcategoryPaintItem_0);
			R5TLGwBuTHe();
			((Selector)ItemsGrid).SelectedItem = subcategoryPaintItem_0;
			nPMLGBtOAKQ();
		});
	}

	private void TDuLGZhvLG0(string string_0)
	{
		awDLGIKnSoI(() =>
		{
			if (!string.IsNullOrEmpty(string_0) && !MpTLGpC5T3e.Contains(string_0))
			{
				MpTLGpC5T3e.Add(string_0);
			}
			if (!kABLGdWsUoZ)
			{
				ajKLGG4UcYm(string_0);
			}
		});
	}

	private void Ak6LGPQYadO(int int_0)
	{
		awDLGIKnSoI(() =>
		{
			if (kABLGdWsUoZ)
			{
				kABLGdWsUoZ = false;
				Show();
				Activate();
			}
			StatusText.Text = ((int_0 != 0) ? ("Đã chọn thêm " + int_0 + " khối. Tổng cộng " + MxiLGO3BueH.Count + " khối.") : "Không chọn được khối nào.");
			if (MpTLGpC5T3e.Count > 0)
			{
				ajKLGG4UcYm("Có " + MpTLGpC5T3e.Count + " khối không nhận được:\n• " + string.Join("\n• ", MpTLGpC5T3e.ToArray()));
				MpTLGpC5T3e.Clear();
			}
		});
	}

	private void EJ8LGRHYCDE(SubcategoryApplyResult subcategoryApplyResult_0)
	{
		awDLGIKnSoI(() =>
		{
			((UIElement)ApplyButton).IsEnabled = true;
			if (subcategoryApplyResult_0 != null)
			{
				if (subcategoryApplyResult_0.FailCount != 0 || subcategoryApplyResult_0.SuccessCount <= 0)
				{
					string text = ((subcategoryApplyResult_0.Messages.Count != 0) ? ("\n" + string.Join("\n", subcategoryApplyResult_0.Messages.ToArray())) : string.Empty);
					ajKLGG4UcYm("Thành công " + subcategoryApplyResult_0.SuccessCount + ", thất bại " + subcategoryApplyResult_0.FailCount + "." + text + "\nChi tiết: " + SubcategoryPainterLogger.FilePath);
					StatusText.Text = "Áp dụng xong (có lỗi).";
				}
				else
				{
					foreach (SubcategoryPaintItem item in MxiLGO3BueH)
					{
						item.NewSubcategory = null;
					}
					KjLLGhX2EVs();
					StatusText.Text = "Đã gán subcategory cho " + subcategoryApplyResult_0.SuccessCount + " khối.";
				}
				((ItemsControl)ItemsGrid).Items.Refresh();
			}
			else
			{
				ajKLGG4UcYm("Không nhận được kết quả áp dụng.");
			}
		});
	}

	private void QhrLGJDQJDp(object sender, SelectionChangedEventArgs e)
	{
		awDLGIKnSoI(() =>
		{
			VxVLGbVLRI6();
			DepLG6HTmZL();
			UmxLGvjIFId();
		});
	}

	private List<SubcategoryPaintItem> nRsLGD2xbfg()
	{
		List<SubcategoryPaintItem> list = new List<SubcategoryPaintItem>();
		foreach (object selectedItem in ((MultiSelector)ItemsGrid).SelectedItems)
		{
			if (selectedItem is SubcategoryPaintItem item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void VxVLGbVLRI6()
	{
		List<string> list = new List<string>();
		list.Add("(Không có)");
		foreach (SubcategoryPaintItem item in nRsLGD2xbfg())
		{
			if (item.AvailableSubcategories == null)
			{
				continue;
			}
			foreach (string availableSubcategory in item.AvailableSubcategories)
			{
				if (!list.Contains(availableSubcategory))
				{
					list.Add(availableSubcategory);
				}
			}
		}
		string text = ((System.Windows.Controls.ComboBox)SubcategoryCombo).Text;
		((ItemsControl)SubcategoryCombo).ItemsSource = list;
		((System.Windows.Controls.ComboBox)SubcategoryCombo).Text = text;
	}

	private void UmxLGvjIFId()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (SubcategoryPaintItem item in nRsLGD2xbfg())
		{
			if (!string.IsNullOrEmpty(item.Note) && !list.Contains(item.Note))
			{
				list.Add(item.Note);
			}
			if (!string.IsNullOrEmpty(item.CategoryName) && !list2.Contains(item.CategoryName))
			{
				list2.Add(item.CategoryName);
			}
		}
		if (list2.Count > 1)
		{
			list.Add("Các dòng đang chọn thuộc " + list2.Count + " category khác nhau (" + string.Join(", ", list2.ToArray()) + "). Subcategory được tạo riêng dưới từng category.");
		}
		if (list.Count == 0)
		{
			KjLLGhX2EVs();
		}
		else
		{
			ajKLGG4UcYm(string.Join("\n", list.ToArray()));
		}
	}

	private void nPMLGBtOAKQ()
	{
		int num = 0;
		foreach (SubcategoryPaintItem item in MxiLGO3BueH)
		{
			if (!string.IsNullOrEmpty(item.NewSubcategory))
			{
				num++;
			}
		}
		StatusText.Text = ((MxiLGO3BueH.Count == 0) ? "Chưa chọn khối nào." : (MxiLGO3BueH.Count + " khối trong danh sách, " + num + " khối đã gán subcategory mới."));
	}

	private void ajKLGG4UcYm(string string_0)
	{
		WarningText.Text = string_0;
		((UIElement)WarningBox).Visibility = Visibility.Visible;
	}

	private void KjLLGhX2EVs()
	{
		((UIElement)WarningBox).Visibility = Visibility.Collapsed;
	}

	private void R5TLGwBuTHe()
	{
		((Viewport3D)Preview).Children.Clear();
		RUJLGaYXyHN.Clear();
		VBnLGKv5cjN.Clear();
		((UIElement)PreviewHint).Visibility = ((MxiLGO3BueH.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		if (MxiLGO3BueH.Count == 0)
		{
			return;
		}
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MinValue;
		double num6 = double.MinValue;
		foreach (SubcategoryPaintItem item in MxiLGO3BueH)
		{
			if (item.Mesh != null && !item.Mesh.IsEmpty)
			{
				if (!(item.Mesh.MinX >= num))
				{
					num = item.Mesh.MinX;
				}
				if (!(item.Mesh.MinY >= num2))
				{
					num2 = item.Mesh.MinY;
				}
				if (!(item.Mesh.MinZ >= num3))
				{
					num3 = item.Mesh.MinZ;
				}
				if (!(item.Mesh.MaxX <= num4))
				{
					num4 = item.Mesh.MaxX;
				}
				if (!(item.Mesh.MaxY <= num5))
				{
					num5 = item.Mesh.MaxY;
				}
				if (item.Mesh.MaxZ > num6)
				{
					num6 = item.Mesh.MaxZ;
				}
			}
		}
		if (!(num <= num4))
		{
			return;
		}
		r2GLGkJLe4W = new Vector3D((num + num4) / 2.0, (num2 + num5) / 2.0, (num3 + num6) / 2.0);
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(Color.FromRgb(85, 85, 85)));
		model3DGroup.Children.Add(new DirectionalLight(Color.FromRgb(224, 224, 224), new Vector3D(-1.0, -1.5, -2.0)));
		model3DGroup.Children.Add(new DirectionalLight(Color.FromRgb(80, 80, 80), new Vector3D(1.5, 1.0, 1.0)));
		foreach (SubcategoryPaintItem item2 in MxiLGO3BueH)
		{
			MeshGeometry3D meshGeometry3D = N2SLGQ8PyIa(item2.Mesh);
			if (meshGeometry3D != null)
			{
				GeometryModel3D geometryModel3D = new GeometryModel3D(meshGeometry3D, Q2KLGtU7aA4);
				geometryModel3D.BackMaterial = Q2KLGtU7aA4;
				model3DGroup.Children.Add(geometryModel3D);
				RUJLGaYXyHN[geometryModel3D] = item2;
				VBnLGKv5cjN[item2] = geometryModel3D;
			}
		}
		((Viewport3D)Preview).Children.Add(new ModelVisual3D
		{
			Content = model3DGroup
		});
		double num7 = num4 - num;
		double num8 = num5 - num2;
		double num9 = num6 - num3;
		double num10 = Math.Sqrt(num7 * num7 + num8 * num8 + num9 * num9);
		QYdLGoC8MgI = ((num10 >= 1E-06) ? (num10 * 1.8) : 10.0);
		ScdLGrD2Mm9();
		DepLG6HTmZL();
	}

	private MeshGeometry3D N2SLGQ8PyIa(PreviewMeshData previewMeshData_0)
	{
		if (previewMeshData_0 == null || previewMeshData_0.IsEmpty)
		{
			return null;
		}
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3DCollection point3DCollection = new Point3DCollection(previewMeshData_0.Vertices.Count / 3);
		for (int i = 0; i + 2 < previewMeshData_0.Vertices.Count; i += 3)
		{
			point3DCollection.Add(new Point3D(previewMeshData_0.Vertices[i] - r2GLGkJLe4W.X, previewMeshData_0.Vertices[i + 1] - r2GLGkJLe4W.Y, previewMeshData_0.Vertices[i + 2] - r2GLGkJLe4W.Z));
		}
		meshGeometry3D.Positions = point3DCollection;
		Int32Collection int32Collection = new Int32Collection(previewMeshData_0.Triangles.Count);
		foreach (int triangle in previewMeshData_0.Triangles)
		{
			int32Collection.Add(triangle);
		}
		meshGeometry3D.TriangleIndices = int32Collection;
		return meshGeometry3D;
	}

	private void DepLG6HTmZL()
	{
		List<SubcategoryPaintItem> list = nRsLGD2xbfg();
		foreach (KeyValuePair<SubcategoryPaintItem, GeometryModel3D> item in VBnLGKv5cjN)
		{
			bool flag = list.Contains(item.Key);
			item.Value.Material = (flag ? SelectedMaterial : Q2KLGtU7aA4);
			item.Value.BackMaterial = item.Value.Material;
		}
	}

	private void ScdLGrD2Mm9()
	{
		if (!(t7ILG4LSYTv <= 1.5))
		{
			t7ILG4LSYTv = 1.5;
		}
		if (!(t7ILG4LSYTv >= -1.5))
		{
			t7ILG4LSYTv = -1.5;
		}
		if (QYdLGoC8MgI < 0.1)
		{
			QYdLGoC8MgI = 0.1;
		}
		double num = Math.Cos(t7ILG4LSYTv);
		Vector3D vector3D = new Vector3D(num * Math.Cos(iHeLGETV47m), num * Math.Sin(iHeLGETV47m), Math.Sin(t7ILG4LSYTv));
		Point3D position = new Point3D(vector3D.X * QYdLGoC8MgI, vector3D.Y * QYdLGoC8MgI, vector3D.Z * QYdLGoC8MgI);
		((ProjectionCamera)Camera).Position = position;
		((ProjectionCamera)Camera).LookDirection = new Vector3D(0.0 - position.X, 0.0 - position.Y, 0.0 - position.Z);
		((ProjectionCamera)Camera).UpDirection = new Vector3D(0.0, 0.0, 1.0);
	}

	private void hcXLGX0tYUR(object sender, MouseButtonEventArgs e)
	{
		awDLGIKnSoI(() =>
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			IYHLGACfWqA = true;
			MO5LGFdHjjn = false;
			v04LGYf7B3F = e.GetPosition((IInputElement)Preview);
			((UIElement)Preview).CaptureMouse();
		});
	}

	private void etULG0mO9nE(object sender, MouseEventArgs e)
	{
		awDLGIKnSoI(() =>
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			if (IYHLGACfWqA)
			{
				Point position = e.GetPosition((IInputElement)Preview);
				double num = position.X - v04LGYf7B3F.X;
				double num2 = position.Y - v04LGYf7B3F.Y;
				if (!(Math.Abs(num) + Math.Abs(num2) <= 2.0))
				{
					MO5LGFdHjjn = true;
				}
				iHeLGETV47m -= num * 0.01;
				t7ILG4LSYTv += num2 * 0.01;
				v04LGYf7B3F = position;
				ScdLGrD2Mm9();
			}
		});
	}

	private void cp7LG2NJTqZ(object sender, MouseButtonEventArgs e)
	{
		awDLGIKnSoI(() =>
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			IYHLGACfWqA = false;
			((UIElement)Preview).ReleaseMouseCapture();
			if (!MO5LGFdHjjn && VisualTreeHelper.HitTest((Visual)Preview, e.GetPosition((IInputElement)Preview)) is RayMeshGeometry3DHitTestResult { ModelHit: GeometryModel3D modelHit } && RUJLGaYXyHN.TryGetValue(modelHit, out var value))
			{
				((Selector)ItemsGrid).SelectedItem = value;
				((DataGrid)ItemsGrid).ScrollIntoView((object)value);
			}
		});
	}

	private void myiLGfnpGds(object sender, MouseWheelEventArgs e)
	{
		awDLGIKnSoI(() =>
		{
			QYdLGoC8MgI *= ((e.Delta <= 0) ? 1.1 : 0.9);
			ScdLGrD2Mm9();
		});
	}

	private void awDLGIKnSoI(Action action_1)
	{
		try
		{
			action_1();
		}
		catch (Exception ex)
		{
			SubcategoryPainterLogger.Error("Loi trong giao dien SubcategoryPainter", ex);
			try
			{
				ajKLGG4UcYm("Lỗi: " + ex.Message + "\nChi tiết: " + SubcategoryPainterLogger.FilePath);
			}
			catch
			{
			}
		}
	}

	private static Material oBNLGyGtqZe(Color color_0, double double_3)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		solidColorBrush.Opacity = double_3;
		((Freezable)solidColorBrush).Freeze();
		MaterialGroup materialGroup = new MaterialGroup
		{
			Children = 
			{
				(Material)new DiffuseMaterial(solidColorBrush),
				(Material)new SpecularMaterial(new SolidColorBrush(Color.FromRgb(64, 64, 64)), 20.0)
			}
		};
		((Freezable)materialGroup).Freeze();
		return materialGroup;
	}


	static SubcategoryPainterWindow()
	{
		SelectedMaterial = oBNLGyGtqZe(Color.FromRgb(byte.MaxValue, 143, 46), 1.0);
		Q2KLGtU7aA4 = oBNLGyGtqZe(Color.FromRgb(176, 184, 192), 0.55);
	}

	[CompilerGenerated]
	private void AXELGS3iNut()
	{
		SwyLGqalLqQ.Mode = SubcategoryPainterMode.Pick;
		StatusText.Text = "Đang chờ chọn khối trong view 3D của Revit... (ESC để kết thúc)";
		MpTLGpC5T3e.Clear();
		KjLLGhX2EVs();
		kABLGdWsUoZ = true;
		Hide();
		Y9mLGgd84cA.Raise();
	}

	[CompilerGenerated]
	private void ye2LGWFErQl()
	{
		foreach (SubcategoryPaintItem item in nRsLGD2xbfg())
		{
			MxiLGO3BueH.Remove(item);
		}
		R5TLGwBuTHe();
		nPMLGBtOAKQ();
	}

	[CompilerGenerated]
	private void yhBLG8KuWyp()
	{
		string text = (((System.Windows.Controls.ComboBox)SubcategoryCombo).Text ?? string.Empty).Trim();
		if (!string.IsNullOrEmpty(text))
		{
			List<SubcategoryPaintItem> list = nRsLGD2xbfg();
			if (list.Count == 0)
			{
				ajKLGG4UcYm("Chưa chọn dòng nào trong bảng.");
				return;
			}
			foreach (SubcategoryPaintItem item in list)
			{
				item.NewSubcategory = text;
			}
			((ItemsControl)ItemsGrid).Items.Refresh();
			nPMLGBtOAKQ();
		}
		else
		{
			ajKLGG4UcYm("Hãy chọn hoặc gõ tên subcategory trước khi gán.");
		}
	}

	[CompilerGenerated]
	private void e8XLG5VjsyY()
	{
		foreach (SubcategoryPaintItem item in nRsLGD2xbfg())
		{
			item.NewSubcategory = null;
		}
		((ItemsControl)ItemsGrid).Items.Refresh();
		nPMLGBtOAKQ();
	}

	[CompilerGenerated]
	private void YyULGuIA1Ab()
	{
		List<SubcategoryPaintItem> list = new List<SubcategoryPaintItem>();
		foreach (SubcategoryPaintItem item2 in MxiLGO3BueH)
		{
			if (!string.IsNullOrEmpty(item2.NewSubcategory))
			{
				list.Add(item2);
			}
		}
		if (list.Count != 0)
		{
			List<string> list2 = new List<string>();
			foreach (SubcategoryPaintItem item3 in list)
			{
				if (item3.IsNested && item3.FamilyChain.Count > 0)
				{
					string item = item3.FamilyChain[item3.FamilyChain.Count - 1];
					if (!list2.Contains(item))
					{
						list2.Add(item);
					}
				}
			}
			if (list2.Count > 0)
			{
				string messageBoxText = "Có " + list2.Count + " family lồng sẽ bị sửa: " + string.Join(", ", list2.ToArray()) + ".\n\nSubcategory nằm bên trong family lồng nên thay đổi này ảnh hưởng tới MỌI nơi đang dùng các family đó, không riêng đối tượng bạn chọn.\n\nTiếp tục?";
				if (MessageBox.Show(this, messageBoxText, "Xác nhận sửa family lồng", MessageBoxButton.OKCancel, MessageBoxImage.Exclamation) != MessageBoxResult.OK)
				{
					return;
				}
			}
			((UIElement)ApplyButton).IsEnabled = false;
			StatusText.Text = "Đang mở family và áp dụng... (family lớn có thể mất một lúc)";
			SwyLGqalLqQ.Mode = SubcategoryPainterMode.Apply;
			SwyLGqalLqQ.ItemsToApply = list;
			Y9mLGgd84cA.Raise();
		}
		else
		{
			ajKLGG4UcYm("Chưa có dòng nào được gán subcategory mới.");
		}
	}

	[CompilerGenerated]
	private void gOGLG1vjNiH()
	{
		Close();
	}

	[CompilerGenerated]
	private void At1LG7yaNiM()
	{
		VxVLGbVLRI6();
		DepLG6HTmZL();
		UmxLGvjIFId();
	}

	internal static bool mmu4TnwSzsTLJCGG77UG()
	{
		return PvqRVewSt3XrqURXwAOG == null;
	}
}

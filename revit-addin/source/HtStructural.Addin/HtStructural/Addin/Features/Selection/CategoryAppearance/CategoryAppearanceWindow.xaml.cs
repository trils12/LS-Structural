using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Selection.CategoryAppearance;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class CategoryAppearanceWindow : BaseWindow, IComponentConnector
{
	private sealed class Gf8BEgTqxePc2RYWVYTT
	{
		[CompilerGenerated]
		private bool c2mTqmbn1Xj;

		[CompilerGenerated]
		private string GpLTqjqAY4t = string.Empty;

		[CompilerGenerated]
		private string W38TqNxVwl2 = string.Empty;

		[CompilerGenerated]
		private string KwbTqclUuih = string.Empty;

		[CompilerGenerated]
		private string ltJTqTo9Kxm = string.Empty;

		[CompilerGenerated]
		private string l2XTq33s0JE = string.Empty;

		[CompilerGenerated]
		private ElementId MwBTqZKvEn6 = ElementId.InvalidElementId;

		private static object FLcEuUrbYwJG8fPFXIog;

		public bool IsSelected
		{
			[CompilerGenerated]
			get
			{
				return c2mTqmbn1Xj;
			}
			[CompilerGenerated]
			set
			{
				c2mTqmbn1Xj = value;
			}
		}

		public string Type
		{
			[CompilerGenerated]
			get
			{
				return GpLTqjqAY4t;
			}
			[CompilerGenerated]
			set
			{
				GpLTqjqAY4t = value;
			}
		}

		public string Category
		{
			[CompilerGenerated]
			get
			{
				return W38TqNxVwl2;
			}
			[CompilerGenerated]
			set
			{
				W38TqNxVwl2 = value;
			}
		}

		public string Material
		{
			[CompilerGenerated]
			get
			{
				return KwbTqclUuih;
			}
			[CompilerGenerated]
			set
			{
				KwbTqclUuih = value;
			}
		}

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return ltJTqTo9Kxm;
			}
			[CompilerGenerated]
			set
			{
				ltJTqTo9Kxm = value;
			}
		}

		public string Comment
		{
			[CompilerGenerated]
			get
			{
				return l2XTq33s0JE;
			}
			[CompilerGenerated]
			set
			{
				l2XTq33s0JE = value;
			}
		}

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return MwBTqZKvEn6;
			}
			[CompilerGenerated]
			set
			{
				MwBTqZKvEn6 = value;
			}
		}

		public string ElementIdString
		{
			get
			{
				if (!(Id != null))
				{
					return string.Empty;
				}
				return Id.ToString();
			}
		}

		internal static bool RQBMBYrbdLkXvc12K110()
		{
			return FLcEuUrbYwJG8fPFXIog == null;
		}
	}

	public class JbU6qbTqPD8IyGw2K4rG
	{
		[CompilerGenerated]
		private BuiltInCategory GMsTqRoAoEw;

		[CompilerGenerated]
		private string BZUTqJkXXhi = string.Empty;

		[CompilerGenerated]
		private bool LVrTqDSXDXe;

		internal static object D2Fmanrbt2AyPD8t5J6J;

		public BuiltInCategory BuiltInCategory
		{
			[CompilerGenerated]
			get
			{
				return GMsTqRoAoEw;
			}
			[CompilerGenerated]
			set
			{
				GMsTqRoAoEw = value;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return BZUTqJkXXhi;
			}
			[CompilerGenerated]
			set
			{
				BZUTqJkXXhi = value;
			}
		}

		public bool IsSelected
		{
			[CompilerGenerated]
			get
			{
				return LVrTqDSXDXe;
			}
			[CompilerGenerated]
			set
			{
				LVrTqDSXDXe = value;
			}
		}

		internal static bool vMU0hDrbzFFkmFSKxCx7()
		{
			return D2Fmanrbt2AyPD8t5J6J == null;
		}
	}

	private sealed class yxW0DRTqbY2HpaUyk0J9
	{
		[CompilerGenerated]
		private ElementId BRmTqvcaZI7 = ElementId.InvalidElementId;

		[CompilerGenerated]
		private string EtxTqBjdNgf = string.Empty;

		private static object qu8ipFrvnHmqXUMao2Px;

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return BRmTqvcaZI7;
			}
			[CompilerGenerated]
			set
			{
				BRmTqvcaZI7 = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return EtxTqBjdNgf;
			}
			[CompilerGenerated]
			set
			{
				EtxTqBjdNgf = value;
			}
		}

		public override string ToString()
		{
			return Name;
		}

		internal static bool zGqLUervsEyJE8oZ0hX7()
		{
			return qu8ipFrvnHmqXUMao2Px == null;
		}
	}

	private sealed class mX4G4ZTqGFj20f0fgcHY
	{
		[CompilerGenerated]
		private int RuuTqhsAHCM;

		[CompilerGenerated]
		private System.Windows.Media.Color rqeTqwwbaUy;

		internal static object EhrwMcrvUi6MSFOhmJG6;

		public int Transparency
		{
			[CompilerGenerated]
			get
			{
				return RuuTqhsAHCM;
			}
			[CompilerGenerated]
			set
			{
				RuuTqhsAHCM = value;
			}
		}

		public System.Windows.Media.Color Color
		{
			[CompilerGenerated]
			get
			{
				return rqeTqwwbaUy;
			}
			[CompilerGenerated]
			set
			{
				rqeTqwwbaUy = value;
			}
		}

		internal static bool npL2amrvLa9sdZAWcExm()
		{
			return EhrwMcrvUi6MSFOhmJG6 == null;
		}
	}

	private readonly UIApplication cKW5j8eUAX;

	private readonly UIDocument ArC5N2ejRE;

	private readonly Document AyG5cpRcfC;

	private System.Windows.Media.Color wqU5T28Ndr = Colors.Transparent;

	private mX4G4ZTqGFj20f0fgcHY J62534nx7b = new mX4G4ZTqGFj20f0fgcHY();

	private static BuiltInParameter[] Eem5ZLKtIf;

	private bool gra5P5KLjV;

	internal static object DwUjsBh7INPJbPKHdIOk;

	public CategoryAppearanceWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		cKW5j8eUAX = uiapplication_1;
		ArC5N2ejRE = uiapplication_1.ActiveUIDocument;
		AyG5cpRcfC = ArC5N2ejRE.Document;
		((ItemsControl)CategoryListBox).ItemsSource = ckT8t9U3vA();
		((ItemsControl)CategoryPreviewGrid).ItemsSource = new List<Gf8BEgTqxePc2RYWVYTT>();
		((ItemsControl)CmbMaterial).ItemsSource = HiM8psIuVd();
		J62534nx7b = new mX4G4ZTqGFj20f0fgcHY
		{
			Transparency = (int.TryParse(TxtTransparency.Text, out var result) ? result : 0),
			Color = wqU5T28Ndr
		};
		((UIElement)CategoryListBox).AddHandler(System.Windows.Controls.Primitives.ToggleButton.CheckedEvent, (Delegate)new RoutedEventHandler(yru5VhIplF));
		((UIElement)CategoryListBox).AddHandler(System.Windows.Controls.Primitives.ToggleButton.UncheckedEvent, (Delegate)new RoutedEventHandler(yru5VhIplF));
		LTb5UuOW2P();
	}

	private IList<yxW0DRTqbY2HpaUyk0J9> HiM8psIuVd()
	{
		return (from Material m in new FilteredElementCollector(AyG5cpRcfC).OfClass(typeof(Material))
			orderby m.Name
			select new yxW0DRTqbY2HpaUyk0J9
			{
				Id = m.Id,
				Name = m.Name
			}).ToList();
	}

	private static IList<JbU6qbTqPD8IyGw2K4rG> ckT8t9U3vA()
	{
		return new (BuiltInCategory, string)[7]
		{
			(BuiltInCategory.OST_StructuralFraming, "Structural Framing"),
			(BuiltInCategory.OST_StructuralColumns, "Structural Column"),
			(BuiltInCategory.OST_StructConnections, "Structural Connections"),
			(BuiltInCategory.OST_Floors, "Floor"),
			(BuiltInCategory.OST_Walls, "Wall"),
			(BuiltInCategory.OST_StructuralFoundation, "Structural Foundations"),
			(BuiltInCategory.OST_Rebar, "Structural Rebar")
		}.Select(((BuiltInCategory bic, string name) p) => new JbU6qbTqPD8IyGw2K4rG
		{
			BuiltInCategory = p.bic,
			DisplayName = p.name,
			IsSelected = false
		}).ToList();
	}

	private IList<BuiltInCategory> GpL8zTUPTv()
	{
		return (from JbU6qbTqPD8IyGw2K4rG i in ((ItemsControl)CategoryListBox).Items
			where i.IsSelected
			select i.BuiltInCategory).ToList();
	}

	private void yru5VhIplF(object? sender, RoutedEventArgs e)
	{
		LTb5UuOW2P();
	}

	private void xBR5nOHXAM(object sender, RoutedEventArgs e)
	{
		TxtTransparency.Text = Math.Max(0, Math.Min(100, J62534nx7b.Transparency)).ToString();
		wqU5T28Ndr = J62534nx7b.Color;
		SelectedColorPreview.Background = new SolidColorBrush(wqU5T28Ndr);
		oUO5x4wNji();
		LTb5UuOW2P();
	}

	private void W115s6sag3(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)CmbMaterial)?.SelectedItem is yxW0DRTqbY2HpaUyk0J9 yxW0DRTqbY2HpaUyk0J10) || yxW0DRTqbY2HpaUyk0J10.Id.bqynAg4Pog4() == ElementId.InvalidElementId.bqynAg4Pog4())
		{
			System.Windows.MessageBox.Show("Chọn vật liệu cần gán.");
			return;
		}
		Autodesk.Revit.DB.View view = ArC5N2ejRE?.ActiveView;
		if (view == null)
		{
			System.Windows.MessageBox.Show("No active view.");
			return;
		}
		List<ElementId> list = (from Gf8BEgTqxePc2RYWVYTT i in ((MultiSelector)CategoryPreviewGrid).SelectedItems
			where i != null && i.Id.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4()
			select i.Id).Distinct().ToList();
		List<Element> list3;
		if (list.Count <= 0)
		{
			IList<BuiltInCategory> list2 = GpL8zTUPTv();
			if (list2.Count == 0)
			{
				System.Windows.MessageBox.Show(Strings.Common_Msg_SelectRowOrCategory);
				return;
			}
			FilteredElementCollector filteredElementCollector = new FilteredElementCollector(AyG5cpRcfC, view.Id);
			HashSet<ElementId> dMUTq60RDdR = new HashSet<ElementId>(list2.Select((BuiltInCategory bic) => ElementIdCompat.KSInAEUoaV8((int)bic)));
			list3 = (from element in filteredElementCollector.WhereElementIsNotElementType()
				where element.Category != null && dMUTq60RDdR.Contains(element.Category.Id)
				select element).ToList();
		}
		else
		{
			list3 = (from elementId_0 in list
				select AyG5cpRcfC.GetElement(elementId_0) into el
				where el != null
				select el).ToList();
		}
		if (list3.Count != 0)
		{
			using (Transaction transaction = new Transaction(AyG5cpRcfC, "Assign Material (Batch)"))
			{
				transaction.Start();
				int num = 0;
				int num2 = 0;
				foreach (Element item in list3)
				{
					if (!zSd5H6Tfio(item, yxW0DRTqbY2HpaUyk0J10.Id))
					{
						num2++;
					}
					else
					{
						num++;
					}
				}
				transaction.Commit();
				System.Windows.MessageBox.Show($"Đã gán vật liệu cho {num} phần tử. Bỏ qua {num2} phần tử (không có tham số vật liệu có thể ghi).");
			}
			LTb5UuOW2P();
		}
		else
		{
			System.Windows.MessageBox.Show("Không tìm thấy phần tử phù hợp trong View hiện tại.");
		}
	}

	private bool zSd5H6Tfio(Element element_0, ElementId elementId_0)
	{
		BuiltInParameter[] eem5ZLKtIf = Eem5ZLKtIf;
		int num = 0;
		Parameter parameter;
		while (true)
		{
			if (num < eem5ZLKtIf.Length)
			{
				BuiltInParameter parameterId = eem5ZLKtIf[num];
				parameter = element_0.get_Parameter(parameterId);
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.ElementId)
				{
					break;
				}
				num++;
				continue;
			}
			ElementId typeId = element_0.GetTypeId();
			if (typeId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4())
			{
				Element element = element_0.Document.GetElement(typeId);
				if (element != null)
				{
					eem5ZLKtIf = Eem5ZLKtIf;
					foreach (BuiltInParameter parameterId2 in eem5ZLKtIf)
					{
						Parameter parameter2 = element.get_Parameter(parameterId2);
						if (parameter2 != null && !parameter2.IsReadOnly && parameter2.StorageType == StorageType.ElementId)
						{
							return parameter2.Set(elementId_0);
						}
					}
					if (element is HostObjAttributes hostObjAttributes)
					{
						try
						{
							CompoundStructure compoundStructure = hostObjAttributes.GetCompoundStructure();
							if (compoundStructure != null)
							{
								IList<CompoundStructureLayer> layers = compoundStructure.GetLayers();
								if (layers != null && layers.Count > 0)
								{
									int num2 = -1;
									double num3 = -1.0;
									for (int i = 0; i < layers.Count; i++)
									{
										CompoundStructureLayer compoundStructureLayer = layers[i];
										if (compoundStructureLayer.Function != MaterialFunctionAssignment.Structure)
										{
											if (!(compoundStructureLayer.Width <= num3))
											{
												num3 = compoundStructureLayer.Width;
												num2 = i;
											}
											continue;
										}
										num2 = i;
										break;
									}
									if (num2 >= 0)
									{
										if (compoundStructure.GetMaterialId(num2).bqynAg4Pog4() != elementId_0.bqynAg4Pog4())
										{
											compoundStructure.SetMaterialId(num2, elementId_0);
											hostObjAttributes.SetCompoundStructure(compoundStructure);
										}
										return true;
									}
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			return false;
		}
		return parameter.Set(elementId_0);
	}

	private void LTb5UuOW2P()
	{
		Autodesk.Revit.DB.View view = ArC5N2ejRE?.ActiveView;
		if (view == null)
		{
			((ItemsControl)CategoryPreviewGrid).ItemsSource = new List<Gf8BEgTqxePc2RYWVYTT>();
			return;
		}
		IList<BuiltInCategory> list = GpL8zTUPTv();
		if (list.Count == 0)
		{
			((ItemsControl)CategoryPreviewGrid).ItemsSource = new List<Gf8BEgTqxePc2RYWVYTT>();
			return;
		}
		HashSet<ElementId> U16TqX6sP5u = new HashSet<ElementId>(list.Select((BuiltInCategory bic) => ElementIdCompat.KSInAEUoaV8((int)bic)));
		List<Element> list2 = (from e in new FilteredElementCollector(AyG5cpRcfC, view.Id).WhereElementIsNotElementType()
			where e.Category != null && U16TqX6sP5u.Contains(e.Category.Id)
			select e).ToList();
		List<Gf8BEgTqxePc2RYWVYTT> list3 = new List<Gf8BEgTqxePc2RYWVYTT>();
		foreach (Element item in list2)
		{
			if (item == null)
			{
				continue;
			}
			ElementType elementType = null;
			try
			{
				ElementId typeId = item.GetTypeId();
				if (typeId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4())
				{
					elementType = AyG5cpRcfC.GetElement(typeId) as ElementType;
				}
			}
			catch
			{
			}
			object obj2;
			if (elementType == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = elementType.Name;
				if (obj2 != null)
				{
					goto IL_00b2;
				}
			}
			obj2 = item.Name ?? "(Type)";
			goto IL_00b2;
			IL_00b2:
			string type = (string)obj2;
			string text = jKP5L3PtNL(item, BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
			if (string.IsNullOrWhiteSpace(text))
			{
				text = jKP5L3PtNL(item, BuiltInParameter.MATERIAL_ID_PARAM);
				if (string.IsNullOrWhiteSpace(text) && elementType != null)
				{
					text = jKP5L3PtNL(elementType, BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
				}
			}
			string text2 = jKP5L3PtNL(item, BuiltInParameter.DOOR_NUMBER);
			if (string.IsNullOrWhiteSpace(text2) && elementType != null)
			{
				text2 = jKP5L3PtNL(elementType, BuiltInParameter.WINDOW_TYPE_ID);
			}
			string text3 = jKP5L3PtNL(item, BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (string.IsNullOrWhiteSpace(text3) && elementType != null)
			{
				text3 = jKP5L3PtNL(elementType, BuiltInParameter.ALL_MODEL_TYPE_COMMENTS);
			}
			Gf8BEgTqxePc2RYWVYTT gf8BEgTqxePc2RYWVYTT = new Gf8BEgTqxePc2RYWVYTT
			{
				IsSelected = false,
				Type = type
			};
			Category category = item.Category;
			object obj3;
			if (category != null)
			{
				obj3 = category.Name;
				if (obj3 != null)
				{
					goto IL_013e;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = string.Empty;
			goto IL_013e;
			IL_013e:
			gf8BEgTqxePc2RYWVYTT.Category = (string)obj3;
			gf8BEgTqxePc2RYWVYTT.Material = text;
			gf8BEgTqxePc2RYWVYTT.Mark = text2;
			gf8BEgTqxePc2RYWVYTT.Comment = text3;
			gf8BEgTqxePc2RYWVYTT.Id = item.Id;
			list3.Add(gf8BEgTqxePc2RYWVYTT);
		}
		((ItemsControl)CategoryPreviewGrid).ItemsSource = list3.OrderBy((Gf8BEgTqxePc2RYWVYTT i) => i.Type).ToList();
	}

	private static string jKP5L3PtNL(Element element_0, BuiltInParameter builtInParameter_1)
	{
		Parameter parameter = element_0.get_Parameter(builtInParameter_1);
		if (parameter == null)
		{
			return string.Empty;
		}
		if (parameter.StorageType == StorageType.String)
		{
			return parameter.AsString() ?? string.Empty;
		}
		object obj;
		if (parameter.StorageType == StorageType.ElementId)
		{
			ElementId elementId = parameter.AsElementId();
			if (elementId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4())
			{
				Element element = element_0.Document.GetElement(elementId);
				if (element != null)
				{
					obj = element.Name;
					if (obj != null)
					{
						goto IL_002e;
					}
				}
				else
				{
					obj = null;
				}
				obj = string.Empty;
				goto IL_002e;
			}
		}
		try
		{
			return parameter.AsValueString() ?? string.Empty;
		}
		catch
		{
			return string.Empty;
		}
		IL_002e:
		return (string)obj;
	}

	private void Xcg5CsIKrV(object sender, RoutedEventArgs e)
	{
		oUO5x4wNji();
		LTb5UuOW2P();
	}

	private void Ynx5iQlMCl(object sender, RoutedEventArgs e)
	{
		try
		{
			using ColorDialog colorDialog = new ColorDialog();
			colorDialog.AllowFullOpen = true;
			colorDialog.AnyColor = true;
			colorDialog.FullOpen = true;
			System.Drawing.Color color = System.Drawing.Color.FromArgb(wqU5T28Ndr.A, wqU5T28Ndr.R, wqU5T28Ndr.G, wqU5T28Ndr.B);
			colorDialog.Color = color;
			if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
			{
				wqU5T28Ndr = System.Windows.Media.Color.FromArgb(byte.MaxValue, colorDialog.Color.R, colorDialog.Color.G, colorDialog.Color.B);
				SelectedColorPreview.Background = new SolidColorBrush(wqU5T28Ndr);
			}
		}
		catch
		{
			oUO5x4wNji();
		}
		LTb5UuOW2P();
	}

	private void c4m5e8rQcc(object sender, RoutedEventArgs e)
	{
		Autodesk.Revit.DB.View view = ArC5N2ejRE?.ActiveView;
		if (view == null)
		{
			System.Windows.MessageBox.Show("No active view.");
			return;
		}
		if (!int.TryParse(TxtTransparency.Text, out var result))
		{
			result = 0;
		}
		result = Math.Max(0, Math.Min(100, result));
		ElementId elementId = hLw5MKRN5P(AyG5cpRcfC);
		using (Transaction transaction = new Transaction(AyG5cpRcfC, "Apply Category Appearance"))
		{
			transaction.Start();
			List<ElementId> list = (from Gf8BEgTqxePc2RYWVYTT i in ((MultiSelector)CategoryPreviewGrid).SelectedItems
				where i != null && i.Id.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4()
				select i.Id).Distinct().ToList();
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings().SetSurfaceTransparency(result);
			if (wqU5T28Ndr.A > 0 || wqU5T28Ndr == Colors.Transparent)
			{
				Autodesk.Revit.DB.Color color = new Autodesk.Revit.DB.Color(wqU5T28Ndr.R, wqU5T28Ndr.G, wqU5T28Ndr.B);
				overrideGraphicSettings = overrideGraphicSettings.SetProjectionLineColor(color);
				overrideGraphicSettings = overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
				if (elementId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4())
				{
					overrideGraphicSettings = overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId);
				}
			}
			if (list.Count > 0)
			{
				foreach (ElementId item in list)
				{
					view.SetElementOverrides(item, overrideGraphicSettings);
				}
			}
			else
			{
				IList<BuiltInCategory> list2 = GpL8zTUPTv();
				if (list2.Count == 0)
				{
					System.Windows.MessageBox.Show(Strings.Common_Msg_SelectRowOrCategory);
					transaction.RollBack();
					return;
				}
				foreach (BuiltInCategory item2 in list2)
				{
					Category category = AyG5cpRcfC.Settings.Categories.get_Item(item2);
					if (category != null)
					{
						view.SetCategoryOverrides(category.Id, overrideGraphicSettings);
					}
				}
			}
			transaction.Commit();
		}
		LTb5UuOW2P();
	}

	private void XUU5ldmQ48(object sender, RoutedEventArgs e)
	{
		Autodesk.Revit.DB.View view = ArC5N2ejRE?.ActiveView;
		if (view == null)
		{
			System.Windows.MessageBox.Show("No active view.");
			return;
		}
		using (Transaction transaction = new Transaction(AyG5cpRcfC, "Reset Category Appearance"))
		{
			transaction.Start();
			List<ElementId> list = (from Gf8BEgTqxePc2RYWVYTT i in ((MultiSelector)CategoryPreviewGrid).SelectedItems
				where i != null && i.Id.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4()
				select i.Id).Distinct().ToList();
			if (list.Count <= 0)
			{
				IList<BuiltInCategory> list2 = GpL8zTUPTv();
				if (list2.Count == 0)
				{
					System.Windows.MessageBox.Show(Strings.Common_Msg_SelectRowOrCategory);
					transaction.RollBack();
					return;
				}
				foreach (BuiltInCategory item in list2)
				{
					Category category = AyG5cpRcfC.Settings.Categories.get_Item(item);
					if (category != null)
					{
						view.SetCategoryOverrides(category.Id, new OverrideGraphicSettings());
					}
				}
			}
			else
			{
				foreach (ElementId item2 in list)
				{
					view.SetElementOverrides(item2, new OverrideGraphicSettings());
				}
			}
			transaction.Commit();
		}
		LTb5UuOW2P();
	}

	private static ElementId hLw5MKRN5P(Document document_1)
	{
		FillPatternElement? fillPatternElement = new FilteredElementCollector(document_1).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement f) => f.GetFillPattern() != null && f.GetFillPattern().IsSolidFill);
		object obj;
		if (fillPatternElement != null)
		{
			obj = fillPatternElement.Id;
			if (obj != null)
			{
				goto IL_0055;
			}
		}
		else
		{
			obj = null;
		}
		obj = ElementId.InvalidElementId;
		goto IL_0055;
		IL_0055:
		return (ElementId)obj;
	}

	private void kZX59bS4WM(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private static void oUO5x4wNji()
	{
		try
		{
			SystemSounds.Asterisk.Play();
		}
		catch
		{
		}
	}


	static CategoryAppearanceWindow()
	{
		Eem5ZLKtIf = new BuiltInParameter[2]
		{
			BuiltInParameter.STRUCTURAL_MATERIAL_PARAM,
			BuiltInParameter.MATERIAL_ID_PARAM
		};
	}

	[CompilerGenerated]
	private Element aqe5mkVeTb(ElementId elementId_0)
	{
		return AyG5cpRcfC.GetElement(elementId_0);
	}

	internal static bool XLQAMTh7yF87t0Iq9jJA()
	{
		return DwUjsBh7INPJbPKHdIOk == null;
	}
}

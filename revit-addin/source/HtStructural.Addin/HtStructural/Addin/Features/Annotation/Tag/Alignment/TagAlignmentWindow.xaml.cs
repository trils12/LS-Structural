using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Annotation.Tag.Alignment;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class TagAlignmentWindow : BaseWindow, IComponentConnector
{
	private UIApplication mt3DHW3o0B;

	private UIDocument BTQDUC5HrI;

	private Document gJZDLPGF5d;

	private TagAlignmentHandler HArDCleTx5;

	private ExternalEvent FpsDiw0sgi;

	private readonly ObservableCollection<TagCategoryItem> rgSDep5OVI = new ObservableCollection<TagCategoryItem>();

	private readonly ObservableCollection<TagFamilySymbolItem> C8XDliKQAC = new ObservableCollection<TagFamilySymbolItem>();

	private readonly ObservableCollection<TagCategoryItem> tbyDMJo06c = new ObservableCollection<TagCategoryItem>();

	private readonly ObservableCollection<TagFamilySymbolItem> bXeD9T70dH = new ObservableCollection<TagFamilySymbolItem>();

	private readonly ObservableCollection<TagCategoryItem> kPGDxoJKgB = new ObservableCollection<TagCategoryItem>();

	private readonly ObservableCollection<TagFamilySymbolItem> hLvDm9qtq1 = new ObservableCollection<TagFamilySymbolItem>();

	private readonly ObservableCollection<TagCategoryItem> UnCDjkNs5s = new ObservableCollection<TagCategoryItem>();

	private readonly ObservableCollection<TagFamilySymbolItem> hSjDN8MtwF = new ObservableCollection<TagFamilySymbolItem>();

	private readonly ObservableCollection<TagCategoryItem> lfCDc8PEly = new ObservableCollection<TagCategoryItem>();

	private readonly ObservableCollection<TagFamilySymbolItem> tuZDTR8ZLG = new ObservableCollection<TagFamilySymbolItem>();

	private readonly ObservableCollection<TagCategoryItem> ug0D3EAmj1 = new ObservableCollection<TagCategoryItem>();

	private readonly ObservableCollection<TagFamilySymbolItem> idRDZ1b1ZI = new ObservableCollection<TagFamilySymbolItem>();

	private string Tc6DPuR0U0 = "UpperRight";

	private string kJDDRr5PIO = "Top";

	private string nDCDJhNX7s = "Horizontal";

	private string FN0DDrJeBu = "Column";

	private HashSet<string> s6nDbgWQkV = new HashSet<string>();

	private HashSet<string> VKRDv64ssv = new HashSet<string>();

	private readonly Dictionary<string, string> RRADBVuUXA = new Dictionary<string, string>
	{
		{ "Column", "UpperRight" },
		{ "Wall", "UpperRight" },
		{ "Foundation", "UpperRight" },
		{ "Pile", "UpperRight" }
	};

	private bool CG8DGOisaY;

	internal static object Wk953Rh5myZxMl25meId;

	public TagAlignmentWindow(UIApplication uiapplication_1)
	{
		mt3DHW3o0B = uiapplication_1 ?? throw new System.ArgumentNullException("uiApp");
		BTQDUC5HrI = mt3DHW3o0B.ActiveUIDocument ?? throw new System.InvalidOperationException("ActiveUIDocument is null.");
		gJZDLPGF5d = BTQDUC5HrI.Document;
		HArDCleTx5 = new TagAlignmentHandler(this);
		FpsDiw0sgi = ExternalEvent.Create(HArDCleTx5);
		InitializeComponent();
		A8iRjcigAU();
		zrFJ8HSqcu();
		KoZRgRMDCH();
		RASRaYBUM6();
		dRWRKC9V1D();
	}

	private void A8iRjcigAU()
	{
		((ItemsControl)cbColCategory).ItemsSource = rgSDep5OVI;
		((ItemsControl)cbColTag).ItemsSource = C8XDliKQAC;
		LV5RNQbH2N();
		((ItemsControl)cbBeamCategory).ItemsSource = tbyDMJo06c;
		((ItemsControl)cbBeamTag).ItemsSource = bXeD9T70dH;
		((ItemsControl)cbBeamShortSpanTag).ItemsSource = bXeD9T70dH;
		GTiRcHXJAL();
		((ItemsControl)cbWallCategory).ItemsSource = kPGDxoJKgB;
		((ItemsControl)cbWallTag).ItemsSource = hLvDm9qtq1;
		VuJRTiQZkQ();
		((ItemsControl)cbFoundationCategory).ItemsSource = UnCDjkNs5s;
		((ItemsControl)cbFoundationTag).ItemsSource = hSjDN8MtwF;
		qPER3CBnr4();
		((ItemsControl)cbPileCategory).ItemsSource = lfCDc8PEly;
		((ItemsControl)cbPileTag).ItemsSource = tuZDTR8ZLG;
		jBDRZ4GJFm();
		((ItemsControl)cbFloorCategory).ItemsSource = ug0D3EAmj1;
		((ItemsControl)cbFloorTag).ItemsSource = idRDZ1b1ZI;
		mXrRPycqaS();
		((Selector)tabControl).SelectionChanged += agwRXCk97B;
	}

	private void LV5RNQbH2N()
	{
		rgSDep5OVI.Clear();
		foreach (BuiltInCategory item in new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_Columns
		})
		{
			try
			{
				Category category = Category.GetCategory(gJZDLPGF5d, item);
				if (category != null && category.AllowsBoundParameters)
				{
					rgSDep5OVI.Add(new TagCategoryItem
					{
						Name = category.Name,
						Category = category,
						FamilyTag = "Structural Column Tag"
					});
				}
			}
			catch
			{
			}
		}
		if (rgSDep5OVI.Any())
		{
			((Selector)cbColCategory).SelectedIndex = 0;
		}
	}

	private void GTiRcHXJAL()
	{
		tbyDMJo06c.Clear();
		foreach (BuiltInCategory item in new List<BuiltInCategory> { BuiltInCategory.OST_StructuralFraming })
		{
			try
			{
				Category category = Category.GetCategory(gJZDLPGF5d, item);
				if (category != null && category.AllowsBoundParameters)
				{
					tbyDMJo06c.Add(new TagCategoryItem
					{
						Name = category.Name,
						Category = category,
						FamilyTag = "Structural Framing Tag"
					});
				}
			}
			catch
			{
			}
		}
		if (tbyDMJo06c.Any())
		{
			((Selector)cbBeamCategory).SelectedIndex = 0;
		}
	}

	private void VuJRTiQZkQ()
	{
		kPGDxoJKgB.Clear();
		foreach (BuiltInCategory item in new List<BuiltInCategory> { BuiltInCategory.OST_Walls })
		{
			try
			{
				Category category = Category.GetCategory(gJZDLPGF5d, item);
				if (category != null && category.AllowsBoundParameters)
				{
					kPGDxoJKgB.Add(new TagCategoryItem
					{
						Name = category.Name,
						Category = category,
						FamilyTag = "Wall Tag"
					});
				}
			}
			catch
			{
			}
		}
		if (kPGDxoJKgB.Any())
		{
			((Selector)cbWallCategory).SelectedIndex = 0;
		}
	}

	private void qPER3CBnr4()
	{
		UnCDjkNs5s.Clear();
		foreach (BuiltInCategory item in new List<BuiltInCategory> { BuiltInCategory.OST_StructuralFoundation })
		{
			try
			{
				Category category = Category.GetCategory(gJZDLPGF5d, item);
				if (category != null && category.AllowsBoundParameters)
				{
					UnCDjkNs5s.Add(new TagCategoryItem
					{
						Name = category.Name,
						Category = category,
						FamilyTag = "Structural Foundation Tag"
					});
				}
			}
			catch
			{
			}
		}
		if (UnCDjkNs5s.Any())
		{
			((Selector)cbFoundationCategory).SelectedIndex = 0;
		}
	}

	private void jBDRZ4GJFm()
	{
		lfCDc8PEly.Clear();
		foreach (BuiltInCategory item in new List<BuiltInCategory> { BuiltInCategory.OST_StructuralFoundation })
		{
			try
			{
				Category category = Category.GetCategory(gJZDLPGF5d, item);
				if (category != null && category.AllowsBoundParameters)
				{
					lfCDc8PEly.Add(new TagCategoryItem
					{
						Name = category.Name,
						Category = category,
						FamilyTag = "Structural Foundation Tag"
					});
				}
			}
			catch
			{
			}
		}
		if (lfCDc8PEly.Any())
		{
			((Selector)cbPileCategory).SelectedIndex = 0;
		}
	}

	private void mXrRPycqaS()
	{
		ug0D3EAmj1.Clear();
		foreach (BuiltInCategory item in new List<BuiltInCategory> { BuiltInCategory.OST_Floors })
		{
			try
			{
				Category category = Category.GetCategory(gJZDLPGF5d, item);
				if (category != null && category.AllowsBoundParameters)
				{
					ug0D3EAmj1.Add(new TagCategoryItem
					{
						Name = category.Name,
						Category = category,
						FamilyTag = "Floor Tag"
					});
				}
			}
			catch
			{
			}
		}
		if (ug0D3EAmj1.Any())
		{
			((Selector)cbFloorCategory).SelectedIndex = 0;
		}
	}

	private void O87RRv6a4v(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)cbColCategory).SelectedItem is TagCategoryItem { Category: not null } tagCategoryItem2)
		{
			txtColFamilyTag.Text = tagCategoryItem2.FamilyTag;
			QJxRGaMin3(tagCategoryItem2.Category);
		}
	}

	private void tPJRJeURcE(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)cbBeamCategory).SelectedItem is TagCategoryItem { Category: not null } tagCategoryItem2)
		{
			txtBeamFamilyTag.Text = tagCategoryItem2.FamilyTag;
			dPRRhM1SKK(tagCategoryItem2.Category);
		}
	}

	private void P9DRDtG4hX(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)cbWallCategory).SelectedItem is TagCategoryItem { Category: not null } tagCategoryItem2)
		{
			txtWallFamilyTag.Text = tagCategoryItem2.FamilyTag;
			zPmRwLn7P4(tagCategoryItem2.Category);
		}
	}

	private void sB3RbUVZuR(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)cbFoundationCategory).SelectedItem is TagCategoryItem { Category: not null } tagCategoryItem2)
		{
			txtFoundationFamilyTag.Text = tagCategoryItem2.FamilyTag;
			pXbRQ3FKR7(tagCategoryItem2.Category);
		}
	}

	private void gnPRvGsXag(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)cbPileCategory).SelectedItem is TagCategoryItem { Category: not null } tagCategoryItem2)
		{
			txtPileFamilyTag.Text = tagCategoryItem2.FamilyTag;
			XdTR6Ap6v5(tagCategoryItem2.Category);
		}
	}

	private void efiRBDNvVG(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)cbFloorCategory).SelectedItem is TagCategoryItem { Category: not null } tagCategoryItem2)
		{
			txtFloorFamilyTag.Text = tagCategoryItem2.FamilyTag;
			FRxRrSBZjL(tagCategoryItem2.Category);
		}
	}

	private void QJxRGaMin3(Category category_0)
	{
		C8XDliKQAC.Clear();
		foreach (FamilySymbol item in from FamilySymbol s in new FilteredElementCollector(gJZDLPGF5d).OfClass(typeof(FamilySymbol))
			where s.Family != null && s.Family.FamilyCategory != null
			select s)
		{
			string name = item.Family.FamilyCategory.Name;
			if (name.Equals("Structural Column Tags", StringComparison.OrdinalIgnoreCase) || name.Equals("Column Tags", StringComparison.OrdinalIgnoreCase))
			{
				C8XDliKQAC.Add(new TagFamilySymbolItem
				{
					Name = item.Family.Name + " : " + item.Name,
					Symbol = item
				});
			}
			else if (name.IndexOf("Multi-Category Tag", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Generic Tag", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				C8XDliKQAC.Add(new TagFamilySymbolItem
				{
					Name = item.Family.Name + " : " + item.Name + " (Multi)",
					Symbol = item
				});
			}
		}
		if (C8XDliKQAC.Any())
		{
			((Selector)cbColTag).SelectedIndex = 0;
		}
	}

	private void dPRRhM1SKK(Category category_0)
	{
		bXeD9T70dH.Clear();
		foreach (FamilySymbol item in from FamilySymbol s in new FilteredElementCollector(gJZDLPGF5d).OfClass(typeof(FamilySymbol))
			where s.Family != null && s.Family.FamilyCategory != null
			select s)
		{
			string name = item.Family.FamilyCategory.Name;
			if (name.Equals("Structural Framing Tags", StringComparison.OrdinalIgnoreCase) || name.Equals("Framing Tags", StringComparison.OrdinalIgnoreCase) || name.Equals("Beam Tags", StringComparison.OrdinalIgnoreCase))
			{
				bXeD9T70dH.Add(new TagFamilySymbolItem
				{
					Name = item.Family.Name + " : " + item.Name,
					Symbol = item
				});
			}
			else if (name.IndexOf("Multi-Category Tag", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Generic Tag", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				bXeD9T70dH.Add(new TagFamilySymbolItem
				{
					Name = item.Family.Name + " : " + item.Name + " (Multi)",
					Symbol = item
				});
			}
		}
		if (bXeD9T70dH.Any())
		{
			((Selector)cbBeamTag).SelectedIndex = 0;
		}
	}

	private void zPmRwLn7P4(Category category_0)
	{
		hLvDm9qtq1.Clear();
		foreach (FamilySymbol item in from FamilySymbol s in new FilteredElementCollector(gJZDLPGF5d).OfClass(typeof(FamilySymbol))
			where s.Family != null && s.Family.FamilyCategory != null
			select s)
		{
			string name = item.Family.FamilyCategory.Name;
			if (!name.Equals("Wall Tags", StringComparison.OrdinalIgnoreCase))
			{
				if (name.IndexOf("Multi-Category Tag", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Generic Tag", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					hLvDm9qtq1.Add(new TagFamilySymbolItem
					{
						Name = item.Family.Name + " : " + item.Name + " (Multi)",
						Symbol = item
					});
				}
			}
			else
			{
				hLvDm9qtq1.Add(new TagFamilySymbolItem
				{
					Name = item.Family.Name + " : " + item.Name,
					Symbol = item
				});
			}
		}
		if (hLvDm9qtq1.Any())
		{
			((Selector)cbWallTag).SelectedIndex = 0;
		}
	}

	private void pXbRQ3FKR7(Category category_0)
	{
		hSjDN8MtwF.Clear();
		foreach (FamilySymbol item in from FamilySymbol s in new FilteredElementCollector(gJZDLPGF5d).OfClass(typeof(FamilySymbol))
			where s.Family != null && s.Family.FamilyCategory != null
			select s)
		{
			string name = item.Family.FamilyCategory.Name;
			if (name.Equals("Structural Foundation Tags", StringComparison.OrdinalIgnoreCase) || name.Equals("Foundation Tags", StringComparison.OrdinalIgnoreCase))
			{
				hSjDN8MtwF.Add(new TagFamilySymbolItem
				{
					Name = item.Family.Name + " : " + item.Name,
					Symbol = item
				});
			}
			else if (name.IndexOf("Multi-Category Tag", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Generic Tag", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				hSjDN8MtwF.Add(new TagFamilySymbolItem
				{
					Name = item.Family.Name + " : " + item.Name + " (Multi)",
					Symbol = item
				});
			}
		}
		if (hSjDN8MtwF.Any())
		{
			((Selector)cbFoundationTag).SelectedIndex = 0;
		}
	}

	private void XdTR6Ap6v5(Category category_0)
	{
		tuZDTR8ZLG.Clear();
		foreach (FamilySymbol item in from FamilySymbol s in new FilteredElementCollector(gJZDLPGF5d).OfClass(typeof(FamilySymbol))
			where s.Family != null && s.Family.FamilyCategory != null
			select s)
		{
			string name = item.Family.FamilyCategory.Name;
			if (name.Equals("Structural Foundation Tags", StringComparison.OrdinalIgnoreCase) || name.Equals("Foundation Tags", StringComparison.OrdinalIgnoreCase) || name.Equals("Pile Tags", StringComparison.OrdinalIgnoreCase))
			{
				tuZDTR8ZLG.Add(new TagFamilySymbolItem
				{
					Name = item.Family.Name + " : " + item.Name,
					Symbol = item
				});
			}
			else if (name.IndexOf("Multi-Category Tag", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Generic Tag", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				tuZDTR8ZLG.Add(new TagFamilySymbolItem
				{
					Name = item.Family.Name + " : " + item.Name + " (Multi)",
					Symbol = item
				});
			}
		}
		if (tuZDTR8ZLG.Any())
		{
			((Selector)cbPileTag).SelectedIndex = 0;
		}
	}

	private void FRxRrSBZjL(Category category_0)
	{
		idRDZ1b1ZI.Clear();
		ElementId elementId = null;
		try
		{
			elementId = Category.GetCategory(gJZDLPGF5d, BuiltInCategory.OST_FloorTags)?.Id;
		}
		catch
		{
		}
		foreach (FamilySymbol item in from FamilySymbol s in new FilteredElementCollector(gJZDLPGF5d).OfClass(typeof(FamilySymbol))
			where s.Family != null && s.Family.FamilyCategory != null
			select s)
		{
			Category familyCategory = item.Family.FamilyCategory;
			string text = familyCategory.Name ?? string.Empty;
			if ((elementId != null && familyCategory.Id == elementId) || text.Equals("Floor Tags", StringComparison.OrdinalIgnoreCase) || text.Equals("Structural Floor Tags", StringComparison.OrdinalIgnoreCase) || text.Equals("Slab Tags", StringComparison.OrdinalIgnoreCase))
			{
				idRDZ1b1ZI.Add(new TagFamilySymbolItem
				{
					Name = item.Family.Name + " : " + item.Name,
					Symbol = item
				});
			}
			else if (text.IndexOf("Multi-Category Tag", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Generic Tag", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				idRDZ1b1ZI.Add(new TagFamilySymbolItem
				{
					Name = item.Family.Name + " : " + item.Name + " (Multi)",
					Symbol = item
				});
			}
		}
		if (idRDZ1b1ZI.Any())
		{
			((Selector)cbFloorTag).SelectedIndex = 0;
		}
	}

	private void agwRXCk97B(object sender, SelectionChangedEventArgs e)
	{
		if (e.OriginalSource != tabControl || !(((Selector)tabControl).SelectedItem is TabItem { Tag: var tag } tabItem))
		{
			return;
		}
		string text = tag?.ToString();
		if (string.IsNullOrEmpty(text) || Array.IndexOf(TagAlignmentConfigStorage.ElementTypes, text) < 0)
		{
			if (tabItem != tabFloor)
			{
				FN0DDrJeBu = tabItem.Header?.ToString() switch
				{
					"Vách" => "Wall", 
					"Dầm" => "Beam", 
					"Sàn" => "Floor", 
					"Cột" => "Column", 
					"Cọc" => "Pile", 
					"Móng" => "Foundation", 
					_ => "Column", 
				};
				JPkR03B6Uy();
			}
			else
			{
				FN0DDrJeBu = "Floor";
			}
		}
		else
		{
			FN0DDrJeBu = text;
			JPkR03B6Uy();
		}
	}

	private void JPkR03B6Uy()
	{
		if (RRADBVuUXA.TryGetValue(FN0DDrJeBu, out var value) && !string.IsNullOrEmpty(value))
		{
			Tc6DPuR0U0 = value;
			KoZRgRMDCH();
		}
	}

	private void p0kR2QGoyZ(object sender, RoutedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.Button button))
		{
			return;
		}
		object tag = button.Tag;
		object obj;
		if (tag != null)
		{
			obj = tag.ToString();
			if (obj != null)
			{
				goto IL_001c;
			}
		}
		else
		{
			obj = null;
		}
		obj = "UpperRight";
		goto IL_001c;
		IL_001c:
		Tc6DPuR0U0 = (string)obj;
		if (RRADBVuUXA.ContainsKey(FN0DDrJeBu))
		{
			RRADBVuUXA[FN0DDrJeBu] = Tc6DPuR0U0;
		}
		KoZRgRMDCH();
	}

	private void UhkRfBlGFY(object sender, RoutedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.Button button))
		{
			return;
		}
		object tag = button.Tag;
		object obj;
		if (tag != null)
		{
			obj = tag.ToString();
			if (obj != null)
			{
				goto IL_002a;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Top";
		goto IL_002a;
		IL_002a:
		kJDDRr5PIO = (string)obj;
		RASRaYBUM6();
	}

	private void tbERIiEtOj(object sender, RoutedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.Button button))
		{
			return;
		}
		object tag = button.Tag;
		object obj;
		if (tag == null)
		{
			obj = null;
		}
		else
		{
			obj = tag.ToString();
			if (obj != null)
			{
				goto IL_001d;
			}
		}
		obj = "Horizontal";
		goto IL_001d;
		IL_001d:
		nDCDJhNX7s = (string)obj;
		dRWRKC9V1D();
	}

	private void It5Ry15KXf(object sender, RoutedEventArgs e)
	{
		if (pnlShortSpanOptions != null)
		{
			object obj = pnlShortSpanOptions;
			object obj2 = chkBeamShortSpanTag;
			((UIElement)obj).Visibility = ((obj2 == null || ((System.Windows.Controls.Primitives.ToggleButton)obj2).IsChecked != true) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
	}

	private void gEXRSMfjra(object sender, RoutedEventArgs e)
	{
		if (pnlFoundationTypeFilter != null)
		{
			object obj = pnlFoundationTypeFilter;
			object obj2 = chkFoundationTypeFilter;
			((UIElement)obj).Visibility = ((obj2 == null || ((System.Windows.Controls.Primitives.ToggleButton)obj2).IsChecked != true) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
	}

	private void IWmRWPhZGP(object sender, RoutedEventArgs e)
	{
		try
		{
			Autodesk.Revit.DB.View activeView = BTQDUC5HrI.ActiveView;
			List<string> list = (from n in (from n in new FilteredElementCollector(gJZDLPGF5d, activeView.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList()
						.Select((Element element_0) =>
						{
							Element element = gJZDLPGF5d.GetElement(element_0.GetTypeId());
							object obj;
							if (element != null)
							{
								obj = element.Name;
								if (obj != null)
								{
									goto IL_0027;
								}
							}
							else
							{
								obj = null;
							}
							obj = "Unknown";
							goto IL_0027;
							IL_0027:
							return (string)obj;
						})
					where !string.IsNullOrEmpty(n)
					select n).Distinct()
				orderby n
				select n).ToList();
			((System.Windows.Controls.Panel)pnlFoundationTypeList).Children.Clear();
			s6nDbgWQkV.Clear();
			if (list.Count == 0)
			{
				((System.Windows.Controls.Panel)pnlFoundationTypeList).Children.Add(new TextBlock
				{
					Text = Strings.Common_Msg_NoFoundationInView,
					Foreground = Brushes.Gray,
					FontStyle = FontStyles.Italic
				});
				return;
			}
			foreach (string item in list)
			{
				s6nDbgWQkV.Add(item);
				System.Windows.Controls.CheckBox checkBox = new System.Windows.Controls.CheckBox
				{
					Content = item,
					IsChecked = true,
					Margin = new Thickness(2.0),
					Tag = item
				};
				checkBox.Checked += (object obj, RoutedEventArgs e2) =>
				{
					if (obj is System.Windows.Controls.CheckBox { Tag: string tag })
					{
						s6nDbgWQkV.Add(tag);
					}
				};
				checkBox.Unchecked += (object obj, RoutedEventArgs e2) =>
				{
					if (obj is System.Windows.Controls.CheckBox { Tag: string tag })
					{
						s6nDbgWQkV.Remove(tag);
					}
				};
				((System.Windows.Controls.Panel)pnlFoundationTypeList).Children.Add(checkBox);
			}
		}
		catch (Exception)
		{
		}
	}

	private void TG8R8JLrNN(object sender, RoutedEventArgs e)
	{
		foreach (object child in ((System.Windows.Controls.Panel)pnlFoundationTypeList).Children)
		{
			if (child is System.Windows.Controls.CheckBox checkBox)
			{
				checkBox.IsChecked = true;
			}
		}
	}

	private void FiXR5dWHnk(object sender, RoutedEventArgs e)
	{
		foreach (object child in ((System.Windows.Controls.Panel)pnlFoundationTypeList).Children)
		{
			if (child is System.Windows.Controls.CheckBox checkBox)
			{
				checkBox.IsChecked = false;
			}
		}
	}

	private void GQ1RuF0ZYN(object sender, RoutedEventArgs e)
	{
		if (pnlBeamFoundationFilter != null)
		{
			object obj = pnlBeamFoundationFilter;
			object obj2 = chkBeamFoundationFilter;
			((UIElement)obj).Visibility = ((obj2 == null || ((System.Windows.Controls.Primitives.ToggleButton)obj2).IsChecked != true) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
	}

	private void BEdR1oCEOZ(object sender, RoutedEventArgs e)
	{
		try
		{
			Autodesk.Revit.DB.View activeView = BTQDUC5HrI.ActiveView;
			List<string> list = (from n in (from n in new FilteredElementCollector(gJZDLPGF5d, activeView.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList()
						.Select((Element element_0) =>
						{
							Element element = gJZDLPGF5d.GetElement(element_0.GetTypeId());
							object obj;
							if (element != null)
							{
								obj = element.Name;
								if (obj != null)
								{
									goto IL_0027;
								}
							}
							else
							{
								obj = null;
							}
							obj = "Unknown";
							goto IL_0027;
							IL_0027:
							return (string)obj;
						})
					where !string.IsNullOrEmpty(n)
					select n).Distinct()
				orderby n
				select n).ToList();
			((System.Windows.Controls.Panel)pnlBeamFoundationTypeList).Children.Clear();
			VKRDv64ssv.Clear();
			if (list.Count == 0)
			{
				((System.Windows.Controls.Panel)pnlBeamFoundationTypeList).Children.Add(new TextBlock
				{
					Text = Strings.Common_Msg_NoFoundationInView,
					Foreground = Brushes.Gray,
					FontStyle = FontStyles.Italic
				});
				return;
			}
			foreach (string item in list)
			{
				VKRDv64ssv.Add(item);
				System.Windows.Controls.CheckBox checkBox = new System.Windows.Controls.CheckBox
				{
					Content = item,
					IsChecked = true,
					Margin = new Thickness(2.0),
					Tag = item
				};
				checkBox.Checked += (object obj, RoutedEventArgs e2) =>
				{
					if (obj is System.Windows.Controls.CheckBox { Tag: string tag })
					{
						VKRDv64ssv.Add(tag);
					}
				};
				checkBox.Unchecked += (object obj, RoutedEventArgs e2) =>
				{
					if (obj is System.Windows.Controls.CheckBox { Tag: string tag })
					{
						VKRDv64ssv.Remove(tag);
					}
				};
				((System.Windows.Controls.Panel)pnlBeamFoundationTypeList).Children.Add(checkBox);
			}
		}
		catch (Exception)
		{
		}
	}

	private void qHcR7Pxbjm(object sender, RoutedEventArgs e)
	{
		foreach (object child in ((System.Windows.Controls.Panel)pnlBeamFoundationTypeList).Children)
		{
			if (child is System.Windows.Controls.CheckBox checkBox)
			{
				checkBox.IsChecked = true;
			}
		}
	}

	private void HFJRO1dBEu(object sender, RoutedEventArgs e)
	{
		foreach (object child in ((System.Windows.Controls.Panel)pnlBeamFoundationTypeList).Children)
		{
			if (child is System.Windows.Controls.CheckBox checkBox)
			{
				checkBox.IsChecked = false;
			}
		}
	}

	private void GimRqaNf7M()
	{
		KoZRgRMDCH();
	}

	private void KoZRgRMDCH()
	{
		iC5REBkM8f((System.Windows.Controls.Button)btnColUpperLeft, Tc6DPuR0U0 == "UpperLeft");
		iC5REBkM8f((System.Windows.Controls.Button)btnColUpperRight, Tc6DPuR0U0 == "UpperRight");
		iC5REBkM8f((System.Windows.Controls.Button)btnColLowerLeft, Tc6DPuR0U0 == "LowerLeft");
		iC5REBkM8f((System.Windows.Controls.Button)btnColLowerRight, Tc6DPuR0U0 == "LowerRight");
		iC5REBkM8f((System.Windows.Controls.Button)btnWallUpperLeft, Tc6DPuR0U0 == "UpperLeft");
		iC5REBkM8f((System.Windows.Controls.Button)btnWallUpperRight, Tc6DPuR0U0 == "UpperRight");
		iC5REBkM8f((System.Windows.Controls.Button)btnWallLowerLeft, Tc6DPuR0U0 == "LowerLeft");
		iC5REBkM8f((System.Windows.Controls.Button)btnWallLowerRight, Tc6DPuR0U0 == "LowerRight");
		iC5REBkM8f((System.Windows.Controls.Button)btnFoundationUpperLeft, Tc6DPuR0U0 == "UpperLeft");
		iC5REBkM8f((System.Windows.Controls.Button)btnFoundationUpperRight, Tc6DPuR0U0 == "UpperRight");
		iC5REBkM8f((System.Windows.Controls.Button)btnFoundationLowerLeft, Tc6DPuR0U0 == "LowerLeft");
		iC5REBkM8f((System.Windows.Controls.Button)btnFoundationLowerRight, Tc6DPuR0U0 == "LowerRight");
		iC5REBkM8f((System.Windows.Controls.Button)btnPileUpperLeft, Tc6DPuR0U0 == "UpperLeft");
		iC5REBkM8f((System.Windows.Controls.Button)btnPileUpperRight, Tc6DPuR0U0 == "UpperRight");
		iC5REBkM8f((System.Windows.Controls.Button)btnPileLowerLeft, Tc6DPuR0U0 == "LowerLeft");
		iC5REBkM8f((System.Windows.Controls.Button)btnPileLowerRight, Tc6DPuR0U0 == "LowerRight");
	}

	private void RASRaYBUM6()
	{
		iC5REBkM8f((System.Windows.Controls.Button)btnBeamTop, kJDDRr5PIO == "Top");
		iC5REBkM8f((System.Windows.Controls.Button)btnBeamBottom, kJDDRr5PIO == "Bottom");
	}

	private void dRWRKC9V1D()
	{
		iC5REBkM8f((System.Windows.Controls.Button)btnFloorHorizontal, nDCDJhNX7s == "Horizontal");
		iC5REBkM8f((System.Windows.Controls.Button)btnFloorVertical, nDCDJhNX7s == "Vertical");
	}

	private void iC5REBkM8f(System.Windows.Controls.Button button_0, bool bool_2)
	{
		if (button_0 != null)
		{
			if (bool_2)
			{
				button_0.Background = (Brush)FindResource("ModeActiveBrush");
				button_0.BorderBrush = (Brush)FindResource("ModeActiveBorderBrush");
				button_0.BorderThickness = new Thickness(1.5);
				VMSR4PLrWI(button_0, (Brush)FindResource("TextPrimaryBrush"), (Brush)FindResource("TextSecondaryBrush"));
			}
			else
			{
				button_0.Background = (Brush)FindResource("PanelBgBrush");
				button_0.BorderBrush = (Brush)FindResource("BorderBrush");
				button_0.BorderThickness = new Thickness(1.0);
				VMSR4PLrWI(button_0, (Brush)FindResource("TextSecondaryBrush"), (Brush)FindResource("TextSecondaryBrush"));
			}
		}
	}

	private void VMSR4PLrWI(System.Windows.Controls.Button button_0, Brush brush_0, Brush brush_1)
	{
		if (button_0.Content is StackPanel stackPanel)
		{
			List<TextBlock> list = stackPanel.Children.OfType<TextBlock>().ToList();
			if (list.Count > 0)
			{
				list[0].Foreground = brush_0;
			}
			if (list.Count > 1)
			{
				list[1].Foreground = brush_1;
			}
		}
	}

	private void Rh4RorCCV8(object sender, RoutedEventArgs e)
	{
		TagFamilySymbolItem tagFamilySymbolItem2 = FN0DDrJeBu switch
		{
			"Beam" => ((Selector)cbBeamTag).SelectedItem as TagFamilySymbolItem, 
			"Foundation" => ((Selector)cbFoundationTag).SelectedItem as TagFamilySymbolItem, 
			"Column" => ((Selector)cbColTag).SelectedItem as TagFamilySymbolItem, 
			"Pile" => ((Selector)cbPileTag).SelectedItem as TagFamilySymbolItem, 
			"Wall" => ((Selector)cbWallTag).SelectedItem as TagFamilySymbolItem, 
			"Floor" => ((Selector)cbFloorTag).SelectedItem as TagFamilySymbolItem, 
			_ => null, 
		};
		if (tagFamilySymbolItem2 == null || tagFamilySymbolItem2.Symbol == null)
		{
			System.Windows.MessageBox.Show(Strings.Common_Msg_PleaseSelectTagType, Strings.Common_Dialog_Warning, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (zltRzFT8y0() != null)
		{
			HArDCleTx5.Request = TagAlignmentRequestId.Execute;
			FpsDiw0sgi.Raise();
		}
	}

	public void k6DRktn33Z(UIApplication uiapplication_1)
	{
		try
		{
			mt3DHW3o0B = uiapplication_1;
			BTQDUC5HrI = uiapplication_1.ActiveUIDocument;
			gJZDLPGF5d = BTQDUC5HrI.Document;
			string igoTGxHxyR3 = "Column";
			TagFamilySymbolItem zNgTGm2Mdgq = null;
			TagAlignmentParameters rBKTGjxRtNY = null;
			bool h6WTGNRmuDx = false;
			bool aWuTGcPH4YF = false;
			bool huKTGTiMrUC = false;
			string glGTG3UDRMl = "auto";
			BuiltInCategory? NPiTGZW1Z7H = null;
			string vl5TGPRfcPI = "";
			string DyrTGRykiKN = "";
			string xceTGJttrVn = "Top";
			double QMpTGDmOBKJ = 250.0 / 381.0;
			bool zjETGbMuCGV = false;
			double Yo8TGvyidYI = 1000.0;
			TagFamilySymbolItem fnXTGBnguud = null;
			TagOrientation DiTTGGYj9h5 = TagOrientation.Horizontal;
			double v0VTGhox1S5 = 0.0;
			double mFNTGwJlxKK = 0.0;
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				igoTGxHxyR3 = FN0DDrJeBu;
				zNgTGm2Mdgq = FN0DDrJeBu switch
				{
					"Column" => ((Selector)cbColTag).SelectedItem as TagFamilySymbolItem, 
					"Beam" => ((Selector)cbBeamTag).SelectedItem as TagFamilySymbolItem, 
					"Floor" => ((Selector)cbFloorTag).SelectedItem as TagFamilySymbolItem, 
					"Foundation" => ((Selector)cbFoundationTag).SelectedItem as TagFamilySymbolItem, 
					"Pile" => ((Selector)cbPileTag).SelectedItem as TagFamilySymbolItem, 
					"Wall" => ((Selector)cbWallTag).SelectedItem as TagFamilySymbolItem, 
					_ => null, 
				};
				rBKTGjxRtNY = zltRzFT8y0();
				h6WTGNRmuDx = ahOJVhNf2O();
				aWuTGcPH4YF = UUCJn2TXJZ();
				huKTGTiMrUC = ae4JspDNwU();
				glGTG3UDRMl = F8lJH3lPkP();
				NPiTGZW1Z7H = knjJCDaV0v();
				vl5TGPRfcPI = onnJixalld();
				DyrTGRykiKN = Tc6DPuR0U0;
				xceTGJttrVn = kJDDRr5PIO;
				if (FN0DDrJeBu == "Beam" && txtBeamEdgeOffset != null)
				{
					QMpTGDmOBKJ = (double.TryParse(txtBeamEdgeOffset.Text, out var result) ? result : 200.0) / 304.8;
				}
				if (FN0DDrJeBu == "Beam")
				{
					zjETGbMuCGV = ((System.Windows.Controls.Primitives.ToggleButton)chkBeamShortSpanTag)?.IsChecked.GetValueOrDefault() ?? false;
					Yo8TGvyidYI = (double.TryParse(txtBeamShortSpanThreshold?.Text, out var result2) ? result2 : 1000.0);
					fnXTGBnguud = ((Selector)cbBeamShortSpanTag)?.SelectedItem as TagFamilySymbolItem;
				}
				if (FN0DDrJeBu == "Floor")
				{
					DiTTGGYj9h5 = ((nDCDJhNX7s == "Vertical") ? TagOrientation.Vertical : TagOrientation.Horizontal);
					v0VTGhox1S5 = (double.TryParse(txtFloorOffsetX?.Text, out var result3) ? result3 : 0.0) / 304.8;
					mFNTGwJlxKK = ((!double.TryParse(txtFloorOffsetY?.Text, out var result4)) ? 0.0 : result4) / 304.8;
				}
			}));
			if (igoTGxHxyR3 == "Floor")
			{
				if (zNgTGm2Mdgq != null && zNgTGm2Mdgq.Symbol != null)
				{
					E5fRAF0A6u(zNgTGm2Mdgq, h6WTGNRmuDx, aWuTGcPH4YF, huKTGTiMrUC, DiTTGGYj9h5, v0VTGhox1S5, mFNTGwJlxKK);
				}
				return;
			}
			bool EG3TGQQQeEN = false;
			HashSet<string> htFTG6AHDJO = null;
			bool i26TGrXVONW = false;
			HashSet<string> N2BTGX89XgJ = null;
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				if (FN0DDrJeBu == "Foundation")
				{
					object obj5 = chkFoundationTypeFilter;
					if (obj5 != null && ((System.Windows.Controls.Primitives.ToggleButton)obj5).IsChecked == true && s6nDbgWQkV.Count > 0)
					{
						EG3TGQQQeEN = true;
						htFTG6AHDJO = new HashSet<string>(s6nDbgWQkV);
					}
				}
				if (FN0DDrJeBu == "Beam")
				{
					object obj6 = chkBeamFoundationFilter;
					if (obj6 != null && ((System.Windows.Controls.Primitives.ToggleButton)obj6).IsChecked == true && VKRDv64ssv.Count > 0)
					{
						i26TGrXVONW = true;
						N2BTGX89XgJ = new HashSet<string>(VKRDv64ssv);
					}
				}
			}));
			if (zNgTGm2Mdgq == null || rBKTGjxRtNY == null || !NPiTGZW1Z7H.HasValue)
			{
				return;
			}
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				Hide();
			}));
			try
			{
				Category category = Category.GetCategory(gJZDLPGF5d, NPiTGZW1Z7H.Value);
				if (category == null)
				{
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						Show();
					}));
					return;
				}
				ElementId id = category.Id;
				IList<Autodesk.Revit.DB.Reference> list = BTQDUC5HrI.Selection.PickObjects(ObjectType.Element, new TagSelectionFilter(id), "Chọn " + vl5TGPRfcPI + " để tag - Mẫu: " + DyrTGRykiKN);
				if (list == null || list.Count == 0)
				{
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						Show();
					}));
					return;
				}
				using Transaction transaction = new Transaction(gJZDLPGF5d, string.Format(Strings.Common_Msg_CreateTagTransaction, vl5TGPRfcPI, DyrTGRykiKN));
				transaction.Start();
				Autodesk.Revit.DB.View activeView = BTQDUC5HrI.ActiveView;
				int num = 0;
				if (aWuTGcPH4YF)
				{
					HashSet<ElementId> scRTGIDoIoB = list.Select((Autodesk.Revit.DB.Reference r) => r.ElementId).ToHashSet();
					List<ElementId> list2 = (from t in new FilteredElementCollector(gJZDLPGF5d, activeView.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().Where((IndependentTag t) =>
						{
							try
							{
								return t.GetTaggedLocalElementIds().Any((ElementId item) => scRTGIDoIoB.Contains(item));
							}
							catch
							{
								return false;
							}
						})
						select t.Id).ToList();
					if (list2.Count > 0)
					{
						gJZDLPGF5d.Delete(list2);
					}
				}
				foreach (Autodesk.Revit.DB.Reference item in list)
				{
					try
					{
						Element element = gJZDLPGF5d.GetElement(item);
						if (element != null)
						{
							if (!EG3TGQQQeEN || htFTG6AHDJO == null)
							{
								goto IL_022d;
							}
							string text = gJZDLPGF5d.GetElement(element.GetTypeId())?.Name;
							if (text != null && htFTG6AHDJO.Contains(text))
							{
								goto IL_022d;
							}
						}
						continue;
						IL_022d:
						if (FN0DDrJeBu == "Beam")
						{
							foreach (var item2 in p5TJ9bvI6D(element, activeView, i26TGrXVONW ? N2BTGX89XgJ : null))
							{
								var (xyz_, num2, _) = item2;
								if (item2.Item3)
								{
									continue;
								}
								try
								{
									XYZ xyz_2 = PcqJXURjb5(xyz_, activeView);
									XYZ xYZ = tRWJZlqQRx(element, xyz_2, xceTGJttrVn, QMpTGDmOBKJ, activeView);
									if (double.IsNaN(xYZ.X) || double.IsInfinity(xYZ.X))
									{
										continue;
									}
									IndependentTag independentTag = IndependentTag.Create(gJZDLPGF5d, activeView.Id, item, h6WTGNRmuDx, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ);
									if (independentTag == null)
									{
										continue;
									}
									TagFamilySymbolItem tagFamilySymbolItem2 = zNgTGm2Mdgq;
									if (zjETGbMuCGV && fnXTGBnguud != null && !(num2 <= 0.0) && num2 < Yo8TGvyidYI)
									{
										tagFamilySymbolItem2 = fnXTGBnguud;
									}
									independentTag.ChangeTypeId(tagFamilySymbolItem2.Symbol.Id);
									if (h6WTGNRmuDx)
									{
										try
										{
											independentTag.HasLeader = true;
											independentTag.LeaderEndCondition = LeaderEndCondition.Attached;
											independentTag.TagHeadPosition = xYZ;
										}
										catch
										{
										}
									}
									if (huKTGTiMrUC && independentTag.HasLeader)
									{
										try
										{
											independentTag.HasLeader = false;
										}
										catch
										{
										}
									}
									num++;
								}
								catch (Exception)
								{
								}
							}
							continue;
						}
						XYZ xYZ2 = CTAJhURnGn(element);
						if (xYZ2 == null)
						{
							continue;
						}
						XYZ xYZ3 = PcqJXURjb5(xYZ2, activeView);
						dAtJehu02t(element, xYZ3, rBKTGjxRtNY, activeView, glGTG3UDRMl, out var xyz_3, out var xyz_4);
						if (double.IsNaN(xyz_3.X) || double.IsInfinity(xyz_3.X) || double.IsNaN(xyz_4.X) || double.IsInfinity(xyz_4.X))
						{
							continue;
						}
						IndependentTag independentTag2 = IndependentTag.Create(gJZDLPGF5d, activeView.Id, item, h6WTGNRmuDx, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xyz_3);
						if (independentTag2 == null)
						{
							continue;
						}
						independentTag2.ChangeTypeId(zNgTGm2Mdgq.Symbol.Id);
						if (h6WTGNRmuDx)
						{
							try
							{
								if (independentTag2.HasLeader)
								{
									if (!(vl5TGPRfcPI == "móng") && !(vl5TGPRfcPI == "cọc"))
									{
										independentTag2.LeaderEndCondition = LeaderEndCondition.Free;
										XYZ xYZ4 = xYZ3;
										if (glGTG3UDRMl == "center")
										{
											xYZ4 = xYZ3;
										}
										else
										{
											BoundingBoxXYZ boundingBoxXYZ = gJZDLPGF5d.GetElement(item)?.get_BoundingBox(activeView);
											if (boundingBoxXYZ != null)
											{
												XYZ xYZ5 = activeView.RightDirection;
												XYZ xYZ6 = activeView.UpDirection;
												if (activeView is ViewPlan)
												{
													xYZ5 = new XYZ(xYZ5.X, xYZ5.Y, 0.0).Normalize();
													xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, 0.0).Normalize();
												}
												XYZ xYZ7 = boundingBoxXYZ.Max - boundingBoxXYZ.Min;
												double num3 = Math.Abs(xYZ7.DotProduct(xYZ5)) / 2.0;
												double num4 = Math.Abs(xYZ7.DotProduct(xYZ6)) / 2.0;
												switch (glGTG3UDRMl)
												{
												case "left":
													xYZ4 = xYZ3 + -xYZ5 * num3;
													break;
												case "bottom":
													xYZ4 = xYZ3 + -xYZ6 * num4;
													break;
												case "right":
													xYZ4 = xYZ3 + xYZ5 * num3;
													break;
												default:
												{
													XYZ xYZ8 = (DyrTGRykiKN.Contains("Left") ? (-xYZ5) : xYZ5);
													xYZ4 = xYZ3 + xYZ8 * num3;
													break;
												}
												case "top":
													xYZ4 = xYZ3 + xYZ6 * num4;
													break;
												}
											}
										}
										xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, xyz_3.Z);
										XYZ tagHeadPosition = new XYZ(xyz_3.X, xyz_4.Y, xyz_3.Z);
										independentTag2.TagHeadPosition = tagHeadPosition;
										independentTag2.SetLeaderElbow(item, xyz_4);
										independentTag2.SetLeaderEnd(item, xYZ4);
									}
									else
									{
										independentTag2.LeaderEndCondition = LeaderEndCondition.Free;
										XYZ xYZ9;
										if (!(vl5TGPRfcPI == "cọc"))
										{
											xYZ9 = NJ9JNDnUY2(element, xYZ3, DyrTGRykiKN, activeView);
											xYZ9 = new XYZ(xYZ9.X, xYZ9.Y, xyz_3.Z);
											XYZ xYZ10 = activeView.RightDirection;
											XYZ xYZ11 = activeView.UpDirection;
											if (activeView is ViewPlan)
											{
												xYZ10 = new XYZ(xYZ10.X, xYZ10.Y, 0.0).Normalize();
												xYZ11 = new XYZ(xYZ11.X, xYZ11.Y, 0.0).Normalize();
											}
											XYZ xYZ12 = (DyrTGRykiKN.Contains("Left") ? (-xYZ10) : xYZ10);
											XYZ xYZ13 = ((!DyrTGRykiKN.Contains("Upper")) ? (-xYZ11) : xYZ11);
											double num5 = rBKTGjxRtNY.Angle * Math.PI / 180.0;
											double num6 = rBKTGjxRtNY.LandingDistance / 304.8;
											double num7 = rBKTGjxRtNY.HorizontalSpacing / 304.8;
											double num8 = num6 * Math.Cos(num5);
											double num9 = num6 * Math.Sin(num5);
											xyz_4 = xYZ9 + xYZ12 * num8 + xYZ13 * num9;
											xyz_4 = new XYZ(xyz_4.X, xyz_4.Y, xyz_3.Z);
											xyz_3 = xyz_4 + xYZ12 * num7;
											xyz_3 = new XYZ(xyz_3.X, xyz_4.Y, xyz_3.Z);
										}
										else
										{
											xYZ9 = new XYZ(xYZ3.X, xYZ3.Y, xyz_3.Z);
										}
										XYZ tagHeadPosition2 = new XYZ(xyz_3.X, xyz_4.Y, xyz_3.Z);
										independentTag2.TagHeadPosition = tagHeadPosition2;
										independentTag2.SetLeaderElbow(item, xyz_4);
										independentTag2.SetLeaderEnd(item, xYZ9);
									}
								}
							}
							catch
							{
							}
						}
						num++;
						if (huKTGTiMrUC && independentTag2.HasLeader)
						{
							try
							{
								independentTag2.HasLeader = false;
							}
							catch
							{
							}
						}
					}
					catch (Exception)
					{
					}
				}
				transaction.Commit();
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					aV1JWjueCi();
				}));
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			finally
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					Show();
				}));
			}
		}
		catch (Exception ex4)
		{
			Exception ex5 = ex4;
			Exception ex6 = ex5;
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex6.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				Show();
			}));
		}
	}

	private void E5fRAF0A6u(TagFamilySymbolItem tagFamilySymbolItem_0, bool bool_2, bool bool_3, bool bool_4, TagOrientation tagOrientation_0, double double_0, double double_1)
	{
		Autodesk.Revit.DB.View activeView = BTQDUC5HrI.ActiveView;
		if (activeView == null)
		{
			return;
		}
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			Hide();
		}));
		SelectionPromptBanner.Show("TAG SÀN THEO ĐIỂM CHỌN", "Click chọn điểm bất kỳ trên ô sàn để tự tìm Sàn Host và đặt Tag...", "Nhấn ESC để kết thúc");
		try
		{
			TGGRFF3xu9(gJZDLPGF5d, activeView);
			int num = 0;
			while (true)
			{
				XYZ xyz_ = BTQDUC5HrI.Selection.PickPoint(ObjectSnapTypes.None, "Click chọn điểm trên mặt bằng sàn để đặt Tag (Nhấn ESC để kết thúc)");
				Element xFfTG5EAbEA = NklRYoEkNf(gJZDLPGF5d, activeView, xyz_);
				if (xFfTG5EAbEA != null)
				{
					using (Transaction transaction = new Transaction(gJZDLPGF5d, "Tao Tag San Tai Diem Pick"))
					{
						transaction.Start();
						if (bool_3)
						{
							List<ElementId> list = (from t in new FilteredElementCollector(gJZDLPGF5d, activeView.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().Where((IndependentTag t) =>
								{
									try
									{
										return t.GetTaggedLocalElementIds().Contains(xFfTG5EAbEA.Id);
									}
									catch
									{
										return false;
									}
								})
								select t.Id).ToList();
							if (list.Count > 0)
							{
								gJZDLPGF5d.Delete(list);
							}
						}
						XYZ xYZ = activeView.RightDirection;
						XYZ xYZ2 = activeView.UpDirection;
						if (activeView is ViewPlan)
						{
							XYZ xYZ3 = new XYZ(xYZ.X, xYZ.Y, 0.0);
							if (xYZ3.GetLength() > 0.001)
							{
								xYZ = xYZ3.Normalize();
							}
							XYZ xYZ4 = new XYZ(xYZ2.X, xYZ2.Y, 0.0);
							if (xYZ4.GetLength() > 0.001)
							{
								xYZ2 = xYZ4.Normalize();
							}
						}
						XYZ xYZ5 = PcqJXURjb5(xyz_, activeView);
						XYZ xYZ6 = xYZ5 + xYZ * double_0 + xYZ2 * double_1;
						if (tagFamilySymbolItem_0.Symbol != null && !tagFamilySymbolItem_0.Symbol.IsActive)
						{
							tagFamilySymbolItem_0.Symbol.Activate();
						}
						Autodesk.Revit.DB.Reference reference = new Autodesk.Revit.DB.Reference(xFfTG5EAbEA);
						IndependentTag independentTag = IndependentTag.Create(gJZDLPGF5d, activeView.Id, reference, bool_2, TagMode.TM_ADDBY_CATEGORY, tagOrientation_0, xYZ6);
						if (independentTag != null && tagFamilySymbolItem_0.Symbol != null)
						{
							independentTag.ChangeTypeId(tagFamilySymbolItem_0.Symbol.Id);
							if (!bool_2 || !independentTag.HasLeader)
							{
								try
								{
									independentTag.TagHeadPosition = xYZ6;
								}
								catch
								{
								}
							}
							else
							{
								try
								{
									independentTag.LeaderEndCondition = LeaderEndCondition.Free;
									independentTag.SetLeaderEnd(reference, xYZ5);
									independentTag.TagHeadPosition = xYZ6;
								}
								catch
								{
								}
							}
							if (bool_4 && independentTag.HasLeader)
							{
								try
								{
									independentTag.HasLeader = false;
								}
								catch
								{
								}
							}
							num++;
						}
						transaction.Commit();
					}
					SelectionPromptBanner.Show("ĐÃ ĐẶT TAG SÀN", $"Đã đặt Tag #{num} cho sàn [{xFfTG5EAbEA.Name}]. Click điểm tiếp theo...", "Nhấn ESC để kết thúc");
				}
				else
				{
					SelectionPromptBanner.Show("KHÔNG TÌM THẤY SÀN TẠI ĐIỂM PICK", "Điểm vừa chọn không thuộc ô sàn nào (hoặc rơi vào lỗ mở). Hãy click vào trong ô sàn...", "Nhấn ESC để kết thúc");
				}
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				aV1JWjueCi();
				Show();
			}));
		}
	}

	private static void TGGRFF3xu9(Document document_1, Autodesk.Revit.DB.View view_0)
	{
		if (view_0 == null || view_0.SketchPlane != null || !(view_0 is ViewPlan viewPlan))
		{
			return;
		}
		try
		{
			using Transaction transaction = new Transaction(document_1, "Ensure View SketchPlane");
			transaction.Start();
			double z = viewPlan.GenLevel?.Elevation ?? viewPlan.Origin.Z;
			XYZ origin = new XYZ(0.0, 0.0, z);
			using (Plane plane = Plane.CreateByNormalAndOrigin((viewPlan.ViewDirection.GetLength() <= 0.001) ? XYZ.BasisZ : viewPlan.ViewDirection.Normalize(), origin))
			{
				viewPlan.SketchPlane = SketchPlane.Create(document_1, plane);
			}
			transaction.Commit();
		}
		catch
		{
		}
	}

	private static Element? NklRYoEkNf(Document document_1, object object_2, XYZ xyz_0)
	{
		IList<Element> list = new FilteredElementCollector(document_1, ((Element)object_2).Id).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToElements();
		if (list == null || list.Count == 0)
		{
			return null;
		}
		double num = 25.0 / 762.0;
		double num2 = (object_2 as ViewPlan)?.GenLevel?.Elevation ?? xyz_0.Z;
		Element element = null;
		int num3 = -1;
		double num4 = double.MaxValue;
		Element element2 = null;
		int num5 = 0;
		foreach (Element item in list)
		{
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((Autodesk.Revit.DB.View)object_2) ?? item.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ == null || xyz_0.X < boundingBoxXYZ.Min.X - num || xyz_0.X > boundingBoxXYZ.Max.X + num || xyz_0.Y < boundingBoxXYZ.Min.Y - num || xyz_0.Y > boundingBoxXYZ.Max.Y + num)
			{
				continue;
			}
			num5++;
			element2 = item;
			bool bool_ = false;
			if (!s8PRpYHrYP(item, xyz_0.X, xyz_0.Y, boundingBoxXYZ.Min.Z - 10.0, boundingBoxXYZ.Max.Z + 10.0, out var double_, out bool_))
			{
				if (!bool_ && element == null)
				{
					element = item;
				}
				continue;
			}
			Parameter parameter = item.get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL);
			int num6 = ((parameter != null && parameter.AsInteger() == 1) ? 1 : 0);
			double num7 = Math.Abs(double_ - num2);
			if (num6 > num3 || (num6 == num3 && num7 < num4))
			{
				num3 = num6;
				num4 = num7;
				element = item;
			}
		}
		if (element != null)
		{
			return element;
		}
		if (num5 != 1 || element2 == null || WbcRdTTjuG(element2))
		{
			return null;
		}
		return element2;
	}

	private static bool WbcRdTTjuG(Element element_0)
	{
		try
		{
			using Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine,
				ComputeReferences = false
			};
			using GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null)
			{
				return false;
			}
			foreach (GeometryObject item in geometryElement)
			{
				if (item is Solid { Volume: not (<=1E-09) })
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool s8PRpYHrYP(Element element_0, double double_0, double double_1, double double_2, double double_3, out double double_4, out bool bool_2)
	{
		double_4 = 0.0;
		bool_2 = false;
		bool bool_3 = false;
		double double_5 = double.MinValue;
		try
		{
			if (!(double_3 > double_2 + 0.1))
			{
				double_2 -= 20.0;
				double_3 += 20.0;
			}
			using Line curve_ = Line.CreateBound(new XYZ(double_0, double_1, double_2), new XYZ(double_0, double_1, double_3));
			using Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine,
				ComputeReferences = false
			};
			using GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null)
			{
				return false;
			}
			FQLRtDdxSL(geometryElement, curve_, double_0, double_1, ref bool_2, ref bool_3, ref double_5);
		}
		catch
		{
		}
		if (bool_3)
		{
			double_4 = double_5;
		}
		return bool_3;
	}

	private static void FQLRtDdxSL(GeometryElement geometryElement_0, Curve curve_0, double double_0, double double_1, ref bool bool_2, ref bool bool_3, ref double double_2)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is Solid solid && (!(solid.Volume <= 1E-09) || solid.Faces.Size > 0))
			{
				bool_2 = true;
				try
				{
					if (!(solid.Volume <= 1E-09))
					{
						using SolidCurveIntersectionOptions options = new SolidCurveIntersectionOptions();
						using SolidCurveIntersection solidCurveIntersection = solid.IntersectWithCurve(curve_0, options);
						if (solidCurveIntersection == null || solidCurveIntersection.SegmentCount <= 0)
						{
							goto end_IL_0122;
						}
						bool_3 = true;
						for (int i = 0; i < solidCurveIntersection.SegmentCount; i++)
						{
							using Curve curve = solidCurveIntersection.GetCurveSegment(i);
							double z = curve.GetEndPoint(0).Z;
							double z2 = curve.GetEndPoint(1).Z;
							double num = Math.Max(z, z2);
							if (num > double_2)
							{
								double_2 = num;
							}
						}
						goto end_IL_003b;
						end_IL_0122:;
					}
					foreach (Face face in solid.Faces)
					{
						if (!(face is PlanarFace planarFace) || !(Math.Abs(planarFace.FaceNormal.Z) > 0.5))
						{
							continue;
						}
						XYZ point = new XYZ(double_0, double_1, planarFace.Origin.Z);
						IntersectionResult intersectionResult = planarFace.Project(point);
						if (intersectionResult != null && planarFace.IsInside(intersectionResult.UVPoint))
						{
							bool_3 = true;
							if (planarFace.Origin.Z > double_2)
							{
								double_2 = planarFace.Origin.Z;
							}
						}
					}
					end_IL_003b:;
				}
				catch
				{
				}
			}
			else
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				using GeometryElement geometryElement = geometryInstance.GetInstanceGeometry();
				if (geometryElement != null)
				{
					FQLRtDdxSL(geometryElement, curve_0, double_0, double_1, ref bool_2, ref bool_3, ref double_2);
				}
			}
		}
	}

	private TagAlignmentParameters? zltRzFT8y0()
	{
		double result;
		double result2;
		double result3;
		double result4;
		double result5;
		double result6;
		double result7;
		double result8;
		double result9;
		double result10;
		double result11;
		double result12;
		double result13;
		double result14;
		return FN0DDrJeBu switch
		{
			"Beam" => new TagAlignmentParameters
			{
				LandingDistance = 0.0,
				Angle = 0.0,
				VerticalSpacing = 0.0,
				HorizontalSpacing = 0.0
			}, 
			"Foundation" => new TagAlignmentParameters
			{
				LandingDistance = (double.TryParse(txtFoundationDiagonalLength.Text, out result) ? result : 700.0),
				Angle = ((!double.TryParse(txtFoundationAngle.Text, out result2)) ? 45.0 : result2),
				VerticalSpacing = 0.0,
				HorizontalSpacing = (double.TryParse(txtFoundationElbowToTag.Text, out result3) ? result3 : 500.0)
			}, 
			"Floor" => new TagAlignmentParameters
			{
				LandingDistance = 0.0,
				Angle = 0.0,
				VerticalSpacing = (double.TryParse(txtFloorOffsetY?.Text, out result4) ? result4 : 0.0),
				HorizontalSpacing = ((!double.TryParse(txtFloorOffsetX?.Text, out result5)) ? 0.0 : result5)
			}, 
			"Wall" => new TagAlignmentParameters
			{
				LandingDistance = ((!double.TryParse(txtWallDiagonalLength.Text, out result6)) ? 700.0 : result6),
				Angle = ((!double.TryParse(txtWallAngle.Text, out result7)) ? 45.0 : result7),
				VerticalSpacing = 0.0,
				HorizontalSpacing = ((!double.TryParse(txtWallElbowToTag.Text, out result8)) ? 500.0 : result8)
			}, 
			"Pile" => new TagAlignmentParameters
			{
				LandingDistance = (double.TryParse(txtPileDiagonalLength.Text, out result9) ? result9 : 700.0),
				Angle = ((!double.TryParse(txtPileAngle.Text, out result10)) ? 45.0 : result10),
				VerticalSpacing = 0.0,
				HorizontalSpacing = (double.TryParse(txtPileElbowToTag.Text, out result11) ? result11 : 500.0)
			}, 
			"Column" => new TagAlignmentParameters
			{
				LandingDistance = (double.TryParse(txtColDiagonalLength.Text, out result12) ? result12 : 700.0),
				Angle = (double.TryParse(txtColAngle.Text, out result13) ? result13 : 45.0),
				VerticalSpacing = 0.0,
				HorizontalSpacing = ((!double.TryParse(txtColElbowToTag.Text, out result14)) ? 500.0 : result14)
			}, 
			_ => null, 
		};
	}

	private bool ahOJVhNf2O()
	{
		return FN0DDrJeBu switch
		{
			"Column" => ((System.Windows.Controls.Primitives.ToggleButton)chkColAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			"Floor" => ((System.Windows.Controls.Primitives.ToggleButton)chkFloorAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			"Foundation" => ((System.Windows.Controls.Primitives.ToggleButton)chkFoundationAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			"Beam" => ((System.Windows.Controls.Primitives.ToggleButton)chkBeamAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			"Wall" => ((System.Windows.Controls.Primitives.ToggleButton)chkWallAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			"Pile" => ((System.Windows.Controls.Primitives.ToggleButton)chkPileAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			_ => true, 
		};
	}

	private bool UUCJn2TXJZ()
	{
		return FN0DDrJeBu switch
		{
			"Beam" => ((System.Windows.Controls.Primitives.ToggleButton)chkBeamDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false, 
			"Column" => ((System.Windows.Controls.Primitives.ToggleButton)chkColDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false, 
			"Pile" => ((System.Windows.Controls.Primitives.ToggleButton)chkPileDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false, 
			"Wall" => ((System.Windows.Controls.Primitives.ToggleButton)chkWallDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false, 
			"Foundation" => ((System.Windows.Controls.Primitives.ToggleButton)chkFoundationDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false, 
			"Floor" => ((System.Windows.Controls.Primitives.ToggleButton)chkFloorDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false, 
			_ => false, 
		};
	}

	private bool ae4JspDNwU()
	{
		return FN0DDrJeBu switch
		{
			"Wall" => ((System.Windows.Controls.Primitives.ToggleButton)chkWallHideLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			"Column" => ((System.Windows.Controls.Primitives.ToggleButton)chkColHideLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			"Pile" => ((System.Windows.Controls.Primitives.ToggleButton)chkPileHideLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			"Beam" => ((System.Windows.Controls.Primitives.ToggleButton)chkBeamHideLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			"Floor" => ((System.Windows.Controls.Primitives.ToggleButton)chkFloorHideLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			"Foundation" => ((System.Windows.Controls.Primitives.ToggleButton)chkFoundationHideLeader)?.IsChecked.GetValueOrDefault() ?? false, 
			_ => false, 
		};
	}

	private string F8lJH3lPkP()
	{
		return DGLJUV9ot2(FN0DDrJeBu);
	}

	private string DGLJUV9ot2(string string_4)
	{
		int selectedIndex;
		if (string_4 == "Column")
		{
			object obj = cbColLeaderSide;
			if (obj != null)
			{
				selectedIndex = ((Selector)obj).SelectedIndex;
				goto IL_001d;
			}
			selectedIndex = 0;
			int num = 0;
		}
		else if (string_4 == "Wall")
		{
			object obj2 = cbWallLeaderSide;
			if (obj2 != null)
			{
				selectedIndex = ((Selector)obj2).SelectedIndex;
				goto IL_001d;
			}
			selectedIndex = 0;
			int num = 0;
		}
		else
		{
			selectedIndex = 0;
			int num = 0;
		}
		goto IL_004f;
		IL_004f:
		return "auto";
		IL_001d:
		switch (selectedIndex)
		{
		case 5:
			return "center";
		case 4:
			return "bottom";
		case 2:
			return "right";
		case 1:
			return "left";
		case 3:
			return "top";
		}
		goto IL_004f;
	}

	private static int xxtJLQigBX(string string_4)
	{
		return string_4 switch
		{
			"left" => 1, 
			"center" => 5, 
			"right" => 2, 
			"bottom" => 4, 
			"top" => 3, 
			_ => 0, 
		};
	}

	private BuiltInCategory? knjJCDaV0v()
	{
		return FN0DDrJeBu switch
		{
			"Column" => (BuiltInCategory?)BuiltInCategory.OST_StructuralColumns, 
			"Beam" => BuiltInCategory.OST_StructuralFraming, 
			"Wall" => BuiltInCategory.OST_Walls, 
			"Foundation" => BuiltInCategory.OST_StructuralFoundation, 
			"Pile" => BuiltInCategory.OST_StructuralFoundation, 
			"Floor" => BuiltInCategory.OST_Floors, 
			_ => null, 
		};
	}

	private string onnJixalld()
	{
		return FN0DDrJeBu switch
		{
			"Beam" => "dầm", 
			"Column" => "cột", 
			"Pile" => "cọc", 
			"Floor" => "sàn", 
			"Wall" => "vách", 
			"Foundation" => "móng", 
			_ => "phần tử", 
		};
	}

	private void dAtJehu02t(Element element_0, XYZ xyz_0, TagAlignmentParameters tagAlignmentParameters_0, Autodesk.Revit.DB.View view_0, string string_4, out XYZ xyz_1, out XYZ xyz_2)
	{
		double double_ = tagAlignmentParameters_0.LandingDistance / 304.8;
		double double_2 = tagAlignmentParameters_0.VerticalSpacing / 304.8;
		double double_3 = tagAlignmentParameters_0.HorizontalSpacing / 304.8;
		double double_4 = tagAlignmentParameters_0.Angle * Math.PI / 180.0;
		double z = xyz_0.Z;
		switch (FN0DDrJeBu)
		{
		case "Column":
			MWaJlKPy5Y(element_0, xyz_0, double_, double_2, double_3, double_4, view_0, string_4, out xyz_1, out xyz_2);
			break;
		case "Foundation":
		case "Pile":
			MWaJlKPy5Y(element_0, xyz_0, double_, double_2, double_3, double_4, view_0, "auto", out xyz_1, out xyz_2);
			break;
		default:
			MWaJlKPy5Y(element_0, xyz_0, double_, double_2, double_3, double_4, view_0, "auto", out xyz_1, out xyz_2);
			break;
		case "Wall":
			MWaJlKPy5Y(element_0, xyz_0, double_, double_2, double_3, double_4, view_0, string_4, out xyz_1, out xyz_2);
			break;
		case "Beam":
			B84JMF6Frm(element_0, xyz_0, double_, double_2, double_3, double_4, view_0, out xyz_1, out xyz_2);
			break;
		}
		xyz_1 = new XYZ(xyz_1.X, xyz_1.Y, z);
		xyz_2 = new XYZ(xyz_2.X, xyz_2.Y, z);
	}

	private void MWaJlKPy5Y(Element element_0, XYZ xyz_0, double double_0, double double_1, double double_2, double double_3, Autodesk.Revit.DB.View view_0, string string_4, out XYZ xyz_1, out XYZ xyz_2)
	{
		XYZ xYZ = view_0.RightDirection;
		XYZ xYZ2 = view_0.UpDirection;
		if (view_0 is ViewPlan)
		{
			xYZ = new XYZ(xYZ.X, xYZ.Y, 0.0).Normalize();
			xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, 0.0).Normalize();
		}
		string tc6DPuR0U = Tc6DPuR0U0;
		XYZ xYZ3 = ((!(tc6DPuR0U == "UpperLeft") && !(tc6DPuR0U == "LowerLeft")) ? xYZ : (-xYZ));
		XYZ xYZ4 = xYZ3;
		tc6DPuR0U = Tc6DPuR0U0;
		xYZ3 = ((tc6DPuR0U == "UpperLeft" || tc6DPuR0U == "UpperRight") ? xYZ2 : (-xYZ2));
		XYZ xYZ5 = xYZ3;
		XYZ xYZ6 = xyz_0;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0);
		if (boundingBoxXYZ != null)
		{
			XYZ xYZ7 = boundingBoxXYZ.Max - boundingBoxXYZ.Min;
			double num = Math.Abs(xYZ7.DotProduct(xYZ)) / 2.0;
			double num2 = Math.Abs(xYZ7.DotProduct(xYZ2)) / 2.0;
			xYZ6 = string_4 switch
			{
				"left" => xyz_0 + -xYZ * num, 
				"right" => xyz_0 + xYZ * num, 
				"center" => xyz_0, 
				"bottom" => xyz_0 + -xYZ2 * num2, 
				"top" => xyz_0 + xYZ2 * num2, 
				_ => xyz_0 + xYZ4 * num + xYZ5 * num2, 
			};
		}
		double num3 = double_0 * Math.Cos(double_3);
		double num4 = double_0 * Math.Sin(double_3);
		xyz_2 = xYZ6 + xYZ4 * num3 + xYZ5 * num4;
		xyz_1 = xyz_2 + xYZ4 * double_2;
	}

	private void B84JMF6Frm(Element element_0, XYZ xyz_0, double double_0, double double_1, double double_2, double double_3, Autodesk.Revit.DB.View view_0, out XYZ xyz_1, out XYZ xyz_2)
	{
		xyz_2 = SgLJBAiGja(xyz_0, double_0, view_0);
		xyz_1 = NNJJGpmgDH(xyz_0, xyz_2, double_1, double_2, double_3, view_0);
	}

	private List<(XYZ, double, bool)> p5TJ9bvI6D(Element element_0, Autodesk.Revit.DB.View view_0, HashSet<string> hashSet_2 = null)
	{
		List<(XYZ, double, bool)> list = new List<(XYZ, double, bool)>();
		if (element_0.Location is LocationCurve { Curve: var curve })
		{
			if (!(curve == null))
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ != null)
				{
					double z = boundingBoxXYZ.Max.Z;
					double z2 = boundingBoxXYZ.Min.Z;
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ endPoint2 = curve.GetEndPoint(1);
					XYZ xYZ = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0);
					if (xYZ.GetLength() >= 0.001)
					{
						xYZ = xYZ.Normalize();
						XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
						double num = Math.Abs((boundingBoxXYZ.Max - boundingBoxXYZ.Min).DotProduct(xYZ2)) / 2.0;
						if (!(num >= 125.0 / 762.0))
						{
							num = 0.49212598425196846;
						}
						List<double> list2 = new List<double> { 0.0, 1.0 };
						List<BoundingBoxXYZ> list3 = new List<BoundingBoxXYZ>();
						try
						{
							double num2 = 2.0;
							BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(new XYZ(boundingBoxXYZ.Min.X - num2, boundingBoxXYZ.Min.Y - num2, z2), new XYZ(boundingBoxXYZ.Max.X + num2, boundingBoxXYZ.Max.Y + num2, z)));
							foreach (Element item2 in new FilteredElementCollector(gJZDLPGF5d).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().WherePasses(filter))
							{
								if (wZSJx4OY14(curve, item2, z, z2, xYZ2, num, out var double_))
								{
									list2.Add(double_);
								}
							}
							foreach (Element item3 in new FilteredElementCollector(gJZDLPGF5d).OfCategory(BuiltInCategory.OST_Walls).WhereElementIsNotElementType().WherePasses(filter))
							{
								if (wZSJx4OY14(curve, item3, z, z2, xYZ2, num, out var double_2))
								{
									list2.Add(double_2);
								}
							}
							foreach (Element item4 in new FilteredElementCollector(gJZDLPGF5d).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().WherePasses(filter))
							{
								if (hashSet_2 != null)
								{
									string text = gJZDLPGF5d.GetElement(item4.GetTypeId())?.Name;
									if (text == null || !hashSet_2.Contains(text))
									{
										continue;
									}
								}
								if (wZSJx4OY14(curve, item4, z, z2, xYZ2, num, out var double_3))
								{
									list2.Add(double_3);
									BoundingBoxXYZ boundingBoxXYZ2 = item4.get_BoundingBox((Autodesk.Revit.DB.View)null);
									if (boundingBoxXYZ2 != null)
									{
										list3.Add(boundingBoxXYZ2);
									}
								}
							}
						}
						catch (Exception)
						{
						}
						list2 = (from p in list2.Distinct()
							orderby p
							select p).ToList();
						for (int num3 = 0; num3 < list2.Count - 1; num3++)
						{
							double num4 = list2[num3];
							double num5 = list2[num3 + 1];
							double parameter = (num4 + num5) / 2.0;
							XYZ xYZ3 = curve.Evaluate(num4, normalized: true);
							XYZ source = curve.Evaluate(num5, normalized: true);
							double num6 = xYZ3.DistanceTo(source) * 304.8;
							if (num6 <= 100.0)
							{
								continue;
							}
							XYZ xYZ4 = curve.Evaluate(parameter, normalized: true);
							bool item = false;
							foreach (BoundingBoxXYZ item5 in list3)
							{
								double num7 = 125.0 / 762.0;
								if (xYZ4.X >= item5.Min.X - num7 && xYZ4.X <= item5.Max.X + num7 && xYZ4.Y >= item5.Min.Y - num7 && !(xYZ4.Y > item5.Max.Y + num7))
								{
									item = true;
									break;
								}
							}
							list.Add((xYZ4, num6, item));
						}
						if (list.Count == 0)
						{
							list.Add((curve.Evaluate(0.5, normalized: true), curve.Length * 304.8, false));
						}
						return list;
					}
					list.Add((curve.Evaluate(0.5, normalized: true), curve.Length * 304.8, false));
					return list;
				}
				list.Add((curve.Evaluate(0.5, normalized: true), curve.Length * 304.8, false));
				return list;
			}
			list.Add((XYZ.Zero, 0.0, false));
			return list;
		}
		BoundingBoxXYZ boundingBoxXYZ3 = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ3 != null)
		{
			list.Add(((boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) / 2.0, 0.0, false));
		}
		return list;
	}

	private bool wZSJx4OY14(Curve curve_0, Element element_0, double double_0, double double_1, XYZ xyz_0, double double_2, out double double_3)
	{
		double_3 = 0.0;
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ != null)
			{
				if ((boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0 <= double_0)
				{
					XYZ xYZ = null;
					if (!(element_0.Location is LocationPoint locationPoint))
					{
						if (!(element_0.Location is LocationCurve locationCurve))
						{
							xYZ = new XYZ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0, (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0, curve_0.GetEndPoint(0).Z);
						}
						else
						{
							XYZ xYZ2 = sjpJjWhJ4P(curve_0, locationCurve.Curve);
							if (xYZ2 != null)
							{
								xYZ = xYZ2;
							}
							else
							{
								XYZ xYZ3 = locationCurve.Curve.Evaluate(0.5, normalized: true);
								xYZ = new XYZ(xYZ3.X, xYZ3.Y, curve_0.GetEndPoint(0).Z);
							}
						}
					}
					else
					{
						xYZ = new XYZ(locationPoint.Point.X, locationPoint.Point.Y, curve_0.GetEndPoint(0).Z);
					}
					if (xYZ != null)
					{
						IntersectionResult intersectionResult = curve_0.Project(xYZ);
						if (intersectionResult != null)
						{
							XYZ xYZPoint = intersectionResult.XYZPoint;
							double length = new XYZ(xYZ.X - xYZPoint.X, xYZ.Y - xYZPoint.Y, 0.0).GetLength();
							double num = 0.0;
							num = Math.Abs((boundingBoxXYZ.Max - boundingBoxXYZ.Min).DotProduct(xyz_0)) / 2.0;
							if (!(num >= 125.0 / 762.0))
							{
								num = 0.49212598425196846;
							}
							double num2 = double_2 + num;
							if (length <= num2)
							{
								double_3 = curve_0.ComputeNormalizedParameter(intersectionResult.Parameter);
								XYZ xYZ4 = curve_0.Evaluate(double_3, normalized: true);
								double num3 = xYZ4.DistanceTo(curve_0.GetEndPoint(0));
								double num4 = xYZ4.DistanceTo(curve_0.GetEndPoint(1));
								double num5 = 0.9842519685039369;
								return !(num3 <= num5) && num4 > num5;
							}
							return false;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private void om4JmU0uDj(Curve curve_0, Element element_0, List<double> list_0)
	{
		try
		{
			XYZ xYZ = null;
			if (!(element_0.Location is LocationPoint locationPoint))
			{
				if (!(element_0.Location is LocationCurve locationCurve))
				{
					BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ != null)
					{
						xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					}
				}
				else
				{
					xYZ = sjpJjWhJ4P(curve_0, locationCurve.Curve);
					if (xYZ == null)
					{
						xYZ = locationCurve.Curve.Evaluate(0.5, normalized: true);
					}
				}
			}
			else
			{
				xYZ = locationPoint.Point;
			}
			if (xYZ == null)
			{
				return;
			}
			IntersectionResult intersectionResult = curve_0.Project(xYZ);
			if (intersectionResult != null)
			{
				double parameter = intersectionResult.Parameter;
				double num = curve_0.ComputeNormalizedParameter(parameter);
				if (num > 0.01 && num < 0.99)
				{
					list_0.Add(num);
				}
			}
		}
		catch
		{
		}
	}

	private XYZ? sjpJjWhJ4P(Curve curve_0, Curve curve_1)
	{
		try
		{
			List<XYZ> list = curve_0.nHrnp71Eh1Q(curve_1);
			if (list.Count > 0)
			{
				return list[0];
			}
		}
		catch
		{
		}
		return null;
	}

	private XYZ NJ9JNDnUY2(Element element_0, XYZ xyz_0, string string_4, Autodesk.Revit.DB.View view_0)
	{
		try
		{
			XYZ xYZ = XYZ.BasisX;
			XYZ xYZ2 = XYZ.BasisY;
			if (view_0 is ViewPlan)
			{
				xYZ = new XYZ(view_0.RightDirection.X, view_0.RightDirection.Y, 0.0);
				xYZ = ((!(xYZ.GetLength() <= 0.001)) ? xYZ.Normalize() : XYZ.BasisX);
				xYZ2 = new XYZ(view_0.UpDirection.X, view_0.UpDirection.Y, 0.0);
				xYZ2 = ((!(xYZ2.GetLength() <= 0.001)) ? xYZ2.Normalize() : XYZ.BasisY);
			}
			XYZ xYZ3 = ((string_4 != null && string_4.Contains("Left")) ? (-xYZ) : xYZ);
			XYZ xYZ4 = ((string_4 != null && string_4.Contains("Upper")) ? xYZ2 : (-xYZ2));
			XYZ xYZ5 = xYZ3 + xYZ4;
			if (!(xYZ5.GetLength() >= 0.001))
			{
				xYZ5 = xYZ3;
			}
			xYZ5 = new XYZ(xYZ5.X, xYZ5.Y, 0.0).Normalize();
			List<(XYZ, XYZ)> list = new List<(XYZ, XYZ)>();
			bool bool_ = view_0 is ViewPlan;
			Options options = new Options
			{
				View = view_0,
				ComputeReferences = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				kXFJcH3As3(geometryElement, list, bool_);
			}
			if (list.Count == 0)
			{
				options = new Options
				{
					ComputeReferences = false,
					DetailLevel = ViewDetailLevel.Fine
				};
				geometryElement = element_0.get_Geometry(options);
				if (geometryElement != null)
				{
					kXFJcH3As3(geometryElement, list, bool_);
				}
			}
			if (list.Count > 0)
			{
				XYZ xYZ6 = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
				XYZ xYZ7 = null;
				double num = 0.0;
				foreach (var item3 in list)
				{
					XYZ item = item3.Item1;
					XYZ item2 = item3.Item2;
					XYZ xYZ8 = r2cJTWt186(xYZ6, xYZ5, new XYZ(item.X, item.Y, 0.0), new XYZ(item2.X, item2.Y, 0.0));
					if (xYZ8 != null)
					{
						double num2 = xYZ6.DistanceTo(xYZ8);
						if (num2 > num && num2 > 25.0 / 762.0)
						{
							num = num2;
							xYZ7 = xYZ8;
						}
					}
				}
				if (xYZ7 != null)
				{
					return new XYZ(xYZ7.X, xYZ7.Y, xyz_0.Z);
				}
			}
		}
		catch (Exception)
		{
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0) ?? element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ != null)
		{
			XYZ xYZ9 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
			XYZ xYZ10 = XYZ.BasisX;
			XYZ xYZ11 = XYZ.BasisY;
			if (view_0 is ViewPlan)
			{
				xYZ10 = new XYZ(view_0.RightDirection.X, view_0.RightDirection.Y, 0.0);
				xYZ10 = ((xYZ10.GetLength() > 0.001) ? xYZ10.Normalize() : XYZ.BasisX);
				xYZ11 = new XYZ(view_0.UpDirection.X, view_0.UpDirection.Y, 0.0);
				xYZ11 = ((xYZ11.GetLength() > 0.001) ? xYZ11.Normalize() : XYZ.BasisY);
			}
			XYZ xYZ12 = boundingBoxXYZ.Max - boundingBoxXYZ.Min;
			double num3 = Math.Abs(xYZ12.DotProduct(xYZ10)) / 2.0;
			double num4 = Math.Abs(xYZ12.DotProduct(xYZ11)) / 2.0;
			XYZ xYZ13 = ((string_4 != null && string_4.Contains("Left")) ? (-xYZ10) : xYZ10);
			XYZ xYZ14 = ((string_4 == null || !string_4.Contains("Upper")) ? (-xYZ11) : xYZ11);
			return new XYZ(xYZ9.X + xYZ13.X * num3 + xYZ14.X * num4, xYZ9.Y + xYZ13.Y * num3 + xYZ14.Y * num4, xyz_0.Z);
		}
		return xyz_0;
	}

	private void kXFJcH3As3(GeometryElement geometryElement_0, List<(XYZ, XYZ)> list_0, bool bool_2)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (!(item is Solid solid2) || solid2.Faces.Size <= 0)
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						if (!(item is Line line))
						{
							if (!(item is Arc arc))
							{
								if (!(item is PolyLine polyLine))
								{
									continue;
								}
								IList<XYZ> coordinates = polyLine.GetCoordinates();
								if (coordinates != null)
								{
									for (int i = 0; i < coordinates.Count - 1; i++)
									{
										list_0.Add((coordinates[i], coordinates[i + 1]));
									}
								}
								continue;
							}
							IList<XYZ> list = arc.Tessellate();
							if (list != null)
							{
								for (int j = 0; j < list.Count - 1; j++)
								{
									list_0.Add((list[j], list[j + 1]));
								}
							}
						}
						else
						{
							list_0.Add((line.GetEndPoint(0), line.GetEndPoint(1)));
						}
					}
					else
					{
						GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
						if (instanceGeometry != null)
						{
							kXFJcH3As3(instanceGeometry, list_0, bool_2);
						}
					}
					continue;
				}
				foreach (Edge edge3 in solid2.Edges)
				{
					try
					{
						IList<XYZ> list2 = edge3.Tessellate();
						if (list2 != null && list2.Count >= 2)
						{
							for (int k = 0; k < list2.Count - 1; k++)
							{
								list_0.Add((list2[k], list2[k + 1]));
							}
						}
					}
					catch
					{
					}
				}
				continue;
			}
			foreach (Edge edge4 in solid.Edges)
			{
				try
				{
					IList<XYZ> list3 = edge4.Tessellate();
					if (list3 == null || list3.Count < 2)
					{
						continue;
					}
					for (int l = 0; l < list3.Count - 1; l++)
					{
						XYZ xYZ = list3[l];
						XYZ xYZ2 = list3[l + 1];
						if (!bool_2)
						{
							if (!(Math.Abs(xYZ2.Z - xYZ.Z) >= 25.0 / 762.0))
							{
								list_0.Add((xYZ, xYZ2));
							}
						}
						else if (Math.Sqrt(Math.Pow(xYZ2.X - xYZ.X, 2.0) + Math.Pow(xYZ2.Y - xYZ.Y, 2.0)) > 0.0032808398950131233)
						{
							list_0.Add((xYZ, xYZ2));
						}
					}
				}
				catch
				{
				}
			}
		}
	}

	private XYZ r2cJTWt186(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double x = xyz_1.X;
		double y = xyz_1.Y;
		double num = xyz_3.X - xyz_2.X;
		double num2 = xyz_3.Y - xyz_2.Y;
		double num3 = x * num2 - y * num;
		if (Math.Abs(num3) >= 1E-10)
		{
			double num4 = xyz_2.X - xyz_0.X;
			double num5 = xyz_2.Y - xyz_0.Y;
			double num6 = (num4 * num2 - num5 * num) / num3;
			double num7 = (num4 * y - num5 * x) / num3;
			if (num6 <= 0.0 || !(num7 >= 0.0) || !(num7 <= 1.0))
			{
				return null;
			}
			return new XYZ(xyz_0.X + num6 * x, xyz_0.Y + num6 * y, 0.0);
		}
		return null;
	}

	private double vCpJ3ILxNo(Element element_0, double double_0)
	{
		double num = 0.0;
		if (element_0 is FamilyInstance familyInstance)
		{
			Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.Y_JUSTIFICATION);
			if (parameter != null && parameter.HasValue)
			{
				int num2 = parameter.AsInteger();
				if (num2 != 1)
				{
					if (num2 == 3)
					{
						num = double_0;
					}
				}
				else
				{
					num = 0.0 - double_0;
				}
			}
			Parameter parameter2 = ((Element)familyInstance).get_Parameter(BuiltInParameter.Y_OFFSET_VALUE);
			if (parameter2 != null && parameter2.HasValue)
			{
				num += parameter2.AsDouble();
			}
		}
		if (element_0.Location is LocationCurve { Curve: var curve })
		{
			XYZ xYZ = curve.GetEndPoint(1) - curve.GetEndPoint(0);
			if (Math.Abs(xYZ.X) < Math.Abs(xYZ.Y))
			{
				if (xYZ.Y < 0.0)
				{
					num = 0.0 - num;
				}
			}
			else if (xYZ.X < 0.0)
			{
				num = 0.0 - num;
			}
		}
		return num;
	}

	private XYZ tRWJZlqQRx(Element element_0, XYZ xyz_0, string string_4, double double_0, Autodesk.Revit.DB.View view_0)
	{
		XYZ xYZ = XYZ.BasisX;
		if (element_0.Location is LocationCurve { Curve: var curve })
		{
			XYZ xYZ2 = curve.GetEndPoint(1) - curve.GetEndPoint(0);
			xYZ = new XYZ(xYZ2.X, xYZ2.Y, 0.0);
			if (xYZ.GetLength() > 0.001)
			{
				xYZ = xYZ.Normalize();
			}
		}
		bool flag = Math.Abs(xYZ.X) >= Math.Abs(xYZ.Y);
		if (Math.Abs(xYZ.X) >= 0.05 && !(Math.Abs(xYZ.Y) < 0.05))
		{
			XYZ xYZ3 = KocJRPHmqm(element_0, view_0);
			double num = pugJJvSqX4(element_0, xYZ3, view_0);
			double num2 = vCpJ3ILxNo(element_0, num);
			if (!(string_4 == "Bottom"))
			{
				return xyz_0 + xYZ3 * (num2 + num + double_0);
			}
			return xyz_0 + xYZ3 * (num2 - num - double_0);
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0) ?? element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (flag)
		{
			double num3 = ((!(string_4 == "Top")) ? (boundingBoxXYZ?.Min.Y ?? xyz_0.Y) : (boundingBoxXYZ?.Max.Y ?? xyz_0.Y));
			double y = ((!(string_4 == "Top")) ? (num3 - double_0) : (num3 + double_0));
			return new XYZ(xyz_0.X, y, xyz_0.Z);
		}
		double num4 = ((string_4 == "Top") ? (boundingBoxXYZ?.Min.X ?? xyz_0.X) : (boundingBoxXYZ?.Max.X ?? xyz_0.X));
		return new XYZ((!(string_4 == "Top")) ? (num4 + double_0) : (num4 - double_0), xyz_0.Y, xyz_0.Z);
	}

	private XYZ AoXJPR4KUu(Element element_0, XYZ xyz_0, string string_4, Autodesk.Revit.DB.View view_0)
	{
		XYZ xYZ = XYZ.BasisX;
		if (element_0.Location is LocationCurve { Curve: var curve })
		{
			XYZ xYZ2 = curve.GetEndPoint(1) - curve.GetEndPoint(0);
			xYZ = new XYZ(xYZ2.X, xYZ2.Y, 0.0);
			if (xYZ.GetLength() > 0.001)
			{
				xYZ = xYZ.Normalize();
			}
		}
		bool flag = Math.Abs(xYZ.X) >= Math.Abs(xYZ.Y);
		if (Math.Abs(xYZ.X) >= 0.05 && !(Math.Abs(xYZ.Y) < 0.05))
		{
			XYZ xYZ3 = KocJRPHmqm(element_0, view_0);
			double num = pugJJvSqX4(element_0, xYZ3, view_0);
			double num2 = vCpJ3ILxNo(element_0, num);
			if (!(string_4 == "Bottom"))
			{
				return xyz_0 + xYZ3 * (num2 + num);
			}
			return xyz_0 + xYZ3 * (num2 - num);
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0) ?? element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (flag)
		{
			double y = ((string_4 == "Top") ? (boundingBoxXYZ?.Max.Y ?? xyz_0.Y) : (boundingBoxXYZ?.Min.Y ?? xyz_0.Y));
			return new XYZ(xyz_0.X, y, xyz_0.Z);
		}
		return new XYZ((!(string_4 == "Top")) ? (boundingBoxXYZ?.Max.X ?? xyz_0.X) : (boundingBoxXYZ?.Min.X ?? xyz_0.X), xyz_0.Y, xyz_0.Z);
	}

	private XYZ KocJRPHmqm(Element element_0, Autodesk.Revit.DB.View view_0)
	{
		XYZ xYZ = XYZ.BasisX;
		if (element_0.Location is LocationCurve { Curve: var curve })
		{
			XYZ xYZ2 = curve.GetEndPoint(1) - curve.GetEndPoint(0);
			xYZ = new XYZ(xYZ2.X, xYZ2.Y, 0.0);
			xYZ = ((!(xYZ.GetLength() >= 0.001)) ? XYZ.BasisX : xYZ.Normalize());
		}
		if (Math.Abs(xYZ.X) < Math.Abs(xYZ.Y))
		{
			if (xYZ.Y < 0.0)
			{
				xYZ = -xYZ;
			}
		}
		else if (!(xYZ.X >= 0.0))
		{
			xYZ = -xYZ;
		}
		return new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
	}

	private double pugJJvSqX4(Element element_0, XYZ xyz_0, Autodesk.Revit.DB.View view_0)
	{
		if (element_0 is FamilyInstance familyInstance)
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
			if (parameter != null && parameter.HasValue && parameter.AsDouble() > 0.0)
			{
				return parameter.AsDouble() / 2.0;
			}
			FamilySymbol symbol = familyInstance.Symbol;
			parameter = ((Element)symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
			if (parameter != null && parameter.HasValue && parameter.AsDouble() > 0.0)
			{
				return parameter.AsDouble() / 2.0;
			}
			string[] array = new string[4] { "b", "B", "Width", "width" };
			foreach (string name in array)
			{
				parameter = symbol.LookupParameter(name);
				if (parameter != null && parameter.HasValue && parameter.AsDouble() > 0.0)
				{
					return parameter.AsDouble() / 2.0;
				}
			}
			Match match = Regex.Match(symbol.Name ?? "", "(\\d+)\\s*[xX×]\\s*(\\d+)");
			if (match.Success && double.TryParse(match.Groups[1].Value, out var result) && result > 0.0)
			{
				return result / 304.8 / 2.0;
			}
		}
		return 125.0 / 381.0;
	}

	private void A24JD5NTC1(XYZ xyz_0, double double_0, double double_1, double double_2, double double_3, Autodesk.Revit.DB.View view_0, out XYZ xyz_1, out XYZ xyz_2)
	{
		xyz_2 = SgLJBAiGja(xyz_0, double_0, view_0);
		xyz_1 = NNJJGpmgDH(xyz_0, xyz_2, double_1, double_2, double_3, view_0);
	}

	private void UctJbNIael(Element element_0, XYZ xyz_0, double double_0, double double_1, double double_2, double double_3, Autodesk.Revit.DB.View view_0, out XYZ xyz_1, out XYZ xyz_2)
	{
		XYZ xyz_3 = E3sJvI9PlU(element_0, xyz_0, view_0);
		xyz_2 = SgLJBAiGja(xyz_3, double_0, view_0);
		xyz_1 = NNJJGpmgDH(xyz_3, xyz_2, double_1, double_2, double_3, view_0);
	}

	private XYZ E3sJvI9PlU(Element element_0, XYZ xyz_0, Autodesk.Revit.DB.View view_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0);
		if (boundingBoxXYZ == null)
		{
			return xyz_0;
		}
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		if (view_0 is ViewPlan)
		{
			rightDirection = new XYZ(rightDirection.X, rightDirection.Y, 0.0).Normalize();
			upDirection = new XYZ(upDirection.X, upDirection.Y, 0.0).Normalize();
		}
		return Tc6DPuR0U0 switch
		{
			"LowerLeft" => new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, xyz_0.Z), 
			"UpperLeft" => new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, xyz_0.Z), 
			"UpperRight" => new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, xyz_0.Z), 
			"LowerRight" => new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, xyz_0.Z), 
			_ => xyz_0, 
		};
	}

	private XYZ SgLJBAiGja(XYZ xyz_0, double double_0, Autodesk.Revit.DB.View view_0)
	{
		XYZ xYZ = view_0.RightDirection;
		if (view_0 is ViewPlan)
		{
			xYZ = new XYZ(xYZ.X, xYZ.Y, 0.0).Normalize();
		}
		switch (Tc6DPuR0U0)
		{
		case "UpperLeft":
		case "LowerLeft":
			return xyz_0 + -xYZ * double_0;
		case "UpperRight":
		case "LowerRight":
			return xyz_0 + xYZ * double_0;
		default:
			return xyz_0 + xYZ * double_0;
		}
	}

	private XYZ NNJJGpmgDH(XYZ xyz_0, XYZ xyz_1, double double_0, double double_1, double double_2, Autodesk.Revit.DB.View view_0)
	{
		XYZ xYZ = view_0.RightDirection;
		XYZ xYZ2 = view_0.UpDirection;
		if (view_0 is ViewPlan)
		{
			xYZ = new XYZ(xYZ.X, xYZ.Y, 0.0).Normalize();
			xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, 0.0).Normalize();
		}
		string tc6DPuR0U = Tc6DPuR0U0;
		XYZ xYZ3 = ((!(tc6DPuR0U == "UpperLeft") && !(tc6DPuR0U == "LowerLeft")) ? xYZ : (-xYZ));
		XYZ xYZ4 = xYZ3;
		tc6DPuR0U = Tc6DPuR0U0;
		xYZ3 = ((tc6DPuR0U == "UpperLeft" || tc6DPuR0U == "UpperRight") ? xYZ2 : (-xYZ2));
		XYZ xYZ5 = xYZ3;
		double num = double_0 * Math.Sin(double_2);
		double num2 = double_0 * Math.Cos(double_2);
		double num3 = Math.Abs((xyz_1 - xyz_0).DotProduct(xYZ4)) + num2;
		double num4 = double_1 - num3;
		if (num4 < 0.0)
		{
			num4 = 0.0;
		}
		return xyz_1 + xYZ5 * num + xYZ4 * num2 + xYZ4 * num4;
	}

	private XYZ? CTAJhURnGn(Element element_0)
	{
		switch (FN0DDrJeBu)
		{
		case "Column":
			return Wu8JwTyIZX(element_0);
		case "Beam":
			return ElxJQ1IPwQ(element_0);
		case "Wall":
			return PQRJ66qFtx(element_0);
		case "Foundation":
		case "Pile":
			return RraJrfPVIX(element_0);
		default:
			return Wu8JwTyIZX(element_0);
		}
	}

	private XYZ? Wu8JwTyIZX(Element element_0)
	{
		if (element_0.Location is LocationPoint locationPoint)
		{
			return locationPoint.Point;
		}
		if (element_0 is FamilyInstance { Location: LocationPoint location })
		{
			return location.Point;
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ == null)
		{
			return null;
		}
		return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
	}

	private XYZ? ElxJQ1IPwQ(Element element_0)
	{
		if (element_0.Location is LocationCurve locationCurve)
		{
			return locationCurve.Curve.Evaluate(0.5, normalized: true);
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ == null)
		{
			return null;
		}
		return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
	}

	private XYZ? PQRJ66qFtx(Element element_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ != null)
		{
			return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		}
		return null;
	}

	private XYZ? RraJrfPVIX(Element element_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ != null)
		{
			return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
		}
		return null;
	}

	private XYZ PcqJXURjb5(XYZ xyz_0, Autodesk.Revit.DB.View view_0)
	{
		if (!(view_0 is ViewPlan { GenLevel: { } genLevel }))
		{
			return xyz_0;
		}
		return new XYZ(xyz_0.X, xyz_0.Y, genLevel.Elevation);
	}

	private void atWJ0EKl7m(object sender, RoutedEventArgs e)
	{
		Close();
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		aV1JWjueCi();
		base.OnClosing(e);
		FpsDiw0sgi?.Dispose();
	}

	private static string WxoJ2oPbiU(string string_4)
	{
		return string_4 switch
		{
			"Wall" => "Vách", 
			"Beam" => "Dầm", 
			"Foundation" => "Móng", 
			"Column" => "Cột", 
			"Floor" => "Sàn", 
			"Pile" => "Cọc", 
			_ => string_4, 
		};
	}

	private void avGJfwaLZS(string string_4)
	{
		if (txtConfigStatus != null)
		{
			((TextBlock)txtConfigStatus).Text = string_4;
			((FrameworkElement)txtConfigStatus).ToolTip = TagAlignmentConfigStorage.TofPdVBorZ();
		}
	}

	private static double cBXJIoyJus(string string_4, double double_0)
	{
		if (!double.TryParse(string_4, out var result))
		{
			return double_0;
		}
		return result;
	}

	private string PN9JyGNXJY(string string_4)
	{
		if (!RRADBVuUXA.TryGetValue(string_4, out var value) || string.IsNullOrEmpty(value))
		{
			return "UpperRight";
		}
		return value;
	}

	private TagAlignmentTabSettings? K1VJSnRy7y(string string_4)
	{
		return string_4 switch
		{
			"Foundation" => new TagAlignmentTabSettings
			{
				AlignmentPattern = PN9JyGNXJY("Foundation"),
				Angle = cBXJIoyJus(txtFoundationAngle.Text, 45.0),
				DiagonalLength = cBXJIoyJus(txtFoundationDiagonalLength.Text, 700.0),
				ElbowToTag = cBXJIoyJus(txtFoundationElbowToTag.Text, 500.0),
				AttachedLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkFoundationAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false),
				KeepSelection = (((System.Windows.Controls.Primitives.ToggleButton)chkFoundationKeepSelection)?.IsChecked.GetValueOrDefault() ?? false),
				DeleteOldTags = (((System.Windows.Controls.Primitives.ToggleButton)chkFoundationDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false),
				HideLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkFoundationHideLeader)?.IsChecked.GetValueOrDefault() ?? false),
				SelectedTagName = (((Selector)cbFoundationTag).SelectedItem as TagFamilySymbolItem)?.Name,
				SelectedCategoryName = (((Selector)cbFoundationCategory).SelectedItem as TagCategoryItem)?.Name,
				UseTypeFilter = (((System.Windows.Controls.Primitives.ToggleButton)chkFoundationTypeFilter)?.IsChecked.GetValueOrDefault() ?? false),
				FilterTypes = s6nDbgWQkV.ToList()
			}, 
			"Floor" => new TagAlignmentTabSettings
			{
				FloorOrientation = nDCDJhNX7s,
				FloorOffsetX = cBXJIoyJus(txtFloorOffsetX?.Text, 0.0),
				FloorOffsetY = cBXJIoyJus(txtFloorOffsetY?.Text, 0.0),
				AttachedLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkFloorAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false),
				DeleteOldTags = (((System.Windows.Controls.Primitives.ToggleButton)chkFloorDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false),
				HideLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkFloorHideLeader)?.IsChecked.GetValueOrDefault() ?? false),
				SelectedTagName = (((Selector)cbFloorTag)?.SelectedItem as TagFamilySymbolItem)?.Name,
				SelectedCategoryName = (((Selector)cbFloorCategory)?.SelectedItem as TagCategoryItem)?.Name
			}, 
			"Pile" => new TagAlignmentTabSettings
			{
				AlignmentPattern = PN9JyGNXJY("Pile"),
				Angle = cBXJIoyJus(txtPileAngle.Text, 45.0),
				DiagonalLength = cBXJIoyJus(txtPileDiagonalLength.Text, 700.0),
				ElbowToTag = cBXJIoyJus(txtPileElbowToTag.Text, 500.0),
				AttachedLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkPileAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false),
				KeepSelection = (((System.Windows.Controls.Primitives.ToggleButton)chkPileKeepSelection)?.IsChecked.GetValueOrDefault() ?? false),
				DeleteOldTags = (((System.Windows.Controls.Primitives.ToggleButton)chkPileDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false),
				HideLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkPileHideLeader)?.IsChecked.GetValueOrDefault() ?? false),
				SelectedTagName = (((Selector)cbPileTag).SelectedItem as TagFamilySymbolItem)?.Name,
				SelectedCategoryName = (((Selector)cbPileCategory).SelectedItem as TagCategoryItem)?.Name
			}, 
			"Wall" => new TagAlignmentTabSettings
			{
				AlignmentPattern = PN9JyGNXJY("Wall"),
				Angle = cBXJIoyJus(txtWallAngle.Text, 45.0),
				DiagonalLength = cBXJIoyJus(txtWallDiagonalLength.Text, 700.0),
				ElbowToTag = cBXJIoyJus(txtWallElbowToTag.Text, 500.0),
				AttachedLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkWallAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false),
				KeepSelection = (((System.Windows.Controls.Primitives.ToggleButton)chkWallKeepSelection)?.IsChecked.GetValueOrDefault() ?? false),
				DeleteOldTags = (((System.Windows.Controls.Primitives.ToggleButton)chkWallDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false),
				HideLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkWallHideLeader)?.IsChecked.GetValueOrDefault() ?? false),
				LeaderSide = DGLJUV9ot2("Wall"),
				SelectedTagName = (((Selector)cbWallTag).SelectedItem as TagFamilySymbolItem)?.Name,
				SelectedCategoryName = (((Selector)cbWallCategory).SelectedItem as TagCategoryItem)?.Name
			}, 
			"Column" => new TagAlignmentTabSettings
			{
				AlignmentPattern = PN9JyGNXJY("Column"),
				Angle = cBXJIoyJus(txtColAngle.Text, 45.0),
				DiagonalLength = cBXJIoyJus(txtColDiagonalLength.Text, 700.0),
				ElbowToTag = cBXJIoyJus(txtColElbowToTag.Text, 500.0),
				AttachedLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkColAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false),
				KeepSelection = (((System.Windows.Controls.Primitives.ToggleButton)chkColKeepSelection)?.IsChecked.GetValueOrDefault() ?? false),
				DeleteOldTags = (((System.Windows.Controls.Primitives.ToggleButton)chkColDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false),
				HideLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkColHideLeader)?.IsChecked.GetValueOrDefault() ?? false),
				LeaderSide = DGLJUV9ot2("Column"),
				SelectedTagName = (((Selector)cbColTag).SelectedItem as TagFamilySymbolItem)?.Name,
				SelectedCategoryName = (((Selector)cbColCategory).SelectedItem as TagCategoryItem)?.Name
			}, 
			"Beam" => new TagAlignmentTabSettings
			{
				BeamSide = kJDDRr5PIO,
				BeamEdgeOffset = cBXJIoyJus(txtBeamEdgeOffset.Text, 200.0),
				AttachedLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkBeamAttachedLeader)?.IsChecked.GetValueOrDefault() ?? false),
				KeepSelection = (((System.Windows.Controls.Primitives.ToggleButton)chkBeamKeepSelection)?.IsChecked.GetValueOrDefault() ?? false),
				DeleteOldTags = (((System.Windows.Controls.Primitives.ToggleButton)chkBeamDeleteOldTags)?.IsChecked.GetValueOrDefault() ?? false),
				HideLeader = (((System.Windows.Controls.Primitives.ToggleButton)chkBeamHideLeader)?.IsChecked.GetValueOrDefault() ?? false),
				SelectedTagName = (((Selector)cbBeamTag).SelectedItem as TagFamilySymbolItem)?.Name,
				SelectedCategoryName = (((Selector)cbBeamCategory).SelectedItem as TagCategoryItem)?.Name,
				UseShortSpanTag = (((System.Windows.Controls.Primitives.ToggleButton)chkBeamShortSpanTag)?.IsChecked.GetValueOrDefault() ?? false),
				ShortSpanThreshold = cBXJIoyJus(txtBeamShortSpanThreshold?.Text, 1000.0),
				ShortSpanTagName = (((Selector)cbBeamShortSpanTag)?.SelectedItem as TagFamilySymbolItem)?.Name,
				UseTypeFilter = (((System.Windows.Controls.Primitives.ToggleButton)chkBeamFoundationFilter)?.IsChecked.GetValueOrDefault() ?? false),
				FilterTypes = VKRDv64ssv.ToList()
			}, 
			_ => null, 
		};
	}

	private void aV1JWjueCi()
	{
		List<string> list = new List<string>();
		string[] elementTypes = TagAlignmentConfigStorage.ElementTypes;
		foreach (string text in elementTypes)
		{
			try
			{
				TagAlignmentConfigStorage.Save(text, K1VJSnRy7y(text));
			}
			catch (Exception)
			{
				list.Add(WxoJ2oPbiU(text));
			}
		}
		try
		{
			TagAlignmentConfigStorage.dvJRnmJCSI(new TagAlignmentGeneralSettings
			{
				LastActiveTab = ((Selector)tabControl).SelectedIndex
			});
		}
		catch (Exception)
		{
		}
		if (list.Count > 0)
		{
			avGJfwaLZS("Lỗi lưu cấu hình: " + string.Join(", ", list));
		}
	}

	private void zrFJ8HSqcu()
	{
		List<string> list = new List<string>();
		int num = 0;
		string[] elementTypes = TagAlignmentConfigStorage.ElementTypes;
		foreach (string text in elementTypes)
		{
			try
			{
				TagAlignmentTabSettings tagAlignmentTabSettings = TagAlignmentConfigStorage.Load(text);
				if (tagAlignmentTabSettings != null)
				{
					u6uJ55MgKN(text, tagAlignmentTabSettings);
					num++;
				}
			}
			catch (Exception)
			{
				list.Add(WxoJ2oPbiU(text));
			}
		}
		try
		{
			TagAlignmentGeneralSettings tagAlignmentGeneralSettings = TagAlignmentConfigStorage.VhbRsexwiL();
			if (tagAlignmentGeneralSettings != null && tagAlignmentGeneralSettings.LastActiveTab >= 0 && tagAlignmentGeneralSettings.LastActiveTab < ((ItemsControl)tabControl).Items.Count)
			{
				((Selector)tabControl).SelectedIndex = tagAlignmentGeneralSettings.LastActiveTab;
			}
		}
		catch (Exception)
		{
		}
		string text2 = (((Selector)tabControl).SelectedItem as TabItem)?.Tag?.ToString();
		if (!string.IsNullOrEmpty(text2))
		{
			FN0DDrJeBu = text2;
		}
		Tc6DPuR0U0 = PN9JyGNXJY(FN0DDrJeBu);
		KoZRgRMDCH();
		RASRaYBUM6();
		dRWRKC9V1D();
		if (list.Count > 0)
		{
			avGJfwaLZS("Lỗi nạp cấu hình: " + string.Join(", ", list));
		}
		else
		{
			avGJfwaLZS((num > 0) ? ("Đã nạp cấu hình - " + TagAlignmentConfigStorage.TofPdVBorZ()) : ("Chưa có cấu hình - " + TagAlignmentConfigStorage.TofPdVBorZ()));
		}
	}

	private void u6uJ55MgKN(string string_4, TagAlignmentTabSettings? s)
	{
		if (s == null)
		{
			return;
		}
		switch (string_4)
		{
		case "Column":
			smfJuVYOLH(s, sliderColAngle, txtColAngle, txtColDiagonalLength, txtColElbowToTag, (System.Windows.Controls.CheckBox)chkColAttachedLeader, (System.Windows.Controls.CheckBox)chkColKeepSelection, (System.Windows.Controls.CheckBox)chkColDeleteOldTags, (System.Windows.Controls.CheckBox)chkColHideLeader, (System.Windows.Controls.ComboBox)cbColCategory, (System.Windows.Controls.ComboBox)cbColTag);
			if (cbColLeaderSide != null)
			{
				((Selector)cbColLeaderSide).SelectedIndex = xxtJLQigBX(s.LeaderSide);
			}
			RRADBVuUXA["Column"] = ((!string.IsNullOrEmpty(s.AlignmentPattern)) ? s.AlignmentPattern : "UpperRight");
			break;
		case "Beam":
			kJDDRr5PIO = ((!string.IsNullOrEmpty(s.BeamSide)) ? s.BeamSide : "Top");
			if (txtBeamEdgeOffset != null)
			{
				txtBeamEdgeOffset.Text = s.BeamEdgeOffset.ToString();
			}
			if (chkBeamAttachedLeader != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)chkBeamAttachedLeader).IsChecked = s.AttachedLeader;
			}
			if (chkBeamKeepSelection != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)chkBeamKeepSelection).IsChecked = s.KeepSelection;
			}
			if (chkBeamDeleteOldTags != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)chkBeamDeleteOldTags).IsChecked = s.DeleteOldTags;
			}
			if (chkBeamHideLeader != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)chkBeamHideLeader).IsChecked = s.HideLeader;
			}
			OodJ70XgSP(cbBeamCategory, s.SelectedCategoryName);
			OodJ70XgSP(cbBeamTag, s.SelectedTagName);
			if (chkBeamShortSpanTag != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)chkBeamShortSpanTag).IsChecked = s.UseShortSpanTag;
			}
			if (txtBeamShortSpanThreshold != null)
			{
				txtBeamShortSpanThreshold.Text = s.ShortSpanThreshold.ToString();
			}
			if (pnlShortSpanOptions != null)
			{
				((UIElement)pnlShortSpanOptions).Visibility = ((!s.UseShortSpanTag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			}
			OodJ70XgSP(cbBeamShortSpanTag, s.ShortSpanTagName);
			ckmJOgyYLn((System.Windows.Controls.CheckBox)chkBeamFoundationFilter, (System.Windows.Controls.Panel)pnlBeamFoundationTypeList, VKRDv64ssv, s.UseTypeFilter, s.FilterTypes);
			RASRaYBUM6();
			break;
		case "Foundation":
			smfJuVYOLH(s, sliderFoundationAngle, txtFoundationAngle, txtFoundationDiagonalLength, txtFoundationElbowToTag, (System.Windows.Controls.CheckBox)chkFoundationAttachedLeader, (System.Windows.Controls.CheckBox)chkFoundationKeepSelection, (System.Windows.Controls.CheckBox)chkFoundationDeleteOldTags, (System.Windows.Controls.CheckBox)chkFoundationHideLeader, (System.Windows.Controls.ComboBox)cbFoundationCategory, (System.Windows.Controls.ComboBox)cbFoundationTag);
			RRADBVuUXA["Foundation"] = (string.IsNullOrEmpty(s.AlignmentPattern) ? "UpperRight" : s.AlignmentPattern);
			ckmJOgyYLn((System.Windows.Controls.CheckBox)chkFoundationTypeFilter, (System.Windows.Controls.Panel)pnlFoundationTypeList, s6nDbgWQkV, s.UseTypeFilter, s.FilterTypes);
			break;
		case "Wall":
			smfJuVYOLH(s, sliderWallAngle, txtWallAngle, txtWallDiagonalLength, txtWallElbowToTag, (System.Windows.Controls.CheckBox)chkWallAttachedLeader, (System.Windows.Controls.CheckBox)chkWallKeepSelection, (System.Windows.Controls.CheckBox)chkWallDeleteOldTags, (System.Windows.Controls.CheckBox)chkWallHideLeader, (System.Windows.Controls.ComboBox)cbWallCategory, (System.Windows.Controls.ComboBox)cbWallTag);
			if (cbWallLeaderSide != null)
			{
				((Selector)cbWallLeaderSide).SelectedIndex = xxtJLQigBX(s.LeaderSide);
			}
			RRADBVuUXA["Wall"] = ((!string.IsNullOrEmpty(s.AlignmentPattern)) ? s.AlignmentPattern : "UpperRight");
			break;
		case "Floor":
			nDCDJhNX7s = ((!string.IsNullOrEmpty(s.FloorOrientation)) ? s.FloorOrientation : "Horizontal");
			if (txtFloorOffsetX != null)
			{
				txtFloorOffsetX.Text = s.FloorOffsetX.ToString();
			}
			if (txtFloorOffsetY != null)
			{
				txtFloorOffsetY.Text = s.FloorOffsetY.ToString();
			}
			if (chkFloorAttachedLeader != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)chkFloorAttachedLeader).IsChecked = s.AttachedLeader;
			}
			if (chkFloorDeleteOldTags != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)chkFloorDeleteOldTags).IsChecked = s.DeleteOldTags;
			}
			if (chkFloorHideLeader != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)chkFloorHideLeader).IsChecked = s.HideLeader;
			}
			OodJ70XgSP(cbFloorCategory, s.SelectedCategoryName);
			OodJ70XgSP(cbFloorTag, s.SelectedTagName);
			dRWRKC9V1D();
			break;
		case "Pile":
			smfJuVYOLH(s, sliderPileAngle, txtPileAngle, txtPileDiagonalLength, txtPileElbowToTag, (System.Windows.Controls.CheckBox)chkPileAttachedLeader, (System.Windows.Controls.CheckBox)chkPileKeepSelection, (System.Windows.Controls.CheckBox)chkPileDeleteOldTags, (System.Windows.Controls.CheckBox)chkPileHideLeader, (System.Windows.Controls.ComboBox)cbPileCategory, (System.Windows.Controls.ComboBox)cbPileTag);
			RRADBVuUXA["Pile"] = (string.IsNullOrEmpty(s.AlignmentPattern) ? "UpperRight" : s.AlignmentPattern);
			break;
		}
	}

	private void smfJuVYOLH(TagAlignmentTabSettings tagAlignmentTabSettings_0, Slider slider_0, System.Windows.Controls.TextBox textBox_0, System.Windows.Controls.TextBox textBox_1, System.Windows.Controls.TextBox textBox_2, System.Windows.Controls.CheckBox checkBox_0, System.Windows.Controls.CheckBox checkBox_1, System.Windows.Controls.CheckBox checkBox_2, System.Windows.Controls.CheckBox checkBox_3, System.Windows.Controls.ComboBox comboBox_0, System.Windows.Controls.ComboBox comboBox_1)
	{
		if (slider_0 == null)
		{
			if (textBox_0 != null)
			{
				textBox_0.Text = tagAlignmentTabSettings_0.Angle.ToString();
			}
		}
		else
		{
			slider_0.Value = Math.Max(slider_0.Minimum, Math.Min(slider_0.Maximum, tagAlignmentTabSettings_0.Angle));
		}
		if (textBox_1 != null)
		{
			textBox_1.Text = tagAlignmentTabSettings_0.DiagonalLength.ToString();
		}
		if (textBox_2 != null)
		{
			textBox_2.Text = tagAlignmentTabSettings_0.ElbowToTag.ToString();
		}
		if (checkBox_0 != null)
		{
			checkBox_0.IsChecked = tagAlignmentTabSettings_0.AttachedLeader;
		}
		if (checkBox_1 != null)
		{
			checkBox_1.IsChecked = tagAlignmentTabSettings_0.KeepSelection;
		}
		if (checkBox_2 != null)
		{
			checkBox_2.IsChecked = tagAlignmentTabSettings_0.DeleteOldTags;
		}
		if (checkBox_3 != null)
		{
			checkBox_3.IsChecked = tagAlignmentTabSettings_0.HideLeader;
		}
		OodJ70XgSP(comboBox_0, tagAlignmentTabSettings_0.SelectedCategoryName);
		OodJ70XgSP(comboBox_1, tagAlignmentTabSettings_0.SelectedTagName);
	}

	private static string g1NJ1iWVLU(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			return string.Empty;
		}
		string text = string_4.Replace(" (Multi)", string.Empty);
		int num = text.LastIndexOf(" : ", StringComparison.Ordinal);
		if (num < 0)
		{
			return text.Trim();
		}
		return text.Substring(num + 3).Trim();
	}

	private static bool OodJ70XgSP(object object_2, string string_4)
	{
		if (object_2 == null || string.IsNullOrEmpty(string_4))
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			object obj2;
			if (num < ((ItemsControl)object_2).Items.Count)
			{
				TagFamilySymbolItem obj = ((ItemsControl)object_2).Items[num] as TagFamilySymbolItem;
				if (obj == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = obj.Name;
					if (obj2 != null)
					{
						goto IL_0051;
					}
				}
				obj2 = (((ItemsControl)object_2).Items[num] as TagCategoryItem)?.Name;
				goto IL_0051;
			}
			string text = g1NJ1iWVLU(string_4);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			int num2 = 0;
			while (true)
			{
				if (num2 < ((ItemsControl)object_2).Items.Count)
				{
					if (((ItemsControl)object_2).Items[num2] is TagFamilySymbolItem tagFamilySymbolItem2 && string.Equals(g1NJ1iWVLU(tagFamilySymbolItem2.Name), text, StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					num2++;
					continue;
				}
				return false;
			}
			((Selector)object_2).SelectedIndex = num2;
			return true;
			IL_0051:
			if (!string.Equals((string?)obj2, string_4, StringComparison.Ordinal))
			{
				num++;
				continue;
			}
			break;
		}
		((Selector)object_2).SelectedIndex = num;
		return true;
	}

	private void ckmJOgyYLn(System.Windows.Controls.CheckBox checkBox_0, System.Windows.Controls.Panel panel_0, HashSet<string> hashSet_2, bool bool_2, List<string> list_0)
	{
		if (checkBox_0 != null)
		{
			checkBox_0.IsChecked = bool_2;
		}
		if (panel_0 == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		hashSet_2.Clear();
		panel_0.Children.Clear();
		foreach (string item in from t in list_0.Where((string t) => !string.IsNullOrEmpty(t)).Distinct()
			orderby t
			select t)
		{
			hashSet_2.Add(item);
			System.Windows.Controls.CheckBox checkBox = new System.Windows.Controls.CheckBox
			{
				Content = item,
				IsChecked = true,
				Margin = new Thickness(2.0),
				Tag = item
			};
			checkBox.Checked += (object sender, RoutedEventArgs e) =>
			{
				if (sender is System.Windows.Controls.CheckBox { Tag: string tag })
				{
					hashSet_2.Add(tag);
				}
			};
			checkBox.Unchecked += (object sender, RoutedEventArgs e) =>
			{
				if (sender is System.Windows.Controls.CheckBox { Tag: string tag })
				{
					hashSet_2.Remove(tag);
				}
			};
			panel_0.Children.Add(checkBox);
		}
	}

	private void F05JqVBltg(object sender, RoutedEventArgs e)
	{
		string fN0DDrJeBu = FN0DDrJeBu;
		try
		{
			TagAlignmentConfigStorage.Save(fN0DDrJeBu, K1VJSnRy7y(fN0DDrJeBu));
			avGJfwaLZS("Đã lưu cấu hình " + WxoJ2oPbiU(fN0DDrJeBu) + ": " + Path.GetFileName(TagAlignmentConfigStorage.tAwPtS9OaA(fN0DDrJeBu)));
		}
		catch (Exception ex)
		{
			avGJfwaLZS("Lỗi lưu cấu hình " + WxoJ2oPbiU(fN0DDrJeBu) + ": " + ex.Message);
		}
	}

	private void yQ8JgNojIR(object sender, RoutedEventArgs e)
	{
		string fN0DDrJeBu = FN0DDrJeBu;
		try
		{
			if (TagAlignmentConfigStorage.FT2PzP2Gkh(fN0DDrJeBu))
			{
				u6uJ55MgKN(fN0DDrJeBu, TagAlignmentConfigStorage.Load(fN0DDrJeBu));
				JPkR03B6Uy();
				avGJfwaLZS("Đã nạp lại cấu hình " + WxoJ2oPbiU(fN0DDrJeBu) + ".");
			}
			else
			{
				avGJfwaLZS("Chưa có file cấu hình " + WxoJ2oPbiU(fN0DDrJeBu) + " trong thư mục.");
			}
		}
		catch (Exception ex)
		{
			avGJfwaLZS("Lỗi nạp cấu hình " + WxoJ2oPbiU(fN0DDrJeBu) + ": " + ex.Message);
		}
	}

	private void IVEJaD2YJt(object sender, RoutedEventArgs e)
	{
		string fN0DDrJeBu = FN0DDrJeBu;
		if (System.Windows.MessageBox.Show("Đưa cấu hình tab " + WxoJ2oPbiU(fN0DDrJeBu) + " về mặc định?\nFile cấu hình chỉ bị ghi đè khi bấm Lưu hoặc đóng cửa sổ.", Strings.Common_Dialog_Warning, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			u6uJ55MgKN(fN0DDrJeBu, TagAlignmentConfigStorage.TVlRV0cIO3(fN0DDrJeBu));
			JPkR03B6Uy();
			avGJfwaLZS("Đã đặt lại mặc định tab " + WxoJ2oPbiU(fN0DDrJeBu) + ".");
		}
	}

	private void OyMJK6Mm3l(object sender, RoutedEventArgs e)
	{
		string text = TagAlignmentConfigStorage.TofPdVBorZ();
		string selectedPath;
		using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
		{
			folderBrowserDialog.Description = "Chọn thư mục lưu chung các file cấu hình Tạo Tag (mỗi cấu kiện 1 file riêng)";
			folderBrowserDialog.SelectedPath = text;
			if (folderBrowserDialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
			{
				return;
			}
			selectedPath = folderBrowserDialog.SelectedPath;
		}
		if (string.IsNullOrEmpty(selectedPath) || !Directory.Exists(selectedPath) || string.Equals(selectedPath.TrimEnd('\\'), text.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		try
		{
			TagAlignmentConfigStorage.uLJPp6J050(selectedPath);
		}
		catch (Exception ex)
		{
			avGJfwaLZS("Lỗi đổi thư mục: " + ex.Message);
			return;
		}
		int num = 0;
		int num2 = 0;
		List<string> list = new List<string>();
		string[] elementTypes = TagAlignmentConfigStorage.ElementTypes;
		foreach (string text2 in elementTypes)
		{
			try
			{
				if (!TagAlignmentConfigStorage.FT2PzP2Gkh(text2))
				{
					TagAlignmentConfigStorage.Save(text2, K1VJSnRy7y(text2));
					num2++;
				}
				else
				{
					u6uJ55MgKN(text2, TagAlignmentConfigStorage.Load(text2));
					num++;
				}
			}
			catch (Exception)
			{
				list.Add(WxoJ2oPbiU(text2));
			}
		}
		JPkR03B6Uy();
		avGJfwaLZS((list.Count <= 0) ? $"Thư mục mới: {selectedPath} (nạp {num}, lưu mới {num2})" : ("Lỗi xử lý cấu hình: " + string.Join(", ", list)));
	}

	private void L8wJE4JEJq(object sender, MouseButtonEventArgs e)
	{
		try
		{
			Process.Start("explorer.exe", "\"" + TagAlignmentConfigStorage.TofPdVBorZ() + "\"");
		}
		catch (Exception ex)
		{
			avGJfwaLZS("Không mở được thư mục: " + ex.Message);
		}
		e.Handled = true;
	}


	[CompilerGenerated]
	private string xZyJ4i4JNd(Element element_0)
	{
		Element element = gJZDLPGF5d.GetElement(element_0.GetTypeId());
		object obj;
		if (element != null)
		{
			obj = element.Name;
			if (obj != null)
			{
				goto IL_0027;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Unknown";
		goto IL_0027;
		IL_0027:
		return (string)obj;
	}

	[CompilerGenerated]
	private void uDwJocnIoR(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.CheckBox { Tag: string tag })
		{
			s6nDbgWQkV.Add(tag);
		}
	}

	[CompilerGenerated]
	private void TqIJkn2yZl(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.CheckBox { Tag: string tag })
		{
			s6nDbgWQkV.Remove(tag);
		}
	}

	[CompilerGenerated]
	private string mf9JArgd0c(Element element_0)
	{
		Element element = gJZDLPGF5d.GetElement(element_0.GetTypeId());
		object obj;
		if (element != null)
		{
			obj = element.Name;
			if (obj != null)
			{
				goto IL_0027;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Unknown";
		goto IL_0027;
		IL_0027:
		return (string)obj;
	}

	[CompilerGenerated]
	private void as8JFhlFqi(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.CheckBox { Tag: string tag })
		{
			VKRDv64ssv.Add(tag);
		}
	}

	[CompilerGenerated]
	private void ML4JYXDkWg(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.CheckBox { Tag: string tag })
		{
			VKRDv64ssv.Remove(tag);
		}
	}

	[CompilerGenerated]
	private void C4kJdouJPG()
	{
		Hide();
	}

	[CompilerGenerated]
	private void lAbJpy8dLw()
	{
		Show();
	}

	[CompilerGenerated]
	private void UoUJtWdJ6c()
	{
		Show();
	}

	[CompilerGenerated]
	private void qbRJzcPvQa()
	{
		aV1JWjueCi();
	}

	[CompilerGenerated]
	private void QbyDVUNuX8()
	{
		Show();
	}

	[CompilerGenerated]
	private void FBUDndPAIN()
	{
		Hide();
	}

	[CompilerGenerated]
	private void bB9DspJHxi()
	{
		aV1JWjueCi();
		Show();
	}

	internal static bool kvZ0j4h5jrvhW9IMPQpb()
	{
		return Wk953Rh5myZxMl25meId == null;
	}
}

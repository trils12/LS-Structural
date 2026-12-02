using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Selection.SelectStructure;

public partial class SelectStructureWindow : BaseWindow, IComponentConnector
{
	private readonly UIDocument Xep7LypGFI;

	private readonly ElementId AWa7CND19q = new ElementId(BuiltInCategory.OST_StructuralColumns);

	private readonly ElementId LRt7iml6IQ = new ElementId(BuiltInCategory.OST_StructuralFraming);

	private readonly ElementId NNd7eXqroJ = new ElementId(BuiltInCategory.OST_Floors);

	private readonly ElementId ALj7lAdGaC = new ElementId(BuiltInCategory.OST_StructuralFoundation);

	private readonly ElementId dmT7MLmTpW = new ElementId(BuiltInCategory.OST_Walls);

	private readonly ElementId x5v79NKTXX = new ElementId(BuiltInCategory.OST_Rebar);

	private readonly ElementId jue7x22sqP = new ElementId(BuiltInCategory.OST_GenericModel);

	private readonly ElementId pMm7mIVI45 = new ElementId(BuiltInCategory.OST_StructuralStiffener);

	private readonly ElementId jeK7jkUZIN = new ElementId(BuiltInCategory.OST_StructuralTruss);

	private readonly ElementId QsH7NjxDYv = new ElementId(BuiltInCategory.OST_StructConnections);

	private readonly ElementId yBl7cTBRDs = new ElementId(BuiltInCategory.OST_StructuralFramingSystem);

	private readonly ElementId eXZ7Tox90p = new ElementId(BuiltInCategory.OST_Parts);

	private bool JES73HpVL9;

	private static object y6glZshOsZT7sXBjc7fC;

	public SelectStructureWindow(UIDocument uidocument_1)
	{
		Xep7LypGFI = uidocument_1 ?? throw new System.ArgumentNullException("uiDocument");
		InitializeComponent();
		yvN7Ht1mSR();
	}

	private void ItC1tJp1vW(object sender, RoutedEventArgs e)
	{
		CNw7Vic6Cx(bool_2: true);
	}

	private void dNE1zf6Aom(object sender, RoutedEventArgs e)
	{
		CNw7Vic6Cx(bool_2: false);
	}

	private void CNw7Vic6Cx(bool bool_2)
	{
		((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)RebarCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)StiffenerCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)TrussCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)ConnectionCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)BeamSystemCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)PartsCheckBox).IsChecked = bool_2;
	}

	private void uV97nOtE4w(object sender, RoutedEventArgs e)
	{
		Jfg7UBFcm1();
		Hide();
		List<ElementId> list = uoU7sqwJpf();
		if (list.Count == 0)
		{
			TaskDialog.Show("Thong bao", "Vui long chon it nhat mot loai doi tuong.");
			Show();
			return;
		}
		IList<Element> list2;
		try
		{
			ElementFilterSelectionFilter selectionFilter = new ElementFilterSelectionFilter(list);
			list2 = Xep7LypGFI.Selection.PickElementsByRectangle(selectionFilter, "Keo chu nhat de chon cac doi tuong ket cau");
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			Close();
			return;
		}
		catch (Exception)
		{
			Close();
			return;
		}
		List<ElementId> list3 = new List<ElementId>(list2.Count);
		foreach (Element item in list2)
		{
			list3.Add(item.Id);
		}
		if (list3.Count > 0)
		{
			Xep7LypGFI.Selection.SetElementIds(list3);
		}
		else
		{
			TaskDialog.Show("Thong bao", "Khong tim thay doi tuong ket cau phu hop trong vung quet.");
		}
		Close();
	}

	private List<ElementId> uoU7sqwJpf()
	{
		List<ElementId> list = new List<ElementId>();
		if (((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked == true)
		{
			list.Add(AWa7CND19q);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked == true)
		{
			list.Add(LRt7iml6IQ);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked == true)
		{
			list.Add(NNd7eXqroJ);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked == true)
		{
			list.Add(ALj7lAdGaC);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked == true)
		{
			list.Add(dmT7MLmTpW);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)RebarCheckBox).IsChecked == true)
		{
			list.Add(x5v79NKTXX);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked == true)
		{
			list.Add(jue7x22sqP);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)StiffenerCheckBox).IsChecked == true)
		{
			list.Add(pMm7mIVI45);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)TrussCheckBox).IsChecked == true)
		{
			list.Add(jeK7jkUZIN);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)ConnectionCheckBox).IsChecked == true)
		{
			list.Add(QsH7NjxDYv);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)BeamSystemCheckBox).IsChecked == true)
		{
			list.Add(yBl7cTBRDs);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)PartsCheckBox).IsChecked == true)
		{
			list.Add(eXZ7Tox90p);
		}
		return list;
	}

	private void yvN7Ht1mSR()
	{
		SelectStructureSettings selectStructureSettings = SelectStructureSettings.Load();
		((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked = selectStructureSettings.Columns;
		((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked = selectStructureSettings.Framing;
		((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked = selectStructureSettings.Floors;
		((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked = selectStructureSettings.Foundations;
		((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked = selectStructureSettings.Walls;
		((System.Windows.Controls.Primitives.ToggleButton)RebarCheckBox).IsChecked = selectStructureSettings.Rebar;
		((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked = selectStructureSettings.Generic;
		((System.Windows.Controls.Primitives.ToggleButton)StiffenerCheckBox).IsChecked = selectStructureSettings.Stiffeners;
		((System.Windows.Controls.Primitives.ToggleButton)TrussCheckBox).IsChecked = selectStructureSettings.Trusses;
		((System.Windows.Controls.Primitives.ToggleButton)ConnectionCheckBox).IsChecked = selectStructureSettings.Connections;
		((System.Windows.Controls.Primitives.ToggleButton)BeamSystemCheckBox).IsChecked = selectStructureSettings.BeamSystems;
		((System.Windows.Controls.Primitives.ToggleButton)PartsCheckBox).IsChecked = selectStructureSettings.Parts;
	}

	private void Jfg7UBFcm1()
	{
		SelectStructureSettings selectStructureSettings = new SelectStructureSettings();
		selectStructureSettings.Columns = ((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked == true;
		selectStructureSettings.Framing = ((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked == true;
		selectStructureSettings.Floors = ((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked == true;
		selectStructureSettings.Foundations = ((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked == true;
		selectStructureSettings.Walls = ((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked == true;
		selectStructureSettings.Rebar = ((System.Windows.Controls.Primitives.ToggleButton)RebarCheckBox).IsChecked == true;
		selectStructureSettings.Generic = ((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked == true;
		selectStructureSettings.Stiffeners = ((System.Windows.Controls.Primitives.ToggleButton)StiffenerCheckBox).IsChecked == true;
		selectStructureSettings.Trusses = ((System.Windows.Controls.Primitives.ToggleButton)TrussCheckBox).IsChecked == true;
		selectStructureSettings.Connections = ((System.Windows.Controls.Primitives.ToggleButton)ConnectionCheckBox).IsChecked == true;
		selectStructureSettings.BeamSystems = ((System.Windows.Controls.Primitives.ToggleButton)BeamSystemCheckBox).IsChecked == true;
		selectStructureSettings.Parts = ((System.Windows.Controls.Primitives.ToggleButton)PartsCheckBox).IsChecked == true;
		selectStructureSettings.Save();
	}


	internal static bool k08ilkhOH4E8W60bnjlw()
	{
		return y6glZshOsZT7sXBjc7fC == null;
	}
}

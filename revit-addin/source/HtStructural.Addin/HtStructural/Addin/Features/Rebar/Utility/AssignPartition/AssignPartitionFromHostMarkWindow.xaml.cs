using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Utility.AssignPartition;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public partial class AssignPartitionFromHostMarkWindow : BaseWindow, IComponentConnector
{
	private readonly UIDocument jE2yYoAqfR;

	private readonly Document kQbyd1LsAC;

	private List<Rebar> EthypXY2Ey = new List<Rebar>();

	private readonly ElementId jVFytNlLA2 = new ElementId(BuiltInCategory.OST_StructuralColumns);

	private readonly ElementId yNmyzQuJ0S = new ElementId(BuiltInCategory.OST_StructuralFraming);

	private readonly ElementId vRpSVAhtjd = new ElementId(BuiltInCategory.OST_Floors);

	private readonly ElementId wKtSnvY0VR = new ElementId(BuiltInCategory.OST_StructuralFoundation);

	private readonly ElementId nTMSsdZmHB = new ElementId(BuiltInCategory.OST_Walls);

	private readonly ElementId UcVSHjJ6v9 = new ElementId(BuiltInCategory.OST_GenericModel);

	private bool w4VSUgAVlt;

	internal static object EqhChjh7nrBt2g4UUaN1;

	public AssignPartitionFromHostMarkWindow(UIDocument uidocument_1)
	{
		jE2yYoAqfR = uidocument_1 ?? throw new ArgumentNullException("uiDocument");
		kQbyd1LsAC = uidocument_1.Document;
		InitializeComponent();
	}

	private void YioyaTWr5j(object sender, RoutedEventArgs e)
	{
		VjtyEEU8xf(bool_2: true);
	}

	private void ksiyKi5wxF(object sender, RoutedEventArgs e)
	{
		VjtyEEU8xf(bool_2: false);
	}

	private void VjtyEEU8xf(bool bool_2)
	{
		((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked = bool_2;
		((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked = bool_2;
	}

	private void Obsy4QcqtH(object sender, RoutedEventArgs e)
	{
		Vcnyowa7H4();
	}

	private void Vcnyowa7H4()
	{
		List<ElementId> HB5TOOs9GHe = vw8yFrSJ4j();
		if (HB5TOOs9GHe.Count != 0)
		{
			List<Rebar> source = new FilteredElementCollector(kQbyd1LsAC).OfClass(typeof(Rebar)).Cast<Rebar>().ToList();
			EthypXY2Ey = source.Where((Rebar rebar) =>
			{
				ElementId hostId = rebar.GetHostId();
				if (!(hostId == null) && !(hostId == ElementId.InvalidElementId))
				{
					Element element = kQbyd1LsAC.GetElement(hostId);
					if (element == null)
					{
						return false;
					}
					ElementId elementId = element.Category?.Id;
					if (elementId != null)
					{
						return HB5TOOs9GHe.Contains(elementId);
					}
					return false;
				}
				return false;
			}).ToList();
			RebarCountText.Text = EthypXY2Ey.Count.ToString();
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectCategory);
		}
	}

	private void RmMykRrhSW(object sender, RoutedEventArgs e)
	{
		if (EthypXY2Ey.Count == 0)
		{
			Vcnyowa7H4();
		}
		if (EthypXY2Ey.Count != 0)
		{
			int num = 0;
			int num2 = 0;
			using Transaction transaction = new Transaction(kQbyd1LsAC, "Gán Partition từ Host Mark");
			transaction.Start();
			try
			{
				foreach (Rebar item in EthypXY2Ey)
				{
					ElementId hostId = item.GetHostId();
					if (hostId == null || hostId == ElementId.InvalidElementId)
					{
						continue;
					}
					Element element = kQbyd1LsAC.GetElement(hostId);
					if (element == null)
					{
						continue;
					}
					string value = p3qyANFG7Z(element);
					if (!string.IsNullOrEmpty(value))
					{
						Parameter parameter = item.LookupParameter("Partition");
						if (parameter != null && !parameter.IsReadOnly)
						{
							try
							{
								parameter.Set(value);
								num++;
							}
							catch
							{
							}
						}
					}
					else
					{
						num2++;
					}
				}
				transaction.Commit();
				string text = string.Format(Strings.Common_Msg_AssignedPartition, num);
				if (num2 > 0)
				{
					text = text + "\n" + string.Format(Strings.Common_Msg_HostNoMark, num2);
				}
				TaskDialog.Show(Strings.Common_Dialog_Completed, text);
				return;
			}
			catch (Exception ex)
			{
				transaction.RollBack();
				TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorWhenAction, "Assign Partition", ex.Message));
				return;
			}
		}
		TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoMatchingRebar);
	}

	private string p3qyANFG7Z(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		if (parameter != null && parameter.HasValue)
		{
			string text = parameter.AsString();
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		ElementId typeId = element_0.GetTypeId();
		if (typeId != ElementId.InvalidElementId)
		{
			Parameter parameter2 = kQbyd1LsAC.GetElement(typeId)?.get_Parameter(BuiltInParameter.WINDOW_TYPE_ID);
			if (parameter2 != null && parameter2.HasValue)
			{
				return parameter2.AsString();
			}
		}
		return string.Empty;
	}

	private List<ElementId> vw8yFrSJ4j()
	{
		List<ElementId> list = new List<ElementId>();
		if (((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked == true)
		{
			list.Add(jVFytNlLA2);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked == true)
		{
			list.Add(yNmyzQuJ0S);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked == true)
		{
			list.Add(vRpSVAhtjd);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked == true)
		{
			list.Add(wKtSnvY0VR);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked == true)
		{
			list.Add(nTMSsdZmHB);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked == true)
		{
			list.Add(UcVSHjJ6v9);
		}
		return list;
	}


	internal static bool aQp4T3h7sbIowNcQAl92()
	{
		return EqhChjh7nrBt2g4UUaN1 == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Annotation.Dimension.Offset;

using Parameter = Autodesk.Revit.DB.Parameter;

using Dimension = Autodesk.Revit.DB.Dimension;
using Selection = Autodesk.Revit.UI.Selection.Selection;

public partial class DimOffsetWindow : BaseWindow, IComponentConnector
{
	public class mY6wiPTBtkwYkm7k2XA6 : ISelectionFilter
	{
		internal static object YS9UjircIyRoINkxOclM;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is Dimension dimension))
			{
				return false;
			}
			Parameter parameter = ((Element)dimension).get_Parameter(BuiltInParameter.DIM_DISPLAY_EQ);
			return !(dimension is SpotDimension) && (parameter == null || parameter.AsInteger() != 2);
		}

		public bool AllowReference(Autodesk.Revit.DB.Reference reference_0, XYZ xyz_0)
		{
			throw new NotImplementedException();
		}

		internal static bool D3MppWrcyTYoBTA5hUDY()
		{
			return YS9UjircIyRoINkxOclM == null;
		}
	}

	private readonly UIApplication gAQPOws0uP;

	private readonly DimOffsetHandler CckPquYZXf;

	private readonly ExternalEvent j6yPgZCZJ2;

	private DimOffsetSettings J8DPafVFNR;

	private bool keRPKcTtnY;

	private static object mIc4Pkh8tYVkAN8EiT1H;

	public bool AutoTrackOnCreation
	{
		get
		{
			return J8DPafVFNR.AutoTrackOnCreation;
		}
		set
		{
			J8DPafVFNR.AutoTrackOnCreation = value;
			Oj2Pwoto37();
		}
	}

	public bool AutoTrackOnModify
	{
		get
		{
			return J8DPafVFNR.AutoTrackOnModify;
		}
		set
		{
			J8DPafVFNR.AutoTrackOnModify = value;
			Oj2Pwoto37();
		}
	}

	public double OffsetFactor
	{
		get
		{
			return J8DPafVFNR.OffsetFactor;
		}
		set
		{
			if (value >= 0.1 && !(value > 2.0))
			{
				J8DPafVFNR.OffsetFactor = value;
			}
		}
	}

	public double TextWidthFactor
	{
		get
		{
			return J8DPafVFNR.TextWidthFactor;
		}
		set
		{
			if (value > 0.0)
			{
				J8DPafVFNR.TextWidthFactor = value;
			}
		}
	}

	public bool MoveDownInsteadSide
	{
		get
		{
			return J8DPafVFNR.MoveDownInsteadSide;
		}
		set
		{
			J8DPafVFNR.MoveDownInsteadSide = value;
		}
	}

	public int OffsetDirection
	{
		get
		{
			return J8DPafVFNR.OffsetDirection;
		}
		set
		{
			J8DPafVFNR.OffsetDirection = value;
		}
	}

	public DimOffsetWindow(UIApplication uiapplication_1, DimOffsetHandler dimOffsetHandler_1, ExternalEvent externalEvent_1)
	{
		gAQPOws0uP = uiapplication_1;
		CckPquYZXf = dimOffsetHandler_1;
		j6yPgZCZJ2 = externalEvent_1;
		InitializeComponent();
		J8DPafVFNR = DimOffsetSettings.Load();
		DataContext = this;
		Nt7PGxoHRT();
		TdoPhOJIUj();
		Closed += (object? sender, EventArgs e) =>
		{
			J8DPafVFNR.Save();
		};
	}

	private void Nt7PGxoHRT()
	{
		((System.Windows.Controls.TextBox)OffsetFactorTextBox).Text = J8DPafVFNR.OffsetFactor.ToString("F2");
		((System.Windows.Controls.TextBox)TextWidthFactorTextBox).Text = J8DPafVFNR.TextWidthFactor.ToString("F2");
		foreach (ComboBoxItem item in (IEnumerable)((ItemsControl)OffsetDirectionComboBox).Items)
		{
			if (item.Tag != null && Convert.ToInt32(item.Tag) == J8DPafVFNR.OffsetDirection)
			{
				((Selector)OffsetDirectionComboBox).SelectedItem = item;
				break;
			}
		}
		if (((Selector)OffsetDirectionComboBox).SelectedItem == null && ((ItemsControl)OffsetDirectionComboBox).Items.Count > 0)
		{
			((Selector)OffsetDirectionComboBox).SelectedIndex = 0;
		}
		((System.Windows.Controls.Primitives.ToggleButton)AutoTrackOnCreationCheckBox).IsChecked = J8DPafVFNR.AutoTrackOnCreation;
		((System.Windows.Controls.Primitives.ToggleButton)AutoTrackOnModifyCheckBox).IsChecked = J8DPafVFNR.AutoTrackOnModify;
		((System.Windows.Controls.Primitives.ToggleButton)AutoTrackOnCreationCheckBox).Checked += (object sender, RoutedEventArgs e) =>
		{
			J8DPafVFNR.AutoTrackOnCreation = true;
			Oj2Pwoto37();
		};
		((System.Windows.Controls.Primitives.ToggleButton)AutoTrackOnCreationCheckBox).Unchecked += (object sender, RoutedEventArgs e) =>
		{
			J8DPafVFNR.AutoTrackOnCreation = false;
			Oj2Pwoto37();
		};
		((System.Windows.Controls.Primitives.ToggleButton)AutoTrackOnModifyCheckBox).Checked += (object sender, RoutedEventArgs e) =>
		{
			J8DPafVFNR.AutoTrackOnModify = true;
			Oj2Pwoto37();
		};
		((System.Windows.Controls.Primitives.ToggleButton)AutoTrackOnModifyCheckBox).Unchecked += (object sender, RoutedEventArgs e) =>
		{
			J8DPafVFNR.AutoTrackOnModify = false;
			Oj2Pwoto37();
		};
	}

	private void TdoPhOJIUj()
	{
		Document document = gAQPOws0uP.ActiveUIDocument?.Document;
		if (document == null)
		{
			return;
		}
		try
		{
			DimOffsetUpdater.DXrNWQnZos(document);
			DimOffsetUpdater.Ab7N5klADQ(J8DPafVFNR);
		}
		catch
		{
		}
	}

	private void Oj2Pwoto37()
	{
		J8DPafVFNR.Save();
		DimOffsetUpdater.Ab7N5klADQ(J8DPafVFNR);
		Document document = gAQPOws0uP.ActiveUIDocument?.Document;
		if (document != null)
		{
			try
			{
				DimOffsetUpdater.DXrNWQnZos(document);
			}
			catch
			{
			}
		}
	}

	private void H6jPQcpXoD(object sender, TextChangedEventArgs e)
	{
		if (!double.TryParse(((System.Windows.Controls.TextBox)OffsetFactorTextBox).Text, out var result))
		{
			((UIElement)OffsetSelectedButton).IsEnabled = false;
			return;
		}
		if (!(result >= 0.1) || result > 2.0)
		{
			((UIElement)OffsetSelectedButton).IsEnabled = false;
			return;
		}
		OffsetFactor = result;
		((UIElement)OffsetSelectedButton).IsEnabled = true;
	}

	private void pMLP6p68rX(object sender, TextChangedEventArgs e)
	{
		if (double.TryParse(((System.Windows.Controls.TextBox)TextWidthFactorTextBox).Text, out var result) && !(result <= 0.0))
		{
			TextWidthFactor = result;
		}
	}

	private void CHxPrgiaP6(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)OffsetDirectionComboBox).SelectedItem is ComboBoxItem { Tag: not null } comboBoxItem)
		{
			OffsetDirection = Convert.ToInt32(comboBoxItem.Tag);
			J8DPafVFNR.Save();
		}
	}

	private void loAPX3y53d(object sender, RoutedEventArgs e)
	{
		Hide();
		CckPquYZXf.L0jNE9WfLY((UIApplication uiapplication_1) =>
		{
			try
			{
				UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
				if (activeUIDocument != null)
				{
					Document document = activeUIDocument.Document;
					Selection selection = activeUIDocument.Selection;
					SelectionPromptBanner.Show("OFFSET DIMENSION", Strings.Common_Msg_SelectDimToOffset, "Nhan Finish hoac ESC de hoan tat");
					List<Dimension> AYMTGVqC4OI = BGQPfPw4cE(selection, document);
					if (AYMTGVqC4OI.Count == 0)
					{
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoDimensionSelected);
						}));
					}
					else
					{
						using (Transaction transaction = new Transaction(document, "Dim Offset"))
						{
							transaction.Start();
							foreach (Dimension item in AYMTGVqC4OI)
							{
								try
								{
									double double_ = J8DPafVFNR.OffsetFactor * J8DPafVFNR.TextWidthFactor;
									new DimensionTextOffsetHelper(item, double_, J8DPafVFNR.MoveDownInsteadSide).cESsnwsaX1d();
								}
								catch
								{
								}
							}
							transaction.Commit();
						}
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_OffsetDimCount, AYMTGVqC4OI.Count));
						}));
					}
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			catch (Exception ex2)
			{
				Exception ex3 = ex2;
				Exception ex4 = ex3;
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex4.Message));
				}));
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					Show();
					Activate();
				}));
			}
		});
		j6yPgZCZJ2.Raise();
	}

	private void GmDP0r4SP6(object sender, RoutedEventArgs e)
	{
		Hide();
		CckPquYZXf.L0jNE9WfLY((UIApplication uiapplication_1) =>
		{
			try
			{
				UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
				if (activeUIDocument != null)
				{
					Document document = activeUIDocument.Document;
					Selection selection = activeUIDocument.Selection;
					SelectionPromptBanner.Show("RESET DIMENSION", Strings.Common_Msg_SelectDimToOffset, "Nhan Finish hoac ESC de hoan tat");
					List<Dimension> dtSTGHan7cK = BGQPfPw4cE(selection, document);
					if (dtSTGHan7cK.Count != 0)
					{
						using (Transaction transaction = new Transaction(document, "Reset Dimension"))
						{
							transaction.Start();
							foreach (Dimension item in dtSTGHan7cK)
							{
								try
								{
									if (item.NumberOfSegments > 0)
									{
										foreach (DimensionSegment segment in item.Segments)
										{
											segment.ResetTextPosition();
										}
									}
									else
									{
										item.ResetTextPosition();
									}
								}
								catch
								{
								}
							}
							transaction.Commit();
						}
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_ResetDimCount, dtSTGHan7cK.Count));
						}));
					}
					else
					{
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoDimensionSelected);
						}));
					}
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			catch (Exception ex2)
			{
				Exception ex3 = ex2;
				Exception ex4 = ex3;
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex4.Message));
				}));
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					Show();
					Activate();
				}));
			}
		});
		j6yPgZCZJ2.Raise();
	}

	private void XNjP22bWZZ(object sender, RoutedEventArgs e)
	{
		J8DPafVFNR.Save();
		Close();
	}

	private static List<Dimension> BGQPfPw4cE(Selection selection_0, Document document_0)
	{
		List<Dimension> list = new List<Dimension>();
		foreach (Autodesk.Revit.DB.Reference item2 in selection_0.PickObjects(ObjectType.Element, new mY6wiPTBtkwYkm7k2XA6(), Strings.Common_Msg_SelectDimToOffset))
		{
			if (document_0.GetElement(item2) is Dimension item)
			{
				list.Add(item);
			}
		}
		return list;
	}


	[CompilerGenerated]
	private void ccRPI24U0O(object? sender, EventArgs e)
	{
		J8DPafVFNR.Save();
	}

	[CompilerGenerated]
	private void lmVPySpPNv(object sender, RoutedEventArgs e)
	{
		J8DPafVFNR.AutoTrackOnCreation = true;
		Oj2Pwoto37();
	}

	[CompilerGenerated]
	private void oASPSAJvVa(object sender, RoutedEventArgs e)
	{
		J8DPafVFNR.AutoTrackOnCreation = false;
		Oj2Pwoto37();
	}

	[CompilerGenerated]
	private void sS1PW9IvLT(object sender, RoutedEventArgs e)
	{
		J8DPafVFNR.AutoTrackOnModify = true;
		Oj2Pwoto37();
	}

	[CompilerGenerated]
	private void MbVP82OuDw(object sender, RoutedEventArgs e)
	{
		J8DPafVFNR.AutoTrackOnModify = false;
		Oj2Pwoto37();
	}

	[CompilerGenerated]
	private void XUCP5wnVRs(UIApplication uiapplication_1)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			Document document = activeUIDocument.Document;
			Selection selection = activeUIDocument.Selection;
			SelectionPromptBanner.Show("OFFSET DIMENSION", Strings.Common_Msg_SelectDimToOffset, "Nhan Finish hoac ESC de hoan tat");
			List<Dimension> AYMTGVqC4OI = BGQPfPw4cE(selection, document);
			if (AYMTGVqC4OI.Count == 0)
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoDimensionSelected);
				}));
				return;
			}
			using (Transaction transaction = new Transaction(document, "Dim Offset"))
			{
				transaction.Start();
				foreach (Dimension item in AYMTGVqC4OI)
				{
					try
					{
						double double_ = J8DPafVFNR.OffsetFactor * J8DPafVFNR.TextWidthFactor;
						new DimensionTextOffsetHelper(item, double_, J8DPafVFNR.MoveDownInsteadSide).cESsnwsaX1d();
					}
					catch
					{
					}
				}
				transaction.Commit();
			}
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_OffsetDimCount, AYMTGVqC4OI.Count));
			}));
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			Exception ex3 = ex2;
			Exception ex4 = ex3;
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex4.Message));
			}));
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				Show();
				Activate();
			}));
		}
	}

	[CompilerGenerated]
	private void wriPuXPZAn()
	{
		Show();
		Activate();
	}

	[CompilerGenerated]
	private void Dj1P1SNZtZ(UIApplication uiapplication_1)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			Document document = activeUIDocument.Document;
			Selection selection = activeUIDocument.Selection;
			SelectionPromptBanner.Show("RESET DIMENSION", Strings.Common_Msg_SelectDimToOffset, "Nhan Finish hoac ESC de hoan tat");
			List<Dimension> dtSTGHan7cK = BGQPfPw4cE(selection, document);
			if (dtSTGHan7cK.Count != 0)
			{
				using (Transaction transaction = new Transaction(document, "Reset Dimension"))
				{
					transaction.Start();
					foreach (Dimension item in dtSTGHan7cK)
					{
						try
						{
							if (item.NumberOfSegments > 0)
							{
								foreach (DimensionSegment segment in item.Segments)
								{
									segment.ResetTextPosition();
								}
							}
							else
							{
								item.ResetTextPosition();
							}
						}
						catch
						{
						}
					}
					transaction.Commit();
				}
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_ResetDimCount, dtSTGHan7cK.Count));
				}));
			}
			else
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoDimensionSelected);
				}));
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			Exception ex3 = ex2;
			Exception ex4 = ex3;
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex4.Message));
			}));
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				Show();
				Activate();
			}));
		}
	}

	[CompilerGenerated]
	private void kg0P7u2Ond()
	{
		Show();
		Activate();
	}

	internal static bool lfhFwJh8zxDOF08W2R9o()
	{
		return mIc4Pkh8tYVkAN8EiT1H == null;
	}
}

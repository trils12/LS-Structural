using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.Beam.FromCad;

public class AlignStructuralElementsViewModel : INotifyPropertyChanged
{
	private readonly UIApplication riqULSxO9y8;

	private readonly Window XX8ULWo8jcX;

	private List<Reference> bGoUL81kLLn;

	private Reference YgHUL5rV9up;

	private bool zSDULuTk4VM = true;

	private bool DsiUL16GKjU = true;

	private bool P5KUL7b4O59 = true;

	private bool D9AULOThXGR;

	private string a0gULq4PsTq = Strings.Common_Msg_Ready;

	[CompilerGenerated]
	private readonly ICommand PiSULgxFni3;

	[CompilerGenerated]
	private readonly ICommand gl2ULaQugNt;

	private static object tfVyIHwczY9mCEJiY7l2;

	public bool IsBeamSelected
	{
		get
		{
			return zSDULuTk4VM;
		}
		set
		{
			zSDULuTk4VM = value;
			PFEULy1aJ6g("IsBeamSelected");
		}
	}

	public bool IsColumnSelected
	{
		get
		{
			return DsiUL16GKjU;
		}
		set
		{
			DsiUL16GKjU = value;
			PFEULy1aJ6g("IsColumnSelected");
		}
	}

	public bool IsAlignEdge
	{
		get
		{
			return P5KUL7b4O59;
		}
		set
		{
			P5KUL7b4O59 = value;
			PFEULy1aJ6g("IsAlignEdge");
		}
	}

	public bool IsAlignCenter
	{
		get
		{
			return D9AULOThXGR;
		}
		set
		{
			D9AULOThXGR = value;
			PFEULy1aJ6g("IsAlignCenter");
		}
	}

	public string StatusMessage
	{
		get
		{
			return a0gULq4PsTq;
		}
		set
		{
			a0gULq4PsTq = value;
			PFEULy1aJ6g("StatusMessage");
		}
	}

	public ICommand ExecuteAlignCommand
	{
		[CompilerGenerated]
		get
		{
			return PiSULgxFni3;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return gl2ULaQugNt;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public AlignStructuralElementsViewModel(UIApplication uiapplication_1, Window window_1)
	{
		AlignStructuralElementsViewModel gxIZ8ijAn5D = this;
		riqULSxO9y8 = uiapplication_1;
		XX8ULWo8jcX = window_1;
		PiSULgxFni3 = new BeamRelayCommand((object _) =>
		{
			gxIZ8ijAn5D.G4OULIYismy();
		});
		gl2ULaQugNt = new BeamRelayCommand((object _) =>
		{
			window_1.Close();
		});
	}

	private void G4OULIYismy()
	{
		XX8ULWo8jcX.Hide();
		try
		{
			ISelectionFilter selectionFilter = new BeamColumnSelectionFilter(IsBeamSelected, IsColumnSelected);
			try
			{
				SelectionPromptBanner.Show("CHỌN CẤU KIỆN", "Quét chọn các dầm hoặc cột cần căn chỉnh", "Nhấn ESC hoặc Finish để hoàn tất");
				bGoUL81kLLn = riqULSxO9y8.ActiveUIDocument.Selection.PickObjects(ObjectType.Element, selectionFilter, Strings.Common_Msg_SelectBeamColumn).ToList();
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				XX8ULWo8jcX.Show();
				StatusMessage = Strings.Common_Msg_CancelledElementSelect;
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (bGoUL81kLLn == null || bGoUL81kLLn.Count == 0)
			{
				XX8ULWo8jcX.Show();
				StatusMessage = Strings.Common_Msg_NoElementSelected2;
				return;
			}
			try
			{
				SelectionPromptBanner.Show("CHỌN CHUẨN CĂN CHỈNH", "Chọn Lưới trục hoặc Reference Plane làm chuẩn", "Nhấn ESC để hoàn tất");
				YgHUL5rV9up = riqULSxO9y8.ActiveUIDocument.Selection.PickObject(ObjectType.Element, new GridOrRefPlaneSelectionFilter(), Strings.Common_Msg_SelectGridRefPlane);
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				XX8ULWo8jcX.Show();
				StatusMessage = Strings.Common_Msg_CancelledTargetSelect;
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (YgHUL5rV9up != null)
			{
				Document document = riqULSxO9y8.ActiveUIDocument.Document;
				Element element = document.GetElement(YgHUL5rV9up);
				AlignmentOption alignmentOption_ = ((!IsAlignEdge) ? AlignmentOption.Center : AlignmentOption.Edge);
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				using (Transaction transaction = new Transaction(document, "Align Structural Elements"))
				{
					transaction.Start();
					foreach (Reference item in bGoUL81kLLn)
					{
						try
						{
							Element element2 = document.GetElement(item);
							if (element2.Pinned)
							{
								element2.Pinned = false;
							}
							AlignmentTransformResult alignmentTransformResult2 = ElementAlignmentCalculator.VDIsCN0GlB3(element2, element, alignmentOption_);
							if (alignmentTransformResult2 == null)
							{
								num2++;
							}
							else if (!alignmentTransformResult2.IsAligned)
							{
								if (Math.Abs(alignmentTransformResult2.RotationAngle) > 0.001)
								{
									Line axis = Line.CreateBound(alignmentTransformResult2.RotationCenter, alignmentTransformResult2.RotationCenter + alignmentTransformResult2.RotationAxis);
									ElementTransformUtils.RotateElement(document, element2.Id, axis, alignmentTransformResult2.RotationAngle);
								}
								if (!alignmentTransformResult2.Translation.IsZeroLength())
								{
									ElementTransformUtils.MoveElement(document, element2.Id, alignmentTransformResult2.Translation);
								}
								num++;
							}
							else
							{
								num3++;
							}
						}
						catch
						{
							num2++;
						}
					}
					transaction.Commit();
				}
				XX8ULWo8jcX.Show();
				StatusMessage = string.Format(Strings.Common_Msg_AlignResult, num, num3, num2);
			}
			else
			{
				XX8ULWo8jcX.Show();
				StatusMessage = Strings.Common_Msg_NoTargetSelected;
			}
		}
		catch (Exception ex3)
		{
			XX8ULWo8jcX.Show();
			StatusMessage = string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message);
		}
	}

	private void PFEULy1aJ6g(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool WUeDJwwTVwBOaMQoX4UE()
	{
		return tfVyIHwczY9mCEJiY7l2 == null;
	}
}

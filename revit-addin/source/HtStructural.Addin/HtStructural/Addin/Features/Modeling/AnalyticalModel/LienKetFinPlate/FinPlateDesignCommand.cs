using System;
using System.Windows.Interop;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

[Regeneration(RegenerationOption.Manual)]
[RibbonCommandAttribute(Name = "FinPlateDesignCommand", Text = "Dầm Phụ\nDầm Chính", Tooltip = "Kiểm toán Fin Plate / Shear Tab theo TCVN 5575:2024", Tab = "LSTool-Design", Panel = "Tính toán KCT", Order = 40)]
[Transaction(TransactionMode.Manual)]
public sealed class FinPlateDesignCommand : IExternalCommand
{
	private static FinPlateDesignWindow oQNxGjdfpFD;

	internal static object EFgsN569XIGuOEIM26sR;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		try
		{
			if (oQNxGjdfpFD != null)
			{
				oQNxGjdfpFD.Activate();
				return Result.Succeeded;
			}
			FinPlateDesignExternalEventHandler eDibJQd3QVY = new FinPlateDesignExternalEventHandler();
			ExternalEvent hsbbJ6H6nv0 = ExternalEvent.Create(eDibJQd3QVY);
			try
			{
				FinPlateDesignViewModel qr6bJXiLnJh = new FinPlateDesignViewModel();
				oQNxGjdfpFD = new FinPlateDesignWindow(qr6bJXiLnJh);
				oQNxGjdfpFD.ReadRevitRequested += (FinPlateConnectionItem item) =>
				{
					if (eDibJQd3QVY.Request != null)
					{
						throw new System.InvalidOperationException("Đang chờ Revit xử lý yêu cầu trước.");
					}
					eDibJQd3QVY.Request = (UIApplication app) =>
					{
						try
						{
							oQNxGjdfpFD.Hide();
							FinPlateInput finPlateInput = FinPlateRevitPicker.d7XxGHbxuXA(app.ActiveUIDocument, item.Input);
							item.Input = finPlateInput;
							qr6bJXiLnJh.Selected = item;
							qr6bJXiLnJh.w1MxBmgsE4f();
							qr6bJXiLnJh.Status = finPlateInput.Source;
						}
						catch (Autodesk.Revit.Exceptions.OperationCanceledException)
						{
							qr6bJXiLnJh.Status = "Đã hủy chọn dầm.";
						}
						catch (Exception ex3)
						{
							qr6bJXiLnJh.Status = "Lỗi đọc Revit: " + ex3.Message;
						}
						finally
						{
							oQNxGjdfpFD?.Show();
							oQNxGjdfpFD?.Activate();
						}
					};
					ExternalEventRequest externalEventRequest = hsbbJ6H6nv0.Raise();
					if (externalEventRequest != ExternalEventRequest.Accepted)
					{
						eDibJQd3QVY.Request = null;
						throw new System.InvalidOperationException("Revit chưa nhận yêu cầu: " + externalEventRequest);
					}
				};
				new WindowInteropHelper(oQNxGjdfpFD).Owner = externalCommandData_0.Application.MainWindowHandle;
				oQNxGjdfpFD.Closed += (object? sender, EventArgs e) =>
				{
					eDibJQd3QVY.Request = null;
					hsbbJ6H6nv0.Dispose();
					oQNxGjdfpFD = null;
				};
				oQNxGjdfpFD.Show();
			}
			catch
			{
				hsbbJ6H6nv0.Dispose();
				oQNxGjdfpFD = null;
				throw;
			}
			return Result.Succeeded;
		}
		catch (Exception ex)
		{
			string_0 = ex.ToString();
			return Result.Failed;
		}
	}

	internal static bool K7p2Ls690P8EeKhY2Ig7()
	{
		return EFgsN569XIGuOEIM26sR == null;
	}
}

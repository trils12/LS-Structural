using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Management.IFCExport.UI;

public sealed class IFCExportHandler : IExternalEventHandler, IDisposable
{
	private Document xQYLwFpd4Ak;

	private readonly ExternalEvent fp9LwYtsx3x;

	private bool ESGLwdUWMSa;

	private bool slkLwpFSPIy;

	private IfcExportRequest u73LwtFoIIt;

	[CompilerGenerated]
	private Action<IfcInspectionSnapshot, string> Nm5LwzMSfYr;

	[CompilerGenerated]
	private Action<IfcExportResult> v7nLQVnBDG8;

	private double OlALQnMwfod = 10.0;

	private double aDuLQsCXAaT = 0.01;

	internal static object b5SS67wWu5kEvqaGdRKs;

	public event Action<IfcInspectionSnapshot, string> Completed
	{
		[CompilerGenerated]
		add
		{
			Action<IfcInspectionSnapshot, string> action = Nm5LwzMSfYr;
			Action<IfcInspectionSnapshot, string> action2;
			do
			{
				action2 = action;
				Action<IfcInspectionSnapshot, string> value2 = (Action<IfcInspectionSnapshot, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref Nm5LwzMSfYr, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IfcInspectionSnapshot, string> action = Nm5LwzMSfYr;
			Action<IfcInspectionSnapshot, string> action2;
			do
			{
				action2 = action;
				Action<IfcInspectionSnapshot, string> value2 = (Action<IfcInspectionSnapshot, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref Nm5LwzMSfYr, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IfcExportResult> ExportCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<IfcExportResult> action = v7nLQVnBDG8;
			Action<IfcExportResult> action2;
			do
			{
				action2 = action;
				Action<IfcExportResult> value2 = (Action<IfcExportResult>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref v7nLQVnBDG8, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IfcExportResult> action = v7nLQVnBDG8;
			Action<IfcExportResult> action2;
			do
			{
				action2 = action;
				Action<IfcExportResult> value2 = (Action<IfcExportResult>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref v7nLQVnBDG8, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public IFCExportHandler(Document document_1)
	{
		xQYLwFpd4Ak = document_1;
		fp9LwYtsx3x = ExternalEvent.Create(this);
	}

	public void jv2LwosEa30(double double_2 = 10.0, double double_3 = 0.01)
	{
		OlALQnMwfod = double_2;
		aDuLQsCXAaT = double_3;
		VnaLwAG0Y3d(null);
	}

	public void ocuLwk3JbSP(IfcExportRequest ifcExportRequest_1)
	{
		if (ifcExportRequest_1 == null)
		{
			throw new ArgumentNullException("request");
		}
		VnaLwAG0Y3d(ifcExportRequest_1);
	}

	private void VnaLwAG0Y3d(IfcExportRequest ifcExportRequest_1)
	{
		if (slkLwpFSPIy || ESGLwdUWMSa)
		{
			throw new InvalidOperationException("Đang chờ Revit xử lý hoặc cửa sổ đã đóng.");
		}
		u73LwtFoIIt = ifcExportRequest_1;
		ESGLwdUWMSa = true;
		try
		{
			ExternalEventRequest externalEventRequest = fp9LwYtsx3x.Raise();
			if (externalEventRequest != ExternalEventRequest.Accepted)
			{
				throw new InvalidOperationException("Revit chưa nhận yêu cầu: " + externalEventRequest.ToString() + ". Hãy thử lại.");
			}
		}
		catch
		{
			ESGLwdUWMSa = false;
			u73LwtFoIIt = null;
			throw;
		}
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (slkLwpFSPIy)
			{
				return;
			}
			Document document = uiapplication_0.ActiveUIDocument?.Document;
			if (document == null || !document.IsValidObject || document.IsFamilyDocument)
			{
				throw new InvalidOperationException("Hãy mở hoặc kích hoạt một project Revit hợp lệ (không phải Family).");
			}
			if (u73LwtFoIIt != null && (xQYLwFpd4Ak == null || !xQYLwFpd4Ak.IsValidObject || !document.Equals(xQYLwFpd4Ak)))
			{
				throw new InvalidOperationException("Model hiện hành đã thay đổi. Quét lại model trước khi xuất để không dùng nhầm ID link.");
			}
			xQYLwFpd4Ak = document;
			if (u73LwtFoIIt != null)
			{
				IfcExportResult obj = IfcExportService.Export(document, u73LwtFoIIt);
				if (!slkLwpFSPIy)
				{
					v7nLQVnBDG8?.Invoke(obj);
				}
				return;
			}
			IfcInspectionSnapshot ifcInspectionSnapshot2 = IfcModelInspector.m7cLXFqlBpU(document, OlALQnMwfod, aDuLQsCXAaT);
			try
			{
				IfcInspectionLogger.Log(ifcInspectionSnapshot2);
			}
			catch (Exception ex)
			{
				ifcInspectionSnapshot2.Issues.Add(IfcTransformMath.Issue(ifcInspectionSnapshot2.Host, "IO001", "Cảnh báo", "Không ghi được log: " + ex.Message));
				ifcInspectionSnapshot2.LogPath = "";
			}
			Nm5LwzMSfYr?.Invoke(ifcInspectionSnapshot2, null);
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("[IFC] Khong quet duoc model", ex2);
			if (u73LwtFoIIt != null)
			{
				v7nLQVnBDG8?.Invoke(new IfcExportResult
				{
					Settings = u73LwtFoIIt,
					Error = ex2.Message
				});
			}
			else
			{
				Nm5LwzMSfYr?.Invoke(null, ex2.Message);
			}
		}
		finally
		{
			ESGLwdUWMSa = false;
			u73LwtFoIIt = null;
			if (slkLwpFSPIy)
			{
				fp9LwYtsx3x.Dispose();
			}
		}
	}

	public string GetName()
	{
		return "HT IFC Export";
	}

	public void Dispose()
	{
		if (!slkLwpFSPIy)
		{
			slkLwpFSPIy = true;
			Nm5LwzMSfYr = null;
			v7nLQVnBDG8 = null;
			if (!ESGLwdUWMSa)
			{
				fp9LwYtsx3x.Dispose();
			}
		}
	}

	internal static bool KQLjN6wW1XURFfDm7YhM()
	{
		return b5SS67wWu5kEvqaGdRKs == null;
	}
}

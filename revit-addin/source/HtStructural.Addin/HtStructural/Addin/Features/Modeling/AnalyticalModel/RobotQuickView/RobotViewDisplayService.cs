using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.RobotQuickView;

public static class RobotViewDisplayService
{
	private sealed class qnBcKqBgawnQIBPuFcdq
	{
		public RobotComConnection VKcBgKB9P32;

		public object View;

		public object pGWBgEs5n2X;

		private static object igUlFGIQOCGf0GoKlZ3q;

		public object ParamsDisplay => VKcBgKB9P32.Get(View, "ParamsDisplay");

		public object ParamsDiagram => VKcBgKB9P32.Get(View, "ParamsDiagram");

		public object ParamsFeMap => VKcBgKB9P32.Get(View, "ParamsFeMap");

		public void Refresh()
		{
			VKcBgKB9P32.iPnm8BEC5XZ(View, "Redraw", 0);
			VKcBgKB9P32.iPnm8BEC5XZ(pGWBgEs5n2X, "Refresh");
		}

		internal static bool TTE2n2IQqj6Rv3wCTFGI()
		{
			return igUlFGIQOCGf0GoKlZ3q == null;
		}
	}

	private static string wNAjFMVh3aJ;

	internal static object j9DJep61fSOUveVJn0Nd;

	private static qnBcKqBgawnQIBPuFcdq C4bjAkGtViZ(out string string_1)
	{
		string_1 = null;
		RobotComSession instance = RobotComSession.Instance;
		if (instance.akljYpUfpB8())
		{
			object obj = instance.uZGjdVvUT0B(out var object_);
			if (obj == null)
			{
				string_1 = "Robot chưa mở cửa sổ nhìn nào. Hãy mở một view (ví dụ tab 3D) rồi thử lại.";
				return null;
			}
			return new qnBcKqBgawnQIBPuFcdq
			{
				VKcBgKB9P32 = instance.Com,
				View = obj,
				pGWBgEs5n2X = object_
			};
		}
		string_1 = instance.LastError ?? "Không kết nối được Robot.";
		return null;
	}

	public static bool? xN5jAAE1klm(int int_0)
	{
		try
		{
			qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var _);
			if (qnBcKqBgawnQIBPuFcdq2 != null)
			{
				object paramsDisplay = qnBcKqBgawnQIBPuFcdq2.ParamsDisplay;
				if (paramsDisplay != null)
				{
					object obj = qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "IsOn", int_0);
					if (obj != null)
					{
						return Convert.ToBoolean(obj);
					}
					return null;
				}
				return null;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public static string O7tjAFAThUP(int int_0, bool bool_0)
	{
		qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var string_);
		if (qnBcKqBgawnQIBPuFcdq2 == null)
		{
			return string_;
		}
		object paramsDisplay = qnBcKqBgawnQIBPuFcdq2.ParamsDisplay;
		if (paramsDisplay != null)
		{
			qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "Set", int_0, bool_0);
			if (!qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.LastOk)
			{
				return $"Robot từ chối đổi thuộc tính hiển thị {int_0}: {qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.LastError}";
			}
			qnBcKqBgawnQIBPuFcdq2.Refresh();
			return null;
		}
		return "Không lấy được ParamsDisplay của cửa sổ nhìn.";
	}

	public static string md6jAYLpsfy(int[] int_0, bool bool_0)
	{
		if (int_0 == null || int_0.Length == 0)
		{
			return null;
		}
		qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var string_);
		if (qnBcKqBgawnQIBPuFcdq2 != null)
		{
			object paramsDisplay = qnBcKqBgawnQIBPuFcdq2.ParamsDisplay;
			if (paramsDisplay == null)
			{
				return "Không lấy được ParamsDisplay của cửa sổ nhìn.";
			}
			foreach (int num in int_0)
			{
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "Set", num, bool_0);
			}
			qnBcKqBgawnQIBPuFcdq2.Refresh();
			return null;
		}
		return string_;
	}

	public static int? CdMjAdyIRQB()
	{
		try
		{
			qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var _);
			if (qnBcKqBgawnQIBPuFcdq2 != null)
			{
				object paramsDisplay = qnBcKqBgawnQIBPuFcdq2.ParamsDisplay;
				if (paramsDisplay != null)
				{
					object obj = qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Get(paramsDisplay, "SymbolSize");
					if (obj != null)
					{
						return Convert.ToInt32(obj);
					}
					return null;
				}
				return null;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public static string IByjApf4o3h(int int_0)
	{
		qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var string_);
		if (qnBcKqBgawnQIBPuFcdq2 != null)
		{
			if (int_0 < 1)
			{
				int_0 = 1;
			}
			if (int_0 > 100)
			{
				int_0 = 100;
			}
			object paramsDisplay = qnBcKqBgawnQIBPuFcdq2.ParamsDisplay;
			if (paramsDisplay != null)
			{
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(paramsDisplay, "SymbolSize", (short)int_0);
			}
			qnBcKqBgawnQIBPuFcdq2.Refresh();
			return null;
		}
		return string_;
	}

	private static void OA3jAtWlgP5(RobotComConnection robotComConnection_0, object object_1)
	{
		if (object_1 == null)
		{
			return;
		}
		int[] s8ujYF8OQMB = RobotDiagramAttributeIds.s8ujYF8OQMB;
		foreach (int num in s8ujYF8OQMB)
		{
			object obj = ((qnBcKqBgawnQIBPuFcdq)(object)robotComConnection_0).VKcBgKB9P32.iPnm8BEC5XZ(object_1, "IsOn", num);
			if (obj != null)
			{
				bool flag;
				try
				{
					flag = Convert.ToBoolean(obj);
				}
				catch
				{
					continue;
				}
				if (flag)
				{
					((qnBcKqBgawnQIBPuFcdq)(object)robotComConnection_0).VKcBgKB9P32.iPnm8BEC5XZ(object_1, "Set", num, false);
				}
			}
		}
	}

	public static string sy2jAziKLZ9(int int_0, string string_1)
	{
		qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var string_2);
		if (qnBcKqBgawnQIBPuFcdq2 != null)
		{
			UW8jFiw8jhl((RobotComConnection)(object)qnBcKqBgawnQIBPuFcdq2, string_1);
			object paramsDiagram = qnBcKqBgawnQIBPuFcdq2.ParamsDiagram;
			if (paramsDiagram != null)
			{
				OA3jAtWlgP5((RobotComConnection)(object)qnBcKqBgawnQIBPuFcdq2, paramsDiagram);
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDiagram, "Set", int_0, true);
				if (qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.LastOk)
				{
					qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(paramsDiagram, "Descriptions", 2);
					qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(paramsDiagram, "Filling", 1);
					qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(paramsDiagram, "Values", 1);
					qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(paramsDiagram, "PositiveNegative", 1);
					qnBcKqBgawnQIBPuFcdq2.Refresh();
					return null;
				}
				return "Robot từ chối bật biểu đồ: " + qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.LastError + ". Thường do mô hình chưa được tính - hãy chạy Calculations trước.";
			}
			return "Không lấy được ParamsDiagram của cửa sổ nhìn.";
		}
		return string_2;
	}

	public static string YKBjFVqPKZo(int int_0, string string_1)
	{
		qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var string_2);
		if (qnBcKqBgawnQIBPuFcdq2 == null)
		{
			return string_2;
		}
		UW8jFiw8jhl((RobotComConnection)(object)qnBcKqBgawnQIBPuFcdq2, string_1);
		object paramsDiagram = qnBcKqBgawnQIBPuFcdq2.ParamsDiagram;
		if (paramsDiagram != null)
		{
			OA3jAtWlgP5((RobotComConnection)(object)qnBcKqBgawnQIBPuFcdq2, paramsDiagram);
			qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDiagram, "Set", int_0, true);
			if (!qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.LastOk)
			{
				return "Robot từ chối bật biểu đồ phản lực: " + qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.LastError + ". Thường do mô hình chưa được tính.";
			}
			qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(paramsDiagram, "Descriptions", 2);
			qnBcKqBgawnQIBPuFcdq2.Refresh();
			return null;
		}
		return "Không lấy được ParamsDiagram của cửa sổ nhìn.";
	}

	public static string bnkjFnn6EJM(int int_0, string string_1)
	{
		qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var string_2);
		if (qnBcKqBgawnQIBPuFcdq2 != null)
		{
			UW8jFiw8jhl((RobotComConnection)(object)qnBcKqBgawnQIBPuFcdq2, string_1);
			OA3jAtWlgP5((RobotComConnection)(object)qnBcKqBgawnQIBPuFcdq2, qnBcKqBgawnQIBPuFcdq2.ParamsDiagram);
			object paramsFeMap = qnBcKqBgawnQIBPuFcdq2.ParamsFeMap;
			if (paramsFeMap != null)
			{
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(paramsFeMap, "CurrentResult", int_0);
				if (!qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.LastOk)
				{
					return "Robot từ chối đặt loại kết quả cho tấm: " + qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.LastError + ". Thường do mô hình chưa được tính.";
				}
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(paramsFeMap, "WithDescription", true);
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(paramsFeMap, "Layer", 1);
				object paramsDisplay = qnBcKqBgawnQIBPuFcdq2.ParamsDisplay;
				if (paramsDisplay != null)
				{
					qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "Set", 38, true);
				}
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(qnBcKqBgawnQIBPuFcdq2.View, "SetVisibilityStatus", 61, int_0);
				qnBcKqBgawnQIBPuFcdq2.Refresh();
				return null;
			}
			return "Không lấy được ParamsFeMap của cửa sổ nhìn.";
		}
		return string_2;
	}

	public static string HbDjFsyTWAg(bool bool_0)
	{
		qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var string_);
		if (qnBcKqBgawnQIBPuFcdq2 != null)
		{
			object paramsDisplay = qnBcKqBgawnQIBPuFcdq2.ParamsDisplay;
			if (paramsDisplay != null)
			{
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "Set", 42, bool_0);
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "Set", 94, bool_0);
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "Set", 88, bool_0);
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "Set", 39, bool_0);
			}
			qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(qnBcKqBgawnQIBPuFcdq2.View, "SetVisibilityStatus", 42, bool_0 ? 1 : 0);
			qnBcKqBgawnQIBPuFcdq2.Refresh();
			return null;
		}
		return string_;
	}

	public static string mGWjFHTmNfN()
	{
		qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var string_);
		if (qnBcKqBgawnQIBPuFcdq2 == null)
		{
			return string_;
		}
		OA3jAtWlgP5((RobotComConnection)(object)qnBcKqBgawnQIBPuFcdq2, qnBcKqBgawnQIBPuFcdq2.ParamsDiagram);
		object paramsFeMap = qnBcKqBgawnQIBPuFcdq2.ParamsFeMap;
		if (paramsFeMap != null)
		{
			qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(paramsFeMap, "CurrentResult", 0);
		}
		object paramsDisplay = qnBcKqBgawnQIBPuFcdq2.ParamsDisplay;
		if (paramsDisplay != null)
		{
			int[] array = new int[19]
			{
				3, 2, 36, 66, 11, 14, 12, 16, 17, 18,
				42, 89, 35, 64, 87, 94, 39, 38, 88
			};
			foreach (int num in array)
			{
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "Set", num, false);
			}
			qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "Set", 4, true);
			qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "Set", 33, true);
			qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDisplay, "Set", 34, true);
		}
		qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(qnBcKqBgawnQIBPuFcdq2.View, "SetVisibilityStatus", 61, 0);
		qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(qnBcKqBgawnQIBPuFcdq2.View, "SetVisibilityStatus", 42, 0);
		qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(qnBcKqBgawnQIBPuFcdq2.View, "SetVisibilityStatus", 33, 0);
		qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(qnBcKqBgawnQIBPuFcdq2.View, "SetVisibilityStatus", 32, 0);
		qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(qnBcKqBgawnQIBPuFcdq2.View, "SetVisibilityStatus", 41, 0);
		qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(qnBcKqBgawnQIBPuFcdq2.View, "SetVisibilityStatus", 43, 0);
		qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(qnBcKqBgawnQIBPuFcdq2.View, "SetVisibilityStatus", 48, 0);
		qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(qnBcKqBgawnQIBPuFcdq2.View, "DiagramMagnification", 0);
		qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(qnBcKqBgawnQIBPuFcdq2.View, "Redraw", 1);
		qnBcKqBgawnQIBPuFcdq2.Refresh();
		return null;
	}

	public static double? y0sjFU9GuNb()
	{
		try
		{
			qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var _);
			if (qnBcKqBgawnQIBPuFcdq2 != null)
			{
				object paramsDiagram = qnBcKqBgawnQIBPuFcdq2.ParamsDiagram;
				if (paramsDiagram != null)
				{
					int[] s8ujYF8OQMB = RobotDiagramAttributeIds.s8ujYF8OQMB;
					foreach (int num in s8ujYF8OQMB)
					{
						object obj = qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDiagram, "IsOn", num);
						if (obj != null && Convert.ToBoolean(obj))
						{
							object obj2 = qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDiagram, "GetScale", num);
							if (obj2 != null)
							{
								return Convert.ToDouble(obj2);
							}
						}
					}
					return null;
				}
				return null;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public static string esOjFLFE0t2(double double_0)
	{
		qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var string_);
		if (qnBcKqBgawnQIBPuFcdq2 == null)
		{
			return string_;
		}
		if (!(double_0 > 0.0001))
		{
			double_0 = 0.0001;
		}
		object paramsDiagram = qnBcKqBgawnQIBPuFcdq2.ParamsDiagram;
		if (paramsDiagram != null)
		{
			int[] s8ujYF8OQMB = RobotDiagramAttributeIds.s8ujYF8OQMB;
			foreach (int num in s8ujYF8OQMB)
			{
				object obj = qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDiagram, "IsOn", num);
				if (obj != null && Convert.ToBoolean(obj))
				{
					qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.iPnm8BEC5XZ(paramsDiagram, "SetScale", num, double_0);
				}
			}
			qnBcKqBgawnQIBPuFcdq2.Refresh();
			return null;
		}
		return "Không lấy được ParamsDiagram của cửa sổ nhìn.";
	}

	public static string nM1jFCK3Kfh(int int_0)
	{
		qnBcKqBgawnQIBPuFcdq qnBcKqBgawnQIBPuFcdq2 = C4bjAkGtViZ(out var string_);
		if (qnBcKqBgawnQIBPuFcdq2 != null)
		{
			object obj = qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Get(qnBcKqBgawnQIBPuFcdq2.View, "DiagramMagnification");
			if (obj != null)
			{
				int num;
				try
				{
					num = Convert.ToInt32(obj);
				}
				catch
				{
					return "Không đọc được hệ số phóng biểu đồ.";
				}
				num += int_0;
				if (num < -100)
				{
					num = -100;
				}
				if (num > 100)
				{
					num = 100;
				}
				qnBcKqBgawnQIBPuFcdq2.VKcBgKB9P32.Set(qnBcKqBgawnQIBPuFcdq2.View, "DiagramMagnification", num);
				qnBcKqBgawnQIBPuFcdq2.Refresh();
				return null;
			}
			return "Không đọc được hệ số phóng biểu đồ.";
		}
		return string_;
	}

	private static void UW8jFiw8jhl(RobotComConnection robotComConnection_0, string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_1) || string.Equals(wNAjFMVh3aJ, string_1, StringComparison.Ordinal))
		{
			return;
		}
		object project = RobotComSession.Instance.Project;
		if (project == null)
		{
			return;
		}
		object obj = ((qnBcKqBgawnQIBPuFcdq)(object)robotComConnection_0).VKcBgKB9P32.Get(project, "Preferences");
		if (obj != null)
		{
			object obj2 = ((qnBcKqBgawnQIBPuFcdq)(object)robotComConnection_0).VKcBgKB9P32.Get(obj, "Units");
			if (obj2 != null)
			{
				RZZjFehPP5p(robotComConnection_0, obj2, 7, string_1);
				RZZjFehPP5p(robotComConnection_0, obj2, 8, string_1);
				((qnBcKqBgawnQIBPuFcdq)(object)robotComConnection_0).VKcBgKB9P32.iPnm8BEC5XZ(obj2, "Refresh");
				wNAjFMVh3aJ = string_1;
				LogHelper.Log("[QuickView] Da doi don vi luc sang " + string_1 + ".");
			}
		}
	}

	private static void RZZjFehPP5p(RobotComConnection robotComConnection_0, object object_1, int int_0, object object_2)
	{
		object obj = ((qnBcKqBgawnQIBPuFcdq)(object)robotComConnection_0).VKcBgKB9P32.iPnm8BEC5XZ(object_1, "Get", int_0);
		if (obj != null)
		{
			((qnBcKqBgawnQIBPuFcdq)(object)robotComConnection_0).VKcBgKB9P32.Set(obj, "Name", object_2);
			((qnBcKqBgawnQIBPuFcdq)(object)robotComConnection_0).VKcBgKB9P32.iPnm8BEC5XZ(object_1, "Set", int_0, obj);
		}
	}

	public static void wWNjFlk0CuU()
	{
		wNAjFMVh3aJ = null;
	}

	internal static bool FmIoN161IF0cLXq3Xj0k()
	{
		return j9DJep61fSOUveVJn0Nd == null;
	}
}

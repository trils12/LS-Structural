using System;
using System.Collections.Generic;
using System.Reflection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public static class RobotModelBuilder
{
	internal static object r5KngY6wgDplAW8xLuaJ;

	public static bool lbxmgND2Spx(StructuralModel3D structuralModel3D_0, out string string_0)
	{
		string_0 = string.Empty;
		if (structuralModel3D_0 != null)
		{
			try
			{
				Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
				if (typeFromProgID == null)
				{
					string_0 = "Không tìm thấy phần mềm Robot Structural Analysis trên máy tính.";
					return false;
				}
				object obj = Activator.CreateInstance(typeFromProgID);
				if (obj != null)
				{
					typeFromProgID.InvokeMember("Visible", BindingFlags.SetProperty, null, obj, new object[1] { true });
					object obj2 = typeFromProgID.InvokeMember("Project", BindingFlags.GetProperty, null, obj, null);
					Type type = obj2.GetType();
					type.InvokeMember("New", BindingFlags.InvokeMethod, null, obj2, new object[1] { 25 });
					object obj3 = type.InvokeMember("Structure", BindingFlags.GetProperty, null, obj2, null);
					Type type2 = obj3.GetType();
					object nodes = type2.InvokeMember("Nodes", BindingFlags.GetProperty, null, obj3, null);
					Type G0lvE2m66KV = nodes.GetType();
					object obj4 = type2.InvokeMember("Bars", BindingFlags.GetProperty, null, obj3, null);
					Type type3 = obj4.GetType();
					int WPovEfEQvYC = 1;
					Dictionary<string, int> OoMvE01Ilfi = new Dictionary<string, int>();
					Func<Point3DData, int> func = (Point3DData pt) =>
					{
						string key = $"{pt.X:F3}_{pt.Y:F3}_{pt.Z:F3}";
						if (!OoMvE01Ilfi.ContainsKey(key))
						{
							G0lvE2m66KV.InvokeMember("Create", BindingFlags.InvokeMethod, null, nodes, new object[4] { WPovEfEQvYC, pt.X, pt.Y, pt.Z });
							OoMvE01Ilfi[key] = WPovEfEQvYC;
							WPovEfEQvYC++;
						}
						return OoMvE01Ilfi[key];
					};
					int num = 1;
					foreach (ColumnMember3D column in structuralModel3D_0.Columns)
					{
						int num2 = func(column.BottomPoint);
						int num3 = func(column.TopPoint);
						type3.InvokeMember("Create", BindingFlags.InvokeMethod, null, obj4, new object[3] { num, num2, num3 });
						num++;
					}
					foreach (BeamMember3D beam in structuralModel3D_0.Beams)
					{
						int num4 = func(beam.StartPoint);
						int num5 = func(beam.EndPoint);
						type3.InvokeMember("Create", BindingFlags.InvokeMethod, null, obj4, new object[3] { num, num4, num5 });
						num++;
					}
					type2.InvokeMember("Labels", BindingFlags.GetProperty, null, obj3, null).GetType();
					foreach (FootingMember3D footing in structuralModel3D_0.Footings)
					{
						func(footing.CenterPoint);
					}
					return true;
				}
				string_0 = "Không thể khởi tạo kết nối với Robot Structural Analysis.";
				return false;
			}
			catch (Exception ex)
			{
				string_0 = "Lỗi xuất Robot Structural: " + ex.Message;
				return false;
			}
		}
		string_0 = "Dữ liệu mô hình rỗng.";
		return false;
	}

	internal static bool sVA37j6waFEVTYbRyRg1()
	{
		return r5KngY6wgDplAW8xLuaJ == null;
	}
}

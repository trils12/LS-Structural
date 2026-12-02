using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Beam;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public static class RebarApiCompat
{
	internal static object FbmpDbQeJlRX7HdeIWga;

	public static Rebar CreateFromCurves(object doc, RebarStyle style, object barType, Element startHook, Element endHook, object host, object norm, IList<Curve> curves, HTRebarHookOrientation startHookOrient, HTRebarHookOrientation endHookOrient, bool useExistingShapeIfPossible, bool createNewShape)
	{
		Assembly assembly = typeof(Rebar).Assembly;
		Type type = assembly.GetType("Autodesk.Revit.DB.Structure.BarTerminationsData");
		if (!(type != null))
		{
			Type type2 = assembly.GetType("Autodesk.Revit.DB.Structure.RebarHookOrientation");
			object obj = Enum.Parse(type2, "Left");
			object obj2 = Enum.Parse(type2, "Right");
			MethodInfo method = typeof(Rebar).GetMethod("CreateFromCurves", new Type[12]
			{
				typeof(Document),
				typeof(RebarStyle),
				typeof(RebarBarType),
				typeof(RebarHookType),
				typeof(RebarHookType),
				typeof(Element),
				typeof(XYZ),
				typeof(IList<Curve>),
				type2,
				type2,
				typeof(bool),
				typeof(bool)
			});
			try
			{
				return (Rebar)method.Invoke(null, new object[12]
				{
					doc,
					style,
					barType,
					startHook,
					endHook,
					host,
					norm,
					curves,
					(startHookOrient != HTRebarHookOrientation.Left) ? obj2 : obj,
					(endHookOrient != HTRebarHookOrientation.Left) ? obj2 : obj,
					useExistingShapeIfPossible,
					createNewShape
				});
			}
			catch (Exception ex)
			{
				YcaeVjCEqiq("CreateFromCurves net48/2019-2023 error: " + ex.Message);
				if (startHook != null || endHook != null)
				{
					try
					{
						Rebar rebar = (Rebar)method.Invoke(null, new object[12]
						{
							doc, style, barType, null, null, host, norm, curves, obj, obj,
							useExistingShapeIfPossible, createNewShape
						});
						if (rebar != null)
						{
							try
							{
								if (startHook != null)
								{
									rebar.SetHookTypeId(0, startHook.Id);
								}
								if (endHook != null)
								{
									rebar.SetHookTypeId(1, endHook.Id);
								}
							}
							catch
							{
							}
							return rebar;
						}
					}
					catch
					{
					}
				}
				throw;
			}
		}
		object obj5 = Activator.CreateInstance(type, doc);
		if (startHook != null)
		{
			type.GetProperty("HookTypeIdAtStart").SetValue(obj5, startHook.Id);
		}
		if (endHook != null)
		{
			type.GetProperty("HookTypeIdAtEnd").SetValue(obj5, endHook.Id);
		}
		Type? type3 = assembly.GetType("Autodesk.Revit.DB.Structure.RebarTerminationOrientation");
		object obj6 = Enum.Parse(type3, "Left");
		object obj7 = Enum.Parse(type3, "Right");
		type.GetProperty("TerminationOrientationAtStart").SetValue(obj5, (startHookOrient != HTRebarHookOrientation.Left) ? obj7 : obj6);
		type.GetProperty("TerminationOrientationAtEnd").SetValue(obj5, (endHookOrient != HTRebarHookOrientation.Left) ? obj7 : obj6);
		MethodInfo method2 = typeof(Rebar).GetMethod("CreateFromCurves", new Type[9]
		{
			typeof(Document),
			typeof(RebarStyle),
			typeof(RebarBarType),
			typeof(Element),
			typeof(XYZ),
			typeof(IList<Curve>),
			type,
			typeof(bool),
			typeof(bool)
		});
		try
		{
			return (Rebar)method2.Invoke(null, new object[9] { doc, style, barType, host, norm, curves, obj5, useExistingShapeIfPossible, createNewShape });
		}
		catch (Exception ex2)
		{
			YcaeVjCEqiq("CreateFromCurves net2024+ error: " + ex2.Message);
			if (startHook != null || endHook != null)
			{
				try
				{
					object obj8 = Activator.CreateInstance(type, doc);
					Rebar rebar2 = (Rebar)method2.Invoke(null, new object[9] { doc, style, barType, host, norm, curves, obj8, useExistingShapeIfPossible, createNewShape });
					if (rebar2 != null)
					{
						try
						{
							if (startHook != null)
							{
								rebar2.SetHookTypeId(0, startHook.Id);
							}
							if (endHook != null)
							{
								rebar2.SetHookTypeId(1, endHook.Id);
							}
						}
						catch
						{
						}
						return rebar2;
					}
				}
				catch
				{
				}
			}
			throw;
		}
	}

	public static Rebar CreateFreeForm(object doc, object barType, object host, IList<Curve> singleBarCurves)
	{
		if (singleBarCurves == null || singleBarCurves.Count == 0)
		{
			return null;
		}
		Assembly assembly = typeof(Rebar).Assembly;
		try
		{
			YcaeVjCEqiq($"CreateFreeForm: curvesCount={singleBarCurves.Count}");
			for (int i = 0; i < singleBarCurves.Count; i++)
			{
				Curve curve = singleBarCurves[i];
				YcaeVjCEqiq($"  Curve[{i}]: type={curve.GetType().Name}, length={curve.Length:F4}, start={curve.Evaluate(0.0, normalized: true)}, end={curve.Evaluate(1.0, normalized: true)}");
			}
		}
		catch
		{
		}
		try
		{
			Type type = assembly.GetType("Autodesk.Revit.DB.Structure.RebarFreeFormCreationResult");
			if (type != null)
			{
				MethodInfo method = typeof(Rebar).GetMethod("CreateFreeForm", new Type[5]
				{
					typeof(Document),
					typeof(RebarBarType),
					typeof(Element),
					typeof(IList<IList<Curve>>),
					typeof(RebarStyle)
				});
				if (method != null)
				{
					IList<IList<Curve>> list = new List<IList<Curve>> { singleBarCurves };
					object[] parameters = new object[5]
					{
						doc,
						barType,
						host,
						list,
						RebarStyle.Standard
					};
					object obj2 = method.Invoke(null, parameters);
					if (obj2 != null)
					{
						PropertyInfo property = type.GetProperty("Error");
						if (property != null)
						{
							object value = property.GetValue(obj2);
							if (value != null)
							{
								string text = value.ToString();
								if (text != "Success")
								{
									string text2 = "Revit FreeForm Validation failed: " + text;
									YcaeVjCEqiq(text2);
									throw new Exception(text2);
								}
							}
						}
						PropertyInfo property2 = type.GetProperty("Rebar");
						if (property2 != null)
						{
							if (property2.GetValue(obj2) is Rebar rebar)
							{
								try
								{
									RebarFreeFormAccessor freeFormAccessor = rebar.GetFreeFormAccessor();
									if (freeFormAccessor != null)
									{
										Type type2 = assembly.GetType("Autodesk.Revit.DB.Structure.RebarWorkInstructions");
										if (type2 != null)
										{
											object obj3 = Enum.Parse(type2, "Bent");
											freeFormAccessor.WorkshopInstructions = (RebarWorkInstructions)obj3;
										}
									}
								}
								catch
								{
								}
								return rebar;
							}
							throw new Exception("Rebar object created is null.");
						}
					}
				}
			}
		}
		catch (Exception exception_)
		{
			YcaeVjCEqiq("Reflection Freeform Revit >= 2025/2027 loi", exception_);
			throw;
		}
		try
		{
			Type type3 = assembly.GetType("Autodesk.Revit.DB.Structure.RebarFreeFormValidationResult");
			if (type3 != null)
			{
				MethodInfo method2 = typeof(Rebar).GetMethod("CreateFreeForm", new Type[5]
				{
					typeof(Document),
					typeof(RebarBarType),
					typeof(Element),
					typeof(IList<IList<Curve>>),
					type3.MakeByRefType()
				});
				if (method2 != null)
				{
					IList<IList<Curve>> list2 = new List<IList<Curve>> { singleBarCurves };
					object obj5 = Activator.CreateInstance(type3);
					object[] array = new object[5] { doc, barType, host, list2, obj5 };
					Rebar rebar2 = (Rebar)method2.Invoke(null, array);
					if (array[4] != null)
					{
						string text3 = array[4].ToString();
						if (text3 != "Success")
						{
							string text4 = "Revit FreeForm Validation failed: " + text3;
							YcaeVjCEqiq(text4);
							throw new Exception(text4);
						}
					}
					if (rebar2 != null)
					{
						if (rebar2 != null)
						{
							try
							{
								RebarFreeFormAccessor freeFormAccessor2 = rebar2.GetFreeFormAccessor();
								if (freeFormAccessor2 != null)
								{
									Type type4 = assembly.GetType("Autodesk.Revit.DB.Structure.RebarWorkInstructions");
									if (type4 != null)
									{
										object obj6 = Enum.Parse(type4, "Bent");
										freeFormAccessor2.WorkshopInstructions = (RebarWorkInstructions)obj6;
									}
								}
							}
							catch
							{
							}
						}
						return rebar2;
					}
					throw new Exception("Rebar object created is null.");
				}
			}
		}
		catch (Exception exception_2)
		{
			YcaeVjCEqiq("Reflection Freeform Revit 2023-2024 loi", exception_2);
			throw;
		}
		try
		{
			Type type5 = assembly.GetType("Autodesk.Revit.DB.CurveLoop");
			if (type5 != null)
			{
				MethodInfo method3 = typeof(Rebar).GetMethod("CreateFreeForm", new Type[4]
				{
					typeof(Document),
					typeof(RebarBarType),
					typeof(Element),
					typeof(IList<>).MakeGenericType(type5)
				});
				if (method3 != null)
				{
					MethodInfo method4 = type5.GetMethod("Create", new Type[1] { typeof(IList<Curve>) });
					if (method4 != null)
					{
						object obj8 = method4.Invoke(null, new object[1] { singleBarCurves });
						Type type6 = typeof(List<>).MakeGenericType(type5);
						object obj9 = Activator.CreateInstance(type6);
						type6.GetMethod("Add").Invoke(obj9, new object[1] { obj8 });
						object[] parameters2 = new object[4] { doc, barType, host, obj9 };
						Rebar rebar3 = (Rebar)method3.Invoke(null, parameters2);
						if (rebar3 == null)
						{
							throw new Exception("Rebar object created is null (Revit <= 2022).");
						}
						return rebar3;
					}
				}
			}
		}
		catch (Exception exception_3)
		{
			YcaeVjCEqiq("Reflection Freeform Revit <= 2022 loi", exception_3);
			throw;
		}
		return null;
	}

	public static void YcaeVjCEqiq(object object_1, Exception exception_0 = null)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = Path.Combine(text, "curved_beam_rebar_log.txt");
			string text2 = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {object_1}";
			if (exception_0 != null)
			{
				text2 += $"\nException: {exception_0.Message}\nStackTrace: {exception_0.StackTrace}";
				if (exception_0.InnerException != null)
				{
					text2 += $"\nInnerException: {exception_0.InnerException.Message}\nInnerStackTrace: {exception_0.InnerException.StackTrace}";
				}
			}
			text2 += "\n--------------------------------------------------\n";
			File.AppendAllText(path, text2, Encoding.UTF8);
		}
		catch
		{
		}
	}

	public static void nY9eVN6TaEe(object object_1, XYZ xyz_0)
	{
		if (object_1 == null)
		{
			return;
		}
		try
		{
			((Element)object_1).Document.Regenerate();
			IList<Curve> centerlineCurves = ((Rebar)object_1).GetCenterlineCurves(true, true, true, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count != 1)
			{
				return;
			}
			IList<Curve> centerlineCurves2 = ((Rebar)object_1).GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves2 == null || centerlineCurves2.Count == 0)
			{
				return;
			}
			XYZ endPoint = centerlineCurves2[0].GetEndPoint(0);
			XYZ endPoint2 = centerlineCurves2[centerlineCurves2.Count - 1].GetEndPoint(1);
			XYZ endPoint3 = centerlineCurves[0].GetEndPoint(0);
			XYZ endPoint4 = centerlineCurves[0].GetEndPoint(1);
			YcaeVjCEqiq($"CorrectVerticalStirrupHooks: rebarId={((Element)object_1).Id}, curves={centerlineCurves2.Count}");
			XYZ xYZ;
			XYZ xYZ2;
			if (endPoint3.DistanceTo(endPoint) >= endPoint4.DistanceTo(endPoint))
			{
				xYZ = endPoint - endPoint4;
				xYZ2 = endPoint2 - endPoint3;
			}
			else
			{
				xYZ = endPoint - endPoint3;
				xYZ2 = endPoint2 - endPoint4;
			}
			double num = xYZ.DotProduct(xyz_0);
			double num2 = xYZ2.DotProduct(xyz_0);
			YcaeVjCEqiq($"startVec={xYZ} dot={num:F4}  endVec={xYZ2} dot={num2:F4}  target={xyz_0}");
			bool flag = num < -0.001;
			bool flag2 = num2 < -0.001;
			if (flag || flag2)
			{
				bool flag3 = false;
				bool flag4 = false;
				try
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor = ((Rebar)object_1).GetShapeDrivenAccessor();
					if (shapeDrivenAccessor != null)
					{
						Type type = shapeDrivenAccessor.GetType();
						MethodInfo methodInfo = type.GetMethod("GetHookOrientation") ?? type.GetMethod("GetTerminationOrientation");
						MethodInfo methodInfo2 = type.GetMethod("SetHookOrientation") ?? type.GetMethod("SetTerminationOrientation");
						if (methodInfo != null && methodInfo2 != null)
						{
							Type parameterType = methodInfo2.GetParameters()[1].ParameterType;
							object obj = Enum.Parse(parameterType, "Left");
							object obj2 = Enum.Parse(parameterType, "Right");
							if (flag)
							{
								object obj3 = methodInfo.Invoke(shapeDrivenAccessor, new object[1] { 0 });
								object obj4 = ((!(obj3?.ToString() == "Left")) ? obj : obj2);
								methodInfo2.Invoke(shapeDrivenAccessor, new object[2] { 0, obj4 });
								object obj5 = methodInfo.Invoke(shapeDrivenAccessor, new object[1] { 0 });
								flag3 = obj5?.ToString() != obj3?.ToString();
								YcaeVjCEqiq($"Acc.StartHook: {obj3}→{obj4}  verify={obj5}  ok={flag3}");
							}
							if (flag2)
							{
								object obj6 = methodInfo.Invoke(shapeDrivenAccessor, new object[1] { 1 });
								object obj7 = ((!(obj6?.ToString() == "Left")) ? obj : obj2);
								methodInfo2.Invoke(shapeDrivenAccessor, new object[2] { 1, obj7 });
								object obj8 = methodInfo.Invoke(shapeDrivenAccessor, new object[1] { 1 });
								flag4 = obj8?.ToString() != obj6?.ToString();
								YcaeVjCEqiq($"Acc.EndHook: {obj6}→{obj7}  verify={obj8}  ok={flag4}");
							}
						}
					}
				}
				catch (Exception ex)
				{
					YcaeVjCEqiq("Strategy1 error: " + ex.Message);
				}
				bool flag5 = false;
				bool flag6 = false;
				if ((flag && !flag3) || (flag2 && !flag4))
				{
					try
					{
						Type type2 = object_1.GetType();
						MethodInfo methodInfo3 = type2.GetMethod("GetHookOrientation") ?? type2.GetMethod("GetTerminationOrientation");
						MethodInfo methodInfo4 = type2.GetMethod("SetHookOrientation") ?? type2.GetMethod("SetTerminationOrientation");
						if (methodInfo3 != null && methodInfo4 != null)
						{
							Type parameterType2 = methodInfo4.GetParameters()[1].ParameterType;
							object obj9 = Enum.Parse(parameterType2, "Left");
							object obj10 = Enum.Parse(parameterType2, "Right");
							if (flag && !flag3)
							{
								object obj11 = methodInfo3.Invoke(object_1, new object[1] { 0 });
								object obj12 = ((!(obj11?.ToString() == "Left")) ? obj9 : obj10);
								methodInfo4.Invoke(object_1, new object[2] { 0, obj12 });
								object obj13 = methodInfo3.Invoke(object_1, new object[1] { 0 });
								flag5 = obj13?.ToString() != obj11?.ToString();
								YcaeVjCEqiq($"Rebar.StartHook: {obj11}→{obj12}  verify={obj13}  ok={flag5}");
							}
							if (flag2 && !flag4)
							{
								object obj14 = methodInfo3.Invoke(object_1, new object[1] { 1 });
								object obj15 = ((obj14?.ToString() == "Left") ? obj10 : obj9);
								methodInfo4.Invoke(object_1, new object[2] { 1, obj15 });
								object obj16 = methodInfo3.Invoke(object_1, new object[1] { 1 });
								flag6 = obj16?.ToString() != obj14?.ToString();
								YcaeVjCEqiq($"Rebar.EndHook: {obj14}→{obj15}  verify={obj16}  ok={flag6}");
							}
						}
					}
					catch (Exception ex2)
					{
						YcaeVjCEqiq("Strategy2 error: " + ex2.Message);
					}
				}
				if ((!flag || flag3 || flag5) && (!flag2 || flag4 || flag6))
				{
					return;
				}
				try
				{
					if (flag && !flag3 && !flag5 && Enum.TryParse<BuiltInParameter>("REBAR_ELEM_HOOK_START_ROT_ANGLE", out var result))
					{
						Parameter parameter = ((Element)object_1).get_Parameter(result);
						if (parameter != null && !parameter.IsReadOnly)
						{
							double num3 = parameter.AsDouble();
							parameter.Set(num3 + Math.PI);
							YcaeVjCEqiq($"RotStart: {num3:F4}→{num3 + Math.PI:F4}");
						}
					}
					if (flag2 && !flag4 && !flag6 && Enum.TryParse<BuiltInParameter>("REBAR_ELEM_HOOK_END_ROT_ANGLE", out var result2))
					{
						Parameter parameter2 = ((Element)object_1).get_Parameter(result2);
						if (parameter2 != null && !parameter2.IsReadOnly)
						{
							double num4 = parameter2.AsDouble();
							parameter2.Set(num4 + Math.PI);
							YcaeVjCEqiq($"RotEnd: {num4:F4}→{num4 + Math.PI:F4}");
						}
					}
					return;
				}
				catch (Exception ex3)
				{
					YcaeVjCEqiq("Strategy3 error: " + ex3.Message);
					return;
				}
			}
			YcaeVjCEqiq("No flip needed");
		}
		catch (Exception exception_)
		{
			YcaeVjCEqiq("CorrectVerticalStirrupHooks error", exception_);
		}
	}

	public static void O0ieVcqAf95(object object_1, Element element_0, XYZ xyz_0, XYZ xyz_1, bool bool_0, bool bool_1, bool bool_2)
	{
		YcaeVjCEqiq(string.Format("SetFreeFormHooks entry: rebar={0}, hookType={1}, isTop={2}, isStartHook={3}, isEndHook={4}", (object_1 != null) ? ((Element)object_1).Id.ToString() : "null", (element_0 == null) ? "null" : element_0.Name, bool_0, bool_1, bool_2));
		if (object_1 == null || element_0 == null)
		{
			return;
		}
		try
		{
			if (bool_1)
			{
				((Rebar)object_1).SetHookTypeId(0, element_0.Id);
			}
			if (bool_2)
			{
				((Rebar)object_1).SetHookTypeId(1, element_0.Id);
			}
			RebarFreeFormAccessor freeFormAccessor = ((Rebar)object_1).GetFreeFormAccessor();
			YcaeVjCEqiq(string.Format("SetFreeFormHooks: accessor={0}", (freeFormAccessor != null) ? "Not Null" : "Null"));
			if (freeFormAccessor != null)
			{
				Type typeFromHandle = typeof(RebarFreeFormAccessor);
				MethodInfo method = typeFromHandle.GetMethod("SetHookPlaneNormal", new Type[2]
				{
					typeof(int),
					typeof(XYZ)
				});
				MethodInfo methodInfo = typeFromHandle.GetMethods().FirstOrDefault((MethodInfo m) => m.Name == "SetHookOrientation");
				XYZ xYZ = xyz_0.CrossProduct(XYZ.BasisZ).Normalize();
				XYZ xYZ2 = xyz_1.CrossProduct(XYZ.BasisZ).Normalize();
				if (bool_1 && method != null)
				{
					method.Invoke(freeFormAccessor, new object[2] { 0, xYZ });
				}
				if (bool_2 && method != null)
				{
					method.Invoke(freeFormAccessor, new object[2] { 1, xYZ2 });
				}
				if (methodInfo != null)
				{
					Type parameterType = methodInfo.GetParameters()[1].ParameterType;
					object obj = Enum.Parse(parameterType, "Left");
					object obj2 = Enum.Parse(parameterType, "Right");
					object obj3 = (bool_0 ? obj : obj2);
					object obj4 = (bool_0 ? obj : obj2);
					if (bool_1)
					{
						methodInfo.Invoke(freeFormAccessor, new object[2] { 0, obj3 });
					}
					if (bool_2)
					{
						methodInfo.Invoke(freeFormAccessor, new object[2] { 1, obj4 });
					}
				}
			}
			if (bool_1 && Enum.TryParse<BuiltInParameter>("REBAR_ELEM_HOOK_START_ROT_ANGLE", out var result))
			{
				Parameter parameter = ((Element)object_1).get_Parameter(result);
				if (parameter != null)
				{
					YcaeVjCEqiq($"HookStartParam Found, IsReadOnly={parameter.IsReadOnly}, CurValue={parameter.AsDouble():F4}");
					if (!parameter.IsReadOnly)
					{
						bool flag = parameter.Set((!bool_0) ? (Math.PI / 2.0) : 4.71238898038469);
						YcaeVjCEqiq($"HookStartParam Set to {(bool_0 ? 4.71238898038469 : (Math.PI / 2.0)):F4}, Result={flag}");
					}
				}
				else
				{
					YcaeVjCEqiq("HookStartParam NOT found via bipStart");
				}
			}
			if (!bool_2 || !Enum.TryParse<BuiltInParameter>("REBAR_ELEM_HOOK_END_ROT_ANGLE", out var result2))
			{
				return;
			}
			Parameter parameter2 = ((Element)object_1).get_Parameter(result2);
			if (parameter2 == null)
			{
				YcaeVjCEqiq("HookEndParam NOT found via bipEnd");
				return;
			}
			YcaeVjCEqiq($"HookEndParam Found, IsReadOnly={parameter2.IsReadOnly}, CurValue={parameter2.AsDouble():F4}");
			if (!parameter2.IsReadOnly)
			{
				bool flag2 = parameter2.Set((!bool_0) ? (Math.PI / 2.0) : 4.71238898038469);
				YcaeVjCEqiq($"HookEndParam Set to {(bool_0 ? 4.71238898038469 : (Math.PI / 2.0)):F4}, Result={flag2}");
			}
		}
		catch (Exception exception_)
		{
			YcaeVjCEqiq("SetFreeFormHooks error", exception_);
		}
	}

	public static void VNueVTkZ7e9(object object_1, string string_0)
	{
		if (object_1 == null || string.IsNullOrEmpty(string_0))
		{
			return;
		}
		try
		{
			RebarShape rebarShape = new FilteredElementCollector(((Element)object_1).Document).OfClass(typeof(RebarShape)).Cast<RebarShape>().FirstOrDefault((RebarShape x) => x.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase) || x.Name.Contains(string_0));
			if (rebarShape != null)
			{
				((Rebar)object_1).GetShapeDrivenAccessor()?.SetRebarShapeId(rebarShape.Id);
			}
		}
		catch (Exception ex)
		{
			YcaeVjCEqiq("SetRebarShapeByName error: " + ex.Message);
		}
	}

	private static string kYseV36VldP(Element element_0)
	{
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			return (parameter == null) ? string.Empty : parameter.AsString();
		}
		catch
		{
			return string.Empty;
		}
	}

	public static void EUneVZb3gip(object object_1, Element element_0, IList<Rebar> ilist_0)
	{
		if (object_1 == null || element_0 == null)
		{
			return;
		}
		try
		{
			RebarConstraintsManager rebarConstraintsManager = ((Rebar)object_1).GetRebarConstraintsManager();
			if (rebarConstraintsManager == null)
			{
				return;
			}
			IList<RebarConstrainedHandle> allConstrainedHandles = rebarConstraintsManager.GetAllConstrainedHandles();
			if (allConstrainedHandles == null || allConstrainedHandles.Count == 0)
			{
				return;
			}
			bool flag = kYseV36VldP((Element)object_1) == "ThepChu";
			List<Rebar> list = new List<Rebar>();
			foreach (RebarConstrainedHandle item in allConstrainedHandles)
			{
				bool flag2 = false;
				if (flag && list.Count > 0)
				{
					foreach (Rebar item2 in list)
					{
						IList<RebarConstraint> constraintCandidatesForHandle = rebarConstraintsManager.GetConstraintCandidatesForHandle(item, item2.Id);
						if (constraintCandidatesForHandle != null && constraintCandidatesForHandle.Count > 0)
						{
							RebarConstraint rebarConstraint = constraintCandidatesForHandle.FirstOrDefault();
							if (rebarConstraint != null)
							{
								rebarConstraintsManager.SetPreferredConstraint(rebarConstraint);
								flag2 = true;
								break;
							}
						}
					}
				}
				if (flag2)
				{
					continue;
				}
				RebarConstraint currentConstraintOnHandle = rebarConstraintsManager.GetCurrentConstraintOnHandle(item);
				if (currentConstraintOnHandle == null)
				{
					continue;
				}
				Element targetElement = currentConstraintOnHandle.GetTargetElement();
				if (targetElement == null || targetElement.Id.bqynAg4Pog4() != element_0.Id.bqynAg4Pog4())
				{
					IList<RebarConstraint> constraintCandidatesForHandle2 = rebarConstraintsManager.GetConstraintCandidatesForHandle(item, element_0.Id);
					if (constraintCandidatesForHandle2 == null || constraintCandidatesForHandle2.Count == 0)
					{
						continue;
					}
					RebarConstraint rebarConstraint2 = null;
					double num = double.MaxValue;
					foreach (RebarConstraint item3 in constraintCandidatesForHandle2)
					{
						Element targetElement2 = item3.GetTargetElement();
						if (targetElement2 != null && targetElement2.Id.bqynAg4Pog4() == element_0.Id.bqynAg4Pog4())
						{
							double num2 = double.MaxValue;
							try
							{
								num2 = (item3.IsToCover() ? Math.Abs(item3.GetDistanceToTargetCover()) : Math.Abs(item3.GetDistanceToTargetHostFace()));
							}
							catch
							{
							}
							if (num2 < num)
							{
								num = num2;
								rebarConstraint2 = item3;
							}
						}
					}
					if (!(num <= 5.0 / 762.0))
					{
						rebarConstraint2 = null;
					}
					RebarConstraint rebarConstraint3 = constraintCandidatesForHandle2.FirstOrDefault((RebarConstraint c) =>
					{
						Element targetElement3 = c.GetTargetElement();
						return (targetElement3 != null && targetElement3.Id.bqynAg4Pog4() == element_0.Id.bqynAg4Pog4()) ? true : false;
					});
					rebarConstraint3 = ((rebarConstraint2 != null) ? rebarConstraint2 : null);
					if (rebarConstraint3 != null)
					{
						rebarConstraintsManager.SetPreferredConstraint(rebarConstraint3);
					}
				}
				else
				{
					rebarConstraintsManager.SetPreferredConstraint(currentConstraintOnHandle);
				}
			}
		}
		catch (Exception exception_)
		{
			YcaeVjCEqiq("ForceConstraintsToHost error", exception_);
		}
	}

	public static Group TYVeVPIBMKa(Document document_0, IEnumerable<Rebar> ienumerable_0, string string_0, string string_1, string string_2, string string_3 = "{Prefix}_{Level}_{Mark}")
	{
		if (document_0 == null || ienumerable_0 == null)
		{
			return null;
		}
		List<ElementId> list = (from r in ienumerable_0
			where r?.IsValidObject ?? false
			select r.Id).ToList();
		if (list.Count != 0)
		{
			try
			{
				Group obj = document_0.Create.NewGroup(list);
				if (obj == null)
				{
					return null;
				}
				string newValue = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0.Trim() : "Rebar");
				string newValue2 = ((!string.IsNullOrWhiteSpace(string_1)) ? string_1.Trim() : "Level");
				string text = ((!string.IsNullOrWhiteSpace(string_2)) ? string_2.Trim() : "Beam");
				string text2 = ((!string.IsNullOrWhiteSpace(string_3)) ? string_3.Trim() : "{Prefix}_{Level}_{Mark}");
				string KwgRABBOvDh = text2.Replace("{Prefix}", newValue).Replace("{Level}", newValue2).Replace("{Mark}", text);
				char[] array = new char[13]
				{
					'\\', ':', '{', '}', '[', ']', '|', ';', '<', '>',
					'?', '`', '~'
				};
				foreach (char oldChar in array)
				{
					KwgRABBOvDh = KwgRABBOvDh.Replace(oldChar, '_');
				}
				KwgRABBOvDh = KwgRABBOvDh.Trim();
				if (string.IsNullOrWhiteSpace(KwgRABBOvDh))
				{
					KwgRABBOvDh = "Rebar_" + text;
				}
				try
				{
					GroupType groupType = new FilteredElementCollector(document_0).OfClass(typeof(GroupType)).Cast<GroupType>().ToList()
						.FirstOrDefault((GroupType gt) => gt.Name.Equals(KwgRABBOvDh, StringComparison.OrdinalIgnoreCase));
					if (groupType != null && groupType.Groups.IsEmpty)
					{
						document_0.Delete(groupType.Id);
					}
				}
				catch
				{
				}
				string name = KwgRABBOvDh;
				int num2 = 1;
				while (true)
				{
					try
					{
						obj.GroupType.Name = name;
					}
					catch (Autodesk.Revit.Exceptions.ArgumentException)
					{
						num2++;
						name = $"{KwgRABBOvDh} ({num2})";
						continue;
					}
					catch (Exception ex2)
					{
						YcaeVjCEqiq("Doi ten GroupType loi: " + ex2.Message);
					}
					break;
				}
				return obj;
			}
			catch (Exception ex3)
			{
				YcaeVjCEqiq("CreateRebarGroup loi: " + ex3.Message);
				return null;
			}
		}
		return null;
	}

	internal static bool BRZCFJQeDWl1JZIE96fN()
	{
		return FbmpDbQeJlRX7HdeIWga == null;
	}
}

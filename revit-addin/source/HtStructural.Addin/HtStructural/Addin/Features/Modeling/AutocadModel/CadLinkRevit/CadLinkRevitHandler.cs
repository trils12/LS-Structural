using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;

public class CadLinkRevitHandler : IExternalEventHandler
{
	private readonly object EfQcX5tImAB;

	private readonly CadLinkRevitViewModel ui9cXuL6ygA;

	[CompilerGenerated]
	private CadLinkRevitAction DjOcX1G2koY;

	[CompilerGenerated]
	private CadLinkLevelItem oA4cX72QwDq;

	internal static object NYPYe3rn0dqlJbB69WM7;

	public CadLinkRevitAction Action
	{
		[CompilerGenerated]
		get
		{
			return DjOcX1G2koY;
		}
		[CompilerGenerated]
		set
		{
			DjOcX1G2koY = value;
		}
	}

	public CadLinkLevelItem TargetItem
	{
		[CompilerGenerated]
		get
		{
			return oA4cX72QwDq;
		}
		[CompilerGenerated]
		set
		{
			oA4cX72QwDq = value;
		}
	}

	public CadLinkRevitHandler(CadLinkRevitWindow cadLinkRevitWindow_0, CadLinkRevitViewModel cadLinkRevitViewModel_1)
	{
		EfQcX5tImAB = cadLinkRevitWindow_0;
		ui9cXuL6ygA = cadLinkRevitViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			Document YOqGtOYi8hA = activeUIDocument.Document;
			if (Action != CadLinkRevitAction.PickRevitPoint)
			{
				if (Action != CadLinkRevitAction.ApplyLink)
				{
					if (Action != CadLinkRevitAction.ReloadLinks)
					{
						if (Action != CadLinkRevitAction.ChangeLinkPath)
						{
							if (Action != CadLinkRevitAction.Unlink)
							{
								if (Action != CadLinkRevitAction.OpenTargetView)
								{
									if (Action == CadLinkRevitAction.RefreshDocumentData)
									{
										((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
										{
											ui9cXuL6ygA.cF5cXkOMP6R(YOqGtOYi8hA);
											ui9cXuL6ygA.RqJcXAHsZ2J();
											((CadLinkRevitWindow)EfQcX5tImAB).xeGc0QGfhiS("Da lam moi danh sach va dong bo trang thai!");
										}));
									}
								}
								else
								{
									if (TargetItem == null || !(TargetItem.TargetPlanViewId != null) || !(TargetItem.TargetPlanViewId != ElementId.InvalidElementId))
									{
										return;
									}
									View XrQGtkIdr1G = YOqGtOYi8hA.GetElement(TargetItem.TargetPlanViewId) as View;
									if (XrQGtkIdr1G != null)
									{
										activeUIDocument.ActiveView = XrQGtkIdr1G;
										((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
										{
											((CadLinkRevitWindow)EfQcX5tImAB).xeGc0QGfhiS("Da mo View [" + XrQGtkIdr1G.Name + "] tren Revit!");
										}));
									}
								}
								return;
							}
							List<CadLinkLevelItem> list = ui9cXuL6ygA.Levels.Where((CadLinkLevelItem l) => l.IsSelected && (l.IsLinked || (l.ImportInstanceId != null && l.ImportInstanceId != ElementId.InvalidElementId))).ToList();
							if (list.Count == 0)
							{
								return;
							}
							RevitCadLinkManager revitCadLinkManager = new RevitCadLinkManager();
							int yQBGzjonIK4 = 0;
							using (Transaction transaction = new Transaction(YOqGtOYi8hA, "HT Unlink CAD"))
							{
								transaction.Start();
								foreach (CadLinkLevelItem MJiGt4XQ6cf in list)
								{
									try
									{
										if (revitCadLinkManager.o96cXEUFDHw(YOqGtOYi8hA, MJiGt4XQ6cf.CadLinkTypeId, MJiGt4XQ6cf.ImportInstanceId))
										{
											yQBGzjonIK4++;
											((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
											{
												MJiGt4XQ6cf.CadLinkTypeId = null;
												MJiGt4XQ6cf.ImportInstanceId = null;
												MJiGt4XQ6cf.Status = (File.Exists(MJiGt4XQ6cf.CadFilePath) ? CadLinkStatus.ReadyToLink : CadLinkStatus.NotScanned);
											}));
										}
									}
									catch
									{
									}
								}
								transaction.Commit();
							}
							((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
							{
								((CadLinkRevitWindow)EfQcX5tImAB).xeGc0QGfhiS($"Da go link thanh cong {yQBGzjonIK4} ban ve CAD!");
								ui9cXuL6ygA.cVicXdtM7nM();
							}));
						}
						else
						{
							if (TargetItem == null || !TargetItem.IsLinked || !File.Exists(TargetItem.CadFilePath))
							{
								return;
							}
							RevitCadLinkManager revitCadLinkManager2 = new RevitCadLinkManager();
							using Transaction transaction2 = new Transaction(YOqGtOYi8hA, "HT Change CAD Link: " + TargetItem.LevelName);
							transaction2.Start();
							try
							{
								if (!revitCadLinkManager2.TKqcXK19WgN(YOqGtOYi8hA, TargetItem.CadLinkTypeId, TargetItem.CadFilePath))
								{
									transaction2.RollBack();
									return;
								}
								transaction2.Commit();
								((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
								{
									TargetItem.Status = CadLinkStatus.Linked;
									TargetItem.LastFileWriteTimeUtc = File.GetLastWriteTimeUtc(TargetItem.CadFilePath);
									((CadLinkRevitWindow)EfQcX5tImAB).xeGc0QGfhiS("Da doi file CAD cho " + TargetItem.LevelName + " thanh cong!");
								}));
								return;
							}
							catch (Exception ex)
							{
								Exception ex2 = ex;
								Exception ex3 = ex2;
								transaction2.RollBack();
								((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke<TaskDialogResult>((Func<TaskDialogResult>)(() => TaskDialog.Show("Error", "Khong the doi file CAD: " + ex3.Message)));
								return;
							}
						}
						return;
					}
					int fDZGzemMrgn = 0;
					RevitCadLinkManager revitCadLinkManager3 = new RevitCadLinkManager();
					List<CadLinkLevelItem> list2 = ui9cXuL6ygA.Levels.Where((CadLinkLevelItem l) => l.IsSelected && l.IsLinked).ToList();
					if (list2.Count == 0)
					{
						((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke<TaskDialogResult>((Func<TaskDialogResult>)(() => TaskDialog.Show("HT Structural", "Vui long chon it nhat 1 tang da Link de Reload.")));
						return;
					}
					using (Transaction transaction3 = new Transaction(YOqGtOYi8hA, "HT Reload CAD Links"))
					{
						transaction3.Start();
						foreach (CadLinkLevelItem JopGz9u0iU9 in list2)
						{
							try
							{
								if (!revitCadLinkManager3.qBYcXa4U2Ex(YOqGtOYi8hA, JopGz9u0iU9.CadLinkTypeId))
								{
									continue;
								}
								fDZGzemMrgn++;
								((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
								{
									JopGz9u0iU9.Status = CadLinkStatus.Linked;
									if (File.Exists(JopGz9u0iU9.CadFilePath))
									{
										JopGz9u0iU9.LastFileWriteTimeUtc = File.GetLastWriteTimeUtc(JopGz9u0iU9.CadFilePath);
									}
								}));
							}
							catch
							{
							}
						}
						transaction3.Commit();
					}
					((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
					{
						((CadLinkRevitWindow)EfQcX5tImAB).xeGc0QGfhiS($"Da Reload thanh cong {fDZGzemMrgn} ban ve CAD!");
					}));
					return;
				}
				int n81Gtp0PN3u = 0;
				RevitCadLinkManager revitCadLinkManager4 = new RevitCadLinkManager();
				List<CadLinkLevelItem> list3 = ui9cXuL6ygA.Levels.Where((CadLinkLevelItem l) => l.IsSelected && File.Exists(l.CadFilePath)).ToList();
				if (list3.Count != 0)
				{
					using (TransactionGroup transactionGroup = new TransactionGroup(YOqGtOYi8hA, "HT Batch CAD Link"))
					{
						transactionGroup.Start();
						foreach (CadLinkLevelItem a54GtzuktLL in list3)
						{
							using Transaction transaction4 = new Transaction(YOqGtOYi8hA, "Smart CAD Link: " + a54GtzuktLL.LevelName);
							transaction4.Start();
							try
							{
								View view = null;
								if (a54GtzuktLL.TargetPlanViewId != null && a54GtzuktLL.TargetPlanViewId != ElementId.InvalidElementId)
								{
									view = YOqGtOYi8hA.GetElement(a54GtzuktLL.TargetPlanViewId) as View;
								}
								if (view == null)
								{
									view = YOqGtOYi8hA.ActiveView;
								}
								ElementId Bh0GzsG4kg6 = revitCadLinkManager4.z1OcXgat8CF(YOqGtOYi8hA, view, a54GtzuktLL.CadFilePath, a54GtzuktLL.CadBasePoint, bool_0: false, ui9cXuL6ygA.RevitBasePoint, ui9cXuL6ygA.IsHalftoneEnabled);
								transaction4.Commit();
								int num = n81Gtp0PN3u;
								n81Gtp0PN3u = num + 1;
								((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
								{
									Element element = YOqGtOYi8hA.GetElement(Bh0GzsG4kg6);
									if (element != null)
									{
										a54GtzuktLL.ImportInstanceId = Bh0GzsG4kg6;
										a54GtzuktLL.CadLinkTypeId = element.GetTypeId();
									}
									a54GtzuktLL.Status = CadLinkStatus.Linked;
									a54GtzuktLL.LastFileWriteTimeUtc = File.GetLastWriteTimeUtc(a54GtzuktLL.CadFilePath);
								}));
							}
							catch (Exception ex4)
							{
								Exception ex2 = ex4;
								Exception zcbGzLNDJkA = ex2;
								transaction4.RollBack();
								((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
								{
									TaskDialog.Show("Error", "Khong the Link ban ve cho " + a54GtzuktLL.LevelName + ":\n" + zcbGzLNDJkA.Message);
								}));
							}
						}
						if (n81Gtp0PN3u <= 0)
						{
							transactionGroup.RollBack();
						}
						else
						{
							transactionGroup.Assimilate();
							ui9cXuL6ygA.NCZcXYqSl0k();
						}
					}
					((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
					{
						if (n81Gtp0PN3u > 0)
						{
							((CadLinkRevitWindow)EfQcX5tImAB).xeGc0QGfhiS($"Da chèn thành công {n81Gtp0PN3u} bản vẽ CAD vào các Mặt bằng tầng!");
						}
					}));
				}
				else
				{
					((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke<TaskDialogResult>((Func<TaskDialogResult>)(() => TaskDialog.Show("HT Structural", "Khong co ban ve CAD nao hop le duoc chon de Link.")));
				}
				return;
			}
			((Window)EfQcX5tImAB).Hide();
			SelectionPromptBanner.Show("SMART CAD LINK", "Chon moc toa do (Base Point) tren mat bang Revit", "Nhan ESC de huy");
			try
			{
				XYZ chTGtaWN5da = activeUIDocument.Selection.PickPoint("Chon moc toa do (Base Point) trong Revit:");
				((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
				{
					ui9cXuL6ygA.RevitBasePoint = new double[3] { chTGtaWN5da.X, chTGtaWN5da.Y, chTGtaWN5da.Z };
					double num2 = 304.8;
					ui9cXuL6ygA.RevitPointText = $"X: {chTGtaWN5da.X * num2:F1}, Y: {chTGtaWN5da.Y * num2:F1} (mm)";
					ui9cXuL6ygA.IsRevitReady = true;
					ui9cXuL6ygA.NCZcXYqSl0k();
					ui9cXuL6ygA.cVicXdtM7nM();
				}));
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
				((Window)EfQcX5tImAB).Show();
			}
		}
		catch (Exception ex6)
		{
			Exception ex2 = ex6;
			Exception ex7 = ex2;
			((DispatcherObject)EfQcX5tImAB).Dispatcher.Invoke((Action)(() =>
			{
				TaskDialog.Show("Error", "Co loi xay ra: " + ex7.Message);
				((Window)EfQcX5tImAB).Show();
			}));
		}
	}

	public string GetName()
	{
		return "CadLinkRevitHandler";
	}

	[CompilerGenerated]
	private void hxPcX82Q3xQ()
	{
		TargetItem.Status = CadLinkStatus.Linked;
		TargetItem.LastFileWriteTimeUtc = File.GetLastWriteTimeUtc(TargetItem.CadFilePath);
		((CadLinkRevitWindow)EfQcX5tImAB).xeGc0QGfhiS("Da doi file CAD cho " + TargetItem.LevelName + " thanh cong!");
	}

	internal static bool N39iiWrn2m2rosKs6ADm()
	{
		return NYPYe3rn0dqlJbB69WM7 == null;
	}
}

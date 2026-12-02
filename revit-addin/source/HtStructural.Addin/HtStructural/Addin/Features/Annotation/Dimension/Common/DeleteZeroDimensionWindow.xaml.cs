using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Common;

using Selection = Autodesk.Revit.UI.Selection.Selection;

using Dimension = Autodesk.Revit.DB.Dimension;

public partial class DeleteZeroDimensionWindow : BaseWindow, IComponentConnector
{
	public class pIJ7n7TB8rH5cys7YH8P
	{
		[CompilerGenerated]
		private string YMfTB523rs1 = string.Empty;

		[CompilerGenerated]
		private ElementId XkbTBu8GHxR;

		[CompilerGenerated]
		private int z7FTB1sodMj;

		[CompilerGenerated]
		private int gKwTB7XuiBG;

		[CompilerGenerated]
		private string h7ATBOpTB5O = string.Empty;

		[CompilerGenerated]
		private string OKfTBq0DbMC = string.Empty;

		[CompilerGenerated]
		private string JXsTBgWXscm = string.Empty;

		[CompilerGenerated]
		private Dimension OkWTBaMwdfL;

		private static object uZaqZlrcZhYGeFZZoYQ8;

		public string ElementId
		{
			[CompilerGenerated]
			get
			{
				return YMfTB523rs1;
			}
			[CompilerGenerated]
			set
			{
				YMfTB523rs1 = value;
			}
		}

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return XkbTBu8GHxR;
			}
			[CompilerGenerated]
			set
			{
				XkbTBu8GHxR = value;
			}
		}

		public int ReferenceCount
		{
			[CompilerGenerated]
			get
			{
				return z7FTB1sodMj;
			}
			[CompilerGenerated]
			set
			{
				z7FTB1sodMj = value;
			}
		}

		public int SegmentCount
		{
			[CompilerGenerated]
			get
			{
				return gKwTB7XuiBG;
			}
			[CompilerGenerated]
			set
			{
				gKwTB7XuiBG = value;
			}
		}

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return h7ATBOpTB5O;
			}
			[CompilerGenerated]
			set
			{
				h7ATBOpTB5O = value;
			}
		}

		public string SegmentDetails
		{
			[CompilerGenerated]
			get
			{
				return OKfTBq0DbMC;
			}
			[CompilerGenerated]
			set
			{
				OKfTBq0DbMC = value;
			}
		}

		public string Location
		{
			[CompilerGenerated]
			get
			{
				return JXsTBgWXscm;
			}
			[CompilerGenerated]
			set
			{
				JXsTBgWXscm = value;
			}
		}

		public Dimension Dimension
		{
			[CompilerGenerated]
			get
			{
				return OkWTBaMwdfL;
			}
			[CompilerGenerated]
			set
			{
				OkWTBaMwdfL = value;
			}
		}

		internal static bool My8ktTrcPfV1KQE80AQQ()
		{
			return uZaqZlrcZhYGeFZZoYQ8 == null;
		}
	}

	private class brXOGwTBKKcssRcy4OF7 : ISelectionFilter
	{
		private static object EaIaJdrcJ7KhQuL5Wsmg;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is Dimension))
			{
				return false;
			}
			return !(element_0 is SpotDimension);
		}

		public bool AllowReference(Autodesk.Revit.DB.Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool IUNd9prcDe98voDfnHjR()
		{
			return EaIaJdrcJ7KhQuL5Wsmg == null;
		}
	}

	private readonly UIApplication I8tZpqqAc7;

	private readonly UIDocument rejZt1bLAa;

	private readonly Document uMTZzwMI4p;

	private readonly object z2xPVOo4Qd;

	private readonly DeleteZeroDimensionHandler LKIPnYrNp3;

	private readonly ExternalEvent oUYPsF8JIJ;

	private ObservableCollection<pIJ7n7TB8rH5cys7YH8P> iKrPHvP1WG = new ObservableCollection<pIJ7n7TB8rH5cys7YH8P>();

	private List<ElementId> TE0PUB77cl = new List<ElementId>();

	private bool W2XPLiYFg6;

	private static object robouIh87hj7RdFAqS6B;

	public DeleteZeroDimensionWindow(UIApplication uiapplication_1, DeleteZeroDimensionHandler deleteZeroDimensionHandler_1, ExternalEvent externalEvent_1)
	{
		InitializeComponent();
		if (uiapplication_1 != null)
		{
			if (deleteZeroDimensionHandler_1 != null)
			{
				if (externalEvent_1 != null)
				{
					I8tZpqqAc7 = uiapplication_1;
					rejZt1bLAa = uiapplication_1.ActiveUIDocument ?? throw new System.InvalidOperationException(Strings.Common_Msg_NoDocOpen);
					uMTZzwMI4p = rejZt1bLAa.Document ?? throw new System.InvalidOperationException("Không có Document.");
					z2xPVOo4Qd = uMTZzwMI4p.ActiveView ?? throw new System.InvalidOperationException("Không có view đang mở.");
					LKIPnYrNp3 = deleteZeroDimensionHandler_1;
					oUYPsF8JIJ = externalEvent_1;
					((ItemsControl)DimensionDataGrid).ItemsSource = iKrPHvP1WG;
					((System.Windows.Controls.Control)DimensionDataGrid).MouseDoubleClick += sBUZ48wQZG;
					Closed += (object? sender, EventArgs e) =>
					{
						oUYPsF8JIJ?.Dispose();
					};
					return;
				}
				throw new System.ArgumentNullException("externalEvent");
			}
			throw new System.ArgumentNullException("handler");
		}
		throw new System.ArgumentNullException("uiApp");
	}

	private void kC5ZO0lWwd(object sender, RoutedEventArgs e)
	{
		try
		{
			iKrPHvP1WG.Clear();
			TE0PUB77cl.Clear();
			if (((System.Windows.Controls.Primitives.ToggleButton)RadioPickSelection).IsChecked != true)
			{
				if (((System.Windows.Controls.Primitives.ToggleButton)RadioFindAll).IsChecked == true)
				{
					bRcZgOUPPV();
				}
			}
			else
			{
				Hide();
				nKTZqN91je();
			}
			((UIElement)ProcessButton).IsEnabled = iKrPHvP1WG.Count > 0;
			((UIElement)ExportReportButton).IsEnabled = iKrPHvP1WG.Count > 0;
			StatusText.Text = $"Tìm thấy {iKrPHvP1WG.Count} dimension có giá trị 0.";
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			Show();
		}
		catch (Exception ex2)
		{
			Show();
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message));
		}
	}

	private void nKTZqN91je()
	{
		try
		{
			Selection selection = rejZt1bLAa.Selection;
			brXOGwTBKKcssRcy4OF7 selectionFilter = new brXOGwTBKKcssRcy4OF7();
			foreach (Autodesk.Revit.DB.Reference item in selection.PickObjects(ObjectType.Element, selectionFilter, "Chọn các dimension cần loại bỏ giá trị 0"))
			{
				if (uMTZzwMI4p.GetElement(item) is Dimension dimension && !(dimension is SpotDimension))
				{
					TE0PUB77cl.Add(dimension.Id);
					XmKZaKkbiv(dimension);
				}
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		finally
		{
			Show();
		}
	}

	private void bRcZgOUPPV()
	{
		foreach (Dimension item in (from Dimension d in new FilteredElementCollector(uMTZzwMI4p, ((Element)z2xPVOo4Qd).Id).OfClass(typeof(Dimension))
			where !(d is SpotDimension)
			select d).ToList())
		{
			if (UKWZEkF1Tp(item))
			{
				TE0PUB77cl.Add(item.Id);
				XmKZaKkbiv(item);
			}
		}
	}

	private void XmKZaKkbiv(Dimension dimension_0)
	{
		try
		{
			int referenceCount = dimension_0.References?.Size ?? 0;
			int size = dimension_0.Segments.Size;
			pIJ7n7TB8rH5cys7YH8P pIJ7n7TB8rH5cys7YH8P2 = new pIJ7n7TB8rH5cys7YH8P
			{
				Id = dimension_0.Id,
				ElementId = dimension_0.Id.bqynAg4Pog4().ToString(),
				ReferenceCount = referenceCount,
				SegmentCount = size,
				Location = gk0ZKAL9pf(dimension_0),
				Dimension = dimension_0
			};
			List<string> list = new List<string>();
			if (size <= 0)
			{
				if (dimension_0.Value.HasValue && dimension_0.Value.HasValue)
				{
					double value = dimension_0.Value.Value;
					pIJ7n7TB8rH5cys7YH8P2.Value = value.ToString("F3");
					if (!(Math.Abs(value) >= 0.01))
					{
						pIJ7n7TB8rH5cys7YH8P2.Value += " (0)";
					}
				}
				else
				{
					pIJ7n7TB8rH5cys7YH8P2.Value = dimension_0.ValueString ?? "0";
				}
				pIJ7n7TB8rH5cys7YH8P2.SegmentDetails = "Không có segment (dimension đơn)";
			}
			else
			{
				List<string> list2 = new List<string>();
				for (int i = 0; i < size; i++)
				{
					DimensionSegment dimensionSegment = dimension_0.Segments.get_Item(i);
					if (dimensionSegment == null)
					{
						continue;
					}
					bool flag = false;
					string text = "N/A";
					if (dimensionSegment.Value.HasValue && dimensionSegment.Value.HasValue)
					{
						double value2 = dimensionSegment.Value.Value;
						text = value2.ToString("F3");
						if (!(Math.Abs(value2) >= 0.01))
						{
							flag = true;
							list2.Add($"Seg{i}");
						}
					}
					else
					{
						try
						{
							text = dimensionSegment.ValueString ?? "N/A";
							switch (text.Trim())
							{
							case "0":
							case "0.0":
							case "0,0":
							case "0.00":
							case "0,00":
							case "0'":
								flag = true;
								list2.Add($"Seg{i}");
								break;
							}
						}
						catch
						{
						}
					}
					list.Add($"Seg{i}: {text}{(flag ? " (0)" : "")}");
				}
				pIJ7n7TB8rH5cys7YH8P2.Value = ((list2.Count <= 0) ? "0" : $"Có {list2.Count} segment 0: {string.Join(", ", list2)}");
				pIJ7n7TB8rH5cys7YH8P2.SegmentDetails = string.Join(" | ", list);
			}
			iKrPHvP1WG.Add(pIJ7n7TB8rH5cys7YH8P2);
		}
		catch (Exception)
		{
		}
	}

	private string gk0ZKAL9pf(Dimension dimension_0)
	{
		try
		{
			Curve curve = dimension_0.Curve;
			if (curve != null)
			{
				XYZ endPoint = curve.GetEndPoint(0);
				return $"X:{endPoint.X:F2}, Y:{endPoint.Y:F2}, Z:{endPoint.Z:F2}";
			}
		}
		catch
		{
		}
		return "N/A";
	}

	private bool UKWZEkF1Tp(Dimension dimension_0)
	{
		if (dimension_0 != null)
		{
			if (dimension_0 is SpotDimension)
			{
				return false;
			}
			try
			{
				if (dimension_0.Segments.Size <= 0)
				{
					if (dimension_0.Value.HasValue && dimension_0.Value.HasValue)
					{
						if (!(Math.Abs(dimension_0.Value.Value) >= 0.01))
						{
							return true;
						}
					}
					else
					{
						try
						{
							string valueString = dimension_0.ValueString;
							if (valueString != null)
							{
								switch (valueString.Trim())
								{
								case "0":
								case "0.0":
								case "0,0":
								case "0.00":
								case "0,00":
								case "0'":
									return true;
								}
							}
						}
						catch
						{
						}
					}
				}
				else
				{
					foreach (DimensionSegment segment in dimension_0.Segments)
					{
						if (segment.Value.HasValue && segment.Value.HasValue)
						{
							if (!(Math.Abs(segment.Value.Value) >= 0.01))
							{
								return true;
							}
							continue;
						}
						try
						{
							string valueString2 = segment.ValueString;
							if (valueString2 != null)
							{
								switch (valueString2.Trim())
								{
								case "0":
								case "0.0":
								case "0,0":
								case "0.00":
								case "0,00":
								case "0'":
									return true;
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
			return false;
		}
		return false;
	}

	private void sBUZ48wQZG(object sender, MouseButtonEventArgs e)
	{
		if (!(((Selector)DimensionDataGrid).SelectedItem is pIJ7n7TB8rH5cys7YH8P pIJ7n7TB8rH5cys7YH8P2))
		{
			return;
		}
		try
		{
			Element element = uMTZzwMI4p.GetElement(pIJ7n7TB8rH5cys7YH8P2.Id);
			if (element != null)
			{
				rejZt1bLAa.ShowElements(element);
				rejZt1bLAa.Selection.SetElementIds(new List<ElementId> { pIJ7n7TB8rH5cys7YH8P2.Id });
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void e2lZosiEnI(object sender, RoutedEventArgs e)
	{
		if (TE0PUB77cl.Count != 0)
		{
			if (TaskDialog.Show(Strings.Common_Dialog_Confirm, $"Bạn có muốn loại bỏ các segment có giá trị 0 từ {TE0PUB77cl.Count} dimension không?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No, TaskDialogResult.Yes) != TaskDialogResult.Yes)
			{
				return;
			}
			List<ElementId> UW5TBorSSjZ = new List<ElementId>(TE0PUB77cl);
			ElementId GK1TB4erB3E = ((Element)z2xPVOo4Qd).Id;
			LKIPnYrNp3.aTVNqlnHqT((UIApplication uiApp) =>
			{
				try
				{
					Document document = uiApp.ActiveUIDocument?.Document;
					if (document != null && document.GetElement(GK1TB4erB3E) is View view_)
					{
						int SRHTBFoj8lL = 0;
						int FwJTBYfjrAZ = 0;
						using (Transaction transaction = new Transaction(document, "Remove Zero Dimension Segments"))
						{
							transaction.Start();
							foreach (ElementId item in UW5TBorSSjZ)
							{
								try
								{
									if (!(document.GetElement(item) is Dimension dimension) || dimension is SpotDimension)
									{
										FwJTBYfjrAZ++;
									}
									else if (VUbZkSDlrq(document, view_, dimension))
									{
										SRHTBFoj8lL++;
									}
									else
									{
										FwJTBYfjrAZ++;
									}
								}
								catch
								{
									FwJTBYfjrAZ++;
								}
							}
							transaction.Commit();
						}
						((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
						{
							string text = $"Đã xử lý {UW5TBorSSjZ.Count} dimension:\n";
							if (SRHTBFoj8lL > 0)
							{
								text += $"- Đã loại bỏ segment 0: {SRHTBFoj8lL}\n";
							}
							if (FwJTBYfjrAZ > 0)
							{
								text += $"- Bỏ qua (không thể sửa): {FwJTBYfjrAZ}";
							}
							TaskDialog.Show(Strings.Common_Dialog_Completed, text);
							iKrPHvP1WG.Clear();
							TE0PUB77cl.Clear();
							((UIElement)ProcessButton).IsEnabled = false;
							((UIElement)ExportReportButton).IsEnabled = false;
							StatusText.Text = Strings.Common_Msg_Completed2;
						}));
					}
				}
				catch (Exception ex)
				{
					Exception ex2 = ex;
					Exception ex3 = ex2;
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message));
					}));
				}
			});
			oUYPsF8JIJ.Raise();
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoDimToProcess);
		}
	}

	private bool VUbZkSDlrq(Document document_1, View view_0, Dimension dimension_0)
	{
		if (dimension_0 != null && view_0 != null)
		{
			try
			{
				ReferenceArray references = dimension_0.References;
				if (references != null && references.Size >= 2)
				{
					Line line = dimension_0.Curve as Line;
					if (line == null)
					{
						return false;
					}
					DimensionType dimensionType = dimension_0.DimensionType;
					HashSet<int> hashSet = new HashSet<int>();
					if (dimension_0.Segments.Size <= 0)
					{
						if (UKWZEkF1Tp(dimension_0) && references.Size > 1)
						{
							hashSet.Add(references.Size - 1);
						}
					}
					else
					{
						List<int> list = new List<int>();
						for (int i = 0; i < dimension_0.Segments.Size; i++)
						{
							DimensionSegment dimensionSegment = dimension_0.Segments.get_Item(i);
							if (dimensionSegment != null)
							{
								bool flag = false;
								if (!dimensionSegment.Value.HasValue || !dimensionSegment.Value.HasValue)
								{
									try
									{
										string valueString = dimensionSegment.ValueString;
										if (valueString != null)
										{
											switch (valueString.Trim())
											{
											case "0":
											case "0.0":
											case "0,0":
											case "0.00":
											case "0,00":
											case "0'":
												flag = true;
												break;
											}
										}
									}
									catch
									{
									}
								}
								else if (Math.Abs(dimensionSegment.Value.Value) < 0.01)
								{
									flag = true;
								}
								if (flag)
								{
									list.Add(i);
								}
							}
						}
						if (list.Count > 0)
						{
							List<List<int>> list2 = new List<List<int>>();
							List<int> list3 = new List<int> { list[0] };
							for (int j = 1; j < list.Count; j++)
							{
								if (list[j] != list[j - 1] + 1)
								{
									list2.Add(list3);
									list3 = new List<int> { list[j] };
								}
								else
								{
									list3.Add(list[j]);
								}
							}
							list2.Add(list3);
							foreach (List<int> item in list2)
							{
								int num = item[0];
								int num2 = num + 1;
								if (num2 >= references.Size)
								{
									if (num < references.Size && !hashSet.Contains(num))
									{
										hashSet.Add(num);
									}
								}
								else if (!hashSet.Contains(num2))
								{
									hashSet.Add(num2);
								}
							}
						}
					}
					if (hashSet.Count == 0)
					{
						return false;
					}
					ReferenceArray referenceArray = new ReferenceArray();
					for (int k = 0; k < references.Size; k++)
					{
						if (!hashSet.Contains(k))
						{
							Autodesk.Revit.DB.Reference reference = references.get_Item(k);
							if (reference != null)
							{
								Autodesk.Revit.DB.Reference reference2 = dbqZFrKCsW(document_1, reference);
								if (reference2 != null)
								{
									referenceArray.Append(reference2);
								}
							}
						}
					}
					if (referenceArray.Size >= 2)
					{
						try
						{
							Dimension dimension = document_1.Create.NewDimension(view_0, line, referenceArray);
							if (dimension != null && dimension.IsValidObject && dimensionType != null)
							{
								dimension.DimensionType = dimensionType;
							}
							document_1.Delete(dimension_0.Id);
							return true;
						}
						catch
						{
							return false;
						}
					}
					return false;
				}
				return false;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	private void cy7ZAAKJXG(object sender, RoutedEventArgs e)
	{
		if (iKrPHvP1WG.Count != 0)
		{
			try
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
					FileName = $"BaoCao_Dim0_{DateTime.Now:yyyyMMdd_HHmmss}.txt",
					DefaultExt = "txt"
				};
				if (saveFileDialog.ShowDialog() == true)
				{
					using (StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName, append: false, Encoding.UTF8))
					{
						streamWriter.WriteLine("=".PadRight(80, '='));
						streamWriter.WriteLine("BÁO CÁO CHI TIẾT DIMENSION CÓ GIÁ TRỊ 0");
						streamWriter.WriteLine("=".PadRight(80, '='));
						streamWriter.WriteLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
						streamWriter.WriteLine($"Tổng số dimension: {iKrPHvP1WG.Count}");
						streamWriter.WriteLine("View: " + ((Element)z2xPVOo4Qd).Name);
						streamWriter.WriteLine();
						streamWriter.WriteLine();
						for (int i = 0; i < iKrPHvP1WG.Count; i++)
						{
							pIJ7n7TB8rH5cys7YH8P pIJ7n7TB8rH5cys7YH8P2 = iKrPHvP1WG[i];
							streamWriter.WriteLine("-".PadRight(80, '-'));
							streamWriter.WriteLine($"DIMENSION #{i + 1}");
							streamWriter.WriteLine("ID: " + pIJ7n7TB8rH5cys7YH8P2.ElementId);
							streamWriter.WriteLine($"Số Reference: {pIJ7n7TB8rH5cys7YH8P2.ReferenceCount}");
							streamWriter.WriteLine($"Số Segment: {pIJ7n7TB8rH5cys7YH8P2.SegmentCount}");
							streamWriter.WriteLine("Giá trị: " + pIJ7n7TB8rH5cys7YH8P2.Value);
							streamWriter.WriteLine("Vị trí: " + pIJ7n7TB8rH5cys7YH8P2.Location);
							streamWriter.WriteLine();
							try
							{
								Dimension dimension = pIJ7n7TB8rH5cys7YH8P2.Dimension;
								if (dimension != null)
								{
									streamWriter.WriteLine("CHI TIẾT DIMENSION:");
									ReferenceArray references = dimension.References;
									if (references != null && references.Size > 0)
									{
										streamWriter.WriteLine($"  References ({references.Size}):");
										for (int j = 0; j < references.Size; j++)
										{
											Autodesk.Revit.DB.Reference reference = references.get_Item(j);
											if (reference != null)
											{
												try
												{
													Element element = uMTZzwMI4p.GetElement(reference);
													string value = ((element == null) ? "N/A" : (element.GetType().Name + " - " + (element.Name ?? "N/A")));
													streamWriter.WriteLine($"    Ref[{j}]: {value}");
												}
												catch
												{
													streamWriter.WriteLine($"    Ref[{j}]: Không thể đọc thông tin");
												}
											}
										}
									}
									if (dimension.Segments.Size <= 0)
									{
										streamWriter.WriteLine("  Dimension đơn (không có segment)");
										if (!dimension.Value.HasValue || !dimension.Value.HasValue)
										{
											streamWriter.WriteLine("  Giá trị: " + (dimension.ValueString ?? "N/A"));
										}
										else
										{
											streamWriter.WriteLine($"  Giá trị: {dimension.Value.Value:F6}");
										}
									}
									else
									{
										streamWriter.WriteLine($"  Segments ({dimension.Segments.Size}):");
										for (int k = 0; k < dimension.Segments.Size; k++)
										{
											DimensionSegment dimensionSegment = dimension.Segments.get_Item(k);
											if (dimensionSegment != null)
											{
												string text = "N/A";
												bool flag = false;
												if (dimensionSegment.Value.HasValue && dimensionSegment.Value.HasValue)
												{
													double value2 = dimensionSegment.Value.Value;
													text = value2.ToString("F6");
													if (!(Math.Abs(value2) >= 0.01))
													{
														flag = true;
													}
												}
												else
												{
													try
													{
														text = dimensionSegment.ValueString ?? "N/A";
														switch (text.Trim())
														{
														case "0":
														case "0.0":
														case "0,0":
														case "0.00":
														case "0,00":
														case "0'":
															flag = true;
															break;
														}
													}
													catch
													{
													}
												}
												streamWriter.WriteLine($"    Seg[{k}]: {text} {((!flag) ? "" : "*** ZERO ***")}");
											}
										}
									}
									streamWriter.WriteLine();
									streamWriter.WriteLine("PHÂN TÍCH:");
									if (references != null && references.Size > 1 && dimension.Segments.Size > 0)
									{
										streamWriter.WriteLine($"  - Có {references.Size} reference và {dimension.Segments.Size} segment");
										List<int> list = new List<int>();
										for (int l = 0; l < dimension.Segments.Size; l++)
										{
											DimensionSegment dimensionSegment2 = dimension.Segments.get_Item(l);
											if (dimensionSegment2 != null)
											{
												bool flag2 = false;
												if (!dimensionSegment2.Value.HasValue || !dimensionSegment2.Value.HasValue)
												{
													try
													{
														string valueString = dimensionSegment2.ValueString;
														if (valueString != null)
														{
															switch (valueString.Trim())
															{
															case "0":
															case "0.0":
															case "0,0":
															case "0.00":
															case "0,00":
															case "0'":
																flag2 = true;
																break;
															}
														}
													}
													catch
													{
													}
												}
												else if (Math.Abs(dimensionSegment2.Value.Value) < 0.01)
												{
													flag2 = true;
												}
												if (flag2)
												{
													list.Add(l);
												}
											}
										}
										if (list.Count > 0)
										{
											streamWriter.WriteLine($"  - Tìm thấy {list.Count} segment 0: {string.Join(", ", list.Select((int s) => $"Seg[{s}]"))}");
											List<List<int>> list2 = new List<List<int>>();
											if (list.Count > 0)
											{
												List<int> list3 = new List<int> { list[0] };
												for (int num = 1; num < list.Count; num++)
												{
													if (list[num] != list[num - 1] + 1)
													{
														list2.Add(list3);
														list3 = new List<int> { list[num] };
													}
													else
													{
														list3.Add(list[num]);
													}
												}
												list2.Add(list3);
											}
											streamWriter.WriteLine($"  - Có {list2.Count} nhóm segment 0 liên tiếp");
											List<int> list4 = new List<int>();
											foreach (List<int> item in list2)
											{
												int num2 = item[0] + 1;
												if (num2 < references.Size && !list4.Contains(num2))
												{
													list4.Add(num2);
												}
											}
											streamWriter.WriteLine($"  - Dự kiến sẽ xóa {list4.Count} reference: {string.Join(", ", list4.Select((int r) => $"Ref[{r}]"))}");
											streamWriter.WriteLine($"  - Sau khi xóa, còn lại {references.Size - list4.Count} reference (từ {references.Size} reference ban đầu)");
										}
									}
								}
							}
							catch (Exception ex)
							{
								streamWriter.WriteLine(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
							}
							streamWriter.WriteLine();
						}
						streamWriter.WriteLine();
						streamWriter.WriteLine("=".PadRight(80, '='));
						streamWriter.WriteLine("KẾT THÚC BÁO CÁO");
						streamWriter.WriteLine("=".PadRight(80, '='));
					}
					TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã xuất báo cáo thành công!\n\nFile: " + saveFileDialog.FileName);
				}
				return;
			}
			catch (Exception ex2)
			{
				TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message));
				return;
			}
		}
		TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_NoDimToExport);
	}

	private Autodesk.Revit.DB.Reference dbqZFrKCsW(Document document_1, Autodesk.Revit.DB.Reference reference_0)
	{
		if (reference_0 == null)
		{
			return null;
		}
		try
		{
			Element element = document_1.GetElement(reference_0);
			if (element != null && element.IsValidObject)
			{
				if (element is Autodesk.Revit.DB.Grid || element is Level || element is ReferencePlane)
				{
					return new Autodesk.Revit.DB.Reference(element);
				}
				return reference_0;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private void ad6ZYgNVUE(object sender, RoutedEventArgs e)
	{
		Close();
	}


	[CompilerGenerated]
	private void se5Zdy76pY(object? sender, EventArgs e)
	{
		oUYPsF8JIJ?.Dispose();
	}

	internal static bool VJw1CSh8OsRL9BoIKhxI()
	{
		return robouIh87hj7RdFAqS6B == null;
	}
}

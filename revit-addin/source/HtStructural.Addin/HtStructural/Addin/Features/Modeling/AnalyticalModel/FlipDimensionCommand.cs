using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
[RibbonCommandAttribute(Name = "FlipDimension", Text = "Đảo Chân Dim", Tooltip = "Click liên tục để đảo chân Dimension; click lại để đảo về và nhấn ESC để kết thúc", Panel = "Dimension", Order = 20)]
public class FlipDimensionCommand : IExternalCommand
{
	private sealed class p9qwqoZkNXqan4ebPCSM : ISelectionFilter
	{
		private static object ero0f6XgKAdjLneHffRS;

		public bool AllowElement(Element element_0)
		{
			return element_0 is Dimension;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool X05ekcXgE9An2sHq3OIP()
		{
			return ero0f6XgKAdjLneHffRS == null;
		}
	}

	private sealed class MmpvMxZkcygn7CqAGhAT
	{
		[CompilerGenerated]
		private bool OOhZkPMYJe9;

		[CompilerGenerated]
		private bool T1rZkR1SnFW;

		[CompilerGenerated]
		private gVfMtgZkbGkD2aLEBvkm kLTZkJUuLPL;

		[CompilerGenerated]
		private List<QpHcQcZkrPNcu4Yi8ZHn> YIiZkDIYQ6m;

		internal static object DFQKFjXgofqURtlDqaCB;

		private bool IsPinned
		{
			[CompilerGenerated]
			get
			{
				return OOhZkPMYJe9;
			}
			[CompilerGenerated]
			set
			{
				OOhZkPMYJe9 = value;
			}
		}

		private bool IsLocked
		{
			[CompilerGenerated]
			get
			{
				return T1rZkR1SnFW;
			}
			[CompilerGenerated]
			set
			{
				T1rZkR1SnFW = value;
			}
		}

		private gVfMtgZkbGkD2aLEBvkm Text
		{
			[CompilerGenerated]
			get
			{
				return kLTZkJUuLPL;
			}
			[CompilerGenerated]
			set
			{
				kLTZkJUuLPL = value;
			}
		}

		private List<QpHcQcZkrPNcu4Yi8ZHn> Segments
		{
			[CompilerGenerated]
			get
			{
				return YIiZkDIYQ6m;
			}
			[CompilerGenerated]
			set
			{
				YIiZkDIYQ6m = value;
			}
		}

		public static MmpvMxZkcygn7CqAGhAT cUZZkTI4tjT(object object_1)
		{
			MmpvMxZkcygn7CqAGhAT mmpvMxZkcygn7CqAGhAT = new MmpvMxZkcygn7CqAGhAT
			{
				IsPinned = ((Element)object_1).Pinned,
				Segments = new List<QpHcQcZkrPNcu4Yi8ZHn>()
			};
			if (((Dimension)object_1).NumberOfSegments == 0)
			{
				mmpvMxZkcygn7CqAGhAT.IsLocked = ((Dimension)object_1).IsLocked;
				mmpvMxZkcygn7CqAGhAT.Text = gVfMtgZkbGkD2aLEBvkm.kcVZkvBm0WK((Dimension)object_1);
			}
			else
			{
				foreach (DimensionSegment segment in ((Dimension)object_1).Segments)
				{
					mmpvMxZkcygn7CqAGhAT.Segments.Add(QpHcQcZkrPNcu4Yi8ZHn.X4FZkXie9Go(segment));
				}
			}
			return mmpvMxZkcygn7CqAGhAT;
		}

		public void IcLZk3U758E(Dimension dimension_0)
		{
			if (dimension_0.NumberOfSegments != 0)
			{
				dxlZkZ2nVr2(dimension_0);
			}
			else
			{
				Text?.grTZkBGxBOn(dimension_0);
			}
			if (Text != null && IsLocked)
			{
				dimension_0.IsLocked = true;
			}
			dimension_0.Pinned = IsPinned;
		}

		private void dxlZkZ2nVr2(Dimension dimension_0)
		{
			List<DimensionSegment> list = dimension_0.Segments.Cast<DimensionSegment>().ToList();
			if (list.Count == Segments.Count)
			{
				{
					foreach (QpHcQcZkrPNcu4Yi8ZHn wRKhJjmRuw0 in Segments)
					{
						DimensionSegment dimensionSegment = list.OrderBy((DimensionSegment segment) => segment.Origin.DistanceTo(wRKhJjmRuw0.Origin)).First();
						wRKhJjmRuw0.LVAZk0NlU3g(dimensionSegment);
						list.Remove(dimensionSegment);
					}
					return;
				}
			}
			throw new System.InvalidOperationException($"Số đoạn Dimension thay đổi sau khi đảo chiều (cũ={Segments.Count}, mới={list.Count})");
		}

		internal static bool meJhPXXgkHOHDGQUfjZe()
		{
			return DFQKFjXgofqURtlDqaCB == null;
		}
	}

	private sealed class gVfMtgZkbGkD2aLEBvkm
	{
		[CompilerGenerated]
		private string c4KZkGfAZjZ;

		[CompilerGenerated]
		private string VVgZkhFnrmj;

		[CompilerGenerated]
		private string SAZZkw5s0aw;

		[CompilerGenerated]
		private string oTJZkQ86ZRv;

		[CompilerGenerated]
		private string v3pZk6FJxLK;

		internal static object ICsrSxXgF6dGuyeFSQWY;

		private string Above
		{
			[CompilerGenerated]
			get
			{
				return c4KZkGfAZjZ;
			}
			[CompilerGenerated]
			set
			{
				c4KZkGfAZjZ = value;
			}
		}

		private string Below
		{
			[CompilerGenerated]
			get
			{
				return VVgZkhFnrmj;
			}
			[CompilerGenerated]
			set
			{
				VVgZkhFnrmj = value;
			}
		}

		private string Prefix
		{
			[CompilerGenerated]
			get
			{
				return SAZZkw5s0aw;
			}
			[CompilerGenerated]
			set
			{
				SAZZkw5s0aw = value;
			}
		}

		private string Suffix
		{
			[CompilerGenerated]
			get
			{
				return oTJZkQ86ZRv;
			}
			[CompilerGenerated]
			set
			{
				oTJZkQ86ZRv = value;
			}
		}

		private string ValueOverride
		{
			[CompilerGenerated]
			get
			{
				return v3pZk6FJxLK;
			}
			[CompilerGenerated]
			set
			{
				v3pZk6FJxLK = value;
			}
		}

		public static gVfMtgZkbGkD2aLEBvkm kcVZkvBm0WK(Dimension dimension_0)
		{
			return new gVfMtgZkbGkD2aLEBvkm
			{
				Above = dimension_0.Above,
				Below = dimension_0.Below,
				Prefix = dimension_0.Prefix,
				Suffix = dimension_0.Suffix,
				ValueOverride = dimension_0.ValueOverride
			};
		}

		public void grTZkBGxBOn(Dimension dimension_0)
		{
			dimension_0.Above = Above ?? string.Empty;
			dimension_0.Below = Below ?? string.Empty;
			dimension_0.Prefix = Prefix ?? string.Empty;
			dimension_0.Suffix = Suffix ?? string.Empty;
			dimension_0.ValueOverride = ValueOverride ?? string.Empty;
			if (dimension_0.IsTextPositionAdjustable())
			{
				dimension_0.ResetTextPosition();
			}
		}

		internal static bool iRjL4TXgYqq0FiJRGEcG()
		{
			return ICsrSxXgF6dGuyeFSQWY == null;
		}
	}

	private sealed class QpHcQcZkrPNcu4Yi8ZHn
	{
		[CompilerGenerated]
		private XYZ D99Zk2UcKov;

		[CompilerGenerated]
		private bool QK9ZkfsXByB;

		[CompilerGenerated]
		private string xIYZkI7Zd5J;

		[CompilerGenerated]
		private string FNAZkyXToAL;

		[CompilerGenerated]
		private string U6KZkSw70Zt;

		[CompilerGenerated]
		private string lP9ZkWypmdh;

		[CompilerGenerated]
		private string lGtZk81yd45;

		private static object eCoyXdXgpT69uiNu1Ni8;

		public XYZ Origin
		{
			[CompilerGenerated]
			get
			{
				return D99Zk2UcKov;
			}
			[CompilerGenerated]
			private set
			{
				D99Zk2UcKov = value;
			}
		}

		private bool IsLocked
		{
			[CompilerGenerated]
			get
			{
				return QK9ZkfsXByB;
			}
			[CompilerGenerated]
			set
			{
				QK9ZkfsXByB = value;
			}
		}

		private string Above
		{
			[CompilerGenerated]
			get
			{
				return xIYZkI7Zd5J;
			}
			[CompilerGenerated]
			set
			{
				xIYZkI7Zd5J = value;
			}
		}

		private string Below
		{
			[CompilerGenerated]
			get
			{
				return FNAZkyXToAL;
			}
			[CompilerGenerated]
			set
			{
				FNAZkyXToAL = value;
			}
		}

		private string Prefix
		{
			[CompilerGenerated]
			get
			{
				return U6KZkSw70Zt;
			}
			[CompilerGenerated]
			set
			{
				U6KZkSw70Zt = value;
			}
		}

		private string Suffix
		{
			[CompilerGenerated]
			get
			{
				return lP9ZkWypmdh;
			}
			[CompilerGenerated]
			set
			{
				lP9ZkWypmdh = value;
			}
		}

		private string ValueOverride
		{
			[CompilerGenerated]
			get
			{
				return lGtZk81yd45;
			}
			[CompilerGenerated]
			set
			{
				lGtZk81yd45 = value;
			}
		}

		public static QpHcQcZkrPNcu4Yi8ZHn X4FZkXie9Go(DimensionSegment dimensionSegment_0)
		{
			QpHcQcZkrPNcu4Yi8ZHn qpHcQcZkrPNcu4Yi8ZHn = new QpHcQcZkrPNcu4Yi8ZHn
			{
				Origin = dimensionSegment_0.Origin
			};
			try
			{
				qpHcQcZkrPNcu4Yi8ZHn.IsLocked = dimensionSegment_0.IsLocked;
			}
			catch
			{
			}
			try
			{
				qpHcQcZkrPNcu4Yi8ZHn.Above = dimensionSegment_0.Above;
			}
			catch
			{
			}
			try
			{
				qpHcQcZkrPNcu4Yi8ZHn.Below = dimensionSegment_0.Below;
			}
			catch
			{
			}
			try
			{
				qpHcQcZkrPNcu4Yi8ZHn.Prefix = dimensionSegment_0.Prefix;
			}
			catch
			{
			}
			try
			{
				qpHcQcZkrPNcu4Yi8ZHn.Suffix = dimensionSegment_0.Suffix;
			}
			catch
			{
			}
			try
			{
				qpHcQcZkrPNcu4Yi8ZHn.ValueOverride = dimensionSegment_0.ValueOverride;
			}
			catch
			{
			}
			return qpHcQcZkrPNcu4Yi8ZHn;
		}

		public void LVAZk0NlU3g(DimensionSegment dimensionSegment_0)
		{
			try
			{
				if (Above != null)
				{
					dimensionSegment_0.Above = Above;
				}
			}
			catch
			{
			}
			try
			{
				if (Below != null)
				{
					dimensionSegment_0.Below = Below;
				}
			}
			catch
			{
			}
			try
			{
				if (Prefix != null)
				{
					dimensionSegment_0.Prefix = Prefix;
				}
			}
			catch
			{
			}
			try
			{
				if (Suffix != null)
				{
					dimensionSegment_0.Suffix = Suffix;
				}
			}
			catch
			{
			}
			try
			{
				if (ValueOverride != null)
				{
					dimensionSegment_0.ValueOverride = ValueOverride;
				}
			}
			catch
			{
			}
			try
			{
				if (dimensionSegment_0.IsTextPositionAdjustable())
				{
					dimensionSegment_0.ResetTextPosition();
				}
			}
			catch
			{
			}
			if (IsLocked)
			{
				try
				{
					dimensionSegment_0.IsLocked = true;
				}
				catch
				{
				}
			}
		}

		internal static bool oxUWFmXgtArPCqqkyd5Y()
		{
			return eCoyXdXgpT69uiNu1Ni8 == null;
		}
	}

	internal static object x6x8CDwTF6OLnqPULr6x;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		if (!LicenseGuard.tOJnY6IkaNh())
		{
			return Result.Cancelled;
		}
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		if (activeUIDocument == null)
		{
			string_0 = Strings.Common_Msg_NoDocOpen;
			return Result.Cancelled;
		}
		Document document = activeUIDocument.Document;
		ISet<ElementId> iset_ = SNVUc8NI4uv(document);
		int num = 0;
		SelectionPromptBanner.Show("ĐẢO CHÂN DIM", "Click Dimension để đảo ngay; click lại để đảo về...", "Tiếp tục chọn Dimension khác hoặc nhấn ESC để kết thúc");
		try
		{
			while (true)
			{
				Reference reference;
				try
				{
					reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new p9qwqoZkNXqan4ebPCSM(), "Click Dimension để đảo chân; nhấn ESC để kết thúc");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
				Dimension object_ = document.GetElement(reference.ElementId) as Dimension;
				if (!ojPUcWMX6VS(object_, iset_, out var _))
				{
					continue;
				}
				using Transaction transaction = new Transaction(document, "Dao Chieu Chan Dim");
				try
				{
					transaction.Start();
					MjsUc5rkSjF(document, object_);
					transaction.Commit();
					num++;
					activeUIDocument.RefreshActiveView();
				}
				catch
				{
					if (transaction.GetStatus() == TransactionStatus.Started)
					{
						transaction.RollBack();
					}
				}
			}
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
		if (num > 0)
		{
			return Result.Succeeded;
		}
		return Result.Cancelled;
	}

	private static bool ojPUcWMX6VS(object object_1, ISet<ElementId> iset_0, out string string_0)
	{
		if (object_1 != null)
		{
			if (((Dimension)object_1).Curve is Line)
			{
				if (((Dimension)object_1).View != null)
				{
					if (!((Dimension)object_1).AreReferencesAvailable || ((Dimension)object_1).References == null || ((Dimension)object_1).References.Size < 2)
					{
						string_0 = "Reference của Dimension không còn hợp lệ";
						return false;
					}
					if (((Dimension)object_1).NumberOfSegments <= 0 || !((Dimension)object_1).AreSegmentsEqual)
					{
						if (!((Element)object_1).Document.IsFamilyDocument || ((Dimension)object_1).FamilyLabel == null)
						{
							if (!iset_0.Contains(((Element)object_1).Id))
							{
								string_0 = string.Empty;
								return true;
							}
							string_0 = "Không xử lý Dimension đang gắn Global Parameter";
							return false;
						}
						string_0 = "Không xử lý Dimension đang gắn Family Label";
						return false;
					}
					string_0 = "Chưa hỗ trợ chuỗi Dimension đang bật EQ";
					return false;
				}
				string_0 = "Không xác định được View chứa Dimension";
				return false;
			}
			string_0 = "Chỉ hỗ trợ Dimension thẳng";
			return false;
		}
		string_0 = "Không còn tồn tại";
		return false;
	}

	private static ISet<ElementId> SNVUc8NI4uv(Document document_0)
	{
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		if (GlobalParametersManager.AreGlobalParametersAllowed(document_0))
		{
			foreach (GlobalParameter item in new FilteredElementCollector(document_0).OfClass(typeof(GlobalParameter)).Cast<GlobalParameter>())
			{
				foreach (ElementId labeledDimension in item.GetLabeledDimensions())
				{
					hashSet.Add(labeledDimension);
				}
			}
			return hashSet;
		}
		return hashSet;
	}

	private static Dimension MjsUc5rkSjF(Document document_0, object object_1)
	{
		string value = "snapshot";
		try
		{
			MmpvMxZkcygn7CqAGhAT mmpvMxZkcygn7CqAGhAT = MmpvMxZkcygn7CqAGhAT.cUZZkTI4tjT(object_1);
			int numberOfSegments = ((Dimension)object_1).NumberOfSegments;
			Line line = (Line)((Dimension)object_1).Curve;
			if (((Element)object_1).Pinned)
			{
				((Element)object_1).Pinned = false;
			}
			value = "rotate-in-place";
			Location location = ((Element)object_1).Location ?? throw new System.InvalidOperationException("Dimension không cung cấp Location để đảo tại chỗ");
			Line axis = Line.CreateUnbound(line.IsBound ? ((line.GetEndPoint(0) + line.GetEndPoint(1)) * 0.5) : line.Origin, ((Dimension)object_1).View.ViewDirection);
			if (location.Rotate(axis, Math.PI))
			{
				document_0.Regenerate();
				if (((Dimension)object_1).NumberOfSegments != numberOfSegments)
				{
					throw new System.InvalidOperationException($"Số đoạn Dimension thay đổi sau khi quay (cũ={numberOfSegments}, mới={((Dimension)object_1).NumberOfSegments})");
				}
				value = "restore-presentation";
				mmpvMxZkcygn7CqAGhAT.IcLZk3U758E((Dimension)object_1);
				document_0.Regenerate();
				return (Dimension)object_1;
			}
			throw new System.InvalidOperationException("Revit từ chối quay Dimension tại chỗ");
		}
		catch (Exception ex)
		{
			ex.Data["FlipDimensionStage"] = value;
			throw;
		}
	}

	internal static bool wNX2MKwTYqcT6XS39xO1()
	{
		return x6x8CDwTF6OLnqPULr6x == null;
	}
}

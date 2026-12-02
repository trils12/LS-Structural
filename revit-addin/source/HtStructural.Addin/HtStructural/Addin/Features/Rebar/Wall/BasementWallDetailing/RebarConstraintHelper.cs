using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Wall.BasementWallDetailing;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal sealed class RebarConstraintHelper
{
	private sealed class WL1LjbRFp23vHbL0jZj4
	{
		[CompilerGenerated]
		private RebarConstrainedHandle DYwRFt7KuYI;

		[CompilerGenerated]
		private RebarConstraint PLQRFzsNyOK;

		[CompilerGenerated]
		private double wwIRYVq5Z6e;

		[CompilerGenerated]
		private double lZwRYn7VXgN;

		[CompilerGenerated]
		private bool fl3RYs1GtmH;

		internal static object m2E3Zg206qEC6SdFAdCb;

		public RebarConstrainedHandle Handle
		{
			[CompilerGenerated]
			get
			{
				return DYwRFt7KuYI;
			}
			[CompilerGenerated]
			set
			{
				DYwRFt7KuYI = value;
			}
		}

		public RebarConstraint Constraint
		{
			[CompilerGenerated]
			get
			{
				return PLQRFzsNyOK;
			}
			[CompilerGenerated]
			set
			{
				PLQRFzsNyOK = value;
			}
		}

		public double Score
		{
			[CompilerGenerated]
			get
			{
				return wwIRYVq5Z6e;
			}
			[CompilerGenerated]
			set
			{
				wwIRYVq5Z6e = value;
			}
		}

		public double SignedDistance
		{
			[CompilerGenerated]
			get
			{
				return lZwRYn7VXgN;
			}
			[CompilerGenerated]
			set
			{
				lZwRYn7VXgN = value;
			}
		}

		public bool UsesCover
		{
			[CompilerGenerated]
			get
			{
				return fl3RYs1GtmH;
			}
			[CompilerGenerated]
			set
			{
				fl3RYs1GtmH = value;
			}
		}

		internal static bool WvHgJy20roRa5O6T1ZAP()
		{
			return m2E3Zg206qEC6SdFAdCb == null;
		}
	}

	internal static object vlLeMLQlDwr6F7kPAwOX;

	public void tJoeHfRg9PV(Rebar rebar_0, Face face_0, Face face_1, double double_0, double double_1, int? nullable_0 = null, int? nullable_1 = null)
	{
		if (rebar_0 != null)
		{
			if (face_0?.Reference == null || face_1?.Reference == null)
			{
				throw new InvalidOperationException("Side face khong co Reference hop le.");
			}
			RebarConstraintsManager rebarConstraintsManager = rebar_0.GetRebarConstraintsManager();
			if (rebarConstraintsManager == null || !rebarConstraintsManager.HasValidRebar())
			{
				throw new InvalidOperationException("Khong lay duoc RebarConstraintsManager hop le.");
			}
			List<RebarConstrainedHandle> source = rebarConstraintsManager.GetAllHandles().ToList();
			RebarConstrainedHandle rebarConstrainedHandle = ((!nullable_0.HasValue) ? source.FirstOrDefault((RebarConstrainedHandle h) => h.GetHandleType() == RebarHandleType.StartOfBar) : source.FirstOrDefault((RebarConstrainedHandle h) => h.GetHandleType() == RebarHandleType.Edge && h.GetEdgeNumber() == nullable_0.Value));
			RebarConstrainedHandle rebarConstrainedHandle2 = ((!nullable_1.HasValue) ? source.FirstOrDefault((RebarConstrainedHandle h) => h.GetHandleType() == RebarHandleType.EndOfBar) : source.FirstOrDefault((RebarConstrainedHandle h) => h.GetHandleType() == RebarHandleType.Edge && h.GetEdgeNumber() == nullable_1.Value));
			if (rebarConstrainedHandle == null || rebarConstrainedHandle2 == null)
			{
				throw new InvalidOperationException($"Khong tim duoc handle hai dau: startEdge={nullable_0}; endEdge={nullable_1}.");
			}
			WL1LjbRFp23vHbL0jZj4 wL1LjbRFp23vHbL0jZj = uCVeHSHCSbt(rebarConstraintsManager, rebarConstrainedHandle, face_0.Reference);
			WL1LjbRFp23vHbL0jZj4 wL1LjbRFp23vHbL0jZj2 = uCVeHSHCSbt(rebarConstraintsManager, rebarConstrainedHandle2, face_1.Reference);
			WL1LjbRFp23vHbL0jZj4 wL1LjbRFp23vHbL0jZj3 = uCVeHSHCSbt(rebarConstraintsManager, rebarConstrainedHandle, face_1.Reference);
			WL1LjbRFp23vHbL0jZj4 wL1LjbRFp23vHbL0jZj4 = uCVeHSHCSbt(rebarConstraintsManager, rebarConstrainedHandle2, face_0.Reference);
			double num = rVpeHytnvE3(wL1LjbRFp23vHbL0jZj, wL1LjbRFp23vHbL0jZj2);
			double num2 = rVpeHytnvE3(wL1LjbRFp23vHbL0jZj3, wL1LjbRFp23vHbL0jZj4);
			if (!double.IsPositiveInfinity(num) || !double.IsPositiveInfinity(num2))
			{
				WL1LjbRFp23vHbL0jZj4 choice;
				WL1LjbRFp23vHbL0jZj4 choice2;
				double faceOffset;
				double faceOffset2;
				if (num > num2)
				{
					choice = wL1LjbRFp23vHbL0jZj3;
					choice2 = wL1LjbRFp23vHbL0jZj4;
					faceOffset = double_1;
					faceOffset2 = double_0;
				}
				else
				{
					choice = wL1LjbRFp23vHbL0jZj;
					choice2 = wL1LjbRFp23vHbL0jZj2;
					faceOffset = double_0;
					faceOffset2 = double_1;
				}
				Apply(rebarConstraintsManager, choice, faceOffset);
				Apply(rebarConstraintsManager, choice2, faceOffset2);
				return;
			}
			throw new InvalidOperationException("Khong tim thay cap constraint candidate cho hai dau thanh.");
		}
		throw new ArgumentNullException("rebar");
	}

	public void xJ4eHIxhAxJ(Rebar rebar_0, Element element_0, double double_0, double double_1, int? nullable_0 = null, int? nullable_1 = null)
	{
		if (rebar_0 != null)
		{
			if (element_0 != null)
			{
				RebarConstraintsManager rebarConstraintsManager = rebar_0.GetRebarConstraintsManager();
				if (rebarConstraintsManager == null || !rebarConstraintsManager.HasValidRebar())
				{
					throw new InvalidOperationException("Khong lay duoc RebarConstraintsManager hop le.");
				}
				List<RebarConstrainedHandle> source = rebarConstraintsManager.GetAllHandles().ToList();
				RebarConstrainedHandle rebarConstrainedHandle = ((!nullable_0.HasValue) ? source.FirstOrDefault((RebarConstrainedHandle h) => h.GetHandleType() == RebarHandleType.StartOfBar) : source.FirstOrDefault((RebarConstrainedHandle h) => h.GetHandleType() == RebarHandleType.Edge && h.GetEdgeNumber() == nullable_0.Value));
				RebarConstrainedHandle rebarConstrainedHandle2 = ((!nullable_1.HasValue) ? source.FirstOrDefault((RebarConstrainedHandle h) => h.GetHandleType() == RebarHandleType.EndOfBar) : source.FirstOrDefault((RebarConstrainedHandle h) => h.GetHandleType() == RebarHandleType.Edge && h.GetEdgeNumber() == nullable_1.Value));
				if (rebarConstrainedHandle == null || rebarConstrainedHandle2 == null)
				{
					throw new InvalidOperationException("Khong tim duoc handle hai dau thanh tren host mong.");
				}
				WL1LjbRFp23vHbL0jZj4 wL1LjbRFp23vHbL0jZj = UOceHWnay3p(rebarConstraintsManager, rebarConstrainedHandle, element_0.Id);
				WL1LjbRFp23vHbL0jZj4 wL1LjbRFp23vHbL0jZj2 = UOceHWnay3p(rebarConstraintsManager, rebarConstrainedHandle2, element_0.Id);
				if (wL1LjbRFp23vHbL0jZj == null || wL1LjbRFp23vHbL0jZj2 == null)
				{
					throw new InvalidOperationException("Khong tim thay constraint cover hai dau tren host mong.");
				}
				Apply(rebarConstraintsManager, wL1LjbRFp23vHbL0jZj, double_0);
				Apply(rebarConstraintsManager, wL1LjbRFp23vHbL0jZj2, double_1);
				return;
			}
			throw new ArgumentNullException("host");
		}
		throw new ArgumentNullException("rebar");
	}

	private static double rVpeHytnvE3(WL1LjbRFp23vHbL0jZj4 wl1LjbRFp23vHbL0jZj4_0, WL1LjbRFp23vHbL0jZj4 wl1LjbRFp23vHbL0jZj4_1)
	{
		if (wl1LjbRFp23vHbL0jZj4_0 == null || wl1LjbRFp23vHbL0jZj4_1 == null)
		{
			return double.PositiveInfinity;
		}
		return wl1LjbRFp23vHbL0jZj4_0.Score + wl1LjbRFp23vHbL0jZj4_1.Score;
	}

	private static WL1LjbRFp23vHbL0jZj4 uCVeHSHCSbt(RebarConstraintsManager rebarConstraintsManager_0, RebarConstrainedHandle rebarConstrainedHandle_0, Reference reference_0)
	{
		IList<RebarConstraint> constraintCandidatesForHandle = rebarConstraintsManager_0.GetConstraintCandidatesForHandle(rebarConstrainedHandle_0, reference_0);
		if (constraintCandidatesForHandle == null || constraintCandidatesForHandle.Count == 0)
		{
			return null;
		}
		return (from c in constraintCandidatesForHandle
			where c != null && c.IsValid() && c.IsToHostFaceOrCover()
			select etdeH8khlRI(rebarConstrainedHandle_0, c) into c
			orderby (!c.UsesCover) ? 1 : 0, c.Score
			select c).FirstOrDefault();
	}

	private static WL1LjbRFp23vHbL0jZj4 UOceHWnay3p(RebarConstraintsManager rebarConstraintsManager_0, RebarConstrainedHandle rebarConstrainedHandle_0, ElementId elementId_0)
	{
		IList<RebarConstraint> constraintCandidatesForHandle = rebarConstraintsManager_0.GetConstraintCandidatesForHandle(rebarConstrainedHandle_0, elementId_0);
		if (constraintCandidatesForHandle == null || constraintCandidatesForHandle.Count == 0)
		{
			return null;
		}
		return (from c in constraintCandidatesForHandle
			where c != null && c.IsValid() && c.IsToHostFaceOrCover()
			where c.GetTargetElement()?.Id.bqynAg4Pog4() == elementId_0.bqynAg4Pog4()
			select etdeH8khlRI(rebarConstrainedHandle_0, c) into c
			orderby (!c.UsesCover) ? 1 : 0, c.Score
			select c).FirstOrDefault();
	}

	private static WL1LjbRFp23vHbL0jZj4 etdeH8khlRI(RebarConstrainedHandle rebarConstrainedHandle_0, RebarConstraint rebarConstraint_0)
	{
		try
		{
			bool usesCover;
			double num = ((!(usesCover = rebarConstraint_0.IsToCover())) ? rebarConstraint_0.GetDistanceToTargetHostFace() : rebarConstraint_0.GetDistanceToTargetCover());
			return new WL1LjbRFp23vHbL0jZj4
			{
				Handle = rebarConstrainedHandle_0,
				Constraint = rebarConstraint_0,
				UsesCover = usesCover,
				SignedDistance = num,
				Score = Math.Abs(num)
			};
		}
		catch
		{
			return new WL1LjbRFp23vHbL0jZj4
			{
				Handle = rebarConstrainedHandle_0,
				Constraint = rebarConstraint_0,
				UsesCover = rebarConstraint_0.IsToCover(),
				SignedDistance = 0.0,
				Score = double.MaxValue
			};
		}
	}

	private static void Apply(RebarConstraintsManager manager, WL1LjbRFp23vHbL0jZj4 choice, double faceOffset)
	{
		if (choice != null)
		{
			if (!choice.UsesCover)
			{
				choice.Constraint.SetDistanceToTargetHostFace(((choice.SignedDistance >= 0.0) ? 1.0 : (-1.0)) * faceOffset);
			}
			else
			{
				choice.Constraint.SetDistanceToTargetCover(0.0);
			}
			manager.SetPreferredConstraint(choice.Constraint);
			return;
		}
		throw new InvalidOperationException("Constraint candidate bi thieu.");
	}

	internal static bool mw8UcEQlbtJAoJfP2RO1()
	{
		return vlLeMLQlDwr6F7kPAwOX == null;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Elements;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Project;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class AutoStructureGenerator
{
	private sealed class M6ABtuJ5G0Hw33c6mbpL
	{
		[CompilerGenerated]
		private DraftPoint zi8J5hGSenI;

		[CompilerGenerated]
		private readonly List<Kx3ZQpJ5QS75YHmnF01u> I82J5wGLHym = new List<Kx3ZQpJ5QS75YHmnF01u>();

		private static object aTSfJOfmbkWQjAnJv42g;

		public DraftPoint P
		{
			[CompilerGenerated]
			get
			{
				return zi8J5hGSenI;
			}
			[CompilerGenerated]
			set
			{
				zi8J5hGSenI = value;
			}
		}

		public List<Kx3ZQpJ5QS75YHmnF01u> Edges
		{
			[CompilerGenerated]
			get
			{
				return I82J5wGLHym;
			}
		}

		internal static bool UFrRRMfmvaEyBIQvLCGR()
		{
			return aTSfJOfmbkWQjAnJv42g == null;
		}
	}

	private sealed class Kx3ZQpJ5QS75YHmnF01u
	{
		[CompilerGenerated]
		private M6ABtuJ5G0Hw33c6mbpL RflJ56tQV5s;

		[CompilerGenerated]
		private M6ABtuJ5G0Hw33c6mbpL At8J5rbHmua;

		[CompilerGenerated]
		private Kx3ZQpJ5QS75YHmnF01u OlTJ5XHTQgp;

		[CompilerGenerated]
		private Kx3ZQpJ5QS75YHmnF01u SBOJ505qoT3;

		[CompilerGenerated]
		private double tn2J52fICtV;

		[CompilerGenerated]
		private bool w0QJ5fOG8Mx;

		private static object I4e5OUfmG43NwoK06rbV;

		public M6ABtuJ5G0Hw33c6mbpL Start
		{
			[CompilerGenerated]
			get
			{
				return RflJ56tQV5s;
			}
			[CompilerGenerated]
			set
			{
				RflJ56tQV5s = value;
			}
		}

		public M6ABtuJ5G0Hw33c6mbpL End
		{
			[CompilerGenerated]
			get
			{
				return At8J5rbHmua;
			}
			[CompilerGenerated]
			set
			{
				At8J5rbHmua = value;
			}
		}

		public Kx3ZQpJ5QS75YHmnF01u Opposite
		{
			[CompilerGenerated]
			get
			{
				return OlTJ5XHTQgp;
			}
			[CompilerGenerated]
			set
			{
				OlTJ5XHTQgp = value;
			}
		}

		public Kx3ZQpJ5QS75YHmnF01u Next
		{
			[CompilerGenerated]
			get
			{
				return SBOJ505qoT3;
			}
			[CompilerGenerated]
			set
			{
				SBOJ505qoT3 = value;
			}
		}

		public double Angle
		{
			[CompilerGenerated]
			get
			{
				return tn2J52fICtV;
			}
			[CompilerGenerated]
			set
			{
				tn2J52fICtV = value;
			}
		}

		public bool Visited
		{
			[CompilerGenerated]
			get
			{
				return w0QJ5fOG8Mx;
			}
			[CompilerGenerated]
			set
			{
				w0QJ5fOG8Mx = value;
			}
		}

		internal static bool tkl7rdfmhuMUWqS0MGoA()
		{
			return I4e5OUfmG43NwoK06rbV == null;
		}
	}

	internal static object TZpsSKQSyhVTXwEfFILE;

	public IDraftCommand eA5MsIhbrGa(DraftDocument draftDocument_0, DraftLevelId cg7MEClqRoP1PRRXRqF0_0, DraftSectionId draftSectionId_0, IEnumerable<DraftEntityId>? gridIds = null)
	{
		HashSet<DraftEntityId> InhJ5W9igqX = ((gridIds != null) ? new HashSet<DraftEntityId>(gridIds) : null);
		List<DraftGrid> list = draftDocument_0.Grids.Where((DraftGrid item) =>
		{
			if (item.Axis != GridAxis.X)
			{
				return false;
			}
			return InhJ5W9igqX == null || InhJ5W9igqX.Contains(item.Id);
		}).ToList();
		List<DraftGrid> list2 = draftDocument_0.Grids.Where((DraftGrid item) =>
		{
			if (item.Axis != GridAxis.Y)
			{
				return false;
			}
			return InhJ5W9igqX == null || InhJ5W9igqX.Contains(item.Id);
		}).ToList();
		List<DraftPoint> list3 = (from item in draftDocument_0.Elements.OfType<ColumnElement>()
			where item.LevelId == cg7MEClqRoP1PRRXRqF0_0
			select item.Location).ToList();
		List<IDraftCommand> list4 = new List<IDraftCommand>();
		foreach (DraftGrid item in list)
		{
			foreach (DraftGrid item2 in list2)
			{
				DraftPoint e92J5ur2Dx9 = new DraftPoint(item.PositionMm, item2.PositionMm);
				if (!list3.Any((DraftPoint item) => item.hGHlgybdGhL(e92J5ur2Dx9, 1.0)))
				{
					list4.Add(new AddElementCommand(new ColumnElement(DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_0, draftSectionId_0, e92J5ur2Dx9), "Tạo cột tự động"));
					list3.Add(e92J5ur2Dx9);
				}
			}
		}
		return wk1MsEMLllc("Tạo cột tại giao trục", list4);
	}

	public IDraftCommand lL5MsyRqEXl(DraftDocument draftDocument_0, DraftLevelId cg7MEClqRoP1PRRXRqF0_0, DraftSectionId draftSectionId_0, IEnumerable<DraftEntityId>? gridIds = null)
	{
		HashSet<DraftEntityId> ABjJuUG8eLq = ((gridIds != null) ? new HashSet<DraftEntityId>(gridIds) : null);
		List<DraftGrid> list = (from item in draftDocument_0.Grids
			where item.Axis == GridAxis.X
			orderby item.PositionMm
			select item).ToList();
		List<DraftGrid> list2 = (from item in draftDocument_0.Grids
			where item.Axis == GridAxis.Y
			orderby item.PositionMm
			select item).ToList();
		List<DraftSegment> list3 = new List<DraftSegment>();
		foreach (DraftGrid item in list.Where((DraftGrid item) => ABjJuUG8eLq == null || ABjJuUG8eLq.Contains(item.Id)))
		{
			for (int num = 1; num < list2.Count; num++)
			{
				list3.Add(new DraftSegment(new DraftPoint(item.PositionMm, list2[num - 1].PositionMm), new DraftPoint(item.PositionMm, list2[num].PositionMm)));
			}
		}
		foreach (DraftGrid item2 in list2.Where((DraftGrid item) => ABjJuUG8eLq == null || ABjJuUG8eLq.Contains(item.Id)))
		{
			for (int num2 = 1; num2 < list.Count; num2++)
			{
				list3.Add(new DraftSegment(new DraftPoint(list[num2 - 1].PositionMm, item2.PositionMm), new DraftPoint(list[num2].PositionMm, item2.PositionMm)));
			}
		}
		List<DraftSegment> jYaJuCajRhJ = (from item in draftDocument_0.Elements.OfType<BeamElement>()
			where item.LevelId == cg7MEClqRoP1PRRXRqF0_0
			select item.CenterLine).ToList();
		List<IDraftCommand> list_ = list3.Where((DraftSegment item) => !jYaJuCajRhJ.Any((DraftSegment existingLine) => OrnMs4Gm9SB(item, existingLine))).Select((Func<DraftSegment, IDraftCommand>)((DraftSegment item) => new AddElementCommand(new BeamElement(DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_0, draftSectionId_0, item), "Tạo dầm tự động"))).ToList();
		return wk1MsEMLllc("Tạo dầm theo nhánh trục", list_);
	}

	public IReadOnlyList<SlabProposal> oVEMsSMh3RW(DraftDocument draftDocument_0, DraftLevelId cg7MEClqRoP1PRRXRqF0_0)
	{
		return zwCMsW74eS1(draftDocument_0, cg7MEClqRoP1PRRXRqF0_0);
	}

	public IReadOnlyList<SlabProposal> zwCMsW74eS1(DraftDocument draftDocument_0, DraftLevelId cg7MEClqRoP1PRRXRqF0_0)
	{
		List<BeamElement> list = (from item in draftDocument_0.Elements.OfType<BeamElement>()
			where item.LevelId == cg7MEClqRoP1PRRXRqF0_0
			select item).ToList();
		List<WallElement> list2 = (from item in draftDocument_0.Elements.OfType<WallElement>()
			where item.LevelId == cg7MEClqRoP1PRRXRqF0_0
			select item).ToList();
		List<SlabElement> source = (from item in draftDocument_0.Elements.OfType<SlabElement>()
			where item.LevelId == cg7MEClqRoP1PRRXRqF0_0
			select item).ToList();
		List<SlabOpeningElement> source2 = (from item in draftDocument_0.Elements.OfType<SlabOpeningElement>()
			where CanvasSceneBuilder.XAOlog7quDS(draftDocument_0, item, cg7MEClqRoP1PRRXRqF0_0)
			select item).ToList();
		if (list.Count != 0 || list2.Count != 0)
		{
			List<DraftSegment> list3 = new List<DraftSegment>();
			foreach (BeamElement item in list)
			{
				if (!item.IsArc || !item.Arc.HasValue)
				{
					if (item.CenterLine.Length > 100.0)
					{
						list3.Add(item.CenterLine);
					}
					continue;
				}
				IReadOnlyList<DraftPoint> readOnlyList = item.Arc.Value.KkClgdJC6Lt(12);
				for (int num = 0; num < readOnlyList.Count - 1; num++)
				{
					if (!((readOnlyList[num + 1] - readOnlyList[num]).Length <= 100.0))
					{
						list3.Add(new DraftSegment(readOnlyList[num], readOnlyList[num + 1]));
					}
				}
			}
			foreach (WallElement item2 in list2)
			{
				if (item2.CenterLine.Length > 100.0)
				{
					list3.Add(item2.CenterLine);
				}
			}
			if (list3.Count >= 3)
			{
				list3 = v0aMsu6bcB7(list3);
				List<List<DraftPoint>> list4 = new List<List<DraftPoint>>();
				for (int num2 = 0; num2 < list3.Count; num2++)
				{
					list4.Add(new List<DraftPoint>
					{
						list3[num2].Start,
						list3[num2].End
					});
				}
				for (int num3 = 0; num3 < list3.Count; num3++)
				{
					for (int num4 = num3 + 1; num4 < list3.Count; num4++)
					{
						if (lPUMs7M6f6C(list3[num3], list3[num4], 150.0, out var loI0k5lg2Z3RJo5lEPGj_))
						{
							list4[num3].Add(loI0k5lg2Z3RJo5lEPGj_);
							list4[num4].Add(loI0k5lg2Z3RJo5lEPGj_);
						}
					}
				}
				for (int num5 = 0; num5 < list3.Count; num5++)
				{
					for (int num6 = 0; num6 < list3.Count; num6++)
					{
						if (num5 != num6)
						{
							DraftSegment draftSegment = list3[num5];
							DraftSegment draftSegment2 = list3[num6];
							DraftPoint draftPoint2 = draftSegment2.p46lgaOtppR(draftSegment.Start);
							if (!(draftSegment.Start.ED3lgIV0hQa(draftPoint2) > 150.0) && !draftPoint2.hGHlgybdGhL(draftSegment2.Start, 25.0) && !draftPoint2.hGHlgybdGhL(draftSegment2.End, 25.0))
							{
								list4[num5].Add(draftPoint2);
								list4[num6].Add(draftPoint2);
							}
							DraftPoint draftPoint3 = draftSegment2.p46lgaOtppR(draftSegment.End);
							if (draftSegment.End.ED3lgIV0hQa(draftPoint3) <= 150.0 && !draftPoint3.hGHlgybdGhL(draftSegment2.Start, 25.0) && !draftPoint3.hGHlgybdGhL(draftSegment2.End, 25.0))
							{
								list4[num5].Add(draftPoint3);
								list4[num6].Add(draftPoint3);
							}
						}
					}
				}
				List<DraftSegment> list5 = new List<DraftSegment>();
				for (int num7 = 0; num7 < list3.Count; num7++)
				{
					DraftSegment IXXJuZG7kfH = list3[num7];
					DraftVector2 frwJuPeBdNr = IXXJuZG7kfH.Direction;
					if (!(IXXJuZG7kfH.Length >= 50.0))
					{
						continue;
					}
					List<DraftPoint> list6 = (from p in z38Msq71GZW(list4[num7], 15.0)
						orderby (p.X - IXXJuZG7kfH.Start.X) * frwJuPeBdNr.X + (p.Y - IXXJuZG7kfH.Start.Y) * frwJuPeBdNr.Y
						select p).ToList();
					for (int num8 = 0; num8 < list6.Count - 1; num8++)
					{
						DraftPoint draftPoint4 = list6[num8];
						DraftPoint draftPoint5 = list6[num8 + 1];
						if (!((draftPoint5 - draftPoint4).Length < 80.0))
						{
							list5.Add(new DraftSegment(draftPoint4, draftPoint5));
						}
					}
				}
				List<DraftSegment> list7 = new List<DraftSegment>();
				foreach (DraftSegment item3 in list5)
				{
					bool flag = false;
					foreach (DraftSegment item4 in list7)
					{
						if ((item3.Start.hGHlgybdGhL(item4.Start, 20.0) && item3.End.hGHlgybdGhL(item4.End, 20.0)) || (item3.Start.hGHlgybdGhL(item4.End, 20.0) && item3.End.hGHlgybdGhL(item4.Start, 20.0)))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						list7.Add(item3);
					}
				}
				if (list7.Count >= 3)
				{
					List<M6ABtuJ5G0Hw33c6mbpL> list8 = new List<M6ABtuJ5G0Hw33c6mbpL>();
					foreach (DraftSegment OygJuD0Ah2Z in list7)
					{
						M6ABtuJ5G0Hw33c6mbpL m6ABtuJ5G0Hw33c6mbpL = list8.FirstOrDefault((M6ABtuJ5G0Hw33c6mbpL n) => n.P.hGHlgybdGhL(OygJuD0Ah2Z.Start, 25.0));
						if (m6ABtuJ5G0Hw33c6mbpL == null)
						{
							m6ABtuJ5G0Hw33c6mbpL = new M6ABtuJ5G0Hw33c6mbpL
							{
								P = OygJuD0Ah2Z.Start
							};
							list8.Add(m6ABtuJ5G0Hw33c6mbpL);
						}
						M6ABtuJ5G0Hw33c6mbpL m6ABtuJ5G0Hw33c6mbpL2 = list8.FirstOrDefault((M6ABtuJ5G0Hw33c6mbpL n) => n.P.hGHlgybdGhL(OygJuD0Ah2Z.End, 25.0));
						if (m6ABtuJ5G0Hw33c6mbpL2 == null)
						{
							m6ABtuJ5G0Hw33c6mbpL2 = new M6ABtuJ5G0Hw33c6mbpL
							{
								P = OygJuD0Ah2Z.End
							};
							list8.Add(m6ABtuJ5G0Hw33c6mbpL2);
						}
						if (m6ABtuJ5G0Hw33c6mbpL != m6ABtuJ5G0Hw33c6mbpL2)
						{
							Kx3ZQpJ5QS75YHmnF01u kx3ZQpJ5QS75YHmnF01u = new Kx3ZQpJ5QS75YHmnF01u
							{
								Start = m6ABtuJ5G0Hw33c6mbpL,
								End = m6ABtuJ5G0Hw33c6mbpL2,
								Angle = Math.Atan2(m6ABtuJ5G0Hw33c6mbpL2.P.Y - m6ABtuJ5G0Hw33c6mbpL.P.Y, m6ABtuJ5G0Hw33c6mbpL2.P.X - m6ABtuJ5G0Hw33c6mbpL.P.X)
							};
							Kx3ZQpJ5QS75YHmnF01u kx3ZQpJ5QS75YHmnF01u2 = (kx3ZQpJ5QS75YHmnF01u.Opposite = new Kx3ZQpJ5QS75YHmnF01u
							{
								Start = m6ABtuJ5G0Hw33c6mbpL2,
								End = m6ABtuJ5G0Hw33c6mbpL,
								Angle = Math.Atan2(m6ABtuJ5G0Hw33c6mbpL.P.Y - m6ABtuJ5G0Hw33c6mbpL2.P.Y, m6ABtuJ5G0Hw33c6mbpL.P.X - m6ABtuJ5G0Hw33c6mbpL2.P.X)
							});
							kx3ZQpJ5QS75YHmnF01u2.Opposite = kx3ZQpJ5QS75YHmnF01u;
							m6ABtuJ5G0Hw33c6mbpL.Edges.Add(kx3ZQpJ5QS75YHmnF01u);
							m6ABtuJ5G0Hw33c6mbpL2.Edges.Add(kx3ZQpJ5QS75YHmnF01u2);
						}
					}
					foreach (M6ABtuJ5G0Hw33c6mbpL item5 in list8)
					{
						item5.Edges.Sort((Kx3ZQpJ5QS75YHmnF01u a, Kx3ZQpJ5QS75YHmnF01u b) => a.Angle.CompareTo(b.Angle));
					}
					foreach (M6ABtuJ5G0Hw33c6mbpL item6 in list8)
					{
						for (int num9 = 0; num9 < item6.Edges.Count; num9++)
						{
							Kx3ZQpJ5QS75YHmnF01u kx3ZQpJ5QS75YHmnF01u4 = item6.Edges[num9];
							int num10 = kx3ZQpJ5QS75YHmnF01u4.End.Edges.IndexOf(kx3ZQpJ5QS75YHmnF01u4.Opposite);
							if (num10 >= 0 && kx3ZQpJ5QS75YHmnF01u4.End.Edges.Count > 0)
							{
								kx3ZQpJ5QS75YHmnF01u4.Next = kx3ZQpJ5QS75YHmnF01u4.End.Edges[(num10 + 1) % kx3ZQpJ5QS75YHmnF01u4.End.Edges.Count];
							}
						}
					}
					List<SlabProposal> list9 = new List<SlabProposal>();
					{
						foreach (M6ABtuJ5G0Hw33c6mbpL item7 in list8)
						{
							foreach (Kx3ZQpJ5QS75YHmnF01u edge in item7.Edges)
							{
								if (edge.Visited || edge.Next == null)
								{
									continue;
								}
								List<DraftPoint> siLJuBqcbl5 = new List<DraftPoint>();
								Kx3ZQpJ5QS75YHmnF01u kx3ZQpJ5QS75YHmnF01u5 = edge;
								int num11 = 500;
								while (!kx3ZQpJ5QS75YHmnF01u5.Visited && num11-- > 0)
								{
									kx3ZQpJ5QS75YHmnF01u5.Visited = true;
									siLJuBqcbl5.Add(kx3ZQpJ5QS75YHmnF01u5.Start.P);
									if (kx3ZQpJ5QS75YHmnF01u5.Next == null)
									{
										break;
									}
									kx3ZQpJ5QS75YHmnF01u5 = kx3ZQpJ5QS75YHmnF01u5.Next;
								}
								if (siLJuBqcbl5.Count < 3)
								{
									continue;
								}
								double num12 = 0.0;
								double num13 = 0.0;
								for (int num14 = 0; num14 < siLJuBqcbl5.Count; num14++)
								{
									DraftPoint draftPoint6 = siLJuBqcbl5[num14];
									DraftPoint draftPoint7 = siLJuBqcbl5[(num14 + 1) % siLJuBqcbl5.Count];
									num12 += (draftPoint7.X - draftPoint6.X) * (draftPoint7.Y + draftPoint6.Y);
									num13 += draftPoint6.X * draftPoint7.Y - draftPoint7.X * draftPoint6.Y;
								}
								double num15 = Math.Abs(num13) * 0.5;
								if (num12 > 0.0001 && num15 >= 300000.0 && num15 <= 2000000000.0)
								{
									double double_ = siLJuBqcbl5.Average((DraftPoint p) => p.X);
									double double_2 = siLJuBqcbl5.Average((DraftPoint p) => p.Y);
									DraftPoint MdbJuG8WJgg = new DraftPoint(double_, double_2);
									if (!source.Any((SlabElement slab) => NhWMsOGsaQl(MdbJuG8WJgg, slab.Boundary.Vertices)) && !source2.Any((SlabOpeningElement op) =>
									{
										if (NhWMsOGsaQl(MdbJuG8WJgg, op.Boundary.Vertices))
										{
											return true;
										}
										return op.Boundary.Vertices.Count >= 3 && NhWMsOGsaQl(new DraftPoint(op.Boundary.Vertices.Average((DraftPoint v) => v.X), op.Boundary.Vertices.Average((DraftPoint v) => v.Y)), siLJuBqcbl5);
									}))
									{
										list9.Add(new SlabProposal(new DraftPolygon(siLJuBqcbl5)));
									}
								}
							}
						}
						return list9;
					}
				}
				return Array.Empty<SlabProposal>();
			}
			return Array.Empty<SlabProposal>();
		}
		return Array.Empty<SlabProposal>();
	}

	public static List<UnderlayWall> HyIMs87KKdv(List<UnderlayWall> list_0, double double_0 = 180.0)
	{
		if (list_0 == null || list_0.Count < 2)
		{
			return list_0 ?? new List<UnderlayWall>();
		}
		List<UnderlayWall> list = new List<UnderlayWall>();
		bool[] array = new bool[list_0.Count];
		for (int i = 0; i < list_0.Count; i++)
		{
			if (array[i])
			{
				continue;
			}
			UnderlayWall underlayWall2 = list_0[i];
			if (underlayWall2.Polygon.Count <= 4)
			{
				if (!(underlayWall2.ThicknessMm >= 50.0) || !(underlayWall2.RawThicknessMm >= 50.0))
				{
					array[i] = true;
					continue;
				}
				DraftSegment rawCenterLine = underlayWall2.RawCenterLine;
				double length = rawCenterLine.Length;
				if (length >= 50.0)
				{
					DraftVector2 draftVector2 = rawCenterLine.Direction.Mt9lgurumdG();
					DraftVector2 draftVector22 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
					int num = -1;
					double num2 = 0.0;
					DraftSegment draftSegment = rawCenterLine;
					double num3 = underlayWall2.RawThicknessMm;
					List<DraftPoint> ireadOnlyList_ = underlayWall2.Polygon.ToList();
					for (int j = i + 1; j < list_0.Count; j++)
					{
						if (array[j])
						{
							continue;
						}
						UnderlayWall underlayWall3 = list_0[j];
						if (underlayWall3.ThicknessMm < 50.0 || underlayWall3.RawThicknessMm < 50.0)
						{
							continue;
						}
						DraftSegment rawCenterLine2 = underlayWall3.RawCenterLine;
						double length2 = rawCenterLine2.Length;
						if (length2 < 50.0)
						{
							continue;
						}
						DraftVector2 draftVector23 = rawCenterLine2.Direction.Mt9lgurumdG();
						if (Math.Abs(draftVector2.X * draftVector23.X + draftVector2.Y * draftVector23.Y) < 0.98)
						{
							continue;
						}
						DraftVector2 draftVector24 = rawCenterLine2.Start - rawCenterLine.Start;
						double num4 = Math.Abs(draftVector24.X * draftVector22.X + draftVector24.Y * draftVector22.Y);
						if (num4 > double_0)
						{
							continue;
						}
						double val = (rawCenterLine2.Start - rawCenterLine.Start).X * draftVector2.X + (rawCenterLine2.Start - rawCenterLine.Start).Y * draftVector2.Y;
						double val2 = (rawCenterLine2.End - rawCenterLine.Start).X * draftVector2.X + (rawCenterLine2.End - rawCenterLine.Start).Y * draftVector2.Y;
						double val3 = Math.Min(val, val2);
						double val4 = Math.Max(val, val2);
						double num5 = Math.Max(0.0, val3);
						double num6 = Math.Min(length, val4) - num5;
						bool flag = !(num6 >= 0.0) && Math.Abs(num6) <= 150.0 && num4 <= 40.0;
						if (!((!(num6 < 200.0) || (!(num6 <= 0.0) && num6 >= Math.Min(length, length2) * 0.35)) | flag) || !((num6 > num2) | flag))
						{
							continue;
						}
						num2 = num6;
						num = j;
						double num7 = (draftVector24.X * draftVector22.X + draftVector24.Y * draftVector22.Y) * 0.5;
						DraftPoint draftPoint2 = rawCenterLine.Start + draftVector22 * num7;
						double num8 = Math.Min(0.0, val3);
						double num9 = Math.Max(length, val4);
						DraftPoint draftPoint3 = draftPoint2 + draftVector2 * num8;
						DraftPoint draftPoint4 = draftPoint2 + draftVector2 * num9;
						draftSegment = new DraftSegment(draftPoint3, draftPoint4);
						if (num4 < 35.0)
						{
							num3 = Math.Max(underlayWall2.RawThicknessMm, underlayWall3.RawThicknessMm);
						}
						else
						{
							num3 = Math.Max(underlayWall2.RawThicknessMm, underlayWall3.RawThicknessMm);
							if (num3 >= 180.0 || !(underlayWall2.RawThicknessMm + underlayWall3.RawThicknessMm >= 180.0))
							{
								if (num3 > 250.0)
								{
									num3 = 220.0;
								}
							}
							else
							{
								num3 = 220.0;
							}
						}
						List<DraftPoint> list2 = new List<DraftPoint>();
						DraftVector2 draftVector25 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X) * (num3 * 0.5);
						list2.Add(draftPoint3 - draftVector25);
						list2.Add(draftPoint4 - draftVector25);
						list2.Add(draftPoint4 + draftVector25);
						list2.Add(draftPoint3 + draftVector25);
						ireadOnlyList_ = list2;
					}
					if (num < 0)
					{
						array[i] = true;
						list.Add(underlayWall2);
						continue;
					}
					array[i] = true;
					array[num] = true;
					list.Add(new UnderlayWall(ireadOnlyList_, draftSegment, num3, underlayWall2.LevelName, $"{underlayWall2.WallTypeName} (Gộp đôi {num3:0}mm)", num3, draftSegment));
				}
				else
				{
					array[i] = true;
				}
			}
			else
			{
				list.Add(underlayWall2);
				array[i] = true;
			}
		}
		return list;
	}

	public static List<UnderlayColumn> YqGMs5QICc6(List<UnderlayColumn> list_0)
	{
		if (list_0 == null || list_0.Count < 2)
		{
			return list_0 ?? new List<UnderlayColumn>();
		}
		int count = list_0.Count;
		List<int>[] array = new List<int>[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = new List<int>();
		}
		for (int j = 0; j < count; j++)
		{
			UnderlayColumn underlayColumn = list_0[j];
			double num = ((underlayColumn.WidthMm <= 0.0) ? 220.0 : underlayColumn.WidthMm);
			double num2 = ((underlayColumn.DepthMm <= 0.0) ? 220.0 : underlayColumn.DepthMm);
			double val = underlayColumn.Location.X - num * 0.5;
			double val2 = underlayColumn.Location.X + num * 0.5;
			double val3 = underlayColumn.Location.Y - num2 * 0.5;
			double val4 = underlayColumn.Location.Y + num2 * 0.5;
			for (int k = j + 1; k < count; k++)
			{
				UnderlayColumn underlayColumn2 = list_0[k];
				double num3 = ((underlayColumn2.WidthMm <= 0.0) ? 220.0 : underlayColumn2.WidthMm);
				double num4 = ((underlayColumn2.DepthMm <= 0.0) ? 220.0 : underlayColumn2.DepthMm);
				double val5 = underlayColumn2.Location.X - num3 * 0.5;
				double val6 = underlayColumn2.Location.X + num3 * 0.5;
				double val7 = underlayColumn2.Location.Y - num4 * 0.5;
				double val8 = underlayColumn2.Location.Y + num4 * 0.5;
				double num5 = underlayColumn.Location.ED3lgIV0hQa(underlayColumn2.Location);
				double num6 = Math.Max(0.0, Math.Min(val2, val6) - Math.Max(val, val5));
				double num7 = Math.Max(0.0, Math.Min(val4, val8) - Math.Max(val3, val7));
				if (!(num5 > 150.0) || (!(num6 < 50.0) && num7 >= 50.0 && num6 * num7 >= 0.2 * Math.Min(num * num2, num3 * num4)))
				{
					array[j].Add(k);
					array[k].Add(j);
				}
			}
		}
		bool[] array2 = new bool[count];
		List<UnderlayColumn> list = new List<UnderlayColumn>();
		for (int l = 0; l < count; l++)
		{
			if (array2[l])
			{
				continue;
			}
			List<int> list2 = new List<int>();
			Queue<int> queue = new Queue<int>();
			queue.Enqueue(l);
			array2[l] = true;
			while (queue.Count > 0)
			{
				int num8 = queue.Dequeue();
				list2.Add(num8);
				foreach (int item in array[num8])
				{
					if (!array2[item])
					{
						array2[item] = true;
						queue.Enqueue(item);
					}
				}
			}
			if (list2.Count != 1)
			{
				double num9 = double.MaxValue;
				double num10 = double.MinValue;
				double num11 = double.MaxValue;
				double num12 = double.MinValue;
				string levelName = list_0[list2[0]].LevelName;
				string columnTypeName = list_0[list2[0]].ColumnTypeName;
				double num13 = 0.0;
				foreach (int item2 in list2)
				{
					UnderlayColumn underlayColumn3 = list_0[item2];
					double num14 = ((underlayColumn3.WidthMm <= 0.0) ? 220.0 : underlayColumn3.WidthMm);
					double num15 = ((underlayColumn3.DepthMm <= 0.0) ? 220.0 : underlayColumn3.DepthMm);
					num9 = Math.Min(num9, underlayColumn3.Location.X - num14 * 0.5);
					num10 = Math.Max(num10, underlayColumn3.Location.X + num14 * 0.5);
					num11 = Math.Min(num11, underlayColumn3.Location.Y - num15 * 0.5);
					num12 = Math.Max(num12, underlayColumn3.Location.Y + num15 * 0.5);
					double num16 = num14 * num15;
					if (num16 > num13)
					{
						num13 = num16;
						columnTypeName = underlayColumn3.ColumnTypeName;
					}
				}
				double num17 = num10 - num9;
				double num18 = num12 - num11;
				double num19 = Math.Max(100.0, Math.Round(num17 / 10.0) * 10.0);
				double num20 = Math.Max(100.0, Math.Round(num18 / 10.0) * 10.0);
				DraftPoint loI0k5lg2Z3RJo5lEPGj_ = new DraftPoint((num9 + num10) * 0.5, (num11 + num12) * 0.5);
				double num21 = num19 * 0.5;
				double num22 = num20 * 0.5;
				List<DraftPoint> ireadOnlyList_ = new List<DraftPoint>
				{
					new DraftPoint(loI0k5lg2Z3RJo5lEPGj_.X - num21, loI0k5lg2Z3RJo5lEPGj_.Y - num22),
					new DraftPoint(loI0k5lg2Z3RJo5lEPGj_.X + num21, loI0k5lg2Z3RJo5lEPGj_.Y - num22),
					new DraftPoint(loI0k5lg2Z3RJo5lEPGj_.X + num21, loI0k5lg2Z3RJo5lEPGj_.Y + num22),
					new DraftPoint(loI0k5lg2Z3RJo5lEPGj_.X - num21, loI0k5lg2Z3RJo5lEPGj_.Y + num22)
				};
				double rotationDegrees = list_0[list2[0]].RotationDegrees;
				list.Add(new UnderlayColumn(loI0k5lg2Z3RJo5lEPGj_, ireadOnlyList_, num19, num20, levelName, $"{columnTypeName} (Gộp overlap {num19:0}x{num20:0})", rotationDegrees));
			}
			else
			{
				list.Add(list_0[list2[0]]);
			}
		}
		return list;
	}

	public static List<DraftSegment> v0aMsu6bcB7(List<DraftSegment> list_0, double double_0 = 250.0)
	{
		object obj;
		if (list_0 == null || list_0.Count < 2)
		{
			if (list_0 != null)
			{
				obj = list_0.ToList();
				if (obj != null)
				{
					goto IL_000f;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<DraftSegment>();
			goto IL_000f;
		}
		List<DraftSegment> list = new List<DraftSegment>(list_0);
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = i + 1; j < list.Count; j++)
			{
				DraftSegment draftSegment = list[i];
				DraftSegment draftSegment2 = list[j];
				if (!(draftSegment.Length >= 80.0) || draftSegment2.Length < 80.0)
				{
					continue;
				}
				DraftVector2 draftVector2 = draftSegment.Direction.Mt9lgurumdG();
				DraftVector2 draftVector22 = draftSegment2.Direction.Mt9lgurumdG();
				if (Math.Abs(draftVector2.X * draftVector22.X + draftVector2.Y * draftVector22.Y) < 0.98)
				{
					continue;
				}
				DraftVector2 draftVector23 = new DraftVector2(0.0 - draftVector2.Y, draftVector2.X);
				if (Math.Abs((draftSegment2.Start - draftSegment.Start).X * draftVector23.X + (draftSegment2.Start - draftSegment.Start).Y * draftVector23.Y) <= 40.0)
				{
					double val = (draftSegment2.Start - draftSegment.Start).X * draftVector2.X + (draftSegment2.Start - draftSegment.Start).Y * draftVector2.Y;
					double val2 = (draftSegment2.End - draftSegment.Start).X * draftVector2.X + (draftSegment2.End - draftSegment.Start).Y * draftVector2.Y;
					double val3 = Math.Min(val, val2);
					double val4 = Math.Max(val, val2);
					double num = Math.Min(draftSegment.Length, val4) - Math.Max(0.0, val3);
					if (!(num < 80.0) || (num < 0.0 && Math.Abs(num) <= 150.0))
					{
						DraftPoint start = draftSegment.Start;
						double num2 = Math.Min(0.0, val3);
						double num3 = Math.Max(draftSegment.Length, val4);
						list[i] = new DraftSegment(start + draftVector2 * num2, start + draftVector2 * num3);
						list[j] = new DraftSegment(new DraftPoint(0.0, 0.0), new DraftPoint(0.0, 0.0));
					}
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			for (int l = k + 1; l < list.Count; l++)
			{
				DraftSegment noge7elgqlsPUyYRUQcm_ = list[k];
				DraftSegment draftSegment_2 = list[l];
				if (!(noge7elgqlsPUyYRUQcm_.Length >= 80.0) || draftSegment_2.Length < 80.0)
				{
					continue;
				}
				DraftVector2 draftVector24 = noge7elgqlsPUyYRUQcm_.Direction.Mt9lgurumdG();
				DraftVector2 draftVector25 = draftSegment_2.Direction.Mt9lgurumdG();
				if (Math.Abs(draftVector24.X * draftVector25.Y - draftVector24.Y * draftVector25.X) < 0.2 || !nq3Ms14SdqG(noge7elgqlsPUyYRUQcm_, draftSegment_2, out var loI0k5lg2Z3RJo5lEPGj_))
				{
					continue;
				}
				bool flag = noge7elgqlsPUyYRUQcm_.Start.ED3lgIV0hQa(loI0k5lg2Z3RJo5lEPGj_) <= double_0;
				bool flag2 = noge7elgqlsPUyYRUQcm_.End.ED3lgIV0hQa(loI0k5lg2Z3RJo5lEPGj_) <= double_0;
				bool flag3 = draftSegment_2.Start.ED3lgIV0hQa(loI0k5lg2Z3RJo5lEPGj_) <= double_0;
				bool flag4 = draftSegment_2.End.ED3lgIV0hQa(loI0k5lg2Z3RJo5lEPGj_) <= double_0;
				if ((flag | flag2) && (flag3 | flag4))
				{
					DraftPoint draftPoint2 = ((!flag) ? noge7elgqlsPUyYRUQcm_.Start : loI0k5lg2Z3RJo5lEPGj_);
					DraftPoint draftPoint3 = ((!flag2) ? noge7elgqlsPUyYRUQcm_.End : loI0k5lg2Z3RJo5lEPGj_);
					DraftPoint draftPoint4 = ((!flag3) ? draftSegment_2.Start : loI0k5lg2Z3RJo5lEPGj_);
					DraftPoint draftPoint5 = ((!flag4) ? draftSegment_2.End : loI0k5lg2Z3RJo5lEPGj_);
					if (!((draftPoint3 - draftPoint2).Length < 80.0))
					{
						list[k] = new DraftSegment(draftPoint2, draftPoint3);
					}
					if ((draftPoint5 - draftPoint4).Length >= 80.0)
					{
						list[l] = new DraftSegment(draftPoint4, draftPoint5);
					}
				}
			}
		}
		for (int m = 0; m < list.Count; m++)
		{
			for (int n = 0; n < list.Count; n++)
			{
				if (m == n)
				{
					continue;
				}
				DraftSegment draftSegment3 = list[m];
				DraftSegment draftSegment4 = list[n];
				if (draftSegment3.Length < 80.0 || draftSegment4.Length < 80.0)
				{
					continue;
				}
				DraftVector2 draftVector26 = draftSegment3.Direction.Mt9lgurumdG();
				DraftVector2 other = draftSegment4.Direction.Mt9lgurumdG();
				if (!(Math.Abs(draftVector26.Cross(other)) < 0.2))
				{
					DraftPoint draftPoint6 = draftSegment4.p46lgaOtppR(draftSegment3.Start);
					if (!(draftSegment3.Start.ED3lgIV0hQa(draftPoint6) > double_0) && !draftPoint6.hGHlgybdGhL(draftSegment4.Start, 30.0) && !draftPoint6.hGHlgybdGhL(draftSegment4.End, 30.0) && (draftSegment3.End - draftPoint6).Length >= 80.0)
					{
						list[m] = new DraftSegment(draftPoint6, draftSegment3.End);
					}
					draftSegment3 = list[m];
					DraftPoint draftPoint7 = draftSegment4.p46lgaOtppR(draftSegment3.End);
					if (draftSegment3.End.ED3lgIV0hQa(draftPoint7) <= double_0 && !draftPoint7.hGHlgybdGhL(draftSegment4.Start, 30.0) && !draftPoint7.hGHlgybdGhL(draftSegment4.End, 30.0) && (draftPoint7 - draftSegment3.Start).Length >= 80.0)
					{
						list[m] = new DraftSegment(draftSegment3.Start, draftPoint7);
					}
				}
			}
		}
		return list;
		IL_000f:
		return (List<DraftSegment>)obj;
	}

	private static bool nq3Ms14SdqG(DraftSegment draftSegment_0, DraftSegment draftSegment_1, out DraftPoint draftPoint_0)
	{
		draftPoint_0 = default;
		double x = draftSegment_0.Start.X;
		double y = draftSegment_0.Start.Y;
		double x2 = draftSegment_0.End.X;
		double y2 = draftSegment_0.End.Y;
		double x3 = draftSegment_1.Start.X;
		double y3 = draftSegment_1.Start.Y;
		double x4 = draftSegment_1.End.X;
		double y4 = draftSegment_1.End.Y;
		double num = (x - x2) * (y3 - y4) - (y - y2) * (x3 - x4);
		if (Math.Abs(num) >= 1E-06)
		{
			double num2 = ((x - x3) * (y3 - y4) - (y - y3) * (x3 - x4)) / num;
			double double_ = x + num2 * (x2 - x);
			double double_2 = y + num2 * (y2 - y);
			draftPoint_0 = new DraftPoint(double_, double_2);
			return true;
		}
		return false;
	}

	private static bool lPUMs7M6f6C(DraftSegment draftSegment_0, DraftSegment draftSegment_1, double double_0, out DraftPoint draftPoint_0)
	{
		draftPoint_0 = default;
		double x = draftSegment_0.Start.X;
		double y = draftSegment_0.Start.Y;
		double x2 = draftSegment_0.End.X;
		double y2 = draftSegment_0.End.Y;
		double x3 = draftSegment_1.Start.X;
		double y3 = draftSegment_1.Start.Y;
		double x4 = draftSegment_1.End.X;
		double y4 = draftSegment_1.End.Y;
		double num = (x - x2) * (y3 - y4) - (y - y2) * (x3 - x4);
		if (Math.Abs(num) >= 1E-06)
		{
			double num2 = ((x - x3) * (y3 - y4) - (y - y3) * (x3 - x4)) / num;
			double num3 = (0.0 - ((x - x2) * (y - y3) - (y - y2) * (x - x3))) / num;
			double length = draftSegment_0.Length;
			double length2 = draftSegment_1.Length;
			double num4 = ((length <= 0.001) ? 0.1 : Math.Min(0.2, double_0 / length));
			double num5 = ((length2 <= 0.001) ? 0.1 : Math.Min(0.2, double_0 / length2));
			if (num2 < 0.0 - num4 || !(num2 <= 1.0 + num4) || !(num3 >= 0.0 - num5) || !(num3 <= 1.0 + num5))
			{
				return false;
			}
			double double_1 = x + num2 * (x2 - x);
			double double_2 = y + num2 * (y2 - y);
			draftPoint_0 = new DraftPoint(double_1, double_2);
			return true;
		}
		return false;
	}

	private static bool NhWMsOGsaQl(DraftPoint draftPoint_0, IReadOnlyList<DraftPoint> ireadOnlyList_0)
	{
		if (ireadOnlyList_0.Count >= 3)
		{
			bool flag = false;
			int num = 0;
			int index = ireadOnlyList_0.Count - 1;
			while (num < ireadOnlyList_0.Count)
			{
				if (ireadOnlyList_0[num].Y > draftPoint_0.Y != ireadOnlyList_0[index].Y > draftPoint_0.Y && draftPoint_0.X < (ireadOnlyList_0[index].X - ireadOnlyList_0[num].X) * (draftPoint_0.Y - ireadOnlyList_0[num].Y) / (ireadOnlyList_0[index].Y - ireadOnlyList_0[num].Y) + ireadOnlyList_0[num].X)
				{
					flag = !flag;
				}
				index = num++;
			}
			return flag;
		}
		return false;
	}

	private static List<DraftPoint> z38Msq71GZW(IEnumerable<DraftPoint> ienumerable_0, double double_0 = 10.0)
	{
		List<DraftPoint> list = new List<DraftPoint>();
		foreach (DraftPoint YyYJ5OFBE6q in ienumerable_0)
		{
			if (!list.Any((DraftPoint r) => r.hGHlgybdGhL(YyYJ5OFBE6q, double_0)))
			{
				list.Add(YyYJ5OFBE6q);
			}
		}
		return list;
	}

	public IDraftCommand yuAMsgoQ19t(DraftLevelId cg7MEClqRoP1PRRXRqF0_0, DraftSectionId draftSectionId_0, IEnumerable<SlabProposal> ienumerable_0)
	{
		return wk1MsEMLllc("Chấp nhận đề xuất sàn", ienumerable_0.Select((Func<SlabProposal, IDraftCommand>)((SlabProposal item) => new AddElementCommand(new SlabElement(DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_0, draftSectionId_0, item.Boundary), "Tạo sàn đề xuất"))).ToList());
	}

	public IDraftCommand dsuMsastohS(DraftDocument draftDocument_0, DraftLevelId cg7MEClqRoP1PRRXRqF0_0, DraftSectionId draftSectionId_0, IEnumerable<DraftEntityId>? columnIds = null)
	{
		HashSet<DraftEntityId> sRIJ5F0nsHV = ((columnIds != null) ? new HashSet<DraftEntityId>(columnIds) : null);
		List<DraftPoint> th2J5YK3GrS = (from item in draftDocument_0.Elements.OfType<FoundationElement>()
			where item.LevelId == cg7MEClqRoP1PRRXRqF0_0
			select item.Location).ToList();
		List<IDraftCommand> list_ = (from item in draftDocument_0.Elements.OfType<ColumnElement>().Where((ColumnElement item) =>
			{
				if (!(item.LevelId == cg7MEClqRoP1PRRXRqF0_0))
				{
					return false;
				}
				return sRIJ5F0nsHV == null || sRIJ5F0nsHV.Contains(item.Id);
			})
			where !th2J5YK3GrS.Any((DraftPoint point) => point.hGHlgybdGhL(item.Location, 1.0))
			select item).Select((Func<ColumnElement, IDraftCommand>)((ColumnElement item) => new AddElementCommand(new FoundationElement(DraftEntityId.tUjlq3yy5Z6(), cg7MEClqRoP1PRRXRqF0_0, draftSectionId_0, item.Location), "Tạo móng tự động"))).ToList();
		return wk1MsEMLllc("Tạo móng tại cột", list_);
	}

	public IDraftCommand GbgMsKpw5cC(DraftDocument draftDocument_0, IEnumerable<DraftEntityId> ienumerable_0)
	{
		DraftBoundary? draftBoundary = draftDocument_0.SiteBoundary ?? throw new InvalidOperationException("Chua co ranh dat de can.");
		double num = draftBoundary.Polygon.Vertices.Min((DraftPoint item) => item.X);
		double num2 = draftBoundary.Polygon.Vertices.Max((DraftPoint item) => item.X);
		double num3 = draftBoundary.Polygon.Vertices.Min((DraftPoint item) => item.Y);
		double num4 = draftBoundary.Polygon.Vertices.Max((DraftPoint item) => item.Y);
		List<IDraftCommand> list = new List<IDraftCommand>();
		foreach (DraftEntityId item in ienumerable_0.Distinct())
		{
			if (!draftDocument_0.boXlgCnG9Rl(item, out var yt13eglalaLmuXREb6Na_))
			{
				continue;
			}
			bool flag = false;
			bool flag2 = false;
			DraftPoint draftPoint2;
			if (!(yt13eglalaLmuXREb6Na_ is ColumnElement columnElement))
			{
				if (!(yt13eglalaLmuXREb6Na_ is FoundationElement qUqIEFlaWSHBMmuC8lt3))
				{
					if (!(yt13eglalaLmuXREb6Na_ is BeamElement beamElement))
					{
						if (!(yt13eglalaLmuXREb6Na_ is WallElement wallElement))
						{
							continue;
						}
						draftPoint2 = Mid(wallElement.CenterLine);
						flag2 = !(flag = Math.Abs(wallElement.CenterLine.End.Y - wallElement.CenterLine.Start.Y) >= Math.Abs(wallElement.CenterLine.End.X - wallElement.CenterLine.Start.X));
					}
					else
					{
						draftPoint2 = Mid(beamElement.CenterLine);
						flag2 = !(flag = Math.Abs(beamElement.CenterLine.End.Y - beamElement.CenterLine.Start.Y) >= Math.Abs(beamElement.CenterLine.End.X - beamElement.CenterLine.Start.X));
					}
				}
				else
				{
					draftPoint2 = qUqIEFlaWSHBMmuC8lt3.Location;
				}
			}
			else
			{
				draftPoint2 = columnElement.Location;
			}
			double num5 = 0.0;
			if (yt13eglalaLmuXREb6Na_.SectionProfileId.HasValue && draftDocument_0.CKklgLXWDhO(yt13eglalaLmuXREb6Na_.SectionProfileId.Value, out var pRHT0GlqVLOP9ZMEH8dQ_))
			{
				num5 = pRHT0GlqVLOP9ZMEH8dQ_.WidthMm * 0.5;
			}
			List<Tuple<double, DraftVector2>> list2 = new List<Tuple<double, DraftVector2>>();
			if (!flag2)
			{
				list2.Add(Tuple.Create(Math.Abs(draftPoint2.X - num), new DraftVector2(num + num5 - draftPoint2.X, 0.0)));
				list2.Add(Tuple.Create(Math.Abs(num2 - draftPoint2.X), new DraftVector2(num2 - num5 - draftPoint2.X, 0.0)));
			}
			if (!flag)
			{
				list2.Add(Tuple.Create(Math.Abs(draftPoint2.Y - num3), new DraftVector2(0.0, num3 + num5 - draftPoint2.Y)));
				list2.Add(Tuple.Create(Math.Abs(num4 - draftPoint2.Y), new DraftVector2(0.0, num4 - num5 - draftPoint2.Y)));
			}
			Tuple<double, DraftVector2> tuple = list2.OrderBy((Tuple<double, DraftVector2> item) => item.Item1).First();
			StructuralElement structuralElement2 = ElementEditOperations.GxpldnHXvYQ(yt13eglalaLmuXREb6Na_, tuple.Item2);
			structuralElement2 = ElementEditOperations.Wtgld98JbiQ(structuralElement2, structuralElement2.SectionProfileId, ElementAlignment.Center, structuralElement2.BaseOffsetMm, Rotation(structuralElement2), Height(structuralElement2));
			list.Add(new EditElementCommand(structuralElement2, "Căn mặt ngoài theo ranh"));
		}
		return wk1MsEMLllc("Căn cấu kiện biên theo ranh", list);
	}

	private static IDraftCommand wk1MsEMLllc(string string_0, List<IDraftCommand> list_0)
	{
		if (list_0.Count == 0)
		{
			throw new InvalidOperationException("Khong co doi tuong moi de tao.");
		}
		return new CompositeDraftCommand(string_0, list_0);
	}

	private static bool OrnMs4Gm9SB(DraftSegment draftSegment_0, DraftSegment draftSegment_1)
	{
		if (!draftSegment_0.Start.hGHlgybdGhL(draftSegment_1.Start, 1.0) || !draftSegment_0.End.hGHlgybdGhL(draftSegment_1.End, 1.0))
		{
			if (!draftSegment_0.Start.hGHlgybdGhL(draftSegment_1.End, 1.0))
			{
				return false;
			}
			return draftSegment_0.End.hGHlgybdGhL(draftSegment_1.Start, 1.0);
		}
		return true;
	}

	private static bool n2fMsoSeFTV(DraftSegment draftSegment_0, DraftSegment draftSegment_1)
	{
		if (draftSegment_0.Contains(draftSegment_1.Start, 1.0))
		{
			return draftSegment_0.Contains(draftSegment_1.End, 1.0);
		}
		return false;
	}

	private static DraftPoint Mid(DraftSegment value)
	{
		return new DraftPoint((value.Start.X + value.End.X) * 0.5, (value.Start.Y + value.End.Y) * 0.5);
	}

	private static double Rotation(object value)
	{
		if (value is ColumnElement columnElement)
		{
			return columnElement.RotationDegrees;
		}
		if (!(value is FoundationElement qUqIEFlaWSHBMmuC8lt3))
		{
			return 0.0;
		}
		return qUqIEFlaWSHBMmuC8lt3.RotationDegrees;
	}

	private static double Height(object value)
	{
		if (!(value is WallElement wallElement))
		{
			return 3600.0;
		}
		return wallElement.UnconnectedHeightMm;
	}

	internal static bool qh8rmqQSSMoT4Op31qoN()
	{
		return TZpsSKQSyhVTXwEfFILE == null;
	}
}

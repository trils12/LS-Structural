using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CanvasSpatialIndex
{
	private readonly struct l7V3mNJXxCbxeHS41jby(int int_2, int int_3) : IEquatable<l7V3mNJXxCbxeHS41jby>
	{
		[CompilerGenerated]
		private readonly int HZpJXmqPUKo = int_2;

		[CompilerGenerated]
		private readonly int fX4JXjfyviC = int_3;

		private static object EAj8DMflPuWEVsX7G6hu;

		public int X
		{
			[CompilerGenerated]
			get
			{
				return HZpJXmqPUKo;
			}
		}

		public int Y
		{
			[CompilerGenerated]
			get
			{
				return fX4JXjfyviC;
			}
		}

		public bool Equals(l7V3mNJXxCbxeHS41jby other)
		{
			if (X != other.X)
			{
				return false;
			}
			return Y == other.Y;
		}

		public override bool Equals(object? obj)
		{
			if (obj is l7V3mNJXxCbxeHS41jby other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (X * 397) ^ Y;
		}

		internal static bool WGuKnEflRjBek4o5W7UW()
		{
			return EAj8DMflPuWEVsX7G6hu == null;
		}
	}

	private readonly double KWOl4q10kVB;

	private readonly Dictionary<l7V3mNJXxCbxeHS41jby, List<CanvasPrimitive>> Lcil4gPxYwn = new Dictionary<l7V3mNJXxCbxeHS41jby, List<CanvasPrimitive>>();

	private static object h2QnWRQ0kImEUJNuSF4G;

	public CanvasSpatialIndex(double double_1 = 2000.0)
	{
		if (!(double_1 > 0.0) || double.IsNaN(double_1) || double.IsInfinity(double_1))
		{
			throw new ArgumentOutOfRangeException("cellSizeMm");
		}
		KWOl4q10kVB = double_1;
	}

	public void oTUl4uAjnyG(CanvasScene canvasScene_0)
	{
		if (canvasScene_0 != null)
		{
			Lcil4gPxYwn.Clear();
			{
				foreach (CanvasPrimitive primitive in canvasScene_0.Primitives)
				{
					foreach (l7V3mNJXxCbxeHS41jby item in xRIl47kmVL8(primitive.Bounds))
					{
						if (!Lcil4gPxYwn.TryGetValue(item, out List<CanvasPrimitive> value))
						{
							value = new List<CanvasPrimitive>();
							Lcil4gPxYwn.Add(item, value);
						}
						value.Add(primitive);
					}
				}
				return;
			}
		}
		throw new ArgumentNullException("snapshot");
	}

	public IReadOnlyList<CanvasPrimitive> D2Jl41LfoLR(DraftBounds draftBounds_0)
	{
		Dictionary<DraftEntityId, CanvasPrimitive> dictionary = new Dictionary<DraftEntityId, CanvasPrimitive>();
		foreach (l7V3mNJXxCbxeHS41jby item in xRIl47kmVL8(draftBounds_0))
		{
			if (!Lcil4gPxYwn.TryGetValue(item, out List<CanvasPrimitive> value))
			{
				continue;
			}
			foreach (CanvasPrimitive item2 in value)
			{
				if (item2.Bounds.xXhlA2yNUp5(draftBounds_0))
				{
					dictionary[item2.Id] = item2;
				}
			}
		}
		return new ReadOnlyCollection<CanvasPrimitive>(dictionary.Values.ToList());
	}

	private IEnumerable<l7V3mNJXxCbxeHS41jby> xRIl47kmVL8(DraftBounds draftBounds_0)
	{
		int num = lGMl4O3tVD6(draftBounds_0.MinX);
		int maxX = lGMl4O3tVD6(draftBounds_0.MaxX);
		int minY = lGMl4O3tVD6(draftBounds_0.MinY);
		int maxY = lGMl4O3tVD6(draftBounds_0.MaxY);
		for (int x = num; x <= maxX; x++)
		{
			for (int y = minY; y <= maxY; y++)
			{
				yield return new l7V3mNJXxCbxeHS41jby(x, y);
			}
		}
	}

	private int lGMl4O3tVD6(double double_1)
	{
		return (int)Math.Floor(double_1 / KWOl4q10kVB);
	}

	internal static bool G5TQBrQ0AGkiKMq2EA6x()
	{
		return h2QnWRQ0kImEUJNuSF4G == null;
	}
}

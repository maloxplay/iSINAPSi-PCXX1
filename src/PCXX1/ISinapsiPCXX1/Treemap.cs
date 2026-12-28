using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace ISinapsiPCXX1;

internal static class Treemap
{
	public sealed class Leaf
	{
		public SpaceNode Node;

		public RectangleF Rect;

		public int Depth;
	}

	public static List<(T item, RectangleF rect)> Squarify<T>(IList<(T item, double size)> items, RectangleF bounds)
	{
		List<(T, RectangleF)> list = new List<(T, RectangleF)>();
		List<(T, double)> list2 = (from i in items
			where i.size > 0.0
			orderby i.size descending
			select i).ToList();
		if (list2.Count == 0 || bounds.Width <= 0f || bounds.Height <= 0f)
		{
			return list;
		}
		double num = list2.Sum<(T, double)>(((T item, double size) i) => i.size);
		double scale = (double)bounds.Width * (double)bounds.Height / num;
		List<(T, double)> list3 = list2.Select<(T, double), (T, double)>(((T item, double size) i) => (item: i.item, area: i.size * scale)).ToList();
		RectangleF r = bounds;
		List<(T, double)> list4 = new List<(T, double)>();
		int num2 = 0;
		while (num2 < list3.Count)
		{
			float num3 = Math.Min(r.Width, r.Height);
			(T, double) tuple = list3[num2];
			if (list4.Count == 0 || Worst(list4, num3) >= Worst(list4.Concat(new(T, double)[1] { tuple }).ToList(), num3))
			{
				list4.Add(tuple);
				num2++;
			}
			else
			{
				r = LayoutRow(list4, r, list);
				list4.Clear();
			}
		}
		if (list4.Count > 0)
		{
			LayoutRow(list4, r, list);
		}
		return list;
	}

	private static double Worst<T>(List<(T item, double area)> row, double side)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = double.MaxValue;
		foreach (var item in row)
		{
			num += item.area;
			num2 = Math.Max(num2, item.area);
			num3 = Math.Min(num3, item.area);
		}
		if (num <= 0.0 || side <= 0.0)
		{
			return double.MaxValue;
		}
		double num4 = num * num;
		double num5 = side * side;
		return Math.Max(num5 * num2 / num4, num4 / (num5 * num3));
	}

	private static RectangleF LayoutRow<T>(List<(T item, double area)> row, RectangleF r, List<(T, RectangleF)> outp)
	{
		double num = row.Sum<(T, double)>(((T item, double area) x) => x.area);
		if (r.Width >= r.Height)
		{
			float num2 = (float)(num / (double)r.Height);
			float num3 = r.Y;
			for (int i = 0; i < row.Count; i++)
			{
				float num4 = ((i == row.Count - 1) ? (r.Bottom - num3) : ((float)(row[i].area / (double)num2)));
				outp.Add((row[i].item, new RectangleF(r.X, num3, num2, num4)));
				num3 += num4;
			}
			return new RectangleF(r.X + num2, r.Y, Math.Max(0f, r.Width - num2), r.Height);
		}
		float num5 = (float)(num / (double)r.Width);
		float num6 = r.X;
		for (int j = 0; j < row.Count; j++)
		{
			float num7 = ((j == row.Count - 1) ? (r.Right - num6) : ((float)(row[j].area / (double)num5)));
			outp.Add((row[j].item, new RectangleF(num6, r.Y, num7, num5)));
			num6 += num7;
		}
		return new RectangleF(r.X, r.Y + num5, r.Width, Math.Max(0f, r.Height - num5));
	}

	public static List<Leaf> Build(SpaceNode root, RectangleF bounds, float minSide = 3f, int maxDepth = 64, Dictionary<SpaceNode, RectangleF>? rects = null)
	{
		List<Leaf> list = new List<Leaf>();
		Recurse(root, bounds, 0, minSide, maxDepth, list, rects);
		return list;
	}

	private static void Recurse(SpaceNode n, RectangleF r, int depth, float minSide, int maxDepth, List<Leaf> leaves, Dictionary<SpaceNode, RectangleF>? rects)
	{
		if (rects != null)
		{
			rects[n] = r;
		}
		if (!n.IsDir || n.Children.Count == 0 || depth >= maxDepth || r.Width < minSide * 2f || r.Height < minSide * 2f)
		{
			if (r.Width >= 1f && r.Height >= 1f)
			{
				leaves.Add(new Leaf
				{
					Node = n,
					Rect = r,
					Depth = depth
				});
			}
			return;
		}
		RectangleF bounds = ((depth == 0) ? r : RectangleF.Inflate(r, -1f, -1f));
		foreach (var (n2, r2) in Squarify(n.Children.Select((SpaceNode c) => ((SpaceNode c, double))(c: c, c.Size)).ToList(), bounds))
		{
			Recurse(n2, r2, depth + 1, minSide, maxDepth, leaves, rects);
		}
	}

	public static Leaf? Hit(IEnumerable<Leaf> leaves, PointF p)
	{
		return leaves.LastOrDefault((Leaf l) => l.Rect.Contains(p));
	}
}

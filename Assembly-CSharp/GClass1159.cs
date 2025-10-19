using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000ABE RID: 2750
public class GClass1159<T>
{
	// Token: 0x060058BF RID: 22719 RVA: 0x001B368F File Offset: 0x001B188F
	public GClass1159(Bounds worldBounds, int maxItemsPerNode = 8, int maxDepth = 6)
	{
		this.Class797_0 = new GClass1159<T>.Class797(worldBounds, maxItemsPerNode, maxDepth, 0);
	}

	// Token: 0x060058C0 RID: 22720 RVA: 0x001B36A6 File Offset: 0x001B18A6
	public void Insert(T item, Bounds itemBounds)
	{
		this.Class797_0.Insert(item, itemBounds);
	}

	// Token: 0x060058C1 RID: 22721 RVA: 0x001B36B5 File Offset: 0x001B18B5
	public void Query(Vector3 point, List<T> result)
	{
		result.Clear();
		this.Class797_0.Query(point, result);
	}

	// Token: 0x060058C2 RID: 22722 RVA: 0x003E81E8 File Offset: 0x003E63E8
	public List<T> Query(Vector3 point)
	{
		List<T> result = new List<T>();
		this.Query(point, result);
		return result;
	}

	// Token: 0x060058C3 RID: 22723 RVA: 0x001B36CA File Offset: 0x001B18CA
	public void Query(Bounds bounds, List<T> result)
	{
		result.Clear();
		this.Class797_0.Query(bounds, result);
	}

	// Token: 0x060058C4 RID: 22724 RVA: 0x003E8204 File Offset: 0x003E6404
	public List<T> Query(Bounds bounds)
	{
		List<T> result = new List<T>();
		this.Query(bounds, result);
		return result;
	}

	// Token: 0x04004D89 RID: 19849
	[NonSerialized]
	public GClass1159<T>.Class797 Class797_0;

	// Token: 0x020026B0 RID: 9904
	public class Class797
	{
		// Token: 0x06011A4B RID: 72267 RVA: 0x002379A9 File Offset: 0x00235BA9
		public Class797(Bounds bounds, int maxItems, int maxDepth, int depth = 0)
		{
			this.Bounds = bounds;
			this.Int_0 = maxItems;
			this.Int_1 = maxDepth;
			this.Int_2 = depth;
		}

		// Token: 0x17002E18 RID: 11800
		// (get) Token: 0x06011A4C RID: 72268 RVA: 0x002379E4 File Offset: 0x00235BE4
		// (set) Token: 0x06011A4D RID: 72269 RVA: 0x002379EC File Offset: 0x00235BEC
		public GClass1159<T>.Class797[] Children { get; set; } = Array.Empty<GClass1159<T>.Class797>();

		// Token: 0x17002E19 RID: 11801
		// (get) Token: 0x06011A4E RID: 72270 RVA: 0x002379F5 File Offset: 0x00235BF5
		public Bounds Bounds { get; }

		// Token: 0x17002E1A RID: 11802
		// (get) Token: 0x06011A4F RID: 72271 RVA: 0x002379FD File Offset: 0x00235BFD
		[TupleElementNames(new string[]
		{
			"Item",
			"ItemBounds"
		})]
		public List<ValueTuple<T, Bounds>> Items { [return: TupleElementNames(new string[]
		{
			"Item",
			"ItemBounds"
		})] get; } = new List<ValueTuple<T, Bounds>>();

		// Token: 0x06011A50 RID: 72272 RVA: 0x0066C008 File Offset: 0x0066A208
		public void Insert(T item, Bounds itemBounds)
		{
			if (!this.Bounds.Intersects(itemBounds))
			{
				return;
			}
			if (this.Children.Length != 0)
			{
				GClass1159<T>.Class797[] children = this.Children;
				for (int i = 0; i < children.Length; i++)
				{
					children[i].Insert(item, itemBounds);
				}
				return;
			}
			this.Items.Add(new ValueTuple<T, Bounds>(item, itemBounds));
			if (this.Items.Count > this.Int_0 && this.Int_2 < this.Int_1)
			{
				this.method_0();
				foreach (ValueTuple<T, Bounds> valueTuple in this.Items)
				{
					T item2 = valueTuple.Item1;
					Bounds item3 = valueTuple.Item2;
					GClass1159<T>.Class797[] children = this.Children;
					for (int i = 0; i < children.Length; i++)
					{
						children[i].Insert(item2, item3);
					}
				}
				this.Items.Clear();
			}
		}

		// Token: 0x06011A51 RID: 72273 RVA: 0x0066C104 File Offset: 0x0066A304
		public void Query(Vector3 point, List<T> result)
		{
			if (!this.Bounds.Contains(point))
			{
				return;
			}
			foreach (ValueTuple<T, Bounds> valueTuple in this.Items)
			{
				T item = valueTuple.Item1;
				Bounds item2 = valueTuple.Item2;
				if (item2.Contains(point))
				{
					result.Add(item);
				}
			}
			if (this.Children.Length == 0)
			{
				return;
			}
			GClass1159<T>.Class797[] children = this.Children;
			for (int i = 0; i < children.Length; i++)
			{
				children[i].Query(point, result);
			}
		}

		// Token: 0x06011A52 RID: 72274 RVA: 0x0066C1B4 File Offset: 0x0066A3B4
		public void Query(Bounds bounds, List<T> result)
		{
			if (!this.Bounds.Intersects(bounds))
			{
				return;
			}
			foreach (ValueTuple<T, Bounds> valueTuple in this.Items)
			{
				T item = valueTuple.Item1;
				Bounds item2 = valueTuple.Item2;
				if (item2.Intersects(bounds))
				{
					result.Add(item);
				}
			}
			if (this.Children.Length != 0)
			{
				GClass1159<T>.Class797[] children = this.Children;
				for (int i = 0; i < children.Length; i++)
				{
					children[i].Query(bounds, result);
				}
			}
		}

		// Token: 0x06011A53 RID: 72275 RVA: 0x0066C260 File Offset: 0x0066A460
		public void method_0()
		{
			this.Children = new GClass1159<T>.Class797[8];
			Vector3 vector = this.Bounds.size * 0.5f;
			Vector3 center = this.Bounds.center;
			int num = 0;
			for (int i = -1; i <= 1; i += 2)
			{
				for (int j = -1; j <= 1; j += 2)
				{
					for (int k = -1; k <= 1; k += 2)
					{
						Vector3 b = new Vector3((float)i * vector.x * 0.5f, (float)j * vector.y * 0.5f, (float)k * vector.z * 0.5f);
						Bounds bounds = new Bounds(center + b, vector);
						this.Children[num++] = new GClass1159<T>.Class797(bounds, this.Int_0, this.Int_1, this.Int_2 + 1);
					}
				}
			}
		}

		// Token: 0x0400E1CF RID: 57807
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400E1D0 RID: 57808
		[NonSerialized]
		public int Int_1;

		// Token: 0x0400E1D1 RID: 57809
		[NonSerialized]
		public int Int_2;

		// Token: 0x0400E1D2 RID: 57810
		[CompilerGenerated]
		[NonSerialized]
		public GClass1159<T>.Class797[] Class797_0;

		// Token: 0x0400E1D3 RID: 57811
		[CompilerGenerated]
		[NonSerialized]
		public Bounds Bounds_0;

		// Token: 0x0400E1D4 RID: 57812
		[TupleElementNames(new string[]
		{
			"Item",
			"ItemBounds"
		})]
		[CompilerGenerated]
		[NonSerialized]
		public List<ValueTuple<T, Bounds>> List_0;
	}
}

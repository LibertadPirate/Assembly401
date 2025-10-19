using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BD7 RID: 3031
	[Serializable]
	public class BVH<T> where T : class, ISpatialItem
	{
		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06005E79 RID: 24185 RVA: 0x001B7256 File Offset: 0x001B5456
		public int NodeCount
		{
			get
			{
				return this.NodeCount_1;
			}
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06005E7A RID: 24186 RVA: 0x001B725E File Offset: 0x001B545E
		public int NodeCapacity
		{
			get
			{
				return this.NodeCapacity_1;
			}
		}

		// Token: 0x06005E7B RID: 24187 RVA: 0x003F97AC File Offset: 0x003F79AC
		public void Initialize(int capacity)
		{
			this.Root = -1;
			this.NodeCapacity_1 = capacity;
			this.NodeCount_1 = 0;
			this.Nodes = new BVH<T>.Node[this.NodeCapacity_1];
			for (int i = 0; i < this.NodeCapacity_1 - 1; i++)
			{
				this.Nodes[i].Next = i + 1;
				this.Nodes[i].Height = -1;
			}
			this.Nodes[this.NodeCapacity_1 - 1].Next = -1;
			this.Nodes[this.NodeCapacity_1 - 1].Height = -1;
			this.FreeList = 0;
			this.InCnt = 0;
		}

		// Token: 0x06005E7C RID: 24188 RVA: 0x003F9858 File Offset: 0x003F7A58
		public int Add(T obj)
		{
			int num = this.method_0();
			Bounds spatialItemBounds = obj.SpatialItemBounds;
			spatialItemBounds.Expand(0f);
			this.Nodes[num].AABB = spatialItemBounds;
			this.Nodes[num].Height = 0;
			this.Nodes[num].Object = obj;
			this.method_2(num);
			return num;
		}

		// Token: 0x06005E7D RID: 24189 RVA: 0x003F98C4 File Offset: 0x003F7AC4
		public int OverlapNoAlloc(Bounds bounds, T[] outputArray)
		{
			int num = 0;
			if (this.NodeCount_1 == 0)
			{
				return 0;
			}
			this.GrowableStack.Clear();
			this.GrowableStack.Push(this.Root);
			while (this.GrowableStack.Count > 0)
			{
				int num2 = this.GrowableStack.Pop();
				if (num2 != -1 && this.Nodes[num2].AABB.Intersects(bounds))
				{
					if (this.Nodes[num2].IsLeaf)
					{
						outputArray[num] = this.Nodes[num2].Object;
						num++;
						if (num == outputArray.Length)
						{
							return num;
						}
					}
					else
					{
						this.GrowableStack.Push(this.Nodes[num2].Child1);
						this.GrowableStack.Push(this.Nodes[num2].Child2);
					}
				}
			}
			return num;
		}

		// Token: 0x06005E7E RID: 24190 RVA: 0x001B7266 File Offset: 0x001B5466
		public IEnumerable<T> EnumerateOverlappingLeafNodes(Bounds bounds)
		{
			BVH<T>.Class838 @class = new BVH<T>.Class838(-2);
			@class.bvh_0 = this;
			@class.bounds_1 = bounds;
			return @class;
		}

		// Token: 0x06005E7F RID: 24191 RVA: 0x003F99B0 File Offset: 0x003F7BB0
		public T QueryNearest(Vector3 point, float radius)
		{
			if (this.NodeCount_1 == 0)
			{
				return default(T);
			}
			float num = -1f;
			T result = default(T);
			Bounds bounds = new Bounds(point, Vector3.one * radius);
			foreach (T t in this.EnumerateOverlappingLeafNodes(bounds))
			{
				if (t.SpatialItemBounds.Contains(point))
				{
					return t;
				}
				float num2 = t.SpatialItemBounds.SqrDistance(point);
				if (num2 < num || num < 0f)
				{
					num = num2;
					result = t;
				}
			}
			return result;
		}

		// Token: 0x06005E80 RID: 24192 RVA: 0x003F9A7C File Offset: 0x003F7C7C
		public T Query(Vector3 point)
		{
			if (this.NodeCount_1 == 0)
			{
				return default(T);
			}
			this.GrowableStack.Clear();
			this.GrowableStack.Push(this.Root);
			while (this.GrowableStack.Count > 0)
			{
				int num = this.GrowableStack.Pop();
				if (num != -1 && this.Nodes[num].AABB.Contains(point))
				{
					if (this.Nodes[num].IsLeaf)
					{
						return this.Nodes[num].Object;
					}
					this.GrowableStack.Push(this.Nodes[num].Child1);
					this.GrowableStack.Push(this.Nodes[num].Child2);
				}
			}
			return default(T);
		}

		// Token: 0x06005E81 RID: 24193 RVA: 0x003F9B5C File Offset: 0x003F7D5C
		public int method_0()
		{
			if (this.FreeList == -1)
			{
				BVH<T>.Node[] nodes = this.Nodes;
				this.NodeCapacity_1 *= 2;
				this.Nodes = new BVH<T>.Node[this.NodeCapacity_1];
				for (int i = 0; i < nodes.Length; i++)
				{
					this.Nodes[i] = nodes[i];
				}
				for (int j = this.NodeCount_1; j < this.NodeCapacity_1 - 1; j++)
				{
					this.Nodes[j].Next = j + 1;
					this.Nodes[j].Height = -1;
				}
				this.Nodes[this.NodeCapacity_1 - 1].Next = -1;
				this.Nodes[this.NodeCapacity_1 - 1].Height = -1;
				this.FreeList = this.NodeCount_1;
			}
			int freeList = this.FreeList;
			this.FreeList = this.Nodes[freeList].Next;
			this.Nodes[freeList].Parent = -1;
			this.Nodes[freeList].Child1 = -1;
			this.Nodes[freeList].Child2 = -1;
			this.Nodes[freeList].Height = 0;
			this.Nodes[freeList].Next = 0;
			this.Nodes[freeList].Object = default(T);
			this.NodeCount_1++;
			return freeList;
		}

		// Token: 0x06005E82 RID: 24194 RVA: 0x001B727D File Offset: 0x001B547D
		public void method_1(int key)
		{
			this.Nodes[key].Next = this.FreeList;
			this.Nodes[key].Height = -1;
			this.FreeList = key;
			this.NodeCount_1--;
		}

		// Token: 0x06005E83 RID: 24195 RVA: 0x003F9CD8 File Offset: 0x003F7ED8
		public void method_2(int leaf)
		{
			this.InCnt++;
			if (this.Root == -1)
			{
				this.Root = leaf;
				this.Nodes[this.Root].Parent = -1;
				return;
			}
			Bounds aabb = this.Nodes[leaf].AABB;
			int num = this.Root;
			while (!this.Nodes[num].IsLeaf)
			{
				int child = this.Nodes[num].Child1;
				int child2 = this.Nodes[num].Child2;
				float surfaceArea = this.Nodes[num].AABB.GetSurfaceArea();
				Bounds aabb2 = this.Nodes[num].AABB;
				aabb2.Encapsulate(aabb);
				float surfaceArea2 = aabb2.GetSurfaceArea();
				float num2 = 2f * surfaceArea2;
				float num3 = 2f * (surfaceArea2 - surfaceArea);
				float num4;
				if (this.Nodes[child].IsLeaf)
				{
					Bounds box = aabb;
					box.Encapsulate(this.Nodes[child].AABB);
					num4 = box.GetSurfaceArea() + num3;
				}
				else
				{
					Bounds box2 = aabb;
					box2.Encapsulate(this.Nodes[child].AABB);
					float surfaceArea3 = this.Nodes[child].AABB.GetSurfaceArea();
					num4 = box2.GetSurfaceArea() - surfaceArea3 + num3;
				}
				float num5;
				if (this.Nodes[child2].IsLeaf)
				{
					Bounds box3 = aabb;
					box3.Encapsulate(this.Nodes[child2].AABB);
					num5 = box3.GetSurfaceArea() + num3;
				}
				else
				{
					Bounds box4 = aabb;
					box4.Encapsulate(this.Nodes[child2].AABB);
					float surfaceArea4 = this.Nodes[child2].AABB.GetSurfaceArea();
					num5 = box4.GetSurfaceArea() - surfaceArea4 + num3;
				}
				if (num2 < num4 && num2 < num5)
				{
					break;
				}
				if (num4 < num5)
				{
					num = child;
				}
				else
				{
					num = child2;
				}
			}
			int num6 = num;
			int parent = this.Nodes[num6].Parent;
			int num7 = this.method_0();
			this.Nodes[num7].Parent = parent;
			this.Nodes[num7].Object = default(T);
			Bounds aabb3 = aabb;
			aabb3.Encapsulate(this.Nodes[num6].AABB);
			this.Nodes[num7].AABB = aabb3;
			this.Nodes[num7].Height = this.Nodes[num6].Height + 1;
			if (parent != -1)
			{
				if (this.Nodes[parent].Child1 == num6)
				{
					this.Nodes[parent].Child1 = num7;
				}
				else
				{
					this.Nodes[parent].Child2 = num7;
				}
				this.Nodes[num7].Child1 = num6;
				this.Nodes[num7].Child2 = leaf;
				this.Nodes[num6].Parent = num7;
				this.Nodes[leaf].Parent = num7;
			}
			else
			{
				this.Nodes[num7].Child1 = num6;
				this.Nodes[num7].Child2 = leaf;
				this.Nodes[num6].Parent = num7;
				this.Nodes[leaf].Parent = num7;
				this.Root = num7;
			}
			for (num = this.Nodes[leaf].Parent; num != -1; num = this.Nodes[num].Parent)
			{
				num = this.method_3(num);
				int child3 = this.Nodes[num].Child1;
				int child4 = this.Nodes[num].Child2;
				this.Nodes[num].Height = 1 + Mathf.Max(this.Nodes[child3].Height, this.Nodes[child4].Height);
				Bounds aabb4 = this.Nodes[child3].AABB;
				aabb4.Encapsulate(this.Nodes[child4].AABB);
				this.Nodes[num].AABB = aabb4;
			}
		}

		// Token: 0x06005E84 RID: 24196 RVA: 0x003FA140 File Offset: 0x003F8340
		public int method_3(int iA)
		{
			if (this.Nodes[iA].IsLeaf || this.Nodes[iA].Height < 2)
			{
				return iA;
			}
			int child = this.Nodes[iA].Child1;
			int child2 = this.Nodes[iA].Child2;
			int num = this.Nodes[child2].Height - this.Nodes[child].Height;
			if (num > 1)
			{
				int child3 = this.Nodes[child2].Child1;
				int child4 = this.Nodes[child2].Child2;
				this.Nodes[child2].Child1 = iA;
				this.Nodes[child2].Parent = this.Nodes[iA].Parent;
				this.Nodes[iA].Parent = child2;
				if (this.Nodes[child2].Parent != -1)
				{
					if (this.Nodes[this.Nodes[child2].Parent].Child1 == iA)
					{
						this.Nodes[this.Nodes[child2].Parent].Child1 = child2;
					}
					else
					{
						this.Nodes[this.Nodes[child2].Parent].Child2 = child2;
					}
				}
				else
				{
					this.Root = child2;
				}
				if (this.Nodes[child3].Height > this.Nodes[child4].Height)
				{
					this.Nodes[child2].Child2 = child3;
					this.Nodes[iA].Child2 = child4;
					this.Nodes[child4].Parent = iA;
					Bounds aabb = this.Nodes[child].AABB;
					aabb.Encapsulate(this.Nodes[child4].AABB);
					this.Nodes[iA].AABB = aabb;
					aabb = this.Nodes[iA].AABB;
					aabb.Encapsulate(this.Nodes[child3].AABB);
					this.Nodes[child2].AABB = aabb;
					this.Nodes[iA].Height = 1 + Mathf.Max(this.Nodes[child].Height, this.Nodes[child4].Height);
					this.Nodes[child2].Height = 1 + Mathf.Max(this.Nodes[iA].Height, this.Nodes[child3].Height);
				}
				else
				{
					this.Nodes[child2].Child2 = child4;
					this.Nodes[iA].Child2 = child3;
					this.Nodes[child3].Parent = iA;
					Bounds aabb2 = this.Nodes[child].AABB;
					aabb2.Encapsulate(this.Nodes[child3].AABB);
					this.Nodes[iA].AABB = aabb2;
					aabb2 = this.Nodes[iA].AABB;
					aabb2.Encapsulate(this.Nodes[child4].AABB);
					this.Nodes[child2].AABB = aabb2;
					this.Nodes[iA].Height = 1 + Mathf.Max(this.Nodes[child].Height, this.Nodes[child3].Height);
					this.Nodes[child2].Height = 1 + Mathf.Max(this.Nodes[iA].Height, this.Nodes[child4].Height);
				}
				return child2;
			}
			if (num < -1)
			{
				int child5 = this.Nodes[child].Child1;
				int child6 = this.Nodes[child].Child2;
				this.Nodes[child].Child1 = iA;
				this.Nodes[child].Parent = this.Nodes[iA].Parent;
				this.Nodes[iA].Parent = child;
				if (this.Nodes[child].Parent != -1)
				{
					if (this.Nodes[this.Nodes[child].Parent].Child1 == iA)
					{
						this.Nodes[this.Nodes[child].Parent].Child1 = child;
					}
					else
					{
						this.Nodes[this.Nodes[child].Parent].Child2 = child;
					}
				}
				else
				{
					this.Root = child;
				}
				if (this.Nodes[child5].Height > this.Nodes[child6].Height)
				{
					this.Nodes[child].Child2 = child5;
					this.Nodes[iA].Child1 = child6;
					this.Nodes[child6].Parent = iA;
					Bounds aabb3 = this.Nodes[child2].AABB;
					aabb3.Encapsulate(this.Nodes[child6].AABB);
					this.Nodes[iA].AABB = aabb3;
					aabb3 = this.Nodes[iA].AABB;
					aabb3.Encapsulate(this.Nodes[child5].AABB);
					this.Nodes[child].AABB = aabb3;
					this.Nodes[iA].Height = 1 + Mathf.Max(this.Nodes[child2].Height, this.Nodes[child6].Height);
					this.Nodes[child].Height = 1 + Mathf.Max(this.Nodes[iA].Height, this.Nodes[child5].Height);
				}
				else
				{
					this.Nodes[child].Child2 = child6;
					this.Nodes[iA].Child1 = child5;
					this.Nodes[child5].Parent = iA;
					Bounds aabb4 = this.Nodes[child2].AABB;
					aabb4.Encapsulate(this.Nodes[child5].AABB);
					this.Nodes[iA].AABB = aabb4;
					aabb4 = this.Nodes[iA].AABB;
					aabb4.Encapsulate(this.Nodes[child6].AABB);
					this.Nodes[child].AABB = aabb4;
					this.Nodes[iA].Height = 1 + Mathf.Max(this.Nodes[child2].Height, this.Nodes[child5].Height);
					this.Nodes[child].Height = 1 + Mathf.Max(this.Nodes[iA].Height, this.Nodes[child6].Height);
				}
				return child;
			}
			return iA;
		}

		// Token: 0x06005E85 RID: 24197 RVA: 0x003FA8C4 File Offset: 0x003F8AC4
		public int method_4(int nodeId)
		{
			if (this.Nodes[nodeId].IsLeaf)
			{
				return 0;
			}
			int a = this.method_4(this.Nodes[nodeId].Child1);
			int b = this.method_4(this.Nodes[nodeId].Child2);
			return 1 + Mathf.Max(a, b);
		}

		// Token: 0x06005E86 RID: 24198 RVA: 0x003FA920 File Offset: 0x003F8B20
		public void method_5(int index)
		{
			if (index == -1)
			{
				return;
			}
			int child = this.Nodes[index].Child1;
			int child2 = this.Nodes[index].Child2;
			if (this.Nodes[index].IsLeaf)
			{
				return;
			}
			this.method_5(child);
			this.method_5(child2);
		}

		// Token: 0x06005E87 RID: 24199 RVA: 0x003FA978 File Offset: 0x003F8B78
		public void method_6(int index)
		{
			if (index == -1)
			{
				return;
			}
			int child = this.Nodes[index].Child1;
			int child2 = this.Nodes[index].Child2;
			if (this.Nodes[index].IsLeaf)
			{
				return;
			}
			int height = this.Nodes[child].Height;
			int height2 = this.Nodes[child2].Height;
			Mathf.Max(height, height2);
			Bounds aabb = this.Nodes[child].AABB;
			aabb.Encapsulate(this.Nodes[child2].AABB);
			this.method_6(child);
			this.method_6(child2);
		}

		// Token: 0x04005384 RID: 21380
		[NonSerialized]
		public const int EMPTY = -1;

		// Token: 0x04005385 RID: 21381
		[NonSerialized]
		public const float MARGIN = 0f;

		// Token: 0x04005386 RID: 21382
		[NonSerialized]
		public int Root = -1;

		// Token: 0x04005387 RID: 21383
		[NonSerialized]
		public BVH<T>.Node[] Nodes;

		// Token: 0x04005388 RID: 21384
		[NonSerialized]
		public int NodeCount_1;

		// Token: 0x04005389 RID: 21385
		[NonSerialized]
		public int NodeCapacity_1;

		// Token: 0x0400538A RID: 21386
		[NonSerialized]
		public int FreeList;

		// Token: 0x0400538B RID: 21387
		[NonSerialized]
		public int InCnt;

		// Token: 0x0400538C RID: 21388
		[NonSerialized]
		public Stack<int> GrowableStack = new Stack<int>(256);

		// Token: 0x020026F1 RID: 9969
		[Serializable]
		public struct Node
		{
			// Token: 0x17002E35 RID: 11829
			// (get) Token: 0x06011AF8 RID: 72440 RVA: 0x00238112 File Offset: 0x00236312
			public bool IsLeaf
			{
				get
				{
					return this.Child1 == -1;
				}
			}

			// Token: 0x0400E2A0 RID: 58016
			public int Child1;

			// Token: 0x0400E2A1 RID: 58017
			public int Child2;

			// Token: 0x0400E2A2 RID: 58018
			public int Height;

			// Token: 0x0400E2A3 RID: 58019
			public int Parent;

			// Token: 0x0400E2A4 RID: 58020
			public int Next;

			// Token: 0x0400E2A5 RID: 58021
			public Bounds AABB;

			// Token: 0x0400E2A6 RID: 58022
			public T Object;
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200189E RID: 6302
public class GClass3094<T> : IEnumerable<!0>, IEnumerable
{
	// Token: 0x0600C545 RID: 50501 RVA: 0x001FA3C1 File Offset: 0x001F85C1
	public GClass3094(int capacity) : this(capacity, new T[0])
	{
	}

	// Token: 0x0600C546 RID: 50502 RVA: 0x0054BF44 File Offset: 0x0054A144
	public GClass3094(int capacity, T[] items)
	{
		if (capacity < 1)
		{
			throw new ArgumentException("Circular buffer cannot have negative or zero capacity.", "capacity");
		}
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (items.Length > capacity)
		{
			throw new ArgumentException("Too many items to fit circular buffer", "items");
		}
		this.Gparam_0 = new T[capacity];
		Array.Copy(items, this.Gparam_0, items.Length);
		this.Int_2 = items.Length;
		this.Int_0 = 0;
		this.Int_1 = ((this.Int_2 == capacity) ? 0 : this.Int_2);
	}

	// Token: 0x17001F6A RID: 8042
	// (get) Token: 0x0600C547 RID: 50503 RVA: 0x001FA3D0 File Offset: 0x001F85D0
	public int Capacity
	{
		get
		{
			return this.Gparam_0.Length;
		}
	}

	// Token: 0x17001F6B RID: 8043
	// (get) Token: 0x0600C548 RID: 50504 RVA: 0x001FA3DA File Offset: 0x001F85DA
	public bool IsFull
	{
		get
		{
			return this.Size == this.Capacity;
		}
	}

	// Token: 0x17001F6C RID: 8044
	// (get) Token: 0x0600C549 RID: 50505 RVA: 0x001FA3EA File Offset: 0x001F85EA
	public bool IsEmpty
	{
		get
		{
			return this.Size == 0;
		}
	}

	// Token: 0x17001F6D RID: 8045
	// (get) Token: 0x0600C54A RID: 50506 RVA: 0x001FA3F5 File Offset: 0x001F85F5
	public int Size
	{
		get
		{
			return this.Int_2;
		}
	}

	// Token: 0x0600C54B RID: 50507 RVA: 0x001FA3FD File Offset: 0x001F85FD
	public T Front()
	{
		this.method_0("Cannot access an empty buffer.");
		return this.Gparam_0[this.Int_0];
	}

	// Token: 0x0600C54C RID: 50508 RVA: 0x001FA41B File Offset: 0x001F861B
	public T Back()
	{
		this.method_0("Cannot access an empty buffer.");
		return this.Gparam_0[((this.Int_1 != 0) ? this.Int_1 : this.Capacity) - 1];
	}

	// Token: 0x17001F6E RID: 8046
	public T this[int index]
	{
		get
		{
			if (this.IsEmpty)
			{
				throw new IndexOutOfRangeException(string.Format("Cannot access index {0}. Buffer is empty", index));
			}
			if (index >= this.Int_2)
			{
				throw new IndexOutOfRangeException(string.Format("Cannot access index {0}. Buffer size is {1}", index, this.Int_2));
			}
			int num = this.method_3(index);
			return this.Gparam_0[num];
		}
		set
		{
			if (this.IsEmpty)
			{
				throw new IndexOutOfRangeException(string.Format("Cannot access index {0}. Buffer is empty", index));
			}
			if (index >= this.Int_2)
			{
				throw new IndexOutOfRangeException(string.Format("Cannot access index {0}. Buffer size is {1}", index, this.Int_2));
			}
			int num = this.method_3(index);
			this.Gparam_0[num] = value;
		}
	}

	// Token: 0x0600C54F RID: 50511 RVA: 0x0054C0AC File Offset: 0x0054A2AC
	public void PushBack(T item)
	{
		if (this.IsFull)
		{
			this.Gparam_0[this.Int_1] = item;
			this.method_1(ref this.Int_1);
			this.Int_0 = this.Int_1;
			return;
		}
		this.Gparam_0[this.Int_1] = item;
		this.method_1(ref this.Int_1);
		this.Int_2++;
	}

	// Token: 0x0600C550 RID: 50512 RVA: 0x0054C118 File Offset: 0x0054A318
	public void PushFront(T item)
	{
		if (this.IsFull)
		{
			this.method_2(ref this.Int_0);
			this.Int_1 = this.Int_0;
			this.Gparam_0[this.Int_0] = item;
			return;
		}
		this.method_2(ref this.Int_0);
		this.Gparam_0[this.Int_0] = item;
		this.Int_2++;
	}

	// Token: 0x0600C551 RID: 50513 RVA: 0x0054C184 File Offset: 0x0054A384
	public void PopBack()
	{
		this.method_0("Cannot take elements from an empty buffer.");
		this.method_2(ref this.Int_1);
		this.Gparam_0[this.Int_1] = default(T);
		this.Int_2--;
	}

	// Token: 0x0600C552 RID: 50514 RVA: 0x0054C1D0 File Offset: 0x0054A3D0
	public void PopFront()
	{
		this.method_0("Cannot take elements from an empty buffer.");
		this.Gparam_0[this.Int_0] = default(T);
		this.method_1(ref this.Int_0);
		this.Int_2--;
	}

	// Token: 0x0600C553 RID: 50515 RVA: 0x001FA44B File Offset: 0x001F864B
	public void Clear()
	{
		this.Int_0 = 0;
		this.Int_1 = 0;
		this.Int_2 = 0;
		Array.Clear(this.Gparam_0, 0, this.Gparam_0.Length);
	}

	// Token: 0x0600C554 RID: 50516 RVA: 0x0054C21C File Offset: 0x0054A41C
	public T[] ToArray()
	{
		T[] array = new T[this.Size];
		int num = 0;
		foreach (ArraySegment<T> arraySegment in this.ToArraySegments())
		{
			Array.Copy(arraySegment.Array, arraySegment.Offset, array, num, arraySegment.Count);
			num += arraySegment.Count;
		}
		return array;
	}

	// Token: 0x0600C555 RID: 50517 RVA: 0x001FA476 File Offset: 0x001F8676
	public IList<ArraySegment<T>> ToArraySegments()
	{
		return new ArraySegment<T>[]
		{
			this.method_4(),
			this.method_5()
		};
	}

	// Token: 0x0600C556 RID: 50518 RVA: 0x001FA498 File Offset: 0x001F8698
	public IEnumerator<T> GetEnumerator()
	{
		GClass3094<T>.Class2271 @class = new GClass3094<T>.Class2271(0);
		@class.gclass3094_0 = this;
		return @class;
	}

	// Token: 0x0600C557 RID: 50519 RVA: 0x001FA4A7 File Offset: 0x001F86A7
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x0600C558 RID: 50520 RVA: 0x001FA4AF File Offset: 0x001F86AF
	public void method_0(string message = "Cannot access an empty buffer.")
	{
		if (this.IsEmpty)
		{
			throw new InvalidOperationException(message);
		}
	}

	// Token: 0x0600C559 RID: 50521 RVA: 0x0054C298 File Offset: 0x0054A498
	public void method_1(ref int index)
	{
		int num = index + 1;
		index = num;
		if (num == this.Capacity)
		{
			index = 0;
		}
	}

	// Token: 0x0600C55A RID: 50522 RVA: 0x001FA4C0 File Offset: 0x001F86C0
	public void method_2(ref int index)
	{
		if (index == 0)
		{
			index = this.Capacity;
		}
		index--;
	}

	// Token: 0x0600C55B RID: 50523 RVA: 0x001FA4D4 File Offset: 0x001F86D4
	public int method_3(int index)
	{
		return this.Int_0 + ((index < this.Capacity - this.Int_0) ? index : (index - this.Capacity));
	}

	// Token: 0x0600C55C RID: 50524 RVA: 0x0054C2BC File Offset: 0x0054A4BC
	public ArraySegment<T> method_4()
	{
		if (this.IsEmpty)
		{
			return new ArraySegment<T>(new T[0]);
		}
		if (this.Int_0 < this.Int_1)
		{
			return new ArraySegment<T>(this.Gparam_0, this.Int_0, this.Int_1 - this.Int_0);
		}
		return new ArraySegment<T>(this.Gparam_0, this.Int_0, this.Gparam_0.Length - this.Int_0);
	}

	// Token: 0x0600C55D RID: 50525 RVA: 0x0054C32C File Offset: 0x0054A52C
	public ArraySegment<T> method_5()
	{
		if (this.IsEmpty)
		{
			return new ArraySegment<T>(new T[0]);
		}
		if (this.Int_0 < this.Int_1)
		{
			return new ArraySegment<T>(this.Gparam_0, this.Int_1, 0);
		}
		return new ArraySegment<T>(this.Gparam_0, 0, this.Int_1);
	}

	// Token: 0x04009B79 RID: 39801
	[NonSerialized]
	public T[] Gparam_0;

	// Token: 0x04009B7A RID: 39802
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009B7B RID: 39803
	[NonSerialized]
	public int Int_1;

	// Token: 0x04009B7C RID: 39804
	[NonSerialized]
	public int Int_2;
}

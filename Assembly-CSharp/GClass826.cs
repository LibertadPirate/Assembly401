using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.ObjectPool;
using UnityEngine;

// Token: 0x02000697 RID: 1687
public class GClass826<T> : IDisposable
{
	// Token: 0x17000930 RID: 2352
	// (get) Token: 0x060037ED RID: 14317 RVA: 0x0019C039 File Offset: 0x0019A239
	// (set) Token: 0x060037EE RID: 14318 RVA: 0x0019C041 File Offset: 0x0019A241
	public int Size { get; set; }

	// Token: 0x17000931 RID: 2353
	// (get) Token: 0x060037EF RID: 14319 RVA: 0x0019C04A File Offset: 0x0019A24A
	public int ReservedSize
	{
		get
		{
			return this.Gparam_0.Length;
		}
	}

	// Token: 0x060037F0 RID: 14320 RVA: 0x0019C054 File Offset: 0x0019A254
	public GClass826(int length)
	{
		this.Gparam_0 = new T[length];
		this.Int_0 = 0;
		this.Int_1 = 0;
		this.Size = 0;
	}

	// Token: 0x060037F1 RID: 14321 RVA: 0x0019C07D File Offset: 0x0019A27D
	public GClass826(ObjectPool<T[]> pool)
	{
		this.ObjectPool_0 = pool;
		this.Gparam_0 = pool.Get();
		this.Int_0 = 0;
		this.Int_1 = 0;
		this.Size = 0;
	}

	// Token: 0x060037F2 RID: 14322 RVA: 0x0034BD64 File Offset: 0x00349F64
	public GClass826(IList<T> list) : this(list.Count)
	{
		for (int i = 0; i < list.Count; i++)
		{
			this.Gparam_0[i] = list[i];
		}
		this.Int_1 = list.Count;
		this.Size = list.Count;
	}

	// Token: 0x060037F3 RID: 14323 RVA: 0x0019C0AD File Offset: 0x0019A2AD
	public virtual void Dispose()
	{
		ObjectPool<T[]> objectPool_ = this.ObjectPool_0;
		this.ObjectPool_0 = null;
		if (objectPool_ != null)
		{
			objectPool_.Return(this.Gparam_0);
		}
		this.Gparam_0 = null;
	}

	// Token: 0x060037F4 RID: 14324 RVA: 0x0034BDBC File Offset: 0x00349FBC
	public virtual void Enqueue(T packet)
	{
		if (this.Size == this.Gparam_0.Length)
		{
			Debug.LogError("Can't enqueue data");
			throw new OutOfMemoryException("Can't enqueue data");
		}
		this.Gparam_0[this.Int_1] = packet;
		this.Int_1 = (this.Int_1 + 1) % this.Gparam_0.Length;
		int size = this.Size;
		this.Size = size + 1;
	}

	// Token: 0x060037F5 RID: 14325 RVA: 0x0034BE28 File Offset: 0x0034A028
	public virtual T Dequeue()
	{
		if (this.Size == 0)
		{
			throw new InvalidOperationException();
		}
		T result = this.Gparam_0[this.Int_0];
		this.Gparam_0[this.Int_0] = default(T);
		this.Int_0 = (this.Int_0 + 1) % this.Gparam_0.Length;
		int size = this.Size;
		this.Size = size - 1;
		return result;
	}

	// Token: 0x060037F6 RID: 14326 RVA: 0x0019C0D4 File Offset: 0x0019A2D4
	public T Peek()
	{
		if (this.Size == 0)
		{
			throw new InvalidOperationException();
		}
		return this.Gparam_0[this.Int_0];
	}

	// Token: 0x060037F7 RID: 14327 RVA: 0x0019C0F5 File Offset: 0x0019A2F5
	public T PeekBack()
	{
		if (this.Size == 0)
		{
			throw new InvalidOperationException();
		}
		return this.Gparam_0[(this.Int_1 - 1 + this.Gparam_0.Length) % this.Gparam_0.Length];
	}

	// Token: 0x060037F8 RID: 14328 RVA: 0x0019C12A File Offset: 0x0019A32A
	public bool TryPeekBack(out T value)
	{
		if (this.Size > 0)
		{
			value = this.Gparam_0[(this.Int_1 - 1 + this.Gparam_0.Length) % this.Gparam_0.Length];
			return true;
		}
		value = default(T);
		return false;
	}

	// Token: 0x060037F9 RID: 14329 RVA: 0x0034BE98 File Offset: 0x0034A098
	public virtual void RemoveValues(int count)
	{
		if (count > this.Size)
		{
			throw new IndexOutOfRangeException();
		}
		if (this.Int_0 < this.Int_1)
		{
			Array.Clear(this.Gparam_0, this.Int_0, count);
		}
		else if (this.Int_0 + count <= this.Gparam_0.Length)
		{
			Array.Clear(this.Gparam_0, this.Int_0, count);
		}
		else
		{
			int num = this.Gparam_0.Length - this.Int_0;
			Array.Clear(this.Gparam_0, this.Int_0, num);
			Array.Clear(this.Gparam_0, 0, count - num);
		}
		this.Int_0 = (this.Int_0 + count) % this.Gparam_0.Length;
		this.Size -= count;
	}

	// Token: 0x060037FA RID: 14330 RVA: 0x0034BF54 File Offset: 0x0034A154
	public virtual void Clear()
	{
		if (this.Int_0 < this.Int_1)
		{
			Array.Clear(this.Gparam_0, this.Int_0, this.Size);
		}
		else
		{
			Array.Clear(this.Gparam_0, this.Int_0, this.Gparam_0.Length - this.Int_0);
			Array.Clear(this.Gparam_0, 0, this.Int_1);
		}
		this.Int_0 = 0;
		this.Int_1 = 0;
		this.Size = 0;
	}

	// Token: 0x17000932 RID: 2354
	public T this[int index]
	{
		get
		{
			if (index >= this.Size)
			{
				throw new IndexOutOfRangeException();
			}
			return this.Gparam_0[(this.Int_0 + index) % this.Gparam_0.Length];
		}
		set
		{
			if (index >= this.Size)
			{
				throw new IndexOutOfRangeException();
			}
			this.Gparam_0[(this.Int_0 + index) % this.Gparam_0.Length] = value;
		}
	}

	// Token: 0x04002C2F RID: 11311
	[NonSerialized]
	public ObjectPool<T[]> ObjectPool_0;

	// Token: 0x04002C30 RID: 11312
	[NonSerialized]
	public T[] Gparam_0;

	// Token: 0x04002C31 RID: 11313
	[NonSerialized]
	public int Int_0;

	// Token: 0x04002C32 RID: 11314
	[NonSerialized]
	public int Int_1;

	// Token: 0x04002C33 RID: 11315
	[CompilerGenerated]
	[NonSerialized]
	public int Int_2;
}

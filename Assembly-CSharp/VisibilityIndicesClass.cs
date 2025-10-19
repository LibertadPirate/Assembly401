using System;
using System.Runtime.CompilerServices;

// Token: 0x02000BC7 RID: 3015
public class VisibilityIndicesClass<T>
{
	// Token: 0x17000D7D RID: 3453
	public T this[int idx]
	{
		get
		{
			return this.Buffer[idx];
		}
		set
		{
			this.Buffer[idx] = value;
		}
	}

	// Token: 0x06005DFA RID: 24058 RVA: 0x001B6D0A File Offset: 0x001B4F0A
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T Dequeue()
	{
		this.Count--;
		return this.Buffer[this.Count];
	}

	// Token: 0x06005DFB RID: 24059 RVA: 0x001B6D31 File Offset: 0x001B4F31
	public VisibilityIndicesClass(int cap)
	{
		this.Buffer = new T[cap];
	}

	// Token: 0x06005DFC RID: 24060 RVA: 0x001B6D45 File Offset: 0x001B4F45
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Add(T val)
	{
		this.Buffer[this.Count] = val;
		this.Count++;
	}

	// Token: 0x06005DFD RID: 24061 RVA: 0x001B6D6D File Offset: 0x001B4F6D
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Clear()
	{
		this.Count = 0;
	}

	// Token: 0x06005DFE RID: 24062 RVA: 0x003F6D1C File Offset: 0x003F4F1C
	public T[] Clone()
	{
		if (this.Count == 0)
		{
			return Array.Empty<T>();
		}
		T[] array = new T[this.Count];
		for (int i = 0; i < this.Count; i++)
		{
			array[i] = this.Buffer[i];
		}
		return array;
	}

	// Token: 0x04005344 RID: 21316
	public T[] Buffer;

	// Token: 0x04005345 RID: 21317
	public volatile int Count;

	// Token: 0x04005346 RID: 21318
	public static readonly VisibilityIndicesClass<T> Empty = new VisibilityIndicesClass<T>(0);
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000CB2 RID: 3250
public class GClass1300<T>
{
	// Token: 0x060064CF RID: 25807 RVA: 0x0041FE34 File Offset: 0x0041E034
	public GClass1300(Func<T> objectGenerator, int initialCapacity)
	{
		this.Func_0 = objectGenerator;
		for (int i = 0; i < initialCapacity; i++)
		{
			this.Stack_0.Push(objectGenerator());
		}
	}

	// Token: 0x060064D0 RID: 25808 RVA: 0x001BB405 File Offset: 0x001B9605
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T Get()
	{
		if (this.Stack_0.Count <= 0)
		{
			return this.Func_0();
		}
		return this.Stack_0.Pop();
	}

	// Token: 0x060064D1 RID: 25809 RVA: 0x001BB42C File Offset: 0x001B962C
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Return(T item)
	{
		this.Stack_0.Push(item);
	}

	// Token: 0x17000E25 RID: 3621
	// (get) Token: 0x060064D2 RID: 25810 RVA: 0x001BB43A File Offset: 0x001B963A
	public int Count
	{
		get
		{
			return this.Stack_0.Count;
		}
	}

	// Token: 0x04005924 RID: 22820
	[NonSerialized]
	public Stack<T> Stack_0 = new Stack<T>();

	// Token: 0x04005925 RID: 22821
	[NonSerialized]
	public Func<T> Func_0;
}

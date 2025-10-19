using System;
using System.Collections.Generic;

// Token: 0x020006A0 RID: 1696
public class GClass835<T> : IDisposable
{
	// Token: 0x0600381E RID: 14366 RVA: 0x0034C2E8 File Offset: 0x0034A4E8
	public GClass835(int size, Func<T> constructor, Action<T> onReturnInPool = null, Action<T> destructor = null)
	{
		this.Queue_0 = new Queue<T>(size);
		this.Func_0 = constructor;
		this.Action_0 = onReturnInPool;
		this.Action_1 = destructor;
		for (int i = 0; i < size; i++)
		{
			T item = this.Func_0();
			this.Queue_0.Enqueue(item);
		}
	}

	// Token: 0x0600381F RID: 14367 RVA: 0x0034C344 File Offset: 0x0034A544
	public T Withdraw()
	{
		T result;
		if (this.Queue_0.Count > 0)
		{
			result = this.Queue_0.Dequeue();
		}
		else
		{
			result = this.Func_0();
		}
		return result;
	}

	// Token: 0x06003820 RID: 14368 RVA: 0x0019C36F File Offset: 0x0019A56F
	public void Return(T t)
	{
		Action<T> action_ = this.Action_0;
		if (action_ != null)
		{
			action_(t);
		}
		this.Queue_0.Enqueue(t);
	}

	// Token: 0x06003821 RID: 14369 RVA: 0x0034C37C File Offset: 0x0034A57C
	public void Dispose()
	{
		if (this.Action_1 != null)
		{
			foreach (T obj in this.Queue_0)
			{
				this.Action_1(obj);
			}
		}
		this.Queue_0.Clear();
	}

	// Token: 0x04002C49 RID: 11337
	[NonSerialized]
	public Queue<T> Queue_0;

	// Token: 0x04002C4A RID: 11338
	[NonSerialized]
	public Func<T> Func_0;

	// Token: 0x04002C4B RID: 11339
	[NonSerialized]
	public Action<T> Action_0;

	// Token: 0x04002C4C RID: 11340
	[NonSerialized]
	public Action<T> Action_1;
}

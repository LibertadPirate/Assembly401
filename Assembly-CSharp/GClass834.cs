using System;
using System.Collections.Generic;

// Token: 0x0200069F RID: 1695
public class GClass834<T>
{
	// Token: 0x0600381B RID: 14363 RVA: 0x0034C278 File Offset: 0x0034A478
	public GClass834(int size, int listSize = 0)
	{
		this.Queue_0 = new Queue<List<T>>(size);
		for (int i = 0; i < size; i++)
		{
			List<T> item = new List<T>(listSize);
			this.Queue_0.Enqueue(item);
		}
	}

	// Token: 0x0600381C RID: 14364 RVA: 0x0034C2B8 File Offset: 0x0034A4B8
	public List<T> Withdraw()
	{
		List<T> result;
		if (this.Queue_0.Count > 0)
		{
			result = this.Queue_0.Dequeue();
		}
		else
		{
			result = new List<T>();
		}
		return result;
	}

	// Token: 0x0600381D RID: 14365 RVA: 0x0019C35B File Offset: 0x0019A55B
	public void Return(List<T> list)
	{
		list.Clear();
		this.Queue_0.Enqueue(list);
	}

	// Token: 0x04002C48 RID: 11336
	[NonSerialized]
	public Queue<List<T>> Queue_0;
}

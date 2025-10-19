using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006A1 RID: 1697
public class GClass836
{
	// Token: 0x1700093C RID: 2364
	// (get) Token: 0x06003822 RID: 14370 RVA: 0x0019C38F File Offset: 0x0019A58F
	public float Sum
	{
		get
		{
			return this.Float_0;
		}
	}

	// Token: 0x06003823 RID: 14371 RVA: 0x0019C397 File Offset: 0x0019A597
	public GClass836(int capacity = 0)
	{
		this.Queue_0 = new Queue<float>(capacity);
	}

	// Token: 0x06003824 RID: 14372 RVA: 0x0019C3AB File Offset: 0x0019A5AB
	public void Enqueue(float value)
	{
		this.Queue_0.Enqueue(value);
		this.Float_0 += value;
	}

	// Token: 0x06003825 RID: 14373 RVA: 0x0034C3E8 File Offset: 0x0034A5E8
	public float Dequeue()
	{
		float num = this.Queue_0.Dequeue();
		this.Float_0 -= num;
		return num;
	}

	// Token: 0x06003826 RID: 14374 RVA: 0x0034C410 File Offset: 0x0034A610
	public void DequeueCount(int count)
	{
		if (this.Queue_0.Count < count)
		{
			Debug.LogErrorFormat("Dequeuing '{0}' more than exists {1}", new object[]
			{
				count,
				this.Queue_0.Count
			});
		}
		if (this.Queue_0.Count <= count)
		{
			this.Queue_0.Clear();
			return;
		}
		while (count-- > 0)
		{
			this.Dequeue();
		}
	}

	// Token: 0x04002C4D RID: 11341
	[NonSerialized]
	public Queue<float> Queue_0;

	// Token: 0x04002C4E RID: 11342
	[NonSerialized]
	public float Float_0;
}

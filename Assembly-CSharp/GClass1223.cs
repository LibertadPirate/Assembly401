using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000BC8 RID: 3016
public class GClass1223<T>
{
	// Token: 0x06005E00 RID: 24064 RVA: 0x003F6D70 File Offset: 0x003F4F70
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Enqueue(T val)
	{
		Queue<T> queue_ = this.Queue_0;
		lock (queue_)
		{
			this.Queue_0.Enqueue(val);
		}
	}

	// Token: 0x06005E01 RID: 24065 RVA: 0x003F6DB8 File Offset: 0x003F4FB8
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Clear()
	{
		Queue<T> queue_ = this.Queue_0;
		lock (queue_)
		{
			this.Queue_0.Clear();
		}
	}

	// Token: 0x06005E02 RID: 24066 RVA: 0x003F6E00 File Offset: 0x003F5000
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public T Dequeue()
	{
		Queue<T> queue_ = this.Queue_0;
		T result;
		lock (queue_)
		{
			result = this.Queue_0.Dequeue();
		}
		return result;
	}

	// Token: 0x04005347 RID: 21319
	[NonSerialized]
	public Queue<T> Queue_0 = new Queue<T>();
}

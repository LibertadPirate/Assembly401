using System;
using UnityEngine;

// Token: 0x02000838 RID: 2104
public class GClass944<T> where T : class, new()
{
	// Token: 0x06004456 RID: 17494 RVA: 0x0037C6C8 File Offset: 0x0037A8C8
	public GClass944(int poolSize, int increasePoolStep)
	{
		this.Int_0 = increasePoolStep;
		this.Gparam_0 = new T[poolSize];
		for (int i = 0; i < this.Gparam_0.Length; i++)
		{
			this.Gparam_0[i] = Activator.CreateInstance<T>();
		}
	}

	// Token: 0x06004457 RID: 17495 RVA: 0x0037C714 File Offset: 0x0037A914
	public T GetObject()
	{
		for (int i = 0; i < this.Gparam_0.Length; i++)
		{
			if (this.Gparam_0[i] != null)
			{
				T result = this.Gparam_0[i];
				this.Gparam_0[i] = default(T);
				return result;
			}
		}
		this.method_0(this.Gparam_0.Length + 1);
		T result2 = this.Gparam_0[this.Gparam_0.Length - 1];
		this.Gparam_0[this.Gparam_0.Length - 1] = default(T);
		return result2;
	}

	// Token: 0x06004458 RID: 17496 RVA: 0x0037C7AC File Offset: 0x0037A9AC
	public void PutObject(T item)
	{
		for (int i = 0; i < this.Gparam_0.Length; i++)
		{
			if (this.Gparam_0[i] == null)
			{
				this.Gparam_0[i] = item;
				return;
			}
		}
	}

	// Token: 0x06004459 RID: 17497 RVA: 0x0037C7F0 File Offset: 0x0037A9F0
	public void method_0(int volume)
	{
		if (volume <= this.Gparam_0.Length)
		{
			return;
		}
		int num = this.Gparam_0.Length;
		T[] gparam_ = this.Gparam_0;
		this.Gparam_0 = new T[Mathf.Max(this.Gparam_0.Length + this.Int_0, volume)];
		for (int i = 0; i < gparam_.Length; i++)
		{
			this.Gparam_0[i] = gparam_[i];
		}
		for (int j = num; j < this.Gparam_0.Length; j++)
		{
			this.Gparam_0[j] = Activator.CreateInstance<T>();
		}
	}

	// Token: 0x04003815 RID: 14357
	[NonSerialized]
	public int Int_0;

	// Token: 0x04003816 RID: 14358
	[NonSerialized]
	public T[] Gparam_0;

	// Token: 0x04003817 RID: 14359
	[NonSerialized]
	public int Int_1;
}

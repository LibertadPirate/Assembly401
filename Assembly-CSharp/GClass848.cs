using System;

// Token: 0x020006AF RID: 1711
public class GClass848<T>
{
	// Token: 0x06003898 RID: 14488 RVA: 0x0019C737 File Offset: 0x0019A937
	public GClass848(Func<T> updateFunc)
	{
		this.Func_0 = updateFunc;
	}

	// Token: 0x17000946 RID: 2374
	// (get) Token: 0x06003899 RID: 14489 RVA: 0x0019C746 File Offset: 0x0019A946
	public virtual T Value
	{
		get
		{
			return this.Func_0();
		}
	}

	// Token: 0x0600389A RID: 14490 RVA: 0x0019C753 File Offset: 0x0019A953
	public static implicit operator T(GClass848<T> compute)
	{
		return compute.Value;
	}

	// Token: 0x0600389B RID: 14491 RVA: 0x0019C75B File Offset: 0x0019A95B
	public virtual void SetDirty()
	{
	}

	// Token: 0x0600389C RID: 14492 RVA: 0x0019C75D File Offset: 0x0019A95D
	public void Dispose()
	{
		this.Func_0 = null;
	}

	// Token: 0x04002C74 RID: 11380
	[NonSerialized]
	public Func<T> Func_0;
}

using System;

// Token: 0x020006AE RID: 1710
public class GClass849<T> : GClass848<T>
{
	// Token: 0x06003893 RID: 14483 RVA: 0x0019C6E6 File Offset: 0x0019A8E6
	public GClass849(Func<T> updateFunc) : base(updateFunc)
	{
		this.Bool_0 = true;
	}

	// Token: 0x17000944 RID: 2372
	// (get) Token: 0x06003894 RID: 14484 RVA: 0x0019C6F6 File Offset: 0x0019A8F6
	public override T Value
	{
		get
		{
			if (this.Bool_0)
			{
				this.Gparam_0 = this.Func_0();
				this.Bool_0 = false;
			}
			return this.Gparam_0;
		}
	}

	// Token: 0x17000945 RID: 2373
	// (get) Token: 0x06003895 RID: 14485 RVA: 0x0019C71E File Offset: 0x0019A91E
	public bool IsDirty
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x06003896 RID: 14486 RVA: 0x0019C726 File Offset: 0x0019A926
	public override void SetDirty()
	{
		this.Bool_0 = true;
	}

	// Token: 0x06003897 RID: 14487 RVA: 0x0019C72F File Offset: 0x0019A92F
	public static implicit operator T(GClass849<T> deferred)
	{
		return deferred.Value;
	}

	// Token: 0x04002C72 RID: 11378
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04002C73 RID: 11379
	[NonSerialized]
	public T Gparam_0;
}

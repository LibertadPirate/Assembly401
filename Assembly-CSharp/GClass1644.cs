using System;

// Token: 0x02000EA8 RID: 3752
public abstract class GClass1644<T> : GClass1642<T>
{
	// Token: 0x060073E4 RID: 29668 RVA: 0x004520C4 File Offset: 0x004502C4
	public void Disconnect()
	{
		for (int i = 0; i < this.Action_0.Length; i++)
		{
			this.Action_0[i]();
		}
		this.Action_0 = null;
	}

	// Token: 0x060073E5 RID: 29669 RVA: 0x001C5D1C File Offset: 0x001C3F1C
	public void method_3(params Action[] subscriptions)
	{
		this.Action_0 = subscriptions;
	}

	// Token: 0x060073E6 RID: 29670 RVA: 0x001C5D25 File Offset: 0x001C3F25
	public override Action Bind(Action<T> handler)
	{
		if (!base.HasHandlers)
		{
			this.Connect();
		}
		return base.Bind(handler);
	}

	// Token: 0x060073E7 RID: 29671 RVA: 0x001C5D3C File Offset: 0x001C3F3C
	public override Action BindWithoutValue(IHandler handler)
	{
		if (!base.HasHandlers)
		{
			this.Connect();
		}
		return base.BindWithoutValue(handler);
	}

	// Token: 0x060073E8 RID: 29672 RVA: 0x001C5D53 File Offset: 0x001C3F53
	public override void Unbind(Action<T> handler)
	{
		base.Unbind(handler);
		if (!base.HasHandlers)
		{
			this.Disconnect();
		}
	}

	// Token: 0x060073E9 RID: 29673
	public abstract void Connect();

	// Token: 0x060073EA RID: 29674 RVA: 0x001C5D6A File Offset: 0x001C3F6A
	public GClass1644() : base(null)
	{
	}

	// Token: 0x040063E6 RID: 25574
	[NonSerialized]
	public Action[] Action_0;
}

using System;
using Diz.Binding;

// Token: 0x02000EA9 RID: 3753
public class GClass1645<T, U> : GClass1644<U>, IHandler
{
	// Token: 0x060073EB RID: 29675 RVA: 0x001C5D73 File Offset: 0x001C3F73
	public GClass1645(IBindable<T> b1, Func<T, U> projection)
	{
		this.Ibindable_0 = b1;
		this.Func_0 = projection;
		this.Gparam_0 = projection(b1.Value);
	}

	// Token: 0x060073EC RID: 29676 RVA: 0x001C5D9B File Offset: 0x001C3F9B
	public void CheckChanges()
	{
		base.method_0(this.Func_0(this.Ibindable_0.Value));
	}

	// Token: 0x060073ED RID: 29677 RVA: 0x001C5DB9 File Offset: 0x001C3FB9
	public override void Connect()
	{
		base.method_3(new Action[]
		{
			this.Ibindable_0.BindWithoutValue(this)
		});
	}

	// Token: 0x040063E7 RID: 25575
	[NonSerialized]
	public IBindable<T> Ibindable_0;

	// Token: 0x040063E8 RID: 25576
	[NonSerialized]
	public Func<T, U> Func_0;
}

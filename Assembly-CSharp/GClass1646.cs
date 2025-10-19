using System;
using Diz.Binding;

// Token: 0x02000EAA RID: 3754
public class GClass1646<T, U, V> : GClass1644<V>, IHandler
{
	// Token: 0x060073EE RID: 29678 RVA: 0x001C5DD6 File Offset: 0x001C3FD6
	public GClass1646(IBindable<T> b1, IBindable<U> b2, Func<T, U, V> projection)
	{
		this.Ibindable_0 = b1;
		this.Ibindable_1 = b2;
		this.Func_0 = projection;
		this.Gparam_0 = projection(b1.Value, b2.Value);
	}

	// Token: 0x060073EF RID: 29679 RVA: 0x001C5E0B File Offset: 0x001C400B
	public void CheckChanges()
	{
		base.method_0(this.Func_0(this.Ibindable_0.Value, this.Ibindable_1.Value));
	}

	// Token: 0x060073F0 RID: 29680 RVA: 0x001C5E34 File Offset: 0x001C4034
	public override void Connect()
	{
		base.method_3(new Action[]
		{
			this.Ibindable_0.BindWithoutValue(this),
			this.Ibindable_1.BindWithoutValue(this)
		});
	}

	// Token: 0x040063E9 RID: 25577
	[NonSerialized]
	public IBindable<T> Ibindable_0;

	// Token: 0x040063EA RID: 25578
	[NonSerialized]
	public IBindable<U> Ibindable_1;

	// Token: 0x040063EB RID: 25579
	[NonSerialized]
	public Func<T, U, V> Func_0;
}

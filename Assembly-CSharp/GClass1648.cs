using System;
using Diz.Binding;

// Token: 0x02000EAC RID: 3756
public class GClass1648<T, U, V, W, X> : GClass1644<X>, IHandler
{
	// Token: 0x060073F4 RID: 29684 RVA: 0x00452148 File Offset: 0x00450348
	public GClass1648(IBindable<T> b1, IBindable<U> b2, IBindable<V> b3, IBindable<W> b4, Func<T, U, V, W, X> projection)
	{
		this.Ibindable_0 = b1;
		this.Ibindable_1 = b2;
		this.Ibindable_2 = b3;
		this.Ibindable_3 = b4;
		this.Func_0 = projection;
		this.Gparam_0 = projection(b1.Value, b2.Value, b3.Value, b4.Value);
	}

	// Token: 0x060073F5 RID: 29685 RVA: 0x001C5ECF File Offset: 0x001C40CF
	public void CheckChanges()
	{
		base.method_0(this.Func_0(this.Ibindable_0.Value, this.Ibindable_1.Value, this.Ibindable_2.Value, this.Ibindable_3.Value));
	}

	// Token: 0x060073F6 RID: 29686 RVA: 0x004521A8 File Offset: 0x004503A8
	public override void Connect()
	{
		base.method_3(new Action[]
		{
			this.Ibindable_0.BindWithoutValue(this),
			this.Ibindable_1.BindWithoutValue(this),
			this.Ibindable_2.BindWithoutValue(this),
			this.Ibindable_3.BindWithoutValue(this)
		});
	}

	// Token: 0x040063F0 RID: 25584
	[NonSerialized]
	public IBindable<T> Ibindable_0;

	// Token: 0x040063F1 RID: 25585
	[NonSerialized]
	public IBindable<U> Ibindable_1;

	// Token: 0x040063F2 RID: 25586
	[NonSerialized]
	public IBindable<V> Ibindable_2;

	// Token: 0x040063F3 RID: 25587
	[NonSerialized]
	public IBindable<W> Ibindable_3;

	// Token: 0x040063F4 RID: 25588
	[NonSerialized]
	public Func<T, U, V, W, X> Func_0;
}

using System;
using Diz.Binding;

// Token: 0x02000EAF RID: 3759
public class GClass1651<T, U, V, W, X, Y, Z, T7> : GClass1644<T7>, IHandler
{
	// Token: 0x060073FD RID: 29693 RVA: 0x0045247C File Offset: 0x0045067C
	public GClass1651(IBindable<T> b1, IBindable<U> b2, IBindable<V> b3, IBindable<W> b4, IBindable<X> b5, IBindable<Y> b6, IBindable<Z> b7, Func<T, U, V, W, X, Y, Z, T7> projection)
	{
		this.Ibindable_0 = b1;
		this.Ibindable_1 = b2;
		this.Ibindable_2 = b3;
		this.Ibindable_3 = b4;
		this.Ibindable_4 = b5;
		this.Ibindable_5 = b6;
		this.Ibindable_6 = b7;
		this.Func_0 = projection;
		this.Gparam_0 = projection(b1.Value, b2.Value, b3.Value, b4.Value, b5.Value, b6.Value, b7.Value);
	}

	// Token: 0x060073FE RID: 29694 RVA: 0x00452508 File Offset: 0x00450708
	public void CheckChanges()
	{
		base.method_0(this.Func_0(this.Ibindable_0.Value, this.Ibindable_1.Value, this.Ibindable_2.Value, this.Ibindable_3.Value, this.Ibindable_4.Value, this.Ibindable_5.Value, this.Ibindable_6.Value));
	}

	// Token: 0x060073FF RID: 29695 RVA: 0x00452574 File Offset: 0x00450774
	public override void Connect()
	{
		base.method_3(new Action[]
		{
			this.Ibindable_0.BindWithoutValue(this),
			this.Ibindable_1.BindWithoutValue(this),
			this.Ibindable_2.BindWithoutValue(this),
			this.Ibindable_3.BindWithoutValue(this),
			this.Ibindable_4.BindWithoutValue(this),
			this.Ibindable_5.BindWithoutValue(this),
			this.Ibindable_6.BindWithoutValue(this)
		});
	}

	// Token: 0x04006402 RID: 25602
	[NonSerialized]
	public IBindable<T> Ibindable_0;

	// Token: 0x04006403 RID: 25603
	[NonSerialized]
	public IBindable<U> Ibindable_1;

	// Token: 0x04006404 RID: 25604
	[NonSerialized]
	public IBindable<V> Ibindable_2;

	// Token: 0x04006405 RID: 25605
	[NonSerialized]
	public IBindable<W> Ibindable_3;

	// Token: 0x04006406 RID: 25606
	[NonSerialized]
	public IBindable<X> Ibindable_4;

	// Token: 0x04006407 RID: 25607
	[NonSerialized]
	public IBindable<Y> Ibindable_5;

	// Token: 0x04006408 RID: 25608
	[NonSerialized]
	public IBindable<Z> Ibindable_6;

	// Token: 0x04006409 RID: 25609
	[NonSerialized]
	public Func<T, U, V, W, X, Y, Z, T7> Func_0;
}

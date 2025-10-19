using System;
using Diz.Binding;

// Token: 0x02000EB1 RID: 3761
public class GClass1653<T, U, V, W, X, Y, Z, T7, T8, T9> : GClass1644<T9>, IHandler
{
	// Token: 0x06007403 RID: 29699 RVA: 0x004527A0 File Offset: 0x004509A0
	public GClass1653(IBindable<T> b1, IBindable<U> b2, IBindable<V> b3, IBindable<W> b4, IBindable<X> b5, IBindable<Y> b6, IBindable<Z> b7, IBindable<T7> b8, IBindable<T8> b9, Func<T, U, V, W, X, Y, Z, T7, T8, T9> projection)
	{
		this.Ibindable_0 = b1;
		this.Ibindable_1 = b2;
		this.Ibindable_2 = b3;
		this.Ibindable_3 = b4;
		this.Ibindable_4 = b5;
		this.Ibindable_5 = b6;
		this.Ibindable_6 = b7;
		this.Ibindable_7 = b8;
		this.Ibindable_8 = b9;
		this.Func_0 = projection;
		this.Gparam_0 = projection(b1.Value, b2.Value, b3.Value, b4.Value, b5.Value, b6.Value, b7.Value, b8.Value, b9.Value);
	}

	// Token: 0x06007404 RID: 29700 RVA: 0x0045284C File Offset: 0x00450A4C
	public void CheckChanges()
	{
		base.method_0(this.Func_0(this.Ibindable_0.Value, this.Ibindable_1.Value, this.Ibindable_2.Value, this.Ibindable_3.Value, this.Ibindable_4.Value, this.Ibindable_5.Value, this.Ibindable_6.Value, this.Ibindable_7.Value, this.Ibindable_8.Value));
	}

	// Token: 0x06007405 RID: 29701 RVA: 0x004528D0 File Offset: 0x00450AD0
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
			this.Ibindable_6.BindWithoutValue(this),
			this.Ibindable_7.BindWithoutValue(this),
			this.Ibindable_8.BindWithoutValue(this)
		});
	}

	// Token: 0x04006413 RID: 25619
	[NonSerialized]
	public IBindable<T> Ibindable_0;

	// Token: 0x04006414 RID: 25620
	[NonSerialized]
	public IBindable<U> Ibindable_1;

	// Token: 0x04006415 RID: 25621
	[NonSerialized]
	public IBindable<V> Ibindable_2;

	// Token: 0x04006416 RID: 25622
	[NonSerialized]
	public IBindable<W> Ibindable_3;

	// Token: 0x04006417 RID: 25623
	[NonSerialized]
	public IBindable<X> Ibindable_4;

	// Token: 0x04006418 RID: 25624
	[NonSerialized]
	public IBindable<Y> Ibindable_5;

	// Token: 0x04006419 RID: 25625
	[NonSerialized]
	public IBindable<Z> Ibindable_6;

	// Token: 0x0400641A RID: 25626
	[NonSerialized]
	public IBindable<T7> Ibindable_7;

	// Token: 0x0400641B RID: 25627
	[NonSerialized]
	public IBindable<T8> Ibindable_8;

	// Token: 0x0400641C RID: 25628
	[NonSerialized]
	public Func<T, U, V, W, X, Y, Z, T7, T8, T9> Func_0;
}

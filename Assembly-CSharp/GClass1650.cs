using System;
using Diz.Binding;

// Token: 0x02000EAE RID: 3758
public class GClass1650<T, U, V, W, X, Y, Z> : GClass1644<Z>, IHandler
{
	// Token: 0x060073FA RID: 29690 RVA: 0x0045232C File Offset: 0x0045052C
	public GClass1650(IBindable<T> b1, IBindable<U> b2, IBindable<V> b3, IBindable<W> b4, IBindable<X> b5, IBindable<Y> b6, Func<T, U, V, W, X, Y, Z> projection)
	{
		this.Ibindable_0 = b1;
		this.Ibindable_1 = b2;
		this.Ibindable_2 = b3;
		this.Ibindable_3 = b4;
		this.Ibindable_4 = b5;
		this.Ibindable_5 = b6;
		this.Func_0 = projection;
		this.Gparam_0 = projection(b1.Value, b2.Value, b3.Value, b4.Value, b5.Value, b6.Value);
	}

	// Token: 0x060073FB RID: 29691 RVA: 0x004523A8 File Offset: 0x004505A8
	public void CheckChanges()
	{
		base.method_0(this.Func_0(this.Ibindable_0.Value, this.Ibindable_1.Value, this.Ibindable_2.Value, this.Ibindable_3.Value, this.Ibindable_4.Value, this.Ibindable_5.Value));
	}

	// Token: 0x060073FC RID: 29692 RVA: 0x00452408 File Offset: 0x00450608
	public override void Connect()
	{
		base.method_3(new Action[]
		{
			this.Ibindable_0.BindWithoutValue(this),
			this.Ibindable_1.BindWithoutValue(this),
			this.Ibindable_2.BindWithoutValue(this),
			this.Ibindable_3.BindWithoutValue(this),
			this.Ibindable_4.BindWithoutValue(this),
			this.Ibindable_5.BindWithoutValue(this)
		});
	}

	// Token: 0x040063FB RID: 25595
	[NonSerialized]
	public IBindable<T> Ibindable_0;

	// Token: 0x040063FC RID: 25596
	[NonSerialized]
	public IBindable<U> Ibindable_1;

	// Token: 0x040063FD RID: 25597
	[NonSerialized]
	public IBindable<V> Ibindable_2;

	// Token: 0x040063FE RID: 25598
	[NonSerialized]
	public IBindable<W> Ibindable_3;

	// Token: 0x040063FF RID: 25599
	[NonSerialized]
	public IBindable<X> Ibindable_4;

	// Token: 0x04006400 RID: 25600
	[NonSerialized]
	public IBindable<Y> Ibindable_5;

	// Token: 0x04006401 RID: 25601
	[NonSerialized]
	public Func<T, U, V, W, X, Y, Z> Func_0;
}

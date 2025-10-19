using System;
using Diz.Binding;

// Token: 0x02000EAD RID: 3757
public class GClass1649<T, U, V, W, X, Y> : GClass1644<Y>, IHandler
{
	// Token: 0x060073F7 RID: 29687 RVA: 0x00452200 File Offset: 0x00450400
	public GClass1649(IBindable<T> b1, IBindable<U> b2, IBindable<V> b3, IBindable<W> b4, IBindable<X> b5, Func<T, U, V, W, X, Y> projection)
	{
		this.Ibindable_0 = b1;
		this.Ibindable_1 = b2;
		this.Ibindable_2 = b3;
		this.Ibindable_3 = b4;
		this.Ibindable_4 = b5;
		this.Func_0 = projection;
		this.Gparam_0 = projection(b1.Value, b2.Value, b3.Value, b4.Value, b5.Value);
	}

	// Token: 0x060073F8 RID: 29688 RVA: 0x00452270 File Offset: 0x00450470
	public void CheckChanges()
	{
		base.method_0(this.Func_0(this.Ibindable_0.Value, this.Ibindable_1.Value, this.Ibindable_2.Value, this.Ibindable_3.Value, this.Ibindable_4.Value));
	}

	// Token: 0x060073F9 RID: 29689 RVA: 0x004522C8 File Offset: 0x004504C8
	public override void Connect()
	{
		base.method_3(new Action[]
		{
			this.Ibindable_0.BindWithoutValue(this),
			this.Ibindable_1.BindWithoutValue(this),
			this.Ibindable_2.BindWithoutValue(this),
			this.Ibindable_3.BindWithoutValue(this),
			this.Ibindable_4.BindWithoutValue(this)
		});
	}

	// Token: 0x040063F5 RID: 25589
	[NonSerialized]
	public IBindable<T> Ibindable_0;

	// Token: 0x040063F6 RID: 25590
	[NonSerialized]
	public IBindable<U> Ibindable_1;

	// Token: 0x040063F7 RID: 25591
	[NonSerialized]
	public IBindable<V> Ibindable_2;

	// Token: 0x040063F8 RID: 25592
	[NonSerialized]
	public IBindable<W> Ibindable_3;

	// Token: 0x040063F9 RID: 25593
	[NonSerialized]
	public IBindable<X> Ibindable_4;

	// Token: 0x040063FA RID: 25594
	[NonSerialized]
	public Func<T, U, V, W, X, Y> Func_0;
}

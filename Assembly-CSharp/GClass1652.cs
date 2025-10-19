using System;
using Diz.Binding;

// Token: 0x02000EB0 RID: 3760
public class GClass1652<T, U, V, W, X, Y, Z, T7, T8> : GClass1644<T8>, IHandler
{
	// Token: 0x06007400 RID: 29696 RVA: 0x004525F8 File Offset: 0x004507F8
	public GClass1652(IBindable<T> b1, IBindable<U> b2, IBindable<V> b3, IBindable<W> b4, IBindable<X> b5, IBindable<Y> b6, IBindable<Z> b7, IBindable<T7> b8, Func<T, U, V, W, X, Y, Z, T7, T8> projection)
	{
		this.Ibindable_0 = b1;
		this.Ibindable_1 = b2;
		this.Ibindable_2 = b3;
		this.Ibindable_3 = b4;
		this.Ibindable_4 = b5;
		this.Ibindable_5 = b6;
		this.Ibindable_6 = b7;
		this.Ibindable_7 = b8;
		this.Func_0 = projection;
		this.Gparam_0 = projection(b1.Value, b2.Value, b3.Value, b4.Value, b5.Value, b6.Value, b7.Value, b8.Value);
	}

	// Token: 0x06007401 RID: 29697 RVA: 0x00452694 File Offset: 0x00450894
	public void CheckChanges()
	{
		base.method_0(this.Func_0(this.Ibindable_0.Value, this.Ibindable_1.Value, this.Ibindable_2.Value, this.Ibindable_3.Value, this.Ibindable_4.Value, this.Ibindable_5.Value, this.Ibindable_6.Value, this.Ibindable_7.Value));
	}

	// Token: 0x06007402 RID: 29698 RVA: 0x0045270C File Offset: 0x0045090C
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
			this.Ibindable_7.BindWithoutValue(this)
		});
	}

	// Token: 0x0400640A RID: 25610
	[NonSerialized]
	public IBindable<T> Ibindable_0;

	// Token: 0x0400640B RID: 25611
	[NonSerialized]
	public IBindable<U> Ibindable_1;

	// Token: 0x0400640C RID: 25612
	[NonSerialized]
	public IBindable<V> Ibindable_2;

	// Token: 0x0400640D RID: 25613
	[NonSerialized]
	public IBindable<W> Ibindable_3;

	// Token: 0x0400640E RID: 25614
	[NonSerialized]
	public IBindable<X> Ibindable_4;

	// Token: 0x0400640F RID: 25615
	[NonSerialized]
	public IBindable<Y> Ibindable_5;

	// Token: 0x04006410 RID: 25616
	[NonSerialized]
	public IBindable<Z> Ibindable_6;

	// Token: 0x04006411 RID: 25617
	[NonSerialized]
	public IBindable<T7> Ibindable_7;

	// Token: 0x04006412 RID: 25618
	[NonSerialized]
	public Func<T, U, V, W, X, Y, Z, T7, T8> Func_0;
}

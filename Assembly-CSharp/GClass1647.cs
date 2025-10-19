using System;
using Diz.Binding;

// Token: 0x02000EAB RID: 3755
public class GClass1647<T, U, V, W> : GClass1644<W>, IHandler
{
	// Token: 0x060073F1 RID: 29681 RVA: 0x004520F8 File Offset: 0x004502F8
	public GClass1647(IBindable<T> b1, IBindable<U> b2, IBindable<V> b3, Func<T, U, V, W> projection)
	{
		this.Ibindable_0 = b1;
		this.Ibindable_1 = b2;
		this.Ibindable_2 = b3;
		this.Func_0 = projection;
		this.Gparam_0 = projection(b1.Value, b2.Value, b3.Value);
	}

	// Token: 0x060073F2 RID: 29682 RVA: 0x001C5E60 File Offset: 0x001C4060
	public void CheckChanges()
	{
		base.method_0(this.Func_0(this.Ibindable_0.Value, this.Ibindable_1.Value, this.Ibindable_2.Value));
	}

	// Token: 0x060073F3 RID: 29683 RVA: 0x001C5E94 File Offset: 0x001C4094
	public override void Connect()
	{
		base.method_3(new Action[]
		{
			this.Ibindable_0.BindWithoutValue(this),
			this.Ibindable_1.BindWithoutValue(this),
			this.Ibindable_2.BindWithoutValue(this)
		});
	}

	// Token: 0x040063EC RID: 25580
	[NonSerialized]
	public IBindable<T> Ibindable_0;

	// Token: 0x040063ED RID: 25581
	[NonSerialized]
	public IBindable<U> Ibindable_1;

	// Token: 0x040063EE RID: 25582
	[NonSerialized]
	public IBindable<V> Ibindable_2;

	// Token: 0x040063EF RID: 25583
	[NonSerialized]
	public Func<T, U, V, W> Func_0;
}

using System;

namespace Diz.Binding
{
	// Token: 0x02000EA4 RID: 3748
	public interface IBindable<out T>
	{
		// Token: 0x060073C4 RID: 29636
		Action Bind(Action<T> handler);

		// Token: 0x060073C5 RID: 29637
		Action Subscribe(Action<T> handler);

		// Token: 0x060073C6 RID: 29638
		Action BindWithoutValue(IHandler handler);

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x060073C7 RID: 29639
		T Value { get; }
	}
}

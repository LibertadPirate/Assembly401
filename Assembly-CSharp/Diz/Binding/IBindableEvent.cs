using System;

namespace Diz.Binding
{
	// Token: 0x02000E9B RID: 3739
	public interface IBindableEvent
	{
		// Token: 0x06007363 RID: 29539
		Action Subscribe(Action handler);

		// Token: 0x06007364 RID: 29540
		Action Bind(Action handler);
	}
}

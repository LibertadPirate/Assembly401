using System;

// Token: 0x02000E9C RID: 3740
public interface GInterface152<T>
{
	// Token: 0x06007365 RID: 29541
	Action Subscribe(Action<T> handler);

	// Token: 0x06007366 RID: 29542
	Action Bind(Action<T> handler, T defaultValue);
}

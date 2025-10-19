using System;

namespace EFT
{
	// Token: 0x02000FD4 RID: 4052
	public interface ISerializer<T>
	{
		// Token: 0x06007DA2 RID: 32162
		T Deserialize();

		// Token: 0x06007DA3 RID: 32163
		object Serialize(T t);
	}
}

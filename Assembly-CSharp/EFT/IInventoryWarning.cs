using System;

namespace EFT
{
	// Token: 0x0200125D RID: 4701
	public interface IInventoryWarning
	{
		// Token: 0x17001670 RID: 5744
		// (get) Token: 0x06009524 RID: 38180
		int ErrorCode { get; }

		// Token: 0x06009525 RID: 38181
		bool TryGetMessage(out string header, out string description);
	}
}

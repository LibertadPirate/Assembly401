using System;
using Newtonsoft.Json;

namespace Bsg.GameSettings
{
	// Token: 0x02000A24 RID: 2596
	[JsonConverter(typeof(GClass1091))]
	public interface IGameSetting
	{
		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x0600542B RID: 21547
		string Key { get; }

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x0600542C RID: 21548
		// (set) Token: 0x0600542D RID: 21549
		bool IsAvailableToEdit { get; set; }

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x0600542E RID: 21550
		// (set) Token: 0x0600542F RID: 21551
		object ObjectValue { get; set; }

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06005430 RID: 21552
		Type ObjectType { get; }

		// Token: 0x06005431 RID: 21553
		bool HasSameValue(IGameSetting other);

		// Token: 0x06005432 RID: 21554
		void TakeValueFrom(IGameSetting other);

		// Token: 0x06005433 RID: 21555
		void ForceApply();
	}
}

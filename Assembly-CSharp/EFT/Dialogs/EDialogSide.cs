using System;
using Newtonsoft.Json;

namespace EFT.Dialogs
{
	// Token: 0x02001C2E RID: 7214
	[JsonConverter(typeof(GClass1866<EDialogSide>))]
	public enum EDialogSide
	{
		// Token: 0x0400A74A RID: 42826
		Player,
		// Token: 0x0400A74B RID: 42827
		Npc
	}
}

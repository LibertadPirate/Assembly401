using System;
using Newtonsoft.Json;

namespace EFT.Dialogs
{
	// Token: 0x02001C1C RID: 7196
	[Serializable]
	public class TraderDialogsBackendDTO
	{
		// Token: 0x0400A713 RID: 42771
		[JsonProperty("elements")]
		public GClass3601[] Elements;
	}
}

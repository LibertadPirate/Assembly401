using System;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x02001272 RID: 4722
	[Serializable]
	public class UnpackInfo
	{
		// Token: 0x0600967D RID: 38525 RVA: 0x001DBFA2 File Offset: 0x001DA1A2
		public UnpackInfo(string id)
		{
			this.Id = id;
		}

		// Token: 0x04007C03 RID: 31747
		[JsonProperty("id")]
		public string Id;
	}
}

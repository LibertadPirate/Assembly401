using System;
using Newtonsoft.Json;

// Token: 0x02001C6B RID: 7275
public interface GInterface464 : GInterface463
{
	// Token: 0x1700263B RID: 9787
	// (get) Token: 0x0600DC6B RID: 56427
	// (set) Token: 0x0600DC6C RID: 56428
	[JsonIgnore]
	bool IsUpdated { get; set; }

	// Token: 0x0600DC6D RID: 56429
	void Serialize(ref GInterface131 writerStream, bool isFullUpdate = false);

	// Token: 0x0600DC6E RID: 56430
	void Deserialize(ref IDataReader readerStream, string sourcePlayerProfileId);
}

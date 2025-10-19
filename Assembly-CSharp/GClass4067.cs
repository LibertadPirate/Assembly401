using System;
using System.Collections.Generic;
using Newtonsoft.Json;

// Token: 0x020021B8 RID: 8632
public class GClass4067
{
	// Token: 0x06010C0D RID: 68621 RVA: 0x0022E31C File Offset: 0x0022C51C
	[JsonConstructor]
	public GClass4067([JsonProperty("animations")] List<GClass4071> animKeysWithParams, [JsonProperty("secondaryAnimations")] List<GClass4071> secondaryAnimKeysWithParams, [JsonProperty("lipSyncs")] List<GClass4072> lipSyncKeysWithParams, [JsonProperty("subtitles")] List<GClass4073> subtitleKeysWithParams, [JsonProperty("media")] GClass4068 mediaData)
	{
		this.animKeysWithParams = animKeysWithParams;
		this.secondaryAnimKeysWithParams = secondaryAnimKeysWithParams;
		this.lipSyncKeysWithParams = lipSyncKeysWithParams;
		this.subtitleKeysWithParams = subtitleKeysWithParams;
		this.mediaData = mediaData;
	}

	// Token: 0x17002C85 RID: 11397
	// (get) Token: 0x06010C0E RID: 68622 RVA: 0x0022E349 File Offset: 0x0022C549
	public static GClass4067 Default
	{
		get
		{
			return new GClass4067(new List<GClass4071>(), new List<GClass4071>(), new List<GClass4072>(), new List<GClass4073>(), new GClass4068());
		}
	}

	// Token: 0x0400CD66 RID: 52582
	[JsonProperty("animations")]
	public List<GClass4071> animKeysWithParams;

	// Token: 0x0400CD67 RID: 52583
	[JsonProperty("secondaryAnimations")]
	public List<GClass4071> secondaryAnimKeysWithParams;

	// Token: 0x0400CD68 RID: 52584
	[JsonProperty("lipSyncs")]
	public List<GClass4072> lipSyncKeysWithParams;

	// Token: 0x0400CD69 RID: 52585
	[JsonProperty("subtitles")]
	public List<GClass4073> subtitleKeysWithParams;

	// Token: 0x0400CD6A RID: 52586
	[JsonProperty("media")]
	public GClass4068 mediaData;
}

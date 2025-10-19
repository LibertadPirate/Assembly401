using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

// Token: 0x02001C2C RID: 7212
public class GClass3616
{
	// Token: 0x0600DAA6 RID: 55974 RVA: 0x00208B44 File Offset: 0x00206D44
	[JsonConstructor]
	public GClass3616([JsonProperty("animations")] List<GClass4071> animKeysWithParams, [JsonProperty("secondaryAnimations")] List<GClass4071> secondaryAnimKeysWithParams, [JsonProperty("lipSyncs")] List<GClass4072> lipSyncKeysWithParams, [JsonProperty("subtitles")] List<GClass4074> subtitleKeysWithParams, [JsonProperty("media")] GClass4068 mediaData)
	{
		this.animKeysWithParams = animKeysWithParams;
		this.secondaryAnimKeysWithParams = secondaryAnimKeysWithParams;
		this.lipSyncKeysWithParams = lipSyncKeysWithParams;
		this.subtitleKeysWithParams = subtitleKeysWithParams;
		this.mediaData = mediaData;
	}

	// Token: 0x170025AC RID: 9644
	// (get) Token: 0x0600DAA7 RID: 55975 RVA: 0x00208B71 File Offset: 0x00206D71
	public static GClass3616 Default
	{
		get
		{
			return new GClass3616(new List<GClass4071>(), new List<GClass4071>(), new List<GClass4072>(), new List<GClass4074>(), new GClass4068());
		}
	}

	// Token: 0x0600DAA8 RID: 55976 RVA: 0x005810DC File Offset: 0x0057F2DC
	public GClass4067 ToCombinedAnimationData()
	{
		List<GClass4073> list = this.subtitleKeysWithParams.Select(new Func<GClass4074, GClass4073>(GClass3616.Class2612.class2612_0.method_0)).ToList<GClass4073>();
		return new GClass4067(this.animKeysWithParams, this.secondaryAnimKeysWithParams, this.lipSyncKeysWithParams, list, this.mediaData);
	}

	// Token: 0x0400A743 RID: 42819
	[JsonProperty("animations")]
	public List<GClass4071> animKeysWithParams;

	// Token: 0x0400A744 RID: 42820
	[JsonProperty("secondaryAnimations")]
	public List<GClass4071> secondaryAnimKeysWithParams;

	// Token: 0x0400A745 RID: 42821
	[JsonProperty("lipSyncs")]
	public List<GClass4072> lipSyncKeysWithParams;

	// Token: 0x0400A746 RID: 42822
	[JsonProperty("subtitles")]
	public List<GClass4074> subtitleKeysWithParams;

	// Token: 0x0400A747 RID: 42823
	[JsonProperty("media")]
	public GClass4068 mediaData;

	// Token: 0x020032F0 RID: 13040
	[CompilerGenerated]
	[Serializable]
	public class Class2612
	{
		// Token: 0x0601466F RID: 83567 RVA: 0x00255B44 File Offset: 0x00253D44
		public GClass4073 method_0(GClass4074 subtitle)
		{
			return new GClass4073
			{
				Key = subtitle.Key,
				Start = subtitle.Start,
				End = subtitle.End
			};
		}

		// Token: 0x040110BD RID: 69821
		public static readonly GClass3616.Class2612 class2612_0 = new GClass3616.Class2612();

		// Token: 0x040110BE RID: 69822
		public static Func<GClass4074, GClass4073> func_0;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using EFT;
using EFT.Hideout;
using Newtonsoft.Json;

// Token: 0x02001193 RID: 4499
public class HideoutProfileDescriptorClass
{
	// Token: 0x1700158A RID: 5514
	// (get) Token: 0x06008DC6 RID: 36294 RVA: 0x001D7179 File Offset: 0x001D5379
	// (set) Token: 0x06008DC7 RID: 36295 RVA: 0x001D7181 File Offset: 0x001D5381
	[JsonIgnore]
	public HideoutSeedDataStruct Seed { get; set; }

	// Token: 0x06008DC8 RID: 36296 RVA: 0x004A32B8 File Offset: 0x004A14B8
	[OnDeserialized]
	public void method_0(StreamingContext context)
	{
		if (string.IsNullOrEmpty(this.RawSeed))
		{
			this.Seed = default(HideoutSeedDataStruct);
			return;
		}
		byte[] array = this.RawSeed.FromHexString();
		int w = BitConverter.ToInt32(array);
		int z = BitConverter.ToInt32(array, 4);
		int y = BitConverter.ToInt32(array, 8);
		int x = BitConverter.ToInt32(array, 12);
		this.Seed = new HideoutSeedDataStruct(x, y, z, w);
	}

	// Token: 0x04007578 RID: 30072
	[JsonProperty("Production")]
	public Dictionary<string, HideoutProductionsDataClass> Production = new Dictionary<string, HideoutProductionsDataClass>();

	// Token: 0x04007579 RID: 30073
	[JsonProperty("Improvements")]
	public Dictionary<string, HideoutImprovementsDataClass> Improvements = new Dictionary<string, HideoutImprovementsDataClass>();

	// Token: 0x0400757A RID: 30074
	[JsonProperty("Areas")]
	public GClass2204[] Areas = Array.Empty<GClass2204>();

	// Token: 0x0400757B RID: 30075
	[JsonProperty("Seed")]
	public string RawSeed;

	// Token: 0x0400757C RID: 30076
	[JsonProperty("Customization")]
	public Dictionary<EHideoutCustomizationType, MongoID?> GlobalCustomization;

	// Token: 0x0400757D RID: 30077
	[JsonProperty("MannequinPoses")]
	public Dictionary<string, MongoID> MannequinPoses = new Dictionary<string, MongoID>();

	// Token: 0x0400757E RID: 30078
	[CompilerGenerated]
	[NonSerialized]
	public HideoutSeedDataStruct Gstruct259_0;
}

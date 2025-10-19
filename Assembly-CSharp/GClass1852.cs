using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02000FCB RID: 4043
public class GClass1852
{
	// Token: 0x06007D65 RID: 32101 RVA: 0x001CBB90 File Offset: 0x001C9D90
	[JsonConstructor]
	public GClass1852([JsonProperty("id")] MongoID id, [JsonProperty("type")] ECustomizationType type, [JsonProperty("source")] ECustomizationSource source = ECustomizationSource.UnlockedInGame)
	{
		this.Id = id;
		this.Type = type;
		this.Source = source;
	}

	// Token: 0x17001294 RID: 4756
	// (get) Token: 0x06007D66 RID: 32102 RVA: 0x001CBBAD File Offset: 0x001C9DAD
	[JsonProperty("id")]
	public MongoID Id { get; }

	// Token: 0x17001295 RID: 4757
	// (get) Token: 0x06007D67 RID: 32103 RVA: 0x001CBBB5 File Offset: 0x001C9DB5
	[JsonProperty("type")]
	public ECustomizationType Type { get; }

	// Token: 0x17001296 RID: 4758
	// (get) Token: 0x06007D68 RID: 32104 RVA: 0x001CBBBD File Offset: 0x001C9DBD
	[JsonProperty("source")]
	public ECustomizationSource Source { get; }

	// Token: 0x06007D69 RID: 32105 RVA: 0x0046CD20 File Offset: 0x0046AF20
	public override bool Equals(object otherObject)
	{
		GClass1852 gclass = otherObject as GClass1852;
		return gclass != null && this.Id.Equals(gclass.Id);
	}

	// Token: 0x06007D6A RID: 32106 RVA: 0x0046CD50 File Offset: 0x0046AF50
	public override int GetHashCode()
	{
		return this.Id.GetHashCode();
	}

	// Token: 0x04006A85 RID: 27269
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x04006A86 RID: 27270
	[CompilerGenerated]
	[NonSerialized]
	public ECustomizationType EcustomizationType_0;

	// Token: 0x04006A87 RID: 27271
	[CompilerGenerated]
	[NonSerialized]
	public ECustomizationSource EcustomizationSource_0;
}

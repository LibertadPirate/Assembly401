using System;
using System.Runtime.Serialization;
using EFT;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x02000D4E RID: 3406
public class GroupPlayerDataClass : GInterface214
{
	// Token: 0x17000ECB RID: 3787
	// (get) Token: 0x060068FA RID: 26874 RVA: 0x001BDE96 File Offset: 0x001BC096
	string GInterface214.ProfileId
	{
		get
		{
			return this.Id;
		}
	}

	// Token: 0x17000ECC RID: 3788
	// (get) Token: 0x060068FB RID: 26875 RVA: 0x001BDE9E File Offset: 0x001BC09E
	string GInterface214.Nickname
	{
		get
		{
			return this.Info.Nickname;
		}
	}

	// Token: 0x17000ECD RID: 3789
	// (get) Token: 0x060068FC RID: 26876 RVA: 0x001BDEAB File Offset: 0x001BC0AB
	EPlayerSide GInterface214.Side
	{
		get
		{
			return this.Info.Side;
		}
	}

	// Token: 0x17000ECE RID: 3790
	// (get) Token: 0x060068FD RID: 26877 RVA: 0x001BDEB8 File Offset: 0x001BC0B8
	int GInterface214.PrestigeLevel
	{
		get
		{
			return this.Info.PrestigeLevel;
		}
	}

	// Token: 0x060068FE RID: 26878 RVA: 0x001BDEC5 File Offset: 0x001BC0C5
	[OnSerializing]
	public void method_0(StreamingContext context)
	{
		if (this.PlayerVisualRepresentation != null)
		{
			this.Gclass2214_0 = new GClass2214(this.PlayerVisualRepresentation);
		}
	}

	// Token: 0x060068FF RID: 26879 RVA: 0x001BDEE0 File Offset: 0x001BC0E0
	[OnDeserialized]
	public void method_1(StreamingContext context)
	{
		if (this.Gclass2214_0 != null)
		{
			this.PlayerVisualRepresentation = new LastPlayerStateClass(this.Gclass2214_0);
		}
	}

	// Token: 0x04005C63 RID: 23651
	[JsonProperty("aid")]
	public string AccountId = string.Empty;

	// Token: 0x04005C64 RID: 23652
	[JsonProperty("_id")]
	public string Id = string.Empty;

	// Token: 0x04005C65 RID: 23653
	[JsonProperty("lookingGroup")]
	public bool LookingForGroup;

	// Token: 0x04005C66 RID: 23654
	[JsonProperty("IsLeader")]
	public bool IsLeader;

	// Token: 0x04005C67 RID: 23655
	[JsonProperty("IsReady")]
	public bool IsReady;

	// Token: 0x04005C68 RID: 23656
	[JsonProperty("Info")]
	public GClass1410 Info;

	// Token: 0x04005C69 RID: 23657
	[JsonProperty("PlayerVisualRepresentation")]
	[CanBeNull]
	public GClass2214 Gclass2214_0;

	// Token: 0x04005C6A RID: 23658
	[JsonIgnore]
	[CanBeNull]
	public LastPlayerStateClass PlayerVisualRepresentation;
}

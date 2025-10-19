using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02000D2C RID: 3372
public class GClass1382
{
	// Token: 0x17000EC3 RID: 3779
	// (get) Token: 0x060068BE RID: 26814 RVA: 0x00428B6C File Offset: 0x00426D6C
	[JsonIgnore]
	public Profile Profile
	{
		get
		{
			Profile result;
			if ((result = this.Profile_0) == null)
			{
				result = (this.Profile_0 = new Profile(this.CompleteProfileDescriptorClass));
			}
			return result;
		}
	}

	// Token: 0x04005BBE RID: 23486
	[JsonProperty("profile")]
	public CompleteProfileDescriptorClass CompleteProfileDescriptorClass;

	// Token: 0x04005BBF RID: 23487
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x04005BC0 RID: 23488
	[JsonProperty("profileToken")]
	public string ProfileToken;

	// Token: 0x04005BC1 RID: 23489
	[JsonProperty("group")]
	public string GroupId;

	// Token: 0x04005BC2 RID: 23490
	[JsonProperty("team")]
	public string TeamId;

	// Token: 0x04005BC3 RID: 23491
	[JsonProperty("entryPoint")]
	public string EntryPoint;

	// Token: 0x04005BC4 RID: 23492
	[JsonProperty("keyId")]
	public string KeyId;

	// Token: 0x04005BC5 RID: 23493
	[JsonProperty("repeatableQuests")]
	public RawQuestClass[] RepeatableQuests;

	// Token: 0x04005BC6 RID: 23494
	[JsonProperty("transitionType")]
	public ELocationTransition transitionType;

	// Token: 0x04005BC7 RID: 23495
	[JsonProperty("transitionRaidId")]
	public string transitionRaidId;

	// Token: 0x04005BC8 RID: 23496
	[JsonProperty("transitionCount")]
	public int transitionCount;

	// Token: 0x04005BC9 RID: 23497
	[JsonProperty("visitedLocations")]
	public string[] visitedLocations;

	// Token: 0x04005BCA RID: 23498
	[JsonProperty("karmaValue")]
	public float KarmaValue;
}

using System;
using Comfort.Common;
using Diz.Binding;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001192 RID: 4498
[GAttribute29]
public class GClass2201 : IUpdatable<GClass2201>, GInterface214
{
	// Token: 0x17001586 RID: 5510
	// (get) Token: 0x06008DBE RID: 36286 RVA: 0x001D714B File Offset: 0x001D534B
	string GInterface214.ProfileId
	{
		get
		{
			return this.ProfileId;
		}
	}

	// Token: 0x17001587 RID: 5511
	// (get) Token: 0x06008DBF RID: 36287 RVA: 0x001D7153 File Offset: 0x001D5353
	string GInterface214.Nickname
	{
		get
		{
			return this.Name;
		}
	}

	// Token: 0x17001588 RID: 5512
	// (get) Token: 0x06008DC0 RID: 36288 RVA: 0x001D715B File Offset: 0x001D535B
	EPlayerSide GInterface214.Side
	{
		get
		{
			return this.Side;
		}
	}

	// Token: 0x17001589 RID: 5513
	// (get) Token: 0x06008DC1 RID: 36289 RVA: 0x001D7163 File Offset: 0x001D5363
	int GInterface214.PrestigeLevel
	{
		get
		{
			return this.PrestigeLevel;
		}
	}

	// Token: 0x06008DC2 RID: 36290 RVA: 0x001D716B File Offset: 0x001D536B
	public GClass2201()
	{
	}

	// Token: 0x06008DC3 RID: 36291 RVA: 0x004A31B0 File Offset: 0x004A13B0
	public GClass2201(string accountId, string profileId, string name, EPlayerSide side, TimeSpan time, int level, EBodyPart part, string weapon, EDamageType damageType, float distance, WildSpawnType role)
	{
		this.AccountId = accountId;
		this.ProfileId = profileId;
		this.Name = name;
		this.Side = side;
		this.Time = time;
		this.Level = level;
		this.BodyPart = part;
		this.Weapon = (weapon ?? string.Empty);
		this.Distance = ((damageType == EDamageType.Bullet) ? distance : 0f);
		this.Role = role;
		this.Location = Singleton<GameWorld>.Instance.LocationId;
	}

	// Token: 0x06008DC4 RID: 36292 RVA: 0x001D7173 File Offset: 0x001D5373
	public bool Compare(GClass2201 other)
	{
		return this == other;
	}

	// Token: 0x06008DC5 RID: 36293 RVA: 0x004A323C File Offset: 0x004A143C
	public void UpdateFromAnotherItem(GClass2201 other)
	{
		this.AccountId = other.AccountId;
		this.ProfileId = other.ProfileId;
		this.Name = other.Name;
		this.Side = other.Side;
		this.Time = other.Time;
		this.Level = other.Level;
		this.BodyPart = other.BodyPart;
		this.Weapon = other.Weapon;
		this.Distance = other.Distance;
	}

	// Token: 0x0400756C RID: 30060
	[JsonProperty("AccountId")]
	public string AccountId;

	// Token: 0x0400756D RID: 30061
	[JsonProperty("ProfileId")]
	public string ProfileId;

	// Token: 0x0400756E RID: 30062
	[JsonProperty("Name")]
	public string Name;

	// Token: 0x0400756F RID: 30063
	[JsonProperty("Side")]
	public EPlayerSide Side;

	// Token: 0x04007570 RID: 30064
	[JsonProperty("Time")]
	public TimeSpan Time;

	// Token: 0x04007571 RID: 30065
	[JsonProperty("Level")]
	public int Level;

	// Token: 0x04007572 RID: 30066
	[JsonProperty("PrestigeLevel")]
	public int PrestigeLevel;

	// Token: 0x04007573 RID: 30067
	[JsonProperty("BodyPart")]
	public EBodyPart BodyPart;

	// Token: 0x04007574 RID: 30068
	[JsonProperty("Weapon")]
	public string Weapon;

	// Token: 0x04007575 RID: 30069
	[JsonProperty("Distance")]
	public float Distance;

	// Token: 0x04007576 RID: 30070
	[JsonProperty("Role")]
	public WildSpawnType Role;

	// Token: 0x04007577 RID: 30071
	[JsonProperty("Location")]
	public string Location;
}

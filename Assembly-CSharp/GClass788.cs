using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02000651 RID: 1617
[GAttribute29]
public class GClass788 : GInterface214
{
	// Token: 0x17000910 RID: 2320
	// (get) Token: 0x06003694 RID: 13972 RVA: 0x0019B0EE File Offset: 0x001992EE
	string GInterface214.ProfileId
	{
		get
		{
			return this.ProfileId;
		}
	}

	// Token: 0x17000911 RID: 2321
	// (get) Token: 0x06003695 RID: 13973 RVA: 0x0019B0F6 File Offset: 0x001992F6
	string GInterface214.Nickname
	{
		get
		{
			return this.Name;
		}
	}

	// Token: 0x17000912 RID: 2322
	// (get) Token: 0x06003696 RID: 13974 RVA: 0x0019B0FE File Offset: 0x001992FE
	EPlayerSide GInterface214.Side
	{
		get
		{
			return this.Side;
		}
	}

	// Token: 0x17000913 RID: 2323
	// (get) Token: 0x06003697 RID: 13975 RVA: 0x0019B106 File Offset: 0x00199306
	int GInterface214.PrestigeLevel
	{
		get
		{
			return this.PrestigeLevel;
		}
	}

	// Token: 0x06003698 RID: 13976 RVA: 0x0019B10E File Offset: 0x0019930E
	public GClass788()
	{
	}

	// Token: 0x06003699 RID: 13977 RVA: 0x003452F4 File Offset: 0x003434F4
	public GClass788(string accountId, string profileId, string name, string mainCharacterNickName, EPlayerSide side, EBodyPartColliderType colliderType, string weaponName, EMemberCategory memberCategory, WildSpawnType role, int prestigeLevel)
	{
		this.AccountId = accountId;
		this.ProfileId = profileId;
		this.Name = name;
		this.MainProfileNickname = mainCharacterNickName;
		this.Side = side;
		this.WeaponName = weaponName;
		this.Category = memberCategory;
		this.ColliderType = colliderType;
		this.Role = role;
		this.PrestigeLevel = prestigeLevel;
	}

	// Token: 0x0600369A RID: 13978 RVA: 0x00345354 File Offset: 0x00343554
	public override string ToString()
	{
		return string.Format("{0}={1} {2}={3} {4}={5} {6}={7} {8}={9} {10}={11} {12}={13} {14}={15}", new object[]
		{
			"ProfileId",
			this.ProfileId,
			"Name",
			this.Name,
			"Side",
			this.Side,
			"ColliderType",
			this.ColliderType,
			"WeaponName",
			this.WeaponName,
			"Category",
			this.Category,
			"Role",
			this.Role,
			"PrestigeLevel",
			this.PrestigeLevel
		});
	}

	// Token: 0x04002B25 RID: 11045
	[JsonProperty("AccountId")]
	public string AccountId;

	// Token: 0x04002B26 RID: 11046
	[JsonProperty("ProfileId")]
	public string ProfileId;

	// Token: 0x04002B27 RID: 11047
	[JsonProperty("MainProfileNickname")]
	public string MainProfileNickname;

	// Token: 0x04002B28 RID: 11048
	[JsonProperty("Name")]
	public string Name;

	// Token: 0x04002B29 RID: 11049
	[JsonProperty("Side")]
	public EPlayerSide Side;

	// Token: 0x04002B2A RID: 11050
	[JsonProperty("PrestigeLevel")]
	public int PrestigeLevel;

	// Token: 0x04002B2B RID: 11051
	[JsonProperty("ColliderType")]
	public EBodyPartColliderType ColliderType;

	// Token: 0x04002B2C RID: 11052
	[JsonProperty("WeaponName")]
	public string WeaponName;

	// Token: 0x04002B2D RID: 11053
	[JsonProperty("Category")]
	public EMemberCategory Category;

	// Token: 0x04002B2E RID: 11054
	[JsonProperty("Role")]
	public WildSpawnType Role;
}

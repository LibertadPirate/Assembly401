using System;

// Token: 0x020017EB RID: 6123
public struct GStruct368
{
	// Token: 0x0600C1A7 RID: 49575 RVA: 0x0053F87C File Offset: 0x0053DA7C
	public GStruct368(int inventoryHashSum, double time, string accountId, string profileId, string nickname, int side, string status, string killerAccountId, string killerProfileId, string killerName, int level, string weaponName, int role)
	{
		this = default(GStruct368);
		this.IsAlive = false;
		this.InventoryHashSum = inventoryHashSum;
		this.Time = time;
		this.AccountId = accountId;
		this.ProfileId = profileId;
		this.Nickname = nickname;
		this.Side = side;
		this.Status = status;
		this.KillerAccountId = killerAccountId;
		this.KillerProfileId = killerProfileId;
		this.KillerName = killerName;
		this.Level = level;
		this.WeaponName = weaponName;
		this.Role = role;
	}

	// Token: 0x0600C1A8 RID: 49576 RVA: 0x0053F8FC File Offset: 0x0053DAFC
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}, {8}: {9}, {10}: {11}, {12}: {13}, {14}: {15}, {16}: {17}, {18}: {19}, {20}: {21}, {22}: {23}, {24}: {25} {26}: {27}", new object[]
		{
			"IsAlive",
			this.IsAlive,
			"InventoryHashSum",
			this.InventoryHashSum,
			"Time",
			this.Time,
			"AccountId",
			this.AccountId,
			"ProfileId",
			this.ProfileId,
			"Nickname",
			this.Nickname,
			"Side",
			this.Side,
			"Status",
			this.Status,
			"KillerAccountId",
			this.KillerAccountId,
			"KillerProfileId",
			this.KillerProfileId,
			"KillerName",
			this.KillerName,
			"Level",
			this.Level,
			"WeaponName",
			this.WeaponName,
			"Role",
			this.Role
		});
	}

	// Token: 0x04009929 RID: 39209
	public static readonly GStruct368 ALIVE_PACKET = new GStruct368
	{
		InventoryHashSum = -1,
		IsAlive = true
	};

	// Token: 0x0400992A RID: 39210
	public const string KILLED_STATUS = "Killed by";

	// Token: 0x0400992B RID: 39211
	public const string DIED_STATUS = "Died";

	// Token: 0x0400992C RID: 39212
	public bool IsAlive;

	// Token: 0x0400992D RID: 39213
	public int InventoryHashSum;

	// Token: 0x0400992E RID: 39214
	public double Time;

	// Token: 0x0400992F RID: 39215
	public string AccountId;

	// Token: 0x04009930 RID: 39216
	public string ProfileId;

	// Token: 0x04009931 RID: 39217
	public string Nickname;

	// Token: 0x04009932 RID: 39218
	public int Side;

	// Token: 0x04009933 RID: 39219
	public string Status;

	// Token: 0x04009934 RID: 39220
	public string KillerAccountId;

	// Token: 0x04009935 RID: 39221
	public string KillerProfileId;

	// Token: 0x04009936 RID: 39222
	public string KillerName;

	// Token: 0x04009937 RID: 39223
	public int Level;

	// Token: 0x04009938 RID: 39224
	public string WeaponName;

	// Token: 0x04009939 RID: 39225
	public GStruct369 CorpseImpulse;

	// Token: 0x0400993A RID: 39226
	public int Role;
}

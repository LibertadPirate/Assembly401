using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000591 RID: 1425
public class GClass688 : IGetProfileData
{
	// Token: 0x06002E6E RID: 11886 RVA: 0x00195870 File Offset: 0x00193A70
	public GClass688(DebugBotProfileChooser profileChooser)
	{
		this.DebugBotProfileChooser_0 = profileChooser;
		this.SpawnParams = new BotSpawnParams
		{
			ShallBeGroup = new ShallBeGroupParams(true, true, 4)
		};
	}

	// Token: 0x06002E6F RID: 11887 RVA: 0x00195898 File Offset: 0x00193A98
	public bool TryGetRole(out WildSpawnType role, out BotDifficulty difficulty)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002E70 RID: 11888 RVA: 0x0019589F File Offset: 0x00193A9F
	public Profile ChooseProfile(List<Profile> profiles2Select, bool withDelete)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002E71 RID: 11889 RVA: 0x001958A6 File Offset: 0x00193AA6
	public bool CanAtZoneByType(BotZone botZone, ZoneLeaveControllerClass botsControllerZonesLeaveController)
	{
		return true;
	}

	// Token: 0x170007EF RID: 2031
	// (get) Token: 0x06002E72 RID: 11890 RVA: 0x001958A9 File Offset: 0x00193AA9
	public bool KeepZoneOnSpawn { get; }

	// Token: 0x06002E73 RID: 11891 RVA: 0x001958B1 File Offset: 0x00193AB1
	public WaveInfoClass[] PrepareToLoadBackend(int count)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002E74 RID: 11892 RVA: 0x001958B8 File Offset: 0x00193AB8
	public bool IsValidSpawnType(WildSpawnType wildSpawnType)
	{
		return true;
	}

	// Token: 0x06002E75 RID: 11893 RVA: 0x001958BB File Offset: 0x00193ABB
	public bool IsBossOrFollower()
	{
		return false;
	}

	// Token: 0x06002E76 RID: 11894 RVA: 0x001958BE File Offset: 0x00193ABE
	public bool CanSpawnByHour(int timeHour)
	{
		return true;
	}

	// Token: 0x06002E77 RID: 11895 RVA: 0x001958C1 File Offset: 0x00193AC1
	public bool IsZeroWave()
	{
		return false;
	}

	// Token: 0x06002E78 RID: 11896 RVA: 0x001958C4 File Offset: 0x00193AC4
	public bool IsSpawnOnStart()
	{
		return false;
	}

	// Token: 0x06002E79 RID: 11897 RVA: 0x001958C7 File Offset: 0x00193AC7
	public bool IsBossOrFollowerByTime()
	{
		return false;
	}

	// Token: 0x170007F0 RID: 2032
	// (get) Token: 0x06002E7A RID: 11898 RVA: 0x0032D4A4 File Offset: 0x0032B6A4
	public EPlayerSide? Side
	{
		get
		{
			return null;
		}
	}

	// Token: 0x06002E7B RID: 11899 RVA: 0x001958CA File Offset: 0x00193ACA
	public bool ShallChooseByData()
	{
		return false;
	}

	// Token: 0x170007F1 RID: 2033
	// (get) Token: 0x06002E7C RID: 11900 RVA: 0x001958CD File Offset: 0x00193ACD
	// (set) Token: 0x06002E7D RID: 11901 RVA: 0x001958D5 File Offset: 0x00193AD5
	public BotSpawnParams SpawnParams { get; set; }

	// Token: 0x06002E7E RID: 11902 RVA: 0x001958DE File Offset: 0x00193ADE
	public string GetDebugLocalName()
	{
		return "Savage" + this.DebugBotProfileChooser_0.ToString() + "Profile";
	}

	// Token: 0x06002E7F RID: 11903 RVA: 0x00195900 File Offset: 0x00193B00
	public string GetDebugData()
	{
		return " Debug";
	}

	// Token: 0x040024C8 RID: 9416
	[NonSerialized]
	public DebugBotProfileChooser DebugBotProfileChooser_0;

	// Token: 0x040024C9 RID: 9417
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040024CA RID: 9418
	[CompilerGenerated]
	[NonSerialized]
	public BotSpawnParams BotSpawnParams_0;
}

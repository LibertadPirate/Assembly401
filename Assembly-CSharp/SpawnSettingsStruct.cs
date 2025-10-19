using System;
using System.Runtime.CompilerServices;

// Token: 0x02001BE1 RID: 7137
public readonly struct SpawnSettingsStruct
{
	// Token: 0x0600D86B RID: 55403 RVA: 0x0020750B File Offset: 0x0020570B
	public SpawnSettingsStruct(float minPossibleDistFreePoints, float maxPossibleDistFreePoints, int maxBotPerZone, int spawnSafeDistance, bool noGroupSpawn, bool oneTimeSpawn)
	{
		this = default(SpawnSettingsStruct);
		this.MinPossibleDistFreePointsSqr = minPossibleDistFreePoints * minPossibleDistFreePoints;
		this.MaxPossibleDistFreePointsSqr = maxPossibleDistFreePoints * maxPossibleDistFreePoints;
		this.MaxBotPerZone = (float)maxBotPerZone;
		this.SpawnSafeDistanceSqr = spawnSafeDistance * spawnSafeDistance;
		this.NoGroupSpawn = noGroupSpawn;
		this.OneTimeSpawn = oneTimeSpawn;
	}

	// Token: 0x0600D86C RID: 55404 RVA: 0x00207549 File Offset: 0x00205749
	public static SpawnSettingsStruct CreateDefault()
	{
		return new SpawnSettingsStruct(50f, 350f, 0, 100, false, false);
	}

	// Token: 0x1700250A RID: 9482
	// (get) Token: 0x0600D86D RID: 55405 RVA: 0x0020755F File Offset: 0x0020575F
	public float MinPossibleDistFreePointsSqr { get; }

	// Token: 0x1700250B RID: 9483
	// (get) Token: 0x0600D86E RID: 55406 RVA: 0x00207567 File Offset: 0x00205767
	public float MaxPossibleDistFreePointsSqr { get; }

	// Token: 0x1700250C RID: 9484
	// (get) Token: 0x0600D86F RID: 55407 RVA: 0x0020756F File Offset: 0x0020576F
	public float MaxBotPerZone { get; }

	// Token: 0x1700250D RID: 9485
	// (get) Token: 0x0600D870 RID: 55408 RVA: 0x00207577 File Offset: 0x00205777
	public int SpawnSafeDistanceSqr { get; }

	// Token: 0x1700250E RID: 9486
	// (get) Token: 0x0600D871 RID: 55409 RVA: 0x0020757F File Offset: 0x0020577F
	public bool NoGroupSpawn { get; }

	// Token: 0x1700250F RID: 9487
	// (get) Token: 0x0600D872 RID: 55410 RVA: 0x00207587 File Offset: 0x00205787
	public bool OneTimeSpawn { get; }

	// Token: 0x0400A5E7 RID: 42471
	public const float DEFAULT_SPHERE_COLLIDER_RADIUS = 10f;

	// Token: 0x0400A5E8 RID: 42472
	public const float MIN_MAX_DIST_TO_ENEMY_BY_GROUP_SQR = 2500f;

	// Token: 0x0400A5E9 RID: 42473
	public const int SPAWN_SAFE_DISTANCE_METERS = 100;

	// Token: 0x0400A5EA RID: 42474
	[NonSerialized]
	public const float Float_0 = 50f;

	// Token: 0x0400A5EB RID: 42475
	[NonSerialized]
	public const float Float_1 = 350f;

	// Token: 0x0400A5EC RID: 42476
	public const float DELAY_TO_CAN_SPAWN_SEC = 4f;

	// Token: 0x0400A5ED RID: 42477
	public const float DELAY_TO_PLAYER_CAN_SPAWN_SEC = 15f;

	// Token: 0x0400A5EE RID: 42478
	public const float DELAY_TO_NON_PLAYER_CAN_SPAWN_SEC = 10f;

	// Token: 0x0400A5EF RID: 42479
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400A5F0 RID: 42480
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400A5F1 RID: 42481
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400A5F2 RID: 42482
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A5F3 RID: 42483
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A5F4 RID: 42484
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}

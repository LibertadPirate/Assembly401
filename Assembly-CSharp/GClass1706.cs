using System;
using Newtonsoft.Json;

// Token: 0x02000F57 RID: 3927
public class GClass1706
{
	// Token: 0x04006744 RID: 26436
	public const int DEFAULT_SEND_RATE_LIMIT = 100;

	// Token: 0x04006745 RID: 26437
	public const int DEFAULT_KEEP_ALIVE_LIMIT = 60;

	// Token: 0x04006746 RID: 26438
	public const int DEFAULT_GROUP_STATUS_LIMIT = 20;

	// Token: 0x04006747 RID: 26439
	public const int DEFAULT_GROUP_STATUS_BUTTON_UPDATE_LIMIT = 7;

	// Token: 0x04006748 RID: 26440
	public const int DEFAULT_PING_SERVER_RESULT_SEND_INTERVAL = 20;

	// Token: 0x04006749 RID: 26441
	public const int DEFAULT_PING_SERVERS_INTERVAL = 5;

	// Token: 0x0400674A RID: 26442
	public bool TurnOffLogging;

	// Token: 0x0400674B RID: 26443
	public int ClientSendRateLimit = 100;

	// Token: 0x0400674C RID: 26444
	public int KeepAliveInterval = 60;

	// Token: 0x0400674D RID: 26445
	public int GroupStatusInterval = 20;

	// Token: 0x0400674E RID: 26446
	public int GroupStatusButtonInterval = 7;

	// Token: 0x0400674F RID: 26447
	public int PingServerResultSendInterval = 20;

	// Token: 0x04006750 RID: 26448
	public int PingServersInterval = 5;

	// Token: 0x04006751 RID: 26449
	public int FirstCycleDelaySeconds = 20;

	// Token: 0x04006752 RID: 26450
	public int SecondCycleDelaySeconds = 40;

	// Token: 0x04006753 RID: 26451
	public int NextCycleDelaySeconds = 60;

	// Token: 0x04006754 RID: 26452
	public int AdditionalRandomDelaySeconds = 10;

	// Token: 0x04006755 RID: 26453
	public int DefaultRetriesCount = 5;

	// Token: 0x04006756 RID: 26454
	public int CriticalRetriesCount = 10;

	// Token: 0x04006757 RID: 26455
	public bool Mark502and504AsNonImportant;

	// Token: 0x04006758 RID: 26456
	public bool DisablePrewarmsSoundsForObservers;

	// Token: 0x04006759 RID: 26457
	public GClass1706.GClass1708 FramerateLimit;

	// Token: 0x0400675A RID: 26458
	public GClass1706.GClass1709 NetworkStateView;

	// Token: 0x0400675B RID: 26459
	public MemoryControllerClass.MemoryManagementSettings MemoryManagementSettings = MemoryControllerClass.MemoryManagementSettings.Default;

	// Token: 0x0400675C RID: 26460
	public bool NVidiaHighlights;

	// Token: 0x0400675D RID: 26461
	public GClass1706.GClass1707 ReleaseProfiler = new GClass1706.GClass1707();

	// Token: 0x0400675E RID: 26462
	public bool WebDiagnosticsEnabled;

	// Token: 0x0400675F RID: 26463
	public float WeaponOverlapDistanceCulling = -1f;

	// Token: 0x04006760 RID: 26464
	public float AFKTimeoutSeconds = 600f;

	// Token: 0x04006761 RID: 26465
	public string[] RequestsMadeThroughLobby;

	// Token: 0x04006762 RID: 26466
	public float LobbyKeepAliveInterval;

	// Token: 0x04006763 RID: 26467
	public float[] RequestConfirmationTimeouts;

	// Token: 0x04006764 RID: 26468
	public bool ShouldEstablishLobbyConnection;

	// Token: 0x04006765 RID: 26469
	[JsonProperty("AudioSettings")]
	public GClass1096 AudioSettings = new GClass1096();

	// Token: 0x0200289D RID: 10397
	public class GClass1707
	{
		// Token: 0x0400E927 RID: 59687
		public bool Enabled;

		// Token: 0x0400E928 RID: 59688
		public double RecordTriggerValue;

		// Token: 0x0400E929 RID: 59689
		public int MaxRecords;
	}

	// Token: 0x0200289E RID: 10398
	public class GClass1708
	{
		// Token: 0x0400E92A RID: 59690
		public int MinFramerateLimit = -1;

		// Token: 0x0400E92B RID: 59691
		public int MaxFramerateLobbyLimit = -1;

		// Token: 0x0400E92C RID: 59692
		public int MaxFramerateGameLimit = -1;
	}

	// Token: 0x0200289F RID: 10399
	public class GClass1709
	{
		// Token: 0x0400E92D RID: 59693
		public int LossThreshold;

		// Token: 0x0400E92E RID: 59694
		public int RttThreshold;
	}
}

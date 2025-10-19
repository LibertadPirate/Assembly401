using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.BufferZone;
using EFT.Interactive;

// Token: 0x02001C9A RID: 7322
public class BufferZoneControllerClass
{
	// Token: 0x0600DDE0 RID: 56800 RVA: 0x00588F8C File Offset: 0x0058718C
	public BufferZoneControllerClass()
	{
		this.method_0(this.CancellationTokenSource_0.Token).HandleExceptions();
	}

	// Token: 0x170026A2 RID: 9890
	// (get) Token: 0x0600DDE1 RID: 56801 RVA: 0x0020ABD1 File Offset: 0x00208DD1
	public static BufferZoneControllerClass Instance
	{
		get
		{
			if (!(Singleton<GameWorld>.Instance == null))
			{
				return Singleton<GameWorld>.Instance.BufferZoneController;
			}
			return null;
		}
	}

	// Token: 0x140003AC RID: 940
	// (add) Token: 0x0600DDE2 RID: 56802 RVA: 0x00589004 File Offset: 0x00587204
	// (remove) Token: 0x0600DDE3 RID: 56803 RVA: 0x00589038 File Offset: 0x00587238
	public static event Action OnInitialized
	{
		[CompilerGenerated]
		add
		{
			Action action = BufferZoneControllerClass.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref BufferZoneControllerClass.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = BufferZoneControllerClass.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref BufferZoneControllerClass.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170026A3 RID: 9891
	// (get) Token: 0x0600DDE4 RID: 56804 RVA: 0x0020ABEC File Offset: 0x00208DEC
	public BackendConfigSettingsClass.GClass1743 Settings
	{
		get
		{
			return this.Gclass1743_0;
		}
	}

	// Token: 0x170026A4 RID: 9892
	// (get) Token: 0x0600DDE5 RID: 56805 RVA: 0x0020ABF4 File Offset: 0x00208DF4
	public bool IsInnerZoneAvailable
	{
		get
		{
			return this.BufferZoneContainer_0 != null && this.BufferZoneContainer_0.InnerZone.IsZoneAvailableForInteractions;
		}
	}

	// Token: 0x170026A5 RID: 9893
	// (get) Token: 0x0600DDE6 RID: 56806 RVA: 0x0020AC16 File Offset: 0x00208E16
	public bool IsBufferZoneExists
	{
		get
		{
			return this.BufferZoneContainer_0 != null;
		}
	}

	// Token: 0x0600DDE7 RID: 56807 RVA: 0x0058906C File Offset: 0x0058726C
	public Task method_0(CancellationToken cancellationToken)
	{
		BufferZoneControllerClass.Struct967 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BufferZoneControllerClass = this;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BufferZoneControllerClass.Struct967>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600DDE8 RID: 56808 RVA: 0x005890B8 File Offset: 0x005872B8
	public void method_1(EGameType gameType)
	{
		AbstractGame.OnGameTypeSetted -= this.method_1;
		this.Bool_1 = (gameType == EGameType.Offline);
		if (this.Bool_1)
		{
			Player.OnPlayerDeadStatic += this.method_2;
			LighthouseTraderZone.OnPlayerAllowStatusChanged += this.method_4;
		}
		Action action = BufferZoneControllerClass.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600DDE9 RID: 56809 RVA: 0x0058911C File Offset: 0x0058731C
	public void Dispose()
	{
		AbstractGame.OnGameTypeSetted -= this.method_1;
		this.CancellationTokenSource_0.Cancel();
		if (this.Bool_1 && this.BufferZoneContainer_0 != null && this.BufferZoneContainer_0.InnerZone != null)
		{
			this.BufferZoneContainer_0.InnerZone.OnPlayerInZoneStatusChanged -= this.method_3;
		}
		this.BufferZoneContainer_0 = null;
		BufferZoneControllerClass.action_0 = null;
		if (this.Bool_1)
		{
			LighthouseTraderZone.OnPlayerAllowStatusChanged -= this.method_4;
			Player.OnPlayerDeadStatic -= this.method_2;
		}
	}

	// Token: 0x0600DDEA RID: 56810 RVA: 0x0020AC24 File Offset: 0x00208E24
	public void RegisterContainer(BufferZoneContainer container)
	{
		this.method_0(this.CancellationTokenSource_0.Token);
		this.BufferZoneContainer_0 = container;
		if (this.Bool_1)
		{
			this.BufferZoneContainer_0.InnerZone.OnPlayerInZoneStatusChanged += this.method_3;
		}
	}

	// Token: 0x0600DDEB RID: 56811 RVA: 0x0020AC63 File Offset: 0x00208E63
	public void SetInnerZoneAvailabilityStatus(bool isZoneAvaliable, EBufferZoneData changesDataType)
	{
		this.BufferZoneContainer_0.InnerZone.ChangeZoneInteractionAvailability(isZoneAvaliable, changesDataType);
	}

	// Token: 0x0600DDEC RID: 56812 RVA: 0x0020AC77 File Offset: 0x00208E77
	public void SetPlayerAccessStatus(string profileID, bool status)
	{
		this.BufferZoneContainer_0.InnerZone.ChangePlayerAccessStatus(profileID, status);
	}

	// Token: 0x0600DDED RID: 56813 RVA: 0x0020AC8B File Offset: 0x00208E8B
	public void SetPlayerInZoneStatus(string profileID, bool inZone)
	{
		if (!inZone)
		{
			this.BufferZoneContainer_0.InnerZone.HandlePlayerLeftZoneFromServer(profileID);
		}
	}

	// Token: 0x0600DDEE RID: 56814 RVA: 0x0020ACA1 File Offset: 0x00208EA1
	public bool IsPlayerCanAccessBufferZone(string profileID, out BufferAccessStatusType receivedAccessStatus)
	{
		receivedAccessStatus = BufferAccessStatusType.Available;
		if (this.BufferZoneContainer_0.InnerZone.GetUserRemainingUsageTime(profileID) <= this.Gclass1743_0.CustomerCriticalTimeStart)
		{
			receivedAccessStatus = BufferAccessStatusType.UnavailableByTime;
			return false;
		}
		bool flag = this.IsPlayerHaveAccessToInnerZone(profileID);
		if (!flag)
		{
			receivedAccessStatus = BufferAccessStatusType.UnavailableByAccess;
		}
		return flag;
	}

	// Token: 0x0600DDEF RID: 56815 RVA: 0x0020ACD8 File Offset: 0x00208ED8
	public bool IsPlayerHaveAccessToInnerZone(string profileID)
	{
		return this.BufferZoneContainer_0.InnerZone.IsPlayerHaveAccess(profileID);
	}

	// Token: 0x0600DDF0 RID: 56816 RVA: 0x0020ACEB File Offset: 0x00208EEB
	public int GetPlayerBufferZoneUsageTimeLeft(string playerProfileID)
	{
		if (this.BufferZoneContainer_0 != null)
		{
			return (int)this.BufferZoneContainer_0.InnerZone.GetUserRemainingUsageTime(playerProfileID);
		}
		return (int)this.Settings.CustomerAccessTime;
	}

	// Token: 0x0600DDF1 RID: 56817 RVA: 0x0020AD1A File Offset: 0x00208F1A
	public void HandleReconnectedPlayer(bool isInBufferZone, Player player, int bufferZoneUsageTimeLeft, Task onCurrentHandsControllerSpawned)
	{
		if (this.BufferZoneContainer_0 != null)
		{
			this.BufferZoneContainer_0.InnerZone.HandlePlayerReconnected(isInBufferZone, player, bufferZoneUsageTimeLeft, onCurrentHandsControllerSpawned).HandleExceptions();
		}
	}

	// Token: 0x0600DDF2 RID: 56818 RVA: 0x0020AD44 File Offset: 0x00208F44
	public void WriteStates(EFTWriterClass writer)
	{
		if (this.Bool_0 && !(this.BufferZoneContainer_0 == null))
		{
			this.BufferZoneContainer_0.InnerZone.Serialize(writer);
			return;
		}
		writer.WriteBool(false);
	}

	// Token: 0x0600DDF3 RID: 56819 RVA: 0x005891C4 File Offset: 0x005873C4
	public void ReadStates(EFTReaderClass reader)
	{
		bool isAvailable = reader.ReadBool();
		if (this.Bool_0 && this.BufferZoneContainer_0 != null)
		{
			this.BufferZoneContainer_0.InnerZone.ChangeZoneInteractionAvailability(isAvailable, EBufferZoneData.Availability);
		}
	}

	// Token: 0x0600DDF4 RID: 56820 RVA: 0x00589200 File Offset: 0x00587400
	public void method_2(Player killedPlayer, IPlayer killer, DamageInfoStruct damageInfo, EBodyPart part)
	{
		if (!this.Bool_1)
		{
			return;
		}
		if (this.BufferZoneContainer_0 == null)
		{
			return;
		}
		if (killer != null && killer != killedPlayer)
		{
			if (killedPlayer.AIData.IsAI && killedPlayer.AIData.BotOwner.Profile.Info.Settings.Role == WildSpawnType.bossZryachiy)
			{
				this.BufferZoneContainer_0.InnerZone.ChangeZoneInteractionAvailability(false, EBufferZoneData.DisableByZryachiyDead);
				return;
			}
			if (!killer.AIData.IsAI && this.IsPlayerHaveAccessToInnerZone(killedPlayer.ProfileId) && (this.BufferZoneContainer_0.BattleOuterZone.IsPlayerDyingInZone(killedPlayer) || this.BufferZoneContainer_0.InnerZone.IsPlayerDyingInZone(killedPlayer)))
			{
				this.BufferZoneContainer_0.InnerZone.ChangeZoneInteractionAvailability(false, EBufferZoneData.DisableByPlayerDead);
			}
		}
	}

	// Token: 0x0600DDF5 RID: 56821 RVA: 0x0020AD75 File Offset: 0x00208F75
	public void method_3(string profileID, bool inZone)
	{
		if (this.Bool_1)
		{
			this.SetPlayerInZoneStatus(profileID, inZone);
		}
	}

	// Token: 0x0600DDF6 RID: 56822 RVA: 0x0020AD87 File Offset: 0x00208F87
	public void method_4(string profileID, bool status)
	{
		if (this.Bool_1)
		{
			this.BufferZoneContainer_0.InnerZone.ChangePlayerAccessStatus(profileID, status);
		}
	}

	// Token: 0x0600DDF7 RID: 56823 RVA: 0x0020ADA3 File Offset: 0x00208FA3
	public void DevSetPlayerAccessLevel(Player player, int levelAccess)
	{
	}

	// Token: 0x0600DDF8 RID: 56824 RVA: 0x0020ADA5 File Offset: 0x00208FA5
	public void DevResetPlayerUsageTime(Player player)
	{
	}

	// Token: 0x0600DDF9 RID: 56825 RVA: 0x0020ADA7 File Offset: 0x00208FA7
	public void ShowAlreadyHaveCustomersNotification()
	{
		NotificationManagerClass.DisplayNotification(this.Gclass2543_0);
	}

	// Token: 0x0600DDFA RID: 56826 RVA: 0x0020ADB4 File Offset: 0x00208FB4
	public void ShowGateNotAvailableNotification()
	{
		NotificationManagerClass.DisplayNotification(this.Gclass2544_0);
	}

	// Token: 0x0600DDFB RID: 56827 RVA: 0x0020ADC1 File Offset: 0x00208FC1
	public void ShowAccessDeniedNotification()
	{
		NotificationManagerClass.DisplayNotification(this.Gclass2545_0);
	}

	// Token: 0x0600DDFC RID: 56828 RVA: 0x0020ADCE File Offset: 0x00208FCE
	public void ShowUsageTimeEndedNotification()
	{
		NotificationManagerClass.DisplayNotification(this.Gclass2546_0);
	}

	// Token: 0x0600DDFD RID: 56829 RVA: 0x0020ADDB File Offset: 0x00208FDB
	public void ShowTimerRemindNotification()
	{
		NotificationManagerClass.DisplayNotification(this.Gclass2547_0);
	}

	// Token: 0x0600DDFE RID: 56830 RVA: 0x0020ADE8 File Offset: 0x00208FE8
	public void ShowGateKickAlarmNotification()
	{
		NotificationManagerClass.DisplayNotification(this.Gclass2548_0);
	}

	// Token: 0x0400A926 RID: 43302
	[CompilerGenerated]
	private static Action action_0;

	// Token: 0x0400A927 RID: 43303
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A928 RID: 43304
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400A929 RID: 43305
	[NonSerialized]
	public BackendConfigSettingsClass.GClass1743 Gclass1743_0;

	// Token: 0x0400A92A RID: 43306
	[NonSerialized]
	public BufferZoneContainer BufferZoneContainer_0;

	// Token: 0x0400A92B RID: 43307
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0 = new CancellationTokenSource();

	// Token: 0x0400A92C RID: 43308
	[NonSerialized]
	public GClass2543 Gclass2543_0 = new GClass2543();

	// Token: 0x0400A92D RID: 43309
	[NonSerialized]
	public GClass2544 Gclass2544_0 = new GClass2544();

	// Token: 0x0400A92E RID: 43310
	[NonSerialized]
	public GClass2545 Gclass2545_0 = new GClass2545();

	// Token: 0x0400A92F RID: 43311
	[NonSerialized]
	public GClass2546 Gclass2546_0 = new GClass2546();

	// Token: 0x0400A930 RID: 43312
	[NonSerialized]
	public GClass2547 Gclass2547_0 = new GClass2547();

	// Token: 0x0400A931 RID: 43313
	[NonSerialized]
	public GClass2548 Gclass2548_0 = new GClass2548();
}

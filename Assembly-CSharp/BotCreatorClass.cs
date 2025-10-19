using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using UnityEngine;

// Token: 0x0200078F RID: 1935
public class BotCreatorClass : IBotCreator
{
	// Token: 0x06004032 RID: 16434 RVA: 0x001A271B File Offset: 0x001A091B
	public BotCreatorClass(IBotGame game, GInterface21 profileCreator, Func<GameWorld, Profile, Vector3, Task<LocalPlayer>> playerCreator)
	{
		this.BotsLoading = 0;
		this.IbotGame_0 = game;
		this.Ginterface21_0 = profileCreator;
		this.Func_0 = playerCreator;
	}

	// Token: 0x06004033 RID: 16435 RVA: 0x0036CA30 File Offset: 0x0036AC30
	public Task method_0(BotCreationDataClass data, bool shallBeGroup, Action<BotOwner> callback, CancellationToken cancellationToken, bool withDelete)
	{
		BotCreatorClass.Struct111 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BotCreatorClass = this;
		@struct.data = data;
		@struct.shallBeGroup = shallBeGroup;
		@struct.callback = callback;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotCreatorClass.Struct111>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06004034 RID: 16436 RVA: 0x0036CA94 File Offset: 0x0036AC94
	public Task method_1(Profile profile, GClass682 position, bool shallBeGroup, Action<BotOwner> callback, CancellationToken cancellationToken)
	{
		BotCreatorClass.Struct112 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BotCreatorClass = this;
		@struct.profile = profile;
		@struct.position = position;
		@struct.shallBeGroup = shallBeGroup;
		@struct.callback = callback;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotCreatorClass.Struct112>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x17000A05 RID: 2565
	// (get) Token: 0x06004035 RID: 16437 RVA: 0x001A274A File Offset: 0x001A094A
	// (set) Token: 0x06004036 RID: 16438 RVA: 0x001A2752 File Offset: 0x001A0952
	public int BotsLoading { get; set; }

	// Token: 0x17000A06 RID: 2566
	// (get) Token: 0x06004037 RID: 16439 RVA: 0x001A275B File Offset: 0x001A095B
	public bool StartProfilesLoaded
	{
		get
		{
			return this.Ginterface21_0.StartProfilesLoaded;
		}
	}

	// Token: 0x17000A07 RID: 2567
	// (get) Token: 0x06004038 RID: 16440 RVA: 0x001A2768 File Offset: 0x001A0968
	public int BundlesLoading
	{
		get
		{
			return this.Ginterface21_0.BundlesLoading;
		}
	}

	// Token: 0x06004039 RID: 16441 RVA: 0x0036CB04 File Offset: 0x0036AD04
	public Task method_2(Profile profile, GClass682 bornInfo, Action<BotOwner> callback, bool isLocalGame, CancellationToken cancellationToken)
	{
		BotCreatorClass.Struct109 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BotCreatorClass = this;
		@struct.profile = profile;
		@struct.bornInfo = bornInfo;
		@struct.callback = callback;
		@struct.isLocalGame = isLocalGame;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotCreatorClass.Struct109>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600403A RID: 16442 RVA: 0x0036CB74 File Offset: 0x0036AD74
	public Task ActivateBot(BotCreationDataClass data, BotZone zone, bool shallBeGroup, Func<BotOwner, BotZone, BotsGroup> groupAction, Action<BotOwner> callback, CancellationToken cancellationToken)
	{
		BotCreatorClass.Struct108 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.BotCreatorClass = this;
		@struct.data = data;
		@struct.zone = zone;
		@struct.shallBeGroup = shallBeGroup;
		@struct.groupAction = groupAction;
		@struct.callback = callback;
		@struct.cancellationToken = cancellationToken;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotCreatorClass.Struct108>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600403B RID: 16443 RVA: 0x0036CBEC File Offset: 0x0036ADEC
	public Task ActivateBot(Profile profile, GClass682 position, BotZone zone, bool shallBeGroup, Func<BotOwner, BotZone, BotsGroup> groupAction, Action<BotOwner> callback, CancellationToken cancellationToken)
	{
		BotCreatorClass.Class563 @class = new BotCreatorClass.Class563();
		@class.BotCreatorClass = this;
		@class.zone = zone;
		@class.callback = callback;
		@class.groupAction = groupAction;
		return this.method_1(profile, position, shallBeGroup, new Action<BotOwner>(@class.method_0), cancellationToken);
	}

	// Token: 0x0600403C RID: 16444 RVA: 0x001A2775 File Offset: 0x001A0975
	public void FillBackupProfilesData(GClass406 resultCache)
	{
		this.Ginterface21_0.FillBackupProfilesData(resultCache);
	}

	// Token: 0x0600403D RID: 16445 RVA: 0x001A2783 File Offset: 0x001A0983
	public void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count)
	{
		this.Ginterface21_0.AddToTargetBackup(difficulty, role, count);
	}

	// Token: 0x0600403E RID: 16446 RVA: 0x0036CC38 File Offset: 0x0036AE38
	public void method_3(BotZone zone, BotOwner bot, Action<BotOwner> callback, Func<BotOwner, BotZone, BotsGroup> groupAction)
	{
		Player getPlayer = bot.GetPlayer;
		if (getPlayer != null && getPlayer.CharacterController != null)
		{
			getPlayer.CharacterController.isEnabled = true;
		}
		bot.GetPlayer.MovementContext.ResetFlying();
		AICoversData coversData = this.IbotGame_0.BotsController.CoversData;
		bool autoActivate = this.IbotGame_0.Status == GameStatus.Starting || this.IbotGame_0.Status == GameStatus.Started;
		bot.PreActivate(zone, this.IbotGame_0.GameDateTime, groupAction(bot, zone), coversData, autoActivate);
		this.method_5(bot, true);
		callback(bot);
	}

	// Token: 0x0600403F RID: 16447 RVA: 0x001A2793 File Offset: 0x001A0993
	public void method_4(Player player)
	{
		this.Dictionary_0.Add(player, player.GetComponentsInChildren<Renderer>().Where(new Func<Renderer, bool>(BotCreatorClass.Class561.class561_0.method_0)).ToList<Renderer>());
	}

	// Token: 0x06004040 RID: 16448 RVA: 0x0036CCD8 File Offset: 0x0036AED8
	public void method_5(BotOwner owner, bool @switch)
	{
		List<Renderer> list;
		if (this.Dictionary_0.TryGetValue(owner.GetPlayer, out list) && list != null)
		{
			foreach (Renderer renderer in list)
			{
				renderer.enabled = @switch;
			}
		}
	}

	// Token: 0x06004041 RID: 16449 RVA: 0x0036CD40 File Offset: 0x0036AF40
	public Task<Profile> GenerateProfile(BotCreationDataClass data, CancellationToken cancellationToken, bool withDelete)
	{
		BotCreatorClass.Struct110 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Profile>.Create();
		@struct.BotCreatorClass = this;
		@struct.data = data;
		@struct.cancellationToken = cancellationToken;
		@struct.withDelete = withDelete;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotCreatorClass.Struct110>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0400345D RID: 13405
	[NonSerialized]
	public IBotGame IbotGame_0;

	// Token: 0x0400345E RID: 13406
	[NonSerialized]
	public GInterface21 Ginterface21_0;

	// Token: 0x0400345F RID: 13407
	[NonSerialized]
	public Func<GameWorld, Profile, Vector3, Task<LocalPlayer>> Func_0;

	// Token: 0x04003460 RID: 13408
	[NonSerialized]
	public Dictionary<Player, List<Renderer>> Dictionary_0 = new Dictionary<Player, List<Renderer>>();

	// Token: 0x04003461 RID: 13409
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x020024C5 RID: 9413
	[CompilerGenerated]
	[Serializable]
	public class Class561
	{
		// Token: 0x06011567 RID: 71015 RVA: 0x0023432B File Offset: 0x0023252B
		public bool method_0(Renderer x)
		{
			return x.enabled;
		}

		// Token: 0x0400D974 RID: 55668
		public static readonly BotCreatorClass.Class561 class561_0 = new BotCreatorClass.Class561();

		// Token: 0x0400D975 RID: 55669
		public static Func<Renderer, bool> func_0;
	}

	// Token: 0x020024C6 RID: 9414
	[CompilerGenerated]
	public class Class562
	{
		// Token: 0x06011569 RID: 71017 RVA: 0x0023433B File Offset: 0x0023253B
		public void method_0(BotOwner bot)
		{
			bot.SpawnProfileData = this.data._profileData;
			this.BotCreatorClass.method_3(this.zone, bot, this.callback, this.groupAction);
		}

		// Token: 0x0400D976 RID: 55670
		public BotCreationDataClass data;

		// Token: 0x0400D977 RID: 55671
		public BotCreatorClass BotCreatorClass;

		// Token: 0x0400D978 RID: 55672
		public BotZone zone;

		// Token: 0x0400D979 RID: 55673
		public Action<BotOwner> callback;

		// Token: 0x0400D97A RID: 55674
		public Func<BotOwner, BotZone, BotsGroup> groupAction;
	}

	// Token: 0x020024C7 RID: 9415
	[CompilerGenerated]
	public class Class563
	{
		// Token: 0x0601156B RID: 71019 RVA: 0x00234374 File Offset: 0x00232574
		public void method_0(BotOwner bot)
		{
			this.BotCreatorClass.method_3(this.zone, bot, this.callback, this.groupAction);
		}

		// Token: 0x0400D97B RID: 55675
		public BotCreatorClass BotCreatorClass;

		// Token: 0x0400D97C RID: 55676
		public BotZone zone;

		// Token: 0x0400D97D RID: 55677
		public Action<BotOwner> callback;

		// Token: 0x0400D97E RID: 55678
		public Func<BotOwner, BotZone, BotsGroup> groupAction;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using ComponentAce.Compression.Libs.zlib;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x0200178F RID: 6031
public class ObservedPlayerControllerClass : GInterface317, IDisposable
{
	// Token: 0x17001E36 RID: 7734
	// (get) Token: 0x0600BE06 RID: 48646 RVA: 0x001F61B1 File Offset: 0x001F43B1
	// (set) Token: 0x0600BE07 RID: 48647 RVA: 0x001F61B9 File Offset: 0x001F43B9
	public int Id { get; set; }

	// Token: 0x17001E37 RID: 7735
	// (get) Token: 0x0600BE08 RID: 48648 RVA: 0x001F61C2 File Offset: 0x001F43C2
	// (set) Token: 0x0600BE09 RID: 48649 RVA: 0x001F61CA File Offset: 0x001F43CA
	public ObservedPlayerView PlayerView { get; set; }

	// Token: 0x17001E38 RID: 7736
	// (get) Token: 0x0600BE0A RID: 48650 RVA: 0x001F61D3 File Offset: 0x001F43D3
	// (set) Token: 0x0600BE0B RID: 48651 RVA: 0x001F61DB File Offset: 0x001F43DB
	public GStruct341 Model { get; set; }

	// Token: 0x17001E39 RID: 7737
	// (get) Token: 0x0600BE0C RID: 48652 RVA: 0x001F61E4 File Offset: 0x001F43E4
	// (set) Token: 0x0600BE0D RID: 48653 RVA: 0x001F61EC File Offset: 0x001F43EC
	public GClass919 Culling { get; set; }

	// Token: 0x17001E3A RID: 7738
	// (get) Token: 0x0600BE0E RID: 48654 RVA: 0x001F61F5 File Offset: 0x001F43F5
	// (set) Token: 0x0600BE0F RID: 48655 RVA: 0x001F61FD File Offset: 0x001F43FD
	public GClass2980 MovementController { get; set; }

	// Token: 0x17001E3B RID: 7739
	// (get) Token: 0x0600BE10 RID: 48656 RVA: 0x001F6206 File Offset: 0x001F4406
	// (set) Token: 0x0600BE11 RID: 48657 RVA: 0x001F620E File Offset: 0x001F440E
	public GClass3076 Interpolator { get; set; }

	// Token: 0x17001E3C RID: 7740
	// (get) Token: 0x0600BE12 RID: 48658 RVA: 0x001F6217 File Offset: 0x001F4417
	// (set) Token: 0x0600BE13 RID: 48659 RVA: 0x001F621F File Offset: 0x001F441F
	public HandsControllerClass HandsController { get; set; }

	// Token: 0x17001E3D RID: 7741
	// (get) Token: 0x0600BE14 RID: 48660 RVA: 0x001F6228 File Offset: 0x001F4428
	// (set) Token: 0x0600BE15 RID: 48661 RVA: 0x001F6230 File Offset: 0x001F4430
	public ObservedPlayerAudioController AudioController { get; set; }

	// Token: 0x17001E3E RID: 7742
	// (get) Token: 0x0600BE16 RID: 48662 RVA: 0x001F6239 File Offset: 0x001F4439
	// (set) Token: 0x0600BE17 RID: 48663 RVA: 0x001F6241 File Offset: 0x001F4441
	public GClass2974 InfoContainer { get; set; }

	// Token: 0x17001E3F RID: 7743
	// (get) Token: 0x0600BE18 RID: 48664 RVA: 0x001F624A File Offset: 0x001F444A
	// (set) Token: 0x0600BE19 RID: 48665 RVA: 0x001F6252 File Offset: 0x001F4452
	public GClass921 HealthController { get; set; }

	// Token: 0x17001E40 RID: 7744
	// (get) Token: 0x0600BE1A RID: 48666 RVA: 0x001F625B File Offset: 0x001F445B
	// (set) Token: 0x0600BE1B RID: 48667 RVA: 0x001F6263 File Offset: 0x001F4463
	public ObservedPlayerVoIP VoIPController { get; set; }

	// Token: 0x17001E41 RID: 7745
	// (get) Token: 0x0600BE1C RID: 48668 RVA: 0x001F626C File Offset: 0x001F446C
	// (set) Token: 0x0600BE1D RID: 48669 RVA: 0x001F6274 File Offset: 0x001F4474
	public GClass2955 ArmorInfoController { get; set; }

	// Token: 0x17001E42 RID: 7746
	// (get) Token: 0x0600BE1E RID: 48670 RVA: 0x001F627D File Offset: 0x001F447D
	// (set) Token: 0x0600BE1F RID: 48671 RVA: 0x001F6285 File Offset: 0x001F4485
	public GClass2961 EquipmentViewController { get; set; }

	// Token: 0x17001E43 RID: 7747
	// (get) Token: 0x0600BE20 RID: 48672 RVA: 0x001F628E File Offset: 0x001F448E
	// (set) Token: 0x0600BE21 RID: 48673 RVA: 0x001F6296 File Offset: 0x001F4496
	public TriggerColliderSearcher TriggerColliderSearcher { get; set; }

	// Token: 0x17001E44 RID: 7748
	// (get) Token: 0x0600BE22 RID: 48674 RVA: 0x001F629F File Offset: 0x001F449F
	// (set) Token: 0x0600BE23 RID: 48675 RVA: 0x001F62A7 File Offset: 0x001F44A7
	public GClass3386 InventoryController { get; set; }

	// Token: 0x17001E45 RID: 7749
	// (get) Token: 0x0600BE24 RID: 48676 RVA: 0x001F62B0 File Offset: 0x001F44B0
	public GClass2981 StateContext
	{
		get
		{
			return this.MovementController.ObservedPlayerStateContext;
		}
	}

	// Token: 0x0600BE25 RID: 48677 RVA: 0x0053415C File Offset: 0x0053235C
	public static Task<TObservedPlayerController> CreateInstance<TObservedPlayerController, TObservedPlayerView>(int id, GStruct330 message) where TObservedPlayerController : ObservedPlayerControllerClass, new() where TObservedPlayerView : ObservedPlayerView
	{
		ObservedPlayerControllerClass.Struct821<TObservedPlayerController, TObservedPlayerView> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<TObservedPlayerController>.Create();
		@struct.id = id;
		@struct.message = message;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ObservedPlayerControllerClass.Struct821<TObservedPlayerController, TObservedPlayerView>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE26 RID: 48678 RVA: 0x005341A8 File Offset: 0x005323A8
	public static Task smethod_0(byte[] prefabsData, byte[] customizationsData)
	{
		ObservedPlayerControllerClass.Struct822 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.prefabsData = prefabsData;
		@struct.customizationsData = customizationsData;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<ObservedPlayerControllerClass.Struct822>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE27 RID: 48679 RVA: 0x005341F4 File Offset: 0x005323F4
	public static T smethod_1<T>(int id, ObservedPlayerView player, GStruct341 model, GStruct330 spawnMessage) where T : ObservedPlayerControllerClass, new()
	{
		T t = Activator.CreateInstance<T>();
		t.Id = id;
		t.PlayerView = player;
		t.Model = model;
		player.SetController(t);
		t.HealthController = new GClass921(player);
		t.ArmorInfoController = new GClass2955();
		t.ArmorInfoController.Initialize(spawnMessage);
		GClass2953 animationStateHashDictionary = new GClass2953(player.GetBodyAnimatorCommon().GetBehaviours<IPlayerStateContainerBehaviour>());
		t.Interpolator = new GClass3076(GClass3074.DefaultRemoteFramerate, GClass3074.DefaultOptions);
		t.InfoContainer = new GClass2974();
		t.InfoContainer.SetUpSpawnInfo(spawnMessage);
		t.Culling = new GClass919(player, animationStateHashDictionary);
		t.HandsController = new HandsControllerClass(player, t.InfoContainer, t.Culling);
		GClass2981 context = new GClass2981(player, t.HandsController);
		IPlayerStateContainerBehaviour[] behaviours = player.GetBodyAnimatorCommon().GetBehaviours<IPlayerStateContainerBehaviour>();
		t.MovementController = new GClass2980(behaviours, context, model.Movement);
		t.Gclass2956_0 = new GClass2956(player, model.PlayerAnimatorModel);
		t.Culling.Initialize(t.HandsController, player.PlayerBones);
		GClass2975 profile = new GClass2975(t.InfoContainer, spawnMessage.Inventory);
		t.InventoryController = new GClass3386(player, profile, t.HandsController);
		Singleton<GameWorld>.Instance.RegisterPlayer(player);
		t.HandsController.CreateHandsController(spawnMessage.HandsController.HandControllerType, spawnMessage.HandsController.Item, Weapon.EMalfunctionState.None, "", true, 0, 1f, spawnMessage.HandsController.BipodActive, spawnMessage.HandsController.ReloadSpeed).HandleExceptions();
		t.HandsController.SetStationaryWeaponOnSpawn().HandleExceptions();
		PlayerPoolObject component = player.GetComponent<PlayerPoolObject>();
		t.VoIPController = player.gameObject.AddComponent<ObservedPlayerVoIP>();
		t.VoIPController.InitVoip(player, spawnMessage.VoIPState);
		t.AudioController = player.gameObject.AddComponent<ObservedPlayerAudioController>();
		t.AudioController.Initialize(player);
		t.Gclass2962_0 = new GClass2962();
		t.Gclass2962_0.Initialize(player);
		t.TriggerColliderSearcher = component.CharacterControllerSpawner.TriggerColliderSearcher;
		t.TriggerColliderSearcher = player.GetComponent<PlayerPoolObject>().CharacterControllerSpawner.TriggerColliderSearcher;
		t.TriggerColliderSearcher.ConnectToCharacterController(player.CharacterController);
		t.TriggerColliderSearcher.IsEnabled = true;
		t.EquipmentViewController = new GClass2961();
		t.EquipmentViewController.Initialize(player.PlayerBody, t.HandsController, t.InventoryController, spawnMessage, player);
		t.HandsController.Initialize();
		player.BundleAnimationBones.InitPlayerControllerVariables();
		if (ObservedPlayerControllerClass.Int_1 == 0)
		{
			ObservedPlayerControllerClass.Int_1 = 1;
			t.Int_2 = 1;
		}
		else
		{
			ObservedPlayerControllerClass.Int_1 = 0;
			t.Int_2 = 0;
		}
		t.PlayerView.SetMounting(spawnMessage.MountingMessage);
		return t;
	}

	// Token: 0x0600BE28 RID: 48680 RVA: 0x00534574 File Offset: 0x00532774
	public void ManualUpdate()
	{
		GClass2960 gclass2960_ = this.Gclass2960_0;
		if (gclass2960_ != null)
		{
			gclass2960_.ManulUpdate(Time.deltaTime);
		}
		if (this.HealthController.IsAlive && !this.Bool_0)
		{
			if (Time.frameCount % 2 == this.Int_2)
			{
				this.TriggerColliderSearcher.ManualUpdate(Time.deltaTime, this.Culling.IsCloseToMyPlayerCamera);
			}
			this.Culling.ManualUpdate(Time.deltaTime);
			return;
		}
	}

	// Token: 0x0600BE29 RID: 48681 RVA: 0x005345E8 File Offset: 0x005327E8
	public void Apply(GStruct341 nextModel)
	{
		if (this.Bool_0)
		{
			return;
		}
		if (!this.HealthController.IsAlive)
		{
			for (int i = 0; i < nextModel.CommandsCount; i++)
			{
				this.method_0(nextModel.Commands[i]);
			}
			return;
		}
		nextModel.PlayerAnimatorModel = this.MovementController.ObservedPlayerStateContext.ProcessState(nextModel.PlayerAnimatorModel, nextModel.Movement);
		this.MovementController.Apply(nextModel.Movement);
		this.Culling.Apply(nextModel.Movement);
		this.Gclass2956_0.Apply(nextModel.PlayerAnimatorModel, nextModel.Movement);
		this.HealthController.Apply(nextModel.Movement);
		this.AudioController.ApplyMovementModel(nextModel.Movement);
		this.Model = nextModel;
		for (int j = 0; j < nextModel.CommandsCount; j++)
		{
			this.Execute(nextModel.Commands[j]);
		}
		this.HandsController.ApplyMovementModel(nextModel.Movement);
		this.AudioController.ManualUpdate();
		this.MovementController.ManualUpdate();
		this.HandsController.ManualUpdate();
		this.PlayerView.WorldTime = nextModel.WorldTime;
	}

	// Token: 0x0600BE2A RID: 48682 RVA: 0x00534714 File Offset: 0x00532914
	public void ApplyDeath(GClass2806 packet)
	{
		this.method_2();
		this.InventoryController.ApplyDeath(packet);
		this.HealthController.ApplyDeath(packet);
		this.HandsController.ApplyDeath();
		this.AudioController.ApplyDeath(packet);
		this.EquipmentViewController.ApplyDeath();
		this.method_1();
	}

	// Token: 0x0600BE2B RID: 48683 RVA: 0x001F62BD File Offset: 0x001F44BD
	public void method_0(ICommandMessage command)
	{
		this.EquipmentViewController.Execute(command);
		this.HealthController.Execute(command);
		this.HandsController.Execute(command);
	}

	// Token: 0x0600BE2C RID: 48684 RVA: 0x00534768 File Offset: 0x00532968
	public void Execute(ICommandMessage command)
	{
		if (this.Bool_0)
		{
			return;
		}
		this.InventoryController.Execute(command);
		this.HealthController.Execute(command);
		this.MovementController.Execute(command);
		this.HandsController.Execute(command);
		this.AudioController.Execute(command);
		this.InfoContainer.Execute(command);
		this.VoIPController.Execute(command);
		this.Gclass2962_0.Execute(command);
		this.Gclass2956_0.Execute(command);
		this.ArmorInfoController.Execute(command);
		this.EquipmentViewController.Execute(command);
		this.PlayerView.Execute(command);
	}

	// Token: 0x0600BE2D RID: 48685 RVA: 0x001F62E3 File Offset: 0x001F44E3
	public void method_1()
	{
		this.Gclass2960_0 = new GClass2960(this.PlayerView, this.HealthController.PlayerCorpse, this.HandsController);
	}

	// Token: 0x0600BE2E RID: 48686 RVA: 0x00534810 File Offset: 0x00532A10
	public void method_2()
	{
		this.TriggerColliderSearcher.IsEnabled = false;
		this.Culling.DisableCullingOnDead();
		GStruct341 model = this.Model;
		model.IsNeedProcessMovement = false;
		this.Model = model;
	}

	// Token: 0x0600BE2F RID: 48687 RVA: 0x0053484C File Offset: 0x00532A4C
	public void Dispose()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Bool_0 = true;
		if (this.HandsController != null)
		{
			this.HandsController.ResetAnimatorOnDespawnHands();
			this.HandsController.DestroyHandsController();
			this.HandsController.Dispose();
		}
		if (this.EquipmentViewController != null)
		{
			this.EquipmentViewController.Dispose();
		}
		if (this.InventoryController != null)
		{
			this.InventoryController.Dispose();
		}
		GClass2960 gclass2960_ = this.Gclass2960_0;
		if (gclass2960_ != null)
		{
			gclass2960_.Dispose();
		}
		if (this.PlayerView != null)
		{
			this.PlayerView.Dispose();
		}
		if (this.AudioController != null)
		{
			this.AudioController.Dispose();
		}
		GClass919 culling = this.Culling;
		if (culling != null)
		{
			culling.Dispose();
		}
		if (this.VoIPController != null)
		{
			this.VoIPController.Dispose();
		}
		this.HandsController = null;
		this.EquipmentViewController = null;
		this.InventoryController = null;
		this.PlayerView = null;
		this.Culling = null;
		this.Gclass2960_0 = null;
	}

	// Token: 0x04009793 RID: 38803
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009794 RID: 38804
	[CompilerGenerated]
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;

	// Token: 0x04009795 RID: 38805
	[CompilerGenerated]
	[NonSerialized]
	public GStruct341 Gstruct341_0;

	// Token: 0x04009796 RID: 38806
	[CompilerGenerated]
	[NonSerialized]
	public GClass919 Gclass919_0;

	// Token: 0x04009797 RID: 38807
	[CompilerGenerated]
	[NonSerialized]
	public GClass2980 Gclass2980_0;

	// Token: 0x04009798 RID: 38808
	[CompilerGenerated]
	[NonSerialized]
	public GClass3076 Gclass3076_0;

	// Token: 0x04009799 RID: 38809
	[CompilerGenerated]
	[NonSerialized]
	public HandsControllerClass HandsControllerClass;

	// Token: 0x0400979A RID: 38810
	[CompilerGenerated]
	[NonSerialized]
	public ObservedPlayerAudioController ObservedPlayerAudioController_0;

	// Token: 0x0400979B RID: 38811
	[CompilerGenerated]
	[NonSerialized]
	public GClass2974 Gclass2974_0;

	// Token: 0x0400979C RID: 38812
	[CompilerGenerated]
	[NonSerialized]
	public GClass921 Gclass921_0;

	// Token: 0x0400979D RID: 38813
	[CompilerGenerated]
	[NonSerialized]
	public ObservedPlayerVoIP ObservedPlayerVoIP_0;

	// Token: 0x0400979E RID: 38814
	[CompilerGenerated]
	[NonSerialized]
	public GClass2955 Gclass2955_0;

	// Token: 0x0400979F RID: 38815
	[CompilerGenerated]
	[NonSerialized]
	public GClass2961 Gclass2961_0;

	// Token: 0x040097A0 RID: 38816
	[CompilerGenerated]
	[NonSerialized]
	public TriggerColliderSearcher TriggerColliderSearcher_0;

	// Token: 0x040097A1 RID: 38817
	[CompilerGenerated]
	[NonSerialized]
	public GClass3386 Gclass3386_0;

	// Token: 0x040097A2 RID: 38818
	[NonSerialized]
	public GClass2962 Gclass2962_0;

	// Token: 0x040097A3 RID: 38819
	[NonSerialized]
	public GClass2956 Gclass2956_0;

	// Token: 0x040097A4 RID: 38820
	[NonSerialized]
	public GClass2960 Gclass2960_0;

	// Token: 0x040097A5 RID: 38821
	[NonSerialized]
	public static int Int_1;

	// Token: 0x040097A6 RID: 38822
	[NonSerialized]
	public int Int_2;

	// Token: 0x040097A7 RID: 38823
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002F59 RID: 12121
	[CompilerGenerated]
	public class Class2171
	{
		// Token: 0x060138E6 RID: 80102 RVA: 0x006CF4DC File Offset: 0x006CD6DC
		public ResourceKey[] method_0()
		{
			ObservedPlayerControllerClass.Class2172 @class = new ObservedPlayerControllerClass.Class2172();
			string json = SimpleZlib.Decompress(this.prefabsData, null);
			string json2 = SimpleZlib.Decompress(this.customizationsData, null);
			IEnumerable<ResourceKey> first = json.ParseJsonTo(Array.Empty<JsonConverter>());
			@class.solver = Singleton<CustomizationSolverClass>.Instance;
			IEnumerable<ResourceKey> second = json2.ParseJsonTo(Array.Empty<JsonConverter>()).Select(new Func<string, ResourceKey>(@class.method_0));
			return first.Concat(second).ToArray<ResourceKey>();
		}

		// Token: 0x0401052E RID: 66862
		public byte[] prefabsData;

		// Token: 0x0401052F RID: 66863
		public byte[] customizationsData;
	}

	// Token: 0x02002F5A RID: 12122
	[CompilerGenerated]
	public class Class2172
	{
		// Token: 0x060138E8 RID: 80104 RVA: 0x0024C5FA File Offset: 0x0024A7FA
		public ResourceKey method_0(string x)
		{
			return this.solver.GetBundle(x);
		}

		// Token: 0x04010530 RID: 66864
		public CustomizationSolverClass solver;
	}
}

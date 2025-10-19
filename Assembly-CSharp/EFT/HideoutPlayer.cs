using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012B8 RID: 4792
	[UsedImplicitly]
	public class HideoutPlayer : LocalPlayer
	{
		// Token: 0x060099FF RID: 39423 RVA: 0x001DE43D File Offset: 0x001DC63D
		public override void UpdateBreathStatus()
		{
			if (this.PointOfView == EPointOfView.FirstPerson)
			{
				base.UpdateBreathStatus();
				return;
			}
			if (this.Speaker.Busy)
			{
				this.Speaker.Shut();
			}
		}

		// Token: 0x170016F0 RID: 5872
		// (get) Token: 0x06009A00 RID: 39424 RVA: 0x001DE466 File Offset: 0x001DC666
		// (set) Token: 0x06009A01 RID: 39425 RVA: 0x001DE46E File Offset: 0x001DC66E
		public GClass3388 OriginalInventory { get; set; }

		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x06009A02 RID: 39426 RVA: 0x001DE477 File Offset: 0x001DC677
		public InventoryController ShootingRangeInventory
		{
			get
			{
				return this.playerInventoryController_0;
			}
		}

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x06009A03 RID: 39427 RVA: 0x001DE47F File Offset: 0x001DC67F
		// (set) Token: 0x06009A04 RID: 39428 RVA: 0x001DE487 File Offset: 0x001DC687
		public bool IsInPatrol { get; set; } = true;

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x06009A05 RID: 39429 RVA: 0x001DE490 File Offset: 0x001DC690
		// (set) Token: 0x06009A06 RID: 39430 RVA: 0x001DE498 File Offset: 0x001DC698
		public bool IsUpdateHideoutPlayerInventoryInProgress { get; set; }

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x06009A07 RID: 39431 RVA: 0x001DE4A1 File Offset: 0x001DC6A1
		public bool NightVisionActive
		{
			get
			{
				NightVisionComponent component = base.NightVisionObserver.Component;
				if (component == null || !component.Togglable.On)
				{
					ThermalVisionComponent component2 = base.ThermalVisionObserver.Component;
					return component2 != null && component2.Togglable.On;
				}
				return true;
			}
		}

		// Token: 0x170016F5 RID: 5877
		// (get) Token: 0x06009A08 RID: 39432 RVA: 0x001DE4DE File Offset: 0x001DC6DE
		// (set) Token: 0x06009A09 RID: 39433 RVA: 0x001DE4F6 File Offset: 0x001DC6F6
		public override EPointOfView PointOfView
		{
			get
			{
				PlayerBody playerBody = this._playerBody;
				if (playerBody == null)
				{
					return EPointOfView.ThirdPerson;
				}
				return playerBody.PointOfView.Value;
			}
			set
			{
				base.PointOfView = value;
				base.ThermalVisionObserver.Update();
				base.NightVisionObserver.Update();
			}
		}

		// Token: 0x170016F6 RID: 5878
		// (set) Token: 0x06009A0A RID: 39434 RVA: 0x001DE515 File Offset: 0x001DC715
		public bool VisorVisibility
		{
			set
			{
				if (CameraClass.Instance.VisorEffect != null)
				{
					CameraClass.Instance.VisorEffect.Visible = value;
				}
			}
		}

		// Token: 0x170016F7 RID: 5879
		// (get) Token: 0x06009A0B RID: 39435 RVA: 0x001DE539 File Offset: 0x001DC739
		public override InventoryController InventoryController
		{
			get
			{
				if (!this.bool_1)
				{
					return base.InventoryController;
				}
				return this.playerInventoryController_0;
			}
		}

		// Token: 0x06009A0C RID: 39436 RVA: 0x004CA70C File Offset: 0x004C890C
		public static Task<HideoutPlayer> Create(GameWorld gameWorld, int playerId, Vector3 position, Quaternion rotation, string layerName, string prefix, EPointOfView pointOfView, Profile profile, bool aiControl, EUpdateQueue updateQueue, Player.EUpdateMode armsUpdateMode, Player.EUpdateMode bodyUpdateMode, CharacterControllerSpawner.Mode characterControllerMode, Func<float> getSensitivity, Func<float> getAimingSensitivity, IStatisticsManager statisticsManager, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, AbstractPrestigeControllerClass prestigeController, GClass3619 dialogController, HealthControllerClass healthController, GClass3388 inventoryController)
		{
			HideoutPlayer.Struct561 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<HideoutPlayer>.Create();
			@struct.gameWorld = gameWorld;
			@struct.playerId = playerId;
			@struct.position = position;
			@struct.rotation = rotation;
			@struct.layerName = layerName;
			@struct.prefix = prefix;
			@struct.pointOfView = pointOfView;
			@struct.profile = profile;
			@struct.aiControl = aiControl;
			@struct.updateQueue = updateQueue;
			@struct.armsUpdateMode = armsUpdateMode;
			@struct.bodyUpdateMode = bodyUpdateMode;
			@struct.characterControllerMode = characterControllerMode;
			@struct.getSensitivity = getSensitivity;
			@struct.getAimingSensitivity = getAimingSensitivity;
			@struct.statisticsManager = statisticsManager;
			@struct.questController = questController;
			@struct.achievementsController = achievementsController;
			@struct.prestigeController = prestigeController;
			@struct.dialogController = dialogController;
			@struct.healthController = healthController;
			@struct.inventoryController = inventoryController;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutPlayer.Struct561>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009A0D RID: 39437 RVA: 0x004CA80C File Offset: 0x004C8A0C
		public override void CreateSlotObservers()
		{
			HideoutPlayer.Class1718 @class = new HideoutPlayer.Class1718();
			@class.hideoutPlayer_0 = this;
			base.ThermalVisionObserver = new HideoutPlayer.Class1309<ThermalVisionComponent>(base.Equipment.GetSlot(EquipmentSlot.Headwear), new Func<ThermalVisionComponent, ThermalVisionComponent>(@class.method_0), new Func<ThermalVisionComponent, Action, Action>(HideoutPlayer.Class1717.class1717_0.method_1));
			base.NightVisionObserver = new HideoutPlayer.Class1309<NightVisionComponent>(base.Equipment.GetSlot(EquipmentSlot.Headwear), new Func<NightVisionComponent, NightVisionComponent>(@class.method_1), new Func<NightVisionComponent, Action, Action>(HideoutPlayer.Class1717.class1717_0.method_2));
			base.FaceShieldObserver = new Player.GClass2059<FaceShieldComponent>(base.Equipment.GetSlot(EquipmentSlot.Headwear), new Func<FaceShieldComponent, Action, Action>(HideoutPlayer.Class1717.class1717_0.method_3));
			base.FaceCoverObserver = new Player.GClass2059<FaceShieldComponent>(base.Equipment.GetSlot(EquipmentSlot.FaceCover), new Func<FaceShieldComponent, Action, Action>(HideoutPlayer.Class1717.class1717_0.method_4));
			@class.tvUnsub = base.ThermalVisionObserver.Changed.Subscribe(new Action(this.method_168));
			@class.nvUnsub = base.NightVisionObserver.Changed.Subscribe(new Action(this.method_167));
			this.action_0 = new Action(@class.method_2);
		}

		// Token: 0x06009A0E RID: 39438 RVA: 0x004CA970 File Offset: 0x004C8B70
		public void method_167()
		{
			NightVisionComponent component = base.NightVisionObserver.Component;
			bool flag = component != null && component.Togglable.On;
			if (this.PointOfView != EPointOfView.FirstPerson)
			{
				NightVisionComponent itemComponent = base.NightVisionObserver.GetItemComponent();
				TogglableComponent togglableComponent;
				if (itemComponent != null)
				{
					if ((togglableComponent = itemComponent.Togglable) != null)
					{
						goto IL_58;
					}
				}
				ThermalVisionComponent itemComponent2 = base.ThermalVisionObserver.GetItemComponent();
				togglableComponent = ((itemComponent2 != null) ? itemComponent2.Togglable : null);
				IL_58:
				TogglableComponent togglableComponent2 = togglableComponent;
				if ((togglableComponent2 == null || togglableComponent2.On != flag) && togglableComponent2 != null)
				{
					togglableComponent2.ToggleSilent();
				}
				return;
			}
			if (base.ThermalVisionObserver.Component == null && ((component != this.nightVisionComponent_0 && this.nightVisionComponent_0.Togglable.On != flag) || (this.nightVisionComponent_1 != this.nightVisionComponent_0 && this.nightVisionComponent_1 != null && this.nightVisionComponent_0.Togglable.On)))
			{
				this.nightVisionComponent_0.Togglable.ToggleSilent();
			}
			this.nightVisionComponent_1 = component;
		}

		// Token: 0x06009A0F RID: 39439 RVA: 0x004CAA5C File Offset: 0x004C8C5C
		public void method_168()
		{
			if (this.PointOfView != EPointOfView.FirstPerson)
			{
				return;
			}
			ThermalVisionComponent component = base.ThermalVisionObserver.Component;
			bool flag = component != null && component.Togglable.On;
			if (this.nightVisionComponent_0.Togglable.On != flag)
			{
				if (component == null)
				{
					this.nightVisionComponent_0.Togglable.Toggle();
				}
				else
				{
					this.nightVisionComponent_0.Togglable.ToggleSilent();
				}
			}
			base.NightVisionObserver.Update();
		}

		// Token: 0x06009A10 RID: 39440 RVA: 0x004CAAD4 File Offset: 0x004C8CD4
		public void ToggleNightVision()
		{
			Player.GClass2059<ThermalVisionComponent> thermalVisionObserver = base.ThermalVisionObserver;
			ITogglableComponentContainer togglableComponentContainer = (thermalVisionObserver != null) ? thermalVisionObserver.Component : null;
			ITogglableComponentContainer togglableComponentContainer2 = togglableComponentContainer;
			NightVisionComponent nightVisionComponent;
			if (togglableComponentContainer2 == null)
			{
				Player.GClass2059<NightVisionComponent> nightVisionObserver = base.NightVisionObserver;
				if (nightVisionObserver != null)
				{
					if ((nightVisionComponent = nightVisionObserver.Component) != null)
					{
						goto IL_34;
					}
				}
			}
			else
			{
				nightVisionComponent = togglableComponentContainer2;
				if (togglableComponentContainer2 != null)
				{
					goto IL_34;
				}
			}
			return;
			IL_34:
			((ITogglableComponentContainer)nightVisionComponent).Togglable.Toggle();
		}

		// Token: 0x06009A11 RID: 39441 RVA: 0x004CAB20 File Offset: 0x004C8D20
		public override void OnGameSessionEnd(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			base.MovementContext.PhysicalConditionChanged -= base.ProceduralWeaponAnimation.PhysicalConditionUpdated;
			this._healthController.DiedEvent -= this.OnDead;
			this.OriginalInventory.UnregisterView(this);
			this.ExfilUnsubscribe();
			base.NightVisionObserver.Dispose();
			base.ThermalVisionObserver.Dispose();
			base.FaceShieldObserver.Dispose();
			base.FaceCoverObserver.Dispose();
			base.OnGameSessionEnd(exitStatus, pastTime, locationId, exitName);
		}

		// Token: 0x06009A12 RID: 39442 RVA: 0x004CABC0 File Offset: 0x004C8DC0
		public Task UpdateHideoutPlayerInventory()
		{
			HideoutPlayer.Struct566 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutPlayer_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutPlayer.Struct566>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009A13 RID: 39443 RVA: 0x004CAC04 File Offset: 0x004C8E04
		public Task ReleaseShootingRangeInventory()
		{
			HideoutPlayer.Struct564 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutPlayer_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutPlayer.Struct564>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009A14 RID: 39444 RVA: 0x004CAC48 File Offset: 0x004C8E48
		public void SetPatrol(bool patrol)
		{
			this.IsInPatrol = (patrol || !this.bool_1);
			IFirearmHandsController firearmHandsController = this.HandsController as IFirearmHandsController;
			if (firearmHandsController != null)
			{
				firearmHandsController.SetTriggerPressed(false);
			}
			base.MovementContext.BlockFirearms = this.IsInPatrol;
			if (this.IsInPatrol)
			{
				IFirearmHandsController firearmHandsController2 = this.HandsController as IFirearmHandsController;
				if (firearmHandsController2 != null)
				{
					firearmHandsController2.SetAim(false);
				}
			}
		}

		// Token: 0x06009A15 RID: 39445 RVA: 0x004CACB0 File Offset: 0x004C8EB0
		public Task method_169()
		{
			HideoutPlayer.Struct563 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutPlayer_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutPlayer.Struct563>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009A16 RID: 39446 RVA: 0x004CACF4 File Offset: 0x004C8EF4
		public static Task smethod_2(Profile profile, GDelegate62 yield)
		{
			HideoutPlayer.Struct565 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.profile = profile;
			@struct.yield = yield;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutPlayer.Struct565>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009A17 RID: 39447 RVA: 0x001DE550 File Offset: 0x001DC750
		public override void ExecuteSkill(Action action)
		{
		}

		// Token: 0x06009A18 RID: 39448 RVA: 0x001DE552 File Offset: 0x001DC752
		public override void ExecuteShotSkill(Item weapon)
		{
		}

		// Token: 0x06009A19 RID: 39449 RVA: 0x001DE554 File Offset: 0x001DC754
		public override void OnSkillLevelChanged(AbstractSkillClass skill)
		{
		}

		// Token: 0x06009A1A RID: 39450 RVA: 0x001DE556 File Offset: 0x001DC756
		public override void OnWeaponMastered(MasterSkillClass masterSkill)
		{
		}

		// Token: 0x06009A1B RID: 39451 RVA: 0x001DE558 File Offset: 0x001DC758
		public override void InitVaultingComponent(bool aiControlled)
		{
		}

		// Token: 0x06009A1C RID: 39452 RVA: 0x004CAD40 File Offset: 0x004C8F40
		[Conditional("DEBUG")]
		[Conditional("CONSOLE")]
		public void method_170()
		{
			HideoutPlayer.Struct562 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.hideoutPlayer_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<HideoutPlayer.Struct562>(ref @struct);
		}

		// Token: 0x06009A1E RID: 39454 RVA: 0x001DE580 File Offset: 0x001DC780
		[CompilerGenerated]
		public void method_171(Result<IHandsController> result)
		{
			if (result.Failed)
			{
				UnityEngine.Debug.LogError(result.Error);
			}
			this.IsUpdateHideoutPlayerInventoryInProgress = false;
		}

		// Token: 0x06009A1F RID: 39455 RVA: 0x001DE59E File Offset: 0x001DC79E
		[CompilerGenerated]
		public void method_172(Result<IHandsController> result)
		{
			if (result.Failed)
			{
				UnityEngine.Debug.LogError(result.Error);
			}
			this.IsUpdateHideoutPlayerInventoryInProgress = false;
		}

		// Token: 0x04007D7E RID: 32126
		private readonly NightVisionComponent nightVisionComponent_0 = new NightVisionComponent(null, new HideoutPlayer.GClass2352(), new TogglableComponent(null));

		// Token: 0x04007D7F RID: 32127
		private bool bool_1;

		// Token: 0x04007D80 RID: 32128
		private Player.PlayerInventoryController playerInventoryController_0;

		// Token: 0x04007D81 RID: 32129
		private Action action_0;

		// Token: 0x04007D82 RID: 32130
		private NightVisionComponent nightVisionComponent_1;

		// Token: 0x04007D83 RID: 32131
		[CompilerGenerated]
		private GClass3388 gclass3388_0;

		// Token: 0x04007D84 RID: 32132
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x04007D85 RID: 32133
		[CompilerGenerated]
		private bool bool_3;

		// Token: 0x02002C41 RID: 11329
		public class Class1309<T> : Player.GClass2059<T> where T : class, ITogglableComponentContainer<TogglableComponent>
		{
			// Token: 0x17003070 RID: 12400
			// (get) Token: 0x0601302B RID: 77867 RVA: 0x00246970 File Offset: 0x00244B70
			public override T Component
			{
				get
				{
					return this.Func_1(base.Component);
				}
			}

			// Token: 0x0601302C RID: 77868 RVA: 0x00246983 File Offset: 0x00244B83
			public Class1309(Slot slot, Func<T, T> togglableComponentGetter, Func<T, Action, Action> subscriber) : base(slot, subscriber)
			{
				this.Func_1 = togglableComponentGetter;
				base.Update();
			}

			// Token: 0x0400F976 RID: 63862
			[NonSerialized]
			public Func<T, T> Func_1;
		}

		// Token: 0x02002C42 RID: 11330
		public class GClass2352 : GInterface401
		{
			// Token: 0x17003071 RID: 12401
			// (get) Token: 0x0601302D RID: 77869 RVA: 0x0024699A File Offset: 0x00244B9A
			public float Intensity
			{
				get
				{
					return 1.17f;
				}
			}

			// Token: 0x17003072 RID: 12402
			// (get) Token: 0x0601302E RID: 77870 RVA: 0x002469A1 File Offset: 0x00244BA1
			public NightVisionComponent.EMask Mask
			{
				get
				{
					return NightVisionComponent.EMask.Binocular;
				}
			}

			// Token: 0x17003073 RID: 12403
			// (get) Token: 0x0601302F RID: 77871 RVA: 0x002469A4 File Offset: 0x00244BA4
			public float MaskSize
			{
				get
				{
					return 1.25f;
				}
			}

			// Token: 0x17003074 RID: 12404
			// (get) Token: 0x06013030 RID: 77872 RVA: 0x002469AB File Offset: 0x00244BAB
			public float NoiseIntensity
			{
				get
				{
					return 0.02f;
				}
			}

			// Token: 0x17003075 RID: 12405
			// (get) Token: 0x06013031 RID: 77873 RVA: 0x002469B2 File Offset: 0x00244BB2
			public float NoiseScale
			{
				get
				{
					return 5f;
				}
			}

			// Token: 0x17003076 RID: 12406
			// (get) Token: 0x06013032 RID: 77874 RVA: 0x002469B9 File Offset: 0x00244BB9
			public Color32 Color
			{
				get
				{
					return new Color32(121, 232, 121, byte.MaxValue);
				}
			}

			// Token: 0x17003077 RID: 12407
			// (get) Token: 0x06013033 RID: 77875 RVA: 0x002469CE File Offset: 0x00244BCE
			public float DiffuseIntensity
			{
				get
				{
					return 0f;
				}
			}
		}

		// Token: 0x02002C43 RID: 11331
		[CompilerGenerated]
		[Serializable]
		public class Class1717
		{
			// Token: 0x06013037 RID: 77879 RVA: 0x002469F1 File Offset: 0x00244BF1
			public void method_0()
			{
			}

			// Token: 0x06013038 RID: 77880 RVA: 0x002469F3 File Offset: 0x00244BF3
			public Action method_1(ThermalVisionComponent tv, Action handler)
			{
				return tv.Togglable.OnChanged.Subscribe(handler);
			}

			// Token: 0x06013039 RID: 77881 RVA: 0x00246A06 File Offset: 0x00244C06
			public Action method_2(NightVisionComponent nv, Action handler)
			{
				return nv.Togglable.OnChanged.Subscribe(handler);
			}

			// Token: 0x0601303A RID: 77882 RVA: 0x006ADC04 File Offset: 0x006ABE04
			public Action method_3(FaceShieldComponent fs, Action handler)
			{
				HideoutPlayer.Class1719 @class = new HideoutPlayer.Class1719();
				TogglableComponent togglable = fs.Togglable;
				@class.togglableSub = ((togglable != null) ? togglable.OnChanged.Subscribe(handler) : null);
				@class.hitSub = fs.HitsChanged.Subscribe(handler);
				return new Action(@class.method_0);
			}

			// Token: 0x0601303B RID: 77883 RVA: 0x006ADC54 File Offset: 0x006ABE54
			public Action method_4(FaceShieldComponent fs, Action handler)
			{
				HideoutPlayer.Class1720 @class = new HideoutPlayer.Class1720();
				TogglableComponent togglable = fs.Togglable;
				@class.togglableSub = ((togglable != null) ? togglable.OnChanged.Subscribe(handler) : null);
				@class.hitSub = fs.HitsChanged.Subscribe(handler);
				return new Action(@class.method_0);
			}

			// Token: 0x0400F977 RID: 63863
			public static readonly HideoutPlayer.Class1717 class1717_0 = new HideoutPlayer.Class1717();

			// Token: 0x0400F978 RID: 63864
			public static Action action_0;

			// Token: 0x0400F979 RID: 63865
			public static Func<ThermalVisionComponent, Action, Action> func_0;

			// Token: 0x0400F97A RID: 63866
			public static Func<NightVisionComponent, Action, Action> func_1;

			// Token: 0x0400F97B RID: 63867
			public static Func<FaceShieldComponent, Action, Action> func_2;

			// Token: 0x0400F97C RID: 63868
			public static Func<FaceShieldComponent, Action, Action> func_3;
		}

		// Token: 0x02002C44 RID: 11332
		[CompilerGenerated]
		public class Class1718
		{
			// Token: 0x0601303D RID: 77885 RVA: 0x00246A21 File Offset: 0x00244C21
			public ThermalVisionComponent method_0(ThermalVisionComponent originalThermalComponent)
			{
				if (this.hideoutPlayer_0.PointOfView != EPointOfView.FirstPerson)
				{
					return null;
				}
				return originalThermalComponent;
			}

			// Token: 0x0601303E RID: 77886 RVA: 0x006ADCA4 File Offset: 0x006ABEA4
			public NightVisionComponent method_1(NightVisionComponent originalNVComponent)
			{
				if (this.hideoutPlayer_0.PointOfView != EPointOfView.FirstPerson)
				{
					return this.hideoutPlayer_0.nightVisionComponent_0;
				}
				if (originalNVComponent != null)
				{
					return originalNVComponent;
				}
				Player.GClass2059<ThermalVisionComponent> thermalVisionObserver = this.hideoutPlayer_0.ThermalVisionObserver;
				if (((thermalVisionObserver != null) ? thermalVisionObserver.Component : null) != null)
				{
					return null;
				}
				return this.hideoutPlayer_0.nightVisionComponent_0;
			}

			// Token: 0x0601303F RID: 77887 RVA: 0x00246A33 File Offset: 0x00244C33
			public void method_2()
			{
				this.nvUnsub();
				this.tvUnsub();
			}

			// Token: 0x0400F97D RID: 63869
			public HideoutPlayer hideoutPlayer_0;

			// Token: 0x0400F97E RID: 63870
			public Action nvUnsub;

			// Token: 0x0400F97F RID: 63871
			public Action tvUnsub;
		}

		// Token: 0x02002C45 RID: 11333
		[CompilerGenerated]
		public class Class1719
		{
			// Token: 0x06013041 RID: 77889 RVA: 0x00246A53 File Offset: 0x00244C53
			public void method_0()
			{
				Action action = this.togglableSub;
				if (action != null)
				{
					action();
				}
				this.hitSub();
			}

			// Token: 0x0400F980 RID: 63872
			public Action togglableSub;

			// Token: 0x0400F981 RID: 63873
			public Action hitSub;
		}

		// Token: 0x02002C46 RID: 11334
		[CompilerGenerated]
		public class Class1720
		{
			// Token: 0x06013043 RID: 77891 RVA: 0x00246A79 File Offset: 0x00244C79
			public void method_0()
			{
				Action action = this.togglableSub;
				if (action != null)
				{
					action();
				}
				this.hitSub();
			}

			// Token: 0x0400F982 RID: 63874
			public Action togglableSub;

			// Token: 0x0400F983 RID: 63875
			public Action hitSub;
		}

		// Token: 0x02002C47 RID: 11335
		[CompilerGenerated]
		public class Class1721
		{
			// Token: 0x06013045 RID: 77893 RVA: 0x00246A9F File Offset: 0x00244C9F
			public bool method_0(Slot slot)
			{
				return slot.ID == this.playerSlot.ID;
			}

			// Token: 0x0400F984 RID: 63876
			public Slot playerSlot;
		}

		// Token: 0x02002C48 RID: 11336
		[CompilerGenerated]
		public class Class1722
		{
			// Token: 0x06013047 RID: 77895 RVA: 0x00246ABF File Offset: 0x00244CBF
			public void method_0(Result<GInterface198> setEmptyHandsResult)
			{
				this.handsAreEmpty = true;
			}

			// Token: 0x0400F985 RID: 63877
			public bool handsAreEmpty;
		}
	}
}

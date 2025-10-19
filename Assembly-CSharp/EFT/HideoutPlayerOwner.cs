using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UI.Hideout;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012B9 RID: 4793
	public class HideoutPlayerOwner : EftGamePlayerOwner
	{
		// Token: 0x1400023E RID: 574
		// (add) Token: 0x06009A20 RID: 39456 RVA: 0x004CAD78 File Offset: 0x004C8F78
		// (remove) Token: 0x06009A21 RID: 39457 RVA: 0x004CADB0 File Offset: 0x004C8FB0
		public event Action<bool> OnShootingRangeStatusChange
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_3;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_3;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400023F RID: 575
		// (add) Token: 0x06009A22 RID: 39458 RVA: 0x004CADE8 File Offset: 0x004C8FE8
		// (remove) Token: 0x06009A23 RID: 39459 RVA: 0x004CAE20 File Offset: 0x004C9020
		public event Action<HideoutArea> OnSelectArea
		{
			[CompilerGenerated]
			add
			{
				Action<HideoutArea> action = this.action_4;
				Action<HideoutArea> action2;
				do
				{
					action2 = action;
					Action<HideoutArea> value2 = (Action<HideoutArea>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<HideoutArea>>(ref this.action_4, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<HideoutArea> action = this.action_4;
				Action<HideoutArea> action2;
				do
				{
					action2 = action;
					Action<HideoutArea> value2 = (Action<HideoutArea>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<HideoutArea>>(ref this.action_4, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000240 RID: 576
		// (add) Token: 0x06009A24 RID: 39460 RVA: 0x004CAE58 File Offset: 0x004C9058
		// (remove) Token: 0x06009A25 RID: 39461 RVA: 0x004CAE90 File Offset: 0x004C9090
		public event Action<HideoutArea> OnSpecialAreaActionSelection
		{
			[CompilerGenerated]
			add
			{
				Action<HideoutArea> action = this.action_5;
				Action<HideoutArea> action2;
				do
				{
					action2 = action;
					Action<HideoutArea> value2 = (Action<HideoutArea>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<HideoutArea>>(ref this.action_5, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<HideoutArea> action = this.action_5;
				Action<HideoutArea> action2;
				do
				{
					action2 = action;
					Action<HideoutArea> value2 = (Action<HideoutArea>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<HideoutArea>>(ref this.action_5, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000241 RID: 577
		// (add) Token: 0x06009A26 RID: 39462 RVA: 0x004CAEC8 File Offset: 0x004C90C8
		// (remove) Token: 0x06009A27 RID: 39463 RVA: 0x004CAF00 File Offset: 0x004C9100
		public event Action OnToggleInfoIcons
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_6;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_6, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_6;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_6, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000242 RID: 578
		// (add) Token: 0x06009A28 RID: 39464 RVA: 0x004CAF38 File Offset: 0x004C9138
		// (remove) Token: 0x06009A29 RID: 39465 RVA: 0x004CAF70 File Offset: 0x004C9170
		public event Action OnExitQte
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_7;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_7, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_7;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_7, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x06009A2A RID: 39466 RVA: 0x001DE5BC File Offset: 0x001DC7BC
		// (set) Token: 0x06009A2B RID: 39467 RVA: 0x001DE5C4 File Offset: 0x001DC7C4
		public bool FirstPersonMode { get; set; } = true;

		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x06009A2C RID: 39468 RVA: 0x001DE5CD File Offset: 0x001DC7CD
		// (set) Token: 0x06009A2D RID: 39469 RVA: 0x001DE5D5 File Offset: 0x001DC7D5
		public HideoutPlayer HideoutPlayer { get; set; }

		// Token: 0x170016FA RID: 5882
		// (get) Token: 0x06009A2E RID: 39470 RVA: 0x001DE5DE File Offset: 0x001DC7DE
		// (set) Token: 0x06009A2F RID: 39471 RVA: 0x001DE5E6 File Offset: 0x001DC7E6
		public bool InShootingRange { get; set; }

		// Token: 0x170016FB RID: 5883
		// (get) Token: 0x06009A30 RID: 39472 RVA: 0x001DE5EF File Offset: 0x001DC7EF
		public bool AvailableForInteractions
		{
			get
			{
				return !this.InShootingRange && !this.HideoutPlayer.IsUpdateHideoutPlayerInventoryInProgress;
			}
		}

		// Token: 0x170016FC RID: 5884
		// (get) Token: 0x06009A31 RID: 39473 RVA: 0x001DE609 File Offset: 0x001DC809
		// (set) Token: 0x06009A32 RID: 39474 RVA: 0x001DE611 File Offset: 0x001DC811
		public bool FlashLightState { get; set; }

		// Token: 0x170016FD RID: 5885
		// (get) Token: 0x06009A33 RID: 39475 RVA: 0x001DE61A File Offset: 0x001DC81A
		// (set) Token: 0x06009A34 RID: 39476 RVA: 0x001DE622 File Offset: 0x001DC822
		public HideoutArea HideoutArea { get; set; }

		// Token: 0x170016FE RID: 5886
		// (get) Token: 0x06009A35 RID: 39477 RVA: 0x001DE62B File Offset: 0x001DC82B
		public override bool SetItemInHandsImmediately
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170016FF RID: 5887
		// (get) Token: 0x06009A36 RID: 39478 RVA: 0x001DE62E File Offset: 0x001DC82E
		// (set) Token: 0x06009A37 RID: 39479 RVA: 0x001DE636 File Offset: 0x001DC836
		public bool IsGuest { get; set; }

		// Token: 0x17001700 RID: 5888
		// (get) Token: 0x06009A38 RID: 39480 RVA: 0x001DE63F File Offset: 0x001DC83F
		// (set) Token: 0x06009A39 RID: 39481 RVA: 0x001DE647 File Offset: 0x001DC847
		public string HideoutOwnerAccountId { get; set; }

		// Token: 0x17001701 RID: 5889
		// (get) Token: 0x06009A3A RID: 39482 RVA: 0x001DE650 File Offset: 0x001DC850
		// (set) Token: 0x06009A3B RID: 39483 RVA: 0x001DE667 File Offset: 0x001DC867
		public override GInterface231 PlayerInputTranslator
		{
			get
			{
				if (!this.InShootingRange)
				{
					return this.ginterface231_1;
				}
				return base.PlayerInputTranslator;
			}
			set
			{
				base.PlayerInputTranslator = value;
			}
		}

		// Token: 0x17001702 RID: 5890
		// (get) Token: 0x06009A3C RID: 39484 RVA: 0x001DE670 File Offset: 0x001DC870
		// (set) Token: 0x06009A3D RID: 39485 RVA: 0x001DE687 File Offset: 0x001DC887
		public override GInterface232 HandsInputTranslator
		{
			get
			{
				if (!this.InShootingRange)
				{
					return this.ginterface232_1;
				}
				return base.HandsInputTranslator;
			}
			set
			{
				base.HandsInputTranslator = value;
			}
		}

		// Token: 0x06009A3E RID: 39486 RVA: 0x001DE690 File Offset: 0x001DC890
		public void EnterShootingRange()
		{
			if (this.HideoutPlayer.IsUpdateHideoutPlayerInventoryInProgress)
			{
				return;
			}
			if (this.FlashLightState)
			{
				this.method_31();
			}
			this.method_30(true, false).HandleExceptions();
		}

		// Token: 0x06009A3F RID: 39487 RVA: 0x004CAFA8 File Offset: 0x004C91A8
		public Task ExitShootingRange()
		{
			HideoutPlayerOwner.Struct567 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutPlayerOwner_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutPlayerOwner.Struct567>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009A40 RID: 39488 RVA: 0x004CAFEC File Offset: 0x004C91EC
		public void SetPointOfView(bool firstPerson)
		{
			if (this.FirstPersonMode == firstPerson && !this.bool_7)
			{
				return;
			}
			if (firstPerson)
			{
				GClass3681 voice = Singleton<CustomizationSolverClass>.Instance.GetVoice(base.Player.Profile.Customization[EBodyModelPart.Voice]);
				base.Player.Speaker.ReplaceVoice(base.Player.Profile.Info.Side, voice.Name);
			}
			this.bool_7 = false;
			this.FirstPersonMode = firstPerson;
			this.HideoutPlayer.VisorVisibility = this.FirstPersonMode;
			base.Player.BodyAnimatorCommon.enabled = this.FirstPersonMode;
			if (this.FirstPersonMode)
			{
				this.BattleUIScreenController.ShowScreen(EScreenState.Queued);
			}
			else if (!this.BattleUIScreenController.Closed)
			{
				this.BattleUIScreenController.CloseScreen();
			}
			GamePlayerOwner.SetIgnoreInput(!this.FirstPersonMode);
			base.Player.PointOfView = (this.FirstPersonMode ? EPointOfView.FirstPerson : EPointOfView.FreeCamera);
			this.method_32();
			this._headLightsValidator.SetPause(!this.FirstPersonMode);
			if (this.vector3_1 == Vector3.zero)
			{
				this.vector3_2 = base.Player.Transform.position;
				this.quaternion_1 = base.Player.TargetHandsRotation;
			}
			if (this.FirstPersonMode)
			{
				base.Player.Teleport(this.vector3_1, false);
				base.Player.MovementContext.Rotation = new Vector2(this.quaternion_0.eulerAngles.y, Mathf.DeltaAngle(0f, this.quaternion_0.eulerAngles.x));
				base.Player.MovementContext.CachedRotation = new Vector2(this.quaternion_0.eulerAngles.y, Mathf.DeltaAngle(0f, this.quaternion_0.eulerAngles.x));
				this.HideoutPlayer.SetPatrol(true);
			}
			else
			{
				this.vector3_1 = base.Player.Transform.position;
				this.quaternion_0 = base.Player.TargetHandsRotation;
				base.Player.Teleport(this.vector3_0, false);
			}
			Singleton<HideoutClass>.Instance.IsClientBusy = false;
		}

		// Token: 0x06009A41 RID: 39489 RVA: 0x004CB224 File Offset: 0x004C9424
		public void DecidePatrolStatus(bool force = false)
		{
			if (!force && this.HideoutPlayer.IsUpdateHideoutPlayerInventoryInProgress)
			{
				return;
			}
			Vector2 rotation = base.Player.MovementContext.Rotation;
			bool flag = rotation.x < -50f || rotation.x > 50f;
			if (!force && this.HideoutPlayer.IsInPatrol == flag)
			{
				return;
			}
			this.HideoutPlayer.SetPatrol(flag);
		}

		// Token: 0x06009A42 RID: 39490 RVA: 0x001DE6BB File Offset: 0x001DC8BB
		public void SelectArea(HideoutArea area)
		{
			Action<HideoutArea> action = this.action_4;
			if (action == null)
			{
				return;
			}
			action(area);
		}

		// Token: 0x06009A43 RID: 39491 RVA: 0x001DE6CE File Offset: 0x001DC8CE
		public void SelectSpecialAreaAction(HideoutArea area)
		{
			Action<HideoutArea> action = this.action_5;
			if (action == null)
			{
				return;
			}
			action(area);
		}

		// Token: 0x06009A44 RID: 39492 RVA: 0x001DE6E1 File Offset: 0x001DC8E1
		public void ExitQte()
		{
			Action action = this.action_7;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x06009A45 RID: 39493 RVA: 0x001DE6F3 File Offset: 0x001DC8F3
		public void HideoutAreaInteraction([CanBeNull] HideoutArea area, bool inSight)
		{
			if (area == this.HideoutArea || inSight)
			{
				this.HideoutArea = (inSight ? area : null);
				base.Player.SearchForInteractions();
			}
		}

		// Token: 0x06009A46 RID: 39494 RVA: 0x001DE71D File Offset: 0x001DC91D
		public override void vmethod_1()
		{
			if (base.State == PlayerOwner.EState.Started)
			{
				base.vmethod_1();
			}
		}

		// Token: 0x06009A47 RID: 39495 RVA: 0x004CB290 File Offset: 0x004C9490
		public override void Init()
		{
			base.Init();
			this.HideoutPlayer = (HideoutPlayer)base.Player;
			this.HideoutPlayer.SetEnvironment(this.HideoutPlayer.ProfileId, EnvironmentType.Indoor);
			this.method_30(false, true).HandleExceptions();
			base.Player.MovementContext.BlockFirearms = true;
		}

		// Token: 0x06009A48 RID: 39496 RVA: 0x001DE72E File Offset: 0x001DC92E
		public override void CreateInputTranslators()
		{
			this.ginterface232_1 = new Class1729();
			this.ginterface231_1 = new GClass2353();
			base.CreateInputTranslators();
		}

		// Token: 0x06009A49 RID: 39497 RVA: 0x001DE74C File Offset: 0x001DC94C
		public override void InitBattleUIScreen()
		{
			this.BattleUIScreenController = new EftBattleUIScreen.GClass3867(this);
		}

		// Token: 0x06009A4A RID: 39498 RVA: 0x001DE75A File Offset: 0x001DC95A
		public override void ShowBattleUIScreen()
		{
		}

		// Token: 0x06009A4B RID: 39499 RVA: 0x004CB2EC File Offset: 0x004C94EC
		public override void InteractionsChangedHandler()
		{
			GInterface177 ginterface = base.Player.InteractableObject;
			GInterface177 interactive;
			if ((interactive = ginterface) == null)
			{
				ginterface = base.Player.PlaceItemZone;
				if ((interactive = ginterface) == null)
				{
					ginterface = base.Player.ExfiltrationPoint;
					interactive = (ginterface ?? this.HideoutArea);
				}
			}
			ActionsReturnClass availableHideoutActions = GetActionsClass.GetAvailableHideoutActions(this, interactive);
			if (availableHideoutActions != null)
			{
				availableHideoutActions.DefaultSelected();
			}
			this.AvailableInteractionState.Value = availableHideoutActions;
		}

		// Token: 0x06009A4C RID: 39500 RVA: 0x004CB350 File Offset: 0x004C9550
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command <= ECommand.DisplayTimerAndExits)
			{
				if (command != ECommand.ToggleShooting)
				{
					if (command != ECommand.ToggleProne && command - ECommand.DisplayTimer > 1)
					{
						goto IL_58;
					}
				}
				else if (!this.HideoutPlayer.IsInPatrol)
				{
					goto IL_58;
				}
			}
			else if (command <= ECommand.DropBackpack)
			{
				if (command == ECommand.ToggleGoggles)
				{
					this.HideoutPlayer.ToggleNightVision();
					return InputNode.ETranslateResult.Ignore;
				}
				if (command != ECommand.DropBackpack)
				{
					goto IL_58;
				}
			}
			else
			{
				if (command == ECommand.ToggleHeadLight)
				{
					this.HideoutPlayer.SwitchHeadLights(true, false);
					return InputNode.ETranslateResult.Ignore;
				}
				if (command != ECommand.SwitchHeadLight)
				{
					goto IL_58;
				}
				this.HideoutPlayer.SwitchHeadLights(false, true);
				return InputNode.ETranslateResult.Ignore;
			}
			return InputNode.ETranslateResult.Ignore;
			IL_58:
			InputNode.ETranslateResult etranslateResult = base.TranslateCommand(command);
			if (etranslateResult != InputNode.ETranslateResult.Ignore)
			{
				return etranslateResult;
			}
			if (command == ECommand.ToggleAlternativeShooting)
			{
				if (!this.InShootingRange)
				{
					this.method_31();
				}
				return InputNode.ETranslateResult.Block;
			}
			if (command == ECommand.EndAlternativeShooting)
			{
				return InputNode.ETranslateResult.Block;
			}
			if (command != ECommand.ToggleInfo)
			{
				return InputNode.ETranslateResult.Ignore;
			}
			if (!this.InShootingRange)
			{
				Action action = this.action_6;
				if (action != null)
				{
					action();
				}
			}
			return InputNode.ETranslateResult.Block;
		}

		// Token: 0x06009A4D RID: 39501 RVA: 0x004CB41C File Offset: 0x004C961C
		public override bool TranslateInventoryScreenInput(ECommand command)
		{
			if (!command.IsCommand(ECommand.ToggleInventory))
			{
				return false;
			}
			if (this.InShootingRange)
			{
				return false;
			}
			this.ShowInventoryScreen(new Action(this.method_35), this.HideoutPlayer.HealthController, this.HideoutPlayer.OriginalInventory, this.HideoutPlayer.AbstractQuestControllerClass, this.HideoutPlayer.AbstractAchievementControllerClass, this.HideoutPlayer.AbstractPrestigeControllerClass, this.HideoutPlayer.OriginalInventory.Inventory.Stash, EInventoryTab.Unchanged, false);
			base.Player.SetInventoryOpened(true);
			return true;
		}

		// Token: 0x06009A4E RID: 39502 RVA: 0x004CB4AC File Offset: 0x004C96AC
		public override void ShowInventoryScreen(Action exitAction, IHealthController healthController, InventoryController controller, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, AbstractPrestigeControllerClass prestigeController, CompoundItem lootItem, EInventoryTab tab, bool showAsGridContent = false)
		{
			HideoutPlayerOwner.Class1723 @class = new HideoutPlayerOwner.Class1723();
			@class.hideoutPlayerOwner_0 = this;
			@class.exitAction = exitAction;
			Singleton<HideoutClass>.Instance.ShowInventoryScreen(new Action(@class.method_0));
		}

		// Token: 0x06009A4F RID: 39503 RVA: 0x004CB4E4 File Offset: 0x004C96E4
		public void ShowAreaItemsTransferScreen(EAreaType areaType, Action exitAction)
		{
			HideoutPlayerOwner.Class1724 @class = new HideoutPlayerOwner.Class1724();
			@class.hideoutPlayerOwner_0 = this;
			@class.exitAction = exitAction;
			Singleton<HideoutClass>.Instance.ShowAreaItemsTransferScreen(areaType, new Action(@class.method_0));
		}

		// Token: 0x06009A50 RID: 39504 RVA: 0x004CB51C File Offset: 0x004C971C
		public override bool TranslateExitScreenInput(ECommand command)
		{
			if (!command.IsCommand(ECommand.Escape))
			{
				return false;
			}
			if (base.Player.PointOfView != EPointOfView.FirstPerson)
			{
				return true;
			}
			if (this.InShootingRange)
			{
				this.ExitShootingRange().HandleExceptions();
				return true;
			}
			if (!this.BattleUIScreenController.Closed)
			{
				this.BattleUIScreenController.CloseScreen();
				this.SelectArea(null);
				return true;
			}
			return base.TranslateExitScreenInput(command);
		}

		// Token: 0x06009A51 RID: 39505 RVA: 0x001DE75C File Offset: 0x001DC95C
		public override GInterface231 PlayerInputTranslatorFactory(Player player)
		{
			return new Class1726(player);
		}

		// Token: 0x06009A52 RID: 39506 RVA: 0x001DE764 File Offset: 0x001DC964
		public override GInterface232 GrenadeInputTranslatorFactory(IHandsThrowController grenadeController)
		{
			return new Class1716(grenadeController);
		}

		// Token: 0x06009A53 RID: 39507 RVA: 0x004CB584 File Offset: 0x004C9784
		public Task method_30(bool status, bool forced = false)
		{
			HideoutPlayerOwner.Struct568 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutPlayerOwner_0 = this;
			@struct.status = status;
			@struct.forced = forced;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutPlayerOwner.Struct568>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009A54 RID: 39508 RVA: 0x001DE76C File Offset: 0x001DC96C
		public void method_31()
		{
			if (CameraClass.Instance.Flashlight == null)
			{
				return;
			}
			this.FlashLightState = !this.FlashLightState;
			this.method_32();
		}

		// Token: 0x06009A55 RID: 39509 RVA: 0x001DE796 File Offset: 0x001DC996
		public void method_32()
		{
			if (CameraClass.Instance.Flashlight == null)
			{
				return;
			}
			CameraClass.Instance.Flashlight.SetState(this.method_33());
		}

		// Token: 0x06009A56 RID: 39510 RVA: 0x001DE7C0 File Offset: 0x001DC9C0
		public bool method_33()
		{
			return !this.InShootingRange && this.FlashLightState;
		}

		// Token: 0x06009A57 RID: 39511 RVA: 0x004CB5D8 File Offset: 0x004C97D8
		public void method_34(bool hide)
		{
			this.HideoutPlayer.PlayerBones.HolsterPrimary.gameObject.SetActive(!hide);
			this.HideoutPlayer.PlayerBones.HolsterSecondary.gameObject.SetActive(!hide);
			Item containedItem = this.HideoutPlayer.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Backpack).ContainedItem;
			PlayerBody.EquipmentSlotClass slotViewByItem = this.HideoutPlayer.PlayerBody.GetSlotViewByItem(containedItem);
			if (slotViewByItem.ParentedModel.Value != null)
			{
				slotViewByItem.ParentedModel.Value.SetActive(!hide);
			}
		}

		// Token: 0x06009A58 RID: 39512 RVA: 0x004CB67C File Offset: 0x004C987C
		public void PrepareWorkout(RuntimeAnimatorController animatorController, Vector3 playerPosition, Vector3 playerRotation, Transform lDumbbell, Transform rDumbbell, QteHandleData.PropsData leftDumbbellData, QteHandleData.PropsData rightDumbbellData)
		{
			this.HideoutPlayer.CustomAnimationsAreProcessing = true;
			this.method_34(true);
			this.runtimeAnimatorController_0 = this.HideoutPlayer._animators[0].runtimeAnimatorController;
			this.HideoutPlayer._animators[0].runtimeAnimatorController = animatorController;
			this.HideoutPlayer._animators[0].enabled = true;
			this.HideoutPlayer.PlayerBody.UpdatePlayerRenders(EPointOfView.ThirdPerson, this.HideoutPlayer.Side);
			this.HideoutPlayer.PlayerBody.PointOfView.Value = EPointOfView.FreeCamera;
			base.Player.Teleport(playerPosition, false);
			base.Player.Transform.rotation = Quaternion.Euler(playerRotation);
			HideoutPlayerOwner.smethod_4(lDumbbell, base.Player.PlayerBones.LeftPalm, leftDumbbellData);
			HideoutPlayerOwner.smethod_4(rDumbbell, base.Player.PlayerBones.RightPalm, rightDumbbellData);
			this.HideoutPlayer.SetPatrol(true);
		}

		// Token: 0x06009A59 RID: 39513 RVA: 0x004CB770 File Offset: 0x004C9970
		public void StopWorkout()
		{
			this.HideoutPlayer.CustomAnimationsAreProcessing = false;
			this.method_34(false);
			base.Player.Teleport(this.vector3_1, false);
			this.HideoutPlayer._animators[0].runtimeAnimatorController = this.runtimeAnimatorController_0;
			this.HideoutPlayer._animators[0].Reset();
			IPlayerStateContainerBehaviour[] playerStates = BackendConfigAbstractClass.Config.UseSpiritPlayer ? this.HideoutPlayer.Spirit.BodyAnimatorWrapper.GetBehaviours<IPlayerStateContainerBehaviour>() : this.HideoutPlayer._animators[0].GetBehaviours<IPlayerStateContainerBehaviour>();
			this.HideoutPlayer.MovementContext.InitMovementStates(playerStates);
			this.DecidePatrolStatus(true);
		}

		// Token: 0x06009A5A RID: 39514 RVA: 0x004CB81C File Offset: 0x004C9A1C
		public void ResetBackupPosition()
		{
			this.vector3_1 = this.vector3_2;
			this.quaternion_0 = this.quaternion_1;
			base.Player.CameraContainer.transform.rotation = this.quaternion_0;
			base.Player.MovementContext.Rotation = new Vector2(this.quaternion_0.eulerAngles.y, Mathf.DeltaAngle(0f, this.quaternion_0.eulerAngles.x));
			base.Player.MovementContext.CachedRotation = new Vector2(this.quaternion_0.eulerAngles.y, Mathf.DeltaAngle(0f, this.quaternion_0.eulerAngles.x));
		}

		// Token: 0x06009A5B RID: 39515 RVA: 0x001DE7D2 File Offset: 0x001DC9D2
		public ValueTuple<Vector3, Quaternion> GetBackupPositionAndRotation()
		{
			return new ValueTuple<Vector3, Quaternion>(this.vector3_1, this.quaternion_0);
		}

		// Token: 0x06009A5C RID: 39516 RVA: 0x001DE7E5 File Offset: 0x001DC9E5
		public void SetGuest(bool isGuest, string ownerAccountId)
		{
			this.IsGuest = isGuest;
			this.HideoutOwnerAccountId = ownerAccountId;
		}

		// Token: 0x06009A5E RID: 39518 RVA: 0x001DE825 File Offset: 0x001DCA25
		[CompilerGenerated]
		public void method_35()
		{
			this.HideoutPlayer.SetInventoryOpened(false);
		}

		// Token: 0x06009A5F RID: 39519 RVA: 0x001DE833 File Offset: 0x001DCA33
		[CompilerGenerated]
		public static void smethod_4(Transform dumbbell, Transform parent, QteHandleData.PropsData transformData)
		{
			dumbbell.SetParent(parent);
			dumbbell.localPosition = transformData.Position;
			dumbbell.localRotation = Quaternion.Euler(transformData.Rotation);
		}

		// Token: 0x04007D86 RID: 32134
		private const int int_0 = 50;

		// Token: 0x04007D87 RID: 32135
		[CompilerGenerated]
		private Action<bool> action_3;

		// Token: 0x04007D88 RID: 32136
		[CompilerGenerated]
		private Action<HideoutArea> action_4;

		// Token: 0x04007D89 RID: 32137
		[CompilerGenerated]
		private Action<HideoutArea> action_5;

		// Token: 0x04007D8A RID: 32138
		[CompilerGenerated]
		private Action action_6;

		// Token: 0x04007D8B RID: 32139
		[CompilerGenerated]
		private Action action_7;

		// Token: 0x04007D8C RID: 32140
		private bool bool_6;

		// Token: 0x04007D8D RID: 32141
		private GInterface232 ginterface232_1;

		// Token: 0x04007D8E RID: 32142
		private GInterface231 ginterface231_1;

		// Token: 0x04007D8F RID: 32143
		private bool bool_7 = true;

		// Token: 0x04007D90 RID: 32144
		private readonly Vector3 vector3_0 = new Vector3(0f, -500f, 0f);

		// Token: 0x04007D91 RID: 32145
		private Vector3 vector3_1;

		// Token: 0x04007D92 RID: 32146
		private Quaternion quaternion_0;

		// Token: 0x04007D93 RID: 32147
		private Vector3 vector3_2;

		// Token: 0x04007D94 RID: 32148
		private Quaternion quaternion_1;

		// Token: 0x04007D95 RID: 32149
		private RuntimeAnimatorController runtimeAnimatorController_0;

		// Token: 0x04007D96 RID: 32150
		[CompilerGenerated]
		private bool bool_8;

		// Token: 0x04007D97 RID: 32151
		[CompilerGenerated]
		private HideoutPlayer hideoutPlayer_0;

		// Token: 0x04007D98 RID: 32152
		[CompilerGenerated]
		private bool bool_9;

		// Token: 0x04007D99 RID: 32153
		[CompilerGenerated]
		private bool bool_10;

		// Token: 0x04007D9A RID: 32154
		[CompilerGenerated]
		private HideoutArea hideoutArea_0;

		// Token: 0x04007D9B RID: 32155
		[CompilerGenerated]
		private bool bool_11;

		// Token: 0x04007D9C RID: 32156
		[CompilerGenerated]
		private string string_0;

		// Token: 0x02002C4F RID: 11343
		[CompilerGenerated]
		public class Class1723
		{
			// Token: 0x06013055 RID: 77909 RVA: 0x00246B24 File Offset: 0x00244D24
			public void method_0()
			{
				this.hideoutPlayerOwner_0.Player.UpdateInteractionCast();
				this.exitAction();
			}

			// Token: 0x0400F9BD RID: 63933
			public HideoutPlayerOwner hideoutPlayerOwner_0;

			// Token: 0x0400F9BE RID: 63934
			public Action exitAction;
		}

		// Token: 0x02002C50 RID: 11344
		[CompilerGenerated]
		public class Class1724
		{
			// Token: 0x06013057 RID: 77911 RVA: 0x00246B49 File Offset: 0x00244D49
			public void method_0()
			{
				this.hideoutPlayerOwner_0.Player.UpdateInteractionCast();
				this.exitAction();
			}

			// Token: 0x0400F9BF RID: 63935
			public HideoutPlayerOwner hideoutPlayerOwner_0;

			// Token: 0x0400F9C0 RID: 63936
			public Action exitAction;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using EFT.PrefabSettings;
using EFT.RocketLauncher;
using Microsoft.Extensions.Logging;
using UnityEngine;

// Token: 0x02001799 RID: 6041
public class HandsControllerClass : GInterface317, GInterface200
{
	// Token: 0x17001E4B RID: 7755
	// (get) Token: 0x0600BEA0 RID: 48800 RVA: 0x001F65CE File Offset: 0x001F47CE
	public static Item Item_0
	{
		get
		{
			return new GClass3365(MongoID.Generate(true), new GClass3247());
		}
	}

	// Token: 0x140002F7 RID: 759
	// (add) Token: 0x0600BEA1 RID: 48801 RVA: 0x00536FC8 File Offset: 0x005351C8
	// (remove) Token: 0x0600BEA2 RID: 48802 RVA: 0x00537000 File Offset: 0x00535200
	public event Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>> OnChangeInHandItem
	{
		[CompilerGenerated]
		add
		{
			Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>> action = this.action_0;
			Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>> action2;
			do
			{
				action2 = action;
				Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>> value2 = (Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>> action = this.action_0;
			Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>> action2;
			do
			{
				action2 = action;
				Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>> value2 = (Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002F8 RID: 760
	// (add) Token: 0x0600BEA3 RID: 48803 RVA: 0x00537038 File Offset: 0x00535238
	// (remove) Token: 0x0600BEA4 RID: 48804 RVA: 0x00537070 File Offset: 0x00535270
	public event Action OnUnequipWeaponFromDeadBody
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002F9 RID: 761
	// (add) Token: 0x0600BEA5 RID: 48805 RVA: 0x005370A8 File Offset: 0x005352A8
	// (remove) Token: 0x0600BEA6 RID: 48806 RVA: 0x005370E0 File Offset: 0x005352E0
	public event Action<Item> OnWeaponOut
	{
		[CompilerGenerated]
		add
		{
			Action<Item> action = this.action_2;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Item> action = this.action_2;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001E4C RID: 7756
	// (get) Token: 0x0600BEA7 RID: 48807 RVA: 0x001F65E5 File Offset: 0x001F47E5
	public WeaponPrefab CurrentWeaponPrefab
	{
		get
		{
			return this.WeaponPrefab_0;
		}
	}

	// Token: 0x17001E4D RID: 7757
	// (get) Token: 0x0600BEA8 RID: 48808 RVA: 0x001F65ED File Offset: 0x001F47ED
	public Item ItemInHands
	{
		get
		{
			return this.Item_0_1;
		}
	}

	// Token: 0x17001E4E RID: 7758
	// (get) Token: 0x0600BEA9 RID: 48809 RVA: 0x001F65F5 File Offset: 0x001F47F5
	public EHandsControllerType CurrentHandsControllerType
	{
		get
		{
			return this.EhandsControllerType_0;
		}
	}

	// Token: 0x17001E4F RID: 7759
	// (get) Token: 0x0600BEAA RID: 48810 RVA: 0x001F65FD File Offset: 0x001F47FD
	public bool IsWeaponTriggerPressing
	{
		get
		{
			return this.Bool_1 && this.Boolean_0;
		}
	}

	// Token: 0x17001E50 RID: 7760
	// (get) Token: 0x0600BEAB RID: 48811 RVA: 0x001F660F File Offset: 0x001F480F
	public GClass2954 BundleAnimationBones
	{
		get
		{
			return this.Gclass2954_0;
		}
	}

	// Token: 0x140002FA RID: 762
	// (add) Token: 0x0600BEAC RID: 48812 RVA: 0x00537118 File Offset: 0x00535318
	// (remove) Token: 0x0600BEAD RID: 48813 RVA: 0x00537150 File Offset: 0x00535350
	public event Action BreakLoop
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001E51 RID: 7761
	// (get) Token: 0x0600BEAE RID: 48814 RVA: 0x001F6617 File Offset: 0x001F4817
	public Weapon Weapon
	{
		get
		{
			return this.ItemInHands as Weapon;
		}
	}

	// Token: 0x17001E52 RID: 7762
	// (get) Token: 0x0600BEAF RID: 48815 RVA: 0x001F6624 File Offset: 0x001F4824
	public WeaponSoundPlayer WeaponSoundPlayer
	{
		get
		{
			return this.BaseSoundPlayer_0 as WeaponSoundPlayer;
		}
	}

	// Token: 0x17001E53 RID: 7763
	// (get) Token: 0x0600BEB0 RID: 48816 RVA: 0x001F6631 File Offset: 0x001F4831
	public float ErgonomicWeight
	{
		get
		{
			return this.Gclass849_0.Value;
		}
	}

	// Token: 0x17001E54 RID: 7764
	// (get) Token: 0x0600BEB1 RID: 48817 RVA: 0x001F663E File Offset: 0x001F483E
	public float TotalErgonomics
	{
		get
		{
			return this.Gclass849_1.Value;
		}
	}

	// Token: 0x17001E55 RID: 7765
	// (get) Token: 0x0600BEB2 RID: 48818 RVA: 0x001F664B File Offset: 0x001F484B
	public BifacialTransform CurrentFireport
	{
		get
		{
			return this.PlayerBones_0.Fireport;
		}
	}

	// Token: 0x17001E56 RID: 7766
	// (get) Token: 0x0600BEB3 RID: 48819 RVA: 0x001F6658 File Offset: 0x001F4858
	public bool MouseLookControl
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17001E57 RID: 7767
	// (get) Token: 0x0600BEB4 RID: 48820 RVA: 0x001F665B File Offset: 0x001F485B
	public GameObject ItemGameObject
	{
		get
		{
			return this.GameObject_0;
		}
	}

	// Token: 0x17001E58 RID: 7768
	// (get) Token: 0x0600BEB5 RID: 48821 RVA: 0x001F6663 File Offset: 0x001F4863
	public ObservedPlayerView PlayerView
	{
		get
		{
			return this.ObservedPlayerView_0;
		}
	}

	// Token: 0x17001E59 RID: 7769
	// (get) Token: 0x0600BEB6 RID: 48822 RVA: 0x001F666B File Offset: 0x001F486B
	public bool IsInventoryOpen
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17001E5A RID: 7770
	// (get) Token: 0x0600BEB7 RID: 48823 RVA: 0x001F6673 File Offset: 0x001F4873
	public bool InReloadOperation
	{
		get
		{
			return this.Bool_5;
		}
	}

	// Token: 0x0600BEB8 RID: 48824 RVA: 0x001F667B File Offset: 0x001F487B
	public bool FirearmInHands()
	{
		return this.CurrentHandsControllerType == EHandsControllerType.Firearm;
	}

	// Token: 0x17001E5B RID: 7771
	// (get) Token: 0x0600BEB9 RID: 48825 RVA: 0x00537188 File Offset: 0x00535388
	public Vector3 KnifeGlobalSwingDirection
	{
		get
		{
			GClass2967 gclass = this.Gclass2963_0 as GClass2967;
			if (gclass != null)
			{
				return gclass.GlobalSwingDirection;
			}
			return Vector3.zero;
		}
	}

	// Token: 0x17001E5C RID: 7772
	// (get) Token: 0x0600BEBA RID: 48826 RVA: 0x001F6686 File Offset: 0x001F4886
	// (set) Token: 0x0600BEBB RID: 48827 RVA: 0x001F668E File Offset: 0x001F488E
	public bool Boolean_0
	{
		get
		{
			return this.Bool_2;
		}
		set
		{
			if (this.Bool_2 && !value)
			{
				Action action = this.action_3;
				if (action != null)
				{
					action();
				}
			}
			this.Bool_2 = value;
		}
	}

	// Token: 0x17001E5D RID: 7773
	// (get) Token: 0x0600BEBC RID: 48828 RVA: 0x001F66B3 File Offset: 0x001F48B3
	public FirearmsAnimator FirearmsAnimator_0
	{
		get
		{
			if (!(this.WeaponPrefab_0 != null))
			{
				return null;
			}
			return this.WeaponPrefab_0.FirearmsAnimator;
		}
	}

	// Token: 0x0600BEBD RID: 48829 RVA: 0x005371B0 File Offset: 0x005353B0
	public HandsControllerClass(ObservedPlayerView player, GClass2974 playerInfoContainer, GClass919 playerCullingController)
	{
		this.ObservedPlayerView_0 = player;
		this.PlayerBones_0 = player.PlayerBones;
		this.Ianimator_0 = player.GetBodyAnimatorCommon();
		this.Gclass2974_0 = playerInfoContainer;
		this.Gclass919_0 = playerCullingController;
		this.Gclass2954_0 = player.BundleAnimationBones;
		this.CancellationTokenSource_0 = new CancellationTokenSource();
	}

	// Token: 0x0600BEBE RID: 48830 RVA: 0x001F66D0 File Offset: 0x001F48D0
	public void Dispose()
	{
		if (this.CancellationTokenSource_0 != null)
		{
			this.CancellationTokenSource_0.Cancel();
		}
	}

	// Token: 0x0600BEBF RID: 48831 RVA: 0x00537238 File Offset: 0x00535438
	public static int smethod_0(Item item)
	{
		Weapon weapon = item as Weapon;
		if (weapon != null)
		{
			return weapon.CalculateCellSize().X;
		}
		return 1;
	}

	// Token: 0x0600BEC0 RID: 48832 RVA: 0x0053725C File Offset: 0x0053545C
	public static Func<Item, GameObject> smethod_1(EHandsControllerType controllerType, ObservedPlayerView player)
	{
		HandsControllerClass.Class2193 @class = new HandsControllerClass.Class2193();
		@class.player = player;
		if (controllerType != EHandsControllerType.Meds)
		{
			if (controllerType != EHandsControllerType.QuickUseItem)
			{
				return new Func<Item, GameObject>(@class.method_1);
			}
		}
		return new Func<Item, GameObject>(@class.method_0);
	}

	// Token: 0x0600BEC1 RID: 48833 RVA: 0x001F66E5 File Offset: 0x001F48E5
	public static AmmoItemClass CreateAmmo(MongoID? ammoTemplate)
	{
		if (ammoTemplate == null)
		{
			return null;
		}
		return (AmmoItemClass)Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), ammoTemplate.Value, null);
	}

	// Token: 0x0600BEC2 RID: 48834 RVA: 0x0053729C File Offset: 0x0053549C
	public Task SetStationaryWeaponOnSpawn()
	{
		HandsControllerClass.Struct869 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HandsControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HandsControllerClass.Struct869>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BEC3 RID: 48835 RVA: 0x001F6719 File Offset: 0x001F4919
	public void SetMountingState(bool value)
	{
		if (value)
		{
			this.method_0();
			return;
		}
		this.method_1();
	}

	// Token: 0x0600BEC4 RID: 48836 RVA: 0x001F672B File Offset: 0x001F492B
	public void method_0()
	{
		this.Gclass2954_0.EnterMountingState();
	}

	// Token: 0x0600BEC5 RID: 48837 RVA: 0x001F6738 File Offset: 0x001F4938
	public void method_1()
	{
		this.Gclass2954_0.ExitMountingState();
	}

	// Token: 0x0600BEC6 RID: 48838 RVA: 0x001F6745 File Offset: 0x001F4945
	public void Initialize()
	{
		if (this.Bool_10)
		{
			return;
		}
		this.ObservedPlayerView_0.ObservedPlayerController.StateContext.OnStateChanged += this.method_4;
		this.Bool_10 = true;
	}

	// Token: 0x0600BEC7 RID: 48839 RVA: 0x005372E0 File Offset: 0x005354E0
	public Task CreateHandsController(EHandsControllerType controllerType, InventoryDescriptorClass item, Weapon.EMalfunctionState malfunctionState = Weapon.EMalfunctionState.None, string malfunctionedAmmo = "", bool armed = true, int ammoInChamber = 0, float drawSpeedMultiplier = 1f, bool bipodActive = false, float reloadSpeed = 1f)
	{
		HandsControllerClass.Struct865 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HandsControllerClass = this;
		@struct.controllerType = controllerType;
		@struct.item = item;
		@struct.malfunctionState = malfunctionState;
		@struct.malfunctionedAmmo = malfunctionedAmmo;
		@struct.armed = armed;
		@struct.ammoInChamber = ammoInChamber;
		@struct.drawSpeedMultiplier = drawSpeedMultiplier;
		@struct.bipodActive = bipodActive;
		@struct.reloadSpeed = reloadSpeed;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HandsControllerClass.Struct865>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BEC8 RID: 48840 RVA: 0x00537374 File Offset: 0x00535574
	public void method_2(Item item, EHandsControllerType controllerType, Weapon.EMalfunctionState malfunctionState, string malfunctionedAmmo, bool armed, int ammoInChamber, float drawAnimSpeed, float reloadSpeed)
	{
		HandsControllerClass.Class2194 @class = new HandsControllerClass.Class2194();
		@class.item = item;
		@class.HandsControllerClass = this;
		if (controllerType != EHandsControllerType.Firearm)
		{
			this.BundleAnimationBones.LeftStanceController.DisableLeftStanceAnimFromHandsAction();
		}
		else
		{
			this.BundleAnimationBones.LeftStanceController.SetAnimatorLeftStanceToCacheFromHandsAction();
		}
		this.Ianimator_0.SetFloat(PlayerAnimator.WEAPON_SIZE_MODIFIER_PARAM_HASH, (float)HandsControllerClass.smethod_0(@class.item));
		this.Ianimator_0.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		GInterface280[] componentsInChildren = this.WeaponPrefab_0.GetComponentsInChildren<GInterface280>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetDonorAnimator(this.Gclass2963_0.FirearmsAnimator.Animator);
		}
		Weapon weapon = @class.item as Weapon;
		if (malfunctionState != Weapon.EMalfunctionState.None && weapon != null)
		{
			weapon.MalfState.State = malfunctionState;
			weapon.MalfState.MalfunctionedAmmo = HandsControllerClass.CreateAmmo(malfunctionedAmmo);
			AmmoPoolObject ammoPoolObject;
			this.WeaponPrefab_0.InitMalfunctionState(weapon, false, false, out ammoPoolObject);
			if (malfunctionState == Weapon.EMalfunctionState.Misfire)
			{
				this.WeaponPrefab_0.RevertMalfunctionState(weapon, true, true);
			}
		}
		this.WeaponPrefab_0.ResetStatesToDefault();
		FoldableComponent itemComponent = @class.item.GetItemComponent<FoldableComponent>();
		if (itemComponent != null && itemComponent.CanBeFolded)
		{
			this.WeaponPrefab_0.FirearmsAnimator.Fold(itemComponent.Folded);
		}
		if (controllerType != EHandsControllerType.QuickKnife)
		{
			if (controllerType != EHandsControllerType.QuickGrenade)
			{
				this.WeaponPrefab_0.FirearmsAnimator.SetActiveParam(true, true);
				goto IL_160;
			}
		}
		this.WeaponPrefab_0.FirearmsAnimator.SetQuickFire(true);
		IL_160:
		if (controllerType == EHandsControllerType.Meds)
		{
			this.WeaponPrefab_0.FirearmsAnimator.SetNextLimb(true);
		}
		GInterface73[] componentsInChildren2 = this.WeaponPrefab_0.GetComponentsInChildren<GInterface73>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			HandsControllerClass.Class2195 class2 = new HandsControllerClass.Class2195();
			class2.class2194_0 = @class;
			class2.audioMod = componentsInChildren2[i];
			class2.audioMod.Clear();
			class2.audioMod.Init(this.ObservedPlayerView_0.ProfileId, this.FirearmsAnimator_0);
			this.OnChangeInHandItem += class2.method_0;
		}
		if (weapon != null)
		{
			bool isExternalMag = weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazine || weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport || (weapon.ReloadMode == Weapon.EReloadMode.InternalMagazine && weapon.GetCurrentMagazine() == null);
			this.FirearmsAnimator_0.SetAmmoOnMag(weapon.GetCurrentMagazineCount());
			this.FirearmsAnimator_0.SetIsExternalMag(isExternalMag);
			this.FirearmsAnimator_0.SetAmmoInChamber((float)ammoInChamber);
			this.FirearmsAnimator_0.SetMagInWeapon(weapon.GetCurrentMagazine() != null);
			this.FirearmsAnimator_0.SetHammerArmed(armed);
			this.FirearmsAnimator_0.SetFireMode(weapon.SelectedFireMode, true);
			this.FirearmsAnimator_0.SetSpeedParameters(reloadSpeed, drawAnimSpeed);
			if (weapon.IsBoltCatch)
			{
				this.FirearmsAnimator_0.SetBoltCatch(false);
			}
			this.method_31(weapon);
		}
		if (controllerType == EHandsControllerType.Knife)
		{
			HandsControllerClass.Class2196 class3 = new HandsControllerClass.Class2196();
			class3.class2194_0 = @class;
			class3.knife = this.ItemInHands.GetItemComponent<KnifeComponent>();
			if (class3.knife.Template.AdditionalAnimationLayer > 0)
			{
				this.Ianimator_0.SetLayerWeight(class3.knife.Template.AdditionalAnimationLayer, 1f);
				this.Ianimator_0.SetLayerWeight(class3.knife.Template.AdditionalAnimationLayer + 1, 1f);
				this.Action_4 = new Action(class3.method_0);
			}
		}
		this.method_48();
	}

	// Token: 0x0600BEC9 RID: 48841 RVA: 0x005376C0 File Offset: 0x005358C0
	public void method_3()
	{
		foreach (KeyValuePair<Transform, GInterface280> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value.ClearData();
		}
		this.Dictionary_0.Clear();
		if (this.WeaponPrefab_0.ContainerCollectionView == null)
		{
			return;
		}
		foreach (GClass768.GClass769 gclass in this.WeaponPrefab_0.ContainerCollectionView.ContainerBones.Values)
		{
			GInterface280 ginterface;
			if (gclass.ItemView != null && gclass.ItemView.TryGetComponent<GInterface280>(out ginterface))
			{
				this.Dictionary_0.Add(gclass.ItemView, ginterface);
				ginterface.SetDonorAnimator(this.FirearmsAnimator_0.Animator);
				if (ginterface.EventBehaviours != null)
				{
					foreach (GInterface137 behaviour in ginterface.EventBehaviours)
					{
						this.WeaponPrefab_0.AnimationEventsEmitter.SubscribeToAnimatorEvent(behaviour);
					}
				}
			}
		}
	}

	// Token: 0x0600BECA RID: 48842 RVA: 0x001F6778 File Offset: 0x001F4978
	public void ResetAnimatorOnDespawnHands()
	{
		Action action_ = this.Action_4;
		if (action_ != null)
		{
			action_();
		}
		this.Action_4 = null;
	}

	// Token: 0x0600BECB RID: 48843 RVA: 0x001F6792 File Offset: 0x001F4992
	public void method_4(EPlayerState prevState, EPlayerState nextState)
	{
		this.Bool_9 = (nextState != EPlayerState.Approach && nextState != EPlayerState.DoorInteraction && nextState != EPlayerState.BreachDoor);
	}

	// Token: 0x0600BECC RID: 48844 RVA: 0x001F67AF File Offset: 0x001F49AF
	public void DestroyHandsController()
	{
		this.Gclass2963_0.Destroy();
		AssetPoolObject.ReturnToPool(this.GameObject_0, true);
		this.Boolean_0 = false;
		this.Bool_8 = true;
	}

	// Token: 0x0600BECD RID: 48845 RVA: 0x00537804 File Offset: 0x00535A04
	public GameObject method_5(Item item, Func<Item, GameObject> createItem)
	{
		GameObject gameObject = createItem(item);
		gameObject.transform.parent = null;
		this.WeaponPrefab_0 = gameObject.GetComponent<WeaponPrefab>();
		this.Bool_1 = (this.EhandsControllerType_0 == EHandsControllerType.Firearm);
		this.Gclass2954_0.InitHandsContainer(this.Bool_1);
		this.Gclass2954_0.ChangeHandsItem(this.WeaponPrefab_0);
		this.ObservedPlayerView_0.FirearmsAnimator = this.WeaponPrefab_0.FirearmsAnimator;
		this.ObservedPlayerView_0.SetArmsAnimatorCommon(this.WeaponPrefab_0.Animator);
		this.BaseSoundPlayer_0 = gameObject.GetComponent<BaseSoundPlayer>();
		BaseSoundPlayer baseSoundPlayer_ = this.BaseSoundPlayer_0;
		if (baseSoundPlayer_ != null)
		{
			baseSoundPlayer_.Init(this.ObservedPlayerView_0.PlayerBones.WeaponRoot, this.ObservedPlayerView_0);
		}
		this.FirearmsEffects_0 = gameObject.GetOrAddComponent<FirearmsEffects>();
		this.FirearmsEffects_0.enabled = true;
		this.FirearmsEffects_0.Init(this.ObservedPlayerView_0.PlayerBones.WeaponRoot.Original);
		if (this.WeaponPrefab_0 != null)
		{
			TransformHelperClass.SetLayersRecursively<MeshRenderer>(this.WeaponPrefab_0.Hierarchy.gameObject, LayerMask.NameToLayer("Player"), new string[]
			{
				"Shells"
			});
		}
		Weapon weapon = item as Weapon;
		if (weapon != null)
		{
			this.method_50(weapon, this.WeaponPrefab_0);
		}
		return gameObject;
	}

	// Token: 0x0600BECE RID: 48846 RVA: 0x001F67D6 File Offset: 0x001F49D6
	public void WeaponHitReaction(Vector3 direction, float strength = 1f, float hands = 1f, float camera = 1f)
	{
		this.Gclass2954_0.ProceduralWeaponAnimation.ForceReact.AddForce(direction, strength, hands, camera);
	}

	// Token: 0x0600BECF RID: 48847 RVA: 0x0053794C File Offset: 0x00535B4C
	public void ManualUpdate()
	{
		if (this.Bool_6)
		{
			this.Boolean_0 = true;
			this.Float_1 = GClass1891.PastTime + 0.1f;
		}
		else if (this.Boolean_0 && GClass1891.PastTime > this.Float_1)
		{
			this.Boolean_0 = false;
		}
		this.Bool_6 = false;
	}

	// Token: 0x0600BED0 RID: 48848 RVA: 0x001F67F2 File Offset: 0x001F49F2
	public void ApplyMovementModel(GStruct342 nextModel)
	{
		this.method_27(nextModel.InHandsObjectOverlap);
	}

	// Token: 0x0600BED1 RID: 48849 RVA: 0x005379A0 File Offset: 0x00535BA0
	public void Execute(ICommandMessage command)
	{
		if (this.ObservedPlayerView_0.HealthController.IsAlive)
		{
			if (command.Type == CommandMessageType.SetHands && this.CurrentHandsControllerType == EHandsControllerType.Meds && ((GClass2830)command).HandControllerType == EHandsControllerType.None)
			{
				this.Gclass2963_0.HandsAnimationController.FastForwardCurrentOperation(true);
			}
			ICommandMessage commandMessage = command.CloneCommand();
			CommandMessageType type = commandMessage.Type;
			if (type <= CommandMessageType.FlareShotFirearm)
			{
				if (type == CommandMessageType.ShotFirearm || type == CommandMessageType.FlareShotFirearm)
				{
					goto IL_A5;
				}
			}
			else
			{
				if (type == CommandMessageType.UnderbarrelShot)
				{
					goto IL_A5;
				}
				if (type == CommandMessageType.LaunchRocket)
				{
					goto IL_A5;
				}
			}
			this.Queue_1.Enqueue(commandMessage);
			goto IL_B1;
			IL_A5:
			this.Queue_0.Enqueue(commandMessage);
			IL_B1:
			this.Gclass2963_0.HandsAnimationController.CheckAbortCurrentOperation(command.Type);
			this.method_6().HandleExceptions();
			return;
		}
		GClass2803 gclass = command as GClass2803;
		if (gclass != null)
		{
			this.method_9(gclass);
			return;
		}
		GClass2804 gclass2 = command as GClass2804;
		if (gclass2 != null)
		{
			this.method_30(gclass2).HandleExceptions();
		}
	}

	// Token: 0x0600BED2 RID: 48850 RVA: 0x00537A80 File Offset: 0x00535C80
	public Task method_6()
	{
		HandsControllerClass.Struct864 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HandsControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HandsControllerClass.Struct864>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BED3 RID: 48851 RVA: 0x00537AC4 File Offset: 0x00535CC4
	public void method_7()
	{
		HandsControllerClass.Struct868 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.HandsControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<HandsControllerClass.Struct868>(ref @struct);
	}

	// Token: 0x0600BED4 RID: 48852 RVA: 0x001F6800 File Offset: 0x001F4A00
	[Conditional("UNITY_EDITOR")]
	public static void smethod_2(string text, LogLevel logLevel = LogLevel.Trace)
	{
	}

	// Token: 0x0600BED5 RID: 48853 RVA: 0x00537AFC File Offset: 0x00535CFC
	public void method_8(ICommandMessage command)
	{
		if (!this.ObservedPlayerView_0.HealthController.IsAlive)
		{
			return;
		}
		GClass2830 gclass = command as GClass2830;
		if (gclass != null && gclass.HandControllerType != EHandsControllerType.None && this.FirearmsAnimator_0 != null)
		{
			this.FirearmsAnimator_0.SetActiveParam(true, true);
			this.FirearmsAnimator_0.Animator.Play(this.FirearmsAnimator_0.FullIdleStateName, 1, 0.1f);
			this.Ianimator_0.SetInteger(PlayerAnimator.FIRST_PERSON_ACTION, 1);
		}
	}

	// Token: 0x0600BED6 RID: 48854 RVA: 0x00537B78 File Offset: 0x00535D78
	public void method_9(GClass2803 equipCommand)
	{
		if (this.Item_0_1 == null)
		{
			return;
		}
		if (equipCommand.Item == null && equipCommand.ItemId == this.Item_0_1.Id)
		{
			this.WeaponPrefab_0 = null;
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x0600BED7 RID: 48855 RVA: 0x00537BCC File Offset: 0x00535DCC
	public Task method_10(ICommandMessage command)
	{
		HandsControllerClass.Struct866 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HandsControllerClass.Struct866>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BED8 RID: 48856 RVA: 0x00537C18 File Offset: 0x00535E18
	public Task method_11(GClass2830 command)
	{
		HandsControllerClass.Struct870 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HandsControllerClass.Struct870>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BED9 RID: 48857 RVA: 0x00537C64 File Offset: 0x00535E64
	public Task method_12(ICommandMessage command)
	{
		HandsControllerClass.Struct867 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HandsControllerClass.Struct867>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BEDA RID: 48858 RVA: 0x00537CB0 File Offset: 0x00535EB0
	public void method_13(GClass2835 command)
	{
		if (this.Bool_7)
		{
			this.method_45();
			this.Bool_7 = false;
		}
		AmmoItemClass ammoItemClass = HandsControllerClass.CreateAmmo(new MongoID?(command.AmmoTemplate));
		this.method_34(command.ShotPosition, command.ShotDirection, ammoItemClass);
		this.method_17(ammoItemClass, command.ShotPosition, command.ShotDirection);
		if (this.Weapon != null && this.Weapon.IsStationaryWeapon)
		{
			this.method_35();
		}
		if (this.Weapon is RevolverItemClass)
		{
			this.Weapon.CylinderHammerClosed = (this.Weapon.FireMode.FireMode == Weapon.EFireMode.doubleaction);
			this.FirearmsAnimator_0.SetDoubleAction(Convert.ToSingle(this.Weapon.CylinderHammerClosed));
		}
		WeaponManagerClass weaponManagerClass = this.WeaponPrefab_0.ObjectInHands as WeaponManagerClass;
		if (weaponManagerClass != null)
		{
			ammoItemClass.IsUsed = true;
			weaponManagerClass.DestroyPatronInWeapon(command.ChamberIndex);
			weaponManagerClass.CreatePatronInShellPort(ammoItemClass, command.ChamberIndex);
			if (this.Weapon is RevolverItemClass || this.Weapon.ReloadMode == Weapon.EReloadMode.OnlyBarrel || this.Weapon.BoltAction)
			{
				return;
			}
			weaponManagerClass.StartSpawnShell(this.ObservedPlayerView_0.Velocity, 0);
		}
	}

	// Token: 0x0600BEDB RID: 48859 RVA: 0x00537DDC File Offset: 0x00535FDC
	public void method_14(GClass2847 command)
	{
		AmmoItemClass ammoItemClass = HandsControllerClass.CreateAmmo(new MongoID?(command.AmmoTemplate));
		this.method_34(command.ShotPosition, command.ShotDirection, ammoItemClass);
		this.method_18(ammoItemClass, command.ShotPosition, command.ShotDirection);
		if (this.WeaponManagerClass != null)
		{
			this.WeaponManagerClass.DestroyPatronInWeapon(0);
			FirearmsAnimator firearmsAnimator = this.WeaponPrefab_1.FirearmsAnimator;
			firearmsAnimator.SetAmmoInChamber(0f);
			if (!ammoItemClass.AmmoTemplate.RemoveShellAfterFire)
			{
				this.WeaponManagerClass.CreatePatronInShellPort(ammoItemClass, 0);
				firearmsAnimator.SetShellsInWeapon(1);
				return;
			}
			firearmsAnimator.SetShellsInWeapon(0);
		}
	}

	// Token: 0x0600BEDC RID: 48860 RVA: 0x00537E78 File Offset: 0x00536078
	public void method_15(GClass2827 command)
	{
		AmmoItemClass ammoItemClass = HandsControllerClass.CreateAmmo(new MongoID?(command.AmmoTemplate));
		this.method_17(ammoItemClass, command.ShotPosition, command.ShotDirection);
		this.method_20(ammoItemClass, command.ShotPosition, command.ShotDirection);
		this.FirearmsAnimator_0.SetAmmoInChamber(0f);
		this.FirearmsAnimator_0.SetShellsInWeapon(0);
	}

	// Token: 0x0600BEDD RID: 48861 RVA: 0x00537ED8 File Offset: 0x005360D8
	public void method_16(GClass2811 command)
	{
		AmmoItemClass ammoItemClass = HandsControllerClass.CreateAmmo(new MongoID?(command.AmmoTemplate));
		this.method_17(ammoItemClass, command.ShotPosition, command.ShotDirection);
		this.method_19(ammoItemClass, command.ShotPosition, command.ShotDirection);
		this.FirearmsAnimator_0.SetAmmoInChamber(0f);
		this.FirearmsAnimator_0.SetShellsInWeapon(1);
	}

	// Token: 0x0600BEDE RID: 48862 RVA: 0x001F6802 File Offset: 0x001F4A02
	public void method_17(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection)
	{
		this.method_37(this.FirearmsEffects_0);
		this.method_38(shotPosition, shotDirection, ammo, this.BaseSoundPlayer_0);
		this.method_40();
		this.method_36(ammo);
		this.Bool_6 = true;
	}

	// Token: 0x0600BEDF RID: 48863 RVA: 0x001F6833 File Offset: 0x001F4A33
	public void method_18(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection)
	{
		this.method_37(this.WeaponManagerClass.FirearmsEffects);
		this.method_38(shotPosition, shotDirection, ammo, this.BaseSoundPlayer_1);
		this.method_41();
		this.method_36(ammo);
		this.Bool_6 = true;
	}

	// Token: 0x0600BEE0 RID: 48864 RVA: 0x00537F38 File Offset: 0x00536138
	public void method_19(AmmoItemClass flareItem, Vector3 shotPosition, Vector3 forward)
	{
		AmmoPoolObject ammoPoolObject = UnityEngine.Object.Instantiate<AmmoPoolObject>(Singleton<IEasyAssets>.Instance.GetAsset(flareItem.Template.Prefab));
		ammoPoolObject.transform.position = shotPosition;
		ammoPoolObject.transform.forward = forward;
		ammoPoolObject.gameObject.SetActive(true);
		FlareCartridge flareCartridge = ammoPoolObject.GetComponent<FlareCartridge>();
		if (flareCartridge == null)
		{
			flareCartridge = ammoPoolObject.gameObject.AddComponent<FlareCartridge>();
		}
		FlareCartridgeSettings flareCartridgeSettings = ammoPoolObject.GetComponent<FlareCartridgeSettings>();
		if (flareCartridgeSettings == null)
		{
			flareCartridgeSettings = ammoPoolObject.gameObject.AddComponent<FlareCartridgeSettings>();
		}
		flareCartridge.Init(flareCartridgeSettings, this.ObservedPlayerView_0, flareItem, this.Item_0_1 as Weapon);
		flareCartridge.Launch();
		Singleton<GInterface169>.Instance.RegisterGrenade(flareCartridge);
	}

	// Token: 0x0600BEE1 RID: 48865 RVA: 0x00537FE8 File Offset: 0x005361E8
	public void method_20(AmmoItemClass rocketItem, Vector3 shotPosition, Vector3 forward)
	{
		AmmoPoolObject ammoPoolObject = Singleton<PoolManagerClass>.Instance.CreateFromPool<AmmoPoolObject>(rocketItem.Template.Prefab);
		ammoPoolObject.transform.position = shotPosition;
		ammoPoolObject.transform.forward = forward;
		ammoPoolObject.gameObject.SetActive(true);
		RocketProjectile rocketProjectile = ammoPoolObject.GetComponent<RocketProjectile>();
		if (rocketProjectile == null)
		{
			rocketProjectile = ammoPoolObject.gameObject.AddComponent<RocketProjectile>();
		}
		RocketSettings rocketSettings = ammoPoolObject.GetComponent<RocketSettings>();
		if (rocketSettings == null)
		{
			rocketSettings = ammoPoolObject.gameObject.AddComponent<RocketSettings>();
		}
		Transform smokeport = TransformHelperClass.FindTransformRecursiveContains(this.ObservedPlayerView_0.WeaponRoot.Original, "smokeport", false);
		rocketProjectile.Initialize(rocketSettings, this.ObservedPlayerView_0, rocketItem, this.Weapon, smokeport);
		rocketProjectile.Launch();
	}

	// Token: 0x0600BEE2 RID: 48866 RVA: 0x001F6869 File Offset: 0x001F4A69
	public Task method_21(GClass2854 command)
	{
		this.method_33(command.IsAiming, command.AimingIndex);
		return Task.CompletedTask;
	}

	// Token: 0x0600BEE3 RID: 48867 RVA: 0x001F6882 File Offset: 0x001F4A82
	public Task method_22(GClass2865 command)
	{
		if (command.InventoryOpen)
		{
			this.BundleAnimationBones.LeftStanceController.DisableLeftStanceAnimFromHandsAction();
		}
		else
		{
			this.BundleAnimationBones.LeftStanceController.SetAnimatorLeftStanceToCacheFromHandsAction();
		}
		this.method_44(command.InventoryOpen);
		return Task.CompletedTask;
	}

	// Token: 0x0600BEE4 RID: 48868 RVA: 0x001F68BF File Offset: 0x001F4ABF
	public Task method_23(GClass2817 commandMessage)
	{
		this.SetInteract(commandMessage.IsInteract, commandMessage.AnimationIndex);
		return Task.CompletedTask;
	}

	// Token: 0x0600BEE5 RID: 48869 RVA: 0x001F68D8 File Offset: 0x001F4AD8
	public Task method_24(GClass2805 commandMessage)
	{
		this.method_42(commandMessage.IsActive);
		return Task.CompletedTask;
	}

	// Token: 0x0600BEE6 RID: 48870 RVA: 0x001F68EB File Offset: 0x001F4AEB
	public Task method_25(GClass2826 commandMessage)
	{
		this.method_43(commandMessage.Pickup);
		return Task.CompletedTask;
	}

	// Token: 0x0600BEE7 RID: 48871 RVA: 0x001F68FE File Offset: 0x001F4AFE
	public Task method_26(GClass2845 commandMessage)
	{
		this.Gclass2963_0.FirearmsAnimator.SetBipod(commandMessage.BipodState);
		this.Gclass2954_0.ProceduralWeaponAnimation.IsBipodUsed = commandMessage.BipodState;
		return Task.CompletedTask;
	}

	// Token: 0x0600BEE8 RID: 48872 RVA: 0x005380A0 File Offset: 0x005362A0
	public void method_27(float overlap)
	{
		if (this.Float_0.ApproxEquals(overlap))
		{
			return;
		}
		Vector3 vector = this.Gclass2954_0.ProceduralWeaponAnimation.HandsContainer.HandsPosition.Get();
		if (overlap < 0.02f)
		{
			this.Gclass2954_0.ProceduralWeaponAnimation.TurnAway.OverlapDepth = overlap;
			this.Gclass2954_0.ProceduralWeaponAnimation.OverlappingAllowsBlindfire = true;
		}
		else
		{
			this.Gclass2954_0.ProceduralWeaponAnimation.OverlappingAllowsBlindfire = false;
			this.Gclass2954_0.ProceduralWeaponAnimation.TurnAway.OriginZShift = vector.y;
			this.Gclass2954_0.ProceduralWeaponAnimation.TurnAway.OverlapDepth = overlap;
		}
		this.Float_0 = overlap;
	}

	// Token: 0x0600BEE9 RID: 48873 RVA: 0x00538154 File Offset: 0x00536354
	public void ApplyDeath()
	{
		this.Gclass2963_0.HandsAnimationController.FastForwardCurrentOperation(true);
		Action action = this.action_3;
		if (action != null)
		{
			action();
		}
		if (this.FirearmsAnimator_0 != null)
		{
			this.FirearmsAnimator_0.Animator.enabled = false;
		}
		this.Gclass2963_0.Destroy();
		this.Boolean_0 = false;
	}

	// Token: 0x0600BEEA RID: 48874 RVA: 0x005381B0 File Offset: 0x005363B0
	public Task method_28(GClass2842 command)
	{
		HandsControllerClass.Struct871 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HandsControllerClass.Struct871>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BEEB RID: 48875 RVA: 0x005381FC File Offset: 0x005363FC
	public Task method_29(GClass2828 command)
	{
		HandsControllerClass.Struct872 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HandsControllerClass.Struct872>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BEEC RID: 48876 RVA: 0x00538248 File Offset: 0x00536448
	public Task method_30(GClass2804 command)
	{
		HandsControllerClass.Struct873 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HandsControllerClass = this;
		@struct.command = command;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HandsControllerClass.Struct873>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BEED RID: 48877 RVA: 0x00538294 File Offset: 0x00536494
	public void method_31(Weapon weapon)
	{
		Mod[] array = weapon.AllSlots.Where(new Func<Slot, bool>(HandsControllerClass.Class2190.class2190_0.method_0)).Select(new Func<Slot, Mod>(HandsControllerClass.Class2190.class2190_0.method_1)).ToArray<Mod>();
		if (array.Length == 0)
		{
			return;
		}
		int uniqueAnimationModId = array.Max(new Func<Mod, int>(HandsControllerClass.Class2190.class2190_0.method_2));
		this.FirearmsAnimator_0.SetUniqueAnimationModId(uniqueAnimationModId);
	}

	// Token: 0x0600BEEE RID: 48878 RVA: 0x001F6931 File Offset: 0x001F4B31
	public static void SetupItemInSlot(Slot slot, Item item)
	{
		slot.RemoveItem(false);
		slot.AddWithoutRestrictions(item);
	}

	// Token: 0x0600BEEF RID: 48879 RVA: 0x0053832C File Offset: 0x0053652C
	public void SetupMod(Slot slot, Item item, IPlayer player)
	{
		HandsControllerClass.Class2191 @class = new HandsControllerClass.Class2191();
		@class.HandsControllerClass = this;
		GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateItem(item, Player.GetVisibleToCamera(player), player, true);
		slot.RemoveItem(false);
		slot.AddWithoutRestrictions(item);
		this.WeaponPrefab_0.ContainerCollectionView.GetViewForSlot(slot).InsertItem(slot.ContainedItem, gameObject);
		this.WeaponPrefab_0.ContainerCollectionView.AddChildBones(gameObject.transform);
		GInterface280 ginterface;
		if (gameObject.TryGetComponent<GInterface280>(out ginterface))
		{
			ginterface.SetDonorAnimator(this.Gclass2963_0.FirearmsAnimator.Animator);
		}
		if (gameObject.TryGetComponent<GInterface73>(out @class.audioMod))
		{
			@class.audioMod.Clear();
			@class.audioMod.Init(player.ProfileId, this.FirearmsAnimator_0);
			@class.currentItem = this.Item_0_1;
			this.OnChangeInHandItem += @class.method_0;
		}
		TransformHelperClass.SetLayersRecursively(gameObject, LayerMask.NameToLayer("Player"), new string[]
		{
			"Shells"
		});
		if (slot.ID == EWeaponModType.mod_muzzle.ToString() || slot.ID == EWeaponModType.mod_tactical.ToString() || slot.ID == EWeaponModType.mod_silencer.ToString() || slot.ID == EWeaponModType.mod_muzzle_001.ToString())
		{
			this.FirearmsEffects_0.UpdateMuzzle();
		}
	}

	// Token: 0x0600BEF0 RID: 48880 RVA: 0x001F6943 File Offset: 0x001F4B43
	public void method_32(Slot slot)
	{
		this.RemoveModeScheduled(slot)();
	}

	// Token: 0x0600BEF1 RID: 48881 RVA: 0x005384B0 File Offset: 0x005366B0
	public Action RemoveModeScheduled(Slot slot)
	{
		HandsControllerClass.Class2192 @class = new HandsControllerClass.Class2192();
		GClass3248 gclass = slot.ContainedItem as GClass3248;
		if (gclass != null)
		{
			this.WeaponPrefab_0.ContainerCollectionView.RemoveBones(gclass.GetAllItemsFromCollection().Concat(new Item[]
			{
				slot.ContainedItem
			}).OfType<GClass3248>().SelectMany(new Func<GClass3248, IEnumerable<EFT.InventoryLogic.IContainer>>(HandsControllerClass.Class2190.class2190_0.method_3)));
		}
		GClass768.GClass769 viewForSlot = this.WeaponPrefab_0.ContainerCollectionView.GetViewForSlot(slot);
		int num = viewForSlot.Bone.childCount - 1;
		@class.objectToDelete = null;
		if (num >= 0)
		{
			@class.objectToDelete = viewForSlot.Bone.GetChild(num);
		}
		viewForSlot.RemoveItem();
		slot.RemoveItem(false);
		if (@class.objectToDelete == null)
		{
			return new Action(HandsControllerClass.Class2190.class2190_0.method_4);
		}
		GInterface280 ginterface;
		if (@class.objectToDelete.TryGetComponent<GInterface280>(out ginterface))
		{
			ginterface.ClearData();
		}
		return new Action(@class.method_0);
	}

	// Token: 0x0600BEF2 RID: 48882 RVA: 0x005385C0 File Offset: 0x005367C0
	public void method_33(bool isAiming, int aimIndex)
	{
		if (this.Weapon != null)
		{
			this.Weapon.AimIndex.Value = aimIndex;
		}
		if (this.Gclass2954_0.ProceduralWeaponAnimation.IsAiming == isAiming && !(this.Weapon is RocketLauncherItemClass))
		{
			this.Gclass2963_0.HandsAnimationController.ResetAimingAnimationsFlags();
		}
		else if (this.Weapon is RocketLauncherItemClass)
		{
			this.FirearmsAnimator_0.SetAimingIn(isAiming);
			this.FirearmsAnimator_0.SetAimingOut(!isAiming);
		}
		else
		{
			this.Gclass2963_0.HandsAnimationController.SetAimingInAnimator(isAiming);
		}
		this.Gclass2954_0.ProceduralWeaponAnimation.IsAiming = isAiming;
		if (this.EhandsControllerType_0 == EHandsControllerType.UsableItem)
		{
			this.FirearmsAnimator_0.SetFire(isAiming);
		}
		if (this.EhandsControllerType_0 == EHandsControllerType.Firearm && isAiming)
		{
			this.method_39();
		}
		this.ObservedPlayerView_0.PlayerAnimator.SetAiming(isAiming);
	}

	// Token: 0x0600BEF3 RID: 48883 RVA: 0x005386A0 File Offset: 0x005368A0
	public void method_34(Vector3 shotPosition, Vector3 shotDirection, AmmoItemClass ammo)
	{
		Weapon weapon = this.Item_0_1 as Weapon;
		if (weapon != null)
		{
			Singleton<GInterface169>.Instance.CreateBallisticCalculator(1).Shoot(ammo, shotPosition, shotDirection, this.ObservedPlayerView_0.ProfileId, weapon, weapon.SpeedFactor, 0);
			weapon.OnShot(ammo.DurabilityBurnModificator, ammo.HeatFactor, this.Gclass2974_0.WeaponDurabilityLosOnShotReduce, Singleton<BackendConfigSettingsClass>.Instance.Overheat, GClass1891.PastTime);
		}
	}

	// Token: 0x0600BEF4 RID: 48884 RVA: 0x001F6951 File Offset: 0x001F4B51
	public void method_35()
	{
		this.Gclass2954_0.StationaryWeaponFire();
	}

	// Token: 0x0600BEF5 RID: 48885 RVA: 0x001F695E File Offset: 0x001F4B5E
	public void method_36(AmmoItemClass ammo)
	{
		if (this.Item_0_1 is Weapon)
		{
			this.Gclass2954_0.Shoot(ammo);
		}
	}

	// Token: 0x0600BEF6 RID: 48886 RVA: 0x00538710 File Offset: 0x00536910
	public void method_37(FirearmsEffects firearmsEffects)
	{
		if (this.Item_0_1 is Weapon)
		{
			bool isVisible = true;
			int num = 5;
			if (firearmsEffects != null)
			{
				firearmsEffects.StartFireEffects(isVisible, (float)num);
			}
		}
	}

	// Token: 0x0600BEF7 RID: 48887 RVA: 0x0053873C File Offset: 0x0053693C
	public void method_38(Vector3 shotPosition, Vector3 shotDirection, AmmoItemClass ammo, BaseSoundPlayer baseSoundPlayer)
	{
		WeaponSoundPlayer weaponSoundPlayer = baseSoundPlayer as WeaponSoundPlayer;
		if (weaponSoundPlayer != null)
		{
			weaponSoundPlayer.FireBullet(ammo, shotPosition, shotDirection.normalized, this.ObservedPlayerView_0.ObservedPlayerController.AudioController.GetPitchOnShot(this.Weapon), false, false, false);
		}
	}

	// Token: 0x0600BEF8 RID: 48888 RVA: 0x00538784 File Offset: 0x00536984
	public void method_39()
	{
		WeaponSoundPlayer weaponSoundPlayer = this.BaseSoundPlayer_0 as WeaponSoundPlayer;
		if (weaponSoundPlayer != null)
		{
			float volume = this.ObservedPlayerView_0.ObservedPlayerController.AudioController.CalculateAimingVolume();
			weaponSoundPlayer.PlayAimingSound(volume);
		}
	}

	// Token: 0x0600BEF9 RID: 48889 RVA: 0x005387C0 File Offset: 0x005369C0
	public void method_40()
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			this.ObservedPlayerView_0.PlayerAnimator.TriggerAttack();
			return;
		}
		FirearmsAnimator firearmsAnimator = this.ObservedPlayerView_0.FirearmsAnimator;
		Weapon weapon = this.ItemInHands as Weapon;
		if (weapon != null)
		{
			if (weapon is RevolverItemClass && weapon.CylinderHammerClosed)
			{
				firearmsAnimator.Animator.Play(firearmsAnimator.FullDoubleActionFireStateName, 1, 0.2f);
				return;
			}
			if (weapon.FireMode.FireMode == Weapon.EFireMode.semiauto)
			{
				firearmsAnimator.Animator.Play(firearmsAnimator.FullSemiFireStateName, 1, 0.2f);
				return;
			}
			firearmsAnimator.Animator.Play(firearmsAnimator.FullFireStateName, 1, 0.2f);
		}
	}

	// Token: 0x0600BEFA RID: 48890 RVA: 0x0053886C File Offset: 0x00536A6C
	public void method_41()
	{
		if (this.WeaponPrefab_1 == null)
		{
			return;
		}
		FirearmsAnimator firearmsAnimator = this.WeaponPrefab_1.FirearmsAnimator;
		firearmsAnimator.Animator.Play(firearmsAnimator.FullFireStateName, 1, 0.2f);
	}

	// Token: 0x0600BEFB RID: 48891 RVA: 0x001F6979 File Offset: 0x001F4B79
	public void SetInteract(bool isInteract, int animationId)
	{
		if (isInteract)
		{
			this.BundleAnimationBones.LeftStanceController.DisableLeftStanceAnimFromHandsAction();
		}
		else
		{
			this.BundleAnimationBones.LeftStanceController.SetAnimatorLeftStanceToCacheFromHandsAction();
		}
		this.Gclass2963_0.FirearmsAnimator.SetInteract(isInteract, animationId);
	}

	// Token: 0x0600BEFC RID: 48892 RVA: 0x005388AC File Offset: 0x00536AAC
	public void method_42(bool isActive)
	{
		this.Gclass2963_0.FirearmsAnimator.ShowCompass(isActive);
		if (isActive)
		{
			this.BundleAnimationBones.LeftStanceController.DisableLeftStanceAnimFromHandsAction();
			this.ObservedPlayerView_0.BundleAnimationBones.CreateCompass();
			return;
		}
		this.BundleAnimationBones.LeftStanceController.SetAnimatorLeftStanceToCacheFromHandsAction();
	}

	// Token: 0x0600BEFD RID: 48893 RVA: 0x001F69B2 File Offset: 0x001F4BB2
	public void method_43(bool pickup)
	{
		if (pickup)
		{
			this.BundleAnimationBones.LeftStanceController.DisableLeftStanceAnimFromHandsAction();
		}
		else
		{
			this.BundleAnimationBones.LeftStanceController.SetAnimatorLeftStanceToCacheFromHandsAction();
		}
		this.Gclass2963_0.FirearmsAnimator.SetPickup(pickup);
	}

	// Token: 0x0600BEFE RID: 48894 RVA: 0x00538900 File Offset: 0x00536B00
	public void method_44(bool isOpen)
	{
		if (isOpen && !this.Bool_9)
		{
			return;
		}
		this.Gclass2963_0.FirearmsAnimator.SetInventory(isOpen);
		this.Gclass2963_0.FirearmsAnimator.SetAimingFloat(0f);
		if (!isOpen)
		{
			this.Gclass2963_0.FirearmsAnimator.SetAimingIn(false);
			this.Gclass2963_0.FirearmsAnimator.SetAimingOut(false);
			this.Gclass2963_0.FirearmsAnimator.SetPrevAimingFloat(false);
		}
		this.Bool_0 = isOpen;
	}

	// Token: 0x0600BEFF RID: 48895 RVA: 0x001F69EA File Offset: 0x001F4BEA
	public void method_45()
	{
		if (this.BaseSoundPlayer_0 == null)
		{
			return;
		}
		this.BaseSoundPlayer_0.IsSilenced = this.Item_0_1.GetItemComponentsInChildren(true).Any<SilencerComponent>();
	}

	// Token: 0x0600BF00 RID: 48896 RVA: 0x001F6A17 File Offset: 0x001F4C17
	public void RecalculateErgonomic()
	{
		this.Gclass849_1.SetDirty();
		this.Gclass849_0.SetDirty();
	}

	// Token: 0x0600BF01 RID: 48897 RVA: 0x0053897C File Offset: 0x00536B7C
	public float method_46()
	{
		if (this.Weapon == null)
		{
			return 0f;
		}
		if (this.ObservedPlayerView_0.ObservedPlayerController.HealthController.PhysicalConditionContainsAny(EPhysicalCondition.LeftArmDamaged | EPhysicalCondition.RightArmDamaged))
		{
			return 0f;
		}
		return Mathf.Max(0f, this.Weapon.ErgonomicsTotal);
	}

	// Token: 0x0600BF02 RID: 48898 RVA: 0x001F6A2F File Offset: 0x001F4C2F
	public float method_47()
	{
		if (this.Weapon == null)
		{
			return 0f;
		}
		return this.Weapon.TotalWeight * (1f - Mathf.Sqrt(this.TotalErgonomics) / 25f);
	}

	// Token: 0x0600BF03 RID: 48899 RVA: 0x005389CC File Offset: 0x00536BCC
	public void method_48()
	{
		PlayerAnimator.EWeaponAnimationType weaponId = this.method_49();
		this.ObservedPlayerView_0.ObservedPlayerController.StateContext.PlayerAnimator.SetWeaponId(weaponId);
	}

	// Token: 0x0600BF04 RID: 48900 RVA: 0x005389FC File Offset: 0x00536BFC
	public PlayerAnimator.EWeaponAnimationType method_49()
	{
		if (this.Item_0_1 != null)
		{
			if (this.EhandsControllerType_0 != EHandsControllerType.Empty)
			{
				if (this.Item_0_1 is PistolItemClass || this.Item_0_1 is PortableRangeFinderItemClass || this.Item_0_1 is RadioTransmitterItemClass)
				{
					return PlayerAnimator.EWeaponAnimationType.Pistol;
				}
				RevolverItemClass revolverItemClass = this.Item_0_1 as RevolverItemClass;
				if (revolverItemClass != null)
				{
					if (!revolverItemClass.WeapClass.Equals("pistol"))
					{
						return PlayerAnimator.EWeaponAnimationType.Rifle;
					}
					return PlayerAnimator.EWeaponAnimationType.Pistol;
				}
				else
				{
					GrenadeLauncherItemClass grenadeLauncherItemClass = this.Item_0_1 as GrenadeLauncherItemClass;
					if (grenadeLauncherItemClass != null && grenadeLauncherItemClass.IsFlareGun)
					{
						return PlayerAnimator.EWeaponAnimationType.Pistol;
					}
					if (this.Item_0_1.GetItemComponent<KnifeComponent>() != null)
					{
						return PlayerAnimator.EWeaponAnimationType.Knife;
					}
					if (this.Item_0_1 is ThrowWeapItemClass)
					{
						return PlayerAnimator.EWeaponAnimationType.ThrowWeapon;
					}
					if (this.Item_0_1 is RocketLauncherItemClass)
					{
						return PlayerAnimator.EWeaponAnimationType.RocketLauncher;
					}
					return PlayerAnimator.EWeaponAnimationType.Rifle;
				}
			}
		}
		return PlayerAnimator.EWeaponAnimationType.EmptyHands;
	}

	// Token: 0x0600BF05 RID: 48901 RVA: 0x00538ABC File Offset: 0x00536CBC
	public void method_50(Weapon weapon, WeaponPrefab weaponPrefab)
	{
		LauncherItemClass underbarrelWeapon = weapon.GetUnderbarrelWeapon();
		if (underbarrelWeapon == null)
		{
			return;
		}
		WeaponPrefab componentInChildren = weaponPrefab._objectInstance.GetComponentInChildren<WeaponPrefab>();
		this.WeaponPrefab_1 = componentInChildren;
		if (componentInChildren == null)
		{
			return;
		}
		this.BaseSoundPlayer_1 = componentInChildren.GetComponent<BaseSoundPlayer>();
		BaseSoundPlayer baseSoundPlayer_ = this.BaseSoundPlayer_1;
		if (baseSoundPlayer_ != null)
		{
			baseSoundPlayer_.Init(this.ObservedPlayerView_0.PlayerBones.WeaponRoot, this.ObservedPlayerView_0);
		}
		this.WeaponManagerClass = (componentInChildren.ObjectInHands as WeaponManagerClass);
		AmmoItemClass ammoItemClass = underbarrelWeapon.Chamber.ContainedItem as AmmoItemClass;
		if (ammoItemClass != null)
		{
			this.WeaponManagerClass.SetRoundIntoWeapon(ammoItemClass, 0);
			this.FirearmsAnimator_0.SetAmmoInChamber(1f);
			return;
		}
		this.FirearmsAnimator_0.SetAmmoInChamber(0f);
	}

	// Token: 0x0600BF06 RID: 48902 RVA: 0x00538B78 File Offset: 0x00536D78
	public void BlindFire(int value)
	{
		if (!(this.Gclass2963_0 is FirearmHandsControllerClass))
		{
			return;
		}
		if (value != 0 && this.Gclass2954_0.ProceduralWeaponAnimation.IsAiming)
		{
			this.Gclass2954_0.ProceduralWeaponAnimation.IsAiming = false;
		}
		this.Gclass2954_0.ProceduralWeaponAnimation.StartBlindFire(value);
	}

	// Token: 0x0600BF07 RID: 48903 RVA: 0x001F6A62 File Offset: 0x001F4C62
	public void method_51()
	{
		this.Gclass2954_0.ProceduralWeaponAnimation.StartBlindFire(0);
	}

	// Token: 0x0600BF08 RID: 48904 RVA: 0x001F6A75 File Offset: 0x001F4C75
	public void AfterWeaponOut()
	{
		Action<Item> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(this.ItemInHands);
	}

	// Token: 0x0600BF09 RID: 48905 RVA: 0x00538BCC File Offset: 0x00536DCC
	public int method_52(ICommandMessage command)
	{
		if (command.Type == CommandMessageType.ReloadInternalMagWithOpenBolt)
		{
			GClass2878 gclass = command as GClass2878;
			if (gclass != null)
			{
				if (gclass.AmmoPackCount > gclass.MagFreeSpace)
				{
					return 2 + gclass.MagFreeSpace * 2;
				}
				return 2 + gclass.AmmoPackCount * 2;
			}
		}
		if (command.Type == CommandMessageType.SetHands)
		{
			GClass2830 gclass2 = command as GClass2830;
			if (gclass2 != null && gclass2.HandControllerType != EHandsControllerType.None)
			{
				return 5;
			}
		}
		return 10;
	}

	// Token: 0x0600BF0A RID: 48906 RVA: 0x001F6A8D File Offset: 0x001F4C8D
	public void SetFlagForInfoInReloadOperation(bool value)
	{
		this.Bool_5 = value;
	}

	// Token: 0x0600BF0B RID: 48907 RVA: 0x00538C34 File Offset: 0x00536E34
	public void DisableLightsState()
	{
		FirearmHandsControllerClass firearmHandsControllerClass = this.Gclass2963_0 as FirearmHandsControllerClass;
		if (firearmHandsControllerClass != null)
		{
			firearmHandsControllerClass.DisableLightsState();
		}
	}

	// Token: 0x0600BF0C RID: 48908 RVA: 0x001F6A96 File Offset: 0x001F4C96
	public void FastForward()
	{
		this.Gclass2963_0.FastForward();
	}

	// Token: 0x0600BF0D RID: 48909 RVA: 0x001F6AA3 File Offset: 0x001F4CA3
	[CompilerGenerated]
	public bool method_53()
	{
		return !this.Gclass919_0.IsVisible || this.Bool_3;
	}

	// Token: 0x0600BF0E RID: 48910 RVA: 0x001F6ABA File Offset: 0x001F4CBA
	[CompilerGenerated]
	public bool method_54()
	{
		return !this.Gclass919_0.IsVisible;
	}

	// Token: 0x040097D9 RID: 38873
	[CompilerGenerated]
	private Action<ValueTuple<Item, WeaponPrefab>, ValueTuple<Item, WeaponPrefab>> action_0;

	// Token: 0x040097DA RID: 38874
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x040097DB RID: 38875
	[CompilerGenerated]
	private Action<Item> action_2;

	// Token: 0x040097DC RID: 38876
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x040097DD RID: 38877
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;

	// Token: 0x040097DE RID: 38878
	[NonSerialized]
	public PlayerBones PlayerBones_0;

	// Token: 0x040097DF RID: 38879
	[NonSerialized]
	public IAnimator Ianimator_0;

	// Token: 0x040097E0 RID: 38880
	[NonSerialized]
	public GClass2974 Gclass2974_0;

	// Token: 0x040097E1 RID: 38881
	[NonSerialized]
	public GClass919 Gclass919_0;

	// Token: 0x040097E2 RID: 38882
	[NonSerialized]
	public Item Item_0_1;

	// Token: 0x040097E3 RID: 38883
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x040097E4 RID: 38884
	[NonSerialized]
	public WeaponPrefab WeaponPrefab_0;

	// Token: 0x040097E5 RID: 38885
	[NonSerialized]
	public BaseSoundPlayer BaseSoundPlayer_0;

	// Token: 0x040097E6 RID: 38886
	[NonSerialized]
	public FirearmsEffects FirearmsEffects_0;

	// Token: 0x040097E7 RID: 38887
	[NonSerialized]
	public EHandsControllerType EhandsControllerType_0;

	// Token: 0x040097E8 RID: 38888
	[NonSerialized]
	public WeaponPrefab WeaponPrefab_1;

	// Token: 0x040097E9 RID: 38889
	[NonSerialized]
	public BaseSoundPlayer BaseSoundPlayer_1;

	// Token: 0x040097EA RID: 38890
	[NonSerialized]
	public WeaponManagerClass WeaponManagerClass;

	// Token: 0x040097EB RID: 38891
	[NonSerialized]
	public FirearmsEffects FirearmsEffects_1;

	// Token: 0x040097EC RID: 38892
	[NonSerialized]
	public GClass2954 Gclass2954_0;

	// Token: 0x040097ED RID: 38893
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040097EE RID: 38894
	[NonSerialized]
	public float Float_0;

	// Token: 0x040097EF RID: 38895
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040097F0 RID: 38896
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040097F1 RID: 38897
	[NonSerialized]
	public GClass849<float> Gclass849_0;

	// Token: 0x040097F2 RID: 38898
	[NonSerialized]
	public GClass849<float> Gclass849_1;

	// Token: 0x040097F3 RID: 38899
	[NonSerialized]
	public Action Action_4;

	// Token: 0x040097F4 RID: 38900
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x040097F5 RID: 38901
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040097F6 RID: 38902
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x040097F7 RID: 38903
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040097F8 RID: 38904
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x040097F9 RID: 38905
	[NonSerialized]
	public float Float_1;

	// Token: 0x040097FA RID: 38906
	[NonSerialized]
	public bool Bool_7 = true;

	// Token: 0x040097FB RID: 38907
	[NonSerialized]
	public GClass2963 Gclass2963_0;

	// Token: 0x040097FC RID: 38908
	[NonSerialized]
	public bool Bool_8;

	// Token: 0x040097FD RID: 38909
	[NonSerialized]
	public bool Bool_9 = true;

	// Token: 0x040097FE RID: 38910
	[NonSerialized]
	public bool Bool_10;

	// Token: 0x040097FF RID: 38911
	[NonSerialized]
	public Dictionary<Transform, GInterface280> Dictionary_0 = new Dictionary<Transform, GInterface280>();

	// Token: 0x04009800 RID: 38912
	[NonSerialized]
	public Queue<ICommandMessage> Queue_0 = new Queue<ICommandMessage>();

	// Token: 0x04009801 RID: 38913
	[NonSerialized]
	public Queue<ICommandMessage> Queue_1 = new Queue<ICommandMessage>();

	// Token: 0x04009802 RID: 38914
	[NonSerialized]
	public bool Bool_11;

	// Token: 0x02002F98 RID: 12184
	[CompilerGenerated]
	[Serializable]
	public class Class2190
	{
		// Token: 0x06013976 RID: 80246 RVA: 0x0024CB17 File Offset: 0x0024AD17
		public bool method_0(Slot slot)
		{
			return slot.ContainedItem is Mod;
		}

		// Token: 0x06013977 RID: 80247 RVA: 0x0024CB27 File Offset: 0x0024AD27
		public Mod method_1(Slot slot)
		{
			return slot.ContainedItem as Mod;
		}

		// Token: 0x06013978 RID: 80248 RVA: 0x0024CB34 File Offset: 0x0024AD34
		public int method_2(Mod mod)
		{
			return mod.UniqueAnimationModID;
		}

		// Token: 0x06013979 RID: 80249 RVA: 0x0024CB3C File Offset: 0x0024AD3C
		public IEnumerable<EFT.InventoryLogic.IContainer> method_3(GClass3248 x)
		{
			return x.Containers;
		}

		// Token: 0x0601397A RID: 80250 RVA: 0x0024CB44 File Offset: 0x0024AD44
		public void method_4()
		{
		}

		// Token: 0x04010640 RID: 67136
		public static readonly HandsControllerClass.Class2190 class2190_0 = new HandsControllerClass.Class2190();

		// Token: 0x04010641 RID: 67137
		public static Func<Slot, bool> func_0;

		// Token: 0x04010642 RID: 67138
		public static Func<Slot, Mod> func_1;

		// Token: 0x04010643 RID: 67139
		public static Func<Mod, int> func_2;

		// Token: 0x04010644 RID: 67140
		public static Func<GClass3248, IEnumerable<EFT.InventoryLogic.IContainer>> func_3;

		// Token: 0x04010645 RID: 67141
		public static Action action_0;
	}

	// Token: 0x02002F99 RID: 12185
	[CompilerGenerated]
	public class Class2191
	{
		// Token: 0x0601397C RID: 80252 RVA: 0x0024CB4E File Offset: 0x0024AD4E
		public void method_0([TupleElementNames(new string[]
		{
			"item",
			null
		})] ValueTuple<Item, WeaponPrefab> oldHands, ValueTuple<Item, WeaponPrefab> newHands)
		{
			if (oldHands.Item1 != this.currentItem)
			{
				return;
			}
			this.HandsControllerClass.OnChangeInHandItem -= this.method_0;
			GInterface73 ginterface = this.audioMod;
			if (ginterface == null)
			{
				return;
			}
			ginterface.Clear();
		}

		// Token: 0x04010646 RID: 67142
		public HandsControllerClass HandsControllerClass;

		// Token: 0x04010647 RID: 67143
		public GInterface73 audioMod;

		// Token: 0x04010648 RID: 67144
		public Item currentItem;
	}

	// Token: 0x02002F9A RID: 12186
	[CompilerGenerated]
	public class Class2192
	{
		// Token: 0x0601397E RID: 80254 RVA: 0x0024CB8E File Offset: 0x0024AD8E
		public void method_0()
		{
			AssetPoolObject.ReturnToPool(this.objectToDelete.gameObject, true);
		}

		// Token: 0x04010649 RID: 67145
		public Transform objectToDelete;
	}

	// Token: 0x02002F9B RID: 12187
	[CompilerGenerated]
	public class Class2193
	{
		// Token: 0x06013980 RID: 80256 RVA: 0x0024CBA9 File Offset: 0x0024ADA9
		public GameObject method_0(Item item)
		{
			return Singleton<PoolManagerClass>.Instance.CreateItemUsablePrefab(item, this.player);
		}

		// Token: 0x06013981 RID: 80257 RVA: 0x0024CBBC File Offset: 0x0024ADBC
		public GameObject method_1(Item item)
		{
			return Singleton<PoolManagerClass>.Instance.CreateItem(item, Player.GetVisibleToCamera(this.player), this.player, true);
		}

		// Token: 0x0401064A RID: 67146
		public ObservedPlayerView player;
	}

	// Token: 0x02002F9C RID: 12188
	[CompilerGenerated]
	public class Class2194
	{
		// Token: 0x0401064B RID: 67147
		public Item item;

		// Token: 0x0401064C RID: 67148
		public HandsControllerClass HandsControllerClass;
	}

	// Token: 0x02002F9D RID: 12189
	[CompilerGenerated]
	public class Class2195
	{
		// Token: 0x06013984 RID: 80260 RVA: 0x006D344C File Offset: 0x006D164C
		public void method_0([TupleElementNames(new string[]
		{
			"item",
			null
		})] ValueTuple<Item, WeaponPrefab> oldHands, ValueTuple<Item, WeaponPrefab> newHands)
		{
			if (oldHands.Item1 != this.class2194_0.item)
			{
				return;
			}
			this.class2194_0.HandsControllerClass.OnChangeInHandItem -= this.method_0;
			GInterface73 ginterface = this.audioMod;
			if (ginterface == null)
			{
				return;
			}
			ginterface.Clear();
		}

		// Token: 0x0401064D RID: 67149
		public GInterface73 audioMod;

		// Token: 0x0401064E RID: 67150
		public HandsControllerClass.Class2194 class2194_0;
	}

	// Token: 0x02002F9E RID: 12190
	[CompilerGenerated]
	public class Class2196
	{
		// Token: 0x06013986 RID: 80262 RVA: 0x006D349C File Offset: 0x006D169C
		public void method_0()
		{
			this.class2194_0.HandsControllerClass.Ianimator_0.SetLayerWeight(this.knife.Template.AdditionalAnimationLayer, 0f);
			this.class2194_0.HandsControllerClass.Ianimator_0.SetLayerWeight(this.knife.Template.AdditionalAnimationLayer + 1, 0f);
		}

		// Token: 0x0401064F RID: 67151
		public KnifeComponent knife;

		// Token: 0x04010650 RID: 67152
		public HandsControllerClass.Class2194 class2194_0;
	}
}

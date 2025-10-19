using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AnimationEventSystem;
using EFT;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001795 RID: 6037
public abstract class GClass2963
{
	// Token: 0x17001E49 RID: 7753
	// (get) Token: 0x0600BE56 RID: 48726 RVA: 0x001F63EA File Offset: 0x001F45EA
	public FirearmsAnimator FirearmsAnimator
	{
		get
		{
			return this.BaseAnimationHandsController_0.HandsAnimator;
		}
	}

	// Token: 0x17001E4A RID: 7754
	// (get) Token: 0x0600BE57 RID: 48727 RVA: 0x001F63F7 File Offset: 0x001F45F7
	public BaseAnimationHandsController HandsAnimationController
	{
		get
		{
			return this.BaseAnimationHandsController_0;
		}
	}

	// Token: 0x0600BE58 RID: 48728 RVA: 0x005358EC File Offset: 0x00533AEC
	public static GClass2963 CreateInstance(EHandsControllerType controllerType, GameObject gameObject, IPlayer player, PlayerBones bones, HandsControllerClass handsController)
	{
		switch (controllerType)
		{
		case EHandsControllerType.Empty:
			return GClass2964.CreateInstance(gameObject);
		case EHandsControllerType.Firearm:
			return FirearmHandsControllerClass.CreateInstance(gameObject, handsController);
		case EHandsControllerType.Meds:
			return GClass2968.CreateInstance(gameObject);
		case EHandsControllerType.Grenade:
		case EHandsControllerType.QuickGrenade:
			return GClass2966.CreateInstance(gameObject, player, bones, handsController);
		case EHandsControllerType.Knife:
		case EHandsControllerType.QuickKnife:
			return GClass2967.CreateInstance(gameObject, handsController);
		case EHandsControllerType.UsableItem:
			return GClass2970.CreateInstance(gameObject, handsController.ItemInHands, handsController.ItemGameObject);
		case EHandsControllerType.QuickUseItem:
			return GClass2969.CreateInstance(gameObject);
		default:
			return GClass2964.CreateInstance(gameObject);
		}
	}

	// Token: 0x0600BE59 RID: 48729 RVA: 0x001F63FF File Offset: 0x001F45FF
	public GClass2963(BaseAnimationHandsController handsAnimationController)
	{
		this.BaseAnimationHandsController_0 = handsAnimationController;
	}

	// Token: 0x0600BE5A RID: 48730 RVA: 0x001F6422 File Offset: 0x001F4622
	public void Setup(HandsControllerClass handsController, IAnimator playerAnimator, FirearmsAnimator weaponPrefabFirearmsAnimator, AnimationEventsEmitter weaponPrefabAnimationEventsEmitter, EHandsControllerType handsControllerType, Func<bool> needFastForward, Func<bool> isPlayerCulled)
	{
		this.HandsControllerClass = handsController;
		this.BaseAnimationHandsController_0.Setup(playerAnimator, weaponPrefabFirearmsAnimator, weaponPrefabAnimationEventsEmitter, handsControllerType, handsController.BundleAnimationBones, needFastForward, isPlayerCulled);
	}

	// Token: 0x0600BE5B RID: 48731 RVA: 0x001F6446 File Offset: 0x001F4646
	public virtual Task Spawn(float animationSpeed)
	{
		return this.BaseAnimationHandsController_0.Spawn(animationSpeed);
	}

	// Token: 0x0600BE5C RID: 48732 RVA: 0x00535974 File Offset: 0x00533B74
	public virtual Task Unspawn(float animationSpeed, bool fastHide)
	{
		GClass2963.Struct826 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2963_0 = this;
		@struct.animationSpeed = animationSpeed;
		@struct.fastHide = fastHide;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2963.Struct826>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600BE5D RID: 48733 RVA: 0x001F6454 File Offset: 0x001F4654
	public virtual void Destroy()
	{
		this.BaseAnimationHandsController_0.Destroy();
		UnityEngine.Object.Destroy(this.BaseAnimationHandsController_0);
	}

	// Token: 0x0600BE5E RID: 48734 RVA: 0x005359C8 File Offset: 0x00533BC8
	public Task ChangeMod()
	{
		return this.BaseAnimationHandsController_0.InitiateOperation<GClass2913, GStruct334, GInterface320>(default(GStruct334)).Complete;
	}

	// Token: 0x0600BE5F RID: 48735
	public abstract Task Execute(ICommandMessage command);

	// Token: 0x0600BE60 RID: 48736 RVA: 0x001F646C File Offset: 0x001F466C
	public void FastForward()
	{
		this.BaseAnimationHandsController_0.FastForwardCurrentOperation(true);
	}

	// Token: 0x040097C0 RID: 38848
	[NonSerialized]
	public TimeSpan TimeSpan_0 = TimeSpan.FromSeconds(10.0);

	// Token: 0x040097C1 RID: 38849
	[NonSerialized]
	public BaseAnimationHandsController BaseAnimationHandsController_0;

	// Token: 0x040097C2 RID: 38850
	[NonSerialized]
	public HandsControllerClass HandsControllerClass;
}

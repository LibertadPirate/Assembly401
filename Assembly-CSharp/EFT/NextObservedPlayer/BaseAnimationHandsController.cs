using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AnimationEventSystem;
using UnityEngine;

namespace EFT.NextObservedPlayer
{
	// Token: 0x02001776 RID: 6006
	public abstract class BaseAnimationHandsController : MonoBehaviour, IActorEvents
	{
		// Token: 0x17001E07 RID: 7687
		// (get) Token: 0x0600BCAB RID: 48299 RVA: 0x001F4FF5 File Offset: 0x001F31F5
		public GClass2904 CurrentHandsOperationCallbacks
		{
			get
			{
				if (this._currentHandsOperation == null)
				{
					return this.gclass2904_0;
				}
				return this._currentHandsOperation.Callbacks;
			}
		}

		// Token: 0x17001E08 RID: 7688
		// (get) Token: 0x0600BCAC RID: 48300
		public abstract Dictionary<Type, Func<GInterface322>> HandsOperationFactories { get; }

		// Token: 0x17001E09 RID: 7689
		// (get) Token: 0x0600BCAD RID: 48301 RVA: 0x001F5011 File Offset: 0x001F3211
		public IAnimator BodyAnimator
		{
			get
			{
				return this.ianimator_0;
			}
		}

		// Token: 0x17001E0A RID: 7690
		// (get) Token: 0x0600BCAE RID: 48302 RVA: 0x001F5019 File Offset: 0x001F3219
		public FirearmsAnimator HandsAnimator
		{
			get
			{
				return this.firearmsAnimator_0;
			}
		}

		// Token: 0x17001E0B RID: 7691
		// (get) Token: 0x0600BCAF RID: 48303 RVA: 0x001F5021 File Offset: 0x001F3221
		// (set) Token: 0x0600BCB0 RID: 48304 RVA: 0x001F5029 File Offset: 0x001F3229
		public AnimationEventsEmitter AnimationEventsEmitter
		{
			get
			{
				return this.animationEventsEmitter_0;
			}
			set
			{
				this.animationEventsEmitter_0 = value;
			}
		}

		// Token: 0x0600BCB1 RID: 48305 RVA: 0x0052F670 File Offset: 0x0052D870
		public void Setup(IAnimator bodyAnimator, FirearmsAnimator handsAnimator, AnimationEventsEmitter animationEventsEmitter, EHandsControllerType controllerType, GClass2954 bundleAnimationBones, Func<bool> NeedFastForward, Func<bool> isPlayerCulled)
		{
			this.gclass2954_0 = bundleAnimationBones;
			this.func_0 = NeedFastForward;
			this.func_1 = isPlayerCulled;
			this.ianimator_0 = bodyAnimator;
			this.SetHandsAnimator(handsAnimator);
			this.animationEventsEmitter_0 = animationEventsEmitter;
			this.firearmsAnimator_0.AddEventsConsumer(this);
			this.compositeDisposableClass.AddDisposable(new Action(this.method_1));
			this._handsControllerType = controllerType;
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3559>(new Action<GClass3559>(this.method_2));
		}

		// Token: 0x0600BCB2 RID: 48306 RVA: 0x001F5032 File Offset: 0x001F3232
		public void SetHandsAnimator(FirearmsAnimator firearmsAnimator)
		{
			this.firearmsAnimator_0 = firearmsAnimator;
		}

		// Token: 0x0600BCB3 RID: 48307 RVA: 0x001F503B File Offset: 0x001F323B
		public Task Spawn(float animationSpeed)
		{
			return this.InitiateOperation<GClass2949, float, GInterface320>(animationSpeed).Complete;
		}

		// Token: 0x0600BCB4 RID: 48308 RVA: 0x001F5049 File Offset: 0x001F3249
		public Task Unspawn(GClass2944.GStruct362 input)
		{
			return this.InitiateOperation<GClass2944, GClass2944.GStruct362, GInterface320>(input).Complete;
		}

		// Token: 0x0600BCB5 RID: 48309 RVA: 0x001F5057 File Offset: 0x001F3257
		public void Complete()
		{
			this.IsCompleted = true;
		}

		// Token: 0x0600BCB6 RID: 48310 RVA: 0x001F5060 File Offset: 0x001F3260
		public virtual void Destroy()
		{
			this.compositeDisposableClass.Dispose();
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600BCB7 RID: 48311 RVA: 0x0052F704 File Offset: 0x0052D904
		public TO InitiateOperation<TCreateOperation, TI, TO>(TI input) where TCreateOperation : GClass2905<TI, TO> where TO : GInterface320
		{
			Type typeFromHandle = typeof(TCreateOperation);
			Func<GInterface322> func;
			if (this.HandsOperationFactories.TryGetValue(typeFromHandle, out func))
			{
				TCreateOperation tcreateOperation = (TCreateOperation)((object)func());
				GInterface322 currentHandsOperation = this._currentHandsOperation;
				GInterface322 currentHandsOperation2 = this._currentHandsOperation;
				if (currentHandsOperation2 != null)
				{
					currentHandsOperation2.Transition(typeFromHandle, tcreateOperation);
				}
				GInterface322 currentHandsOperation3 = this._currentHandsOperation;
				if (currentHandsOperation3 != null)
				{
					currentHandsOperation3.Exit(tcreateOperation);
				}
				this._currentHandsOperation = tcreateOperation;
				tcreateOperation.SetController(this);
				this._currentHandsOperation.Entry(currentHandsOperation);
				TO result = tcreateOperation.Start(input);
				if (this.func_0())
				{
					this.FastForwardCurrentOperation(false);
				}
				return result;
			}
			throw new Exception(string.Format("Factory type '{0}' not found", typeFromHandle));
		}

		// Token: 0x0600BCB8 RID: 48312 RVA: 0x001F507D File Offset: 0x001F327D
		public void method_0()
		{
			if (this.func_0())
			{
				this.FastForwardCurrentOperation(false);
			}
		}

		// Token: 0x0600BCB9 RID: 48313 RVA: 0x0052F7C8 File Offset: 0x0052D9C8
		public void FastForwardCurrentOperation(bool ignoreAllAndForce = false)
		{
			if (this._currentHandsOperation != null && (ignoreAllAndForce || this._currentHandsOperation.CanFastForward || this.func_1()))
			{
				this._currentHandsOperation.FastForward();
				this._currentHandsOperation.Callbacks.Reset();
			}
		}

		// Token: 0x0600BCBA RID: 48314 RVA: 0x001F5093 File Offset: 0x001F3293
		public void CheckAbortCurrentOperation(CommandMessageType messageType)
		{
			GInterface322 currentHandsOperation = this._currentHandsOperation;
			if (currentHandsOperation == null)
			{
				return;
			}
			currentHandsOperation.CheckAbort(messageType);
		}

		// Token: 0x0600BCBB RID: 48315 RVA: 0x001F50A6 File Offset: 0x001F32A6
		public void Update()
		{
			this.animationEventsEmitter_0.EmitEvents();
		}

		// Token: 0x0600BCBC RID: 48316 RVA: 0x001F50B3 File Offset: 0x001F32B3
		public void ResetAimingAnimationsFlags()
		{
			this.HandsAnimator.SetAimingIn(false);
			this.HandsAnimator.SetAimingOut(false);
			this.HandsAnimator.SetPrevAimingFloat(false);
		}

		// Token: 0x0600BCBD RID: 48317 RVA: 0x001F50D9 File Offset: 0x001F32D9
		public void SetAimingInAnimator(bool isAiming)
		{
			this.HandsAnimator.SetAiming(isAiming);
			this.HandsAnimator.SetAimingIn(isAiming);
			this.HandsAnimator.SetAimingOut(!isAiming);
			this.HandsAnimator.SetPrevAimingFloat(!isAiming);
		}

		// Token: 0x0600BCBE RID: 48318 RVA: 0x001F5111 File Offset: 0x001F3311
		public virtual void OnAddAmmoInChamber()
		{
			Action addAmmoInChamber = this.CurrentHandsOperationCallbacks.AddAmmoInChamber;
			if (addAmmoInChamber == null)
			{
				return;
			}
			addAmmoInChamber();
		}

		// Token: 0x0600BCBF RID: 48319 RVA: 0x001F5128 File Offset: 0x001F3328
		public virtual void OnAddAmmoInMag()
		{
			Action addAmmoInMag = this.CurrentHandsOperationCallbacks.AddAmmoInMag;
			if (addAmmoInMag == null)
			{
				return;
			}
			addAmmoInMag();
		}

		// Token: 0x0600BCC0 RID: 48320 RVA: 0x001F513F File Offset: 0x001F333F
		public virtual void OnCook()
		{
			Action onCook = this.CurrentHandsOperationCallbacks.OnCook;
			if (onCook == null)
			{
				return;
			}
			onCook();
		}

		// Token: 0x0600BCC1 RID: 48321 RVA: 0x001F5156 File Offset: 0x001F3356
		public virtual void OnDelAmmoChamber()
		{
			Action removeAmmoFromChamber = this.CurrentHandsOperationCallbacks.RemoveAmmoFromChamber;
			if (removeAmmoFromChamber == null)
			{
				return;
			}
			removeAmmoFromChamber();
		}

		// Token: 0x0600BCC2 RID: 48322 RVA: 0x001F516D File Offset: 0x001F336D
		public virtual void OnDelAmmoFromMag()
		{
		}

		// Token: 0x0600BCC3 RID: 48323 RVA: 0x001F516F File Offset: 0x001F336F
		public virtual void OnArm()
		{
			this.firearmsAnimator_0.SetHammerArmed(true);
		}

		// Token: 0x0600BCC4 RID: 48324 RVA: 0x001F517D File Offset: 0x001F337D
		public virtual void OnDisarm()
		{
			this.firearmsAnimator_0.SetHammerArmed(false);
			Action disarm = this.CurrentHandsOperationCallbacks.Disarm;
			if (disarm == null)
			{
				return;
			}
			disarm();
		}

		// Token: 0x0600BCC5 RID: 48325 RVA: 0x001F51A0 File Offset: 0x001F33A0
		public virtual void OnFireEnd()
		{
			this.firearmsAnimator_0.SetFire(false);
			Action onFireEnd = this.CurrentHandsOperationCallbacks.OnFireEnd;
			if (onFireEnd == null)
			{
				return;
			}
			onFireEnd();
		}

		// Token: 0x0600BCC6 RID: 48326 RVA: 0x001F51C3 File Offset: 0x001F33C3
		public virtual void OnFiringBullet()
		{
			Action onFiringBullet = this.CurrentHandsOperationCallbacks.OnFiringBullet;
			if (onFiringBullet == null)
			{
				return;
			}
			onFiringBullet();
		}

		// Token: 0x0600BCC7 RID: 48327 RVA: 0x001F51DA File Offset: 0x001F33DA
		public virtual void OnFoldOff()
		{
			Action onFoldOff = this.CurrentHandsOperationCallbacks.OnFoldOff;
			if (onFoldOff == null)
			{
				return;
			}
			onFoldOff();
		}

		// Token: 0x0600BCC8 RID: 48328 RVA: 0x001F51F1 File Offset: 0x001F33F1
		public virtual void OnFoldOn()
		{
			Action onFoldOn = this.CurrentHandsOperationCallbacks.OnFoldOn;
			if (onFoldOn == null)
			{
				return;
			}
			onFoldOn();
		}

		// Token: 0x0600BCC9 RID: 48329 RVA: 0x001F5208 File Offset: 0x001F3408
		public virtual void OnIdleStart()
		{
			this.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
			this.gclass2954_0.SetAnimatorLeftStanceToCacheValueInIdleState();
			this.ResetAimingAnimationsFlags();
		}

		// Token: 0x0600BCCA RID: 48330 RVA: 0x001F5230 File Offset: 0x001F3430
		public virtual void OnLauncherAppeared()
		{
			Action launcherAppeared = this.CurrentHandsOperationCallbacks.LauncherAppeared;
			if (launcherAppeared == null)
			{
				return;
			}
			launcherAppeared();
		}

		// Token: 0x0600BCCB RID: 48331 RVA: 0x001F5247 File Offset: 0x001F3447
		public virtual void OnLauncherDisappeared()
		{
			Action launcherDissapeared = this.CurrentHandsOperationCallbacks.LauncherDissapeared;
			if (launcherDissapeared == null)
			{
				return;
			}
			launcherDissapeared();
		}

		// Token: 0x0600BCCC RID: 48332 RVA: 0x001F525E File Offset: 0x001F345E
		public virtual void OnMagHide()
		{
			Action onMagHide = this.CurrentHandsOperationCallbacks.OnMagHide;
			if (onMagHide == null)
			{
				return;
			}
			onMagHide();
		}

		// Token: 0x0600BCCD RID: 48333 RVA: 0x001F5275 File Offset: 0x001F3475
		public virtual void OnMagIn()
		{
			Action onMagIn = this.CurrentHandsOperationCallbacks.OnMagIn;
			if (onMagIn == null)
			{
				return;
			}
			onMagIn();
		}

		// Token: 0x0600BCCE RID: 48334 RVA: 0x001F528C File Offset: 0x001F348C
		public virtual void OnMagOut()
		{
			Action onMagOut = this.CurrentHandsOperationCallbacks.OnMagOut;
			if (onMagOut == null)
			{
				return;
			}
			onMagOut();
		}

		// Token: 0x0600BCCF RID: 48335 RVA: 0x001F52A3 File Offset: 0x001F34A3
		public virtual void OnMagShow()
		{
			Action onMagShow = this.CurrentHandsOperationCallbacks.OnMagShow;
			if (onMagShow == null)
			{
				return;
			}
			onMagShow();
		}

		// Token: 0x0600BCD0 RID: 48336 RVA: 0x001F52BA File Offset: 0x001F34BA
		public virtual void OnMessageName()
		{
		}

		// Token: 0x0600BCD1 RID: 48337 RVA: 0x001F52BC File Offset: 0x001F34BC
		public virtual void OnMalfunctionOff()
		{
			Action malfunctionOff = this.CurrentHandsOperationCallbacks.MalfunctionOff;
			if (malfunctionOff == null)
			{
				return;
			}
			malfunctionOff();
		}

		// Token: 0x0600BCD2 RID: 48338 RVA: 0x001F52D3 File Offset: 0x001F34D3
		public virtual void OnModChanged()
		{
			Action onModChanged = this.CurrentHandsOperationCallbacks.OnModChanged;
			if (onModChanged == null)
			{
				return;
			}
			onModChanged();
		}

		// Token: 0x0600BCD3 RID: 48339 RVA: 0x001F52EA File Offset: 0x001F34EA
		public virtual void OnOffBoltCatch()
		{
			this.HandsAnimator.SetBoltCatch(false);
		}

		// Token: 0x0600BCD4 RID: 48340 RVA: 0x001F52F8 File Offset: 0x001F34F8
		public virtual void OnOnBoltCatch()
		{
			this.HandsAnimator.SetBoltCatch(true);
		}

		// Token: 0x0600BCD5 RID: 48341 RVA: 0x001F5306 File Offset: 0x001F3506
		public virtual void OnPutMagToRig()
		{
		}

		// Token: 0x0600BCD6 RID: 48342 RVA: 0x001F5308 File Offset: 0x001F3508
		public virtual void OnRemoveShell()
		{
			Action removeShell = this.CurrentHandsOperationCallbacks.RemoveShell;
			if (removeShell == null)
			{
				return;
			}
			removeShell();
		}

		// Token: 0x0600BCD7 RID: 48343 RVA: 0x001F531F File Offset: 0x001F351F
		public virtual void OnReplaceSecondMag()
		{
		}

		// Token: 0x0600BCD8 RID: 48344 RVA: 0x001F5321 File Offset: 0x001F3521
		public virtual void OnShellEject()
		{
			Action shellEject = this.CurrentHandsOperationCallbacks.ShellEject;
			if (shellEject == null)
			{
				return;
			}
			shellEject();
		}

		// Token: 0x0600BCD9 RID: 48345 RVA: 0x001F5338 File Offset: 0x001F3538
		public virtual void OnShowAmmo(bool BoolParam)
		{
			Action showAmmo = this.CurrentHandsOperationCallbacks.ShowAmmo;
			if (showAmmo == null)
			{
				return;
			}
			showAmmo();
		}

		// Token: 0x0600BCDA RID: 48346 RVA: 0x001F534F File Offset: 0x001F354F
		public virtual void OnShowMag()
		{
		}

		// Token: 0x0600BCDB RID: 48347 RVA: 0x001F5351 File Offset: 0x001F3551
		public virtual void OnSliderOut()
		{
		}

		// Token: 0x0600BCDC RID: 48348 RVA: 0x001F5353 File Offset: 0x001F3553
		public void OutUse()
		{
		}

		// Token: 0x0600BCDD RID: 48349 RVA: 0x001F5355 File Offset: 0x001F3555
		public virtual void OnSound(string StringParam)
		{
			Action dryFireSound = this.CurrentHandsOperationCallbacks.DryFireSound;
			if (dryFireSound == null)
			{
				return;
			}
			dryFireSound();
		}

		// Token: 0x0600BCDE RID: 48350 RVA: 0x001F536C File Offset: 0x001F356C
		public virtual void OnSoundAtPoint(string StringParam)
		{
		}

		// Token: 0x0600BCDF RID: 48351 RVA: 0x001F536E File Offset: 0x001F356E
		public virtual void OnStartUtilityOperation()
		{
		}

		// Token: 0x0600BCE0 RID: 48352 RVA: 0x001F5370 File Offset: 0x001F3570
		public virtual void OnThirdAction(int IntParam)
		{
			this.ianimator_0.SetInteger(PlayerAnimator.FIRST_PERSON_ACTION, IntParam);
		}

		// Token: 0x0600BCE1 RID: 48353 RVA: 0x001F5383 File Offset: 0x001F3583
		public virtual void OnUseProp(bool BoolParam)
		{
			GClass2954 gclass = this.gclass2954_0;
			if (gclass == null)
			{
				return;
			}
			gclass.SetPropVisibility(BoolParam);
		}

		// Token: 0x0600BCE2 RID: 48354 RVA: 0x001F5396 File Offset: 0x001F3596
		public virtual void OnUseSecondMagForReload()
		{
		}

		// Token: 0x0600BCE3 RID: 48355 RVA: 0x001F5398 File Offset: 0x001F3598
		public virtual void OnWeapIn()
		{
			Action onWeapIn = this.CurrentHandsOperationCallbacks.OnWeapIn;
			if (onWeapIn == null)
			{
				return;
			}
			onWeapIn();
		}

		// Token: 0x0600BCE4 RID: 48356 RVA: 0x001F53AF File Offset: 0x001F35AF
		public virtual void OnWeapOut()
		{
			Action onWeapOut = this.CurrentHandsOperationCallbacks.OnWeapOut;
			if (onWeapOut == null)
			{
				return;
			}
			onWeapOut();
		}

		// Token: 0x0600BCE5 RID: 48357 RVA: 0x001F53C6 File Offset: 0x001F35C6
		public virtual void OnBackpackDrop()
		{
		}

		// Token: 0x0600BCE6 RID: 48358 RVA: 0x001F53C8 File Offset: 0x001F35C8
		public virtual void OnComboPlanning()
		{
		}

		// Token: 0x0600BCE7 RID: 48359 RVA: 0x001F53CA File Offset: 0x001F35CA
		public virtual void OnCurrentAnimStateEnded()
		{
		}

		// Token: 0x0600BCE8 RID: 48360 RVA: 0x001F53CC File Offset: 0x001F35CC
		public virtual void OnSetActiveObject(int objectID)
		{
		}

		// Token: 0x0600BCE9 RID: 48361 RVA: 0x001F53CE File Offset: 0x001F35CE
		public virtual void OnDeactivateObject(int objectID)
		{
		}

		// Token: 0x0600BCEA RID: 48362 RVA: 0x001F53D0 File Offset: 0x001F35D0
		public void ReloadTest()
		{
		}

		// Token: 0x0600BCEB RID: 48363 RVA: 0x001F53D2 File Offset: 0x001F35D2
		public void BipodOpen()
		{
		}

		// Token: 0x0600BCEC RID: 48364 RVA: 0x001F53D4 File Offset: 0x001F35D4
		public void BipodClose()
		{
		}

		// Token: 0x0600BCED RID: 48365 RVA: 0x001F53D6 File Offset: 0x001F35D6
		public void AimReady()
		{
			this.HandsAnimator.SetAimingFloat(1f);
		}

		// Token: 0x0600BCEE RID: 48366 RVA: 0x001F53E8 File Offset: 0x001F35E8
		public void IdleReady()
		{
			this.HandsAnimator.SetAimingFloat(0f);
		}

		// Token: 0x0600BCEF RID: 48367 RVA: 0x001F53FA File Offset: 0x001F35FA
		public void DropWeapon()
		{
		}

		// Token: 0x0600BCF0 RID: 48368 RVA: 0x001F53FC File Offset: 0x001F35FC
		public BaseAnimationHandsController()
		{
		}

		// Token: 0x0600BCF1 RID: 48369 RVA: 0x001F541A File Offset: 0x001F361A
		[CompilerGenerated]
		public void method_1()
		{
			this.firearmsAnimator_0.RemoveEventsConsumer(this);
		}

		// Token: 0x0600BCF2 RID: 48370 RVA: 0x001F5428 File Offset: 0x001F3628
		[CompilerGenerated]
		public void method_2(GClass3559 raisedEvent)
		{
			this.method_0();
		}

		// Token: 0x040096B9 RID: 38585
		protected EHandsControllerType _handsControllerType;

		// Token: 0x040096BA RID: 38586
		private IAnimator ianimator_0;

		// Token: 0x040096BB RID: 38587
		private FirearmsAnimator firearmsAnimator_0;

		// Token: 0x040096BC RID: 38588
		private AnimationEventsEmitter animationEventsEmitter_0;

		// Token: 0x040096BD RID: 38589
		private Func<bool> func_0;

		// Token: 0x040096BE RID: 38590
		private Func<bool> func_1;

		// Token: 0x040096BF RID: 38591
		private Action action_0;

		// Token: 0x040096C0 RID: 38592
		private GClass2954 gclass2954_0;

		// Token: 0x040096C1 RID: 38593
		private GClass2904 gclass2904_0 = new GClass2904();

		// Token: 0x040096C2 RID: 38594
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x040096C3 RID: 38595
		protected GInterface322 _currentHandsOperation;

		// Token: 0x040096C4 RID: 38596
		public bool IsCompleted;
	}
}

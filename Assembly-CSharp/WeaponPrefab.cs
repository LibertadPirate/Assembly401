using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AnimationEventSystem;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using EFT.Visual;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000626 RID: 1574
[DisallowMultipleComponent]
public class WeaponPrefab : AssetPoolObject, GInterface31
{
	// Token: 0x17000873 RID: 2163
	// (get) Token: 0x06003485 RID: 13445 RVA: 0x00199AF1 File Offset: 0x00197CF1
	public IAnimator Animator
	{
		get
		{
			return this.ianimator_0;
		}
	}

	// Token: 0x17000874 RID: 2164
	// (get) Token: 0x06003486 RID: 13446 RVA: 0x00199AF9 File Offset: 0x00197CF9
	public FirearmsAnimator FirearmsAnimator
	{
		get
		{
			return this.firearmsAnimator_0;
		}
	}

	// Token: 0x17000875 RID: 2165
	// (get) Token: 0x06003487 RID: 13447 RVA: 0x00199B01 File Offset: 0x00197D01
	public AnimationEventsEmitter AnimationEventsEmitter
	{
		get
		{
			return this.animationEventsEmitter_0;
		}
	}

	// Token: 0x17000876 RID: 2166
	// (get) Token: 0x06003488 RID: 13448 RVA: 0x00199B09 File Offset: 0x00197D09
	public GameObject WeaponObject
	{
		get
		{
			return this._weaponObject;
		}
	}

	// Token: 0x17000877 RID: 2167
	// (get) Token: 0x06003489 RID: 13449 RVA: 0x00199B11 File Offset: 0x00197D11
	public RuntimeAnimatorController AnimatorController
	{
		get
		{
			return this._originalAnimatorController;
		}
	}

	// Token: 0x17000878 RID: 2168
	// (get) Token: 0x0600348A RID: 13450 RVA: 0x00199B19 File Offset: 0x00197D19
	public List<HotObject> HotObjects
	{
		get
		{
			return this.list_0;
		}
	}

	// Token: 0x17000879 RID: 2169
	// (get) Token: 0x0600348B RID: 13451 RVA: 0x00199B21 File Offset: 0x00197D21
	public bool IsUnderbarrelWeaponPrefab
	{
		get
		{
			return this.ResourceType.ItemTemplate is LauncherTemplateClass;
		}
	}

	// Token: 0x1700087A RID: 2170
	// (get) Token: 0x0600348C RID: 13452 RVA: 0x00199B36 File Offset: 0x00197D36
	public new Renderer[] Renderers
	{
		get
		{
			this.RecalculateObjectInstanceRenderers();
			return this.renderer_0 ?? Array.Empty<Renderer>();
		}
	}

	// Token: 0x1700087B RID: 2171
	// (get) Token: 0x0600348D RID: 13453 RVA: 0x0033F6B0 File Offset: 0x0033D8B0
	public float CurrentOverheat
	{
		get
		{
			if (this.weapon_0 == null)
			{
				return 0f;
			}
			if (Math.Abs(this.weapon_0.MalfState.LastShotTime - this.float_0) < Mathf.Epsilon)
			{
				return 0f;
			}
			float num;
			float currentOverheat = this.weapon_0.GetCurrentOverheat(GClass1891.PastTime, Singleton<BackendConfigSettingsClass>.Instance.Overheat, this.list_2, out num);
			if (currentOverheat < Mathf.Epsilon)
			{
				this.float_0 = this.weapon_0.MalfState.LastShotTime;
			}
			return currentOverheat;
		}
	}

	// Token: 0x0600348E RID: 13454 RVA: 0x00199B4D File Offset: 0x00197D4D
	public void RecalculateObjectInstanceRenderers()
	{
		this.renderer_0 = base.gameObject.GetComponentsInChildren<Renderer>(true);
	}

	// Token: 0x0600348F RID: 13455 RVA: 0x00199B61 File Offset: 0x00197D61
	public void SetUnderbarrelFastAnimator(Player player)
	{
		player._underbarrelFastAnimator = this.ianimator_0;
		this.ianimator_0.enabled = (player.ArmsUpdateMode == Player.EUpdateMode.Auto);
		this.ianimator_0.updateMode = ((player.ArmsUpdateQueue == EUpdateQueue.FixedUpdate) ? AnimatorUpdateMode.AnimatePhysics : AnimatorUpdateMode.Normal);
	}

	// Token: 0x06003490 RID: 13456 RVA: 0x00199B9B File Offset: 0x00197D9B
	public void ResetUnderbarrelFastAnimator(Player player)
	{
		player._underbarrelFastAnimator = null;
	}

	// Token: 0x06003491 RID: 13457 RVA: 0x00199BA4 File Offset: 0x00197DA4
	public Transform Init(IPlayer player, bool parent)
	{
		this.iplayer_0 = player;
		this.CacheInternalObjects();
		if (!parent)
		{
			return null;
		}
		return this.method_2(player);
	}

	// Token: 0x06003492 RID: 13458 RVA: 0x0033F734 File Offset: 0x0033D934
	public void InitMalfunctionState(Weapon weapon, bool hasPlayer, bool malfunctionKnown, out AmmoPoolObject ammoPoolObject)
	{
		this.InitHotObjects(weapon);
		IAnimator animator = this.ianimator_1 ?? this.ianimator_0;
		WeaponAnimationSpeedControllerClass.SetMalfunctionType(animator, (int)weapon.MalfState.State);
		if (!malfunctionKnown && (weapon.MalfState.State == Weapon.EMalfunctionState.Misfire || weapon.MalfState.State == Weapon.EMalfunctionState.SoftSlide || weapon.MalfState.State == Weapon.EMalfunctionState.HardSlide))
		{
			WeaponAnimationSpeedControllerClass.SetMisfireSlideUnknown(animator, malfunctionKnown);
		}
		ammoPoolObject = null;
		WeaponAnimationSpeedControllerClass.SetMalfunction(animator, (int)weapon.MalfState.State);
		animator.SetLayerWeight(animator.GetLayerIndex("Malfunction"), 1f);
		AmmoItemClass malfunctionedAmmo = weapon.MalfState.MalfunctionedAmmo;
		GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateItem(malfunctionedAmmo, true);
		Transform shellParent = TransformHelperClass.FindActiveTransformRecursive(this._localWeaponRoot, "shellport");
		ammoPoolObject = gameObject.GetComponent<AmmoPoolObject>();
		ammoPoolObject.SetUsed(weapon.MalfState.State != Weapon.EMalfunctionState.Feed);
		WeaponManagerClass.ParentShellToTransform(ammoPoolObject.gameObject, shellParent);
		if (!hasPlayer)
		{
			animator.SetLayerWeight(animator.GetLayerIndex("Malfunction"), 1f);
			if (weapon.GetFoldable() != null)
			{
				int layerIndex = animator.GetLayerIndex("Stock");
				if (layerIndex >= 0 && layerIndex < animator.layerCount)
				{
					animator.SetLayerWeight(layerIndex, (float)(weapon.Folded ? 1 : 0));
				}
				WeaponAnimationSpeedControllerClass.SetStockFolded(animator, weapon.Folded);
			}
			bool activeSelf = base.gameObject.activeSelf;
			base.gameObject.SetActive(true);
			animator.Play("IDLE", 1, 0.1f);
			animator.Update(0.01f);
			base.gameObject.SetActive(activeSelf);
		}
		WeaponAnimationSpeedControllerClass.SetMalfunction(animator, -1);
	}

	// Token: 0x06003493 RID: 13459 RVA: 0x0033F8D0 File Offset: 0x0033DAD0
	public void RevertMalfunctionState(Weapon weapon, bool hasPlayer, bool force = false)
	{
		this.InitHotObjects(weapon);
		if (!force && (hasPlayer || this.ianimator_0.GetLayerIndex("Malfunction") == -1))
		{
			return;
		}
		WeaponAnimationSpeedControllerClass.SetMalfunction(this.ianimator_0, 0);
		WeaponAnimationSpeedControllerClass.SetMalfunctionType(this.ianimator_0, 0);
		if (this.ianimator_0 != null)
		{
			GClass1446 gclass = this.ianimator_0 as GClass1446;
			if (gclass == null || !(gclass.Animator == null))
			{
				if (weapon.GetFoldable() != null)
				{
					int layerIndex = this.ianimator_0.GetLayerIndex("Stock");
					if (layerIndex >= 0 && layerIndex < this.ianimator_0.layerCount)
					{
						this.ianimator_0.SetLayerWeight(layerIndex, (float)(weapon.Folded ? 1 : 0));
					}
					WeaponAnimationSpeedControllerClass.SetStockFolded(this.ianimator_0, weapon.Folded);
				}
				bool activeSelf = base.gameObject.activeSelf;
				base.gameObject.SetActive(true);
				this.method_1();
				this.ianimator_0.SetLayerWeight(this.ianimator_0.GetLayerIndex("Malfunction"), 0f);
				this.ianimator_0.Play("IDLE", 1, 0.1f);
				this.ianimator_0.Update(0.01f);
				base.gameObject.SetActive(activeSelf);
				return;
			}
		}
	}

	// Token: 0x06003494 RID: 13460 RVA: 0x0033FA08 File Offset: 0x0033DC08
	public void method_1()
	{
		GInterface137[] behaviours = this.ianimator_0.GetBehaviours<GInterface137>();
		for (int i = 0; i < behaviours.Length; i++)
		{
			behaviours[i].EventsContainer.ResetCache();
		}
	}

	// Token: 0x06003495 RID: 13461 RVA: 0x00199BBF File Offset: 0x00197DBF
	public void InitHotObjects(Weapon weapon)
	{
		this.weapon_0 = weapon;
		this.list_2.Clear();
		this.weapon_0.GetAllItemsNonAlloc(this.list_2, false, true);
		this.method_6();
		this.method_7();
		this.method_8();
	}

	// Token: 0x06003496 RID: 13462 RVA: 0x0033FA3C File Offset: 0x0033DC3C
	public Transform method_2([CanBeNull] IPlayer player)
	{
		if (player != null)
		{
			base.transform.parent = null;
		}
		base.gameObject.SetActive(true);
		if (this.ObjectInHands != null)
		{
			this.ObjectInHands.OnWeaponInit();
		}
		this._objectInstance.transform.localPosition = Vector3.zero;
		this._objectInstance.transform.localRotation = Quaternion.identity;
		this.firearmsAnimator_0 = new FirearmsAnimator();
		this.animationEventsEmitter_0 = new AnimationEventsEmitter();
		if (player != null)
		{
			player.SetArmsAnimatorCommon(this.ianimator_0);
			this.ianimator_0.enabled = (player.ArmsUpdateMode == Player.EUpdateMode.Auto);
			this.ianimator_0.updateMode = ((player.ArmsUpdateQueue == EUpdateQueue.FixedUpdate) ? AnimatorUpdateMode.AnimatePhysics : AnimatorUpdateMode.Normal);
			player.PlayerBones.WeaponRoot.Original = this.Hierarchy.GetTransform(ECharacterWeaponBones.Weapon_root);
			this.animationEventsEmitter_0.SetAnimator(this.ianimator_0, AnimationEventsEmitter.EEmitType.EmitOnDemand, player.ProfileId, false);
			if (BackendConfigAbstractClass.Config.UseSpiritPlayer)
			{
				Player player2 = player as Player;
				if (player2 != null)
				{
					this.method_3(player2);
				}
			}
			this.firearmsAnimator_0.SetAnimatorGetter(new Func<IAnimator>(player.GetArmsAnimatorCommon));
		}
		else
		{
			this.ianimator_0.enabled = true;
			this.firearmsAnimator_0.SetAnimatorGetter(new Func<IAnimator>(this.method_11));
			this.animationEventsEmitter_0.SetAnimator(this.ianimator_0, AnimationEventsEmitter.EEmitType.EmitOnDemand, "undefined", false);
		}
		this.animationEventsEmitter_0.OnEventAction += this.firearmsAnimator_0.AnimatorEventHandler;
		this.bool_3 = true;
		return this._objectInstance.transform;
	}

	// Token: 0x06003497 RID: 13463 RVA: 0x0033FBCC File Offset: 0x0033DDCC
	public void method_3(Player player)
	{
		bool enabled = this.ianimator_0.enabled;
		player.Spirit.InitArmsAnimator(this.ianimator_1, this._animatorSpirit, this.ianimator_0, enabled);
		Dictionary<int, GInterface137> dictionary = this.ianimator_0.GetBehaviours<GInterface137>().ToDictionary(new Func<GInterface137, int>(WeaponPrefab.Class434.class434_0.method_0), new Func<GInterface137, GInterface137>(WeaponPrefab.Class434.class434_0.method_1));
		Dictionary<int, GInterface137> dictionary2 = player.Spirit.ArmsAnimator.GetBehaviours<GInterface137>().ToDictionary(new Func<GInterface137, int>(WeaponPrefab.Class434.class434_0.method_2), new Func<GInterface137, GInterface137>(WeaponPrefab.Class434.class434_0.method_3));
		foreach (KeyValuePair<int, GInterface137> keyValuePair in dictionary)
		{
			if (dictionary2.ContainsKey(keyValuePair.Key))
			{
				dictionary2[keyValuePair.Key].EventsContainer = keyValuePair.Value.EventsContainer;
			}
			else
			{
				Debug.LogErrorFormat("Fast Animator: key {0} not found for weapon {1}", new object[]
				{
					keyValuePair.Key,
					base.gameObject.name
				});
			}
		}
		foreach (KeyValuePair<int, GInterface137> keyValuePair2 in dictionary2)
		{
		}
	}

	// Token: 0x06003498 RID: 13464 RVA: 0x0033FD74 File Offset: 0x0033DF74
	public void RebindAnimator(IPlayer player)
	{
		this.animationEventsEmitter_0.RemoveBindedAnimator();
		this.ianimator_0.RebindBones();
		this.animationEventsEmitter_0.SetAnimator(this.ianimator_0, AnimationEventsEmitter.EEmitType.EmitOnDemand, player.ProfileId, false);
		if (BackendConfigAbstractClass.Config.UseSpiritPlayer)
		{
			Player player2 = player as Player;
			if (player2 != null)
			{
				this.method_3(player2);
			}
		}
	}

	// Token: 0x06003499 RID: 13465 RVA: 0x0033FDD0 File Offset: 0x0033DFD0
	public override void ReturnToPool()
	{
		this.method_9();
		this.method_10();
		this.weapon_0 = null;
		if (this.animationEventsEmitter_0 != null)
		{
			this.animationEventsEmitter_0.Dispose();
			this.animationEventsEmitter_0 = null;
		}
		this.ianimator_0.enabled = false;
		if (BackendConfigAbstractClass.Config.UseSpiritPlayer)
		{
			this.ianimator_1.enabled = false;
		}
		this.method_4();
		if (this.Hierarchy)
		{
			this.Hierarchy.Self.localScale = new Vector3(1f, 1f, 1f);
			this.Hierarchy.ResetPositions();
		}
		if (base.transform.parent != null)
		{
			base.transform.parent = null;
		}
		this.firearmsAnimator_0 = null;
		base.ReturnToPool();
		this.bool_3 = false;
	}

	// Token: 0x0600349A RID: 13466 RVA: 0x0033FEA4 File Offset: 0x0033E0A4
	public void method_4()
	{
		if (this.ianimator_1 != null && !this.ianimator_1.Reset() && this.bool_3)
		{
			Debug.LogErrorFormat("Failed to reset _cachedSpiritAnimator for asset id {0}", new object[]
			{
				this.GetHashCode()
			});
		}
		if (!this.ianimator_0.Reset() && this.bool_3)
		{
			Debug.LogErrorFormat("Failed to reset _animator for asset id {0}", new object[]
			{
				this.GetHashCode()
			});
		}
		this.ResetStatesToDefault();
	}

	// Token: 0x0600349B RID: 13467 RVA: 0x0033FF28 File Offset: 0x0033E128
	public void ResetStatesToDefault()
	{
		if (this.LayersDefaultStates == null)
		{
			Debug.LogError("LayersDefaultStates == null: " + base.Name, this);
			return;
		}
		GClass1446 gclass = this.ianimator_0 as GClass1446;
		if (gclass != null && !gclass.Animator.gameObject.activeInHierarchy)
		{
			if (this.bool_3)
			{
				Debug.LogError("Cant reset animator state: Game object with animator is inactive " + base.Name, this);
				return;
			}
		}
		else if (this.LayersDefaultStates.Length != this.ianimator_0.layerCount)
		{
			if (this.bool_3)
			{
				Debug.LogErrorFormat(this, "LayersDefaultStates.Length {0} != _animator.layerCount {1} : {2}", new object[]
				{
					this.LayersDefaultStates.Length,
					this.ianimator_0.layerCount,
					base.Name
				});
				return;
			}
		}
		else
		{
			for (int i = 0; i < this.ianimator_0.layerCount; i++)
			{
				int num = this.LayersDefaultStates[i];
				if (num != 0)
				{
					this.ianimator_0.Play(num, i, 0f);
				}
			}
			this.ianimator_0.Update(0f);
		}
	}

	// Token: 0x0600349C RID: 13468 RVA: 0x00199BF8 File Offset: 0x00197DF8
	public override void OnCreatePoolRoleModel()
	{
		this.method_5();
		this.Hierarchy = this._objectInstance.GetComponent<TransformLinks>();
		base.OnCreatePoolRoleModel();
	}

	// Token: 0x0600349D RID: 13469 RVA: 0x0034003C File Offset: 0x0033E23C
	public override void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AssetPoolAbstractClass<TAssetPoolObject> assetsPoolParent)
	{
		this.CacheInternalObjects();
		if (!(this.ResourceType.ItemTemplate is WeaponTemplate) && !(this.ResourceType.ItemTemplate is LauncherTemplateClass))
		{
			this.ObjectInHands = new GClass2086();
		}
		else
		{
			this.ObjectInHands = new WeaponManagerClass();
		}
		base.RegisterComponent(this.ObjectInHands);
		this.ObjectInHands.OnCreatePoolObjectInit(this);
		base.OnCreatePoolObject<TAssetPoolObject>(assetsPoolParent);
	}

	// Token: 0x0600349E RID: 13470 RVA: 0x003400AC File Offset: 0x0033E2AC
	public override void InheritRoleModelData<TAssetPoolObject>(TAssetPoolObject roleModel)
	{
		base.InheritRoleModelData<TAssetPoolObject>(roleModel);
		WeaponPrefab weaponPrefab = roleModel as WeaponPrefab;
		if (weaponPrefab.gclass1347_0 != null)
		{
			this.gclass1347_0 = weaponPrefab.gclass1347_0;
		}
		this.CacheInternalObjects();
	}

	// Token: 0x0600349F RID: 13471 RVA: 0x003400E8 File Offset: 0x0033E2E8
	public void method_5()
	{
		if (this._objectInstance == null)
		{
			if (this.WeaponObject == null)
			{
				Debug.LogError("Invalid _weaponObject: " + base.name);
				return;
			}
			this._objectInstance = UnityEngine.Object.Instantiate<GameObject>(this.WeaponObject);
			Animator component = this._objectInstance.GetComponent<Animator>();
			if (component != null)
			{
				component.keepAnimatorStateOnDisable = true;
				component.runtimeAnimatorController = this.AnimatorController;
				component.enabled = false;
			}
			this._objectInstance.transform.SetParent(base.transform);
			this._objectInstance.transform.localPosition = Vector3.zero;
			this._objectInstance.transform.localRotation = Quaternion.identity;
			if (this._localWeaponRoot == null)
			{
				this._localWeaponRoot = this._objectInstance.transform.FindTransform("Weapon_root");
				if (this._localWeaponRoot == null)
				{
					Debug.LogWarningFormat("Cant find Weapon_root on: {0}", new object[]
					{
						base.gameObject.name
					});
				}
			}
		}
	}

	// Token: 0x060034A0 RID: 13472 RVA: 0x00340200 File Offset: 0x0033E400
	public virtual void CacheInternalObjects()
	{
		if (!this.bool_4)
		{
			this.method_5();
			if (this._objectInstance == null)
			{
				Debug.LogError("_objectInstance == null" + base.name);
				return;
			}
			this.animator_0 = this._objectInstance.GetComponent<Animator>();
			this.ianimator_0 = GClass1445.CreateAnimator(this._objectInstance.GetComponent<Animator>());
			if (BackendConfigAbstractClass.Config != null && BackendConfigAbstractClass.Config.UseSpiritPlayer && this.ianimator_1 == null)
			{
				GameObject gameObject = new GameObject("SpiritAnimatorGameObject");
				this.ianimator_1 = GClass1445.CreateAnimator(gameObject.AddComponent<Animator>());
				gameObject.transform.ParentFake(this._objectInstance.transform);
			}
			this.bool_4 = true;
		}
	}

	// Token: 0x060034A1 RID: 13473 RVA: 0x00199C17 File Offset: 0x00197E17
	public void method_6()
	{
		this.list_0.Clear();
		base.GetComponentsInChildren<HotObject>(true, this.list_0);
	}

	// Token: 0x060034A2 RID: 13474 RVA: 0x003402C0 File Offset: 0x0033E4C0
	public void method_7()
	{
		if (this.iplayer_0 == null || !this.iplayer_0.IsYourPlayer)
		{
			return;
		}
		this.gunShadowDisabler_0 = base.GetComponentsInChildren<GunShadowDisabler>(true);
		for (int i = 0; i < this.gunShadowDisabler_0.Length; i++)
		{
			this.gunShadowDisabler_0[i].DisableGunShadow();
		}
		if (!this.gunShadowDisabler_0.Any<GunShadowDisabler>())
		{
			return;
		}
		this.list_1.Clear();
		this.RecalculateObjectInstanceRenderers();
		for (int j = 0; j < this.Renderers.Length; j++)
		{
			Renderer renderer = this.Renderers[j];
			if (!(renderer == null) && renderer.materials != null)
			{
				for (int k = 0; k < renderer.materials.Length; k++)
				{
					Material material = renderer.materials[k];
					this.list_1.Add(material);
					material.EnableKeyword("HIDE_SHADOW");
				}
			}
		}
	}

	// Token: 0x060034A3 RID: 13475 RVA: 0x00340398 File Offset: 0x0033E598
	public void method_8()
	{
		VolumetricLight[] componentsInChildren = base.GetComponentsInChildren<VolumetricLight>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetWeaponFlashlight();
		}
	}

	// Token: 0x060034A4 RID: 13476 RVA: 0x003403C4 File Offset: 0x0033E5C4
	public void method_9()
	{
		float temperatureCelsio = HotObject.ConvertHeat2Celsio(0f);
		for (int i = 0; i < this.list_0.Count; i++)
		{
			this.list_0[i].SetTemperatureToRenderer(temperatureCelsio, true);
		}
		this.list_0.Clear();
		this.float_1 = -1f;
	}

	// Token: 0x060034A5 RID: 13477 RVA: 0x0034041C File Offset: 0x0033E61C
	public void method_10()
	{
		for (int i = 0; i < this.list_1.Count; i++)
		{
			this.list_1[i].DisableKeyword("HIDE_SHADOW");
		}
		this.list_1.Clear();
		for (int j = 0; j < this.gunShadowDisabler_0.Length; j++)
		{
			this.gunShadowDisabler_0[j].EnableGunShadow();
		}
	}

	// Token: 0x060034A6 RID: 13478 RVA: 0x00199C31 File Offset: 0x00197E31
	public void OnEnable()
	{
		GClass862.RegisterInSystem<WeaponPrefab>(this);
	}

	// Token: 0x060034A7 RID: 13479 RVA: 0x00199C39 File Offset: 0x00197E39
	public void OnDisable()
	{
		GClass862.UnregisterInSystem<WeaponPrefab>(this);
	}

	// Token: 0x060034A8 RID: 13480 RVA: 0x00340480 File Offset: 0x0033E680
	public void ManualUpdate()
	{
		float currentOverheat = this.CurrentOverheat;
		if (Math.Abs(currentOverheat - this.float_1) < 0.01f)
		{
			return;
		}
		this.float_1 = currentOverheat;
		float temperatureCelsio = HotObject.ConvertHeat2Celsio(currentOverheat);
		for (int i = 0; i < this.list_0.Count; i++)
		{
			HotObject hotObject = this.list_0[i];
			hotObject.SetTemperatureToRenderer(temperatureCelsio, false);
			hotObject.PrepareForEffects();
		}
	}

	// Token: 0x060034A9 RID: 13481 RVA: 0x00199C41 File Offset: 0x00197E41
	public void UpdateAnimatorHierarchy()
	{
		this.animator_0.gameObject.SetActive(false);
		this.animator_0.gameObject.SetActive(true);
	}

	// Token: 0x060034AB RID: 13483 RVA: 0x00199C65 File Offset: 0x00197E65
	[CompilerGenerated]
	public IAnimator method_11()
	{
		return this.ianimator_0;
	}

	// Token: 0x040028C5 RID: 10437
	public const string BONE_ALT_GRIP = "altpose";

	// Token: 0x040028C6 RID: 10438
	public const string BONE_SMOKEPORT = "smokeport";

	// Token: 0x040028C7 RID: 10439
	public const string BONE_FIREPORT = "fireport";

	// Token: 0x040028C8 RID: 10440
	public const string EXTRACTOR_GO_NAME = "extractor_smoke";

	// Token: 0x040028C9 RID: 10441
	private const string string_0 = "HIDE_SHADOW";

	// Token: 0x040028CA RID: 10442
	[SerializeField]
	public GameObject _weaponObject;

	// Token: 0x040028CB RID: 10443
	[SerializeField]
	public GameObject _weaponObjectSimple;

	// Token: 0x040028CC RID: 10444
	[SerializeField]
	public RuntimeAnimatorController _originalAnimatorController;

	// Token: 0x040028CD RID: 10445
	[SerializeField]
	public RuntimeAnimatorController _animatorSimple;

	// Token: 0x040028CE RID: 10446
	[SerializeField]
	public RuntimeAnimatorController _animatorSpirit;

	// Token: 0x040028CF RID: 10447
	[SerializeField]
	public TextAsset _fastAnimatorControllerBinaryData;

	// Token: 0x040028D0 RID: 10448
	[SerializeField]
	private Avatar _avatar;

	// Token: 0x040028D1 RID: 10449
	[SerializeField]
	public RestSettings RestSettings;

	// Token: 0x040028D2 RID: 10450
	public GameObject DefaultMuzzlePrefab;

	// Token: 0x040028D3 RID: 10451
	public GameObject DefaultSmokeport;

	// Token: 0x040028D4 RID: 10452
	public GameObject DefaultHeatHazeEffect;

	// Token: 0x040028D5 RID: 10453
	public Vector3 RecoilCenter;

	// Token: 0x040028D6 RID: 10454
	public Vector3 RotationCenter;

	// Token: 0x040028D7 RID: 10455
	public Vector3 RotationCenterNoStock;

	// Token: 0x040028D8 RID: 10456
	public Vector2 DupletAccuracyPenaltyX;

	// Token: 0x040028D9 RID: 10457
	public Vector2 DupletAccuracyPenaltyY;

	// Token: 0x040028DA RID: 10458
	public WeaponPrefab.AimPlane FarPlane = new WeaponPrefab.AimPlane
	{
		Name = "farplane",
		Depth = 0.5f
	};

	// Token: 0x040028DB RID: 10459
	public WeaponPrefab.AimPlane DefaultAimPlane = new WeaponPrefab.AimPlane
	{
		Name = "default",
		Depth = 0f
	};

	// Token: 0x040028DC RID: 10460
	public WeaponPrefab.AimPlane[] CustomAimPlanes;

	// Token: 0x040028DD RID: 10461
	[SerializeField]
	public GameObject _objectInstance;

	// Token: 0x040028DE RID: 10462
	[SerializeField]
	private Transform _localWeaponRoot;

	// Token: 0x040028DF RID: 10463
	private IPlayer iplayer_0;

	// Token: 0x040028E0 RID: 10464
	private IAnimator ianimator_0;

	// Token: 0x040028E1 RID: 10465
	private IAnimator ianimator_1;

	// Token: 0x040028E2 RID: 10466
	private FirearmsAnimator firearmsAnimator_0;

	// Token: 0x040028E3 RID: 10467
	private FastAnimatorControllerClass fastAnimatorControllerClass;

	// Token: 0x040028E4 RID: 10468
	private AnimationEventsEmitter animationEventsEmitter_0;

	// Token: 0x040028E5 RID: 10469
	private GClass1346.GClass1347 gclass1347_0;

	// Token: 0x040028E6 RID: 10470
	private Weapon weapon_0;

	// Token: 0x040028E7 RID: 10471
	private Vector3 vector3_0;

	// Token: 0x040028E8 RID: 10472
	private Quaternion quaternion_0;

	// Token: 0x040028E9 RID: 10473
	private Vector3 vector3_1;

	// Token: 0x040028EA RID: 10474
	private bool bool_3;

	// Token: 0x040028EB RID: 10475
	private bool bool_4;

	// Token: 0x040028EC RID: 10476
	private float float_0;

	// Token: 0x040028ED RID: 10477
	private List<HotObject> list_0 = new List<HotObject>();

	// Token: 0x040028EE RID: 10478
	private List<Material> list_1 = new List<Material>();

	// Token: 0x040028EF RID: 10479
	private GunShadowDisabler[] gunShadowDisabler_0 = Array.Empty<GunShadowDisabler>();

	// Token: 0x040028F0 RID: 10480
	private float float_1 = -1f;

	// Token: 0x040028F1 RID: 10481
	private Animator animator_0;

	// Token: 0x040028F2 RID: 10482
	[Header("Extractor params")]
	public string[] RemoveChildrenOf;

	// Token: 0x040028F3 RID: 10483
	public string[] AnimatedBones;

	// Token: 0x040028F4 RID: 10484
	public TransformLinks Hierarchy;

	// Token: 0x040028F5 RID: 10485
	public GClass2086 ObjectInHands;

	// Token: 0x040028F6 RID: 10486
	public int[] LayersDefaultStates;

	// Token: 0x040028F7 RID: 10487
	public WeaponPrefab.MaterialConfig[] MaterialsConfig = Array.Empty<WeaponPrefab.MaterialConfig>();

	// Token: 0x040028F8 RID: 10488
	[Header("Extractor params for LODs")]
	public WeaponPrefab.LODConfig[] LodsConfig = Array.Empty<WeaponPrefab.LODConfig>();

	// Token: 0x040028F9 RID: 10489
	private Renderer[] renderer_0;

	// Token: 0x040028FA RID: 10490
	private List<Mod> list_2 = new List<Mod>();

	// Token: 0x020023D8 RID: 9176
	[Serializable]
	public class AimPlane
	{
		// Token: 0x0400D5AC RID: 54700
		public string Name;

		// Token: 0x0400D5AD RID: 54701
		public float Depth;
	}

	// Token: 0x020023D9 RID: 9177
	[Serializable]
	public class MaterialConfig
	{
		// Token: 0x0400D5AE RID: 54702
		public string renderer;

		// Token: 0x0400D5AF RID: 54703
		public Material material;
	}

	// Token: 0x020023DA RID: 9178
	[Serializable]
	public class LODConfig
	{
		// Token: 0x0400D5B0 RID: 54704
		public float screenRelativeTransitionHeight;

		// Token: 0x0400D5B1 RID: 54705
		public float fadeTransitionWidth;

		// Token: 0x0400D5B2 RID: 54706
		public string[] renderers = Array.Empty<string>();
	}

	// Token: 0x020023DB RID: 9179
	[CompilerGenerated]
	[Serializable]
	public class Class434
	{
		// Token: 0x06011271 RID: 70257 RVA: 0x00232575 File Offset: 0x00230775
		public int method_0(GInterface137 x)
		{
			return x.FullNameHash;
		}

		// Token: 0x06011272 RID: 70258 RVA: 0x0023257D File Offset: 0x0023077D
		public GInterface137 method_1(GInterface137 x)
		{
			return x;
		}

		// Token: 0x06011273 RID: 70259 RVA: 0x00232580 File Offset: 0x00230780
		public int method_2(GInterface137 x)
		{
			return x.FullNameHash;
		}

		// Token: 0x06011274 RID: 70260 RVA: 0x00232588 File Offset: 0x00230788
		public GInterface137 method_3(GInterface137 x)
		{
			return x;
		}

		// Token: 0x0400D5B3 RID: 54707
		public static readonly WeaponPrefab.Class434 class434_0 = new WeaponPrefab.Class434();

		// Token: 0x0400D5B4 RID: 54708
		public static Func<GInterface137, int> func_0;

		// Token: 0x0400D5B5 RID: 54709
		public static Func<GInterface137, GInterface137> func_1;

		// Token: 0x0400D5B6 RID: 54710
		public static Func<GInterface137, int> func_2;

		// Token: 0x0400D5B7 RID: 54711
		public static Func<GInterface137, GInterface137> func_3;
	}
}

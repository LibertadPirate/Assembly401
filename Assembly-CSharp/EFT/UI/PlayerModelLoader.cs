using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DB7 RID: 7607
	public class PlayerModelLoader
	{
		// Token: 0x17002804 RID: 10244
		// (get) Token: 0x0600E900 RID: 59648 RVA: 0x00213975 File Offset: 0x00211B75
		// (set) Token: 0x0600E901 RID: 59649 RVA: 0x0021397D File Offset: 0x00211B7D
		public MenuPlayerPoser ModelPlayerPoser { get; set; }

		// Token: 0x17002805 RID: 10245
		// (get) Token: 0x0600E902 RID: 59650 RVA: 0x00213986 File Offset: 0x00211B86
		// (set) Token: 0x0600E903 RID: 59651 RVA: 0x0021398E File Offset: 0x00211B8E
		public PlayerBody PlayerBody { get; set; }

		// Token: 0x140003BD RID: 957
		// (add) Token: 0x0600E904 RID: 59652 RVA: 0x005B4B04 File Offset: 0x005B2D04
		// (remove) Token: 0x0600E905 RID: 59653 RVA: 0x005B4B3C File Offset: 0x005B2D3C
		public event Action LoadingCompletedEvent;

		// Token: 0x0600E906 RID: 59654 RVA: 0x005B4B74 File Offset: 0x005B2D74
		public Task Load(LastPlayerStateClass playerVisual, [CanBeNull] InventoryController inventoryController, float animatorDeltatime, IViewFilter customizationFilter, ProgressSpinner progressSpinner, CancellationToken ct, Vector3 position, Transform parent, int layer, bool animateWeapon, [CanBeNull] Dictionary<EquipmentSlot, Transform> alternativeBones = null, bool enableBottomShadow = true)
		{
			PlayerModelLoader.Struct1011 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.playerModelLoader_0 = this;
			@struct.playerVisual = playerVisual;
			@struct.inventoryController = inventoryController;
			@struct.animatorDeltatime = animatorDeltatime;
			@struct.customizationFilter = customizationFilter;
			@struct.progressSpinner = progressSpinner;
			@struct.ct = ct;
			@struct.position = position;
			@struct.parent = parent;
			@struct.layer = layer;
			@struct.animateWeapon = animateWeapon;
			@struct.alternativeBones = alternativeBones;
			@struct.enableBottomShadow = enableBottomShadow;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PlayerModelLoader.Struct1011>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E907 RID: 59655 RVA: 0x005B4C20 File Offset: 0x005B2E20
		public static Item smethod_0(LastPlayerStateClass playerVisual, InventoryController inventoryController)
		{
			List<Slot> source = new List<Slot>
			{
				playerVisual.Equipment.GetSlot(EquipmentSlot.FirstPrimaryWeapon),
				playerVisual.Equipment.GetSlot(EquipmentSlot.SecondPrimaryWeapon),
				playerVisual.Equipment.GetSlot(EquipmentSlot.Holster),
				playerVisual.Equipment.GetSlot(EquipmentSlot.Scabbard)
			};
			bool flag;
			if (inventoryController != null)
			{
				Player.PlayerInventoryController playerInventoryController = inventoryController as Player.PlayerInventoryController;
				flag = (playerInventoryController == null || !(playerInventoryController.Player_0.MovementContext.StationaryWeapon != null));
			}
			else
			{
				flag = false;
			}
			if (!flag)
			{
				return source.Select(new Func<Slot, Item>(PlayerModelLoader.Class2790.class2790_0.method_0)).FirstOrDefault(new Func<Item, bool>(PlayerModelLoader.Class2790.class2790_0.method_1));
			}
			return inventoryController.ItemInHands;
		}

		// Token: 0x0600E908 RID: 59656 RVA: 0x005B4CFC File Offset: 0x005B2EFC
		public void method_0(float animatorDeltatime, bool animateWeapon, Item weapon, int layer)
		{
			this.WeaponAnimator = null;
			TransformLinks transformLinks = null;
			if (weapon != null && !(weapon is GClass3365))
			{
				this.WeaponPrefab = Singleton<PoolManagerClass>.Instance.CreateItem(weapon, true).GetComponent<WeaponPrefab>();
				if (this.WeaponPrefab != null)
				{
					Transform transform = this.WeaponPrefab.transform;
					transform.SetParent(this.ModelPlayerPoser.PBones.Ribcage.Original, false);
					transform.localPosition = Vector3.zero;
					transform.localRotation = Quaternion.identity;
					this.WeaponPrefab.gameObject.SetActive(true);
					this.WeaponPrefab.Init(null, true);
					transformLinks = this.WeaponPrefab.Hierarchy;
					Animator component = transformLinks.GetComponent<Animator>();
					this.WeaponAnimator = GClass1446.Create(component);
				}
			}
			int num = (weapon == null || weapon is GClass3365) ? -1 : ((weapon is PistolItemClass) ? 1 : ((weapon is ThrowWeapItemClass) ? 2 : ((weapon.GetItemComponent<KnifeComponent>() != null) ? 3 : 0)));
			Animator component2 = this.ModelPlayerPoser.GetComponent<Animator>();
			component2.SetLayerWeight(11, 1f);
			component2.SetInteger(PlayerAnimator.WEAPON_TYPE, num);
			component2.SetFloat(PlayerAnimator.WEAPON_TYPE_FLOAT_HASH, (float)num);
			component2.SetFloat(PlayerAnimator.UI_WEAPON_TYPE, (float)num);
			component2.Update(animatorDeltatime * 5f);
			bool canReload = false;
			bool canCheckChamber = false;
			if (this.WeaponAnimator != null)
			{
				this.WeaponAnimator.enabled = true;
				this.WeaponAnimator.Play("PATROL", 1, 0f);
				Weapon weapon2 = weapon as Weapon;
				if (weapon2 != null)
				{
					this.Fold(this.WeaponAnimator, weapon2.Folded);
					WeaponAnimationSpeedControllerClass.SetAmmoInMag(this.WeaponAnimator, (float)weapon2.GetMaxMagazineCount());
					WeaponAnimationSpeedControllerClass.SetMagInWeapon(this.WeaponAnimator, weapon2.GetCurrentMagazine() != null);
					MagazineItemClass currentMagazine = weapon2.GetCurrentMagazine();
					canReload = (currentMagazine != null && weapon2.ReloadMode != Weapon.EReloadMode.OnlyBarrel && weapon2.ReloadMode != Weapon.EReloadMode.InternalMagazine && !(weapon2 is RocketLauncherItemClass));
					int chamberAmmoCount = weapon2.ChamberAmmoCount;
					WeaponAnimationSpeedControllerClass.SetAmmoInChamber(this.WeaponAnimator, (float)chamberAmmoCount);
					canCheckChamber = !(weapon2 is RocketLauncherItemClass);
					if (currentMagazine != null)
					{
						WeaponAnimationSpeedControllerClass.SetRelTypeOld(this.WeaponAnimator, (float)currentMagazine.magAnimationIndex);
						WeaponAnimationSpeedControllerClass.SetRelTypeNew(this.WeaponAnimator, (float)currentMagazine.magAnimationIndex);
					}
				}
				this.WeaponAnimator.Update(3f);
			}
			this.ModelPlayerPoser.ChangeWeapon((this.WeaponPrefab != null) ? this.WeaponPrefab.AnimationEventsEmitter : null, this.WeaponAnimator, transformLinks, canReload, canCheckChamber, animateWeapon);
			TransformHelperClass.SetLayersRecursively(this.ModelPlayerPoser.gameObject, layer);
		}

		// Token: 0x0600E909 RID: 59657 RVA: 0x005B4F94 File Offset: 0x005B3194
		public Task method_1(LastPlayerStateClass playerVisual, GClass2197 filteredCustomization, Item weapon, Transform parent, Vector3 position, int layer, [CanBeNull] Dictionary<EquipmentSlot, Transform> alternativeBones, bool enableBottomShadow)
		{
			PlayerModelLoader.Struct1010 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.playerModelLoader_0 = this;
			@struct.playerVisual = playerVisual;
			@struct.filteredCustomization = filteredCustomization;
			@struct.weapon = weapon;
			@struct.parent = parent;
			@struct.position = position;
			@struct.layer = layer;
			@struct.alternativeBones = alternativeBones;
			@struct.enableBottomShadow = enableBottomShadow;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PlayerModelLoader.Struct1010>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E90A RID: 59658 RVA: 0x005B501C File Offset: 0x005B321C
		public static Task<DependencyGraphClass<IEasyBundle>.GClass1661> smethod_1(LastPlayerStateClass playerVisual, ProgressSpinner progressSpinner, GClass2197 filteredCustomization, CustomizationSolverClass solver)
		{
			PlayerModelLoader.Struct1012 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<DependencyGraphClass<IEasyBundle>.GClass1661>.Create();
			@struct.playerVisual = playerVisual;
			@struct.progressSpinner = progressSpinner;
			@struct.filteredCustomization = filteredCustomization;
			@struct.solver = solver;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PlayerModelLoader.Struct1012>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E90B RID: 59659 RVA: 0x005B5078 File Offset: 0x005B3278
		public void Fold(IAnimator animator, bool folded)
		{
			int layerIndex = animator.GetLayerIndex("Stock");
			if (layerIndex >= 0 && layerIndex < animator.layerCount)
			{
				animator.SetLayerWeight(layerIndex, (float)(folded ? 1 : 0));
			}
			WeaponAnimationSpeedControllerClass.SetStockFolded(this.WeaponAnimator, folded);
		}

		// Token: 0x0600E90C RID: 59660 RVA: 0x005B50BC File Offset: 0x005B32BC
		public void Clear()
		{
			if (this.Bundles != null)
			{
				this.Bundles.Release();
				this.Bundles = null;
			}
			if (this.WeaponPrefab != null)
			{
				AssetPoolObject.ReturnToPool(this.WeaponPrefab.gameObject, true);
				this.WeaponPrefab = null;
			}
			if (this.PlayerBody != null)
			{
				this.PlayerBody.Dispose();
				UnityEngine.Object.DestroyImmediate(this.PlayerBody.gameObject);
				this.PlayerBody = null;
				if (this.ModelPlayerPoser != null)
				{
					UnityEngine.Object.DestroyImmediate(this.ModelPlayerPoser);
				}
				this.ModelPlayerPoser = null;
			}
		}

		// Token: 0x0400B096 RID: 45206
		[NonSerialized]
		public const int EMPTY_HANDS = -1;

		// Token: 0x0400B097 RID: 45207
		[NonSerialized]
		public const int TWO_HANDED_FIREARM = 0;

		// Token: 0x0400B098 RID: 45208
		[NonSerialized]
		public const int ONE_HANDED_FIREARM = 1;

		// Token: 0x0400B099 RID: 45209
		[NonSerialized]
		public const int THROWABLE_WEAPON = 2;

		// Token: 0x0400B09A RID: 45210
		[NonSerialized]
		public const int MELEE_WEAPON = 3;

		// Token: 0x0400B09D RID: 45213
		[NonSerialized]
		public DependencyGraphClass<IEasyBundle>.GClass1661 Bundles;

		// Token: 0x0400B09E RID: 45214
		[NonSerialized]
		public WeaponPrefab WeaponPrefab;

		// Token: 0x0400B09F RID: 45215
		[NonSerialized]
		public IAnimator WeaponAnimator;

		// Token: 0x02003402 RID: 13314
		[CompilerGenerated]
		[Serializable]
		public class Class2790
		{
			// Token: 0x06014A4D RID: 84557 RVA: 0x00258249 File Offset: 0x00256449
			public Item method_0(Slot x)
			{
				return x.ContainedItem;
			}

			// Token: 0x06014A4E RID: 84558 RVA: 0x00258251 File Offset: 0x00256451
			public bool method_1(Item x)
			{
				return x != null;
			}

			// Token: 0x06014A4F RID: 84559 RVA: 0x00258257 File Offset: 0x00256457
			public bool method_2(ResourceKey x)
			{
				return x != null;
			}

			// Token: 0x06014A50 RID: 84560 RVA: 0x00258260 File Offset: 0x00256460
			public string method_3(ResourceKey x)
			{
				return x.path;
			}

			// Token: 0x06014A51 RID: 84561 RVA: 0x00258268 File Offset: 0x00256468
			public bool method_4(string x)
			{
				return !string.IsNullOrEmpty(x);
			}

			// Token: 0x06014A52 RID: 84562 RVA: 0x00258273 File Offset: 0x00256473
			public string method_5(Item x)
			{
				return x.Prefab.path;
			}

			// Token: 0x06014A53 RID: 84563 RVA: 0x00258280 File Offset: 0x00256480
			public bool method_6(string x)
			{
				return !string.IsNullOrEmpty(x);
			}

			// Token: 0x040114EB RID: 70891
			public static readonly PlayerModelLoader.Class2790 class2790_0 = new PlayerModelLoader.Class2790();

			// Token: 0x040114EC RID: 70892
			public static Func<Slot, Item> func_0;

			// Token: 0x040114ED RID: 70893
			public static Func<Item, bool> func_1;

			// Token: 0x040114EE RID: 70894
			public static Func<ResourceKey, bool> func_2;

			// Token: 0x040114EF RID: 70895
			public static Func<ResourceKey, string> func_3;

			// Token: 0x040114F0 RID: 70896
			public static Func<string, bool> func_4;

			// Token: 0x040114F1 RID: 70897
			public static Func<Item, string> func_5;

			// Token: 0x040114F2 RID: 70898
			public static Func<string, bool> func_6;
		}

		// Token: 0x02003403 RID: 13315
		[CompilerGenerated]
		public class Class2791
		{
			// Token: 0x06014A55 RID: 84565 RVA: 0x00258293 File Offset: 0x00256493
			public string method_0(KeyValuePair<EBodyModelPart, MongoID> x)
			{
				ResourceKey watchPrefab = this.solver.GetWatchBundle(x.Value).WatchPrefab;
				if (watchPrefab == null)
				{
					return null;
				}
				return watchPrefab.path;
			}

			// Token: 0x06014A56 RID: 84566 RVA: 0x002582B7 File Offset: 0x002564B7
			public void method_1(float p)
			{
				if (this.progressSpinner != null)
				{
					this.progressSpinner.SetProgress(p * 0.9f);
				}
			}

			// Token: 0x040114F3 RID: 70899
			public CustomizationSolverClass solver;

			// Token: 0x040114F4 RID: 70900
			public ProgressSpinner progressSpinner;
		}
	}
}

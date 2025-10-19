using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using Diz.Skinning;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using EFT.Visual;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT
{
	// Token: 0x020012CE RID: 4814
	public class PlayerBody : MonoBehaviour
	{
		// Token: 0x1700170E RID: 5902
		// (get) Token: 0x06009B32 RID: 39730 RVA: 0x001DEF3D File Offset: 0x001DD13D
		// (set) Token: 0x06009B33 RID: 39731 RVA: 0x001DEF45 File Offset: 0x001DD145
		public bool HaveHolster { get; set; }

		// Token: 0x1700170F RID: 5903
		// (get) Token: 0x06009B34 RID: 39732 RVA: 0x001DEF4E File Offset: 0x001DD14E
		public Transform MeshTransform
		{
			get
			{
				return this._meshTransform;
			}
		}

		// Token: 0x17001710 RID: 5904
		// (get) Token: 0x06009B35 RID: 39733 RVA: 0x001DEF56 File Offset: 0x001DD156
		// (set) Token: 0x06009B36 RID: 39734 RVA: 0x001DEF5E File Offset: 0x001DD15E
		public bool HasIntergratedArmor { get; set; }

		// Token: 0x17001711 RID: 5905
		// (get) Token: 0x06009B37 RID: 39735 RVA: 0x001DEF67 File Offset: 0x001DD167
		// (set) Token: 0x06009B38 RID: 39736 RVA: 0x001DEF6F File Offset: 0x001DD16F
		public InventoryEquipment Equipment { get; set; }

		// Token: 0x06009B39 RID: 39737 RVA: 0x004D0A50 File Offset: 0x004CEC50
		public Task Init(GClass2197 customization, InventoryEquipment equipment, [CanBeNull] BindableStateClass<Item> itemInHands, int layer, EPlayerSide playerSide, string playerProfileID = "", Dictionary<EquipmentSlot, Transform> alternativeBones = null, bool isYourPlayer = false)
		{
			this._playerProfileID = playerProfileID;
			this._active = true;
			this._layer = layer;
			this._itemInHands = itemInHands;
			this._equipment = equipment;
			this.BodyCustomization = customization;
			this.BodyCustomizationId.Value = customization[EBodyModelPart.Body];
			this.PlayerSide.Value = playerSide;
			this.Equipment = equipment;
			this._isYourPlayer = isYourPlayer;
			foreach (EquipmentSlot equipmentSlot in PlayerBody.SlotNames)
			{
				Transform transform;
				Transform bone;
				Transform alternativeHolsterBone;
				if (!alternativeBones.IsNullOrEmpty<KeyValuePair<EquipmentSlot, Transform>>() && alternativeBones.TryGetValue(equipmentSlot, out transform))
				{
					bone = transform;
					alternativeHolsterBone = transform;
				}
				else
				{
					bone = this.GetSlotBone(equipmentSlot);
					alternativeHolsterBone = this.GetAlternativeHolsterBone(equipmentSlot);
				}
				PlayerBody.EquipmentSlotClass value = new PlayerBody.EquipmentSlotClass(this, equipment.GetSlot(equipmentSlot), bone, equipmentSlot, equipment.GetSlot(EquipmentSlot.Backpack), alternativeHolsterBone, !alternativeBones.IsNullOrEmpty<KeyValuePair<EquipmentSlot, Transform>>() && alternativeBones.ContainsKey(EquipmentSlot.Scabbard));
				PlayerBody.EquipmentSlotClass equipmentSlotClass = this.SlotViews.AddOrReplace(equipmentSlot, value);
				if (equipmentSlotClass != null)
				{
					equipmentSlotClass.Dispose();
				}
			}
			CustomizationSolverClass instance = Singleton<CustomizationSolverClass>.Instance;
			this.HasIntergratedArmor = instance.HasIntegratedArmor(customization[EBodyModelPart.Body]);
			foreach (KeyValuePair<EBodyModelPart, MongoID> keyValuePair in customization)
			{
				ResourceKey bundle = instance.GetBundle(keyValuePair.Value);
				if (bundle != null)
				{
					this.SetSkin(new KeyValuePair<EBodyModelPart, ResourceKey>(keyValuePair.Key, bundle), (keyValuePair.Key == EBodyModelPart.Hands) ? this.SkeletonHands : this.SkeletonRootJoint);
				}
				else
				{
					Debug.LogErrorFormat("No bundle for {0} | id {1}", new object[]
					{
						keyValuePair.Key,
						keyValuePair.Value
					});
				}
			}
			BodyRendererDataStruct[] array = new BodyRendererDataStruct[1];
			int num = 0;
			BodyRendererDataStruct bodyRendererDataStruct = default(BodyRendererDataStruct);
			bodyRendererDataStruct.DecalType = EDecalTextureType.Blood;
			bodyRendererDataStruct.Renderers = this.BodySkins.Values.SelectMany(new Func<LoddedSkin, IEnumerable<Renderer>>(PlayerBody.Class1789.class1789_0.method_0)).ToArray<Renderer>();
			array[num] = bodyRendererDataStruct;
			this._bodyRenderers = array;
			LoddedSkin loddedSkin;
			if (this.BodySkins.TryGetValue(EBodyModelPart.Hands, out loddedSkin))
			{
				GStruct431 watchBundle = instance.GetWatchBundle(customization[EBodyModelPart.Hands]);
				if (watchBundle.HasValidPath())
				{
					this.method_0(watchBundle, this.SkeletonHands);
				}
				loddedSkin.SetShadowCastingMode(ShadowCastingMode.Off);
			}
			this.HaveHolster = false;
			LoddedSkin loddedSkin2;
			if (this.BodySkins.TryGetValue(EBodyModelPart.Feet, out loddedSkin2))
			{
				LegsView component = loddedSkin2.GetComponent<LegsView>();
				if (component != null)
				{
					component.SetHolster(this);
					Transform transform2;
					Transform bone2 = (alternativeBones.IsNullOrEmpty<KeyValuePair<EquipmentSlot, Transform>>() || !alternativeBones.TryGetValue(EquipmentSlot.Holster, out transform2)) ? (component.IsRightLegHolster ? this.PlayerBones.HolsterPistol : this.PlayerBones.LeftLegHolsterPistol) : transform2;
					PlayerBody.EquipmentSlotClass equipmentSlotClass2 = this.SlotViews.AddOrReplace(EquipmentSlot.Holster, new PlayerBody.EquipmentSlotClass(this, equipment.GetSlot(EquipmentSlot.Holster), bone2, EquipmentSlot.Holster, null, null, false));
					if (equipmentSlotClass2 != null)
					{
						equipmentSlotClass2.Dispose();
					}
					this.HaveHolster = true;
					this.IsRightLegPistolHolster = component.IsRightLegHolster;
				}
			}
			if (!this.HaveHolster && this.SlotViews.ContainsKey(EquipmentSlot.Holster))
			{
				PlayerBody.EquipmentSlotClass byKey = this.SlotViews.GetByKey(EquipmentSlot.Holster);
				if (byKey != null)
				{
					byKey.Dispose();
				}
				this.SlotViews.Remove(EquipmentSlot.Holster);
			}
			this._dispose = new CompositeDisposableClass();
			this._dispose.AddDisposable(this.SlotViews.GetByKey(EquipmentSlot.Headwear).ParentedModel.Bind(new Action<GameObject>(this.method_1)));
			this._dispose.AddDisposable(this.SlotViews.GetByKey(EquipmentSlot.FaceCover).ParentedModel.Bind(new Action<GameObject>(this.method_1)));
			this.method_1(null);
			return Task.WhenAll(this.SlotViews.Where(new Func<PlayerBody.EquipmentSlotClass, bool>(PlayerBody.Class1789.class1789_0.method_1)).Select(new Func<PlayerBody.EquipmentSlotClass, Task>(PlayerBody.Class1789.class1789_0.method_2)));
		}

		// Token: 0x06009B3A RID: 39738 RVA: 0x004D0E78 File Offset: 0x004CF078
		public Task Init(GClass2197 customization, int layer, EPlayerSide playerSide)
		{
			this._active = true;
			this._layer = layer;
			this.BodyCustomizationId.Value = customization[EBodyModelPart.Body];
			this.PlayerSide.Value = playerSide;
			CustomizationSolverClass instance = Singleton<CustomizationSolverClass>.Instance;
			this.HasIntergratedArmor = instance.HasIntegratedArmor(customization[EBodyModelPart.Body]);
			foreach (KeyValuePair<EBodyModelPart, MongoID> keyValuePair in customization)
			{
				ResourceKey bundle = instance.GetBundle(keyValuePair.Value);
				if (bundle != null)
				{
					this.SetSkin(new KeyValuePair<EBodyModelPart, ResourceKey>(keyValuePair.Key, bundle), (keyValuePair.Key == EBodyModelPart.Hands) ? this.SkeletonHands : this.SkeletonRootJoint);
				}
				else
				{
					Debug.LogErrorFormat("No bundle for {0} | id {1}", new object[]
					{
						keyValuePair.Key,
						keyValuePair.Value
					});
				}
			}
			BodyRendererDataStruct[] array = new BodyRendererDataStruct[1];
			int num = 0;
			BodyRendererDataStruct bodyRendererDataStruct = default(BodyRendererDataStruct);
			bodyRendererDataStruct.DecalType = EDecalTextureType.Blood;
			bodyRendererDataStruct.Renderers = this.BodySkins.Values.SelectMany(new Func<LoddedSkin, IEnumerable<Renderer>>(PlayerBody.Class1789.class1789_0.method_3)).ToArray<Renderer>();
			array[num] = bodyRendererDataStruct;
			this._bodyRenderers = array;
			return Task.WhenAll(this.SlotViews.Where(new Func<PlayerBody.EquipmentSlotClass, bool>(PlayerBody.Class1789.class1789_0.method_4)).Select(new Func<PlayerBody.EquipmentSlotClass, Task>(PlayerBody.Class1789.class1789_0.method_5)));
		}

		// Token: 0x06009B3B RID: 39739 RVA: 0x004D1034 File Offset: 0x004CF234
		public void method_0(GStruct431 watchBundleInfo, Skeleton handsSkeleton)
		{
			this._watches = Singleton<IEasyAssets>.Instance.InstantiateAsset(watchBundleInfo.WatchPrefab, null);
			this._watches.Plug(handsSkeleton, watchBundleInfo.WatchPosition, watchBundleInfo.WatchRotation);
			this._watches.GetComponent<Watch>().Init(new TimeSpan(0L));
		}

		// Token: 0x06009B3C RID: 39740 RVA: 0x004D1090 File Offset: 0x004CF290
		public void UpdatePlayerRenders(EPointOfView pointOfView, EPlayerSide side)
		{
			foreach (KeyValuePair<EBodyModelPart, LoddedSkin> keyValuePair in this.BodySkins)
			{
				EBodyModelPart ebodyModelPart;
				LoddedSkin loddedSkin;
				keyValuePair.Deconstruct(out ebodyModelPart, out loddedSkin);
				EBodyModelPart ebodyModelPart2 = ebodyModelPart;
				LoddedSkin loddedSkin2 = loddedSkin;
				if (ebodyModelPart2 != EBodyModelPart.Feet)
				{
					if (ebodyModelPart2 == EBodyModelPart.Hands)
					{
						loddedSkin2.EnableRenderers(pointOfView.IsFirstPerson());
					}
					else
					{
						loddedSkin2.SetShadowCastingMode((pointOfView == EPointOfView.ThirdPerson) ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);
					}
				}
			}
			if (this._watches != null)
			{
				this._watches.gameObject.SetActive(pointOfView.IsFirstPerson());
			}
			this.PointOfView.Value = pointOfView;
			this.PlayerSide.Value = side;
		}

		// Token: 0x06009B3D RID: 39741 RVA: 0x001DEF78 File Offset: 0x001DD178
		public void OnSlotViewChanged()
		{
			if (string.IsNullOrEmpty(this._playerProfileID))
			{
				return;
			}
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3558>().Invoke(this._playerProfileID);
		}

		// Token: 0x06009B3E RID: 39742 RVA: 0x001DEF9D File Offset: 0x001DD19D
		public bool IsVisible()
		{
			return this.BodySkins[EBodyModelPart.Body].IsVisible() || this.BodySkins[EBodyModelPart.Feet].IsVisible();
		}

		// Token: 0x06009B3F RID: 39743 RVA: 0x004D1150 File Offset: 0x004CF350
		public void SetSkin(KeyValuePair<EBodyModelPart, ResourceKey> part, Skeleton skeleton)
		{
			LoddedSkin loddedSkin = Singleton<IEasyAssets>.Instance.InstantiateAsset(part.Value, null);
			loddedSkin.Init(skeleton, this);
			loddedSkin.Skin();
			loddedSkin.SetLayer(this._layer);
			loddedSkin.transform.SetParent(this._meshTransform, false);
			ClippingRuleChanger clippingRuleChanger;
			if (loddedSkin.TryGetComponent<ClippingRuleChanger>(out clippingRuleChanger))
			{
				this.CustomizationClipping |= clippingRuleChanger.GetClippingCustoms;
			}
			if (this.BodySkins.ContainsKey(part.Key))
			{
				this.BodySkins[part.Key].Unskin();
				UnityEngine.Object.DestroyImmediate(this.BodySkins[part.Key].gameObject);
			}
			HoodedDress hoodedDress;
			if (loddedSkin.TryGetComponent<HoodedDress>(out hoodedDress))
			{
				this._hoodedDress = hoodedDress;
			}
			this.BodySkins[part.Key] = loddedSkin;
		}

		// Token: 0x06009B40 RID: 39744 RVA: 0x001DEFC5 File Offset: 0x001DD1C5
		public void ValidateHoodedDress(EquipmentSlot changedSlot)
		{
			if (changedSlot == EquipmentSlot.Headwear || changedSlot == EquipmentSlot.FaceCover)
			{
				this.method_1(null);
			}
		}

		// Token: 0x06009B41 RID: 39745 RVA: 0x004D1224 File Offset: 0x004CF424
		public void method_1([CanBeNull] GameObject parentModel)
		{
			if (this._hoodedDress == null)
			{
				return;
			}
			Slot slot = this._equipment.GetSlot(EquipmentSlot.Headwear);
			if (slot.ContainedItem != null)
			{
				this._hoodedDress.SetHooded(false);
				return;
			}
			Item containedItem = this._equipment.GetSlot(EquipmentSlot.FaceCover).ContainedItem;
			SlotBlockerComponent slotBlockerComponent;
			bool flag = containedItem != null && (containedItem.ConflictingItems.Any<string>() || (containedItem.TryGetItemComponent<SlotBlockerComponent>(out slotBlockerComponent) && slotBlockerComponent.ConflictingSlotNames.Contains(slot.Name)));
			this._hoodedDress.SetHooded(!flag);
		}

		// Token: 0x06009B42 RID: 39746 RVA: 0x004D12BC File Offset: 0x004CF4BC
		public void GetBodyRenderersNonAlloc(List<BodyRendererDataStruct> preAllocatedRenederersList)
		{
			foreach (PlayerBody.EquipmentSlotClass equipmentSlotClass in this.SlotViews.GetValuesEnumerator())
			{
				if (equipmentSlotClass.Dresses != null)
				{
					foreach (Dress dress in equipmentSlotClass.Dresses)
					{
						preAllocatedRenederersList.Add(dress.GetBodyRenderer());
					}
				}
			}
			foreach (BodyRendererDataStruct item in this._bodyRenderers)
			{
				preAllocatedRenederersList.Add(item);
			}
		}

		// Token: 0x06009B43 RID: 39747 RVA: 0x004D1374 File Offset: 0x004CF574
		public void GetRenderersNonAlloc(List<Renderer> preAllocatedRenederersList)
		{
			foreach (PlayerBody.EquipmentSlotClass equipmentSlotClass in this.SlotViews.GetValuesEnumerator())
			{
				for (int i = 0; i < equipmentSlotClass.Renderers.Length; i++)
				{
					preAllocatedRenederersList.Add(equipmentSlotClass.Renderers[i]);
				}
				if (equipmentSlotClass.Dresses != null)
				{
					Dress[] dresses = equipmentSlotClass.Dresses;
					for (int j = 0; j < dresses.Length; j++)
					{
						BodyRendererDataStruct bodyRenderer = dresses[j].GetBodyRenderer();
						for (int k = 0; k < bodyRenderer.Renderers.Length; k++)
						{
							preAllocatedRenederersList.Add(bodyRenderer.Renderers[k]);
						}
					}
				}
			}
			if (this._bodyRenderers != null)
			{
				foreach (BodyRendererDataStruct bodyRendererDataStruct in this._bodyRenderers)
				{
					for (int l = 0; l < bodyRendererDataStruct.Renderers.Length; l++)
					{
						preAllocatedRenederersList.Add(bodyRendererDataStruct.Renderers[l]);
					}
				}
			}
		}

		// Token: 0x06009B44 RID: 39748 RVA: 0x004D14A0 File Offset: 0x004CF6A0
		public Transform GetSlotBone(EquipmentSlot slotType)
		{
			if (slotType == EquipmentSlot.FirstPrimaryWeapon)
			{
				return this.PlayerBones.HolsterPrimary;
			}
			if (slotType == EquipmentSlot.SecondPrimaryWeapon)
			{
				return this.PlayerBones.HolsterSecondary;
			}
			if (slotType == EquipmentSlot.ArmBand)
			{
				return this.PlayerBones.RightShoulder.Original;
			}
			if (slotType == EquipmentSlot.Scabbard)
			{
				return this.PlayerBones.ScabbardTagillaMelee;
			}
			if (slotType != EquipmentSlot.Holster)
			{
				return this.PlayerBones.Head.Original;
			}
			return this.PlayerBones.HolsterPistol;
		}

		// Token: 0x06009B45 RID: 39749 RVA: 0x004D1514 File Offset: 0x004CF714
		public Transform GetAlternativeHolsterBone(EquipmentSlot slotType)
		{
			if (slotType == EquipmentSlot.FirstPrimaryWeapon)
			{
				return this.PlayerBones.HolsterPrimaryAlternative;
			}
			if (slotType == EquipmentSlot.SecondPrimaryWeapon)
			{
				return this.PlayerBones.HolsterSecondaryAlternative;
			}
			if (slotType == EquipmentSlot.Scabbard)
			{
				return this.PlayerBones.ScabbardTagillaMelee;
			}
			if (slotType != EquipmentSlot.Holster)
			{
				return null;
			}
			return this.PlayerBones.LeftLegHolsterPistol;
		}

		// Token: 0x06009B46 RID: 39750 RVA: 0x004D1564 File Offset: 0x004CF764
		public void SetTemperatureForBody(float tempCelsio)
		{
			LoddedSkin loddedSkin;
			if (this.BodySkins.TryGetValue(EBodyModelPart.Head, out loddedSkin))
			{
				loddedSkin.SetTemperature(tempCelsio);
			}
			LoddedSkin loddedSkin2;
			if (this.BodySkins.TryGetValue(EBodyModelPart.Feet, out loddedSkin2))
			{
				loddedSkin2.SetTemperature(tempCelsio);
			}
			LoddedSkin loddedSkin3;
			if (this.BodySkins.TryGetValue(EBodyModelPart.Body, out loddedSkin3))
			{
				loddedSkin3.SetTemperature(tempCelsio);
			}
			LoddedSkin loddedSkin4;
			if (this.BodySkins.TryGetValue(EBodyModelPart.Hands, out loddedSkin4))
			{
				loddedSkin4.SetTemperature(tempCelsio);
			}
		}

		// Token: 0x06009B47 RID: 39751 RVA: 0x004D15D0 File Offset: 0x004CF7D0
		public void Dispose()
		{
			if (this._watches != null)
			{
				UnityEngine.Object.Destroy(this._watches.gameObject);
			}
			foreach (PlayerBody.EquipmentSlotClass equipmentSlotClass in this.SlotViews.GetValuesEnumerator())
			{
				equipmentSlotClass.Dispose();
			}
			this.SlotViews.Clear();
			CompositeDisposableClass dispose = this._dispose;
			if (dispose != null)
			{
				dispose.Dispose();
			}
			this._bodyRenderers = null;
			foreach (KeyValuePair<EBodyModelPart, LoddedSkin> keyValuePair in this.BodySkins)
			{
				keyValuePair.Value.Unskin();
				UnityEngine.Object.DestroyImmediate(keyValuePair.Value.gameObject);
			}
			this.BodySkins.Clear();
			this._hoodedDress = null;
			this._active = false;
			this.PointOfView = new BindableStateClass<EPointOfView>(EPointOfView.ThirdPerson, null);
		}

		// Token: 0x06009B48 RID: 39752 RVA: 0x001DEFD8 File Offset: 0x001DD1D8
		public void OnApplicationQuit()
		{
			this.Dispose();
		}

		// Token: 0x06009B49 RID: 39753 RVA: 0x001DEFE0 File Offset: 0x001DD1E0
		public void OnDestroy()
		{
			if (this._active)
			{
				Debug.LogError("PlayerBody destroyed without being disposed. Please call Dispose before destroying.");
			}
		}

		// Token: 0x06009B4A RID: 39754 RVA: 0x004D16EC File Offset: 0x004CF8EC
		public PlayerBody.EquipmentSlotClass GetSlotViewByItem(Item item)
		{
			foreach (PlayerBody.EquipmentSlotClass equipmentSlotClass in this.SlotViews.GetValuesEnumerator())
			{
				if (equipmentSlotClass.ContainedItem.Value == item)
				{
					return equipmentSlotClass;
				}
			}
			return null;
		}

		// Token: 0x06009B4B RID: 39755 RVA: 0x004D1758 File Offset: 0x004CF958
		public string GetSlotViewsDebugString()
		{
			string text = "";
			foreach (EquipmentSlot equipmentSlot in PlayerBody.SlotNames)
			{
				if (this.SlotViews.ContainsKey(equipmentSlot))
				{
					text += string.Format("{0}: {1}\n", equipmentSlot, this.SlotViews.GetByKey(equipmentSlot).ContainedItem.Value);
				}
			}
			return text;
		}

		// Token: 0x04007DCC RID: 32204
		[SerializeField]
		private Transform _meshTransform;

		// Token: 0x04007DCD RID: 32205
		public PlayerBones PlayerBones;

		// Token: 0x04007DCE RID: 32206
		public Skeleton SkeletonRootJoint;

		// Token: 0x04007DCF RID: 32207
		public Skeleton SkeletonHands;

		// Token: 0x04007DD0 RID: 32208
		public GClass2197 BodyCustomization;

		// Token: 0x04007DD2 RID: 32210
		private int _layer;

		// Token: 0x04007DD3 RID: 32211
		private EPlayerSide _side;

		// Token: 0x04007DD4 RID: 32212
		private bool _active;

		// Token: 0x04007DD5 RID: 32213
		public readonly Dictionary<EBodyModelPart, LoddedSkin> BodySkins = GClass866<EBodyModelPart>.GetDictWith<LoddedSkin>();

		// Token: 0x04007DD6 RID: 32214
		private PluggableBone _watches;

		// Token: 0x04007DD7 RID: 32215
		private BodyRendererDataStruct[] _bodyRenderers;

		// Token: 0x04007DD8 RID: 32216
		private HoodedDress _hoodedDress;

		// Token: 0x04007DD9 RID: 32217
		public bool IsRightLegPistolHolster;

		// Token: 0x04007DDA RID: 32218
		private InventoryEquipment _equipment;

		// Token: 0x04007DDB RID: 32219
		public static readonly EquipmentSlot[] SlotNames = new EquipmentSlot[]
		{
			EquipmentSlot.ArmorVest,
			EquipmentSlot.TacticalVest,
			EquipmentSlot.Backpack,
			EquipmentSlot.Earpiece,
			EquipmentSlot.Eyewear,
			EquipmentSlot.Headwear,
			EquipmentSlot.FaceCover,
			EquipmentSlot.FirstPrimaryWeapon,
			EquipmentSlot.SecondPrimaryWeapon,
			EquipmentSlot.ArmBand,
			EquipmentSlot.Scabbard
		};

		// Token: 0x04007DDC RID: 32220
		public readonly GClass818<EquipmentSlot, PlayerBody.EquipmentSlotClass> SlotViews = new GClass818<EquipmentSlot, PlayerBody.EquipmentSlotClass>(PlayerBody.SlotNames.Length);

		// Token: 0x04007DDE RID: 32222
		public EClippingCustoms CustomizationClipping;

		// Token: 0x04007DE0 RID: 32224
		private BindableStateClass<Item> _itemInHands;

		// Token: 0x04007DE1 RID: 32225
		public BindableStateClass<string> BodyCustomizationId = new BindableStateClass<string>();

		// Token: 0x04007DE2 RID: 32226
		public BindableStateClass<EPlayerSide> PlayerSide = new BindableStateClass<EPlayerSide>();

		// Token: 0x04007DE3 RID: 32227
		public BindableStateClass<EPointOfView> PointOfView = new BindableStateClass<EPointOfView>(EPointOfView.ThirdPerson, null);

		// Token: 0x04007DE4 RID: 32228
		private string _playerProfileID;

		// Token: 0x04007DE5 RID: 32229
		private CompositeDisposableClass _dispose;

		// Token: 0x04007DE6 RID: 32230
		private bool _isYourPlayer;

		// Token: 0x02002C8B RID: 11403
		public interface GInterface233
		{
			// Token: 0x06013126 RID: 78118
			void Init(GameObject prefab);
		}

		// Token: 0x02002C8C RID: 11404
		public class EquipmentSlotClass
		{
			// Token: 0x1700307A RID: 12410
			// (get) Token: 0x06013127 RID: 78119 RVA: 0x00247321 File Offset: 0x00245521
			public GameObject Model
			{
				get
				{
					return this.GameObject_0;
				}
			}

			// Token: 0x1700307B RID: 12411
			// (get) Token: 0x06013128 RID: 78120 RVA: 0x00247329 File Offset: 0x00245529
			// (set) Token: 0x06013129 RID: 78121 RVA: 0x00247331 File Offset: 0x00245531
			public EquipmentSlot EquipmentSlot { get; set; }

			// Token: 0x1700307C RID: 12412
			// (get) Token: 0x0601312A RID: 78122 RVA: 0x0024733A File Offset: 0x0024553A
			public BindableStateClass<Item> ContainedItem
			{
				get
				{
					return this.Slot_0.ReactiveContainedItem;
				}
			}

			// Token: 0x1700307D RID: 12413
			// (get) Token: 0x0601312B RID: 78123 RVA: 0x00247347 File Offset: 0x00245547
			public Renderer[] Renderers
			{
				get
				{
					return this.Renderer_0;
				}
			}

			// Token: 0x0601312C RID: 78124 RVA: 0x006B12F8 File Offset: 0x006AF4F8
			public EquipmentSlotClass(PlayerBody playerBody, Slot slot, [CanBeNull] Transform bone, EquipmentSlot equipmentSlot, [CanBeNull] Slot backpackSlot = null, [CanBeNull] Transform alternativeHolsterBone = null, bool loadItemForce = false)
			{
				PlayerBody.EquipmentSlotClass.Class1787 @class = new PlayerBody.EquipmentSlotClass.Class1787();
				@class.equipmentSlot = equipmentSlot;
				@class.loadItemForce = loadItemForce;
				base..ctor();
				@class.EquipmentSlotClass = this;
				this.PlayerBody_0 = playerBody;
				this.Slot_0 = slot;
				this.Transform_0 = bone;
				this.Slot_1 = backpackSlot;
				this.Transform_1 = alternativeHolsterBone;
				this.EquipmentSlot = @class.equipmentSlot;
				IBindable<Item> bindable2;
				if (playerBody._itemInHands == null)
				{
					IBindable<Item> bindable = this.ContainedItem;
					bindable2 = bindable;
				}
				else
				{
					IBindable<Item> bindable = GClass1641.Combine<Item, Item, Item>(this.ContainedItem, playerBody._itemInHands, new Func<Item, Item, Item>(PlayerBody.EquipmentSlotClass.Class1786.class1786_0.method_0));
					bindable2 = bindable;
				}
				IBindable<Item> bindable3 = bindable2;
				this.Action_0 = bindable3.Bind(new Action<Item>(@class.method_0));
				if (this.Slot_1 != null && this.Slot_1 != this.Slot_0)
				{
					this.Action_2 = this.Slot_1.ReactiveContainedItem.Bind(new Action<Item>(@class.method_2));
				}
			}

			// Token: 0x0601312D RID: 78125 RVA: 0x0024734F File Offset: 0x0024554F
			public void SetPositionTuner(PlayerBody.GInterface233 tuner)
			{
				this.Ginterface233_0 = tuner;
				if (this.GameObject_0 != null)
				{
					this.Ginterface233_0.Init(this.GameObject_0);
				}
			}

			// Token: 0x0601312E RID: 78126 RVA: 0x006B1414 File Offset: 0x006AF614
			public void Dispose()
			{
				this.method_3();
				this.method_2();
				this.DestroyCurrentModel();
				Action action_ = this.Action_0;
				if (action_ != null)
				{
					action_();
				}
				this.Action_0 = null;
				Action action_2 = this.Action_2;
				if (action_2 != null)
				{
					action_2();
				}
				this.Action_2 = null;
			}

			// Token: 0x0601312F RID: 78127 RVA: 0x00247377 File Offset: 0x00245577
			public void method_0()
			{
				this.LoadingJob = this.method_1(this.Item_0);
			}

			// Token: 0x06013130 RID: 78128 RVA: 0x006B1464 File Offset: 0x006AF664
			public Task method_1(Item item)
			{
				PlayerBody.EquipmentSlotClass.Struct573 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.EquipmentSlotClass = this;
				@struct.item = item;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<PlayerBody.EquipmentSlotClass.Struct573>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06013131 RID: 78129 RVA: 0x0024738B File Offset: 0x0024558B
			public void method_2()
			{
				this.Item_0 = null;
				if (this.Action_1 != null)
				{
					this.Action_1();
					this.Action_1 = null;
				}
			}

			// Token: 0x06013132 RID: 78130 RVA: 0x002473AE File Offset: 0x002455AE
			public void method_3()
			{
				if (this.CancellationTokenSource_0 != null)
				{
					this.CancellationTokenSource_0.Cancel();
					this.CancellationTokenSource_0 = null;
				}
			}

			// Token: 0x06013133 RID: 78131 RVA: 0x006B14B0 File Offset: 0x006AF6B0
			public void DestroyCurrentModel()
			{
				if (this.Dresses != null)
				{
					Dress[] dresses = this.Dresses;
					for (int i = 0; i < dresses.Length; i++)
					{
						dresses[i].Unskin();
					}
					this.Dresses = null;
				}
				if (this.GameObject_0 != null)
				{
					if (this.PlayerBody_0._isYourPlayer)
					{
						Renderer[] renderer_ = this.Renderer_0;
						for (int i = 0; i < renderer_.Length; i++)
						{
							renderer_[i].enabled = true;
						}
					}
					AssetPoolObject.ReturnToPool(this.GameObject_0, true);
					this.GameObject_0 = null;
				}
				this.ParentedModel.Value = this.GameObject_0;
				this.Renderer_0 = Array.Empty<Renderer>();
				this.MainDress.Value = null;
			}

			// Token: 0x06013134 RID: 78132 RVA: 0x002473CA File Offset: 0x002455CA
			public void ChangePositionAfterBackpackChanged()
			{
				if (this.Slot_1 != null && !(this.GameObject_0 == null))
				{
					this.method_4(this.PlayerBody_0, this.GameObject_0);
					return;
				}
			}

			// Token: 0x06013135 RID: 78133 RVA: 0x006B1560 File Offset: 0x006AF760
			public void method_4(PlayerBody playerBody, GameObject model)
			{
				Animator componentInChildren = model.GetComponentInChildren<Animator>();
				if (componentInChildren != null)
				{
					componentInChildren.enabled = false;
				}
				this.GameObject_0 = model;
				this.Renderer_0 = this.GameObject_0.GetComponentsInChildren<Renderer>(true);
				TransformHelperClass.SetLayersRecursively(this.GameObject_0, playerBody._layer, new string[]
				{
					"Shells"
				});
				WeaponPrefab component = this.GameObject_0.GetComponent<WeaponPrefab>();
				TransformLinks transformLinks = (component != null) ? component._objectInstance.GetComponent<TransformLinks>() : null;
				Transform transform = (transformLinks != null) ? transformLinks.GetTransform(ECharacterWeaponBones.Weapon_root) : null;
				if (this.Ginterface233_0 != null)
				{
					this.Ginterface233_0.Init(this.GameObject_0);
				}
				else if (transform != null)
				{
					Slot slot_ = this.Slot_1;
					object obj;
					if (slot_ == null)
					{
						obj = null;
					}
					else
					{
						Item containedItem = slot_.ContainedItem;
						obj = ((containedItem != null) ? containedItem.Template : null);
					}
					BackpackTemplateClass backpackTemplateClass = obj as BackpackTemplateClass;
					Transform transform2;
					if (backpackTemplateClass != null && this.Transform_1 != null && this.EquipmentSlot != EquipmentSlot.Holster)
					{
						transform2 = (backpackTemplateClass.LeanWeaponAgainstBody ? this.Transform_1 : this.Transform_0);
					}
					else
					{
						transform2 = ((this.Transform_1 != null) ? ((this.EquipmentSlot != EquipmentSlot.Holster || !playerBody.HaveHolster || !playerBody.IsRightLegPistolHolster) ? this.Transform_1 : this.Transform_0) : this.Transform_0);
					}
					bool flag = false;
					this.GameObject_0.transform.SetParent(transform2, false);
					this.GameObject_0.transform.localRotation = Quaternion.identity;
					this.GameObject_0.transform.localPosition = Vector3.zero;
					if (transform2 != null)
					{
						Quaternion rhs = Quaternion.Inverse(transform.rotation) * transform2.rotation;
						this.GameObject_0.transform.localRotation *= rhs;
						Vector3 b = transform2.position - transform.position;
						this.GameObject_0.transform.position += b;
						Weapon weapon = this.Item_0 as Weapon;
						if (weapon != null)
						{
							flag = weapon.UseAltMountBone;
						}
						if (flag)
						{
							Transform transform3 = transformLinks.GetTransform(ECharacterWeaponBones.Weapon_root_alt);
							this.GameObject_0.transform.localPosition += transform3.localPosition;
							this.GameObject_0.transform.localRotation *= transform3.localRotation;
						}
					}
					else
					{
						Debug.LogError(string.Format("PlayerBody.CreateAndParent slotView.Bone == null for {0} in {1}", this.GameObject_0, this.Slot_0));
					}
					if (this.PlayerBody_0._isYourPlayer)
					{
						Renderer[] renderer_ = this.Renderer_0;
						for (int i = 0; i < renderer_.Length; i++)
						{
							renderer_[i].enabled = false;
						}
					}
					this.GameObject_0.SetActive(true);
				}
				else
				{
					DressItem component2 = this.GameObject_0.GetComponent<DressItem>();
					if (component2 != null)
					{
						this.GameObject_0.transform.SetParent(playerBody._meshTransform, false);
						this.GameObject_0.SetActive(true);
						Dress[] componentsInChildren = component2.DressPrefab.GetComponentsInChildren<Dress>(true);
						component2.EnableLoot(false);
						foreach (Dress dress in componentsInChildren)
						{
							dress.Init(playerBody);
							dress.Skin(playerBody.PlayerBones.RootJoint, playerBody._meshTransform);
						}
						this.Dresses = componentsInChildren;
						this.MainDress.Value = componentsInChildren.FirstOrDefault<Dress>();
					}
					else
					{
						Dress[] componentsInChildren2 = this.GameObject_0.GetComponentsInChildren<Dress>(true);
						this.Dresses = componentsInChildren2;
						this.MainDress.Value = componentsInChildren2.FirstOrDefault<Dress>();
						Dress[] array = componentsInChildren2;
						for (int i = 0; i < array.Length; i++)
						{
							array[i].Init(playerBody);
						}
						this.GameObject_0.transform.SetParent(this.Transform_0, false);
						this.GameObject_0.transform.localRotation = new Quaternion(0.5f, -0.5f, -0.5f, -0.5f);
						this.GameObject_0.transform.localPosition = Vector3.zero;
						this.GameObject_0.SetActive(true);
					}
				}
				this.ParentedModel.Value = this.GameObject_0;
				playerBody.OnSlotViewChanged();
			}

			// Token: 0x0400FABA RID: 64186
			[NonSerialized]
			public Slot Slot_0;

			// Token: 0x0400FABB RID: 64187
			[NonSerialized]
			public PlayerBody PlayerBody_0;

			// Token: 0x0400FABC RID: 64188
			[CanBeNull]
			[NonSerialized]
			public Transform Transform_0;

			// Token: 0x0400FABD RID: 64189
			[CanBeNull]
			[NonSerialized]
			public Slot Slot_1;

			// Token: 0x0400FABE RID: 64190
			[CanBeNull]
			[NonSerialized]
			public Transform Transform_1;

			// Token: 0x0400FABF RID: 64191
			public Task LoadingJob;

			// Token: 0x0400FAC0 RID: 64192
			public Dress[] Dresses;

			// Token: 0x0400FAC1 RID: 64193
			public readonly BindableStateClass<Dress> MainDress = new BindableStateClass<Dress>();

			// Token: 0x0400FAC2 RID: 64194
			public readonly BindableStateClass<GameObject> ParentedModel = new BindableStateClass<GameObject>(null, null);

			// Token: 0x0400FAC3 RID: 64195
			[NonSerialized]
			public Item Item_0;

			// Token: 0x0400FAC4 RID: 64196
			[NonSerialized]
			public GameObject GameObject_0;

			// Token: 0x0400FAC5 RID: 64197
			[NonSerialized]
			public CancellationTokenSource CancellationTokenSource_0;

			// Token: 0x0400FAC6 RID: 64198
			[NonSerialized]
			public Action Action_0;

			// Token: 0x0400FAC7 RID: 64199
			[NonSerialized]
			public Action Action_1;

			// Token: 0x0400FAC8 RID: 64200
			[NonSerialized]
			public Action Action_2;

			// Token: 0x0400FAC9 RID: 64201
			[NonSerialized]
			public Renderer[] Renderer_0 = Array.Empty<Renderer>();

			// Token: 0x0400FACA RID: 64202
			[NonSerialized]
			public PlayerBody.GInterface233 Ginterface233_0;

			// Token: 0x0400FACB RID: 64203
			[CompilerGenerated]
			[NonSerialized]
			public EquipmentSlot EquipmentSlot_0;

			// Token: 0x02003A76 RID: 14966
			[CompilerGenerated]
			[Serializable]
			public class Class1786
			{
				// Token: 0x060160C9 RID: 90313 RVA: 0x002690D4 File Offset: 0x002672D4
				public Item method_0(Item item, Item itemInHands)
				{
					if (item != null && itemInHands != null && item.Id == itemInHands.Id)
					{
						return null;
					}
					return item;
				}

				// Token: 0x060160CA RID: 90314 RVA: 0x002690F2 File Offset: 0x002672F2
				public void method_1()
				{
				}

				// Token: 0x04012B28 RID: 76584
				public static readonly PlayerBody.EquipmentSlotClass.Class1786 class1786_0 = new PlayerBody.EquipmentSlotClass.Class1786();

				// Token: 0x04012B29 RID: 76585
				public static Func<Item, Item, Item> func_0;

				// Token: 0x04012B2A RID: 76586
				public static Action action_0;
			}

			// Token: 0x02003A77 RID: 14967
			[CompilerGenerated]
			public class Class1787
			{
				// Token: 0x060160CC RID: 90316 RVA: 0x0073736C File Offset: 0x0073556C
				public void method_0(Item item)
				{
					this.EquipmentSlotClass.method_3();
					this.EquipmentSlotClass.method_2();
					if (this.equipmentSlot == EquipmentSlot.Scabbard)
					{
						KnifeItemClass knifeItemClass = item as KnifeItemClass;
						if (knifeItemClass != null && !knifeItemClass.KnifeComponent.Template.DisplayOnModel && !this.loadItemForce)
						{
							item = null;
						}
					}
					if (item != null)
					{
						this.EquipmentSlotClass.Item_0 = item;
						PlayerBody.EquipmentSlotClass equipmentSlotClass = this.EquipmentSlotClass;
						OnEventClass<Item> childrenChanged = item.ChildrenChanged;
						Action<Item> handler;
						if ((handler = this.action_0) == null)
						{
							handler = (this.action_0 = new Action<Item>(this.method_1));
						}
						equipmentSlotClass.Action_1 = childrenChanged.Subscribe(handler);
						this.EquipmentSlotClass.method_0();
						return;
					}
					this.EquipmentSlotClass.DestroyCurrentModel();
				}

				// Token: 0x060160CD RID: 90317 RVA: 0x002690FC File Offset: 0x002672FC
				public void method_1(Item child)
				{
					this.EquipmentSlotClass.method_3();
					this.EquipmentSlotClass.method_0();
				}

				// Token: 0x060160CE RID: 90318 RVA: 0x00269114 File Offset: 0x00267314
				public void method_2(Item item)
				{
					if (this.EquipmentSlotClass.GameObject_0 != null)
					{
						this.EquipmentSlotClass.method_4(this.EquipmentSlotClass.PlayerBody_0, this.EquipmentSlotClass.GameObject_0);
					}
				}

				// Token: 0x04012B2B RID: 76587
				public PlayerBody.EquipmentSlotClass EquipmentSlotClass;

				// Token: 0x04012B2C RID: 76588
				public EquipmentSlot equipmentSlot;

				// Token: 0x04012B2D RID: 76589
				public bool loadItemForce;

				// Token: 0x04012B2E RID: 76590
				public Action<Item> action_0;
			}

			// Token: 0x02003A78 RID: 14968
			[CompilerGenerated]
			public class Class1788
			{
				// Token: 0x060160D0 RID: 90320 RVA: 0x00269152 File Offset: 0x00267352
				public void method_0()
				{
					if (this.result != null)
					{
						AssetPoolObject.ReturnToPool(this.result, true);
					}
				}

				// Token: 0x04012B2F RID: 76591
				public GameObject result;
			}
		}

		// Token: 0x02002C8D RID: 11405
		[CompilerGenerated]
		[Serializable]
		public class Class1789
		{
			// Token: 0x06013138 RID: 78136 RVA: 0x00247409 File Offset: 0x00245609
			public IEnumerable<Renderer> method_0(LoddedSkin x)
			{
				return x.GetRenderers();
			}

			// Token: 0x06013139 RID: 78137 RVA: 0x00247411 File Offset: 0x00245611
			public bool method_1(PlayerBody.EquipmentSlotClass x)
			{
				Task loadingJob = x.LoadingJob;
				return loadingJob != null && !loadingJob.IsCompleted;
			}

			// Token: 0x0601313A RID: 78138 RVA: 0x00247427 File Offset: 0x00245627
			public Task method_2(PlayerBody.EquipmentSlotClass x)
			{
				return x.LoadingJob;
			}

			// Token: 0x0601313B RID: 78139 RVA: 0x0024742F File Offset: 0x0024562F
			public IEnumerable<Renderer> method_3(LoddedSkin x)
			{
				return x.GetRenderers();
			}

			// Token: 0x0601313C RID: 78140 RVA: 0x00247437 File Offset: 0x00245637
			public bool method_4(PlayerBody.EquipmentSlotClass x)
			{
				Task loadingJob = x.LoadingJob;
				return loadingJob != null && !loadingJob.IsCompleted;
			}

			// Token: 0x0601313D RID: 78141 RVA: 0x0024744D File Offset: 0x0024564D
			public Task method_5(PlayerBody.EquipmentSlotClass x)
			{
				return x.LoadingJob;
			}

			// Token: 0x0400FACC RID: 64204
			public static readonly PlayerBody.Class1789 class1789_0 = new PlayerBody.Class1789();

			// Token: 0x0400FACD RID: 64205
			public static Func<LoddedSkin, IEnumerable<Renderer>> func_0;

			// Token: 0x0400FACE RID: 64206
			public static Func<PlayerBody.EquipmentSlotClass, bool> func_1;

			// Token: 0x0400FACF RID: 64207
			public static Func<PlayerBody.EquipmentSlotClass, Task> func_2;

			// Token: 0x0400FAD0 RID: 64208
			public static Func<LoddedSkin, IEnumerable<Renderer>> func_3;

			// Token: 0x0400FAD1 RID: 64209
			public static Func<PlayerBody.EquipmentSlotClass, bool> func_4;

			// Token: 0x0400FAD2 RID: 64210
			public static Func<PlayerBody.EquipmentSlotClass, Task> func_5;
		}
	}
}

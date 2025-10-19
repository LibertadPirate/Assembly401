using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using EFT.UI;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Interactive
{
	// Token: 0x02001CE3 RID: 7395
	public class LootItem : InteractableObject, MovingPlatform.GInterface459
	{
		// Token: 0x170026F2 RID: 9970
		// (get) Token: 0x0600E217 RID: 57879 RVA: 0x0020E64A File Offset: 0x0020C84A
		public Item Item
		{
			get
			{
				return this.item_0;
			}
		}

		// Token: 0x170026F3 RID: 9971
		// (get) Token: 0x0600E218 RID: 57880 RVA: 0x0020E652 File Offset: 0x0020C852
		// (set) Token: 0x0600E219 RID: 57881 RVA: 0x0020E65A File Offset: 0x0020C85A
		public MovingPlatform Platform { get; set; }

		// Token: 0x170026F4 RID: 9972
		// (get) Token: 0x0600E21A RID: 57882 RVA: 0x0020E663 File Offset: 0x0020C863
		public Rigidbody RigidBody
		{
			get
			{
				return this._rigidBody;
			}
		}

		// Token: 0x170026F5 RID: 9973
		// (get) Token: 0x0600E21B RID: 57883 RVA: 0x0020E66B File Offset: 0x0020C86B
		// (set) Token: 0x0600E21C RID: 57884 RVA: 0x0020E673 File Offset: 0x0020C873
		public IPlayer LastOwner { get; set; }

		// Token: 0x170026F6 RID: 9974
		// (get) Token: 0x0600E21D RID: 57885 RVA: 0x0020E67C File Offset: 0x0020C87C
		public bool IsPhysicsOn
		{
			get
			{
				return this.ienumerator_0 != null;
			}
		}

		// Token: 0x170026F7 RID: 9975
		// (get) Token: 0x0600E21E RID: 57886 RVA: 0x0020E687 File Offset: 0x0020C887
		// (set) Token: 0x0600E21F RID: 57887 RVA: 0x0020E68F File Offset: 0x0020C88F
		public bool PerformPickUpValidation { get; set; }

		// Token: 0x170026F8 RID: 9976
		// (get) Token: 0x0600E220 RID: 57888 RVA: 0x0020E698 File Offset: 0x0020C898
		public LayerMask LayerMask_0
		{
			get
			{
				return LayerMaskClass.AudioControllerStepLayerMask;
			}
		}

		// Token: 0x0600E221 RID: 57889 RVA: 0x0020E69F File Offset: 0x0020C89F
		public bool IsValidForProfile(string profileId)
		{
			return this.ValidProfiles == null || this.ValidProfiles.Contains(profileId);
		}

		// Token: 0x0600E222 RID: 57890 RVA: 0x0059CE8C File Offset: 0x0059B08C
		public static T CreateStaticLoot<T>(GameObject gameObject, Item item, string name, GameWorld gameWorld, bool randomRotation, [CanBeNull] MongoID[] validProfiles, string staticId = null, bool performPickUpValidation = true, Vector3 shift = default(Vector3)) where T : LootItem
		{
			T t = LootItem.smethod_0<T>(gameObject, item, name, gameWorld, randomRotation, validProfiles, staticId, performPickUpValidation);
			t.method_1(shift);
			List<Collider> colliders = gameObject.GetComponent<AssetPoolObject>().GetColliders(true);
			if (colliders.Count == 0)
			{
				Debug.LogError("No colliders found on item: " + gameObject.name);
			}
			else
			{
				LootItem.smethod_1(gameObject, colliders, t._boundCollider);
			}
			t.OnRigidbodyStopped();
			return t;
		}

		// Token: 0x0600E223 RID: 57891 RVA: 0x0059CF04 File Offset: 0x0059B104
		public static T smethod_0<T>(GameObject gameObject, Item item, string name, GameWorld gameWorld, bool randomRotation, [CanBeNull] MongoID[] validProfiles, string staticId = null, bool performPickUpValidation = true) where T : LootItem
		{
			T component = gameObject.GetComponent<T>();
			if (component == null)
			{
				Debug.LogErrorFormat("No LootItem component for {0}", new object[]
				{
					item
				});
			}
			component.enabled = true;
			component.Init(item, name, gameWorld, randomRotation, validProfiles, staticId, performPickUpValidation);
			return component;
		}

		// Token: 0x0600E224 RID: 57892 RVA: 0x0059CF60 File Offset: 0x0059B160
		public LootItem Init(Item item, string itemName, GameWorld gameWorld, bool randomRotation, [CanBeNull] MongoID[] validProfiles, string staticId = null, bool performPickUpValidation = true)
		{
			if (item != null)
			{
				this.ItemOwner = (TraderControllerClass)item.Parent.GetOwner();
				this.item_0 = item;
				this.ItemId = item.Id;
				this.TemplateId = item.TemplateId;
			}
			this.Name = itemName;
			this.RandomRotation = randomRotation;
			this.ValidProfiles = validProfiles;
			this.StaticId = staticId;
			this.PerformPickUpValidation = performPickUpValidation;
			if (item != null)
			{
				gameWorld.RegisterLoot<LootItem>(this);
			}
			if (item != null && item.QuestItem)
			{
				base.gameObject.SetActive(validProfiles != null && (gameWorld.CurrentProfileId == null || validProfiles.Contains(gameWorld.CurrentProfileId.Value)));
			}
			if (this.ItemOwner != null)
			{
				this.ItemOwner.RemoveItemEvent += this.RemoveLootItem;
			}
			this.method_7();
			foreach (object obj in base.gameObject.transform)
			{
				TransformHelperClass.SetLayersRecursively(((Transform)obj).gameObject, LayerMaskClass.LootLayer);
			}
			base.gameObject.layer = LayerMask.NameToLayer("Interactive");
			return this;
		}

		// Token: 0x0600E225 RID: 57893 RVA: 0x0059D0B4 File Offset: 0x0059B2B4
		public override void OnCreatePoolRoleModel(AssetPoolObject assetPoolObject)
		{
			this.CacheComponents();
			this._boundCollider = base.gameObject.AddComponent<BoxCollider>();
			this._boundCollider.size = Vector3.zero;
			this._boundCollider.isTrigger = true;
			this._boundCollider.enabled = false;
			base.OnCreatePoolRoleModel(assetPoolObject);
		}

		// Token: 0x0600E226 RID: 57894 RVA: 0x0020E6BC File Offset: 0x0020C8BC
		public override void OnReturnToPool(AssetPoolObject assetPoolObject)
		{
			this.method_10(true);
			this._boundCollider.enabled = false;
			base.OnReturnToPool(assetPoolObject);
		}

		// Token: 0x0600E227 RID: 57895 RVA: 0x0020E6D8 File Offset: 0x0020C8D8
		public void CacheParameters()
		{
			this.vector3_0 = base.transform.position;
		}

		// Token: 0x0600E228 RID: 57896 RVA: 0x0059D108 File Offset: 0x0059B308
		public virtual void CacheComponents()
		{
			Renderer[] componentsInChildren = base.GetComponentsInChildren<Renderer>();
			LODGroup[] componentsInChildren2 = base.GetComponentsInChildren<LODGroup>();
			this.AddCacheComponents(componentsInChildren, componentsInChildren2);
		}

		// Token: 0x0600E229 RID: 57897 RVA: 0x0059D12C File Offset: 0x0059B32C
		public void AddCacheComponents(IEnumerable<Renderer> renderers, IEnumerable<LODGroup> lodGroups)
		{
			foreach (Renderer renderer in renderers)
			{
				this._renderers.Add(renderer);
				this._renderersShadowCastingMode.Add(renderer.shadowCastingMode);
			}
			this._lodGroups.AddRange(lodGroups);
		}

		// Token: 0x0600E22A RID: 57898 RVA: 0x0059D198 File Offset: 0x0059B398
		public void RemoveCacheComponents(IEnumerable<Renderer> renderers, IEnumerable<LODGroup> lodGroups)
		{
			foreach (Renderer item in renderers)
			{
				int index = this._renderers.IndexOf(item);
				this._renderers.RemoveAt(index);
				this._renderersShadowCastingMode.RemoveAt(index);
			}
			foreach (LODGroup item2 in lodGroups)
			{
				this._lodGroups.Remove(item2);
			}
		}

		// Token: 0x0600E22B RID: 57899 RVA: 0x0020E6EB File Offset: 0x0020C8EB
		public static void CreateLootContainer(LootableContainer lc, Item item, string name, GameWorld gameWorld, string staticId = null)
		{
			lc.Init(new TraderControllerClass(item, item.Id, name, true, EOwnerType.Profile));
			gameWorld.RegisterLoot<LootableContainer>(lc);
		}

		// Token: 0x0600E22C RID: 57900 RVA: 0x0020E709 File Offset: 0x0020C909
		public static void CreateStationaryWeapon(StationaryWeapon stationaryWeapon, Item item, string name, GameWorld gameWorld, string staticId = null)
		{
			stationaryWeapon.Init(new TraderControllerClass(item, item.Id, name, true, EOwnerType.Profile));
			gameWorld.RegisterLoot<StationaryWeapon>(stationaryWeapon);
		}

		// Token: 0x0600E22D RID: 57901 RVA: 0x0059D240 File Offset: 0x0059B440
		public static Bounds smethod_1(GameObject lootItemGameobject, IEnumerable<Collider> colliders, BoxCollider resultCollider)
		{
			Vector3 position = lootItemGameobject.transform.position;
			Quaternion rotation = lootItemGameobject.transform.rotation;
			Vector3 localScale = lootItemGameobject.transform.localScale;
			lootItemGameobject.transform.position = Vector3.zero;
			lootItemGameobject.transform.rotation = Quaternion.identity;
			lootItemGameobject.transform.localScale = Vector3.one;
			EFTPhysicsClass.SyncTransforms();
			Bounds totalBounds = colliders.GetTotalBounds();
			resultCollider.enabled = true;
			resultCollider.center = totalBounds.center;
			resultCollider.size = Vector3.Max(totalBounds.size, Vector3.Min(totalBounds.size * 1.5f, Vector3.one * 0.125f));
			lootItemGameobject.transform.position = position;
			lootItemGameobject.transform.rotation = rotation;
			lootItemGameobject.transform.localScale = localScale;
			return resultCollider.bounds;
		}

		// Token: 0x0600E22E RID: 57902 RVA: 0x0059D324 File Offset: 0x0059B524
		public static T CreateLootWithRigidbody<T>(GameObject gameObject, Item item, string name, GameWorld gameWorld, bool randomRotation, [CanBeNull] MongoID[] validProfiles, out BoxCollider collider, bool performPickUpValidation = true, float makeVisibleAfterDelay = 0f) where T : LootItem
		{
			T t = LootItem.smethod_0<T>(gameObject, item, name, gameWorld, randomRotation, validProfiles, null, performPickUpValidation);
			AssetPoolObject component = t.GetComponent<AssetPoolObject>();
			t._rigidBody = t.gameObject.GetComponent<Rigidbody>();
			if (t._rigidBody == null)
			{
				t._rigidBody = t.gameObject.AddComponent<Rigidbody>();
			}
			if (gameObject.activeInHierarchy)
			{
				t.method_3();
			}
			else
			{
				t.bool_2 = true;
			}
			if (component != null)
			{
				component.RegisteredComponentsToClean.Add(t._rigidBody);
			}
			t._rigidBody.mass = t.item_0.TotalWeight;
			t._rigidBody.isKinematic = false;
			t._currentPhysicsTime = 0f;
			t.method_1(t._rigidBody.centerOfMass);
			List<Collider> colliders = component.GetColliders(true);
			if (colliders.Count == 0)
			{
				Debug.LogError("No colliders found on item: " + gameObject.name);
			}
			else
			{
				LootItem.smethod_1(gameObject, colliders, t._boundCollider);
			}
			t._cullingRegisterRadius = 0.005f;
			Vector3 size = t._boundCollider.size;
			if (size.x * size.y * size.z <= EFTHardSettings.Instance.LootVolumeForHighQuallityPhysicsClient)
			{
				t._rigidBody.collisionDetectionMode = CollisionDetectionMode.Continuous;
			}
			else
			{
				t._rigidBody.collisionDetectionMode = CollisionDetectionMode.Discrete;
			}
			t.OnRigidbodyStarted();
			collider = t._boundCollider;
			if (makeVisibleAfterDelay > 0f)
			{
				t.method_10(false);
				t.StartCoroutine(t.method_11(makeVisibleAfterDelay));
			}
			return t;
		}

		// Token: 0x0600E22F RID: 57903 RVA: 0x0059D51C File Offset: 0x0059B71C
		public void method_1(Vector3 shift)
		{
			this.method_2();
			if (shift == Vector3.zero)
			{
				return;
			}
			this.Shift = shift;
			foreach (object obj in base.transform)
			{
				((Transform)obj).localPosition -= this.Shift;
			}
		}

		// Token: 0x0600E230 RID: 57904 RVA: 0x0059D5A0 File Offset: 0x0059B7A0
		public void method_2()
		{
			if (this.Shift == Vector3.zero)
			{
				return;
			}
			foreach (object obj in base.transform)
			{
				((Transform)obj).localPosition += this.Shift;
			}
			this.Shift = Vector3.zero;
		}

		// Token: 0x0600E231 RID: 57905 RVA: 0x0020E727 File Offset: 0x0020C927
		public void OnEnable()
		{
			if (this.bool_2)
			{
				this.method_3();
				this.bool_2 = false;
			}
		}

		// Token: 0x170026F9 RID: 9977
		// (get) Token: 0x0600E232 RID: 57906 RVA: 0x0020E73E File Offset: 0x0020C93E
		public virtual float PhysicsQuality
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x0600E233 RID: 57907 RVA: 0x0059D628 File Offset: 0x0059B828
		public void method_3()
		{
			this.bool_1 = false;
			if (this._rigidBody != null)
			{
				Rigidbody rigidBody = this._rigidBody;
				GClass833 visibilityChecker = this.GetVisibilityChecker();
				EFTPhysicsClass.GClass745.SupportRigidbody(rigidBody, this.PhysicsQuality, visibilityChecker);
				this.ienumerator_0 = this.method_4();
				base.StartCoroutine(this.ienumerator_0);
			}
		}

		// Token: 0x0600E234 RID: 57908 RVA: 0x0020E745 File Offset: 0x0020C945
		public virtual GClass833 GetVisibilityChecker()
		{
			return null;
		}

		// Token: 0x0600E235 RID: 57909 RVA: 0x0020E748 File Offset: 0x0020C948
		public virtual void OnRigidbodyStarted()
		{
		}

		// Token: 0x0600E236 RID: 57910 RVA: 0x0020E74A File Offset: 0x0020C94A
		public virtual void OnRigidbodyStopped()
		{
			this.method_10(true);
			this.method_5();
		}

		// Token: 0x0600E237 RID: 57911 RVA: 0x0059D67C File Offset: 0x0059B87C
		public virtual void RemoveLootItem(GEventArgs3 args)
		{
			if (args.Status == CommandStatus.Succeed && args.From is GClass3390 && args.Item.Id == this.ItemId)
			{
				AudioClip itemClip = Singleton<GUISounds>.Instance.GetItemClip(this.ItemOwner.RootItem.ItemSound, EInventorySoundType.pickup);
				BetterSource source;
				if (MonoBehaviourSingleton<BetterAudio>.Instance.TryPlayAtPoint(out source, base.transform.position, itemClip, BetterAudio.AudioSourceGroupType.Character, 10, 1f, EOcclusionTest.None, null, false, true, true, true) && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
				{
					Vector3 positionOffset = new Vector3(0f, 0.3f, 0f);
					MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(base.gameObject, source, EOcclusionTest.OneShotPropagation, 30000f, positionOffset, true);
				}
				if (Singleton<GameWorld>.Instantiated)
				{
					Singleton<GameWorld>.Instance.DestroyLoot(this);
				}
			}
		}

		// Token: 0x0600E238 RID: 57912 RVA: 0x0020E759 File Offset: 0x0020C959
		public IEnumerator method_4()
		{
			LootItem.Class2686 @class = new LootItem.Class2686(0);
			@class.lootItem_0 = this;
			return @class;
		}

		// Token: 0x0600E239 RID: 57913 RVA: 0x0059D750 File Offset: 0x0059B950
		public void method_5()
		{
			int num = EFTPhysicsClass.GClass747.OverlapSphereNonAlloc(EFTPhysicsClass.GClass747.EWorldType.DisablerCullingObjectTriggers, base.transform.position, this._cullingRegisterRadius, LootItem.collider_0, LootItem.collider_1, LayerMaskClass.DisablerCullingObjectLayerMask, QueryTriggerInteraction.Collide);
			if (num > 0)
			{
				float num2 = float.MaxValue;
				for (int i = 0; i < num; i++)
				{
					ColliderReporter component = LootItem.collider_0[i].GetComponent<ColliderReporter>();
					if (component != null)
					{
						for (int j = 0; j < component.Owners.Count; j++)
						{
							DisablerCullingObject disablerCullingObject = component.Owners[j] as DisablerCullingObject;
							if (disablerCullingObject != null && this.CullingObject != disablerCullingObject && disablerCullingObject.enabled && disablerCullingObject.gameObject.activeInHierarchy && disablerCullingObject.AllowLootCulling)
							{
								Bounds bounds = disablerCullingObject.GetBounds();
								if (bounds.Contains(base.transform.position))
								{
									float num3 = Vector3.SqrMagnitude(bounds.center - base.transform.position);
									if (num3 < num2)
									{
										num2 = num3;
										this.CullingObject = disablerCullingObject;
									}
								}
							}
						}
					}
				}
				this.RegisterInCullingObject(this._renderers, this._lodGroups);
				Array.Clear(LootItem.collider_0, 0, num);
				Array.Clear(LootItem.collider_1, 0, LootItem.collider_1.Length);
			}
		}

		// Token: 0x0600E23A RID: 57914 RVA: 0x0059D8A8 File Offset: 0x0059BAA8
		public void RegisterInCullingObject(IEnumerable<Renderer> renderers, IEnumerable<LODGroup> lodGroups)
		{
			if (this.CullingObject != null)
			{
				this.CullingObject.RegisterComponents<Renderer>(renderers, true);
				this.CullingObject.RegisterComponents<LODGroup>(lodGroups, true);
				Debug.LogFormat(this.CullingObject, "Loot {0} is registered at culling object {1}", new object[]
				{
					this.item_0,
					this.CullingObject.gameObject.name
				});
			}
		}

		// Token: 0x170026FA RID: 9978
		// (get) Token: 0x0600E23B RID: 57915 RVA: 0x0020E768 File Offset: 0x0020C968
		public bool IsVisibilityEnabled
		{
			get
			{
				return this._renderers[0].enabled;
			}
		}

		// Token: 0x0600E23C RID: 57916 RVA: 0x0059D910 File Offset: 0x0059BB10
		public virtual bool IsRigidbodyDone()
		{
			if (this._rigidBody.IsSleeping())
			{
				return true;
			}
			if (this._rigidBody.collisionDetectionMode == CollisionDetectionMode.Continuous && this._rigidBody.velocity.sqrMagnitude <= 0.008f)
			{
				return this._currentPhysicsTime >= 7.5f;
			}
			return this._currentPhysicsTime >= 15f;
		}

		// Token: 0x0600E23D RID: 57917 RVA: 0x0059D978 File Offset: 0x0059BB78
		public void StopPhysics()
		{
			if (this._rigidBody != null)
			{
				UnityEngine.Object.Destroy(this._rigidBody);
				this._rigidBody = null;
				this.OnRigidbodyStopped();
			}
			if (this.ienumerator_0 != null)
			{
				base.StopCoroutine(this.ienumerator_0);
				this.ienumerator_0 = null;
			}
		}

		// Token: 0x0600E23E RID: 57918 RVA: 0x0059D9C8 File Offset: 0x0059BBC8
		public override void Kill()
		{
			base.Kill();
			this.method_2();
			if (this.ItemOwner != null)
			{
				this.ItemOwner.RemoveItemEvent -= this.RemoveLootItem;
			}
			this.method_9();
			this.method_6();
			this.CullingObject = null;
			AssetPoolObject.ReturnToPool(base.gameObject, true);
		}

		// Token: 0x0600E23F RID: 57919 RVA: 0x0020E77B File Offset: 0x0020C97B
		public void method_6()
		{
			this.UnregisterFromCullingObject(this._renderers, this._lodGroups);
		}

		// Token: 0x0600E240 RID: 57920 RVA: 0x0059DA20 File Offset: 0x0059BC20
		public void UnregisterFromCullingObject(IEnumerable<Renderer> renderers, IEnumerable<LODGroup> lodGroups)
		{
			if (this.CullingObject != null)
			{
				this.CullingObject.UnregisterComponents<Renderer>(renderers, true);
				this.CullingObject.UnregisterComponents<LODGroup>(lodGroups, true);
				foreach (Renderer renderer in renderers)
				{
					if (this._renderers.Contains(renderer))
					{
						renderer.enabled = true;
					}
				}
				foreach (LODGroup lodgroup in lodGroups)
				{
					if (this._lodGroups.Contains(lodgroup))
					{
						lodgroup.enabled = true;
					}
				}
			}
		}

		// Token: 0x0600E241 RID: 57921 RVA: 0x0020E78F File Offset: 0x0020C98F
		public void method_7()
		{
			this.TryDisableShadow(this._renderers);
		}

		// Token: 0x0600E242 RID: 57922 RVA: 0x0020E79D File Offset: 0x0020C99D
		public void TryDisableShadow(IEnumerable<Renderer> renderers)
		{
			if (this.item_0 is Weapon || this.item_0 is Mod)
			{
				this.method_8(renderers);
			}
		}

		// Token: 0x0600E243 RID: 57923 RVA: 0x0059DAE8 File Offset: 0x0059BCE8
		public void method_8(IEnumerable<Renderer> renderers)
		{
			foreach (Renderer renderer in renderers)
			{
				if (renderer.shadowCastingMode != ShadowCastingMode.Off)
				{
					renderer.shadowCastingMode = ShadowCastingMode.Off;
				}
			}
		}

		// Token: 0x0600E244 RID: 57924 RVA: 0x0020E7C0 File Offset: 0x0020C9C0
		public void method_9()
		{
			this.RestoreShadows(this._renderers);
		}

		// Token: 0x0600E245 RID: 57925 RVA: 0x0059DB3C File Offset: 0x0059BD3C
		public void RestoreShadows(IEnumerable<Renderer> renderers)
		{
			foreach (Renderer renderer in renderers)
			{
				int num = this._renderers.IndexOf(renderer);
				if (num >= 0)
				{
					ShadowCastingMode shadowCastingMode = this._renderersShadowCastingMode[num];
					renderer.shadowCastingMode = shadowCastingMode;
				}
			}
		}

		// Token: 0x0600E246 RID: 57926 RVA: 0x0020E7CE File Offset: 0x0020C9CE
		public int GetNetId()
		{
			return this.item_0.Id.GetHashCode();
		}

		// Token: 0x0600E247 RID: 57927 RVA: 0x0020E7E0 File Offset: 0x0020C9E0
		public override string ToString()
		{
			string str = base.ToString();
			string str2 = " | ";
			Item item = this.item_0;
			return str + str2 + ((item != null) ? item.ToString() : null);
		}

		// Token: 0x0600E248 RID: 57928 RVA: 0x0020E804 File Offset: 0x0020CA04
		public virtual void Board(MovingPlatform platform)
		{
			this.Platform = platform;
			base.transform.parent = platform.transform;
		}

		// Token: 0x0600E249 RID: 57929 RVA: 0x0020E81E File Offset: 0x0020CA1E
		public virtual void GetOff(MovingPlatform platform)
		{
			if (this.Platform != platform)
			{
				return;
			}
			this.Platform = null;
			base.transform.parent = null;
		}

		// Token: 0x0600E24A RID: 57930 RVA: 0x0059DBA4 File Offset: 0x0059BDA4
		public void method_10(bool isVisible)
		{
			foreach (LODGroup lodgroup in this._lodGroups)
			{
				lodgroup.enabled = isVisible;
			}
			foreach (Renderer renderer in this._renderers)
			{
				renderer.enabled = isVisible;
			}
		}

		// Token: 0x0600E24B RID: 57931 RVA: 0x0020E842 File Offset: 0x0020CA42
		public IEnumerator method_11(float delay)
		{
			LootItem.Class2685 @class = new LootItem.Class2685(0);
			@class.lootItem_0 = this;
			@class.delay = delay;
			return @class;
		}

		// Token: 0x0600E24C RID: 57932 RVA: 0x0020E858 File Offset: 0x0020CA58
		public void SetItemAndRigidbody(Item item, Rigidbody rigidbody)
		{
			this.item_0 = item;
			this._rigidBody = rigidbody;
		}

		// Token: 0x0600E24D RID: 57933 RVA: 0x0059DC38 File Offset: 0x0059BE38
		public void PlayDropSound()
		{
			if (this.item_0 == null || this.item_0.DropSoundType == EItemDropSoundType.None)
			{
				return;
			}
			if (this.bool_1)
			{
				return;
			}
			Vector3 center = base.transform.TransformPoint(this._boundCollider.center);
			if (this.CheckSurfaceRayCast(center, 0.5f))
			{
				Singleton<BetterAudio>.Instance.PlayDropItem(this._currentSurface, this.item_0.DropSoundType, base.transform.position, 50f);
			}
		}

		// Token: 0x0600E24E RID: 57934 RVA: 0x0059DCB4 File Offset: 0x0059BEB4
		public void OnCollisionEnter(Collision collision)
		{
			if (this.item_0 != null && this.item_0.DropSoundType != EItemDropSoundType.None)
			{
				this.bool_1 = true;
				if (this.method_13(collision, 0.5f))
				{
					float energy = this._rigidBody ? this.method_12() : 50f;
					Singleton<BetterAudio>.Instance.PlayDropItem(this._currentSurface, this.item_0.DropSoundType, base.transform.position, energy);
					this.vector3_0 = base.transform.position;
				}
				return;
			}
		}

		// Token: 0x0600E24F RID: 57935 RVA: 0x0059DD40 File Offset: 0x0059BF40
		public float method_12()
		{
			float mass = this._rigidBody.mass;
			float num = Mathf.Abs(this.vector3_0.y - base.transform.position.y);
			float num2 = mass * Physics.gravity.magnitude * num;
			float num3 = mass * Mathf.Pow(this._rigidBody.velocity.magnitude, 2f);
			return num2 + num3;
		}

		// Token: 0x0600E250 RID: 57936 RVA: 0x0059DDB0 File Offset: 0x0059BFB0
		public bool method_13(Collision collision, float delayToNextCheck = 1f)
		{
			if (this.float_0 > Time.time)
			{
				return false;
			}
			this.float_0 = Time.time + delayToNextCheck;
			BaseBallistic component = collision.collider.GetComponent<BaseBallistic>();
			if (component != null)
			{
				this._currentSurface = component.GetSurfaceSound(collision.contacts[0].point);
				return true;
			}
			return false;
		}

		// Token: 0x0600E251 RID: 57937 RVA: 0x0020E868 File Offset: 0x0020CA68
		public bool CheckSurfaceRayCast(Vector3 center, float delayToNextCheck = 1f)
		{
			if (this.float_0 > Time.time)
			{
				return false;
			}
			this.float_0 = Time.time + delayToNextCheck;
			return this.method_14(center);
		}

		// Token: 0x0600E252 RID: 57938 RVA: 0x0059DE10 File Offset: 0x0059C010
		public bool method_14(Vector3 center)
		{
			RaycastHit raycastHit;
			if (!Physics.Raycast(new Ray(center, Vector3.down), out raycastHit, 10f, this.LayerMask_0))
			{
				return false;
			}
			this._currentSurface = BaseBallistic.ESurfaceSound.Concrete;
			BaseBallistic component = raycastHit.collider.GetComponent<BaseBallistic>();
			if (component != null)
			{
				this._currentSurface = component.GetSurfaceSound(raycastHit.point);
			}
			return true;
		}

		// Token: 0x0400AAE7 RID: 43751
		protected const float _maxPhysicsTime = 15f;

		// Token: 0x0400AAE8 RID: 43752
		protected const float _maxPhysicsTimeForContinuousDetectionMode = 7.5f;

		// Token: 0x0400AAE9 RID: 43753
		protected const float _sqrSpeedToStopContinuousDetectionMode = 0.008f;

		// Token: 0x0400AAEA RID: 43754
		protected const float DELAY_NEXT_CHECK_COLLISION = 0.5f;

		// Token: 0x0400AAEB RID: 43755
		protected const float DEFAULT_ENERGY_VALUE = 50f;

		// Token: 0x0400AAEC RID: 43756
		public Vector3 Shift;

		// Token: 0x0400AAED RID: 43757
		public TraderControllerClass ItemOwner;

		// Token: 0x0400AAEE RID: 43758
		[CompilerGenerated]
		private MovingPlatform movingPlatform_0;

		// Token: 0x0400AAEF RID: 43759
		public string Name;

		// Token: 0x0400AAF0 RID: 43760
		public string StaticId;

		// Token: 0x0400AAF1 RID: 43761
		public string ItemId;

		// Token: 0x0400AAF2 RID: 43762
		public string TemplateId;

		// Token: 0x0400AAF3 RID: 43763
		public bool RandomRotation;

		// Token: 0x0400AAF4 RID: 43764
		public MongoID[] ValidProfiles;

		// Token: 0x0400AAF5 RID: 43765
		[CompilerGenerated]
		private IPlayer iplayer_0;

		// Token: 0x0400AAF6 RID: 43766
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400AAF7 RID: 43767
		protected Rigidbody _rigidBody;

		// Token: 0x0400AAF8 RID: 43768
		protected float _currentPhysicsTime;

		// Token: 0x0400AAF9 RID: 43769
		protected float _cullingRegisterRadius;

		// Token: 0x0400AAFA RID: 43770
		protected BaseBallistic.ESurfaceSound _currentSurface;

		// Token: 0x0400AAFB RID: 43771
		[SerializeField]
		[GAttribute9]
		private List<Renderer> _renderers = new List<Renderer>(8);

		// Token: 0x0400AAFC RID: 43772
		[SerializeField]
		[GAttribute9]
		private List<LODGroup> _lodGroups = new List<LODGroup>();

		// Token: 0x0400AAFD RID: 43773
		[SerializeField]
		[GAttribute9]
		private List<ShadowCastingMode> _renderersShadowCastingMode = new List<ShadowCastingMode>(8);

		// Token: 0x0400AAFE RID: 43774
		[SerializeField]
		[GAttribute9]
		private BoxCollider _boundCollider;

		// Token: 0x0400AAFF RID: 43775
		public DisablerCullingObject CullingObject;

		// Token: 0x0400AB00 RID: 43776
		[GAttribute9]
		private static Collider[] collider_0 = new Collider[512];

		// Token: 0x0400AB01 RID: 43777
		[GAttribute9]
		private static Collider[] collider_1 = new Collider[512];

		// Token: 0x0400AB02 RID: 43778
		private float float_0;

		// Token: 0x0400AB03 RID: 43779
		private Item item_0;

		// Token: 0x0400AB04 RID: 43780
		private bool bool_1;

		// Token: 0x0400AB05 RID: 43781
		private IEnumerator ienumerator_0;

		// Token: 0x0400AB06 RID: 43782
		private bool bool_2;

		// Token: 0x0400AB07 RID: 43783
		private const int int_0 = 8;

		// Token: 0x0400AB08 RID: 43784
		private Vector3 vector3_0;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using RootMotion.FinalIK;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CC8 RID: 7368
	public class Corpse : LootItem
	{
		// Token: 0x170026CF RID: 9935
		// (get) Token: 0x0600E13C RID: 57660 RVA: 0x0020DE2A File Offset: 0x0020C02A
		// (set) Token: 0x0600E13D RID: 57661 RVA: 0x0020DE32 File Offset: 0x0020C032
		public GClass2197 Customization { get; set; }

		// Token: 0x170026D0 RID: 9936
		// (get) Token: 0x0600E13E RID: 57662 RVA: 0x0020DE3B File Offset: 0x0020C03B
		// (set) Token: 0x0600E13F RID: 57663 RVA: 0x0020DE43 File Offset: 0x0020C043
		public EPlayerSide Side { get; set; }

		// Token: 0x170026D1 RID: 9937
		// (get) Token: 0x0600E140 RID: 57664 RVA: 0x0059965C File Offset: 0x0059785C
		public GStruct138[] TransformSyncs
		{
			get
			{
				GStruct138[] result;
				if ((result = this.gstruct138_0) == null)
				{
					result = (this.gstruct138_0 = this.method_20());
				}
				return result;
			}
		}

		// Token: 0x170026D2 RID: 9938
		// (get) Token: 0x0600E141 RID: 57665 RVA: 0x00599684 File Offset: 0x00597884
		public GStruct138[] TransformSyncsRelativeToPlatform
		{
			get
			{
				GStruct138[] array = new GStruct138[this.rigidbodySpawner_0.Length];
				Transform transform = base.Platform.transform;
				for (int i = 0; i < this.rigidbodySpawner_0.Length; i++)
				{
					RigidbodySpawner rigidbodySpawner = this.rigidbodySpawner_0[i];
					array[i] = new GStruct138
					{
						Position = transform.InverseTransformPoint(rigidbodySpawner.transform.position),
						Rotation = rigidbodySpawner.transform.localRotation * Quaternion.Inverse(transform.rotation)
					};
				}
				return array;
			}
		}

		// Token: 0x170026D3 RID: 9939
		// (get) Token: 0x0600E142 RID: 57666 RVA: 0x0020DE4C File Offset: 0x0020C04C
		// (set) Token: 0x0600E143 RID: 57667 RVA: 0x0020DE54 File Offset: 0x0020C054
		public bool HasRagdoll { get; set; }

		// Token: 0x0600E144 RID: 57668 RVA: 0x00599714 File Offset: 0x00597914
		public static T CreateCorpse<T>(GameObject gameObject, string playerProfileID, InventoryEquipment equipment, GClass2197 customization, bool reinitBody, GameWorld gameWorld, EPlayerSide side, Vector3 velocity, Transform pelvis, BindableStateClass<Item> itemInHands, bool foreStillCorpse, GClass768 containerCollectionView, MongoID firstID = default(MongoID)) where T : Corpse
		{
			T t = gameObject.AddComponent<T>();
			t.method_17(playerProfileID, equipment, customization, reinitBody, gameWorld, side, velocity, pelvis, true, itemInHands, foreStillCorpse, containerCollectionView, firstID);
			return t;
		}

		// Token: 0x0600E145 RID: 57669 RVA: 0x00599748 File Offset: 0x00597948
		public static T CreateStillCorpse<T>(GameWorld gameWorld, GClass1402 corpseJson, MovingPlatform platform) where T : Corpse
		{
			GClass4062.ReleaseBeginSample("Corpse.CreateCorpse", "CreateStillCorpse");
			InventoryEquipment equipment = (InventoryEquipment)corpseJson.Item;
			BindableStateClass<Item> itemInHands = new BindableStateClass<Item>(null, null);
			GClass2197 customization = corpseJson.Customization;
			EPlayerSide side = corpseJson.Side;
			GStruct138[] bones = corpseJson.Bones;
			Vector3 position = corpseJson.Position;
			Quaternion quaternion = Quaternion.Euler(corpseJson.Rotation);
			ResourceKey assetName = corpseJson.IsZombieCorpse ? ResourceKeyManagerAbstractClass.ZOMBIE_BUNDLE_NAME : ResourceKeyManagerAbstractClass.PLAYER_BUNDLE_NAME;
			GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreatePlayerObject(assetName);
			gameObject.name = "LootCorpse_" + gameObject.name;
			gameObject.transform.position = position;
			gameObject.transform.rotation = quaternion;
			PlayerBones componentInChildren = gameObject.GetComponentInChildren<PlayerBones>();
			IK[] componentsInChildren = gameObject.GetComponentsInChildren<IK>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
			gameObject.SetActive(true);
			foreach (Animator animator in gameObject.GetComponentsInChildren<Animator>())
			{
				animator.Update(0f);
				animator.enabled = false;
			}
			T t = gameObject.AddComponent<T>();
			if (platform != null)
			{
				t.Board(platform);
				t.transform.localPosition = position;
				t.transform.localRotation = quaternion;
			}
			t.gstruct138_0 = bones;
			t.method_17(corpseJson.ProfileID, equipment, customization, true, gameWorld, side, Vector3.zero, componentInChildren.Pelvis.Original, false, itemInHands, false, null, default(MongoID));
			if (t.PlayerBody != null)
			{
				t.PlayerBody.UpdatePlayerRenders(EPointOfView.ThirdPerson, side);
			}
			t.IsZombieCorpse = corpseJson.IsZombieCorpse;
			t.ApplyTransformSync(bones);
			foreach (Collider collider in gameObject.GetComponent<PlayerPoolObject>().Colliders)
			{
				collider.enabled = true;
			}
			return t;
		}

		// Token: 0x0600E146 RID: 57670 RVA: 0x00599984 File Offset: 0x00597B84
		public Task method_15(List<string> customizationsData)
		{
			Corpse.Struct970 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.customizationsData = customizationsData;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Corpse.Struct970>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E147 RID: 57671 RVA: 0x005999C8 File Offset: 0x00597BC8
		public void Awake()
		{
			PlayerPoolObject component = base.gameObject.GetComponent<PlayerPoolObject>();
			this.characterJointSpawner_0 = component.JointSpawners;
			this.rigidbodySpawner_0 = component.RigidbodySpawners;
			this.list_0 = component.PlayerRigidbodySleepHierarchy;
		}

		// Token: 0x0600E148 RID: 57672 RVA: 0x00599A08 File Offset: 0x00597C08
		public void method_16(bool forceStill = false)
		{
			if (this.HasRagdoll)
			{
				this.Ragdoll = new RagdollClass(this.rigidbodySpawner_0, this.characterJointSpawner_0, this.list_0, this.vector3_1, EFTHardSettings.Instance.CorpseMaxDepenetrationVelocity, this.CollisionDetectionMode, this, new Func<bool, float, bool>(this.CheckCorpseIsStill), this.PlayerBody, new Func<bool>(this.PlayerBody.IsVisible), new Action(this.OnRigidbodyStopped), false, !forceStill && !EFTHardSettings.Instance.DEBUG_CORPSE_PHYSICS);
				this.OnRigidbodyStarted();
				this.method_19();
			}
		}

		// Token: 0x0600E149 RID: 57673 RVA: 0x00599AA8 File Offset: 0x00597CA8
		public void method_17(string playerProfileID, InventoryEquipment equipment, GClass2197 customization, bool reinitBody, GameWorld gameWorld, EPlayerSide side, Vector3 velocity, Transform pelvis, bool ragdollEnabled, BindableStateClass<Item> itemInHands, bool foreStillCorpse, GClass768 containerCollectionView = null, MongoID firstId = default(MongoID))
		{
			GClass4062.ReleaseBeginSample("Corpse.Init", "Init");
			this.vector3_1 = velocity;
			this.HasRagdoll = ragdollEnabled;
			this._pelvis = pelvis;
			this._pelvis.gameObject.AddComponent<ProxyTransportee>().Parent = this;
			this.PlayerProfileID = playerProfileID;
			new GClass3385(equipment, side, equipment.Id, playerProfileID, true, EOwnerType.Profile, firstId, containerCollectionView);
			base.Init(equipment, "Corpse", gameWorld, false, null, null, true);
			this.Customization = customization;
			this.Side = side;
			this.ItemInHands = itemInHands;
			this.PlayerBody = base.GetComponentInChildren<PlayerBody>();
			if (reinitBody)
			{
				this.method_18(customization, equipment, LayerMask.NameToLayer("Player"), side, "").HandleExceptions();
			}
			this._cullingRegisterRadius = 0.005f;
			int layer = LayerMask.NameToLayer("Deadbody");
			TransformHelperClass.SetLayersRecursively(base.gameObject, layer, new string[]
			{
				"Shells"
			});
			this.method_16(foreStillCorpse);
		}

		// Token: 0x0600E14A RID: 57674 RVA: 0x00599BA4 File Offset: 0x00597DA4
		public Task method_18(GClass2197 customization, InventoryEquipment equipment, int layer, EPlayerSide playerSide, string playerProfileID = "")
		{
			Corpse.Struct969 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.corpse_0 = this;
			@struct.customization = customization;
			@struct.equipment = equipment;
			@struct.playerSide = playerSide;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Corpse.Struct969>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E14B RID: 57675 RVA: 0x0020DE5D File Offset: 0x0020C05D
		public override void Kill()
		{
			if (this.PlayerBody != null)
			{
				this.PlayerBody.Dispose();
			}
			base.Kill();
		}

		// Token: 0x170026D4 RID: 9940
		// (get) Token: 0x0600E14C RID: 57676 RVA: 0x0020DE7E File Offset: 0x0020C07E
		public virtual CollisionDetectionMode CollisionDetectionMode
		{
			get
			{
				return CollisionDetectionMode.Discrete;
			}
		}

		// Token: 0x0600E14D RID: 57677 RVA: 0x0020DE81 File Offset: 0x0020C081
		public void SetItemInHandsLootedCallback(Action itemInHandsLooted)
		{
			this._itemInHandsLooted = itemInHandsLooted;
		}

		// Token: 0x0600E14E RID: 57678 RVA: 0x00599C00 File Offset: 0x00597E00
		public override void RemoveLootItem(GEventArgs3 args)
		{
			if (args.Status == CommandStatus.Succeed && this.ItemInHands.Value == args.Item)
			{
				RagdollClass ragdoll = this.Ragdoll;
				if (ragdoll != null)
				{
					ragdoll.ClearWeapon();
				}
				Action itemInHandsLooted = this._itemInHandsLooted;
				if (itemInHandsLooted != null)
				{
					itemInHandsLooted();
				}
				this._itemInHandsLooted = null;
				this.ItemInHands.Value = null;
			}
			base.RemoveLootItem(args);
		}

		// Token: 0x0600E14F RID: 57679 RVA: 0x00599C68 File Offset: 0x00597E68
		public void method_19()
		{
			if (base.CheckSurfaceRayCast(base.transform.position, 0.5f))
			{
				Sounds asset = Singleton<IEasyAssets>.Instance.GetAsset("assets/content/audio/prefabs/movement/sounds.bundle", null);
				if (asset == null)
				{
					return;
				}
				SurfaceSet surfaceSet = asset.GetSurfaceSet(this._currentSurface) ?? asset.GetSurfaceSet(BaseBallistic.ESurfaceSound.Concrete);
				Singleton<BetterAudio>.Instance.PlayDropItem(surfaceSet.ProneDropSoundBank, base.transform.position, 50f);
			}
		}

		// Token: 0x0600E150 RID: 57680 RVA: 0x0020DE8A File Offset: 0x0020C08A
		public virtual bool CheckCorpseIsStill(bool sleeping, float timePass)
		{
			return sleeping || timePass >= 15f;
		}

		// Token: 0x0600E151 RID: 57681 RVA: 0x0020DE9C File Offset: 0x0020C09C
		public override void CacheComponents()
		{
		}

		// Token: 0x0600E152 RID: 57682 RVA: 0x00599CE0 File Offset: 0x00597EE0
		public GStruct138[] method_20()
		{
			GStruct138[] array = new GStruct138[this.rigidbodySpawner_0.Length];
			for (int i = 0; i < this.rigidbodySpawner_0.Length; i++)
			{
				RigidbodySpawner rigidbodySpawner = this.rigidbodySpawner_0[i];
				array[i] = new GStruct138
				{
					Position = rigidbodySpawner.transform.position,
					Rotation = rigidbodySpawner.transform.rotation
				};
			}
			return array;
		}

		// Token: 0x0600E153 RID: 57683 RVA: 0x00599D4C File Offset: 0x00597F4C
		public virtual void ApplyTransformSync(GStruct138[] transformSyncs)
		{
			if (this.rigidbodySpawner_0.Length != transformSyncs.Length)
			{
				Debug.LogErrorFormat("_rigidbodySpawners.Count != transformSyncs.Length | {0} != {1}", new object[]
				{
					this.rigidbodySpawner_0.Length,
					transformSyncs.Length
				});
				this.Kill();
				return;
			}
			if (base.Platform != null)
			{
				Transform transform = base.Platform.transform;
				for (int i = 0; i < transformSyncs.Length; i++)
				{
					transformSyncs[i] = new GStruct138
					{
						Position = transform.TransformPoint(transformSyncs[i].Position),
						Rotation = transform.rotation * transformSyncs[i].Rotation
					};
				}
			}
			for (int j = 0; j < this.rigidbodySpawner_0.Length; j++)
			{
				RigidbodySpawner rigidbodySpawner = this.rigidbodySpawner_0[j];
				GStruct138 gstruct = transformSyncs[j];
				rigidbodySpawner.transform.position = gstruct.Position;
				rigidbodySpawner.transform.rotation = gstruct.Rotation;
			}
		}

		// Token: 0x170026D5 RID: 9941
		// (get) Token: 0x0600E154 RID: 57684 RVA: 0x0020DE9E File Offset: 0x0020C09E
		public override Transform TrackableTransform
		{
			get
			{
				return this._pelvis;
			}
		}

		// Token: 0x0400AA13 RID: 43539
		public const float MAX_TIME = 15f;

		// Token: 0x0400AA14 RID: 43540
		private RigidbodySpawner[] rigidbodySpawner_0;

		// Token: 0x0400AA15 RID: 43541
		private CharacterJointSpawner[] characterJointSpawner_0;

		// Token: 0x0400AA16 RID: 43542
		private List<PlayerRigidbodySleepHierarchy> list_0;

		// Token: 0x0400AA17 RID: 43543
		protected Action _itemInHandsLooted;

		// Token: 0x0400AA18 RID: 43544
		public bool IsZombieCorpse;

		// Token: 0x0400AA19 RID: 43545
		[CompilerGenerated]
		private GClass2197 gclass2197_0;

		// Token: 0x0400AA1A RID: 43546
		[CompilerGenerated]
		private EPlayerSide eplayerSide_0;

		// Token: 0x0400AA1B RID: 43547
		private GStruct138[] gstruct138_0;

		// Token: 0x0400AA1C RID: 43548
		protected Transform _pelvis;

		// Token: 0x0400AA1D RID: 43549
		private Vector3 vector3_1;

		// Token: 0x0400AA1E RID: 43550
		[CompilerGenerated]
		private bool bool_3;

		// Token: 0x0400AA1F RID: 43551
		protected PlayerBody PlayerBody;

		// Token: 0x0400AA20 RID: 43552
		public BindableStateClass<Item> ItemInHands;

		// Token: 0x0400AA21 RID: 43553
		public RagdollClass Ragdoll;

		// Token: 0x0400AA22 RID: 43554
		public string PlayerProfileID;

		// Token: 0x02003345 RID: 13125
		[CompilerGenerated]
		public class Class2668
		{
			// Token: 0x0601478F RID: 83855 RVA: 0x006EF428 File Offset: 0x006ED628
			public ResourceKey[] method_0()
			{
				Corpse.Class2669 @class = new Corpse.Class2669();
				@class.solver = Singleton<CustomizationSolverClass>.Instance;
				return this.customizationsData.Select(new Func<string, ResourceKey>(@class.method_0)).ToArray<ResourceKey>();
			}

			// Token: 0x0401121D RID: 70173
			public List<string> customizationsData;
		}

		// Token: 0x02003346 RID: 13126
		[CompilerGenerated]
		public class Class2669
		{
			// Token: 0x06014791 RID: 83857 RVA: 0x00256671 File Offset: 0x00254871
			public ResourceKey method_0(string x)
			{
				return this.solver.GetBundle(x);
			}

			// Token: 0x0401121E RID: 70174
			public CustomizationSolverClass solver;
		}
	}
}

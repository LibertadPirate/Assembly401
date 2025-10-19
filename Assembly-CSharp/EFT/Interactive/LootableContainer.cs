using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Interactive
{
	// Token: 0x02001CDC RID: 7388
	public class LootableContainer : WorldInteractiveObject, GInterface30
	{
		// Token: 0x170026EA RID: 9962
		// (get) Token: 0x0600E1F2 RID: 57842 RVA: 0x0020E4A3 File Offset: 0x0020C6A3
		// (set) Token: 0x0600E1F3 RID: 57843 RVA: 0x0020E4AB File Offset: 0x0020C6AB
		public bool IsInitialized { get; set; }

		// Token: 0x170026EB RID: 9963
		// (get) Token: 0x0600E1F4 RID: 57844 RVA: 0x0020E4B4 File Offset: 0x0020C6B4
		public GClass3709[] Trees
		{
			get
			{
				if (this.gclass3709_0 == null || this.gclass3709_0.Length == 0)
				{
					this.gclass3709_0 = GClass662<GClass664>.Instance.ItemTemplatesTree.Select(new Func<GClass3714, GClass3709>(GClass3709.CreateReferenceTree)).ToArray<GClass3709>();
				}
				return this.gclass3709_0;
			}
		}

		// Token: 0x170026EC RID: 9964
		// (get) Token: 0x0600E1F5 RID: 57845 RVA: 0x0020E4F3 File Offset: 0x0020C6F3
		public override string TypeKey
		{
			get
			{
				return "container";
			}
		}

		// Token: 0x0600E1F6 RID: 57846 RVA: 0x0059C9D4 File Offset: 0x0059ABD4
		public override void Interact(InteractionResult interactionResult)
		{
			LootableContainer.Class2681 @class = new LootableContainer.Class2681();
			@class.interactionResult = interactionResult;
			@class.lootableContainer_0 = this;
			this.StartBehaviourTimer(EFTHardSettings.Instance.DelayToOpenContainer, new Action(@class.method_0));
		}

		// Token: 0x0600E1F7 RID: 57847 RVA: 0x0020E4FA File Offset: 0x0020C6FA
		[ContextMenu("Save OPEN position")]
		public void method_4()
		{
			this.OpenPosition = base.transform.localPosition;
		}

		// Token: 0x0600E1F8 RID: 57848 RVA: 0x0020E50D File Offset: 0x0020C70D
		[ContextMenu("Save CLOSED position")]
		public void method_5()
		{
			this.ClosedPosition = base.transform.localPosition;
		}

		// Token: 0x170026ED RID: 9965
		// (get) Token: 0x0600E1F9 RID: 57849 RVA: 0x0020E520 File Offset: 0x0020C720
		// (set) Token: 0x0600E1FA RID: 57850 RVA: 0x0020E528 File Offset: 0x0020C728
		public new string Id
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x170026EE RID: 9966
		// (get) Token: 0x0600E1FB RID: 57851 RVA: 0x0020E531 File Offset: 0x0020C731
		public override Vector2 OpenSoundVolumeRange
		{
			get
			{
				return new Vector2(0.5f, 0.55f);
			}
		}

		// Token: 0x0600E1FC RID: 57852 RVA: 0x0059CA14 File Offset: 0x0059AC14
		public override WorldInteractiveObject.GStruct436 GetInteractionParameters(Vector3 yourPosition)
		{
			Vector3 interactionPosition = this.GetInteractionPosition(yourPosition);
			int animationId = 0;
			if (this.DoorState == EDoorState.Locked)
			{
				animationId = 29;
			}
			else if (this.DoorState == EDoorState.Shut)
			{
				animationId = (int)((this._openInteraction == EInteraction.None) ? EInteraction.ContainerOpenDefault : this._openInteraction);
			}
			else if (this.DoorState == EDoorState.Open)
			{
				animationId = (int)((this._closeInteraction == EInteraction.None) ? EInteraction.ContainerCloseDefault : this._closeInteraction);
			}
			return new WorldInteractiveObject.GStruct436
			{
				InteractionPosition = interactionPosition,
				Grip = this.GetClosestGrip(yourPosition),
				AnimationId = animationId,
				ViewTarget = this.GetViewDirection(yourPosition),
				Snap = ((this.DoorState & this.Snap) > EDoorState.None),
				InitialState = this.DoorState,
				RotationMode = WorldInteractiveObject.ERotationInterpolationMode.ViewTarget
			};
		}

		// Token: 0x0600E1FD RID: 57853 RVA: 0x0059CAD4 File Offset: 0x0059ACD4
		public LootPointParameters AsLootPointParameters()
		{
			return new LootPointParameters
			{
				Enabled = true,
				FilterInclusive = new string[]
				{
					this.Template
				},
				FilterExclusive = new string[0],
				FilterExtended = this.FilterExtended.ToArray(),
				ChanceModifier = this.ChanceModifier,
				Position = Vector3.zero,
				Rotation = Vector3.zero,
				IsContainer = true,
				IsAlwaysSpawn = (this.SpawnType == ELootableContainerSpawnType.CanBeEmpty || this.SpawnType == ELootableContainerSpawnType.AlwaysHasLoot),
				isAlwaysTrySpawnLoot = (this.SpawnType == ELootableContainerSpawnType.AlwaysHasLoot),
				IsStatic = true,
				useGravity = true,
				randomRotation = false,
				Id = this.Id,
				SpawnChance = this.SpawnChance,
				LootableContainersGroupId = this.LootableContainersGroupId
			};
		}

		// Token: 0x0600E1FE RID: 57854 RVA: 0x0059CBB8 File Offset: 0x0059ADB8
		public void Init(TraderControllerClass itemController)
		{
			this.IsInitialized = true;
			this.ItemOwner = itemController;
			this.ItemOwner.RootItem.Components.Add(new LockableLootContainerComponent(this.ItemOwner.RootItem, this));
			if (!this._isConverted)
			{
				this.SpawnType = (ELootableContainerSpawnType)(Convert.ToInt32(this.IsAlwaysSpawn) + Convert.ToInt32(this.IsAlwaysLootable));
			}
		}

		// Token: 0x0600E1FF RID: 57855 RVA: 0x0020E542 File Offset: 0x0020C742
		public override IEnumerator SmoothDoorOpenCoroutine(EDoorState state, bool isLocalInteraction, float speed = 1f)
		{
			LootableContainer.Class2682 @class = new LootableContainer.Class2682(0);
			@class.lootableContainer_0 = this;
			@class.state = state;
			@class.speed = speed;
			return @class;
		}

		// Token: 0x0600E200 RID: 57856 RVA: 0x0059CC20 File Offset: 0x0059AE20
		public override void ProcessOcclusion(BetterSource source, Vector3 position)
		{
			SpatialAudioSystem spatialAudioSystem;
			if (MonoBehaviourSingleton<SpatialAudioSystem>.Exist(out spatialAudioSystem))
			{
				EOcclusionTest soundOcclusionTest = base.GetSoundOcclusionTest(position);
				spatialAudioSystem.ProcessSourceOcclusion(source, soundOcclusionTest, base.GetSoundOcclusionOffset());
			}
		}

		// Token: 0x0400AAC6 RID: 43718
		[SerializeField]
		public TraderControllerClass ItemOwner;

		// Token: 0x0400AAC7 RID: 43719
		public string Template;

		// Token: 0x0400AAC8 RID: 43720
		public Vector3 ClosedPosition;

		// Token: 0x0400AAC9 RID: 43721
		public Vector3 OpenPosition;

		// Token: 0x0400AACA RID: 43722
		public string LootableContainersGroupId = string.Empty;

		// Token: 0x0400AACB RID: 43723
		[HideInInspector]
		public bool IsAlwaysLootable;

		// Token: 0x0400AACC RID: 43724
		[HideInInspector]
		public bool IsAlwaysSpawn;

		// Token: 0x0400AACD RID: 43725
		[HideInInspector]
		[SerializeField]
		private bool _isConverted;

		// Token: 0x0400AACE RID: 43726
		[FormerlySerializedAs("SpawnModifier")]
		public ELootableContainerSpawnType SpawnType;

		// Token: 0x0400AACF RID: 43727
		[Range(0f, 100f)]
		public byte SpawnChance = 100;

		// Token: 0x0400AAD0 RID: 43728
		[GAttribute9]
		public List<GameObject> GameObjectsToDestroy;

		// Token: 0x0400AAD1 RID: 43729
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400AAD2 RID: 43730
		private GClass3709[] gclass3709_0;

		// Token: 0x0400AAD3 RID: 43731
		[Header("Interactions")]
		[SerializeField]
		private EInteraction _openInteraction;

		// Token: 0x0400AAD4 RID: 43732
		[SerializeField]
		private EInteraction _closeInteraction;

		// Token: 0x0400AAD5 RID: 43733
		[Space(10f)]
		public float ChanceModifier;

		// Token: 0x0400AAD6 RID: 43734
		[GAttribute9]
		public List<LootableContainerParameters> FilterExtended;

		// Token: 0x02003353 RID: 13139
		[CompilerGenerated]
		[Serializable]
		public class Class2680
		{
			// Token: 0x060147CD RID: 83917 RVA: 0x00256824 File Offset: 0x00254A24
			public bool method_0(Keyframe k)
			{
				return k.value >= 1f;
			}

			// Token: 0x04011258 RID: 70232
			public static readonly LootableContainer.Class2680 class2680_0 = new LootableContainer.Class2680();

			// Token: 0x04011259 RID: 70233
			public static Func<Keyframe, bool> func_0;
		}

		// Token: 0x02003354 RID: 13140
		[CompilerGenerated]
		public class Class2681
		{
			// Token: 0x060147CF RID: 83919 RVA: 0x006F000C File Offset: 0x006EE20C
			public void method_0()
			{
				switch (this.interactionResult.InteractionType)
				{
				case EInteractionType.Open:
					if (this.lootableContainer_0.DoorState != EDoorState.Locked)
					{
						this.lootableContainer_0.Open();
						return;
					}
					break;
				case EInteractionType.Close:
					this.lootableContainer_0.Close();
					return;
				case EInteractionType.Unlock:
					if (((KeyInteractionResultClass)this.interactionResult).Succeed)
					{
						this.lootableContainer_0.Unlock();
						return;
					}
					break;
				case EInteractionType.Breach:
					break;
				case EInteractionType.Lock:
					this.lootableContainer_0.Lock();
					break;
				default:
					return;
				}
			}

			// Token: 0x0401125A RID: 70234
			public InteractionResult interactionResult;

			// Token: 0x0401125B RID: 70235
			public LootableContainer lootableContainer_0;
		}
	}
}

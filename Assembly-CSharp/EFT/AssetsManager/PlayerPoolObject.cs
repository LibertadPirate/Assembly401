using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using JetBrains.Annotations;
using RootMotion.FinalIK;
using UnityEngine;

namespace EFT.AssetsManager
{
	// Token: 0x020020E8 RID: 8424
	[DisallowMultipleComponent]
	public class PlayerPoolObject : AssetPoolObject
	{
		// Token: 0x06010762 RID: 67426 RVA: 0x0022B46E File Offset: 0x0022966E
		public override void OnCreatePoolRoleModel()
		{
			base.OnCreatePoolRoleModel();
			this.Animator = base.GetComponentInChildren<Animator>();
			this.SetupAnimator();
			this.JointSpawners = base.gameObject.GetComponentsInChildren<CharacterJointSpawner>();
			this.RigidbodySpawners = base.gameObject.GetComponentsInChildren<RigidbodySpawner>();
		}

		// Token: 0x06010763 RID: 67427 RVA: 0x0062D418 File Offset: 0x0062B618
		public static List<PlayerRigidbodySleepHierarchy> CreatePlayerRigidbodySleepHierarchy(RigidbodySpawner[] rigidbodySpawners)
		{
			List<PlayerRigidbodySleepHierarchy> list = new List<PlayerRigidbodySleepHierarchy>();
			foreach (RigidbodySpawner rigidbodySpawner in rigidbodySpawners)
			{
				BodyPartCollider component = rigidbodySpawner.GetComponent<BodyPartCollider>();
				PlayerRigidbodySleepHierarchy item = new PlayerRigidbodySleepHierarchy
				{
					BodyPart = component.BodyPartColliderType,
					RigidbodySpawner = rigidbodySpawner
				};
				list.Add(item);
			}
			PlayerPoolObject.smethod_3(list, EBodyPartColliderType.RibcageUp, EBodyPartColliderType.HeadCommon);
			PlayerPoolObject.smethod_3(list, EBodyPartColliderType.RibcageUp, EBodyPartColliderType.LeftUpperArm);
			PlayerPoolObject.smethod_3(list, EBodyPartColliderType.RibcageUp, EBodyPartColliderType.RightUpperArm);
			PlayerPoolObject.smethod_3(list, EBodyPartColliderType.Pelvis, EBodyPartColliderType.LeftThigh);
			PlayerPoolObject.smethod_3(list, EBodyPartColliderType.Pelvis, EBodyPartColliderType.RightThigh);
			PlayerPoolObject.smethod_3(list, EBodyPartColliderType.LeftUpperArm, EBodyPartColliderType.LeftForearm);
			PlayerPoolObject.smethod_3(list, EBodyPartColliderType.RightUpperArm, EBodyPartColliderType.RightForearm);
			PlayerPoolObject.smethod_3(list, EBodyPartColliderType.LeftThigh, EBodyPartColliderType.LeftCalf);
			PlayerPoolObject.smethod_3(list, EBodyPartColliderType.RightThigh, EBodyPartColliderType.RightCalf);
			return list;
		}

		// Token: 0x06010764 RID: 67428 RVA: 0x0062D4B8 File Offset: 0x0062B6B8
		public static void smethod_3(List<PlayerRigidbodySleepHierarchy> playerRigidbodySleepHierarchy, EBodyPartColliderType parent, EBodyPartColliderType child)
		{
			PlayerPoolObject.Class3527 @class = new PlayerPoolObject.Class3527();
			@class.parent = parent;
			@class.child = child;
			PlayerRigidbodySleepHierarchy parent2 = playerRigidbodySleepHierarchy.First(new Func<PlayerRigidbodySleepHierarchy, bool>(@class.method_0));
			playerRigidbodySleepHierarchy.First(new Func<PlayerRigidbodySleepHierarchy, bool>(@class.method_1)).Parent = parent2;
		}

		// Token: 0x06010765 RID: 67429 RVA: 0x0062D504 File Offset: 0x0062B704
		public override void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AssetPoolAbstractClass<TAssetPoolObject> assetsPoolParent)
		{
			base.OnCreatePoolObject<TAssetPoolObject>(assetsPoolParent);
			this.method_1();
			this.FullBodyBipedIk.enabled = false;
			this.HitReaction.enabled = false;
			LimbIK[] limbIks = this.LimbIks;
			for (int i = 0; i < limbIks.Length; i++)
			{
				limbIks[i].enabled = false;
			}
			foreach (Collider collider in this.Colliders)
			{
				collider.enabled = false;
			}
			if (this.CharacterControllerSpawner.CapsuleCollider != null)
			{
				this.CharacterControllerSpawner.CapsuleCollider.enabled = false;
			}
			this.PlayerRigidbodySleepHierarchy = PlayerPoolObject.CreatePlayerRigidbodySleepHierarchy(this.RigidbodySpawners);
		}

		// Token: 0x06010766 RID: 67430 RVA: 0x0062D5D0 File Offset: 0x0062B7D0
		public void method_1()
		{
			this.CharacterControllerSpawner = base.GetComponent<CharacterControllerSpawner>();
			this.PlayerOverlapManager = base.GetComponentInChildren<PlayerOverlapManager>();
			this.PlayerBones = base.GetComponentInChildren<PlayerBones>();
			this.GrounderFbbik = base.GetComponentInChildren<GrounderFBBIK>();
			this.FullBodyBipedIk = base.GetComponentInChildren<FullBodyBipedIK>();
			this.HitReaction = base.GetComponentInChildren<HitReaction>();
			this.LimbIks = base.GetComponentsInChildren<LimbIK>();
			this.AnimatorDefaultStateCache = base.GetComponentInChildren<AnimatorDefaultStateCache>();
			this.method_2();
		}

		// Token: 0x06010767 RID: 67431 RVA: 0x0062D644 File Offset: 0x0062B844
		public virtual void SetupAnimator()
		{
			ResourceKey player_DEFAULT_ANIMATOR_CONTROLLER = ResourceKeyManagerAbstractClass.PLAYER_DEFAULT_ANIMATOR_CONTROLLER;
			if (!BackendConfigAbstractClass.Config.UseBodyFastAnimator)
			{
				this.Animator.runtimeAnimatorController = Singleton<IEasyAssets>.Instance.GetAsset(player_DEFAULT_ANIMATOR_CONTROLLER);
			}
			this.Animator.keepAnimatorStateOnDisable = true;
			this.Animator.enabled = false;
		}

		// Token: 0x06010768 RID: 67432 RVA: 0x0022B4AA File Offset: 0x002296AA
		public override void OnGetFromPool()
		{
			base.OnGetFromPool();
			this.Animator.enabled = true;
		}

		// Token: 0x06010769 RID: 67433 RVA: 0x0062D694 File Offset: 0x0062B894
		public override void ReturnToPool()
		{
			base.ReturnToPool();
			this.FullBodyBipedIk.enabled = false;
			this.HitReaction.enabled = false;
			LimbIK[] limbIks = this.LimbIks;
			for (int i = 0; i < limbIks.Length; i++)
			{
				limbIks[i].enabled = false;
			}
			foreach (Collider collider in this.Colliders)
			{
				collider.enabled = false;
			}
			if (this.CharacterControllerSpawner.CapsuleCollider != null)
			{
				this.CharacterControllerSpawner.CapsuleCollider.enabled = false;
			}
			if (this.CharacterControllerSpawner.TriggerColliderSearcher != null)
			{
				this.CharacterControllerSpawner.TriggerColliderSearcher.IsEnabled = false;
			}
			if (this.AnimatorDefaultStateCache != null)
			{
				this.AnimatorDefaultStateCache.SetupDefaultParameter();
			}
			foreach (PlayerRigidbodySleepHierarchy playerRigidbodySleepHierarchy in this.PlayerRigidbodySleepHierarchy)
			{
				playerRigidbodySleepHierarchy.Reset();
			}
		}

		// Token: 0x0601076A RID: 67434 RVA: 0x0062D7C4 File Offset: 0x0062B9C4
		public void method_2()
		{
			CharacterJointSpawner[] jointSpawners = this.JointSpawners;
			for (int i = 0; i < jointSpawners.Length; i++)
			{
				jointSpawners[i].Create();
			}
			RigidbodySpawner[] rigidbodySpawners = this.RigidbodySpawners;
			for (int i = 0; i < rigidbodySpawners.Length; i++)
			{
				rigidbodySpawners[i].Create().isKinematic = true;
			}
		}

		// Token: 0x0400CAD2 RID: 51922
		public GrounderFBBIK GrounderFbbik;

		// Token: 0x0400CAD3 RID: 51923
		public FullBodyBipedIK FullBodyBipedIk;

		// Token: 0x0400CAD4 RID: 51924
		public HitReaction HitReaction;

		// Token: 0x0400CAD5 RID: 51925
		public LimbIK[] LimbIks;

		// Token: 0x0400CAD6 RID: 51926
		public Animator Animator;

		// Token: 0x0400CAD7 RID: 51927
		public CharacterControllerSpawner CharacterControllerSpawner;

		// Token: 0x0400CAD8 RID: 51928
		public PlayerBones PlayerBones;

		// Token: 0x0400CAD9 RID: 51929
		public PlayerOverlapManager PlayerOverlapManager;

		// Token: 0x0400CADA RID: 51930
		public AnimatorDefaultStateCache AnimatorDefaultStateCache;

		// Token: 0x0400CADB RID: 51931
		public RigidbodySpawner[] RigidbodySpawners;

		// Token: 0x0400CADC RID: 51932
		public CharacterJointSpawner[] JointSpawners;

		// Token: 0x0400CADD RID: 51933
		public List<PlayerRigidbodySleepHierarchy> PlayerRigidbodySleepHierarchy;

		// Token: 0x02003865 RID: 14437
		[CompilerGenerated]
		public class Class3527
		{
			// Token: 0x060157CF RID: 88015 RVA: 0x00261DB9 File Offset: 0x0025FFB9
			public bool method_0(PlayerRigidbodySleepHierarchy hierarchy)
			{
				return hierarchy.BodyPart == this.parent;
			}

			// Token: 0x060157D0 RID: 88016 RVA: 0x00261DC9 File Offset: 0x0025FFC9
			public bool method_1(PlayerRigidbodySleepHierarchy hierarchy)
			{
				return hierarchy.BodyPart == this.child;
			}

			// Token: 0x040123D1 RID: 74705
			public EBodyPartColliderType parent;

			// Token: 0x040123D2 RID: 74706
			public EBodyPartColliderType child;
		}
	}
}

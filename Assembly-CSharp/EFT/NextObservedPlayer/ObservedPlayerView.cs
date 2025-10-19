using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.AssetsManager;
using EFT.CameraControl;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Vaulting;
using EFT.WeaponMounting;
using JetBrains.Annotations;
using RootMotion.FinalIK;
using Systems.Effects;
using UnityEngine;

namespace EFT.NextObservedPlayer
{
	// Token: 0x020017B4 RID: 6068
	public class ObservedPlayerView : MonoBehaviour, IPlayer
	{
		// Token: 0x17001E9C RID: 7836
		// (get) Token: 0x0600C01F RID: 49183 RVA: 0x001F76D0 File Offset: 0x001F58D0
		// (set) Token: 0x0600C020 RID: 49184 RVA: 0x001F76D8 File Offset: 0x001F58D8
		public EPlayerSide Side { get; set; }

		// Token: 0x17001E9D RID: 7837
		// (get) Token: 0x0600C021 RID: 49185 RVA: 0x001F76E1 File Offset: 0x001F58E1
		// (set) Token: 0x0600C022 RID: 49186 RVA: 0x001F76E9 File Offset: 0x001F58E9
		public EPlayerBtrState BtrState { get; set; }

		// Token: 0x17001E9E RID: 7838
		// (get) Token: 0x0600C023 RID: 49187 RVA: 0x001F76F2 File Offset: 0x001F58F2
		// (set) Token: 0x0600C024 RID: 49188 RVA: 0x001F76FA File Offset: 0x001F58FA
		public int Id { get; set; }

		// Token: 0x17001E9F RID: 7839
		// (get) Token: 0x0600C025 RID: 49189 RVA: 0x001F7703 File Offset: 0x001F5903
		// (set) Token: 0x0600C026 RID: 49190 RVA: 0x001F770B File Offset: 0x001F590B
		public float WorldTime { get; set; }

		// Token: 0x17001EA0 RID: 7840
		// (get) Token: 0x0600C027 RID: 49191 RVA: 0x001F7714 File Offset: 0x001F5914
		// (set) Token: 0x0600C028 RID: 49192 RVA: 0x001F771C File Offset: 0x001F591C
		public string GroupId { get; set; }

		// Token: 0x17001EA1 RID: 7841
		// (get) Token: 0x0600C029 RID: 49193 RVA: 0x001F7725 File Offset: 0x001F5925
		// (set) Token: 0x0600C02A RID: 49194 RVA: 0x001F772D File Offset: 0x001F592D
		public string TeamId { get; set; }

		// Token: 0x17001EA2 RID: 7842
		// (get) Token: 0x0600C02B RID: 49195 RVA: 0x001F7736 File Offset: 0x001F5936
		public Vector3 LookDirection
		{
			get
			{
				return this.ObservedPlayerController.StateContext.LookDirection;
			}
		}

		// Token: 0x17001EA3 RID: 7843
		// (get) Token: 0x0600C02C RID: 49196 RVA: 0x001F7748 File Offset: 0x001F5948
		// (set) Token: 0x0600C02D RID: 49197 RVA: 0x001F775A File Offset: 0x001F595A
		public Vector3 Position
		{
			get
			{
				return this.PlayerBones.BodyTransform.position;
			}
			set
			{
				this.PlayerBones.BodyTransform.position = value;
			}
		}

		// Token: 0x17001EA4 RID: 7844
		// (get) Token: 0x0600C02E RID: 49198 RVA: 0x001F776D File Offset: 0x001F596D
		public BifacialTransform Transform
		{
			get
			{
				return this.PlayerBones.BodyTransform;
			}
		}

		// Token: 0x17001EA5 RID: 7845
		// (get) Token: 0x0600C02F RID: 49199 RVA: 0x001F777A File Offset: 0x001F597A
		public BifacialTransform WeaponRoot
		{
			get
			{
				return this.PlayerBones.WeaponRoot;
			}
		}

		// Token: 0x17001EA6 RID: 7846
		// (get) Token: 0x0600C030 RID: 49200 RVA: 0x001F7787 File Offset: 0x001F5987
		public IHealthController HealthController
		{
			get
			{
				return this.ObservedPlayerController.HealthController;
			}
		}

		// Token: 0x17001EA7 RID: 7847
		// (get) Token: 0x0600C031 RID: 49201 RVA: 0x001F7794 File Offset: 0x001F5994
		public Profile Profile
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001EA8 RID: 7848
		// (get) Token: 0x0600C032 RID: 49202 RVA: 0x001F7797 File Offset: 0x001F5997
		// (set) Token: 0x0600C033 RID: 49203 RVA: 0x001F779F File Offset: 0x001F599F
		public IAIData AIData { get; set; }

		// Token: 0x17001EA9 RID: 7849
		// (get) Token: 0x0600C034 RID: 49204 RVA: 0x001F77A8 File Offset: 0x001F59A8
		// (set) Token: 0x0600C035 RID: 49205 RVA: 0x001F77B0 File Offset: 0x001F59B0
		public bool UsedSimplifiedSkeleton { get; set; }

		// Token: 0x17001EAA RID: 7850
		// (get) Token: 0x0600C036 RID: 49206 RVA: 0x001F77B9 File Offset: 0x001F59B9
		// (set) Token: 0x0600C037 RID: 49207 RVA: 0x001F77C1 File Offset: 0x001F59C1
		public PlayerLoyaltyData Loyalty { get; set; }

		// Token: 0x17001EAB RID: 7851
		// (get) Token: 0x0600C038 RID: 49208 RVA: 0x001F77CA File Offset: 0x001F59CA
		// (set) Token: 0x0600C039 RID: 49209 RVA: 0x001F77D2 File Offset: 0x001F59D2
		public bool IsAI { get; set; }

		// Token: 0x17001EAC RID: 7852
		// (get) Token: 0x0600C03A RID: 49210 RVA: 0x001F77DB File Offset: 0x001F59DB
		public Dictionary<BodyPartType, EnemyPart> MainParts { get; }

		// Token: 0x17001EAD RID: 7853
		// (get) Token: 0x0600C03B RID: 49211 RVA: 0x001F77E3 File Offset: 0x001F59E3
		// (set) Token: 0x0600C03C RID: 49212 RVA: 0x001F77EB File Offset: 0x001F59EB
		public string ProfileId { get; set; }

		// Token: 0x17001EAE RID: 7854
		// (get) Token: 0x0600C03D RID: 49213 RVA: 0x001F77F4 File Offset: 0x001F59F4
		// (set) Token: 0x0600C03E RID: 49214 RVA: 0x001F77FC File Offset: 0x001F59FC
		public string NickName { get; set; }

		// Token: 0x17001EAF RID: 7855
		// (get) Token: 0x0600C03F RID: 49215 RVA: 0x001F7805 File Offset: 0x001F5A05
		// (set) Token: 0x0600C040 RID: 49216 RVA: 0x001F780D File Offset: 0x001F5A0D
		public string AccountId { get; set; }

		// Token: 0x17001EB0 RID: 7856
		// (get) Token: 0x0600C041 RID: 49217 RVA: 0x001F7816 File Offset: 0x001F5A16
		// (set) Token: 0x0600C042 RID: 49218 RVA: 0x001F781E File Offset: 0x001F5A1E
		public PlayerBones PlayerBones { get; set; }

		// Token: 0x17001EB1 RID: 7857
		// (get) Token: 0x0600C043 RID: 49219 RVA: 0x001F7827 File Offset: 0x001F5A27
		public bool IsYourPlayer
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001EB2 RID: 7858
		// (get) Token: 0x0600C044 RID: 49220 RVA: 0x001F782A File Offset: 0x001F5A2A
		public IAnimator ArmsAnimatorCommon
		{
			get
			{
				return this.GetArmsAnimatorCommon();
			}
		}

		// Token: 0x17001EB3 RID: 7859
		// (get) Token: 0x0600C045 RID: 49221 RVA: 0x001F7832 File Offset: 0x001F5A32
		public IAnimator BodyAnimatorCommon
		{
			get
			{
				return this.GetBodyAnimatorCommon();
			}
		}

		// Token: 0x17001EB4 RID: 7860
		// (get) Token: 0x0600C046 RID: 49222 RVA: 0x001F783A File Offset: 0x001F5A3A
		// (set) Token: 0x0600C047 RID: 49223 RVA: 0x001F7842 File Offset: 0x001F5A42
		public PlayerBody PlayerBody { get; set; }

		// Token: 0x17001EB5 RID: 7861
		// (get) Token: 0x0600C048 RID: 49224 RVA: 0x001F784B File Offset: 0x001F5A4B
		public bool IsVisible
		{
			get
			{
				return !(this.followerCullingObject_0 == null) && this.followerCullingObject_0.IsVisible && this.Boolean_0;
			}
		}

		// Token: 0x17001EB6 RID: 7862
		// (get) Token: 0x0600C049 RID: 49225 RVA: 0x001F7870 File Offset: 0x001F5A70
		// (set) Token: 0x0600C04A RID: 49226 RVA: 0x001F7878 File Offset: 0x001F5A78
		public ICharacterController CharacterController { get; set; }

		// Token: 0x17001EB7 RID: 7863
		// (get) Token: 0x0600C04B RID: 49227 RVA: 0x001F7881 File Offset: 0x001F5A81
		public byte ChannelIndex
		{
			get
			{
				return this.byte_0;
			}
		}

		// Token: 0x0600C04C RID: 49228 RVA: 0x001F7889 File Offset: 0x001F5A89
		public void OnDeserializeFromServer(byte channelId, IDataReader reader)
		{
		}

		// Token: 0x0600C04D RID: 49229 RVA: 0x001F788B File Offset: 0x001F5A8B
		public RadioTransmitterRecodableComponent FindRadioTransmitter()
		{
			return null;
		}

		// Token: 0x0600C04E RID: 49230 RVA: 0x001F788E File Offset: 0x001F5A8E
		public CultistAmuletItemClass FindCultistAmulet()
		{
			return null;
		}

		// Token: 0x0600C04F RID: 49231 RVA: 0x001F7891 File Offset: 0x001F5A91
		public bool HasMarkOfUnknown(out MarkOfUnknownItemClass markOfUnknown)
		{
			markOfUnknown = null;
			return false;
		}

		// Token: 0x0600C050 RID: 49232 RVA: 0x001F7897 File Offset: 0x001F5A97
		public IAnimator GetBodyAnimatorCommon()
		{
			return this.ianimator_1[0];
		}

		// Token: 0x0600C051 RID: 49233 RVA: 0x001F78A1 File Offset: 0x001F5AA1
		public IAnimator GetArmsAnimatorCommon()
		{
			return this.ianimator_1[1];
		}

		// Token: 0x0600C052 RID: 49234 RVA: 0x001F78AB File Offset: 0x001F5AAB
		public void SetArmsAnimatorCommon(IAnimator animator)
		{
			this.ianimator_1[1] = animator;
		}

		// Token: 0x17001EB8 RID: 7864
		// (get) Token: 0x0600C053 RID: 49235 RVA: 0x001F78B6 File Offset: 0x001F5AB6
		// (set) Token: 0x0600C054 RID: 49236 RVA: 0x001F78BE File Offset: 0x001F5ABE
		public FirearmsAnimator FirearmsAnimator { get; set; }

		// Token: 0x140002FD RID: 765
		// (add) Token: 0x0600C055 RID: 49237 RVA: 0x0053B030 File Offset: 0x00539230
		// (remove) Token: 0x0600C056 RID: 49238 RVA: 0x0053B068 File Offset: 0x00539268
		public event Action<IPlayer> OnIPlayerDeadOrUnspawn
		{
			[CompilerGenerated]
			add
			{
				Action<IPlayer> action = this.action_0;
				Action<IPlayer> action2;
				do
				{
					action2 = action;
					Action<IPlayer> value2 = (Action<IPlayer>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<IPlayer>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<IPlayer> action = this.action_0;
				Action<IPlayer> action2;
				do
				{
					action2 = action;
					Action<IPlayer> value2 = (Action<IPlayer>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<IPlayer>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17001EB9 RID: 7865
		// (get) Token: 0x0600C057 RID: 49239 RVA: 0x001F78C7 File Offset: 0x001F5AC7
		// (set) Token: 0x0600C058 RID: 49240 RVA: 0x001F78CF File Offset: 0x001F5ACF
		public bool IsInBufferZone { get; set; }

		// Token: 0x17001EBA RID: 7866
		// (get) Token: 0x0600C059 RID: 49241 RVA: 0x001F78D8 File Offset: 0x001F5AD8
		public bool StateIsSuitableForHandInput { get; }

		// Token: 0x0600C05A RID: 49242 RVA: 0x0053B0A0 File Offset: 0x005392A0
		public void SetInteractInHands(EInteraction interaction)
		{
			if (this.UsedSimplifiedSkeleton)
			{
				PlayerAnimator.EDoorInteractionIndex doorInteraction;
				switch (interaction)
				{
				case EInteraction.PushHingeLeft:
				case EInteraction.PushHingeRight:
				case EInteraction.DoorPushForward:
					doorInteraction = PlayerAnimator.EDoorInteractionIndex.Push;
					break;
				case EInteraction.PullHingeLeft:
				case EInteraction.DoorPullBackward:
					doorInteraction = PlayerAnimator.EDoorInteractionIndex.PullLeft;
					break;
				case EInteraction.PullHingeRight:
					doorInteraction = PlayerAnimator.EDoorInteractionIndex.PullRight;
					break;
				default:
					return;
				}
				this.PlayerAnimator.SetDoorInteraction(doorInteraction);
				this.PlayerAnimator.SetInteraction(true, true);
			}
			this.ObservedPlayerController.PlayerView.PlayerAnimator.AnimatedInteractions.SetInteraction(interaction);
		}

		// Token: 0x0600C05B RID: 49243 RVA: 0x001F78E0 File Offset: 0x001F5AE0
		public void PlantItemLocalOnly(Item item, string zone)
		{
		}

		// Token: 0x0600C05C RID: 49244 RVA: 0x001F78E2 File Offset: 0x001F5AE2
		public void UpdateInteractionCast()
		{
		}

		// Token: 0x0600C05D RID: 49245 RVA: 0x001F78E4 File Offset: 0x001F5AE4
		public void HandleFlareSuccessEvent(Vector3 position, AmmoTemplate ammoTemplate)
		{
		}

		// Token: 0x17001EBB RID: 7867
		// (get) Token: 0x0600C05E RID: 49246 RVA: 0x001F78E6 File Offset: 0x001F5AE6
		public Vector2 Rotation
		{
			get
			{
				return this.ObservedPlayerController.StateContext.Rotation;
			}
		}

		// Token: 0x0600C05F RID: 49247 RVA: 0x001F78F8 File Offset: 0x001F5AF8
		public Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight)
		{
			return this.ObservedPlayerController.StateContext.PlayerColliderPointOnCenterAxis(relativeHeight);
		}

		// Token: 0x17001EBC RID: 7868
		// (get) Token: 0x0600C060 RID: 49248 RVA: 0x001F790B File Offset: 0x001F5B0B
		public Vector3 Velocity
		{
			get
			{
				return this.ObservedPlayerController.StateContext.Velocity;
			}
		}

		// Token: 0x17001EBD RID: 7869
		// (get) Token: 0x0600C061 RID: 49249 RVA: 0x001F791D File Offset: 0x001F5B1D
		// (set) Token: 0x0600C062 RID: 49250 RVA: 0x001F7925 File Offset: 0x001F5B25
		public ObservedPlayerControllerClass ObservedPlayerController { get; set; }

		// Token: 0x17001EBE RID: 7870
		// (get) Token: 0x0600C063 RID: 49251 RVA: 0x001F792E File Offset: 0x001F5B2E
		public InventoryController InventoryController
		{
			get
			{
				return this.ObservedPlayerController.InventoryController;
			}
		}

		// Token: 0x17001EBF RID: 7871
		// (get) Token: 0x0600C064 RID: 49252 RVA: 0x001F793B File Offset: 0x001F5B3B
		public IPlayerSearchController SearchController { get; } = new AISearchControllerClass();

		// Token: 0x17001EC0 RID: 7872
		// (get) Token: 0x0600C065 RID: 49253 RVA: 0x001F7943 File Offset: 0x001F5B43
		public Vector3 PlayerColliderCenter
		{
			get
			{
				return this.Transform.TransformPoint(this.CharacterController.center);
			}
		}

		// Token: 0x17001EC1 RID: 7873
		// (get) Token: 0x0600C066 RID: 49254 RVA: 0x001F795B File Offset: 0x001F5B5B
		// (set) Token: 0x0600C067 RID: 49255 RVA: 0x001F7963 File Offset: 0x001F5B63
		public string Voice { get; set; }

		// Token: 0x17001EC2 RID: 7874
		// (get) Token: 0x0600C068 RID: 49256 RVA: 0x001F796C File Offset: 0x001F5B6C
		// (set) Token: 0x0600C069 RID: 49257 RVA: 0x001F7974 File Offset: 0x001F5B74
		public IAnimator BodyAnimator { get; set; }

		// Token: 0x17001EC3 RID: 7875
		// (get) Token: 0x0600C06A RID: 49258 RVA: 0x001F797D File Offset: 0x001F5B7D
		// (set) Token: 0x0600C06B RID: 49259 RVA: 0x001F7985 File Offset: 0x001F5B85
		public PlayerAnimator PlayerAnimator { get; set; }

		// Token: 0x17001EC4 RID: 7876
		// (get) Token: 0x0600C06C RID: 49260 RVA: 0x001F798E File Offset: 0x001F5B8E
		public Ray InteractionRay
		{
			get
			{
				return new Ray(this.transform_0.position, this.LookDirection);
			}
		}

		// Token: 0x17001EC5 RID: 7877
		// (get) Token: 0x0600C06D RID: 49261 RVA: 0x001F79A6 File Offset: 0x001F5BA6
		// (set) Token: 0x0600C06E RID: 49262 RVA: 0x001F79AE File Offset: 0x001F5BAE
		public Collider[] Colliders { get; set; }

		// Token: 0x17001EC6 RID: 7878
		// (get) Token: 0x0600C06F RID: 49263 RVA: 0x001F79B7 File Offset: 0x001F5BB7
		public HitReaction HitReaction
		{
			get
			{
				return this.hitReaction_0;
			}
		}

		// Token: 0x17001EC7 RID: 7879
		// (get) Token: 0x0600C070 RID: 49264 RVA: 0x001F79BF File Offset: 0x001F5BBF
		public GClass2954 BundleAnimationBones
		{
			get
			{
				return this.gclass2954_0;
			}
		}

		// Token: 0x17001EC8 RID: 7880
		// (get) Token: 0x0600C071 RID: 49265 RVA: 0x001F79C7 File Offset: 0x001F5BC7
		public Player.EUpdateMode ArmsUpdateMode
		{
			get
			{
				return Player.EUpdateMode.Auto;
			}
		}

		// Token: 0x17001EC9 RID: 7881
		// (get) Token: 0x0600C072 RID: 49266 RVA: 0x001F79CA File Offset: 0x001F5BCA
		public EUpdateQueue ArmsUpdateQueue
		{
			get
			{
				return EUpdateQueue.Update;
			}
		}

		// Token: 0x17001ECA RID: 7882
		// (get) Token: 0x0600C073 RID: 49267 RVA: 0x001F79CD File Offset: 0x001F5BCD
		// (set) Token: 0x0600C074 RID: 49268 RVA: 0x001F79D5 File Offset: 0x001F5BD5
		public ECameraType VisibleToCameraType { get; set; }

		// Token: 0x17001ECB RID: 7883
		// (get) Token: 0x0600C075 RID: 49269 RVA: 0x001F79DE File Offset: 0x001F5BDE
		// (set) Token: 0x0600C076 RID: 49270 RVA: 0x001F79E6 File Offset: 0x001F5BE6
		public bool IsVisibleToCamera { get; set; } = true;

		// Token: 0x17001ECC RID: 7884
		// (get) Token: 0x0600C077 RID: 49271 RVA: 0x001F79EF File Offset: 0x001F5BEF
		public bool IsInventoryOpened
		{
			get
			{
				return this.bool_6;
			}
		}

		// Token: 0x17001ECD RID: 7885
		// (get) Token: 0x0600C078 RID: 49272 RVA: 0x001F79F7 File Offset: 0x001F5BF7
		public bool IsInventoryOperation
		{
			get
			{
				return this.bool_7;
			}
		}

		// Token: 0x0600C079 RID: 49273 RVA: 0x0053B118 File Offset: 0x00539318
		public static TObservedPlayerView Create<TObservedPlayerView>(int playerId, GStruct330 message) where TObservedPlayerView : ObservedPlayerView
		{
			ResourceKey assetName = message.UseSimplifiedSkeleton ? ResourceKeyManagerAbstractClass.ZOMBIE_BUNDLE_NAME : ResourceKeyManagerAbstractClass.PLAYER_BUNDLE_NAME;
			GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreatePlayerObject(assetName);
			gameObject.transform.parent = null;
			gameObject.SetActive(true);
			gameObject.layer = LayerMask.NameToLayer("Player");
			TObservedPlayerView tobservedPlayerView = gameObject.AddComponent<TObservedPlayerView>();
			PlayerPoolObject component = gameObject.GetComponent<PlayerPoolObject>();
			Animator componentInChildren = gameObject.GetComponentInChildren<Animator>(true);
			PlayerOverlapManager playerOverlapManager = component.PlayerOverlapManager;
			if (playerOverlapManager != null)
			{
				playerOverlapManager.Off();
			}
			GClass3681 voice = Singleton<CustomizationSolverClass>.Instance.GetVoice(message.Customization[EBodyModelPart.Voice]);
			tobservedPlayerView.Id = playerId;
			component.RegisteredComponentsToClean.Add(tobservedPlayerView);
			tobservedPlayerView.fullBodyBipedIK_0 = component.FullBodyBipedIk;
			tobservedPlayerView.fullBodyBipedIK_0.enabled = false;
			tobservedPlayerView.fullBodyBipedIK_0.solver.Quick = true;
			tobservedPlayerView.PlayerBones = component.PlayerBones;
			tobservedPlayerView.PlayerBones.Player = null;
			tobservedPlayerView.PlayerBody = tobservedPlayerView.PlayerBones.AnimatedTransform.Original.gameObject.GetComponent<PlayerBody>();
			tobservedPlayerView.Side = message.Side;
			tobservedPlayerView.GroupId = message.GroupID;
			tobservedPlayerView.TeamId = message.TeamID;
			tobservedPlayerView.IsAI = message.IsAI;
			tobservedPlayerView.NickName = message.NickName;
			tobservedPlayerView.ProfileId = message.ProfileID;
			tobservedPlayerView.AccountId = message.AccountId;
			tobservedPlayerView.Voice = voice.Name;
			tobservedPlayerView.AIData = new GClass591();
			tobservedPlayerView.UsedSimplifiedSkeleton = message.UseSimplifiedSkeleton;
			tobservedPlayerView.Physical = new BasePhysicalClass();
			tobservedPlayerView.Physical.Init(tobservedPlayerView);
			List<Collider> list = new List<Collider>();
			foreach (Collider collider in component.Colliders)
			{
				if (!playerOverlapManager.IsHeadCollider(collider) && !(playerOverlapManager.CameraCollider == collider))
				{
					list.Add(collider);
				}
			}
			tobservedPlayerView.Colliders = list.ToArray();
			Collider[] colliders = tobservedPlayerView.Colliders;
			for (int i = 0; i < colliders.Length; i++)
			{
				colliders[i].enabled = false;
			}
			tobservedPlayerView.Transform.Original.position = message.BodyPosition;
			ICharacterController characterController = component.CharacterControllerSpawner.Spawn(BackendConfigAbstractClass.Config.CharacterController.ObservedPlayerMode, tobservedPlayerView, tobservedPlayerView.gameObject, false, true);
			tobservedPlayerView.CharacterController = characterController;
			tobservedPlayerView.method_5(componentInChildren);
			if (!message.UseSimplifiedSkeleton)
			{
				tobservedPlayerView.method_6(message.WildSpawnType);
			}
			tobservedPlayerView.method_3();
			tobservedPlayerView.gclass2954_0 = new GClass2954(tobservedPlayerView.PlayerBones, tobservedPlayerView.GetBodyAnimatorCommon(), tobservedPlayerView);
			tobservedPlayerView.hitReaction_0 = component.HitReaction;
			tobservedPlayerView.HitReaction.enabled = true;
			tobservedPlayerView.transform_0 = tobservedPlayerView.PlayerBones.LootRaycastOrigin;
			tobservedPlayerView.method_15();
			return tobservedPlayerView;
		}

		// Token: 0x0600C07A RID: 49274 RVA: 0x001F79FF File Offset: 0x001F5BFF
		public virtual void Initialization(GStruct330 message)
		{
		}

		// Token: 0x0600C07B RID: 49275 RVA: 0x001F7A01 File Offset: 0x001F5C01
		public void SetController(ObservedPlayerControllerClass controller)
		{
			this.ObservedPlayerController = controller;
		}

		// Token: 0x0600C07C RID: 49276 RVA: 0x0053B4C8 File Offset: 0x005396C8
		[UsedImplicitly]
		public void LateUpdate()
		{
			if (!this.ObservedPlayerController.Culling.IsVisible || !this.HealthController.IsAlive)
			{
				return;
			}
			float num = CameraClass.Instance.Distance(this.Transform.position);
			this.bool_5 = ((this.IsVisible && num <= EFTHardSettings.Instance.CULL_GROUNDER) || this.gclass2954_0.StationaryWeapon != null);
			if (this.bool_5 && !this.UsedSimplifiedSkeleton)
			{
				this.method_0(num);
				this.gclass2954_0.ManualUpdate(3);
				this.gclass2954_0.PropUpdate();
				this.gclass2954_0.MouseLook();
			}
			else
			{
				if (!Mathf.Approximately(this.PlayerBones.AnimatedTransform.localPosition.y, 0f))
				{
					this.PlayerBones.AnimatedTransform.localPosition = new Vector3(this.PlayerBones.AnimatedTransform.localPosition.x, 0f, this.PlayerBones.AnimatedTransform.localPosition.z);
				}
				this.gclass2954_0.PropUpdate();
				this.gclass2954_0.MouseLook();
				Transform child = this.PlayerBones.Weapon_Root_Anim.GetChild(0);
				child.localPosition = Vector3.zero;
				child.localRotation = Quaternion.identity;
			}
			this.PlayerAnimator.EventsDispatcher.EmitEvents();
			if (num > EFTHardSettings.Instance.AnimatorCullDistance)
			{
				this.BodyAnimatorCommon.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
				this.ArmsAnimatorCommon.cullingMode = ((this.ObservedPlayerController.HandsController.CurrentHandsControllerType == EHandsControllerType.Empty || this.ObservedPlayerController.HandsController.CurrentHandsControllerType == EHandsControllerType.Knife || this.ObservedPlayerController.HandsController.CurrentHandsControllerType == EHandsControllerType.UsableItem) ? AnimatorCullingMode.AlwaysAnimate : AnimatorCullingMode.CullUpdateTransforms);
				return;
			}
			this.BodyAnimatorCommon.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			this.ArmsAnimatorCommon.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		}

		// Token: 0x0600C07D RID: 49277 RVA: 0x001F7A0A File Offset: 0x001F5C0A
		public void UpdateWeaponRoot()
		{
			this.gclass2954_0.ShiftWeaponRoot();
		}

		// Token: 0x0600C07E RID: 49278 RVA: 0x001F7A17 File Offset: 0x001F5C17
		public void SetWeaponRoot(Transform targetTransform)
		{
			this.gclass2954_0.ShiftWeaponRoot(targetTransform);
		}

		// Token: 0x0600C07F RID: 49279 RVA: 0x0053B6AC File Offset: 0x005398AC
		public void method_0(float distance)
		{
			this.fullBodyBipedIK_0.solver.iterations = (int)Mathf.Clamp(15f / distance, 0f, 2f);
			if (!this.fullBodyBipedIK_0.solver.Quick && Time.time > this.float_1)
			{
				this.fullBodyBipedIK_0.solver.Quick = true;
			}
			if (!this.fullBodyBipedIK_0.solver.Quick || Time.frameCount % 3 == 0)
			{
				this.fullBodyBipedIK_0.solver.Update();
			}
		}

		// Token: 0x0600C080 RID: 49280 RVA: 0x0053B73C File Offset: 0x0053993C
		public void Execute(ICommandMessage command)
		{
			CommandMessageType type = command.Type;
			if (type <= CommandMessageType.ArmorChangedInfo)
			{
				if (type == CommandMessageType.ShotFirearm)
				{
					GClass2835 gclass = command as GClass2835;
					this.OnMakingShot(this.ObservedPlayerController.HandsController.Weapon, gclass.ShotPosition);
					return;
				}
				if (type == CommandMessageType.FlareShotFirearm)
				{
					GClass2811 gclass2 = command as GClass2811;
					this.OnMakingShot(this.ObservedPlayerController.HandsController.Weapon, gclass2.ShotPosition);
					return;
				}
				if (type != CommandMessageType.ArmorChangedInfo)
				{
					return;
				}
				this.method_2(command as GClass2800);
				return;
			}
			else
			{
				if (type == CommandMessageType.ArmorDurabilityChanged)
				{
					this.method_1(command as GClass2799);
					return;
				}
				if (type != CommandMessageType.SetStationaryWeapon)
				{
					switch (type)
					{
					case CommandMessageType.SetLeftStance:
						this.method_7(command as GClass2831);
						return;
					case CommandMessageType.SetVoiceMuffledStatus:
					case CommandMessageType.SetUnderRoofStatus:
					case CommandMessageType.ToggleBipod:
					case CommandMessageType.TripwireSoundInteraction:
					case CommandMessageType.ZombieMeleeAttack:
						break;
					case CommandMessageType.Vaulting:
						this.method_8(command as GClass2848);
						return;
					case CommandMessageType.Interaction:
						this.method_9(command as GClass2818);
						return;
					case CommandMessageType.InventoryInteraction:
						this.method_10(command as GClass2819);
						return;
					case CommandMessageType.Mounting:
						this.SetMounting(command as GClass2823);
						return;
					case CommandMessageType.ZombieAlert:
						this.method_13(command as GClass2850);
						return;
					case CommandMessageType.ZombieLost:
						this.method_12();
						return;
					case CommandMessageType.ZombieSetTurnDelta:
						this.method_14(command as GClass2852);
						return;
					case CommandMessageType.LaunchRocket:
					{
						GClass2827 gclass3 = command as GClass2827;
						this.OnMakingShot(this.ObservedPlayerController.HandsController.Weapon, gclass3.ShotPosition);
						return;
					}
					case CommandMessageType.LeftHandInfo:
						this.SetLefthandInfo(command as GClass2820);
						break;
					default:
						return;
					}
					return;
				}
				this.method_11(command as GClass2832);
				return;
			}
		}

		// Token: 0x0600C081 RID: 49281 RVA: 0x001F7A25 File Offset: 0x001F5C25
		public void method_1(GClass2799 command)
		{
			this.PlayerBones.SetArmorPlateCollidersState(command.ArmorPlateColliderMask);
		}

		// Token: 0x0600C082 RID: 49282 RVA: 0x001F7A38 File Offset: 0x001F5C38
		public void method_2(GClass2800 command)
		{
			this.PlayerBones.SetArmorPlateCollidersState(command.ArmorPlateColliderMask);
		}

		// Token: 0x0600C083 RID: 49283 RVA: 0x001F7A4B File Offset: 0x001F5C4B
		public GStruct156<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true)
		{
			return this.InventoryController.FindItemById(itemId, checkDistance, checkOwnership);
		}

		// Token: 0x0600C084 RID: 49284 RVA: 0x0053B8BC File Offset: 0x00539ABC
		public void OnMakingShot(IWeapon weapon, Vector3 shotPosition)
		{
			if (weapon != null && this.bool_5)
			{
				this.float_1 = Time.time + 0.6f;
				this.fullBodyBipedIK_0.solver.Quick = false;
				Vector3 vector = this.WeaponRoot.position - shotPosition;
				float d = Mathf.Sqrt(weapon.TotalWeight) * weapon.RecoilForceBack / 2400f;
				vector *= d;
				foreach (HitReaction.HitPoint hitPoint in this.HitReaction.Recoil)
				{
					hitPoint.Hit(vector, this.WeaponRoot.position);
				}
				return;
			}
		}

		// Token: 0x0600C085 RID: 49285 RVA: 0x001F7A5B File Offset: 0x001F5C5B
		public void ApplyDeath()
		{
			this.CharacterController.isEnabled = false;
			Action<IPlayer> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this);
		}

		// Token: 0x0600C086 RID: 49286 RVA: 0x0053B988 File Offset: 0x00539B88
		public void method_3()
		{
			BodyPartCollider[] componentsInChildren = base.GetComponentsInChildren<BodyPartCollider>();
			ArmorPlateCollider[] componentsInChildren2 = base.GetComponentsInChildren<ArmorPlateCollider>(true);
			foreach (BodyPartCollider bodyPartCollider in componentsInChildren)
			{
				this.method_4(bodyPartCollider, false);
			}
			foreach (ArmorPlateCollider bodyPartCollider2 in componentsInChildren2)
			{
				this.method_4(bodyPartCollider2, true);
			}
		}

		// Token: 0x0600C087 RID: 49287 RVA: 0x0053B9E0 File Offset: 0x00539BE0
		public void method_4(BodyPartCollider bodyPartCollider, bool includeChild)
		{
			bodyPartCollider.SetUpPlayer(this);
			bodyPartCollider.PlayerProfileID = this.ProfileId;
			bodyPartCollider.gameObject.layer = LayerMaskClass.HitColliderLayer;
			if (!includeChild)
			{
				return;
			}
			foreach (object obj in bodyPartCollider.transform)
			{
				((Transform)obj).gameObject.layer = LayerMaskClass.HitColliderLayer;
			}
		}

		// Token: 0x0600C088 RID: 49288 RVA: 0x0053BA68 File Offset: 0x00539C68
		public void method_5(Animator animator)
		{
			this.ianimator_1 = new IAnimator[2];
			this.ianimator_1[0] = GClass1445.CreateAnimator(animator);
			this.ianimator_1[0].cullingMode = AnimatorCullingMode.AlwaysAnimate;
			this.ianimator_1[0].updateMode = AnimatorUpdateMode.Normal;
			this.BodyAnimator = this.ianimator_1[0];
			this.PlayerAnimator = new PlayerAnimator(new Func<IAnimator>(this.GetBodyAnimatorCommon));
		}

		// Token: 0x0600C089 RID: 49289 RVA: 0x0053BAD0 File Offset: 0x00539CD0
		public void method_6(WildSpawnType role)
		{
			this.PlayerAnimator.SetLayerWeight(17, 0f);
			this.PlayerAnimator.SetLayerWeight(19, 0f);
			if (this.IsAI)
			{
				this.PlayerAnimator.SetLayerWeight(15, 0f);
			}
			if (this.Side != EPlayerSide.Savage)
			{
				return;
			}
			if (role == WildSpawnType.bossBoar)
			{
				this.ianimator_1[0].runtimeAnimatorController = Singleton<IEasyAssets>.Instance.GetAsset(ResourceKeyManagerAbstractClass.BOSS_KABAN_ANIMATOR_CONTROLLER);
				this.PlayerAnimator.SetLayerWeight(17, 1f);
				return;
			}
		}

		// Token: 0x0600C08A RID: 49290 RVA: 0x0053BB5C File Offset: 0x00539D5C
		public void ReactionOnShot(DamageInfoStruct shot, EBodyPart bodyPart)
		{
			Vector3 normalized = shot.Direction.normalized;
			if (this.UsedSimplifiedSkeleton)
			{
				normalized.y = 0f;
				normalized = normalized.normalized;
				Vector3 vector = this.Transform.rotation * normalized;
				this.PlayerAnimator.SetHit((int)bodyPart, -vector.z, -vector.x);
			}
			else
			{
				this.float_1 = Time.time + 0.6f;
				this.fullBodyBipedIK_0.solver.Quick = false;
				BodyPartCollider bodyPartCollider = shot.HittedBallisticCollider as BodyPartCollider;
				if (bodyPartCollider != null)
				{
					Vector3 force = normalized / 2.4f;
					this.hitReaction_0.Hit(bodyPartCollider.BodyPartColliderType, bodyPartCollider.BodyPartType, force, shot.HitPoint, false);
				}
				KnifeItemClass knifeItemClass = shot.Weapon as KnifeItemClass;
				if (knifeItemClass != null)
				{
					KnifeComponent itemComponent = knifeItemClass.GetItemComponent<KnifeComponent>();
					Vector3 normalized2 = (shot.Player.iPlayer.Transform.position - this.Transform.position).normalized;
					Vector3 lhs = Vector3.Cross(normalized2, Vector3.up);
					float y = normalized.y;
					float num = Vector3.Dot(lhs, normalized);
					float num2 = 1f - Mathf.Abs(Vector3.Dot(normalized2, normalized));
					num2 = ((bodyPart == EBodyPart.Head) ? num2 : Mathf.Sqrt(num2));
					this.ObservedPlayerController.StateContext.AddForceReact(new Vector2(-y, -num).normalized * (itemComponent.Template.AppliedTrunkRotation.Random(false) * num2));
					this.ObservedPlayerController.HandsController.WeaponHitReaction(new Vector3(-y, num, 0f).normalized, num2, 1f, itemComponent.Template.AppliedHeadRotation.Random(false));
				}
			}
			if (Singleton<Effects>.Instantiated)
			{
				this.list_0.Clear();
				this.PlayerBody.GetBodyRenderersNonAlloc(this.list_0);
				Singleton<Effects>.Instance.EffectsCommutator.PlayerMeshesHit(this.list_0, shot.HitPoint, -shot.HitNormal);
			}
		}

		// Token: 0x0600C08B RID: 49291 RVA: 0x0053BD74 File Offset: 0x00539F74
		public void Dispose()
		{
			this.method_16();
			if (Singleton<GameWorld>.Instantiated)
			{
				Singleton<GameWorld>.Instance.UnregisterPlayer(this);
			}
			if (this.PlayerBody != null)
			{
				this.PlayerBody.Dispose();
				this.PlayerBody = null;
			}
			this.gclass2954_0.Dispose();
			Action<IPlayer> action = this.action_0;
			if (action != null)
			{
				action(this);
			}
			AssetPoolObject.ReturnToPool(base.gameObject, true);
		}

		// Token: 0x0600C08C RID: 49292 RVA: 0x001F7A7A File Offset: 0x001F5C7A
		public void method_7(GClass2831 setLeftStanceCommandMessage)
		{
			this.BundleAnimationBones.LeftStanceController.SetLeftStanceForce(setLeftStanceCommandMessage.SetLeftStance);
		}

		// Token: 0x0600C08D RID: 49293 RVA: 0x0053BDE4 File Offset: 0x00539FE4
		public void method_8(GClass2848 vaultingCommandMessage)
		{
			EVaultingStrategy vaultingStrategy = vaultingCommandMessage.VaultingStrategy;
			if (vaultingStrategy != EVaultingStrategy.Vault)
			{
				if (vaultingStrategy != EVaultingStrategy.Climb)
				{
					return;
				}
				this.PlayerAnimator.SetDoClimb(true);
			}
			else
			{
				this.PlayerAnimator.SetDoVault(true);
			}
			this.ObservedPlayerController.MovementController.ObservedVaultingParameters.MaxWeightPointPosition = vaultingCommandMessage.VaultingPoint;
			this.ObservedPlayerController.MovementController.ObservedVaultingParameters.VaultingHeight = vaultingCommandMessage.VaultingHeight;
			this.ObservedPlayerController.MovementController.ObservedVaultingParameters.VaultingLength = vaultingCommandMessage.VaultingLength;
			this.ObservedPlayerController.MovementController.ObservedVaultingParameters.VaultingSpeed = vaultingCommandMessage.VaultingSpeed;
			this.ObservedPlayerController.MovementController.ObservedVaultingParameters.AbsoluteForwardVelocity = vaultingCommandMessage.AbsoluteForwardVelocity;
			this.ObservedPlayerController.MovementController.ObservedVaultingParameters.BehindObstacleRatio = vaultingCommandMessage.BehindObstacleRatio;
			this.PlayerAnimator.SetVaultingSpeed(vaultingCommandMessage.VaultingSpeed);
			this.PlayerAnimator.SetVaultingHeight(vaultingCommandMessage.VaultingHeight);
			this.PlayerAnimator.SetVaultingLength(vaultingCommandMessage.VaultingLength);
			this.PlayerAnimator.SetBehindObstacleRatio(vaultingCommandMessage.BehindObstacleRatio);
			this.PlayerAnimator.SetAbsoluteForwardVelocity(vaultingCommandMessage.AbsoluteForwardVelocity);
		}

		// Token: 0x0600C08E RID: 49294 RVA: 0x001F7A92 File Offset: 0x001F5C92
		public void method_9(GClass2818 message)
		{
			this.SetInteractInHands(message.Interaction);
		}

		// Token: 0x0600C08F RID: 49295 RVA: 0x0053BF14 File Offset: 0x0053A114
		public void method_10(GClass2819 message)
		{
			this.bool_6 = message.Inventory;
			this.bool_7 = message.IsOperation;
			this.ObservedPlayerController.PlayerView.PlayerAnimator.SetInventory(message.Inventory);
			this.ObservedPlayerController.PlayerView.PlayerAnimator.SetInventoryOperation(message.IsOperation);
		}

		// Token: 0x0600C090 RID: 49296 RVA: 0x0053BF70 File Offset: 0x0053A170
		public void SetMounting(GClass2823 message)
		{
			switch (message.Command)
			{
			case MountingPacketStruct.EMountingCommand.Enter:
			{
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.MountingDirection = (EMountSideDirection)message.MountingDirection;
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.IsInMountedState = message.IsMounted;
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.MountingPoint = message.MountingPoint;
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.MountingStartTransitionTime = Time.time;
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.MountingTransitionTime = Time.time + message.TransitionTime;
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.CurrentMountingPointVerticalOffset = message.CurrentMountingPointVerticalOffset;
				this.ObservedPlayerController.HandsController.BundleAnimationBones.ProceduralWeaponAnimation.SetMountingData(message.IsMounted, this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.MountingDirection > EMountSideDirection.Forward);
				this.ObservedPlayerController.HandsController.SetMountingState(true);
				if (this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.CurrentPose == EPlayerPose.Prone)
				{
					this.ObservedPlayerController.PlayerView.PlayerAnimator.SetProneBipodMount(true);
				}
				Action<float> onEnterMountedState = this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.OnEnterMountedState;
				if (onEnterMountedState != null)
				{
					onEnterMountedState(message.TransitionTime);
				}
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.IsExitingMountedState = false;
				return;
			}
			case MountingPacketStruct.EMountingCommand.Exit:
			{
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.IsInMountedState = message.IsMounted;
				this.ObservedPlayerController.HandsController.SetMountingState(false);
				this.ObservedPlayerController.PlayerView.PlayerAnimator.SetProneBipodMount(false);
				this.ObservedPlayerController.HandsController.BundleAnimationBones.ProceduralWeaponAnimation.SetMountingData(false, false);
				Action<float> onExitMountedState = this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.OnExitMountedState;
				if (onExitMountedState != null)
				{
					onExitMountedState(0f);
				}
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.IsExitingMountedState = false;
				return;
			}
			case MountingPacketStruct.EMountingCommand.Update:
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.CurrentMountingPointVerticalOffset = message.CurrentMountingPointVerticalOffset;
				return;
			case MountingPacketStruct.EMountingCommand.StartLeaving:
			{
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.MountingStartTransitionTime = Time.time;
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.MountingTransitionTime = Time.time + Singleton<BackendConfigSettingsClass>.Instance.MountingSettings.MovementSettings.ExitTime;
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.IsExitingMountedState = true;
				Action<float> onExitMountedState2 = this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.OnExitMountedState;
				if (onExitMountedState2 == null)
				{
					return;
				}
				onExitMountedState2(Singleton<BackendConfigSettingsClass>.Instance.MountingSettings.MovementSettings.ExitTime);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x0600C091 RID: 49297 RVA: 0x0053C240 File Offset: 0x0053A440
		public void SetLefthandInfo(GClass2820 message)
		{
			if (message.Remove)
			{
				this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.LeftHandController.RemoveItem(message.RemoveSpeed);
				return;
			}
			Item item = message.Item.Deserialize(null);
			this.ObservedPlayerController.MovementController.ObservedPlayerStateContext.LeftHandController.ToggleHand(item);
		}

		// Token: 0x0600C092 RID: 49298 RVA: 0x001F7AA0 File Offset: 0x001F5CA0
		public void method_11(GClass2832 setStationaryWeaponCommandMessage)
		{
			this.BundleAnimationBones.SetStationaryWeapon(setStationaryWeaponCommandMessage);
		}

		// Token: 0x0600C093 RID: 49299 RVA: 0x001F7AAE File Offset: 0x001F5CAE
		public void method_12()
		{
			this.PlayerAnimator.TriggerIsLost();
		}

		// Token: 0x0600C094 RID: 49300 RVA: 0x001F7ABB File Offset: 0x001F5CBB
		public void method_13(GClass2850 command)
		{
			this.PlayerAnimator.SetAlert(command.AlertFactor >= 1f);
			this.PlayerAnimator.SetAlertFloat(command.AlertFactor);
		}

		// Token: 0x0600C095 RID: 49301 RVA: 0x001F7AE9 File Offset: 0x001F5CE9
		public void method_14(GClass2852 command)
		{
			this.PlayerAnimator.SetTurnDeltaAngle(command.TurnDeltaAngle);
		}

		// Token: 0x17001ECE RID: 7886
		// (get) Token: 0x0600C096 RID: 49302 RVA: 0x0053C2A0 File Offset: 0x0053A4A0
		public bool Boolean_0
		{
			get
			{
				if (this.list_1.Count <= 0)
				{
					return true;
				}
				using (List<DisablerCullingObject>.Enumerator enumerator = this.list_1.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.HasEntered)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x0600C097 RID: 49303 RVA: 0x0053C30C File Offset: 0x0053A50C
		public void method_15()
		{
			this.followerCullingObject_0 = base.gameObject.GetOrAddComponent<FollowerCullingObject>();
			this.followerCullingObject_0.enabled = true;
			this.followerCullingObject_0.CullByDistanceOnly = false;
			this.followerCullingObject_0.Init(new Func<Transform>(this.method_17));
			this.followerCullingObject_0.SetParams(EFTHardSettings.Instance.CULLING_PLAYER_SPHERE_RADIUS, EFTHardSettings.Instance.CULLING_PLAYER_SPHERE_SHIFT, EFTHardSettings.Instance.CULLING_PLAYER_DISTANCE);
		}

		// Token: 0x0600C098 RID: 49304 RVA: 0x001F7AFC File Offset: 0x001F5CFC
		public void method_16()
		{
			if (this.followerCullingObject_0 == null)
			{
				return;
			}
			this.followerCullingObject_0.enabled = false;
		}

		// Token: 0x0600C099 RID: 49305 RVA: 0x001F7B19 File Offset: 0x001F5D19
		public void SetAutocullVisibility(bool value)
		{
			this.followerCullingObject_0.SetAutocullVisibility(value);
			this.followerCullingObject_0.SetVisibility(value);
		}

		// Token: 0x0600C09B RID: 49307 RVA: 0x001F7B6C File Offset: 0x001F5D6C
		[CompilerGenerated]
		public Transform method_17()
		{
			return this.PlayerBones.BodyTransform.Original;
		}

		// Token: 0x040098C3 RID: 39107
		[CompilerGenerated]
		private EPlayerSide eplayerSide_0;

		// Token: 0x040098C4 RID: 39108
		[CompilerGenerated]
		private EPlayerBtrState eplayerBtrState_0;

		// Token: 0x040098C5 RID: 39109
		[CompilerGenerated]
		private int int_0;

		// Token: 0x040098C6 RID: 39110
		[CompilerGenerated]
		private float float_0;

		// Token: 0x040098C7 RID: 39111
		[CompilerGenerated]
		private string string_0;

		// Token: 0x040098C8 RID: 39112
		[CompilerGenerated]
		private string string_1;

		// Token: 0x040098C9 RID: 39113
		[CompilerGenerated]
		private IAIData iaidata_0;

		// Token: 0x040098CA RID: 39114
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x040098CB RID: 39115
		[CompilerGenerated]
		private PlayerLoyaltyData playerLoyaltyData_0;

		// Token: 0x040098CC RID: 39116
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x040098CD RID: 39117
		[CompilerGenerated]
		private readonly Dictionary<BodyPartType, EnemyPart> dictionary_0;

		// Token: 0x040098CE RID: 39118
		[CompilerGenerated]
		private string string_2;

		// Token: 0x040098CF RID: 39119
		[CompilerGenerated]
		private string string_3;

		// Token: 0x040098D0 RID: 39120
		[CompilerGenerated]
		private string string_4;

		// Token: 0x040098D1 RID: 39121
		[CompilerGenerated]
		private PlayerBones playerBones_0;

		// Token: 0x040098D2 RID: 39122
		[CompilerGenerated]
		private PlayerBody playerBody_0;

		// Token: 0x040098D3 RID: 39123
		[CompilerGenerated]
		private ICharacterController icharacterController_0;

		// Token: 0x040098D4 RID: 39124
		[CompilerGenerated]
		private FirearmsAnimator firearmsAnimator_0;

		// Token: 0x040098D5 RID: 39125
		[CompilerGenerated]
		private Action<IPlayer> action_0;

		// Token: 0x040098D6 RID: 39126
		[CompilerGenerated]
		private bool bool_2;

		// Token: 0x040098D7 RID: 39127
		[CompilerGenerated]
		private readonly bool bool_3;

		// Token: 0x040098D8 RID: 39128
		[CompilerGenerated]
		private ObservedPlayerControllerClass observedPlayerControllerClass;

		// Token: 0x040098D9 RID: 39129
		[CompilerGenerated]
		private readonly IPlayerSearchController iplayerSearchController_0;

		// Token: 0x040098DA RID: 39130
		[CompilerGenerated]
		private string string_5;

		// Token: 0x040098DB RID: 39131
		[CompilerGenerated]
		private IAnimator ianimator_0;

		// Token: 0x040098DC RID: 39132
		[CompilerGenerated]
		private PlayerAnimator playerAnimator_0;

		// Token: 0x040098DD RID: 39133
		[CompilerGenerated]
		private Collider[] collider_0;

		// Token: 0x040098DE RID: 39134
		[CompilerGenerated]
		private ECameraType ecameraType_0;

		// Token: 0x040098DF RID: 39135
		[CompilerGenerated]
		private bool bool_4;

		// Token: 0x040098E0 RID: 39136
		private Transform transform_0;

		// Token: 0x040098E1 RID: 39137
		private byte byte_0;

		// Token: 0x040098E2 RID: 39138
		private IAnimator[] ianimator_1;

		// Token: 0x040098E3 RID: 39139
		private readonly List<BodyRendererDataStruct> list_0 = new List<BodyRendererDataStruct>(10);

		// Token: 0x040098E4 RID: 39140
		private HitReaction hitReaction_0;

		// Token: 0x040098E5 RID: 39141
		private FullBodyBipedIK fullBodyBipedIK_0;

		// Token: 0x040098E6 RID: 39142
		private float float_1;

		// Token: 0x040098E7 RID: 39143
		private GClass2954 gclass2954_0;

		// Token: 0x040098E8 RID: 39144
		private bool bool_5 = true;

		// Token: 0x040098E9 RID: 39145
		private bool bool_6;

		// Token: 0x040098EA RID: 39146
		private bool bool_7;

		// Token: 0x040098EB RID: 39147
		public BasePhysicalClass Physical;

		// Token: 0x040098EC RID: 39148
		private const float float_2 = 0.6f;

		// Token: 0x040098ED RID: 39149
		private const int int_1 = 3;

		// Token: 0x040098EE RID: 39150
		private const int int_2 = 3;

		// Token: 0x040098EF RID: 39151
		private const float float_3 = 2.4f;

		// Token: 0x040098F0 RID: 39152
		private FollowerCullingObject followerCullingObject_0;

		// Token: 0x040098F1 RID: 39153
		private List<DisablerCullingObject> list_1 = new List<DisablerCullingObject>();
	}
}

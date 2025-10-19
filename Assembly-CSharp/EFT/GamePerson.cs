using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.CameraControl;
using EFT.Game.Spawning;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F29 RID: 3881
	public class GamePerson : MonoBehaviour, IPlayer
	{
		// Token: 0x0600791B RID: 31003 RVA: 0x00464A24 File Offset: 0x00462C24
		public static GamePerson Create(Vector3 position, Quaternion rotation, int id, string profileId, ESpawnCategory category, EPlayerSide side, string name = null, string groupId = null, string infiltration = null, string botZoneName = null)
		{
			if (string.IsNullOrEmpty(name))
			{
				name = "GamePerson";
			}
			GamePerson gamePerson = new GameObject(name).AddComponent<GamePerson>();
			gamePerson.transform.position = position;
			gamePerson.transform.rotation = rotation;
			gamePerson._id = id;
			gamePerson._profileId = profileId;
			gamePerson._category = category;
			gamePerson._side = side;
			gamePerson._groupId = ((groupId != "") ? groupId : null);
			gamePerson._infiltration = ((infiltration != "") ? infiltration : null);
			gamePerson._botZoneName = ((botZoneName != "") ? botZoneName : null);
			return gamePerson;
		}

		// Token: 0x0600791C RID: 31004 RVA: 0x00464AD0 File Offset: 0x00462CD0
		public static GamePerson Create(GClass1678 args)
		{
			return GamePerson.Create(args.Position, args.Rotation, args.Id, args.ProfileId, args.Category, args.Side, args.Name, args.GroupId, args.Infiltration, null);
		}

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x0600791D RID: 31005 RVA: 0x001C9308 File Offset: 0x001C7508
		public int Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x0600791E RID: 31006 RVA: 0x001C9310 File Offset: 0x001C7510
		public string ProfileId
		{
			get
			{
				return this._profileId;
			}
		}

		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x0600791F RID: 31007 RVA: 0x001C9318 File Offset: 0x001C7518
		// (set) Token: 0x06007920 RID: 31008 RVA: 0x001C9320 File Offset: 0x001C7520
		public EPlayerSide Side
		{
			get
			{
				return this._side;
			}
			set
			{
				this._side = value;
			}
		}

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x06007921 RID: 31009 RVA: 0x001C9329 File Offset: 0x001C7529
		public bool IsAI
		{
			get
			{
				return this._category != ESpawnCategory.Player;
			}
		}

		// Token: 0x06007922 RID: 31010 RVA: 0x001C9337 File Offset: 0x001C7537
		public void OnDeserializeFromServer(byte channelId, IDataReader reader)
		{
		}

		// Token: 0x06007923 RID: 31011 RVA: 0x001C9339 File Offset: 0x001C7539
		public RadioTransmitterRecodableComponent FindRadioTransmitter()
		{
			return null;
		}

		// Token: 0x06007924 RID: 31012 RVA: 0x001C933C File Offset: 0x001C753C
		public CultistAmuletItemClass FindCultistAmulet()
		{
			return null;
		}

		// Token: 0x06007925 RID: 31013 RVA: 0x001C933F File Offset: 0x001C753F
		public bool HasMarkOfUnknown(out MarkOfUnknownItemClass markOfUnknown)
		{
			markOfUnknown = null;
			return false;
		}

		// Token: 0x140001A0 RID: 416
		// (add) Token: 0x06007926 RID: 31014 RVA: 0x00464B1C File Offset: 0x00462D1C
		// (remove) Token: 0x06007927 RID: 31015 RVA: 0x00464B54 File Offset: 0x00462D54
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

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06007928 RID: 31016 RVA: 0x001C9345 File Offset: 0x001C7545
		// (set) Token: 0x06007929 RID: 31017 RVA: 0x001C934D File Offset: 0x001C754D
		public bool IsInBufferZone { get; set; }

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x0600792A RID: 31018 RVA: 0x001C9356 File Offset: 0x001C7556
		// (set) Token: 0x0600792B RID: 31019 RVA: 0x001C935E File Offset: 0x001C755E
		public EPlayerBtrState BtrState { get; set; }

		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x0600792C RID: 31020 RVA: 0x001C9367 File Offset: 0x001C7567
		public bool StateIsSuitableForHandInput
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600792D RID: 31021 RVA: 0x001C936A File Offset: 0x001C756A
		public void SetInteractInHands(EInteraction interaction)
		{
		}

		// Token: 0x0600792E RID: 31022 RVA: 0x001C936C File Offset: 0x001C756C
		public void PlantItemLocalOnly(Item item, string zone)
		{
		}

		// Token: 0x0600792F RID: 31023 RVA: 0x001C936E File Offset: 0x001C756E
		public void UpdateInteractionCast()
		{
		}

		// Token: 0x06007930 RID: 31024 RVA: 0x001C9370 File Offset: 0x001C7570
		public void HandleFlareSuccessEvent(Vector3 position, AmmoTemplate ammoTemplate)
		{
		}

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06007931 RID: 31025 RVA: 0x001C9372 File Offset: 0x001C7572
		public Vector2 Rotation { get; }

		// Token: 0x06007932 RID: 31026 RVA: 0x001C937A File Offset: 0x001C757A
		public Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight)
		{
			return Vector3.zero;
		}

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06007933 RID: 31027 RVA: 0x001C9381 File Offset: 0x001C7581
		public Vector3 Velocity { get; }

		// Token: 0x06007934 RID: 31028 RVA: 0x001C9389 File Offset: 0x001C7589
		public void Dispose()
		{
		}

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06007935 RID: 31029 RVA: 0x001C938B File Offset: 0x001C758B
		public byte ChannelIndex { get; }

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06007936 RID: 31030 RVA: 0x001C9393 File Offset: 0x001C7593
		public ICharacterController CharacterController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06007937 RID: 31031 RVA: 0x001C9396 File Offset: 0x001C7596
		public PlayerBody PlayerBody
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x06007938 RID: 31032 RVA: 0x001C9399 File Offset: 0x001C7599
		public bool IsYourPlayer
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x06007939 RID: 31033 RVA: 0x001C939C File Offset: 0x001C759C
		// (set) Token: 0x0600793A RID: 31034 RVA: 0x001C93A4 File Offset: 0x001C75A4
		public ESpawnCategory Category
		{
			get
			{
				return this._category;
			}
			set
			{
				this._category = value;
			}
		}

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x0600793B RID: 31035 RVA: 0x001C93AD File Offset: 0x001C75AD
		public Vector3 Position
		{
			get
			{
				return base.transform.position;
			}
		}

		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x0600793C RID: 31036 RVA: 0x001C93BA File Offset: 0x001C75BA
		public Vector3 LookDirection
		{
			get
			{
				return Quaternion.Euler(base.transform.rotation.y, base.transform.rotation.x, 0f) * Vector3.forward;
			}
		}

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x0600793D RID: 31037 RVA: 0x001C93F0 File Offset: 0x001C75F0
		// (set) Token: 0x0600793E RID: 31038 RVA: 0x001C93F8 File Offset: 0x001C75F8
		public string GroupId
		{
			get
			{
				return this._groupId;
			}
			set
			{
				this._groupId = value;
			}
		}

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x0600793F RID: 31039 RVA: 0x001C9401 File Offset: 0x001C7601
		// (set) Token: 0x06007940 RID: 31040 RVA: 0x001C9409 File Offset: 0x001C7609
		public string TeamId
		{
			get
			{
				return this._teamId;
			}
			set
			{
				this._teamId = value;
			}
		}

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06007941 RID: 31041 RVA: 0x001C9412 File Offset: 0x001C7612
		public string Infiltration
		{
			get
			{
				return this._infiltration;
			}
		}

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06007942 RID: 31042 RVA: 0x001C941A File Offset: 0x001C761A
		public BifacialTransform Transform
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x06007943 RID: 31043 RVA: 0x001C941D File Offset: 0x001C761D
		public BifacialTransform WeaponRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x06007944 RID: 31044 RVA: 0x001C9420 File Offset: 0x001C7620
		public IHealthController HealthController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x06007945 RID: 31045 RVA: 0x001C9423 File Offset: 0x001C7623
		public Profile Profile
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x06007946 RID: 31046 RVA: 0x001C9426 File Offset: 0x001C7626
		public Player GetPlayer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x06007947 RID: 31047 RVA: 0x001C9429 File Offset: 0x001C7629
		public PlayerBones PlayerBones
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x06007948 RID: 31048 RVA: 0x001C942C File Offset: 0x001C762C
		public IAIData AIData
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06007949 RID: 31049 RVA: 0x001C942F File Offset: 0x001C762F
		public PlayerLoyaltyData Loyalty
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x0600794A RID: 31050 RVA: 0x001C9432 File Offset: 0x001C7632
		public Dictionary<BodyPartType, EnemyPart> MainParts
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x0600794B RID: 31051 RVA: 0x001C9435 File Offset: 0x001C7635
		public string AccountId
		{
			get
			{
				Profile profile = this.Profile;
				if (profile == null)
				{
					return null;
				}
				return profile.AccountId;
			}
		}

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x0600794C RID: 31052 RVA: 0x001C9448 File Offset: 0x001C7648
		public InventoryController InventoryController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x0600794D RID: 31053 RVA: 0x001C944B File Offset: 0x001C764B
		public IPlayerSearchController SearchController
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x0600794E RID: 31054 RVA: 0x001C944E File Offset: 0x001C764E
		public Player.EUpdateMode ArmsUpdateMode
		{
			get
			{
				return Player.EUpdateMode.None;
			}
		}

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x0600794F RID: 31055 RVA: 0x001C9451 File Offset: 0x001C7651
		public EUpdateQueue ArmsUpdateQueue
		{
			get
			{
				return EUpdateQueue.None;
			}
		}

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06007950 RID: 31056 RVA: 0x001C9454 File Offset: 0x001C7654
		public ECameraType VisibleToCameraType { get; }

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06007951 RID: 31057 RVA: 0x001C945C File Offset: 0x001C765C
		public bool IsVisibleToCamera { get; } = 1;

		// Token: 0x06007952 RID: 31058 RVA: 0x00464B8C File Offset: 0x00462D8C
		public void OnDrawGizmos()
		{
			Color color;
			switch (this.Side)
			{
			case EPlayerSide.Usec:
				color = Color.red;
				goto IL_3D;
			case EPlayerSide.Bear:
				color = Color.green;
				goto IL_3D;
			case EPlayerSide.Savage:
				color = Color.blue;
				goto IL_3D;
			}
			throw new ArgumentOutOfRangeException();
			IL_3D:
			Gizmos.color = color;
			Vector3 direction = base.transform.TransformDirection(Vector3.up) * 20f;
			Gizmos.DrawRay(base.transform.position, direction);
			color.a = 0.5f;
			Gizmos.color = color;
			GClass850.DrawCube(base.transform.position, base.transform.rotation, new Vector3(1f, 0.01f, 1f));
			ESpawnCategory category = this.Category;
			if (category <= ESpawnCategory.Coop)
			{
				switch (category)
				{
				case ESpawnCategory.Player:
					Gizmos.color = new Color(1f, 0.35f, 0f);
					goto IL_14F;
				case ESpawnCategory.Bot:
					Gizmos.color = new Color(0.35f, 0f, 1f);
					goto IL_14F;
				case (ESpawnCategory)3:
					goto IL_14F;
				case ESpawnCategory.Boss:
					Gizmos.color = new Color(0f, 1f, 0.35f);
					goto IL_14F;
				default:
					if (category != ESpawnCategory.Coop)
					{
						goto IL_14F;
					}
					break;
				}
			}
			else if (category != ESpawnCategory.Group && category != ESpawnCategory.Opposite)
			{
				goto IL_14F;
			}
			Gizmos.color = new Color(1f, 0.35f, 0f);
			IL_14F:
			Gizmos.DrawSphere(base.transform.position + Vector3.up * 30f, 1f);
			Gizmos.DrawSphere(base.transform.position + Vector3.up * 28f, 2f);
			Gizmos.DrawSphere(base.transform.position + Vector3.up * 26f, 3f);
			Gizmos.color = Color.white;
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.DrawLine(Vector3.zero, Vector3.forward * 2f * 0.3f);
			Gizmos.DrawLine(Vector3.forward * 2f * 0.3f, Vector3.forward * 1.5f * 0.3f + Vector3.left * 0.5f * 0.3f);
			Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * 0.3f, Vector3.forward * 1.5f * 0.3f + Vector3.right * 0.5f * 0.3f);
		}

		// Token: 0x06007953 RID: 31059 RVA: 0x001C9464 File Offset: 0x001C7664
		public IAnimator GetArmsAnimatorCommon()
		{
			return null;
		}

		// Token: 0x06007954 RID: 31060 RVA: 0x001C9467 File Offset: 0x001C7667
		public void SetArmsAnimatorCommon(IAnimator animator)
		{
		}

		// Token: 0x06007955 RID: 31061 RVA: 0x001C9469 File Offset: 0x001C7669
		public GStruct156<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true)
		{
			return new GClass1522("Not Implemented in GamePerson");
		}

		// Token: 0x04006641 RID: 26177
		[SerializeField]
		private int _id;

		// Token: 0x04006642 RID: 26178
		[SerializeField]
		private string _profileId;

		// Token: 0x04006643 RID: 26179
		[SerializeField]
		private ESpawnCategory _category;

		// Token: 0x04006644 RID: 26180
		[SerializeField]
		private EPlayerSide _side;

		// Token: 0x04006645 RID: 26181
		[SerializeField]
		private string _groupId;

		// Token: 0x04006646 RID: 26182
		[SerializeField]
		private string _teamId;

		// Token: 0x04006647 RID: 26183
		[SerializeField]
		private string _infiltration;

		// Token: 0x04006648 RID: 26184
		[SerializeField]
		private string _botZoneName;

		// Token: 0x04006649 RID: 26185
		[CompilerGenerated]
		private Action<IPlayer> action_0;

		// Token: 0x0400664A RID: 26186
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400664B RID: 26187
		[CompilerGenerated]
		private EPlayerBtrState eplayerBtrState_0;

		// Token: 0x0400664C RID: 26188
		[CompilerGenerated]
		private readonly Vector2 vector2_0;

		// Token: 0x0400664D RID: 26189
		[CompilerGenerated]
		private readonly Vector3 vector3_0;

		// Token: 0x0400664E RID: 26190
		[CompilerGenerated]
		private readonly byte byte_0;

		// Token: 0x0400664F RID: 26191
		[CompilerGenerated]
		private readonly ECameraType ecameraType_0;

		// Token: 0x04006650 RID: 26192
		[CompilerGenerated]
		private readonly bool bool_1;
	}
}

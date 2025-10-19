using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.AssetsManager;
using EFT.Ballistics;
using EFT.CameraControl;
using EFT.Interactive;
using EFT.NetworkPackets;
using EFT.PrefabSettings;
using Systems.Effects;
using UnityEngine;

namespace EFT.SynchronizableObjects
{
	// Token: 0x020015B9 RID: 5561
	public class TripwireSynchronizableObject : SynchronizableObject
	{
		// Token: 0x17001AE2 RID: 6882
		// (get) Token: 0x0600AFA3 RID: 44963 RVA: 0x001ECD49 File Offset: 0x001EAF49
		public BackendConfigSettingsClass.TripwiresGlobalSettings TripwiresGlobalSettings_0
		{
			get
			{
				BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
				BackendConfigSettingsClass.TripwiresGlobalSettings result;
				if (instance != null)
				{
					if ((result = instance.TripwiresSettings) != null)
					{
						return result;
					}
				}
				result = new BackendConfigSettingsClass.TripwiresGlobalSettings();
				return result;
			}
		}

		// Token: 0x17001AE3 RID: 6883
		// (get) Token: 0x0600AFA4 RID: 44964 RVA: 0x001ECD65 File Offset: 0x001EAF65
		// (set) Token: 0x0600AFA5 RID: 44965 RVA: 0x001ECD6D File Offset: 0x001EAF6D
		public ETripwireState TripwireState
		{
			get
			{
				return this._tripwireState;
			}
			set
			{
				if (this._tripwireState == value)
				{
					return;
				}
				this._tripwireState = value;
				Action<ETripwireState> onStateChanged = this.OnStateChanged;
				if (onStateChanged != null)
				{
					onStateChanged(this._tripwireState);
				}
				Singleton<BotEventHandler>.Instance.TripwireChangeState(this);
				base.UpdateRequired();
			}
		}

		// Token: 0x17001AE4 RID: 6884
		// (get) Token: 0x0600AFA6 RID: 44966 RVA: 0x001ECDA8 File Offset: 0x001EAFA8
		public int NetId
		{
			get
			{
				if (!(this._ballisticCollider != null))
				{
					return 0;
				}
				return this._ballisticCollider.NetId;
			}
		}

		// Token: 0x17001AE5 RID: 6885
		// (get) Token: 0x0600AFA7 RID: 44967 RVA: 0x001ECDC5 File Offset: 0x001EAFC5
		public GInterface278 GInterface278_0
		{
			get
			{
				return Singleton<GameWorld>.Instance;
			}
		}

		// Token: 0x17001AE6 RID: 6886
		// (get) Token: 0x0600AFA8 RID: 44968 RVA: 0x001ECDCC File Offset: 0x001EAFCC
		// (set) Token: 0x0600AFA9 RID: 44969 RVA: 0x001ECDD4 File Offset: 0x001EAFD4
		public MongoID GrenadeTemplateId { get; set; }

		// Token: 0x17001AE7 RID: 6887
		// (get) Token: 0x0600AFAA RID: 44970 RVA: 0x001ECDDD File Offset: 0x001EAFDD
		// (set) Token: 0x0600AFAB RID: 44971 RVA: 0x001ECDE5 File Offset: 0x001EAFE5
		public MongoID GrenadeItemId { get; set; }

		// Token: 0x17001AE8 RID: 6888
		// (get) Token: 0x0600AFAC RID: 44972 RVA: 0x001ECDEE File Offset: 0x001EAFEE
		// (set) Token: 0x0600AFAD RID: 44973 RVA: 0x001ECDF6 File Offset: 0x001EAFF6
		public MongoID PlacerPlayerId { get; set; }

		// Token: 0x17001AE9 RID: 6889
		// (get) Token: 0x0600AFAE RID: 44974 RVA: 0x001ECDFF File Offset: 0x001EAFFF
		// (set) Token: 0x0600AFAF RID: 44975 RVA: 0x001ECE07 File Offset: 0x001EB007
		public Vector3 FromPosition { get; set; }

		// Token: 0x17001AEA RID: 6890
		// (get) Token: 0x0600AFB0 RID: 44976 RVA: 0x001ECE10 File Offset: 0x001EB010
		// (set) Token: 0x0600AFB1 RID: 44977 RVA: 0x001ECE18 File Offset: 0x001EB018
		public Vector3 ToPosition { get; set; }

		// Token: 0x140002B1 RID: 689
		// (add) Token: 0x0600AFB2 RID: 44978 RVA: 0x005103FC File Offset: 0x0050E5FC
		// (remove) Token: 0x0600AFB3 RID: 44979 RVA: 0x00510434 File Offset: 0x0050E634
		public event Action<TripwireSynchronizableObject> OnDestroyed;

		// Token: 0x140002B2 RID: 690
		// (add) Token: 0x0600AFB4 RID: 44980 RVA: 0x0051046C File Offset: 0x0050E66C
		// (remove) Token: 0x0600AFB5 RID: 44981 RVA: 0x005104A4 File Offset: 0x0050E6A4
		public event Action<ETripwireState> OnStateChanged;

		// Token: 0x0600AFB6 RID: 44982 RVA: 0x005104DC File Offset: 0x0050E6DC
		public void SetupGrenade(ThrowWeapItemClass throwWeap, string profileId, Vector3 fromPosition, Vector3 toPosition)
		{
			this._originalGrenade = throwWeap;
			this.GrenadeItemId = throwWeap.Id;
			this.GrenadeTemplateId = throwWeap.TemplateId;
			this.PlacerPlayerId = profileId;
			this.FromPosition = fromPosition;
			this.ToPosition = toPosition;
			this.method_2(profileId);
			this.method_1(fromPosition, toPosition);
			this._ballisticCollider.HitType = EHitType.Tripwire;
			this._ballisticCollider.NetId = string.Format("Tripwire_{0}", this.ObjectId).GetStableHashCode();
			this._ballisticCollider.OnHitAction += this.method_0;
			this.TripwireState = ETripwireState.Wait;
		}

		// Token: 0x0600AFB7 RID: 44983 RVA: 0x001ECE21 File Offset: 0x001EB021
		public void method_0(DamageInfoStruct _)
		{
			this.GInterface278_0.TriggerTripwire(this);
		}

		// Token: 0x0600AFB8 RID: 44984 RVA: 0x00510588 File Offset: 0x0050E788
		public void method_1(Vector3 fromPosition, Vector3 toPosition)
		{
			this._firstStake.transform.position = fromPosition;
			this._secondStake.transform.position = toPosition;
			Vector3 vector = fromPosition - toPosition;
			vector.y = 0f;
			if (vector.sqrMagnitude > 0f)
			{
				this._firstStake.transform.rotation = Quaternion.LookRotation(vector);
				this._secondStake.transform.rotation = Quaternion.LookRotation(-vector);
			}
			GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateItem(this._originalGrenade, ECameraType.Default, null, false);
			this._grenadeComponent = gameObject.GetComponent<GrenadePrefab>();
			this._grenadeVisual = UnityEngine.Object.Instantiate<TripwireVisual>(this._grenadeComponent.TripwireItself, this._secondStake.transform, false);
			this._grenadeVisual.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
			this._secondStakePivot = this._grenadeVisual.PivotPosition;
			Vector3 position = this._firstStakePivot.position;
			Vector3 position2 = this._secondStakePivot.position;
			if (this._line != null)
			{
				this._line.Initialize(false);
				this._line.SetPosition(position, position2);
				this._line.UpdateMeshIfNeeded(true);
				this._line.gameObject.SetActive(true);
			}
			this._collisionCollider.center = Vector3.zero;
			Vector3 vector2 = (position + position2) / 2f;
			float height = Vector3.Distance(position, position2);
			Transform transform = this._collisionCollider.transform;
			transform.position = vector2;
			this._collisionCollider.height = height;
			Quaternion rotation = Quaternion.FromToRotation(Vector3.right, toPosition - fromPosition);
			transform.rotation = rotation;
			this._collisionCollider.gameObject.SetActive(true);
			this._ballisticCapsule.center = Vector3.zero;
			this._ballisticCapsule.height = height;
			Transform transform2 = this._ballisticCapsule.transform;
			transform2.position = vector2;
			transform2.rotation = rotation;
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.PlacerPlayerId);
			int num = this.TripwiresGlobalSettings_0.InertSeconds;
			if (alivePlayerByProfileID != null && alivePlayerByProfileID.IsAI && alivePlayerByProfileID.AIData.IsAI)
			{
				num = alivePlayerByProfileID.AIData.BotOwner.Settings.FileSettings.Mind.TRIPWIRE_INERT_TIME;
			}
			this._inertCoroutine = this.StartBehaviourTimer((float)num, new Action(this.method_3));
			this._soundController.PlayPlantSound(vector2);
		}

		// Token: 0x0600AFB9 RID: 44985 RVA: 0x001ECE2F File Offset: 0x001EB02F
		public void method_2(string profileID)
		{
			this._soundController = new GClass2581(profileID);
		}

		// Token: 0x0600AFBA RID: 44986 RVA: 0x001ECE3D File Offset: 0x001EB03D
		public void method_3()
		{
			if (this._tripwireState != ETripwireState.Wait)
			{
				return;
			}
			this.GInterface278_0.DeActivateTripwire(this);
		}

		// Token: 0x0600AFBB RID: 44987 RVA: 0x001ECE55 File Offset: 0x001EB055
		public void method_4()
		{
			if (this._inertCoroutine != null)
			{
				this.StopBehaviourTimer(ref this._inertCoroutine);
			}
			this._inertCoroutine = null;
		}

		// Token: 0x0600AFBC RID: 44988 RVA: 0x001ECE72 File Offset: 0x001EB072
		public void SetGrenadeState(bool activate)
		{
			if (this._grenadeComponent == null)
			{
				return;
			}
			this.method_5();
			this.method_4();
			if (activate && !this._grenadeActivated)
			{
				this.method_6();
				return;
			}
			this.method_8();
			this.TripwireState = ETripwireState.Inert;
		}

		// Token: 0x0600AFBD RID: 44989 RVA: 0x0051081C File Offset: 0x0050EA1C
		public void method_5()
		{
			this._grenadeVisual.GrenadeModel.gameObject.SetActive(false);
			this._collisionCollider.gameObject.SetActive(false);
			this._interactionCollider.gameObject.SetActive(false);
			if (this._line != null)
			{
				this._line.gameObject.SetActive(false);
			}
			this._firstStakeWireEnd.gameObject.SetActive(false);
		}

		// Token: 0x0600AFBE RID: 44990 RVA: 0x00510894 File Offset: 0x0050EA94
		public void method_6()
		{
			Transform transform = this._grenadeVisual.GrenadeModel.transform;
			GrenadeSettings grenadeSettings = UnityEngine.Object.Instantiate<GrenadeSettings>(this._grenadeComponent.GrenadeItself);
			Grenade grenade = Singleton<GInterface169>.Instance.GrenadeFactory.Create(grenadeSettings, transform.position, transform.rotation, Vector3.zero, this._originalGrenade, this.PlacerPlayerId, 0f, true, true);
			grenade.SetKinematic(true);
			this._grenadeInWorld = grenade;
			this._grenadeInWorld.DestroyEvent += this.method_11;
			this._grenadeInWorld.ExternalStartTimer();
			Vector3 position = transform.position;
			this._soundController.PlayPinSound(position);
			if (this._originalGrenade.PlayFuzeSound)
			{
				this._soundController.PlayFuzeSound(position);
			}
			SmokeGrenade smokeGrenade = grenade as SmokeGrenade;
			if (smokeGrenade != null)
			{
				this.method_7(this._originalGrenade, transform);
				this._grenadeEmission.AttachTo(smokeGrenade.transform, this._grenadeComponent.GrenadeItself.Offset);
				SmokeGrenade smokeGrenade2 = smokeGrenade;
				smokeGrenade2.EmissionEnd = (Action<Grenade>)Delegate.Combine(smokeGrenade2.EmissionEnd, new Action<Grenade>(this._grenadeEmission.StopEmission));
			}
			this._grenadeActivated = true;
			Singleton<BotEventHandler>.Instance.ThrowGrenade(grenade, transform.position, Vector3.zero, 0.6f);
			this.TripwireState = ETripwireState.Active;
		}

		// Token: 0x0600AFBF RID: 44991 RVA: 0x005109E8 File Offset: 0x0050EBE8
		public void method_7(ThrowWeapItemClass item, Transform grenadeTransform)
		{
			if (this._grenadeEmission != null)
			{
				return;
			}
			this._grenadeEmission = Singleton<Effects>.Instance.GetEmissionEffect(this._grenadeComponent.GrenadeItself.EmmisionEffect);
			if (this._grenadeEmission == null)
			{
				return;
			}
			this._grenadeEmission.AttachTo(grenadeTransform, this._grenadeComponent.GrenadeItself.Offset);
			this._grenadeEmission.SetFillParams(0f, item.EmitTime);
			this._grenadeEmission.StartEmission(0f);
		}

		// Token: 0x0600AFC0 RID: 44992 RVA: 0x001ECEAE File Offset: 0x001EB0AE
		public void TriggerTripwire()
		{
			this.SetGrenadeState(true);
		}

		// Token: 0x0600AFC1 RID: 44993 RVA: 0x001ECEB7 File Offset: 0x001EB0B7
		public void DisableTripwire()
		{
			this.SetGrenadeState(false);
		}

		// Token: 0x0600AFC2 RID: 44994 RVA: 0x00510A78 File Offset: 0x0050EC78
		public void method_8()
		{
			if (!(this._grenadeComponent == null) && !(this._grenadeVisual == null))
			{
				this._grenadeVisual.GrenadeModel.gameObject.SetActive(false);
				Singleton<GameWorld>.Instance.ThrowItem(this._originalGrenade, null, this._grenadeVisual.GrenadeModel.transform.position, Quaternion.identity, TripwireSynchronizableObject.DROP_DIRECTION_VECTOR, TripwireSynchronizableObject.DROP_DIRECTION_VECTOR, true, true, 0f);
				Singleton<GInterface169>.Instance.OnLootItemDestroyed += this.method_9;
				Vector3 position = this._grenadeVisual.GrenadeModel.transform.position;
				this._soundController.PlayCollisionSound(position);
				return;
			}
		}

		// Token: 0x0600AFC3 RID: 44995 RVA: 0x00510B34 File Offset: 0x0050ED34
		public void method_9(IKillableLootItem killable)
		{
			LootItem lootItem = killable as LootItem;
			if (!(lootItem == null) && this._originalGrenade != null && this._originalGrenade.Id.Equals(lootItem.ItemId))
			{
				Singleton<GInterface169>.Instance.OnLootItemDestroyed -= this.method_9;
				this.method_10();
				return;
			}
		}

		// Token: 0x0600AFC4 RID: 44996 RVA: 0x001ECEC0 File Offset: 0x001EB0C0
		public void method_10()
		{
			Action<TripwireSynchronizableObject> onDestroyed = this.OnDestroyed;
			if (onDestroyed != null)
			{
				onDestroyed(this);
			}
			this.IsActive = false;
		}

		// Token: 0x0600AFC5 RID: 44997 RVA: 0x001ECEDB File Offset: 0x001EB0DB
		public void StartExplosion()
		{
			if (this._grenadeInWorld == null)
			{
				return;
			}
			this._grenadeInWorld.ExternalInvokeBlowUpEvent();
		}

		// Token: 0x0600AFC6 RID: 44998 RVA: 0x00510B90 File Offset: 0x0050ED90
		public void method_11(Throwable _)
		{
			TripwireSynchronizableObject.Struct811 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.tripwireSynchronizableObject_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<TripwireSynchronizableObject.Struct811>(ref @struct);
		}

		// Token: 0x0600AFC7 RID: 44999 RVA: 0x00510BC8 File Offset: 0x0050EDC8
		public override void Deserialize(EFTReaderClass reader)
		{
			ISerializer stream = new GClass1364(reader.ReadBytesAndSize());
			AirplaneDataPacketStruct airplaneDataPacketStruct = default(AirplaneDataPacketStruct);
			stream.Serialize(ref airplaneDataPacketStruct);
			this.ObjectId = airplaneDataPacketStruct.ObjectId;
			this.IsStatic = airplaneDataPacketStruct.IsStatic;
			Transform transform = base.transform;
			transform.position = airplaneDataPacketStruct.Position;
			transform.rotation = Quaternion.Euler(airplaneDataPacketStruct.Rotation);
			Singleton<GameWorld>.Instance.SynchronizableObjectLogicProcessor.InitSyncObject(this, transform.position, transform.rotation.eulerAngles, this.ObjectId);
			base.UpdateSyncObjectData(ref airplaneDataPacketStruct);
		}

		// Token: 0x0600AFC8 RID: 45000 RVA: 0x00510C60 File Offset: 0x0050EE60
		public void Reset()
		{
			if (this._grenadeInWorld != null)
			{
				this._grenadeInWorld.DestroyEvent -= this.method_11;
			}
			Singleton<GInterface169>.Instance.OnLootItemDestroyed -= this.method_9;
			if (this._grenadeComponent != null)
			{
				AssetPoolObject.ReturnToPool(this._grenadeComponent.gameObject, true);
				this._grenadeComponent = null;
			}
			if (this._grenadeVisual != null)
			{
				UnityEngine.Object.Destroy(this._grenadeVisual.gameObject);
				this._grenadeVisual = null;
			}
			this.method_4();
			this._grenadeInWorld = null;
			this._grenadeActivated = false;
			this._collisionCollider.gameObject.SetActive(true);
			this._interactionCollider.gameObject.SetActive(true);
			this._firstStakeWireEnd.gameObject.SetActive(true);
			this.TripwireState = ETripwireState.None;
			this.GrenadeTemplateId = default(MongoID);
			this.GrenadeItemId = default(MongoID);
			this.PlacerPlayerId = default(MongoID);
			this._ballisticCollider.OnHitAction -= this.method_0;
			this._grenadeEmission = null;
		}

		// Token: 0x0600AFC9 RID: 45001 RVA: 0x00510D8C File Offset: 0x0050EF8C
		public static bool ValidateTripwirePositionPlayer(Vector3 playerPosition, Vector3 firstPosition, Vector3 secondPosition)
		{
			BackendConfigSettingsClass.TripwiresGlobalSettings tripwiresSettings = Singleton<BackendConfigSettingsClass>.Instance.TripwiresSettings;
			double num = tripwiresSettings.MaxTripwireToPlayerDistance * tripwiresSettings.MaxTripwireToPlayerDistance;
			if ((double)(playerPosition - firstPosition).sqrMagnitude >= num)
			{
				return false;
			}
			float num2 = Vector3.Distance(secondPosition, firstPosition);
			float num3 = tripwiresSettings.MaxLength * tripwiresSettings.MaxLength;
			float num4 = tripwiresSettings.MinLength * tripwiresSettings.MinLength;
			if (num2 >= num3 || num2 <= num4)
			{
				return false;
			}
			firstPosition += TripwireSynchronizableObject.VALIDATION_OFFSET;
			secondPosition += TripwireSynchronizableObject.VALIDATION_OFFSET;
			float d = tripwiresSettings.CollisionCapsuleRadius * tripwiresSettings.CollisionCapsuleCheckCoef;
			Vector3 start = firstPosition + Vector3.left * d;
			Vector3 end = secondPosition + Vector3.left * d;
			RaycastHit raycastHit;
			if (Physics.Linecast(start, end, out raycastHit, LayerMaskClass.TripwireCheckLayerMask, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
			Vector3 start2 = firstPosition + Vector3.right * d;
			end = secondPosition + Vector3.right * d;
			return !Physics.Linecast(start2, end, out raycastHit, LayerMaskClass.TripwireCheckLayerMask, QueryTriggerInteraction.Ignore) && Math.Abs(secondPosition.y - firstPosition.y) <= tripwiresSettings.MaxHeightDifference;
		}

		// Token: 0x0600AFCA RID: 45002 RVA: 0x00510ECC File Offset: 0x0050F0CC
		public static bool ValidateTripwirePositionAI(Vector3 playerPosition, Vector3 firstPosition, Vector3 secondPosition, bool withLogs, bool useLayerWithoutPlayer = false)
		{
			LayerMask mask = useLayerWithoutPlayer ? LayerMaskClass.TripwireCheckLayerMaskNoPlayer : LayerMaskClass.TripwireCheckLayerMask;
			firstPosition += TripwireSynchronizableObject.VALIDATION_OFFSET;
			secondPosition += TripwireSynchronizableObject.VALIDATION_OFFSET;
			float d = 0.089999996f;
			Vector3 start = firstPosition + Vector3.left * d;
			Vector3 end = secondPosition + Vector3.left * d;
			if (Physics.Linecast(start, end, out TripwireSynchronizableObject._castHit, mask))
			{
				return false;
			}
			Debug.DrawLine(start, end, Color.green);
			start = firstPosition + Vector3.right * d;
			end = secondPosition + Vector3.right * d;
			Debug.DrawLine(start, end, Color.green);
			return !Physics.Linecast(start, end, out TripwireSynchronizableObject._castHit, mask) && Math.Abs(secondPosition.y - firstPosition.y) <= 0.2f;
		}

		// Token: 0x0600AFCB RID: 45003 RVA: 0x001ECEF7 File Offset: 0x001EB0F7
		public static bool ValidateTripwirePosition(Vector3 playerPosition, Vector3 firstPosition, Vector3 secondPosition, bool isAI, bool withLogs, bool useLayerWithoutPlayer = false)
		{
			if (isAI)
			{
				return TripwireSynchronizableObject.ValidateTripwirePositionAI(playerPosition, firstPosition, secondPosition, withLogs, useLayerWithoutPlayer);
			}
			return TripwireSynchronizableObject.ValidateTripwirePositionPlayer(playerPosition, firstPosition, secondPosition);
		}

		// Token: 0x04008E4E RID: 36430
		public static readonly Vector3 VALIDATION_OFFSET = new Vector3(0f, 0.18f, 0f);

		// Token: 0x04008E4F RID: 36431
		public const float LINE_WIDTH = 0.003f;

		// Token: 0x04008E50 RID: 36432
		private static readonly Vector3 DROP_DIRECTION_VECTOR = new Vector3(0.3f, 0f, 0.3f);

		// Token: 0x04008E51 RID: 36433
		[Space]
		[SerializeField]
		private GameObject _firstStake;

		// Token: 0x04008E52 RID: 36434
		[SerializeField]
		private GameObject _firstStakeWireEnd;

		// Token: 0x04008E53 RID: 36435
		[SerializeField]
		private GameObject _secondStake;

		// Token: 0x04008E54 RID: 36436
		[SerializeField]
		private Transform _firstStakePivot;

		// Token: 0x04008E55 RID: 36437
		[SerializeField]
		private TripwireProceduralMesh _line;

		// Token: 0x04008E56 RID: 36438
		[SerializeField]
		private CapsuleCollider _collisionCollider;

		// Token: 0x04008E57 RID: 36439
		[SerializeField]
		private CapsuleCollider _ballisticCapsule;

		// Token: 0x04008E58 RID: 36440
		[SerializeField]
		private SphereCollider _interactionCollider;

		// Token: 0x04008E59 RID: 36441
		[SerializeField]
		private BallisticCollider _ballisticCollider;

		// Token: 0x04008E5A RID: 36442
		private static RaycastHit _castHit = default(RaycastHit);

		// Token: 0x04008E5B RID: 36443
		private Grenade _grenadeInWorld;

		// Token: 0x04008E5C RID: 36444
		private Transform _secondStakePivot;

		// Token: 0x04008E5D RID: 36445
		private bool _grenadeActivated;

		// Token: 0x04008E5E RID: 36446
		private ETripwireState _tripwireState;

		// Token: 0x04008E5F RID: 36447
		private ThrowWeapItemClass _originalGrenade;

		// Token: 0x04008E60 RID: 36448
		private TripwireVisual _grenadeVisual;

		// Token: 0x04008E61 RID: 36449
		private GrenadePrefab _grenadeComponent;

		// Token: 0x04008E62 RID: 36450
		private IEnumerator _inertCoroutine;

		// Token: 0x04008E63 RID: 36451
		private GInterface269 _soundController;

		// Token: 0x04008E64 RID: 36452
		private GrenadeEmission _grenadeEmission;

		// Token: 0x04008E65 RID: 36453
		public const float MAX_HEIGHT_DIFFERENCE = 0.2f;

		// Token: 0x04008E66 RID: 36454
		public const float COLLISION_CAPSULE_RADIUS = 0.03f;

		// Token: 0x04008E67 RID: 36455
		public const float COLLISION_CAPSULE_RADIUS_OFFSET = 0.06f;
	}
}

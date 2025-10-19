using System;
using System.Collections;
using System.Runtime.CompilerServices;
using EFT.Animations;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Interactive
{
	// Token: 0x02001CF5 RID: 7413
	public class StationaryWeapon : InteractableObject, GInterface30, GInterface468
	{
		// Token: 0x17002706 RID: 9990
		// (get) Token: 0x0600E2AE RID: 58030 RVA: 0x0020ECB0 File Offset: 0x0020CEB0
		public string OperatorId
		{
			get
			{
				return this._operatorId;
			}
		}

		// Token: 0x17002707 RID: 9991
		// (get) Token: 0x0600E2AF RID: 58031 RVA: 0x0020ECB8 File Offset: 0x0020CEB8
		// (set) Token: 0x0600E2B0 RID: 58032 RVA: 0x0020ECC0 File Offset: 0x0020CEC0
		public string IdEditable
		{
			get
			{
				return this.Id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17002708 RID: 9992
		// (get) Token: 0x0600E2B1 RID: 58033 RVA: 0x0020ECC9 File Offset: 0x0020CEC9
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002709 RID: 9993
		// (get) Token: 0x0600E2B2 RID: 58034 RVA: 0x0020ECD1 File Offset: 0x0020CED1
		public string TypeKey
		{
			get
			{
				return "stationary";
			}
		}

		// Token: 0x1700270A RID: 9994
		// (get) Token: 0x0600E2B3 RID: 58035 RVA: 0x0020ECD8 File Offset: 0x0020CED8
		public string Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x1700270B RID: 9995
		// (get) Token: 0x0600E2B4 RID: 58036 RVA: 0x0020ECE0 File Offset: 0x0020CEE0
		public Item Item
		{
			get
			{
				return this.ItemController.RootItem;
			}
		}

		// Token: 0x1700270C RID: 9996
		// (get) Token: 0x0600E2B5 RID: 58037 RVA: 0x0059EE68 File Offset: 0x0059D068
		public float Pitch
		{
			get
			{
				float num = this.Hinge.rotation.eulerAngles.x + 90f;
				if (num > 180f)
				{
					return num - 360f;
				}
				if (num >= -180f)
				{
					return num;
				}
				return num + 360f;
			}
		}

		// Token: 0x1700270D RID: 9997
		// (get) Token: 0x0600E2B6 RID: 58038 RVA: 0x0020ECED File Offset: 0x0020CEED
		public Vector2 InitialOrientation
		{
			get
			{
				return this._initialOrientation;
			}
		}

		// Token: 0x1700270E RID: 9998
		// (get) Token: 0x0600E2B7 RID: 58039 RVA: 0x0059EEB8 File Offset: 0x0059D0B8
		public float Yaw
		{
			get
			{
				return this.Hinge.rotation.eulerAngles.y;
			}
		}

		// Token: 0x1700270F RID: 9999
		// (get) Token: 0x0600E2B8 RID: 58040 RVA: 0x0020ECF5 File Offset: 0x0020CEF5
		public Vector2 Orientation
		{
			get
			{
				return new Vector2(this.Yaw, this.Pitch);
			}
		}

		// Token: 0x17002710 RID: 10000
		// (get) Token: 0x0600E2B9 RID: 58041 RVA: 0x0020ED08 File Offset: 0x0020CF08
		public Vector2 PitchLimit
		{
			get
			{
				return this._pitchLimit;
			}
		}

		// Token: 0x17002711 RID: 10001
		// (get) Token: 0x0600E2BA RID: 58042 RVA: 0x0020ED10 File Offset: 0x0020CF10
		public Vector2 YawLimit
		{
			get
			{
				return this._yawLimit;
			}
		}

		// Token: 0x17002712 RID: 10002
		// (get) Token: 0x0600E2BB RID: 58043 RVA: 0x0020ED18 File Offset: 0x0020CF18
		public Vector3 OperatorPosition
		{
			get
			{
				return this.OperatorTransform.position;
			}
		}

		// Token: 0x17002713 RID: 10003
		// (get) Token: 0x0600E2BC RID: 58044 RVA: 0x0020ED25 File Offset: 0x0020CF25
		// (set) Token: 0x0600E2BD RID: 58045 RVA: 0x0020ED2D File Offset: 0x0020CF2D
		public int ObserverMagazineAmmoCount { get; set; }

		// Token: 0x17002714 RID: 10004
		// (get) Token: 0x0600E2BE RID: 58046 RVA: 0x0020ED36 File Offset: 0x0020CF36
		// (set) Token: 0x0600E2BF RID: 58047 RVA: 0x0020ED3E File Offset: 0x0020CF3E
		public bool Locked { get; set; }

		// Token: 0x17002715 RID: 10005
		// (get) Token: 0x0600E2C0 RID: 58048 RVA: 0x0020ED47 File Offset: 0x0020CF47
		public EDoorState State
		{
			get
			{
				if (!this.Locked)
				{
					return EDoorState.Open;
				}
				return EDoorState.Locked;
			}
		}

		// Token: 0x0600E2C1 RID: 58049 RVA: 0x0059EEE0 File Offset: 0x0059D0E0
		public LootPointParameters AsLootPointParameters()
		{
			return new LootPointParameters
			{
				Enabled = true,
				IsContainer = true,
				IsStatic = true,
				Id = this.Id,
				FilterInclusive = new string[]
				{
					this.Template
				},
				IsAlwaysSpawn = true,
				isAlwaysTrySpawnLoot = true,
				SpawnChance = 100
			};
		}

		// Token: 0x0600E2C2 RID: 58050 RVA: 0x0059EF40 File Offset: 0x0059D140
		public void Init(TraderControllerClass itemController)
		{
			this.ItemController = itemController;
			MagazineItemClass currentMagazine = this.Item.GetCurrentMagazine();
			if (this._magController != null)
			{
				PoolManagerClass.SetupGameObjectWithoutPool(new ResourceTypeStruct
				{
					ResourceType = ResourceType.StationaryWeaponMagazine
				}, this._magController.gameObject);
				this._magController.InitMagazine(this.Item.GetCurrentMagazine(), null, true);
				this._magController.gameObject.SetActive(true);
			}
			this._initialWeaponRotation = this.WeaponTransform.localRotation;
			this._initialWeaponPosition = this.WeaponTransform.localPosition;
			if (this.Belt)
			{
				this.Belt.Init();
				this.Belt.KeyElemetns[3].transform.SetPositionAndRotation(this._beltPivotMagazine.position, this._beltPivotMagazine.rotation);
				this.Belt.SetPivotPoint(this._beltPivotChamber);
			}
			if (this.BeltEmpty != null)
			{
				this.BeltEmpty.Init();
				this.BeltEmpty.SetPivotPoint(this._beltEmptyPivotChamber);
				this.BeltEmpty.DisplayAll(currentMagazine.MaxCount - currentMagazine.Count);
			}
			if (this._cullingObject != null)
			{
				this._cullingObject.OnVisibilityChanged += this.method_1;
				this.method_1(this._cullingObject.IsVisible);
			}
		}

		// Token: 0x0600E2C3 RID: 58051 RVA: 0x0059F0AC File Offset: 0x0059D2AC
		public void ManualUpdate(Vector3 position, Quaternion rotation)
		{
			this.WeaponTransform.SetPositionAndRotation(position, rotation);
			Vector3 position2 = this.TripodAnchor.position;
			this.TripodView.position = new Vector3(position2.x, this.TripodView.position.y, position2.z);
			this.Machinery.UpdateJoints();
		}

		// Token: 0x0600E2C4 RID: 58052 RVA: 0x0020ED54 File Offset: 0x0020CF54
		public void UpdateJoints()
		{
		}

		// Token: 0x0600E2C5 RID: 58053 RVA: 0x0059F10C File Offset: 0x0059D30C
		public void OnValidate()
		{
			GClass3713.ValidateOnDuplicateOrPaste<StationaryWeapon>(this);
			if (this.Hinge == null)
			{
				return;
			}
			this._initialOrientation = this.Orientation;
			this._pitchLimit = new Vector2(this._initialOrientation.y - this.PitchToleranceUp, this._initialOrientation.y + this.PitchToleranceDown);
			this._pitchLimit.x = ((this._pitchLimit.x > 180f) ? (this._pitchLimit.x - 360f) : ((this._pitchLimit.x < -180f) ? (this._pitchLimit.x + 360f) : this._pitchLimit.x));
			this._pitchLimit.y = ((this._pitchLimit.y > 180f) ? (this._pitchLimit.y - 360f) : ((this._pitchLimit.y < -180f) ? (this._pitchLimit.y + 360f) : this._pitchLimit.y));
			this._yawLimit = new Vector2(this._initialOrientation.x - this.YawTolerance, this._initialOrientation.x + this.YawTolerance);
			if (this._yawLimit.x > 360f || this._yawLimit.y > 360f)
			{
				this._yawLimit -= 360f * Vector2.one;
			}
		}

		// Token: 0x0600E2C6 RID: 58054 RVA: 0x0020ED56 File Offset: 0x0020CF56
		public void Awake()
		{
			this._cachedTransform = base.transform;
			if (this._cullingObject != null)
			{
				this._cullingObject.Init(new Func<Transform>(this.method_3));
			}
		}

		// Token: 0x0600E2C7 RID: 58055 RVA: 0x0020ED89 File Offset: 0x0020CF89
		public void OnDestroy()
		{
			MagVisualController magController = this._magController;
			if (magController != null)
			{
				magController.ReturnAmmo();
			}
			if (this._cullingObject != null)
			{
				this._cullingObject.OnVisibilityChanged -= this.method_1;
			}
		}

		// Token: 0x0600E2C8 RID: 58056 RVA: 0x0020EDC1 File Offset: 0x0020CFC1
		public void method_1(bool isVisible)
		{
			if (this.Belt != null)
			{
				this.Belt.SetVisible(isVisible);
			}
			if (this.BeltEmpty != null)
			{
				this.BeltEmpty.SetVisible(isVisible);
			}
		}

		// Token: 0x0600E2C9 RID: 58057 RVA: 0x0059F29C File Offset: 0x0059D49C
		public WorldInteractiveObject.GStruct436 GetInteractionParameters()
		{
			return new WorldInteractiveObject.GStruct436
			{
				InteractionPosition = this.OperatorPosition,
				Snap = true,
				RotationMode = WorldInteractiveObject.ERotationInterpolationMode.ViewTargetAsOrientation,
				ViewTarget = new Vector3(this.Yaw, this.Pitch),
				Sit = (this.Animation != StationaryWeapon.EStationaryAnimationType.UtesStand)
			};
		}

		// Token: 0x0600E2CA RID: 58058 RVA: 0x0059F2FC File Offset: 0x0059D4FC
		public void Hide(bool isAI)
		{
			GameObject[] gameObjectsWithRenderers = this._gameObjectsWithRenderers;
			for (int i = 0; i < gameObjectsWithRenderers.Length; i++)
			{
				gameObjectsWithRenderers[i].SetActive(false);
			}
			if (this.BeltEmpty != null)
			{
				this.BeltEmpty.On = true;
			}
			if (this.Belt != null)
			{
				this.Belt.On = true;
			}
			if (this._resetCoroutine != null)
			{
				base.StopCoroutine(this._resetCoroutine);
			}
			if (isAI && this._collidersToCut != null)
			{
				this._collidersToCut.gameObject.SetActive(false);
			}
		}

		// Token: 0x0600E2CB RID: 58059 RVA: 0x0059F394 File Offset: 0x0059D594
		public void Show()
		{
			GameObject[] gameObjectsWithRenderers = this._gameObjectsWithRenderers;
			for (int i = 0; i < gameObjectsWithRenderers.Length; i++)
			{
				gameObjectsWithRenderers[i].SetActive(true);
			}
			if (this.BeltEmpty != null)
			{
				this.BeltEmpty.SetPivotPoint(this._beltEmptyPivotChamber);
				this.BeltEmpty.On = false;
			}
			if (this.Belt != null)
			{
				this.Belt.On = false;
				this.Belt.SetPivotPoint(this._beltPivotChamber);
			}
			if (this._resetCoroutine != null)
			{
				base.StopCoroutine(this._resetCoroutine);
			}
			this._resetCoroutine = base.StartCoroutine(this.method_2());
			if (this._collidersToCut != null && !this._collidersToCut.gameObject.activeInHierarchy)
			{
				this._collidersToCut.gameObject.SetActive(true);
			}
		}

		// Token: 0x0600E2CC RID: 58060 RVA: 0x0020EDF7 File Offset: 0x0020CFF7
		public IEnumerator method_2()
		{
			StationaryWeapon.Class2692 @class = new StationaryWeapon.Class2692(0);
			@class.stationaryWeapon_0 = this;
			return @class;
		}

		// Token: 0x0600E2CD RID: 58061 RVA: 0x0059F46C File Offset: 0x0059D66C
		[ContextMenu("Align to ground")]
		public void AlignToGround()
		{
			RaycastHit raycastHit;
			if (!Physics.Raycast(this.OperatorPosition + Vector3.up, Vector3.down, out raycastHit, 4f, LayerMask.GetMask(new string[]
			{
				"Default",
				"LowPolyCollider",
				"Terrain"
			})))
			{
				return;
			}
			Vector3 b = this.OperatorPosition - raycastHit.point;
			base.transform.parent.position -= b;
		}

		// Token: 0x0600E2CE RID: 58062 RVA: 0x0059F4F0 File Offset: 0x0059D6F0
		public void ObservedShot()
		{
			int maxCount = this.Item.GetCurrentMagazine().MaxCount;
			if (this._magController)
			{
				this._magController.ObservedUpdate(this.ObserverMagazineAmmoCount);
			}
			if (this.Belt)
			{
				if (this.ObserverMagazineAmmoCount < 20)
				{
					this.Belt.KeyElemetns[3].isKinematic = false;
				}
				this.Belt.AddWave();
			}
			if (this.BeltEmpty)
			{
				this.BeltEmpty.DisplayDelta(maxCount - this.ObserverMagazineAmmoCount);
				this.BeltEmpty.AddWave();
			}
			int observerMagazineAmmoCount = this.ObserverMagazineAmmoCount;
			this.ObserverMagazineAmmoCount = observerMagazineAmmoCount - 1;
			this.ObserverMagazineAmmoCount = Mathf.Max(0, this.ObserverMagazineAmmoCount);
		}

		// Token: 0x0600E2CF RID: 58063 RVA: 0x0020EE06 File Offset: 0x0020D006
		public void InitMagazine()
		{
			if (this._magController == null)
			{
				return;
			}
			this._magController.InitMagazine(this.Item.GetCurrentMagazine(), null, true);
			this._magController.gameObject.SetActive(true);
		}

		// Token: 0x0600E2D0 RID: 58064 RVA: 0x0059F5B0 File Offset: 0x0059D7B0
		public void Shot()
		{
			MagazineItemClass currentMagazine = this.Item.GetCurrentMagazine();
			if (this._magController)
			{
				this._magController.Update();
			}
			if (this.Belt)
			{
				if (currentMagazine.Count < 20)
				{
					this.Belt.KeyElemetns[3].isKinematic = false;
				}
				this.Belt.AddWave();
			}
			if (this.BeltEmpty)
			{
				this.BeltEmpty.DisplayDelta(currentMagazine.MaxCount - currentMagazine.Count);
				this.BeltEmpty.AddWave();
			}
		}

		// Token: 0x0600E2D1 RID: 58065 RVA: 0x0020EE40 File Offset: 0x0020D040
		public void Unlock(string profileId)
		{
			if (this.IsOperator(profileId) || string.IsNullOrEmpty(profileId))
			{
				this.Locked = false;
			}
		}

		// Token: 0x0600E2D2 RID: 58066 RVA: 0x0020EE5A File Offset: 0x0020D05A
		public void SetOperator(string visitorId, bool isAI = false)
		{
			this._operatorId = visitorId;
			this.Locked = true;
		}

		// Token: 0x0600E2D3 RID: 58067 RVA: 0x0020EE6A File Offset: 0x0020D06A
		public bool IsOperator(string profileId)
		{
			return profileId == this._operatorId;
		}

		// Token: 0x0600E2D4 RID: 58068 RVA: 0x0020EE78 File Offset: 0x0020D078
		public bool IsAvailable(string profileId)
		{
			return !this.Locked || this.IsOperator(profileId);
		}

		// Token: 0x0600E2D5 RID: 58069 RVA: 0x0059F648 File Offset: 0x0059D848
		public override void OnDrawGizmosSelected()
		{
			Vector3 position = this.Hinge.position;
			foreach (Quaternion rotation in new Quaternion[]
			{
				Quaternion.Euler(this.Pitch, this.Yaw - this.YawTolerance, 0f),
				Quaternion.Euler(this.Pitch, this.Yaw + this.YawTolerance, 0f),
				Quaternion.Euler(this.Pitch + this.PitchToleranceDown, this.Yaw - this.YawTolerance, 0f),
				Quaternion.Euler(this.Pitch - this.PitchToleranceUp, this.Yaw - this.YawTolerance, 0f),
				Quaternion.Euler(this.Pitch + this.PitchToleranceDown, this.Yaw + this.YawTolerance, 0f),
				Quaternion.Euler(this.Pitch - this.PitchToleranceUp, this.Yaw + this.YawTolerance, 0f)
			})
			{
				Debug.DrawRay(position, rotation * Vector3.forward * 10f, Color.cyan, Time.deltaTime);
			}
			if (this._debugViews)
			{
				for (int j = 0; j < this._debugViews.childCount; j++)
				{
					Transform child = this._debugViews.GetChild(j);
					Debug.DrawLine(child.position, child.GetChild(0).position, Color.cyan, Time.deltaTime);
				}
			}
		}

		// Token: 0x0600E2D6 RID: 58070 RVA: 0x0059F7F0 File Offset: 0x0059D9F0
		public void SetPivots(TransformLinks hierarchy)
		{
			Transform transform = hierarchy.GetTransform(ECharacterWeaponBones.weapon);
			if (this.Machinery != null)
			{
				this.Machinery.SetTransforms(hierarchy);
			}
			if (this.Belt)
			{
				this.Belt.SetPivotPoint(transform.FindTransform(this._beltPivotChamber.name));
			}
			if (this.BeltEmpty)
			{
				this.BeltEmpty.SetPivotPoint(transform.FindTransform(this._beltEmptyPivotChamber.name));
			}
		}

		// Token: 0x0600E2D7 RID: 58071 RVA: 0x0020EE8B File Offset: 0x0020D08B
		public void OnRotation()
		{
			this.Machinery.OnRotation();
		}

		// Token: 0x0600E2D8 RID: 58072 RVA: 0x0020EE98 File Offset: 0x0020D098
		public int GetMagazineCount()
		{
			return this.Item.GetCurrentMagazine().Count;
		}

		// Token: 0x0600E2DA RID: 58074 RVA: 0x0020EEB2 File Offset: 0x0020D0B2
		[CompilerGenerated]
		public Transform method_3()
		{
			return this._cachedTransform;
		}

		// Token: 0x0400AB43 RID: 43843
		private const int BREAK_CHAIN_AMOUNT = 20;

		// Token: 0x0400AB44 RID: 43844
		[SerializeField]
		private string _id;

		// Token: 0x0400AB45 RID: 43845
		[SerializeField]
		private GameObject[] _gameObjectsWithRenderers;

		// Token: 0x0400AB46 RID: 43846
		[FormerlySerializedAs("BeltPivotChamber")]
		[SerializeField]
		private Transform _beltPivotChamber;

		// Token: 0x0400AB47 RID: 43847
		[FormerlySerializedAs("BetlPivotMagazine")]
		[SerializeField]
		private Transform _beltPivotMagazine;

		// Token: 0x0400AB48 RID: 43848
		[SerializeField]
		private Transform _beltEmptyPivotChamber;

		// Token: 0x0400AB49 RID: 43849
		[SerializeField]
		private Vector2 _initialOrientation;

		// Token: 0x0400AB4A RID: 43850
		[SerializeField]
		private Vector2 _pitchLimit;

		// Token: 0x0400AB4B RID: 43851
		[SerializeField]
		private Vector2 _yawLimit;

		// Token: 0x0400AB4C RID: 43852
		[SerializeField]
		private MagVisualController _magController;

		// Token: 0x0400AB4D RID: 43853
		[SerializeField]
		private Transform _debugViews;

		// Token: 0x0400AB4E RID: 43854
		[SerializeField]
		private Transform _collidersToCut;

		// Token: 0x0400AB4F RID: 43855
		public string Template;

		// Token: 0x0400AB50 RID: 43856
		public StationaryWeapon.EStationaryAnimationType Animation;

		// Token: 0x0400AB51 RID: 43857
		public Transform OperatorTransform;

		// Token: 0x0400AB52 RID: 43858
		public Transform Hinge;

		// Token: 0x0400AB53 RID: 43859
		public Transform TripodView;

		// Token: 0x0400AB54 RID: 43860
		public Transform TripodAnchor;

		// Token: 0x0400AB55 RID: 43861
		public Transform WeaponTransform;

		// Token: 0x0400AB56 RID: 43862
		public float PitchToleranceUp;

		// Token: 0x0400AB57 RID: 43863
		public float PitchToleranceDown;

		// Token: 0x0400AB58 RID: 43864
		public float YawTolerance;

		// Token: 0x0400AB59 RID: 43865
		public TraderControllerClass ItemController;

		// Token: 0x0400AB5A RID: 43866
		public WeaponMachinery Machinery;

		// Token: 0x0400AB5B RID: 43867
		public MgBelt Belt;

		// Token: 0x0400AB5C RID: 43868
		public MgBelt BeltEmpty;

		// Token: 0x0400AB5D RID: 43869
		private Coroutine _resetCoroutine;

		// Token: 0x0400AB5E RID: 43870
		private Transform _cachedTransform;

		// Token: 0x0400AB5F RID: 43871
		[SerializeField]
		private FollowerCullingObject _cullingObject;

		// Token: 0x0400AB60 RID: 43872
		private string _operatorId;

		// Token: 0x0400AB61 RID: 43873
		private Vector3 _initialWeaponPosition;

		// Token: 0x0400AB62 RID: 43874
		private Quaternion _initialWeaponRotation;

		// Token: 0x02003360 RID: 13152
		public enum EStationaryAnimationType
		{
			// Token: 0x0401128B RID: 70283
			UtesSit,
			// Token: 0x0401128C RID: 70284
			UtesStand,
			// Token: 0x0401128D RID: 70285
			AGS_17
		}
	}
}

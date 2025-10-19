using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000647 RID: 1607
public class CharacterControllerSpawner : MonoBehaviour
{
	// Token: 0x170008DA RID: 2266
	// (get) Token: 0x0600360F RID: 13839 RVA: 0x0019ABD8 File Offset: 0x00198DD8
	public float slopeLimit
	{
		get
		{
			return this._slopeLimit;
		}
	}

	// Token: 0x170008DB RID: 2267
	// (get) Token: 0x06003610 RID: 13840 RVA: 0x0019ABE0 File Offset: 0x00198DE0
	public float stepOffset
	{
		get
		{
			return this._stepOffset;
		}
	}

	// Token: 0x170008DC RID: 2268
	// (get) Token: 0x06003611 RID: 13841 RVA: 0x0019ABE8 File Offset: 0x00198DE8
	public float skinWidth
	{
		get
		{
			return this._skinWidth;
		}
	}

	// Token: 0x170008DD RID: 2269
	// (get) Token: 0x06003612 RID: 13842 RVA: 0x0019ABF0 File Offset: 0x00198DF0
	// (set) Token: 0x06003613 RID: 13843 RVA: 0x0019ABF8 File Offset: 0x00198DF8
	public Vector3 center
	{
		get
		{
			return this._center;
		}
		set
		{
			this._center = value;
		}
	}

	// Token: 0x170008DE RID: 2270
	// (get) Token: 0x06003614 RID: 13844 RVA: 0x0019AC01 File Offset: 0x00198E01
	public float radius
	{
		get
		{
			return this._radius;
		}
	}

	// Token: 0x170008DF RID: 2271
	// (get) Token: 0x06003615 RID: 13845 RVA: 0x0019AC09 File Offset: 0x00198E09
	// (set) Token: 0x06003616 RID: 13846 RVA: 0x0019AC11 File Offset: 0x00198E11
	public float height
	{
		get
		{
			return this._height;
		}
		set
		{
			this._height = value;
		}
	}

	// Token: 0x170008E0 RID: 2272
	// (get) Token: 0x06003617 RID: 13847 RVA: 0x0019AC1A File Offset: 0x00198E1A
	// (set) Token: 0x06003618 RID: 13848 RVA: 0x0019AC22 File Offset: 0x00198E22
	public float tilt
	{
		get
		{
			return this._tilt;
		}
		set
		{
			this._tilt = value;
		}
	}

	// Token: 0x170008E1 RID: 2273
	// (get) Token: 0x06003619 RID: 13849 RVA: 0x0019AC2B File Offset: 0x00198E2B
	// (set) Token: 0x0600361A RID: 13850 RVA: 0x0019AC33 File Offset: 0x00198E33
	public float step
	{
		get
		{
			return this._step;
		}
		set
		{
			this._step = value;
		}
	}

	// Token: 0x170008E2 RID: 2274
	// (get) Token: 0x0600361B RID: 13851 RVA: 0x0019AC3C File Offset: 0x00198E3C
	// (set) Token: 0x0600361C RID: 13852 RVA: 0x0019AC44 File Offset: 0x00198E44
	public PlayerSpiritBones.PoseType pose
	{
		get
		{
			return this._pose;
		}
		set
		{
			this._pose = value;
		}
	}

	// Token: 0x170008E3 RID: 2275
	// (get) Token: 0x0600361D RID: 13853 RVA: 0x0019AC4D File Offset: 0x00198E4D
	public CharacterController CharacterController
	{
		get
		{
			return this.characterController_0;
		}
	}

	// Token: 0x170008E4 RID: 2276
	// (get) Token: 0x0600361E RID: 13854 RVA: 0x0019AC55 File Offset: 0x00198E55
	public CapsuleCollider CapsuleCollider
	{
		get
		{
			return this.capsuleCollider_0;
		}
	}

	// Token: 0x170008E5 RID: 2277
	// (get) Token: 0x0600361F RID: 13855 RVA: 0x0019AC5D File Offset: 0x00198E5D
	public Rigidbody Rigidbody
	{
		get
		{
			return this.rigidbody_0;
		}
	}

	// Token: 0x170008E6 RID: 2278
	// (get) Token: 0x06003620 RID: 13856 RVA: 0x0019AC65 File Offset: 0x00198E65
	public TriggerColliderSearcher TriggerColliderSearcher
	{
		get
		{
			return this.triggerColliderSearcher_0;
		}
	}

	// Token: 0x06003621 RID: 13857 RVA: 0x003449F4 File Offset: 0x00342BF4
	public ICharacterController Spawn(CharacterControllerSpawner.Mode settings, IPlayer player, GameObject gameObject, bool isSpirit, bool isThirdPerson)
	{
		ICharacterController characterController = null;
		this.mode_0 = settings;
		Collider collider = null;
		if (this.mode_0.Type == CharacterControllerSpawner.ControllerType.Unity)
		{
			if (this.characterController_0 == null)
			{
				this.characterController_0 = gameObject.GetOrAddComponent<CharacterController>();
			}
			this.characterController_0.slopeLimit = this._slopeLimit;
			this.characterController_0.stepOffset = this._stepOffset;
			this.characterController_0.skinWidth = this._skinWidth;
			this.characterController_0.minMoveDistance = this._minMoveDistance;
			this.characterController_0.center = this._center;
			this.characterController_0.radius = this._radius;
			this.characterController_0.height = this._height;
			collider = this.characterController_0;
			if (isSpirit)
			{
				characterController = new GClass785(this.CharacterController);
			}
			else
			{
				characterController = new GClass778(this.CharacterController);
			}
		}
		else if (this.mode_0.Type == CharacterControllerSpawner.ControllerType.Impostor)
		{
			this.method_1();
			collider = this.capsuleCollider_0;
			characterController = new GClass782(this.mode_0.WithMovementValidation, this.CapsuleCollider, this.Rigidbody, player, this.skinWidth, LayerMaskClass.PlayerStaticCollisionsMask);
		}
		else if (this.mode_0.Type == CharacterControllerSpawner.ControllerType.SteeringImpostor)
		{
			this.method_1();
			collider = this.capsuleCollider_0;
			characterController = new GClass783(this.mode_0.WithMovementValidation, this.CapsuleCollider, this.Rigidbody, player, this.skinWidth, LayerMaskClass.PlayerCollisionsMask);
		}
		else if (this.mode_0.Type == CharacterControllerSpawner.ControllerType.BotAISteeringImpostorWithDoors)
		{
			this.method_1();
			collider = this.capsuleCollider_0;
			characterController = new GClass783(this.mode_0.WithMovementValidation, this.CapsuleCollider, this.Rigidbody, player, this.skinWidth, LayerMaskClass.PlayerStaticDoorMask);
		}
		else if (this.mode_0.Type == CharacterControllerSpawner.ControllerType.Simple)
		{
			this.method_1();
			collider = this.capsuleCollider_0;
			SimpleCharacterController orAddComponent = gameObject.GetOrAddComponent<SimpleCharacterController>();
			orAddComponent.Init(this.CapsuleCollider.transform, new Collider[]
			{
				this.CapsuleCollider
			}, this.CapsuleCollider, EFTHardSettings.Instance.SIMPLE_CHARACTER_CONTROLLER_FIXED_DELTA_DISTANCE, LayerMaskClass.PlayerCollisionsMask, this.stepOffset, this.slopeLimit);
			if (Singleton<GameWorld>.Instantiated)
			{
				orAddComponent.RegisterCanSeepThroughDelegate(new Func<Collider, int>(CharacterControllerSpawner.Class440.class440_0.method_0));
			}
			orAddComponent.AddNoSpeedLimitCollisionColliders(LocationScene.DoorsCollisionColliders);
			characterController = orAddComponent;
		}
		this.method_0(collider, isThirdPerson);
		if (this.capsuleCollider_0 != null)
		{
			this.capsuleCollider_0.isTrigger = this.mode_0.WithTriggerCollider;
		}
		if (this.mode_0.WithRigidbody)
		{
			this.CreateRigidbody();
		}
		if (characterController == null)
		{
			throw new Exception("Character Controller uninitialized");
		}
		return characterController;
	}

	// Token: 0x06003622 RID: 13858 RVA: 0x00344CA4 File Offset: 0x00342EA4
	public ICharacterController ReplaceSpawn(CharacterControllerSpawner.Mode settings, Player player, GameObject gameObject, bool isSpirit, bool isThirdPerson)
	{
		ICharacterController component = gameObject.GetComponent<ICharacterController>();
		if (component != null)
		{
			UnityEngine.Object.DestroyImmediate(component as Component);
		}
		return this.Spawn(settings, player, gameObject, isSpirit, isThirdPerson);
	}

	// Token: 0x06003623 RID: 13859 RVA: 0x00344CD8 File Offset: 0x00342ED8
	public void method_0(Collider collider, bool thirdPerson)
	{
		this.triggerColliderSearcher_0 = base.gameObject.GetOrAddComponent<TriggerColliderSearcher>();
		if (!this.triggerColliderSearcher_0.IsInited)
		{
			if (thirdPerson)
			{
				this.triggerColliderSearcher_0.Init(collider, EFTHardSettings.Instance.TriggersCastLayerMaskForObservedPlayers);
				return;
			}
			this.triggerColliderSearcher_0.Init(collider, EFTHardSettings.Instance.TriggersCastLayerMask);
		}
	}

	// Token: 0x06003624 RID: 13860 RVA: 0x00344D34 File Offset: 0x00342F34
	public void method_1()
	{
		if (this.capsuleCollider_0 == null)
		{
			this.capsuleCollider_0 = base.gameObject.GetOrAddComponent<CapsuleCollider>();
			this.capsuleCollider_0.center = this._center;
			this.capsuleCollider_0.radius = this._radius;
			this.capsuleCollider_0.height = this._height;
		}
		this.capsuleCollider_0.enabled = true;
	}

	// Token: 0x06003625 RID: 13861 RVA: 0x00344DA0 File Offset: 0x00342FA0
	public void CreateRigidbody()
	{
		if (this.rigidbody_0 == null)
		{
			this.rigidbody_0 = base.gameObject.GetOrAddComponent<Rigidbody>();
		}
		this.rigidbody_0.isKinematic = this.mode_0.WithKinematicOption;
		this.rigidbody_0.useGravity = false;
		this.rigidbody_0.constraints = (RigidbodyConstraints)80;
	}

	// Token: 0x04002AD4 RID: 10964
	[SerializeField]
	private float _slopeLimit;

	// Token: 0x04002AD5 RID: 10965
	[SerializeField]
	private float _stepOffset;

	// Token: 0x04002AD6 RID: 10966
	[SerializeField]
	private float _skinWidth;

	// Token: 0x04002AD7 RID: 10967
	[SerializeField]
	private float _minMoveDistance;

	// Token: 0x04002AD8 RID: 10968
	[SerializeField]
	private Vector3 _center;

	// Token: 0x04002AD9 RID: 10969
	[SerializeField]
	private float _radius;

	// Token: 0x04002ADA RID: 10970
	[SerializeField]
	private float _height;

	// Token: 0x04002ADB RID: 10971
	[SerializeField]
	[Range(-5f, 5f)]
	private float _tilt;

	// Token: 0x04002ADC RID: 10972
	[SerializeField]
	[Range(-1f, 1f)]
	private float _step;

	// Token: 0x04002ADD RID: 10973
	[SerializeField]
	private PlayerSpiritBones.PoseType _pose;

	// Token: 0x04002ADE RID: 10974
	private CharacterController characterController_0;

	// Token: 0x04002ADF RID: 10975
	private CapsuleCollider capsuleCollider_0;

	// Token: 0x04002AE0 RID: 10976
	private Rigidbody rigidbody_0;

	// Token: 0x04002AE1 RID: 10977
	private TriggerColliderSearcher triggerColliderSearcher_0;

	// Token: 0x04002AE2 RID: 10978
	private CharacterControllerSpawner.Mode mode_0;

	// Token: 0x020023EB RID: 9195
	[Serializable]
	public class Mode
	{
		// Token: 0x0400D5F6 RID: 54774
		public CharacterControllerSpawner.ControllerType Type;

		// Token: 0x0400D5F7 RID: 54775
		public bool WithRigidbody;

		// Token: 0x0400D5F8 RID: 54776
		public bool WithMovementValidation;

		// Token: 0x0400D5F9 RID: 54777
		public bool WithTriggerCollider;

		// Token: 0x0400D5FA RID: 54778
		public bool WithKinematicOption;
	}

	// Token: 0x020023EC RID: 9196
	public enum ControllerType
	{
		// Token: 0x0400D5FC RID: 54780
		Unity,
		// Token: 0x0400D5FD RID: 54781
		Impostor,
		// Token: 0x0400D5FE RID: 54782
		Simple,
		// Token: 0x0400D5FF RID: 54783
		SteeringImpostor,
		// Token: 0x0400D600 RID: 54784
		BotAISteeringImpostorWithDoors
	}

	// Token: 0x020023ED RID: 9197
	[CompilerGenerated]
	[Serializable]
	public class Class440
	{
		// Token: 0x060112BC RID: 70332 RVA: 0x002328C7 File Offset: 0x00230AC7
		public int method_0(Collider x)
		{
			return Singleton<GameWorld>.Instance.CanPlayerSeepThrough(x);
		}

		// Token: 0x0400D601 RID: 54785
		public static readonly CharacterControllerSpawner.Class440 class440_0 = new CharacterControllerSpawner.Class440();

		// Token: 0x0400D602 RID: 54786
		public static Func<Collider, int> func_0;
	}
}

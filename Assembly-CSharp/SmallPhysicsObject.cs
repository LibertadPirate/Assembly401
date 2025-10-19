using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using Systems.Effects;
using UnityEngine;

// Token: 0x020005C7 RID: 1479
public class SmallPhysicsObject : MonoBehaviour
{
	// Token: 0x06003066 RID: 12390 RVA: 0x00196B8D File Offset: 0x00194D8D
	public void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(base.transform.position + this.TestBlowPosition, 0.1f);
	}

	// Token: 0x1700081E RID: 2078
	// (get) Token: 0x06003067 RID: 12391 RVA: 0x00196BAF File Offset: 0x00194DAF
	// (set) Token: 0x06003068 RID: 12392 RVA: 0x00196BB7 File Offset: 0x00194DB7
	public byte CollisionNumber
	{
		get
		{
			return this.byte_0;
		}
		set
		{
			if (value > this.byte_0)
			{
				this.byte_0 = value;
				if (Time.time > this.IgnoreCollisionTrackingTimer)
				{
					this.OnCollisionHandler(false);
				}
			}
		}
	}

	// Token: 0x06003069 RID: 12393 RVA: 0x00333464 File Offset: 0x00331664
	public void Awake()
	{
		base.GetComponentsInChildren<BallisticCollider>(true, this.BallisticColliders);
		if (this.BallisticColliders.Count == 0)
		{
			Debug.LogError("Missing Ballistics Collider", this);
			return;
		}
		base.GetComponentsInChildren<Rigidbody>(true, this.Rigidbodies);
		if (this.Rigidbodies.Count == 0)
		{
			Debug.LogError("Missing Rigidbodies", this);
			return;
		}
		this.Collider = this.BallisticColliders[0].GetComponent<Collider>();
		if (this.Collider == null)
		{
			this.Collider = base.GetComponentInChildren<Collider>();
		}
		if (this.Collider == null)
		{
			Debug.LogError("Collider Rigidbody", this);
			return;
		}
		foreach (BallisticCollider ballisticCollider in this.BallisticColliders)
		{
			ballisticCollider.OnHitAction += this.method_6;
		}
		this.method_5(base.transform);
		this.Rigidbodies.ForEach(new Action<Rigidbody>(SmallPhysicsObject.Class369.class369_0.method_0));
		SmallPhysicsSystem.Instance.AddObject(this);
	}

	// Token: 0x0600306A RID: 12394 RVA: 0x00196BDD File Offset: 0x00194DDD
	public void UpdatePhysics()
	{
		this.method_0();
	}

	// Token: 0x0600306B RID: 12395 RVA: 0x0033359C File Offset: 0x0033179C
	public void method_0()
	{
		if (this.OnTouchForceMultiplier < 0f)
		{
			return;
		}
		if (Time.time < this.float_4)
		{
			return;
		}
		this.float_4 = Time.time + 0.2f;
		if (Physics.OverlapBoxNonAlloc(this.Collider.bounds.center, this.Collider.bounds.extents, SmallPhysicsObject.collider_0, base.transform.rotation, LayerMaskClass.PlayerMask) > 0)
		{
			Vector3 position = SmallPhysicsObject.collider_0[0].transform.position;
			Vector3 force = (base.transform.position - position).normalized * this.OnTouchForceMultiplier;
			float onTouchForceMultiplier = this.OnTouchForceMultiplier;
			this.method_1(force, position, onTouchForceMultiplier);
			if ((position - this.vector3_0).sqrMagnitude < 0.5f)
			{
				return;
			}
			this.vector3_0 = position;
			byte collisionNumber = this.CollisionNumber;
			this.CollisionNumber = collisionNumber + 1;
		}
	}

	// Token: 0x0600306C RID: 12396 RVA: 0x003336A0 File Offset: 0x003318A0
	public void method_1(Vector3 force, Vector3 position, float forceMultiplier)
	{
		if (this.SolidObject != null)
		{
			this.SolidObject.SetActive(false);
		}
		bool flag = false;
		if (this.FragmentedObject != null && !this.FragmentedObject.activeInHierarchy)
		{
			this.FragmentedObject.SetActive(true);
			flag = true;
		}
		foreach (Rigidbody rigidbody in this.Rigidbodies)
		{
			if (rigidbody.IsSleeping() || flag)
			{
				if (rigidbody.isKinematic)
				{
					rigidbody.isKinematic = false;
				}
				rigidbody.AddForceAtPosition(force, position, ForceMode.Impulse);
				rigidbody.AddTorque(UnityEngine.Random.onUnitSphere * forceMultiplier, ForceMode.Impulse);
				EFTPhysicsClass.GClass745.SupportRigidbody(rigidbody, 0f, null);
				this.method_2(force);
			}
		}
		if (flag)
		{
			base.enabled = false;
		}
		if (this.TimeOfLife > 0f)
		{
			this.coroutine_0 = StaticManager.BeginCoroutine(this.method_3());
		}
	}

	// Token: 0x0600306D RID: 12397 RVA: 0x003337A4 File Offset: 0x003319A4
	public void method_2(Vector3 force)
	{
		if (!string.IsNullOrEmpty(this.ParticlesEffectName))
		{
			Singleton<Effects>.Instance.EmitGrenade(this.ParticlesEffectName, this.Collider.bounds.center, force, 0f);
		}
	}

	// Token: 0x0600306E RID: 12398 RVA: 0x00196BE5 File Offset: 0x00194DE5
	public IEnumerator method_3()
	{
		SmallPhysicsObject.Class370 @class = new SmallPhysicsObject.Class370(0);
		@class.smallPhysicsObject_0 = this;
		return @class;
	}

	// Token: 0x0600306F RID: 12399 RVA: 0x003337E8 File Offset: 0x003319E8
	public void OnCollisionEnter(Collision collision)
	{
		float sqrMagnitude = collision.impulse.sqrMagnitude;
		if (sqrMagnitude > 0.5f)
		{
			return;
		}
		if (sqrMagnitude < 0.2f)
		{
			return;
		}
		if (Time.time < this.IgnoreCollisionTrackingTimer)
		{
			return;
		}
		byte collisionNumber = this.CollisionNumber;
		this.CollisionNumber = collisionNumber + 1;
	}

	// Token: 0x06003070 RID: 12400 RVA: 0x00333838 File Offset: 0x00331A38
	public void OnCollisionHandler(bool resetSound = false)
	{
		Vector3 position = base.transform.position + this.vector3_1;
		if (this.soundBank_0 == null || resetSound)
		{
			this.method_4();
		}
		Singleton<BetterAudio>.Instance.PlayAtPoint(position, this.soundBank_0, CameraClass.Instance.Distance(position), 1f, -1f, EnvironmentType.Outdoor, EOcclusionTest.Fast, true, false);
		this.IgnoreCollisionTrackingTimer = Time.time + 0.5f;
	}

	// Token: 0x06003071 RID: 12401 RVA: 0x003338B0 File Offset: 0x00331AB0
	public void method_4()
	{
		WeaponSounds weaponSounds = Singleton<IEasyAssets>.Instance.InstantiateAsset("assets/content/audio/prefabs/shells/weaponsounds.bundle");
		switch (this.SoundType)
		{
		case SmallPhysicsObject.EPhysicsObjectType.Books:
			this.soundBank_0 = weaponSounds.BooksImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.CardBoard:
			this.soundBank_0 = weaponSounds.CardBoardImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.CoolerBottle:
			this.soundBank_0 = weaponSounds.CoolerBottleImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.Cup:
			this.soundBank_0 = weaponSounds.CupImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.GlassBottle:
			this.soundBank_0 = weaponSounds.GlassBottleImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.HardPlastic:
			this.soundBank_0 = weaponSounds.HardPlasticImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.MediumGeneric:
			this.soundBank_0 = weaponSounds.MediumGenericImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.MetalCandlestick:
			this.soundBank_0 = weaponSounds.MetalCandlestickImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.Monitor:
			this.soundBank_0 = weaponSounds.MonitorImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.SmallBox:
			this.soundBank_0 = weaponSounds.SmallBoxImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.SmallPaper:
			this.soundBank_0 = weaponSounds.SmallPaperImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.SmallPlastic:
			this.soundBank_0 = weaponSounds.SmallPlasticImpactSoundBank;
			return;
		case SmallPhysicsObject.EPhysicsObjectType.TincanEmpty:
			this.soundBank_0 = weaponSounds.TincanEmptyImpactSoundBank;
			return;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x06003072 RID: 12402 RVA: 0x003339BC File Offset: 0x00331BBC
	public void method_5(Transform t)
	{
		this.InitialPositions.Add(new InitialPosition(t, t.GetComponent<Rigidbody>()));
		for (int i = 0; i < t.childCount; i++)
		{
			this.method_5(t.GetChild(i));
		}
	}

	// Token: 0x06003073 RID: 12403 RVA: 0x00333A00 File Offset: 0x00331C00
	public void method_6(DamageInfoStruct damageInfo)
	{
		if (this.OnHitForceMultiplier < 0f)
		{
			return;
		}
		if (Time.time - this.float_5 < 0.3f)
		{
			return;
		}
		this.float_5 = Time.time;
		this.method_1(damageInfo.Direction * this.OnHitForceMultiplier, damageInfo.HitPoint, this.OnHitForceMultiplier);
	}

	// Token: 0x06003074 RID: 12404 RVA: 0x00333A60 File Offset: 0x00331C60
	public void OnBlowUp(Vector3 grenadePosition)
	{
		if (this.OnBlowUpForceMultiplier < 0f)
		{
			return;
		}
		Vector3 position = base.transform.position;
		Vector3 vector = position - grenadePosition;
		if (vector.magnitude > this.BlowUpThreshold)
		{
			return;
		}
		Vector3 force = vector.normalized * this.OnBlowUpForceMultiplier / vector.magnitude;
		this.method_1(force, position, this.OnBlowUpForceMultiplier);
	}

	// Token: 0x06003075 RID: 12405 RVA: 0x00333ACC File Offset: 0x00331CCC
	public void ResetToDefaultPositions()
	{
		foreach (InitialPosition initialPosition in this.InitialPositions)
		{
			initialPosition.Reset();
			if (initialPosition.Rigidbody != null)
			{
				initialPosition.Rigidbody.gameObject.SetActive(true);
			}
		}
		if (this.SolidObject != null)
		{
			this.SolidObject.SetActive(true);
		}
		if (this.FragmentedObject != null)
		{
			this.FragmentedObject.SetActive(false);
		}
		if (this.coroutine_0 != null)
		{
			StaticManager.KillCoroutine(this.coroutine_0);
			this.coroutine_0 = null;
		}
		this.soundBank_0 = null;
		base.enabled = true;
	}

	// Token: 0x06003076 RID: 12406 RVA: 0x00196BF4 File Offset: 0x00194DF4
	public void method_7()
	{
		this.OnCollisionHandler(true);
	}

	// Token: 0x06003077 RID: 12407 RVA: 0x00333B9C File Offset: 0x00331D9C
	public void method_8()
	{
		Vector3 force = base.transform.position + this.Collider.bounds.center;
		this.method_2(force);
	}

	// Token: 0x06003078 RID: 12408 RVA: 0x00196BFD File Offset: 0x00194DFD
	public void method_9()
	{
		this.OnBlowUp(base.transform.position + this.TestBlowPosition);
	}

	// Token: 0x0400262F RID: 9775
	private const float float_0 = 0.5f;

	// Token: 0x04002630 RID: 9776
	private const float float_1 = 0.3f;

	// Token: 0x04002631 RID: 9777
	private const float float_2 = 0.2f;

	// Token: 0x04002632 RID: 9778
	private const float float_3 = 0.5f;

	// Token: 0x04002633 RID: 9779
	private static readonly Collider[] collider_0 = new Collider[60];

	// Token: 0x04002634 RID: 9780
	public SmallPhysicsObject.EPhysicsObjectType SoundType;

	// Token: 0x04002635 RID: 9781
	public List<BallisticCollider> BallisticColliders = new List<BallisticCollider>();

	// Token: 0x04002636 RID: 9782
	public List<Rigidbody> Rigidbodies = new List<Rigidbody>();

	// Token: 0x04002637 RID: 9783
	public Collider Collider;

	// Token: 0x04002638 RID: 9784
	public GameObject SolidObject;

	// Token: 0x04002639 RID: 9785
	public GameObject FragmentedObject;

	// Token: 0x0400263A RID: 9786
	public float TimeOfLife = -1f;

	// Token: 0x0400263B RID: 9787
	public float OnHitForceMultiplier = 1f;

	// Token: 0x0400263C RID: 9788
	public float OnTouchForceMultiplier = 1f;

	// Token: 0x0400263D RID: 9789
	public float OnBlowUpForceMultiplier = 1f;

	// Token: 0x0400263E RID: 9790
	public float BlowUpThreshold = 8f;

	// Token: 0x0400263F RID: 9791
	public string ParticlesEffectName;

	// Token: 0x04002640 RID: 9792
	public List<InitialPosition> InitialPositions = new List<InitialPosition>();

	// Token: 0x04002641 RID: 9793
	private byte byte_0;

	// Token: 0x04002642 RID: 9794
	private float float_4;

	// Token: 0x04002643 RID: 9795
	protected float IgnoreCollisionTrackingTimer;

	// Token: 0x04002644 RID: 9796
	private float float_5 = -1f;

	// Token: 0x04002645 RID: 9797
	public Vector3 TestBlowPosition;

	// Token: 0x04002646 RID: 9798
	private Vector3 vector3_0;

	// Token: 0x04002647 RID: 9799
	private Coroutine coroutine_0;

	// Token: 0x04002648 RID: 9800
	private SoundBank soundBank_0;

	// Token: 0x04002649 RID: 9801
	private readonly Vector3 vector3_1 = new Vector3(0f, 0.1f, 0f);

	// Token: 0x020023A0 RID: 9120
	public enum EPhysicsObjectType
	{
		// Token: 0x0400D4CD RID: 54477
		Books,
		// Token: 0x0400D4CE RID: 54478
		CardBoard,
		// Token: 0x0400D4CF RID: 54479
		CoolerBottle,
		// Token: 0x0400D4D0 RID: 54480
		Cup,
		// Token: 0x0400D4D1 RID: 54481
		GlassBottle,
		// Token: 0x0400D4D2 RID: 54482
		HardPlastic,
		// Token: 0x0400D4D3 RID: 54483
		MediumGeneric,
		// Token: 0x0400D4D4 RID: 54484
		MetalCandlestick,
		// Token: 0x0400D4D5 RID: 54485
		Monitor,
		// Token: 0x0400D4D6 RID: 54486
		SmallBox,
		// Token: 0x0400D4D7 RID: 54487
		SmallPaper,
		// Token: 0x0400D4D8 RID: 54488
		SmallPlastic,
		// Token: 0x0400D4D9 RID: 54489
		TincanEmpty
	}

	// Token: 0x020023A1 RID: 9121
	[CompilerGenerated]
	[Serializable]
	public class Class369
	{
		// Token: 0x0601118B RID: 70027 RVA: 0x00231AFE File Offset: 0x0022FCFE
		public void method_0(Rigidbody x)
		{
			x.Sleep();
		}

		// Token: 0x0400D4DA RID: 54490
		public static readonly SmallPhysicsObject.Class369 class369_0 = new SmallPhysicsObject.Class369();

		// Token: 0x0400D4DB RID: 54491
		public static Action<Rigidbody> action_0;
	}
}

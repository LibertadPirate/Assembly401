using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT.Ballistics;
using EFT.Interactive;
using EFT.InventoryLogic;
using Systems.Effects;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001112 RID: 4370
	public class Grenade : Throwable
	{
		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x0600882F RID: 34863 RVA: 0x001D2A6E File Offset: 0x001D0C6E
		// (set) Token: 0x06008830 RID: 34864 RVA: 0x001D2A76 File Offset: 0x001D0C76
		public IPlayerOwner Player { get; set; }

		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x06008831 RID: 34865 RVA: 0x001D2A7F File Offset: 0x001D0C7F
		// (set) Token: 0x06008832 RID: 34866 RVA: 0x001D2A87 File Offset: 0x001D0C87
		public string ProfileId { get; set; }

		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x06008833 RID: 34867 RVA: 0x001D2A90 File Offset: 0x001D0C90
		// (set) Token: 0x06008834 RID: 34868 RVA: 0x001D2A98 File Offset: 0x001D0C98
		public ThrowWeapItemClass WeaponSource { get; set; }

		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x06008835 RID: 34869 RVA: 0x001D2AA1 File Offset: 0x001D0CA1
		public GrenadeSettings GrenadeSettings
		{
			get
			{
				return this._grenadeSettings;
			}
		}

		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x06008836 RID: 34870 RVA: 0x001D2AA9 File Offset: 0x001D0CA9
		public Vector3 Offset
		{
			get
			{
				return this._grenadeSettings.Offset;
			}
		}

		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x06008837 RID: 34871 RVA: 0x001D2AB6 File Offset: 0x001D0CB6
		public override int Id
		{
			get
			{
				ThrowWeapItemClass weaponSource = this.WeaponSource;
				if (weaponSource == null)
				{
					return -1;
				}
				return weaponSource.Id.GetStableHashCode();
			}
		}

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x06008838 RID: 34872 RVA: 0x001D2ACE File Offset: 0x001D0CCE
		public virtual float PhysicsQuality
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x06008839 RID: 34873 RVA: 0x001D2AD5 File Offset: 0x001D0CD5
		public static float PhysicsQualityForObserved
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x0600883A RID: 34874 RVA: 0x00494A08 File Offset: 0x00492C08
		public void Awake()
		{
			this.Rigidbody = base.GetComponent<Rigidbody>();
			this.collider_0 = base.GetComponent<Collider>();
			Rigidbody rigidbody = this.Rigidbody;
			GClass833 visibilityChecker = this.GetVisibilityChecker();
			EFTPhysicsClass.GClass745.SupportRigidbody(rigidbody, this.PhysicsQuality, visibilityChecker);
		}

		// Token: 0x0600883B RID: 34875 RVA: 0x001D2ADC File Offset: 0x001D0CDC
		public virtual GClass833 GetVisibilityChecker()
		{
			return null;
		}

		// Token: 0x0600883C RID: 34876 RVA: 0x00494A48 File Offset: 0x00492C48
		public void OnCollisionEnter(Collision collision)
		{
			float sqrMagnitude = collision.impulse.sqrMagnitude;
			if (sqrMagnitude > 0.5f && this.method_5(collision))
			{
				Physics.IgnoreCollision(collision.collider, this.collider_0);
				this.Rigidbody.velocity = this.Velocity;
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
			byte collisionNumber = base.CollisionNumber;
			base.CollisionNumber = collisionNumber + 1;
			this.ProcessContactExplodeCollision(collision.impulse.magnitude);
		}

		// Token: 0x0600883D RID: 34877 RVA: 0x00494AD4 File Offset: 0x00492CD4
		public void method_2()
		{
			if (!MonoBehaviourSingleton<BetterAudio>.Instantiated)
			{
				Debug.LogWarning(string.Format("Grenade {0} can't init audio source because BetterAudio not exist", base.GetType()));
				return;
			}
			this.method_3(this.betterSource_0);
			BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
			this.betterSource_0 = instance.GetSource(BetterAudio.AudioSourceGroupType.Collisions, true, true);
			this.betterSource_0.SetMixerGroup(instance.GunsInstrumentalMixer);
			this.betterSource_0.StartTrackingPosition(base.transform, this.vector3_1);
			if (!MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
			{
				return;
			}
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(base.gameObject, this.betterSource_0, EOcclusionTest.ContinuousPropagated, 30000f, this.vector3_2, false);
		}

		// Token: 0x0600883E RID: 34878 RVA: 0x001D2ADF File Offset: 0x001D0CDF
		public void method_3(BetterSource source)
		{
			if (!(source == null) && MonoBehaviourSingleton<BetterAudio>.Instantiated)
			{
				source.Stop(0f);
				source.StopTrackingPosition();
				source.Release();
				return;
			}
		}

		// Token: 0x0600883F RID: 34879 RVA: 0x001D2B09 File Offset: 0x001D0D09
		public virtual void ProcessContactExplodeCollision(float impulse)
		{
			if (this.WeaponSource.MinTimeToContactExplode >= 0f && this.float_3 >= this.WeaponSource.MinTimeToContactExplode)
			{
				this.StopTimer();
				this.bool_2 = true;
				return;
			}
		}

		// Token: 0x06008840 RID: 34880 RVA: 0x001D2B3E File Offset: 0x001D0D3E
		public override void OnCollisionHandler()
		{
			this.method_4();
			base.OnCollisionHandler();
		}

		// Token: 0x06008841 RID: 34881 RVA: 0x00494B74 File Offset: 0x00492D74
		public void method_4()
		{
			if (this.betterSource_0 == null)
			{
				this.method_2();
			}
			if (!GClass2313.IsInRange(this.betterSource_0.Position, this.soundBank_0.Rolloff))
			{
				return;
			}
			AudioClip clip = this.soundBank_0.PickSingleClip(0);
			this.betterSource_0.SetRolloff(this.soundBank_0.Rolloff);
			this.betterSource_0.Play(clip, null, 1f, this.soundBank_0.RandomVolume, false, true);
		}

		// Token: 0x06008842 RID: 34882 RVA: 0x00494BF8 File Offset: 0x00492DF8
		public bool method_5(Collision collision)
		{
			WindowBreaker componentInParent = collision.gameObject.GetComponentInParent<WindowBreaker>();
			if (componentInParent == null)
			{
				return false;
			}
			BallisticCollider ballisticCollider = componentInParent.IsDamaged ? collision.gameObject.GetComponent<BallisticCollider>() : componentInParent.GlassBallisticCollider;
			if (!(ballisticCollider == null))
			{
				if (ballisticCollider.TypeOfMaterial == MaterialType.Glass)
				{
					ballisticCollider.ApplyHit(new DamageInfoStruct
					{
						DamageType = EDamageType.Blunt,
						HitPoint = collision.contacts[0].point,
						Direction = this.Velocity
					}, ShotIdStruct.EMPTY_SHOT_ID);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06008843 RID: 34883 RVA: 0x001D2B4C File Offset: 0x001D0D4C
		public static GClass833 GetVisibilityCheckerForObserved(Grenade grenade)
		{
			if (CameraClass.Instance.Camera != null)
			{
				return new GClass833(CameraClass.Instance.Camera, grenade.gameObject, BackendConfigAbstractClass.Config.Physics.CullingForGrenade);
			}
			return null;
		}

		// Token: 0x06008844 RID: 34884 RVA: 0x001D2B86 File Offset: 0x001D0D86
		public override void OnDestroy()
		{
			base.OnDestroy();
			if (this.Calculator != null && Singleton<GInterface169>.Instantiated)
			{
				Singleton<GInterface169>.Instance.RemoveBallisticCalculator(this.WeaponSource);
			}
			this.method_3(this.betterSource_0);
		}

		// Token: 0x06008845 RID: 34885 RVA: 0x001D2BB9 File Offset: 0x001D0DB9
		public void SetRigidbodyMass(float mass)
		{
			this.Rigidbody.mass = mass;
		}

		// Token: 0x06008846 RID: 34886 RVA: 0x001D2BC7 File Offset: 0x001D0DC7
		public virtual void SetThrowForce(Vector3 force)
		{
			this.Velocity = force;
			this.Rigidbody.AddForce(force, ForceMode.Impulse);
		}

		// Token: 0x06008847 RID: 34887 RVA: 0x00494C98 File Offset: 0x00492E98
		public virtual void Init(GrenadeSettings settings, string profileId, ThrowWeapItemClass throwWeap, float timeSpent, ISharedBallisticsCalculator calculator, bool isBeingPlanted)
		{
			base.Init(settings);
			this.bool_3 = isBeingPlanted;
			this._grenadeSettings = settings;
			this.ProfileId = profileId;
			this.Player = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByProfileID(profileId);
			if (this.Player != null)
			{
				EFTPhysicsClass.IgnoreCollision(this.Player.CharacterController.GetCollider(), this.collider_0, true);
			}
			this.WeaponSource = throwWeap;
			this.Calculator = calculator;
			this.float_4 = timeSpent;
			WeaponSounds weaponSounds = Singleton<IEasyAssets>.Instance.InstantiateAsset("assets/content/audio/prefabs/shells/weaponsounds.bundle");
			switch (this._grenadeSettings.CollisionSound)
			{
			case GrenadeSettings.CollisionSounds.frag:
				this.soundBank_0 = weaponSounds.GrenadeDropSoundBank;
				break;
			case GrenadeSettings.CollisionSounds.smoke:
				this.soundBank_0 = weaponSounds.SmokeGrenadeCollisions;
				break;
			case GrenadeSettings.CollisionSounds.stun:
				this.soundBank_0 = weaponSounds.StunGrenadeCollisions;
				break;
			case GrenadeSettings.CollisionSounds.smokeM18:
				this.soundBank_0 = weaponSounds.SmokeGrenadeM18Collisions;
				break;
			case GrenadeSettings.CollisionSounds.stunM7920:
				this.soundBank_0 = weaponSounds.StunGrenadeM7920Collisions;
				break;
			}
			this.method_2();
			if (!this.bool_3)
			{
				this.StartTimer();
			}
			this.float_3 = 0f;
		}

		// Token: 0x06008848 RID: 34888 RVA: 0x001D2BDD File Offset: 0x001D0DDD
		public virtual void StartTimer()
		{
			this._behaviourTimerCoroutine = this.StartBehaviourTimer(this.WeaponSource.GetExplDelay - this.float_4, new Action(this.InvokeBlowUpEvent));
		}

		// Token: 0x06008849 RID: 34889 RVA: 0x001D2C09 File Offset: 0x001D0E09
		public void StopTimer()
		{
			if (this._behaviourTimerCoroutine != null)
			{
				this.StopBehaviourTimer(ref this._behaviourTimerCoroutine);
			}
			this._behaviourTimerCoroutine = null;
		}

		// Token: 0x0600884A RID: 34890 RVA: 0x001D2C26 File Offset: 0x001D0E26
		public void ExternalStartTimer()
		{
			if (!this.bool_3)
			{
				Debug.LogError("You can't call ExternalStartTimer on non-planted item");
				return;
			}
			this.StartTimer();
		}

		// Token: 0x0600884B RID: 34891 RVA: 0x001D2C41 File Offset: 0x001D0E41
		public void ExternalInvokeBlowUpEvent()
		{
			if (!this.bool_3)
			{
				Debug.LogError("You can't call ExternalInvokeBlowUpEvent on non-planted item");
				return;
			}
			this.InvokeBlowUpEvent();
		}

		// Token: 0x0600884C RID: 34892 RVA: 0x001D2C5C File Offset: 0x001D0E5C
		public void InvokeBlowUpEvent()
		{
			this.method_6();
			this.OnExplosion();
		}

		// Token: 0x0600884D RID: 34893 RVA: 0x001D2C6A File Offset: 0x001D0E6A
		public virtual void OnExplosion()
		{
			UnityEngine.Object.DestroyImmediate(base.gameObject);
		}

		// Token: 0x0600884E RID: 34894 RVA: 0x001D2C77 File Offset: 0x001D0E77
		public void Attach(Transform t)
		{
			this.transform_0 = t;
		}

		// Token: 0x0600884F RID: 34895 RVA: 0x00494DAC File Offset: 0x00492FAC
		public virtual void LateUpdate()
		{
			this.float_3 += Time.deltaTime;
			if (this.bool_2)
			{
				this.InvokeBlowUpEvent();
				return;
			}
			if (this.transform_0 != null)
			{
				base.transform.rotation = this.transform_0.rotation;
				base.transform.position = this.transform_0.position + this.transform_0.rotation * this._grenadeSettings.Offset;
			}
		}

		// Token: 0x06008850 RID: 34896 RVA: 0x00494E34 File Offset: 0x00493034
		public void method_6()
		{
			if (!string.IsNullOrEmpty(this.WeaponSource.ExplosionEffectType))
			{
				Singleton<Effects>.Instance.EmitGrenade(this.WeaponSource.ExplosionEffectType, base.transform.position, Vector3.up, 1f);
			}
			Grenade.Explosion(this, this.WeaponSource, base.transform.position, this.ProfileId, this.Calculator, this.WeaponSource, Grenade.vector3_0, this.bool_3);
		}

		// Token: 0x06008851 RID: 34897 RVA: 0x00494EB4 File Offset: 0x004930B4
		public static void Explosion(Grenade grenade, IExplosiveItem grenadeItem, Vector3 grenadePosition, string playerProfileIDWhoThrew, ISharedBallisticsCalculator grenadeBallisticsCalculator, Item originalWeaponItem, Vector3 shift, bool isPlanted = false)
		{
			Grenade.Class1390 @class = new Grenade.Class1390();
			@class.originalWeaponItem = originalWeaponItem;
			@class.playerProfileIDWhoThrew = playerProfileIDWhoThrew;
			@class.grenadePosition = grenadePosition;
			@class.isPlanted = isPlanted;
			if (Singleton<BotEventHandler>.Instantiated)
			{
				SmokeGrenade smokeGrenade = grenade as SmokeGrenade;
				int throwableId = -1;
				if (grenade != null)
				{
					throwableId = grenade.Id;
				}
				Singleton<BotEventHandler>.Instance.GrenadeExplosion(@class.grenadePosition, @class.playerProfileIDWhoThrew, smokeGrenade != null, (smokeGrenade != null) ? smokeGrenade.Radius : 0f, (smokeGrenade != null) ? smokeGrenade.LifeTime : 0f, throwableId);
				@class.grenadePosition += shift;
				grenadeItem.Explosion(@class.grenadePosition, @class.playerProfileIDWhoThrew, grenadeBallisticsCalculator, @class.originalWeaponItem, new Func<DamageInfoStruct>(@class.method_0), 0f, 0f, null, false);
			}
		}

		// Token: 0x06008852 RID: 34898 RVA: 0x00494F94 File Offset: 0x00493194
		public static DamageInfoStruct smethod_0(Item originalItemWeapon, string playerWhoThrew, Vector3 explosionPosition, bool isPlanted)
		{
			EftBulletClass shot = EftBulletClass.Create(originalItemWeapon, 0, 0, explosionPosition, Vector3.zero, 0f, 0f, 0.5f, 0.002f, 0f, 0f, 0f, 0f, 0f, 1f, 0, 0, null, null, 1f, playerWhoThrew, originalItemWeapon, -1, null, isPlanted);
			DamageInfoStruct result = new DamageInfoStruct(EDamageType.GrenadeFragment, shot);
			EftBulletClass.Release(shot);
			return result;
		}

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x06008853 RID: 34899 RVA: 0x001D2C80 File Offset: 0x001D0E80
		public override bool HasNetData
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400717B RID: 29051
		public const float SHIFT_DISTANCE = 0.08f;

		// Token: 0x0400717C RID: 29052
		private const int int_2 = 300;

		// Token: 0x0400717D RID: 29053
		private static readonly Vector3 vector3_0 = new Vector3(0f, 0.08f, 0f);

		// Token: 0x0400717E RID: 29054
		public ISharedBallisticsCalculator Calculator;

		// Token: 0x0400717F RID: 29055
		[CompilerGenerated]
		private IPlayerOwner iPlayerOwner;

		// Token: 0x04007180 RID: 29056
		[CompilerGenerated]
		private string string_0;

		// Token: 0x04007181 RID: 29057
		[CompilerGenerated]
		private ThrowWeapItemClass throwWeapItemClass;

		// Token: 0x04007182 RID: 29058
		public static GClass3725 GrenadeRandoms;

		// Token: 0x04007183 RID: 29059
		protected GrenadeSettings _grenadeSettings;

		// Token: 0x04007184 RID: 29060
		protected IEnumerator _behaviourTimerCoroutine;

		// Token: 0x04007185 RID: 29061
		private bool bool_2;

		// Token: 0x04007186 RID: 29062
		private float float_3;

		// Token: 0x04007187 RID: 29063
		private float float_4;

		// Token: 0x04007188 RID: 29064
		private Collider collider_0;

		// Token: 0x04007189 RID: 29065
		private Transform transform_0;

		// Token: 0x0400718A RID: 29066
		private static int int_3;

		// Token: 0x0400718B RID: 29067
		private bool bool_3;

		// Token: 0x0400718C RID: 29068
		private BetterSource betterSource_0;

		// Token: 0x0400718D RID: 29069
		private SoundBank soundBank_0;

		// Token: 0x0400718E RID: 29070
		private readonly Vector3 vector3_1 = new Vector3(0f, 0.1f, 0f);

		// Token: 0x0400718F RID: 29071
		private readonly Vector3 vector3_2 = new Vector3(0f, 0.5f, 0f);

		// Token: 0x04007190 RID: 29072
		private const float float_5 = 0.2f;

		// Token: 0x04007191 RID: 29073
		private const float float_6 = 0.5f;

		// Token: 0x02002A10 RID: 10768
		[CompilerGenerated]
		public class Class1390
		{
			// Token: 0x06012885 RID: 75909 RVA: 0x00241A8B File Offset: 0x0023FC8B
			public DamageInfoStruct method_0()
			{
				return Grenade.smethod_0(this.originalWeaponItem, this.playerProfileIDWhoThrew, this.grenadePosition, this.isPlanted);
			}

			// Token: 0x0400EF7C RID: 61308
			public Item originalWeaponItem;

			// Token: 0x0400EF7D RID: 61309
			public string playerProfileIDWhoThrew;

			// Token: 0x0400EF7E RID: 61310
			public Vector3 grenadePosition;

			// Token: 0x0400EF7F RID: 61311
			public bool isPlanted;
		}
	}
}

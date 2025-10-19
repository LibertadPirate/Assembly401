using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.Ballistics;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.PrefabSettings;
using Systems.Effects;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001111 RID: 4369
	public class FlareCartridge : Throwable
	{
		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x0600881D RID: 34845 RVA: 0x00494074 File Offset: 0x00492274
		public static PhysicMaterial PhysicMaterial_0
		{
			get
			{
				if (FlareCartridge.physicMaterial_0 == null)
				{
					FlareCartridge.physicMaterial_0 = new PhysicMaterial("flare");
					FlareCartridge.physicMaterial_0.dynamicFriction = 0.4f;
					FlareCartridge.physicMaterial_0.staticFriction = 0.4f;
					FlareCartridge.physicMaterial_0.frictionCombine = PhysicMaterialCombine.Average;
					FlareCartridge.physicMaterial_0.bounciness = 0.1f;
					FlareCartridge.physicMaterial_0.bounceCombine = PhysicMaterialCombine.Average;
				}
				return FlareCartridge.physicMaterial_0;
			}
		}

		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x0600881E RID: 34846 RVA: 0x001D29CC File Offset: 0x001D0BCC
		public override int Id
		{
			get
			{
				return this.method_2();
			}
		}

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x0600881F RID: 34847 RVA: 0x001D29D4 File Offset: 0x001D0BD4
		public override bool HasNetData
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06008820 RID: 34848 RVA: 0x004940E8 File Offset: 0x004922E8
		public void Init(FlareCartridgeSettings flareCartridgeSettings, IPlayer player, AmmoItemClass flareCartridge, Weapon weapon)
		{
			base.gameObject.layer = LayerMask.NameToLayer("Triggers");
			base.Init(flareCartridgeSettings);
			this.flareCartridgeSettings_0 = flareCartridgeSettings;
			this.float_6 = flareCartridgeSettings.SuccesfullHeight;
			this.flareColorType_0 = flareCartridgeSettings.FlareColorType;
			this.ammoItemClass = flareCartridge;
			this.weapon_0 = weapon;
			this.iplayer_0 = player;
			this.float_7 = base.transform.position.y;
			this.bool_2 = false;
			this.bool_4 = false;
			this.bool_5 = false;
			this.bool_3 = false;
			this.bool_6 = false;
			this.float_5 = Time.time;
			base.CollisionNumber = 0;
			this.method_10();
			this.method_7();
			this.Rigidbody = base.gameObject.GetComponent<Rigidbody>();
			if (this.Rigidbody == null)
			{
				this.Rigidbody = base.gameObject.AddComponent<Rigidbody>();
			}
			EFTPhysicsClass.GClass745.SupportRigidbody(this.Rigidbody, 1f, null);
			this.Rigidbody.isKinematic = false;
			this.Rigidbody.mass = flareCartridgeSettings.Weight;
			this.Rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			this.Rigidbody.drag = 0f;
			this.gameObject_1 = UnityEngine.Object.Instantiate<GameObject>(flareCartridgeSettings.ProjectileAmmo, base.transform, false);
			this.gameObject_1.transform.forward = base.transform.forward;
			this.flareCartridgeSettings_0.SwitchMeshRenderersActive(false);
			if (flareCartridgeSettings.FlareEffectPrefab != null)
			{
				this.gameObject_0 = UnityEngine.Object.Instantiate<GameObject>(flareCartridgeSettings.FlareEffectPrefab, flareCartridgeSettings.transform);
				FlareShotEffectSelector component = this.gameObject_0.GetComponent<FlareShotEffectSelector>();
				if (component != null)
				{
					component.SetFlareEffect(flareCartridgeSettings.FlareColorType, flareCartridgeSettings.FlareLifetime);
				}
				this.gameObject_0.SetActive(false);
			}
			base.enabled = true;
		}

		// Token: 0x06008821 RID: 34849 RVA: 0x001D29D7 File Offset: 0x001D0BD7
		public int method_2()
		{
			if (!this.weapon_0.IsOneOff)
			{
				return this.ammoItemClass.Id.GetStableHashCode();
			}
			return this.weapon_0.Id.GetStableHashCode();
		}

		// Token: 0x06008822 RID: 34850 RVA: 0x004942B8 File Offset: 0x004924B8
		public bool method_3(Collider other, out bool contactWithOwnerPlayer)
		{
			contactWithOwnerPlayer = false;
			BodyPartCollider component = other.GetComponent<BodyPartCollider>();
			if (component == null || component.playerBridge == null || !component.playerBridge.iPlayer.HealthController.IsAlive)
			{
				return false;
			}
			if (component.playerBridge.iPlayer == this.iplayer_0)
			{
				contactWithOwnerPlayer = true;
				return true;
			}
			IPlayer iPlayer = component.playerBridge.iPlayer;
			RaycastHit[] array = new RaycastHit[1];
			int num = Physics.RaycastNonAlloc(new Ray(base.transform.position, base.transform.forward), array, 0.15f, LayerMaskClass.HitColliderMask);
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					RaycastHit hit = array[i];
					BodyPartCollider component2 = array[i].collider.GetComponent<BodyPartCollider>();
					if (component2 != null && component2.playerBridge.iPlayer == iPlayer)
					{
						if (iPlayer != null)
						{
							IPlayer player = iPlayer;
							this.method_4(component2, player, hit);
						}
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06008823 RID: 34851 RVA: 0x004943C4 File Offset: 0x004925C4
		public void method_4(BodyPartCollider bodyPart, IPlayer player, RaycastHit hit)
		{
			float damage = this.method_5(bodyPart, hit);
			DamageInfoStruct damageInfo = new DamageInfoStruct
			{
				DamageType = EDamageType.Bullet,
				Damage = damage,
				ArmorDamage = (float)this.ammoItemClass.ArmorDamage,
				PenetrationPower = (float)this.ammoItemClass.PenetrationPower,
				Direction = this.Velocity.normalized,
				HitCollider = bodyPart.Collider,
				HitNormal = hit.normal,
				HitPoint = hit.point,
				HittedBallisticCollider = bodyPart,
				Player = Singleton<GameWorld>.Instance.GetEverExistedBridgeByProfileID(this.iplayer_0.ProfileId),
				Weapon = this.weapon_0,
				LightBleedingDelta = -10f,
				HeavyBleedingDelta = -10f
			};
			IPlayerOwner alivePlayerBridgeByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByProfileID(player.ProfileId);
			if (bodyPart.BodyPartType == EBodyPart.Head && this.bool_2)
			{
				Dictionary<IPlayerOwner, GStruct230> dictionary = new Dictionary<IPlayerOwner, GStruct230>();
				List<IPlayerOwner> list = new List<IPlayerOwner>();
				list.Add(alivePlayerBridgeByProfileID);
				GStruct230 value = new GStruct230
				{
					Distance = Vector3.Distance(player.Position, base.transform.position),
					DirectionToEmitter = (base.transform.position - player.PlayerBones.Head.position).normalized,
					TryToApplyStun = false,
					TryToApplyBurnEyes = true,
					TryToApplyContusion = false
				};
				dictionary.Add(alivePlayerBridgeByProfileID, value);
				GClass2080.ApplyLightAndSoundHealthEffects(list, dictionary, base.transform.position, this.vector3_0, default(Vector3));
			}
			ArmorPlateCollider armorPlateCollider = bodyPart as ArmorPlateCollider;
			EArmorPlateCollider armorPlateCollider2 = (armorPlateCollider == null) ? ((EArmorPlateCollider)0) : armorPlateCollider.ArmorPlateColliderType;
			alivePlayerBridgeByProfileID.ApplyShot(damageInfo, bodyPart.BodyPartType, bodyPart.BodyPartColliderType, armorPlateCollider2, ShotIdStruct.EMPTY_SHOT_ID);
		}

		// Token: 0x06008824 RID: 34852 RVA: 0x004945B0 File Offset: 0x004927B0
		public float method_5(BodyPartCollider bodyPart, RaycastHit hit)
		{
			if (bodyPart.IsHitToArmor(hit.point, hit.normal, base.transform.forward))
			{
				return 0f;
			}
			return this.Rigidbody.velocity.magnitude / this.flareCartridgeSettings_0.InitialSpeed * (float)this.ammoItemClass.Damage;
		}

		// Token: 0x06008825 RID: 34853 RVA: 0x00494610 File Offset: 0x00492810
		public bool method_6(Collision collision)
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

		// Token: 0x06008826 RID: 34854 RVA: 0x004946B0 File Offset: 0x004928B0
		public void Launch()
		{
			Vector3 velocity = this.flareCartridgeSettings_0.InitialSpeed * base.transform.forward;
			this.Velocity = velocity;
			this.Rigidbody.velocity = velocity;
			this.vector3_1 = this.iplayer_0.Position;
		}

		// Token: 0x06008827 RID: 34855 RVA: 0x001D2A07 File Offset: 0x001D0C07
		public void method_7()
		{
		}

		// Token: 0x06008828 RID: 34856 RVA: 0x00494700 File Offset: 0x00492900
		public void Update()
		{
			this.method_7();
			if (!this.bool_2 && !this.bool_3 && Time.time > this.float_5 + this.flareCartridgeSettings_0.FlareTimeAfterStart)
			{
				this.method_8();
				this.bool_2 = true;
			}
			if (this.bool_2 && !this.bool_4 && base.CollisionNumber <= 0 && base.transform.position.y - this.float_7 > this.float_6)
			{
				this.bool_4 = true;
				this.iplayer_0.HandleFlareSuccessEvent(base.transform.position, this.ammoItemClass.AmmoTemplate);
				GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3553>().Invoke(this.iplayer_0, this.vector3_1, base.transform.position, this.ammoItemClass.AmmoTemplate);
			}
			if (this.bool_2 && Time.time + 3f > this.float_5 + this.flareCartridgeSettings_0.FlareLifetime)
			{
				this.bool_2 = false;
				this.bool_3 = true;
			}
			if (this.bool_3 && Time.time > this.float_5 + this.flareCartridgeSettings_0.FlareLifetime)
			{
				this.method_9();
			}
		}

		// Token: 0x06008829 RID: 34857 RVA: 0x0049483C File Offset: 0x00492A3C
		public void method_8()
		{
			this.Rigidbody.drag = this.flareCartridgeSettings_0.RigidbodyDrag;
			if (this.gameObject_1 != null)
			{
				this.gameObject_1.SetActive(false);
			}
			if (this.gameObject_0 != null)
			{
				this.gameObject_0.SetActive(true);
			}
		}

		// Token: 0x0600882A RID: 34858 RVA: 0x001D2A09 File Offset: 0x001D0C09
		public void method_9()
		{
			UnityEngine.Object.DestroyImmediate(base.gameObject);
		}

		// Token: 0x0600882B RID: 34859 RVA: 0x00494894 File Offset: 0x00492A94
		public void method_10()
		{
			this.capsuleCollider_0 = base.GetComponent<CapsuleCollider>();
			if (this.capsuleCollider_0 == null)
			{
				this.capsuleCollider_0 = base.gameObject.AddComponent<CapsuleCollider>();
			}
			this.capsuleCollider_0.radius = 0.01f;
			this.capsuleCollider_0.center = new Vector3(0f, 0f, -0.005f);
			this.capsuleCollider_0.height = 0.05f;
			this.capsuleCollider_0.direction = 2;
			this.capsuleCollider_0.sharedMaterial = FlareCartridge.PhysicMaterial_0;
			if (this.iplayer_0 != null)
			{
				EFTPhysicsClass.IgnoreCollision(this.iplayer_0.CharacterController.GetCollider(), this.capsuleCollider_0, true);
			}
		}

		// Token: 0x0600882C RID: 34860 RVA: 0x0049494C File Offset: 0x00492B4C
		public void OnCollisionEnter(Collision collision)
		{
			if (base.CollisionNumber > 0 || this.bool_3)
			{
				return;
			}
			bool flag;
			if (this.method_3(collision.collider, out flag))
			{
				if (flag)
				{
					return;
				}
				byte collisionNumber = base.CollisionNumber;
				base.CollisionNumber = collisionNumber + 1;
				return;
			}
			else
			{
				byte collisionNumber;
				if (collision.impulse.sqrMagnitude > 0.5f && this.method_6(collision))
				{
					Physics.IgnoreCollision(collision.collider, this.capsuleCollider_0);
					this.Rigidbody.velocity = this.Velocity;
					collisionNumber = base.CollisionNumber;
					base.CollisionNumber = collisionNumber + 1;
					return;
				}
				if (Time.time < this.IgnoreCollisionTrackingTimer)
				{
					return;
				}
				collisionNumber = base.CollisionNumber;
				base.CollisionNumber = collisionNumber + 1;
				return;
			}
		}

		// Token: 0x0600882D RID: 34861 RVA: 0x001D2A16 File Offset: 0x001D0C16
		public override void OnCollisionHandler()
		{
			if (!this.bool_6 && !(this.Rigidbody == null))
			{
				this.Rigidbody.drag = this.flareCartridgeSettings_0.CollisionDrag;
				this.bool_6 = true;
				return;
			}
		}

		// Token: 0x04007163 RID: 29027
		private const float float_3 = 3f;

		// Token: 0x04007164 RID: 29028
		private const float float_4 = 10f;

		// Token: 0x04007165 RID: 29029
		private readonly Vector3 vector3_0 = new Vector3(5f, 10f, 20f);

		// Token: 0x04007166 RID: 29030
		private static PhysicMaterial physicMaterial_0;

		// Token: 0x04007167 RID: 29031
		private FlareColorType flareColorType_0;

		// Token: 0x04007168 RID: 29032
		private FlareCartridgeSettings flareCartridgeSettings_0;

		// Token: 0x04007169 RID: 29033
		private GameObject gameObject_0;

		// Token: 0x0400716A RID: 29034
		private IPlayer iplayer_0;

		// Token: 0x0400716B RID: 29035
		private AmmoItemClass ammoItemClass;

		// Token: 0x0400716C RID: 29036
		private Weapon weapon_0;

		// Token: 0x0400716D RID: 29037
		private CapsuleCollider capsuleCollider_0;

		// Token: 0x0400716E RID: 29038
		private SphereCollider sphereCollider_0;

		// Token: 0x0400716F RID: 29039
		private bool bool_2;

		// Token: 0x04007170 RID: 29040
		private bool bool_3;

		// Token: 0x04007171 RID: 29041
		private bool bool_4;

		// Token: 0x04007172 RID: 29042
		private float float_5;

		// Token: 0x04007173 RID: 29043
		private Vector3 vector3_1;

		// Token: 0x04007174 RID: 29044
		private GameObject gameObject_1;

		// Token: 0x04007175 RID: 29045
		private float float_6;

		// Token: 0x04007176 RID: 29046
		private float float_7;

		// Token: 0x04007177 RID: 29047
		private bool bool_5;

		// Token: 0x04007178 RID: 29048
		private bool bool_6;

		// Token: 0x04007179 RID: 29049
		private const float float_8 = 0.2f;

		// Token: 0x0400717A RID: 29050
		private const float float_9 = 0.5f;
	}
}

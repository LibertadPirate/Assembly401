using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Ballistics;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.NetworkPackets;
using UnityEngine;

namespace EFT.RocketLauncher
{
	// Token: 0x020020F9 RID: 8441
	public class RocketProjectile : MonoBehaviour
	{
		// Token: 0x17002B9F RID: 11167
		// (get) Token: 0x06010802 RID: 67586 RVA: 0x0022BADE File Offset: 0x00229CDE
		// (set) Token: 0x06010803 RID: 67587 RVA: 0x0022BAE6 File Offset: 0x00229CE6
		public string ProfileId { get; set; }

		// Token: 0x17002BA0 RID: 11168
		// (get) Token: 0x06010804 RID: 67588 RVA: 0x0022BAEF File Offset: 0x00229CEF
		// (set) Token: 0x06010805 RID: 67589 RVA: 0x0022BAF7 File Offset: 0x00229CF7
		public RocketLauncherItemClass SourceWeapon { get; set; }

		// Token: 0x1400045A RID: 1114
		// (add) Token: 0x06010806 RID: 67590 RVA: 0x0062F0B0 File Offset: 0x0062D2B0
		// (remove) Token: 0x06010807 RID: 67591 RVA: 0x0062F0E8 File Offset: 0x0062D2E8
		public event Action OnExplosionStartEvent
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17002BA1 RID: 11169
		// (get) Token: 0x06010808 RID: 67592 RVA: 0x0022BB00 File Offset: 0x00229D00
		public RocketSettings RocketSettings
		{
			get
			{
				return this.rocketSettings_0;
			}
		}

		// Token: 0x06010809 RID: 67593 RVA: 0x0062F120 File Offset: 0x0062D320
		public RocketProjectile()
		{
			if ((Singleton<AbstractGame>.Instantiated && Singleton<AbstractGame>.Instance.InRaid) || (Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance.IsLocalGame()))
			{
				this.gclass3980_0 = new GClass3980();
				this.rocketLauncherConeBlastClass = new RocketLauncherConeBlastClass();
				this.gclass3977_0 = new GClass3977();
				this.gclass3984_0 = new GClass3984();
			}
		}

		// Token: 0x0601080A RID: 67594 RVA: 0x0062F188 File Offset: 0x0062D388
		public void Initialize(RocketSettings settings, IPlayer owner, AmmoItemClass ammo, Weapon weapon, Transform smokeport = null)
		{
			this.rocketSettings_0 = settings;
			this.iplayer_0 = owner;
			this.rocketItemClass = (RocketItemClass)ammo;
			this.weapon_0 = weapon;
			if (this.gclass3980_0 == null)
			{
				this.gclass3980_0 = new GClass3980();
			}
			if (this.rocketLauncherConeBlastClass == null)
			{
				this.rocketLauncherConeBlastClass = new RocketLauncherConeBlastClass();
			}
			if (this.gclass3977_0 == null)
			{
				this.gclass3977_0 = new GClass3977();
			}
			this.iSharedBallisticsCalculator = Singleton<GInterface169>.Instance.CreateBallisticCalculator(0);
			this.rocketSettings_0.SelfCollider.enabled = false;
			this.ProfileId = this.iplayer_0.ProfileId;
			this.gclass3977_0.Start(this.rocketItemClass.ExplosionSettings.PhysicalSettings.ArmingTime);
			if (Singleton<GameWorld>.Instance is ClientLocalGameWorld)
			{
				this.rocketLauncherConeBlastClass.Initialize(this.rocketItemClass.ExplosionSettings.BackBlastSettings, smokeport, this.iplayer_0, this.weapon_0);
			}
			if (this.gclass3984_0 == null)
			{
				this.gclass3984_0 = new GClass3984();
			}
			this.gclass3984_0.Initialize(settings, base.transform);
			this.gclass3980_0.Initialize(this.weapon_0, this.iplayer_0, this.rocketItemClass.ExplosionSettings, this.rocketSettings_0.ExplosionParticleMaterial, this.rocketSettings_0.ThermalGradient);
			this.method_9();
		}

		// Token: 0x0601080B RID: 67595 RVA: 0x0022BB08 File Offset: 0x00229D08
		public void Launch()
		{
			if (Singleton<GameWorld>.Instance is ClientLocalGameWorld)
			{
				this.coroutine_0 = base.StartCoroutine(this.rocketLauncherConeBlastClass.ConeBlast(this.coroutine_0));
			}
			this.method_1();
			this.method_11(true);
			this.bool_0 = true;
		}

		// Token: 0x0601080C RID: 67596 RVA: 0x0022BB47 File Offset: 0x00229D47
		public void Update()
		{
			this.method_0();
		}

		// Token: 0x0601080D RID: 67597 RVA: 0x0062F2DC File Offset: 0x0062D4DC
		public void method_0()
		{
			if (!this.bool_0)
			{
				return;
			}
			GClass3977 gclass = this.gclass3977_0;
			if (gclass != null)
			{
				gclass.Update();
			}
			if (this.eftBulletClass.HittedBallisticCollider != null)
			{
				this.method_6();
				if (this.method_5())
				{
					return;
				}
				if (this.method_2())
				{
					return;
				}
				if (this.eftBulletClass.IsShotFinished)
				{
					if (this.gclass3977_0.IsArmed())
					{
						this.method_11(false);
						this.method_3();
					}
					else
					{
						UnityEngine.Object.Destroy(base.gameObject);
					}
					this.bool_0 = false;
				}
			}
			if (this.eftBulletClass.IsFlyingOutOfTime)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		// Token: 0x0601080E RID: 67598 RVA: 0x0062F384 File Offset: 0x0062D584
		public void method_1()
		{
			this.eftBulletClass = this.iSharedBallisticsCalculator.Shoot(this.rocketItemClass, base.transform.position, base.transform.forward, this.iplayer_0.ProfileId, this.weapon_0, 1f, 0, base.transform, false);
		}

		// Token: 0x0601080F RID: 67599 RVA: 0x0062F3DC File Offset: 0x0062D5DC
		public bool method_2()
		{
			BodyPartCollider bodyPartCollider = this.eftBulletClass.HittedBallisticCollider as BodyPartCollider;
			if (bodyPartCollider != null)
			{
				if (Singleton<GameWorld>.Instance is ClientLocalGameWorld)
				{
					this.method_7(bodyPartCollider, bodyPartCollider.Player, this.eftBulletClass);
				}
				this.eftBulletClass.HittedBallisticCollider = null;
				return true;
			}
			return false;
		}

		// Token: 0x06010810 RID: 67600 RVA: 0x0062F42C File Offset: 0x0062D62C
		public void method_3()
		{
			Vector3 vector = this.method_4();
			this.ienumerator_0 = this.gclass3980_0.Explode(vector);
			this.gclass3984_0.PlayExplosionSound(vector);
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			base.StartCoroutine(this.ienumerator_0);
		}

		// Token: 0x06010811 RID: 67601 RVA: 0x0062F47C File Offset: 0x0062D67C
		public Vector3 method_4()
		{
			for (int i = this.eftBulletClass.PositionHistory.Count - 1; i > 0; i--)
			{
				if (!Physics.CheckBox(this.eftBulletClass.PositionHistory[i], this.rocketItemClass.ExplosionSettings.ComputableUnitSettings.Size * 0.5f * Vector3.one, Quaternion.identity, LayerMaskClass.PlayerCollisionsMask))
				{
					return this.eftBulletClass.PositionHistory[i];
				}
			}
			return Vector3.zero;
		}

		// Token: 0x06010812 RID: 67602 RVA: 0x0062F50C File Offset: 0x0062D70C
		public bool method_5()
		{
			if (this.eftBulletClass.HittedBallisticCollider.gameObject.GetComponentInParent<WindowBreaker>() == null)
			{
				return false;
			}
			if (this.eftBulletClass.HittedBallisticCollider.TypeOfMaterial != MaterialType.Glass)
			{
				return false;
			}
			this.eftBulletClass.HittedBallisticCollider.ApplyHit(new DamageInfoStruct
			{
				DamageType = EDamageType.Blunt,
				HitPoint = this.eftBulletClass.HitPoint,
				Direction = this.eftBulletClass.CurrentVelocity
			}, ShotIdStruct.EMPTY_SHOT_ID);
			this.eftBulletClass.HittedBallisticCollider = null;
			return true;
		}

		// Token: 0x06010813 RID: 67603 RVA: 0x0022BB4F File Offset: 0x00229D4F
		public void method_6()
		{
			if (Singleton<GameWorld>.Instance is ClientLocalGameWorld && this.eftBulletClass.HittedBallisticCollider.HitType == EHitType.Btr)
			{
				BTRControllerClass btrController = Singleton<GameWorld>.Instance.BtrController;
				if (btrController == null)
				{
					return;
				}
				btrController.HitFromPlayer((Player)this.iplayer_0);
			}
		}

		// Token: 0x06010814 RID: 67604 RVA: 0x0062F5AC File Offset: 0x0062D7AC
		public void method_7(BodyPartCollider bodyPart, IPlayer player, EftBulletClass shot)
		{
			if (this.iplayer_0 == null || player == null)
			{
				return;
			}
			float damage = this.method_8(bodyPart, shot);
			DamageInfoStruct damageInfo = new DamageInfoStruct
			{
				DamageType = EDamageType.Bullet,
				Damage = damage,
				ArmorDamage = (float)this.rocketItemClass.ArmorDamage,
				PenetrationPower = (float)this.rocketItemClass.PenetrationPower,
				Direction = this.eftBulletClass.CurrentVelocity.normalized,
				HitCollider = bodyPart.Collider,
				HitNormal = shot.HitNormal,
				HitPoint = shot.HitPoint,
				HittedBallisticCollider = bodyPart,
				Player = Singleton<GameWorld>.Instance.GetEverExistedBridgeByProfileID(this.iplayer_0.ProfileId),
				Weapon = this.rocketItemClass,
				LightBleedingDelta = -10f,
				HeavyBleedingDelta = -10f
			};
			IPlayerOwner alivePlayerBridgeByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByProfileID(player.ProfileId);
			if (alivePlayerBridgeByProfileID == null)
			{
				return;
			}
			ArmorPlateCollider armorPlateCollider = bodyPart as ArmorPlateCollider;
			EArmorPlateCollider armorPlateCollider2 = (armorPlateCollider == null) ? ((EArmorPlateCollider)0) : armorPlateCollider.ArmorPlateColliderType;
			alivePlayerBridgeByProfileID.ApplyShot(damageInfo, bodyPart.BodyPartType, bodyPart.BodyPartColliderType, armorPlateCollider2, ShotIdStruct.EMPTY_SHOT_ID);
		}

		// Token: 0x06010815 RID: 67605 RVA: 0x0022BB8F File Offset: 0x00229D8F
		public float method_8(BodyPartCollider bodyPart, EftBulletClass shot)
		{
			if (bodyPart.IsHitToArmor(shot.HitPoint, shot.HitNormal, base.transform.forward))
			{
				return 0f;
			}
			return 1000f;
		}

		// Token: 0x06010816 RID: 67606 RVA: 0x0022BBBB File Offset: 0x00229DBB
		public void method_9()
		{
			this.gclass3980_0.OnExplosionCompleatedEvent += this.method_12;
		}

		// Token: 0x06010817 RID: 67607 RVA: 0x0022BBD4 File Offset: 0x00229DD4
		public void method_10()
		{
			if (this.gclass3980_0 != null)
			{
				this.gclass3980_0.OnExplosionCompleatedEvent -= this.method_12;
			}
		}

		// Token: 0x06010818 RID: 67608 RVA: 0x0062F6F0 File Offset: 0x0062D8F0
		public void method_11(bool visible)
		{
			foreach (MeshRenderer meshRenderer in this.rocketSettings_0.MeshRenderers)
			{
				meshRenderer.enabled = visible;
			}
		}

		// Token: 0x06010819 RID: 67609 RVA: 0x0022BBF5 File Offset: 0x00229DF5
		public void method_12()
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x0601081A RID: 67610 RVA: 0x0062F744 File Offset: 0x0062D944
		public void OnDestroy()
		{
			if (Singleton<AbstractGame>.Instantiated && Singleton<AbstractGame>.Instance.InRaid)
			{
				this.method_10();
				GClass3980 gclass = this.gclass3980_0;
				if (gclass != null)
				{
					gclass.Dispose();
				}
				RocketLauncherConeBlastClass rocketLauncherConeBlastClass = this.rocketLauncherConeBlastClass;
				if (rocketLauncherConeBlastClass != null)
				{
					rocketLauncherConeBlastClass.Dispose();
				}
				if (this.coroutine_0 != null)
				{
					base.StopCoroutine(this.coroutine_0);
					this.coroutine_0 = null;
				}
			}
		}

		// Token: 0x0400CB44 RID: 52036
		private IPlayer iplayer_0;

		// Token: 0x0400CB45 RID: 52037
		private RocketItemClass rocketItemClass;

		// Token: 0x0400CB46 RID: 52038
		private Weapon weapon_0;

		// Token: 0x0400CB47 RID: 52039
		private RocketSettings rocketSettings_0;

		// Token: 0x0400CB48 RID: 52040
		private GClass3980 gclass3980_0;

		// Token: 0x0400CB49 RID: 52041
		private RocketLauncherConeBlastClass rocketLauncherConeBlastClass;

		// Token: 0x0400CB4A RID: 52042
		private GClass3977 gclass3977_0;

		// Token: 0x0400CB4B RID: 52043
		private EftBulletClass eftBulletClass;

		// Token: 0x0400CB4C RID: 52044
		private GClass3984 gclass3984_0;

		// Token: 0x0400CB4D RID: 52045
		private bool bool_0;

		// Token: 0x0400CB4E RID: 52046
		private IEnumerator ienumerator_0;

		// Token: 0x0400CB4F RID: 52047
		private Coroutine coroutine_0;

		// Token: 0x0400CB50 RID: 52048
		[CompilerGenerated]
		private string string_0;

		// Token: 0x0400CB51 RID: 52049
		[CompilerGenerated]
		private RocketLauncherItemClass rocketLauncherItemClass;

		// Token: 0x0400CB52 RID: 52050
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400CB53 RID: 52051
		private ISharedBallisticsCalculator iSharedBallisticsCalculator;
	}
}

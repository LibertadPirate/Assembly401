using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using Systems.Effects;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling.Client
{
	// Token: 0x02000E68 RID: 3688
	public class ArtilleryProjectileClient : MonoBehaviour
	{
		// Token: 0x06007227 RID: 29223 RVA: 0x001C498A File Offset: 0x001C2B8A
		public ArtilleryProjectileClient()
		{
			this.mineDataClass = new MineDataClass();
		}

		// Token: 0x06007228 RID: 29224 RVA: 0x001C499D File Offset: 0x001C2B9D
		public void Init(int projectileId, bool hasAuthority)
		{
			this.bool_1 = hasAuthority;
			this.id = projectileId;
			this.bool_0 = true;
			base.gameObject.SetActive(true);
		}

		// Token: 0x06007229 RID: 29225 RVA: 0x001C49C0 File Offset: 0x001C2BC0
		public void Deinit()
		{
			this.id = 0;
			this.bool_0 = false;
			this.vector3_0 = Vector3.zero;
			base.gameObject.SetActive(false);
		}

		// Token: 0x0600722A RID: 29226 RVA: 0x001C49E7 File Offset: 0x001C2BE7
		public void Update()
		{
			if (this.bool_0)
			{
				this.method_0();
			}
		}

		// Token: 0x0600722B RID: 29227 RVA: 0x001C49F7 File Offset: 0x001C2BF7
		public void SyncProjectileState(ref ArtilleryPacketStruct packet)
		{
			this.vector3_0 = packet.position;
			if (packet.explosion)
			{
				this.method_1();
			}
		}

		// Token: 0x0600722C RID: 29228 RVA: 0x0044ECB0 File Offset: 0x0044CEB0
		public void method_0()
		{
			Vector3 vector = Vector3.Lerp(base.transform.position, this.vector3_0, 0.3f);
			base.transform.LookAt(vector);
			base.transform.position = vector;
		}

		// Token: 0x0600722D RID: 29229 RVA: 0x0044ECF4 File Offset: 0x0044CEF4
		public void method_1()
		{
			base.transform.position = this.vector3_0;
			Singleton<Effects>.Instance.EmitGrenade("Artillery_mine", this.vector3_0, Vector3.up, 1f);
			this.method_2(this.mineDataClass, base.transform.position, ArtilleryProjectileClient.lazy_0.Value);
			Action<ArtilleryProjectileClient> explosionEvent = this.ExplosionEvent;
			if (explosionEvent != null)
			{
				explosionEvent(this);
			}
			this.Deinit();
		}

		// Token: 0x0600722E RID: 29230 RVA: 0x0044ED6C File Offset: 0x0044CF6C
		public void method_2(MineDataClass mineData, Vector3 explosionPosition, ISharedBallisticsCalculator ballisticsCalculator)
		{
			if (mineData.IsDummy)
			{
				return;
			}
			if (this.bool_1)
			{
				return;
			}
			mineData.Explosion(explosionPosition, null, ballisticsCalculator, null, new Func<DamageInfoStruct>(this.method_3), mineData.GetDirectionalDamageMultiplier, mineData.GetDirectionalDamageAngle, new Vector3?(base.transform.forward), false);
		}

		// Token: 0x0600722F RID: 29231 RVA: 0x001C4A13 File Offset: 0x001C2C13
		public void SetExplosiveItemParams(BackendConfigSettingsClass.ArtilleryProjectileExplosionParams explosiveParams)
		{
			this.mineDataClass.SetExplosiveItemParams(explosiveParams);
		}

		// Token: 0x06007230 RID: 29232 RVA: 0x0044EDC0 File Offset: 0x0044CFC0
		public DamageInfoStruct method_3()
		{
			return new DamageInfoStruct
			{
				DamageType = EDamageType.Artillery,
				ArmorDamage = this.mineDataClass.ArmorDamage,
				StaminaBurnRate = this.mineDataClass.StaminaBurnRate,
				PenetrationPower = this.mineDataClass.PenetrationPower,
				Direction = Vector3.zero,
				Player = null,
				IsForwardHit = true
			};
		}

		// Token: 0x0400632D RID: 25389
		public int id;

		// Token: 0x0400632E RID: 25390
		public Action<ArtilleryProjectileClient> ExplosionEvent;

		// Token: 0x0400632F RID: 25391
		private Vector3 vector3_0;

		// Token: 0x04006330 RID: 25392
		private bool bool_0;

		// Token: 0x04006331 RID: 25393
		private const float float_0 = 0.3f;

		// Token: 0x04006332 RID: 25394
		private const string string_0 = "Artillery_mine";

		// Token: 0x04006333 RID: 25395
		private MineDataClass mineDataClass;

		// Token: 0x04006334 RID: 25396
		private bool bool_1;

		// Token: 0x04006335 RID: 25397
		private static Lazy<ISharedBallisticsCalculator> lazy_0 = new Lazy<ISharedBallisticsCalculator>(new Func<ISharedBallisticsCalculator>(ArtilleryProjectileClient.Class1003.class1003_0.method_0));

		// Token: 0x0200282B RID: 10283
		[CompilerGenerated]
		[Serializable]
		public class Class1003
		{
			// Token: 0x06011F2E RID: 73518 RVA: 0x0023B17F File Offset: 0x0023937F
			public ISharedBallisticsCalculator method_0()
			{
				return Singleton<GInterface169>.Instance.CreateBallisticCalculator(0);
			}

			// Token: 0x0400E765 RID: 59237
			public static readonly ArtilleryProjectileClient.Class1003 class1003_0 = new ArtilleryProjectileClient.Class1003();
		}
	}
}

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using Systems.Effects;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001113 RID: 4371
	public class GrenadeCartridge : Throwable
	{
		// Token: 0x140001DB RID: 475
		// (add) Token: 0x06008856 RID: 34902 RVA: 0x00495000 File Offset: 0x00493200
		// (remove) Token: 0x06008857 RID: 34903 RVA: 0x00495038 File Offset: 0x00493238
		public event GrenadeCartridge.GDelegate69 BlowUpEvent
		{
			[CompilerGenerated]
			add
			{
				GrenadeCartridge.GDelegate69 gdelegate = this.gdelegate69_0;
				GrenadeCartridge.GDelegate69 gdelegate2;
				do
				{
					gdelegate2 = gdelegate;
					GrenadeCartridge.GDelegate69 value2 = (GrenadeCartridge.GDelegate69)Delegate.Combine(gdelegate2, value);
					gdelegate = Interlocked.CompareExchange<GrenadeCartridge.GDelegate69>(ref this.gdelegate69_0, value2, gdelegate2);
				}
				while (gdelegate != gdelegate2);
			}
			[CompilerGenerated]
			remove
			{
				GrenadeCartridge.GDelegate69 gdelegate = this.gdelegate69_0;
				GrenadeCartridge.GDelegate69 gdelegate2;
				do
				{
					gdelegate2 = gdelegate;
					GrenadeCartridge.GDelegate69 value2 = (GrenadeCartridge.GDelegate69)Delegate.Remove(gdelegate2, value);
					gdelegate = Interlocked.CompareExchange<GrenadeCartridge.GDelegate69>(ref this.gdelegate69_0, value2, gdelegate2);
				}
				while (gdelegate != gdelegate2);
			}
		}

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x06008858 RID: 34904 RVA: 0x001D2CDA File Offset: 0x001D0EDA
		public override int Id
		{
			get
			{
				return this.ammoItemClass.Id.GetStableHashCode();
			}
		}

		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x06008859 RID: 34905 RVA: 0x001D2CEC File Offset: 0x001D0EEC
		public override bool HasNetData
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600885A RID: 34906 RVA: 0x001D2CEF File Offset: 0x001D0EEF
		public void Awake()
		{
		}

		// Token: 0x0600885B RID: 34907 RVA: 0x00495070 File Offset: 0x00493270
		public void Init(Player player, AmmoItemClass grenadeCartridgeAmmo, Item weapon)
		{
			this.ammoItemClass = grenadeCartridgeAmmo;
			this.item_0 = weapon;
			this.player_0 = player;
			CapsuleCollider capsuleCollider = base.gameObject.AddComponent<CapsuleCollider>();
			capsuleCollider.radius = 0.03f;
			capsuleCollider.center = new Vector3(0f, 0f, -0.005f);
			capsuleCollider.height = 0.12f;
			capsuleCollider.direction = 2;
			this.Rigidbody = base.gameObject.GetComponent<Rigidbody>();
			if (this.Rigidbody == null)
			{
				this.Rigidbody = base.gameObject.AddComponent<Rigidbody>();
			}
			EFTPhysicsClass.GClass745.SupportRigidbody(this.Rigidbody, 1f, null);
			this.Rigidbody.isKinematic = false;
			this.Rigidbody.mass = this.ammoItemClass.TotalWeight;
			this.Rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
			this.weaponSounds_0 = Singleton<IEasyAssets>.Instance.InstantiateAsset("assets/content/audio/prefabs/shells/weaponsounds.bundle");
			this.bool_2 = false;
			base.enabled = true;
		}

		// Token: 0x0600885C RID: 34908 RVA: 0x001D2CF1 File Offset: 0x001D0EF1
		public void Launch()
		{
			this.Rigidbody.velocity = 76f * base.transform.forward;
		}

		// Token: 0x0600885D RID: 34909 RVA: 0x00495168 File Offset: 0x00493368
		public void method_2()
		{
			Singleton<Effects>.Instance.Emit("Grenade_indoor", base.transform.position, Vector3.up);
			if (this.gdelegate69_0 != null)
			{
				this.gdelegate69_0(this.player_0, this.ammoItemClass, this.item_0, base.transform.position, this);
			}
			AssetPoolObject.ReturnToPool(base.gameObject, false);
			base.enabled = false;
			Singleton<BetterAudio>.Instance.PlayAtPoint(base.transform.position, this.weaponSounds_0.GrenadeDropSoundBank, CameraClass.Instance.Distance(base.transform.position), 1f, -1f, EnvironmentType.Outdoor, EOcclusionTest.None, true, false);
		}

		// Token: 0x0600885E RID: 34910 RVA: 0x001D2D13 File Offset: 0x001D0F13
		public void OnCollisionEnter(Collision collision)
		{
			if (!base.enabled)
			{
				return;
			}
			this.bool_2 = true;
		}

		// Token: 0x0600885F RID: 34911 RVA: 0x001D2D25 File Offset: 0x001D0F25
		public void Update()
		{
			if (this.bool_2)
			{
				this.method_2();
				this.bool_2 = false;
			}
		}

		// Token: 0x04007192 RID: 29074
		private Player player_0;

		// Token: 0x04007193 RID: 29075
		private AmmoItemClass ammoItemClass;

		// Token: 0x04007194 RID: 29076
		private Item item_0;

		// Token: 0x04007195 RID: 29077
		[CompilerGenerated]
		private GrenadeCartridge.GDelegate69 gdelegate69_0;

		// Token: 0x04007196 RID: 29078
		private bool bool_2;

		// Token: 0x04007197 RID: 29079
		private WeaponSounds weaponSounds_0;

		// Token: 0x04007198 RID: 29080
		private const float float_3 = 76f;

		// Token: 0x02002A11 RID: 10769
		// (Invoke) Token: 0x06012887 RID: 75911
		public delegate void GDelegate69(Player player, AmmoItemClass grenade, Item weapon, Vector3 position, GrenadeCartridge grenadeCartridge);
	}
}

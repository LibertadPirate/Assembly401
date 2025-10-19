using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.AssetsManager
{
	// Token: 0x020020E5 RID: 8421
	[DisallowMultipleComponent]
	public class AmmoPoolObject : AssetPoolObject
	{
		// Token: 0x17002B7D RID: 11133
		// (get) Token: 0x06010751 RID: 67409 RVA: 0x0022B377 File Offset: 0x00229577
		// (set) Token: 0x06010752 RID: 67410 RVA: 0x0022B37F File Offset: 0x0022957F
		public bool ShouldBeDestroyed { get; set; }

		// Token: 0x06010753 RID: 67411 RVA: 0x0062D188 File Offset: 0x0062B388
		public override void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AssetPoolAbstractClass<TAssetPoolObject> assetsPoolParent)
		{
			base.OnCreatePoolObject<TAssetPoolObject>(assetsPoolParent);
			this.Shell = base.gameObject.AddComponent<Shell>();
			this.Shell.SetCaliber(this._caliber);
			this.list_0 = new List<Transform>();
			this.list_1 = new List<Transform>();
			TransformHelperClass.smethod_3(base.transform, "full", this.list_0, true, Array.Empty<string>());
			TransformHelperClass.smethod_3(base.transform, "shell", this.list_1, true, Array.Empty<string>());
			this.SetUsed(false);
			base.enabled = false;
			this.method_1();
		}

		// Token: 0x06010754 RID: 67412 RVA: 0x0062D224 File Offset: 0x0062B424
		public void method_1()
		{
			base.gameObject.layer = LayerMaskClass.ShellsLayer;
			for (int i = 0; i < this.list_0.Count; i++)
			{
				this.list_0[i].gameObject.layer = LayerMaskClass.ShellsLayer;
			}
			for (int j = 0; j < this.list_1.Count; j++)
			{
				this.list_1[j].gameObject.layer = LayerMaskClass.ShellsLayer;
			}
		}

		// Token: 0x06010755 RID: 67413 RVA: 0x0022B388 File Offset: 0x00229588
		public override void ReturnToPool()
		{
			this.method_2();
			this.method_1();
			this.ShouldBeDestroyed = false;
			base.ReturnToPool();
		}

		// Token: 0x06010756 RID: 67414 RVA: 0x0022B3A3 File Offset: 0x002295A3
		public void method_2()
		{
			this.Shell.CollisionListener = null;
			base.enabled = false;
			this.Shell.DisablePhysics();
		}

		// Token: 0x06010757 RID: 67415 RVA: 0x0022B3C3 File Offset: 0x002295C3
		public void EnablePhysics(Vector3 force, Vector3 torque, Vector3 parentForce, Vector3 weaponForward)
		{
			this.Shell.ActivatePhysics(base.transform.position, base.transform.rotation * force + parentForce, torque, weaponForward);
		}

		// Token: 0x06010758 RID: 67416 RVA: 0x0062D2A4 File Offset: 0x0062B4A4
		public void SetUsed(bool isUsed)
		{
			if (this.list_1 != null && this.list_0 != null)
			{
				if (this.list_1.Count == 0)
				{
					TransformHelperClass.smethod_3(base.transform, "shell", this.list_1, false, Array.Empty<string>());
				}
				if (this.list_0.Count == 0)
				{
					TransformHelperClass.smethod_3(base.transform, "full", this.list_0, false, Array.Empty<string>());
				}
				for (int i = 0; i < this.list_1.Count; i++)
				{
					this.list_1[i].gameObject.SetActive(isUsed);
				}
				for (int j = 0; j < this.list_0.Count; j++)
				{
					this.list_0[j].gameObject.SetActive(!isUsed);
				}
				return;
			}
		}

		// Token: 0x06010759 RID: 67417 RVA: 0x0022B3F5 File Offset: 0x002295F5
		public void StartAutoDestroyCountDown(float countdownTime = 1f)
		{
			this.float_0 = countdownTime;
			base.enabled = true;
		}

		// Token: 0x0601075A RID: 67418 RVA: 0x0062D37C File Offset: 0x0062B57C
		public void Update()
		{
			if (this.float_0 < -10f)
			{
				return;
			}
			this.float_0 -= Time.deltaTime;
			if (this.float_0 < 0f)
			{
				this.float_0 = -100f;
				this.ShouldBeDestroyed = true;
			}
		}

		// Token: 0x0400CAC8 RID: 51912
		public Shell Shell;

		// Token: 0x0400CAC9 RID: 51913
		private List<Transform> list_0;

		// Token: 0x0400CACA RID: 51914
		private List<Transform> list_1;

		// Token: 0x0400CACB RID: 51915
		[SerializeField]
		private ECaliber _caliber;

		// Token: 0x0400CACC RID: 51916
		[CompilerGenerated]
		private bool bool_3;

		// Token: 0x0400CACD RID: 51917
		private float float_0 = -100f;
	}
}

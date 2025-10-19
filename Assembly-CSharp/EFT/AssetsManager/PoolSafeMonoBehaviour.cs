using System;
using UnityEngine;

namespace EFT.AssetsManager
{
	// Token: 0x020020F2 RID: 8434
	public abstract class PoolSafeMonoBehaviour : MonoBehaviour, GInterface504
	{
		// Token: 0x060107D8 RID: 67544 RVA: 0x0022B82B File Offset: 0x00229A2B
		public void method_0()
		{
			if (this.OriginalState == null)
			{
				this.OriginalState = new GClass807();
				this.OriginalState.StoreState(this, PoolSafeMonoBehaviour.ExcludedBaseClasses);
			}
		}

		// Token: 0x060107D9 RID: 67545 RVA: 0x0022B851 File Offset: 0x00229A51
		public virtual void OnCreatePoolRoleModel(AssetPoolObject assetPoolObject)
		{
			this.method_0();
		}

		// Token: 0x060107DA RID: 67546 RVA: 0x0022B859 File Offset: 0x00229A59
		public virtual void OnCreatePoolObject(AssetPoolObject assetPoolObject)
		{
			this.method_0();
		}

		// Token: 0x060107DB RID: 67547 RVA: 0x0022B861 File Offset: 0x00229A61
		public virtual void OnGetFromPool(AssetPoolObject assetPoolObject)
		{
		}

		// Token: 0x060107DC RID: 67548 RVA: 0x0022B863 File Offset: 0x00229A63
		public virtual void OnReturnToPool(AssetPoolObject assetPoolObject)
		{
			this.OriginalState.RestoreState(this);
		}

		// Token: 0x060107DD RID: 67549 RVA: 0x0062EAEC File Offset: 0x0062CCEC
		public virtual void InheritRoleModelData(GInterface504 roleModel)
		{
			PoolSafeMonoBehaviour poolSafeMonoBehaviour = roleModel as PoolSafeMonoBehaviour;
			this.OriginalState = poolSafeMonoBehaviour.OriginalState;
		}

		// Token: 0x060107DE RID: 67550 RVA: 0x0022B871 File Offset: 0x00229A71
		public PoolSafeMonoBehaviour()
		{
		}

		// Token: 0x17002B9E RID: 11166
		// (get) Token: 0x060107E0 RID: 67552 RVA: 0x0022B893 File Offset: 0x00229A93
		// (set) Token: 0x060107E1 RID: 67553 RVA: 0x0022B89B File Offset: 0x00229A9B
		public bool enabled
		{
			get
			{
				return base.enabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		// Token: 0x0400CB07 RID: 51975
		[GAttribute9]
		public GClass807 OriginalState;

		// Token: 0x0400CB08 RID: 51976
		public static readonly Type[] ExcludedBaseClasses = new Type[]
		{
			typeof(UnityEngine.Object)
		};
	}
}

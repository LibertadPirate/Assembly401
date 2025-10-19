using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C67 RID: 3175
	public class GPUInstancerInstanceRemover : MonoBehaviour
	{
		// Token: 0x0600626E RID: 25198 RVA: 0x001B9885 File Offset: 0x001B7A85
		public void Reset()
		{
			this.selectedColliders = new List<Collider>(base.GetComponentsInChildren<Collider>());
		}

		// Token: 0x0600626F RID: 25199 RVA: 0x00412AB0 File Offset: 0x00410CB0
		public void Start()
		{
			foreach (GPUInstancerManager gpuinstancerManager in GPUInstancerManager.activeManagerList)
			{
				if ((this.removeFromDetailManagers || !(gpuinstancerManager is GPUInstancerDetailManager)) && (this.removeFromTreeManagers || !(gpuinstancerManager is GPUInstancerTreeManager)) && (this.removeFromPrefabManagers || !(gpuinstancerManager is GPUInstancerPrefabManager)))
				{
					foreach (Collider collider in this.selectedColliders)
					{
						if (this.useBounds)
						{
							GClass1257.RemoveInstancesInsideBounds(gpuinstancerManager, collider.bounds, this.offset, this.onlyRemoveSelectedPrototypes ? this.selectedPrototypes : null);
						}
						else
						{
							GClass1257.RemoveInstancesInsideCollider(gpuinstancerManager, collider, this.offset, this.onlyRemoveSelectedPrototypes ? this.selectedPrototypes : null);
						}
					}
				}
			}
		}

		// Token: 0x06006270 RID: 25200 RVA: 0x001B9898 File Offset: 0x001B7A98
		public void Update()
		{
			if (this.removeAtUpdate)
			{
				this.Start();
			}
		}

		// Token: 0x040057C9 RID: 22473
		public bool useBounds;

		// Token: 0x040057CA RID: 22474
		public List<Collider> selectedColliders;

		// Token: 0x040057CB RID: 22475
		public bool removeFromDetailManagers = true;

		// Token: 0x040057CC RID: 22476
		public bool removeFromTreeManagers = true;

		// Token: 0x040057CD RID: 22477
		public bool removeFromPrefabManagers = true;

		// Token: 0x040057CE RID: 22478
		public bool removeAtUpdate;

		// Token: 0x040057CF RID: 22479
		public float offset;

		// Token: 0x040057D0 RID: 22480
		public bool onlyRemoveSelectedPrototypes;

		// Token: 0x040057D1 RID: 22481
		public List<GPUInstancerPrototype> selectedPrototypes;
	}
}

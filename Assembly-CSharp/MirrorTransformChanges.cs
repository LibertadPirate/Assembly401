using System;
using UnityEngine;

// Token: 0x020005DD RID: 1501
public class MirrorTransformChanges : MonoBehaviour
{
	// Token: 0x060030FF RID: 12543 RVA: 0x00335068 File Offset: 0x00333268
	public void LateUpdate()
	{
		if (this.RoleModel != null && this.RoleModel.hasChanged)
		{
			base.transform.SetPositionAndRotation(this.RoleModel.position, this.RoleModel.rotation);
			base.transform.localScale = this.RoleModel.localScale;
			if (this.colliderSyncInPhysics != null && this.colliderSyncInPhysics.Length != 0)
			{
				EFTPhysicsClass.ColliderSync[] array = this.colliderSyncInPhysics;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Sync();
				}
			}
			this.RoleModel.hasChanged = false;
		}
	}

	// Token: 0x040026A0 RID: 9888
	public Transform RoleModel;

	// Token: 0x040026A1 RID: 9889
	public EFTPhysicsClass.ColliderSync[] colliderSyncInPhysics;
}

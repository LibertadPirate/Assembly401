using System;
using UnityEngine;

// Token: 0x020008C7 RID: 2247
public class MuzzleSystem : ComponentSystem<MuzzleManager, MuzzleSystem>
{
	// Token: 0x17000AD6 RID: 2774
	// (get) Token: 0x060048DD RID: 18653 RVA: 0x001A84AD File Offset: 0x001A66AD
	public override bool HasUpdate
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000AD7 RID: 2775
	// (get) Token: 0x060048DE RID: 18654 RVA: 0x001A84B0 File Offset: 0x001A66B0
	public override bool HasLateUpdate
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060048DF RID: 18655 RVA: 0x001A84B3 File Offset: 0x001A66B3
	public override void UpdateComponent(MuzzleManager component)
	{
		component.ManualUpdate();
	}

	// Token: 0x060048E0 RID: 18656 RVA: 0x001A84BB File Offset: 0x001A66BB
	public override void LateUpdate()
	{
		this.camera_0 = CameraClass.Instance.Camera;
		if (this.camera_0 == null)
		{
			this.camera_0 = Camera.main;
		}
		base.LateUpdate();
	}

	// Token: 0x060048E1 RID: 18657 RVA: 0x001A84EC File Offset: 0x001A66EC
	public override void LateUpdateComponent(MuzzleManager component)
	{
		component.ManualLateUpdate();
		component.LateUpdateMuzzleEffectsValues(this.camera_0);
	}

	// Token: 0x04003E7F RID: 15999
	private Camera camera_0;
}

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x020007EC RID: 2028
[RequireComponent(typeof(LineRenderer))]
public class SightingCartridge : MonoBehaviour
{
	// Token: 0x060042CC RID: 17100 RVA: 0x00377140 File Offset: 0x00375340
	public Task Start()
	{
		SightingCartridge.Struct140 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.sightingCartridge_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<SightingCartridge.Struct140>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060042CD RID: 17101 RVA: 0x00377184 File Offset: 0x00375384
	public void Update()
	{
		if (this.WeaponHierarchy != null)
		{
			this.method_0(this.WeaponHierarchy);
			this.WeaponHierarchy = null;
		}
		if (this.transform_0 != null)
		{
			this.lineRenderer_0.SetPosition(0, this.transform_0.position);
			this.lineRenderer_0.SetPosition(1, this.transform_0.position - this.transform_0.up * 600f);
			Vector3 direction = -this.transform_0.up;
			RaycastHit raycastHit;
			if (Physics.Raycast(this.transform_0.position, direction, out raycastHit, 600f))
			{
				this.gameObject_0.transform.position = raycastHit.point;
				this.gameObject_0.transform.localScale = new Vector3(this.GizmoSize, this.GizmoSize, this.GizmoSize);
			}
		}
	}

	// Token: 0x060042CE RID: 17102 RVA: 0x001A417F File Offset: 0x001A237F
	public void method_0(Transform hier)
	{
		this.transform_0 = TransformHelperClass.FindTransformRecursive(hier, "fireport", false);
	}

	// Token: 0x0400368D RID: 13965
	public Transform WeaponHierarchy;

	// Token: 0x0400368E RID: 13966
	private Transform transform_0;

	// Token: 0x0400368F RID: 13967
	private Vector3 vector3_0;

	// Token: 0x04003690 RID: 13968
	private LineRenderer lineRenderer_0;

	// Token: 0x04003691 RID: 13969
	public float GizmoSize = 0.1f;

	// Token: 0x04003692 RID: 13970
	private GameObject gameObject_0;

	// Token: 0x04003693 RID: 13971
	private static readonly int int_0 = Shader.PropertyToID("_Color");
}

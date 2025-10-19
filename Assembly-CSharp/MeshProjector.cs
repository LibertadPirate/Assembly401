using System;
using UnityEngine;

// Token: 0x02000973 RID: 2419
[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter))]
public class MeshProjector : MonoBehaviour
{
	// Token: 0x04004604 RID: 17924
	private LayerMask layerMask_0 = -1;

	// Token: 0x04004605 RID: 17925
	[SerializeField]
	[Range(0f, 1f)]
	private float _offset = 0.05f;

	// Token: 0x04004606 RID: 17926
	[SerializeField]
	private float _raycastOffset = 10f;

	// Token: 0x04004607 RID: 17927
	[HideInInspector]
	public bool UpdateByTimer;

	// Token: 0x04004608 RID: 17928
	[HideInInspector]
	public float UpdateTime = 2f;

	// Token: 0x04004609 RID: 17929
	private Transform transform_0;

	// Token: 0x0400460A RID: 17930
	private MeshFilter meshFilter_0;

	// Token: 0x0400460B RID: 17931
	private const float float_0 = 50f;

	// Token: 0x0400460C RID: 17932
	private float float_1;

	// Token: 0x0400460D RID: 17933
	public static Action<int> OnMeshUpdated;
}

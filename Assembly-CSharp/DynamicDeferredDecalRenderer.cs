using System;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using UnityEngine;

// Token: 0x02000874 RID: 2164
public class DynamicDeferredDecalRenderer : MonoBehaviour
{
	// Token: 0x17000A90 RID: 2704
	// (get) Token: 0x060045EF RID: 17903 RVA: 0x001A6374 File Offset: 0x001A4574
	// (set) Token: 0x060045F0 RID: 17904 RVA: 0x001A637C File Offset: 0x001A457C
	public Material DecalMaterial { get; set; }

	// Token: 0x17000A91 RID: 2705
	// (get) Token: 0x060045F1 RID: 17905 RVA: 0x001A6385 File Offset: 0x001A4585
	public Matrix4x4 ModelMatrix
	{
		get
		{
			return base.transform.localToWorldMatrix;
		}
	}

	// Token: 0x17000A92 RID: 2706
	// (get) Token: 0x060045F2 RID: 17906 RVA: 0x001A6392 File Offset: 0x001A4592
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x17000A93 RID: 2707
	// (get) Token: 0x060045F3 RID: 17907 RVA: 0x001A639F File Offset: 0x001A459F
	// (set) Token: 0x060045F4 RID: 17908 RVA: 0x001A63A7 File Offset: 0x001A45A7
	public Transform TransformHelper { get; set; }

	// Token: 0x17000A94 RID: 2708
	// (get) Token: 0x060045F5 RID: 17909 RVA: 0x001A63B0 File Offset: 0x001A45B0
	// (set) Token: 0x060045F6 RID: 17910 RVA: 0x001A63B8 File Offset: 0x001A45B8
	public GameObject GameObjectHelper { get; set; }

	// Token: 0x17000A95 RID: 2709
	// (get) Token: 0x060045F7 RID: 17911 RVA: 0x001A63C1 File Offset: 0x001A45C1
	// (set) Token: 0x060045F8 RID: 17912 RVA: 0x001A63C9 File Offset: 0x001A45C9
	public int CullingGroupSphereIndex { get; set; }

	// Token: 0x060045F9 RID: 17913 RVA: 0x001A63D2 File Offset: 0x001A45D2
	public void Init(Material mat, Mesh mesh, Vector3 projectionDirection, Vector4 uvStartEnd, bool tiled, int cullingGroupIndex)
	{
		this.DecalMaterial = (tiled ? new Material(mat) : mat);
		this.CullingGroupSphereIndex = cullingGroupIndex;
		this.DecalMaterial.SetVector(DynamicDeferredDecalRenderer.int_1, uvStartEnd);
	}

	// Token: 0x060045FA RID: 17914 RVA: 0x00387244 File Offset: 0x00385444
	public bool ManualUpdate()
	{
		if (!(this.TransformHelper == null) && this.TransformHelper.hasChanged)
		{
			base.transform.position = this.TransformHelper.position;
			base.transform.rotation = this.TransformHelper.rotation;
			this.TransformHelper.hasChanged = false;
			return true;
		}
		return false;
	}

	// Token: 0x04003A76 RID: 14966
	[CompilerGenerated]
	private Material material_0;

	// Token: 0x04003A77 RID: 14967
	[CompilerGenerated]
	private Transform transform_0;

	// Token: 0x04003A78 RID: 14968
	[CompilerGenerated]
	private GameObject gameObject_0;

	// Token: 0x04003A79 RID: 14969
	[CompilerGenerated]
	private int int_0;

	// Token: 0x04003A7A RID: 14970
	private Action<BallisticCollider> action_0;

	// Token: 0x04003A7B RID: 14971
	private static readonly int int_1 = Shader.PropertyToID("_UvStartEnd");
}

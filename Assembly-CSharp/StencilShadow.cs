using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020008AC RID: 2220
[DisallowMultipleComponent]
[ExecuteInEditMode]
[GAttribute8(-100)]
public class StencilShadow : MonoBehaviour
{
	// Token: 0x17000ACE RID: 2766
	// (get) Token: 0x0600484F RID: 18511 RVA: 0x001A7F07 File Offset: 0x001A6107
	// (set) Token: 0x06004850 RID: 18512 RVA: 0x001A7F0F File Offset: 0x001A610F
	public Renderer Renderer { get; set; }

	// Token: 0x17000ACF RID: 2767
	// (get) Token: 0x06004851 RID: 18513 RVA: 0x001A7F18 File Offset: 0x001A6118
	// (set) Token: 0x06004852 RID: 18514 RVA: 0x001A7F20 File Offset: 0x001A6120
	public virtual Bounds Bounds { get; set; }

	// Token: 0x17000AD0 RID: 2768
	// (get) Token: 0x06004853 RID: 18515 RVA: 0x001A7F29 File Offset: 0x001A6129
	public int ActualDrawPriority
	{
		get
		{
			return this._drawPriority;
		}
	}

	// Token: 0x06004854 RID: 18516 RVA: 0x003991FC File Offset: 0x003973FC
	[ContextMenu("Awake")]
	public void Awake()
	{
		if (this.Culling != null)
		{
			this.Culling.Update();
		}
		MeshFilter component = base.GetComponent<MeshFilter>();
		if (component != null)
		{
			this.mesh_0 = component.sharedMesh;
		}
		this.Renderer = base.GetComponent<Renderer>();
		if (this.Renderer == null)
		{
			return;
		}
		this.Bounds = this.Renderer.bounds;
		if (!base.isActiveAndEnabled)
		{
			return;
		}
		AmbientLight.AddStencilShadow(this);
	}

	// Token: 0x06004855 RID: 18517 RVA: 0x001A7F31 File Offset: 0x001A6131
	public void OnEnable()
	{
		this.Awake();
	}

	// Token: 0x06004856 RID: 18518 RVA: 0x001A7F39 File Offset: 0x001A6139
	public void OnDisable()
	{
		AmbientLight.RemoveStencilShadow(this);
	}

	// Token: 0x06004857 RID: 18519 RVA: 0x001A7F41 File Offset: 0x001A6141
	public void OnValidate()
	{
		this.Awake();
	}

	// Token: 0x06004858 RID: 18520 RVA: 0x001A7F49 File Offset: 0x001A6149
	public void OnDestroy()
	{
		AmbientLight.RemoveStencilShadow(this);
	}

	// Token: 0x04003DB6 RID: 15798
	public Color Ambient = new Color(0f, 0f, 0f, 1f);

	// Token: 0x04003DB7 RID: 15799
	public AmbientLight.CullingSettings Culling;

	// Token: 0x04003DB8 RID: 15800
	[CompilerGenerated]
	private Renderer renderer_0;

	// Token: 0x04003DB9 RID: 15801
	[CompilerGenerated]
	private Bounds bounds_0;

	// Token: 0x04003DBA RID: 15802
	public int DesiredDrawPriority = -1;

	// Token: 0x04003DBB RID: 15803
	[Range(0f, 1f)]
	public float FogAttenuation;

	// Token: 0x04003DBC RID: 15804
	[SerializeField]
	[HideInInspector]
	private int _drawPriority = -1;

	// Token: 0x04003DBD RID: 15805
	private Mesh mesh_0;
}

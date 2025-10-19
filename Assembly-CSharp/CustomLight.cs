using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008B2 RID: 2226
[ExecuteInEditMode]
[RequireComponent(typeof(Renderer))]
public class CustomLight : MonoBehaviour, GInterface51
{
	// Token: 0x06004886 RID: 18566 RVA: 0x001A80EF File Offset: 0x001A62EF
	public void Awake()
	{
		this.renderer_0 = base.GetComponent<Renderer>();
		this.renderer_0.enabled = false;
		LightManager.Add(this);
	}

	// Token: 0x06004887 RID: 18567 RVA: 0x001A810F File Offset: 0x001A630F
	public Renderer method_0()
	{
		if (this.renderer_0 != null)
		{
			return this.renderer_0;
		}
		this.renderer_0 = base.GetComponent<Renderer>();
		return this.renderer_0;
	}

	// Token: 0x06004888 RID: 18568 RVA: 0x001A8138 File Offset: 0x001A6338
	public void OnEnable()
	{
		LightManager.Add(this);
	}

	// Token: 0x06004889 RID: 18569 RVA: 0x001A8140 File Offset: 0x001A6340
	public void OnDisable()
	{
		LightManager.Remove(this);
	}

	// Token: 0x0600488A RID: 18570 RVA: 0x001A8148 File Offset: 0x001A6348
	public void OnDestroy()
	{
		this.OnDisable();
	}

	// Token: 0x0600488B RID: 18571 RVA: 0x001A8150 File Offset: 0x001A6350
	public void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, GClass842.True ? "AreaLight Gizmo" : "PointLight Gizmo", true);
	}

	// Token: 0x0600488C RID: 18572 RVA: 0x001A8176 File Offset: 0x001A6376
	public void Draw(CommandBuffer buffer, Plane[] frustrumPlanes, Camera cam)
	{
		if (!GeometryUtility.TestPlanesAABB(frustrumPlanes, this.renderer_0.bounds))
		{
			return;
		}
		buffer.DrawRenderer(this.renderer_0, this.renderer_0.sharedMaterial);
	}

	// Token: 0x04003E0B RID: 15883
	private Renderer renderer_0;
}

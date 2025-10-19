using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000957 RID: 2391
[ExecuteInEditMode]
[RequireComponent(typeof(Collider))]
public class RendererSelectorTest : MonoBehaviour
{
	// Token: 0x06004DBC RID: 19900 RVA: 0x001ABC54 File Offset: 0x001A9E54
	public void Awake()
	{
		this.collider_0 = base.GetComponent<Collider>();
	}

	// Token: 0x06004DBD RID: 19901 RVA: 0x001ABC62 File Offset: 0x001A9E62
	public void Update()
	{
		if (this.collider_0 == null)
		{
			return;
		}
		if (this._updateRendersEveryFrame)
		{
			this.method_0();
		}
		if (this._updatePlanesEveryFrame)
		{
			this.method_1();
		}
		if (this._updateSelectionEveryFrame)
		{
			this.method_2();
		}
	}

	// Token: 0x06004DBE RID: 19902 RVA: 0x003B6734 File Offset: 0x003B4934
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
		foreach (Renderer renderer in this._selectedRenderers)
		{
			Gizmos.DrawCube(renderer.bounds.center, renderer.bounds.size);
		}
	}

	// Token: 0x06004DBF RID: 19903 RVA: 0x001ABC9D File Offset: 0x001A9E9D
	public void method_0()
	{
		this.icollection_0 = GClass842.GetAllComponentsOfType<MeshRenderer>(false);
	}

	// Token: 0x06004DC0 RID: 19904 RVA: 0x003B67C0 File Offset: 0x003B49C0
	public void method_1()
	{
		Bounds colliderBoundsWithoutRotation = GClass842.GetColliderBoundsWithoutRotation(this.collider_0);
		Quaternion rotation = this.collider_0.transform.rotation;
		GClass823.ConvertBoundsToPlanesNonAlloc(colliderBoundsWithoutRotation, rotation, true, this.plane_0);
	}

	// Token: 0x06004DC1 RID: 19905 RVA: 0x003B67F8 File Offset: 0x003B49F8
	public void method_2()
	{
		this._selectedRenderers.Clear();
		foreach (MeshRenderer meshRenderer in this.icollection_0)
		{
			if (GeometryUtility.TestPlanesAABB(this.plane_0, meshRenderer.bounds))
			{
				this._selectedRenderers.Add(meshRenderer);
			}
		}
	}

	// Token: 0x040044DB RID: 17627
	private Collider collider_0;

	// Token: 0x040044DC RID: 17628
	private Plane[] plane_0 = new Plane[6];

	// Token: 0x040044DD RID: 17629
	[SerializeField]
	private bool _updateRendersEveryFrame;

	// Token: 0x040044DE RID: 17630
	[SerializeField]
	private bool _updatePlanesEveryFrame = true;

	// Token: 0x040044DF RID: 17631
	[SerializeField]
	private bool _updateSelectionEveryFrame;

	// Token: 0x040044E0 RID: 17632
	private ICollection<MeshRenderer> icollection_0;

	// Token: 0x040044E1 RID: 17633
	[SerializeField]
	private List<MeshRenderer> _selectedRenderers = new List<MeshRenderer>();
}

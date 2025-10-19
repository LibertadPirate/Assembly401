using System;
using UnityEngine;

// Token: 0x0200069E RID: 1694
public class GClass833
{
	// Token: 0x06003817 RID: 14359 RVA: 0x0019C30C File Offset: 0x0019A50C
	public GClass833(Camera camera, GameObject gameObject, GClass833.GStruct51 settings)
	{
		this.Camera_0 = camera;
		this.Gstruct51_0 = settings;
		this.Transform_0 = gameObject.transform;
		if ((this.Gstruct51_0.check & GClass833.CheckType.Frustrum) != (GClass833.CheckType)0)
		{
			this.Renderer_0 = gameObject.GetComponentsInChildren<Renderer>();
		}
	}

	// Token: 0x17000939 RID: 2361
	// (get) Token: 0x06003818 RID: 14360 RVA: 0x0034C1D0 File Offset: 0x0034A3D0
	public bool IsInFrustrumView
	{
		get
		{
			if ((this.Gstruct51_0.check & GClass833.CheckType.Frustrum) == (GClass833.CheckType)0)
			{
				return true;
			}
			for (int i = 0; i < this.Renderer_0.Length; i++)
			{
				Renderer renderer = this.Renderer_0[i];
				if (renderer.enabled && renderer.IsVisibleFrom(this.Camera_0))
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x1700093A RID: 2362
	// (get) Token: 0x06003819 RID: 14361 RVA: 0x0034C224 File Offset: 0x0034A424
	public bool IsInDistance
	{
		get
		{
			return (this.Gstruct51_0.check & GClass833.CheckType.Distance) == (GClass833.CheckType)0 || Vector3.SqrMagnitude(this.Transform_0.position - this.Camera_0.transform.position) <= this.Gstruct51_0.sqrDistance;
		}
	}

	// Token: 0x1700093B RID: 2363
	// (get) Token: 0x0600381A RID: 14362 RVA: 0x0019C349 File Offset: 0x0019A549
	public bool IsVisible
	{
		get
		{
			return this.IsInDistance && this.IsInFrustrumView;
		}
	}

	// Token: 0x04002C44 RID: 11332
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04002C45 RID: 11333
	[NonSerialized]
	public Renderer[] Renderer_0;

	// Token: 0x04002C46 RID: 11334
	[NonSerialized]
	public Camera Camera_0;

	// Token: 0x04002C47 RID: 11335
	[NonSerialized]
	public GClass833.GStruct51 Gstruct51_0;

	// Token: 0x0200240D RID: 9229
	[Flags]
	public enum CheckType
	{
		// Token: 0x0400D64F RID: 54863
		Distance = 1,
		// Token: 0x0400D650 RID: 54864
		Frustrum = 2
	}

	// Token: 0x0200240E RID: 9230
	[SerializeField]
	public struct GStruct51
	{
		// Token: 0x0400D651 RID: 54865
		public GClass833.CheckType check;

		// Token: 0x0400D652 RID: 54866
		public float sqrDistance;
	}
}

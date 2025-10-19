using System;
using UnityEngine;

namespace WaterSSR
{
	// Token: 0x02000992 RID: 2450
	[Serializable]
	public class WaterObject
	{
		// Token: 0x0600503F RID: 20543 RVA: 0x001AD665 File Offset: 0x001AB865
		public WaterObject()
		{
		}

		// Token: 0x06005040 RID: 20544 RVA: 0x001AD66D File Offset: 0x001AB86D
		public WaterObject(MeshFilter filter, MeshRenderer renderer, GameObject gameObject)
		{
			this.Filter = filter;
			this.Renderer = renderer;
			this.GameObject = gameObject;
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06005041 RID: 20545 RVA: 0x001AD68A File Offset: 0x001AB88A
		public bool Enabled
		{
			get
			{
				return this.Filter != null && this.Renderer.enabled && this.GameObject.activeSelf;
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06005042 RID: 20546 RVA: 0x001AD6B4 File Offset: 0x001AB8B4
		public Mesh Mesh
		{
			get
			{
				return this.Filter.sharedMesh;
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06005043 RID: 20547 RVA: 0x001AD6C1 File Offset: 0x001AB8C1
		public Matrix4x4 TRS
		{
			get
			{
				return this.Renderer.localToWorldMatrix;
			}
		}

		// Token: 0x040046E9 RID: 18153
		[SerializeField]
		public MeshFilter Filter;

		// Token: 0x040046EA RID: 18154
		[SerializeField]
		[HideInInspector]
		public MeshRenderer Renderer;

		// Token: 0x040046EB RID: 18155
		[SerializeField]
		[HideInInspector]
		public GameObject GameObject;
	}
}

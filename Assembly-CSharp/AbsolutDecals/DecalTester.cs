using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbsolutDecals
{
	// Token: 0x020009C3 RID: 2499
	public class DecalTester : MonoBehaviour
	{
		// Token: 0x060051E8 RID: 20968 RVA: 0x003CE8D4 File Offset: 0x003CCAD4
		public void Update()
		{
			if (Input.GetMouseButtonDown(0))
			{
				RaycastHit raycastHit;
				Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out raycastHit, 1000f, this.Mask);
			}
			if (Input.GetKeyDown(KeyCode.P))
			{
				MonoBehaviourSingleton<DecalSystem>.Instance.UpdateNonStaticSceneData();
			}
		}

		// Token: 0x060051E9 RID: 20969 RVA: 0x003CE924 File Offset: 0x003CCB24
		public bool method_0(Renderer currentRenderer)
		{
			if (currentRenderer == null)
			{
				return false;
			}
			SkinnedMeshRenderer component = currentRenderer.GetComponent<SkinnedMeshRenderer>();
			if (component == null)
			{
				if (currentRenderer.GetComponent<MeshFilter>() == null)
				{
					return false;
				}
				this.list_0.Add(currentRenderer.transform);
				this.list_1.Add(currentRenderer.GetComponent<Renderer>());
				if (currentRenderer.gameObject.isStatic)
				{
					if (!Application.isPlaying)
					{
						this.int_0++;
						this.int_1++;
					}
					else
					{
						this.int_0++;
						this.int_1++;
					}
				}
				else
				{
					this.int_0++;
					this.int_1++;
				}
			}
			else if (component.sharedMesh == null)
			{
				return false;
			}
			return true;
		}

		// Token: 0x04004855 RID: 18517
		public LayerMask Mask = -1;

		// Token: 0x04004856 RID: 18518
		public Material Mat;

		// Token: 0x04004857 RID: 18519
		private List<Transform> list_0 = new List<Transform>();

		// Token: 0x04004858 RID: 18520
		private List<Renderer> list_1 = new List<Renderer>();

		// Token: 0x04004859 RID: 18521
		private int int_0;

		// Token: 0x0400485A RID: 18522
		private int int_1;
	}
}

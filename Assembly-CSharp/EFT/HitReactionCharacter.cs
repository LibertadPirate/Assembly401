using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001281 RID: 4737
	public class HitReactionCharacter : MonoBehaviour
	{
		// Token: 0x0600968F RID: 38543 RVA: 0x004BF704 File Offset: 0x004BD904
		public void Update()
		{
			if (Input.GetMouseButtonDown(0))
			{
				Ray ray = this.cam.ScreenPointToRay(Input.mousePosition);
				RaycastHit raycastHit = default(RaycastHit);
				if (Physics.Raycast(ray, out raycastHit, 100f))
				{
					BodyPartCollider bodyPartCollider;
					if (!base.TryGetComponent<BodyPartCollider>(out bodyPartCollider))
					{
						return;
					}
					this.hitReaction.Hit(bodyPartCollider.BodyPartColliderType, bodyPartCollider.BodyPartType, ray.direction * this.hitForce, raycastHit.point, false);
				}
			}
		}

		// Token: 0x04007C2B RID: 31787
		[SerializeField]
		private string mixingAnim;

		// Token: 0x04007C2C RID: 31788
		[SerializeField]
		private Transform recursiveMixingTransform;

		// Token: 0x04007C2D RID: 31789
		[SerializeField]
		private Camera cam;

		// Token: 0x04007C2E RID: 31790
		[SerializeField]
		private HitReaction hitReaction;

		// Token: 0x04007C2F RID: 31791
		[SerializeField]
		private float hitForce = 1f;
	}
}

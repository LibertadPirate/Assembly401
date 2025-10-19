using System;
using UnityEngine;

// Token: 0x020006FE RID: 1790
[RequireComponent(typeof(PrismEffects))]
[ExecuteInEditMode]
public class PrismSetDofFocusPointToCameraRay : MonoBehaviour
{
	// Token: 0x06003AEF RID: 15087 RVA: 0x00358354 File Offset: 0x00356554
	public void Update()
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(base.transform.position, base.transform.forward, out raycastHit))
		{
			PrismEffects component = base.GetComponent<PrismEffects>();
			component.dofFocusPoint = Mathf.MoveTowards(component.dofFocusPoint, Vector3.Distance(base.transform.position, raycastHit.point), Time.deltaTime * this.lerpSpeed);
			this.currentHitObject = raycastHit.collider.gameObject;
			Debug.DrawRay(base.transform.position, base.transform.TransformDirection(base.transform.forward) * raycastHit.distance);
		}
	}

	// Token: 0x04002F8F RID: 12175
	public float lerpSpeed = 2f;

	// Token: 0x04002F90 RID: 12176
	public float sphereRadius = 0.2f;

	// Token: 0x04002F91 RID: 12177
	public GameObject currentHitObject;
}

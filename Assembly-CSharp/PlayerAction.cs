using System;
using UnityEngine;

// Token: 0x020000C5 RID: 197
public class PlayerAction : MonoBehaviour
{
	// Token: 0x06000525 RID: 1317 RVA: 0x0027C334 File Offset: 0x0027A534
	public void Update()
	{
		RaycastHit raycastHit;
		if (Input.GetKeyDown(KeyCode.E) && Physics.Raycast(Camera.main.ViewportPointToRay(Vector2.one / 2f), out raycastHit, 2f))
		{
			ActionTrigger component = raycastHit.collider.GetComponent<ActionTrigger>();
			if (component != null)
			{
				component.Use();
			}
		}
	}
}

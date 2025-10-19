using System;
using UnityEngine;

// Token: 0x020000C6 RID: 198
public class CharacterTest : MonoBehaviour
{
	// Token: 0x06000527 RID: 1319 RVA: 0x00178D73 File Offset: 0x00176F73
	public void Start()
	{
		this.characterController_0 = base.GetComponent<CharacterController>();
	}

	// Token: 0x06000528 RID: 1320 RVA: 0x0027C394 File Offset: 0x0027A594
	public void Update()
	{
		this.characterController_0.Move((this.DestPoint.position - base.transform.position).normalized);
	}

	// Token: 0x04000493 RID: 1171
	public Transform DestPoint;

	// Token: 0x04000494 RID: 1172
	private CharacterController characterController_0;
}

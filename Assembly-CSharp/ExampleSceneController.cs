using System;
using UnityEngine;

// Token: 0x020000C3 RID: 195
public class ExampleSceneController : MonoBehaviour
{
	// Token: 0x06000520 RID: 1312 RVA: 0x00178D5F File Offset: 0x00176F5F
	public void Start()
	{
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x0027C294 File Offset: 0x0027A494
	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Tab))
		{
			bool activeSelf = this.PlayerFPS.activeSelf;
			this.PlayerFPS.SetActive(!activeSelf);
			this.FreeCam.SetActive(activeSelf);
		}
	}

	// Token: 0x04000488 RID: 1160
	public GameObject PlayerFPS;

	// Token: 0x04000489 RID: 1161
	public GameObject FreeCam;
}

using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000553 RID: 1363
public class WwwTest : MonoBehaviour
{
	// Token: 0x06002C5F RID: 11359 RVA: 0x00194248 File Offset: 0x00192448
	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.A))
		{
			base.StartCoroutine(this.method_0());
		}
	}

	// Token: 0x06002C60 RID: 11360 RVA: 0x00194260 File Offset: 0x00192460
	public IEnumerator method_0()
	{
		WwwTest.Class329 @class = new WwwTest.Class329(0);
		@class.wwwTest_0 = this;
		return @class;
	}

	// Token: 0x0400235D RID: 9053
	[SerializeField]
	private int[] yolos = new int[10];

	// Token: 0x0400235E RID: 9054
	[SerializeField]
	private int perframe = 3;
}

using System;
using UnityEngine;

// Token: 0x020006D9 RID: 1753
public class KibasDebugInput : MonoBehaviour
{
	// Token: 0x06003A12 RID: 14866 RVA: 0x0019DE73 File Offset: 0x0019C073
	public void Start()
	{
	}

	// Token: 0x06003A13 RID: 14867 RVA: 0x00352974 File Offset: 0x00350B74
	public void Update()
	{
		if ((double)this.float_0 < 0.2)
		{
			this.doThing = false;
		}
		this.float_0 += Time.deltaTime;
		if ((double)this.float_0 > 0.2 && Input.GetKeyDown(KeyCode.Mouse3))
		{
			this.doThing = true;
			this.float_0 = 0f;
		}
		if (Input.GetKeyDown(KeyCode.M))
		{
			this.currentThingIndex -= 1f;
		}
		if (Input.GetKeyDown(KeyCode.N))
		{
			this.currentThingIndex += 1f;
		}
		if (this.currentThingIndex > this.maxThingIndex)
		{
			this.currentThingIndex = 0f;
		}
		if (this.currentThingIndex < 0f)
		{
			this.currentThingIndex = this.maxThingIndex;
		}
		this.targetAnimator.SetBool("doThing", this.doThing);
		this.targetAnimator.SetFloat("currentThingIndex", this.currentThingIndex);
	}

	// Token: 0x04002E72 RID: 11890
	public Animator targetAnimator;

	// Token: 0x04002E73 RID: 11891
	public float maxThingIndex;

	// Token: 0x04002E74 RID: 11892
	public float currentThingIndex;

	// Token: 0x04002E75 RID: 11893
	public bool doThing;

	// Token: 0x04002E76 RID: 11894
	private float float_0;
}

using System;
using System.Collections;
using UnityEngine;

// Token: 0x020006DA RID: 1754
public class Basics : MonoBehaviour
{
	// Token: 0x06003A15 RID: 14869 RVA: 0x0019DE7D File Offset: 0x0019C07D
	public IEnumerator Start()
	{
		Basics.Class492 @class = new Basics.Class492(0);
		@class.basics_0 = this;
		return @class;
	}

	// Token: 0x04002E77 RID: 11895
	public Transform redCube;

	// Token: 0x04002E78 RID: 11896
	public Transform greenCube;

	// Token: 0x04002E79 RID: 11897
	public Transform blueCube;

	// Token: 0x04002E7A RID: 11898
	public Transform purpleCube;
}

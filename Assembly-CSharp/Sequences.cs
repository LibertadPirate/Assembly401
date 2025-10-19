using System;
using System.Collections;
using UnityEngine;

// Token: 0x020006E3 RID: 1763
public class Sequences : MonoBehaviour
{
	// Token: 0x06003A3D RID: 14909 RVA: 0x0019E0F1 File Offset: 0x0019C2F1
	public IEnumerator Start()
	{
		Sequences.Class493 @class = new Sequences.Class493(0);
		@class.sequences_0 = this;
		return @class;
	}

	// Token: 0x04002E94 RID: 11924
	public Transform cube;

	// Token: 0x04002E95 RID: 11925
	public float duration = 4f;
}

using System;
using UnityEngine;

// Token: 0x02000691 RID: 1681
public class GAttribute10 : PropertyAttribute
{
	// Token: 0x060037D3 RID: 14291 RVA: 0x0019BEA5 File Offset: 0x0019A0A5
	public GAttribute10(Type aType)
	{
		this.propType = aType;
	}

	// Token: 0x04002BF5 RID: 11253
	public Type propType;
}

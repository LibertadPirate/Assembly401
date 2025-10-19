using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001C19 RID: 7193
public abstract class GClass3598
{
	// Token: 0x0600DA3D RID: 55869 RVA: 0x00580198 File Offset: 0x0057E398
	public static string GetStateName(Animator animator, AnimatorStateInfo stateInfo)
	{
		return stateInfo.fullPathHash.ToString();
	}

	// Token: 0x0600DA3E RID: 55870 RVA: 0x002087AF File Offset: 0x002069AF
	public static string GetStateName(Animator animator, int statenamehash)
	{
		return statenamehash.ToString();
	}

	// Token: 0x0600DA3F RID: 55871 RVA: 0x005801B4 File Offset: 0x0057E3B4
	public static string GetStateName(RuntimeAnimatorController animatorController, AnimatorStateInfo stateInfo)
	{
		return stateInfo.fullPathHash.ToString();
	}

	// Token: 0x0400A70E RID: 42766
	[NonSerialized]
	public static Dictionary<RuntimeAnimatorController, Dictionary<int, string>> Dictionary_0 = new Dictionary<RuntimeAnimatorController, Dictionary<int, string>>();
}

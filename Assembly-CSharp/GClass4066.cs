using System;
using System.Collections.Generic;
using EFT.AnimationSequencePlayer;
using UnityEngine;

// Token: 0x020021B7 RID: 8631
public abstract class GClass4066
{
	// Token: 0x06010C0B RID: 68619 RVA: 0x0022E2F0 File Offset: 0x0022C4F0
	public static bool Component<T>(T component) where T : Component
	{
		if (component != null)
		{
			return true;
		}
		Debug.LogError(string.Format("[AnimSeqEditor] The selected GameObject doesn't have an {0} component!", typeof(T)));
		return false;
	}

	// Token: 0x06010C0C RID: 68620 RVA: 0x0063B26C File Offset: 0x0063946C
	public static bool Keys<T1, T2>(List<T1> sequences, SerializedDictionary<T2> dictionary) where T1 : GClass4070 where T2 : class
	{
		foreach (T1 t in sequences)
		{
			string key = t.Key;
			if (!dictionary.ContainsKey(key))
			{
				Debug.LogError(string.Format("[AnimSeqEditor] {0} key '{1}' not found in the {2} dictionary!", typeof(T1), key, typeof(T2)));
				return false;
			}
		}
		return true;
	}
}

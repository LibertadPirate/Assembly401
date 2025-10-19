using System;
using System.Reflection;
using UnityEngine.Animations;

// Token: 0x02000CDC RID: 3292
public abstract class GClass1336
{
	// Token: 0x060065E8 RID: 26088 RVA: 0x00421BD8 File Offset: 0x0041FDD8
	public static void SwapHandles(AnimationClipPlayable original, AnimationClipPlayable handleSource)
	{
		FieldInfo field = typeof(AnimationClipPlayable).GetField("m_Handle", BindingFlags.Instance | BindingFlags.NonPublic);
		field.SetValue(original, field.GetValue(handleSource));
	}
}

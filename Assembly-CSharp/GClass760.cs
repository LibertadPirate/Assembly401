using System;

// Token: 0x02000608 RID: 1544
public abstract class GClass760
{
	// Token: 0x060033EB RID: 13291 RVA: 0x0033DBD8 File Offset: 0x0033BDD8
	public static void Apply(this GStruct38[] animatorParams, IAnimator animator)
	{
		for (int i = 0; i < animatorParams.Length; i++)
		{
			animatorParams[i].Apply(animator);
		}
	}
}

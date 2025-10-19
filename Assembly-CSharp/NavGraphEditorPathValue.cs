using System;

// Token: 0x0200022C RID: 556
[Serializable]
public class NavGraphEditorPathValue
{
	// Token: 0x06000D5A RID: 3418 RVA: 0x0029D18C File Offset: 0x0029B38C
	public NavGraphEditorPathValue(NavGraphEditorPath path, int farDist)
	{
		this.Path = path;
		this.Value = farDist;
		int num = 10 - farDist + 1;
		this.Coef = (float)num * 100f / 10f;
	}

	// Token: 0x06000D5B RID: 3419 RVA: 0x0017E73E File Offset: 0x0017C93E
	public void DropCoef()
	{
		this.Path.DropCoef(this.Coef);
	}

	// Token: 0x06000D5C RID: 3420 RVA: 0x0017E751 File Offset: 0x0017C951
	public void SetCoef()
	{
		this.Path.SetCoef(this.Coef);
	}

	// Token: 0x04000B8F RID: 2959
	public NavGraphEditorPath Path;

	// Token: 0x04000B90 RID: 2960
	public int Value;

	// Token: 0x04000B91 RID: 2961
	public float Coef = 1f;
}

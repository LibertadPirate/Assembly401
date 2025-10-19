using System;

// Token: 0x02001BA5 RID: 7077
public class GClass3563 : GClass3542
{
	// Token: 0x170024A6 RID: 9382
	// (get) Token: 0x0600D6CC RID: 54988 RVA: 0x002063E8 File Offset: 0x002045E8
	public int CutsceneID
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x170024A7 RID: 9383
	// (get) Token: 0x0600D6CD RID: 54989 RVA: 0x002063F0 File Offset: 0x002045F0
	public string SceneName
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x0600D6CE RID: 54990 RVA: 0x002063F8 File Offset: 0x002045F8
	public void Invoke(string sceneName, int cutsceneID)
	{
		this.String_0 = sceneName;
		this.Int_0 = cutsceneID;
		base.Invoke();
	}

	// Token: 0x0600D6CF RID: 54991 RVA: 0x0020640E File Offset: 0x0020460E
	public override void Reset()
	{
		this.String_0 = string.Empty;
		this.Int_0 = -1;
	}

	// Token: 0x0400A550 RID: 42320
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A551 RID: 42321
	[NonSerialized]
	public string String_0;
}

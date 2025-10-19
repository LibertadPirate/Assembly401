using System;
using UnityEngine;

// Token: 0x0200008B RID: 139
public class qb_Group : MonoBehaviour
{
	// Token: 0x0600037A RID: 890 RVA: 0x00177D81 File Offset: 0x00175F81
	public void AddObject(GameObject newObject)
	{
		newObject.transform.parent = base.transform;
	}

	// Token: 0x0600037B RID: 891 RVA: 0x00177D94 File Offset: 0x00175F94
	public void Hide()
	{
		this.bool_0 = false;
	}

	// Token: 0x0600037C RID: 892 RVA: 0x00177D9D File Offset: 0x00175F9D
	public void Show()
	{
		this.bool_0 = true;
	}

	// Token: 0x0600037D RID: 893 RVA: 0x00177DA6 File Offset: 0x00175FA6
	public void Freeze()
	{
		this.bool_1 = true;
	}

	// Token: 0x0600037E RID: 894 RVA: 0x00177DAF File Offset: 0x00175FAF
	public void UnFreeze()
	{
		this.bool_1 = false;
	}

	// Token: 0x0600037F RID: 895 RVA: 0x00177DB8 File Offset: 0x00175FB8
	public void CleanUp()
	{
		UnityEngine.Object.DestroyImmediate(base.gameObject);
	}

	// Token: 0x04000294 RID: 660
	public string groupName;

	// Token: 0x04000295 RID: 661
	private bool bool_0;

	// Token: 0x04000296 RID: 662
	private bool bool_1;
}

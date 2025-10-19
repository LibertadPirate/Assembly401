using System;
using UnityEngine;

// Token: 0x020007ED RID: 2029
public class SightView : MonoBehaviour
{
	// Token: 0x060042D1 RID: 17105 RVA: 0x00377274 File Offset: 0x00375474
	public void Open()
	{
		GameObject[] array = this.open;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(true);
		}
		array = this.close;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
	}

	// Token: 0x060042D2 RID: 17106 RVA: 0x003772C0 File Offset: 0x003754C0
	public void Close()
	{
		GameObject[] array = this.open;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
		array = this.close;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(true);
		}
	}

	// Token: 0x04003694 RID: 13972
	public GameObject[] open;

	// Token: 0x04003695 RID: 13973
	public GameObject[] close;
}

using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001FC RID: 508
public class TestRandomizer : MonoBehaviour
{
	// Token: 0x06000BDB RID: 3035 RVA: 0x00296DB4 File Offset: 0x00294FB4
	public void Awake()
	{
		List<int> list = new List<int>(2)
		{
			1,
			2
		};
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 10000; i++)
		{
			if (list.RandomElement<int>() == 1)
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		Debug.Log(">>>>>>>>" + num.ToString() + "   " + num2.ToString());
	}
}

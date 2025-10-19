using System;
using UnityEngine;

// Token: 0x0200090A RID: 2314
public class FractureTester : MonoBehaviour
{
	// Token: 0x06004AD9 RID: 19161 RVA: 0x003AB600 File Offset: 0x003A9800
	public void Update()
	{
		RaycastHit raycastHit;
		if (Input.GetMouseButtonDown(0) && Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out raycastHit, 1000f, -1))
		{
			Vector3[] array = new Vector3[75];
			FracturePointsPlacer.PlacePoints(raycastHit.transform, raycastHit.point, array);
			for (int i = 0; i < array.Length; i++)
			{
				Debug.DrawRay(array[i], raycastHit.normal * 0.2f * ((float)i / 75f), (i < 50) ? Color.red : Color.green, 25f);
			}
		}
	}
}

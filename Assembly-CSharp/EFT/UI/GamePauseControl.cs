using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D5E RID: 7518
	public class GamePauseControl : MonoBehaviour
	{
		// Token: 0x0600E642 RID: 58946 RVA: 0x005ABE28 File Offset: 0x005AA028
		public static void Add()
		{
			GClass852.Add<GamePauseControl>(false);
			Debug.Log("key code: " + KeyCode.F2.ToString());
		}

		// Token: 0x0600E643 RID: 58947 RVA: 0x00211395 File Offset: 0x0020F595
		public static void Remove()
		{
			GClass852.Remove<GamePauseControl>();
		}

		// Token: 0x0600E644 RID: 58948 RVA: 0x005ABE60 File Offset: 0x005AA060
		public static void Remove<T>() where T : MonoBehaviour
		{
			T t = GClass870.FindUnityObjectOfType<T>();
			if (t != null)
			{
				UnityEngine.Object.Destroy(t.gameObject);
			}
		}

		// Token: 0x0600E645 RID: 58949 RVA: 0x0021139C File Offset: 0x0020F59C
		public void Update()
		{
			if (Input.GetKeyUp(KeyCode.F2))
			{
				Debug.Break();
			}
		}

		// Token: 0x0400AE4C RID: 44620
		private const KeyCode keyCode_0 = KeyCode.F2;
	}
}

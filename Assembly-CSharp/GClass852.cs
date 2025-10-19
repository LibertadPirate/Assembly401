using System;
using UnityEngine;

// Token: 0x020006B5 RID: 1717
public abstract class GClass852
{
	// Token: 0x060038B2 RID: 14514 RVA: 0x0034E904 File Offset: 0x0034CB04
	public static T Add<T>(bool dontDestroyOnLoad = false) where T : MonoBehaviour
	{
		T t = GClass870.FindUnityObjectOfType<T>();
		if (t == null)
		{
			GameObject gameObject = new GameObject(typeof(T).ToString());
			if (dontDestroyOnLoad)
			{
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			t = gameObject.AddComponent<T>();
		}
		return t;
	}

	// Token: 0x060038B3 RID: 14515 RVA: 0x0034E94C File Offset: 0x0034CB4C
	public static void Remove<T>() where T : MonoBehaviour
	{
		T t = GClass870.FindUnityObjectOfType<T>();
		if (t != null)
		{
			UnityEngine.Object.Destroy(t.gameObject);
		}
	}
}

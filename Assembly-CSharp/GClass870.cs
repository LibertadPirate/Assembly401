using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020006CF RID: 1743
public abstract class GClass870
{
	// Token: 0x060039D4 RID: 14804 RVA: 0x00351514 File Offset: 0x0034F714
	public static string smethod_0()
	{
		StackFrame stackFrame = new StackFrame(2);
		return stackFrame.GetFileName() + stackFrame.GetMethod().Name;
	}

	// Token: 0x060039D5 RID: 14805 RVA: 0x00351540 File Offset: 0x0034F740
	public static List<T> FindObjectsOfTypeAll<T>() where T : UnityEngine.Object
	{
		List<T> list = new List<T>();
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (sceneAt.isLoaded)
			{
				foreach (GameObject gameObject in sceneAt.GetRootGameObjects())
				{
					list.AddRange(gameObject.GetComponentsInChildren<T>(true));
				}
			}
		}
		return list;
	}

	// Token: 0x060039D6 RID: 14806 RVA: 0x0019DAC3 File Offset: 0x0019BCC3
	public static T[] FindUnityObjectsOfType<T>() where T : UnityEngine.Object
	{
		string.Format("WTF!? {0}({1}) called from '{2}'", "FindObjectsOfType", typeof(T), GClass870.smethod_0());
		return UnityEngine.Object.FindObjectsOfType<T>();
	}

	// Token: 0x060039D7 RID: 14807 RVA: 0x0019DAE9 File Offset: 0x0019BCE9
	public static UnityEngine.Object[] FindUnityObjectsOfType(Type type)
	{
		string.Format("WTF!? {0}({1}) called from '{2}'", "FindObjectsOfType", type, GClass870.smethod_0());
		return UnityEngine.Object.FindObjectsOfType(type);
	}

	// Token: 0x060039D8 RID: 14808 RVA: 0x0019DB07 File Offset: 0x0019BD07
	public static UnityEngine.Object FindUnityObjectOfType(Type type)
	{
		string.Format("WTF!? {0}({1}) called from '{2}'", "FindObjectOfType", type, GClass870.smethod_0());
		return UnityEngine.Object.FindObjectOfType(type);
	}

	// Token: 0x060039D9 RID: 14809 RVA: 0x0019DB25 File Offset: 0x0019BD25
	public static T FindUnityObjectOfType<T>() where T : UnityEngine.Object
	{
		string.Format("WTF!? {0}({1}) called from '{2}'", "FindObjectOfType", typeof(T), GClass870.smethod_0());
		return UnityEngine.Object.FindObjectOfType<T>();
	}

	// Token: 0x060039DA RID: 14810 RVA: 0x0019DB4B File Offset: 0x0019BD4B
	[Conditional("DEBUG")]
	public static void smethod_1(string sampleName)
	{
		UnityEngine.Debug.LogWarningFormat("<color=red>{0}</color>", new object[]
		{
			sampleName
		});
	}

	// Token: 0x060039DB RID: 14811 RVA: 0x003515A4 File Offset: 0x0034F7A4
	public static List<T> FindUnityObjectsOfTypeUpsideDownOrder<T>() where T : Component
	{
		List<T> list = new List<T>();
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			GameObject[] rootGameObjects = SceneManager.GetSceneAt(i).GetRootGameObjects();
			for (int j = 0; j < rootGameObjects.Length; j++)
			{
				GClass870.smethod_2<T>(rootGameObjects[j].transform, list);
			}
		}
		return list;
	}

	// Token: 0x060039DC RID: 14812 RVA: 0x003515F8 File Offset: 0x0034F7F8
	public static List<T> FindUnityObjectsOnScene<T>() where T : Component
	{
		List<T> list = new List<T>();
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			foreach (GameObject gameObject in SceneManager.GetSceneAt(i).GetRootGameObjects())
			{
				list.AddRange(gameObject.GetComponentsInChildren<T>(true));
			}
		}
		return list;
	}

	// Token: 0x060039DD RID: 14813 RVA: 0x00351654 File Offset: 0x0034F854
	public static void smethod_2<T>(Transform transform, List<T> results) where T : Component
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			GClass870.smethod_2<T>(child, results);
			T[] components = child.GetComponents<T>();
			results.AddRange(components);
		}
	}

	// Token: 0x060039DE RID: 14814 RVA: 0x00351690 File Offset: 0x0034F890
	public static List<T> FindAllObjectsOfTypeOnLoadedScenes<T>()
	{
		List<T> list = new List<T>(256);
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (sceneAt.isLoaded)
			{
				foreach (GameObject gameObject in sceneAt.GetRootGameObjects())
				{
					list.AddRange(gameObject.GetComponentsInChildren<T>(true));
				}
			}
		}
		return list;
	}
}

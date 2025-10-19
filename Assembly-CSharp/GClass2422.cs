using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// Token: 0x020013B6 RID: 5046
public abstract class GClass2422
{
	// Token: 0x0600A14E RID: 41294 RVA: 0x004E45A0 File Offset: 0x004E27A0
	public static void SendAwakeEvents()
	{
		Scene sceneByName = SceneManager.GetSceneByName("bunker_2");
		if (!sceneByName.IsValid())
		{
			return;
		}
		GameObject[] rootGameObjects = sceneByName.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			ExecuteEvents.ExecuteHierarchy<GInterface246>(rootGameObjects[i], null, GClass2422.EventFunction_0);
		}
	}

	// Token: 0x0400839B RID: 33691
	[NonSerialized]
	public static ExecuteEvents.EventFunction<GInterface246> EventFunction_0 = new ExecuteEvents.EventFunction<GInterface246>(GClass2422.Class1905.class1905_0.method_0);

	// Token: 0x02002D63 RID: 11619
	[CompilerGenerated]
	[Serializable]
	public class Class1905
	{
		// Token: 0x0601336D RID: 78701 RVA: 0x00248942 File Offset: 0x00246B42
		public void method_0(GInterface246 x, BaseEventData y)
		{
			x.HideoutAwake();
		}

		// Token: 0x0400FD84 RID: 64900
		public static readonly GClass2422.Class1905 class1905_0 = new GClass2422.Class1905();
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

// Token: 0x0200094F RID: 2383
public abstract class GClass997
{
	// Token: 0x06004D75 RID: 19829 RVA: 0x003B5DB4 File Offset: 0x003B3FB4
	public static void SetComponentsEnabled(GameObject gameObject, MonoBehaviour component, ref IEnumerator setComponentsEnabledWorker, List<Component> componentsToTurnOff, List<GameObject> gameObjectsToTurnOff, int componentsSwitchPerFrameOnEnable, int objectsSwitchPerFrameOnEnable, int componentsSwitchPerFrameOnDisable, int objectsSwitchPerFrameOnDisable, bool isEnabled, Stopwatch stopwatch)
	{
		if ((componentsToTurnOff == null && gameObjectsToTurnOff == null) || (componentsToTurnOff != null && componentsToTurnOff.Count == 0 && gameObjectsToTurnOff != null && gameObjectsToTurnOff.Count == 0))
		{
			return;
		}
		if (setComponentsEnabledWorker != null && gameObject.activeInHierarchy)
		{
			component.StopCoroutine(setComponentsEnabledWorker);
		}
		setComponentsEnabledWorker = GClass997.SetComponentsEnabledWorker(gameObject, componentsToTurnOff, gameObjectsToTurnOff, componentsSwitchPerFrameOnEnable, objectsSwitchPerFrameOnEnable, componentsSwitchPerFrameOnDisable, objectsSwitchPerFrameOnDisable, isEnabled, stopwatch);
		if (gameObject.activeInHierarchy)
		{
			component.StartCoroutine(setComponentsEnabledWorker);
		}
	}

	// Token: 0x06004D76 RID: 19830 RVA: 0x001AB8E4 File Offset: 0x001A9AE4
	public static IEnumerator SetComponentsEnabledWorker(GameObject gameObject, List<Component> componentsToTurnOff, List<GameObject> gameObjectsToTurnOff, int componentsSwitchPerFrameOnEnable, int objectsSwitchPerFrameOnEnable, int componentsSwitchPerFrameOnDisable, int objectsSwitchPerFrameOnDisable, bool isEnabled, Stopwatch stopwatch)
	{
		GClass997.Class695 @class = new GClass997.Class695(0);
		@class.componentsToTurnOff = componentsToTurnOff;
		@class.gameObjectsToTurnOff = gameObjectsToTurnOff;
		@class.componentsSwitchPerFrameOnEnable = componentsSwitchPerFrameOnEnable;
		@class.objectsSwitchPerFrameOnEnable = objectsSwitchPerFrameOnEnable;
		@class.componentsSwitchPerFrameOnDisable = componentsSwitchPerFrameOnDisable;
		@class.objectsSwitchPerFrameOnDisable = objectsSwitchPerFrameOnDisable;
		@class.isEnabled = isEnabled;
		return @class;
	}
}

using System;
using AnimationEventSystem;
using EFT;
using EFT.UI;
using UnityEngine;

// Token: 0x02000659 RID: 1625
public class WeaponAnimEventsQueueDebug : MonoBehaviour
{
	// Token: 0x060036C7 RID: 14023 RVA: 0x0019B309 File Offset: 0x00199509
	public void SetDebugObject(Player toDebug)
	{
		this.player_0 = toDebug;
		this.method_0();
	}

	// Token: 0x060036C8 RID: 14024 RVA: 0x00346CC8 File Offset: 0x00344EC8
	public void OnGUI()
	{
		if (this.player_0 == null)
		{
			return;
		}
		if (MonoBehaviourSingleton<PreloaderUI>.Instance.Console.IsConsoleVisible)
		{
			return;
		}
		Player.AbstractHandsController handsController = this.player_0.HandsController;
		if (handsController == null)
		{
			return;
		}
		if (handsController.AnimationEventsEmitter == null)
		{
			return;
		}
		int num = 0;
		foreach (AnimationEventsSequenceData.GStruct142 gstruct in handsController.AnimationEventsEmitter.EventsSequenceData.AnimationEventsDebugQueue)
		{
			num++;
			string animStateByNameHash = GClass758.GetAnimStateByNameHash(gstruct.StateNameShortHash);
			Rect position = new Rect(690f, (float)(15 + num * 20), 320f, 20f);
			if (gstruct.ConditionPassed)
			{
				GUI.Box(position, animStateByNameHash + "." + gstruct.EventName, this.guistyle_0);
			}
			else
			{
				GUI.Box(position, animStateByNameHash + "." + gstruct.EventName + " (Conditions failed)", this.guistyle_1);
			}
		}
	}

	// Token: 0x060036C9 RID: 14025 RVA: 0x00346DE4 File Offset: 0x00344FE4
	public void method_0()
	{
		if (this.guistyle_0 == null)
		{
			this.guistyle_0 = new GUIStyle
			{
				alignment = TextAnchor.UpperLeft
			};
			this.texture2D_0 = this.method_1(2, 2, new Color(0.2f, 0.2f, 0.3f, 0.9f));
			this.guistyle_0.normal.background = this.texture2D_0;
			this.guistyle_0.normal.textColor = Color.white;
		}
		if (this.guistyle_1 == null)
		{
			this.guistyle_1 = new GUIStyle
			{
				alignment = TextAnchor.UpperLeft
			};
			this.guistyle_1.normal.background = this.texture2D_0;
			this.guistyle_1.normal.textColor = Color.red;
		}
		if (this.guistyle_2 == null)
		{
			this.guistyle_2 = new GUIStyle
			{
				alignment = TextAnchor.UpperLeft
			};
			this.guistyle_2.normal.background = this.texture2D_0;
			this.guistyle_2.normal.textColor = Color.green;
		}
	}

	// Token: 0x060036CA RID: 14026 RVA: 0x00346EE8 File Offset: 0x003450E8
	public Texture2D method_1(int width, int height, Color col)
	{
		Color[] array = new Color[width * height];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = col;
		}
		Texture2D texture2D = new Texture2D(width, height);
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x060036CB RID: 14027 RVA: 0x0019B318 File Offset: 0x00199518
	public void OnDestroy()
	{
		UnityEngine.Object.DestroyImmediate(this.texture2D_0);
	}

	// Token: 0x04002B5C RID: 11100
	private GUIStyle guistyle_0;

	// Token: 0x04002B5D RID: 11101
	private GUIStyle guistyle_1;

	// Token: 0x04002B5E RID: 11102
	private GUIStyle guistyle_2;

	// Token: 0x04002B5F RID: 11103
	private Texture2D texture2D_0;

	// Token: 0x04002B60 RID: 11104
	private Player player_0;

	// Token: 0x04002B61 RID: 11105
	private float float_0;

	// Token: 0x04002B62 RID: 11106
	private float float_1;

	// Token: 0x04002B63 RID: 11107
	private float float_2;
}

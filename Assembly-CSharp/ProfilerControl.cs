using System;
using UnityEngine;

// Token: 0x02000565 RID: 1381
public class ProfilerControl : MonoBehaviour
{
	// Token: 0x06002CAF RID: 11439 RVA: 0x00327BAC File Offset: 0x00325DAC
	public static void Add()
	{
		GClass852.Add<ProfilerControl>(false);
		Debug.Log("ProfilerControl switch key: " + KeyCode.F4.ToString());
		Debug.Log("ProfilerControl pause profiler after delayed (300 frames): mouse middle button");
	}

	// Token: 0x06002CB0 RID: 11440 RVA: 0x001946E8 File Offset: 0x001928E8
	public static void Remove()
	{
		GClass852.Remove<ProfilerControl>();
	}

	// Token: 0x06002CB1 RID: 11441 RVA: 0x00327BEC File Offset: 0x00325DEC
	public static void Remove<T>() where T : MonoBehaviour
	{
		T t = GClass870.FindUnityObjectOfType<T>();
		if (t != null)
		{
			UnityEngine.Object.Destroy(t.gameObject);
		}
	}

	// Token: 0x06002CB2 RID: 11442 RVA: 0x00327C20 File Offset: 0x00325E20
	public void Update()
	{
		if (Input.GetKeyUp(KeyCode.F4))
		{
			GClass4062.enabled = !GClass4062.enabled;
		}
		if (Input.GetMouseButtonDown(2))
		{
			this.int_0 = Time.frameCount;
		}
		if (this.int_0 + 300 == Time.frameCount)
		{
			GClass4062.enabled = false;
		}
		GClass817.DebugLogsEnabled(!GClass4062.enabled);
	}

	// Token: 0x040023C5 RID: 9157
	private const KeyCode keyCode_0 = KeyCode.F4;

	// Token: 0x040023C6 RID: 9158
	private int int_0;

	// Token: 0x040023C7 RID: 9159
	private const int int_1 = 300;
}

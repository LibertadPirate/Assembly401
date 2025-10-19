using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200090B RID: 2315
public class GUIController : MonoBehaviour
{
	// Token: 0x06004ADB RID: 19163 RVA: 0x001A9883 File Offset: 0x001A7A83
	public void Start()
	{
		base.StartCoroutine(this.method_0());
		this.trigger_0 = (GClass870.FindUnityObjectsOfType(typeof(Trigger)) as Trigger[]);
		base.StartCoroutine(this.method_4());
	}

	// Token: 0x06004ADC RID: 19164 RVA: 0x001A98B9 File Offset: 0x001A7AB9
	public IEnumerator method_0()
	{
		yield break;
	}

	// Token: 0x06004ADD RID: 19165 RVA: 0x003AB6A0 File Offset: 0x003A98A0
	public void Update()
	{
		this.float_0 += Time.timeScale / Time.deltaTime;
		this.int_0++;
		if (Input.GetKeyDown(KeyCode.F1))
		{
			this.bool_0 = !this.bool_0;
		}
		if (Input.GetKeyDown(KeyCode.Mouse0))
		{
			Camera.main.SendMessage("FireCannon");
		}
		if (!Input.GetKeyDown(KeyCode.Escape))
		{
			return;
		}
		Application.Quit();
	}

	// Token: 0x06004ADE RID: 19166 RVA: 0x003AB718 File Offset: 0x003A9918
	public void OnGUI()
	{
		GUI.color = new Color(this.color_0.r, this.color_0.g, this.color_0.b, GUI.color.a);
		GUI.Window(1, new Rect(10f, 10f, 75f, 50f), new GUI.WindowFunction(this.method_5), "FPS");
		GUI.color = new Color(1f, 1f, 1f, GUI.color.a);
		GUILayout.Window(2, new Rect((float)(Screen.width - this.controlWindowWidth - 10), 10f, (float)this.controlWindowWidth, 10f), new GUI.WindowFunction(this.method_1), "Controls", new GUILayoutOption[]
		{
			GUILayout.Width((float)this.controlWindowWidth)
		});
	}

	// Token: 0x06004ADF RID: 19167 RVA: 0x003AB804 File Offset: 0x003A9A04
	public void method_1(int id)
	{
		GUIController.Toggle(ref this.bool_0, "Show");
		if (!this.bool_0)
		{
			return;
		}
		GUILayout.Space(15f);
		GUILayout.BeginVertical("box", Array.Empty<GUILayoutOption>());
		GUILayout.Label("Hold RMB to orbit scene.", Array.Empty<GUILayoutOption>());
		GUILayout.Label("Press LMB over environment for destruction.", Array.Empty<GUILayoutOption>());
		GUILayout.EndVertical();
		GUILayout.Space(15f);
		GUILayout.BeginVertical("box", Array.Empty<GUILayoutOption>());
		GUILayout.Label("Shards : " + ShardPool.ShardsUsed.ToString(), Array.Empty<GUILayoutOption>());
		GUILayout.EndVertical();
		GUILayout.Space(15f);
		GUI.backgroundColor = new Color(1f, 1f, 1f, GUI.color.a);
		if (GUILayout.Button("Destroy Foundations", new GUILayoutOption[]
		{
			GUILayout.Width((float)(this.controlWindowWidth - 20))
		}))
		{
			base.StartCoroutine(this.method_2());
		}
		GUI.backgroundColor = new Color(1f, 0f, 0f, GUI.color.a);
		if (GUILayout.Button("Flatten", new GUILayoutOption[]
		{
			GUILayout.Width((float)(this.controlWindowWidth - 20))
		}))
		{
			base.StartCoroutine(this.method_3());
		}
		GUILayout.Space(15f);
		GUI.backgroundColor = new Color(0f, 1f, 0f, GUI.color.a);
		if (GUILayout.Button("Reset Scene", new GUILayoutOption[]
		{
			GUILayout.Width((float)(this.controlWindowWidth - 20))
		}))
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		}
		GUI.backgroundColor = new Color(1f, 1f, 1f, GUI.color.a);
	}

	// Token: 0x06004AE0 RID: 19168 RVA: 0x001A98C1 File Offset: 0x001A7AC1
	public IEnumerator method_2()
	{
		GUIController.Class663 @class = new GUIController.Class663(0);
		@class.guicontroller_0 = this;
		return @class;
	}

	// Token: 0x06004AE1 RID: 19169 RVA: 0x001A98D0 File Offset: 0x001A7AD0
	public IEnumerator method_3()
	{
		GUIController.Class662 @class = new GUIController.Class662(0);
		@class.guicontroller_0 = this;
		return @class;
	}

	// Token: 0x06004AE2 RID: 19170 RVA: 0x001A98DF File Offset: 0x001A7ADF
	public IEnumerator method_4()
	{
		GUIController.Class664 @class = new GUIController.Class664(0);
		@class.guicontroller_0 = this;
		return @class;
	}

	// Token: 0x06004AE3 RID: 19171 RVA: 0x001A98EE File Offset: 0x001A7AEE
	public void method_5(int windowID)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.FlexibleSpace();
		GUILayout.Label(this.string_0, Array.Empty<GUILayoutOption>());
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
	}

	// Token: 0x06004AE4 RID: 19172 RVA: 0x003AB9E8 File Offset: 0x003A9BE8
	public static void Toggle(ref bool value, string name)
	{
		GUILayout.BeginHorizontal("box", Array.Empty<GUILayoutOption>());
		GUILayout.Label(name + " : ", Array.Empty<GUILayoutOption>());
		value = GUILayout.Toggle(value, "", Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x04004172 RID: 16754
	public int controlWindowWidth = 250;

	// Token: 0x04004173 RID: 16755
	public float sceneFadeLength = 0.5f;

	// Token: 0x04004174 RID: 16756
	private bool bool_0 = true;

	// Token: 0x04004175 RID: 16757
	private string string_0 = "";

	// Token: 0x04004176 RID: 16758
	private float float_0;

	// Token: 0x04004177 RID: 16759
	private int int_0;

	// Token: 0x04004178 RID: 16760
	private Color color_0;

	// Token: 0x04004179 RID: 16761
	private Trigger[] trigger_0;
}

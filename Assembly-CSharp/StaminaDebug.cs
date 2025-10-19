using System;
using EFT;
using UnityEngine;

// Token: 0x02000656 RID: 1622
public class StaminaDebug : MonoBehaviour
{
	// Token: 0x060036B5 RID: 14005 RVA: 0x0019B287 File Offset: 0x00199487
	public void SetDebugObject(Player toDebug)
	{
		this.player_0 = toDebug;
		this.Physical = toDebug.Physical;
		this.method_0();
	}

	// Token: 0x060036B6 RID: 14006 RVA: 0x00346194 File Offset: 0x00344394
	public void method_0()
	{
		if (this.guistyle_0 == null)
		{
			this.guistyle_0 = new GUIStyle
			{
				alignment = TextAnchor.UpperLeft
			};
			this.texture2D_0 = this.method_2(2, 2, new Color(0.2f, 0.2f, 0.3f, 0.9f));
			this.guistyle_0.normal.background = this.texture2D_0;
			this.guistyle_0.normal.textColor = Color.white;
		}
	}

	// Token: 0x060036B7 RID: 14007 RVA: 0x00346210 File Offset: 0x00344410
	public void OnGUI()
	{
		if (this.player_0 != null)
		{
			GUI.Box(new Rect(10f, 10f, 220f, 120f), this.method_1(this.Physical.Stamina, "Stamina"), this.guistyle_0);
			GUI.Box(new Rect(230f, 10f, 220f, 120f), this.method_1(this.Physical.HandsStamina, "Hands"), this.guistyle_0);
			GUI.Box(new Rect(450f, 10f, 220f, 120f), this.method_1(this.Physical.Oxygen, "Oxygen"), this.guistyle_0);
			GUI.Box(new Rect(10f, 140f, 220f, 80f), string.Format("{0}\nWeight:{1:F1} kg;\nFatigue:{2:F1}\nSpeed: {3} m/s", new object[]
			{
				this.player_0.Profile.Nickname,
				this.player_0.Physical.PreviousWeight,
				this.player_0.Physical.Fatigue,
				Mathf.Round(this.rollingMedian_0.Avarage * 10f) / 10f
			}), this.guistyle_0);
			GUI.Box(new Rect(230f, 140f, 220f, 80f), string.Format("Inertia: {0}", this.player_0.Physical.Inertia), this.guistyle_0);
		}
		if (GUI.Button(new Rect(620f, 10f, 50f, 20f), "Close", this.guistyle_0))
		{
			this.Physical = null;
			UnityEngine.Object.Destroy(this);
		}
		if (GUI.Button(new Rect(620f, 30f, 50f, 20f), "Scroll", this.guistyle_0))
		{
			Player[] array = UnityEngine.Object.FindObjectsOfType<Player>();
			if (array.Length < 1)
			{
				return;
			}
			this.SetDebugObject(array[this.int_0 % array.Length]);
			this.int_0++;
		}
	}

	// Token: 0x060036B8 RID: 14008 RVA: 0x0034644C File Offset: 0x0034464C
	public void Update()
	{
		if (this.player_0 != null)
		{
			this.rollingMedian_0.AddValue(Vector3.Distance(this.player_0.Transform.position, this.vector3_0) / Time.deltaTime);
			this.vector3_0 = this.player_0.Transform.position;
		}
	}

	// Token: 0x060036B9 RID: 14009 RVA: 0x003464AC File Offset: 0x003446AC
	public string method_1(GClass774 parameter, string title)
	{
		string text = string.Format("{0}:\n{1:F2}/{2:F2}", title, parameter.Current, parameter.TotalCapacity.Value);
		foreach (PlayerPhysicalClass.GClass773 gclass in parameter.Consumptions)
		{
			text += string.Format("\n–{0:F2} ({1})", gclass.Delta.Value, gclass.ConsumptionType);
		}
		text = text + "\nRestoration: " + ((Time.time > parameter.DisableRestoration) ? parameter.SelfRestoration.Value.ToString("F2") : ("Disabled for: " + (parameter.DisableRestoration - Time.time).ToString("F2")));
		return text;
	}

	// Token: 0x060036BA RID: 14010 RVA: 0x003465A0 File Offset: 0x003447A0
	public Texture2D method_2(int width, int height, Color col)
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

	// Token: 0x060036BB RID: 14011 RVA: 0x0019B2A2 File Offset: 0x001994A2
	public void OnDestroy()
	{
		UnityEngine.Object.DestroyImmediate(this.texture2D_0);
	}

	// Token: 0x04002B49 RID: 11081
	public BasePhysicalClass Physical;

	// Token: 0x04002B4A RID: 11082
	private GUIStyle guistyle_0;

	// Token: 0x04002B4B RID: 11083
	private Texture2D texture2D_0;

	// Token: 0x04002B4C RID: 11084
	private Player player_0;

	// Token: 0x04002B4D RID: 11085
	private RollingMedian rollingMedian_0 = new RollingMedian(5);

	// Token: 0x04002B4E RID: 11086
	private int int_0;

	// Token: 0x04002B4F RID: 11087
	private Vector3 vector3_0;
}

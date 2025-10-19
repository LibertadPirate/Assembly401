using System;
using UnityEngine;

// Token: 0x020015E8 RID: 5608
public class GClass2671 : GInterface281
{
	// Token: 0x0600B1C6 RID: 45510 RVA: 0x001EE119 File Offset: 0x001EC319
	public GClass2671(GClass2669 pageViewer)
	{
		this.Gclass2669_0 = pageViewer;
	}

	// Token: 0x0600B1C7 RID: 45511 RVA: 0x0051839C File Offset: 0x0051659C
	public void Update()
	{
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		this.Bool_0 = GUILayout.Button("GRID OPTIONS", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndVertical();
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		this.Bool_1 = GUILayout.Button("RECOIL AND STAMINA OPTIONS", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndVertical();
		this.method_0();
	}

	// Token: 0x0600B1C8 RID: 45512 RVA: 0x001EE128 File Offset: 0x001EC328
	public void method_0()
	{
		if (this.Bool_0)
		{
			this.Gclass2669_0.SetAsCurrent(this.Gclass2669_0.GridOptionsPage);
		}
		if (this.Bool_1)
		{
			this.Gclass2669_0.SetAsCurrent(this.Gclass2669_0.RecoilAndStaminaPage);
		}
	}

	// Token: 0x0600B1C9 RID: 45513 RVA: 0x00518418 File Offset: 0x00516618
	public GUIStyle method_1()
	{
		return new GUIStyle(GUI.skin.button)
		{
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.MiddleCenter,
			normal = 
			{
				textColor = Color.white
			},
			fontSize = 12,
			normal = 
			{
				background = Texture2D.grayTexture
			},
			fixedHeight = 40f
		};
	}

	// Token: 0x04008FC0 RID: 36800
	[NonSerialized]
	public GClass2669 Gclass2669_0;

	// Token: 0x04008FC1 RID: 36801
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008FC2 RID: 36802
	[NonSerialized]
	public bool Bool_1;
}

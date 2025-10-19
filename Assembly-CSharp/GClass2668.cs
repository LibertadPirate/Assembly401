using System;
using EFT.WeaponMounting;
using UnityEngine;

// Token: 0x020015E5 RID: 5605
public class GClass2668 : GInterface281
{
	// Token: 0x0600B1A4 RID: 45476 RVA: 0x001EDF85 File Offset: 0x001EC185
	public GClass2668(GClass2669 pageViewer, IMountingPointDetectionSettings mountingPointDetectionSettings)
	{
		this.Gclass2669_0 = pageViewer;
		this.ImountingPointDetectionSettings_0 = mountingPointDetectionSettings;
		this.method_8();
	}

	// Token: 0x0600B1A5 RID: 45477 RVA: 0x00516BB0 File Offset: 0x00514DB0
	public void Update()
	{
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		if (this.Bool_2)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("BAD DATA", this.method_7(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		if (this.Bool_3)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("SUCCSESS UPDATE DATA", this.method_6(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		GUILayout.EndVertical();
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		this.method_0();
		this.method_1();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("COMMON GRID SETTINGS", this.method_3(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("MaxHorizontalMountAngleDotDelta: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_1 = GUILayout.TextField(this.String_1 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("MaxVerticalMountAngleDotDelta: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_2 = GUILayout.TextField(this.String_2 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("MaxFramesForRaycast: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_15 = GUILayout.TextField(this.String_15 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Point from wall BaseOffset: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_16 = GUILayout.TextField(this.String_16 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.Bool_0 = GUILayout.Button("Submit", Array.Empty<GUILayoutOption>());
		this.Bool_1 = GUILayout.Button("Back", Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		this.method_2();
	}

	// Token: 0x0600B1A6 RID: 45478 RVA: 0x00516DDC File Offset: 0x00514FDC
	public void method_0()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("VERTICAL GRID SETTINGS", this.method_3(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("VerticalGridMaxHeight: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_3 = GUILayout.TextField(this.String_3 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("VerticalGridMinHeight: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_4 = GUILayout.TextField(this.String_4 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("EdgeDetectionDistance: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_0 = GUILayout.TextField(this.String_0 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("VerticalGridSize: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_5 = GUILayout.TextField(this.String_5 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("VerticalGridStepsAmount: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_7 = GUILayout.TextField(this.String_7 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("SecondCheckVerticalDistance: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_9 = GUILayout.TextField(this.String_9 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("SecondCheckVerticalGridSize: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_10 = GUILayout.TextField(this.String_10 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("SecondCheckVerticalGridSizeStepsAmount: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_11 = GUILayout.TextField(this.String_11 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("SecondCheckVerticalGridOffset: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_12 = GUILayout.TextField(this.String_12 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B1A7 RID: 45479 RVA: 0x005170A0 File Offset: 0x005152A0
	public void method_1()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("HORIZONTAL GRID SETTINGS", this.method_3(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("HorizontalGridSize: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_6 = GUILayout.TextField(this.String_6 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("HorizontalGridStepsAmount: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_8 = GUILayout.TextField(this.String_8 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("CheckWallOffset: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_13 = GUILayout.TextField(this.String_13 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("CheckHorizontalSecondaryOffset: ", this.method_5(), Array.Empty<GUILayoutOption>());
		this.String_14 = GUILayout.TextField(this.String_14 ?? "", this.method_4(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B1A8 RID: 45480 RVA: 0x001EDFA1 File Offset: 0x001EC1A1
	public void method_2()
	{
		if (this.Bool_0)
		{
			this.method_9();
		}
		if (this.Bool_1)
		{
			this.Gclass2669_0.SetAsCurrent(this.Gclass2669_0.StartPage);
		}
	}

	// Token: 0x0600B1A9 RID: 45481 RVA: 0x005171F8 File Offset: 0x005153F8
	public GUIStyle method_3()
	{
		GUIStyle guistyle = new GUIStyle(GUI.skin.label);
		guistyle.normal.textColor = Color.blue;
		guistyle.fontSize = 14;
		guistyle.fontStyle = FontStyle.Bold;
		guistyle.alignment = TextAnchor.MiddleCenter;
		guistyle.padding = new RectOffset(5, 5, 5, 5);
		guistyle.margin = new RectOffset(0, 0, 5, 5);
		guistyle.normal.background = Texture2D.whiteTexture;
		guistyle.normal.background.Apply();
		return guistyle;
	}

	// Token: 0x0600B1AA RID: 45482 RVA: 0x001EDFCF File Offset: 0x001EC1CF
	public GUIStyle method_4()
	{
		return new GUIStyle(GUI.skin.textField)
		{
			fixedWidth = 50f,
			fixedHeight = 15f,
			fontSize = 10
		};
	}

	// Token: 0x0600B1AB RID: 45483 RVA: 0x00517278 File Offset: 0x00515478
	public GUIStyle method_5()
	{
		return new GUIStyle(GUI.skin.label)
		{
			normal = 
			{
				textColor = Color.white
			},
			fontSize = 10,
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.UpperLeft,
			padding = new RectOffset(5, 5, 5, 5),
			margin = new RectOffset(0, 0, 5, 5)
		};
	}

	// Token: 0x0600B1AC RID: 45484 RVA: 0x005172D8 File Offset: 0x005154D8
	public GUIStyle method_6()
	{
		return new GUIStyle(GUI.skin.label)
		{
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.MiddleCenter,
			normal = 
			{
				textColor = Color.green
			},
			fontSize = 12,
			normal = 
			{
				background = Texture2D.grayTexture
			}
		};
	}

	// Token: 0x0600B1AD RID: 45485 RVA: 0x0051732C File Offset: 0x0051552C
	public GUIStyle method_7()
	{
		return new GUIStyle(GUI.skin.label)
		{
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.MiddleCenter,
			normal = 
			{
				textColor = Color.red,
				background = Texture2D.grayTexture
			},
			fontSize = 12
		};
	}

	// Token: 0x0600B1AE RID: 45486 RVA: 0x00517380 File Offset: 0x00515580
	public void method_8()
	{
		this.String_0 = this.ImountingPointDetectionSettings_0.EdgeDetectionDistance.ToString();
		this.String_1 = this.ImountingPointDetectionSettings_0.MaxHorizontalMountAngleDotDelta.ToString();
		this.String_2 = this.ImountingPointDetectionSettings_0.MaxVerticalMountAngleDotDelta.ToString();
		this.String_3 = this.ImountingPointDetectionSettings_0.GridMaxHeight.ToString();
		this.String_4 = this.ImountingPointDetectionSettings_0.GridMinHeight.ToString();
		this.String_5 = this.ImountingPointDetectionSettings_0.VerticalGridSize.ToString();
		this.String_6 = this.ImountingPointDetectionSettings_0.HorizontalGridSize.ToString();
		this.String_7 = this.ImountingPointDetectionSettings_0.VerticalGridStepsAmount.ToString();
		this.String_8 = this.ImountingPointDetectionSettings_0.HorizontalGridStepsAmount.ToString();
		this.String_9 = this.ImountingPointDetectionSettings_0.SecondCheckVerticalDistance.ToString();
		this.String_10 = this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridSize.ToString();
		this.String_11 = this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridSizeStepsAmount.ToString();
		this.String_12 = this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridOffset.ToString();
		this.String_13 = this.ImountingPointDetectionSettings_0.CheckWallOffset.ToString();
		this.String_14 = this.ImountingPointDetectionSettings_0.CheckHorizontalSecondaryOffset.ToString();
		this.String_15 = this.ImountingPointDetectionSettings_0.MaxFramesForRaycast.ToString();
		this.String_16 = this.ImountingPointDetectionSettings_0.PointVerticalMountOffset.ToString();
	}

	// Token: 0x0600B1AF RID: 45487 RVA: 0x00517538 File Offset: 0x00515738
	public void method_9()
	{
		try
		{
			this.ImountingPointDetectionSettings_0.EdgeDetectionDistance = Convert.ToSingle(this.String_0);
			this.ImountingPointDetectionSettings_0.MaxHorizontalMountAngleDotDelta = Convert.ToSingle(this.String_1);
			this.ImountingPointDetectionSettings_0.MaxVerticalMountAngleDotDelta = Convert.ToSingle(this.String_2);
			this.ImountingPointDetectionSettings_0.GridMaxHeight = Convert.ToSingle(this.String_3);
			this.ImountingPointDetectionSettings_0.GridMinHeight = Convert.ToSingle(this.String_4);
			this.ImountingPointDetectionSettings_0.VerticalGridSize = Convert.ToSingle(this.String_5);
			this.ImountingPointDetectionSettings_0.HorizontalGridSize = Convert.ToSingle(this.String_6);
			this.ImountingPointDetectionSettings_0.VerticalGridStepsAmount = Convert.ToInt32(this.String_7);
			this.ImountingPointDetectionSettings_0.HorizontalGridStepsAmount = Convert.ToInt32(this.String_8);
			this.ImountingPointDetectionSettings_0.SecondCheckVerticalDistance = Convert.ToSingle(this.String_9);
			this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridSize = Convert.ToSingle(this.String_10);
			this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridSizeStepsAmount = Convert.ToInt32(this.String_11);
			this.ImountingPointDetectionSettings_0.SecondCheckVerticalGridOffset = Convert.ToSingle(this.String_12);
			this.ImountingPointDetectionSettings_0.CheckWallOffset = Convert.ToSingle(this.String_13);
			this.ImountingPointDetectionSettings_0.CheckHorizontalSecondaryOffset = Convert.ToSingle(this.String_14);
			this.ImountingPointDetectionSettings_0.MaxFramesForRaycast = Convert.ToInt32(this.String_15);
			this.ImountingPointDetectionSettings_0.PointVerticalMountOffset = Convert.ToSingle(this.String_16);
			this.Bool_2 = false;
			this.Bool_3 = true;
		}
		catch
		{
			this.Bool_2 = true;
			this.Bool_3 = false;
		}
	}

	// Token: 0x04008F8C RID: 36748
	[NonSerialized]
	public GClass2669 Gclass2669_0;

	// Token: 0x04008F8D RID: 36749
	[NonSerialized]
	public IMountingPointDetectionSettings ImountingPointDetectionSettings_0;

	// Token: 0x04008F8E RID: 36750
	[NonSerialized]
	public string String_0;

	// Token: 0x04008F8F RID: 36751
	[NonSerialized]
	public string String_1;

	// Token: 0x04008F90 RID: 36752
	[NonSerialized]
	public string String_2;

	// Token: 0x04008F91 RID: 36753
	[NonSerialized]
	public string String_3;

	// Token: 0x04008F92 RID: 36754
	[NonSerialized]
	public string String_4;

	// Token: 0x04008F93 RID: 36755
	[NonSerialized]
	public string String_5;

	// Token: 0x04008F94 RID: 36756
	[NonSerialized]
	public string String_6;

	// Token: 0x04008F95 RID: 36757
	[NonSerialized]
	public string String_7;

	// Token: 0x04008F96 RID: 36758
	[NonSerialized]
	public string String_8;

	// Token: 0x04008F97 RID: 36759
	[NonSerialized]
	public string String_9;

	// Token: 0x04008F98 RID: 36760
	[NonSerialized]
	public string String_10;

	// Token: 0x04008F99 RID: 36761
	[NonSerialized]
	public string String_11;

	// Token: 0x04008F9A RID: 36762
	[NonSerialized]
	public string String_12;

	// Token: 0x04008F9B RID: 36763
	[NonSerialized]
	public string String_13;

	// Token: 0x04008F9C RID: 36764
	[NonSerialized]
	public string String_14;

	// Token: 0x04008F9D RID: 36765
	[NonSerialized]
	public string String_15;

	// Token: 0x04008F9E RID: 36766
	[NonSerialized]
	public string String_16;

	// Token: 0x04008F9F RID: 36767
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008FA0 RID: 36768
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04008FA1 RID: 36769
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04008FA2 RID: 36770
	[NonSerialized]
	public bool Bool_3;
}

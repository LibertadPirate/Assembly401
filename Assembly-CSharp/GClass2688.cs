using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Debug.View;
using UnityEngine;

// Token: 0x02001618 RID: 5656
public class GClass2688 : GInterface287
{
	// Token: 0x140002CC RID: 716
	// (add) Token: 0x0600B326 RID: 45862 RVA: 0x0051BB44 File Offset: 0x00519D44
	// (remove) Token: 0x0600B327 RID: 45863 RVA: 0x0051BB7C File Offset: 0x00519D7C
	public event Action OnClickBackButton
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002CD RID: 717
	// (add) Token: 0x0600B328 RID: 45864 RVA: 0x0051BBB4 File Offset: 0x00519DB4
	// (remove) Token: 0x0600B329 RID: 45865 RVA: 0x0051BBEC File Offset: 0x00519DEC
	public event Action OnNeedUpdateData
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600B32A RID: 45866 RVA: 0x001EEA6F File Offset: 0x001ECC6F
	public GClass2688(PageViewer pageViewer)
	{
		this.PageViewer_0 = pageViewer;
	}

	// Token: 0x0600B32B RID: 45867 RVA: 0x001EEA7E File Offset: 0x001ECC7E
	public void SetAsCurrent()
	{
		this.PageViewer_0.SetCurrentPage(this);
	}

	// Token: 0x0600B32C RID: 45868 RVA: 0x0051BC24 File Offset: 0x00519E24
	public void Show()
	{
		Action action = this.action_1;
		if (action != null)
		{
			action();
		}
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		this.method_4();
		GUILayout.EndVertical();
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		this.method_5();
		GUILayout.EndVertical();
		GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
		this.Bool_0 = GUILayout.Button("Back", Array.Empty<GUILayoutOption>());
		GUILayout.EndVertical();
		this.method_0();
	}

	// Token: 0x0600B32D RID: 45869 RVA: 0x001EEA8C File Offset: 0x001ECC8C
	public void method_0()
	{
		if (this.Bool_0)
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x0600B32E RID: 45870 RVA: 0x0051BCAC File Offset: 0x00519EAC
	public GUIStyle method_1()
	{
		GUIStyle guistyle = new GUIStyle(GUI.skin.label);
		guistyle.normal.textColor = Color.red;
		guistyle.fontSize = 14;
		guistyle.fontStyle = FontStyle.Bold;
		guistyle.alignment = TextAnchor.MiddleCenter;
		guistyle.padding = new RectOffset(5, 5, 5, 5);
		guistyle.margin = new RectOffset(0, 0, 5, 5);
		guistyle.normal.background = Texture2D.whiteTexture;
		guistyle.normal.background.Apply();
		return guistyle;
	}

	// Token: 0x0600B32F RID: 45871 RVA: 0x0051BD2C File Offset: 0x00519F2C
	public GUIStyle method_2()
	{
		GUIStyle guistyle = new GUIStyle(GUI.skin.label);
		guistyle.normal.textColor = Color.red;
		guistyle.fontSize = 14;
		guistyle.fontStyle = FontStyle.Bold;
		guistyle.alignment = TextAnchor.MiddleCenter;
		guistyle.padding = new RectOffset(5, 5, 5, 5);
		guistyle.margin = new RectOffset(0, 0, 5, 5);
		guistyle.normal.background = Texture2D.whiteTexture;
		guistyle.normal.background.Apply();
		return guistyle;
	}

	// Token: 0x0600B330 RID: 45872 RVA: 0x0051BDAC File Offset: 0x00519FAC
	public GUIStyle method_3()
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

	// Token: 0x0600B331 RID: 45873 RVA: 0x0051BE0C File Offset: 0x0051A00C
	public void method_4()
	{
		GUIStyle style = this.method_1();
		GUIStyle style2 = this.method_3();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("OBSTACLE PARAMETERS", style, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format("Average height: {0}", this.Nullable_0), style2, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format("Average length: {0}", this.Nullable_1), style2, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format("Average distance: {0}", this.Nullable_2), style2, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B332 RID: 45874 RVA: 0x0051BED4 File Offset: 0x0051A0D4
	public void method_5()
	{
		GUIStyle style = this.method_2();
		GUIStyle style2 = this.method_3();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("MOTION PARAMETERS", style, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Current motion:", style2, Array.Empty<GUILayoutOption>());
		GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format("   X: {0}", (this.Nullable_3 != null) ? new float?(this.Nullable_3.GetValueOrDefault().x) : null), style2, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format("   Y: {0}", (this.Nullable_3 != null) ? new float?(this.Nullable_3.GetValueOrDefault().y) : null), style2, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format("   Z: {0}", (this.Nullable_3 != null) ? new float?(this.Nullable_3.GetValueOrDefault().z) : null), style2, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		GUILayout.EndVertical();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format("Vertical move: {0}", this.Nullable_4), style2, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B333 RID: 45875 RVA: 0x001EEAA6 File Offset: 0x001ECCA6
	public void UpdateSurfaceParameters(GStruct318 model)
	{
		this.Nullable_0 = model.AverageHeight;
		this.Nullable_1 = model.AverageLength;
		this.Nullable_2 = model.AverageDistance;
	}

	// Token: 0x0600B334 RID: 45876 RVA: 0x001EEACF File Offset: 0x001ECCCF
	public void UpdateMotionParameters(GStruct317 model)
	{
		this.Nullable_3 = model.Motion;
		this.Nullable_4 = model.VerticalOffset;
	}

	// Token: 0x04009055 RID: 36949
	[NonSerialized]
	public PageViewer PageViewer_0;

	// Token: 0x04009056 RID: 36950
	[NonSerialized]
	public float? Nullable_0;

	// Token: 0x04009057 RID: 36951
	[NonSerialized]
	public float? Nullable_1;

	// Token: 0x04009058 RID: 36952
	[NonSerialized]
	public float? Nullable_2;

	// Token: 0x04009059 RID: 36953
	[NonSerialized]
	public Vector3? Nullable_3;

	// Token: 0x0400905A RID: 36954
	[NonSerialized]
	public float? Nullable_4;

	// Token: 0x0400905B RID: 36955
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400905C RID: 36956
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x0400905D RID: 36957
	[CompilerGenerated]
	private Action action_1;
}

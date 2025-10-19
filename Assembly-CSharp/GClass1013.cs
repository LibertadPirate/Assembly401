using System;
using System.Reflection;
using RuntimeInspector;
using UnityEngine;

// Token: 0x0200098A RID: 2442
public class GClass1013
{
	// Token: 0x06005006 RID: 20486 RVA: 0x001AD430 File Offset: 0x001AB630
	public virtual void Click(ref bool selected)
	{
		Debugger.Info.newNode = this;
		selected = !selected;
	}

	// Token: 0x06005007 RID: 20487 RVA: 0x001AD444 File Offset: 0x001AB644
	public bool Draw(bool selected)
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[]
		{
			GUILayout.Height(16f)
		});
		this.Title(selected);
		GUILayout.EndHorizontal();
		if (Debugger.LastRectClick())
		{
			this.Click(ref selected);
		}
		return selected;
	}

	// Token: 0x06005008 RID: 20488 RVA: 0x001AD47A File Offset: 0x001AB67A
	public virtual void Info()
	{
	}

	// Token: 0x06005009 RID: 20489 RVA: 0x003C6B34 File Offset: 0x003C4D34
	public void SetValue(object obj)
	{
		if (this.FieldInfo == null && !this.PropertyInfo.CanWrite)
		{
			return;
		}
		if (this.FieldInfo != null)
		{
			this.FieldInfo.SetValue(this.parent, obj);
			return;
		}
		this.PropertyInfo.SetValue(this.parent, obj, null);
	}

	// Token: 0x0600500A RID: 20490 RVA: 0x001AD47C File Offset: 0x001AB67C
	public object GetValue()
	{
		return this.GetValue(this.parent);
	}

	// Token: 0x0600500B RID: 20491 RVA: 0x003C6B94 File Offset: 0x003C4D94
	public object GetValue(object obj)
	{
		if (this.FieldInfo == null && !this.PropertyInfo.CanRead)
		{
			return null;
		}
		if (!(this.FieldInfo != null))
		{
			return this.PropertyInfo.GetValue(obj, null);
		}
		return this.FieldInfo.GetValue(obj);
	}

	// Token: 0x0600500C RID: 20492 RVA: 0x003C6BE8 File Offset: 0x003C4DE8
	public void Init(MemberInfo memberInfo)
	{
		this.FieldInfo = (memberInfo as FieldInfo);
		this.PropertyInfo = (memberInfo as PropertyInfo);
		this.Type = ((this.FieldInfo != null) ? this.FieldInfo.FieldType : this.PropertyInfo.PropertyType);
	}

	// Token: 0x0600500D RID: 20493 RVA: 0x003C6C3C File Offset: 0x003C4E3C
	public virtual void Title(bool selected)
	{
		GUILayout.Space(32f);
		GUILayout.Label(this.tex, GUIStyle.none, new GUILayoutOption[]
		{
			GUILayout.Width(16f),
			GUILayout.Height(16f)
		});
		if (!selected)
		{
			GUILayout.Label(this.fieldName, Debugger.normal, Array.Empty<GUILayoutOption>());
			GUILayout.Label(this.typeName, Debugger.ClassTypeStyle, Array.Empty<GUILayoutOption>());
			return;
		}
		GUILayout.Label(this.fieldName, Debugger.selected, Array.Empty<GUILayoutOption>());
		GUILayout.Label(this.typeName, Debugger.ClassTypeStyleSelected, Array.Empty<GUILayoutOption>());
	}

	// Token: 0x040046D1 RID: 18129
	public Texture2D tex;

	// Token: 0x040046D2 RID: 18130
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040046D3 RID: 18131
	public string fieldName;

	// Token: 0x040046D4 RID: 18132
	public string typeName;

	// Token: 0x040046D5 RID: 18133
	public FieldInfo FieldInfo;

	// Token: 0x040046D6 RID: 18134
	public PropertyInfo PropertyInfo;

	// Token: 0x040046D7 RID: 18135
	public Type Type;

	// Token: 0x040046D8 RID: 18136
	public object parent;
}

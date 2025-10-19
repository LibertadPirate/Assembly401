using System;
using System.Reflection;
using RuntimeInspector;
using UnityEngine;

// Token: 0x0200098C RID: 2444
public class GClass1015 : GClass1013
{
	// Token: 0x06005014 RID: 20500 RVA: 0x003C706C File Offset: 0x003C526C
	public GClass1015(MemberInfo info, object parent, object obj)
	{
		this.parent = parent;
		base.Init(info);
		this.Object_0 = base.GetValue(obj);
		this.tex = Debugger.fieldTex;
		this.typeName = " " + this.Type.Name;
		this.fieldName = info.Name + ":";
		if (obj == null)
		{
			this.fieldName += " Null";
		}
	}

	// Token: 0x06005015 RID: 20501 RVA: 0x001AD49D File Offset: 0x001AB69D
	public override void Click(ref bool selected)
	{
		if (Event.current.clickCount != 2)
		{
			selected = !selected;
			Debugger.Info.newNode = this;
			return;
		}
		Debugger.Explorer.newObject = new GClass1011.GStruct72(this.Object_0, this.fieldName);
	}

	// Token: 0x06005016 RID: 20502 RVA: 0x003C70F0 File Offset: 0x003C52F0
	public override void Info()
	{
		if (this.Object_0 == null)
		{
			GUI.enabled = false;
			GUILayout.Button("Null", new GUILayoutOption[0]);
			GUI.enabled = true;
			return;
		}
		if (GUILayout.Button("Open", new GUILayoutOption[0]))
		{
			Debugger.Explorer.newObject = new GClass1011.GStruct72(this.Object_0, this.fieldName);
		}
	}

	// Token: 0x040046DC RID: 18140
	[NonSerialized]
	public object Object_0;
}

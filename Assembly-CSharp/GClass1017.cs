using System;
using System.Reflection;
using RuntimeInspector;

// Token: 0x0200098E RID: 2446
public class GClass1017 : GClass1013
{
	// Token: 0x0600501D RID: 20509 RVA: 0x003C74BC File Offset: 0x003C56BC
	public GClass1017(MemberInfo info, object parent)
	{
		this.parent = parent;
		base.Init(info);
		this.tex = Debugger.fieldTex;
		this.typeName = " " + this.Type.Name;
		this.fieldName = info.Name + ":";
		this.Func_0 = GClass1018.GetFunc(this.Type);
	}

	// Token: 0x0600501E RID: 20510 RVA: 0x003C752C File Offset: 0x003C572C
	public override void Info()
	{
		object value = base.GetValue();
		object obj = this.Func_0(value);
		if (value != obj)
		{
			base.SetValue(obj);
		}
	}

	// Token: 0x040046E1 RID: 18145
	[NonSerialized]
	public Func<object, object> Func_0;
}

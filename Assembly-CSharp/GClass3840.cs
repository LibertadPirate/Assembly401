using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine.UI;

// Token: 0x02001F75 RID: 8053
public abstract class GClass3840
{
	// Token: 0x0600F867 RID: 63591 RVA: 0x0021F958 File Offset: 0x0021DB58
	public static void Set(this Toggle instance, bool value, bool sendCallback = false)
	{
		GClass3840.MethodInfo_0.Invoke(instance, new object[]
		{
			value,
			sendCallback
		});
	}

	// Token: 0x0600F868 RID: 63592 RVA: 0x0021F97E File Offset: 0x0021DB7E
	public static void Set(this Slider instance, float value, bool sendCallback = false)
	{
		GClass3840.MethodInfo_1.Invoke(instance, new object[]
		{
			value,
			sendCallback
		});
	}

	// Token: 0x0600F869 RID: 63593 RVA: 0x0021F9A4 File Offset: 0x0021DBA4
	public static void Set(this Scrollbar instance, float value, bool sendCallback = false)
	{
		GClass3840.MethodInfo_2.Invoke(instance, new object[]
		{
			value,
			sendCallback
		});
	}

	// Token: 0x0600F86A RID: 63594 RVA: 0x0021F9CA File Offset: 0x0021DBCA
	public static void Set(this Dropdown instance, int value)
	{
		GClass3840.FieldInfo_0.SetValue(instance, value);
		instance.RefreshShownValue();
	}

	// Token: 0x0600F86B RID: 63595 RVA: 0x0021F9E3 File Offset: 0x0021DBE3
	[CanBeNull]
	public static MethodInfo smethod_0(Type objectType)
	{
		return objectType.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic).FirstOrDefault(new Func<MethodInfo, bool>(GClass3840.Class3171.class3171_0.method_0));
	}

	// Token: 0x0400BE51 RID: 48721
	[NonSerialized]
	public const string String_0 = "Set";

	// Token: 0x0400BE52 RID: 48722
	[NonSerialized]
	public const int Int_0 = 2;

	// Token: 0x0400BE53 RID: 48723
	[NonSerialized]
	public static MethodInfo MethodInfo_0 = GClass3840.smethod_0(typeof(Toggle));

	// Token: 0x0400BE54 RID: 48724
	[NonSerialized]
	public static MethodInfo MethodInfo_1 = GClass3840.smethod_0(typeof(Slider));

	// Token: 0x0400BE55 RID: 48725
	[NonSerialized]
	public static MethodInfo MethodInfo_2 = GClass3840.smethod_0(typeof(Scrollbar));

	// Token: 0x0400BE56 RID: 48726
	[NonSerialized]
	public static FieldInfo FieldInfo_0 = typeof(Dropdown).GetField("m_Value", BindingFlags.Instance | BindingFlags.NonPublic);

	// Token: 0x0200367D RID: 13949
	[CompilerGenerated]
	[Serializable]
	public class Class3171
	{
		// Token: 0x0601517A RID: 86394 RVA: 0x0025D2B8 File Offset: 0x0025B4B8
		public bool method_0(MethodInfo t)
		{
			return t.Name == "Set" && t.GetParameters().Length == 2;
		}

		// Token: 0x04011D8B RID: 73099
		public static readonly GClass3840.Class3171 class3171_0 = new GClass3840.Class3171();

		// Token: 0x04011D8C RID: 73100
		public static Func<MethodInfo, bool> func_0;
	}
}

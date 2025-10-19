using System;
using System.Collections.Generic;

// Token: 0x02000CCA RID: 3274
public class SpeedAnimParamClass : ThresholdClass
{
	// Token: 0x0600654A RID: 25930 RVA: 0x00420AA8 File Offset: 0x0041ECA8
	public SpeedAnimParamClass(string name, ThresholdClass.EAnimatorValueType valueType, int nameHash, bool isControlledByAnimationCurve, float defaultFloatValue, int defaultIntValue, bool defaultBoolValue) : base(valueType)
	{
		this.Name = name;
		this.IsControlledByAnimationCurve = isControlledByAnimationCurve;
		this.NameHash = nameHash;
		this.DefaultBoolValue = defaultBoolValue;
		this.DefaultFloatValue = defaultFloatValue;
		this.DefaultIntValue = defaultIntValue;
	}

	// Token: 0x0600654B RID: 25931 RVA: 0x001BBC06 File Offset: 0x001B9E06
	public override string ToString()
	{
		return string.Format("Name: {0} | {1}", this.Name, base.ToString());
	}

	// Token: 0x0600654C RID: 25932 RVA: 0x001BBC1E File Offset: 0x001B9E1E
	public void AddValueListener(IValueListener valueListener)
	{
		if (this.List_0.IndexOf(valueListener) == -1)
		{
			this.List_0.Add(valueListener);
		}
	}

	// Token: 0x0600654D RID: 25933 RVA: 0x001BBC3B File Offset: 0x001B9E3B
	public void RemoveValueListener(IValueListener valueListener)
	{
		this.List_0.Remove(valueListener);
	}

	// Token: 0x0600654E RID: 25934 RVA: 0x00420AF8 File Offset: 0x0041ECF8
	public override void ValueChanged()
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.List_0[i].OnParameterValueChanged();
		}
	}

	// Token: 0x0600654F RID: 25935 RVA: 0x001BBC4A File Offset: 0x001B9E4A
	public override void Dispose(bool disposing)
	{
		if (disposing)
		{
			this.List_0.Clear();
			this.List_0 = null;
		}
		base.Dispose(disposing);
	}

	// Token: 0x04005955 RID: 22869
	public readonly bool IsControlledByAnimationCurve;

	// Token: 0x04005956 RID: 22870
	public readonly string Name;

	// Token: 0x04005957 RID: 22871
	public readonly int NameHash;

	// Token: 0x04005958 RID: 22872
	public readonly bool DefaultBoolValue;

	// Token: 0x04005959 RID: 22873
	public readonly float DefaultFloatValue;

	// Token: 0x0400595A RID: 22874
	public readonly int DefaultIntValue;

	// Token: 0x0400595B RID: 22875
	[NonSerialized]
	public List<IValueListener> List_0 = new List<IValueListener>();

	// Token: 0x0400595C RID: 22876
	[NonSerialized]
	public FastAnimatorControllerClass FastAnimatorControllerClass;
}

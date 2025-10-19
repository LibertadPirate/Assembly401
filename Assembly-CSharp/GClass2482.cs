using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Communications;

// Token: 0x020014CC RID: 5324
public abstract class GClass2482 : NotificationAbstractClass
{
	// Token: 0x1700197F RID: 6527
	// (get) Token: 0x0600AA51 RID: 43601 RVA: 0x001E9524 File Offset: 0x001E7724
	public virtual ENotificationRequirements Requirement
	{
		get
		{
			return ENotificationRequirements.None;
		}
	}

	// Token: 0x17001980 RID: 6528
	// (get) Token: 0x0600AA52 RID: 43602 RVA: 0x001E9527 File Offset: 0x001E7727
	public override bool ShowNotification
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600AA53 RID: 43603
	public abstract void ApplySingleChange(ISession session, string entity, double? value);

	// Token: 0x17001981 RID: 6529
	// (get) Token: 0x0600AA54 RID: 43604 RVA: 0x004FDDD4 File Offset: 0x004FBFD4
	public override string Description
	{
		get
		{
			IEnumerable<string> values = this.Changes.Select(new Func<KeyValuePair<string, double?>, string>(this.method_0));
			return string.Join("\n", values);
		}
	}

	// Token: 0x0600AA55 RID: 43605 RVA: 0x004FDE04 File Offset: 0x004FC004
	public void Apply(ISession session)
	{
		foreach (KeyValuePair<string, double?> keyValuePair in this.Changes)
		{
			string text;
			double? num;
			keyValuePair.Deconstruct(out text, out num);
			string entity = text;
			double? value = num;
			this.ApplySingleChange(session, entity, value);
		}
	}

	// Token: 0x0600AA56 RID: 43606 RVA: 0x001E952A File Offset: 0x001E772A
	public GClass2482()
	{
	}

	// Token: 0x0600AA57 RID: 43607 RVA: 0x001E953D File Offset: 0x001E773D
	[CompilerGenerated]
	public string method_0(KeyValuePair<string, double?> change)
	{
		return new ProfileChangeEvent
		{
			Type = this.Type,
			Entity = change.Key,
			Value = change.Value
		}.Description;
	}

	// Token: 0x04008974 RID: 35188
	public Dictionary<string, double?> Changes = new Dictionary<string, double?>();
}
